"""The menu town's bicycle (30 Nov 2026, Iteration 58): "Old red bicycle" by patrakeevasveta (Sketchfab, CC BY 4.0,
https://sketchfab.com/3d-models/old-red-bicycle-577376dfd2f142359dbac143a49a2489), cleaned for the Diorama shader.

The developer: "fix the bicycle, it doesn't look detailed and there's some part disconnected, you can import from
sketchfab or polyhaven". Poly Haven has no bicycle; this Sketchfab roadster (mudguards, chain guard, rear rack, sprung
saddle, about 18k triangles) fits the town. What the clean-up does, in order (after the blender-workflow-recipes
skill's "cleaning downloaded assets" recipe):
  1. prepare(): the mesh out of its Sketchfab empties, at real size (import_asset target_size 1.8), x forward, the
     wheels' centre plane at y = 0, the axles centred on x = 0, the lowest point on z = 0.
  2. bake_colours(): the base-colour texture averaged over each face (five samples, weighted by alpha) into the 'Col'
     corner colours: the town's shader reads vertex colours only, no textures.
  3. remove_spoke_discs(): the model's spokes are painted on two see-through discs (the texture's bottom-left
     circle); vertex colours can't show that, so the discs go and real spokes come back in add_spokes().
  4. weld(): the 1e-5 m duplicate vertices along the UV seams merged, the custom normals cleared, every face's winding
     made consistent and pointing outward (some pieces were flipped: invisible in Unity, which culls back faces),
     smooth by angle 45 degrees (welded normals also keep Unity's ink outline closed).
  5. grade(): the deep oxblood red lifted to the town's red (#b8352c on average, each face keeps its own brightness),
     the brown saddle and grips a little lighter, tyre faces that sampled a light texture seam made tyre-dark.
  6. add_spokes(): 36 spokes a wheel, from the hub's two flanges to the rim, crossing, chrome; flat ribbons facing
     the cameras' side (round spokes got the ink outline and read as black bars in Unity).
  7. pose(): pitched 0.71 degrees so both tyres touch the ground (the model rested on its rear tyre), then leaned 4
     degrees to the left (+y) onto add_kickstand(): a clamp on the left chainstay, a leg and a foot pad flat on the
     ground (the model had no stand).
  8. attach_floating(): the rear mudguard hung 4 mm clear of everything; moved to 1.5 mm from its stays.
  9. separate_coplanar(): washers, caps and plates lying exactly on their neighbours lifted off (z-fighting).
Then save_source() keeps the cleaned bicycle alone in Bicycle_Roadster.blend; place_in_menu() (with Diorama_Menu.blend
open) puts it in place of Det_Bicycle; save, and out with dio.export('Menu'); in Unity, Recreo -> Tools -> Town ->
Place walk models (rebakes the walking area round it). Credit: Assets/ThirdParty/old-red-bicycle/SOURCE.md.

Run in Blender 4.4 through the Blender MCP (each step its own call: opening a file and running operators in one call
fails): open Bicycle_Roadster.blend and delete its object; import_asset (sketchfab, the UID above, target_size 1.8;
it may time out and still land: check the scene); exec this file, build('bicycle_bicycle_0'), save_source(); open
Diorama_Menu.blend; exec this file, place_in_menu(), save, dio.export('Menu').
"""
import bpy, bmesh, math
import numpy as np
from mathutils import Vector, Matrix

NAME = 'Bicycle_Roadster'
RED = (0xb8 / 255, 0x35 / 255, 0x2c / 255)
CHROME = (0xcd / 255, 0xd2 / 255, 0xd8 / 255, 1.0)     # sRGB, as a bmesh byte-colour layer stores it
STEEL = (0x2c / 255, 0x30 / 255, 0x34 / 255, 1.0)
LEAN = math.radians(-4.0)                             # about x: the top goes to +y (the bike's left)
CHAINSTAY_LEFT = Vector((-0.215, 0.040, 0.308))       # the left chainstay's outer face behind the crank (measured)


def _srgb_to_lin(c):
    return np.where(c <= 0.04045, c / 12.92, ((c + 0.055) / 1.055) ** 2.4)


