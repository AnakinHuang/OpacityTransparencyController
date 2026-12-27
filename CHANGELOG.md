# 📋 Changelog

## 5.1.2 - Keeping Effects in Sync

- Particle filters for Fargo's Souls, Mutant, Calamity and their crossover now check each effect separately. When one trail changes, the remaining filters keep working.
- The three Calamity aircraft, The Bee, the void field, Profaned Soul shields and the Zenith Armor guardian keep their controls across compatible updates. Custom projectile rules, exclusions and combat warnings still apply.

### 🇨🇳 中文更新日志

- 法狗魂灵、突变、灾厄及其联动的粒子控制会逐项检查。个别拖尾发生变化时，其他能识别的特效仍会跟随设置。
- 灾厄的三种战机、蜜蜂护符、虚空力场、神圣护盾和 Zenith Armor 的守卫会在绘制方式兼容时继续响应设置。自定义弹幕规则、排除名单和战斗预警保护照常生效。

[🧩 Compatibility / 模组兼容](https://github.com/AnakinHuang/OpacityTransparencyController/blob/main/docs/compatibility.md) / [🎨 Artwork / 美术设计](https://github.com/AnakinHuang/OpacityTransparencyController/blob/main/docs/artwork.md) / [🎮 Project Zenith / 天顶计划](https://steamcommunity.com/sharedfiles/filedetails/?id=3860534726)

## 5.1.1 - Clear Skies

- At 0% opacity, Calamity's Tactical Plague Jet, Cosmic Viper and Black Hawk now skip their spawn dust with both zero-opacity options on. This also clears the Viper's flight trail and missile bursts.
- With automatic compatibility on, their rockets and directly fired ammunition follow minion opacity. The same ammunition fired from your own gun keeps its usual setting. Custom projectile overrides and exclusions still apply.

### 🇨🇳 中文更新日志

- 同时开启两项零透明度优化后，将召唤物调至 0%，灾厄的战术瘟疫引擎、宙极毒蝰引擎和黑鹰就不会再留下出场尘埃。宙极毒蝰的飞行尾迹和导弹爆开的粒子也会隐藏。
- 开启自动适配后，战机的火箭和直接射出的子弹跟随召唤物不透明度。手持枪械发射同种子弹时，仍沿用原来的弹幕设置。自定义弹幕和排除名单继续生效。

[🧩 Compatibility / 模组兼容](https://github.com/AnakinHuang/OpacityTransparencyController/blob/main/docs/compatibility.md) / [🎨 Artwork / 美术设计](https://github.com/AnakinHuang/OpacityTransparencyController/blob/main/docs/artwork.md) / [🎮 Project Zenith / 天顶计划](https://steamcommunity.com/sharedfiles/filedetails/?id=3860534726)

## 5.1.0 - A Clear Line of Sight

- At 0%, skip drawing recognized player projectiles and supported equipment. Selected vanilla and Calamity emitters also skip new cosmetic particles. Active shots keep updating.
- Calamity's The Bee now follows the lower of the aura and projectile opacities. Give its trail a separate rule to keep it visible or hide it.
- Add a manual rule for the Zenith Stardust Dragon when Project Zenith follows OTC. Endogenesis beams, ice shards and flames follow Minions and can also be adjusted together.
- Combat cue protection keeps hostile projectiles at their native visibility by default. Exclusions still take priority. NPCs and unknown sources stay on their normal draw paths.
- Enable Follow OTC opacity in Project Zenith 1.3 to control the Apparition, blades, dragon and apparition whips. Manual whips and custom projectile groups keep their usual rules.
- Added support for Fargo's Souls, Mutant and the Calamity crossover. Hide player auras, orbitals and minions while keeping graze rings, boss warnings and building previews visible.
- At 0%, supported Fargo and Luminance effects skip cosmetic spawns or separate drawing passes. Partial opacity keeps the original effects active.

### 🇨🇳 中文更新日志

- 实际不透明度为 0% 时，跳过已识别的玩家弹幕和装备绘制。部分原版和灾厄特效还会跳过装饰粒子生成。弹幕照常更新。
- 灾厄蜜蜂护符的弹幕粒子跟随光环和弹幕中较低的不透明度，也能用手动规则单独保留或隐藏。
- 天顶计划开启联动后，可单独调节天顶星尘龙。源生寒晶的激光、冰片和火焰默认跟随召唤物，也可以一起单独调节。
- 战斗提示保护默认开启，保留敌方弹幕原有的可见度。排除名单仍然优先，NPC 和来源不明的效果保留原有绘制。
- 在天顶计划 1.3 中开启「跟随 OTC 透明度」，可调节神影、剑翼、天顶龙和神影鞭。手动挥鞭和自定义弹幕分组仍沿用原规则。
- 新增 Fargo 魂灵、突变和灾厄联动支持。可隐藏玩家光环、环绕物和仆从，保留擦弹圈、首领预警和施工预览。
- 不透明度为 0% 时，已适配的 Fargo 和 Luminance 特效会跳过装饰粒子生成或独立绘制。非零时仍正常运行。

[🧩 Compatibility / 模组兼容](https://github.com/AnakinHuang/OpacityTransparencyController/blob/main/docs/compatibility.md) / [🎨 Artwork / 美术设计](https://github.com/AnakinHuang/OpacityTransparencyController/blob/main/docs/artwork.md) / [🎮 Project Zenith / 天顶计划](https://steamcommunity.com/sharedfiles/filedetails/?id=3860534726)

## 5.0.2 - Clearer Views with Project Zenith

- The collection links now open Project Zenith on the Workshop. During a boss fight, try fading friendly minions and keeping enemy shots at 100%.
- Change the resting Apparition in Project Zenith local settings. Your OTC presets and custom projectile rules stay the same.

### 🇨🇳 中文更新日志

- 合集链接现可直达天顶计划工坊页。打 Boss 时，可以调淡己方召唤物，保留敌方弹幕 100% 的可见度。
- 常驻神影的外观可在天顶计划本地设置中调整。OTC 预设和自定义弹幕规则保持不变。

[🧩 Compatibility / 模组兼容](https://github.com/AnakinHuang/OpacityTransparencyController/blob/main/docs/compatibility.md) / [🎨 Artwork / 美术设计](https://github.com/AnakinHuang/OpacityTransparencyController/blob/main/docs/artwork.md) / [🎮 Project Zenith / 天顶计划](https://steamcommunity.com/sharedfiles/filedetails/?id=3860534726)

## 5.0.1 - Opacity Controls in Pictures

- See minions at 25%, accessory orbitals at 50% and separate rules for Ares and the Tesla aura.
- The guide explains how to edit a custom projectile list and fine-tune its opacity. Drawing rules and saved values are unchanged.

### 🇨🇳 中文更新日志

- 新图展示了 25% 的随从、50% 的饰品环绕特效，以及阿瑞斯和特斯拉电圈的独立规则。
- 补充了自定义弹幕列表的编辑和调整方法。绘制规则和已保存的数值保持不变。

[🧩 Compatibility / 模组兼容](https://github.com/AnakinHuang/OpacityTransparencyController/blob/main/docs/compatibility.md) / [🎨 Artwork / 美术设计](https://github.com/AnakinHuang/OpacityTransparencyController/blob/main/docs/artwork.md)

## 5.0.0 - Custom Projectile Opacity

- Want to fade just one summon? Add it to the custom projectile list and adjust its opacity separately. You can still use the orbital and aura groups.
- OTC now recognizes the glow from Nebula Star when tOptimization caches its texture.

### 🇨🇳 中文更新日志

- 只想把某个召唤物调淡？在手动分类里把它加到自定义弹幕列表，就能单独调这组的不透明度。环绕物、光环与护盾仍然可以分开调。
- 开启 tOptimization 的贴图缓存后，OTC 也能识别星云之核的发光层。

[🧩 Compatibility / 模组兼容](https://github.com/AnakinHuang/OpacityTransparencyController/blob/main/docs/compatibility.md) / [🎨 Artwork / 美术设计](https://github.com/AnakinHuang/OpacityTransparencyController/blob/main/docs/artwork.md)
[Special drawing support / 特殊绘制适配名单](https://github.com/AnakinHuang/OpacityTransparencyController/blob/main/docs/special_drawing_compatibility.md)

## 4.3.2 - Equipment Opacity in the Character List

- The character list now uses your in-game opacity settings for armor, vanity gear, accessories, wings and boots.
- Set your wings to 50% in OTC and they stay translucent in the preview. Gear hidden with EVS stays hidden.

### 🇨🇳 中文更新日志

- 角色选择界面现在也会沿用盔甲、时装、饰品、翅膀和鞋靴的不透明度设置。
- 比如在 OTC 里把翅膀调到 50%，选角色时也能看到半透明的翅膀。用 EVS 隐藏的装备仍然隐藏。

[🧩 Compatibility / 模组兼容](https://github.com/AnakinHuang/OpacityTransparencyController/blob/main/docs/compatibility.md) / [🎨 Artwork / 美术设计](https://github.com/AnakinHuang/OpacityTransparencyController/blob/main/docs/artwork.md)
[Special drawing support / 特殊绘制适配名单](https://github.com/AnakinHuang/OpacityTransparencyController/blob/main/docs/special_drawing_compatibility.md)

## 4.3.1 - Character and Map Visibility

- Set your character opacity from 0 to 200% in 5% steps while invisible. Try the default 65%, or set it to 0% and keep just the outline.
- Invisibility potions, Vortex stealth and Shroomite stealth now work with both the character controls and the map portrait.
- Pick an outline color for your character without changing your map portrait. Global sync and scaling leave character opacity alone.
- Adjust the Forbidden sign, Zenith shield and Gem Tech gems separately. One rule covers both the vanilla and Calamity signs.
- The manual Ares rule now covers the cannons, arms, connecting lines and chest piece together. Fade the mech to reveal your outfit, or adjust just the chest piece.
- The three Mini Profaned Guardians and their attacks follow minion opacity. You can adjust them separately from the shield, or set one value for the Profaned Soul Artifact without affecting the Crystal.
- The outline follows your character, armor and boots. Wings are on by default, held weapons are off. You can toggle each separately. Armor set effects stay out.
- If you use both EVS and OTC, EVS handles your character by default. You can switch to OTC in its Local Settings.

### 🇨🇳 中文更新日志

- 隐身时的人物不透明度可调到 0-200%，每次调 5%。可以先试试默认的 65%，想只留一圈描边就调到 0%。
- 喝隐身药水、开星璇套潜行，或穿蘑菇套站着不动时，人物和地图头像都能分别调节。
- 人物描边可以单独选颜色，不影响地图头像。全局同步和全局倍率也不会改动隐身人物的不透明度。
- 禁戒金箍、天顶护盾和天钻宝石可以分别调节。原版和灾厄的禁戒金箍共用一条规则。
- 阿瑞斯的手动规则现在能一起调整炮身、手臂、骨架连线和胸甲。调淡机甲就能看到原来的盔甲或时装，胸甲也可以单独调。
- 渎魂三守卫和攻击特效默认跟随召唤物，可以和护盾分开调。想只调渎魂神物，也有单独的规则，不影响神晶。
- 隐身时会勾勒人物、盔甲和鞋子的轮廓，套装特效不描边。翅膀和手持武器可以分别开关，默认只勾选翅膀。
- 同时装了 EVS 和 OTC 时，人物默认用 EVS 的设置。想用 OTC 的设置，可以在 OTC 的「本地设置」里切换。

[🧩 Compatibility / 模组兼容](https://github.com/AnakinHuang/OpacityTransparencyController/blob/main/docs/compatibility.md) / [🎨 Artwork / 美术设计](https://github.com/AnakinHuang/OpacityTransparencyController/blob/main/docs/artwork.md)

[Special drawing support / 特殊绘制适配名单](https://github.com/AnakinHuang/OpacityTransparencyController/blob/main/docs/special_drawing_compatibility.md)

## 4.3.0 - Special Drawing Compatibility

- Fade 20 supported special effects, including Ares's lines, Endogenesis, Nebulous Core, Tesla aura, Quiver of Nihility and Profaned shields.
- Automatic special drawing compatibility is on by default. Add manual rules to keep an effect original, follow a category or set an independent multiplier.
- Adjust armor set effects separately and add manual drawing-layer rules. Includes 18 appearance multipliers and 44 statistics rows.
- Simplified settings and bilingual tooltips. Existing settings carry over, with migration for non-default formal special drawing rules from development builds.

### 🇨🇳 中文更新日志

- 新增 20 个特殊绘制适配目标，包括阿瑞斯骨架、源生寒晶、星云之核、特斯拉电圈、虚无箭袋和渎魂护盾。
- 默认自动适配特殊绘制。想单独调某项特效时，可以添加手动规则，保留原样、跟随分类或设置独立倍率。
- 套装特效可以单独调节，绘制层也能手动指定规则。现有 18 项外观倍率及 44 项统计。
- 精简设置及中英文提示，沿用原有配置。开发版非默认的正式特殊绘制规则按迁移规则保留。

[🧩 Compatibility / 模组兼容](https://github.com/AnakinHuang/OpacityTransparencyController/blob/main/docs/compatibility.md) / [🎨 Artwork / 美术设计](https://github.com/AnakinHuang/OpacityTransparencyController/blob/main/docs/artwork.md)

[Special drawing support / 特殊绘制适配名单](https://github.com/AnakinHuang/OpacityTransparencyController/blob/main/docs/special_drawing_compatibility.md)

## 4.2.1 - Stable Maintenance Release

- Added notes on using OTC with Fargo's Souls, Calamity and Thorium after testing all three in game.
- Opacity settings and rendering behavior are unchanged.

### 🇨🇳 中文更新日志

- 补充了 OTC 搭配 Fargo's Souls、灾厄和瑟银的说明。三种搭配都已在游戏里试过。
- 透明度设置和绘制效果保持不变。

[🧩 Compatibility / 模组兼容](https://github.com/AnakinHuang/OpacityTransparencyController/blob/main/docs/compatibility.md) / [🎨 Artwork / 美术设计](https://github.com/AnakinHuang/OpacityTransparencyController/blob/main/docs/artwork.md)

## 4.2.0 - Refined Appearance Controls

- Choose Normal (default), Final relative or Force opacity from one menu. Upgrading keeps the behavior of your old settings.
- Turn on scaling before editing the multiplier. Turning it off preserves your multiplier and each individual opacity setting.
- Live Mod Config v4.2.0 follows the same rule when you edit the multiplier.
- English and Chinese tooltips explain drawing modes, attached effects and projectile groups, including performance costs and experimental risks.

### 🇨🇳 中文更新日志

- 普通模式（默认）、最终绘制和强制透明度现在从同一个菜单选择。升级后会沿用旧设置的实际效果。
- 开启整体倍率后才能修改倍率值。关闭时，倍率和每项不透明度都会保留。
- 在 Live Mod Config v4.2.0 中修改倍率也遵循相同规则。
- 中英文提示补充了绘制模式、附带特效和弹幕分类的用法，保留性能提醒和实验性功能的风险说明。

## 4.1.3 - Documentation & Publication Alignment

> Package and in-game checks accepted on 2026-12-11. / 编译包及实机专项验收于 2026-12-11 完成。

- Refine bilingual README, in-game and Workshop descriptions; align feature summaries, usage guidance, compatibility warnings and series links.
- Clarify selective visual control, requested-versus-rendered opacity and supported map portraits; retain performance and experimental rendering warnings.
- Add the original collection background to the README and organize shared artwork layers and fixed frame masters without changing image bytes. Preserve curated in-game screenshots.
- Align maintained API and release documentation, preserve historical evidence, and synchronize the shared Development Standard and publication checks. Remove the duplicate generated project; preserve the ProjectileEffectOpacity identity.
- Preserve the accepted gameplay behavior, configuration defaults, public APIs, multiplayer scope and Icon v3 artwork.

### 🇨🇳 中文更新日志

- 完善双语 README、游戏内简介及创意工坊描述，统一功能摘要、使用说明、兼容性警告与系列链接。
- 明确选择性视觉控制、请求倍率与实际绘制结果的区别及受支持的地图头像；保留性能与实验性绘制风险提示。
- 在 README 中引用原始合集背景，规范共享美术图层及固定边框母版的命名与归档，不改变图片字节；保留精选实机截图。
- 统一现行 API 与发行文档，保留历史验收证据，同步共享开发规范及发行检查。 移除重复生成的项目文件，保留 ProjectileEffectOpacity 内部身份。
- 保留已验收的游戏行为、配置默认值、公共 API、联机安装范围及 Icon v3 正式美术。

## 4.1.1 - Series Consolidation

- Consolidate 17 independent drawing controls, native precision input, four manual classification lists and four exclusions.
- Global synchronization and overall scaling cover 18 bases with independent limits and preserve the map/Status Buff switches.
- Independent local invisible and visible map portraits, RGB outlines and optional pulse on validated native builds; native fallback.
- Default-on Status Buff, 42 read-only statistics, independent statistics window and optional LMC/SBM integration; retain V1 and additive V2 contracts.
- Clarify relative/final/force rendering policies, warnings and requested-versus-observed values; unify native localization and Icon v3, curated screenshots and publication documents.

### 🇨🇳 中文更新日志

- 整合 17 项独立绘制控制、原生精确输入、四项手动分类及四项排除列表。
- 全局同步调整及整体倍率缩放涵盖 18 项基准值，各自保留范围，地图及状态 Buff 开关独立。
- 受验证的原生版本支持独立隐身与非隐身自身地图头像、RGB 描边及可选呼吸效果，不可用时保留原版行为。
- 默认开启状态 Buff、42 项只读统计、独立统计窗口及可选 LMC/SBM 联动；保留 V1 和增量式 V2 协议。
- 明确相对倍率、最终倍率及强制模式的风险与请求值/观察值区别；统一原生本地化、Icon v3、精选截图及发行文档。

## 3.0.0 - Equipment Appearance & Diagnostics

- Experimental absolute draw alpha override (default off) automatically selects the final pass and bypasses dyes on matched primary player records. Exclusions win; arbitrary shaders and independent draws are not universally controlled.
- Native localized sections, separate wing and footwear opacity, mount item exclusions and read-only Opacity API v1.
- Expand to seventeen independent opacity controls: the original eight projectile categories, accessories/wings/footwear, head/body/leg armor and vanity, held weapons, mounts and grappling hooks (0-200%, step 1%, default 100%).
- Generic attached player draw-layer matching, including custom wings and held-item glow layers; optional final relative opacity pass (off by default).
- Add item-based equipment, weapon and mount exclusions, plus manual weapon and hook projectile types. Shared visual slots are preserved; existing manual projectile rules retain precedence.
- Add local Debug Mode (off by default), with amethyst, standalone [OTC] headings and bounded first-observation reports.
- Cache resolved definition rules on native config changes; keep the native projectile preview, client-only operation and optional Live Mod Config scalar editing.

### 🇨🇳 中文更新日志

- 实验性绝对绘制 Alpha 覆盖（默认关闭）自动采用最终路径，并绕过匹配的玩家本体记录染料。排除优先；不保证控制任意 Shader 及独立绘制。
- 原生双语分区、独立翅膀及鞋靴倍率、坐骑物品排除和只读 Opacity API v1。
- 扩展至十七项独立不透明度控制：原八项弹幕分类、饰品、翅膀及鞋靴、头部/身体/腿部盔甲与时装、手持武器、坐骑及钩爪（0-200%，步进 1%，默认 100%）。
- 通用附属玩家绘制层识别，支持自定义翅膀及手持发光层；可选最终相对倍率（默认关闭）。
- 新增装备、武器及坐骑物品排除，以及武器、钩爪手动弹幕类型；共享外观槽一起保留，原有手动弹幕规则优先。
- 新增本地调试模式（默认关闭），紫水晶色独占首行 [OTC] 标识及限频的首次采样报告。
- 原生配置变化时刷新类型规则缓存；保留原生弹幕预览、纯客户端机制及可选 Live Mod Config 标量编辑。

## 2.0.1 - Series Integration

- Extend all eight independent relative rendering multipliers to 0-200%, step 1%, with 100% preserving native drawing and RGBA channels saturating at 255.
- Add enlarged animated projectile texture previews on hover in the three native definition pickers where available; no projectile simulation, AI or custom draw execution.
- Preserve config fields, default values, category precedence, exclusion lists and client-only operation; optional precise input and eligible scalar default restoration through [Live Mod Config](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384).
- Improve bilingual native configuration tooltips with readable line breaks.
- Consolidate series artwork, bilingual documentation, release checks and project links. Preserve MIT licensing and Fargo Team attribution; no additional mod dependencies.

### 🇨🇳 中文更新日志

- 八项独立相对绘制倍率扩展至 0-200%，步进 1%，100% 保留原生绘制，RGBA 通道达到 255 后饱和。
- 三个原生类型选择器在可用时提供悬停动画纹理放大预览，不模拟真实弹幕、不执行 AI 或自定义绘制。
- 保留配置字段、默认值、分类优先级、排除列表及纯客户端机制；可选通过 [Live Mod Config](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384) 精确输入及恢复符合条件的标量默认值。
- 优化中英文原生配置提示的分行显示，提升可读性。
- 统一系列图标、双语文档、发行检查及项目链接，保留 MIT 许可及 Fargo Team 署名，无额外前置依赖。

## 1.0.1 - Workshop Metadata & Visual Update

- Remove the incorrectly selected Translation category when republishing the existing Steam Workshop item.
- Add unified gold pixel-art borders to all three mod icons for consistent series branding.
- English and Simplified Chinese localization remains fully supported.
- No changes to projectile rendering, configuration schema, or client-only multiplayer behavior.

### 🇨🇳 中文更新日志

- 重新发布现有创意工坊项目时，移除误选的翻译模组（Translation）标签。
- 为三个规格的模组图标添加统一金色像素边框，完善系列化视觉设计。
- 完整保留英文及简体中文本地化支持。
- 弹幕渲染、配置结构及纯客户端联机机制保持不变。

## 1.0.0 - Initial Stable Release

- First stable release: eight independent opacity controls, native integer sliders (0-100%, step 1%).
- Client-only visual adjustments with immediate application after saving, optional manual classification and exclusions.
- English and Simplified Chinese localization; multiplayer and [Calamity](https://steamcommunity.com/sharedfiles/filedetails/?id=2824688072) regression checks passed in the development baseline.
- Series-matched artwork, bilingual documentation and Workshop publishing resources.
- No changes to the tested rendering logic or configuration schema since v0.4.3.

### 🇨🇳 中文更新日志

- 首个正式版本：八项独立不透明度控制、原生整数滑块（0-100%，步进 1%）。
- 纯客户端视觉调整，保存后即时生效，支持手动分类及排除列表。
- 中英文双语支持，开发基线已通过联机及[灾厄](https://steamcommunity.com/sharedfiles/filedetails/?id=2824688072)回归测试。
- 统一系列图标、双语文档及创意工坊发布资源。
- 与 v0.4.3 相比，不修改已测试的渲染逻辑或配置结构。

## 0.4.3

- Added mod icons and updated docs.

## 0.4.1

- Guard invalid projectile IDs and null override lists; preserve missing mod definitions.
- Return transparent directly at 0% without invoking custom color hooks.
- Document multiplayer classification limits, precedence and vanilla color approximation.
- Include Fargo MIT notice in packaged LICENSE; add root Git ignore rules.
- Record v0.4.0 acceptance results; v0.4.1 regression gate subsequently passed (our report).

## 0.4.0

- Fix case-sensitive localization namespace in English and Simplified Chinese filenames (`Mods`, not `mods`).
- Correct the Chinese mod display name while retaining the configuration title.
- Synchronize version metadata, add repository homepage and link existing screenshots.
- Preserve tested rendering and configuration code.
