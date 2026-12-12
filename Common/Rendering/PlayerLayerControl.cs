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
    private static readonly HashSet<(string Id, string Reason, int Opacity)> observed = new();

    internal static void Invalidate()
    {
        prepared = null;
        rules.Clear();
        observed.Clear();
    }

    internal static void Clear()
    {
        Invalidate();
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
            config.EffectiveOpacity(config.ArmorSetEffects) != 100;
    }

    internal static (int Opacity, string Reason)? Resolve(PlayerDrawLayer layer, OpacityConfig config)
    {
        if (!config.Enabled) return null;
        Prepare(config);
        if (rules.TryGetValue(Id(layer), out var rule))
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
        if (ReferenceEquals(layer, PlayerDrawLayers.SolarShield) ||
            ReferenceEquals(layer, PlayerDrawLayers.ForbiddenSetRing) ||
            ReferenceEquals(layer, PlayerDrawLayers.BeetleBuff))
            return (config.EffectiveOpacity(config.ArmorSetEffects), "ArmorSet");
        return null;
    }

    internal static void Observe(PlayerDrawLayer layer, string reason, int opacity)
    {
        if (layer == null || observed.Count >= 256) return;
        string id = Id(layer);
        if (observed.Add((id, reason, opacity)))
            ModContent.GetInstance<global::ProjectileEffectOpacity.ProjectileEffectOpacity>().Logger.Info(
                "[OTC][LAYER] " + id + " decision=" + reason + " effective=" + opacity + "%");
    }
}

public sealed class PlayerLayerLifecycle : ModSystem
{
    public override void OnWorldLoad() => PlayerLayerControl.Invalidate();
    public override void OnWorldUnload() => PlayerLayerControl.Invalidate();
    public override void Unload() => PlayerLayerControl.Clear();
}
