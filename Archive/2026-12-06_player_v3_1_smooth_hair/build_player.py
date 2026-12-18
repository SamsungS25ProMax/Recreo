"""Recreo player character (walkable town, 28 Nov 2026; reworked 3-4 Dec 2026): a young adult built from parts with the
diorama kit, so it matches the town's look (vertex colours, DIO_Solid -> Recreo/3D/Diorama in Unity).

3 Dec 2026 (v2), after the developer: "give a proper hair and less blocky body, arm should be longer, like normal
human. Give the player an vertical oval eye instead of black dot" (no imported asset): a turned (lathe) torso, longer
arms and legs, forty separate locks of hair, brows, a smile and eye catchlights. Its hair and face were turned down
("Too ugly. Remove that shine in the eyes, eyebrows and the mouth, keep near similar to the original version, the hair
too"; "Fix the hair, there's so many problem"). v2 is in Archive/2026-12-03_player_v2_locks/, v1 in
Archive/2026-12-03_player_v1/.

4 Dec 2026 (v3), after the developer's look at v2 in the game:
- the hair: one smooth shell like the first version's (a dome with a fringe swept to the figure's right, fuller at the
  back), its edge a smooth curve that tucks into the scalp: no locks, no stepped cut over the ears;
- the face: the vertical oval eyes only (no catchlight, brows or mouth), a small nose and ears;
- the shoulders: the T-shirt's shoulder line runs into the sleeves without a dip;
- the backpack's straps: flat bands over the shoulders, down the chest (with a buckle) and under the arms into the
  bag's lower corners ("Shoulder and the bag strap doesnt connect all the way");
- the arms and legs: one smooth shape each from inside the sleeve or hips to the fingertips or the cuff, so no rings show
  at the elbows and wrists; the hands: simple, flatter mittens with the fingers a little curled and a thumb ("don't make
  it detailed but tweak it");
- the shoes: trainers (a white upper with a toe cap, a green heel tab and laces, on a two-tone sole with a toe spring)
  instead of a ball on a plate ("Shoes also look wrong");
- the back: a rounded backpack (a domed front, a zip round its top with a puller, a front pocket with its own zip, a
  darker base, a carry loop); the jeans' seat shaped by two rounded halves instead of a notch ("Back doesn't look too
  detailed and his butt look off").

6 Dec 2026 (v3.1), after the developer's look at the island: the jeans' seat is flat ("remove those circle butt please.
Let it stay flat"): the two rounded halves are removed, and the hips' underside curves down between the thighs
(PELVIS) instead of the flat disc that showed as a shelf without them; the separate crotch fill is no longer needed.
v3 with the halves is in Archive/2026-12-06_player_v3_round_seat/.
Built with Blender 5.2.5 (the project's Blender since 6 Dec 2026).

Parts are separate objects so Unity can swing them while walking (CharacterWalkMotion); names and pivots unchanged:
    Player_Body  origin at the feet (0, 0, 0)
    Player_ArmL / Player_ArmR  origin at the shoulder
    Player_LegL / Player_LegR  origin at the hip joint
The figure faces -Y in Blender (eyes at -Y, backpack at +Y). Height about 1.62 m to the top of the hair.

Run in Blender through the MCP:
    exec(open(r"D:/Recreo/Recreo/BlenderSource/Characters/build_player.py", encoding="utf-8").read())
or headless (build, save Character_Player.blend, export, optional review renders):
    blender -b --factory-startup --python-exit-code 1 -P build_player.py -- --headless [--pieces] [--shots DIR]
export_player() writes Assets/_Project/Art/Models/Characters/PH_Character_Player.fbx (a placeholder: ASSET_TRACKER.md).
"""
import importlib.util, sys, os, math
import bpy, bmesh
from mathutils import Vector

spec = importlib.util.spec_from_file_location("dio", r"D:/Recreo/Recreo/BlenderSource/Dioramas/dio_kit.py")
dio = importlib.util.module_from_spec(spec); sys.modules["dio"] = dio; spec.loader.exec_module(dio)

