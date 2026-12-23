"""Everyday clutter in the menu town (30 Nov 2026, Iteration 56, D80), after the developer: "more alive", and of four
offered ways (townsfolk, traffic, cats and pigeons, everyday clutter) only the clutter; "Make sure to use all those
blender skills installed to make the asset polished"; and, asked whether the clutter gets cleaner as the player
finishes each level: "Rubbish bits tidy".

Two kinds:
- Lived-in things (Clutter_*, collection 'Clutter'): what people leave about, which stays when the town is clean. They
  are part of the menu town's model (Diorama_Menu.fbx, joined into Static_Solid by dio.export):
  the kopitiam's A-frame menu board, a stack of plastic chairs by its pillar, two bottle crates (the top one with empty
  bottles), its gas cylinder with the hose into the stall; a tap on a pillar with a coiled garden hose and a pail; a
  penyapu lidi (palm-rib broom) leaning on a pillar with a dustpan; a helmet left on a scooter's seat.
  (The Home landmark already has slippers on its doormat and a shoe rack, so no slippers here.)
- Rubbish bits (Tidy_<Spot>_*, collection 'Tidy'): flattened cardboard, tied newspaper bundles, cans, bottles and
  flyers a few metres round each litter spot. They are NOT in the menu town's model: export_tidy() writes them to
  Art/Models/Town/Town_Tidy.fbx, one object per spot (Tidy_Campus, Tidy_Kitchen, Tidy_GotongRoyong, Tidy_Challenge),
  and Unity (Recreo -> Tools -> Town -> Place walk models) puts each under its spot's Mess object, so they disappear with
  the spot's litter pile once its level earns a star (TownSpotView: mess.SetActive(!Cleaned)).

Every piece is built standing at the origin (z = 0 is the ground), weathered in its vertex colours (Town/weathering.py,
the blender-texturing skill's layer method: grime in creases and at the ground, dust on top, worn edges), then turned
and nudged from a fixed seed (no ruler-straight rows), dropped onto the real floor under its footprint (pavement,
arcade floors, grooves; never onto furniture) and clash-checked against everything (dio.clash_report), the litter
piles, signposts and landmarks of the walkable town included (imported for the check into the 'Ref_Tmp' collection,
which is removed before saving). A move that touches something is retried with a growing nudge; a piece touching
something it must not is reported.

Run in Diorama_Menu.blend through the Blender MCP (safe to run again: it first removes what it made before):
    exec(open(r"D:/Recreo/Recreo/BlenderSource/Dioramas/menu_clutter.py", encoding="utf-8").read())
    report = build()
then QA (blender-asset-qa, dio.float_report), save (compress=True), dio.export('Menu') and export_tidy(); run
Town/sample_spot_ground.py; in Unity, Recreo -> Tools -> Town -> Place walk models (places the tidy set, rebakes).
"""
import importlib.util, sys, os, math, random
import bpy, bmesh
from mathutils import Vector, Matrix

spec = importlib.util.spec_from_file_location("dio", r"D:/Recreo/Recreo/BlenderSource/Dioramas/dio_kit.py")
dio = importlib.util.module_from_spec(spec); sys.modules["dio"] = dio; spec.loader.exec_module(dio)
_wspec = importlib.util.spec_from_file_location('town_weathering', r'D:/Recreo/Recreo/BlenderSource/Town/weathering.py')
weathering = importlib.util.module_from_spec(_wspec); _wspec.loader.exec_module(weathering)
weathering.dio = dio

SEED = 56
FLOOR = ('Pavement', 'PavementGroove', 'DrainCover', 'Kerb_', 'Road', 'GroundWide', 'Det_TreeBed')
TIDY_OUT = r"D:/Recreo/Recreo/Assets/_Project/Art/Models/Town/Town_Tidy.fbx"


# ------------------------------------------------------------------------------------------------------- helpers
def _is_floor(o):
    return o.name.startswith(FLOOR) or o.name.endswith('_ArcadeFloor')


def floor_z(x, y, top=3.0):
    """The height of the floor (pavement, arcade floor, groove, kerb) under (x, y), looking down through everything
    else (awnings, furniture, the litter piles)."""
    dg = bpy.context.evaluated_depsgraph_get()
    origin = Vector((x, y, top))
    for _ in range(80):
        hit, loc, nrm, _i, ob, _m = bpy.context.scene.ray_cast(dg, origin, Vector((0, 0, -1)))
        if not hit:
            return None
        if _is_floor(ob) and nrm.z > 0.7:
            return loc.z
        origin = loc - Vector((0, 0, 0.0005))
    return None


def paint_faces(o, pred, hexc):
    """Colour the faces for which pred(polygon) is true (a label band, a stripe, a print block)."""
    me = o.data
    ca = me.color_attributes['Col']
    c = dio.col(hexc)
    for poly in me.polygons:
        if pred(poly):
            for li in poly.loop_indices:
                ca.data[li].color = c


def W(o, profile, seed=0, strength=0.6, cuts=0.0):
    """weathering.weather with this piece's own loop-cut spacing (0 = colour only at the existing vertices: big pieces
    would otherwise get thousands of cuts)."""
    key = f'_clutter_{profile}_{cuts}'
    if key not in weathering.PROFILES:
        weathering.PROFILES[key] = dict(weathering.PROFILES[profile], cuts=cuts)
    return weathering.weather(o, key, seed, strength)


def to_collection(o, name):
    c = bpy.data.collections.get(name)
    if c is None:
        c = bpy.data.collections.new(name)
        bpy.context.scene.collection.children.link(c)
    for old in list(o.users_collection):
        old.objects.unlink(o)
    c.objects.link(o)
    return o


def tris(o):
    return sum(len(p.vertices) - 2 for p in o.data.polygons)


def lay_down(o, squash_y=1.0):
    """A bottle or can built standing: squash it (stepped on), lay it on its side (its axis along -y), rest it on z 0."""
    o.data.transform(Matrix.Diagonal((1.0, squash_y, 1.0, 1.0)))
    o.data.transform(Matrix.Rotation(math.pi / 2, 4, 'X'))
    zmin = min(v.co.z for v in o.data.vertices)
    o.data.transform(Matrix.Translation((0, 0, -zmin)))
    return o


def tri_prism(name, x, y0, y1, h, th, color, z0=0.0):
    """A thin triangular wall in the y-z plane at x: along y from y0 (height 0) to y1 (height h), th thick, its
    bottom at z0."""
    me = bpy.data.meshes.new(name)
    bm = bmesh.new()
    a = [bm.verts.new((x - th / 2, y0, z0)), bm.verts.new((x - th / 2, y1, z0)), bm.verts.new((x - th / 2, y1, z0 + h))]
    b = [bm.verts.new((x + th / 2, y0, z0)), bm.verts.new((x + th / 2, y1, z0)), bm.verts.new((x + th / 2, y1, z0 + h))]
    bm.faces.new(a[::-1])
    bm.faces.new(b)
    for i in range(3):
        j = (i + 1) % 3
        bm.faces.new((a[i], a[j], b[j], b[i]))
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bm.to_mesh(me)
    bm.free()
    o = bpy.data.objects.new(name, me)
    bpy.context.scene.collection.objects.link(o)
    return dio.finish(o, color, bevel=0, smooth=False)


