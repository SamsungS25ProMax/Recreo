"""Builds Diorama_Kitchen (Level 2, D66): a Malaysian home kitchen seen from inside.

Version 2 (8 Nov 2026, Iteration 27). The developer: "the kitchen asset also look terrible and not connected, it
suppose to look detailed". Version 1 (archived in Archive/Dioramas_v1/) was a 9.6 m hall with small, simple props
standing apart. This one is a real-size room (6 m wide, 2.9 m high) in which every object rests on, hangs from or is
fixed to something: the props come from kitchen_props.py (each modelled and checked one by one), and float_report()
and clash_report() check for objects in the air or passing through each other.

Run inside Blender through the Blender MCP:  exec(open(r"D:/Recreo/Recreo/BlenderSource/Dioramas/build_kitchen.py").read())
Layout: the floor at the front is where the bins stand; the counter with the window over the sink in the middle (calm
for the items); the stove and hood on the left, shelves and the fridge on the right; a back door with a grille gate
on the left wall, a small dining table on the right; a garden outside the window and the door.
Units: metres; x right, y away from the camera, z up; the floor's top is z = 0."""
import bpy, math, random, sys, importlib.util
from mathutils import Vector


def load(n):
    spec = importlib.util.spec_from_file_location('dio' if n == 'dio_kit' else n,
                                                  rf"D:/Recreo/Recreo/BlenderSource/Dioramas/{n}.py")
    m = importlib.util.module_from_spec(spec); sys.modules[spec.name] = m; spec.loader.exec_module(m)
    return m


dio = load('dio_kit')
kp = load('kitchen_props')
B, C, H, T, L = dio.box, dio.cyl, dio.hull, dio.tube, dio.lathe
rnd = random.Random(5)
dio.clear_scene()

WALL = '#f3e6c8'
CAB = '#f0ebe0'                    # cabinet carcasses
DOOR = '#8fbcaa'                   # sage laminate doors
TOP = '#dcd6cc'                    # counter top
HANDLE = '#c4ccd1'
WOOD = '#a8774f'
DARK = '#3a4148'
X0, X1 = -3.0, 3.0                 # inner faces of the side walls
YB = 2.2                           # inner face of the back wall
ZC = 2.9                           # ceiling
WT = 0.25                          # wall thickness
CT = 0.9                           # counter top height
WIN = (-0.8, 0.8, 1.27, 2.3)       # back window opening: x0, x1, z0, z1 (the sill clears the tap)
DOORY = (0.0, 0.95)                # back door opening in the left wall (y range), 2.1 m high


def wall_box(name, x0, x1, y0, y1, z0, z1, color=WALL):
    return B(name, (x1 - x0, y1 - y0, z1 - z0), ((x0 + x1) / 2, (y0 + y1) / 2, (z0 + z1) / 2), color, bevel=0)


# ================================================================ the room's shell
wall_box('Subfloor', X0 - WT, X1 + WT, -6.5, YB + WT, -0.4, -0.012, '#bdb2a0')          # shows as grout between tiles
tiles = []
for ix in range(-8, 8):
    for iy in range(-16, 6):
        x, y = ix * 0.4 + 0.2, iy * 0.4 + 0.2
        if y - 0.2 >= YB:
            continue
        y1 = min(y + 0.196, YB)
        tiles.append(B(f'Tile_{ix}_{iy}', (0.392, y1 - (y - 0.196), 0.03), (x, (y1 + y - 0.196) / 2, -0.015),
                       '#efe6d6' if (ix + iy) % 2 else '#e2d5bf', bevel=0.004, segments=1, smooth=False))
dio.join(tiles, 'FloorTiles')

x0w, x1w, z0w, z1w = WIN
wall_box('WallBackLow', X0 - WT, X1 + WT, YB, YB + WT, 0, z0w)
wall_box('WallBackHigh', X0 - WT, X1 + WT, YB, YB + WT, z1w, ZC)
wall_box('WallBackL', X0 - WT, x0w, YB, YB + WT, z0w, z1w)
wall_box('WallBackR', x1w, X1 + WT, YB, YB + WT, z0w, z1w)
wall_box('WallSideR', X1, X1 + WT, -6.5, YB, 0, ZC)
wall_box('WallSideL_Front', X0 - WT, X0, -6.5, DOORY[0], 0, ZC)
wall_box('WallSideL_Back', X0 - WT, X0, DOORY[1], YB, 0, ZC)
wall_box('WallSideL_Top', X0 - WT, X0, DOORY[0], DOORY[1], 2.1, ZC)
wall_box('Ceiling', X0 - WT, X1 + WT, -6.5, YB + WT, ZC, ZC + 0.15, '#f6f1e8')
# cornice along the top of the walls and skirting along the bottom (on the room's side of each wall)
B('CorniceBack', (X1 - X0, 0.07, 0.07), (0, YB - 0.035, ZC - 0.035), '#ece3d0', bevel=0.015)
for s, x in ((-1, X0), (1, X1)):
    B(f'CorniceSide{s}', (0.07, YB + 6.5 - 0.07, 0.07), (x - s * 0.035, (YB - 0.07 - 6.5) / 2, ZC - 0.035), '#ece3d0', bevel=0.015)