HERE = r"D:/Recreo/Recreo/BlenderSource/Characters"
SHIRT = '#3f9a5c'    # Recreo green T-shirt
JEANS = '#3b5a86'
SKIN = '#c68a5e'
HAIR = '#2b2320'
HAIR_TOP = '#3a2e28'
SHOE = '#ecebe6'
SHOE_CAP = '#d6d3cb'
MIDSOLE = '#f4f2ec'
OUTSOLE = '#4b4f55'
LACE = '#c4bfb4'
PACK = '#c8453b'
PACK_BASE = '#8f2f29'
STRAP = '#9e3530'
METAL = '#3b3d40'     # zips and the buckles
PULLER = '#c9c9c9'
EYE = '#1d1b1a'

HEAD_C = Vector((0.0, 0.0, 1.42))
HEAD_R = Vector((0.158, 0.152, 0.172))   # half widths: across, front to back, up

# the T-shirt and the jeans' waist, turned round the body's axis: (radius, height); squashed front to back. The top
# (4 Dec) slopes from the neck to the shoulder balls so the shoulder line meets the sleeves without a dip.
TORSO = [(0.0, 0.745), (0.17, 0.745), (0.174, 0.755), (0.172, 0.78), (0.162, 0.86), (0.158, 0.92), (0.168, 1.0),
         (0.176, 1.07), (0.18, 1.11), (0.177, 1.15), (0.168, 1.178), (0.148, 1.198), (0.118, 1.212), (0.085, 1.222),
         (0.06, 1.226), (0.0, 1.23)]
TORSO_DEPTH = 0.62
# The hips' underside (6 Dec 2026) curves down between the thighs to 0.615 m instead of a flat disc at 0.67 m, whose
# edge showed as a dark shelf between the legs once the seat's rounded halves were removed.
PELVIS = [(0.0, 0.615), (0.05, 0.62), (0.09, 0.634), (0.12, 0.654), (0.145, 0.68), (0.158, 0.71), (0.163, 0.74),
          (0.162, 0.79), (0.0, 0.79)]

# the hair's edge round the head: (azimuth, elevation) in degrees; azimuth 0 = the face, 90 = the figure's left (+X),
# elevation 0 = the eyes' level. Low over the figure's right brow, higher on its left (a side-swept fringe), above the
# ears, down to the nape.
HAIRLINE = [(-180, -38), (-150, -30), (-120, -4), (-100, 10), (-84, 14), (-68, 19), (-50, 22), (-32, 19), (-14, 21),
            (4, 24), (22, 27), (40, 29), (58, 26), (76, 19), (90, 14), (104, 10), (122, -4), (152, -30)]


def lin(h):
    return dio.col(h)


def mix(a, b, t):
    t = max(0.0, min(1.0, t))
    return tuple(a[i] + (b[i] - a[i]) * t for i in range(4))


def sgnpow(v, e):
    return math.copysign(abs(v) ** e, v)


def smooth01(t):
    t = max(0.0, min(1.0, t))
    return t * t * (3 - 2 * t)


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
    """The shirt's surface in front (side -1) or behind (+1) at (x, z), plus `out`; 0 for side 0."""
    r = torso_radius(z)
    return side * (TORSO_DEPTH * math.sqrt(max(r * r - x * x, 0.0)) + out)


def torso_normal(p):
    """The T-shirt's outward normal at p (the gradient of its squashed, turned shape)."""
    rho = math.hypot(p.x, p.y / TORSO_DEPTH) or 1e-6
    dz = 0.002
    dr = (torso_radius(p.z + dz) - torso_radius(p.z - dz)) / (2 * dz)
    return Vector((p.x / rho, p.y / (TORSO_DEPTH ** 2 * rho), -dr)).normalized()


def on_shirt(x, z, side, out=0.0):
    """A point on the T-shirt at x across and height z, behind (side +1), in front (-1) or on top (0), `out` off it."""
    p = Vector((x, torso_y(x, z, side), z))
    return p + torso_normal(p) * out


def around_shirt(theta, z, sx, out=0.0):
    """A point on the T-shirt at height z, theta degrees round from the front centre towards the figure's side sx."""
    r = torso_radius(z)
    t = math.radians(theta)
    p = Vector((sx * r * math.sin(t), -TORSO_DEPTH * r * math.cos(t), z))
    return p + torso_normal(p) * out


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


def closed_normals(o):
    """Point every face of a closed mesh outwards."""
    bm = bmesh.new()
    bm.from_mesh(o.data)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bm.to_mesh(o.data)
    bm.free()
    o.data.update()
    return o


def colours(colour, verts):
    if callable(colour):
        return [colour(Vector(v)) for v in verts]
    return [lin(colour)] * len(verts)


