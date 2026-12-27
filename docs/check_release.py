#!/usr/bin/env python3
"""Static repository checks only; not a build, profiler or package inspector."""
import argparse
import hashlib
from pathlib import Path
import re
import struct
from normalize_text import localization_issues
from functools import lru_cache
from publication_contract import audit_release_version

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
require(audit_release_version(build, "OpacityTransparencyController", args.final), "Tracked build version / final release target")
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
          "AccessoryOrbitals", "AuraEffects", "CustomProjectiles", "HostileProjectiles", "EquipmentAppearance",
          "HeadAppearance", "BodyAppearance", "LegAppearance", "ArmorSetEffects", "WeaponAppearance", "MountAppearance", "GrapplingHooks", "WingAppearance", "ShoeAppearance")
# The native precision editor replaced the stock Slider attribute. Validate
# the actual attributed member inventory, not a legacy attribute count.
def precision_prefix(default, low, high, step=1):
    attrs = (
        f"[DefaultValue({default}), Range({low}, {high}), Increment({step})]",
        "[BackgroundColor(81, 65, 111, 224)]",
        "[SliderColor(189, 163, 245)]",
        "[CustomModConfigItem(typeof(OpacityAdjustmentElement))]",
    )
    return r"\s+".join(re.escape(attr) for attr in attrs) + r"\s+"

ordinary_prefix = precision_prefix(100, 0, 200)
ordinary_members = re.findall(ordinary_prefix + r"public int (\w+)\b", config)
require(sorted(ordinary_members) == sorted(fields + ("GlobalOpacity", "GlobalOpacityScale")),
        "Expected category/global ranges only; special rules use the nested editor")
for field in fields:
    backing = field[0].lower() + field[1:]
    require(re.search(ordinary_prefix + r"public int " + field +
                      r" \{ get => " + backing + r"; set => SetBase\(ref " + backing + r", value\); \}", config) is not None and
            re.search(r"(?m)^\s*private int " + backing + r" = 100;\s*$", config) is not None,
            "Range/default/step " + field)
require(re.search(r"\[DefaultValue\(false\)\]\s+\[BackgroundColor\(81, 65, 111, 224\)\]\s+public bool DebugMode \{ get; set; \}", config)
        is not None, "Debug default off")
for field in ("ExcludedEquipment", "ExcludedWeapons", "ExcludedMounts"):
    require("List<ItemDefinition> " + field in config, "Missing item exclusion " + field)
require("OpacityRuleCache.Invalidate()" in config, "Cache invalidation on native save")
require("public OpacityDrawMode DrawingMode { get; set; } = OpacityDrawMode.Normal;" in config and
        "[DefaultValue(OpacityDrawMode.Normal)]" in config and "JsonProperty(\"ForceAbsoluteOpacity\"," in config and
        "legacyAbsolute == true ? OpacityDrawMode.Absolute" in config and
        "internal bool ForceAbsoluteOpacity => DrawingMode == OpacityDrawMode.Absolute;" in config,
        "Normal drawing default, legacy absolute migration and scoped risk mode")
require("config.PreferFinalOpacity || config.ForceAbsoluteOpacity" in read("Common/Rendering/AppearanceDrawHooks.cs"), "Force implies final pass")
require("AbsoluteOpacity.Replace" in read("Common/Rendering/EquipmentAppearancePlayer.cs"), "Scoped absolute color path")
equipment = read("Common/Rendering/EquipmentAppearancePlayer.cs")
require("override void TransformDrawData(ref PlayerDrawSet drawInfo)" in equipment, "Native equipment hook")
require("opacity == 100" in equipment and "entry.color = Color.Transparent;" in equipment and
        "entry.shader = 0;" in equipment and "data.RemoveAt(" not in equipment,
        "Neutral/zero path and retained draw indices")
require("IsExcludedEquipment" in equipment and "preserved.Contains(entry.texture)" in equipment,
        "Equipment exclusion priority")
extended_layers = read("Common/Rendering/ExtendedAppearanceLayers.cs")
require("decision.HasValue && !protectedTexture" in equipment and
        "ExtendedAppearanceLayers.TryGet(actualLayer, out var anchor)" in equipment and
        "ExtendedAppearanceLayers.IsEquipmentExcluded(anchor, player, config)" in equipment and
        "IsEquipmentExcluded(anchor, player, config)" in extended_layers and
        "slot > 0 && OpacityRuleCache.IsExcludedEquipment(type, slot)" in extended_layers,
        "E.4-r1 explicit layer rules respect known equipment exclusions")
diagnostics = read("Common/Diagnostics/OpacityDiagnostics.cs")
require('Main.NewText("[OTC]", accent)' in read("Common/Diagnostics/OpacityStatistics.cs"), "Standalone explicit statistics header")
for field in ("OrbitalTypes", "AuraTypes", "ExcludedTypes", "WeaponProjectileTypes", "GrapplingHookTypes"):
    require("List<ProjectileDefinition> " + field in config, "Missing rule list " + field)

@lru_cache(maxsize=2)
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
    for field in ("Enabled", "DebugMode", "SkipZeroOpacityDraws", "SuppressHiddenParticles", "ProtectCombatCues", "IncludeAttachedDrawLayers", "DrawingMode", "ShowStatusBuff", "SyncGlobalOpacity", "GlobalOpacity", "ScaleGlobalOpacity", "GlobalOpacityScale") + fields + ("ExcludedEquipment", "ExcludedWeapons", "ExcludedMounts", "OrbitalTypes", "AuraTypes", "ExcludedTypes", "WeaponProjectileTypes", "GrapplingHookTypes", "PlayerLayerRules", "AutoExtendedDrawing", "ExtendedDrawRules"):
        for suffix in ("Label", "Tooltip"):
            require("Configs.OpacityConfig." + field + "." + suffix in result,
                    lang + ": missing " + field + "." + suffix)
    for header in ("General", "Projectiles", "Armor", "Accessories", "WeaponsAndTravel", "ManualClassification", "Exclusions", "ExperimentalDrawing"):
        require("Configs.OpacityConfig.Headers." + header in result, lang + ": missing section " + header)
    for field in ("Settings", "Disabled", "Samples", "Yes", "No", "Lists",
                  "Projectile", "Equipment", "IgnoredRules", "Excluded", "Unclassified", "FinalAvailability", "ExtraLists"):
        require("Diagnostics." + field in result, lang + ": missing diagnostic " + field)
    return result

require(keys("en-US") == keys("zh-Hans"), "Localization keys/order differ")
# Parse with the actual HJSON grammar as well as our stricter native layout lint.
# Python dependency is release tooling only, never part of the tML mod.
try:
    import hjson
except ImportError:
    hjson = None
    require(not args.final, "Final release requires HJSON parser: python -m pip install -r docs/requirements_release.txt")
    if not args.final:
        print("HJSON grammar audit skipped (install docs/requirements_release.txt for the full gate).")

def unique_pairs(pairs):
    result = {}
    for key, value in pairs:
        if key in result:
            raise ValueError("duplicate HJSON key: " + key)
        result[key] = value
    return result

def parsed_keys(value, prefix=""):
    if not isinstance(value, dict):
        raise ValueError("localization root/group must be an object")
    out = []
    for key, item in value.items():
        full = prefix + key
        out.append(full)
        if isinstance(item, dict):
            out.extend(parsed_keys(item, full + "."))
        elif not isinstance(item, str):
            raise ValueError("localization leaf must be text: " + full)
    return out

if hjson is not None:
    for lang in ("en-US", "zh-Hans"):
        try:
            data = read("Localization/Config/" + lang + "_Mods.ProjectileEffectOpacity.hjson")
            actual = parsed_keys(hjson.loads(data, object_pairs_hook=unique_pairs))
            require(actual == keys(lang), lang + ": parsed HJSON keys/order differ from native layout")
        except (ValueError, TypeError) as exc:
            require(False, lang + ": HJSON grammar: " + str(exc))

