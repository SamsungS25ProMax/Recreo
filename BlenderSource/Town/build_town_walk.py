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
import bpy, bmesh, math, random, os, sys, importlib.util
from mathutils import Vector, Matrix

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
    # a clipped Ixora hedge in concrete planters, with gaps, and bollards on the verge in front of it: hedge v2
    # (30 Nov 2026, Iteration 57; the first boxes and red blobs are described there)
    p2, l2 = build_hedge()
    parts += p2
    leaves += l2
    # (no lamp posts here: on the verge they stood between the walking camera and the spots, 28 Nov 2026)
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


# ---------------------------------------------------------------------------------------------- hedge v2 (Iteration 57)
# 30 Nov 2026, the developer: "Bush look ugly and less detailed, the pillar thing also overlap with it. Fix it and use
# blender skills for proper asset". The first hedge (Iteration 51) was a bevelled box on a brown slab, with red
# icosphere blobs (22-32 cm, like red rocks) and darker blobs (like green rocks) on top, and the bollards stood half
# on the slab. Now, after the blender-* skills (core, workflow-recipes, stylized-npr, asset-qa):
#   - a concrete planter (a rim with a soil bed inside, grime at its foot) instead of the slab;
#   - the hedge a clipped Ixora: a rounded box, voxel-remeshed, its surface pushed out into leaf clumps (Voronoi cells,
#     a crease between clumps), coloured per clump (greens, darker creases, lighter tops, a little new growth, dark at
#     the foot) and then decimated to the budget; the Diorama shader reads vertex colours only, so all of it is in 'Col';
#   - Ixora flower heads as they grow: flattish domes of small four-petal florets with a paler eye, 11-15 cm across,
#     in clusters, each sitting in a rosette of four leaves that lie on the hedge's surface (ray cast onto it);
#   - a few fallen petals on the soil;
#   - the bollards turned with a domed top and the black band painted in, on the verge between the kerb and the
#     planters (15 cm clear of each).
# The pieces keep the first hedge's lengths and places (HEDGE_SEGS), so the grass clumps in its gaps still fit.
HEDGE_SEGS = [(-42.196, 5.609), (-34.333, 5.819), (-26.927, 5.133), (-19.089, 7.01), (-9.806, 7.101), (-1.187, 6.57),
              (6.985, 5.064), (15.215, 6.643), (24.209, 7.497), (32.825, 5.634), (40.626, 6.319)]
HEDGE_Y = EDGE_Y - 1.25          # the planters' centre line (y -14.25)
PLANTER_W = 1.15                 # outer width; front face at y -13.675
PLANTER_H = 0.26                 # rim top above the verge
RIM = 0.07                       # rim thickness
SOIL_H = 0.22                    # soil top above the verge
HEDGE_W, HEDGE_H = 0.86, 0.80
HEDGE_TRIS_PER_M = 480           # the decimated hedge body's budget
BOLLARD_Y = EDGE_Y - 0.40        # y -13.40: kerb back at -13.22, planter front at -13.675
BOLLARD_XS = [bx + d for bx in range(-44, 45, 7) for d in (-0.4, 0.4)]
G = dict(dark='#2e5d31', mid='#417f42', light='#56964b', top='#72ad5a', crease='#1f4426', new='#a4b552',
         leaf='#2a6031', leaf_tip='#3c7c3e', rib='#5a9450')
IXORA = ['#e23b2c', '#ea4b2f', '#f06030', '#dc3434', '#f2a63a']
NEAR = 30.0                       # hedges closer than this to the middle get leaves and more flowers (the camera's stretch)
PETAL_EYE = '#ffb35e'


def _lerp(a, b, t):
    t = max(0.0, min(1.0, t))
    return a + (b - a) * t


def _vc(hexstr):
    return Vector(dio.col(hexstr)[:3])


def _smoothstep(a, b, x):
    t = max(0.0, min(1.0, (x - a) / (b - a)))
    return t * t * (3 - 2 * t)


class _MeshBuilder:
    """Vertices, faces and a colour per face corner, made into one mesh with the 'Col' attribute (for the pieces
    whose colour changes across them: flower heads, leaves, bollards)."""

    def __init__(self):
        self.v, self.f, self.c = [], [], []

    def vert(self, co):
        self.v.append(tuple(co))
        return len(self.v) - 1

    def face(self, idx, cols):
        self.f.append(tuple(idx))
        self.c.append([tuple(c) + (1.0,) if len(c) == 3 else tuple(c) for c in cols])

    def build(self, name, mat, smooth=True):
        me = bpy.data.meshes.new(name)
        me.from_pydata(self.v, [], self.f)
        me.update()
        ca = me.color_attributes.new('Col', 'BYTE_COLOR', 'CORNER')
        flat = []
        for poly, cols in zip(me.polygons, self.c):
            for col in cols:
                flat.extend(col)
        ca.data.foreach_set('color', flat)
        me.color_attributes.active_color = ca
        me.materials.append(dio.material(mat))
        if smooth:
            me.shade_smooth()
        o = bpy.data.objects.new(name, me)
        bpy.context.scene.collection.objects.link(o)
        return _move_to(o, 'Edge')


