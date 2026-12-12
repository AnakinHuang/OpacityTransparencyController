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

// Only the reviewed final composite color, never the mask, shared shader
// parameters, render targets, particle updates or SpriteBatch state.
public sealed class MetaballDrawHooks : ModSystem
{
    private const string Manager = "CalamityMod.Graphics.Metaballs.MetaballManager";
    private const string BaseType = "CalamityMod.Graphics.Metaballs.Metaball";
    private const string LayerType = "CalamityMod.Enums.GeneralDrawLayer";
    private const string ColorType = "Microsoft.Xna.Framework.Color";
    private const string BatchType = "Microsoft.Xna.Framework.Graphics.SpriteBatch";
    private const string TextureType = "Microsoft.Xna.Framework.Graphics.Texture2D";
    private const string VectorType = "Microsoft.Xna.Framework.Vector2";
    private const string RectType = "System.Nullable`1<Microsoft.Xna.Framework.Rectangle>";
    private const string EffectsType = "Microsoft.Xna.Framework.Graphics.SpriteEffects";

    private ILHook hook;
    private Type exactType;
    private int generatorType = -1;
    private bool sampled;
    private ExtendedDrawDecision lastDecision;
    private string lastReason;
    private ulong lastTick;

    public override void PostSetupContent()
    {
        if (Main.dedServ) return;
        try
        {
            if (!ModLoader.TryGetMod("CalamityMod", out var calamity))
            { Unsupported("mod not loaded"); return; }
            if (!MetaballOpacityPolicy.CandidateVersion(calamity.Version))
            { Unsupported("unreviewed version " + calamity.Version); return; }
            if (!ModContent.TryFind<ModProjectile>("CalamityMod", "VoidFieldGenerator", out var generator) ||
                generator.GetType().FullName != "CalamityMod.Projectiles.Typeless.VoidFieldGenerator")
            { Unsupported("generator unavailable"); return; }
            var assembly = generator.GetType().Assembly;
            Type baseType = assembly.GetType(BaseType);
            Type target = assembly.GetType(MetaballOpacityPolicy.TargetType);
            Type manager = assembly.GetType(Manager);
            Type layer = assembly.GetType(LayerType);
            if (baseType == null || target == null || target.BaseType != baseType ||
                manager == null || layer == null || !layer.IsEnum)
            { Unsupported("unexpected type contract"); return; }
            // Target must inherit the reviewed common shader preparation.
            var shader = target.GetMethod("PrepareShaderForTarget", new[] { typeof(int) });
            if (shader?.DeclaringType != baseType)
            { Unsupported("target shader override changed"); return; }
            var method = manager.GetMethod("DrawMetaballs", BindingFlags.NonPublic |
                BindingFlags.Static | BindingFlags.DeclaredOnly, null, new[] { layer }, null);
            if (method == null || method.ReturnType != typeof(void))
            { Unsupported("composite method unavailable"); return; }
            exactType = target;
            generatorType = generator.Type;
            hook = new ILHook(method, il => Edit(il));
        }
        catch (Exception ex)
        {
            exactType = null;
            generatorType = -1;
            Unsupported("hook unavailable: " + ex.GetType().Name);
        }
    }

    private void Unsupported(string detail) =>
        Mod.Logger.Info("[OTC][META] status=Unsupported id=" + MetaballOpacityPolicy.StableId +
            " " + detail + "; original drawing retained.");

    private static bool IsCall(Instruction i, string type, string name, bool instance,
        string returns, params string[] parameters)
    {
        if ((i.OpCode != OpCodes.Call && i.OpCode != OpCodes.Callvirt) ||
            i.Operand is not MethodReference m || m.HasThis != instance ||
            m.DeclaringType.FullName != type || m.Name != name ||
            m.ReturnType.FullName != returns || m.Parameters.Count != parameters.Length) return false;
        for (int n = 0; n < parameters.Length; n++)
            if (m.Parameters[n].ParameterType.FullName != parameters[n]) return false;
        return true;
    }

    private static int Local(Instruction i, bool store)
    {
        if (store)
        {
            if (i.OpCode == OpCodes.Stloc_0) return 0;
            if (i.OpCode == OpCodes.Stloc_1) return 1;
            if (i.OpCode == OpCodes.Stloc_2) return 2;
            if (i.OpCode == OpCodes.Stloc_3) return 3;
            if (i.OpCode != OpCodes.Stloc && i.OpCode != OpCodes.Stloc_S) return -1;
        }
        else
        {
            if (i.OpCode == OpCodes.Ldloc_0) return 0;
            if (i.OpCode == OpCodes.Ldloc_1) return 1;
            if (i.OpCode == OpCodes.Ldloc_2) return 2;
            if (i.OpCode == OpCodes.Ldloc_3) return 3;
            if (i.OpCode != OpCodes.Ldloc && i.OpCode != OpCodes.Ldloc_S) return -1;
        }
        return i.Operand is VariableDefinition v ? v.Index : -1;
    }

