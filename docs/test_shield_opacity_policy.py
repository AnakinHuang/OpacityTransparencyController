"""Exercise actual shield alpha policy; real IL matching requires tML."""
from pathlib import Path
import shutil
import subprocess
import tempfile
import re

root = Path(__file__).resolve().parents[1]
dotnet = shutil.which("dotnet")
if not dotnet:
    raise SystemExit("Install .NET SDK 8 or later.")
sdks = subprocess.check_output([dotnet, "--list-sdks"], text=True)
majors = [int(m.group(1)) for m in re.finditer(r"(?m)^(\d+)\.", sdks) if int(m.group(1)) >= 8]
if not majors:
    raise SystemExit("Install .NET SDK 8 or later.")
with tempfile.TemporaryDirectory(prefix="otc_shield_") as directory:
    p = Path(directory)
    (p / "Tests.csproj").write_text(
        '<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType>'
        f'<TargetFramework>net{max(majors)}.0</TargetFramework>'
        '<RestoreIgnoreFailedSources>true</RestoreIgnoreFailedSources></PropertyGroup></Project>',
        encoding="utf-8")
    shutil.copyfile(root / "Common/Rendering/ExtendedDrawPolicy.cs", p / "ExtendedDrawPolicy.cs")
    shutil.copyfile(root / "Common/Rendering/ShieldOpacityPolicy.cs", p / "ShieldOpacityPolicy.cs")
    (p / "Program.cs").write_text("""using System;
using ProjectileEffectOpacity.Common.Rendering;
int passed = 0;
void Check(bool condition) { if (!condition) throw new Exception($"Case {passed+1}"); passed++; }
Check(ShieldOpacityPolicy.ScaleAlpha(127,100)==127);
Check(ShieldOpacityPolicy.ScaleAlpha(127,0)==0);
Check(ShieldOpacityPolicy.ScaleAlpha(127,50)==64);
Check(ShieldOpacityPolicy.ScaleAlpha(127,20)==25);
Check(ShieldOpacityPolicy.ScaleAlpha(127,150)==191);
Check(ShieldOpacityPolicy.ScaleAlpha(127,200)==254);
Check(ShieldOpacityPolicy.ScaleAlpha(255,200)==255);
Check(ShieldOpacityPolicy.ScaleAlpha(0,200)==0);
Check(ShieldOpacityPolicy.ScaleAlpha(127,int.MinValue)==0);
Check(ShieldOpacityPolicy.ScaleAlpha(127,int.MaxValue)==254);
Check(ExtendedDrawPolicy.Scale(.6f,0)==0f);
Check(Math.Abs(ExtendedDrawPolicy.Scale(.6f,50)-.3f)<1e-6f);
Console.WriteLine($"C.2 shield opacity policy: {passed}/12 PASS");
""", encoding="utf-8")
    subprocess.run([dotnet, "run", "--project", str(p / "Tests.csproj"), "--configuration", "Release"], check=True, cwd=p)
