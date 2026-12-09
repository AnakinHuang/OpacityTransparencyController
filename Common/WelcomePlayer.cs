using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ProjectileEffectOpacity.Common.Diagnostics;
using ProjectileEffectOpacity.Common.Status;

namespace ProjectileEffectOpacity.Common;

internal sealed class WelcomePlayer : ModPlayer
{
    private static string L(string key, params object[] args) =>
        Language.GetTextValue("Mods.ProjectileEffectOpacity.Welcome." + key, args);

    private static void AddBinding(List<string> hints, ModKeybind binding, string key)
    {
        if (binding == null)
            return;
        string[] keys = binding.GetAssignedKeys().Concat(binding.GetAssignedKeys(InputMode.XBoxGamepad))
            .Where(value => !string.IsNullOrWhiteSpace(value)).Distinct().ToArray();
        if (keys.Length > 0)
            hints.Add(L(key, string.Join(" / ", keys)));
    }

    private const int WelcomeDelayTicks = 30;
    private int pendingTicks;
    private static WelcomePlayer pendingOwner;

    internal static void ClearPending()
    {
        if (pendingOwner != null) pendingOwner.pendingTicks = 0;
        pendingOwner = null;
    }

    public override void OnEnterWorld()
    {
        if (Main.dedServ || Main.netMode == NetmodeID.Server || Player.whoAmI != Main.myPlayer)
            return;
        ClearPending();
        if (!ModContent.GetInstance<OpacityConfig>().ShowWelcomeMessage) return;
        pendingOwner = this;
        pendingTicks = WelcomeDelayTicks;
    }

    public override void PlayerDisconnect()
    {
        if (ReferenceEquals(pendingOwner, this)) ClearPending();
    }

    public override void PostUpdate()
    {
        if (pendingTicks <= 0 || !ReferenceEquals(pendingOwner, this)) return;
        if (Main.dedServ || Main.gameMenu || Main.netMode == NetmodeID.Server ||
            Player.whoAmI != Main.myPlayer || !Player.active || !ReferenceEquals(Player, Main.LocalPlayer) ||
            !ModContent.GetInstance<OpacityConfig>().ShowWelcomeMessage)
        {
            ClearPending();
            return;
        }
        if (--pendingTicks != 0) return;
        ClearPending();
        var settings = ModContent.GetInstance<OpacityConfig>();
        var hints = new List<string>();
        int status = Player.FindBuffIndex(ModContent.BuffType<OpacityStatusBuff>());
        if (settings.ShowStatusBuff && !Player.dead && status >= 0 &&
            status < Player.buffTime.Length && Player.buffTime[status] > 0)
            hints.Add(L("Status"));
        AddBinding(hints, OpacityStatisticsUISystem.ToggleKey, "Toggle");
        AddBinding(hints, OpacityStatisticsUISystem.PrintKey, "Print");
        hints.Add(L("Settings"));
        Main.NewText($"{L("Title")} [c/AAAAAA:- v{Mod.Version}]\n{L("Greeting")}\n{string.Join("\n", hints)}",
            new Color(189, 163, 245));
    }
}

internal sealed class WelcomeLifecycle : ModSystem
{
    public override void OnWorldUnload() => WelcomePlayer.ClearPending();
    public override void Unload() => WelcomePlayer.ClearPending();
}
