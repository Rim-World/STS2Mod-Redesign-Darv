from pathlib import Path
import hashlib
import json
import struct
import subprocess
import sys

root = Path(__file__).resolve().parents[3]
src = root / "9.SRC" / "DarvRelicPoolMod"
install = Path(r"C:\Game\Steam\steamapps\common\Slay the Spire 2\mods\DarvRelicPoolMod")
snapshot = root / "10.OUTPUT" / "01-构建产物" / "1.2.8数值与作者第22版"
version = "1.2.8"
failures = []


def check(name, condition):
    if not condition:
        failures.append(name)


def read(path):
    return path.read_text(encoding="utf-8")


def read_bytes(path):
    return path.read_bytes()


def pck_entries(path):
    with path.open("rb") as f:
        if f.read(4) != b"GDPC":
            raise ValueError(f"{path} is not a Godot PCK")
        pack_version = struct.unpack("<I", f.read(4))[0]
        if pack_version != 3:
            raise ValueError(f"unexpected PCK version {pack_version}")
        f.read(12)
        f.read(4)
        f.read(8)
        directory_offset = struct.unpack("<Q", f.read(8))[0]
        f.seek(directory_offset)
        count = struct.unpack("<I", f.read(4))[0]
        entries = []
        for _ in range(count):
            name_length = struct.unpack("<I", f.read(4))[0]
            name = f.read(name_length).split(b"\x00", 1)[0].decode("utf-8", "replace")
            f.read(16)
            f.read(16)
            f.read(4)
            entries.append(name)
        return entries


manifest = json.loads(read(src / "DarvRelicPoolMod.json"))
check("manifest version", manifest.get("version") == version)
check("manifest min_game_version", manifest.get("min_game_version") == "0.111.1")
check(
    "manifest RitsuLib minimum",
    manifest.get("dependencies", [{}])[0].get("min_version") == "0.6.16",
)

for proj in (src / "DarvRelicPoolMod.csproj", src.parent / "DarvRelicPoolMod.Fool" / "DarvRelicPoolMod.Fool.csproj"):
    check(f"{proj.name} version", f"<Version>{version}</Version>" in read(proj))

check("root README version", f"| 版本 | {version} |" in read(root / "README.md"))
check("root README install source", "1.2.8数值与作者第22版" in read(root / "README.md"))
check("source README version", f"{version} is a single package" in read(src / "README.md"))
check("source Chinese README version", f"{version} 为单包体" in read(src / "README.zh.md"))
check("Chinese description version", f"{version} 为单包体" in read(root / "description" / "重做达弗_中文.md"))
check("English description version", f"{version} is a single package" in read(root / "description" / "重做达弗_英文.md"))

check("PRD version", "适用产品版本：1.2.8" in read(root / "1.PRD" / "001-项目范围与验收.md"))
check("SPEC version", "- 当前合并版本：5.0" in read(root / "6.SPEC" / "SPEC.md"))
check("SPEC product version", "- 适用产品版本：1.2.8" in read(root / "6.SPEC" / "SPEC.md"))
check("SPEC SP-084", "版本号必须为 `1.2.8`" in read(root / "6.SPEC" / "005-单包体与本地化-v4.md"))
check("SDD version", "- 项目：重做达弗（`DarvRelicPoolMod`）`1.2.8`" in read(root / "4.SDD" / "001-总体设计.md"))
check("acceptance checklist", (root / "2.PLANS" / "026-S-1.2.8数值与作者信息.md").is_file())
check("change log file", (root / "7.ChangeLog" / "014-1.2.8-2026-12-06.md").is_file())
check("change log index", "| 014 | 1.2.8 |" in read(root / "7.ChangeLog" / "ChangeLog.md"))
check("root changelog", "## [1.2.8]" in read(root / "CHANGELOG.md"))
check("source changelog", "## [1.2.8]" in read(src / "CHANGELOG.md"))
output = read(root / "10.OUTPUT" / "OUTPUT.md")
check("output snapshot version", "| 1.2.8数值与作者第22版 | 1.2.8 |" in output)
check("output snapshot name", "1.2.8数值与作者第22版" in output)

for label, folder in (("install", install), ("snapshot", snapshot)):
    for name in (
        "DarvRelicPoolMod.dll",
        "DarvRelicPoolMod.Fool.dll",
        "DarvRelicPoolMod.pck",
        "DarvRelicPoolMod.json",
    ):
        check(f"{label} {name}", (folder / name).is_file())
    check(f"{label} no main PDB", not (folder / "DarvRelicPoolMod.pdb").is_file())
    check(f"{label} no Fool PDB", not (folder / "DarvRelicPoolMod.Fool.pdb").is_file())

