using System;

namespace ProjectileEffectOpacity.Common.Rendering;

// Stable source identities, not localized names, projectile indices or textures.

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
        ExtendedDrawTarget.NebulaStar => new("CalamityMod/NebulaStar.PostDraw.Glow", ExtendedDrawMode.AccessoryOrbitals),
        ExtendedDrawTarget.BlunderBoosterAura => new("CalamityMod/BlunderBoosterAura.PreDraw.Color", ExtendedDrawMode.AccessoryOrbitals),
        ExtendedDrawTarget.AmuletEnergy => new("CalamityMod/AmuletEnergy.PreDraw.Color", ExtendedDrawMode.AccessoryOrbitals),
        ExtendedDrawTarget.PlaguePulse => new("CalamityMod/PlaguePulse.PreDraw.Color", ExtendedDrawMode.AuraEffects),
        ExtendedDrawTarget.CosmicViperSummon => new("CalamityMod/CosmicViperSummon.PostDraw.Glow", ExtendedDrawMode.Minions),
        ExtendedDrawTarget.BlackHawkSummon => new("CalamityMod/BlackHawkSummon.PostDraw.Glow", ExtendedDrawMode.Minions),
        ExtendedDrawTarget.GodKiller => new("CalamityMod/GodKiller.PostDraw.Glow", ExtendedDrawMode.ArmorSetEffects),
        ExtendedDrawTarget.DiamondOfTheDeepProjectile => new("CalamityMod/DiamondOfTheDeepProjectile.PreDraw.Color", ExtendedDrawMode.AccessoryOrbitals),
        ExtendedDrawTarget.TransformerAura => new("CalamityMod/TransformerAura.PreDraw.Color", ExtendedDrawMode.AccessoryOrbitals),
        ExtendedDrawTarget.TransformerBlob => new("CalamityMod/TransformerBlob.PreDraw.Color", ExtendedDrawMode.AccessoryOrbitals),
        ExtendedDrawTarget.LiliesOfFinalityAriane => new("CalamityMod/LiliesOfFinalityAriane.PreDraw.ExtraColor", ExtendedDrawMode.Minions),
        ExtendedDrawTarget.LiliesOfFinalityElster => new("CalamityMod/LiliesOfFinalityElster.PreDraw.ExtraColor", ExtendedDrawMode.Minions),
        ExtendedDrawTarget.ProfanedGuardians => new("CalamityMod/MiniGuardian.Group", ExtendedDrawMode.Minions),
        ExtendedDrawTarget.AresBody => new("CalamityMod/AresExoskeleton.Body", ExtendedDrawMode.Minions),
        ExtendedDrawTarget.ProfanedArtifact => new("CalamityMod/ProfanedSoulArtifact.Group", ExtendedDrawMode.FollowDefault),
        ExtendedDrawTarget.ForbiddenSign => new("Terraria/ForbiddenSetRing", ExtendedDrawMode.ArmorSetEffects),
        ExtendedDrawTarget.ZenithShield => new("ZenithArmor/ZenithShield.Group", ExtendedDrawMode.ArmorSetEffects),
        ExtendedDrawTarget.GemTechGems => new("CalamityMod/GemTechGemLayer", ExtendedDrawMode.ArmorSetEffects),
        ExtendedDrawTarget.ZenithDragon => new("ProjectZenith/ZenithDragon", ExtendedDrawMode.Minions),
        ExtendedDrawTarget.EndogenesisAttacks => new("CalamityMod/Endogenesis.Attacks", ExtendedDrawMode.Minions),
        ExtendedDrawTarget.TheBee => new("CalamityMod/TheBee.ProjectileDust", ExtendedDrawMode.AuraEffects),
        _ => new("Unknown", ExtendedDrawMode.Preserve)
    };

    internal static ExtendedDrawDecision? AresBody(OpacityConfig config, string mod, string item, string texture)
    {
        if (!config.Enabled || mod != "CalamityMod" || item != "AresExoskeleton" || texture != "AresExoskeleton")
            return null;
        var decision = Resolve(ExtendedDrawTarget.AresBody, config);
        // Without automatic adaptation or a rule, leave the normal body category in charge.
        return decision.Reason == "AutoDisabled" ? null : decision;
    }

    // Both items set the first flag. Unknown or vanity-only states must
    // not opt the owner into the Artifact-specific override.
    internal static bool? ArtifactSource(bool soulActive, bool crystalActive) =>
        crystalActive ? false : soulActive ? true : null;

    internal static bool ShieldExcluded(string name, bool? artifact) =>
        (artifact != false && name == "ProfanedSoulArtifact") ||
        (artifact != true && name == "ProfanedSoulCrystal");

    // Only reviewed enum identities are selectable. Preserve wins among
    // duplicates; otherwise first valid rule wins. No mutation of saved lists.
    internal static ExtendedDrawRule FindRule(ExtendedDrawTarget target, OpacityConfig c)
    {
        ExtendedDrawRule first = null;
        if (c.ExtendedDrawRules != null)
            foreach (var rule in c.ExtendedDrawRules)
            {
                if (rule == null || rule.Target != target || !Enum.IsDefined(rule.Mode)) continue;
                if (rule.Mode == ExtendedDrawMode.Preserve) return rule;
                first ??= rule;
            }
        return first;
    }

    internal static ExtendedDrawDecision Resolve(ExtendedDrawTarget target, OpacityConfig c, string protection = null, bool artifact = false)
    {
        if (!c.Enabled) return new(100, "Disabled");
        if (protection != null) return new(100, protection);
        var descriptor = Describe(target);
        if (descriptor.DefaultMode == ExtendedDrawMode.Preserve) return new(100, "Unsupported");
        var rule = FindRule(target, c);
        // The chest follows the arms, including a manual rule when automatic
        // adaptation is off. A specific chest override replaces that basis.
        if (target == ExtendedDrawTarget.AresBody &&
            (rule == null || rule.Mode == ExtendedDrawMode.FollowDefault))
            rule = FindRule(ExtendedDrawTarget.Ares, c) ?? rule;

        // Keep the shared target's default and diagnostic category. A specific
        // Artifact rule replaces its basis, never multiplies the shared result.
        if (artifact && target is ExtendedDrawTarget.ProfanedShield or ExtendedDrawTarget.ProfanedGuardians)
        {
            var specific = FindRule(ExtendedDrawTarget.ProfanedArtifact, c);
            if (specific != null && (specific.Mode != ExtendedDrawMode.FollowDefault || rule == null))
                rule = specific;
        }
        if (rule == null && !c.AutoExtendedDrawing) return new(100, "AutoDisabled");
        var mode = rule?.Mode ?? ExtendedDrawMode.FollowDefault;
        int custom = rule?.Opacity ?? 100;
        if (mode == ExtendedDrawMode.Preserve) return new(100, "Preserve");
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
