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

## Combat cues / 战斗提示

With `ProtectCombatCues` enabled, `HostileProjectiles` reports 100 regardless of its stored value. Other protected or ambiguous projectiles use `Excluded` at 100. This preserves native fades in all modes. A request of 0 is an opacity decision, never a guarantee that a particular particle producer is supported. The V1 return shapes and the 46 HUD row IDs are unchanged.

开启「保护战斗提示」后，`HostileProjectiles` 返回 100，保留滑条设置。其他受保护或归属不明确的弹幕返回 `Excluded` 和 100，在各绘制模式下保留原始渐变。请求倍率 0 只表示不透明度，具体粒子能否跳过取决于生成点适配。V1 返回结构和 46 项统计的标识保持不变。

## v5.0.0 / 自定义弹幕

`CustomProjectiles` applies to types in `CustomProjectileTypes`, including pets and minions. Exclusions, hostile projectiles and active special drawing rules take precedence. The other categories keep their existing priority.

自定义弹幕列表支持宠物和召唤物。排除名单、敌方弹幕和生效的特殊绘制规则优先，其余分类的相对顺序不变。

## Cached render callbacks in OTC 5.1 / 缓存绘制接口

During client content setup, call `GetRenderOpacityV1` once. Older versions may return null. Release all references on unload. The returned value is a tuple of delegates, in order.

| Type | Purpose |
| --- | --- |
| `Func<int>` | Effective armor set percentage |
| `Func<EquipType, int, int>` | Equipment type and registered slot to effective percentage, with exclusions |
| `Func<Projectile, int>` | Current shot to effective percentage, including protection, overrides and exclusions |
| `Action<Player, List<DrawData>, int, EquipType?>` | Identify an existing replacement entry in TransformDrawData by index and final texture. Pass Head, Body or Legs, or null for a held weapon. OTC owns the tint for that entry. |
| `Func<string, bool>` | Check for a configured player layer override by full layer name. Let OTC own the tint when one applies. |

Project Zenith registers its whip predicate through `RegisterApparitionWhipV1`. Only whips issued by the Apparition use the minion setting. An ordinary whip can share the same vanilla ID.

只在客户端内容加载时获取一次回调，卸载时清空引用。前三项读取实时百分比，已计入全局倍率。第四项只标记换过图集的绘制项，由 OTC 统一处理。第五项用于识别手动图层规则。自绘效果只应用一次倍率，原生绘制和已标记的装备交给 OTC 处理。接口不会改写设置，也无需向服务端发包。
