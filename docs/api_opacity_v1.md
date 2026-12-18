# OTC Opacity API v1

The Workshop name is Opacity & Transparency Controller. The repository is `OpacityTransparencyController`. Use `ProjectileEffectOpacity` for tModLoader lookup. This optional client-side API returns a requested percentage for effects you draw yourself. Call it on the game thread after content setup. Apply it once, and skip draws OTC already handles.

用内部名称 `ProjectileEffectOpacity` 查找模组。接口返回请求倍率，实际透明度还会受到混合方式和着色器影响。只给自己绘制且 OTC 尚未处理的特效应用一次倍率。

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
| GetProjectileOpacityV1, active Projectile | object[] { category string, int percent }; requested multiplier category and exclusions, not native projectile identity or final rendered alpha |
| GetEquipmentSlotOpacityV1, string EquipType name, int slot | int percent, including shared slot exclusions |
| GetWeaponOpacityV1, int damaging item type | int percent, including item exclusion |
| GetMountOpacityV1, int registered mount type | int percent, including shared mount-type exclusion |

Category identifiers: Minions, Pets, LightPets, OwnProjectiles, OtherProjectiles, AccessoryOrbitals, AuraEffects, CustomProjectiles, HostileProjectiles, HeadAppearance, BodyAppearance, LegAppearance, EquipmentAppearance, WingAppearance, ShoeAppearance, WeaponAppearance, MountAppearance, GrapplingHooks, ArmorSetEffects. Exact case, nonlocalized. Disabled master switch returns neutral 100 for valid requests. Invalid argument shapes, unknown categories and out-of-range equipment slot/mount IDs return null. Slot bounds are validated against native texture-array lengths; a valid index is not proof that an asset has loaded or that an independent draw belongs to it. Dedicated server data queries return null. No guarantee of overriding other mods or shaders. Queries may lazily resolve rule caches but do not emit debug samples or change settings. No mandatory dependency, registration, callbacks, or packets. Native Mod.Call follows the tML ExampleMod/Boss Checklist integration pattern.

All five percentage-query paths include the current global scaling policy: synchronization writes saved bases; scaling multiplies the base, rounds half up and clamps to 0-200, without modifying it. Disabled master and applicable entity exclusions remain neutral 100. A category query still does not include entity-specific exclusions. This is the effective requested percentage, not the saved unscaled value. No new V1 signatures or negotiation requirements.

The experimental Force opacity drawing mode (`DrawingMode = Absolute`) changes OTC's own recognized final draw paths only. The legacy boolean fields migrate to a single mode; the public percentage query contract is unchanged. / 强制透明度模式只影响 OTC 自身识别的绘制路径，旧布尔设置迁移为单一模式，公开百分比查询接口不变。 API v1 still returns requested percentages, not GPU alpha or a promise of absolute replacement. Consumers using their own drawing code remain responsible for its blend/shader behavior. At 100% force mode may change identified draw colors; ordinary relative mode remains neutral. Exclusions still return 100; do not use that result as an instruction to override another renderer's alpha.

## v4.3.0 additions / 本版新增

`GetCategoryOpacityV1` additionally accepts `ArmorSetEffects`. This reports the requested effective category multiplier, not final opacity of any specific layer. Existing queries are unchanged.

v4.3.0 增加 `ArmorSetEffects` 分类查询，返回套装特效有效倍率，不代表某一绘制层最终画面透明度。原有接口不变。

For matched special drawing targets, `GetProjectileOpacityV1` reports the selected multiplier category (including `ArmorSetEffects` and appearance categories); a custom percentage retains the target's reviewed default category. Preserve and exclusions report `Excluded`; disabled or unclassified requests report `Unclassified`. The category string does not establish native projectile identity. In particular, following the grappling-hook or weapon multiplier does not make a summon a native hook or holdout. The returned percentage and V1 signature are unchanged.

已匹配的特殊绘制目标返回实际跟随的倍率分类；独立倍率保留该目标的默认分类。保留原样及排除返回 `Excluded`，未启用或未分类返回 `Unclassified`。分类不代表弹幕的真实类型，例如召唤物跟随钩爪倍率并不会成为钩爪。返回倍率和 V1 接口格式不变。

## v5.0.0 / 自定义弹幕

`CustomProjectiles` applies to types in `CustomProjectileTypes`, including pets and minions. Exclusions, hostile projectiles and active special drawing rules take precedence. The other categories keep their existing priority.

自定义弹幕列表支持宠物和召唤物。排除名单、敌方弹幕和生效的特殊绘制规则优先，其余分类的相对顺序不变。
