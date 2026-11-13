"""Outdoor props for the dioramas (10 Nov 2026, Iteration 28). The developer's screenshots showed a playground slide
tilted the wrong way, brooms leaning on nothing, and rubbish bags, leaf piles, a banner and a wheelbarrow made of one to
three squashed blobs or boxes. Each function here models one real thing at real size (metres) around the world origin
with the ground at z = 0, checked close up one by one before use, and returns it placed at loc.

Rules kept from kitchen_props.py: round things are turned (dio.lathe), pipes are tubes, moulded things are soft hulls.
New here: things that run from one point to another (a slide, a broom, a rake) are built from their end points
(chute, orient), so nothing can tilt the wrong way, and anything that leans is marked (dio.mark_leaning) so
dio.lean_report() can check it rests on something.
Load after dio_kit:  yp = load('yard_props')."""
import bpy, bmesh, math, random, sys
from mathutils import Vector
dio = sys.modules['dio']
L, T, H, B, C, ball = dio.lathe, dio.tube, dio.hull, dio.box, dio.cyl, dio.ball
STEEL, DARK = '#9aa5ad', '#3a4148'
LEAF_COLORS = ('#b0703a', '#c98f45', '#8a6a3a', '#d6a548', '#9c5a2e', '#a8873a')


# ---------------------------------------------------------------- helpers
def orient(obj, base, top):
    """Stands an object that was built along +z from its origin so that it runs from base towards top."""
    d = Vector(top) - Vector(base)
    obj.rotation_euler = d.to_track_quat('Z', 'Y').to_euler()
    obj.location = base
    return obj


def _finish_painted(me, name, face_cols, mat, smooth=False):
    """A mesh whose faces each have their own colour (leaves, sticks), on one material."""
    o = bpy.data.objects.new(name, me)
    bpy.context.scene.collection.objects.link(o)
    dio.finish(o, '#ffffff', mat=mat, smooth=smooth, angle=60)
    ca = me.color_attributes['Col']
    for poly, c in zip(me.polygons, face_cols):
        for li in poly.loop_indices:
            ca.data[li].color = c
    return o


def sticks(name, runs, color, sides=3, mat='DIO_Solid'):
    """Thin straight rods in one mesh: runs = [(a, b, radius)] (a broom's sticks, a rake's tines)."""
    me = bpy.data.meshes.new(name)
    bm = bmesh.new()
    for a, b, r in runs:
        a, b = Vector(a), Vector(b)
        d = (b - a)
        if d.length < 1e-6:
            continue
        q = d.to_track_quat('Z', 'Y')
        ring_a = [bm.verts.new(a + q @ Vector((math.cos(k / sides * math.tau) * r, math.sin(k / sides * math.tau) * r, 0)))
                  for k in range(sides)]
        ring_b = [bm.verts.new(b + q @ Vector((math.cos(k / sides * math.tau) * r * 0.7, math.sin(k / sides * math.tau) * r * 0.7, 0)))
                  for k in range(sides)]
        for k in range(sides):
            j = (k + 1) % sides
            bm.faces.new([ring_a[k], ring_a[j], ring_b[j], ring_b[k]])
        bm.faces.new(ring_a[::-1])
        bm.faces.new(ring_b)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bm.to_mesh(me); bm.free()
    o = bpy.data.objects.new(name, me)
    bpy.context.scene.collection.objects.link(o)
    return dio.finish(o, color, mat=mat, bevel=0, smooth=False)


def flat_shapes(name, polys, y, color, mat='DIO_Solid'):
    """Flat convex pieces (lists of (x, z) points) in the plane at depth y, facing -y (towards the camera)."""
    me = bpy.data.meshes.new(name)
    bm = bmesh.new()
    for poly in polys:
        if len(poly) < 3:
            continue
        f = bm.faces.new([bm.verts.new((x, y, z)) for x, z in poly])
        f.normal_update()
        if f.normal.y > 0:
            f.normal_flip()
    bm.to_mesh(me); bm.free()
    o = bpy.data.objects.new(name, me)
    bpy.context.scene.collection.objects.link(o)
    return dio.finish(o, color, mat=mat, bevel=0, smooth=False)


def recycle_arrows(cx, cz, R):
    """The three chasing arrows of the recycling symbol as convex pieces (x, z), round a triangle of circumradius R:
    each arrow starts at a corner with a mitred end, runs along one side and ends in an arrowhead short of the next
    corner, where the next arrow starts."""
    V = [Vector((cx + R * math.cos(math.radians(a)), cz + R * math.sin(math.radians(a)))) for a in (90, 210, 330)]
    centre = Vector((cx, cz))
    w = R * 0.24
    polys = []
    for k in range(3):
        a, b = V[k], V[(k + 1) % 3]
        d = (b - a).normalized()
        n = Vector((-d.y, d.x))
        if n.dot(centre - a) < 0:
            n = -n                                    # towards the triangle's inside
        s_out, s_in = a + d * (R * 0.5), a + d * (R * 0.5 + w * 0.58) + n * w     # a mitred start (30 degrees)
        e_out, e_in = a + d * (R * 0.98), a + d * (R * 0.98) + n * w
        polys.append([tuple(s_out), tuple(e_out), tuple(e_in), tuple(s_in)])
        polys.append([tuple(e_out - n * (w * 0.5)), tuple(a + d * (R * 1.36) + n * (w * 0.5)), tuple(e_in + n * (w * 0.5))])
    return polys


def chute(name, path, width, wall, color, thick=0.025):
    """A slide's bed with two side walls, swept along a path of points (a U-shaped strip with a thickness). The path
    runs from the top to the bottom; the bed's middle follows it."""
    pts = [Vector(p) for p in path]
    me = bpy.data.meshes.new(name)
    bm = bmesh.new()
    rows = []
    for i, p in enumerate(pts):
        t = (pts[min(i + 1, len(pts) - 1)] - pts[max(i - 1, 0)]).normalized()
        side = t.cross(Vector((0, 0, 1))).normalized()
        upv = side.cross(t).normalized()
        hw = width / 2
        sec = [p - side * hw + upv * wall, p - side * hw, p + side * hw, p + side * hw + upv * wall]
        rows.append([bm.verts.new(v) for v in sec])
    for i in range(len(rows) - 1):
        for j in range(3):
            bm.faces.new([rows[i][j], rows[i + 1][j], rows[i + 1][j + 1], rows[i][j + 1]])
    bm.to_mesh(me); bm.free()
    o = bpy.data.objects.new(name, me)
    bpy.context.scene.collection.objects.link(o)
    s = o.modifiers.new('Thick', 'SOLIDIFY')
    s.thickness = thick
    s.offset = 0.0
    dio.select_only(o)
    bpy.ops.object.modifier_apply(modifier=s.name)
    return dio.finish(o, color, bevel=0, angle=50)


