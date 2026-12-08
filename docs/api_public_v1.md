# OTC common Statistics and HUD V1 — Phase VI candidate

Native mod name ProjectileEffectOpacity; call on game thread. Existing Opacity V1 remains documented in api_opacity_v1.md.

| Call | Result |
| --- | --- |
| GetStatisticsApiVersion | int 1 |
| GetStatisticsRowsV1 | fresh string[][], 37 rows when local active player exists; empty otherwise |
| GetHudApiVersion | int 1 |
| GetHudSurfaceIdsV1 | fresh string[]: Statistics |
| GetHudStateV1, string surfaceId | Unavailable, Hidden, Suspended, Visible; unknown ID null |

Exact arity and names. Five columns: stable Section.Key, localized section, label, formatted value, tooltip. Ten mode rows, 17 effective category requests, eight saved list counts, two existing cache ignored-definition counts. Configured percentages also in multiplier tooltip. Disabled requests neutral 100; absolute mode can alter recognized draws even at 100; no per-pixel or final alpha claim. Mode rows indicate selected path and independent availability, not actual per-draw success. No scans or forced rule cache preparation; N/A for unprepared caches. Rows rebuilt on demand at six ticks, culture/config changes, explicit invalidation; copies isolate consumers. Statistics surface requires recent successful draw in current context. No external mutation or invented StatusBuff visibility. Optional LMC read-only panel. Historical Phase VI candidate statement; see final_global_audit.md for accepted core and current joint verification debt.

Status Buff consumer: optional SBM legacy Panel Mode V1, pin true/index 3/panel true. 37 rows only while actual panel open, first and six-tick publication, no new API semantics. Independent native right-click toggles OTC Statistics. Status visibility itself is not a claimed surface.

VI-D2: independent invisible/visible-self map portrait preferences are ordinary local configuration, not added to the already accepted 37-row Statistics V1 contract. No new public map surface or per-cell visibility claim. Consider map facts in final joint API V2.
