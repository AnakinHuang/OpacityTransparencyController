using System;
using System.Collections.Generic;
using System.Reflection;
using Mono.Cecil;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using MonoMod.RuntimeDetour;
using Terraria;
using Terraria.ModLoader;

namespace ProjectileEffectOpacity.Common.Rendering;

// Restrict edits to direct cosmetic calls on a known projectile. Never detour
// global dust/particle factories: a nested NPC hit or a boss telegraph can use
// exactly the same factory, on the same thread and in the same update.
public sealed partial class HiddenParticleSpawns : ModSystem
{
    private const BindingFlags Instance = BindingFlags.Instance | BindingFlags.DeclaredOnly |
        BindingFlags.Public | BindingFlags.NonPublic;
    private readonly List<ILHook> hooks = new();
    private static readonly (string Method, int Dust)[] Vanilla =
    {
        ("AI_001", 112), ("AI_009_MagicMissiles", 5), ("AI_019_Spears", 13),
        ("AI_026", 20), ("AI_062", 9), ("AI_067_FreakingPirates", 5), ("AI_075", 13),
        ("AI_120_StardustGuardian", 6), ("AI_121_StardustDragon", 3),
        ("AI_130_FlameBurstTower", 6), ("AI_131_FlameBurstShot", 1), ("AI_137_LightningAura", 3),
        ("AI_152_SuperStarSlash", 3), ("AI_162_TigerPounce", 2), ("AI_165_Whip", 11),
        ("AI_168_FirstFractal", 1), ("AI_169_Smolstars", 1), ("AI_177_IceWhipSlicer", 3),
        ("AI_179_FairyQueenLance", 1), ("AI_181_FairyQueenRangedItemShot", 1),
        ("AI_188_LightsBane", 1), ("AI_189_Volcano", 4), ("AI_190_NightsEdge", 9),
        ("AI_191_TrueNightsEdge", 4), ("AI_193_Flamethrower", 2), ("AI_194_HorsemanPumpkin", 1),
        ("EmitEnchantmentVisualsAt", 11)
    };

    // Total factory counts include protected or otherwise unsupported effects.
    private static readonly (string Type, int Dust, int Particles)[] Calamity =
    {
        ("Summon.DazzlingStabber", 3, 5), ("Summon.LiliesOfFinalityAoE", 1, 2),
        ("Summon.ProfanedEnergy", 2, 3), ("Summon.SiriusQuasar", 1, 2),
        ("Summon.StellarTorusSummon", 2, 2), ("Summon.MirrorofKalandraMinions.Starforge", 1, 1),
        ("Summon.MirrorofKalandraMinions.StarforgeBlast", 0, 1), ("Melee.EarthMeteor", 0, 6),
        ("Melee.Yoyos.OblivionYoyo", 3, 11), ("Magic.CosmicTentacle", 4, 6),
        ("Magic.HeliumFlashBlast", 3, 11), ("Ranged.DragonsBreathFlames", 3, 8),
        ("Rogue.SupernovaBomb", 1, 12), ("Rogue.SupernovaStealthBoom", 1, 20)
    };

    public override void PostSetupContent()
    {
        if (Main.dedServ) return;
        int dustSites = 0, particleSites = 0;
        foreach (var entry in Vanilla)
            Install(typeof(Projectile), entry.Method, entry.Dust, 0, ref dustSites, ref particleSites);

        if (ModLoader.TryGetMod("CalamityMod", out var calamity))
        {
            // Non-public ABI. A particle's importance, constructor or layer may
            // change between releases even when its class name stays the same.
            Guid build = calamity.Code?.ManifestModule.ModuleVersionId ?? Guid.Empty;
            if (CalamityAircraft.Reviewed(build))
            {
                // Only the seven verified dust calls. Flight, bullet selection,
                // missile splitting, explosion damage and sound still run.
                const string ns = "CalamityMod.Projectiles.Summon.";
                Install(calamity.Code.GetType(ns + "TacticalPlagueJet"), "AI", 1, 0, ref dustSites, ref particleSites);
                Install(calamity.Code.GetType(ns + "BlackHawkSummon"), "AI", 1, 0, ref dustSites, ref particleSites);
                Install(calamity.Code.GetType(ns + "CosmicViperSummon"), "AI", 2, 0, ref dustSites, ref particleSites);
                foreach (string rocket in new[] { "CosmicViperConcussionMissile", "CosmicViperHomingRocket", "CosmicViperSplittingRocket" })
                    Install(calamity.Code.GetType(ns + rocket), "OnKill", 1, 0, ref dustSites, ref particleSites);
            }
            if (build == new Guid("7614607c-68d0-4303-b15c-f81f41595072"))
            {
                InstallBee(calamity, ref dustSites);
                // EndoFire has no visible sprite. Its flame and the ice
                // trail/burst are local Dust.NewDust sites, not child shots.
                foreach (string name in new[] { "EndoFire", "EndoIceShard" })
                {
                    var type = calamity.Code.GetType("CalamityMod.Projectiles.Summon." + name);
                    Install(type, "AI", 1, 0, ref dustSites, ref particleSites, Source.Endogenesis);
                    if (name == "EndoIceShard")
                        Install(type, "OnKill", 1, 0, ref dustSites, ref particleSites, Source.Endogenesis);
                }
                foreach (var entry in Calamity)
                    Install(calamity.Code.GetType("CalamityMod.Projectiles." + entry.Type), "AI",
                        entry.Dust, entry.Particles, ref dustSites, ref particleSites);
            }
            else Mod.Logger.Info("OTC: other Calamity particle sites are unverified for this build and remain untouched.");
        }
        InstallFargo(ref dustSites, ref particleSites);
        Mod.Logger.Info($"OTC: zero-opacity spawn filters loaded. Methods={hooks.Count} Dust={dustSites} Particles={particleSites}");
    }

