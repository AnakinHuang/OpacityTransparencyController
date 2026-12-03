# Projectile & Effect Opacity Controller v0.2.0

Client-only, dependency-free tModLoader 1.4.4 source prototype. Eight opacity sliders (0–100). Uses GlobalProjectile.PreDraw and spawn-source classification. No gameplay state changes. Manual type overrides are optional. Hostile, light pet, minion/sentry, pet, manual overrides, accessory source, zero-damage buff/friendly, then friendly owner classification. Spawn source may not survive network synchronization; damaging accessory projectiles may be classified as orbitals. Custom rendering, independent particles, equipment draw layers and SpriteBatch interception are not implemented. PreDraw does not guarantee all glow/trail/PostDraw effects are hidden. Disable overlapping opacity mods when testing. Not compiled or runtime-tested. Fargo wiki confirms the comparable setting; implementation is independent, not a verified reproduction.

Install: extract folder into ModSources, then Build + Reload.
