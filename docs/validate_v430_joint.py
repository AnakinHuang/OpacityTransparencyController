"""Local OTC/SBM v4.3.0 preflight; never changes Git refs or publishes packages."""
from pathlib import Path
import argparse
import re
import subprocess
import sys

SPECS = (
    ("ProjectileEffectOpacity", "OTC", (
        "test_config_lifecycle.py", "test_player_layer_policy.py",
        "test_extended_draw_policy.py", "test_extended_draw_registry.py",
        "test_metaball_opacity_policy.py", "test_shield_opacity_policy.py",
        "test_statistics_policy.py", "test_normalize_text.py",
    )),
    ("SummonBuffManager", "SBM", (
        "test_minion_policy.py", "test_buff_grouping.py",
        "test_native_hud_layout.py", "test_integer_precision.py",
        "test_native_sections.py", "test_rounded_icons.py",
        "test_statistics_v2.py", "test_normalize_text.py",
        "test_summon_trace_analysis.py",
    )),
)


def require(ok, message):
    if not ok:
        raise SystemExit(message)


def git(root, *args):
    return subprocess.check_output(["git", *args], cwd=root, text=True).strip()


def unique_pairs(pairs):
    result = {}
    for key, value in pairs:
        if key in result:
            raise ValueError("duplicate HJSON key: " + key)
        result[key] = value
    return result


def leaf_keys(obj, prefix=""):
    if not isinstance(obj, dict):
        raise ValueError("expected HJSON object")
    result = set()
    for key, value in obj.items():
        full = prefix + key
        if isinstance(value, dict):
            result |= leaf_keys(value, full + ".")
        elif isinstance(value, str):
            result.add(full)
        else:
            raise ValueError("non-text localization value: " + full)
    return result


def check_hjson(root, hjson):
    config_dir = root / "Localization" / "Config"
    en = sorted(config_dir.glob("en-US_*.hjson"))
    zh = sorted(config_dir.glob("zh-Hans_*.hjson"))
    require(en and len(en) == len(zh), str(root) + ": localization file count")
    require({x.name[6:] for x in en} == {x.name[8:] for x in zh},
            str(root) + ": localization filename parity")
    for left in en:
        right = config_dir / ("zh-Hans_" + left.name[6:])
        a = leaf_keys(hjson.loads(left.read_text(encoding="utf-8-sig"),
                                 object_pairs_hook=unique_pairs))
        b = leaf_keys(hjson.loads(right.read_text(encoding="utf-8-sig"),
                                 object_pairs_hook=unique_pairs))
        require(a == b, str(root) + ": HJSON leaf key mismatch")
    print(root.name + ": real HJSON grammar and key parity PASS", flush=True)


def check_shared_compatibility(roots):
    otc = roots[0][0] / "docs" / "compatibility.md"
    sbm = roots[1][0] / "docs" / "compatibility.md"
    require(otc.is_file() and sbm.is_file(), "Missing mirrored compatibility guide")
    left = otc.read_text(encoding="utf-8-sig")
    right = sbm.read_text(encoding="utf-8-sig")
    require(left == right, "OTC/SBM compatibility guides must remain identical")
    rows = re.findall(
        r"(?m)^\| \d+ \| \[[^\n]+?\]\(https://steamcommunity\.com/sharedfiles/filedetails/\?id=(\d+)\) \| (\d+) \|$",
        left)
    ids = [a for a, b in rows]
    additions = {"2567580488", "2782337219", "2906451681", "2982372319",
                 "3044249615", "3055383223", "3449149200", "3449158983"}
    require(len(rows) == 93 and len(set(ids)) == 93 and all(a == b for a, b in rows)
            and ids == sorted(ids) and additions.issubset(set(ids)),
            "Shared compatibility guide must contain 93 unique, sorted, linked Workshop IDs")
    print("OTC/SBM compatibility guide: identical 93-entry catalog PASS", flush=True)
    collection = (roots[0][0] / "docs" / "releases" / "collection_description_v4.3.0.txt").read_text(encoding="utf-8-sig")
    collection_bytes = len(collection.replace("\\n", "\\r\\n").encode("utf-8-sig"))
    require(collection_bytes < 8000 and "93 entries" in collection and
            "OpacityTransparencyController/blob/main/docs/compatibility.md" in collection,
            "Collection description compatibility summary and UTF-8 budget")


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--root", type=Path, default=Path(__file__).resolve().parents[2])
    args = parser.parse_args()
    try:
        import hjson
    except ImportError:
        raise SystemExit("Install hjson first: python -m pip install -r docs/requirements_release.txt")
    roots = []
    for folder, label, tests in SPECS:
        root = args.root / folder
        require(root.is_dir(), "Missing repository: " + str(root))
        require(git(root, "branch", "--show-current") == "dev/v4.3.0",
                label + ": switch to dev/v4.3.0 first")
        require(not git(root, "status", "--porcelain"), label + ": uncommitted changes; inspect first")
        head = git(root, "rev-parse", "HEAD")
        require(head == git(root, "rev-parse", "origin/dev/v4.3.0"),
                label + ": local/remote-tracking ref mismatch; fetch and fast-forward first")
        build = dict(line.split(" = ", 1) for line in
                     (root / "build.txt").read_text(encoding="utf-8-sig").splitlines()
                     if " = " in line)
        require(build.get("version") == "4.3.0", label + ": expected build version 4.3.0")
        print(f"{label} source: {head}", flush=True)
        roots.append((root, label, tests))
    check_shared_compatibility(roots)
    for root, label, tests in roots:
        check_hjson(root, hjson)
        for test in tests + ("check_release.py",):
            cmd = [sys.executable, str(root / "docs" / test)]
            if test == "check_release.py":
                cmd.append("--final")
            print(f"\n=== {label}: {test} ===", flush=True)
            subprocess.run(cmd, cwd=root, check=True)
        require(not git(root, "status", "--porcelain"), label + ": tests changed tracked/worktree files")
    print("\nOTC + SBM: SOURCE AND AUTOMATED TEST GATE PASS", flush=True)
    print("Build + Reload, final tooltip, package inspection and publication are separate gates.")


if __name__ == "__main__":
    main()