# ------------------------------------------------------------------------------------------- lived-in things
def a_frame(name, picture=False):
    """The kopitiam's A-frame menu board (papan menu): two chalkboards in wooden frames hinged at the top, a red plate
    with the shop's name, chalk lines and prices, and a chain-like spreader bar each side. 0.93 m tall, faces +-y."""
    L, Wd, t = 0.95, 0.56, math.radians(12)
    wood, board, chalk, plate = '#8a5a3a', '#2d3a34', '#ece8dc', '#c8453b'
    top = Vector((0, 0, L * math.cos(t)))
    p = []
    pictures = []
    stiles = {}
    for s, tag in ((-1, 'F'), (1, 'B')):
        a = s * t
        R = Matrix.Rotation(a, 4, 'X')

        def P(x, z, y=0.0, R=R):
            return tuple(top + (R @ Vector((x, y, z - L))))
        rot = (a, 0, 0)
        for sx in (-1, 1):
            p.append(dio.box(f'{name}_{tag}Stile{sx}', (0.036, 0.03, L), P(sx * (Wd / 2 - 0.018), L / 2), wood,
                             bevel=0.004, rot=rot, segments=1))
            stiles[(s, sx)] = P(sx * (Wd / 2 - 0.036), 0.42)
        # the rails sit between the stiles, a little thinner, so no rail face lies in a stile's plane (asset-qa)
        p.append(dio.box(f'{name}_{tag}Top', (Wd - 0.068, 0.026, 0.05), P(0, L - 0.028), wood, bevel=0.004, rot=rot,
                         segments=1))
        p.append(dio.box(f'{name}_{tag}Low', (Wd - 0.05, 0.026, 0.045), P(0, 0.16), wood, bevel=0.004, rot=rot,
                         segments=1))
        bz0, bz1 = 0.18, L - 0.048
        p.append(dio.box(f'{name}_{tag}Board', (Wd - 0.062, 0.012, bz1 - bz0 + 0.006), P(0, (bz0 + bz1) / 2), board,
                         bevel=0, rot=rot))
        f = s * 0.006                                                    # the board's outer face (panel-local y)
        if picture:       # 22 Dec 2026: a real menu, a picture on each board (Unity: DIO_MenuBoard), no chalk strokes
            w2 = (Wd - 0.074) / 2
            corners = [Vector(P(x, z, f + s * 0.002)) for x, z in ((-w2, bz0 + 0.01), (w2, bz0 + 0.01), (w2, bz1), (-w2, bz1))]
            pictures.append(corners if s < 0 else [corners[1], corners[0], corners[3], corners[2]])
            continue
        p.append(dio.box(f'{name}_{tag}Plate', (Wd - 0.13, 0.006, 0.11), P(0, L - 0.135, f + s * 0.0022), plate,
                         bevel=0.002, rot=rot, segments=1))
        p.append(dio.box(f'{name}_{tag}PlateText', (Wd - 0.26, 0.003, 0.032), P(0, L - 0.135, f + s * 0.0052), chalk,
                         bevel=0, rot=rot))
        rnd = random.Random(7 if s < 0 else 8)
        p.append(dio.box(f'{name}_{tag}Rule', (Wd - 0.2, 0.003, 0.006), P(0, L - 0.215, f + s * 0.0008), chalk,
                         bevel=0, rot=rot))
        for k in range(5):
            z = L - 0.255 - k * 0.085
            ln = rnd.uniform(0.16, 0.29)
            p.append(dio.box(f'{name}_{tag}Line{k}', (ln, 0.003, 0.014), P(-Wd / 2 + 0.07 + ln / 2, z, f + s * 0.0008),
                             chalk, bevel=0, rot=rot))
            p.append(dio.box(f'{name}_{tag}Price{k}', (0.065, 0.003, 0.014), P(Wd / 2 - 0.1, z, f + s * 0.0008), chalk,
                             bevel=0, rot=rot))
    for sx in (-1, 1):
        p.append(dio.cyl(f'{name}_Hinge{sx}', 0.012, 0.06, (sx * 0.19, 0, top.z - 0.014), '#8a949c', verts=10, bevel=0,
                         rot=(0, math.pi / 2, 0)))
        a, b = Vector(stiles[(-1, sx)]), Vector(stiles[(1, sx)])
        mid = (a + b) / 2 - Vector((0, 0, 0.025))                        # the spreader sags a little
        p.append(dio.tube(f'{name}_Spread{sx}', [tuple(a), tuple(mid), tuple(b)], 0.0045, '#8a949c', smooth=True,
                          sides=6))
    return (dio.assemble(p, name), pictures) if picture else dio.assemble(p, name)


def chair_stack(name, n=4):
    """Plastic chairs stacked by a pillar at closing time: each sits 6 cm higher and a little wider than the one under
    it, its legs just outside the lower chair's (no faces in the same place, so nothing flickers)."""
    colors = ('#d0402f', '#d0402f', '#c23b2c', '#d0402f', '#2f62b8')
    parts = []
    for k in range(n):
        c = dio.plastic_chair(f'{name}_C{k}', (0, 0, 0), 0.0, colors[k % len(colors)])
        s = 1.0 + 0.03 * k
        # each a little further back and turned a degree or so: the nested legs are parallel tubes a few mm apart,
        # and straight above each other some of their faces would share a plane (asset-qa z-fighting)
        c.data.transform(Matrix.Translation((0, 0.022 * k, 0.06 * k)) @ Matrix.Rotation(math.radians(1.2 * (-1) ** k * (k > 0)), 4, 'Z')
                         @ Matrix.Diagonal((s, s, 1.0, 1.0)))
        parts.append(c)
    return dio.assemble(parts, name)


