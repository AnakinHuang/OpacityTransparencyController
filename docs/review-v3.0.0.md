# PEOC v3.0.0 source audit and runtime gate

Baseline 6143ce0ad58c191bc7dcdd72f30794e3b020c3fa (v2.0.1 plus shared standards and tooltips). User-reported MSL/LMC final validation 10/10. PEOC's prior accepted release tests remain historical; this candidate has not been built or run here.

## References inspected

- [FargoGlobalProjectile](https://github.com/Midnight295/Fargowiltas/blob/master/Projectiles/FargoGlobalProjectile.cs): existing GetAlpha approach, preserve MIT notice.
- [tML 1.4.4 ModPlayer](https://github.com/tModLoader/tModLoader/blob/1.4.4/patches/tModLoader/Terraria/ModLoader/ModPlayer.cs): TransformDrawData runs after draw layers and before rendering.
- [tML 1.4.4 EquipLoader](https://github.com/tModLoader/tModLoader/blob/1.4.4/patches/tModLoader/Terraria/ModLoader/EquipLoader.cs): native/modded equip texture arrays and slot mappings.
- [Hidden Vanity](https://github.com/direwolf420/HiddenVanity/blob/master/HiddenVanity.cs): mature reference for functional/vanity visual slot semantics (backpack, tail, face and balloon variants). No source copied; do not use its state mutation strategy for opacity.
- Terraria 1.4.4.1 PlayerDrawLayers and PlayerDrawSet: inspect actual texture references and native armor glow masks. tML's actual installed Stable build is the final compatibility authority.

## Review

- Preserve eight existing serialized names, default 100, step 1 and classification precedence exactly; new EquipmentAppearance default 100 and DebugMode false. No migration needed.
- Use lazy ID hash sets after native OnChanged; ignore unresolved IDs without deleting definitions; guard array bounds, clamp malformed opacity to 0–200. Native save/reload invalidates caches. In-place external mutation without OnChanged is unsupported.
- Native projectile GetAlpha returns null at disabled/excluded/100, transparent at 0, otherwise original custom color or existing lighting/opacity fallback. Other global GetAlpha first-result ordering and independent custom render limits remain.
- Equipment TransformDrawData matches active equip texture references including composite body/hand textures, wings, face/back/balloon variants and known armor masks. Change only DrawData.color. Keep shader, source rectangle, ordering and equipment/appearance state unchanged. Do not draw extra skin, hide layers or change item stats.
- Native item-definition exclusions resolve sample item equip slots, including female shoe alias. Shared slots/textures are protected conservatively, even when another item uses that same visual. Custom state-dependent equipment slots and independent draw layers cannot be reliably attributed to arbitrary item IDs. No custom include list: standard registered active equipment is automatically recognized. Unsupported effects keep their native drawing or existing projectile category.
- At neutral or master disabled skip the equipment matching path. Non-neutral drawing reuses per-player sets, loaded assets only, no synchronous texture loads. Armor may leave gaps at low opacity because vanilla omits covered skin. Shader output can differ. Held-item glow texture protection is conservative; arbitrary shared texture use may affect multiple draw records.
- Debug is client-only, off by default. Record numeric first observed projectile category and equipment sample once per config revision/world; emit in update, not draw, at most one report per 120 game updates (plus an independent disabled notice). Purple accent RGB 182,154,229, standalone [PEOC]. Counts are observed draw records, not equipped item counts or complete effect coverage.
- Preview remains exact-type reflection fallback and native picker path; no new global detours, item preview override, runtime dependency, packets or server requirement. LMC discovers native scalar controls automatically; item/projectile lists stay native-only.
- Preserve icons, author, homepage, workshop identity, MIT and Fargo attribution. Use shared development standard and tML HJSON format. Update metadata only on dev/v3.0.0; no release/tag/Workshop publication.

## Runtime gates (NOT RUN)

Build + Reload and clean HJSON; native config old values/defaults; both languages; all eight previous categories and exclusion precedence; 0/50/100/150/200; neutral exact appearance; native projectile preview; new armor and vanity head/body/legs, functional/vanity accessories, wings, composite textures, standard glow masks, dyes, remote players and afterimages; exclusion and shared slot behavior, removed mod definitions, native item picker, no effect on held weapon/skin/mount/attributes/network, special custom effects and limitations; debug default, standalone heading, throttling and reconfiguration, world transitions; LMC safe mode and defaults, PEOC without LMC; Calamity/large modpack multiplayer; performance observation. No claim of compilation, runtime success or measured performance.

## Follow-up source review

- tML ModType.Clone and Cloning source inspected: scratch texture sets are now lazy, independently reset on clone, and not allocated for neutral/disabled players. Protect held-item texture and glow mask where shared; see the final renderer-index correction below for the zero-opacity path. At other values only the draw color is changed. Underlying hidden skin is still not reconstructed.
- Local equipment debug observes the actual local player's non-shadow draw, including a zero-match sample. Projectile samples include the localized projectile name and ID. Use native Lang.GetProjectileName, not a custom lookup.
- Update the static release checker to v3.0.0 (nine ranges, new fields/lists and diagnostics, shared EditorConfig packaging exclusion). Preserve final artwork digests and Workshop byte-limit check. Replace the old blanket typography restriction, which conflicts with the accepted shared Unicode standard, with invalid text/control-character checks. Historical release links are not repointed to the new notes.
- Static source and remote file checks are distinct from executing the complete local checker or tML build. Final runtime tests remain pending.

## Final renderer-index and diagnostics correction

Native PlayerDrawLayers.DrawPlayer_27_HeldItem / DrawPlayer_31_ProjectileOverArm store projectileDrawPosition as the current DrawDataCache count; DrawPlayer_RenderAllLayers compares that index while rendering. Do not remove or reorder any records. At 0% set the matched record color to transparent and shader to 0 (the default shader), without modifying player dye state. Other values preserve the shader. This supersedes the intermediate remove-at-zero implementation. Debug reports now also show unresolved projectile rules and unsupported/unresolved equipment definitions; list entries remain serialized. Quote localized strings beginning with a placeholder brace so HJSON parses them as strings. No local build performed.
- Ignore malformed definition identities with absent mod/name before resolving IDs. Match the native HJSON style observed in the accepted MSL/LMC builds: leave plain diagnostic strings unquoted where valid, retain quotes on placeholder-leading strings. Actual tML serialization remains a local validation gate.
