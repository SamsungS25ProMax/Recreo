"""Recreo player character (walkable town, 28 Nov 2026; reworked 3 Dec 2026): a young adult built from parts with the
diorama kit, so it matches the town's look (vertex colours, DIO_Solid -> Recreo/3D/Diorama in Unity).

3 Dec 2026 rework, after the developer: "give a proper hair and less blocky body, arm should be longer, like normal
human. Give the player an vertical oval eye instead of black dot" (no imported asset):
- the body: turned (lathe) torso and hips with rounded shoulders, a T-shirt hem and collar, instead of boxes;
- proportions nearer a person's: a slightly smaller head, longer legs, and arms that reach mid-thigh (upper arm,
  elbow, forearm, wrist, a hand with a thumb), short sleeves;
- the hair: a scalp cap that leaves the face open, with about forty tapered locks swept into a fringe, the sides and
  the back (lighter at the tips);
- the face: vertical oval eyes with a white catchlight, brows, a small nose, a smile, ears;
- the backpack with straps over the shoulders. The first version is in Archive/2026-12-03_player_v1/.

Parts are separate objects so Unity can swing them while walking (CharacterWalkMotion); names and pivots unchanged:
    Player_Body  origin at the feet (0, 0, 0)
    Player_ArmL / Player_ArmR  origin at the shoulder
    Player_LegL / Player_LegR  origin at the hip joint
The figure faces -Y in Blender (eyes at -Y, backpack at +Y). Height about 1.62 m to the top of the hair.

Run in Blender through the MCP:
    exec(open(r"D:/Recreo/Recreo/BlenderSource/Characters/build_player.py", encoding="utf-8").read())
or headless (build, save Character_Player.blend, export, optional review renders):
    blender -b --factory-startup --python-exit-code 1 -P build_player.py -- --headless [--shots DIR]
export_player() writes Assets/_Project/Art/Models/Characters/PH_Character_Player.fbx (a placeholder: ASSET_TRACKER.md).
"""
import importlib.util, sys, os, math, random
import bpy, bmesh
from mathutils import Vector

spec = importlib.util.spec_from_file_location("dio", r"D:/Recreo/Recreo/BlenderSource/Dioramas/dio_kit.py")
dio = importlib.util.module_from_spec(spec); sys.modules["dio"] = dio; spec.loader.exec_module(dio)

HERE = r"D:/Recreo/Recreo/BlenderSource/Characters"
SHIRT = '#3f9a5c'    # Recreo green T-shirt
JEANS = '#3b5a86'
SKIN = '#c68a5e'
HAIR = '#2b2320'
HAIR_TIP = '#4a3a30'
SHOE = '#ecebe6'
SOLE = '#5b5f66'
PACK = '#c8453b'
STRAP = '#9e3530'
EYE = '#1d1b1a'
LIP = '#8a4c3c'

HEAD_C = Vector((0.0, 0.0, 1.42))
HEAD_R = Vector((0.158, 0.152, 0.172))   # half widths: across, front to back, up

# the T-shirt and the jeans' waist, turned round the body's axis: (radius, height); squashed front to back
TORSO = [(0.0, 0.745), (0.17, 0.745), (0.174, 0.755), (0.172, 0.78), (0.162, 0.86), (0.158, 0.92), (0.168, 1.0),
         (0.176, 1.07), (0.18, 1.11), (0.175, 1.15), (0.158, 1.18), (0.118, 1.205), (0.07, 1.22), (0.0, 1.225)]
TORSO_DEPTH = 0.62
PELVIS = [(0.0, 0.67), (0.13, 0.67), (0.155, 0.7), (0.163, 0.74), (0.162, 0.79), (0.0, 0.79)]


def lin(h):
    return dio.col(h)


def mix(a, b, t):
    t = max(0.0, min(1.0, t))
    return tuple(a[i] + (b[i] - a[i]) * t for i in range(4))


def squash(o, sy):
    """Scale an object front to back (its y) and apply it."""
    dio.select_only(o)
    o.scale = (1.0, sy, 1.0)
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    return o


def torso_radius(z):
    pts = TORSO[1:-1]
    if z <= pts[0][1]:
        return pts[0][0]
    for (r0, z0), (r1, z1) in zip(pts, pts[1:]):
        if z0 <= z <= z1:
            return r0 + (r1 - r0) * (z - z0) / (z1 - z0)
    return pts[-1][0]


