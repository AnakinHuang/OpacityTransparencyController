# Publishing checklist / 发布清单

[Opacity & Transparency Controller](https://steamcommunity.com/sharedfiles/filedetails/?id=3850014669) · Workshop ID `3850014669` · [GitHub](https://github.com/AnakinHuang/OpacityTransparencyController)

## Before publishing

1. Check the version in `build.txt` and the tested package. Keep `ProjectileEffectOpacity` as the source folder, project, namespace and internal name. OTC runs on the client and requires no other mods.
2. Use the accepted `ProjectileEffectOpacity.tmod`. If a build input changes, rebuild on tModLoader 1.4.4 Stable, review errors and warnings and retest the affected features. Check both languages, defaults, exclusions, Force opacity and the last row of the special drawing selector.
3. Check both MIT notices in `LICENSE`, the two HJSON files, icons, description and changelog in the package. Keep development files and older packages out.
4. Tag the reviewed commit. Prepare the GitHub draft with `RELEASE_NOTES.md` and the accepted package. Verify its SHA-256.
5. Update the existing item through Workshop → Develop Mods → Publish. Check `icon_workshop.png`, `description_workshop.txt`, change notes, visibility and tags. Open the public page and check the title, both sections of the description and the collection entry. Verify the installed version on a clean subscription.
6. Publish the GitHub draft and verify the latest release and its download.

## 发布前检查

1. 核对 `build.txt` 与验收包的版本。源码目录、项目、命名空间和内部名称均保留 `ProjectileEffectOpacity`。只需客户端安装，无需前置模组。
2. 沿用已验收的 `ProjectileEffectOpacity.tmod`。打包内容有变化时，用 tModLoader 1.4.4 Stable 重新构建，检查错误和警告，复测受影响的功能。核对双语显示、默认设置、排除名单、强制透明度和特殊绘制选择器最后一行。
3. 确认包内有 `LICENSE` 中的两份 MIT 声明、两份 HJSON、图标、模组说明和更新日志。排除开发文件和旧包。
4. 给审查通过的提交打标签。用 `RELEASE_NOTES.md` 和验收包准备 GitHub 草稿，核对附件的 SHA-256。
5. 在创意工坊的模组开发菜单中更新原条目。核对 `icon_workshop.png`、`description_workshop.txt`、改动说明、可见性和标签。提交后打开公开页，检查标题、双语正文和合集条目，再通过干净订阅核对安装版本。
6. 发布 GitHub 草稿，核对最新版和下载文件。

## Public description / 公开正文

Check both headings on item `3850014669` against `description_workshop.txt`. The mod has 19 opacity categories (0-200%) and 29 [special drawing targets](special_drawing_compatibility.md). The invisible character and map portrait have separate controls.

打开条目 `3850014669`，对照 `description_workshop.txt` 检查中英文标题。19 项不透明度分类（0-200%）和 29 项[特殊绘制目标](special_drawing_compatibility.md)分开计数。隐身人物与地图头像可以分别设置。

## v1.0.0 publication record / 正式发布记录

- [Steam Workshop - 3850014669](https://steamcommunity.com/sharedfiles/filedetails/?id=3850014669)
- [GitHub Release v1.0.0](https://github.com/AnakinHuang/OpacityTransparencyController/releases/tag/v1.0.0)
- [Compiled v1.0.0 package](https://github.com/AnakinHuang/OpacityTransparencyController/releases/download/v1.0.0/ProjectileEffectOpacity.tmod)
- [Latest compiled package](https://github.com/AnakinHuang/OpacityTransparencyController/releases/latest/download/ProjectileEffectOpacity.tmod)
- Tagged source: `db49d5df4dd54f270417929a36d9d8cb47254c04`

The v1.0.0 checklist was completed; see [release readiness review](release_readiness.md) for verification scope.

The v2.0.1 checklist required both static checks, final package validation and a three-mod regression run before publication. See [development](development.md) and [final review](review_v2.0.1.md).
