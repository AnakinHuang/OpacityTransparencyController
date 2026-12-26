# Zero opacity / 0% 不透明度

[OTC](../README.md) · [Special drawing rules / 特殊绘制规则](special_drawing_compatibility.md)

## 简体中文

在「本地设置」的常规设置中，以下三项默认开启，修改后立即生效。旧存档里的敌方滑条数值会保留。

| 开关 | 开启时 |
| --- | --- |
| 跳过 0% 绘制 | 对已确认属于玩家的弹幕，略过完整的弹幕绘制回调。装备在描边处理后，从本次绘制列表中略过已识别且仍为全透明的绘制项。 |
| 跳过隐藏特效的粒子生成 | 依赖上一项。在已核对的原版和灾厄生成点，略过新尘埃或装饰粒子的创建。已生成的粒子自然消散。 |
| 保护战斗提示 | 敌方弹幕保留原始显示，包括原有渐变。优先于全局倍率、敌方滑条和强制透明度。旧滑条仍可编辑，关闭保护后按原规则生效。 |

把「召唤物与哨兵」设为 0% 可以隐藏原版星尘龙。要让天顶星尘龙一起隐藏，请在天顶计划 1.3 的「本地设置 / 外观」开启「跟随 OTC 透明度」。关闭联动后，天顶星尘龙保留原貌。神影和光环跟随套装特效，剑翼和御剑跟随翅膀，天顶龙和神影鞭跟随召唤物。手动挥鞭保持原分类。PZ 会在有效值为 0% 时自行略过对应演出，独立于 OTC 的通用绘制开关。只想隐藏单个类型，可用自定义列表。想保留某个类型，可加入弹幕排除名单。为特殊绘制设置的「保留原样」继续优先。归属不明的弹幕可能保持可见。

灾厄的战术瘟疫引擎、宙极毒蝰引擎和黑鹰会在召唤时生成尘埃。保持两项零透明度优化开启即可一并隐藏这些尘埃、宙极毒蝰的尾迹和导弹爆开的粒子。开启自动适配时，战机专用火箭和能追溯到战机的子弹跟随召唤物设置。多人游戏中若无法确认弹药来源，则保留原弹幕规则。武器射击、弹药消耗和伤害判定不变。

只有最终倍率为 0% 才触发。1% 至 200% 继续走原来的调色流程，直接绘制的特效可能不响应中间值。该功能不移除弹幕，不停止弹幕更新，也不拦截 NPC 绘制。关闭跳过绘制后，旧版对钩爪和守卫等个别目标的处理仍生效。若某个模组依赖绘制回调执行额外逻辑，先尝试排除相关弹幕。

OTC 会检查来源、母弹幕、敌对标记、已注册的危险类型、陷阱、爆炸物以及 PvP 阵营。多人游戏可能缺少生成来源。第三方模组若将预警完全伪装成友方攻击，仍可能误判。其他模组已经隐藏的画面无法恢复。独立着色器、未适配的粒子和照明可能仍然可见。粒子本身的发光会随粒子消失。

开启调试模式后，可在 `client.log` 查看跳过的弹幕绘制、装备绘制、狱火圈、尘埃和粒子生成次数。它们反映这段时间省略的调用，不代表帧率或节省的毫秒数。调试模式默认关闭。

## English

The three switches in Local Settings default to on. They apply live. Existing hostile slider values remain editable.

| Setting | Behavior |
| --- | --- |
| Skip drawing at 0% | Skip the entire draw of identified player projectiles and omit verified, still-hidden equipment entries after outlines. |
| Skip hidden particles | Requires the draw switch. Skip new dust or particle creation at supported emitters. Existing particles expire normally. |
| Protect combat cues | Preserve native hostile fades even under global scaling or forced opacity. Turning protection off restores the saved hostile tint. |