def helix(name, r, height, turns, wire, color, loc=(0, 0, 0)):
    """A coil spring standing on loc."""
    n = int(turns * 16)
    pts = [(loc[0] + math.cos(k / 16 * math.tau) * r, loc[1] + math.sin(k / 16 * math.tau) * r, loc[2] + height * k / n)
           for k in range(n + 1)]
    return T(name, pts, wire, color, sides=8)


# ---------------------------------------------------------------- the clean-up's things
def trash_bag(name, loc=(0, 0, 0), rot=0.0, size=0.34, color='#26282b', seed=1, slump=0.0, lying=False):
    """A tied rubbish bag: a full, creased body that narrows to a gathered neck, a knot and two or three ears.
    size is its widest radius; slump (0-1) makes it sag wider and lower; lying puts it on its side."""
    rnd = random.Random(seed)
    R, Hh = size, size * 1.9 * (1 - 0.28 * slump)
    prof = [(0.0, 0.5), (0.05, 0.8), (0.17, 0.97), (0.34, 1.0), (0.5, 0.9), (0.64, 0.7), (0.76, 0.44), (0.84, 0.26),
            (0.9, 0.17), (0.95, 0.19)]
    segs, folds, phase = 22, rnd.choice((6, 7, 8)), rnd.uniform(0, math.tau)
    lean = Vector((rnd.uniform(-1, 1), rnd.uniform(-1, 1), 0)) * (0.1 * R)
    me = bpy.data.meshes.new(name)
    bm = bmesh.new()
    rings = []
    for t, f in prof:
        f *= 1 + 0.22 * slump * (1 - t)
        crease = 0.02 + 0.2 * max(0.0, min(1.0, (t - 0.3) / 0.5)) ** 1.5
        centre = lean * (t * t)
        ring = []
        for k in range(segs):
            phi = k / segs * math.tau
            r = R * f * (1 + crease * math.sin(folds * phi + phase) + rnd.uniform(-0.035, 0.035))
            ring.append(bm.verts.new((centre.x + math.cos(phi) * r, centre.y + math.sin(phi) * r, t * Hh)))
        rings.append(ring)
    for i in range(len(rings) - 1):
        for k in range(segs):
            j = (k + 1) % segs
            bm.faces.new([rings[i][k], rings[i][j], rings[i + 1][j], rings[i + 1][k]])
    bot = bm.verts.new((0, 0, 0))
    top_c = lean + Vector((0, 0, 0.97 * Hh))
    top = bm.verts.new(top_c)
    for k in range(segs):
        j = (k + 1) % segs
        bm.faces.new([bot, rings[0][j], rings[0][k]])
        bm.faces.new([top, rings[-1][k], rings[-1][j]])
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bm.to_mesh(me); bm.free()
    body = bpy.data.objects.new(name + '_Body', me)
    bpy.context.scene.collection.objects.link(body)
    dio.finish(body, color, bevel=0, angle=75)
    p = [body, ball(name + '_Knot', 0.14 * R, tuple(top_c + Vector((0, 0, 0.02))), color, scale=(1.2, 1.0, 0.8), segs=12)]
    for k in range(rnd.choice((2, 3))):
        a = phase + k * 2.3
        tip = top_c + Vector((math.cos(a) * 0.3 * R, math.sin(a) * 0.3 * R, 0.33 * R))
        ear = dio.limb(name + f'_Ear{k}', tuple(top_c), tuple(tip), 0.07 * R, 0.13 * R, color, verts=8)
        p.append(ear)
    o = dio.assemble(p, name, loc, rot)
    if lying:
        o.rotation_euler = (math.radians(82), 0, rot)
        o.location = (loc[0], loc[1], loc[2] + R * 0.82)
    return o


def _mound_height(u):
    """A heap's height (0-1) at the fraction u of its radius: rounded on top, easing out to the ground."""
    return max(0.0, 1.0 - u * u) ** 1.3


def leaf_pile(name, loc=(0, 0, 0), r=0.9, h=0.4, seed=1, leaves=420, loose=90, squash=0.8):
    """A raked pile of dry leaves: a rounded heap (flat underneath, so it sits on the ground) covered in single leaves
    in several browns and yellows, with loose leaves on the ground round it. Returns (heap, leaves); the leaves are
    one mesh on DIO_Leaves (no ink, a little wind)."""
    rnd = random.Random(seed)
    x0, y0, z0 = loc
    rx, ry = r, r * squash
    me = bpy.data.meshes.new(name)
    bm = bmesh.new()
    segs, rings_n = 28, 7
    wob = [(rnd.uniform(0.04, 0.1), rnd.randrange(2, 6), rnd.uniform(0, math.tau)) for _ in range(3)]
    rings = []
    for i in range(1, rings_n + 1):
        u = i / rings_n
        ring = []
        for k in range(segs):
            phi = k / segs * math.tau
            edge = 1 + sum(a * math.sin(n * phi + ph) for a, n, ph in wob) * u       # an uneven outline
            lump = 1 + rnd.uniform(-0.1, 0.1) * (1 - u)
            ring.append(bm.verts.new((x0 + math.cos(phi) * u * rx * edge, y0 + math.sin(phi) * u * ry * edge,
                                      z0 + h * _mound_height(u) * lump)))
        rings.append(ring)
    top = bm.verts.new((x0, y0, z0 + h))
    bot = bm.verts.new((x0, y0, z0))
    for k in range(segs):
        j2 = (k + 1) % segs
        bm.faces.new([top, rings[0][k], rings[0][j2]])
        bm.faces.new([bot, rings[-1][j2], rings[-1][k]])
        for i in range(rings_n - 1):
            bm.faces.new([rings[i][k], rings[i + 1][k], rings[i + 1][j2], rings[i][j2]])
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bm.to_mesh(me); bm.free()
    mound = bpy.data.objects.new(name, me)
    bpy.context.scene.collection.objects.link(mound)
    dio.finish(mound, '#7d5630', bevel=0, angle=80)

    me = bpy.data.meshes.new(name + '_Leaves')
    bm = bmesh.new()
    cols = []
    palette = [dio.col(c) for c in LEAF_COLORS]
    for k in range(leaves + loose):
        on_pile = k < leaves
        a = rnd.uniform(0, math.tau)
        u = math.sqrt(rnd.random()) * 0.98 if on_pile else rnd.uniform(1.0, 1.7)
        px, py = x0 + math.cos(a) * u * rx, y0 + math.sin(a) * u * ry
        pz = z0 + (h * _mound_height(u) + rnd.uniform(0.01, 0.03) if on_pile else rnd.uniform(0.012, 0.03))
        ln = rnd.uniform(0.13, 0.22)
        w = ln * rnd.uniform(0.42, 0.58)
        yaw = rnd.uniform(0, math.tau)
        tilt = rnd.uniform(-0.55, 0.55) if on_pile else rnd.uniform(-0.15, 0.15)
        roll = rnd.uniform(-0.5, 0.5) if on_pile else rnd.uniform(-0.12, 0.12)
        local = [Vector((ln / 2, 0, 0)), Vector((0, w / 2, w * 0.18)), Vector((-ln / 2, 0, 0)), Vector((0, -w / 2, w * 0.18))]
        cy, sy, ct, st, cr, sr = math.cos(yaw), math.sin(yaw), math.cos(tilt), math.sin(tilt), math.cos(roll), math.sin(roll)
        pts = []
        for v in local:
            v = Vector((v.x, v.y * cr - v.z * sr, v.y * sr + v.z * cr))            # roll about the midrib
            v = Vector((v.x * ct - v.z * st, v.y, v.x * st + v.z * ct))            # tilt
            v = Vector((v.x * cy - v.y * sy, v.x * sy + v.y * cy, v.z))            # yaw
            pts.append(Vector((px, py, pz)) + v)
        c = palette[rnd.randrange(len(palette))]
        for order in ((0, 1, 2), (0, 2, 3), (2, 1, 0), (3, 2, 0)):                # both sides
            bm.faces.new([bm.verts.new(pts[i]) for i in order])
            cols.append(c)
    bm.to_mesh(me); bm.free()
    return mound, _finish_painted(me, name + '_Leaves', cols, 'DIO_Leaves')


