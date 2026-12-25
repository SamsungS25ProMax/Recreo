"""Recreo v1.9 UI kit: direction V "Kotak Stensil" (recycled cardboard with stencil print), the developer's choice on
23 Nov 2026 (D72). It replaces the v1.8 pixel kit (D68), whose sprites and script are archived in
Archive/2026-11-23_pixel_ui_kit/.

Redraws the kit's sprites IN PLACE, under their old file names (Assets/_Project/Art/UI/Px_*.png), so every prefab and
scene that uses them picks up the new look without being rewired. "Px_" now just means "UI kit piece".
Px_Chalkboard is not touched: the developer kept the chalkboard skill check (23 Nov 2026).

Each sprite is drawn 4x larger and scaled down, so edges are smooth. One texture pixel = one UI unit (100 pixels per
unit, the canvases' reference), so the numbers below are the sizes seen on a 1920 x 1080 screen.

Boxes have a dashed "cut line" just inside the edge. Unity draws them as Tiled images: the corners stay put and the
middle (exactly one dash period, 20 units) repeats, so the dashes keep their length on any size of button.

Run:  python ArtSource/UI/make_cardboard_ui.py   (needs Pillow)
The 9-slice borders printed at the end must match the table in Assets/_Project/Editor/UiKitTool.cs (PixelUiImport).
"""
import math
import os

from PIL import Image, ImageDraw

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
OUT = os.path.join(ROOT, "Assets", "_Project", "Art", "UI")
SS = 4  # supersampling

# V's palette (the Figma mockup, 23 Nov 2026)
KRAFT = (223, 196, 151, 255)      # DFC497, cards and plates
EDGE = (78, 58, 38, 255)          # 4E3A26, the board's dark edge and lip
CUT = (126, 99, 68, 205)          # 7E6344 at 80 %, the dashed cut line on kraft
PAPER = (246, 235, 214, 255)      # F6EBD6, light paper: fact panel, hint banner, text input
RULE = (174, 143, 98, 255)        # AE8F62, the paper's edge
PAPER_CUT = (193, 164, 126, 170)  # C1A47E, the paper's cut line
GREY_BODY = (235, 235, 235, 255)  # tinted boxes: the game multiplies by the button's colour (see UiKitTool BoxBody)
GREY_EDGE = (70, 70, 70, 255)     # tinted: becomes a dark shade of the button's colour
GREY_CUT = (255, 255, 255, 120)   # tinted: becomes a light line of the button's colour
WHITE = (255, 255, 255, 255)

# Box geometry, in UI units
RADIUS = 8      # outer corner radius
STROKE = 3      # dark edge
LIP = 5         # the board's thickness, shown below it
INSET = 8       # cut line distance from the outer edge
CUT_W = 2       # cut line width
DASH, PERIOD = 12, 20
BORDER = 22     # 9-slice border (left, right, top); bottom = BORDER + LIP
MIDDLE = PERIOD # one dash period, so the tiled middle repeats seamlessly


def canvas(w, h):
    return Image.new("RGBA", (w * SS, h * SS), (0, 0, 0, 0))


