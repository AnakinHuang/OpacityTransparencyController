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

// A single player-only method owns both shader interior and additive rings.
// Validate every anchor before emitting anything. Never hook shared shaders.
public sealed class ProfanedShieldDrawHooks : ModSystem
{
    private const string Owner = "CalamityMod.Items.Accessories.ProfanedSoulArtifact";
    private const string ColorType = "Microsoft.Xna.Framework.Color";
    private const string BatchType = "Microsoft.Xna.Framework.Graphics.SpriteBatch";
    private const string ParameterType = "Microsoft.Xna.Framework.Graphics.EffectParameter";
    private const string CollectionType = "Microsoft.Xna.Framework.Graphics.EffectParameterCollection";
    private const string BlendType = "Microsoft.Xna.Framework.Graphics.BlendState";
    // Both items set pSoulArtifact. Only the Crystal also sets profanedCrystal.
    // Query the owner (including modded slots), never the local player's inventory.
    private static ModPlayer calamityPlayer;
    private static FieldInfo soul, crystal;
    private ILHook hook;
    private ExtendedDrawDecision last;
    private bool sampled;
    private ulong lastTick;

    public override void PostSetupContent()
    {
        if (Main.dedServ) return;
        try
        {
            if (!ModLoader.TryGetMod("CalamityMod", out var calamity) ||
                !ModContent.TryFind<ModItem>("CalamityMod", "ProfanedSoulArtifact", out var artifact) ||
                artifact.Mod != calamity || artifact.GetType().Assembly != calamity.Code ||
                artifact.GetType().FullName != Owner)
            { Unsupported("owner or target unavailable"); return; }
            foreach (var candidate in calamity.GetContent<ModPlayer>())
            {
                var type = candidate.GetType();
                if (type.FullName != "CalamityMod.CalPlayer.CalamityPlayer") continue;
                const BindingFlags fields = BindingFlags.Public | BindingFlags.Instance;
                soul = type.GetField("pSoulArtifact", fields);
                crystal = type.GetField("profanedCrystal", fields);
                if (soul?.FieldType == typeof(bool) && crystal?.FieldType == typeof(bool))
                    calamityPlayer = candidate;
                break;
            }
            Mod.Logger.Info("[OTC][SHIELD] Artifact owner flags=" + (calamityPlayer == null ? "Unavailable" : "Matched"));
            var method = artifact.GetType().GetMethod("DrawProfanedSoulShields",
                BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.DeclaredOnly,
                null, new[] { typeof(int) }, null);
            if (method == null || method.ReturnType != typeof(void))
            { Unsupported("method unavailable"); return; }
            hook = new ILHook(method, Edit);
        }
        catch (Exception ex) { Unsupported("hook unavailable: " + ex.GetType().Name); }
    }

    private void Unsupported(string reason) =>
        Mod.Logger.Warn("[OTC][SHIELD] status=Unsupported " + reason + "; original drawing retained.");

    private static bool Call(Instruction i, string type, string name, bool instance, string ret, params string[] args)
    {
        if ((i.OpCode != OpCodes.Call && i.OpCode != OpCodes.Callvirt) ||
            i.Operand is not MethodReference m || m.HasThis != instance || m.DeclaringType.FullName != type ||
            m.Name != name || m.ReturnType.FullName != ret || m.Parameters.Count != args.Length) return false;
        for (int k = 0; k < args.Length; k++)
            if (m.Parameters[k].ParameterType.FullName != args[k]) return false;
        return true;
    }

    private static bool LoadLocal(Instruction i) => i.OpCode == OpCodes.Ldloc || i.OpCode == OpCodes.Ldloc_S ||
        i.OpCode == OpCodes.Ldloc_0 || i.OpCode == OpCodes.Ldloc_1 ||
        i.OpCode == OpCodes.Ldloc_2 || i.OpCode == OpCodes.Ldloc_3;