def lidi_broom(name, length=1.45, seed=1):
    """A garden penyapu lidi built along +z from its origin: a wooden handle, a bundle of coconut-leaf sticks fanning
    out below two bindings. Place it with orient(); mark it with dio.mark_leaning() when it leans."""
    rnd = random.Random(seed)
    bind = length * 0.44
    p = [T(name + '_Handle', [(0, 0, bind - 0.06), (0, 0, length)], 0.014, '#a97d55'),
         ball(name + '_HandleEnd', 0.016, (0, 0, length), '#a97d55', segs=10)]
    runs = []
    for k in range(30):
        a = rnd.uniform(0, math.tau)
        spread = rnd.uniform(0.25, 1.0)
        runs.append(((math.cos(a) * 0.012, math.sin(a) * 0.012, bind + 0.05),
                     (math.cos(a) * 0.16 * spread, math.sin(a) * 0.06 * spread, rnd.uniform(0.0, 0.07)), 0.0045))
    p.append(sticks(name + '_Sticks', runs, '#c8a24f'))
    for z, rr in ((bind + 0.02, 0.02), (bind - 0.1, 0.034)):
        p.append(dio.torus(name + f'_Tie{z:.2f}', rr, 0.006, (0, 0, z), '#d0402f', rot=(0, 0, 0), segs=(14, 6)))
    return dio.assemble(p, name)


def leaf_rake(name, length=1.5, color='#7fae9e'):
    """A leaf rake built along +z from its origin (the tines' tips at z = 0): a wooden handle, a ferrule, and a fan
    of springy tines with bent tips held by a crossbar."""
    p = [T(name + '_Handle', [(0, 0, 0.3), (0, 0, length)], 0.013, '#c99a66'),
         ball(name + '_HandleEnd', 0.015, (0, 0, length), '#c99a66', segs=10),
         C(name + '_Ferrule', 0.018, 0.08, (0, 0, 0.33), STEEL, verts=12, bevel=0)]
    runs = []
    n = 13
    for k in range(n):
        f = (k / (n - 1) - 0.5) * 2
        mid = (f * 0.21, 0.0, 0.06)
        runs.append(((f * 0.015, 0, 0.31), mid, 0.0045))
        runs.append((mid, (f * 0.225, -0.035, 0.0), 0.0045))
    p.append(sticks(name + '_Tines', runs, color, sides=4))
    p.append(T(name + '_Brace', [(-0.125, 0, 0.165), (0.125, 0, 0.165)], 0.006, color))
    return dio.assemble(p, name)


def lean_against(obj, base, aim, lift=0.02):
    """Leans a +z-built tool (a broom, a rake) from base towards aim: a ray from the base finds the first surface on
    the way (the support), and the tool is turned to rest just above that point (it runs on past it when it is
    longer). Marked for dio.lean_report(). Prints a warning when there is nothing on the way."""
    base, aim = Vector(base), Vector(aim)
    bpy.context.view_layer.update()
    dg = bpy.context.evaluated_depsgraph_get()
    d = (aim - base).normalized()
    hit, loc, _n, _i, ob, _m = bpy.context.scene.ray_cast(dg, base + d * 0.3, d, distance=3.0)
    if not hit:
        print(f'WARNING {obj.name}: nothing to lean on towards {tuple(aim)}')
        loc = aim
    top = loc + Vector((0, 0, lift))
    orient(obj, base, top)
    dio.mark_leaning(obj, top)
    return obj


def lay_down(obj, a, b):
    """Lays a +z-built tool on the ground from a to b (both a few centimetres above it)."""
    return orient(obj, a, b)


def bag_heap(name, x, y, z, n, seed, colors=('#26282b', '#26282b', '#33363a')):
    """A heap of tied rubbish bags that lean on each other: different sizes, one or two slumped, one on its side."""
    rnd = random.Random(seed)
    out = []
    for k in range(n):
        a = k / n * math.tau + rnd.uniform(-0.4, 0.4)
        d = 0.0 if k == 0 else rnd.uniform(0.42, 0.56)
        size = rnd.uniform(0.27, 0.36) if k else 0.36
        out.append(trash_bag(f'{name}_{k}', (x + math.cos(a) * d, y + math.sin(a) * d * 0.8, z - 0.012), rot=rnd.uniform(0, 6.28),
                             size=size, color=colors[k % len(colors)], seed=seed * 13 + k,
                             slump=rnd.choice((0.0, 0.3, 0.7)), lying=(k == n - 1 and n > 3)))
    return out


