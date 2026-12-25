# Opacity & Transparency Controller v5.1.0 - A Clear Line of Sight

**Your effects. Your control.**

*Sometimes, less is more.*

## ✨ What's new

- At 0%, skip drawing recognized player projectiles and supported equipment. Selected vanilla and Calamity emitters also skip new cosmetic particles. Active shots keep updating.
- Calamity's The Bee now follows the lower of the aura and projectile opacities. Give its trail a separate rule to keep it visible or hide it.
- Add a manual rule for the Zenith Stardust Dragon when Project Zenith follows OTC. Endogenesis beams, ice shards and flames follow Minions and can also be adjusted together.
- Combat cue protection keeps hostile projectiles at their native visibility by default. Exclusions still take priority. NPCs and unknown sources stay on their normal draw paths.
- Enable Follow OTC opacity in Project Zenith 1.3 to control the Apparition, blades, dragon and apparition whips. Manual whips and custom projectile groups keep their usual rules.
- Added support for Fargo's Souls, Mutant and the Calamity crossover. Hide player auras, orbitals and minions while keeping graze rings, boss warnings and building previews visible.
- At 0%, supported Fargo and Luminance effects skip cosmetic spawns or separate drawing passes. Partial opacity keeps the original effects active.

## 🇨🇳 中文更新日志

- 实际不透明度为 0% 时，跳过已识别的玩家弹幕和装备绘制。部分原版和灾厄特效还会跳过装饰粒子生成。弹幕照常更新。
- 灾厄蜜蜂护符的弹幕粒子跟随光环和弹幕中较低的不透明度，也能用手动规则单独保留或隐藏。
- 天顶计划开启联动后，可单独调节天顶星尘龙。源生寒晶的激光、冰片和火焰默认跟随召唤物，也可以一起单独调节。
- 战斗提示保护默认开启，保留敌方弹幕原有的可见度。排除名单仍然优先，NPC 和来源不明的效果保留原有绘制。
- 在天顶计划 1.3 中开启「跟随 OTC 透明度」，可调节神影、剑翼、天顶龙和神影鞭。手动挥鞭和自定义弹幕分组仍沿用原规则。
- 新增 Fargo 魂灵、突变和灾厄联动支持。可隐藏玩家光环、环绕物和仆从，保留擦弹圈、首领预警和施工预览。
- 不透明度为 0% 时，已适配的 Fargo 和 Luminance 特效会跳过装饰粒子生成或独立绘制。非零时仍正常运行。

## 🛠️ Stability & Compatibility / 稳定性与兼容性

OTC runs on your client. Normal mode keeps the original appearance at 100%. Final relative can lower your frame rate. Force opacity may override transparency even at 100%, bypass dyes and change glows, fades or invisibility. Exclusions still apply. Unsupported custom effects, independent particles and emitted light may stay visible. Check enemy projectiles after using global controls.

OTC 只在自己的客户端生效。普通模式的 100% 保留原样。最终绘制可能降低帧率。强制透明度即使设为 100%，也可能覆盖原有透明度、跳过染料，影响发光、渐变或隐身效果。排除名单仍然有效，未适配的自定义特效、独立粒子和照明可能依旧可见。调整全局设置后，记得检查敌方弹幕是否还看得清。

[📸 In-game screenshots / 实机截图](https://github.com/AnakinHuang/OpacityTransparencyController/blob/main/docs/screenshots/README.md)

## 📦 Installation / 安装

[🎮 Steam Workshop / 创意工坊](https://steamcommunity.com/sharedfiles/filedetails/?id=3850014669) / [📦 Releases / 正式版本](https://github.com/AnakinHuang/OpacityTransparencyController/releases)

Subscribe on the Workshop or install the released `.tmod` on your client. No other mods are required. / 在创意工坊订阅，或在自己的客户端安装发行版 `.tmod`。无需其他前置模组。

[🎮 Project Zenith / 天顶计划](https://steamcommunity.com/sharedfiles/filedetails/?id=3860534726) / [🧩 Compatibility / 模组兼容](https://github.com/AnakinHuang/OpacityTransparencyController/blob/main/docs/compatibility.md) / [🎨 Artwork / 美术设计](https://github.com/AnakinHuang/OpacityTransparencyController/blob/main/docs/artwork.md)

[Special drawing support / 特殊绘制适配名单](https://github.com/AnakinHuang/OpacityTransparencyController/blob/main/docs/special_drawing_compatibility.md)
