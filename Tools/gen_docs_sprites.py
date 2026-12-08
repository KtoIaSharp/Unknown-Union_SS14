"""Спрайты документов UU: паспорт, удостоверение, сканер, печать, консоль, машинка.

Стиль — как у предметов SS14: светлое тело, тёмный контур, 2-3 оттенка на деталь,
предмет занимает 55-70% тайла 32x32.
"""
from __future__ import annotations

import json
import sys
from pathlib import Path

from PIL import Image

ROOT = Path.cwd()

OUT = (43, 45, 54)
OUT2 = (24, 25, 30)
STEEL_D = (86, 95, 110)
STEEL = (124, 134, 150)
STEEL_L = (166, 176, 190)
CREAM_D = (200, 192, 170)
CREAM = (231, 226, 208)
PAPER_D = (176, 182, 196)
PAPER = (219, 224, 233)
WHITE = (245, 247, 250)
NAVY = (58, 66, 96)
NAVY_L = (88, 98, 134)
PURPLE = (138, 108, 240)
PURPLE_D = (96, 72, 180)
GOLD = (214, 178, 92)
GOLD_D = (160, 128, 60)
SCREEN = (40, 66, 88)
SCREEN_L = (112, 204, 228)
GREEN = (108, 208, 128)
AMBER = (232, 176, 88)
RED = (206, 96, 96)
WOOD = (150, 106, 64)
WOOD_L = (188, 140, 90)


class Cell:
    def __init__(self) -> None:
        self.image = Image.new("RGBA", (32, 32), (0, 0, 0, 0))
        self.px = self.image.load()

    def dot(self, x: int, y: int, color) -> None:
        if 0 <= x < 32 and 0 <= y < 32:
            self.px[x, y] = (*color, 255)

    def rect(self, x0: int, y0: int, x1: int, y1: int, color) -> None:
        for y in range(y0, y1 + 1):
            for x in range(x0, x1 + 1):
                self.dot(x, y, color)

    def frame(self, x0: int, y0: int, x1: int, y1: int, color) -> None:
        for x in range(x0, x1 + 1):
            self.dot(x, y0, color)
            self.dot(x, y1, color)
        for y in range(y0, y1 + 1):
            self.dot(x0, y, color)
            self.dot(x1, y, color)


# --- паспорт -----------------------------------------------------------------

def passport_icon() -> Cell:
    c = Cell()
    # корешок и кромка страниц
    c.rect(8, 6, 23, 26, OUT)
    c.rect(9, 7, 22, 25, NAVY)
    c.rect(21, 7, 22, 25, CREAM_D)
    c.rect(22, 8, 22, 24, CREAM)
    # блик по верхней кромке обложки
    c.rect(9, 7, 20, 7, NAVY_L)
    # брендовая полоса
    c.rect(10, 10, 20, 11, PURPLE)
    # герб
    c.frame(13, 14, 18, 19, GOLD)
    c.rect(15, 16, 16, 17, GOLD)
    # строки
    for y in (22, 24):
        c.rect(11, y, 20, y, PAPER_D)
    return c


def passport_inhand() -> Cell:
    c = Cell()
    c.rect(11, 6, 20, 26, OUT)
    c.rect(12, 7, 19, 25, NAVY)
    c.rect(12, 7, 19, 7, NAVY_L)
    c.rect(19, 7, 20, 25, CREAM_D)
    c.rect(13, 9, 18, 10, PURPLE)
    c.frame(14, 13, 17, 17, GOLD)
    for y in (21, 23):
        c.rect(13, y, 18, y, PAPER_D)
    return c


# --- удостоверение -----------------------------------------------------------

def work_id_icon() -> Cell:
    c = Cell()
    c.rect(5, 8, 26, 24, OUT)
    c.rect(6, 9, 25, 23, PAPER)
    c.rect(6, 9, 25, 9, WHITE)
    c.rect(7, 11, 24, 12, PURPLE)
    c.dot(7, 11, PURPLE_D)
    # фото
    c.frame(8, 14, 13, 21, PAPER_D)
    c.rect(9, 15, 12, 20, PAPER_D)
    c.rect(9, 15, 12, 17, (150, 158, 172))
    # строки
    for y in (14, 16, 18, 20):
        c.rect(15, y, 23, y, PAPER_D)
    c.rect(15, 22, 23, 22, PURPLE_D)
    return c


