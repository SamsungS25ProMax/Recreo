"""Extra detail for Diorama_Menu (8 Nov 2026, the developer: more detail, no visible edges). The menu scene itself was
built step by step through the Blender MCP (no single script); this adds the later props on top and can be run again
(it removes its own Det_ objects, and the first, simple Bicycle, first). Run with Diorama_Menu.blend open:
    exec(open(r"D:/Recreo/Recreo/BlenderSource/Dioramas/build_menu_details.py").read())

Version 2 (8 Nov 2026, Iteration 27; v1 archived in Archive/Dioramas_v1/): the developer found the scooters and the
bicycle "terrible" and clipping. The box scooters had sunk 0.3 m into the pavement and stood in the street trees'
trunks, the cars 0.5 m into the road. Now the vehicles are dio_kit's real-part models (scooter, car, bicycle),
placed with dio.place_on_ground() and checked with dio.clash_report(); the kopitiam's stools and marble tables come
from kitchen_props."""
import bpy, bmesh, math, random, sys, importlib.util
from mathutils import Vector


def load(n):
    spec = importlib.util.spec_from_file_location('dio' if n == 'dio_kit' else n,
                                                  rf"D:/Recreo/Recreo/BlenderSource/Dioramas/{n}.py")
    m = importlib.util.module_from_spec(spec); sys.modules[spec.name] = m; spec.loader.exec_module(m)
    return m


dio = load('dio_kit')
kp = load('kitchen_props')
yp = load('yard_props')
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

# striped canvas canopies over the shopfronts, propped open: fixed to the shop sign at the back, with the front edge
# raised (z 3.8), so the camera, which looks down from across the street, still sees the shop signs (z 3.06-3.68)
# and the lanterns under them.
# 10 Nov 2026 (Iteration 29), built from its two edges instead of a middle and an angle:
# - the front bar hung 0.5 m under the raised edge, touching nothing: it now sits under that edge. A canopy sloping
#   DOWN to the street was tried and dropped: from the camera it hides most of every shop sign and the lanterns' tops;
# - the canvas ran on through the shop sign to the pillars behind it: it now ends 1 cm inside the sign's front;
# - no canopy where a street tree stands in front of the shop (k = -1 and 7: since the far trees moved back from the
#   kerb to y 5.7, their trunks at x -17 and 17.5 passed through those two canopies).
# 14 Nov 2026: these flat canopies are replaced by curved awnings under the signs (build_menu_closeups.py, step 6,
# which also removes any Det_Awning* left in the file), after the developer's screenshots ("they need a curve and it
# misplaced"). Kept switched off here so running this script again doesn't bring them back.
BUILD_FLAT_CANOPIES = False
pal = [('#d0402f', '#f4f1ea'), ('#2f8a57', '#f4f1ea'), ('#2f62b8', '#f4f1ea'), ('#e8c35a', '#f4f1ea')]
AWN_TILT = math.radians(-22)                       # about X: negative raises the front (street) edge
AWN_FRONT_Y, AWN_FRONT_Z = 5.655, 3.801            # the raised front edge
AWN_BACK_Y = 6.63                                  # the back edge, in the sign's front (the signs span y 6.62-6.74)
AWN_DEPTH = (AWN_BACK_Y - AWN_FRONT_Y) / math.cos(AWN_TILT)
AWN_Y = (AWN_FRONT_Y + AWN_BACK_Y) / 2
AWN_Z = AWN_FRONT_Z + AWN_DEPTH / 2 * math.sin(AWN_TILT)
for k in (range(-2, 9) if BUILD_FLAT_CANOPIES else ()):
    if k in (-1, 7):
        continue
    cx = -13.8 + 4.6 * k
    c1, c2 = pal[(k + 2) % len(pal)]
    stripes = []
    for j in range(6):
        stripes.append(B(f'Det_Awning{k}_{j}', (0.62, AWN_DEPTH, 0.04), (cx - 1.6 + j * 0.64, AWN_Y, AWN_Z), c1 if j % 2 else c2,
                         bevel=0, smooth=False, rot=(AWN_TILT, 0, 0)))
    dio.join(stripes, f'Det_Awning{k}')
    B(f'Det_AwningRail{k}', (3.9, 0.05, 0.05), (cx, AWN_FRONT_Y + 0.024, AWN_FRONT_Z - 0.039), '#3a4148', bevel=0)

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