def _basis(n):
    n = n.normalized()
    t1 = n.cross(Vector((0, 0, 1)) if abs(n.z) < 0.9 else Vector((1, 0, 0))).normalized()
    return t1, n.cross(t1).normalized(), n


def _planter(name, cx, L, seed):
    """The concrete rim (one piece: a box with the bed cut out) and the soil inside it, origin on the verge."""
    from mathutils import noise as mnoise
    Lo = L + 0.36
    rim = dio.box(name, (Lo, PLANTER_W, PLANTER_H + 0.03), (0, 0, (PLANTER_H - 0.03) / 2), '#c7c0b2', bevel=0.012,
                  segments=1)
    hole = dio.cutter_box((Lo - 2 * RIM, PLANTER_W - 2 * RIM, PLANTER_H + 0.2), (0, 0, PLANTER_H / 2 + 0.05))
    dio.cut(rim, hole)                               # a ring: open below, under the verge
    dg = bpy.context.evaluated_depsgraph_get()
    me = bpy.data.meshes.new_from_object(rim.evaluated_get(dg), preserve_all_data_layers=True, depsgraph=dg)
    old = rim.data
    rim.modifiers.clear()
    rim.data = me
    bpy.data.meshes.remove(old)
    me.transform(Matrix.Translation(rim.location))  # origin on the verge (z 0), as weathering's ground band expects
    rim.location = (0, 0, 0)
    weathering.weather(rim, 'concrete', seed=seed)
    # the soil: a lumpy grid at the bed's top, its edges 5 mm into the rim's inner walls (nothing under it is seen)
    mb = _MeshBuilder()
    lx, ly = Lo - 2 * RIM + 0.01, PLANTER_W - 2 * RIM + 0.01
    nx, ny = max(2, int(lx / 0.15)), max(2, int(ly / 0.15))
    dark, light, mulch = _vc('#3a2c21'), _vc('#5c4733'), _vc('#6e5a3e')
    grid, cols = [], []
    for j in range(ny + 1):
        for i in range(nx + 1):
            x, y = -lx / 2 + lx * i / nx, -ly / 2 + ly * j / ny
            p = Vector((x + cx, y + seed * 3.1, 0))
            edge = 0 < i < nx and 0 < j < ny
            grid.append(mb.vert((x, y, SOIL_H + (0.008 * mnoise.noise(p * 6.0) if edge else 0.0))))
            c = _lerp(dark, light, mnoise.noise(p * 7.0) * 0.5 + 0.5)
            if mnoise.noise(p * 19.0 + Vector((5, 5, 5))) > 0.45:      # bits of mulch
                c = mulch
            cols.append(c)
    for j in range(ny):
        for i in range(nx):
            a, b = j * (nx + 1) + i, j * (nx + 1) + i + 1
            c, d = a + nx + 1, b + nx + 1
            mb.face((grid[a], grid[b], grid[d], grid[c]), (cols[a], cols[b], cols[d], cols[c]))
    soil = mb.build(name + 'Soil', 'DIO_Solid', smooth=False)
    out = []
    for o in (rim, soil):
        o.location = (cx, HEDGE_Y, GROUND_TOP)
        out.append(_move_to(o, 'Edge'))
    return out


