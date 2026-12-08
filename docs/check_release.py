#!/usr/bin/env python3
"""Static repository checks only; not a build, profiler or package inspector."""
import argparse
import hashlib
from pathlib import Path
import re
import struct
from normalize_text import localization_issues

parser = argparse.ArgumentParser()
parser.add_argument("--final", action="store_true")
args = parser.parse_args()
root = Path(__file__).resolve().parents[1]
errors = []

def require(ok, message):
    if not ok:
        errors.append(message)

def read(name):
    p = root / name
    require(p.is_file(), "Missing " + name)
    return p.read_text(encoding="utf-8-sig") if p.is_file() else ""

def png_size(name):
    p = root / name
    if not p.is_file():
        return None
    with p.open("rb") as file:
        h = file.read(24)
    if len(h) != 24 or h[:8] != bytes.fromhex("89504e470d0a1a0a") or h[12:16] != b"IHDR":
        return None
    return struct.unpack(">II", h[16:24])

build = dict(line.split(" = ", 1) for line in read("build.txt").splitlines() if " = " in line)
expected_title = "[c/BDA3F5:Opacity & Transparency] [c/E3C989:Controller] [c/BDA3F5:透明度][c/E3C989:控制器]"
require(build.get("displayName") == expected_title, "Bilingual native title and collection suffix colors")
clean_title = re.sub(r"\[c/[0-9A-Fa-f]{6}:([^\]]+)\]", r"\1", build.get("displayName", ""))
require(clean_title == "Opacity & Transparency Controller 透明度控制器" and len(clean_title.encode("utf-8")) < 128, "Clean Workshop title and UTF-8 limit")
require(build.get("version") == "3.0.0", "Expected v3.0.0")
require(build.get("side") == "Client", "Expected Client side")
require(build.get("homepage") == "https://github.com/AnakinHuang/OpacityTransparencyController", "Source homepage")
require(not any(build.get(k) for k in ("modReferences", "weakReferences")), "Unexpected dependencies")
for pattern in (".git/*", ".idea/*", ".vs/*", "bin/*", "obj/*", "*.csproj", "*.md", "Properties/*", ".gitignore", ".editorconfig", "docs/*", ".vscode/*", "*.user", "*.suo", "*.tmod", "*.sln.DotSettings.user", ".DS_Store", "Thumbs.db", "description_workshop.txt"):
    require(pattern in build.get("buildIgnore", "").split(", "), "Missing exclusion " + pattern)
require(".gitattributes" in build.get("buildIgnore", "").split(", "), "Exclude Git attributes")
require((root / ".gitattributes").is_file() and "* text=auto eol=lf" in read(".gitattributes"), "LF checkout policy")
# OTC-specific configuration and localization contract.
config = read("OpacityConfig.cs")
require("ConfigScope.ClientSide" in config, "Expected client config")
require("BackgroundColor(57, 45, 80, 216)" in config, "Native page theme")
require("DefaultValue(true)" in config and "Enabled { get; set; } = true" in config, "Enabled default")
fields = ("Minions", "Pets", "LightPets", "OwnProjectiles", "OtherProjectiles",
          "AccessoryOrbitals", "AuraEffects", "HostileProjectiles", "EquipmentAppearance",
          "HeadAppearance", "BodyAppearance", "LegAppearance", "WeaponAppearance", "MountAppearance", "GrapplingHooks", "WingAppearance", "ShoeAppearance")
require(config.count("Range(0, 200), Increment(1), Slider") == len(fields), "Expected seventeen ranges")
for field in fields:
    require(re.search(r"\[DefaultValue\(100\), Range\(0, 200\), Increment\(1\), Slider\]\s+\[BackgroundColor\(81, 65, 111, 224\)\]\s+\[SliderColor\(189, 163, 245\)\]\s+public int "
                      + field + r" \{ get; set; \} = 100;", config) is not None,
            "Range/default/step " + field)
require(re.search(r"\[DefaultValue\(false\)\]\s+\[BackgroundColor\(81, 65, 111, 224\)\]\s+public bool DebugMode \{ get; set; \}", config)
        is not None, "Debug default off")
for field in ("ExcludedEquipment", "ExcludedWeapons", "ExcludedMounts"):
    require("List<ItemDefinition> " + field in config, "Missing item exclusion " + field)
