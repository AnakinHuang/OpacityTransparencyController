using System.Runtime.Serialization;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.ComponentModel;
using Microsoft.Xna.Framework;
using ProjectileEffectOpacity.Common.UI;
using ProjectileEffectOpacity.Common.Diagnostics;
using ProjectileEffectOpacity.Common.Rendering;
using Terraria.ModLoader.Config;
using Terraria.Localization;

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

    [DefaultValue(true)]
    [BackgroundColor(81, 65, 111, 224)]
    public bool SkipZeroOpacityDraws { get; set; } = true;

    [DefaultValue(true)]
    [BackgroundColor(81, 65, 111, 224)]
    public bool SuppressHiddenParticles { get; set; } = true;

    [DefaultValue(true)]
    [BackgroundColor(81, 65, 111, 224)]
    public bool ProtectCombatCues { get; set; } = true;

    internal int EffectiveHostileOpacity => ProtectCombatCues ? 100 : EffectiveOpacity(HostileProjectiles);

    // Existing rendering and statistics consume effective mode flags.
    internal bool PreferFinalOpacity => DrawingMode is OpacityDrawMode.FinalRelative or OpacityDrawMode.Absolute;
    internal bool ForceAbsoluteOpacity => DrawingMode == OpacityDrawMode.Absolute;
    private bool? legacyFinal, legacyAbsolute;
    [JsonProperty("PreferFinalOpacity", DefaultValueHandling = DefaultValueHandling.Include)]
    private bool? LegacyFinal { set => legacyFinal = value; }
    [JsonProperty("ForceAbsoluteOpacity", DefaultValueHandling = DefaultValueHandling.Include)]
    private bool? LegacyAbsolute { set => legacyAbsolute = value; }

    // Personal visibility is independent of category synchronization and global scaling.
    [Header("MapVisibility")]
    [DefaultValue(false)]
    [BackgroundColor(81, 65, 111, 224)]
    public bool PreferOtcInvisibleSelf { get; set; }

    [DefaultValue(true)]
    [BackgroundColor(81, 65, 111, 224)]
    public bool EnableInvisibleSelf { get; set; } = true;

    [DefaultValue(65), Range(0, 200), Increment(5)]
    [BackgroundColor(81, 65, 111, 224)]
    [SliderColor(189, 163, 245)]
    [CustomModConfigItem(typeof(OpacityAdjustmentElement))]
    public int InvisiblePlayerOpacity { get; set; } = 65;

    [DefaultValue(true)]
    [BackgroundColor(81, 65, 111, 224)]
    public bool ShowInvisibleOutline { get; set; } = true;

    [DefaultValue(true)]
    [BackgroundColor(81, 65, 111, 224)]
    public bool OutlineInvisibleWings { get; set; } = true;

    [DefaultValue(false)]
    [BackgroundColor(81, 65, 111, 224)]
    public bool OutlineInvisibleWeapon { get; set; }

    [DefaultValue(typeof(Color), "189, 163, 245, 255")]
    [BackgroundColor(81, 65, 111, 224)]
    [ColorNoAlpha]
    [CustomModConfigItem(typeof(MapBorderColorElement))]
    public Color InvisibleOutlineColor { get; set; } = new(189, 163, 245);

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
    public int CustomProjectiles { get => customProjectiles; set => SetBase(ref customProjectiles, value); }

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
    public List<ProjectileDefinition> CustomProjectileTypes { get; set; } = new();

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

    // Keep the shared native header identity and icon stable. The visible
    // title no longer refers to a development phase.
    [Header("ExperimentalDrawing")]
    [DefaultValue(true)]
    [BackgroundColor(81, 65, 111, 224)]
    public bool AutoExtendedDrawing { get; set; } = true;

    [BackgroundColor(81, 65, 111, 224)]
    public List<ExtendedDrawRule> ExtendedDrawRules { get; set; } = new();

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
    private int customProjectiles = 100;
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
        customProjectiles = GlobalOpacityPolicy.Clamp(globalOpacity);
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

    // Development-build migration only. Private write-only JSON aliases are
    // never exposed to native config/LMC and never serialized back out.
    private Dictionary<ExtendedDrawTarget, (ExtendedDrawMode? Mode, int? Opacity)> legacyDraw;
    private void RememberLegacy(ExtendedDrawTarget target, ExtendedDrawMode? mode = null, int? opacity = null)
    {
        if (mode == null && opacity == null) return;
        legacyDraw ??= new();
        legacyDraw.TryGetValue(target, out var old);
        legacyDraw[target] = (mode ?? old.Mode, opacity ?? old.Opacity);
    }

    [JsonProperty("AresDrawMode", DefaultValueHandling = DefaultValueHandling.Ignore)]
    private ExtendedDrawMode? LegacyAresMode { set => RememberLegacy(ExtendedDrawTarget.Ares, mode: value); }
    [JsonProperty("AresDrawOpacity", DefaultValueHandling = DefaultValueHandling.Ignore)]
    private int? LegacyAresOpacity { set => RememberLegacy(ExtendedDrawTarget.Ares, opacity: value); }

    [JsonProperty("TeslaDrawMode", DefaultValueHandling = DefaultValueHandling.Ignore)]
    private ExtendedDrawMode? LegacyTeslaMode { set => RememberLegacy(ExtendedDrawTarget.Tesla, mode: value); }
    [JsonProperty("TeslaDrawOpacity", DefaultValueHandling = DefaultValueHandling.Ignore)]
    private int? LegacyTeslaOpacity { set => RememberLegacy(ExtendedDrawTarget.Tesla, opacity: value); }

    [JsonProperty("InfernoDrawMode", DefaultValueHandling = DefaultValueHandling.Ignore)]
    private ExtendedDrawMode? LegacyInfernoMode { set => RememberLegacy(ExtendedDrawTarget.Inferno, mode: value); }
    [JsonProperty("InfernoDrawOpacity", DefaultValueHandling = DefaultValueHandling.Ignore)]
    private int? LegacyInfernoOpacity { set => RememberLegacy(ExtendedDrawTarget.Inferno, opacity: value); }

    [JsonProperty("VoidFieldDrawMode", DefaultValueHandling = DefaultValueHandling.Ignore)]
    private ExtendedDrawMode? LegacyVoidFieldMode { set => RememberLegacy(ExtendedDrawTarget.VoidField, mode: value); }
    [JsonProperty("VoidFieldDrawOpacity", DefaultValueHandling = DefaultValueHandling.Ignore)]
    private int? LegacyVoidFieldOpacity { set => RememberLegacy(ExtendedDrawTarget.VoidField, opacity: value); }

    [JsonProperty("ProfanedShieldDrawMode", DefaultValueHandling = DefaultValueHandling.Ignore)]
    private ExtendedDrawMode? LegacyProfanedShieldMode { set => RememberLegacy(ExtendedDrawTarget.ProfanedShield, mode: value); }
    [JsonProperty("ProfanedShieldDrawOpacity", DefaultValueHandling = DefaultValueHandling.Ignore)]
    private int? LegacyProfanedShieldOpacity { set => RememberLegacy(ExtendedDrawTarget.ProfanedShield, opacity: value); }

    [JsonProperty("StardustGuardianDrawMode", DefaultValueHandling = DefaultValueHandling.Ignore)]
    private ExtendedDrawMode? LegacyStardustGuardianMode { set => RememberLegacy(ExtendedDrawTarget.StardustGuardian, mode: value); }
    [JsonProperty("StardustGuardianDrawOpacity", DefaultValueHandling = DefaultValueHandling.Ignore)]
    private int? LegacyStardustGuardianOpacity { set => RememberLegacy(ExtendedDrawTarget.StardustGuardian, opacity: value); }

    [JsonProperty("ZenithGuardianDrawMode", DefaultValueHandling = DefaultValueHandling.Ignore)]
    private ExtendedDrawMode? LegacyZenithGuardianMode { set => RememberLegacy(ExtendedDrawTarget.ZenithGuardian, mode: value); }
    [JsonProperty("ZenithGuardianDrawOpacity", DefaultValueHandling = DefaultValueHandling.Ignore)]
    private int? LegacyZenithGuardianOpacity { set => RememberLegacy(ExtendedDrawTarget.ZenithGuardian, opacity: value); }

    [JsonProperty("EndogenesisGlowDrawMode", DefaultValueHandling = DefaultValueHandling.Ignore)]
    private ExtendedDrawMode? LegacyEndogenesisGlowMode { set => RememberLegacy(ExtendedDrawTarget.EndogenesisGlow, mode: value); }
    [JsonProperty("EndogenesisGlowDrawOpacity", DefaultValueHandling = DefaultValueHandling.Ignore)]
    private int? LegacyEndogenesisGlowOpacity { set => RememberLegacy(ExtendedDrawTarget.EndogenesisGlow, opacity: value); }

    private void MigrateLegacyDrawing()
    {
        // Auto-off previously ignored legacy scalars. Do not activate those
        // dormant settings as explicit rules. Test-only isolation settings
        // are intentionally retired and are not copied into player rules.
        ExtendedDrawRules ??= new();
        if (AutoExtendedDrawing && legacyDraw != null)
        {
            List<ExtendedDrawRule> migrated = null;
            foreach (var target in new[] { ExtendedDrawTarget.Ares, ExtendedDrawTarget.Tesla, ExtendedDrawTarget.Inferno, ExtendedDrawTarget.VoidField, ExtendedDrawTarget.ProfanedShield, ExtendedDrawTarget.StardustGuardian, ExtendedDrawTarget.ZenithGuardian, ExtendedDrawTarget.EndogenesisGlow })
            {
                if (!legacyDraw.TryGetValue(target, out var old) ||
                    old.Mode == null || old.Mode == ExtendedDrawMode.FollowDefault) continue;
                // Any valid existing manual rule was authoritative already.
                bool explicitRule = ExtendedDrawRules.Exists(r => r != null &&
                    r.Target == target && System.Enum.IsDefined(r.Mode));
                if (explicitRule) continue;
                var mode = System.Enum.IsDefined(old.Mode.Value) ? old.Mode.Value : ExtendedDrawMode.Preserve;
                migrated ??= new(ExtendedDrawRules);
                migrated.Add(new ExtendedDrawRule { Target = target, Mode = mode,
                    Opacity = GlobalOpacityPolicy.Clamp(old.Opacity ?? 100) });
            }
            // Never append into a potentially shared pending config list.
            if (migrated != null) ExtendedDrawRules = migrated;
        }
        legacyDraw = null;
    }

    [OnDeserializing]
    private void BeginPopulate(StreamingContext _)
    {
        populating = true;
        DrawingMode = (OpacityDrawMode)(-1);
        legacyFinal = legacyAbsolute = null;
        legacyDraw = null;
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
        MigrateLegacyDrawing();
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
    [CustomModConfigItem(typeof(RuleChoiceElement))]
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
    LiliesOfFinalityElster,
    ProfanedGuardians,
    AresBody,
    ProfanedArtifact,
    ForbiddenSign,
    ZenithShield,
    GemTechGems,
    ZenithDragon,
    EndogenesisAttacks,
    TheBee
}

public sealed class ExtendedDrawRule
{
    [DefaultValue(ExtendedDrawTarget.None)]
    [CustomModConfigItem(typeof(RuleChoiceElement))]
    public ExtendedDrawTarget Target { get; set; } = ExtendedDrawTarget.None;

    [DefaultValue(ExtendedDrawMode.FollowDefault)]
    [CustomModConfigItem(typeof(RuleChoiceElement))]
    public ExtendedDrawMode Mode { get; set; } = ExtendedDrawMode.FollowDefault;

    [DefaultValue(100), Range(0, 200), Increment(1)]
    [SliderColor(189, 163, 245)]
    [CustomModConfigItem(typeof(OpacityAdjustmentElement))]
    public int Opacity { get; set; } = 100;

    // Use the same localized name as the native target selector.
    public override string ToString() => System.Enum.IsDefined(Target)
        ? Language.GetTextValue("Mods.ProjectileEffectOpacity.Configs.ExtendedDrawTarget." + Target + ".Label")
        : "-";
}
