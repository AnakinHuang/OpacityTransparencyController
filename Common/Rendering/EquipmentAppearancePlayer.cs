using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ProjectileEffectOpacity.Common.Diagnostics;
using ProjectileEffectOpacity.Common.Map;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace ProjectileEffectOpacity.Common.Rendering;

internal enum AppearanceKind
{
    Accessory,
    Wings,
    Shoes,
    Head,
    Body,
    Legs,
    Weapon,
    Mount
}

// The native draw-data hook is the baseline; optional narrow detours only
// record attached-layer provenance or move our pass after loader dispatch.
public sealed class EquipmentAppearancePlayer : ModPlayer
{
    internal AresBodyOverlay AresOverlay;
    public override void ResetEffects() => AresOverlay = default;

    private Dictionary<Texture2D, AppearanceKind> textures;
    private HashSet<Texture2D> preserved;
    private Dictionary<int, (Texture2D Texture, AppearanceKind Kind)> attached;
    private Dictionary<int, (Texture2D Texture, AppearanceKind Kind)> extendedAttached;
    private List<DrawData> capturedList;
    private List<DrawData> replacementList;
    private Dictionary<int, (Texture2D Texture, EquipType? Slot)> replacements;
    private Dictionary<int, (Texture2D Texture, PlayerDrawLayer Layer)> layerRecords;
    private List<DrawData> layerList;
    private List<DrawData> sourceList, filtered;
    private List<(int Index, Texture2D Texture, Vector2 Position)> hidden;
    private bool renderingFiltered;

    public override ModPlayer Clone(Player newEntity)
    {
        var clone = (EquipmentAppearancePlayer)base.Clone(newEntity);
        clone.AresOverlay = default;
        clone.textures = null;
        clone.preserved = null;
        clone.attached = null;
        clone.extendedAttached = null;
        clone.capturedList = null;
        clone.replacements = null;
        clone.replacementList = null;
        clone.layerRecords = null;
        clone.layerList = null;
        clone.sourceList = clone.filtered = null;
        clone.hidden = null;
        clone.renderingFiltered = false;
        return clone;
    }

    public override void ModifyDrawInfo(ref PlayerDrawSet drawInfo)
    {
        replacements?.Clear();
        replacementList = null;
        hidden?.Clear();
        sourceList = null;
        layerRecords?.Clear();
        layerList = null;
        attached?.Clear();
        extendedAttached?.Clear();
        capturedList = null;
    }

    // A mod may substitute one atlas for helmet, torso and legs. Use only
    // the exact draw index and its final texture. If our native pass already
    // ran, the replacement inherited its color and must not be scaled again.
    internal void RecordReplacement(List<DrawData> data, int index, EquipType? slot)
    {
        // A later atlas swap can change both texture and fitted position.
        // Forward only our own zero marks, never other transparent entries.
        if (ReferenceEquals(sourceList, data) && hidden != null)
        {
            var entry = data[index];
            if (entry.color == Color.Transparent && entry.shader == 0)
                for (int i = 0; i < hidden.Count; i++)
                    if (hidden[i].Index == index)
                    {
                        hidden[i] = (index, entry.texture, entry.position);
                        break;
                    }
            return;
        }
        replacements ??= new();
        if (!ReferenceEquals(replacementList, data))
        {
            replacements.Clear();
            replacementList = data;
        }
        replacements[index] = (data[index].texture, slot);
    }

    internal void RecordAttached(List<DrawData> data, int start, AppearanceKind kind)
    {
        if (data == null || start < 0 || start >= data.Count)
            return;
        attached ??= new();
        if (!ReferenceEquals(capturedList, data))
        {
            attached.Clear();
            extendedAttached?.Clear();
            capturedList = data;
        }
        for (int i = start; i < data.Count; i++)
            if (data[i].texture != null)
                attached[i] = (data[i].texture, kind);
    }

    internal void RecordExtendedAttached(List<DrawData> data, int start, AppearanceKind kind)
    {
        if (data == null || start < 0 || start >= data.Count)
            return;
        extendedAttached ??= new();
        if (!ReferenceEquals(capturedList, data))
        {
            attached?.Clear();
            extendedAttached.Clear();
            capturedList = data;
        }
        // Nested calls finish first: keep their more specific provenance.
        for (int i = start; i < data.Count; i++)
            if (data[i].texture != null)
                extendedAttached.TryAdd(i, (data[i].texture, kind));
    }

