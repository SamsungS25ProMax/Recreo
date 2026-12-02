"""Recreo walkable town (28 Nov 2026): the props that mark the four town spots, built with the diorama kit so they
match the menu town (vertex colours, DIO_* materials -> Recreo/3D/Diorama in Unity).

Third version (same day, after the developer's screenshots): "the boba look shitty, and the trashbag look awful at the
top ... make the boba water transparent and make the boba balls sit inside ... the drink can need proper ring".
- Bin bags: the plastic gathers into a neck of fine pleats, twisted into a knot, with two thin tied-off flaps drooping
  out of it (no more balloon-like ears).
- Bubble tea: a thin clear cup, milk tea you can see through, the pearls resting inside at the bottom, a clear dome lid
  and a straw down into the pearls. Clear parts use DIO_Clear (vertex alpha = opacity; Unity: the Diorama shader with
  See-through on).
- Drink cans: a real ring-pull (rivet, nose, oval finger ring) and a teardrop opening.
- The tied tea bag is a clear teardrop with tea inside, a raffia tie and loop, and a straw; crumpled paper has big flat
  facets; the carrier bag lies squashed flat with its two handles; loose flyers and receipts lie curled on the ground.
Everything rests on the ground (z = 0), lies on its side at its own radius, or rests on the bags.

Run in Blender through the MCP:
    exec(open(r"D:/Recreo/Recreo/BlenderSource/Town/build_town_props.py", encoding="utf-8").read())

Objects (each its own object in the FBX, origin on the ground at its centre):
    Mess_Campus, Mess_Kitchen, Mess_GotongRoyong, Mess_Challenge   litter piles shown while a spot is still dirty
    Spot_Sign                                                     a signpost; Unity writes the spot's name on its board
The town is in metres. export_props() writes Assets/_Project/Art/Models/Town/Props_Town.fbx.
"""
import importlib.util, sys, os, math, random
import bpy, bmesh
from mathutils import Vector

spec = importlib.util.spec_from_file_location("dio", r"D:/Recreo/Recreo/BlenderSource/Dioramas/dio_kit.py")
dio = importlib.util.module_from_spec(spec); sys.modules["dio"] = dio; spec.loader.exec_module(dio)
for mod, path in (("yard_props", "yard_props.py"), ("menu_props", "menu_props.py")):
    s = importlib.util.spec_from_file_location(mod, r"D:/Recreo/Recreo/BlenderSource/Dioramas/" + path)
    m = importlib.util.module_from_spec(s); sys.modules[mod] = m; s.loader.exec_module(m)
yard = sys.modules["yard_props"]
menu = sys.modules["menu_props"]

dio.LOD = 'high'   # close-up detail: the isometric camera passes right by these piles

SILVER = '#c9ccd0'
SILVER_DARK = '#a9adb2'
TAB = '#dfe2e5'


# ---------------------------------------------------------------- helpers
def as_obj(x, name):
    return dio.join(x, name, apply=True) if isinstance(x, (list, tuple)) else x


def subdivide(o, levels=1):
    m = o.modifiers.new('Subsurf', 'SUBSURF')
    m.levels = levels
    m.render_levels = levels
    dio.select_only(o)
    bpy.ops.object.modifier_apply(modifier=m.name)
    return o


def apply_scale(o, scale):
    o.scale = scale
    dio.select_only(o)
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    return o


def clear_material():
    """DIO_Clear: vertex colour with its alpha as opacity (clear plastic, tea). In Unity it is the Recreo/3D/Diorama
    shader with See-through on (Art/Materials/Dioramas/Menu/DIO_Clear.mat)."""
    m = dio.material('DIO_Clear')
    nt = m.node_tree
    bsdf = next(n for n in nt.nodes if n.type == 'BSDF_PRINCIPLED')
    attr = next(n for n in nt.nodes if n.type == 'VERTEX_COLOR')
    if not bsdf.inputs['Alpha'].is_linked:
        nt.links.new(attr.outputs['Alpha'], bsdf.inputs['Alpha'])
    for key, value in (('surface_render_method', 'BLENDED'), ('blend_method', 'BLEND')):
        try:
            setattr(m, key, value)
        except (AttributeError, TypeError):
            pass
    return m


def tint(o, hex_color, alpha, mat='DIO_Clear'):
    """Repaints an object in one colour with an opacity, on the clear material."""
    if mat == 'DIO_Clear':
        clear_material()
    o.data.materials.clear()
    o.data.materials.append(dio.material(mat))
    r, g, b, _ = dio.col(hex_color)
    dio.paint(o, (r, g, b, alpha))
    return o