def wheelbarrow(name, loc=(0, 0, 0), rot=0.0, color='#2f8a57', load=True, seed=5):
    """A garden wheelbarrow (kereta sorong): a tapered steel tray with a rolled rim, a pneumatic wheel on an axle, a
    tube frame from the handles under the tray to the axle, two legs with a brace, rubber grips, and (load) a heap of
    leaves in the tray. The wheel is at +x; 1.6 m long. Returns the barrow (and its leaves, if loaded)."""
    wheel = Vector((0.62, 0, 0.195))
    tray = H(name + '_Tray', (-0.3, 0.24, 0.2), (-0.42, 0.44, 0.33), 0.36, 0.66, color, bevel=0.03, segments=3)
    inner = H(name + '_TrayCut', (-0.27, 0.21, 0.17), (-0.395, 0.415, 0.305), 0.385, 0.7, color, bevel=0.02, segments=2)
    dio.cut(tray, inner)
    p = [tray]
    rim = dio.rounded([(-0.42, -0.33, 0.66), (0.44, -0.33, 0.66), (0.44, 0.33, 0.66), (-0.42, 0.33, 0.66),
                       (-0.42, -0.33, 0.66)], 0.06)
    p.append(T(name + '_Rim', rim, 0.013, '#256e46'))
    p.append(dio.torus(name + '_Tyre', 0.15, 0.045, tuple(wheel), '#262626', segs=dio._wheel_segs(32, 10)))
    p.append(C(name + '_WheelRim', 0.11, 0.06, tuple(wheel), '#d0402f', verts=20, rot=(math.pi / 2, 0, 0), bevel=0.008))
    p.append(C(name + '_Axle', 0.014, 0.2, tuple(wheel), STEEL, verts=10, rot=(math.pi / 2, 0, 0), bevel=0))
    for s in (-1, 1):
        p.append(T(name + f'_Frame{s}', [(-0.98, s * 0.3, 0.6), (-0.5, s * 0.275, 0.5), (-0.05, s * 0.2, 0.345),
                                         (0.4, s * 0.11, 0.26), (wheel.x, s * 0.085, wheel.z)], 0.016, STEEL, smooth=True))
        p.append(T(name + f'_Grip{s}', [(-1.0, s * 0.3, 0.604), (-0.86, s * 0.294, 0.576)], 0.021, '#2b2b2b'))
        p.append(T(name + f'_Leg{s}', [(-0.36, s * 0.26, 0.47), (-0.4, s * 0.275, 0.02)], 0.014, STEEL))
        p.append(B(name + f'_Foot{s}', (0.12, 0.04, 0.02), (-0.4, s * 0.275, 0.01), STEEL, bevel=0.004))
        p.append(T(name + f'_Stay{s}', [(0.36, s * 0.115, 0.27), (0.4, s * 0.2, 0.6)], 0.011, STEEL))
    p.append(T(name + '_LegBrace', [(-0.385, -0.268, 0.2), (-0.385, 0.268, 0.2)], 0.011, STEEL))
    barrow = dio.assemble(p, name, loc, rot)
    if not load:
        return barrow, None
    c, s = math.cos(rot), math.sin(rot)
    # the heap sits inside the tray (its flat underside 10 cm below the rim), a little rounder than the tray is wide
    mound, leaves = leaf_pile(name + '_Load', (loc[0], loc[1], loc[2] + 0.56), r=0.27, h=0.24, seed=seed, leaves=110, loose=0,
                              squash=0.85)
    return barrow, leaves


def banner(name, x0, x1, y, z0, z1, pole_h, ground, color='#2f8a57'):
    """A clean-up banner between two poles: the poles with base plates and caps, a cloth with a border, four eyelets
    tied to the poles with cords, and picture symbols (the recycling arrows, a broom, a leaf): no words. The cloth is
    Sway_<name>. The poles stand at x0 and x1 on `ground`."""
    w, h = x1 - x0 - 0.5, z1 - z0
    cx, cz = (x0 + x1) / 2, (z0 + z1) / 2
    for k, x in enumerate((x0, x1)):
        pole = [L(f'{name}_Pole{k}', [(0, 0), (0.035, 0), (0.03, pole_h), (0, pole_h)], '#c4ccd1', loc=(0, 0, 0), segs=14),
                L(f'{name}_PoleBase{k}', [(0, 0), (0.1, 0), (0.1, 0.02), (0.045, 0.06), (0, 0.06)], '#9aa5ad', segs=14),
                ball(f'{name}_PoleCap{k}', 0.04, (0, 0, pole_h), '#e8c35a', segs=12)]
        dio.mark_standing(dio.assemble(pole, f'{name}_Pole{k}', (x, y, ground)))
    cloth = [B(name + '_Cloth', (w, 0.012, h), (cx, y, cz), color, bevel=0, smooth=False),
             flat_shapes(name + '_Border', [[(cx - w / 2 + 0.04, z0 + 0.04), (cx + w / 2 - 0.04, z0 + 0.04), (cx + w / 2 - 0.04, z0 + 0.08), (cx - w / 2 + 0.04, z0 + 0.08)],
                                            [(cx - w / 2 + 0.04, z1 - 0.08), (cx + w / 2 - 0.04, z1 - 0.08), (cx + w / 2 - 0.04, z1 - 0.04), (cx - w / 2 + 0.04, z1 - 0.04)],
                                            [(cx - w / 2 + 0.04, z0 + 0.08), (cx - w / 2 + 0.08, z0 + 0.08), (cx - w / 2 + 0.08, z1 - 0.08), (cx - w / 2 + 0.04, z1 - 0.08)],
                                            [(cx + w / 2 - 0.08, z0 + 0.08), (cx + w / 2 - 0.04, z0 + 0.08), (cx + w / 2 - 0.04, z1 - 0.08), (cx + w / 2 - 0.08, z1 - 0.08)]],
                         y - 0.0085, '#f2c94c')]
    R = h * 0.27
    cloth.append(flat_shapes(name + '_Arrows', recycle_arrows(cx, cz - R * 0.12, R), y - 0.0085, '#f4f1ea'))
    # a broom on the left: a slanted handle and a fan of bristles
    bx, bz = cx - w * 0.3, cz
    hs = Vector((0.5, 0.86))                        # the handle's direction (up and to the right)
    hn = Vector((-hs.y, hs.x)) * 0.022
    a, b = Vector((bx, bz - 0.02)), Vector((bx, bz - 0.02)) + hs * (h * 0.42)
    broom = [[tuple(a - hn), tuple(a + hn), tuple(b + hn), tuple(b - hn)]]
    for k in range(5):
        f = (k - 2) * 0.055
        tip = a - hs * (h * 0.3) + Vector((-hs.y, hs.x)) * (f * 2.2)
        base_pt = a + Vector((-hs.y, hs.x)) * (f * 0.35)
        d = Vector((-hs.y, hs.x)) * 0.02
        broom.append([tuple(base_pt - d), tuple(base_pt + d), tuple(tip + d * 0.6), tuple(tip - d * 0.6)])
    cloth.append(flat_shapes(name + '_Broom', broom, y - 0.0085, '#f2c94c'))
    # a leaf on the right: two halves and a stalk
    lx, lz, ll = cx + w * 0.3, cz + 0.02, h * 0.3
    leaf = [[(lx - ll * 0.5, lz - ll * 0.35), (lx + ll * 0.05, lz - ll * 0.3), (lx + ll * 0.5, lz + ll * 0.4), (lx, lz + ll * 0.05)],
            [(lx - ll * 0.5, lz - ll * 0.35), (lx, lz + ll * 0.05), (lx + ll * 0.5, lz + ll * 0.4), (lx - ll * 0.3, lz + ll * 0.22)],
            [(lx - ll * 0.72, lz - ll * 0.52), (lx - ll * 0.68, lz - ll * 0.56), (lx - ll * 0.46, lz - ll * 0.36), (lx - ll * 0.5, lz - ll * 0.32)]]
    cloth.append(flat_shapes(name + '_Leaf', leaf, y - 0.0085, '#f4f1ea'))
    for sx, ex in ((-1, x0), (1, x1)):
        for ez in (z0 + 0.06, z1 - 0.06):
            corner = (cx + sx * (w / 2 - 0.05), y - 0.008, ez)
            cloth.append(dio.torus(f'{name}_Eyelet{sx}{ez:.2f}', 0.022, 0.006, corner, '#e8c35a', rot=(math.pi / 2, 0, 0), segs=(12, 6)))
            cloth.append(T(f'{name}_Cord{sx}{ez:.2f}', [(cx + sx * (w / 2 - 0.035), y, ez), (ex - sx * 0.028, y, ez)], 0.006, '#f4f1ea', sides=6))
    o = dio.join(cloth, 'Sway_' + name, apply=True)
    dio.set_origin(o, Vector((cx, y, z1)))
    return o


