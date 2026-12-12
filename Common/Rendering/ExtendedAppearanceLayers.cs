using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace ProjectileEffectOpacity.Common.Rendering;

// An actual parent gives a rendering category, not proof of an owning item.
internal static class ExtendedAppearanceLayers
{
    internal enum Anchor { Back, Front, HandsOn, HandsOff, Shield, Waist, Neck, Face, Balloon, Shoes, Head, Body, Legs }
    private static IReadOnlyList<PlayerDrawLayer> drawOrder;
    private static readonly Dictionary<PlayerDrawLayer, Anchor> anchors = new(ReferenceEqualityComparer.Instance);
    private static readonly HashSet<PlayerDrawLayer> ambiguous = new(ReferenceEqualityComparer.Instance);

    internal static void Clear()
    {
        drawOrder = null;
        anchors.Clear();
        ambiguous.Clear();
    }

    private static void Prepare()
    {
        var order = PlayerDrawLayerLoader.DrawOrder;
        if (ReferenceEquals(drawOrder, order))
            return;
        Clear();
        drawOrder = order;
        if (order == null)
            return;
        AddRoot(PlayerDrawLayers.BackAcc, Anchor.Back);
        AddRoot(PlayerDrawLayers.Tails, Anchor.Back);
        AddRoot(PlayerDrawLayers.FrontAccBack, Anchor.Front);
        AddRoot(PlayerDrawLayers.FrontAccFront, Anchor.Front);
        AddRoot(PlayerDrawLayers.HandOnAcc, Anchor.HandsOn);
        AddRoot(PlayerDrawLayers.OffhandAcc, Anchor.HandsOff);
        AddRoot(PlayerDrawLayers.Shield, Anchor.Shield);
        AddRoot(PlayerDrawLayers.WaistAcc, Anchor.Waist);
        AddRoot(PlayerDrawLayers.NeckAcc, Anchor.Neck);
        AddRoot(PlayerDrawLayers.FaceAcc, Anchor.Face);
        AddRoot(PlayerDrawLayers.BalloonAcc, Anchor.Balloon);
        AddRoot(PlayerDrawLayers.Shoes, Anchor.Shoes);
        AddRoot(PlayerDrawLayers.Head, Anchor.Head);
        AddRoot(PlayerDrawLayers.HeadBack, Anchor.Head);
        AddRoot(PlayerDrawLayers.Torso, Anchor.Body);
        AddRoot(PlayerDrawLayers.ArmorLongCoat, Anchor.Body);
        AddRoot(PlayerDrawLayers.ArmOverItem, Anchor.Body);
        AddRoot(PlayerDrawLayers.Robe, Anchor.Body);
        AddRoot(PlayerDrawLayers.Leggings, Anchor.Legs);
    }

    private static void AddRoot(PlayerDrawLayer root, Anchor anchor)
    {
        var seen = new HashSet<PlayerDrawLayer>(ReferenceEqualityComparer.Instance) { root };
        void Visit(PlayerDrawLayer child)
        {
            // Never claim vanilla layer bodies or cross a native root.
            if (!seen.Add(child) || child.GetType().Assembly == typeof(PlayerDrawLayer).Assembly)
                return;
            if (!ambiguous.Contains(child))
            {
                if (anchors.TryGetValue(child, out var old) && old != anchor)
                {
                    anchors.Remove(child);
                    ambiguous.Add(child);
                }
                else
                    anchors[child] = anchor;
            }
            foreach (var before in child.ChildrenBefore) Visit(before);
            foreach (var after in child.ChildrenAfter) Visit(after);
        }
        foreach (var before in root.ChildrenBefore) Visit(before);
        foreach (var after in root.ChildrenAfter) Visit(after);
    }

    internal static bool TryGet(PlayerDrawLayer layer, out Anchor anchor)
    {
        Prepare();
        return anchors.TryGetValue(layer, out anchor);
    }

    internal static AppearanceKind Kind(Anchor anchor) => anchor switch
    {
        Anchor.Shoes => AppearanceKind.Shoes,
        Anchor.Head => AppearanceKind.Head,
        Anchor.Body => AppearanceKind.Body,
        Anchor.Legs => AppearanceKind.Legs,
        _ => AppearanceKind.Accessory
    };

    // Exclusion is independent of ordinary capture eligibility: an explicit
    // layer rule can be active even when its native category is neutral.
    internal static bool IsEquipmentExcluded(Anchor anchor, Player player, OpacityConfig config)
    {
        OpacityRuleCache.PrepareEquipment(config);
        bool Excluded(EquipType type, int slot) =>
            slot > 0 && OpacityRuleCache.IsExcludedEquipment(type, slot);
        // Preserve matching excluded native slots for known attachments;
        // an anchor is not proof of a particular owning item.
        return anchor switch
        {
            Anchor.Back => Excluded(EquipType.Back, player.back) ||
                Excluded(EquipType.Back, player.backpack) || Excluded(EquipType.Back, player.tail),
            Anchor.Front => Excluded(EquipType.Front, player.front),
            Anchor.HandsOn => Excluded(EquipType.HandsOn, player.handon),
            Anchor.HandsOff => Excluded(EquipType.HandsOff, player.handoff),
            Anchor.Shield => Excluded(EquipType.Shield, player.shield),
            Anchor.Waist => Excluded(EquipType.Waist, player.waist),
            Anchor.Neck => Excluded(EquipType.Neck, player.neck),
            Anchor.Face => Excluded(EquipType.Face, player.face) ||
                Excluded(EquipType.Face, player.faceHead) || Excluded(EquipType.Face, player.faceFlower),
            Anchor.Balloon => Excluded(EquipType.Balloon, player.balloon) ||
                Excluded(EquipType.Balloon, player.balloonFront),
            Anchor.Shoes => Excluded(EquipType.Shoes, player.shoe),
            Anchor.Head => Excluded(EquipType.Head, player.head),
            Anchor.Body => Excluded(EquipType.Body, player.body),
            Anchor.Legs => Excluded(EquipType.Legs, player.legs),
            _ => false
        };
    }

    internal static bool CanCapture(Anchor anchor, Player player, OpacityConfig config)
    {
        if (EquipmentAppearancePlayer.Multiplier(config, Kind(anchor)) == 100 ||
            IsEquipmentExcluded(anchor, player, config))
            return false;
        return anchor switch
        {
            Anchor.Shoes => player.shoe > 0,
            Anchor.Head => player.head > 0,
            Anchor.Body => player.body > 0,
            Anchor.Legs => player.legs > 0,
            Anchor.Back or Anchor.Front or Anchor.HandsOn or Anchor.HandsOff or Anchor.Shield or
                Anchor.Waist or Anchor.Neck or Anchor.Face or Anchor.Balloon => true,
            _ => false
        };
    }
}
