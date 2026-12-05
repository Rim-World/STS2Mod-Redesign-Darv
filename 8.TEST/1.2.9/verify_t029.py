from pathlib import Path

root = Path(__file__).resolve().parents[2]
src = root / "9.SRC" / "DarvRelicPoolMod"
fool_support = (src / "FoolSupport.cs").read_text(encoding="utf-8")
version_gate = (src / "FoolVersionGate.cs").read_text(encoding="utf-8")
game_preflight = (src / "FoolGamePreflight.cs").read_text(encoding="utf-8")
companion_preflight = (src / "FoolCompanionPreflight.cs").read_text(encoding="utf-8")
manifest = (src / "DarvRelicPoolMod.json").read_text(encoding="utf-8")
main_project = (src / "DarvRelicPoolMod.csproj").read_text(encoding="utf-8")
fool_project = (root / "9.SRC" / "DarvRelicPoolMod.Fool" / "DarvRelicPoolMod.Fool.csproj").read_text(encoding="utf-8")

errors = []

markers = [
    "FoolVersionGate.IsAtLeastSupportedVersion",
    "FoolGamePreflight.Validate",
    "LoadFromAssemblyPath",
    "FoolCompanionPreflight.Validate",
    "Activator.CreateInstance",
    "ModTypeDiscoveryHub.RegisterModAssembly",
    "IsAvailable = true",
]
positions = [fool_support.find(marker) for marker in markers]
for marker, position in zip(markers, positions):
    if position < 0:
        errors.append(f"FoolSupport missing {marker}")
if all(position >= 0 for position in positions) and positions != sorted(positions):
    errors.append("FoolSupport load order is not version -> game preflight -> load -> companion preflight -> create -> register")

if "FoolVersionPrefix" in fool_support:
    errors.append("FoolSupport still uses FoolVersionPrefix")
for value in ("MinimumMajor = 0", "MinimumMinor = 114", "MinimumPatch = 0"):
    if value not in version_gate:
        errors.append(f"FoolVersionGate missing {value}")
for value in (
    "MegaCrit.Sts2.Core.Models.Powers.ImpaledPower",
    "MegaCrit.Sts2.Core.Entities.FoolArrows.ArrowSlot",
    "MegaCrit.Sts2.Core.Commands.MelodyCmd",
    "MegaCrit.Sts2.Core.Models.Relics.ConductorsBaton",
    "MegaCrit.Sts2.Core.Models.Relics.Fertilizer",
    "MegaCrit.Sts2.Core.Models.Relics.Twine",
):
    if value not in game_preflight:
        errors.append(f"FoolGamePreflight missing {value}")
for value in ("GetBaseDefinition", "RegisterRelicAttribute", "AncientConductorsBaton", "AncientFertilizer", "AncientTwine"):
    if value not in companion_preflight:
        errors.append(f"FoolCompanionPreflight missing {value}")
for value in ('"version": "1.2.9"', '"min_game_version": "0.111.1"'):
    if value not in manifest:
        errors.append(f"manifest missing {value}")
for project_name, project in (("main", main_project), ("fool", fool_project)):
    if "<Version>1.2.9</Version>" not in project:
        errors.append(f"{project_name} csproj version is not 1.2.9")
for relic in ("AncientConductorsBaton.cs", "AncientFertilizer.cs", "AncientTwine.cs"):
    if f'<Compile Remove="Relics/{relic}" />' not in main_project:
        errors.append(f"main csproj does not exclude {relic}")

if errors:
    print("FAIL")
    for error in errors:
        print(error)
    raise SystemExit(1)

print("PASS: version gate, load order, preflight keys, type isolation and 1.2.9 versions")
