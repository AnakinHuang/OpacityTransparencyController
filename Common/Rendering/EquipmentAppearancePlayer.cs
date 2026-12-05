using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ProjectileEffectOpacity.Common.Diagnostics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace ProjectileEffectOpacity.Common.Rendering;

// Use tML's final draw-data hook, not equipment state or global color changes.
// Only match the actual active visual slots against already loaded textures.
public sealed class EquipmentAppearancePlayer : ModPlayer
{
    // Reused by this player across draws; exclusion wins if textures overlap.
    private HashSet<Texture2D> affected;
    private HashSet<Texture2D> preserved;

    public override ModPlayer Clone(Player newEntity)
    {
        var clone = (EquipmentAppearancePlayer)base.Clone(newEntity);
        // Scratch sets are not persistent player state and must not be shared.
        clone.affected = null;
        clone.preserved = null;
        return clone;
    }

    public override void TransformDrawData(ref PlayerDrawSet drawInfo)
    {
        if (Main.dedServ || Main.gameMenu || drawInfo.DrawDataCache == null)
            return;

        var config = ModContent.GetInstance<OpacityConfig>();
        int opacity = Math.Clamp(config.EquipmentAppearance, 0, 200);
        if (!config.Enabled || opacity == 100)
            return;

        var player = drawInfo.drawPlayer;
        if (player == null)
            return;

        affected ??= new HashSet<Texture2D>(ReferenceEqualityComparer.Instance);
        preserved ??= new HashSet<Texture2D>(ReferenceEqualityComparer.Instance);
        affected.Clear();
        preserved.Clear();
        OpacityRuleCache.PrepareEquipment(config);

        Add(EquipType.Head, player.head, TextureAssets.ArmorHead);
        Add(EquipType.Body, player.body, TextureAssets.ArmorBody);
        Add(EquipType.Body, player.body, TextureAssets.ArmorBodyComposite);
        Add(EquipType.Body, player.body, TextureAssets.FemaleBody);
        Add(EquipType.Body, player.body, TextureAssets.ArmorArm);
        Add(EquipType.Legs, player.legs, TextureAssets.ArmorLeg);
        Add(EquipType.HandsOn, player.handon, TextureAssets.AccHandsOn);
        Add(EquipType.HandsOn, player.handon, TextureAssets.AccHandsOnComposite);
        Add(EquipType.HandsOff, player.handoff, TextureAssets.AccHandsOff);
        Add(EquipType.HandsOff, player.handoff, TextureAssets.AccHandsOffComposite);
        Add(EquipType.Back, player.back, TextureAssets.AccBack);
        Add(EquipType.Back, player.backpack, TextureAssets.AccBack);
        Add(EquipType.Back, player.tail, TextureAssets.AccBack);
        Add(EquipType.Front, player.front, TextureAssets.AccFront);
        Add(EquipType.Shoes, player.shoe, TextureAssets.AccShoes);
        Add(EquipType.Waist, player.waist, TextureAssets.AccWaist);
        Add(EquipType.Wings, player.wings, TextureAssets.Wings);
        Add(EquipType.Shield, player.shield, TextureAssets.AccShield);
        Add(EquipType.Neck, player.neck, TextureAssets.AccNeck);
        Add(EquipType.Face, player.face, TextureAssets.AccFace);
        Add(EquipType.Face, player.faceHead, TextureAssets.AccFace);
        Add(EquipType.Face, player.faceFlower, TextureAssets.AccFace);
        Add(EquipType.Beard, player.beard, TextureAssets.AccBeard);
        Add(EquipType.Balloon, player.balloon, TextureAssets.AccBalloon);
        Add(EquipType.Balloon, player.balloonFront, TextureAssets.AccBalloon);

        // Known armor glow-mask slots. If also used by the held item, protect
        // that texture rather than applying an ambiguous ownership decision.
        AddGlow(EquipType.Head, player.head, drawInfo.headGlowMask);
        AddGlow(EquipType.Body, player.body, drawInfo.bodyGlowMask);
        AddGlow(EquipType.Body, player.body, drawInfo.armGlowMask);
        AddGlow(EquipType.Legs, player.legs, drawInfo.legsGlowMask);
        var held = player.HeldItem;
        if (held != null)
        {
            Protect(TextureAssets.GlowMask, held.glowMask);
            if (held.type > 0)
                Protect(TextureAssets.Item, held.type);
        }

        int adjusted = 0, excluded = 0;
        float multiplier = opacity / 100f;
        var data = drawInfo.DrawDataCache;
        // Vanilla records the held projectile's insertion index while
        // building this list. Never remove, insert or reorder draw records.
        for (int i = 0; i < data.Count; i++)
        {
            DrawData entry = data[i];
            if (entry.texture == null)
                continue;
            if (preserved.Contains(entry.texture))
            {
                if (affected.Contains(entry.texture))
                    excluded++;
                continue;
            }
            if (!affected.Contains(entry.texture))
                continue;

            if (opacity == 0)
            {
                entry.color = Color.Transparent;
                // Use the normal transparent draw for this record only.
                // A custom dye shader could otherwise ignore zero color.
                entry.shader = 0;
            }
            else
                entry.color *= multiplier;

            data[i] = entry;
            adjusted++;
        }

        if (config.DebugMode && ReferenceEquals(player, Main.LocalPlayer) && drawInfo.shadow == 0f)
            OpacityDiagnostics.ObserveEquipment(adjusted, excluded, opacity);

        affected.Clear();
        preserved.Clear();
    }

    private static Texture2D Loaded(Asset<Texture2D>[] assets, int index)
    {
        if (assets == null || index < 0 || index >= assets.Length)
            return null;

        var asset = assets[index];
        return asset != null && asset.State == AssetState.Loaded ? asset.Value : null;
    }

    private void Add(EquipType type, int slot, Asset<Texture2D>[] assets)
    {
        if (slot <= 0)
            return;
        AddTexture(type, slot, Loaded(assets, slot));
    }

    private void AddGlow(EquipType type, int slot, int glow)
    {
        if (slot <= 0 || glow < 0)
            return;
        AddTexture(type, slot, Loaded(TextureAssets.GlowMask, glow));
    }

    private void AddTexture(EquipType type, int slot, Texture2D texture)
    {
        if (texture == null)
            return;
        affected.Add(texture);
        if (OpacityRuleCache.IsExcludedEquipment(type, slot))
            preserved.Add(texture);
    }

    private void Protect(Asset<Texture2D>[] assets, int index)
    {
        var texture = Loaded(assets, index);
        if (texture != null)
            preserved.Add(texture);
    }
}
