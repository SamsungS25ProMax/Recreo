"""Builds Diorama_Practice (the tutorial's practice room, D81, 1 Dec 2026).

The developer: "Let's make a tutorial level including simple environment for tutorial. No need for diorama", then "Add
a door that lead to town after tutorial", "Make sure asset is detailed even if this is a pixel-looking game" and
"you're allowed to import asset from sketchfab or polyhaven". So: one small, plain room (not a full diorama like the
town or the levels), but every object in it detailed, connected and resting on something (PROMPT_dioramas.md rules):
a community recycling centre's briefing room ("Bilik Latihan"), seen from the back like the kitchen.

Run inside Blender through the Blender MCP:
    exec(open(r"D:/Recreo/Recreo/BlenderSource/Dioramas/build_practice_room.py").read())
then import the Poly Haven props and run place_imported() (see the bottom of this file), then dio.export('Practice').

Layout (metres; x right, y away from the camera, z up; the floor's top is z = 0):
- the back wall: a window on the left (garden and street outside), a whiteboard in the middle with the four bins drawn
  on it and the recycling arrows, a wall clock above it, and on the right THE DOOR to the town: Hinge_Door (its origin
  on the hinge, so Unity swings it open) in Mark_Doorway (the frame; Unity lays the tutorial's door button over it), a
  green sign with an arrow above it and a doormat in front;
- sage tongue-and-groove panelling below a chair rail, cream walls above, a plank floor;
- props from this project's kits (potted plants, a cardboard box with paper, a bottle crate, tube lights, a wall clock)
  and from Poly Haven (a painted cabinet under the window, painted shelves by the door; CC0), their texture colours
  baked into vertex colours, as the Diorama shader reads no textures;
- outside the door and window: a pavement, a kerb, shophouses and trees, lit like the town, so the open door shows
  daylight.
The bottom quarter of the picture is calm floor: the bins stand there in the game."""
import bpy, math, random, sys, importlib.util
from mathutils import Vector


def load(n):
    spec = importlib.util.spec_from_file_location('dio' if n == 'dio_kit' else n,
                                                  rf"D:/Recreo/Recreo/BlenderSource/Dioramas/{n}.py")
    m = importlib.util.module_from_spec(spec); sys.modules[spec.name] = m; spec.loader.exec_module(m)
    return m


dio = load('dio_kit')
kp = load('kitchen_props')
mp = load('menu_props')
yp = load('yard_props')
B, C, H, T, L = dio.box, dio.cyl, dio.hull, dio.tube, dio.lathe
rnd = random.Random(81)

WALL = '#f2e8d2'
PANEL = '#8fb3a0'                  # sage tongue-and-groove
PANEL_DARK = '#7a9f8c'
RAIL = '#e9e1cc'
WOOD = '#a8774f'
X0, X1 = -3.4, 3.4                 # inner faces of the side walls
YB = 2.4                           # inner face of the back wall
ZC = 3.0                           # ceiling
WT = 0.22                          # wall thickness
FRONT = -6.5                       # the walls run past the camera
WIN = (-2.95, -1.35, 1.25, 2.35)   # back window: x0, x1, z0, z1
DOOR = (1.75, 2.65, 2.1)           # back door opening: x0, x1, height
GZ = -0.06                         # the outside ground


def wall_box(name, x0, x1, y0, y1, z0, z1, color=WALL):
    return B(name, (x1 - x0, y1 - y0, z1 - z0), ((x0 + x1) / 2, (y0 + y1) / 2, (z0 + z1) / 2), color, bevel=0)


def build():
    dio.clear_scene()
    shell()
    door()
    window()
    whiteboard()
    wall_dressing()
    furniture()
    outside()
    # The room's shell casts no shadows (DIO_NoShadow), so the ceiling doesn't put the whole room in shade.
    for o in bpy.data.objects:
        if o.type == 'MESH' and o.name.startswith(('WallBack', 'WallSide', 'Ceiling', 'Cornice')):
            o.data.materials.clear()
            o.data.materials.append(dio.material('DIO_NoShadow'))
    dio.camera((0, -4.9, 1.62), (0.15, YB, 1.3), lens=24)
    dio.preview_light()
    bpy.ops.wm.save_as_mainfile(filepath=r"D:/Recreo/Recreo/BlenderSource/Dioramas/Diorama_Practice.blend")
    print('triangles', dio.triangles(), 'objects', len(bpy.data.objects))


