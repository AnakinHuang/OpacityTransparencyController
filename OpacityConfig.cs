using System.Collections.Generic;
using System.ComponentModel;
using ProjectileEffectOpacity.Common.Diagnostics;
using ProjectileEffectOpacity.Common.Rendering;
using Terraria.ModLoader.Config;

namespace ProjectileEffectOpacity;

public sealed class OpacityConfig : ModConfig
{
    public override ConfigScope Mode => ConfigScope.ClientSide;

    [DefaultValue(true)]
    public bool Enabled { get; set; } = true;

    [DefaultValue(false)]
    public bool DebugMode { get; set; }

    [DefaultValue(100), Range(0, 200), Increment(1), Slider]
    public int Minions { get; set; } = 100;

    [DefaultValue(100), Range(0, 200), Increment(1), Slider]
    public int Pets { get; set; } = 100;

    [DefaultValue(100), Range(0, 200), Increment(1), Slider]
    public int LightPets { get; set; } = 100;

    [DefaultValue(100), Range(0, 200), Increment(1), Slider]
    public int OwnProjectiles { get; set; } = 100;

    [DefaultValue(100), Range(0, 200), Increment(1), Slider]
    public int OtherProjectiles { get; set; } = 100;

    [DefaultValue(100), Range(0, 200), Increment(1), Slider]
    public int AccessoryOrbitals { get; set; } = 100;

    [DefaultValue(100), Range(0, 200), Increment(1), Slider]
    public int AuraEffects { get; set; } = 100;

    [DefaultValue(100), Range(0, 200), Increment(1), Slider]
    public int HostileProjectiles { get; set; } = 100;

    [DefaultValue(100), Range(0, 200), Increment(1), Slider]
    public int EquipmentAppearance { get; set; } = 100;

    public List<ItemDefinition> ExcludedEquipment { get; set; } = new();

    public List<ProjectileDefinition> OrbitalTypes { get; set; } = new();

    public List<ProjectileDefinition> AuraTypes { get; set; } = new();

    public List<ProjectileDefinition> ExcludedTypes { get; set; } = new();

    public override void OnChanged()
    {
        OpacityRuleCache.Invalidate();
        OpacityDiagnostics.SettingsChanged();
    }
}
