"""The tutorial's sky island (D86, 3 Dec 2026): where the first Journey starts, before the practice room.

Two floating islands joined by a stone arch bridge, at golden hour. The player starts on the left island (a pond whose
ring of mossy rocks, a green tree), crosses the bridge (stone parapets, six lanterns) and
taps the door of a small stone tower on the right island (red slate roof, a blossom tree, a bench, flower pots and a
crate of sorted recyclables by the door). Below: a sea of clouds; round it all: a golden-hour sky dome; a few rocks
float near the islands (Bob_*, they bob in Unity) and some clouds drift (Drift_*).

Textured parts use the Poly Haven pictures in Assets/ThirdParty/PolyHaven/Textures (CC0), through six materials that
Unity maps to Recreo/3D/Diorama materials with the same picture: SKY_Stone, SKY_Rock, SKY_Grass, SKY_Roof, SKY_Wood,
SKY_Path; the pond uses SKY_Pond (the Recreo/3D/Water shader, with a streak picture made here for its foam). Everything else uses
the kit's vertex-colour materials (DIO_Solid, DIO_Foliage, DIO_Grass, DIO_Glow, DIO_Sky).

Parts Unity measures (Mark_*, their renderers switched off there): Mark_StartPoint, Mark_TapHere, Mark_DoorStand,
Mark_Doorway, Mark_SignFace, Mark_WalkArea (the NavMesh source: island tops inset from the edges, the bridge deck
between the parapets) and Mark_TapArea (what a tap can hit: the whole island tops and the deck). The door is
Hinge_Door (origin on the hinge).

Run in Blender (MCP) after loading dio_kit (see its docstring):
    spec = importlib.util.spec_from_file_location("sky", r"D:/Recreo/Recreo/BlenderSource/Dioramas/build_sky_island.py")
    sky = importlib.util.module_from_spec(spec); sys.modules["sky"] = sky; spec.loader.exec_module(sky)
    sky.build()            # everything, in a file opened with dio.new_scene()
    dio.export('SkyIsland')
Coordinates: Blender metres, Z up, the camera on the -Y side looking +Y; the bridge runs along X.
"""
import bpy, bmesh, math, random, os
from mathutils import Vector
import dio  # dio_kit, loaded first
import sky_island_assets as ph  # the imported and detailed parts (3 Dec 2026 polish), loaded first too

TEX_DIR = r"D:/Recreo/Recreo/Assets/ThirdParty/PolyHaven/Textures"
GEN_DIR = r"D:/Recreo/Recreo/Assets/_Project/Art/Models/Dioramas/SkyIsland"
TEXTURES = {
    'SKY_Stone': 'castle_wall_slates_diff_1k.jpg',
    'SKY_Rock': 'aerial_rocks_02_diff_1k.jpg',
    'SKY_Grass': 'leafy_grass_diff_1k.jpg',
    'SKY_Roof': 'red_slate_roof_tiles_01_diff_1k.jpg',
    'SKY_Wood': 'old_planks_02_diff_1k.jpg',
    'SKY_Path': 'stone_pathway_diff_1k.jpg',
    'SKY_Trail': 'rocky_trail_diff_1k.jpg',
}

# The two islands: centre, radii, depth of the rocky underside, the direction (radians) the bridge leaves from.
ISLANDS = {
    'A': dict(c=(-11.8, 0.0), rx=5.6, ry=4.8, depth=9.0, seed=11, flat=0.0),
    'B': dict(c=(11.8, 0.4), rx=5.8, ry=5.2, depth=10.5, seed=23, flat=math.pi),
}
BRIDGE_HALF = 7.0      # the deck runs from -7 to +7 (about 0.8-1 m onto each island)
DECK_HALF_W = 1.2      # deck width 2.4 m; parapets 0.3 m thick, so 1.8 m to walk on
TOWER = (13.9, 1.9)
TOWER_R = 2.0
DOOR_AZ = math.radians(210.0)   # the door faces the bridge and the camera
START = (-12.6, 0.6)
TAP_HERE = (-10.0, -0.7)
WATERFALL_AZ = math.radians(247.0)


# ------------------------------------------------------------------------------------------------ materials and UVs
def tex_material(name):
    """A textured material: picture × vertex colour (what the Diorama shader does in Unity)."""
    m = bpy.data.materials.get(name)
    if m:
        return m
    m = bpy.data.materials.new(name)
    m.use_nodes = True
    nt = m.node_tree
    bsdf = next(n for n in nt.nodes if n.type == 'BSDF_PRINCIPLED')
    vc = nt.nodes.new('ShaderNodeVertexColor')
    vc.layer_name = 'Col'
    img = nt.nodes.new('ShaderNodeTexImage')
    path = os.path.join(TEX_DIR, TEXTURES[name]) if name in TEXTURES else os.path.join(GEN_DIR, 'T_SKY_WaterStreaks.png')
    if os.path.exists(path):
        img.image = bpy.data.images.load(path, check_existing=True)
    mix = nt.nodes.new('ShaderNodeMix')
    mix.data_type = 'RGBA'
    mix.blend_type = 'MULTIPLY'
    mix.inputs['Factor'].default_value = 1.0
    nt.links.new(img.outputs['Color'], mix.inputs[6])
    nt.links.new(vc.outputs['Color'], mix.inputs[7])
    nt.links.new(mix.outputs[2], bsdf.inputs['Base Color'])
    bsdf.inputs['Roughness'].default_value = 0.85
    return m


def assign(obj, mat_name, color_hex=None, colors=None):
    """One material (textured SKY_* or a kit DIO_*), and a vertex colour (one hex, or a per-vertex function)."""
    obj.data.materials.clear()
    obj.data.materials.append(tex_material(mat_name) if mat_name.startswith('SKY_') else dio.material(mat_name))
    if colors is not None:
        paint_by(obj, colors)
    else:
        dio.paint(obj, dio.col(color_hex or '#ffffff'))
    for c in list(obj.users_collection):
        c.objects.unlink(obj)
    dio.collection().objects.link(obj)
    return obj


def paint_by(obj, fn):
    """Vertex colour per corner from fn(world_position, world_normal) -> (r, g, b, a) in linear."""
    me = obj.data
    if 'Col' not in me.color_attributes:
        me.color_attributes.new('Col', 'BYTE_COLOR', 'CORNER')
    ca = me.color_attributes['Col']
    mw = obj.matrix_world
    nm = mw.to_3x3()
    for poly in me.polygons:
        n = (nm @ poly.normal).normalized()
        for li in poly.loop_indices:
            p = mw @ me.vertices[me.loops[li].vertex_index].co
            ca.data[li].color = fn(p, n)
    me.color_attributes.active_color = ca


def box_uv(obj, tile=2.0):
    """World-space box mapping: each face takes the two axes across its main direction, one picture per `tile` m."""
    me = obj.data
    uv = me.uv_layers.get('UVMap') or me.uv_layers.new(name='UVMap')
    mw = obj.matrix_world
    nm = mw.to_3x3()
    for poly in me.polygons:
        n = nm @ poly.normal
        ax = max(range(3), key=lambda i: abs(n[i]))
        for li in poly.loop_indices:
            p = mw @ me.vertices[me.loops[li].vertex_index].co
            if ax == 2:
                u, v = p.x, p.y
            elif ax == 1:
                u, v = p.x, p.z
            else:
                u, v = p.y, p.z
            uv.data[li].uv = (u / tile, v / tile)


def cyl_uv(obj, centre, tile=2.0, radius=2.0):
    """Cylindrical mapping round a vertical axis (the tower's walls, the roof)."""
    me = obj.data
    uv = me.uv_layers.get('UVMap') or me.uv_layers.new(name='UVMap')
    mw = obj.matrix_world
    cx, cy = centre
    for poly in me.polygons:
        ps = [mw @ me.vertices[me.loops[li].vertex_index].co for li in poly.loop_indices]
        # keep a face's corners on one side of the seam
        angs = [math.atan2(p.y - cy, p.x - cx) for p in ps]
        ref = angs[0]
        for li, p, a in zip(poly.loop_indices, ps, angs):
            while a - ref > math.pi:
                a -= math.tau
            while ref - a > math.pi:
                a += math.tau
            uv.data[li].uv = (a * radius / tile, p.z / tile)


def lin(hexs):
    return dio.col(hexs)


def mix(a, b, t):
    t = max(0.0, min(1.0, t))
    return tuple(a[i] + (b[i] - a[i]) * t for i in range(4))


def mesh_obj(name, verts, faces):
    me = bpy.data.meshes.new(name)
    me.from_pydata([tuple(v) for v in verts], [], faces)
    me.validate()
    me.update()
    o = bpy.data.objects.new(name, me)
    bpy.context.scene.collection.objects.link(o)
    return o


def fix_normals(obj):
    """Closed solids: make every face point outwards."""
    bm = bmesh.new()
    bm.from_mesh(obj.data)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bm.to_mesh(obj.data)
    bm.free()
    obj.data.update()
    return obj


def orient_out(obj, centre):
    """Open shells round a vertical axis (the islands' undersides): one consistent winding, facing away from the axis.
    3 Dec 2026 (QA): flipping face by face left 40-odd edges between faces wound opposite ways; now Blender makes the
    winding consistent first and the whole shell is turned round if most of it faces the axis."""
    me = obj.data
    bm = bmesh.new()
    bm.from_mesh(me)
    # the rings close on the tip: drop the points no face uses and merge the ones that meet there
    bmesh.ops.delete(bm, geom=[v for v in bm.verts if not v.link_faces], context='VERTS')
    bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=1e-4)
    bmesh.ops.dissolve_degenerate(bm, dist=1e-4, edges=bm.edges)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    cx, cy = centre
    score = 0.0
    for f in bm.faces:
        c = f.calc_center_median()
        out = Vector((c.x - cx, c.y - cy, 0))
        out = out.normalized() if out.length > 0.05 else Vector((0, 0, 0))
        score += f.normal.dot(out + Vector((0, 0, -0.3))) * f.calc_area()
    if score < 0:
        bmesh.ops.reverse_faces(bm, faces=bm.faces)
    bm.to_mesh(me)
    bm.free()
    me.update()
    return obj


def clean_degenerate(obj, dist=1e-4):
    """Remove the zero-length edges and flat faces a boolean can leave (the tower's wall, QA 3 Dec 2026)."""
    bm = bmesh.new()
    bm.from_mesh(obj.data)
    bmesh.ops.dissolve_degenerate(bm, dist=dist, edges=bm.edges)
    bmesh.ops.delete(bm, geom=[e for e in bm.edges if not e.link_faces], context='EDGES')
    bm.to_mesh(obj.data)
    bm.free()
    obj.data.update()
    return obj