def _hedge_body(name, cx, L, seed):
    """The clipped hedge: a rounded box, remeshed, pushed out into leaf clumps, coloured, decimated."""
    from mathutils import noise as mnoise
    bm = bmesh.new()
    bmesh.ops.create_cube(bm, size=1.0)
    for v in bm.verts:
        v.co.x *= L
        v.co.y *= HEDGE_W * (0.93 if v.co.z > 0 else 1.0)     # a clipped hedge's batter: a little narrower at the top
        v.co.z *= HEDGE_H
    bmesh.ops.bevel(bm, geom=bm.edges[:], offset=0.2, segments=4, profile=0.5, affect='EDGES')
    src = bpy.data.meshes.new(name + '_src')
    bm.to_mesh(src)
    bm.free()
    tmp = bpy.data.objects.new(name + '_src', src)
    bpy.context.scene.collection.objects.link(tmp)
    rm = tmp.modifiers.new('Remesh', 'REMESH')
    rm.mode = 'VOXEL'
    rm.voxel_size = 0.05
    dg = bpy.context.evaluated_depsgraph_get()
    me = bpy.data.meshes.new_from_object(tmp.evaluated_get(dg), depsgraph=dg)
    bpy.data.objects.remove(tmp, do_unlink=True)
    bpy.data.meshes.remove(src)
    bm = bmesh.new()
    bm.from_mesh(me)
    # a colour per vertex, kept in a float (linear) point layer through the decimation, then written to 'Col' (a bmesh
    # byte-colour layer would store linear values as if they were sRGB); made first: a new layer frees the BMVerts
    tmp_col = bm.verts.layers.float_color.new('HedgeCol')
    bm.verts.ensure_lookup_table()
    bm.normal_update()
    off = Vector((cx, seed * 17.3, seed * 5.1))
    F = 1.0 / 0.19                                   # leaf clumps about 19 cm across
    info = []
    for v in bm.verts:
        p = v.co + off
        d, pts = mnoise.voronoi(p * F, distance_metric='DISTANCE', exponent=2.5)
        edge = d[1] - d[0]                           # 0 on the crease between two clumps
        puff = _smoothstep(0.0, 0.5, edge)
        big = mnoise.noise(p * 0.85)                 # the hedge isn't clipped quite straight
        fine = mnoise.noise(p * 14.0)
        h = 0.05 * puff ** 0.7 + 0.03 * big + 0.008 * fine
        zf = v.co.z + HEDGE_H / 2                    # height above the hedge's foot
        if zf < 0.2:                                 # the leaves thin out near the soil
            h -= 0.07 * (1 - zf / 0.2)
        cell = pts[0]
        hsh = random.Random(int((cell.x * 73.1 + cell.y * 37.7 + cell.z * 19.3) * 1000)).random()
        info.append((v, h, puff, hsh, zf))
    for v, h, *_ in info:
        v.co += v.normal * h
    bm.normal_update()
    C = {k: _vc(x) for k, x in G.items()}
    for v, h, puff, hsh, zf in info:
        c = _lerp(C['dark'], C['mid'], hsh * 2) if hsh < 0.5 else _lerp(C['mid'], C['light'], (hsh - 0.5) * 2)
        c = _lerp(c, C['crease'], (1 - puff) * 0.75)
        nz = v.normal.z
        if nz > 0.2:
            c = _lerp(c, C['top'], 0.32 * nz * puff)
        if hsh > 0.9 and nz > 0.1:                   # new growth on a few clumps
            c = _lerp(c, C['new'], 0.55 * puff)
        c = c * (0.5 + 0.5 * _smoothstep(0.0, 0.35, zf))   # darker inside, near the foot
        v[tmp_col] = (c.x, c.y, c.z, 1.0)
    # the foot is in the soil: drop the faces under it
    under = [f for f in bm.faces if all(v.co.z < -HEDGE_H / 2 + 0.02 for v in f.verts)]
    bmesh.ops.delete(bm, geom=under, context='FACES')
    bm.to_mesh(me)
    bm.free()
    o = bpy.data.objects.new(name, me)
    bpy.context.scene.collection.objects.link(o)
    tris = sum(len(p.vertices) - 2 for p in me.polygons)
    dec = o.modifiers.new('Decimate', 'DECIMATE')
    dec.ratio = min(1.0, HEDGE_TRIS_PER_M * L / max(1, tris))
    dg = bpy.context.evaluated_depsgraph_get()
    me2 = bpy.data.meshes.new_from_object(o.evaluated_get(dg), preserve_all_data_layers=True, depsgraph=dg)
    o.modifiers.clear()
    o.data = me2
    bpy.data.meshes.remove(me)
    me2.name = name
    me2.materials.clear()
    me2.materials.append(dio.material('DIO_Foliage'))
    pc = [0.0] * (len(me2.vertices) * 4)
    me2.attributes['HedgeCol'].data.foreach_get('color', pc)
    ca = me2.color_attributes.new('Col', 'BYTE_COLOR', 'CORNER')
    vi = [0] * len(me2.loops)
    me2.loops.foreach_get('vertex_index', vi)
    ca.data.foreach_set('color', [pc[i * 4 + k] for i in vi for k in range(4)])
    me2.attributes.remove(me2.attributes['HedgeCol'])
    me2.color_attributes.active_color = me2.color_attributes['Col']
    me2.shade_smooth()
    o.location = (cx, HEDGE_Y, GROUND_TOP + SOIL_H - 0.03 + HEDGE_H / 2)
    return _move_to(o, 'Edge')


