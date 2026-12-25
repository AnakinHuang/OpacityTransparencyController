using System;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace ProjectileEffectOpacity.Common.Rendering;

// Mod.Call negotiates these read-only delegates once. Do not return a
// captured ModConfig: a reload or a preset can replace the instance.
internal static class RenderOpacity
{
    internal static object Readers() => (
        (Func<int>)ArmorEffects,
        (Func<EquipType, int, int>)Equipment,
        (Func<Projectile, int>)Shot,
        (Action<Player, List<DrawData>, int, EquipType?>)RecordReplacement,
        (Func<string, bool>)LayerOverride);

    private static bool LayerOverride(string id)
    {
        var config = ModContent.GetInstance<OpacityConfig>();
        return config.Enabled && config.PlayerLayerRules?.Count > 0 &&
            PlayerLayerControl.ResolveId(id, config).HasValue;
    }

    internal static Func<Projectile, bool> ApparitionWhip;
    internal static bool IsWhip(Projectile shot) =>
        shot.type is ProjectileID.ScytheWhip or ProjectileID.RainbowWhip or ProjectileID.MaceWhip &&
        ApparitionWhip?.Invoke(shot) == true;

    private static int ArmorEffects()
    {
        var config = ModContent.GetInstance<OpacityConfig>();
        return config.Enabled ? config.EffectiveOpacity(config.ArmorSetEffects) : 100;
    }

    private static int Equipment(EquipType type, int slot)
    {
        var config = ModContent.GetInstance<OpacityConfig>();
        if (!config.Enabled || slot <= 0 || !OpacityRuleCache.IsValidEquipmentSlot(type, slot)) return 100;
        OpacityRuleCache.PrepareEquipment(config);
        return OpacityRuleCache.IsExcludedEquipment(type, slot) ? 100 :
            EquipmentAppearancePlayer.Multiplier(config, EquipmentAppearancePlayer.Kind(type));
    }

    private static int Shot(Projectile shot)
    {
        var config = ModContent.GetInstance<OpacityConfig>();
        if (!config.Enabled || shot is not { active: true } ||
            !shot.TryGetGlobalProjectile<OpacityProjectile>(out var global)) return 100;
        return global.ResolveForDraw(shot, config, out _, fromRenderer: true);
    }

    private static void RecordReplacement(Player player, List<DrawData> cache, int index, EquipType? type)
    {
        if (player == null || cache == null || (uint)index >= cache.Count ||
            type is not (null or EquipType.Head or EquipType.Body or EquipType.Legs) ||
            !ModContent.GetInstance<OpacityConfig>().Enabled ||
            !player.TryGetModPlayer<EquipmentAppearancePlayer>(out var state)) return;
        state.RecordReplacement(cache, index, type);
    }
}
