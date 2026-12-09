"""Run actual pure OTC presentation policy without Terraria or external packages."""
from pathlib import Path
import re
import shutil
import subprocess
import tempfile

root = Path(__file__).resolve().parents[1]
dotnet = shutil.which("dotnet")
if not dotnet:
    raise SystemExit("Install .NET SDK 8 or later.")
sdks = subprocess.check_output([dotnet, "--list-sdks"], text=True)
majors = [int(m.group(1)) for m in re.finditer(r"^(\d+)\.", sdks, re.M)]
if not majors or max(majors) < 8:
    raise SystemExit(".NET SDK 8 or later is required.")
with tempfile.TemporaryDirectory(prefix="otc_statistics_tests_") as directory:
    p = Path(directory)
    (p / "Tests.csproj").write_text(
        '<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup>'
        '<OutputType>Exe</OutputType>'
        f'<TargetFramework>net{max(majors)}.0</TargetFramework>'
        '<RestoreIgnoreFailedSources>true</RestoreIgnoreFailedSources>'
        '</PropertyGroup></Project>\n', encoding="utf-8")
    shutil.copyfile(root / "Common/UI/OpacityStatisticsPolicy.cs", p / "Policy.cs")
    shutil.copyfile(root / "Common/Status/StatusBuffPolicy.cs", p / "StatusPolicy.cs")
    shutil.copyfile(root / "Common/Map/InvisibleMapPolicy.cs", p / "MapPolicy.cs")
    shutil.copyfile(root / "Common/Rendering/GlobalOpacityPolicy.cs", p / "GlobalPolicy.cs")
    shutil.copyfile(root / "docs/statistics_policy_tests.cs.txt", p / "Program.cs")
    subprocess.run([dotnet, "run", "--project", str(p / "Tests.csproj"),
                    "--configuration", "Release"], check=True, cwd=p)