def down(img):
    return img.resize((img.width // SS, img.height // SS), Image.LANCZOS)


def save(img, name, borders=None):
    img.save(os.path.join(OUT, name + ".png"))
    extra = f" borders L,B,R,T = {borders}" if borders else ""
    print(f"{name}: {img.width}x{img.height}{extra}")


def board(body, edge, cut, w, h):
    """A cardboard box w x h (lip included): a dark lip below, the body with a dark edge, a dashed cut line inside."""
    img = canvas(w, h)
    d = ImageDraw.Draw(img)
    bh = h - LIP  # the body's height
    s = SS
    d.rounded_rectangle([0, LIP * s, w * s - 1, h * s - 1], radius=RADIUS * s, fill=edge)            # lip
    d.rounded_rectangle([0, 0, w * s - 1, bh * s - 1], radius=RADIUS * s, fill=edge)                 # edge
    d.rounded_rectangle([STROKE * s, STROKE * s, (w - STROKE) * s - 1, (bh - STROKE) * s - 1],
                        radius=(RADIUS - STROKE) * s, fill=body)                                    # body
    # Dashed cut line on the straight parts only (a dashed corner would not tile); the phase follows the absolute
    # position, so the dashes in the corners meet the repeating middle.
    lo, hi = INSET, INSET + CUT_W
    for x in range(INSET + 4, w - INSET - 4):
        if x % PERIOD < DASH:
            d.rectangle([x * s, lo * s, (x + 1) * s - 1, hi * s - 1], fill=cut)
            d.rectangle([x * s, (bh - hi) * s, (x + 1) * s - 1, (bh - lo) * s - 1], fill=cut)
    for y in range(INSET + 4, bh - INSET - 4):
        if y % PERIOD < DASH:
            d.rectangle([lo * s, y * s, hi * s - 1, (y + 1) * s - 1], fill=cut)
            d.rectangle([(w - hi) * s, y * s, (w - lo) * s - 1, (y + 1) * s - 1], fill=cut)
    return down(img)


def disc(body, edge, size=96):
    """A round board (tinted: Freeze button, slider knobs, tokens): dark rim, lip below."""
    img = canvas(size, size + LIP)
    d = ImageDraw.Draw(img)
    s = SS
    d.ellipse([0, LIP * s, size * s - 1, (size + LIP) * s - 1], fill=edge)
    d.ellipse([0, 0, size * s - 1, size * s - 1], fill=edge)
    d.ellipse([STROKE * s, STROKE * s, (size - STROKE) * s - 1, (size - STROKE) * s - 1], fill=body)
    return down(img)


def ring(size=240, inner=81, outer=117):
    """A plain white ring, drawn Filled/Radial by the game (skill ring, token timer, hold ring)."""
    img = canvas(size, size)
    d = ImageDraw.Draw(img)
    s = SS
    c = size * s / 2
    d.ellipse([c - outer * s, c - outer * s, c + outer * s, c + outer * s], fill=WHITE)
    d.ellipse([c - inner * s, c - inner * s, c + inner * s, c + inner * s], fill=(0, 0, 0, 0))
    return down(img)


def heart_points(w, h, pad):
    pts = []
    for k in range(200):
        t = k / 200 * 2 * math.pi
        x = 16 * math.sin(t) ** 3
        y = 13 * math.cos(t) - 5 * math.cos(2 * t) - 2 * math.cos(3 * t) - math.cos(4 * t)
        pts.append((x, -y))
    xs = [p[0] for p in pts]; ys = [p[1] for p in pts]
    sx = (w - 2 * pad) / (max(xs) - min(xs)); sy = (h - 2 * pad) / (max(ys) - min(ys))
    return [((p[0] - min(xs)) * sx + pad, (p[1] - min(ys)) * sy + pad) for p in pts]


def heart(fill, edge, w=72, h=66):
    """A life (Challenge): a filled heart with a dark edge; the empty one is a hollow kraft heart."""
    img = canvas(w, h)
    d = ImageDraw.Draw(img)
    s = SS
    outer = [(x * s, y * s) for (x, y) in heart_points(w, h, 2)]
    inner = [(x * s, y * s) for (x, y) in heart_points(w, h, 2 + STROKE + 1)]
    d.polygon(outer, fill=edge)
    d.polygon(inner, fill=fill)
    return down(img)


# --- Line icons (white; the game tints them), 96 x 96, drawn on a 24-unit grid like the Figma mockup -------------
ICON = 96
U = ICON * SS / 24.0  # one grid unit in supersampled pixels
W8 = int(2.4 * U)     # stroke width


def P(x, y):
    return (x * U, y * U)


def line(d, pts, w=W8):
    pts = [P(*p) for p in pts]
    d.line(pts, fill=WHITE, width=w, joint="curve")
    for (x, y) in (pts[0], pts[-1]):
        d.ellipse([x - w / 2, y - w / 2, x + w / 2, y + w / 2], fill=WHITE)


def arc(d, cx, cy, r, a0, a1, w=W8):
    d.arc([(cx - r) * U, (cy - r) * U, (cx + r) * U, (cy + r) * U], a0, a1, fill=WHITE, width=w)


def ring_icon(d, cx, cy, r, w=W8):
    d.ellipse([(cx - r) * U, (cy - r) * U, (cx + r) * U, (cy + r) * U], outline=WHITE, width=w)


def i_pause(d): line(d, [(9, 5), (9, 19)]); line(d, [(15, 5), (15, 19)])
def i_play(d): d.polygon([P(8, 5), P(19, 12), P(8, 19)], fill=WHITE)
def i_cross(d): line(d, [(6, 6), (18, 18)]); line(d, [(18, 6), (6, 18)])
def i_check(d): line(d, [(5, 12.5), (9.5, 17), (19, 7)])
def i_back(d): line(d, [(15, 5), (8, 12), (15, 19)])
def i_skip(d): d.polygon([P(4, 6), P(11, 12), P(4, 18)], fill=WHITE); d.polygon([P(12, 6), P(19, 12), P(12, 18)], fill=WHITE); line(d, [(20.5, 6), (20.5, 18)])
def i_podium(d): line(d, [(5, 20), (5, 13)]); line(d, [(12, 20), (12, 4)]); line(d, [(19, 20), (19, 9)])


def i_lock(d):
    d.rounded_rectangle([5 * U, 11 * U, 19 * U, 21 * U], radius=2 * U, outline=WHITE, width=W8)
    arc(d, 12, 8, 4, 180, 360); line(d, [(8, 8), (8, 11)]); line(d, [(16, 8), (16, 11)])


def i_gear(d):
    ring_icon(d, 12, 12, 3.4)
    for k in range(8):
        a = k * math.pi / 4
        line(d, [(12 + 6.2 * math.cos(a), 12 + 6.2 * math.sin(a)), (12 + 9.3 * math.cos(a), 12 + 9.3 * math.sin(a))])
    ring_icon(d, 12, 12, 7.2, int(W8 * 0.8))


def i_book(d):
    line(d, [(4, 5.5), (4, 20.5)]); line(d, [(20, 3), (20, 18)])
    d.line([P(6.5, 3), P(20, 3)], fill=WHITE, width=W8); d.line([P(6.5, 18), P(20, 18)], fill=WHITE, width=W8)
    arc(d, 6.5, 5.5, 2.5, 180, 270); arc(d, 6.5, 20.5, 2.5, 90, 270)
    line(d, [(6.5, 23), (20, 23)])
    # A bookmark line down the pages at the bottom right (the developer, 2 Dec 2026, from a red line drawn on a
    # screenshot: "edit the recycling guide icon to have a "book line" ... make it black"; the icon is tinted ink in Unity;
    # then "can push it more to the right?" and "Make it almost in line with the book cover": x 17 → 19.5, half a unit
    # inside the cover's right side (x 20), so it reads as the pages' edge with a small step).
    line(d, [(19.5, 18), (19.5, 23)])


def i_trophy(d):
    """The Figma mockup's trophy (23 Nov 2026, the developer: "The achievement logo doesn't look the same as the one in
    figma"): a wide cup with a round bottom, a loop handle on each side, a stem that flares into the base, a base line.
    Drawn with Figma's stroke (2 of 24 units), a little thinner than the other icons, because it has more lines."""
    w = int(2.0 * U)
    line(d, [(6, 2), (18, 2)], w)                                    # the cup's rim
    line(d, [(6, 2), (6, 9)], w); line(d, [(18, 2), (18, 9)], w)     # its sides
    arc(d, 12, 9, 6, 0, 180, w)                                      # its round bottom
    line(d, [(6, 9), (4.5, 9)], w); arc(d, 4.5, 6.5, 2.5, 90, 270, w); line(d, [(4.5, 4), (6, 4)], w)        # left handle
    line(d, [(18, 9), (19.5, 9)], w); arc(d, 19.5, 6.5, 2.5, 270, 90, w); line(d, [(19.5, 4), (18, 4)], w)   # right handle
    line(d, [(10, 14.7), (10, 17), (9.4, 17.9), (8.2, 18.8), (7.4, 20.2), (7, 22)], w)                     # stem, left
    line(d, [(14, 14.7), (14, 17), (14.6, 17.9), (15.8, 18.8), (16.6, 20.2), (17, 22)], w)                 # stem, right
    line(d, [(4, 22), (20, 22)], w)                                  # the base


def i_snow(d):
    line(d, [(12, 2.5), (12, 21.5)]); line(d, [(3.8, 7.2), (20.2, 16.8)]); line(d, [(3.8, 16.8), (20.2, 7.2)])
    line(d, [(9.5, 4.5), (12, 6.5), (14.5, 4.5)]); line(d, [(9.5, 19.5), (12, 17.5), (14.5, 19.5)])


def i_star(d):
    pts = []
    for k in range(10):
        a = -math.pi / 2 + k * math.pi / 5
        r = 9.6 if k % 2 == 0 else 4.2
        pts.append(P(12 + r * math.cos(a), 12.8 + r * math.sin(a)))
    d.polygon(pts, fill=WHITE)


def i_help(d):
    ring_icon(d, 12, 12, 9)
    arc(d, 12, 9.5, 2.6, 180, 360); line(d, [(14.6, 9.5), (14, 11), (12, 12.4), (12, 13.8)])
    d.ellipse([10.6 * U, 16.2 * U, 13.4 * U, 19 * U], fill=WHITE)


def i_clock(d):
    ring_icon(d, 12, 12, 9); line(d, [(12, 7), (12, 12), (15.5, 14)])


def icon(fn):
    img = canvas(ICON, ICON)
    fn(ImageDraw.Draw(img))
    return down(img)


def main():
    os.makedirs(OUT, exist_ok=True)
    w = BORDER + MIDDLE + BORDER
    h = BORDER + MIDDLE + BORDER + LIP
    borders = [BORDER, BORDER + LIP, BORDER, BORDER]  # L, B, R, T (Unity's order)
    save(board(GREY_BODY, GREY_EDGE, GREY_CUT, w, h), "Px_Box", borders)     # tinted buttons and boxes
    save(board(KRAFT, EDGE, CUT, w, h), "Px_Card", borders)                  # cards, rows, panels
    save(board(KRAFT, EDGE, CUT, w, h), "Px_Cardboard", borders)             # title plates
    save(board(PAPER, RULE, PAPER_CUT, w, h), "Px_Paper", borders)          # light panels (kraft can only be tinted darker)
    save(disc(GREY_BODY, GREY_EDGE), "Px_Circle")
    save(ring(), "Px_Ring")
    save(heart((178, 59, 42, 255), (122, 37, 24, 255)), "Px_HeartFull")      # B23B2A with 7A2518
    save(heart((214, 190, 150, 255), (126, 99, 68, 255)), "Px_HeartEmpty")   # hollow kraft
    for name, fn in (("Pause", i_pause), ("Play", i_play), ("Cross", i_cross), ("Check", i_check), ("Lock", i_lock),
                     ("Gear", i_gear), ("Book", i_book), ("Trophy", i_trophy), ("Podium", i_podium),
                     ("Snowflake", i_snow), ("Star", i_star), ("Back", i_back), ("Help", i_help), ("Skip", i_skip),
                     ("Clock", i_clock)):
        save(icon(fn), "Px_Icon" + name)


if __name__ == "__main__":
    main()