registry = read("Common/Rendering/ExtendedDrawRegistry.cs")
for target, category in (("Ares", "Minions"), ("Tesla", "AccessoryOrbitals"), ("Inferno", "AuraEffects"), ("VoidField", "AccessoryOrbitals"), ("ProfanedShield", "AccessoryOrbitals"), ("StardustGuardian", "Minions"), ("ZenithGuardian", "Minions"), ("EndogenesisGlow", "Minions")):
    require(f'[JsonProperty("{target}DrawMode", DefaultValueHandling = DefaultValueHandling.Ignore)]' in config and
            f'[JsonProperty("{target}DrawOpacity", DefaultValueHandling = DefaultValueHandling.Ignore)]' in config and
            not re.search(r"public (?:int|ExtendedDrawMode) " + target + r"Draw(?:Mode|Opacity)\b", config),
            "E.3 private read-only migration aliases " + target)
    require(re.search(r"ExtendedDrawTarget\." + target + r' => new\("[^"]+", ExtendedDrawMode\.' + category + r"\)", registry) is not None,
            "B.2 default category " + target)
for mode in ("FollowDefault", "Preserve", "Custom", "Minions", "Pets", "LightPets", "OwnProjectiles", "OtherProjectiles", "AccessoryOrbitals", "AuraEffects", "ArmorSetEffects", "EquipmentAppearance", "HeadAppearance", "BodyAppearance", "LegAppearance", "WingAppearance", "ShoeAppearance", "WeaponAppearance", "MountAppearance", "GrapplingHooks"):
    for lang in ("en-US", "zh-Hans"):
        for suffix in ("Label", "Tooltip"):
            require("Configs.ExtendedDrawMode." + mode + "." + suffix in keys(lang), lang + ": B.2 mode " + mode)
require("c.EffectiveOpacity(basis)" in registry and "ExtendedDrawMode.Preserve" in registry and "ExperimentalDrawingEnabled" not in registry,
        "Formal single scaled basis with preserve and no isolation")
require("ProjectileID.StardustGuardian" in read("Common/Rendering/ExtendedDrawHooks.cs") and
        "[OTC][GUARDIAN]" in read("Common/Rendering/ExtendedDrawHooks.cs"), "B.2 guardian identity diagnostics")
retired = ("ExperimentalDrawingEnabled", "ExperimentalAresOpacity", "ExperimentalTeslaOpacity",
           "ExperimentalInfernoOpacity", "GuardianDrawProbe", "ExperimentalHideStardustGuardian",
           "ExperimentalMetaballEnabled", "ExperimentalVoidFieldOpacity")
require(not any(re.search(r"public (?:bool|int) " + name + r"\b", config) for name in retired),
        "E.2 temporary controls retired")
special_section = config.split('[Header("ExperimentalDrawing")]', 1)[1].split('[Header("StatusDisplay")]', 1)[0]
require(re.findall(r"public\s+(?:bool|List<ExtendedDrawRule>)\s+(\w+)", special_section) ==
        ["AutoExtendedDrawing", "ExtendedDrawRules"] and len(re.findall(r"\bpublic\b", special_section)) == 2,
        "E.1 exactly two visible special drawing settings")
require(all(t in config for t in ("MigrateLegacyDrawing();", "legacyDraw = null;",
        "if (AutoExtendedDrawing && legacyDraw != null)", "old.Mode == ExtendedDrawMode.FollowDefault",
        "ExtendedDrawRules.Exists(", "migrated ??= new(ExtendedDrawRules)",
        "GlobalOpacityPolicy.Clamp(old.Opacity ?? 100)")),
        "E.3 migration preserves explicit rules, defaults, global scale and list isolation")
extended = read("Common/Rendering/ExtendedDrawHooks.cs")
require(all(t in extended for t in ("new ILHook(", "DrawLimbs", "DrawLineBetter", "TeslaAura", "DrawInfernoRings", "ExtendedDrawRegistry.Resolve", "IsExcludedProjectile", "hook.Dispose()", "Main.dedServ", "matches.Count != 1")), "B.1 hook and fallback contract")
# B.2-r1: verified defaults, exact diagnostics, guarded opt-in native probe.
layers = read("Common/Rendering/PlayerLayerControl.cs")
for token in ("ZenithArmor/ZenithShield_Back", "ZenithArmor/ZenithShield", "SetTarget(id)", "ShouldObserve", "now - last.Tick < 120"):
    require(token in layers, "B.2-r1 layer " + token)
require(layers.index("rules.TryGetValue(id") < layers.index("var target = SetTarget(id)"),
        "B.2-r1 manual rules before verified defaults")
require(not (root / "Common/Rendering/GuardianDrawProbe.cs").exists() and
        all("GuardianDrawProbe" not in read(path) for path in
            ("OpacityProjectile.cs", "Common/Rendering/AppearanceDrawHooks.cs", "Common/Rendering/ExtendedDrawHooks.cs")),
        "E.2 temporary guardian probe retired; formal body policy retained")
require(all(t in extended for t in ("decision.Basis", "decision.GlobalScale", "decision.ScaleApplied")),
        "Bounded coherent draw samples retained")
# C.1: independent exact-type composite experiment, no render state change.
# Check the live draw/particle contract. A content mod rebuild alone must not disable the feature.
for entry in ("CalamityAircraft", "GuardianDrawControl", "HiddenParticleSpawns", "FargoParticleSpawns",
              "BeeParticleSpawns", "ProfanedShieldDrawHooks", "MetaballDrawHooks", "MetaballOpacityPolicy"):
    logic = "\n".join(line for line in read("Common/Rendering/" + entry + ".cs").splitlines()
                      if "Logger." not in line and not line.strip().startswith("//"))
    require(not any(x in logic for x in (".Version", "ModuleVersionId", ".MetadataToken", "CandidateVersion(")),
            "Rendering depends on available types and sites in " + entry)
meta = read("Common/Rendering/MetaballDrawHooks.cs")
meta_policy = read("Common/Rendering/MetaballOpacityPolicy.cs")
require(all(t in meta for t in ("DrawMetaballs", "PrepareShaderForTarget", "simple != 1", "flipped != 3", "writes != 1", "reads != 4", "instruction.Operand is ILLabel label", "conditionalEntries != 1", "instance?.GetType() != exactType", "IsExcludedProjectile(generatorType)", "cursor.EmitDelegate<Func<Color, object, Color>>", "owned?.Dispose()", "Main.dedServ")),
        "C.1 guarded composite hook and exact target")
require("VoidGeneratorMetaball" in meta_policy and "InheritsShader" in meta_policy and "CandidateVersion" not in meta_policy and "Experimental" not in meta_policy,
        "Formal composite exact identity and supported version policy")
require(not any(t in meta for t in ("new Hook(", "typeof(SpriteBatch)", "SetRenderTarget(", ".Begin(", ".End(", "SpawnParticle(", ".SetValue(")),
        "C.1 no broad detour, shader or render state mutation")
# C.2: formal targets, player-only shield, exact body fallback.
shield = read("Common/Rendering/ProfanedShieldDrawHooks.cs")
guardian = read("Common/Rendering/GuardianDrawControl.cs")
require(all(t in shield for t in ("DrawProfanedSoulShields", "setters.Count != 1", "draws.Count != 5", "colors.Count != 4", "ShieldOpacityPolicy.ScaleAlpha", "ExtendedDrawRegistry.Resolve", "owned?.Dispose()")),
        "C.2 shield all-or-nothing anchors")
require(all(t in layers for t in ("CalamityMod/GemTechGemLayer", "CalamityMod/ForbiddenSignLayer", "Terraria/IceBarrier", "config.EffectiveOpacity(config.AuraEffects) != 100")),
        "C.2 exact layer defaults and aura-only capture")
