"""The four bin logos (bins v3, 10 Nov 2026), drawn from flat shapes: no words, bold and chunky so they read at the
game's small bin size. PAPER: two sheets; PLASTIC_METAL: a bottle and a can; GLASS: a bottle and a jar; GENERAL: a tied
rubbish bag. The three recyclable bins also carry the recycling arrows above the picture.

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


def arrows(cx, cy, R):
    """The three chasing arrows round a triangle (as yard_props.recycle_arrows)."""
    V = [(cx + R * math.cos(math.radians(a)), cy + R * math.sin(math.radians(a))) for a in (90, 210, 330)]
    w = R * 0.26
    out = []
    for k in range(3):
        (ax, ay), (bx, by) = V[k], V[(k + 1) % 3]
        ln = math.hypot(bx - ax, by - ay)
        dx, dy = (bx - ax) / ln, (by - ay) / ln
        nx, ny = -dy, dx
        if nx * (cx - ax) + ny * (cy - ay) < 0:
            nx, ny = -nx, -ny
        P = lambda t, u: (ax + dx * R * t + nx * w * u, ay + dy * R * t + ny * w * u)
        out.append([P(0.5, 0), P(0.98, 0), P(0.98, 1), P(0.5 + 0.58 * w / R, 1)])
        out.append([P(0.98, -0.5), P(1.36, 0.5), P(0.98, 1.5)])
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


def _plastic_metal():
    s = _bottle(0.31, 0.05, 0.24, 0.56)
    x0, x1, y0, y1 = 0.54, 0.82, 0.06, 0.5                                   # the can
    s.append((rect(x0, y0 + 0.02, x1, y1), 'ink'))
    s.append((ellipse((x0 + x1) / 2, y0 + 0.025, (x1 - x0) / 2, 0.03, 24), 'ink'))
    s.append((ellipse((x0 + x1) / 2, y1, (x1 - x0) / 2, 0.035, 24), 'ink'))
    s.append((ellipse((x0 + x1) / 2, y1 + 0.004, (x1 - x0) / 2 - 0.025, 0.02, 24), 'light'))
    s.append((ellipse((x0 + x1) / 2 + 0.03, y1 + 0.004, 0.035, 0.009, 14), 'ink'))          # the ring pull
    s.append((rect(x0 + 0.02, 0.2, x1 - 0.02, 0.34), 'light'))
    return s


def _glass():
    s = _bottle(0.3, 0.05, 0.2, 0.6, neck=0.34, cap=False)
    s.append((rect(0.3 - 0.05, 0.05 + 0.6 * 0.9, 0.3 + 0.05, 0.05 + 0.6 * 0.95), 'ink'))    # the bottle's lip
    x0, x1 = 0.52, 0.84                                                      # the jar
    s.append((rect(x0, 0.08, x1, 0.38), 'ink'))
    s.append((ellipse((x0 + x1) / 2, 0.085, (x1 - x0) / 2, 0.035, 24), 'ink'))
    s.append(([(x0, 0.38), (x1, 0.38), (x1 - 0.04, 0.43), (x0 + 0.04, 0.43)], 'ink'))
    s.append((rect(x0 + 0.02, 0.43, x1 - 0.02, 0.52), 'ink'))                # the lid
    s.append((rect(x0 + 0.02, 0.455, x1 - 0.02, 0.475), 'bg'))               # a groove in the lid
    s.append((rect(x0 + 0.03, 0.15, x1 - 0.03, 0.31), 'light'))
    return s


def _general():
    s = [(ellipse(0.5, 0.34, 0.33, 0.27, 40), 'ink'),
         ([(0.33, 0.52), (0.67, 0.52), (0.56, 0.68), (0.44, 0.68)], 'ink'),
         (rect(0.44, 0.66, 0.56, 0.72), 'light'),                             # the tie
         ([(0.46, 0.72), (0.54, 0.72), (0.5, 0.8)], 'ink'),
         ([(0.5, 0.72), (0.3, 0.9), (0.42, 0.93)], 'ink'),                    # the ears
         ([(0.5, 0.72), (0.58, 0.93), (0.7, 0.9)], 'ink'),
         (turned(rect(0.36, 0.2, 0.39, 0.46), 14, 0.375, 0.33), 'light'),     # creases
         (turned(rect(0.61, 0.22, 0.64, 0.44), -12, 0.625, 0.33), 'light')]
    return s


def _bigger(shapes, sx, sy, cx=0.5, y0=0.05, lift=0.02):
    """The picture scaled to fill the square (the first drawings left wide margins and read small on the bin)."""
    return [([(cx + (x - cx) * sx, lift + (y - y0) * sy) for x, y in pts], key) for pts, key in shapes]


LOGOS = {
    'PAPER': _bigger(_paper(), 1.25, 1.15) + [(p, 'ink') for p in arrows(0.5, 0.835, 0.15)],
    'PLASTIC_METAL': _bigger(_plastic_metal(), 1.22, 1.12) + [(p, 'ink') for p in arrows(0.5, 0.84, 0.145)],
    'GLASS': _bigger(_glass(), 1.2, 1.08) + [(p, 'ink') for p in arrows(0.63, 0.835, 0.15)],
    'GENERAL': _bigger(_general(), 1.12, 1.06, y0=0.07, lift=0.03),
}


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
