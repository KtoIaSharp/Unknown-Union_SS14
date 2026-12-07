"""Паспорт UU: 32x32, состояния icon + inhand-left/right (4 направления).

Запуск: python Tools/gen_passport_sprite.py [--preview]
"""

import json
import sys
from pathlib import Path

from PIL import Image

ROOT = Path.cwd()
OUT = ROOT / "Resources" / "Textures" / "_UU" / "passport.rsi"
PREVIEW = ROOT / "sprites_preview"
PREVIEW_SCALE = 6

OUTLINE = (13, 15, 18, 255)
DARK = (30, 34, 41, 255)
MID = (47, 54, 64, 255)
LIT = (73, 83, 97, 255)
HI = (104, 116, 134, 255)
PAGE = (206, 202, 190, 255)
PAGE_SHADE = (168, 164, 152, 255)
PURPLE = (138, 108, 240, 255)
GOLD = (214, 178, 92, 255)


class Cell:
    def __init__(self, size=32):
        self.image = Image.new("RGBA", (size, size), (0, 0, 0, 0))
        self.px = self.image.load()

    def dot(self, x, y, color):
        if 0 <= x < 32 and 0 <= y < 32:
            self.px[x, y] = color

    def rect(self, x0, y0, x1, y1, color):
        for y in range(y0, y1):
            for x in range(x0, x1):
                self.dot(x, y, color)

    def frame(self, x0, y0, x1, y1, color):
        for x in range(x0, x1):
            self.dot(x, y0, color)
            self.dot(x, y1 - 1, color)
        for y in range(y0, y1):
            self.dot(x0, y, color)
            self.dot(x1 - 1, y, color)


def draw_icon(c: Cell):
    # Обложка паспорта.
    c.rect(7, 4, 25, 28, OUTLINE)
    c.rect(8, 5, 24, 27, DARK)

    # Кромка страниц справа.
    c.rect(22, 5, 24, 27, PAGE)
    c.rect(22, 5, 23, 27, PAGE_SHADE)

    # Корешок.
    c.rect(8, 5, 10, 27, MID)
    c.dot(8, 6, LIT)
    c.dot(8, 26, LIT)

    # Фиолетовая полоса UU.
    c.rect(11, 7, 21, 9, PURPLE)
    c.rect(11, 7, 21, 8, (168, 146, 252, 255))

    # Герб-кольцо.
    c.frame(13, 11, 19, 17, GOLD)
    c.rect(15, 13, 17, 15, GOLD)

    # Строки данных.
    c.rect(12, 19, 20, 20, HI)
    c.rect(12, 21, 18, 22, LIT)
    c.rect(12, 23, 20, 24, LIT)
    c.rect(12, 25, 16, 26, HI)


def draw_inhand(c: Cell, mirrored: bool):
    # В руке паспорт повёрнут: узкая книжка с фиолетовой полосой.
    c.rect(10, 7, 22, 25, OUTLINE)
    c.rect(11, 8, 21, 24, DARK)
    c.rect(11, 8, 21, 10, PURPLE)
    c.rect(11, 10, 12, 24, MID)
    c.frame(15, 13, 20, 18, GOLD)
    c.rect(14, 20, 19, 21, HI)
    c.rect(14, 22, 17, 23, LIT)

    if mirrored:
        c.image = c.image.transpose(Image.FLIP_LEFT_RIGHT)
        c.px = c.image.load()


def strip(image: Image) -> Image:
    """South, North, East, West — горизонтальная полоса 128x32."""
    out = Image.new("RGBA", (image.width * 4, image.height), (0, 0, 0, 0))
    for i in range(4):
        out.paste(image, (i * image.width, 0))
    return out


def write() -> None:
    OUT.mkdir(parents=True, exist_ok=True)

    icon = Cell()
    draw_icon(icon)

    left = Cell()
    draw_inhand(left, mirrored=False)

    right = Cell()
    draw_inhand(right, mirrored=True)

    icon.image.save(OUT / "icon.png")
    strip(left.image).save(OUT / "inhand-left.png")
    strip(right.image).save(OUT / "inhand-right.png")

    meta = {
        "version": 1,
        "license": "CC-BY-SA-3.0",
        "copyright": "Drawn for Unknown Union (UU)",
        "size": {"x": 32, "y": 32},
        "states": [
            {"name": "icon"},
            {"name": "inhand-left", "directions": 4},
            {"name": "inhand-right", "directions": 4},
        ],
    }
    (OUT / "meta.json").write_text(json.dumps(meta, ensure_ascii=False, indent=2), encoding="utf-8")
    print(f"written {OUT}")


def preview() -> None:
    PREVIEW.mkdir(parents=True, exist_ok=True)
    for name in ("icon", "inhand-left", "inhand-right"):
        image = Image.open(OUT / f"{name}.png")
        big = image.resize((image.width * PREVIEW_SCALE, image.height * PREVIEW_SCALE), Image.NEAREST)
        big.save(PREVIEW / f"passport_{name}_{PREVIEW_SCALE}x.png")
    print("previews written")


if __name__ == "__main__":
    write()
    if "--preview" in sys.argv:
        preview()
