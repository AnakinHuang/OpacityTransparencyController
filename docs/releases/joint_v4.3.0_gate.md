# OTC & SBM v4.3.0 joint release gate / 联合发行门禁

> Current candidate coordination record. Documentation review is complete; the remaining gates below have not been executed or accepted.  
> 当前候选版本联合进度。文档审查已完成；下方剩余门禁尚未执行或验收。

## Current candidate status / 当前候选状态 (2026-12-13)

- **OTC E.4-r1:** R1-R3 are the reviewed source scope. R4-R8 remain deferred in this candidate. Do not describe relative-target expansion, projectile-source networking, broader map-version support, special-rule cache refactoring or SBM V2 rejection fallback as shipped. No new drawing target, network packet or dependency is claimed.
- **SBM E.4-r1:** S1-S4 and W1 are implemented and received the user's Final Static Sign-off (8/8). Source candidate: `20c146c8299acf0e263847c63a81de257be0deac`. S5-S11 remain frozen and outside this scope.
- **SBM HUD catalog:** 93 unique, sorted Workshop IDs. Eight new entries were added after maintainer verification and community playtesting. The ten confirmed Workshop entries include Fargo's Souls and Thorium (already listed) plus the eight additions. The catalog governs only SBM's reviewed HUD integration; it is not a blanket compatibility guarantee.
- **Shared compatibility guide:** OTC and SBM copies are identical and contain the same 93 linked IDs. The SBM table order matches the runtime `TrustedCatalog` exactly. The guide distinguishes collection-wide compatibility notes from SBM's narrower HUD admission list.
- **Documentation review:** README, in-game and Workshop descriptions, bilingual changelogs/release notes, the catalog history, compatibility pages, the collection description candidate, source-reference context and Checker contracts have been reviewed and updated. Historical test and research records remain historical; they have not been rewritten as current acceptance.
- **Documentation commits:** OTC collection-description count wording `e65aae77ea3bbb3dba771f03c5f0f004f55172d1`; OTC shared-guide wording `bd56938ad6c7a03027b4ac209b16e82ebbd83e73`; joint-validator parity and byte-budget checks `bb24dc21ae0b4e9aa7dd8139d9ed87ce3514a8f6`; SBM final documentation candidate HEAD `74ba178deaf7d185e9b4757e2a68d79f0dc9eb0e`.
- **Static readback:** 93/93 unique and ascending Workshop IDs; mirrored compatibility pages identical; runtime catalog order matches the public table; current SBM release bullets match across CHANGELOG.md, changelog.txt and RELEASE_NOTES.md. The collection description is 7,817/8,000 bytes and SBM's Workshop description is 7,781/8,000 bytes with CRLF and BOM budget included.
- This is documentation and remote static readback only. No Checker, joint validator, policy suite or HJSON parser was executed in this session. No build, reload, package inspection, tooltip check, in-game test or publication is claimed.

## Previously accepted evidence / 已有历史验收

- OTC E.0-r1 compatibility: 26/26 after the Ares retest; E.1-E.3: 233/233 tests, 18/18 manual checks, real HJSON parsing and Build + Reload accepted by the author. The normalized HJSON commit b80c3ec is retained.
- SBM base Status Buff shortcut: 16/16 accepted by the author at f37f56a. The later tooltip result was recorded as 0/4; this source sign-off and documentation update do not supersede that separate visual/runtime gate.
- Earlier release-preparation commits fed45a7 (OTC) and 6ba4d7d (SBM) updated build metadata and docs only, not runtime C#.

## Focused source review / 定向源码审查

- **OTC:** 20 fixed special-drawing identities, explicit manual rules before automatic adaptation, protection before either, and one effective scaling call. Existing drawing hooks own and dispose their IL hooks; diagnostic samples reset at world/load/unload boundaries. No global SpriteBatch hook was added. Special-rule lookup remains a linear scan of saved manual rules; no frame-time or allocation improvement is claimed.
- **SBM:** the Status Buff shortcut reuses the existing local HUD setting and native save path. E.4-r1 adds independent teardown guards, reliable summon-budget and active-Buff evidence, and separate rule-cache/capacity-check revisions. The 93-entry catalog remains exact-ID based and only widens the existing reviewed HUD ownership scope.

## Remaining gates / 待完成门禁

1. Run both current release Checkers, the joint documentation validator, all applicable policy suites and real HJSON parsing. These are authored expectations, not executed evidence in this record.
2. Build + Reload both v4.3.0 candidates. Inspect normalized localization, package versions and contents. Recheck the SBM Status Buff tooltip and native/HUD toggle separately from the source sign-off.
3. Complete actual target-runtime acceptance, including matching SBM client/server versions and dedicated-server behavior. OTC remains client-only.
4. Inspect final packages and publication metadata, then obtain explicit release approval. Do not create tags, GitHub releases, Workshop updates or publish the collection description before that approval.

The earlier SBM v4.1.0 joint manifest and validation contract are historical records, not v4.3.0 publishing tools. The collection description candidate in this folder is for the collection listing, not an MSL runtime update. MSL, LMC and EVS remain on their separately tracked versions.