require(all(t in guardian for t in ("ProjectileID.StardustGuardian", "ZenithArmor/ZenithWorld", "p.hostile", "p.minion", "typeof(ModProjectile)", "zenithType = null")),
        "C.2 exact guardian identity and inherited callbacks")
require("ExtendedDrawRegistry.Resolve(ExtendedDrawTarget.VoidField" in meta and "GuardianDrawControl.TryTarget" in read("OpacityProjectile.cs"),
        "C.2 runtime registry integration")
# E.0: two exact glow sites, one formal target, per-projectile protection.
require(all(t in extended for t in ('InstallEndogenesis("EndoCooperBody")', 'InstallEndogenesis("EndoCooperLimbs")',
    "get_LightSkyBlue", "glowCount != 1", "colorCount != 1", "drawCount != 1", "BranchTargets(instruction, body[i])",
    "ExtendedDrawTarget.EndogenesisGlow, site", "Protection(projectile, config)", "[OTC][ENDO]", "decision.Reason, site")),
    "E.0 exact glow anchors and shared protected scaling")
require("EndogenesisGlow" in read("docs/extended_draw_registry_tests.cs.txt"),
    "E.0 registry fixture")
# E.0-r1: exact callback inventory and color-only stack edits.
compat_sites = re.findall(r'InstallColorSites\(ExtendedDrawTarget\.(\w+), "(?:Typeless|Summon)", "\w+", (true|false), (\d+), (true|false)', extended)
require(len(compat_sites) == 12 and len({x[0] for x in compat_sites}) == 12 and
    sum(int(x[2]) - (x[3] == "true") for x in compat_sites) == 30,
    "E.0-r1 exact twelve callbacks / 30 independent colors")
require(all(t in extended for t in ("SupportedSpriteDraw", "draws.Count != expectedDraws",
    "nativeAlpha.Count != (skipNativeFirst ? 1 : 0)", "missing texture anchor",
    "MoveType.AfterLabel", "new VariableDefinition(", "OpCodes.Stloc", "OpCodes.Ldloc",
    "compatibilityTypes.Remove(projectile.Type)", "compatibilityTypes.Clear()",
    "TryCompatibilityTarget(projectile?.Projectile", "[OTC][COMPAT]")),
    "E.0-r1 signature validation, branch joins and lifecycle")
require("ExtendedDrawHooks.TryCompatibilityTarget" in read("OpacityProjectile.cs") and
    'decision.Reason != "AutoDisabled"' in read("OpacityProjectile.cs"),
    "E.0-r1 ordinary color shares matched rule; auto off fallback")
# E.0-r1: whitelist, automatic control and native manual rules.
require("public bool AutoExtendedDrawing { get; set; } = true;" in config and
    "public List<ExtendedDrawRule> ExtendedDrawRules" in config and
    "FindRule(target, c)" in registry and '"AutoDisabled"' in registry and
    "if (rule == null && !c.AutoExtendedDrawing)" in registry, "E.0-r1 manual priority / automatic switch")
for target, category in (("NebulaStar", "AccessoryOrbitals"), ("BlunderBoosterAura", "AccessoryOrbitals"), ("AmuletEnergy", "AccessoryOrbitals"), ("PlaguePulse", "AuraEffects"), ("CosmicViperSummon", "Minions"), ("BlackHawkSummon", "Minions"), ("GodKiller", "ArmorSetEffects"), ("DiamondOfTheDeepProjectile", "AccessoryOrbitals"), ("TransformerAura", "AccessoryOrbitals"), ("TransformerBlob", "AccessoryOrbitals"), ("LiliesOfFinalityAriane", "Minions"), ("LiliesOfFinalityElster", "Minions")):
    require(re.search(r"ExtendedDrawTarget\." + target + r' => new\("[^"]+", ExtendedDrawMode\.' + category + r"\)", registry) is not None,
        "E.0-r1 reviewed default " + target)
    for lang in ("en-US", "zh-Hans"):
        require("Configs.ExtendedDrawTarget." + target + ".Label" in keys(lang), lang + ": E.0-r1 target " + target)
# VI-D2-r2b: target-reviewed native portrait, local invisible self only.
map_layer = read("Common/Map/InvisiblePortraitSystem.cs")
map_policy = read("Common/Map/InvisibleMapPolicy.cs")
require(all(t in map_layer for t in ("8805824b-0d0b-4ae4-a8c3-1512ad3fe91c", "0x060005a4", "0x060037bb", "0x06004bb0", "0x06004bb5", "calls.Length != 4", "skips.Length != 1", "reads.Length != expected", "EditHeadVisibility(il, 6)", "EditHeadVisibility(il, 1)")), "Reviewed target and guarded native map/head anchors")
require("OpacityStatistics.TryLocalPlayer" in map_layer and "IsInvisible(player) != invisible" in map_layer and "!player.dead" in map_layer and "Main.mapEnabled" in map_layer and "InvisibleMapPolicy.ValidPosition" in map_layer and "InvisibleMapPolicy.ValidScale" in map_layer and "ReferenceEquals(local, player)" in map_layer, "Map local alive, invisible and coordinate guards")
require("renderer.DrawPlayerHead(camera, player, position, alpha, scale, borderColor);" in map_layer and "SkipOverlaySelf" in map_policy and "index == local && !customEligible" in map_policy, "Visible/remote native passthrough and overlay local-only inclusion")
require("config.Enabled" not in map_layer and "Color.White * interior" in map_layer and "Math.Clamp(percent, 20, 100)" in map_policy and "PortraitAlpha(invisible" in map_layer and "invisible ? Alpha(percent, pulse, tick) : 1f" in map_policy, "Independent map opacity and bounded pulse")
require("capturePlayer = previous" in map_layer and "info.headOnlyRender" in map_layer and "original && !IsCapture" in map_layer and "InvisiblePortraitSystem.IsCapture(ref drawInfo)" in read("Common/Rendering/EquipmentAppearancePlayer.cs"), "Scoped head-only invisibility reads and independent equipment alpha")
require("Size = 84" in map_layer and "DrawOutline(batch, 4, Color.Black)" in map_layer and "DrawOutline(batch, 2, color)" in map_layer and "Blend.InverseSourceAlpha" in map_layer and "Blend.Zero" in map_layer and 'Passes["ColorOnly"]' in map_layer and "IsOutlineOffset" in map_policy, "Native target geometry and destination-out outline ring")
require("INeedRenderTargetContent" in map_layer and "ContentThatNeedsRenderTargets.Add(content)" in map_layer and "ContentThatNeedsRenderTargets.Remove(old)" in map_layer and 'ReleaseTarget(oldPortrait, "portrait")' in map_layer and 'ReleaseTarget(oldBorder, "border")' in map_layer and "oldErase?.Dispose()" in map_layer and "hooks[i].Dispose()" in map_layer and "OnWorldUnload" in map_layer, "Owned target scheduler and resource/hook cleanup")
require(all(t in map_layer for t in (
        "try { hooks[i].Dispose(); }", "try { Main.ContentThatNeedsRenderTargets.Remove(old); }",
        "try { target.ContentLost -= TargetContentLost; }", "try { target.Dispose(); }",
        "try { oldErase?.Dispose(); }", "Faulted = true;", "Main.RunOnMainThread", "content = null;")),
        "E.4-r1 independent map hook, scheduler and graphics disposal guards")
