using AnakinsQoL.Internal;
using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Xna.Framework;
using ProjectileEffectOpacity.Common.Rendering;
using ProjectileEffectOpacity.Common.UI;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ProjectileEffectOpacity.Common.Diagnostics;

// Read-only policy facts, not GPU alpha or entity/draw census.
// No cache preparation, projectile traversal or foreign API calls.
internal sealed class OpacityStatistics : ModSystem
{
    private static string[][] cached;
    private static ulong lastTick;
    private static string culture;
    private static OpacityConfig cachedConfig;
    internal static string L(string key) =>
        Language.GetTextValue("Mods.ProjectileEffectOpacity.Statistics." + key);

    internal static bool TryLocalPlayer(out Player player)
    {
        player = null;
        if (Main.dedServ || Main.gameMenu || Main.netMode == NetmodeID.Server ||
            Main.myPlayer < 0 || Main.myPlayer >= Main.maxPlayers) return false;
        player = Main.LocalPlayer;
        return player != null && player.active && player.whoAmI == Main.myPlayer;
    }

    internal static void Invalidate()
    {
        cached = null;
        cachedConfig = null;
        culture = null;
        lastTick = 0;
    }

    public override void OnWorldLoad() => Invalidate();
    public override void OnWorldUnload() => Invalidate();
    public override void Unload() => Invalidate();

    private static string Label(string field) =>
        Language.GetTextValue("Mods.ProjectileEffectOpacity.Configs.OpacityConfig." + field + ".Label");
    private static string Bool(bool value) => L(value ? "Yes" : "No");
    private static string Number(int value) => value.ToString(CultureInfo.InvariantCulture);
    private static string Percent(int value) => Number(value) + "%";

    internal static string[][] GetRows() => StatisticsRows.V1(Rows());

    internal static string[][] GetRowsV2() => StatisticsRows.Copy(Rows());

    private static string[][] Rows()
    {
        if (!TryLocalPlayer(out _)) return Array.Empty<string[]>();
        var c = ModContent.GetInstance<OpacityConfig>();
        ulong now = Main.GameUpdateCount;
        string currentCulture = Language.ActiveCulture.Name;
        if (cached == null || !ReferenceEquals(cachedConfig, c) ||
            culture != currentCulture || OpacityStatisticsPolicy.RefreshDue(lastTick, now))
        {
            cached = Build(c);
            cachedConfig = c;
            lastTick = now;
            culture = currentCulture;
        }
        return cached;
    }

