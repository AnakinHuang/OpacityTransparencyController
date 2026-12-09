using System;
using Microsoft.Xna.Framework;
using ProjectileEffectOpacity.Common.Rendering;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ProjectileEffectOpacity.Common.Diagnostics;

internal enum OpacityCategory
{
    Minions,
    Pets,
    LightPets,
    OwnProjectiles,
    OtherProjectiles,
    AccessoryOrbitals,
    AuraEffects,
    HostileProjectiles,
    GrapplingHooks,
    WeaponAppearance,
    Excluded,
    Unclassified,
    Count
}

// First observation per category per config revision, never one log per draw.
// The draw hooks record numbers only; local chat is emitted from update.
public sealed class OpacityDiagnostics : ModSystem
{
    private static readonly Color Accent = new(189, 163, 245);
    private static readonly int[] Types = new int[(int)OpacityCategory.Count];
    private static readonly int[] Values = new int[(int)OpacityCategory.Count];
    private static int seen, pending;
    private static bool dirty = true, wasEnabled, equipmentSeen, equipmentPending;
    private static int equipmentAdjusted, equipmentExcluded;
    private static ulong lastReport;
    private static bool reported;

    internal static void SettingsChanged()
    {
        dirty = true;
        seen = pending = 0;
        equipmentSeen = equipmentPending = false;
    }

    internal static void ObserveProjectile(OpacityCategory category, int type, int opacity)
    {
        if (Main.gameMenu || type <= 0)
            return;
        int index = (int)category;
        int bit = 1 << index;
        if ((seen & bit) != 0)
            return;

        seen |= bit;
        pending |= bit;
        Types[index] = type;
        Values[index] = opacity;
    }

    internal static void ObserveEquipment(int adjusted, int excluded)
    {
        if (equipmentSeen)
            return;

        equipmentSeen = equipmentPending = true;
        equipmentAdjusted = adjusted;
        equipmentExcluded = excluded;
    }

    private static string L(string key, params object[] args) =>
        Language.GetTextValue("Mods.ProjectileEffectOpacity.Diagnostics." + key, args);

    private static string Label(string field) =>
        Language.GetTextValue("Mods.ProjectileEffectOpacity.Configs.OpacityConfig." + field + ".Label");

    private void Header(string key)
    {
        Main.NewText("[OTC]", Accent);
        Main.NewText(L(key), Accent);
        Mod.Logger.Info("[OTC][DEBUG] report=" + key);
    }

    private void Line(string text)
    {
        Main.NewText(text, Color.White);
        Mod.Logger.Info("[OTC][DEBUG] " + text.Replace('\r', ' ').Replace('\n', ' '));
    }