def _ixora_head(mb, c, n, r, colour, rnd, surf):
    """One flower head into the builder: a flattish dome of florets with a paler eye, on four leaves that lie on the
    hedge (surf(point, normal) -> the hedge's surface point under it)."""
    u = (n + Vector((0, 0, 0.9))).normalized()
    t1, t2, u = _basis(u)
    base = _vc(colour)
    deep = base * 0.62
    eye = _vc(PETAL_EYE)
    centre = c - u * r * 0.3                     # sunk a third into the leaves
    # the dome: top, two rings, a closed bottom
    from mathutils.bvhtree import BVHTree
    segs = 7
    a0 = rnd.uniform(0, math.tau)
    ring = lambda k, rad, hgt: centre + (t1 * math.cos(a0 + k / segs * math.tau) + t2 * math.sin(a0 + k / segs * math.tau)) * rad + u * hgt
    pts = ([centre + u * r * 0.8] + [ring(k, r * 0.72, r * 0.55) for k in range(segs)]
           + [ring(k + 0.5, r, r * 0.05) for k in range(segs)] + [centre - u * r * 0.3])
    TOP, R1, R2, BOT = 0, 1, 1 + segs, 1 + 2 * segs
    tris, cols = [], []
    for k in range(segs):
        k1 = (k + 1) % segs
        tris += [(TOP, R1 + k, R1 + k1), (R1 + k, R2 + k, R1 + k1), (R1 + k1, R2 + k, R2 + k1), (R2 + k1, R2 + k, BOT)]
        cols += [(base, base, base), (base, deep, base), (base, deep, deep), (deep, deep, deep)]
    ids = [mb.vert(p) for p in pts]
    for tri, cs in zip(tris, cols):
        mb.face(tuple(ids[i] for i in tri), cs)
    dome = BVHTree.FromPolygons(pts, tris)
    # florets cover the dome: one on top, a ring of five, a lower ring of six, each a four-petal star a little above
    # the dome, red with a small yellow eye (the eye is mixed in, so only the star's middle pales)
    spots = ([(0.0, 0.0)] + [(math.radians(40), a0 + k / 5 * math.tau + rnd.uniform(-0.2, 0.2)) for k in range(5)]
             + [(math.radians(74), a0 + (k + 0.5) / 6 * math.tau + rnd.uniform(-0.2, 0.2)) for k in range(6)])
    for el, az in spots:
        d = (u * math.cos(el) + (t1 * math.cos(az) + t2 * math.sin(az)) * math.sin(el)).normalized()
        hit, hn, _, _ = dome.ray_cast(centre + d * r * 2.0, -d)        # onto the dome's own faces
        if hit is None:
            continue
        p = hit                                                        # a shallow cone: eye 1 mm into the dome,
        f1, f2, fn = _basis((hn + d).normalized())                     # petals rising out of it (no gap, no z-fight)
        s = r * rnd.uniform(0.38, 0.46)
        spin = rnd.uniform(0, math.tau)
        petal = base * rnd.uniform(1.0, 1.15)
        eye_c = _lerp(petal, eye, 0.45)
        cen = mb.vert(p - fn * 0.001)
        tips, notch = [], []
        for k in range(4):
            a = spin + k / 4 * math.tau
            tips.append(mb.vert(p + (f1 * math.cos(a) + f2 * math.sin(a)) * s + fn * s * 0.2))
            b = a + math.tau / 8
            notch.append(mb.vert(p + (f1 * math.cos(b) + f2 * math.sin(b)) * s * 0.32 + fn * 0.0015))
        for k in range(4):
            mb.face((cen, notch[(k - 1) % 4], tips[k]), (eye_c, petal, petal))
            mb.face((cen, tips[k], notch[k]), (eye_c, petal, petal))
    # three leaves under the head, lying on the hedge
    L0, L1, R = _vc(G['leaf']), _vc(G['leaf_tip']), _vc(G['rib'])
    n1, n2, nn = _basis(n)
    for k in range(3):
        a = a0 + k / 3 * math.tau + rnd.uniform(-0.3, 0.3)
        dirv = (n1 * math.cos(a) + n2 * math.sin(a))
        ln, w = rnd.uniform(0.1, 0.13), rnd.uniform(0.032, 0.04)
        side = nn.cross(dirv).normalized()
        start = c + dirv * r * 0.45
        lift = rnd.uniform(0.008, 0.02)          # each leaf at its own height: no two lie in one plane
        lp = []
        # the stalk end goes 5 mm into the hedge, the blade arches over the leaves, the tip just above them
        # (the tip 6 mm up: the leaf clumps bulge between the sampled points, and at 1.5-3 mm a tip lay in a clump's plane)
        for t, up in ((0.0, -0.005), (0.35, lift), (0.72, max(0.008, lift * 0.7)), (1.0, 0.006)):
            q = surf(start + dirv * ln * t, nn)
            lp.append(q + nn * up)
        b0, m1, m2, tip = (mb.vert(q) for q in lp)
        l1 = mb.vert(lp[1] + side * w * 0.5 + nn * w * 0.18)
        q1 = mb.vert(lp[1] - side * w * 0.5 + nn * w * 0.18)
        l2 = mb.vert(lp[2] + side * w * 0.42 + nn * w * 0.12)
        q2 = mb.vert(lp[2] - side * w * 0.42 + nn * w * 0.12)
        lc = L0 * rnd.uniform(0.9, 1.1)
        for tri, cols in (((b0, m1, l1), (lc, R, lc)), ((b0, q1, m1), (lc, lc, R)),
                          ((m1, l2, l1), (R, L1, lc)), ((m1, m2, l2), (R, R, L1)),
                          ((m1, q1, q2), (R, lc, L1)), ((m1, q2, m2), (R, L1, R)),
                          ((m2, tip, l2), (R, L1, L1)), ((m2, q2, tip), (R, L1, L1))):
            mb.face(tri, cols)


