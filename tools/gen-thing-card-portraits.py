#!/usr/bin/env python3
"""把琐事（STS2_Things）的怪物立绘合成为女王风格的卡面。

风格基准取自女王原版卡图（例如 TheQueen/images/card_portraits/monsters/withering_presence.png）：
    纯白背景 + 怪物居中 + 底部约 8~10% 留白 + 脚下一条柔化的灰色椭圆投影。

用法：
    python tools/gen-thing-card-portraits.py <源图.png> <输出目录> <slug> [--sizes big,small]

产物：
    <输出目录>/<slug>.png        1000x760
    <输出目录>/<slug>_small.png   329x250
"""

from __future__ import annotations

import argparse
import sys
from pathlib import Path

from PIL import Image, ImageDraw, ImageFilter

BIG = (1000, 760)
SMALL = (329, 250)

# 合成参数（改这里就能整体调风格）
MARGIN_X = 0.06       # 左右各留 6% 白边
TOP_MARGIN = 0.06     # 顶部留白
BOTTOM_MARGIN = 0.09  # 底部留白（投影落在这块区域里）
SHADOW_ALPHA = 88     # 投影中心不透明度
SHADOW_WIDTH = 0.62   # 投影宽度占画布比例
SHADOW_HEIGHT = 0.06 # 投影高度占画布比例
SHADOW_BLUR = 0.025   # 高斯模糊半径占画布高度比例
SHADOW_RGB = (140, 140, 140)


def content_bbox(img: Image.Image) -> tuple[int, int, int, int]:
    """取立绘的实心内容范围；有 alpha 用 alpha，否则退化为整张图。"""
    rgba = img.convert("RGBA")
    alpha = rgba.getchannel("A")
    if alpha.getextrema()[0] < 250:
        bbox = alpha.point(lambda v: 255 if v > 8 else 0).getbbox()
        if bbox is not None:
            return bbox
    return (0, 0, img.width, img.height)


def compose(src: Path) -> Image.Image:
    art_src = Image.open(src).convert("RGBA")
    art = art_src.crop(content_bbox(art_src))

    width, height = BIG
    available_w = width * (1 - 2 * MARGIN_X)
    available_h = height * (1 - TOP_MARGIN - BOTTOM_MARGIN)
    scale = min(available_w / art.width, available_h / art.height)
    art = art.resize(
        (max(1, round(art.width * scale)), max(1, round(art.height * scale))),
        Image.LANCZOS,
    )

    canvas = Image.new("RGBA", BIG, (255, 255, 255, 255))

    baseline = height * (1 - BOTTOM_MARGIN)

    mask = Image.new("L", BIG, 0)
    draw = ImageDraw.Draw(mask)
    shadow_w = width * SHADOW_WIDTH
    shadow_h = height * SHADOW_HEIGHT
    cx = width / 2
    cy = baseline - shadow_h * 0.5
    draw.ellipse(
        [cx - shadow_w / 2, cy - shadow_h / 2, cx + shadow_w / 2, cy + shadow_h / 2],
        fill=SHADOW_ALPHA,
    )
    mask = mask.filter(ImageFilter.GaussianBlur(radius=height * SHADOW_BLUR))
    shadow = Image.new("RGBA", BIG, SHADOW_RGB + (0,))
    shadow.putalpha(mask)
    canvas.alpha_composite(shadow)

    canvas.alpha_composite(art, ((width - art.width) // 2, round(baseline - art.height)))
    return canvas


def main(argv: list[str]) -> int:
    parser = argparse.ArgumentParser(description="琐事怪物立绘 → 女王风格卡面")
    parser.add_argument("source", type=Path, help="怪物立绘 PNG（带透明底最佳）")
    parser.add_argument("outdir", type=Path, help="输出目录")
    parser.add_argument("slug", help="输出文件名（不含扩展名），如 origin_fogmog")
    parser.add_argument("--sizes", default="big,small", help="要产出的尺寸，逗号分隔")
    args = parser.parse_args(argv)

    if not args.source.is_file():
        print(f"源图不存在: {args.source}", file=sys.stderr)
        return 1

    big = compose(args.source)
    args.outdir.mkdir(parents=True, exist_ok=True)

    wanted = {s.strip() for s in args.sizes.split(",") if s.strip()}
    if "big" in wanted:
        target = args.outdir / f"{args.slug}.png"
        big.save(target)
        print(f"写出 {target}  {big.width}x{big.height}")
    if "small" in wanted:
        target = args.outdir / f"{args.slug}_small.png"
        big.resize(SMALL, Image.LANCZOS).save(target)
        print(f"写出 {target}  {SMALL[0]}x{SMALL[1]}")
    return 0


if __name__ == "__main__":
    raise SystemExit(main(sys.argv[1:]))
