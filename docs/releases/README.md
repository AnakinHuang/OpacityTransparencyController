# Release metadata / 发行文档规范

Use `Projectile & Effect Opacity Controller vX.Y.Z - Update theme` and the same bilingual sections as [Movement Speed Limiter](https://steamcommunity.com/sharedfiles/filedetails/?id=3849511589) and [Live Mod Config](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384). Historical notes retain version-specific behavior; the v1.0.0 native input wording is clarified to reflect its integer sliders, not a separate precision textbox.

| Version | Title | Notes |
| --- | --- | --- |
| v1.0.0 | Projectile & Effect Opacity Controller v1.0.0 - Initial Stable Release | [Notes](v1.0.0.md) |
| v1.0.1 | Projectile & Effect Opacity Controller v1.0.1 - Workshop Metadata & Visual Update | [Notes](v1.0.1.md) |
| v2.0.1 | Projectile & Effect Opacity Controller v2.0.1 - Series Integration | [Notes](https://github.com/AnakinHuang/ProjectileEffectOpacity/blob/v2.0.1/RELEASE_NOTES.md) |
| v3.0.0 | Projectile & Effect Opacity Controller v3.0.0 - Equipment Appearance & Diagnostics | [Candidate notes](../../RELEASE_NOTES.md) |

## Repository About description

Projectile & Effect Opacity Controller - independent projectile visibility controls for Terraria and tModLoader 1.4.4. Manual classification and exclusions, English and Simplified Chinese. Client-only, no additional mod dependencies.

Version-neutral description for both published and candidate versions. The GitHub connector used for source changes does not expose release or repository metadata editing. Use an authenticated GitHub CLI from the integration branch:

```powershell
gh auth status
gh repo edit AnakinHuang/ProjectileEffectOpacity --description "Projectile & Effect Opacity Controller - independent projectile visibility controls for Terraria and tModLoader 1.4.4. Manual classification and exclusions, English and Simplified Chinese. Client-only, no additional mod dependencies."
gh release edit v1.0.0 --repo AnakinHuang/ProjectileEffectOpacity --title "Projectile & Effect Opacity Controller v1.0.0 - Initial Stable Release" --notes-file docs/releases/v1.0.0.md
gh release edit v1.0.1 --repo AnakinHuang/ProjectileEffectOpacity --title "Projectile & Effect Opacity Controller v1.0.1 - Workshop Metadata & Visual Update" --notes-file docs/releases/v1.0.1.md
```

Do not change historical tags or binaries. The v2.0.1 tag and asset links in prepared notes become valid at publication. Publish only after the coordinated series gate.
