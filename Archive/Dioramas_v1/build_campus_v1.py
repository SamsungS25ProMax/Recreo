"""Builds Diorama_Campus (Level 1, D66): a generic Malaysian university faculty (no real university).
Run inside Blender through the Blender MCP:  exec(open(r"D:/Recreo/Recreo/BlenderSource/Dioramas/build_campus.py").read())
Layout (camera as the menu diorama): the near brick plaza (y -10..1) is where the bins stand, the lawn in the middle
stays calm for the items, the faculty with its tiered limas roof sits at the back, a covered walkway on the left,
trees, flags and bicycles at the sides, hills and other blocks far behind."""
import bpy, bmesh, math, random, sys, importlib.util
from mathutils import Vector

spec = importlib.util.spec_from_file_location("dio", r"D:/Recreo/Recreo/BlenderSource/Dioramas/dio_kit.py")
dio = importlib.util.module_from_spec(spec); sys.modules["dio"] = dio; spec.loader.exec_module(dio)
B, C = dio.box, dio.cyl
rnd = random.Random(7)

# start from an empty scene (read_homefile would drop the MCP's context)
for o in list(bpy.data.objects):
    bpy.data.objects.remove(o, do_unlink=True)
for coll in (bpy.data.meshes, bpy.data.materials, bpy.data.cameras, bpy.data.lights):
    for d in list(coll):
        if d.users == 0:
            coll.remove(d)
for c in list(bpy.data.collections):
    bpy.data.collections.remove(c)
bpy.context.scene.unit_settings.system = 'METRIC'
bpy.context.scene.render.resolution_x, bpy.context.scene.render.resolution_y = 1920, 1080


def prism(name, w, length, h, loc, color, mat='DIO_Solid', bevel=0.03):
    """A gable roof: a triangle (width w, height h) in x-z, run along y for length."""
    me = bpy.data.meshes.new(name)
    bm = bmesh.new()
    tri = [(-w / 2, 0), (w / 2, 0), (0, h)]
    a = [bm.verts.new((x, -length / 2, z)) for x, z in tri]
    b = [bm.verts.new((x, length / 2, z)) for x, z in tri]
    bm.faces.new(a[::-1]); bm.faces.new(b)
    for i in range(3):
        j = (i + 1) % 3
        bm.faces.new([a[i], a[j], b[j], b[i]])
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bm.to_mesh(me); bm.free()
    o = bpy.data.objects.new(name, me)
    bpy.context.scene.collection.objects.link(o)
    o.location = loc
    return dio.finish(o, color, mat=mat, bevel=bevel, segments=2, smooth=False)


def bike(name, x, y, color, rot=0.0, z=0.2):
    parts = [B(name + '_Down', (0.85, 0.05, 0.05), (0, 0, 0.55), color, bevel=0, rot=(0, math.radians(-25), 0)),
             B(name + '_Top', (0.75, 0.05, 0.05), (0.05, 0, 0.78), color, bevel=0),
             B(name + '_Seat', (0.08, 0.05, 0.5), (-0.33, 0, 0.6), color, bevel=0, rot=(0, math.radians(15), 0)),
             B(name + '_Saddle', (0.26, 0.12, 0.06), (-0.4, 0, 0.88), '#2b2b2b', bevel=0.02),
             B(name + '_Bar', (0.05, 0.5, 0.05), (0.42, 0, 0.92), '#3a3a3a', bevel=0),
             B(name + '_Fork', (0.05, 0.05, 0.6), (0.48, 0, 0.62), color, bevel=0, rot=(0, math.radians(-12), 0))]
    for k, wx in enumerate((-0.52, 0.55)):
        bpy.ops.mesh.primitive_torus_add(major_radius=0.33, minor_radius=0.035, major_segments=24, minor_segments=8,
                                         location=(wx, 0, 0.36), rotation=(math.pi / 2, 0, 0))
        w = bpy.context.active_object; w.name = name + f'_Wheel{k}'
        parts.append(dio.finish(w, '#262626', bevel=0))
    o = dio.join(parts, name)
    o.location = (x, y, z)
    o.rotation_euler = (0, 0, rot)
    return o