    public override void PostUpdateEverything()
    {
        if (Main.dedServ || Main.gameMenu)
            return;
        var config = ModContent.GetInstance<OpacityConfig>();
        if (!config.DebugMode)
        {
            if (wasEnabled)
                Header("Disabled");
            wasEnabled = false;
            pending = seen = 0;
            equipmentPending = equipmentSeen = false;
            return;
        }

        ulong now = Main.GameUpdateCount;
        if (!wasEnabled)
        {
            wasEnabled = true;
            dirty = true;
            reported = false;
        }
        if (now < lastReport)
            lastReport = 0;
        if (reported && now - lastReport < 120)
            return;

        if (dirty)
        {
            // A debug report may be requested before either render hook has
            // sampled a texture. Resolve the rule lists now, only in debug.
            OpacityRuleCache.PrepareProjectiles(config);
            OpacityRuleCache.PrepareEquipment(config);
            Header("Settings");
            Line(Label(nameof(config.Enabled)) + ": " + L(config.Enabled ? "Yes" : "No"));
            Line(Label(nameof(config.ShowStatusBuff)) + ": " + L(config.ShowStatusBuff ? "Yes" : "No"));
            Line(Label(nameof(config.SyncGlobalOpacity)) + ": " + L(config.SyncGlobalOpacity ? "Yes" : "No"));
            Line(Label(nameof(config.GlobalOpacity)) + ": " + config.GlobalOpacity + "%");
            Line(Label(nameof(config.ScaleGlobalOpacity)) + ": " + L(config.ScaleGlobalOpacity ? "Yes" : "No"));
            Line(Label(nameof(config.GlobalOpacityScale)) + ": " + config.GlobalOpacityScale + "%");
            void Multiplier(string field, int basis, bool portrait = false)
            {
                int effective = portrait || config.Enabled ? config.EffectiveOpacity(basis, portrait) : 100;
                Line(Label(field) + ": " + basis + "% -> " + effective + "%");
            }
            Multiplier(nameof(config.Minions), config.Minions);
            Multiplier(nameof(config.Pets), config.Pets);
            Multiplier(nameof(config.LightPets), config.LightPets);
            Multiplier(nameof(config.OwnProjectiles), config.OwnProjectiles);
            Multiplier(nameof(config.OtherProjectiles), config.OtherProjectiles);
            Multiplier(nameof(config.AccessoryOrbitals), config.AccessoryOrbitals);
            Multiplier(nameof(config.AuraEffects), config.AuraEffects);
            Multiplier(nameof(config.HostileProjectiles), config.HostileProjectiles);
            Multiplier(nameof(config.EquipmentAppearance), config.EquipmentAppearance);
            Multiplier(nameof(config.HeadAppearance), config.HeadAppearance);
            Multiplier(nameof(config.BodyAppearance), config.BodyAppearance);
            Multiplier(nameof(config.LegAppearance), config.LegAppearance);
            Multiplier(nameof(config.WingAppearance), config.WingAppearance);
            Multiplier(nameof(config.ShoeAppearance), config.ShoeAppearance);
            Multiplier(nameof(config.WeaponAppearance), config.WeaponAppearance);
            Multiplier(nameof(config.MountAppearance), config.MountAppearance);
            Multiplier(nameof(config.GrapplingHooks), config.GrapplingHooks);
            Line(Label(nameof(config.IncludeAttachedDrawLayers)) + ": " + L(config.IncludeAttachedDrawLayers ? "Yes" : "No") +
                " | " + Label(nameof(config.PreferFinalOpacity)) + ": " + L(config.PreferFinalOpacity ? "Yes" : "No"));
            Line(Label(nameof(config.ForceAbsoluteOpacity)) + ": " + L(config.ForceAbsoluteOpacity ? "Yes" : "No"));
            Line(Label(nameof(config.ShowInvisibleSelfOnMap)) + ": " + L(config.ShowInvisibleSelfOnMap ? "Yes" : "No"));
            Multiplier(nameof(config.InvisibleMapOpacity), config.InvisibleMapOpacity, portrait: true);
            Line(Label(nameof(config.InvisibleMapBorder)) + ": " + L(config.InvisibleMapBorder ? "Yes" : "No") +
                " | " + Label(nameof(config.InvisibleMapPulse)) + ": " + L(config.InvisibleMapPulse ? "Yes" : "No"));
            var invisibleBorder = config.InvisibleMapBorderColor;
            var visibleBorder = config.VisibleMapBorderColor;
            Line(Label(nameof(config.InvisibleMapBorderColor)) + $": #{invisibleBorder.R:X2}{invisibleBorder.G:X2}{invisibleBorder.B:X2}");
            Line(Label(nameof(config.OverrideVisibleMapIcon)) + ": " + L(config.OverrideVisibleMapIcon ? "Yes" : "No") +
                " | " + Label(nameof(config.VisibleMapBorderColor)) + $": #{visibleBorder.R:X2}{visibleBorder.G:X2}{visibleBorder.B:X2}");
            if (AppearanceDrawHooks.WantsFinalPass(config))
                Line(L("FinalAvailability", L(AppearanceDrawHooks.FinalPlayerAvailable ? "Yes" : "No"),
                    L(AppearanceDrawHooks.FinalProjectileAvailable ? "Yes" : "No")));
            Line(L("ExtraLists", config.ExcludedWeapons?.Count ?? 0, config.WeaponProjectileTypes?.Count ?? 0,
                config.GrapplingHookTypes?.Count ?? 0, config.ExcludedMounts?.Count ?? 0));
            Line(L("Lists", config.OrbitalTypes?.Count ?? 0, config.AuraTypes?.Count ?? 0,
                config.ExcludedTypes?.Count ?? 0, config.ExcludedEquipment?.Count ?? 0));
            if (OpacityRuleCache.IgnoredProjectileDefinitions > 0 || OpacityRuleCache.IgnoredEquipmentDefinitions > 0)
                Line(L("IgnoredRules", OpacityRuleCache.IgnoredProjectileDefinitions,
                    OpacityRuleCache.IgnoredEquipmentDefinitions));
            dirty = false;
            lastReport = now;
            reported = true;
            return;
        }

        if (pending == 0 && !equipmentPending)
            return;

        Header("Samples");
        for (int i = 0; i < Types.Length; i++)
        {
            if ((pending & (1 << i)) == 0)
                continue;
            var category = (OpacityCategory)i;
            string label = category is OpacityCategory.Excluded or OpacityCategory.Unclassified
                ? L(category.ToString()) : Label(category.ToString());
            Line(L("Projectile", label, Lang.GetProjectileName(Types[i]).Value, Types[i], Values[i]));
        }
        if (equipmentPending)
            Line(L("Equipment", equipmentAdjusted, equipmentExcluded));

        pending = 0;
        equipmentPending = false;
        lastReport = now;
        reported = true;
    }

    private static void Reset()
    {
        SettingsChanged();
        wasEnabled = false;
        lastReport = 0;
        reported = false;
        OpacityRuleCache.Invalidate();
    }

    public override void OnWorldLoad() => Reset();
    public override void OnWorldUnload() => Reset();
    public override void Unload() => Reset();
}
