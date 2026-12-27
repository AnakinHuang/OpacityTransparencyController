using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ProjectileEffectOpacity.Common.Rendering;

// Explicit identities only; not a general nonfriendly bypass. Ordinary color
// flows through Resolve once, with a binary body-only fallback at zero.
public sealed class GuardianDrawControl : ModSystem
{
    private static Type zenithType;
    private static readonly HashSet<ExtendedDrawTarget> zeroSeen = new();

    public override void PostSetupContent()
    {
        if (Main.dedServ) return;
        Mod.Logger.Info("[OTC][GUARDIAN-C2] native body candidate=Terraria/StardustGuardian");
        if (!ModLoader.TryGetMod("ZenithArmor", out var zenith) ||
            !zenith.TryFind<ModProjectile>("ZenithWorld", out var guardian) ||
            guardian.Mod != zenith || guardian.GetType().Assembly != zenith.Code)
        {
            Mod.Logger.Info("[OTC][GUARDIAN-C2] status=Unsupported ZenithWorld owner or type");
            return;
        }
        Type t = guardian.GetType();
        if (t.GetMethod(nameof(ModProjectile.PreDraw), new[] { typeof(Color).MakeByRefType() })?.DeclaringType != typeof(ModProjectile) ||
            t.GetMethod(nameof(ModProjectile.PostDraw), new[] { typeof(Color) })?.DeclaringType != typeof(ModProjectile) ||
            t.GetMethod(nameof(ModProjectile.GetAlpha), new[] { typeof(Color) })?.DeclaringType != typeof(ModProjectile))
        {
            Mod.Logger.Info("[OTC][GUARDIAN-C2] status=Unsupported ZenithWorld draw overrides changed");
            return;
        }
        zenithType = t;
        Mod.Logger.Info("[OTC][GUARDIAN-C2] status=Matched ZenithArmor/ZenithWorld inherited body callbacks");
    }

    internal static bool TryTarget(Projectile p, out ExtendedDrawTarget target)
    {
        target = default;
        if (Main.dedServ || Main.gameMenu || p == null || !p.active || p.hostile || !p.minion ||
            p.owner < 0 || p.owner >= Main.maxPlayers || !Main.player[p.owner].active) return false;
        if (p.type == ProjectileID.StardustGuardian && p.friendly)
        {
            target = ExtendedDrawTarget.StardustGuardian;
            return true;
        }
        if (zenithType != null && p.ModProjectile?.GetType() == zenithType &&
            p.ModProjectile.FullName == "ZenithArmor/ZenithWorld")
        {
            target = ExtendedDrawTarget.ZenithGuardian;
            return true;
        }
        return false;
    }

    internal static void ObserveZero(OpacityConfig c, ExtendedDrawTarget target)
    {
        if (c.DebugMode && zeroSeen.Add(target))
            ModContent.GetInstance<global::ProjectileEffectOpacity.ProjectileEffectOpacity>().Logger.Info(
                "[OTC][GUARDIAN-C2] id=" + ExtendedDrawRegistry.Describe(target).Id +
                " effective=0% action=BodyPreDrawSkipped (not final pixels)");
    }

    public override void PostUpdateEverything()
    {
        if (!Main.dedServ && !Main.gameMenu && !ModContent.GetInstance<OpacityConfig>().DebugMode) zeroSeen.Clear();
    }
    public override void OnWorldLoad() => zeroSeen.Clear();
    public override void OnWorldUnload() => zeroSeen.Clear();
    public override void Unload() { zenithType = null; zeroSeen.Clear(); }
}
