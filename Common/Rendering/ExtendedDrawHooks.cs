using System;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.Xna.Framework;
using Mono.Cecil;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using MonoMod.RuntimeDetour;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ProjectileEffectOpacity.Common.Rendering;

// Narrow, source-specific IL edits. Never intercept SpriteBatch or change
// entity state. A changed or ambiguous instruction pattern is left untouched.
public sealed class ExtendedDrawHooks : ModSystem
{
    private const BindingFlags Methods = BindingFlags.Public | BindingFlags.NonPublic |
        BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
    private const string ColorType = "Microsoft.Xna.Framework.Color";
    private readonly List<ILHook> hooks = new();
    private readonly Dictionary<(ExtendedDrawTarget Target, string Reason, string Site), (ExtendedDrawDecision Value, ulong Tick)> samples = new();
    private readonly HashSet<int> guardianTypes = new();
    private ulong lastGuardianScan;
    private bool guardianScanned;

    public override void PostSetupContent()
    {
        if (Main.dedServ) return;
        Install(ExtendedDrawTarget.Inferno, () => typeof(Main).GetMethod("DrawInfernoRings", Methods,
            null, Type.EmptyTypes, null), EditInferno);
        if (!ModLoader.TryGetMod("CalamityMod", out _))
        {
            Unavailable(ExtendedDrawTarget.Ares, "mod not loaded");
            Unavailable(ExtendedDrawTarget.Tesla, "mod not loaded");
            EndogenesisUnavailable("EndoCooperBody", "mod not loaded");
            EndogenesisUnavailable("EndoCooperLimbs", "mod not loaded");
            return;
        }
        Install(ExtendedDrawTarget.Ares, () =>
        {
            if (!ModContent.TryFind<ModProjectile>("CalamityMod", "ExoskeletonTeslaCannon", out var cannon)) return null;
            Type type = cannon.GetType().BaseType;
            if (type?.FullName != "CalamityMod.Projectiles.Summon.SmallAresArms.ExoskeletonCannon") return null;
            return type.GetMethod("DrawLimbs", Methods, null, Type.EmptyTypes, null);
        }, EditAres);
        Install(ExtendedDrawTarget.Tesla, () =>
        {
            if (!ModContent.TryFind<ModProjectile>("CalamityMod", "TeslaAura", out var aura)) return null;
            Type type = aura.GetType();
            if (type.FullName != "CalamityMod.Projectiles.Typeless.TeslaAura") return null;
            return type.GetMethod("PreDraw", Methods, null, new[] { typeof(Color).MakeByRefType() }, null);
        }, EditTesla);
        InstallEndogenesis("EndoCooperBody");
        InstallEndogenesis("EndoCooperLimbs");
    }

    // Each exact projectile owns its own glow draw and exclusion decision.
    private void InstallEndogenesis(string site)
    {
        try
        {
            if (!ModContent.TryFind<ModProjectile>("CalamityMod", site, out var projectile) ||
                projectile.GetType().FullName != "CalamityMod.Projectiles.Summon." + site)
            { EndogenesisUnavailable(site, "target unavailable"); return; }
            var method = projectile.GetType().GetMethod("PostDraw", Methods,
                null, new[] { typeof(Color) }, null);
            if (method == null || method.IsStatic || method.ReturnType != typeof(void))
            { EndogenesisUnavailable(site, "method unavailable"); return; }
            hooks.Add(new ILHook(method, il => EditEndogenesis(il, site)));
        }
        catch (Exception ex) { EndogenesisUnavailable(site, "hook unavailable: " + ex.GetType().Name); }
    }

    private void EndogenesisUnavailable(string site, string detail) =>
        Mod.Logger.Warn("[OTC][ENDO] status=Unsupported target=" + site + ".PostDraw " +
            detail + "; original drawing retained.");