require(not re.search(r"\.invis\s*=(?!=)", map_layer) and not any(t in map_layer for t in ("NetMessage", "GetData<", "SetData<", "Main.player[", "MapSelfMarker", "MapSelfBorder", "new Player(", "new Hook(")), "No actual invisibility mutation, networking, CPU readback, generic marker or global detour")
require(not (root / "Common/Map/InvisibleSelfMapLayer.cs").exists() and not (root / "Common/Map/MapSelfMarker.png").exists() and not (root / "Common/Map/MapSelfBorder.png").exists(), "Retired generic marker implementation and assets")
require("Unexpected OTC policy cases: {passed}/71" in read("docs/statistics_policy_tests.cs.txt"), "Independent native portrait policy fixtures")
body_system = read("Common/Invisibility/InvisibleAppearanceSystem.cs")
body_hooks = read("Common/Invisibility/VortexDrawHook.cs")
outline = read("Common/Invisibility/InvisibleOutline.cs")
require(all("TextureAssets." + name in outline for name in (
    "Players", "PlayerHair", "PlayerHairAlt", "ArmorHead", "ArmorBody", "ArmorBodyComposite",
    "ArmorArm", "FemaleBody", "ArmorLeg", "AccShoes", "Wings")) and
    not any("TextureAssets." + name in outline for name in ("Projectile", "Extra", "GlowMask")) and
    "silhouette.Clear()" in outline and "CollectSources(ref info, wings, weapon)" in outline and
    0 <= outline.find("!silhouette.Contains(item.texture)") < outline.find("GetAlpha(texture)"),
    "Only sample approved visual slots for the invisible outline")
require("OutlineInvisibleWings { get; set; } = true;" in config and
        "[DefaultValue(false)]" in config.split("public bool OutlineInvisibleWings", 1)[1].split("public bool OutlineInvisibleWeapon", 1)[0] and
        "GetInvisibleOutlinePartsV1" in read("ProjectileEffectOpacity.cs") and
        all(t in outline for t in ("if (wings)", "player.wings == rebirthSlot", "WingsofRebirth_Wings_Real",
            "if (weapon && info.heldItem is { type: > 0, damage: > 0 } held)", "IncludeSlot(TextureAssets.Item, held.type)")),
        "Live outline options for wings, Wings of Rebirth and held weapons")
require('RegisterInvisibleSelfV1' in read("ProjectileEffectOpacity.cs") and
        'config.Enabled && config.PreferOtcInvisibleSelf' in body_system and 'HasRenderer(evs)' in body_system and
        'InvisibleAppearanceSystem.ApplyFinal(ref info, config)' in read("Common/Rendering/AppearanceDrawHooks.cs") and
        'VortexDrawAnchor.Find(code, "shroomiteStealth")' in body_hooks and
        'player.shroomiteStealth' in map_layer and 'player.vortexStealthActive' in map_layer,
        "One local character renderer after equipment and both armor stealth branches on map")
require('GetInvisibleSelfControlV1' in read("ProjectileEffectOpacity.cs") and
        'UsesOtcSettings(config) ? config.EnableInvisibleSelf : null' in body_system and
        '!StandaloneEnabled(ModContent.GetInstance<OpacityConfig>())' in body_system and
        'config.Enabled && config.EnableInvisibleSelf' in body_system and
        'EnableInvisibleSelf { get; set; } = true;' in config and
        'EnableInvisibleSelf' not in map_layer, "Separate character master, explicit off and independent map")
require(re.search(precision_prefix(65, 0, 200, 5) + r"public int InvisiblePlayerOpacity \{ get; set; \} = 65;", config) and
        'public bool ShowInvisibleOutline { get; set; } = true;' in config and
        'public Color InvisibleOutlineColor { get; set; } = new(189, 163, 245);' in config,
        "Invisible self defaults, precision input and independent RGB")
portrait_prefix = precision_prefix(55, 20, 100)
require(re.search(r"\[DefaultValue\(true\)\]\s+\[BackgroundColor\(81, 65, 111, 224\)\]\s+public bool ShowInvisibleSelfOnMap \{ get; set; \} = true;", config) is not None and
        re.findall(portrait_prefix + r"public int (\w+)\b", config) == ["InvisibleMapOpacity"] and
        re.search(portrait_prefix + r"public int InvisibleMapOpacity \{ get => invisibleMapOpacity; set => SetBase\(ref invisibleMapOpacity, value, true\); \}", config) is not None and
        re.search(r"(?m)^\s*private int invisibleMapOpacity = 55;\s*$", config) is not None,
        "Map default on and alpha default")
require(re.search(r"\[DefaultValue\(true\)\]\s+\[BackgroundColor\(81, 65, 111, 224\)\]\s+public bool InvisibleMapBorder \{ get; set; \} = true;", config) is not None and re.search(r"\[DefaultValue\(false\)\]\s+\[BackgroundColor\(81, 65, 111, 224\)\]\s+public bool InvisibleMapPulse", config) is not None, "Solid border default on, pulse off")
for lang in ("en-US", "zh-Hans"):
    loc = keys(lang)
    for field in ("PreferOtcInvisibleSelf", "EnableInvisibleSelf", "InvisiblePlayerOpacity", "ShowInvisibleOutline", "OutlineInvisibleWings", "OutlineInvisibleWeapon", "InvisibleOutlineColor",
                  "ShowInvisibleSelfOnMap", "InvisibleMapOpacity", "InvisibleMapBorder", "InvisibleMapBorderColor", "InvisibleMapPulse", "OverrideVisibleMapIcon", "VisibleMapBorderColor"):
        for suffix in ("Label", "Tooltip"):
            require("Configs.OpacityConfig." + field + "." + suffix in loc, lang + ": character or map setting " + field)
    require("Configs.OpacityConfig.Headers.MapVisibility" in loc and "Configs.OpacityConfig.Headers.VisibleMapAppearance" in loc and "MapVisibility.SelfMarker" in loc, lang + ": map title and hover")
    data = read("Localization/Config/" + lang + "_Mods.ProjectileEffectOpacity.hjson")
    opacity_tip = data.split("InvisiblePlayerOpacity:", 1)[-1].split("ShowInvisibleOutline:", 1)[0]
    require(all(token in opacity_tip for token in ("65%", "0–200%", "5%", "100%")),
            lang + ": character opacity values and step")
    palette = data.split("InvisibleOutlineColor:", 1)[-1].split("\n\t\t}", 1)[0]
    require("[c/BDA3F5:#BDA3F5]" in palette and "0–255" in palette,
            lang + ": character outline swatch and RGB range")
require("invisible ? showInvisible : overrideVisible" in map_policy and "config.OverrideVisibleMapIcon" in map_layer and "ownerInvisible == invisible" in map_layer and "IsInvisible(player) != invisible" in map_layer, "Independent state selection and no stale portrait across visibility transition")
require(all(t in diagnostics for t in ("nameof(config.InvisibleMapBorderColor)", "nameof(config.VisibleMapBorderColor)", "nameof(config.OverrideVisibleMapIcon)")), "Map palette and visible override debug report")
require("invisible ? config.InvisibleMapBorderColor : config.VisibleMapBorderColor" in map_layer and "new Color(rgb.R, rgb.G, rgb.B, (byte)255)" in map_layer and "preparedBorderColor == color" in map_layer and "TargetContentLost" in map_layer, "Opaque independent RGB and safe target/color readiness")
require('public Color InvisibleMapBorderColor { get; set; } = new(189, 163, 245);' in config and 'public Color VisibleMapBorderColor { get; set; } = Color.White;' in config and config.count("[ColorNoAlpha]") == 3 and config.count("[CustomModConfigItem(typeof(MapBorderColorElement))]") == 3 and re.search(r"\[Header\(\"VisibleMapAppearance\"\)\]\s+\[DefaultValue\(false\)\]", config) is not None, "Independent palettes and opt-in visible override")
for rel, digest in (("Common/UI/ConfigControlFrame.cs", "ea65c7825bf33eaa88058eee18afa5888f1109b8"), ("Common/UI/RoundedIconGeometry.cs", "b51802a587a97bd3bd576927d7fc5a72fcd07aaf"), ("Common/UI/MapBorderColorElement.cs", "b12e66a0b3005a2cba3d025a0aa52a774f197ef5"), ("Common/UI/NativeCustomEditorLayout.cs", "a0cc70babdfc63e8c13aaac0c9f2069572c0ad19")):
    raw = (root / rel).read_bytes()
    require(hashlib.sha1(b"blob " + str(len(raw)).encode() + b"\0" + raw).hexdigest() == digest, "SBM reference opaque RGB geometry " + rel)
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
require(statistics.count('Multiplier("') == 19 and statistics.count('Rule("') == 10 and statistics.count("Flag(") == 11 and statistics.count('Row("Mode",') == 5 and statistics.count('Row("Rules",') == 2 and statistics.count('Row("Map",') == 1, "46 statistics rows including custom projectile settings")
require("OpacityRuleCache.Prepare" not in statistics and "Main.projectile" not in statistics and "StatisticsRows.Copy(Rows())" in statistics, "Observational statistics, independent row copies")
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
require("version-v" + build.get("version", "") + "-" in readme, "README tracked version badge")
if args.final:
    print("NOTE: Actual Workshop publication and installation are verified separately.")
