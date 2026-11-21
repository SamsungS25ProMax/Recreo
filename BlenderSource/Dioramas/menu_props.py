"""Props for the main menu town's close-up camera shots (v1.8, 14 Nov 2026).

The developer approved four new camera shots of Diorama_Menu (Recycling Guide, Achievements, Leaderboard, Settings) and
asked for the town to be reworked where those shots come close: "Main Menu need rework since Camera will show close up
asset", "Do it step-by-step for better output", and to ask before going over the town's triangle limit (about 450k).
Each prop is built at the origin, checked close up in a preview row, then placed (PROMPT_dioramas.md rules).

Load after dio_kit (it uses sys.modules['dio']):
    spec = importlib.util.spec_from_file_location('menu_props', r"D:/Recreo/Recreo/BlenderSource/Dioramas/menu_props.py")
    mp = importlib.util.module_from_spec(spec); sys.modules['menu_props'] = mp; spec.loader.exec_module(mp)
"""
import bpy, math, random, sys
from mathutils import Vector

dio = sys.modules['dio']


# ---------------------------------------------------------------- potted plants (the five-foot way, 9 of them)
def glazed_pot(name, r=0.31, h=0.52, glaze='#1f6f6a', band='#e8c35a'):
    """A glazed ceramic pot: a foot ring, a full belly, a narrower neck and a rolled rim, with a gold band at the
    shoulder, on a saucer, filled with soil a little below the rim. Built at the origin, base at z = 0."""
    outer = [(0.0, 0.03), (r * 0.62, 0.03), (r * 0.66, 0.0), (r * 0.74, 0.0), (r * 0.74, 0.03), (r * 0.9, h * 0.22),
             (r * 1.0, h * 0.5), (r * 0.97, h * 0.72), (r * 0.86, h * 0.88), (r * 0.84, h * 0.93), (r * 0.92, h * 0.97),
             (r * 0.94, h), (r * 0.86, h), (r * 0.8, h * 0.95), (r * 0.8, h * 0.9), (0.0, h * 0.9)]
    parts = [dio.lathe(name + '_Body', outer, glaze, segs=40, angle=60)]
    parts.append(dio.lathe(name + '_Band', [(r * 0.985, h * 0.6), (r * 1.008, h * 0.61), (r * 1.008, h * 0.67),
                                            (r * 0.985, h * 0.68)], band, segs=40))
    parts.append(dio.lathe(name + '_Saucer', [(0.0, 0.0), (r * 0.95, 0.0), (r * 1.02, 0.035), (r * 0.98, 0.04),
                                              (r * 0.9, 0.012), (0.0, 0.012)], '#9c4a2a', segs=40))
    parts.append(dio.lathe(name + '_Soil', [(0.0, h * 0.9), (r * 0.81, h * 0.9), (r * 0.81, h * 0.92), (0.0, h * 0.93)],
                           '#4a3324', segs=32))
    return parts


def _back(angle, facing):
    """How much a direction points back towards the wall behind the plant (1 straight back, 0 sideways or forward)."""
    return 0.0 if facing is None else max(0.0, -math.cos(angle - facing))


def areca(name, top, seed=1, stems=4, height=1.0, facing=None):
    """A small areca palm: a clump of thin, slightly leaning cane stems with ringed joints, each crowned by arching
    fronds. Stems and fronds are one swaying object (Sway_), so a frond never comes off its stem in the wind.
    facing: the direction away from a wall (radians); the canes then lean that way and the fronds on the wall side are
    shorter, as a palm grown against a wall is, so nothing passes into the wall."""
    rnd = random.Random(seed)
    parts = []
    for s in range(stems):
        a = s / stems * math.tau + rnd.uniform(-0.3, 0.3)
        if facing is not None:
            a = facing + (s / max(1, stems - 1) - 0.5) * 2.2 + rnd.uniform(-0.15, 0.15)
        lean = rnd.uniform(0.12, 0.28)
        h = height * rnd.uniform(0.75, 1.05)
        base = Vector((top.x + math.cos(a) * 0.06, top.y + math.sin(a) * 0.06, top.z - 0.02))
        tip = base + Vector((math.cos(a) * lean * h, math.sin(a) * lean * h, h))
        parts.append(dio.limb(f'{name}_Stem{s}', base, tip, 0.022, 0.014, '#7d8a3c', verts=8))
        for k in range(1, 4):                                   # the cane's rings
            p = base.lerp(tip, k / 4)
            parts.append(dio.limb(f'{name}_Node{s}_{k}', p - (tip - base).normalized() * 0.008,
                                  p + (tip - base).normalized() * 0.008, 0.026, 0.026, '#5f6e2c', verts=8))
        for f in range(6):
            fa = f / 6 * math.tau + rnd.uniform(-0.25, 0.25)
            reach = rnd.uniform(0.55, 0.75) * (1.0 - 0.55 * _back(fa, facing))
            parts.append(dio.frond(f'{name}_Frond{s}_{f}', (tip.x, tip.y, tip.z), fa, length=reach,
                                   width=0.2, rise=rnd.uniform(0.25, 0.4), droop=rnd.uniform(0.5, 0.7),
                                   color='#4f9a3f' if (f + s) % 2 else '#5aa848', segs=8, thick=0.008))
    return parts