B('SkirtingR', (0.015, YB + 6.5 - 0.68, 0.1), (X1 - 0.0075, (-6.5 + YB - 0.7) / 2, 0.05), '#c7b48f', bevel=0.004)
B('SkirtingL_Front', (0.015, 6.5, 0.1), (X0 + 0.0075, -3.25, 0.05), '#c7b48f', bevel=0.004)
B('SkirtingL_Back', (0.015, 1.6 - DOORY[1] - 0.08, 0.1), (X0 + 0.0075, (DOORY[1] + 0.08 + 1.6) / 2, 0.05), '#c7b48f', bevel=0.004)
# ceiling: a tube light over the counter area, a ceiling fan over the room
kp.tube_light('TubeLight', (0, 0.9, ZC))
kp.ceiling_fan('CeilingFan', (0, -0.4, ZC), drop=0.36)   # CeilingFan (fixed) and Spin_CeilingFan (Unity turns it)

# ================================================================ the window over the sink (open louvres, grille)
FR = '#f7f4ec'
yw = YB + WT / 2
for nm, size, loc in [('WinFrameT', (x1w - x0w, 0.1, 0.06), (0, yw, z1w - 0.03)),
                      ('WinFrameB', (x1w - x0w, 0.1, 0.06), (0, yw, z0w + 0.03)),
                      ('WinFrameL', (0.06, 0.1, z1w - z0w - 0.12), (x0w + 0.03, yw, (z0w + z1w) / 2)),
                      ('WinFrameR', (0.06, 0.1, z1w - z0w - 0.12), (x1w - 0.03, yw, (z0w + z1w) / 2)),
                      ('WinMullion', (0.05, 0.1, z1w - z0w - 0.12), (0, yw, (z0w + z1w) / 2))]:
    B(nm, size, loc, FR, bevel=0.008)
for side, (xa, xb) in enumerate(((x0w + 0.06, -0.025), (0.025, x1w - 0.06))):
    for k in range(9):           # nako louvres, tilted open
        z = z0w + 0.13 + k * 0.105
        B(f'Nako{side}_{k}', (xb - xa - 0.01, 0.1, 0.006), ((xa + xb) / 2, yw - 0.005, z), '#cfe6ef', bevel=0,
          rot=(math.radians(-18), 0, 0))
    for xx in (xa + 0.012, xb - 0.012):
        B(f'NakoRail{side}_{xx:.2f}', (0.015, 0.03, z1w - z0w - 0.14), (xx, yw - 0.02, (z0w + z1w) / 2), '#c9ced2', bevel=0.003)
for k in range(11):              # the grille just inside the wall face
    x = x0w + 0.1 + k * 0.14
    B(f'Grille{k}', (0.016, 0.016, z1w - z0w - 0.12), (x, YB + 0.04, (z0w + z1w) / 2), DARK, bevel=0.003)
for z in (z0w + 0.35, z1w - 0.35):
    B(f'GrilleH{z:.2f}', (x1w - x0w - 0.12, 0.016, 0.016), (0, YB + 0.04, z), DARK, bevel=0.003)
B('WinSill', (x1w - x0w + 0.2, 0.16, 0.03), (0, YB - 0.06, z0w - 0.01), FR, bevel=0.008)
for k, (x, kind) in enumerate(((-0.55, 'pandan'), (-0.25, 'leafy'), (0.5, 'pandan'))):
    kp.pot_plant(f'SillHerb{k}', (x, YB - 0.06, z0w + 0.005), kind=kind, seed=70 + k)
# curtains: two gathered panels on a rod with brackets, hanging either side of the window
rod_z = z1w + 0.12
T('CurtainRod', [(x0w - 0.27, YB - 0.08, rod_z), (x1w + 0.27, YB - 0.08, rod_z)], 0.012, '#8f6a48')
for x in (x0w - 0.23, x1w + 0.23):
    B(f'RodBracket{x:.2f}', (0.03, 0.08, 0.03), (x, YB - 0.04, rod_z), '#8f6a48', bevel=0.005)
for x in (x0w - 0.29, x1w + 0.29):
    dio.ball(f'RodFinial{x:.2f}', 0.025, (x, YB - 0.08, rod_z), '#8f6a48', segs=16)


