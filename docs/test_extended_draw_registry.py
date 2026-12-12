"""Compile actual OTC config, formal registry and migration with test-only tML stubs.
Uses SDK Json.NET, test Color conversion, and a narrow native list-default stand-in.
No network package restore; tML's full resolver, UI and runtime remain local integration gates.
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
with tempfile.TemporaryDirectory(prefix="otc_extended_draw_registry_") as directory:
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
        ("docs/config_lifecycle_stubs.cs.txt", "NativeStubs.cs"),
        ("Common/Rendering/ExtendedDrawPolicy.cs", "ExtendedDrawPolicy.cs"),
        ("Common/Rendering/MetaballOpacityPolicy.cs", "MetaballOpacityPolicy.cs"),
        ("Common/Rendering/ExtendedDrawRegistry.cs", "ExtendedDrawRegistry.cs"),
        ("Common/Diagnostics/ProjectileOpacityCategoryPolicy.cs", "ProjectileOpacityCategoryPolicy.cs"),
        ("docs/extended_draw_registry_tests.cs.txt", "Program.cs"),
    ):
        shutil.copyfile(root / source, p / target)
    subprocess.run([dotnet, "run", "--project", str(p / "Tests.csproj"),
                    "--configuration", "Release"], check=True, cwd=p)
