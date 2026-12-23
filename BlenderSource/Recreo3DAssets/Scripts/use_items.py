"""
D125, part 2 (23 Dec 2026): the other waste items made to look used, from their old models (labels and names kept).
  blender -b --factory-startup --python-exit-code 1 -P use_items.py -- OUT_DIR [item ...]      (Blender 5.2.5 LTS)
Reads the originals in Archive/2026-12-23_used_items_originals, bends them and writes Item_<id>.fbx to OUT_DIR.
Millimetres while working. Fields move a point by its place only, so a label stays on its bottle. The camera looks from
azimuth -51 degrees: a dent near -141 or 39 shows on the outline. Glass is never dented: only labels and lids.
"""
import math, os, sys
import bpy, bmesh
import numpy as np
from mathutils import Vector, Matrix, noise
from mathutils.bvhtree import BVHTree
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from build_used_items import slab, rings, cap, scrunch, gauss, mat, tris

SRC = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..", "..", "Archive", "2026-12-23_used_items_originals"))
LIMIT = 10500


# ---------------------------------------------------------------- mesh tools
def load(item):
    old = set(bpy.data.objects)
    bpy.ops.import_scene.fbx(filepath=os.path.join(SRC, f"Item_{item}.fbx"))
    new = [o for o in bpy.data.objects if o not in old]
    bpy.context.view_layer.update()
    parts = {}
    for o in new:
        if o.type != "MESH":
            o.matrix_world = Matrix()
    for o in [o for o in new if o.type == "MESH"]:
        m = o.matrix_world.copy()
        o.data.transform(Matrix.Scale(1000, 4) @ m)
        o.matrix_parent_inverse = Matrix()
        o.matrix_basis = Matrix()
        parts[o.name.split(".")[0]] = o
    return parts


def edit(o, fn):
    bm = bmesh.new()
    bm.from_mesh(o.data)
    fn(bm)
    bm.to_mesh(o.data)
    bm.free()


