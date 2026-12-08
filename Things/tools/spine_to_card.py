"""把 Things 的 spine 怪物渲染成女王卡图（1000x760 大图 + 329x250 小图，白底 + 软影）。

用法:
  python spine_to_card.py cave_maw chromatic_slime_small
  python spine_to_card.py --all
  python spine_to_card.py --all --out D:\\temp\\art

输出:
  <out>\\big\\<entry>.png      1000x760
  <out>\\<entry>.png           329x250
  entry = THINGS_<目录名大写>，与 ModelId.Entry 规则一致（全大写 slug）。

依赖: npx (spine-cli)、Pillow。
"""
from __future__ import annotations

import json
import shutil
import subprocess
import sys
import tempfile
from pathlib import Path

from PIL import Image, ImageDraw, ImageFilter

ROOT = Path(r"D:\My Projects\GodotProjects\STS2_Things-main\STS2_Things")
MONSTERS_DIR = ROOT / "animations" / "monsters"
STATIC_DIR = Path(r"D:\My Projects\GodotProjects\STS2_Things-main\images\monsters")
BIG_SIZE = (1000, 760)
SMALL_SIZE = (329, 250)
ANIM_PREFERENCE = ("idle_loop", "idle", "idle_hidden", "idle_1", "float", "loop")


def entry_of(dir_name: str) -> str:
    return f"THINGS_{dir_name.upper()}"


def pick_animation(spjson_path: Path) -> str:
    try:
        data = json.loads(spjson_path.read_text(encoding="utf-8"))
    except Exception:
        return ANIM_PREFERENCE[0]
    names = list((data.get("animations") or {}).keys())
    for wanted in ANIM_PREFERENCE:
        if wanted in names:
            return wanted
    return names[0] if names else ANIM_PREFERENCE[0]


def prepare_spine(src_dir: Path, work: Path) -> tuple[Path | None, str]:
    spjson = next(src_dir.glob("*.spjson"), None)
    if spjson is None:
        return None, ""
    name = spjson.stem
    atlas = src_dir / f"{name}.atlas"
    if atlas.exists():
        shutil.copy2(atlas, work / f"{name}.atlas")
    else:
        spatlas = src_dir / f"{name}.spatlas"
        if not spatlas.exists():
            return None, ""
        payload = json.loads(spatlas.read_text(encoding="utf-8"))
        (work / f"{name}.atlas").write_text(
            payload.get("atlas_data") or payload.get("atlasData") or "", encoding="utf-8")

    raw = spjson.read_bytes()
    if raw.startswith(b"\xef\xbb\xbf"):
        raw = raw[3:]
    (work / f"{name}.json").write_bytes(raw)
    for png in src_dir.glob("*.png"):
        shutil.copy2(png, work / png.name)
    return work / f"{name}.json", pick_animation(spjson)


def render_spine(json_path: Path, anim: str, out_png: Path) -> bool:
    cmd = ["npx", "--yes", "spine-cli", "render", str(json_path),
           "-a", anim, "-f", "png", "--frame", "1.2", "-o", str(out_png),
           "--background", "transparent", "--fit", "bounds"]
    try:
        subprocess.run(cmd, cwd=str(json_path.parent), check=True,
                       timeout=240, shell=True)
        return out_png.exists()
    except Exception as exc:  # noqa: BLE001
        print(f"  render failed: {exc}")
        return False


def compose(src_png: Path, out_dir: Path, entry: str) -> bool:
    sprite = Image.open(src_png).convert("RGBA")
    if sprite.getbbox() is None:
        print("  空白渲染")
        return False
    sprite = sprite.crop(sprite.getbbox())

    width, height = BIG_SIZE
    inner_w, inner_h = int(width * 0.88), int(height * 0.89)
    scale = min(inner_w / sprite.width, inner_h / sprite.height)
    sprite = sprite.resize((max(1, int(sprite.width * scale)),
                            max(1, int(sprite.height * scale))), Image.LANCZOS)

    canvas = Image.new("RGBA", BIG_SIZE, (255, 255, 255, 255))
    x = (width - sprite.width) // 2
    y = height - int(height * 0.06) - sprite.height

    sw, sh = int(sprite.width * 0.85), max(20, int(sprite.height * 0.12))
    pad = 60
    mask = Image.new("L", (sw + pad * 2, sh + pad * 2), 0)
    ImageDraw.Draw(mask).ellipse((pad, pad, pad + sw - 1, pad + sh - 1), fill=44)
    mask = mask.filter(ImageFilter.GaussianBlur(26))
    sy = int(min(height - sh - 8, y + sprite.height - sh // 2))
    canvas.paste(Image.new("RGBA", mask.size, (0, 0, 0, 255)),
                 (x + (sprite.width - sw) // 2 - pad, sy - pad), mask)
    canvas.alpha_composite(sprite, (x, y))
    (out_dir / "big").mkdir(parents=True, exist_ok=True)
    rgb = canvas.convert("RGB")
    rgb.save(out_dir / "big" / f"{entry.lower()}.png", "PNG")
    rgb.resize(SMALL_SIZE, Image.LANCZOS).save(out_dir / f"{entry.lower()}.png", "PNG")
    return True


def process(dir_name: str, out_dir: Path) -> bool:
    entry = entry_of(dir_name)
    src = MONSTERS_DIR / dir_name
    if src.is_dir():
        with tempfile.TemporaryDirectory(prefix="spine_") as tmp:
            work = Path(tmp)
            json_path, anim = prepare_spine(src, work)
            if json_path:
                rendered = work / f"{dir_name}.png"
                if render_spine(json_path, anim or ANIM_PREFERENCE[0], rendered):
                    print(f"[ok] {dir_name} ({anim}) -> {entry}")
                    return compose(rendered, out_dir, entry)

    for static in (STATIC_DIR / f"{dir_name}.png",):
        if static.exists():
            print(f"[static] {dir_name} -> {entry}")
            return compose(static, out_dir, entry)
    print(f"[skip] {dir_name}: 无 spine 也无静态立绘")
    return False


def main() -> None:
    argv = sys.argv[1:]
    out_dir = Path(tempfile.gettempdir()) / "things_card_art"
    if "--out" in argv:
        out_dir = Path(argv[argv.index("--out") + 1])
    targets = [a for a in argv if not a.startswith("--") and a != str(out_dir)]
    if "--all" in argv:
        targets = sorted(p.name for p in MONSTERS_DIR.iterdir() if p.is_dir())
    if not targets:
        print(__doc__)
        return

    out_dir.mkdir(parents=True, exist_ok=True)
    ok = sum(1 for name in targets if process(name, out_dir))
    print(f"\n完成 {ok}/{len(targets)} -> {out_dir}")


if __name__ == "__main__":
    main()
