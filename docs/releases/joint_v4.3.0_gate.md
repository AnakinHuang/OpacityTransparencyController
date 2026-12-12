# OTC & SBM v4.3.0 joint release gate / 联合发行门禁

## Accepted evidence / 已有验收

- OTC E.0-r1 compatibility: 26/26 after the Ares retest; E.1-E.3: 233/233 tests, 18/18 manual checks, real HJSON parsing and Build + Reload accepted by author. Author's normalized HJSON commit b80c3ec is retained.
- SBM base status shortcut: 16/16 accepted by author at f37f56a. Subsequent tooltip change abda928 is NOT covered by that result: final visual acceptance was submitted 0/4 and remains pending.
- Release preparation commits fed45a7 (OTC) and 6ba4d7d (SBM) update build metadata and docs only, not runtime C#.

## Focused source review / 定向源码审查

- OTC registry: 20 fixed identities, explicit manual rules before auto adaptation, protection before either, one effective scaling call. Existing draw hooks own/dispose their IL hooks; diagnostic samples reset on world/load/unload. No global SpriteBatch hook added. The list lookup is linear in saved manual rules; no measured frame-time or allocation claim, no speculative cache refactor.
- SBM: the status shortcut reuses the existing local HUD setting and native save path. No forced reattachment or retry logic. Core HUD and whitelist are unchanged; own status uses the existing approved small icon.
- Shared compatibility and artwork files are unchanged; OTC adds a version-specific supported-effects page. Keep the 85-entry SBM whitelist unchanged.

## E.4-r1 final hardening / 最终代码修正

- R1: explicit layer rules also check excluded native equipment at known attachment anchors, independent of ordinary capture eligibility.
- R2: independent exception guards for map hooks, scheduler removal, target event detachment and graphics disposal; main-thread graphics ownership and reviewed assembly gate retained.
- R3: public projectile multiplier categories include special appearance/armor categories; native hook/holdout zero gates remain separate, guardian zero fallback retained.
- R4-R8 deferred by author. New tests and final runtime acceptance remain pending; no new rendering targets, networking or dependency.

## Pending final gates / 待验收

Run the two current release checkers, all relevant policy tests, actual HJSON parse, rebuild both v4.3.0 packages, confirm the last SBM tooltip and native/HUD toggle, inspect normalized localization changes and package versions. Preserve all original icons. For SBM verify matching version on host/client or dedicated server; OTC remains client-only. No new profiler or dedicated-server evidence is claimed for this candidate.

The collection description candidate in this folder is for the collection listing, not an MSL runtime update. MSL/LMC/EVS remain v4.2.1. Do not publish tags, releases, Workshop updates or collection text before final approval. The historical SBM v4.1.0 joint runner is not a v4.3.0 publishing tool.