def _crate(name, color, bottles=False, seed=0):
    """A plastic bottle crate (0.46 x 0.32 x 0.27 m): banded walls with open windows between the slats, corner posts,
    a hand-hold under the rim of each short side; with bottles, ten empty brown bottles (two places empty)."""
    Lx, Ly, H, w = 0.46, 0.32, 0.27, 0.014
    p = []

    def B(nm, size, loc, bevel=0.0):
        # only the rims and posts, which catch the light, are bevelled (blender-game-optimization: no bevels on thin
        # slats nobody sees round)
        p.append(dio.box(f'{name}_{nm}', size, loc, color, bevel=bevel, segments=1))
    # Every band ends inside the corner posts (they never overlap each other), sits 2 mm inside the posts' faces,
    # the slats are thinner than the bands and run into them, and the posts stand 3 mm proud: no two faces share a
    # plane (asset-qa's z-fighting check).
    inset = 0.002
    B('Base', (Lx - 0.01, Ly - 0.01, 0.012), (0, 0, 0.018))
    for sy in (-1, 1):
        y = sy * (Ly / 2 - w / 2 - inset)
        B(f'LowL{sy}', (Lx - 0.05, w, 0.05), (0, y, 0.025))
        B(f'MidL{sy}', (Lx - 0.05, w, 0.022), (0, y, 0.15))
        B(f'TopL{sy}', (Lx - 0.05, w + 0.003, 0.04), (0, y, H - 0.02), 0.003)
        for i in range(1, 4):
            B(f'SlatL{sy}{i}', (0.022, w * 0.7, 0.2), (-Lx / 2 + i * Lx / 4, y, 0.14))
    for sx in (-1, 1):
        x = sx * (Lx / 2 - w / 2 - inset)
        B(f'LowS{sx}', (w, Ly - 0.05, 0.05), (x, 0, 0.025))
        B(f'MidS{sx}', (w, Ly - 0.05, 0.022), (x, 0, 0.15))
        B(f'SlatS{sx}', (w * 0.7, 0.022, 0.12), (x, 0, 0.1))
        hold = (Ly - 0.13) / 2
        for sy in (-1, 1):
            B(f'Hold{sx}{sy}', (w * 0.8, hold - 0.02, 0.075), (x, sy * (Ly / 2 - 0.02 - (hold - 0.02) / 2), 0.195))
        B(f'Rim{sx}', (w + 0.003, Ly - 0.05, 0.04), (x, 0, H - 0.02), 0.003)
        for sy in (-1, 1):
            B(f'Post{sx}{sy}', (0.03, 0.03, H + 0.003), (sx * (Lx / 2 - 0.015), sy * (Ly / 2 - 0.015), (H + 0.003) / 2),
              0.003)
    if bottles:
        rnd = random.Random(seed)
        prof = [(0, 0), (0.025, 0), (0.0285, 0.006), (0.0285, 0.135), (0.024, 0.16), (0.013, 0.19), (0.0115, 0.212),
                (0.0132, 0.216), (0.0132, 0.226), (0.009, 0.227), (0, 0.224)]
        skip = set(rnd.sample(range(12), 2))
        tones = ('#5a3a1f', '#6b4423', '#4e3420', '#5a3a1f', '#3f6b45')
        pitch_x, pitch_y = (Lx - 2 * w) / 4, (Ly - 2 * w) / 3
        for i in range(4):
            for j in range(3):
                k = i * 3 + j
                if k in skip:
                    continue
                x = -Lx / 2 + w + pitch_x * (i + 0.5)
                y = -Ly / 2 + w + pitch_y * (j + 0.5)
                p.append(dio.lathe(f'{name}_Bottle{k}', prof, rnd.choice(tones), loc=(x, y, 0.024), segs=10, angle=50))
    return dio.assemble(p, name)


def crates(name):
    """Two crates by the kopitiam's pillar: an empty red one, a yellow one of empties on top, turned a little."""
    lo = _crate(name + '_Low', '#b8392f')
    hi = _crate(name + '_High', '#e2b23a', bottles=True, seed=3)
    hi.data.transform(Matrix.Translation((0.015, -0.01, 0.27 - 0.001)) @ Matrix.Rotation(math.radians(5), 4, 'Z'))
    return dio.assemble([lo, hi], name)


def gas_tank(name):
    """A 14 kg LPG cylinder (tong gas) beside the kopitiam's stall: foot ring, a white band, a guard collar with two
    hand-holds, the valve and regulator, and its hose running into the stall's cabinet (local +y, 0.32 m away)."""
    body = '#b8483a'
    prof = [(0, 0.04), (0.12, 0.04), (0.15, 0.055), (0.16, 0.09), (0.16, 0.3), (0.16, 0.36), (0.16, 0.44),
            (0.155, 0.475), (0.13, 0.51), (0.085, 0.535), (0.03, 0.545), (0, 0.546)]
    b = dio.lathe(f'{name}_Body', prof, body, segs=24, angle=40)
    paint_faces(b, lambda f: 0.3 < f.center.z < 0.36, '#e8e4dc')
    p = [b, dio.lathe(f'{name}_Foot', [(0.135, 0.0), (0.152, 0.0), (0.152, 0.06), (0.135, 0.06)], body, segs=24)]
    collar = dio.lathe(f'{name}_Collar', [(0.088, 0.52), (0.098, 0.52), (0.098, 0.655), (0.088, 0.655)], body, segs=24)
    dio.cut(collar, dio.cutter_box((0.07, 0.4, 0.05), (0, 0, 0.612)))
    p.append(collar)
    p.append(dio.torus(f'{name}_Lip', 0.093, 0.0075, (0, 0, 0.655), body, rot=(0, 0, 0), segs=(24, 6)))
    p.append(dio.cyl(f'{name}_Valve', 0.018, 0.06, (0, 0, 0.57), '#b8953a', verts=12, bevel=0))
    p.append(dio.cyl(f'{name}_Outlet', 0.009, 0.05, (0.025, 0, 0.585), '#b8953a', verts=8, bevel=0,
                     rot=(0, math.pi / 2, 0)))
    p.append(dio.cyl(f'{name}_Reg', 0.03, 0.035, (0.065, 0, 0.585), '#d8d6cf', verts=16, bevel=0.004, segments=1,
                     rot=(0, math.pi / 2, 0)))
    p.append(dio.cyl(f'{name}_RegKnob', 0.012, 0.02, (0.065, 0, 0.62), '#2b2b2b', verts=10, bevel=0))
    hose = [(0.083, 0, 0.585), (0.13, 0.01, 0.56), (0.165, 0.08, 0.35), (0.155, 0.18, 0.07), (0.13, 0.26, 0.035),
            (0.11, 0.33, 0.12), (0.1, 0.36, 0.3)]
    p.append(dio.tube(f'{name}_Hose', hose, 0.008, '#2e2e2e', smooth=True, sides=8))
    return dio.assemble(p, name)


def pail(name, color='#3b7fc4'):
    """A plastic pail (baldi) with a rolled rim and its wire handle fallen against the side."""
    outer = [(0, 0), (0.115, 0), (0.12, 0.008), (0.15, 0.26), (0.153, 0.27)]
    p = [dio.lathe(f'{name}_Body', dio.shell(outer, 0.006), color, segs=28)]
    p.append(dio.torus(f'{name}_Rim', 0.154, 0.007, (0, 0, 0.272), color, rot=(0, 0, 0), segs=(28, 6)))
    for sx in (-1, 1):
        p.append(dio.cyl(f'{name}_Ear{sx}', 0.012, 0.02, (sx * 0.152, 0, 0.245), color, verts=8, bevel=0,
                         rot=(0, math.pi / 2, 0)))
    tilt = math.radians(122)                                   # hangs down the outside, resting on the wall
    arc = []
    for k in range(13):
        phi = math.pi * k / 12
        v = Matrix.Rotation(tilt, 3, 'X') @ Vector((0.162 * math.cos(phi), 0, 0.17 * math.sin(phi)))
        arc.append(tuple(v + Vector((0, 0, 0.245))))
    p.append(dio.tube(f'{name}_Handle', arc, 0.0035, '#cfd2d4', sides=6))
    return dio.assemble(p, name)