# ---------------------------------------------------------------- pieces (each built standing at the origin, base z = 0)
def can(name, color, band=None, crushed=False):
    """A 330 ml drink can: a necked body, a recessed silver lid with its rim, a domed base, a teardrop opening and a
    ring-pull (rivet, nose over the opening's edge, an oval finger ring lying flat behind)."""
    p = [
        dio.lathe(name + '_Body', [(0, 0.004), (0.029, 0.003), (0.0325, 0.013), (0.0325, 0.104), (0.0285, 0.116),
                                   (0.0268, 0.1185), (0, 0.1185)], color, segs=48),
        dio.lathe(name + '_Top', [(0, 0.1182), (0.0262, 0.1182), (0.0276, 0.1222), (0.0246, 0.1226), (0.0236, 0.1196),
                                  (0, 0.1196)], SILVER, segs=48),
        dio.lathe(name + '_Base', [(0, 0.0), (0.022, 0.0), (0.0292, 0.0045), (0.0, 0.006)], SILVER_DARK, segs=48),
    ]
    if band:
        p.append(dio.cyl(name + '_Band', 0.0329, 0.036, (0, 0, 0.06), band, verts=48, bevel=0))
    p.append(apply_scale(dio.cyl(name + '_Mouth', 0.0056, 0.0009, (0, -0.0118, 0.12005), '#2a2c2f', verts=24, bevel=0),
                         (1.0, 1.32, 1.0)))
    p.append(dio.cyl(name + '_Rivet', 0.0021, 0.0014, (0, 0, 0.1206), SILVER_DARK, verts=16, bevel=0.0004))
    p.append(dio.box(name + '_TabNose', (0.0095, 0.0105, 0.0011), (0, -0.0028, 0.12115), TAB, bevel=0.0005))
    p.append(dio.box(name + '_TabBridge', (0.006, 0.006, 0.0011), (0, 0.0025, 0.12115), TAB, bevel=0.0004))
    p.append(apply_scale(dio.torus(name + '_TabRing', 0.0066, 0.00145, (0, 0.0088, 0.12115), TAB, rot=(0, 0, 0),
                                   segs=(32, 8)), (1.0, 1.28, 0.7)))
    o = dio.join(p, name, apply=True)
    if crushed:
        apply_scale(o, (1.18, 0.86, 0.62))
    return o


def pet_bottle(name, plastic='#bfe1e4', label='#2f62b8', cap='#2f62b8'):
    p = [
        dio.lathe(name + '_Body', [(0, 0.0), (0.024, 0.0), (0.029, 0.004), (0.0315, 0.016), (0.0318, 0.128),
                                   (0.0298, 0.148), (0.021, 0.172), (0.0128, 0.186), (0.0126, 0.198), (0, 0.198)],
                  plastic, segs=40),
        dio.cyl(name + '_Label', 0.0322, 0.056, (0, 0, 0.074), label, verts=40, bevel=0),
        dio.cyl(name + '_LabelStripe', 0.0324, 0.009, (0, 0, 0.074), '#f1f0ea', verts=40, bevel=0),
        dio.cyl(name + '_NeckRing', 0.0168, 0.0028, (0, 0, 0.1885), plastic, verts=32, bevel=0.0006),
        dio.cyl(name + '_Cap', 0.0142, 0.0165, (0, 0, 0.2055), cap, verts=36, bevel=0.0015),
    ]
    for k in range(12):   # the cap's grip ridges
        a = k / 12 * math.tau
        p.append(dio.box(f'{name}_Ridge{k}', (0.0026, 0.0018, 0.013), (math.cos(a) * 0.0146, math.sin(a) * 0.0146, 0.2055),
                         cap, bevel=0.0004, rot=(0, 0, a)))
    return dio.join(p, name, apply=True)


def bubble_tea(name, tea='#c98c5a', straw='#e46aa0'):
    """A bubble-tea cup: a thin clear plastic cup with milk tea you can see through and the tapioca pearls resting
    inside at the bottom, a clear dome lid and a straw down into the pearls."""
    def r_in(z):   # the inside of the cup's wall at height z
        return 0.0262 + (0.0392 - 0.0262) * (z - 0.0035) / (0.143 - 0.0035)
    p = []
    # 28 Nov 2026 (the developer: "this boba drink not rendering correctly"): in the game the clear cup's inner and
    # outer walls and the see-through tea sorted against each other (stripes) and shaded each other dark. Now the cup
    # and the lid are each one clear skin (the far side is culled, so only the near wall is seen through) and the tea
    # is solid, standing on the pearls, which show through the cup at the bottom.
    cup = dio.lathe(name + '_Cup', [(0, 0.0), (0.026, 0.0), (0.0275, 0.004), (0.0405, 0.142), (0.0428, 0.1452)],
                    '#eef4f4', segs=48)
    p.append(tint(cup, '#eef4f4', 0.22))
    fill = 0.104
    base = 0.0038 + 0.0056 * 3.2                     # on top of the two layers of pearls
    liquid = dio.lathe(name + '_Tea', [(0, base), (r_in(base) - 0.0012, base), (r_in(fill) - 0.0012, fill),
                                       (0, fill)], tea, segs=48)
    p.append(dio.finish(liquid, tea, bevel=0, angle=50))
    rnd = random.Random(sum(map(ord, name)))
    pr = 0.0056
    layers = [(0.0038 + pr, [(0.0, 1), (0.0118, 6), (r_in(0.0038 + pr) - pr - 0.0009, 11)]),
              (0.0038 + pr * 2.65, [(0.0042, 3), (0.0158, 8)])]
    for li, (z, rings) in enumerate(layers):
        for rr, count in rings:
            for k in range(count):
                a = k / count * math.tau + li * 0.5 + rnd.uniform(-0.1, 0.1)
                p.append(dio.ball(f'{name}_Pearl{li}_{int(rr * 1e4)}_{k}', pr * rnd.uniform(0.92, 1.03),
                                  (math.cos(a) * rr, math.sin(a) * rr, z + rnd.uniform(-0.0005, 0.0005)), '#2b1a12', segs=14))
    lid = dio.lathe(name + '_Lid', [(0.0438, 0.1452), (0.0440, 0.1512), (0.0352, 0.1662), (0.016, 0.1745),
                                    (0, 0.1755)], '#f4f8f8', segs=48)
    p.append(tint(lid, '#f4f8f8', 0.3))
    p.append(dio.tube(name + '_Straw', [(0.006, 0.004, 0.012), (0.006, 0.004, 0.175), (0.011, 0.008, 0.232)], 0.0055,
                      straw, smooth=True, sides=14))
    return dio.join(p, name, apply=True)