def _petal(mb, p, s, colour, rnd):
    """A fallen floret lying on the soil."""
    c = _vc(colour) * rnd.uniform(0.7, 0.9)
    eye = _vc(PETAL_EYE) * 0.8
    spin = rnd.uniform(0, math.tau)
    # a shallow cup: the eye 1 mm into the soil, the petals curling up 1-4 mm at the tips (none lie in one plane)
    cen = mb.vert(p + Vector((0, 0, -0.001)))
    tips = [mb.vert(p + Vector((math.cos(spin + k / 4 * math.tau) * s, math.sin(spin + k / 4 * math.tau) * s,
                                rnd.uniform(0.001, 0.004)))) for k in range(4)]
    notch = [mb.vert(p + Vector((math.cos(spin + (k + 0.5) / 4 * math.tau) * s * 0.32,
                                 math.sin(spin + (k + 0.5) / 4 * math.tau) * s * 0.32, 0.0012))) for k in range(4)]
    for k in range(4):
        mb.face((cen, notch[(k - 1) % 4], tips[k]), (eye, c, c))
        mb.face((cen, tips[k], notch[k]), (eye, c, c))


def _flowers(name, hedge, L, seed, soil=None):
    """Ixora heads in clusters over the hedge's top and upper sides, plus fallen petals on the soil."""
    from mathutils.bvhtree import BVHTree
    rnd = random.Random(seed * 31 + 7)
    bvh = BVHTree.FromPolygons([v.co for v in hedge.data.vertices], [p.vertices for p in hedge.data.polygons])
    loc0 = Vector(hedge.location)                    # (matrix_world isn't updated yet: the hedge has no rotation)

    def cast(origin, direction):
        hit, nrm, _, _ = bvh.ray_cast(origin - loc0, direction)
        return (hit + loc0, nrm) if hit is not None else (None, None)

    def surf(point, normal):
        hit, _ = cast(point + normal * 0.25, -normal)
        return hit if hit is not None and (hit - point).length < 0.3 else point

    heads = []
    target = int(L * (4.6 if abs(loc0.x) < NEAR else 3.4))
    tries = 0
    while len(heads) < target and tries < target * 30:
        tries += 1
        cxl = rnd.uniform(-L / 2 + 0.3, L / 2 - 0.3)
        mode = rnd.random()
        if mode < 0.6:                               # on top
            o, dvec = Vector((cxl, rnd.uniform(-0.34, 0.34), 1.0)), Vector((0, 0, -1))
        else:                                        # on the upper part of a side
            s = 1 if rnd.random() < 0.5 else -1
            o, dvec = Vector((cxl, s * 1.0, rnd.uniform(0.12, 0.33))), Vector((0, -s, 0))
        n_here = rnd.choice((1, 2, 2, 3, 3, 4))      # a cluster
        for j in range(n_here):
            jo = o + Vector((rnd.uniform(-0.18, 0.18), 0, 0)) + (Vector((0, rnd.uniform(-0.14, 0.14), 0))
                                                                  if dvec.z else Vector((0, 0, rnd.uniform(-0.1, 0.1))))
            hit, nrm = cast(loc0 + jo, dvec)
            if hit is None:
                continue
            if any((hit - h).length < 0.16 for h, _ in heads):
                continue
            heads.append((hit, nrm))
            if len(heads) >= target:
                break
    mb = _MeshBuilder()
    for hit, nrm in heads:
        _ixora_head(mb, hit, nrm, rnd.uniform(0.06, 0.08), rnd.choice(IXORA), rnd, surf)
    # fallen petals on the soil strip each side of the hedge, dropped onto the soil's own faces
    if soil is not None:
        sl = Vector(soil.location)
        sbvh = BVHTree.FromPolygons([v.co for v in soil.data.vertices], [p.vertices for p in soil.data.polygons])
        for j in range(rnd.randint(3, 6)):
            s = 1 if rnd.random() < 0.5 else -1
            q = Vector((loc0.x + rnd.uniform(-L / 2, L / 2), HEDGE_Y + s * rnd.uniform(0.455, 0.475), 1.0))
            hit = sbvh.ray_cast(q - sl, Vector((0, 0, -1)))[0]
            if hit is not None:
                _petal(mb, hit + sl, rnd.uniform(0.012, 0.016), rnd.choice(IXORA), rnd)
    o = mb.build(name, 'DIO_Foliage')
    o.data.transform(Matrix.Translation(-loc0))      # the hedge piece's origin, so the two sway alike in Unity's wind
    o.location = loc0
    return o, len(heads)