def rubber_plant(name, top, seed=2, height=0.95, facing=None):
    """A rubber plant (Ficus): three upright stems with broad, glossy oval leaves set in a spiral, the lower ones
    spreading, the upper ones rising. Stems and leaves are one swaying object. facing: as for areca (leaves on the
    wall side shorter)."""
    rnd = random.Random(seed)
    parts = []
    for s in range(3):
        a = s / 3 * math.tau + rnd.uniform(-0.4, 0.4)
        if facing is not None:
            a = facing + (s - 1) * 1.0 + rnd.uniform(-0.15, 0.15)
        h = height * rnd.uniform(0.7, 1.0)
        base = Vector((top.x + math.cos(a) * 0.07, top.y + math.sin(a) * 0.07, top.z - 0.02))
        tip = base + Vector((math.cos(a) * 0.08, math.sin(a) * 0.08, h))
        parts.append(dio.limb(f'{name}_Stem{s}', base, tip, 0.02, 0.012, '#6b5a3a', verts=8))
        n = 8
        for k in range(n):
            t = 0.22 + 0.78 * k / (n - 1)
            p = base.lerp(tip, t)
            la = a + k * 2.4 + rnd.uniform(-0.2, 0.2)             # a spiral, like a real rubber plant
            # broad, short, dark glossy leaves (a Ficus leaf is about half as wide as it is long)
            parts.append(dio.frond(f'{name}_Leaf{s}_{k}', (p.x, p.y, p.z), la,
                                   length=(0.3 + 0.06 * (1 - t)) * (1.0 - 0.4 * _back(la, facing)),
                                   width=0.27, rise=0.1 + 0.16 * t, droop=0.15, color='#2a6334' if k % 2 else '#357540',
                                   segs=6, thick=0.006))
    return parts


# ---------------------------------------------------------------- the kopitiam's open front (Shop1, the Achievements shot)
B = lambda *a, **k: dio.box(*a, **k)


def _bake(o):
    """Bake an object's rotation into its mesh. dio.assemble joins parts into the FIRST part and then sets the result's
    rotation, so a first part with its own rotation would be turned back to flat (seen 14 Nov 2026: a wall clock lying
    flat and door panels without their fold). Baked parts keep their look whatever the join does."""
    dio.select_only(o)
    bpy.ops.object.transform_apply(location=False, rotation=True, scale=True)
    return o


def folding_doors(name, panels=4, h=2.7, w=0.5, colour='#2f5d50', slat='#3f7a68', fold=55):
    """Folding wooden shop doors (pintu lipat), folded back in a zig-zag stack: each panel is a frame with horizontal
    slats in its upper half and a solid lower half. Built at the origin, running along +x from x = 0, the stack's back
    edge near y = 0, base z = 0. fold: each panel's angle to the shopfront (more = a narrower stack)."""
    panels_out = []
    step = w * math.cos(math.radians(fold))                         # how far each folded panel reaches along x
    for p in range(panels):
        bits = []
        for k, (sx, sz, ox, oz) in enumerate([(w, 0.06, 0, 0.03), (w, 0.06, 0, h - 0.03), (0.06, h, -w / 2 + 0.03, h / 2),
                                              (0.06, h, w / 2 - 0.03, h / 2), (w, 0.05, 0, h * 0.45)]):
            bits.append(B(f'{name}_P{p}F{k}', (sx, 0.04, sz), (ox, 0, oz), colour, bevel=0.006))
        bits.append(B(f'{name}_P{p}Low', (w - 0.1, 0.03, h * 0.43), (0, 0, h * 0.23), slat, bevel=0))
        for s in range(9):                                            # the louvred slats of the upper half (no bevel: light)
            bits.append(B(f'{name}_P{p}S{s}', (w - 0.1, 0.02, 0.05), (0, 0, h * 0.5 + 0.06 + s * h * 0.05), slat, bevel=0,
                          rot=(math.radians(-25), 0, 0)))
        panel = dio.join(bits, f'{name}_Panel{p}', apply=True)
        panel.rotation_euler = (0, 0, math.radians(fold if p % 2 == 0 else -fold))   # the zig-zag of a folded stack
        depth = w * math.sin(math.radians(fold)) / 2
        panel.location = (p * step + step / 2, -depth - 0.02, 0.03)  # the joined panel's origin is its bottom rail's middle
        panels_out.append(_bake(panel))
    return panels_out