# ================================================================ the room's shell
def shell():
    B('Subfloor', (X1 - X0 + 2 * WT, YB - FRONT + WT, 0.3), (0, (YB + FRONT) / 2, -0.162), '#6e5038', bevel=0)
    # planks along the depth, staggered joints, three warm tones; a 4 mm gap between them shows the subfloor
    planks = []
    w = 0.17
    n = int((X1 - X0) / w)
    tones = ('#b98a5e', '#a97b52', '#c49766', '#b0835a')
    for i in range(n):
        x = X0 + (i + 0.5) * w
        y = FRONT + rnd.uniform(0.2, 1.6)
        ys = [FRONT]
        while y < YB:
            ys.append(y)
            y += rnd.uniform(1.4, 2.4)
        ys.append(YB)
        for k in range(len(ys) - 1):
            a, b = ys[k] + 0.002, ys[k + 1] - 0.002
            if b - a < 0.05:
                continue
            planks.append(B(f'Plank_{i}_{k}', (w - 0.004, b - a, 0.012), (x, (a + b) / 2, -0.006),
                            tones[(i * 3 + k) % len(tones)], bevel=0.002, segments=1, smooth=False))
    dio.join(planks, 'FloorPlanks')

    x0w, x1w, z0w, z1w = WIN
    d0, d1, dh = DOOR
    wall_box('WallBack_L', X0 - WT, x0w, YB, YB + WT, 0, ZC)
    wall_box('WallBack_WinLow', x0w, x1w, YB, YB + WT, 0, z0w)
    wall_box('WallBack_WinHigh', x0w, x1w, YB, YB + WT, z1w, ZC)
    wall_box('WallBack_Mid', x1w, d0, YB, YB + WT, 0, ZC)
    wall_box('WallBack_DoorTop', d0, d1, YB, YB + WT, dh, ZC)
    wall_box('WallBack_R', d1, X1 + WT, YB, YB + WT, 0, ZC)
    wall_box('WallSide_L', X0 - WT, X0, FRONT, YB, 0, ZC)
    wall_box('WallSide_R', X1, X1 + WT, FRONT, YB, 0, ZC)
    wall_box('Ceiling', X0 - WT, X1 + WT, FRONT, YB + WT, ZC, ZC + 0.15, '#f6f1e6')
    B('CorniceBack', (X1 - X0, 0.06, 0.06), (0, YB - 0.03, ZC - 0.03), '#ece3d0', bevel=0.012)
    for s, x in ((-1, X0), (1, X1)):
        B(f'CorniceSide{s}', (0.06, YB - FRONT - 0.06, 0.06), (x - s * 0.03, (YB - 0.06 + FRONT) / 2, ZC - 0.03), '#ece3d0',
          bevel=0.012)
    panelling()


def _strips(name, x0, x1, y, z0, z1, axis='x', facing=-1):
    """Tongue-and-groove boards: 9 cm strips with a 3 mm groove, standing on the floor against a wall."""
    strips = []
    span = x1 - x0
    count = max(1, int(span / 0.09))
    step = span / count
    for k in range(count):
        c = x0 + (k + 0.5) * step
        colour = PANEL if k % 5 else PANEL_DARK
        if axis == 'x':
            strips.append(B(f'{name}_{k}', (step - 0.003, 0.014, z1 - z0), (c, y + facing * 0.007, (z0 + z1) / 2), colour,
                            bevel=0.002, segments=1, smooth=False))
        else:
            strips.append(B(f'{name}_{k}', (0.014, step - 0.003, z1 - z0), (y + facing * 0.007, c, (z0 + z1) / 2), colour,
                            bevel=0.002, segments=1, smooth=False))
    return dio.join(strips, name)


def panelling():
    x0w, x1w, _, _ = WIN
    d0, d1, _ = DOOR
    top = 1.0
    _strips('PanelBack_L', X0, d0 - 0.09, YB, 0.1, top)
    _strips('PanelBack_R', d1 + 0.09, X1, YB, 0.1, top)
    # the side walls' boards stop at the back wall's boards (no overlap in the corners)
    _strips('PanelSide_L', -1.5, YB - 0.014, X0, 0.1, top, axis='y', facing=1)
    _strips('PanelSide_R', -1.5, YB - 0.014, X1, 0.1, top, axis='y', facing=-1)
    # skirting and chair rail (a moulded cap) round the three walls
    for nm, z, h, d, c in (('Skirting', 0.05, 0.1, 0.022, '#e7dec8'), ('Rail', top + 0.025, 0.05, 0.03, RAIL)):
        B(f'{nm}Back_L', (d0 - 0.09 - X0, d, h), ((X0 + d0 - 0.09) / 2, YB - d / 2, z), c, bevel=0.006)
        B(f'{nm}Back_R', (X1 - d1 - 0.09, d, h), ((d1 + 0.09 + X1) / 2, YB - d / 2, z), c, bevel=0.006)
        B(f'{nm}Side_L', (d, YB - d + 1.5, h), (X0 + d / 2, (YB - d - 1.5) / 2, z), c, bevel=0.006)
        B(f'{nm}Side_R', (d, YB - d + 1.5, h), (X1 - d / 2, (YB - d - 1.5) / 2, z), c, bevel=0.006)


