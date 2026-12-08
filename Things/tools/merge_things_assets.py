"""合并琐事卡本地化片段到女王主表，并把 spine 卡图按 entry 重命名。

用法：
    python merge_things_assets.py            # 合并 loc + 生成 entry 命名卡图
    python merge_things_assets.py --loc      # 只合并本地化
    python merge_things_assets.py --art      # 只处理卡图
"""
from __future__ import annotations

import argparse
import json
import shutil
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]          # the-queen/
THINGS = ROOT / "Things"
LOC_PARTS = THINGS / "loc_parts"
SPEC = THINGS / "docs" / "cards_spec.json"
ART_DIR = THINGS / "Art" / "card_portraits"
LOC_ROOT = ROOT / "TheQueen" / "localization"


def merge_loc() -> int:
    if not LOC_PARTS.is_dir():
        print("no loc_parts dir")
        return 0
    total = 0
    for lang in ("zhs", "eng"):
        target = LOC_ROOT / lang / "cards.json"
        data = json.loads(target.read_text(encoding="utf-8-sig"))
        added = 0
        for part in sorted(LOC_PARTS.glob(f"*.{lang}.json")):
            try:
                entries = json.loads(part.read_text(encoding="utf-8-sig"))
            except Exception as exc:  # noqa: BLE001
                print(f"[skip] {part.name}: {exc}")
                continue
            for key, value in entries.items():
                if key not in data:
                    added += 1
                data[key] = value
        target.write_text(
            json.dumps(data, ensure_ascii=False, indent=1) + "\n", encoding="utf-8"
        )
        print(f"[loc] {lang}: +{added} keys -> {target.relative_to(ROOT)}")
        total += added
    return total


def snake(name: str) -> str:
    out = []
    for i, ch in enumerate(name):
        if ch.isupper() and i and not name[i - 1].isupper():
            out.append("_")
        out.append(ch.lower())
    return "".join(out)


def map_art() -> int:
    spec = json.loads(SPEC.read_text(encoding="utf-8"))
    done = 0
    for card in spec:
        entry = card["entry"]
        monster_key = snake(card["monster_id"])
        sources = [
            (ART_DIR / "big" / f"{monster_key}.png", ART_DIR / "big" / f"{entry}.png"),
            (ART_DIR / f"{monster_key}.png", ART_DIR / f"{entry}.png"),
        ]
        for src, dst in sources:
            if src.is_file() and not dst.exists():
                shutil.copy2(src, dst)
                done += 1
    print(f"[art] copied {done} files")
    return done


def main() -> None:
    ap = argparse.ArgumentParser()
    ap.add_argument("--loc", action="store_true")
    ap.add_argument("--art", action="store_true")
    args = ap.parse_args()
    do_all = not (args.loc or args.art)
    if args.loc or do_all:
        merge_loc()
    if args.art or do_all:
        map_art()


if __name__ == "__main__":
    sys.exit(main())
