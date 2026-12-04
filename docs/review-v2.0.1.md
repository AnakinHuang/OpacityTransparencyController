# Projectile & Effect Opacity Controller v2.0.1 final source audit and release gate

Baseline: published v1.0.1, main 4bdf9ebf5ba1ed7ecb069e908be537c98c4d9af1. Target v2.0.1 for coordinated series integration. The accepted runtime baseline was locally built and tested by us; this review independently inspects source, not the runtime or profiler.

## Findings

| Area | Finding and disposition |
| --- | --- |
| Rendering | Existing GetAlpha hook returns null at neutral 100, disabled and excluded; zero returns transparent. Keep both exact paths. Relative 101-200 scales existing custom color or fallback, saturating RGBA channels; absolute alpha cannot exceed 1. Texture alpha, shader effects and independent drawing remain limitations. |
| API | Native GetAlpha dispatch returns first non-null global result; direct ModProjectile.GetAlpha avoids recursion. Special vanilla tint branches and other global hooks may differ or conflict at non-neutral settings. No gameplay state writes. |
| Config | Eight integer sliders share 0-200 step 1, retain 100 defaults and serialized names. Existing custom lists and classification precedence unchanged. Null and missing types ignored by existing guards. |
| Preview | Native ProjectileDefinitionOptionElement already draws animated thumbnails and supports zoom. Add best-effort enlarged animated texture only in this mod's config. One public UIElement.Draw detour, exact internal UI/field/property lookup during Load, no gameplay draw detours, no projectile instantiation, no new textures or synchronous load. Fall back on API mismatch or exception. Verify hook signature and clipping on installed tML. |
| Performance | Existing classification is linear in optional lists, with no allocation on ordinary draw paths; no cache without profiling evidence. Preview performs a type check on UI draws, then scans only hovered branches in the exact config UI. No benchmarks yet; evaluate large modpacks, asset loading and UI responsiveness. |
| Multiplayer | Client-only, no custom packets; remote spawn sources may be unavailable. No server installation required. |
| License | Preserve original and Fargo MIT notices in LICENSE; THIRD-PARTY-NOTICES.md remains unchanged. |
| Build | Normalize exclusions to series convention, including docs, IDE metadata and Workshop-only description. Verify actual tmod. |
| Resources | We replaced all three icons and updated four screenshots; file references updated. Final icon hash and rendered README checks remain part of final gate. |
| Compatibility | [Live Mod Config](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384) can edit eight ordinary integer fields and Enabled in both filter modes; complex lists remain native-only. No compatibility registration needed. |