    internal void RecordLayer(List<DrawData> data, int start, PlayerDrawLayer layer)
    {
        if (data == null || start < 0 || start >= data.Count)
            return;
        layerRecords ??= new();
        if (!ReferenceEquals(layerList, data))
        {
            layerRecords.Clear();
            layerList = data;
        }
        for (int i = start; i < data.Count; i++)
            if (data[i].texture != null)
                layerRecords.TryAdd(i, (data[i].texture, layer));
    }

    public override void TransformDrawData(ref PlayerDrawSet drawInfo)
    {
        var config = ModContent.GetInstance<OpacityConfig>();
        if (!AppearanceDrawHooks.WantsFinalPass(config) || !AppearanceDrawHooks.FinalPlayerAvailable)
            Apply(ref drawInfo, config);
    }

    internal void Apply(ref PlayerDrawSet drawInfo, OpacityConfig config, bool forceAbsolute = false)
    {
        try
        {
            ApplyCore(ref drawInfo, config, forceAbsolute);
        }
        finally
        {
            replacementList = null;
            replacements?.Clear();
            textures?.Clear();
            preserved?.Clear();
            attached?.Clear();
            extendedAttached?.Clear();
            capturedList = null;
            layerRecords?.Clear();
            layerList = null;
        }
    }

    private void ApplyCore(ref PlayerDrawSet drawInfo, OpacityConfig config, bool forceAbsolute)
    {
        if (Main.dedServ || CharacterListPreview.SkipMenuDraw(ref drawInfo) || !config.Enabled || drawInfo.DrawDataCache == null ||
            InvisiblePortraitSystem.IsCapture(ref drawInfo))
            return;
        var player = drawInfo.drawPlayer;
        if (player == null)
            return;

        // Calamity replaces player.body in FrameEffects. Match the registered
        // body texture, never a held weapon, arm projectile or generic torso layer.
        var body = player.body > 0 ? EquipLoader.GetEquipTexture(EquipType.Body, player.body) : null;
        var ares = body?.Item is { } item
            ? ExtendedDrawRegistry.AresBody(config, item.Mod?.Name, item.Name, body.Name) : null;
        if (!forceAbsolute && (!ares.HasValue || ares.Value.Opacity == 100) && !PlayerLayerControl.NeedsCapture(config) &&
            config.EffectiveOpacity(config.EquipmentAppearance) == 100 && config.EffectiveOpacity(config.HeadAppearance) == 100 &&
            config.EffectiveOpacity(config.BodyAppearance) == 100 && config.EffectiveOpacity(config.LegAppearance) == 100 &&
            config.EffectiveOpacity(config.WeaponAppearance) == 100 && config.EffectiveOpacity(config.MountAppearance) == 100 &&
            config.EffectiveOpacity(config.WingAppearance) == 100 && config.EffectiveOpacity(config.ShoeAppearance) == 100)
            return;

        textures ??= new(ReferenceEqualityComparer.Instance);
        preserved ??= new(ReferenceEqualityComparer.Instance);
        textures.Clear();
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
        AddGlow(EquipType.Head, player.head, drawInfo.headGlowMask);
        AddGlow(EquipType.Body, player.body, drawInfo.bodyGlowMask);
        AddGlow(EquipType.Body, player.body, drawInfo.armGlowMask);
        AddGlow(EquipType.Legs, player.legs, drawInfo.legsGlowMask);

        var aresTexture = ares.HasValue ? Loaded(TextureAssets.ArmorBodyComposite, player.body) : null;
        if (aresTexture != null && OpacityRuleCache.IsExcludedWeapon(body.Item.Type))
            Protect(aresTexture);

        var held = drawInfo.heldItem;
        bool weapon = held != null && held.type > 0 && held.damage > 0 &&
            !OpacityRuleCache.IsExcludedWeapon(held.type);
        if (held != null && held.type > 0)
        {
            var itemTexture = Loaded(TextureAssets.Item, held.type);
            var glowTexture = Loaded(TextureAssets.GlowMask, held.glowMask);
            if (weapon)
            {
                AddTexture(itemTexture, AppearanceKind.Weapon, false);
                AddTexture(glowTexture, AppearanceKind.Weapon, false);
            }
            else
            {
                Protect(itemTexture);
                Protect(glowTexture);
            }
        }

        if (player.mount != null && player.mount.Active && player.mount._data is { } mount)
        {
            bool mountExcluded = OpacityRuleCache.IsExcludedMount(player.mount.Type);
            AddMount(mount.backTexture, mountExcluded);
            AddMount(mount.backTextureGlow, mountExcluded);
            AddMount(mount.backTextureExtra, mountExcluded);
            AddMount(mount.backTextureExtraGlow, mountExcluded);
            AddMount(mount.frontTexture, mountExcluded);
            AddMount(mount.frontTextureGlow, mountExcluded);
            AddMount(mount.frontTextureExtra, mountExcluded);
            AddMount(mount.frontTextureExtraGlow, mountExcluded);
        }

        int adjusted = 0, excluded = 0;
        var data = drawInfo.DrawDataCache;
        bool canSkip = config.SkipZeroOpacityDraws && !Main.gameMenu && !drawInfo.headOnlyRender &&
            AppearanceDrawHooks.EquipmentSkipAvailable && !renderingFiltered;
        bool useAttached = config.IncludeAttachedDrawLayers && ReferenceEquals(capturedList, data);
        bool wingExcluded = OpacityRuleCache.IsExcludedEquipment(EquipType.Wings, player.wings);
        bool mountProtected = player.mount != null && player.mount.Active &&
            OpacityRuleCache.IsExcludedMount(player.mount.Type);
        bool diagnose = config.DebugMode && ReferenceEquals(player, Main.LocalPlayer) && drawInfo.shadow == 0f;
        for (int i = 0; i < data.Count; i++)
        {
            DrawData entry = data[i];
            if (entry.texture == null)
                continue;
            PlayerDrawLayer actualLayer = null;
            // Existing texture exclusions always win. Explicit layer rules
            // precede ordinary classification; each record is changed once.
            if (ReferenceEquals(layerList, data) && layerRecords != null &&
                layerRecords.TryGetValue(i, out var layerRecord) &&
                ReferenceEquals(layerRecord.Texture, entry.texture))
            {
                actualLayer = layerRecord.Layer;
                var decision = PlayerLayerControl.Resolve(actualLayer, config);
                bool protectedTexture = preserved.Contains(entry.texture);
                if (decision.HasValue && !protectedTexture &&
                    ExtendedAppearanceLayers.TryGet(actualLayer, out var anchor))
                    protectedTexture = ExtendedAppearanceLayers.IsEquipmentExcluded(anchor, player, config);
                if (useAttached && attached != null && attached.TryGetValue(i, out var legacyOrigin) &&
                    ReferenceEquals(legacyOrigin.Texture, entry.texture))
                    protectedTexture |= (legacyOrigin.Kind == AppearanceKind.Wings && wingExcluded) ||
                        (legacyOrigin.Kind == AppearanceKind.Mount && mountProtected) ||
                        (legacyOrigin.Kind == AppearanceKind.Weapon && !weapon);
                if (diagnose && (protectedTexture || decision.HasValue))
                    PlayerLayerControl.Observe(actualLayer, protectedTexture ? "EquipmentExcluded" :
                        decision.Value.Reason, protectedTexture ? 100 : decision.Value.Opacity);
                if (protectedTexture || decision.HasValue)
                {
                    if (protectedTexture || decision.Value.Opacity == 100)
                    {
                        if (protectedTexture || decision.Value.Reason == "Preserve") excluded++;
                        continue;
                    }
                    int layerOpacity = decision.Value.Opacity;
                    if (forceAbsolute)
                    {
                        entry.color = AbsoluteOpacity.Replace(entry.color, layerOpacity);
                        entry.shader = 0;
                    }
                    else if (layerOpacity == 0)
                    {
                        entry.color = Color.Transparent;
                        entry.shader = 0;
                    }
                    else
                        entry.color *= layerOpacity / 100f;
                    data[i] = entry;
                    if (canSkip && layerOpacity == 0) MarkHidden(data, i, entry);
                    adjusted++;
                    continue;
                }
            }
            bool known = textures.TryGetValue(entry.texture, out var kind);
            if (!known && ReferenceEquals(replacementList, data) && replacements != null &&
                replacements.TryGetValue(i, out var replacement) && ReferenceEquals(replacement.Texture, entry.texture))
            {
                int slot = replacement.Slot switch {
                    EquipType.Head => player.head, EquipType.Body => player.body, _ => player.legs
                };
                if (replacement.Slot is EquipType type
                    ? slot <= 0 || OpacityRuleCache.IsExcludedEquipment(type, slot)
                    : !weapon)
                {
                    excluded++;
                    continue;
                }
                kind = replacement.Slot.HasValue ? Kind(replacement.Slot.Value) : AppearanceKind.Weapon;
                known = true;
            }
            if (useAttached && attached != null && attached.TryGetValue(i, out var origin) &&
                ReferenceEquals(origin.Texture, entry.texture))
            {
                if ((origin.Kind == AppearanceKind.Wings && wingExcluded) ||
                    (origin.Kind == AppearanceKind.Mount && mountProtected) ||
                    (origin.Kind == AppearanceKind.Weapon && !weapon))
                {
                    excluded++;
                    continue;
                }
                if (!known)
                {
                    kind = origin.Kind;
                    known = true;
                }
                else if (kind != origin.Kind)
                {
                    // Different texture and layer ownership: preserve it.
                    if (diagnose) PlayerLayerControl.Observe(actualLayer, "Ambiguous", 100);
                    excluded++;
                    continue;
                }
            }
            // Existing texture/attachment classification takes priority.
            bool newlyAttached = false;
            if (!known && useAttached && extendedAttached != null &&
                extendedAttached.TryGetValue(i, out var extra) &&
                ReferenceEquals(extra.Texture, entry.texture))
            {
                kind = extra.Kind;
                known = newlyAttached = true;
            }
            if (!known)
            {
                if (diagnose) PlayerLayerControl.Observe(actualLayer, "Unclassified", 100);
                continue;
            }
            if (preserved.Contains(entry.texture))
            {
                if (diagnose) PlayerLayerControl.Observe(actualLayer, "EquipmentExcluded", 100);
                excluded++;
                continue;
            }

            bool isAres = kind == AppearanceKind.Body && ReferenceEquals(entry.texture, aresTexture);
            // A faded mech is drawn separately. If Calamity still owns the slot,
            // the overlay was unavailable. Never fade the only visible torso.
            if (isAres && (ares.Value.Opacity < 100 || ares.Value.Reason == "Preserve"))
            {
                excluded++;
                continue;
            }
            int opacity = isAres ? ares.Value.Opacity : Multiplier(config, kind);
            if (diagnose) PlayerLayerControl.Observe(actualLayer, isAres ? "AresBody" : kind.ToString(), opacity);
            if (opacity == 100 && (!forceAbsolute || newlyAttached))
                continue;
            if (forceAbsolute)
            {
                // Bypass only the dye shader of this identified draw record.
                // Preserve geometry, draw indices, player state and exclusions.
                entry.color = AbsoluteOpacity.Replace(entry.color, opacity);
                entry.shader = 0;
            }
            else if (opacity == 0)
            {
                entry.color = Color.Transparent;
                entry.shader = 0;
            }
            else
                entry.color *= opacity / 100f;
            data[i] = entry;
            if (canSkip && opacity == 0) MarkHidden(data, i, entry);
            adjusted++;
        }

        if (config.DebugMode && ReferenceEquals(player, Main.LocalPlayer) && drawInfo.shadow == 0f)
            OpacityDiagnostics.ObserveEquipment(adjusted, excluded);
    }

