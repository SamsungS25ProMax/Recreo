"""Bins v3 (10 Nov 2026, D64 / Iteration 28): logos, polish, and a dirty and a full version of each of the four bins.
Brief: BlenderSource/PROMPT_bins_v3_logos_dirty_full.md. The developer chose the logo as an image on the label.

Run in Blender on recreo_bins_v3.blend (a copy of recreo_bins_v2.blend; v2 is never changed):
    exec(open(r"D:/Recreo/Recreo/BlenderSource/Recreo3DAssets/Scripts/build_bins_v3.py", encoding='utf-8').read())
It can be run again: it removes what it added (objects named *_Logo, *_V3_*, *_Dirt_*, *_Full_*) first.

Per bin (NAME = PAPER, PLASTIC_METAL, GLASS, GENERAL), everything a child of Bin_<NAME>, names starting <NAME>_:
- <NAME>_Logo: a square with UVs, 1.2 mm in front of the label panel's upper part, on the material Bin_<NAME>_Logo,
  whose image is Textures/BinLogo_<NAME>.png (drawn by bin_logos.py on the panel's own colour).
- <NAME>_V3_*: polish. A frame round the label, hub caps, a hinge bar, a darker rim round the lid, a moulded band
  round the body.
- <NAME>_Dirt_*: flat stains (drips from under the rim, grime round the base, smudges on the label, blotches on the
  lid). In the Dirty and Full versions only.
- <NAME>_Full_*: rubbish over the top and a black liner over the rim. In the Full version only, exported with the lid
  resting 20 degrees open (lid_open = 20 / 110).
export_all() writes FBX/Bins_v3/Bin_<NAME>.fbx, _Dirty.fbx and _Full.fbx (the v2 settings: bake space transform off).
The English title text is not exported (the game hides it and shows its own name tag)."""
import bpy, bmesh, math, random, sys, os, importlib.util
from mathutils import Vector

ROOT = r"D:/Recreo/Recreo/BlenderSource/Recreo3DAssets/"
NAMES = ['PAPER', 'PLASTIC_METAL', 'GLASS', 'GENERAL']


def load(name, path):
    spec = importlib.util.spec_from_file_location(name, path)
    m = importlib.util.module_from_spec(spec); sys.modules[name] = m; spec.loader.exec_module(m)
    return m


logos = load('bin_logos', ROOT + "Scripts/bin_logos.py")
dio = load('dio', r"D:/Recreo/Recreo/BlenderSource/Dioramas/dio_kit.py")
yp = load('yard_props', r"D:/Recreo/Recreo/BlenderSource/Dioramas/yard_props.py")
dio.LOD = 'low'


# ---------------------------------------------------------------- helpers
def lin_to_srgb(c):
    return tuple(12.92 * v if v <= 0.0031308 else 1.055 * v ** (1 / 2.4) - 0.055 for v in c[:3])


def hex_to_lin(h):
    return dio.col(h)


def base_colour(mat):
    bsdf = next(n for n in mat.node_tree.nodes if n.type == 'BSDF_PRINCIPLED')
    return tuple(bsdf.inputs['Base Color'].default_value)


def flat_material(name, hexcol, rough=0.85):
    """A matte single-colour material (the bins' own kind: the colour is on the material, not on the vertices)."""
    m = bpy.data.materials.get(name)
    if m is None:
        m = bpy.data.materials.new(name)
        m.use_nodes = True
    bsdf = next(n for n in m.node_tree.nodes if n.type == 'BSDF_PRINCIPLED')
    bsdf.inputs['Base Color'].default_value = hex_to_lin(hexcol)
    bsdf.inputs['Roughness'].default_value = rough
    m.diffuse_color = hex_to_lin(hexcol)
    return m


def adopt(obj, root, material, name=None):
    """Makes a kit-built object one of the bin's parts: the bin's kind of material, its collection, its parent."""
    if name:
        obj.name = name
    dio.select_only(obj)
    if obj.modifiers:
        bpy.ops.object.convert(target='MESH')
    obj.data.materials.clear()
    obj.data.materials.append(material)
    for ca in list(obj.data.color_attributes):
        obj.data.color_attributes.remove(ca)
    for c in list(obj.users_collection):
        c.objects.unlink(obj)
    root.users_collection[0].objects.link(obj)
    world = obj.matrix_world.copy()
    obj.parent = root
    obj.matrix_parent_inverse = root.matrix_world.inverted()
    obj.matrix_world = world
    return obj