def curtain(name, xa, xb, ztop, zbot, y, folds, amp, color):
    import bmesh
    me = bpy.data.meshes.new(name)
    bm = bmesh.new()
    n = folds * 8
    cols = []
    for i in range(n + 1):
        t = i / n
        x = xa + (xb - xa) * t
        dy = amp * math.sin(t * folds * math.tau)
        cols.append([bm.verts.new((x, y + dy, zbot)), bm.verts.new((x, y + dy, ztop))])
    for i in range(n):
        bm.faces.new([cols[i][0], cols[i + 1][0], cols[i + 1][1], cols[i][1]])
    bm.to_mesh(me); bm.free()
    o = bpy.data.objects.new(name, me)
    bpy.context.scene.collection.objects.link(o)
    s = o.modifiers.new('Thick', 'SOLIDIFY'); s.thickness = 0.008; s.offset = 0
    dio.select_only(o); bpy.ops.object.modifier_apply(modifier=s.name)
    dio.finish(o, color, bevel=0, angle=60)
    return o


for side, (xa, xb) in enumerate(((x0w - 0.2, x0w + 0.06), (x1w - 0.06, x1w + 0.2))):
    cu = curtain(f'Sway_Curtain{side}', xa, xb, rod_z - 0.02, z0w + 0.03, YB - 0.08, 3, 0.022, '#e98f7a')
    rings = [dio.torus(f'CurtainRing{side}_{k}', 0.018, 0.004, (xa + 0.02 + k * (xb - xa - 0.04) / 5, YB - 0.08, rod_z),
                       '#8f6a48', rot=(0, math.pi / 2, 0), segs=(12, 4)) for k in range(6)]
    dio.set_origin(cu, Vector(((xa + xb) / 2, YB - 0.08, rod_z)))
dio.join([o for o in bpy.data.objects if o.name.startswith('CurtainRing')], 'CurtainRings')

# ================================================================ counter: cabinets, top, sink, backsplash
CX0, CX1, CY0 = X0, 1.95, 1.6       # counter from the left wall to the fridge's gap; cabinet fronts at y 1.6
H('CounterCarcass', (CX0, CX1, (YB - CY0) / 2), (CX0, CX1, (YB - CY0) / 2), 0.1, CT - 0.04, CAB, yc=(CY0 + YB) / 2, bevel=0.005,
  cutters=[dio.cutter_box((0.76, 0.46, 0.4), (0, 1.9, 0.8))])
B('CounterKick', (CX1 - CX0, 0.02, 0.1), ((CX0 + CX1) / 2, CY0 + 0.06, 0.05), '#5f7f72', bevel=0.003)
n_units = 8
uw = (CX1 - CX0) / n_units
# A drawer over a door in each unit (v2, 10 Nov 2026: the handles sat across the corner of each door's raised panel).
# Each door is a slab with a raised frame (two stiles, two rails) round a flat panel; the doors are in pairs, and
# each door's bar handle is on its stile at the middle of the pair, clear of the panel. Drawer handles are centred.
FRAME, STILE = '#9cc6b5', 0.06
for k in range(n_units):
    cx = CX0 + uw * (k + 0.5)
    x0, x1 = cx - uw / 2 + 0.004, cx + uw / 2 - 0.004
    yf = CY0 - 0.02                                   # the door slab's front face
    H(f'CabDoor{k}', (x0, x1, 0.01), (x0, x1, 0.01), 0.12, 0.64, DOOR, yc=CY0 - 0.01, bevel=0.004, segments=2)
    for nm, xa, xb, za, zb in (('StileL', x0, x0 + STILE, 0.12, 0.64), ('StileR', x1 - STILE, x1, 0.12, 0.64),
                               ('RailB', x0 + STILE, x1 - STILE, 0.12, 0.12 + STILE),
                               ('RailT', x0 + STILE, x1 - STILE, 0.64 - STILE, 0.64)):
        H(f'Cab{nm}{k}', (xa, xb, 0.003), (xa, xb, 0.003), za, zb, FRAME, yc=yf - 0.003, bevel=0.002, segments=1)
    H(f'CabDrawer{k}', (x0, x1, 0.01), (x0, x1, 0.01), 0.655, 0.845, DOOR, yc=CY0 - 0.01, bevel=0.004, segments=2)
    H(f'CabDrawerLip{k}', (x0 + 0.02, x1 - 0.02, 0.002), (x0 + 0.02, x1 - 0.02, 0.002), 0.675, 0.825, FRAME, yc=yf - 0.002,
      bevel=0.002, segments=1)
    # the door's handle: on the stile next to its partner (even doors open at their right edge, odd at their left)
    hx = (x1 - STILE / 2) if k % 2 == 0 else (x0 + STILE / 2)
    T(f'CabHandleDoor{k}', [(hx, yf - 0.005, 0.40), (hx, yf - 0.034, 0.415), (hx, yf - 0.034, 0.565), (hx, yf - 0.005, 0.58)],
      0.007, HANDLE, smooth=True)
    T(f'CabHandleDrawer{k}', [(cx - 0.09, yf - 0.003, 0.75), (cx - 0.075, yf - 0.032, 0.75), (cx + 0.075, yf - 0.032, 0.75),
                              (cx + 0.09, yf - 0.003, 0.75)], 0.007, HANDLE, smooth=True)
