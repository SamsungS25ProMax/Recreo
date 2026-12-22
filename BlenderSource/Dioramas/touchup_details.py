"""22 Dec 2026 (the developer's minor problems): a detailed faculty and real plants in Level 1, a proper banner in
Level 3, leaves on the trees and shrubs, and the kitchen's picture frame without its scribbled shadow.

    blender -b Diorama_<Name>.blend --python-exit-code 1 -P touchup_details.py -- <Name>
    (Campus, GotongRoyong, Kitchen, Menu; then optimise_dioramas.py -- <Name>, which exports)

The detail is flat faces and unbevelled boxes joined into the same meshes as before, so it adds no draw calls. Safe to
run again: what it makes is named Fac_*, and changed plants carry a 'leafy' mark.
"""
import math
import random
import sys

import bpy
from mathutils import Vector

sys.path.insert(0, r'D:/Recreo/Recreo/BlenderSource/Dioramas')
import dio_kit as dio
sys.modules['dio'] = dio                       # yard_props looks it up by this name

NAME = sys.argv[sys.argv.index('--') + 1]
O = bpy.data.objects
FONT = r'D:/Recreo/Recreo/Assets/ThirdParty/Archivo/Archivo-ExtraBold.ttf'
BOLD = r'D:/Recreo/Recreo/Assets/ThirdParty/Archivo/Archivo-Bold.ttf'
rnd = random.Random(22)


def drop(*prefixes):
    for o in [o for o in O if o.name.startswith(prefixes)]:
        O.remove(o, do_unlink=True)


def add(batch, name):
    dio.collection().objects.link(batch.make(name))


# ================================================================ Level 1
TRIM, STONE, BRICK, JOINT = '#f7f1e4', '#d9cfbd', '#d08a63', '#b06f4d'
GLASS_LOW, GLASS_HIGH, SHINE, DARK = '#7fb4c6', '#c4e6ea', '#e6f6f4', '#54616b'


def window(b, cx, z0, z1, w, y, panes, blind=0.0):
    """A window on the wall face y (the camera looks along +y): shaded glass with a slanted shine, a frame, bars, a
    transom, a sill, and a slatted blind drawn down by a share of its height."""
    x0, x1 = cx - w / 2, cx + w / 2
    b.face(x0, x1, z0, z1, y - 0.03, GLASS_LOW, GLASS_HIGH)
    pw, tz = w / panes, z1 - (z1 - z0) * 0.27
    if blind:
        zb = z1 - (z1 - z0) * blind
        b.face(x0, x1, zb, z1, y - 0.04, '#eadfca', '#f5ecdc')
        for k in range(1, int((z1 - zb) / 0.13) + 1):
            b.face(x0, x1, z1 - k * 0.13, z1 - k * 0.13 + 0.025, y - 0.045, '#bfae92')
    for k in range(panes):                                     # the sky's reflection, in every second pane
        if (k + int(cx * 10)) % 2 == 0:
            px, zt = x0 + pw * k, z1 - (z1 - z0) * max(blind, 0.27)
            for off, sw in ((0.16, 0.14), (0.42, 0.06)):
                a, h = px + pw * off, (zt - z0) * 0.8
                lean = min(pw * 0.38, h * 0.5)
                b.quad([(a, y - 0.05, z0 + h * 0.12), (a + pw * sw, y - 0.05, z0 + h * 0.12),
                        (a + pw * sw + lean, y - 0.05, z0 + h * 1.08), (a + lean, y - 0.05, z0 + h * 1.08)], SHINE)
    for k in range(panes + 1):
        x, t = x0 + pw * k, 0.07 if k in (0, panes) else 0.035
        b.box(x - t, x + t, y - 0.14, y, z0, z1, TRIM)
    for z, t in ((z0, 0.06), (tz, 0.035), (z1, 0.06)):
        b.box(x0 - 0.07, x1 + 0.07, y - 0.15, y, z - t, z + t, TRIM)
    b.box(x0 - 0.16, x1 + 0.16, y - 0.3, y, z0 - 0.16, z0 - 0.06, STONE)