def hose_corner(name, g):
    """A tap on the side of Shop3's arcade pillar (its +x face at x 2.51, y 7.04-7.46) with a green garden hose running
    down and round into a flat coil on the arcade floor (height g). Built in place (world coordinates). The tap stands
    11 cm off the pillar so the hose drops clear of the pillar's plinth (x 2.02-2.58, 0.57 m tall)."""
    fx, fy, tz, out = 2.51, 7.25, g + 0.55, 0.11
    steel, red = '#b8b8b2', '#c8453b'
    p = [dio.box(f'{name}_Plate', (0.012, 0.07, 0.07), (fx + 0.004, fy, tz), '#cfd2d4', bevel=0.002, segments=1),
         dio.cyl(f'{name}_Pipe', 0.011, out, (fx + out / 2, fy, tz), steel, verts=10, bevel=0, rot=(0, math.pi / 2, 0)),
         dio.cyl(f'{name}_Body', 0.016, 0.04, (fx + out, fy, tz + 0.004), steel, verts=12, bevel=0),
         dio.cyl(f'{name}_Stem', 0.004, 0.03, (fx + out, fy, tz + 0.035), steel, verts=6, bevel=0),
         dio.box(f'{name}_Handle', (0.008, 0.05, 0.008), (fx + out, fy, tz + 0.05), red, bevel=0),
         dio.cyl(f'{name}_Spout', 0.009, 0.035, (fx + out, fy, tz - 0.03), steel, verts=10, bevel=0),
         dio.cyl(f'{name}_Coupling', 0.015, 0.03, (fx + out, fy, tz - 0.06), '#e0a52e', verts=10, bevel=0)]
    cx, cy, rh = 2.97, 7.72, 0.0125
    sx, sy = fx + out, fy
    end = math.atan2(sy - cy, sx - cx)
    turns, r0, r1, n = 3.3, 0.12, 0.27, 60
    pts = []
    for i in range(n + 1):
        t = i / n
        a = end - turns * 2 * math.pi * (1 - t)
        r = r0 + (r1 - r0) * t
        pts.append((cx + r * math.cos(a), cy + r * math.sin(a), g + rh + 0.001))
    ex, ey = pts[-1][0], pts[-1][1]
    lead = dio.rounded([(ex, ey, g + rh + 0.001), (ex + (sx - ex) * 0.55, ey + (sy - ey) * 0.55, g + rh + 0.001),
                        (sx + 0.03, sy, g + 0.06), (sx, sy, tz - 0.065)], 0.08, steps=5)
    p.append(dio.tube(f'{name}_Hose', pts + lead[1:], rh, '#3f8f4a', sides=8))
    return dio.join(p, name, apply=True)


def broom(name, lean):
    """A penyapu lidi: about 34 dried palm-leaf ribs gathered and tied with red raffia, fanning out at the foot; leaning
    `lean` degrees with its top toward +y (onto a wall)."""
    rnd = random.Random(11)
    p = []
    tie_z, top_z = 0.78, 1.02
    for i in range(34):
        a = rnd.uniform(0, 2 * math.pi)
        rr = math.sqrt(rnd.random())
        top = (0.016 * rr * math.cos(a), 0.016 * rr * math.sin(a), top_z + rnd.uniform(-0.035, 0.03))
        tie_lo = (0.021 * rr * math.cos(a), 0.021 * rr * math.sin(a), tie_z - 0.012)
        tie_hi = (0.021 * rr * math.cos(a), 0.021 * rr * math.sin(a), tie_z + 0.012)
        foot = (0.12 * rr * math.cos(a), 0.07 * rr * math.sin(a), rnd.uniform(0.0, 0.025))
        # the two halves of a rib overlap inside the raffia tie, so their end caps don't lie in one plane (asset-qa)
        p.append(dio.limb(f'{name}_S{i}a', tie_lo, top, 0.0034, 0.0028, '#c9a86a', verts=4))
        p.append(dio.limb(f'{name}_S{i}b', foot, tie_hi, 0.0024, 0.0034, '#cdb07a', verts=4))
    p.append(dio.cyl(f'{name}_Tie', 0.028, 0.05, (0, 0, tie_z), '#c8453b', verts=12, bevel=0))
    p.append(dio.cyl(f'{name}_Tie2', 0.021, 0.025, (0, 0, tie_z + 0.14), '#c8453b', verts=10, bevel=0))
    o = dio.assemble(p, name)
    o.data.transform(Matrix.Rotation(-math.radians(lean), 4, 'X'))
    zmin = min(v.co.z for v in o.data.vertices)
    o.data.transform(Matrix.Translation((0, 0, -zmin)))
    return o


def dustpan(name, color='#e0a52e'):
    """A plastic dustpan (penyodok): a flat pan, a back wall and sloping side walls, and a short handle."""
    # the walls stand on the pan (bottom 3 mm up) and 2 mm in from its edges: no shared faces (asset-qa)
    p = [dio.box(f'{name}_Pan', (0.25, 0.2, 0.006), (0, 0, 0.003), color, bevel=0.002, segments=1),
         dio.box(f'{name}_Back', (0.246, 0.008, 0.075), (0, 0.094, 0.0405), color, bevel=0.002, segments=1)]
    for sx in (-1, 1):
        p.append(tri_prism(f'{name}_Side{sx}', sx * 0.119, -0.098, 0.092, 0.072, 0.008, color, z0=0.003))
    p.append(dio.tube(f'{name}_Grip', dio.rounded([(0, 0.098, 0.055), (0, 0.15, 0.085), (0, 0.24, 0.1)], 0.05),
                      0.011, color, sides=10))
    return dio.assemble(p, name)


def helmet(name):
    """An open-face motorcycle helmet: a shell (solid, 6 mm thick) with a red centre stripe, a black rim and a short
    peak at the front (-y). The rim's underside is at z 0."""
    bpy.ops.mesh.primitive_uv_sphere_add(segments=24, ring_count=12, radius=0.13, location=(0, 0, 0))
    s = bpy.context.active_object
    s.name = f'{name}_Shell'
    bm = bmesh.new()
    bm.from_mesh(s.data)
    bmesh.ops.delete(bm, geom=[v for v in bm.verts if v.co.z < -0.005], context='VERTS')
    bm.to_mesh(s.data)
    bm.free()
    s.scale = (1.0, 1.12, 0.92)
    dio.select_only(s)
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    dio.finish(s, '#efede6', bevel=0, angle=60)
    paint_faces(s, lambda f: abs(f.center.x) < 0.024, '#c8453b')
    m = s.modifiers.new('Shell', 'SOLIDIFY')
    m.thickness = 0.006
    m.offset = -1.0
    rim = dio.torus(f'{name}_Rim', 0.128, 0.009, (0, 0, 0.0), '#2b2b2b', rot=(0, 0, 0), segs=(32, 6))
    rim.data.transform(Matrix.Diagonal((1.0, 1.12, 1.0, 1.0)))
    peak = dio.box(f'{name}_Peak', (0.15, 0.06, 0.007), (0, -0.152, 0.028), '#2b2b2b', bevel=0.002, segments=1,
                   rot=(math.radians(-18), 0, 0))
    o = dio.assemble([s, rim, peak], name)
    zmin = min(v.co.z for v in o.data.vertices)
    o.data.transform(Matrix.Translation((0, 0, -zmin)))
    return o