# ================================================================ the door to the town (moves in Unity)
def door():
    d0, d1, dh = DOOR
    dw = d1 - d0
    # the frame: a lining in the opening and a moulded architrave on the room's side (Mark_Doorway)
    parts = [B('Frame_LiningL', (0.03, WT, dh), (d0 + 0.015, YB + WT / 2, dh / 2), '#f4efe2', bevel=0.004),
             B('Frame_LiningR', (0.03, WT, dh), (d1 - 0.015, YB + WT / 2, dh / 2), '#f4efe2', bevel=0.004),
             B('Frame_LiningTop', (dw - 0.06, WT, 0.03), ((d0 + d1) / 2, YB + WT / 2, dh - 0.015), '#f4efe2', bevel=0.004)]
    # the side architraves stop under the head piece (no overlapping faces in the corners: asset-qa)
    for nm, size, loc in (('ArchL', (0.09, 0.025, dh), (d0 - 0.045, YB - 0.0125, dh / 2)),
                          ('ArchR', (0.09, 0.025, dh), (d1 + 0.045, YB - 0.0125, dh / 2)),
                          ('ArchTop', (dw + 0.18, 0.03, 0.1), ((d0 + d1) / 2, YB - 0.015, dh + 0.05))):
        parts.append(B('Frame_' + nm, size, loc, '#f7f3ea', bevel=0.008))
    parts.append(B('Frame_Stop', (dw - 0.06, 0.012, 0.012), ((d0 + d1) / 2, YB + 0.058, dh - 0.036), '#ece5d4', bevel=0))
    parts.append(B('Frame_Threshold', (dw - 0.06, WT, 0.012), ((d0 + d1) / 2, YB + WT / 2, 0.006), '#9a7350', bevel=0.003))
    dio.join(parts, 'Mark_Doorway', apply=True)

    # the leaf: a four-panel door in green gloss with a glass vision panel, a lever handle, hinges and a kick plate;
    # 4 cm thick, closed in the opening's room side; it swings into the room round its right edge (the hinge)
    # the leaf fits between the 3 cm linings with a 1 cm gap each side (clash_report: no overlap with the frame)
    lw, lh, t = dw - 0.08, dh - 0.05, 0.04
    cx, y = (d0 + d1) / 2, YB + 0.03
    green, green_dark = '#2f6b55', '#28604b'
    leaf = [B('Door_Slab', (lw, t, lh), (cx, y, lh / 2 + 0.016), green, bevel=0.006)]   # 4 mm above the threshold's top
    # raised panels (two low, two high) with a moulding round each
    for i, (zc, ph) in enumerate(((0.47, 0.6), (1.18, 0.62))):   # the lower panels clear the kick plate
        for j, s in enumerate((-1, 1)):
            px = cx + s * lw * 0.2
            pw = lw * 0.3                        # leaves a 7 cm lock stile for the handle (asset-qa: no overlap)
            leaf.append(B(f'Door_Panel{i}{j}', (pw, 0.012, ph), (px, y - t / 2 - 0.004, zc), green_dark, bevel=0.01, segments=2))
            for nm, sz, off in (('T', (pw + 0.04, 0.008, 0.02), (0, ph / 2 + 0.01)), ('B', (pw + 0.04, 0.008, 0.02), (0, -ph / 2 - 0.01)),
                                ('L', (0.02, 0.008, ph), (-pw / 2 - 0.01, 0)), ('R', (0.02, 0.008, ph), (pw / 2 + 0.01, 0))):
                leaf.append(B(f'Door_Mould{i}{j}{nm}', sz, (px + off[0], y - t / 2 - 0.004, zc + off[1]), '#3a7a62', bevel=0.003))
    # the vision panel: frosted daylight glass in a bead
    gz = 1.78
    leaf.append(B('Door_Glass', (lw * 0.55, 0.01, 0.34), (cx, y - t / 2 - 0.002, gz), '#cfe6ee', bevel=0, mat='DIO_Glow'))
    for nm, sz, off in (('T', (lw * 0.55 + 0.04, 0.014, 0.02), (0, 0.18)), ('B', (lw * 0.55 + 0.04, 0.014, 0.02), (0, -0.18)),
                        ('L', (0.02, 0.014, 0.34), (-lw * 0.275 - 0.01, 0)), ('R', (0.02, 0.014, 0.34), (lw * 0.275 + 0.01, 0))):
        leaf.append(B(f'Door_Bead{nm}', sz, (cx + off[0], y - t / 2 - 0.007, gz + off[1]), '#e9e4d6', bevel=0.003))
    # lever handle and rose on the latch side (left), a key escutcheon under it
    hx = cx - lw / 2 + 0.06
    leaf.append(C('Door_Rose', 0.028, 0.012, (hx, y - t / 2 - 0.006, 1.02), '#c9cfd4', verts=24, rot=(math.pi / 2, 0, 0)))
    # the lever starts inside the rose (its end cap hidden) and bends round a rounded corner
    leaf.append(T('Door_Lever', dio.rounded([(hx, y - t / 2 - 0.008, 1.02), (hx, y - t / 2 - 0.06, 1.02),
                                             (hx + 0.12, y - t / 2 - 0.066, 1.02)], 0.02), 0.009, '#c9cfd4', caps=False))
    leaf.append(dio.ball('Door_LeverEnd', 0.0095, (hx + 0.12, y - t / 2 - 0.066, 1.02), '#c9cfd4', segs=16))
    leaf.append(B('Door_Escutcheon', (0.03, 0.006, 0.06), (hx, y - t / 2 - 0.003, 0.9), '#c9cfd4', bevel=0.003))
    leaf.append(B('Door_Kick', (lw - 0.06, 0.004, 0.12), (cx, y - t / 2 - 0.002, 0.08), '#b9c0c6', bevel=0.002))
    he = cx + lw / 2                      # the leaf's hinge edge
    for k, zh in enumerate((0.22, 1.05, 1.88)):
        leaf.append(C(f'Door_Hinge{k}', 0.008, 0.1, (he, y - t / 2, zh), '#9aa3aa', verts=12, bevel=0.002))
    hinge = Vector((he, y - t / 2, 0.0))
    o = dio.join(leaf, 'Hinge_Door', apply=True)
    # the bevels on tiny parts leave doubled and collapsed corners (asset-qa warnings): merged and dissolved
    import bmesh
    bm = bmesh.new(); bm.from_mesh(o.data)
    bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=0.0001)
    bmesh.ops.dissolve_degenerate(bm, edges=bm.edges, dist=0.0001)
    bm.to_mesh(o.data); bm.free()
    dio.set_origin(o, hinge)

    # the sign above the door: green, a white arrow out and a little row of shophouses (the town), no words
    sx, sz = (d0 + d1) / 2, dh + 0.3
    B('DoorSign_Back', (0.5, 0.03, 0.2), (sx, YB - 0.015, sz), '#1f8a4c', bevel=0.012)
    yp.flat_shapes('DoorSign_Arrow', [[(sx - 0.2, sz - 0.018), (sx - 0.06, sz - 0.018), (sx - 0.06, sz + 0.018), (sx - 0.2, sz + 0.018)],
                                      [(sx - 0.06, sz - 0.05), (sx + 0.0, sz), (sx - 0.06, sz + 0.05)]],
                   YB - 0.031, '#fbf8f0')
    houses = []
    for k in range(3):
        hx0 = sx + 0.04 + k * 0.05
        houses.append([(hx0, sz - 0.06), (hx0 + 0.044, sz - 0.06), (hx0 + 0.044, sz + 0.03), (hx0, sz + 0.03)])
        houses.append([(hx0 - 0.004, sz + 0.03), (hx0 + 0.048, sz + 0.03), (hx0 + 0.022, sz + 0.06)])
    yp.flat_shapes('DoorSign_Town', houses, YB - 0.031, '#fbf8f0')
    # a coir doormat with a woven border
    mx = (d0 + d1) / 2
    B('DoorMat', (0.84, 0.56, 0.014), (mx, YB - 0.34, 0.007), '#9c7448', bevel=0.004)
    B('DoorMat_Inner', (0.7, 0.42, 0.004), (mx, YB - 0.34, 0.016), '#b58a58', bevel=0.001)


