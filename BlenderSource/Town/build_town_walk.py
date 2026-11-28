"""Town_Walk (28 Nov 2026, Iteration 51): the pieces the walking camera needs round the menu town.

The menu town (Diorama_Menu.blend) was built for the main menu's far shot. The walkable town (D76) looks at it from a
fixed camera above and behind the player, which shows what that shot never did: the ends of the shophouse row and the
back edge of the near pavement, where the world stopped. This file adds, in the menu town's own coordinates (x along
the street, +y toward the shophouses, z up; in Unity (x, z) = (-x, -y)):
  - Walk_Row:   three more shophouse units at each end of the row (copies of units 1-3 and 4-6, repainted), so the
                street carries on past the walking area;
  - Walk_Edge:  a kerb, a grass verge, a clipped hedge with flowers and bollards along the near pavement's
                back edge (y -13), which frame the bottom of the picture;
  - Walk_Trees / Walk_Grass: trees at both ends of the street (in the border fog) and grass clumps on the verge, from
                "Free Low Poly Forest" by purepoly (CC BY 4.0, Assets/ThirdParty/free-low-poly-forest/SOURCE.md): six
                meshes only, the palette texture baked into vertex colours (28 Nov 2026, the developer's suggestion);
  - Spot_Tape:  traffic cones with yellow-and-black barrier tape round a locked spot (placed under each spot in Unity,
                shown while it is locked; built at the origin).
None of it is seen by the main menu's camera shots (they all look toward +y from in front of it).

Run in Blender 4.4 through the Blender MCP:
    exec(open(r"D:/Recreo/Recreo/BlenderSource/Town/build_town_walk.py", encoding="utf-8").read()); build(); export_walk()
"""
import bpy, math, random, os, sys, importlib.util
from mathutils import Vector

spec = importlib.util.spec_from_file_location("dio", r"D:/Recreo/Recreo/BlenderSource/Dioramas/dio_kit.py")
dio = importlib.util.module_from_spec(spec)
sys.modules["dio"] = dio
spec.loader.exec_module(dio)
dio.LOD = 'low'

MENU = r"D:/Recreo/Recreo/BlenderSource/Dioramas/Diorama_Menu.blend"
OUT_BLEND = r"D:/Recreo/Recreo/BlenderSource/Town/Town_Walk.blend"
OUT_DIR = r"D:/Recreo/Recreo/Assets/_Project/Art/Models/Town"

PAVE_TOP = 0.18          # the near pavement's top
EDGE_Y = -13.0           # the near pavement's back edge
GROUND_TOP = 0.03        # the verge, just above the menu town's wide ground (z 0)
UNIT = 4.6               # one shophouse unit's width


def _move_to(obj, coll_name):
    c = dio.collection(coll_name)
    for u in list(obj.users_collection):
        u.objects.unlink(obj)
    c.objects.link(obj)
    return obj


# ---------------------------------------------------------------------------------------------- the row's ends
ROW_COLOURS = ['#e9c7a0', '#c4d9c8', '#d8b9c9', '#c9d0e8', '#efe0b2', '#b9d6e6']


def build_row():
    """Six units: units 1-3 moved to x 25.3..39.1 and units 4-6 to x -39.1..-25.3, each with its awning, the walls
    repainted so the copies don't repeat the row's colours."""
    wanted = [f'Shop{k}_' for k in (1, 2, 3, 4, 5, 6)]
    awnings = {f'Awn_Shop{k}' for k in (1, 2, 3, 4, 5, 6)}
    with bpy.data.libraries.load(MENU, link=False) as (src, dst):
        dst.objects = [n for n in src.objects if any(n.startswith(p) for p in wanted) or n in awnings]
    made = []
    for o in dst.objects:
        if o is None:
            continue
        k = int(o.name[len('Awn_Shop'):]) if o.name.startswith('Awn_Shop') else int(o.name[4:o.name.index('_')])
        dx = 36.8 if k <= 3 else -41.4
        o.location.x += dx
        o.name = 'Row_' + o.name
        bpy.context.scene.collection.objects.link(o)
        _move_to(o, 'Row')
        if o.name.endswith('_Upper'):
            dio.paint(o, dio.col(ROW_COLOURS[(k - 1) % len(ROW_COLOURS)]))
        made.append(o)
    return made


