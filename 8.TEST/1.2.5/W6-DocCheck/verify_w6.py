"""W6 文档与契约静态核对。只读文件，不构建、不启动游戏。"""

from __future__ import annotations

import re
import urllib.parse
from pathlib import Path

ROOT = Path(__file__).resolve().parents[3]
FAILURES: list[str] = []


def read(relative: str) -> str:
    return (ROOT / relative).read_text(encoding="utf-8")


def check(condition: bool, message: str) -> None:
    status = "PASS" if condition else "FAIL"
    print(f"{status}: {message}")
    if not condition:
        FAILURES.append(message)


review = read("3.DOCS/028-R-1.2.5全面审阅.md")
for number in range(1, 24):
    check(
        re.search(rf"### REV-{number:02d}\b", review) is not None,
        f"028-R contains REV-{number:02d}",
    )

spec = read("6.SPEC/SPEC.md")
check("SP-020（已废止）" not in spec, "SPEC does not retire SP-020 in the RQ-011 trace")
check(
    "| RQ-011 | SP-020、SP-086、SP-087 |" in spec,
    "RQ-011 trace points to the current SP-020, SP-086 and SP-087",
)

sdd3 = read("4.SDD/003-单包体与愚者可选程序集.md")
check("_firstOwnerTurnStarted" in sdd3, "SDD-003 names _firstOwnerTurnStarted")
check("首个拥有者回合只设置" in sdd3, "SDD-003 keeps the first-owner-turn flag")
check("第二个及之后的拥有者回合才清零" in sdd3, "SDD-003 clears from the second owner turn")
check("AfterCombatEnd" in sdd3, "SDD-003 documents combat-end cleanup")

sdd1 = read("4.SDD/001-总体设计.md")
check(
    "13 个布尔项（含 `FoolEnabled` 与 `SneckoFool`）" in sdd1,
    "SDD-001 counts 13 settings booleans and names FoolEnabled/SneckoFool",
)

for changelog in ("CHANGELOG.md", "9.SRC/DarvRelicPoolMod/CHANGELOG.md"):
    source = read(changelog)
    check(
        "后迁至 `2.PLANS/019-S-1.2.5人工验收与发布清单.md`" in source,
        f"{changelog} points T-010 to PLANS 019",
    )
    check("18eef01b16" in source, f"{changelog} records the migration commit")
    check("a58e7fe6bf" in source, f"{changelog} records the creation commit")
    check("登记测试索引" not in source, f"{changelog} no longer registers T-010 as a test")

ancient = read("9.SRC/DarvRelicPoolMod/Relics/AncientIvoryTile.cs")
check("费用大于等于 2" in ancient, "AncientIvoryTile uses the card-cost semantics")
check("实际耗能大于等于 2" not in ancient, "AncientIvoryTile no longer claims actual spending")

doc8 = read("3.DOCS/008-T-塔1六遗物塔2机制映射.md")
check("费用大于等于 2" in doc8, "DOCS-008 documents the card-cost threshold")
for relative in (
    "9.SRC/DarvRelicPoolMod/README.zh.md",
    "description/重做达弗_中文.md",
):
    source = read(relative)
    check("费用大于等于 2" in source, f"{relative} uses the card-cost wording")
    check("实际耗能" not in source, f"{relative} no longer claims actual spending")

prd = read("1.PRD/001-项目范围与验收.md")
check("### RQ-024 1.2.5 审阅问题修复" in prd, "PRD adds RQ-024")
check(
    "W1 至 W6 已完成" in prd and "W6 独立审阅 PASS" in prd,
    "PRD records W1-W6 complete and W6 review PASS",
)
check(
    "REV-01、REV-02 待 W8，REV-05 待 W7" in prd,
    "PRD leaves the W7/W8 P1/P2 items open",
)
check(
    "该日志早于 W1-W5 审阅修复" in prd,
    "PRD marks the 0.111.1 log as pre-W1-W5",
)
check(
    "1.2.5 在 0.111.1 无头启动通过" in prd,
    "PRD records the current 0.111.1 headless evidence",
)
check(
    "1.2.5 在 0.114.0 尚未无头或实机启动" in prd,
    "PRD does not present historical 0.114 logs as current evidence",
)

plan21 = read("2.PLANS/021-G-1.2.5审阅问题分批修复.md")
plans_index = read("2.PLANS/PLANS.md")
complete_state = "W1 至 W6 已完成；W7 未开始"
check(complete_state in plan21, "PLAN-021 header marks W6 complete")
check(complete_state in plans_index, "PLANS index marks W6 complete")

plan19 = read("2.PLANS/019-S-1.2.5人工验收与发布清单.md")
check(
    "8.TEST/1.2.5/T-015-111-headless.stdout.log" in plan19,
    "PLAN-019 points to the current 0.111.1 headless log",
)
check(
    "1.2.1/1.2.2" in plan19,
    "PLAN-019 marks the 0.114.0 logs as historical",
)

spec002 = read("6.SPEC/002-选项生成与遗物.md")
check(
    "清空起始牌组" in spec002 and "剔除潘多拉魔盒" in spec002,
    "SPEC keeps the W2 Pandora exception",
)
check(
    "SP-105" in read("6.SPEC/004-兼容与故障.md")
    and "SP-105" in read("6.SPEC/003-设置与存档.md"),
    "SPEC keeps the W3 required-patch fallback clause",
)
pool = read("9.SRC/DarvRelicPoolMod/DarvOptionPool.cs")
check(
    pool.index("AncientBookmark")
    < pool.index("AncientBigHat")
    < pool.index("AncientIvoryTile"),
    "Necrobinder pool order matches the SPEC table",
)

changed_docs = [
    "1.PRD/001-项目范围与验收.md",
    "4.SDD/001-总体设计.md",
    "4.SDD/003-单包体与愚者可选程序集.md",
    "6.SPEC/SPEC.md",
    "CHANGELOG.md",
    "9.SRC/DarvRelicPoolMod/CHANGELOG.md",
    "9.SRC/DarvRelicPoolMod/README.zh.md",
    "description/重做达弗_中文.md",
    "3.DOCS/008-T-塔1六遗物塔2机制映射.md",
    "2.PLANS/019-S-1.2.5人工验收与发布清单.md",
    "2.PLANS/021-G-1.2.5审阅问题分批修复.md",
    "2.PLANS/PLANS.md",
    "8.TEST/TEST.md",
    "8.TEST/1.2.5/T-022-W6文档与契约核对.md",
]
missing_links: list[str] = []
for relative in changed_docs:
    document = ROOT / relative
    for match in re.finditer(r"\[[^\]]*\]\(([^)]+)\)", read(relative)):
        target = match.group(1).strip()
        if target.startswith(("http://", "https://", "mailto:", "#", "res://")):
            continue
        target = urllib.parse.unquote(target.split("#", 1)[0])
        if target and not (document.parent / target).resolve().exists():
            missing_links.append(f"{relative} -> {target}")
check(not missing_links, f"relative markdown links resolve: {missing_links}")

if FAILURES:
    print(f"\n{len(FAILURES)} check(s) failed.")
    raise SystemExit(1)

print("\nPASS: W6 documentation and contract checks")