def drinks_stall(name):
    """A drinks stall counter: a stainless cabinet with a red band and a kick plate, a glass display case on top with a
    row of bottles and two big jars, and a stack of cups. Built at the origin (front facing -y), base z = 0."""
    p = [B(name + '_Cabinet', (1.2, 0.55, 0.88), (0, 0, 0.44), '#b9c0c6', bevel=0.015),
         B(name + '_Band', (1.21, 0.552, 0.12), (0, 0, 0.7), '#c8453b', bevel=0.004),
         B(name + '_Kick', (1.16, 0.5, 0.06), (0, 0.02, 0.03), '#3a4148', bevel=0.004),
         B(name + '_Top', (1.26, 0.6, 0.04), (0, 0, 0.9), '#dfe4e7', bevel=0.008)]
    for dx in (-0.3, 0.3):                                            # two cabinet doors with handles
        p.append(B(f'{name}_Door{dx}', (0.56, 0.01, 0.5), (dx, -0.278, 0.36), '#c9cfd4', bevel=0.004))
        p.append(B(f'{name}_Handle{dx}', (0.12, 0.02, 0.02), (dx + (0.18 if dx < 0 else -0.18), -0.29, 0.52), '#3a4148', bevel=0.004))
    # the display case: its frame only (the scenes have no see-through material, so the glass is left out and the frame
    # reads as a glass case with the bottles and jars visible inside)
    for k, (sx, sy, sz, ox, oy, oz) in enumerate([(1.1, 0.48, 0.03, 0, 0, 0.92), (1.1, 0.48, 0.03, 0, 0, 1.36),
                                                  (0.03, 0.03, 0.44, -0.535, -0.225, 1.14), (0.03, 0.03, 0.44, 0.535, -0.225, 1.14),
                                                  (0.03, 0.03, 0.44, -0.535, 0.225, 1.14), (0.03, 0.03, 0.44, 0.535, 0.225, 1.14),
                                                  (1.1, 0.012, 0.44, 0, 0.234, 1.14)]):
        p.append(B(f'{name}_Frame{k}', (sx, sy, sz), (ox, oy, oz), '#e8e3d6' if k < 6 else '#d6dde0', bevel=0.004))
    for k in range(7):                                                # bottles inside (cordial, soya, sarsi)
        x = -0.42 + k * 0.14
        colr = ('#c8453b', '#e8c35a', '#6b4226', '#2f8a57')[k % 4]
        p.append(dio.lathe(f'{name}_Bottle{k}', [(0, 0), (0.035, 0), (0.035, 0.16), (0.014, 0.21), (0.014, 0.25), (0, 0.25)], colr,
                           loc=(x, 0.06, 0.94), segs=16))
    for k, x in enumerate((-0.35, 0.32)):                             # two big glass jars of biscuits
        p.append(dio.lathe(f'{name}_Jar{k}', [(0, 0), (0.09, 0), (0.1, 0.03), (0.1, 0.2), (0.07, 0.23), (0.07, 0.26), (0, 0.26)],
                           '#e3c48f', loc=(x, -0.12, 0.94), segs=24))
        p.append(dio.lathe(f'{name}_JarLid{k}', [(0, 0.26), (0.08, 0.26), (0.08, 0.29), (0, 0.3)], '#c8453b', loc=(x, -0.12, 0.94), segs=24))
    for k in range(5):                                                # a stack of cups on the counter
        p.append(dio.lathe(f'{name}_Cup{k}', [(0, 0), (0.04, 0), (0.05, 0.07), (0.045, 0.07), (0.035, 0.005), (0, 0.005)], '#f4f1ea',
                           loc=(0.5, -0.18, 0.92 + k * 0.022), segs=16))
    return p


def drinks_fridge(name):
    """A tall drinks fridge: a red body with a white crown, a glass door with a chrome frame and handle, and four
    shelves of cans and bottles behind the glass. Built at the origin (front -y), base z = 0."""
    # a hollow cabinet (back block, two side walls, crown and base) round a dark, lit-looking interior, so the cans
    # behind the door frame show; the door is its chrome frame only (no see-through material in the scenes)
    p = [B(name + '_Back', (0.66, 0.34, 1.86), (0, 0.14, 0.93), '#c8453b', bevel=0.02),
         B(name + '_SideL', (0.05, 0.3, 1.86), (-0.305, -0.16, 0.93), '#c8453b', bevel=0.01),
         B(name + '_SideR', (0.05, 0.3, 1.86), (0.305, -0.16, 0.93), '#c8453b', bevel=0.01),
         B(name + '_Inside', (0.57, 0.01, 1.4), (0, -0.035, 0.92), '#2a2f33', bevel=0),
         B(name + '_Crown', (0.67, 0.63, 0.22), (0, 0, 1.75), '#f4f1ea', bevel=0.01),
         B(name + '_Base', (0.66, 0.62, 0.2), (0, 0, 0.1), '#3a4148', bevel=0.006),
         B(name + '_Handle', (0.03, 0.04, 0.5), (0.24, -0.34, 0.95), '#c9cfd4', bevel=0.008)]
    for k, (sx, sz, ox, oz) in enumerate([(0.6, 0.04, 0, 0.22), (0.6, 0.04, 0, 1.62), (0.04, 1.42, -0.28, 0.92), (0.04, 1.42, 0.28, 0.92)]):
        p.append(B(f'{name}_DoorFrame{k}', (sx, 0.025, sz), (ox, -0.315, oz), '#c9cfd4', bevel=0.004))
    cols = ('#2f62b8', '#e8c35a', '#2f8a57', '#c8453b', '#f4f1ea')
    for row in range(4):
        z = 0.34 + row * 0.3
        p.append(B(f'{name}_Shelf{row}', (0.52, 0.3, 0.012), (0, -0.16, z - 0.01), '#e8e3d6', bevel=0))
        for k in range(6):
            p.append(dio.cyl(f'{name}_Can{row}_{k}', 0.032, 0.12 if row % 2 else 0.2, (-0.2 + k * 0.08, -0.23, z + (0.06 if row % 2 else 0.1)),
                             cols[(row + k) % len(cols)], verts=12, bevel=0))
    return p


