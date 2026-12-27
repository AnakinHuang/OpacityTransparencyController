using System;
using Microsoft.Xna.Framework.Graphics;
using Mono.Cecil;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using MonoMod.RuntimeDetour;
using Terraria;
using Terraria.ModLoader;

namespace ProjectileEffectOpacity.Common.Rendering;

public sealed partial class HiddenParticleSpawns
{
    private static bool FargoEmitter(MethodReference call)
    {
        if (call.HasThis || call.ReturnType.FullName != "System.Void") return false;
        const string root = "FargowiltasSouls.Common.Graphics.Particles.";
        return call.DeclaringType.FullName switch
        {
            root + "Emitters.SparkParticleEmitter" => call.Name is "SpawnSpark" or "SpawnGravitySpark" or "SpawnSparkWithBloom",
            root + "Emitters.SparkleParticleEmitter" => call.Name == "SpawnSmallSparkle",
            root + "Emitters.SmokeParticleEmitter" => call.Name == "SpawnSmoke",
            root + "Emitters.BloomParticleEmitter" => call.Name == "SpawnFadingBloom",
            root + "ParticleTypes.SmokeCloudParticle" => call.Name == "EasySpawn",
            root + "ElectricSpark" or root + "Bubble" or root + "HeartParticle" or root + "FireParticle" or
                root + "AlphaBloomParticle" or root + "FlameParticle" or root + "ExpandingBloomParticle"
                => call.Name == "Spawn",
            _ => false
        };
    }

