using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace ProjectileEffectOpacity.Common.Rendering;

// Layer IDs persist across mod reloads; never save runtime indices.
internal static class PlayerLayerControl
{
    private static OpacityConfig prepared;
    private static bool hasSetRule;
    private static readonly Dictionary<string, PlayerLayerRule> rules = new(StringComparer.Ordinal);
    private static readonly Dictionary<PlayerDrawLayer, string> ids = new(ReferenceEqualityComparer.Instance);
    private static readonly Dictionary<(string Id, string Reason), (int Opacity, ulong Tick)> observed = new();

    internal static void Invalidate()
    {
        prepared = null;
        hasSetRule = false;
        rules.Clear();
    }

    internal static void Clear()
    {
        Invalidate();
        ResetObservations();
        ids.Clear();
    }

    internal static string Id(PlayerDrawLayer layer)
    {
        if (layer is PlayerDrawLayerSlot slot)
            layer = slot.Layer;
        if (!ids.TryGetValue(layer, out string id))
        {
            id = (layer.GetType().Assembly == typeof(PlayerDrawLayer).Assembly ? "Terraria" : layer.Mod?.Name ?? "Unknown") + "/" + layer.Name;
            ids[layer] = id;
        }
        return id;
    }

    internal static string[] AvailableIds() => PlayerDrawLayerLoader.Layers
        .Select(Id).Distinct(StringComparer.Ordinal).OrderBy(x => x, StringComparer.Ordinal).ToArray();

    private static void Prepare(OpacityConfig config)
    {
        if (ReferenceEquals(prepared, config)) return;
        rules.Clear();
        if (config.PlayerLayerRules != null)
            foreach (var rule in config.PlayerLayerRules)
            {
                if (rule == null || string.IsNullOrWhiteSpace(rule.Layer) || !Enum.IsDefined(rule.Mode))
                    continue;
                // Preserve wins regardless of ordering. Otherwise first valid entry wins.
                if (rule.Mode == PlayerLayerMode.Preserve || !rules.ContainsKey(rule.Layer))
                    rules[rule.Layer] = rule;
            }
        // This is also checked at layer entry, even when all category sliders
        // are at 100%. Invalidate on config changes, never scan a list per layer.
        hasSetRule = config.ExtendedDrawRules?.Exists(static rule => rule != null &&
            (rule.Target is ExtendedDrawTarget.ForbiddenSign or ExtendedDrawTarget.ZenithShield
                or ExtendedDrawTarget.GemTechGems) && Enum.IsDefined(rule.Mode)) == true;
        prepared = config;
    }

    internal static bool NeedsCapture(OpacityConfig config)
    {
        if (!config.Enabled) return false;
        Prepare(config);
        return hasSetRule || config.DebugMode || (config.PlayerLayerRules?.Count ?? 0) != 0 ||
            config.EffectiveOpacity(config.ArmorSetEffects) != 100 || config.EffectiveOpacity(config.AuraEffects) != 100 ||
            config.AutoExtendedDrawing && (config.EffectiveOpacity(config.EquipmentAppearance) != 100 ||
                config.EffectiveOpacity(config.BodyAppearance) != 100 || config.EffectiveOpacity(config.LegAppearance) != 100 ||
                config.EffectiveOpacity(config.WeaponAppearance) != 100);
    }

    internal static (int Opacity, string Reason)? Resolve(PlayerDrawLayer layer, OpacityConfig config) =>
        !config.Enabled ? null : ResolveId(Id(layer), config,
            ReferenceEquals(layer, PlayerDrawLayers.SolarShield) ||
            ReferenceEquals(layer, PlayerDrawLayers.ForbiddenSetRing) ||
            ReferenceEquals(layer, PlayerDrawLayers.BeetleBuff));

    // Match the complete layer ID, including the mod. Both sides of the
    // Zenith shield and both implementations of the sign share one setting.
    private static ExtendedDrawTarget SetTarget(string id) => id switch
    {
        "Terraria/ForbiddenSetRing" or "CalamityMod/ForbiddenSignLayer" => ExtendedDrawTarget.ForbiddenSign,
        "ZenithArmor/ZenithShield_Back" or "ZenithArmor/ZenithShield" => ExtendedDrawTarget.ZenithShield,
        "CalamityMod/GemTechGemLayer" => ExtendedDrawTarget.GemTechGems,
        _ => ExtendedDrawTarget.None
    };