    private static bool BranchTargets(Instruction instruction, Instruction target)
    {
        if (instruction.Operand is ILLabel label) return ReferenceEquals(label.Target, target);
        if (instruction.Operand is Instruction raw) return ReferenceEquals(raw, target);
        if (instruction.Operand is ILLabel[] labels)
            foreach (var l in labels) { if (ReferenceEquals(l.Target, target)) return true; }
        if (instruction.Operand is Instruction[] raws)
            foreach (var r in raws) { if (ReferenceEquals(r, target)) return true; }
        return false;
    }

    private void EditEndogenesis(ILContext il, string site)
    {
        var body = il.Body.Instructions;
        int glow = -1, color = -1, draw = -1, glowCount = 0, colorCount = 0, drawCount = 0;
        for (int i = 0; i < body.Count; i++)
        {
            if (body[i].OpCode == OpCodes.Ldstr && Equals(body[i].Operand,
                "CalamityMod/Projectiles/Summon/" + site + "_Glow"))
            { glow = i; glowCount++; }
            if (Call(body[i], ColorType, "get_LightSkyBlue", ColorType))
            { color = i; colorCount++; }
            if (body[i].Operand is MethodReference m &&
                m.DeclaringType.FullName == "Terraria.Main" && m.Name == "EntitySpriteDraw")
            {
                if (!Call(body[i], "Terraria.Main", "EntitySpriteDraw", "System.Void",
                    "Microsoft.Xna.Framework.Graphics.Texture2D", "Microsoft.Xna.Framework.Vector2",
                    "System.Nullable`1<Microsoft.Xna.Framework.Rectangle>", ColorType, "System.Single",
                    "Microsoft.Xna.Framework.Vector2", "System.Single",
                    "Microsoft.Xna.Framework.Graphics.SpriteEffects", "System.Single") &&
                    !Call(body[i], "Terraria.Main", "EntitySpriteDraw", "System.Void",
                    "Microsoft.Xna.Framework.Graphics.Texture2D", "Microsoft.Xna.Framework.Vector2",
                    "System.Nullable`1<Microsoft.Xna.Framework.Rectangle>", ColorType, "System.Single",
                    "Microsoft.Xna.Framework.Vector2", "System.Single",
                    "Microsoft.Xna.Framework.Graphics.SpriteEffects", "System.Int32"))
                { EndogenesisUnavailable(site, "unexpected draw overload"); return; }
                draw = i; drawCount++;
            }
        }
        if (glowCount != 1 || colorCount != 1 || drawCount != 1 ||
            glow >= color || color >= draw || il.Body.ExceptionHandlers.Count != 0)
        { EndogenesisUnavailable(site, "unexpected glow/color/draw anchors"); return; }

        // Remaining arguments are rotation, origin, scale, effects and depth.
        // Reject alternate color flow, stores or jumps into these arguments.
        for (int i = color + 1; i < draw; i++)
        {
            var instruction = body[i];
            if (instruction.OpCode.FlowControl == FlowControl.Branch ||
                instruction.OpCode.FlowControl == FlowControl.Cond_Branch ||
                instruction.OpCode.FlowControl == FlowControl.Return ||
                instruction.OpCode.FlowControl == FlowControl.Throw ||
                instruction.OpCode == OpCodes.Pop || instruction.OpCode == OpCodes.Dup ||
                instruction.OpCode.Name.StartsWith("st", StringComparison.Ordinal) ||
                (instruction.Operand is MethodReference m &&
                    (m.ReturnType.FullName == ColorType || m.DeclaringType.FullName == ColorType)))
            { EndogenesisUnavailable(site, "unexpected color flow"); return; }
        }
        foreach (var instruction in body)
            for (int i = color + 1; i <= draw; i++)
                if (BranchTargets(instruction, body[i]))
                { EndogenesisUnavailable(site, "unexpected branch into draw"); return; }

        // The original limb ai[0] == 2 early return stays untouched.
        var cursor = new ILCursor(il) { Index = color + 1 };
        cursor.Emit(OpCodes.Ldarg_0);
        cursor.EmitDelegate<Func<Color, ModProjectile, Color>>((original, projectile) =>
            ScaleProjectile(original, projectile, ExtendedDrawTarget.EndogenesisGlow, site));
        Mod.Logger.Info("[OTC][ENDO] status=Matched target=" + site + ".PostDraw id=" +
            ExtendedDrawRegistry.Describe(ExtendedDrawTarget.EndogenesisGlow).Id);
    }

