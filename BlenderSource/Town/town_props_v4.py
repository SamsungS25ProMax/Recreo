"""Recreo walkable town, fourth pass on the litter (28 Nov 2026, after the developer's reference pictures):
- bin_bag: the top as in the references: long folds running up the body converge into a tight, twisted neck, cinched by
  a twisted tie, with the plastic above it fanning out into a ruffled frill (open, so you see into it).
- food_box: a real polystyrene clamshell: a tapered tray with rounded corners and a flange, the lid hinged to it by a
  strip along the back, a latch tongue and a slotted tab, an embossed ring on the lid; inside, leftover nasi lemak
  (rice with single grains, sambal with chilli bits, half a boiled egg, cucumber slices, peanuts and ikan bilis).
- cardboard_bundle: flattened boxes whose corrugated middle shows along their edges, a printed arrow and a strip of
  tape, tied both ways with two-ply twisted twine that wraps over, round and under the stack, and a real overhand knot
  on top with two loose, frayed ends.
Loaded by build_town_props.py (it replaces the earlier versions there)."""
import math, random
import bpy, bmesh
from mathutils import Vector, Matrix

dio = None          # set by build_town_props.py
subdivide = None
apply_scale = None


def _mesh_obj(name, bm):
    me = bpy.data.meshes.new(name)
    bm.to_mesh(me)
    bm.free()
    o = bpy.data.objects.new(name, me)
    bpy.context.scene.collection.objects.link(o)
    return o


def _solidify(o, thickness, offset=-1.0):
    m = o.modifiers.new('Thick', 'SOLIDIFY')
    m.thickness = thickness
    m.offset = offset
    dio.select_only(o)
    bpy.ops.object.modifier_apply(modifier=m.name)
    return o


# ================================================================ the bin bag
def bin_bag(name, loc, rot, size, color, seed, slump, lying):
    rnd = random.Random(seed)
    R, Hh = size, size * 1.9 * (1 - 0.28 * slump)
    # (height fraction, radius factor): body, the neck narrowing, the cinch, then the frill fanning out above it
    prof = [(0.0, 0.5), (0.03, 0.78), (0.1, 0.94), (0.24, 1.0), (0.4, 0.96), (0.54, 0.84), (0.66, 0.66), (0.75, 0.47),
            (0.82, 0.3), (0.86, 0.19), (0.89, 0.12), (0.915, 0.085), (0.935, 0.07), (0.955, 0.062), (0.972, 0.068),
            (0.995, 0.098), (1.03, 0.14), (1.07, 0.175), (1.1, 0.196), (1.12, 0.204)]
    segs = 72
    folds, phase = rnd.choice((5, 6, 7)), rnd.uniform(0, math.tau)
    phase2, phase3 = rnd.uniform(0, math.tau), rnd.uniform(0, math.tau)
    lean = Vector((rnd.uniform(-1, 1), rnd.uniform(-1, 1), 0)) * (0.1 * R)
    bm = bmesh.new()
    rings = []
    for t, f in prof:
        f *= 1 + 0.2 * slump * max(0.0, 0.9 - t)
        up = max(0.0, min(1.0, (t - 0.25) / 0.6))           # 0 low on the body, 1 at the neck
        neck = max(0.0, min(1.0, (t - 0.8) / 0.13))
        frill = max(0.0, min(1.0, (t - 0.96) / 0.13))
        twist = 1.1 * neck                                  # the neck's pleats spiral where it was twisted shut
        centre = lean * (min(t, 0.95) ** 2)
        ring = []
        for k in range(segs):
            phi = k / segs * math.tau
            ph = phi + twist
            # long folds running up the body, sharper and more numerous towards the neck
            body = (0.03 + 0.12 * up ** 1.4) * math.sin(folds * ph + phase + 0.7 * t)
            body += (0.012 + 0.05 * up) * math.sin((folds * 2 + 1) * ph + phase2 + 1.3 * t)
            pleat = 0.3 * neck * (1 - frill) * math.sin(16 * ph + phase2)
            ruffle = 0.3 * frill * math.sin(9 * phi + phase3) + 0.14 * frill * math.sin(15 * phi + phase2)
            r = R * f * (1 + body + pleat + ruffle + rnd.uniform(-0.012, 0.012))
            z = t * Hh + Hh * 0.035 * frill * math.sin(7 * phi + phase3) * (1 + 0.5 * math.sin(3 * phi))
            ring.append(bm.verts.new((centre.x + math.cos(phi) * r, centre.y + math.sin(phi) * r, z)))
        rings.append(ring)
    for i in range(len(rings) - 1):
        for k in range(segs):
            j = (k + 1) % segs
            bm.faces.new([rings[i][k], rings[i][j], rings[i + 1][j], rings[i + 1][k]])
    bot = bm.verts.new((0, 0, 0))
    for k in range(segs):
        bm.faces.new([bot, rings[0][(k + 1) % segs], rings[0][k]])
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    body = _mesh_obj(name + '_Body', bm)
    _solidify(body, 0.004)                  # the frill is an open sheet of plastic with a thickness
    subdivide(body, 1)
    dio.finish(body, color, bevel=0, angle=80)
    # the tie: a twisted strip of the same plastic wound twice round the cinch
    cz = 0.945 * Hh
    c = lean * 0.9
    pts = []
    for i in range(49):
        a = i / 48 * math.tau * 2.1 + phase
        rr = R * (0.072 + 0.006 * math.sin(a * 3))
        pts.append((c.x + math.cos(a) * rr, c.y + math.sin(a) * rr, cz + (i / 48 - 0.5) * 0.03 * R))
    tie = dio.tube(name + '_Tie', pts, 0.016 * R, color, smooth=True, sides=10)
    o = dio.assemble([body, tie], name, loc, rot)
    for poly in o.data.polygons:
        poly.use_smooth = True
    if lying:
        o.rotation_euler = (math.radians(82), 0, rot)
        o.location = (loc[0], loc[1], loc[2] + R * 0.82)
    return o