def torso_y(x, z, side, out=0.0):
    """The shirt's surface in front (side -1) or behind (+1) at (x, z), plus `out`."""
    r = torso_radius(z)
    return side * (TORSO_DEPTH * math.sqrt(max(r * r - x * x, 0.0)) + out)


def head_point(d, out=0.0):
    """The head's surface in direction d (from its centre), pushed `out` along its normal; and that normal."""
    d = Vector(d).normalized()
    p = Vector((d.x * HEAD_R.x, d.y * HEAD_R.y, d.z * HEAD_R.z))
    n = Vector((d.x / HEAD_R.x, d.y / HEAD_R.y, d.z / HEAD_R.z)).normalized()
    return HEAD_C + p + n * out, n


def head_y(x, dz, out=0.0):
    """The face's surface (front) at x across and dz above the head's centre."""
    k = 1.0 - (x / HEAD_R.x) ** 2 - (dz / HEAD_R.z) ** 2
    return -HEAD_R.y * math.sqrt(max(k, 0.0)) - out


def direction(az_deg, el_deg):
    """az 0 = straight ahead (-Y), 90 = the figure's left (+X); el = up from the horizontal."""
    az, el = math.radians(az_deg), math.radians(el_deg)
    return Vector((math.sin(az) * math.cos(el), -math.cos(az) * math.cos(el), math.sin(el)))


def coloured_mesh(name, verts, faces, cols, mat='DIO_Solid', smooth=True):
    me = bpy.data.meshes.new(name)
    me.from_pydata([tuple(v) for v in verts], [], faces)
    me.validate()
    me.update()
    o = bpy.data.objects.new(name, me)
    bpy.context.scene.collection.objects.link(o)
    o.data.materials.append(dio.material(mat))
    ca = me.color_attributes.new('Col', 'BYTE_COLOR', 'CORNER')
    for poly in me.polygons:
        for li in poly.loop_indices:
            ca.data[li].color = cols[me.loops[li].vertex_index]
        poly.use_smooth = smooth
    me.color_attributes.active_color = ca
    for c in list(o.users_collection):
        c.objects.unlink(o)
    dio.collection().objects.link(o)
    return o


# ------------------------------------------------------------------------------------------------ hair
def bare(d):
    """Where the scalp shows no hair: the face below the hairline, the ears' sides, under the head."""
    if d.z < -0.42:
        return True
    if d.y < -0.22 and d.z < 0.5:    # the front edge sits under the fringe's locks, so it never shows
        return True
    if abs(d.x) > 0.55 and d.z < 0.06 and d.y < 0.3:
        return True
    return False


def hair_cap():
    """A shell over the skull, 8 mm out, 10 mm thick, open where bare() says."""
    bm = bmesh.new()
    bmesh.ops.create_uvsphere(bm, u_segments=36, v_segments=22, radius=1.0)
    for v in bm.verts:
        d = v.co.normalized()
        v.co = head_point(d, 0.008)[0]
    gone = []
    for f in bm.faces:
        d = (f.calc_center_median() - HEAD_C)
        d = Vector((d.x / HEAD_R.x, d.y / HEAD_R.y, d.z / HEAD_R.z)).normalized()
        if bare(d):
            gone.append(f)
    bmesh.ops.delete(bm, geom=gone, context='FACES')
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bmesh.ops.solidify(bm, geom=bm.faces[:], thickness=0.01)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    me = bpy.data.meshes.new('hair_cap')
    bm.to_mesh(me)
    bm.free()
    o = bpy.data.objects.new('hair_cap', me)
    bpy.context.scene.collection.objects.link(o)
    return dio.finish(o, HAIR, angle=70)


