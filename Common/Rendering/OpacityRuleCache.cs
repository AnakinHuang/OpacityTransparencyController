using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;

namespace ProjectileEffectOpacity.Common.Rendering;

// Native config saves call OnChanged. Resolve stable definitions lazily after
// content setup; never mutate serialized lists or discard unloaded identities.
internal static class OpacityRuleCache
{
    private static OpacityConfig projectileConfig, equipmentConfig;
    private static readonly HashSet<int> Orbitals = new();
    private static readonly HashSet<int> Auras = new();
    private static readonly HashSet<int> ExcludedProjectiles = new();
    private static readonly HashSet<(EquipType, int)> ExcludedSlots = new();

    internal static void Invalidate()
    {
        projectileConfig = equipmentConfig = null;
        Orbitals.Clear();
        Auras.Clear();
        ExcludedProjectiles.Clear();
        ExcludedSlots.Clear();
    }

    private static void Fill(HashSet<int> target, List<ProjectileDefinition> definitions)
    {
        target.Clear();
        if (definitions == null)
            return;

        foreach (var definition in definitions)
        {
            int type = definition?.Type ?? -1;
            if (type > 0 && type < ProjectileLoader.ProjectileCount)
                target.Add(type);
        }
    }

    internal static void PrepareProjectiles(OpacityConfig config)
    {
        if (ReferenceEquals(projectileConfig, config))
            return;

        Fill(Orbitals, config.OrbitalTypes);
        Fill(Auras, config.AuraTypes);
        Fill(ExcludedProjectiles, config.ExcludedTypes);
        projectileConfig = config;
    }

    internal static bool IsOrbital(int type) => Orbitals.Contains(type);
    internal static bool IsAura(int type) => Auras.Contains(type);
    internal static bool IsExcludedProjectile(int type) => ExcludedProjectiles.Contains(type);

    internal static void PrepareEquipment(OpacityConfig config)
    {
        if (ReferenceEquals(equipmentConfig, config))
            return;

        ExcludedSlots.Clear();
        if (config.ExcludedEquipment != null)
        {
            foreach (ItemDefinition definition in config.ExcludedEquipment)
            {
                int type = definition?.Type ?? -1;
                if (type <= 0 || !ContentSamples.ItemsByType.TryGetValue(type, out Item item))
                    continue;

                Add(EquipType.Head, item.headSlot);
                Add(EquipType.Body, item.bodySlot);
                Add(EquipType.Legs, item.legSlot);
                Add(EquipType.HandsOn, item.handOnSlot);
                Add(EquipType.HandsOff, item.handOffSlot);
                Add(EquipType.Back, item.backSlot);
                Add(EquipType.Front, item.frontSlot);
                Add(EquipType.Shoes, item.shoeSlot);
                if (item.shoeSlot > 0 && item.shoeSlot < ArmorIDs.Shoe.Sets.MaleToFemaleID.Length)
                    Add(EquipType.Shoes, ArmorIDs.Shoe.Sets.MaleToFemaleID[item.shoeSlot]);
                Add(EquipType.Waist, item.waistSlot);
                Add(EquipType.Wings, item.wingSlot);
                Add(EquipType.Shield, item.shieldSlot);
                Add(EquipType.Neck, item.neckSlot);
                Add(EquipType.Face, item.faceSlot);
                Add(EquipType.Beard, item.beardSlot);
                Add(EquipType.Balloon, item.balloonSlot);
            }
        }
        equipmentConfig = config;
    }

    private static void Add(EquipType type, int slot)
    {
        if (slot > 0)
            ExcludedSlots.Add((type, slot));
    }

    // Items can share an equip slot/texture. Preserve the shared appearance
    // rather than guessing which equipped item produced the draw data.
    internal static bool IsExcludedEquipment(EquipType type, int slot) =>
        ExcludedSlots.Contains((type, slot));
}
