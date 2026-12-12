using System.Runtime.Serialization;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.ComponentModel;
using Microsoft.Xna.Framework;
using ProjectileEffectOpacity.Common.UI;
using ProjectileEffectOpacity.Common.Diagnostics;
using ProjectileEffectOpacity.Common.Rendering;
using Terraria.ModLoader.Config;

namespace ProjectileEffectOpacity;

public enum OpacityDrawMode { Normal = 0, FinalRelative = 1, Absolute = 2 }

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

    // Only scalar pending configuration is changed by these setters.
    // Native SaveChanges serializes the pending values before OnChanged.
    private bool populating, syncGlobalOpacity;
    private int globalOpacity = 100, globalOpacityScale = 100;

    [DefaultValue(false)]
    [BackgroundColor(81, 65, 111, 224)]
    public bool SyncGlobalOpacity
    {
        get => syncGlobalOpacity;
        set
        {
            bool changed = syncGlobalOpacity != value;
            syncGlobalOpacity = value;
            if (!populating && changed && value) SynchronizeOpacity();
        }
    }

    [DefaultValue(100), Range(0, 200), Increment(1)]
    [BackgroundColor(81, 65, 111, 224)]
    [SliderColor(189, 163, 245)]
    [CustomModConfigItem(typeof(OpacityAdjustmentElement))]
    public int GlobalOpacity
    {
        get => globalOpacity;
        set
        {
            globalOpacity = GlobalOpacityPolicy.Clamp(value);
            if (!populating && syncGlobalOpacity) SynchronizeOpacity();
        }
    }

    [DefaultValue(false)]
    [BackgroundColor(81, 65, 111, 224)]
    public bool ScaleGlobalOpacity { get; set; }

    [DefaultValue(100), Range(0, 200), Increment(1)]
    [BackgroundColor(81, 65, 111, 224)]
    [SliderColor(189, 163, 245)]
    [CustomModConfigItem(typeof(OpacityAdjustmentElement))]
    public int GlobalOpacityScale
    {
        get => globalOpacityScale;
        set => globalOpacityScale = GlobalOpacityPolicy.Clamp(value);
    }

    [DefaultValue(true)]
    [BackgroundColor(81, 65, 111, 224)]
    public bool IncludeAttachedDrawLayers { get; set; } = true;

    [DefaultValue(OpacityDrawMode.Normal)]
    [BackgroundColor(81, 65, 111, 224)]
    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Include)]
    public OpacityDrawMode DrawingMode { get; set; } = OpacityDrawMode.Normal;

    // Existing rendering and statistics consume effective mode flags.
    internal bool PreferFinalOpacity => DrawingMode is OpacityDrawMode.FinalRelative or OpacityDrawMode.Absolute;
    internal bool ForceAbsoluteOpacity => DrawingMode == OpacityDrawMode.Absolute;
    private bool? legacyFinal, legacyAbsolute;
    [JsonProperty("PreferFinalOpacity", DefaultValueHandling = DefaultValueHandling.Include)]
    private bool? LegacyFinal { set => legacyFinal = value; }
    [JsonProperty("ForceAbsoluteOpacity", DefaultValueHandling = DefaultValueHandling.Include)]
    private bool? LegacyAbsolute { set => legacyAbsolute = value; }

    [Header("MapVisibility")]
    [DefaultValue(true)]
    [BackgroundColor(81, 65, 111, 224)]
    public bool ShowInvisibleSelfOnMap { get; set; } = true;

    [DefaultValue(55), Range(20, 100), Increment(1)]
    [BackgroundColor(81, 65, 111, 224)]
    [SliderColor(189, 163, 245)]
    [CustomModConfigItem(typeof(OpacityAdjustmentElement))]
    public int InvisibleMapOpacity { get => invisibleMapOpacity; set => SetBase(ref invisibleMapOpacity, value, true); }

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
    [DefaultValue(100), Range(0, 200), Increment(1)]
    [BackgroundColor(81, 65, 111, 224)]
    [SliderColor(189, 163, 245)]
    [CustomModConfigItem(typeof(OpacityAdjustmentElement))]
    public int Minions { get => minions; set => SetBase(ref minions, value); }

    [DefaultValue(100), Range(0, 200), Increment(1)]
    [BackgroundColor(81, 65, 111, 224)]
    [SliderColor(189, 163, 245)]
    [CustomModConfigItem(typeof(OpacityAdjustmentElement))]
    public int Pets { get => pets; set => SetBase(ref pets, value); }

    [DefaultValue(100), Range(0, 200), Increment(1)]
    [BackgroundColor(81, 65, 111, 224)]
    [SliderColor(189, 163, 245)]
    [CustomModConfigItem(typeof(OpacityAdjustmentElement))]
    public int LightPets { get => lightPets; set => SetBase(ref lightPets, value); }

    [DefaultValue(100), Range(0, 200), Increment(1)]
    [BackgroundColor(81, 65, 111, 224)]
    [SliderColor(189, 163, 245)]
    [CustomModConfigItem(typeof(OpacityAdjustmentElement))]
    public int OwnProjectiles { get => ownProjectiles; set => SetBase(ref ownProjectiles, value); }

    [DefaultValue(100), Range(0, 200), Increment(1)]
    [BackgroundColor(81, 65, 111, 224)]
    [SliderColor(189, 163, 245)]
    [CustomModConfigItem(typeof(OpacityAdjustmentElement))]
    public int OtherProjectiles { get => otherProjectiles; set => SetBase(ref otherProjectiles, value); }

    [DefaultValue(100), Range(0, 200), Increment(1)]
    [BackgroundColor(81, 65, 111, 224)]
    [SliderColor(189, 163, 245)]
    [CustomModConfigItem(typeof(OpacityAdjustmentElement))]
    public int AccessoryOrbitals { get => accessoryOrbitals; set => SetBase(ref accessoryOrbitals, value); }

    [DefaultValue(100), Range(0, 200), Increment(1)]
    [BackgroundColor(81, 65, 111, 224)]
    [SliderColor(189, 163, 245)]
    [CustomModConfigItem(typeof(OpacityAdjustmentElement))]
    public int AuraEffects { get => auraEffects; set => SetBase(ref auraEffects, value); }

    [DefaultValue(100), Range(0, 200), Increment(1)]
    [BackgroundColor(81, 65, 111, 224)]
    [SliderColor(189, 163, 245)]
    [CustomModConfigItem(typeof(OpacityAdjustmentElement))]
    public int HostileProjectiles { get => hostileProjectiles; set => SetBase(ref hostileProjectiles, value); }

    [Header("Armor")]
    [DefaultValue(100), Range(0, 200), Increment(1)]
    [BackgroundColor(81, 65, 111, 224)]
    [SliderColor(189, 163, 245)]
    [CustomModConfigItem(typeof(OpacityAdjustmentElement))]
    public int HeadAppearance { get => headAppearance; set => SetBase(ref headAppearance, value); }

    [DefaultValue(100), Range(0, 200), Increment(1)]
    [BackgroundColor(81, 65, 111, 224)]
    [SliderColor(189, 163, 245)]
    [CustomModConfigItem(typeof(OpacityAdjustmentElement))]
    public int BodyAppearance { get => bodyAppearance; set => SetBase(ref bodyAppearance, value); }

    [DefaultValue(100), Range(0, 200), Increment(1)]
    [BackgroundColor(81, 65, 111, 224)]
    [SliderColor(189, 163, 245)]
    [CustomModConfigItem(typeof(OpacityAdjustmentElement))]
    public int LegAppearance { get => legAppearance; set => SetBase(ref legAppearance, value); }

    [DefaultValue(100), Range(0, 200), Increment(1)]
    [BackgroundColor(81, 65, 111, 224)]
    [SliderColor(189, 163, 245)]
    [CustomModConfigItem(typeof(OpacityAdjustmentElement))]
    public int ArmorSetEffects { get => armorSetEffects; set => SetBase(ref armorSetEffects, value); }

    [Header("Accessories")]
    [DefaultValue(100), Range(0, 200), Increment(1)]
    [BackgroundColor(81, 65, 111, 224)]
    [SliderColor(189, 163, 245)]
    [CustomModConfigItem(typeof(OpacityAdjustmentElement))]
    public int EquipmentAppearance { get => equipmentAppearance; set => SetBase(ref equipmentAppearance, value); }

    [DefaultValue(100), Range(0, 200), Increment(1)]
    [BackgroundColor(81, 65, 111, 224)]
    [SliderColor(189, 163, 245)]
    [CustomModConfigItem(typeof(OpacityAdjustmentElement))]
    public int WingAppearance { get => wingAppearance; set => SetBase(ref wingAppearance, value); }

    [DefaultValue(100), Range(0, 200), Increment(1)]
    [BackgroundColor(81, 65, 111, 224)]
    [SliderColor(189, 163, 245)]
    [CustomModConfigItem(typeof(OpacityAdjustmentElement))]
    public int ShoeAppearance { get => shoeAppearance; set => SetBase(ref shoeAppearance, value); }

    [Header("WeaponsAndTravel")]
    [DefaultValue(100), Range(0, 200), Increment(1)]
    [BackgroundColor(81, 65, 111, 224)]
    [SliderColor(189, 163, 245)]
    [CustomModConfigItem(typeof(OpacityAdjustmentElement))]
    public int WeaponAppearance { get => weaponAppearance; set => SetBase(ref weaponAppearance, value); }

    [DefaultValue(100), Range(0, 200), Increment(1)]
    [BackgroundColor(81, 65, 111, 224)]
    [SliderColor(189, 163, 245)]
    [CustomModConfigItem(typeof(OpacityAdjustmentElement))]
    public int MountAppearance { get => mountAppearance; set => SetBase(ref mountAppearance, value); }

    [DefaultValue(100), Range(0, 200), Increment(1)]
    [BackgroundColor(81, 65, 111, 224)]
    [SliderColor(189, 163, 245)]
    [CustomModConfigItem(typeof(OpacityAdjustmentElement))]
    public int GrapplingHooks { get => grapplingHooks; set => SetBase(ref grapplingHooks, value); }

    [Header("ManualClassification")]
    [BackgroundColor(81, 65, 111, 224)]
    public List<ProjectileDefinition> OrbitalTypes { get; set; } = new();

    [BackgroundColor(81, 65, 111, 224)]
    public List<ProjectileDefinition> AuraTypes { get; set; } = new();

    [BackgroundColor(81, 65, 111, 224)]
    public List<ProjectileDefinition> WeaponProjectileTypes { get; set; } = new();

    [BackgroundColor(81, 65, 111, 224)]
    public List<ProjectileDefinition> GrapplingHookTypes { get; set; } = new();

    [BackgroundColor(81, 65, 111, 224)]
    public List<PlayerLayerRule> PlayerLayerRules { get; set; } = new();

    [Header("Exclusions")]
    [BackgroundColor(81, 65, 111, 224)]
    public List<ItemDefinition> ExcludedEquipment { get; set; } = new();

    [BackgroundColor(81, 65, 111, 224)]
    public List<ItemDefinition> ExcludedWeapons { get; set; } = new();

    [BackgroundColor(81, 65, 111, 224)]
    public List<ItemDefinition> ExcludedMounts { get; set; } = new();

    [BackgroundColor(81, 65, 111, 224)]
    public List<ProjectileDefinition> ExcludedTypes { get; set; } = new();

    // B.2 verified drawing policies; B.1 remains an isolation override.
    [Header("ExperimentalDrawing")]
    [DefaultValue(ExtendedDrawMode.FollowDefault)]
    [BackgroundColor(81, 65, 111, 224)]
    public ExtendedDrawMode AresDrawMode { get; set; } = ExtendedDrawMode.FollowDefault;

    [DefaultValue(100), Range(0, 200), Increment(1)]
    [BackgroundColor(81, 65, 111, 224)]
    [SliderColor(189, 163, 245)]
    [CustomModConfigItem(typeof(OpacityAdjustmentElement))]
    public int AresDrawOpacity { get; set; } = 100;

    [DefaultValue(ExtendedDrawMode.FollowDefault)]
    [BackgroundColor(81, 65, 111, 224)]
    public ExtendedDrawMode TeslaDrawMode { get; set; } = ExtendedDrawMode.FollowDefault;

    [DefaultValue(100), Range(0, 200), Increment(1)]
    [BackgroundColor(81, 65, 111, 224)]
    [SliderColor(189, 163, 245)]
    [CustomModConfigItem(typeof(OpacityAdjustmentElement))]
    public int TeslaDrawOpacity { get; set; } = 100;

    [DefaultValue(ExtendedDrawMode.FollowDefault)]
    [BackgroundColor(81, 65, 111, 224)]
    public ExtendedDrawMode InfernoDrawMode { get; set; } = ExtendedDrawMode.FollowDefault;

    [DefaultValue(100), Range(0, 200), Increment(1)]
    [BackgroundColor(81, 65, 111, 224)]
    [SliderColor(189, 163, 245)]
    [CustomModConfigItem(typeof(OpacityAdjustmentElement))]
    public int InfernoDrawOpacity { get; set; } = 100;

    // B.1 independent isolation controls, outside global sync/scale.
    [DefaultValue(false)]
    [BackgroundColor(81, 65, 111, 224)]
    public bool ExperimentalDrawingEnabled { get; set; }

    [DefaultValue(100), Range(0, 200), Increment(1)]
    [BackgroundColor(81, 65, 111, 224)]
    [SliderColor(189, 163, 245)]
    [CustomModConfigItem(typeof(OpacityAdjustmentElement))]
    public int ExperimentalAresOpacity { get; set; } = 100;

    [DefaultValue(100), Range(0, 200), Increment(1)]
    [BackgroundColor(81, 65, 111, 224)]
    [SliderColor(189, 163, 245)]
    [CustomModConfigItem(typeof(OpacityAdjustmentElement))]
    public int ExperimentalTeslaOpacity { get; set; } = 100;

    [DefaultValue(100), Range(0, 200), Increment(1)]
    [BackgroundColor(81, 65, 111, 224)]
    [SliderColor(189, 163, 245)]
    [CustomModConfigItem(typeof(OpacityAdjustmentElement))]
    public int ExperimentalInfernoOpacity { get; set; } = 100;

    [DefaultValue(false)]
    [BackgroundColor(81, 65, 111, 224)]
    public bool GuardianDrawProbe { get; set; }

    [DefaultValue(false)]
    [BackgroundColor(81, 65, 111, 224)]
    public bool ExperimentalHideStardustGuardian { get; set; }

    [DefaultValue(ExtendedDrawMode.FollowDefault)]
    [BackgroundColor(81, 65, 111, 224)]
    public ExtendedDrawMode VoidFieldDrawMode { get; set; } = ExtendedDrawMode.FollowDefault;

    [DefaultValue(100), Range(0, 200), Increment(1)]
    [BackgroundColor(81, 65, 111, 224)]
    [SliderColor(189, 163, 245)]
    [CustomModConfigItem(typeof(OpacityAdjustmentElement))]
    public int VoidFieldDrawOpacity { get; set; } = 100;

    [DefaultValue(ExtendedDrawMode.FollowDefault)]
    [BackgroundColor(81, 65, 111, 224)]
    public ExtendedDrawMode ProfanedShieldDrawMode { get; set; } = ExtendedDrawMode.FollowDefault;

    [DefaultValue(100), Range(0, 200), Increment(1)]
    [BackgroundColor(81, 65, 111, 224)]
    [SliderColor(189, 163, 245)]
    [CustomModConfigItem(typeof(OpacityAdjustmentElement))]
    public int ProfanedShieldDrawOpacity { get; set; } = 100;

    [DefaultValue(ExtendedDrawMode.FollowDefault)]
    [BackgroundColor(81, 65, 111, 224)]
    public ExtendedDrawMode StardustGuardianDrawMode { get; set; } = ExtendedDrawMode.FollowDefault;

    [DefaultValue(100), Range(0, 200), Increment(1)]
    [BackgroundColor(81, 65, 111, 224)]
    [SliderColor(189, 163, 245)]
    [CustomModConfigItem(typeof(OpacityAdjustmentElement))]
    public int StardustGuardianDrawOpacity { get; set; } = 100;

    [DefaultValue(ExtendedDrawMode.FollowDefault)]
    [BackgroundColor(81, 65, 111, 224)]
    public ExtendedDrawMode ZenithGuardianDrawMode { get; set; } = ExtendedDrawMode.FollowDefault;

    [DefaultValue(100), Range(0, 200), Increment(1)]
    [BackgroundColor(81, 65, 111, 224)]
    [SliderColor(189, 163, 245)]
    [CustomModConfigItem(typeof(OpacityAdjustmentElement))]
    public int ZenithGuardianDrawOpacity { get; set; } = 100;

    [DefaultValue(ExtendedDrawMode.FollowDefault)]
    [BackgroundColor(81, 65, 111, 224)]
    public ExtendedDrawMode EndogenesisGlowDrawMode { get; set; } = ExtendedDrawMode.FollowDefault;

    [DefaultValue(100), Range(0, 200), Increment(1)]
    [BackgroundColor(81, 65, 111, 224)]
    [SliderColor(189, 163, 245)]
    [CustomModConfigItem(typeof(OpacityAdjustmentElement))]
    public int EndogenesisGlowDrawOpacity { get; set; } = 100;

    // The whitelist is data-only. LMC exposes the scalar automatic switch;
    // edit the nested rules in the native Mod Configuration menu.
    [DefaultValue(true)]
    [BackgroundColor(81, 65, 111, 224)]
    public bool AutoExtendedDrawing { get; set; } = true;

    [BackgroundColor(81, 65, 111, 224)]
    public List<ExtendedDrawRule> ExtendedDrawRules { get; set; } = new();

    // C.1 independent isolation retained until Phase E.
    [DefaultValue(false)]
    [BackgroundColor(81, 65, 111, 224)]
    public bool ExperimentalMetaballEnabled { get; set; }

    [DefaultValue(100), Range(0, 200), Increment(1)]
    [BackgroundColor(81, 65, 111, 224)]
    [SliderColor(189, 163, 245)]
    [CustomModConfigItem(typeof(OpacityAdjustmentElement))]
    public int ExperimentalVoidFieldOpacity { get; set; } = 100;

    [Header("StatusDisplay")]
    [DefaultValue(true)]
    [BackgroundColor(81, 65, 111, 224)]
    public bool ShowStatusBuff { get; set; } = true;

    [Header("Diagnostics")]
    [DefaultValue(false)]
    [BackgroundColor(81, 65, 111, 224)]
    public bool DebugMode { get; set; }

    private int minions = 100;
    private int pets = 100;
    private int lightPets = 100;
    private int ownProjectiles = 100;
    private int otherProjectiles = 100;
    private int accessoryOrbitals = 100;
    private int auraEffects = 100;
    private int hostileProjectiles = 100;
    private int headAppearance = 100;
    private int bodyAppearance = 100;
    private int legAppearance = 100;
    private int armorSetEffects = 100;
    private int equipmentAppearance = 100;
    private int wingAppearance = 100;
    private int shoeAppearance = 100;
    private int weaponAppearance = 100;
    private int mountAppearance = 100;
    private int grapplingHooks = 100;
    private int invisibleMapOpacity = 55;

    private void SetBase(ref int field, int value, bool portrait = false)
    {
        value = GlobalOpacityPolicy.Clamp(value, portrait);
        if (!populating && field != value) syncGlobalOpacity = false;
        field = value;
    }

    private void SynchronizeOpacity()
    {
        // Assign backing scalars directly, not through editing setters.
        minions = GlobalOpacityPolicy.Clamp(globalOpacity);
        pets = GlobalOpacityPolicy.Clamp(globalOpacity);
        lightPets = GlobalOpacityPolicy.Clamp(globalOpacity);
        ownProjectiles = GlobalOpacityPolicy.Clamp(globalOpacity);
        otherProjectiles = GlobalOpacityPolicy.Clamp(globalOpacity);
        accessoryOrbitals = GlobalOpacityPolicy.Clamp(globalOpacity);
        auraEffects = GlobalOpacityPolicy.Clamp(globalOpacity);
        hostileProjectiles = GlobalOpacityPolicy.Clamp(globalOpacity);
        headAppearance = GlobalOpacityPolicy.Clamp(globalOpacity);
        bodyAppearance = GlobalOpacityPolicy.Clamp(globalOpacity);
        legAppearance = GlobalOpacityPolicy.Clamp(globalOpacity);
        armorSetEffects = GlobalOpacityPolicy.Clamp(globalOpacity);
        equipmentAppearance = GlobalOpacityPolicy.Clamp(globalOpacity);
        wingAppearance = GlobalOpacityPolicy.Clamp(globalOpacity);
        shoeAppearance = GlobalOpacityPolicy.Clamp(globalOpacity);
        weaponAppearance = GlobalOpacityPolicy.Clamp(globalOpacity);
        mountAppearance = GlobalOpacityPolicy.Clamp(globalOpacity);
        grapplingHooks = GlobalOpacityPolicy.Clamp(globalOpacity);
        invisibleMapOpacity = GlobalOpacityPolicy.Clamp(globalOpacity, true);
    }

    [OnDeserializing]
    private void BeginPopulate(StreamingContext _)
    {
        populating = true;
        DrawingMode = (OpacityDrawMode)(-1);
        legacyFinal = legacyAbsolute = null;
    }

    [OnDeserialized]
    private void EndPopulate(StreamingContext _)
    {
        populating = false;
        if (DrawingMode == (OpacityDrawMode)(-1))
            DrawingMode = legacyAbsolute == true ? OpacityDrawMode.Absolute :
                legacyFinal == true ? OpacityDrawMode.FinalRelative : OpacityDrawMode.Normal;
        else if (DrawingMode is not (OpacityDrawMode.Normal or OpacityDrawMode.FinalRelative or OpacityDrawMode.Absolute))
            DrawingMode = OpacityDrawMode.Normal;
        legacyFinal = legacyAbsolute = null;
        // One canonical reconciliation after all native defaults and saved
        // members have been populated, independent of JSON property order.
        if (syncGlobalOpacity) SynchronizeOpacity();
    }

    internal int EffectiveOpacity(int value, bool portrait = false) =>
        GlobalOpacityPolicy.Scale(value, ScaleGlobalOpacity, globalOpacityScale, portrait);

    public override void OnChanged()
    {
        OpacityRuleCache.Invalidate();
        PlayerLayerControl.Invalidate();
        OpacityDiagnostics.SettingsChanged();
        OpacityStatistics.Invalidate();
    }
}