    private static string[][] Build(OpacityConfig c)
    {
        var rows = new List<string[]>(46);
        void Row(string section, string key, string label, string value, string tip, StatisticsValueState state = StatisticsValueState.Normal) =>
            rows.Add(StatisticsRows.Row(section + "." + key, L("Sections." + section), label, value, tip, state));
        void Flag(string key, bool value, string tip, string label = null, StatisticsValueState state = StatisticsValueState.Normal) =>
            Row("Mode", key, label ?? Label(key), Bool(value), L(tip), state);
        void Multiplier(string section, string key, int value) =>
            Row(section, key, Label(key), Percent(OpacityStatisticsPolicy.EffectivePercent(c.Enabled,
                key == nameof(c.HostileProjectiles) ? c.EffectiveHostileOpacity : c.EffectiveOpacity(value))),
                L("Configured") + ": " + Percent(Math.Clamp(value, 0, 200)) + "\n" + L("MultiplierTip"));
        void Rule(string section, string key, int count) =>
            Row(section, key, Label(key), Number(count), L("RuleTip"));

        Flag(nameof(c.Enabled), c.Enabled, "EnabledTip", state: StatisticsRows.Enabled(c.Enabled));
        Flag(nameof(c.SyncGlobalOpacity), c.SyncGlobalOpacity, "SyncTip");
        Row("Mode", nameof(c.GlobalOpacity), Label(nameof(c.GlobalOpacity)), Percent(c.GlobalOpacity), L("SyncTip"));
        Flag(nameof(c.ScaleGlobalOpacity), c.ScaleGlobalOpacity, "ScaleTip");
        Row("Mode", nameof(c.GlobalOpacityScale), Label(nameof(c.GlobalOpacityScale)), Percent(c.GlobalOpacityScale), L("ScaleTip"));
        Flag(nameof(c.DebugMode), c.DebugMode, "DebugTip");
        Flag(nameof(c.IncludeAttachedDrawLayers), c.IncludeAttachedDrawLayers, "AttachedTip");
        Flag(nameof(c.PreferFinalOpacity), c.PreferFinalOpacity, "FinalTip", L("FinalLabel"));
        Flag(nameof(c.ForceAbsoluteOpacity), c.ForceAbsoluteOpacity, "AbsoluteTip", L("AbsoluteLabel"));
        bool attached = ModContent.GetInstance<AppearanceDrawHooks>().AttachedAvailable;
        Flag("AttachedAvailable", attached, "HookTip", L("AttachedAvailable"), StatisticsRows.Available(attached));
        Flag("FinalPlayerAvailable", AppearanceDrawHooks.FinalPlayerAvailable, "HookTip", L("FinalPlayerAvailable"), StatisticsRows.Available(AppearanceDrawHooks.FinalPlayerAvailable));
        Flag("FinalProjectileAvailable", AppearanceDrawHooks.FinalProjectileAvailable, "HookTip", L("FinalProjectileAvailable"), StatisticsRows.Available(AppearanceDrawHooks.FinalProjectileAvailable));
        Row("Mode", "PlayerMode", L("PlayerMode"), L(OpacityStatisticsPolicy.DrawMode(c.Enabled, c.PreferFinalOpacity,
            c.ForceAbsoluteOpacity, AppearanceDrawHooks.FinalPlayerAvailable)), L("PlayerModeTip"),
            !c.Enabled ? StatisticsValueState.Disabled :
            c.PreferFinalOpacity && !AppearanceDrawHooks.FinalPlayerAvailable ? StatisticsValueState.Partial : StatisticsValueState.Normal);
        Row("Mode", "ProjectileMode", L("ProjectileMode"), L(OpacityStatisticsPolicy.DrawMode(c.Enabled, c.PreferFinalOpacity,
            c.ForceAbsoluteOpacity, AppearanceDrawHooks.FinalProjectileAvailable)), L("ProjectileModeTip"),
            !c.Enabled ? StatisticsValueState.Disabled :
            c.PreferFinalOpacity && !AppearanceDrawHooks.FinalProjectileAvailable ? StatisticsValueState.Partial : StatisticsValueState.Normal);

        Multiplier("Projectiles", nameof(c.Minions), c.Minions);
        Multiplier("Projectiles", nameof(c.Pets), c.Pets);
        Multiplier("Projectiles", nameof(c.LightPets), c.LightPets);
        Multiplier("Projectiles", nameof(c.OwnProjectiles), c.OwnProjectiles);
        Multiplier("Projectiles", nameof(c.OtherProjectiles), c.OtherProjectiles);
        Multiplier("Projectiles", nameof(c.AccessoryOrbitals), c.AccessoryOrbitals);
        Multiplier("Projectiles", nameof(c.AuraEffects), c.AuraEffects);
        Multiplier("Projectiles", nameof(c.HostileProjectiles), c.HostileProjectiles);
        Multiplier("Armor", nameof(c.HeadAppearance), c.HeadAppearance);
        Multiplier("Armor", nameof(c.BodyAppearance), c.BodyAppearance);
        Multiplier("Armor", nameof(c.LegAppearance), c.LegAppearance);
        Multiplier("Armor", nameof(c.ArmorSetEffects), c.ArmorSetEffects);
        Multiplier("Accessories", nameof(c.EquipmentAppearance), c.EquipmentAppearance);
        Multiplier("Accessories", nameof(c.WingAppearance), c.WingAppearance);
        Multiplier("Accessories", nameof(c.ShoeAppearance), c.ShoeAppearance);
        Multiplier("WeaponsAndTravel", nameof(c.WeaponAppearance), c.WeaponAppearance);
        Multiplier("WeaponsAndTravel", nameof(c.MountAppearance), c.MountAppearance);
        Multiplier("WeaponsAndTravel", nameof(c.GrapplingHooks), c.GrapplingHooks);

        Row("Map", nameof(c.InvisibleMapOpacity), Label(nameof(c.InvisibleMapOpacity)),
            Percent(c.EffectiveOpacity(c.InvisibleMapOpacity, portrait: true)),
            L("Configured") + ": " + Percent(c.InvisibleMapOpacity) + "\n" + L("MapOpacityTip"));

        Rule("Classification", nameof(c.OrbitalTypes), c.OrbitalTypes?.Count ?? 0);
        Rule("Classification", nameof(c.AuraTypes), c.AuraTypes?.Count ?? 0);
        Rule("Classification", nameof(c.WeaponProjectileTypes), c.WeaponProjectileTypes?.Count ?? 0);
        Rule("Classification", nameof(c.GrapplingHookTypes), c.GrapplingHookTypes?.Count ?? 0);
        Rule("Classification", nameof(c.PlayerLayerRules), c.PlayerLayerRules?.Count ?? 0);
        Rule("Exclusions", nameof(c.ExcludedEquipment), c.ExcludedEquipment?.Count ?? 0);
        Rule("Exclusions", nameof(c.ExcludedWeapons), c.ExcludedWeapons?.Count ?? 0);
        Rule("Exclusions", nameof(c.ExcludedMounts), c.ExcludedMounts?.Count ?? 0);
        Rule("Exclusions", nameof(c.ExcludedTypes), c.ExcludedTypes?.Count ?? 0);
        Row("Rules", "IgnoredProjectiles", L("IgnoredProjectiles"), OpacityRuleCache.ProjectilesPrepared(c)
            ? Number(OpacityRuleCache.IgnoredProjectileDefinitions) : L("Unavailable"), L("IgnoredTip"), StatisticsRows.Available(OpacityRuleCache.ProjectilesPrepared(c)));
        Row("Rules", "IgnoredEquipment", L("IgnoredEquipment"), OpacityRuleCache.EquipmentPrepared(c)
            ? Number(OpacityRuleCache.IgnoredEquipmentDefinitions) : L("Unavailable"), L("IgnoredTip"), StatisticsRows.Available(OpacityRuleCache.EquipmentPrepared(c)));
        // Keep the first 44 public V1/V2 rows in their original order.
        Multiplier("Projectiles", nameof(c.CustomProjectiles), c.CustomProjectiles);
        Rule("Classification", nameof(c.CustomProjectileTypes), c.CustomProjectileTypes?.Count ?? 0);
        return rows.ToArray();
    }