def smooth(obj, angle=40):
    dio.select_only(obj)
    bpy.ops.object.shade_smooth_by_angle(angle=math.radians(angle))
    return obj


# ------------------------------------------------------------------------------------------------ islands
def _radius_factor(isl, a):
    rnd = random.Random(isl['seed'])
    p1, p2, p3 = (rnd.uniform(0, math.tau) for _ in range(3))
    r = 1.0 + 0.10 * math.sin(3 * a + p1) + 0.05 * math.sin(7 * a + p2) + 0.03 * math.sin(11 * a + p3)
    d = math.atan2(math.sin(a - isl['flat']), math.cos(a - isl['flat']))
    w = math.exp(-(d / 0.42) ** 2)          # flat and full where the bridge lands
    return r * (1 - w) + 1.0 * w


def outline(isl, a, inset=0.0):
    cx, cy = isl['c']
    f = _radius_factor(isl, a)
    return (cx + (isl['rx'] * f - inset) * math.cos(a), cy + (isl['ry'] * f - inset) * math.sin(a))


def _wave(x, y, seed):
    return 0.035 * math.sin(1.3 * x + seed) * math.cos(1.1 * y - seed * 0.5) + 0.02 * math.sin(2.7 * y + 0.7 * x)


def _dome(isl, x, y):
    cx, cy = isl['c']
    a = math.atan2((y - cy) / isl['ry'], (x - cx) / isl['rx'])
    f = _radius_factor(isl, a)
    d = math.hypot((x - cx) / (isl['rx'] * f), (y - cy) / (isl['ry'] * f))
    d = min(d, 1.0)
    return 0.22 * (1 - d * d) + _wave(x, y, isl['seed']) * (1 - d * d)


def pond_centre():
    """Halfway from island A's centre to its front-left edge (where the waterfall left from until 3 Dec 2026)."""
    isl = ISLANDS['A']
    cx, cy = isl['c']
    ex, ey = outline(isl, WATERFALL_AZ)
    return Vector((cx + (ex - cx) * 0.5, cy + (ey - cy) * 0.5, 0.0))


POND_R = 0.95


def pond_rim(a):
    """The pond's radius at angle `a`: a wobbly circle, the water's edge (the rocks sit on it)."""
    return POND_R * (1 + 0.06 * math.sin(3 * a + 1.3) + 0.035 * math.sin(5 * a + 0.4))


def top_z(isl, x, y):
    """The island's grass height at (x, y): a gentle dome, 0 at the rim. Since 3 Dec 2026 the ground under the pond is
    level (the water's surface is flat, so no grass pokes through it), blending back into the dome round its edge."""
    z = _dome(isl, x, y)
    if isl is ISLANDS['A']:
        pc = pond_centre()
        r = math.hypot(x - pc.x, y - pc.y)
        if r < POND_R * 1.45:
            level = _dome(isl, pc.x, pc.y)
            t = max(0.0, min(1.0, (POND_R * 1.45 - r) / (POND_R * 0.5)))
            t = t * t * (3 - 2 * t)
            z = z + (level - z) * t
    return z


def island_at(x, y):
    for key, isl in ISLANDS.items():
        cx, cy = isl['c']
        if math.hypot((x - cx) / isl['rx'], (y - cy) / isl['ry']) < 1.25:
            return isl
    return None


def ground(x, y):
    isl = island_at(x, y)
    return top_z(isl, x, y) if isl else 0.0


N_ANG = 64
N_RING = 9


def _top_rings(isl, max_d=1.0, rings=N_RING):
    cx, cy = isl['c']
    verts = [Vector((cx, cy, top_z(isl, cx, cy)))]
    for k in range(1, rings + 1):
        d = max_d * k / rings
        for j in range(N_ANG):
            a = j / N_ANG * math.tau
            ox, oy = outline(isl, a)
            x, y = cx + (ox - cx) * d, cy + (oy - cy) * d
            verts.append(Vector((x, y, top_z(isl, x, y))))
    faces = []
    for j in range(N_ANG):
        faces.append((0, 1 + j, 1 + (j + 1) % N_ANG))
    for k in range(rings - 1):
        r0, r1 = 1 + k * N_ANG, 1 + (k + 1) * N_ANG
        for j in range(N_ANG):
            j2 = (j + 1) % N_ANG
            faces.append((r0 + j, r1 + j, r1 + j2, r0 + j2))
    return verts, faces


def island(key):
    """The grass top (SKY_Grass, curling over the lip) and the rocky underside (SKY_Rock) with hanging rocks."""
    isl = ISLANDS[key]
    cx, cy = isl['c']
    rnd = random.Random(isl['seed'] * 7)
    verts, faces = _top_rings(isl)
    # the grass curls over the edge: a lip ring 0.18 m out and 0.14 m down
    edge0 = 1 + (N_RING - 1) * N_ANG
    lip0 = len(verts)
    for j in range(N_ANG):
        a = j / N_ANG * math.tau
        ox, oy = outline(isl, a)
        n = Vector((ox - cx, oy - cy, 0)).normalized()
        verts.append(Vector((ox, oy, -0.14)) + n * 0.18)
    for j in range(N_ANG):
        j2 = (j + 1) % N_ANG
        faces.append((edge0 + j, lip0 + j, lip0 + j2, edge0 + j2))
    top = mesh_obj('Island%s_Top' % key, verts, faces)
    grass_a, grass_b, grass_c = lin('#e9f2b8'), lin('#cfe39a'), lin('#f2e7a6')

    def grass_col(p, n):
        t = 0.5 + 0.5 * math.sin(p.x * 0.9 + p.y * 1.3) * math.cos(p.y * 0.7 - p.x * 0.4)
        c = mix(grass_a, grass_b, t)
        rim = math.hypot((p.x - cx) / isl['rx'], (p.y - cy) / isl['ry'])
        return mix(c, grass_c, (rim - 0.8) * 3)
    assign(top, 'SKY_Grass', colors=grass_col)
    box_uv(top, tile=2.4)
    smooth(top, 60)

    # the underside: rings from the lip down to the tip, narrowing, with rocky noise
    rings = 12
    under = []
    ring_pts = []
    for k in range(rings + 1):
        t = k / rings
        z = -0.14 - 0.32 if k == 0 else -0.46 - isl['depth'] * (t ** 0.85)
        f = 1.0 if k == 0 else (1 - t) ** 1.45
        ring = []
        for j in range(N_ANG):
            a = j / N_ANG * math.tau
            ox, oy = outline(isl, a)
            n = Vector((ox - cx, oy - cy, 0))
            jitter = 1.0 if k == 0 else (0.9 + 0.2 * rnd.random())
            base = Vector((cx, cy, 0)) + n * (f * jitter) + n.normalized() * (0.18 if k == 0 else 0.0)
            base.z = z + (0 if k == 0 else rnd.uniform(-0.25, 0.25) * (1 - t))
            ring.append(len(under))
            under.append(base)
        ring_pts.append(ring)
    tip = len(under)
    under.append(Vector((cx + rnd.uniform(-0.6, 0.6), cy + rnd.uniform(-0.6, 0.6), -0.46 - isl['depth'] - 0.8)))
    uf = []
    # lip (grass edge) to the first rock ring
    lipring = []
    for j in range(N_ANG):
        lipring.append(len(under))
        under.append(verts[lip0 + j].copy())
    for j in range(N_ANG):
        j2 = (j + 1) % N_ANG
        uf.append((lipring[j2], ring_pts[0][j2], ring_pts[0][j], lipring[j]))
    for k in range(rings):
        for j in range(N_ANG):
            j2 = (j + 1) % N_ANG
            a, b = ring_pts[k], ring_pts[k + 1]
            if k == rings - 1:
                uf.append((a[j2], tip, a[j]))
            else:
                uf.append((a[j2], b[j2], b[j], a[j]))
    rock = mesh_obj('Island%s_Under' % key, under, uf)
    orient_out(rock, (cx, cy))
    rock_hi, rock_lo = lin('#f3e6d3'), lin('#8d7f99')

    def rock_col(p, n):
        t = min(1.0, max(0.0, -p.z / (isl['depth'] + 0.8)))
        c = mix(rock_hi, rock_lo, t ** 0.8)
        g = 0.9 + 0.1 * math.sin(p.x * 2.1 + p.z * 1.7)
        return (c[0] * g, c[1] * g, c[2] * g, 1.0)
    assign(rock, 'SKY_Rock', colors=rock_col)
    box_uv(rock, tile=7.0)
    smooth(rock, 50)

    # hanging rocks (stalactites), each starting inside the underside
    hang = []
    for k in range(6):
        a = rnd.uniform(0, math.tau)
        t = rnd.uniform(0.28, 0.6)
        ox, oy = outline(isl, a)
        f = (1 - t) ** 1.45 * 0.72
        x, y = cx + (ox - cx) * f, cy + (oy - cy) * f
        z = -0.46 - isl['depth'] * (t ** 0.85) + 0.6
        length = rnd.uniform(1.6, 3.6)
        r = rnd.uniform(0.45, 0.9)
        bpy.ops.mesh.primitive_cone_add(vertices=9, radius1=r, radius2=0.02, depth=length,
                                        location=(x, y, z - length / 2), rotation=(rnd.uniform(-0.15, 0.15), rnd.uniform(-0.15, 0.15), 0))
        c = bpy.context.active_object
        c.name = 'Island%s_Hang%d' % (key, k)
        for v in c.data.vertices:
            if v.co.z > -length / 2 + 0.01:
                v.co.x += rnd.uniform(-0.08, 0.08)
                v.co.y += rnd.uniform(-0.08, 0.08)
        hang.append(c)
    for c in hang:
        bpy.context.view_layer.update()
        dio.select_only(c)
        bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
        fix_normals(c)
        assign(c, 'SKY_Rock', colors=rock_col)
        box_uv(c, tile=7.0)
    return top, rock, hang


# ------------------------------------------------------------------------------------------------ bridge
def deck_z(x):
    x = max(-BRIDGE_HALF, min(BRIDGE_HALF, x))
    return 0.08 + 0.46 * (1 - (x / BRIDGE_HALF) ** 2)


ARCH_R = (BRIDGE_HALF ** 2 + 1.1 ** 2) / (2 * 1.1)
ARCH_ZC = -0.2 - ARCH_R


def arch_z(x):
    return ARCH_ZC + math.sqrt(max(0.0, ARCH_R ** 2 - x * x))


