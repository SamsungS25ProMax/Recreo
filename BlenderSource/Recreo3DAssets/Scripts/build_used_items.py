"""
D125 (23 Dec 2026): waste items that look used. Four pilots, Blender 5.2.5 LTS, background mode:
  blender -b --factory-startup --python-exit-code 1 -P build_used_items.py -- OUT_DIR [item ...]
Writes Item_<id>.fbx to OUT_DIR and used_items.blend beside this script's folder. Every surface is a regular grid,
closed (no open edges, for the ink outline) and under BUDGET triangles. Units are metres, front is -Y (the can: +X, as
in build_f4_pilot.py). Object and material names are the old models', so Unity keeps every reference.
"""
import math, os, sys
import bpy, bmesh
import numpy as np
from mathutils import Vector, Matrix, noise

BUDGET = {"disposable_diaper": 5000, "used_tissue": 3200, "toilet_roll_tube": 1400, "drink_can": 2400}
MM = 0.001


def gauss(x, c, w):
    return math.exp(-((x - c) / w) ** 2)


def lerp_table(t, table):
    for (t0, v0), (t1, v1) in zip(table, table[1:]):
        if t <= t1:
            k = (t - t0) / (t1 - t0)
            k = k * k * (3 - 2 * k)
            return v0 + (v1 - v0) * k
    return table[-1][1]


def mat(name):
    return bpy.data.materials.get(name) or bpy.data.materials.new(name)


def add(name, bm, mats, parent=None, sharp=None):
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    me = bpy.data.meshes.new(name)
    bm.to_mesh(me)
    bm.free()
    for p in me.polygons:
        p.use_smooth = True
    if sharp:
        me.set_sharp_from_angle(angle=math.radians(sharp))
    for m in mats:
        me.materials.append(mat(m))
    ob = bpy.data.objects.new(name, me)
    ob.parent = parent
    bpy.context.collection.objects.link(ob)
    return ob


def rings(bm, rows, uvs=None, closed=True, slot=0):
    """Quads between rows of points. uvs[r] = (list of len n+1 of (u, v)) or None. Returns the vertex rows."""
    layer = bm.loops.layers.uv.verify()
    vs = [[bm.verts.new(p) for p in row] for row in rows]
    n = len(vs[0])
    for r in range(len(vs) - 1):
        for i in range(n if closed else n - 1):
            j = (i + 1) % n
            f = bm.faces.new((vs[r][i], vs[r][j], vs[r + 1][j], vs[r + 1][i]))
            f.material_index = slot
            if uvs:
                for loop, uv in zip(f.loops, (uvs[r][i], uvs[r][i + 1], uvs[r + 1][i + 1], uvs[r + 1][i])):
                    loop[layer].uv = uv
    return vs


def cap(bm, row, point, uv=(0, 0), slot=0):
    layer = bm.loops.layers.uv.verify()
    c = bm.verts.new(point)
    for i in range(len(row)):
        f = bm.faces.new((row[i], row[(i + 1) % len(row)], c))
        f.material_index = slot
        for loop in f.loops:
            loop[layer].uv = uv


def slab(bm, top, bottom, uv_top, uv_side=None):
    """A closed thin sheet from two equal grids of points."""
    layer = bm.loops.layers.uv.verify()
    a = [[bm.verts.new(p) for p in row] for row in top]
    b = [[bm.verts.new(p) for p in row] for row in bottom]
    R, C = len(a), len(a[0])

    def quad(vs, uvs):
        f = bm.faces.new(vs)
        for loop, uv in zip(f.loops, uvs):
            loop[layer].uv = uv
    for r in range(R - 1):
        for c in range(C - 1):
            q = ((r, c), (r, c + 1), (r + 1, c + 1), (r + 1, c))
            uv = [uv_top(x / (R - 1), y / (C - 1)) for x, y in q]
            quad([a[x][y] for x, y in q], uv)
            quad([b[x][y] for x, y in reversed(q)], uv[::-1])
    edge = [(0, c) for c in range(C)] + [(r, C - 1) for r in range(1, R)] \
        + [(R - 1, c) for c in range(C - 2, -1, -1)] + [(r, 0) for r in range(R - 2, 0, -1)]
    for (r, c), (s, d) in zip(edge, edge[1:] + edge[:1]):
        uv = [uv_top(r / (R - 1), c / (C - 1)), uv_top(s / (R - 1), d / (C - 1))]
        quad((a[s][d], a[r][c], b[r][c], b[s][d]), (uv[1], uv[0], uv[0], uv[1]))