def work_id_inhand() -> Cell:
    c = Cell()
    c.rect(8, 10, 23, 22, OUT)
    c.rect(9, 11, 22, 21, PAPER)
    c.rect(10, 12, 21, 13, PURPLE)
    c.frame(11, 15, 14, 19, PAPER_D)
    for y in (15, 17, 19):
        c.rect(16, y, 20, y, PAPER_D)
    return c


# --- сканер должностей -------------------------------------------------------

def scanner_icon() -> Cell:
    c = Cell()
    # корпус с косой верхней гранью
    c.rect(6, 8, 23, 24, OUT)
    c.rect(7, 9, 22, 23, STEEL_D)
    c.rect(7, 9, 22, 9, STEEL)
    c.rect(7, 10, 7, 22, STEEL)
    # экран
    c.rect(9, 11, 17, 17, OUT2)
    c.rect(10, 12, 16, 16, SCREEN)
    c.rect(10, 12, 16, 12, SCREEN_L)
    c.rect(11, 14, 15, 14, (210, 228, 246))
    c.rect(11, 16, 13, 16, PURPLE)
    # кнопки
    c.rect(19, 11, 21, 13, GREEN)
    c.rect(19, 15, 21, 17, AMBER)
    # излучатель
    c.rect(9, 19, 21, 19, STEEL_L)
    c.rect(9, 21, 21, 21, OUT2)
    c.rect(10, 21, 20, 21, (120, 220, 150))
    c.rect(8, 22, 21, 23, STEEL)
    # рукоять
    c.rect(10, 24, 18, 25, OUT)
    c.rect(11, 24, 17, 24, STEEL_D)
    return c


def scanner_inhand() -> Cell:
    c = Cell()
    c.rect(9, 8, 22, 25, OUT)
    c.rect(10, 9, 21, 24, STEEL_D)
    c.rect(11, 11, 18, 17, SCREEN)
    c.rect(11, 11, 18, 11, SCREEN_L)
    c.rect(19, 12, 20, 14, GREEN)
    return c


# --- печать реестра ----------------------------------------------------------

def stamp_icon() -> Cell:
    c = Cell()
    # рукоять
    c.rect(12, 5, 19, 6, OUT)
    c.rect(13, 6, 18, 12, WOOD)
    c.rect(14, 6, 15, 11, WOOD_L)
    # корпус
    c.rect(9, 12, 22, 15, OUT)
    c.rect(10, 13, 21, 14, STEEL)
    # основание
    c.rect(8, 16, 23, 20, OUT)
    c.rect(9, 17, 22, 19, GOLD)
    c.rect(9, 17, 22, 17, GOLD_D)
    # оттиск
    c.rect(13, 22, 18, 23, PURPLE)
    c.rect(14, 23, 17, 24, PURPLE_D)
    return c


# --- консоль (4 направления) -------------------------------------------------

def console_south() -> Cell:
    c = Cell()
    # корпус
    c.rect(5, 5, 26, 21, OUT)
    c.rect(6, 6, 25, 20, STEEL)
    c.rect(6, 6, 25, 6, STEEL_L)
    c.rect(6, 20, 25, 20, STEEL_D)
    # экран
    c.rect(8, 8, 23, 17, OUT2)
    c.rect(9, 9, 22, 16, SCREEN)
    c.rect(9, 9, 22, 9, SCREEN_L)
    c.rect(11, 11, 20, 11, PURPLE)
    c.rect(11, 13, 17, 13, (200, 220, 240))
    c.rect(11, 15, 14, 15, PAPER_D)
    c.dot(20, 15, GREEN)
    # клавиатура
    c.rect(7, 18, 24, 19, STEEL_D)
    for x in range(8, 24, 3):
        c.dot(x, 18, STEEL_L)
    # подставка
    c.rect(4, 21, 27, 25, OUT)
    c.rect(5, 22, 26, 24, STEEL_D)
    c.rect(5, 22, 26, 22, STEEL)
    c.rect(6, 25, 25, 26, OUT)
    c.rect(7, 26, 24, 26, STEEL_D)
    return c