# ------------------------------------------------------------------------------------------------ shapes
def sphere_mesh(name, nu, nv, point, colour):
    """A closed mesh laid out like a sphere: point(u, v) with u from one pole (0) to the other (1) and v once round
    (0 .. 1). colour is a hex string or colour(p) -> RGBA."""
    verts = [point(0.0, 0.0)]
    for i in range(1, nu):
        for j in range(nv):
            verts.append(point(i / nu, j / nv))
    verts.append(point(1.0, 0.0))
    bot, top = 0, len(verts) - 1
    ring = lambda i, j: 1 + (i - 1) * nv + (j % nv)
    faces = []
    for j in range(nv):
        faces.append((bot, ring(1, j + 1), ring(1, j)))
        faces.append((top, ring(nu - 1, j), ring(nu - 1, j + 1)))
    for i in range(1, nu - 1):
        for j in range(nv):
            faces.append((ring(i, j), ring(i, j + 1), ring(i + 1, j + 1), ring(i + 1, j)))
    return closed_normals(coloured_mesh(name, verts, faces, colours(colour, verts)))


def se_point(r, e1, e2, lat, a):
    """A superellipsoid's surface: e near 0.3 = a rounded box, 1 = an ellipsoid; e1 top to bottom, e2 round."""
    ring = sgnpow(math.cos(lat), e1)
    return Vector((r.x * ring * sgnpow(math.cos(a), e2), r.y * ring * sgnpow(math.sin(a), e2),
                   r.z * sgnpow(math.sin(lat), e1)))


def se_value(q, r, e1, e2):
    a = (abs(q.x / r.x) ** (2 / e2) + abs(q.y / r.y) ** (2 / e2)) ** (e2 / e1)
    return a + abs(q.z / r.z) ** (2 / e1) - 1.0


def se_hit(origin, d, r, e1, e2, far=0.5):
    """Where a ray from a point inside the superellipsoid leaves it (local coordinates)."""
    lo, hi = 0.0, far
    for _ in range(40):
        m = (lo + hi) / 2
        if se_value(origin + d * m, r, e1, e2) < 0:
            lo = m
        else:
            hi = m
    return origin + d * lo


def superellipsoid(name, c, r, e1, e2, colour, nu=24, nv=32, shape=None):
    c, r = Vector(c), Vector(r)

    def point(u, v):
        q = se_point(r, e1, e2, -math.pi / 2 + math.pi * u, math.tau * v)
        return c + (shape(q) if shape else q)
    col = (lambda p: colour(p - c)) if callable(colour) else colour
    return sphere_mesh(name, nu, nv, point, col)


def catmull(pts, steps):
    """A smooth curve through pts (Catmull-Rom), `steps` pieces between each pair: [(point, s)], s = 0 .. len - 1."""
    pts = [Vector(p) for p in pts]
    ext = [pts[0] * 2 - pts[1]] + pts + [pts[-1] * 2 - pts[-2]]
    out = []
    for k in range(len(pts) - 1):
        p0, p1, p2, p3 = ext[k], ext[k + 1], ext[k + 2], ext[k + 3]
        for i in range(steps):
            t = i / steps
            out.append((0.5 * (2 * p1 + (-p0 + p2) * t + (2 * p0 - 5 * p1 + 4 * p2 - p3) * t * t
                               + (-p0 + 3 * p1 - 3 * p2 + p3) * t ** 3), k + t))
    out.append((pts[-1], len(pts) - 1.0))
    return out


