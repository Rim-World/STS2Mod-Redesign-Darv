from pathlib import Path
import json, re, sys

root = Path(__file__).resolve().parents[2]
src = root / "9.SRC" / "DarvRelicPoolMod" / "DarvRelicPoolMod"
langs = ["eng","zhs","zht","deu","esp","fra","ind","ita","jpn","kor","pol","ptb","rus","spa"]
keys = None
settings_keys = None
errors = []

for lang in langs:
    rp = src / "localization" / lang / "relics.json"
    sp = src / "localization" / "settings" / f"{lang}.json"
    if not rp.exists(): errors.append(f"missing {rp}"); continue
    if not sp.exists(): errors.append(f"missing {sp}"); continue
    r = json.loads(rp.read_text(encoding="utf-8"))
    s = json.loads(sp.read_text(encoding="utf-8"))
    rs = set(r); ss = set(s)
    if keys is None: keys = rs; settings_keys = ss
    if rs != keys: errors.append(f"{lang} relic keys differ: {sorted(keys ^ rs)}")
    if ss != settings_keys: errors.append(f"{lang} settings keys differ: {sorted(settings_keys ^ ss)}")
    tw = "DARV_RELIC_POOL_MOD_RELIC_ANCIENT_TWINE.description"
    if "{Energy:energyIcons()}" not in r.get(tw, ""): errors.append(f"{lang} Twine missing energy icon")
    ba = "DARV_RELIC_POOL_MOD_RELIC_ANCIENT_CONDUCTORS_BATON.description"
    attack = {"eng":"attack damage","zhs":"攻击伤害","zht":"攻擊傷害","deu":"Angriff","esp":"ataques","fra":"attaque","ind":"serangan","ita":"attacchi","jpn":"アタック","kor":"공격","pol":"Atak","ptb":"ataques","rus":"атак","spa":"ataques"}[lang]
    if "35" not in r.get(ba, "") or attack not in r.get(ba, ""): errors.append(f"{lang} Baton wording/35 missing")
    for k, v in list(r.items()) + list(s.items()):
        if not isinstance(v, str) or not v: errors.append(f"{lang} empty {k}")
        for tag in ("blue", "gold", "green", "red"):
            if v.count(f"[{tag}]") != v.count(f"[/{tag}]"): errors.append(f"{lang} unbalanced {tag} in {k}")

manifest = json.loads((src.parent / "DarvRelicPoolMod.json").read_text(encoding="utf-8"))
if manifest.get("version") != "1.2.0": errors.append("manifest version")
if manifest.get("min_game_version") != "0.111.1": errors.append("manifest min_game_version")

exp = (src.parent / "export_presets.cfg").read_text(encoding="utf-8")
for lang in langs:
    for p in [f"res://DarvRelicPoolMod/localization/{lang}/relics.json",
              f"res://DarvRelicPoolMod/localization/settings/{lang}.json"]:
        if p not in exp: errors.append(f"export missing {p}")

if errors:
    print("FAIL")
    print("\n".join(errors))
    sys.exit(1)
print(f"PASS: {len(langs)} languages, {len(keys)} relic keys, {len(settings_keys)} settings keys, manifest 1.2.0, export complete")
