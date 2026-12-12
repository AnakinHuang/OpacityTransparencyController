using System;

namespace ProjectileEffectOpacity.Common.Rendering;

// Stable source identities, not localized names, projectile indices or textures.
internal enum ExtendedDrawTarget { Ares, Tesla, Inferno, VoidField, ProfanedShield, StardustGuardian, ZenithGuardian, EndogenesisGlow }

internal readonly record struct ExtendedDrawDescriptor(string Id, ExtendedDrawMode DefaultMode);
internal readonly record struct ExtendedDrawDecision(int Opacity, string Reason, int Basis = 100, int GlobalScale = 100, bool ScaleApplied = false);

internal static class ExtendedDrawRegistry
{
    internal static ExtendedDrawDescriptor Describe(ExtendedDrawTarget target) => target switch
    {
        ExtendedDrawTarget.Ares => new("CalamityMod/ExoskeletonCannon.DrawLimbs.CyanLine", ExtendedDrawMode.Minions),
        ExtendedDrawTarget.Tesla => new("CalamityMod/TeslaAura.PreDraw.Color", ExtendedDrawMode.AccessoryOrbitals),
        ExtendedDrawTarget.Inferno => new("Terraria/Main.DrawInfernoRings.Alpha", ExtendedDrawMode.AuraEffects),
        ExtendedDrawTarget.VoidField => new("CalamityMod/VoidGeneratorMetaball.CompositeColor", ExtendedDrawMode.AccessoryOrbitals),
        ExtendedDrawTarget.ProfanedShield => new("CalamityMod/ProfanedSoulArtifact.DrawProfanedSoulShields", ExtendedDrawMode.AccessoryOrbitals),
        ExtendedDrawTarget.StardustGuardian => new("Terraria/StardustGuardian.Body", ExtendedDrawMode.Minions),
        ExtendedDrawTarget.ZenithGuardian => new("ZenithArmor/ZenithWorld.Body", ExtendedDrawMode.Minions),
        ExtendedDrawTarget.EndogenesisGlow => new("CalamityMod/Endogenesis.PostDraw.Glow", ExtendedDrawMode.Minions),
        _ => new("Unknown", ExtendedDrawMode.Preserve)
    };

    internal static ExtendedDrawDecision Resolve(ExtendedDrawTarget target, OpacityConfig c, string protection = null)
    {
        if (!c.Enabled) return new(100, "Disabled");
        if (protection != null) return new(100, protection);
        var descriptor = Describe(target);
        if (descriptor.DefaultMode == ExtendedDrawMode.Preserve) return new(100, "Unsupported");
        var (mode, custom, experimental) = target switch
        {
            ExtendedDrawTarget.Ares => (c.AresDrawMode, c.AresDrawOpacity, c.ExperimentalAresOpacity),
            ExtendedDrawTarget.Tesla => (c.TeslaDrawMode, c.TeslaDrawOpacity, c.ExperimentalTeslaOpacity),
            ExtendedDrawTarget.Inferno => (c.InfernoDrawMode, c.InfernoDrawOpacity, c.ExperimentalInfernoOpacity),
            ExtendedDrawTarget.VoidField => (c.VoidFieldDrawMode, c.VoidFieldDrawOpacity, c.ExperimentalVoidFieldOpacity),
            ExtendedDrawTarget.ProfanedShield => (c.ProfanedShieldDrawMode, c.ProfanedShieldDrawOpacity, 100),
            ExtendedDrawTarget.StardustGuardian => (c.StardustGuardianDrawMode, c.StardustGuardianDrawOpacity, 100),
            ExtendedDrawTarget.ZenithGuardian => (c.ZenithGuardianDrawMode, c.ZenithGuardianDrawOpacity, 100),
            ExtendedDrawTarget.EndogenesisGlow => (c.EndogenesisGlowDrawMode, c.EndogenesisGlowDrawOpacity, 100),
            _ => (ExtendedDrawMode.Preserve, 100, 100)
        };
        // Explicit preserve and invalid saved modes always win, even in isolation.
        if (!Enum.IsDefined(mode) || mode == ExtendedDrawMode.Preserve)
            return new(100, "Preserve");
        bool isolate = target == ExtendedDrawTarget.VoidField ? c.ExperimentalMetaballEnabled :
            (target is ExtendedDrawTarget.Ares or ExtendedDrawTarget.Tesla or ExtendedDrawTarget.Inferno) && c.ExperimentalDrawingEnabled;
        if (isolate)
            return new(target == ExtendedDrawTarget.VoidField ? MetaballOpacityPolicy.Resolve(c, true, false) :
                ExtendedDrawPolicy.Resolve(true, true, false, experimental), "Isolation", GlobalOpacityPolicy.Clamp(experimental));
        if (mode == ExtendedDrawMode.FollowDefault) mode = descriptor.DefaultMode;
        int basis = mode switch
        {
            ExtendedDrawMode.Custom => custom,
            ExtendedDrawMode.Minions => c.Minions,
            ExtendedDrawMode.Pets => c.Pets,
            ExtendedDrawMode.LightPets => c.LightPets,
            ExtendedDrawMode.OwnProjectiles => c.OwnProjectiles,
            ExtendedDrawMode.OtherProjectiles => c.OtherProjectiles,
            ExtendedDrawMode.AccessoryOrbitals => c.AccessoryOrbitals,
            ExtendedDrawMode.AuraEffects => c.AuraEffects,
            ExtendedDrawMode.ArmorSetEffects => c.ArmorSetEffects,
            ExtendedDrawMode.EquipmentAppearance => c.EquipmentAppearance,
            ExtendedDrawMode.HeadAppearance => c.HeadAppearance,
            ExtendedDrawMode.BodyAppearance => c.BodyAppearance,
            ExtendedDrawMode.LegAppearance => c.LegAppearance,
            ExtendedDrawMode.WingAppearance => c.WingAppearance,
            ExtendedDrawMode.ShoeAppearance => c.ShoeAppearance,
            ExtendedDrawMode.WeaponAppearance => c.WeaponAppearance,
            ExtendedDrawMode.MountAppearance => c.MountAppearance,
            ExtendedDrawMode.GrapplingHooks => c.GrapplingHooks,
            _ => 100
        };
        // Only the selected basis is scaled; the original custom draw color
        // has not passed through OTC's existing GetAlpha hook at these sites.
        return new(c.EffectiveOpacity(basis), mode.ToString(), GlobalOpacityPolicy.Clamp(basis),
            c.ScaleGlobalOpacity ? GlobalOpacityPolicy.Clamp(c.GlobalOpacityScale) : 100, c.ScaleGlobalOpacity);
    }
}
