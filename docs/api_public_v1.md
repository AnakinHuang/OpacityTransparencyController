# OTC common Statistics and HUD V1

Look up OTC by `ProjectileEffectOpacity`. Call on the game thread. To get a multiplier for one projectile or equipment slot, see the [Opacity API](api_opacity_v1.md). For the state of the 42 display rows, see [Statistics V2](api_statistics_v2.md).

用内部名称 `ProjectileEffectOpacity` 查找 OTC。单个弹幕或装备栏位的倍率请查不透明度接口。统计面板共有 42 项，V2 还会返回每行的状态。

| Call | Result |
| --- | --- |
| GetStatisticsApiVersion | int 1 |
| GetStatisticsRowsV1 | fresh string[][], 42 rows when local active player exists; empty otherwise |
| GetHudApiVersion | int 1 |
| GetHudSurfaceIdsV1 | fresh string[]: Statistics |
| GetHudStateV1, string surfaceId | Unavailable, Hidden, Suspended, Visible; unknown ID null |

## Reading the 42 rows / 读取 42 项统计

Match names and argument counts exactly. The fields are stable Section.Key, localized section, label, formatted value and tooltip. The 42 rows cover 14 mode details, 17 category multipliers, eight saved list counts, two counts of definitions ignored by the cache and one invisible portrait percentage.

All 37 original row IDs remain; five new IDs are Mode.SyncGlobalOpacity, Mode.GlobalOpacity, Mode.ScaleGlobalOpacity, Mode.GlobalOpacityScale and Map.InvisibleMapOpacity. Consumers should enumerate the rows rather than require a fixed historical count. Category percentages include global scaling; the invisible portrait retains its 20-100% range independently of the render master, and is not a claim of actual visibility or final pulse alpha. The tooltip also shows the configured percentage. With the master switch off, valid requests return 100. Force opacity can change supported effects even at 100%. These percentages cannot tell you the final pixel alpha. Mode rows indicate selected path and independent availability, not actual per-draw success. No scans or forced rule cache preparation; N/A for unprepared caches. Rows rebuilt on demand at six ticks, culture/config changes, explicit invalidation; copies isolate consumers. Statistics surface requires recent successful draw in current context. No external mutation or invented StatusBuff visibility. Optional LMC read-only panel. See final_global_audit.md for historical acceptance, and visual_review_global_opacity.md for historical visual review.

## Status Buff / 状态 Buff

The optional SBM panel uses V1 registration with pin enabled, preferred index 3 and panel mode on. Publish the 42 rows when the panel opens, then every six ticks while it remains open. Independent native right-click toggles OTC Statistics. Status visibility itself is not a claimed surface.

No new public map surface or per-cell visibility claim. Other map appearance preferences remain local configuration. The independent statistics row tooltip has no self-source footer; aggregators retain their own optional external-source attribution.

## Statistics V2 / 统计接口 V2
The 42 existing V1 rows and all five opacity domain query methods are retained. See [Statistics V2](api_statistics_v2.md). Typed states describe configuration and observed hook/cache readiness, without claiming final GPU alpha or changing the rendering policy. The V2 contract shipped in the v4.1.1 series.

## v4.3 development candidate / 开发分支

The A.2 candidate adds `Armor.ArmorSetEffects` and `Classification.PlayerLayerRules`, for 44 rows. Existing 42 IDs and V1/V2 schemas are unchanged. The catalog above describes the published stable series; match by ID instead of expecting a fixed count.

A.2 开发版新增套装特效倍率和绘制层规则数量，共 44 项，原有 42 个 ID 与接口格式不变。上方为已发行版本记录；请按 ID 读取，不依赖固定行数。
