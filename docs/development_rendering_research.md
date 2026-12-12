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