# the top, with the sink cut out of it
top = H('CounterTop', (CX0, CX1 + 0.02, (YB - CY0 + 0.04) / 2), (CX0, CX1 + 0.02, (YB - CY0 + 0.04) / 2), CT - 0.04, CT, TOP,
        yc=(CY0 - 0.04 + YB) / 2, bevel=0.01, segments=2,
        cutters=[dio.cutter_box((0.7, 0.4, 0.2), (0, 1.9, CT))])
H('CounterEdge', (CX0, CX1 + 0.02, 0.006), (CX0, CX1 + 0.02, 0.006), CT - 0.04, CT, '#c9c2b4', yc=CY0 - 0.044, bevel=0.004)
basin = H('SinkBasin', (-0.36, 0.36, 0.21), (-0.36, 0.36, 0.21), 0.68, CT - 0.002, '#aab3b9', yc=1.9, bevel=0.01, segments=2,
          cutters=[dio.cutter_box((0.69, 0.39, 0.3), (0, 1.9, 0.84))])
H('SinkRim', (-0.375, 0.375, 0.225), (-0.375, 0.375, 0.225), CT, CT + 0.006, '#c4ccd1', yc=1.9, bevel=0.004,
  cutters=[dio.cutter_box((0.69, 0.39, 0.1), (0, 1.9, CT))])
L('SinkDrain', [(0, 0), (0.035, 0), (0.035, 0.004), (0, 0.004)], '#7c858c', loc=(0, 1.9, 0.695), segs=24)
kp.tap('Tap', (0, 2.13, CT + 0.006))
# backsplash tiles: from the counter to 1.6 m, round the window
splash = []
for ix in range(int((CX1 - CX0) / 0.15) + 1):
    for iz in range(5):
        x, z = CX0 + 0.075 + ix * 0.15, CT + 0.075 + iz * 0.15
        if x + 0.073 > CX1 or (x0w - 0.03 < x < x1w + 0.03 and z > z0w - 0.07) or z + 0.073 > 1.62:
            continue
        splash.append(B(f'Splash_{ix}_{iz}', (0.144, 0.008, 0.144), (x, YB - 0.004, z), '#e8f2ee' if (ix + iz) % 2 else '#d6e9e2',
                        bevel=0.003, segments=1, smooth=False))
dio.join(splash, 'Backsplash')

# ================================================================ left: stove, hood, upper cabinet, utensils, gas tank
SX = -1.75
kp.gas_stove('Stove', (SX, 1.9, CT))
kp.wok('Wok', (SX - 0.175, 1.91, CT + 0.148), rot=math.radians(200))
kp.pot('Pot', (SX + 0.175, 1.91, CT + 0.152), r=0.11, h=0.13)
H('Hood', (SX - 0.42, SX + 0.42, 0.2), (SX - 0.2, SX + 0.2, 0.2), 1.62, 1.86, '#c9ced2', yc=YB - 0.2, bevel=0.02, soft=True)
H('HoodChimney', (SX - 0.15, SX + 0.15, 0.12), (SX - 0.15, SX + 0.15, 0.12), 1.84, ZC, '#c9ced2', yc=YB - 0.12, bevel=0.01)
H('HoodLight', (SX - 0.3, SX + 0.3, 0.03), (SX - 0.3, SX + 0.3, 0.03), 1.612, 1.628, '#fff6dc', yc=YB - 0.25, mat='DIO_Glow', bevel=0.003)
for k, x in enumerate((SX - 0.1, SX + 0.1)):
    H(f'HoodBtn{k}', (x - 0.025, x + 0.025, 0.006), (x - 0.025, x + 0.025, 0.006), 1.76, 1.79, DARK, yc=YB - 0.403, bevel=0.002)
# upper cabinet on the left (two doors), with a rail of hanging utensils under it
UX0, UX1 = X0, SX - 0.5
H('UpperCab', (UX0, UX1, 0.17), (UX0, UX1, 0.17), 1.6, 2.35, CAB, yc=YB - 0.17, bevel=0.008)
for k in range(2):
    xa = UX0 + k * (UX1 - UX0) / 2
    xb = xa + (UX1 - UX0) / 2
    H(f'UpperDoor{k}', (xa + 0.004, xb - 0.004, 0.01), (xa + 0.004, xb - 0.004, 0.01), 1.61, 2.34, DOOR, yc=YB - 0.35, bevel=0.006,
      segments=2)
    hx = xb - 0.05 if k == 0 else xa + 0.05
    T(f'UpperHandle{k}', [(hx, YB - 0.36, 1.66), (hx, YB - 0.385, 1.67), (hx, YB - 0.385, 1.8), (hx, YB - 0.36, 1.81)], 0.007,
      HANDLE, smooth=True)
T('UtensilRail', [(UX0 + 0.12, YB - 0.06, 1.52), (UX1 - 0.12, YB - 0.06, 1.52)], 0.008, HANDLE)
for x in (UX0 + 0.12, UX1 - 0.12):
    B(f'RailBracket{x:.2f}', (0.02, 0.06, 0.02), (x, YB - 0.03, 1.52), HANDLE, bevel=0.003)
