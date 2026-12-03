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

    public override void OnSpawn(Projectile projectile, IEntitySource source)
    {
        accessorySource = source is EntitySource_Accessory;
        buffSource = source is EntitySource_Buff;
    }

    private static bool Contains(List<ProjectileDefinition> definitions, int type)
    {
        foreach (var definition in definitions)
            if (definition != null && definition.Type == type && type > 0)
                return true;
        return false;
    }

    internal int Resolve(Projectile p, OpacityConfig c)
    {
        if (!c.Enabled || Contains(c.ExcludedTypes, p.type)) return 100;
        if (p.hostile) return c.HostileProjectiles;
        if (ProjectileID.Sets.LightPet[p.type]) return c.LightPets;
        if (p.minion || p.sentry) return c.Minions;
        if (Main.projPet[p.type]) return c.Pets;
        if (Contains(c.OrbitalTypes, p.type)) return c.AccessoryOrbitals;
        if (Contains(c.AuraTypes, p.type)) return c.AuraEffects;
        if (p.owner >= 0 && p.owner < Main.maxPlayers)
        {
            if (accessorySource && p.damage == 0) return c.AccessoryOrbitals;
            if (buffSource && p.damage == 0) return c.AuraEffects;
            if (accessorySource) return c.AccessoryOrbitals;
            if (p.friendly && p.damage == 0) return c.AuraEffects;
            if (p.friendly) return p.owner == Main.myPlayer ? c.OwnProjectiles : c.OtherProjectiles;
        }
        return 100;
    }

    public override bool PreDraw(Projectile projectile, ref Color lightColor)
    {
        var config = ModContent.GetInstance<OpacityConfig>();
        int opacity = Resolve(projectile, config);
        if (opacity == 100) return true;
        lightColor *= MathHelper.Clamp(opacity / 100f, 0f, 1f);
        return opacity != 0;
    }
}
