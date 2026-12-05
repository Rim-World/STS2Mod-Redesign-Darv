from pathlib import Path
import json, sys

root = Path(__file__).resolve().parents[2]
src = root / "9.SRC" / "DarvRelicPoolMod"
langs = ["eng","zhs","zht","deu","esp","fra","ind","ita","jpn","kor","pol","ptb","rus","spa"]
joy = {
    "eng":"Joy", "zhs":"喜悦", "zht":"喜悅", "deu":"Freude", "esp":"Júbilo",
    "fra":"Joie", "ind":"Riang", "ita":"Gioia", "jpn":"喜び", "kor":"기쁨",
    "pol":"Radość", "ptb":"Alegria", "rus":"Радость", "spa":"Felicidad",
}
vigor = {
    "eng":"Vigor", "zhs":"活力", "zht":"活力", "deu":"Elan", "esp":"Vigor",
    "fra":"Vigueur", "ind":"Bugar", "ita":"Vigore", "jpn":"活力", "kor":"활력",
    "pol":"Wigor", "ptb":"Vigor", "rus":"Бодрость", "spa":"Vigor",
}
mini_key = "DARV_RELIC_POOL_MOD_RELIC_ANCIENT_MINI_REGENT.description"
fert_key = "DARV_RELIC_POOL_MOD_RELIC_ANCIENT_FERTILIZER.description"
errors = []
keys = None
for lang in langs:
    p = src / "DarvRelicPoolMod" / "localization" / lang / "relics.json"
    d = json.loads(p.read_text(encoding="utf-8"))
    ks = set(d)
    if keys is None:
        keys = ks
    elif ks != keys:
        errors.append(f"{lang}: relic keys differ {sorted(keys ^ ks)}")
    if len(ks) != 45:
        errors.append(f"{lang}: expected 45 relic keys, got {len(ks)}")
    m = d[mini_key]
    f = d[fert_key]
    for token in ("{StrengthPower}", "{VigorPower}", "{Block}"):
        if token not in m:
            errors.append(f"{lang}: mini missing {token}")
    for token in ("{StrengthPower}", "{Block}", "{AimPower}"):
        if token not in f:
            errors.append(f"{lang}: fertilizer missing {token}")
    if joy[lang] not in f:
        errors.append(f"{lang}: fertilizer missing Joy term {joy[lang]}")
    vigor_term = "бодрост" if lang == "rus" else vigor[lang]
    if vigor_term not in m:
        errors.append(f"{lang}: mini missing Vigor term {vigor_term}")
    if "1.2.0" in m + f:
        errors.append(f"{lang}: stale 1.2.0 text")
    for k, v in d.items():
        if not isinstance(v, str) or not v:
            errors.append(f"{lang}: empty {k}")
        for tag in ("blue", "gold", "green", "red"):
            if v.count(f"[{tag}]") != v.count(f"[/{tag}]"):
                errors.append(f"{lang}: unbalanced {tag} in {k}")

mini_src = (src / "Relics" / "AncientMiniRegent.cs").read_text(encoding="utf-8")
fert_src = (src / "Relics" / "AncientFertilizer.cs").read_text(encoding="utf-8")
for needle in (
    "new PowerVar<StrengthPower>(1m)",
    "new PowerVar<VigorPower>(2m)",
    "new BlockVar(3m, ValueProp.Unpowered)",
    "AfterStarsGained",
    "AfterStarsSpent",
    "GrantRewards",
):
    if needle not in mini_src:
        errors.append(f"mini source missing {needle}")
for needle in (
    "new PowerVar<StrengthPower>(1m)",
    "new BlockVar(2m, ValueProp.Unpowered)",
    "new PowerVar<AimPower>(3m)",
    "card is not Sadness && card is not Joy",
    "FromCard<Joy>",
):
    if needle not in fert_src:
        errors.append(f"fertilizer source missing {needle}")

manifest = json.loads((src / "DarvRelicPoolMod.json").read_text(encoding="utf-8"))
manifest_version = manifest.get("version")
if not isinstance(manifest_version, str) or not manifest_version:
    errors.append("manifest version")
if manifest.get("min_game_version") != "0.111.1":
    errors.append("manifest min_game_version")
if manifest_version:
    for proj in (src / "DarvRelicPoolMod.csproj", src.parent / "DarvRelicPoolMod.Fool" / "DarvRelicPoolMod.Fool.csproj"):
        if f"<Version>{manifest_version}</Version>" not in proj.read_text(encoding="utf-8"):
            errors.append(f"{proj.name}: version")

exp = (src / "export_presets.cfg").read_text(encoding="utf-8")
for lang in langs:
    for p in [f"res://DarvRelicPoolMod/localization/{lang}/relics.json",
              f"res://DarvRelicPoolMod/localization/settings/{lang}.json"]:
        if p not in exp:
            errors.append(f"export missing {p}")

if errors:
    print("FAIL")
    print("\n".join(errors))
    sys.exit(1)
print(
    f"PASS: 14 languages, 45 relic keys, new relic effects, Joy/Vigor terms, "
    f"manifest {manifest_version}, export complete"
)