# ================================================================ the window (garden outside)
def window():
    x0w, x1w, z0w, z1w = WIN
    cx = (x0w + x1w) / 2
    parts = []
    for nm, sz, loc in (('L', (0.06, 0.1, z1w - z0w), (x0w + 0.03, YB + 0.08, (z0w + z1w) / 2)),
                        ('R', (0.06, 0.1, z1w - z0w), (x1w - 0.03, YB + 0.08, (z0w + z1w) / 2)),
                        ('T', (x1w - x0w, 0.1, 0.06), (cx, YB + 0.08, z1w - 0.03)),
                        ('B', (x1w - x0w, 0.1, 0.06), (cx, YB + 0.08, z0w + 0.03)),
                        ('Mullion', (0.04, 0.08, z1w - z0w - 0.1), (cx, YB + 0.08, (z0w + z1w) / 2)),
                        ('Transom', (x1w - x0w - 0.1, 0.08, 0.04), (cx, YB + 0.08, z1w - 0.36))):
        parts.append(B('Window_' + nm, sz, loc, '#f4efe2', bevel=0.006))
    dio.join(parts, 'WindowFrame', apply=True)
    # a deep sill on the room side with three potted herbs
    B('Window_Sill', (x1w - x0w + 0.14, 0.22, 0.04), (cx, YB - 0.11, z0w - 0.02), '#f7f3ea', bevel=0.008)
    for k, x in enumerate((x0w + 0.3, cx + 0.05, x1w - 0.25)):
        kp.pot_plant(f'SillHerb{k}', (x, YB - 0.13, z0w), kind='leafy', pot=('#c06a45', '#d9d2c3', '#b8603e')[k],
                     size=1.1, seed=30 + k)
    # half-drawn roller blind
    B('Window_BlindRoll', (x1w - x0w - 0.04, 0.06, 0.06), (cx, YB - 0.04, z1w + 0.04), '#e8e1d0', bevel=0.02)
    B('Window_Blind', (x1w - x0w - 0.08, 0.006, 0.34), (cx, YB - 0.045, z1w - 0.17), '#efe9da', bevel=0)
    B('Window_BlindBar', (x1w - x0w - 0.06, 0.016, 0.016), (cx, YB - 0.045, z1w - 0.34), '#c9cfd4', bevel=0.003)
    T('Window_BlindCord', [(x1w - 0.1, YB - 0.05, z1w), (x1w - 0.1, YB - 0.05, z0w + 0.35)], 0.003, '#d8d0bc')


