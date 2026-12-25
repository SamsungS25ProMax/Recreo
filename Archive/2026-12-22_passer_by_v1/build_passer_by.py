"""The careless passer-by who throws rubbish at the screen in Level 3 (D120). Run with Blender 5.2.5 in background mode:
    blender.exe -b --factory-startup --python-exit-code 1 -P build_passer_by.py [-- sheet.png]
Writes PasserBy.blend here and PasserBy.fbx in Art/Models/Characters, with two clips: Walk (one stride, a loop) and Throw
(the upper body only is used). With a path it draws moments of both clips instead of exporting.
They wear a cap and headphones, walk towards +X and are seen from -Y, so the right arm is the near one and it throws;
the left hand carries a plastic bag. Skin, shirt and shorts are single smooth shapes (voxel remesh) on real bones."""
import bpy, bmesh, math, os, sys
import numpy as np
from mathutils import Vector, Matrix, Quaternion
HERE = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.normpath(os.path.join(HERE, '..', '..', 'Assets', '_Project', 'Art', 'Models', 'Characters', 'PasserBy.fbx'))
bpy.ops.wm.read_factory_settings(use_empty=True)
sc = bpy.context.scene
TAU = math.tau

# ---------------------------------------------------------------- materials (flat colours: the game's toon style shades them)
def flat(name, hexa):
    m = bpy.data.materials.new(name); m.use_nodes = True
    c = [int(hexa[i:i + 2], 16) / 255 for i in (0, 2, 4)]; c = [v / 12.92 if v <= 0.04045 else ((v + 0.055) / 1.055) ** 2.4 for v in c]
    n = next(n for n in m.node_tree.nodes if n.type == 'BSDF_PRINCIPLED'); n.inputs['Base Color'].default_value = (*c, 1); n.inputs['Roughness'].default_value = 0.7
    m.diffuse_color = (*c, 1); return m
SKIN, SHIRT, BAND, SHORTS, HAIR = flat('PB_Skin', 'C98F66'), flat('PB_Shirt', '2F6E8E'), flat('PB_Band', 'F1E4C6'), flat('PB_Shorts', '8A7350'), flat('PB_Hair', '231A17')
CAP, DARK, PADS, BAG, SOLE = flat('PB_Cap', 'C9472F'), flat('PB_Dark', '1D1B22'), flat('PB_Pads', 'E8B23A'), flat('PB_Bag', 'E98FA5'), flat('PB_Sole', '34508C')

# ---------------------------------------------------------------- shapes
def mesh(name, verts, faces, mats):
    me = bpy.data.meshes.new(name); me.from_pydata([tuple(v) for v in verts], [], faces); me.update()
    o = bpy.data.objects.new(name, me); sc.collection.objects.link(o)
    for m in (mats if isinstance(mats, (list, tuple)) else [mats]): me.materials.append(m)
    b = bmesh.new(); b.from_mesh(me); bmesh.ops.recalc_face_normals(b, faces=b.faces); b.to_mesh(me); b.free()
    me.polygons.foreach_set('use_smooth', [True] * len(me.polygons)); return o
def curve(pts, steps):
    pts = [np.array(p, float) for p in pts]; out = []
    for i in range(len(pts) - 1):
        a, b, c, d = pts[max(i - 1, 0)], pts[i], pts[i + 1], pts[min(i + 2, len(pts) - 1)]
        for k in range(steps):
            t = k / steps; out.append(0.5 * (2 * b + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t * t + (3 * b - a - 3 * c + d) * t ** 3))
    return out + [pts[-1]]
def loft(name, rows, mat, side=(0, 1, 0), segs=28, steps=5, power=2.0):
    """A tube through rows of (x, y, z, radius across, radius along side), its ends closed flat."""
    q = curve(rows, steps); verts, faces = [], []
    for i, p in enumerate(q):
        t = Vector(q[min(i + 1, len(q) - 1)][:3] - q[max(i - 1, 0)][:3]).normalized()
        s = Vector(side); s = (s - t * s.dot(t)).normalized(); u = s.cross(t)
        for k in range(segs):
            a = TAU * k / segs; c, d = math.cos(a), math.sin(a); e = 2 / power
            verts.append(Vector(p[:3]) + u * (p[3] * math.copysign(abs(c) ** e, c)) + s * (p[4] * math.copysign(abs(d) ** e, d)))
    for i in range(len(q) - 1):
        for k in range(segs): faces.append((i * segs + k, i * segs + (k + 1) % segs, (i + 1) * segs + (k + 1) % segs, (i + 1) * segs + k))
    faces += [tuple(range(segs)), tuple(range((len(q) - 1) * segs, len(q) * segs))]
    return mesh(name, verts, faces, mat)
