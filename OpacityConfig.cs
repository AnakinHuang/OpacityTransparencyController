using System.Collections.Generic;
using System.ComponentModel;
using Microsoft.Xna.Framework;
using ProjectileEffectOpacity.Common.UI;
using ProjectileEffectOpacity.Common.Diagnostics;
using ProjectileEffectOpacity.Common.Rendering;
using Terraria.ModLoader.Config;

namespace ProjectileEffectOpacity;

[BackgroundColor(57, 45, 80, 216)]
public sealed class OpacityConfig : ModConfig
{
    public override ConfigScope Mode => ConfigScope.ClientSide;

    [Header("General")]
    [DefaultValue(true)]
    [BackgroundColor(81, 65, 111, 224)]
    public bool ShowWelcomeMessage { get; set; } = true;

    [DefaultValue(true)]
    [BackgroundColor(81, 65, 111, 224)]
    public bool Enabled { get; set; } = true;

    [DefaultValue(true)]
    [BackgroundColor(81, 65, 111, 224)]
    public bool IncludeAttachedDrawLayers { get; set; } = true;

    [DefaultValue(false)]
    [BackgroundColor(81, 65, 111, 224)]
    public bool PreferFinalOpacity { get; set; }

    [DefaultValue(false)]
    [BackgroundColor(116, 46, 53)]
    public bool ForceAbsoluteOpacity { get; set; }

    [Header("MapVisibility")]
    [DefaultValue(false)]
    [BackgroundColor(81, 65, 111, 224)]
    public bool ShowInvisibleSelfOnMap { get; set; }

    [DefaultValue(55), Range(20, 100), Increment(1), Slider]
    [BackgroundColor(81, 65, 111, 224)]
    [SliderColor(189, 163, 245)]
    public int InvisibleMapOpacity { get; set; } = 55;

    [DefaultValue(true)]
    [BackgroundColor(81, 65, 111, 224)]
    public bool InvisibleMapBorder { get; set; } = true;

    [DefaultValue(typeof(Color), "189, 163, 245, 255")]
    [BackgroundColor(81, 65, 111, 224)]
    [ColorNoAlpha]
    [CustomModConfigItem(typeof(MapBorderColorElement))]
    public Color InvisibleMapBorderColor { get; set; } = new(189, 163, 245);

    [DefaultValue(false)]
    [BackgroundColor(81, 65, 111, 224)]
    public bool InvisibleMapPulse { get; set; }

    [Header("VisibleMapAppearance")]
    [DefaultValue(false)]
    [BackgroundColor(81, 65, 111, 224)]
    public bool OverrideVisibleMapIcon { get; set; }

    [DefaultValue(typeof(Color), "255, 255, 255, 255")]
    [BackgroundColor(81, 65, 111, 224)]
    [ColorNoAlpha]
    [CustomModConfigItem(typeof(MapBorderColorElement))]
    public Color VisibleMapBorderColor { get; set; } = Color.White;

    [Header("Projectiles")]
    [DefaultValue(100), Range(0, 200), Increment(1), Slider]
    [BackgroundColor(81, 65, 111, 224)]
    [SliderColor(189, 163, 245)]
    public int Minions { get; set; } = 100;

    [DefaultValue(100), Range(0, 200), Increment(1), Slider]
    [BackgroundColor(81, 65, 111, 224)]
    [SliderColor(189, 163, 245)]
    public int Pets { get; set; } = 100;

    [DefaultValue(100), Range(0, 200), Increment(1), Slider]
    [BackgroundColor(81, 65, 111, 224)]
    [SliderColor(189, 163, 245)]
    public int LightPets { get; set; } = 100;

    [DefaultValue(100), Range(0, 200), Increment(1), Slider]
    [BackgroundColor(81, 65, 111, 224)]
    [SliderColor(189, 163, 245)]
    public int OwnProjectiles { get; set; } = 100;

    [DefaultValue(100), Range(0, 200), Increment(1), Slider]
    [BackgroundColor(81, 65, 111, 224)]
    [SliderColor(189, 163, 245)]
    public int OtherProjectiles { get; set; } = 100;

    [DefaultValue(100), Range(0, 200), Increment(1), Slider]
    [BackgroundColor(81, 65, 111, 224)]
    [SliderColor(189, 163, 245)]
    public int AccessoryOrbitals { get; set; } = 100;