def loft(name, pts, radii, colour, sides=16, steps=4, across=None, caps=(0.6, 0.6)):
    """A smooth tube through pts with an oval section: radii[k] is r or (ra, rb) at each point, ra along `across`
    (default the world's x, made square to the tube), rb square to both. caps: how far each rounded end bulges, as a
    share of its smaller radius (0 = flat). One closed mesh: an arm or a leg shows no rings at its joints."""
    path = catmull(pts, steps)
    rr = [(r, r) if isinstance(r, (int, float)) else tuple(r) for r in radii]

    def radius_at(s):
        k = min(int(s), len(rr) - 2)
        t = smooth01(s - k)
        return tuple(rr[k][i] + (rr[k + 1][i] - rr[k][i]) * t for i in range(2))
    n = len(path)
    rings = []
    for i, (p, s) in enumerate(path):
        T = (path[min(i + 1, n - 1)][0] - path[max(i - 1, 0)][0]).normalized()
        hint = across(p, T) if across else Vector((1.0, 0.0, 0.0))
        A = hint - T * hint.dot(T)
        if A.length < 1e-6:
            A = Vector((0.0, 1.0, 0.0)) - T * T.y
        A.normalize()
        B = T.cross(A).normalized()
        rings.append((p, T, A, B) + radius_at(s))
    specs = []
    p, T, A, B, ra, rb = rings[0]
    rc0 = caps[0] * min(ra, rb)
    for jj in (3, 2, 1):
        ph = jj / 4 * math.pi / 2
        specs.append((p - T * (math.sin(ph) * rc0), A, B, ra * math.cos(ph), rb * math.cos(ph)))
    specs += [(p, A, B, ra, rb) for (p, T, A, B, ra, rb) in rings]
    p, T, A, B, ra, rb = rings[-1]
    rc1 = caps[1] * min(ra, rb)
    for jj in (1, 2, 3):
        ph = jj / 4 * math.pi / 2
        specs.append((p + T * (math.sin(ph) * rc1), A, B, ra * math.cos(ph), rb * math.cos(ph)))
    verts = [rings[0][0] - rings[0][1] * rc0]
    for (c, A, B, ra, rb) in specs:
        for j in range(sides):
            ang = j / sides * math.tau
            verts.append(c + A * (math.cos(ang) * ra) + B * (math.sin(ang) * rb))
    verts.append(rings[-1][0] + rings[-1][1] * rc1)
    m = len(specs)
    idx = lambda i, j: 1 + i * sides + (j % sides)
    faces = [(0, idx(0, j + 1), idx(0, j)) for j in range(sides)]
    for i in range(m - 1):
        for j in range(sides):
            faces.append((idx(i, j), idx(i, j + 1), idx(i + 1, j + 1), idx(i + 1, j)))
    last = len(verts) - 1
    faces += [(last, idx(m - 1, j), idx(m - 1, j + 1)) for j in range(sides)]
    return closed_normals(coloured_mesh(name, verts, faces, colours(colour, verts)))


# ------------------------------------------------------------------------------------------------ hair
def hairline(az):
    """The hair's edge (degrees above the eyes' level) at azimuth az: a smooth closed curve through HAIRLINE, with a
    few soft waves along the fringe so it reads as hair, not a helmet."""
    az = (az + 180.0) % 360.0 - 180.0
    pts, n = HAIRLINE, len(HAIRLINE)
    el = pts[0][1]
    for i in range(n):
        a0 = pts[i][0]
        a1 = pts[i + 1][0] if i + 1 < n else pts[0][0] + 360.0
        if a0 <= az < a1:
            t = (az - a0) / (a1 - a0)
            p0, p1, p2, p3 = (pts[(i + k) % n][1] for k in (-1, 0, 1, 2))
            el = 0.5 * (2 * p1 + (-p0 + p2) * t + (2 * p0 - 5 * p1 + 4 * p2 - p3) * t * t
                        + (-p0 + 3 * p1 - 3 * p2 + p3) * t ** 3)
            break
    if abs(az) < 55:
        el -= 2.2 * (0.5 + 0.5 * math.cos(math.tau * (az + 3) / 15.0)) * math.cos(math.radians(az * 90 / 55)) ** 2
    return el


def hair_edge(az):
    return 0.008 + 0.004 * max(0.0, math.cos(math.radians(az)))   # the fringe's edge a little thicker


def hair_out(az, el, h):
    """How far the hair stands off the scalp: fuller on top and at the back, thinning to its edge near the hairline."""
    a, e = math.radians(az), math.radians(el)
    front, back = max(0.0, math.cos(a)), max(0.0, -math.cos(a))
    full = 0.016 + 0.012 * max(0.0, math.sin(e)) + (0.012 * back + 0.006 * front) * math.cos(e)
    edge = hair_edge(az)
    return edge + (full - edge) * smooth01((el - h) / 16.0)


