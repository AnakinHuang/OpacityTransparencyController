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
