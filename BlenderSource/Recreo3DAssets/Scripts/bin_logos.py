"""The four bin logos (bins v3, 10 Nov 2026; pictures version 2 the same day, the first set is in
Archive/2026-11-10_logos_v1/), drawn from flat shapes: no words, bold and chunky so they read at the game's small bin
size. PAPER: two sheets; PLASTIC_METAL: a ribbed water bottle and a drink can; GLASS: a long-necked bottle and a jar,
with shine streaks; GENERAL: a tied rubbish bag and an apple core. The three recyclable bins also carry the recycling
arrows above the picture.

Each logo is a list of convex shapes in a unit square (x right, y up), each with a colour key: 'ink' (the bin's dark
tone), 'light' (off-white) or 'bg' (the label panel's own colour). Two uses:
- draw(name, bg, path): the logo as a 512 x 512 PNG on the panel's colour (the game bins: an image on the label, so it
  can be swapped for another PNG without Blender);
- LOGOS[name]: the same shapes for building the logo as geometry (the bins inside the main menu's diorama, which is
  coloured without image textures).
Run inside Blender (it uses Blender's numpy and image saving)."""
import math

INK = {'PAPER': '#1c5a92', 'PLASTIC_METAL': '#9a4a0c', 'GLASS': '#5e4127', 'GENERAL': '#3f444a'}
LIGHT = '#f6f4ee'


def rect(x0, y0, x1, y1):
    return [(x0, y0), (x1, y0), (x1, y1), (x0, y1)]


def ellipse(cx, cy, rx, ry, n=36):
    return [(cx + math.cos(k / n * math.tau) * rx, cy + math.sin(k / n * math.tau) * ry) for k in range(n)]


def turned(pts, deg, cx, cy):
    c, s = math.cos(math.radians(deg)), math.sin(math.radians(deg))
    return [(cx + (x - cx) * c - (y - cy) * s, cy + (x - cx) * s + (y - cy) * c) for x, y in pts]


def arrows(cx, cy, R, thick=0.3):
    """The recycling symbol: three thick arrows chasing clockwise round a triangle (version 2, 10 Nov 2026: bigger and
    closer together than the first, which read as three loose darts). Each arrow runs along one side and stops short
    of the next arrow, so the three stay separate shapes."""
    V = [(cx + R * math.cos(math.radians(a)), cy + R * math.sin(math.radians(a))) for a in (90, 330, 210)]
    w = R * thick
    out = []
    for k in range(3):
        (ax, ay), (bx, by) = V[k], V[(k + 1) % 3]
        ln = math.hypot(bx - ax, by - ay)
        dx, dy = (bx - ax) / ln, (by - ay) / ln
        nx, ny = -dy, dx
        if nx * (cx - ax) + ny * (cy - ay) < 0:
            nx, ny = -nx, -ny
        P = lambda t, u: (ax + dx * R * t + nx * w * u, ay + dy * R * t + ny * w * u)
        out.append([P(0.34, 0), P(1.0, 0), P(1.0, 1), P(0.34 + 0.58 * thick, 1)])
        out.append([P(1.0, -0.55), P(1.42, 0.5), P(1.0, 1.55)])
    return out


def _paper():
    s = []
    back = turned(rect(0.24, 0.1, 0.58, 0.56), 12, 0.41, 0.33)
    s.append((back, 'ink'))
    s.append((turned(rect(0.265, 0.125, 0.555, 0.535), 12, 0.41, 0.33), 'bg'))
    s.append((rect(0.38, 0.05, 0.76, 0.55), 'ink'))
    s.append((rect(0.405, 0.075, 0.735, 0.525), 'light'))
    s.append(([(0.64, 0.55), (0.76, 0.43), (0.76, 0.55)], 'bg'))             # the folded corner: cut off, then the fold
    s.append(([(0.64, 0.55), (0.64, 0.43), (0.76, 0.43)], 'ink'))
    for y in (0.36, 0.27, 0.18):
        s.append((rect(0.45, y, 0.69, y + 0.04), 'ink'))
    s.append((rect(0.45, 0.45, 0.6, 0.49), 'ink'))
    return s