# ------------------------------------------------------------------------------------------------ rubbish bits
def flat_cardboard(name, w=0.55, l=0.78, seed=0, color='#c8a26b'):
    """A box broken down flat: two halves either side of the fold, four end flaps with their cut gaps, parcel tape down
    the seam and a printed mark; bowed a little at the edges (it never lies quite flat)."""
    th, fl, gap = 0.005, 0.14, 0.004
    body_l = l - 2 * (fl + gap)
    p = []
    for k, sx in enumerate((-1, 1)):
        p.append(dio.box(f'{name}_Half{k}', (w / 2 - 0.002, body_l, th), (sx * w / 4, 0, th / 2), color, bevel=0.0015,
                         segments=1))
        for sy in (-1, 1):
            p.append(dio.box(f'{name}_Flap{k}{sy}', (w / 2 - gap, fl, th), (sx * w / 4, sy * (body_l / 2 + gap + fl / 2),
                                                                             th / 2), color, bevel=0.0015, segments=1))
    # tape and print stand 2 mm proud of the board (closer, the two surfaces can flicker: asset-qa)
    p.append(dio.box(f'{name}_Tape', (0.048, l * 0.84, 0.0024), (0, 0, th + 0.0009), '#b5864a', bevel=0))
    rnd = random.Random(seed)
    p.append(dio.box(f'{name}_Print', (0.1, 0.07, 0.0024), (w * 0.22 * rnd.choice((-1, 1)), body_l * 0.2, th + 0.0009),
                     '#4a3a2c', bevel=0))
    o = dio.assemble(p, name)
    W(o, 'cardboard', seed, 0.8, cuts=0.1)     # grime needs vertices; 10 cm apart is enough at this size
    for v in o.data.vertices:
        v.co.z += 0.012 * (abs(v.co.x) / (w / 2)) ** 2 + 0.006 * (abs(v.co.y) / (l / 2)) ** 3
    return o


def cardboard_pair(name, seed=0):
    """Two flattened boxes dropped one on the other."""
    a = flat_cardboard(name + '_A', 0.55, 0.78, seed)
    b = flat_cardboard(name + '_B', 0.46, 0.66, seed + 1, color='#bf975f')
    b.data.transform(Matrix.Translation((0.04, -0.03, 0.0135)) @ Matrix.Rotation(math.radians(17), 4, 'Z'))
    return dio.assemble([a, b], name)


def newspaper_bundle(name, seed=0):
    """Old newspapers stacked and tied with red raffia both ways, knotted on top; the top paper's front page shows its
    masthead, a headline, a photo and columns."""
    rnd = random.Random(seed)
    Wd, L, t = 0.29, 0.40, 0.011
    tones = ('#e9e5d9', '#dfdacd', '#e6e0d0', '#d9d4c6')
    p, z = [], 0.0
    last = None
    for k in range(9):
        dx, dy, a = rnd.uniform(-0.008, 0.008), rnd.uniform(-0.008, 0.008), rnd.uniform(-0.035, 0.035)
        p.append(dio.box(f'{name}_P{k}', (Wd, L, t), (dx, dy, z + t / 2), tones[k % 4], bevel=0.002, rot=(0, 0, a),
                         segments=1))
        last = (dx, dy, a, z + t)
        z += t * 0.97
    dx, dy, a, ztop = last
    R = Matrix.Rotation(a, 3, 'Z')

    def on_top(nm, size, x, y, col):
        c = R @ Vector((x, y, 0)) + Vector((dx, dy, ztop + 0.0009))       # 2 mm proud (asset-qa)
        p.append(dio.box(f'{name}_{nm}', (size[0], size[1], 0.0024), tuple(c), col, bevel=0, rot=(0, 0, a)))
    on_top('Mast', (0.22, 0.026), 0, 0.165, '#c8453b')
    on_top('Head', (0.24, 0.02), 0, 0.125, '#3a3a3a')
    on_top('Photo', (0.11, 0.085), -0.06, 0.055, '#7d8a96')
    for k in range(6):
        on_top(f'ColA{k}', (0.1, 0.006), 0.07, 0.085 - k * 0.016, '#8f8c84')
        on_top(f'ColB{k}', (0.24, 0.006), 0, -0.01 - k * 0.016 * 1.3, '#8f8c84')
    hx, hy, h = Wd / 2 + 0.006, L / 2 + 0.006, ztop + 0.002
    raffia = '#c8453b'
    loop_x = dio.rounded([(0, -hy, h), (0, -hy, 0.0015), (0, hy, 0.0015), (0, hy, h), (0, -hy, h)], 0.012, steps=3)
    loop_y = dio.rounded([(-hx, 0, h), (-hx, 0, 0.0015), (hx, 0, 0.0015), (hx, 0, h), (-hx, 0, h)], 0.012, steps=3)
    p.append(dio.tube(f'{name}_TieX', loop_x, 0.0028, raffia, sides=6, caps=False))
    p.append(dio.tube(f'{name}_TieY', loop_y, 0.0028, raffia, sides=6, caps=False))
    p.append(dio.ball(f'{name}_Knot', 0.01, (0, 0, h + 0.004), raffia, scale=(1.2, 1.0, 0.6), segs=10))
    for k, (ex, ey) in enumerate(((0.05, 0.03), (-0.03, 0.055))):
        p.append(dio.limb(f'{name}_End{k}', (0, 0, h + 0.004), (ex, ey, h + 0.002), 0.0028, 0.0022, raffia, verts=6))
    o = dio.assemble(p, name)
    W(o, 'paper', seed, 0.7, cuts=0.0)
    return o


def crushed_can(name, color, seed=0):
    """A drink can pinched flat in the middle with a dent, its ends silver, a pale band near the top, the ring-pull
    on its lid; lying on its side."""
    rnd = random.Random(seed)
    bpy.ops.mesh.primitive_cylinder_add(vertices=16, radius=0.033, depth=0.115, location=(0, 0, 0))
    o = bpy.context.active_object
    o.name = name + '_Body'
    bm = bmesh.new()
    bm.from_mesh(o.data)
    for z in (-0.045, -0.02, 0.0, 0.02, 0.04):
        bmesh.ops.bisect_plane(bm, geom=bm.verts[:] + bm.edges[:] + bm.faces[:], plane_co=(0, 0, z),
                               plane_no=(0, 0, 1))
    dent = Vector((rnd.uniform(-1, 1), rnd.uniform(-1, 1), 0)).normalized() * 0.033
    dent.z = rnd.uniform(-0.015, 0.015)
    for v in bm.verts:
        k = max(0.0, 1 - (abs(v.co.z) / 0.0575) ** 2)
        v.co.x *= 1 - 0.34 * k
        v.co.y *= 1 + 0.12 * k
        d = (v.co - dent).length
        if d < 0.028 and abs(v.co.z) < 0.05:
            v.co -= Vector((v.co.x, v.co.y, 0)).normalized() * 0.008 * (1 - d / 0.028)
    bm.to_mesh(o.data)
    bm.free()
    dio.finish(o, color, bevel=0, angle=45)
    paint_faces(o, lambda f: abs(f.normal.z) > 0.9, '#c9ccd0')
    paint_faces(o, lambda f: abs(f.normal.z) <= 0.9 and 0.02 < f.center.z < 0.04, '#f2efe8')
    tab = dio.box(name + '_Tab', (0.012, 0.022, 0.0016), (0, 0.008, 0.0578), '#c9ccd0', bevel=0)
    o = dio.assemble([o, tab], name)
    W(o, 'metal', seed, 0.6, cuts=0.0)
    return lay_down(o)


