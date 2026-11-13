"""Extra detail for Diorama_Menu (8 Nov 2026, the developer: more detail, no visible edges). The menu scene itself was
built step by step through the Blender MCP (no single script); this adds the later props on top and can be run again
(it removes its own Det_ objects, and the first, simple Bicycle, first). Run with Diorama_Menu.blend open:
    exec(open(r"D:/Recreo/Recreo/BlenderSource/Dioramas/build_menu_details.py").read())

Version 2 (8 Nov 2026, Iteration 27; v1 archived in Archive/Dioramas_v1/): the developer found the scooters and the
bicycle "terrible" and clipping. The box scooters had sunk 0.3 m into the pavement and stood in the street trees'
trunks, the cars 0.5 m into the road. Now the vehicles are dio_kit's real-part models (scooter, car, bicycle),
placed with dio.place_on_ground() and checked with dio.clash_report(); the kopitiam's stools and marble tables come
from kitchen_props."""
import bpy, math, random, sys, importlib.util
from mathutils import Vector


def load(n):
    spec = importlib.util.spec_from_file_location('dio' if n == 'dio_kit' else n,
                                                  rf"D:/Recreo/Recreo/BlenderSource/Dioramas/{n}.py")
    m = importlib.util.module_from_spec(spec); sys.modules[spec.name] = m; spec.loader.exec_module(m)
    return m


dio = load('dio_kit')
kp = load('kitchen_props')
B, C, L = dio.box, dio.cyl, dio.lathe
dio.LOD = 'low'                 # seen across the street: lighter vehicles (see dio_kit.LOD)
for o in [o for o in bpy.data.objects if o.name.startswith(('Det_', 'Sway_Det_')) or o.name == 'Bicycle']:
    bpy.data.objects.remove(o, do_unlink=True)

# the near pavement and its grooves reach below the bottom of the picture (no ground strip at the bottom edge)
for n in ['Pavement_Near'] + [o.name for o in bpy.data.objects if o.name.startswith('PavementGroove_X')]:
    o = bpy.data.objects.get(n)
    if o is not None and o.type == 'MESH' and not o.get('extended'):
        mw = o.matrix_world
        for v in o.data.vertices:
            if (mw @ v.co).y < -6.9:
                v.co.y -= 6.0 / max(o.scale.y, 1e-6)
        o['extended'] = True

PAVE = 0.22                  # the far pavement's top


def kopitiam_table(name, x, y, z=PAVE):
    """A round marble-topped kopitiam table on a cast-iron pedestal."""
    p = [L(name + '_Top', [(0, 0.72), (0.4, 0.72), (0.41, 0.73), (0.41, 0.75), (0.4, 0.76), (0, 0.76)], '#f4f1ea', segs=48)]
    p.append(L(name + '_Pedestal', [(0, 0), (0.24, 0), (0.24, 0.02), (0.06, 0.06), (0.035, 0.1), (0.03, 0.68), (0.07, 0.7),
                                    (0.07, 0.72), (0, 0.72)], '#2f3438', segs=32))
    return dio.assemble(p, name, (x, y, z))


# a kopitiam corner on the far pavement: marble tables, red plastic stools, kopi and teh
for t, tx in enumerate((-10.4, -8.2)):
    kopitiam_table(f'Det_Table{t}', tx, 5.6)
    for s, a in enumerate((0.3, 2.4, 4.4)):
        kp.stool(f'Det_Stool{t}_{s}', (tx + math.cos(a) * 0.75, 5.6 + math.sin(a) * 0.6, PAVE), rot=a)
    kp.mug(f'Det_Cup{t}', (tx + 0.12, 5.52, PAVE + 0.76), color='#f7f4ec', tea='#6b4226')
    kp.glass(f'Det_Glass{t}', (tx - 0.15, 5.66, PAVE + 0.76), drink='#c98d5b')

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

# scooters angle-parked on the far pavement (clear of the drain covers along the kerb, y 4.1-4.6), between the
# street trees and the kopitiam; cars on the road
wheels = ((-0.58, 0), (0.64, 0))
for k, (x, c) in enumerate([(-14.3, '#2f62b8'), (-13.3, '#c8453b'), (-12.3, '#f4f1ea'),
                            (12.0, '#2f8a57'), (13.0, '#e8c35a'), (14.0, '#3a4148')]):
    dio.place_on_ground(dio.scooter, f'Det_Scooter{k}', x, 5.45, rot=math.radians(-125 + (k % 3 - 1) * 5), footprint=wheels,
                        color=c)
car_wheels = ((1.2, 0.68), (1.2, -0.68), (-1.2, 0.68), (-1.2, -0.68))
dio.place_on_ground(dio.car, 'Det_CarL', -21.5, 2.75, rot=0.0, footprint=car_wheels, color='#c8453b')
dio.place_on_ground(dio.car, 'Det_CarR', 21.0, 2.65, rot=math.pi, footprint=car_wheels, color='#f4f1ea')
# a bicycle on the near pavement (where the first, simple one stood)
dio.place_on_ground(dio.bicycle, 'Det_Bicycle', 4.8, -3.0, rot=math.radians(8), footprint=((-0.52, 0), (0.53, 0)),
                    color='#c8453b')

# planter boxes on the near pavement with clipped shrubs
for k, x in enumerate((-16.0, 17.5)):
    B(f'Det_Planter{k}', (2.4, 0.9, 0.55), (x, -6.6, 0.475), '#cfc6b4', bevel=0.04)
    B(f'Det_PlanterSoil{k}', (2.2, 0.7, 0.04), (x, -6.6, 0.76), '#7a5a3f', bevel=0)
    for j in range(4):
        dio.blob(f'Det_PlanterShrub{k}_{j}', 0.42, (x - 0.8 + j * 0.53, -6.6, 1.05), '#4f9a52' if j % 2 else '#5aa848',
                 subdiv=2, noise=0.16, seed=700 + k * 4 + j, scale=(1.1, 0.9, 0.9))

new = [o.name for o in bpy.data.objects if o.name.startswith(('Det_Scooter', 'Det_Car', 'Det_Bicycle', 'Det_Table', 'Det_Stool'))]
print('clashes', dio.clash_report(new, ignore_prefix=('Det_Cup', 'Det_Glass')))
print('details', dio.triangles())
