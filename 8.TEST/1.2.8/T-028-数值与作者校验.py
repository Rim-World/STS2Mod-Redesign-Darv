"""1.2.8 先古指挥棒 30% 与两行 author 静态校验。只读文件，不构建、不启动游戏。"""
from pathlib import Path
import json
import sys

ROOT = Path(__file__).resolve().parents[2]
SRC = ROOT / "9.SRC" / "DarvRelicPoolMod"
LANGS = ["eng", "zhs", "zht", "deu", "esp", "fra", "ind", "ita", "jpn", "kor", "pol", "ptb", "rus", "spa"]
BATON = "DARV_RELIC_POOL_MOD_RELIC_ANCIENT_CONDUCTORS_BATON.description"
AUTHOR = "steam@再玩小卡组找人弄你\ngithub@Rim-World"
errors = []

manifest = json.loads((SRC / "DarvRelicPoolMod.json").read_text(encoding="utf-8"))
if manifest.get("version") != "1.2.8":
    errors.append(f"manifest version is {manifest.get('version')!r}")
if manifest.get("author") != AUTHOR:
    errors.append(f"manifest author is {manifest.get('author')!r}")
if len(manifest.get("author", "").splitlines()) != 2:
    errors.append("manifest author is not exactly two lines")

for proj in (SRC / "DarvRelicPoolMod.csproj", SRC.parent / "DarvRelicPoolMod.Fool" / "DarvRelicPoolMod.Fool.csproj"):
    if "<Version>1.2.8</Version>" not in proj.read_text(encoding="utf-8"):
        errors.append(f"{proj.name} version")

baton_source = (SRC / "Relics" / "AncientConductorsBaton.cs").read_text(encoding="utf-8")
if "return 0.70m;" not in baton_source:
    errors.append("baton source missing 0.70m")
if "return 0.65m;" in baton_source:
    errors.append("baton source still has 0.65m")
if "减少 30%" not in baton_source:
    errors.append("baton source comment lacks 30%")

for lang in LANGS:
    path = SRC / "DarvRelicPoolMod" / "localization" / lang / "relics.json"
    data = json.loads(path.read_text(encoding="utf-8"))
    desc = data.get(BATON, "")
    if "[blue]30%[/blue]" not in desc:
        errors.append(f"{lang}: missing [blue]30%[/blue]")
    if "[blue]35%[/blue]" in desc:
        errors.append(f"{lang}: still has [blue]35%[/blue]")
    for tag in ("blue", "gold", "green", "red"):
        if desc.count(f"[{tag}]") != desc.count(f"[/{tag}]"):
            errors.append(f"{lang}: unbalanced {tag}")
    if len(data) != 45:
        errors.append(f"{lang}: expected 45 relics keys, got {len(data)}")

if errors:
    print("FAIL")
    print("\n".join(errors))
    sys.exit(1)
print("PASS: baton 30%, source 0.70m, 14 languages, 45 keys, two-line author, version 1.2.8")