def pet_bottle(name, label='#2f62b8', cap='#2f62b8', body='#d6e6ee', seed=0):
    """An empty 500 ml PET bottle, a little squashed, its label band and cap; lying on its side."""
    prof = [(0, 0), (0.022, 0), (0.03, 0.006), (0.034, 0.016), (0.034, 0.09), (0.034, 0.15), (0.034, 0.165),
            (0.028, 0.195), (0.017, 0.214), (0.0145, 0.218), (0.0145, 0.232), (0, 0.232)]
    b = dio.lathe(f'{name}_Body', prof, body, segs=16, angle=50)
    paint_faces(b, lambda f: 0.09 < f.center.z < 0.15, label)
    p = [b, dio.cyl(f'{name}_Cap', 0.016, 0.02, (0, 0, 0.24), cap, verts=12, bevel=0),
         dio.cyl(f'{name}_Ring', 0.019, 0.003, (0, 0, 0.2195), cap, verts=12, bevel=0)]
    o = dio.assemble(p, name)
    W(o, 'plastic', seed, 0.6, cuts=0.0)
    return lay_down(o, squash_y=0.8)


def glass_bottle(name, color='#6b4423', seed=0):
    """An empty glass bottle (soy sauce, beer) with a paper label; lying on its side."""
    prof = [(0, 0), (0.03, 0), (0.034, 0.006), (0.035, 0.05), (0.035, 0.12), (0.035, 0.17), (0.03, 0.2), (0.016, 0.24),
            (0.0135, 0.275), (0.0155, 0.282), (0.0155, 0.29), (0.009, 0.291), (0, 0.288)]
    b = dio.lathe(f'{name}_Body', prof, color, segs=16, angle=50)
    paint_faces(b, lambda f: 0.05 < f.center.z < 0.12, '#efe4c8')
    W(b, 'plastic', seed, 0.5, cuts=0.0)
    return lay_down(dio.assemble([b], name))


def flyer(name, seed=0, head='#3b7fc4', block='#e2b23a'):
    """An A4 flyer dropped on the ground: a coloured header, a picture block and lines of text, one corner curling up."""
    rnd = random.Random(seed)
    Wd, L = 0.21, 0.297
    bpy.ops.mesh.primitive_grid_add(x_subdivisions=8, y_subdivisions=12, size=1, location=(0, 0, 0))
    o = bpy.context.active_object
    o.name = name + '_Sheet'
    o.scale = (Wd, L, 1)
    dio.select_only(o)
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    dio.finish(o, '#f2efe8', bevel=0, smooth=False)
    cell = L / 12
    paint_faces(o, lambda f: f.center.y > L * 0.3, head)
    paint_faces(o, lambda f: -0.01 < f.center.y < L * 0.27 and f.center.x < 0.0, block)
    paint_faces(o, lambda f: f.center.y < -0.03 and abs(f.center.x) < Wd * 0.4 and int((f.center.y + L / 2) / cell) % 2,
                '#a8a49a')
    ph = rnd.uniform(0, math.tau)
    for v in o.data.vertices:
        u = (v.co.x + Wd / 2) / Wd
        q = (v.co.y + L / 2) / L
        v.co.z = 0.024 * max(0.0, u - 0.68) ** 2 / 0.1 + 0.0025 * (1 + math.sin(q * math.tau + ph)) + 0.001
    m = o.modifiers.new('Thick', 'SOLIDIFY')
    m.thickness = 0.0012
    o = dio.assemble([o], name)
    W(o, 'paper', seed, 0.5, cuts=0.0)
    zmin = min(v.co.z for v in o.data.vertices)
    o.data.transform(Matrix.Translation((0, 0, -zmin)))
    return o


def paper_ball(name, r=0.045, seed=0, color='#ece7da'):
    """A sheet of paper crumpled into a ball (80 triangles, flat faces)."""
    rnd = random.Random(seed)
    bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=2, radius=r, location=(0, 0, 0))
    o = bpy.context.active_object
    o.name = name
    for v in o.data.vertices:
        v.co *= rnd.uniform(0.74, 1.08)
    dio.finish(o, color, bevel=0, smooth=False)
    o.data.transform(Matrix.Translation((0, 0, -min(v.co.z for v in o.data.vertices))))
    return o


def drink_cup(name, color='#e8e2d4', band='#d0503c', seed=0):
    """A takeaway iced-drink cup on its side, its lid on, the straw bent."""
    b = dio.lathe(f'{name}_Body', [(0, 0), (0.028, 0), (0.031, 0.045), (0.036, 0.09), (0.04, 0.125), (0, 0.125)], color,
                  segs=14, angle=50)
    paint_faces(b, lambda f: 0.045 < f.center.z < 0.09, band)
    p = [b, dio.cyl(f'{name}_Lid', 0.043, 0.009, (0, 0, 0.128), '#f4f1ea', verts=14, bevel=0),
         dio.tube(f'{name}_Straw', [(0.008, 0, 0.12), (0.012, 0, 0.175), (0.036, 0, 0.196)], 0.0038, band, sides=5)]
    o = dio.assemble(p, name)
    W(o, 'paper', seed, 0.5, cuts=0.0)
    return lay_down(o)


# -------------------------------------------------------------------------------------------------- placement
def put(o, x, y, rot, sink=0.003):
    """Turn o (built at the origin) by rot about z and set it down at (x, y) on the floor under its footprint."""
    vs = [v.co for v in o.data.vertices]
    zmin = min(v.z for v in vs)
    low = [v for v in vs if v.z < zmin + 0.012]
    R = Matrix.Rotation(rot, 3, 'Z')
    pts = [R @ v for v in low]
    pick = [min(pts, key=lambda p: p.x), max(pts, key=lambda p: p.x), min(pts, key=lambda p: p.y),
            max(pts, key=lambda p: p.y), min(pts, key=lambda p: p.x + p.y), max(pts, key=lambda p: p.x + p.y),
            min(pts, key=lambda p: p.x - p.y), max(pts, key=lambda p: p.x - p.y), Vector((0, 0, 0))]
    hs = [floor_z(x + p.x, y + p.y) for p in pick]
    hs = [h for h in hs if h is not None]
    z = (max(hs) if hs else 0.0) - zmin - sink
    o.matrix_world = Matrix.Translation((x, y, z)) @ Matrix.Rotation(rot, 4, 'Z')
    bpy.context.view_layer.update()
    return max(hs) - min(hs) if hs else 0.0


def clashes(o, allow=()):
    return [c for c in dio.clash_report([o.name]) if not (allow and c[1].startswith(allow))]


def place(o, x, y, rot_deg, rnd, turn=12.0, nudge=0.05, allow=(), tries=8, sink=0.003):
    """Seeded turn and nudge, then set down; if it touches anything, try again with a growing nudge."""
    dr = rnd.uniform(-turn, turn)
    dx, dy = rnd.uniform(-nudge, nudge), rnd.uniform(-nudge, nudge)
    found = []
    for k in range(tries):
        if k:
            a = rnd.uniform(0, math.tau)
            dx, dy = math.cos(a) * 0.06 * k, math.sin(a) * 0.06 * k
        uneven = put(o, x + dx, y + dy, math.radians(rot_deg + dr), sink)
        found = clashes(o, allow)
        if not found:
            break
    return dict(at=(round(x + dx, 3), round(y + dy, 3)), turn=round(rot_deg + dr, 1), tries=k + 1,
                uneven=round(uneven, 4), clashes=found)