# ================================================================ the whiteboard (the four bins drawn on it)
def whiteboard():
    x0, x1, z0, z1 = -1.05, 1.25, 1.15, 2.25
    cx, cz = (x0 + x1) / 2, (z0 + z1) / 2
    w, h = x1 - x0, z1 - z0
    B('Board_Surface', (w, 0.02, h), (cx, YB - 0.01, cz), '#fbfbf8', bevel=0)
    for nm, sz, loc in (('T', (w + 0.05, 0.035, 0.03), (cx, YB - 0.02, z1 + 0.01)), ('B', (w + 0.05, 0.035, 0.03), (cx, YB - 0.02, z0 - 0.01)),
                        ('L', (0.03, 0.035, h - 0.01), (x0 - 0.01, YB - 0.02, cz)), ('R', (0.03, 0.035, h - 0.01), (x1 + 0.01, YB - 0.02, cz))):
        B('Board_Frame' + nm, sz, (loc[0], YB - 0.0175, loc[2]), '#b9c0c6', bevel=0.005)
    # the marker tray with four markers in the bins' colours and an eraser
    B('Board_Tray', (w * 0.7, 0.1, 0.02), (cx, YB - 0.05, z0 - 0.04), '#b9c0c6', bevel=0.004)
    B('Board_TrayLip', (w * 0.7, 0.012, 0.03), (cx, YB - 0.106, z0 - 0.03), '#b9c0c6', bevel=0.003)
    for k, c in enumerate(('#1e73c8', '#e8760a', '#7a4e24', '#3f444a')):
        x = cx - 0.38 + k * 0.16                 # 16 cm apart: a marker's cap never reaches the next marker
        C(f'Board_Marker{k}', 0.011, 0.11, (x, YB - 0.06, z0 - 0.018), '#f4f1ea', verts=12, rot=(0, math.pi / 2, 0), bevel=0.002)
        C(f'Board_MarkerCap{k}', 0.012, 0.035, (x + 0.07, YB - 0.06, z0 - 0.018), c, verts=12, rot=(0, math.pi / 2, 0), bevel=0.003)
    B('Board_Eraser', (0.12, 0.05, 0.035), (cx + 0.35, YB - 0.06, z0 - 0.012), '#2b2d30', bevel=0.006)
    # drawn in marker: four bins with lids, each with its colour, and the recycling arrows above them
    yd = YB - 0.0225
    for k, c in enumerate(('#1e73c8', '#e8760a', '#7a4e24', '#3f444a')):
        bx = x0 + 0.32 + k * 0.52
        bz = z0 + 0.12
        strokes = []
        sw = 0.012
        for si, ((ax, az), (bx2, bz2)) in enumerate((((bx - 0.13, bz), (bx + 0.13, bz)), ((bx - 0.13, bz), (bx - 0.15, bz + 0.34)),
                                     ((bx + 0.13, bz), (bx + 0.15, bz + 0.34)), ((bx - 0.17, bz + 0.34), (bx + 0.17, bz + 0.34)),
                                     ((bx - 0.17, bz + 0.38), (bx + 0.17, bz + 0.38)), ((bx - 0.17, bz + 0.34), (bx - 0.17, bz + 0.38)),
                                     ((bx + 0.17, bz + 0.34), (bx + 0.17, bz + 0.38)))):
            d = Vector((bx2 - ax, bz2 - az))
            n = Vector((-d.y, d.x)).normalized() * sw / 2
            # strokes that cross never share a layer: bottom/lid-bottom/lid-top on 0, the sides and lid edges on 1
            strokes.append(([(ax - n.x, az - n.y), (bx2 - n.x, bz2 - n.y), (bx2 + n.x, bz2 + n.y), (ax + n.x, az + n.y)],
                            (0, 1, 1, 0, 0, 1, 1)[si]))
        # a little stripe of the bin's colour (its sticker)
        strokes.append(([(bx - 0.08, bz + 0.15), (bx + 0.08, bz + 0.15), (bx + 0.08, bz + 0.22), (bx - 0.08, bz + 0.22)], 0))
        # strokes cross at the corners: every other one 1.5 mm further out, so no two overlap in one plane (asset-qa)
        parts = [yp.flat_shapes(f'Board_Bin{k}_{layer}', [q for q, l in strokes if l == layer], yd - 0.0015 * layer, c)
                 for layer in (0, 1)]
        dio.join(parts, f'Board_Bin{k}')
    yp.flat_shapes('Board_Arrows', yp.recycle_arrows(cx, z1 - 0.2, 0.11), yd, '#2f8a4c')
    # a printed sheet held by two magnets
    B('Board_Sheet', (0.21, 0.004, 0.3), (x1 - 0.2, YB - 0.022, z1 - 0.24), '#f4f1ea', bevel=0, rot=(0, math.radians(3), 0))
    for k, (dx, c) in enumerate(((-0.06, '#d0402f'), (0.07, '#2f62b8'))):
        C(f'Board_Magnet{k}', 0.018, 0.014, (x1 - 0.2 + dx, YB - 0.031, z1 - 0.1), c, verts=16, rot=(math.pi / 2, 0, 0), bevel=0.004)
    kp.wall_clock('WallClock', (cx, YB, z1 + 0.33), rot=0.0, color='#2f6b55')


# ================================================================ posters and the notice board
def poster(name, x, z, y, facing, w=0.42, h=0.6, seed=1):
    """A framed recycling poster: a coloured header, the four bins as four coloured cards with a white pictogram dot,
    and the recycling arrows; on the wall at (x or y along it, z), facing the room (-y for the back wall, +x/-x sides)."""
    parts = [B(name + '_Frame', (w, 0.02, h), (0, 0, 0), '#2b2d30', bevel=0.004),
             B(name + '_Paper', (w - 0.04, 0.004, h - 0.04), (0, -0.012, 0), '#f4f1ea', bevel=0),
             B(name + '_Header', (w - 0.06, 0.004, 0.1), (0, -0.014, h / 2 - 0.08), '#2f8a4c', bevel=0)]
    for k, c in enumerate(('#1e73c8', '#e8760a', '#7a4e24', '#3f444a')):
        px = -w / 2 + 0.07 + k * (w - 0.1) / 4 + 0.02
        parts.append(B(f'{name}_Card{k}', ((w - 0.1) / 4 - 0.015, 0.004, 0.16), (px, -0.014, -0.02), c, bevel=0))
        parts.append(C(f'{name}_Dot{k}', 0.018, 0.004, (px, -0.0165, 0.0), '#fbf8f0', verts=16, rot=(math.pi / 2, 0, 0), bevel=0))
    for k in range(3):
        parts.append(B(f'{name}_Line{k}', (w - 0.12 - k * 0.05, 0.004, 0.012), (0, -0.014, -h / 2 + 0.16 - k * 0.035), '#9aa3aa', bevel=0))
    arrows = yp.flat_shapes(name + '_Arrows', yp.recycle_arrows(0, h / 2 - 0.2, 0.05), -0.016, '#2f8a4c')
    parts.append(arrows)
    o = dio.join(parts, name, apply=True)
    if facing == 'back':
        o.location = (x, YB - 0.01, z)
    else:
        o.rotation_euler = (0, 0, math.pi / 2 if facing == 'left' else -math.pi / 2)
        o.location = (X0 + 0.01 if facing == 'left' else X1 - 0.01, x, z)
    return o


