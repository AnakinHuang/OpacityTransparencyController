# Projectile & Effect Opacity Controller v1.0.0

**Your effects. Your control.**

First stable release for tModLoader 1.4.4. Client-only; no dependencies. MIT.

## Highlights

- First stable release: eight independent opacity controls, native sliders and numeric input (0–100%, step 1%).
- Client-only visual adjustments with immediate application after saving, optional manual classification and exclusions.
- English and Simplified Chinese localization; multiplayer and Calamity regression checks passed in the development baseline.
- Series-matched artwork, bilingual documentation and Workshop publishing resources.
- No changes to the tested rendering logic or configuration schema since v0.4.3.

## Installation

Download [ProjectileEffectOpacity.tmod](https://github.com/AnakinHuang/ProjectileEffectOpacity/releases/download/v1.0.0/ProjectileEffectOpacity.tmod), place it in the tModLoader Mods directory and enable it, or [subscribe on Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3850014669). See [README](README.md) for source build and configuration.

## Compatibility

Tested by the maintainer in single-player, multiplayer (including a server without this mod) and Calamity gameplay. Only your own screen is affected; other players do not need the mod. Damage, AI, collision, buffs and emitted light are not modified. Classification is heuristic: remote spawn sources may be missing, damaging accessory projectiles can count as orbitals, and zero-damage friendly tools can count as auras. Independent particles, equipment draw layers and custom rendering that bypasses GetAlpha may remain visible. Some special vanilla colors may differ below 100%; overlapping opacity mods can conflict. Universal compatibility is not guaranteed.

## 中文发布说明

**你的特效，由你掌控。**

- 首个正式版本：八项独立不透明度控制、原生滑动条及数值输入（0–100%，步进 1%）。
- 纯客户端视觉调整，保存后即时生效，支持手动分类及排除列表。
- 中英文双语支持，开发基线已通过联机及灾厄回归测试。
- 统一系列图标、双语文档及创意工坊发布资源。
- 与 v0.4.3 相比，不修改已测试的渲染逻辑或配置结构。

下载 [ProjectileEffectOpacity.tmod](https://github.com/AnakinHuang/ProjectileEffectOpacity/releases/download/v1.0.0/ProjectileEffectOpacity.tmod)，放入 tModLoader Mods 目录并启用，或直接在 [Steam 创意工坊订阅](https://steamcommunity.com/sharedfiles/filedetails/?id=3850014669)。已由维护者完成单人、多人联机（含未安装本模组的服务器）及灾厄环境测试。仅影响自己的画面，其他玩家无需安装。不修改伤害、AI、碰撞、Buff 或照明。分类采用近似判断：远端生成来源可能缺失，带伤害的饰品弹幕可能归入环绕物，无伤害友方工具可能归入光环。独立粒子、装备绘制层及绕过 GetAlpha 的自定义绘制可能仍然可见；低于 100% 时部分原版特殊颜色可能有所差异，同类透明度模组可能冲突。不保证兼容所有模组。

## Release verification / 发布验证

Development baseline: v0.4.3 (7714fcffe531caae75ab135011d19200f1bf4e9a); maintainer reported all v0.4.1 checks passed and subsequent icon rebuild succeeded. Final v1.0.0 Build + Reload, package inspection and Workshop subscription tests passed according to the maintainer. The annotated v1.0.0 tag points to db49d5df4dd54f270417929a36d9d8cb47254c04; the public [GitHub Release](https://github.com/AnakinHuang/ProjectileEffectOpacity/releases/tag/v1.0.0) and its 456,978-byte compiled asset were independently confirmed through GitHub metadata. Workshop publication and subscription verification were reported by the maintainer (Workshop ID 3850014669).

[Changelog](CHANGELOG.md) · [Review](docs/release-readiness.md) · [MIT License](LICENSE)
