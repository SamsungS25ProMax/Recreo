"""The stray cat who steals items in play (D116). Run with Blender 5.2.5 in background mode:
    blender.exe -b --python-exit-code 1 -P build_stray_cat.py [-- preview.png]
Writes StrayCat.blend here and the fur picture in Art/Models/Characters. Then run animate_stray_cat.py: it gives him his
trot and gallop and writes StrayCat.fbx.
An orange tabby: one smooth skin made from many overlapping shapes (voxel remesh), a painted fur texture, separate eyes,
nose and whiskers, and a skeleton. He runs and looks towards +X and is seen from -Y."""
import bpy, bmesh, math, os, sys
import numpy as np
from mathutils import Vector, Matrix
HERE = os.path.dirname(os.path.abspath(__file__))
ART = os.path.normpath(os.path.join(HERE, '..', '..', 'Assets', '_Project', 'Art', 'Models', 'Characters'))
TEX = 1024
bpy.ops.wm.read_factory_settings(use_empty=True)
sc = bpy.context.scene

def ball(r, loc, s=(1, 1, 1), rot=(0, 0, 0), n=24):
    bpy.ops.mesh.primitive_uv_sphere_add(segments=n, ring_count=n // 2, radius=r, location=loc, rotation=rot)
    o = bpy.context.object; o.scale = s
    bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
    return o
def limb(pts, rs, per=9):
    """Overlapping balls along a curve through the points, their size going from one radius to the next."""
    pts = [Vector(p) for p in pts]; out = []
    for i in range(len(pts) - 1):
        p0, p1, p2, p3 = pts[max(i - 1, 0)], pts[i], pts[i + 1], pts[min(i + 2, len(pts) - 1)]
        for k in range(per + (i == len(pts) - 2)):
            t = k / per
            q = 0.5 * ((2 * p1) + (p2 - p0) * t + (2 * p0 - 5 * p1 + 4 * p2 - p3) * t * t + (3 * p1 - p0 - 3 * p2 + p3) * t ** 3)
            out.append(ball(rs[i] + (rs[i + 1] - rs[i]) * t, q, n=14))
    return out
def cone(r, h, loc, M, flat):
    bpy.ops.mesh.primitive_cone_add(vertices=24, radius1=r, radius2=0.012, depth=h)
    o = bpy.context.object
    o.data.transform(Matrix.Translation(loc) @ M @ Matrix.Diagonal((1, flat, 1, 1)))
    return o
def join(objs, name):
    bpy.ops.object.select_all(action='DESELECT')
    for o in objs: o.select_set(True)
    bpy.context.view_layer.objects.active = objs[0]
    bpy.ops.object.join()
    o = bpy.context.object; o.name = o.data.name = name
    return o
def apply(o, kind, **kw):
    bpy.context.view_layer.objects.active = o
    m = o.modifiers.new('m', kind)
    for k, v in kw.items(): setattr(m, k, v)
    bpy.ops.object.modifier_apply(modifier=m.name)

# ---------------------------------------------------------------- the skin
S = 1.08                                                        # a slightly big head reads better at play size
H, YAW = Vector((0.41, 0, 0.655)), math.radians(90)          # head: 0 = facing the viewer, 90 = facing where he runs
HM = Matrix.Translation(H) @ Matrix.Rotation(YAW, 4, 'Z') @ Matrix.Rotation(math.radians(4), 4, 'X') @ Matrix.Scale(S, 4)
def h(x, y, z): return HM @ Vector((x, y, z))                     # head space: -y = his face, x = side, z = up
HR = HM.to_euler()
def hb(r, *a, **k): return ball(r * S, *a, **k)                       # a ball on the head, scaled with it
EAR_TURN = 50                                                      # the ears open forwards and outwards
def EAR(s): return Matrix.Translation((s * 0.088, 0.02, 0.142)) @ Matrix.Rotation(math.radians(s * EAR_TURN), 4, 'Z') @ Matrix.Rotation(s * 0.22, 4, 'Y') @ Matrix.Rotation(0.12, 4, 'X')
p = [ball(0.15, (0.17, 0, 0.465), (1.05, 0.88, 1.02)), ball(0.145, (0.04, 0, 0.47), (1.2, 0.88, 0.95)),
     ball(0.137, (-0.1, 0, 0.465), (1.2, 0.86, 0.95)), ball(0.133, (-0.22, 0, 0.475), (1.05, 0.95, 1.0)),
     ball(0.1, (0.24, 0, 0.42), (0.9, 0.9, 1.0))]
p += limb([(0.2, 0, 0.5), (0.3, 0, 0.57), (0.37, 0, 0.635)], [0.125, 0.115, 0.112])
for x, z, a in ((0.3, 0.5, 0.35), (0.29, 0.43, 0.15)):          # ruff on the chest
    for y in (-0.045, 0.035): p.append(cone(0.05, 0.1, (x - 0.02, y, z + 0.01), Matrix.Rotation(math.pi - a, 4, 'Y'), 0.7))
for s in (-1, 1):
    y = s * 0.085
    p += limb([(0.18, y * 0.8, 0.45), (0.15, y, 0.29), (0.175, y, 0.14), (0.185, y, 0.055)], [0.085, 0.052, 0.036, 0.036])
    p += limb([(-0.21, y * 0.85, 0.44), (-0.15, y * 1.12, 0.31), (-0.275, y * 1.05, 0.17), (-0.25, y * 1.05, 0.055)], [0.115, 0.075, 0.035, 0.036])
    for x in (0.2, -0.235):                                                                    # paw and four toes
        yy = y if x > 0 else y * 1.05
        p.append(ball(0.045, (x + 0.004, yy, 0.036), (1.2, 1, 0.8)))
        for t in (-1.5, -0.5, 0.5, 1.5):
            p.append(ball(0.0185, (x + 0.05 - abs(t) * 0.006, yy + t * 0.019, 0.022), (1.35, 0.8, 1.05), n=16))
p += limb([(-0.3, 0, 0.52), (-0.41, 0, 0.53), (-0.52, 0, 0.51), (-0.63, 0, 0.5), (-0.74, 0, 0.53), (-0.84, 0, 0.6)], [0.05, 0.04, 0.038, 0.039, 0.036, 0.018])
# head: a wide skull, cheeks, two whisker pads, a chin
p += [hb(0.15, h(0, 0.012, 0), (1.05, 1.02, 0.86), HR, 32), hb(0.1, h(0, -0.06, -0.018), (1.12, 1.0, 0.86), HR), hb(0.05, h(0, -0.138, -0.022), (0.8, 1.05, 0.9), HR), hb(0.046, h(0, -0.112, 0.022), (0.75, 1.0, 1.0), HR), hb(0.04, h(0, -0.138, -0.088), (1.1, 0.95, 0.7), HR)]
for s in (-1, 1):
    p += [hb(0.072, h(s * 0.072, -0.052, -0.05), (1.0, 1.1, 0.85), HR), hb(0.043, h(s * 0.033, -0.162, -0.052), (1.05, 0.85, 0.85), HR)]
    p.append(cone(0.08, 0.14, HM @ EAR(s) @ Vector((0, 0, 0)), HM.to_3x3().to_4x4() @ EAR(s).to_3x3().to_4x4(), 0.45))   # ear
skin = join(p, 'Cat_Skin')
apply(skin, 'REMESH', mode='VOXEL', voxel_size=0.0075)
apply(skin, 'SMOOTH', factor=0.5, iterations=5)
for s in (-1, 1):                                                                               # hollow the ears
    c = cone(0.05, 0.095, HM @ EAR(s) @ Vector((0, -0.036, 0.012)), HM.to_3x3().to_4x4() @ EAR(s).to_3x3().to_4x4(), 0.5)
    m = skin.modifiers.new('ear', 'BOOLEAN'); m.object = c; m.operation = 'DIFFERENCE'; m.solver = 'EXACT'
    bpy.context.view_layer.objects.active = skin; bpy.ops.object.modifier_apply(modifier='ear')
    bpy.data.objects.remove(c, do_unlink=True)
apply(skin, 'SMOOTH', factor=0.4, iterations=2)
apply(skin, 'DECIMATE', ratio=min(1.0, 26000 / (len(skin.data.polygons) * 2)))
bm = bmesh.new(); bm.from_mesh(skin.data)
bmesh.ops.dissolve_degenerate(bm, dist=1e-5, edges=bm.edges); bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
islands, seen = [], set()
for v in bm.verts:                                                                              # crumbs left by the remesh
    if v in seen: continue
    stack, isl = [v], []
    seen.add(v)
    while stack:
        a = stack.pop(); isl.append(a)
        for e in a.link_edges:
            b = e.other_vert(a)
            if b not in seen: seen.add(b); stack.append(b)
    islands.append(isl)
islands.sort(key=len)
bmesh.ops.delete(bm, geom=[v for isl in islands[:-1] for v in isl], context='VERTS')
bm.to_mesh(skin.data); bm.free()
bpy.context.view_layer.objects.active = skin
bpy.ops.object.select_all(action='DESELECT'); skin.select_set(True)
bpy.ops.object.shade_smooth()
bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='SELECT')
bpy.ops.uv.smart_project(angle_limit=math.radians(66), island_margin=0.006); bpy.ops.object.mode_set(mode='OBJECT')