def lock(name, d0, d1, w0, t0, lift=0.016, rings=8, sides=6, curl=0.0, layer=0.0):
    """One tapered lock of hair lying on the head from direction d0 (root) to d1 (tip), bulging `lift` off the scalp
    in the middle; flat (w0 across, t0 thick) at the root, thin at the tip. Darker at the root, lighter at the tip.
    `layer` lifts the whole lock a little, so neighbouring locks that overlap never lie in the same surface."""
    d0, d1 = Vector(d0).normalized(), Vector(d1).normalized()
    centres, normals = [], []
    for i in range(rings + 1):
        s = i / rings
        d = d0.lerp(d1, s).normalized()
        out = 0.006 + layer + lift * math.sin(math.pi * min(1.0, s * 1.15)) * (1 - 0.35 * s) + curl * s * s
        p, n = head_point(d, out)
        centres.append(p)
        normals.append(n)
    verts, cols, faces = [], [], []
    root, tip = lin(HAIR), lin(HAIR_TIP)
    for i, (p, n) in enumerate(zip(centres, normals)):
        s = i / rings
        a = centres[max(i - 1, 0)]
        b = centres[min(i + 1, rings)]
        tg = (b - a).normalized()
        side = n.cross(tg).normalized()
        up = tg.cross(side).normalized()
        w = w0 * (1 - s) ** 0.75 + 0.0015
        t = t0 * (1 - s) ** 0.6 + 0.001
        for j in range(sides):
            ang = j / sides * math.tau
            verts.append(p + side * (math.cos(ang) * w * 0.5) + up * (math.sin(ang) * t * 0.5))
            cols.append(mix(root, tip, s ** 1.3 * (0.6 + 0.4 * max(0.0, math.sin(ang)))))
    tip_v = len(verts)
    verts.append(centres[-1] + (centres[-1] - centres[-2]).normalized() * 0.006)
    cols.append(tip)
    for i in range(rings):
        for j in range(sides):
            j2 = (j + 1) % sides
            faces.append((i * sides + j, i * sides + j2, (i + 1) * sides + j2, (i + 1) * sides + j))
    for j in range(sides):
        faces.append((rings * sides + j, rings * sides + (j + 1) % sides, tip_v))
    faces.append(tuple(reversed(range(sides))))   # the root's end, inside the cap
    o = coloured_mesh(name, verts, faces, cols)
    me = o.data
    bm = bmesh.new()
    bm.from_mesh(me)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bm.to_mesh(me)
    bm.free()
    return o


def hair_locks(seed=3):
    """A short, swept cut: the fringe combed forward and over to the figure's right, the top back, the sides down
    and back over the ears' tops, the back down to the nape."""
    rnd = random.Random(seed)
    out = []
    k = 0

    def add(az0, el0, az1, el1, w, t, lift=0.016, curl=0.0, tip=2.0):
        nonlocal k
        j = lambda v, a: v + rnd.uniform(-a, a)
        out.append(lock('lock%d' % k, direction(j(az0, 4), j(el0, 3)), direction(j(az1, 4), j(el1, tip)),
                        w * rnd.uniform(0.85, 1.15), t, lift=lift * rnd.uniform(0.8, 1.2), curl=curl,
                        layer=(k % 4) * 0.0028 + rnd.uniform(0.0, 0.001)))
        k += 1
    # fringe: from the crown's front, forward and swept to the right (negative az), its tips at uneven lengths over
    # the hairline (so the cap's edge never shows as a straight line), just above the brows
    ends = (15, 23, 17, 27, 13, 21, 25, 16, 22, 18, 26)   # long and short locks mixed: a ragged fringe, not a bowl
    for i in range(11):
        az = -60 + i * 11
        add(az * 0.5 + 10, 72, az - 22, ends[i], 0.068, 0.022, lift=0.02, tip=2.0)
    # top: from the crown backwards
    for i in range(9):
        az = 120 + i * 15
        add(az - 160, 82, az, 52, 0.07, 0.022, lift=0.018)
    # sides: down and a little back, ending above the ears
    for sx in (-1, 1):
        for i in range(6):
            az = sx * (62 + i * 14)
            add(az * 0.8, 58, az + sx * 12, 12, 0.058, 0.02, lift=0.014)
    # back: down to the nape
    for i in range(10):
        az = 130 + i * 10
        add(az, 50, az + rnd.uniform(-6, 6), -36, 0.06, 0.02, lift=0.013)
    # a few short spikes on the crown, sticking up a little
    for i in range(4):
        az = 150 + i * 20
        add(az - 30, 86, az, 66, 0.045, 0.02, lift=0.026, curl=0.008)
    return out


