# 🧩 OTC Special Drawing Support / 特殊绘制适配名单

[Mod README / 模组介绍](../README.md) / [Series compatibility / 系列兼容](compatibility.md) / [Artwork / 美术设计](artwork.md)

## English

OTC v5.1.0 supports the following 29 special drawing targets. Automatic adaptation is on by default. They follow their listed categories; you do not have to add them manually. To adjust one separately, add a manual special drawing rule in Local Settings. Choose a category, an independent 0-200% value or Keep original. Manual rules override automatic adaptation. Exclusions and the master switch take priority. Global scaling applies once; global sync does not overwrite independent values. Turn off automatic adaptation to use only your manual special drawing rules; ordinary projectile control remains available. Edit the lists in tModLoader's Mod Configuration. Active special drawing rules take priority over the custom projectile list.

## 简体中文

OTC v5.1.0 支持下方 29 个特殊绘制目标。默认自动跟随对应分类，不需要逐个添加。想单独调某项特效时，在本地设置里添加手动特殊绘制规则，可以跟随分类、设置 0-200% 独立倍率或保留原样。手动规则优先，排除名单及总开关仍然有效。全局倍率只计算一次，全局同步不改写独立倍率。关闭自动适配后，仅应用已添加的特殊绘制规则，普通弹幕控制仍然可用。请在游戏自带的模组配置里编辑列表。已生效的特殊绘制规则优先于自定义弹幕列表。

## Supported targets / 适配目标

| Effect / 特效 | Default category / 默认分类 | Stable ID / 内部标识 |
| --- | --- | --- |
| Ares arms and frame / 阿瑞斯手臂与骨架 | Minions / 召唤物 | `CalamityMod/ExoskeletonCannon.DrawLimbs.CyanLine` |
| The Bee / 蜜蜂护符 | Aura effects and projectile / 光环特效与弹幕 | `CalamityMod/TheBee.ProjectileDust` |
| Tesla aura / 特斯拉电圈 | Accessory orbitals / 饰品环绕特效 | `CalamityMod/TeslaAura.PreDraw.Color` |
| Inferno ring / 原版火圈 | Aura effects / 光环特效 | `Terraria/Main.DrawInfernoRings.Alpha` |
| Quiver of Nihility / 虚无箭袋 | Accessory orbitals / 饰品环绕特效 | `CalamityMod/VoidGeneratorMetaball.CompositeColor` |
| Profaned Soul Artifact & Crystal / 渎魂神物与神晶 | Accessory orbitals / 饰品环绕特效 | `CalamityMod/ProfanedSoulArtifact.DrawProfanedSoulShields` |
| Stardust Guardian / 星尘守卫 | Minions / 召唤物 | `Terraria/StardustGuardian.Body` |
| Zenith guardian / 天顶守卫 | Minions / 召唤物 | `ZenithArmor/ZenithWorld.Body` |
| Endogenesis glow / 源生寒晶辉光 | Minions / 召唤物 | `CalamityMod/Endogenesis.PostDraw.Glow` |
| Endogenesis attacks / 源生寒晶的攻击 | Minions / 召唤物 | `CalamityMod/Endogenesis.Attacks` |
| Zenith Stardust Dragon / 天顶星尘龙 | Minions / 召唤物 | `ProjectZenith/ZenithDragon` |
| Nebulous Core / 星云之核 | Accessory orbitals / 饰品环绕特效 | `CalamityMod/NebulaStar.PostDraw.Glow` |
| Blunder Booster | Accessory orbitals / 饰品环绕特效 | `CalamityMod/BlunderBoosterAura.PreDraw.Color` |
| Sea Spirit Amulet / 海灵护身符 | Accessory orbitals / 饰品环绕特效 | `CalamityMod/AmuletEnergy.PreDraw.Color` |
| Toxic Heart | Aura effects / 光环特效 | `CalamityMod/PlaguePulse.PreDraw.Color` |
| Cosmic Viper Engine / 宙极毒蝰引擎 | Minions / 召唤物 | `CalamityMod/CosmicViperSummon.PostDraw.Glow` |
| Black Hawk Remote | Minions / 召唤物 | `CalamityMod/BlackHawkSummon.PostDraw.Glow` |
| God Slayer / Auric Tesla melee retaliation / 弑神者、古圣金源近战反击 | Armor set effects / 套装特效 | `CalamityMod/GodKiller.PostDraw.Glow` |
| Diamond of the Deep / 渊洋晶钻 | Accessory orbitals / 饰品环绕特效 | `CalamityMod/DiamondOfTheDeepProjectile.PreDraw.Color` |
| Transformer aura / 变压器光环 | Accessory orbitals / 饰品环绕特效 | `CalamityMod/TransformerAura.PreDraw.Color` |
| Transformer blobs / 变压器能量体 | Accessory orbitals / 饰品环绕特效 | `CalamityMod/TransformerBlob.PreDraw.Color` |
| Lilies of Finality: Ariane / 终焉百合 Ariane | Minions / 召唤物 | `CalamityMod/LiliesOfFinalityAriane.PreDraw.ExtraColor` |
| Lilies of Finality: Elster / 终焉百合 Elster | Minions / 召唤物 | `CalamityMod/LiliesOfFinalityElster.PreDraw.ExtraColor` |
| Mini Profaned Guardians / 渎魂三守卫 | Minions / 召唤物 | `CalamityMod/MiniGuardian.Group` |
| Ares chest piece / 阿瑞斯胸甲 | Minions / 召唤物 | `CalamityMod/AresExoskeleton.Body` |
| Profaned Soul Artifact / 渎魂神物 | Shield and guardian settings / 沿用护盾和三守卫设置 | `CalamityMod/ProfanedSoulArtifact.Group` |
| Forbidden sign (Terraria and Calamity) / 禁戒金箍（原版和灾厄） | Armor set effects / 套装特效 | `Terraria/ForbiddenSetRing` |
| Zenith shield (front and back) / 天顶护盾（前后两层） | Armor set effects / 套装特效 | `ZenithArmor/ZenithShield.Group` |
| Gem Tech gems and trails / 天钻宝石与残影 | Armor set effects / 套装特效 | `CalamityMod/GemTechGemLayer` |