def _bottle(x, y0, w, h, neck=0.38, cap=True):
    """A bottle standing at x (its middle), y0 (its base), body width w, total height h."""
    hw = w / 2
    body_top = y0 + h * 0.56
    neck_y = y0 + h * 0.76
    nw = w * neck / 2
    s = [(rect(x - hw, y0 + 0.02, x + hw, body_top), 'ink'),
         (ellipse(x, y0 + 0.03, hw, 0.03, 20), 'ink'),
         ([(x - hw, body_top), (x + hw, body_top), (x + nw, neck_y), (x - nw, neck_y)], 'ink'),
         (rect(x - nw, neck_y, x + nw, y0 + h * 0.93), 'ink')]
    if cap:
        s.append((rect(x - nw * 1.35, y0 + h * 0.9, x + nw * 1.35, y0 + h), 'ink'))
    s.append((rect(x - hw + 0.02, y0 + h * 0.2, x + hw - 0.02, y0 + h * 0.4), 'light'))     # the label band
    return s


# Version 2 of the pictures (10 Nov 2026). The developer: "The bin logo should be easy for player to recognize." In
# version 1 the Plastic & Metal and the Glass logos were both "a dark bottle with a white label beside a round
# container" and could not be told apart at the bin's size in the game. Now each logo has its own silhouette:
#   PLASTIC_METAL: a fat ribbed water bottle with a wide screw cap + a drink can with an oval top and a ring pull;
#   GLASS: a slim long-necked bottle + a jar with a lid, both with white shine streaks (the usual sign for glass);
#   GENERAL: a tied rubbish bag + an apple core (food waste), and no recycling arrows.
# Glass shows a bottle and a jar, not a drinking glass: drinking glasses are not collected with bottles and jars.
# These three are drawn straight in their final place (pictures below y 0.66, the arrows above).

def _plastic_metal():
    s = []
    x, hw = 0.26, 0.15                                                       # the water bottle: its middle, half width
    s.append((rect(x - hw, 0.06, x + hw, 0.40), 'ink'))
    s.append((ellipse(x, 0.065, hw, 0.04, 24), 'ink'))                       # rounded base
    s.append(([(x - hw, 0.40), (x + hw, 0.40), (x + 0.06, 0.52), (x - 0.06, 0.52)], 'ink'))   # shoulders
    s.append((rect(x - 0.06, 0.52, x + 0.06, 0.56), 'ink'))                  # short neck
    s.append((rect(x - 0.085, 0.555, x + 0.085, 0.645), 'ink'))              # wide screw cap
    for cxr in (-0.045, 0.0, 0.045):                                         # the cap's ridges
        s.append((rect(x + cxr - 0.007, 0.57, x + cxr + 0.007, 0.63), 'bg'))
    s.append((rect(x - hw + 0.02, 0.27, x + hw - 0.02, 0.37), 'light'))      # the label band
    for y in (0.10, 0.155, 0.21):                                            # the ribs of a water bottle
        s.append((rect(x - hw, y, x + hw, y + 0.016), 'bg'))
    x0, x1, y0, y1 = 0.56, 0.90, 0.07, 0.52                                  # the drink can
    cxn, hwn = (x0 + x1) / 2, (x1 - x0) / 2
    s.append((rect(x0, y0 + 0.03, x1, y1 - 0.03), 'ink'))
    s.append(([(x0, y0 + 0.03), (x1, y0 + 0.03), (x1 - 0.03, y0), (x0 + 0.03, y0)], 'ink'))   # tapered base
    s.append(([(x0, y1 - 0.03), (x1, y1 - 0.03), (x1 - 0.025, y1), (x0 + 0.025, y1)], 'ink'))  # tapered top
    s.append((ellipse(cxn, y1, hwn - 0.025, 0.04, 28), 'ink'))               # the top's rim
    s.append((ellipse(cxn, y1 + 0.004, hwn - 0.05, 0.027, 28), 'light'))     # the lid
    s.append((ellipse(cxn + 0.015, y1 + 0.002, 0.05, 0.016, 16), 'ink'))     # the ring pull
    s.append((ellipse(cxn + 0.015, y1 + 0.002, 0.026, 0.007, 12), 'light'))
    s.append((rect(x0 + 0.045, 0.14, x0 + 0.085, 0.42), 'light'))            # a shine down the metal
    return s