def _bollard(name, x, y):
    """A short concrete bollard with a domed top and a black band, its foot 3 cm into the verge."""
    prof = [(0.0, -0.03), (0.12, -0.03), (0.12, 0.44), (0.12, 0.52), (0.12, 0.58), (0.114, 0.62), (0.098, 0.655),
            (0.07, 0.678), (0.035, 0.69), (0.0, 0.694)]
    o = dio.lathe(name, prof, '#d9d4c8', loc=(0, 0, 0), segs=14, angle=40)
    ca = o.data.color_attributes['Col']
    band, conc = dio.col('#2a2a2a'), dio.col('#d9d4c8')
    for poly in o.data.polygons:
        zc = sum(o.data.vertices[v].co.z for v in poly.vertices) / len(poly.vertices)
        for li in poly.loop_indices:
            ca.data[li].color = band if 0.44 < zc < 0.52 else conc
    weathering.weather(o, 'concrete', seed=int(abs(x) * 10))
    o.location = (x, y, GROUND_TOP)
    return _move_to(o, 'Edge')


def build_hedge():
    """Planters, hedge pieces, flowers and bollards (hedge v2). Returns (solid parts, foliage parts)."""
    global weathering
    spec_w = importlib.util.spec_from_file_location("weathering", r"D:/Recreo/Recreo/BlenderSource/Town/weathering.py")
    weathering = importlib.util.module_from_spec(spec_w)
    spec_w.loader.exec_module(weathering)
    weathering.dio = dio
    parts, leaves, heads = [], [], 0
    for k, (cx, L) in enumerate(HEDGE_SEGS):
        rim, soil = _planter(f'Edge_Planter{k}', cx, L, seed=k + 1)
        parts += [rim, soil]
        h = _hedge_body(f'Edge_Hedge{k}', cx, L, seed=k + 1)
        f, n = _flowers(f'Edge_Ixora{k}', h, L, seed=k + 1, soil=soil)
        if abs(cx) < NEAR:
            dio.leafy(h, int(L * 120), 0.13, seed=k + 1, up=-0.5, lift=0.012)
        leaves += [h, f]
        heads += n
    for i, x in enumerate(BOLLARD_XS):
        parts.append(_bollard(f'Edge_Bollard{i}', x, BOLLARD_Y))
    bpy.app.driver_namespace['hedge_v2'] = dict(heads=heads, parts=len(parts), leaves=len(leaves))
    return parts, leaves


def clear_grass():
    """Moves any grass clump (add_forest) that passes through a planter, hedge, its flowers or a bollard to the nearest
    clear place (hedge v2's planters are 6 cm longer and its leaves overhang them). Returns {clump: (dx, dy)}."""
    edge = ('Edge_Planter', 'Edge_Hedge', 'Edge_Ixora', 'Edge_Bollard')
    bpy.context.view_layer.update()

    def hits(o):
        return [r for r in dio.clash_report([o.name]) if r[1].startswith(edge + ('Forest_',))]

    steps = [(dx, dy) for r in (0.2, 0.4, 0.6, 0.8, 1.0, 1.3) for dx, dy in
             ((r, 0), (-r, 0), (0, -r), (0, r), (r * 0.7, -r * 0.7), (-r * 0.7, -r * 0.7), (r * 0.7, r * 0.7), (-r * 0.7, r * 0.7))]
    moved = {}
    for o in [o for o in bpy.data.objects if o.name.startswith('Forest_Grass')]:
        if not [r for r in hits(o) if r[1].startswith(edge)]:
            continue
        home = o.location.copy()
        for dx, dy in steps:
            o.location = home + Vector((dx, dy, 0))
            bpy.context.view_layer.update()
            if not hits(o):
                moved[o.name] = (dx, dy)
                break
        else:
            o.location = home
            moved[o.name] = None
    return moved


def rebuild_hedge():
    """In Town_Walk.blend as it is: removes the first hedge (beds, boxes, flower and bump blobs, bollards and bands)
    or an earlier hedge v2, then builds hedge v2. Save and export_walk() afterwards."""
    old = [o for o in bpy.data.objects if o.name.startswith(('Edge_HedgeBed', 'Edge_Hedge', 'Edge_Flower', 'Edge_Bump',
                                                              'Edge_Bollard', 'Edge_Planter', 'Edge_Ixora'))]
    for o in old:
        me = o.data
        bpy.data.objects.remove(o, do_unlink=True)
        if me and me.users == 0:
            bpy.data.meshes.remove(me)
    parts, leaves = build_hedge()
    grass = clear_grass() if bpy.data.collections.get('Forest') else {}
    tri = lambda o: sum(len(p.vertices) - 2 for p in o.data.polygons)
    return dict(removed=len(old), parts=len(parts), leaves=len(leaves), grass_moved=grass,
                solid_tris=sum(tri(o) for o in parts), foliage_tris=sum(tri(o) for o in leaves),
                heads=bpy.app.driver_namespace['hedge_v2']['heads'])


