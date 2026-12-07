# OTC v4 — Phase VI-A baseline and scope

2026-12-08. Anakin's QoL Collection v4.1.1 Stable, dev/v3.0.1. Keep native identity ProjectileEffectOpacity, existing repo, Workshop and serialization names. Phase V complete: SBM accepted native action 0949a00fbc5c3160ae9ed98be97f3ec132826773, MSL accepted f2653db9167d5b32bd76cba77678c8c03d147517, LMC accepted 72715dbbc0f9bd1156b888e11412e37c534b8121 with final maintainer-directed source-only refinement 8991bb4f9bb672506eea6a89f218400930d33b0a awaiting final joint test. DS 0c969a99ac092c48e592fa7d671e45a4fb9dd9b8. Current OTC baseline 7d336b9c2a9686cf3c24022f8cadb1cf9e3ad79f (docs/DS only from db81605). 9 authored C# files, 57016 bytes; all nine read for baseline structure and selected contracts, not yet final semantic review.

## VI-A — baseline

- 17 independent 0–200% controls, default 100, step 1: eight projectile categories, head/body/leg, accessories/wings/shoes, weapon/mount/grappling hooks. Four manual projectile classification lists and four exclusions. Existing config OnChanged invalidates rule cache and diagnostic summary. Preserve original classification precedence, neutral behavior, attached-layer provenance, exclusions and native preview.
- Existing domain Opacity V1 query contract (category, active projectile, equipment slot, damaging weapon type, mount type). Exact argument/case validation, neutral 100 disabled, read-only requested multiplier not measured final alpha, valid equipment slot not proof of loaded asset. Keep V1 compatibility and no independent rendering double-application.
- Existing optional layer/final player/final projectile detours, native relative fallback, existing native picker draw hook. Preserve draw-list indexes, shader/texture ambiguity protection and disposal. Experimental ForceAbsoluteOpacity stays default off and retains explicit limitations; no new global graphics interception, no gameplay/network effects.
- Existing Debug Mode observes selected actual projectile/equipment draws with throttled report, cache and lifecycle cleanup. Do not turn diagnostics on merely for statistics or continuously scan projectiles/equipment. No new production profile claim.
- LMC generic scalar editing remains available; complex definition lists native-only. Preserve exact original icon assets, existing package metadata and historical docs until final release.

## VI-B — proposed common statistics and HUD

Design a compact stable read-only catalog from existing config and verified cache/hook facts: 17 configured/effective multipliers with clear disabled neutrality, master/attached/final/absolute mode and real hook availability, rule counts and unresolved counts only when genuinely prepared, diagnostic scope. Distinguish requested values from final rendered alpha; ForceAbsoluteOpacity at 100 not neutral; excluded/unidentified draws are not forced. No invented GPU/pixel measurement, no per-frame world scan, new draw hook or extra foreign query. Lock exact row definitions before implementation. Consider MSL-style independent Statistics HUD (reuse series UI pattern, no extra editable clone) and optional LMC read-only registration where useful; final interaction design subject to maintainer preference. Public Statistics/HUD V1 exact arity and truthful real committed surface states only; retain domain API and no UI mutation calls. Existing debug output not a new required logging loop.

## VI-C — proposed Status Buff

Adopt exact native 30x30 small icon, local default on, 180/60/30 lifecycle, last slot allowed, no forced insertion or removal of others, inherited native drawing, guarded RightClick and independent fallback. SBM index 3. Default proposal Panel Mode for read-only statistics (MSL pattern); if maintainer prefers own existing/independent UI action, use accepted generic Native Action mode instead, not a new API or SBM change. Only Panel Mode publishes rows on actual open demand. No hard dependency, new packet or draw hook. Preserve original OTC rendering independently of status setting.

## VI-D/E — validation and freeze

Combine targeted policy tests, checkers, actual tML build/Strict HJSON, bilingual display, native/SBM action and fallback, existing 17 categories/0/100/200, neutral/exclusion/absolute mode, attached layers and Calamity wing/weapon/mount cases, standalone and LMC, world lifecycle. Do not claim historical feature tests newly run. Full source/compatibility/performance audit and freeze. Carry pending LMC final navigation refinement into final joint gate (39 LMC policy, current Strict HJSON, build and risk/pin/reset); no separate LMC acceptance per maintainer. Then SBM own provider and four-provider joint integration, all four Public API V2 in final cross-review, dedicated server and full joint release tests/assets. No release/tag/publication now.

VI-A baseline and proposed scope only, no OTC runtime edits.