    private void MarkHidden(List<DrawData> data, int index, DrawData entry)
    {
        sourceList = data;
        (hidden ??= new()).Add((index, entry.texture, entry.position));
    }

    // Filter only while the native renderer consumes the data, after all
    // transformations and EVS outlines. The original list and its indices
    // remain available to every other layer. Never infer "hidden" from alpha.
    internal bool BeginFilteredDraw(ref PlayerDrawSet info, bool debug)
    {
        var data = info.DrawDataCache;
        if (renderingFiltered || hidden == null || hidden.Count == 0 || data == null ||
            !ReferenceEquals(sourceList, data) || info.headOnlyRender || Main.gameMenu) return false;
        filtered ??= new(data.Count);
        filtered.Clear();
        int next = 0, beforeHeld = 0;
        for (int i = 0; i < data.Count; i++)
        {
            DrawData entry = data[i];
            if (next < hidden.Count && hidden[next].Index == i)
            {
                var mark = hidden[next++];
                if (ReferenceEquals(mark.Texture, entry.texture) && entry.position == mark.Position &&
                    entry.color == Color.Transparent && entry.shader == 0)
                {
                    if (i < info.projectileDrawPosition) beforeHeld++;
                    continue;
                }
            }
            filtered.Add(entry);
        }
        hidden.Clear();
        sourceList = null;
        if (filtered.Count == data.Count)
        {
            filtered.Clear();
            return false;
        }
        if (debug) ZeroOpacityDrawing.ObserveEquipment(data.Count - filtered.Count);
        info.DrawDataCache = filtered;
        info.projectileDrawPosition -= beforeHeld;
        renderingFiltered = true;
        return true;
    }