    // Only direct cosmetic calls in reviewed player content. The same Fargo
    // factories also draw enemy tells. Never suppress the factory globally.
    private void InstallFargo(ref int dustSites, ref int particleSites)
    {
        // Mutant can be installed independently. The Big Suck dust is the
        // only purely cosmetic draw emitter here. Leave every tool preview.
        if (ModLoader.TryGetMod("Fargowiltas", out var mutant))
            Install(mutant.Code.GetType("Fargowiltas.FargoPlayer"), "DrawEffects", 1, 0,
                ref dustSites, ref particleSites, Source.PlayerInstance);
        if (!ModLoader.TryGetMod("FargowiltasSouls", out var souls)) return;
        int prior = hooks.Count, dust = 0, particles = 0;
        void Bind(Mod provider, string callback, int d, int p, params string[] names)
        {
            foreach (string name in names)
            {
                if (!provider.TryFind<ModProjectile>(name, out var mod) || mod.Mod != provider ||
                    mod.GetType().Assembly != provider.Code || FargoEffects.Cue(mod.Type)) continue;
                Install(mod.GetType(), callback, d, p, ref dust, ref particles);
            }
        }
        void Aura(Mod provider, string name, int d, int p)
        {
            var prefix = provider == souls ? "FargowiltasSouls.Content.Items.Accessories." :
                "FargowiltasCrossmod.Content.Calamity.Items.Accessories.";
            Install(provider.Code.GetType(prefix + name), "PostUpdateEquips", d, p, ref dust, ref particles, Source.PlayerArgument);
        }
        Aura(souls, "Forces.ShadowForceDashEffect", 0, 4);
        Aura(souls, "Forces.EarthForceEffect", 0, 3);
        Aura(souls, "Forces.SpiritTornadoEffect", 1, 0);
        Aura(souls, "Enchantments.EbonwoodEffect", 2, 0);
        Aura(souls, "Enchantments.ShadewoodEffect", 2, 0);
        Aura(souls, "Enchantments.SnowEffect", 1, 0);
        Aura(souls, "Enchantments.SolarFlareEffect", 0, 1);
        Install(souls.Code.GetType("FargowiltasSouls.Content.SquirrelWorkshop.Items.WoodlandCharm"),
            "UpdateAccessory", 1, 0, ref dust, ref particles, Source.PlayerArgument);
        // Callback, expected dust and particle site counts, registered IDs.
        Bind(souls, "AI", 0, 1, "BurstingBulbCloud", "DragonSupportMinion", "DukeFishronMinion", "FishNuke",
            "HallowSword", "PhantasmalEyeShot", "ReleasedLeashofCthulhu", "SparklingLoveHeart", "SpiritArrow");
        Bind(souls, "AI", 0, 2, "OrganPileBrain", "Retirang", "SparklingLove", "SparkthrowerHoldout",
            "Spazmaglaive");
        Bind(souls, "AI", 0, 4, "Retiglaive", "TwilightStar");
        Bind(souls, "AI", 1, 0, "BabyBaron", "BaronTuskShrapnel", "BeeDash", "BetsyDash", "BigStinger",
            "BlenderOrbital", "BlenderYoyoProj", "BloodScytheFriendly", "BorealSnowball", "BrambleSlash",
            "CactusNeedle", "CelestialRuneIceSpike", "CirnoIceChunk", "CirnoIceCube", "CoinProjectile",
            "CopperLightning", "CorpseFlower", "CrystallineCongregationProj", "DestroyerWhipLaser",
            "DragonSupportFireball", "EaterBody", "EaterTail", "ElectricWhipLightning", "ElectricWhipProj",
            "EridanusFist", "FargoBulletProj", "FishStickProj", "FleshHandLaser", "ForbiddenTornado",
            "HoneyLightning", "IceShield", "LightslingerBomb", "LithoFlame", "LunarCultistIceSpike",
            "MahogunyLeafProjectile", "MeltedSnowPile", "MeltingSnow", "NatureSporeCloud", "OrganBrainBolt",
            "OrganPileStomach", "PhantasmalBolt", "PhantasmalBoltTrueEye", "PlasmaDeathRay", "PollenProjectile",
            "PufferRang", "PufferSpray", "Razorleaf", "RegurgitatorLaser", "RockslideHeld", "RockslideRock",
            "RockslideSolarFragment", "RollingSnowball", "RoombaPetProj", "SaucerRocket", "ShadowBolt",
            "ShadowEnchantOrb", "ShadowTendril", "ShadowflameBeam", "ShroomiteShroom", "SlimeBall",
            "SlimeBallHoming", "SlimeSpikeFriendly", "SmallStinger", "SnowEnchantMist", "SpectralAbominationn",
            "SpiderEnchantSpiderling", "StyxGazerHandle", "SuperBloodCut", "TheDestroyerProj", "TimberLeafStorm",
            "Tome", "TopazBoltExplosion", "TrawlerFog", "TreeChainsawSplinter", "VineslingerProjectileFriendly");
        Bind(souls, "AI", 1, 1, "DecrepitAirstrikeNuke", "EaterRocket", "EridanusMeteor", "MeteorEnchantMeatball",
            "RegurgitatorMass");
        Bind(souls, "AI", 1, 2, "RegurgitatorHeld");
        Bind(souls, "AI", 1, 4, "Spazmarang");
        Bind(souls, "AI", 2, 0, "ApprenticeFireball", "BlenderCounterweight", "CelestialRuneAncientVision",
            "CelestialRuneLightningArc", "ChloroRay", "DicerPetal", "EridanusBullet", "FargoArrowProj", "HallowRay",
            "LunarCultistLight", "LunarCultistLightningArc", "LunarCultistLightningOrb", "OrganPileHeart",
            "PalladOrb", "PumpkinFlame", "RainUmbrella", "RegurgitatorEye", "RingDeathray", "RocksongProj",
            "SaucerDeathray", "ShadowBall", "ShadowflamesFriendly", "SoulMinion", "SparklingLoveDeathray2",
            "SpookyScythe", "TailWhipProj");
        Bind(souls, "AI", 2, 3, "StyxGazer");
        Bind(souls, "AI", 3, 0, "CrystalSkull", "EaterRocketJr", "FleshHandHungry", "FriendRay", "LightslingerShot",
            "RailgunBlast", "RoseTintedVisorDeathray", "VenomousFlames");
        Bind(souls, "AI", 4, 0, "CelestialRuneFireball", "FleshHandHeld", "LunarCultistFireball");
        Bind(souls, "AI", 5, 0, "GeyserFriendly", "NebulaShot");
        Bind(souls, "AI", 6, 0, "OrbitingStar");
        Bind(souls, "OnHitNPC", 0, 1, "Cannonball", "EyeleashFlail", "FishNuke", "GhostCutlass",
            "HallowReflectStar", "LeashofCthulhuFlail", "ReleasedLeashofCthulhu", "RetiglaiveFireball",
            "TwilightStarSpawn");
        Bind(souls, "OnHitNPC", 0, 2, "EnchantedLifebladeProjectile");
        Bind(souls, "OnHitNPC", 1, 0, "AcornLog", "CopperLightning", "ElectricWhipLightning", "HallowSword",
            "HoneyLightning", "MeltingSnow", "NanoBlade", "PlasmaArrow", "PlasmaDeathRay", "PufferRang",
            "RegurgitatorLaser", "RockslideRock", "SpiderEnchantSpiderling", "SpiritShotFriendly",
            "TheDestroyerProj");
        Bind(souls, "OnHitNPC", 1, 1, "BaronTuskShrapnel", "DicerPetal", "GoldCannonball", "RegurgitatorMass",
            "SilverCannonball");
        Bind(souls, "OnHitNPC", 2, 0, "LithoFlame");
        Bind(souls, "OnHitNPC", 4, 0, "DragonBreathProj");
        Bind(souls, "OnKill", 0, 1, "AbomMinionScythe", "AbomMinionSickle", "BigStinger", "DecrepitAirstrikeNuke",
            "EaterRocket", "LightslingerBomb", "SmallStinger", "StyxSickle", "TwilightStar");
        Bind(souls, "OnKill", 0, 3, "NekomiAxe", "SparklingLoveBig");
        Bind(souls, "OnKill", 1, 0, "AbomScytheFriendly", "Acorn", "AcornLog", "AcornProjectileExplosion",
            "ApprenticeFireball", "BaronTuskShrapnel", "BeeDash", "BeetleEnchantBeetle", "BetsyDash", "BigSting22",
            "Bonez", "BorealSnowball", "BrambleSlash", "Bubble", "CactusNeedle", "CelestialRuneLightningArc",
            "ChloroRay", "CirnoIceCube", "CosmosForceMoon", "CrystallineCongregationProj", "DaiyoLeaf",
            "DecrepitAirstrikeNukeSplinter", "DestroyerBody", "DestroyerBody2", "DestroyerHead", "DestroyerHead2",
            "DestroyerTail", "DestroyerTail2", "DevRocket", "DragonFireball", "DragonSupportFireball",
            "DungeonGuardian", "DungeonGuardianNecro", "EridanusBullet", "EyeleashProjectile", "FishStickShark",
            "FleshHandHungry", "FleshHandLaser", "FrostShardFriendly", "GelatinCrystalProj", "GildedSceptreProj",
            "HallowRay", "HellBone", "HellBonez", "HellSkeletron", "HellSkull2", "JungleMimicSummonCoin",
            "LeashofCthulhuEyeProjectile", "LifeForceBeetle", "LifeForceWasp", "LunarCultistLight",
            "LunarCultistLightningArc", "MahogunyLeafProjectile", "MeltingSnow", "MystiaNote", "MystiaNote2",
            "PalmwoodShot", "PenetratorArc", "PlasmaArrow", "PlasmaProj", "PollenProjectile", "PrimeLaser",
            "PufferSpray", "RainUmbrella", "Razorleaf", "RegurgitatorLaser", "RegurgitatorMass",
            "RockslideSolarFragment", "RumiaOrb", "SandstoneBoulder", "SandstoneShrapnel", "SaucerLaser",
            "ShadowflamesFriendly", "SlimeBallHoming", "SparkthrowerEmber", "SpectralAbominationn", "SpectreSpirit",
            "SpiritArrow", "SpiritShotFriendly", "SpookyScythe", "StyxScythe", "SupremeDash", "TimberLeafStorm",
            "TreeChainsawSplinter", "VineslingerProjectileFriendly", "Whirlpool", "WriggleFly");
        Bind(souls, "OnKill", 2, 0, "CelestialRuneAncientVision", "EridanusMeteor", "FargoBulletProj",
            "FishStickProj", "LightslingerShot", "MiniAcorn", "PalladOrb", "RegurgitatorEye", "RockslideRock",
            "RocksongProj", "ShadowBall", "ShadowBolt", "SlimeBall");
        Bind(souls, "OnKill", 2, 1, "EaterRocketJr", "KamikazePixie");
        Bind(souls, "OnKill", 3, 0, "DynamiteSquirrel", "GibExplosion", "GolemHeadProj", "NebulaShot",
            "SaucerRocket");
        Bind(souls, "OnKill", 5, 0, "CelestialRuneFireball", "LunarCultistFireball");
        Bind(souls, "OnKill", 7, 0, "VortexRitualProj");
        Bind(souls, "OnSpawn", 0, 1, "HallowReflectStar");
        Bind(souls, "OnSpawn", 0, 2, "NatureSporeCloud", "SnowEnchantMist");
        Bind(souls, "OnSpawn", 1, 0, "PalmwoodShot", "RegurgitatorEye", "SandstoneBoulder", "SuperBloodCut");
        Bind(souls, "PostAI", 1, 0, "BeelProjectile", "CirnoMinion", "DaiyouseiMinion", "MystiaMinion",
            "RumiaMinion", "WriggleMinion");
        Bind(souls, "PostAI", 2, 0, "DynamiteSquirrel");
        Bind(souls, "PreAI", 0, 2, "OmmatophoreStaffProj");
        Bind(souls, "PreAI", 1, 0, "NanoBase", "TheLightningRodProj", "TreeChainsawProj");
        Bind(souls, "PreAI", 1, 1, "AcornHammerProj");
        Bind(souls, "PreAI", 2, 0, "WaterStream");
        Bind(souls, "PreAI", 2, 1, "DynamiteSquirrel");
        Bind(souls, "PreAI", 7, 0, "MoonBowHeld");

        if (ModLoader.TryGetMod("FargowiltasCrossmod", out var dlc) &&
            ModLoader.HasMod("CalamityMod"))
        {
            Bind(dlc, "AI", 0, 1, "SulphurCloud", "SulphurParticulate");
            Bind(dlc, "AI", 0, 2, "ClamSlam");
            Bind(dlc, "AI", 1, 0, "GaleSpine", "HydrothermicVentShot", "MarniteLaser");
            Bind(dlc, "OnHitNPC", 0, 1, "ClamSlam");
            Bind(dlc, "OnKill", 0, 1, "SulphurBubble");
            Bind(dlc, "OnKill", 1, 0, "BatMode", "DaedalusArrow", "VictideSpike");
            Aura(dlc, "Forces.GaleJumpEffect", 0, 2);
            Aura(dlc, "Enchantments.AerospecJumpEffect", 1, 0);
            Aura(dlc, "Enchantments.EmpyreanEffect", 0, 1);
            Aura(dlc, "Enchantments.PlaguebringerEffect", 0, 1);
            Aura(dlc, "Enchantments.TitanHeartEffect", 1, 0);
            Aura(dlc, "Enchantments.UmbraphileEffect", 2, 0);
            if (ModLoader.HasMod("Luminance"))
                InstallLuminance(dlc);
        }
        dustSites += dust;
        particleSites += particles;
        Mod.Logger.Info($"OTC: Fargo filters={hooks.Count - prior}, dust={dust}, emitters={particles}");
    }