def bridge():
    xs = [-BRIDGE_HALF + i * 0.2 for i in range(int(2 * BRIDGE_HALF / 0.2) + 1)]
    W = DECK_HALF_W
    # deck surface (flagstone picture)
    dv, dfc = [], []
    for i, x in enumerate(xs):
        dv += [Vector((x, -W, deck_z(x))), Vector((x, W, deck_z(x)))]
        if i:
            b = 2 * (i - 1)
            dfc.append((b, b + 2, b + 3, b + 1))
    deck = mesh_obj('Bridge_Deck', dv, dfc)
    assign(deck, 'SKY_Path', '#f6eee2')
    box_uv(deck, tile=2.0)
    dio.mark_floor(deck)
    # the body: front, back and the arch's underside, down to the intrados
    bv, bf = [], []
    for i, x in enumerate(xs):
        top, bot = deck_z(x), arch_z(x)
        bv += [Vector((x, -W, top)), Vector((x, -W, bot)), Vector((x, W, bot)), Vector((x, W, top))]
        if i:
            b = 4 * (i - 1)
            n = b + 4
            bf += [(b, b + 1, n + 1, n), (b + 2, b + 3, n + 3, n + 2), (b + 1, b + 2, n + 2, n + 1)]
    last = 4 * (len(xs) - 1)
    bf += [(0, 3, 2, 1), (last, last + 1, last + 2, last + 3)]
    body = fix_normals(mesh_obj('Bridge_Body', bv, bf))
    shade_lo, shade_hi = lin('#a99c96'), lin('#fff3e4')
    assign(body, 'SKY_Stone', colors=lambda p, n: mix(shade_hi, shade_lo, (deck_z(p.x) - p.z) / 2.2))
    box_uv(body, tile=2.5)
    parts = [deck, body]
    # voussoirs: wedge stones round the arch on both faces, a keystone in the middle
    rnd = random.Random(5)
    n_v = 21
    a_end = math.asin(6.6 / ARCH_R)
    for side in (-1, 1):
        for k in range(n_v):
            a0 = -a_end + 2 * a_end * k / n_v + 0.004
            a1 = -a_end + 2 * a_end * (k + 1) / n_v - 0.004
            key = k == n_v // 2
            r_in, r_out = ARCH_R - 0.03, ARCH_R + (0.62 if key else 0.5)
            proud = 0.07 if key else 0.04
            y0, y1 = side * W, side * (W + proud)
            pts = []
            for a in (a0, a1):
                for r in (r_in, r_out):
                    pts.append((math.sin(a) * r, ARCH_ZC + math.cos(a) * r))
            v = [Vector((px, yy, pz)) for yy in (y0, y1) for (px, pz) in pts]
            f = [(0, 1, 3, 2), (4, 6, 7, 5), (0, 4, 5, 1), (2, 3, 7, 6), (1, 5, 7, 3), (0, 2, 6, 4)]
            st = fix_normals(mesh_obj('Bridge_Voussoir%d_%d' % (side, k), v, f))
            tone = lin('#fff6ea' if key else ('#f1e4d4' if k % 2 else '#e6d8c8'))
            assign(st, 'SKY_Stone', colors=lambda p, n, tone=tone: tone)
            box_uv(st, tile=2.5)
            parts.append(st)
    # parapets: two courses of blocks and a cap, broken by three posts per side
    posts_x = (-6.6, 0.0, 6.6)
    lantern_tops = []
    for side in (-1, 1):
        yc = side * (W - 0.15)
        for course in range(2):
            x = -6.6 + 0.26
            while x < 6.6 - 0.26:
                if any(abs(x - px) < 0.3 for px in posts_x):
                    x += 0.1
                    continue
                L = rnd.uniform(0.42, 0.78)
                x1 = min(x + L, 6.6 - 0.25)
                for px in posts_x:
                    if x < px - 0.25 < x1:
                        x1 = px - 0.25
                if x1 - x < 0.12:
                    x = x1 + 0.52
                    continue
                xm = (x + x1) / 2
                # 3 Dec 2026 (QA): the courses touch (0.28 m each, the bevel draws the joint); a 2 cm gap left a slit
                # that showed the sky through the parapet
                z0 = deck_z(xm) + course * 0.28
                slope = math.atan((deck_z(x1) - deck_z(x)) / (x1 - x))
                b = dio.box('Bridge_Block', (x1 - x - 0.018, 0.3 - rnd.uniform(0, 0.03), 0.28),
                            (xm, yc + rnd.uniform(-0.012, 0.012), z0 + 0.14), '#ffffff', bevel=0.025,
                            rot=(0, -slope, rnd.uniform(-0.01, 0.01)), smooth=False)
                tone = lin(rnd.choice(('#f6ebdd', '#e9dccb', '#fbf2e6', '#ded0bf')))
                assign(b, 'SKY_Stone', colors=lambda p, n, tone=tone: tone)
                box_uv(b, tile=2.5)
                parts.append(b)
                x = x1 + 0.018
        # the cap: slabs along the top
        x = -6.6 + 0.26
        while x < 6.6 - 0.26:
            x1 = min(x + 0.9, 6.6 - 0.26)
            for px in posts_x:
                if x < px - 0.27 < x1:
                    x1 = px - 0.27
            if x1 - x > 0.1:
                xm = (x + x1) / 2
                slope = math.atan((deck_z(x1) - deck_z(x)) / (x1 - x))
                c = dio.box('Bridge_Cap', (x1 - x - 0.012, 0.38, 0.1), (xm, yc, deck_z(xm) + 0.56 + 0.05),
                            '#ffffff', bevel=0.03, rot=(0, -slope, 0), smooth=False)
                assign(c, 'SKY_Stone', '#fff4e6')
                box_uv(c, tile=2.5)
                parts.append(c)
            x = x1 + 0.56 if any(abs(x1 - (px - 0.27)) < 1e-6 for px in posts_x) else x1 + 0.012
        # 3 Dec 2026 (the developer: "There's a gap at the bridge, it is not connected and look seperated"): the joints
        # between the blocks, between the cap slabs and beside the posts showed the sky. A solid core now runs inside
        # each parapet from end post to end post, a little thinner than the blocks, so every joint shows dark
        # mortar-coloured stone instead.
        cv, cf = [], []
        half_t = 0.11
        xs_core = [-6.6 + i * 0.2 for i in range(int(13.2 / 0.2) + 1)]
        for i, x in enumerate(xs_core):
            zb, zt = deck_z(x) - 0.03, deck_z(x) + 0.585
            cv += [Vector((x, yc - half_t, zb)), Vector((x, yc - half_t, zt)), Vector((x, yc + half_t, zt)),
                   Vector((x, yc + half_t, zb))]
            if i:
                b, n = 4 * (i - 1), 4 * i
                cf += [(b, n, n + 1, b + 1), (b + 1, n + 1, n + 2, b + 2), (b + 2, n + 2, n + 3, b + 3)]
        last = 4 * (len(xs_core) - 1)
        cf += [(0, 1, 2, 3), (last + 3, last + 2, last + 1, last)]
        core = fix_normals(mesh_obj('Bridge_ParapetCore%d' % (side + 1), cv, cf))
        mortar = lin('#9d8f80')
        assign(core, 'SKY_Stone', colors=lambda p, n, c=mortar: c)
        box_uv(core, tile=2.5)
        parts.append(core)
        for px in posts_x:
            zb = deck_z(px)
            p = dio.box('Bridge_Post', (0.46, 0.46, 0.95), (px, yc, zb + 0.475), '#ffffff', bevel=0.03, smooth=False)
            assign(p, 'SKY_Stone', '#f4e8d8')
            box_uv(p, tile=2.5)
            # (sunk 5 mm into the post: a cap resting exactly on it read as a separate, floating part in QA)
            cap = dio.box('Bridge_PostCap', (0.56, 0.56, 0.12), (px, yc, zb + 0.95 + 0.055), '#ffffff', bevel=0.03,
                          smooth=False)
            assign(cap, 'SKY_Stone', '#fff6ea')
            box_uv(cap, tile=2.5)
            parts += [p, cap]
            lantern_tops.append(Vector((px, yc, zb + 1.07)))
    return parts, lantern_tops


def lantern(base, idx):
    """A small iron lantern with warm glass on a post's cap. Not used since 3 Dec 2026: the developer found its glass
    stopped short of the roof and asked for more detail; the posts now carry Poly Haven's Wooden Lantern 01
    (sky_island_assets.lantern)."""
    x, y, z = base
    parts = [dio.box('Lantern%d_Base' % idx, (0.3, 0.3, 0.05), (x, y, z + 0.025), '#3a302a', bevel=0.01, smooth=False)]
    for sx in (-1, 1):
        for sy in (-1, 1):
            parts.append(dio.box('Lantern%d_Rail' % idx, (0.035, 0.035, 0.34), (x + sx * 0.12, y + sy * 0.12, z + 0.22),
                                 '#3a302a', bevel=0.004, smooth=False))
    glow = dio.box('Lantern%d_Glass' % idx, (0.21, 0.21, 0.3), (x, y, z + 0.2), '#ffcf7a', bevel=0.0, mat='DIO_Glow',
                   smooth=False)
    roof = dio.cyl('Lantern%d_Roof' % idx, 0.22, 0.16, (x, y, z + 0.47), '#3a302a', verts=4, r2=0.02, bevel=0.0,
                   rot=(0, 0, math.pi / 4))
    ring = dio.torus('Lantern%d_Ring' % idx, 0.045, 0.012, (x, y, z + 0.58), '#3a302a', rot=(math.pi / 2, 0, 0),
                     segs=(12, 6))
    return parts + [glow, roof, ring]


# ------------------------------------------------------------------------------------------------ tower and door
def _door_frame():
    """Door centre on the wall's outer face, outward normal, tangent (to the right as seen from outside)."""
    n = Vector((math.cos(DOOR_AZ), math.sin(DOOR_AZ), 0))
    t = Vector((-n.y, n.x, 0))
    c = Vector((TOWER[0], TOWER[1], 0)) + n * TOWER_R
    return c, n, t