def bricks(b, x0, x1, z0, z1, y, rows):
    """A brick panel: the joints are thin flat lines, staggered row by row."""
    b.face(x0, x1, z0, z1, y, BRICK)
    h = (z1 - z0) / rows
    for r in range(rows):
        if r:
            b.face(x0, x1, z0 + r * h - 0.012, z0 + r * h + 0.012, y - 0.008, JOINT)
        n = max(2, round((x1 - x0) / 0.42))
        for k in range(n):
            x = x0 + (k + (0.5 if r % 2 else 0.0)) * (x1 - x0) / n
            if x > x0 + 0.05:
                b.face(x - 0.01, x + 0.01, z0 + r * h, z0 + (r + 1) * h, y - 0.008, JOINT)


def disc(b, x, z, r, y, color, n=14):
    b.quad([(x + math.cos(k / n * math.tau) * r, y, z + math.sin(k / n * math.tau) * r) for k in range(n)], color)


def air_con(b, x, z, y):
    """An outdoor unit on two brackets: the fan behind its guard, side vents, and its pipe into the wall."""
    b.box(x - 0.43, x + 0.43, y - 0.42, y - 0.06, z - 0.28, z + 0.28, '#f2f4f1')
    disc(b, x - 0.1, z, 0.23, y - 0.43, '#6d7a84')
    disc(b, x - 0.1, z, 0.07, y - 0.445, '#dfe5e8', 8)
    for k in range(4):
        a = k / 4 * math.pi
        d, s = Vector((math.cos(a), math.sin(a))) * 0.23, Vector((-math.sin(a), math.cos(a))) * 0.008
        b.quad([(x - 0.1 + p.x, y - 0.44, z + p.y) for p in (-d - s, d - s, d + s, -d + s)], '#dfe5e8')
    for k in range(5):
        b.face(x + 0.2, x + 0.37, z - 0.18 + k * 0.08, z - 0.15 + k * 0.08, y - 0.43, '#9aa7ae')
    for sx in (-0.3, 0.3):
        b.box(x + sx - 0.03, x + sx + 0.03, y - 0.4, y, z - 0.34, z - 0.28, DARK)
    b.box(x + 0.47, x + 0.52, y - 0.12, y - 0.04, z - 0.75, z + 0.1, TRIM)