def shift_since(before, dy):
    for o in bpy.data.objects:
        if o.name not in before:
            o.location.y += dy


def bench(name, x, y, rot=0.0, z=0.205):
    parts = [B(name + '_Seat', (2.0, 0.5, 0.08), (0, 0, 0.48), '#a8774f', bevel=0.02),
             B(name + '_Back', (2.0, 0.07, 0.4), (0, 0.24, 0.82), '#a8774f', bevel=0.02)]
    for sx in (-0.85, 0.85):
        parts.append(B(name + f'_Leg{sx}', (0.08, 0.5, 0.48), (sx, 0, 0.24), '#3d4650', bevel=0.01))
    o = dio.join(parts, name)
    o.location = (x, y, z)
    o.rotation_euler = (0, 0, rot)
    return o


# ---------------------------------------------------------------- ground
B('FarGround', (220, 160, 0.2), (0, 70, -0.1), '#86b866', bevel=0)
tiles = []
cols = ['#c99a7c', '#bb8c6f', '#d3aa8c']   # soft brick, not orange
trnd = random.Random(3)
for ix in range(-28, 32):
    for iy in range(-13, 1):
        x, y = ix * 0.8, iy * 0.8 + 0.6
        tiles.append(B(f'Tile_{ix}_{iy}', (0.76, 0.76, 0.2), (x, y, 0.1), trnd.choice(cols), bevel=0.025,
                       segments=1, smooth=False))
dio.join(tiles, 'Plaza')
B('PlazaBorder', (48, 0.4, 0.26), (0, 1.25, 0.13), '#cfc6b4', bevel=0.03)
B('Lawn', (60, 16.0, 0.24), (0, 9.4, 0.12), '#7db457', bevel=0.05)
B('Path', (3.8, 11.2, 0.27), (0, 6.9, 0.135), '#d9cfbe', bevel=0.03)
for k in range(5):  # stepping stones off the path, towards the walkway
    B(f'Stone{k}', (0.9, 0.6, 0.27), (-3.2 - k * 1.5, 2.6 + (k % 2) * 0.4, 0.135), '#d2c8b6', bevel=0.08)

# ---------------------------------------------------------------- faculty building (built at y 9, moved back by 10)
before = set(bpy.data.objects.keys())
B('Podium', (36, 10, 0.8), (0, 13, 0.4), '#c7bfb0', bevel=0.04)
B('Block', (32, 8, 11), (0, 13.5, 6.3), '#efe9dd', bevel=0.06)
B('BlockParapet', (32.5, 8.5, 0.35), (0, 13.5, 11.95), '#cfc5b4', bevel=0.04)
for z in (4.3, 7.8):
    B(f'FloorBand{z}', (32.8, 0.5, 0.32), (0, 9.4, z), '#c9bfae', bevel=0.03)
for side in (-1, 1):
    xs = [side * (4.5 + i * 3.833) for i in range(4)]
    for i, x in enumerate(xs[1:]):
        B(f'Col{side}_{i}', (0.6, 0.6, 11.0), (x, 9.3, 6.3), '#ddd4c4', bevel=0.04)
    for i in range(3):
        cx = (xs[i] + xs[i + 1]) / 2
        for f in range(3):
            zc = 0.8 + f * 3.5 + 1.8
            glow = (f == 0 and rnd.random() < 0.6) or rnd.random() < 0.18
            B(f'WinFrame{side}_{i}_{f}', (2.95, 0.1, 2.15), (cx, 9.47, zc), '#4a5560', bevel=0.02)
            B(f'Win{side}_{i}_{f}', (2.7, 0.1, 1.9), (cx, 9.49, zc), '#ffe1a6' if glow else rnd.choice(['#6f93a8', '#7aa0b5']),
              mat='DIO_Glow' if glow else 'DIO_Solid', bevel=0)
            B(f'Mullion{side}_{i}_{f}', (0.06, 0.1, 1.86), (cx, 9.53, zc), '#4a5560', bevel=0)
            B(f'Fin{side}_{i}_{f}', (3.3, 0.8, 0.1), (cx, 9.2, zc + 1.3), '#d8cfbf', bevel=0.02)
            B(f'Sill{side}_{i}_{f}', (3.0, 0.25, 0.1), (cx, 9.55, zc - 1.0), '#cfc6b6', bevel=0.02)
            if f > 0 and (i + f) % 2 == 0:  # AC units on some bays
                B(f'AC{side}_{i}_{f}', (0.8, 0.4, 0.55), (cx + 1.0, 9.25, zc - 1.25), '#e9eef0', bevel=0.04)