# ---------------------------------------------------------------------------------------------- the back edge
def build_edge(x0=-46.0, x1=46.0):
    parts, leaves = [], []
    rnd = random.Random(51)
    length = x1 - x0
    cx = (x0 + x1) / 2
    # kerb stones along the pavement's edge (a row of granite blocks, a little proud of the paving)
    n = int(length / 1.0)
    for i in range(n):
        x = x0 + (i + 0.5) * length / n
        parts.append(dio.box(f'Edge_Kerb{i}', (length / n - 0.02, 0.22, 0.3), (x, EDGE_Y - 0.11, 0.15),
                             '#b9b4aa' if i % 2 else '#c4bfb5', bevel=0.02, segments=1))
    # the grass verge behind it, a little below the paving, in tiles of slightly different greens
    parts.append(dio.lawn_skin('Edge_Verge', (length, 4.6), (cx, EDGE_Y - 0.22 - 2.3), GROUND_TOP,
                               ('#6fa851', '#78b15a', '#679f4b'), seed=51, cell=1.0))
    # a clipped hedge on the verge with gaps (Ixora, red flowers on top), 0.9 m tall
    y_h = EDGE_Y - 1.0
    x = x0 + 1.0
    k = 0
    while x < x1 - 3.0:
        seg = rnd.uniform(5.0, 7.5)
        seg = min(seg, x1 - 1.0 - x)
        hx = x + seg / 2
        parts.append(dio.box(f'Edge_HedgeBed{k}', (seg + 0.3, 1.2, 0.2), (hx, y_h, GROUND_TOP + 0.1), '#8a7a66', bevel=0.03))
        leaves.append(dio.box(f'Edge_Hedge{k}', (seg, 0.95, 0.8), (hx, y_h, GROUND_TOP + 0.2 + 0.4), '#3f7f45', bevel=0.18, segments=2,
                              mat='DIO_Foliage', angle=60))
        for j in range(int(seg * 2.2)):
            fx = x + 0.2 + rnd.uniform(0, seg - 0.4)
            fy = y_h + rnd.uniform(-0.35, 0.35)
            leaves.append(dio.blob(f'Edge_Flower{k}_{j}', rnd.uniform(0.11, 0.16), (fx, fy, GROUND_TOP + 1.0),
                                   rnd.choice(['#d8402f', '#e0533a', '#c93a2c']), subdiv=1, noise=0.15, seed=k * 100 + j))
        for j in range(int(seg * 1.2)):           # a few darker bumps so the top isn't a flat slab
            fx = x + 0.3 + rnd.uniform(0, seg - 0.6)
            leaves.append(dio.blob(f'Edge_Bump{k}_{j}', rnd.uniform(0.25, 0.35), (fx, y_h + rnd.uniform(-0.2, 0.2), GROUND_TOP + 0.92),
                                   '#356f3c', subdiv=1, noise=0.2, seed=k * 300 + j, scale=(1.4, 1, 0.6)))
        x += seg + rnd.uniform(1.6, 2.4)             # a gap
        k += 1
    # (no lamp posts here: on the verge they stood between the walking camera and the spots, 28 Nov 2026)
    # short concrete bollards along the kerb, two by two
    for i, bx in enumerate(range(int(x0) + 2, int(x1) - 1, 7)):
        for d in (-0.4, 0.4):
            parts.append(dio.cyl(f'Edge_Bollard{i}_{d > 0:d}', 0.12, 0.7, (bx + d, EDGE_Y - 0.45, GROUND_TOP + 0.35),
                                 '#d9d4c8', verts=12, bevel=0.03))
            parts.append(dio.cyl(f'Edge_BollardBand{i}_{d > 0:d}', 0.125, 0.08, (bx + d, EDGE_Y - 0.45, GROUND_TOP + 0.55),
                                 '#2c2c2c', verts=12, bevel=0))
    for o in parts + leaves:
        _move_to(o, 'Edge')
    for o in list(dio.collection().objects):        # the lamps' joined poles stay in dio's collection
        if o.name.startswith('Edge_'):
            _move_to(o, 'Edge')
    edge = bpy.data.collections['Edge'].objects
    return [o for o in edge if o not in leaves], leaves


# ---------------------------------------------------------------------------------------------- the locked spot's tape
def build_tape(half=2.1, height=0.62):
    """Four traffic cones at the corners of a square (2 x half wide) joined by yellow-and-black barrier tape."""
    parts = []
    corners = [(-half, -half), (half, -half), (half, half), (-half, half)]
    for i, (x, y) in enumerate(corners):
        parts.append(dio.box(f'Tape_ConeBase{i}', (0.42, 0.42, 0.05), (x, y, 0.025), '#2b2b2b', bevel=0.015))
        parts.append(dio.cyl(f'Tape_Cone{i}', 0.17, height - 0.05, (x, y, 0.05 + (height - 0.05) / 2), '#f0662a',
                             verts=16, r2=0.035, bevel=0))
        parts.append(dio.cyl(f'Tape_ConeBand{i}', 0.118, 0.09, (x, y, 0.05 + (height - 0.05) * 0.45), '#f4f4f0',
                             verts=16, r2=0.1, bevel=0))
    seg = 0.24
    for i in range(4):
        (ax, ay), (bx, by) = corners[i], corners[(i + 1) % 4]
        a, b = Vector((ax, ay, height - 0.08)), Vector((bx, by, height - 0.08))
        n = max(2, int((b - a).length / seg))
        d = (b - a) / n
        sag = 0.06
        for j in range(n):
            p0, p1 = a + d * j, a + d * (j + 1)
            t = (j + 0.5) / n
            mid = (p0 + p1) / 2 - Vector((0, 0, sag * 4 * t * (1 - t)))
            o = dio.box(f'Tape_Strip{i}_{j}', (d.length + 0.005, 0.012, 0.075), mid, '#f2c418' if j % 2 else '#1f1f1f',
                        bevel=0, rot=(0, 0, math.atan2(d.y, d.x)))
            parts.append(o)
    tape = dio.join(parts, 'Spot_Tape', apply=True)   # apply: each part keeps only its own bevel
    dio.set_origin(tape, Vector((0, 0, 0)))            # its pivot in the middle of the square, on the ground
    _move_to(tape, 'Tape')
    return tape


