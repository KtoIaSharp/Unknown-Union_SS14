"""Спрайт «Книги Креста» (ЦВК) в апстримном стиле книг SS14.

Ориентир — Resources/Textures/Objects/Misc/books.rsi/book_icon.png:
16x21 в тайле 32x32, корешок слева, блок страниц справа с золотым обрезом,
эмблема в центре, 20 цветов, контур тонированный, тень внизу.
"""
from __future__ import annotations

import json
import sys
from pathlib import Path

from PIL import Image

ROOT = Path.cwd()

# контур и тень — тёмный фиолетовый, не чёрный
EDGE = (34, 20, 38)
SHADOW = (26, 14, 30)
# корешок
SPINE_D = (66, 40, 72)
SPINE = (92, 58, 100)
# обложка
COVER_D = (72, 44, 80)
COVER = (96, 60, 104)
COVER_L = (124, 84, 132)
# страницы
PAGE_D = (188, 186, 184)
PAGE = (202, 200, 198)
PAGE_L = (232, 232, 230)
# золото
GOLD_D = (160, 122, 46)
GOLD = (214, 176, 92)
GOLD_L = (254, 238, 188)


class Cell:
    def __init__(self, w: int = 32, h: int = 32) -> None:
        self.image = Image.new("RGBA", (w, h), (0, 0, 0, 0))
        self.px = self.image.load()

    def dot(self, x: int, y: int, color) -> None:
        if 0 <= x < self.image.width and 0 <= y < self.image.height:
            self.px[x, y] = (*color, 255)

    def rect(self, x0: int, y0: int, x1: int, y1: int, color) -> None:
        for y in range(y0, y1 + 1):
            for x in range(x0, x1 + 1):
                self.dot(x, y, color)


def draw_book(scale: int = 1, variant: str = "front") -> Cell:
    """scale=1 — предмет на полу (16x21), scale=2 — уменьшенный вариант для рук."""
    c = Cell()
    if scale == 1:
        x0, y0, x1, y1 = 8, 6, 23, 26
    else:
        x0, y0, x1, y1 = 10, 7, 21, 25

    # контур
    c.rect(x0, y0, x1, y1, EDGE)
    # скругление углов
    for px, py in ((x0, y0), (x1, y0), (x0, y1), (x1, y1)):
        c.dot(px, py, (0, 0, 0))
        c.image.putpixel((px, py), (0, 0, 0, 0))
    c.px = c.image.load()

    # корешок
    c.rect(x0 + 1, y0 + 1, x0 + 1, y1 - 1, SPINE_D)
    c.rect(x0 + 2, y0 + 1, x0 + 2, y1 - 1, SPINE)
    c.rect(x0 + 2, y0 + 1, x0 + 2, y0 + 2, COVER_L)

    # обложка
    coverL = x0 + 3
    coverR = x1 - 3
    c.rect(coverL, y0 + 1, coverR, y1 - 1, COVER)
    c.rect(coverL, y0 + 1, coverR, y0 + 1, COVER_L)
    c.rect(coverL, y0 + 2, coverL, y1 - 2, COVER_L)
    c.rect(coverL + 1, y1 - 2, coverR, y1 - 2, COVER_D)
    c.rect(coverR, y0 + 2, coverR, y1 - 1, COVER_D)

    # тиснёная рамка обложки
    c.rect(coverL + 1, y0 + 3, coverR - 1, y0 + 3, COVER_D)
    c.rect(coverL + 1, y0 + 3, coverL + 1, y1 - 3, COVER_D)
    c.rect(coverL + 1, y1 - 3, coverR - 1, y1 - 3, COVER_D)
    c.rect(coverR - 1, y0 + 3, coverR - 1, y1 - 3, COVER_D)


    # блок страниц справа
    c.rect(x1 - 2, y0 + 1, x1 - 1, y1 - 1, PAGE)
    c.rect(x1 - 2, y0 + 1, x1 - 2, y1 - 2, PAGE_L)
    c.rect(x1 - 1, y0 + 2, x1 - 1, y1 - 2, PAGE_D)
    # золотой обрез — тонкая полоса
    c.rect(x1 - 1, y0 + 1, x1 - 1, y1 - 2, GOLD)
    c.dot(x1 - 1, y0 + 1, GOLD_L)

    if variant == "back":
        c.rect(coverL + 2, y0 + 5, coverR - 2, y0 + 5, COVER_L)
        c.rect(x0 + 2, y1 - 1, x1 - 1, y1 - 1, SHADOW)
        return c
    if variant == "profile":
        # вид сбоку: узкий корешок и блок страниц
        c.image = Image.new("RGBA", (32, 32), (0, 0, 0, 0))
        c.px = c.image.load()
        px0, py0, px1, py1 = (x0 + 5, y0, x0 + 12, y1) if scale == 1 else (x0 + 4, y0, x0 + 10, y1)
        c.rect(px0, py0, px1, py1, EDGE)
        c.rect(px0 + 1, py0 + 1, px0 + 1, py1 - 1, SPINE_D)
        c.rect(px0 + 2, py0 + 1, px1 - 2, py1 - 1, COVER)
        c.rect(px0 + 2, py0 + 1, px0 + 2, py1 - 1, COVER_L)
        c.rect(px1 - 1, py0 + 1, px1 - 1, py1 - 1, PAGE_L)
        c.rect(px1 - 2, py0 + 2, px1 - 2, py1 - 2, PAGE)
        c.rect(px0 + 1, py1 - 1, px1 - 1, py1 - 1, SHADOW)
        return c

    # крест на обложке
    cx = (coverL + coverR) // 2
    top = y0 + 4
    bottom = y1 - 4
    arm = y0 + 9
    c.rect(cx - 1, top, cx + 1, bottom, GOLD)
    c.rect(cx + 1, top, cx + 1, bottom, GOLD_D)
    c.rect(cx - 1, top, cx - 1, top + 1, GOLD_L)
    c.rect(cx - 3, arm, cx + 3, arm + 1, GOLD)
    c.rect(cx - 3, arm + 1, cx + 3, arm + 1, GOLD_D)
    c.rect(cx - 3, arm, cx - 2, arm, GOLD_L)

    # нижняя тень
    c.rect(x0 + 2, y1 - 1, x1 - 1, y1 - 1, SHADOW)
    return c