for k, x in enumerate([UX0 + 0.22 + j * 0.13 for j in range(4)]):
    dio.torus(f'Hook{k}', 0.012, 0.0025, (x, YB - 0.06, 1.51), HANDLE, rot=(0, math.pi / 2, 0), segs=(12, 4))
    if k % 2 == 0:
        kp.ladle(f'Ladle{k}', (x, YB - 0.06, 1.505), color='#b9c1c7')
    else:
        kp.spatula(f'Sudip{k}', (x, YB - 0.06, 1.505))
# jars, bottles and a chopping board on the counter
for k, (x, fill, lid, r, h) in enumerate(((-2.85, '#f2efe6', '#d0543c', 0.055, 0.17), (-2.72, '#c98d5b', '#3a4148', 0.05, 0.15),
                                         (-2.6, '#e8c35a', '#2f8a57', 0.045, 0.13))):
    kp.jar(f'Jar{k}', (x, 1.98, CT), r=r, h=h, fill=fill, lid=lid)
kp.bottle('Kicap', (-2.42, 2.1, CT), color='#3b2416', cap='#d0402f', label='#e8c35a')
kp.bottle('Oil', (-2.33, 2.06, CT), color='#e3b54a', cap='#2f8a57', label='#f7f4ec', h=0.27, r=0.04)
kp.chopping_board('Board', (-0.85, 1.85, CT), rot=math.radians(-15))
for k in range(3):
    kp.onion(f'Onion{k}', (-0.95 + k * 0.07, 1.82 + (k % 2) * 0.04, CT + 0.05))
for k in range(3):
    kp.chilli(f'Chilli{k}', (-0.76 + k * 0.012, 1.8 + k * 0.03, CT + 0.05), rot=0.4 * k)
# the gas tank on the floor, its hose over the counter's edge into the stove
kp.gas_tank('GasTank', (-2.6, 1.3, 0))
T('GasHose', [(-2.6, 1.3, 0.63), (-2.53, 1.4, 0.83), (-2.46, 1.53, CT + 0.02), (-2.36, 1.63, CT + 0.011),
              (-2.22, 1.74, CT + 0.011), (-2.118, 1.82, CT + 0.045)], 0.01, '#d9822b', smooth=True)

# ================================================================ right: dish rack, rice cooker, air pot, shelves, fridge
kp.dish_rack('DishRack', (0.7, 1.9, CT))
kp.rice_cooker('RiceCooker', (1.2, 1.95, CT))
kp.airpot('AirPot', (1.65, 1.98, CT))
for k, z in enumerate((1.5, 1.9)):
    B(f'Shelf{k}', (0.8, 0.23, 0.03), (1.5, YB - 0.125, z), WOOD, bevel=0.006)
    for x in (1.15, 1.85):
        B(f'ShelfBracketV{k}_{x}', (0.025, 0.012, 0.16), (x, YB - 0.0145, z - 0.095), DARK, bevel=0.002)
        B(f'ShelfBracketH{k}_{x}', (0.025, 0.19, 0.012), (x, YB - 0.114, z - 0.021), DARK, bevel=0.002)
        T(f'ShelfBrace{k}_{x}', [(x, YB - 0.016, z - 0.16), (x, YB - 0.17, z - 0.026)], 0.006, DARK)
zs = 1.515
for k, (x, fill, lid) in enumerate(((1.17, '#f2efe6', '#2f62b8'), (1.29, '#9b4f73', '#e8c35a'), (1.41, '#d9a35b', '#d0543c'))):
    kp.jar(f'ShelfJar{k}', (x, YB - 0.12, zs), r=0.045, h=0.13, fill=fill, lid=lid)
for k in range(3):
    kp.bowl(f'ShelfBowl{k}', (1.6, YB - 0.12, zs + k * 0.035), r=0.075 - k * 0.006, color=['#f7f4ec', '#bfe0d8', '#f7f4ec'][k])
kp.mug('ShelfMug', (1.78, YB - 0.12, zs), color='#e98f7a')
zs = 1.915
for k in range(4):
    kp.plate(f'ShelfPlate{k}', (1.24, YB - 0.045 - k * 0.014, zs + 0.11), r=0.11, color=['#f7f4ec', '#bfe0d8'][k % 2],
             tilt=(math.radians(-80), 0, 0))
kp.airpot('ShelfThermos', (1.55, YB - 0.12, zs), color='#e98f7a')
kp.pot_plant('ShelfPlant', (1.79, YB - 0.12, zs), kind='leafy', seed=171)
kp.fridge('Fridge', (2.48, 1.84, 0))
kp.microwave('Microwave', (2.46, 1.86, 1.72))
kp.wall_clock('Clock', (0, YB, 2.64))

