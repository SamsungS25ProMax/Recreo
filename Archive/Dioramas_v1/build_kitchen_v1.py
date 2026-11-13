"""Builds Diorama_Kitchen (Level 2, D66): a Malaysian home kitchen seen from inside (8 Nov 2026: closed in with a
ceiling and walls past the edges of the picture, so nothing outside the room shows except through its windows).
Run inside Blender through the Blender MCP:  exec(open(r"D:/Recreo/Recreo/BlenderSource/Dioramas/build_kitchen.py").read())
Real scale (metres). The tiled floor at the front is where the bins stand; the window over the sink in the middle
stays calm for the items; the stove, shelves and fridge fill the sides; a garden with banana plants and coconut palms
shows through the window and over the walls."""
import bpy, math, random, sys, importlib.util
from mathutils import Vector

spec = importlib.util.spec_from_file_location("dio", r"D:/Recreo/Recreo/BlenderSource/Dioramas/dio_kit.py")
dio = importlib.util.module_from_spec(spec); sys.modules["dio"] = dio; spec.loader.exec_module(dio)
B, C = dio.box, dio.cyl
rnd = random.Random(5)
dio.clear_scene()

WALL = '#f3e6c8'      # warm cream
CAP = '#d5c29d'       # cut edges of the walls
WOOD = '#a8774f'
DARK = '#3a4148'

# ---------------------------------------------------------------- outside: garden ground, house slab
B('Garden', (80, 70, 0.2), (0, 25, -0.5), '#86b866', bevel=0)
B('Slab', (10.6, 11.9, 0.42), (0, -2.55, -0.21), '#c9b79a', bevel=0.04)
B('SlabStep', (10.9, 12.2, 0.12), (0, -2.55, -0.37), '#b8a587', bevel=0.03)
tiles = []
for ix in range(-10, 10):
    for iy in range(-17, 6):
        x, y = ix * 0.5 + 0.25, iy * 0.5 + 0.25
        if y > 3.0:
            continue
        tiles.append(B(f'Tile_{ix}_{iy}', (0.485, 0.485, 0.04), (x, y, 0.02), '#efe6d6' if (ix + iy) % 2 else '#d9ccb6',
                       bevel=0.01, segments=1, smooth=False))
dio.join(tiles, 'FloorTiles')

# ---------------------------------------------------------------- walls (window opening over the sink)
B('WallBackLow', (10.0, 0.3, 1.35), (0, 3.15, 0.675), WALL, bevel=0.02)
B('WallBackHigh', (10.0, 0.3, 0.65), (0, 3.15, 3.075), WALL, bevel=0.02)
B('WallBackL', (3.6, 0.3, 1.4), (-3.2, 3.15, 2.05), WALL, bevel=0.0)
B('WallBackR', (3.6, 0.3, 1.4), (3.2, 3.15, 2.05), WALL, bevel=0.0)
for side in (-1, 1):
    x = side * 4.9
    # side walls run from the back wall's inner face (y 3.0) to beyond the picture's edge (y -8.2)
    B(f'WallSide{side}', (0.2, 11.2, 3.4), (x, -2.6, 1.7), WALL, bevel=0.02)
    if side > 0:
        B(f'Skirting{side}', (0.05, 11.0, 0.12), (side * 4.775, -2.6, 0.1), '#c7b48f', bevel=0.01)
    else:  # left: in two pieces either side of the door
        B('Skirting-1a', (0.05, 7.37, 0.12), (-4.775, -4.415, 0.1), '#c7b48f', bevel=0.01)
        B('Skirting-1b', (0.05, 2.56, 0.12), (-4.775, 1.63, 0.1), '#c7b48f', bevel=0.01)
# the ceiling, its cornice, panel lines, two tube lights and a ceiling fan
B('Ceiling', (9.8, 11.2, 0.15), (0, -2.6, 3.475), '#f6f1e8', bevel=0)
for k, (size, loc) in enumerate([((9.56, 0.1, 0.1), (0, 2.93, 3.34)), ((0.1, 11.0, 0.1), (-4.73, -2.6, 3.34)),
                                 ((0.1, 11.0, 0.1), (4.73, -2.6, 3.34))]):
    B(f'Cornice{k}', size, loc, '#e6dcc8', bevel=0.02)
for k in range(5):
    B(f'CeilingLine{k}', (9.5, 0.03, 0.01), (0, 1.8 - k * 2.2, 3.395), '#ddd5c6', bevel=0)
