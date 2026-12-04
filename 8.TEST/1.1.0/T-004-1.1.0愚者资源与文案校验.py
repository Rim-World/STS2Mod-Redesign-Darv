"""T-004: 1.1.0 Fool content static checks (historical; current check is T-007).

Checks source assets, localization tokens, conditional compilation markers,
export list, and version metadata. Does not launch the game.
"""
from __future__ import annotations

import json
import sys
from pathlib import Path

from PIL import Image

ROOT = Path(__file__).resolve().parents[2]
SRC = ROOT / "9.SRC" / "DarvRelicPoolMod"
LOC = SRC / "DarvRelicPoolMod" / "localization"
failures: list[str] = []


def check(condition: bool, message: str) -> None:
    if not condition:
        failures.append(message)


def read(path: Path) -> str:
    return path.read_text(encoding="utf-8")


relic_keys = [
    "ANCIENT_CONDUCTORS_BATON",
    "ANCIENT_FERTILIZER",
    "ANCIENT_TWINE",
]
for key in relic_keys:
    lower = key.lower()
    small = SRC / "DarvRelicPoolMod" / "images" / "relics" / f"{lower}_small.png"
    big = SRC / "DarvRelicPoolMod" / "images" / "relics" / f"{lower}.png"
    check(small.exists(), f"missing small icon: {small}")
    check(big.exists(), f"missing big icon: {big}")
    if small.exists():
        image = Image.open(small)
        check(image.size == (85, 85), f"{small.name} size={image.size}, expected 85x85")
        check(image.mode == "RGBA", f"{small.name} mode={image.mode}, expected RGBA")
    if big.exists():
        image = Image.open(big)
        check(image.mode == "RGBA", f"{big.name} mode={image.mode}, expected RGBA")
        check(max(image.size) >= 200, f"{big.name} is unexpectedly small: {image.size}")

expected_titles = {
    "eng": {
        "ANCIENT_CONDUCTORS_BATON": "Ancient Conductor's Baton",
        "ANCIENT_FERTILIZER": "Ancient Fertilizer",
        "ANCIENT_TWINE": "Ancient Twine",
    },
    "zhs": {
        "ANCIENT_CONDUCTORS_BATON": "先古指挥棒",
        "ANCIENT_FERTILIZER": "先古肥料",
        "ANCIENT_TWINE": "先古合股线",
    },
    "zht": {
        "ANCIENT_CONDUCTORS_BATON": "先古指揮棒",
        "ANCIENT_FERTILIZER": "先古肥料",
        "ANCIENT_TWINE": "先古麻繩球",
    },
}
for lang, titles in expected_titles.items():
    data = json.loads(read(LOC / lang / "relics.json"))
    for key, title in titles.items():
        prefix = f"DARV_RELIC_POOL_MOD_RELIC_{key}"
        check(data.get(prefix + ".title") == title, f"{lang} {key} title mismatch")
        description = data.get(prefix + ".description", "")
        check(bool(description), f"{lang} {key} description missing")
        check(prefix + ".flavor" in data, f"{lang} {key} flavor missing")

zhs = json.loads(read(LOC / "zhs" / "relics.json"))
eng = json.loads(read(LOC / "eng" / "relics.json"))
zht = json.loads(read(LOC / "zht" / "relics.json"))
check("至少两种" in zhs["DARV_RELIC_POOL_MOD_RELIC_ANCIENT_CONDUCTORS_BATON.description"], "zhs baton trigger wording missing")
check("35%" in zhs["DARV_RELIC_POOL_MOD_RELIC_ANCIENT_CONDUCTORS_BATON.description"], "zhs baton percent missing")
check("energyIcons()" in zhs["DARV_RELIC_POOL_MOD_RELIC_ANCIENT_TWINE.description"], "zhs twine energy icon missing")
check("energyIcons()" in eng["DARV_RELIC_POOL_MOD_RELIC_ANCIENT_TWINE.description"], "eng twine energy icon missing")
check("energyIcons()" in zht["DARV_RELIC_POOL_MOD_RELIC_ANCIENT_TWINE.description"], "zht twine energy icon missing")
check("1点费用" not in zhs["DARV_RELIC_POOL_MOD_RELIC_ANCIENT_TWINE.description"], "zhs twine contains plain energy text")
check("1 點費用" not in zht["DARV_RELIC_POOL_MOD_RELIC_ANCIENT_TWINE.description"], "zht twine contains plain energy text")

for lang in ("eng", "zhs", "zht"):
    settings = json.loads(read(LOC / "settings" / f"{lang}.json"))
    check("toggle.fool.label" in settings, f"{lang} settings fool label missing")
    check("section.top.notice.fool" in settings, f"{lang} settings fool notice missing")

csproj = read(SRC / "DarvRelicPoolMod.csproj")
check("<Sts2HasFool" in csproj, "csproj missing Sts2HasFool property")
check("STS2_FOOL" in csproj, "csproj missing STS2_FOOL define")
check('"version": "1.1.0"' in read(SRC / "DarvRelicPoolMod.json"), "manifest version is not 1.1.0")
check('"min_game_version": "0.113.0"' in read(SRC / "DarvRelicPoolMod.json"), "manifest min version is not 0.113.0")

option_pool = read(SRC / "DarvOptionPool.cs")
check('case "FOOL"' in option_pool, "DarvOptionPool missing FOOL case")
for type_name in ("AncientConductorsBaton", "AncientFertilizer", "AncientTwine"):
    check(type_name in option_pool, f"DarvOptionPool missing {type_name}")
    check(type_name in read(SRC / "DarvAllPossibleOptions.cs"), f"AllPossibleOptions missing {type_name}")

mirror = read(SRC / "Patches" / "NRelicMirrorPatcher.cs")
for key in relic_keys:
    check(key in mirror, f"mirror patch missing {key}")
check("new Vector2(-1f, -1f)" in mirror, "mirror patch does not use 180-degree scale")

export = read(SRC / "export_presets.cfg")
for key in relic_keys:
    lower = key.lower()
    check(f"{lower}_small.png" in export, f"export list missing {lower}_small.png")
    check(f"{lower}.png" in export, f"export list missing {lower}.png")

if failures:
    print(f"FAILED ({len(failures)})")
    for failure in failures:
        print(" -", failure)
    sys.exit(1)
print("PASS: 1.1.0 Fool assets, localization, conditional build, and export list")
