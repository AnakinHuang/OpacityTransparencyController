using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.DataStructures;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;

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

    private static bool Contains(List<ProjectileDefinition> definitions, int type)
    {
        if (definitions == null || type <= 0)
            return false;

        foreach (var definition in definitions)
            if (definition != null && definition.Type == type)
                return true;
        return false;
    }

    internal int Resolve(Projectile p, OpacityConfig c)
    {
        if (!c.Enabled || p.type <= 0 || p.type >= ProjectileLoader.ProjectileCount)
            return 100;
        if (Contains(c.ExcludedTypes, p.type)) return 100;
        if (p.hostile) return c.HostileProjectiles;
        if (ProjectileID.Sets.LightPet[p.type]) return c.LightPets;
        if (p.minion || p.sentry || p.minionSlots > 0f) return c.Minions;
        if (Main.projPet[p.type]) return c.Pets;
        if (Contains(c.OrbitalTypes, p.type)) return c.AccessoryOrbitals;
        if (Contains(c.AuraTypes, p.type)) return c.AuraEffects;
        if (p.owner >= 0 && p.owner < Main.maxPlayers)
        {
            if (buffSource && p.damage == 0) return c.AuraEffects;
            if (accessorySource) return c.AccessoryOrbitals;
            if (p.friendly && p.damage == 0) return c.AuraEffects;
            if (p.friendly) return p.owner == Main.myPlayer ? c.OwnProjectiles : c.OtherProjectiles;
        }
        return 100;
    }

    // Rendering approach adapted from FargoGlobalProjectile.GetAlpha (MIT).
    // See THIRD-PARTY-NOTICES.md for attribution.
    public override Color? GetAlpha(Projectile projectile, Color lightColor)
    {
        var config = ModContent.GetInstance<OpacityConfig>();
        int opacity = Resolve(projectile, config);
        // 100 means native drawing, not fully opaque pixels. Preserve the
        // exact existing path for disabled, excluded and neutral settings.
        if (opacity == 100)
            return null;
        if (opacity <= 0)
            return Color.Transparent;

        float multiplier = MathHelper.Clamp(opacity / 100f, 0f, 2f);
        Color? customColor = projectile.ModProjectile?.GetAlpha(lightColor);
        // FNA Color multiplication saturates each RGBA channel at 255.
        // Above 100 is relative amplification, not alpha greater than one.
        return customColor.HasValue
            ? customColor.Value * multiplier
            : lightColor * projectile.Opacity * multiplier;
    }
}