for k, y in enumerate((0.8, -3.2)):
    B(f'CeilTube{k}', (1.25, 0.08, 0.06), (0, y, 3.33), '#fff6dc', mat='DIO_Glow', bevel=0)
    B(f'CeilTubeHolder{k}', (1.4, 0.16, 0.05), (0, y, 3.375), '#e9e6df', bevel=0.01)
C('FanRod', 0.025, 0.45, (0, -1.2, 3.17), '#c9ced2', verts=12, bevel=0)
C('FanMotor', 0.16, 0.14, (0, -1.2, 2.9), '#f4f1ea', verts=28, r2=0.13, bevel=0.02)
blades = []
for k in range(3):
    a = k / 3 * math.tau
    blades.append(B(f'FanBlade{k}', (0.75, 0.13, 0.015), (math.cos(a) * 0.5, -1.2 + math.sin(a) * 0.5, 2.88), '#e9e6df',
                    bevel=0.005, rot=(0.12, 0, a)))
dio.join(blades, 'FanBlades')
B('SkirtingBack', (2.1, 0.05, 0.13), (3.69, 2.975, 0.105), '#c7b48f', bevel=0.01)   # only where the counter isn't
# window: frame, open casements, grille (very Malaysian), sill with pots
for nm, size, loc in [('WinTop', (2.95, 0.36, 0.1), (0, 3.15, 2.78)), ('WinBot', (2.95, 0.36, 0.1), (0, 3.15, 1.32)),
                      ('WinL', (0.1, 0.34, 1.355), (-1.43, 3.15, 2.05)), ('WinR', (0.1, 0.34, 1.355), (1.43, 3.15, 2.05)),
                      ('WinMid', (0.08, 0.33, 1.355), (0, 3.15, 2.05))]:
    B(nm, size, loc, '#f7f4ec', bevel=0.01)
for k in range(9):
    x = -1.2 + k * 0.3
    B(f'Grille{k}', (0.025, 0.025, 1.38), (x, 3.27, 2.05), DARK, bevel=0, smooth=False)
for z in (1.7, 2.4):
    B(f'GrilleH{z}', (2.8, 0.025, 0.025), (0, 3.3, z), DARK, bevel=0, smooth=False)
for side in (-1, 1):  # casement sashes swung open outwards
    sash = [B(f'Sash{side}_T', (1.35, 0.05, 0.06), (side * 0.68, 0, 0.67), '#f7f4ec', bevel=0),
            B(f'Sash{side}_B', (1.35, 0.05, 0.06), (side * 0.68, 0, -0.67), '#f7f4ec', bevel=0),
            B(f'Sash{side}_O', (0.06, 0.05, 1.4), (side * 1.33, 0, 0), '#f7f4ec', bevel=0),
            B(f'Sash{side}_I', (0.06, 0.05, 1.4), (side * 0.03, 0, 0), '#f7f4ec', bevel=0)]
    s = dio.join(sash, f'Sash{side}')
    dio.set_origin(s, Vector((side * 1.36, 0, 0)))
    s.location = (side * 1.42, 3.36, 2.05)
    s.rotation_euler = (0, 0, side * math.radians(-62))
B('WinSill', (3.2, 0.32, 0.06), (0, 2.92, 1.36), '#f7f4ec', bevel=0.01)
for k, x in enumerate((-0.9, -0.2, 0.75)):
    C(f'SillPot{k}', 0.09, 0.14, (x, 2.92, 1.46), '#c06a45', verts=16, r2=0.11, bevel=0)
    dio.blob(f'Sway_SillHerb{k}', 0.13, (x, 2.92, 1.64), ['#4f9a52', '#5aa848', '#3f8a3a'][k], subdiv=2, noise=0.25,
             seed=70 + k, scale=(1, 1, 1.3))
C('Sill_Chilli', 0.025, 0.08, (0.8, 2.86, 1.62), '#d0402f', verts=8, bevel=0)

# ---------------------------------------------------------------- counter, stove, sink
B('CounterBody', (7.2, 0.62, 0.8), (-1.0, 2.69, 0.44), '#f0ebe0', bevel=0.02)
B('CounterKick', (7.16, 0.05, 0.1), (-1.0, 2.355, 0.09), '#6f8f82', bevel=0)
for k in range(12):
    x = -4.32 + k * 0.6
    B(f'CabDoor{k}', (0.56, 0.04, 0.68), (x, 2.37, 0.47), '#7fae9e', bevel=0.015)
    B(f'CabHandle{k}', (0.16, 0.04, 0.03), (x + (0.17 if k % 2 else -0.17), 2.34, 0.72), '#c9ced2', bevel=0.005)
