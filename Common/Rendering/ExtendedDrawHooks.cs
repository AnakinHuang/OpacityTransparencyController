using System;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.Xna.Framework;
using Mono.Cecil;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using MonoMod.RuntimeDetour;
using Terraria;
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
    private readonly Dictionary<string, (int Value, ulong Tick)> samples = new();

    public override void PostSetupContent()
    {
        if (Main.dedServ) return;
        Install("Inferno", () => typeof(Main).GetMethod("DrawInfernoRings", Methods,
            null, Type.EmptyTypes, null), EditInferno);
        if (!ModLoader.TryGetMod("CalamityMod", out _)) return;
        Install("Ares", () =>
        {
            if (!ModContent.TryFind<ModProjectile>("CalamityMod", "ExoskeletonTeslaCannon", out var cannon)) return null;
            Type type = cannon.GetType().BaseType;
            if (type?.FullName != "CalamityMod.Projectiles.Summon.SmallAresArms.ExoskeletonCannon") return null;
            return type.GetMethod("DrawLimbs", Methods, null, Type.EmptyTypes, null);
        }, EditAres);
        Install("Tesla", () =>
        {
            if (!ModContent.TryFind<ModProjectile>("CalamityMod", "TeslaAura", out var aura)) return null;
            Type type = aura.GetType();
            if (type.FullName != "CalamityMod.Projectiles.Typeless.TeslaAura") return null;
            return type.GetMethod("PreDraw", Methods, null, new[] { typeof(Color).MakeByRefType() }, null);
        }, EditTesla);
    }

    private void Install(string name, Func<MethodInfo> find, ILContext.Manipulator edit)
    {
        try
        {
            MethodInfo method = find();
            if (method == null)
            {
                Mod.Logger.Warn("[OTC][EXT] " + name + " target unavailable; original drawing retained.");
                return;
            }
            hooks.Add(new ILHook(method, il => edit(il)));
        }
        catch (Exception ex)
        {
            Mod.Logger.Warn("[OTC][EXT] " + name + " hook unavailable: " + ex.GetType().Name);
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
        if (matches.Count != 1) { Unmatched("Ares", matches.Count); return; }
        var cursor = new ILCursor(il) { Index = matches[0] + 1 };
        cursor.Emit(OpCodes.Ldarg_0);
        cursor.EmitDelegate<Func<Color, ModProjectile, Color>>(ScaleAres);
        Mod.Logger.Info("[OTC][EXT] Ares exact color site matched.");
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
        { Unmatched("Tesla", matches.Count); return; }
        var cursor = new ILCursor(il) { Index = matches[0] + 1 };
        cursor.Emit(OpCodes.Ldarg_0);
        cursor.EmitDelegate<Func<Color, ModProjectile, Color>>(ScaleTesla);
        Mod.Logger.Info("[OTC][EXT] Tesla exact color site matched.");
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
        if (matches.Count != 1) { Unmatched("Inferno", matches.Count); return; }
        // Only scale vanilla's interpolated alpha; do not wrap the method.
        var cursor = new ILCursor(il) { Index = matches[0] + 1 };
        cursor.EmitDelegate<Func<float, float>>(ScaleInferno);
        Mod.Logger.Info("[OTC][EXT] Inferno exact alpha site matched.");
    }

    private void Unmatched(string name, int count) =>
        Mod.Logger.Warn("[OTC][EXT] " + name + " unexpected IL (matches=" + count + "); original drawing retained.");

    private static bool Protected(ModProjectile projectile, OpacityConfig config)
    {
        var p = projectile?.Projectile;
        if (p == null || !p.active || p.hostile || !p.friendly ||
            p.type <= 0 || p.type >= ProjectileLoader.ProjectileCount) return true;
        OpacityRuleCache.PrepareProjectiles(config);
        return OpacityRuleCache.IsExcludedProjectile(p.type);
    }

    private Color ScaleAres(Color original, ModProjectile projectile) =>
        ScaleProjectile(original, projectile, true);

    private Color ScaleTesla(Color original, ModProjectile projectile) =>
        ScaleProjectile(original, projectile, false);

    private Color ScaleProjectile(Color original, ModProjectile projectile, bool ares)
    {
        var config = ModContent.GetInstance<OpacityConfig>();
        if (Main.gameMenu || !config.Enabled || !config.ExperimentalDrawingEnabled) return original;
        int opacity = ExtendedDrawPolicy.Resolve(config.Enabled, config.ExperimentalDrawingEnabled,
            Protected(projectile, config), ares ? config.ExperimentalAresOpacity : config.ExperimentalTeslaOpacity);
        Observe(config, ares ? "Ares" : "Tesla", opacity);
        return opacity == 100 ? original : opacity == 0 ? Color.Transparent : original * (opacity / 100f);
    }

    private float ScaleInferno(float original)
    {
        var config = ModContent.GetInstance<OpacityConfig>();
        if (Main.gameMenu || !config.Enabled || !config.ExperimentalDrawingEnabled) return original;
        int opacity = ExtendedDrawPolicy.Resolve(config.Enabled, config.ExperimentalDrawingEnabled, false,
            config.ExperimentalInfernoOpacity);
        Observe(config, "Inferno", opacity);
        return ExtendedDrawPolicy.Scale(original, opacity);
    }

    private void Observe(OpacityConfig config, string name, int opacity)
    {
        if (!config.DebugMode) { samples.Clear(); return; }
        ulong tick = Main.GameUpdateCount;
        if (samples.TryGetValue(name, out var last) &&
            (last.Value == opacity || (tick >= last.Tick && tick - last.Tick < 120))) return;
        samples[name] = (opacity, tick);
        Mod.Logger.Info("[OTC][EXT] " + name + " effective=" + opacity + "% (relative; matched draw site)");
    }

    public override void OnWorldLoad() => samples.Clear();
    public override void OnWorldUnload() => samples.Clear();
    public override void Unload()
    {
        for (int i = hooks.Count - 1; i >= 0; i--)
        {
            var hook = hooks[i];
            try { hook.Dispose(); }
            catch (Exception ex) { Mod.Logger.Warn("[OTC][EXT] dispose: " + ex.GetType().Name); }
        }
        hooks.Clear();
        samples.Clear();
    }
}