    // MonoMod replaces raw Cecil branch operands with ILLabel during Edit.
    private static Instruction BranchTarget(Instruction instruction) =>
        instruction.Operand is ILLabel label ? label.Target : instruction.Operand as Instruction;

    private static bool References(Instruction instruction, Instruction target)
    {
        if (ReferenceEquals(BranchTarget(instruction), target)) return true;
        if (instruction.Operand is ILLabel[] labels)
            foreach (var label in labels)
                if (ReferenceEquals(label.Target, target)) return true;
        if (instruction.Operand is Instruction[] targets)
            foreach (var other in targets)
                if (ReferenceEquals(other, target)) return true;
        return false;
    }

    private void Edit(ILContext il)
    {
        var body = il.Body.Instructions;
        var vars = il.Body.Variables;
        var prepares = new List<int>();
        var whites = new List<int>();
        var discos = new List<int>();
        var draws = new List<int>();
        int simple = 0, flipped = 0;
        for (int i = 0; i < body.Count; i++)
        {
            if (IsCall(body[i], BaseType, "PrepareShaderForTarget", true, "System.Void", "System.Int32"))
                prepares.Add(i);
            if (IsCall(body[i], ColorType, "get_White", false, ColorType)) whites.Add(i);
            if (IsCall(body[i], "Terraria.Main", "get_DiscoColor", false, ColorType)) discos.Add(i);
            if (IsCall(body[i], BatchType, "Draw", true, "System.Void", TextureType, VectorType, ColorType))
            { draws.Add(i); simple++; }
            else if (IsCall(body[i], BatchType, "Draw", true, "System.Void", TextureType, VectorType,
                RectType, ColorType, "System.Single", VectorType, "System.Single", EffectsType, "System.Single"))
            { draws.Add(i); flipped++; }
            else if (body[i].Operand is MethodReference m && m.DeclaringType.FullName == BatchType && m.Name == "Draw")
            { Unsupported("unexpected Draw overload"); return; }
        }
        if (prepares.Count != 1 || whites.Count != 1 || discos.Count != 1 ||
            simple != 1 || flipped != 3 || draws.Count != 4)
        { Unsupported("unexpected composite anchors"); return; }
        int prepare = prepares[0];
        int firstTint = Math.Min(whites[0], discos[0]), lastTint = Math.Max(whites[0], discos[0]);
        int store = lastTint + 1;
        if (prepare < 2 || store + 1 >= body.Count || prepare >= firstTint ||
            store >= draws[0] ||
            !IsCall(body[draws[0]], BatchType, "Draw", true, "System.Void", TextureType, VectorType, ColorType))
        { Unsupported("unexpected composite ordering"); return; }
        int receiver = Local(body[prepare - 2], false);
        int index = Local(body[prepare - 1], false);
        int color = Local(body[store], true);
        if (receiver < 0 || receiver >= vars.Count || vars[receiver].VariableType.FullName != BaseType ||
            index < 0 || index >= vars.Count || vars[index].VariableType.FullName != "System.Int32" ||
            color < 0 || color >= vars.Count || vars[color].VariableType.FullName != ColorType)
        { Unsupported("unexpected receiver/color locals"); return; }
        // Both white and disco paths must converge at this one store.
        if (firstTint + 2 != lastTint ||
            (body[firstTint + 1].OpCode != OpCodes.Br && body[firstTint + 1].OpCode != OpCodes.Br_S) ||
            !ReferenceEquals(BranchTarget(body[firstTint + 1]), body[store]))
        { Unsupported("unexpected tint merge"); return; }
        // The other arm must have exactly one conditional entry into its
        // getter; reject a direct jump past the store/injection point.
        int conditionalEntries = 0;
        for (int i = 0; i < body.Count; i++)
        {
            if (References(body[i], body[lastTint]))
            {
                if (i != firstTint - 1 ||
                    (body[i].OpCode != OpCodes.Brtrue && body[i].OpCode != OpCodes.Brtrue_S &&
                     body[i].OpCode != OpCodes.Brfalse && body[i].OpCode != OpCodes.Brfalse_S))
                { Unsupported("unexpected tint branch"); return; }
                conditionalEntries++;
            }
            if (References(body[i], body[store]) && i != firstTint + 1)
            { Unsupported("unexpected merge entry"); return; }
            if (References(body[i], body[store + 1]))
            { Unsupported("unexpected composite entry"); return; }
        }
        if (conditionalEntries != 1)
        { Unsupported("unexpected conditional tint entry"); return; }
        int writes = 0, reads = 0;
        for (int i = 0; i < body.Count; i++)
        {
            if (Local(body[i], true) == color) writes++;
            if (Local(body[i], false) == color) reads++;
        }
        if (writes != 1 || reads != 4)
        { Unsupported("unexpected tint uses"); return; }
        int start = store + 1;
        foreach (int draw in draws)
        {
            int localReads = 0, targetReads = 0, receiverReads = 0;
            for (int i = start; i < draw; i++)
            {
                if (Local(body[i], false) == color) localReads++;
                if (Local(body[i], false) == receiver) receiverReads++;
                if (body[i].Operand is FieldReference f && f.DeclaringType.FullName == BaseType &&
                    f.Name == "LayerTargets") targetReads++;
            }
            if (localReads != 1 || targetReads != 1 || receiverReads != 1)
            { Unsupported("unexpected target/tint flow"); return; }
            start = draw + 1;
        }
        // Insert AFTER the merge store so branch-to-store paths both execute
        // the delegate. All four draws then share the one scaled local.
        var cursor = new ILCursor(il) { Index = store + 1 };
        cursor.Emit(OpCodes.Ldloc, vars[color]);
        cursor.Emit(OpCodes.Ldloc, vars[receiver]);
        cursor.EmitDelegate<Func<Color, object, Color>>(ScaleComposite);
        cursor.Emit(OpCodes.Stloc, vars[color]);
        Mod.Logger.Info("[OTC][META] status=Matched id=" + MetaballOpacityPolicy.StableId +
            " composite tint store=1 draws=4");
    }