def hair_shell(na=64, rows=18):
    """One smooth shell over the skull (the first version's dome and fringe, refined): rows from the crown down to
    the hairline, then a rounded edge that tucks into the scalp, so the cut never shows as steps or a gap."""
    verts = [head_point(Vector((0, 0, 1)), hair_out(0, 90, 0))[0]]
    cols = [lin(HAIR_TOP)]
    roll = ((1.3, 0.78), (0.5, 0.45), (0.0, 0.18), (-0.6, -0.45))   # (degrees above the hairline, share of the edge)
    nring = rows + len(roll)
    for r in range(1, nring + 1):
        for j in range(na):
            az = j * 360.0 / na
            h = hairline(az)
            if r <= rows:
                el = 90.0 - (90.0 - (h + 2.5)) * (r / rows) ** 0.9
                out = hair_out(az, el, h)
            else:
                dh, share = roll[r - rows - 1]
                el, out = h + dh, hair_edge(az) * share
            verts.append(head_point(direction(az, el), out)[0])
            cols.append(mix(lin(HAIR), lin(HAIR_TOP), 0.8 * max(0.0, math.sin(math.radians(el))) ** 2))
    idx = lambda r, j: 1 + (r - 1) * na + (j % na)
    faces = [(0, idx(1, j), idx(1, j + 1)) for j in range(na)]
    for r in range(1, nring):
        for j in range(na):
            faces.append((idx(r, j + 1), idx(r, j), idx(r + 1, j), idx(r + 1, j + 1)))
    o = coloured_mesh('hair', verts, faces, cols)
    me = o.data
    if sum((p.center - HEAD_C).dot(p.normal) for p in me.polygons) < 0:   # an open shell: faces out from the head
        bm = bmesh.new()
        bm.from_mesh(me)
        bmesh.ops.reverse_faces(bm, faces=bm.faces)
        bm.to_mesh(me)
        bm.free()
        me.update()
    return o


# ------------------------------------------------------------------------------------------------ face
def face_parts():
    """Vertical oval eyes (plain, as the developer asked: no catchlight, brows or mouth), ears and a small nose."""
    parts = []
    for side, sx in (('L', 1), ('R', -1)):
        x = 0.055 * sx
        parts.append(dio.ball('eye' + side, 0.02, (x, head_y(x, 0.0) + 0.003, HEAD_C.z), EYE, scale=(0.8, 0.45, 1.45),
                              segs=20))
        parts.append(dio.ball('ear' + side, 0.04, (sx * (HEAD_R.x - 0.006), 0.012, HEAD_C.z - 0.012), SKIN,
                              scale=(0.38, 0.62, 1.0), segs=16))
    parts.append(dio.ball('nose', 0.016, (0.0, head_y(0.0, -0.032) + 0.005, HEAD_C.z - 0.032), SKIN,
                          scale=(1.0, 0.8, 1.1), segs=14))
    return parts


# ------------------------------------------------------------------------------------------------ backpack
PACK_C = Vector((0.0, torso_y(0.0, 0.99, 1) + 0.062, 1.0))
PACK_R = Vector((0.135, 0.06, 0.165))
PACK_E = (0.3, 0.35)
POCKET_C = PACK_C + Vector((0.0, 0.065, -0.09))
POCKET_R = Vector((0.1, 0.034, 0.068))
POCKET_E = (0.4, 0.4)


def pack_shape(q):
    """The bag's outer face domed out (its face against the back stays flat)."""
    if q.y > 0:
        k = max(0.0, 1 - (q.x / PACK_R.x) ** 2) * max(0.0, 1 - (q.z / PACK_R.z) ** 2)
        q = Vector((q.x, q.y * (1 + 0.35 * k), q.z))
    return q


def zip_line(name, c, r, e, origin, a0, a1, count, shape=None):
    """A zip: a thin dark tube on a superellipsoid's surface, round its outline from a0 to a1 degrees (0 = up)."""
    pts = []
    for k in range(count):
        a = math.radians(a0 + (a1 - a0) * k / (count - 1))
        q = se_hit(Vector(origin), Vector((math.sin(a), 0.0, math.cos(a))), r, e[0], e[1])
        pts.append(c + (shape(q) if shape else q))
    return loft(name, pts, [0.0042] * len(pts), METAL, sides=6, steps=2, caps=(0.5, 0.5)), pts


