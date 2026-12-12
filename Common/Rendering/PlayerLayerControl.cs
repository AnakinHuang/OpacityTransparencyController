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
    private static readonly Dictionary<string, PlayerLayerRule> rules = new(StringComparer.Ordinal);
    private static readonly Dictionary<PlayerDrawLayer, string> ids = new(ReferenceEqualityComparer.Instance);
    private static readonly Dictionary<(string Id, string Reason), (int Opacity, ulong Tick)> observed = new();

    internal static void Invalidate()
    {
        prepared = null;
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
        prepared = config;
    }

    internal static bool NeedsCapture(OpacityConfig config)
    {
        if (!config.Enabled) return false;
        return config.DebugMode || (config.PlayerLayerRules?.Count ?? 0) != 0 ||
            config.EffectiveOpacity(config.ArmorSetEffects) != 100 || config.EffectiveOpacity(config.AuraEffects) != 100;
    }

    internal static (int Opacity, string Reason)? Resolve(PlayerDrawLayer layer, OpacityConfig config) =>
        !config.Enabled ? null : ResolveId(Id(layer), config,
            ReferenceEquals(layer, PlayerDrawLayers.SolarShield) ||
            ReferenceEquals(layer, PlayerDrawLayers.ForbiddenSetRing) ||
            ReferenceEquals(layer, PlayerDrawLayers.BeetleBuff));

    // Exact names verified in the author's A.2/B.1 combined front/back test.
    internal static bool KnownArmorSetLayer(string id) =>
        id is "ZenithArmor/ZenithShield_Back" or "ZenithArmor/ZenithShield" or
            "CalamityMod/GemTechGemLayer" or "CalamityMod/ForbiddenSignLayer";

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
        if (nativeArmorSet || KnownArmorSetLayer(id))
            return (config.EffectiveOpacity(config.ArmorSetEffects), "ArmorSet");
        if (id == "Terraria/IceBarrier")
            return (config.EffectiveOpacity(config.AuraEffects), "Aura");
        return null;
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