# ---------------------------------------------------------------------------------------------- trees and grass (purepoly)
FOREST_FBX = r"D:/Recreo/Recreo/Assets/ThirdParty/free-low-poly-forest/source/Mining_Pack_Free.fbx"
FOREST_PALETTE = r"D:/Recreo/Recreo/Assets/ThirdParty/free-low-poly-forest/textures/PP_Color_Palette.png"
FOREST_KEEP = ('PP_Tree_02.001', 'PP_Tree_10.001', 'PP_Birch_Tree_05.001', 'PP_Birch_Tree_06.001',
               'PP_Grass_11.001', 'PP_Grass_15.001')


def _lin(c):
    return c / 12.92 if c <= 0.04045 else ((c + 0.055) / 1.055) ** 2.4


def _forest_sources():
    """The six clean meshes of "Free Low Poly Forest" by purepoly (CC BY 4.0), imported once into a hidden collection
    'ForestSrc', each at 1:1 scale with its origin at the middle of its base and the palette texture baked into the
    vertex colours (the Diorama shader reads vertex colours, not textures). The rest of the creator's scene is removed."""
    src = bpy.data.collections.get('ForestSrc')
    if src and len(src.objects) == len(FOREST_KEEP):
        return {o.name[len('Src_'):]: o for o in src.objects}
    before = set(bpy.data.objects)
    bpy.ops.import_scene.fbx(filepath=FOREST_FBX)
    new = [o for o in bpy.data.objects if o not in before]
    keep = [o for o in new if o.name in FOREST_KEEP and o.type == 'MESH']
    keep_mw = {o.name: o.matrix_world.copy() for o in keep}
    for o in new:
        if o not in keep:
            bpy.data.objects.remove(o, do_unlink=True)
    for me in [m for m in bpy.data.meshes if m.users == 0]:
        bpy.data.meshes.remove(me)
    img = bpy.data.images.load(FOREST_PALETTE, check_existing=True)
    w, h = img.size
    px = list(img.pixels)
    out = {}
    for o in keep:
        mw = keep_mw[o.name]
        o.parent = None
        o.data = o.data.copy()
        o.data.transform(mw)                      # the import's scale and rotation, baked into the mesh
        o.matrix_world.identity()
        me = o.data
        xs = [v.co.x for v in me.vertices]
        ys = [v.co.y for v in me.vertices]
        zs = [v.co.z for v in me.vertices]
        base = Vector(((min(xs) + max(xs)) / 2, (min(ys) + max(ys)) / 2, min(zs)))
        for v in me.vertices:
            v.co -= base
        if 'Col' not in me.color_attributes:
            me.color_attributes.new('Col', 'BYTE_COLOR', 'CORNER')
        ca = me.color_attributes['Col']
        uv = me.uv_layers.active.data
        for li in range(len(me.loops)):
            u, v = uv[li].uv
            x = min(w - 1, max(0, int(u % 1.0 * w)))
            y = min(h - 1, max(0, int(v % 1.0 * h)))
            i = (y * w + x) * 4
            ca.data[li].color = (_lin(px[i]), _lin(px[i + 1]), _lin(px[i + 2]), 1.0)
        me.color_attributes.active_color = ca
        me.materials.clear()
        me.materials.append(dio.material('DIO_Grass' if 'Grass' in o.name else 'DIO_Foliage'))
        key = o.name.replace('.001', '')
        o.name = 'Src_' + key
        _move_to(o, 'ForestSrc')
        o.hide_set(True)
        o.hide_render = True
        out[key] = o
    return out


def _plant(src, name, x, y, z, rot, scale, coll):
    o = src.copy()                                 # shares the source's mesh (joined at export)
    o.name = name
    o.location = (x, y, z)
    o.rotation_euler = (0, 0, rot)
    o.scale = (scale, scale, scale)
    bpy.context.scene.collection.objects.link(o)
    _move_to(o, coll)
    o.hide_set(False)
    o.hide_render = False
    return o