def draw_book_inhand(mirror: bool = False) -> Cell:
    """Спрайт в руке: холст 64x64, книга ниже центра (на уровне кисти), 4 направления."""
    cell = Cell(64, 64)
    small = draw_book(2)
    front = small.image
    back = draw_book(2, "back").image
    profile = draw_book(2, "profile").image
    s, n, e, w = front, back, profile, profile

    offsets = [(9, 4), (41, 4), (9, 36), (41, 36)]
    for img, (ox, oy) in zip((s, n, e, w), offsets):
        cell.image.alpha_composite(img, (ox, oy))
    if mirror:
        cell.image = cell.image.transpose(Image.FLIP_LEFT_RIGHT)
    return cell

def write(rsi: str, states: dict[str, list[Cell]], preview: bool = False) -> None:
    folder = ROOT / "Resources" / "Textures" / "_UU" / (rsi + ".rsi")
    folder.mkdir(parents=True, exist_ok=True)

    meta_states = []
    for name, cells in states.items():
        if len(cells) == 1:
            cells[0].image.save(folder / f"{name}.png")
            meta_states.append({"name": name, "directions": 1})
        else:
            merged = Image.new("RGBA", (32 * len(cells), 32), (0, 0, 0, 0))
            for i, cell in enumerate(cells):
                merged.paste(cell.image, (32 * i, 0))
            merged.save(folder / f"{name}.png")
            meta_states.append({"name": name, "directions": len(cells)})

    meta = {
        "version": 1,
        "license": "CC-BY-SA-3.0",
        "copyright": "Drawn for Unknown Union (UU)",
        "size": {"x": 32, "y": 32},
        "states": meta_states,
    }
    (folder / "meta.json").write_text(json.dumps(meta, ensure_ascii=False, indent=2), encoding="utf-8")

    if preview:
        out = ROOT / "sprites_preview"
        out.mkdir(exist_ok=True)
        for name, cells in states.items():
            strip = Image.new("RGBA", (32 * len(cells), 32), (74, 74, 82, 255))
            for i, cell in enumerate(cells):
                strip.alpha_composite(cell.image, (32 * i, 0))
            strip.resize((strip.width * 6, strip.height * 6), Image.NEAREST).save(out / f"{rsi}_{name}_6x.png")

    print(f"written {rsi}.rsi: {', '.join(states)}")


def main() -> None:
    preview = "--preview" in sys.argv
    write("book_of_cross", {
        "icon": [draw_book(1)],
    }, preview=preview)

    for name, mirror in (("inhand-left", False), ("inhand-right", True)):
        folder = ROOT / "Resources" / "Textures" / "_UU" / "book_of_cross.rsi"
        img = draw_book_inhand(mirror).image
        img.save(folder / f"{name}.png")
        if preview:
            out = ROOT / "sprites_preview"
            bg = Image.new("RGBA", (64, 64), (74, 74, 82, 255))
            bg.alpha_composite(img)
            bg.resize((384, 384), Image.NEAREST).save(out / f"book_of_cross_{name}_6x.png")
        print(f"written inhand {name} (64x64)")


if __name__ == "__main__":
    main()
