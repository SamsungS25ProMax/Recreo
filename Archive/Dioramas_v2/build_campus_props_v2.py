"""Props for Diorama_Campus (Level 1, D66), 8 Nov 2026, Iteration 27. The developer: the motorcycles and bicycles
"look terrible" and clip; the flags should be Melaka, Malaysia and Sabah. build_campus.py runs this at its end; it can
also be run on its own on the open Diorama_Campus.blend (it removes its own objects first):
    exec(open(r"D:/Recreo/Recreo/BlenderSource/Dioramas/build_campus_props.py").read())
The first versions (box scooters and bicycles sunk 0.3 m into the plaza, benches sunk 0.48 m, a bike rack bar
floating in the air, two-colour flags) are archived in Archive/Dioramas_v1/build_campus_v1.py."""
import bpy, math, sys, importlib.util
from mathutils import Vector


def load(n):
    spec = importlib.util.spec_from_file_location('dio' if n == 'dio_kit' else n,
                                                  rf"D:/Recreo/Recreo/BlenderSource/Dioramas/{n}.py")
    m = importlib.util.module_from_spec(spec); sys.modules[spec.name] = m; spec.loader.exec_module(m)
    return m


dio = load('dio_kit')
B, C, L, T = dio.box, dio.cyl, dio.lathe, dio.tube
dio.LOD = 'low'                 # seen across the plaza: lighter vehicles (see dio_kit.LOD)
for o in [o for o in bpy.data.objects if o.name.startswith(('FlagPole', 'FlagBall', 'FlagRope', 'Sway_Flag', 'FlagBase',
                                                             'BenchL', 'BenchR', 'Bike', 'Scooter'))]:
    bpy.data.objects.remove(o, do_unlink=True)

# ---------------------------------------------------------------- three flags: Melaka, Malaysia (centre, highest), Sabah
B('FlagBase', (6.4, 1.2, 0.3), (10.6, 6.6, 0.15), '#cfc6b4', bevel=0.04)
B('FlagBaseTop', (6.2, 1.0, 0.04), (10.6, 6.6, 0.32), '#bdb3a0', bevel=0.01)
for k, (x, kind, height) in enumerate(((8.3, 'melaka', 8.2), (10.6, 'malaysia', 8.9), (12.9, 'sabah', 8.2))):
    z0 = 0.34
    L(f'FlagPoleBase{k}', [(0, 0), (0.14, 0), (0.14, 0.05), (0.09, 0.12), (0.07, 0.3), (0, 0.3)], '#c4ccd1', loc=(x, 6.6, z0), segs=24)
    L(f'FlagPole{k}', [(0, 0), (0.065, 0), (0.05, height), (0, height)], '#e3e6e9', loc=(x, 6.6, z0), segs=20)
    dio.ball(f'FlagBall{k}', 0.1, (x, 6.6, z0 + height + 0.08), '#e8c35a', segs=20)
    top = z0 + height - 0.2
    T(f'FlagRope{k}', [(x + 0.058, 6.62, top + 0.12), (x + 0.058, 6.62, z0 + 1.2)], 0.006, '#f4f1ea')
    f = dio.flag(f'Sway_Flag{k}', kind, h=0.9)
    f.location = (x + 0.06, 6.6, top)

# ---------------------------------------------------------------- park benches: wooden slats on cast-iron ends
def bench(name, loc, rot=0.0):
    p = []
    for j in range(4):                      # seat slats
        p.append(dio.hull(name + f'_Seat{j}', (-0.95, 0.95, 0.045), (-0.95, 0.95, 0.045), 0.44, 0.475, '#b8834f',
                          yc=-0.17 + j * 0.105, bevel=0.01, segments=2))
    for j in range(3):                      # back slats, leaning back
        s = dio.hull(name + f'_Back{j}', (-0.95, 0.95, 0.018), (-0.95, 0.95, 0.018), -0.045, 0.045, '#b8834f', bevel=0.01,
                     segments=2)
        s.rotation_euler = (math.radians(-15), 0, 0)
        s.location = (0, 0.24 + j * 0.03, 0.62 + j * 0.11)
        p.append(s)
    for sx in (-0.8, 0.8):                  # the cast-iron ends: legs, seat rail, back post, arm
        p.append(T(name + f'_Front{sx}', [(sx, -0.2, 0.0), (sx, -0.19, 0.44)], 0.022, '#2f3438'))
        p.append(T(name + f'_Rear{sx}', [(sx, 0.24, 0.0), (sx, 0.2, 0.44), (sx, 0.26, 0.62), (sx, 0.33, 0.9)], 0.022,
                   '#2f3438', smooth=True))
        p.append(T(name + f'_Rail{sx}', [(sx, -0.22, 0.43), (sx, 0.22, 0.43)], 0.02, '#2f3438'))
        p.append(T(name + f'_Arm{sx}', [(sx, -0.19, 0.44), (sx, -0.16, 0.66), (sx, 0.24, 0.68)], 0.018, '#2f3438', smooth=True))
        for fy in (-0.2, 0.24):
            p.append(C(name + f'_Foot{sx}{fy}', 0.035, 0.02, (sx, fy, 0.01), '#2f3438', verts=12, bevel=0))
    return dio.assemble(p, name, loc, rot)


dio.place_on_ground(bench, 'BenchL', -14.0, 0.2, footprint=((-0.8, -0.2), (0.8, 0.24)))
dio.place_on_ground(bench, 'BenchR', 18.5, 0.0, footprint=((-0.8, -0.2), (0.8, 0.24)))   # clear of the bollards at x 17 and 20

# ---------------------------------------------------------------- a bicycle rack (steel hoops) with three bicycles
for k, x in enumerate((12.9, 13.9, 14.9, 15.9)):
    dio.place_on_ground(dio.bike_hoop, f'BikeHoop{k}', x, -0.3, rot=math.pi / 2, sink=0.0)
for k, (x, c) in enumerate(((13.4, '#c8453b'), (14.4, '#2f62b8'), (15.4, '#e8c35a'))):
    dio.place_on_ground(dio.bicycle, f'Bike{k}', x, -0.3, rot=math.pi / 2, footprint=((-0.52, 0), (0.53, 0)), color=c,
                        basket=k != 1)

# ---------------------------------------------------------------- scooters angle-parked on the plaza (left)
for k, (x, c) in enumerate(((-17.0, '#2f62b8'), (-16.0, '#c8453b'), (-15.0, '#f4f1ea'), (-14.0, '#2f8a57'))):
    dio.place_on_ground(dio.scooter, f'Scooter{k}', x, -1.6, rot=math.radians(-120), footprint=((-0.58, 0), (0.64, 0)),
                        color=c)

new = [o.name for o in bpy.data.objects if o.name.startswith(('Bench', 'Bike', 'Scooter', 'FlagPole', 'Sway_Flag'))]
print('clashes', dio.clash_report(new, ignore_prefix=('Grass', 'LawnSkin')))