def cut(o, size, axes="XYZ"):
    """Splits edges longer than size, one direction at a time, so flat faces become a grid of quads."""
    def go(bm):
        for ax in axes:
            k = "XYZ".index(ax)
            groups = {}
            for e in bm.edges:
                v = e.verts[1].co - e.verts[0].co
                if v.length > size * 1.3 and abs(v[k]) > .72 * v.length:
                    groups.setdefault(max(1, round(v.length / size) - 1), []).append(e)
            if groups:
                n = max(groups, key=lambda c: len(groups[c]))
                same = [e for c, es in groups.items() for e in es if abs(c - n) <= max(1, n // 3)]
                bmesh.ops.subdivide_edges(bm, edges=same, cuts=n, use_grid_fill=False)
                rest = [e for c, es in groups.items() if abs(c - n) > max(1, n // 3) for e in es if e.is_valid]
                if rest:
                    bmesh.ops.subdivide_edges(bm, edges=rest, cuts=2, use_grid_fill=False)
    edit(o, go)


def thin(o, centre=(0, 0), keep=2):
    """Drops every second edge loop round a turned (lathe) part: the columns are paired up and welded."""
    def go(bm):
        a = sorted({round(math.atan2(v.co.y - centre[1], v.co.x - centre[0]), 3) for v in bm.verts
                    if math.hypot(v.co.x - centre[0], v.co.y - centre[1]) > 2})
        merged = [a[0]]
        for x in a[1:]:
            if x - merged[-1] > .02:
                merged.append(x)
        if merged[0] + 2 * math.pi - merged[-1] < .02:                                  # -180 and 180 degrees are one column
            merged.pop()
        n = len(merged)
        assert n % keep == 0, (o.name, n)
        step, first = 2 * math.pi / n, merged[0]
        for v in bm.verts:
            x, y = v.co.x - centre[0], v.co.y - centre[1]
            r = math.hypot(x, y)
            if r > 2:
                k = round((math.atan2(y, x) - first) / step)
                q = first + step * (k - k % keep)
                v.co.x, v.co.y = centre[0] + r * math.cos(q), centre[1] + r * math.sin(q)
        bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=.09)
        bmesh.ops.dissolve_degenerate(bm, edges=bm.edges, dist=.004)
    edit(o, go)


def move(objs, *fields):
    for o in objs:
        for v in o.data.vertices:
            p = v.co.copy()
            for f in fields:
                p = f(p)
            v.co = p


def finish(o, sharp=60):
    me = o.data
    bm = bmesh.new()
    bm.from_mesh(me)
    bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=.002)
    bm.to_mesh(me)
    bm.free()
    for n in ("custom_normal", "sharp_edge", "sharp_face"):
        if n in me.attributes:
            me.attributes.remove(me.attributes[n])
    for p in me.polygons:
        p.use_smooth = True
    if sharp:
        me.set_sharp_from_angle(angle=math.radians(sharp))
    me.transform(Matrix.Scale(.001, 4))


def stick(label, wall, gap=.9):
    """Lays a label's points onto the bent wall behind it. The wall is split into triangles first: a bent square can be
    split two ways, and Unity may choose the other one."""
    bm = bmesh.new()
    bm.from_mesh(wall.data)
    bmesh.ops.triangulate(bm, faces=bm.faces)
    bm.to_mesh(wall.data)
    tree = BVHTree.FromBMesh(bm)
    bm.free()
    for v in label.data.vertices:
        d = Vector((v.co.x, v.co.y, 0)).normalized()
        at = tree.ray_cast(v.co + d * 60, -d)[0]                                        # from outside: the bottle has an inner wall too
        v.co = at + d * gap


def new_part(name, bm, mats, like):
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    me = bpy.data.meshes.new(name)
    bm.to_mesh(me)
    bm.free()
    for m in mats:
        me.materials.append(mat(m))
    o = bpy.data.objects.new(name, me)
    o.parent = like.parent
    bpy.context.collection.objects.link(o)
    return o


def unmirror(o):
    """Flips the picture on every face where it reads backwards."""
    def go(bm):
        uv = bm.loops.layers.uv.verify()
        for f in bm.faces:
            a, b, c = f.loops[0], f.loops[1], f.loops[2]
            u, v = b[uv].uv - a[uv].uv, c[uv].uv - a[uv].uv
            if u.x * v.y - u.y * v.x < 0:
                for l in f.loops:
                    l[uv].uv.x = 1 - l[uv].uv.x
    edit(o, go)


def _mesh(o):
    bm = bmesh.new()
    bm.from_mesh(o.data)
    return bm


def replace(o, bm):
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bm.to_mesh(o.data)
    bm.free()


def tube(bm, pts, ra, rb, n=10, steps=5):
    """A closed bent rod through the points, all in one upright plane."""
    p = [Vector(x) for x in pts]
    side = (p[1] - p[0]).cross(p[-1] - p[1]).normalized()
    p = [2 * p[0] - p[1]] + p + [2 * p[-1] - p[-2]]
    path = []
    for i in range(1, len(p) - 2):
        for k in range(steps + (i == len(p) - 3)):
            t = k / steps
            path.append(.5 * (2 * p[i] + (p[i + 1] - p[i - 1]) * t + (2 * p[i - 1] - 5 * p[i] + 4 * p[i + 1] - p[i + 2]) * t * t
                              + (3 * p[i] - p[i - 1] - 3 * p[i + 1] + p[i + 2]) * t ** 3))
    rows = []
    for i, c in enumerate(path):
        t = (path[min(i + 1, len(path) - 1)] - path[max(i - 1, 0)]).normalized()
        out = t.cross(side)
        rows.append([c + out * ra * math.cos(a) + side * rb * math.sin(a) for a in (math.tau * j / n for j in range(n))])
    vs = rings(bm, rows)
    cap(bm, vs[0], path[0])
    cap(bm, vs[-1], path[-1])


def lump(bm, c, size, seed, rough=.25, n=14, m=9):
    """An uneven blob: a round ball with noise."""
    c, sz = Vector(c), Vector(size)
    s = Vector((seed * 2.7, seed * 1.1, seed * 4.9))

    def at(a, b):
        d = Vector((math.cos(a) * math.cos(b), math.sin(a) * math.cos(b), math.sin(b)))
        return c + Vector(x * y for x, y in zip(d * (1 + rough * noise.noise(d * 1.6 + s)), sz))
    vs = rings(bm, [[at(math.tau * j / n, math.pi * ((i + 1) / (m + 1) - .5)) for j in range(n)] for i in range(m)])
    cap(bm, vs[0], at(0, -math.pi / 2))
    cap(bm, vs[-1], at(0, math.pi / 2))


def oblong(hx, hy, r, z, n, amp=0):
    """A rounded rectangle of n even steps; amp makes pleats, two steps out and two steps in."""
    big = []
    for cx, cy, a0 in ((1, 1, 0), (-1, 1, 90), (-1, -1, 180), (1, -1, 270)):
        for i in range(25):
            a = math.radians(a0 + 90 * i / 24)
            big.append((cx * (hx - r) + r * math.cos(a), cy * (hy - r) + r * math.sin(a)))
    big.append(big[0])
    size = [math.dist(a, b) for a, b in zip(big, big[1:])]
    step, k, done, out = sum(size) / n, 0, 0, []
    for i in range(n):
        while done + size[k] < i * step - 1e-6:
            done += size[k]
            k += 1
        t = (i * step - done) / size[k] if size[k] else 0
        x, y = (a + (b - a) * t for a, b in zip(big[k], big[k + 1]))
        d = Vector((x / hx ** 2, y / hy ** 2, 0)).normalized() * (amp if i % 4 < 2 else -amp)
        out.append(Vector((x, y, z)) + d)
    return out


# ---------------------------------------------------------------- fields (a point in, a point out)
def dirv(az, up=0):
    a = math.radians(az)
    return Vector((math.cos(a) * math.cos(math.radians(up)), math.sin(a) * math.cos(math.radians(up)), math.sin(math.radians(up))))


def dent(c, az, r, depth, up=0, sharp=.5):
    """Pushes in from the side az at the point c; r is (across, high). sharp 1 is a crease, 0 a soft dent."""
    c, d = Vector(c), dirv(az, up)
    side = dirv(az + 90)
    ra, rh = r if isinstance(r, tuple) else (r, r)

    def f(p):
        q = p - c
        if q.dot(d) < -ra * .6:
            return p
        k = math.sqrt((q.dot(side) / ra) ** 2 + (q.z / rh) ** 2)
        w = sharp * max(0, 1 - k) + (1 - sharp) * math.exp(-(k * 1.5) ** 2)
        return p - d * depth * w * min(1, max(0, q.dot(d) / (ra * .6) + 1))
    return f


def lean(az, deg, z0, z1, sink=0):
    """Bends the part above z0 towards az, fully by z1."""
    axis = Vector((0, 0, 1)).cross(dirv(az))

    def f(p):
        k = min(1, max(0, (p.z - z0) / (z1 - z0)))
        piv = Vector((0, 0, z0))
        return piv + Matrix.Rotation(math.radians(deg) * k, 3, axis) @ (p - piv) - Vector((0, 0, sink * k))
    return f


def twist(deg, z0, z1):
    def f(p):
        k = min(1, max(0, (p.z - z0) / (z1 - z0)))
        return Matrix.Rotation(math.radians(deg) * k, 3, "Z") @ p
    return f


def warp(amp, size, seed, floor=0):
    """A soft uneven field; near z = 0 it fades so the item still stands."""
    s = Vector((seed * 3.7, seed * 1.3, seed * 2.1))

    def f(p):
        k = min(1, p.z / floor) if floor else 1
        return p + noise.noise_vector(p / size + s) * amp * max(0, k)
    return f


def creases(amp, size, seed, axis=None, width=.07):
    """Sharp folds along the zero lines of a noise, pushed towards the axis (or along a given direction)."""
    s = Vector((seed * 1.9, seed * 4.3, seed))

    def f(p):
        d = axis if axis is not None else Vector((p.x, p.y, 0)).normalized() * -1
        return p + d * amp * gauss(noise.noise(p / size + s), 0, width)
    return f


def swell(d, z0=-1e9, z1=1e9, rmin=0):
    """Moves a round wall out by d, so a coarse label never dips into the wall behind it."""
    def f(p):
        r = math.hypot(p.x, p.y)
        return p + Vector((p.x, p.y, 0)) / r * d if r > rmin and z0 < p.z < z1 else p
    return f


def tip(piv, az, deg, shift=(0, 0, 0)):
    """Turns a whole part (a lid) about a point, towards az."""
    piv, axis = Vector(piv), Vector((0, 0, 1)).cross(dirv(az))
    m = Matrix.Rotation(math.radians(deg), 3, axis)
    return lambda p: piv + m @ (p - piv) + Vector(shift)


def peel(top, az, wide, high, out, down):
    """A label's top edge coming off round the side az and curling over."""
    def f(p):
        a = math.degrees(math.atan2(p.y, p.x)) - az
        a = (a + 180) % 360 - 180
        k = max(0, 1 - abs(a) / wide) * max(0, 1 - (top - p.z) / high)
        k = k * k * (3 - 2 * k)
        d = Vector((p.x, p.y, 0)).normalized()
        return p + d * out * k - Vector((0, 0, down * k * k))
    return f


class Sheet:
    """The plane of a flat item: u to the right, v up, n to the camera's side."""
    def __init__(s, objs):
        p = np.array([v.co for o in objs for v in o.data.vertices])
        s.c = Vector(p.mean(0))
        n = Vector(np.linalg.svd(p - p.mean(0), full_matrices=False)[2][2])
        s.n = n if n.y < 0 else -n
        s.v = (Vector((0, 0, 1)) - s.n * s.n.z).normalized()
        s.u = s.v.cross(s.n)
        q = np.array([s.to(Vector(x)) for x in p])
        s.lo, s.hi = q.min(0), q.max(0)

    def to(s, p):
        d = p - s.c
        return d.dot(s.u), d.dot(s.v), d.dot(s.n)

    def at(s, u, v, w):
        return s.c + s.u * u + s.v * v + s.n * w

    def lift(s, fn):
        """fn(u, v) is added along n."""
        def f(p):
            return p + s.n * fn(*s.to(p)[:2])
        return f

    def curl(s, corner, toward, start, r, most=2.7):
        """Rolls everything past a line up and over: corner (u, v), the line start mm before it."""
        d = Vector(toward).normalized()
        base = corner[0] * d.x + corner[1] * d.y - start

        def f(p):
            u, v, w = s.to(p)
            e = u * d.x + v * d.y - base
            if e <= 0:
                return p
            a = min(e / r, most)
            rest = e - r * a
            along = (r - w) * math.sin(a) + rest * math.cos(a)
            up = r - (r - w) * math.cos(a) + rest * math.sin(a)
            return s.at(u + d.x * (along - e), v + d.y * (along - e), up)
        return f


def wrinkle(amp, size, seed, line=0, width=.06):
    o = Vector((seed * 2.3, seed * 5.1, seed))

    def f(u, v):
        q = Vector((u / size, v / size, 0)) + o
        return amp * noise.noise(q) + line * gauss(noise.noise(q * 1.7 + Vector((9, 4, 0))), 0, width)
    return f


# ---------------------------------------------------------------- the items
def paper_items():
    def office_paper(P):
        objs = list(P.values())
        s = Sheet(objs)
        move(objs, lambda p: s.at(*(lambda u, v, w: (u, v, w * 1.6))(*s.to(p))), s.lift(wrinkle(16, 85, 3, -6)), s.curl((s.lo[0], s.hi[1]), (-1, 1), 58, 11), s.curl((s.hi[0], s.lo[1]), (1, -1), 34, 16, 1.5))

    def magazine(P):
        o = P["Magazine_Body"]
        s = Sheet([o])
        cut(o, 14)
        move([o], s.lift(wrinkle(9, 90, 5, -3.5)), s.lift(lambda u, v: 24 * (max(0, u - 20) / 90) ** 2),
             s.curl((s.hi[0], s.hi[1]), (1, .8), 46, 10))

    def newspaper(P):
        o = P["Newspaper_Folded"]
        s = Sheet([o])
        cut(o, 17)
        cut(o, 17)
        move([o], s.lift(wrinkle(15, 95, 2, -6)), s.lift(lambda u, v: -9 * max(0, 1 - abs(v + 8) / 26)),
             s.curl((s.hi[0], s.hi[1]), (1, 1), 52, 12), s.curl((s.lo[0], s.lo[1]), (-1, -.7), 30, 18, 1.3))

    def envelope(P):
        o = P["Envelope_Body"]
        s = Sheet([o])
        u0, v0, u1, v1 = s.lo[0], s.lo[1], s.hi[0], s.hi[1]
        w, h = u1 - u0, v1 - v0
        bend = wrinkle(6, 80, 4, -2.5)
        g = lambda a, b, d: s.at(u0 + w * a, v0 + h * b, d + bend(u0 + w * a, v0 + h * b))
        rag = lambda a: .985 + .022 * math.sin(a * 41) + .018 * math.sin(a * 17 + 1)       # the torn top
        U, V = 23, 11
        bm = bmesh.new()
        slab(bm, [[g(a / (U - 1), b / (V - 1) * rag(a / (U - 1)), 4) for a in range(U)] for b in range(V)],
             [[g(a / (U - 1), b / (V - 1) * .97, -3) for a in range(U)] for b in range(V)], lambda b, a: (a, b))
        me = o.data
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
        bm.to_mesh(me)
        bm.free()
        bm = bmesh.new()                                                               # the flap, open behind it
        fl = lambda a, b, d: s.at(u0 + w * (.5 + (a - .5) * (1 - .80 * b)), v0 + h * (.95 + .60 * b), -3.6 + d - 26 * b * b + 5 * math.sin(a * 5) * b)
        slab(bm, [[fl(a / 10, b / 5, .5) for a in range(11)] for b in range(6)], [[fl(a / 10, b / 5, -.5) for a in range(11)] for b in range(6)], lambda b, a: (a, b))
        flap = P["Envelope_Flap"]
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
        bm.to_mesh(flap.data)
        bm.free()
        bm = bmesh.new()                                                               # the letter, half pulled out

        def lt(a, b, d):
            u, v = u0 + w * (.12 + .74 * a) + 14 * b, v0 + h * (.60 + .73 * b) + 9 * a
            free = max(0, (v - v0) / h - 1)                                             # inside, it follows the envelope
            return s.at(u, v, .2 + d + bend(u, v) + 9 * free * math.sin(a * 6))
        slab(bm, [[lt(a / 18, b / 8, .35) for a in range(19)] for b in range(9)], [[lt(a / 18, b / 8, -.35) for a in range(19)] for b in range(9)], lambda b, a: (a, b))
        P["Envelope_Letter"] = new_part("Envelope_Letter", bm, ["OfficePaper_White"], o)

    def cereal_box(P):
        o = P["CerealBox_Box"]
        bpy.data.objects.remove(P.pop("CerealBox_TopSeam"))
        unmirror(o)
        cut(o, 20)
        x, y, z = 94, 31.5, 279

        def well(bm):
            bmesh.ops.delete(bm, geom=[f for f in bm.faces if f.calc_center_median().z > z - .6 + .5 and abs(f.normal.z) > .6], context="FACES")
            loop = [e for e in bm.edges if e.is_boundary]
            layer = bm.loops.layers.uv.verify()
            top = list({v for e in loop for v in e.verts})
            down = {v: bm.verts.new((v.co.x * .97, v.co.y * .93, 190)) for v in top}
            new = [bm.faces.new((*e.verts, down[e.verts[1]], down[e.verts[0]])) for e in loop]
            ring = sorted(down.values(), key=lambda v: math.atan2(v.co.y / y, v.co.x / x))
            new.append(bm.faces.new(ring))
            for f in new:
                f.material_index = 2
            bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
        edit(o, well)

        def flap(bm, a, b, out, length, open_deg, layer_mat):
            """A flap hinged on the edge a to b, opened outwards."""
            a, b, out = Vector(a) - Vector((0, 0, 3)), Vector(b) - Vector((0, 0, 3)), Vector(out)
            t = math.radians(open_deg)
            up = out * math.sin(t) + Vector((0, 0, math.cos(t)))
            n = out * math.cos(t) - Vector((0, 0, math.sin(t)))
            first = len(bm.faces)
            q = lambda i, j, d: a.lerp(b, .02 + .96 * i / 8) + up * (length * j / 3) + n * (d - 3 * (j / 3) ** 2 * math.sin(i * .9))
            slab(bm, [[q(i, j, .5) for i in range(9)] for j in range(4)], [[q(i, j, -.5) for i in range(9)] for j in range(4)], lambda v, u: (.06, .5))
            bm.faces.ensure_lookup_table()
            for f in bm.faces[first:]:
                f.material_index = layer_mat
        bm = bmesh.new()
        flap(bm, (-x, -y, z - 1), (x, -y, z - 1), (0, -1, 0), 42, 62, 0)
        flap(bm, (x, y, z - 1), (-x, y, z - 1), (0, 1, 0), 46, 12, 1)
        flap(bm, (x, -y, z - 1), (x, y, z - 1), (1, 0, 0), 34, 48, 1)
        flap(bm, (-x, y, z - 1), (-x, -y, z - 1), (-1, 0, 0), 34, 30, 1)
        P["CerealBox_Flaps"] = new_part("CerealBox_Flaps", bm, ["CerealBox_Front", "CerealBox_Board"], o)
        move(P.values(), dent((95, -20, 150), 10, (60, 70), 17, sharp=.8), dent((-70, -32, 215), -110, (60, 50), 14, sharp=.8),
             dent((20, -32, 80), -90, (70, 34), 8, sharp=.8), creases(3.5, 85, 3, Vector((0, 1, 0))), lean(20, 6, 60, 290), warp(5, 120, 2, 40))

    def cardboard_box(P):
        for n, o in P.items():
            cut(o, 24)
        move([P["CardboardBox_Label"]], lambda p: p - Vector((0, 1, 0)))
        droop = P["CardboardBox_FlapFront"]
        move([P["CardboardBox_FlapRight"]], lambda p: p + Vector((.5, 0, -.35)) * max(0, p.z - 245) * .9)            # folded over halfway
        move([P["CardboardBox_FlapLeft"]], lambda p: p + Vector((-.25, 0, -.12)) * max(0, p.z - 225))
        move([droop], lambda p: p + Vector((0, .10, -.35)) * max(0, -p.y - 150))
        move(P.values(), dent((150, -60, 120), 0, (80, 60), 16, sharp=.8), dent((-120, -110, 40), -120, (60, 50), 15, sharp=.8),
             creases(4, 130, 6, Vector((0, 1, 0))), warp(9, 170, 3, 60))

    def paper_bag(P):
        cut(P["PaperBag_Body"], 17)
        move(P.values(), dent((120, -10, 190), 20, (70, 60), 22, sharp=.8), dent((-120, -30, 120), -160, (70, 60), 20, sharp=.8),
             dent((10, -65, 235), -90, (90, 45), 20, sharp=.8), creases(8, 95, 4, Vector((0, 1, 0)), .08), creases(5, 60, 9, Vector((.6, .6, 0)), .07),
             lean(25, 9, 70, 300, 14), warp(10, 110, 5, 50))

    def egg_tray(P):
        o = P["EggTray_Tray"]
        nx, ny, pitch, rim = 5, 4, 54, 10
        w, h = nx * pitch, ny * pitch
        line = lambda n: [-rim, -rim * .8] + [pitch * i / 8 for i in range(n * 8 + 1)] + [n * pitch + rim * .8, n * pitch + rim]
        us, vs = line(nx), line(ny)

        def z(u, v):
            e = min(u, v, w - u, h - v)
            if e < 0:
                return 0 if e > -rim * .9 else -17                                      # the rim folds down, so the edge looks thick
            r = math.hypot(u % pitch - pitch / 2, v % pitch - pitch / 2) / (pitch * .47)
            i, j = (u + pitch / 2) % pitch - pitch / 2, (v + pitch / 2) % pitch - pitch / 2
            return -27 * max(0, 1 - r ** 2.8) + (24 * math.exp(-(i * i + j * j) / 95) if e > 5 else 0)     # cups, a post where four meet
        m = Matrix.Rotation(math.radians(14), 3, "Z") @ Matrix.Rotation(math.radians(27), 3, "X")
        q = lambda u, v, d: m @ Vector((u - w / 2, v - h / 2, z(u, v) + d))
        part = lambda f, line_, full: min(.999, max(.001, line_[round(f * (len(line_) - 1))] / full))
        uv = lambda b, a: (part(a, us, w), part(b, vs, h))
        bm = bmesh.new()
        slab(bm, [[q(u, v, 1.1) for u in us] for v in vs], [[q(u, v, -1.1) for u in us] for v in vs], uv)
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
        bm.to_mesh(o.data)
        bm.free()
        SU, SV = 14, 9                                                                  # the shop's paper slip, still stuck on the posts

        def slip(i, j, d):
            a, b = i / (SU - 1), j / (SV - 1)
            u, v = 28 + 142 * a - 10 * b, 42 + 92 * b + 12 * a
            up = 34 * max(0, a + b - 1.62) ** 1.4 * 3 + 1.5 * math.sin(a * 9) * math.cos(b * 7)                # its corner curls
            return m @ Vector((u - w / 2, v - h / 2, 26 + up + d))
        bm = bmesh.new()
        slab(bm, [[slip(i, j, .5) for i in range(SU)] for j in range(SV)], [[slip(i, j, -.5) for i in range(SU)] for j in range(SV)],
             lambda b, a: (a, b))
        P["EggTray_Slip"] = new_part("EggTray_Slip", bm, ["EggTray_Slip"], o)

        def bent(p):                                                                    # one corner folded up, one snapped down
            l = m.transposed() @ p
            e = (l.x - l.y) - 185
            if e > 0:
                l.z += e * .75
                l.x -= e * .16
                l.y += e * .16
            return m @ l
        move(P.values(), bent, warp(6, 130, 4))
    return locals()


def plastic_items():
    def aluminium_tray(P):
        o = P["AluTray_Tray"]                                                           # pressed foil: pleated walls and a rolled rim
        bm = bmesh.new()
        n = 128
        vs = rings(bm, [oblong(*x) for x in (
            (56, 38, 14, 2.6, n), (60, 42, 15, 1.4, n), (98, 75, 20, 1.4, n), (102, 79, 22, 5, n, .6), (108, 85, 24, 20, n, 2), (114, 91, 25, 35, n, 1.6),
            (118, 95, 26, 41, n, .4), (131, 108, 28, 42.6, n), (137, 114, 30, 43, n), (139, 116, 31, 41, n), (137, 114, 30, 39.4, n),
            (131, 108, 28, 41.2, n), (119.4, 96.4, 26, 39.8, n, .4), (115.4, 92.4, 25, 34.6, n, 1.6), (109.4, 86.4, 24, 19.6, n, 2), (103.2, 80.2, 22, 4, n, .6),
            (98.6, 75.6, 20, 0, n), (60, 42, 15, 0, n))])
        cap(bm, vs[0], Vector((0, 0, 2.6)))
        cap(bm, vs[-1], Vector((0, 0, 0)))
        replace(o, bm)
        move([o], dent((138, -40, 45), -10, (60, 60), 24, 20, .8), dent((-60, -115, 45), -95, (50, 60), 14, 25, .8),
             warp(7, 75, 3))

    def biscuit_tin(P):
        unmirror(P["BiscuitTin_Body"])
        cut(P["BiscuitTin_Body"], 24)
        cut(P["BiscuitTin_Lid"], 24)
        move([P["BiscuitTin_Lid"]], tip((-100, 0, 100), -10, -13, (6, 8, 3)))
        move([P["BiscuitTin_Body"]], dent((100, -100, 50), -45, (42, 46), 20, sharp=.7), dent((-55, -100, 60), -90, (46, 34), 7, sharp=.2))

    def detergent_bottle(P):
        move([P["Detergent_Label"]], lambda p: p - Vector((0, .6, 0)))
        move(P.values(), dent((-66, 0, 105), 175, (60, 62), 24, sharp=.6), dent((15, -41, 185), -80, (45, 30), 10, sharp=.7),
             dent((64, -10, 70), 5, (46, 44), 16, sharp=.7), lean(0, -7, 60, 230, 8), warp(4, 90, 2, 30))

    def fruit_tray(P):
        cut(P["FruitTray_Body"], 16)
        move(P.values(), dent((98, -45, 60), -20, (52, 60), 22, 20, .7), dent((-80, -72, 60), -120, (46, 60), 16, 20, .7), warp(6, 80, 6, 25))

    def plastic_milk_bottle(P):
        thin(P["MilkBottle_Cap"])
        bm = bmesh.new()
        bm.from_mesh(P["MilkBottle_Body"].data)
        tree = BVHTree.FromBMesh(bm)
        bm.free()
        d = dirv(25)                                                                    # the old handle hung loose below; both ends go in now
        wall = lambda z: tree.ray_cast(Vector((0, 0, z)) + d * 150, -d)[0].dot(d)
        at = lambda k, z: d * k + Vector((0, 0, z))
        bm = bmesh.new()
        tube(bm, [at(wall(203) - 5, 203), at(wall(203) + 14, 206), at(wall(170) + 14, 192), at(wall(150) + 17, 168), at(wall(140) + 10, 148), at(wall(136) - 6, 140)], 7.5, 9)
        replace(P["MilkBottle_Handle"], bm)
        cut(P["MilkBottle_Label"], 10)
        move([P["MilkBottle_Cap"]], tip((0, 0, 222), -60, 9, (2, -1, 1)))
        move(P.values(), dent((-73, -20, 120), -165, (62, 58), 30, sharp=.6), dent((60, -50, 70), -25, (50, 46), 24, sharp=.7),
             lean(200, 6, 50, 210, 10), warp(5, 80, 5, 30))
        stick(P["MilkBottle_Label"], P["MilkBottle_Body"])

    def plastic_water_bottle(P):
        thin(P["WaterBottle_Body"])
        thin(P["WaterBottle_Cap"])
        cut(P["WaterBottle_Label"], 9, "Z")
        move([P["WaterBottle_Label"]], swell(1))
        move(P.values(), dent((-32, 0, 128), -141, (30, 34), 17, sharp=.7), dent((32, 0, 96), 39, (30, 36), 17, sharp=.7),
             dent((20, -25, 60), -60, (26, 24), 9, sharp=.8), dent((-30, 0, 40), 150, (26, 24), 9, sharp=.8),
             creases(3, 26, 4, None, .09), twist(38, 40, 165), lean(39, 13, 70, 160, 14))

    def sardine_tin(P):
        can = P["SardineTin_Can"]
        cut(P["SardineTin_Label"], 10, "Z")
        cut(can, 10, "Z")
        move([can], swell(-1.1, 12, 100, 30))
        move([P["SardineTin_Label"]], swell(.3))

        def open_top(bm):                                                               # the lid's plate goes, a well takes its place
            bmesh.ops.delete(bm, geom=[v for v in bm.verts if v.co.z > 100 and math.hypot(v.co.x, v.co.y) < 33.5], context="VERTS")
        edit(can, open_top)
        bm = bmesh.new()
        ring = lambda r, z: [Vector((r * math.cos(t), r * math.sin(t), z)) for t in (2 * math.pi * i / 32 for i in range(32))]
        vs = rings(bm, [ring(35.8, 110.6), ring(33.6, 111.4), ring(33.4, 106), ring(33.4, 6)])
        cap(bm, vs[-1], Vector((0, 0, 6)))
        P["SardineTin_Inside"] = new_part("SardineTin_Inside", bm, ["DrinkCan_Aluminium_Dark"], can)
        bm = bmesh.new()                                                                # the lid, bent back and still hanging on
        plate = lambda t, r, d: Vector((r * math.cos(t), r * math.sin(t), 109.5 + d + (1.4 if .55 < r / 32.5 < .8 else 0)))
        rr = [32.5, 31, 25, 21, 12]
        T = [2 * math.pi * i / 32 for i in range(32)]
        rows = [[plate(t, r, .5) for t in T] for r in rr]
        back = [[plate(t, r, -.4) for t in T] for r in rr]
        vs = rings(bm, list(reversed(rows)) + back)
        cap(bm, vs[0], Vector((0, 0, 110)))
        cap(bm, vs[-1], Vector((0, 0, 109.1)))
        P["SardineTin_Lid"] = new_part("SardineTin_Lid", bm, ["SardineTin_Tinplate"], can)
        lid = [P[n] for n in ("SardineTin_Lid", "SardineTin_Ring", "SardineTin_Rivet", "SardineTin_Tab")]
        hinge = Vector((0, 33, 110))

        def fold(p):
            k = min(1, max(0, (hinge.y - p.y) / 30))                                    # it curves up from the hinge
            return hinge + Matrix.Rotation(math.radians(-(38 + 42 * k)), 3, "X") @ (p - hinge)
        move(lid, fold)
        turn = lambda p: Matrix.Rotation(math.radians(28), 3, "Z") @ p
        move(lid, turn)
        move(P.values(), dent((-38, 0, 58), -150, (30, 30), 12, sharp=.7), dent((30, -20, 40), -5, (24, 22), 8, sharp=.7))

    def shampoo_bottle(P):
        o = P["Shampoo_Body"]
        cut(o, 12, "Z")
        move([P["Shampoo_Cap"]], lambda p: Matrix.Rotation(math.radians(28), 3, "Z") @ p - Vector((0, 0, 6)))
        move(P.values(), dent((0, -41, 118), -170, (34, 34), 12, sharp=.6), dent((10, 41, 70), 60, (28, 36), 15, sharp=.6),
             lean(60, 8, 50, 170, 6))

    def yoghurt_cup(P):
        cut(P["YoghurtCup_Cup"], 9, "Z")
        move(P.values(), dent((-39, -8, 50), -150, (30, 32), 14, sharp=.7), dent((36, 10, 40), 25, (26, 26), 11, sharp=.7), warp(3, 50, 3, 20))
    return locals()


def glass_items():
    def label(P, name, top, az, out=9, down=7, high=26, wide=34):
        cut(P[name], 11, "Z")
        move([P[name]], peel(top, az, wide, high, out, down))

    def glass_bottle(P):                                                                # opened and drunk: the cap is gone
        bpy.data.objects.remove(P.pop("GlassBottle_Cap"))

    def coffee_jar(P):
        label(P, "CoffeeJar_Label", 100, -28)
        move([P["CoffeeJar_Lid"]], tip((0, 0, 134), 39, 9, (1, 0, 3)))

    def glass_juice_bottle(P):
        label(P, "JuiceBottle_Label", 98, -30)
        move([P["JuiceBottle_Cap"]], tip((0, 0, 152), 39, 10, (1, 0, 2)))

    def jam_jar(P):
        label(P, "JamJar_Label", 68, -28, 8, 6, 20)

    def soy_sauce_bottle(P):
        label(P, "SoySauce_Label", 138, -22, 9, 8)

    def vinegar_bottle(P):
        label(P, "Vinegar_Label", 125, -28, 9, 8)
    return {k: v for k, v in locals().items() if k != "label"}


def general_items():
    def greasy_pizza_box(P):
        cut(P["PizzaBox_Lid"], 22)
        cut(P["PizzaBox_Base"], 26)
        cut(P["PizzaBox_LidFront"], 22)
        cut(P["PizzaBox_FloorDecal"], 26)
        up = [P["PizzaBox_Lid"], P["PizzaBox_LidFront"]]
        move(up, lambda p: p + Vector((0, 1, -.25)) * 34 * (max(0, p.z - 150) / 190) ** 2 * (1 + p.x / 260), creases(5, 140, 3, Vector((0, 1, 0))),
             lambda p: p + Vector((0, 1, 0)) * 7 * noise.noise(p / 110))
        move(P.values(), dent((150, -120, 40), -30, (90, 60), 20, sharp=.7))

    def dirty_food_container(P):
        for n in ("Smears", "Chunks", "Curry", "Rice", "Grains"):
            bpy.data.objects.remove(P.pop("DirtyContainer_" + n))
        body, lid = P["DirtyContainer_Body"], P["DirtyContainer_Lid"]
        n, bm = 48, bmesh.new()                                                         # a pool of curry, higher where it was scraped to one side
        top = lambda k: [p + Vector((0, 0, 4 * noise.noise(p / 38) + p.x * .07)) for p in oblong(82 * k, 60 * k, 20 * k, 21, n)]
        vs = rings(bm, [oblong(74, 52, 18, 2.4, n), oblong(77, 55, 19, 4, n), top(1), top(.94), top(.7), top(.4)])
        cap(bm, vs[0], Vector((0, 0, 2.4)))
        cap(bm, vs[-1], Vector((0, 0, 21)))
        P["DirtyContainer_Curry"] = new_part("DirtyContainer_Curry", bm, ["DirtyContainer_Curry"], body)
        bm = bmesh.new()
        lump(bm, (-34, 8, 22), (34, 28, 21), 3, .7)
        lump(bm, (-6, -24, 23), (13, 10, 8), 5, .6, 10, 6)
        P["DirtyContainer_Rice"] = new_part("DirtyContainer_Rice", bm, ["DirtyContainer_Rice"], body)
        bm = bmesh.new()
        for i, (x, y, k) in enumerate(((30, 24, 12), (50, 4, 11), (14, 34, 10))):
            lump(bm, (x, y, 26), (k * 1.2, k, k * .8), 8 + i, .5, 9, 6)
        P["DirtyContainer_Chunks"] = new_part("DirtyContainer_Chunks", bm, ["DirtyContainer_Potato"], body)
        bm = bmesh.new()                                                                # a chewed bone, leaning on the rim
        a, b = Vector((2, -30, 25)), Vector((66, 4, 78))
        tube(bm, [a, a.lerp(b, .5) + Vector((0, 0, 1)), b], 4.6, 4.6, 9, 3)
        for q, side in ((b, 5.5), (b, -5.5), (a, 5.5), (a, -5.5)):
            lump(bm, q + Vector((-.6, .5, .6)) * side, (7.4, 7.4, 7.4), 4, .1, 10, 6)
        P["DirtyContainer_Bone"] = new_part("DirtyContainer_Bone", bm, ["Food_Bone"], body)
        s = Sheet([lid])                                                                # splashes on the inside of the lid
        bm = bmesh.new()
        tree = BVHTree.FromBMesh(_mesh(lid))
        for u, v, k, seed in ((-20, -8, 24, 2), (22, 14, 15, 6), (34, -16, 9, 9), (-4, 24, 8, 4)):
            pts = []
            for f, lift in ((1, -.4), (.94, .9), (.5, 1.5)):
                row = []
                for j in range(22):
                    t = math.tau * j / 22
                    e = k * f * (1 + .55 * noise.noise(Vector((math.cos(t) * 1.7, math.sin(t) * 1.7, seed))))
                    hit = tree.ray_cast(s.at(u + e * math.cos(t), v + e * .8 * math.sin(t), 60), -s.n)[0]
                    row.append((hit or s.at(u, v, 0)) + s.n * lift)
                pts.append(row)
            vs = rings(bm, pts)
            mid = sum((x.co for x in vs[-1]), Vector()) / 22
            cap(bm, vs[-1], mid + s.n * .3)
            cap(bm, vs[0], mid - s.n * 2)
        P["DirtyContainer_Smears"] = new_part("DirtyContainer_Smears", bm, ["DirtyContainer_Smear"], body)

    def leftover_rice(P):
        leaf = BVHTree.FromBMesh(_mesh(P["Rice_Leaf"]))
        floor = lambda x, y: (leaf.ray_cast(Vector((x, y, 200)), Vector((0, 0, -1)))[0] or Vector((x, y, 2))).z
        bm = bmesh.new()
        lump(bm, (56, 12, floor(56, 12) + 5), (21, 17, 9), 7, .6)
        P["Rice_Sambal"] = new_part("Rice_Sambal", bm, ["Food_Sambal"], P["Rice_Leaf"])
        bm = bmesh.new()                                                                # two cucumber slices, one on the other
        for x, y, z, lean_ in ((14, -56, 2.6, 6), (38, -47, 5.4, 15)):
            c = Vector((x, y, floor(x, y) + z))
            turn = Matrix.Rotation(math.radians(lean_), 3, "Y") @ Matrix.Rotation(math.radians(9), 3, "X")
            row = lambda k, h: [c + turn @ Vector((k * math.cos(t), k * math.sin(t), h)) for t in (math.tau * i / 24 for i in range(24))]
            first = len(bm.faces)
            vs = rings(bm, [row(13.5, 2), row(15.5, 2), row(16.6, 1), row(16.6, -1), row(15.5, -2)])
            bm.faces.ensure_lookup_table()
            for f in bm.faces[first + 24:]:
                f.material_index = 1
            cap(bm, vs[0], c + turn @ Vector((0, 0, 1.6)))
            cap(bm, vs[-1], c + turn @ Vector((0, 0, -2)))
        P["Rice_Cucumber"] = new_part("Rice_Cucumber", bm, ["Food_Cucumber", "Food_CucumberSkin"], P["Rice_Leaf"])
        o = P["Rice_Grains"]                                                            # each grain again, as a pointed six-sided seed
        bm = bmesh.new()
        bm.from_mesh(o.data)
        left, grains = set(bm.verts), []
        while left:
            stack, isl = [left.pop()], []
            while stack:
                v = stack.pop()
                isl.append(np.array(v.co))
                for e in v.link_edges:
                    w = e.other_vert(v)
                    if w in left:
                        left.discard(w)
                        stack.append(w)
            grains.append(np.array(isl))
        bm.free()
        bm = bmesh.new()
        for g in grains:
            c = g.mean(0)
            ax = np.linalg.svd(g - c, full_matrices=False)[2]
            half = np.abs((g - c) @ ax.T).max(0)
            C, X, Y, Z = Vector(c), *(Vector(a) * h for a, h in zip(ax, half))
            row = [bm.verts.new(C + Y * math.cos(t) * 1.1 + Z * math.sin(t) * 1.1) for t in (0, math.pi / 2, math.pi, 4.712)]
            a, b = bm.verts.new(C + X), bm.verts.new(C - X)
            for i in range(4):
                bm.faces.new((row[i], row[(i + 1) % 4], a))
                bm.faces.new((row[(i + 1) % 4], row[i], b))
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
        bm.to_mesh(o.data)
        bm.free()
        print("grains", len(grains))

    def used_paper_towel(P):
        o = P["PaperTowel_Sheet"]
        N = 27
        p = scrunch(N, .24, 6, .092) * 1000
        r = np.array(Matrix.Rotation(math.radians(38), 3, "X") @ Matrix.Rotation(math.radians(25), 3, "Z"))
        p = p @ r.T
        bm = bmesh.new()
        v = [[bm.verts.new(p[i * N + j]) for j in range(N)] for i in range(N)]
        for i in range(N - 1):
            for j in range(N - 1):
                bm.faces.new((v[i][j], v[i][j + 1], v[i + 1][j + 1], v[i + 1][j]))
        bm.normal_update()
        a = [[x.co + x.normal * .8 for x in row] for row in v]
        b = [[x.co - x.normal * .8 for x in row] for row in v]
        bm.free()
        bm = bmesh.new()
        slab(bm, a, b, lambda x, y: (y, x))
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
        bm.to_mesh(o.data)
        bm.free()

    def paper_coffee_cup(P):
        cut(P["CoffeeCup_Cup"], 11, "Z")
        cut(P["CoffeeCup_Sleeve"], 9, "Z")
        thin(P["CoffeeCup_Lid"])
        move([P["CoffeeCup_Lid"], P["CoffeeCup_SipHole"]], tip((-34, 28, 106), -51, 0), tip((-30, 37, 108), -51, -14, (0, 0, 2)))
        body = [P["CoffeeCup_Cup"], P["CoffeeCup_Sleeve"]]
        move(body, dent((-40, 0, 62), -141, (36, 34), 17, sharp=.7), dent((40, 0, 48), 39, (32, 32), 14, sharp=.7))
        move(P.values(), lean(39, 6, 20, 105, 5))

    def styrofoam_box(P):
        for n in ("Styrofoam_Lid", "Styrofoam_Tray"):
            cut(P[n], 14)
        lid = P["Styrofoam_Lid"]
        move([lid], lambda p: p + Vector((0, -.75, -.25)) * max(0, (p.x + p.z) - 185) * 1.0,                          # the top corner snapped forward
             dent((-60, 90, 120), -100, (40, 40), 7, sharp=.5))
        move(P.values(), dent((93, -60, 30), -35, (44, 60), 20, sharp=.7), dent((-93, -20, 30), 185, (40, 50), 12, sharp=.7), warp(5, 90, 7, 25))
    return locals()


ITEMS = {**paper_items(), **plastic_items(), **glass_items(), **general_items()}
ITEMS = {k: v for k, v in ITEMS.items() if callable(v)}
SHARP = {"office_paper": 95, "magazine": 70, "newspaper": 80, "envelope": 80, "used_paper_towel": 95, "aluminium_tray": 70, "leftover_rice": 30}


def main():
    args = sys.argv[sys.argv.index("--") + 1:]
    out, items = args[0], args[1:] or list(ITEMS)
    for o in list(bpy.data.objects):
        bpy.data.objects.remove(o)
    total = [0, 0]
    for k, item in enumerate(items):
        P = load(item)
        before = tris(P.values())
        ITEMS[item](P)
        meshes = list(P.values())
        roots = {o.parent for o in meshes if o.parent}
        for o in meshes:
            finish(o, SHARP.get(item, 60))
        low = min(v.co.z for o in meshes for v in o.data.vertices)
        for o in meshes:
            o.data.transform(Matrix.Translation((0, 0, -low)))
        n = tris(meshes)
        total[0] += before
        total[1] += n
        assert n <= LIMIT, f"{item}: {n} triangles"
        for o in bpy.data.objects:
            o.select_set(o in meshes or o in roots)
        for o in list(meshes) + list(roots):                                            # no .001 endings in the file
            o.name = o.name.split(".")[0]
        bpy.ops.export_scene.fbx(
            filepath=os.path.join(out, f"Item_{item}.fbx"), use_selection=True, object_types={"EMPTY", "MESH"},
            apply_unit_scale=True, apply_scale_options="FBX_SCALE_UNITS", bake_space_transform=True,
            axis_forward="-Z", axis_up="Y", mesh_smooth_type="FACE", path_mode="STRIP", add_leaf_bones=False)
        print(f"BUILT {item}: {before} -> {n} triangles, {len(meshes)} objects")
        for o in list(meshes) + list(roots):
            o.name = item + "_" + o.name
        for m in [m for m in bpy.data.materials]:                                       # each file brings its own copies
            m.name = "used_" + m.name
        for o in meshes:
            if not o.parent:
                o.location.x += .45 * (k % 7)
                o.location.y -= .5 * (k // 7)
        for r in roots:
            r.location = (.45 * (k % 7), -.5 * (k // 7), 0)
    print("TOTAL", total)
    if len(items) == len(ITEMS):
        bpy.ops.wm.save_as_mainfile(filepath=os.path.join(os.path.dirname(os.path.dirname(os.path.abspath(__file__))), "used_items_2.blend"), compress=True)


if __name__ == "__main__":
    main()