# ================================================================ the polystyrene clamshell
def _rr_ring(bm, hw, hd, r, z, n=6):
    """A rounded rectangle of half sizes hw, hd and corner radius r at height z, as a ring of vertices."""
    r = max(0.0015, min(r, hw - 0.001, hd - 0.001))
    out = []
    for cx, cy, a0 in ((hw - r, hd - r, 0), (-hw + r, hd - r, 90), (-hw + r, -hd + r, 180), (hw - r, -hd + r, 270)):
        for i in range(n + 1):
            a = math.radians(a0 + 90 * i / n)
            out.append(bm.verts.new((cx + math.cos(a) * r, cy + math.sin(a) * r, z)))
    return out


def tray(name, w, d, r, profile, color):
    """A moulded tray: a rounded rectangle swept through `profile` [(outset, z), ...] from the middle of the bottom,
    up the outside, over the rim and down the inside to the middle of the inner floor."""
    bm = bmesh.new()
    rings = [_rr_ring(bm, w / 2 + o, d / 2 + o, r + o, z) for o, z in profile]
    for a, b in zip(rings, rings[1:]):
        m = len(a)
        for k in range(m):
            j = (k + 1) % m
            bm.faces.new([a[k], a[j], b[j], b[k]])
    for ring, z, flip in ((rings[0], profile[0][1], True), (rings[-1], profile[-1][1], False)):
        c = bm.verts.new((0, 0, z))
        m = len(ring)
        for k in range(m):
            j = (k + 1) % m
            bm.faces.new([c, ring[k], ring[j]] if flip else [c, ring[j], ring[k]])
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    o = _mesh_obj(name, bm)
    return dio.finish(o, color, bevel=0, angle=50)