def add_forest():
    """Trees at both ends of the street, where the border fog takes over (|x| 28-41; the walking camera sees them fade
    into the fog), and clumps of grass in the hedge's gaps and on the verge (the bottom of the picture). Safe to run
    again: the 'Forest' collection is rebuilt."""
    srcs = _forest_sources()
    old = bpy.data.collections.get('Forest')
    if old:
        for o in list(old.objects):
            bpy.data.objects.remove(o, do_unlink=True)
    rnd = random.Random(77)
    trees = ['PP_Tree_02', 'PP_Tree_10', 'PP_Tree_02', 'PP_Birch_Tree_05', 'PP_Tree_10', 'PP_Birch_Tree_06']
    # on the near pavement past the walking area (y -12..-4), and one past the shophouse row's last unit (x 39.1)
    spots = [(29.0, -9.5), (32.5, -5.0), (35.5, -11.0), (38.5, -6.5), (41.5, -10.0), (42.0, 8.5)]
    k = 0
    for side in (-1, 1):
        for i, (x, y) in enumerate(spots):
            t = trees[(i + (side > 0)) % len(trees)]
            _plant(srcs[t], f'Forest_Tree{k}', side * x, y, PAVE_TOP if y < 0 else 0.22, rnd.uniform(0, math.tau),
                   rnd.uniform(0.85, 1.1), 'Forest')
            k += 1
    # grass clumps: in the hedge's gaps (found from the hedge pieces) and along the verge behind it
    hedges = sorted((o for o in bpy.data.collections['Edge'].objects
                     if o.name.startswith('Edge_Hedge') and not o.name.startswith('Edge_HedgeBed')),
                    key=lambda o: o.location.x)
    gaps = []
    for a, b in zip(hedges, hedges[1:]):
        ax = a.location.x + a.dimensions.x / 2
        bx = b.location.x - b.dimensions.x / 2
        if bx - ax > 0.6:
            gaps.append((ax, bx))
    g = 0
    for ax, bx in gaps:
        for j in range(3):
            _plant(srcs['PP_Grass_11' if j % 2 else 'PP_Grass_15'], f'Forest_Grass{g}', rnd.uniform(ax + 0.2, bx - 0.2),
                   EDGE_Y - 1.0 + rnd.uniform(-0.5, 0.5), GROUND_TOP, rnd.uniform(0, math.tau), rnd.uniform(1.6, 2.4),
                   'Forest')
            g += 1
    for j in range(10):           # few: behind the hedge the camera barely sees the verge
        _plant(srcs['PP_Grass_15' if j % 2 else 'PP_Grass_11'], f'Forest_Grass{g}', rnd.uniform(-30, 30),
               rnd.uniform(EDGE_Y - 2.0, EDGE_Y - 4.2), GROUND_TOP, rnd.uniform(0, math.tau), rnd.uniform(1.4, 2.2),
               'Forest')
        g += 1
    return dict(trees=k, grass=g, gaps=len(gaps))


# ---------------------------------------------------------------------------------------------- landmarks (Iteration 52)
# One landmark per spot (28 Nov 2026, the developer: "Landmarks next"), so each place reads as what its card says from
# the walking camera: Campus Bus Stop (Level 1), The House (Level 2), Community Yard (Level 3), Recycling Corner
# (Challenge). Each is one object (Landmark_*) in the menu town's coordinates, standing behind its spot (toward the
# street, +y), and an obstacle on the walking area in Unity. Ground: the near pavement 0.18, the shophouses' arcade 0.28.
NEAR_TOP = 0.18
ARCADE_TOP = 0.28
BIN_COLOURS = ['#3a7bd5', '#f08a24', '#9a6a3a', '#8a8f96']   # Paper, Plastic & Metal, Glass, General Waste


def _landmark(parts, name):
    o = dio.join(parts, name, apply=True)
    _move_to(o, 'Landmarks')
    return o