def food_box(name, seed):
    """A polystyrene clamshell (bekas polistirena) left open with leftover rice and sambal."""
    rnd = random.Random(seed)
    w, d, h = 0.19, 0.15, 0.048
    p = [
        dio.box(name + '_Base', (w, d, h), (0, 0, h / 2), '#f3f2ec', bevel=0.012),
        dio.box(name + '_Hollow', (w - 0.016, d - 0.016, 0.004), (0, 0, h - 0.002), '#e7e5dc', bevel=0.004),
    ]
    lid = dio.box(name + '_Lid', (w, d, 0.034), (0, 0, 0.017), '#f3f2ec', bevel=0.011)
    dio.set_origin(lid, Vector((0, d / 2, 0)))
    lid.location = (0, d / 2, h)
    lid.rotation_euler = (math.radians(-118), 0, 0)
    p.append(lid)
    p.append(dio.blob(name + '_Rice', 0.045, (rnd.uniform(-0.03, 0.01), rnd.uniform(-0.02, 0.02), h + 0.004), '#f2efe4',
                      subdiv=3, noise=0.2, mat='DIO_Solid', seed=seed, scale=(1.4, 1.0, 0.45)))
    p.append(dio.blob(name + '_Sambal', 0.022, (0.045, -0.02, h + 0.006), '#b8362a', subdiv=2, noise=0.25,
                      mat='DIO_Solid', seed=seed + 1, scale=(1.2, 1.0, 0.45)))
    p.append(dio.blob(name + '_Egg', 0.02, (0.04, 0.03, h + 0.007), '#f4f1e8', subdiv=2, noise=0.08, mat='DIO_Solid',
                      seed=seed + 2, scale=(1.3, 1.0, 0.5)))
    return dio.join(p, name, apply=True)


def teh_ikat(name, seed):
    """A tied plastic bag of iced tea ("teh ikat"): a clear teardrop bag with the tea showing through, a raffia tie at
    its neck with a carrying loop, and a straw. Built standing; it is laid on its side when placed."""
    p = []
    bag = dio.lathe(name + '_Bag', [(0, 0.0), (0.028, 0.004), (0.046, 0.026), (0.051, 0.052), (0.045, 0.082),
                                    (0.026, 0.108), (0.0095, 0.124), (0.0075, 0.133), (0.011, 0.142), (0, 0.145)],
                    '#c9823f', segs=40)
    p.append(tint(bag, '#c9823f', 0.62))
    p.append(dio.torus(name + '_Tie', 0.0082, 0.0024, (0, 0, 0.127), '#e8dcc2', rot=(0, 0, 0), segs=(24, 8)))
    p.append(dio.tube(name + '_Loop', [(0.008, 0, 0.127), (0.03, 0.004, 0.142), (0.05, 0.0, 0.13), (0.045, -0.004, 0.11),
                                       (0.02, -0.002, 0.118), (0.008, 0, 0.127)], 0.0016, '#e8dcc2', smooth=True, sides=6))
    p.append(dio.tube(name + '_Straw', [(-0.004, 0.0, 0.03), (-0.006, 0.002, 0.13), (-0.012, 0.004, 0.19)], 0.0034,
                      '#d8453b', sides=12))
    return dio.join(p, name, apply=True)


def carrier_bag(name, color, seed):
    """A used plastic carrier bag lying squashed flat: a wrinkled, puffy body and its two handles at one end."""
    body = dio.blob(name + '_Body', 0.1, (0, 0, 0.032), color, subdiv=3, noise=0.07, mat='DIO_Solid', seed=seed,
                    scale=(1.55, 1.1, 0.32), angle=75)
    subdivide(body, 1)
    p = [body]
    for side in (-1, 1):   # the two handle loops, squashed flat on the ground beyond the bag's mouth
        h = dio.torus(f'{name}_Handle{side}', 0.04, 0.0075, (0.0, 0.0, 0.0), color, rot=(0, 0, 0), segs=(28, 8))
        apply_scale(h, (1.0, 0.5, 0.4))
        h.location = (0.175, side * 0.03, 0.006)
        h.rotation_euler = (0, math.radians(-6), side * math.radians(10))
        p.append(h)
    return dio.join(p, name, apply=True)


def paper(name, seed, r=0.055):
    """A ball of crumpled paper: big flat facets, as real crumpled paper has."""
    return dio.blob(name, r, (0, 0, r * 0.72), random.Random(seed).choice(('#ecebe4', '#f2f0e6', '#e3dfd2')), subdiv=2,
                    noise=0.2, mat='DIO_Solid', seed=seed, scale=(1.0, 0.92, 0.8), angle=18)