def menu_board(name, w=1.3, h=0.7):
    """A hanging chalk menu board: a wooden frame round a dark green board with rows of chalk 'writing' (short light
    bars of different lengths; no real words) and two price columns. Built at the origin facing -y, centre z = 0."""
    p = [B(name + '_Frame', (w, 0.04, h), (0, 0, 0), '#7a5a3f', bevel=0.008),
         B(name + '_Board', (w - 0.08, 0.012, h - 0.08), (0, -0.022, 0), '#24392e', bevel=0)]
    rnd = random.Random(11)
    for r in range(6):
        z = h / 2 - 0.11 - r * 0.09
        L = rnd.uniform(0.35, 0.6)
        p.append(B(f'{name}_Line{r}', (L, 0.004, 0.025), (-w / 2 + 0.1 + L / 2, -0.03, z), '#f4f1ea' if r else '#f7e27a', bevel=0))
        p.append(B(f'{name}_Price{r}', (0.12, 0.004, 0.025), (w / 2 - 0.16, -0.03, z), '#f4f1ea', bevel=0))
    return p


def wall_clock(name, r=0.18):
    """A round wall clock: a red rim, a white face, hour marks and two hands. Built lying face up (back on z = 0, '12'
    towards +y); stand it on a wall with dio.assemble(..., lean=math.pi / 2), which turns the face to -y."""
    p = [dio.lathe(name + '_Rim', [(0, 0), (r, 0), (r, 0.05), (r * 0.9, 0.05), (r * 0.9, 0.02), (0, 0.02)], '#c8453b', segs=40),
         dio.cyl(name + '_Face', r * 0.88, 0.01, (0, 0, 0.025), '#f4f1ea', verts=40, bevel=0)]
    for k in range(12):
        a = k / 12 * math.tau
        p.append(B(f'{name}_Mark{k}', (0.012, 0.03, 0.006), (math.sin(a) * r * 0.72, math.cos(a) * r * 0.72, 0.032), '#2a2420',
                   bevel=0, rot=(0, 0, -a)))
    p.append(B(name + '_Hour', (0.014, r * 0.45, 0.006), (r * 0.15, r * 0.12, 0.036), '#2a2420', bevel=0, rot=(0, 0, -1.0)))
    p.append(B(name + '_Minute', (0.01, r * 0.65, 0.006), (-r * 0.05, r * 0.3, 0.04), '#2a2420', bevel=0, rot=(0, 0, 0.3)))
    return p


# ---------------------------------------------------------------- the recycling drop-off (the Recycling Guide shot)
PAPER = ('#ece8dc', '#e3dfd2', '#f2efe6', '#dcd8cb')


def _papers(name, w, d, z0, count, seed):
    """A stack of folded newspapers (and the odd coloured magazine), each a little out of line, the top one with a
    headline and a grey block of print. Returns the parts and the stack's top."""
    rnd = random.Random(seed)
    p, z = [], z0
    for s in range(count):
        th = 0.016 if s % 4 else 0.01
        colour = PAPER[s % len(PAPER)] if s not in (3, 7) else ('#2f62b8' if s == 3 else '#d0402f')
        p.append(_bake(B(f'{name}_Paper{s}', (w * rnd.uniform(0.92, 1.0), d * rnd.uniform(0.92, 1.0), th),
                         (rnd.uniform(-0.01, 0.01), rnd.uniform(-0.01, 0.01), z + th / 2), colour, bevel=0,
                         rot=(0, 0, math.radians(rnd.uniform(-4, 4))))))
        z += th
    p.append(B(name + '_Headline', (w * 0.7, 0.03, 0.002), (0, d * 0.3, z + 0.001), '#3a3f46', bevel=0))
    p.append(B(name + '_Print', (w * 0.7, d * 0.45, 0.002), (0, -d * 0.08, z + 0.001), '#b9b6ad', bevel=0))
    return p, z + 0.002


