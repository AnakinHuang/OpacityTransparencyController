using System;
using Microsoft.Xna.Framework;
using ProjectileEffectOpacity.Common.Rendering;
using Terraria;
using Terraria.DataStructures;
using Terraria.Graphics;
using Terraria.Graphics.Renderers;
using Terraria.ModLoader;

namespace ProjectileEffectOpacity.Common.Invisibility;

public sealed class InvisibleAppearanceSystem : ModSystem
{
    private static Action<PlayerDrawSet, bool, int, bool, Color, bool> evsRenderer;
    private static bool installed;

    // An older EVS may have no body renderer at all. An EVS with the original
    // renderer but no bridge still owns its pass and must never be double-drawn.
    private static bool HasRenderer(Mod mod) =>
        mod.Code?.GetType("EquipmentVanitySwitch.Common.Vanity.InvisibleAppearanceSystem", false) != null;

    public override void PostSetupContent()
    {
        if (Main.dedServ || ModLoader.TryGetMod("EquipmentVanitySwitch", out var evs) && HasRenderer(evs))
            return;

        On_LegacyPlayerRenderer.DrawPlayerFull += DrawPlayerFull;
        installed = true;
        InvisibleOutline.LoadWingSource(Mod);
        VortexDrawHook.Install(Mod);
    }

    internal static bool Register(Mod owner, Action<PlayerDrawSet, bool, int, bool, Color, bool> renderer)
    {
        if (installed || !AppearanceDrawHooks.FinalPlayerAvailable || evsRenderer != null ||
            !ModLoader.TryGetMod("EquipmentVanitySwitch", out var evs) || !ReferenceEquals(owner, evs) ||
            !HasRenderer(evs) || renderer == null)
            return false;

        evsRenderer = renderer;
        return true;
    }

    // Resolve the live source before EVS edits draw state. null selects EVS,
    // false is an explicit bypass and must not fall back to the EVS switch.
    internal static bool? GetControl()
    {
        var config = ModContent.GetInstance<OpacityConfig>();
        return UsesOtcSettings(config) ? config.EnableInvisibleSelf : null;
    }

    internal static (bool Wings, bool Weapon) GetOutlineParts()
    {
        var config = ModContent.GetInstance<OpacityConfig>();
        return (config.OutlineInvisibleWings, config.OutlineInvisibleWeapon);
    }

    private static bool UsesOtcSettings(OpacityConfig config) =>
        config.Enabled && config.PreferOtcInvisibleSelf;

    private static bool StandaloneEnabled(OpacityConfig config) =>
        config.Enabled && config.EnableInvisibleSelf;

    internal static void ApplyFinal(ref PlayerDrawSet info, OpacityConfig config)
    {
        if (Main.gameMenu || info.drawPlayer == null || !ReferenceEquals(info.drawPlayer, Main.LocalPlayer) ||
            info.shadow != 0f || info.headOnlyRender)
            return;

        if (evsRenderer != null)
            evsRenderer(info, UsesOtcSettings(config), config.InvisiblePlayerOpacity,
                config.ShowInvisibleOutline, config.InvisibleOutlineColor, config.DebugMode);
        else if (installed && StandaloneEnabled(config) && info.drawPlayer.TryGetModPlayer(out InvisibleAppearancePlayer player))
            player.ApplyBody(ref info);
    }

    public override void OnWorldUnload() => InvisibleOutline.Release();

    public override void Unload()
    {
        try
        {
            evsRenderer = null;
            if (installed)
                On_LegacyPlayerRenderer.DrawPlayerFull -= DrawPlayerFull;
        }
        finally
        {
            try
            {
                installed = false;
                VortexDrawHook.Uninstall();
            }
            finally
            {
                InvisibleAppearanceCompatibility.Reset();
                InvisibleOutline.UnloadWingSource();
                InvisibleOutline.Release();
            }
        }
    }

    private static void DrawPlayerFull(On_LegacyPlayerRenderer.orig_DrawPlayerFull orig,
        LegacyPlayerRenderer self, Camera camera, Player drawPlayer)
    {
        if (Main.gameMenu || drawPlayer == null || !ReferenceEquals(drawPlayer, Main.LocalPlayer) ||
            !StandaloneEnabled(ModContent.GetInstance<OpacityConfig>()) ||
            !drawPlayer.active || drawPlayer.dead || drawPlayer.ghost || !drawPlayer.TryGetModPlayer(out InvisibleAppearancePlayer player))
        {
            orig(self, camera, drawPlayer);
            return;
        }

        // If QoT is outside OTC it temporarily hides the real flag. Never infer
        // invisibility or a multiplier from its settings or an old update alone.
        float applied = 1f;
        bool invisible = drawPlayer.invis || player.Correction != 0f ||
            (player.ObservedInvisible && InvisibleAppearanceCompatibility.TryGetActiveOpacity(drawPlayer, out applied));
        var previous = player.Vortex;
        var previousShroomite = player.Shroomite;
        player.Shroomite = ArmorStealthPass.ForShroomite(VortexDrawHook.ShroomiteReady,
            drawPlayer.shroomiteStealth, drawPlayer.stealth);
        player.Vortex = new ArmorStealthPass(VortexDrawHook.Ready, drawPlayer.setVortex, drawPlayer.vortexStealthActive);
        try
        {
            if (!invisible)
            {
                orig(self, camera, drawPlayer);
                return;
            }

            using var scope = new InvisibleDrawScope(ref drawPlayer.invis, ref player.Correction, applied);
            orig(self, camera, drawPlayer);
        }
        finally
        {
            player.Vortex = previous;
            player.Shroomite = previousShroomite;
        }
    }
}
