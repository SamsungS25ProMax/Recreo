"""v1.8 (14 Nov 2026): the main menu town reworked for the four new camera shots (DioramaCamera_RecyclingGuide,
_Achievements, _Leaderboard, _Settings, saved in Diorama_Menu.blend). The developer: "Main Menu need rework since Camera
will show close up asset", "Do it step-by-step for better output", and ask before going over about 450k triangles.

Run with Diorama_Menu.blend open (after build_menu_details.py and fix_menu_gaps.py, if those are run again):
    exec(open(r"D:/Recreo/Recreo/BlenderSource/Dioramas/build_menu_closeups.py", encoding="utf-8").read())
It removes and rebuilds its own objects (the Pot*/Sway_Plant* plants and every Kopi_* object), so it can be run again.
The props are in menu_props.py; each was checked close up in a preview row before it was placed.
"""
import bpy, math, sys, importlib.util
from mathutils import Vector


def _load(n, alias):
    spec = importlib.util.spec_from_file_location(alias, rf"D:/Recreo/Recreo/BlenderSource/Dioramas/{n}.py")
    m = importlib.util.module_from_spec(spec); sys.modules[alias] = m; spec.loader.exec_module(m)
    return m


dio = _load('dio_kit', 'dio')
mp = _load('menu_props', 'menu_props')
dio.LOD = 'high'


def ground(x, y, r=0.15, top=1.2):
    """The ground under (x, y): the highest of five rays (a single ray can fall into a paving groove). The rays start
    1.2 m up, below the five-foot way's ceiling and any tall prop (14 Nov 2026: started at 3 m, a ray landed on top of a
    door stack and stood a pot 3 m up)."""
    return max(dio.ground_at(x + dx, y + dy, top=top)[0] for dx, dy in ((0, 0), (r, r), (-r, r), (r, -r), (-r, -r)))


# everything this script makes is removed first, so nothing it built last time is mistaken for the ground; so are the
# older props these steps replace (the first time only: the drop-off's slabs, crate and giant bottles, the one-piece bench)
OLD = ('Cardboard', 'BottleCrate', 'Bottle0', 'Bottle1', 'Bottle2', 'Det_Awning')   # Det_Awning*: the flat canopies (step 6)
for o in [o for o in bpy.data.objects if o.name.startswith(('Kopi_', 'Drop_', 'Park_', 'Awn_')) or o.name.startswith(OLD)
          or o.name == 'Bench']:
    bpy.data.objects.remove(o, do_unlink=True)
bpy.context.view_layer.update()


# ---------------------------------------------------------------- step 1a: the five-foot way's potted plants
# Nine identical pots with one green blob each became glazed pots (four glazes) with an areca palm or a rubber plant,
# alternating. 25 cm further forward than the old pots, and grown away from the wall (facing = -y), so no frond passes
# into the shopfronts behind them.
FIVE_FOOT_PLANTS_Y = 8.6
spots = []
for i in range(20):
    old = bpy.data.objects.get(f'Pot{i}')
    if old is not None:
        spots.append((i, old.location.x))
    for n in (f'Pot{i}', f'Sway_Plant{i}'):
        o = bpy.data.objects.get(n)
        if o is not None:
            bpy.data.objects.remove(o, do_unlink=True)
bpy.context.view_layer.update()
GLAZES = [('#1f6f6a', '#e8c35a'), ('#2f5fa8', '#f4f1ea'), ('#a84432', '#e8c35a'), ('#2f8a57', '#f4f1ea')]
COMPACT = {1, 2}      # the two plants either side of the kopitiam's front: rubber plants (an areca's side fronds reach the fridge)
for k, (i, x) in enumerate(spots):
    g, b = GLAZES[k % len(GLAZES)]
    kind = 'rubber' if (i in COMPACT or k % 2) else 'areca'
    mp.potted_plant(str(i), (x, FIVE_FOOT_PLANTS_Y, ground(x, FIVE_FOOT_PLANTS_Y) - 0.003), kind=kind,
                    glaze=g, band=b, seed=40 + k, facing=-math.pi / 2)

