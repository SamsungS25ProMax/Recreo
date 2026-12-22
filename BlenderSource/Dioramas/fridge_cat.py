"""The fat orange cat on the kopitiam's drinks fridge (22 Dec 2026, third version, painted like the stray cat of D116).
    blender -b --factory-startup --python-exit-code 1 -P fridge_cat.py [-- sheet.png]
Writes FridgeCat.blend here and TX_FridgeCat.png; optimise_dioramas.py then puts him in the menu town.
One smooth skin made from overlapping balls (voxel remesh) with a painted fur picture. He lies along x on z = 0 (the
fridge's top, x +-0.335, y +-0.315), looks towards -y, and lets a paw and his tail hang."""
import math
import os
import sys

import bpy
import bmesh
import numpy as np
from mathutils import Matrix, Vector

HERE = os.path.dirname(os.path.abspath(__file__))
PICTURE = os.path.normpath(os.path.join(HERE, '..', '..', 'Assets', '_Project', 'Art', 'Textures', 'Town', 'TX_FridgeCat.png'))
TEX, TRIS, EDGE = 2048, 9000, 0.03                                  # EDGE: a free strip of the picture, for plain colours
bpy.ops.wm.read_factory_settings(use_empty=True)
sc = bpy.context.scene
rad = math.radians