B('CounterTop', (7.3, 0.7, 0.06), (-1.0, 2.66, 0.87), '#e4ddd0', bevel=0.012)
splash = []
for ix in range(36):
    for iz in range(4):
        x, z = -4.55 + ix * 0.2 + 0.1, 0.9 + iz * 0.11 + 0.055
        if -1.5 < x < 1.5 and z > 1.3:
            continue
        splash.append(B(f'Splash_{ix}_{iz}', (0.19, 0.03, 0.1), (x, 2.99, z), '#bfe0d8' if (ix + iz) % 2 else '#a8d3c9',
                        bevel=0.008, segments=1, smooth=False))
dio.join(splash, 'Backsplash')
# gas stove with a wok and a pot, the gas tank beside the counter
B('Stove', (1.05, 0.48, 0.1), (-2.35, 2.65, 0.95), '#2f3438', bevel=0.02)
for k, x in enumerate((-2.62, -2.08)):
    C(f'Burner{k}', 0.11, 0.03, (x, 2.67, 1.01), '#1c1f22', verts=20, bevel=0)
    C(f'BurnerCap{k}', 0.05, 0.03, (x, 2.67, 1.03), '#55595e', verts=16, bevel=0)
    C(f'Knob{k}', 0.03, 0.04, (x, 2.4, 0.95), '#c9ced2', verts=12, rot=(math.pi / 2, 0, 0), bevel=0)
C('Wok', 0.12, 0.13, (-2.62, 2.67, 1.11), '#25282b', verts=28, r2=0.3, bevel=0)
B('WokHandle', (0.32, 0.04, 0.03), (-2.99, 2.615, 1.205), WOOD, bevel=0.01, rot=(0, 0, math.radians(15)))
C('Pot', 0.15, 0.2, (-2.08, 2.67, 1.14), '#aab3b9', verts=24, bevel=0.01)
C('PotLid', 0.155, 0.04, (-2.08, 2.67, 1.26), '#c4ccd1', verts=24, r2=0.05, bevel=0)
C('PotKnob', 0.02, 0.04, (-2.08, 2.67, 1.3), DARK, verts=10, bevel=0)
C('GasTank', 0.16, 0.5, (-4.25, 1.85, 0.27), '#d0543c', verts=24, bevel=0.03)
C('GasTankTop', 0.08, 0.1, (-4.25, 1.85, 0.57), '#a9b2b8', verts=12, bevel=0)
B('GasHose', (0.03, 0.55, 0.03), (-4.25, 2.15, 0.62), '#2b2b2b', bevel=0, rot=(math.radians(-20), 0, 0))
B('SinkBasin', (1.0, 0.46, 0.04), (0, 2.66, 0.885), '#9fa9b0', bevel=0.02)
B('SinkRim', (1.08, 0.54, 0.02), (0, 2.66, 0.905), '#c4ccd1', bevel=0.005)
C('TapBase', 0.03, 0.14, (0, 2.92, 0.97), '#c4ccd1', verts=12, bevel=0)
B('TapSpout', (0.03, 0.2, 0.03), (0, 2.83, 1.05), '#c4ccd1', bevel=0.005)
# counter clutter: rice cooker, kettle, chopping board, onions, chillies, a dish rack, cups
C('RiceCooker', 0.17, 0.24, (1.75, 2.66, 1.02), '#f4f1ea', verts=28, bevel=0.02)
C('RiceCookerLid', 0.17, 0.08, (1.75, 2.66, 1.18), '#f4f1ea', verts=28, r2=0.12, bevel=0.01)
B('RiceCookerPanel', (0.12, 0.03, 0.08), (1.75, 2.49, 1.02), '#e98f7a', bevel=0.005)
C('Kettle', 0.1, 0.2, (2.3, 2.7, 1.0), '#e8c35a', verts=20, r2=0.07, bevel=0.01)
B('KettleSpout', (0.12, 0.03, 0.03), (2.4, 2.7, 1.05), '#e8c35a', bevel=0.005, rot=(0, math.radians(-35), 0))
B('KettleHandle', (0.16, 0.03, 0.03), (2.3, 2.7, 1.14), DARK, bevel=0.005)
B('ChopBoard', (0.45, 0.3, 0.03), (0.95, 2.6, 0.915), '#c99a66', bevel=0.01)
for k in range(3):
    dio.blob(f'Onion{k}', 0.05, (0.86 + k * 0.09, 2.62, 0.97), '#9b4f73', subdiv=2, noise=0.05, mat='DIO_Solid', seed=k)