require("MIT License" in read("LICENSE"), "Missing MIT license")
require("## 3.0.0 " in read("CHANGELOG.md"), "Historical release changelog retained")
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
require(workshop_bytes < 8000, f"Workshop description must stay below 8000 UTF-8 bytes: {workshop_bytes}")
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
        "icon.png": "4af75ced928e0c537bebd1e9a517042a8f6778bdc0dde46c753284bba0179e4a",
        "icon_small.png": "e5970a246e36f9dfbec12a2c4f5a523df46c309fd4b693f018f3b8e303c6c8d3",
        "icon_workshop.png": "c08b2c968e1b102028babada9aee98aa373b22cb2ba81cf0b079cf786381ddc0",
    }
    for name, digest in expected_icons.items():
        p = root / name
        require(p.is_file() and hashlib.sha256(p.read_bytes()).hexdigest() == digest,
                "Final supplied artwork differs: " + name)
    for name in ("icon.png", "icon_workshop.png"):
        require(name in readme, "Missing README icon reference " + name)
    for name in ("docs/releases/v1.0.0.md", "docs/releases/v1.0.1.md", "docs/releases/README.md"):
        require(bool(read(name).strip()), "Empty " + name)
# Collection artwork. Pin the approved static fallbacks alongside the shared inventory.
for collection_rel, collection_blob in {
    "docs/assets/collection/background.png": "de2474f5700e0f4a94ac1f25da7964d45db5b3a5",
    "docs/assets/collection/cover.png": "a16c216330697d328bf1c081a5a24a041f7a76ee",
    "docs/assets/divider/cover.png": "5a9086e2d60300bbc9cb186fa17b07a5436d8923",
    "docs/assets/collection/cover/title/en.png": "41f00cca5420d779b608b8431eff90d81516c609",
    "docs/assets/collection/cover/title/slogan.png": "c009f0f86f3ee97368f966db5d2a40e24b5bd2ef",
    "docs/assets/collection/cover/title/zh.png": "4977fae05319efd760ef102646e67795782a31fb",
}.items():
    collection_path = root / collection_rel
    collection_raw = collection_path.read_bytes() if collection_path.is_file() else b""
    require(hashlib.sha1(b"blob " + str(len(collection_raw)).encode() + b"\0" + collection_raw).hexdigest() == collection_blob, "Collection artwork bytes: " + collection_rel)
require(not (root / "assets/collection").exists() and not (root / "screenshots").exists(), "Collection/screenshot paths under docs")
# Pin the gallery index, archive and both languages to the reviewed crops.
require(hashlib.sha256((root / "docs/screenshots/manifest.json").read_bytes()).hexdigest() ==
        "d38eb1a1221fe844428ed7e85ad776e5ae4beb62dc1175fa8c4f3c9499a5b4eb", "Reviewed screenshot manifest")
require("THIRD_PARTY_NOTICES.md" in readme and "Fargo Team" in read("THIRD_PARTY_NOTICES.md"), "Third-party attribution retained")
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
require(standard_hash == "56dff19095ba719e3a43718a3c63a7dfd52f1a46", "Canonical five-mod standard blob")
# Shared canonical localization lint (read-only, never rewrite translations).
for loc in sorted((root / "Localization").rglob("*.hjson")):
    for issue in localization_issues(loc.read_bytes()):
        require(False, f"{loc.relative_to(root)}: {issue}")
# Formal special drawing vocabulary and retired localization keys.
for lang in ("en-US", "zh-Hans"):
    loc = read("Localization/Config/" + lang + "_Mods.ProjectileEffectOpacity.hjson")
    require(all("Configs.OpacityConfig." + field + ".Label" not in keys(lang) for field in retired),
            lang + ": no retired experimental labels")
    require('Label: "[c/7DDC9B:' in loc and
            ("[c/7DDC9B:［持续更新］]" if lang == "zh-Hans" else "[c/7DDC9B:［Ongoing updates］]") in loc,
            lang + ": ongoing adaptation rich text")
    require(('[i:1344] 特殊绘制兼容性' if lang == "zh-Hans" else '[i:1344] Special drawing compatibility') in loc,
            lang + ": formal special drawing section")
    require("Configs.ExtendedDrawRule.Opacity.Tooltip" in keys(lang),
            lang + ": independent rule editor")
require("Language.GetTextValue(\"Mods.ProjectileEffectOpacity.Configs.ExtendedDrawTarget.\"" in config,
        "Localized native manual rule summary")
# Shared configuration order and icons.
ordered_config = read("OpacityConfig.cs")
require(ordered_config.rfind('[Header("StatusDisplay")]') < ordered_config.rfind('[Header("Diagnostics")]') and ordered_config.rfind('[Header("Diagnostics")]') == ordered_config.rfind("[Header(") and ordered_config.index("public bool DebugMode") > ordered_config.index("public bool ShowStatusBuff"), "Shared final status and diagnostics sections")
for lang in ("en-US", "zh-Hans"):
    loc = read("Localization/Config/" + lang + "_Mods.ProjectileEffectOpacity.hjson")
    require('Diagnostics: "[i:3123]' in loc and 'StatusDisplay: "[i:395]' in loc and 'General: "[i:509]' in loc and "Configs.OpacityConfig.Headers.Diagnostics" in keys(lang), lang + ": shared icons and diagnostics header")

require(all(t in diagnostics for t in ('[OTC][DEBUG] report=', 'Header("Settings")', 'Header("Samples")', "now - lastReport < 120", "(seen & bit) != 0", "nameof(config.ShowStatusBuff)", "OpacityRuleCache.ProjectilesPrepared(config)", "OpacityRuleCache.EquipmentPrepared(config)", '"N/A"')) and
        "Main.NewText" not in diagnostics and "OpacityRuleCache.PrepareProjectiles(" not in diagnostics and
        "OpacityRuleCache.PrepareEquipment(" not in diagnostics and diagnostics.count("reported = false;") == 1,
        "Bounded OTC log-only observed diagnostics without forced preparation or re-enable bypass")
require("StatusSummary()" in status_buff and "Mod.DisplayName" not in status_buff and 'L("Title")' not in status_buff, "Compact status summary without redundant subtitle or self footer")
require("SeriesTooltipContract" not in status_buff and "override void ModifyBuffText" in status_buff and "[c/AAAAAA:" in status_buff,
        "Ordinary native status tooltip, no provider admission marker")
require('[c/E3C989:' in statistics and '[c/BDA3F5:' in statistics and 'StatisticsRows.Hex(row, "FFFFFF")' in statistics and "Color.White" in statistics,
        "Gold status labels, provider values and white print body")
