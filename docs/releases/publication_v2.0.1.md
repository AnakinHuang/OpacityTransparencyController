# Opacity & Transparency Controller v2.0.1 - Series Integration

# Opacity & Transparency Controller v2.0.1 - Series Integration

**Your effects. Your control.**

*Sometimes, less is more.*

## ✨ What's new

- Extend all eight independent relative rendering multipliers to 0-200%, step 1%, with 100% preserving native drawing and RGBA channels saturating at 255.
- Add enlarged animated projectile texture previews on hover in the three native definition pickers where available; no projectile simulation, AI or custom draw execution.
- Preserve config fields, default values, category precedence, exclusion lists and client-only operation; optional precise input and eligible scalar default restoration through [Live Mod Config](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384).
- Improve bilingual native configuration tooltips with readable line breaks.
- Consolidate series artwork, bilingual documentation, release checks and project links. Preserve MIT licensing and Fargo Team attribution; no additional mod dependencies.

## 🇨🇳 中文更新日志

- 八项独立相对绘制倍率扩展至 0-200%，步进 1%，100% 保留原生绘制，RGBA 通道达到 255 后饱和。
- 三个原生类型选择器在可用时提供悬停动画纹理放大预览，不模拟真实弹幕、不执行 AI 或自定义绘制。
- 保留配置字段、默认值、分类优先级、排除列表及纯客户端机制；可选通过 [Live Mod Config](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384) 精确输入及恢复符合条件的标量默认值。
- 优化中英文原生配置提示的分行显示，提升可读性。
- 统一系列图标、双语文档、发行检查及项目链接，保留 MIT 许可及 Fargo Team 署名，无额外前置依赖。

## 🛠️ Compatibility / 兼容性

Client-only; neither other players nor servers need Opacity & Transparency Controller. No gameplay state or emitted light is changed. Classification is heuristic; remote spawn sources can be unavailable. Particles, equipment layers and custom rendering bypassing GetAlpha may remain visible; overlapping opacity hooks may conflict. Keep hostile projectiles visible. Universal compatibility is not guaranteed. 200% is a relative draw-color multiplier, not absolute alpha above 100%. Texture previews are not full effect simulations.

纯客户端，其他玩家及服务器无需安装 Opacity & Transparency Controller。不修改游戏状态或照明。分类为近似判断，远端生成来源可能缺失；独立粒子、装备绘制层及绕过 GetAlpha 的自定义绘制可能仍可见，同类透明度 Hook 可能冲突。建议保留敌方弹幕可见性。不保证兼容所有模组。 200% 为相对绘制颜色倍率，并非绝对 Alpha 超过 100%；预览不是完整特效模拟。

[Technical review / 技术审查](https://github.com/AnakinHuang/OpacityTransparencyController/blob/v2.0.1/docs/review-v2.0.1.md) / [Third-party notices / 第三方署名](https://github.com/AnakinHuang/OpacityTransparencyController/blob/v2.0.1/THIRD-PARTY-NOTICES.md)

## 📦 Installation / 安装

- 🎮 [Steam Workshop / 创意工坊](https://steamcommunity.com/sharedfiles/filedetails/?id=3850014669) - subscribe and enable the mod / 订阅后启用模组。
- 📦 [OpacityTransparencyController.tmod / 编译包](https://github.com/AnakinHuang/OpacityTransparencyController/releases/download/v2.0.1/OpacityTransparencyController.tmod) - install the matching version manually / 手动安装对应版本。
- 🛠️ [Source and build instructions / 源码与构建说明](https://github.com/AnakinHuang/OpacityTransparencyController/tree/v2.0.1) - build from the matching source tag / 从对应源码标签构建。

## 🔗 Project links / 项目链接

[💻 GitHub](https://github.com/AnakinHuang/OpacityTransparencyController) / [📦 Releases / 正式版本](https://github.com/AnakinHuang/OpacityTransparencyController/releases) / [💬 Issues / 问题反馈](https://github.com/AnakinHuang/OpacityTransparencyController/issues) / [📋 Changelog / 更新日志](https://github.com/AnakinHuang/OpacityTransparencyController/blob/v2.0.1/CHANGELOG.md) / [📜 MIT License / 开源协议](https://github.com/AnakinHuang/OpacityTransparencyController/blob/v2.0.1/LICENSE)

[🧩 Anakin's QoL Collection / 同系列模组合集](https://steamcommunity.com/sharedfiles/filedetails/?id=3850056975)

Thanks to the tModLoader community and Fargo Team for inspiration and the MIT-licensed rendering approach. / 感谢 tModLoader 社区与 Fargo Team 带来的启发及 MIT 开源渲染实现。
