using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ProjectileEffectOpacity.Common.Rendering;

// Temporary local diagnostic. Never skips a mod's unknown PreDraw,
// changes projectile state, or matches a texture/runtime mod index.
internal static class GuardianDrawProbe
{
    private static readonly HashSet<(string Id, string Stage)> seen = new();

    internal static void Reset() => seen.Clear();

    private static bool Enabled(OpacityConfig c) =>
        !Main.dedServ && !Main.gameMenu && c.DebugMode && c.GuardianDrawProbe;

    private static bool Local(Projectile p) => p != null && p.active && p.owner == Main.myPlayer;

    internal static bool ShouldHideNative(Projectile p, OpacityConfig c)
    {
        if (!Enabled(c) || !c.Enabled || !c.ExperimentalHideStardustGuardian ||
            !Local(p) || p.type != ProjectileID.StardustGuardian || p.hostile || !p.friendly ||
            !p.TryGetGlobalProjectile<OpacityProjectile>(out var global)) return false;
        return global.Resolve(p, c, out var category) == 0 &&
            category == global::ProjectileEffectOpacity.Common.Diagnostics.OpacityCategory.Minions;
    }

    internal static void Observe(Projectile p, OpacityConfig c, string stage)
    {
        if (!Enabled(c) || !Local(p)) return;
        string id = p.type == ProjectileID.StardustGuardian ? "Terraria/StardustGuardian" :
            p.ModProjectile?.FullName == "ZenithArmor/ZenithWorld" ? "ZenithArmor/ZenithWorld" : null;
        if (id == null || !seen.Add((id, stage))) return;
        string methods = "";
        if (stage == "PreDraw" && p.ModProjectile is ModProjectile mod)
        {
            // Report the actual declaring types, not an inference that an
            // override draws anything. No third-party callback invocation.
            try
            {
                var type = mod.GetType();
                string Owner(string name, Type arg) =>
                    type.GetMethod(name, new[] { arg })?.DeclaringType?.FullName ?? "Unavailable";
                methods = " pre=" + Owner(nameof(ModProjectile.PreDraw), typeof(Color).MakeByRefType()) +
                    " post=" + Owner(nameof(ModProjectile.PostDraw), typeof(Color)) +
                    " alpha=" + Owner(nameof(ModProjectile.GetAlpha), typeof(Color));
            }
            catch (Exception ex) { methods = " methodLookup=" + ex.GetType().Name; }
        }
        string effective = "Unavailable";
        if (p.TryGetGlobalProjectile<OpacityProjectile>(out var global))
            effective = global.Resolve(p, c, out var category) + "% category=" + category;
        ModContent.GetInstance<global::ProjectileEffectOpacity.ProjectileEffectOpacity>().Logger.Info(
            "[OTC][GUARDIAN-DRAW] id=" + id + " stage=" + stage + " type=" + p.type +
            " effective=" + effective + methods + " (callback observation, not final pixels)");
    }
}