def cardboard_box(name, size=(0.5, 0.38, 0.34), flaps=(245, 110, 135, 125), colour='#c79a62', inside='#a47a4a',
                  tape='#e1cba0', contents='papers', seed=1):
    """An opened cardboard box (14 Nov 2026, after the developer's screenshot: the first box was a solid block with
    flaps on its lid, "the box doesn't have a hole"). Hollow: a floor and four walls of 5 mm board, light brown
    outside and darker inside. Four flaps hinged at the rim, each as deep as half the box (a real box's flaps meet in
    the middle), opened by the angles in `flaps` (degrees from shut, for the front, back, left and right flaps: 90 is
    straight up, 180 lies flat outwards, more hangs down the side). Tape down the two ends and a shipping label on the
    front. contents: 'papers' (folded newspapers with crumpled paper on top), 'carton' (newspapers, a flattened cereal
    box leaning at the back and crumpled paper) or None. Built at the origin, base z = 0; the front faces -y."""
    rnd = random.Random(seed)
    w, d, h = size
    t = 0.005                                   # each wall: an outer skin and an inner skin of t / 2
    # the floor fits inside the outer skins (a floor as wide as the box would share its outer faces: a flicker)
    p = [B(name + '_Floor', (w - t, d - t, t), (0, 0, t / 2), inside, bevel=0)]
    # each wall: (outer skin size, inner skin size, position of the box's edge, inward direction). The front and back
    # skins run the full width; the end walls' skins fit between them, so no corner is left open.
    walls = [((w, t / 2), (w - t, t / 2), (0, -d / 2), (0, 1)), ((w, t / 2), (w - t, t / 2), (0, d / 2), (0, -1)),
             ((t / 2, d - t), (t / 2, d - 2 * t), (-w / 2, 0), (1, 0)), ((t / 2, d - t), (t / 2, d - 2 * t), (w / 2, 0), (-1, 0))]
    for k, ((osx, osy), (isx, isy), (ox, oy), (nx, ny)) in enumerate(walls):
        p.append(B(f'{name}_Wall{k}', (osx, osy, h), (ox + nx * t / 4, oy + ny * t / 4, h / 2), colour, bevel=0))
        p.append(B(f'{name}_Inner{k}', (isx, isy, h - t), (ox + nx * t * 3 / 4, oy + ny * t * 3 / 4, t + (h - t) / 2), inside,
                   bevel=0))
    for side in (-1, 1):
        p.append(B(f'{name}_Tape{side}', (0.002, 0.06, h * 0.45), (side * (w / 2 + 0.001), 0, h - h * 0.225), tape, bevel=0))
    # the label sits low on the front, under the front flap when that hangs down the side
    p.append(B(name + '_Label', (0.12, 0.002, 0.08), (w * 0.2, -d / 2 - 0.001, h * 0.28), '#f4f1ea', bevel=0))
    p.append(B(name + '_LabelLines', (0.08, 0.002, 0.03), (w * 0.2, -d / 2 - 0.0025, h * 0.28), '#5a5f68', bevel=0))
    fd = d / 2                                  # every flap is half the box's depth
    # each flap: (hinge point, inward direction, flap width along the hinge, colour)
    hinges = [((0, -d / 2 + t / 2, h), (0, 1, 0), w - 0.008, colour), ((0, d / 2 - t / 2, h), (0, -1, 0), w - 0.008, colour),
              ((-w / 2 + t / 2, 0, h), (1, 0, 0), d - 0.008, '#b98a55'), ((w / 2 - t / 2, 0, h), (-1, 0, 0), d - 0.008, '#b98a55')]
    for k, ((hx, hy, hz), (ix, iy, _), fw, c) in enumerate(hinges):
        a = math.radians(flaps[k] + rnd.uniform(-6, 6))
        # shut (a = 0) the flap points inwards; it swings up and out about its hinge
        dx, dy, dz = ix * math.cos(a), iy * math.cos(a), math.sin(a)
        centre = (hx + dx * fd / 2, hy + dy * fd / 2, hz + dz * fd / 2)
        if ix == 0:   # front and back flaps turn about x
            p.append(_bake(B(f'{name}_Flap{k}', (fw, fd, t), centre, c, bevel=0, rot=(math.atan2(dz, dy), 0, 0))))
        else:         # end flaps turn about y
            p.append(_bake(B(f'{name}_Flap{k}', (fd, fw, t), centre, c, bevel=0, rot=(0, -math.atan2(dz, dx), 0))))
    if contents:
        n = int(h * (0.55 if contents == 'papers' else 0.4) / 0.0145)   # the stack fills about half the box
        papers, top = _papers(name, w - 2 * t - 0.03, d - 2 * t - 0.03, t, n, seed)
        p += papers
        if contents == 'carton':          # a flattened cereal box leaning against the back wall
            p.append(_bake(B(name + '_Carton', (w * 0.55, 0.012, h * 0.75), (-w * 0.1, d / 2 - t - 0.05, top + h * 0.3), '#e8c35a',
                             bevel=0, rot=(math.radians(-12), 0, 0))))
            p.append(_bake(B(name + '_CartonBand', (w * 0.55, 0.014, 0.05), (-w * 0.1, d / 2 - t - 0.052, top + h * 0.38), '#d0402f',
                             bevel=0, rot=(math.radians(-12), 0, 0))))
        for b in range(4 if contents == 'papers' else 3):   # crumpled paper on top
            r = rnd.uniform(0.045, 0.06)
            x = rnd.uniform(-w / 2 + t + r + 0.02, w / 2 - t - r - 0.02)
            y = rnd.uniform(-d / 2 + t + r + 0.02, (d / 2 - t - r - 0.06) if contents == 'carton' else (d / 2 - t - r - 0.02))
            p.append(dio.blob(f'{name}_Crumple{b}', r, (x, y, top + r * 0.75), PAPER[b % len(PAPER)], subdiv=1, noise=0.28,
                              mat='DIO_Solid', seed=seed * 10 + b, angle=25))
    return p


