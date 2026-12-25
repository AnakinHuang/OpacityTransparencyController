using System;
using ProjectileEffectOpacity.Common.Diagnostics;
using Terraria;
using Terraria.ModLoader;

namespace ProjectileEffectOpacity.Common.Rendering;

// Resolve once at registration. Neutral auras are explicitly identified;
// neither a local owner nor a "friendly" flag makes a world marker safe.
internal static class FargoEffects
{
    private enum Group : byte { Default, Cue, Shot, Minion, Orbital, Aura, Weapon, Set }
    private static Group[] types = Array.Empty<Group>();
    internal static void Clear() => types = Array.Empty<Group>();
    internal static void Prepare(int count)
    {
        types = new Group[count];
        for (int i = Terraria.ID.ProjectileID.Count; i < count; i++)
            types[i] = Classify(ProjectileLoader.GetProjectile(i));
    }
    private static Group At(int type) => (uint)type < types.Length ? types[type] : Group.Default;
    internal static bool Cue(int type) => At(type) == Group.Cue;
    internal static bool Reviewed(int type) => At(type) is not (Group.Cue or Group.Default);
    internal static bool BossDrop(ModProjectile mod) => mod?.Mod.Name == "FargowiltasSouls" &&
        mod.GetType().Namespace switch
        {
            "FargowiltasSouls.Content.Bosses.CursedCoffin.Drops" => mod.Name is "EgyptianFlailProjectile" or
                "GildedSceptreProj" or "NekhakhaExplosion" or "SandstoneBoulder" or "SandstoneShrapnel" or
                "SpiritArrow" or "SpiritArrowFlame" or "SpiritLongbowHoldout",
            "FargowiltasSouls.Content.Bosses.CursedCoffin.SummoningMethod" => mod.Name is "SoulMinion" or "SoulpiercerProj",
            "FargowiltasSouls.Content.Bosses.DragonSnatcher.Drops" => mod.Name is "BurstingBulbProjectile" or "VenomousFlames",
            "FargowiltasSouls.Content.Bosses.MutantBoss" => mod.Name == "MutantSpearThrownFriendly",
            _ => false
        };

    private static Group Classify(ModProjectile mod)
    {
        if (mod == null) return Group.Default;
        string name = mod.Name;
        string ns = mod.GetType().Namespace ?? "";
        if (mod.Mod.Name == "Fargowiltas")
        {
            // Mutant's nukes, explosives, instabuild previews, false hearts
            // and summons are gameplay cues, including friendly and idle ones.
            if (name == "CoolCrab") return Group.Default;
            return ns.StartsWith("Fargowiltas.Content.", StringComparison.Ordinal) ? Group.Cue : Group.Default;
        }
        if (mod.Mod.Name == "FargowiltasCrossmod" && ns == "FargowiltasCrossmod.Content.Calamity.Projectiles")
            return name switch
            {
                "WulfrumScanner" => Group.Minion,
                "FathomAngler" or "EmpyreanStar" or "VictideSpike" => Group.Orbital,
                "BatMode" or "SulphurBubble" or "SulphurCloud" or "SulphurParticulate" => Group.Aura,
                "AstralTrailStar" or "BrimflameBurst" or "ClamSlam" or "DaedalusArrow" or "GaleSpine" or
                    "HydrothermicVentShot" or "MarniteLaser" => Group.Shot,
                _ => Group.Default
            };
        if (mod.Mod.Name != "FargowiltasSouls") return Group.Default;
        if (name is "GrazeRing" or "RemoteScanTelegraph" or "TimsInspectProjectile" or "NecroGrave" or
            "NymphHeart" or "GrowingPumpkin" or "FossilBone" or "MoonChaliceCup" or "CreeperHitbox" or
            "MechLureProjectile" or "StyxToken" or "NekomiToken" or "GladiatorStandard" or "SpiritTornado" ||
            ns.StartsWith("FargowiltasSouls.Content.Projectiles.Eternity.", StringComparison.Ordinal)) return Group.Cue;
        if (BossDrop(mod)) return name switch
        {
            "SoulMinion" => Group.Minion,
            "SpiritLongbowHoldout" => Group.Weapon,
            _ => Group.Shot
        };
        if (ns == "FargowiltasSouls.Content.Projectiles.Weapons.Minions") return Group.Minion;
        if (ns.StartsWith("FargowiltasSouls.Content.Projectiles.Accessories", StringComparison.Ordinal))
            return name switch
            {
                "EbonwoodAuraProj" or "MoltenAuraProj" or "PungentAuraProj" or "ShadewoodAuraProj" or
                    "TurtleShield" or "IceShield" or "SnowEnchantMist" or "TrawlerFog" => Group.Aura,
                "CosmosForceMoon" or "TerrariaSoulMoon" or "ShadowEnchantOrb" or "BeetleEnchantBeetle" or
                    "LifeForceBeetle" or "LifeForceSpider" or "LifeForceWasp" or "RainUmbrella" or
                    "TitaniumShard" or "ShadowBall" or "FlightBall" => Group.Orbital,
                _ => Group.Default
            };
        return name switch
        {
            "MoonBowHeld" or "RefractorBlasterHoldout" or "CrystallineCongregationHeld" or
                "RocksongHeld" or "FleshHandHeld" or "RockslideHeld" or "AcornCannonHeld" or
                "PenetratorHeld" or "RuneWizardStaffHeld" or "DiffractorBlasterHeld" or "RegurgitatorHeld" or
                "RockeaterLauncherHeld" or "SparkthrowerHoldout" => Group.Weapon,
            "NekomiAxe" or "NekomiDevi" or "StyxGazerArmor" => Group.Set,
            "OrbitingStar" => Group.Orbital,
            _ => Group.Default
        };
    }

    internal static OpacityCategory Category(int type, OpacityConfig config)
    {
        if (!config.AutoExtendedDrawing) return OpacityCategory.Unclassified;
        return At(type) switch
        {
            Group.Aura => OpacityCategory.AuraEffects,
            Group.Minion => OpacityCategory.Minions,
            Group.Orbital => OpacityCategory.AccessoryOrbitals,
            Group.Weapon => OpacityCategory.WeaponAppearance,
            Group.Set => OpacityCategory.ArmorSetEffects,
            _ => OpacityCategory.Unclassified
        };
    }
}
