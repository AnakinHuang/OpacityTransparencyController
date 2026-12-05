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

    // Preserve the v2.0.1 priority exactly. The extra category output is for
    // optional diagnostics and does not participate in the rendering decision.
    private int Resolve(Projectile p, OpacityConfig c, out OpacityCategory category)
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
            return c.HostileProjectiles;
        }
        if (p.type < ProjectileID.Sets.LightPet.Length && ProjectileID.Sets.LightPet[p.type])
        {
            category = OpacityCategory.LightPets;
            return c.LightPets;
        }
        if (p.minion || p.sentry || p.minionSlots > 0f)
        {
            category = OpacityCategory.Minions;
            return c.Minions;
        }
        if (p.type < Main.projPet.Length && Main.projPet[p.type])
        {
            category = OpacityCategory.Pets;
            return c.Pets;
        }
        if (OpacityRuleCache.IsOrbital(p.type))
        {
            category = OpacityCategory.AccessoryOrbitals;
            return c.AccessoryOrbitals;
        }
        if (OpacityRuleCache.IsAura(p.type))
        {
            category = OpacityCategory.AuraEffects;
            return c.AuraEffects;
        }
        if (p.owner >= 0 && p.owner < Main.maxPlayers)
        {
            if (buffSource && p.damage == 0)
            {
                category = OpacityCategory.AuraEffects;
                return c.AuraEffects;
            }
            if (accessorySource)
            {
                category = OpacityCategory.AccessoryOrbitals;
                return c.AccessoryOrbitals;
            }
            if (p.friendly && p.damage == 0)
            {
                category = OpacityCategory.AuraEffects;
                return c.AuraEffects;
            }
            if (p.friendly)
            {
                bool own = p.owner == Main.myPlayer;
                category = own ? OpacityCategory.OwnProjectiles : OpacityCategory.OtherProjectiles;
                return own ? c.OwnProjectiles : c.OtherProjectiles;
            }
        }
        return 100;
    }

    // Rendering approach adapted from FargoGlobalProjectile.GetAlpha (MIT).
    // See THIRD-PARTY-NOTICES.md for attribution.
    public override Color? GetAlpha(Projectile projectile, Color lightColor)
    {
        var config = ModContent.GetInstance<OpacityConfig>();
        if (Main.dedServ || !config.Enabled)
            return null;

        int opacity = Math.Clamp(Resolve(projectile, config, out var category), 0, 200);
        if (config.DebugMode)
            OpacityDiagnostics.ObserveProjectile(category, projectile.type, opacity);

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