def tower():
    tx, ty = TOWER
    isl = ISLANDS['B']
    zb = top_z(isl, tx, ty) - 0.35
    H = 4.7
    parts = []
    wall = dio.cyl('Tower_Wall', TOWER_R, H, (tx, ty, zb + H / 2), '#ffffff', verts=40, bevel=0.0, smooth=False)
    inner = dio.cutter_cyl(TOWER_R - 0.34, H + 0.4, (tx, ty, zb + H / 2 + 0.25), verts=40)
    dio.cut(wall, inner)
    c, n, t = _door_frame()
    door_z = ground(c.x, c.y) + 0.12
    rot = (0, 0, DOOR_AZ)
    dio.cut(wall, dio.cutter_box((1.2, 1.14, 1.5), (c.x, c.y, door_z + 0.75), rot=rot))
    dio.cut(wall, dio.cutter_cyl(0.57, 1.2, (c.x, c.y, door_z + 1.48), rot=(math.pi / 2, 0, DOOR_AZ + math.pi / 2), verts=24))
    windows = []
    for k, da in enumerate((-68.0, 64.0)):
        a = DOOR_AZ + math.radians(da)
        wn = Vector((math.cos(a), math.sin(a), 0))
        wc = Vector((tx, ty, 0)) + wn * TOWER_R
        wz = zb + 3.05
        dio.cut(wall, dio.cutter_box((1.0, 0.5, 0.62), (wc.x, wc.y, wz), rot=(0, 0, a)))
        dio.cut(wall, dio.cutter_cyl(0.25, 1.0, (wc.x, wc.y, wz + 0.31), rot=(math.pi / 2, 0, a + math.pi / 2), verts=16))
        windows.append((wc, wn, wz, a))
    clean_degenerate(wall)
    lo, hi, inside = lin('#cbbdb2'), lin('#fff3e6'), lin('#5a4438')

    def wall_col(p, nrm):
        r = math.hypot(p.x - tx, p.y - ty)
        if r < TOWER_R - 0.2:
            return inside
        return mix(lo, hi, (p.z - zb) / 1.6)
    assign(wall, 'SKY_Stone', colors=wall_col)
    cyl_uv(wall, TOWER, tile=2.5, radius=TOWER_R)
    smooth(wall, 30)
    parts.append(wall)
    # plinth and a string course
    # its foot goes 5 cm below the wall's so the two bottoms are not one plane (QA, 3 Dec 2026)
    plinth = dio.cyl('Tower_Plinth', TOWER_R + 0.14, 0.67, (tx, ty, zb + 0.285), '#ffffff', verts=40, bevel=0.03, smooth=False)
    dio.cut(plinth, dio.cutter_box((1.2, 1.18, 1.2), (c.x, c.y, door_z + 0.3), rot=rot))
    assign(plinth, 'SKY_Stone', '#d9cbbd')
    cyl_uv(plinth, TOWER, tile=2.5, radius=TOWER_R)
    course = dio.cyl('Tower_Course', TOWER_R + 0.08, 0.14, (tx, ty, zb + 2.35), '#ffffff', verts=40, bevel=0.02, smooth=False)
    dio.cut(course, dio.cutter_box((1.3, 1.3, 0.4), (c.x, c.y, zb + 2.35), rot=rot))
    assign(course, 'SKY_Stone', '#fff4e8')
    cyl_uv(course, TOWER, tile=2.5, radius=TOWER_R)
    parts += [plinth, course]
    # floor inside, warm and dark, and a small lamp on the back wall (seen through the open door)
    floor = dio.cyl('Tower_Floor', TOWER_R - 0.3, 0.1, (tx, ty, door_z - 0.03), '#4a372c', verts=32, bevel=0.0)
    lamp = dio.ball('Tower_Lamp', 0.13, (tx - n.x * (TOWER_R - 0.46), ty - n.y * (TOWER_R - 0.46), door_z + 1.6), '#ffc46b',
                    mat='DIO_Glow')
    parts += [floor, lamp]
    # roof
    roof_base = zb + H
    prof = [(TOWER_R + 0.42, 0.0), (TOWER_R + 0.3, 0.18), (1.6, 1.2), (0.9, 2.2), (0.35, 2.95), (0.04, 3.3)]
    me = bpy.data.meshes.new('Tower_Roof')
    bm = bmesh.new()
    segs = 40
    rings = []
    for (r, h) in prof:
        ring = [bm.verts.new((tx + r * math.cos(j / segs * math.tau), ty + r * math.sin(j / segs * math.tau), roof_base - 0.1 + h))
                for j in range(segs)]
        rings.append(ring)
    for a, b in zip(rings, rings[1:]):
        for j in range(segs):
            bm.faces.new((a[j], a[(j + 1) % segs], b[(j + 1) % segs], b[j]))
    bm.faces.new(list(reversed(rings[0])))
    bm.to_mesh(me)
    bm.free()
    roof = bpy.data.objects.new('Tower_Roof', me)
    bpy.context.scene.collection.objects.link(roof)
    assign(roof, 'SKY_Roof', colors=lambda p, nrm: mix(lin('#d4b0a2'), lin('#fff0e6'), (p.z - roof_base) / 3.0))
    cyl_uv(roof, TOWER, tile=2.0, radius=2.2)
    smooth(roof, 35)
    finial = dio.ball('Tower_Finial', 0.12, (tx, ty, roof_base + 3.28), '#d6a54a', mat='DIO_Solid')
    spike = dio.cyl('Tower_Spike', 0.03, 0.6, (tx, ty, roof_base + 3.6), '#3a302a', verts=8, r2=0.005, bevel=0.0)
    parts += [roof, finial, spike]
    # windows: warm glass and a wooden cross
    for k, (wc, wn, wz, a) in enumerate(windows):
        g = dio.box('Tower_WinGlass%d' % k, (0.06, 0.48, 0.6), tuple(wc - wn * 0.18) [:2] + (wz,), '#ffc970', bevel=0.0,
                    mat='DIO_Glow', rot=(0, 0, a), smooth=False)
        gt = dio.cyl('Tower_WinGlassTop%d' % k, 0.24, 0.05, tuple(wc - wn * 0.18)[:2] + (wz + 0.3,), '#ffc970', verts=16,
                     bevel=0.0, mat='DIO_Glow', rot=(math.pi / 2, 0, a + math.pi / 2))
        bar = dio.box('Tower_WinBar%d' % k, (0.06, 0.05, 0.86), tuple(wc - wn * 0.14)[:2] + (wz + 0.08,), '#5a3d2a',
                      bevel=0.0, rot=(0, 0, a), smooth=False)
        bar2 = dio.box('Tower_WinBarH%d' % k, (0.06, 0.46, 0.05), tuple(wc - wn * 0.14)[:2] + (wz + 0.06,), '#5a3d2a',
                       bevel=0.0, rot=(0, 0, a), smooth=False)
        sill = dio.box('Tower_WinSill%d' % k, (0.22, 0.64, 0.07), tuple(wc + wn * 0.02)[:2] + (wz - 0.33,), '#ffffff',
                       bevel=0.015, rot=(0, 0, a), smooth=False)
        assign(sill, 'SKY_Stone', '#fff6ea')
        box_uv(sill, tile=2.5)
        parts += [g, gt, bar, bar2, sill]
    # the door's stone frame: an arch of voussoirs and two jambs
    for k in range(9):
        a0 = math.pi * k / 9 + 0.01
        a1 = math.pi * (k + 1) / 9 - 0.01
        pts = []
        for a in (a0, a1):
            for r in (0.58, 0.82):
                pts.append((math.cos(a) * r, math.sin(a) * r))
        v = []
        for depth in (0.05, -0.06):
            for (u, w) in pts:
                v.append(c + t * u + n * depth + Vector((0, 0, door_z + 1.48 + w)))
        f = [(0, 1, 3, 2), (4, 6, 7, 5), (0, 4, 5, 1), (2, 3, 7, 6), (1, 5, 7, 3), (0, 2, 6, 4)]
        st = fix_normals(mesh_obj('Tower_DoorArch%d' % k, v, f))
        assign(st, 'SKY_Stone', '#fff7ec' if k == 4 else '#efe2d2')
        box_uv(st, tile=2.5)
        parts.append(st)
    for s in (-1, 1):
        jamb = dio.box('Tower_DoorJamb', (0.16, 0.26, 1.5), tuple(c + t * s * 0.7 + n * 0.0)[:2] + (door_z + 0.75,),
                       '#ffffff', bevel=0.02, rot=(0, 0, DOOR_AZ), smooth=False)
        assign(jamb, 'SKY_Stone', '#f2e6d8')
        box_uv(jamb, tile=2.5)
        parts.append(jamb)
    step = dio.cyl('Tower_Step', 0.85, 0.14, tuple(c + n * 0.35)[:2] + (door_z - 0.05,), '#ffffff', verts=24, bevel=0.02,
                   smooth=False)
    dio.cut(step, dio.cutter_box((2.0, 2.0, 0.6), tuple(c - n * 1.0)[:2] + (door_z,), rot=rot))
    assign(step, 'SKY_Stone', '#e8dccd')
    box_uv(step, tile=2.5)
    parts.append(step)
    return parts, door_z


def door(door_z):
    """Hinge_Door: arched planks with two iron straps and a ring, origin on the hinge (the right jamb seen from
    outside), shut; Unity swings it inwards."""
    c, n, t = _door_frame()
    w, hr, th = 0.56, 1.48, 0.08
    prof = [(-w, 0.0), (w, 0.0), (w, hr)]
    for k in range(1, 12):
        a = math.pi * k / 12
        prof.append((math.cos(a) * w, hr + math.sin(a) * w))
    prof.append((-w, hr))
    back = -0.12
    v = []
    for d in (back, back - th):
        for (u, h) in prof:
            v.append(c + t * u + n * d + Vector((0, 0, door_z + h)))
    m = len(prof)
    f = [tuple(range(m)), tuple(range(2 * m - 1, m - 1, -1))]
    for i in range(m):
        i2 = (i + 1) % m
        f.append((i, i + m, i2 + m, i2))
    d = mesh_obj('Hinge_Door', v, f)
    # outward face first: fix winding so normals point out
    bm = bmesh.new()
    bm.from_mesh(d.data)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bm.to_mesh(d.data)
    bm.free()
    assign(d, 'SKY_Wood', '#e9c9a4')
    # planks run up the door: u along the tangent, v up
    me = d.data
    uv = me.uv_layers.new(name='UVMap')
    for poly in me.polygons:
        for li in poly.loop_indices:
            p = me.vertices[me.loops[li].vertex_index].co
            uv.data[li].uv = ((p - c).dot(t) / 1.4 + 0.3, (p.z - door_z) / 1.4)
    straps = []
    for h in (0.35, 1.25):
        s = dio.box('Door_Strap', (0.03, 1.08, 0.07), tuple(c + n * (back + 0.012))[:2] + (door_z + h,), '#2f2a26', bevel=0.0,
                    rot=(0, 0, DOOR_AZ), smooth=False)
        straps.append(s)
    ring = dio.torus('Door_Ring', 0.07, 0.014, tuple(c + n * (back + 0.045) - t * 0.32)[:2] + (door_z + 0.95,), '#2f2a26',
                     rot=(math.pi / 2, 0, DOOR_AZ + math.pi / 2), segs=(14, 6))
    knob = dio.ball('Door_Knob', 0.035, tuple(c + n * (back + 0.03) - t * 0.32)[:2] + (door_z + 1.03,), '#2f2a26')
    door_obj = dio.join([d] + straps + [ring, knob], 'Hinge_Door')
    hinge = c + t * w + n * (back - th / 2) + Vector((0, 0, door_z))
    dio.set_origin(door_obj, hinge)
    # the doorway the tutorial measures, and where the player stands to open it
    dv = []
    for (u, h) in [(-0.6, 0), (0.6, 0), (0.6, 2.06), (-0.6, 2.06)]:
        dv.append(c + t * u + n * 0.02 + Vector((0, 0, door_z + h)))
    mark = mesh_obj('Mark_Doorway', dv, [(0, 1, 2, 3)])
    assign(mark, 'DIO_Solid', '#ff00ff')
    return door_obj, mark