# ---------------------------------------------------------------- playground
def play_tower(name, loc=(0, 0, 0), rot=0.0, deck=1.25):
    """A play tower with a slide (10 Nov 2026: the first slide's tilt had the wrong sign, so its high end was in the
    air and its low end at the tower). Four posts, a deck, railings on the two sides, a pyramid roof on a frame, a
    ladder at the back (+y) joined to the deck, and a slide at the front (-y) built from its end points: from the
    deck's edge down to a flat run-out with a support. Stands on z = 0."""
    blue, yellow, red = '#2f62b8', '#f2c94c', '#d0543c'
    hs = 0.6                                         # half the tower's width
    p = []
    for sx in (-1, 1):
        for sy in (-1, 1):
            p.append(L(f'{name}_Post{sx}{sy}', [(0, 0), (0.05, 0), (0.05, deck + 1.25), (0, deck + 1.25)], blue,
                       loc=(sx * hs, sy * hs, 0), segs=12))
            p.append(L(f'{name}_PostFoot{sx}{sy}', [(0, 0), (0.085, 0), (0.085, 0.03), (0, 0.03)], DARK, loc=(sx * hs, sy * hs, 0), segs=12))
    p.append(B(name + '_Deck', (2 * hs + 0.1, 2 * hs + 0.1, 0.08), (0, 0, deck - 0.04), yellow, bevel=0.015))
    for sx in (-1, 1):                               # side railings: a top rail, a mid rail and bars
        for z in (deck + 0.75, deck + 0.4):
            p.append(T(f'{name}_Rail{sx}{z:.2f}', [(sx * hs, -hs, z), (sx * hs, hs, z)], 0.022, red))
        for k in range(5):
            y = -hs + 0.2 + k * 0.2
            p.append(T(f'{name}_Bar{sx}{k}', [(sx * hs, y, deck), (sx * hs, y, deck + 0.75)], 0.012, red, sides=8))
    for sy in (-1, 1):                               # a hand bar over the slide's top and over the ladder's top
        p.append(T(f'{name}_HandBar{sy}', [(-hs, sy * hs, deck + 0.9), (hs, sy * hs, deck + 0.9)], 0.02, yellow))
    p.append(B(name + '_RoofFrame', (2 * hs + 0.16, 2 * hs + 0.16, 0.07), (0, 0, deck + 1.25), blue, bevel=0.015))
    p.append(C(name + '_Roof', 1.0, 0.55, (0, 0, deck + 1.56), red, verts=4, r2=0.06, bevel=0.01, rot=(0, 0, math.radians(45)), smooth=False))
    p.append(ball(name + '_RoofBall', 0.07, (0, 0, deck + 1.86), yellow, segs=12))
    # the slide: from the deck's front edge down and out, then a flat run-out just above the ground
    y0 = -hs - 0.05
    path = [(0, y0 + 0.12, deck + 0.005), (0, y0 - 0.1, deck - 0.02), (0, y0 - 0.5, deck - 0.3), (0, y0 - 1.5, 0.52),
            (0, y0 - 1.95, 0.3), (0, y0 - 2.3, 0.25), (0, y0 - 2.75, 0.25)]
    p.append(chute(name + '_Slide', path, 0.56, 0.16, red))
    for sx in (-1, 1):                               # the run-out's support legs and the slide's side grips at the top
        p.append(T(f'{name}_SlideLeg{sx}', [(sx * 0.2, y0 - 2.45, 0.24), (sx * 0.24, y0 - 2.45, 0.0)], 0.02, blue))
        p.append(T(f'{name}_SlideGrip{sx}', [(sx * 0.28, y0 + 0.05, deck + 0.14), (sx * 0.28, y0 - 0.05, deck + 0.5),
                                             (sx * 0.28, y0 + 0.05, deck + 0.9)], 0.018, yellow, smooth=True))
    # the ladder at the back: two rails leaning from the ground to above the deck, rungs between them
    top_y, foot_y = hs + 0.05, hs + 0.6
    for sx in (-1, 1):
        p.append(T(f'{name}_LadderRail{sx}', [(sx * 0.26, foot_y, 0.0), (sx * 0.26, top_y, deck), (sx * 0.26, top_y - 0.02, deck + 0.55)],
                   0.022, yellow))
    n = 5
    for k in range(n):
        t = (k + 0.6) / (n + 0.2)
        p.append(T(f'{name}_Rung{k}', [(-0.26, foot_y + (top_y - foot_y) * t, deck * t), (0.26, foot_y + (top_y - foot_y) * t, deck * t)],
                   0.018, yellow))
    return dio.assemble(p, name, loc, rot)


def swing_set(name, loc=(0, 0, 0), rot=0.0, seats=2):
    """A swing frame: an A-frame at each end, a top bar, and seats hanging on chains (each seat is Sway_<name>_Seat<k>,
    its origin on the bar, so it swings). Returns [frame, seat, ...]."""
    blue = '#2f62b8'
    hw, top = 0.65 * seats + 0.25, 2.3
    p = []
    for sx in (-1, 1):
        for sy in (-1, 1):
            p.append(T(f'{name}_Leg{sx}{sy}', [(sx * hw, sy * 0.85, 0.0), (sx * (hw - 0.08), 0, top)], 0.035, blue))
            p.append(L(f'{name}_Foot{sx}{sy}', [(0, 0), (0.07, 0), (0.07, 0.03), (0, 0.03)], DARK, loc=(sx * hw, sy * 0.85, 0), segs=12))
        p.append(T(f'{name}_Tie{sx}', [(sx * (hw - 0.045), -0.37, 1.0), (sx * (hw - 0.045), 0.37, 1.0)], 0.022, blue))
    p.append(T(name + '_Bar', [(-hw + 0.02, 0, top), (hw - 0.02, 0, top)], 0.04, blue))
    frame = dio.mark_standing(dio.assemble(p, name, loc, rot))
    out = [frame]
    c, s = math.cos(rot), math.sin(rot)
    for k in range(seats):
        x = (k - (seats - 1) / 2) * 1.2
        sp = [B(f'{name}_SeatBoard{k}', (0.5, 0.2, 0.035), (x, 0, 0.5), '#f2c94c', bevel=0.012)]
        for sx in (-1, 1):
            sp.append(T(f'{name}_Chain{k}{sx}', [(x + sx * 0.22, 0, 0.51), (x + sx * 0.2, 0, top - 0.03)], 0.009, STEEL, sides=6))
            sp.append(dio.torus(f'{name}_Hook{k}{sx}', 0.03, 0.008, (x + sx * 0.2, 0, top - 0.04), STEEL, rot=(0, math.pi / 2, 0), segs=(12, 6)))
        seat = dio.join(sp, f'Sway_{name}_Seat{k}', apply=True)
        dio.set_origin(seat, Vector((x, 0, top)))
        seat.location = (loc[0] + x * c, loc[1] + x * s, loc[2] + top)
        seat.rotation_euler = (0, 0, rot)
        out.append(seat)
    return out


