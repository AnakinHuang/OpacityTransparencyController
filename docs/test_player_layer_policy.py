"""Compile actual OTC player layer policy and config against test-only native types.
Scalar projection intentionally excludes native colors/lists and the tML contract resolver.
No network package restore is required; full tML save/reset/UI acceptance stays separate.
"""
import argparse
from pathlib import Path
import re
import shutil
import subprocess
import tempfile
from xml.sax.saxutils import escape

parser = argparse.ArgumentParser()
parser.add_argument("--newtonsoft", type=Path, help="Optional existing Newtonsoft.Json.dll override")
args = parser.parse_args()
root = Path(__file__).resolve().parents[1]
dotnet = shutil.which("dotnet")
if not dotnet:
    raise SystemExit("Install .NET SDK 8 or later.")
sdks = subprocess.check_output([dotnet, "--list-sdks"], text=True)
available = []
for line in sdks.splitlines():
    match = re.fullmatch(r"((\d+)\.\S+) \[(.+)\]", line.strip())
    if match and int(match.group(2)) >= 8:
        available.append((int(match.group(2)), Path(match.group(3)) / match.group(1)))
if not available:
    raise SystemExit(".NET SDK 8 or later is required.")
major, sdk = max(available, key=lambda item: item[0])
dll = (args.newtonsoft or sdk / "Newtonsoft.Json.dll").resolve()
if not dll.is_file():
    raise SystemExit("SDK Newtonsoft.Json.dll unavailable; pass --newtonsoft with an existing DLL.")
with tempfile.TemporaryDirectory(prefix="otc_player_layer_policy_") as directory:
    p = Path(directory)
    (p / "Tests.csproj").write_text(
        '<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType>'
        f'<TargetFramework>net{major}.0</TargetFramework>'
        '<RestoreIgnoreFailedSources>true</RestoreIgnoreFailedSources></PropertyGroup>'
        '<ItemGroup><Reference Include="Newtonsoft.Json"><HintPath>'
        + escape(str(dll)) + '</HintPath></Reference></ItemGroup></Project>\n', encoding="utf-8")
    for source, target in (
        ("OpacityConfig.cs", "OpacityConfig.cs"),
        ("Common/Rendering/GlobalOpacityPolicy.cs", "GlobalOpacityPolicy.cs"),
        ("Common/Rendering/ExtendedDrawRegistry.cs", "ExtendedDrawRegistry.cs"),
        ("Common/Rendering/PlayerLayerControl.cs", "PlayerLayerControl.cs"),
        ("Common/Rendering/ExtendedAppearanceLayers.cs", "ExtendedAppearanceLayers.cs"),
        ("docs/player_layer_policy_stubs.cs.txt", "LayerStubs.cs"),
        ("docs/player_layer_policy_tests.cs.txt", "Program.cs"),
    ):
        shutil.copyfile(root / source, p / target)
    config_stubs = (root / "docs/config_lifecycle_stubs.cs.txt").read_text(encoding="utf-8")
    marker = "    internal static class PlayerLayerControl { internal static void Invalidate() { } }\n"
    if config_stubs.count(marker) != 1:
        raise SystemExit("Expected one test-only PlayerLayerControl stub.")
    cache_marker = "    internal static class OpacityRuleCache { internal static void Invalidate() { } }\n"
    if config_stubs.count(cache_marker) != 1:
        raise SystemExit("Expected one test-only OpacityRuleCache stub.")
    (p / "NativeStubs.cs").write_text(config_stubs.replace(marker, "").replace(cache_marker, ""), encoding="utf-8")
    subprocess.run([dotnet, "run", "--project", str(p / "Tests.csproj"),
                    "--configuration", "Release"], check=True, cwd=p)