def _scatter_on(target, name, count, make, rnd, area, z_top=0.3):
    """Drops `count` small pieces on the surface of `target` (rays straight down inside the rectangle `area`)."""
    bpy.context.view_layer.update()
    dg = bpy.context.evaluated_depsgraph_get()
    out = []
    tries = 0
    while len(out) < count and tries < count * 8:
        tries += 1
        x = rnd.uniform(area[0], area[1]); y = rnd.uniform(area[2], area[3])
        hit, loc, nrm, _, ob, _ = bpy.context.scene.ray_cast(dg, Vector((x, y, z_top)), Vector((0, 0, -1)))
        if not hit or ob != target:
            continue
        p = make(f'{name}{len(out)}')
        p.rotation_euler = (Vector((0, 0, 1)).rotation_difference(nrm).to_euler().x + rnd.uniform(-0.3, 0.3),
                            rnd.uniform(-0.3, 0.3), rnd.uniform(0, math.tau))
        p.location = loc
        out.append(p)
    return out


def food_box(name, seed):
    rnd = random.Random(seed)
    W, D, H, R = 0.185, 0.145, 0.048, 0.026
    foam, foam2 = '#f4f3ee', '#e8e6df'
    base_prof = [(0.0, 0.0), (0.004, 0.004), (0.009, H - 0.006), (0.011, H - 0.002), (0.019, H - 0.001),
                 (0.021, H + 0.002), (0.019, H + 0.0035), (0.007, H + 0.0035), (0.004, H - 0.002), (-0.002, 0.007),
                 (-0.004, 0.0045)]
    p = [tray(name + '_Base', W, D, R, base_prof, foam)]
    # latch tongue on the front of the base's flange
    p.append(dio.box(name + '_Tongue', (0.034, 0.016, 0.0028), (0, -(D / 2 + 0.028), H + 0.0012), foam, bevel=0.0012))
    # the lid: the same tray, shallower, opened back on a hinge strip along the back flange
    lid_prof = [(0.0, 0.0), (0.004, 0.004), (0.009, 0.032), (0.011, 0.036), (0.019, 0.037), (0.021, 0.040),
                (0.019, 0.0415), (0.007, 0.0415), (0.004, 0.036), (-0.002, 0.007), (-0.004, 0.0045)]
    lid = tray(name + '_Lid', W, D, R, lid_prof, foam)
    ring = []   # an embossed rounded ring on the lid's top
    bmr = bmesh.new()
    a = _rr_ring(bmr, W / 2 - 0.018, D / 2 - 0.018, R - 0.012, -0.0008)
    b = _rr_ring(bmr, W / 2 - 0.012, D / 2 - 0.012, R - 0.006, -0.0008)
    for k in range(len(a)):
        j = (k + 1) % len(a)
        bmr.faces.new([a[k], a[j], b[j], b[k]])
    emb = _mesh_obj(name + '_Emboss', bmr)
    _solidify(emb, 0.0016)
    dio.finish(emb, foam2, bevel=0, angle=50)
    slot_tab = dio.box(name + '_Tab', (0.04, 0.02, 0.0028), (0, -(D / 2 + 0.03), 0.0399), foam, bevel=0.0012)
    dio.cut(slot_tab, dio.cutter_box((0.02, 0.006, 0.02), (0, -(D / 2 + 0.032), 0.04)))
    lid = dio.join([lid, emb, slot_tab], name + '_LidAll', apply=True)
    # the lid is built opening upwards: turn it over about y (so its slotted tab stays at the front), hinge it on its
    # back rim, sit it on the base's flange and swing it open up and back
    hinge_y = D / 2 + 0.021
    lid.rotation_euler = (0, math.pi, 0)
    dio.select_only(lid)
    bpy.ops.object.transform_apply(location=False, rotation=True, scale=False)
    dio.set_origin(lid, Vector((0, hinge_y, -0.0415)))
    lid.location = (0, hinge_y, H + 0.0035)
    lid.rotation_euler = (math.radians(-112), 0, 0)
    p.append(lid)
    p.append(dio.box(name + '_Hinge', (W * 0.78, 0.006, 0.0026), (0, hinge_y + 0.001, H + 0.0026), foam2, bevel=0.0012))

    # emptied: only grease and sauce smears are left (weathering.py, profile 'foam')
    return dio.join(p, name, apply=True)