    private void Install(ExtendedDrawTarget target, Func<MethodInfo> find, ILContext.Manipulator edit)
    {
        try
        {
            MethodInfo method = find();
            if (method == null)
            {
                Unavailable(target, "target unavailable");
                return;
            }
            hooks.Add(new ILHook(method, il => edit(il)));
        }
        catch (Exception ex)
        {
            Unavailable(target, "hook unavailable: " + ex.GetType().Name);
        }
    }

    private static bool Call(Instruction instruction, string type, string name, string returns, params string[] parameters)
    {
        if (instruction.OpCode != OpCodes.Call || instruction.Operand is not MethodReference m ||
            m.HasThis || m.DeclaringType.FullName != type || m.Name != name ||
            m.ReturnType.FullName != returns || m.Parameters.Count != parameters.Length) return false;
        for (int i = 0; i < parameters.Length; i++)
            if (m.Parameters[i].ParameterType.FullName != parameters[i]) return false;
        return true;
    }

    private static bool Float(Instruction i, float value) => i.OpCode == OpCodes.Ldc_R4 &&
        i.Operand is float f && f == value;

    private void EditAres(ILContext il)
    {
        var body = il.Body.Instructions;
        var matches = new List<int>();
        for (int i = 0; i + 2 < body.Count; i++)
            if (Call(body[i], ColorType, "get_Cyan", ColorType) && Float(body[i + 1], 3f) &&
                Call(body[i + 2], "CalamityMod.CalamityUtils", "DrawLineBetter", "System.Void",
                    "Microsoft.Xna.Framework.Graphics.SpriteBatch", "Microsoft.Xna.Framework.Vector2",
                    "Microsoft.Xna.Framework.Vector2", ColorType, "System.Single"))
                matches.Add(i);
        if (matches.Count != 1) { Unmatched(ExtendedDrawTarget.Ares, matches.Count); return; }
        var cursor = new ILCursor(il) { Index = matches[0] + 1 };
        cursor.Emit(OpCodes.Ldarg_0);
        cursor.EmitDelegate<Func<Color, ModProjectile, Color>>(ScaleAres);
        Mod.Logger.Info("[OTC][EXT] Ares exact color site matched. status=Matched id=" + ExtendedDrawRegistry.Describe(ExtendedDrawTarget.Ares).Id);
    }

    private void EditTesla(ILContext il)
    {
        var body = il.Body.Instructions;
        var matches = new List<int>();
        int white = 0, draw = -1, drawCount = 0;
        for (int i = 0; i < body.Count; i++)
        {
            if (Call(body[i], ColorType, "get_White", ColorType)) white++;
            if (Call(body[i], ColorType, "op_Multiply", ColorType, ColorType, "System.Single")) matches.Add(i);
            if (body[i].OpCode == OpCodes.Call && body[i].Operand is MethodReference m &&
                !m.HasThis && m.DeclaringType.FullName == "Terraria.Main" &&
                m.Name == "EntitySpriteDraw" && m.ReturnType.FullName == "System.Void" &&
                m.Parameters.Count >= 4 && m.Parameters[3].ParameterType.FullName == ColorType)
            { draw = i; drawCount++; }
        }
        if (matches.Count != 1 || white != 1 || drawCount != 1 || matches[0] >= draw)
        { Unmatched(ExtendedDrawTarget.Tesla, matches.Count); return; }
        var cursor = new ILCursor(il) { Index = matches[0] + 1 };
        cursor.Emit(OpCodes.Ldarg_0);
        cursor.EmitDelegate<Func<Color, ModProjectile, Color>>(ScaleTesla);
        Mod.Logger.Info("[OTC][EXT] Tesla exact color site matched. status=Matched id=" + ExtendedDrawRegistry.Describe(ExtendedDrawTarget.Tesla).Id);
    }

