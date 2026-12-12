# OTC v4.3 development — rendering research

2026-12-12. Internal candidate only. Baseline main 2577a3b0bf44f1acfaaac095aa757320433eb1b6; shipped v4.2.1 remains unchanged. Development version name is provisional; build metadata remains stable until isolated build preparation. No tag or publication changes.

## 1. Approved direction

A: generic attached player layers, followed by explicit layer selection/exclusion. B: selected-object hard-coded draw control with verified narrow defaults. C: Calamity Metaball bridge, one composition entry and type rules, protect hostile/mixed/unknown by default. D: independent global SpriteBatch experiment with broad internal testing, developer diagnostics and recovery; no requirement to publish it. A-C may ship without D. No mandatory foreign-mod dependency or gameplay mutation.

## 2. A.1 candidate

Use the existing detour and actual child graph after ModifyDrawLayerOrdering. Do not claim vanilla parent bodies, arbitrary Between layers, or unknown direct SpriteBatch draws. Registered textures and existing wing/held/mount handling retain priority. Accessories with no equip texture may have attached layers; shoes/armor need the corresponding visible slot. If a matching native slot is excluded, preserve ambiguous new attachments for that anchor. Newly recognized effects at 100% remain neutral even in absolute mode; existing absolute behavior is unchanged. No new settings, saved-value changes or new hook.

A.2 covers exact layer exclusions and attribution; A.1 cannot identify the originating item of arbitrary child layers. An excluded item without a matching visible equip slot may not exclude its custom layer. Third-party layers can draw mixed content; no guarantee of complete attribution or skin protection within arbitrary mod-owned layers.

References:
- https://github.com/tModLoader/tModLoader/blob/1.4.4/patches/tModLoader/Terraria/ModLoader/PlayerDrawLayer.cs
- https://github.com/tModLoader/tModLoader/blob/1.4.4/patches/tModLoader/Terraria/ModLoader/PlayerDrawLayerLoader.cs
- https://github.com/tModLoader/tModLoader/blob/1.4.4/patches/tModLoader/Terraria/DataStructures/PlayerDrawLayers.tML.cs
- https://github.com/CalamityTeam/CalamityModPublic/blob/1.4.4/CalPlayer/DrawLayers/AquaticHeartIceShieldLayer.cs

## 3. A.1 acceptance pending

1. Target Build + Reload, strict HJSON, client.log.
2. Aquatic Heart at accessory opacity 0/20/100/150/200; all drawing modes; attached switch and master off.
3. Other accessory, armor and shoe child layers, empty slots, native skin/hair, known textures.
4. Existing wing/weapon/mount, dyes, glow, invisibility, map portraits and neutral 100.
5. Matching slot exclusion, nested layers and multiple layer wrappers, unload/reload.
6. Native config/LMC and both languages; multiplayer host/guest; dense effects performance sanity.
7. A.2 review: layer names, rules, exclusions and debug discovery.

Source candidate only. No local compilation, runtime tests or final release checker executed.

## 4. A.1 author acceptance (2026-12-12)

The author reports 18/18 manual acceptance on candidate 7065215: Build + Reload and no new client.log exceptions, both languages, Aquatic Heart neutral/low/zero/high and switch/master recovery, other accessory/armor/shoe child layers, native skin/hair, existing wing/weapon/mount, all three modes, existing exclusions, LMC live edits, SBM/EVS, map portraits and dense-load performance sanity. The author supplied two screenshots and reported ice shield removal with other visuals unchanged. This is author-reported runtime evidence, not an independent run; strict HJSON, quantitative performance, full checker, and any unreported host/guest or lifecycle case are not inferred.

Additional unresolved effects in the heavily modded test save: Zenith Armor orbiting gems, vanilla Solar Flare armor shield, Calamity Gem Tech armor gems, and other unidentified late-game effects. Previous unresolved Quiver of Nihility Metaball and Ares skeleton lines remain in C/B scope. Do not mark those effects as accepted. No blanket whitelist coverage claim; author reports testing mods in the existing whitelist, without a per-effect inventory.

Source follow-up: Calamity's GemTechGemLayer attaches AfterParent(BackAcc) and adds DrawData; its detached GemTechArmorGem is a separate projectile with a primitive trail. A.1 should be capable of identifying the attached layer, but actual non-response may reflect slot exclusion, live layer graph, different runtime binary, another overlapping effect, or different draw path. Diagnose rather than assume. Vanilla SolarShield is a separate vanilla PlayerDrawLayer, not a child of Shield and not a registered equip texture. Zenith Armor gem implementation remains unverified. References: https://github.com/CalamityTeam/CalamityModPublic/blob/1.4.4/CalPlayer/DrawLayers/GemTechGemLayer.cs ; https://github.com/CalamityTeam/CalamityModPublic/blob/1.4.4/Projectiles/Typeless/GemTechArmorGem.cs ; https://github.com/tModLoader/tModLoader/blob/1.4.4/patches/tModLoader/Terraria/DataStructures/PlayerDrawLayers.tML.cs .