def bus_stop():
    """Campus Bus Stop (spot at x 11, y -8): a steel bus shelter at the kerb (x 10.2-13.6, y -4.05 to -2.55; Lamp1 is
    at x 9.5, the street tree's pit from x 15.2), its bench facing the road, a recycling poster on its back panel (the
    side the walking camera sees), and a blue bus-stop sign with a white bus."""
    g = NEAR_TOP
    x0, x1, yb, yf = 10.2, 13.6, -4.05, -2.55        # yb: the back (pavement side); yf: the road side
    cx, w, d = (x0 + x1) / 2, x1 - x0, yf - yb
    frame = '#2f6f8f'
    p = []
    for x in (x0 + 0.06, x1 - 0.06):
        p.append(dio.box(f'Bus_PostB{x:.1f}', (0.08, 0.08, 2.6), (x, yb + 0.06, g + 1.3), frame, bevel=0.01, segments=1))
        p.append(dio.box(f'Bus_PostF{x:.1f}', (0.08, 0.08, 2.45), (x, yf - 0.06, g + 1.225), frame, bevel=0.01, segments=1))
    p.append(dio.box('Bus_Roof', (w + 0.4, d + 0.45, 0.07), (cx, (yb + yf) / 2 + 0.1, g + 2.58), '#8fc7c9', bevel=0.02,
                     segments=1, rot=(-math.atan2(0.15, d), 0, 0)))
    p.append(dio.box('Bus_RoofEdge', (w + 0.42, 0.06, 0.16), (cx, yf + 0.32, g + 2.46), frame, bevel=0.01, segments=1))
    p.append(dio.box('Bus_BackPanel', (w - 0.3, 0.05, 1.7), (cx, yb + 0.05, g + 1.25), '#dfe8ea', bevel=0))
    px = cx + 0.75
    p.append(dio.box('Bus_PosterFrame', (1.3, 0.07, 1.6), (px, yb + 0.01, g + 1.25), frame, bevel=0.01, segments=1))
    p.append(dio.box('Bus_Poster', (1.16, 0.075, 1.46), (px, yb, g + 1.25), '#2f9a5a', bevel=0))
    for i, c in enumerate(BIN_COLOURS):            # the poster: the four bins and two white lines of "text"
        p.append(dio.box(f'Bus_PosterBin{i}', (0.2, 0.08, 0.3), (px - 0.39 + i * 0.26, yb - 0.01, g + 0.95), c, bevel=0))
    p.append(dio.box('Bus_PosterLine0', (0.9, 0.08, 0.12), (px, yb - 0.01, g + 1.58), '#f4f1ea', bevel=0))
    p.append(dio.box('Bus_PosterLine1', (0.6, 0.08, 0.07), (px, yb - 0.01, g + 1.4), '#f4f1ea', bevel=0))
    p.append(dio.box('Bus_Seat', (w - 0.8, 0.4, 0.05), (cx, yb + 0.4, g + 0.45), '#b8c2c8', bevel=0.01, segments=1))
    for x in (cx - (w - 1.0) / 2, cx + (w - 1.0) / 2):
        p.append(dio.box(f'Bus_SeatLeg{x:.1f}', (0.05, 0.35, 0.45), (x, yb + 0.38, g + 0.225), frame, bevel=0))
    p.append(dio.box('Bus_SidePanel', (0.04, d - 0.25, 1.6), (x0 + 0.06, (yb + yf) / 2, g + 1.2), '#cfe3e6', bevel=0))
    sx, sy = x1 + 0.35, yf + 0.25
    p.append(dio.cyl('Bus_SignPole', 0.04, 2.9, (sx, sy, g + 1.45), '#9aa3a8', verts=10, bevel=0))
    p.append(dio.box('Bus_Sign', (0.55, 0.04, 0.42), (sx, sy, g + 2.62), '#1f5fbf', bevel=0.01, segments=1))
    for side in (-1, 1):                           # a white bus on both faces
        yy = sy + side * 0.026
        p.append(dio.box(f'Bus_Pict{side}', (0.36, 0.01, 0.17), (sx, yy, g + 2.65), '#ffffff', bevel=0))
        p.append(dio.box(f'Bus_PictWin{side}', (0.28, 0.012, 0.055), (sx, yy + side * 0.002, g + 2.68), '#1f5fbf', bevel=0))
        for wx in (-0.11, 0.11):
            p.append(dio.cyl(f'Bus_PictWheel{side}{wx}', 0.035, 0.012, (sx + wx, yy, g + 2.555), '#ffffff', verts=10,
                             bevel=0, rot=(math.pi / 2, 0, 0)))
    return _landmark(p, 'Landmark_BusStop')


def home_front():
    """The House (spot at x -4.5, y 5.6, on the far pavement): shophouse unit 2 lived in as a home. Under its arcade
    (x -6.44 to -2.74 between the pillars, y 7.5-9.4, floor 0.28): a wooden double door with a white grille gate in
    front of the closed shutter, slippers on a doormat, a shoe rack, and a laundry rack (ampaian) with clothes in front
    of the potted plant already there (Pot3, x -3.55)."""
    g = ARCADE_TOP
    cx, front = -4.95, 9.38                         # the door's middle; the shutter's face
    p = []
    p.append(dio.box('Home_DoorFrame', (1.75, 0.08, 2.5), (cx, front - 0.04, g + 1.25), '#6b4a32', bevel=0.01, segments=1))
    for sx in (-1, 1):
        p.append(dio.box(f'Home_Door{sx}', (0.74, 0.06, 2.1), (cx + sx * 0.39, front - 0.1, g + 1.07), '#8a5a3a',
                         bevel=0.01, segments=1))
        for z in (0.55, 1.55):
            p.append(dio.box(f'Home_DoorPanel{sx}_{z}', (0.52, 0.07, 0.7), (cx + sx * 0.39, front - 0.11, g + z),
                             '#7a4e30', bevel=0.01, segments=1))
        p.append(dio.cyl(f'Home_Knob{sx}', 0.025, 0.06, (cx + sx * 0.07, front - 0.16, g + 1.0), '#d8b45a', verts=10,
                         bevel=0, rot=(math.pi / 2, 0, 0)))
    p.append(dio.box('Home_Transom', (1.55, 0.07, 0.28), (cx, front - 0.1, g + 2.3), '#cfe3e6', bevel=0))
    gy = front - 0.25                               # the grille gate (pintu grill), closed
    for nm, z, hz in (('Top', 2.2, 0.05), ('Mid', 1.15, 0.04), ('Bot', 0.08, 0.05)):
        p.append(dio.box(f'Home_Grille{nm}', (1.8, 0.04, hz), (cx, gy, g + z), '#efeadf', bevel=0))
    for i in range(16):
        p.append(dio.box(f'Home_GrilleBar{i}', (0.025, 0.03, 2.12), (cx - 0.86 + i * 0.1147, gy, g + 1.14), '#efeadf',
                         bevel=0))
    p.append(dio.box('Home_Mat', (0.8, 0.5, 0.015), (cx, front - 0.62, g + 0.008), '#7a5a3a', bevel=0))
    for j, c in enumerate(('#3a7bd5', '#e04a3a')):
        for k in (-0.06, 0.06):
            p.append(dio.box(f'Home_Slipper{j}{k}', (0.09, 0.25, 0.025), (cx - 0.2 + j * 0.4 + k, front - 0.66, g + 0.028),
                             c, bevel=0.01, segments=1))
    rx, ry = -6.05, 8.95                            # the shoe rack, left of the door
    for sx in (-1, 1):
        p.append(dio.box(f'Home_RackSide{sx}', (0.03, 0.3, 0.55), (rx + sx * 0.3, ry, g + 0.275), '#8a8f96', bevel=0))
    for z in (0.12, 0.32, 0.52):
        p.append(dio.box(f'Home_RackShelf{z}', (0.62, 0.3, 0.02), (rx, ry, g + z), '#8a8f96', bevel=0))
    rnd = random.Random(52)
    for i, z in enumerate((0.13, 0.33)):
        for j in range(2):
            c = rnd.choice(['#e04a3a', '#3a7bd5', '#f4f1ea', '#2b2b2b', '#f0a83a', '#5aa848'])
            for k in (-0.05, 0.05):
                p.append(dio.box(f'Home_Shoe{i}{j}{k}', (0.09, 0.24, 0.08), (rx - 0.13 + j * 0.26 + k, ry, g + z + 0.05), c,
                                 bevel=0.02, segments=1))
    lx, ly = -3.42, 7.8                             # the laundry rack, in front of the potted plant
    for sx in (-0.45, 0.45):
        p.append(dio.box(f'Home_AmpFoot{sx}', (0.04, 0.45, 0.03), (lx + sx, ly, g + 0.015), '#c8cdd2', bevel=0))
        p.append(dio.cyl(f'Home_AmpPost{sx}', 0.015, 1.3, (lx + sx, ly, g + 0.66), '#c8cdd2', verts=8, bevel=0))
    for yy in (-0.1, 0.1):
        p.append(dio.cyl(f'Home_AmpBar{yy}', 0.012, 0.95, (lx, ly + yy, g + 1.3), '#c8cdd2', verts=8, bevel=0,
                         rot=(0, math.pi / 2, 0)))
    x = lx - 0.44
    for i, (c, wd, h) in enumerate((('#e8d24a', 0.28, 0.55), ('#3a7bd5', 0.3, 0.68), ('#f4f1ea', 0.26, 0.45))):
        p.append(dio.box(f'Home_Cloth{i}', (wd, 0.02, h), (x + wd / 2, ly + (0.1 if i % 2 else -0.1), g + 1.29 - h / 2), c,
                         bevel=0))
        x += wd + 0.03
    return _landmark(p, 'Landmark_Home')