global_policy = read("Common/Rendering/GlobalOpacityPolicy.cs")
require("private int globalOpacity = 100, globalOpacityScale = 100;" in config and
        "[OnDeserializing]" in config and "[OnDeserialized]" in config and
        "if (syncGlobalOpacity) SynchronizeOpacity();" in config and
        "if (!populating && field != value) syncGlobalOpacity = false;" in config and
        "GlobalOpacityPolicy.Scale(value, ScaleGlobalOpacity, globalOpacityScale, portrait)" in config,
        "Pending scalar sync with order-independent native population, independent scaling")
require(config.count("[CustomModConfigItem(typeof(OpacityAdjustmentElement))]") == 25 and
        "public bool ScaleGlobalOpacity { get; set; }" in config and
        "public bool SyncGlobalOpacity" in config and "private bool populating, syncGlobalOpacity;" in config,
        "All 25 native integer editors and independent default-off switches")
for field in fields + ("InvisibleMapOpacity",):
    backing = field[0].lower() + field[1:]
    require(re.search(r"private int " + backing + r" = " + ("55" if field == "InvisibleMapOpacity" else "100") + ";", config) is not None and
            backing + " = GlobalOpacityPolicy.Clamp(globalOpacity" + (", true" if field == "InvisibleMapOpacity" else "") + ");" in config,
            "Canonical synced base " + field)
require("Math.Clamp(value, portrait ? 20 : 0, portrait ? 100 : 200)" in global_policy and
        "(basis * Clamp(scale) + 50) / 100" in global_policy and "if (!enabled) return basis;" in global_policy and
        "Unexpected OTC global opacity cases: {passed}/18" in read("docs/statistics_policy_tests.cs.txt"),
        "Pure scale and range policy")
editor = read("Common/UI/OpacityAdjustmentElement.cs") + read("Common/UI/NativeIntegerPrecision.cs")
require(all(t in editor for t in ("Height.Set(66f, 0f)", "PrimitiveRangeElement<int>", "slider.Bind(MemberInfo, Item, List, Index)",
        "int.TryParse", "AddStepButton(false, -1", "AddStepButton(true, 1", "SetObject(normalized)", "OnDeactivate")) and
        '"RegisterScalarEditor", Mod, typeof(OpacityAdjustmentElement), typeof(int)' in read("Common/LiveConfigCompatibility.cs"),
        "MSL-style pending integer editor and optional scalar V1 registration")
projectile = read("OpacityProjectile.cs")
category_policy = read("Common/Diagnostics/ProjectileOpacityCategoryPolicy.cs")
zero = read("Common/Rendering/ZeroOpacityDrawing.cs")
spawns = read("Common/Rendering/HiddenParticleSpawns.cs")
require(all("public bool " + key + " { get; set; } = true;" in config for key in
            ("SkipZeroOpacityDraws", "SuppressHiddenParticles", "ProtectCombatCues")),
        "Zero-opacity and combat protections default on")
require(all(key in zero for key in ("Main.DrawProjDirect", "Main.dedServ", "p.hostile", "p.npcProj", "p.trap",
        "OpacityRuleCache.IsExcludedProjectile", "global.ShouldSkip", "drawHook?.Dispose()")) and
        all(key in projectile for key in ("case NPC:", "ancestor.dangerSource", "IsPlayerEffect",
            "sample.hostile", "EffectiveHostileOpacity", "ZeroOpacityDrawing.IsDangerType")),
        "Whole draws require a player effect and a zero decision")
require(all(key in spawns for key in ("CosmeticConstructor", "dust != expectedDust", "Main.maxDust",
        "ZeroOpacityDrawing.SkipParticle", "ZeroOpacityDrawing.SkipDust", "hooks[i].Dispose()")) and
        not any(key in spawns + zero for key in ("On_Dust.", ".Kill(", ".active = false", "On_NPC.")),
        "Only reviewed cosmetic call sites, no blanket factory or NPC hook")
require("BeginFilteredDraw" in equipment and "EndFilteredDraw" in equipment and
        "info.projectileDrawPosition = held" in read("Common/Rendering/AppearanceDrawHooks.cs") and
        "10000 bloom calls" in read("docs/zero_opacity_probe.cs.txt"), "Filtered equipment and isolated probe")
require('"ArmorSetEffects" => OpacityCategory.ArmorSetEffects' in category_policy and
        '"GrapplingHooks" => OpacityCategory.GrapplingHooks' in category_policy and
        "ProjectileOpacityCategoryPolicy.ForSpecial(guardian" in projectile and
        "ProjectileOpacityCategoryPolicy.ForSpecial(compatibility" in projectile and
        projectile.count("nativeZeroGate = true;") == 2 and
        "nativeZeroGate = false;" in projectile and
        "!nativeZeroGate || category != OpacityCategory.GrapplingHooks" in projectile and
        "!nativeZeroGate || category is not (OpacityCategory.GrapplingHooks or OpacityCategory.WeaponAppearance)" in projectile and
        "guardianCategory != OpacityCategory.Excluded" in projectile,
        "E.4-r1 public multiplier classification separate from native zero gates")
appearance = read("Common/Rendering/AppearanceDrawHooks.cs")
require("config.EffectiveOpacity(config.GrapplingHooks)" in projectile and "config.EffectiveOpacity(config.WeaponAppearance)" in projectile and
        "c.EffectiveOpacity(c.Minions)" in projectile and "config.EffectiveOpacity(config.HeadAppearance)" in equipment and
        "config.EffectiveOpacity(config.WingAppearance)" in appearance and
        "config.EffectiveOpacity(config.InvisibleMapOpacity, portrait: true)" in map_layer and
        "c.EffectiveOpacity(value)" in statistics,
        "Effective percentage used by native draw and early exits, map and statistics")
welcome = read("Common/WelcomePlayer.cs")
require(all(t in welcome for t in ("WelcomeDelayTicks = 30", "PlayerDisconnect()", "OnWorldUnload()", "Unload()", "Main.LocalPlayer", "FindBuffIndex",
        "binding.GetAssignedKeys()", "[c/AAAAAA:- v{Mod.Version}]", 'string.Join("\\n", hints)', "new Color(189, 163, 245)")),
        "EVS-style delayed local welcome, live keys and status")
require("InputMode.XBoxGamepad" not in welcome and "!PlayerInput.UsingGamepad" in read("Common/Diagnostics/OpacityStatisticsUISystem.cs"), "Advertise supported keyboard bindings only")
for lang in ("en-US", "zh-Hans"):
    loc = read("Localization/Config/" + lang + "_Mods.ProjectileEffectOpacity.hjson")
    heading = "[c/F0A66E:［性能警告］]" if lang == "zh-Hans" else "[c/F0A66E:［Performance warning］]"
    warning = "[c/F0A66E:可能影响性能。]" if lang == "zh-Hans" else "[c/F0A66E:May affect performance.]"
    for field in ("FinalRelative", "InvisibleMapPulse"):
        block = loc.split("\t\t" + field + ": {", 1)[1].split("\n\t\t}", 1)[0]
        require('Label: "[c/F0A66E:' in block and block.split("'''", 2)[1].strip().splitlines()[0].strip() == heading and
                block.split("'''", 2)[1].strip().splitlines()[-1].strip() == warning,
                lang + ": orange performance heading and final warning " + field)
    absolute = loc.split("\t\tAbsolute: {", 1)[1].split("\n\t\t}", 1)[0]
    require('Label: "[c/FF9696:' in absolute and "[c/FF6E6E:" in absolute and "\tSeparator:" not in loc and "\tEnd:" not in loc, lang + ": retain red override and multiline welcome")