def _glass():
    s = []
    x, hw = 0.26, 0.105                                                      # the bottle: slim, with a long neck
    s.append((rect(x - hw, 0.06, x + hw, 0.33), 'ink'))
    s.append((ellipse(x, 0.065, hw, 0.035, 24), 'ink'))
    s.append(([(x - hw, 0.33), (x + hw, 0.33), (x + 0.04, 0.45), (x - 0.04, 0.45)], 'ink'))   # shoulders
    s.append((rect(x - 0.04, 0.45, x + 0.04, 0.62), 'ink'))                  # long neck
    s.append((rect(x - 0.056, 0.595, x + 0.056, 0.645), 'ink'))              # lip
    s.append((rect(x - hw + 0.03, 0.11, x - hw + 0.062, 0.31), 'light'))     # shine streaks
    s.append((rect(x - hw + 0.08, 0.20, x - hw + 0.098, 0.31), 'light'))
    x0, x1 = 0.50, 0.90                                                      # the jar
    s.append((rect(x0, 0.08, x1, 0.37), 'ink'))
    s.append((ellipse((x0 + x1) / 2, 0.085, (x1 - x0) / 2, 0.04, 28), 'ink'))
    s.append(([(x0, 0.37), (x1, 0.37), (x1 - 0.05, 0.43), (x0 + 0.05, 0.43)], 'ink'))         # shoulders
    s.append((rect(x0 + 0.03, 0.445, x1 - 0.03, 0.55), 'ink'))               # the lid, a gap below it
    s.append((rect(x0 + 0.03, 0.485, x1 - 0.03, 0.502), 'bg'))               # the lid's groove
    s.append((rect(x0 + 0.045, 0.13, x0 + 0.085, 0.34), 'light'))            # shine streaks
    s.append((rect(x0 + 0.105, 0.22, x0 + 0.127, 0.34), 'light'))
    return s


def _general():
    x = 0.81                                                                 # the apple core, drawn first: its bites
    s = [(ellipse(x, 0.27, 0.15, 0.20, 36), 'ink'),                           # are cut with the label's colour, and
         (ellipse(x - 0.158, 0.27, 0.105, 0.125, 28), 'bg'),                  # the bag is then drawn over the left one
         (ellipse(x + 0.158, 0.27, 0.105, 0.125, 28), 'bg'),
         (ellipse(x, 0.31, 0.015, 0.026, 12), 'light'),                       # pips
         (ellipse(x, 0.23, 0.015, 0.026, 12), 'light'),
         (turned(rect(x - 0.014, 0.45, x + 0.014, 0.59), -14, x, 0.45), 'ink'),               # the stalk
         (turned(ellipse(x + 0.085, 0.555, 0.075, 0.032, 20), 28, x + 0.02, 0.54), 'ink')]    # a leaf
    s += [(ellipse(0.36, 0.31, 0.31, 0.27, 40), 'ink'),                       # the tied bag
         ([(0.20, 0.50), (0.52, 0.50), (0.43, 0.66), (0.29, 0.66)], 'ink'),
         (rect(0.29, 0.645, 0.43, 0.71), 'light'),                            # the tie
         ([(0.31, 0.71), (0.41, 0.71), (0.36, 0.78)], 'ink'),
         ([(0.36, 0.71), (0.15, 0.89), (0.28, 0.94)], 'ink'),                 # the ears
         ([(0.36, 0.71), (0.44, 0.94), (0.57, 0.89)], 'ink'),
         (turned(rect(0.215, 0.17, 0.25, 0.44), 14, 0.23, 0.30), 'light'),    # creases
         (turned(rect(0.47, 0.19, 0.505, 0.42), -12, 0.49, 0.30), 'light')]
    return s


def _bigger(shapes, sx, sy, cx=0.5, y0=0.05, lift=0.02):
    """The picture scaled to fill the square (the first drawings left wide margins and read small on the bin)."""
    return [([(cx + (x - cx) * sx, lift + (y - y0) * sy) for x, y in pts], key) for pts, key in shapes]


ARROWS = [(p, 'ink') for p in arrows(0.5, 0.805, 0.185)]
LOGOS = {
    'PAPER': _bigger(_paper(), 1.25, 1.15) + ARROWS,
    'PLASTIC_METAL': _plastic_metal() + ARROWS,
    'GLASS': _glass() + ARROWS,
    'GENERAL': _general(),
}