require("OpacityRuleCache.Invalidate()" in config, "Cache invalidation on native save")
require(re.search(r"\[DefaultValue\(false\)\]\s+\[BackgroundColor\(116, 46, 53\)\]\s+public bool ForceAbsoluteOpacity", config) is not None, "Force absolute default off and risk style")
require("config.PreferFinalOpacity || config.ForceAbsoluteOpacity" in read("Common/Rendering/AppearanceDrawHooks.cs"), "Force implies final pass")
require("AbsoluteOpacity.Replace" in read("Common/Rendering/EquipmentAppearancePlayer.cs"), "Scoped absolute color path")
equipment = read("Common/Rendering/EquipmentAppearancePlayer.cs")
require("override void TransformDrawData(ref PlayerDrawSet drawInfo)" in equipment, "Native equipment hook")
require("opacity == 100" in equipment and "entry.color = Color.Transparent;" in equipment and
        "entry.shader = 0;" in equipment and "data.RemoveAt(" not in equipment,
        "Neutral/zero path and retained draw indices")
require("IsExcludedEquipment" in equipment and "preserved.Contains(entry.texture)" in equipment,
        "Equipment exclusion priority")
diagnostics = read("Common/Diagnostics/OpacityDiagnostics.cs")
require('Main.NewText("[OTC]", Accent)' in diagnostics, "Standalone diagnostic header")
for field in ("OrbitalTypes", "AuraTypes", "ExcludedTypes", "WeaponProjectileTypes", "GrapplingHookTypes"):
    require("List<ProjectileDefinition> " + field in config, "Missing rule list " + field)

def keys(lang):
    data = read("Localization/Config/" + lang + "_Mods.ProjectileEffectOpacity.hjson")
    require(data.endswith("\n"), lang + ": trailing newline")
    require(data.splitlines()[0] == 'DisplayName: "' + expected_title + '"', lang + ": identical bilingual native title")
    result = []
    stack = []
    multiline = False
    for line in data.splitlines():
        if line.strip() == "'''":
            multiline = not multiline
            continue
        if multiline:
            continue
        if not line.strip():
            continue
        if line.strip() == "}":
            if stack:
                stack.pop()
            else:
                require(False, lang + ": unexpected closing group")
            continue
        key, sep, value = line.strip().partition(":")
        require(bool(sep), lang + ": key syntax " + key)
        full = ".".join(stack + [key])
        result.append(full)
        if value.strip() == "{":
            stack.append(key)
    require(not multiline, lang + ": unclosed multiline string")
    require(not stack, lang + ": unclosed group")
    require(len(set(result)) == len(result), lang + ": unique keys")
    for field in ("Enabled", "DebugMode", "IncludeAttachedDrawLayers", "PreferFinalOpacity", "ForceAbsoluteOpacity", "ShowStatusBuff") + fields + ("ExcludedEquipment", "ExcludedWeapons", "ExcludedMounts", "OrbitalTypes", "AuraTypes", "ExcludedTypes", "WeaponProjectileTypes", "GrapplingHookTypes"):
        for suffix in ("Label", "Tooltip"):
            require("Configs.OpacityConfig." + field + "." + suffix in result,
                    lang + ": missing " + field + "." + suffix)
    for header in ("General", "Projectiles", "Armor", "Accessories", "WeaponsAndTravel", "ManualClassification", "Exclusions"):
        require("Configs.OpacityConfig.Headers." + header in result, lang + ": missing section " + header)
    for field in ("Settings", "Disabled", "Samples", "Yes", "No", "Lists",
                  "Projectile", "Equipment", "IgnoredRules", "Excluded", "Unclassified", "FinalAvailability", "ExtraLists"):
        require("Diagnostics." + field in result, lang + ": missing diagnostic " + field)
    return result