# ---------------------------------------------------------------- the painted fur: where each texel lies on him, then colours
def lin(c): return np.where(c <= 0.04045, c / 12.92, ((c + 0.055) / 1.055) ** 2.4)
def rgb(x): return np.array([int(x[i:i + 2], 16) / 255 for i in (1, 3, 5)])
def bakemap(kind):
    im = bpy.data.images.new(kind, TEX, TEX, alpha=False, float_buffer=True); im.colorspace_settings.name = 'Non-Color'
    n = nt.nodes.new('ShaderNodeTexImage'); n.image = im; nt.nodes.active = n
    kw = dict(normal_space='OBJECT') if kind == 'NORMAL' else {}
    bpy.ops.object.bake(type=kind, margin=8, **kw)
    a = np.empty(TEX * TEX * 4, np.float32); im.pixels.foreach_get(a); nt.nodes.remove(n)
    return a.reshape(-1, 4)[:, :3].astype(np.float64)
fur = bpy.data.materials.new('Cat_Fur'); fur.use_nodes = True; nt = fur.node_tree
skin.data.materials.clear(); skin.data.materials.append(fur)
sc.render.engine = 'CYCLES'; sc.cycles.samples = 1; sc.cycles.device = 'CPU'
P, N = bakemap('POSITION'), bakemap('NORMAL') * 2 - 1