for k in range(4):
    B(f'Chilli{k}', (0.1, 0.02, 0.02), (1.05, 2.53 + k * 0.03, 0.94 + k * 0.006), '#d0402f', bevel=0.008, rot=(0, 0, 0.3 * k))
B('DishRack', (0.5, 0.32, 0.18), (-0.95, 2.66, 0.99), '#c9ced2', bevel=0.01)
for k in range(5):
    C(f'Plate{k}', 0.12, 0.015, (-1.13 + k * 0.09, 2.66, 1.08), '#f7f4ec', verts=20, rot=(0, math.pi / 2, 0), bevel=0)
for k, (x, c) in enumerate([(-3.4, '#e98f7a'), (-3.25, '#7fae9e'), (-3.1, '#e8c35a')]):
    C(f'Cup{k}', 0.045, 0.1, (x, 2.75, 0.95), c, verts=16, bevel=0.005)

# ---------------------------------------------------------------- shelves, utensils, light, calendar, clock
for k, z in enumerate((2.05, 2.55)):
    B(f'Shelf{k}', (2.6, 0.26, 0.04), (-3.3, 2.87, z), WOOD, bevel=0.01)
    for x in (-4.4, -2.2):
        B(f'ShelfBracket{k}_{x}', (0.03, 0.2, 0.12), (x, 2.9, z - 0.08), DARK, bevel=0)
    for j in range(8):
        x = -4.45 + j * 0.31
        h = rnd.uniform(0.15, 0.24)
        if k == 1 and j in (5, 6):
            continue
        C(f'Jar{k}_{j}', rnd.uniform(0.06, 0.085), h, (x, 2.86, z + 0.02 + h / 2),
          rnd.choice(['#e8c35a', '#d0543c', '#7fae9e', '#f4f1ea', '#c06a45', '#9b4f73']), verts=16, bevel=0.005)
        C(f'JarLid{k}_{j}', 0.07, 0.03, (x, 2.86, z + 0.035 + h), rnd.choice(['#d0543c', '#3a4148', '#e4ddd0']), verts=16,
          bevel=0)
for j in range(3):
    C(f'Bowl{j}', 0.13 - j * 0.01, 0.05, (-2.55, 2.86, 2.6 + j * 0.05), '#f7f4ec', verts=20, r2=0.08, bevel=0)
B('UtensilRail', (1.6, 0.03, 0.03), (-3.3, 2.95, 1.75), '#c4ccd1', bevel=0)
for j in range(5):
    x = -3.95 + j * 0.32
    B(f'Ladle{j}', (0.02, 0.02, 0.32), (x, 2.92, 1.58), '#c4ccd1' if j % 2 else WOOD, bevel=0)
    C(f'LadleHead{j}', 0.045, 0.04, (x, 2.92, 1.42), '#c4ccd1' if j % 2 else WOOD, verts=12, bevel=0)
B('TubeLight', (1.3, 0.08, 0.07), (0, 2.96, 3.0), '#fff6dc', mat='DIO_Glow', bevel=0)
B('TubeHolder', (1.4, 0.06, 0.1), (0, 2.99, 3.06), '#e9e6df', bevel=0.01)
B('Calendar', (0.48, 0.03, 0.7), (2.35, 2.99, 2.15), '#f7f4ec', bevel=0.005)
B('CalendarTop', (0.52, 0.04, 0.22), (2.35, 2.978, 2.42), '#d0402f', bevel=0.005)
for r in range(4):
    for c in range(5):
        B(f'CalDay{r}_{c}', (0.06, 0.035, 0.05), (2.19 + c * 0.08, 2.983, 2.18 - r * 0.09), '#c9c3b7', bevel=0)
C('ClockFace', 0.22, 0.04, (-4.78, 1.2, 2.6), '#f7f4ec', verts=28, rot=(0, math.pi / 2, 0), bevel=0.01)
C('ClockRim', 0.25, 0.03, (-4.79, 1.2, 2.6), '#d0543c', verts=28, rot=(0, math.pi / 2, 0), bevel=0.01)
B('ClockHandH', (0.02, 0.02, 0.12), (-4.75, 1.2, 2.64), DARK, bevel=0)
B('ClockHandM', (0.02, 0.17, 0.02), (-4.74, 1.27, 2.6), DARK, bevel=0)
B('Picture', (0.04, 0.8, 0.55), (4.78, 1.75, 2.45), WOOD, bevel=0.01)
B('PictureArt', (0.04, 0.66, 0.42), (4.765, 1.75, 2.45), '#9fcbe0', bevel=0)
dio.blob('PictureHill', 0.2, (4.745, 1.7, 2.3), '#5aa848', subdiv=1, noise=0, mat='DIO_Solid', scale=(0.1, 1.5, 0.6))