def spring_rider(name, loc=(0, 0, 0), rot=0.0, color='#2f8a57'):
    """A spring rider: a base plate, a coil spring, and a small moulded animal with a seat, a head, a handle bar
    through the head and foot pegs."""
    p = [L(name + '_Base', [(0, 0), (0.16, 0), (0.16, 0.025), (0, 0.025)], DARK, segs=16),
         helix(name + '_Spring', 0.075, 0.36, 5, 0.014, STEEL, (0, 0, 0.02)),
         L(name + '_SpringTop', [(0, 0.37), (0.1, 0.37), (0.1, 0.4), (0, 0.4)], DARK, segs=16),
         H(name + '_Body', (-0.36, 0.3, 0.1), (-0.3, 0.26, 0.08), 0.39, 0.62, color, bevel=0.07, soft=True),
         H(name + '_Seat', (-0.24, 0.04, 0.09), (-0.22, 0.02, 0.075), 0.6, 0.66, '#f2c94c', bevel=0.025, soft=True),
         ball(name + '_Head', 0.14, (0.3, 0, 0.72), color, scale=(1.15, 0.8, 1.0), segs=16),
         T(name + '_Neck', [(0.22, 0, 0.56), (0.3, 0, 0.7)], 0.07, color),
         T(name + '_HandleBar', [(0.26, -0.2, 0.76), (0.26, 0.2, 0.76)], 0.015, '#d0543c'),
         T(name + '_Pegs', [(-0.02, -0.19, 0.44), (-0.02, 0.19, 0.44)], 0.015, '#d0543c')]
    for sy in (-1, 1):
        p.append(ball(name + f'_Eye{sy}', 0.022, (0.39, sy * 0.075, 0.76), '#f7f4ec', segs=10))
    return dio.assemble(p, name, loc, rot)


def seesaw(name, loc=(0, 0, 0), rot=0.0):
    """A see-saw: a plank tilted on a central stand, a seat pad and a handle at each end."""
    p = [T(name + '_StandA', [(0, -0.2, 0.0), (0, 0, 0.5), (0, 0.2, 0.0)], 0.03, '#2f62b8'),
         T(name + '_Pivot', [(0, -0.14, 0.5), (0, 0.14, 0.5)], 0.028, DARK)]
    tilt = math.radians(11)
    half = 1.3
    a = Vector((-half * math.cos(tilt), 0, 0.52 - half * math.sin(tilt)))
    b = Vector((half * math.cos(tilt), 0, 0.52 + half * math.sin(tilt)))
    plank = B(name + '_Plank', (2 * half, 0.2, 0.05), (0, 0, 0.545), '#f2c94c', bevel=0.012)
    plank.rotation_euler = (0, -tilt, 0)
    p.append(plank)
    for k, end in enumerate((a, b)):
        s = -1 if k == 0 else 1
        up = Vector((-math.sin(tilt), 0, math.cos(tilt)))
        along = (b - a).normalized()
        seat_c = end - along * (s * 0.2) + up * 0.055
        pad = B(name + f'_Pad{k}', (0.3, 0.22, 0.03), tuple(seat_c), '#d0543c', bevel=0.012)
        pad.rotation_euler = (0, -tilt, 0)
        p.append(pad)
        h0 = end - along * (s * 0.48) + up * 0.04
        p.append(T(name + f'_Handle{k}', [tuple(h0 + Vector((0, -0.1, 0))), tuple(h0 + Vector((0, -0.1, 0)) + up * 0.22),
                                         tuple(h0 + Vector((0, 0.1, 0)) + up * 0.22), tuple(h0 + Vector((0, 0.1, 0)))], 0.014, '#2f62b8'))
    return dio.assemble(p, name, loc, rot)


# ---------------------------------------------------------------- street and house things
def council_bin(name, loc=(0, 0, 0), rot=0.0, color='#2f8a57'):
    """A household wheelie bin (tong sampah beroda) as put out at a gate: a tapered body with a rim, a lid with a
    front lip and a hinge bar, two wheels on an axle and a handle bar. 1.06 m tall; the handle is at +y (the back)."""
    p = [H(name + '_Body', (-0.22, 0.22, 0.25), (-0.27, 0.27, 0.32), 0.07, 0.94, color, bevel=0.03, segments=3)]
    p[0].location.y = 0.02
    p.append(H(name + '_Rim', (-0.285, 0.285, 0.335), (-0.285, 0.285, 0.335), 0.9, 0.95, color, yc=0.02, bevel=0.012))
    p.append(H(name + '_Lid', (-0.3, 0.3, 0.35), (-0.27, 0.27, 0.3), 0.95, 1.02, '#256e46' if color == '#2f8a57' else color, yc=0.01,
               bevel=0.02, segments=3))
    p.append(T(name + '_Handle', [(-0.22, 0.36, 0.97), (-0.22, 0.42, 1.0), (0.22, 0.42, 1.0), (0.22, 0.36, 0.97)], 0.014, DARK))
    p.append(T(name + '_Axle', [(-0.27, 0.27, 0.1), (0.27, 0.27, 0.1)], 0.012, STEEL))
    for sx in (-1, 1):
        p.append(C(name + f'_Wheel{sx}', 0.1, 0.045, (sx * 0.285, 0.27, 0.1), '#262626', verts=18, rot=(0, math.pi / 2, 0), bevel=0.01))
        p.append(C(name + f'_Hub{sx}', 0.04, 0.05, (sx * 0.287, 0.27, 0.1), STEEL, verts=10, rot=(0, math.pi / 2, 0), bevel=0))
    p.append(B(name + '_Foot', (0.3, 0.12, 0.07), (0, -0.14, 0.035), color, bevel=0.01))
    return dio.assemble(p, name, loc, rot)


