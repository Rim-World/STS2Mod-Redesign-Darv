"""W4a: verify ancient relic icon assets and transform entry points.

Asset check: extract the installed game's relic atlas, crop the six old ancient
relic sprites, mirror them, and compare them byte-for-byte with the mod's
BigIcon assets. The atlas stores BGRA after BC7 decoding, so swap R/B before
comparison.

Static check: verify that event/hover patches use the shared
AncientRelicIconTransform and that Large icons skip render-level transforms.

Run from the repository root:
    python 8.TEST/1.2.5/W4a-IconCheck/verify_w4a.py
"""
from __future__ import annotations

import importlib.util
import os
import re
import struct
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[3]
SRC = ROOT / "9.SRC" / "DarvRelicPoolMod"
PCK = Path(os.environ.get(
    "STS2_PCK",
    r"C:/Game/Steam/steamapps/common/Slay the Spire 2/SlayTheSpire2.pck",
))
ASSET_DIR = SRC / "DarvRelicPoolMod" / "images" / "relics"
PATCH_DIR = SRC / "Patches"

ASSETS = {
    "big_hat": "ancient_big_hat.png",
    "bookmark": "ancient_bookmark.png",
    "ivory_tile": "ancient_ivory_tile.png",
    "lunar_pastry": "ancient_lunar_pastry.png",
    "mini_regent": "ancient_mini_regent.png",
    "orange_dough": "ancient_orange_dough.png",
}


def check(condition: object, message: str) -> None:
    if not condition:
        raise AssertionError(message)


def load_pck_list_module():
    path = ROOT / "TOOLS" / "scripts" / "pck_list.py"
    spec = importlib.util.spec_from_file_location("darv_pck_list", path)
    check(spec is not None and spec.loader is not None, f"cannot load {path}")
    module = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(module)
    return module


def read_entry(f, entry):
    f.seek(entry[1])
    return f.read(entry[2])


def decode_atlas(data: bytes):
    from PIL import Image
    import texture2ddecoder

    check(data[:4] == b"GST2", "atlas is not GST2")
    width, height = struct.unpack_from("<HH", data, 0x28)
    mipmaps, image_format = struct.unpack_from("<II", data, 0x2C)
    check(mipmaps == 0, f"unexpected atlas mipmaps: {mipmaps}")
    check(image_format == 22, f"unexpected atlas format: {image_format}")
    payload_size = width * height
    check(len(data) - 0x34 == payload_size, "atlas payload size mismatch")
    raw = texture2ddecoder.decode_bc7(data[0x34:], width, height)
    image = Image.frombytes("RGBA", (width, height), raw)
    red, green, blue, alpha = image.split()
    # texture2ddecoder returns BGRA for this BC7 atlas.
    return Image.merge("RGBA", (blue, green, red, alpha))


def check_assets() -> None:
    from PIL import Image, ImageChops

    pck_list = load_pck_list_module()
    check(PCK.is_file(), f"PCK not found: {PCK}")

    with PCK.open("rb") as f:
        _, _, _, entries = pck_list.read_dir(f)
        by_path = {entry[0]: entry for entry in entries}
        atlas_path = next(
            (path for path in by_path if ".godot/imported/relic_atlas.png-" in path and path.endswith(".ctex")),
            None,
        )
        check(atlas_path is not None, "relic atlas ctex not found in PCK")
        atlas = decode_atlas(read_entry(f, by_path[atlas_path]))

        asymmetric = 0
        for sprite, asset_name in ASSETS.items():
            resource_path = f"images/atlases/relic_atlas.sprites/{sprite}.tres"
            check(resource_path in by_path, f"missing {resource_path}")
            text = read_entry(f, by_path[resource_path]).decode("utf-8")
            match = re.search(r"region = Rect2\(([^)]*)\)", text)
            check(match is not None, f"missing region in {resource_path}")
            x, y, width, height = [int(float(value)) for value in match.group(1).split(",")]
            official_unmirrored = atlas.crop((x, y, x + width, y + height))
            custom_path = ASSET_DIR / asset_name
            check(custom_path.is_file(), f"missing {custom_path}")
            custom = Image.open(custom_path).convert("RGBA")
            check(custom.size == official_unmirrored.size, f"{asset_name} size {custom.size} != {official_unmirrored.size}")
            diff = ImageChops.difference(custom, official_unmirrored.transpose(Image.FLIP_LEFT_RIGHT))
            check(diff.getbbox() is None, f"{asset_name} is not the exact mirrored official sprite")
            if ImageChops.difference(custom, official_unmirrored).getbbox() is not None:
                asymmetric += 1
        check(asymmetric > 0, "all test sprites are symmetric; mirror check would be meaningless")