def sticker(name, path, size=512, ss=2, margin=0.07, halo=0.03, edge=0.011, ink_hex='#1c2129'):
    """The logo as a die-cut sticker (13 Nov 2026): the picture alone on a transparent background, with a white
    backing that follows its outline and a thin dark edge, so it can be drawn over a bin of any colour without a box
    round it. (The first play-field sticker was the square label picture in a black frame; the developer: "the logo
    look horrible".) A shape with the key 'bg' is a hole: it erases what was drawn before it.
    Needs Pillow, not Blender:  python -c "import bin_logos as b; b.sticker('PAPER', 'BinSticker_PAPER.png')"
    margin: the empty rim kept round the picture (room for the backing); halo, edge: the widths of the white backing
    and of the dark line, as shares of the picture's width."""
    from PIL import Image, ImageDraw, ImageFilter
    n = size * ss
    art = Image.new('RGBA', (n, n), (0, 0, 0, 0))
    pen = ImageDraw.Draw(art)
    span = 1.0 - 2 * margin
    for pts, key in LOGOS[name]:
        xy = [((margin + x * span) * n, (1.0 - (margin + y * span)) * n) for x, y in pts]
        if key == 'bg':
            pen.polygon(xy, fill=(0, 0, 0, 0))
        else:
            pen.polygon(xy, fill=tuple(int(round(v * 255)) for v in colour(name, key, None)) + (255,))

    def grown(mask, width):
        """The mask made wider by about `width` (a blur and a cut-off: quick, and it rounds the corners)."""
        soft = mask.filter(ImageFilter.GaussianBlur(width * n * 0.6))
        return soft.point(lambda v: 255 if v > 22 else 0)

    backing = grown(art.getchannel('A').point(lambda v: 255 if v > 127 else 0), halo)
    # holes that the backing surrounds are filled (the back sheet of PAPER, the gap between a bottle and a can)
    outside = backing.copy()
    ImageDraw.floodfill(outside, (0, 0), 128)
    backing = outside.point(lambda v: 0 if v == 128 else 255)
    rim = grown(backing, edge)
    ink = tuple(int(ink_hex.lstrip('#')[i:i + 2], 16) for i in (0, 2, 4))
    out = Image.new('RGBA', (n, n), ink + (0,))            # transparent, but ink-coloured, so the edge stays clean
    out.paste(Image.new('RGBA', (n, n), ink + (255,)), (0, 0), rim)
    out.paste(Image.new('RGBA', (n, n), (250, 249, 245, 255)), (0, 0), backing)
    out.alpha_composite(art)
    out = out.resize((size, size), Image.LANCZOS)
    out.save(path)
    return out


def _rgb(hexstr):
    h = hexstr.lstrip('#')
    return tuple(int(h[i:i + 2], 16) / 255.0 for i in (0, 2, 4))


def colour(name, key, bg):
    """A shape's colour as sRGB (r, g, b)."""
    return bg if key == 'bg' else _rgb(LIGHT) if key == 'light' else _rgb(INK[name])


def draw(name, bg, path, size=512, ss=3):
    """Draws LOGOS[name] on the colour bg (sRGB 0-1) and saves it as a PNG at path."""
    import bpy
    import numpy as np
    n = size * ss
    img = np.empty((n, n, 3), dtype=np.float32)
    img[:] = bg
    ys, xs = np.mgrid[0:n, 0:n]
    px, py = (xs + 0.5) / n, (ys + 0.5) / n                                  # row 0 is the bottom, as in Blender's images
    for pts, key in LOGOS[name]:
        inside_pos = np.ones((n, n), dtype=bool)
        inside_neg = np.ones((n, n), dtype=bool)
        for k in range(len(pts)):
            (x0, y0), (x1, y1) = pts[k], pts[(k + 1) % len(pts)]
            cross = (x1 - x0) * (py - y0) - (y1 - y0) * (px - x0)
            inside_pos &= cross >= 0
            inside_neg &= cross <= 0
        img[inside_pos | inside_neg] = colour(name, key, bg)
    small = img.reshape(size, ss, size, ss, 3).mean(axis=(1, 3))
    rgba = np.concatenate([small, np.ones((size, size, 1), dtype=np.float32)], axis=2)
    image = bpy.data.images.get('BinLogo_' + name) or bpy.data.images.new('BinLogo_' + name, size, size, alpha=False)
    image.pixels.foreach_set(rgba.ravel())
    image.filepath_raw = path
    image.file_format = 'PNG'
    image.save()
    return image
