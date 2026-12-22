"""The stray cat's two gaits (D116). Run after build_stray_cat.py, with Blender 5.2.5 in background mode:
    blender.exe -b StrayCat.blend --python-exit-code 1 -P animate_stray_cat.py [-- sheet.png]
Writes StrayCat.fbx with two looping clips, one stride each. He runs on the spot; the game moves him one STRIDE per loop.
  Trot:   the diagonal legs step together, his back stays level (he comes in and carries the item).
  Gallop: back feet, then front feet; his spine stretches out, then folds until the back feet land ahead of where the
          front feet left (he is startled and flees).
A paw on the ground moves back exactly as fast as he moves forward, so it never slides. The knees and elbows follow from
where the paws are (inverse kinematics). Everything turns in the side view: x forward, z up."""
import bpy, math, os, sys
from mathutils import Matrix, Vector
HERE = os.path.dirname(os.path.abspath(__file__))
ART = os.path.normpath(os.path.join(HERE, '..', '..', 'Assets', '_Project', 'Art', 'Models', 'Characters'))
FRAMES = 24
arm = bpy.data.objects['Cat_Rig']; sc = bpy.context.scene
REST = {b.name: b.matrix_local.copy() for b in arm.data.bones}
HEAD = {b.name: b.head_local.copy() for b in arm.data.bones}; TAIL = {b.name: b.tail_local.copy() for b in arm.data.bones}
PARENT = {b.name: b.parent.name if b.parent else None for b in arm.data.bones}
TAU = 2 * math.pi
def wave(t, peak): return math.cos(TAU * (t - peak))                     # 1 at peak, -1 half a stride later
def turn(v, d): c, s = math.cos(math.radians(d)), math.sin(math.radians(d)); return Vector((v[0] * c - v[1] * s, v[0] * s + v[1] * c))
def xz(v): return Vector((v.x, v.z))
def angle(v): return math.degrees(math.atan2(v[1], v[0]))
def rest_angle(b): return angle(xz(TAIL[b] - HEAD[b]))
def length(b): return xz(TAIL[b] - HEAD[b]).length
def wrap(d): return (d + 180) % 360 - 180
def keys(table, u):                                                       # smooth through (u, value) pairs
    for (a, va), (b, vb) in zip(table, table[1:]):
        if u <= b: k = (u - a) / (b - a); return va + (vb - va) * k * k * (3 - 2 * k)
    return table[-1][1]

SIZE = HEAD['FrontUpN'].z / 0.42                                          # shorter legs take shorter, lower steps
GAITS = {
    # stride: how far one loop carries him; land: when each paw lands; duty: the share of the stride it stays down
    'Trot': dict(stride=0.95 * SIZE, land=dict(BackN=0.0, FrontF=0.03, BackF=0.5, FrontN=0.53), duty=(0.46, 0.46), centre=(-0.01, 0.0),
                 lift=(0.10, 0.075), crouch=-0.012, bob=0.012, bob_peak=0.24, fold=1.5, spine=(0, 0), pitch=(0, 0),
                 neck=30, head=-4, tail=(-38, -52, -60, -62, -78, -96), sway=5, blade=16),
    'Gallop': dict(stride=1.7 * SIZE, land=dict(BackF=0.0, BackN=0.09, FrontN=0.44, FrontF=0.55), duty=(0.26, 0.25), centre=(0.0, 0.05),
                   lift=(0.15, 0.13), crouch=-0.04, bob=0.022, bob_peak=0.40, fold=0, spine=(11, 15), pitch=(5, 0.18),
                   neck=20, head=-9, tail=(-10, -16, -20, -20, -16, -12), sway=9, blade=20),
}
worst = 0
def two_bones(a, target, la, lb, side):
    """The angle of the upper bone so a chain of two reaches the target; side: which way the joint bends."""
    global worst
    d = target - a; dist = d.length; most = (la + lb) * 0.998
    if dist > most: worst = max(worst, dist - most); target = a + d * (most / dist); dist = most
    k = max(-1, min(1, (la * la + dist * dist - lb * lb) / (2 * la * dist)))
    up = angle(d) + side * math.degrees(math.acos(k))
    joint = a + turn((la, 0), up)
    return up, angle(target - joint)

