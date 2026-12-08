using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ProjectileEffectOpacity.Common.Diagnostics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.Map;
using Terraria.ModLoader;
using Terraria.UI;

namespace ProjectileEffectOpacity.Common.Map;

// A generic local-self marker, not a portrait or a replacement world draw.
// Use the supported tML map overlay path in all three map styles; native
// context owns map coordinates, culling, zoom, UI scale and sprite batch.
public sealed class InvisibleSelfMapLayer : ModMapLayer
{
    private Asset<Texture2D> marker, border;
    private static readonly Color Accent = new(189, 163, 245);

    public override bool IsLoadingEnabled(Mod mod) => !Main.dedServ;

    public override void Load()
    {
        marker = ModContent.Request<Texture2D>("ProjectileEffectOpacity/Common/Map/MapSelfMarker", AssetRequestMode.ImmediateLoad);
        border = ModContent.Request<Texture2D>("ProjectileEffectOpacity/Common/Map/MapSelfBorder", AssetRequestMode.ImmediateLoad);
    }

    public override void Unload()
    {
        marker = border = null;
    }

    public override void Draw(ref MapOverlayDrawContext context, ref string text)
    {
        var config = ModContent.GetInstance<OpacityConfig>();
        if (!config.ShowInvisibleSelfOnMap || !Main.mapEnabled ||
            !OpacityStatistics.TryLocalPlayer(out Player player) ||
            !InvisibleMapPolicy.ShouldDraw(config.ShowInvisibleSelfOnMap, Main.mapEnabled,
                player.active && player.whoAmI == Main.myPlayer, !player.dead, player.invis) ||
            marker == null || border == null ||
            !InvisibleMapPolicy.ValidScale(context.MapScale, context.DrawScale))
            return;

        Vector2 tile = player.Center / 16f;
        if (!InvisibleMapPolicy.ValidPosition(tile.X, tile.Y, Main.maxTilesX, Main.maxTilesY))
            return;

        // Same fixed texture dimensions, same alignment; pulse changes only
        // premultiplied interior color. The outline stays fully opaque.
        var frame = new SpriteFrame(1, 1);
        bool hovered = false;
        if (config.InvisibleMapBorder)
            hovered = context.Draw(border.Value, tile, Accent, frame, 1f, 1f, Alignment.Center).IsMouseOver;
        float alpha = InvisibleMapPolicy.Alpha(config.InvisibleMapOpacity, config.InvisibleMapPulse, Main.GameUpdateCount);
        hovered |= context.Draw(marker.Value, tile, Color.White * alpha, frame, 1f, 1f, Alignment.Center).IsMouseOver;
        if (hovered && string.IsNullOrEmpty(text))
            text = Language.GetTextValue("Mods.ProjectileEffectOpacity.MapVisibility.SelfMarker");
    }
}
