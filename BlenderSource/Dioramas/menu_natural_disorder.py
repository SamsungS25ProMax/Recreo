"""The menu town's natural disorder (28 Nov 2026, Iteration 54), after the developer: "the motorcycle, trashbin, plant
in the pot and somethings look way too organized, almost robotic" ("please do it for me").

People leave things a little out of line: scooters parked at different angles and gaps, bins not quite in a row,
pots turned and nudged, stools pulled out from their tables, boxes dropped off askew. Each object (or group: a pot with
its plant, a table with its cup and glass) gets a small random turn and nudge (and a pot a small change of size) from a
fixed seed, so a rebuild gives the same town. A move is kept only if it makes the object touch nothing it didn't touch
before (a ray-tree overlap test against its neighbours, the floors excepted); otherwise it is tried at half the size,
then dropped. Turns are about each object's own origin on the ground, so everything stays standing.

Run in Diorama_Menu.blend through the Blender MCP (after menu_town_polish.py):
    exec(open(r"D:/Recreo/Recreo/BlenderSource/Dioramas/menu_natural_disorder.py", encoding="utf-8").read())
    disorder()
then save (compress=True), dio.export('Menu'), run Town/sample_spot_ground.py (the furniture moved) and rebuild the
litter piles (Town/build_town_props.py, export_props()), and in Unity run Recreo → Tools → Town → Place walk models
(rebakes the walking area round the moved things). Run it once: a second run moves things again.
"""
import bpy, bmesh, math, random
from mathutils import Vector, Matrix
from mathutils.bvhtree import BVHTree

FLOOR = ('Pavement', 'PavementGroove', 'DrainCover', 'Kerb_', 'Road', 'GroundWide', 'Det_TreeBed', 'Sky', 'Hill',
         'Drift', 'Cloud')
SEED = 54

# (object names in one group, max turn in degrees, max nudge x, max nudge y (metres), size range or None)
def groups():
    g = []
    for n in ('Bin_PAPER', 'Bin_PLASTIC_METAL', 'Bin_GLASS', 'Bin_GENERAL'):
        g.append(([n], 6.0, 0.05, 0.08, None))
    for k in range(9):
        if bpy.data.objects.get(f'Pot{k}'):
            g.append(([f'Pot{k}', f'Sway_Plant{k}'], 180.0, 0.14, 0.10, (0.9, 1.1)))
    for k in range(3):
        g.append(([f'Det_Scooter{k}'], 15.0, 0.18, 0.16, None))
    for o in list(bpy.data.objects):
        if o.name.startswith('Det_Table'):
            t = o.name[len('Det_Table'):]
            g.append(([o.name, f'Det_Cup{t}', f'Det_Glass{t}'], 25.0, 0.06, 0.06, None))
    for o in list(bpy.data.objects):
        if o.name.startswith('Det_Stool'):
            g.append(([o.name], 180.0, 0.12, 0.12, None))
    for o in list(bpy.data.objects):
        if o.name.startswith('Drop_'):
            g.append(([o.name], 9.0, 0.05, 0.05, None))
    for o in list(bpy.data.objects):
        if o.name.startswith('Det_PlanterShrub'):
            g.append(([o.name], 180.0, 0.03, 0.02, (0.9, 1.1)))
    g.append((['Det_Bicycle'], 6.0, 0.06, 0.04, None))
    g.append((['Det_CarL'], 3.0, 0.25, 0.08, None))
    g.append((['Det_CarR'], 3.0, 0.25, 0.08, None))
    return g


def _bounds(o):
    pts = [o.matrix_world @ Vector(c) for c in o.bound_box]
    return (Vector((min(p.x for p in pts), min(p.y for p in pts), min(p.z for p in pts))),
            Vector((max(p.x for p in pts), max(p.y for p in pts), max(p.z for p in pts))))


def _tree(o, dg):
    bm = bmesh.new()
    bm.from_object(o, dg)
    bm.transform(o.matrix_world)
    t = BVHTree.FromBMesh(bm)
    bm.free()
    return t


def _touching(objs, others, dg):
    """The neighbours (names) any of objs passes through or touches."""
    lo = Vector((min(_bounds(o)[0].x for o in objs), min(_bounds(o)[0].y for o in objs), min(_bounds(o)[0].z for o in objs)))
    hi = Vector((max(_bounds(o)[1].x for o in objs), max(_bounds(o)[1].y for o in objs), max(_bounds(o)[1].z for o in objs)))
    near = []
    for b in others:
        blo, bhi = _bounds(b)
        if blo.x > hi.x + 0.02 or bhi.x < lo.x - 0.02 or blo.y > hi.y + 0.02 or bhi.y < lo.y - 0.02 or \
           blo.z > hi.z + 0.02 or bhi.z < lo.z - 0.02:
            continue
        near.append(b)
    if not near:
        return set()
    mine = [_tree(o, dg) for o in objs]
    return {b.name for b in near if any(t.overlap(_tree(b, dg)) for t in mine)}


def disorder():
    rnd = random.Random(SEED)
    others_all = [o for o in bpy.data.objects if o.type == 'MESH' and not o.name.startswith(FLOOR)
                  and not o.name.endswith('_ArcadeFloor')]
    report = {'moved': 0, 'halved': 0, 'kept': 0}
    for names, turn, nx, ny, size in groups():
        objs = [bpy.data.objects.get(n) for n in names]
        objs = [o for o in objs if o is not None]
        if not objs:
            continue
        pivot = objs[0].matrix_world.translation.copy()
        others = [o for o in others_all if o not in objs]
        bpy.context.view_layer.update()
        dg = bpy.context.evaluated_depsgraph_get()
        before = _touching(objs, others, dg)
        saved = [o.matrix_world.copy() for o in objs]
        a = math.radians(rnd.uniform(-turn, turn))
        dx, dy = rnd.uniform(-nx, nx), rnd.uniform(-ny, ny)
        s = rnd.uniform(*size) if size else 1.0
        done = False
        for k in (1.0, 0.5):
            M = (Matrix.Translation(pivot + Vector((dx * k, dy * k, 0.0))) @ Matrix.Rotation(a * k, 4, 'Z') @
                 Matrix.Scale(1.0 + (s - 1.0) * k, 4) @ Matrix.Translation(-pivot))
            for o, m0 in zip(objs, saved):
                o.matrix_world = M @ m0
            bpy.context.view_layer.update()
            dg = bpy.context.evaluated_depsgraph_get()
            if _touching(objs, others, dg) <= before:
                report['moved' if k == 1.0 else 'halved'] += 1
                done = True
                break
        if not done:
            for o, m0 in zip(objs, saved):
                o.matrix_world = m0
            report['kept'] += 1
    bpy.context.view_layer.update()
    return report
