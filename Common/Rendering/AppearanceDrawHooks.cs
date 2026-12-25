using System;
using Microsoft.Xna.Framework;
using MonoMod.RuntimeDetour;
using ProjectileEffectOpacity.Common.Diagnostics;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace ProjectileEffectOpacity.Common.Rendering;

// Narrow public-method detours, not SpriteBatch or lighting detours.
// Each optional hook can fail independently, leaving native hooks available.
public sealed class AppearanceDrawHooks : ModSystem
{
    private Hook layerHook, finalPlayerHook, finalProjectileHook, renderHook;
    internal static bool EquipmentSkipAvailable { get; private set; }
    internal bool AttachedAvailable => layerHook != null;
    internal static bool FinalPlayerAvailable { get; private set; }
    internal static bool FinalProjectileAvailable { get; private set; }

    internal static bool WantsFinalPass(OpacityConfig config) =>
        config.PreferFinalOpacity || config.ForceAbsoluteOpacity;

    private delegate void LayerOrig(PlayerDrawLayer layer, ref PlayerDrawSet info);
    private delegate void LayerDetour(LayerOrig orig, PlayerDrawLayer layer, ref PlayerDrawSet info);
    private delegate void PlayerOrig(ref PlayerDrawSet info);
    private delegate void PlayerDetour(PlayerOrig orig, ref PlayerDrawSet info);
    private delegate Color ProjectileOrig(Projectile projectile, Color color);
    private delegate Color ProjectileDetour(ProjectileOrig orig, Projectile projectile, Color color);

    public override void Load()
    {
        if (Main.dedServ)
            return;

        try
        {
            layerHook = new Hook(typeof(PlayerDrawLayer).GetMethod(nameof(PlayerDrawLayer.DrawWithTransformationAndChildren)),
                (LayerDetour)CaptureLayer);
        }
        catch (Exception ex)
        {
            Mod.Logger.Warn("OTC: attached-layer capture unavailable: " + ex.GetType().Name);
        }

        try
        {
            finalPlayerHook = new Hook(typeof(PlayerLoader).GetMethod(nameof(PlayerLoader.TransformDrawData)),
                (PlayerDetour)FinalPlayer);
            FinalPlayerAvailable = true;
        }
        catch (Exception ex)
        {
            Mod.Logger.Warn("OTC: final player pass unavailable: " + ex.GetType().Name);
        }

        try
        {
            renderHook = new Hook(typeof(PlayerDrawLayers).GetMethod(nameof(PlayerDrawLayers.DrawPlayer_RenderAllLayers)),
                (PlayerDetour)RenderPlayer);
            EquipmentSkipAvailable = true;
        }
        catch (Exception ex)
        {
            Mod.Logger.Warn("OTC: equipment draw skip unavailable. " + ex.GetType().Name);
        }

        try
        {
            finalProjectileHook = new Hook(typeof(Projectile).GetMethod(nameof(Projectile.GetAlpha), new[] { typeof(Color) }),
                (ProjectileDetour)FinalProjectile);
            FinalProjectileAvailable = true;
        }
        catch (Exception ex)
        {
            Mod.Logger.Warn("OTC: final projectile color pass unavailable: " + ex.GetType().Name);
        }
    }

    private static void CaptureLayer(LayerOrig orig, PlayerDrawLayer layer, ref PlayerDrawSet info)
    {
        // Track every nested layer while needed, including unclassified children.
        // A parent must not claim records already attributed to a child.
        if (CharacterListPreview.SkipMenuDraw(ref info) || info.headOnlyRender || info.drawPlayer == null || !layer.Visible)
        {
            CaptureLayerCore(orig, layer, ref info);
            return;
        }
        var config = ModContent.GetInstance<OpacityConfig>();
        bool record = PlayerLayerControl.NeedsCapture(config);
        bool mech = !Main.gameMenu && config.Enabled && AresBodyOverlay.IsAnchor(layer);
        if ((!record && !mech) || !info.drawPlayer.TryGetModPlayer<EquipmentAppearancePlayer>(out var player))
        {
            CaptureLayerCore(orig, layer, ref info);
            return;
        }
        var data = info.DrawDataCache;
        int start = data?.Count ?? 0;
        CaptureLayerCore(orig, layer, ref info);
        if (data == null || !ReferenceEquals(data, info.DrawDataCache))
            return;
        if (record)
            player.RecordLayer(data, start, layer);
        // Append outside the captured range so body and layer rules only affect the original outfit.
        if (mech)
            player.AresOverlay.Draw(layer, ref info, config);
    }