public enum ExtendedDrawMode
{
    FollowDefault,
    Preserve,
    Custom,
    Minions,
    Pets,
    LightPets,
    OwnProjectiles,
    OtherProjectiles,
    AccessoryOrbitals,
    AuraEffects,
    ArmorSetEffects,
    EquipmentAppearance,
    HeadAppearance,
    BodyAppearance,
    LegAppearance,
    WingAppearance,
    ShoeAppearance,
    WeaponAppearance,
    MountAppearance,
    GrapplingHooks
}

public enum PlayerLayerMode
{
    Preserve, Custom, ArmorSet, Accessories, Aura, Orbitals,
    Head, Body, Legs, Wings, Shoes, Weapon, Mount
}

public sealed class PlayerLayerRule
{
    [DefaultValue("")]
    [CustomModConfigItem(typeof(PlayerLayerPicker))]
    public string Layer { get; set; } = "";

    [DefaultValue(PlayerLayerMode.Preserve)]
    public PlayerLayerMode Mode { get; set; } = PlayerLayerMode.Preserve;

    [DefaultValue(100), Range(0, 200), Increment(1)]
    [SliderColor(189, 163, 245)]
    [CustomModConfigItem(typeof(OpacityAdjustmentElement))]
    public int Opacity { get; set; } = 100;