def world_faces(obj):
    """(centre, normal, [vertices]) of each face, in world space, with modifiers applied."""
    dg = bpy.context.evaluated_depsgraph_get()
    ev = obj.evaluated_get(dg)
    me = ev.to_mesh()
    mw = obj.matrix_world
    rot = mw.to_3x3()
    out = [(mw @ p.center, (rot @ p.normal).normalized(), [mw @ me.vertices[i].co for i in p.vertices], p.area) for p in me.polygons]
    ev.to_mesh_clear()
    return out


class Face:
    """The flat side of a part that looks one way (its biggest face with that normal), as a frame to draw on:
    c (centre), n (normal), r (right) and u (up) as seen from in front, hw and hh (half width and height)."""
    def __init__(self, obj, towards):
        towards = Vector(towards)
        best = max(world_faces(obj), key=lambda f: f[1].dot(towards) * 10 + f[3])
        self.c, self.n, verts = best[0], best[1], best[2]
        zup = Vector((0, 0, 1))
        self.u = (zup - self.n * zup.dot(self.n))
        self.u = self.u.normalized() if self.u.length > 1e-4 else Vector((0, 1, 0)) - self.n * self.n.y
        self.u.normalize()
        self.r = self.u.cross(self.n).normalized()
        self.hw = max(abs((v - self.c).dot(self.r)) for v in verts)
        self.hh = max(abs((v - self.c).dot(self.u)) for v in verts)
        # a tapered face: its half width at the top and at the bottom
        tops = [abs((v - self.c).dot(self.r)) for v in verts if (v - self.c).dot(self.u) > 0]
        bots = [abs((v - self.c).dot(self.r)) for v in verts if (v - self.c).dot(self.u) <= 0]
        self.hw_top, self.hw_bot = (max(tops) if tops else self.hw), (max(bots) if bots else self.hw)

    def at(self, x, y, lift=0.0):
        return self.c + self.r * x + self.u * y + self.n * lift

    def width_at(self, y):
        t = (y + self.hh) / (2 * self.hh)
        return self.hw_bot + (self.hw_top - self.hw_bot) * t


def shapes_on(face, name, polys, lift, material, root, parent=None):
    """Flat convex shapes (lists of (x, y) on the face) as one object lying `lift` above the face."""
    me = bpy.data.meshes.new(name)
    bm = bmesh.new()
    for poly in polys:
        f = bm.faces.new([bm.verts.new(face.at(x, y, lift)) for x, y in poly])
        f.normal_update()
        if f.normal.dot(face.n) < 0:
            f.normal_flip()
    bm.to_mesh(me); bm.free()
    o = bpy.data.objects.new(name, me)
    root.users_collection[0].objects.link(o)
    me.materials.append(material)
    par = parent or root
    o.parent = par
    o.matrix_parent_inverse = par.matrix_world.inverted()
    return o


def box_on(face, name, x0, x1, y0, y1, depth, material, root, parent=None, sink=0.002):
    """A box standing on a face: from (x0, y0) to (x1, y1) on it, `depth` proud of it (and sunk a little into it)."""
    me = bpy.data.meshes.new(name)
    bm = bmesh.new()
    vs = [bm.verts.new(face.at(x, y, d)) for d in (-sink, depth) for x, y in ((x0, y0), (x1, y0), (x1, y1), (x0, y1))]
    for quad in ((0, 1, 2, 3), (4, 5, 6, 7), (0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7)):
        bm.faces.new([vs[i] for i in quad])
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bm.to_mesh(me); bm.free()
    o = bpy.data.objects.new(name, me)
    root.users_collection[0].objects.link(o)
    me.materials.append(material)
    par = parent or root
    o.parent = par
    o.matrix_parent_inverse = par.matrix_world.inverted()
    return o


def blotch(cx, cy, rx, ry, seed, n=9):
    """An irregular convex blotch."""
    rnd = random.Random(seed)
    return [(cx + math.cos(k / n * math.tau) * rx * rnd.uniform(0.75, 1.0), cy + math.sin(k / n * math.tau) * ry * rnd.uniform(0.75, 1.0))
            for k in range(n)]