# ================================================================ left wall: the back door with a grille gate, calendar, broom
DY0, DY1 = DOORY
for nm, size, loc in [('DoorFrameF', (0.27, 0.07, 2.03), (X0 - WT / 2, DY0 + 0.036, 1.015)),
                      ('DoorFrameB', (0.27, 0.07, 2.03), (X0 - WT / 2, DY1 - 0.036, 1.015)),
                      ('DoorFrameT', (0.27, DY1 - DY0 - 0.002, 0.07), (X0 - WT / 2, (DY0 + DY1) / 2, 2.065))]:
    B(nm, size, loc, '#6b4b34', bevel=0.008)
B('DoorStep', (0.3, DY1 - DY0 - 0.14, 0.03), (X0 - WT / 2, (DY0 + DY1) / 2, 0.015), '#b8a587', bevel=0.005)
gy0, gy1 = DY0 + 0.07, DY1 - 0.07
for nm, size, loc in [('GateF', (0.03, 0.03, 2.0), (X0 - 0.2, gy0 + 0.015, 1.03)), ('GateB', (0.03, 0.03, 2.0), (X0 - 0.2, gy1 - 0.015, 1.03)),
                      ('GateT', (0.03, gy1 - gy0, 0.03), (X0 - 0.2, (gy0 + gy1) / 2, 2.035)),
                      ('GateBot', (0.03, gy1 - gy0, 0.03), (X0 - 0.2, (gy0 + gy1) / 2, 0.045)),
                      ('GateMid', (0.03, gy1 - gy0, 0.03), (X0 - 0.2, (gy0 + gy1) / 2, 1.0))]:
    B(nm, size, loc, '#f4f1ea', bevel=0.004)
for k in range(6):
    y = gy0 + 0.1 + k * (gy1 - gy0 - 0.2) / 5
    B(f'GateBar{k}', (0.018, 0.018, 1.96), (X0 - 0.2, y, 1.04), '#f4f1ea', bevel=0.003)
for k in range(4):             # a row of curls in the middle band
    y = gy0 + 0.13 + k * 0.17
    dio.torus(f'GateCurl{k}', 0.06, 0.007, (X0 - 0.2, y, 1.12), '#f4f1ea', rot=(0, math.pi / 2, 0), segs=(20, 6))
B('GateLock', (0.05, 0.08, 0.1), (X0 - 0.175, gy0 + 0.06, 1.0), '#c9a14a', bevel=0.008)
# the wooden door swung open against the wall, hinged at the front of the opening
door = H('BackDoor', (-0.02, 0.02, 0.43), (-0.02, 0.02, 0.43), 0.02, 2.04, '#8a5f3f', bevel=0.008)
for j, (z0, z1) in enumerate(((0.15, 0.95), (1.1, 1.9))):
    H(f'BackDoorPanel{j}', (0.02, 0.028, 0.3), (0.02, 0.028, 0.3), z0, z1, '#9a6c49', bevel=0.006)
dio.ball('BackDoorKnob', 0.03, (0.05, -0.36, 1.0), '#e8c35a', segs=16)
door_parts = [o for o in bpy.data.objects if o.name.startswith(('BackDoorPanel', 'BackDoorKnob'))] + [door]
d = dio.join([door] + [o for o in door_parts if o is not door], 'BackDoor')
dio.set_origin(d, Vector((0, 0, 0)))
d.location = (X0 + 0.04, DY0 - 0.44, 0)
B('DoorMat', (0.8, 0.5, 0.012), (X0 + 0.45, (DY0 + DY1) / 2, 0.006), '#7fae9e', bevel=0.003)
for k in range(4):
    B(f'DoorMatStripe{k}', (0.78, 0.04, 0.0135), (X0 + 0.45, DY0 + 0.3 + k * 0.12, 0.00775), '#f7f4ec', bevel=0)
B('LightSwitch', (0.012, 0.08, 0.12), (X0 + 0.006, DY0 - 1.0, 1.35), '#f7f4ec', bevel=0.003)
# a calendar on a nail between the door and the counter
B('CalendarBack', (0.006, 0.32, 0.46), (X0 + 0.003, 1.28, 1.55), '#f7f4ec', bevel=0.002)
B('CalendarHead', (0.008, 0.33, 0.12), (X0 + 0.005, 1.28, 1.83), '#d0402f', bevel=0.002)
B('CalendarPhoto', (0.004, 0.28, 0.16), (X0 + 0.008, 1.28, 1.68), '#7fb8d6', bevel=0)
for r in range(4):
    for c in range(6):
        B(f'CalDay{r}_{c}', (0.008, 0.035, 0.03), (X0 + 0.0045, 1.16 + c * 0.047, 1.55 - r * 0.045), '#cfc8bb', bevel=0)