def marks(door_z):
    c, n, t = _door_frame()
    out = []

    def mark(name, x, y, z, size=0.3, facing=None):
        v = [Vector((x - size, y - size, z)), Vector((x + size, y - size, z)), Vector((x + size, y + size, z)),
             Vector((x - size, y + size, z))]
        o = mesh_obj(name, v, [(0, 1, 2, 3)])
        assign(o, 'DIO_Solid', '#ff00ff')
        out.append(o)
        return o
    stand = c + n * 1.45
    mark('Mark_DoorStand', stand.x, stand.y, ground(stand.x, stand.y) + 0.01, 0.2)
    mark('Mark_StartPoint', START[0], START[1], ground(*START) + 0.01, 0.2)
    mark('Mark_TapHere', TAP_HERE[0], TAP_HERE[1], ground(*TAP_HERE) + 0.01, 0.2)
    return out, stand


def walk_and_tap_areas():
    """Mark_WalkArea (NavMesh source) and Mark_TapArea (tap target)."""
    out = []
    for name, inset_d, deck_w in (('Mark_WalkArea', 0.86, DECK_HALF_W - 0.34), ('Mark_TapArea', 1.0, DECK_HALF_W)):
        verts, faces = [], []
        for key, isl in ISLANDS.items():
            v, f = _top_rings(isl, max_d=inset_d, rings=6)
            off = len(verts)
            verts += [p + Vector((0, 0, 0.015)) for p in v]
            faces += [tuple(i + off for i in fc) for fc in f]
        xs = [-BRIDGE_HALF + i * 0.25 for i in range(int(2 * BRIDGE_HALF / 0.25) + 1)]
        off = len(verts)
        for i, x in enumerate(xs):
            verts += [Vector((x, -deck_w, deck_z(x) + 0.015)), Vector((x, deck_w, deck_z(x) + 0.015))]
            if i:
                b = off + 2 * (i - 1)
                faces.append((b, b + 2, b + 3, b + 1))
        o = mesh_obj(name, verts, faces)
        assign(o, 'DIO_Solid', '#ff00ff')
        out.append(o)
    return out


# ------------------------------------------------------------------------------------------------ the sign
def sign():
    x, y = 8.3, -1.9
    z = ground(x, y)
    yaw = math.radians(-12)
    parts = []
    for s in (-1, 1):
        p = dio.box('Sign_Post', (0.11, 0.11, 1.45), (x + s * 0.52 * math.cos(yaw), y + s * 0.52 * math.sin(yaw), z + 0.62),
                    '#ffffff', bevel=0.012, rot=(0, 0, yaw), smooth=False)
        assign(p, 'SKY_Wood', '#c59b74')
        box_uv(p, tile=1.4)
        parts.append(p)
    board = dio.box('Sign_Board', (1.22, 0.07, 0.56), (x, y - 0.06, z + 1.05), '#ffffff', bevel=0.015, rot=(0, 0, yaw),
                    smooth=False)
    assign(board, 'SKY_Wood', '#f0d5b4')
    box_uv(board, tile=1.4)
    roofl = dio.box('Sign_Top', (1.36, 0.16, 0.06), (x, y - 0.06, z + 1.36), '#ffffff', bevel=0.012, rot=(0, 0, yaw),
                    smooth=False)
    assign(roofl, 'SKY_Wood', '#a87d59')
    box_uv(roofl, tile=1.4)
    parts += [board, roofl]
    fx, fy = x + math.sin(yaw) * 0.1, y - 0.06 - math.cos(yaw) * 0.04
    v = [Vector((fx - 0.5 * math.cos(yaw), fy - 0.5 * math.sin(yaw), z + 0.82)),
         Vector((fx + 0.5 * math.cos(yaw), fy + 0.5 * math.sin(yaw), z + 0.82)),
         Vector((fx + 0.5 * math.cos(yaw), fy + 0.5 * math.sin(yaw), z + 1.28)),
         Vector((fx - 0.5 * math.cos(yaw), fy - 0.5 * math.sin(yaw), z + 1.28))]
    face = mesh_obj('Mark_SignFace', v, [(0, 1, 2, 3)])
    assign(face, 'DIO_Solid', '#ff00ff')
    return parts, face


# ------------------------------------------------------------------------------------------------ paths
def flagstones(name, a, b, seed, spacing=0.72, avoid=()):
    rnd = random.Random(seed)
    a, b = Vector(a), Vector(b)
    L = (b - a).length
    dirv = (b - a).normalized()
    side = Vector((-dirv.y, dirv.x))
    parts = []
    k = 0
    s = 0.0
    while s <= L:
        p = a + dirv * s + side * rnd.uniform(-0.18, 0.18) * (1 if k % 2 else -1)
        r = rnd.uniform(0.28, 0.38)
        n = rnd.randint(6, 8)
        z = ground(p.x, p.y) + 0.02
        v = []
        for j in range(n):
            ang = j / n * math.tau + rnd.uniform(-0.2, 0.2)
            rr = r * rnd.uniform(0.82, 1.08)
            v.append(Vector((p.x + math.cos(ang) * rr, p.y + math.sin(ang) * rr * 0.85, z + 0.012)))
        vb = [Vector((q.x, q.y, z - 0.07)) for q in v]
        f = [tuple(range(n)), tuple(range(2 * n - 1, n - 1, -1))] + [(j, (j + 1) % n, n + (j + 1) % n, n + j) for j in range(n)]
        st = mesh_obj('%s_%d' % (name, k), v + vb, f)
        bm = bmesh.new()
        bm.from_mesh(st.data)
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
        bm.to_mesh(st.data)
        bm.free()
        tone = lin(rnd.choice(('#fff7ee', '#efe4d6', '#f6ead9')))
        assign(st, 'SKY_Path', colors=lambda pp, nn, tone=tone: tone)
        box_uv(st, tile=2.0)
        dio.mark_floor(st)
        parts.append(st)
        s += spacing * rnd.uniform(0.9, 1.1)
        k += 1
    return parts


# ------------------------------------------------------------------------------------------------ water
def streak_texture():
    """The waterfall's picture (made here, our own): pale streaks on light aqua, tiling, 128 × 256."""
    os.makedirs(GEN_DIR, exist_ok=True)
    path = os.path.join(GEN_DIR, 'T_SKY_WaterStreaks.png')
    W, H = 128, 256
    img = bpy.data.images.get('T_SKY_WaterStreaks') or bpy.data.images.new('T_SKY_WaterStreaks', W, H, alpha=True)
    rnd = random.Random(3)
    cols = [rnd.random() for _ in range(W)]
    # smooth the column brightness so streaks are a few pixels wide
    sm = [(cols[(i - 2) % W] + cols[(i - 1) % W] + cols[i] + cols[(i + 1) % W] + cols[(i + 2) % W]) / 5 for i in range(W)]
    phase = [rnd.uniform(0, math.tau) for _ in range(W)]
    px = []
    for yy in range(H):
        for xx in range(W):
            s = sm[xx]
            wob = 0.5 + 0.5 * math.sin(yy / H * math.tau * 3 + phase[xx])
            v = 0.72 + 0.28 * max(0.0, (s - 0.45) * 2.2) * (0.6 + 0.4 * wob)
            px += [0.80 * v + 0.2, 0.93 * v + 0.07, 1.0, 1.0]
    img.pixels = px
    img.filepath_raw = path
    img.file_format = 'PNG'
    img.save()
    return path


def water():
    """The pond (3 Dec 2026 polish: semi-realistic water; its stream and waterfall were taken out the same day at the
    developer's request). The mesh carries masks for the Recreo/3D/Water shader in its vertex colour: red = foam (round
    the pond's rim), green = falling water (0 here), blue = depth (deep in the pond's middle), alpha = opacity (1).
    UVs are in metres so the ripples keep their size."""
    isl = ISLANDS['A']
    cx, cy = isl['c']
    ex, ey = outline(isl, WATERFALL_AZ)
    edge = Vector((ex, ey, 0.0))
    centre = Vector((cx, cy, 0))
    outn = (edge - centre).normalized()
    pond_c = pond_centre()
    parts = []

    def masked(name, v, f, masks, uvs, mat):
        o = mesh_obj(name, v, f)
        me = o.data
        # both layers first, then look them up: adding a layer moves the mesh's corner data, so a reference taken
        # before it points at freed memory (writing through it crashed Blender's save on 3 Dec 2026)
        me.uv_layers.new(name='UVMap')
        me.color_attributes.new('Col', 'BYTE_COLOR', 'CORNER')
        uv = me.uv_layers['UVMap']
        ca = me.color_attributes['Col']
        for poly in me.polygons:
            for li in poly.loop_indices:
                vi = me.loops[li].vertex_index
                uv.data[li].uv = uvs[vi]
                ca.data[li].color = masks[vi]
        me.color_attributes.active_color = ca
        if any(p.normal.z < 0 for p in me.polygons[:4]):
            bm = bmesh.new()
            bm.from_mesh(me)
            bmesh.ops.reverse_faces(bm, faces=bm.faces)
            bm.to_mesh(me)
            bm.free()
        me.materials.append(tex_material(mat))
        for c in list(o.users_collection):
            c.objects.unlink(o)
        dio.collection().objects.link(o)
        return o

    # the pond: an irregular disc in rings over the level ground (top_z), foam round its rim, deep in the middle
    pz = _dome(isl, pond_c.x, pond_c.y) + 0.014
    rings = (0.0, 0.3, 0.55, 0.75, 0.88, 1.0)
    nseg = 40
    v, masks, uvs = [], [], []
    for k, rr in enumerate(rings):
        for j in range(1 if k == 0 else nseg):
            a = j / nseg * math.tau
            rad = pond_rim(a) * rr
            q = Vector((pond_c.x + math.cos(a) * rad, pond_c.y + math.sin(a) * rad, pz))
            v.append(q)
            foam = max(0.0, (rr - 0.78) / 0.22)
            masks.append((foam, 0.0, 1.0 - rr ** 1.6, 1.0))
            uvs.append((q.x, q.y))
    f = [(0, 1 + j, 1 + (j + 1) % nseg) for j in range(nseg)]
    for k in range(len(rings) - 2):
        r0, r1 = 1 + k * nseg, 1 + (k + 1) * nseg
        for j in range(nseg):
            j2 = (j + 1) % nseg
            f.append((r0 + j, r1 + j, r1 + j2, r0 + j2))
    parts.append(masked('Pond_Water', v, f, masks, uvs, 'SKY_Pond'))
    # the ring of mossy rocks (Poly Haven's Rock Moss Set 01) all the way round: since 3 Dec 2026 the pond has no
    # stream and no waterfall (the developer: "Remove the waterfall, just a pond will do"). The same day, after "The
    # rock didn't cover the pond fully": the rocks sit on the water's wobbly edge (pond_rim), their long side along it,
    # packed so they overlap, with smaller stones in the gaps between them.
    rnd = random.Random(9)
    big = 16
    for k in range(big):
        a = k / big * math.tau + rnd.uniform(-0.05, 0.05)
        d = Vector((math.cos(a), math.sin(a), 0))
        p = pond_c + d * (pond_rim(a) * rnd.uniform(1.0, 1.04))
        parts.append(ph.moss_rock('Pond_Stone%d' % k, (p.x, p.y, ph.ground_z(p.x, p.y)), rnd.uniform(0.48, 0.6),
                                  seed=40 + k, sink=0.35, flat=0.7, along=a + math.pi / 2))
    for k in range(big):
        a = (k + 0.5) / big * math.tau + rnd.uniform(-0.04, 0.04)
        d = Vector((math.cos(a), math.sin(a), 0))
        p = pond_c + d * (pond_rim(a) * rnd.uniform(0.98, 1.02))
        parts.append(ph.moss_rock('Pond_Pebble%d' % k, (p.x, p.y, ph.ground_z(p.x, p.y)), rnd.uniform(0.26, 0.34),
                                  seed=60 + k, sink=0.3, flat=0.8, along=a + math.pi / 2))
    return parts, pond_c, edge, outn