rng = np.random.default_rng(4); grid = rng.random((64, 64, 64))
def noise(q):
    i = np.floor(q).astype(int); f = q - i; f = f * f * (3 - 2 * f); r = 0
    for a in (0, 1):
        for b in (0, 1):
            for c in (0, 1):
                w = (f[:, 0] if a else 1 - f[:, 0]) * (f[:, 1] if b else 1 - f[:, 1]) * (f[:, 2] if c else 1 - f[:, 2])
                r = r + w * grid[(i[:, 0] + a) % 64, (i[:, 1] + b) % 64, (i[:, 2] + c) % 64]
    return r
def step(a, b, v): t = np.clip((v - a) / (b - a), 0, 1); return t * t * (3 - 2 * t)
x, y, z = P.T
Q = (np.array(HM.inverted()) @ np.c_[P, np.ones(len(P))].T).T[:, :3]; hx, hy, hz = Q.T            # in head space
NF = -(N @ np.array(HM.to_3x3())[:, 1]) / S                                                         # how much it faces his front
head = step(0.225, 0.19, np.linalg.norm(Q * [1, 1, 0.8], axis=1)) * (x > 0.24)
tail = step(-0.33, -0.38, x) * step(0.4, 0.44, z)
legs = step(0.36, 0.3, z) * (1 - head) * (1 - tail)
w1, w2 = noise(P * 9) - 0.5, noise(P * 26 + 7) - 0.5
strand = noise(P * [70, 190, 190]) * 0.6 + noise(P * [130, 300, 300] + 3) * 0.4                  # hair lies along the body
strand = np.where(legs + tail > 0.5, noise(P * [190, 190, 60]) * 0.6 + noise(P * [300, 300, 110]) * 0.4, strand)
strand = np.where(head > 0.5, noise(Q * [150, 150, 90]) * 0.6 + noise(Q * [260, 260, 150]) * 0.4, strand)
base, dark, pale, cream = rgb('#ee9a45'), rgb('#b9571f'), rgb('#f8bd74'), rgb('#fff3de')
C = np.repeat(base[None], len(P), 0)
def mix(colour, a): global C; C = C + (np.asarray(colour) - C) * np.clip(a, 0, 1)[:, None]
mix(pale, step(0.5, 0.34, z) * (1 - head) * 0.8)                                               # lighter towards the belly
edge = (strand - 0.5) * 0.9 + w2 * 0.5
torso = (1 - head) * (1 - tail) * (1 - legs)
stripe = np.sin(x * 48 + w1 * 5.5 + (z - 0.5) * 9) + edge
mix(dark, step(0.25, 0.65, stripe) * torso * step(0.37, 0.47, z + w1 * 0.08) * step(0.27, 0.22, x))
mix(dark, step(0.25, 0.7, np.sin(z * 82 + w1 * 4) + edge) * legs * step(0.09, 0.13, z) * 0.9)
along = -x * 60
mix(dark, step(0.05, 0.5, np.sin(along + w1 * 3) + edge) * tail)
mix(dark, step(-0.76, -0.79, x) * tail)                                   # dark tail tip
mix(cream, step(0.385, 0.335, z + w1 * 0.05 + edge * 0.02) * torso * step(0.055, 0.02, np.abs(y)) * 0.9)   # belly
mix(cream, step(0.27, 0.3, x + edge * 0.02) * step(0.6, 0.52, z) * (1 - head))                # chest ruff
mix(cream, step(0.088, 0.07, z + edge * 0.01) * (1 - head) * ((np.abs(x - 0.21) < 0.09) | (np.abs(x + 0.235) < 0.08)))                                    # socks
# face: cream muzzle, chin and cheeks; the tabby's M, eye lines and cheek stripes; pink inside the ears
muz = np.hypot(hx / 0.088, (hz + 0.075) / 0.062)
mix(cream, step(1.12, 0.92, muz + edge * 0.1) * head * step(-0.02, -0.06, hy))
mix(pale, step(0.07, 0.045, np.hypot(np.abs(hx) - 0.066, (hz - 0.02) / 1.15) + edge * 0.006) * head * (hy < 0))
brow = head * step(0.055, 0.075, hz) * step(0.165, 0.14, hz)
for c0, wd in ((0.0, 0.011), (0.034, 0.010), (0.068, 0.010)):
    mix(dark, step(wd, wd * 0.45, np.abs(np.abs(hx) - c0 - (hz - 0.06) * (0.15 if c0 else 0)) + edge * 0.004) * brow)