def touch_up_hedge():
    """23 Dec 2026 (D126): the hedges near the middle as they stand get leaves and more flowers. Save, export_walk()."""
    for k, (cx, L) in enumerate(HEDGE_SEGS):
        h, old = bpy.data.objects[f'Edge_Hedge{k}'], bpy.data.objects.get(f'Edge_Ixora{k}')
        if abs(cx) > NEAR or h.get('leafy'):
            continue
        coll = old.users_collection[0]
        me = old.data
        bpy.data.objects.remove(old, do_unlink=True)
        bpy.data.meshes.remove(me)
        f, _ = _flowers(f'Edge_Ixora{k}', h, L, seed=k + 1, soil=bpy.data.objects[f'Edge_Planter{k}Soil'])
        for c in list(f.users_collection):
            c.objects.unlink(f)
        coll.objects.link(f)
        dio.leafy(h, int(L * 120), 0.13, seed=k + 1, up=-0.5, lift=0.012)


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
    # the back panel runs from post to post (28 Nov 2026: it stopped 9 cm short of each post and looked loose)
    p.append(dio.box('Bus_BackPanel', (w - 0.12, 0.05, 1.7), (cx, yb + 0.05, g + 1.25), '#dfe8ea', bevel=0))
    px = cx + 0.75
    p.append(dio.box('Bus_PosterFrame', (1.3, 0.07, 1.6), (px, yb + 0.01, g + 1.25), frame, bevel=0.01, segments=1))
    p.append(dio.box('Bus_Poster', (1.16, 0.075, 1.46), (px, yb, g + 1.25), '#2f9a5a', bevel=0))
    # 28 Nov 2026 (the developer: "Add an option in sandbox tuning for adding an image to this poster placeholder"): the
    # poster's picture is its own object, Poster_BusStop, a quad with UVs 2 mm in front of the board, so Unity can show
    # any image on it (TownConfig → Bus Stop Poster; the placeholder is PH_BusStopPoster.png). The painted bins and
    # lines that stood for a poster are gone.
    _poster_quad('Poster_BusStop', px, yb - 0.0375 - 0.002, g + 1.25, 1.14, 1.44)
    p.append(dio.box('Bus_Seat', (w - 0.8, 0.4, 0.05), (cx, yb + 0.4, g + 0.45), '#b8c2c8', bevel=0.01, segments=1))
    for x in (cx - (w - 1.0) / 2, cx + (w - 1.0) / 2):
        p.append(dio.box(f'Bus_SeatLeg{x:.1f}', (0.05, 0.35, 0.45), (x, yb + 0.38, g + 0.225), frame, bevel=0))
    p.append(dio.box('Bus_SidePanel', (0.04, d - 0.25, 1.6), (x0 + 0.06, (yb + yf) / 2, g + 1.2), '#cfe3e6', bevel=0))
    # the bus-stop sign stands clear of the shelter's roof (28 Nov 2026: at x1 + 0.35 its board cut the roof's edge)
    # and sits on top of its pole (the pole ran up through the board's face)
    sx, sy = x1 + 0.6, yf + 0.25
    p.append(dio.cyl('Bus_SignPole', 0.04, 2.45, (sx, sy, g + 1.225), '#9aa3a8', verts=10, bevel=0))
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
    # 23 Dec 2026: 9.38 -> 9.32. The shutter's slats moved forward to y 9.30 with the plain shophouses (D114), exactly the
    # door frame's front, so the two flickered (z-fighting) and the shutter's handle (y 9.21) poked through the door
    cx, front = -4.95, 9.32                         # the door's middle; just in front of the shutter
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
    rx, ry = -6.05, 8.88                            # the shoe rack, left of the door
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


