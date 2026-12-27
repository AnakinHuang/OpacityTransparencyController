<div align="center">

<img src="icon.png" width="80" height="80" alt="Opacity & Transparency Controller icon">

<h1 align="center"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/assets/opacity_transparency_controller/title/dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/assets/opacity_transparency_controller/title/light.svg"><img src="docs/assets/opacity_transparency_controller/title/light.svg" width="752" alt="Opacity &amp; Transparency Controller 透明度控制器"></picture></h1>

<picture><source media="(prefers-color-scheme: dark)" srcset="docs/assets/opacity_transparency_controller/slogan/dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/assets/opacity_transparency_controller/slogan/light.svg"><img src="docs/assets/opacity_transparency_controller/slogan/light.svg" alt="Your effects. Your control."></picture>

**你的特效，由你掌控。**  
*Sometimes, less is more.*

![Source version](https://img.shields.io/badge/version-v5.1.2-BDA3F5) ![tModLoader](https://img.shields.io/badge/tModLoader-1.4.4-blue) [![Code: MIT](https://img.shields.io/badge/Code-MIT-yellow.svg)](LICENSE)

<img src="icon_workshop.png" width="360" alt="Opacity & Transparency Controller artwork">

[🎮 Steam Workshop / 创意工坊](https://steamcommunity.com/sharedfiles/filedetails/?id=3850014669) / [📦 Releases / 正式版本](https://github.com/AnakinHuang/OpacityTransparencyController/releases) / [💬 Issues / 问题反馈](https://github.com/AnakinHuang/OpacityTransparencyController/issues) / [🧩 Collection / 合集](https://steamcommunity.com/sharedfiles/filedetails/?id=3850056975)

[English](#english) / [简体中文](#simplified-chinese) / [Screenshots / 游戏截图](#screenshots) / [🧩 Compatibility / 模组兼容](docs/compatibility.md) / [🎨 Artwork / 美术设计](docs/artwork.md)

</div>

<a id="english"></a>
<a name="why-this-mod"></a>

## 🌐 English

### 💡 Why I made this mod

In [Fargo's Souls](https://steamcommunity.com/sharedfiles/filedetails/?id=2815540735), [Calamity](https://steamcommunity.com/sharedfiles/filedetails/?id=2824688072) or [Thorium](https://steamcommunity.com/sharedfiles/filedetails/?id=2909886416), a whole army of minions can hide the boss. I wanted a clear view of the next attack while my summons kept fighting.

Start with minions and sentries. Leave enemy shots at 100%. If one summon still fills the screen, put its projectiles on the custom list and adjust that group separately. In Project Zenith 1.3, enable **Follow OTC opacity** to dim the Apparition independently of the blades.

### ✨ Features

- **19 opacity settings** - Adjust projectiles, armor and vanity gear, armor set effects, accessories, wings, footwear, held weapons, mounts and grappling hooks separately. Equipment opacity also applies in the character list. Each slider goes from 0 to 200% in steps of 1% and starts at 100%.
- **Global controls** - Sync writes the same value to all 19 sliders and your invisible map portrait, within their individual limits. Scaling keeps the values you saved. A separate switch turns the visual adjustments on or off.
- **See yourself while invisible** - Pick a color that stands out against your arena. Set character opacity to 0% and leave the outline on to see just the edges. Works with Invisibility Potions, Vortex stealth and Shroomite stealth.
- **Map portrait** - See yourself on the map while invisible on supported versions. Choose outline colors, add a pulse or change how your portrait looks when you're visible.
- **Exceptions** - Use five lists to classify projectiles manually. Exclude equipment, weapons, mounts or projectiles. You can include attached effects and preview animations where available.
- **Special drawing compatibility** - Choose from 29 supported targets. Fade the Ares arms and the chest piece fades with them, revealing your outfit. Adjust the Forbidden sign, Zenith shield and Gem Tech gems separately. See the [supported effects](docs/special_drawing_compatibility.md).
- **Three modes** - Normal is the default. Final relative may lower your frame rate. Force opacity is experimental.
- **Stats and integrations** - Right-click the Status Buff to see 46 stats in a movable window. The Status Buff is on by default. You can also use [LMC](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384) or [SBM](https://steamcommunity.com/sharedfiles/filedetails/?id=3854022157). The Opacity V1 API still works.
- **Other options** - Type exact values, read bilingual tooltips or open the welcome guide. Local diagnostic logging is optional and limited. No other mods required.

### 🎮 Getting started

**Using [LMC](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384)?** Edit the custom list in tModLoader first. Once the list is saved, use the live slider to tune that group while you play.

Open Mod Configuration -> Opacity & Transparency Controller -> Local Settings. Start in Normal mode. Try minions at 50% and enemy projectiles at 100%. This halves the color multiplier for your minions while keeping enemy shots unchanged. At 0%, supported effects disappear. Above 100%, colors brighten until they saturate. Keep **Protect combat cues** on so global adjustments preserve detected threats.

Under **Invisible character and map portrait**, turn off **Enable invisible character controls** to restore your usual view. Your map portrait has its own switch, opacity and colors.

| Control | Default | Range / behavior |
| --- | --- | --- |
| Opacity master | On | Controls opacity and particle suppression. Map and Status Buff have independent switches |
| 19 drawing categories | 100% | 0-200%, step 1% |
| Skip drawing at 0% | On | Skip recognized player projectile draws and omit supported gear from the render list |
| Skip hidden particles | On | Requires the option above. [Supported emitters](docs/zero_opacity.md) skip new dust and particles |
| Protect combat cues | On | Keep hostile shots at native opacity and preserve detected attacks and warnings |
| Global synchronization | Off, 100% | Updates the 19 categories and map portrait within their limits. Editing one of these 20 values exits sync |
| Overall scaling | Off, 100% | 0-200% in 1% steps. Turn it on to edit. Saved values stay the same |
| Invisible character | On, 65% | 0-200% in 5% steps. Outline on, #BDA3F5. Independent of global sync and scaling |
| Invisible map portrait | On; 55% interior | 20-100%, step 1%; outline on, #BDA3F5 inner color, pulse off |
| Visible map portrait override | Off | Full-opacity portrait, black outer / #FFFFFF inner outline; independent of invisible setting |
| Attached draw layers | On | Include supported children of wings, held items and mounts |
| Special drawing compatibility | On | Manual rules take priority; exclusions still apply |
| Appearance drawing mode | Normal | Final relative or Force opacity; subject to availability and warnings |

The nine projectile groups cover minions and sentries, pets, light pets, your friendly projectiles, other players' friendly projectiles, accessory orbitals, auras and shields, your custom list, and hostile projectiles. The other ten settings cover head, body and leg armor including vanity gear, armor set effects, accessories, wings, footwear, held weapons, mounts and hooks.

To adjust a few projectiles together, open **Manual projectile classification** and click + next to **Custom projectile list**. Save to apply the changes. Exclusions, hostile shots and active special drawing rules still take priority.

Right-click the Status Buff to toggle stats or bind the print and toggle shortcuts in Controls. The buff waits for a free slot, gives no bonuses and works even with opacity adjustments off. Use [Live Mod Config](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384) to change supported settings during play and see read-only stats. In Safe mode, edit complex lists and unregistered RGB controls in the original menu.

### 🛠️ Stability & Compatibility

- **Using [EVS](https://github.com/AnakinHuang/EquipmentVanitySwitch) and OTC together** - EVS handles your character by default. To use OTC instead, leave its master switch on and select **Use OTC character settings** in OTC. Turn off the character controls in the mod you chose to restore your usual view. OTC handles the map either way.
- **Above 100%** - Partly transparent layers can become easier to see. A layer the game skips entirely can't be brought back.
- **Character outline** - The outline follows your character, armor and boots. Wings are on by default, held weapons are off. You can toggle each separately. Armor set effects stay out.
- **Relative mode** - OTC leaves projectile updates, damage, hitboxes, buffs and equipment effects alone. Hidden particles can lose their glow. Above 100%, alpha still caps at 100%. Lighting, shaders, blending and other mods affect what you see.
- **Performance warning - Prefer final opacity pass / invisible portrait pulse** - Both options start off and may lower frame rates. Where supported, Final relative applies after the usual drawing hooks. It can't bring back missing effects or reach arbitrary separate draws. Supported special effects always use relative controls.
- **Use at your own risk - Force absolute opacity** - Off by default. This can replace the original alpha even at 100% and bypass dyes on recognized player layers. Values above 100% amplify RGB while alpha stays capped. Glows, dyes, invisibility and fades may look wrong. Exclusions still apply. OTC uses the final pass if available and falls back to relative mode otherwise.
- **Map portraits** - Only your own living, non-ghost character is affected. The minimap, overlay and fullscreen map recognize invisibility and both armor stealth effects. The visible override includes your own portrait on the overlay. Map settings don't affect character opacity, other players or networking. Shader-only invisibility may go undetected. OTC checks the exact game build and hooks. If those checks or portrait capture fail, the usual map stays in place. See [map implementation and historical review](docs/invisible_self_map.md).
- **Compatibility** - OTC may misidentify a projectile, especially when another player fired it. Particles, custom shaders or separate layers may stay visible. Hidden hair and skin stay hidden. Hook chains disappear at 0% but may ignore intermediate values. Other opacity mods may conflict. Stats and APIs report settings, requested multipliers and available hooks and cache data. Final pixel opacity and performance depend on your setup.

Only your client needs OTC. It sends no custom packets and requires no other mods.

<a id="simplified-chinese"></a>
<a name="中文介绍"></a>

## 🇨🇳 简体中文

**你的特效，由你掌控。**  
*有时候，少一点反而更好。*

### 💡 开发初衷

玩 [Fargo's Souls](https://steamcommunity.com/sharedfiles/filedetails/?id=2815540735)、[灾厄](https://steamcommunity.com/sharedfiles/filedetails/?id=2824688072)或[瑟银](https://steamcommunity.com/sharedfiles/filedetails/?id=2909886416)时，召唤物一多，连 Boss 都找不着了。我想让它们接着打，自己也能看清下一招。

可以先只调低随从和哨兵的不透明度，敌方弹幕留在 100%。如果只有一只召唤物特别挡视线，就把它的弹幕放进自定义弹幕列表，单独调这一组。天顶计划 1.3 可开启 **跟随 OTC 透明度**，分别调节神影和剑翼。

### ✨ 主要功能

- **19 项不透明度设置** - 弹幕、盔甲与时装、套装特效、饰品、翅膀、鞋靴、手持武器、坐骑和钩爪可以分开调。选角色时也能看到装备的不透明度变化。每项范围 0-200%，每次调 1%，默认 100%。
- **全局调整** - 同步会一起改写 19 项设置和隐身地图头像的不透明度，各项仍受自身范围限制。全局倍率保留各项原值。外观调整另有总开关。
- **隐身时也能看见自己** - 选个和场地底色反差大的描边颜色。想只留轮廓，就把人物不透明度调到 0%，保持描边开启。隐身药水、星璇套和蘑菇套潜行都能用。
- **地图头像** - 支持的版本里，隐身时也能在地图上找到自己。可以自选描边颜色、开启呼吸效果，也能单独设置没隐身时的头像。
- **分类和排除** - 用五份列表手动给弹幕分类。装备、武器、坐骑和弹幕都能单独排除。部分附带特效也能跟着调，部分图标支持动画预览。
- **特殊绘制兼容性** - 支持 29 个目标。调淡召唤物时，阿瑞斯胸甲会和手臂一起变淡，露出原来的盔甲或时装。禁戒金箍、天顶护盾和天钻宝石也能分别调整。详见[适配名单](docs/special_drawing_compatibility.md)。
- **三种绘制模式** - 默认使用普通模式。最终绘制可能降低帧率，强制透明度仍是实验性功能。
- **统计与联动** - 状态 Buff 默认开启，右键可在独立窗口里查看 46 项统计，窗口可以移动。支持 [LMC](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384) 和 [SBM](https://steamcommunity.com/sharedfiles/filedetails/?id=3854022157) 联动，保留 Opacity V1 接口。
- **其他选项** - 可以直接输入数值、查看中英双语提示或打开欢迎指南。本地诊断日志默认关闭，记录量有上限。无需其他前置模组。

### 🎮 使用方式

**搭配 [LMC](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384) 时** - 先到 tModLoader 原生配置页编辑自定义弹幕列表。保存后回到游戏，用实时滑块调这一组。

打开模组配置 -> 透明度控制器 -> 本地设置。先用普通模式，把召唤物调到 50%，敌方弹幕留在 100%。这样召唤物的颜色倍率减半，敌方弹幕保持原样。调到 0% 会隐藏能控制的特效，超过 100% 会增强颜色，直到饱和。建议保持「保护战斗提示」开启，这样全局调整也会保留已识别的危险提示。

在「隐身人物与地图头像」里关掉「启用隐身人物控制」，角色就会恢复原来的显示。地图头像另有自己的开关、不透明度和颜色。

| 设置 | 默认值 | 范围及行为 |
| --- | --- | --- |
| 不透明度控制总开关 | 开启 | 控制不透明度和粒子拦截。地图头像及状态 Buff 可单独开关 |
| 19 项绘制分类 | 100% | 0-200%，步长 1% |
| 跳过 0% 绘制 | 开启 | 跳过已识别玩家弹幕的绘制，装备渲染时略过已隐藏的绘制项 |
| 跳过隐藏特效的粒子生成 | 开启 | 需开启上一项。[已适配的生成点](docs/zero_opacity.md)会跳过尘埃和粒子 |
| 保护战斗提示 | 开启 | 保留敌方弹幕原有的不透明度，保护已识别的攻击和预警 |
| 全局同步调整 | 关闭，100% | 同时修改 19 项分类和隐身头像，共 20 项。各项仍受自身范围限制，单独改其中一项会退出同步 |
| 全局倍率缩放 | 关闭，100% | 0-200%，每次调 1%。开启后才能改，各项原值保留 |
| 隐身人物控制 | 开启，65% | 0-200%，步长 5%。描边默认开启，颜色 #BDA3F5。不受全局同步和全局倍率影响 |
| 隐身地图头像 | 开启；本体 55% | 20-100%，步长 1%；描边开启，内描边 #BDA3F5，呼吸效果关闭 |
| 非隐身地图头像覆盖 | 关闭 | 全不透明头像，黑色外描边及 #FFFFFF 内描边，独立于隐身设置 |
| 附属绘制层控制 | 开启 | 包含受支持的翅膀、手持物品及坐骑子绘制层 |
| 特殊绘制兼容性 | 开启 | 手动规则优先，排除名单仍有效 |
| 外观绘制模式 | 普通模式 | 可选最终绘制或强制透明度，受兼容性及风险提示约束 |

九类弹幕分别是召唤物与哨兵、普通宠物、光照宠物、自己的友方弹幕、其他玩家的友方弹幕、饰品环绕物、光环与护盾弹幕、自定义弹幕、敌方弹幕。另外十项是头、胸、腿三处盔甲与时装、套装特效，以及饰品、翅膀、鞋靴、手持武器、坐骑和钩爪。

想把几种弹幕一起调淡？在「手动弹幕分类」里找到「自定义弹幕列表」，点 + 添加，保存后立即生效。排除名单、敌方弹幕和已生效的特殊绘制规则优先。

右键状态 Buff 开关统计窗口，也可以在控制设置里绑定输出和切换统计的快捷键。状态 Buff 有空位时才显示，不加属性，关掉不透明度总开关也能用。用 [Live Mod Config](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384) 可以边玩边调、查看只读统计。安全模式下，复杂列表和未注册的自定义 RGB 控件仍要在原配置页里改。

### 🛠️ 稳定性与兼容性

- **同时使用 [EVS](https://github.com/AnakinHuang/EquipmentVanitySwitch) 和 OTC** - 人物默认用 EVS 的设置。想改用 OTC，就打开 OTC 总开关，勾选「优先使用 OTC 的人物设置」。想恢复原来的显示，关掉所选模组的「启用隐身人物控制」即可。地图头像始终由 OTC 管。
- **超过 100%** - 可以让半透明的部分更清楚。游戏完全没画出来的部分无法补回。
- **人物描边** - 隐身时会勾勒人物、盔甲和鞋子的轮廓，套装特效不描边。翅膀和手持武器可以分别开关，默认只勾选翅膀。
- **相对倍率** - 保留弹幕更新、伤害、碰撞判定、Buff 和装备效果。隐藏粒子时，粒子自身的发光也会消失。倍率超过 100% 时，Alpha 上限仍是 100%。实际画面还会受到光照、着色器、颜色混合方式和其他模组影响。
- **性能提醒 - 优先应用最终倍率 / 隐身头像呼吸效果** - 两项默认关闭，都可能降低帧率。支持时，最终绘制会等常规绘制钩子执行完再调整倍率。已经跳过的画面无法补回，未适配的独立绘制也可能不受影响。已适配的特殊绘制使用相对倍率。
- **风险提示 - 强制绝对不透明度** - 默认关闭。即使设为 100%，也会覆盖能识别的绘制层原有的 Alpha，部分玩家外观还会跳过染料效果。超过 100% 时只增强 RGB，Alpha 仍有上限。发光、染料、隐身和渐变可能显示异常。排除名单优先。能在最终绘制时应用就自动采用，否则退回相对倍率。
- **地图头像** - 只影响本机存活且非幽灵状态的角色。小地图、覆盖地图和全屏地图都能识别隐身药水、星璇套和蘑菇套潜行。启用非隐身覆盖后，覆盖地图也会显示自己的头像。不会显示其他隐身玩家，也不改变人物不透明度或联网行为。单靠着色器实现的隐身可能识别不到。游戏版本或钩子检查未通过、头像读取失败时，地图保持原样。详见[地图实现与历史审查](docs/invisible_self_map.md)。
- **兼容性** - 其他玩家发出的弹幕有时缺少来源信息，分类可能有误。部分粒子、自定义着色器和独立绘制层仍会显示。已隐藏的头发和皮肤不会重画。原版钩爪链条在 0% 时会隐藏，中间值可能无效。同类模组可能冲突。统计和接口显示设置、实际请求的倍率以及钩子和缓存是否可用，最终画面和性能取决于游戏环境。

只需在自己的客户端安装 OTC。无需其他前置模组，也不会发送自定义数据包。

<a id="screenshots"></a>

## 📸 Screenshots / 游戏截图

<div align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="docs/screenshots/v5/update/dark.svg">
    <source media="(prefers-color-scheme: light)" srcset="docs/screenshots/v5/update/light.svg">
    <img src="docs/screenshots/v5/update/light.svg" width="756" alt="HUGE UPDATE! / 重大更新！ v5.1.2">
  </picture>
</div>

Follow the 25% minion example, pick an outline for stealth, or give Ares and the Tesla aura their own rules.

图里把随从和哨兵调到了 25%。隐身时可以给自己描边，阿瑞斯和特斯拉电圈也能单独设规则。

[**All v5 screenshots / 完整图册**](docs/screenshots/README.md) / [Earlier versions / 历史截图](docs/screenshots/v4/README.md)

### Minions & sentries at 25% / 随从与哨兵 25%

| English | 简体中文 |
| --- | --- |
| <img src="docs/screenshots/v5/screenshot_minion_opacity_en.png" width="420" alt="Minions & sentries at 25%"> | <img src="docs/screenshots/v5/screenshot_minion_opacity_zh.png" width="420" alt="随从与哨兵 25%"> |

### Character outline / 隐身人物描边

| English | 简体中文 |
| --- | --- |
| <img src="docs/screenshots/v5/screenshot_invisible_character_en.png" width="420" alt="Character outline"> | <img src="docs/screenshots/v5/screenshot_invisible_character_zh.png" width="420" alt="隐身人物描边"> |

### Ares & Tesla aura / 阿瑞斯与特斯拉电圈

| English | 简体中文 |
| --- | --- |
| <img src="docs/screenshots/v5/screenshot_special_drawing_en.png" width="420" alt="Ares & Tesla aura"> | <img src="docs/screenshots/v5/screenshot_special_drawing_zh.png" width="420" alt="阿瑞斯与特斯拉电圈"> |

## 📦 Installation / 安装

- 🎮 [Steam Workshop / 创意工坊](https://steamcommunity.com/sharedfiles/filedetails/?id=3850014669) - Subscribe, then enable the mod in tModLoader. / 订阅后，在 tModLoader 中启用模组。
- 📦 [GitHub Releases / 正式版本](https://github.com/AnakinHuang/OpacityTransparencyController/releases) - Download the matching `.tmod` file and put it in your Mods folder. / 下载对应版本的 `.tmod` 文件，放入 Mods 文件夹。
- 🛠️ Source / 源码 - Put the source in `ModSources/ProjectileEffectOpacity` and keep `tModLoader.targets`. In tModLoader, choose Workshop -> Develop Mods -> Build + Reload. / 将源码放入 `ModSources/ProjectileEffectOpacity`，保留 `tModLoader.targets`，然后在创意工坊的模组开发页面构建并重载。 OTC still uses its original internal name. / OTC 沿用原来的内部名称。
- Multiplayer / 联机 - Only you need to install OTC. / 只需在自己的客户端安装 OTC。

## 📋 Changelog & documentation / 更新日志与文档

[CHANGELOG.md](CHANGELOG.md) / [Release notes / 发行说明](RELEASE_NOTES.md) / [Development Standard / 开发规范](docs/development_standard.md) / [Historical releases / 历史版本](docs/releases/README.md)

[Opacity API V1 / 不透明度协议](docs/api_opacity_v1.md) / [Statistics V2 / 统计协议](docs/api_statistics_v2.md) / [HUD & Statistics V1](docs/api_public_v1.md) / [Map portrait implementation / 地图头像实现](docs/invisible_self_map.md) / [Screenshot archive / 截图归档](docs/screenshots/README.md)

## 🧩 Anakin's QoL Collection / 同系列模组

<div align="center">

<a href="https://steamcommunity.com/sharedfiles/filedetails/?id=3850056975"><picture><source media="(prefers-reduced-motion: reduce)" srcset="docs/assets/collection/background.png"><img src="docs/assets/collection/background.gif" width="720" alt="Anakin's QoL Collection artwork / 模组合集美术"></picture></a>

**Your game. Your control. / 你的游戏，由你掌控。**

*Five QoL tools and an optional set of endgame gear. Each mod works on its own.*<br>
*五款实用工具，一套可选的毕业装备。六个模组都能独立使用。*

[🎮 View the collection / 查看合集](https://steamcommunity.com/sharedfiles/filedetails/?id=3850056975)

[📚 Compare all six / 六款模组与安装要求](docs/collection.md)

</div>

<ul>
  <li>
    <img src="docs/assets/movement_speed_limiter/icon/small.png" width="30" height="30" alt="MovementSpeedLimiter icon">
    <picture>
      <source media="(prefers-color-scheme: dark)" srcset="docs/assets/movement_speed_limiter/title/dark.svg">
      <source media="(prefers-color-scheme: light)" srcset="docs/assets/movement_speed_limiter/title/light.svg">
      <img src="docs/assets/movement_speed_limiter/title/light.svg" width="316" alt="Movement Speed Limiter 移动速度限制器">
    </picture>
    - <a href="https://steamcommunity.com/sharedfiles/filedetails/?id=3849511589">🎮 Workshop</a> / <a href="https://github.com/AnakinHuang/MovementSpeedLimiter">💻 GitHub</a>
  </li>
  <li>
    <img src="docs/assets/live_mod_config/icon/small.png" width="30" height="30" alt="LiveModConfig icon">
    <picture>
      <source media="(prefers-color-scheme: dark)" srcset="docs/assets/live_mod_config/title/dark.svg">
      <source media="(prefers-color-scheme: light)" srcset="docs/assets/live_mod_config/title/light.svg">
      <img src="docs/assets/live_mod_config/title/light.svg" width="243" alt="Live Mod Config 模组实时配置器">
    </picture>
    - <a href="https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384">🎮 Workshop</a> / <a href="https://github.com/AnakinHuang/LiveModConfig">💻 GitHub</a>
  </li>
  <li>
    <img src="docs/assets/summon_buff_manager/icon/small.png" width="30" height="30" alt="SummonBuffManager icon">
    <picture>
      <source media="(prefers-color-scheme: dark)" srcset="docs/assets/summon_buff_manager/title/dark.svg">
      <source media="(prefers-color-scheme: light)" srcset="docs/assets/summon_buff_manager/title/light.svg">
      <img src="docs/assets/summon_buff_manager/title/light.svg" width="331" alt="Summon &amp; Buff Manager 召唤与Buff管理器">
    </picture>
    - <a href="https://steamcommunity.com/sharedfiles/filedetails/?id=3854022157">🎮 Workshop</a> / <a href="https://github.com/AnakinHuang/SummonBuffManager">💻 GitHub</a>
  </li>
  <li>
    <img src="docs/assets/equipment_vanity_switch/icon/small.png" width="30" height="30" alt="EquipmentVanitySwitch icon">
    <picture>
      <source media="(prefers-color-scheme: dark)" srcset="docs/assets/equipment_vanity_switch/title/dark.svg">
      <source media="(prefers-color-scheme: light)" srcset="docs/assets/equipment_vanity_switch/title/light.svg">
      <img src="docs/assets/equipment_vanity_switch/title/light.svg" width="349" alt="Equipment &amp; Vanity Switch 装备与时装切换器">
    </picture>
    - <a href="https://steamcommunity.com/sharedfiles/filedetails/?id=3854015368">🎮 Workshop</a> / <a href="https://github.com/AnakinHuang/EquipmentVanitySwitch">💻 GitHub</a>
  </li>
  <li>
    <picture><source media="(prefers-reduced-motion: reduce)" srcset="docs/assets/project_zenith/icon/small.png"><img src="docs/assets/project_zenith/icon/small.gif" width="30" height="30" alt="Project Zenith icon"></picture>
    <picture>
      <source media="(prefers-color-scheme: dark)" srcset="docs/assets/project_zenith/title/dark.svg">
      <source media="(prefers-color-scheme: light)" srcset="docs/assets/project_zenith/title/light.svg">
      <img src="docs/assets/project_zenith/title/light.svg" width="182" alt="Project Zenith 天顶计划">
    </picture>
    - <a href="https://steamcommunity.com/sharedfiles/filedetails/?id=3860534726">🎮 Workshop</a> / <a href="https://github.com/AnakinHuang/ProjectZenith">💻 GitHub</a> / <a href="https://github.com/AnakinHuang/ProjectZenith/blob/main/docs/actions.md">🎬 Gameplay / 实录</a>
    <br>Optional endgame gear, combat abilities and reforging / 可选毕业装备、战斗能力与重铸
  </li>
</ul>

## 🌐 Translations & Patches / 汉化与补丁

<ul>
  <li>
    <img src="https://raw.githubusercontent.com/AnakinHuang/StarsAboveCNUltra/main/icon_small.png" width="30" height="30" alt="StarsAboveCNUltra icon">
    <picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/AnakinHuang/StarsAboveCNUltra/main/docs/assets/stars_above_cn_ultra/title/zh/dark.svg"><source media="(prefers-color-scheme: light)" srcset="https://raw.githubusercontent.com/AnakinHuang/StarsAboveCNUltra/main/docs/assets/stars_above_cn_ultra/title/zh/light.svg"><img src="https://raw.githubusercontent.com/AnakinHuang/StarsAboveCNUltra/main/docs/assets/stars_above_cn_ultra/title/zh/light.svg" width="186" alt="星海苍穹 &#183; 个人深度汉化"></picture>
    <picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/AnakinHuang/StarsAboveCNUltra/main/docs/assets/stars_above_cn_ultra/title/en/dark.svg"><source media="(prefers-color-scheme: light)" srcset="https://raw.githubusercontent.com/AnakinHuang/StarsAboveCNUltra/main/docs/assets/stars_above_cn_ultra/title/en/light.svg"><img src="https://raw.githubusercontent.com/AnakinHuang/StarsAboveCNUltra/main/docs/assets/stars_above_cn_ultra/title/en/light.svg" width="299" alt="The Stars Above &#183; Unofficial CN Ultra"></picture>
    <a href="https://steamcommunity.com/sharedfiles/filedetails/?id=3863511478">🎮&nbsp;Workshop</a>&nbsp;/&nbsp;<a href="https://github.com/AnakinHuang/StarsAboveCNUltra">💻&nbsp;GitHub</a>
    <br>Client-side Simplified Chinese translation for <a href="https://steamcommunity.com/sharedfiles/filedetails/?id=2563862309">The Stars Above</a> / 需启用原模组，汉化只需安装在客户端。
  </li>
</ul>

## 💬 Feedback & credits / 反馈与致谢

[GitHub Issues](https://github.com/AnakinHuang/OpacityTransparencyController/issues). Thanks to the tModLoader community and Fargo Team ([Fargo's Mutant Mod](https://steamcommunity.com/sharedfiles/filedetails/?id=2570931073)) for inspiration and the MIT-licensed projectile color calculation adapted from FargoGlobalProjectile.GetAlpha. / 感谢 tModLoader 社区及 Fargo Team 带来的启发与 MIT 开源弹幕颜色计算实现。See [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md) / 详见第三方声明。

## 📜 License / 授权说明

**MIT Code + Reserved Artwork + Reserved Branding.**

[MIT License / 源码许可](LICENSE) / [Artwork & Branding Rights / 美术与品牌授权](ARTWORK_LICENSE.md) / [Third-party notices / 第三方声明](THIRD_PARTY_NOTICES.md)

Code and technical docs remain open under MIT. Original artwork and official visual identity have separate permissions. Gameplay screenshots, videos, guides and ordinary development forks are welcome; valid prior grants remain intact.

源码和技术文档继续采用 MIT，原创美术和官方视觉标识单独授权。欢迎分享截图、视频、攻略及正常开发 Fork，已有有效授权不变。

---

<div align="center">

**Made for players who want to enjoy Terraria with a clearer view.**

献给每一位希望拥有更清晰泰拉瑞亚战斗画面的玩家。

</div>