back = head * step(-0.02, 0.02, hy)
mix(dark, step(0.2, 0.6, np.sin(hx * 75) + edge) * back * step(0.1, 0.08, np.abs(hx)) * step(0.03, 0.06, hz) * step(0.16, 0.13, hz))
for z0, sl in ((-0.012, 0.25), (-0.05, 0.05)):
    mix(dark, step(0.0085, 0.004, np.abs(hz - z0 + (np.abs(hx) - 0.12) * sl) + edge * 0.003) * head * step(0.105, 0.125, np.abs(hx)))
NH = N @ np.array(HM.to_3x3()) / S                                                                  # normals in head space
for s_ in (-1, 1):
    M = np.array(EAR(s_).inverted()); E = Q @ M[:3, :3].T + M[:3, 3]; NE = NH @ M[:3, :3].T
    ear = step(-0.035, -0.02, E[:, 2]) * (np.linalg.norm(Q, axis=1) < 0.36) * (x > 0.2) * (hx * s_ > 0)
    mix(dark, ear * step(0.035, 0.06, E[:, 2] + edge * 0.02))
    mix(rgb('#e79a94'), ear * step(0.3, 0.55, -NE[:, 1]) * step(1, 0.75, np.abs(E[:, 0]) / np.maximum(0.056 * (0.06 - E[:, 2]) / 0.1, 1e-3)))
mix(rgb('#7a3a24'), head * step(0.0035, 0.0015, np.abs(hx)) * step(-0.05, -0.054, hz) * step(-0.083, -0.079, hz) * (hy < -0.1))   # lip line
spots = np.hypot((np.abs(hx) - 0.045), 1) * 0 + sum(step(0.0042, 0.002, np.hypot(np.abs(hx) - a, hz - b)) for a, b in ((0.038, -0.045), (0.055, -0.048), (0.046, -0.06)))
mix(rgb('#a8663a'), spots * head * (hy < -0.1))                                                # whisker spots
C[np.abs(P).sum(1) < 1e-9] = base                                                             # texels the bake missed
C = np.clip(C * (0.86 + 0.28 * strand)[:, None], 0, 1)
img = bpy.data.images.new('StrayCat_Fur', TEX, TEX, alpha=False)
px = np.ones((TEX * TEX, 4), np.float32); px[:, :3] = C
img.pixels.foreach_set(px.ravel()); img.filepath_raw = os.path.join(ART, 'StrayCat_Fur.png'); img.file_format = 'PNG'; img.save()
tn = nt.nodes.new('ShaderNodeTexImage'); tn.image = img
bs = next(n for n in nt.nodes if n.type == 'BSDF_PRINCIPLED'); bs.inputs['Roughness'].default_value = 0.85
nt.links.new(tn.outputs['Color'], bs.inputs['Base Color'])