require(keys("en-US") == keys("zh-Hans"), "Localization keys/order differ")
# VI-D2: public map layer, independent local setting, no avatar render or state mutation.
map_layer = read("Common/Map/InvisibleSelfMapLayer.cs")
map_policy = read("Common/Map/InvisibleMapPolicy.cs")
require("class InvisibleSelfMapLayer : ModMapLayer" in map_layer and "context.Draw(" in map_layer and "player.Center / 16f" in map_layer and "player.invis" in map_layer, "Native public map overlay for local invisible self")
require("OpacityStatistics.TryLocalPlayer" in map_layer and "!player.dead" in map_layer and "Main.mapEnabled" in map_layer and "InvisibleMapPolicy.ValidPosition" in map_layer and "InvisibleMapPolicy.ValidScale" in map_layer, "Map local alive and coordinate guards")
require(not any(t in map_layer for t in ("On_", "IL_", "SpriteBatch.Begin", "SpriteBatch.End", "player.invis =", "Main.player[", "NetMessage", "RenderTarget2D", "DrawPlayerHead")), "Map layer has no gameplay mutation or head rendering")
require("config.Enabled" not in map_layer and "Color.White * alpha" in map_layer and "tile, Accent" in map_layer and "Math.Clamp(percent, 20, 100)" in map_policy, "Independent map opacity, bounded pulse and solid border")
require(re.search(r"\[DefaultValue\(false\)\]\s+\[BackgroundColor\(81, 65, 111, 224\)\]\s+public bool ShowInvisibleSelfOnMap", config) is not None and re.search(r"\[DefaultValue\(55\), Range\(20, 100\), Increment\(1\), Slider\]", config) is not None, "Map opt-in and alpha default")
require(re.search(r"\[DefaultValue\(true\)\]\s+\[BackgroundColor\(81, 65, 111, 224\)\]\s+public bool InvisibleMapBorder \{ get; set; \} = true;", config) is not None and re.search(r"\[DefaultValue\(false\)\]\s+\[BackgroundColor\(81, 65, 111, 224\)\]\s+public bool InvisibleMapPulse", config) is not None, "Solid border default on, pulse off")
for name, digest in (("MapSelfMarker.png", "2bffc63eb38489ff4018b4c925b8804f5eebc960"), ("MapSelfBorder.png", "fadce081826f84c93e4b0167df5ccf91311685af")):
    rel = "Common/Map/" + name
    raw = (root / rel).read_bytes()
    require(png_size(rel) == (20, 20) and hashlib.sha1(b"blob " + str(len(raw)).encode() + b"\0" + raw).hexdigest() == digest, "Fixed map marker asset " + name)
for lang in ("en-US", "zh-Hans"):
    loc = keys(lang)
    for field in ("ShowInvisibleSelfOnMap", "InvisibleMapOpacity", "InvisibleMapBorder", "InvisibleMapPulse"):
        for suffix in ("Label", "Tooltip"):
            require("Configs.OpacityConfig." + field + "." + suffix in loc, lang + ": map setting " + field)
    require("Configs.OpacityConfig.Headers.MapVisibility" in loc and "MapVisibility.SelfMarker" in loc, lang + ": map title and hover")
# Phase VI-C: native status with legacy Panel Mode, exact icon and bounded publisher.
status = read("Common/Status/OpacityStatusSystem.cs")
status_buff = read("Common/Status/OpacityStatusBuff.cs")
require(re.search(r"\[DefaultValue\(true\)\]\s+\[BackgroundColor\(81, 65, 111, 224\)\]\s+public bool ShowStatusBuff \{ get; set; \} = true;", config) is not None, "Status default on")
require(all(token in status for token in ('"RegisterStatusBuffV1", Mod, buffType, true, 3, true', "IsStatusBuffPanelOpenV1", "PublishStatusBuffRowsV1", "UnregisterStatusBuffV1", "Player.MaxBuffs", "drawObservation=not-instrumented")), "Optional SBM Panel Mode and native lifetime")
require("StatusBuffPolicy.Decide" in status and "StatusBuffPolicy.PublishTicks" in status and "OpacityStatistics.GetRows()" in status, "Bounded open-only statistics publication")
require("public override bool RightClick" in status_buff and "return false;" in status_buff and "OpacityStatisticsUISystem" in status_buff and not re.search(r"\boverride\s+\w+\s+(?:PreDraw|PostDraw)\s*\(", status_buff), "Native status input and inherited drawing")
require((root / "Common/Status/OpacityStatusBuff.png").read_bytes() == (root / "icon_small.png").read_bytes(), "Exact native small icon")
for lang in ("en-US", "zh-Hans"):
    loc = read("Localization/Config/" + lang + "_Mods.ProjectileEffectOpacity.hjson")
    require("StatusDisplay:" in loc and "OpacityStatusBuff:" in loc, lang + ": status localization")
