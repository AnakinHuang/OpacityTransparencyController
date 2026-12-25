using System;
using ProjectileEffectOpacity.Common.Rendering;
using Terraria;
using Terraria.ModLoader;

namespace ProjectileEffectOpacity.Common.Diagnostics;

// First observation per category per config revision, never one log per draw.
// The draw hooks record numbers only; bounded automatic evidence is log-only.
public sealed class OpacityDiagnostics : ModSystem
{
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
        ZeroOpacityDrawing.ResetSamples();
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

    private void Header(string key) =>
        Mod.Logger.Info("[OTC][DEBUG] report=" + key);

    private void Line(string text) =>
        Mod.Logger.Info("[OTC][DEBUG] " + text.Replace('\r', ' ').Replace('\n', ' '));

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
        }
        if (now < lastReport)
            lastReport = 0;
        if (reported && now - lastReport < 120)
            return;

        if (dirty)
        {
            // Observe existing cache readiness. Diagnostics must not prepare rules.
            Header("Settings");
            Line(nameof(config.Enabled) + "=" + config.Enabled);
            Line(nameof(config.SkipZeroOpacityDraws) + "=" + config.SkipZeroOpacityDraws);
            Line(nameof(config.SuppressHiddenParticles) + "=" + config.SuppressHiddenParticles);
            Line(nameof(config.ProtectCombatCues) + "=" + config.ProtectCombatCues);
            Line(nameof(config.ShowStatusBuff) + "=" + config.ShowStatusBuff);
            Line(nameof(config.SyncGlobalOpacity) + "=" + config.SyncGlobalOpacity);
            Line(nameof(config.ScaleGlobalOpacity) + "=" + config.ScaleGlobalOpacity);
            Line(nameof(config.IncludeAttachedDrawLayers) + "=" + config.IncludeAttachedDrawLayers);
            Line(nameof(config.PreferFinalOpacity) + "=" + config.PreferFinalOpacity);
            Line(nameof(config.ForceAbsoluteOpacity) + "=" + config.ForceAbsoluteOpacity);
            Line(nameof(config.ShowInvisibleSelfOnMap) + "=" + config.ShowInvisibleSelfOnMap);
            Line(nameof(config.InvisibleMapBorder) + "=" + config.InvisibleMapBorder);
            Line(nameof(config.InvisibleMapPulse) + "=" + config.InvisibleMapPulse);
            Line(nameof(config.OverrideVisibleMapIcon) + "=" + config.OverrideVisibleMapIcon);
            Line(nameof(config.GlobalOpacity) + "=" + config.GlobalOpacity + "%");
            Line(nameof(config.GlobalOpacityScale) + "=" + config.GlobalOpacityScale + "%");
            void Multiplier(string field, int basis, bool portrait = false)
            {
                int effective = portrait || config.Enabled ? config.EffectiveOpacity(basis, portrait) : 100;
                if (config.Enabled && field == nameof(config.HostileProjectiles)) effective = config.EffectiveHostileOpacity;
                Line(field + " base=" + basis + "% effective=" + effective + "%");
            }
            Multiplier(nameof(config.Minions), config.Minions);
            Multiplier(nameof(config.Pets), config.Pets);
            Multiplier(nameof(config.LightPets), config.LightPets);
            Multiplier(nameof(config.OwnProjectiles), config.OwnProjectiles);
            Multiplier(nameof(config.OtherProjectiles), config.OtherProjectiles);
            Multiplier(nameof(config.AccessoryOrbitals), config.AccessoryOrbitals);
            Multiplier(nameof(config.AuraEffects), config.AuraEffects);
            Multiplier(nameof(config.CustomProjectiles), config.CustomProjectiles);
            Multiplier(nameof(config.HostileProjectiles), config.HostileProjectiles);
            Multiplier(nameof(config.EquipmentAppearance), config.EquipmentAppearance);
            Multiplier(nameof(config.HeadAppearance), config.HeadAppearance);
            Multiplier(nameof(config.BodyAppearance), config.BodyAppearance);
            Multiplier(nameof(config.LegAppearance), config.LegAppearance);
            Multiplier(nameof(config.ArmorSetEffects), config.ArmorSetEffects);
            Multiplier(nameof(config.WingAppearance), config.WingAppearance);
            Multiplier(nameof(config.ShoeAppearance), config.ShoeAppearance);
            Multiplier(nameof(config.WeaponAppearance), config.WeaponAppearance);
            Multiplier(nameof(config.MountAppearance), config.MountAppearance);
            Multiplier(nameof(config.GrapplingHooks), config.GrapplingHooks);
            Multiplier(nameof(config.InvisibleMapOpacity), config.InvisibleMapOpacity, portrait: true);
            var invisibleBorder = config.InvisibleMapBorderColor;
            var visibleBorder = config.VisibleMapBorderColor;
            Line(nameof(config.InvisibleMapBorderColor) + $"=#{invisibleBorder.R:X2}{invisibleBorder.G:X2}{invisibleBorder.B:X2}");
            Line(nameof(config.VisibleMapBorderColor) + $"=#{visibleBorder.R:X2}{visibleBorder.G:X2}{visibleBorder.B:X2}");
            Line("finalPlayerAvailable=" + AppearanceDrawHooks.FinalPlayerAvailable +
                " finalProjectileAvailable=" + AppearanceDrawHooks.FinalProjectileAvailable);
            Line(nameof(config.OrbitalTypes) + " count=" + (config.OrbitalTypes?.Count ?? 0));
            Line(nameof(config.AuraTypes) + " count=" + (config.AuraTypes?.Count ?? 0));
            Line(nameof(config.CustomProjectileTypes) + " count=" + (config.CustomProjectileTypes?.Count ?? 0));
            Line(nameof(config.ExcludedTypes) + " count=" + (config.ExcludedTypes?.Count ?? 0));
            Line(nameof(config.PlayerLayerRules) + " count=" + (config.PlayerLayerRules?.Count ?? 0));
            Line(nameof(config.AutoExtendedDrawing) + "=" + config.AutoExtendedDrawing);
            Line(nameof(config.ExtendedDrawRules) + " count=" + (config.ExtendedDrawRules?.Count ?? 0));
            Line(nameof(config.ExcludedEquipment) + " count=" + (config.ExcludedEquipment?.Count ?? 0));
            Line(nameof(config.ExcludedWeapons) + " count=" + (config.ExcludedWeapons?.Count ?? 0));
            Line(nameof(config.WeaponProjectileTypes) + " count=" + (config.WeaponProjectileTypes?.Count ?? 0));
            Line(nameof(config.GrapplingHookTypes) + " count=" + (config.GrapplingHookTypes?.Count ?? 0));
            Line(nameof(config.ExcludedMounts) + " count=" + (config.ExcludedMounts?.Count ?? 0));
            Line("ignoredProjectileDefinitions=" + (OpacityRuleCache.ProjectilesPrepared(config)
                ? OpacityRuleCache.IgnoredProjectileDefinitions.ToString() : "N/A"));
            Line("ignoredEquipmentDefinitions=" + (OpacityRuleCache.EquipmentPrepared(config)
                ? OpacityRuleCache.IgnoredEquipmentDefinitions.ToString() : "N/A"));
            dirty = false;
            lastReport = now;
            reported = true;
            return;
        }

        if (pending == 0 && !equipmentPending && !ZeroOpacityDrawing.HasSamples)
            return;

        Header("Samples");
        if (ZeroOpacityDrawing.HasSamples)
        {
            Line(ZeroOpacityDrawing.SampleSummary());
            ZeroOpacityDrawing.ResetSamples();
        }
        for (int i = 0; i < Types.Length; i++)
        {
            if ((pending & (1 << i)) == 0)
                continue;
            var category = (OpacityCategory)i;
            Line("category=" + category + " projectileType=" + Types[i] + " effective=" + Values[i] + "%");
        }
        if (equipmentPending)
            Line("equipmentAdjusted=" + equipmentAdjusted + " equipmentExcluded=" + equipmentExcluded);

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