Next: A.2 design approval before runtime changes. Proposed stable layer identities, active-layer diagnostics, user-selected layer classification/opacity/exclusion, explicit native effect layer support; no automatic claim of all player layers or item ownership. Preserve A.1 baseline and independent D branch.

## 5. A.2 approved scope and candidate (2026-12-12)

Add ArmorSetEffects (0–200%, default 100%, step 1) to the existing scalar synchronization, global scaling, native editor, category query and statistics. Direct native SolarShield, ForbiddenSetRing and BeetleBuff draw records follow it. Explicit layer rules cover actual registered vanilla/mod PlayerDrawLayer identities, with preserve, independent opacity and existing appearance/effect categories. Rule list empty by default; new entries preserve by default. Exact IDs, first valid rule wins except preserve always wins, missing IDs remain saved; no asset ownership is inferred. Independent rule values are affected by global scaling but not overwritten by global sync. Rules and native set effects do not require the attached-layer switch. Newly controlled records at 100% retain original colors and shaders, including in absolute mode. Existing equipment texture exclusions have precedence. A.1 automatic coverage remains as before. Layer capture uses nested completion order and exact texture/index validation; arbitrary draw-list mutation or direct draw calls remain outside guaranteed coverage. Native selector is paginated for this candidate; no search field yet. The independent multiplier uses the existing native precise editor and is disabled outside independent mode. Existing captured wing/weapon/mount exclusions also win. Diagnostic output includes effective requested value and actual native/attached category or Unclassified when observed. It does not enumerate layers that submit no DrawData. Native configuration only for rule list; LMC scalar support remains.

Debug mode logs at most 256 distinct observed layer/policy/value combinations per settings/world lifecycle, no per-frame logging. Capture is requested for debug, rules or non-neutral set effects. Diagnostics report observed layer identity and policy, not final GPU output. New statistics catalog has 44 rows (42 existing plus set multiplier and list count); retain IDs and schema. Publication documents still describe shipped behavior; update on freeze. Target Build + Reload, strict HJSON, full checker, native picker, 44 rows, scalar reset and all A.1 regressions pending.

Additional author observations: QoT InfernoTransparency appears to reduce more visuals in their heavily modded save; not yet proven to override OTC globally. QoT public source directly multiplies an interpolated alpha in Main.DrawInfernoRings (Content/Functions/MinorPatches.cs, TranslucentInfernoRings); it is not evidence of a general SpriteBatch hook. Calamity TeslaAura.PreDraw directly draws Color.White * its own visual opacity, independent of GetAlpha; use B research. Profaned Soul accessory family, vanilla ice-like frame, Forbidden sign, Stardust/Solar set effects and Zenith/GemTech gems are further runtime targets. The precise identity of the reported ice frame and overlapping Profaned effects is not established. Preserve known native gameplay indicators unless user explicitly chooses their layer. Do not change other mods or game logic.

References: https://github.com/487666123/ImproveGame/blob/HEAD/Content/Functions/MinorPatches.cs ; https://github.com/CalamityTeam/CalamityModPublic/blob/1.4.4/Projectiles/Typeless/TeslaAura.cs ; https://github.com/CalamityTeam/CalamityModPublic/blob/1.4.4/CalPlayer/DrawLayers/ForbiddenSignLayer.cs .

A.2 review adds a source-based rule-policy fixture (docs/test_player_layer_policy.py); run locally with a .NET SDK, alongside the existing lifecycle and statistics fixtures. This is not a replacement for target tML acceptance. No SDK or game runtime in the review environment; tests not yet executed. All new UI strings are bilingual; the complete release checker is pending. The native set-layer approach may not affect methods that draw directly rather than add DrawData. Treat Stardust, native ice-like frame, Forbidden Circlet layer, unknown Zenith effects and other mixed visuals as investigation targets, not verified fixes.

## 6. Additional rendering path investigation

QoT's TranslucentInfernoRings is a narrow IL patch multiplying the vanilla interpolated ring alpha. Calamity also hooks Main.DrawInfernoRings as an ordering anchor for GeneralDrawLayer.AfterEverything, but calls orig first, ends the current batch, draws the independent layer and restores the batch. Shared method name does not establish that QoT's multiplier affects Calamity's later rendering. Controlled QoT 1/0.1/0 vs OTC 100/0 test remains necessary.

