"""The stray cat who steals items in play (D116). Run with Blender 5.2.5 in background mode:
    blender.exe -b --python-exit-code 1 -P build_stray_cat.py [-- preview.png]
Writes StrayCat.blend here and the fur picture in Art/Models/Characters. Then run animate_stray_cat.py: it gives him his
trot and gallop and writes StrayCat.fbx.
An orange tabby: one smooth skin made from many overlapping shapes, laid out again in
even four-sided faces for the game, a painted fur texture, separate eyes,
nose and whiskers, and a skeleton. He runs and looks towards +X and is seen from -Y."""
import bpy, bmesh, math, os, sys
import numpy as np
from mathutils import Vector, Matrix
HERE = os.path.dirname(os.path.abspath(__file__))
ART = os.path.normpath(os.path.join(HERE, '..', '..', 'Assets', '_Project', 'Art', 'Models', 'Characters'))
TEX = 2048
EYE_TURN, EYE_GAP, TILT, LID = 56, 0.084, 7, 0.031                 # his eyes: turned sideways (degrees), from the middle, outer corners up (degrees), how open
QUADS, PAW, FACE = 2700, 0.8, 0.8                              # how many faces, and how much finer the paws and the head are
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
FAT = 1.0                                                       # 0 = the slim cat, 1 = the fat one
def fat(slim, full): return slim + (full - slim) * FAT
LEG = fat(0.085, 0.105)                                         # how far his legs stand from the middle
TAIL = fat(1, 0.74)                                              # its length
LEGS = fat(1, 0.68)                                             # their length above the paws, set at the end
S = fat(1.08, 1.27)                                                        # a slightly big head reads better at play size
H, YAW = Vector((0.41, 0, 0.655)), math.radians(90)          # head: 0 = facing the viewer, 90 = facing where he runs
HM = Matrix.Translation(H) @ Matrix.Rotation(YAW, 4, 'Z') @ Matrix.Rotation(math.radians(4), 4, 'X') @ Matrix.Scale(S, 4)
def h(x, y, z): return HM @ Vector((x, y, z))                     # head space: -y = his face, x = side, z = up
HR = HM.to_euler()
def hb(r, *a, **k): return ball(r * S, *a, **k)                       # a ball on the head, scaled with it
EAR_TURN = 50                                                      # the ears open forwards and outwards
def EAR(s): return Matrix.Translation((s * 0.088, 0.02, 0.142)) @ Matrix.Rotation(math.radians(s * EAR_TURN), 4, 'Z') @ Matrix.Rotation(s * 0.22, 4, 'Y') @ Matrix.Rotation(0.12, 4, 'X')
p = [ball(fat(0.15, 0.195), (0.16, 0, fat(0.465, 0.44)), (1.05, fat(0.88, 1.0), 1.02)), ball(fat(0.145, 0.222), (0.04, 0, fat(0.47, 0.425)), (1.2, fat(0.88, 0.98), 0.95)),
     ball(fat(0.137, 0.235), (-0.09, 0, fat(0.465, 0.415)), (fat(1.2, 1.1), fat(0.86, 0.98), 0.95)), ball(fat(0.133, 0.195), (-0.2, 0, fat(0.475, 0.445)), (1.05, fat(0.95, 1.05), 1.0)),
     ball(0.1, (0.24, 0, 0.42), (0.9, 0.9, 1.0))]
p += limb([(0.2, 0, 0.5), (0.3, 0, 0.57), (0.37, 0, 0.635)], [fat(0.125, 0.165), fat(0.115, 0.16), fat(0.112, 0.15)])
for x, z, a in ((0.3, 0.5, 0.35), (0.29, 0.43, 0.15)):          # ruff on the chest
    for y in (-0.045, 0.035): p.append(cone(0.05, 0.1, (x - 0.02, y, z + 0.01), Matrix.Rotation(math.pi - a, 4, 'Y'), 0.7))