def wall_dressing():
    d0, d1, _ = DOOR
    poster('Poster_Door', (d1 + X1) / 2, 1.6, YB, 'back', w=0.5, h=0.68)
    poster('Poster_Left', 0.4, 1.65, X0, 'left', w=0.6, h=0.82)
    poster('Poster_Right', 1.15, 1.65, X1, 'right', w=0.6, h=0.82)
    # a cork notice board between the window and the whiteboard, papers pinned at slight angles
    nx, nz = -1.22, 1.85
    parts = [B('Notice_Frame', (0.22, 0.03, 0.62), (0, 0, 0), '#a8774f', bevel=0.006),
             B('Notice_Cork', (0.18, 0.006, 0.58), (0, -0.016, 0), '#c8955f', bevel=0)]
    for k, (c, z, a) in enumerate((('#f4f1ea', 0.17, 4), ('#e8c35a', -0.02, -6), ('#9fcbe0', -0.2, 3))):
        sh = B(f'Notice_Paper{k}', (0.13, 0.003, 0.16), (0, -0.02, z), c, bevel=0, rot=(0, math.radians(a), 0))
        parts.append(sh)
        parts.append(C(f'Notice_Pin{k}', 0.008, 0.012, (0, -0.026, z + 0.065), ('#d0402f', '#2f62b8', '#2f8a4c')[k], verts=10,
                       rot=(math.pi / 2, 0, 0), bevel=0))
    o = dio.join(parts, 'NoticeBoard', apply=True)
    o.location = (nx, YB - 0.015, nz)
    # tube lights on the ceiling
    for k, x in enumerate((-1.6, 1.6)):
        kp.tube_light(f'TubeLight{k}', (x, -0.6, ZC), rot=math.pi / 2)


# ================================================================ furniture from this project's kits
def furniture():
    d0, d1, _ = DOOR
    # a big areca palm in a glazed pot by the right wall, a rubber plant front left
    mp.potted_plant('PlantRight', (X1 - 0.45, 0.15, 0.0), kind='areca', glaze='#2f6b55', band='#e8c35a', seed=81,
                    facing=math.pi)
    mp.potted_plant('PlantLeft', (X0 + 0.45, -0.4, 0.0), kind='rubber', glaze='#b8603e', band='#f4f1ea', seed=82, facing=0.0)
    # sorted material by the left wall: an open cardboard box of paper and a flattened bundle
    box = dio.assemble(mp.cardboard_box('PaperBox', seed=4), 'PaperBox', (X0 + 0.42, 0.45, 0.0), rot=math.radians(8))
    dio.mark_standing(box)
    bundle = dio.assemble(mp.flat_bundle('CardBundle'), 'CardBundle', (X0 + 0.5, 1.15, 0.0), rot=math.radians(-5))
    dio.mark_standing(bundle)
    # a bottle crate by the door (glass goes in the brown bin)
    crate = dio.assemble(mp.bottle_crate('BottleCrate', seed=9), 'BottleCrate', (d0 - 0.4, YB - 0.32, 0.0), rot=math.radians(4))
    dio.mark_standing(crate)


