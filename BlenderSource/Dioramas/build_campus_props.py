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
yp = load('yard_props')
B, C, L, T = dio.box, dio.cyl, dio.lathe, dio.tube
dio.LOD = 'low'                 # seen across the plaza: lighter vehicles (see dio_kit.LOD)
for o in [o for o in bpy.data.objects if o.name.startswith(('FlagPole', 'FlagBall', 'FlagRope', 'Sway_Flag', 'FlagBase',
                                                             'BenchL', 'BenchR', 'Bike', 'Scooter', 'Deco_', 'Sway_Deco_'))]:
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

# ---------------------------------------------------------------- round the faculty (10 Nov 2026: it looked bare)
# All these are named Deco_*, so this file can be run again. Seen from across the lawn: the lighter models.
DECK = 0.8
for k, x in enumerate((-5.8, -2.9, 2.9, 5.8)):           # handrails up the entrance steps
    yp.handrail(f'Deco_Handrail{k}', (x, 13.62, 0.27), (x, 14.75, DECK), height=0.9, posts=3)
for k, x in enumerate((-7.0, 7.0)):                       # a lamp post each side of the steps
    L(f'Deco_LampPost{k}', [(0, 0), (0.12, 0), (0.12, 0.06), (0.05, 0.16), (0.04, 2.6), (0.07, 2.66), (0, 2.66)], '#3d4650',
      loc=(x, 13.1, 0.24), segs=14)
    dio.mark_standing(bpy.data.objects[f'Deco_LampPost{k}'])
    dio.ball(f'Deco_LampGlobe{k}', 0.17, (x, 13.1, 0.24 + 2.8), '#fff1c4', segs=14, mat='DIO_Glow')
for k, (x, rot) in enumerate(((-5.58, math.pi / 2), (5.58, math.pi / 2))):     # planters along the deck's sides
    dio.place_on_ground(yp.planter_box, f'Deco_Planter{k}', x, 16.2, rot=rot, sink=0.0, length=2.2, seed=k + 3)
for k, x in enumerate((-14.6, -7.85, 9.0, 13.0)):         # and along the podium's front, on the lawn (clear of the walkway)
    dio.place_on_ground(yp.planter_box, f'Deco_PodiumPlanter{k}', x, 17.55, sink=0.0, length=2.6, seed=k + 7, color='#d4cab8')
for k, c in enumerate(('#2f7fd6', '#f08a3d', '#a8764f')):                     # a recycling trio by the entrance
    dio.place_on_ground(yp.council_bin, f'Deco_RecycleBin{k}', 3.1 + k * 0.7, 17.35, rot=0.0, sink=0.0, color=c)
dio.place_on_ground(bench, 'Deco_BenchEntrance', -3.9, 17.3, footprint=((-0.8, -0.2), (0.8, 0.24)))
yp.bunting('Deco_Bunting', (-4.4, 15.28, 3.95), (4.4, 15.28, 3.95), sag=0.45, flags=14)
for k, x in enumerate((-3.3, 3.3)):                       # wall lamps beside the doors
    B(f'Deco_WallLampBack{k}', (0.16, 0.06, 0.3), (x, 18.92, 2.6), '#3d4650', bevel=0.01)
    dio.ball(f'Deco_WallLamp{k}', 0.1, (x, 18.84, 2.6), '#fff1c4', segs=10, mat='DIO_Glow')
# blinds half down in some windows (the window bays are the same as in build_campus.py)
import random as _random
_r = _random.Random(31)
for side in (-1, 1):
    xs = [side * (4.5 + i * 3.833) for i in range(4)]
    for i in range(3):
        cx = (xs[i] + xs[i + 1]) / 2
        for f in range(3):
            if _r.random() < 0.55:
                zc = 0.8 + f * 3.5 + 1.8
                drop = _r.uniform(0.5, 1.3)
                B(f'Deco_Blind{side}_{i}_{f}', (2.66, 0.02, drop), (cx, 19.428, zc + 0.93 - drop / 2), '#ece5d6', bevel=0)
# hedges along the podium's two sides, and a service road on the right with two parked cars (fills the empty band)
for side in (-1, 1):
    for k in range(7):
        dio.blob(f'Deco_SideHedge{side}_{k}', 0.62, (side * 19.0, 18.6 + k * 1.3, 0.6), '#4a8a46' if k % 2 else '#53954d', subdiv=2,
                 noise=0.15, seed=900 + k + (side > 0) * 10, scale=(1.0, 1.15, 0.85))
dio.mark_floor(B('Deco_SideRoad', (6.0, 40.0, 0.27), (33.0, 22.0, 0.135), '#5a6066', bevel=0.02))
for sx in (-1, 1):
    B(f'Deco_SideRoadKerb{sx}', (0.25, 40.0, 0.34), (33.0 + sx * 3.1, 22.0, 0.17), '#d8d2c4', bevel=0.03)
for k in range(8):
    B(f'Deco_SideRoadDash{k}', (0.14, 1.6, 0.01), (33.0, 4.5 + k * 4.8, 0.272), '#e9e6df', bevel=0)
dio.LOD = 'far'
dio.place_on_ground(dio.car, 'Deco_Car0', 34.4, 10.5, rot=math.pi / 2, color='#c8453b',
                    footprint=((1.2, 0.68), (1.2, -0.68), (-1.2, 0.68), (-1.2, -0.68)))
dio.place_on_ground(dio.car, 'Deco_Car1', 34.4, 17.0, rot=math.pi / 2, color='#2f62b8',
                    footprint=((1.2, 0.68), (1.2, -0.68), (-1.2, 0.68), (-1.2, -0.68)))
dio.LOD = 'low'
# trees and lamp posts in the band on the left, and two more trees on the right beyond the road
for k, (x, y, h, sd) in enumerate(((-25.0, 21.0, 9.0, 61), (-31.5, 13.0, 8.5, 62), (-30.0, 30.0, 10.5, 63),
                                   (26.5, 25.0, 9.5, 65), (40.0, 22.0, 9.5, 66))):
    dio.tree(f'Deco_Tree{k}', (x, y, 0.22), height=h, spread=3.6, seed=sd, leaf='#55a052' if k % 2 else '#4f9a52', leaf2='#438a47',
             clusters=6)

new = [o.name for o in bpy.data.objects if o.name.startswith(('Bench', 'Bike', 'Scooter', 'FlagPole', 'Sway_Flag', 'Deco_'))
       and not o.name.startswith(('Deco_Blind', 'Deco_SideHedge', 'Deco_Tree', 'Deco_Bunting'))]
print('clashes', dio.clash_report(new, ignore_prefix=('Grass', 'LawnSkin')))