# ================================================================ the cardboard bundle
def _corrugated(name, w, d, z0, z1, pitch, color):
    """The fluted middle of a corrugated board: a wave across the sheet (flutes running along y)."""
    bm = bmesh.new()
    cols = max(8, int(w / pitch * 4))
    rows = []
    for i in range(cols + 1):
        x = -w / 2 + w * i / cols
        z = (z0 + z1) / 2 + (z1 - z0) / 2 * 0.92 * math.sin(x / pitch * math.tau)
        rows.append((bm.verts.new((x, -d / 2, z)), bm.verts.new((x, d / 2, z))))
    for a, b in zip(rows, rows[1:]):
        bm.faces.new([a[0], b[0], b[1], a[1]])
    o = _mesh_obj(name, bm)
    _solidify(o, 0.0004, 0.0)
    return dio.finish(o, color, bevel=0, angle=80)


def _board(name, w, d, z, rot, kraft, rnd):
    t = 0.0045
    liner = 0.0007
    parts = [dio.box(name + '_Top', (w, d, liner), (0, 0, z + t - liner / 2), kraft, bevel=0),
             dio.box(name + '_Bot', (w, d, liner), (0, 0, z + liner / 2), kraft, bevel=0),
             _corrugated(name + '_Flute', w - 0.0004, d - 0.0004, z + liner, z + t - liner, 0.0042, '#dbb882')]
    # a score line where the box was folded, a shade darker
    parts.append(dio.box(name + '_Score', (0.0025, d - 0.002, 0.0002), (rnd.uniform(-0.12, 0.12), 0, z + t + 0.0001),
                         '#a97f4f', bevel=0))
    b = dio.join(parts, name, apply=True)
    b.rotation_euler = (0, 0, rot)
    dio.select_only(b)
    bpy.ops.object.transform_apply(location=False, rotation=True, scale=False)
    return b


def _rounded_loop(corners, r, steps=4):
    """A closed polyline through `corners` with each corner rounded (radius r)."""
    pts = []
    n = len(corners)
    for i in range(n):
        a, b, c = Vector(corners[i - 1]), Vector(corners[i]), Vector(corners[(i + 1) % n])
        u, v = (a - b).normalized(), (c - b).normalized()
        p0, p1 = b + u * r, b + v * r
        for s in range(steps + 1):
            k = s / steps
            q = (p0 * (1 - k) + b * k) * (1 - k) + (b * (1 - k) + p1 * k) * k
            pts.append(q)
    pts.append(pts[0])
    return pts


def _resample(pts, step):
    out = [pts[0]]
    for a, b in zip(pts, pts[1:]):
        seg = (b - a).length
        n = max(1, int(seg / step))
        for i in range(1, n + 1):
            out.append(a + (b - a) * (i / n))
    return out


def _two_ply(name, path, r_rope, color, pitch=0.01, closed=True):
    """Twine: two strands twisted round each other along `path` (a list of Vectors)."""
    pts = _resample(path, pitch / 6)   # six points a twist: dense enough without smoothing the curve again
    strands = []
    for s in range(2):
        hel = []
        for i, p in enumerate(pts):
            a = pts[max(i - 1, 0)]
            b = pts[min(i + 1, len(pts) - 1)]
            t = (b - a).normalized()
            n = t.cross(Vector((0, 0, 1)))
            if n.length < 0.2:
                n = t.cross(Vector((0, 1, 0)))
            n.normalize()
            bnorm = t.cross(n).normalized()
            ang = i * (math.tau / 6) + s * math.pi
            hel.append(tuple(p + (n * math.cos(ang) + bnorm * math.sin(ang)) * r_rope * 0.55))
        strands.append(dio.tube(f'{name}_Ply{s}', hel, r_rope * 0.6, color, smooth=False, sides=5))
    return strands


