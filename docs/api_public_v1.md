# OTC common Statistics and HUD V1

Current released contract (v4.1.1 series, retained for v4.1.3). See [Core Freeze evidence](https://github.com/AnakinHuang/SummonBuffManager/blob/5c032bc99497c95d462da96e9368b3db2d48c607/docs/core_freeze_v4.1.0_20261210.md) and [current release notes](../RELEASE_NOTES.md) for version-specific validation and publication status. Historical development stages below describe the evolution of this contract, not new changes.

Native mod name ProjectileEffectOpacity; call on game thread. Existing Opacity V1 remains documented in api_opacity_v1.md.

| Call | Result |
| --- | --- |
| GetStatisticsApiVersion | int 1 |
| GetStatisticsRowsV1 | fresh string[][], 42 rows when local active player exists; empty otherwise |
| GetHudApiVersion | int 1 |
| GetHudSurfaceIdsV1 | fresh string[]: Statistics |
| GetHudStateV1, string surfaceId | Unavailable, Hidden, Suspended, Visible; unknown ID null |

Exact arity and names. Five columns: stable Section.Key, localized section, label, formatted value, tooltip. Fourteen mode rows, 17 effective category requests, eight saved list counts, two existing cache ignored-definition counts and one invisible-portrait requested percentage. All 37 original row IDs remain; five new IDs are Mode.SyncGlobalOpacity, Mode.GlobalOpacity, Mode.ScaleGlobalOpacity, Mode.GlobalOpacityScale and Map.InvisibleMapOpacity. Consumers should enumerate the rows rather than require a fixed historical count. Category percentages include global scaling; the invisible portrait retains its 20-100% range independently of the render master, and is not a claim of actual visibility or final pulse alpha. Configured percentages also in multiplier tooltip. Disabled requests neutral 100; absolute mode can alter recognized draws even at 100; no per-pixel or final alpha claim. Mode rows indicate selected path and independent availability, not actual per-draw success. No scans or forced rule cache preparation; N/A for unprepared caches. Rows rebuilt on demand at six ticks, culture/config changes, explicit invalidation; copies isolate consumers. Statistics surface requires recent successful draw in current context. No external mutation or invented StatusBuff visibility. Optional LMC read-only panel. See final_global_audit.md for historical acceptance, and visual_review_global_opacity.md for historical visual review.

Status Buff consumer: optional SBM legacy Panel Mode V1, pin true/index 3/panel true. 42 rows only while actual panel open, first and six-tick publication, no new API semantics. Independent native right-click toggles OTC Statistics. Status visibility itself is not a claimed surface.

No new public map surface or per-cell visibility claim. Other map appearance preferences remain local configuration. The independent statistics row tooltip has no self-source footer; aggregators retain their own optional external-source attribution.

## Joint II
The 42 existing V1 rows and all five opacity domain query methods are retained. See [Statistics V2](api_statistics_v2.md). Typed states describe configuration and observed hook/cache readiness, without claiming final GPU alpha or changing the rendering policy. The V2 contract shipped in the v4.1.1 series.