    public override string ToString() => string.IsNullOrEmpty(Layer) ? "-" : Layer;
}

// Append-only identities: existing ordinals are stable across development builds.
public enum ExtendedDrawTarget
{
    None = -1, Ares, Tesla, Inferno, VoidField, ProfanedShield, StardustGuardian, ZenithGuardian, EndogenesisGlow,
    NebulaStar,
    BlunderBoosterAura,
    AmuletEnergy,
    PlaguePulse,
    CosmicViperSummon,
    BlackHawkSummon,
    GodKiller,
    DiamondOfTheDeepProjectile,
    TransformerAura,
    TransformerBlob,
    LiliesOfFinalityAriane,
    LiliesOfFinalityElster
}

public sealed class ExtendedDrawRule
{
    [DefaultValue(ExtendedDrawTarget.None)]
    public ExtendedDrawTarget Target { get; set; } = ExtendedDrawTarget.None;

    [DefaultValue(ExtendedDrawMode.FollowDefault)]
    public ExtendedDrawMode Mode { get; set; } = ExtendedDrawMode.FollowDefault;

    [DefaultValue(100), Range(0, 200), Increment(1)]
    [SliderColor(189, 163, 245)]
    [CustomModConfigItem(typeof(OpacityAdjustmentElement))]
    public int Opacity { get; set; } = 100;

    public override string ToString() => Target.ToString();
}