def prepare(src_name):
    o = bpy.data.objects[src_name]
    me = o.data
    me.transform(o.matrix_world)
    o.parent = None
    o.matrix_world = Matrix.Identity(4)
    for n in ('bicycle', 'RootNode', 'bicycle.fbx', 'Sketchfab_model'):
        e = bpy.data.objects.get(n)
        if e and e.type == 'EMPTY':
            bpy.data.objects.remove(e, do_unlink=True)
    o.name = NAME
    me.name = NAME
    return o


def _disc_faces(me):
    """Faces mapped wholly inside the texture's spoke-disc circle (u, v < 0.24)."""
    uv = np.empty(len(me.loops) * 2, np.float32)
    me.uv_layers[0].data.foreach_get('uv', uv)
    uv = uv.reshape(-1, 2)
    out = []
    for p in me.polygons:
        q = uv[p.loop_start:p.loop_start + p.loop_total]
        if q[:, 0].max() < 0.24 and q[:, 1].max() < 0.24:
            out.append(p.index)
    return out


def bake_colours(o, image='bicycle_baseColor.png'):
    me = o.data
    img = bpy.data.images[image]
    w, h = img.size
    px = np.empty(w * h * 4, np.float32)
    img.pixels.foreach_get(px)
    px = px.reshape(h, w, 4)
    uv = np.empty(len(me.loops) * 2, np.float32)
    me.uv_layers[0].data.foreach_get('uv', uv)
    uv = uv.reshape(-1, 2)
    n = len(me.polygons)
    ls = np.empty(n, np.int32); me.polygons.foreach_get('loop_start', ls)
    lt = np.empty(n, np.int32); me.polygons.foreach_get('loop_total', lt)

    def samp(u):
        x = np.clip((u[:, 0] % 1.0 * w).astype(int), 0, w - 1)
        y = np.clip((u[:, 1] % 1.0 * h).astype(int), 0, h - 1)
        return px[y, x]

    cent = np.zeros((n, 2), np.float32)
    for j in range(int(lt.max())):
        m = lt > j
        cent[m] += uv[ls[m] + j]
    cent /= lt[:, None]
    acc = np.zeros((n, 3), np.float32)
    wsum = np.zeros(n, np.float32)

    def add(p, m):
        s = samp(p)
        a = s[:, 3]
        acc[m] += (s[:, :3] * a[:, None])[m]
        wsum[m] += a[m]

    add(cent, np.ones(n, bool))
    for j in range(int(lt.max())):
        m = lt > j
        p = cent.copy()
        p[m] = cent[m] + (uv[ls[m] + j] - cent[m]) * 0.6
        add(p, m)
    srgb = acc / np.maximum(wsum, 1e-6)[:, None]
    loop = np.ones((len(me.loops), 4), np.float32)
    for j in range(int(lt.max())):
        m = lt > j
        loop[ls[m] + j, :3] = srgb[m]
    if 'Col' in me.color_attributes:
        me.color_attributes.remove(me.color_attributes['Col'])
    ca = me.color_attributes.new('Col', 'BYTE_COLOR', 'CORNER')
    ca.data.foreach_set('color_srgb', loop.ravel())
    me.color_attributes.active_color = ca


def remove_spoke_discs(o):
    """Deletes the two painted discs; returns the wheels (centre, rim radius) measured from them, and recentres the
    bike on them (axles centred on x = 0, the discs' plane on y = 0, the lowest point on z = 0)."""
    me = o.data
    faces = _disc_faces(me)
    dv = sorted({v for i in faces for v in me.polygons[i].vertices})
    co = np.array([me.vertices[v].co for v in dv])
    wheels = []
    for s in (-1, 1):
        q = co[np.sign(co[:, 0] - co[:, 0].mean()) == s]
        c = np.array([(q[:, 0].min() + q[:, 0].max()) / 2, q[:, 1].mean(), (q[:, 2].min() + q[:, 2].max()) / 2])
        wheels.append((c, float((q[:, 0].max() - q[:, 0].min()) / 2)))
    bm = bmesh.new()
    bm.from_mesh(me)
    bm.faces.ensure_lookup_table()
    bmesh.ops.delete(bm, geom=[bm.faces[i] for i in faces], context='FACES')
    bmesh.ops.delete(bm, geom=[v for v in bm.verts if not v.link_faces], context='VERTS')
    bm.to_mesh(me)
    bm.free()
    allco = np.empty(len(me.vertices) * 3, np.float32)
    me.vertices.foreach_get('co', allco)
    zmin = allco.reshape(-1, 3)[:, 2].min()
    shift = Vector((-(wheels[0][0][0] + wheels[1][0][0]) / 2, -(wheels[0][0][1] + wheels[1][0][1]) / 2, -zmin))
    me.transform(Matrix.Translation(shift))
    out = [(Vector(c) + shift, r) for c, r in wheels]
    return sorted(out, key=lambda t: t[0].x)          # rear first


