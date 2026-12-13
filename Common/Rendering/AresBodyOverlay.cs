using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ProjectileEffectOpacity.Common.Map;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace ProjectileEffectOpacity.Common.Rendering;

// Calamity registers a composite armor sheet. Draw just its five pieces at
// their native depths, without replaying skin, accessories or other mod hooks.
internal readonly struct AresBodyOverlay
{
    private readonly Texture2D texture;
    private readonly int original, slot, opacity;

    private AresBodyOverlay(Texture2D texture, int original, int slot, int opacity) =>
        (this.texture, this.original, this.slot, this.opacity) = (texture, original, slot, opacity);

    internal static bool TryCreate(int slot, int original, int opacity, out AresBodyOverlay overlay)
    {
        overlay = default;
        var assets = TextureAssets.ArmorBodyComposite;
        if (opacity is <= 0 or >= 100 || slot <= 0 || assets == null || slot >= assets.Length ||
            assets[slot]?.State != AssetState.Loaded ||
            assets[slot].Value is not { IsDisposed: false, Width: >= 360, Height: >= 224 } texture ||
            slot >= ArmorIDs.Body.Sets.showsShouldersWhileJumping.Length ||
            slot >= ArmorIDs.Body.Sets.shouldersAreAlwaysInTheBack.Length)
            return false;

        overlay = new(texture, original, slot, opacity);
        return true;
    }

    internal static bool IsAnchor(PlayerDrawLayer layer) =>
        layer == PlayerDrawLayers.Skin || layer == PlayerDrawLayers.Torso || layer == PlayerDrawLayers.ArmOverItem;

    internal void Draw(PlayerDrawLayer layer, ref PlayerDrawSet info, OpacityConfig config)
    {
        if (texture == null || texture.IsDisposed || info.headOnlyRender ||
            info.drawPlayer.body != original || InvisiblePortraitSystem.IsCapture(ref info))
            return;

        var player = info.drawPlayer;
        Rectangle frame = player.bodyFrame;
        if (frame.Height <= 0 || frame.Width <= 0)
            return;
        int pose = frame.Y / frame.Height;
        if ((uint)pose >= (uint)Main.OffsetsPlayerHeadgear.Length)
            return;

        // The layer detour returns after TorsoGroup has undone its translation.
        // Skin applies the same offset after snapping to screen pixels.
        bool back = layer == PlayerDrawLayers.Skin;
        Vector2 screen = info.Position;
        if (!back) screen.Y += info.torsoOffset;
        screen -= Main.screenPosition;
        Vector2 center = new((int)(screen.X - frame.Width / 2 + player.width / 2),
            (int)(screen.Y + player.height - frame.Height + 4));
        center += player.bodyPosition + new Vector2(frame.Width / 2, frame.Height / 2);
        int x = (info.playerEffect & SpriteEffects.FlipHorizontally) == 0 ? 1 : -1;
        int y = (info.playerEffect & SpriteEffects.FlipVertically) == 0 ? 1 : -1;
        center += (Main.OffsetsPlayerHeadgear[pose] - new Vector2(0, 2)) * y;
        if (back) center.Y += info.torsoOffset;

        bool absolute = config.ForceAbsoluteOpacity && AppearanceDrawHooks.FinalPlayerAvailable && info.shadow == 0f;
        Color color = absolute ? AbsoluteOpacity.Replace(info.colorArmorBody, opacity) : info.colorArmorBody * (opacity / 100f);
        int dye = absolute ? 0 : info.cBody;
        int row = player.Male ? 0 : 2;
        float rotation = player.bodyRotation;
        Vector2 origin = info.bodyVect;
        var cache = info.DrawDataCache;
        var effects = info.playerEffect;
        var sheet = texture;

        void Add(Rectangle source, Vector2 position, Vector2 pivot, float angle)
        {
            cache.Add(new DrawData(sheet, position, source, color, angle, pivot, 1f, effects) { shader = dye });
        }

        if (layer == PlayerDrawLayers.Torso)
        {
            Add(Cell(pose == 5 ? 1 : 0, row), center, origin, rotation);
            return;
        }

        bool shoulders = pose != 5 || ArmorIDs.Body.Sets.showsShouldersWhileJumping[slot];
        if (back)
        {
            if (shoulders)
                Add(Cell(1, row + 1), center, origin, rotation);
            Vector2 offset = new(6 * x, 2 * y);
            Add(ArmFrame(ref info, pose, true, out float angle), center + offset, origin + offset, rotation + angle);
            return;
        }

        Vector2 shoulder = center + new Vector2(-5 * x, 0);
        Vector2 front = shoulder;
        origin.X -= 5 * x;
        bool over = pose is not (1 or 2 or 5) && !ArmorIDs.Body.Sets.shouldersAreAlwaysInTheBack[slot];
        if (shoulders && !over)
            Add(Cell(0, row + 1), shoulder, origin, rotation);
        Rectangle arm = ArmFrame(ref info, pose, false, out float frontAngle);
        if (arm.X >= 7 * 40)
            front += new Vector2(x, y);
        Add(arm, front, origin, rotation + frontAngle);
        if (shoulders && over)
            Add(Cell(0, row + 1), shoulder, origin, rotation);
    }

    private static Rectangle Cell(int column, int row) => new(column * 40, row * 56, 40, 56);

    private static Rectangle ArmFrame(ref PlayerDrawSet info, int pose, bool back, out float angle)
    {
        // Prefer tML's current animation, including custom held-item poses.
        var frame = back ? info.compBackArmFrame : info.compFrontArmFrame;
        if (info.usesCompositeTorso && frame.Width == 40 && frame.Height == 56 &&
            (uint)frame.X <= 320 && (uint)frame.Y <= 168)
        {
            angle = back ? info.compositeBackArmRotation : info.compositeFrontArmRotation;
            return frame;
        }

        // Classic shirts have no composite rectangles. Map their body animation
        // to the 9-by-4 sheet without changing the live player's armor slot.
        var arm = back ? info.drawPlayer.compositeBackArm : info.drawPlayer.compositeFrontArm;
        angle = arm.enabled ? arm.rotation : 0f;
        if (arm.enabled)
            return Cell(back ? 8 : 7, arm.stretch switch
            {
                Player.CompositeArmStretchAmount.Full => 0,
                Player.CompositeArmStretchAmount.ThreeQuarters => 1,
                Player.CompositeArmStretchAmount.Quarter => 2,
                _ => 3
            });
        int column = pose switch
        {
            <= 4 => pose + 2, 5 => 2, 6 or 11 or 12 or 13 or 18 or 19 => 3,
            7 or 8 or 9 or 10 => 4, 14 or 17 => 5, 15 or 16 => 6, _ => 0
        };
        return Cell(column, (back ? 2 : 0) + (pose is >= 5 and <= 19 ? 1 : 0));
    }
}