def flat_bundle(name, size=(0.75, 0.55), sheets=7, colour='#c79a62', twine='#d8c39a'):
    """A bundle of flattened cardboard, sheets a little out of line, tied with twine both ways. Base z = 0."""
    w, d = size
    p = []
    for s in range(sheets):
        p.append(_bake(B(f'{name}_Sheet{s}', (w - (s % 3) * 0.02, d - (s % 2) * 0.03, 0.012), ((s % 2 - 0.5) * 0.02, ((s * 7) % 3 - 1) * 0.01,
                   0.006 + s * 0.013), colour if s % 3 else '#b98a55', bevel=0, rot=(0, 0, math.radians((s % 3 - 1) * 2.5)))))
    top = sheets * 0.013 + 0.004
    for k, (sx, sy) in enumerate([(w + 0.02, 0.012), (0.012, d + 0.02)]):
        p.append(B(f'{name}_Twine{k}T', (sx, sy, 0.008), (0, 0, top), twine, bevel=0))
        p.append(B(f'{name}_Twine{k}B', (sx, sy, 0.008), (0, 0, 0.0), twine, bevel=0))
        if k == 0:
            for side in (-1, 1):
                p.append(B(f'{name}_Twine{k}S{side}', (0.008, 0.012, top), (side * (w / 2 + 0.006), 0, top / 2), twine, bevel=0))
        else:
            for side in (-1, 1):
                p.append(B(f'{name}_Twine{k}S{side}', (0.012, 0.008, top), (0, side * (d / 2 + 0.006), top / 2), twine, bevel=0))
    p.append(dio.torus(name + '_Knot', 0.02, 0.006, (0, 0, top + 0.006), twine, rot=(0, 0, 0), segs=(12, 6)))
    return p


def bottle_crate(name, colour='#2f8a6e', cols=4, rows=3, seed=3):
    """A plastic bottle crate: walls with a lip and oval hand holes, a grid of dividers, and a glass bottle in most cells
    (green, brown and clear, a few lying empty). Built at the origin, base z = 0."""
    rnd = random.Random(seed)
    cw, h = 0.1, 0.24
    W, D = cols * cw + 0.03, rows * cw + 0.03
    p = [B(name + '_Floor', (W, D, 0.02), (0, 0, 0.01), colour, bevel=0.004)]
    for k, (sx, sy, ox, oy) in enumerate([(W, 0.015, 0, -D / 2), (W, 0.015, 0, D / 2), (0.015, D, -W / 2, 0), (0.015, D, W / 2, 0)]):
        p.append(B(f'{name}_Wall{k}', (sx, sy, h), (ox, oy, h / 2), colour, bevel=0.004))
        p.append(B(f'{name}_Lip{k}', (sx + (0.012 if sy < sx else 0), sy + (0.012 if sx < sy else 0), 0.02), (ox, oy, h - 0.01), colour, bevel=0.003))
    for side in (-1, 1):                                              # oval hand holes on the two ends (dark insets)
        p.append(B(f'{name}_Hole{side}', (0.004, 0.12, 0.04), (side * (W / 2 + 0.006), 0, h - 0.05), '#1e4d3e', bevel=0))
    for i in range(1, cols):
        p.append(B(f'{name}_DivX{i}', (0.008, D - 0.02, h * 0.7), (-W / 2 + 0.015 + i * cw, 0, h * 0.35), colour, bevel=0))
    for j in range(1, rows):
        p.append(B(f'{name}_DivY{j}', (W - 0.02, 0.008, h * 0.7), (0, -D / 2 + 0.015 + j * cw, h * 0.35), colour, bevel=0))
    glass = ('#3f7f4a', '#7a4a25', '#c8dfe4')
    for i in range(cols):
        for j in range(rows):
            if rnd.random() < 0.15:
                continue                                              # an empty cell
            x, y = -W / 2 + 0.015 + (i + 0.5) * cw, -D / 2 + 0.015 + (j + 0.5) * cw
            g = glass[rnd.randrange(3)]
            p.append(dio.lathe(f'{name}_Bottle{i}_{j}', [(0, 0.02), (0.033, 0.02), (0.034, 0.2), (0.016, 0.26), (0.013, 0.32),
                                                        (0.015, 0.33), (0.015, 0.34), (0, 0.34)], g, loc=(x, y, 0), segs=14))
            p.append(dio.cyl(f'{name}_Cap{i}_{j}', 0.016, 0.012, (x, y, 0.346), '#c9cfd4', verts=10, bevel=0))
    return p


# ---------------------------------------------------------------- the bench (the Settings shot)
def park_bench(name, length=1.7, wood='#2f7a6a', iron='#2f3438'):
    """A park bench: two cast-iron side frames (a curved leg and back support with an armrest), five seat slats and
    four back slats in painted wood, set between the frames. Built at the origin (sitting side facing -y), base z = 0."""
    p = []
    for side in (-1, 1):
        x = side * (length / 2 - 0.06)
        # the side frame: front leg, rear leg rising into the back support, a seat rail and an armrest
        p.append(dio.tube(f'{name}_Frame{side}', [(x, -0.24, 0.0), (x, -0.22, 0.2), (x, -0.2, 0.42), (x, 0.0, 0.44), (x, 0.2, 0.42),
                                                  (x, 0.22, 0.2), (x, 0.24, 0.0)], 0.025, iron, sides=10))
        p.append(dio.tube(f'{name}_Back{side}', [(x, 0.2, 0.42), (x, 0.24, 0.62), (x, 0.3, 0.86)], 0.022, iron, sides=10))
        p.append(dio.tube(f'{name}_Arm{side}', [(x, -0.26, 0.62), (x, -0.1, 0.64), (x, 0.12, 0.64), (x, 0.24, 0.62)], 0.022, iron, sides=10))
        p.append(dio.tube(f'{name}_ArmPost{side}', [(x, -0.22, 0.42), (x, -0.24, 0.62)], 0.02, iron, sides=10))
        for fy in (-0.24, 0.24):
            p.append(B(f'{name}_Foot{side}{fy}', (0.08, 0.08, 0.02), (x, fy, 0.01), iron, bevel=0.004))
    for s in range(5):                                                # seat slats
        p.append(B(f'{name}_Seat{s}', (length, 0.07, 0.035), (0, -0.17 + s * 0.085, 0.46), wood, bevel=0.008))
    for s in range(4):                                                # back slats, leaning back like the supports
        t = 0.2 + s * 0.2
        y, z = 0.21 + t * 0.09, 0.5 + t * 0.4
        p.append(B(f'{name}_BackSlat{s}', (length, 0.03, 0.07), (0, y + 0.025, z), wood, bevel=0.008, rot=(math.radians(-12), 0, 0)))
    return p