def place_helmet(o, scooter='Det_Scooter1', rot_deg=35.0):
    """Rest the helmet on the scooter's seat: the seat is found by casting rays down over the scooter (flat, upward
    surfaces 0.8-1.1 m up); the helmet sits there tilted with the seat."""
    sc = bpy.data.objects[scooter]
    dg = bpy.context.evaluated_depsgraph_get()
    pts = [sc.matrix_world @ Vector(c) for c in sc.bound_box]
    lo = Vector((min(p.x for p in pts), min(p.y for p in pts), 0))
    hi = Vector((max(p.x for p in pts), max(p.y for p in pts), 0))
    hits = []
    for i in range(25):
        for j in range(25):
            x = lo.x + (hi.x - lo.x) * i / 24
            y = lo.y + (hi.y - lo.y) * j / 24
            ok, loc, nrm, _i, ob, _m = bpy.context.scene.ray_cast(dg, Vector((x, y, 3)), Vector((0, 0, -1)))
            if ok and ob == sc and nrm.z > 0.93 and 0.8 < loc.z < 1.1:
                hits.append((loc.copy(), nrm.copy()))
    if not hits:
        return dict(error='no seat found')
    c = sum((h[0] for h in hits), Vector()) / len(hits)
    n = sum((h[1] for h in hits), Vector()).normalized()
    q = n.to_track_quat('Z', 'Y')
    o.matrix_world = (Matrix.Translation(c - n * 0.003) @ q.to_matrix().to_4x4() @
                      Matrix.Rotation(math.radians(rot_deg), 4, 'Z'))
    bpy.context.view_layer.update()
    return dict(at=tuple(round(v, 3) for v in c), seat_points=len(hits), clashes=clashes(o, (scooter,)))


def lean_broom(name, pillar='Shop5_Pillar1', x=11.47, lean=13.0):
    """The broom leans on the pillar's front face (toward the street, -y) with its top just touching it."""
    pl = bpy.data.objects[pillar]
    face_y = min((pl.matrix_world @ Vector(c)).y for c in pl.bound_box)
    o = broom(name, lean)
    vs = [v.co for v in o.data.vertices]
    reach = max(v.y for v in vs)                     # how far the top leans past the foot's middle
    W(o, 'paper', 4, 0.55, cuts=0.0)
    g = floor_z(x, face_y - reach)
    o.matrix_world = Matrix.Translation((x, face_y - reach + 0.002, g - 0.003))
    bpy.context.view_layer.update()
    dio.mark_leaning(o, (x, face_y, g + max(v.z for v in vs)))
    return o, dict(at=(x, round(face_y - reach, 3)), clashes=clashes(o, (pillar,)))


# what goes where: (builder, name, x, y, turn in degrees, weathering (profile, strength) or None, extra place() args)
# x, y in the menu town's frame (x along the street, +y toward the shophouses; Unity (x, z) = (-x, -y))
LIVED_IN = [
    (a_frame, 'Clutter_AFrame', -12.02, 4.5, 15.0, ('cardboard', 0.45), {}),
    (chair_stack, 'Clutter_ChairStack', -10.95, 7.64, 80.0, ('plastic', 0.45), dict(turn=6.0, nudge=0.02)),
    (crates, 'Clutter_Crates', -7.48, 7.8, 8.0, ('plastic', 0.6), dict(turn=6.0, nudge=0.03)),
    (gas_tank, 'Clutter_GasTank', -9.85, 8.3, 0.0, ('metal', 0.7), dict(turn=0.0, nudge=0.0, allow=('Kopi_Stall',))),
    (pail, 'Clutter_Pail', 2.97, 6.86, 0.0, ('plastic', 0.5), {}),
    (dustpan, 'Clutter_Dustpan', 11.97, 6.72, 25.0, ('plastic', 0.55), {}),
]
TIDY = [
    # Campus bus stop (litter pile x 9.5-12.6, y -9.8 to -6.5; the shelter from y -4.2): what students drop
    (flyer, 'Tidy_Campus_Flyer0', 11.55, -5.6, 30.0, None, dict(kw=dict(seed=1))),
    (flyer, 'Tidy_Campus_Flyer1', 12.2, -5.25, -50.0, None, dict(kw=dict(seed=2, head='#2f8a4f', block='#c8453b'))),
    (crushed_can, 'Tidy_Campus_Can', 13.35, -6.25, 70.0, None, dict(kw=dict(color='#c8453b', seed=3))),
    (pet_bottle, 'Tidy_Campus_Bottle', 10.45, -5.45, 120.0, None, dict(kw=dict(seed=4))),
    (paper_ball, 'Tidy_Campus_Ball0', 8.35, -5.2, 0.0, None, dict(kw=dict(seed=21))),
    (drink_cup, 'Tidy_Campus_Cup0', 8.8, -9.9, 15.0, None, dict(kw=dict(seed=22, band='#3b7fc4'))),
    (paper_ball, 'Tidy_Campus_Ball1', 14.2, -8.1, 0.0, None, dict(kw=dict(seed=23, color='#e6d9a8'))),
    (crushed_can, 'Tidy_Campus_Can1', 7.3, -7.4, 200.0, None, dict(kw=dict(color='#2f62b8', seed=24))),
    (flyer, 'Tidy_Campus_Flyer2', 6.4, -4.7, 75.0, None, dict(kw=dict(seed=25, head='#e2b23a', block='#3b7fc4'))),
    # The house (pile x -6.1 to -2.7, y 4.0-7.2; the far pavement ends at y 6.4, where the arcade floor steps up)
    (newspaper_bundle, 'Tidy_Kitchen_Papers', -2.0, 6.0, 12.0, None, dict(kw=dict(seed=5))),
    (flat_cardboard, 'Tidy_Kitchen_Box', -6.95, 4.6, 20.0, None, dict(kw=dict(w=0.38, l=0.52, seed=6))),
    (pet_bottle, 'Tidy_Kitchen_Bottle', -2.3, 4.55, 40.0, None,
     dict(kw=dict(label='#c8453b', cap='#e2b23a', seed=7))),
    (drink_cup, 'Tidy_Kitchen_Cup0', -7.9, 5.6, 100.0, None, dict(kw=dict(seed=31))),
    (paper_ball, 'Tidy_Kitchen_Ball0', -1.1, 4.7, 0.0, None, dict(kw=dict(seed=32))),
    (paper_ball, 'Tidy_Kitchen_Ball1', -7.7, 4.2, 0.0, None, dict(kw=dict(seed=33, color='#dfe6ea'))),
    (glass_bottle, 'Tidy_Kitchen_Glass', -0.7, 5.8, 65.0, None, dict(kw=dict(seed=34))),
    (crushed_can, 'Tidy_Kitchen_Can', 0.9, 4.5, 20.0, None, dict(kw=dict(color='#e2b23a', seed=35))),
    # Community yard (pile x -12.7 to -9.3, y -10.5 to -6.7; the khemah from y -6.95)
    (crushed_can, 'Tidy_GotongRoyong_Can0', -8.75, -7.4, 20.0, None, dict(kw=dict(color='#3f8f4a', seed=8))),
    (crushed_can, 'Tidy_GotongRoyong_Can1', -8.95, -9.7, 140.0, None, dict(kw=dict(color='#c8453b', seed=9))),
    (pet_bottle, 'Tidy_GotongRoyong_Bottle', -13.3, -8.6, 60.0, None, dict(kw=dict(seed=10))),
    (flat_cardboard, 'Tidy_GotongRoyong_Box', -13.45, -6.15, 10.0, None, dict(kw=dict(w=0.48, l=0.66, seed=11))),
    (drink_cup, 'Tidy_GotongRoyong_Cup0', -7.7, -8.9, 200.0, None, dict(kw=dict(seed=41, band='#2f8a4f'))),
    (paper_ball, 'Tidy_GotongRoyong_Ball0', -14.2, -9.9, 0.0, None, dict(kw=dict(seed=42))),
    (paper_ball, 'Tidy_GotongRoyong_Ball1', -7.4, -6.0, 0.0, None, dict(kw=dict(seed=43, color='#e6d9a8'))),
    (pet_bottle, 'Tidy_GotongRoyong_Bottle1', -10.4, -11.7, 170.0, None,
     dict(kw=dict(label='#2f8a4f', cap='#2f8a4f', seed=44))),
    (crushed_can, 'Tidy_GotongRoyong_Can2', -6.4, -4.6, 60.0, None, dict(kw=dict(color='#e08a2c', seed=45))),
    # Recycling corner at the hedge kerb (cage x -1.3 to 1.45, y -12.8 to -10.95; pile round (3.9, -9.9)):
    # recyclables left outside the cage
    (cardboard_pair, 'Tidy_Challenge_Boxes', -2.15, -11.35, 82.0, None, dict(kw=dict(seed=12))),
    (newspaper_bundle, 'Tidy_Challenge_Papers', -2.05, -12.4, -15.0, None, dict(kw=dict(seed=13))),
    (glass_bottle, 'Tidy_Challenge_Glass0', -1.75, -10.6, 30.0, None, dict(kw=dict(color='#6b4423', seed=14))),
    (glass_bottle, 'Tidy_Challenge_Glass1', -2.45, -10.35, 105.0, None, dict(kw=dict(color='#3f7a4a', seed=15))),
    (drink_cup, 'Tidy_Challenge_Cup0', 6.0, -9.3, 40.0, None, dict(kw=dict(seed=51, band='#8a4a9a'))),
    (paper_ball, 'Tidy_Challenge_Ball0', 2.1, -8.9, 0.0, None, dict(kw=dict(seed=52))),
    (crushed_can, 'Tidy_Challenge_Can', 5.4, -11.5, 110.0, None, dict(kw=dict(color='#3f8f4a', seed=53))),
    (pet_bottle, 'Tidy_Challenge_Bottle', 2.3, -5.3, 95.0, None, dict(kw=dict(seed=54))),
]


