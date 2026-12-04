# PEOC v2.0.1 static review and acceptance gate

Baseline: published v1.0.1, main 4bdf9ebf5ba1ed7ecb069e908be537c98c4d9af1. Target v2.0.1 for coordinated series integration. This is a source review and development candidate, not a compiled or profiled build.

## Findings

| Area | Finding and disposition |
| --- | --- |
| Rendering | Existing GetAlpha hook returns null at neutral 100, disabled and excluded; zero returns transparent. Keep both exact paths. Relative 101–200 scales existing custom color or fallback, saturating RGBA channels; absolute alpha cannot exceed 1. Texture alpha, shader effects and independent drawing remain limitations. |
| API | Native GetAlpha dispatch returns first non-null global result; direct ModProjectile.GetAlpha avoids recursion. Special vanilla tint branches and other global hooks may differ or conflict at non-neutral settings. No gameplay state writes. |
| Config | Eight integer sliders share 0–200 step 1, retain 100 defaults and serialized names. Existing custom lists and classification precedence unchanged. Null and missing types ignored by existing guards. |
| Preview | Native ProjectileDefinitionOptionElement already draws animated thumbnails and supports zoom. Add best-effort enlarged animated texture only in this mod's config. One public UIElement.Draw detour, exact internal UI/field/property lookup during Load, no gameplay draw detours, no projectile instantiation, no new textures or synchronous load. Fall back on API mismatch or exception. Verify hook signature and clipping on installed tML. |
| Performance | Existing classification is linear in optional lists, with no allocation on ordinary draw paths; no cache without profiling evidence. Preview performs a type check on UI draws, then scans only hovered branches in the exact config UI. No benchmarks yet; evaluate large modpacks, asset loading and UI responsiveness. |
| Multiplayer | Client-only, no custom packets; remote spawn sources may be unavailable. No server installation required. |
| License | Preserve original and Fargo MIT notices in LICENSE; THIRD-PARTY-NOTICES.md remains unchanged. |
| Build | Normalize exclusions to series convention, including docs, IDE metadata and Workshop-only description. Verify actual tmod. |
| Resources | Existing icon blobs differ from supplied new artwork. Replace with exact provided 80/30/512 PNGs before final validation; screenshot update and rendered README review pending. |
| Compatibility | LMC can edit eight ordinary integer fields and Enabled in both filter modes; complex lists remain native-only. No compatibility registration needed. |

References: [tML Projectile patch](https://github.com/tModLoader/tModLoader/blob/1.4.4/patches/tModLoader/Terraria/Projectile.cs.patch), [native projectile picker](https://github.com/tModLoader/tModLoader/blob/1.4.4/patches/tModLoader/Terraria/ModLoader/Config/UI/ProjectileDefinitionElement.cs), [native config UI](https://github.com/tModLoader/tModLoader/blob/1.4.4/patches/tModLoader/Terraria/ModLoader/Config/UI/UIModConfig.cs), [FNA Color](https://github.com/FNA-XNA/FNA/blob/master/src/Color.cs).

## Pending local acceptance

- [ ] Build + Reload, both languages, no new warnings; all eight sliders 0–200 step 1, 100 default; preserve old config.
- [ ] Disabled/excluded/100 exact native appearance; 0/50 retain previous behavior. 101/150/200: check translucent, opaque, additive and custom-color projectiles; expect saturation rather than guaranteed amplification.
- [ ] All eight categories, manual list precedence/conflict, missing types, hostile visibility, custom render bypass.
- [ ] Native selector hover preview in all three lists, animation, different sprite sizes, unloaded/missing definitions, search, zoom, scroll, select, save/cancel, UI scale and main menu/in-game. Normal picker still usable if no preview. Verify logs and reload/unload.
- [ ] LMC eight sliders and Enabled in both modes; exact 0/100/200, persistence; unsupported lists not shown.
- [ ] Single-player, multiplayer (server without PEOC), independent client settings, Calamity/large modpack. Compare FPS/frame times under repeatable heavy projectile load with previous release; no claim of no overhead.
- [ ] Exact final icon blobs, final screenshots, static checker, actual package inspection, clean source, final release metadata.
- [ ] Coordinate all three v2.0.1 tags, releases and Workshop updates only after acceptance; update collection last.

No live effect simulation is attempted. Preview is only a texture sample, not an accurate representation of trails, shaders, dynamic lighting or particles. All changes remain on dev/v2.0.1; no public release yet.

The final checker additionally compares SHA-256 digests of all three supplied icons, not just dimensions. Native integer [Slider] uses IntRangeElement; direct numeric typing is provided by the optional LMC editor, not by PEOC's native slider itself. Corrected prior public wording without altering controls. The candidate's previews are automatic where available (not a separate setting).