def faculty():
    drop('Fac_', 'Win', 'Mullion', 'Fin-', 'Fin1', 'Sill', 'AC-1', 'AC1', 'Deco_Blind', 'TWin', 'TFin', 'Sign_', 'SignStrip',
         'SignCrest', 'Doors', 'DoorFrame', 'GableVent')
    for n in ('Sign', 'SignPlaqueLine', 'SignPlaqueLine2'):
        if n in O:
            O.remove(O[n], do_unlink=True)
    b, wall = dio.Batch(), 19.5
    for side in (-1, 1):
        xs = [side * (4.5 + i * 3.833) for i in range(4)]
        for i in range(3):
            cx = (xs[i] + xs[i + 1]) / 2
            for f in range(3):
                zc = 2.6 + f * 3.5
                window(b, cx, zc - 0.85, zc + 1.0, 2.8, wall, 4, rnd.choice((0, 0, 0.27, 0.45, 0.62)))
                bricks(b, cx - 1.6, cx + 1.6, zc - 1.62, zc - 1.0, wall - 0.02, 4)
                b.box(cx - 1.62, cx + 1.62, 18.78, wall, zc + 1.2, zc + 1.29, STONE)                      # the sunshade
                for k in range(3):                                                                          # its louvres
                    b.box(cx - 1.62, cx + 1.62, 18.8 + k * 0.17, 18.85 + k * 0.17, zc + 1.06, zc + 1.2, TRIM)
                if f and (i + f) % 2 == 0:
                    air_con(b, cx + 0.95, zc - 1.2, wall - 0.03)
        for i in range(3):                                      # the columns: a foot, a collar at each floor, two grooves
            x = xs[i + 1]
            b.box(x - 0.38, x + 0.38, 18.92, 19.62, 0.8, 1.25, STONE)
            for z in (4.3, 7.8, 11.55):
                b.box(x - 0.36, x + 0.36, 18.92, 19.6, z - 0.12, z + 0.12, TRIM)
            for sx in (-0.13, 0.13):
                for z0, z1 in ((1.4, 4.05), (4.55, 7.55), (8.05, 11.3)):
                    b.face(x + sx - 0.02, x + sx + 0.02, z0, z1, 18.99, '#b9ad99')
        a, z = sorted((side * 4.7, side * 16.3))
        for zb in (4.3, 7.8):
            b.box(a, z, 19.1, 19.5, zb - 0.23, zb - 0.16, '#a99c86')                                       # a drip edge
        b.box(a, z, 19.12, 19.6, 11.5, 11.66, TRIM)                                                         # the cornice
        for k in range(29):
            x = a + 0.2 + k * (z - a - 0.4) / 28
            b.box(x - 0.09, x + 0.09, 19.05, 19.3, 11.66, 11.79, STONE)
        px = side * 16.12                                                                                   # a downpipe
        b.box(px - 0.06, px + 0.06, 19.36, 19.48, 0.8, 11.5, '#c2b7a2')
    # the tower: two rows of tall windows, brick between them, a breeze-block screen at the top
    wall = 19.0
    for f in (1, 2):
        zc = 2.4 + f * 3.5
        for x in (-2.6, 0, 2.6):
            window(b, x, zc - 1.2, zc + 1.2, 1.75, wall, 2, 0.27 if (x + f) % 2 else 0)
        for x0, x1 in ((-3.9, -3.62), (-1.58, -1.02), (1.02, 1.58), (3.62, 3.9)):                          # ribs
            b.box(x0, x1, 18.86, wall, 4.6, 11.0, TRIM)
        b.box(-3.95, 3.95, 18.72, wall, zc + 1.4, zc + 1.52, STONE)
    bricks(b, -3.62, 3.62, 7.42, 7.98, wall - 0.02, 4)
    b.face(-3.62, 3.62, 11.45, 13.2, wall - 0.02, '#5d6f74', '#80949a')
    for r in range(3):
        for c in range(12):
            x, z = -3.32 + c * 0.603, 11.74 + r * 0.584
            for k in range(4):                                                                              # a ring of four bars
                a = Vector((math.cos(k * math.pi / 2), math.sin(k * math.pi / 2))) * 0.3
                e = Vector((math.cos((k + 1) * math.pi / 2), math.sin((k + 1) * math.pi / 2))) * 0.3
                b.quad([(x + p.x, wall - 0.06, z + p.y) for p in (a, e, e * 0.66, a * 0.66)][::1], '#f0dfc0')
    for z in (11.36, 13.24):
        b.box(-3.75, 3.75, 18.8, wall, z - 0.08, z + 0.08, TRIM)
    for sx in (-1, 1):
        for k in range(17):                                                                                 # corner stones
            h = 0.32 if k % 2 else 0.42
            b.box(sx * 4.3 - h, sx * 4.3 + h, 18.88, 18.97, 1.0 + k * 0.78, 1.5 + k * 0.78, '#dcc8a6')
    # the entrance: four glass doors with handles under a lit transom, and a notice board each side
    b.face(-2.6, 2.6, 0.8, 3.0, 18.98, '#86aeb4', '#cfe8e4')
    for k in range(5):
        x = -2.6 + k * 1.3
        b.box(x - 0.07, x + 0.07, 18.84, wall, 0.8, 3.6, DARK)
        if k < 4:
            b.face(x + 0.07, x + 1.23, 0.8, 1.12, 18.95, '#6b7a84')
            hx = x + (1.08 if k % 2 == 0 else 0.22)
            b.box(hx - 0.03, hx + 0.03, 18.8, 18.86, 1.55, 2.25, '#e9c96a')
            b.quad([(x + 0.3, 18.965, 1.2), (x + 0.5, 18.965, 1.2), (x + 0.95, 18.965, 2.9), (x + 0.75, 18.965, 2.9)], SHINE)
    for z in (0.84, 3.02, 3.62):
        b.box(-2.67, 2.67, 18.82, wall, z - 0.05, z + 0.05, DARK)
    # the portico: capitals, a moulding on the slab, a second line inside the gable
    for x in (-4.4, -2.0, 2.0, 4.4):
        b.box(x - 0.38, x + 0.38, 15.02, 15.78, 3.94, 4.08, TRIM)
        b.box(x - 0.31, x + 0.31, 15.09, 15.71, 3.82, 3.94, STONE)
    b.box(-5.14, 5.14, 14.98, 15.05, 4.3, 4.4, TRIM)
    for k in range(25):
        x = -4.9 + k * 0.408
        b.box(x - 0.08, x + 0.08, 14.97, 15.05, 4.14, 4.26, TRIM)
    for sx in (-1, 1):                                                                                      # roof edge tiles
        for k in range(12):
            x, z = sx * (0.35 + k * 0.43), 6.42 - (0.35 + k * 0.43) * 2.0 / 5.5
            b.box(x - 0.1, x + 0.1, 14.78, 14.9, z - 0.13, z + 0.05, '#8f3f2c')
    # paving on the path, seams on the walkway's roof
    for k in range(9):
        y = 1.9 + k * 1.2
        b.quad([(-1.9, y, 0.275), (1.9, y, 0.275), (1.9, y + 0.045, 0.275), (-1.9, y + 0.045, 0.275)], '#b3a68f')
        for x in ((-0.65, 0.65) if k % 2 else (-1.25, 0, 1.25)):
            b.quad([(x, y, 0.274), (x + 0.045, y, 0.274), (x + 0.045, y + 1.2, 0.274), (x, y + 1.2, 0.274)], '#b3a68f')
    for k in range(38):
        y = -2.9 + k * 0.55
        for sx in (-1, 1):
            low, top = (-11.0 + sx * 1.8, 2.92), (-11.0, 3.77)
            n = Vector((sx * 0.85, 1.8)).normalized() * 0.03
            pts = [(low[0] + n.x, y, low[1] + n.y), (low[0] + n.x, y + 0.07, low[1] + n.y),
                   (top[0] + n.x, y + 0.07, top[1] + n.y), (top[0] + n.x, y, top[1] + n.y)]
            b.quad(pts if sx > 0 else pts[::-1], '#2f5669')
    add(b, 'Fac_Detail')
    dio.text_mesh('Fac_Name', 'FAKULTI ALAM SEKITAR', 0.36, (0, 14.642, 4.8), '#2e5e4e', FONT, 5.4)
    leaf = dio.Batch()                                                                                      # a leaf badge
    disc(leaf, 0, 5.42, 0.27, 14.63, '#2e5e4e', 20)
    leaf.quad([(-0.15, 14.61, 5.27), (0.08, 14.61, 5.31), (0.16, 14.61, 5.57), (-0.09, 14.61, 5.5)], '#cfe39a')
    leaf.quad([(-0.19, 14.6, 5.22), (-0.16, 14.6, 5.2), (0.1, 14.6, 5.5), (0.08, 14.6, 5.52)], '#2e5e4e')
    add(leaf, 'Fac_Badge')