# tower with the tiered limas roof
B('Tower', (9, 8.4, 13.6), (0, 13.2, 7.6), '#e6d6bb', bevel=0.06)
B('TowerBandL', (0.7, 0.4, 13.5), (-4.3, 8.95, 7.55), '#cdb998', bevel=0.03)
B('TowerBandR', (0.7, 0.4, 13.5), (4.3, 8.95, 7.55), '#cdb998', bevel=0.03)
for f in (1, 2):
    for x in (-2.6, 0, 2.6):
        zc = 0.8 + f * 3.5 + 1.6
        B(f'TWinFrame{f}_{x}', (1.85, 0.1, 2.65), (x, 8.97, zc), '#4a5560', bevel=0.02)
        B(f'TWin{f}_{x}', (1.6, 0.1, 2.4), (x, 8.99, zc), '#7aa0b5', bevel=0)
        B(f'TFin{f}_{x}', (2.1, 0.6, 0.1), (x, 8.75, zc + 1.5), '#d8c7a6', bevel=0.02)
B('Sign', (7.0, 0.2, 1.5), (0, 8.9, 12.3), '#2e5e4e', bevel=0.05)
B('SignStrip', (5.4, 0.22, 0.36), (0, 8.88, 12.45), '#efe0b0', bevel=0.02)
B('SignCrest', (0.9, 0.26, 0.9), (-2.9, 8.85, 12.3), '#e8c35a', bevel=0.08, rot=(0, math.radians(45), 0))
B('TowerCap', (9.6, 9.1, 0.4), (0, 13.25, 14.6), '#cdb998', bevel=0.04)
C('LimasLower', 7.2, 2.0, (0, 13.25, 15.8), '#b4563c', verts=4, r2=3.4, bevel=0.03, rot=(0, 0, math.radians(45)), smooth=False)
B('LimasNeck', (4.4, 4.4, 0.9), (0, 13.25, 17.25), '#e6d6bb', bevel=0.03)
C('LimasUpper', 3.9, 2.0, (0, 13.25, 18.7), '#a84e36', verts=4, r2=0.15, bevel=0.02, rot=(0, 0, math.radians(45)), smooth=False)
C('Finial', 0.08, 1.0, (0, 13.25, 20.1), '#e8c35a', verts=8, bevel=0)
B('Tank', (2.2, 2.2, 1.6), (11.0, 15.5, 12.9), '#9fb0bd', bevel=0.08)
B('RoofAC1', (1.2, 0.8, 0.7), (-10.5, 12.2, 12.45), '#dfe5e8', bevel=0.05)
B('RoofAC2', (1.2, 0.8, 0.7), (-8.6, 12.2, 12.45), '#dfe5e8', bevel=0.05)
# entrance: stair, portico with a gable, glass doors
B('EntranceDeck', (12, 3.5, 0.8), (0, 6.25, 0.4), '#d0c7b7', bevel=0.04)
B('Step1', (12, 0.5, 0.53), (0, 4.25, 0.265), '#d8cfbf', bevel=0.03)
B('Step2', (12, 0.5, 0.27), (0, 3.75, 0.135), '#e0d8c9', bevel=0.03)
B('Doors', (5.2, 0.1, 2.6), (0, 8.98, 2.1), '#ffe8b8', mat='DIO_Glow', bevel=0)
B('DoorFrame', (5.6, 0.12, 2.9), (0, 9.0, 2.25), '#4a5560', bevel=0.02)
for x in (-4.4, -2.0, 2.0, 4.4):
    C(f'PorticoCol{x}', 0.26, 3.3, (x, 5.4, 2.45), '#f2ece2', verts=20, bevel=0.02)
    C(f'PorticoBase{x}', 0.36, 0.3, (x, 5.4, 0.95), '#cdb998', verts=20, bevel=0.02)
