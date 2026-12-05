# Projectile & Effect Opacity Controller v3.0.0 - Equipment Appearance & Diagnostics

**Your effects. Your control.**

*Sometimes, less is more.*

## ✨ What's new

- Native localized sections, separate wing and footwear opacity, mount item exclusions and read-only Opacity API v1.
- Expand to seventeen independent opacity controls: the original eight projectile categories, accessories/wings/footwear, head/body/leg armor and vanity, held weapons, mounts and grappling hooks (0-200%, step 1%, default 100%).
- Generic attached player draw-layer matching, including custom wings and held-item glow layers; optional final relative opacity pass (off by default).
- Add item-based equipment, weapon and mount exclusions, plus manual weapon and hook projectile types. Shared visual slots are preserved; existing manual projectile rules retain precedence.
- Add local Debug Mode (off by default), with muted rose, standalone [PEOC] headings and bounded first-observation reports.
- Cache resolved definition rules on native config changes; keep the native projectile preview, client-only operation and optional Live Mod Config scalar editing.

## 🇨🇳 中文更新日志

- 原生双语分区、独立翅膀及鞋靴倍率、坐骑物品排除和只读 Opacity API v1。
- 扩展至十七项独立不透明度控制：原八项弹幕分类、饰品、翅膀及鞋靴、头部/身体/腿部盔甲与时装、手持武器、坐骑及钩爪（0-200%，步进 1%，默认 100%）。
- 通用附属玩家绘制层识别，支持自定义翅膀及手持发光层；可选最终相对倍率（默认关闭）。
- 新增装备、武器及坐骑物品排除，以及武器、钩爪手动弹幕类型；共享外观槽一起保留，原有手动弹幕规则优先。
- 新增本地调试模式（默认关闭），柔和玫瑰粉色独占首行 [PEOC] 标识及限频的首次采样报告。
- 原生配置变化时刷新类型规则缓存；保留原生弹幕预览、纯客户端机制及可选 Live Mod Config 标量编辑。

## 🛠️ Compatibility / 兼容性

Client-only. Seventeen relative multipliers, 100% neutral. Standard registered equipment textures and known armor glow masks are supported; arbitrary custom layers, shader output and particles may differ. Native hidden skin is not reconstructed. Shared visual slots are excluded together. No new dependencies or packets. Native item picker for equipment, weapon and mount exclusions; animated enlarged previews remain projectile-only.

纯客户端，十七项相对倍率，100% 保留原样。支持注册装备纹理和已知盔甲发光层；自绘层、着色器及粒子可能不受影响。不会重绘被原版隐藏的皮肤。共享外观槽一起排除，装备列表使用原生物品选择器，放大动画预览仍仅用于弹幕列表。

[Technical review / 技术审查](docs/review-v3.0.0.md) / [Changelog / 更新日志](CHANGELOG.md) / [License / 许可](LICENSE)

Development candidate; final build, game tests, package and publication pending. / 开发候选版，待实机验证及发行。

[GitHub](https://github.com/AnakinHuang/ProjectileEffectOpacity) / [Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3850014669) / [Collection](https://steamcommunity.com/sharedfiles/filedetails/?id=3850056975)

Custom layer coverage is limited to recognized subtrees and textures. Hook chains are hidden at 0%, but partial chain opacity is not guaranteed. Final relative opacity is optional, off by default, and cannot resurrect hidden draws. Earlier candidate's combined equipment value now applies to accessories only; new armor/weapon/mount/hook controls default to 100%.

自绘层仅覆盖可识别子树和纹理。钩爪链条 0% 隐藏，中间倍率不保证；最终相对倍率默认关闭，不恢复已隐藏的绘制。旧候选版综合装备倍率现用于饰品，新倍率默认 100%。