def weld(o):
    me = o.data
    bm = bmesh.new()
    bm.from_mesh(me)
    n0 = len(bm.verts)
    bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=1e-5)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bm.to_mesh(me)
    bm.free()
    with bpy.context.temp_override(object=o, active_object=o, selected_objects=[o], selected_editable_objects=[o]):
        if me.has_custom_normals:
            bpy.ops.mesh.customdata_custom_splitnormals_clear()
        bpy.ops.object.shade_smooth_by_angle(angle=math.radians(45))
    return n0 - len(me.vertices)


def grade(o, wheels):
    me = o.data
    n = len(me.polygons)
    ls = np.empty(n, np.int32); me.polygons.foreach_get('loop_start', ls)
    lt = np.empty(n, np.int32); me.polygons.foreach_get('loop_total', lt)
    pc = np.empty(n * 3, np.float32); me.polygons.foreach_get('center', pc); pc = pc.reshape(-1, 3)
    ca = me.color_attributes['Col']
    c = np.empty(len(me.loops) * 4, np.float32)
    ca.data.foreach_get('color_srgb', c)
    c = c.reshape(-1, 4)
    f = c[ls, :3].copy()
    red = (f[:, 0] > 2.2 * f[:, 1]) & (f[:, 0] > 2.2 * f[:, 2]) & (f[:, 0] > 0.1)
    brown = (f[:, 0] > f[:, 1]) & (f[:, 1] > f[:, 2]) & (f[:, 0] > 1.15 * f[:, 2]) & ~red
    out = f.copy()
    out[red] = np.clip(np.array(RED)[None, :] * (f[red][:, 0:1] / f[red][:, 0].mean()), 0, 1)
    out[brown] = np.clip(f[brown] * 1.45, 0, 1)
    sat, lum = out.max(1) - out.min(1), out.mean(1)
    tyre_fix = 0
    for centre, _ in wheels:
        r = np.hypot(pc[:, 0] - centre.x, pc[:, 2] - centre.z)
        tyre = (r > 0.305) & (r < centre.z + 0.004) & (np.abs(pc[:, 1]) < 0.032) & (sat < 0.08)
        med = np.median(out[tyre & (lum < 0.3)], axis=0)
        bright = tyre & (lum > 0.3)
        out[bright] = med
        tyre_fix += int(bright.sum())
    for j in range(int(lt.max())):
        m = lt > j
        c[ls[m] + j, :3] = out[m]
    c[:, 3] = 1.0
    ca.data.foreach_set('color_srgb', c.ravel())
    return dict(red=int(red.sum()), brown=int(brown.sum()), tyre_fix=tyre_fix)


def _tube(bm, col, p0, p1, r0, r1, sides, colour, caps=False):
    axis = (p1 - p0).normalized()
    ref = Vector((0, 1, 0)) if abs(axis.y) < 0.9 else Vector((1, 0, 0))
    t1 = axis.cross(ref).normalized()
    t2 = axis.cross(t1).normalized()
    ring0 = [bm.verts.new(p0 + (t1 * math.cos(k / sides * math.tau) + t2 * math.sin(k / sides * math.tau)) * r0)
             for k in range(sides)]
    ring1 = [bm.verts.new(p1 + (t1 * math.cos(k / sides * math.tau) + t2 * math.sin(k / sides * math.tau)) * r1)
             for k in range(sides)]
    fs = [bm.faces.new((ring0[k], ring0[(k + 1) % sides], ring1[(k + 1) % sides], ring1[k])) for k in range(sides)]
    if caps:
        fs += [bm.faces.new(list(reversed(ring0))), bm.faces.new(ring1)]
    for f in fs:
        f.smooth = True
        for lp in f.loops:
            lp[col] = colour
    return fs