B('PorticoSlab', (10.2, 3.9, 0.35), (0, 7.0, 4.25), '#e6d6bb', bevel=0.04)
prism('PorticoRoof', 11.0, 4.2, 2.0, (0, 6.95, 4.42), '#b4563c')
prism('PorticoGable', 9.2, 0.2, 1.55, (0, 4.75, 4.45), '#efe9dd', bevel=0.02)
C('GableVent', 0.38, 0.2, (0, 4.6, 5.15), '#cdb998', verts=16, rot=(math.pi / 2, 0, 0), bevel=0.02)

shift_since(before, 10.0)

# ---------------------------------------------------------------- covered walkway (left)
B('WalkFloor', (3.0, 20.5, 0.18), (-11.0, 7.25, 0.09), '#cfc8bb', bevel=0.03)
for k in range(10):
    y = -2.6 + k * 2.25
    for x in (-12.2, -9.8):
        C(f'WalkPost{k}_{x}', 0.11, 2.8, (x, y, 1.4), '#dcd3c3', verts=12, bevel=0)
B('WalkBeamL', (0.18, 20.5, 0.2), (-12.2, 7.25, 2.85), '#dcd3c3', bevel=0.02)
B('WalkBeamR', (0.18, 20.5, 0.2), (-9.8, 7.25, 2.85), '#dcd3c3', bevel=0.02)
prism('WalkRoof', 3.6, 20.9, 0.85, (-11.0, 7.25, 2.95), '#3f6f86')

# ---------------------------------------------------------------- plants (those by the faculty move back with it)
before = set(bpy.data.objects.keys())
for k, x in enumerate([-15, -13.2, -11.4, -7.6, -6.0, 6.0, 7.6, 11.4, 13.2, 15]):
    dio.blob(f'Shrub{k}', 0.75, (x, 8.6, 1.2), '#4f8f4a' if k % 2 else '#5b9d52', subdiv=2, noise=0.18, seed=k,
             scale=(1.3, 0.8, 0.8))
    for j in range(3):
        dio.blob(f'Flower{k}_{j}', 0.13, (x + (j - 1) * 0.45, 8.15, 1.65 + (j % 2) * 0.15),
                 ['#e0729a', '#f2d36b', '#f08a5d'][(k + j) % 3], subdiv=1, noise=0.05, mat='DIO_Solid', seed=k * 3 + j)
shift_since(before, 10.0)
for k, x in enumerate([]):
    dio.blob(f'Hedge{k}', 0.6, (x, 1.9, 0.55), '#4a8a46', subdiv=2, noise=0.15, seed=40 + k, scale=(1.2, 0.8, 0.7))
# lawn detail: soft patches of lighter and darker grass, two round flower beds, a hedge along the plaza
dio.lawn_skin('LawnSkin', (60, 16), (0, 9.4), 0.24, ['#6fa64c', '#7db457', '#8cc263'], seed=11)
dio.grass('Grass', [(-29.5, 1.7, 29.5, 17.2)], 4200, 0.242, seed=5,
          exclude=[(-2.2, 1.2, 2.2, 12.7), (-8.0, 4.6, -4.0, 8.4), (4.0, 6.7, 8.0, 10.5), (8.2, 5.9, 13.0, 7.3),
                   (13.5, 9.4, 17.6, 13.2), (2.4, 2.8, 6.1, 4.0), (-12.6, -3.0, -9.4, 17.6), (-6.5, 13.4, 6.5, 18.5),
                   (-15.6, 9.2, -13.4, 10.0)])
for k, (bx, by) in enumerate([(-6.0, 6.5), (6.0, 8.6)]):
    C(f'BedRim{k}', 1.75, 0.35, (bx, by, 0.3), '#d4cab8', verts=32, bevel=0.04)
    C(f'BedSoil{k}', 1.55, 0.36, (bx, by, 0.33), '#7a5a3f', verts=32, bevel=0)
    for j in range(14):
        a = j / 14 * math.tau
        r = 1.15 if j % 2 else 0.7
        dio.blob(f'BedFlower{k}_{j}', 0.2, (bx + math.cos(a) * r, by + math.sin(a) * r, 0.62),
                 ['#e0729a', '#f2d36b', '#f08a5d', '#f4f1ea'][(j + k) % 4], subdiv=1, noise=0.08, mat='DIO_Solid', seed=200 + j)
    dio.blob(f'Sway_BedBush{k}', 0.6, (bx, by, 1.05), '#4f9a52', subdiv=2, noise=0.18, seed=300 + k, scale=(1, 1, 1.2))