def _flat_poly(name, pts, z, color):
    """A flat printed shape (a polygon of (x, y) points, any outline) lying at height z, 0.3 mm thick."""
    bm = bmesh.new()
    vs = [bm.verts.new((x, y, z)) for x, y in pts]
    f = bm.faces.new(vs)
    bmesh.ops.triangulate(bm, faces=[f])
    o = _mesh_obj(name, bm)
    _solidify(o, 0.0003, 1.0)
    return dio.finish(o, color, bevel=0, angle=30)


def cardboard_bundle(name, seed, size=(0.62, 0.46), sheets=6):
    rnd = random.Random(seed)
    w, d = size
    kraft_cols = ('#c79a62', '#c2945c', '#cfa36b', '#bb8c55')
    parts = []
    z = 0.0
    for s in range(sheets):
        ww, dd = w - (s % 3) * 0.018, d - (s % 2) * 0.022
        parts.append(_board(f'{name}_Sheet{s}', ww, dd, z, math.radians(rnd.uniform(-3, 3)), kraft_cols[s % 4], rnd))
        z += 0.0047
    top = z
    # print on the top board: the "this way up" symbol (ISO 780): two upright arrows standing on a bar
    ink = '#3a2e24'
    ox, oy = -0.15, 0.08
    for k in range(2):
        ax = ox + (k - 0.5) * 0.034
        poly = [(ax - 0.0045, oy - 0.03), (ax + 0.0045, oy - 0.03), (ax + 0.0045, oy + 0.012), (ax + 0.012, oy + 0.012),
                (ax, oy + 0.03), (ax - 0.012, oy + 0.012), (ax - 0.0045, oy + 0.012)]
        parts.append(_flat_poly(f'{name}_Arrow{k}', poly, top + 0.0002, ink))
    parts.append(_flat_poly(name + '_ArrowBar', [(ox - 0.03, oy - 0.042), (ox + 0.03, oy - 0.042), (ox + 0.03, oy - 0.036),
                                                (ox - 0.03, oy - 0.036)], top + 0.0002, ink))
    parts.append(dio.box(name + '_Tape', (0.05, d * 0.7, 0.0004), (w / 2 - 0.06, -0.02, top + 0.0003), '#b98d56', bevel=0))
    # the twine both ways, sitting a little into the board edges where it is pulled tight
    rr = 0.0022
    cy, cx = rnd.uniform(-0.03, 0.03), rnd.uniform(-0.05, 0.05)
    hx, hd2 = w / 2 + rr * 0.6, d / 2 + rr * 0.6
    loop_x = _rounded_loop([(-hx, cy, top + rr), (hx, cy, top + rr), (hx, cy, -rr), (-hx, cy, -rr)], 0.006)
    loop_y = _rounded_loop([(cx, -hd2, top + rr * 2.6), (cx, hd2, top + rr * 2.6), (cx, hd2, -rr * 2.4), (cx, -hd2, -rr * 2.4)],
                           0.006)
    twine = '#d8c39a'
    parts += _two_ply(name + '_TwineX', loop_x, rr, twine)
    parts += _two_ply(name + '_TwineY', loop_y, rr, twine)
    # an overhand knot where they cross, and two loose ends lying on the board, frayed at the tips
    kc = Vector((cx, cy, top + rr * 4.5))
    knot = []
    for i in range(65):
        t = i / 64 * math.tau
        kx = math.sin(t) + 2 * math.sin(2 * t)
        ky = math.cos(t) - 2 * math.cos(2 * t)
        kz = -math.sin(3 * t)
        knot.append(tuple(kc + Vector((kx * 0.0042, ky * 0.0042, kz * 0.0022))))
    parts.append(dio.tube(name + '_Knot', knot, rr * 1.05, twine, smooth=True, sides=8))
    for e, ang in enumerate((rnd.uniform(0.3, 1.2), rnd.uniform(3.4, 4.4))):
        dvec = Vector((math.cos(ang), math.sin(ang), 0))
        side = Vector((-dvec.y, dvec.x, 0))
        end = [kc + dvec * 0.008, kc + dvec * 0.03 + side * 0.006 + Vector((0, 0, -0.003)),
               kc + dvec * 0.06 - side * 0.004 + Vector((0, 0, -0.0055)),
               kc + dvec * 0.085 + side * 0.003 + Vector((0, 0, -0.0058))]
        parts += _two_ply(f'{name}_End{e}', end, rr, twine)
        tip = end[-1]
        for f in range(4):
            fa = ang + rnd.uniform(-0.6, 0.6)
            fd = Vector((math.cos(fa), math.sin(fa), 0))
            parts.append(dio.tube(f'{name}_Fray{e}_{f}', [tuple(tip), tuple(tip + fd * rnd.uniform(0.008, 0.014))],
                                  0.0005, '#e3d2ae', sides=4))
    return dio.join(parts, name, apply=True)


