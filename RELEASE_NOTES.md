# Projectile & Effect Opacity Controller v2.0.1 — Series Integration Candidate

**Your effects. Your control.**

- Extend all eight independent relative rendering multipliers to 0–200% (step 1%); 100% remains the exact native drawing path, channels saturate at 255.
- Add optional enlarged animated native projectile texture previews on hover in the three existing definition pickers; no projectile simulation or custom draw execution, native fallback on UI incompatibility.
- Preserve config names, default values, classification, exclusions, client-only behavior and Fargo MIT attribution.
- Prepare common series documentation and package exclusions. Final artwork and local regression still pending.

## 中文更新日志

- 八项相对绘制倍率扩大至 0–200%（步进 1%），100% 仍完全保留原生绘制，颜色通道达到 255 后饱和。
- 三个原生类型选择器增加可选悬停动画纹理放大预览，不生成弹幕、不执行 AI 或自定义绘制；内部 UI 不兼容时回退原生选择器。
- 保留配置字段、默认值、分类、排除优先级、纯客户端机制及 Fargo MIT 署名。
- 准备系列统一文档及打包规则；正式图标更新与本地回归待完成。

100% means normal drawing, not necessarily fully opaque pixels. 200% is a relative color multiplier, not an alpha above 1. Custom rendering, texture alpha and lighting may limit the result. Preview is an animated texture sample, not an actual effect simulation. Keep hostile projectiles visible. See [review](docs/review-v2.0.1.md).

100% 表示原始绘制，200% 表示相对颜色倍率，并非实际 Alpha 超过 1。纹理透明度、光照及自定义绘制可能限制效果。预览仅为动画纹理，不模拟实际特效。建议保留敌方弹幕可见性。

[Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3850014669) · [GitHub Releases](https://github.com/AnakinHuang/ProjectileEffectOpacity/releases)

Development candidate only; no new binary or Workshop update has been published.
