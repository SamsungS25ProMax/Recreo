"""Extra detail for Diorama_Menu (8 Nov 2026, the developer: more detail, no visible edges). The menu scene itself was
built step by step through the Blender MCP (no single script); this adds the later props on top and can be run again
(it removes its own Det_ objects first). Run with Diorama_Menu.blend open:
    exec(open(r"D:/Recreo/Recreo/BlenderSource/Dioramas/build_menu_details.py").read())"""
import bpy, math, random, sys, importlib.util
from mathutils import Vector

spec = importlib.util.spec_from_file_location("dio", r"D:/Recreo/Recreo/BlenderSource/Dioramas/dio_kit.py")
dio = importlib.util.module_from_spec(spec); sys.modules["dio"] = dio; spec.loader.exec_module(dio)
B, C = dio.box, dio.cyl
for o in [o for o in bpy.data.objects if o.name.startswith(('Det_', 'Sway_Det_'))]:
    bpy.data.objects.remove(o, do_unlink=True)

# the near pavement and its grooves reach below the bottom of the picture (no ground strip at the bottom edge)
for n in ['Pavement_Near'] + [o.name for o in bpy.data.objects if o.name.startswith('PavementGroove_X')]:
    o = bpy.data.objects.get(n)
    if o is None or getattr(o.data, 'get', None) is None:
        pass
    if o is not None and o.type == 'MESH' and not o.get('extended'):
        mw = o.matrix_world
        for v in o.data.vertices:
            if (mw @ v.co).y < -6.9:
                v.co.y -= 6.0 / max(o.scale.y, 1e-6)
        o['extended'] = True


def scooter(name, x, y, color, rot=0.0, z=0.2):
    parts = [B(name + '_Body', (1.1, 0.34, 0.32), (0, 0, 0.52), color, bevel=0.06),
             B(name + '_Seat', (0.62, 0.3, 0.1), (-0.2, 0, 0.74), '#2b2b2b', bevel=0.04),
             B(name + '_Shield', (0.18, 0.36, 0.55), (0.48, 0, 0.72), color, bevel=0.05, rot=(0, math.radians(-15), 0)),
             B(name + '_Bar', (0.06, 0.62, 0.05), (0.52, 0, 1.02), '#3a3a3a', bevel=0),
             B(name + '_Lamp', (0.06, 0.16, 0.1), (0.58, 0, 0.92), '#fff1c4', bevel=0.02),
             B(name + '_Box', (0.4, 0.36, 0.3), (-0.42, 0, 0.94), '#d0402f', bevel=0.04)]
    for k, wx in enumerate((-0.48, 0.55)):
        bpy.ops.mesh.primitive_torus_add(major_radius=0.22, minor_radius=0.07, major_segments=24, minor_segments=8,
                                         location=(wx, 0, 0.27), rotation=(math.pi / 2, 0, 0))
        w = bpy.context.active_object; w.name = name + f'_Wheel{k}'
        parts.append(dio.finish(w, '#262626', bevel=0))
    o = dio.join(parts, name)
    o.location = (x, y, z); o.rotation_euler = (0, 0, rot)
    return o


def car(name, x, y, color, rot=0.0, z=0.1):
    parts = [B(name + '_Body', (4.0, 1.7, 0.7), (0, 0, 0.62), color, bevel=0.12),
             B(name + '_Cabin', (2.2, 1.52, 0.6), (-0.2, 0, 1.24), '#9fbfd0', bevel=0.1),
             B(name + '_Roof', (2.0, 1.56, 0.08), (-0.2, 0, 1.56), color, bevel=0.03),
             B(name + '_LightL', (0.06, 0.3, 0.14), (2.0, 0.55, 0.72), '#fff1c4', bevel=0.02),
             B(name + '_LightR', (0.06, 0.3, 0.14), (2.0, -0.55, 0.72), '#fff1c4', bevel=0.02),
             B(name + '_Bumper', (0.12, 1.6, 0.16), (2.02, 0, 0.42), '#c9ced2', bevel=0.03),
             B(name + '_BumperB', (0.12, 1.6, 0.16), (-2.02, 0, 0.42), '#c9ced2', bevel=0.03)]
    for k, (wx, wy) in enumerate([(1.3, 0.8), (1.3, -0.8), (-1.3, 0.8), (-1.3, -0.8)]):
        parts.append(C(name + f'_Wheel{k}', 0.32, 0.24, (wx, wy, 0.32), '#262626', verts=24, rot=(math.pi / 2, 0, 0), bevel=0.02))
    o = dio.join(parts, name)
    o.location = (x, y, z); o.rotation_euler = (0, 0, rot)
    return o


