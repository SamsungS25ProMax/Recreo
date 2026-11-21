"""Recreo v1.8 pixel UI kit (direction H "Piksel", chosen by the developer on 14 Nov 2026).

Draws every UI sprite as pixel art at a small "art" size, then scales it up 6x with nearest-neighbour, so one art
pixel is 6 x 6 texture pixels (the same 6-unit step as the Figma mockup). Writes PNGs to Assets/_Project/Art/UI/.
Run:  python ArtSource/UI/make_pixel_ui.py   (needs Pillow)

The 9-slice borders printed at the end must match the table in Assets/_Project/Editor/UiKitTool.cs.
"""
import math
import os
import random

from PIL import Image, ImageDraw

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
OUT = os.path.join(ROOT, "Assets", "_Project", "Art", "UI")
S = 6  # texture pixels per art pixel

INK = (26, 20, 38, 255)          # #1A1426, H's outline colour
SHADOW = (26, 20, 38, 115)       # the same ink at 45 %
WHITE = (255, 255, 255, 255)


def save(img, name, borders=None):
    big = img.resize((img.width * S, img.height * S), Image.NEAREST)
    big.save(os.path.join(OUT, name + ".png"))
    if borders:
        print(f"{name}: {big.width}x{big.height} borders L,B,R,T = {[b * S for b in borders]}")
    else:
        print(f"{name}: {big.width}x{big.height}")


def notched(w, h):
    """The cells of a w x h rectangle with its four corner cells cut off (one-step pixel corners)."""
    corners = {(0, 0), (w - 1, 0), (0, h - 1), (w - 1, h - 1)}
    return {(x, y) for x in range(w) for y in range(h) if (x, y) not in corners}


def box(body, light, dark, w=12, h=12):
    """Pixel box: ink border with stepped corners, a lit top row, a shaded bottom row, a hard shadow below."""
    img = Image.new("RGBA", (w, h + 1), (0, 0, 0, 0))
    px = img.load()
    for (x, y) in notched(w, h):  # shadow: the same shape one art pixel lower
        px[x, y + 1] = SHADOW
    for (x, y) in notched(w, h):
        edge = x in (0, w - 1) or y in (0, h - 1)
        px[x, y] = INK if edge else body
    for x in range(1, w - 1):
        px[x, 1] = light
        px[x, h - 2] = dark
    return img


def disc_cells(size, r):
    c = (size - 1) / 2
    return {(x, y) for x in range(size) for y in range(size) if math.hypot(x - c, y - c) <= r}


def circle(body, light, dark, size=20):
    """Pixel disc with an ink rim, lit top and shaded bottom, and a hard shadow (for round buttons and tokens)."""
    cells = disc_cells(size, size / 2 - 0.4)
    img = Image.new("RGBA", (size, size + 1), (0, 0, 0, 0))
    px = img.load()
    for (x, y) in cells:
        px[x, y + 1] = SHADOW
    rim = {(x, y) for (x, y) in cells if any((x + dx, y + dy) not in cells for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)))}
    for (x, y) in cells:
        px[x, y] = INK if (x, y) in rim else body
    for (x, y) in cells - rim:
        if (x, y - 1) in rim:
            px[x, y] = light
        elif (x, y + 1) in rim:
            px[x, y] = dark
    return img


def ring(size=40, inner=13.5, outer=19.5):
    """A plain white pixel ring, drawn Filled/Radial by the game (skill ring, token timer, hold ring)."""
    img = Image.new("RGBA", (size, size), (0, 0, 0, 0))
    px = img.load()
    c = (size - 1) / 2
    for x in range(size):
        for y in range(size):
            if inner <= math.hypot(x - c, y - c) <= outer:
                px[x, y] = WHITE
    return img


HEART = ["011000110", "111101111", "111111111", "111111111", "011111110", "001111100", "000111000", "000010000"]


def heart(col, shine):
    img = Image.new("RGBA", (11, 10), (0, 0, 0, 0))
    px = img.load()
    on = lambda r, k: 0 <= r < 8 and 0 <= k < 9 and HEART[r][k] == "1"
    for r in range(-1, 9):
        for k in range(-1, 10):
            if on(r, k):
                px[k + 1, r + 1] = WHITE if (shine and r == 1 and k == 1) else col
            elif on(r - 1, k) or on(r + 1, k) or on(r, k - 1) or on(r, k + 1):
                px[k + 1, r + 1] = INK
    return img