# Phase VI-B: common read-only statistics and independent HUD.
statistics = read("Common/Diagnostics/OpacityStatistics.cs")
public_api = read("ProjectileEffectOpacity.cs")
require(all(token in public_api for token in ("GetStatisticsApiVersion", "GetStatisticsRowsV1", "GetHudApiVersion", "GetHudSurfaceIdsV1", "GetHudStateV1")), "Common V1 API")
require(statistics.count('Multiplier("') == 17 and statistics.count('Rule("') == 8 and statistics.count("Flag(") == 9 and statistics.count('Row("Mode",') == 3 and statistics.count('Row("Rules",') == 2, "37 statistics rows")
require("OpacityRuleCache.Prepare" not in statistics and "Main.projectile" not in statistics and "CopyRows(cached)" in statistics, "Observational statistics, independent row copies")
require("OpacityStatistics.Invalidate()" in config and "ProjectilesPrepared(c)" in statistics and "EquipmentPrepared(c)" in statistics, "Cache validity")
require("RegisterReadOnlyPanel" in read("Common/LiveConfigCompatibility.cs"), "Optional LMC statistics")
require("committed = true" in read("Common/Diagnostics/OpacityStatisticsUISystem.cs") and "OpacityStatisticsPolicy.Recent" in read("Common/Diagnostics/OpacityStatisticsUISystem.cs"), "Committed statistics HUD state")
require((root / "docs/test_statistics_policy.py").is_file() and "Unexpected OTC policy cases" in read("docs/statistics_policy_tests.cs.txt"), "Pure statistics policies")

require({p.relative_to(root).as_posix() for p in (root / "Localization").rglob("*.hjson")} == {"Localization/Config/en-US_Mods.ProjectileEffectOpacity.hjson", "Localization/Config/zh-Hans_Mods.ProjectileEffectOpacity.hjson"}, "Exact native localization paths; review and back up obsolete duplicates")
require((root / "ProjectileEffectOpacity.csproj").is_file() and "class ProjectileEffectOpacity : Mod" in read("ProjectileEffectOpacity.cs"), "Published internal identity")
require(not (root / "OpacityTransparencyController.csproj").exists() and not (root / "OpacityTransparencyController.cs").exists(), "No abandoned renamed identity")
require(root.name == "ProjectileEffectOpacity", "Source folder must be ProjectileEffectOpacity (repository name is different)")
license_text = read("LICENSE")
require("Fargo Team" in license_text and license_text.count("MIT License") >= 2,
        "Missing packaged third-party MIT attribution")
require("Fargo Team" in read("THIRD_PARTY_NOTICES.md"), "Missing third-party notice")
for name, size in (("icon.png", 80), ("icon_small.png", 30), ("icon_workshop.png", 512)):
    require(png_size(name) == (size, size), "Invalid icon " + name)
readme = read("README.md")
require("version-3.0.0-" in readme, "README version")
require("MIT License" in read("LICENSE"), "Missing MIT license")
require("## 3.0.0 " in read("CHANGELOG.md"), "Changelog version")
for name in ("description.txt", "description_workshop.txt", "changelog.txt", "RELEASE_NOTES.md", "docs/review_v3.0.0.md", "docs/development_standard.md"):
    require(bool(read(name).strip()), "Empty " + name)

# Steam Workshop descriptions are limited to 8000 UTF-8 bytes, not characters.
# Account for both the on-disk file and a Windows CRLF copy with a UTF-8 BOM.
workshop_path = root / "description_workshop.txt"
workshop_text = read("description_workshop.txt")
workshop_bytes = max(
    workshop_path.stat().st_size if workshop_path.is_file() else 0,
    len(workshop_text.replace("\n", "\r\n").encode("utf-8")) + 3,
)
require(workshop_bytes <= 8000, f"Workshop description exceeds 8000 UTF-8 bytes: {workshop_bytes}")
for p in root.rglob("*.cs"):
    if not any(x in (".git", "bin", "obj") for x in p.relative_to(root).parts):
        require(not re.search(r"^(<<<<<<<|=======|>>>>>>>)", p.read_text(encoding="utf-8-sig"), re.M), "Merge markers " + str(p))
