using System;
using Microsoft.Xna.Framework;
using ProjectileEffectOpacity.Common.Invisibility;
using Terraria.DataStructures;
using ProjectileEffectOpacity.Common.Rendering;
using ProjectileEffectOpacity.Common.Diagnostics;
using Terraria;
using Terraria.ModLoader;

namespace ProjectileEffectOpacity;

public sealed class ProjectileEffectOpacity : Mod
{
    public override object Call(params object[] args)
    {
        if (args is { Length: 1 } && args[0] is "GetStatisticsApiVersionV2") return 2;
        if (args is { Length: 1 } && args[0] is "GetStatisticsRowsV2") return OpacityStatistics.GetRowsV2();
        if (args is { Length: 1 } && args[0] is "GetOpacityApiVersion")
            return 1;
        if (args is { Length: 1 } && args[0] is "GetStatisticsApiVersion" or "GetHudApiVersion")
            return 1;
        if (args is { Length: 1 } && args[0] is "GetStatisticsRowsV1")
            return OpacityStatistics.GetRows();
        if (args is { Length: 1 } && args[0] is "GetHudSurfaceIdsV1")
            return new[] { "Statistics" };
        if (args is { Length: 2 } && args[0] is "GetHudStateV1" && args[1] is string surface)
            return surface == "Statistics" ? Main.dedServ ? "Unavailable" :
                ModContent.GetInstance<OpacityStatisticsUISystem>().PublicState : null;
        if (Main.dedServ || args == null || args.Length == 0)
            return null;

        if (args is ["GetRenderOpacityV1"]) return RenderOpacity.Readers();
        if (args is ["RegisterApparitionWhipV1", Mod { Name: "ProjectZenith" }, Func<Projectile, bool> issued])
        {
            RenderOpacity.ApparitionWhip = issued;
            return true;
        }

        if (args is { Length: 1 } && args[0] is "GetInvisibleOutlinePartsV1")
            return (Func<(bool, bool)>)InvisibleAppearanceSystem.GetOutlineParts;
        if (args is { Length: 1 } && args[0] is "GetInvisibleSelfControlV1")
            return (Func<bool?>)InvisibleAppearanceSystem.GetControl;
        if (args is { Length: 3 } && args[0] is "RegisterInvisibleSelfV1" && args[1] is Mod owner &&
            args[2] is Action<PlayerDrawSet, bool, int, bool, Color, bool> renderer)
            return InvisibleAppearanceSystem.Register(owner, renderer);

        var config = ModContent.GetInstance<OpacityConfig>();
        if (args is { Length: 2 } && args[0] is "GetCategoryOpacityV1" && args[1] is string category)
        {
            int? value = category switch
            {
                "Minions" => config.Minions,
                "Pets" => config.Pets,
                "LightPets" => config.LightPets,
                "OwnProjectiles" => config.OwnProjectiles,
                "OtherProjectiles" => config.OtherProjectiles,
                "AccessoryOrbitals" => config.AccessoryOrbitals,
                "AuraEffects" => config.AuraEffects,
                "CustomProjectiles" => config.CustomProjectiles,
                "HostileProjectiles" => config.HostileProjectiles,
                "HeadAppearance" => config.HeadAppearance,
                "BodyAppearance" => config.BodyAppearance,
                "LegAppearance" => config.LegAppearance,
                "ArmorSetEffects" => config.ArmorSetEffects,
                "EquipmentAppearance" => config.EquipmentAppearance,
                "WingAppearance" => config.WingAppearance,
                "ShoeAppearance" => config.ShoeAppearance,
                "WeaponAppearance" => config.WeaponAppearance,
                "MountAppearance" => config.MountAppearance,
                "GrapplingHooks" => config.GrapplingHooks,
                _ => null
            };
            if (!value.HasValue)
                return null;
            if (category == nameof(config.HostileProjectiles) && config.ProtectCombatCues)
                return 100;
            return config.Enabled ? config.EffectiveOpacity(value.Value) : 100;
        }

        if (args is { Length: 2 } && args[0] is "GetProjectileOpacityV1" &&
            args[1] is Projectile projectile && projectile.active &&
            projectile.TryGetGlobalProjectile<OpacityProjectile>(out var global))
        {
            int value = global.Resolve(projectile, config, out var resolved);
            return new object[] { resolved.ToString(), Math.Clamp(value, 0, 200) };
        }

        if (args is { Length: 3 } && args[0] is "GetEquipmentSlotOpacityV1" &&
            args[1] is string slotKind && args[2] is int slot && slot > 0 &&
            Enum.TryParse(slotKind, out EquipType equip) && Enum.IsDefined(equip) &&
            equip.ToString() == slotKind && OpacityRuleCache.IsValidEquipmentSlot(equip, slot))
        {
            OpacityRuleCache.PrepareEquipment(config);
            return !config.Enabled || OpacityRuleCache.IsExcludedEquipment(equip, slot)
                ? 100 : EquipmentAppearancePlayer.Multiplier(config, EquipmentAppearancePlayer.Kind(equip));
        }

        if (args is { Length: 2 } && args[0] is "GetWeaponOpacityV1" && args[1] is int itemType &&
            itemType > 0 && Terraria.ID.ContentSamples.ItemsByType.TryGetValue(itemType, out Item item) &&
            item.damage > 0)
        {
            OpacityRuleCache.PrepareEquipment(config);
            return !config.Enabled || OpacityRuleCache.IsExcludedWeapon(itemType)
                ? 100 : config.EffectiveOpacity(config.WeaponAppearance);
        }

        if (args is { Length: 2 } && args[0] is "GetMountOpacityV1" && args[1] is int mountType &&
            mountType >= 0 && mountType < MountLoader.MountCount)
        {
            OpacityRuleCache.PrepareEquipment(config);
            return !config.Enabled || OpacityRuleCache.IsExcludedMount(mountType)
                ? 100 : config.EffectiveOpacity(config.MountAppearance);
        }

        return null;
    }
}