    private static bool Targets(Instruction i, Instruction target)
    {
        if (i.Operand is ILLabel label) return ReferenceEquals(label.Target, target);
        if (i.Operand is Instruction raw) return ReferenceEquals(raw, target);
        if (i.Operand is ILLabel[] labels)
            foreach (var l in labels) { if (ReferenceEquals(l.Target, target)) return true; }
        if (i.Operand is Instruction[] raws)
            foreach (var r in raws) { if (ReferenceEquals(r, target)) return true; }
        return false;
    }

    private void Edit(ILContext il)
    {
        var body = il.Body.Instructions;
        var setters = new List<int>();
        var draws = new List<int>();
        var additive = new List<int>();
        var colors = new List<int>();
        int opacityNames = 0;
        for (int i = 0; i < body.Count; i++)
        {
            if (body[i].OpCode == OpCodes.Ldstr && Equals(body[i].Operand, "shieldOpacity"))
            {
                opacityNames++;
                if (i + 3 < body.Count &&
                    Call(body[i + 1], CollectionType, "get_Item", true, ParameterType, "System.String") &&
                    LoadLocal(body[i + 2]) &&
                    Call(body[i + 3], ParameterType, "SetValue", true, "System.Void", "System.Single"))
                    setters.Add(i + 3);
            }
            if (body[i].Operand is FieldReference f && f.DeclaringType.FullName == BlendType && f.Name == "Additive")
                additive.Add(i);
            if (body[i].Operand is MethodReference m && m.DeclaringType.FullName == BatchType && m.Name == "Draw")
            {
                if (!Call(body[i], BatchType, "Draw", true, "System.Void",
                    "Microsoft.Xna.Framework.Graphics.Texture2D", "Microsoft.Xna.Framework.Vector2",
                    "System.Nullable`1<Microsoft.Xna.Framework.Rectangle>", ColorType, "System.Single",
                    "Microsoft.Xna.Framework.Vector2", "System.Single", "Microsoft.Xna.Framework.Graphics.SpriteEffects", "System.Single"))
                { Unsupported("unexpected draw overload"); return; }
                draws.Add(i);
            }
            if (i > 0 && body[i-1].OpCode == OpCodes.Ldc_R4 && Equals(body[i-1].Operand, 0.5f) &&
                Call(body[i], ColorType, "op_Multiply", false, ColorType, ColorType, "System.Single"))
                colors.Add(i);
        }
        if (opacityNames != 1 || setters.Count != 1 || additive.Count != 2 ||
            draws.Count != 5 || colors.Count != 4 || setters[0] >= additive[0] ||
            additive[0] >= draws[0] || draws[0] >= additive[1] || additive[1] >= colors[0])
        { Unsupported("unexpected shader/ring anchors"); return; }
        for (int i = 0; i < 4; i++)
            if (colors[i] <= draws[i] || colors[i] >= draws[i+1] || !LoadLocal(body[colors[i]-2]))
            { Unsupported("unexpected ring color flow"); return; }
        // No branch before the setter may jump past it into the draw
        // sequence; no branch may enter after a ring color transform.
        for (int from = 0; from < body.Count; from++)
        {
            var instruction = body[from];
            if (Targets(instruction, body[setters[0]]) ||
                colors.Exists(i => Targets(instruction, body[i+1])))
            { Unsupported("unexpected branch into edit site"); return; }
            if (from < setters[0])
                for (int to = setters[0] + 1; to <= draws[4]; to++)
                    if (Targets(instruction, body[to]))
                    { Unsupported("unexpected branch bypassing opacity capture"); return; }
        }
        var local = new VariableDefinition(il.Body.Method.Module.TypeSystem.Int32);
        il.Body.Variables.Add(local);
        // Work backwards, so original instruction indices stay valid.
        for (int i = colors.Count - 1; i >= 0; i--)
        {
            var cursor = new ILCursor(il) { Index = colors[i] + 1 };
            cursor.Emit(OpCodes.Ldloc, local);
            cursor.EmitDelegate<Func<Color, int, Color>>(ScaleRing);
        }
        // Stack holds EffectParameter and original float. Capture one policy
        // decision per invocation, then replace only the float argument.
        var setter = new ILCursor(il) { Index = setters[0] };
        setter.Emit(OpCodes.Ldarg_0);
        setter.EmitDelegate<Func<int, int>>(ResolveOpacity);
        setter.Emit(OpCodes.Stloc, local);
        setter.Emit(OpCodes.Ldloc, local);
        setter.EmitDelegate<Func<float, int, float>>(ExtendedDrawPolicy.Scale);
        Mod.Logger.Info("[OTC][SHIELD] status=Matched shader=1 rings=4 id=" +
            ExtendedDrawRegistry.Describe(ExtendedDrawTarget.ProfanedShield).Id);
    }