def root(item):
    e = bpy.data.objects.new("Item_" + item, None)
    bpy.context.collection.objects.link(e)
    return e


# ---------------------------------------------------------------- disposable diaper: full, balled up and taped shut
W = [(0, 22), (.10, 48), (.24, 60), (.42, 63), (.62, 67), (.82, 68), (1, 61)]
D = [(0, 15), (.10, 36), (.28, 48), (.48, 46), (.68, 37), (.86, 26), (1, 19)]
H = 92


def diaper_point(th, t):
    """th 0 is the front middle (-Y), positive to +X. mm."""
    w, d = lerp_table(t, W), lerp_table(t, D)
    s, c = math.sin(th), math.cos(th)
    x = w * math.copysign(abs(s) ** .86, s)
    y = -d * math.copysign(abs(c) ** .80, c)
    z = H * t
    side = abs(s) ** 6
    x *= 1 - .13 * side * gauss(t, .27, .13)                               # the leg openings, drawn in
    z += 5 * abs(s) ** 2 * t ** 2 - 4 * gauss(t, 1, .2) * max(0, c)        # the waist dips at the front
    for sgn in (-1, 1):                                                    # creases pulled towards the tapes
        for k, slope in ((0, .9), (1, .35), (2, -.35)):
            line = (th * sgn - .62) * slope + (t - .70 + .12 * k)
            fade = gauss(th * sgn, .55, .42) * gauss(t, .62 - .12 * k, .2)
            y += (2.6 if c > 0 else 0) * gauss(line, 0, .035) * fade
    y += 2.6 * math.sin(th * 4 + 1) * gauss(t, .97, .16)                   # a gathered waistband, squeezed out of shape
    z += (6.5 * math.sin(th * 2 + .7) + 3 * math.sin(th * 5)) * t ** 3 - 9 * gauss(th, .75, .5) * t ** 4
    q = Vector((x, y, z))
    out = Vector((s * .8, -c, 0)) * min(1, t * 6)                          # dents, then sharp creases, as from a fist
    q += out * 7 * noise.noise(q * .021 + Vector((3.1, 0, 7)))
    for f, deep, seat in ((.024, 5.0, 11), (.040, 3.0, 29)):
        q -= out * deep * gauss(noise.noise(q * f + Vector((seat, 0, 0))), 0, .075) * min(1, .45 + t)
    q.x += 10 * t * t - 4 * t                                              # it slumps to one side
    return q


def diaper_surface(th, t, lift):
    p = diaper_point(th, t)
    n = (diaper_point(th + .02, t) - p).cross(diaper_point(th, t + .01) - p).normalized()
    return p + n * lift