References: [tML Projectile patch](https://github.com/tModLoader/tModLoader/blob/1.4.4/patches/tModLoader/Terraria/Projectile.cs.patch), [native projectile picker](https://github.com/tModLoader/tModLoader/blob/1.4.4/patches/tModLoader/Terraria/ModLoader/Config/UI/ProjectileDefinitionElement.cs), [native config UI](https://github.com/tModLoader/tModLoader/blob/1.4.4/patches/tModLoader/Terraria/ModLoader/Config/UI/UIModConfig.cs), [FNA Color](https://github.com/FNA-XNA/FNA/blob/master/src/Color.cs).

## Historical feature gate (33/33 our report)

- [ ] Build + Reload, both languages, no new warnings; all eight sliders 0-200 step 1, 100 default; preserve old config.
- [ ] Disabled/excluded/100 exact native appearance; 0/50 retain previous behavior. 101/150/200: check translucent, opaque, additive and custom-color projectiles; expect saturation rather than guaranteed amplification.
- [ ] All eight categories, manual list precedence/conflict, missing types, hostile visibility, custom render bypass.
- [ ] Native selector hover preview in all three lists, animation, different sprite sizes, unloaded/missing definitions, search, zoom, scroll, select, save/cancel, UI scale and main menu/in-game. Normal picker still usable if no preview. Verify logs and reload/unload.
- [ ] [Live Mod Config](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384) eight sliders and Enabled in both modes; exact 0/100/200, persistence; unsupported lists not shown.
- [ ] Single-player, multiplayer (server without Projectile & Effect Opacity Controller), independent client settings, [Calamity](https://steamcommunity.com/sharedfiles/filedetails/?id=2824688072)/large modpack. Compare FPS/frame times under repeatable heavy projectile load with previous release; no claim of no overhead.
- [ ] Exact final icon blobs, final screenshots, static checker, actual package inspection, clean source, final release metadata.
- [ ] Coordinate all three v2.0.1 tags, releases and Workshop updates only after acceptance; update collection last.

No live effect simulation is attempted. Preview is only a texture sample, not an accurate representation of trails, shaders, dynamic lighting or particles. All changes remain on dev/v2.0.1; no public release yet.

The final checker additionally compares SHA-256 digests of all three supplied icons, not just dimensions. Native integer [Slider] uses IntRangeElement; direct numeric typing is provided by the optional [Live Mod Config](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384) editor, not by Projectile & Effect Opacity Controller's native slider itself. Corrected prior public wording without altering controls. The candidate's previews are automatic where available (not a separate setting).

## Feature freeze - 2026-12-04

We reported **33/33** functional validation on the accepted Projectile & Effect Opacity Controller candidate, with runtime source unchanged at 4e6754931b190cb5963d703d80f6e7d47697dedc: 5/5 build and native settings; 8/8 rendering; 9/9 hover preview; 6/6 [Live Mod Config](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384)/multiplayer compatibility and large modpack responsiveness; 5/5 repository and resource checks. New icons, base checker, HJSON, client.log and clean Git were confirmed by us. All feature work is frozen. This is our reported acceptance, not independently reproduced runtime or benchmark data. The final --final checker, exact artwork digest checks, final visual review and actual package verification remain pending. The four updated screenshots use underscore names; README and checker now reference them.

## Final source audit

Integration baseline `6d08acff9d3ba123384c5cea0e5567907eda406a`. All four C# files, both HJSON files, project and launch configuration, licenses and release resources reviewed. No demonstrated release-blocking runtime defect in the accepted implementation. No speculative caching or feature additions.

| Area | Final finding |
| --- | --- |
| Neutral rendering | GetAlpha returns null at 100, disabled or excluded; other native/global hooks retain authority. Zero returns transparent without calling custom color. |
| Amplification | 101-200 scales the existing custom color or fallback; FNA Color multiplication clamps channels. Non-neutral fallback can quantize twice and bypass some vanilla tint branches. Texture alpha and blend/shader behavior limit results. |
| Precedence | Exclusions > hostile > light pet > minion/sentry > ordinary pet > manual orbital > manual aura > valid-owner source and friendly checks. Matching manual rules cannot override higher-priority categories. Invalid IDs/null lists guarded, missing definitions retained. |
| Cost | InstancePerEntity stores two source flags per projectile; ordinary color path uses scalar operations and linear scans of up to three optional lists. Definition.Type can resolve names, third-party GetAlpha can add cost. No benchmark or claim of zero allocations by all called code. Do not add a cache absent measurements. |
| UI preview | Native On_UIElement.Draw detour invokes orig first on all UI draws, then checks exact UI type. Reflection resolved during Load, reads only own pending config and hovered picker branch. Scans immediate children at each visited level, not the whole hierarchy; may still iterate many visible grid children. Only loaded textures, no new textures/spawn/AI. Three additional sprite draws when preview appears. Exceptions disable preview until reload; internal tML UI changes may disable it. Unload detaches hook. |
| Compatibility | First non-null GlobalProjectile.GetAlpha wins per tML ProjectileLoader. Other alpha mods may override or be overridden; direct ModProjectile.GetAlpha is deliberate. No custom gameplay packets; remote source metadata not guaranteed. [Live Mod Config](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384) supports eight int values and Enabled without registration; complex lists remain native-only and survive eligible scalar restore. |
| Licensing | LICENSE contains both copyright/permission notices, THIRD-PARTY-NOTICES documents provenance. Keep packaged LICENSE despite markdown exclusion. |
| Resources | Four unique screenshot blobs, three original icon blobs; exact PNG SHA-256 checks retained for final mode. Build Ignore and .gitignore already match [Live Mod Config](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384). No C#, HJSON, icon, screenshot, license or build metadata change. |
| Release | v2.0.1 already set in build.txt. README badge and publication text align with it; old published releases remain v1.0.x until coordinated publication. Historical note archive prepared, not public metadata edits. |

## Final RC acceptance (pending)

- [ ] Both Python modes, all four screenshot paths and visual inspection, exact three icon hashes, docs, clean Git.
- [ ] Build + Reload v2.0.1; actual .tmod package includes both MIT notices, localization, runtime and icons, excludes docs/IDE/generated files.
- [ ] All eight ranges/defaults, old config migration, neutral/disabled/zero, 50/150/200 and saturated colors, all category precedence and manual rules.
- [ ] Preview on all three lists, loaded/unloaded and animated textures, native search/zoom/scroll/select, UI scaling, reload/unload.
- [ ] [Live Mod Config](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384) both modes, exact values and eligible defaults, rule lists preserved; [Movement Speed Limiter](https://steamcommunity.com/sharedfiles/filedetails/?id=3849511589)/[Live Mod Config](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384)/Projectile & Effect Opacity Controller together.
- [ ] Independent client install, server without Projectile & Effect Opacity Controller, [Calamity](https://steamcommunity.com/sharedfiles/filedetails/?id=2824688072) and large modpack observations, no new exceptions. Measured benchmark only if explicitly making a measured performance claim.
- [ ] Final exact source/package and joint series acceptance before merge/tag/release or Workshop update.

## Final individual RC closure

We reported 33/33 final release checks on 745e04781ec957dbf91df679cc74e5d5cc2ae210: 8/8 repository and resources, 8/8 formal build/package, 17/17 final compatibility and functional regression. Both checker modes, exact icon digests, four screenshots, both MIT notices in the actual package, standalone client installation, [Live Mod Config](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384) integration including default restoration and rule-list retention, rendering, preview and clean logs passed. These are our reported results, not independently reproduced benchmarks. The final combined gate remains pending; see [joint release validation](joint-release-validation.md). Rebuild after packaged text changes. No runtime changes or publication.

## Final tooltip refinement

The eight long native opacity tooltips use explicit multiline HJSON text in both languages, preserving their meaning. This is a localization-only change, not a new rendering hook. The static checker skips multiline contents while comparing key paths. No projectile or preview logic changes. Build and visual verification are pending.

## Final text and tooltip acceptance

We completed 31/31 joint checks and 14/14 tooltip/publication checks at `5effa87f4cb409e850f1c2b4a564b57deaf3b2b7`. The subsequent document-only pass leaves all accepted C# and HJSON unchanged. See [joint release validation](joint-release-validation.md). Rebuild the package for final text and retain the tested runtime baseline.
