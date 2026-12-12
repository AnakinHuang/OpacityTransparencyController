"""Exercise the actual B.1 policy; real IL matching requires tML."""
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
with tempfile.TemporaryDirectory(prefix="otc_extended_draw_") as directory:
    p = Path(directory)
    (p / "Tests.csproj").write_text(
        '<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType>'
        f'<TargetFramework>net{max(majors)}.0</TargetFramework>'
        '<RestoreIgnoreFailedSources>true</RestoreIgnoreFailedSources></PropertyGroup></Project>',
        encoding="utf-8")
    shutil.copyfile(root / "Common/Rendering/ExtendedDrawPolicy.cs", p / "ExtendedDrawPolicy.cs")
    (p / "Program.cs").write_text("""using System;
using ProjectileEffectOpacity.Common.Rendering;
int passed = 0;
void Check(bool condition) { if (!condition) throw new Exception($"Case {passed+1}"); passed++; }
Check(ExtendedDrawPolicy.Resolve(false,true,false,0)==100);
Check(ExtendedDrawPolicy.Resolve(true,false,false,0)==100);
Check(ExtendedDrawPolicy.Resolve(true,true,true,0)==100);
Check(ExtendedDrawPolicy.Resolve(true,true,false,-5)==0);
Check(ExtendedDrawPolicy.Resolve(true,true,false,500)==200);
Check(ExtendedDrawPolicy.Resolve(true,true,false,20)==20);
Check(ExtendedDrawPolicy.Resolve(true,true,false,100)==100);
Check(ExtendedDrawPolicy.Scale(.25f,100)==.25f);
Check(ExtendedDrawPolicy.Scale(.25f,0)==0f);
Check(Math.Abs(ExtendedDrawPolicy.Scale(.25f,20)-.05f)<1e-6f);
Check(ExtendedDrawPolicy.Scale(.25f,200)==.5f);
Check(ExtendedDrawPolicy.Scale(0f,200)==0f);
Console.WriteLine($"B.1 policy: {passed}/12 PASS");
""", encoding="utf-8")
    subprocess.run([dotnet, "run", "--project", str(p / "Tests.csproj"), "--configuration", "Release"], check=True, cwd=p)
