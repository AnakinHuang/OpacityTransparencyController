# Publishing checklist / 发布清单

**Identity:** GitHub repository `OpacityTransparencyController`; tML source folder, namespace, project and package `ProjectileEffectOpacity`. Preserve existing Workshop 3850014669. Do not build or publish the abandoned renamed package.

1. Use the accepted integration commit; confirm build.txt matches the tested release version. Use the tModLoader 1.4.4 stable branch.
2. Build + Reload and verify no errors or warnings; inspect both languages, icon rendering, default/disabled settings, seventeen sliders, absolute-mode risk/default/fallback tests, equipment exclusions, debug reports and native tooltip normalization.
3. Inspect the generated ProjectileEffectOpacity.tmod: both MIT notices in LICENSE, both HJSON files, icons and description. Verify docs, IDE files, project files and previous .tmod files are excluded.
4. Publish via Workshop -> Develop Mods -> Publish. Use icon_workshop.png and the bilingual description_workshop.txt; verify changelog.txt appears as Change Notes. Review visibility and tags before confirming.
5. Create the matching version tag on the exact tested source commit and GitHub Release with RELEASE_NOTES.md; attach the exact tested ProjectileEffectOpacity.tmod. Do not publish an untested or stale binary.
6. Verify Workshop subscription/download on a clean installation; check the published version and description. Keep existing Workshop ID 3850014669; verify release asset links.

No server-side dependency or mod references should be declared. The mod is a client-side quality-of-life tool. Suggested Workshop tags: Quality of Life, Client-side (if available), English and Simplified Chinese where supported; use the actual publishing UI choices.

## Check the public text / 核对公开正文

Open [OTC on Steam](https://steamcommunity.com/sharedfiles/filedetails/?id=3850014669). Check the first line of the body in each language as well as the page title. The current copy covers 17 categories, 0-200% and client-only installation. Eight groups describe projectiles alone. The older public name belongs in release history. Keep `ProjectileEffectOpacity` as the internal identity.

打开条目 3850014669，分别看页面标题、英文正文首行和中文正文首行。正文应写明 17 项、0-200% 和仅客户端安装。八类只指弹幕。旧公开名称保留在历史记录中，内部名称仍用 `ProjectileEffectOpacity`。

## v1.0.0 publication record / 正式发布记录

- [Steam Workshop - 3850014669](https://steamcommunity.com/sharedfiles/filedetails/?id=3850014669)
- [GitHub Release v1.0.0](https://github.com/AnakinHuang/OpacityTransparencyController/releases/tag/v1.0.0)
- [Compiled v1.0.0 package](https://github.com/AnakinHuang/OpacityTransparencyController/releases/download/v1.0.0/ProjectileEffectOpacity.tmod)
- [Latest compiled package](https://github.com/AnakinHuang/OpacityTransparencyController/releases/latest/download/ProjectileEffectOpacity.tmod)
- Tagged source: `db49d5df4dd54f270417929a36d9d8cb47254c04`

The v1.0.0 checklist was completed; see [release readiness review](release_readiness.md) for verification scope.

The v2.0.1 checklist required both static checks, final package validation and a three-mod regression run before publication. See [development](development.md) and [final review](review_v2.0.1.md).