    internal static (int Opacity, string Reason)? ResolveId(string id, OpacityConfig config, bool nativeArmorSet = false)
    {
        if (!config.Enabled) return null;
        Prepare(config);
        if (rules.TryGetValue(id, out var rule))
        {
            int basis = rule.Mode switch
            {
                PlayerLayerMode.Custom => rule.Opacity,
                PlayerLayerMode.ArmorSet => config.ArmorSetEffects,
                PlayerLayerMode.Accessories => config.EquipmentAppearance,
                PlayerLayerMode.Aura => config.AuraEffects,
                PlayerLayerMode.Orbitals => config.AccessoryOrbitals,
                PlayerLayerMode.Head => config.HeadAppearance,
                PlayerLayerMode.Body => config.BodyAppearance,
                PlayerLayerMode.Legs => config.LegAppearance,
                PlayerLayerMode.Wings => config.WingAppearance,
                PlayerLayerMode.Shoes => config.ShoeAppearance,
                PlayerLayerMode.Weapon => config.WeaponAppearance,
                PlayerLayerMode.Mount => config.MountAppearance,
                _ => 100
            };
            return (rule.Mode == PlayerLayerMode.Preserve ? 100 : config.EffectiveOpacity(basis), rule.Mode.ToString());
        }
        // A per-layer override above wins. These records already belonged to
        // ArmorSetEffects before special rules existed. Keep that fallback
        // even with automatic adaptation off, and never scale a record twice.
        var target = SetTarget(id);
        if (target != ExtendedDrawTarget.None && hasSetRule)
        {
            var decision = ExtendedDrawRegistry.Resolve(target, config);
            if (decision.Reason != "AutoDisabled")
                return (decision.Opacity, decision.Reason);
        }
        if (nativeArmorSet || target != ExtendedDrawTarget.None)
            return (config.EffectiveOpacity(config.ArmorSetEffects), "ArmorSet");
        if (id == "Terraria/IceBarrier")
            return (config.EffectiveOpacity(config.AuraEffects), "Aura");
        if (!config.AutoExtendedDrawing) return null;
        // Only visual records. Barrier readiness, precision hurtbox, mash,
        // reload, status and curse layers keep their original feedback.
        return id switch
        {
            "FargowiltasSouls/EternalArmorDrawLayer" or "FargowiltasSouls/EridanusShoulderBack" or
                "FargowiltasSouls/EridanusShoulderFront" => (config.EffectiveOpacity(config.ArmorSetEffects), "ArmorSet"),
            "FargowiltasSouls/NinjaSpeedDrawLayer" => (config.EffectiveOpacity(config.AuraEffects), "Aura"),
            "FargowiltasSouls/RoseTintedVisorDrawLayer" => (config.EffectiveOpacity(config.EquipmentAppearance), "Accessories"),
            "FargowiltasSouls/ScarfBaseDrawLayer" or "FargowiltasSouls/SquirrelTail" =>
                (config.EffectiveOpacity(config.BodyAppearance), "Body"),
            "FargowiltasSouls/NekomiTail" => (config.EffectiveOpacity(config.LegAppearance), "Legs"),
            "FargowiltasSouls/SwordDrawLayer" => (config.EffectiveOpacity(config.WeaponAppearance), "Weapon"),
            _ => null
        };
    }

    internal static void ResetObservations() => observed.Clear();

    // Config changes invalidate rules, not observation history. Keep one
    // last value per layer/reason; a slider drag cannot flood the log.
    internal static bool ShouldObserve(string id, string reason, int opacity, ulong now)
    {
        var key = (id, reason);
        if (observed.TryGetValue(key, out var last))
        {
            if (last.Opacity == opacity || (now >= last.Tick && now - last.Tick < 120))
                return false;
        }
        else if (observed.Count >= 256) return false;
        observed[key] = (opacity, now);
        return true;
    }

    internal static void Observe(PlayerDrawLayer layer, string reason, int opacity)
    {
        if (layer == null) return;
        string id = Id(layer);
        if (ShouldObserve(id, reason, opacity, Main.GameUpdateCount))
            ModContent.GetInstance<global::ProjectileEffectOpacity.ProjectileEffectOpacity>().Logger.Info(
                "[OTC][LAYER] " + id + " decision=" + reason + " effective=" + opacity + "%");
    }
}

public sealed class PlayerLayerLifecycle : ModSystem
{
    private static void ResetWorld()
    {
        PlayerLayerControl.Invalidate();
        PlayerLayerControl.ResetObservations();
    }
    public override void OnWorldLoad() => ResetWorld();
    public override void OnWorldUnload() => ResetWorld();
    public override void PostUpdateEverything()
    {
        if (!Main.dedServ && !Main.gameMenu && !ModContent.GetInstance<OpacityConfig>().DebugMode)
            PlayerLayerControl.ResetObservations();
    }
    public override void Unload() => PlayerLayerControl.Clear();
}
