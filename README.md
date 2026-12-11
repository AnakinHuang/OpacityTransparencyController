<div align="center">

<img src="icon.png" width="80" alt="Opacity & Transparency Controller icon">

<h1 align="center"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/assets/opacity_transparency_controller/title_dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/assets/opacity_transparency_controller/title_light.svg"><img src="docs/assets/opacity_transparency_controller/title_light.svg" width="752" alt="Opacity &amp; Transparency Controller 透明度控制器"></picture></h1>

<picture><source media="(prefers-color-scheme: dark)" srcset="docs/assets/opacity_transparency_controller/slogan_dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/assets/opacity_transparency_controller/slogan_light.svg"><img src="docs/assets/opacity_transparency_controller/slogan_light.svg" alt="Your effects. Your control."></picture>

**你的特效，由你掌控。**  
*Sometimes, less is more.*

![Source version](https://img.shields.io/badge/version-v4.2.0-BDA3F5) ![tModLoader](https://img.shields.io/badge/tModLoader-1.4.4-blue) [![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

<img src="icon_workshop.png" width="360" alt="Opacity & Transparency Controller artwork">

[🎮 Steam Workshop / 创意工坊](https://steamcommunity.com/sharedfiles/filedetails/?id=3850014669) / [📦 Releases / 正式版本](https://github.com/AnakinHuang/OpacityTransparencyController/releases) / [💬 Issues / 问题反馈](https://github.com/AnakinHuang/OpacityTransparencyController/issues) / [🧩 Collection / 合集](https://steamcommunity.com/sharedfiles/filedetails/?id=3850056975)

[English](#english) / [简体中文](#simplified-chinese) / [Screenshots / 游戏截图](#screenshots)

</div>

<a id="english"></a>
<a name="why-this-mod"></a>

## 🌐 English

### 💡 Why we made this mod

In late-game [Calamity](https://steamcommunity.com/sharedfiles/filedetails/?id=2824688072) and other large modpacks, summons, pets, orbiting accessories and projectiles can obscure enemies and incoming attacks. We wanted clearer combat without giving up equipment or summons. Adjust how supported effects are drawn, not what they do. Keep the effects that matter visible while reducing visual clutter from the rest; independent categories and exclusions let you choose rather than apply one blanket opacity setting.

### ✨ Features

- **Independent appearance:** 17 draw multipliers (0-200%, default 100%, step 1%) for projectile categories, armor and vanity, accessories, wings, footwear, held weapons, mounts and grappling hooks.
- **Global control:** Synchronize all 18 base values (17 draw multipliers plus invisible portrait) or scale them without overwriting the saved bases. Separate master switch for drawing adjustments.
- **Local map portraits:** See your own native head portrait while invisible; independent visible-state override, custom RGB outlines and optional invisible portrait pulse on supported builds.
- **Flexible classification:** Four manual projectile lists, equipment/weapon/mount and projectile exclusions, optional attached-layer control and best-effort animated picker previews.
- **Rendering policy:** Three drawing modes: Normal (default), Final relative (performance warning) and Force opacity (experimental).
- **Statistics and integration:** Default-on native Status Buff, independent movable statistics window, 42 read-only statistics, optional LMC scalar editing/read-only panels and SBM Status Panel integration. Existing Opacity V1 API retained.
- **Quality of life:** Native precise input, bilingual tooltips, optional welcome guide and bounded opt-in local diagnostics. Client-only; no additional mod dependencies.

### 🎮 Getting started

Open Mod Configuration -> Opacity & Transparency Controller -> Opacity settings. Start with the ordinary relative mode. At 100% the multiplier is neutral; 0% hides supported draws, 50% halves their draw-color multiplier and values above 100% amplify supported colors up to saturation. Keep hostile projectile visibility in mind when using global controls. These are requested draw multipliers, not measured pixel alpha.

| Control | Default | Range / behavior |
| --- | --- | --- |
| Opacity master | On | Drawing adjustments only; map and Status Buff have independent switches |
| 17 drawing categories | 100% | 0-200%, step 1% |
| Global synchronization | Off; 100% | Writes 18 bases, each clamped to its own range; individual edit exits sync |
| Overall scaling | Off; 100% | 0-200%, step 1%; editable only when enabled; bases unchanged |
| Invisible map portrait | On; 55% interior | 20-100%, step 1%; outline on, #BDA3F5 inner color, pulse off |
| Visible map portrait override | Off | Full-opacity portrait, black outer / #FFFFFF inner outline; independent of invisible setting |
| Attached draw layers | On | Include supported children of wings, held items and mounts |
| Appearance drawing mode | Normal | Final relative or Force opacity; subject to availability and warnings |

The eight projectile categories are minions/sentries, pets, light pets, own friendly projectiles, other players' friendly projectiles, accessory orbitals, aura/shield projectiles and hostile projectiles. The other nine controls are head/body/leg armor and vanity, accessories, wings, footwear, held weapons, mounts and hooks. Use native manual classification and exclusions for supported custom effects; exclusions take priority. Save to apply without a reload.

Right-click the Status Buff to toggle statistics or bind the print/toggle shortcuts in Controls. The Buff waits for a free native slot, grants no gameplay bonuses and is independent of the opacity master. With [Live Mod Config](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384), eligible scalars can be edited live and registered statistics viewed read-only. Complex lists and unregistered custom RGB editors remain native in Safe mode.

### 🛠️ Stability & Compatibility

- **Relative mode:** Affects supported drawing colors only, not damage, AI, collision, Buffs, emitted light or equipment function. 101-200% does not mean alpha above 100%. Other mods, lighting, blend state and shaders can change the visible result.
- **Performance warning - Prefer final opacity pass / invisible portrait pulse:** Both default off. Final relative opacity runs after native hook dispatch where available; it cannot restore missing draws or control independent drawing. Both options may affect performance.
- **Use at your own risk - Force absolute opacity:** Default off. Replaces recognized draw alpha even at 100%, caps alpha above 100% while amplifying RGB, and bypasses dye shaders on matched primary player records. Can disrupt glow, dyes, invisibility and fades; exclusions win. Automatically selects the final path when available; otherwise falls back to relative mode.
- **Map portraits:** Living local non-ghost player only, based on actual native invisibility. Minimap, overlay and fullscreen map use the supported native-head capture; visible override includes self on the overlay map. No remote-player reveal, world invisibility change or gameplay/network change. Exact reviewed game assembly and hook validation are required; unsupported builds or capture failures retain native behavior. No arbitrary shader-only invisibility support. See [map implementation and historical review](docs/invisible_self_map.md).
- **Compatibility limits:** Classification is heuristic; remote spawn provenance can be missing. Independent particles, custom shaders and unsupported draw layers may remain visible. Hidden skin/hair is not reconstructed. Native hook chains hide at 0%; intermediate opacity is not guaranteed. Other opacity mods may conflict. Statistics and APIs report configuration, effective requests and observed hook/cache availability, not final GPU alpha. No universal compatibility or zero-overhead claim.

Client-only: other players and the server need not install OTC. No custom network packets or additional mod dependencies.

<a id="simplified-chinese"></a>
<a name="中文介绍"></a>

## 🇨🇳 简体中文

**你的特效，由你掌控。**  
*有时候，少一点反而更好。*

### 💡 开发初衷

在[灾厄](https://steamcommunity.com/sharedfiles/filedetails/?id=2824688072)等大型整合包后期，召唤物、宠物、饰品环绕物与弹幕常遮挡敌人及来袭攻击。我们希望不舍弃装备或召唤物，也能拥有更清晰的战斗画面。调整受支持特效的绘制方式，而非改变其功能。通过独立分类及排除规则，保留重要特效的可见性并减少其他视觉干扰，无需对所有特效使用同一个倍率。

### ✨ 主要功能

- **独立外观控制：** 17 项绘制倍率（0-200%，默认 100%，步长 1%），涵盖弹幕分类、盔甲与时装、饰品、翅膀、鞋靴、手持武器、坐骑和钩爪。
- **全局控制：** 同步 18 项基准值（17 项绘制倍率及隐身头像），或在保留已保存基准的前提下进行整体倍率缩放。不透明度绘制调整拥有独立总开关。
- **自身地图头像：** 在受支持的版本中，隐身时显示自身原生头像；非隐身地图覆盖独立可选，支持自定义 RGB 描边和可选隐身头像呼吸效果。
- **灵活分类：** 四项手动弹幕列表，装备、武器、坐骑及弹幕排除，可选附属绘制层控制及尽力提供的动画纹理预览。
- **绘制策略：** 三种绘制模式：普通模式（默认）、最终绘制（性能警告）、强制透明度（实验性）。
- **统计及联动：** 默认开启的原生状态 Buff、独立可移动统计窗口、42 项只读统计、可选 LMC 标量编辑与只读面板及 SBM 状态面板联动，保留 Opacity V1 协议。
- **体验优化：** 原生精确输入、双语悬停提示、可选欢迎语及默认关闭的有界本地诊断。纯客户端，无额外前置依赖。

### 🎮 使用方式

进入模组配置 -> 透明度控制器 -> 不透明度设置。建议先使用普通相对倍率。100% 为中性倍率，0% 隐藏受支持的绘制，50% 将绘制颜色倍率减半，高于 100% 时增强受支持的颜色直至饱和。使用全局控制时注意保留敌方弹幕可见性。这些是请求的绘制倍率，不是测量得到的像素 Alpha。

| 设置 | 默认值 | 范围及行为 |
| --- | --- | --- |
| 不透明度控制总开关 | 开启 | 仅控制绘制调整；地图头像及状态 Buff 拥有独立开关 |
| 17 项绘制分类 | 100% | 0-200%，步长 1% |
| 全局同步调整 | 关闭；100% | 写入 18 项基准值，各自保留范围；修改单项退出同步 |
| 整体倍率缩放 | 关闭；100% | 0-200%，步长 1%；开启后才可编辑，基准值不变 |
| 隐身地图头像 | 开启；本体 55% | 20-100%，步长 1%；描边开启，内描边 #BDA3F5，呼吸效果关闭 |
| 非隐身地图头像覆盖 | 关闭 | 全不透明头像，黑色外描边及 #FFFFFF 内描边，独立于隐身设置 |
| 附属绘制层控制 | 开启 | 包含受支持的翅膀、手持物品及坐骑子绘制层 |
| 外观绘制模式 | 普通模式 | 可选最终绘制或强制透明度，受兼容性及风险提示约束 |

八项弹幕分类：召唤物与哨兵、普通宠物、光照宠物、自己的友方弹幕、其他玩家友方弹幕、饰品环绕物、光环与护盾弹幕、敌方弹幕。其他九项分别为头部、身体、腿部盔甲与时装、饰品、翅膀、鞋靴、手持武器、坐骑及钩爪。自定义特效可通过原生手动分类与排除列表辅助识别，排除规则优先。保存即时生效，无需重载。

右键状态 Buff 切换统计窗口，或在控制设置绑定输出及切换统计窗口快捷键。状态 Buff 等待原生空闲栏位，不提供额外属性，独立于不透明度总开关。通过 [Live Mod Config](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384) 可实时编辑符合条件的标量设置并查看已注册的只读统计；安全模式下复杂列表及未注册自定义 RGB 控件仍在原生设置中编辑。

### 🛠️ 稳定性与兼容性

- **相对倍率：** 仅影响受支持绘制颜色，不改变伤害、AI、碰撞、Buff、照明或装备功能。101-200% 并非 Alpha 超过 100%。其他模组、光照、混合状态及 Shader 均可能影响实际画面。
- **性能警告 - 优先应用最终倍率 / 隐身头像呼吸效果：** 均默认关闭。最终相对倍率在可用时于原生 Hook 调度之后应用，不能恢复缺失绘制或控制独立自绘；两项设置均可能影响性能。
- **后果自负 - 强制绝对不透明度：** 默认关闭。即使 100% 也覆盖已识别绘制的 Alpha，高于 100% 时仅增强 RGB、Alpha 仍受上限限制；已识别的玩家本体绘制记录绕过染料 Shader。可能破坏发光、染料、隐身与渐变，排除规则优先。可用时自动采用最终倍率路径，否则回退相对倍率。
- **地图头像：** 仅针对存活且非幽灵的本地玩家，以实际原生隐身状态为依据。受支持的原生头像捕获适用于小地图、覆盖地图及全屏地图，开启非隐身覆盖时覆盖地图也显示自身头像。不揭示其他玩家，不改变世界隐身、游戏机制或网络。要求精确已审查的游戏程序集及 Hook 验证，版本不支持或捕获失败时保留原版地图行为。不支持任意仅由 Shader 实现的隐身。参阅[地图实现与历史审查](docs/invisible_self_map.md)。
- **兼容性限制：** 分类为近似判断，远端生成来源可能缺失；独立粒子、自定义 Shader 和不受支持的绘制层可能仍可见。不重绘隐藏皮肤或头发。原版钩爪链条在 0% 隐藏，中间倍率不保证。同类透明度模组可能冲突。统计及 API 展示配置、有效请求值和实际观察到的 Hook/缓存可用性，并非最终 GPU Alpha。不保证兼容所有模组或零性能开销。

纯客户端：其他玩家及服务器无需安装 OTC，无自定义网络包或额外前置依赖。

<a id="screenshots"></a>

## 📸 Screenshots / 游戏截图

> These real in-game captures retain the original Icon v2 appearance. Current approved artwork uses Icon v3; historical screenshots are preserved without retouching. / 真实实机截图保留拍摄时的 Icon v2 外观，现行正式美术采用 Icon v3；历史截图保留原样，不进行修饰。

Real in-game captures from the accepted core. Paired images show the same feature, not necessarily identical settings or scenes; they are not controlled before/after comparisons. / 已验收核心的真实实机画面；双语组展示同类功能，不一定采用相同设置或场景，并非严格前后对照。

### Minion opacity and in-game effects / 召唤物不透明度与实机效果

| English | 简体中文 |
| --- | --- |
| <img src="docs/screenshots/screenshot_minion_opacity_example_en.png" width="420" alt="Minion opacity and in-game effects"> | <img src="docs/screenshots/screenshot_minion_opacity_example_zh.png" width="420" alt="召唤物不透明度与实机效果"> |

### Local map portraits and outlines / 自身地图头像与描边

| English | 简体中文 |
| --- | --- |
| <img src="docs/screenshots/screenshot_map_portrait_en.png" width="420" alt="Local map portraits and outlines"> | <img src="docs/screenshots/screenshot_map_portrait_zh.png" width="420" alt="自身地图头像与描边"> |

### Independent statistics and rendering policy / 独立统计窗口与绘制策略

| English | 简体中文 |
| --- | --- |
| <img src="docs/screenshots/screenshot_statistics_rendering_policy_en.png" width="420" alt="Independent statistics and rendering policy"> | <img src="docs/screenshots/screenshot_statistics_rendering_policy_zh.png" width="420" alt="独立统计窗口与绘制策略"> |

### Opacity Status Buff / 不透明度状态 Buff

| English | 简体中文 |
| --- | --- |
| <img src="docs/screenshots/screenshot_status_buff_en.png" width="420" alt="Opacity Status Buff"> | <img src="docs/screenshots/screenshot_status_buff_zh.png" width="420" alt="不透明度状态 Buff"> |

## 📦 Installation / 安装

- 🎮 [Steam Workshop / 创意工坊](https://steamcommunity.com/sharedfiles/filedetails/?id=3850014669) - subscribe and enable in tModLoader / 订阅并在 tModLoader 启用。
- 📦 [GitHub Releases / 正式版本](https://github.com/AnakinHuang/OpacityTransparencyController/releases) - install a matching published `.tmod` in the Mods folder / 下载已发行的对应版本并放入 Mods 目录。
- 🛠️ Source / 源码：place the source in `ModSources/ProjectileEffectOpacity` (the original native internal name, not the repository name), keep the native `tModLoader.targets`, then Workshop -> Develop Mods -> Build + Reload. / 将源码放入原有内部名称对应的目录，保留原生 targets 文件，构建并重载。
- Multiplayer / 联机：client-only; other players and the server need not install this mod / 纯客户端，其他玩家及服务器无需安装本模组。

## 📋 Changelog & documentation / 更新日志与文档

[CHANGELOG.md](CHANGELOG.md) / [Release notes / 发行说明](RELEASE_NOTES.md) / [Development Standard / 开发规范](docs/development_standard.md) / [Historical releases / 历史版本](docs/releases/README.md)

[Opacity API V1 / 不透明度协议](docs/api_opacity_v1.md) / [Statistics V2 / 统计协议](docs/api_statistics_v2.md) / [HUD & Statistics V1](docs/api_public_v1.md) / [Map portrait implementation / 地图头像实现](docs/invisible_self_map.md) / [Screenshot archive / 截图归档](docs/screenshots/README.md)

## 🧩 Anakin's QoL Collection / 同系列模组

<div align="center">

<a href="https://steamcommunity.com/sharedfiles/filedetails/?id=3850056975"><img src="docs/assets/collection/background/background.png" width="720" alt="Anakin's QoL Collection artwork / 模组合集美术"></a>

**Your game. Your control. / 你的游戏，由你掌控。**

*Five independent quality-of-life mods. One consistent experience.*  
*五个独立的体验优化模组，一套统一的游玩体验。*

[🎮 View the collection / 查看合集](https://steamcommunity.com/sharedfiles/filedetails/?id=3850056975)

</div>

- <img src="docs/assets/movement_speed_limiter/icon_small.png" width="30" height="30" alt="MovementSpeedLimiter icon"> <picture><source media="(prefers-color-scheme: dark)" srcset="docs/assets/movement_speed_limiter/title_dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/assets/movement_speed_limiter/title_light.svg"><img src="docs/assets/movement_speed_limiter/title_light.svg" width="316" height="30" alt="Movement Speed Limiter 移动速度限制器"></picture> - [🎮 Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3849511589) / [💻 GitHub](https://github.com/AnakinHuang/MovementSpeedLimiter)
- <img src="docs/assets/live_mod_config/icon_small.png" width="30" height="30" alt="LiveModConfig icon"> <picture><source media="(prefers-color-scheme: dark)" srcset="docs/assets/live_mod_config/title_dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/assets/live_mod_config/title_light.svg"><img src="docs/assets/live_mod_config/title_light.svg" width="243" height="30" alt="Live Mod Config 模组实时配置器"></picture> - [🎮 Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384) / [💻 GitHub](https://github.com/AnakinHuang/LiveModConfig)
- <img src="docs/assets/summon_buff_manager/icon_small.png" width="30" height="30" alt="SummonBuffManager icon"> <picture><source media="(prefers-color-scheme: dark)" srcset="docs/assets/summon_buff_manager/title_dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/assets/summon_buff_manager/title_light.svg"><img src="docs/assets/summon_buff_manager/title_light.svg" width="331" height="30" alt="Summon &amp; Buff Manager 召唤与Buff管理器"></picture> - [🎮 Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3854022157) / [💻 GitHub](https://github.com/AnakinHuang/SummonBuffManager)
- <img src="docs/assets/equipment_vanity_switch/icon_small.png" width="30" height="30" alt="EquipmentVanitySwitch icon"> <picture><source media="(prefers-color-scheme: dark)" srcset="docs/assets/equipment_vanity_switch/title_dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/assets/equipment_vanity_switch/title_light.svg"><img src="docs/assets/equipment_vanity_switch/title_light.svg" width="349" height="30" alt="Equipment &amp; Vanity Switch 装备与时装切换器"></picture> - [🎮 Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3854015368) / [💻 GitHub](https://github.com/AnakinHuang/EquipmentVanitySwitch)

All five mods are independently usable; integrations are optional. / 五个模组均可独立使用，联动为可选功能。

## 💬 Feedback & credits / 反馈与致谢

[GitHub Issues](https://github.com/AnakinHuang/OpacityTransparencyController/issues). Thanks to the tModLoader community and Fargo Team ([Fargo's Mutant Mod](https://steamcommunity.com/sharedfiles/filedetails/?id=2570931073)) for inspiration and the MIT-licensed projectile color calculation adapted from FargoGlobalProjectile.GetAlpha. / 感谢 tModLoader 社区及 Fargo Team 带来的启发与 MIT 开源弹幕颜色计算实现。See [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md) / 详见第三方声明。

## 📜 License / 开源协议

[MIT License](LICENSE) / [Third-party notices / 第三方声明](THIRD_PARTY_NOTICES.md).

---

<div align="center">

**Made for players who want to enjoy Terraria with a clearer view.**

献给每一位希望拥有更清晰泰拉瑞亚战斗画面的玩家。

</div>