for k in range(16):
    x = -9.2 + k * 0.9 if k < 8 else 2.6 + (k - 8) * 0.9
    if k >= 8:
        x = 2.6 + (k - 8) * 0.95
    dio.blob(f'FrontHedge{k}', 0.5, (x, 1.95, 0.5), '#4a8a46' if k % 2 else '#53954d', subdiv=2, noise=0.15, seed=500 + k,
             scale=(1.1, 0.8, 0.75))
dio.tree('TreeL1', (-18.0, 1.5, 0), height=8.5, spread=3.8, seed=3)
before = set(bpy.data.objects.keys())
dio.tree('TreeL2', (-16.5, 11.5, 0.8), height=9.0, spread=3.6, seed=5)
dio.tree('TreeR1', (19.0, 2.5, 0), height=8.0, spread=3.8, seed=8, leaf='#5aa055', leaf2='#478c48')
dio.tree('TreeR2', (17.5, 12.0, 0.8), height=9.5, spread=3.4, seed=11)
for k, x in enumerate([-22, -9, 7, 21]):  # behind the faculty, peeking over the roof
    dio.tree(f'TreeBack{k}', (x, 23 + (k % 2) * 3, 0), height=13, spread=4.2, seed=20 + k, leaf='#5b9a58', leaf2='#4b8a4c',
             clusters=8)
dio.palm('PalmL', (-6.6, 7.2, 0.8), height=7.0, seed=2)
dio.palm('PalmR', (6.6, 7.2, 0.8), height=7.4, seed=4)
shift_since(before, 10.0)

# ---------------------------------------------------------------- props
for k, (x, c1, c2) in enumerate([(9.0, '#2f62b8', '#f2c94c'), (10.6, '#c8453b', '#f4f1ea'), (12.2, '#2f8a57', '#f4f1ea')]):
    C(f'FlagPole{k}', 0.06, 8.5, (x, 6.6, 4.25), '#e3e6e9', verts=10, bevel=0)
    C(f'FlagBall{k}', 0.1, 0.12, (x, 6.6, 8.55), '#e8c35a', verts=10, bevel=0)
    top = B(f'Flag{k}_Top', (1.4, 0.04, 0.55), (x + 0.72, 6.6, 8.0), c1, bevel=0, smooth=False)
    bot = B(f'Flag{k}_Bot', (1.4, 0.04, 0.55), (x + 0.72, 6.6, 7.45), c2, bevel=0, smooth=False)
    flag = dio.join([top, bot], f'Sway_Flag{k}')
    dio.set_origin(flag, Vector((x, 6.6, 7.7)))
B('FlagBase', (4.6, 1.2, 0.3), (10.6, 6.6, 0.15), '#cfc6b4', bevel=0.04)
dio.lamp('LampL', -6.5, 0.7, height=4.8, arm=0.9, facing=-1)
dio.lamp('LampR', 8.0, 0.7, height=4.8, arm=0.9, facing=-1)
bench('BenchL', -14.0, 0.2)
bench('BenchR', 19.0, 0.4)
B('BikeRack', (3.6, 0.1, 0.08), (14.6, 0.2, 0.7), '#8a949c', bevel=0)
for k, (x, c) in enumerate([(13.2, '#c8453b'), (14.4, '#2f62b8'), (15.6, '#e8c35a')]):
    bike(f'Bike{k}', x, -0.3, c, rot=math.radians(62 + (k - 1) * 8))
B('NoticeBoard', (2.0, 0.12, 1.2), (-14.5, 9.6, 1.9), '#6b4b34', bevel=0.03)
B('NoticePaper', (1.5, 0.1, 0.95), (-14.5, 9.53, 1.92), '#f3efe4', bevel=0)
for x in (-15.3, -13.7):
    B(f'NoticeLeg{x}', (0.1, 0.1, 1.6), (x, 9.6, 0.8), '#6b4b34', bevel=0)