ProfanedSoulArtifact and ProfanedSoulCrystal implement IDyeableShaderRenderer; the former DrawProfanedSoulShields uses CalamityClientConfig.Instance.EnergyShieldOpacity as a shieldOpacity shader parameter, and separately draws additive border textures with fixed colors. The setting may be a useful native workaround; verify remaining border and other shields in the actual version. Treat dyeable shield shader rendering as a separate B/C investigation, not a PlayerDrawLayer guarantee. Calamity's ForbiddenSignLayer is BeforeParent(ForbiddenSetRing), produces DrawData and is selectable as a separate layer; do not conflate it with vanilla armor sign. Source links: https://github.com/CalamityTeam/CalamityModPublic/blob/1.4.4/Systems/Graphic/GeneralDrawLayerSystem.cs ; https://github.com/CalamityTeam/CalamityModPublic/blob/1.4.4/Items/Accessories/ProfanedSoulArtifact.cs ; https://github.com/CalamityTeam/CalamityModPublic/blob/1.4.4/Items/Accessories/ProfanedSoulCrystal.cs ; https://github.com/CalamityTeam/CalamityModPublic/blob/1.4.4/DataStructures/IDyeableShaderRenderer.cs .

## 7. A.2 author acceptance and B.1 candidate (2026-12-12)

A.2 author acceptance 22/22; A.1 18/18 retained. Baseline c900b157cf87906b524727f4ab1bbf9469e45be9 normalizes English tooltip spacing. Both ZenithArmor/ZenithShield_Back and ZenithArmor/ZenithShield were observed; simultaneous 0/0 remains untested.

B.1 design 12/12 approved. Three matched color sites: Calamity ExoskeletonCannon.DrawLimbs cyan line only (other arm/cannon textures retain GetAlpha), TeslaAura.PreDraw custom Color multiplication, Main.DrawInfernoRings native alpha interpolation. Unexpected or ambiguous IL is left untouched. Master or experimental switch off preserves original colors. Projectile exclusions and hostile/nonfriendly effects are protected. Values default 100; clamped 0–200, step 1. Independent of global scale/sync and normal/final/absolute modes during isolation tests. Existing optional LMC scalar editor is reused; no LMC runtime changes. Zenith list rules require one native setup. Existing debug switch gates per-target value-change samples, at most once per 120 updates per target; installation/mismatch status logged separately. Relative multiplication cannot restore effects hidden by QoT. No global SpriteBatch hook, gameplay mutation or foreign dependency. Target build, actual IL verification and full checker pending.

References: https://github.com/CalamityTeam/CalamityModPublic/blob/1.4.4/Projectiles/Summon/SmallAresArms/ExoskeletonCannon.cs ; https://github.com/CalamityTeam/CalamityModPublic/blob/1.4.4/Projectiles/Typeless/TeslaAura.cs ; https://github.com/487666123/ImproveGame/blob/HEAD/Content/Functions/MinorPatches.cs .

## 8. B.1 author acceptance and B.2 candidate (2026-12-12)

B.1 accepted 22/22 by the author; cumulative manual checklist 62/62 and actual local automated fixtures 58/58 (24 config, 22 layers, 12 extended). Checker and Build + Reload passed after af90b8a. Ares, Tesla, Inferno and LMC controls confirmed. QoT/OTC eight combinations: both 100/100, 100/0, 100/20, 50/100, 50/50 and 0/0 behaved normally; QoT 0 with OTC 100 or 200 could not restore the ring, consistent with relative multiplication, not evidence of priority. ZenithArmor/ZenithShield_Back plus ZenithArmor/ZenithShield both at zero hide the target effect; either alone leaves partial visuals. These are author observations, not independent pixel measurements.

B.2 design approved 14/14. Registry stable source IDs, default categories Minions/AccessoryOrbitals/AuraEffects, preserve, custom, safe alternate categories. Existing three relative IL edit sites unchanged. Default category behavior is active when OTC master is on and B.1 isolation is off; custom values receive global scale once but not global sync. Explicit preserve/invalid modes and projectile protection/exclusion win over isolation. B.1 isolation replaces, never multiplies, the formal policy and retains its values; no additional hook. Enum and integer fields are top-level for LMC ordinary enum and registered precision editor support. Header key/icon unchanged; experimental layout provisional. No hostile category offered for these friendly visual targets. Existing 44 statistics rows remain unchanged. Debug diagnostics separate match/unsupported/excluded/actual decision and sample by target/reason. Actual final GPU output is not claimed.

Author reports simultaneously equipped Stardust and Zenith armor produce two overlapping guardian visuals with different internal IDs and colors, not an EVS defect (also seen with ATS alone). Vanilla projectile IDs 623 StardustGuardian and 624 StardustGuardianExplosion confirmed in tML ProjectileID documentation. Zenith projectile identity not confirmed; debug-only local active projectile scan logs native guardian/attack and all ZenithArmor projectile candidates once per type per world/debug session, capped 64, every 120 updates. Identity only; no texture inference, no new automatic guardian classification or gameplay modification. If a mod guardian is not a projectile or uses a different owner, further targeted investigation is needed. Reference: https://docs.tmodloader.net/docs/stable/class_projectile_i_d.html .

B.2 policy test fixture uses actual config/registry and pure global policy, target build and complete checker pending. No publication changes.
