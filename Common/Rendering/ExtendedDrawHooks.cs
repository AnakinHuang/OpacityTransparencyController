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
    // Exact registered types. Custom color targets also require a matched callback.
    private static readonly Dictionary<int, ExtendedDrawTarget> compatibilityTypes = new();

    internal static bool TryCompatibilityTarget(Projectile p, out ExtendedDrawTarget target)
    {
        target = ExtendedDrawTarget.None;
        return p != null && p.active && p.friendly && !p.hostile &&
            p.owner >= 0 && p.owner < Main.maxPlayers && Main.player[p.owner].active &&
            compatibilityTypes.TryGetValue(p.type, out target);
    }
    private ulong lastGuardianScan;
    private bool guardianScanned;

    public override void PostSetupContent()
    {
        if (Main.dedServ) return;
        Install(ExtendedDrawTarget.Inferno, () => typeof(Main).GetMethod("DrawInfernoRings", Methods,
            null, Type.EmptyTypes, null), EditInferno);
        if (!ModLoader.TryGetMod("CalamityMod", out var calamity))
        {
            Unavailable(ExtendedDrawTarget.Ares, "mod not loaded");
            Unavailable(ExtendedDrawTarget.Tesla, "mod not loaded");
            EndogenesisUnavailable("EndoCooperBody", "mod not loaded");
            EndogenesisUnavailable("EndoCooperLimbs", "mod not loaded");
            return;
        }
        RegisterAresArms();
        Install(ExtendedDrawTarget.Ares, () =>
        {
            if (!ModContent.TryFind<ModProjectile>("CalamityMod", "ExoskeletonTeslaCannon", out var cannon)) return null;
            Type type = cannon.GetType().BaseType;
            if (type?.FullName != "CalamityMod.Projectiles.Summon.SmallAresArms.ExoskeletonCannon") return null;
            return type.GetMethod("DrawLimbs", Methods, null, Type.EmptyTypes, null);
        }, EditAres);
        Install(ExtendedDrawTarget.AresBody, () =>
            calamity.Code?.GetType("CalamityMod.CalPlayer.CalamityPlayer")?.GetMethod(
                nameof(ModPlayer.FrameEffects), Methods & ~BindingFlags.Static, null, Type.EmptyTypes, null), EditAresBody);
        Install(ExtendedDrawTarget.Tesla, () =>
        {
            if (!ModContent.TryFind<ModProjectile>("CalamityMod", "TeslaAura", out var aura)) return null;
            Type type = aura.GetType();
            if (type.FullName != "CalamityMod.Projectiles.Typeless.TeslaAura") return null;
            return type.GetMethod("PreDraw", Methods, null, new[] { typeof(Color).MakeByRefType() }, null);
        }, EditTesla);
        InstallEndogenesis("EndoCooperBody");
        InstallEndogenesis("EndoCooperLimbs");
        InstallEndoBeam();
        InstallCompatibility();
        InstallProfanedGuardians();
    }

    // Exact type, declared callback, expected draw inventory, source anchors,
    // and recognized signature. No global drawing detour. Each callback is
    // all-or-nothing: validate every site before changing a single instruction.
    private void InstallCompatibility()
    {
        const string particles = "CalamityMod/Particles/";
        const string typeless = "CalamityMod/Projectiles/Typeless/";
        const string summon = "CalamityMod/Projectiles/Summon/";
        const string eye1 = "CalamityMod/ExtraTextures/ArianeAndElsterBlink_FirstEye";
        const string eye2 = "CalamityMod/ExtraTextures/ArianeAndElsterBlink_SecondEye";
        InstallColorSites(ExtendedDrawTarget.NebulaStar, "Typeless", "NebulaStar", true, 1, false, typeless + "NebulaStarGlow");
        InstallColorSites(ExtendedDrawTarget.BlunderBoosterAura, "Typeless", "BlunderBoosterAura", false, 1, false);
        InstallColorSites(ExtendedDrawTarget.AmuletEnergy, "Typeless", "AmuletEnergy", false, 1, false, particles + "BloomCircle");
        InstallColorSites(ExtendedDrawTarget.PlaguePulse, "Typeless", "PlaguePulse", false, 3, false, particles + "SoftRoundExplosion", particles + "BloomCircle");
        InstallColorSites(ExtendedDrawTarget.CosmicViperSummon, "Summon", "CosmicViperSummon", true, 1, false, summon + "CosmicViperGlow");
        InstallColorSites(ExtendedDrawTarget.BlackHawkSummon, "Summon", "BlackHawkSummon", true, 1, false, summon + "BlackHawkGlow");
        InstallColorSites(ExtendedDrawTarget.GodKiller, "Typeless", "GodKiller", true, 1, false, typeless + "GodKillerGlow");
        InstallColorSites(ExtendedDrawTarget.DiamondOfTheDeepProjectile, "Typeless", "DiamondOfTheDeepProjectile", false, 8, false, particles + "BloomCircle", particles + "BloomRing");
        InstallColorSites(ExtendedDrawTarget.TransformerAura, "Typeless", "TransformerAura", false, 5, false, particles + "BloomRingThinLarge", particles + "BloomCircle", particles + "Light");
        InstallColorSites(ExtendedDrawTarget.TransformerBlob, "Typeless", "TransformerBlob", false, 3, false, "CalamityMod/Items/Accessories/TheTransformer", particles + "BloomCircle");
        InstallColorSites(ExtendedDrawTarget.LiliesOfFinalityAriane, "Summon", "LiliesOfFinalityAriane", false, 4, true, eye1, eye2);
        InstallColorSites(ExtendedDrawTarget.LiliesOfFinalityElster, "Summon", "LiliesOfFinalityElster", false, 3, true, eye1, eye2);
    }

    // DrawLimbs supplies only the cyan line color directly. Each cannon,
    // shoulder, segment and glow gets its color through Projectile.GetAlpha.
    private void RegisterAresArms()
    {
        const string prefix = "CalamityMod.Projectiles.Summon.SmallAresArms.";
        foreach (string name in new[] { "ExoskeletonPlasmaCannon", "ExoskeletonTeslaCannon",
            "ExoskeletonLaserCannon", "ExoskeletonGaussNukeCannon" })
        {
            if (ModContent.TryFind<ModProjectile>("CalamityMod", name, out var cannon) &&
                cannon.GetType().FullName == prefix + name &&
                cannon.GetType().BaseType?.FullName == prefix + "ExoskeletonCannon")
                compatibilityTypes[cannon.Type] = ExtendedDrawTarget.Ares;
            else
                Unavailable(ExtendedDrawTarget.Ares, name + " unavailable");
        }
    }

    // These six projectiles already use Projectile.GetAlpha for their sprites
    // and trails. Only the orbiting rocks and the ray supply their own colors.
    private void InstallProfanedGuardians()
    {
        const ExtendedDrawTarget group = ExtendedDrawTarget.ProfanedGuardians;
        foreach (string name in new[] { "MiniGuardianAttack", "MiniGuardianDefense", "MiniGuardianHealer",
            "MiniGuardianSpear", "MiniGuardianFireball", "MiniGuardianFireballSplit" })
        {
            if (ModContent.TryFind<ModProjectile>("CalamityMod", name, out var projectile) &&
                projectile.GetType().FullName == "CalamityMod.Projectiles.Summon." + name)
            {
                compatibilityTypes[projectile.Type] = group;
                Mod.Logger.Info("[OTC][COMPAT] status=Matched target=" + name + " source=GetAlpha");
            }
            else Unavailable(group, name + " unavailable");
        }
        InstallColorSites(group, "Summon", "MiniGuardianRock", false, 2, true);
        InstallColorSites(group, "Summon", "MiniGuardianHolyRay", false, 3, false);
    }

    // A rock's flying trail already uses GetAlpha. Its other branch draws
    // White * mult. The ray uses one color for all three segments. Edit the
    // single color source in each callback, never the shared shader or batch.
    private bool EditGuardianColor(ILContext il, bool rock)
    {
        var body = il.Body.Instructions;
        int site = -1, sites = 0, alpha = -1, alphaCalls = 0, first = -1, last = -1, draws = 0;
        for (int i = 0; i < body.Count; i++)
        {
            if (body[i].Operand is not MethodReference m) continue;
            if (m.DeclaringType.FullName == "Terraria.Projectile" && m.Name == "GetAlpha")
            { alpha = i; alphaCalls++; }
            if (m.DeclaringType.FullName == "Microsoft.Xna.Framework.Graphics.SpriteBatch" && m.Name == "Draw")
            {
                if (!m.HasThis || m.Parameters.Count != 9 || m.Parameters[3].ParameterType.FullName != ColorType)
                    return false;
                if (draws++ == 0) first = i;
                last = i;
            }
            if (i < 2 || !Call(body[i], ColorType, "op_Multiply", ColorType, ColorType, "System.Single")) continue;
            if (rock ? Call(body[i - 2], ColorType, "get_White", ColorType) && LoadLocal(body[i - 1])
                     : Float(body[i - 1], 0.9f) && body[i - 2].Operand is MethodReference source &&
                       source.DeclaringType.FullName == "CalamityMod.NPCs.Providence.ProvUtils" &&
                       source.Name == "GetColorBasedOnEnrage" && source.ReturnType.FullName == ColorType)
            { site = i; sites++; }
        }
        if (il.Body.ExceptionHandlers.Count != 0 || sites != 1 ||
            (rock ? draws != 2 || alphaCalls != 1 || alpha >= first || first >= site || site >= last
                  : draws != 3 || alphaCalls != 0 || site >= first)) return false;
        foreach (var instruction in body)
            if (BranchTargets(instruction, body[site + 1])) return false;
        var cursor = new ILCursor(il) { Index = site + 1 };
        cursor.Emit(OpCodes.Ldarg_0);
        cursor.EmitDelegate<Func<Color, ModProjectile, Color>>((color, modProjectile) =>
            TryCompatibilityTarget(modProjectile?.Projectile, out var target) &&
            target == ExtendedDrawTarget.ProfanedGuardians
                ? ScaleProjectile(color, modProjectile, target, rock ? "Rock" : "Ray") : color);
        return true;
    }

    private void InstallColorSites(ExtendedDrawTarget target, string group, string name, bool post,
        int expectedDraws, bool skipNativeFirst, params string[] anchors)
    {
        string methodName = post ? "PostDraw" : "PreDraw";
        try
        {
            if (!ModContent.TryFind<ModProjectile>("CalamityMod", name, out var projectile) ||
                projectile.GetType().FullName != "CalamityMod.Projectiles." + group + "." + name)
            { Unavailable(target, "target unavailable"); return; }
            var method = projectile.GetType().GetMethod(methodName, Methods, null,
                new[] { post ? typeof(Color) : typeof(Color).MakeByRefType() }, null);
            if (method == null || method.IsStatic || method.ReturnType != (post ? typeof(void) : typeof(bool)))
            { Unavailable(target, "callback unavailable"); return; }
            bool matched = false, installed = false;
            void PublishMatch()
            {
                if (!matched)
                {
                    compatibilityTypes.Remove(projectile.Type);
                    return;
                }
                compatibilityTypes[projectile.Type] = target;
                Mod.Logger.Info("[OTC][COMPAT] status=Matched target=" + name + "." + methodName +
                    " sites=" + (target == ExtendedDrawTarget.ProfanedGuardians ? 1 : expectedDraws - (skipNativeFirst ? 1 : 0)) + " id=" + ExtendedDrawRegistry.Describe(target).Id);
            }
            var hook = new ILHook(method, il =>
            {
                if (target == ExtendedDrawTarget.ProfanedGuardians)
                {
                    matched = EditGuardianColor(il, name == "MiniGuardianRock");
                    if (!matched) Unavailable(target, name + " unexpected color flow");
                }
                else matched = EditColorSites(il, target, expectedDraws, skipNativeFirst, anchors);
                // RuntimeDetour can reapply manipulators when another hook
                // changes. Never retain a stale matched classification.
                if (installed) PublishMatch();
            });
            hooks.Add(hook);
            installed = true;
            PublishMatch();
        }
        catch (Exception ex) { Unavailable(target, "hook unavailable: " + ex.GetType().Name); }
    }

    private static bool SupportedSpriteDraw(Instruction instruction, out MethodReference method)
    {
        method = instruction.Operand as MethodReference;
        if (method == null || instruction.OpCode != OpCodes.Call || method.HasThis ||
            method.DeclaringType.FullName != "Terraria.Main" || method.Name != "EntitySpriteDraw" ||
            method.ReturnType.FullName != "System.Void" || method.Parameters.Count is not (8 or 9)) return false;
        string P(int i) => ((MethodReference)instruction.Operand).Parameters[i].ParameterType.FullName;
        return P(0) == "Microsoft.Xna.Framework.Graphics.Texture2D" &&
            P(1) == "Microsoft.Xna.Framework.Vector2" &&
            P(2) == "System.Nullable`1<Microsoft.Xna.Framework.Rectangle>" &&
            P(3) == ColorType && P(4) == "System.Single" &&
            P(5) == "Microsoft.Xna.Framework.Vector2" &&
            (P(6) is "System.Single" or "Microsoft.Xna.Framework.Vector2") &&
            P(7) == "Microsoft.Xna.Framework.Graphics.SpriteEffects" &&
            (method.Parameters.Count == 8 || P(8) is "System.Single" or "System.Int32");
    }

    private bool EditColorSites(ILContext il, ExtendedDrawTarget target, int expectedDraws,
        bool skipNativeFirst, string[] anchors)
    {
        var body = il.Body.Instructions;
        var draws = new List<Instruction>();
        var nativeAlpha = new List<int>();
        var seen = new HashSet<string>(StringComparer.Ordinal);
        if (il.Body.ExceptionHandlers.Count != 0)
        { Unavailable(target, "unexpected exception regions"); return false; }
        for (int i = 0; i < body.Count; i++)
        {
            var instruction = body[i];
            if (instruction.OpCode == OpCodes.Ldstr && instruction.Operand is string asset) seen.Add(asset);
            if (instruction.Operand is not MethodReference m) continue;
            // tOptimization 0.41.1 substitutes exactly this static getter for
            // NebulaStar's glow asset request. Still validate the draw itself.
            if (target == ExtendedDrawTarget.NebulaStar && instruction.OpCode == OpCodes.Call &&
                m.DeclaringType.FullName == "tOptimization.Patches.NebulaStarDrawCachePatch" &&
                m.Name == "GetGlowTexture" && !m.HasThis && m.Parameters.Count == 0 &&
                m.ReturnType.FullName == "Microsoft.Xna.Framework.Graphics.Texture2D")
                seen.Add("CalamityMod/Projectiles/Typeless/NebulaStarGlow");
            if (m.DeclaringType.FullName == "Terraria.Projectile" && m.Name == "GetAlpha")
            {
                if (!m.HasThis || m.ReturnType.FullName != ColorType || m.Parameters.Count != 1 ||
                    m.Parameters[0].ParameterType.FullName != ColorType)
                { Unavailable(target, "unexpected GetAlpha signature"); return false; }
                nativeAlpha.Add(i);
            }
            if (m.DeclaringType.FullName == "Terraria.Main" && m.Name == "EntitySpriteDraw")
            {
                if (!SupportedSpriteDraw(instruction, out _))
                { Unavailable(target, "unexpected sprite draw overload"); return false; }
                draws.Add(instruction);
            }
            else if ((m.DeclaringType.FullName == "Microsoft.Xna.Framework.Graphics.SpriteBatch" && m.Name == "Draw") ||
                m.Name == "DrawAfterimagesCentered" || m.Name == "RenderTrail")
            { Unavailable(target, "additional draw path"); return false; }
        }
        if (draws.Count != expectedDraws || nativeAlpha.Count != (skipNativeFirst ? 1 : 0) ||
            (skipNativeFirst && nativeAlpha[0] >= body.IndexOf(draws[0])))
        { Unavailable(target, "unexpected draw inventory"); return false; }
        foreach (var asset in anchors)
            if (!seen.Contains(asset))
            { Unavailable(target, "missing texture anchor"); return false; }
        // The one target without a literal asset has the same source shape as
        // TeslaAura: white multiplied by the native visibility scalar.
        if (target == ExtendedDrawTarget.BlunderBoosterAura)
        {
            int white = 0, multiply = 0;
            foreach (var instruction in body)
            {
                if (Call(instruction, ColorType, "get_White", ColorType)) white++;
                if (Call(instruction, ColorType, "op_Multiply", ColorType, ColorType, "System.Single")) multiply++;
            }
            if (white != 1 || multiply != 1)
            { Unavailable(target, "unexpected aura color"); return false; }
        }
        // ILContext normally exposes incoming branches as ILLabels. Raw
        // branch operands are not retargetable by the cursor label API.
        // Accept normal labeled joins, but fail closed for raw branch targets.
        foreach (var instruction in body)
        {
            if (instruction.Operand is Instruction raw && draws.Contains(raw))
            { Unavailable(target, "raw branch directly into draw"); return false; }
            if (instruction.Operand is Instruction[] raws)
                foreach (var rawTarget in raws)
                    if (draws.Contains(rawTarget))
                    { Unavailable(target, "raw switch directly into draw"); return false; }
        }

        // At this exact call site all arguments have already been evaluated.
        // Spill ONLY the typed suffix following Color; transform Color, then
        // reload in original order. The texture, geometry, random calls, branch
        // flow, and original call instruction are unchanged. Skip the already
        // GetAlpha-scaled first sprite in each of the two Lilies callbacks.
        for (int i = draws.Count - 1; i >= (skipNativeFirst ? 1 : 0); i--)
        {
            var draw = draws[i];
            var method = (MethodReference)draw.Operand;
            var suffix = new VariableDefinition[method.Parameters.Count - 4];
            for (int p = 4; p < method.Parameters.Count; p++)
            {
                var local = new VariableDefinition(il.Body.Method.Module.ImportReference(method.Parameters[p].ParameterType));
                il.Body.Variables.Add(local);
                suffix[p - 4] = local;
            }
            // Every incoming labeled branch must execute the same color edit,
            // including ternary SpriteEffects arguments in Diamond of the Deep.
            var cursor = new ILCursor(il);
            cursor.Goto(draw, MoveType.AfterLabel);
            for (int p = suffix.Length - 1; p >= 0; p--) cursor.Emit(OpCodes.Stloc, suffix[p]);
            cursor.Emit(OpCodes.Ldarg_0);
            cursor.EmitDelegate<Func<Color, ModProjectile, Color>>((original, projectile) =>
                TryCompatibilityTarget(projectile?.Projectile, out var current) && current == target
                    ? ScaleProjectile(original, projectile, target) : original);
            foreach (var local in suffix) cursor.Emit(OpCodes.Ldloc, local);
        }
        return true;
    }

    // Each exact projectile owns its own glow draw and exclusion decision.
    private void InstallEndoBeam()
    {
        Install(ExtendedDrawTarget.EndogenesisAttacks, () =>
        {
            if (!ModContent.TryFind<ModProjectile>("CalamityMod", "EndoBeam", out var beam) ||
                beam.GetType().FullName != "CalamityMod.Projectiles.Summon.EndoBeam") return null;
            return beam.GetType().GetMethod(nameof(ModProjectile.PreDraw), Methods & ~BindingFlags.Static,
                null, new[] { typeof(Color).MakeByRefType() }, null);
        }, EditEndoBeam);
    }

    // The beam bypasses Projectile.GetAlpha. Its cap, repeating segment
    // and tip all read the same Color local. Tint once, outside the loop.
    private void EditEndoBeam(ILContext il)
    {
        var code = il.Body.Instructions;
        int color = -1, slot = -1, loads = 0, draws = 0;
        for (int i = 0; i < code.Count; i++)
        {
            var op = code[i];
            if (Call(op, ColorType, "op_Multiply", ColorType, ColorType, "System.Single"))
            {
                if (color >= 0 || i + 1 >= code.Count || !code[i + 1].MatchStloc(out slot))
                { color = -1; break; }
                color = i;
            }
            if (op.MatchLdloc(out int index) && index == slot) loads++;
            if (op.Operand is MethodReference method)
            {
                if (method.Name == "GetAlpha") { color = -1; break; }
                if (method.DeclaringType.FullName == "Terraria.Main" && method.Name == "EntitySpriteDraw")
                {
                    draws++;
                    if (loads != draws) { color = -1; break; }
                }
            }
        }
        if (color < 0 || loads != 3 || draws != 3 || il.Body.ExceptionHandlers.Count != 0)
        {
            Unavailable(ExtendedDrawTarget.EndogenesisAttacks, "unexpected EndoBeam color/draw sequence");
            return;
        }
        var cursor = new ILCursor(il) { Index = color + 1 };
        cursor.Emit(OpCodes.Ldarg_0);
        cursor.EmitDelegate<Func<Color, ModProjectile, Color>>(EndoBeamColor);
        Mod.Logger.Info("[OTC][ENDO] status=Matched target=EndoBeam.PreDraw passes=3");
    }

    internal static Color EndoBeamColor(Color original, ModProjectile beam)
    {
        var shot = beam.Projectile;
        if (shot == null || !shot.active || !ZeroOpacityDrawing.IsEndogenesisAttack(shot.type) ||
            !shot.TryGetGlobalProjectile<OpacityProjectile>(out var global) || !global.IsPlayerEffect(shot))
            return original;
        int opacity = global.ResolveForDraw(shot, ModContent.GetInstance<OpacityConfig>());
        return opacity == 100 ? original : original * (opacity / 100f);
    }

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

    // Calamity chooses the Ares body after the game has selected armor/vanity.
    // Keep that selection under a faded mech. Leave ArmExists and the actual
    // equipment untouched. Only the proposed visual slot can change here.
    private void EditAresBody(ILContext il)
    {
        if (!TryEditAresBody(il))
        {
            Unavailable(ExtendedDrawTarget.AresBody, "unexpected FrameEffects body assignment");
            return;
        }
        Mod.Logger.Info("[OTC][ARES-BODY] status=Matched FrameEffects body assignment");
    }

    private static bool TryEditAresBody(ILContext il)
    {
        const string weapon = "CalamityMod.Items.Weapons.Summon.AresExoskeleton";
        var code = il.Body.Instructions;
        // MonoMod may expose an instance method as a static dynamic method
        // whose first argument is the original "this".
        const string owner = "CalamityMod.CalPlayer.CalamityPlayer";
        if (il.Method.ReturnType.FullName != "System.Void") return false;
        if (il.Method.HasThis
            ? il.Method.Parameters.Count != 0 || il.Method.DeclaringType.FullName != owner
            : il.Method.Parameters.Count != 1 || il.Method.Parameters[0].ParameterType.FullName != owner)
            return false;
        int found = -1;
        for (int i = 0; i < code.Count; i++)
        {
            if (code[i].OpCode != OpCodes.Ldstr || !Equals(code[i].Operand, "AresExoskeleton")) continue;
            if (found >= 0 || i < 6 || i + 3 >= code.Count ||
                !Call(code[i-6], weapon, "ArmExists", "System.Boolean", "Terraria.Player") ||
                (code[i-5].OpCode != OpCodes.Brfalse && code[i-5].OpCode != OpCodes.Brfalse_S) ||
                code[i-4].OpCode != OpCodes.Ldarg_0 || !Getter(code[i-3], "get_Player", "Terraria.Player") ||
                code[i-2].OpCode != OpCodes.Ldarg_0 || !Getter(code[i-1], "get_Mod", "Terraria.ModLoader.Mod") ||
                !code[i+1].MatchLdcI4((int)EquipType.Body) ||
                !Call(code[i+2], "Terraria.ModLoader.EquipLoader", "GetEquipSlot", "System.Int32",
                    "Terraria.ModLoader.Mod", "System.String", "Terraria.ModLoader.EquipType") ||
                code[i+3].OpCode != OpCodes.Stfld || code[i+3].Operand is not FieldReference field ||
                field.Name != "body" || field.DeclaringType.FullName != "Terraria.Player" ||
                field.FieldType.FullName != "System.Int32") return false;
            found = i + 3;
        }
        if (found < 0) return false;
        foreach (var instruction in code)
            for (int j = found - 7; j <= found; j++)
                if (BranchTargets(instruction, code[j])) return false;

        // Stack: destination Player, proposed slot. Replace only the slot.
        var cursor = new ILCursor(il) { Index = found };
        cursor.Emit(OpCodes.Ldarg_0);
        cursor.EmitDelegate<Func<int, ModPlayer, int>>(SelectAresBody);
        return true;

        static bool Getter(Instruction instruction, string name, string result) =>
            (instruction.OpCode == OpCodes.Call || instruction.OpCode == OpCodes.Callvirt) &&
            instruction.Operand is MethodReference method && method.HasThis && method.Name == name &&
            method.Parameters.Count == 0 && method.ReturnType.FullName == result;
    }

    private static int SelectAresBody(int proposed, ModPlayer source)
    {
        if (Main.dedServ || Main.gameMenu || proposed <= 0 || source?.Player is not { active: true } player ||
            player.isDisplayDollOrInanimate) return proposed;
        var config = ModContent.GetInstance<OpacityConfig>();
        if (config == null || !config.Enabled || player.body == proposed) return proposed;
        var body = EquipLoader.GetEquipTexture(EquipType.Body, proposed);
        if (body?.Item is not { } item ||
            ExtendedDrawRegistry.AresBody(config, item.Mod?.Name, item.Name, body.Name) is not { Opacity: < 100 } decision)
            return proposed;
        OpacityRuleCache.PrepareEquipment(config);
        if (OpacityRuleCache.IsExcludedEquipment(EquipType.Body, proposed) || OpacityRuleCache.IsExcludedWeapon(item.Type))
            return proposed;
        // Vanity previews can evaluate the frame more than once between updates.
        if (decision.Opacity == 0)
        {
            if (player.TryGetModPlayer<EquipmentAppearancePlayer>(out var previous))
                previous.AresOverlay = default;
            return player.body;
        }

        if (ModContent.GetInstance<AppearanceDrawHooks>()?.AttachedAvailable != true ||
            !player.TryGetModPlayer<EquipmentAppearancePlayer>(out var appearance) ||
            !AresBodyOverlay.TryCreate(proposed, player.body, decision.Opacity, out var overlay))
            return proposed;

        appearance.AresOverlay = overlay;
        return player.body;
    }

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
        // The native loop updates flameRingScale and flameRingRot even when
        // the ring is hidden. Only skip its three sprite submissions.
        // Offsets are relative to the validated Lerp call. Reject any edit
        // to the loop body layout and fall back to the original color hook.
        int alpha = matches[0], first = alpha - 27, last = alpha + 48;
        bool knownLoop = first > 0 && last + 1 < body.Count &&
            body[first - 1].MatchStfld<Player>(nameof(Player.flameRingRot)) &&
            body[first].MatchLdcI4(0) && body[first + 1].MatchStloc(out int index) &&
            BranchTargets(body[first + 2], body[last - 2]) && body[last - 2].MatchLdloc(index) &&
            body[last - 1].MatchLdcI4(3) && BranchTargets(body[last], body[first + 3]) &&
            body[last + 1].MatchLdloc(0) && body[alpha + 2].MatchLdsfld<Main>(nameof(Main.spriteBatch)) &&
            body[alpha + 3].Operand is FieldReference texture && texture.Name == "FlameRing" &&
            body[alpha + 41].Operand is MethodReference draw && draw.Name == "Draw" &&
            draw.DeclaringType.FullName == "Microsoft.Xna.Framework.Graphics.SpriteBatch";
        if (knownLoop)
        {
            for (int i = first; i <= last; i++)
            {
                var instruction = body[i];
                if (instruction.OpCode == OpCodes.Stfld || instruction.OpCode == OpCodes.Stsfld ||
                    (instruction.Operand is MethodReference call &&
                     call.Name is not ("Abs" or "Lerp" or "get_Value" or "get_Center" or "op_Subtraction" or ".ctor" or "Draw")))
                {
                    knownLoop = false;
                    break;
                }
            }
        }
        var interpolation = body[alpha];
        if (knownLoop)
        {
            var gate = new ILCursor(il);
            gate.Goto(body[first], MoveType.AfterLabel);
            var after = il.DefineLabel(body[last + 1]);
            gate.Emit(OpCodes.Ldloc_0);
            gate.EmitDelegate<Func<int, bool>>(SkipInferno);
            gate.Emit(OpCodes.Brtrue, after);
        }
        var cursor = new ILCursor(il);
        cursor.Goto(interpolation, MoveType.After);
        if (knownLoop)
        {
            cursor.Emit(OpCodes.Ldloc_0);
            cursor.EmitDelegate<Func<float, int, float>>(ScalePlayerInferno);
        }
        else cursor.EmitDelegate<Func<float, float>>(ScaleInferno);
        Mod.Logger.Info("[OTC][EXT] Inferno exact alpha site matched. status=Matched id=" +
            ExtendedDrawRegistry.Describe(ExtendedDrawTarget.Inferno).Id + " zeroLoop=" + knownLoop);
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
        if (config.ProtectCombatCues && (!p.TryGetGlobalProjectile<OpacityProjectile>(out var global) ||
            !global.IsPlayerEffect(p))) return "Protected";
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
        bool artifact = target == ExtendedDrawTarget.ProfanedGuardians &&
            ProfanedShieldDrawHooks.UsesArtifactRule(projectile.Projectile.owner, config);
        var decision = ExtendedDrawRegistry.Resolve(target, config, Protection(projectile, config), artifact);
        Observe(config, target, decision, site);
        int opacity = decision.Opacity;
        return opacity == 100 ? original : opacity == 0 ? Color.Transparent : original * (opacity / 100f);
    }

    private bool SkipInferno(int player)
    {
        if (Main.gameMenu || ZeroOpacityDrawing.PvpThreat(player)) return false;
        var config = ModContent.GetInstance<OpacityConfig>();
        if (!config.Enabled || !config.SkipZeroOpacityDraws) return false;
        var decision = ExtendedDrawRegistry.Resolve(ExtendedDrawTarget.Inferno, config);
        if (decision.Opacity != 0) return false;
        Observe(config, ExtendedDrawTarget.Inferno, decision);
        if (config.DebugMode) ZeroOpacityDrawing.ObserveRing();
        return true;
    }

    private float ScalePlayerInferno(float original, int player) =>
        ZeroOpacityDrawing.PvpThreat(player) && ModContent.GetInstance<OpacityConfig>().ProtectCombatCues
            ? original : ScaleInferno(original);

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
        compatibilityTypes.Clear();
        ResetSamples();
    }
}