# ------------------------------------------------------------------------------------------------ face
def face_parts():
    parts = []
    for side, sx in (('L', 1), ('R', -1)):
        x, dz = 0.055 * sx, 0.0
        y = head_y(x, dz) + 0.003
        # a vertical oval eye with a white catchlight (up and out)
        parts.append(dio.ball('eye' + side, 0.02, (x, y, HEAD_C.z + dz), EYE, scale=(0.8, 0.45, 1.45), segs=20))
        cx, cz = x + 0.006 * sx, dz + 0.013
        cy = y - 0.009 * math.sqrt(max(0.0, 1 - (0.006 / 0.016) ** 2 - (0.013 / 0.029) ** 2)) + 0.001
        parts.append(dio.ball('glint' + side, 0.0055, (cx, cy, HEAD_C.z + cz), '#ffffff', scale=(1.0, 0.5, 1.0), segs=10))
        # a brow: a soft arc above the eye
        bz = [0.05, 0.057, 0.054]
        bx = [x - 0.021 * sx, x, x + 0.022 * sx]
        pts = [(bxi, head_y(bxi, bzi, -0.001), HEAD_C.z + bzi) for bxi, bzi in zip(bx, bz)]
        parts.append(dio.tube('brow' + side, pts, 0.0055, HAIR, smooth=True, sides=8))
        # an ear
        parts.append(dio.ball('ear' + side, 0.04, (sx * (HEAD_R.x - 0.006), 0.012, HEAD_C.z - 0.012), SKIN,
                              scale=(0.38, 0.62, 1.0), segs=16))
    # a small nose and a smile
    parts.append(dio.ball('nose', 0.016, (0.0, head_y(0.0, -0.032) + 0.005, HEAD_C.z - 0.032), SKIN,
                          scale=(1.0, 0.8, 1.1), segs=14))
    pts = [(x, head_y(x, z, -0.001), HEAD_C.z + z) for x, z in ((-0.024, -0.072), (0.0, -0.081), (0.024, -0.072))]
    parts.append(dio.tube('smile', pts, 0.0038, LIP, smooth=True, sides=8))
    return parts