C('CalendarNail', 0.006, 0.02, (X0 + 0.01, 1.28, 1.91), DARK, verts=8, rot=(0, math.pi / 2, 0), bevel=0)
# ================================================================ right wall: dining table with a food cover, stools, picture
TX0, TX1, TY0, TY1, TZ = 2.15, 2.95, -0.2, 1.0, 0.76
H('TableTop', (TX0, TX1, (TY1 - TY0) / 2), (TX0, TX1, (TY1 - TY0) / 2), TZ - 0.03, TZ, '#e9dfc9', yc=(TY0 + TY1) / 2, bevel=0.006)
H('TableEdge', (TX0 - 0.006, TX1 + 0.006, (TY1 - TY0) / 2 + 0.006), (TX0 - 0.006, TX1 + 0.006, (TY1 - TY0) / 2 + 0.006),
  TZ - 0.027, TZ - 0.004, '#c4ccd1', yc=(TY0 + TY1) / 2, bevel=0.003)
H('TableApron', (TX0 + 0.05, TX1 - 0.05, (TY1 - TY0) / 2 - 0.05), (TX0 + 0.05, TX1 - 0.05, (TY1 - TY0) / 2 - 0.05),
  TZ - 0.11, TZ - 0.03, '#d8ccb3', yc=(TY0 + TY1) / 2, bevel=0.004)
for x in (TX0 + 0.07, TX1 - 0.07):
    for y in (TY0 + 0.07, TY1 - 0.07):
        dio.limb(f'TableLeg{x:.2f}_{y:.2f}', (x, y, 0), (x, y, TZ - 0.03), 0.018, 0.024, '#c4ccd1', verts=16)
        L(f'TableFoot{x:.2f}_{y:.2f}', [(0, 0), (0.022, 0), (0.022, 0.01), (0, 0.01)], DARK, loc=(x, y, 0), segs=12)
kp.tudung_saji('TudungSaji', (2.55, 0.35, TZ))
kp.glass('Glass0', (2.3, -0.05, TZ), drink='#b5835a')
kp.glass('Glass1', (2.42, -0.08, TZ), drink='#f2d36b')
L('Jug', [(0, 0), (0.06, 0), (0.068, 0.02), (0.07, 0.18), (0.066, 0.2), (0, 0.2)], '#f2d36b', loc=(2.75, 0.85, TZ), segs=28)
T('JugHandle', [(2.82, 0.85, 0.92), (2.86, 0.85, 0.9), (2.86, 0.85, 0.83), (2.82, 0.85, 0.81)], 0.008, '#f2d36b', smooth=True)
kp.stool('Stool0', (2.5, -0.55, 0))
kp.stool('Stool1', (1.8, 0.45, 0), rot=0.4)
B('PictureFrame', (0.03, 0.7, 0.5), (X1 - 0.015, 0.4, 1.65), '#6b4b34', bevel=0.008)
B('PictureArt', (0.01, 0.6, 0.4), (X1 - 0.031, 0.4, 1.65), '#9fcbe0', bevel=0)
# a raised moulding round the picture (10 Nov 2026), so the picture (and a photo panel) sits inside a real frame
for nm, (dy, dz, sy, sz) in (('L', (-0.325, 0, 0.05, 0.5)), ('R', (0.325, 0, 0.05, 0.5)), ('B', (0, -0.225, 0.6, 0.05)),
                             ('T', (0, 0.225, 0.6, 0.05))):
    B(f'PictureRim{nm}', (0.03, sy, sz), (X1 - 0.044, 0.4 + dy, 1.65 + dz), '#7d5a3f', bevel=0.006)
L('PictureSun', [(0, 0), (0.05, 0), (0.05, 0.004), (0, 0.004)], '#f2d36b', loc=(X1 - 0.036, 0.6, 1.75),
  rot=(0, -math.pi / 2, 0), segs=20)
for k, (y, hw, h, c) in enumerate(((0.25, 0.13, 0.14, '#5aa848'), (0.43, 0.15, 0.2, '#4f9a52'), (0.6, 0.09, 0.12, '#6fae4f'))):
    H(f'PictureHill{k}', (X1 - 0.04 - 0.003 * k, X1 - 0.034 - 0.003 * k, hw), (X1 - 0.04 - 0.003 * k, X1 - 0.034 - 0.003 * k, 0.02), 1.46, 1.46 + h, c, yc=y, bevel=0)
# A flat panel with UVs just in front of the painted landscape (10 Nov 2026): Unity shows it only when an image is set
# for the kitchen (Sandbox -> Visual Effects -> Kitchen: the picture in the frame), cropped to the panel's shape.
dio.photo_panel('Photo_Picture', 0.6, 0.4, (X1 - 0.05, 0.4, 1.65), (-1, 0, 0))

# floor: a rug at the sink and a pail by the counter's end (the rice sack went on 10 Nov 2026: it read as a white gas
# cylinder next to the red one)
H('Rug', (-0.6, 0.6, 0.35), (-0.6, 0.6, 0.35), 0.0, 0.012, '#e98f7a', yc=1.15, bevel=0.004)
for k in range(5):
    B(f'RugStripe{k}', (1.18, 0.05, 0.013), (0, 0.86 + k * 0.145, 0.0075), '#f7f4ec' if k % 2 else '#e8c35a', bevel=0)