def build_diaper():
    par = root("disposable_diaper")
    N, ts = 60, [.0, .03, .07, .12, .17, .22, .27, .32, .37, .42, .47, .52, .57, .62, .67, .72, .77, .82, .87, .92, .96, 1.0]
    bm = bmesh.new()
    rows, uvs = [], []
    angle = [2 * math.pi * i / N for i in range(N)]                        # the seam is at the front's opposite
    for t in ts:
        rows.append([diaper_point(a - math.pi, t) * MM for a in angle])
        uvs.append([(i / N, .93 * t) for i in range(N + 1)])
    top = [diaper_point(a - math.pi, 1) for a in angle]
    mid = sum(top, Vector()) / N
    for k, dz, v in ((.95, 2.0, .945), (.88, 1.5, .96), (.80, -4, .97), (.60, -12, .975)):   # a padded rim, folded in
        rows.append([(mid + (p - mid) * k + Vector((0, 0, dz))) * MM for p in top])
        uvs.append([(i / N, v) for i in range(N + 1)])
    vs = rings(bm, rows, uvs)
    cap(bm, vs[0], sum(rows[0], Vector()) / N + Vector((0, 0, -.0015)), (.5, .02))
    cap(bm, vs[-1], (mid + Vector((0, 0, -13))) * MM, (.5, .975))

    for sgn in (-1, 1):                                                    # the leg cuffs: a gathered frill each side
        M, loop, uv = 36, [], []
        for ring_no in range(6):
            row = []
            for i in range(M):
                a = 2 * math.pi * i / M
                ruffle = 1 + .10 * math.sin(a * 9)
                th = sgn * (math.pi / 2 + .50 * math.cos(a))
                t = .275 + .165 * math.sin(a)
                out = [(0, -2), (.10, 3), (.22, 8 * ruffle), (.34, 8.5 * ruffle), (.26, 3), (.12, -3)][ring_no]
                g = 1 + out[0]
                p = diaper_surface(sgn * (math.pi / 2 + .50 * g * math.cos(a)), .275 + .165 * g * math.sin(a), out[1])
                row.append(p * MM)
            loop.append(row)
            uv.append([(i / M, [.975, .985, .955, .955, .985, .975][ring_no]) for i in range(M + 1)])
        rings(bm, loop + [loop[0]], uv + [uv[0]])
    bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=1e-6)

    for sgn in (-1, 1):                                                    # the wings, wrapped from the back to the front
        def at(r, c, lift, sgn=sgn):
            th = sgn * (1.75 - 1.12 * r)
            half = .125 - .035 * r - .03 * (r > .99)
            return diaper_surface(th, .765 + half * (2 * c - 1) - .02 * r, lift) * MM
        R, C = 9, 5
        grid = [(r / (R - 1), c / (C - 1)) for r in range(R) for c in range(C)]
        topg = [[at(r / (R - 1), c / (C - 1), 2.6 if 0 < c < C - 1 else 1.8) for c in range(C)] for r in range(R)]
        botg = [[at(r / (R - 1), c / (C - 1), -1) for c in range(C)] for r in range(R)]
        slab(bm, topg, botg, lambda a, b: (.5, .985))
    add("Diaper_Body", bm, ["Diaper_Print"], par)

    for sgn, name in ((-1, "Diaper_Tape_L"), (1, "Diaper_Tape_R")):
        bm = bmesh.new()
        R, C = 6, 4

        def at(r, c, lift, sgn=sgn):
            th = sgn * (.86 - .50 * r)
            half = .062 - .012 * (r in (0, 1))
            return diaper_surface(th, .748 + half * (2 * c - 1) - .03 * r, lift) * MM
        peel = lambda r: 11 * max(0, r / (R - 1) - .45) ** 1.5 / .41 if sgn > 0 else 0   # one tape is coming off
        slab(bm, [[at(r / (R - 1), c / (C - 1), 4.2 + peel(r)) for c in range(C)] for r in range(R)],
             [[at(r / (R - 1), c / (C - 1), (2.6 if peel(r) else .5) + peel(r)) for c in range(C)] for r in range(R)], lambda a, b: (a, b))
        add(name, bm, ["Diaper_Tape"], par, sharp=50)


# ---------------------------------------------------------------- used tissue: one soft sheet, scrunched in a closing hand
def scrunch(N, size, seed, hand, steps=260):
    """A sheet of N x N points (metres) folded by a shrinking hollow ball: its paper keeps its length and cannot pass
    through itself, and its corners are left sticking out. Repeatable for a seed."""
    rng = np.random.default_rng(seed)
    gx, gy = np.meshgrid(np.linspace(-.5, .5, N) * size, np.linspace(-.5, .5, N) * size)
    off = Vector((seed * 7.3, seed * 3.1, 0))
    gz = np.array([[.030 * noise.noise(Vector((x * 15, y * 15, 0)) + off) for x, y in zip(*r)] for r in zip(gx, gy)])
    p = np.stack([gx, gy, gz], -1).reshape(-1, 3)
    idx = np.arange(N * N).reshape(N, N)
    links = []
    for dr, dc, k in ((0, 1, 1.), (1, 0, 1.), (1, 1, .5), (1, -1, .5), (0, 2, .22), (2, 0, .22)):   # weave, shear, bend
        a = idx[:N - dr, max(0, -dc):N - max(0, dc)].ravel()
        b = idx[dr:, max(0, dc):N + min(0, dc)].ravel()
        links.append((a, b, np.full(len(a), np.hypot(dr, dc) * size / (N - 1)), np.full(len(a), k)))
    a, b, rest, k = (np.concatenate(x) for x in zip(*links))
    count = np.bincount(np.concatenate([a, b]), minlength=N * N)[:, None]
    corner = np.exp(-(((np.abs(gx) / size - .5) ** 2 + (np.abs(gy) / size - .5) ** 2) / .014)).ravel()
    corner *= np.where((gx * gy).ravel() > 0, 1, .55)
    gap = size / (N - 1) * .62
    ri, ci = np.divmod(np.arange(N * N), N)
    far = np.maximum(abs(ri[:, None] - ri), abs(ci[:, None] - ci)) > 1
    old = p.copy()
    for step in range(steps):
        t = min(1, step / (steps * .8))
        vel = (p - old) * .72
        old = p.copy()
        p = p + vel
        r = size * .72 + (hand - size * .72) * t
        for _ in range(9):
            q = p * [1, 1, 1.22]                                           # the hand is a little flat
            d = np.linalg.norm(q, axis=1)
            lim = r * (1 + .42 * corner)
            p *= np.where(d > lim, 1 - .5 * (1 - lim / np.maximum(d, 1e-9)), 1)[:, None]
            v = p[b] - p[a]
            n = np.linalg.norm(v, axis=1)
            c = (v * ((n - rest) / np.maximum(n, 1e-9) * k * .5)[:, None])
            move = np.zeros_like(p)
            np.add.at(move, a, c)
            np.add.at(move, b, -c)
            p += move / count * 2.6
        v = p[:, None] - p[None]
        n = np.linalg.norm(v, axis=2)
        hit = far & (n < gap)
        push = np.where(hit, (gap - n) / np.maximum(n, 1e-6) * .5, 0)[..., None] * v
        p += push.sum(1) / np.maximum(1, hit.sum(1))[:, None]
    return p