# ------------------------------------------------------------------------------------------------ build
def build():
    dio.clear_scene()
    dio.collection('Player')
    parts = {}

    # ---- body: hips, torso, collar, neck, head, hair, face, backpack (all still relative to each other)
    torso = squash(dio.lathe('torso', TORSO, SHIRT, segs=36, angle=60), TORSO_DEPTH)
    pelvis = squash(dio.lathe('pelvis', PELVIS, JEANS, segs=32, angle=60), 0.58)   # inside the shirt's hem
    collar = squash(dio.torus('collar', 0.062, 0.013, (0, 0, 1.214), SHIRT, rot=(0, 0, 0), segs=(28, 8)), 0.85)
    neck = dio.cyl('neck', 0.052, 0.11, (0, 0, 1.245), SKIN, verts=20, bevel=0.0)
    head = dio.ball('head', 1.0, tuple(HEAD_C), SKIN, scale=tuple(HEAD_R), segs=36)
    body = [torso, pelvis, collar, neck, head, hair_cap()] + hair_locks() + face_parts()
    # the backpack, its pocket, a carry loop and two straps over the shoulders
    back = torso_y(0.0, 0.99, 1)
    body.append(dio.box('pack', (0.27, 0.11, 0.32), (0, back + 0.05, 0.99), PACK, bevel=0.045, segments=3))
    body.append(dio.box('pack_pocket', (0.2, 0.045, 0.12), (0, back + 0.05 + 0.062, 0.9), PACK, bevel=0.018,
                        segments=3))
    body.append(dio.tube('pack_loop', [(-0.04, back + 0.05, 1.145), (0.0, back + 0.05, 1.175), (0.04, back + 0.05, 1.145)],
                         0.008, STRAP, smooth=True, sides=8))
    for sx in (-1, 1):
        x = 0.1 * sx
        pts = [(0.085 * sx, back + 0.02, 1.12),
               (x, torso_y(x, 1.17, 1, 0.012), 1.18),
               (x, 0.0, 1.214 + 0.012),
               (x, torso_y(x, 1.17, -1, 0.012), 1.18),
               (0.105 * sx, torso_y(0.105, 1.08, -1, 0.012), 1.08),
               (0.11 * sx, torso_y(0.11, 0.96, -1, 0.011), 0.96)]
        body.append(dio.tube('strap%d' % (sx > 0), pts, 0.011, STRAP, smooth=True, sides=8))
    if '--pieces' in sys.argv:
        sys.path.insert(0, r"D:/Recreo/Recreo/.claude/skills/blender-asset-qa/scripts")
        import qa_check
        qa = qa_check.run(objects=[o.name for o in body], profile="game", uv=False)
        print("@@PIECES@@", [e for e in qa.get('errors', []) if 'floating/detached' not in e][:30])
        print("@@ZF@@", dio.zfight_report()[:20])
    parts['Player_Body'] = dio.assemble(body, 'Player_Body', pivot=(0, 0, 0))

    # ---- arms: shoulder, sleeve, upper arm, elbow, forearm, wrist, hand with a thumb; origin at the shoulder.
    # Long enough that the fingertips reach mid-thigh (the developer: "arm should be longer, like normal human").
    for side, sx in (('L', -1), ('R', 1)):
        sh = Vector((0.19 * sx, 0.0, 1.15))
        el = Vector((0.214 * sx, 0.012, 0.9))
        wr = Vector((0.23 * sx, -0.004, 0.672))
        arm = [
            dio.ball('shoulder' + side, 0.06, sh, SHIRT, segs=20),
            dio.limb('sleeve' + side, sh, sh.lerp(el, 0.48), 0.06, 0.054, SHIRT, verts=20),
            dio.limb('upper' + side, sh.lerp(el, 0.25), el, 0.046, 0.04, SKIN, verts=16),
            dio.ball('elbow' + side, 0.04, el, SKIN, segs=16),
            dio.limb('fore' + side, el, wr, 0.04, 0.031, SKIN, verts=16),
            dio.ball('wrist' + side, 0.031, wr, SKIN, segs=14),
            dio.ball('hand' + side, 0.045, wr + Vector((0, -0.004, -0.046)), SKIN, scale=(0.48, 0.8, 1.15), segs=18),
            dio.limb('thumb' + side, wr + Vector((-0.004 * sx, -0.02, -0.018)), wr + Vector((-0.006 * sx, -0.036, -0.058)),
                     0.012, 0.01, SKIN, verts=10),
            dio.ball('thumbtip' + side, 0.0105, wr + Vector((-0.006 * sx, -0.036, -0.058)), SKIN, segs=10),
        ]
        o = dio.join(arm, 'Player_Arm' + side, apply=True)
        dio.set_origin(o, sh)
        parts[o.name] = o

    # ---- legs: thigh, knee, shin, a turned-up hem and a trainer; origin at the hip joint
    for side, sx in (('L', -1), ('R', 1)):
        hip = Vector((0.088 * sx, 0.0, 0.74))
        knee = Vector((0.092 * sx, -0.008, 0.425))
        ank = Vector((0.095 * sx, 0.0, 0.115))
        leg = [
            dio.limb('thigh' + side, hip, knee, 0.082, 0.064, JEANS, verts=20),
            dio.ball('knee' + side, 0.064, knee, JEANS, segs=18),
            dio.limb('shin' + side, knee, ank + Vector((0, 0, 0.02)), 0.062, 0.051, JEANS, verts=18),
            dio.limb('hem' + side, ank + Vector((0, 0, 0.05)), ank + Vector((0, 0, 0.0)), 0.056, 0.058, JEANS, verts=18),
            dio.ball('shoe' + side, 1.0, (ank.x, -0.035, 0.068), SHOE, scale=(0.058, 0.13, 0.05), segs=24),
            dio.ball('toe' + side, 1.0, (ank.x, -0.115, 0.052), SHOE, scale=(0.05, 0.05, 0.034), segs=16),
            dio.ball('sole' + side, 1.0, (ank.x, -0.04, 0.017), SOLE, scale=(0.062, 0.14, 0.017), segs=24),
        ]
        o = dio.join(leg, 'Player_Leg' + side, apply=True)
        dio.set_origin(o, hip)
        parts[o.name] = o

    return parts


def triangles(names=('Player_Body', 'Player_ArmL', 'Player_ArmR', 'Player_LegL', 'Player_LegR')):
    n = 0
    for nm in names:
        me = bpy.data.objects[nm].data
        n += sum(len(p.vertices) - 2 for p in me.polygons)
    return n


