#!/usr/bin/env python3
"""W5 静态检查：蛇眼行控件生命周期、语言刷新与设置生命周期补丁。"""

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


def body_between(source: str, start_marker: str, end_marker: str) -> str:
    start = source.find(start_marker)
    if start < 0:
        return ""
    end = source.find(end_marker, start + len(start_marker))
    return source[start:end] if end > start else ""


def main() -> int:
    ui = (SRC / "DarvSettingsUi.cs").read_text(encoding="utf-8")
    reset_patch = (PATCH_DIR / "SettingsPendingResetPatcher.cs").read_text(encoding="utf-8")
    visual_patch = (PATCH_DIR / "SettingsVisualRefreshPatcher.cs").read_text(encoding="utf-8")
    entry = (SRC / "ModEntry.cs").read_text(encoding="utf-8")

    check("_sneckoButtons" not in ui, "static _sneckoButtons list must be removed")
    check("SyncSneckoRowVisuals" not in ui, "old static control sync method must be removed")

    row = body_between(ui, "private sealed class SneckoRow", "public static void Register()")
    check(row != "", "SneckoRow class not found")
    for needle in (
        "Label[] labels",
        "(ModSettingsToggleControl Toggle, DeferredSaveBinding Binding)[] toggles",
        "GodotObject.IsInstanceValid(labels[i])",
        "GodotObject.IsInstanceValid(toggle)",
        "toggle.SetValue(binding.Read())",
    ):
        check(needle in row, f"SneckoRow missing: {needle}")

    build = body_between(ui, "private static Control BuildSneckoRow", "private static void OnSneckoToggleChanged")
    check("var labels = new Label[names.Count]" in build, "BuildSneckoRow must retain label references")
    check("var toggles = new (ModSettingsToggleControl Toggle" in build, "BuildSneckoRow must retain toggle references")
    check("_sneckoRows.Add(new SneckoRow(column, names.ToArray(), labels, toggles))" in build,
          "BuildSneckoRow must add a row object")

    refresh = body_between(ui, "public static void RefreshSneckoRows()", "public static void ResetPendingBindings()")
    check("_sneckoRows.RemoveAll(row => !row.IsAlive())" in refresh, "RefreshSneckoRows must prune dead rows")
    check("row.Refresh()" in refresh, "RefreshSneckoRows must refresh live rows")
    check("CharacterName" in refresh or "labels[i].Text" in row, "labels must be re-localized")

    reset = body_between(ui, "public static void ResetPendingBindings()", "private static void SaveAndQuit()")
    check("ClearPending()" in reset, "ResetPendingBindings must clear pending values")
    for forbidden in ("SetValue(", "RefreshSneckoRows", "SyncSneckoRowVisuals"):
        check(forbidden not in reset, f"ResetPendingBindings must not touch UI through: {forbidden}")

    reset_prefix = body_between(reset_patch, "public static void Prefix()", "}\n}")
    check("try" in reset_prefix and "catch (Exception e)" in reset_prefix,
          "SettingsPendingResetPatcher.Prefix must catch exceptions")
    check("MegaCrit.Sts2.Core.Logging.Log.Error" in reset_prefix,
          "SettingsPendingResetPatcher.Prefix must log failures")
    check("PatchTarget.Method<RitsuModSettingsSubmenu>(\"OnSubmenuOpened\")" in reset_patch,
          "SettingsPendingResetPatcher must target OnSubmenuOpened")
    check("PatchTarget.Method<RitsuModSettingsSubmenu>(\"OnSubmenuClosed\")" in reset_patch,
          "SettingsPendingResetPatcher must target OnSubmenuClosed")

    check("PatchTarget.Method<RitsuModSettingsSubmenu>(\"OnSubmenuOpened\")" in visual_patch,
          "visual refresh patch must target OnSubmenuOpened")
    check("PatchTarget.Method<RitsuModSettingsSubmenu>(\"OnLocaleChanged\")" in visual_patch,
          "visual refresh patch must target OnLocaleChanged")
    check("public static void Postfix()" in visual_patch,
          "visual refresh patch must have a Postfix")
    check("DarvSettingsUi.RefreshSneckoRows()" in visual_patch,
          "visual refresh patch must call RefreshSneckoRows")
    check("catch (Exception e)" in visual_patch,
          "visual refresh patch must catch exceptions")
    check("IsCritical => false" in visual_patch,
          "visual refresh patch must remain optional")

    apply = body_between(entry, "private static void ApplyCosmeticPatches()", "private static void DisableCustomBehavior")
    check("RegisterPatch<Patches.SettingsVisualRefreshPatcher>()" in apply,
          "SettingsVisualRefreshPatcher is not registered in ApplyCosmeticPatches")

    check("IsCritical => true" in reset_patch,
          "pending reset patch must be critical")
    required = body_between(entry, "private static void ApplyRequiredPatches()",
                            "private static void ApplyCosmeticPatches()")
    check("RegisterPatch<Patches.SettingsPendingResetPatcher>()" in required,
          "SettingsPendingResetPatcher must be registered in ApplyRequiredPatches")
    check("RegisterPatch<Patches.SettingsPendingResetPatcher>()" not in apply,
          "SettingsPendingResetPatcher must not remain in ApplyCosmeticPatches")

    package_source = (
        ROOT
        / "TMP"
        / "1.2.4"
        / "ritsulib-inspect"
        / "ritsulib-0.6.16-src"
        / "src"
        / "Settings"
        / "ModSettingsUi"
        / "Core"
        / "RitsuModSettingsSubmenu.cs"
    )
    decompiled_source = (
        ROOT.parent
        / "STS2-Reference"
        / "02-Other-Archives"
        / "Mods"
        / "Decompiled"
        / "ritsulib-decompiled-core"
        / "STS2RitsuLib.Settings"
        / "RitsuModSettingsSubmenu.cs"
    )
    submenu = package_source if package_source.exists() else decompiled_source
    if submenu.exists():
        submenu_source = submenu.read_text(encoding="utf-8")
        check("private void OnLocaleChanged()" in submenu_source,
              "RitsuLib must expose private OnLocaleChanged for the lifecycle patch")
        check(
            "EnsureUiUpToDate(true, true)" in submenu_source
            or "EnsureUiUpToDate(forceStructure: true" in submenu_source,
            "RitsuLib locale change must trigger a full UI structure refresh",
        )
        if submenu == package_source:
            check("ResetUiPresentationCaches" in submenu_source,
                  "RitsuLib 0.6.16 locale change must reset page caches")
    else:
        check(False, "RitsuLib 0.6.16 / decompiled submenu source not found")

    if FAILURES:
        for failure in FAILURES:
            print(f"FAIL: {failure}")
        return 1
    print("PASS: W5 settings rows own their controls and refresh on open/locale lifecycle")
    return 0


if __name__ == "__main__":
    sys.exit(main())