def console_north() -> Cell:
    c = Cell()
    c.rect(5, 5, 26, 21, OUT)
    c.rect(6, 6, 25, 20, STEEL_D)
    c.rect(6, 6, 25, 6, STEEL)
    for y in range(9, 19, 3):
        c.rect(9, y, 22, y, STEEL)
    c.rect(4, 21, 27, 25, OUT)
    c.rect(5, 22, 26, 24, STEEL_D)
    c.rect(14, 19, 17, 20, OUT2)
    return c


def console_side(mirror: bool) -> Cell:
    c = Cell()
    c.rect(9, 5, 22, 21, OUT)
    c.rect(10, 6, 21, 20, STEEL)
    c.rect(10, 6, 12, 20, STEEL_L)
    c.rect(18, 6, 21, 20, STEEL_D)
    c.rect(13, 9, 17, 16, SCREEN)
    c.rect(13, 9, 17, 9, SCREEN_L)
    c.rect(8, 21, 23, 25, OUT)
    c.rect(9, 22, 22, 24, STEEL_D)
    if mirror:
        c.image = c.image.transpose(Image.FLIP_LEFT_RIGHT)
        c.px = c.image.load()
    return c


# --- печатная машинка --------------------------------------------------------

def typewriter(state: str) -> Cell:
    c = Cell()
    # лист
    if state != "idle":
        c.rect(9, 2, 22, 11, OUT)
        c.rect(10, 3, 21, 10, CREAM)
        c.rect(10, 3, 21, 3, WHITE)
        if state == "printed":
            c.rect(12, 5, 19, 5, (70, 70, 82))
            c.rect(12, 6, 18, 6, (70, 70, 82))
            c.rect(12, 8, 19, 8, (70, 70, 82))
            c.rect(12, 9, 16, 9, (70, 70, 82))
    # корпус
    c.rect(4, 12, 27, 26, OUT)
    c.rect(5, 13, 26, 25, STEEL)
    c.rect(5, 13, 26, 13, STEEL_L)
    # валик
    c.rect(5, 16, 26, 18, OUT2)
    c.rect(6, 16, 25, 16, (158, 166, 180))
    # брендовая полоса
    c.rect(6, 20, 25, 20, PURPLE)
    # клавиатура
    c.rect(6, 22, 25, 25, OUT2)
    c.rect(7, 22, 24, 24, STEEL_D)
    for x in (8, 11, 14, 17, 20, 23):
        c.rect(x, 22, x + 1, 22, STEEL_L)
        c.rect(x, 24, x + 1, 24, STEEL_L)
    # боковые ручки
    c.rect(2, 16, 4, 18, OUT)
    c.rect(3, 17, 4, 17, STEEL)
    c.rect(27, 16, 29, 18, OUT)
    c.rect(27, 17, 28, 17, STEEL)
    return c


# --- запись RSI --------------------------------------------------------------

def write(rsi: str, states: dict[str, list[Cell]], directions: int = 4, preview: bool = False) -> None:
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
            strip = Image.new("RGBA", (32 * len(cells), 32), (60, 62, 70, 255))
            for i, cell in enumerate(cells):
                strip.alpha_composite(cell.image, (32 * i, 0))
            strip.resize((strip.width * 6, strip.height * 6), Image.NEAREST).save(out / f"{rsi}_{name}_6x.png")

    print(f"written {rsi}.rsi: {', '.join(states)}")


def main() -> None:
    preview = "--preview" in sys.argv

    write("passport", {
        "icon": [passport_icon()],
        "inhand-left": [passport_inhand()],
        "inhand-right": [passport_inhand()],
    }, preview=preview)

    write("work_id", {
        "icon": [work_id_icon()],
        "inhand-left": [work_id_inhand()],
        "inhand-right": [work_id_inhand()],
    }, preview=preview)

    write("position_scanner", {
        "icon": [scanner_icon()],
        "inhand-left": [scanner_inhand()],
        "inhand-right": [scanner_inhand()],
    }, preview=preview)

    write("registry_stamp", {
        "icon": [stamp_icon()],
        "inhand-left": [stamp_icon()],
        "inhand-right": [stamp_icon()],
    }, preview=preview)

    write("work_console", {
        "icon": [console_south(), console_north(), console_side(False), console_side(True)],
    }, preview=preview)

    write("typewriter", {
        "idle": [typewriter("idle")],
        "loaded": [typewriter("loaded")],
        "printed": [typewriter("printed")],
    }, preview=preview)


if __name__ == "__main__":
    main()