for s in (-1, 1):
    y = s * LEG
    p += limb([(0.18, y * 0.8, 0.45), (0.15, y, 0.29), (0.175, y, 0.14), (0.185, y, 0.055)], [fat(0.085, 0.1), fat(0.052, 0.074), fat(0.036, 0.055), fat(0.036, 0.05)])
    p += limb([(-0.21, y * 0.85, 0.44), (-0.15, y * 1.12, 0.31), (-0.275, y * 1.05, 0.17), (-0.25, y * 1.05, 0.055)], [fat(0.115, 0.14), fat(0.075, 0.1), fat(0.035, 0.055), fat(0.036, 0.05)])
    for x in (0.2, -0.235):                                                                    # paw and four toes
        yy = y if x > 0 else y * 1.05
        p.append(ball(fat(0.045, 0.051), (x + 0.004, yy, 0.036), (1.2, 1, 0.8)))
        for t in (-1.5, -0.5, 0.5, 1.5):
            p.append(ball(0.0185, (x + 0.05 - abs(t) * 0.006, yy + t * 0.019, 0.022), (1.35, 0.8, 1.05), n=16))
p += limb([(-0.3 + (x + 0.3) * TAIL, 0, z) for x, z in ((-0.3, 0.52), (-0.41, 0.53), (-0.52, 0.51), (-0.63, 0.5), (-0.74, 0.53), (-0.84, 0.6))], [fat(0.05, 0.068), fat(0.04, 0.062), fat(0.038, 0.064), fat(0.039, 0.068), fat(0.036, 0.062), fat(0.018, 0.034)])
# head: a wide skull, cheeks, two whisker pads, a chin
p += [hb(0.15, h(0, 0.012, 0), (1.05, 1.02, 0.86), HR, 32), hb(0.1, h(0, -0.06, -0.018), (1.12, 1.0, 0.86), HR), hb(0.05, h(0, fat(-0.138, -0.112), -0.022), (fat(0.8, 1.0), 1.0, 0.9), HR), hb(0.046, h(0, fat(-0.112, -0.095), 0.022), (0.75, 1.0, 1.0), HR), hb(0.04, h(0, fat(-0.138, -0.112), -0.085), (1.1, 0.95, 0.7), HR)]
for s in (-1, 1):
    p += [hb(fat(0.072, 0.089), h(s * fat(0.072, 0.078), fat(-0.052, -0.045), fat(-0.05, -0.054)), (1.0, 1.1, 0.85), HR), hb(0.043, h(s * 0.033, fat(-0.162, -0.138), -0.05), (1.05, 0.85, 0.85), HR)]
    p.append(cone(0.08, fat(0.14, 0.12), HM @ EAR(s) @ Vector((0, 0, 0)), HM.to_3x3().to_4x4() @ EAR(s).to_3x3().to_4x4(), 0.45))   # ear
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
# A clean skin for the game: even four-sided faces, the same on both sides, laid back on the detailed shape. The head, the
# ears and the paws are blown up first, so they get smaller faces than the plain belly, then put back.
high = skin.copy(); high.data = skin.data.copy(); sc.collection.objects.link(high)
FEET = [Vector((x_ + 0.02, s * LEG * k, 0.0)) for x_, k in ((0.2, 1), (-0.235, 1.05)) for s in (-1, 1)]
TIP = Vector((-0.3 - 0.54 * TAIL, 0, 0.6))
def blow(v, back=False):
    q = v.copy()
    for c, r, k in [(f, 0.13, PAW) for f in FEET] + [(H, 0.45, FACE), (TIP, 0.16, 0.6)]:
        d = v - c; m = d.length
        if m >= r or m < 1e-9: continue
        if back:                                                      # the way back is found by halving
            lo, hi = 0.0, r
            for _ in range(30):
                g = (lo + hi) / 2
                if g + k * g * (1 - g / r) ** 2 < m: lo = g
                else: hi = g
            q = c + d * (lo / m)
        else: q = c + d * (1 + k * (1 - m / r) ** 2)
        break
    return q
