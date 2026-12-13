# Your map portrait / 自己的地图头像

In v4.3.1, your map portrait also recognizes Vortex and Shroomite stealth. Your character and portrait have separate switches, colors and opacity. Global sync and scaling affect the portrait only. EVS can handle your character while OTC handles the map.

从 v4.3.1 起，地图头像也能识别星璇套和蘑菇套潜行。人物和头像的开关、颜色与不透明度可以分开调。两者中只有头像跟随全局同步和全局倍率。即使人物交给 EVS，地图头像仍由 OTC 控制。

In v4.2.0, `ShowInvisibleSelfOnMap` is on by default. While invisible, your own portrait starts at 55% with an outline. Sync and scaling respect its 20-100% range. The pulse and the separate visible override start off. These settings affect only your view of the map. Unsupported builds keep Terraria's normal map.

v4.2.0 默认在隐身时显示自己的地图头像，本体不透明度为 55%，描边开启。全局同步和整体倍率仍受 20-100% 范围限制。呼吸效果和非隐身覆盖默认关闭。只有自己看到的地图会改变，版本不支持时保持原样。

The 2026-12-10 review of `7ec682576d9a27b52e5ce764fdedcfc6225d524a` confirmed this default in `OpacityConfig.cs` and both localizations. The earlier VI-D2-r2c design below records the old off setting and the exact-build fallback tests.

## Approved visual contract (2026-12-08)

Non-invisible local player uses native map behavior by default. New opt-in OverrideVisibleMapIcon enables the same native-head capture at full opacity with a separate solid outline, including the overlay map (where vanilla normally excludes the local player). Visible override does not enable the invisible path, and the invisible switch does not enable visible override. Both off, unsupported target, and all remote players use original map rendering/filtering. Only a living local non-ghost player with the matching state-specific opt-in gets a custom portrait. Actual Player.invis is the signal; arbitrary shader-only invisibility is unsupported. No world appearance, map exploration, gameplay, networking or MegaMap dependency.

Keep the existing invisible settings and defaults: off / 55% interior (20–100%, step 1) / outline on / pulse off. Add independent InvisibleMapBorderColor default #BDA3F5 and VisibleMapBorderColor default #FFFFFF, both opaque RGB. Visible override default off. Color settings are retained when the parent is off; invisible outline switch affects invisible only. Outer black ring is fixed; inner ring is the selected color. Visible override always has an outline and 100% interior with no pulse. RGB controls use SBM's accepted CustomTitleColorElement design, copied to OTC with the class/namespace adapted, exact shared ConfigControlFrame and RoundedIconGeometry. Native RGB byte sliders 0–255, 22px swatch, no alpha control. Use native pending config/save/reset; do not bypass LMC safe-filter or add a trusted registration for custom color editors.

## Implementation and boundary

The exact reviewed assembly MVID 8805824b-0d0b-4ae4-a8c3-1512ad3fe91c remains the only supported target for this candidate. Four transactional client-only IL hooks: Main.DrawMap (four calls, one overlay-self comparison), LegacyPlayerRenderer.DrawPlayerInternal (one native visibility result, one head-render completion), DrawPlayer_21_Head (six reads) and DrawPlayer_21_Head_TheFace (one read). Validate tokens/anchors. Only inside the dedicated native head-only capture of the same local player ignore the visibility result; stop before the SuperCart projectile tail. Scope restored in finally; no changes to real Player.invis or shared native targets. Unsupported target/hook failure falls back to native map, never the retired generic marker.

Reuse native positions, scale, clipping and 84x84 head capture, native layer/dye pipeline. Black outer radius four and custom inner radius two (Manhattan, step two); destination-out removes the portrait mask from the outline so map remains visible through the interior. Force inner RGB alpha 255 at consumption; mask edges retain native coverage. Two lazy owned 84x84 color targets and a blend state, request-based scheduler, no CPU readback or extra player scan. State-specific request and ready identity prevent using a previous state's portrait; cached outline must match requested color, otherwise wait for the next prepared outline. First eligible frame may be blank; palette changes may briefly lack an outline during preparation. Only dedicated capture bypasses OTC equipment opacity, not native/remote paths. Retain native tooltip when present, local custom invisible label or visible name otherwise.

Restore owned render state, refuse unrelated active render targets, reset readiness on content loss/world transition, unregister and dispose on unload. Capture failure latches native fallback with warning. No assertion of zero overhead or support for all independent mod head layers. Exact target game build, GPU ring, hook installation, native state transitions and repeated reload/device reset require runtime evidence.

## Acceptance

r2a 8/8 and supplemental native IL 10/10 are previously accepted evidence, not this candidate's runtime acceptance. r2b never had target Build + Reload. r2c adds nine policy tests (71 total), two RGB pickers and visible opt-in; full new test execution pending. Validate both colors at defaults and changed RGB, save/reset/cancel, independent states/parent toggles, visible 100% vs invisible 20/55/100 and pulse, all map modes, native fallback, appearance/dyes, independent opacity master, zoom/pan/UI scale, remote privacy, life/world/reload, hook/log evidence. Inspect all eight native config pages and LMC eligible controls in EN/ZH, preserve previous accepted layout and no unverified colors trusted. All four HJSON candidates now intentionally changed; Build + Reload all four once for translation/package validation, accept only reviewed native HJSON changes using Localization Integrity V2. No release/version/API/schema change.

## VI-E disposition (2026-12-08)

Our Team r2c 40/40 accepted, including map appearance and both independent palettes; r2e historical 71/71 OTC policy verified. Map implementation unchanged through r2f. See final_global_audit.md for historical versus current evidence, exact supported assembly and joint verification requirements. No new target execution or universal compatibility claim.