def build_tissue(seed=1, hand=.044):
    par = root("used_tissue")
    N = 27
    p = scrunch(N, .185, seed, hand)
    p[:, 2] -= p[:, 2].min()
    p[:, :2] -= p[:, :2].mean(0)
    p = p @ np.array(Matrix.Rotation(math.radians(-62), 3, "Z")).T           # its best side to the camera
    bm = bmesh.new()
    v = [[bm.verts.new(p[r * N + c]) for c in range(N)] for r in range(N)]
    for r in range(N - 1):
        for c in range(N - 1):
            bm.faces.new((v[r][c], v[r][c + 1], v[r + 1][c + 1], v[r + 1][c]))
    bm.normal_update()
    t = .0007
    a = [[x.co + x.normal * t for x in row] for row in v]
    b = [[x.co - x.normal * t for x in row] for row in v]
    bm.free()
    bm = bmesh.new()
    slab(bm, a, b, lambda x, y: (x, y))
    add("Tissue_Ball", bm, ["Tissue_Paper"], par, sharp=95)


# ---------------------------------------------------------------- toilet roll tube: squashed, open, a scrap still on it
def build_tube():
    par = root("toilet_roll_tube")
    N, L, R0, wall = 32, 98, 22.5, 1.5

    def tube(th, k, r):
        """th 0 is up, k 0..1 from the open front end to the back. mm, the axis along +Y."""
        s = .07 + .10 * gauss(k, .62, .3)
        x, z = r * (1 + s) * math.sin(th), r * (1 - s) * math.cos(th)
        z -= 4.5 * gauss(k, .66, .17) * gauss(th, .35, .55)                # a thumb dent
        end = 1.2 * math.sin(th * 3 + 1) + .7 * math.sin(th * 7)
        nick = 7 * gauss(th, -.75, .13)                                    # a small tear in the front rim
        y = k * L + (end + nick) * (1 - k) ** 6 - .8 * math.sin(th * 4) * k ** 6
        return Vector((x, y - L / 2, z))
    ang = [2 * math.pi * i / N - math.pi for i in range(N)]
    ks = [0, .10, .22, .34, .46, .56, .66, .76, .88, 1]
    bm = bmesh.new()
    rows = [[tube(a, k, R0) * MM for a in ang] for k in ks]
    uvs = [[(i / N, .30 + .70 * k) for i in range(N + 1)] for k in ks]
    outer = rings(bm, rows, uvs)
    few = [0, .34, .56, .76, 1]
    inner = rings(bm, [[tube(a, k, R0 - wall) * MM for a in ang] for k in few],
                  [[(i / N, .5) for i in range(N + 1)] for k in few], slot=1)
    layer = bm.loops.layers.uv.verify()
    for o, n in ((outer[0], inner[0]), (outer[-1], inner[-1])):
        for i in range(N):
            f = bm.faces.new((o[i], o[(i + 1) % N], n[(i + 1) % N], n[i]))
            for loop in f.loops:
                loop[layer].uv = (.5, .27)                                 # the board's pale cut edge
    # The last scrap of paper: glued on near the back, over the top, then peeling off with a curl.
    def scrap(u, w, lift):
        k = .60 + .30 * w + .025 * math.sin(u * 9 + w * 5) * (u > .1)
        if u < .55:
            th = -.9 + u / .55 * 1.6
            p, q = tube(th, k, R0 + .7), tube(th, k, R0 + 5)
            return p + (q - p).normalized() * lift
        v = (u - .55) / .45
        p, q = tube(.70, k, R0 + .7), tube(.70, k, R0 + 5)
        n = (q - p).normalized()
        along = Vector((n.z, 0, -n.x))
        turn = 1.9 * v                                                     # curls outwards
        r = 15
        pos = p + along * (r * math.sin(turn)) + n * (r * (1 - math.cos(turn)))
        nn = n * math.cos(turn) - along * math.sin(turn)
        pos.y += 2.0 * math.sin(v * 5) + (2.5 * math.sin(w * 11) if v > .95 else 0)
        return pos + nn * lift
    U, V = 14, 4
    slab(bm, [[scrap(u / (U - 1), w / (V - 1), 1.1) * MM for w in range(V)] for u in range(U)],
         [[scrap(u / (U - 1), w / (V - 1), -.2) * MM for w in range(V)] for u in range(U)],
         lambda a, b: (.05 + .9 * a, .04 + .16 * b))
    turn = Matrix.Rotation(math.radians(24), 4, "Z")                       # the open end turned to the camera
    bmesh.ops.transform(bm, matrix=turn, verts=bm.verts)
    lo = min(v.co.z for v in bm.verts)
    bmesh.ops.translate(bm, vec=(0, 0, -lo), verts=bm.verts)
    add("ToiletRoll_Tube", bm, ["ToiletRoll_Outer", "ToiletRoll_Inner"], par)


