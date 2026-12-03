# Projectile & Effect Opacity Controller v0.4.1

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
alone. At 0% returns transparent directly. At intermediate values scales the ModProjectile custom color if provided, or lightColor multiplied by the projectile's existing opacity. This fallback approximates vanilla color calculation; some special vanilla tints may differ. Does not write projectile alpha, AI, damage or lighting state. Source flags reset in SetDefaults and
are assigned in OnSpawn. Accessory sources are identified by EntitySource_ItemUse with Item.accessory (tModLoader 1.4.4
API).

使用 GetAlpha 替代 PreDraw，保留自定义颜色或原有弹幕不透明度，不修改弹幕属性。分类优先级：排除、敌方、光宠、召唤物/哨兵（含
minionSlots > 0）、普通宠物、手动类型、无伤害 Buff 来源、饰品来源、无伤害友方弹幕、玩家归属。

## Limitations / 限制

Classification is heuristic. Spawn sources may be unavailable on remote clients; damaging accessory projectiles may
count as orbitals, and zero-damage friendly tools may count as auras. Independent particles, equipment draw layers and
custom rendering that bypasses GetAlpha are not covered; even 0% is not guaranteed to hide those effects. Other
GlobalProjectile.GetAlpha overrides may conflict. No SpriteBatch hooks. Keep hostile opacity at 100% for visibility.
Disable overlapping opacity controls when testing.

分类为近似判断；联机生成来源可能缺失，自定义绘制、独立粒子、装备绘制层不保证生效，0% 也可能有残留。建议敌方弹幕保持
100%，测试时关闭其他透明度控制。未引入 SpriteBatch Hook。

## Multiplayer and settings / 联机与设置

Client-only: each player controls their own screen; the server and other players do not need this mod. No custom packets or gameplay synchronization. Spawn-source flags are local, so remote accessory/buff classification can differ; use type lists for consistent overrides. Exclusions take priority over all categories; hostile and pet/minion categories precede manual orbital/aura lists. If both manual lists contain a type, orbital wins. Missing mod types are retained and ignored until available again.

仅客户端生效，不要求服务器或其他玩家安装，不发送自定义网络包。远端饰品/Buff 来源可能缺失，可用类型列表辅助分类。排除列表优先于所有分类；敌方、宠物及召唤物优先于手动环绕物/光环列表；两个手动列表冲突时环绕物优先。缺失模组类型保留配置，不参与匹配。

## Installation / 安装

Place the project in tModLoader/ModSources/ProjectileEffectOpacity, then Build + Reload. Configuration keys are
unchanged from v0.2.0.

## Development status / 开发状态

v0.4.0 passed all 14 functional checks and all 10 release acceptance checks reported by the author, including multiplayer and Calamity testing. v0.4.1 adds defensive guards and packaging/documentation fixes; rebuild and regression testing are pending.

v0.4.0 已由作者完成全部 14 项功能测试及 10 项验收，包括联机和灾厄。v0.4.1 增加防御性检查并完善打包及文档，尚待重新编译及回归测试。

## Credits / 致谢

Rendering approach adapted from Fargo
Team's [GetAlpha implementation](https://github.com/Midnight295/Fargowiltas/blob/master/Projectiles/FargoGlobalProjectile.cs#L193-L210).
See [third-party notices](THIRD-PARTY-NOTICES.md). Both MIT notices are also included in the packaged `LICENSE` file.