Enable **Follow OTC opacity** in Project Zenith for the dragon rule to take effect. When linked, choose **Preserve** to keep just the dragon visible at 0% minion opacity. Endogenesis attacks share one rule for the beam, ice shards and flames. The glow on the core and limbs remains separate. Existing dust fades naturally.

天顶星尘龙需要先在天顶计划中开启「跟随 OTC 透明度」。想隐藏其他召唤物、只留下龙，可将「召唤物与哨兵」调到 0%，再把天顶星尘龙设为「保留原样」。源生寒晶的激光、冰片和火焰共用一条规则，核心与四肢的辉光单独调节。已经生成的粒子会自然消散。

The Ares chest piece and arms follow Minions by default. A manual rule for the arms also controls all four cannons, connecting lines and the chest piece, even with automatic compatibility off. A separate chest rule takes priority. Turn it down to see your armor, vanity top or shirt underneath. At 0% only your outfit remains. To keep the arms and hide just the chest piece, leave Minions at 100% and set a custom 0% for the chest piece. Your outfit still uses its own opacity settings. If OTC can't match Calamity's body replacement or draw the extra layer, it keeps the mech visible.

阿瑞斯胸甲和手臂默认一起跟随「召唤物」。关闭自动适配后，原来的骨架规则也能一起控制四门炮、手臂、连线和胸甲。单独设置胸甲时，胸甲优先用自己的规则。往下调就能透过机甲看到自己的盔甲、时装或上衣，调到 0% 就只剩原来的穿着。只想隐藏胸甲、保留手臂，可以把「召唤物」留在 100%，再给「机甲：阿瑞斯胸甲」单独设置 0% 的独立倍率。原来的衣服仍按自己的不透明度显示。若无法识别灾厄的胸甲替换逻辑或绘制叠加层，OTC 会保留机甲。

The three guardians from the Profaned Soul Artifact and Crystal share one rule with their afterimages, rocks, spears, fireballs and healing guardian's beam. The shield has its own setting. Dust and lighting may remain visible at 0%.

渎魂神物和渎魂神晶召唤的三个小守卫共用一条规则，残影、浮石、长矛、火球和治疗守卫的光束一起调。护盾单独设置。调到 0% 后，独立粒子和照明仍可能看得见。

To adjust the Profaned Soul Artifact alone, add its rule and choose a custom value. It takes priority over the shield and guardian settings for that player while the Artifact is active. The Crystal keeps the shared settings. If OTC cannot tell which item is active, it keeps the shared settings too.

想单独调渎魂神物，添加「饰品：渎魂神物」并选「独立倍率」即可。装备神物时，护盾和三守卫优先用这条规则。换成神晶或无法判断来源时，仍用护盾和三守卫各自的设置。

## Drawing layers / 人物绘制层

Use one rule for both Forbidden signs or both sides of the Zenith shield. Gem Tech gems and their trails share a third rule. These effects still follow Armor set effects when no rule is set, even with automatic adaptation off. A manual drawing-layer rule overrides the group for that layer alone. Equipment exclusions still take priority. Ice Barrier follows Aura effects.

原版和灾厄的禁戒金箍共用一条规则，天顶护盾前后两层共用一条，天钻宝石和残影共用一条。没有设置规则时，即使关闭自动适配，这三种特效也仍跟随「套装特效」。想只调天顶护盾的某一面，可以用「手动绘制层规则」单独覆盖那一层。装备排除仍然优先。原版寒冰盾跟随光环特效。

[Zero-opacity skips and combat protection / 0% 绘制与战斗提示保护](zero_opacity.md)

## Limits / 使用边界

The beam and dust hooks target Calamity 2.2.4. If their signatures change, OTC keeps the original draw. Other light sources and shaders may stay visible. Damage, AI and buffs are unchanged.

激光和粒子适配按灾厄 2.2.4 验证。绘制入口变化时保留原效果，独立光源和着色器仍可能可见。伤害、AI 与增益不变。

### The Bee / 蜜蜂护符

The trail on your own shots follows the lower of Aura effects and the shot's opacity. A manual rule can keep the dust visible independently. At 0% with both culling options on, supported Calamity builds skip the cosmetic dust spawn. The damage bonus and shield checks stay intact.

自己的弹幕附带的蜜蜂护符粒子，默认跟随光环特效与弹幕中较低的不透明度。手动规则可以单独保留粒子。在支持的灾厄版本中，同时开启两项零透明度优化后，0% 时不再生成这层粒子。伤害加成和护盾判定不变。
