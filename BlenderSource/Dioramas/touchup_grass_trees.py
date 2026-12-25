"""22 Dec 2026 (D113 touch-up): lawn-coloured grass in clumps for Level 1 and Level 3, and Level 1's trees moved clear
of the faculty building.

    blender -b Diorama_Campus.blend       --python-exit-code 1 -P touchup_grass_trees.py -- Campus
    blender -b Diorama_GotongRoyong.blend --python-exit-code 1 -P touchup_grass_trees.py -- GotongRoyong

The old tufts read as dark specks: each blade was lit like a small wall. A blade now takes the colour of the lawn under
it, only a little lighter at its tip, and its normals point up, so it is lit exactly like the ground.
"""
import math
import os
import random
import sys

import bpy
import bmesh
from mathutils import Vector
from mathutils.bvhtree import BVHTree

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import dio_kit as dio

SCENE = sys.argv[sys.argv.index('--') + 1]
# (x0, y0, x1, y1, clumps, loose tufts)
AREAS = {'Campus': [(-29.5, 1.7, 29.5, 17.2, 230, 260), (-40, 1.7, -29.5, 30, 30, 30), (29.5, 1.7, 40, 30, 30, 30)],
         'GotongRoyong': [(-29.5, 1.5, 29.5, 14.1, 210, 240)]}
SEED = {'Campus': 105, 'GotongRoyong': 106}


def new_grass():
    for name in ('Grass', 'GrassSides', 'GrassFar'):
        o = bpy.data.objects.get(name)
        if o:
            bpy.data.objects.remove(o, do_unlink=True)
    bpy.context.view_layer.update()
    skin = bpy.data.objects['LawnSkin']
    bm = bmesh.new()
    bm.from_mesh(skin.data)
    bm.transform(skin.matrix_world)
    bm.faces.ensure_lookup_table()
    layer = bm.loops.layers.color.get('Col') or bm.loops.layers.float_color.get('Col')
    tree = BVHTree.FromBMesh(bm)
    dg = bpy.context.evaluated_depsgraph_get()
    scene = bpy.context.scene

    def lawn(x, y):
        """The lawn's point and colour at (x, y), or None where something stands on it."""
        hit, _n, fi, _d = tree.ray_cast(Vector((x, y, 5)), Vector((0, 0, -1)))
        if hit is None:
            return None
        for dx, dy in ((0, 0), (0.16, 0), (-0.16, 0), (0, 0.16), (0, -0.16)):
            ok, _p, _nn, _i, ob, _m = scene.ray_cast(dg, Vector((x + dx, y + dy, hit.z + 0.9)), Vector((0, 0, -1)))
            if not ok or ob.name not in ('LawnSkin', 'Lawn'):
                return None
        cs = [l[layer] for l in bm.faces[fi].loops]
        rgb = [sum(c[k] for c in cs) / len(cs) for k in range(3)]
        # bmesh reads byte colours as sRGB, a colour attribute's .color is linear
        return hit, [v / 12.92 if v <= 0.04045 else ((v + 0.055) / 1.055) ** 2.4 for v in rgb]

    rnd = random.Random(SEED[SCENE])
    verts, faces, cols = [], [], []

    def tuft(x, y, size):
        at = lawn(x, y)
        if at is None:
            return False
        p, base = at
        hue = rnd.uniform(0.97, 1.08)
        for _ in range(rnd.randint(4, 6)):
            a = rnd.uniform(0, math.tau)
            d = Vector((math.cos(a), math.sin(a), 0))
            side = Vector((-d.y, d.x, 0))
            h, w, lean = size * rnd.uniform(0.75, 1.15), rnd.uniform(0.026, 0.038), rnd.uniform(0.05, 0.13)
            root = p + d * rnd.uniform(0.0, 0.07) - Vector((0, 0, 0.01))
            tip = root + d * lean + Vector((0, 0, h))
            n = len(verts)
            verts.extend([root - side * w * 1.2, root + side * w * 1.2, tip])      # one triangle a side is enough
            low = [c * hue for c in base]
            top = [min(1.0, c * hue * k) for c, k in zip(base, (1.45, 1.28, 1.15))]
            faces.append((n, n + 1, n + 2)); cols.append((low, low, top))
            faces.append((n + 2, n + 1, n)); cols.append((top, low, low))                       # seen from both sides
        return True

    made = 0
    for x0, y0, x1, y1, clumps, loose in AREAS[SCENE]:
        for _ in range(clumps):
            cx, cy, r = rnd.uniform(x0, x1), rnd.uniform(y0, y1), rnd.uniform(0.25, 0.75)
            for _k in range(rnd.randint(5, 13)):
                a, q = rnd.uniform(0, math.tau), rnd.random() ** 0.7
                made += tuft(cx + math.cos(a) * r * q * 1.5, cy + math.sin(a) * r * q, 0.24 - 0.12 * q)
        for _ in range(loose):
            made += tuft(rnd.uniform(x0, x1), rnd.uniform(y0, y1), 0.12)
    bm.free()
    me = bpy.data.meshes.new('Grass')
    me.from_pydata(verts, [], faces)
    me.materials.append(dio.material('DIO_Grass'))
    ca = me.color_attributes.new('Col', 'BYTE_COLOR', 'CORNER')
    for poly, c in zip(me.polygons, cols):
        for li, rgb in zip(poly.loop_indices, c):
            ca.data[li].color = (*rgb, 1)
    me.color_attributes.active_color = ca
    me.normals_split_custom_set([(0, 0, 1)] * len(me.loops))
    o = bpy.data.objects.new('Grass', me)
    dio.collection().objects.link(o)
    print('DONE grass', made, 'tufts', len(faces), 'faces')


def move_trees():
    for name, by in (('TreeL2', (-4.4, -5.5, -0.575)), ('TreeR2', (4.6, -1.9, -0.575)), ('TreeBack2', (0, 1.6, 0))):
        for o in (bpy.data.objects[name + '_Wood'], bpy.data.objects['Sway_' + name]):
            if not o.get('moved_22dec'):
                o.location += Vector(by)
                o['moved_22dec'] = True
    bpy.context.view_layer.update()


if SCENE == 'Campus':
    move_trees()
new_grass()
trees = [o.name for o in bpy.data.objects if o.name.startswith(('Tree', 'Sway_Tree', 'Deco_Tree', 'Sway_Deco_Tree'))]
print('DONE clashes', [c for c in dio.clash_report(trees, ignore_prefix=('Grass', 'LawnSkin'))])
# closer cameras (the edge of the world stays out of the frame): place, downward angle, vertical angle of view
place, pitch, fov = {'Campus': ((0.5, -11.0, 6.2), 6.0, 40.0), 'GotongRoyong': ((0.0, -11.8, 6.6), 8.0, 40.0)}[SCENE]
dio.aim_camera(place, pitch, fov)
bpy.ops.wm.save_as_mainfile(filepath=bpy.data.filepath, compress=True)
# the export: optimise_dioramas.py -- <name>