def post_box(name, loc=(0, 0, 0), rot=0.0, color='#d0402f'):
    """A house letter box on a post: a box with a slot, a small roof and a newspaper tube under it. Faces -y."""
    p = [T(name + '_Post', [(0, 0, 0), (0, 0, 1.0)], 0.022, DARK),
         L(name + '_PostBase', [(0, 0), (0.07, 0), (0.07, 0.02), (0, 0.02)], DARK, segs=12),
         H(name + '_Box', (-0.15, 0.15, 0.09), (-0.15, 0.15, 0.09), 1.0, 1.2, color, bevel=0.015),
         H(name + '_Roof', (-0.18, 0.18, 0.12), (-0.16, 0.16, 0.03), 1.2, 1.27, DARK, bevel=0.008),
         B(name + '_Slot', (0.2, 0.006, 0.02), (0, -0.092, 1.15), '#1b1d1f', bevel=0),
         T(name + '_PaperTube', [(0, -0.09, 0.95), (0, 0.09, 0.95)], 0.045, '#c4ccd1')]
    return dio.assemble(p, name, loc, rot)


def clothes_rack(name, loc=(0, 0, 0), rot=0.0, seed=1):
    """A folding clothes rack (ampaian): two X-shaped ends, rails along the top, and a few towels and shirts hung
    over the rails."""
    rnd = random.Random(seed)
    alu = '#c4ccd1'
    p = []
    for sx in (-1, 1):
        p.append(T(f'{name}_X1{sx}', [(sx * 0.6, -0.3, 0.0), (sx * 0.6, 0.3, 1.0)], 0.012, alu))
        p.append(T(f'{name}_X2{sx}', [(sx * 0.6, 0.3, 0.0), (sx * 0.6, -0.3, 1.0)], 0.012, alu))
    ys = (-0.3, -0.1, 0.1, 0.3)
    for y in ys:
        z = 1.0 if abs(y) > 0.2 else 0.87
        p.append(T(f'{name}_Rail{y}', [(-0.62, y, z), (0.62, y, z)], 0.011, alu))
    for k, (y, x, w, c) in enumerate(((-0.3, -0.3, 0.42, '#f2d36b'), (-0.3, 0.28, 0.34, '#7fae9e'), (0.3, 0.0, 0.5, '#e98f7a'),
                                      (0.1, -0.25, 0.36, '#f7f4ec'), (-0.1, 0.3, 0.3, '#6f93a8'))):
        z = 1.0 if abs(y) > 0.2 else 0.87
        drop = rnd.uniform(0.3, 0.45)
        # a cloth folded over a rail: two hanging sides joined over the top
        for sy in (-1, 1):
            p.append(B(f'{name}_Cloth{k}{sy}', (w, 0.008, drop), (x, y + sy * 0.016, z - drop / 2 + 0.012), c, bevel=0.003))
        p.append(T(f'{name}_Fold{k}', [(x - w / 2, y, z + 0.012), (x + w / 2, y, z + 0.012)], 0.018, c, sides=8))
    return dio.assemble(p, name, loc, rot)


def sat_dish(name, loc=(0, 0, 0), rot=0.0):
    """A small satellite dish on a wall bracket: loc is the point on the wall (it faces -y, up and out)."""
    p = [B(name + '_Plate', (0.12, 0.02, 0.12), (0, -0.01, 0), '#9aa5ad', bevel=0.004),
         T(name + '_Arm', [(0, -0.02, 0), (0, -0.2, 0.0), (0, -0.26, 0.12)], 0.016, '#9aa5ad')]
    dish = L(name + '_Dish', dio.shell([(0, 0), (0.12, 0.012), (0.22, 0.045), (0.27, 0.075)], 0.008), '#e3e6e9', segs=28)
    dish.rotation_euler = (math.radians(-60), 0, 0)
    dish.location = (0, -0.28, 0.14)
    p.append(dish)
    p.append(T(name + '_Feed', [(0, -0.28, 0.14), (0, -0.52, 0.42)], 0.008, '#9aa5ad'))
    p.append(ball(name + '_Lnb', 0.03, (0, -0.52, 0.42), '#3a4148', segs=10))
    return dio.assemble(p, name, loc, rot)


def planter_box(name, loc=(0, 0, 0), rot=0.0, length=2.0, color='#cfc6b4', seed=1, flowers=True):
    """A long planter box with soil, a row of clipped shrubs and (flowers) small flowers between them. Returns the box
    (the shrubs are joined to it; they are DIO_Solid-coloured blobs so the whole planter is one object)."""
    rnd = random.Random(seed)
    p = [H(name + '_Box', (-length / 2, length / 2, 0.24), (-length / 2 - 0.02, length / 2 + 0.02, 0.26), 0.0, 0.42, color, bevel=0.02),
         B(name + '_Soil', (length - 0.1, 0.4, 0.03), (0, 0, 0.42), '#7a5a3f', bevel=0)]
    n = max(2, int(length / 0.5))
    for k in range(n):
        x = -length / 2 + (k + 0.5) * length / n
        p.append(dio.blob(f'{name}_Shrub{k}', 0.24, (x, 0, 0.6), '#4f9a52' if k % 2 else '#5aa848', subdiv=2, noise=0.16,
                          mat='DIO_Solid', seed=seed * 10 + k, scale=(1.05, 0.85, 0.9)))
        if flowers and k < n - 1:
            fx = x + length / n / 2
            for j in range(3):
                p.append(ball(f'{name}_Flower{k}{j}', 0.045, (fx + (j - 1) * 0.07, rnd.uniform(-0.1, 0.1), 0.47 + j % 2 * 0.02),
                              ('#e0729a', '#f2d36b', '#f08a5d')[(k + j) % 3], segs=8))
    return dio.assemble(p, name, loc, rot)


def handrail(name, a, b, height=0.9, posts=3, color='#9aa5ad'):
    """A stair or path handrail from a to b (points on the ground or the steps): posts with a top rail and a mid
    rail that follow the slope."""
    a, b = Vector(a), Vector(b)
    p = []
    upv = Vector((0, 0, 1))
    for k in range(posts):
        t = k / (posts - 1)
        base = a.lerp(b, t)
        p.append(T(f'{name}_Post{k}', [tuple(base), tuple(base + upv * height)], 0.02, color))
        p.append(L(f'{name}_Foot{k}', [(0, 0), (0.045, 0), (0.045, 0.015), (0, 0.015)], color, loc=tuple(base), segs=10))
    for z in (height, height * 0.5):
        p.append(T(f'{name}_Rail{z:.2f}', [tuple(a + upv * z), tuple(b + upv * z)], 0.022 if z == height else 0.014, color))
    return dio.join(p, name, apply=True)