# ---------------------------------------------------------------- street trees (the Leaderboard shot, and the main menu)
def street_tree(name, base, height=7.2, crown=3.5, seed=1, greens=('#4f9a52', '#3d8445', '#5aa848', '#46904a'), wall_y=None):
    """A shady street tree (an angsana or rain tree): a tapered trunk with a root flare, six limbs that each fork into
    two twigs, and a broad, flat-topped crown made of about forty soft leaf clumps (one at every twig's end, the rest
    filling the dome), in four greens with darker clumps underneath. Replaces dio.tree's dozen big lumps, which looked
    chunky in the close and the overhead shots. <name>_Wood is solid; Sway_<name> is the crown (it sways in Unity).
    Every twig ends inside a clump, so nothing floats.
    wall_y: a building's front on the +y side (the far pavement's shophouses). Twigs and clumps are then held in front
    of it, so the crown grows out over the street instead of into the upper floors (14 Nov 2026: the first far trees
    passed into the shops' windows, parapets and roofs)."""
    rnd = random.Random(seed)
    bx, by, bz = base
    hold = (lambda v, room: v) if wall_y is None else (lambda v, room: min(v, wall_y - room))
    base_v = Vector((bx, by, bz))
    fork_z = bz + height * 0.48
    top_z = bz + height * 0.82
    wood = [dio.limb(name + '_Trunk', base_v, (bx, by, fork_z + 0.4), 0.32, 0.2, '#6e5236', verts=16),
            dio.cyl(name + '_Flare', 0.5, 0.5, (bx, by, bz + 0.25), '#6e5236', verts=16, r2=0.3, bevel=0)]
    ends = []
    for k in range(6):
        a = k / 6 * math.tau + rnd.uniform(-0.3, 0.3)
        start = Vector((bx, by, fork_z + rnd.uniform(-0.2, 0.5)))
        reach = crown * rnd.uniform(0.45, 0.62)
        mid = Vector((bx + math.cos(a) * reach * 0.5, hold(by + math.sin(a) * reach * 0.5, 0.9), fork_z + height * 0.16))
        wood.append(dio.limb(f'{name}_Limb{k}', start, mid, 0.16, 0.1, '#6e5236', verts=10))
        for t in (-1, 1):                                             # each limb forks into two twigs
            ta = a + t * rnd.uniform(0.35, 0.6)
            r2 = reach * rnd.uniform(0.85, 1.05)
            end = Vector((bx + math.cos(ta) * r2, hold(by + math.sin(ta) * r2, 1.75), top_z + rnd.uniform(-0.6, 0.3)))
            wood.append(dio.limb(f'{name}_Twig{k}{t}', mid, end, 0.1, 0.045, '#6e5236', verts=8))
            ends.append(end)
    wood_obj = dio.join(wood, name + '_Wood')
    dio.mark_standing(wood_obj)
    clumps = []
    for k, e in enumerate(ends):                                      # a clump on every twig's end
        clumps.append(dio.blob(f'{name}_Clump{k}', rnd.uniform(0.85, 1.15), e + Vector((0, 0, 0.15)), greens[k % 4], subdiv=3,
                               noise=0.22, seed=seed * 100 + k, scale=(1.15, 1.15, 0.8)))
    for k in range(34):                                               # the rest of the dome
        a = rnd.uniform(0, math.tau)
        d = crown * math.sqrt(rnd.uniform(0.0, 1.0)) * 0.85
        hz = top_z + 1.5 * (1 - (d / crown) ** 2) * rnd.uniform(0.45, 1.0)  # higher in the middle: a full dome
        under = k % 5 == 0
        r = rnd.uniform(0.75, 1.05)
        c = Vector((bx + math.cos(a) * d, hold(by + math.sin(a) * d, r * 1.2 * 1.3 + 0.08), hz - (0.7 if under else 0.0)))
        clumps.append(dio.blob(f'{name}_Fill{k}', r, c, '#356f3b' if under else greens[(k + 1) % 4], subdiv=3,
                               noise=0.24, seed=seed * 200 + k, scale=(1.2, 1.2, 0.78)))
    crown_obj = dio.join(clumps, 'Sway_' + name)
    dio.set_origin(crown_obj, Vector((bx, by, top_z - 0.6)))
    return wood_obj, crown_obj