# ---------------------------------------------------------------- step 1b: the kopitiam's open front (Shop1)
# Shop1's front was one flat glowing panel (Shop1_ShopGlass, x -11.05..-7.35, y 9.32..9.38). The glow stays as the lit
# interior; in front of it: folding doors pushed to the left, a drinks stall, a drinks fridge, a chalk menu board and a
# wall clock. Kept clear of the potted plants at x -11.1 and -7.37.
for o in [o for o in bpy.data.objects if o.name.startswith('Kopi_')]:
    bpy.data.objects.remove(o, do_unlink=True)
bpy.context.view_layer.update()
FRONT_Y = 9.24        # the window bars (Shop1_ShopMullion*) stand 7 cm in front of the glass (y 9.25): keep in front of them
z0 = ground(-9.3, 9.0)
dio.mark_standing(dio.assemble(mp.folding_doors('Kopi_Doors', panels=3, fold=70), 'Kopi_Doors', (-10.70, FRONT_Y, z0)))
dio.mark_standing(dio.assemble(mp.drinks_stall('Kopi_Stall'), 'Kopi_Stall', (-9.45, FRONT_Y - 0.32, z0)))
dio.mark_standing(dio.assemble(mp.drinks_fridge('Kopi_Fridge'), 'Kopi_Fridge', (-8.15, FRONT_Y - 0.33, z0)))
# the menu board and the clock hang on the window bars: their backs on the bars' front (y 9.25)
dio.assemble(mp.menu_board('Kopi_Menu'), 'Kopi_Menu', (-9.45, 9.25 - 0.02, z0 + 2.3))
dio.assemble(mp.wall_clock('Kopi_Clock'), 'Kopi_Clock', (-8.15, 9.248, z0 + 2.55), lean=math.pi / 2)

# ---------------------------------------------------------------- step 2: the recycling drop-off (the Recycling Guide shot)
# Three metre-wide cardboard slabs with a string each and a crate almost a metre wide with six giant bottles became
# real-sized things: two bundles of flattened cardboard tied with twine with an open box on top, a second box on the
# ground, and a 6 x 4 bottle crate of green, brown and clear bottles.
# Later the same day, from the developer's screenshot ("the box doesn't have a hole"): the boxes are hollow, with their
# flaps hinged at the rim and opened out (the front one hanging down), and paper for recycling inside.
# Each layer rests on the one below: a bundle's twine runs 4 mm under its bottom sheet and 4 mm over its top one, so the
# bundle is lifted 4 mm and each layer goes 0.103 m (the bundle's full height with its twine) above the last.
LAYER = 0.103
g = ground(1.05, -3.4) + 0.004
dio.mark_standing(dio.assemble(mp.flat_bundle('Drop_Bundle0'), 'Drop_Bundle0', (1.05, -3.4, g), rot=0.1))
dio.assemble(mp.flat_bundle('Drop_Bundle1', size=(0.72, 0.52)), 'Drop_Bundle1', (1.07, -3.39, g + LAYER), rot=-0.06)
dio.assemble(mp.cardboard_box('Drop_Box0', seed=2), 'Drop_Box0', (1.03, -3.41, g + 2 * LAYER - 0.004), rot=0.08)
g = ground(1.85, -3.15)
dio.mark_standing(dio.assemble(mp.cardboard_box('Drop_Box1', size=(0.56, 0.42, 0.4), flaps=(250, 120, 150, 140),
                                                contents='carton', seed=5), 'Drop_Box1', (1.85, -3.15, g), rot=-0.2))
g = ground(2.6, -3.3)
dio.mark_standing(dio.assemble(mp.bottle_crate('Drop_Crate', cols=6, rows=4), 'Drop_Crate', (2.6, -3.3, g), rot=0.05))

# ---------------------------------------------------------------- step 3: the bench (the Settings shot)
# A flat seat and back on simple legs became a slatted park bench with cast-iron sides and armrests, facing the camera.
g = ground(-4.5, -3.2)
dio.mark_standing(dio.assemble(mp.park_bench('Park_Bench'), 'Park_Bench', (-4.5, -3.2, g)))