# ---------------------------------------------------------------- 10 Nov 2026 (Iteration 28), from the developer's screenshot
# 1. The street trees stood with their roots on the kerb. Each tree (its wood and its canopy) moves back from the kerb
#    to a fixed line and gets a tree pit in the pavement. Safe to run again: the move is to a line, not by a step.
from mathutils import Vector as _V
dg = bpy.context.evaluated_depsgraph_get()
for tree, target_y, pave in (('TreeFarLeft', 5.7, 0.22), ('TreeFarRight', 5.7, 0.22), ('TreeNearLeft', -3.9, 0.18),
                             ('TreeNearRight', -3.9, 0.18)):
    wood, canopy = bpy.data.objects.get(tree + '_Wood'), bpy.data.objects.get('Sway_' + tree)
    if wood is None:
        print('no tree', tree)
        continue
    ev = wood.evaluated_get(dg)
    vs = [wood.matrix_world @ v.co for v in ev.data.vertices]
    zmin = min(v.z for v in vs)
    foot = [v for v in vs if v.z < zmin + 0.05]
    cx, cy = sum(v.x for v in foot) / len(foot), sum(v.y for v in foot) / len(foot)
    dy, dz = target_y - cy, (pave + 0.01) - zmin
    for o in (wood, canopy):
        if o is not None:
            o.location.y += dy
            o.location.z += dz
    dio.mark_standing(wood)
    yp.tree_pit('Det_TreePit_' + tree, cx, target_y, pave, size=1.5)
bpy.context.view_layer.update()

# 2. The lanterns were a bit too big: 70 % of their size, from the point they hang from (once only).
for o in bpy.data.objects:
    if 'Lantern' in o.name and o.type == 'MESH' and not o.get('shrunk'):
        o.scale = (o.scale.x * 0.7, o.scale.y * 0.7, o.scale.z * 0.7)
        o['shrunk'] = True

# 3. The recycling sign: the plain green board goes; a proper sign stands in its place.
old_sign = [o for o in bpy.data.objects if o.name.startswith(('RecycleSign', 'RecycleMark'))]
sign_at = None
for o in old_sign:
    if o.name == 'RecycleSignPost':
        sign_at = (o.matrix_world.translation.x, o.matrix_world.translation.y)
    bpy.data.objects.remove(o, do_unlink=True)
if sign_at is None:
    sign_at = (0.0, -2.9)
dio.mark_standing(dio.place_on_ground(yp.recycle_sign, 'Det_RecycleSign', sign_at[0], sign_at[1], sink=0.0, height=2.6))

# 4. The four bins become the v3 bins (10 Nov 2026): the game's own models again, now with their logos. This scene is
#    coloured by vertex colours (no image textures), so each logo is built here from the same flat shapes the logo
#    image is drawn from (BlenderSource/Recreo3DAssets/Scripts/bin_logos.py). A logo PNG swapped in the game later
#    does not change these bins: run this script and export again.
_spec = importlib.util.spec_from_file_location('bin_logos', r"D:/Recreo/Recreo/BlenderSource/Recreo3DAssets/Scripts/bin_logos.py")
bin_logos = importlib.util.module_from_spec(_spec); _spec.loader.exec_module(bin_logos)


def _bounds(objs):
    pts = [o.matrix_world @ _V(c) for o in objs for c in o.bound_box]
    return _V((min(p.x for p in pts), min(p.y for p in pts), min(p.z for p in pts))),         _V((max(p.x for p in pts), max(p.y for p in pts), max(p.z for p in pts)))


def _srgb(c):
    return tuple(12.92 * v if v <= 0.0031308 else 1.055 * v ** (1 / 2.4) - 0.055 for v in c[:3])