def export_player(out_dir=r"D:/Recreo/Recreo/Assets/_Project/Art/Models/Characters"):
    os.makedirs(out_dir, exist_ok=True)
    path = os.path.join(out_dir, "PH_Character_Player.fbx")
    bpy.ops.object.select_all(action='DESELECT')
    names = ['Player_Body', 'Player_ArmL', 'Player_ArmR', 'Player_LegL', 'Player_LegR']
    for n in names:
        bpy.data.objects[n].select_set(True)
    bpy.context.view_layer.objects.active = bpy.data.objects['Player_Body']
    kw = dict(filepath=path, use_selection=True, object_types={"MESH"}, apply_unit_scale=True,
              apply_scale_options="FBX_SCALE_UNITS", axis_forward="-Z", axis_up="Y", use_mesh_modifiers=True,
              mesh_smooth_type="FACE", bake_space_transform=False, add_leaf_bones=False, use_custom_props=False,
              use_triangles=True)
    try:
        bpy.ops.export_scene.fbx(colors_type="SRGB", **kw)
    except TypeError:
        bpy.ops.export_scene.fbx(**kw)
    return path, os.path.getsize(path)


def review_shots(folder):
    """Front, three-quarter, side and back renders (EEVEE, a sun and a soft sky), for checking by eye."""
    import json
    s = bpy.context.scene
    os.makedirs(folder, exist_ok=True)
    try:
        s.render.engine = 'BLENDER_EEVEE_NEXT'
    except TypeError:
        s.render.engine = 'BLENDER_EEVEE'
    s.render.resolution_x, s.render.resolution_y = 720, 960
    s.view_settings.view_transform = 'Standard'
    world = bpy.data.worlds.new('W')
    world.use_nodes = True
    bg = next(n for n in world.node_tree.nodes if n.type == 'BACKGROUND')
    bg.inputs[0].default_value = (0.75, 0.78, 0.82, 1)
    bg.inputs[1].default_value = 0.9
    s.world = world
    sun = bpy.data.objects.new('Sun', bpy.data.lights.new('Sun', 'SUN'))
    sun.data.energy = 3.0
    sun.rotation_euler = (math.radians(50), 0, math.radians(-30))
    s.collection.objects.link(sun)
    out = []
    for nm, az in (('front', 0), ('threequarter', 35), ('side', 90), ('back', 180), ('face', 15)):
        cd = bpy.data.cameras.new(nm)
        cam = bpy.data.objects.new(nm, cd)
        s.collection.objects.link(cam)
        far, tgt = (0.9, HEAD_C - Vector((0, 0, 0.04))) if nm == 'face' else (3.2, Vector((0, 0, 0.82)))
        cd.lens = 50
        d = direction(az, 8 if nm != 'face' else 4)
        cam.location = tgt + d * far
        cam.rotation_euler = (tgt - cam.location).to_track_quat('-Z', 'Y').to_euler()
        s.camera = cam
        s.render.filepath = os.path.join(folder, 'player_' + nm + '.png')
        bpy.ops.render.render(write_still=True)
        out.append(s.render.filepath)
    return out


def headless():
    import json
    argv = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
    shots = argv[argv.index("--shots") + 1] if "--shots" in argv else None
    bpy.ops.wm.read_homefile(use_empty=True)
    dio.LOD = 'low'
    parts = build()
    report = {'tris': triangles(),
              'height': max((bpy.data.objects['Player_Body'].matrix_world @ v.co).z
                            for v in bpy.data.objects['Player_Body'].data.vertices),
              'fingertips': min((bpy.data.objects['Player_ArmL'].matrix_world @ v.co).z
                                for v in bpy.data.objects['Player_ArmL'].data.vertices)}
    sys.path.insert(0, r"D:/Recreo/Recreo/.claude/skills/blender-asset-qa/scripts")
    try:
        import qa_check
        qa = qa_check.run(objects=list(parts.keys()), profile="game", uv=False)
        # the figure is made of overlapping closed parts joined together: detached shells are expected
        report['qa_errors'] = [e for e in qa.get('errors', []) if 'floating/detached' not in e]
        report['qa_warnings'] = [w for w in qa.get('warnings', []) if 'n-gons' not in w][:12]
    except Exception as ex:   # the QA is a check, not part of the build
        report['qa'] = 'not run: %s' % ex
    blend = os.path.join(HERE, "Character_Player.blend")
    bpy.ops.wm.save_as_mainfile(filepath=blend)
    report['blend'] = (blend, os.path.getsize(blend))
    report['fbx'] = export_player()
    if shots:
        report['shots'] = review_shots(shots)
    print("@@JSON@@" + json.dumps(report, default=str))


if "--headless" in sys.argv:
    headless()
elif __name__ == "__main__" or True:
    PARTS = build()