# ---------------------------------------------------------------- fridge and cabinet (right)
B('Fridge', (1.05, 0.75, 1.85), (3.95, 2.6, 0.93), '#e3ebef', bevel=0.04)
B('FridgeLine', (1.0, 0.02, 0.02), (3.95, 2.22, 1.32), '#b9c4ca', bevel=0)
for z in (1.6, 0.85):
    B(f'FridgeHandle{z}', (0.04, 0.05, 0.38), (3.55, 2.2, z), '#b9c4ca', bevel=0.01)
for k, (x, z, c) in enumerate([(4.1, 1.7, '#e8c35a'), (4.3, 1.55, '#d0543c'), (4.0, 1.45, '#7fae9e'), (4.35, 0.9, '#e98f7a')]):
    B(f'Magnet{k}', (0.08, 0.02, 0.08), (x, 2.22, z), c, bevel=0.005)
B('Note', (0.18, 0.015, 0.22), (4.2, 2.215, 1.12), '#f7f4ec', bevel=0)
B('UpperCab', (1.4, 0.4, 0.75), (3.95, 2.8, 2.75), '#7fae9e', bevel=0.02)
B('UpperCabLine', (0.02, 0.02, 0.7), (3.95, 2.59, 2.75), '#5f8f80', bevel=0)
for x in (3.85, 4.05):
    B(f'UpperCabHandle{x}', (0.03, 0.03, 0.14), (x, 2.58, 2.5), '#c9ced2', bevel=0)

# ---------------------------------------------------------------- floor: kopitiam table and red stools, plant, mat
C('TableTop', 0.55, 0.05, (3.25, 0.95, 0.76), '#f4f1ea', verts=32, bevel=0.015)
C('TableLeg', 0.05, 0.72, (3.25, 0.95, 0.38), DARK, verts=12, bevel=0)
C('TableFoot', 0.25, 0.04, (3.25, 0.95, 0.04), DARK, verts=20, bevel=0.01)
for k, (x, y) in enumerate([(2.45, 0.7), (3.95, 0.45)]):
    C(f'Stool{k}', 0.18, 0.04, (x, y, 0.45), '#d0402f', verts=24, bevel=0.01)
    C(f'StoolBody{k}', 0.13, 0.42, (x, y, 0.22), '#d0402f', verts=24, r2=0.16, bevel=0)