def stool(name, x, y, z=0.2):
    C(name, 0.17, 0.04, (x, y, z + 0.45), '#d0402f', verts=24, bevel=0.01)
    C(name + 'Body', 0.12, 0.41, (x, y, z + 0.215), '#d0402f', verts=24, r2=0.15, bevel=0)


# a kopitiam corner on the far pavement: round marble tables and red plastic stools
for t, tx in enumerate((-10.4, -8.2)):
    C(f'Det_Table{t}', 0.45, 0.04, (tx, 5.6, 0.95), '#f4f1ea', verts=32, bevel=0.01)
    C(f'Det_TableLeg{t}', 0.04, 0.73, (tx, 5.6, 0.565), '#3a4148', verts=12, bevel=0)
    C(f'Det_TableFoot{t}', 0.2, 0.03, (tx, 5.6, 0.215), '#3a4148', verts=20, bevel=0)
    for s, a in enumerate((0.3, 2.4, 4.4)):
        stool(f'Det_Stool{t}_{s}', tx + math.cos(a) * 0.75, 5.6 + math.sin(a) * 0.6)
    C(f'Det_Cup{t}', 0.05, 0.1, (tx + 0.1, 5.55, 1.02), '#f7f4ec', verts=14, bevel=0.005)
    C(f'Det_Glass{t}', 0.045, 0.14, (tx - 0.15, 5.65, 1.04), '#d9a35b', verts=14, bevel=0)

# striped canvas awnings over every shopfront, sloping towards the street
pal = [('#d0402f', '#f4f1ea'), ('#2f8a57', '#f4f1ea'), ('#2f62b8', '#f4f1ea'), ('#e8c35a', '#f4f1ea')]
for k in range(-2, 9):
    cx = -13.8 + 4.6 * k
    c1, c2 = pal[(k + 2) % len(pal)]
    stripes = []
    for j in range(6):
        stripes.append(B(f'Det_Awning{k}_{j}', (0.62, 1.5, 0.04), (cx - 1.6 + j * 0.64, 6.35, 3.52), c1 if j % 2 else c2,
                         bevel=0, smooth=False, rot=(math.radians(-22), 0, 0)))
    dio.join(stripes, f'Det_Awning{k}')
    B(f'Det_AwningRail{k}', (3.9, 0.05, 0.05), (cx, 5.65, 3.24), '#3a4148', bevel=0)

# scooters parked along the far kerb, two cars on the far side of the road
for k, (x, c) in enumerate([(-18.6, '#2f62b8'), (-17.5, '#c8453b'), (-16.4, '#f4f1ea'), (14.6, '#2f8a57'), (15.7, '#e8c35a'), (16.8, '#3a4148')]):
    scooter(f'Det_Scooter{k}', x, 4.7, c, rot=math.radians(90 + (k % 3 - 1) * 6))
car('Det_CarL', -21.5, 2.7, '#c8453b')
car('Det_CarR', 21.0, 2.6, '#f4f1ea', rot=math.pi)

# planter boxes on the near pavement with clipped shrubs
for k, x in enumerate((-16.0, 17.5)):
    B(f'Det_Planter{k}', (2.4, 0.9, 0.55), (x, -6.6, 0.475), '#cfc6b4', bevel=0.04)
    B(f'Det_PlanterSoil{k}', (2.2, 0.7, 0.04), (x, -6.6, 0.76), '#7a5a3f', bevel=0)
    for j in range(4):
        dio.blob(f'Det_PlanterShrub{k}_{j}', 0.42, (x - 0.8 + j * 0.53, -6.6, 1.05), '#4f9a52' if j % 2 else '#5aa848',
                 subdiv=2, noise=0.16, seed=700 + k * 4 + j, scale=(1.1, 0.9, 0.9))
print('details', dio.triangles())