# ---------------------------------------------------------------- step 5: the four street trees (Leaderboard and main menu)
# dio.tree's crowns of a dozen big lumps looked chunky from above; menu_props.street_tree gives an angsana-like tree:
# forking limbs and a full dome of about 40 soft clumps. Same names (TreeX_Wood, Sway_TreeX: the sway list and the tree
# pits of build_menu_details.py still match) and the same spots: the trunks' feet, measured once from the old trees.
TREES = {'TreeNearLeft': (-15.5, -3.9), 'TreeNearRight': (16.0, -3.9), 'TreeFarLeft': (-17.0, 5.7), 'TreeFarRight': (17.5, 5.7)}
for k, (tname, (tx, ty)) in enumerate(TREES.items()):
    for n in (tname + '_Wood', 'Sway_' + tname):
        o = bpy.data.objects.get(n)
        if o is not None:
            bpy.data.objects.remove(o, do_unlink=True)
    bpy.context.view_layer.update()
    tz = ground(tx, ty, r=0.05, top=1.0)          # the soil in the tree pit
    # the far trees stand 1.2 m in front of the shophouses (shutters at y 6.88): their crowns grow out over the street
    mp.street_tree(tname, (tx, ty, tz - 0.02), seed=11 + k, height=7.0 if 'Near' in tname else 7.4,
                   wall_y=6.85 if 'Far' in tname else None)

# ---------------------------------------------------------------- step 6: the shop awnings and signs (14 Nov 2026)
# The developer's screenshots: the flat striped canopies "need a curve and it misplaced". They were boards fixed
# halfway up each shop sign, raised towards the street, so they crossed the sign. Now each is a curved striped awning
# (menu_props.shop_awning) UNDER the sign: its rail and end panels fixed to the fronts of the shop's two pillars
# (y 7.04), the canvas passing 2 cm under the sign and curving down towards the street, its scallops about 2.3 m above
# the pavement. The signs hung 10 cm under the cornice, held only by the old canopies: each now meets the cornice above it.
# Same shops and colours as before (none where a far street tree stands: Shop7 and Shop8).
AWN_COLOURS = [('#d0402f', '#f4f1ea'), ('#2f8a57', '#f4f1ea'), ('#2f62b8', '#f4f1ea'), ('#e8c35a', '#f4f1ea')]
PILLAR_FRONT_Y = 7.04
O = bpy.data.objects
for n in range(11):
    sign, panel, cornice = O.get(f'Shop{n}_Sign'), O.get(f'Shop{n}_SignPanel'), O.get(f'Shop{n}_Cornice')
    if sign is None or cornice is None:
        continue
    z_sign = max((sign.matrix_world @ v.co).z for v in sign.data.vertices)
    z_cornice = min((cornice.matrix_world @ v.co).z for v in cornice.data.vertices)
    for o in (sign, panel):
        if o is not None:
            o.location.z += z_cornice - z_sign          # moves to a line, so running it again changes nothing
bpy.context.view_layer.update()
for n in range(11):
    if n in (7, 8):
        continue
    sign = O[f'Shop{n}_Sign']
    xs = [(sign.matrix_world @ v.co).x for v in sign.data.vertices]
    cx = (min(xs) + max(xs)) / 2
    k = round((cx + 13.8) / 4.6)                        # the old canopy's index, for the same colours
    c1, c2 = AWN_COLOURS[(k + 2) % len(AWN_COLOURS)]
    z_bottom = min((sign.matrix_world @ v.co).z for v in sign.data.vertices)
    # the rail (5 cm deep, behind the canvas's back edge) and the end panels end on the pillars' fronts
    dio.assemble(mp.shop_awning(f'Awn_Shop{n}', width=4.1, c1=c1, c2=c2), f'Awn_Shop{n}',
                 (cx, PILLAR_FRONT_Y - 0.05, z_bottom - 0.005))

made = [o.name for o in bpy.data.objects if o.name.startswith(('Kopi_', 'Drop_', 'Park_', 'Pot', 'Sway_Plant', 'Tree', 'Sway_Tree',
                                                              'Awn_')) and not o.name.startswith('TreePit')]
made += [f'Shop{n}_{p}' for n in range(11) for p in ('Sign', 'SignPanel')]
if globals().get('RUN_CHECKS', True):
  own = lambda a, b: a.replace('Sway_Plant', '').replace('Pot', '') == b.replace('Sway_Plant', '').replace('Pot', '')
  clashes = [c for c in dio.clash_report(made) if not own(c[0], c[1])]
  print('clashes:', clashes or 'none')
  print('floating:', dio.float_report(made) or 'none')
print('triangles:', dio.triangles())