def bunting(name, a, b, sag=0.25, flags=10, colors=('#d0402f', '#f2c94c', '#2f62b8', '#2f8a57')):
    """A string of triangular flags from a to b, sagging in the middle (Sway_<name>, its origin at a)."""
    a, b = Vector(a), Vector(b)
    pts = []
    n = flags * 2
    for k in range(n + 1):
        t = k / n
        pts.append(a.lerp(b, t) - Vector((0, 0, sag * 4 * t * (1 - t))))
    parts = [T(name + '_String', [tuple(p) for p in pts], 0.006, '#f4f1ea', sides=6)]
    along = (b - a).normalized()
    side = Vector((0, 0, 1)).cross(along).normalized()
    me = bpy.data.meshes.new(name + '_Flags')
    bm = bmesh.new()
    cols = []
    for k in range(flags):
        p0, p1 = pts[2 * k] + (pts[2 * k + 1] - pts[2 * k]) * 0.3, pts[2 * k + 2] - (pts[2 * k + 2] - pts[2 * k + 1]) * 0.3
        tip = (p0 + p1) / 2 - Vector((0, 0, (p1 - p0).length * 1.25))
        c = dio.col(colors[k % len(colors)])
        for order in ((p0, p1, tip), (p1, p0, tip)):
            bm.faces.new([bm.verts.new(v + side * (0.002 if order[0] is p0 else -0.002)) for v in order])
            cols.append(c)
    bm.to_mesh(me); bm.free()
    parts.append(_finish_painted(me, name + '_Flags', cols, 'DIO_Solid'))
    o = dio.join(parts, 'Sway_' + name, apply=True)
    dio.set_origin(o, a)
    return o


def tree_pit(name, x, y, z, size=1.5, grate=True):
    """A street tree's pit: a kerb frame round a square of soil, with (grate) four iron grate bars each side of the
    trunk. z is the pavement's top."""
    hs = size / 2
    p = [B(name + '_Soil', (size - 0.16, size - 0.16, 0.05), (x, y, z + 0.012), '#6f5238', bevel=0)]
    for nm, sx, sy, cxo, cyo in (('L', 0.1, size, -hs + 0.05, 0), ('R', 0.1, size, hs - 0.05, 0),
                                 ('F', size - 0.2, 0.1, 0, -hs + 0.05), ('B', size - 0.2, 0.1, 0, hs - 0.05)):
        p.append(B(f'{name}_Kerb{nm}', (sx, sy, 0.1), (x + cxo, y + cyo, z + 0.03), '#b9b2a4', bevel=0.012))
    if grate:
        for k in range(4):
            for s in (-1, 1):
                p.append(B(f'{name}_Grate{k}{s}', (size - 0.24, 0.035, 0.02), (x, y + s * (0.3 + k * 0.1), z + 0.045), '#3a4148', bevel=0))
    return dio.join(p, name, apply=True)


def recycle_sign(name, loc=(0, 0, 0), rot=0.0, height=2.5):
    """A recycling-point sign (v2, 10 Nov 2026: the first was a plain green board with a small tick). A round post on
    a base plate with a cap, two clamps, a rounded board with a white border, the three chasing arrows in white, and
    a strip in the four bin colours (blue, orange, brown, grey) under them. No words. Faces -y."""
    bw, bh = 1.0, 1.15
    zc = height - bh / 2
    p = [L(name + '_Post', [(0, 0), (0.035, 0), (0.035, height + 0.06), (0, height + 0.06)], '#8a949c', segs=16),
         L(name + '_Base', [(0, 0), (0.14, 0), (0.14, 0.025), (0.05, 0.07), (0, 0.07)], '#6b747b', segs=16),
         ball(name + '_Cap', 0.045, (0, 0, height + 0.06), '#6b747b', segs=12),
         H(name + '_Board', (-bw / 2, bw / 2, 0.012), (-bw / 2, bw / 2, 0.012), zc - bh / 2, zc + bh / 2, '#1f7a4c', yc=-0.05,
           bevel=0.01, segments=2),
         H(name + '_BoardBack', (-bw / 2 + 0.03, bw / 2 - 0.03, 0.004), (-bw / 2 + 0.03, bw / 2 - 0.03, 0.004), zc - bh / 2 + 0.03,
           zc + bh / 2 - 0.03, '#17603b', yc=-0.034, bevel=0)]
    for z in (zc - 0.3, zc + 0.3):
        p.append(B(name + f'_Clamp{z:.2f}', (0.12, 0.06, 0.05), (0, -0.01, z), '#6b747b', bevel=0.006))
    yf = -0.0625
    m, t = 0.045, 0.03                                   # the white border: margin and thickness
    x0, x1, z0, z1 = -bw / 2 + m, bw / 2 - m, zc - bh / 2 + m, zc + bh / 2 - m
    p.append(flat_shapes(name + '_Border', [[(x0, z0), (x1, z0), (x1, z0 + t), (x0, z0 + t)], [(x0, z1 - t), (x1, z1 - t), (x1, z1), (x0, z1)],
                                            [(x0, z0 + t), (x0 + t, z0 + t), (x0 + t, z1 - t), (x0, z1 - t)],
                                            [(x1 - t, z0 + t), (x1, z0 + t), (x1, z1 - t), (x1 - t, z1 - t)]], yf, '#f4f1ea'))
    p.append(flat_shapes(name + '_Arrows', recycle_arrows(0, zc + 0.13, 0.27), yf, '#f4f1ea'))
    sw = (bw - 2 * m - 2 * t - 0.08) / 4
    for k, c in enumerate(('#2f7fd6', '#f08a3d', '#a8764f', '#8d949b')):
        xa = x0 + t + 0.04 + k * sw
        p.append(flat_shapes(name + f'_Bin{k}', [[(xa + 0.02, z0 + t + 0.05), (xa + sw - 0.02, z0 + t + 0.05),
                                                  (xa + sw - 0.02, z0 + t + 0.2), (xa + 0.02, z0 + t + 0.2)]], yf, c))
    return dio.assemble(p, name, loc, rot)


def utility_pole(name, loc=(0, 0, 0), height=7.5):
    """A concrete street pole with a cross-arm and three insulators (wires are strung between poles by wire())."""
    p = [L(name + '_Pole', [(0, 0), (0.14, 0), (0.09, height), (0, height)], '#b9b2a4', segs=12),
         B(name + '_Arm', (1.4, 0.08, 0.08), (0, 0, height - 0.5), '#8a8378', bevel=0.01)]
    for x in (-0.6, 0, 0.6):
        p.append(L(name + f'_Ins{x}', [(0, 0), (0.035, 0), (0.045, 0.05), (0.03, 0.1), (0, 0.1)], '#e3e6e9',
                   loc=(x, 0, height - 0.46), segs=10))
    return dio.mark_standing(dio.assemble(p, name, loc))


def wire(name, a, b, sag=0.5, color='#2b2b2b'):
    """A sagging wire from a to b."""
    a, b = Vector(a), Vector(b)
    pts = [tuple(a.lerp(b, k / 10) - Vector((0, 0, sag * 4 * (k / 10) * (1 - k / 10)))) for k in range(11)]
    return T(name, pts, 0.012, color, sides=4, caps=False)
