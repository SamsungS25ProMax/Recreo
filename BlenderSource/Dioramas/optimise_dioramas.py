"""22 Dec 2026 (D113 touch-up): lighter 3D scenes. The one script to run after a change to a scene:

    blender -b Diorama_<Name>.blend --python-exit-code 1 -P optimise_dioramas.py -- <Name>
    (Menu, Campus, GotongRoyong, Kitchen, Practice, SkyIsland)

It gives bevels one step, reduces the heaviest props with a modifier, leaves out what a level's fixed camera can't see,
splits the town along the street, mends the lamps, then saves and exports. Safe to run again.
"""
import math
import random
import sys

import bpy
import bmesh
from mathutils import Matrix, Vector

sys.path.insert(0, r'D:/Recreo/Recreo/BlenderSource/Dioramas')
import dio_kit as dio
sys.modules['dio'] = dio                       # menu_props looks it up by this name

NAME = sys.argv[sys.argv.index('--') + 1]
O = bpy.data.objects
TREES = {'Sway_Tree': 0.4, 'Sway_Deco_Tree': 0.4, 'Sway_PlanterTree': 0.4, 'Sway_Flame': 0.45, 'Sway_Out_Tree': 0.4}
RULES = {
    'Menu': {**TREES, 'Det_Scooter': 0.5, 'Det_Bicycle': 0.5, 'Det_Car': 0.45, 'Bin_': 0.5,
             'Sway_Plant': 0.5, 'Pot': 0.5, 'Drop_Crate': 0.4, 'Kopi_': 0.6, 'Clutter_ChairStack': 0.6,
             'Clutter_Crates': 0.6, 'Det_Stool': 0.5, 'Park_Bench': 0.6},
    'Campus': {**TREES, 'Scooter': 0.5, 'Bike': 0.5, 'Deco_Car': 0.5, 'Bench': 0.6, 'Deco_Bench': 0.6},
    'GotongRoyong': {**TREES, 'Leaves': 0.7, 'Chair': 0.5, 'Car': 0.5, 'RoadCar': 0.6, 'PorchScooter': 0.5,
                     'PorchBike': 0.5, 'RoadScooter': 0.6},
    'Kitchen': TREES, 'Practice': TREES, 'SkyIsland': {'Lantern': 0.5}}


def menu_town():
    for name in ('Det_Scooter0', 'Det_Scooter2'):                    # one motorcycle (Det_Scooter1, with the helmet)
        if name in O:
            O.remove(O[name], do_unlink=True)
    for o in [o for o in O if o.name.startswith('Sway_Lantern')]:    # the red lanterns ("genuinely awful")
        O.remove(o, do_unlink=True)
    for o in [o for o in O if o.name in ('Kopi_Clock', 'Kopi_Menu') or o.name.startswith('Cat_Fridge')]:
        O.remove(o, do_unlink=True)                                  # the kopitiam's wall clock and chalk board
    with bpy.data.libraries.load(r'D:/Recreo/Recreo/BlenderSource/Dioramas/FridgeCat.blend') as (src, dst):   # on the drinks fridge instead:
        dst.objects = ['Cat_Fridge']                                 # a grumpy painted cat, made by fridge_cat.py
    cat = dst.objects[0]
    bpy.context.scene.collection.objects.link(cat)
    cat.data.materials[0] = dio.material('DIO_CatFur')
    cat.location = (-8.15, 8.87, 2.137)
    if 'Clutter_MenuPicture' in O:
        return
    import menu_clutter as mc                                        # a real menu on the kopitiam's board
    old = O['Clutter_AFrame']
    place = old.matrix_world.copy()
    O.remove(old, do_unlink=True)
    frame, pictures = mc.a_frame('Clutter_AFrame', picture=True)
    foot = frame.matrix_world.copy()
    frame.matrix_world = place
    me = bpy.data.meshes.new('Clutter_MenuPicture')
    pts = [foot.inverted() @ p for four in pictures for p in four]
    me.from_pydata(pts, [], [(0, 1, 2, 3), (4, 5, 6, 7)])
    uv = me.uv_layers.new(name='UVMap')
    for i, at in enumerate([(0, 0), (1, 0), (1, 1), (0, 1)] * 2):
        uv.data[i].uv = at
    o = O.new('Clutter_MenuPicture', me)
    bpy.context.scene.collection.objects.link(o)
    dio.finish(o, '#ffffff', mat='DIO_MenuBoard', smooth=False)
    o.matrix_world = place


def thin_leaves(name, keep=0.45, grow=1.42):
    """The island's trees: 7,000 separate leaves each. Fewer, larger leaves fill the same crown."""
    o = O[name]
    if o.get('thinned'):
        return
    leaf = next(i for i, m in enumerate(o.data.materials) if m.name.startswith('PH_TreeLeaves'))
    bm = bmesh.new()
    bm.from_mesh(o.data)
    rnd, seen, gone = random.Random(3), set(), []
    for f in bm.faces:
        if f.material_index != leaf or f in seen:
            continue
        part, stack = [], [f]
        seen.add(f)
        while stack:
            x = stack.pop()
            part.append(x)
            for v in x.verts:
                for y in v.link_faces:
                    if y not in seen and y.material_index == leaf:
                        seen.add(y)
                        stack.append(y)
        vs = {v for x in part for v in x.verts}
        if rnd.random() > keep:
            gone += vs
        else:
            mid = sum((v.co for v in vs), Vector()) / len(vs)
            for v in vs:
                v.co = mid + (v.co - mid) * grow
    bmesh.ops.delete(bm, geom=gone, context='VERTS')
    bm.to_mesh(o.data)
    bm.free()
    o['thinned'] = True


def thin_bark(name, keep=0.35):
    """The same trees' trunk and branches, about 32,000 triangles each."""
    o = O[name]
    if o.get('thin_bark'):
        return
    dio.select_only(o)
    bark = {i for i, m in enumerate(o.data.materials) if not m.name.startswith('PH_TreeLeaves')}
    for v in o.data.vertices:
        v.select = False
    for e in o.data.edges:
        e.select = False
    for f in o.data.polygons:
        f.select = f.material_index in bark
    bpy.ops.object.mode_set(mode='EDIT')
    bpy.ops.mesh.decimate(ratio=keep)
    bpy.ops.object.mode_set(mode='OBJECT')
    o['thin_bark'] = True


if NAME == 'Menu':
    menu_town()
if NAME == 'SkyIsland':
    thin_leaves('TreeA')
    thin_leaves('TreeB')
    thin_bark('TreeA')
    thin_bark('TreeB')
print('DONE lamps', [o.name for o in [o for o in O if o.name in ('Lamp0', 'Lamp1', 'LampL', 'LampR')] if dio.mend_lamp(o)])
dio.lighten(RULES[NAME])
if NAME in ('Campus', 'GotongRoyong'):                               # a tree outside the picture is only a shadow
    for o in O:
        if o.name.startswith(tuple(TREES)) and 'Lite' in o.modifiers \
                and not dio.in_view([o.matrix_world @ Vector(c) for c in o.bound_box]):
            o.modifiers['Lite'].ratio = 0.15
bpy.context.view_layer.update()
bpy.ops.wm.save_as_mainfile(filepath=bpy.data.filepath, compress=True)
dg = bpy.context.evaluated_depsgraph_get()
print('DONE export', NAME, dio.export(NAME, seen_only=NAME in ('Campus', 'GotongRoyong', 'Kitchen', 'Practice'),
      cuts=((-15, '_West2'), (-5, '_West1'), (5, ''), (15, '_East1'), (99, '_East2')) if NAME == 'Menu' else ()))