# ---------------------------------------------------------------- drink can: empty, squeezed in the middle
def build_can():
    N = 32
    body = [.012 + .091 * k for k in (0, .07, .15, .24, .33, .41, .47, .53, .60, .68, .77, .86, .94, 1)]
    prof = [(.003, .020), (.0, .0255), (.002, .0275), (.009, .0326)] + [(z, .0330) for z in body] \
        + [(.109, .0308), (.114, .0274), (.1175, .0282), (.1185, .0272), (.1175, .0258), (.1132, .0246)]
    FRONT = -.52                                                           # u .5, as the old can: the name faces out

    turn = Matrix.Rotation(math.radians(-18), 4, "Z")                      # the dent on the outline, the name still read

    def tent(x, c, w):
        return max(0, 1 - abs(x - c) / w)

    def crush(p):
        """The straight can's point to the squeezed can's."""
        r = math.hypot(p.x, p.y)
        a = math.atan2(p.y, p.x) if r > 1e-9 else 0
        z = p.z

        def near(c, w):
            d = math.atan2(math.sin(a - c), math.cos(a - c))
            return math.exp(-(d / w) ** 2)
        wall = min(1, max(0, (z - .008) / .02)) * min(1, max(0, (.110 - z) / .02)) * min(1, r / .030)
        dent = .0205 * tent(z, .062, .036) * near(FRONT - 1.30, .55)       # a thumb on one side
        dent += .0165 * tent(z, .050, .030) * near(FRONT + 1.70, .55)      # fingers on the other
        dent += .0050 * tent(z, .080, .018) * near(FRONT - .75, .30) + .0050 * tent(z, .040, .016) * near(FRONT - .80, .30)
        bulge = .0045 * tent(z, .058, .034) * (near(FRONT - .10, .32) + near(FRONT + 2.6, .4))
        k = max(.1, (r - (dent - bulge) * wall) / r) if r > 1e-9 else 1
        q = Vector((p.x * k, p.y * k, z))
        up = min(1, max(0, (z - .044) / .030))                             # the top half leans over and sinks
        q.z -= .014 * up
        piv = Vector((0, 0, .046))
        lean = Matrix.Rotation(math.radians(-13 * up), 4, Vector((math.cos(FRONT), math.sin(FRONT), 0)))
        return turn @ (piv + lean @ (q - piv))

    bm = bmesh.new()
    rows, uvs = [], []
    for z, r in prof:
        rows.append([crush(Vector((r * math.cos(b), r * math.sin(b), z)))
                     for b in (math.pi * (2 * i / N - 1) + FRONT for i in range(N))])
        v = min(1, max(0, (z - .012) / .091))
        uvs.append([(i / N, v) for i in range(N + 1)])
    vs = rings(bm, rows, uvs)
    bm.faces.ensure_lookup_table()
    for r in range(4, 4 + len(body) - 1):
        for i in range(N):
            bm.faces[r * N + i].material_index = 1
    cap(bm, vs[0], crush(Vector((0, 0, .003))))
    cap(bm, vs[-1], crush(Vector((0, 0, .1132))))
    add("DrinkCan_Body", bm, ["DrinkCan_Aluminium", "DrinkCan_Paint"], sharp=70)

    def lid(name, m, shape, z0, z1, sharp=40):
        """A flat plate on the lid from a loop of (x, y), or a ring from two loops; along and across the front."""
        bm = bmesh.new()
        ax = Vector((math.cos(FRONT), math.sin(FRONT), 0))
        ay = Vector((-ax.y, ax.x, 0))

        def put(q, z):
            return crush(ax * q[0] + ay * q[1] + Vector((0, 0, z)))
        out, hole = shape
        n = len(out)
        if hole:
            rows = [[put(q, z) for q in ring] for ring, z in ((out, z0), (out, z1), (hole, z1), (hole, z0), (out, z0))]
            rings(bm, rows)
            bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=1e-7)
        else:
            vs = rings(bm, [[put(q, z) for q in out] for z in (z0, z1)])
            mid = (sum(q[0] for q in out) / n, sum(q[1] for q in out) / n)
            cap(bm, vs[0], put(mid, z0))
            cap(bm, vs[1], put(mid, z1))
        add(name, bm, [m], sharp=sharp)

    def oval(cx, rx, ry, n, egg=0):
        return [(cx + rx * math.cos(t), ry * math.sin(t) * (1 + egg * math.cos(t)))
                for t in (2 * math.pi * i / n for i in range(n))]
    lid("DrinkCan_Mouth", "DrinkCan_Aluminium_Dark", (oval(.0128, .0092, .0078, 18, .18), None), .1128, .1137)
    lid("DrinkCan_Tab", "DrinkCan_Aluminium", (oval(-.0070, .0098, .0072, 18, -.12), oval(-.0102, .0045, .0040, 18)), .1141, .1156)
    lid("DrinkCan_Rivet", "DrinkCan_Aluminium_Dark", (oval(-.0005, .0026, .0026, 10), None), .1130, .1163)