def drip(x, top, length, w):
    """A drip running down a face from y = top: a strip that narrows, and a round drop at its end (convex pieces)."""
    return [[(x - w / 2, top), (x + w / 2, top), (x + w * 0.3, top - length), (x - w * 0.3, top - length)],
            logos.ellipse(x, top - length, w * 0.45, w * 0.6, 10),
            [(x - w * 1.1, top), (x + w * 1.1, top), (x + w / 2, top - w * 1.2), (x - w / 2, top - w * 1.2)]]


def part(name, piece):
    return bpy.data.objects.get(f'{name}_{piece}')


# ---------------------------------------------------------------- one bin
def build_bin(name):
    root = bpy.data.objects['Bin_' + name]
    for o in [o for o in bpy.data.objects if o.name.startswith(name + '_') and
              (o.name == name + '_Logo' or '_V3_' in o.name or '_Dirt_' in o.name or '_Full_' in o.name)]:
        bpy.data.objects.remove(o, do_unlink=True)
    body, label, lid, lidtop = part(name, 'Body'), part(name, 'Label'), part(name, 'Lid'), part(name, 'LidTop')
    dark = bpy.data.materials['Bin_' + name + '_Dark']
    rnd = random.Random(sum(map(ord, name)))

    # ---- the logo: an image on the label's upper part
    lf = Face(label, (0, -1, 0))
    bg = lin_to_srgb(base_colour(label.data.materials[0]))
    png = ROOT + f"Textures/BinLogo_{name}.png"
    image = logos.draw(name, bg, png)
    mat = bpy.data.materials.get(f'Bin_{name}_Logo') or bpy.data.materials.new(f'Bin_{name}_Logo')
    mat.use_nodes = True
    nt = mat.node_tree
    bsdf = next(n for n in nt.nodes if n.type == 'BSDF_PRINCIPLED')
    tex = next((n for n in nt.nodes if n.type == 'TEX_IMAGE'), None) or nt.nodes.new('ShaderNodeTexImage')
    tex.image = image
    nt.links.new(tex.outputs['Color'], bsdf.inputs['Base Color'])
    bsdf.inputs['Roughness'].default_value = 0.85
    side = min(0.3, 2 * lf.hw - 0.02)                                 # nearly the panel's width
    cy = lf.hh - 0.012 - side / 2
    me = bpy.data.meshes.new(name + '_Logo')
    bm = bmesh.new()
    corners = ((-1, -1), (1, -1), (1, 1), (-1, 1))
    f = bm.faces.new([bm.verts.new(lf.at(sx * side / 2, cy + sy * side / 2, 0.0012)) for sx, sy in corners])
    uv = bm.loops.layers.uv.new('UVMap')
    for loop, (sx, sy) in zip(f.loops, corners):
        loop[uv].uv = ((sx + 1) / 2, (sy + 1) / 2)
    f.normal_update()
    if f.normal.dot(lf.n) < 0:
        f.normal_flip()
    bm.to_mesh(me); bm.free()
    logo = bpy.data.objects.new(name + '_Logo', me)
    root.users_collection[0].objects.link(logo)
    me.materials.append(mat)
    logo.parent = label
    logo.matrix_parent_inverse = label.matrix_world.inverted()

    # ---- polish
    t = 0.014                                                        # a frame round the label panel
    for nm, x0, x1, y0, y1 in (('L', -lf.hw - t, -lf.hw, -lf.hh - t, lf.hh + t), ('R', lf.hw, lf.hw + t, -lf.hh - t, lf.hh + t),
                               ('B', -lf.hw, lf.hw, -lf.hh - t, -lf.hh), ('T', -lf.hw, lf.hw, lf.hh, lf.hh + t)):
        box_on(lf, f'{name}_V3_LabelFrame{nm}', x0, x1, y0, y1, 0.004, dark, root, parent=label, sink=0.02)
    hubcap = flat_material('Bin_HubCap', '#d6d6da', 0.6)
    axle_mat = bpy.data.materials.get('Bin_Axle') or flat_material('Bin_Axle', '#6c6c6f')
    for s, tag in ((1, 'L'), (-1, 'R')):
        hub = part(name, 'Hub' + tag)
        if hub is None:
            continue
        c = hub.matrix_world.translation
        sx = 1 if c.x > 0 else -1
        cap = dio.ball(f'{name}_V3_HubCap{tag}', 0.03, (c.x + sx * 0.008, c.y, c.z), '#d6d6da', scale=(0.45, 1, 1), segs=14)
        adopt(cap, root, hubcap)
        for k in range(5):                                           # five lug nuts round it
            a = k / 5 * math.tau
            nut = dio.ball(f'{name}_V3_Lug{tag}{k}', 0.006, (c.x + sx * 0.008, c.y + math.cos(a) * 0.034, c.z + math.sin(a) * 0.034),
                           '#8a8a8e', segs=6)
            adopt(nut, root, axle_mat)
    hinge = part(name, 'LidHinge')
    hc = hinge.matrix_world.translation
    bar = dio.cyl(f'{name}_V3_HingeBar', 0.011, 0.54, (hc.x, hc.y, hc.z), '#6c6c6f', verts=14, rot=(0, math.pi / 2, 0), bevel=0)
    adopt(bar, root, axle_mat)
    for sx in (-1, 1):
        knob = dio.ball(f'{name}_V3_HingeEnd{sx}', 0.016, (hc.x + sx * 0.27, hc.y, hc.z), '#6c6c6f', segs=10)
        adopt(knob, root, axle_mat)
    # a darker rim round the lid's edge (it moves with the lid)
    for towards, tag in (((0, -1, 0), 'F'), ((1, 0, 0), 'L'), ((-1, 0, 0), 'R')):
        ff = Face(lid, towards)
        box_on(ff, f'{name}_V3_LidRim{tag}', -ff.hw, ff.hw, -ff.hh, -ff.hh + min(0.016, ff.hh), 0.0035, dark, root, parent=lid, sink=0.004)
    # a moulded band round the body, under its top edge
    for towards, tag in (((0, -1, 0), 'F'), ((1, 0, 0), 'L'), ((-1, 0, 0), 'R'), ((0, 1, 0), 'K')):
        ff = Face(body, towards)
        y = ff.hh - 0.085
        w = ff.width_at(y)
        box_on(ff, f'{name}_V3_BodyBand{tag}', -w, w, y - 0.012, y + 0.012, 0.005, dark, root, sink=0.006)

    # ---- dirt (the Dirty and Full versions)
    stain = flat_material('Bin_Dirt', '#5c4a32')
    grime = flat_material('Bin_Grime', '#463f36')
    front = Face(body, (0, -1, 0))
    polys = []
    for x in (-front.hw_top + 0.045, front.hw_top - 0.06, -lf.hw - 0.045):
        polys += drip(x + rnd.uniform(-0.01, 0.01), front.hh - 0.11, rnd.uniform(0.14, 0.3), rnd.uniform(0.022, 0.034))
    shapes_on(front, f'{name}_Dirt_FrontDrips', polys, 0.0016, stain, root)
    polys = []
    wb = front.hw_bot
    for k in range(6):                                               # grime creeping up from the base
        x0, x1 = -wb + k * wb / 3, -wb + (k + 1) * wb / 3
        polys.append([(x0, -front.hh + 0.01), (x1, -front.hh + 0.01), (x1, -front.hh + rnd.uniform(0.05, 0.12)),
                      (x0, -front.hh + rnd.uniform(0.05, 0.12))])
    polys.append(blotch(rnd.uniform(-0.12, 0.12), -front.hh + 0.2, 0.05, 0.035, 5))
    shapes_on(front, f'{name}_Dirt_FrontGrime', polys, 0.0016, grime, root)
    for towards, tag in (((1, 0, 0), 'L'), ((-1, 0, 0), 'R')):
        sf = Face(body, towards)
        polys = drip(rnd.uniform(-0.15, 0.15), sf.hh - 0.11, rnd.uniform(0.18, 0.32), 0.03) + \
            drip(rnd.uniform(-0.25, -0.18), sf.hh - 0.11, rnd.uniform(0.1, 0.2), 0.024)
        shapes_on(sf, f'{name}_Dirt_Side{tag}', polys, 0.0016, stain, root)
        wbs = sf.hw_bot
        polys = [[(-wbs + k * wbs / 2, -sf.hh + 0.01), (-wbs + (k + 1) * wbs / 2, -sf.hh + 0.01),
                  (-wbs + (k + 1) * wbs / 2, -sf.hh + rnd.uniform(0.05, 0.11)), (-wbs + k * wbs / 2, -sf.hh + rnd.uniform(0.05, 0.11))]
                 for k in range(4)]
        shapes_on(sf, f'{name}_Dirt_SideGrime{tag}', polys, 0.0016, grime, root)
    # two smudges on the label, under the logo, and blotches on the lid's top
    shapes_on(lf, f'{name}_Dirt_Label', [blotch(-0.07, -lf.hh + 0.12, 0.04, 0.028, 11), blotch(0.08, -lf.hh + 0.06, 0.03, 0.022, 12)],
              0.0016, stain, root, parent=label)
    tf = Face(lidtop, (0, 0, 1))
    shapes_on(tf, f'{name}_Dirt_Lid', [blotch(-0.12, 0.1, 0.07, 0.05, 21), blotch(0.1, -0.12, 0.06, 0.045, 22),
                                       blotch(0.03, 0.16, 0.035, 0.03, 23)], 0.0016, stain, root, parent=lidtop)

    # ---- the full version: a liner over the rim and rubbish over the top (the lid rests 20 degrees open on it)
    liner = flat_material('Bin_Liner', '#1e2022')
    bb = [body.matrix_world @ Vector(c) for c in body.bound_box]
    ztop = max(v.z for v in bb)
    yf, yb = min(v.y for v in bb), max(v.y for v in bb)
    X0 = (min(v.x for v in bb) + max(v.x for v in bb)) / 2          # the bin's middle (the four bins stand side by side)
    xw = (max(v.x for v in bb) - min(v.x for v in bb)) / 2
    polys = []
    wtop = front.hw_top
    for k in range(7):                                               # the liner hanging over the front, its hem uneven
        x0, x1 = -wtop + 0.03 + k * (2 * wtop - 0.06) / 7, -wtop + 0.03 + (k + 1) * (2 * wtop - 0.06) / 7
        polys.append([(x0, front.hh + 0.0), (x1, front.hh + 0.0), (x1, front.hh - rnd.uniform(0.05, 0.1)), (x0, front.hh - rnd.uniform(0.05, 0.1))])
    shapes_on(front, f'{name}_Full_LinerFront', polys, 0.0075, liner, root)
    for towards, tag in (((1, 0, 0), 'L'), ((-1, 0, 0), 'R')):
        sf = Face(body, towards)
        polys = [[(-sf.hw_top + 0.05 + k * (2 * sf.hw_top - 0.2) / 4, sf.hh), (-sf.hw_top + 0.05 + (k + 1) * (2 * sf.hw_top - 0.2) / 4, sf.hh),
                  (-sf.hw_top + 0.05 + (k + 1) * (2 * sf.hw_top - 0.2) / 4, sf.hh - rnd.uniform(0.04, 0.08)),
                  (-sf.hw_top + 0.05 + k * (2 * sf.hw_top - 0.2) / 4, sf.hh - rnd.uniform(0.04, 0.08))] for k in range(4)]
        shapes_on(sf, f'{name}_Full_Liner{tag}', polys, 0.0075, liner, root)

    def room(y):
        """How high above the body's top rubbish may reach at depth y (under the lid, 20 degrees open)."""
        return max(0.02, (hc.y - y) * math.tan(math.radians(20)) - 0.035)

    heap_col = {'PAPER': '#d8d0be', 'PLASTIC_METAL': '#b9c6cc', 'GLASS': '#8fa99a', 'GENERAL': '#232527'}[name]
    heap, _unused = None, None
    # the mass of rubbish that fills the opening, higher at the front where the lid is open widest
    hm = bpy.data.meshes.new(name + '_Full_Heap')
    bm = bmesh.new()
    nx, ny = 8, 9
    grid = []
    for j in range(ny + 1):
        row = []
        for i in range(nx + 1):
            x = X0 - xw + 0.04 + (2 * xw - 0.08) * i / nx
            y = yf + 0.04 + (yb - yf - 0.1) * j / ny
            edge = min(i, nx - i, j, ny - j)
            z = ztop - 0.03 + (0 if edge == 0 else min(room(y) * 0.75, 0.16) * (0.75 + rnd.uniform(-0.2, 0.2)))
            row.append(bm.verts.new((x, y, z)))
        grid.append(row)
    for j in range(ny):
        for i in range(nx):
            bm.faces.new([grid[j][i], grid[j][i + 1], grid[j + 1][i + 1], grid[j + 1][i]])
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    for f in bm.faces:
        if f.normal.z < 0:
            f.normal_flip()
    bm.to_mesh(hm); bm.free()
    heap = bpy.data.objects.new(name + '_Full_Heap', hm)
    root.users_collection[0].objects.link(heap)
    hm.materials.append(flat_material('Bin_Fill_' + heap_col.lstrip('#'), heap_col))
    heap.parent = root
    heap.matrix_parent_inverse = root.matrix_world.inverted()
    for p in hm.polygons:
        p.use_smooth = True

    def put(obj, hexcol, piece):
        return adopt(obj, root, flat_material('Bin_Fill_' + hexcol.lstrip('#'), hexcol), f'{name}_Full_{piece}')

    zf = ztop + 0.02
    if name == 'PAPER':
        for k, (x, y, r, c) in enumerate(((-0.14, yf + 0.14, 0.085, '#f3efe4'), (0.1, yf + 0.2, 0.075, '#e6e0d2'), (0.0, yf + 0.36, 0.07, '#f3efe4'),
                                          (-0.17, yf + 0.4, 0.06, '#e6e0d2'))):
            o = dio.blob(f'tmp{k}', r, (x, y, zf + min(room(y), 0.14) * 0.6), c, subdiv=2, noise=0.28, mat='DIO_Solid', seed=40 + k); o.location.x += X0
            put(o, c, f'Crumple{k}')
        o = dio.box('tmpbox', (0.26, 0.03, 0.24), (0.14, yf + 0.1, zf + 0.06), '#b98a57', bevel=0.004, rot=(math.radians(-18), math.radians(12), math.radians(20)))
        o.location.x += X0
        put(o, '#b98a57', 'BoxCorner')
        for k in range(2):
            o = dio.box(f'tmps{k}', (0.2, 0.15, 0.004), (-0.05 + k * 0.12, yf + 0.27 + k * 0.08, zf + 0.09 - k * 0.03), '#f7f5ee', bevel=0,
                        rot=(math.radians(20 - k * 30), math.radians(10), math.radians(15 + k * 40)))
            o.location.x += X0
            put(o, '#f7f5ee', f'Sheet{k}')
    elif name == 'PLASTIC_METAL':
        for k, (x, y, c, rx, rz) in enumerate(((-0.12, yf + 0.16, '#a9d3ea', 70, 20), (0.1, yf + 0.3, '#8fcf9a', 55, -40))):
            o = dio.lathe(f'tmpb{k}', [(0, 0), (0.034, 0), (0.038, 0.01), (0.038, 0.13), (0.03, 0.17), (0.014, 0.19), (0.014, 0.22), (0, 0.22)], c,
                          loc=(X0 + x, y, zf + 0.03), segs=14, rot=(math.radians(rx), 0, math.radians(rz)))
            put(o, c, f'Bottle{k}')
        for k, (x, y, c, rx, rz) in enumerate(((0.15, yf + 0.13, '#d0402f', 0, 0), (-0.02, yf + 0.22, '#b9c1c7', 80, 60), (-0.16, yf + 0.36, '#2f8a57', 75, -20),
                                               (0.04, yf + 0.42, '#e8c35a', 0, 0))):
            o = dio.cyl(f'tmpk{k}', 0.033, 0.12, (x, y, zf + 0.06 + min(room(y), 0.1) * 0.3), c, verts=14, bevel=0.004,
                        rot=(math.radians(rx), 0, math.radians(rz)))
            o.location.x += X0
            put(o, c, f'Can{k}')
    elif name == 'GLASS':
        prof = [(0, 0), (0.036, 0), (0.04, 0.012), (0.04, 0.15), (0.028, 0.2), (0.015, 0.23), (0.015, 0.29), (0.019, 0.295), (0.019, 0.305), (0, 0.305)]
        for k, (x, y, c, rx, rz) in enumerate(((-0.13, yf + 0.14, '#3f7d4d', 12, 0), (0.12, yf + 0.18, '#7a4f2a', -15, 30), (0.0, yf + 0.32, '#bcd9d2', 70, 50),
                                               (-0.15, yf + 0.42, '#3f7d4d', 78, -30))):
            o = dio.lathe(f'tmpg{k}', prof, c, loc=(X0 + x, y, zf - (0.1 if rx < 30 else -0.03)), segs=14, rot=(math.radians(rx), 0, math.radians(rz)))
            put(o, c, f'Bottle{k}')
        o = dio.lathe('tmpj', [(0, 0), (0.045, 0), (0.05, 0.01), (0.05, 0.09), (0.042, 0.1), (0.042, 0.12), (0, 0.12)], '#cfe3dd',
                      loc=(X0 + 0.14, yf + 0.38, zf - 0.02), segs=14, rot=(math.radians(10), math.radians(8), 0))
        put(o, '#cfe3dd', 'Jar')
    else:
        for k, (x, y, sz, c) in enumerate(((-0.1, yf + 0.2, 0.15, '#26282b'), (0.12, yf + 0.3, 0.13, '#33363a'))):
            o = yp.trash_bag(f'tmpt{k}', (X0 + x, y, ztop - 0.06), size=sz, color=c, seed=60 + k, rot=k * 1.3)
            put(o, c, f'Bag{k}')
        o = dio.box('tmpcarton', (0.2, 0.14, 0.05), (0.02, yf + 0.44, zf + 0.02), '#c9a37a', bevel=0.006, rot=(math.radians(12), math.radians(-8), 0.5))
        o.location.x += X0
        put(o, '#c9a37a', 'Carton')
    return root