# ---------------------------------------------------------------- eyes, nose, whiskers
def flat(name, c, rough=0.6):
    m = bpy.data.materials.new('Cat_' + name); m.use_nodes = True
    b = next(n for n in m.node_tree.nodes if n.type == 'BSDF_PRINCIPLED')
    b.inputs['Base Color'].default_value = (*lin(rgb(c)), 1); b.inputs['Roughness'].default_value = rough
    return m
IRIS, INK, WHITE, PINK, LID, WHISKER = flat('Iris', '#b9cf52', 0.3), flat('Ink', '#221a17', 0.3), flat('White', '#fffdf6'), flat('Pink', '#dd7f86'), flat('Lid', '#7a3a1c'), flat('Whisker', '#2b211d')
extra = []
def add(o, m): o.data.materials.clear(); o.data.materials.append(m); bpy.ops.object.shade_smooth(); extra.append(o)
for s in (-1, 1):
    e = Vector((s * 0.076, -0.1, 0.022)); tilt = Matrix.Rotation(math.radians(s * 40), 4, 'Z')   # turned out, like a real cat's
    rot = (HM.to_3x3().to_4x4() @ tilt).to_euler()
    def at(dx, dy, dz): return HM @ (e + (tilt @ Vector((dx, dy, dz))))
    add(hb(0.0435, at(0, -0.001, 0), (1.03, 0.8, 1.02), rot, 28), LID)                         # dark rim round the eye
    add(hb(0.041, at(0, -0.0065, 0), (1, 0.8, 0.98), rot, 28), IRIS)
    add(hb(0.024, at(-s * 0.007, -0.0215, 0), (0.75, 0.8, 1.2), rot, 24), INK)
    add(hb(0.0085, at(s * 0.004, -0.0385, 0.014), (1, 0.6, 1), rot, 12), WHITE)
    add(hb(0.0045, at(-s * 0.014, -0.0385, -0.012), (1, 0.6, 1), rot, 10), WHITE)
    for k, (z0, a) in enumerate(((-0.035, 0.32), (-0.055, -0.02), (-0.075, -0.36))):            # whiskers: a material of their own, which the game draws without an outline
        cu = bpy.data.curves.new('w', 'CURVE'); cu.dimensions = '3D'; cu.bevel_depth = 1; cu.bevel_resolution = 1
        sp = cu.splines.new('POLY'); sp.points.add(6)
        for i, q in enumerate(sp.points):
            t = i / 6; q.co = (*h(s * (0.05 + 0.15 * t), -0.178 + 0.13 * t * t, z0 + a * 0.15 * t - 0.035 * t * t), 1); q.radius = 0.0038 * (1 - t) + 0.0012
        o = bpy.data.objects.new('w', cu); sc.collection.objects.link(o)
        bpy.ops.object.select_all(action='DESELECT'); o.select_set(True); bpy.context.view_layer.objects.active = o
        bpy.ops.object.convert(target='MESH'); add(bpy.context.object, WHISKER)
add(hb(0.0165, h(0, -0.193, -0.027), (1.2, 0.7, 0.75), HR, 16), PINK)
face = join(extra, 'Cat_Face')

# ---------------------------------------------------------------- bones
arm = bpy.data.objects.new('Cat_Rig', bpy.data.armatures.new('Cat_Rig')); sc.collection.objects.link(arm)
bpy.ops.object.select_all(action='DESELECT'); arm.select_set(True); bpy.context.view_layer.objects.active = arm
bpy.ops.object.mode_set(mode='EDIT')
def bone(n, a, b, parent=None):
    q = arm.data.edit_bones.new(n); q.head, q.tail = a, b
    if parent: q.parent = arm.data.edit_bones[parent]