    [DefaultValue(100), Range(0, 200), Increment(1), Slider]
    [BackgroundColor(81, 65, 111, 224)]
    [SliderColor(189, 163, 245)]
    public int AuraEffects { get; set; } = 100;

    [DefaultValue(100), Range(0, 200), Increment(1), Slider]
    [BackgroundColor(81, 65, 111, 224)]
    [SliderColor(189, 163, 245)]
    public int HostileProjectiles { get; set; } = 100;

    [Header("Armor")]
    [DefaultValue(100), Range(0, 200), Increment(1), Slider]
    [BackgroundColor(81, 65, 111, 224)]
    [SliderColor(189, 163, 245)]
    public int HeadAppearance { get; set; } = 100;

    [DefaultValue(100), Range(0, 200), Increment(1), Slider]
    [BackgroundColor(81, 65, 111, 224)]
    [SliderColor(189, 163, 245)]
    public int BodyAppearance { get; set; } = 100;

    [DefaultValue(100), Range(0, 200), Increment(1), Slider]
    [BackgroundColor(81, 65, 111, 224)]
    [SliderColor(189, 163, 245)]
    public int LegAppearance { get; set; } = 100;

    [Header("Accessories")]
    [DefaultValue(100), Range(0, 200), Increment(1), Slider]
    [BackgroundColor(81, 65, 111, 224)]
    [SliderColor(189, 163, 245)]
    public int EquipmentAppearance { get; set; } = 100;

    [DefaultValue(100), Range(0, 200), Increment(1), Slider]
    [BackgroundColor(81, 65, 111, 224)]
    [SliderColor(189, 163, 245)]
    public int WingAppearance { get; set; } = 100;

    [DefaultValue(100), Range(0, 200), Increment(1), Slider]
    [BackgroundColor(81, 65, 111, 224)]
    [SliderColor(189, 163, 245)]
    public int ShoeAppearance { get; set; } = 100;

    [Header("WeaponsAndTravel")]
    [DefaultValue(100), Range(0, 200), Increment(1), Slider]
    [BackgroundColor(81, 65, 111, 224)]
    [SliderColor(189, 163, 245)]
    public int WeaponAppearance { get; set; } = 100;

    [DefaultValue(100), Range(0, 200), Increment(1), Slider]
    [BackgroundColor(81, 65, 111, 224)]
    [SliderColor(189, 163, 245)]
    public int MountAppearance { get; set; } = 100;

    [DefaultValue(100), Range(0, 200), Increment(1), Slider]
    [BackgroundColor(81, 65, 111, 224)]
    [SliderColor(189, 163, 245)]
    public int GrapplingHooks { get; set; } = 100;

    [Header("ManualClassification")]
    [BackgroundColor(81, 65, 111, 224)]
    public List<ProjectileDefinition> OrbitalTypes { get; set; } = new();

    [BackgroundColor(81, 65, 111, 224)]
    public List<ProjectileDefinition> AuraTypes { get; set; } = new();

    [BackgroundColor(81, 65, 111, 224)]
    public List<ProjectileDefinition> WeaponProjectileTypes { get; set; } = new();

    [BackgroundColor(81, 65, 111, 224)]
    public List<ProjectileDefinition> GrapplingHookTypes { get; set; } = new();

    [Header("Exclusions")]
    [BackgroundColor(81, 65, 111, 224)]
    public List<ItemDefinition> ExcludedEquipment { get; set; } = new();

    [BackgroundColor(81, 65, 111, 224)]
    public List<ItemDefinition> ExcludedWeapons { get; set; } = new();

    [BackgroundColor(81, 65, 111, 224)]
    public List<ItemDefinition> ExcludedMounts { get; set; } = new();

    [BackgroundColor(81, 65, 111, 224)]
    public List<ProjectileDefinition> ExcludedTypes { get; set; } = new();

    [Header("StatusDisplay")]
    [DefaultValue(true)]
    [BackgroundColor(81, 65, 111, 224)]
    public bool ShowStatusBuff { get; set; } = true;

    [Header("Diagnostics")]
    [DefaultValue(false)]
    [BackgroundColor(81, 65, 111, 224)]
    public bool DebugMode { get; set; }

    public override void OnChanged()
    {
        OpacityRuleCache.Invalidate();
        OpacityDiagnostics.SettingsChanged();
        OpacityStatistics.Invalidate();
    }
}
