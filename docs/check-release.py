#!/usr/bin/env python3
"""PEOC static release checks; does not compile or inspect tmod files."""
import argparse
import hashlib
from pathlib import Path
import re
import struct
import sys

parser = argparse.ArgumentParser()
parser.add_argument("--final", action="store_true")
args = parser.parse_args()
root = Path(__file__).resolve().parent.parent
errors = []

def require(condition, message):
    if not condition:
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
        header = file.read(24)
    if len(header) != 24 or header[:8] != b"\x89PNG\r\n\x1a\n" or header[12:16] != b"IHDR":
        return None
    return struct.unpack(">II", header[16:24])

build = read("build.txt")
require("version = 2.0.1" in build, "Expected v2.0.1")
require("side = Client" in build, "Expected Client side")
require("docs/*" in build and "description_workshop.txt" in build, "Incomplete build exclusions")
config = read("OpacityConfig.cs")
require(config.count("Range(0, 200), Increment(1), Slider") == 8, "Expected 8 opacity ranges")
for name, size in (("icon.png", (80,80)), ("icon_small.png",(30,30)), ("icon_workshop.png",(512,512))):
    require(png_size(name) == size, "Wrong PNG dimensions: " + name)
for language in ("en-US","zh-Hans"):
    text = read(f"Localization/Config/{language}_Mods.ProjectileEffectOpacity.hjson")
    for field in ("Enabled","Minions","Pets","LightPets","OwnProjectiles","OtherProjectiles","AccessoryOrbitals","AuraEffects","HostileProjectiles","OrbitalTypes","AuraTypes","ExcludedTypes"):
        require(re.search(r"^\s*"+field+r":\s*\{", text, re.M), f"{language}: missing {field}")
license_text = read("LICENSE")
require("Fargo Team" in license_text and license_text.count("MIT License") >= 2, "Missing MIT attribution")
for name in ("README.md","description.txt","description_workshop.txt","CHANGELOG.md","changelog.txt","RELEASE_NOTES.md","docs/review-v2.0.1.md"):
    read(name)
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
    readme = read("README.md")
    for name in ("docs/screenshots/settings_en.png", "docs/screenshots/settings_zh.png",
                 "docs/screenshots/demo_en.png", "docs/screenshots/demo_zh.png"):
        require(png_size(name) is not None, "Missing/invalid screenshot " + name)
        require(name in readme, "Missing README screenshot reference " + name)
    require("version-2.0.1-" in readme and "## Development branch" not in readme, "README still describes a candidate")
    require("Development candidate only" not in read("RELEASE_NOTES.md"), "Release notes still describe a candidate")
for error in errors:
    print("ERROR:", error)
if errors:
    sys.exit(1)
print("Static checks passed; local compilation, visual review and package inspection remain separate.")