def sheet(name, seed, color='#f2f0e6'):
    """A loose sheet (a flyer, a receipt) lying on the ground, curled up at one end."""
    rnd = random.Random(seed)
    w, d = rnd.uniform(0.12, 0.16), rnd.uniform(0.08, 0.11)
    bpy.ops.mesh.primitive_grid_add(x_subdivisions=10, y_subdivisions=6, size=1, location=(0, 0, 0))
    o = bpy.context.active_object
    o.name = name
    apply_scale(o, (w, d, 1))
    for v in o.data.vertices:
        x = v.co.x / w + 0.5
        v.co.z = 0.002 + max(0.0, x - 0.6) ** 2 * 0.18 + rnd.uniform(0, 0.0015)
    sol = o.modifiers.new('Thick', 'SOLIDIFY')
    sol.thickness = 0.0012
    dio.select_only(o)
    bpy.ops.object.modifier_apply(modifier=sol.name)
    return dio.finish(o, color, bevel=0, angle=40)


def _flap(name, base, ang, length, width, droop, color, seed):
    """One of the two tied-off flaps of a bin bag: a thin plastic ribbon out of the knot, rising a little, then
    drooping, widest in the middle with a blunt end, slightly cupped and rippled."""
    rnd = random.Random(seed)
    n = 10
    d = Vector((math.cos(ang), math.sin(ang), 0))
    side = Vector((-math.sin(ang), math.cos(ang), 0))
    bm = bmesh.new()
    rows = []
    for i in range(n + 1):
        u = i / n
        c = base + d * (length * u) + Vector((0, 0, length * (0.55 * u - droop * u * u)))
        w = width * (0.3 + 0.7 * math.sin(math.pi * min(1.0, u * 0.92)))
        tw = 0.5 * u + rnd.uniform(-0.08, 0.08)
        s_t = side * math.cos(tw) + Vector((0, 0, 1)) * math.sin(tw)
        up = d.cross(s_t).normalized()
        ripple = up * (0.06 * width * math.sin(u * 11 + seed))
        rows.append([bm.verts.new(c - s_t * w / 2 + ripple), bm.verts.new(c + up * 0.12 * w),
                     bm.verts.new(c + s_t * w / 2 + ripple)])
    for i in range(n):
        for j in range(2):
            bm.faces.new([rows[i][j], rows[i][j + 1], rows[i + 1][j + 1], rows[i + 1][j]])
    me = bpy.data.meshes.new(name)
    bm.to_mesh(me)
    bm.free()
    o = bpy.data.objects.new(name, me)
    bpy.context.scene.collection.objects.link(o)
    sol = o.modifiers.new('Thick', 'SOLIDIFY')
    sol.thickness = 0.005
    sol.offset = 0
    dio.select_only(o)
    bpy.ops.object.modifier_apply(modifier=sol.name)
    subdivide(o, 1)
    return dio.finish(o, color, bevel=0, angle=80)


def bin_bag(name, loc, rot, size, color, seed, slump, lying):
    """A tied bin bag: a full, creased body; near the top the plastic gathers into a neck of fine pleats, twisted into a
    knot, with the two tied-off flaps hanging out of it."""
    rnd = random.Random(seed)
    R, Hh = size, size * 1.9 * (1 - 0.28 * slump)
    prof = [(0.0, 0.52), (0.04, 0.8), (0.14, 0.96), (0.3, 1.0), (0.46, 0.93), (0.6, 0.76), (0.71, 0.53), (0.79, 0.34),
            (0.85, 0.2), (0.89, 0.12), (0.92, 0.085), (0.95, 0.075)]
    segs, folds, phase, phase2 = 56, rnd.choice((6, 7, 8)), rnd.uniform(0, math.tau), rnd.uniform(0, math.tau)
    lean = Vector((rnd.uniform(-1, 1), rnd.uniform(-1, 1), 0)) * (0.1 * R)
    bm = bmesh.new()
    rings = []
    for t, f in prof:
        f *= 1 + 0.22 * slump * (1 - t)
        crease = 0.015 + 0.16 * max(0.0, min(1.0, (t - 0.35) / 0.4)) ** 1.5
        pleat = 0.32 * max(0.0, min(1.0, (t - 0.78) / 0.12))
        centre = lean * (t * t)
        ring = []
        for k in range(segs):
            phi = k / segs * math.tau
            r = R * f * (1 + crease * math.sin(folds * phi + phase) + pleat * math.sin(14 * phi + phase2 + t * 9)
                         + rnd.uniform(-0.018, 0.018))
            ring.append(bm.verts.new((centre.x + math.cos(phi) * r, centre.y + math.sin(phi) * r, t * Hh)))
        rings.append(ring)
    for i in range(len(rings) - 1):
        for k in range(segs):
            j = (k + 1) % segs
            bm.faces.new([rings[i][k], rings[i][j], rings[i + 1][j], rings[i + 1][k]])
    bot = bm.verts.new((0, 0, 0))
    top_c = lean * 0.9 + Vector((0, 0, 0.95 * Hh))
    top = bm.verts.new(top_c + Vector((0, 0, 0.01 * R)))
    for k in range(segs):
        j = (k + 1) % segs
        bm.faces.new([bot, rings[0][j], rings[0][k]])
        bm.faces.new([top, rings[-1][k], rings[-1][j]])
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    me = bpy.data.meshes.new(name + '_Body')
    bm.to_mesh(me)
    bm.free()
    body = bpy.data.objects.new(name + '_Body', me)
    bpy.context.scene.collection.objects.link(body)
    subdivide(body, 1)
    dio.finish(body, color, bevel=0, angle=80)
    knot = dio.blob(name + '_Knot', 0.15 * R, tuple(top_c + Vector((0, 0, 0.07 * R))), color, subdiv=2, noise=0.16,
                    mat='DIO_Solid', seed=seed, scale=(1.3, 1.05, 0.85), angle=80)
    subdivide(knot, 1)
    p = [body, knot]
    for k, a in enumerate((phase, phase + math.pi + rnd.uniform(-0.5, 0.5))):
        base = top_c + Vector((math.cos(a), math.sin(a), 0)) * 0.08 * R + Vector((0, 0, 0.09 * R))
        p.append(_flap(f'{name}_Flap{k}', base, a, R * rnd.uniform(0.5, 0.65), R * rnd.uniform(0.26, 0.34),
                       rnd.uniform(1.0, 1.5), color, seed * 3 + k))
    o = dio.assemble(p, name, loc, rot)
    for poly in o.data.polygons:
        poly.use_smooth = True
    if lying:
        o.rotation_euler = (math.radians(82), 0, rot)
        o.location = (loc[0], loc[1], loc[2] + R * 0.82)
    return o


