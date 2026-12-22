#!/usr/bin/env python3
"""W4b 静态检查：获得动画收尾后恢复古代遗物图标方向。"""

from __future__ import annotations

import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[3]
SRC = ROOT / "9.SRC" / "DarvRelicPoolMod"
PATCH_DIR = SRC / "Patches"
FAILURES: list[str] = []


def check(ok: bool, message: str) -> None:
    if not ok:
        FAILURES.append(message)


def main() -> int:
    patch = (PATCH_DIR / "NRelicAcquiredPatcher.cs").read_text(encoding="utf-8")
    entry = (SRC / "ModEntry.cs").read_text(encoding="utf-8")

    for needle in (
        'OptionalMethod<NRelicInventoryHolder>("DoFlash")',
        "AncientRelicIconTransform.IsAncient(relic.Model)",
        "relic.Icon.Scale != Godot.Vector2.One",
        "NRelicInventoryHoverPatcher.ApplyScale(relic, 1f)",
    ):
        check(needle in patch, f"acquired patch missing: {needle}")
    check(
        "PlayNewlyAcquiredAnimation" in patch,
        "comment must document the official animation entry point",
    )
    check(
        "public static void Postfix(NRelicInventoryHolder __instance)" in patch,
        "acquired patch Postfix signature is missing or renamed",
    )
    check(
        "cosmeticPatcher.RegisterPatch<Patches.NRelicAcquiredPatcher>()" in entry,
        "NRelicAcquiredPatcher is not registered in ModEntry",
    )
    check(
        "NRelicAcquiredPatcher" in entry,
        "ModEntry does not reference NRelicAcquiredPatcher",
    )
    apply_start = entry.find("private static void ApplyCosmeticPatches")
    apply_end = entry.find("private static void DisableCustomBehavior", apply_start)
    apply_body = entry[apply_start:apply_end] if apply_start >= 0 and apply_end > apply_start else ""
    check(
        "NRelicAcquiredPatcher" in apply_body,
        "NRelicAcquiredPatcher registration is outside ApplyCosmeticPatches",
    )

    # 官方两条动画分支都以 DoFlash 收尾；若游戏源码改掉这个回调，必须重做 W4b。
    for version in ("v0.111.0", "v0.114.0"):
        holder = (
            ROOT.parent
            / "STS2-Reference"
            / "01-References"
            / "STS2"
            / version
            / "decompiled"
            / "MegaCrit.Sts2.Core.Nodes.Relics"
            / "NRelicInventoryHolder.cs"
        )
        if not holder.exists():
            check(False, f"{version}: NRelicInventoryHolder.cs not found")
            continue
        source = holder.read_text(encoding="utf-8")
        start = source.find("public async Task PlayNewlyAcquiredAnimation")
        end = source.find("protected override void OnFocus()", start)
        body = source[start:end] if start >= 0 and end > start else ""
        check(body != "", f"{version}: PlayNewlyAcquiredAnimation not found")
        check(
            body.count("TweenCallback(Callable.From(DoFlash))") == 2,
            f"{version}: expected both animation branches to end with DoFlash",
        )
        check(
            'TweenProperty(_relic.Icon, "scale", Vector2.One' in body,
            f"{version}: expected the startLocation branch to tween scale to One",
        )

    if FAILURES:
        for failure in FAILURES:
            print(f"FAIL: {failure}")
        return 1
    print("PASS: W4b acquired-animation transform restore is wired to the DoFlash callback")
    return 0


if __name__ == "__main__":
    sys.exit(main())