def clear():
    """Remove what an earlier run made (Clutter_* and Tidy_* objects and their meshes)."""
    n = 0
    for o in list(bpy.data.objects):
        if o.name.startswith(('Clutter_', 'Tidy_')):
            me = o.data
            bpy.data.objects.remove(o, do_unlink=True)
            if me is not None and me.users == 0:
                bpy.data.meshes.remove(me)
            n += 1
    return n


def build():
    removed = clear()
    rnd = random.Random(SEED)
    out = {'removed': removed}
    for fn, name, x, y, turn, wx, extra in LIVED_IN + TIDY:
        extra = dict(extra)
        kw = extra.pop('kw', {})
        o = fn(name, **kw)
        if wx:
            W(o, wx[0], len(out), wx[1], cuts=0.0)
        to_collection(o, 'Tidy' if name.startswith('Tidy_') else 'Clutter')
        r = place(o, x, y, turn, rnd, **extra)
        r['tris'] = tris(o)
        out[name] = r
    # the pieces placed against something
    o = hose_corner('Clutter_HoseCorner', floor_z(2.97, 7.72))
    W(o, 'plastic', 90, 0.4, cuts=0.0)
    to_collection(o, 'Clutter')
    out[o.name] = dict(tris=tris(o), clashes=clashes(o, ('Shop3_Pillar1',)))
    o, r = lean_broom('Clutter_Broom')
    to_collection(o, 'Clutter')
    r['tris'] = tris(o)
    out[o.name] = r
    o = helmet('Clutter_Helmet')
    W(o, 'plastic', 91, 0.3, cuts=0.0)
    to_collection(o, 'Clutter')
    r = place_helmet(o)
    r['tris'] = tris(o)
    out[o.name] = r
    out['total_tris'] = sum(tris(o) for o in bpy.data.objects if o.name.startswith(('Clutter_', 'Tidy_')))
    return out


def add_rubbish(ref=()):
    """23 Dec 2026 (D126): lays down the rubbish bits of TIDY that aren't in the scene yet, the rest stays as it is.
    ref: objects of the walkable town brought in only for the clash checks."""
    rnd, out = random.Random(SEED + 1), {}
    for fn, name, x, y, turn, _wx, extra in TIDY:
        if name in bpy.data.objects:
            continue
        extra = dict(extra)
        o = fn(name, **extra.pop('kw', {}))
        to_collection(o, 'Tidy')
        out[name] = dict(place(o, x, y, turn, rnd, **extra), tris=tris(o))
    return out


# ------------------------------------------------------------------------------------------------------ export
SPOT_OF = {'Campus': 'Tidy_Campus', 'Kitchen': 'Tidy_Kitchen', 'GotongRoyong': 'Tidy_GotongRoyong',
           'Challenge': 'Tidy_Challenge'}


def export_tidy(path=TIDY_OUT):
    """Town_Tidy.fbx: one object per spot (Tidy_Campus, ...) joined from its rubbish bits, in the menu town's frame
    (placed at the town rig's origin in Unity it sits on the town; TownTool moves each under its spot's Mess)."""
    dg = bpy.context.evaluated_depsgraph_get()
    coll = bpy.data.collections.new('ExportTmp')
    bpy.context.scene.collection.children.link(coll)
    final, renamed = [], []
    for spot, out_name in SPOT_OF.items():
        parts = [o for o in bpy.data.objects if o.type == 'MESH' and o.name.startswith(out_name + '_')]
        copies = []
        for o in parts:
            me = bpy.data.meshes.new_from_object(o.evaluated_get(dg), preserve_all_data_layers=True, depsgraph=dg)
            c = bpy.data.objects.new(o.name + '__x', me)
            c.matrix_world = o.matrix_world.copy()
            coll.objects.link(c)
            copies.append(c)
        if copies:
            j = dio.join(copies, out_name + '__new')
            final.append((j, out_name))
    bpy.ops.object.select_all(action='DESELECT')
    for j, out_name in final:
        j.name = out_name
        j.select_set(True)
    bpy.context.view_layer.objects.active = final[0][0]
    os.makedirs(os.path.dirname(path), exist_ok=True)
    kw = dict(filepath=path, use_selection=True, object_types={"MESH"}, apply_unit_scale=True,
              apply_scale_options="FBX_SCALE_UNITS", axis_forward="-Z", axis_up="Y", use_mesh_modifiers=True,
              mesh_smooth_type="FACE", bake_space_transform=False, add_leaf_bones=False, use_custom_props=False,
              use_triangles=True)
    try:
        bpy.ops.export_scene.fbx(colors_type="SRGB", **kw)
    except TypeError:
        bpy.ops.export_scene.fbx(**kw)
    report = {n: tris(j) for j, n in final}
    for j, _ in final:
        me = j.data
        bpy.data.objects.remove(j, do_unlink=True)
        if me.users == 0:
            bpy.data.meshes.remove(me)
    bpy.data.collections.remove(coll)
    return path, os.path.getsize(path), report