    private static bool LoadLocal(Instruction i) => i.OpCode == OpCodes.Ldloc ||
        i.OpCode == OpCodes.Ldloc_S || i.OpCode == OpCodes.Ldloc_0 || i.OpCode == OpCodes.Ldloc_1 ||
        i.OpCode == OpCodes.Ldloc_2 || i.OpCode == OpCodes.Ldloc_3;

    private void EditInferno(ILContext il)
    {
        var body = il.Body.Instructions;
        var matches = new List<int>();
        for (int i = 0; i + 8 < body.Count; i++)
            if (Float(body[i], 0.8f) && Float(body[i + 1], 0f) &&
                LoadLocal(body[i + 2]) && LoadLocal(body[i + 3]) &&
                body[i + 4].OpCode == OpCodes.Sub &&
                Call(body[i + 5], "System.Math", "Abs", "System.Single", "System.Single") &&
                Float(body[i + 6], 10f) && body[i + 7].OpCode == OpCodes.Mul &&
                Call(body[i + 8], "Microsoft.Xna.Framework.MathHelper", "Lerp", "System.Single",
                    "System.Single", "System.Single", "System.Single"))
                matches.Add(i + 8);
        if (matches.Count != 1) { Unmatched(ExtendedDrawTarget.Inferno, matches.Count); return; }
        // Only scale vanilla's interpolated alpha; do not wrap the method.
        var cursor = new ILCursor(il) { Index = matches[0] + 1 };
        cursor.EmitDelegate<Func<float, float>>(ScaleInferno);
        Mod.Logger.Info("[OTC][EXT] Inferno exact alpha site matched. status=Matched id=" + ExtendedDrawRegistry.Describe(ExtendedDrawTarget.Inferno).Id);
    }

    private void Unavailable(ExtendedDrawTarget target, string detail) =>
        Mod.Logger.Warn("[OTC][EXT] " + target + " status=Unsupported id=" +
            ExtendedDrawRegistry.Describe(target).Id + " " + detail + "; original drawing retained.");

    private void Unmatched(ExtendedDrawTarget target, int count) =>
        Unavailable(target, "unexpected IL (matches=" + count + ")");

    private static string Protection(ModProjectile projectile, OpacityConfig config)
    {
        var p = projectile?.Projectile;
        if (p == null || !p.active || p.hostile || !p.friendly ||
            p.type <= 0 || p.type >= ProjectileLoader.ProjectileCount) return "Protected";
        OpacityRuleCache.PrepareProjectiles(config);
        return OpacityRuleCache.IsExcludedProjectile(p.type) ? "Excluded" : null;
    }

    private Color ScaleAres(Color original, ModProjectile projectile) =>
        ScaleProjectile(original, projectile, ExtendedDrawTarget.Ares);

    private Color ScaleTesla(Color original, ModProjectile projectile) =>
        ScaleProjectile(original, projectile, ExtendedDrawTarget.Tesla);

    private Color ScaleProjectile(Color original, ModProjectile projectile, ExtendedDrawTarget target, string site = null)
    {
        if (Main.gameMenu) return original;
        var config = ModContent.GetInstance<OpacityConfig>();
        if (!config.Enabled) return original;
        var decision = ExtendedDrawRegistry.Resolve(target, config, Protection(projectile, config));
        Observe(config, target, decision, site);
        int opacity = decision.Opacity;
        return opacity == 100 ? original : opacity == 0 ? Color.Transparent : original * (opacity / 100f);
    }

    private float ScaleInferno(float original)
    {
        if (Main.gameMenu) return original;
        var config = ModContent.GetInstance<OpacityConfig>();
        if (!config.Enabled) return original;
        var decision = ExtendedDrawRegistry.Resolve(ExtendedDrawTarget.Inferno, config);
        Observe(config, ExtendedDrawTarget.Inferno, decision);
        return ExtendedDrawPolicy.Scale(original, decision.Opacity);
    }

