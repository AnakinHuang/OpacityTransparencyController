# OTC & SBM v4.3.0 joint release gate / 联合发行门禁

> Current candidate coordination record. Documentation and community writing review are complete; see the local validation round below for executed evidence and remaining gates.  
> 当前候选版本联合进度。文档内容与社区文案审查已完成；实际验证结果及待完成项目见下方本地联合验证记录。

## Current candidate status / 当前候选状态 (2026-12-13)

- **OTC E.4-r1:** R1-R3 are the reviewed source scope. R4-R8 remain deferred in this candidate. Do not describe relative-target expansion, projectile-source networking, broader map-version support, special-rule cache refactoring or SBM V2 rejection fallback as shipped. No new drawing target, network packet or dependency is claimed.
- **SBM E.4-r1:** S1-S4 and W1 are implemented and received the user's Final Static Sign-off (8/8). Source candidate: `20c146c8299acf0e263847c63a81de257be0deac`. S5-S11 remain frozen and outside this scope.
- **SBM HUD catalog:** 93 unique, sorted Workshop IDs. I checked the eight new Workshop items, and community players tested them in game too. The ten confirmed items include Fargo's Souls and Thorium (already listed) plus the eight additions. The whitelist only covers SBM's own Buff bar handling; it is not a blanket compatibility guarantee.
- **Shared compatibility guide:** OTC and SBM copies are byte-for-byte identical and contain the same 93 linked IDs. The SBM table order matches the runtime `TrustedCatalog` exactly. Player-facing copy now explains the difference between collection-wide compatibility and SBM's narrower HUD whitelist in plain language.
- **Documentation review:** OTC and SBM README files, in-game and Workshop descriptions, bilingual changelogs/release notes, the catalog history, both compatibility pages, the collection description candidate and Checker contracts have been reviewed. The OTC player-facing copy already matched the current series style and was retained apart from the compatibility and collection wording. SBM's player-facing copy was revised. Historical test and research records remain historical; they have not been rewritten as current acceptance.
- **Documentation commits:** OTC compatibility/collection wording `0dcb551b205fb03edbc2f3f3617ca69d0d4c9f58`; SBM public copy and release notes `cc0b5187497256719d47351e2c15cf04670ade73`; SBM catalog and Checker contract `a6025dc652541aa3946a12ffa29ee19bac71ba02`; SBM compatibility mirror `9226204c501666a58c78c2c62b0ee965d9a50735`; player-copy refinements `97b3ece9d56f2c5291a4dc57d580e4321d2fc382`; final Checker count-contract alignment `7dd63c4f1ad97953c698c403b2a2d3585a31e03e`.
- **Static readback:** 93/93 unique and ascending Workshop IDs; mirrored compatibility pages identical; runtime catalog order matches the public table; current SBM English and Chinese release bullets match across CHANGELOG.md, changelog.txt and RELEASE_NOTES.md. The collection description is 7,889/8,000 bytes and SBM's Workshop description is 7,964/8,000 bytes with CRLF and BOM budget included.
- This is documentation and remote static readback only. The Checker contracts were updated but not executed. No joint validator, policy suite, automated test or HJSON parser was run in this pass. No build, reload, package inspection, tooltip check, in-game test or publication is claimed.

## Community writing alignment / 社区文案对齐

- Player-facing copy follows the current MSL/LMC/EVS style: first-person where it helps, familiar Terraria and tModLoader wording, short explanations and direct instructions.
- The English and Chinese descriptions explain what players can expect without turning implementation details into marketing copy. The original Workshop title of the Thorium translation patch is preserved.
- Technical terms remain in API, source-review, Checker and historical records where they are needed for accuracy. Compatibility limits, experimental warnings, installation requirements and multiplayer scope were not weakened.

## Previously accepted evidence / 已有历史验收

- OTC E.0-r1 compatibility: 26/26 after the Ares retest; E.1-E.3: 233/233 tests, 18/18 manual checks, real HJSON parsing and Build + Reload accepted by the author. The normalized HJSON commit b80c3ec is retained.
- SBM base Status Buff shortcut: 16/16 accepted by the author at f37f56a. The later tooltip result was recorded as 0/4; this source sign-off and documentation update do not supersede that separate visual/runtime gate.
- Earlier release-preparation commits fed45a7 (OTC) and 6ba4d7d (SBM) updated build metadata and docs only, not runtime C#.

## Focused source review / 定向源码审查

- **OTC:** 20 fixed special-drawing identities, explicit manual rules before automatic adaptation, protection before either, and one effective scaling call. Existing drawing hooks own and dispose their IL hooks; diagnostic samples reset at world/load/unload boundaries. No global SpriteBatch hook was added. Special-rule lookup remains a linear scan of saved manual rules; no frame-time or allocation improvement is claimed.
- **SBM:** the Status Buff shortcut reuses the existing local HUD setting and native save path. E.4-r1 adds independent teardown guards, reliable summon-budget and active-Buff evidence, and separate rule-cache/capacity-check revisions. The 93-entry catalog remains exact-ID based and only widens the existing reviewed HUD ownership scope.

## Local validation round / 本地联合验证（2026-12-13）

- The author's local log covers OTC `6a204ae19b6e3d0a023e9931a1cae9ec6b7be7f1` and SBM `7d439c7f0fc3a0d3226d7e1954757e69bc75daea`. All 17 suites passed (OTC 413/413, SBM 1,122/1,122; total 1,535/1,535), including all 119 E.4-r1 regression cases. Both HJSON grammar/key-parity checks, shared 93-entry guide and OTC Checker passed.
- The SBM Checker failed on five outdated source assertions and one missing artwork link in the current plain-text changelog. The final standalone PowerShell PASS message did not supersede the nonzero joint-runner exit.
- SBM follow-up `90d0700a75c29e7ba11b0174438647292dbb152e` changes only the Checker and changelog: exact reviewed own-status lifecycle source and call counts, four independent cleanup delegate checks, and the current artwork link. All six targeted remote conditions now match; a fresh local Checker/joint-runner execution is still required.
- The author reports running and rebuilding all mods twice after pulling the tested candidates, with no HJSON changes. The follow-up touches no runtime C# or localization. Final tooltip, actual in-game acceptance, client/server checks and package inspection remain separate.

## Remaining gates / 待完成门禁

1. Rerun the joint source/automated test gate on the updated Checker candidate. The prior 17 passing suites and HJSON checks are recorded above; the joint gate itself remains pending.
2. Build + Reload both v4.3.0 candidates. Inspect normalized localization, package versions and contents. Recheck the SBM Status Buff tooltip and native/HUD toggle separately from the source sign-off.
3. Complete actual target-runtime acceptance, including matching SBM client/server versions and dedicated-server behavior. OTC remains client-only.
4. Inspect final packages and publication metadata, then obtain explicit release approval. Do not create tags, GitHub releases, Workshop updates or publish the collection description before that approval.

The earlier SBM v4.1.0 joint manifest and validation contract are historical records, not v4.3.0 publishing tools. The collection description candidate in this folder is for the collection listing, not an MSL runtime update. MSL, LMC and EVS remain on their separately tracked versions.