# ------------------------------------------------------------------------------------------------ plants
def tufts(name, isl, count, seed, avoid):
    rnd = random.Random(seed)
    cx, cy = isl['c']
    v, f, cols = [], [], []
    palette = [lin(h) for h in ('#a9cf6b', '#8fbf57', '#c3d97a', '#d9d97a')]
    placed = 0
    tries = 0
    while placed < count and tries < count * 20:
        tries += 1
        a = rnd.uniform(0, math.tau)
        d = math.sqrt(rnd.random()) * 0.95
        ox, oy = outline(isl, a)
        x, y = cx + (ox - cx) * d, cy + (oy - cy) * d
        if any(math.hypot(x - ax, y - ay) < ar for (ax, ay, ar) in avoid):
            continue
        z = top_z(isl, x, y)
        col = palette[rnd.randrange(len(palette))]
        for b in range(4):
            ang = rnd.uniform(0, math.tau)
            h = rnd.uniform(0.12, 0.26)
            lean = rnd.uniform(0.02, 0.09)
            bx, by = x + math.cos(ang) * 0.04, y + math.sin(ang) * 0.04
            px, py = -math.sin(ang) * 0.025, math.cos(ang) * 0.025
            i0 = len(v)
            v += [Vector((bx - px, by - py, z - 0.01)), Vector((bx + px, by + py, z - 0.01)),
                  Vector((bx + math.cos(ang) * lean, by + math.sin(ang) * lean, z + h))]
            f.append((i0, i0 + 1, i0 + 2))
            cols += [col, col, col]
        placed += 1
    o = mesh_obj(name, v, f)
    assign(o, 'DIO_Grass', '#ffffff')
    me = o.data
    ca = me.color_attributes['Col']
    for poly in me.polygons:
        for li in poly.loop_indices:
            ca.data[li].color = cols[me.loops[li].vertex_index]
    return o


def flowers(name, isl, clusters, seed, avoid, palette=('#ffd166', '#fff3dd', '#c792ea', '#ff8fab', '#ffb86b')):
    rnd = random.Random(seed)
    cx, cy = isl['c']
    stems, heads = [], []
    for k in range(clusters):
        for _ in range(30):
            a = rnd.uniform(0, math.tau)
            d = rnd.uniform(0.3, 0.88)
            ox, oy = outline(isl, a)
            x, y = cx + (ox - cx) * d, cy + (oy - cy) * d
            if not any(math.hypot(x - ax, y - ay) < ar + 0.4 for (ax, ay, ar) in avoid):
                break
        colour = rnd.choice(palette)
        for j in range(rnd.randint(5, 9)):
            fx, fy = x + rnd.uniform(-0.35, 0.35), y + rnd.uniform(-0.35, 0.35)
            z = ground(fx, fy)
            h = rnd.uniform(0.16, 0.32)
            stems.append(dio.limb('%s_Stem' % name, (fx, fy, z - 0.02), (fx + rnd.uniform(-0.03, 0.03), fy, z + h), 0.008, 0.006,
                                  '#6f9e45', verts=4))
            heads.append(dio.blob('%s_Head' % name, rnd.uniform(0.04, 0.06), (fx, fy, z + h + 0.01), colour, subdiv=1, noise=0.1,
                                  mat='DIO_Foliage', seed=rnd.randrange(9999), scale=(1, 1, 0.55)))
    s = dio.join(stems, name + '_Stems')
    for o in [s]:
        o.data.materials.clear()
        o.data.materials.append(dio.material('DIO_Foliage'))
    return [s, dio.join(heads, name + '_Heads')]


def bushes(isl, spots, seed):
    rnd = random.Random(seed)
    out = []
    for k, (x, y, r) in enumerate(spots):
        z = ground(x, y)
        parts = [dio.blob('Bush%d_%d' % (seed, j), r * rnd.uniform(0.6, 0.9),
                          (x + rnd.uniform(-r, r) * 0.5, y + rnd.uniform(-r, r) * 0.4, z + r * 0.45),
                          rnd.choice(('#6f9e4c', '#5f8f44', '#7aa856')), subdiv=2, noise=0.16, seed=seed * 50 + k * 5 + j,
                          scale=(1, 1, 0.8)) for j in range(3)]
        out.append(dio.join(parts, 'Bush%d_%d' % (seed, k)))
    return out


# ------------------------------------------------------------------------------------------------ dressing by the door
def terracotta_pot(name, loc, R, H, seed):
    """A medium-poly terracotta pot (3 Dec 2026, the developer: "make a proper medium poly pot" with soil): turned on a
    lathe (40 sides) with a real wall, a foot, a tapered body and a rolled rim band, open at the top; a shallow saucer
    under it; soil a little below the rim, slightly mounded and bumpy, with a few pebbles. The clay's colour varies:
    darker and damp at the foot, lighter on the rim band, pale mineral marks below the band, dark inside.
    Returns (parts, soil top z at the middle)."""
    from mathutils import noise
    rnd = random.Random(seed)
    x, y, z = loc
    thick = 0.075 * R
    outer = [(0.0, 0.0), (0.56 * R, 0.0), (0.6 * R, 0.012 * H), (0.62 * R, 0.05 * H), (0.66 * R, 0.2 * H),
             (0.74 * R, 0.48 * H), (0.82 * R, 0.72 * H), (0.84 * R, 0.75 * H), (0.95 * R, 0.765 * H),
             (0.99 * R, 0.8 * H), (1.0 * R, 0.9 * H), (0.985 * R, 0.985 * H)]
    # it stands in its saucer (below), biting 1 mm into the saucer's floor
    base = z - 0.004 + 0.02 * R - 0.001
    pot = dio.lathe(name, dio.shell(outer, thick), '#c4683f', loc=(x, y, base), segs=40)
    clay, clay_dark, clay_light = lin('#c4683f'), lin('#8f4a2c'), lin('#d98a5e')
    mineral = lin('#e9d9c6')

    def clay_colour(q, n):
        h = (q.z - base) / H
        radial = Vector((q.x - x, q.y - y, 0))
        inside = radial.length > 1e-6 and n.dot(radial.normalized()) < -0.2
        if inside:
            return mix(clay_dark, lin('#5e3420'), 0.4)
        c = mix(clay_dark, clay, min(1.0, h / 0.35))
        if h > 0.76:
            c = mix(c, clay_light, 0.55)
        nz = noise.noise(Vector((q.x * 9, q.y * 9, q.z * 9 + seed)))
        if 0.6 < h < 0.76 and nz > 0.25:
            c = mix(c, mineral, min(0.55, (nz - 0.25) * 2.2))
        return mix(c, clay_dark, max(0.0, -nz) * 0.25)
    paint_by(pot, clay_colour)
    parts = [pot]
    # the saucer under it
    sr = 0.72 * R
    saucer = dio.lathe(name + '_Saucer', dio.shell([(0.0, 0.0), (0.62 * R, 0.0), (0.66 * R, 0.01 * H),
                                                     (sr, 0.04 * H)], 0.02 * R), '#b85f3a', loc=(x, y, z - 0.004), segs=36)
    paint_by(saucer, lambda q, n: mix(lin('#b85f3a'), lin('#8a4a2e'), 0.35 if n.z > 0.5 else 0.0))
    parts.append(saucer)
    # the soil: tucked into the wall just below the rim band's inside, mounded and bumpy
    soil_z = base + 0.86 * H
    rin = 0.94 * R
    rings, nseg = (0.0, 0.25, 0.5, 0.75, 1.0), 32
    v, cols = [], []
    for k, rr in enumerate(rings):
        for j in range(1 if k == 0 else nseg):
            a = j / nseg * math.tau
            q = Vector((x + math.cos(a) * rin * rr, y + math.sin(a) * rin * rr, 0))
            bump = noise.noise(Vector((q.x * 30, q.y * 30, seed))) * 0.006 * R / 0.2
            q.z = soil_z + 0.05 * R * (1 - rr * rr) + bump * (1 - rr * 0.5)
            v.append(q)
    f = [(0, 1 + j, 1 + (j + 1) % nseg) for j in range(nseg)]
    for k in range(len(rings) - 2):
        r0, r1 = 1 + k * nseg, 1 + (k + 1) * nseg
        for j in range(nseg):
            j2 = (j + 1) % nseg
            f.append((r0 + j, r1 + j, r1 + j2, r0 + j2))
    soil = mesh_obj(name + '_Soil', v, f)
    fix_up = soil.data.polygons[0].normal.z < 0
    if fix_up:
        bm = bmesh.new()
        bm.from_mesh(soil.data)
        bmesh.ops.reverse_faces(bm, faces=bm.faces)
        bm.to_mesh(soil.data)
        bm.free()
    soil_dark, soil_mid = lin('#3a281d'), lin('#5a4030')
    assign(soil, 'DIO_Solid', colors=lambda q, n: mix(soil_dark, soil_mid,
                                                       0.5 + 0.5 * noise.noise(Vector((q.x * 25, q.y * 25, 3.0 + seed)))))
    for poly in soil.data.polygons:
        poly.use_smooth = True
    parts.append(soil)
    count = rnd.randint(3, 5)
    for k in range(count):
        a = (k + rnd.uniform(-0.25, 0.25)) / count * math.tau   # spread round the pot, never on top of each other
        d = rnd.uniform(0.35, 0.8) * rin
        px, py = x + math.cos(a) * d, y + math.sin(a) * d
        pr = rnd.uniform(0.012, 0.022) * R / 0.2
        pz = soil_z + 0.05 * R * (1 - (d / rin) ** 2) + pr * 0.25
        parts.append(dio.ball(name + '_Pebble%d' % k, pr, (px, py, pz), ('#9d958a', '#b5ab9c', '#7e766c')[k % 3],
                              scale=(1, rnd.uniform(0.7, 1.0), 0.6), segs=10))
    return parts, soil_z + 0.05 * R