def flower(b, at, R, c, turn, up=Vector((0, -0.62, 0.78))):
    """Five petals and a yellow middle, tilted to the camera."""
    side = Vector((1, 0, 0))
    d = lambda q: side * math.cos(q) + up.cross(side) * math.sin(q)
    for k in range(5):
        t = turn + k / 5 * math.tau
        b.quad([tuple(p) for p in (at, at + d(t - 0.5) * R * 0.75, at + d(t) * R * 1.1, at + d(t + 0.5) * R * 0.75)], c)
    b.quad([tuple(at + up * 0.012 + d(k / 6 * math.tau) * R * 0.32) for k in range(6)], '#f2b93b')


def wall_shrubs():
    """The shrubs against the faculty: three crowns of different heights each, full of leaves, with blossoms in clusters
    on their front instead of three balls in a row; and leaves on the planter boxes in front of them."""
    if 'Fac_Blossoms' in O:
        return
    drop('Flower')
    b = dio.Batch()
    for k in range(10):
        o = O[f'Shrub{k}']
        ws = [o.matrix_world @ Vector(c) for c in o.bound_box]
        lo, hi = [min(p[i] for p in ws) for i in range(3)], [max(p[i] for p in ws) for i in range(3)]
        cx, cy, w = (lo[0] + hi[0]) / 2, (lo[1] + hi[1]) / 2, hi[0] - lo[0]
        color = ('#3f8a48', '#4c9a4e', '#387f45')[k % 3]
        O.remove(o, do_unlink=True)
        for j, (dx, share, top) in enumerate(((-0.27, 0.5, 1.62), (0.05, 0.62, 1.98), (0.32, 0.46, 1.7))):
            top += rnd.uniform(-0.1, 0.1)
            x, y, rx, rz = cx + dx * w, cy - (0.08 if j != 1 else -0.06), w * share / 2, (top - 0.5) / 2
            s = dio.blob(f'Shrub{k}_{j}', 1.0, (x, y, 0.5 + rz), color, subdiv=2, noise=0, scale=(rx, 0.56, rz))
            dio.round_bush(s, 85, 0.21, k * 3 + j, 3)
            for c in range(2):                                   # two clusters of blossoms on each crown's front
                a, e = rnd.uniform(-0.75, 0.75), rnd.uniform(0.15, 0.95)
                tint = ('#f07fae', '#fbf6ec', '#f9d75f', '#f58a5a')[(k + c) % 4]
                for _ in range(3):
                    p, q = a + rnd.uniform(-0.2, 0.2), e + rnd.uniform(-0.2, 0.2)
                    n = Vector((math.sin(p) * math.cos(q), -math.cos(p) * math.cos(q), math.sin(q)))
                    flower(b, Vector((x + n.x * rx * 1.12, y + n.y * 0.64, 0.5 + rz + n.z * rz * 1.12)), rnd.uniform(0.085, 0.115),
                           tint, rnd.uniform(0, 1.2))
    add(b, 'Fac_Blossoms')
    for k, o in enumerate([o for o in O if o.name.startswith(('Deco_PodiumPlanter', 'Deco_Planter'))]):
        dio.leafy(o, 190, 0.15, k + 1, up=0.0, green=True)


