using System;
using Terraria;
using Terraria.ModLoader;

namespace ProjectileEffectOpacity.Common.Rendering;

// These three minions can fire the player's actual ammo. The ammo type alone
// cannot distinguish an engine's shot from one fired by a held gun.
internal static class CalamityAircraft
{
    private static int[] owners = Array.Empty<int>();
    private static int viper, hawk;

    internal static void Prepare()
    {
        Clear();
        if (!ModLoader.TryGetMod("CalamityMod", out var cal))
            return;
        owners = new int[ProjectileLoader.ProjectileCount];
        bool Registered(string name, out ModProjectile projectile) =>
            cal.TryFind(name, out projectile) && projectile.Mod == cal && projectile.GetType().Assembly == cal.Code &&
            projectile.Type > 0 && projectile.Type < owners.Length;

        int Bind(string body, params string[] attacks)
        {
            if (!Registered(body, out var minion)) return 0;
            owners[minion.Type] = minion.Type;
            foreach (string attack in attacks)
                if (Registered(attack, out var shot))
                    owners[shot.Type] = minion.Type;
            return minion.Type;
        }
        hawk = Bind("BlackHawkSummon");
        Bind("TacticalPlagueJet", "MK2RocketHoming");
        viper = Bind("CosmicViperSummon", "CosmicViperHomingRocket", "CosmicViperConcussionMissile",
            "CosmicViperSplittingRocket", "CosmicViperSplitRocket1");
    }

    internal static void Clear()
    {
        owners = Array.Empty<int>();
        hawk = viper = 0;
    }

    internal static int Owner(int type) => (uint)type < owners.Length ? owners[type] : 0;
    internal static ExtendedDrawTarget Target(int body) => body <= 0 ? ExtendedDrawTarget.None :
        body == viper ? ExtendedDrawTarget.CosmicViperSummon :
        body == hawk ? ExtendedDrawTarget.BlackHawkSummon : ExtendedDrawTarget.None;
}
