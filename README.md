# Projectile & Effect Opacity Controller v0.4.0

Client-only, dependency-free tModLoader 1.4.4 development version. Inspired by Fargo's Mutant Mod.

## Features / 功能

Eight independent opacity sliders (0–100%, default 100%): minions/sentries, pets, light pets, own friendly projectiles,
other players' friendly projectiles, accessory orbitals, aura/shield projectiles and hostile projectiles. Optional
orbital/aura type lists and exclusions. English and Simplified Chinese.

八项独立不透明度滑块（0–100%，默认 100%）：召唤物与哨兵、普通宠物、光照宠物、自己的弹幕、其他玩家弹幕、饰品环绕物、光环与护盾、敌方弹幕。支持手动类型分类和排除列表，无前置依赖。

## Screenshots / 截图

![English settings](docs/screenshots/settings-en.png)

![简体中文设置](docs/screenshots/settings-zh.png)

## Rendering / 渲染

Uses GlobalProjectile.GetAlpha instead of PreDraw. At 100% or when disabled, returns null to leave normal rendering
alone. Otherwise scales the ModProjectile custom color if provided, or lightColor multiplied by the projectile's
existing opacity. Does not write projectile alpha, AI, damage or lighting state. Source flags reset in SetDefaults and
are assigned in OnSpawn. Accessory sources are identified by EntitySource_ItemUse with Item.accessory (tModLoader 1.4.4
API).

使用 GetAlpha 替代 PreDraw，保留自定义颜色或原有弹幕不透明度，不修改弹幕属性。分类优先级：排除、敌方、光宠、召唤物/哨兵（含
minionSlots > 0）、普通宠物、手动类型、饰品来源、无伤害 Buff/友方弹幕、玩家归属。

## Limitations / 限制

Classification is heuristic. Spawn sources may be unavailable on remote clients; damaging accessory projectiles may
count as orbitals, and zero-damage friendly tools may count as auras. Independent particles, equipment draw layers and
custom rendering that bypasses GetAlpha are not covered; even 0% is not guaranteed to hide those effects. Other
GlobalProjectile.GetAlpha overrides may conflict. No SpriteBatch hooks. Keep hostile opacity at 100% for visibility.
Disable overlapping opacity controls when testing.

分类为近似判断；联机生成来源可能缺失，自定义绘制、独立粒子、装备绘制层不保证生效，0% 也可能有残留。建议敌方弹幕保持
100%，测试时关闭其他透明度控制。未引入 SpriteBatch Hook。

## Installation / 安装

Place the project in tModLoader/ModSources/ProjectileEffectOpacity, then Build + Reload. Configuration keys are
unchanged from v0.2.0.

## Development status / 开发状态

The user confirmed successful compilation and normal operation of all features before v0.4.0. This release fixes localization filenames and packaging metadata; localization runtime verification is pending.

此前版本已由作者确认编译成功且所有功能正常。v0.4.0 修复本地化文件名并更新打包元数据，尚待游戏内验证汉化。

## Credits / 致谢

Rendering approach adapted from Fargo
Team's [GetAlpha implementation](https://github.com/Midnight295/Fargowiltas/blob/master/Projectiles/FargoGlobalProjectile.cs#L193-L210).
See [third-party notices](THIRD-PARTY-NOTICES.md).