require(all(t in public_api for t in ("config.Enabled ? config.EffectiveOpacity(value.Value) : 100",
        "config.EffectiveOpacity(config.WeaponAppearance)", "config.EffectiveOpacity(config.MountAppearance)",
        "global.Resolve(projectile, config", "EquipmentAppearancePlayer.Multiplier(config")) and
        "Math.Clamp(config.WeaponAppearance" not in public_api and "Math.Clamp(config.MountAppearance" not in public_api,
        "All existing opacity queries use effective requests")
stat_row = read("Common/UI/OpacityStatisticsRow.cs")
require("HudTooltipText.ShowWithHeadings" in stat_row and "SourceMod" not in stat_row and "DisplayName" not in stat_row,
        "Independent statistics tooltip without self-source footer")
for lang in ("en-US", "zh-Hans"):
    loc = read("Localization/Config/" + lang + "_Mods.ProjectileEffectOpacity.hjson")
    debug = loc.split("\t\tDebugMode: {", 1)[1].split("\n\t\t}", 1)[0]
    require(("client.log only" if lang == "en-US" else "仅在 client.log") in debug and
        "Statistics.SourceMod" not in keys(lang), lang + ": log-only debug and no unused self footer key")
lifecycle = read("docs/config_lifecycle_tests.cs.txt")
lifecycle_runner = read("docs/test_config_lifecycle.py")
require(all(t in lifecycle for t in ("new OpacityConfig()", "JsonConvert.PopulateObject", "JsonConvert.DeserializeObject<OpacityConfig>",
        "DefaultValueHandling.IgnoreAndPopulate", "ObjectCreationHandling.Replace", "NullValueHandling.Ignore",
        "Unexpected OTC config lifecycle cases: {passed}/36")) and
        '"OpacityConfig.cs", "OpacityConfig.cs"' in lifecycle_runner and
        '"Common/Rendering/GlobalOpacityPolicy.cs", "GlobalOpacityPolicy.cs"' in lifecycle_runner and
        "Newtonsoft.Json.dll" in lifecycle_runner and bool(read("docs/config_lifecycle_stubs.cs.txt")),
        "Actual config scalar lifecycle fixture, separate from native target acceptance")
require("46 rows" in read("docs/api_public_v1.md") and "publish 46 rows" in read("docs/status_buff_consumer.md") and
        "All five percentage-query paths" in read("docs/api_opacity_v1.md"), "Current V1 documentation")
require('[c/E3C989:{L("Greeting")}]' in read("Common/WelcomePlayer.cs"), "Collection-gold welcome greeting")
require("ReadOnlyStatisticsLayout.GroupRows" in read("Common/UI/OpacityStatisticsUIState.cs") and "ReadOnlyStatisticsLayout.Section" in read("Common/UI/OpacityStatisticsUIState.cs") and "Height.Set(64, 0)" in stat_row, "F.2 full read-only layout")

require('"RegisterScalarEditor", Mod, typeof(MapBorderColorElement), typeof(Color)' in read("Common/LiveConfigCompatibility.cs"), "F.4 native map RGB scalar registration")

typed_raw = (root / "Common/UI/StatisticsRows.cs").read_bytes()
require(hashlib.sha1(b"blob " + str(len(typed_raw)).encode() + b"\0" + typed_raw).hexdigest() == "ad5ac30f1b7da341b78a1c86550a9796f988ac37", "Shared V2 statistics source")
require("GetStatisticsApiVersionV2" in public_api and "GetStatisticsRowsV2" in public_api, "Additive V2 statistics")
require("NativeIntegerPrecision.Attach" in read("Common/UI/MapBorderColorElement.cs") and "ChannelHeight = 66" in read("Common/UI/NativeCustomEditorLayout.cs"), "Native RGB precision rows")
for rel, digest in (("Common/UI/NativeIntegerPrecision.cs", "4d823604dc55adc60d6ba30d98954f41e90ebfd1"), ("Common/UI/IntegerPrecisionPolicy.cs", "d1b97fc832b3c71988073bd78a862f760766ff43"), ("Common/UI/NativePrecisionLabel.cs", "dbf18e2f02b432643682bf3c832f4f0651710c9b")):
    raw = (root / rel).read_bytes()
    require(hashlib.sha1(b"blob " + str(len(raw)).encode() + b"\0" + raw).hexdigest() == digest, "Shared native precision " + rel)
from native_section_contract import audit_native_sections
contract_raw = (root / "docs/native_section_contract.py").read_bytes()
require(hashlib.sha1(b"blob " + str(len(contract_raw)).encode() + b"\0" + contract_raw).hexdigest() == "66076573887185a69c3fc6066b0aab0321cb4f18", "Canonical native section contract")
errors.extend(audit_native_sections(root, "ProjectileEffectOpacity"))
# Icon v3 publication assets: exact original bytes, including sibling documentation copies.
for rel, expected_blob in {
    "docs/assets/movement_speed_limiter/icon.png": "fc3133c99785fbc09cc1e164ff7826844c9aff05",
    "docs/assets/movement_speed_limiter/icon/small.png": "87a215f8d0781dd99eef5dbc27250c72716d397b",
    "docs/assets/movement_speed_limiter/icon/workshop.png": "74176d7a3d01ede25ad8dfd7ad5a13b4d3868dbc",
    "docs/assets/live_mod_config/icon.png": "371a340efd5995f6f1715fc8d349f78df4699382",
    "docs/assets/live_mod_config/icon/small.png": "cb0f0dc2215988b149c98e4f996fcb32f44d4fc0",
    "docs/assets/live_mod_config/icon/workshop.png": "8573f86510be9bd3ca427550fc6fb708b7c23d8b",
    "icon.png": "3613e2ae7b4fe15b61da60f0538aa2076c7bab26",
    "icon_small.png": "da56d539b27cfe9b07a02875729d9b69dbe62650",
    "icon_workshop.png": "819311cb3375849589a8f591b3c2461fc76f880c",
    "docs/assets/equipment_vanity_switch/icon.png": "1652bc577facbf2a39017af6490bd6a8979ad66d",
    "docs/assets/equipment_vanity_switch/icon/small.png": "a95762f29f3867a9940b36cbc308f3c64084a101",
    "docs/assets/equipment_vanity_switch/icon/workshop.png": "36a63fc9c56679ce92b8fcbabefb7c4e1722f8e9",
    "docs/assets/summon_buff_manager/icon.png": "cf14505d16ddf9ed66485766dbd17ef5ea04219b",
    "docs/assets/summon_buff_manager/icon/small.png": "821d0e38ab76febcc034245a780608a2c163059f",
    "docs/assets/summon_buff_manager/icon/workshop.png": "39a2592c209df7d5f9bdde1b9cbdc59c4c1e6169",
    "Common/Status/OpacityStatusBuff.png": "da56d539b27cfe9b07a02875729d9b69dbe62650",
}.items():
    asset = root / rel
    raw = asset.read_bytes() if asset.is_file() else b""
    size = 512 if rel.endswith(("icon_workshop.png", "/icon/workshop.png")) else 80 if rel.endswith("/icon.png") or rel == "icon.png" else 30
    require(raw[:8] == b"\x89PNG\r\n\x1a\n" and len(raw) >= 24 and
            int.from_bytes(raw[16:20], "big") == size and int.from_bytes(raw[20:24], "big") == size and
            hashlib.sha1(b"blob " + str(len(raw)).encode() + b"\0" + raw).hexdigest() == expected_blob,
            "Icon v3 exact asset " + rel)
    if rel.startswith("docs/assets/") and rel.endswith("/icon/small.png"):
        require(readme.count(rel) == 1, "Sibling icon reference " + rel)