def khemah():
    """Community Yard (spot at x -11, y -9): a gotong-royong canopy (khemah) behind the spot, 3 x 3 m, peak 3.55 m (x -12.5 to -9.5,
    y -6.9 to -3.9; under the street tree's crown, which starts at 4.5 m), a striped valance, a folding table with a
    drinks cooler, bottles and a box of gloves, and three plastic chairs."""
    g = NEAR_TOP
    cx, cy, half, eave, peak = -11.0, -5.4, 1.5, 2.3, 3.55
    p = []
    for sx in (-1, 1):
        for sy in (-1, 1):
            x, y = cx + sx * (half - 0.03), cy + sy * (half - 0.03)
            p.append(dio.cyl(f'Kh_Pole{sx}{sy}', 0.035, eave, (x, y, g + eave / 2), '#d9dde0', verts=10, bevel=0))
            p.append(dio.box(f'Kh_Foot{sx}{sy}', (0.16, 0.16, 0.03), (x, y, g + 0.015), '#9aa3a8', bevel=0))
    bpy.ops.mesh.primitive_cone_add(vertices=4, radius1=half * math.sqrt(2) + 0.06, radius2=0, depth=peak - eave,
                                    location=(cx, cy, g + eave + (peak - eave) / 2), rotation=(0, 0, math.pi / 4))
    roof = bpy.context.active_object
    roof.name = 'Kh_Roof'
    p.append(dio.finish(roof, '#f4f4f0', bevel=0, smooth=False))
    n = 10
    for side in range(4):
        for i in range(n):
            t = (i + 0.5) / n * 2 * half - half
            x, y, rz = ((cx + t, cy - half, 0), (cx + half, cy + t, math.pi / 2),
                        (cx - t, cy + half, 0), (cx - half, cy - t, math.pi / 2))[side]
            p.append(dio.box(f'Kh_Val{side}_{i}', (2 * half / n - 0.01, 0.02, 0.28), (x, y, g + eave - 0.12),
                             '#2f6fc0' if i % 2 else '#f4f4f0', bevel=0, rot=(0, 0, rz)))
    tx, ty = cx + 0.2, cy + 0.6
    p.append(dio.box('Kh_TableTop', (1.8, 0.7, 0.04), (tx, ty, g + 0.74), '#f2f2ee', bevel=0.01, segments=1))
    for sx in (-0.82, 0.82):
        p.append(dio.box(f'Kh_TableLeg{sx}', (0.04, 0.6, 0.72), (tx + sx, ty, g + 0.36), '#7a8288', bevel=0))
    p.append(dio.box('Kh_Cooler', (0.55, 0.38, 0.38), (tx - 0.45, ty, g + 0.76 + 0.19), '#d23b30', bevel=0.03, segments=1))
    p.append(dio.box('Kh_CoolerLid', (0.57, 0.4, 0.07), (tx - 0.45, ty, g + 0.76 + 0.41), '#f4f1ea', bevel=0.02, segments=1))
    for i, c in enumerate(('#3a8fd0', '#e8a020', '#3a8fd0', '#e04a3a', '#2f9a5a')):
        p.append(dio.cyl(f'Kh_Bottle{i}', 0.035, 0.22, (tx + 0.12 + i * 0.11, ty - 0.12, g + 0.76 + 0.11), c, verts=10,
                         bevel=0))
    p.append(dio.box('Kh_GloveBox', (0.3, 0.2, 0.14), (tx + 0.6, ty + 0.15, g + 0.76 + 0.07), '#f0d24a', bevel=0.01,
                     segments=1))
    p.append(dio.plastic_chair('Kh_Chair0', (cx - 0.85, cy - 0.55, g), math.radians(200), '#d0402f'))
    p.append(dio.plastic_chair('Kh_Chair1', (cx + 0.85, cy - 0.65, g), math.radians(160), '#2f62b8'))
    p.append(dio.plastic_chair('Kh_Chair2', (cx - 1.0, cy + 0.55, g), math.radians(110), '#d0402f'))
    return _landmark(p, 'Landmark_Khemah')