def potted_plant(name, loc, kind='areca', glaze='#1f6f6a', band='#e8c35a', seed=1, facing=None):
    """Pot<name> (solid) and Sway_Plant<name> (the plant), standing at loc = (x, y, ground z). facing: the direction
    away from a wall behind it (radians), or None in the open."""
    x, y, z = loc
    pot = dio.assemble(glazed_pot('Pot' + name, glaze=glaze, band=band), 'Pot' + name, (x, y, z))
    top = Vector((x, y, z + 0.52 * 0.9))
    plant = (areca('Plant' + name, top, seed=seed, facing=facing) if kind == 'areca'
             else rubber_plant('Plant' + name, top, seed=seed, facing=facing))
    sway = dio.join(plant, 'Sway_Plant' + name, apply=True)
    dio.set_origin(sway, top)
    dio.mark_standing(pot)
    return pot, sway


# ---------------------------------------------------------------- shop awnings (14 Nov 2026, the developer's screenshots)
def _sheet(name, rows, colour, thick, mat='DIO_Solid'):
    """A thin sheet through rows of points (each row a list of (x, y, z) across the sheet), given a thickness on both
    sides of the points, so it shows from above and from below."""
    import bmesh
    me = bpy.data.meshes.new(name)
    bm = bmesh.new()
    grid = [[bm.verts.new(p) for p in row] for row in rows]
    for i in range(len(grid) - 1):
        for j in range(len(grid[i]) - 1):
            bm.faces.new([grid[i][j], grid[i][j + 1], grid[i + 1][j + 1], grid[i + 1][j]])
    bm.to_mesh(me); bm.free()
    o = bpy.data.objects.new(name, me)
    bpy.context.scene.collection.objects.link(o)
    s = o.modifiers.new('Thick', 'SOLIDIFY')
    s.thickness = thick
    s.offset = 0.0
    dio.select_only(o)
    bpy.ops.object.modifier_apply(modifier=s.name)
    return dio.finish(o, colour, mat=mat, bevel=0, smooth=True, angle=35)


def _panel(name, pts, axis, at, colour, thick):
    """A flat, convex panel through the points (two coordinates each), standing at `at` on the given axis ('x': the
    points are (y, z); 'y': the points are (x, z)), with a thickness on both sides."""
    import bmesh
    me = bpy.data.meshes.new(name)
    bm = bmesh.new()
    vs = [bm.verts.new((at, a, b) if axis == 'x' else (a, at, b)) for a, b in pts]
    bm.faces.new(vs)
    bm.to_mesh(me); bm.free()
    o = bpy.data.objects.new(name, me)
    bpy.context.scene.collection.objects.link(o)
    s = o.modifiers.new('Thick', 'SOLIDIFY')
    s.thickness = thick
    s.offset = 0.0
    dio.select_only(o)
    bpy.ops.object.modifier_apply(modifier=s.name)
    return dio.finish(o, colour, bevel=0, smooth=False)


def shop_awning(name, width=4.1, proj=0.85, drop=0.5, valance=0.15, stripes=12, c1='#d0402f', c2='#f4f1ea',
                frame='#3a4148', thick=0.012, segs=8):
    """A curved (quarter-round) striped canvas shop awning, after the developer's screenshots (14 Nov 2026: the flat
    striped boards "need a curve and it misplaced"). Its back edge runs along the x axis at the origin (fixed to the
    shop's pillars); the canvas leaves it level, curves out towards -y (the street) and ends hanging straight down,
    `proj` out and `drop` lower, with a scalloped valance below that. Stripes run front to back; the two end panels
    close the curve and are bolted to the pillars' fronts; a steel rail along the back edge and a curved rib inside each
    end panel carry it. Returns the parts (the canvas stripes and valance tabs in two colours, the ends, the frame)."""
    prof = [(-proj * math.sin(a), -drop * (1 - math.cos(a))) for a in
            (k / segs * math.pi / 2 for k in range(segs + 1))]
    sw = width / stripes
    p = []
    for j in range(stripes):
        x0, x1 = -width / 2 + j * sw, -width / 2 + (j + 1) * sw
        c = c1 if j % 2 == 0 else c2
        p.append(_sheet(f'{name}_Stripe{j}', [[(x0, y, z), (x1, y, z)] for y, z in prof], c, thick))
        # the valance tab under this stripe: straight sides, a shallow scallop at the bottom; it starts 1 cm up inside
        # the canvas's last row so the two meet
        zb, depth, cx = -drop - valance + 0.06, 0.06, (x0 + x1) / 2
        tab = [(x0, -drop + 0.01), (x1, -drop + 0.01), (x1, zb)]
        tab += [(cx + sw / 2 * math.cos(math.pi * k / 6), zb - depth * math.sin(math.pi * k / 6)) for k in range(1, 6)]
        tab += [(x0, zb)]
        p.append(_panel(f'{name}_Valance{j}', tab, 'y', -proj, c, thick))
    # the end panels reach 5 cm behind the canvas's back edge, as far as the rail, so both meet the pillars' fronts
    end = [(0.05, 0.0)] + prof[1:] + [(0.05, -drop)]
    for side in (-1, 1):
        p.append(_panel(f'{name}_End{side}', end, 'x', side * (width / 2 + thick / 2), c1, thick))
        rib = [(side * (width / 2 - 0.03), y * 0.97 + 0.0, z * 0.97 - 0.012) for y, z in prof]
        p.append(dio.tube(f'{name}_Rib{side}', rib, 0.01, frame, smooth=False, sides=6))
    p.append(dio.tube(name + '_Rail', [(-width / 2, 0.025, -0.012), (width / 2, 0.025, -0.012)], 0.025, frame, sides=8))
    return p
