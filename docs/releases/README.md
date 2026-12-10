# Release metadata / 发行文档规范

Use `Opacity & Transparency Controller vX.Y.Z - Update theme` and the same bilingual sections as [Movement Speed Limiter](https://steamcommunity.com/sharedfiles/filedetails/?id=3849511589) and [Live Mod Config](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384). Historical notes retain version-specific behavior; the v1.0.0 native input wording is clarified to reflect its integer sliders, not a separate precision textbox.

| Version | Title | Notes |
| --- | --- | --- |
| v1.0.0 | Opacity & Transparency Controller v1.0.0 - Initial Stable Release | [Notes](v1.0.0.md) |
| v1.0.1 | Opacity & Transparency Controller v1.0.1 - Workshop Metadata & Visual Update | [Notes](v1.0.1.md) |
| v2.0.1 | Opacity & Transparency Controller v2.0.1 - Series Integration | [Notes](https://github.com/AnakinHuang/OpacityTransparencyController/blob/v2.0.1/RELEASE_NOTES.md) |
| v3.0.0 | Opacity & Transparency Controller v3.0.0 - Equipment Appearance & Diagnostics | [Archived notes](v3.0.0.md) |
| v4.1.1 | Opacity & Transparency Controller v4.1.1 - Series Consolidation | [Current notes](../../RELEASE_NOTES.md) |

## Repository About description

Opacity & Transparency Controller - independent projectile visibility controls for Terraria and tModLoader 1.4.4. Manual classification and exclusions, English and Simplified Chinese. Client-only, no additional mod dependencies.

Version-neutral description for both published and candidate versions. The GitHub connector used for source changes does not expose release or repository metadata editing. Use an authenticated GitHub CLI from the integration branch:

```powershell
gh auth status
gh repo edit AnakinHuang/OpacityTransparencyController --description "Opacity & Transparency Controller - independent projectile visibility controls for Terraria and tModLoader 1.4.4. Manual classification and exclusions, English and Simplified Chinese. Client-only, no additional mod dependencies."
gh release edit v1.0.0 --repo AnakinHuang/OpacityTransparencyController --title "Opacity & Transparency Controller v1.0.0 - Initial Stable Release" --notes-file docs/releases/v1.0.0.md
gh release edit v1.0.1 --repo AnakinHuang/OpacityTransparencyController --title "Opacity & Transparency Controller v1.0.1 - Workshop Metadata & Visual Update" --notes-file docs/releases/v1.0.1.md
```

Do not change historical tags or binaries. The v2.0.1 tag and asset links in prepared notes become valid at publication. The v4.1.1 stable package has been accepted by the maintainer.