# The shared series standard intentionally allows Unicode punctuation in
# documentation/localization. Detect corrupt decoded text and unexpected
# ASCII control characters rather than rejecting legitimate typography.
for path in root.rglob("*"):
    if not path.is_file() or any(part in {".git", ".idea", ".vs", ".vscode", "bin", "obj", "__pycache__"} for part in path.relative_to(root).parts):
        continue
    if path.suffix in {".cs", ".hjson", ".md", ".txt", ".py", ".json", ".csproj"} or path.name in {".gitignore", "LICENSE"}:
        content = read(str(path.relative_to(root)))
        require(chr(0xFFFD) not in content and not any(ord(c) < 32 and c not in "\t\n\r" for c in content),
                "Corrupt text/control character: " + str(path.relative_to(root)))
if args.final:
    expected_icons = {
        "icon.png": "24e5097d0cfd50a0c66ad74543c57e357f7009dfd1de863e2c0161098107322a",
        "icon_small.png": "492a284d5be436b0c28ff4788b6aee0444ff5fc92deb3b001fc4359e2354cbec",
        "icon_workshop.png": "3f0e42f9518ba90a4dfef70deca3b93391f5efc16935e4549ef424763cdf5256",
    }
    for name, digest in expected_icons.items():
        p = root / name
        require(p.is_file() and hashlib.sha256(p.read_bytes()).hexdigest() == digest,
                "Final supplied artwork differs: " + name)
    for name in ("icon.png", "icon_workshop.png"):
        require(name in readme, "Missing README icon reference " + name)
    for name in ("docs/releases/v1.0.0.md", "docs/releases/v1.0.1.md", "docs/releases/README.md"):
        require(bool(read(name).strip()), "Empty " + name)
    expected = ["demo_en.png", "demo_zh.png", "settings_en.png", "settings_zh.png"]
    seen = {}
    for name in expected:
        rel = "docs/screenshots/" + name
        require(png_size(rel) is not None and rel in readme, "Missing screenshot/reference " + rel)
        if (root / rel).is_file():
            digest = hashlib.sha256((root / rel).read_bytes()).hexdigest()
            if digest in seen:
                require(False, "Duplicate screenshot; verify and replace: " + seen[digest] + " / " + name)
            seen[digest] = name
# Shared file naming; framework/culture/version exceptions are intentional.
for path in (root / "docs").rglob("*"):
    if not path.is_file() or "__pycache__" in path.parts:
        continue
    require("-" not in path.name, "Nonstandard hyphenated documentation/resource name: " + str(path.relative_to(root)))
    if path.suffix.lower() in {".png", ".jpg", ".jpeg", ".webp", ".gif"}:
        require(re.fullmatch(r"[a-z][a-z0-9]*(?:_[a-z0-9]+)*\.[a-z0-9]+", path.name) is not None,
                "Nonstandard visual asset name: " + str(path.relative_to(root)))
        require(re.search(r"_\d+_(?:en|zh)(?:_|\.)", path.name) is None,
                "Image sequence must follow language: " + str(path.relative_to(root)))
for path in root.iterdir():
    if path.is_file() and path.suffix in {".md", ".txt", ".py", ".png"}:
        require("-" not in path.name, "Nonstandard hyphenated root file: " + path.name)
standard_bytes = (root / "docs/development_standard.md").read_bytes()
standard_hash = hashlib.sha1(b"blob " + str(len(standard_bytes)).encode() + b"\0" + standard_bytes).hexdigest()
require(standard_hash == "0c969a99ac092c48e592fa7d671e45a4fb9dd9b8", "Canonical four-mod standard blob")
# Shared canonical localization lint (read-only, never rewrite translations).
for loc in sorted((root / "Localization").rglob("*.hjson")):
    for issue in localization_issues(loc.read_bytes()):
        require(False, f"{loc.relative_to(root)}: {issue}")
for error in errors:
    print("ERROR:", error)
if errors:
    raise SystemExit(1)
print("Static checks passed; compilation, visual review and package inspection remain separate.")