def icon(draw_fn, size=16):
    """A white icon drawn without anti-aliasing at 16 x 16 (the game tints it, as it did the placeholders)."""
    img = Image.new("RGBA", (size, size), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    draw_fn(d)
    return img


W = WHITE
CLEAR = (0, 0, 0, 0)


def i_pause(d):
    d.rectangle([3, 2, 6, 13], fill=W); d.rectangle([9, 2, 12, 13], fill=W)


def i_play(d):
    d.polygon([(4, 2), (4, 13), (12, 8), (12, 7)], fill=W)


def i_cross(d):
    d.line([(3, 3), (12, 12)], fill=W, width=3); d.line([(12, 3), (3, 12)], fill=W, width=3)


def i_check(d):
    d.line([(2, 8), (6, 12)], fill=W, width=3); d.line([(6, 12), (13, 3)], fill=W, width=3)


def i_lock(d):
    d.rectangle([3, 7, 12, 14], fill=W); d.rectangle([5, 2, 10, 3], fill=W)
    d.rectangle([4, 3, 5, 7], fill=W); d.rectangle([10, 3, 11, 7], fill=W)
    d.rectangle([7, 9, 8, 12], fill=CLEAR)


def i_gear(d):
    d.ellipse([3, 3, 12, 12], fill=W)
    for box_ in ([6, 0, 9, 3], [6, 12, 9, 15], [0, 6, 3, 9], [12, 6, 15, 9], [2, 2, 3, 3], [12, 2, 13, 3], [2, 12, 3, 13], [12, 12, 13, 13]):
        d.rectangle(box_, fill=W)
    d.ellipse([5, 5, 10, 10], fill=CLEAR)


def i_book(d):
    d.polygon([(1, 3), (7, 2), (7, 13), (1, 14)], fill=W)
    d.polygon([(8, 2), (14, 3), (14, 14), (8, 13)], fill=W)
    for y in (5, 8, 11):
        d.line([(2, y), (5, y)], fill=CLEAR); d.line([(10, y), (13, y)], fill=CLEAR)


def i_trophy(d):
    d.rectangle([4, 1, 11, 6], fill=W); d.rectangle([5, 7, 10, 7], fill=W); d.rectangle([6, 8, 9, 8], fill=W)
    d.rectangle([1, 2, 3, 2], fill=W); d.rectangle([1, 3, 1, 4], fill=W); d.rectangle([2, 5, 3, 5], fill=W)
    d.rectangle([12, 2, 14, 2], fill=W); d.rectangle([14, 3, 14, 4], fill=W); d.rectangle([12, 5, 13, 5], fill=W)
    d.rectangle([7, 9, 8, 11], fill=W); d.rectangle([4, 12, 11, 14], fill=W)


def i_podium(d):
    d.rectangle([6, 3, 9, 14], fill=W); d.rectangle([1, 7, 4, 14], fill=W); d.rectangle([11, 9, 14, 14], fill=W)
    d.rectangle([7, 5, 8, 6], fill=CLEAR)


def i_snow(d):
    d.line([(7, 1), (7, 14)], fill=W, width=2)
    d.line([(2, 4), (13, 11)], fill=W, width=2); d.line([(2, 11), (13, 4)], fill=W, width=2)
    for (x, y) in ((5, 1), (9, 1), (5, 14), (9, 14)):
        d.point((x, y if y < 8 else y - 1), fill=W)


def i_star(d):
    pts = []
    for k in range(10):
        a = -math.pi / 2 + k * math.pi / 5
        r = 7.4 if k % 2 == 0 else 3.2
        pts.append((7.5 + r * math.cos(a), 8 + r * math.sin(a)))
    d.polygon(pts, fill=W)


def i_back(d):
    d.polygon([(1, 8), (7, 2), (7, 5), (14, 5), (14, 10), (7, 10), (7, 13)], fill=W)


def i_help(d):
    d.rectangle([4, 2, 11, 3], fill=W); d.rectangle([3, 3, 4, 5], fill=W); d.rectangle([11, 3, 12, 7], fill=W)
    d.rectangle([8, 7, 11, 8], fill=W); d.rectangle([7, 8, 8, 10], fill=W); d.rectangle([7, 12, 8, 14], fill=W)


def i_skip(d):
    d.polygon([(1, 3), (1, 12), (7, 8), (7, 7)], fill=W); d.polygon([(8, 3), (8, 12), (14, 8), (14, 7)], fill=W)


def i_clock(d):
    d.ellipse([1, 1, 14, 14], fill=W); d.ellipse([3, 3, 12, 12], fill=CLEAR)
    d.rectangle([7, 4, 8, 8], fill=W); d.rectangle([8, 8, 10, 9], fill=W)


def chalkboard():
    """The skill check card (the developer: chalkboard UI with a pixel frame): an ink edge, a two-tone wooden frame,
    a dark inner line and a board with chalk dust. 9-slice: borders 4 (5 at the bottom, with the shadow); tiled."""
    w = h = 16
    img = Image.new("RGBA", (w, h + 1), (0, 0, 0, 0))
    px = img.load()
    wood, wood_l, wood_d, line = (138, 90, 51, 255), (169, 117, 70, 255), (107, 68, 38, 255), (58, 38, 22, 255)
    board, dust1, dust2 = (47, 74, 58, 255), (59, 90, 71, 255), (69, 107, 85, 255)
    for (x, y) in notched(w, h):
        px[x, y + 1] = SHADOW
    rnd = random.Random(7)
    for (x, y) in notched(w, h):
        if x in (0, w - 1) or y in (0, h - 1):
            px[x, y] = INK
        elif x in (1, 2, w - 3, w - 2) or y in (1, 2, h - 3, h - 2):
            px[x, y] = wood_l if y in (1,) else wood_d if y in (h - 2,) else wood
        elif x in (3, w - 4) or y in (3, h - 4):
            px[x, y] = line
        else:
            v = rnd.random()
            px[x, y] = dust2 if v < 0.06 else dust1 if v < 0.18 else board
    return img


def cardboard():
    """The title plate (the developer: recycled cardboard for every title): kraft with fibres, an ink edge with stepped
    corners, dashed stitching, two pieces of tape on top. 9-slice: L 8, R 8, T 6, B 4; tiled (the dashes repeat every
    4 art pixels and the middle is 8 wide and 8 tall, so the pattern meets itself)."""
    w, h = 24, 18
    img = Image.new("RGBA", (w, h), (0, 0, 0, 0))
    px = img.load()
    kraft, fib_d, fib_l, stitch = (205, 167, 121, 255), (185, 143, 96, 255), (221, 187, 143, 255), (110, 86, 64, 255)
    top, bottom = 2, 16  # the plate's first and last row
    plate = {(x, y + top) for (x, y) in notched(w, bottom - top + 1)}
    for (x, y) in plate:
        px[x, y + 1] = SHADOW
    rnd = random.Random(3)
    for (x, y) in plate:
        if x in (0, w - 1) or y in (top, bottom):
            px[x, y] = INK
        else:
            v = rnd.random()
            px[x, y] = fib_d if v < 0.08 else fib_l if v < 0.16 else kraft
    for x in range(2, w - 2):  # stitching, 2 on 2 off
        if x % 4 < 2:
            px[x, top + 2] = stitch
            px[x, bottom - 2] = stitch
    for y in range(top + 2, bottom - 1):
        if y % 4 < 2:
            px[2, y] = stitch
            px[w - 3, y] = stitch
    tape = (239, 228, 196, 235)
    for (x0, x1) in ((1, 6), (w - 7, w - 2)):
        for y in range(0, 4):
            for x in range(x0 + (1 if y == 0 else 0), x1 + 1 - (1 if y == 3 else 0)):
                px[x, y] = tape
    return img


def main():
    os.makedirs(OUT, exist_ok=True)
    save(box((235, 235, 235, 255), WHITE, (160, 160, 160, 255)), "Px_Box", [3, 4, 3, 3])
    save(box((244, 235, 208, 255), (255, 249, 232, 255), (214, 199, 160, 255)), "Px_Card", [3, 4, 3, 3])
    save(circle((235, 235, 235, 255), WHITE, (160, 160, 160, 255)), "Px_Circle")
    save(ring(), "Px_Ring")
    save(heart((232, 65, 79, 255), True), "Px_HeartFull")
    save(heart((142, 134, 160, 255), False), "Px_HeartEmpty")
    save(chalkboard(), "Px_Chalkboard", [4, 5, 4, 4])
    save(cardboard(), "Px_Cardboard", [8, 4, 8, 6])
    for name, fn in (("Pause", i_pause), ("Play", i_play), ("Cross", i_cross), ("Check", i_check), ("Lock", i_lock),
                     ("Gear", i_gear), ("Book", i_book), ("Trophy", i_trophy), ("Podium", i_podium),
                     ("Snowflake", i_snow), ("Star", i_star), ("Back", i_back), ("Help", i_help), ("Skip", i_skip),
                     ("Clock", i_clock)):
        save(icon(fn), "Px_Icon" + name)


if __name__ == "__main__":
    main()