    private void Observe(OpacityConfig config, ExtendedDrawTarget target, ExtendedDrawDecision decision, string site = null)
    {
        if (!config.DebugMode) return;
        ulong tick = Main.GameUpdateCount;
        var key = (target, decision.Reason, site);
        if (samples.TryGetValue(key, out var last) &&
            (last.Value == decision || (tick >= last.Tick && tick - last.Tick < 120))) return;
        samples[key] = (decision, tick);
        string prefix = site == null ? "[OTC][EXT] " + target : "[OTC][ENDO] target=" + site + ".PostDraw";
        Mod.Logger.Info(prefix + " status=Matched id=" + ExtendedDrawRegistry.Describe(target).Id +
            " decision=" + decision.Reason + " basis=" + decision.Basis + "% globalScale=" + decision.GlobalScale +
            "% scaleApplied=" + decision.ScaleApplied + " syncEnabled=" + config.SyncGlobalOpacity +
            " effective=" + decision.Opacity + "% tick=" + tick + " (relative; matched draw site)");
    }

    // Identity-only investigation: no draw interception, texture matching, or
    // change to the guardian's gameplay or classification. Inspect only local
    // active projectiles from the two relevant sources, once per type/world.
    public override void PostUpdateEverything()
    {
        if (Main.dedServ || Main.gameMenu) return;
        var config = ModContent.GetInstance<OpacityConfig>();
        if (!config.DebugMode || !config.GuardianDrawProbe) GuardianDrawProbe.Reset();
        if (!config.DebugMode)
        {
            samples.Clear();
            guardianTypes.Clear();
            guardianScanned = false;
            return;
        }
        ulong now = Main.GameUpdateCount;
        if (guardianScanned && now >= lastGuardianScan && now - lastGuardianScan < 120) return;
        guardianScanned = true;
        lastGuardianScan = now;
        if (guardianTypes.Count >= 64) return;
        for (int i = 0; i < Main.maxProjectiles && guardianTypes.Count < 64; i++)
        {
            var p = Main.projectile[i];
            if (p == null || !p.active || p.owner != Main.myPlayer ||
                p.type <= 0 || p.type >= ProjectileLoader.ProjectileCount) continue;
            bool native = p.type == ProjectileID.StardustGuardian || p.type == ProjectileID.StardustGuardianExplosion;
            var modProjectile = p.ModProjectile;
            if (!native && modProjectile?.Mod.Name != "ZenithArmor") continue;
            if (!guardianTypes.Add(p.type)) continue;
            string id = native ? (p.type == ProjectileID.StardustGuardian ?
                "Terraria/StardustGuardian" : "Terraria/StardustGuardianExplosion") : modProjectile.FullName;
            string classification = "Unavailable";
            if (p.TryGetGlobalProjectile<OpacityProjectile>(out var global))
            {
                int opacity = global.Resolve(p, config, out var category);
                classification = category + " effective=" + opacity + "%";
            }
            Mod.Logger.Info("[OTC][GUARDIAN] candidate=" + id + " type=" + p.type +
                " minion=" + p.minion + " friendly=" + p.friendly + " hostile=" + p.hostile +
                " category=" + classification + " (identity only; not final draw)");
        }
    }

    private void ResetSamples()
    {
        samples.Clear();
        guardianTypes.Clear();
        guardianScanned = false;
        lastGuardianScan = 0;
        GuardianDrawProbe.Reset();
    }

    public override void OnWorldLoad() => ResetSamples();
    public override void OnWorldUnload() => ResetSamples();
    public override void Unload()
    {
        for (int i = hooks.Count - 1; i >= 0; i--)
        {
            var hook = hooks[i];
            try { hook.Dispose(); }
            catch (Exception ex) { Mod.Logger.Warn("[OTC][EXT] dispose: " + ex.GetType().Name); }
        }
        hooks.Clear();
        ResetSamples();
    }
}