def foot(g, leg, t):
    """Where a paw's tip is relative to its place under him, how far it is turned, and how far through the stance."""
    front = leg.startswith('Front'); duty = g['duty'][0 if front else 1]; step = g['stride'] * duty
    u = (t - g['land'][leg]) % 1
    if u < duty:
        k = u / duty
        x, z = step * (0.5 - k), 0
        paw = keys([(0, 14), (0.35, 0), (0.7, -14), (1, -48)] if front else [(0, 10), (0.4, 0), (0.7, -14), (1, -50)], k)
    else:
        k = (u - duty) / (1 - duty); v = -g['stride'] * (1 - duty)         # leaves and lands at the ground's speed
        h00, h10, h01, h11 = 2 * k**3 - 3 * k**2 + 1, k**3 - 2 * k**2 + k, -2 * k**3 + 3 * k**2, k**3 - k**2
        x = h00 * -step / 2 + h10 * v * 0.55 + h01 * step / 2 + h11 * v * 0.55
        z = SIZE * g['lift'][0 if front else 1] * math.sin(math.pi * k ** 0.85) ** 1.4
        paw = keys([(0, -48), (0.3, -100), (0.62, -62), (0.88, 16), (1, 14)] if front else [(0, -50), (0.3, -72), (0.65, -34), (0.9, 12), (1, 10)], k)
    return x + g['centre'][0 if front else 1], z, paw

def pose(g, t):
    turned, place = {}, {}                                                 # how far each bone is turned; where it starts
    def put(b, d):
        p = PARENT[b]; turned[b] = d
        if p: place[b] = place[p] + turn(xz(HEAD[b] - HEAD[p]), turned[p])
    fold = wave(t, 0.93); fold = fold if fold > 0 else fold * 0.45           # 1 = folded, below 0 = stretched out
    place['Body'] = xz(HEAD['Body']) + Vector((0, g['crouch'] + g['bob'] * math.cos(2 * TAU * (t - g['bob_peak'])) + g['spine'][0] * 0.0035 * max(fold, 0)))
    pitch = g['pitch'][0] * wave(t, g['pitch'][1])
    ripple = g['fold'] * math.cos(2 * TAU * t)
    put('Body', pitch)
    put('Chest', pitch - g['spine'][0] * fold * 0.6 - ripple); put('Ribs', pitch - g['spine'][0] * fold * 1.7 - ripple)
    put('Loin', pitch + g['spine'][1] * fold * 0.7 + ripple); put('Hips', pitch + g['spine'][1] * fold * 2.0 + ripple)
    put('Neck', 0)                                                         # his head keeps its height while the body moves
    level = HEAD['Head'].z + g['crouch'] - (0.055 if g['spine'][0] else 0)
    aim = math.degrees(math.asin(max(-0.2, min(0.95, (level - place['Neck'][1]) / length('Neck')))))
    put('Neck', wrap(0.65 * aim + 0.35 * g['neck'] - rest_angle('Neck'))); put('Head', g['head'] + pitch * 0.25)
    for i in range(6): put(f'Tail{i + 1}', g['tail'][i] + turned['Hips'] * 0.35 + g['sway'] * (0.4 + i * 0.2) * math.sin(TAU * t * (1 if g['spine'][0] else 2) - i * 0.75))
    for n in 'NF':
        x, z, paw = foot(g, 'Front' + n, t)
        put('Blade' + n, turned['Ribs'] * 0.6 + g['blade'] * max(-1, min(1, x / 0.24)))
        tip = xz(TAIL['FrontPaw' + n]) + Vector((x, z))
        put('FrontUp' + n, 0)
        wrist = tip - turn(xz(TAIL['FrontPaw' + n] - HEAD['FrontPaw' + n]), paw)
        up, low = two_bones(place['FrontUp' + n], wrist, length('FrontUp' + n), length('FrontLow' + n), -1)
        put('FrontUp' + n, wrap(up - rest_angle('FrontUp' + n))); put('FrontLow' + n, wrap(low - rest_angle('FrontLow' + n))); put('FrontPaw' + n, paw)
        x, z, paw = foot(g, 'Back' + n, t)
        tip = xz(TAIL['BackPaw' + n]) + Vector((x, z))
        put('BackUp' + n, 0)
        hock = tip - turn(xz(TAIL['BackPaw' + n] - HEAD['BackPaw' + n]), paw)
        up, low = two_bones(place['BackUp' + n], hock, length('BackUp' + n), length('BackLow' + n), 1)
        put('BackUp' + n, wrap(up - rest_angle('BackUp' + n))); put('BackLow' + n, wrap(low - rest_angle('BackLow' + n))); put('BackPaw' + n, paw)
    return turned, place

