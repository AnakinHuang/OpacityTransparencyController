# Opacity & Transparency Controller v1.0.0 - Initial Stable Release

# Opacity & Transparency Controller v1.0.0 - Initial Stable Release

**Your effects. Your control.**

*Sometimes, less is more.*

## ✨ What's new

- First stable release: eight independent opacity controls with native integer sliders (0-100%, step 1%).
- Client-only visual changes applied after saving; optional manual classification and exclusions.
- English and Simplified Chinese localization, series artwork and bilingual publishing resources.
- We completed single-player, multiplayer and [Calamity](https://steamcommunity.com/sharedfiles/filedetails/?id=2824688072) regression acceptance; no rendering or config schema changes since v0.4.3.

## 🇨🇳 中文更新日志

- 首个正式版本：八项独立不透明度控制及原生整数滑块（0-100%，步进 1%）。
- 纯客户端视觉调整，保存后生效，支持手动分类及排除列表。
- 中英双语、系列图标及双语发布资源。
- 我们报告单人、联机及[灾厄](https://steamcommunity.com/sharedfiles/filedetails/?id=2824688072)回归验收通过；渲染及配置结构相较 v0.4.3 保持不变。

## 🛠️ Compatibility / 兼容性

Client-only; neither other players nor servers need Opacity & Transparency Controller. No gameplay state or emitted light is changed. Classification is heuristic; remote spawn sources can be unavailable. Particles, equipment layers and custom rendering bypassing GetAlpha may remain visible; overlapping opacity hooks may conflict. Keep hostile projectiles visible. Universal compatibility is not guaranteed. At 100% normal rendering is preserved; non-neutral vanilla colors may differ.

纯客户端，其他玩家及服务器无需安装 Opacity & Transparency Controller。不修改游戏状态或照明。分类为近似判断，远端生成来源可能缺失；独立粒子、装备绘制层及绕过 GetAlpha 的自定义绘制可能仍可见，同类透明度 Hook 可能冲突。建议保留敌方弹幕可见性。不保证兼容所有模组。 100% 保留原生绘制，低于 100% 时部分原版颜色可能不同。

## 📦 Installation / 安装

- 🎮 [Steam Workshop / 创意工坊](https://steamcommunity.com/sharedfiles/filedetails/?id=3850014669) - subscribe and enable the mod / 订阅后启用模组。
- 📦 [OpacityTransparencyController.tmod / 编译包](https://github.com/AnakinHuang/OpacityTransparencyController/releases/download/v1.0.0/OpacityTransparencyController.tmod) - install the matching version manually / 手动安装对应版本。
- 🛠️ [Source and build instructions / 源码与构建说明](https://github.com/AnakinHuang/OpacityTransparencyController/tree/v1.0.0) - build from the matching source tag / 从对应源码标签构建。

## 🔗 Project links / 项目链接

[💻 GitHub](https://github.com/AnakinHuang/OpacityTransparencyController) / [📦 Releases / 正式版本](https://github.com/AnakinHuang/OpacityTransparencyController/releases) / [💬 Issues / 问题反馈](https://github.com/AnakinHuang/OpacityTransparencyController/issues) / [📋 Changelog / 更新日志](https://github.com/AnakinHuang/OpacityTransparencyController/blob/v1.0.0/CHANGELOG.md) / [📜 MIT License / 开源协议](https://github.com/AnakinHuang/OpacityTransparencyController/blob/v1.0.0/LICENSE)

Thanks to the tModLoader community and Fargo Team for inspiration and the MIT-licensed rendering approach. / 感谢 tModLoader 社区与 Fargo Team 带来的启发及 MIT 开源渲染实现。