Keep both zero-opacity options on to suppress spawn dust from Calamity’s Tactical Plague Jet, Cosmic Viper and Black Hawk at 0%, including the Viper’s trail and missile bursts. Automatic compatibility applies minion opacity to their dedicated rockets and directly traceable ammunition. Networked ammunition without a known source keeps its usual projectile rules. Firing, ammunition use and damage stay unchanged.

Set Minions and sentries to 0% to hide the Stardust Dragon. To hide the Zenith Stardust Dragon too, enable Follow OTC opacity under Local Settings / Appearance in PZ 1.3. The dragon keeps its native appearance when the link is off. Armor set effects control the Apparition and halo. Wings control the blades. Minions control the dragon and apparition whips. Manual whips keep their usual rules. PZ skips its own hidden effects independently of the general OTC draw switch. Use custom lists for individual types or exclusions to keep specific shots. Keep original still wins for supported special effects. Ambiguous projectiles may remain visible.

Only an effective 0% triggers these skips. Positive values keep the previous color path, so custom draws may ignore intermediate values. Projectiles continue to update. OTC never cancels NPC drawing. Turning draw skipping off preserves older hook and guardian behavior. Exclude a projectile if another mod depends on its draw callbacks.

Checks include projectile ancestry, registered hazards, hostility, traps, explosives and PvP teams. Network replicas can lack source data. A third-party warning that looks identical to a friendly attack may be misclassified. OTC cannot restore effects hidden by other mods. Independent shaders, lighting and unrecognized particles can remain visible. Skipped particles can lose their own light.

Debug mode logs interval counts to `client.log`. These count omitted callbacks or spawns. They do not measure frame time.

## Verification / 验证

| Environment | Matched methods | Dust sites | Calamity particle sites |
| --- | ---: | ---: | ---: |
| tML 2026.10.3.1 | 27 | 251 | 0 |
| Same with Calamity 2.2.4, PZ 1.3.2 and SBM 5.2.0 | 51 | 287 | 76 |

Counts refer to recognized call sites, including conditional branches. These are not per-frame counts. Only matching direct calls participate. Calamity support for particle constructors is pinned to the reviewed assembly. Unmatched methods continue running normally. No global particle factory is intercepted.

The [isolated fixture](zero_opacity_probe.cs.txt) runs with a temporary copy of the source under `ModSources/ProjectileEffectOpacity`. Only in this throwaway copy, set `side = Both` and copy the fixture to `OTCProbe.cs`. Build it and run a dedicated `-server -nosteam` process with fresh save and mod directories. Read the `[PROBE]` lines and exit at world selection. Do not use this fixture in a live world or distribute its build. The normal package is client-only and excludes the entire docs directory.

The fixture uses real tML methods and substitutes counting sinks for GPU work. It exercises vanilla dust constructors, a Calamity bloom allocation, template guards, PvP, scale rounding, exclusions, held projectile order and error recovery. The vanilla profile also executes the Inferno loop. Calamity adds a separate graphics pass there which needs a real SpriteBatch. Both profiles still need a graphical check in a boss fight.

以上是匹配到的代码位置数，并非每帧节省的次数。灾厄粒子构造仅适用于已核对的程序集，入口不匹配时保留原逻辑。测试在隔离的 tML 进程中进行，用计数替代 GPU 提交。狱火圈循环在原版环境执行过，灾厄追加的独立绘制需要图形设备。两个环境仍需在图形客户端验证 Boss 战。

### The Bee / 蜜蜂护符

The trail on your own shots follows the lower of Aura effects and the shot's opacity. A manual rule can keep the dust visible independently. At 0% with both culling options on, supported Calamity builds skip the cosmetic dust spawn. The damage bonus and shield checks stay intact.

自己的弹幕附带的蜜蜂护符粒子，默认跟随光环特效与弹幕中较低的不透明度。手动规则可以单独保留粒子。在支持的灾厄版本中，同时开启两项零透明度优化后，0% 时不再生成这层粒子。伤害加成和护盾判定不变。
