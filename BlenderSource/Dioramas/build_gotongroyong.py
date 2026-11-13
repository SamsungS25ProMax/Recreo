"""Builds Diorama_GotongRoyong (Level 3, D66): a neighbourhood clean-up (gotong-royong) in a Malaysian taman.
Run inside Blender through the Blender MCP:
    exec(open(r"D:/Recreo/Recreo/BlenderSource/Dioramas/build_gotongroyong.py").read())
Layout (camera as the campus): the paved front (y -10..1) is where the bins stand; the park lawn in the middle stays calm
for the items; a playground on the left, a khemah (canopy tent) with drinks on the right, rubbish bags, leaf piles,
stick brooms and a wheelbarrow from the clean-up; a road and a row of two-storey terrace houses at the back."""
import bpy, math, random, sys, importlib.util
from mathutils import Vector



def load(n):
    spec = importlib.util.spec_from_file_location('dio' if n == 'dio_kit' else n,
                                                  rf"D:/Recreo/Recreo/BlenderSource/Dioramas/{n}.py")
    m = importlib.util.module_from_spec(spec); sys.modules[spec.name] = m; spec.loader.exec_module(m)
    return m


dio = load('dio_kit')
yp = load('yard_props')        # 10 Nov 2026: the playground, bags, leaf piles, tools, banner and house things
B, C, L, T = dio.box, dio.cyl, dio.limb, dio.tube
rnd = random.Random(21)
dio.clear_scene()
DARK = '#3a4148'
LAWN_Z = 0.22


# 8 Nov 2026 (Iteration 27): the first car and chair were joined round their middle and so sank into the drive and
# the lawn (archived in Archive/Dioramas_v1/); these use the kit's real-part models placed on the ground.
dio.LOD = 'low'


def car(name, x, y, color, rot=0.0):
    dio.LOD = 'far'             # in the porches across the road: the lightest model
    o = dio.place_on_ground(dio.car, name, x, y, rot=rot, color=color,
                            footprint=((1.2, 0.68), (1.2, -0.68), (-1.2, 0.68), (-1.2, -0.68)))
    dio.LOD = 'low'
    return o


def chair(name, x, y, color, rot=0.0):
    return dio.place_on_ground(dio.plastic_chair, name, x, y, rot=rot, color=color, sink=0.002,
                               footprint=((0.27, 0.25), (-0.27, 0.25), (0.27, -0.25), (-0.27, -0.25)))


# ---------------------------------------------------------------- ground: paved front, park lawn, road, drain
B('FarGround', (220, 160, 0.2), (0, 70, -0.1), '#86b866', bevel=0)
tiles = []
trnd = random.Random(4)
for ix in range(-30, 32):
    for iy in range(-13, 1):
        x, y = ix * 0.8, iy * 0.8 + 0.6
        accent = iy % 5 == 0   # soft terracotta bands across the paving
        tiles.append(B(f'Pave_{ix}_{iy}', (0.76, 0.76, 0.2), (x, y, 0.1), trnd.choice(['#c9a08a', '#c29682']) if accent else trnd.choice(['#c2bcb1', '#b8b2a7', '#cbc5ba']),
                       bevel=0.025, segments=1, smooth=False))
dio.join(tiles, 'Paving')
B('Kerb', (52, 0.35, 0.3), (0, 1.17, 0.15), '#d8d2c4', bevel=0.03)
for k in range(26):
    B(f'KerbStripe{k}', (0.98, 0.36, 0.302), (-24.5 + k * 2.0, 1.17, 0.152), '#e8c35a' if k % 2 else '#2b2b2b', bevel=0.02)
B('Lawn', (60, 13.0, LAWN_Z), (0, 7.85, LAWN_Z / 2), '#7db457', bevel=0.05)
dio.lawn_skin('LawnSkin', (60, 13), (0, 7.85), LAWN_Z, ['#6fa64c', '#7db457', '#8cc263'], seed=12)
dio.grass('Grass', [(-29.5, 1.5, 29.5, 14.1)], 3800, LAWN_Z + 0.002, seed=6,
          exclude=[(-18.4, 3.9, -10.4, 10.2), (11.4, 5.0, 16.6, 10.2), (3.0, 5.6, 5.2, 6.8), (-10.0, 12.2, -3.6, 12.6)])