    internal void EndFilteredDraw()
    {
        renderingFiltered = false;
        filtered.Clear();
    }

    internal static int Multiplier(OpacityConfig config, AppearanceKind kind) => Math.Clamp(kind switch
    {
        AppearanceKind.Wings => config.EffectiveOpacity(config.WingAppearance),
        AppearanceKind.Shoes => config.EffectiveOpacity(config.ShoeAppearance),
        AppearanceKind.Head => config.EffectiveOpacity(config.HeadAppearance),
        AppearanceKind.Body => config.EffectiveOpacity(config.BodyAppearance),
        AppearanceKind.Legs => config.EffectiveOpacity(config.LegAppearance),
        AppearanceKind.Weapon => config.EffectiveOpacity(config.WeaponAppearance),
        AppearanceKind.Mount => config.EffectiveOpacity(config.MountAppearance),
        _ => config.EffectiveOpacity(config.EquipmentAppearance)
    }, 0, 200);

    private static Texture2D Loaded(Asset<Texture2D> asset) =>
        asset != null && asset.State == AssetState.Loaded ? asset.Value : null;

    private static Texture2D Loaded(Asset<Texture2D>[] assets, int index) =>
        assets != null && index >= 0 && index < assets.Length ? Loaded(assets[index]) : null;

    internal static AppearanceKind Kind(EquipType type) => type switch
    {
        EquipType.Wings => AppearanceKind.Wings,
        EquipType.Shoes => AppearanceKind.Shoes,
        EquipType.Head => AppearanceKind.Head,
        EquipType.Body => AppearanceKind.Body,
        EquipType.Legs => AppearanceKind.Legs,
        _ => AppearanceKind.Accessory
    };

    private void Add(EquipType type, int slot, Asset<Texture2D>[] assets)
    {
        if (slot > 0)
            AddTexture(Loaded(assets, slot), Kind(type), OpacityRuleCache.IsExcludedEquipment(type, slot));
    }

    private void AddGlow(EquipType type, int slot, int glow)
    {
        if (slot > 0 && glow >= 0)
            AddTexture(Loaded(TextureAssets.GlowMask, glow), Kind(type), OpacityRuleCache.IsExcludedEquipment(type, slot));
    }

    private void AddMount(Asset<Texture2D> asset, bool exclude) =>
        AddTexture(Loaded(asset), AppearanceKind.Mount, exclude);

    private void AddTexture(Texture2D texture, AppearanceKind kind, bool exclude)
    {
        if (texture == null)
            return;
        // Ambiguous sharing between categories is preserved, not multiplied twice.
        if (textures.TryGetValue(texture, out var previous) && previous != kind)
            exclude = true;
        else
            textures[texture] = kind;
        if (exclude)
            preserved.Add(texture);
    }

    private void Protect(Texture2D texture)
    {
        if (texture != null)
            preserved.Add(texture);
    }
}
