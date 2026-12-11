# Release metadata / 发行文档规范

Use `Opacity & Transparency Controller vX.Y.Z - Update theme` and the shared bilingual publication format. The current v4.1.3 notes are in [RELEASE_NOTES.md](../../RELEASE_NOTES.md); the package and in-game checks were accepted on 2026-12-11. See GitHub Releases for current availability. The preceding GitHub package is [v4.1.1](https://github.com/AnakinHuang/OpacityTransparencyController/releases/tag/v4.1.1). The maintainer confirmed v4.1.3 publicly downloadable on Workshop and the collection description updated on 2026-12-11. Historical archives retain their original wording and do not establish current availability.

现行 v4.1.3 编译包及实机专项验收于 2026-12-11 完成；上一 GitHub 编译包为 v4.1.1。维护者于 2026-12-11 确认工坊 v4.1.3 公开可下载及合集描述更新完成；GitHub 编译包状态见 Releases。历史归档保留原始口径，不代表当前发行状态。

| Version | Title | Notes |
| --- | --- | --- |
| v1.0.0 | Opacity & Transparency Controller v1.0.0 - Initial Stable Release | [Notes](v1.0.0.md) |
| v1.0.1 | Opacity & Transparency Controller v1.0.1 - Workshop Metadata & Visual Update | [Notes](v1.0.1.md) |
| v2.0.1 | Opacity & Transparency Controller v2.0.1 - Series Integration | [Notes](https://github.com/AnakinHuang/OpacityTransparencyController/blob/v2.0.1/RELEASE_NOTES.md) |
| v3.0.0 | Opacity & Transparency Controller v3.0.0 - Equipment Appearance & Diagnostics | [Archived notes](v3.0.0.md) |
| v4.1.1 | Opacity & Transparency Controller v4.1.1 - Series Consolidation | [Archived notes](v4.1.1.md) |
| v4.1.3 | Opacity & Transparency Controller v4.1.3 - Documentation & Publication Alignment (package accepted) | [Current notes](../../RELEASE_NOTES.md) |

## Historical release metadata / 历史发行元数据

Historical titles and notes may be corrected without changing historical tags or binaries. These commands are reference only, not part of the current release.

```powershell
gh release edit v1.0.0 --repo AnakinHuang/OpacityTransparencyController --title "Opacity & Transparency Controller v1.0.0 - Initial Stable Release" --notes-file docs/releases/v1.0.0.md
gh release edit v1.0.1 --repo AnakinHuang/OpacityTransparencyController --title "Opacity & Transparency Controller v1.0.1 - Workshop Metadata & Visual Update" --notes-file docs/releases/v1.0.1.md
```

## Repository About / 仓库简介

Opacity & Transparency Controller (OTC) - Selective visual control, independent opacity multipliers, classification, exclusions and local map portraits. Terraria / tModLoader 1.4.4. Client-only. EN/ZH. No extra mod dependencies.

Website: https://steamcommunity.com/sharedfiles/filedetails/?id=3850014669

Topics: `terraria`, `terraria-mod`, `tmodloader`, `tmodloader-mod` (existing additional topic: `tml`).

Repository About is separate from Git commits. Apply this version-neutral metadata via GitHub About or authenticated GitHub CLI:

```powershell
gh repo edit AnakinHuang/OpacityTransparencyController --description "Opacity & Transparency Controller (OTC) - Selective visual control, independent opacity multipliers, classification, exclusions and local map portraits. Terraria / tModLoader 1.4.4. Client-only. EN/ZH. No extra mod dependencies." --homepage "https://steamcommunity.com/sharedfiles/filedetails/?id=3850014669"
```

## Series presentation / 系列排版

Use the same bilingual heading order and semantic emoji in current publication documents. Workshop sibling rows: Steam Workshop (🎮) first, GitHub (💻) second, collection (🔗) above; canonical MSL, LMC, OTC, SBM, EVS order excluding self. Preserve individual slogans, warnings, credits, native identity, actual versions and historical evidence. Do not change binaries for page formatting.