for NAME in ('PAPER', 'PLASTIC_METAL', 'GLASS', 'GENERAL'):
    old = bpy.data.objects.get('Bin_' + NAME)
    if old is None:
        print('no bin', NAME)
        continue
    lo, hi = _bounds([old])
    spot, height = _V(((lo.x + hi.x) / 2, (lo.y + hi.y) / 2, lo.z)), hi.z - lo.z
    bpy.data.objects.remove(old, do_unlink=True)
    # The ground under the bin, measured now, while no bin stands there. (Measured after placing the new bin, the
    # ray hit the bin's own back handle and the bin was lifted 1.4 m: seen on 10 Nov 2026, Iteration 29.) The highest
    # of five points, so a groove between paving tiles cannot lower it.
    bpy.context.view_layer.update()
    _g = [dio.ground_at(spot.x + dx, spot.y + dy)[0] for dx, dy in ((0, 0), (0.25, 0.2), (-0.25, 0.2), (0.25, -0.2), (-0.25, -0.2))]
    ground_z = max(g for g in _g if g <= min(_g) + 0.08)               # a point that hit some other object is left out
    before = set(bpy.data.objects.keys())
    bpy.ops.import_scene.fbx(filepath=rf"D:/Recreo/Recreo/Assets/_Project/Art/Models/Bins/Bin_{NAME}.fbx")
    bpy.context.view_layer.update()
    parts = [o for o in bpy.data.objects if o.name not in before]
    meshes = []
    for o in parts:
        if o.type != 'MESH':
            continue
        world = o.matrix_world.copy()
        o.parent = None
        o.matrix_world = world
        if o.name.split('.')[0].endswith('_Logo'):
            # the logo square: its picture, as flat shapes in the square's own plane
            vs = [world @ v.co for v in o.data.vertices]
            c = sum(vs, _V()) / len(vs)
            up = _V((0, 0, 1))
            nrm = (world.to_3x3() @ o.data.polygons[0].normal).normalized()
            upf = (up - nrm * up.dot(nrm)).normalized()
            right = upf.cross(nrm).normalized()
            half = max(abs((v - c).dot(right)) for v in vs)
            label = next(p for p in parts if p.name.split('.')[0].endswith('_Label'))
            panel = _srgb(tuple(next(nd for nd in label.data.materials[0].node_tree.nodes if nd.type == 'BSDF_PRINCIPLED').inputs['Base Color'].default_value))
            bm = bmesh.new()
            cols = []
            for k, (pts, key) in enumerate(bin_logos.LOGOS[NAME]):
                f = bm.faces.new([bm.verts.new(c + right * ((x - 0.5) * 2 * half) + upf * ((y - 0.5) * 2 * half) + nrm * (0.0004 * (k + 1)))
                                  for x, y in pts])
                f.normal_update()
                if f.normal.dot(nrm) < 0:
                    f.normal_flip()
                cols.append(bin_logos.colour(NAME, key, panel))
            me = bpy.data.meshes.new(f'Bin_{NAME}_LogoShapes')
            bm.to_mesh(me); bm.free()
            lg = bpy.data.objects.new(f'Bin_{NAME}_LogoShapes', me)
            bpy.context.scene.collection.objects.link(lg)
            dio.finish(lg, '#ffffff', bevel=0, smooth=False)
            ca = me.color_attributes['Col']
            for poly, colr in zip(me.polygons, cols):
                lin = tuple(v / 12.92 if v <= 0.04045 else ((v + 0.055) / 1.055) ** 2.4 for v in colr) + (1.0,)
                for li in poly.loop_indices:
                    ca.data[li].color = lin
            meshes.append(lg)
            bpy.data.objects.remove(o, do_unlink=True)
            continue
        base = tuple(next(nd for nd in o.data.materials[0].node_tree.nodes if nd.type == 'BSDF_PRINCIPLED').inputs['Base Color'].default_value)
        o.data.materials.clear()
        o.data.materials.append(dio.material('DIO_Solid'))
        dio.paint(o, base)
        for c2 in list(o.users_collection):
            c2.objects.unlink(o)
        dio.collection().objects.link(o)
        meshes.append(o)
    for o in [o for o in bpy.data.objects if o.name not in before and o.type != 'MESH']:
        bpy.data.objects.remove(o, do_unlink=True)
    b = dio.join(meshes, 'Bin_' + NAME)
    bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
    lo, hi = _bounds([b])
    k = height / (hi.z - lo.z)
    dio.set_origin(b, _V(((lo.x + hi.x) / 2, (lo.y + hi.y) / 2, lo.z)))
    b.scale = (k, k, k)
    b.location = spot
    b.location.z = ground_z - 0.002                                    # on the pavement (the first bins hung 2 cm above it)
    dio.mark_standing(b)

new = [o.name for o in bpy.data.objects if o.name.startswith(('Det_Scooter', 'Det_Car', 'Det_Bicycle', 'Det_Table', 'Det_Stool',
                                                                'Det_RecycleSign', 'Bin_'))]
print('clashes', dio.clash_report(new, ignore_prefix=('Det_Cup', 'Det_Glass')))
dio.checks()
print('details', dio.triangles())