for v in skin.data.vertices: v.co = blow(v.co)
skin.data.use_mirror_y = True
print('QUADS', bpy.ops.object.quadriflow_remesh(mode='FACES', target_faces=QUADS, use_mesh_symmetry=True, use_preserve_sharp=False, use_preserve_boundary=False, smooth_normals=False, seed=1))
bm = bmesh.new(); bm.from_mesh(skin.data)                                                     # the two halves meet in the middle
rim = [v for v in bm.verts if v.is_boundary]; print('RIM', len(rim), max((abs(v.co.y) for v in rim), default=0))
for v in rim: v.co.y = 0
bmesh.ops.remove_doubles(bm, verts=rim, dist=0.004); bmesh.ops.dissolve_degenerate(bm, dist=1e-4, edges=bm.edges); bmesh.ops.holes_fill(bm, edges=[e for e in bm.edges if e.is_boundary], sides=8); bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
print('OPEN', sum(e.is_boundary for e in bm.edges), 'ODD', sum(not e.is_manifold for e in bm.edges)); bm.to_mesh(skin.data); bm.free()
for v in skin.data.vertices: v.co = blow(v.co, True)
apply(skin, 'SHRINKWRAP', target=high, wrap_method='NEAREST_SURFACEPOINT')
apply(skin, 'SMOOTH', factor=0.3, iterations=1); apply(skin, 'SHRINKWRAP', target=high, wrap_method='NEAREST_SURFACEPOINT')
bpy.data.objects.remove(high, do_unlink=True)
bpy.ops.object.select_all(action='DESELECT'); skin.select_set(True); bpy.context.view_layer.objects.active = skin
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
head = step(0.225, 0.19, np.linalg.norm(Q * [1, 1, 0.8], axis=1)) * step(0.23, 0.31, x)
tail = step(-0.33, -0.38, x) * step(0.4, 0.44, z)
legs = step(0.36, 0.3, z) * (1 - head) * (1 - tail) * np.maximum(step(0.24, 0.2, z), np.maximum(step(0.095, 0.075, np.abs(x - 0.165)), step(-0.1, -0.13, x)))   # not the hanging belly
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
along = -x * 60 / TAIL
mix(dark, step(0.05, 0.5, np.sin(along + w1 * 3) + edge) * tail)
mix(dark, step(-0.3 - 0.46 * TAIL, -0.3 - 0.49 * TAIL, x) * tail)                                   # dark tail tip
mix(cream, step(0.385, 0.335, z + w1 * 0.05 + edge * 0.02) * torso * step(fat(0.055, 0.19), fat(0.02, 0.1), np.abs(y)) * 0.9)   # belly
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
smile = np.abs(hz + 0.083 - 5 * (np.abs(hx) - 0.024) ** 2)
mix(rgb('#7a3a24'), head * step(0.0036, 0.0018, smile) * step(0.058, 0.052, np.abs(hx)) * (hy < -0.06))
spots = np.hypot((np.abs(hx) - 0.045), 1) * 0 + sum(step(0.0042, 0.002, np.hypot(np.abs(hx) - a, hz - b)) for a, b in ((0.038, -0.045), (0.055, -0.048), (0.046, -0.06)))
mix(rgb('#a8663a'), spots * head * (hy < -0.1))                                                # whisker spots
C[np.abs(P).sum(1) < 1e-9] = base                                                             # texels the bake missed
C = np.clip(C * (0.86 + 0.28 * strand)[:, None], 0, 1)
# the eyes are painted flat on the face, on its front and turned a little sideways: a calm upper lid, a wide pupil, two lights
for s_ in (-1, 1):
    turn = math.radians(EYE_TURN); ex = np.array([s_ * EYE_GAP, -0.125, 0.022])
    u = (Q - ex) @ np.array([math.cos(turn), s_ * math.sin(turn), 0]) * s_; v = hz - ex[2]            # u: away from the nose, v: up
    side = head * ((Q - ex) @ np.array([s_ * math.sin(turn), -math.cos(turn), 0]) > -0.06) * (hx * s_ > 0.005)
    def disc(cu, cv, a, b, soft=0.06): return step(1 + soft, 1 - soft, np.hypot((u - cu) / a, (v - cv) / b))
    u0, v0 = u, v; tilt = math.radians(TILT); u, v = u * math.cos(tilt) + v * math.sin(tilt), v * math.cos(tilt) - u * math.sin(tilt)       # the outer corners sit higher, like a real cat's
    lid = LID - 5.5 * u * u                                                                                # the upper lid's edge
    shut = step(0.0022, -0.0022, v - lid)
    mix(rgb('#3a211a'), side * disc(0, 0, 0.0475, 0.0415) * step(0.0085, 0.0045, v - lid))
    mix(rgb('#a9c452'), side * disc(0, -0.001, 0.042, 0.037) * shut)
    mix(rgb('#d3dd7c'), side * disc(0, -0.017, 0.027, 0.014, 0.4) * shut * 0.8)
    mix(rgb('#1d1512'), side * step(1.06, 0.94, np.hypot((u0 + 0.004) / 0.0205, (v0 + 0.001) / 0.031)) * shut)      # the pupils stay upright
    mix(rgb('#ffffff'), side * disc(-0.004 + 0.009 * s_, 0.0095, 0.0078, 0.0078, 0.12))                       # the light falls from the same side in both eyes