# ---------------------------------------------------------------- more detail (the developer: not too low poly)
def scooter(name, x, y, color, rot=0.0):
    parts = [B(name + '_Body', (1.1, 0.34, 0.32), (0, 0, 0.52), color, bevel=0.06),
             B(name + '_Seat', (0.62, 0.3, 0.1), (-0.2, 0, 0.74), '#2b2b2b', bevel=0.04),
             B(name + '_Shield', (0.18, 0.36, 0.55), (0.48, 0, 0.72), color, bevel=0.05, rot=(0, math.radians(-15), 0)),
             B(name + '_Bar', (0.06, 0.62, 0.05), (0.52, 0, 1.02), '#3a3a3a', bevel=0),
             B(name + '_Lamp', (0.06, 0.16, 0.1), (0.58, 0, 0.92), '#fff1c4', bevel=0.02)]
    for k, wx in enumerate((-0.48, 0.55)):
        bpy.ops.mesh.primitive_torus_add(major_radius=0.22, minor_radius=0.07, major_segments=24, minor_segments=8,
                                         location=(wx, 0, 0.27), rotation=(math.pi / 2, 0, 0))
        w = bpy.context.active_object; w.name = name + f'_Wheel{k}'
        parts.append(dio.finish(w, '#262626', bevel=0))
    o = dio.join(parts, name)
    o.location = (x, y, 0.2)
    o.rotation_euler = (0, 0, rot)
    return o


for k, (x, c) in enumerate([(-17.2, '#2f62b8'), (-16.0, '#c8453b'), (-14.8, '#f4f1ea'), (-13.6, '#2f8a57')]):
    scooter(f'Scooter{k}', x, -1.6, c, rot=math.radians(18 + k * 4))
# wakaf (a small open gazebo) on the right lawn
for x, y in ((14.0, 10.0), (17.0, 10.0), (14.0, 12.6), (17.0, 12.6)):
    C(f'WakafPost{x}_{y}', 0.12, 2.6, (x, y, 1.54), '#8a5f3f', verts=12, bevel=0.01)
B('WakafFloor', (3.6, 3.2, 0.25), (15.5, 11.3, 0.37), '#a97d55', bevel=0.03)
B('WakafBench', (2.8, 0.4, 0.08), (15.5, 10.4, 0.9), '#c99a66', bevel=0.02)
B('WakafRing', (3.8, 3.4, 0.18), (15.5, 11.3, 2.9), '#8a5f3f', bevel=0.03)
C('WakafRoof', 3.1, 1.5, (15.5, 11.3, 3.74), '#b4563c', verts=4, r2=0.5, bevel=0.02, rot=(0, 0, math.radians(45)), smooth=False)
C('WakafTop', 0.75, 0.8, (15.5, 11.3, 4.88), '#a84e36', verts=4, r2=0.02, bevel=0.01, rot=(0, 0, math.radians(45)), smooth=False)
# entrance sign wall by the path, with its plaque and shrubs
B('SignWall', (3.2, 0.5, 1.0), (4.2, 3.4, 0.74), '#cdb998', bevel=0.05)
B('SignWallCap', (3.4, 0.62, 0.12), (4.2, 3.4, 1.3), '#e6d6bb', bevel=0.03)
B('SignPlaque', (2.5, 0.06, 0.55), (4.2, 3.12, 0.8), '#2e5e4e', bevel=0.02)
B('SignPlaqueLine', (1.9, 0.07, 0.1), (4.2, 3.1, 0.88), '#efe0b0', bevel=0.01)
B('SignPlaqueLine2', (1.3, 0.07, 0.07), (4.2, 3.1, 0.7), '#efe0b0', bevel=0.01)
for k in range(4):
    dio.blob(f'SignShrub{k}', 0.38, (2.9 + k * 0.85, 2.85, 0.5), '#4f8f4a' if k % 2 else '#5b9d52', subdiv=2, noise=0.15,
             seed=600 + k, scale=(1.2, 0.8, 0.8))