kp.bucket('Pail', (1.72, 1.3, 0), color='#2f62b8')

# ================================================================ outside: porch, garden, laundry, plants, palms, sky
GZ = -0.35
B('Garden', (90, 80, 0.2), (0, 30, GZ - 0.1), '#86b866', bevel=0)
B('Porch', (2.6, 6.0, 0.2), (X0 - WT - 1.3, 0.5, GZ + 0.1 - 0.01), '#cfc6b4', bevel=0.02)
B('PorchStep', (0.6, 1.4, 0.1), (X0 - WT - 2.9, 0.5, GZ + 0.05), '#c2b8a4', bevel=0.015)
for k, (x, y, kind) in enumerate(((-3.8, 1.6, 'pandan'), (-3.6, -0.6, 'leafy'), (-4.9, 2.6, 'pandan'))):
    kp.pot_plant(f'PorchPlant{k}', (x, y, GZ + 0.19), kind=kind, size=3.2, pot='#b8603e', seed=90 + k)
# laundry on a line between two poles, seen through the gate
T('LinePoleA', [(-6.0, -0.6, GZ), (-6.0, -0.6, GZ + 2.1)], 0.03, '#c4ccd1')
T('LinePoleB', [(-8.2, 3.8, GZ), (-8.2, 3.8, GZ + 2.1)], 0.03, '#c4ccd1')
T('Line', [(-6.0, -0.6, GZ + 1.98), (-8.2, 3.8, GZ + 1.98)], 0.006, '#e9e6df')
for k, (t, c, w, h) in enumerate(((0.15, '#f2d36b', 0.5, 0.6), (0.35, '#7fae9e', 0.6, 0.45), (0.55, '#f7f4ec', 0.45, 0.7),
                                  (0.75, '#e98f7a', 0.55, 0.5))):
    px, py = -6.0 + (-2.2) * t, -0.6 + 4.4 * t
    cl = B(f'Sway_Laundry{k}', (w, 0.03, h), (px, py, GZ + 1.98 - h / 2), c, bevel=0.01, rot=(0, 0, math.atan2(4.4, -2.2)))
    dio.set_origin(cl, Vector((px, py, GZ + 1.98)))
for k in range(28):
    x = -14 + k * 1.0
    B(f'Fence{k}', (0.16, 0.06, 1.5), (x, 11.0, GZ + 0.75), '#b88a5f' if k % 2 else '#a97d55', bevel=0.01)
B('FenceRail', (28, 0.05, 0.08), (0, 11.04, GZ + 1.1), '#8f6a48', bevel=0)
dio.grass('Grass', [(-16.0, 2.6, 16.0, 10.8), (-16.0, -6.0, X0 - WT - 2.75, 2.6)], 2200, GZ - 0.002, seed=7, height=(0.18, 0.4),
          exclude=[(-6.6, -0.4, -5.8, 1.4)])
dio.banana('BananaL', (-1.4, 6.2, GZ), height=2.7, seed=1)
dio.banana('BananaR', (1.6, 7.6, GZ), height=3.1, seed=2)
dio.banana('BananaM', (0.2, 9.2, GZ), height=2.9, seed=3)
dio.banana('BananaD', (-7.2, 6.0, GZ), height=2.8, seed=4)
dio.palm('PalmL', (-9.0, 15.0, GZ), height=10.0, seed=2)
dio.palm('PalmR', (6.5, 17.0, GZ), height=11.0, seed=5)
dio.palm('PalmBack', (1.5, 23.0, GZ), height=9.5, seed=7)
dio.tree('TreeBackL', (-15.0, 20.0, GZ), height=8, spread=4, seed=3)
dio.tree('TreeBackR', (14.0, 19.0, GZ), height=8.5, spread=4, seed=9, leaf='#5aa055', leaf2='#478c48')
B('NeighbourWall', (10, 6, 3.4), (-3.0, 27.0, GZ + 1.7), '#e9d9bd', bevel=0.05)
dio.prism('NeighbourRoof', 11.0, 7.0, 2.4, (-3.0, 27.0, GZ + 3.4), '#b4563c')
for k, (x, y) in enumerate([(-4.5, 8.8), (4.5, 9.4), (-1.0, 10.0)]):
    dio.blob(f'GardenBush{k}', 0.7, (x, y, GZ + 0.35), '#4f9a52', subdiv=2, noise=0.18, seed=130 + k, scale=(1.4, 1, 0.9))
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
dio.camera((0, -4.6, 1.55), (0, YB, 1.22), lens=24)
dio.preview_light()
bpy.ops.wm.save_as_mainfile(filepath=r"D:/Recreo/Recreo/BlenderSource/Dioramas/Diorama_Kitchen.blend")
dio.checks()
print('triangles', dio.triangles(), 'objects', len(bpy.data.objects))