def flower_beds():
    """The beds' round boulders become real flowers: a stem, five petals and a centre."""
    drop('BedFlower', 'Fac_Flowers')
    b = dio.Batch()
    for bx, by in ((-6.0, 6.5), (6.0, 8.6)):
        for j in range(64):
            a, r = rnd.uniform(0, math.tau), 0.62 + 0.82 * math.sqrt(rnd.random())
            x, y, h = bx + math.cos(a) * r, by + math.sin(a) * r, rnd.uniform(0.2, 0.42) * (1.35 - r * 0.35)
            z = 0.5 + h
            b.quad([(x - 0.012, y, 0.48), (x + 0.012, y, 0.48), (x + 0.012, y, z), (x - 0.012, y, z)], '#5e9b45')
            for s in (-1, 1):                                                                               # two leaves
                pts = [(x, y - 0.01, 0.5), (x + s * 0.1, y - 0.03, 0.56), (x + s * 0.17, y - 0.02, 0.7), (x + s * 0.04, y - 0.01, 0.62)]
                b.quad(pts if s > 0 else pts[::-1], '#6fae4f')
            c = rnd.choice(('#f07fae', '#f9d75f', '#f58a5a', '#fbf6ec', '#c98be0'))
            flower(b, Vector((x, y, z)), rnd.uniform(0.1, 0.135), c, rnd.uniform(0, 1.2))
    add(b, 'Fac_Flowers')


def campus():
    bpy.data.objects.remove(bpy.data.objects['SignPlaque'])  # the roof already names the faculty
    faculty()
    flower_beds()
    wall_shrubs()
    for k in range(4):                                         # the sign wall's shrubs stand clear of its lettering
        o = O.get(f'SignShrub{k}')
        if o and not o.get('leafy'):
            o.location = ((2.35, 2.8, 5.6, 6.05)[k], 2.95, 0.46)
    bpy.context.view_layer.update()