# ---------------------------------------------------------------- placing pieces round a heap
def place(o, x, y, rot, lying=False, radius=0.0):
    if lying:
        o.rotation_euler = (math.pi / 2, 0, rot)
        o.location = (x, y, radius)
    else:
        o.rotation_euler = (0, 0, rot)
        o.location = (x, y, 0.0)
    return o


class Scatter:
    """Spots round the heap, at least `gap` apart so pieces never sit inside each other. Most land just outside the bags
    on one side, as if they spilled out of the heap; fewer lie further out."""
    def __init__(self, seed, r0=0.82, r1=1.35):
        self.rnd = random.Random(seed)
        self.r0, self.r1 = r0, r1
        self.spill = self.rnd.uniform(0, math.tau)
        self.used = []

    def spot(self, gap=0.17):
        for _ in range(300):
            a = self.spill + self.rnd.gauss(0, 0.75) if self.rnd.random() < 0.7 else self.rnd.uniform(0, math.tau)
            d = self.r0 + (self.r1 - self.r0) * self.rnd.random() ** 1.7
            x, y = math.cos(a) * d, math.sin(a) * d * 0.85
            if all((x - u) ** 2 + (y - v) ** 2 > (gap + g) ** 2 for u, v, g in self.used):
                self.used.append((x, y, gap))
                return x, y
        return x, y


def on_heap(o, bags, rnd, reach=0.55, max_z=0.42):
    """Rests a small piece on top of the bag heap: a ray straight down finds a bag's surface and the piece is laid on
    it, tilted with the surface. Returns False (and leaves the piece alone) when no bag is under the chosen point."""
    bpy.context.view_layer.update()
    dg = bpy.context.evaluated_depsgraph_get()
    names = {b.name for b in bags}
    for _ in range(20):
        a = rnd.uniform(0, math.tau)
        d = reach * math.sqrt(rnd.random())
        hit, loc, nrm, _, ob, _ = bpy.context.scene.ray_cast(dg, Vector((math.cos(a) * d, math.sin(a) * d, 3.0)),
                                                             Vector((0, 0, -1)))
        # on a bag's shoulder, never on its knot or flaps (they sit higher up)
        if hit and ob is not None and ob.name in names and nrm.z > 0.45 and loc.z < max_z:
            tilt = Vector((0, 0, 1)).rotation_difference(nrm).to_euler()
            o.rotation_euler = (tilt.x, tilt.y, rnd.uniform(0, math.tau))
            o.location = loc - nrm * 0.004
            return True
    return False