def add_spokes(o, wheels, hub=((0.030, 0.034), (0.016, 0.030)), count=36, width=0.005):
    """Spokes from each hub's two flanges (radius, half-spacing: rear, front) into the rim, alternately leading and
    trailing (they cross), their ends inside the hub and the rim. Each is a flat ribbon 5 mm wide facing -y, the side
    every camera of the town sees (the main menu's shots and the walking camera look toward +y): the Diorama shader's
    ink pass draws back faces pushed a fixed number of pixels out, so a round spoke gets a dark outline that, at the
    walking camera's distance, turns 72 spokes into black bars; a ribbon seen face-on has no back face, so it stays
    chrome. (Seen from +y the ribbons would show as ink lines only; no camera looks from there.)"""
    me = o.data
    bm = bmesh.new()
    bm.from_mesh(me)
    col = bm.loops.layers.color.get('Col')
    for (centre, rim), (hr, fl) in zip(wheels, hub):
        for k in range(count):
            side = 1 if k % 2 else -1
            lead = (k // 2) % 2
            a_h = k / count * math.tau
            a_r = a_h + (0.42 if lead else -0.42)
            p0 = centre + Vector((math.cos(a_h) * hr, side * fl, math.sin(a_h) * hr))
            # leading and trailing spokes meet the rim 3.5 mm apart in y, so where they cross they aren't coplanar
            p1 = centre + Vector((math.cos(a_r) * (rim + 0.004), side * (0.002 if lead else 0.0055),
                                  math.sin(a_r) * (rim + 0.004)))
            axis = (p1 - p0).normalized()
            s = axis.cross(Vector((0, 1, 0))).normalized() * (width / 2)
            vs = [bm.verts.new(p0 - s), bm.verts.new(p0 + s), bm.verts.new(p1 + s), bm.verts.new(p1 - s)]
            f = bm.faces.new(vs)
            f.normal_update()
            if f.normal.y > 0:
                f.normal_flip()
            f.smooth = False
            for lp in f.loops:
                lp[col] = CHROME
    bm.to_mesh(me)
    bm.free()


def _islands(me):
    parent = list(range(len(me.vertices)))

    def find(x):
        while parent[x] != x:
            parent[x] = parent[parent[x]]
            x = parent[x]
        return x
    for e in me.edges:
        a, b = find(e.vertices[0]), find(e.vertices[1])
        if a != b:
            parent[a] = b
    return [find(i) for i in range(len(me.vertices))]


def attach_floating(o, tol=0.002, gap=0.0015):
    """Parts of the model that touch nothing (the rear mudguard hung 4 mm clear of its stays) are moved toward their
    nearest neighbour until 1.5 mm from it: in contact for the asset-qa check (2 mm), not coplanar with it (1 mm)."""
    from mathutils.bvhtree import BVHTree
    me = o.data
    isl = _islands(me)
    sizes = {}
    for s in isl:
        sizes[s] = sizes.get(s, 0) + 1
    biggest = max(sizes, key=sizes.get)
    moved = []
    for s in sizes:
        if s == biggest:
            continue
        mine = [i for i, r in enumerate(isl) if r == s]
        others = [p.vertices for p in me.polygons if isl[p.vertices[0]] != s]
        bvh = BVHTree.FromPolygons([v.co for v in me.vertices], others)
        own = BVHTree.FromPolygons([v.co for v in me.vertices], [p.vertices for p in me.polygons if isl[p.vertices[0]] == s])
        if own.overlap(bvh):                         # passes through a neighbour (a bolt through a bracket): attached
            continue
        best = None
        for i in mine:
            loc, _, _, d = bvh.find_nearest(me.vertices[i].co)
            if loc is not None and (best is None or d < best[0]):
                best = (d, i, loc)
        if best is None or best[0] <= tol:
            continue
        d, i, loc = best
        move = (loc - me.vertices[i].co) * ((d - gap) / d)
        for j in mine:
            me.vertices[j].co += move
        moved.append((len(mine), round(d, 4)))
    me.update()
    return moved


def _coplanar(me, eps=0.001, only=None):
    """Pairs of same-facing triangles within eps that overlap (the asset-qa z-fighting test): {(ti, tj): normal}."""
    from mathutils.bvhtree import BVHTree
    me.calc_loop_triangles()
    lt = list(me.loop_triangles)
    T = [tuple(t.vertices) for t in lt]
    V = [v.co.copy() for v in me.vertices]
    bvh = BVHTree.FromPolygons(V, T, epsilon=0.0)
    out = {}
    for ti in (range(len(T)) if only is None else only):
        t = T[ti]
        a, b, c = (V[k] for k in t)
        n = (b - a).cross(c - a)
        if n.length < 1e-12:
            continue
        n.normalize()
        cen = (a + b + c) / 3
        for p in (cen, cen.lerp(a, .6), cen.lerp(b, .6), cen.lerp(c, .6)):
            for _, _, tj, _ in bvh.find_nearest_range(p, eps):
                if tj is None or tj == ti or set(t) & set(T[tj]):
                    continue
                a2, b2, c2 = (V[k] for k in T[tj])
                n2 = (b2 - a2).cross(c2 - a2)
                if n2.length < 1e-12:
                    continue
                if n.dot(n2.normalized()) > 0.999:
                    out[(min(ti, tj), max(ti, tj))] = n.copy()
    return out, lt, T


def separate_coplanar(o):
    """The model's washers, caps and plates lie exactly on their neighbours (z-fighting in Unity where their colours
    differ: a cap on the rear hub, the crank spider on the chainring, a headset part on the stem). First each smaller
    part is lifted off along the shared normal by the smallest step (1.2-6 mm, either way) that clears all its pairs
    and still leaves it touching; then any face still lying on another is lifted 1.3 mm (three rounds at most)."""
    from mathutils.bvhtree import BVHTree
    me = o.data
    isl = _islands(me)
    size = {}
    for s in isl:
        size[s] = size.get(s, 0) + 1
    pairs, lt, T = _coplanar(me)
    first = len(pairs)
    groups = {}
    for (ti, tj), n in pairs.items():
        a, b = isl[T[ti][0]], isl[T[tj][0]]
        if a != b:
            groups.setdefault(a if size[a] <= size[b] else b, n)
    lifted = []
    for s, n in groups.items():
        verts = [i for i, r in enumerate(isl) if r == s]
        tris = [i for i, t in enumerate(T) if isl[t[0]] == s]
        home = {i: me.vertices[i].co.copy() for i in verts}
        for d in (0.0012, -0.0012, 0.0025, -0.0025, 0.004, -0.004, 0.006, -0.006):
            for i in verts:
                me.vertices[i].co = home[i] + n * d
            left, _, T2 = _coplanar(me, only=tris)
            left = [k for k in left if isl[T2[k[0]][0]] != isl[T2[k[1]][0]]]
            others = [p.vertices for p in me.polygons if isl[p.vertices[0]] != s]
            bvh = BVHTree.FromPolygons([v.co for v in me.vertices], others)
            touching = any(bvh.find_nearest(me.vertices[i].co, 0.002)[0] is not None for i in verts[::2])
            if not left and touching:
                lifted.append((size[s], d))
                break
        else:
            for i in verts:
                me.vertices[i].co = home[i]
    me.update()
    faces = 0
    for _ in range(3):
        pairs, lt, T = _coplanar(me)
        if not pairs:
            break
        done = set()
        for (ti, tj), n in pairs.items():
            ai = (me.polygons[lt[ti].polygon_index], me.polygons[lt[tj].polygon_index])
            small, big = sorted(ai, key=lambda p: p.area)
            if small.index in done:
                continue
            done.add(small.index)
            shared = set(big.vertices)
            for k in small.vertices:
                if k not in shared:
                    me.vertices[k].co += n * 0.0013
        faces += len(done)
        me.update()
    return dict(pairs_before=first, parts_lifted=lifted, faces_lifted=faces, pairs_after=len(_coplanar(me)[0]))


def pose(o, wheels):
    """Both tyres onto the ground, then the lean. Returns the matrix (for the stand's measured points)."""
    me = o.data
    co = np.empty(len(me.vertices) * 3, np.float32)
    me.vertices.foreach_get('co', co)
    co = co.reshape(-1, 3)
    (rear, _), (front, _) = wheels
    zr = co[np.abs(co[:, 0] - rear.x) < 0.06][:, 2].min()
    zf = co[np.abs(co[:, 0] - front.x) < 0.06][:, 2].min()
    pivot = Vector((rear.x, 0, zr))
    phi = math.atan2(zf - zr, front.x - rear.x)
    M = Matrix.Rotation(LEAN, 4, 'X') @ Matrix.Translation(pivot) @ Matrix.Rotation(phi, 4, 'Y') @ Matrix.Translation(-pivot)
    me.transform(M)
    return M, math.degrees(phi)


def add_kickstand(o, M):
    me = o.data
    co = np.empty(len(me.vertices) * 3, np.float32)
    me.vertices.foreach_get('co', co)
    zmin = float(co.reshape(-1, 3)[:, 2].min())
    bm = bmesh.new()
    bm.from_mesh(me)
    col = bm.loops.layers.color.get('Col')
    new = []
    r = bmesh.ops.create_cube(bm, size=1.0)
    for v in r['verts']:
        v.co = M @ (Vector((v.co.x * 0.04, v.co.y * 0.014, v.co.z * 0.026)) + CHAINSTAY_LEFT + Vector((0, 0.002, -0.002)))
    clamp = list({f for v in r['verts'] for f in v.link_faces})
    for f in clamp:
        f.smooth = True
        for lp in f.loops:
            lp[col] = STEEL
    new += clamp
    foot = Vector((CHAINSTAY_LEFT.x - 0.145, 0.205, zmin))
    p0 = M @ (CHAINSTAY_LEFT + Vector((0, 0.006, -0.010)))
    new += _tube(bm, col, p0, foot + Vector((0, 0, 0.005)), 0.009, 0.0075, 8, STEEL, caps=True)
    sides = 12
    bot = [bm.verts.new(foot + Vector((math.cos(k / sides * math.tau) * 0.02, math.sin(k / sides * math.tau) * 0.02, 0)))
           for k in range(sides)]
    top = [bm.verts.new(foot + Vector((math.cos(k / sides * math.tau) * 0.017, math.sin(k / sides * math.tau) * 0.017, 0.008)))
           for k in range(sides)]
    pad = [bm.faces.new((bot[k], bot[(k + 1) % sides], top[(k + 1) % sides], top[k])) for k in range(sides)]
    pad += [bm.faces.new(list(reversed(bot))), bm.faces.new(top)]
    for f in pad:
        f.smooth = True
        for lp in f.loops:
            lp[col] = STEEL
    new += pad
    bmesh.ops.recalc_face_normals(bm, faces=new)
    bm.to_mesh(me)
    bm.free()


SOURCE_BLEND = r"D:/Recreo/Recreo/BlenderSource/Dioramas/Bicycle_Roadster.blend"


def place_in_menu(sink=0.002, place=None):
    """With Diorama_Menu.blend open: replaces Det_Bicycle (dio_kit.bicycle, built from tubes) with the roadster at the
    same place and heading (or at place = (x, y, rot_z)), on the paving (ray cast under both tyres and the stand's
    foot), with the menu town's own DIO_Solid material. Keeps the name Det_Bicycle (menu_natural_disorder.py and
    menu_walk_fixes.py use it). On 30 Nov 2026 it stood at (6.8197, -2.9652), rot_z 0.0466 (Iteration 54's nudge)."""
    import importlib.util, sys
    spec = importlib.util.spec_from_file_location("dio", r"D:/Recreo/Recreo/BlenderSource/Dioramas/dio_kit.py")
    dio = importlib.util.module_from_spec(spec)
    sys.modules["dio"] = dio
    spec.loader.exec_module(dio)
    old = bpy.data.objects.get('Det_Bicycle')
    if place is None:
        if old is None:
            raise RuntimeError('Det_Bicycle not found: open Diorama_Menu.blend, or pass place=(x, y, rot_z)')
        place = (old.location.x, old.location.y, old.rotation_euler.z)
    x, y, rz = place
    if old is not None:
        me_old = old.data
        bpy.data.objects.remove(old, do_unlink=True)
        if me_old.users == 0:
            bpy.data.meshes.remove(me_old)
    solid = bpy.data.materials['DIO_Solid']
    with bpy.data.libraries.load(SOURCE_BLEND, link=False) as (src, dst):
        dst.objects = [NAME]
    o = dst.objects[0]
    o.data.materials.clear()
    o.data.materials.append(solid)
    for m in [m for m in bpy.data.materials if m.name.startswith('DIO_Solid.') and m.users == 0]:
        bpy.data.materials.remove(m)
    o.name = 'Det_Bicycle'
    o.data.name = 'Det_Bicycle'
    dio.collection().objects.link(o)
    rot = Matrix.Rotation(rz, 4, 'Z')
    me = o.data
    co = np.empty(len(me.vertices) * 3, np.float32)
    me.vertices.foreach_get('co', co)
    co = co.reshape(-1, 3)
    contacts = [Vector(co[np.argmin(np.where(co[:, 0] < -0.3, co[:, 2], 9))]),
                Vector(co[np.argmin(np.where(co[:, 0] > 0.3, co[:, 2], 9))]),
                Vector(co[np.argmin(np.where((co[:, 1] > 0.15) & (co[:, 2] < 0.02), co[:, 2], 9))])]
    o.hide_set(True)                                  # so the ground probes can't hit the bicycle itself
    grounds = []
    for c in contacts:
        w = rot @ c
        grounds.append(dio.ground_at(x + w.x, y + w.y))
    o.hide_set(False)
    o.location = (x, y, max(g[0] for g in grounds if g[1] is not None) - sink)
    o.rotation_euler = (0, 0, rz)
    return dict(location=tuple(round(v, 4) for v in o.location), rot_z=round(rz, 4),
                grounds=[(round(g[0], 4), g[1]) for g in grounds])


def build(src_name='bicycle_bicycle_0'):
    import importlib.util, sys
    spec = importlib.util.spec_from_file_location("dio", r"D:/Recreo/Recreo/BlenderSource/Dioramas/dio_kit.py")
    dio = importlib.util.module_from_spec(spec)
    sys.modules["dio"] = dio
    spec.loader.exec_module(dio)
    o = prepare(src_name)
    bake_colours(o)
    wheels = remove_spoke_discs(o)
    welded = weld(o)
    graded = grade(o, wheels)
    add_spokes(o, wheels)
    M, phi = pose(o, wheels)
    add_kickstand(o, M)
    floating = attach_floating(o)
    coplanar = separate_coplanar(o)
    me = o.data
    me.materials.clear()
    me.materials.append(dio.material('DIO_Solid'))
    me.update()
    return dict(wheels=[(tuple(round(x, 4) for x in c), round(r, 4)) for c, r in wheels], welded=welded,
                pitch_deg=round(phi, 3), floating_moved=floating, coplanar=coplanar,
                tris=sum(len(p.vertices) - 2 for p in me.polygons), **graded)


def save_source():
    """After build(): drops the downloaded textures and unused materials (the colours are in 'Col') and saves the
    cleaned bicycle alone as Bicycle_Roadster.blend."""
    for img in list(bpy.data.images):
        if img.name.startswith('bicycle_'):
            bpy.data.images.remove(img)
    for m in list(bpy.data.materials):
        if m.users == 0:
            bpy.data.materials.remove(m)
    for me in list(bpy.data.meshes):
        if me.users == 0:
            bpy.data.meshes.remove(me)
    bpy.ops.wm.save_as_mainfile(filepath=SOURCE_BLEND, compress=True)