# ---------------------------------------------------------------- export
def descendants(root):
    out = []
    for c in root.children:
        out.append(c)
        out += descendants(c)
    return out


def export_bin(name, variant=''):
    """variant: '' (clean), 'Dirty' or 'Full'."""
    root = bpy.data.objects['Bin_' + name]
    keep = []
    for o in descendants(root):
        if o.type not in ('MESH', 'EMPTY'):
            continue                                                  # the title text is not exported
        if '_Dirt_' in o.name and variant == '':
            continue
        if '_Full_' in o.name and variant != 'Full':
            continue
        keep.append(o)
    hinge = bpy.data.objects[name + '_LidHinge']
    has_driver = bool(hinge.animation_data and hinge.animation_data.drivers)
    old_rot = hinge.rotation_euler.x
    if has_driver:
        root['lid_open'] = 20.0 / 110.0 if variant == 'Full' else 0.0
        root.update_tag()
    else:
        hinge.rotation_euler.x = math.radians(-20) if variant == 'Full' else 0.0
    old_name, old_loc = root.name, root.location.copy()
    root.name = f'Bin_{name}' + (f'_{variant}' if variant else '')
    root.location = (0, 0, 0)
    bpy.context.view_layer.update()
    for o in bpy.data.objects:
        o.hide_set(False)
        o.select_set(False)
    for o in keep + [root]:
        o.select_set(True)
    bpy.context.view_layer.objects.active = root
    out_dir = ROOT + "FBX/Bins_v3/"
    os.makedirs(out_dir, exist_ok=True)
    path = out_dir + root.name + ".fbx"
    bpy.ops.export_scene.fbx(filepath=path, use_selection=True, object_types={'EMPTY', 'MESH'}, apply_unit_scale=True,
                             apply_scale_options='FBX_SCALE_UNITS', bake_space_transform=False, axis_forward='-Z', axis_up='Y',
                             use_mesh_modifiers=True, mesh_smooth_type='FACE', path_mode='STRIP', embed_textures=False,
                             add_leaf_bones=False, use_custom_props=False)
    faces = sum(len(o.evaluated_get(bpy.context.evaluated_depsgraph_get()).data.polygons) for o in keep if o.type == 'MESH')
    root.name, root.location = old_name, old_loc
    if has_driver:
        root['lid_open'] = 0.0
        root.update_tag()
    else:
        hinge.rotation_euler.x = old_rot
    bpy.context.view_layer.update()
    return path, len(keep), faces


def export_all():
    out = []
    for name in NAMES:
        for variant in ('', 'Dirty', 'Full'):
            out.append(export_bin(name, variant))
    return out


if True:
    for _n in NAMES:
        build_bin(_n)
    _c = bpy.data.collections.get('Diorama')        # the diorama kit's collection, left empty here
    if _c is not None and not _c.objects:
        bpy.data.collections.remove(_c)
    print('built', [o.name for o in bpy.data.objects if o.name.endswith('_Logo')])
