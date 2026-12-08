# OTC VI-E — Final global audit and scoped core freeze

2026-12-08. Anakin's QoL Collection, dev/v3.0.1. This is an individual core/source freeze, not a new target-build, joint integration or publication acceptance.

## Frozen source and provenance

| Repository | Reviewed source HEAD | Checker blob |
| --- | --- | --- |
| SummonBuffManager | 6f096cc0affdbae810b43cae1b668c7b12f56fdc | ae27497395bd635ee50ae0a61acafd16112e5c43 |
| MovementSpeedLimiter | 56a58999bccc4547a660296d1e1cb7a076d7465d | ab1682caa79b7da08dd0d63557e67d7d7fde7a6c |
| LiveModConfig | 23e63a0b9df4096c2a0767c89779b8a56bb953e6 | 5eeb271b29bf77108828e15daae5f8119721f82c |
| OpacityTransparencyController | d439902b2cbcc408a030a82aac186fea0e7cf030 | e014acdc59428c1b7de10058bac012d0612eaca7 |

All four actual branch heads and DS blobs verified. Shared DS cb56f90391bb53d6355fdde5333693bc04f42e16. OTC accepted r2c runtime candidate 1b29161c8bb529fb56a45a2c715ef70025e4caf7, maintainer 40/40. Comparison to r2f: three commits, nine files, no changes to map capture, projectile/equipment rendering, statistics data source/window, status lifecycle or public Call implementation. The three modified C# files are configuration ordering, diagnostics and native hover presentation. Maintain those distinctions rather than retroactively attaching r2c runtime evidence to r2f.

## Functional and source contract review

| Surface | Final contract and source boundary |
| --- | --- |
| Identity | ProjectileEffectOpacity internal name, Client side, version 3.0.0 unchanged; public bilingual title and repository name preserved. No new dependency or packet. |
| Relative opacity | 17 settings, default 100, 0–200 step 1. Exclusion before protected automatic categories and manual/source heuristics. Native neutral fallback, relative draw color only. |
| Equipment | Independent armor/accessory/wings/shoes/weapon/mount/hook controls; cache definitions, preserve ambiguous/shared textures, attached-layer attribution; finally clear draw-local tracking. |
| Experimental final/absolute paths | Default off; independent optional attached/player/projectile hooks, available flags and native relative fallback. No final GPU alpha guarantee; absolute mode can change recognized color at 100. |
| Map | Exact reviewed MVID 8805824b-0d0b-4ae4-a8c3-1512ad3fe91c with token/anchor checks, four hooks, local living non-ghost self only. Both overrides default off, invisible 55% (20–100), outline on, pulse off, opaque independent RGB #BDA3F5/#FFFFFF. Two lazy 84x84 render targets, native head geometry, isolated capture, separate outline mask, native fallback on failure, no actual invisibility writes. |
| Statistics V1 | 37 stable five-string rows: 10 mode, 17 categories, 8 definition counts, 2 ignored-cache counts. Six-tick on-demand cache and defensive copies, no forced classification scan in statistics. Unknown cache is unavailable, not zero. |
| HUD | Independent Statistics window, unbound toggle/print, local layout, truthful recent committed draw state. No StatusBuff visibility or map surface claim. Optional LMC registration, no mandatory dependency. |
| Status Buff | Native 30px icon and local default-on toggle, 180/60/30 lifetime and last free slot allowed, native remove/refresh only; optional SBM Panel Mode index 3, publication only while open at six ticks; standalone guarded right-click. |
| Configuration and hover | 38 OTC public settings, 11 sections; series 128 settings/39 headers across 8 pages (r2f inventory). Localized titles, no duplicate stats subtitle/self footer; reviewed series tooltip marker and SBM-owned attribution; no new V1 schema. |
| Debug | Default off; bounded configuration/first sample reports, 120 tick interval, existing chat and added file output. No render path or settings authority change. |

