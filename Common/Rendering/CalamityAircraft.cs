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

    internal static bool Reviewed(Guid build) =>
        build == new Guid("7614607c-68d0-4303-b15c-f81f41595072") || // 2.2.4
        build == new Guid("2d9d4ec7-e54c-4775-a69b-0b3f27150230");   // 22.22.22.22

    internal static void Prepare()
    {
        Clear();
        if (!ModLoader.TryGetMod("CalamityMod", out var cal) || !Reviewed(cal.Code.ManifestModule.ModuleVersionId))
            return;
        owners = new int[ProjectileLoader.ProjectileCount];
        int Bind(string body, params string[] attacks)
        {
            if (!ModContent.TryFind<ModProjectile>("CalamityMod", body, out var minion)) return 0;
            owners[minion.Type] = minion.Type;
            foreach (string attack in attacks)
                if (ModContent.TryFind<ModProjectile>("CalamityMod", attack, out var shot))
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
    internal static ExtendedDrawTarget Target(int body) => body == viper ? ExtendedDrawTarget.CosmicViperSummon :
        body == hawk ? ExtendedDrawTarget.BlackHawkSummon : ExtendedDrawTarget.None;
}