B('KerbBack', (120, 0.3, 0.32), (0, 14.45, 0.16), '#d8d2c4', bevel=0.03)
B('Road', (120, 5.0, 0.14), (0, 17.1, 0.07), '#4b5157', bevel=0)
for k in range(30):
    B(f'RoadDash{k}', (1.6, 0.14, 0.01), (-58 + k * 4.0, 17.1, 0.145), '#e9e6df', bevel=0)
drain = B('Drain', (120, 0.7, 0.22), (0, 19.95, 0.11), '#8d8a83', bevel=0.02)
dio.cut(drain, dio.cutter_box((119.9, 0.4, 0.1), (0, 19.95, 0.22)))   # the open channel (8 Nov 2026: it was solid, hiding the water)
B('DrainWater', (119.8, 0.4, 0.02), (0, 19.95, 0.18), '#5f7f86', bevel=0)
B('Sidewalk', (120, 1.0, 0.25), (0, 20.8, 0.125), '#cfc8bb', bevel=0.02)

# ---------------------------------------------------------------- terrace houses (eight units)
PASTEL = ['#f2dcb3', '#cfe3d6', '#f3cfc0', '#d8dcef', '#f5e7a8', '#e0d3c0', '#cde4ea', '#f0d6e0']
B('RowBlock', (52.4, 8.0, 6.6), (0, 30.0, 3.3), '#efe6d6', bevel=0.05)
dio.prism('RowRoof', 10.0, 53.6, 2.8, (0, 30.0, 6.6), '#9d4e3a').rotation_euler = (0, 0, math.pi / 2)
for u in range(8):
    cx = -22.75 + u * 6.5
    col = PASTEL[u]
    B(f'Facade{u}', (6.2, 0.1, 6.4), (cx, 25.95, 3.3), col, bevel=0.02)
    B(f'Pilaster{u}', (0.3, 0.3, 6.6), (cx - 3.25, 25.9, 3.3), '#e3d8c4', bevel=0.02)
    B(f'PorchFloor{u}', (6.2, 4.6, 0.3), (cx, 23.6, 0.15), '#d9cfc0', bevel=0.02)
    B(f'PorchRoof{u}', (6.3, 4.8, 0.2), (cx, 23.55, 3.1), '#ece5d7', bevel=0.03)
    for px in (cx - 2.85, cx + 2.85):
        C(f'PorchCol{u}_{px}', 0.13, 2.85, (px, 21.4, 1.68), '#f4efe5', verts=14, bevel=0.01)
    # gate and low fence wall
    B(f'FenceL{u}', (1.2, 0.2, 0.9), (cx - 2.5, 21.25, 0.7), col, bevel=0.03)
    B(f'FenceR{u}', (1.2, 0.2, 0.9), (cx + 2.5, 21.25, 0.7), col, bevel=0.03)
    for g in range(13):
        B(f'Gate{u}_{g}', (0.03, 0.03, 1.1), (cx - 1.8 + g * 0.3, 21.25, 0.8), DARK, bevel=0)
    B(f'GateRail{u}', (3.75, 0.04, 0.05), (cx, 21.25, 1.3), DARK, bevel=0)
    B(f'GateRailLow{u}', (3.75, 0.04, 0.05), (cx, 21.25, 0.4), DARK, bevel=0)
    # ground floor: door and a grilled window; upper floor: two windows with awnings; an AC unit
    B(f'Door{u}', (1.0, 0.08, 2.2), (cx - 1.6, 25.88, 1.4), '#8a5f3f', bevel=0.02)
    B(f'GWin{u}', (1.8, 0.08, 1.2), (cx + 1.2, 25.88, 1.6), '#7aa0b5', bevel=0.02)
    B(f'GWinFrame{u}', (2.0, 0.06, 1.4), (cx + 1.2, 25.9, 1.6), '#f7f4ec', bevel=0.01)
    for g in range(6):
        B(f'GWinBar{u}_{g}', (0.025, 0.025, 1.18), (cx + 0.45 + g * 0.3, 25.82, 1.6), DARK, bevel=0)
    for w, wx in enumerate((cx - 1.4, cx + 1.4)):
        B(f'UWinFrame{u}_{w}', (1.7, 0.06, 1.3), (wx, 25.9, 4.9), '#f7f4ec', bevel=0.01)
        glow = rnd.random() < 0.25
        B(f'UWin{u}_{w}', (1.5, 0.08, 1.1), (wx, 25.88, 4.9), '#ffe1a6' if glow else '#7aa0b5', mat='DIO_Glow' if glow else 'DIO_Solid', bevel=0)
        B(f'UWinBar{u}_{w}', (0.04, 0.09, 1.08), (wx, 25.86, 4.9), '#f7f4ec', bevel=0)
        B(f'Awning{u}_{w}', (1.9, 0.6, 0.06), (wx, 25.62, 5.72), '#c06a45', bevel=0.01, rot=(math.radians(-18), 0, 0))
    if u % 3 != 1:
        B(f'AC{u}', (0.8, 0.35, 0.55), (cx + 2.4, 25.72, 3.75), '#e9eef0', bevel=0.04)
    for k in range(3):
        C(f'PorchPot{u}_{k}', 0.16, 0.3, (cx - 2.6 + k * 0.4, 25.6, 0.45), '#c06a45', verts=14, r2=0.2, bevel=0)
        dio.blob(f'PorchPlant{u}_{k}', 0.22, (cx - 2.6 + k * 0.4, 25.6, 0.8), '#4f9a52' if k % 2 else '#5aa848', subdiv=2,
                 noise=0.2, seed=900 + u * 3 + k, scale=(1, 1, 1.3))
    if u in (1, 4, 6):
        car(f'Car{u}', cx + 0.6, 23.4, ['#c8453b', '#f4f1ea', '#2f62b8'][(u // 2) % 3], rot=math.pi / 2 + 0.03)
# -- round the houses (10 Nov 2026: the developer found the houses bare). Far from the camera, so the lightest models.
dio.LOD = 'far'
SIDEWALK, PORCH = 0.25, 0.3
for u in range(8):
    cx = -22.75 + u * 6.5
    B(f'Gutter{u}', (6.34, 0.12, 0.1), (cx, 21.12, 3.06), '#f4efe5', bevel=0.02)
    T(f'Downpipe{u}', [(cx + 3.02, 25.84, 6.5), (cx + 3.02, 25.84, 0.36), (cx + 3.02, 25.7, 0.3)], 0.045, '#e3d8c4', sides=8)
    for z in (1.6, 4.4):
        B(f'PipeClip{u}_{z}', (0.14, 0.06, 0.05), (cx + 3.02, 25.86, z), '#c9bfae', bevel=0.005)
    dio.ball(f'PorchLamp{u}', 0.09, (cx, 22.2, 2.95), '#fff1c4', segs=10, mat='DIO_Glow')
    B(f'PorchLampBase{u}', (0.14, 0.14, 0.04), (cx, 22.2, 3.0), '#c9ced2', bevel=0.01)
    B(f'DoorMat{u}', (0.9, 0.5, 0.02), (cx - 1.6, 25.45, PORCH + 0.01), ['#7fae9e', '#e98f7a', '#c8a24f'][u % 3], bevel=0.005)
    # a shoe rack by the door
    B(f'ShoeRack{u}', (0.7, 0.28, 0.36), (cx - 0.55, 25.68, PORCH + 0.18), '#a8774f', bevel=0.015)
    for j in range(3):
        B(f'Shoe{u}_{j}', (0.14, 0.24, 0.07), (cx - 0.78 + j * 0.23, 25.66, PORCH + 0.395), ['#2f62b8', '#d0402f', '#3a4148'][(u + j) % 3],
          bevel=0.02)
    if u != 4:
        dio.place_on_ground(yp.council_bin, f'CouncilBin{u}', cx + 2.3, 20.85, rot=math.pi if u % 2 else 0.0, sink=0.0,
                            color='#2f8a57' if u % 3 else '#3a4148')
    dio.place_on_ground(yp.post_box, f'PostBox{u}', cx - 2.95, 20.95, sink=0.0)
    if u in (0, 2, 5, 6):
        yp.sat_dish(f'Dish{u}', (cx + 2.0, 25.9, 6.0))
    if u in (0, 3, 7):
        dio.place_on_ground(dio.scooter, f'PorchScooter{u}', cx + 1.3, 23.3, rot=math.pi / 2, footprint=((-0.58, 0), (0.64, 0)),
                            color=['#2f62b8', '#c8453b', '#3a4148'][u % 3])
    if u in (2, 5):
        dio.place_on_ground(dio.bicycle, f'PorchBike{u}', cx + 1.6, 24.4, rot=0.25, footprint=((-0.52, 0), (0.53, 0)),
                            color='#e8c35a', basket=False)
    if u in (0, 2, 5, 7):
        dio.place_on_ground(yp.clothes_rack, f'ClothesRack{u}', cx - 0.9, 22.9, rot=0.1, sink=0.0, seed=u,
                            footprint=((0.6, 0.3), (-0.6, -0.3)))
    if u in (1, 4, 6):         # a small Jalur Gemilang on the fence wall
        fx = cx - 2.5
        T(f'FencePole{u}', [(fx, 21.25, 1.1), (fx, 21.25, 2.5)], 0.018, '#c4ccd1', sides=8)
        fl = dio.flag(f'Sway_FenceFlag{u}', 'malaysia', h=0.4)
        fl.location = (fx + 0.018, 21.25, 2.48)
# a car and a scooter parked along the far kerb, and three street poles with wires along the houses
dio.place_on_ground(dio.car, 'RoadCar', 9.0, 18.75, rot=math.pi, color='#f4f1ea',
                    footprint=((1.2, 0.68), (1.2, -0.68), (-1.2, 0.68), (-1.2, -0.68)))
dio.place_on_ground(dio.scooter, 'RoadScooter', -15.5, 19.0, rot=math.pi * 0.96, footprint=((-0.58, 0), (0.64, 0)), color='#2f8a57')
dio.LOD = 'low'
poles = [yp.utility_pole(f'StreetPole{k}', (x, 20.95, SIDEWALK)) for k, x in enumerate((-19.6, 0.0, 19.6))]
for k in range(2):
    for j, dx in enumerate((-0.6, 0.0, 0.6)):
        xa, xb = (-19.6, 0.0, 19.6)[k], (-19.6, 0.0, 19.6)[k + 1]
        yp.wire(f'StreetWire{k}_{j}', (xa + dx, 20.95, SIDEWALK + 7.14), (xb + dx, 20.95, SIDEWALK + 7.14), sag=0.45)
B('RowEndL', (0.3, 8.0, 6.6), (-26.35, 30.0, 3.3), '#e3d8c4', bevel=0.02)
B('RowEndR', (0.3, 8.0, 6.6), (26.35, 30.0, 3.3), '#e3d8c4', bevel=0.02)

# ---------------------------------------------------------------- park: playground on the left
# v2 (10 Nov 2026): the first slide's tilt had the wrong sign (its low end at the tower, its high end in the air).
# The tower, slide, swings, spring rider and see-saw are yard_props models; the slide is built from its end points.
MAT = LAWN_Z + 0.03
B('PlayMat', (7.8, 6.0, 0.03), (-14.3, 7.1, LAWN_Z + 0.015), '#d0543c', bevel=0.01)
for k in range(5):
    B(f'PlayMatTile{k}', (1.2, 1.2, 0.032), (-17.3 + k * 1.5, 9.4, LAWN_Z + 0.02), ['#f2c94c', '#2f8a57', '#2f62b8', '#f4f1ea', '#f2c94c'][k],
      bevel=0.005)
yp.swing_set('Swing', (-16.5, 6.6, MAT - 0.004))
dio.mark_standing(yp.play_tower('PlayTower', (-12.0, 7.9, MAT - 0.004)))
dio.place_on_ground(yp.spring_rider, 'SpringRider', -9.3, 9.6, rot=math.pi * 0.75, sink=0.002)
dio.place_on_ground(yp.seesaw, 'Seesaw', -18.0, 12.5, rot=0.15, sink=0.002, footprint=((0, -0.2), (0, 0.2)))

# ---------------------------------------------------------------- khemah with the drinks table (right)
KX, KY = 14.0, 7.6
for px in (KX - 2.4, KX + 2.4):
    for py in (KY - 2.4, KY + 2.4):
        C(f'KhemahPole{px}_{py}', 0.05, 2.6, (px, py, LAWN_Z + 1.3), '#d9dde0', verts=10, bevel=0)
C('KhemahRoof', 3.65, 1.25, (KX, KY, 3.43), '#f7f7f4', verts=4, r2=0.25, bevel=0.02, rot=(0, 0, math.radians(45)), smooth=False)
C('KhemahTop', 0.3, 0.25, (KX, KY, 4.16), '#2f62b8', verts=4, r2=0.02, bevel=0, rot=(0, 0, math.radians(45)), smooth=False)
for nm, size, loc in [('ValanceF', (5.18, 0.03, 0.3), (KX, KY - 2.59, 2.66)), ('ValanceB', (5.18, 0.03, 0.3), (KX, KY + 2.59, 2.66)),
                      ('ValanceL', (0.03, 5.12, 0.3), (KX - 2.59, KY, 2.66)), ('ValanceR', (0.03, 5.12, 0.3), (KX + 2.59, KY, 2.66))]:
    B('Khemah' + nm, size, loc, '#f7f7f4', bevel=0)
    B('KhemahStripe' + nm, (size[0] + 0.006, size[1] + 0.006, 0.08),
      (loc[0], loc[1], 2.56), '#2f62b8', bevel=0)
pennants = []
for k in range(12):
    x = KX - 2.4 + k * 0.44
    pennants.append(C(f'Pennant{k}', 0.16, 0.3, (x, KY - 2.63, 2.33), ['#d0402f', '#f2c94c', '#2f62b8', '#2f8a57'][k % 4],
                      verts=3, r2=0.0, bevel=0, rot=(math.pi, 0, 0), smooth=False))
bt = dio.join(pennants, 'Sway_Bunting')
dio.set_origin(bt, Vector((KX, KY - 2.63, 2.48)))
bt.location.z += 0.04   # 8 Nov 2026: the string now hangs from the front valance (it hung 3 cm below, touching nothing)
B('TableTop', (2.6, 0.8, 0.05), (KX, KY - 0.6, 0.98), '#f7f4ec', bevel=0.015)   # (its legs are TableLeg*)
for lx in (KX - 1.2, KX + 1.2):
    for ly in (KY - 0.95, KY - 0.25):
        C(f'TableLeg{lx}_{ly}', 0.025, 0.74, (lx, ly, LAWN_Z + 0.37), '#9aa5ad', verts=8, bevel=0)
C('Cooler', 0.2, 0.45, (KX - 0.8, KY - 0.55, 1.24), '#f08a3d', verts=24, bevel=0.03)
C('CoolerLid', 0.21, 0.08, (KX - 0.8, KY - 0.55, 1.5), '#f4f1ea', verts=24, bevel=0.02)
B('CoolerTap', (0.06, 0.08, 0.05), (KX - 0.8, KY - 0.78, 1.1), '#d0402f', bevel=0.01)
C('Cooler2', 0.2, 0.45, (KX - 0.3, KY - 0.55, 1.24), '#2f8a57', verts=24, bevel=0.03)
C('Cooler2Lid', 0.21, 0.08, (KX - 0.3, KY - 0.55, 1.5), '#f4f1ea', verts=24, bevel=0.02)
for k in range(6):
    C(f'Cup{k}', 0.035, 0.09, (KX + 0.2 + (k % 3) * 0.1, KY - 0.75 + (k // 3) * 0.1, 1.05), '#f7f4ec', verts=12, r2=0.045, bevel=0)
B('FoodTray', (0.6, 0.4, 0.06), (KX + 0.8, KY - 0.6, 1.04), '#c4ccd1', bevel=0.01)
for k in range(6):
    dio.blob(f'Kuih{k}', 0.06, (KX + 0.62 + (k % 3) * 0.17, KY - 0.7 + (k // 3) * 0.18, 1.1), ['#2f8a57', '#f2c94c', '#e98f7a'][k % 3],
             subdiv=1, noise=0, mat='DIO_Solid', seed=k, scale=(1.2, 1, 0.6))
for k, (x, y, c, r) in enumerate([(KX - 1.6, KY + 0.8, '#d0402f', 3.0), (KX - 0.5, KY + 1.0, '#2f62b8', 3.1),
                                  (KX + 0.6, KY + 0.9, '#d0402f', 3.3), (KX + 1.7, KY + 0.7, '#2f62b8', 3.0),
                                  (KX + 3.6, KY - 1.6, '#d0402f', 1.2)]):
    chair(f'Chair{k}', x, y, c, rot=r)

# ---------------------------------------------------------------- clean-up props
# v2 (10 Nov 2026): tied, creased bags in heaps; leaf piles covered in single leaves; a real wheelbarrow; brooms and
# rakes that rest on something (lean_against finds the support with a ray) or lie on the grass; a banner with symbols.
yp.bag_heap('BagsL', -8.6, 2.7, LAWN_Z, 5, 1)
yp.bag_heap('BagsR', 9.2, 2.9, LAWN_Z, 4, 2)
yp.bag_heap('BagsBack', -2.9, 12.3, LAWN_Z, 3, 3)
PILES = [(-6.2, 4.7, 1.25), (5.9, 3.9, 1.05), (-20.2, 3.6, 1.2), (20.0, 3.5, 1.15), (7.6, 11.6, 1.0)]
for k, (x, y, sc) in enumerate(PILES):
    yp.leaf_pile(f'Leaves{k}', (x, y, LAWN_Z - 0.005), r=0.85 * sc, h=0.4 * sc, seed=700 + k)
# the wheelbarrow, with a broom resting on its rim and a rake lying beside it
barrow, _ = yp.wheelbarrow('Barrow', (4.1, 6.2, LAWN_Z - 0.004))
dio.mark_standing(barrow)
yp.lean_against(yp.lidi_broom('BroomA', seed=1), (3.75, 5.2, LAWN_Z + 0.01), (3.86, 5.87, LAWN_Z + 0.665))
yp.lay_down(yp.leaf_rake('RakeA'), (5.0, 4.95, LAWN_Z + 0.05), (6.35, 5.5, LAWN_Z + 0.03))
# a broom dropped on the left leaf pile (its head on the grass, its handle on the heap) and a rake against the tower
yp.lean_against(yp.lidi_broom('BroomB', seed=2), (-7.9, 3.95, LAWN_Z + 0.02), (-6.75, 4.5, LAWN_Z + 0.3), lift=0.03)
yp.lean_against(yp.leaf_rake('RakeB', color='#c4ccd1'), (-10.9, 8.2, MAT), (-11.4, 8.48, MAT + 1.2))
B('Gloves', (0.22, 0.12, 0.04), (4.1, 5.87, LAWN_Z + 0.672), '#f2c94c', bevel=0.02)   # draped over the barrow's rim
# the banner on two poles: a border, the recycling arrows, a broom and a leaf (no words)
yp.banner('Banner', -9.6, -4.0, 12.4, 1.72, 2.72, 2.95, LAWN_Z)
dio.lamp('LampL', -13.5, 14.0, z0=LAWN_Z, height=5.2, arm=1.2, facing=1)
dio.lamp('LampR', 12.5, 14.0, z0=LAWN_Z, height=5.2, arm=1.2, facing=1)
for k, x in enumerate([-24, -22.6, -21.2, -19.8, 19.8, 21.2, 22.6, 24]):
    dio.blob(f'Hedge{k}', 0.6, (x, 13.6, 0.65), '#4a8a46' if k % 2 else '#53954d', subdiv=2, noise=0.15, seed=800 + k, scale=(1.2, 0.8, 0.8))

# ---------------------------------------------------------------- trees, far hills, clouds, sky
dio.tree('TreeL1', (-23.0, 3.0, LAWN_Z), height=8.5, spread=4.0, seed=3)
dio.tree('TreeL2', (-21.0, 11.5, LAWN_Z), height=9.0, spread=3.8, seed=5, leaf='#5aa055', leaf2='#478c48')
dio.tree('TreeR1', (23.5, 4.0, LAWN_Z), height=8.0, spread=3.8, seed=8)
dio.tree('Flame', (19.0, 12.0, LAWN_Z), height=7.5, spread=4.2, seed=12, leaf='#e9663a', leaf2='#d9542e')
dio.palm('PalmL', (-27.0, 13.2, LAWN_Z), height=9.0, seed=2)
dio.palm('PalmR', (27.5, 13.0, LAWN_Z), height=9.5, seed=6)
for k, x in enumerate([-30, -12, 6, 24]):
    dio.tree(f'TreeBack{k}', (x, 38 + (k % 2) * 3, 0), height=12, spread=4.4, seed=30 + k, leaf='#5b9a58', leaf2='#4b8a4c', clusters=8)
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

dio.LOD = 'high'
dio.camera((2, -23.5, 12), (0.5, 7, 5.5), lens=25)
dio.preview_light()
bpy.ops.wm.save_as_mainfile(filepath=r"D:/Recreo/Recreo/BlenderSource/Dioramas/Diorama_GotongRoyong.blend")
dio.checks()
print('triangles', dio.triangles(), 'objects', len(bpy.data.objects))
