# Four-provider configuration surface review — 2026-12-08

Scope: eight native ModConfig pages and EN/ZH Configs entries, native public field/property order, header grouping, palettes, default/range/step/scope, custom control references and risk styling, LMC discovery/presentation boundary. Static source review, not screenshots or live UI acceptance. Baseline SBM 250fc91, MSL 4e223d3, LMC 347e61a, OTC 79b76a6; r2b runtime not yet accepted.

| Page | Review | Candidate disposition |
| --- | --- | --- |
| SBM BuffCapacityConfig | Server-side 44–200, default 99, reload-required; red exact capacity, approved default on | Preserve defaults and scope |
| SBM MinionAuthorityConfig | Server policy host validation; single enable | Preserve |
| SBM MinionPriorityConfig | Policy → priority → compatibility → diagnostics; FILO order/wire identity preserved | Preserve |
| SBM BuffHudConfig | General → grouping → appearance → rules → custom → diagnostics; fields before properties intentionally; parent splits and three groups | Keep order, repair split inequality and long EN removal-badge tooltips, wrap ZH status order |
| MSL MovementSpeedClientConfig | Ground/jump/flight → diagnostics/status; 6 adjustments -5..10/0.1, exact editor, default 0 | Preserve validated order, clarify status slot waiting and right-click toggle |
| MSL MovementSpeedServerConfig | General authority → same 6 adjustments, native scope | Preserve |
| LMC LiveModConfigClientConfig | General → launcher → status → input → safety; -1 sentinel and 0–100 position, safe mode default on, red self-edit | Preserve layout; clarify risk applies when safe mode off, guests remain safe |
| OTC OpacityConfig | General → status → map → projectile/armor/accessory/weapon-travel → manual classification/exclusions; ordinary accent and risk row; 17 0–200 sliders | Add separate visible map section following invisible section, parent switches before dependent palettes, explicit default/independence/fallback, status right-click tooltip |

Shared page/row/slider palettes already match canonical DS on these declarations; no global native editor or color redesign. Risk rows remain red, approved defaults unchanged. Native pickers/lists and internal IDs preserved. Do not reorder otherwise accepted page/member order merely to impose identical page order on different feature sets. MSL HJSON source order is not necessarily actual tML UI order. Native and LMC presentations are separate: existing LMC custom-editor admission remains, no new trusted color registration. Native color editors reuse exact SBM swatch/slider helper geometry. No runtime changes outside OTC; three providers' core behavior remains frozen. Full target screenshots/layout, tooltip wrap/overflow, color swatch, save/reset/cancel and native/LMC behavior remain manual gates. DS §4 adds explicit complete config audit, dependent controls, field-before-property caveat, status tooltip conventions and native RGB reference. Localization Integrity V2 is unchanged; semantic comparator not implemented. Do not claim new static checker execution or target build until actual evidence.

## r2d cross-series follow-up

Maintainer reported r2c 40/40, including all 158 automation cases and four runtime builds. The three new screenshots support the catalog explanation and current cross-provider value color problem. No r2c raw export archive was supplied in this turn; record maintainer result separately from raw evidence.

Actual config declaration and localization leaf-path review:

| Native config | Public settings | Headers | Missing EN/ZH labels/tooltips/header titles |
| --- | ---: | ---: | ---: |
| BuffCapacityConfig | 2 | 1 | 0 |
| MinionAuthorityConfig | 1 | 1 | 0 |
| MinionPriorityConfig | 8 | 4 | 0 |
| BuffHudConfig | 51 | 6 | 0 |
| MovementSpeedClientConfig | 8 | 5 | 0 |
| MovementSpeedServerConfig | 7 | 4 | 0 |
| LiveModConfigClientConfig | 11 | 6 | 0 |
| OpacityConfig | 38 | 11 | 0 |
| Total | 126 | 38 | 0 |

Counts reflect public config declarations of the current simple scalar, enum, string, color, definition and list types, not all localization leaves or rendered rows. Compared all four EN/ZH leaf lists in order with no mismatch (SBM 286, MSL 175, LMC 177, OTC 148). This source-level path check is not a target-compatible full HJSON semantic comparator. Compared member/attribute declaration line multisets excluding Header for MSL/LMC/OTC against r2c; unchanged. Actual tML/LMC rendering order must be confirmed: LMC discovery enumerates ConfigManager.GetFieldsAndProperties. SBM keeps its existing field/property order. No new settings.