def backpack():
    parts = [superellipsoid('pack', PACK_C, PACK_R, PACK_E[0], PACK_E[1],
                            lambda q: lin(PACK_BASE) if q.z < -0.125 else lin(PACK), nu=22, nv=30, shape=pack_shape),
             superellipsoid('pack_pocket', POCKET_C, POCKET_R, POCKET_E[0], POCKET_E[1], PACK, nu=14, nv=24)]
    z1, p1 = zip_line('pack_zip', PACK_C, PACK_R, PACK_E, (0, 0.028, 0), -110, 110, 19, shape=pack_shape)
    z2, p2 = zip_line('pocket_zip', POCKET_C, POCKET_R, POCKET_E, (0, 0.012, 0), -75, 75, 11)
    parts += [z1, z2,
              dio.box('pack_puller', (0.006, 0.004, 0.022), p1[-1] + Vector((0.004, 0.0, -0.012)), PULLER, bevel=0.0015),
              dio.box('pocket_puller', (0.006, 0.004, 0.02), p2[-1] + Vector((0.003, 0.004, -0.01)), PULLER,
                      bevel=0.0015),
              dio.tube('pack_loop', [(-0.035, PACK_C.y, PACK_C.z + 0.158), (0.0, PACK_C.y, PACK_C.z + 0.19),
                                     (0.035, PACK_C.y, PACK_C.z + 0.158)], 0.007, STRAP, smooth=True, sides=8)]
    return parts


def strap(sx, out=0.0075):
    """A flat shoulder strap: out of the bag's top, over the shoulder, down the chest, round under the arm and into
    the bag's lower corner. Its width lies along the shirt."""
    pts = [on_shirt(sx * 0.085, 1.09, 1, out), on_shirt(sx * 0.092, 1.14, 1, out), on_shirt(sx * 0.097, 1.18, 1, out),
           on_shirt(sx * 0.1, 1.205, 1, out), on_shirt(sx * 0.1, 1.2175, 0, out),
           on_shirt(sx * 0.1, 1.205, -1, out), on_shirt(sx * 0.101, 1.18, -1, out),
           on_shirt(sx * 0.103, 1.14, -1, out), on_shirt(sx * 0.106, 1.07, -1, out), on_shirt(sx * 0.11, 1.0, -1, out)]
    pts += [around_shirt(th, z, sx, out) for th, z in ((50, 0.94), (70, 0.92), (92, 0.905), (115, 0.89), (135, 0.878))]
    pts.append(Vector((sx * 0.12, PACK_C.y, 0.872)))
    band = loft('strap%d' % (sx > 0), pts, [(0.018, 0.0045)] * (len(pts) - 1) + [(0.016, 0.0045)], STRAP, sides=8,
                steps=3, across=lambda p, T: torso_normal(p).cross(T), caps=(0.2, 0.2))
    # a buckle on the chest, turned to face the way the shirt does there
    p = on_shirt(sx * 0.108, 1.03, -1, 0.0115)
    n = torso_normal(p)
    buckle = dio.box('buckle%d' % (sx > 0), (0.044, 0.008, 0.026), p, METAL, bevel=0.003,
                     rot=(0, 0, math.atan2(n.x, -n.y)))
    return [band, buckle]


# ------------------------------------------------------------------------------------------------ shoes
def profile(t, table):
    for (t0, v0), (t1, v1) in zip(table, table[1:]):
        if t <= t1:
            return v0 + (v1 - v0) * smooth01((t - t0) / (t1 - t0))
    return table[-1][1]


