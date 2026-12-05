# Projectile & Effect Opacity Controller v3.0.0 - Equipment Appearance & Diagnostics

**Your effects. Your control.**

*Sometimes, less is more.*

## ✨ What's new

- Add a ninth opacity control for registered armor, vanity and accessory appearances, including wings and standard armor glow masks (0–200%, step 1%, default 100%).
- Add an item-based equipment exclusion list; shared visual slots are preserved together. Existing projectile lists and priority remain separate.
- Add local Debug Mode (off by default), with violet, standalone [PEOC] headings and bounded first-observation reports.
- Cache resolved definition rules on native config changes; keep the native projectile preview, client-only operation and optional Live Mod Config scalar editing.

## 🇨🇳 中文更新日志

- 新增第九项不透明度控制：已注册的装备、盔甲、时装与饰品外观，包括翅膀及标准盔甲发光层（0–200%，步进 1%，默认 100%）。
- 新增基于物品的装备排除列表，共享外观槽一起保留；原弹幕列表及分类优先级保持独立。
- 新增本地调试模式（默认关闭），紫色独占首行 [PEOC] 标识及限频的首次采样报告。
- 原生配置变化时刷新类型规则缓存；保留原生弹幕预览、纯客户端机制及可选 Live Mod Config 标量编辑。

## 🛠️ Compatibility / 兼容性

Client-only. Nine relative multipliers, 100% neutral. Standard registered equipment textures and known armor glow masks are supported; arbitrary custom layers, shader output and particles may differ. Native hidden skin is not reconstructed. Shared visual slots are excluded together. No new dependencies or packets. Native item picker for equipment exclusions; animated enlarged previews remain projectile-only.

纯客户端，九项相对倍率，100% 保留原样。支持注册装备纹理和已知盔甲发光层；自绘层、着色器及粒子可能不受影响。不会重绘被原版隐藏的皮肤。共享外观槽一起排除，装备列表使用原生物品选择器，放大动画预览仍仅用于弹幕列表。

[Technical review / 技术审查](docs/review-v3.0.0.md) / [Changelog / 更新日志](CHANGELOG.md) / [License / 许可](LICENSE)

Development candidate; final build, game tests, package and publication pending. / 开发候选版，待实机验证及发行。

[GitHub](https://github.com/AnakinHuang/ProjectileEffectOpacity) / [Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3850014669) / [Collection](https://steamcommunity.com/sharedfiles/filedetails/?id=3850056975)
