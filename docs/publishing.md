# Publishing checklist / 发布清单

1. Pull main and confirm build.txt version 1.0.0. Use the tModLoader 1.4.4 stable branch.
2. Build + Reload and verify no errors or warnings; inspect both languages, icon rendering, default/disabled settings and the eight sliders.
3. Inspect the generated ProjectileEffectOpacity.tmod: both MIT notices in LICENSE, both HJSON files, icons and description. Verify docs, IDE files, project files and previous .tmod files are excluded.
4. Publish via Workshop → Develop Mods → Publish. Use icon_workshop.png and the bilingual description_workshop.txt; verify changelog.txt appears as Change Notes. Review visibility and tags before confirming.
5. Create tag v1.0.0 on the exact tested source commit and GitHub Release with RELEASE_NOTES.md; attach the exact tested ProjectileEffectOpacity.tmod. Do not publish an untested or stale binary.
6. Verify Workshop subscription/download on a clean installation; check the published version and description. Update README links with the real Workshop ID and release asset URL once available.

No server-side dependency or mod references should be declared. The mod is a client-side quality-of-life tool. Suggested Workshop tags: Quality of Life, Client-side (if available), English and Simplified Chinese where supported; use the actual publishing UI choices.