def check_source() -> None:
    helper = (PATCH_DIR / "AncientRelicIconTransform.cs").read_text(encoding="utf-8")
    event = (PATCH_DIR / "NEventOptionIconPatcher.cs").read_text(encoding="utf-8")
    hover = (PATCH_DIR / "FoolRelicHoverPatcher.cs").read_text(encoding="utf-8")
    mirror = (PATCH_DIR / "NRelicMirrorPatcher.cs").read_text(encoding="utf-8")

    for needle in (
        "internal const string AncientPrefix",
        "DARV_RELIC_POOL_MOD_RELIC_ANCIENT_CONDUCTORS_BATON",
        "DARV_RELIC_POOL_MOD_RELIC_ANCIENT_FERTILIZER",
        "DARV_RELIC_POOL_MOD_RELIC_ANCIENT_TWINE",
        "internal static bool IsAncient",
        "internal static bool IsFoolAncient",
        "internal static Vector2 ScaleFor",
    ):
        check(needle in helper, f"helper missing: {needle}")
    normalized = " ".join(helper.split())
    check(
        "IsFoolAncient(model) ? new Vector2(-factor, -factor) : new Vector2(-factor, factor)" in normalized,
        "ScaleFor ternary does not map Fool to (-,-) and old six to (-,+)",
    )

    check(event.count("AncientRelicIconTransform.IsAncient") == 1, "event patch does not use IsAncient")
    check("AncientRelicIconTransform.ScaleFor(relic, 1f)" in event, "event patch does not use ScaleFor")
    check("icon.Scale = scale" in event, "event patch does not apply computed scale")
    check("IsFoolAncient" not in event, "event patch still has a Fool-only condition")

    check(hover.count("AncientRelicIconTransform.IsAncient") == 4, "hover does not cover four entry points")
    check("AncientRelicIconTransform.ScaleFor(relic.Model, factor)" in hover, "hover does not use ScaleFor")
    check("icon.Scale = scale" in hover, "hover does not apply computed scale")
    check(
        re.search(r"\b(?:relic\.)?Outline\.Scale\s*=", hover) is None,
        "hover must not assign the child Outline scale; it inherits Icon.Scale",
    )
    check("IsFoolAncient" not in hover, "hover still has a Fool-only condition")
    check("new Vector2(-factor" not in hover, "hover still hard-codes a sign")

    check("AncientRelicIconTransform.IsAncient(model)" in mirror, "NRelic mirror does not use IsAncient")
    check("if (IsLargeIcon(__instance))" in mirror, "NRelic mirror does not skip Large icons")
    check("ApplyTransformToTextureRects(__instance, Vector2.One)" in mirror, "NRelic mirror does not reset Large icons")
    check("AncientRelicIconTransform.ScaleFor(model, 1f)" in mirror, "NRelic mirror does not use ScaleFor")
    check("IsFoolAncient" not in mirror, "NRelic mirror still has a Fool-only branch")


def main() -> int:
    if str(ROOT) not in sys.path:
        sys.path.insert(0, str(ROOT))
    check_assets()
    check_source()
    print("PASS: W4a six mirrored BigIcons match the installed atlas; all transform entries use the shared helper")
    return 0


if __name__ == "__main__":
    try:
        raise SystemExit(main())
    except Exception as error:
        print(f"FAIL: {error}", file=sys.stderr)
        raise SystemExit(1)