    // Missing/ambiguous state (including purely cosmetic effects) keeps
    // the existing shared rules and conservative exclusions.
    private static bool? ArtifactOwner(int owner)
    {
        if (calamityPlayer == null || owner < 0 || owner >= Main.maxPlayers ||
            Main.player[owner] is not { active: true } player ||
            !player.TryGetModPlayer(calamityPlayer, out ModPlayer state)) return null;
        return ExtendedDrawRegistry.ArtifactSource(soul.GetValue(state) is true, crystal.GetValue(state) is true);
    }

    internal static bool UsesArtifactRule(int owner, OpacityConfig config) =>
        ExtendedDrawRegistry.FindRule(ExtendedDrawTarget.ProfanedArtifact, config) != null &&
        ArtifactOwner(owner) == true;

    private int ResolveOpacity(int owner)
    {
        if (Main.gameMenu) return 100;
        var c = ModContent.GetInstance<OpacityConfig>();
        string protection = null;
        if (owner < 0 || owner >= Main.maxPlayers || Main.player[owner] is not { active: true })
            protection = "Protected";
        bool? artifact = protection == null && (c.ExcludedEquipment?.Count > 0 ||
            ExtendedDrawRegistry.FindRule(ExtendedDrawTarget.ProfanedArtifact, c) != null)
            ? ArtifactOwner(owner) : null;
        if (c.ExcludedEquipment != null)
            foreach (var item in c.ExcludedEquipment)
                if (item != null && item.Mod == "CalamityMod" &&
                    ExtendedDrawRegistry.ShieldExcluded(item.Name, artifact))
                    protection = "Excluded";
        var decision = ExtendedDrawRegistry.Resolve(ExtendedDrawTarget.ProfanedShield, c, protection, artifact == true);
        if (c.DebugMode)
        {
            ulong now = Main.GameUpdateCount;
            if (!sampled || (last != decision && (now < lastTick || now - lastTick >= 120)))
            {
                sampled = true; last = decision; lastTick = now;
                Mod.Logger.Info("[OTC][SHIELD] decision=" + decision.Reason + " basis=" + decision.Basis +
                    "% globalScale=" + decision.GlobalScale + "% effective=" + decision.Opacity + "% tick=" + now);
            }
        }
        return decision.Opacity;
    }

    private static Color ScaleRing(Color original, int opacity)
    {
        if (opacity == 100) return original;
        original.A = ShieldOpacityPolicy.ScaleAlpha(original.A, opacity);
        return original;
    }

    private void Reset() { sampled = false; lastTick = 0; }
    public override void PostUpdateEverything()
    {
        if (!Main.dedServ && !Main.gameMenu && !ModContent.GetInstance<OpacityConfig>().DebugMode) Reset();
    }
    public override void OnWorldLoad() => Reset();
    public override void OnWorldUnload() => Reset();
    public override void Unload()
    {
        calamityPlayer = null; soul = crystal = null;
        var owned = hook; hook = null; Reset();
        try { owned?.Dispose(); }
        catch (Exception ex) { Mod.Logger.Warn("[OTC][SHIELD] dispose: " + ex.GetType().Name); }
    }
}