ORDER = [b.name for b in arm.data.bones]                                   # parents before children
arm.animation_data_create(); sc.render.fps = FRAMES
for b in arm.pose.bones: b.rotation_mode = 'QUATERNION'
actions = {}
for name, g in GAITS.items():
    act = bpy.data.actions.new(name); act.use_fake_user = True; arm.animation_data.action = act; worst = 0
    last = {}
    for f in range(FRAMES + 1):
        turned, place = pose(g, (f / FRAMES) % 1)
        world = {}
        for b in ORDER:
            m = Matrix.Rotation(-math.radians(turned[b]), 4, 'Y') @ REST[b]; m.translation = (place[b][0], HEAD[b].y, place[b][1]); world[b] = m
            p = PARENT[b]
            local = (REST[p].inverted() @ REST[b]).inverted() @ (world[p].inverted() @ m) if p else REST[b].inverted() @ m
            q = local.to_quaternion()
            if b in last and last[b].dot(q) < 0: q.negate()
            last[b] = q; pb = arm.pose.bones[b]
            pb.rotation_quaternion = q; pb.keyframe_insert('rotation_quaternion', frame=f)
            if not p: pb.location = local.translation; pb.keyframe_insert('location', frame=f)
    actions[name] = act; print('CAT', name, 'stride', round(g['stride'], 3), 'legs too short by at most', round(worst, 3))

sc.frame_start, sc.frame_end = 0, FRAMES
if '--' in sys.argv:                                                       # twelve moments of each gait
    import numpy as np
    out = sys.argv[-1]; W, HH = 480, 330
    cam = sc.camera or bpy.data.objects.new('Cam', bpy.data.cameras.new('Cam'))
    if cam.name not in sc.collection.objects: sc.collection.objects.link(cam)
    sc.camera = cam; cam.data.type = 'ORTHO'; cam.data.ortho_scale = 1.75; cam.location = (-0.13, -5, 0.44 + 0.75); cam.rotation_euler = (math.radians(81.5), 0, 0)
    if not sc.world:
        sc.world = bpy.data.worlds.new('W'); sc.world.use_nodes = True
        next(n for n in sc.world.node_tree.nodes if n.type == 'BACKGROUND').inputs[0].default_value = (0.6, 0.68, 0.75, 1)
        sun = bpy.data.objects.new('S', bpy.data.lights.new('S', 'SUN')); sun.data.energy = 3; sun.rotation_euler = (0.7, 0.4, 0); sc.collection.objects.link(sun)
    sc.view_settings.view_transform = 'Standard'; sc.render.engine = 'CYCLES'; sc.cycles.samples = 6
    sc.render.resolution_x, sc.render.resolution_y = W, HH
    for name, act in actions.items():
        arm.animation_data.action = act; sheet = np.zeros((HH * 3, W * 4, 4), np.float32)
        for i in range(12):
            sc.frame_set(i * 2); sc.render.filepath = out + '.tmp.png'; bpy.ops.render.render(write_still=True)
            im = bpy.data.images.load(out + '.tmp.png', check_existing=False); a = np.empty(W * HH * 4, np.float32); im.pixels.foreach_get(a); bpy.data.images.remove(im)
            sheet[(2 - i // 4) * HH:(3 - i // 4) * HH, (i % 4) * W:(i % 4 + 1) * W] = a.reshape(HH, W, 4)
        im = bpy.data.images.new('sheet', W * 4, HH * 3); im.pixels.foreach_set(sheet.ravel()); im.filepath_raw = out.replace('.png', f'_{name}.png'); im.file_format = 'PNG'; im.save()

arm.animation_data.action = actions['Trot']; sc.frame_set(0)
bpy.ops.object.select_all(action='DESELECT')
bpy.ops.export_scene.fbx(filepath=os.path.join(ART, 'StrayCat.fbx'), object_types={'MESH', 'ARMATURE'}, axis_forward='-Z', axis_up='Y',
                         apply_scale_options='FBX_SCALE_ALL', bake_anim=True, bake_anim_use_all_actions=True, bake_anim_use_nla_strips=False,
                         bake_anim_simplify_factor=0, add_leaf_bones=False, path_mode='STRIP')
if '--' not in sys.argv: bpy.ops.wm.save_as_mainfile(filepath=os.path.join(HERE, 'StrayCat.blend'))