bone('Body', (0, 0, 0.47), (0, 0, 0.6)); arm.data.edit_bones['Body'].use_deform = False      # carries him; the spine bends both ways from it
bone('Loin', (0, 0, 0.47), (-0.12, 0, 0.475), 'Body'); bone('Hips', (-0.12, 0, 0.475), (-0.27, 0, 0.48), 'Loin')
bone('Chest', (0, 0, 0.47), (0.12, 0, 0.48), 'Body'); bone('Ribs', (0.12, 0, 0.48), (0.24, 0, 0.5), 'Chest')
bone('Neck', (0.24, 0, 0.52), (0.36, 0, 0.62), 'Ribs'); bone('Head', (0.36, 0, 0.62), (0.42, 0, 0.82), 'Neck')
for n, s in (('N', -1), ('F', 1)):
    y0 = s * 0.085; y1 = y0 * 1.05
    bone('Blade' + n, (0.15, y0 * 0.7, 0.54), (0.185, y0 * 0.85, 0.42), 'Ribs')                 # the shoulder blade slides on the ribs
    bone('FrontUp' + n, (0.185, y0 * 0.85, 0.42), (0.15, y0, 0.29), 'Blade' + n); bone('FrontLow' + n, (0.15, y0, 0.29), (0.178, y0, 0.13), 'FrontUp' + n)
    bone('FrontPaw' + n, (0.178, y0, 0.13), (0.215, y0, 0.025), 'FrontLow' + n)
    bone('BackUp' + n, (-0.21, y0 * 0.9, 0.44), (-0.155, y0 * 1.1, 0.31), 'Hips'); bone('BackLow' + n, (-0.155, y0 * 1.1, 0.31), (-0.27, y1, 0.17), 'BackUp' + n)
    bone('BackPaw' + n, (-0.27, y1, 0.17), (-0.225, y1, 0.025), 'BackLow' + n)
tp = [(-0.27, 0, 0.51), (-0.37, 0, 0.53), (-0.47, 0, 0.52), (-0.57, 0, 0.505), (-0.67, 0, 0.505), (-0.76, 0, 0.54), (-0.85, 0, 0.61)]
for i in range(6): bone(f'Tail{i + 1}', tp[i], tp[i + 1], f'Tail{i}' if i else 'Hips')
bpy.ops.object.mode_set(mode='OBJECT')
bpy.ops.object.select_all(action='DESELECT'); skin.select_set(True); arm.select_set(True); bpy.context.view_layer.objects.active = arm
bpy.ops.object.parent_set(type='ARMATURE_AUTO')
g = face.vertex_groups.new(name='Head'); g.add(range(len(face.data.vertices)), 1, 'REPLACE')
# the head stays in one piece, so the eyes and whiskers never slide on it
idx = {v.index for v in skin.data.vertices if (HM.inverted() @ v.co).length < 0.15 or ((HM.inverted() @ v.co).z > -0.05 and v.co.x > 0.24 and v.co.z > 0.62)}
for grp in skin.vertex_groups:
    if grp.name == 'Head': grp.add(list(idx), 1, 'REPLACE')
    else: grp.remove(list(idx))
cat = join([skin, face], 'Cat_Mesh')
bpy.context.view_layer.objects.active = cat
bpy.ops.object.vertex_group_limit_total(group_select_mode='ALL', limit=4); bpy.ops.object.vertex_group_normalize_all(lock_active=False)
loose = sum(1 for v in cat.data.vertices if not v.groups)
print('CAT tris', sum(len(q.vertices) - 2 for q in cat.data.polygons), 'unweighted', loose, 'bones', len(arm.data.bones), 'crumbs', len(islands) - 1)
assert loose == 0

bpy.ops.wm.save_as_mainfile(filepath=os.path.join(HERE, 'StrayCat.blend'))
if '--' in sys.argv:                                              # a look from the player's side
    cam = bpy.data.objects.new('Cam', bpy.data.cameras.new('Cam')); sc.collection.objects.link(cam); sc.camera = cam
    cam.data.type = 'ORTHO'; cam.data.ortho_scale = 1.6; cam.location = (-0.13, -5, 1.08); cam.rotation_euler = (math.radians(83), 0, 0)
    sc.world = bpy.data.worlds.new('W'); sc.world.use_nodes = True
    next(n for n in sc.world.node_tree.nodes if n.type == 'BACKGROUND').inputs[0].default_value = (0.6, 0.68, 0.75, 1)
    sun = bpy.data.objects.new('S', bpy.data.lights.new('S', 'SUN')); sun.data.energy = 3; sun.rotation_euler = (0.7, 0.4, 0); sc.collection.objects.link(sun)
    sc.view_settings.view_transform = 'Standard'
    sc.render.resolution_x = 1100; sc.render.resolution_y = 760; sc.cycles.samples = 24
    sc.render.filepath = sys.argv[-1]; bpy.ops.render.render(write_still=True)