img = bpy.data.images.new('StrayCat_Fur', TEX, TEX, alpha=False)
px = np.ones((TEX * TEX, 4), np.float32); px[:, :3] = C
img.pixels.foreach_set(px.ravel()); img.filepath_raw = os.path.join(ART, 'StrayCat_Fur.png'); img.file_format = 'PNG'; img.save()
tn = nt.nodes.new('ShaderNodeTexImage'); tn.image = img
bs = next(n for n in nt.nodes if n.type == 'BSDF_PRINCIPLED'); bs.inputs['Roughness'].default_value = 0.85
nt.links.new(tn.outputs['Color'], bs.inputs['Base Color'])

# ---------------------------------------------------------------- nose, whiskers
def flat(name, c, rough=0.6):
    m = bpy.data.materials.new('Cat_' + name); m.use_nodes = True
    b = next(n for n in m.node_tree.nodes if n.type == 'BSDF_PRINCIPLED')
    b.inputs['Base Color'].default_value = (*lin(rgb(c)), 1); b.inputs['Roughness'].default_value = rough
    return m
PINK, WHISKER = flat('Pink', '#dd7f86'), flat('Whisker', '#2b211d')
extra = []
def add(o, m): o.data.materials.clear(); o.data.materials.append(m); bpy.ops.object.shade_smooth(); extra.append(o)
for s in (-1, 1):
    for k, (z0, a) in enumerate(((-0.04, 0.12), (-0.055, -0.14), (-0.07, -0.4))):            # whiskers: a material of their own, which the game draws without an outline
        cu = bpy.data.curves.new('w', 'CURVE'); cu.dimensions = '3D'; cu.bevel_depth = 1; cu.bevel_resolution = 0
        sp = cu.splines.new('POLY'); sp.points.add(6)
        for i, q in enumerate(sp.points):
            t = i / 6; q.co = (*h(s * (0.05 + fat(0.15, 0.2) * t), fat(-0.178, -0.15) + fat(0.11, 0.07) * t * t, z0 + a * 0.15 * t - fat(0.035, 0.012) * t * t), 1); q.radius = 0.003 * (1 - t) + 0.001
        o = bpy.data.objects.new('w', cu); sc.collection.objects.link(o)
        bpy.ops.object.select_all(action='DESELECT'); o.select_set(True); bpy.context.view_layer.objects.active = o
        bpy.ops.object.convert(target='MESH'); add(bpy.context.object, WHISKER)
add(hb(0.0165, h(0, fat(-0.193, -0.156), -0.024), (1.2, 0.7, 0.75), HR, 12), PINK)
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
    y0 = s * LEG; y1 = y0 * 1.05
    bone('Blade' + n, (0.15, y0 * 0.7, 0.54), (0.185, y0 * 0.85, 0.42), 'Ribs')                 # the shoulder blade slides on the ribs
    bone('FrontUp' + n, (0.185, y0 * 0.85, 0.42), (0.15, y0, 0.29), 'Blade' + n); bone('FrontLow' + n, (0.15, y0, 0.29), (0.178, y0, 0.13), 'FrontUp' + n)
    bone('FrontPaw' + n, (0.178, y0, 0.13), (0.215, y0, 0.025), 'FrontLow' + n)
    bone('BackUp' + n, (-0.21, y0 * 0.9, 0.44), (-0.155, y0 * 1.1, 0.31), 'Hips'); bone('BackLow' + n, (-0.155, y0 * 1.1, 0.31), (-0.27, y1, 0.17), 'BackUp' + n)
    bone('BackPaw' + n, (-0.27, y1, 0.17), (-0.225, y1, 0.025), 'BackLow' + n)