    private Color ScaleComposite(Color original, object instance)
    {
        if (Main.gameMenu || exactType == null || instance?.GetType() != exactType) return original;
        var c = ModContent.GetInstance<OpacityConfig>();
        if (!c.Enabled)
        {
            Observe(c, new(100, "Disabled"));
            return original;
        }
        bool excluded = generatorType <= 0 || generatorType >= ProjectileLoader.ProjectileCount;
        if (!excluded)
        {
            OpacityRuleCache.PrepareProjectiles(c);
            excluded = OpacityRuleCache.IsExcludedProjectile(generatorType);
        }
        var decision = ExtendedDrawRegistry.Resolve(ExtendedDrawTarget.VoidField, c, excluded ? "Excluded" : null);
        int opacity = decision.Opacity;
        Observe(c, decision);
        return opacity == 100 ? original : opacity == 0 ? Color.Transparent : original * (opacity / 100f);
    }

    private void Observe(OpacityConfig c, ExtendedDrawDecision decision)
    {
        int opacity = decision.Opacity;
        string reason = decision.Reason;
        if (!c.DebugMode) { Reset(); return; }
        ulong now = Main.GameUpdateCount;
        if (sampled && lastDecision == decision) return;
        if (sampled && now >= lastTick && now - lastTick < 120 && lastReason == reason) return;
        sampled = true;
        lastDecision = decision;
        lastReason = reason;
        lastTick = now;
        Mod.Logger.Info("[OTC][META] status=Matched id=" + MetaballOpacityPolicy.StableId +
            " decision=" + reason + " basis=" + decision.Basis + "% globalScale=" + decision.GlobalScale +
            "% scaleApplied=" + decision.ScaleApplied + " syncEnabled=" + c.SyncGlobalOpacity +
            " effective=" + opacity + "% tick=" + now +
            " scope=AllVoidFields (relative composite tint; not final pixels)");
    }

    private void Reset() { sampled = false; lastReason = null; lastTick = 0; }
    public override void OnWorldLoad() => Reset();
    public override void OnWorldUnload() => Reset();
    public override void PostUpdateEverything()
    {
        if (!Main.dedServ && !Main.gameMenu && !ModContent.GetInstance<OpacityConfig>().DebugMode) Reset();
    }
    public override void Unload()
    {
        var owned = hook;
        hook = null;
        exactType = null;
        generatorType = -1;
        Reset();
        try { owned?.Dispose(); }
        catch (Exception ex) { Mod.Logger.Warn("[OTC][META] dispose: " + ex.GetType().Name); }
    }
}
