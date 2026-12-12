using System;
using Microsoft.Xna.Framework;
using ProjectileEffectOpacity.Common.Diagnostics;
using ProjectileEffectOpacity.Common.Rendering;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace ProjectileEffectOpacity;

public sealed class OpacityProjectile : GlobalProjectile
{
    public override bool InstancePerEntity => true;

    private bool accessorySource;
    private bool buffSource;

    public override void SetDefaults(Projectile projectile)
    {
        accessorySource = false;
        buffSource = false;
    }

    public override void OnSpawn(Projectile projectile, IEntitySource source)
    {
        accessorySource = source is EntitySource_ItemUse itemSource && itemSource.Item.accessory;
        buffSource = source is EntitySource_Buff;
    }

    // Exclusions first, protected automatic categories next, then manual
    // orbital/aura/hook/holdout rules and source/ownership heuristics.
    internal int Resolve(Projectile p, OpacityConfig c, out OpacityCategory category)
    {
        category = OpacityCategory.Unclassified;
        if (!c.Enabled || p.type <= 0 || p.type >= ProjectileLoader.ProjectileCount)
            return 100;

        OpacityRuleCache.PrepareProjectiles(c);
        if (OpacityRuleCache.IsExcludedProjectile(p.type))
        {
            category = OpacityCategory.Excluded;
            return 100;
        }
        if (p.hostile)
        {
            category = OpacityCategory.HostileProjectiles;
            return c.EffectiveOpacity(c.HostileProjectiles);
        }
        if (GuardianDrawControl.TryTarget(p, out var guardian))
        {
            var decision = ExtendedDrawRegistry.Resolve(guardian, c);
            if (decision.Reason != "AutoDisabled")
            {
                // Preserve also bypasses the existing optional absolute pass.
                category = decision.Reason == "Preserve" ? OpacityCategory.Excluded : OpacityCategory.Minions;
                return decision.Opacity;
            }
        }
        // A successfully matched compatibility target uses the same basis for
        // its ordinary sprite and the independent draw color. Auto-off without
        // an explicit rule restores ordinary classification, not gameplay.
        if (ExtendedDrawHooks.TryCompatibilityTarget(p, out var compatibility))
        {
            var decision = ExtendedDrawRegistry.Resolve(compatibility, c);
            if (decision.Reason != "AutoDisabled")
            {
                category = decision.Reason switch
                {
                    "Preserve" => OpacityCategory.Excluded,
                    "Minions" => OpacityCategory.Minions,
                    "Pets" => OpacityCategory.Pets,
                    "LightPets" => OpacityCategory.LightPets,
                    "AccessoryOrbitals" => OpacityCategory.AccessoryOrbitals,
                    "AuraEffects" => OpacityCategory.AuraEffects,
                    "OwnProjectiles" => OpacityCategory.OwnProjectiles,
                    "OtherProjectiles" => OpacityCategory.OtherProjectiles,
                    _ => ExtendedDrawRegistry.Describe(compatibility).DefaultMode switch
                    {
                        ExtendedDrawMode.Minions => OpacityCategory.Minions,
                        ExtendedDrawMode.AccessoryOrbitals => OpacityCategory.AccessoryOrbitals,
                        ExtendedDrawMode.AuraEffects => OpacityCategory.AuraEffects,
                        _ => p.owner == Main.myPlayer ? OpacityCategory.OwnProjectiles : OpacityCategory.OtherProjectiles
                    }
                };
                return decision.Opacity;
            }
        }
        if (p.type < ProjectileID.Sets.LightPet.Length && ProjectileID.Sets.LightPet[p.type])
        {
            category = OpacityCategory.LightPets;
            return c.EffectiveOpacity(c.LightPets);
        }
        if (p.minion || p.sentry || p.minionSlots > 0f)
        {
            category = OpacityCategory.Minions;
            return c.EffectiveOpacity(c.Minions);
        }
        if (p.type < Main.projPet.Length && Main.projPet[p.type])
        {
            category = OpacityCategory.Pets;
            return c.EffectiveOpacity(c.Pets);
        }
        if (OpacityRuleCache.IsOrbital(p.type))
        {
            category = OpacityCategory.AccessoryOrbitals;
            return c.EffectiveOpacity(c.AccessoryOrbitals);
        }
        if (OpacityRuleCache.IsAura(p.type))
        {
            category = OpacityCategory.AuraEffects;
            return c.EffectiveOpacity(c.AuraEffects);
        }
        if (p.aiStyle == ProjAIStyleID.Hook || OpacityRuleCache.IsHookProjectile(p.type))
        {
            category = OpacityCategory.GrapplingHooks;
            return c.EffectiveOpacity(c.GrapplingHooks);
        }
        bool held = p.owner >= 0 && p.owner < Main.maxPlayers &&
            Main.player[p.owner].active && Main.player[p.owner].heldProj == p.whoAmI;
        if (held || OpacityRuleCache.IsWeaponProjectile(p.type))
        {
            // Automatic holdouts belong to a damaging held item. Manual types
            // cover custom weapons not using Player.heldProj.
            var item = held ? Main.player[p.owner].HeldItem : null;
            if (OpacityRuleCache.IsWeaponProjectile(p.type) || item?.damage > 0)
            {
                OpacityRuleCache.PrepareEquipment(c);
                if (item != null && OpacityRuleCache.IsExcludedWeapon(item.type))
                {
                    category = OpacityCategory.Excluded;
                    return 100;
                }
                category = OpacityCategory.WeaponAppearance;
                return c.EffectiveOpacity(c.WeaponAppearance);
            }
        }
        if (p.owner >= 0 && p.owner < Main.maxPlayers)
        {
            if (buffSource && p.damage == 0)
            {
                category = OpacityCategory.AuraEffects;
                return c.EffectiveOpacity(c.AuraEffects);
            }
            if (accessorySource)
            {
                category = OpacityCategory.AccessoryOrbitals;
                return c.EffectiveOpacity(c.AccessoryOrbitals);
            }
            if (p.friendly && p.damage == 0)
            {
                category = OpacityCategory.AuraEffects;
                return c.EffectiveOpacity(c.AuraEffects);
            }
            if (p.friendly)
            {
                bool own = p.owner == Main.myPlayer;
                category = own ? OpacityCategory.OwnProjectiles : OpacityCategory.OtherProjectiles;
                return own ? c.EffectiveOpacity(c.OwnProjectiles) : c.EffectiveOpacity(c.OtherProjectiles);
            }
        }
        return 100;
    }