# ================================================================ Level 3
def banner():
    """The clean-up day's banner: words, a skyline stripe, a big recycling mark, and a cloth that hangs in folds."""
    import yard_props as yp
    drop('Sway_Banner', 'Banner_')
    x0, x1, y, z0, z1, ground = -10.1, -3.5, 12.4, 1.42, 2.86, 0.22
    yp.banner('Banner', x0, x1, y, z0, z1, 3.0, ground)                                                     # the poles
    drop('Sway_Banner')
    w, cx = x1 - x0 - 0.5, (x0 + x1) / 2
    a, z = cx - w / 2, cx + w / 2
    b, n, m = dio.Batch(), 48, 8
    for i in range(n):                                                                                      # the cloth, both sides
        for j in range(m):
            p = [a + w * i / n, a + w * (i + 1) / n], [z0 + (z1 - z0) * j / m, z0 + (z1 - z0) * (j + 1) / m]
            pts = [(p[0][0], y, p[1][0]), (p[0][1], y, p[1][0]), (p[0][1], y, p[1][1]), (p[0][0], y, p[1][1])]
            low, high = ('#f7c843', '#f7c843') if j == 0 else ('#fbf5e6', '#fbf5e6') if j == 1 else ('#1f8a55', '#2fa869')
            b.quad(pts, low, low, high, high)
            b.quad([(q[0], y + 0.006, q[2]) for q in pts[::-1]], '#d9d4c4')
    front = y - 0.012
    mx, mz, R = a + 0.72, (z0 + z1) / 2 + 0.18, 0.47                                                        # the mark
    disc(b, mx, mz, R, front, '#fbf5e6', 24)
    for poly in yp.recycle_arrows(mx, mz - 0.03, 0.33):
        area = sum(p[0] * q[1] - q[0] * p[1] for p, q in zip(poly, poly[1:] + poly[:1]))
        b.quad([(px, front - 0.008, pz) for px, pz in (poly if area > 0 else poly[::-1])], '#1f8a55')
    parts = []
    add(b, 'Banner_Cloth')
    parts.append(O['Banner_Cloth'])
    tx = a + 1.4 + (w - 1.4 - 0.2) / 2
    for nm, words, h, tz, c, font in (('Big', 'GOTONG-ROYONG', 0.46, z1 - 0.42, '#fffaf0', FONT),
                                      ('Mid', 'Jom bersih dan kitar semula!', 0.25, z1 - 0.86, '#ffe07a', BOLD)):
        parts.append(dio.text_mesh('Banner_' + nm, words, h, (tx, front, tz), c, font, w - 1.8))
    for o in parts:                                                                                         # folds and a sag between the ties
        for v in o.data.vertices:
            p = o.matrix_world @ v.co if o.name == 'Banner_Cloth' else o.location + v.co
            s = (p.x - a) / w
            v.co = Vector((p.x, p.y + 0.03 * math.sin(s * 23) * (0.35 + (z1 - p.z) / (z1 - z0)),
                           p.z - 0.07 * math.sin(s * math.pi) * (p.z - z0) / (z1 - z0)))
        o.location = (0, 0, 0)
    for sx, ex, ix in ((-1, x0, a), (1, x1, z)):                                                            # the ties
        for tz in (z0 + 0.05, z1 - 0.05):
            parts.append(dio.tube(f'Banner_Cord{sx}{tz:.2f}', [(ix - sx * 0.04, y - 0.01, tz), (ex, y, tz + 0.03)], 0.012, '#f4f1ea', sides=6))
            parts.append(dio.torus(f'Banner_Eye{sx}{tz:.2f}', 0.035, 0.01, (ix - sx * 0.05, y - 0.02, tz), '#e8c35a', segs=(12, 6)))
    o = dio.join(parts, 'Sway_Banner', apply=True)
    dio.set_origin(o, Vector((cx, y, z1)))


# ================================================================ every scene
if NAME == 'Campus':
    campus()
elif NAME == 'GotongRoyong':
    banner()
elif NAME == 'Kitchen':                                         # the thin frame's shadow was a row of scribbles
    for o in O:
        if o.name.startswith(('PictureFrame', 'PictureRim')):
            o.data.materials[0] = dio.material('DIO_NoShadow')

if NAME in ('Campus', 'GotongRoyong', 'Menu'):
    for k, o in enumerate(sorted((o for o in O if o.type == 'MESH' and 'DIO_Foliage' in [m.name for m in o.data.materials if m]),
                                 key=lambda o: o.name)):
        big, far = o.name.startswith('Sway_BedBush'), o.name.startswith(('Shrub', 'Deco_SideHedge'))
        if o.name.startswith(('Shrub', 'FrontHedge', 'SignShrub', 'Sway_BedBush', 'Deco_SideHedge', 'Det_PlanterShrub')):
            dio.round_bush(o, 110 if big else 24 if far else 60, 0.24 if big else 0.2, k + 1, 2 if far else 3)
        elif o.name.startswith(('Sway_TreeL', 'Sway_TreeR', 'Sway_TreeNear', 'Sway_TreeFar', 'Sway_Flame')) \
                and (NAME == 'Menu' or dio.in_view([o.matrix_world @ Vector(c) for c in o.bound_box])):   # only where seen
            for m in o.modifiers:                               # a smoother crown than the first cut's 40 %
                if m.type == 'DECIMATE':
                    m.ratio = 0.5
            dio.leafy(o, 420, 0.46 if NAME != 'Menu' else 0.4, k + 1, lift=0.05)
bpy.context.view_layer.update()
print('DONE floats', [f for f in dio.float_report() if not str(f).startswith('GWinBar')])
bpy.ops.wm.save_as_mainfile(filepath=bpy.data.filepath, compress=True)
print('DONE triangles', dio.triangles())
