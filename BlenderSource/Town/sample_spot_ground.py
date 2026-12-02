"""Samples the floor round each walkable-town spot into spot_ground.json (28 Nov 2026, Iteration 53).

The litter piles (build_town_props.py) are built at the origin and placed by Unity at each spot, turned by the spot's
yaw. To rest every piece on the town's real floor (pavement, groove strips, drain covers, kerb, arcade step, tree beds)
and keep it off the furniture (stools, tables, bins, the bicycle, the signpost), this script ray-casts the menu town
on a 4 cm grid round each spot, in the pile's own axes, and writes:
    origin, step, n   the grid (pile-local metres, x and y from -2.6 to 2.6)
    floor             the floor's height under the spot's middle (Blender z = Unity local y; Unity's spot stands there)
    heights[j][i]     the floor's height relative to `floor`
    blocked[j][i]     1 where furniture stands within 0.9 m above the floor (or the signpost's base)

Run in Diorama_Menu.blend through the Blender MCP, after any change to the menu town near a spot, then rebuild the
piles (exec build_town_props.py in Props_Town.blend; export_props()):
    exec(open(r"D:/Recreo/Recreo/BlenderSource/Town/sample_spot_ground.py", encoding="utf-8").read())
Keep SPOTS in step with Editor/TownTool.cs → Spots (position x/z, yaw, sign position).
"""
import bpy, bmesh, math, json
from mathutils import Vector
from mathutils.bvhtree import BVHTree

OUT = r"D:/Recreo/Recreo/BlenderSource/Town/spot_ground.json"
SPOTS = {  # Unity rig-local position (x, z), yaw (degrees), sign position (Unity, spot-local x, z)
    'Mess_Campus': ((-11.0, 8.0), 20.0, (1.5, -1.4)),
    'Mess_Kitchen': ((4.5, -5.6), 160.0, (1.6, 0.6)),
    'Mess_GotongRoyong': ((11.0, 9.0), 250.0, (1.5, -1.4)),
    'Mess_Challenge': ((-3.9, 9.9), 300.0, (-2.4, -0.5)),   # 30 Nov 2026: moved to the hedge kerb beside the cage
}
FLOOR = ('Pavement', 'PavementGroove', 'DrainCover', 'Kerb_', 'Road', 'GroundWide', 'Det_TreeBed')
R, STEP = 2.6, 0.04


def _is_floor(o):
    return o.name.startswith(FLOOR) or o.name.endswith('_ArcadeFloor')


def _bvh(objs, dg):
    bm = bmesh.new()
    for o in objs:
        tmp = bmesh.new()
        tmp.from_object(o, dg)
        tmp.transform(o.matrix_world)
        me = bpy.data.meshes.new('tmp')
        tmp.to_mesh(me)
        tmp.free()
        bm.from_mesh(me)
        bpy.data.meshes.remove(me)
    t = BVHTree.FromBMesh(bm)
    bm.free()
    return t


def _bounds(o):
    pts = [o.matrix_world @ Vector(c) for c in o.bound_box]
    return (Vector((min(p.x for p in pts), min(p.y for p in pts), min(p.z for p in pts))),
            Vector((max(p.x for p in pts), max(p.y for p in pts), max(p.z for p in pts))))


def sample():
    dg = bpy.context.evaluated_depsgraph_get()
    out = {}
    for name, ((sx, sz), yaw, sign) in SPOTS.items():
        cX, cY = -sx, -sz                       # Unity (x, z) = Blender (-x, -y)
        near = []
        for o in bpy.data.objects:
            if o.type != 'MESH' or o.name == 'SkyBackdrop':
                continue
            lo, hi = _bounds(o)
            if hi.x < cX - 4 or lo.x > cX + 4 or hi.y < cY - 4 or lo.y > cY + 4:
                continue
            near.append(o)
        floors = [o for o in near if _is_floor(o)]
        obst = [o for o in near if not _is_floor(o) and _bounds(o)[0].z < 1.0]
        fb = _bvh(floors, dg)
        ob = _bvh(obst, dg) if obst else None
        th = math.radians(yaw)
        c, s = math.cos(th), math.sin(th)
        n = int(2 * R / STEP) + 1
        g0 = fb.ray_cast(Vector((cX, cY, 3.0)), Vector((0, 0, -1)), 10.0)[0].z
        sgX, sgY = -(sx + sign[0]), -(sz + sign[1])
        H, B = [], []
        for j in range(n):
            py = -R + j * STEP
            rowh, rowb = [], []
            for i in range(n):
                px = -R + i * STEP
                X = cX + px * c + py * s            # the pile's local axes, turned by Unity's yaw
                Y = cY - px * s + py * c
                hit = fb.ray_cast(Vector((X, Y, 3.0)), Vector((0, 0, -1)), 10.0)[0]
                h = (hit.z if hit else g0) - g0
                blk = ob is not None and ob.ray_cast(Vector((X, Y, g0 + h + 0.9)), Vector((0, 0, -1)), 0.89)[0] is not None
                if math.hypot(X - sgX, Y - sgY) < 0.32:
                    blk = True
                rowh.append(round(h, 4))
                rowb.append(1 if blk else 0)
            H.append(rowh)
            B.append(rowb)
        out[name] = dict(origin=-R, step=STEP, n=n, floor=round(g0, 4), heights=H, blocked=B,
                         obstacles=sorted({o.name.split('.')[0] for o in obst})[:40])
    json.dump(out, open(OUT, 'w'))
    return {k: (v['floor'], sum(map(sum, v['blocked']))) for k, v in out.items()}


if True:
    print(sample())
