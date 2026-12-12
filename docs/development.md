# Development and release

Place the source in `ModSources/ProjectileEffectOpacity` for tModLoader 1.4.4 and keep the generated targets. Use `python docs/check_release.py` for preparation and `python docs/check_release.py --final` for the target version. Check the bilingual copy and local links. Changes to the packaged description or changelog need a fresh Build + Reload and package inspection before distributing a new binary.

源码目录使用 `ModSources/ProjectileEffectOpacity`。检查中英文案、链接和目标版本。改动了随模组打包的简介或更新日志时，请先重新构建并检查实际包，再分发新文件。

See [historical v3.0.0 review](review_v3.0.0.md), [shared development standard](development_standard.md), [historical v2.0.1 review](review_v2.0.1.md), [feature freeze](validation_feature_freeze_v2.0.1.md), [historical review](release_readiness.md) and [publishing](publishing.md). Use the [release metadata archive](releases/README.md) for historical release text only; never move a published tag or replace its binary. Use the source folder and project `ProjectileEffectOpacity` (the repository name is different). Final publication follows series acceptance; verify submission and public visibility separately.

For the current package scope and version-specific acceptance, see [release notes](../RELEASE_NOTES.md), [release index](releases/README.md) and [shared development standard](development_standard.md). Historical reviews are evidence of their respective revisions, not current release gates.