def recycling_cage():
    """Recycling Corner (spot at x 2.2, y -6.9): a green wire drop-off cage round the cardboard and bottle crate beside
    the four grouped bins (x 2.85-5.6, y -4.3 to -2.45; the bicycle starts at x 5.9), fine mesh on the back and sides,
    wider bars at the front so its contents show, and a sign board with the four bins' colours."""
    g = NEAR_TOP
    x0, x1, yf, yb, h = 2.85, 5.6, -4.3, -2.45, 1.75
    frame, wire = '#2f8a4f', '#8fa69a'
    xm = (x0 + x1) / 2
    p = []
    for x in (x0, xm, x1):
        for y in (yf, yb):
            if x == xm and y == yb:
                continue
            p.append(dio.box(f'Cage_Post{x:.2f}{y:.2f}', (0.06, 0.06, h), (x, y, g + h / 2), frame, bevel=0))
    for z in (0.08, h):
        p.append(dio.box(f'Cage_RailF{z}', (x1 - x0, 0.05, 0.05), (xm, yf, g + z), frame, bevel=0))
        p.append(dio.box(f'Cage_RailB{z}', (x1 - x0, 0.05, 0.05), (xm, yb, g + z), frame, bevel=0))
        for x in (x0, x1):
            p.append(dio.box(f'Cage_RailS{x:.1f}{z}', (0.05, yb - yf, 0.05), (x, (yf + yb) / 2, g + z), frame, bevel=0))

    def mesh_panel(name, ax, ay, bx, by, step):
        length = math.hypot(bx - ax, by - ay)
        rot = math.atan2(by - ay, bx - ax)
        n = max(2, int(length / step))
        for i in range(1, n):
            t = i / n
            p.append(dio.box(f'{name}V{i}', (0.012, 0.012, h - 0.1), (ax + (bx - ax) * t, ay + (by - ay) * t, g + h / 2),
                             wire, bevel=0))
        for k in range(1, int(h / step)):
            p.append(dio.box(f'{name}H{k}', (length, 0.012, 0.012), ((ax + bx) / 2, (ay + by) / 2, g + k * step), wire,
                             bevel=0, rot=(0, 0, rot)))

    mesh_panel('Cage_Back', x0, yb, x1, yb, 0.15)
    mesh_panel('Cage_L', x0, yf, x0, yb, 0.15)
    mesh_panel('Cage_R', x1, yf, x1, yb, 0.15)
    mesh_panel('Cage_Front', x0, yf, x1, yf, 0.34)
    p.append(dio.box('Cage_Roof', (x1 - x0 + 0.2, yb - yf + 0.25, 0.04), (xm, (yf + yb) / 2, g + h + 0.06), frame,
                     bevel=0.01, segments=1))
    p.append(dio.box('Cage_SignBoard', (1.8, 0.05, 0.42), (xm, yf - 0.04, g + h + 0.32), '#f4f1ea', bevel=0.01, segments=1))
    for i, c in enumerate(BIN_COLOURS):
        p.append(dio.box(f'Cage_SignBin{i}', (0.22, 0.055, 0.22), (xm - 0.5 + i * 0.33, yf - 0.07, g + h + 0.32), c,
                         bevel=0))
    return _landmark(p, 'Landmark_Cage')


def add_landmarks():
    """Builds (or rebuilds: the 'Landmarks' collection is emptied first) the four landmarks."""
    old = bpy.data.collections.get('Landmarks')
    if old:
        for o in list(old.objects):
            bpy.data.objects.remove(o, do_unlink=True)
    made = [bus_stop(), home_front(), khemah(), recycling_cage()]
    return {o.name: sum(len(pl.vertices) - 2 for pl in o.data.polygons) for o in made}