def slat_crate(name, centre, z, yaw, size=(0.56, 0.4, 0.3), seed=5):
    """A medium-poly slatted wooden crate (3 Dec 2026, the developer: "a proper medium poly crate", the bottles, cans
    and paper bundle on and by it removed): four corner posts inside, three planks a side with gaps (the short sides'
    top planks split for a hand-hold), a plank floor, bevelled edges, a little sag and twist per plank, nail heads.
    Old Planks 02 (SKY_Wood) in world box mapping, each plank its own shade."""
    rnd = random.Random(seed)
    L, W, Hc = size
    c = Vector((centre[0], centre[1], 0))
    d1 = Vector((math.cos(yaw), math.sin(yaw), 0))
    d2 = Vector((-d1.y, d1.x, 0))
    out = []
    tones = ['#d8b48c', '#cda57b', '#e0bf98', '#c79e74', '#d4ad84']

    def at(u, w, h):
        q = c + d1 * u + d2 * w
        return (q.x, q.y, z + h)

    def plank(nm, u, w, h, sx, sy, sz, tilt=0.0):
        rot = (rnd.uniform(-0.006, 0.006), tilt + rnd.uniform(-0.008, 0.008), yaw + rnd.uniform(-0.006, 0.006))
        o = dio.box(nm, (sx, sy, sz), at(u, w, h), '#ffffff', bevel=0.004, rot=rot, smooth=False)
        assign(o, 'SKY_Wood', rnd.choice(tones))
        box_uv(o, tile=0.9)
        out.append(o)
        return o

    slat_t, post = 0.018, 0.045
    rows = ((0.018, 0.088), (0.112, 0.182), (0.206, 0.276))
    nail_spots = []
    for k, (h0, h1) in enumerate(rows):
        hm, hh = (h0 + h1) / 2, h1 - h0
        for s in (-1, 1):
            # the long sides: full length, outside everything
            plank('%s_SlatL%d%s' % (name, k, 'ab'[s > 0]), 0.0, s * (W / 2 - slat_t / 2), hm, L, slat_t, hh)
            for e in (-1, 1):
                nail_spots.append((e * (L / 2 - post / 2 - slat_t), s * (W / 2 + 0.0005), hm, d2 * s))
            # the short sides: between the long sides' planks; the top one split for a hand-hold
            inner = W - 2 * slat_t - 0.006
            if k == len(rows) - 1:
                piece = (inner - 0.13) / 2
                for e in (-1, 1):
                    plank('%s_SlatS%d%s%s' % (name, k, 'ab'[s > 0], 'lr'[e > 0]), s * (L / 2 - slat_t / 2 - 0.003),
                          e * (0.065 + piece / 2), hm, slat_t, piece, hh)
            else:
                plank('%s_SlatS%d%s' % (name, k, 'ab'[s > 0]), s * (L / 2 - slat_t / 2 - 0.003), 0.0, hm,
                      slat_t, inner, hh)
            for e in (-1, 1):
                nail_spots.append((s * (L / 2 + 0.0005 - 0.003), e * (W / 2 - slat_t - post / 2), hm, d1 * s))
    # corner posts, just inside the planks (they bite 2 mm into them, no touching faces)
    for su in (-1, 1):
        for sw in (-1, 1):
            o = dio.box('%s_Post%d%d' % (name, su > 0, sw > 0), (post, post, Hc - 0.004),
                        at(su * (L / 2 - slat_t - post / 2 + 0.002), sw * (W / 2 - slat_t - post / 2 + 0.002),
                           (Hc - 0.004) / 2), '#ffffff', bevel=0.005, rot=(0, 0, yaw), smooth=False)
            assign(o, 'SKY_Wood', '#b98d63')
            box_uv(o, tile=0.9)
            out.append(o)
    # the floor: four planks across, resting on two battens
    for e in (-1, 1):
        o = dio.box('%s_Batten%d' % (name, e > 0), (L - 2 * slat_t - 0.01, 0.04, 0.016),
                    at(0.0, e * (W / 2 - slat_t - 0.06), 0.008), '#ffffff', bevel=0.003, rot=(0, 0, yaw), smooth=False)
        assign(o, 'SKY_Wood', '#a98058')
        box_uv(o, tile=0.9)
        out.append(o)
    fw = (L - 2 * slat_t - 2 * post - 0.03) / 4
    for k in range(4):
        u = -((L - 2 * slat_t - 2 * post) / 2) + fw / 2 + 0.006 + k * (fw + 0.006)
        plank('%s_Floor%d' % (name, k), u, 0.0, 0.016 + 0.006, fw, W - 2 * slat_t - 0.012, 0.012)
    # nail heads: two per plank end
    k = 0
    for (u, w, h, nrm) in nail_spots:
        for dz in (-0.018, 0.018):
            q = Vector(at(u, w, h + dz))
            o = dio.cyl('%s_Nail%d' % (name, k), 0.0045, 0.004, tuple(q), '#4a4642', verts=8, bevel=0.0,
                        rot=(math.pi / 2, 0, math.atan2(nrm.y, nrm.x) + math.pi / 2))
            out.append(o)
            k += 1
    return out


def dressing():
    c, n, t = _door_frame()
    out = []
    # a bench against the wall, left of the door (seen from outside)
    bc = c - t * 1.55 + n * 0.5
    bz = ground(bc.x, bc.y)
    yaw = DOOR_AZ + math.pi / 2
    seat = dio.box('Bench_Seat', (1.2, 0.36, 0.06), (bc.x, bc.y, bz + 0.44), '#ffffff', bevel=0.012, rot=(0, 0, yaw), smooth=False)
    assign(seat, 'SKY_Wood', '#e8c49a')
    box_uv(seat, tile=1.4)
    out.append(seat)
    for s in (-1, 1):
        leg = dio.box('Bench_Leg', (0.07, 0.32, 0.42), tuple(bc + t * s * 0.5)[:2] + (bz + 0.21,), '#ffffff', bevel=0.008,
                      rot=(0, 0, yaw), smooth=False)
        assign(leg, 'SKY_Wood', '#b98d63')
        box_uv(leg, tile=1.4)
        out.append(leg)
    # flower pots, right of the door (3 Dec 2026: proper pots with soil, spaced so they never overlap)
    for k, (u, w, R, H) in enumerate(((1.3, 0.48, 0.21, 0.34), (1.76, 0.45, 0.17, 0.28), (1.53, 0.9, 0.14, 0.23))):
        p = c + t * u + n * w
        z = ground(p.x, p.y) - 0.01
        pot_parts, soil_top = terracotta_pot('Pot%d' % k, (p.x, p.y, z), R, H, seed=20 + k)
        # 3 Dec 2026: real plants instead of the round blobs (the developer: "Ditch low polygon style")
        asset, key, span = (('periwinkle_plant', 'periwinkle_plant_04', 2.6), ('flower_gazania', 'flower_gazania_g', 2.4),
                            ('fern_02', 'fern_02_a', 3.6))[k]
        leaves = ph.potted('PotPlant%d' % k, asset, key, (p.x, p.y, soil_top), R * span)
        out += pot_parts + [leaves]
    # an empty slatted crate by the door (the bottles, cans and paper bundle removed on 3 Dec 2026)
    p = c + t * 2.15 + n * 1.05
    out += slat_crate('Crate', (p.x, p.y), ground(p.x, p.y) - 0.004, DOOR_AZ + 0.35)
    # a watering can by the bench
    wc = c - t * 2.45 + n * 0.75
    zw = ground(wc.x, wc.y)
    out.append(dio.cyl('Can_Body', 0.12, 0.2, (wc.x, wc.y, zw + 0.1), '#5aa6a0', verts=14, bevel=0.01))
    out.append(dio.limb('Can_Spout', (wc.x + 0.08, wc.y, zw + 0.1), (wc.x + 0.27, wc.y, zw + 0.27), 0.022, 0.014, '#5aa6a0', verts=8))
    out.append(dio.torus('Can_Handle', 0.09, 0.015, (wc.x - 0.04, wc.y, zw + 0.22), '#4d918b', rot=(math.pi / 2, 0, 0), segs=(14, 6)))
    return out


# ------------------------------------------------------------------------------------------------ sky, clouds, rocks
SUN_DIR = Vector((-0.45, 0.82, 0.26)).normalized()   # towards the low sun: behind the islands, a little left


def sky_dome(radius=150.0):
    bpy.ops.mesh.primitive_uv_sphere_add(segments=48, ring_count=24, radius=radius, location=(0, 0, 0))
    o = bpy.context.active_object
    o.name = 'Sky_Dome'
    bm = bmesh.new()
    bm.from_mesh(o.data)
    bmesh.ops.reverse_faces(bm, faces=bm.faces)
    bm.to_mesh(o.data)
    bm.free()
    zen, mid, hor, low, deep = lin('#7d7fc4'), lin('#e7a3b3'), lin('#ffc98f'), lin('#f6b99a'), lin('#c2a6d0')
    sun = lin('#fff0c4')

    def c(p, n):
        d = p.normalized()
        e = d.z
        if e >= 0:
            col = mix(hor, mid, e / 0.25) if e < 0.25 else mix(mid, zen, (e - 0.25) / 0.6)
        else:
            col = mix(low, deep, -e / 0.6)
        g = max(0.0, d.dot(SUN_DIR)) ** 6
        return mix(col, sun, g * 0.85)
    assign(o, 'DIO_Sky', colors=c)
    smooth(o, 180)
    disc = dio.cyl('Sky_Sun', 7.0, 0.1, tuple(SUN_DIR * 140), '#fff4d2', verts=32, bevel=0.0, mat='DIO_Glow')
    disc.rotation_euler = SUN_DIR.to_track_quat('Z', 'Y').to_euler()
    return [o, disc]