if (install / "DarvRelicPoolMod.json").is_file():
    installed = json.loads(read(install / "DarvRelicPoolMod.json"))
    check("installed manifest version", installed.get("version") == version)
    check("installed manifest min version", installed.get("min_game_version") == "0.111.1")

uploader = install / ".sts2-workshop-uploader"
if (uploader / "description.md").is_file():
    en = read(uploader / "description.md")
    zh = read(uploader / "localized" / "schinese" / "description.md")
    check("uploader English version", f"{version} is a single package" in en)
    check("uploader Chinese version", f"{version} 为单包体" in zh)
    check(
        "uploader states current support range",
        "0.107 and 0.113 are no longer supported" in en
        and "0.107 与 0.113 不再支持" in zh,
    )
    old_support = (
        "supports the default 0.107",
        "supports 0.107",
        "supports beta 0.113",
        "public beta 0.111.0 & 0.113.0",
        "支持 default 0.107",
        "支持 0.107",
        "支持 beta 0.113",
    )
    check(
        "uploader does not claim old support",
        not any(phrase in en or phrase in zh for phrase in old_support),
    )

if (snapshot / "DarvRelicPoolMod.json").is_file():
    snap_manifest = json.loads(read(snapshot / "DarvRelicPoolMod.json"))
    check("snapshot manifest version", snap_manifest.get("version") == version)

expected_author = "steam@再玩小卡组找人弄你\ngithub@Rim-World"
check("manifest two-line author", manifest.get("author") == expected_author)
if (install / "DarvRelicPoolMod.json").is_file():
    installed_author = json.loads(read(install / "DarvRelicPoolMod.json")).get("author")
    check("installed two-line author", installed_author == expected_author)
if (snapshot / "DarvRelicPoolMod.json").is_file():
    snapshot_author = json.loads(read(snapshot / "DarvRelicPoolMod.json")).get("author")
    check("snapshot two-line author", snapshot_author == expected_author)

pck_path = snapshot / "DarvRelicPoolMod.pck"
if pck_path.is_file():
    entries = pck_entries(pck_path)
    check("pck has localization", any("localization/eng/relics.json" in e for e in entries))
    check("pck has mod image", any(e.endswith("/mod_image.png") for e in entries))
    langs = ["eng", "zhs", "zht", "deu", "esp", "fra", "ind", "ita", "jpn", "kor", "pol", "ptb", "rus", "spa"]
    for lang in langs:
        check(f"pck relics {lang}", any(f"localization/{lang}/relics.json" in e for e in entries))
        check(f"pck settings {lang}", any(f"localization/settings/{lang}.json" in e for e in entries))
    check("pck 24+ relic images", sum("/images/relics/" in e and e.endswith(".png.import") for e in entries) >= 24)
    check("pck no C# source", not any(e.endswith(".cs") for e in entries))
    install_pck = install / "DarvRelicPoolMod.pck"
    if install_pck.is_file():
        check(
            "install and snapshot pck match",
            hashlib.sha256(read_bytes(pck_path)).digest() == hashlib.sha256(read_bytes(install_pck)).digest(),
        )

paths = [
    install / "DarvRelicPoolMod.dll",
    install / "DarvRelicPoolMod.Fool.dll",
    snapshot / "DarvRelicPoolMod.dll",
    snapshot / "DarvRelicPoolMod.Fool.dll",
]
if all(p.is_file() for p in paths):
    quoted = ",".join("'" + str(p).replace("'", "''") + "'" for p in paths)
    script = (
        "$ErrorActionPreference='Stop'; "
        f"@({quoted}) | ForEach-Object {{ [Reflection.AssemblyName]::GetAssemblyName($_).Version.ToString() }}"
    )
    result = subprocess.run(
        ["powershell.exe", "-NoProfile", "-Command", script],
        capture_output=True,
        text=True,
        check=False,
    )
    versions = [line.strip() for line in result.stdout.splitlines() if line.strip()]
    check("assembly version check ran", result.returncode == 0)
    check("assembly versions", versions == ["1.2.8.0"] * 4)

if failures:
    print("FAIL")
    print("\n".join(failures))
    sys.exit(1)
print("PASS: version 1.2.8, docs, install, snapshot, no PDB, PCK no .cs, two-line author and assembly versions")
