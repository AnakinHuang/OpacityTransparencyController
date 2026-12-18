using ProjectileEffectOpacity.Common.Rendering;

namespace ProjectileEffectOpacity.Common.Diagnostics;

internal enum OpacityCategory
{
    Minions,
    Pets,
    LightPets,
    OwnProjectiles,
    OtherProjectiles,
    AccessoryOrbitals,
    AuraEffects,
    HostileProjectiles,
    GrapplingHooks,
    WeaponAppearance,
    Excluded,
    Unclassified,
    ArmorSetEffects,
    EquipmentAppearance,
    HeadAppearance,
    BodyAppearance,
    LegAppearance,
    WingAppearance,
    ShoeAppearance,
    MountAppearance,
    CustomProjectiles,
    Count
}

// The public classification describes the multiplier source, not a native
// projectile identity. Custom retains the reviewed default category.
internal static class ProjectileOpacityCategoryPolicy
{
    internal static OpacityCategory ForSpecial(ExtendedDrawTarget target, ExtendedDrawDecision decision, bool own)
    {
        if (decision.Reason == "Preserve") return OpacityCategory.Excluded;
        string reason = decision.Reason == "Custom"
            ? ExtendedDrawRegistry.Describe(target).DefaultMode.ToString() : decision.Reason;
        return reason switch
        {
            "Minions" => OpacityCategory.Minions,
            "Pets" => OpacityCategory.Pets,
            "LightPets" => OpacityCategory.LightPets,
            "AccessoryOrbitals" => OpacityCategory.AccessoryOrbitals,
            "AuraEffects" => OpacityCategory.AuraEffects,
            "OwnProjectiles" => OpacityCategory.OwnProjectiles,
            "OtherProjectiles" => OpacityCategory.OtherProjectiles,
            "ArmorSetEffects" => OpacityCategory.ArmorSetEffects,
            "EquipmentAppearance" => OpacityCategory.EquipmentAppearance,
            "HeadAppearance" => OpacityCategory.HeadAppearance,
            "BodyAppearance" => OpacityCategory.BodyAppearance,
            "LegAppearance" => OpacityCategory.LegAppearance,
            "WingAppearance" => OpacityCategory.WingAppearance,
            "ShoeAppearance" => OpacityCategory.ShoeAppearance,
            "WeaponAppearance" => OpacityCategory.WeaponAppearance,
            "MountAppearance" => OpacityCategory.MountAppearance,
            "GrapplingHooks" => OpacityCategory.GrapplingHooks,
            _ => own ? OpacityCategory.OwnProjectiles : OpacityCategory.OtherProjectiles
        };
    }
}
