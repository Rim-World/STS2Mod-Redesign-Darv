from pathlib import Path
import json
import re
import sys

root = Path(__file__).resolve().parents[3]
src = root / "9.SRC" / "DarvRelicPoolMod"
l10n = src / "DarvRelicPoolMod" / "localization"
failures = []


def check(name, condition):
    if not condition:
        failures.append(name)


def read(path):
    return path.read_text(encoding="utf-8")


build = read(src / "build.ps1")
check("build.ps1 converts main reference to absolute", "Resolve-Path -LiteralPath $MainSts2DataDir" in build)
check("build.ps1 converts fool reference to absolute", "Resolve-Path -LiteralPath $FoolSts2DataDir" in build)
check("build.ps1 checks fool sts2.dll", "FoolSts2DataDir 'sts2.dll'" in build)

zht_settings = read(l10n / "settings" / "zht.json")
zht_relics = read(l10n / "zht" / "relics.json")
for old in ("靜默獵手", "亡靈契約師", "等離子", "橙色團塊", "星星"):
    check(f"zht removes {old}", old not in zht_settings and old not in zht_relics)
for new in ("寂靜獵手", "縛亡者", "輝星", "凝聚", "電漿", "橘色團塊"):
    check(f"zht uses {new}", new in zht_settings or new in zht_relics)
check(
    "zht removes the generated-orb phrase",
    "[gold]生成[/gold] [blue]1[/blue] 個[gold]等離子[/gold]充能球" not in zht_relics,
)
check(
    "zht uses the channel-orb phrase",
    "[gold]凝聚[/gold] [blue]1[/blue] 個[gold]電漿[/gold]充能球" in zht_relics,
)
json.loads(zht_settings)
json.loads(zht_relics)

zhs_settings = read(l10n / "settings" / "zhs.json")
zhs_readme = read(src / "README.zh.md")
zhs_description = read(root / "description" / "重做达弗_中文.md")
check("zhs settings removes 星星", "星星" not in zhs_settings)
check("zhs README removes 星星", "星星" not in zhs_readme)
check("zhs description removes 星星", "星星" not in zhs_description)
check("zhs README removes 星辉", "星辉" not in zhs_readme)
check("zhs description removes 星辉", "星辉" not in zhs_description)
check("zhs uses 辉星", "辉星" in zhs_settings and "辉星" in zhs_readme and "辉星" in zhs_description)
json.loads(zhs_settings)

t007 = read(root / "8.TEST" / "1.2.1" / "T-007-先古遗物效果与14语言校验.py")
check("T-007 reads manifest version", "manifest_version = manifest.get(\"version\")" in t007)
check("T-007 has no hardcoded 1.2.1", "1.2.1" not in t007)
check("T-007 checks 45 relic keys", "len(ks) != 45" in t007)
check("T-007 compares main csproj", "DarvRelicPoolMod.csproj" in t007)
check("T-007 compares fool csproj", "DarvRelicPoolMod.Fool" in t007)
check("T-007 uses the manifest version in csproj checks", "<Version>{manifest_version}</Version>" in t007)

legacy = [
    "ancient_big_hat_outline.png.import",
    "ancient_bookmark_outline.png.import",
    "ancient_ivory_tile_outline.png.import",
    "ancient_lunar_pastry_outline.png.import",
    "ancient_mini_regent_outline.png.import",
    "ancient_orange_dough_outline.png.import",
    "export_presets.test.cfg",
]
legacy_paths = {
    name: src / "DarvRelicPoolMod" / "images" / "relics" / name
    for name in legacy[:6]
}
legacy_paths["export_presets.test.cfg"] = src / "export_presets.test.cfg"
for name, path in legacy_paths.items():
    check(f"source no longer has {name}", not path.exists())
    check(f"archive has {name}", (root / "TMP" / "1.2.6" / "attic" / "export" / name).exists())

production_text = []
for path in src.rglob("*"):
    if not path.is_file() or ".godot" in path.parts:
        continue
    if path.suffix not in {".cs", ".cfg", ".ps1", ".json"} and path.name != "project.godot":
        continue
    production_text.append(path)
for path in production_text:
    try:
        text = read(path)
    except UnicodeDecodeError:
        continue
    for name in legacy:
        check(f"{path.relative_to(root)} has no reference to {name}", name not in text)

build_log = read(root / "TMP" / "1.2.6" / "W7-relative-build-final.log")
check("relative build has no CS0246", "CS0246" not in build_log)
check("relative build has no 301 CS0246 errors", "301 个" not in build_log)
check("relative build reports two zero-error builds", build_log.count("0 个错误") >= 2)
check(
    "relative build printed absolute main path",
    re.search(r"MainSts2DataDir: [A-Za-z]:\\", build_log) is not None,
)
check(
    "relative build printed absolute fool path",
    re.search(r"FoolSts2DataDir: [A-Za-z]:\\", build_log) is not None,
)
check("relative build exported without test preset", "export_presets.test.cfg" not in build_log)
for name in legacy[:6]:
    check(f"relative build did not export {name}", name not in build_log)
check("relative build completed", "==> Done" in build_log)

check("T-007 precheck passed", read(root / "8.TEST" / "1.2.5" / "T-023-T007-precheck.log").strip().startswith("PASS"))
check("W3 gate passed", read(root / "8.TEST" / "1.2.5" / "T-023-w3-gate.log").strip().startswith("PASS"))

uid_files = [
    src / "CustomBehaviorGate.cs.uid",
    src / "DarvPoolGuards.cs.uid",
    src / "DarvSettingsPersistence.cs.uid",
    src / "Patches" / "AncientRelicIconTransform.cs.uid",
    src / "Patches" / "NRelicAcquiredPatcher.cs.uid",
    src / "Patches" / "SettingsVisualRefreshPatcher.cs.uid",
]
for path in uid_files:
    check(f"Godot UID exists: {path.name}", path.is_file())
    check(f"Godot UID is valid: {path.name}", read(path).startswith("uid://"))

if failures:
    print("FAIL")
    for name in failures:
        print(name)
    sys.exit(1)
print("PASS: W7 build path, terms, T-007 parameterization, legacy archive, export log")
