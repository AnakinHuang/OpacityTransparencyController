# OTC Opacity API v1

The public name is Opacity & Transparency Controller and the GitHub repository is `OpacityTransparencyController`; the stable native lookup remains `ProjectileEffectOpacity`. Optional client-side read-only integration via native Mod.Call for independent custom rendering that OTC cannot identify automatically. Call on the game thread after content setup. Apply the returned percentage once; do not multiply draws already processed by OTC.

```csharp
if (ModLoader.TryGetMod("ProjectileEffectOpacity", out Mod otc) &&
    otc.Call("GetOpacityApiVersion") is int version && version == 1 &&
    otc.Call("GetEquipmentSlotOpacityV1", "Wings", player.wings) is int percent)
{
    // Only for your independent, otherwise unhandled custom draw.
    drawColor *= percent / 100f;
}
```

| Call | Result |
|---|---|
| GetOpacityApiVersion | int 1 |
| GetCategoryOpacityV1, string config field | int 0-200; category only, no per-entity exclusions |
| GetProjectileOpacityV1, active Projectile | object[] { category string, int percent }; actual classification and exclusions, not final rendered alpha |
| GetEquipmentSlotOpacityV1, string EquipType name, int slot | int percent, including shared slot exclusions |
| GetWeaponOpacityV1, int damaging item type | int percent, including item exclusion |
| GetMountOpacityV1, int registered mount type | int percent, including shared mount-type exclusion |

Category identifiers: Minions, Pets, LightPets, OwnProjectiles, OtherProjectiles, AccessoryOrbitals, AuraEffects, HostileProjectiles, HeadAppearance, BodyAppearance, LegAppearance, EquipmentAppearance, WingAppearance, ShoeAppearance, WeaponAppearance, MountAppearance, GrapplingHooks. Exact case, nonlocalized. Disabled master switch returns neutral 100 for valid requests. Invalid argument shapes, unknown categories and out-of-range equipment slot/mount IDs return null. Slot bounds are validated against native texture-array lengths; a valid index is not proof that an asset has loaded or that an independent draw belongs to it. Dedicated server data queries return null. No guarantee of overriding other mods or shaders. Queries may lazily resolve rule caches but do not emit debug samples or change settings. No mandatory dependency, registration, callbacks, or packets. Native Mod.Call follows the tML ExampleMod/Boss Checklist integration pattern.

All five percentage-query paths include the current global scaling policy: synchronization writes saved bases; scaling multiplies the base, rounds half up and clamps to 0-200, without modifying it. Disabled master and applicable entity exclusions remain neutral 100. A category query still does not include entity-specific exclusions. This is the effective requested percentage, not the saved unscaled value. No new V1 signatures or negotiation requirements.

The experimental Force opacity drawing mode (`DrawingMode = Absolute`) changes OTC's own recognized final draw paths only. The legacy boolean fields migrate to a single mode; the public percentage query contract is unchanged. / 强制透明度模式只影响 OTC 自身识别的绘制路径，旧布尔设置迁移为单一模式，公开百分比查询接口不变。 API v1 still returns requested percentages, not GPU alpha or a promise of absolute replacement. Consumers using their own drawing code remain responsible for its blend/shader behavior. At 100% force mode may change identified draw colors; ordinary relative mode remains neutral. Exclusions still return 100; do not use that result as an instruction to override another renderer's alpha.