def shoe(side, x0):
    """A trainer: a white upper (toe cap, a green heel tab, laces) on a two-tone sole, its toe sprung up a little.
    t runs from the heel (0) to the toe (1)."""
    heel, toe, sole_top = 0.075, -0.19, 0.024
    mid, half = (heel + toe) / 2, (heel - toe) / 2
    W = ((0.0, 0.034), (0.3, 0.039), (0.62, 0.046), (0.85, 0.045), (1.0, 0.041))     # half widths
    H = ((0.0, 0.086), (0.28, 0.104), (0.46, 0.082), (0.7, 0.05), (0.88, 0.037), (1.0, 0.03))   # above the sole
    spring = lambda t: 0.012 * max(0.0, (t - 0.76) / 0.24) ** 2
    t_of = lambda y: (heel - y) / (heel - toe)

    def upper(u, v):
        lat = -math.pi / 2 + math.pi * u
        axial, ring = sgnpow(math.sin(lat), 0.6), sgnpow(math.cos(lat), 0.6)
        t = (1 - axial) / 2
        a = math.tau * v
        cx, cz = sgnpow(math.cos(a), 0.7), sgnpow(math.sin(a), 0.7)
        z = sole_top + ring * cz * (profile(t, H) if cz > 0 else 0.007) + spring(t)
        return Vector((x0 + ring * cx * profile(t, W), mid + axial * half, z))

    def upper_col(p):
        t = t_of(p.y)
        if t > 0.84:
            return lin(SHOE_CAP)
        if t < 0.07 and p.z > sole_top + 0.05:
            return lin(SHIRT)
        return lin(SHOE)

    def sole(u, v):
        lat = -math.pi / 2 + math.pi * u
        axial, ring = sgnpow(math.sin(lat), 0.5), sgnpow(math.cos(lat), 0.5)
        t = (1 - axial) / 2
        a = math.tau * v
        cx, cz = sgnpow(math.cos(a), 0.3), sgnpow(math.sin(a), 0.3)
        thick = 0.026 - 0.008 * max(0.0, (t - 0.5) / 0.5)
        z = thick / 2 * (1 + cz * ring ** 0.25) + spring(t)
        return Vector((x0 + ring * cx * (profile(t, W) + 0.005), mid + axial * (half + 0.006), z))

    def sole_col(p):
        return lin(OUTSOLE) if p.z - spring(max(0.0, min(1.0, t_of(p.y)))) < 0.007 else lin(MIDSOLE)

    parts = [sphere_mesh('shoe' + side, 30, 24, upper, upper_col), sphere_mesh('sole' + side, 30, 16, sole, sole_col)]
    for k, t in enumerate((0.36, 0.43, 0.5, 0.57)):
        y = heel - t * (heel - toe)
        z = sole_top + profile(t, H) + spring(t)
        dz = (profile(t + 0.02, H) - profile(t - 0.02, H)) / (-0.04 * (heel - toe))   # rise per metre towards +y
        parts.append(dio.box('lace%s%d' % (side, k), (0.038, 0.007, 0.006), (x0, y, z - 0.0005), LACE, bevel=0.002,
                             rot=(math.atan(dz), 0, 0)))
    return parts