# garden lights along the path and bollards on the plaza edge
for k, y in enumerate((4.5, 7.5, 10.5)):
    for x in (-2.35, 2.35):
        C(f'PathLight{k}_{x}', 0.07, 0.7, (x, y, 0.59), '#4a5560', verts=12, bevel=0)
        C(f'PathLightCap{k}_{x}', 0.12, 0.16, (x, y, 1.02), '#fff1c4', verts=12, mat='DIO_Glow', bevel=0.01)
for k, x in enumerate([-20, -17, -14, -8.5, -5.5, 5.5, 8.5, 14, 17, 20]):
    C(f'Bollard{k}', 0.13, 0.55, (x, 0.75, 0.475), '#d8cfbf', verts=16, bevel=0.03)
    C(f'BollardBand{k}', 0.135, 0.06, (x, 0.75, 0.62), '#e8c35a', verts=16, bevel=0)
# planters with young trees at the plaza sides
for k, x in enumerate((-21.0, 22.0)):
    B(f'Planter{k}', (2.0, 2.0, 0.6), (x, -3.0, 0.5), '#cfc6b4', bevel=0.05)
    B(f'PlanterSoil{k}', (1.8, 1.8, 0.05), (x, -3.0, 0.79), '#7a5a3f', bevel=0)
    dio.tree(f'PlanterTree{k}', (x, -3.0, 0.8), height=5.0, spread=2.4, seed=40 + k, clusters=8)
# rooftop rail on the block
for k in range(33):
    x = -16 + k
    if abs(x) < 4.6:
        continue
    B(f'RoofRail{k}', (0.05, 0.05, 0.7), (x, 19.55, 12.47), '#9aa5ad', bevel=0)
for side in (-1, 1):
    B(f'RoofRailTop{side}', (11.4, 0.06, 0.06), (side * 10.3, 19.55, 12.84), '#9aa5ad', bevel=0)

# ---------------------------------------------------------------- far: other blocks, hills, clouds, sky
for k, (x, y, w, h) in enumerate([(-34, 44, 12, 14), (-21, 50, 10, 18), (24, 46, 13, 15), (37, 52, 10, 20), (-48, 54, 14, 12),
                                   (50, 56, 12, 13)]):
    h = h * 0.7
    B(f'FarBlock{k}', (w, 8, h), (x, y, h / 2), ['#d3dde4', '#c6d3dc', '#dbe3e8'][k % 3], bevel=0.1)
    for f in range(int(h // 3.2)):
        B(f'FarBand{k}_{f}', (w + 0.1, 0.1, 0.5), (x, y - 4.02, 2.0 + f * 3.2), '#9fb1bf', bevel=0)
for k, (x, y, sx, sz, c) in enumerate([(-55, 75, 34, 14, '#73a274'), (-10, 85, 40, 18, '#6a9a6c'), (40, 78, 36, 15, '#78a776'),
                                       (80, 90, 30, 16, '#6e9d70'), (-90, 88, 30, 13, '#79a878')]):
    dio.blob(f'Hill{k}', 1.0, (x, y, 0), c, subdiv=3, noise=0.05, mat='DIO_Solid', seed=60 + k, scale=(sx, 10, sz))
for k, (x, y, z) in enumerate([(-34, 70, 23), (6, 84, 27), (40, 72, 22), (-70, 90, 28), (75, 95, 26)]):
    puffs = [dio.blob(f'Cloud{k}_{j}', 1.0, (x + (j - 1.5) * 3.4, y, z + (0.8 if j in (1, 2) else 0)), '#f6f7f9', subdiv=2,
                      noise=0.06, mat='DIO_Solid', seed=80 + k * 5 + j, scale=(3.0, 2.0, 1.9 if j in (1, 2) else 1.4))
             for j in range(4)]
    cl = dio.join(puffs, f'Drift_Cloud{k}')
    dio.set_origin(cl, Vector((x, y, z)))
dio.sky([(0, '#dcedf4'), (12, '#b6d9ef'), (28, '#8fc1e8'), (130, '#6aa5dc')])

dio.camera((2, -23.5, 12), (0.5, 7, 5.5), lens=25)
dio.preview_light()
bpy.ops.wm.save_as_mainfile(filepath=r"D:/Recreo/Recreo/BlenderSource/Dioramas/Diorama_Campus.blend")
print('triangles', dio.triangles(), 'objects', len(bpy.data.objects))