    private enum Source { Projectile, PlayerArgument, PlayerInstance, Endogenesis }
    private void Install(Type type, string name, int expectedDust, int expectedParticles,
        ref int dustSites, ref int particleSites, Source source = Source.Projectile)
    {
        try
        {
            var method = type?.GetMethod(name, Instance);
            if (method == null || method.IsStatic || (method.ReturnType != typeof(void) && !(name == "PreAI" && method.ReturnType == typeof(bool))) ||
                ((source is Source.Projectile or Source.Endogenesis) && type != typeof(Projectile) && !typeof(ModProjectile).IsAssignableFrom(type)) ||
                (source == Source.PlayerInstance && !typeof(ModPlayer).IsAssignableFrom(type)) ||
                (source == Source.PlayerArgument && (method.GetParameters().Length == 0 ||
                    method.GetParameters()[0].ParameterType != typeof(Player))))
                throw new MissingMethodException();
            int matches = 0;
            var hook = new ILHook(method, il =>
            {
                matches = Edit(il, type != typeof(Projectile), expectedDust, expectedParticles, source);
            });
            if (matches == 0)
            {
                hook.Dispose();
                Mod.Logger.Debug($"OTC: no compatible particle sites in {type.Name}.{name}.");
                return;
            }
            hooks.Add(hook);
            dustSites += expectedDust;
            particleSites += matches - expectedDust;
        }
        catch (Exception ex)
        {
            Mod.Logger.Warn($"OTC: retaining original spawns in {type?.Name}.{name} ({ex.GetType().Name}).");
        }
    }

    private const string Spawn = "System.Void CalamityMod.Particles.GeneralParticleHandler::SpawnParticle(" +
        "CalamityMod.Particles.Particle,System.Boolean,System.Nullable`1<CalamityMod.Enums.GeneralDrawLayer>)";

    private static bool CosmeticConstructor(Instruction call, out Instruction start)
    {
        start = call.Previous?.Previous?.Previous?.Previous?.Previous;
        if (start == null || start.OpCode != OpCodes.Newobj ||
            start.Operand is not MethodReference ctor || ctor.DeclaringType.Namespace != "CalamityMod.Particles" ||
            ctor.DeclaringType.Name is not ("CustomSpark" or "GlowSparkParticle" or "SparkParticle" or
                "SmallSmokeParticle" or "GenericBloom" or "MediumMistParticle" or "ArianeFakeDust" or
                "CustomPulse" or "PointParticle" or "TimedSmokeParticle" or "CritSpark" or "GenericSparkle" or "SparkleParticle")) return false;
        // Only direct 'new ..., false, default(layer)' calls. Never skip an
        // object stored for later use, an important effect or an explicit layer.
        return start.Next.MatchLdcI4(0) && start.Next.Next.MatchLdloca(out int address) &&
            call.Previous.Previous.OpCode == OpCodes.Initobj &&
            call.Previous.Previous.Operand is TypeReference layer &&
            layer.FullName == "System.Nullable`1<CalamityMod.Enums.GeneralDrawLayer>" &&
            call.Previous.MatchLdloc(out int local) && local == address;
    }

    private static bool DustCall(MethodReference method) =>
        method.DeclaringType.FullName == "Terraria.Dust" && !method.HasThis &&
        ((method.Name == "NewDust" && method.Parameters.Count == 9 && method.ReturnType.FullName == "System.Int32") ||
         (method.ReturnType.FullName == "Terraria.Dust" &&
            ((method.Name == "NewDustDirect" && method.Parameters.Count == 9) ||
             (method.Name == "NewDustPerfect" && method.Parameters.Count == 6))));