require(not any((root / "docs").glob("assets_*")) and not (root / "docs/assests").exists(), "Canonical docs/assets paths")
from publication_contract import audit_publication
publication_raw = (root / "docs/publication_contract.py").read_bytes()
require(hashlib.sha1(b"blob " + str(len(publication_raw)).encode() + b"\0" + publication_raw).hexdigest() == "0b3003151b86bb02737624bcdde0ad8e026e0ce6", "Canonical publication contract")
errors.extend(audit_publication(root, "OpacityTransparencyController"))
# v4.3.1: the public target list must match the actual registry, without
# changing the shared whitelist or the canonical artwork checks.
special_guide = read("docs/special_drawing_compatibility.md")
registry_ids = re.findall(r'ExtendedDrawTarget\.\w+ => new\("([^"]+)", ExtendedDrawMode\.\w+\)', registry)
require(len(set(registry_ids)) == len(registry_ids) == 29 and all(special_guide.count("`" + ident + "`") == 1 for ident in registry_ids),
        "Public special drawing list matches all 29 registry IDs")
require('ExtendedDrawTarget.ZenithDragon => new("ProjectZenith/ZenithDragon", ExtendedDrawMode.Minions)' in registry and
        'ExtendedDrawTarget.EndogenesisAttacks => new("CalamityMod/Endogenesis.Attacks", ExtendedDrawMode.Minions)' in registry and
        "InstallEndoBeam();" in extended and "dragon && !fromRenderer" in read("OpacityProjectile.cs"),
        "Summons use opt-in PZ rendering and the Endogenesis attack group")

# Stock enum grids reserve four columns even when the nested list only fits
# three. Keep both the target and the two mode fields on the same editor.
choice_fields = re.findall(r"\[CustomModConfigItem\(typeof\(RuleChoiceElement\)\)\]\s+public (\w+) (\w+) ", config)
require(sorted(choice_fields) == [("ExtendedDrawMode", "Mode"), ("ExtendedDrawTarget", "Target"), ("PlayerLayerMode", "Mode")],
        "Nested rule selectors use the width-aware grid")
require("Enum.GetValues(MemberInfo.Type)" in read("Common/UI/RuleChoiceElement.cs"),
        "Show every rule choice, including None, without a separate target list")

require('ExtendedDrawTarget.ProfanedGuardians => new("CalamityMod/MiniGuardian.Group", ExtendedDrawMode.Minions)' in registry and
        "guardian == ExtendedDrawTarget.ProfanedGuardians" in read("OpacityProjectile.cs") and
        all('"MiniGuardian' + suffix + '"' in extended for suffix in
            ("Attack", "Defense", "Healer", "Spear", "Fireball", "FireballSplit", "Rock", "HolyRay")) and
        "EditGuardianColor" in extended and "alpha >= first" in extended and "sites != 1" in extended,
        "Mini Profaned Guardians, zero fallback and isolated rock/ray colors")
for lang in ("en-US", "zh-Hans"):
    require(all("Configs.ExtendedDrawTarget.ProfanedGuardians." + field in keys(lang) for field in ("Label", "Tooltip")),
            lang + ": mini guardian rule")
for key, layer_ids in (
        ("ForbiddenSign", ("Terraria/ForbiddenSetRing", "CalamityMod/ForbiddenSignLayer")),
        ("ZenithShield", ("ZenithArmor/ZenithShield_Back", "ZenithArmor/ZenithShield")),
        ("GemTechGems", ("CalamityMod/GemTechGemLayer",))):
    require(all('"' + layer + '"' in layers for layer in layer_ids) and
            "=> ExtendedDrawTarget." + key in layers and
            any("ExtendedDrawTarget." + key + " =>" in line and "ExtendedDrawMode.ArmorSetEffects" in line
                for line in registry.splitlines()), "Set effect mapping and category " + key)
    for lang in ("en-US", "zh-Hans"):
        require(all("Configs.ExtendedDrawTarget." + key + "." + part in keys(lang)
                    for part in ("Label", "Tooltip")), lang + " set effect " + key)

manual_lists = read("OpacityConfig.cs").partition('[Header("ManualClassification")]')[2].partition('[Header("Exclusions")]')[0]
require(manual_lists.count("public List<ProjectileDefinition>") == 5, "Five manual projectile classification lists")
for rel in ("README.md", "description_workshop.txt"):
    require("five lists" in read(rel) and "五份列表" in read(rel), "Current projectile list count in " + rel)

for rel, en, zh in (("README.md", "29 supported targets", "29 个目标"),
                    ("description_workshop.txt", "29 special effects", "29 项特殊绘制"),
                    ("docs/releases/collection_description_v5.1.2.txt", "29 effects", "29 项特效")):
    require(en in read(rel) and zh in read(rel), "Current special drawing count in " + rel)

require("EquipLoader.GetEquipTexture(EquipType.Body, player.body)" in equipment and
        "ReferenceEquals(entry.texture, aresTexture)" in equipment and
        "OpacityRuleCache.IsExcludedWeapon(body.Item.Type)" in equipment and
        "ares.Value.Opacity : Multiplier(config, kind)" in equipment, "Ares composite chest only, no double scaling")
require("ArtifactOwner(owner)" in shield and "ShieldExcluded(item.Name, artifact)" in shield and
        "UsesArtifactRule" in extended and "UsesArtifactRule" in read("OpacityProjectile.cs") and
        "ExtendedDrawTarget.ProfanedArtifact" in registry, "Artifact source override, shared shield and guardian fallback")
require(all("Exoskeleton" + cannon + "Cannon" in extended for cannon in ("Plasma", "Laser", "GaussNuke", "Tesla")) and
        "compatibilityTypes[cannon.Type] = ExtendedDrawTarget.Ares;" in extended and
        "FindRule(ExtendedDrawTarget.Ares, c) ?? rule" in registry and
        "or ExtendedDrawTarget.Ares" in read("OpacityProjectile.cs"),
        "Manual Ares rules cover all four arms, their default chest and zero draw suppression")
overlay = read("Common/Rendering/AresBodyOverlay.cs")
require('ExtendedDrawTarget.AresBody => new("CalamityMod/AresExoskeleton.Body", ExtendedDrawMode.Minions)' in registry and
        'decision.Reason == "AutoDisabled" ? null : decision' in registry and
        'ares.Value.Opacity < 100' in equipment and
        all(t in extended for t in ('nameof(ModPlayer.FrameEffects)', 'TryEditAresBody', 'SelectAresBody',
                                   'field.Name != "body"', 'BranchTargets(instruction, code[j])',
                                   'OpacityRuleCache.IsExcludedEquipment(EquipType.Body, proposed)', 'return player.body;')),
        "Ares chest follows minions, guarded frame slot selection and visible fallback")
appearance_hooks = read("Common/Rendering/AppearanceDrawHooks.cs")
require('AresBodyOverlay.TryCreate' in extended and 'decision.Opacity == 0' in extended and
        'ResetEffects() => AresOverlay = default' in equipment and
        0 <= appearance_hooks.find("player.RecordLayer(") < appearance_hooks.find("player.AresOverlay.Draw(") and
        all(t in overlay for t in ("ArmorBodyComposite", "info.headOnlyRender", "InvisiblePortraitSystem.IsCapture",
            "PlayerDrawLayers.Skin", "PlayerDrawLayers.Torso", "PlayerDrawLayers.ArmOverItem",
            "compBackArmFrame", "compFrontArmFrame", "info.cBody", "AbsoluteOpacity.Replace")) and
        not re.search(r"\.body\s*=(?!=)", overlay), "Ares overlay preserves the selected outfit and native arm depth")
for key in ("ProfanedArtifact", "AresBody"):
    for lang in ("en-US", "zh-Hans"):
        require(all("Configs.ExtendedDrawTarget." + key + "." + field in keys(lang) for field in ("Label", "Tooltip")),
                lang + ": " + key)

for error in errors:
    print("ERROR:", error)
if errors:
    raise SystemExit(1)
print("Static checks passed; compilation, visual review and package inspection remain separate.")