def egg(name, c, r, mat, n=40, rot=None):
    bpy.ops.mesh.primitive_uv_sphere_add(segments=n, ring_count=n // 2, radius=1); o = bpy.context.object; o.name = name
    o.data.transform(Matrix.Translation(c) @ (rot or Matrix()) @ Matrix.Diagonal((*r, 1))); o.data.materials.append(mat); bpy.ops.object.shade_smooth(); return o
def ring(name, c, R, r, mat, rot=None, arc=TAU, start=0.0, n=32, m=8):
    """A torus or a part of one (closed ends), in its own XY plane; R may be (x, y)."""
    R = R if isinstance(R, tuple) else (R, R); full = arc > TAU - 1e-3; k = n if full else n + 1; v, f = [], []
    M = Matrix.Translation(c) @ (rot or Matrix())
    for i in range(k):
        a = start + arc * i / n
        for j in range(m):
            b = TAU * j / m; v.append(M @ Vector(((R[0] + r * math.cos(b)) * math.cos(a), (R[1] + r * math.cos(b)) * math.sin(a), r * math.sin(b))))
    for i in range(n):
        for j in range(m): f.append((i * m + j, i * m + (j + 1) % m, ((i + 1) % k) * m + (j + 1) % m, ((i + 1) % k) * m + j))
    if not full: f += [tuple(range(m)), tuple(range((k - 1) * m, k * m))]
    return mesh(name, v, f, mat)
def join(objs, name):
    bpy.ops.object.select_all(action='DESELECT')
    for o in objs: o.select_set(True)
    bpy.context.view_layer.objects.active = objs[0]; bpy.ops.object.join(); o = bpy.context.object; o.name = o.data.name = name; return o
def apply(o, kind, **kw):
    bpy.ops.object.select_all(action='DESELECT'); o.select_set(True); bpy.context.view_layer.objects.active = o
    m = o.modifiers.new('m', kind)
    for k, v in kw.items(): setattr(m, k, v)
    bpy.ops.object.modifier_apply(modifier=m.name)
def melt(objs, name, mat, voxel=0.006, soft=6, keep=0.3):
    """One smooth closed skin from overlapping shapes."""
    o = join(objs, name); apply(o, 'REMESH', mode='VOXEL', voxel_size=voxel); apply(o, 'SMOOTH', factor=0.5, iterations=soft)
    apply(o, 'DECIMATE', ratio=keep); o.data.materials.clear(); o.data.materials.append(mat); o.data.polygons.foreach_set('use_smooth', [True] * len(o.data.polygons)); return o

# ---------------------------------------------------------------- the body (rest pose: arms a little out)
HC = Vector((0.03, 0, 1.45)); HR = (0.168, 0.16, 0.18)                    # the head
SH, EL, WR = Vector((0, 0.172, 1.125)), Vector((-0.012, 0.265, 0.925)), Vector((0.012, 0.335, 0.735))
HIP, KNEE, ANK = Vector((0, 0.083, 0.75)), Vector((0.012, 0.088, 0.42)), Vector((-0.012, 0.09, 0.075))
def m_(v, s): return Vector((v.x, v.y * s, v.z))
pieces = []                                                                # (object, the bone it is fixed to, or None for soft)
head = melt([egg('h', HC, HR, SKIN), egg('jaw', HC + Vector((0.02, 0, -0.07)), (0.135, 0.128, 0.115), SKIN), egg('nose', HC + Vector((0.176, 0, -0.03)), (0.022, 0.019, 0.02), SKIN, 20),
             loft('neck', [(-0.01, 0, 1.17, 0.056, 0.058), (0.0, 0, 1.24, 0.052, 0.054), (0.01, 0, 1.33, 0.056, 0.058)], SKIN)], 'Head', SKIN, 0.006, 5, 0.15)
pieces.append((head, 'neck'))
for s in (-1, 1):
    sh, el, wr = m_(SH, s), m_(EL, s), m_(WR, s); down = (wr - el).normalized(); out = Vector((0, s, 0)); fwd = Vector((1, 0, 0))
    row = lambda p, a, b: (*p, a, b)
    parts = [loft('a', [row(sh.lerp(el, 0.2), 0.044, 0.044), row(sh.lerp(el, 0.6), 0.043, 0.042), row(el, 0.037, 0.036), row(el.lerp(wr, 0.35), 0.039, 0.036), row(wr, 0.026, 0.023)], SKIN, side=(1, 0, 0)),
             loft('palm', [row(wr - down * 0.01, 0.022, 0.026), row(wr + down * 0.035, 0.02, 0.037), row(wr + down * 0.075, 0.018, 0.038)], SKIN, side=(1, 0, 0))]
    for i, (fx, ln) in enumerate(((0.029, 0.062), (0.0105, 0.07), (-0.0085, 0.066), (-0.027, 0.052))):
        a = wr + down * 0.06 + fwd * fx; curl = -out * 0.012 - out * 0.004 * i
        parts.append(loft('f', [row(a, 0.0105, 0.0105), row(a + down * ln * 0.55 + curl * 0.35, 0.0105, 0.0105), row(a + down * ln + curl * 1.6, 0.009, 0.009)], SKIN, side=(1, 0, 0), segs=14, steps=4))
    a = wr + down * 0.018 + fwd * 0.026
    parts.append(loft('t', [row(a, 0.013, 0.013), row(a + down * 0.028 + fwd * 0.026, 0.0125, 0.0125), row(a + down * 0.06 + fwd * 0.03 - out * 0.008, 0.01, 0.01)], SKIN, side=(0, 1, 0), segs=14, steps=4))
    pieces.append((melt(parts, 'Arm' + 'RL'[s > 0], SKIN, 0.004, 4, 0.14), None))
    hip, kn, an = m_(HIP, s), m_(KNEE, s), m_(ANK, s)
    leg = [loft('l', [row(hip.lerp(kn, 0.3), 0.066, 0.064), row(hip.lerp(kn, 0.75), 0.058, 0.055), row(kn, 0.051, 0.05), row(kn.lerp(an, 0.3) + Vector((-0.012, 0, 0)), 0.052, 0.048), row(kn.lerp(an, 0.75), 0.036, 0.034), row(an, 0.033, 0.031)], SKIN, side=(0, 1, 0)),
           loft('ft', [(-0.05, an.y, 0.05, 0.028, 0.03), (0.0, an.y, 0.056, 0.036, 0.035), (0.07, an.y, 0.044, 0.022, 0.042), (0.135, an.y, 0.034, 0.013, 0.038)], SKIN, side=(0, 1, 0))]
    pieces.append((melt(leg, 'Leg' + 'RL'[s > 0], SKIN, 0.006, 4, 0.16), None))
    sole = loft('Sole', [(-0.085, an.y, 0.012, 0.012, 0.03), (-0.05, an.y, 0.012, 0.012, 0.041), (0.03, an.y, 0.012, 0.012, 0.042), (0.11, an.y, 0.012, 0.012, 0.051), (0.165, an.y, 0.012, 0.012, 0.034)], SOLE, side=(0, 1, 0), power=3)
    pieces.append((sole, 'Foot' + 'RL'[s > 0]))
    for d in (-1, 1):
        pieces.append((loft('Strap', [(0.115, an.y, 0.02, 0.006, 0.006), (0.095, an.y + d * 0.022, 0.062, 0.006, 0.008), (0.02, an.y + d * 0.043, 0.02, 0.006, 0.008)], BAND, side=(1, 0, 0), segs=10), 'Foot' + 'RL'[s > 0]))

# shirt: one shape with its sleeves, a light band across the chest, hems, a collar and a button strip
TORSO = [(-0.005, 0, 0.7, 0.132, 0.168), (0.012, 0, 0.76, 0.14, 0.17), (0.022, 0, 0.86, 0.146, 0.168), (0.012, 0, 0.98, 0.13, 0.168), (0.0, 0, 1.08, 0.112, 0.17), (-0.004, 0, 1.145, 0.088, 0.142), (-0.006, 0, 1.19, 0.068, 0.082), (-0.005, 0, 1.205, 0.064, 0.068)]
TQ = np.array(curve(TORSO, 12))
def torso_at(z):
    q = TQ; return [np.interp(z, q[:, 2], q[:, i]) for i in (0, 3, 4)]
sleeves = []
for s in (-1, 1):
    a, b = m_(SH, s), m_(EL, s); d = (b - a)
    sleeves.append(loft('sl', [(*(a + Vector((0, -s * 0.06, -0.012))), 0.05, 0.05), (*a, 0.061, 0.06), (*(a + d * 0.35), 0.066, 0.064), (*(a + d * 0.66), 0.067, 0.066)], SHIRT, side=(1, 0, 0)))
    pieces.append((ring('SleeveHem', a + d * 0.645, (0.0655, 0.0645), 0.0065, BAND, d.to_track_quat('Z', 'Y').to_matrix().to_4x4()), 'Up' + 'RL'[s > 0]))
shirt = melt([loft('to', TORSO, SHIRT, segs=48, power=2.3)] + sleeves, 'Shirt', SHIRT, 0.0085, 6, 1.0)      # an even grid: decimated slivers crease when the chest turns
shirt.data.materials.append(BAND)
b = bmesh.new(); b.from_mesh(shirt.data)
for z in (0.9, 0.955): bmesh.ops.bisect_plane(b, geom=b.verts[:] + b.edges[:] + b.faces[:], plane_co=(0, 0, z), plane_no=(0, 0, 1))
for f in b.faces: f.material_index = int(0.9 < f.calc_center_median().z < 0.955 and abs(f.calc_center_median().y) < 0.19)
bmesh.ops.triangulate(b, faces=[f for f in b.faces if len(f.verts) > 4]); b.to_mesh(shirt.data); b.free()
pieces.append((shirt, None))
for s in (-1, 1):                                                          # two collar wings, open at the front
    pieces.append((loft('Collar', [(0.077, s * 0.012, 1.172, 0.005, 0.02), (0.052, s * 0.05, 1.205, 0.006, 0.026), (0.0, s * 0.077, 1.222, 0.006, 0.026), (-0.05, s * 0.055, 1.228, 0.006, 0.024), (-0.078, 0, 1.23, 0.006, 0.022)], BAND, side=(0.25, 0, 1), segs=14), 'Chest'))
x0 = [torso_at(z) for z in (1.165, 1.12, 1.06, 1.0)]
pieces.append((loft('Placket', [(x[0] + x[1] - 0.002, 0, z, 0.005, 0.015) for x, z in zip(x0, (1.165, 1.12, 1.06, 1.0))], SHIRT, side=(0, 1, 0), segs=12, power=4), 'Chest'))
for z in (1.13, 1.08, 1.03): x = torso_at(z); pieces.append((egg('Button', (x[0] + x[1] + 0.004, 0, z), (0.004, 0.0065, 0.0065), BAND, 14), 'Chest'))
shorts = melt([loft('sh', [(-0.004, 0, 0.685, 0.115, 0.15), (0, 0, 0.74, 0.122, 0.156), (0.0, 0, 0.8, 0.118, 0.152)], SHORTS, segs=40, power=2.3)] +
              [loft('sg', [(0, s * 0.075, 0.75, 0.095, 0.075), (0.002, s * 0.082, 0.64, 0.092, 0.08), (0.006, s * 0.09, 0.49, 0.083, 0.081)], SHORTS, side=(0, 1, 0)) for s in (-1, 1)], 'Shorts', SHORTS, 0.006, 6, 0.2)
pieces.append((shorts, None))

# head wear: short hair, a cap, headphones; the eyes
def shell(name, grow, keep, mat, thick=0.0, n=40):
    o = egg(name, HC, tuple(r * grow for r in HR), mat, n); b = bmesh.new(); b.from_mesh(o.data)
    for co, no in keep: g = b.verts[:] + b.edges[:] + b.faces[:]; bmesh.ops.bisect_plane(b, geom=g, plane_co=co, plane_no=no, clear_inner=True)
    b.to_mesh(o.data); b.free(); apply(o, 'SOLIDIFY', thickness=thick, offset=-1); return o
hair = shell('Hair', 1.045, [(HC + Vector((0.0, 0, 0.0)), Vector((-1, 0, 0.32))), (HC + Vector((0, 0, -0.095)), Vector((-0.15, 0, 1)))], HAIR, 0.02)
tilt = Vector((-0.1, 0, 1))
cap = shell('Cap', 1.085, [(HC + Vector((0, 0, 0.052)), tilt)], CAP, 0.022)
rim = HC + Vector((0.0, 0, 0.052)); k = math.sqrt(1 - (0.055 / HR[2] / 1.085) ** 2)
M = Vector(tilt).to_track_quat('Z', 'Y').to_matrix().to_4x4()
verts, faces = [], []; NB = 24                                             # the brim: a curved plate towards +X
for lay in (0.0, -0.009):
    for i in range(NB + 1):
        a = -1.15 + 2.3 * i / NB; c, s_ = math.cos(a), math.sin(a); reach = 0.105 * max(0.0, math.cos(a * math.pi / 2.3)) ** 0.6
        for j in range(5):
            u = j / 4; x, y = (HR[0] * 1.07 * k + reach * u) * c + reach * u * 0.25 * (1 - c), HR[1] * 1.07 * k * s_ * (1 - 0.06 * u)
            verts.append(rim + Vector((x, y, 0.1 * x - (1.1 * y * y + 0.022) * u * reach / 0.105 + lay + 0.006)))
w = (NB + 1) * 5
for i in range(NB):
    for j in range(4): q = i * 5 + j; faces += [(q, q + 1, q + 6, q + 5), (w + q, w + q + 5, w + q + 6, w + q + 1)]
    for j in (0, 4): q = i * 5 + j; faces.append((q, q + 5, w + q + 5, w + q))
for i in (0, NB):
    for j in range(4): q = i * 5 + j; faces.append((q, q + 1, w + q + 1, w + q))
brim = mesh('Brim', verts, faces, CAP)
rigid = [hair, cap, brim, egg('CapButton', HC + Vector((-0.012, 0, HR[2] * 1.085 + 0.003)), (0.014, 0.014, 0.008), CAP, 16)]
rx = Matrix.Rotation(math.pi / 2, 4, 'X') @ Matrix.Rotation(math.pi / 2, 4, 'Y')   # the headband stands across the head
rigid.append(ring('HeadBand', HC + Vector((-0.018, 0, 0)), (HR[2] * 1.085 + 0.014, HR[1] * 1.085 + 0.014), 0.0105, DARK, Matrix(((0, 0, 1, 0), (0, 1, 0, 0), (1, 0, 0, 0), (0, 0, 0, 1))), arc=math.pi, start=-math.pi / 2))
for s in (-1, 1):
    y = s * (HR[1] * 1.0 + 0.012); c = HC + Vector((-0.018, 0, -0.012))
    rigid += [egg('Pad', c + Vector((0, y, 0)), (0.05, 0.026, 0.056), DARK, 28), egg('Cup', c + Vector((0, y + s * 0.018, 0)), (0.041, 0.022, 0.047), PADS, 28)]
    ex, ez = 0.0, 0.0; e = Vector((math.sqrt(1 - (0.058 / HR[1]) ** 2 - (0.012 / HR[2]) ** 2) * HR[0], s * 0.058, -0.012))
    n = Vector((e.x / HR[0] ** 2, e.y / HR[1] ** 2, e.z / HR[2] ** 2)).normalized()
    rigid.append(egg('Eye', HC + e, (0.0065, 0.0145, 0.0255), DARK, 20, n.to_track_quat('X', 'Z').to_matrix().to_4x4()))
pieces += [(o, 'Head') for o in rigid]

# the plastic bag in the left hand: a sagging sack, a gathered neck and a loop over the fingers
wl = m_(WR, 1); g = wl + (wl - m_(EL, 1)).normalized() * 0.085
sack = loft('sack', [(g.x, g.y, g.z - 0.055, 0.012, 0.014), (g.x, g.y, g.z - 0.085, 0.03, 0.035), (g.x, g.y, g.z - 0.14, 0.066, 0.078), (g.x, g.y, g.z - 0.22, 0.084, 0.094), (g.x, g.y, g.z - 0.285, 0.07, 0.08), (g.x, g.y, g.z - 0.31, 0.03, 0.036)], BAG, side=(1, 0, 0), segs=36, steps=6)
for v in sack.data.vertices:                                               # soft folds that run up to the knot
    d = v.co - Vector((g.x, g.y, v.co.z)); a = math.atan2(d.y, d.x); f = min(1, max(0, (g.z - 0.06 - v.co.z) / 0.06)); v.co += d * f * (0.07 * math.sin(5 * a + 9 * (g.z - v.co.z)) + 0.035 * math.sin(11 * a))
pieces += [(sack, 'BagL'), (ring('Loop', g + Vector((0, 0, -0.03)), (0.017, 0.032), 0.0055, BAG, Matrix.Rotation(math.pi / 2, 4, 'X'), n=28, m=10), 'BagL')]

# ---------------------------------------------------------------- bones and weights
arm = bpy.data.objects.new('PB_Rig', bpy.data.armatures.new('PB_Rig')); sc.collection.objects.link(arm)
bpy.ops.object.select_all(action='DESELECT'); arm.select_set(True); bpy.context.view_layer.objects.active = arm; bpy.ops.object.mode_set(mode='EDIT')
PARENT, BH, BT = {}, {}, {}
def bone(n, a, b, parent=None):
    q = arm.data.edit_bones.new(n); q.head, q.tail = a, b; BH[n], BT[n], PARENT[n] = Vector(a), Vector(b), parent
    if parent: q.parent = arm.data.edit_bones[parent]
bone('Hips', (0, 0, 0.76), (0, 0, 0.86)); bone('Spine', (0, 0, 0.86), (0, 0, 0.99), 'Hips'); bone('Chest', (0, 0, 0.99), (0, 0, 1.17), 'Spine')
bone('Neck', (0, 0, 1.17), (0.012, 0, 1.3), 'Chest'); bone('Head', (0.012, 0, 1.3), (0.03, 0, 1.6), 'Neck')
for s, n in ((-1, 'R'), (1, 'L')):
    sh, el, wr = m_(SH, s), m_(EL, s), m_(WR, s); tip = wr + (wr - el).normalized() * 0.12
    bone('Clav' + n, (0, s * 0.03, 1.13), sh, 'Chest'); bone('Up' + n, sh, el, 'Clav' + n); bone('Low' + n, el, wr, 'Up' + n); bone('Hand' + n, wr, tip, 'Low' + n)
    hip, kn, an = m_(HIP, s), m_(KNEE, s), m_(ANK, s)
    bone('Thigh' + n, hip, kn, 'Hips'); bone('Shin' + n, kn, an, 'Thigh' + n); bone('Foot' + n, an, an + Vector((0.13, 0, -0.045)), 'Shin' + n)
bone('BagL', g, g + Vector((0, 0, -0.3)), 'HandL'); arm.data.edit_bones['BagL'].use_deform = False
bpy.ops.object.mode_set(mode='OBJECT')
# Soft pieces: each point follows the nearest of the bones its piece may use, blended over the joints.
USE = {'Shirt': ('Hips', 'Spine', 'Chest', 'ClavR', 'ClavL', 'UpR', 'UpL'), 'Shorts': ('Hips', 'ThighR', 'ThighL'), 'ArmR': ('UpR', 'LowR', 'HandR'), 'ArmL': ('UpL', 'LowL', 'HandL'),
       'LegR': ('ThighR', 'ShinR', 'FootR'), 'LegL': ('ThighL', 'ShinL', 'FootL')}
def gone(o):
    for grp in list(o.vertex_groups): o.vertex_groups.remove(grp)
def soft(o, names):
    co = np.array([v.co for v in o.data.vertices]); D = []
    for n in names:
        a, b = np.array(BH[n]), np.array(BT[n]); d = b - a; t = np.clip((co - a) @ d / (d @ d), 0, 1); r = np.linalg.norm(co - a - t[:, None] * d, axis=1)
        if n in ('Hips', 'Spine', 'Chest'): r = np.abs(co[:, 2] - np.clip(co[:, 2], a[2] if n != 'Hips' else -9, b[2])) + 0.02      # the trunk goes by height
        D.append(r)
    D = np.array(D).T
    if o.name == 'Shirt':
        W = np.zeros_like(D); W[:, :3] = np.stack([np.interp(co[:, 2], (0.78, 0.9, 1.07), k) for k in np.eye(3)], 1)      # a turn spreads along the trunk
        for i, s in ((5, -1), (6, 1)):                                     # sleeves: past the shoulder joint, along the arm
            a, b = np.array(BH[names[i]]), np.array(BT[names[i]]); d = (b - a) / np.linalg.norm(b - a); u = (co - a) @ d; y = co[:, 1] * s
            e = np.array([math.hypot((c[0] - k[0]) / k[1], c[1] / k[2]) for c in co for k in (torso_at(c[2]),)])      # how far outside the trunk
            w = np.clip((e - 1.07) / 0.12, 0, 1) * (y > 0) * np.clip((0.105 - np.linalg.norm(co - a - u[:, None] * d, axis=1)) / 0.02, 0, 1); w = w * w * (3 - 2 * w); W *= 1 - w[:, None]; W[:, i] = w
    elif o.name == 'Shorts':
        w = np.clip((0.775 - co[:, 2]) / 0.12, 0, 1); w = w * w * (3 - 2 * w); s = np.clip(co[:, 1] / 0.05 * 0.5 + 0.5, 0, 1); W = np.stack([1 - w, w * (1 - s), w * s], 1)
    else: W = np.zeros_like(D); W[np.arange(len(co)), np.argmin(D, axis=1)] = 1
    ed = np.array([e.vertices for e in o.data.edges]); cnt = np.maximum(np.bincount(ed.ravel(), minlength=len(co)), 1)[:, None]
    for _ in range(8):
        near = np.zeros_like(W); np.add.at(near, ed[:, 0], W[ed[:, 1]]); np.add.at(near, ed[:, 1], W[ed[:, 0]]); W = 0.5 * W + 0.5 * near / cnt
    W /= W.sum(1, keepdims=True); gone(o)
    for i, n in enumerate(names):
        grp = o.vertex_groups.new(name=n)
        for v in np.nonzero(W[:, i] > 1e-3)[0]: grp.add([int(v)], float(W[v, i]), 'REPLACE')
for o, fixed in pieces:
    if fixed is None: soft(o, USE[o.name])
    elif fixed == 'neck':
        gone(o); a, b, c = (o.vertex_groups.new(name=n) for n in ('Chest', 'Neck', 'Head'))
        for v in o.data.vertices:
            h = min(1, max(0, (v.co.z - 1.255) / 0.05)); low = min(1, max(0, (1.2 - v.co.z) / 0.03))
            c.add([v.index], h, 'REPLACE'); a.add([v.index], low, 'REPLACE'); b.add([v.index], (1 - h) * (1 - low), 'REPLACE')
    else: gone(o); o.vertex_groups.new(name=fixed).add(range(len(o.data.vertices)), 1, 'REPLACE')
print('PB parts', {o.name: sum(len(q.vertices) - 2 for q in o.data.polygons) for o, _ in pieces})
body = join([o for o, _ in pieces], 'PasserBy_Mesh'); body.parent = arm; m = body.modifiers.new('Armature', 'ARMATURE'); m.object = arm
bpy.context.view_layer.objects.active = body; bpy.ops.object.vertex_group_limit_total(group_select_mode='ALL', limit=4); bpy.ops.object.vertex_group_normalize_all(lock_active=False)
loose = sum(1 for v in body.data.vertices if not v.groups); print('PB tris', sum(len(q.vertices) - 2 for q in body.data.polygons), 'unweighted', loose, 'materials', len(body.data.materials)); assert loose == 0

# ---------------------------------------------------------------- the two clips
def R(axis, deg): return Matrix.Rotation(math.radians(deg), 3, axis)
def cyc(table, t):                                                         # smooth through (time, value) pairs, round and round
    p = sorted(table); n = len(p); t %= 1; i = max([k for k in range(n) if p[k][0] <= t], default=-1)
    q = lambda k: (p[k % n][0] + k // n, np.array(p[k % n][1], float)); (t0, a), (t1, b), (t2, c), (t3, d) = (q(i + k) for k in (-1, 0, 1, 2)); u = (t - t1) / (t2 - t1); h = t2 - t1
    m1, m2 = (c - a) / (t2 - t0) * h, (d - b) / (t3 - t1) * h
    return (2 * u ** 3 - 3 * u * u + 1) * b + (u ** 3 - 2 * u * u + u) * m1 + (3 * u * u - 2 * u ** 3) * c + (u ** 3 - u * u) * m2
THIGH = [(0, 24), (0.12, 20), (0.3, 4), (0.5, -13), (0.6, -8), (0.74, 18), (0.87, 29)]       # degrees forward
KNEEB = [(0, 4), (0.12, 15), (0.3, 5), (0.46, 9), (0.6, 40), (0.72, 58), (0.86, 24), (0.95, 4)]
FOOTP = [(0, 16), (0.1, 0), (0.38, 0), (0.52, -22), (0.62, -42), (0.76, -14), (0.9, 12)]       # toes up
def aim(n, d, roll=None):                                                  # turns a bone from its rest direction to d
    return (BT[n] - BH[n]).normalized().rotation_difference(Vector(d).normalized()).to_matrix()
def pose(clip, t):
    D = {}; two = 2 * TAU * t
    D['Hips'] = R('Z', -6 * math.cos(TAU * t)) @ R('X', 2.5 * math.sin(TAU * t)) @ R('Y', 3)
    D['Spine'] = R('Z', 0) @ R('Y', 3); D['Chest'] = R('Z', 8 * math.cos(TAU * t)) @ R('Y', 2 + 1.2 * math.cos(two)); D['Neck'] = R('Y', 6)
    D['Head'] = R('Z', -10) @ R('Y', 6 + 4 * math.cos(two + 0.6)) @ R('X', 3 * math.sin(TAU * t))                 # nods along to the music
    for n, ph in (('R', 0.0), ('L', 0.5)):
        u = t + ph; D['Thigh' + n] = R('Y', -float(cyc(THIGH, u))); D['Shin' + n] = D['Thigh' + n] @ R('Y', float(cyc(KNEEB, u))); D['Foot' + n] = R('Y', -float(cyc(FOOTP, u)))
    sw = -math.cos(TAU * t); a = 26 * sw; e = 24 + 12 * sw                  # the right arm goes with the left leg
    ang = math.radians(a); D['ClavR'] = D['Chest']; D['UpR'] = aim('UpR', (math.sin(ang), -0.13, -math.cos(ang))); f = math.radians(a + e); D['LowR'] = aim('LowR', (math.sin(f), -0.05, -math.cos(f))); D['HandR'] = D['LowR']
    a = -9 * sw; ang = math.radians(a); D['ClavL'] = D['Chest']; D['UpL'] = aim('UpL', (math.sin(ang), 0.2, -math.cos(ang))); f = math.radians(a + 9); D['LowL'] = aim('LowL', (math.sin(f), 0.12, -math.cos(f))); D['HandL'] = D['LowL']; D['BagL'] = R('Y', 7 * math.sin(TAU * t + 0.8))
    if clip == 'Throw':
        # chest turn to the player, head turn, upper arm and forearm directions: ready, wind up, let go (0.5), follow through
        K = {'c': [(0, 0), (0.28, -14), (0.42, -34), (0.52, -58), (0.68, -52), (1, 0)], 'h': [(0, -10), (0.25, -42), (0.5, -62), (0.7, -55), (1, -10)], 'l': [(0, 2), (0.28, -7), (0.52, 13), (0.68, 15), (1, 2)],
             'u': [(0, (0.1, -0.2, -1)), (0.15, (-0.45, -0.7, -0.35)), (0.3, (-0.75, -0.6, 0.22)), (0.42, (-0.25, -0.95, 0.4)), (0.52, (0.3, -1, 0.22)), (0.68, (0.55, -0.75, -0.45)), (0.84, (0.35, -0.4, -0.9)), (1, (0.1, -0.2, -1))],
             'f': [(0, (0.3, -0.1, -1)), (0.15, (0.1, -0.45, 0.6)), (0.3, (-0.35, 0.1, 1)), (0.42, (-0.25, -0.35, 1)), (0.52, (0.22, -1, 0.35)), (0.68, (0.6, -0.7, -0.6)), (0.84, (0.5, -0.2, -0.85)), (1, (0.3, -0.1, -1))]}
        def at(key):
            p = K[key]; ts = [q[0] for q in p]; V = np.array([np.atleast_1d(q[1]) for q in p], float); i = min(max(np.searchsorted(ts, t, 'right') - 1, 0), len(p) - 2); h = ts[i + 1] - ts[i]; u = (t - ts[i]) / h
            m = [(V[min(j + 1, len(p) - 1)] - V[max(j - 1, 0)]) / (ts[min(j + 1, len(p) - 1)] - ts[max(j - 1, 0)]) * h * (0 if j in (0, len(p) - 1) else 1) for j in (i, i + 1)]
            return (2 * u ** 3 - 3 * u * u + 1) * V[i] + (u ** 3 - 2 * u * u + u) * m[0] + (3 * u * u - 2 * u ** 3) * V[i + 1] + (u ** 3 - u * u) * m[1]
        D['Hips'] = R('Y', 3); D['Spine'] = R('Z', float(at('c')[0]) * 0.35) @ R('Y', 3); D['Chest'] = R('Z', float(at('c')[0])) @ R('Y', float(at('l')[0]))
        D['ClavR'] = D['ClavL'] = D['Chest']; D['Neck'] = R('Z', float(at('h')[0]) * 0.6) @ R('Y', 4); D['Head'] = R('Z', float(at('h')[0])) @ R('Y', 5)
        D['UpR'] = aim('UpR', at('u')); D['LowR'] = aim('LowR', at('f')); D['HandR'] = D['LowR']
    P = {}
    for n in ORDER: p = PARENT[n]; P[n] = P[p] + D[p] @ (BH[n] - BH[p]) if p else Vector(BH[n])
    low = min(min((P['Foot' + n] + D['Foot' + n] @ (Vector((x, BH['Foot' + n].y, 0)) - BH['Foot' + n])).z for x in (-0.085, 0.165)) for n in 'RL')
    for n in ORDER: P[n] = P[n] - Vector((0, 0, low))
    return D, P
ORDER = [b.name for b in arm.data.bones]; REST = {b.name: b.matrix_local.copy() for b in arm.data.bones}
FPS = 30; sc.render.fps = FPS; LEN = {'Walk': 30, 'Throw': 27}; arm.animation_data_create(); actions = {}
for b in arm.pose.bones: b.rotation_mode = 'QUATERNION'
for clip, frames in LEN.items():
    act = bpy.data.actions.new(clip); act.use_fake_user = True; arm.animation_data.action = act; last = {}
    for f in range(frames + 1):
        D, P = pose(clip, f / frames if clip == 'Throw' else (f / frames) % 1); W = {}
        for n in ORDER:
            W[n] = Matrix.Translation(P[n]) @ D[n].to_4x4() @ Matrix.Translation(-BH[n]) @ REST[n]; p = PARENT[n]
            loc = (REST[p].inverted() @ REST[n]).inverted() @ (W[p].inverted() @ W[n]) if p else REST[n].inverted() @ W[n]
            q = loc.to_quaternion()
            if n in last and last[n].dot(q) < 0: q.negate()
            last[n] = q; pb = arm.pose.bones[n]; pb.rotation_quaternion = q; pb.keyframe_insert('rotation_quaternion', frame=f)
            if not p: pb.location = loc.translation; pb.keyframe_insert('location', frame=f)
    actions[clip] = act
xs = [pose('Walk', t)[1]['FootR'].x for t in (0.12, 0.38)]; print('PB stride', round((xs[0] - xs[1]) / 0.26, 3))
sc.frame_start, sc.frame_end = 0, LEN['Walk']

if '--' in sys.argv:
    out = sys.argv[-1]; W_, H_ = 300, 420; aim_at = Vector((0, 0, 0.95)); yaw = math.radians(30)
    cam = bpy.data.objects.new('Cam', bpy.data.cameras.new('Cam')); sc.collection.objects.link(cam); sc.camera = cam; cam.data.sensor_fit = 'VERTICAL'; cam.data.angle = math.radians(34)
    cam.location = aim_at + Vector((math.sin(yaw) * 3.1, -math.cos(yaw) * 3.1, 0.12)); cam.rotation_euler = (aim_at - cam.location).to_track_quat('-Z', 'Y').to_euler()
    sc.render.engine = 'BLENDER_WORKBENCH'; sh = sc.display.shading; sh.light = 'STUDIO'; sh.color_type = 'MATERIAL'; sh.show_cavity = True; sh.show_object_outline = True; sc.display.render_aa = '8'; sc.view_settings.view_transform = 'Standard'
    def shot(w, h, path): sc.render.resolution_x, sc.render.resolution_y = w, h; sc.render.filepath = path; bpy.ops.render.render(write_still=True)
    def load(path, w, h): im = bpy.data.images.load(path, check_existing=False); a = np.empty(w * h * 4, np.float32); im.pixels.foreach_get(a); bpy.data.images.remove(im); return a.reshape(h, w, 4)
    sheet = np.zeros((H_ * 2, W_ * 6, 4), np.float32)
    for r, (clip, times) in enumerate((('Walk', [0, 5, 10, 15, 20, 25]), ('Throw', [4, 8, 11, 14, 18, 23]))):
        arm.animation_data.action = actions[clip]
        for i, f in enumerate(times): sc.frame_set(f); shot(W_, H_, out + '.t.png'); sheet[(1 - r) * H_:(2 - r) * H_, i * W_:(i + 1) * W_] = load(out + '.t.png', W_, H_)
    im = bpy.data.images.new('s', W_ * 6, H_ * 2); im.pixels.foreach_set(sheet.ravel()); im.filepath_raw = out; im.file_format = 'PNG'; im.save()
    arm.animation_data.action = actions['Walk']; sc.frame_set(4); shot(760, 1000, out.replace('.png', '_big.png'))
else:
    arm.animation_data.action = actions['Walk']; sc.frame_set(0); bpy.ops.object.select_all(action='DESELECT')
    bpy.ops.export_scene.fbx(filepath=OUT, object_types={'MESH', 'ARMATURE'}, axis_forward='-Z', axis_up='Y', apply_scale_options='FBX_SCALE_ALL', bake_anim=True, bake_anim_use_all_actions=True,
                             bake_anim_use_nla_strips=False, bake_anim_simplify_factor=0, add_leaf_bones=False, path_mode='STRIP')
    bpy.ops.wm.save_as_mainfile(filepath=os.path.join(HERE, 'PasserBy.blend'))
