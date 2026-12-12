# Release readiness review - v0.4.1

> This review covers v0.4.1. The [v2.0.1 review](review_v2.0.1.md) is also historical. See the [release notes](../RELEASE_NOTES.md) and [development standard](development_standard.md) for the current version.
>
> 这份记录和 v2.0.1 评审都对应旧版。当前说明见发行说明和开发规范。

Baseline: 88a95b3078a5b27efd8b62ed16b577905b553887 (v0.4.0). Author reported 14/14 functional and 10/10 acceptance checks passed. Static review of repository text files and tModLoader 1.4.4 source; screenshot paths verified, pixels not reviewed. No local compilation, profiler or multiplayer runtime available for this revision.

| Area | Finding / disposition |
| --- | --- |
| API | GetAlpha returns first non-null global result; direct ModProjectile.GetAlpha is intentional, not recursive through Projectile.GetAlpha. Competing global hooks may override or be overridden. |
| Rendering | Vanilla special tint branches are bypassed when a non-null color is returned. Keep Fargo-style fallback rather than invasive detours; documented limitation. Zero opacity short-circuits custom color evaluation. |
| Robustness | Guard invalid type IDs and null lists. Missing definitions resolve to -1 and remain saved. |
| Multiplayer | Client side and ClientSide config are appropriate. No extra AI or packets; remote spawn metadata is not guaranteed. Manual type lists provide a local fallback. |
| Performance | Constant-time flags and scalar operations plus linear scans of up to three optional lists per color query; Type resolves via name lookup. Empty lists cheap; no benchmark. No cache introduced because invalidation across config edits/content reloads adds complexity. |
| Gameplay | No writes to projectile gameplay state; only per-instance source flags. Custom rendering bypass remains. |
| Packaging | Preserve screenshot exclusion and localization casing. Include both MIT notices in LICENSE because markdown is excluded. Root ignore added; IDE-only tracked ignore removed. |
| Release | We reported the v0.4.1 regression gate and package inspection passed; v0.4.3 icons and rebuild also passed. v1.0.0 publication completed; GitHub release metadata verified, Workshop publication and subscription tests reported by us. |

API references: [ProjectileLoader](https://github.com/tModLoader/tModLoader/blob/1.4.4/patches/tModLoader/Terraria/ModLoader/ProjectileLoader.cs), [EntityDefinition](https://github.com/tModLoader/tModLoader/blob/1.4.4/patches/tModLoader/Terraria/ModLoader/Config/EntityDefinition.cs), [ModSide](https://github.com/tModLoader/tModLoader/blob/1.4.4/patches/tModLoader/Terraria/ModLoader/ModSide.cs), [Projectile patch](https://github.com/tModLoader/tModLoader/blob/1.4.4/patches/tModLoader/Terraria/Projectile.cs.patch).

## Regression gate

- Build + Reload; English and Chinese UI; all 100% and disabled.
- Test 0%, 50%, 100% for all categories, including custom-color projectiles.
- Test exclusion precedence, conflicting manual lists, removed mod definitions and re-enable.
- Test two clients with different settings, including server without this mod.
- Inspect packaged LICENSE and localization files; confirm screenshots excluded.
- Repeat v0.4.0 functional checklist before v1.0.0.

## v1.0.0 release preparation

We reported all 19 v0.4.1 readiness checks completed, including compilation, multiplayer with a server without the mod, missing content and license/localization package inspection. The v0.4.3 artwork update was pushed and rebuilt successfully. The release preparation commit intentionally preserves all C# files, localization, project file, license, artwork and screenshots. Final v1.0.0 Build + Reload and package inspection subsequently passed as we reported. No independent runtime or profiler measurements were performed by this review.

## v1.0.0 publication closure

- [x] We confirmed final Build + Reload and package inspection.
- [x] Annotated v1.0.0 tag verified: db49d5df4dd54f270417929a36d9d8cb47254c04.
- [x] Public, non-prerelease [GitHub Release](https://github.com/AnakinHuang/OpacityTransparencyController/releases/tag/v1.0.0) verified.
- [x] Compiled [ProjectileEffectOpacity.tmod](https://github.com/AnakinHuang/OpacityTransparencyController/releases/download/v1.0.0/ProjectileEffectOpacity.tmod) asset verified in GitHub metadata (456,978 bytes).
- [x] [Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3850014669) published, including images (our report).
- [x] Workshop subscription/download test passed (our report).
- [x] README and repository release notes synchronized with published links.

All 32 release checklist items are complete. GitHub asset metadata was checked, not the binary contents; Workshop was not independently accessible during closure. This is a documentation-only update; the v1.0.0 tag, release asset, version and runtime files remain unchanged.