    private void InstallLuminance(Mod dlc)
    {
        const string prefix = "FargowiltasCrossmod.Content.Calamity.";
        void Add(string type, string method, ILContext.Manipulator edit)
        {
            try
            {
                var entry = dlc.Code.GetType(prefix + type)?.GetMethod(method, Instance);
                if (entry == null || entry.IsStatic || entry.ContainsGenericParameters || entry.GetMethodBody() == null ||
                    entry.ReturnType != typeof(void) || (method == "RenderPixelatedPrimitives"
                        ? !typeof(ModProjectile).IsAssignableFrom(entry.DeclaringType) ||
                          entry.GetParameters() is not [{ ParameterType: var batch }] || batch != typeof(SpriteBatch)
                        : entry.GetParameters().Length == 0 || entry.GetParameters()[0].ParameterType != typeof(Player)))
                    throw new MissingMethodException();
                hooks.Add(new ILHook(entry, edit));
            }
            catch (Exception ex)
            {
                Mod.Logger.Warn($"OTC: retaining original {type}.{method} ({ex.GetType().Name}).");
            }
        }
        // Luminance draws this trail independently of Main.DrawProjDirect.
        Add("Projectiles.HydrothermicVentShot", "RenderPixelatedPrimitives", il =>
        {
            var cur = new ILCursor(il);
            var run = cur.DefineLabel();
            cur.Emit(OpCodes.Ldarg_0);
            cur.Emit(OpCodes.Call, typeof(ModProjectile).GetProperty(nameof(ModProjectile.Projectile)).GetMethod);
            cur.EmitDelegate<Func<Projectile, bool>>(ZeroOpacityDrawing.SkipDraw);
            cur.Emit(OpCodes.Brfalse, run);
            cur.Emit(OpCodes.Ret);
            cur.MarkLabel(run);
        });
        const string reaver = "Items.Accessories.Enchantments.ReaverEffect";
        Add(reaver, "PostUpdateEquips", Reaver);
        Add(reaver, "ActiveSkillJustPressed", Reaver);
        Add("Items.Accessories.Forces.ElementsForceEffect", "ActiveSkillJustPressed", Reaver);
    }