# ================================================================ outside: pavement, street, shophouses, trees, sky
def outside():
    B('Out_Ground', (80, 60, 0.2), (0, YB + WT + 30, GZ - 0.1), '#86b866', bevel=0)
    B('Out_Pavement', (14, 3.2, 0.12), (0, YB + WT + 1.6, GZ + 0.06 - 0.06), '#cfc6b4', bevel=0.01)
    tiles = []
    for i in range(-20, 20):
        for j in range(0, 8):
            tiles.append(B(f'Out_Tile_{i}_{j}', (0.39, 0.39, 0.012), (i * 0.4 + 0.2, YB + WT + 0.2 + j * 0.4, GZ + 0.066),
                           '#d8cfbd' if (i + j) % 2 else '#cbc1ad', bevel=0.003, segments=1, smooth=False))
    dio.join(tiles, 'Out_PavingTiles')
    B('Out_Kerb', (14, 0.18, 0.2), (0, YB + WT + 3.29, GZ + 0.0), '#bdb6a8', bevel=0.02)
    B('Out_Road', (40, 7, 0.1), (0, YB + WT + 6.9, GZ - 0.03), '#4a4d52', bevel=0)   # top 2 cm above the grass
    for k in range(-6, 7):
        B(f'Out_Line{k}', (1.2, 0.12, 0.01), (k * 2.6, YB + WT + 6.9, GZ + 0.025), '#f2e8c8', bevel=0)
    # shophouses across the road: two storeys, windows, a five-foot way, awnings
    colours = ('#e9d9bd', '#d9e6e0', '#f0d5b8', '#e2d4e6', '#dfe6c9')
    for k in range(6):
        x = -7.5 + k * 3.0
        y = YB + WT + 12.0
        B(f'Out_House{k}', (2.96, 3.0, 6.4), (x, y + 1.5, GZ + 3.2), colours[k % len(colours)], bevel=0.04)
        dio.prism(f'Out_Roof{k}', 3.2, 3.4, 1.2, (x, y + 1.5, GZ + 6.4), '#b4563c')
        for w in (-0.75, 0.0, 0.75):
            B(f'Out_Win{k}_{w}', (0.5, 0.06, 0.8), (x + w, y - 0.02, GZ + 4.4), '#7fa7b8', bevel=0.01)
            B(f'Out_Shutter{k}_{w}', (0.56, 0.04, 0.06), (x + w, y - 0.02, GZ + 4.86), '#f4efe2', bevel=0.005)
        B(f'Out_Awning{k}', (2.9, 1.0, 0.08), (x, y - 0.5, GZ + 2.9), ('#d0402f', '#2f62b8', '#2f8a4c')[k % 3], bevel=0.02,
          rot=(math.radians(-12), 0, 0))
        B(f'Out_ShopDark{k}', (2.4, 0.05, 2.3), (x, y - 0.01, GZ + 1.15), '#5a5f66', bevel=0)
    dio.tree('Out_TreeL', (-4.2, YB + WT + 2.2, GZ), height=6.0, spread=2.8, seed=11)
    dio.tree('Out_TreeR', (4.6, YB + WT + 2.0, GZ), height=6.5, spread=3.0, seed=12, leaf='#5aa055', leaf2='#478c48')
    for k, x in enumerate((-2.0, 1.2)):
        dio.blob(f'Out_Shrub{k}', 0.45, (x, YB + WT + 2.9, GZ + 0.3), '#4f9a52', subdiv=2, noise=0.16, seed=140 + k,
                 scale=(1.6, 0.7, 0.8))
    for k, (x, y, z) in enumerate([(-22, 60, 14.5), (8, 72, 16.5), (32, 64, 15)]):
        puffs = [dio.blob(f'Cloud{k}_{j}', 1.0, (x + (j - 1.5) * 3.4, y, z + (0.8 if j in (1, 2) else 0)), '#f6f7f9', subdiv=2,
                          noise=0.06, mat='DIO_Solid', seed=80 + k * 5 + j, scale=(3.0, 2.0, 1.9 if j in (1, 2) else 1.4))
                 for j in range(4)]
        cl = dio.join(puffs, f'Drift_Cloud{k}')
        dio.set_origin(cl, Vector((x, y, z)))
    dio.sky([(0, '#e3f0f5'), (10, '#bcdcf0'), (25, '#93c3e8'), (130, '#6aa5dc')])


# ================================================================ Poly Haven props (imported by hand through the MCP)
# The Diorama shader reads vertex colours only, so each imported model's base-colour texture is baked into a 'Col'
# corner attribute (the same method as bicycle_roadster.py), its parts joined into one object, decimated to a budget,
# put on DIO_Solid and placed. Run after importing (import_asset, source polyhaven, asset_type models, 1k):
#   painted_wooden_cabinet  -> under the window
#   painted_wooden_shelves  -> right of the door
IMPORTED = {
    # Poly Haven id: (name in the room, location (x, y, floor z), turn about z in degrees, triangle budget)
    'painted_wooden_cabinet': ('Cabinet', ((WIN[0] + WIN[1]) / 2, YB - 0.3, 0.0), 0.0, 30000),
    'painted_wooden_shelves': ('Shelves', ((DOOR[1] + X1) / 2 + 0.05, YB - 0.19, 0.0), 0.0, 16000),
}