    private static void CaptureLayerCore(LayerOrig orig, PlayerDrawLayer layer, ref PlayerDrawSet info)
    {
        bool wings = ReferenceEquals(layer, PlayerDrawLayers.Wings);
        bool held = ReferenceEquals(layer, PlayerDrawLayers.HeldItem);
        bool mount = ReferenceEquals(layer, PlayerDrawLayers.MountBack) ||
            ReferenceEquals(layer, PlayerDrawLayers.MountFront);
        if (CharacterListPreview.SkipMenuDraw(ref info))
        {
            orig(layer, ref info);
            return;
        }
        if (!wings && !held && !mount)
        {
            CaptureExtendedLayer(orig, layer, ref info);
            return;
        }

        var config = ModContent.GetInstance<OpacityConfig>();
        var player = info.drawPlayer;
        AppearanceKind? kind = null;
        if (config.Enabled && config.IncludeAttachedDrawLayers && player != null)
        {
            bool force = config.ForceAbsoluteOpacity && FinalPlayerAvailable && info.shadow == 0f;
            if (wings && player.wings > 0 && (config.EffectiveOpacity(config.WingAppearance) != 100 || force))
                kind = AppearanceKind.Wings;
            else if (held && info.heldItem?.damage > 0 && (config.EffectiveOpacity(config.WeaponAppearance) != 100 || force))
                kind = AppearanceKind.Weapon;
            else if (mount && player.mount != null && player.mount.Active && (config.EffectiveOpacity(config.MountAppearance) != 100 || force))
                kind = AppearanceKind.Mount;
        }

        var data = info.DrawDataCache;
        int start = data?.Count ?? 0;
        orig(layer, ref info);
        if (kind.HasValue && ReferenceEquals(data, info.DrawDataCache) &&
            player.TryGetModPlayer<EquipmentAppearancePlayer>(out var modPlayer))
            modPlayer.RecordAttached(data, start, kind.Value);
    }

    private static void CaptureExtendedLayer(LayerOrig orig, PlayerDrawLayer layer, ref PlayerDrawSet info)
    {
        // Only custom descendants of known anchors, never a vanilla parent body.
        var config = ModContent.GetInstance<OpacityConfig>();
        var player = info.drawPlayer;
        if (!config.Enabled || !config.IncludeAttachedDrawLayers || info.headOnlyRender ||
            player == null || !layer.Visible ||
            !ExtendedAppearanceLayers.TryGet(layer, out var anchor) ||
            !ExtendedAppearanceLayers.CanCapture(anchor, player, config) ||
            !player.TryGetModPlayer<EquipmentAppearancePlayer>(out var modPlayer))
        {
            orig(layer, ref info);
            return;
        }
        var data = info.DrawDataCache;
        int start = data?.Count ?? 0;
        orig(layer, ref info);
        if (ReferenceEquals(data, info.DrawDataCache))
            modPlayer.RecordExtendedAttached(data, start, ExtendedAppearanceLayers.Kind(anchor));
    }

    private static void FinalPlayer(PlayerOrig orig, ref PlayerDrawSet info)
    {
        orig(ref info);
        var config = ModContent.GetInstance<OpacityConfig>();
        if (WantsFinalPass(config) && config.Enabled && !CharacterListPreview.SkipMenuDraw(ref info) && info.drawPlayer != null &&
            info.drawPlayer.TryGetModPlayer<EquipmentAppearancePlayer>(out var modPlayer))
            modPlayer.Apply(ref info, config, forceAbsolute: config.ForceAbsoluteOpacity && info.shadow == 0f);

        // Run once after equipment, even in absolute mode and at zero body opacity.
        Invisibility.InvisibleAppearanceSystem.ApplyFinal(ref info, config);
    }

    private static void RenderPlayer(PlayerOrig orig, ref PlayerDrawSet info)
    {
        var config = ModContent.GetInstance<OpacityConfig>();
        var original = info.DrawDataCache;
        int held = info.projectileDrawPosition;
        if (!config.Enabled || !config.SkipZeroOpacityDraws || info.drawPlayer == null ||
            !info.drawPlayer.TryGetModPlayer<EquipmentAppearancePlayer>(out var player) ||
            !player.BeginFilteredDraw(ref info, config.DebugMode))
        {
            orig(ref info);
            return;
        }
        try { orig(ref info); }
        finally
        {
            info.DrawDataCache = original;
            info.projectileDrawPosition = held;
            player.EndFilteredDraw();
        }
    }

    private static Color FinalProjectile(ProjectileOrig orig, Projectile projectile, Color color)
    {
        Color result = orig(projectile, color);
        var config = ModContent.GetInstance<OpacityConfig>();
        if (!WantsFinalPass(config) || !config.Enabled ||
            !projectile.TryGetGlobalProjectile<OpacityProjectile>(out var global))
            return result;
        int opacity = global.ResolveForDraw(projectile, config, out var category);
        if (category == OpacityCategory.HostileProjectiles && config.ProtectCombatCues)
            return result;
        if (config.ForceAbsoluteOpacity && category is not (OpacityCategory.Excluded or OpacityCategory.Unclassified))
            return AbsoluteOpacity.Replace(result, opacity);
        return opacity == 100 ? result : opacity == 0 ? Color.Transparent : result * (opacity / 100f);
    }

    public override void Unload()
    {
        ExtendedAppearanceLayers.Clear();
        PlayerLayerControl.Clear();
        FinalPlayerAvailable = FinalProjectileAvailable = false;
        // One failing detach must not prevent the remaining owned hooks
        // from being disposed or their instance references being released.
        EquipmentSkipAvailable = false;
        DisposeHook(ref renderHook);
        DisposeHook(ref finalProjectileHook);
        DisposeHook(ref finalPlayerHook);
        DisposeHook(ref layerHook);
    }

    private void DisposeHook(ref Hook hook)
    {
        var owned = hook;
        hook = null;
        try { owned?.Dispose(); }
        catch (Exception ex) { Mod.Logger.Warn("OTC: appearance hook dispose: " + ex.GetType().Name); }
    }
}