    // Skip only new ReaverSpark(...).Spawn() with a discarded return value.
    // Skill state, dash delay, stat changes and boss-owned particles survive.
    private static void Reaver(ILContext il)
    {
        Instruction start = null;
        foreach (var op in il.Body.Instructions)
        {
            if (op.OpCode != OpCodes.Newobj || op.Operand is not MethodReference ctor ||
                ctor.DeclaringType.FullName != "FargowiltasCrossmod.Assets.Particles.ReaverSpark" ||
                ctor.Parameters.Count != 8 || op.Next?.OpCode != OpCodes.Callvirt ||
                op.Next.Operand is not MethodReference spawn ||
                spawn.FullName != "Luminance.Core.Graphics.Particle Luminance.Core.Graphics.Particle::Spawn()" ||
                op.Next.Next?.OpCode != OpCodes.Pop) continue;
            if (start != null) throw new InvalidOperationException();
            start = op;
        }
        if (start == null) throw new InvalidOperationException();
        var cur = new ILCursor(il);
        cur.Goto(start, MoveType.AfterLabel);
        var keep = cur.DefineLabel();
        cur.Emit(OpCodes.Ldarg_1);
        cur.EmitDelegate<Func<Player, bool>>(ZeroOpacityDrawing.SkipAuraParticle);
        cur.Emit(OpCodes.Brfalse, keep);
        for (int i = 0; i < 8; i++) cur.Emit(OpCodes.Pop);
        cur.Emit(OpCodes.Br, il.DefineLabel(start.Next.Next.Next));
        cur.MarkLabel(keep);
    }
}