BUILD = {"disposable_diaper": build_diaper, "used_tissue": build_tissue, "toilet_roll_tube": build_tube, "drink_can": build_can}


def tris(objs):
    n = 0
    for o in objs:
        o.data.calc_loop_triangles()
        n += len(o.data.loop_triangles)
    return n


def main():
    args = sys.argv[sys.argv.index("--") + 1:]
    out, items = args[0], args[1:] or list(BUILD)
    x = 0
    for o in list(bpy.data.objects):
        bpy.data.objects.remove(o)
    for item in items:
        before = set(bpy.data.objects)
        BUILD[item]()
        new = [o for o in bpy.data.objects if o not in before]
        meshes = [o for o in new if o.type == "MESH"]
        for o in meshes:
            bm = bmesh.new()
            bm.from_mesh(o.data)
            bad = [e for e in bm.edges if len(e.link_faces) != 2]
            bm.free()
            assert not bad, f"{o.name}: {len(bad)} open or shared edges"
        n = tris(meshes)
        assert n <= BUDGET[item], f"{item}: {n} triangles, the limit is {BUDGET[item]}"
        for o in bpy.data.objects:
            o.select_set(o in new)
        bpy.ops.export_scene.fbx(
            filepath=os.path.join(out, f"Item_{item}.fbx"), use_selection=True, object_types={"EMPTY", "MESH"},
            apply_unit_scale=True, apply_scale_options="FBX_SCALE_UNITS", bake_space_transform=True,
            axis_forward="-Z", axis_up="Y", mesh_smooth_type="FACE", path_mode="STRIP", add_leaf_bones=False)
        print(f"BUILT {item}: {n} triangles, {len(meshes)} objects")
        col = bpy.data.collections.new("Item_" + item)
        bpy.context.scene.collection.children.link(col)
        for o in new:                                                     # apart in the .blend only, after the export
            for c in list(o.users_collection):
                c.objects.unlink(o)
            col.objects.link(o)
            if o.parent is None:
                o.location.x += x
        x += .22
    if len(items) == len(BUILD):
        bpy.ops.wm.save_as_mainfile(filepath=os.path.join(os.path.dirname(os.path.dirname(os.path.abspath(__file__))), "used_items.blend"),
                                    compress=True)


if __name__ == "__main__":
    main()