def _poster_quad(name, x, y, z, w, h):
    """A picture quad facing -y (the walking camera's side), UVs 0..1 left to right and bottom to top, white vertex
    colour; in its own 'Posters' collection, exported as its own object."""
    import bmesh
    bm = bmesh.new()
    vs = [bm.verts.new((x + sx * w / 2, y, z + sz * h / 2)) for sx, sz in ((-1, -1), (1, -1), (1, 1), (-1, 1))]
    f = bm.faces.new(vs)
    uv = bm.loops.layers.uv.new('UVMap')
    for loop, (u, v) in zip(f.loops, ((0, 0), (1, 0), (1, 1), (0, 1))):
        loop[uv].uv = (u, v)
    f.normal_update()
    if f.normal.y > 0:
        f.normal_flip()
    me = bpy.data.meshes.new(name)
    bm.to_mesh(me)
    bm.free()
    old = bpy.data.objects.get(name)
    if old:
        bpy.data.objects.remove(old, do_unlink=True)
    o = bpy.data.objects.new(name, me)
    bpy.context.scene.collection.objects.link(o)
    dio.finish(o, '#ffffff', bevel=0, smooth=False)
    _move_to(o, 'Posters')
    return o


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
    """Recycling Corner (spot at x 3.9, y -9.9): a green wire drop-off cage round the cardboard and bottle crate, fine
    mesh on the back and sides, wider bars at the front so its contents show, and a sign board with the four bins'
    colours. Since 30 Nov 2026 (Iteration 56, the developer: "Put the landmark cage near the ref edge kerb") it stands
    against the kerb at the near pavement's back edge (y -13.0) at x -1.3 to 1.45, y -12.8 to -10.95, its front still
    toward the walking camera; before, it stood beside the four grouped bins at x 2.85-5.6, y -4.3 to -2.45. Its
    contents (the menu town's Drop_* boxes) moved with it: Dioramas/move_recycling_corner.py. Then (same day, the
    developer: "Please turn the cage backward, player would be partially hidden when walking infront of it") it is
    turned round on the spot: the wide bars and the sign board face the street (+y), the fine mesh the kerb; the
    geometry below is still written front-at-yf and turned 180 degrees about the cage's middle at the end."""
    g = NEAR_TOP
    x0, x1, yf, yb, h = -1.3, 1.45, -12.8, -10.95, 1.75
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
    o = _landmark(p, 'Landmark_Cage')
    mid = Vector((xm, (yf + yb) / 2, 0.0))
    o.matrix_world = Matrix.Translation(mid) @ Matrix.Rotation(math.pi, 4, 'Z') @ Matrix.Translation(-mid) @ o.matrix_world
    return o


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
    clear_grass()            # hedge v2 (30 Nov 2026): no clump inside a planter, hedge or bollard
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
        if o.name.startswith(('Landmark_', 'Poster_')):
            renamed.append((o, o.name))
            o.name = o.name + '__orig'
    try:
        return _export_walk()
    finally:
        for o, n in renamed:
            o.name = n


def _export_walk():
    """Town_Walk.fbx: Walk_RowLeft/Right (solid), Walk_Edge0-3 (solid), Walk_EdgeLeaves0-3 (foliage), the tree beds,
    trees and grass, the bus stop's poster and the landmarks.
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
             _export_group(by_mat(edge, 'DIO_Glow'), 'Walk_EdgeGlow', dg, coll)]
    # 30 Nov 2026 (hedge v2): the 92 m edge goes out in four chunks along the street (Walk_Edge0-3, Walk_EdgeLeaves0-3),
    # so Unity draws only the chunks the walking camera sees (about 90k triangles in all; the verge spans every chunk
    # and goes with the one holding its centre)
    cuts = ((-1e9, -23.0), (-23.0, 0.0), (0.0, 23.0), (23.0, 1e9))
    for i, (a, b) in enumerate(cuts):
        here = [o for o in edge if a <= o.location.x < b]
        final.append(_export_group(by_mat(here, 'DIO_Solid'), f'Walk_Edge{i}', dg, coll))
        final.append(_export_group(by_mat(here, 'DIO_Foliage'), f'Walk_EdgeLeaves{i}', dg, coll))
    # 28 Nov 2026: the cones and barrier tape (Spot_Tape) are no longer exported (the developer: remove them); the
    # street-end trees' grass beds (walk_polish.tree_beds) go out as Walk_Beds and Walk_BedGrass
    beds = mesh('TreeBeds') if bpy.data.collections.get('TreeBeds') else []
    final.append(_export_group(by_mat(beds, 'DIO_Solid'), 'Walk_Beds', dg, coll))
    final.append(_export_group(by_mat(beds, 'DIO_Grass'), 'Walk_BedGrass', dg, coll))
    final.append(_export_group([o for o in forest if 'Tree' in o.name and o.location.x < 0], 'Walk_TreesLeft', dg, coll))
    final.append(_export_group([o for o in forest if 'Tree' in o.name and o.location.x >= 0], 'Walk_TreesRight', dg, coll))
    final.append(_export_group([o for o in forest if 'Grass' in o.name], 'Walk_Grass', dg, coll))
    final.append(_export_group(by_mat(left, 'DIO_Glow'), 'Walk_RowLeftGlow', dg, coll))
    final.append(_export_group(by_mat(right, 'DIO_Glow'), 'Walk_RowRightGlow', dg, coll))
    # the bus stop's poster picture (Unity puts TownConfig's image on it)
    if bpy.data.collections.get('Posters'):
        for o in mesh('Posters'):
            final.append(_export_group([o], o.name.replace('__orig', ''), dg, coll))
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