def bake_textures_to_vertex_colours(o, img=None):
    """The model's base-colour texture (its first material's image, or img) sampled per face into a 'Col' corner
    attribute."""
    import numpy as np
    me = o.data
    for m in (me.materials if img is None else ()):
        if m and m.node_tree:
            bsdf = next((n for n in m.node_tree.nodes if n.type == 'BSDF_PRINCIPLED'), None)
            if bsdf and bsdf.inputs['Base Color'].is_linked:
                node = bsdf.inputs['Base Color'].links[0].from_node
                while node and node.type != 'TEX_IMAGE' and node.inputs:
                    linked = next((i for i in node.inputs if i.is_linked), None)
                    node = linked.links[0].from_node if linked else None
                if node and node.type == 'TEX_IMAGE':
                    img = node.image
                    break
    if img is None or not me.uv_layers:
        return False
    w, h = img.size
    px = np.empty(w * h * 4, np.float32)
    img.pixels.foreach_get(px)
    px = px.reshape(h, w, 4)
    uv = np.empty(len(me.loops) * 2, np.float32)
    me.uv_layers.active.data.foreach_get('uv', uv)
    uv = uv.reshape(-1, 2)
    n = len(me.polygons)
    ls = np.empty(n, np.int32); me.polygons.foreach_get('loop_start', ls)
    lt = np.empty(n, np.int32); me.polygons.foreach_get('loop_total', lt)

    def samp(u):
        x = np.clip((u[:, 0] % 1.0 * w).astype(int), 0, w - 1)
        y = np.clip((u[:, 1] % 1.0 * h).astype(int), 0, h - 1)
        return px[y, x, :3]

    cent = np.zeros((n, 2), np.float32)
    for j in range(int(lt.max())):
        m = lt > j
        cent[m] += uv[ls[m] + j]
    cent /= lt[:, None]
    acc = samp(cent).copy()
    cnt = np.ones(n, np.float32)
    for j in range(int(lt.max())):
        m = lt > j
        p = cent.copy()
        p[m] = cent[m] + (uv[ls[m] + j] - cent[m]) * 0.6
        acc[m] += samp(p)[m]
        cnt[m] += 1
    # a byte (sRGB) image's pixels are its sRGB values, which the byte colour layer stores as they are
    srgb = acc / cnt[:, None]
    loop = np.ones((len(me.loops), 4), np.float32)
    for j in range(int(lt.max())):
        m = lt > j
        loop[ls[m] + j, :3] = srgb[m]
    if 'Col' in me.color_attributes:
        me.color_attributes.remove(me.color_attributes['Col'])
    ca = me.color_attributes.new('Col', 'BYTE_COLOR', 'CORNER')
    ca.data.foreach_set('color_srgb', loop.ravel())
    me.color_attributes.active_color = ca
    return True


def place_imported(source_names, poly_id):
    """source_names: the objects import_asset brought in for poly_id. Joins them, bakes the colours, decimates to the
    budget, puts it on DIO_Solid and stands it at its place (its lowest point on the floor)."""
    name, (x, y, z), turn, budget = IMPORTED[poly_id]
    objs = [bpy.data.objects[n] for n in source_names if n in bpy.data.objects and bpy.data.objects[n].type == 'MESH']
    # Poly Haven's models are low-poly with detailed textures (chipped paint, grain): each face would get one colour.
    # So the faces are first cut into a finer grid (Simple subdivision, as many levels as the budget allows), then
    # every small face takes its colour from the texture: the wear survives in the vertex colours.
    for o in objs:
        dio.select_only(o)
        bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
        o.parent = None
    total = sum(sum(len(p.vertices) - 2 for p in o.data.polygons) for o in objs)
    levels = 0
    while levels < 3 and total * 4 ** (levels + 1) <= budget:
        levels += 1
    for o in objs:
        if levels:
            m = o.modifiers.new('Grid', 'SUBSURF')
            m.subdivision_type = 'SIMPLE'
            m.levels = m.render_levels = levels
            dio.select_only(o)
            bpy.ops.object.modifier_apply(modifier=m.name)
        bake_textures_to_vertex_colours(o)
    o = dio.join(objs, name, apply=True) if len(objs) > 1 else objs[0]
    o.name = name
    o.data.materials.clear()
    o.data.materials.append(dio.material('DIO_Solid'))
    # origin at the bottom centre, then onto the floor at its place
    vs = [o.matrix_world @ v.co for v in o.data.vertices]
    lo = Vector((sum(v.x for v in vs) / len(vs), sum(v.y for v in vs) / len(vs), min(v.z for v in vs)))
    dio.set_origin(o, lo)
    o.rotation_euler = (0, 0, math.radians(turn))
    o.location = (x, y, z)
    # its back 3.4 cm off the back wall, in front of the chair rail and the panelling (clash_report)
    bpy.context.view_layer.update()
    back = max((o.matrix_world @ v.co).y for v in o.data.vertices)
    o.location.y -= back - (YB - 0.034)
    for c in list(o.users_collection):
        c.objects.unlink(o)
    dio.collection().objects.link(o)
    dio.mark_standing(o)
    return o.name, sum(len(p.vertices) - 2 for p in o.data.polygons)


def dress_shelves():
    """Sorted things on the Poly Haven shelves (after place_imported): three glass jars on the upper shelf, two glass
    bottles and a stack of newspapers on the lower one (shelf tops measured by ray cast: z 0.738 and 0.461)."""
    y = 2.16
    kp.jar('ShelfJar0', (2.93, y, 0.738), r=0.045, h=0.13, fill='#d9a35b', lid='#d0543c')
    kp.jar('ShelfJar1', (3.07, y, 0.738), r=0.04, h=0.11, fill='#b0413e', lid='#e8c35a')
    kp.jar('ShelfJar2', (3.2, y + 0.02, 0.738), r=0.042, h=0.12, fill='#e8d9a8', lid='#2f8a4c')
    kp.bottle('ShelfBottle0', (2.92, y, 0.461), color='#2f6b3a', cap='#c9cfd4', label='#f4f1ea', h=0.2, r=0.032)
    kp.bottle('ShelfBottle1', (3.0, y + 0.03, 0.461), color='#6b3f1f', cap='#d0402f', label='#e8c35a', h=0.19, r=0.03)
    for k in range(5):
        B(f'ShelfPaper{k}', (0.2 - (k % 2) * 0.01, 0.26 - (k % 3) * 0.01, 0.012),
          (3.19 + (k % 2 - 0.5) * 0.01, y, 0.461 + 0.006 + k * 0.012), ('#ece6d8', '#e2dccd', '#f1ece0')[k % 3], bevel=0.002,
          rot=(0, 0, math.radians((k % 3 - 1) * 3)))
