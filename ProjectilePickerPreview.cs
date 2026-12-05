using System;
using System.Reflection;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;
using Terraria.UI;

namespace OpacityTransparencyController;

// Optional visual enhancement for this mod's own native config chooser.
// tML's chooser and pending config are internal. Resolve only exact known
// members once, and fail closed if the installed tML changes them.
public sealed class ProjectilePickerPreview : ModSystem
{
    private Type configUIType;
    private Type optionType;
    private FieldInfo pendingConfig;
    private PropertyInfo definition;
    private bool hooked;
    private bool failed;

    public override void Load()
    {
        if (Main.dedServ)
            return;

        try
        {
            var assembly = typeof(ModConfig).Assembly;
            configUIType = assembly.GetType("Terraria.ModLoader.Config.UI.UIModConfig");
            optionType = assembly.GetType("Terraria.ModLoader.Config.UI.ProjectileDefinitionOptionElement");
            pendingConfig = configUIType?.GetField("pendingConfig", BindingFlags.Instance | BindingFlags.NonPublic);
            definition = optionType?.GetProperty("Definition", BindingFlags.Instance | BindingFlags.Public);
            if (configUIType == null || optionType == null || pendingConfig == null ||
                definition?.PropertyType != typeof(ProjectileDefinition))
            {
                Mod.Logger.Warn("OTC: native projectile preview UI unavailable; keeping normal picker.");
                return;
            }

            On_UIElement.Draw += DrawConfigPreview;
            hooked = true;
        }
        catch (Exception ex)
        {
            failed = true;
            Mod.Logger.Warn($"OTC: optional preview unavailable: {ex.GetType().Name}");
        }
    }

    public override void Unload()
    {
        if (hooked)
            On_UIElement.Draw -= DrawConfigPreview;
        hooked = false;
        failed = false;
        configUIType = optionType = null;
        pendingConfig = null;
        definition = null;
    }

    private void DrawConfigPreview(On_UIElement.orig_Draw orig, UIElement self, SpriteBatch spriteBatch)
    {
        // Always let native UI draw first. Never replace its normal tooltip,
        // selection, search, zoom, scrolling or save/cancel behavior.
        orig(self, spriteBatch);
        if (failed || self.GetType() != configUIType)
            return;

        try
        {
            if (pendingConfig.GetValue(self) is not OpacityConfig)
                return;
            UIElement hovered = FindHoveredOption(self);
            if (hovered == null || definition.GetValue(hovered) is not ProjectileDefinition selected ||
                selected.IsUnloaded)
                return;

            int type = selected.Type;
            if (type <= 0 || type >= ProjectileLoader.ProjectileCount ||
                type >= TextureAssets.Projectile.Length || type >= Main.projFrames.Length)
                return;

            // Native thumbnails already request these assets. Do not force
            // synchronous loading, spawn a projectile, or allocate textures.
            var asset = TextureAssets.Projectile[type];
            if (asset == null || asset.State != AssetState.Loaded)
                return;
            Texture2D texture = asset.Value;
            int frames = Math.Max(1, Main.projFrames[type]);
            int frameHeight = texture.Height / frames;
            if (texture.Width <= 0 || frameHeight <= 0)
                return;

            Rectangle bounds = self.GetDimensions().ToRectangle();
            Rectangle tile = hovered.GetDimensions().ToRectangle();
            const int width = 154, height = 132, margin = 8;
            if (bounds.Width < width + 2 * margin || bounds.Height < height + 2 * margin)
                return;

            int x = tile.Left - width - margin;
            if (x < bounds.Left + margin)
                x = tile.Right + margin;
            int y = tile.Top;
            x = Math.Clamp(x, bounds.Left + margin, bounds.Right - width - margin);
            y = Math.Clamp(y, bounds.Top + margin, bounds.Bottom - height - margin);
            Rectangle panel = new Rectangle(x, y, width, height);
            // Avoid hiding or interfering with the option being hovered.
            if (panel.Intersects(tile))
                return;

            var pixel = TextureAssets.MagicPixel.Value;
            spriteBatch.Draw(pixel, panel, new Color(190, 155, 75));
            Rectangle inner = panel;
            inner.Inflate(-2, -2);
            spriteBatch.Draw(pixel, inner, new Color(23, 34, 56));

            int frame = (int)((Environment.TickCount64 / 67) % frames);
            Rectangle source = new Rectangle(0, frame * frameHeight, texture.Width, frameHeight);
            float scale = Math.Min(4f, Math.Min((width - 16f) / source.Width, (height - 16f) / source.Height));
            int drawWidth = Math.Max(1, (int)(source.Width * scale));
            int drawHeight = Math.Max(1, (int)(source.Height * scale));
            Rectangle destination = new Rectangle(panel.Center.X - drawWidth / 2,
                panel.Center.Y - drawHeight / 2, drawWidth, drawHeight);
            spriteBatch.Draw(texture, destination, source, Color.White);
        }
        catch (Exception ex)
        {
            // One failed optional preview must not break config rendering.
            failed = true;
            Mod.Logger.Warn($"OTC: optional projectile preview disabled: {ex.GetType().Name}");
        }
    }

    private UIElement FindHoveredOption(UIElement parent)
    {
        if (parent.GetType() == optionType && parent.IsMouseHovering)
            return parent;
        foreach (UIElement child in parent.Children)
        {
            // Native hover propagates to ancestors. Only traverse hovered
            // branches instead of enumerating the entire projectile grid.
            if (!child.IsMouseHovering)
                continue;
            UIElement result = FindHoveredOption(child);
            if (result != null)
                return result;
        }
        return null;
    }
}