    private static int Edit(ILContext il, bool modded, int expectedDust, int expectedParticles, Source source)
    {
        var sites = new List<(Instruction First, Instruction Last)>();
        int dust = 0, particles = 0;
        foreach (var instruction in il.Body.Instructions)
        {
            if (instruction.OpCode != OpCodes.Call || instruction.Operand is not MethodReference call ||
                instruction.Next == null) continue;
            if (DustCall(call))
            {
                if (source == Source.Endogenesis && call.ReturnType.FullName != "System.Int32") return 0;
                dust++;
                sites.Add((instruction, instruction));
            }
            else if (modded && FargoEmitter(call))
            {
                particles++;
                sites.Add((instruction, instruction));
            }
            else if (modded && call.FullName == Spawn)
            {
                particles++;
                if (CosmeticConstructor(instruction, out var start))
                    sites.Add((start, instruction));
            }
        }
        if (dust != expectedDust || particles != expectedParticles) return 0;

        var cursor = new ILCursor(il);
        for (int i = sites.Count - 1; i >= 0; i--)
        {
            var (first, last) = sites[i];
            var method = (MethodReference)first.Operand;
            bool isDust = first == last && DustCall(method);
            // Leave the original arguments (and their side effects) alone
            // until the last point before allocation. The zero path consumes
            // exactly those arguments and returns Terraria's own no-dust slot.
            cursor.Goto(first, MoveType.AfterLabel);
            var keep = cursor.DefineLabel();
            if (source is Source.Projectile or Source.Endogenesis)
            {
                cursor.Emit(OpCodes.Ldarg_0);
                if (modded)
                    cursor.Emit(OpCodes.Call, typeof(ModProjectile).GetProperty(nameof(ModProjectile.Projectile)).GetMethod);
                if (isDust) cursor.EmitDelegate<Func<Projectile, bool>>(ZeroOpacityDrawing.SkipDust);
                else cursor.EmitDelegate<Func<Projectile, bool>>(ZeroOpacityDrawing.SkipParticle);
            }
            else
            {
                cursor.Emit(source == Source.PlayerInstance ? OpCodes.Ldarg_0 : OpCodes.Ldarg_1);
                if (source == Source.PlayerInstance)
                    cursor.Emit(OpCodes.Call, typeof(ModPlayer).GetProperty(nameof(ModPlayer.Player)).GetMethod);
                if (isDust) cursor.EmitDelegate<Func<Player, bool>>(ZeroOpacityDrawing.SkipAuraDust);
                else cursor.EmitDelegate<Func<Player, bool>>(ZeroOpacityDrawing.SkipAuraParticle);
            }
            cursor.Emit(OpCodes.Brfalse, keep);
            for (int j = 0; j < method.Parameters.Count; j++) cursor.Emit(OpCodes.Pop);
            if (isDust)
            {
                if (method.ReturnType.FullName == "System.Int32") cursor.Emit(OpCodes.Ldc_I4, Main.maxDust);
                else cursor.EmitDelegate<Func<Dust>>(static () => Main.dust[Main.maxDust]);
            }
            cursor.Emit(OpCodes.Br, il.DefineLabel(last.Next));
            cursor.MarkLabel(keep);
            if (isDust && source == Source.Endogenesis)
            {
                // Only the successful factory path reaches the tint. The
                // skip path still returns the untouched no-dust sentinel.
                cursor.Goto(last, MoveType.After);
                cursor.Emit(OpCodes.Ldarg_0);
                cursor.EmitDelegate<Func<int, ModProjectile, int>>(EndoDust);
            }
        }
        return sites.Count;
    }

    internal static int EndoDust(int index, ModProjectile source)
    {
        var shot = source.Projectile;
        if ((uint)index >= Main.maxDust || Main.dust[index] is not { active: true } dust ||
            !ZeroOpacityDrawing.IsEndogenesisAttack(shot.type) || Main.gameMenu || Main.dedServ ||
            !shot.TryGetGlobalProjectile<OpacityProjectile>(out var global) || !global.IsPlayerEffect(shot))
            return index;
        int opacity = global.Resolve(shot, ModContent.GetInstance<OpacityConfig>(), out _);
        if (opacity < 100)
        {
            // Scale just this newly emitted mote. Ice and flame dust may
            // ignore alpha in their additive pass, so shrink the sprite too.
            dust.alpha = 255 - (255 - Math.Clamp(dust.alpha, 0, 255)) * opacity / 100;
            dust.scale *= MathF.Sqrt(opacity * .01f);
        }
        return index;
    }

    public override void Unload()
    {
        for (int i = hooks.Count - 1; i >= 0; i--)
        {
            try { hooks[i].Dispose(); }
            catch (Exception ex) { Mod.Logger.Warn("OTC: particle hook detach failed. " + ex.GetType().Name); }
        }
        hooks.Clear();
    }
}