def pile(name, seed, bags, boxes, cans, bottles, cups, papers, carriers, food=0, teh=0, bundle=False, leaves=False,
         ground=None):
    rnd = random.Random(seed)
    sc = Scatter(seed)
    parts = []
    bag_colours = ('#26282b', '#26282b', '#2f3134', '#2b5a3a', '#264a7a')
    for k in range(bags):
        a = k / bags * math.tau + rnd.uniform(-0.4, 0.4)
        d = 0.0 if k == 0 else rnd.uniform(0.38, 0.5)
        size = 0.36 if k == 0 else rnd.uniform(0.26, 0.34)
        parts.append(W(bin_bag(f'{name}_Bag{k}', (math.cos(a) * d, math.sin(a) * d * 0.8, -0.012), rnd.uniform(0, 6.28),
                               size, bag_colours[k % len(bag_colours)] if k else '#26282b', seed * 13 + k,
                               rnd.choice((0.0, 0.3, 0.7)), k == bags - 1 and bags > 3), 'bag', seed * 13 + k))
    bag_objs = list(parts)
    _space_bags(bag_objs)              # 28 Nov 2026: no bag passes through another (the developer: "the blue trashbag
    sc.used.append((0.0, 0.0, 0.62))   # is also clipping"); the heap itself
    for k in range(boxes):
        x, y = sc.spot(0.3)
        b = W(as_obj(menu.cardboard_box(f'{name}_Box{k}', size=(0.46, 0.34, 0.3), seed=seed + k,
                                        contents=('papers', 'carton')[k % 2]), f'{name}_Box{k}'), 'cardboard', seed + k)
        parts.append(place(b, x, y, rnd.uniform(0, math.tau)))
    if bundle:
        x, y = sc.spot(0.38)
        parts.append(place(W(cardboard_bundle(f'{name}_Bundle', seed, size=(0.62, 0.46), sheets=6), 'cardboard', seed), x, y,
                           rnd.uniform(0, math.tau)))
    can_cols = (('#c8453b', '#f1f0ea'), ('#2f62b8', '#d8b23a'), ('#3f9a5c', '#f1f0ea'), ('#d8b23a', '#c8453b'),
                ('#8a2f5a', None), ('#e8e6e0', '#2f62b8'))
    for k in range(cans):
        x, y = sc.spot(0.08)
        body, band = can_cols[k % len(can_cols)]
        crushed = k % 4 == 3
        c = W(can(f'{name}_Can{k}', body, band, crushed), 'metal', seed * 17 + k)
        lying = not crushed and rnd.random() < 0.6
        parts.append(place(c, x, y, rnd.uniform(0, math.tau), lying, radius=0.0325))
    bottle_cols = (('#bfe1e4', '#2f62b8', '#2f62b8'), ('#cfe6c8', '#3f9a5c', '#f1f0ea'), ('#bfe1e4', '#c8453b', '#c8453b'))
    for k in range(bottles):
        x, y = sc.spot(0.13)
        pl, lb, cp = bottle_cols[k % len(bottle_cols)]
        parts.append(place(W(pet_bottle(f'{name}_Bottle{k}', pl, lb, cp), 'plastic', seed * 19 + k), x, y,
                           rnd.uniform(0, math.tau), True, radius=0.0318))
    for k in range(cups):
        x, y = sc.spot(0.1)
        cup = W(bubble_tea(f'{name}_Cup{k}', ('#c98c5a', '#b8784a', '#d9b48a')[k % 3], ('#e46aa0', '#3f9a5c', '#2f62b8')[k % 3]),
                'plastic', seed * 23 + k)
        if k % 2 == 1:   # knocked over on its side
            cup.rotation_euler = (math.radians(88), 0, rnd.uniform(0, math.tau))
            cup.location = (x, y, 0.041)
            parts.append(cup)
        else:
            parts.append(place(cup, x, y, rnd.uniform(0, math.tau)))
    for k in range(food):
        x, y = sc.spot(0.17)
        parts.append(place(W(food_box(f'{name}_Food{k}', seed * 3 + k), 'foam', seed * 3 + k), x, y, rnd.uniform(0, math.tau)))
    for k in range(teh):
        x, y = sc.spot(0.1)
        parts.append(place(W(teh_ikat(f'{name}_Teh{k}', seed * 5 + k), 'plastic', seed * 5 + k), x, y, rnd.uniform(0, math.tau),
                           True, radius=0.05))
    for k in range(carriers):
        x, y = sc.spot(0.14)
        parts.append(place(W(carrier_bag(f'{name}_Carrier{k}', ('#ece9e2', '#e6a0b4', '#c8453b')[k % 3], seed * 9 + k), 'bag',
                             seed * 9 + k, 0.6), x, y,
                           rnd.uniform(0, math.tau)))
    for k in range(max(1, papers // 3)):
        x, y = sc.spot(0.1)
        parts.append(place(W(sheet(f'{name}_Sheet{k}', seed * 11 + k, ('#f2f0e6', '#f6e7a8', '#e9f0f6')[k % 3]), 'paper',
                             seed * 11 + k), x, y,
                           rnd.uniform(0, math.tau)))
    for k in range(papers):
        x, y = sc.spot(0.07)
        pc = W(paper(f'{name}_Paper{k}', seed * 7 + k, rnd.uniform(0.045, 0.065)), 'paper', seed * 7 + k)
        if k % 2 == 0 and on_heap(pc, bag_objs, rnd):
            sc.used.pop()
            parts.append(pc)
            continue
        parts.append(place(pc, x, y, rnd.uniform(0, math.tau)))
    if leaves:
        heap, loose = yard.leaf_pile(name + '_Leaves', loc=(1.05, -0.5, 0.0), r=0.6, h=0.26, seed=seed, leaves=320, loose=80)
        parts.extend((heap, loose))
    if ground is not None:
        parts = _settle(parts, bag_objs, ground)
    return dio.assemble(parts, name, pivot=(0, 0, 0))


# ---------------------------------------------------------------- resting on the town's real floor (28 Nov 2026)
# The developer's screenshots: "the litter is clipping with the floor" and "the blue trashbag is also clipping. It
# should sit on the bottom along side the rest without clipping". The piles were built on a flat z = 0, but in the
# town a pile meets drain covers, groove strips, a kerb or the arcade's step, and the bags were spaced by angle only, so
# they passed through each other. spot_ground.json (sampled from Diorama_Menu.blend round each spot, in the pile's own
# axes: Unity turns each pile by its spot's yaw) gives the floor's height and the cells taken by furniture (stools,
# tables, bins, the signpost).
SPOT_GROUND = r"D:/Recreo/Recreo/BlenderSource/Town/spot_ground.json"


def _world_bm(o):
    bm = bmesh.new()
    bm.from_object(o, bpy.context.evaluated_depsgraph_get())
    bm.transform(o.matrix_world)
    return bm


def _bvh(o):
    from mathutils.bvhtree import BVHTree
    bm = _world_bm(o)
    t = BVHTree.FromBMesh(bm)
    bm.free()
    return t


def _space_bags(bags, step=0.02, tries=40):
    """Moves each bag after the first straight out from the heap's middle until it touches no earlier bag."""
    bpy.context.view_layer.update()
    for k, b in enumerate(bags[1:], 1):
        d = Vector((b.location.x, b.location.y, 0.0))
        d = d.normalized() if d.length > 1e-4 else Vector((math.cos(k * 2.1), math.sin(k * 2.1), 0.0))
        for _ in range(tries):
            bpy.context.view_layer.update()
            tb = _bvh(b)
            if not any(tb.overlap(_bvh(a)) for a in bags[:k]):
                break
            b.location += d * step


class Ground:
    """The floor round one spot: height (metres, relative to the floor under the spot's middle) and furniture."""
    def __init__(self, data):
        self.o, self.st, self.n = data['origin'], data['step'], data['n']
        self.h, self.b = data['heights'], data['blocked']

    def _ij(self, x, y):
        i = min(self.n - 1, max(0, int(round((x - self.o) / self.st))))
        j = min(self.n - 1, max(0, int(round((y - self.o) / self.st))))
        return i, j

    def height(self, x, y):
        i, j = self._ij(x, y)
        return self.h[j][i]

    def blocked(self, x, y):
        i, j = self._ij(x, y)
        return self.b[j][i] == 1


def _settle(parts, bags, ground):
    """Each piece rests on the real floor (lifted to the highest floor under its lowest points; over the road it
    drops to the road); a piece on the ground pushed out from a bag it would pass through; a piece over furniture
    left out."""
    bpy.context.view_layer.update()
    keep = []
    bag_trees = [_bvh(b) for b in bags]
    # the swept leaves (a mound and the single leaves over it and round it) move together and are never left out
    # (28 Nov 2026: treated as loose pieces, the leaves touched a bag, could not be pushed clear and were dropped, so
    # only a bare brown mound was left); the pair moves out from the bags it would pass through, then rests on the floor
    leafy = [o for o in parts if '_Leaves' in o.name]
    if leafy:
        mound = next((o for o in leafy if o.type == 'MESH' and not o.name.endswith('_Leaves_Leaves')), leafy[0])
        d = Vector((mound.location.x, mound.location.y, 0.0))
        if d.length < 1e-4:
            bm = _world_bm(mound)
            c = sum((v.co for v in bm.verts), Vector()) / max(1, len(bm.verts))
            bm.free()
            d = Vector((c.x, c.y, 0.0))
        d = d.normalized() if d.length > 1e-4 else Vector((1.0, 0.0, 0.0))
        for _ in range(25):
            bpy.context.view_layer.update()
            if not any(_bvh(mound).overlap(t) for t in bag_trees):
                break
            for o in leafy:
                o.location += d * 0.03
        bpy.context.view_layer.update()
        bm = _world_bm(mound)
        low = [v.co.copy() for v in bm.verts]
        bm.free()
        zmin = min(v.z for v in low)
        low = [v for v in low if v.z < zmin + 0.03]
        lift = max(ground.height(v.x, v.y) for v in low[::max(1, len(low) // 80)])
        for o in leafy:
            o.location.z += lift
        keep += leafy
    for o in parts:
        if o in leafy:
            continue
        bm = _world_bm(o)
        vs = [v.co.copy() for v in bm.verts]
        bm.free()
        if not vs:
            keep.append(o)
            continue
        zmin = min(v.z for v in vs)
        low = [v for v in vs if v.z < zmin + 0.03]
        foot = low[::max(1, len(low) // 60)]
        if any(ground.blocked(v.x, v.y) for v in foot):
            bpy.data.objects.remove(o, do_unlink=True)
            continue
        on_heap = o not in bags and zmin > 0.05
        if o not in bags and not on_heap and bag_trees:
            d = Vector((o.location.x, o.location.y, 0.0))
            d = d.normalized() if d.length > 1e-4 else Vector((1.0, 0.0, 0.0))
            for _ in range(15):
                bpy.context.view_layer.update()
                if not any(_bvh(o).overlap(t) for t in bag_trees):
                    break
                o.location += d * 0.03
            else:
                bpy.data.objects.remove(o, do_unlink=True)
                continue
            bpy.context.view_layer.update()
            bm = _world_bm(o)
            vs = [v.co.copy() for v in bm.verts]
            bm.free()
            zmin = min(v.z for v in vs)
            low = [v for v in vs if v.z < zmin + 0.03]
        lift = max(ground.height(v.x, v.y) for v in low[::max(1, len(low) // 80)])
        o.location.z += lift
        keep.append(o)
    return keep


def sign(name='Spot_Sign'):
    parts = [
        dio.cyl(name + '_Pole', 0.035, 1.55, (0, 0, 0.775), '#3a3f45', verts=24, bevel=0.005),
        dio.cyl(name + '_Foot', 0.16, 0.05, (0, 0, 0.025), '#3a3f45', verts=32, bevel=0.01),
        dio.cyl(name + '_Cap', 0.04, 0.03, (0, 0, 1.565), '#3a3f45', verts=24, bevel=0.008),
        dio.box(name + '_Board', (0.9, 0.06, 0.42), (0, -0.05, 1.42), '#f4f1ea', bevel=0.02),
        dio.box(name + '_Frame', (0.96, 0.05, 0.48), (0, -0.015, 1.42), '#2f8a57', bevel=0.02),
    ]
    for side in (-1, 1):
        parts.append(dio.box(f'{name}_Clamp{side}', (0.1, 0.09, 0.04), (0, 0.0, 1.42 + side * 0.15), '#3a3f45', bevel=0.008))
    return dio.assemble(parts, name, pivot=(0, 0, 0))


def build():
    dio.clear_scene()
    dio.collection('Town')
    import json
    gd = json.load(open(SPOT_GROUND)) if os.path.exists(SPOT_GROUND) else {}
    g = lambda n: Ground(gd[n]) if n in gd else None
    out = [
        # Campus bus stop: drinks and snacks from between lectures
        pile('Mess_Campus', 11, bags=3, boxes=1, cans=8, bottles=4, cups=3, papers=8, carriers=2, teh=2,
             ground=g('Mess_Campus')),
        # The house: kitchen rubbish put out by the door
        pile('Mess_Kitchen', 23, bags=4, boxes=2, cans=4, bottles=2, cups=1, papers=5, carriers=3, food=2, bundle=True,
             ground=g('Mess_Kitchen')),
        # Community corner: a gotong-royong heap with swept leaves
        pile('Mess_GotongRoyong', 37, bags=4, boxes=0, cans=4, bottles=3, cups=1, papers=4, carriers=2, food=1, leaves=True,
             ground=g('Mess_GotongRoyong')),
        # Recycling corner: everything dumped beside the bins
        pile('Mess_Challenge', 41, bags=5, boxes=2, cans=8, bottles=5, cups=2, papers=6, carriers=3, food=1, teh=1,
             bundle=True, ground=g('Mess_Challenge')),
        sign(),
    ]
    for k, o in enumerate(out):        # spread out in the .blend so they are easy to look at; Unity places them
        o.location = (k * 3.4, 0, 0)
    return out


def export_props(out_dir=r"D:/Recreo/Recreo/Assets/_Project/Art/Models/Town", game_tris=45000):
    """Writes Props_Town.fbx with a game copy of each pile: the full-detail piles stay in the .blend (for close-ups and
    report renders, about 1.7 million triangles), and the FBX gets copies reduced with Decimate (Collapse, which keeps
    the vertex colours, so the grime survives) to about `game_tris` triangles each. The blender-game-optimization skill
    puts a whole mobile scene at about 100-300k visible triangles; from the town camera (about 14 m away) the reduced
    piles look the same."""
    os.makedirs(out_dir, exist_ok=True)
    path = os.path.join(out_dir, "Props_Town.fbx")
    names = ['Mess_Campus', 'Mess_Kitchen', 'Mess_GotongRoyong', 'Mess_Challenge', 'Spot_Sign']
    copies, report = [], {}
    for n in names:
        src = bpy.data.objects[n]
        tris = sum(len(poly.vertices) - 2 for poly in src.data.polygons)
        c = src.copy()
        c.data = src.data.copy()
        bpy.context.scene.collection.objects.link(c)
        c.location = (0, 0, 0)
        if tris > game_tris:
            m = c.modifiers.new('Game', 'DECIMATE')
            m.decimate_type = 'COLLAPSE'
            m.ratio = game_tris / tris
            dio.select_only(c)
            bpy.ops.object.modifier_apply(modifier=m.name)
        report[n] = (tris, sum(len(poly.vertices) - 2 for poly in c.data.polygons))
        src.name = n + '__hero'
        c.name = n
        copies.append((src, c, n))
    bpy.ops.object.select_all(action='DESELECT')
    for _, c, _ in copies:
        c.select_set(True)
    bpy.context.view_layer.objects.active = copies[0][1]
    kw = dict(filepath=path, use_selection=True, object_types={"MESH"}, apply_unit_scale=True,
              apply_scale_options="FBX_SCALE_UNITS", axis_forward="-Z", axis_up="Y", use_mesh_modifiers=True,
              mesh_smooth_type="FACE", bake_space_transform=False, add_leaf_bones=False, use_custom_props=False,
              use_triangles=True)
    try:
        bpy.ops.export_scene.fbx(colors_type="SRGB", **kw)
    except TypeError:
        bpy.ops.export_scene.fbx(**kw)
    for src, c, n in copies:
        me = c.data
        bpy.data.objects.remove(c, do_unlink=True)
        if me.users == 0:
            bpy.data.meshes.remove(me)
        src.name = n
    return path, os.path.getsize(path), report


# The fourth pass (after the developer's reference pictures): the bag, the clamshell and the bundle come from
# town_props_v4.py and replace the versions above.
_v4spec = importlib.util.spec_from_file_location('town_props_v4', r'D:/Recreo/Recreo/BlenderSource/Town/town_props_v4.py')
v4 = importlib.util.module_from_spec(_v4spec); _v4spec.loader.exec_module(v4)
v4.dio, v4.subdivide, v4.apply_scale = dio, subdivide, apply_scale
bin_bag = v4.bin_bag
food_box = v4.food_box
cardboard_bundle = v4.cardboard_bundle
carrier_bag = v4.carrier_bag

# Grime, dust, stains and wear in the vertex colours (weathering.py; the developer: "the trash look too clean").
_wspec = importlib.util.spec_from_file_location('town_weathering', r'D:/Recreo/Recreo/BlenderSource/Town/weathering.py')
weathering = importlib.util.module_from_spec(_wspec); _wspec.loader.exec_module(weathering)
weathering.dio = dio


def W(o, profile, seed=0, strength=1.0):
    return weathering.weather(o, profile, seed, strength)

if True:
    PROPS = build()