    internal int ResolveForDraw(Projectile projectile, OpacityConfig config) =>
        ResolveForDraw(projectile, config, out _);

    internal int ResolveForDraw(Projectile projectile, OpacityConfig config, out OpacityCategory category)
    {
        int opacity = Math.Clamp(Resolve(projectile, config, out category), 0, 200);
        if (config.DebugMode)
            OpacityDiagnostics.ObserveProjectile(category, projectile.type, opacity);
        return opacity;
    }

    public override bool PreDrawExtras(Projectile projectile)
    {
        var config = ModContent.GetInstance<OpacityConfig>();
        // Native chains bypass GetAlpha. Zero can suppress their native extras
        // without replacing chain geometry or mutating lighting.
        return !config.Enabled || config.EffectiveOpacity(config.GrapplingHooks) > 0 ||
            Resolve(projectile, config, out var category) > 0 ||
            category != OpacityCategory.GrapplingHooks;
    }

    public override bool PreDraw(Projectile projectile, ref Color lightColor)
    {
        var config = ModContent.GetInstance<OpacityConfig>();
        GuardianDrawProbe.Observe(projectile, config, "PreDraw");
        // Explicit diagnostic only; native guardian body, not its attack.
        if (GuardianDrawProbe.ShouldHideNative(projectile, config))
        {
            GuardianDrawProbe.Observe(projectile, config, "NativeBodySkipped");
            return false;
        }
        // Exact guardian bodies only. Do not scale lightColor (GetAlpha already
        // consumes the registered policy); zero skips ordinary body drawing.
        if (config.Enabled && GuardianDrawControl.TryTarget(projectile, out var guardian) &&
            (config.AutoExtendedDrawing || ExtendedDrawRegistry.FindRule(guardian, config) != null) &&
            Resolve(projectile, config, out var guardianCategory) == 0 &&
            guardianCategory == OpacityCategory.Minions)
        {
            GuardianDrawControl.ObserveZero(config, guardian);
            return false;
        }
        if (!config.Enabled || (config.EffectiveOpacity(config.GrapplingHooks) > 0 && config.EffectiveOpacity(config.WeaponAppearance) > 0))
            return true;
        int opacity = Resolve(projectile, config, out var category);
        bool draw = opacity > 0 || category is not (OpacityCategory.GrapplingHooks or OpacityCategory.WeaponAppearance);
        if (!draw && config.DebugMode)
            OpacityDiagnostics.ObserveProjectile(category, projectile.type, 0);
        return draw;
    }

    public override void PostDraw(Projectile projectile, Color lightColor)
    {
        var config = ModContent.GetInstance<OpacityConfig>();
        GuardianDrawProbe.Observe(projectile, config, "PostDraw");
    }

    // Rendering approach adapted from FargoGlobalProjectile.GetAlpha (MIT).
    // See THIRD-PARTY-NOTICES.md for attribution.
    public override Color? GetAlpha(Projectile projectile, Color lightColor)
    {
        var config = ModContent.GetInstance<OpacityConfig>();
        GuardianDrawProbe.Observe(projectile, config, "GlobalGetAlpha");
        if (Main.dedServ || !config.Enabled)
            return null;

        if (AppearanceDrawHooks.WantsFinalPass(config) && AppearanceDrawHooks.FinalProjectileAvailable)
            return null;

        int opacity = ResolveForDraw(projectile, config);
        // Preserve the exact native path for excluded and neutral settings.
        if (opacity == 100)
            return null;
        if (opacity == 0)
            return Color.Transparent;

        float multiplier = opacity / 100f;
        Color? customColor = projectile.ModProjectile?.GetAlpha(lightColor);
        return customColor.HasValue
            ? customColor.Value * multiplier
            : lightColor * projectile.Opacity * multiplier;
    }
}
