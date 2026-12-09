<div align="center">

<img src="./icon.png" width="80" alt="Opacity & Transparency Controller icon">

# Opacity & Transparency Controller 透明度控制器

> **v4.1.0 Joint Validation Candidate / 联合验收候选** — development branch only. Published version badges, historical screenshots and release text below are retained pending Joint III acceptance and Joint IV v4.1.1 publication. / 以下为历史发行资料，尚未授权正式发行。

**Your effects. Your control.**

*Sometimes, less is more.*

![Version](https://img.shields.io/badge/version-3.0.0-BDA3F5)
![tModLoader](https://img.shields.io/badge/tModLoader-1.4.4-blue)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

<img src="./icon_workshop.png" width="480" alt="Opacity & Transparency Controller artwork">

[🎮 Steam Workshop - Subscribe](https://steamcommunity.com/sharedfiles/filedetails/?id=3850014669) / [🌐 English](#why-this-mod) / [🇨🇳 简体中文](#中文介绍) / [🧩 Collection](https://steamcommunity.com/sharedfiles/filedetails/?id=3850056975) / [📦 Releases](https://github.com/AnakinHuang/OpacityTransparencyController/releases) / [💬 Issues](https://github.com/AnakinHuang/OpacityTransparencyController/issues)

</div>

<a name="why-this-mod"></a>

## 💡 Why this mod?

In heavily modded Terraria, especially in late-game [Calamity](https://steamcommunity.com/sharedfiles/filedetails/?id=2824688072) playthroughs, minions, pets, projectiles, orbiting accessories and shields can fill the screen. It becomes difficult to see your character, enemies and incoming attacks.

I didn't want to give up my equipment or summons just to make combat easier to read. I wanted to control how visible each kind of effect is, independently, without changing what it does.

That's why I created Opacity & Transparency Controller.

## ✨ Features

- Seventeen independent opacity sliders, including armor, accessories, wings, footwear, weapons, mounts and grappling hooks. Eight projectile categories: minions and sentries, pets, light pets, own friendly projectiles, other players' friendly projectiles, accessory orbitals, aura and shield projectiles, and hostile projectiles.
- Native integer sliders, 0-200% in increments of 1%; optional precise input and eligible scalar default restoration through [Live Mod Config](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384) (complex rule lists remain unchanged).
- Local Debug Mode, disabled by default; bounded classification and equipment draw samples.
- Item-based equipment exclusion list; registered equipment textures are identified automatically.
- Immediate visual adjustment after saving configuration; no reload required.
- Optional orbital/aura type lists and an exclusion list, with a best-effort enlarged animated texture preview when hovering a native picker entry.
- Client-only multiplayer support; no server installation or custom network packets required.
- English and Simplified Chinese configuration UI with readable multiline tooltips.
- No additional mod dependencies.

## 📸 Screenshots / 游戏截图

<table>
<tr><th>Opacity Settings</th><th>透明度设置</th></tr>
<tr><td><img src="docs/screenshots/settings_en.png" width="400" alt="English opacity configuration"></td><td><img src="docs/screenshots/settings_zh.png" width="400" alt="简体中文透明度配置"></td></tr>
<tr><th>In-game demonstration</th><th>实机演示</th></tr>
<tr><td><img src="docs/screenshots/demo_en.png" width="400" alt="English demonstration"></td><td><img src="docs/screenshots/demo_zh.png" width="400" alt="中文实机演示"></td></tr>
</table>

Both languages use the same native configuration controls. These are our screenshots of the accepted v2.0.1 candidate.

中英文界面均使用相同的原生配置控件。

## 🎮 Configuration

| Setting | Value |
| --- | --- |
| Default | `100%` for all seventeen categories |
| Range | `0%` to `200%` |
| Increment | `1%` |
| Enabled | `true` |
| Scope | Client-side |

Open Mod Configuration -> Opacity & Transparency Controller -> Opacity settings. Adjust each category and save. 100% leaves normal rendering unchanged; 0% makes supported projectile drawing transparent; 50% applies half the color/opacity multiplier; 101-200% amplifies supported draw colors up to channel saturation. It cannot make already opaque pixels more opaque or guarantee a brighter result for every effect. Keep hostile projectiles at 100% for combat visibility.

| Category | What it controls |
| --- | --- |
| Minions and sentries | Summon bodies, including minion-slot users |
| Pets | Ordinary pet projectiles |
| Light pets | Light pet appearance, not emitted light |
| Own friendly projectiles | Remaining friendly projectiles owned by you |
| Other players' friendly projectiles | Remaining friendly projectiles owned by other players |
| Accessory orbitals | Accessory item-use sources and manual orbital types |
| Aura and shield projectiles | Zero-damage friendly/buff projectiles and manual aura types |
| Hostile projectiles | Hostile projectile appearance |
| Accessory appearance | Remaining visible registered accessories |
| Wing appearance | Registered wings and supported attached layers |
| Footwear appearance | Registered shoe and boot accessory textures (not leg armor) |
| Head / body / leg armor and vanity | Three independent registered armor texture controls |
| Held weapons | Damaging held items and recognized holdouts |
| Mount appearance | Registered mount textures and supported layers |
| Grappling hooks | Hook projectile bodies; native chains hidden at zero |

The separate **Excluded equipment and accessories** list uses native item definitions. Shared registered visual slots are protected together. No manual inclusion is needed for standard registered equip textures. Custom independent layers, particles, shaders and some special vanilla effects may remain; hiding armor does not reconstruct skin layers that vanilla omitted.

Optional lists: **Orbital projectile types**, **Aura projectile types**, and **Excluded projectile types**. Exclusions win over every category. Priority is hostile -> light pet -> minion/sentry -> ordinary pet -> manual orbital -> manual aura -> zero-damage buff source -> accessory source -> zero-damage friendly -> remaining friendly by owner. Automatic owner-based classification requires a valid player owner. If both manual lists match, orbital wins. Unloaded types are ignored until available again.

## 🌐 Multiplayer

This is a client-only mod. Each player controls their own screen; neither the server nor other players need to install it. No custom packets or gameplay state synchronization are added. Remote spawn-source metadata may be unavailable; manual type lists can help with eligible projectiles.

## ⚡ How it works

Inspired by [Fargo's Mutant Mod](https://steamcommunity.com/sharedfiles/filedetails/?id=2570931073), the mod uses `GlobalProjectile.GetAlpha`. At 100% or when disabled, it returns null to defer to normal rendering; at 0% it returns transparent. Non-neutral values scale a custom `ModProjectile.GetAlpha` color when available, otherwise scale lighting by the projectile's existing opacity and the selected multiplier. No direct writes to projectile alpha, damage, AI or lighting state. Above 100%, RGBA channels saturate at 255; texture alpha, additive blending, shaders and custom rendering can limit or alter the result. The optional picker preview uses a narrow native UI draw detour, reads only loaded projectile textures and never executes a projectile's AI or custom drawing. If the internal UI changes, it falls back to the native picker. No gameplay SpriteBatch hooks. The UIElement.Draw detour checks the UI type on each UI draw, but preview-specific work runs only in Opacity & Transparency Controller's native config chooser. The preview is a texture sample rather than a full effect simulation.

We passed 33/33 functional checks on the v2.0.1 implementation, including both [Live Mod Config](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384) filter modes, multiplayer with a server without Opacity & Transparency Controller, [Calamity](https://steamcommunity.com/sharedfiles/filedetails/?id=2824688072) and large modpack responsiveness. We subsequently passed all 33 final release checks, including package and visual acceptance. We also completed the three-mod joint regression and tooltip validation. No independent measured benchmark is claimed. Only your own screen is affected; other players do not need the mod. Damage, AI, collision, buffs and emitted light are not modified. Classification is heuristic: remote spawn sources may be missing, damaging accessory projectiles can count as orbitals, and zero-damage friendly tools can count as auras. Independent particles, unsupported equipment layers and custom rendering that bypasses GetAlpha or player draw data may remain visible. Some special vanilla colors may differ at non-neutral values; overlapping opacity mods can conflict. Universal compatibility is not guaranteed.

## 📦 Installation

- 🎮 **Steam Workshop:** [Subscribe on Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3850014669), then enable the mod in tModLoader.
- 📦 **Manual:** Download [ProjectileEffectOpacity.tmod](https://github.com/AnakinHuang/OpacityTransparencyController/releases/latest/download/ProjectileEffectOpacity.tmod) from the [latest published release](https://github.com/AnakinHuang/OpacityTransparencyController/releases/latest), place it in the tModLoader Mods directory and enable it.
- 🛠️ **From source:** Place the source folder named `ProjectileEffectOpacity` in `Documents/My Games/Terraria/tModLoader/ModSources/`. Launch tModLoader, open **Workshop -> Develop Mods**, select **Build + Reload**, then enable the mod. The GitHub repository is named `OpacityTransparencyController`, but the source folder and package must retain the published internal name `ProjectileEffectOpacity`. Clone with an explicit destination: `git clone https://github.com/AnakinHuang/OpacityTransparencyController.git ProjectileEffectOpacity`.

<a name="中文介绍"></a>

## 🇨🇳 中文介绍

**你的特效，由你掌控。**

*有时候，少一点反而更好。*

在[灾厄](https://steamcommunity.com/sharedfiles/filedetails/?id=2824688072)等大型模组的后期，召唤物、宠物、攻击弹幕、饰品环绕物及光环护盾不断叠加，画面容易变得眼花缭乱，甚至难以看清角色、敌人和来袭弹幕。

我不想为了看清画面而舍弃装备或召唤物，也不想改变它们原有的功能。我只是想独立调整不同特效的可见程度，让战斗画面更清晰。

于是，Opacity & Transparency Controller 诞生了。

### ✨ 主要功能

- 十七项独立不透明度设置（含饰品、翅膀、鞋靴、三部位盔甲、手持武器、坐骑及钩爪）；原有八项弹幕分类：召唤物与哨兵、普通宠物、光照宠物、自己的友方弹幕、其他玩家友方弹幕、饰品环绕物、光环与护盾弹幕、敌方弹幕。
- 原生整数滑块，范围 0-200%，步进 1%；可选通过 [Live Mod Config](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384) 精确输入及恢复符合条件的标量默认值（保留复杂规则列表）。
- 保存配置后即时生效，无需重新加载模组。
- 支持手动环绕物、光环分类及排除列表；悬停原生选择器条目时尽可能显示放大动画纹理预览。
- 纯客户端联机支持，无需服务器安装，不发送自定义网络包。
- 简体中文与英文支持，配置提示分行显示。
- 无额外前置模组依赖。

### 📦 使用与安装

进入模组配置 -> 透明度控制器 -> 透明度设置，分别调整各项数值并保存。100% 保留原有绘制，0% 使支持的弹幕绘制完全透明，50% 将颜色/不透明度系数减半；101-200% 增强受支持的绘制颜色，达到通道饱和后不再增长，不代表实际 Alpha 超过 100%。建议敌方弹幕保持 100%，以便躲避攻击。

手动列表：环绕物类型列表、光环类型列表、排除类型列表。排除始终优先；敌方、光宠、召唤物与普通宠物优先于手动分类；同时匹配两个手动列表时环绕物优先。缺失模组的类型暂不参与匹配。关闭启用开关即可恢复正常绘制。

本模组通过 `GlobalProjectile.GetAlpha` 调整绘制颜色，保留原有游戏功能。我们已通过 v2.0.1 实现的 33/33 功能验收，包含 [Live Mod Config](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384) 两种过滤模式、未安装 Opacity & Transparency Controller 的服务器联机、[灾厄](https://steamcommunity.com/sharedfiles/filedetails/?id=2824688072)及大型整合包运行观察；随后我们通过最终发行验收 33/33，包含发行包与视觉验收；我们也已通过三模组联合回归及提示优化验收，未进行独立性能基准测量。仅影响自己的画面，其他玩家无需安装。不修改伤害、AI、碰撞、Buff 或照明。分类采用近似判断：远端生成来源可能缺失，带伤害的饰品弹幕可能归入环绕物，无伤害友方工具可能归入光环。独立粒子、不受支持的装备绘制层及绕过 GetAlpha 或玩家绘制数据的自定义绘制可能仍然可见；非 100% 时部分原版特殊颜色可能有所差异，同类透明度模组可能冲突。不保证兼容所有模组。

可直接在 [Steam 创意工坊订阅](https://steamcommunity.com/sharedfiles/filedetails/?id=3850014669)，或从 [GitHub Release](https://github.com/AnakinHuang/OpacityTransparencyController/releases/latest) 下载 [ProjectileEffectOpacity.tmod](https://github.com/AnakinHuang/OpacityTransparencyController/releases/latest/download/ProjectileEffectOpacity.tmod) 编译文件。源码编译方式见上方 Installation。

## 📋 Changelog / 更新日志

v2.0.1 consolidates the accepted 0-200% relative rendering multipliers, enlarged native texture previews and series release resources. See [CHANGELOG.md](CHANGELOG.md), [v2.0.1 release notes](https://github.com/AnakinHuang/OpacityTransparencyController/blob/v2.0.1/RELEASE_NOTES.md), [historical release notes](docs/releases/README.md) and [technical review](docs/review_v2.0.1.md).

v2.0.1 整合已验收的 0-200% 相对绘制倍率、原生纹理放大预览及系列发行资源。

## 🧩 Anakin's QoL Collection / 同系列模组

[🔗 View the complete collection / 查看完整合集](https://steamcommunity.com/sharedfiles/filedetails/?id=3850056975)

- 🧩 [Movement Speed Limiter](https://steamcommunity.com/sharedfiles/filedetails/?id=3849511589) - [💻 GitHub](https://github.com/AnakinHuang/MovementSpeedLimiter) / [🎮 Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3849511589)
- 🧩 [Live Mod Config](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384) - [💻 GitHub](https://github.com/AnakinHuang/LiveModConfig) / [🎮 Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384)

All three mods work independently; [Live Mod Config](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384) integration is optional. / 三个模组均可独立运行，[Live Mod Config](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384) 联动为可选功能。

## 💬 Feedback & credits / 反馈与致谢

Feedback and contributions are welcome through [GitHub Issues](https://github.com/AnakinHuang/OpacityTransparencyController/issues).

Thanks to the tModLoader community and Fargo Team for inspiration. The rendering approach adapts [FargoGlobalProjectile.GetAlpha](https://github.com/Midnight295/Fargowiltas/blob/master/Projectiles/FargoGlobalProjectile.cs) under MIT; see [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md).

## 📜 License / 开源协议

[MIT License](LICENSE), including the third-party MIT notice.

---

<div align="center">

**Made for players who want to enjoy Terraria with a clearer view.**

献给每一位希望拥有更清晰泰拉瑞亚战斗画面的玩家。

</div>

## v3.0.0 — Equipment Appearance & Diagnostics / 装备外观与诊断

- Expand to seventeen independent opacity controls: the original eight projectile categories, accessories/wings/footwear, head/body/leg armor and vanity, held weapons, mounts and grappling hooks (0-200%, step 1%, default 100%).
- Generic attached player draw-layer matching, including custom wings and held-item glow layers; optional final relative opacity pass (off by default).
- Add item-based equipment, weapon and mount exclusions, plus manual weapon and hook projectile types. Shared visual slots are preserved; existing manual projectile rules retain precedence.
- Add local Debug Mode (off by default), with amethyst, standalone [OTC] headings and bounded first-observation reports.
- Cache resolved definition rules on native config changes; keep the native projectile preview, client-only operation and optional Live Mod Config scalar editing.

- 扩展至十七项独立不透明度控制：原八项弹幕分类、饰品、翅膀及鞋靴、头部/身体/腿部盔甲与时装、手持武器、坐骑及钩爪（0-200%，步进 1%，默认 100%）。
- 通用附属玩家绘制层识别，支持自定义翅膀及手持发光层；可选最终相对倍率（默认关闭）。
- 新增装备、武器及坐骑物品排除，以及武器、钩爪手动弹幕类型；共享外观槽一起保留，原有手动弹幕规则优先。
- 新增本地调试模式（默认关闭），紫水晶色独占首行 [OTC] 标识及限频的首次采样报告。
- 原生配置变化时刷新类型规则缓存；保留原生弹幕预览、纯客户端机制及可选 Live Mod Config 标量编辑。

Equipment appearance uses the public `ModPlayer.TransformDrawData` hook on active visual slots. Optional attached-layer capture covers the wings, held-item and mount subtrees. Only supported draw colors are multiplied; skin, hair, equipment stats, light and network state are not deliberately modified. Coverage is best-effort, not universal; shader output can differ, and native armor can hide underlying skin. Exclusion is visual-slot based, not a guarantee of item-specific custom-layer ownership. See [v3.0.0 review](docs/review_v3.0.0.md).

装备外观通过原生玩家绘制数据 Hook 调整已知装备纹理及可选附属绘制层，不主动修改皮肤、头发、装备属性、照明或网络状态。独立自绘特效及特殊着色器可能不受影响，隐藏装备不会重新生成被原版省略的皮肤。装备排除基于外观槽，而非任意自定义绘制归属。开发分支需实机验收后发行。

### Additional compatibility controls / 兼容性设置

- `IncludeAttachedDrawLayers` (default on) captures the public wing, held-item and mount layer subtrees, not arbitrary independent draw code. This includes Calamity's custom Wings of Rebirth layer without a mod-specific dependency. Disable to use registered textures only.
- `PreferFinalOpacity` (default off) applies a relative multiplier after native player/projectile hook dispatch when the optional detour is available. Cannot restore hidden draws or override all other detours/shaders.
- Weapon exclusions use item IDs; custom holdouts and grappling hooks can be explicitly classified by projectile type. Existing projectile exclusions and manual orbital/aura rules retain priority. Hooks at 0% suppress native extras; intermediate chain opacity and independent custom draws may remain unchanged.
- The accepted earlier v3 development candidate's EquipmentAppearance now controls remaining accessories only. Independent armor, wing, footwear, weapon, mount and hook controls default to 100%; existing saved values for those fields are retained.

附属绘制层默认开启，通用覆盖翅膀、手持物品及坐骑子层；最终倍率默认关闭，仅在可用时对原生 Hook 返回结果施加相对倍率，不保证覆盖其他模组所有自绘。武器支持物品排除，持握型弹幕和钩爪支持手动分类。钩爪 0% 隐藏原生链条，中间倍率不保证链条生效。之前开发版的综合装备设置现仅控制饰品，新增六个倍率默认 100%。

### Final configuration layout / 最终配置布局

- Native localized sections, separate wing and footwear opacity, mount item exclusions and read-only Opacity API v1.
- 原生双语分区、独立翅膀及鞋靴倍率、坐骑物品排除和只读 Opacity API v1。

[Opacity API v1 / 透明度接口](docs/api_opacity_v1.md)

WingAppearance and ShoeAppearance now default to 100%; EquipmentAppearance controls remaining accessories. Mount exclusions use native item IDs and shared mount types. Manual projectile rules accept loaded positive IDs and follow runtime classification priority. All projectile categories can be excluded. Native pickers retain name/mod filters; unsupported rules are ignored at resolution without deleting saved definitions.

翅膀及鞋靴新倍率默认 100%，原饰品倍率仅控制其他饰品。坐骑排除使用物品及共享坐骑类型。手动弹幕规则接受已加载的有效类型并遵循运行时优先级；全部弹幕分类均可排除。原生选择器保留名称及模组筛选，不支持的规则忽略但不删除。

### Experimental absolute opacity / 实验性绝对不透明度

Experimental absolute draw alpha override (default off) automatically selects the final pass and bypasses dyes on matched primary player records. Exclusions win; arbitrary shaders and independent draws are not universally controlled.

实验性绝对绘制 Alpha 覆盖（默认关闭）自动采用最终路径，并绕过匹配的玩家本体记录染料。排除优先；不保证控制任意 Shader 及独立绘制。

100% is no longer neutral for identified draws in force mode; >100% amplifies RGB only. Unavailable final hooks fall back to the relative path. Fully transparent black, skipped drawing, texture alpha and custom GPU blend/effect output are not reconstructible by this color pass. / 强制模式下 100% 不再保证原样，高于 100% 只增强 RGB；最终 Hook 不可用时回退相对倍率。不恢复完全透明黑色、被跳过的绘制、纹理自身 Alpha 或任意 GPU 着色输出。

### Native configuration theme / 原生设置主题

The native config page uses the series rose palette, themed setting rows and sliders, and localized vanilla item section icons. Configuration values, permissions and behavior remain unchanged. LMC v3.0.0 can mirror the eligible sections and native presentation metadata.

原生设置采用系列玫瑰粉红主题、对应设置行及滑块颜色，并使用原生物品图标作为双语分区标识。不改变配置值、权限或功能；LMC v3.0.0 可同步可编辑分区及原生样式。