def cloud(name, centre, size, seed, subdiv=1, flat=0.45):
    rnd = random.Random(seed)
    parts = []
    for k in range(rnd.randint(4, 7)):
        off = Vector((rnd.uniform(-1, 1) * size * 0.9, rnd.uniform(-1, 1) * size * 0.5, rnd.uniform(0, 0.5) * size * 0.4))
        r = size * rnd.uniform(0.45, 0.8)
        parts.append(dio.blob('%s_%d' % (name, k), r, tuple(Vector(centre) + off), '#ffffff', subdiv=subdiv, noise=0.08,
                              mat='DIO_Sky', seed=seed * 13 + k, scale=(1, 1, flat)))
    o = dio.join(parts, name)
    top, bot, warm = lin('#fff4e6'), lin('#d6b3cf'), lin('#ffd9a8')
    zc = centre[2]

    def col(p, n):
        t = (p.z - (zc - size * 0.4)) / (size * 0.9)
        c = mix(bot, top, t)
        return mix(c, warm, max(0.0, n.dot(SUN_DIR)) * 0.5)
    paint_by(o, col)
    return o


def clouds():
    rnd = random.Random(77)
    sea = []
    for k in range(62):
        a = rnd.uniform(0, math.tau)
        d = rnd.uniform(4, 70)
        x, y = math.cos(a) * d * 1.2, math.sin(a) * d
        z = rnd.uniform(-15.5, -11.0)
        sea.append(cloud('CloudSea%d' % k, (x, y, z), rnd.uniform(3.0, 7.5), 100 + k, subdiv=1 if d > 25 else 2))
    drift = []
    for k, (x, y, z, s) in enumerate(((-34, 18, -2, 4.5), (30, 22, 1, 5.0), (-40, -14, -5, 4.0), (40, -10, -3, 4.2),
                                      (4, 40, 4, 6.0), (-6, -30, -8, 3.5))):
        drift.append(cloud('Drift_Cloud%d' % k, (x, y, z), s, 300 + k, subdiv=2))
    return sea, drift


def floating_rocks():
    rnd = random.Random(31)
    spots = ((-3.2, 4.6, -1.6, 0.9), (3.6, -4.8, -2.4, 0.7), (19.2, 3.8, 0.8, 1.1), (-19.0, -3.0, -0.6, 1.2),
             (0.6, 7.2, 1.6, 0.6), (8.0, -7.4, -1.2, 0.8), (-7.5, -6.6, 0.4, 0.55))
    out = []
    # 3 Dec 2026: Poly Haven's mossy rocks instead of the low-poly balls; still Bob_* (they bob in Unity)
    for k, (x, y, z, r) in enumerate(spots):
        out.append(ph.moss_rock('Bob_Rock%d' % k, (x, y, z), r * 2.3, seed=k, sink=0.5, flat=0.9))
    return out


def _old_floating_rocks():
    """The first floating rocks (ico spheres, 3 Dec 2026 morning); kept for reference, not built."""
    rnd = random.Random(31)
    spots = ()
    out = []
    for k, (x, y, z, r) in enumerate(spots):
        bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=2, radius=r, location=(x, y, z))
        o = bpy.context.active_object
        o.name = 'Bob_Rock%d' % k
        for v in o.data.vertices:
            v.co += v.co.normalized() * rnd.uniform(-0.16, 0.16) * r
            if v.co.z > r * 0.28:
                v.co.z = r * 0.28 + (v.co.z - r * 0.28) * 0.15
            if v.co.z < -r * 0.2:
                v.co.z *= 1.6
        o.data.materials.append(tex_material('SKY_Rock'))
        o.data.materials.append(tex_material('SKY_Grass'))
        for poly in o.data.polygons:
            poly.material_index = 1 if poly.normal.z > 0.55 else 0
        paint_by(o, lambda p, n, z0=z, r0=r: mix(lin('#e9dccb'), lin('#9c8fa6'), (z0 - p.z) / (r0 * 1.6)) if n.z <= 0.55
                 else lin('#e6f0b2'))
        box_uv(o, tile=3.0)
        smooth(o, 50)
        for c in list(o.users_collection):
            c.objects.unlink(o)
        dio.collection().objects.link(o)
        out.append(o)
    return out


# ------------------------------------------------------------------------------------------------ build
def camera_and_light():
    cam = dio.camera((2.0, -24.0, 15.0), (0.0, 0.0, -1.0), lens=30)
    sun = bpy.data.lights.new('PreviewSun', 'SUN')
    sun.energy = 3.0
    sun.color = (1.0, 0.78, 0.55)
    so = bpy.data.objects.new('PreviewSun', sun)
    bpy.context.scene.collection.objects.link(so)
    so.rotation_euler = (-SUN_DIR).to_track_quat('-Z', 'Y').to_euler()
    w = bpy.context.scene.world or bpy.data.worlds.new('World')
    bpy.context.scene.world = w
    w.use_nodes = True
    bg = next(n for n in w.node_tree.nodes if n.type == 'BACKGROUND')
    bg.inputs['Color'].default_value = (0.95, 0.7, 0.6, 1)
    bg.inputs['Strength'].default_value = 0.6
    return cam


def _patch_spots(isl, count, seed, avoid, lo=0.3, hi=0.86):
    """Places for `count` plant patches on an island, clear of `avoid` [(x, y, radius)]."""
    rnd = random.Random(seed)
    cx, cy = isl['c']
    out = []
    for k in range(count):
        for _ in range(60):
            a = rnd.uniform(0, math.tau)
            d = rnd.uniform(lo, hi)
            ox, oy = outline(isl, a)
            x, y = cx + (ox - cx) * d, cy + (oy - cy) * d
            if not any(math.hypot(x - ax, y - ay) < ar + 0.45 for (ax, ay, ar) in avoid + out):
                break
        out.append((x, y, 0.4))
    return [(x, y) for x, y, _ in out]


def _along(control, r=0.65, n=24):
    """Points along a path's control line, as avoid circles for grass and flowers."""
    pts = []
    for i in range(len(control) - 1):
        (x0, y0), (x1, y1) = control[i], control[i + 1]
        for k in range(n):
            t = k / n
            pts.append((x0 + (x1 - x0) * t, y0 + (y1 - y0) * t, r))
    pts.append((control[-1][0], control[-1][1], r))
    return pts


def build():
    streak_texture()
    for key in ISLANDS:
        island(key)
    bparts, lantern_tops = bridge()
    for k, b in enumerate(lantern_tops):
        # the door of each lantern faces away from the deck (the front ones towards the camera)
        ph.lantern(b, k, -math.pi / 2 if b.y < 0 else math.pi / 2)
    tparts, door_z = tower()
    door(door_z)
    marks(door_z)
    walk_and_tap_areas()
    sign()
    wparts, pond_c, edge, outn = water()
    c, n, t = _door_frame()
    stand = c + n * 1.45
    # 3 Dec 2026: worn trails instead of the hexagonal stepping stones (the developer: "The path also look horrible")
    path_a = [(START[0] + 0.3, START[1] - 0.15), (-10.8, -0.15), (-9.1, 0.25), (-7.0, 0.0)]
    path_b = [(7.0, 0.05), (8.6, -0.3), (9.9, 0.0), (stand.x + 0.45, stand.y + 0.05)]
    for name, ctrl, seed in (('PathA', path_a, 4), ('PathB', path_b, 6)):
        ph.trail(name, ctrl, seed=seed).data.materials.append(tex_material('SKY_Trail'))
    # 3 Dec 2026: Poly Haven's Island Tree 02 (made light for the game) instead of the kit's round-crowned trees
    tree_a = (-14.4, 2.5)
    tree_b = (9.6, 3.5)
    tree, _ = ph.game_tree()
    ta = ph.place(tree, 'TreeA', (tree_a[0], tree_a[1], ph.ground_z(*tree_a) - 0.06), 0.4, 1.25)
    warm = tree.copy()
    warm.name = 'PH_IslandTree_Warm'
    ca = warm.color_attributes['Col']
    for d in ca.data:
        r, g, b, a = d.color
        d.color = (r, g * 0.95, b * 0.8, a)
    ph.place(warm, 'TreeB', (tree_b[0], tree_b[1], ph.ground_z(*tree_b) - 0.06), 2.7, 1.1)
    avoid_a = [(START[0], START[1], 0.9), (pond_c.x, pond_c.y, POND_R + 0.45), (tree_a[0], tree_a[1], 0.8)]
    avoid_b = [(TOWER[0], TOWER[1], TOWER_R + 0.6), (tree_b[0], tree_b[1], 0.8), (stand.x, stand.y, 0.8), (8.3, -1.9, 0.8)]
    # no grass or flowers through the pots or the crate by the door (3 Dec 2026)
    for u, w, r in ((1.3, 0.48, 0.32), (1.76, 0.45, 0.28), (1.53, 0.9, 0.25), (2.15, 1.05, 0.48)):
        q = c + t * u + n * w
        avoid_b.append((q.x, q.y, r))
    path_pts_a = _along(path_a)
    path_pts_b = _along(path_b)
    # no bushes since 3 Dec 2026 (the developer: "Remove the bush too"); ph.leaf_bush stays in sky_island_assets, unused
    bush_avoid = []
    # ferns by the pond and round the tower's foot (not in front of the door)
    for k, a in enumerate((35, 150, 290)):
        q = pond_c + Vector((math.cos(math.radians(a)), math.sin(math.radians(a)), 0)) * (POND_R + 0.55)
        ph.fern('FernPond%d' % k, q.x, q.y, seed=500 + k, scale=0.9)
    for k, a in enumerate((300, 20, 115)):
        q = Vector(TOWER) + Vector((math.cos(math.radians(a)), math.sin(math.radians(a)))) * (TOWER_R + 0.4)
        ph.fern('FernTower%d' % k, q.x, q.y, seed=510 + k, scale=1.05)
    fern_avoid = [(pond_c.x, pond_c.y, POND_R + 0.95)]
    ph.grass('GrassA', ISLANDS['A'], outline, 240, 12, avoid_a + path_pts_a + bush_avoid)
    ph.grass('GrassB', ISLANDS['B'], outline, 250, 13, avoid_b + path_pts_b + bush_avoid)
    kinds = ('gazania', 'periwinkle', 'celandine', 'dandelion')
    for key, isl, count, seed, avoid in (('A', ISLANDS['A'], 6, 14, avoid_a + path_pts_a + bush_avoid + fern_avoid),
                                         ('B', ISLANDS['B'], 7, 15, avoid_b + path_pts_b + bush_avoid)):
        for k, (x, y) in enumerate(_patch_spots(isl, count, seed, avoid)):
            ph.flower_patch('Flowers%s%d' % (key, k), x, y, kinds[(k + seed) % len(kinds)], seed=seed * 20 + k)
    dressing()
    sky_dome()
    clouds()
    floating_rocks()
    camera_and_light()
    ph.cleanup()
    return dio.triangles()