# ================================================================ the carrier bag (fifth pass, the developer: "it look awful")
def carrier_bag(name, color, seed):
    """A used T-shirt carrier bag lying on the ground, cut from one sheet like the real thing: the body, the U-shaped
    opening between the two handle straps, a hole in each strap; air puffs the body up a little and the plastic is
    crumpled into wrinkles. Flat in x/y, the opening towards +y."""
    from mathutils import noise as mnoise
    rnd = random.Random(seed)
    W, H, BODY = 0.3, 0.52, 0.32
    nx, ny = 48, 84

    def inside(u, v):
        if v < 0 or v > H or abs(u) > W / 2:
            return False
        if v <= BODY:
            return True
        k = (v - BODY) / (H - BODY)
        au = abs(u)
        inner, outer = 0.065 + 0.03 * k, W / 2 - 0.035 * k
        if 0.095 + 0.004 * k < au < 0.118 and 0.43 < v < 0.49:
            return False                                   # the hole in the strap
        return inner < au < outer

    bm = bmesh.new()
    grid = {}
    def vert(i, j):
        key = (i, j)
        if key not in grid:
            grid[key] = bm.verts.new((-W / 2 + W * i / nx, H * j / ny, 0.0))
        return grid[key]
    for i in range(nx):
        for j in range(ny):
            u = -W / 2 + W * (i + 0.5) / nx
            v = H * (j + 0.5) / ny
            if inside(u, v):
                bm.faces.new([vert(i, j), vert(i + 1, j), vert(i + 1, j + 1), vert(i, j + 1)])
    # round off the grid's stair steps along every cut edge
    for _ in range(6):
        edge_verts = [v for v in bm.verts if v.is_boundary]
        bmesh.ops.smooth_vert(bm, verts=edge_verts, factor=0.6, use_axis_x=True, use_axis_y=True, use_axis_z=False)
    off = Vector((rnd.uniform(0, 50), rnd.uniform(0, 50), rnd.uniform(0, 50)))
    for v in bm.verts:
        u, y = v.co.x, v.co.y
        puff = 0.028 * max(0.0, math.sin(math.pi * (u / W + 0.5))) * max(0.0, math.sin(math.pi * min(1.0, y / BODY)))
        p = Vector((u, y, 0)) + off
        folds = mnoise.fractal(p * 7.0, 1.0, 2.0, 3) * 0.012
        crumple = mnoise.fractal(p * 26.0, 1.0, 2.0, 3) * 0.006
        lift = max(0.0, y - BODY) * 0.25 * (1 if u > 0 else 0.6)    # the straps curl up a little
        v.co.z = 0.004 + puff + abs(folds) + crumple + lift
        v.co.x += mnoise.noise(p * 9.0) * 0.006
        v.co.y += mnoise.noise(p * 9.0 + Vector((7, 3, 1))) * 0.006
    o = _mesh_obj(name, bm)
    _solidify(o, 0.0025, 0.0)
    subdivide(o, 1)
    o = dio.finish(o, color, bevel=0, angle=70)
    dio.set_origin(o, Vector((0, H / 2, 0)))
    o.location = (0, 0, 0)
    return o