def ball(r, loc, s=(1, 1, 1), rot=(0, 0, 0), n=24):
    bpy.ops.mesh.primitive_uv_sphere_add(segments=n, ring_count=n // 2, radius=r, location=loc, rotation=rot)
    o = bpy.context.object
    o.scale = s
    bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
    return o


def curve(pts, rs, per=10):
    """Points and radii along a smooth line through pts."""
    pts, out = [Vector(p) for p in pts], []
    for i in range(len(pts) - 1):
        a, b, c, d = pts[max(i - 1, 0)], pts[i], pts[i + 1], pts[min(i + 2, len(pts) - 1)]
        for k in range(per + (i == len(pts) - 2)):
            t = k / per
            q = 0.5 * ((2 * b) + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t * t + (3 * b - a - 3 * c + d) * t ** 3)
            out.append((q, rs[i] + (rs[i + 1] - rs[i]) * t))
    return out


def join(objs, name):
    bpy.ops.object.select_all(action='DESELECT')
    for o in objs:
        o.select_set(True)
    bpy.context.view_layer.objects.active = objs[0]
    bpy.ops.object.join()
    o = bpy.context.object
    o.name = o.data.name = name
    return o


def apply(o, kind, **kw):
    bpy.context.view_layer.objects.active = o
    m = o.modifiers.new('m', kind)
    for k, v in kw.items():
        setattr(m, k, v)
    bpy.ops.object.modifier_apply(modifier=m.name)


# ---------------------------------------------------------------- the skin
# head space: -y his face, x sideways, z up. He faces the street, a little turned and tilted, chin down
HM = Matrix.Translation((-0.125, -0.215, 0.2)) @ Matrix.Rotation(rad(7), 4, 'Z') @ Matrix.Rotation(rad(7), 4, 'X') @ Matrix.Rotation(rad(-3), 4, 'Y')
HR = HM.to_euler()
h = lambda x, y, z: HM @ Vector((x, y, z))
hb = lambda r, loc, s=(1, 1, 1), n=24: ball(r, h(*loc), s, HR, n)
EAR = lambda s: Matrix.Translation((s * 0.104, 0.0, 0.122)) @ Matrix.Rotation(s * 0.5, 4, 'Y') @ Matrix.Rotation(rad(s * 18), 4, 'Z') @ Matrix.Rotation(-0.06, 4, 'X')
PAW = curve([(0.04, -0.12, 0.13), (0.075, -0.27, 0.085), (0.085, -0.365, 0.01), (0.085, -0.385, -0.085)], [0.085, 0.068, 0.058, 0.052])   # hanging
REST = curve([(-0.27, -0.08, 0.12), (-0.285, -0.22, 0.065), (-0.265, -0.315, 0.05)], [0.085, 0.064, 0.055])
BACK = curve([(0.27, -0.12, 0.075), (0.235, -0.24, 0.05), (0.17, -0.28, 0.045)], [0.085, 0.056, 0.05])
TAIL = curve([(0.27, 0.1, 0.1), (0.385, 0.0, 0.07), (0.425, -0.15, 0.03), (0.415, -0.235, -0.12), (0.42, -0.25, -0.28), (0.475, -0.26, -0.385), (0.56, -0.265, -0.365)],
             [0.075, 0.066, 0.062, 0.062, 0.064, 0.06, 0.034])
HAUNCH = Vector((0.185, -0.03, 0.15))
p = [ball(0.2, (0.02, 0.05, 0.165), (1.5, 1.15, 0.92), n=32), ball(0.2, (0.03, 0.02, 0.1), (1.62, 1.35, 0.5), n=32),   # a loaf that has given up
     ball(0.16, HAUNCH, (1.0, 1.05, 1.03), n=32), ball(0.15, (-0.13, -0.02, 0.19), (1.15, 1.1, 1.0), n=28)]
for line in (PAW, REST, BACK, TAIL):
    p += [ball(r, q, n=16) for q, r in line]
TOES = []
for at, right, out, up in (((0.085, -0.392, -0.128), (1, 0, 0), (0, -0.25, -1), (0, -1, 0)), ((-0.262, -0.33, 0.04), (1, 0, 0), (0.05, -1, 0), (0, 0, 1)),
                           ((0.135, -0.29, 0.038), (0, -1, 0), (-1, 0, 0), (0, 0, 1))):
    at, right, out, up = Vector(at), Vector(right), Vector(out).normalized(), Vector(up)
    p.append(ball(0.056, at, n=20))
    for t in (-1.5, -0.5, 0.5, 1.5):
        c = at + right * t * 0.0235 + out * (0.036 - abs(t) * 0.006)
        p.append(ball(0.0235, c, n=16))
    TOES.append((at, right, out, up))
# head: a wide skull sunk into the neck, heavy cheeks, a short muzzle, a brow that hangs over the eyes
p += [hb(0.15, (0, 0.02, 0.012), (1.12, 0.98, 0.86), 32), hb(0.1, (0, -0.062, 0.0), (1.2, 0.85, 0.9)), hb(0.045, (0, -0.118, -0.026), (0.95, 0.9, 0.95)),
      hb(0.05, (0, -0.095, -0.083), (1.15, 0.85, 0.62)), ball(0.13, (-0.11, -0.08, 0.14), (1.2, 1, 0.95))]
for s in (-1, 1):
    p += [hb(0.084, (s * 0.092, -0.045, -0.052), (1.08, 0.95, 0.86)), hb(0.043, (s * 0.034, -0.128, -0.05), (1.12, 0.82, 0.82))]
    p += [hb(0.022, (s * (0.022 + 0.022 * k), -0.121 + 0.011 * k, 0.034 + 0.0075 * k), (1.3, 0.8, 0.7), 16) for k in range(4)]                # brow
    p.append(ball(0.05, HM @ EAR(s) @ Vector((0, 0.004, -0.055)), (1.1, 0.7, 0.7), HR))
    bpy.ops.mesh.primitive_cone_add(vertices=28, radius1=0.068, radius2=0.012, depth=0.135)
    o = bpy.context.object
    o.data.transform(HM @ EAR(s) @ Matrix.Diagonal((1, 0.48, 1, 1)))
    p.append(o)
p += [ball(0.1, (-0.1, -0.2, 0.075), (1.5, 0.95, 0.75)), ball(0.06, (0.0, -0.24, 0.045), (1.4, 0.9, 0.75))]                          # chest, on the edge
skin = join(p, 'Cat_Fridge')
apply(skin, 'REMESH', mode='VOXEL', voxel_size=0.0055)
apply(skin, 'SMOOTH', factor=0.5, iterations=7)
for s in (-1, 1):                                                          # hollow the ears
    bpy.ops.mesh.primitive_cone_add(vertices=24, radius1=0.047, radius2=0.008, depth=0.105)
    c = bpy.context.object
    c.data.transform(HM @ EAR(s) @ Matrix.Translation((0, -0.032, 0.002)) @ Matrix.Diagonal((1, 0.75, 1, 1)))
    m = skin.modifiers.new('ear', 'BOOLEAN')
    m.object, m.operation, m.solver = c, 'DIFFERENCE', 'EXACT'
    bpy.context.view_layer.objects.active = skin
    bpy.ops.object.modifier_apply(modifier='ear')
    bpy.data.objects.remove(c, do_unlink=True)
apply(skin, 'SMOOTH', factor=0.4, iterations=2)
for v in skin.data.vertices:                                                 # he lies flat on the fridge
    if abs(v.co.x) < 0.34 and v.co.y > -0.318 and v.co.z < 0.004:
        v.co.z = 0.0
apply(skin, 'DECIMATE', ratio=min(1.0, TRIS / (2 * len(skin.data.polygons))))
bm = bmesh.new()
bm.from_mesh(skin.data)
bmesh.ops.dissolve_degenerate(bm, dist=1e-5, edges=bm.edges)
seen, islands = set(), []
for v in bm.verts:                                                          # crumbs left by the remesh
    if v not in seen:
        stack, isl = [v], []
        seen.add(v)
        while stack:
            a = stack.pop()
            isl.append(a)
            for e in a.link_edges:
                b = e.other_vert(a)
                if b not in seen:
                    seen.add(b)
                    stack.append(b)
        islands.append(isl)
islands.sort(key=len)
bmesh.ops.delete(bm, geom=[v for isl in islands[:-1] for v in isl], context='VERTS')
bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
bm.to_mesh(skin.data)
bm.free()
bpy.context.view_layer.objects.active = skin
bpy.ops.object.select_all(action='DESELECT')
skin.select_set(True)
bpy.ops.object.shade_smooth()
bpy.ops.object.mode_set(mode='EDIT')
bpy.ops.mesh.select_all(action='SELECT')
bpy.ops.uv.smart_project(angle_limit=rad(40), island_margin=0.005)
bpy.ops.object.mode_set(mode='OBJECT')
uv = skin.data.uv_layers[0]
uv.name = 'UVMap'
for d in uv.data:
    d.uv = d.uv * (1 - EDGE) + Vector((EDGE, EDGE))

# ---------------------------------------------------------------- the painted fur: where each texel lies on him, then colours
rgb = lambda c: np.array([int(c[i:i + 2], 16) / 255 for i in (1, 3, 5)])
fur = bpy.data.materials.new('DIO_CatFur')
fur.use_nodes = True
nt = fur.node_tree
skin.data.materials.clear()
skin.data.materials.append(fur)
sc.render.engine = 'CYCLES'
sc.cycles.device = 'CPU'


def bakemap(kind, samples=1):
    sc.cycles.samples = samples
    im = bpy.data.images.new(kind, TEX, TEX, alpha=False, float_buffer=True)
    im.colorspace_settings.name = 'Non-Color'
    n = nt.nodes.new('ShaderNodeTexImage')
    n.image = im
    nt.nodes.active = n
    bpy.ops.object.bake(type=kind, margin=8, **(dict(normal_space='OBJECT') if kind == 'NORMAL' else {}))
    a = np.empty(TEX * TEX * 4, np.float32)
    im.pixels.foreach_get(a)
    nt.nodes.remove(n)
    return a.reshape(-1, 4)[:, :3].astype(np.float64)


ALL = bakemap('POSITION')
stray = []                                                                  # faces whose spot in the picture shows another part
for f in skin.data.polygons:
    c = sum((uv.data[i].uv for i in f.loop_indices), Vector((0, 0))) / len(f.loop_indices)
    got = ALL[int(c.y * TEX) * TEX + int(c.x * TEX)]
    if (Vector(got) - f.center).length > 0.02:
        stray.append((round(f.area * 1e4, 2), tuple(round(k, 2) for k in f.center)))
assert sum(k[0] for k in stray) < 2, stray[:9]                                # cm2: too small to see
on = np.abs(ALL).sum(1) > 1e-9                                               # only the texels that lie on him
P, N, AO = ALL[on], (bakemap('NORMAL') * 2 - 1)[on], bakemap('AO', 24)[on][:, 0]
rng = np.random.default_rng(4)
grid = rng.random((64, 64, 64))


def noise(q):
    i = np.floor(q).astype(int)
    f = q - i
    f = f * f * (3 - 2 * f)
    r = 0
    for a in (0, 1):
        for b in (0, 1):
            for c in (0, 1):
                w = (f[:, 0] if a else 1 - f[:, 0]) * (f[:, 1] if b else 1 - f[:, 1]) * (f[:, 2] if c else 1 - f[:, 2])
                r = r + w * grid[(i[:, 0] + a) % 64, (i[:, 1] + b) % 64, (i[:, 2] + c) % 64]
    return r


def step(a, b, v):
    t = np.clip((v - a) / (b - a), 0, 1)
    return t * t * (3 - 2 * t)


def along(line):
    """How far down a limb each texel lies (in metres), and how close to it (1 = on its surface)."""
    q, r = np.array([c for c, _ in line]), np.array([k for _, k in line])
    s = np.r_[0, np.cumsum(np.linalg.norm(np.diff(q, axis=0), axis=1))]
    best, at = np.full(len(P), 9.0), np.zeros(len(P))
    for i in range(len(q) - 1):
        d = q[i + 1] - q[i]
        t = np.clip((P - q[i]) @ d / (d @ d), 0, 1)
        near = np.linalg.norm(P - q[i] - t[:, None] * d, axis=1) / (r[i] + t * (r[i + 1] - r[i]))
        hit = near < best
        best[hit], at[hit] = near[hit], (s[i] + t * (s[i + 1] - s[i]))[hit]
    return at, best, s[-1]


x, y, z = P.T
inv = np.array(HM.inverted())
Q = P @ inv[:3, :3].T + inv[:3, 3]
hx, hy, hz = Q.T
ax = np.abs(hx)
NH = N @ np.array(HM.to_3x3())
head = step(0.2, 0.18, np.linalg.norm(Q * [0.92, 1.05, 1.1], axis=1)) * step(0.075, 0.045, hy)
ears = [((Q @ np.array(EAR(s).inverted())[:3, :3].T + np.array(EAR(s).inverted())[:3, 3]), NH @ np.array(EAR(s).inverted())[:3, :3].T) for s in (-1, 1)]
earness = np.zeros(len(P))
for e, _ in ears:
    earness = np.maximum(earness, step(-0.06, -0.045, e[:, 2]) * step(0.09, 0.075, np.linalg.norm(e * [1, 1, 0.7], axis=1)))
head = np.maximum(head, earness)
ta, tn, tl = along(TAIL)
pa, pn, pl = along(PAW)
ra, rn, rl = along(REST)
ba, bn, bl = along(BACK)
tail = step(1.22, 1.08, tn) * step(0.1, 0.14, ta) * (1 - head)
paw = np.maximum(step(1.25, 1.1, pn) * step(0.1, 0.16, pa), step(0.2, 0.17, np.linalg.norm(P - np.array([0.085, -0.4, -0.1]), axis=1)) * step(-0.02, -0.04, z)) * (1 - head)
rest = step(1.25, 1.1, rn) * step(0.1, 0.15, ra) * (1 - head)
hind = step(1.25, 1.1, bn) * step(0.05, 0.1, ba) * (1 - head)
torso = (1 - head) * (1 - tail) * (1 - paw) * (1 - rest) * (1 - hind)
w1, w2 = noise(P * 9 + 5) - 0.5, noise(P * 26 + 7) - 0.5
strand = noise(P * [80, 210, 210]) * 0.6 + noise(P * [150, 330, 330] + 3) * 0.4       # hair lies along the body
strand = np.where(paw + rest + hind + tail > 0.5, noise(P * [210, 130, 70]) * 0.6 + noise(P * [330, 200, 120]) * 0.4, strand)
rays = np.c_[np.arctan2(hz + 0.03, hx) * 26, np.hypot(hx, hz) * 60, hy * 60]              # on the face it grows outwards from the nose
strand = np.where(head > 0.5, noise(rays) * 0.55 + noise(rays * 2.1 + 9) * 0.45, strand)
base, dark, pale, cream, ink = rgb('#ec9a47'), rgb('#b3541f'), rgb('#f7bf78'), rgb('#fff4e0'), rgb('#2c1a16')
C = np.repeat(base[None], len(P), 0)


def mix(colour, a):
    global C
    C = C + (np.asarray(colour) - C) * np.clip(a, 0, 1)[:, None]


edge = (strand - 0.5) * 0.9 + w2 * 0.5
mix(rgb('#dd8637'), step(0.24, 0.36, z) * torso * 0.7)                                       # richer along the back
mix(pale, step(0.17, 0.05, z + w1 * 0.05) * torso * 0.9)
mix(cream, step(0.075, 0.03, z + edge * 0.02) * step(-0.12, -0.18, y) * torso)                  # belly on the edge
# tabby bands: across the back, bent round the haunch
over = np.arctan2(np.abs(y - 0.03), np.maximum(z - 0.06, 1e-3))                              # 0 on the spine, 1.5 at the sides
band = np.sin(x * 62 + w1 * 5 - over * 1.6 * np.sign(x) + 0.4) - 0.1 + edge
mix(dark, step(0.2, 0.65, band - step(1.0, 1.5, over + w1 * 0.4) * 0.8) * torso * step(0.06, 0.12, z + w1 * 0.08) * 0.95)
for a, m, length, sock in ((pa, paw, pl, 0.075), (ra, rest, rl, 0.06), (ba, hind, bl, 0.05)):
    mix(dark, step(0.3, 0.75, np.sin(a * 92 + 0.6 + w1 * 3) + edge) * m * step(length - sock - 0.01, length - sock - 0.035, a) * 0.9)
    mix(cream, m * step(length - sock - 0.012, length - sock + 0.012, a + edge * 0.035))
for (at, right, out, up), m in zip(TOES, (paw, rest, hind)):                                  # paws: cream, lines between the toes
    d = P - np.array(at)
    near = step(0.085, 0.07, np.linalg.norm(d, axis=1)) * (1 - head)
    mix(cream, near)
    u, o, k = d @ np.array(right), d @ np.array(out), d @ np.array(up)
    for t in (-1, 0, 1):
        mix(rgb('#a5694a'), near * step(0.0035, 0.0012, np.abs(u - t * 0.0235)) * step(0.024, 0.034, o) * step(-0.02, 0.0, k) * 0.9)
mix(dark, step(0.05, 0.5, np.sin(ta * 56 + w1 * 3) + edge) * tail)
mix(dark, tail * step(tl - 0.085, tl - 0.06, ta + edge * 0.02))
mix(cream, step(-0.2, -0.24, y + edge * 0.02) * step(0.11, 0.09, z) * torso)                       # bib
# ---- the face
mix(pale, head * step(0.075, 0.045, np.hypot(ax - 0.066, hz - 0.012) + edge * 0.008) * (hy < 0))
mix(cream, head * step(1.12, 0.92, np.hypot(hx / 0.1, (hz + 0.082) / 0.058) + edge * 0.12) * step(-0.03, -0.06, hy))
brow = head * step(0.05, 0.062, hz) * step(0.07, 0.04, hy) * (1 - earness)
for c0, wd, lean in ((0.0, 0.0105, 0), (0.028, 0.0095, 0.35), (0.057, 0.009, 0.55)):              # the tabby's M
    mix(dark, brow * step(wd, wd * 0.5, np.abs(ax - c0 - (hz - 0.05) * lean) + edge * 0.0045))
for z0, sl, x0 in ((-0.012, 0.35, 0.115), (-0.052, 0.05, 0.11), (-0.088, -0.2, 0.1)):              # cheek stripes
    mix(dark, head * step(0.0085, 0.0045, np.abs(hz - z0 - (ax - 0.12) * sl) + edge * 0.004) * step(x0, x0 + 0.015, ax) * (1 - earness))
for (e, ne) in ears:
    here = step(0.09, 0.075, np.linalg.norm(e * [1, 1, 0.7], axis=1)) * step(-0.046, -0.036, e[:, 2])
    mix(dark, here * step(0.0, 0.03, e[:, 2] + edge * 0.015) * 0.9)
    inside = here * step(-0.004, -0.009, e[:, 1]) * step(1.0, 0.8, np.abs(e[:, 0]) / np.maximum(0.05 * (0.056 - e[:, 2]) / 0.105, 1e-3)) * step(0.15, 0.4, -ne[:, 1])
    mix(rgb('#e3938c'), inside)
    mix(rgb('#b9625c'), inside * step(0.02, -0.02, e[:, 2]) * step(0.022, 0.0, np.abs(e[:, 0])) * 0.7)
    mix(cream, inside * step(0.35, 0.6, noise(np.c_[e[:, 0] * 260, e[:, 2] * 25, e[:, 0] * 0]) - (e[:, 2] + 0.045) * 9))        # hair in the ear
front = head * (hy < -0.05)
C = C * (0.84 + 0.32 * strand)[:, None]                                                    # single hairs, before the eyes so those stay clean
for s in (-1, 1):                                                                     # eyes: narrowed under a slanted lid
    u, v = (hx - s * 0.062) * s, hz - 0.006                                            # u: away from the nose
    mine = front * (hx * s > 0.004)
    disc = lambda cu, cv, a, b, soft=0.07: step(1 + soft, 1 - soft, np.hypot((u - cu) / a, (v - cv) / b))
    lid = 0.0075 + 0.30 * u - 3.5 * u * u
    low = -0.0245 + 0.05 * u + 9 * u * u
    open_ = step(0.0012, -0.0012, v - lid) * step(-0.0012, 0.0012, v - low)
    mix(rgb('#d27c33'), mine * disc(0, 0.004, 0.047, 0.036, 0.12) * step(-0.002, 0.002, v - lid))              # the heavy lid
    mix(rgb('#8f3f1c'), mine * step(0.0032, 0.0012, np.abs(v - lid - 0.0165 + 5 * u * u)) * step(0.046, 0.036, np.abs(u)))  # its crease
    mix(ink, mine * disc(0, -0.004, 0.0455, 0.034) * step(0.0068, 0.004, v - lid) * step(-0.0055, -0.003, v - low))
    mix(rgb('#8f9a2e'), mine * open_ * disc(0, -0.004, 0.0405, 0.031))
    mix(rgb('#c9c64a'), mine * open_ * disc(0, -0.006, 0.034, 0.026, 0.2))
    mix(rgb('#eee07a'), mine * open_ * disc(0, -0.018, 0.026, 0.011, 0.5) * 0.8)
    mix(ink, mine * open_ * disc(-0.003, -0.002, 0.0155, 0.022))
    mix(rgb('#6f5a22'), mine * open_ * step(0.009, 0.0, lid - v) * 0.55)                         # the lid's shadow on the eye
    mix(rgb('#ffffff'), mine * open_ * disc(0.0035 if s > 0 else -0.0095, 0.0005, 0.0052, 0.0052, 0.15))
mix(rgb('#7a3a24'), front * step(0.0028, 0.0012, ax) * step(-0.046, -0.05, hz) * step(-0.07, -0.066, hz))      # lip
frown = np.abs(hz + 0.066 + 15 * ax ** 2 - 90 * ax ** 3)
mix(rgb('#7a3a24'), front * step(0.0038, 0.0018, frown) * step(0.06, 0.054, ax))
mix(rgb('#d9b79a'), front * step(0.012, 0.002, -(hz + 0.066 + 15 * ax ** 2 - 90 * ax ** 3)) * (hz < -0.067 - 11 * ax ** 2) * step(0.055, 0.04, ax) * 0.55)    # shade under it
for a, b in ((0.034, -0.044), (0.05, -0.048), (0.042, -0.058), (0.058, -0.06)):
    mix(rgb('#a8663a'), front * step(0.0032, 0.0016, np.hypot(ax - a, hz - b)))
C = np.clip(C * (0.62 + 0.38 * np.clip(AO * 1.15, 0, 1))[:, None] * [1, 0.985, 0.985], 0, 1)         # soft shade in the folds
full = np.repeat(base[None], TEX * TEX, 0)
full[on] = C
full = full.reshape(TEX, TEX, 3)
strip = int(TEX * EDGE * 0.8)
SWATCH = {'#d9747c': 0, '#fffaf0': 1}
for c, k in SWATCH.items():
    full[:strip, k * TEX // 2:(k + 1) * TEX // 2] = rgb(c)
img = bpy.data.images.new('TX_FridgeCat', TEX, TEX, alpha=False)
px = np.ones((TEX * TEX, 4), np.float32)
px[:, :3] = full.reshape(-1, 3)
img.pixels.foreach_set(px.ravel())
img.filepath_raw, img.file_format = PICTURE, 'PNG'
img.save()
tn = nt.nodes.new('ShaderNodeTexImage')
tn.image = img
bs = next(n for n in nt.nodes if n.type == 'BSDF_PRINCIPLED')
bs.inputs['Roughness'].default_value = 0.9
nt.links.new(tn.outputs['Color'], bs.inputs['Base Color'])


# ---------------------------------------------------------------- nose and whiskers, in plain colours from the free strip
def plain(o, colour):
    me = o.data
    me.materials.clear()
    me.materials.append(fur)
    for l in list(me.uv_layers):
        me.uv_layers.remove(l)
    for d in me.uv_layers.new(name='UVMap').data:
        d.uv = ((SWATCH[colour] + 0.5) / 2, EDGE * 0.4)
    me.shade_smooth()
    return o


nose = hb(0.0165, (0, -0.158, -0.028), (1.25, 0.62, 0.8), 16)
nose_m = HM.inverted()
for v in nose.data.vertices:                                                  # a rounded triangle, wide at the top
    q = nose_m @ v.co
    q.x *= 1.0 + (q.z + 0.028) * 26
    v.co = HM @ q
extra = [plain(nose, '#d9747c')]
for s in (-1, 1):
    for z0, d in ((-0.043, 0.008), (-0.054, -0.022), (-0.063, -0.05)):
        t5 = (0, .25, .5, .75, 1)
        pts = [h(s * (0.046 + 0.15 * t), -0.158 + 0.075 * t * t, z0 + d * t - 0.018 * t * t) for t in t5]
        V = [q + Vector((0, 0, k * 0.0021 * (1.02 - t))) for q, t in zip(pts, t5) for k in (-1, 1)]
        me = bpy.data.meshes.new('whisker')
        me.from_pydata(V, [], [(2 * i, 2 * i + 2, 2 * i + 3, 2 * i + 1) if s > 0 else (2 * i, 2 * i + 1, 2 * i + 3, 2 * i + 2) for i in range(4)])
        o = bpy.data.objects.new('whisker', me)
        sc.collection.objects.link(o)
        extra.append(plain(o, '#fffaf0'))
cat = join([skin] + extra, 'Cat_Fridge')
white = cat.data.color_attributes.new('Col', 'BYTE_COLOR', 'CORNER')               # the town's shader: picture x this colour
white.data.foreach_set('color', np.ones(len(cat.data.loops) * 4, np.float32))
cat.data.color_attributes.active_color = white
print('CAT tris', sum(len(f.vertices) - 2 for f in cat.data.polygons), 'crumbs', len(islands) - 1, 'x', min(v.co.x for v in cat.data.vertices), 'z', min(v.co.z for v in cat.data.vertices))
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(HERE, 'FridgeCat.blend'))

if '--' in sys.argv:
    bpy.ops.mesh.primitive_cube_add(size=1, location=(0, 0, -0.602), scale=(0.67, 0.63, 1.2))
    crown = bpy.data.materials.new('Crown')
    bpy.context.object.data.materials.append(crown)
    sc.world = bpy.data.worlds.new('W')
    sc.world.use_nodes = True
    next(n for n in sc.world.node_tree.nodes if n.type == 'BACKGROUND').inputs[0].default_value = (0.62, 0.68, 0.74, 1)
    sun = bpy.data.objects.new('S', bpy.data.lights.new('S', 'SUN'))
    sun.data.energy, sun.data.angle, sun.rotation_euler = 2.6, 0.3, (0.75, 0.35, 0)
    sc.collection.objects.link(sun)
    sc.view_settings.view_transform = 'Standard'
    sc.render.resolution_x, sc.render.resolution_y, sc.cycles.samples = 800, 640, 12
    cam = bpy.data.objects.new('c', bpy.data.cameras.new('c'))
    sc.collection.objects.link(cam)
    sc.camera = cam
    for i, (turn, up, dist, at) in enumerate(((4, 8, 1.0, (-0.11, -0.25, 0.2)), (0, 14, 2.3, (0.08, -0.1, 0.02)), (-42, 18, 2.3, (0.08, -0.1, 0.02)), (42, 32, 2.3, (0.08, -0.1, 0.02)))):
        t, u = rad(turn), rad(up)
        d = Vector((math.sin(t) * math.cos(u), -math.cos(t) * math.cos(u), math.sin(u)))
        cam.location, cam.rotation_euler = Vector(at) + d * dist, d.to_track_quat('Z', 'Y').to_euler()
        sc.render.filepath = f'{sys.argv[-1][:-4]}_{i}.png'
        bpy.ops.render.render(write_still=True)