# ---------------------------------------------------------------------------------------------- build, save, export
def build():
    # save under the new name first, so the menu town's file (open until now) can never be overwritten by this build
    bpy.ops.wm.save_as_mainfile(filepath=OUT_BLEND, compress=True)
    dio.clear_scene()
    row = build_row()
    edge, leaves = build_edge()
    tape = build_tape()
    add_forest()
    add_landmarks()
    bpy.ops.wm.save_as_mainfile(filepath=OUT_BLEND, compress=True)
    return dict(row=len(row), edge=len(edge), leaves=len(leaves), tape=tape.name, tris=dio.triangles())


def _export_group(objs, name, dg, coll):
    if not objs:
        return None
    copies = []
    for o in objs:
        me = bpy.data.meshes.new_from_object(o.evaluated_get(dg), preserve_all_data_layers=True, depsgraph=dg)
        c = bpy.data.objects.new(o.name + '__x', me)
        c.matrix_world = o.matrix_world.copy()
        coll.objects.link(c)
        copies.append(c)
    return dio.join(copies, name)


def export_walk():
    # the copies take the final names: move the originals' names aside meanwhile (else Unity gets "Spot_Tape.001")
    renamed = []
    for o in bpy.data.objects:
        if o.name == 'Spot_Tape' or o.name.startswith('Landmark_'):
            renamed.append((o, o.name))
            o.name = o.name + '__orig'
    try:
        return _export_walk()
    finally:
        for o, n in renamed:
            o.name = n


def _export_walk():
    """Town_Walk.fbx: Walk_Row (solid), Walk_Edge (solid), Walk_EdgeLeaves (foliage), Spot_Tape (at the origin).
    Same axes and scale as the menu town's FBX, so it sits on it when placed at the town rig's origin."""
    dg = bpy.context.evaluated_depsgraph_get()
    coll = bpy.data.collections.new('ExportTmp')
    bpy.context.scene.collection.children.link(coll)
    mesh = lambda c: [o for o in bpy.data.collections[c].objects if o.type == 'MESH']
    by_mat = lambda objs, m: [o for o in objs if o.data.materials and o.data.materials[0].name == m]
    row, edge, tape = mesh('Row'), mesh('Edge'), mesh('Tape')
    forest = mesh('Forest') if bpy.data.collections.get('Forest') else []
    # the row's two ends are separate objects, so Unity skips drawing the end the camera isn't looking at
    left = [o for o in row if o.matrix_world.translation.x < 0 or o.location.x < 0]
    right = [o for o in row if o not in left]
    final = [_export_group(by_mat(left, 'DIO_Solid'), 'Walk_RowLeft', dg, coll),
             _export_group(by_mat(right, 'DIO_Solid'), 'Walk_RowRight', dg, coll),
             _export_group(by_mat(edge, 'DIO_Solid'), 'Walk_Edge', dg, coll),
             _export_group(by_mat(edge, 'DIO_Glow'), 'Walk_EdgeGlow', dg, coll),
             _export_group(by_mat(edge, 'DIO_Foliage'), 'Walk_EdgeLeaves', dg, coll),
             _export_group(tape, 'Spot_Tape', dg, coll)]
    final.append(_export_group([o for o in forest if 'Tree' in o.name and o.location.x < 0], 'Walk_TreesLeft', dg, coll))
    final.append(_export_group([o for o in forest if 'Tree' in o.name and o.location.x >= 0], 'Walk_TreesRight', dg, coll))
    final.append(_export_group([o for o in forest if 'Grass' in o.name], 'Walk_Grass', dg, coll))
    final.append(_export_group(by_mat(left, 'DIO_Glow'), 'Walk_RowLeftGlow', dg, coll))
    final.append(_export_group(by_mat(right, 'DIO_Glow'), 'Walk_RowRightGlow', dg, coll))
    # each landmark its own object (an obstacle on the walking area in Unity; drawn only when in view)
    if bpy.data.collections.get('Landmarks'):
        for o in mesh('Landmarks'):
            final.append(_export_group([o], o.name.replace('__orig', ''), dg, coll))
    final = [c for c in final if c is not None]
    bpy.ops.object.select_all(action='DESELECT')
    for c in final:
        c.select_set(True)
    bpy.context.view_layer.objects.active = final[0]
    os.makedirs(OUT_DIR, exist_ok=True)
    path = os.path.join(OUT_DIR, 'Town_Walk.fbx')
    kw = dict(filepath=path, use_selection=True, object_types={'MESH'}, apply_unit_scale=True,
              apply_scale_options='FBX_SCALE_UNITS', axis_forward='-Z', axis_up='Y', use_mesh_modifiers=True,
              mesh_smooth_type='FACE', bake_space_transform=False, add_leaf_bones=False, use_custom_props=False,
              use_triangles=True)
    try:
        bpy.ops.export_scene.fbx(colors_type='SRGB', **kw)
    except TypeError:
        bpy.ops.export_scene.fbx(**kw)
    tris = {c.name: sum(len(p.vertices) - 2 for p in c.data.polygons) for c in final}
    for c in list(coll.objects):
        me = c.data
        bpy.data.objects.remove(c, do_unlink=True)
        if me and me.users == 0:
            bpy.data.meshes.remove(me)
    bpy.data.collections.remove(coll)
    return path, os.path.getsize(path), tris