# ------------------------------------------------------------------------------------------------ build
def build():
    dio.clear_scene()
    dio.collection('Player')
    parts = {}

    # ---- body: hips and seat, torso, collar, neck, head, hair, face, backpack and straps
    torso = squash(dio.lathe('torso', TORSO, SHIRT, segs=36, angle=60), TORSO_DEPTH)
    pelvis = squash(dio.lathe('pelvis', PELVIS, JEANS, segs=32, angle=60), 0.58)   # inside the shirt's hem
    collar = squash(dio.torus('collar', 0.062, 0.013, (0, 0, 1.222), SHIRT, rot=(0, 0, 0), segs=(28, 8)), 0.85)
    neck = dio.cyl('neck', 0.052, 0.11, (0, 0, 1.245), SKIN, verts=20, bevel=0.0)
    head = dio.ball('head', 1.0, tuple(HEAD_C), SKIN, scale=tuple(HEAD_R), segs=32)
    body = [torso, pelvis, collar, neck, head, hair_shell()] + face_parts() + backpack()
    # the jeans' seat stays flat (6 Dec 2026, the developer: "remove those circle butt please. Let it stay flat"): the
    # two rounded halves of 4 Dec and the fill between the thighs are gone; the hips' rounded underside (PELVIS) fills
    # the crotch, front and back
    for sx in (-1, 1):
        body += strap(sx)
    if '--pieces' in sys.argv:
        sys.path.insert(0, r"D:/Recreo/Recreo/.claude/skills/blender-asset-qa/scripts")
        import qa_check
        qa = qa_check.run(objects=[o.name for o in body], profile="game", uv=False)
        print("@@PIECES@@", [e for e in qa.get('errors', []) if 'floating/detached' not in e][:30])
        print("@@ZF@@", dio.zfight_report()[:20])
    parts['Player_Body'] = dio.assemble(body, 'Player_Body', pivot=(0, 0, 0))

    # ---- arms: the shoulder, a short sleeve, then one smooth shape from inside the sleeve to the fingertips (a
    # simple mitten hand, flatter than the arm, its fingers a little curled towards the thigh) and a thumb.
    # Origin at the shoulder so Unity can swing them; the fingertips reach mid-thigh.
    for side, sx in (('L', -1), ('R', 1)):
        sh = Vector((0.177 * sx, 0.0, 1.12))   # the ball's top just under the shirt's shoulder line
        el = Vector((0.208 * sx, 0.012, 0.9))
        wr = Vector((0.222 * sx, -0.002, 0.698))
        inward = -sx
        hand = [wr + Vector((0.0, -0.003, -0.026)), wr + Vector((0.002 * inward, -0.004, -0.058)),
                wr + Vector((0.007 * inward, -0.005, -0.088)), wr + Vector((0.014 * inward, -0.005, -0.108))]
        arm = [
            dio.ball('shoulder' + side, 0.067, sh, SHIRT, segs=20),
            loft('sleeve' + side, [sh, sh.lerp(el, 0.25), sh.lerp(el, 0.46)], [0.063, 0.0605, 0.059], SHIRT, sides=20,
                 steps=3, caps=(0.0, 0.12)),
            loft('arm' + side, [sh.lerp(el, 0.22), sh.lerp(el, 0.6), el, el.lerp(wr, 0.5), wr] + hand,
                 [0.045, 0.042, 0.038, 0.034, (0.024, 0.028), (0.0145, 0.032), (0.0135, 0.035), (0.012, 0.032),
                  (0.0105, 0.027)], SKIN, sides=16, steps=3, caps=(0.3, 1.0)),
            loft('thumb' + side, [wr + Vector((0.002 * inward, -0.016, -0.02)),
                                  wr + Vector((0.006 * inward, -0.034, -0.045)),
                                  wr + Vector((0.01 * inward, -0.04, -0.068))], [0.0115, 0.0105, 0.0095], SKIN,
                 sides=12, steps=3, caps=(0.3, 1.0)),
        ]
        o = dio.join(arm, 'Player_Arm' + side, apply=True)
        dio.set_origin(o, sh)
        parts[o.name] = o

    # ---- legs: one smooth shape from the hips to inside the cuff, a turned-up cuff and a trainer; origin at the hip
    for side, sx in (('L', -1), ('R', 1)):
        hip = Vector((0.088 * sx, 0.0, 0.74))
        knee = Vector((0.092 * sx, -0.008, 0.425))
        ank = Vector((0.095 * sx, 0.0, 0.13))
        leg = [
            loft('jeans' + side, [hip + Vector((0, 0, 0.03)), hip, hip.lerp(knee, 0.5), knee, knee.lerp(ank, 0.45),
                                  Vector((ank.x, 0.0, 0.165))], [0.078, 0.081, 0.073, 0.063, 0.058, 0.053], JEANS,
                 sides=20, steps=3, caps=(0.3, 0.0)),
            loft('cuff' + side, [Vector((ank.x, 0.0, 0.172)), Vector((ank.x, 0.0, 0.118))], [0.0575, 0.0585], JEANS,
                 sides=20, steps=2, caps=(0.1, 0.1)),
        ] + shoe(side, ank.x)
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
    """Whole-figure and close-up renders (EEVEE, a sun and a soft sky), for checking by eye."""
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
    body = Vector((0, 0, 0.82))
    views = (('front', 0, 8, 3.2, body), ('threequarter', 35, 8, 3.2, body), ('side', 90, 8, 3.2, body),
             ('back', 180, 8, 3.2, body), ('face', 15, 4, 0.9, HEAD_C - Vector((0, 0, 0.04))),
             ('headback', 140, 10, 0.9, HEAD_C), ('backclose', 150, 10, 1.5, Vector((0, 0.08, 0.92))),
             ('feet', 30, 20, 0.9, Vector((0, -0.04, 0.07))), ('hand', 70, 4, 0.75, Vector((0.21, 0, 0.72))),
             # the jeans' seat close up (6 Dec 2026): straight behind, from below behind and from the side
             ('seat', 180, 4, 1.1, Vector((0, 0.05, 0.72))), ('seatlow', 160, -8, 1.1, Vector((0, 0.05, 0.72))),
             ('seatside', 115, 6, 1.1, Vector((0, 0.03, 0.72))))
    out = []
    for nm, az, el, far, tgt in views:
        cd = bpy.data.cameras.new(nm)
        cam = bpy.data.objects.new(nm, cd)
        s.collection.objects.link(cam)
        cd.lens = 50
        cam.location = tgt + direction(az, el) * far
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