Review in this phase re-opened the public Call, projectile classifier, appearance hooks, map renderer and policy, status lifetime, statistics and optional LMC registration, config declaration, diagnostics and UI/lifecycle paths. Scope is source/contract review with selected method inspection and accepted historical review; not a new exhaustive line-by-line proof of every UI helper, shader or foreign mod. Existing root icons present for OTC, MSL and LMC; SBM root release icons remain a separate asset task. No new assets or source edits in VI-E.

## Evidence reconciliation

- VI-D1 maintainer 27/28 functional gate; historical Strict initially open. r2a later closed its own evidence gate 8/8, including raw Strict HJSON 8/8 and actual target native-map IL; supplemental r2b native probe 10/10. See development_v4.md for exact hashes and target identity. Historical r2a Strict is not the current r2f Strict result.
- r2c maintainer 40/40 including four builds and native portrait/independent RGB/visible override. No independent r2c raw archive in current evidence set; rely on recorded maintainer result.
- Reopened actual r2e Sync ZIP run_20261208_121848_973170_124512_802402.zip: archive CRC check succeeds, SHA256 7e0781608398680a2b4c2ffd171f4236c825d46763943ee720a6c893bb24db2b. sync_report.json SHA256 82145f689f4ba5d6ce6b1ff59f14b83adb7d339acfdd77aece8ff5a9d8875934; timestamp 12:19:34 +08:00; all listed subprocess exits 0, 4/4 checkers, 48 normalizer, 483 SBM Native HUD, 47 MSL, 39 LMC, 71 OTC = 688/688. Config and debug contract reports are lexical checks. Export at 12:45:12 +08:00 blocked by running tML; no final post-build logs/HJSON captured. Earlier 12:41 export also blocked. No fabricated independent debug/Strict pass.
- Maintainer waived a separate r2f manual round and authorized proceeding. Prior accepted core paths remain accepted; new presentation changes are source-reviewed and deferred to the joint target build/regression. No new executable test run in VI-E: local environment lacks .NET/tML and repository checkout via direct network is unavailable; GitHub connector source/diff verification succeeded. New r2f checker execution remains pending.

## Disposition and residual risk

Freeze OTC core and r2f source candidate for further development, subject to the explicitly recorded joint verification debt below. No functional additions in VI-E. The freeze does not certify all current assemblies, all localization bytes, every third-party mod or future tML build. The native portrait intentionally fails closed on an unreviewed assembly, and exact runtime/GPU behavior is not portable by assertion. Existing loader retention warnings and external errors are not evidence of a clean log or proof of a leak. No newly measured performance figures; bounded source paths and earlier accepted behavior are the basis, not zero-overhead claims. No standalone runtime round required by the maintainer.

## Handoff and required joint gate

1. New equipment-focused fifth mod design may start against current DS. Vanity per-slot visibility, restoration of functional appearance and functional vanity effects belong to that separate project, not OTC. No repo creation or name choice authorized by this audit.
2. SBM own native status provider and simultaneous provider capacity/order, full slots and fallback remain open. Existing three native provider registrations are not proof of four/five-provider coexistence.
3. At joint gate run actual current pinned checkers and all applicable suites, Build + Reload, targeted r2f tooltip/owner-switch/launcher regression and r2e debug off/on evidence. Explicitly check old or unknown status provider generic fallback, unique active slot, correct Panel/Native Action hints, no self-source duplication, bilingual titles, optional footer toggle and warning retention. Reconcile target HJSON using semantic review; complete comparator not integrated; final raw idempotence on reviewed candidate remains mandatory. Obtain evidence after exiting tML.
4. Validate standalone/optional dependency matrix, host/guest/reconnect, relevant Both-side dedicated-server smoke, real target map compatibility and reload/resource lifecycle. Document unsupported cases and evidence gaps; do not reuse stale assembly or log markers as proof.
5. Review public API V2 jointly (preserve V1 negotiation and schemas), release assets and metadata, final DS consolidation, README/Workshop/collection, then explicit maintainer release acceptance. No version bump, tag, release, merge or publication authorization here.

Previous phase records remain historical; this audit supersedes their pending-status wording only where the later evidence supports it.
