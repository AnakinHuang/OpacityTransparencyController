using System.Collections.Generic;
using Terraria;
using Terraria.GameContent;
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
    private static readonly HashSet<int> WeaponProjectiles = new();
    private static readonly HashSet<int> HookProjectiles = new();
    private static readonly HashSet<int> ExcludedWeaponItems = new();
    private static readonly HashSet<int> ExcludedMountTypes = new();
    private static readonly HashSet<(EquipType, int)> ExcludedSlots = new();

    internal static int IgnoredProjectileDefinitions { get; private set; }
    internal static int IgnoredEquipmentDefinitions { get; private set; }
    // Observational only: never trigger a rule rebuild for statistics.
    internal static bool ProjectilesPrepared(OpacityConfig config) => ReferenceEquals(projectileConfig, config);
    internal static bool EquipmentPrepared(OpacityConfig config) => ReferenceEquals(equipmentConfig, config);

    internal static void Invalidate()
    {
        projectileConfig = equipmentConfig = null;
        Orbitals.Clear();
        Auras.Clear();
        ExcludedProjectiles.Clear();
        WeaponProjectiles.Clear();
        HookProjectiles.Clear();
        ExcludedWeaponItems.Clear();
        ExcludedMountTypes.Clear();
        ExcludedSlots.Clear();
        IgnoredProjectileDefinitions = IgnoredEquipmentDefinitions = 0;
    }

    private static int ResolveType(EntityDefinition definition) =>
        definition == null || string.IsNullOrWhiteSpace(definition.Mod) ||
        string.IsNullOrWhiteSpace(definition.Name) ? -1 : definition.Type;

    private static void Fill(HashSet<int> target, List<ProjectileDefinition> definitions)
    {
        target.Clear();
        if (definitions == null)
            return;

        foreach (var definition in definitions)
        {
            int type = ResolveType(definition);
            if (type > 0 && type < ProjectileLoader.ProjectileCount)
                target.Add(type);
            else
                IgnoredProjectileDefinitions++;
        }
    }

    internal static void PrepareProjectiles(OpacityConfig config)
    {
        if (ReferenceEquals(projectileConfig, config))
            return;

        IgnoredProjectileDefinitions = 0;
        Fill(Orbitals, config.OrbitalTypes);
        Fill(Auras, config.AuraTypes);
        Fill(ExcludedProjectiles, config.ExcludedTypes);
        Fill(WeaponProjectiles, config.WeaponProjectileTypes);
        Fill(HookProjectiles, config.GrapplingHookTypes);
        projectileConfig = config;
    }

    internal static bool IsWeaponProjectile(int type) => WeaponProjectiles.Contains(type);
    internal static bool IsHookProjectile(int type) => HookProjectiles.Contains(type);
    internal static bool IsExcludedWeapon(int type) => ExcludedWeaponItems.Contains(type);
    internal static bool IsExcludedMount(int type) => ExcludedMountTypes.Contains(type);

    internal static bool IsOrbital(int type) => Orbitals.Contains(type);
    internal static bool IsAura(int type) => Auras.Contains(type);
    internal static bool IsExcludedProjectile(int type) => ExcludedProjectiles.Contains(type);

    internal static void PrepareEquipment(OpacityConfig config)
    {
        if (ReferenceEquals(equipmentConfig, config))
            return;

        ExcludedSlots.Clear();
        IgnoredEquipmentDefinitions = 0;
        ExcludedWeaponItems.Clear();
        ExcludedMountTypes.Clear();
        if (config.ExcludedWeapons != null)
        {
            foreach (var definition in config.ExcludedWeapons)
            {
                int type = ResolveType(definition);
                if (type > 0 && ContentSamples.ItemsByType.TryGetValue(type, out Item weapon) && weapon.damage > 0)
                    ExcludedWeaponItems.Add(type);
                else
                    IgnoredEquipmentDefinitions++;
            }
        }
        if (config.ExcludedMounts != null)
        {
            foreach (var definition in config.ExcludedMounts)
            {
                int type = ResolveType(definition);
                if (type > 0 && ContentSamples.ItemsByType.TryGetValue(type, out Item item) && item.mountType >= 0 && item.mountType < MountLoader.MountCount)
                    ExcludedMountTypes.Add(item.mountType);
                else
                    IgnoredEquipmentDefinitions++;
            }
        }
        if (config.ExcludedEquipment != null)
        {
            foreach (ItemDefinition definition in config.ExcludedEquipment)
            {
                int type = ResolveType(definition);
                if (type <= 0 || !ContentSamples.ItemsByType.TryGetValue(type, out Item item))
                {
                    IgnoredEquipmentDefinitions++;
                    continue;
                }

                if (item.headSlot <= 0 && item.bodySlot <= 0 && item.legSlot <= 0 &&
                    item.handOnSlot <= 0 && item.handOffSlot <= 0 && item.backSlot <= 0 &&
                    item.frontSlot <= 0 && item.shoeSlot <= 0 && item.waistSlot <= 0 &&
                    item.wingSlot <= 0 && item.shieldSlot <= 0 && item.neckSlot <= 0 &&
                    item.faceSlot <= 0 && item.beardSlot <= 0 && item.balloonSlot <= 0)
                {
                    IgnoredEquipmentDefinitions++;
                    continue;
                }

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

    internal static bool IsValidEquipmentSlot(EquipType type, int slot)
    {
        int length = type switch
        {
            EquipType.Head => TextureAssets.ArmorHead?.Length ?? 0,
            EquipType.Body => TextureAssets.ArmorBodyComposite?.Length ?? 0,
            EquipType.Legs => TextureAssets.ArmorLeg?.Length ?? 0,
            EquipType.HandsOn => TextureAssets.AccHandsOn?.Length ?? 0,
            EquipType.HandsOff => TextureAssets.AccHandsOff?.Length ?? 0,
            EquipType.Back => TextureAssets.AccBack?.Length ?? 0,
            EquipType.Front => TextureAssets.AccFront?.Length ?? 0,
            EquipType.Shoes => TextureAssets.AccShoes?.Length ?? 0,
            EquipType.Waist => TextureAssets.AccWaist?.Length ?? 0,
            EquipType.Wings => TextureAssets.Wings?.Length ?? 0,
            EquipType.Shield => TextureAssets.AccShield?.Length ?? 0,
            EquipType.Neck => TextureAssets.AccNeck?.Length ?? 0,
            EquipType.Face => TextureAssets.AccFace?.Length ?? 0,
            EquipType.Beard => TextureAssets.AccBeard?.Length ?? 0,
            EquipType.Balloon => TextureAssets.AccBalloon?.Length ?? 0,
            _ => 0
        };
        return slot > 0 && slot < length;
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