| Common section | Canonical icon | Placement |
| --- | --- | --- |
| General / 常规设置 | [i:509] | First when applicable |
| Status display / 状态显示 | [i:395] | Immediately before final Diagnostics |
| Diagnostics / 调试诊断 | [i:3099] | Final dedicated section |

Use OTC's latest General/Status icons and SBM's existing diagnostic reference. SBM does not currently have its own series status toggle; do not add it in this polish. Preserve other feature-specific grouping/order and native scope/risk/default/reset semantics. Updated SBM catalog tooltip explicitly distinguishes adaptive hover (1–4 entries) from fixed 12-entry chat command, with range/total and page/page count; native-action/panel-mode explanation corrected. MSL/LMC Debug tooltip default-off clarified, status wording aligned. Existing OTC independent map settings and all map render code remain byte-identical to r2c.

LMC read-only rows resolve value color from selected config's Mod.Name, which registry attachment requires to be the same owner. SBM Status Panel resolves value color from actual registered status owner by type. Both use byte-identical local SeriesValueColor.cs: SBM #F0A66E, MSL #6ED7B4, LMC #83B9F5, OTC #BDA3F5. Foreign/unknown owners preserve old host fallback. Only value glyph paint color changes; no new rich-tag injection, API row changes, layout, heading, tooltip, search, or input changes. Independent statistics windows unchanged. Checkers guard common order/icons and provider palette; full checkers, build, rendering and localization evidence pending target run.

## r2e Debug Mode and new-provider adoption review

Reviewed all five Debug Mode switches on the eight native config pages, their local guards, automatic triggers, rate/identity limits, explicit requests, lifecycle resets and bilingual tooltips. No settings IDs/defaults/section order or public API changes.

| Scope | Automatic debug output | Explicit/operational paths |
| --- | --- | --- |
| SBM HUD | Preview classification snapshot and changed native context, client.log; preview no longer arms separate 45s/24-entry tooltip trace | /sbmhud dump and other explicit diagnostics retain existing behavior; native warning/fallback independent |
| SBM priority | Actual local removal plan, victim/outcome and fallback, client.log, only on applicable transaction | No planner/authority changes; independent switch |
| MSL | Mode and six adjustments on change, 30-tick minimum; chat plus new invariant structured file record; enabled/disabled records | Existing two statistics keys, sample pipeline and network unchanged |
| LMC | Discovery skip and edit/request metadata, 3s duplicate window, 256 recent keys, 12 chat examples and 256 file details per scan; new event and scan summary file records | Native replies and operational warnings independent; no config value dumps or forced scan |
| OTC | Settings and first category/equipment samples per config revision, 120-tick report interval; chat plus file records, adds status-switch value to settings summary | No draw-hook, classification, map, resource or API changes |

The accepted r2c visual report and r2d source candidate are unchanged historical records; neither r2d nor r2e has independent target evidence yet. DS adoption review covers intersecting HUD/UI, settings, tooltips, diagnostics, content truthfulness, palette/section icons, Status Buff and pinned runner/acceptance workflow, not full v4.1.1 publication consolidation. Core freeze needs explicit controlled cases with observable results and actual logs; ordinary play is not the gate. Target Build + Reload of all four and combined r2d/r2e acceptance pending.

## r2f final tooltip/source attribution review

Maintainer approved the scoped tooltip/DS corrections, two default-on local ShowSourceMod settings, and removal of redundant hover-only statistics subtitles; no separate runtime acceptance requested. Configuration declaration inventory becomes 128 settings and 39 headers across eight pages (two settings and one LMC Appearance header added). Native summary sources, independent statistics windows, native action methods, public bilingual Mod titles, API schemas, map renderer, and debug code unchanged. SBM validates exact known provider and status class, mode, unique active slot and internal local SeriesTooltipContract=1 before reusing the reviewed native override with an empty hint; no arbitrary registered callback or public API change. Unknown/old providers use generic status text. Owner/footer toggles affect only external attribution; warning headings and other content remain. LMC navigation/editable/favorite/read-only tooltips resolve optional attribution at hover time; native launcher and status share summary/title, differing only in actual instructions. DS resolves optional-footer vs value-color rule, native serialization vs repository representation, title scope, native vs managed interaction, and scoped acceptance waiver. r2e automated evidence 688/688; blocked Export means final runtime logs/HJSON not independently available. r2f target compile, static checker execution and runtime regression remain pending for joint gate; no standalone test or publication authorization.
