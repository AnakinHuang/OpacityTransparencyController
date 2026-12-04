# Changelog

## 2.0.1 — Series Integration Candidate

- Extend all eight independent relative rendering multipliers to 0–200% (step 1%); 100% remains the exact native drawing path, channels saturate at 255.
- Add optional enlarged animated native projectile texture previews on hover in the three existing definition pickers; no projectile simulation or custom draw execution, native fallback on UI incompatibility.
- Preserve config names, default values, classification, exclusions, client-only behavior and Fargo MIT attribution.
- Prepare common series documentation and package exclusions. Final artwork and local regression still pending.

### 中文更新日志

- 八项相对绘制倍率扩大至 0–200%（步进 1%），100% 仍完全保留原生绘制，颜色通道达到 255 后饱和。
- 三个原生类型选择器增加可选悬停动画纹理放大预览，不生成弹幕、不执行 AI 或自定义绘制；内部 UI 不兼容时回退原生选择器。
- 保留配置字段、默认值、分类、排除优先级、纯客户端机制及 Fargo MIT 署名。
- 准备系列统一文档及打包规则；正式图标更新与本地回归待完成。

## 1.0.1 — Workshop Metadata & Visual Update

- Remove the incorrectly selected Translation category when republishing the existing Steam Workshop item.
- Add unified gold pixel-art borders to all three mod icons for consistent series branding.
- English and Simplified Chinese localization remains fully supported.
- No changes to projectile rendering, configuration schema, or client-only multiplayer behavior.

### 中文更新日志

- 重新发布现有创意工坊项目时，移除误选的翻译模组（Translation）标签。
- 为三个规格的模组图标添加统一金色像素边框，完善系列化视觉设计。
- 完整保留英文及简体中文本地化支持。
- 弹幕渲染、配置结构及纯客户端联机机制保持不变。

## 1.0.0 — Initial Stable Release

- First stable release: eight independent opacity controls, native sliders and numeric input (0–100%, step 1%).
- Client-only visual adjustments with immediate application after saving, optional manual classification and exclusions.
- English and Simplified Chinese localization; multiplayer and Calamity regression checks passed in the development baseline.
- Series-matched artwork, bilingual documentation and Workshop publishing resources.
- No changes to the tested rendering logic or configuration schema since v0.4.3.

### 中文更新日志

- 首个正式版本：八项独立不透明度控制、原生滑动条及数值输入（0–100%，步进 1%）。
- 纯客户端视觉调整，保存后即时生效，支持手动分类及排除列表。
- 中英文双语支持，开发基线已通过联机及灾厄回归测试。
- 统一系列图标、双语文档及创意工坊发布资源。
- 与 v0.4.3 相比，不修改已测试的渲染逻辑或配置结构。

## 0.4.3

- Added mod icons and updated docs.

## 0.4.1

- Guard invalid projectile IDs and null override lists; preserve missing mod definitions.
- Return transparent directly at 0% without invoking custom color hooks.
- Document multiplayer classification limits, precedence and vanilla color approximation.
- Include Fargo MIT notice in packaged LICENSE; add root Git ignore rules.
- Record v0.4.0 acceptance results; v0.4.1 regression gate subsequently passed (maintainer report).

## 0.4.0

- Fix case-sensitive localization namespace in English and Simplified Chinese filenames (`Mods`, not `mods`).
- Correct the Chinese mod display name while retaining the configuration title.
- Synchronize version metadata, add repository homepage and link existing screenshots.
- Preserve tested rendering and configuration code.