    // Compact hover directly reads seven small policy facts; no expanded rows
    // or cache preparation. Distinguish independent player/projectile paths.
    internal static string StatusSummary()
    {
        var c = ModContent.GetInstance<OpacityConfig>();
        string Line(string label, string value) => "[c/E3C989:" + label + ":] [c/BDA3F5:" + value + "]";
        string P(int value) => Percent(OpacityStatisticsPolicy.EffectivePercent(c.Enabled, c.EffectiveOpacity(value)));
        string player = L(OpacityStatisticsPolicy.DrawMode(c.Enabled, c.PreferFinalOpacity,
            c.ForceAbsoluteOpacity, AppearanceDrawHooks.FinalPlayerAvailable));
        string projectile = L(OpacityStatisticsPolicy.DrawMode(c.Enabled, c.PreferFinalOpacity,
            c.ForceAbsoluteOpacity, AppearanceDrawHooks.FinalProjectileAvailable));
        return string.Join("\n",
            Line(Label(nameof(c.Enabled)), Bool(c.Enabled)),
            Line(L("PlayerMode"), player),
            Line(L("ProjectileMode"), projectile),
            Line(Label(nameof(c.Minions)), P(c.Minions)),
            Line(Label(nameof(c.OwnProjectiles)), P(c.OwnProjectiles)),
            Line(Label(nameof(c.OtherProjectiles)), P(c.OtherProjectiles)),
            Line(Label(nameof(c.HostileProjectiles)), Percent(OpacityStatisticsPolicy.EffectivePercent(c.Enabled, c.EffectiveHostileOpacity))));
    }

    internal static void Print()
    {
        if (!TryLocalPlayer(out _)) return;
        var accent = new Color(189, 163, 245);
        Main.NewText("[OTC]", accent);
        Main.NewText(L("Title"), accent);
        string section = null;
        foreach (var row in GetRowsV2())
        {
            if (section != row[1])
            {
                section = row[1];
                Main.NewText(section, accent);
            }
            Main.NewText(row[2] + ": [c/" + StatisticsRows.Hex(row, "FFFFFF") + ":" + row[3] + "]", Color.White);
        }
    }
}