tp = [(-0.27, 0, 0.51), (-0.37, 0, 0.53), (-0.47, 0, 0.52), (-0.57, 0, 0.505), (-0.67, 0, 0.505), (-0.76, 0, 0.54), (-0.85, 0, 0.61)]
tp = [(-0.3 + (x_ + 0.3) * TAIL if x_ < -0.3 else x_, 0, z_) for x_, _, z_ in tp]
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
# Each leg moves only its own skin: what it would pull along from the belly follows the spine instead. Then smoothed.
names = [grp.name for grp in skin.vertex_groups]; col = {n: i for i, n in enumerate(names)}
co = np.array([v.co for v in skin.data.vertices]); W = np.zeros((len(co), len(names)))
for v in skin.data.vertices:
    for e in v.groups: W[v.index, e.group] = e.weight
fixed = np.zeros(len(co), bool); fixed[list(idx)] = True
spare = np.zeros(len(co))
for n in names:
    if not n.startswith(('Front', 'Back', 'Blade')): continue
    b = arm.data.bones[n]; a0, a1 = np.array(b.head_local), np.array(b.tail_local); d = a1 - a0
    t = np.clip((co - a0) @ d / (d @ d), 0, 1); far = np.linalg.norm(co - a0 - t[:, None] * d, axis=1)
    near, end = {'BackUp': (0.09, 0.15), 'FrontUp': (0.07, 0.12), 'Blade': (0.07, 0.13)}.get(n[:-1], (0.06, 0.1))
    keep = 1 - step(near, end, far); spare += W[:, col[n]] * (1 - keep); W[:, col[n]] *= keep
spine = [('Hips', -0.2), ('Loin', -0.06), ('Chest', 0.06), ('Ribs', 0.18)]
for i, (n, _) in enumerate(spine): W[:, col[n]] += spare * np.interp(co[:, 0], [x_ for _, x_ in spine], np.eye(4)[i])
ed = np.array([e.vertices for e in skin.data.edges]); count = np.bincount(ed.ravel(), minlength=len(co))[:, None]
for _ in range(12):
    near = np.zeros_like(W); np.add.at(near, ed[:, 0], W[ed[:, 1]]); np.add.at(near, ed[:, 1], W[ed[:, 0]])
    W = np.where(fixed[:, None], W, 0.5 * W + 0.5 * near / count)
for i, n in enumerate(names):
    grp = skin.vertex_groups[n]
    for v in np.nonzero(W[:, i] > 1e-4)[0]: grp.add([int(v)], float(W[v, i]), 'REPLACE')
    grp.remove([int(v) for v in np.nonzero(W[:, i] <= 1e-4)[0]])
cat = join([skin, face], 'Cat_Mesh')
bpy.context.view_layer.objects.active = cat
bpy.ops.object.vertex_group_limit_total(group_select_mode='ALL', limit=4); bpy.ops.object.vertex_group_normalize_all(lock_active=False)
loose = sum(1 for v in cat.data.vertices if not v.groups)
print('CAT tris', sum(len(q.vertices) - 2 for q in cat.data.polygons), 'unweighted', loose, 'bones', len(arm.data.bones), 'crumbs', len(islands) - 1)
assert loose == 0

def stub(z_): return z_ if z_ < 0.07 else 0.07 + (z_ - 0.07) * LEGS if z_ < 0.3 else z_ - 0.23 * (1 - LEGS)
for v in cat.data.vertices: v.co.z = stub(v.co.z)
bpy.ops.object.select_all(action='DESELECT'); arm.select_set(True); bpy.context.view_layer.objects.active = arm; bpy.ops.object.mode_set(mode='EDIT')
for b in arm.data.edit_bones: b.use_connect = False
for b in arm.data.edit_bones: b.head.z, b.tail.z = stub(b.head.z), stub(b.tail.z)
bpy.ops.object.mode_set(mode='OBJECT')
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