C('FruitBowl', 0.11, 0.07, (3.15, 0.95, 0.82), '#c89b5f', verts=20, r2=0.2, bevel=0)
for k in range(4):
    dio.blob(f'Orange{k}', 0.055, (3.08 + (k % 2) * 0.12, 0.9 + (k // 2) * 0.1, 0.89 + (k == 3) * 0.06), '#f08a3d', subdiv=2,
             noise=0.02, mat='DIO_Solid', seed=k)
C('Mug', 0.045, 0.1, (3.45, 1.05, 0.83), '#7fae9e', verts=16, bevel=0.005)
C('PlantPot', 0.2, 0.36, (-4.1, 0.2, 0.2), '#c06a45', verts=24, r2=0.25, bevel=0.02)
for k in range(5):
    a = k / 5 * math.tau
    dio.blob(f'Sway_PlantLeaf{k}', 0.22, (-4.1 + math.cos(a) * 0.16, 0.2 + math.sin(a) * 0.16, 0.62 + (k % 2) * 0.15),
             '#4f9a52' if k % 2 else '#3f8a3a', subdiv=2, noise=0.2, seed=90 + k, scale=(1, 1, 1.4))
B('Mat', (1.2, 0.6, 0.015), (0, 1.95, 0.05), '#e98f7a', bevel=0.005)
for k in range(4):
    B(f'MatStripe{k}', (1.18, 0.06, 0.016), (0, 1.73 + k * 0.15, 0.056), '#f7f4ec', bevel=0)
C('Basket', 0.26, 0.22, (-3.2, 1.2, 0.13), '#c89b5f', verts=24, r2=0.3, bevel=0.01)
for k in range(5):
    dio.blob(f'BasketVeg{k}', 0.08, (-3.3 + (k % 3) * 0.1, 1.15 + (k // 3) * 0.12, 0.27), ['#5aa848', '#d0402f', '#9b4f73'][k % 3],
             subdiv=2, noise=0.08, mat='DIO_Solid', seed=110 + k, scale=(1, 1, 0.8))

# ---------------------------------------------------------------- extra detail (the developer: not too low poly)
for k, x in enumerate((-2.62, -2.08)):     # pan supports on the burners
    for j in range(4):
        a = j / 4 * math.tau + math.pi / 4
        B(f'PanSupport{k}_{j}', (0.1, 0.018, 0.025), (x + math.cos(a) * 0.12, 2.67 + math.sin(a) * 0.12, 1.035 + j * 0.002),
          '#15181a', bevel=0, rot=(0, 0, a))
for side in (-1, 1):                       # curtains either side of the window (they sway a little)
    folds = [C(f'Curtain{side}_{j}', 0.05, 1.5, (side * (1.62 + j * 0.09), 2.93 - (j % 2) * 0.02, 2.0),
               '#e98f7a' if j % 2 else '#f0a08c', verts=10, bevel=0) for j in range(4)]
    cur = dio.join(folds, f'Sway_Curtain{side}')
    dio.set_origin(cur, Vector((side * 1.75, 2.93, 2.78)))
    C(f'CurtainTie{side}', 0.12, 0.05, (side * 1.75, 2.9, 1.75), '#d0543c', verts=12, bevel=0)
B('CurtainRod', (4.2, 0.03, 0.03), (0, 2.88, 2.82), '#8f6a48', bevel=0)
for x in (-2.12, 2.12):
    C(f'RodEnd{x}', 0.035, 0.035, (x, 2.88, 2.82), '#8f6a48', verts=10, bevel=0, rot=(0, math.pi / 2, 0))
B('Microwave', (0.55, 0.38, 0.32), (3.95, 2.62, 2.02), '#f4f1ea', bevel=0.02)
B('MicrowaveDoor', (0.36, 0.02, 0.24), (3.88, 2.42, 2.02), '#3a4148', bevel=0.01)
B('MicrowavePad', (0.09, 0.02, 0.24), (4.15, 2.42, 2.02), '#c9ced2', bevel=0.005)
B('Socket', (0.14, 0.02, 0.09), (2.0, 2.962, 1.15), '#f7f4ec', bevel=0.005)
B('SocketCable', (0.015, 0.015, 0.2), (1.95, 2.945, 1.03), '#2b2b2b', bevel=0)
B('TowelHook', (0.18, 0.04, 0.03), (-1.65, 2.955, 1.25), '#c4ccd1', bevel=0)
B('Towel', (0.25, 0.02, 0.36), (-1.65, 2.955, 1.06), '#7fae9e', bevel=0.01)
B('Broom', (0.03, 0.03, 1.3), (-4.6, 2.2, 0.7), WOOD, bevel=0, rot=(math.radians(-8), 0, 0))
B('BroomHead', (0.32, 0.08, 0.2), (-4.6, 2.1, 0.14), '#c8a24f', bevel=0.02)
B('Dustpan', (0.28, 0.25, 0.04), (-4.45, 1.55, 0.065), '#7fae9e', bevel=0.01)
B('Runner', (1.6, 0.7, 0.014), (-2.3, 1.75, 0.047), '#c8a24f', bevel=0.004)
for k in range(5):
    B(f'RunnerStripe{k}', (0.08, 0.66, 0.015), (-2.9 + k * 0.3, 1.75, 0.054), '#d0543c' if k % 2 else '#7fae9e', bevel=0)
B('CabCrown', (1.46, 0.44, 0.05), (3.95, 2.8, 3.15), '#5f8f80', bevel=0.01)
for k in range(2):                        # potted pandan on the counter-height ledge under the upper cabinet
    C(f'PandanPot{k}', 0.08, 0.12, (3.6 + k * 0.4, 2.7, 2.27), '#c06a45', verts=14, bevel=0)
    dio.blob(f'Sway_Pandan{k}', 0.1, (3.6 + k * 0.4, 2.7, 2.42), '#3f8a3a', subdiv=2, noise=0.3, seed=150 + k, scale=(0.8, 0.8, 1.5))
# left wall: a wooden door into the house, with its frame and a knob
B('Door', (0.04, 0.9, 2.05), (-4.775, -0.2, 1.065), '#8a5f3f', bevel=0.01)
for j, z in enumerate((0.55, 1.55)):
    B(f'DoorPanel{j}', (0.02, 0.62, 0.7), (-4.75, -0.2, z), '#9a6c49', bevel=0.01)
for nm, size, loc in [('DoorFrameL', (0.07, 0.08, 2.12), (-4.765, -0.69, 1.06)), ('DoorFrameR', (0.07, 0.08, 2.12), (-4.765, 0.29, 1.06)),
                      ('DoorFrameT', (0.07, 1.06, 0.08), (-4.765, -0.2, 2.14))]:
    B(nm, size, loc, '#6b4b34', bevel=0.01)
dio.blob('DoorKnob', 0.035, (-4.73, 0.12, 1.0), '#e8c35a', subdiv=2, noise=0, mat='DIO_Solid')
B('DoorMat', (0.45, 0.8, 0.014), (-4.45, -0.2, 0.047), '#7fae9e', bevel=0.004)
# right wall: a louvre (nako) window with a grille, and a wall fan above the table
B('NakoFrame', (0.06, 1.3, 1.15), (4.765, 0.2, 1.75), '#f7f4ec', bevel=0.01)
B('NakoBack', (0.02, 1.16, 1.0), (4.735, 0.2, 1.75), '#9fcbe0', bevel=0)
for j in range(8):
    B(f'NakoSlat{j}', (0.1, 1.12, 0.012), (4.69, 0.2, 1.31 + j * 0.125), '#d6ecf2', bevel=0, rot=(0, math.radians(-30), 0))
for j in range(5):
    B(f'NakoGrille{j}', (0.015, 0.015, 1.0), (4.62, -0.3 + j * 0.25, 1.75), DARK, bevel=0)
C('FanCage', 0.26, 0.12, (4.62, 0.95, 2.85), '#f4f1ea', verts=24, rot=(0, math.radians(70), 0), bevel=0.01)
C('FanHub', 0.07, 0.2, (4.6, 0.95, 2.85), '#7fae9e', verts=16, rot=(0, math.radians(70), 0), bevel=0)
B('FanMount', (0.2, 0.1, 0.1), (4.74, 0.95, 2.95), '#e9e6df', bevel=0.01)
# a plate rack (rak pinggan) on the left wall, a water dispenser and a small plant shelf on the right
B('PlateRack', (0.12, 1.1, 0.5), (-4.72, 1.25, 1.65), '#c4ccd1', bevel=0.01)
for j in range(8):
    C(f'RackPlate{j}', 0.12, 0.015, (-4.62, 0.8 + j * 0.13, 1.7), ['#f7f4ec', '#bfe0d8'][j % 2], verts=20, rot=(math.pi / 2, 0, 0), bevel=0)
B('RackTray', (0.2, 1.1, 0.03), (-4.68, 1.25, 1.4), '#9fa9b0', bevel=0.005)
B('DispenserBody', (0.34, 0.34, 1.0), (4.5, -1.6, 0.52), '#f4f1ea', bevel=0.04)
C('DispenserBottle', 0.16, 0.42, (4.5, -1.6, 1.24), '#8fc1e8', verts=24, r2=0.12, bevel=0.02)
B('DispenserTaps', (0.12, 0.05, 0.05), (4.5, -1.79, 0.75), '#2f62b8', bevel=0.01)
B('PlantShelf', (0.24, 1.2, 0.04), (4.68, -0.9, 2.3), '#a8774f', bevel=0.01)
for j in range(3):
    C(f'ShelfPot{j}', 0.07, 0.12, (4.66, -1.3 + j * 0.4, 2.38), '#c06a45', verts=14, bevel=0)
    dio.blob(f'Sway_ShelfPlant{j}', 0.12, (4.66, -1.3 + j * 0.4, 2.55), '#4f9a52', subdiv=2, noise=0.3, seed=170 + j, scale=(1, 1, 1.3))
B('ShoeRack', (0.35, 0.9, 0.45), (-4.6, -1.3, 0.27), '#a8774f', bevel=0.02)
for j in range(3):
    B(f'Shoe{j}', (0.12, 0.26, 0.08), (-4.55, -1.6 + j * 0.3, 0.54), ['#2f62b8', '#d0402f', '#3a4148'][j], bevel=0.03)
# a laundry line outside on the right (very Malaysian), clothes swaying
C('LinePoleL', 0.04, 2.2, (1.6, 5.2, 0.7), '#c4ccd1', verts=10, bevel=0)
C('LinePoleR', 0.04, 2.2, (5.8, 5.6, 0.7), '#c4ccd1', verts=10, bevel=0)
B('Line', (4.25, 0.015, 0.015), (3.7, 5.4, 1.8), '#e9e6df', bevel=0, rot=(0, 0, math.atan2(0.4, 4.2)))
for k, (x, c, w, h) in enumerate([(2.2, '#f2d36b', 0.5, 0.6), (2.9, '#7fae9e', 0.6, 0.45), (3.6, '#f7f4ec', 0.45, 0.7),
                                   (4.3, '#e98f7a', 0.55, 0.5), (5.0, '#6f93a8', 0.5, 0.65)]):
    y = 5.2 + (x - 1.6) / 4.2 * 0.4
    cl = B(f'Sway_Laundry{k}', (w, 0.03, h), (x, y, 1.77 - h / 2), c, bevel=0.01)
    dio.set_origin(cl, Vector((x, y, 1.77)))

# ---------------------------------------------------------------- garden behind the house, palms, sky
for k in range(26):
    x = -12 + k * 0.95
    B(f'Fence{k}', (0.16, 0.06, 1.4), (x, 10.0, 0.5), '#b88a5f' if k % 2 else '#a97d55', bevel=0.01)
B('FenceRail', (25, 0.05, 0.08), (0, 10.04, 0.9), '#8f6a48', bevel=0)
dio.grass('Grass', [(-14.0, 3.6, 14.0, 9.8)], 1800, -0.402, seed=7, height=(0.18, 0.4))
dio.banana('BananaL', (-2.6, 6.2, -0.4), height=2.6, seed=1)
dio.banana('BananaR', (2.8, 7.4, -0.4), height=3.0, seed=2)
dio.banana('BananaM', (0.4, 8.8, -0.4), height=2.8, seed=3)
C('PapayaTrunk', 0.1, 3.0, (-6.5, 7.5, 1.1), '#9c8a6a', verts=10, r2=0.07, bevel=0)
dio.banana('Papaya', (-6.5, 7.5, 2.6), height=0.4, seed=4)
dio.palm('PalmL', (-9.0, 14.0, -0.4), height=10.0, seed=2)
dio.palm('PalmR', (8.5, 16.0, -0.4), height=11.0, seed=5)
dio.palm('PalmBack', (2.0, 22.0, -0.4), height=9.5, seed=7)
dio.tree('TreeBackL', (-15.0, 20.0, -0.4), height=8, spread=4, seed=3)
dio.tree('TreeBackR', (15.0, 18.0, -0.4), height=8.5, spread=4, seed=9, leaf='#5aa055', leaf2='#478c48')
B('NeighbourWall', (10, 6, 3.4), (-4.0, 26.0, 1.3), '#e9d9bd', bevel=0.05)
dio.prism('NeighbourRoof', 11.0, 7.0, 2.4, (-4.0, 26.0, 3.0), '#b4563c')
for k, (x, y) in enumerate([(-6, 8.5), (5.5, 9.0), (-1.5, 9.3)]):
    dio.blob(f'GardenBush{k}', 0.7, (x, y, -0.2), '#4f9a52', subdiv=2, noise=0.18, seed=130 + k, scale=(1.4, 1, 0.9))
for k, (x, y, z) in enumerate([(-22, 60, 10.5), (6, 72, 12.5), (30, 62, 11), (-45, 75, 13)]):
    puffs = [dio.blob(f'Cloud{k}_{j}', 1.0, (x + (j - 1.5) * 3.4, y, z + (0.8 if j in (1, 2) else 0)), '#f6f7f9', subdiv=2,
                      noise=0.06, mat='DIO_Solid', seed=80 + k * 5 + j, scale=(3.0, 2.0, 1.9 if j in (1, 2) else 1.4))
             for j in range(4)]
    cl = dio.join(puffs, f'Drift_Cloud{k}')
    dio.set_origin(cl, Vector((x, y, z)))
for k, (x, y, sx, sz, c) in enumerate([(-40, 70, 30, 10, '#78a776'), (0, 80, 36, 12, '#6e9d70'), (40, 72, 32, 11, '#73a274')]):
    dio.blob(f'Hill{k}', 1.0, (x, y, -0.5), c, subdiv=3, noise=0.05, mat='DIO_Solid', seed=60 + k, scale=(sx, 10, sz))
dio.sky([(0, '#e3f0f5'), (10, '#bcdcf0'), (25, '#93c3e8'), (130, '#6aa5dc')])

# The room's shell casts no shadows (DIO_NoShadow), so the ceiling doesn't put the whole room in shade; the furniture does.
for o in bpy.data.objects:
    if o.type == 'MESH' and o.name.startswith(('WallBack', 'WallSide', 'Ceiling', 'Cornice', 'Skirting')):
        o.data.materials.clear()
        o.data.materials.append(dio.material('DIO_NoShadow'))
dio.camera((0, -9.5, 2.7), (0, 2.5, 1.45), lens=26)
dio.preview_light()
bpy.ops.wm.save_as_mainfile(filepath=r"D:/Recreo/Recreo/BlenderSource/Dioramas/Diorama_Kitchen.blend")
print('triangles', dio.triangles(), 'objects', len(bpy.data.objects))
