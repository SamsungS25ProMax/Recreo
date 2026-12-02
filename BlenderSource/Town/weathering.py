"""Recreo walkable town (28 Nov 2026): grime, dust, stains and wear for the litter, painted into the vertex colours.

The developer: "the trash look too clean". The method follows the blender-texturing skill's layer stack (base ->
edge wear -> grime -> dust, every mask broken up with noise), but the town's shader (Recreo/3D/Diorama) reads vertex
colours only, with no textures or UVs, so each layer is mixed straight into the 'Col' attribute instead of a node
tree that would have to be baked:
- grime: concave places (folds, creases, inside corners) and the part touching the ground, where dirt collects;
- dust: surfaces facing up, in patches;
- wear: convex edges a little lighter (cardboard edges rubbed pale);
- stains: blotchy noise patches in a profile's stain colours (water marks, grease, sauce), heavier in some places and
  absent in others;
- specks: small dark flecks.
Masks are in object space, so call it on a piece built standing at the origin (z = 0 is the ground) before it is
placed. densify() first adds loop cuts to long faces, because a vertex colour can only change at a vertex. Clear
parts (alpha below 1) keep their alpha.
"""
import math, random
import bpy, bmesh
from mathutils import Vector, noise

dio = None   # set by build_town_props.py


def _lin(hex_color):
    c = dio.col(hex_color)
    return Vector((c[0], c[1], c[2]))


PROFILES = {
    # amounts are 0-1 mixes towards each layer's colour
    'bag':       dict(grime='#4d4337', grime_amt=0.45, ground=0.09, dust='#7a7266', dust_amt=0.32, wear=None,
                      stains=('#5e5446',), stain_amt=0.28, stain_scale=0.09, specks=0.0, cuts=0.0),
    'cardboard': dict(grime='#5b442d', grime_amt=0.5, ground=0.05, dust='#d8c3a0', dust_amt=0.18, wear='#e2c79a',
                      wear_amt=0.35, stains=('#9a7448', '#8c683f'), stain_amt=0.4, stain_scale=0.11, specks=0.25,
                      cuts=0.032, stain_band=(0.22, 0.3), rim='#6e4f2e', rim_amt=0.55),
    'foam':      dict(grime='#8c8576', grime_amt=0.42, ground=0.03, dust='#d9d4c6', dust_amt=0.2, wear=None,
                      stains=('#e6d08e', '#c9773f', '#b4522f'), stain_amt=0.75, stain_scale=0.03, specks=0.3,
                      cuts=0.012, stain_band=(0.36, 0.42), rim='#a8582f', rim_amt=0.4, stain_up=True),
    'metal':     dict(grime='#5a4a38', grime_amt=0.5, ground=0.03, dust='#bdb39f', dust_amt=0.25, wear='#e6e6e2',
                      wear_amt=0.3, stains=('#6e5a42',), stain_amt=0.3, stain_scale=0.03, specks=0.35, cuts=0.011),
    'plastic':   dict(grime='#6b5d4a', grime_amt=0.35, ground=0.03, dust='#cfc6b4', dust_amt=0.22, wear=None,
                      stains=('#8a7658',), stain_amt=0.25, stain_scale=0.035, specks=0.2, cuts=0.014),
    'paper':     dict(grime='#8e8676', grime_amt=0.4, ground=0.02, dust='#d6cfbf', dust_amt=0.15, wear=None,
                      stains=('#b59a6a', '#9c9282'), stain_amt=0.45, stain_scale=0.03, specks=0.3, cuts=0.0),
    # 30 Nov 2026 (Iteration 57): the hedge planters and bollards on the verge; soil splashed up the foot, rain streaks,
    # pale worn arrises
    'concrete':  dict(grime='#6b5f4e', grime_amt=0.5, ground=0.07, dust='#e2ddd2', dust_amt=0.12, wear='#ebe6dc',
                      wear_amt=0.3, stains=('#9a917f', '#8a8574'), stain_amt=0.35, stain_scale=0.16, specks=0.18,
                      cuts=0.3),
}


def densify(o, spacing):
    """Loop cuts across the piece every `spacing` metres on all three axes, so colour can change inside long faces."""
    if spacing <= 0:
        return o
    me = o.data
    bm = bmesh.new()
    bm.from_mesh(me)
    if not bm.verts:
        bm.free()
        return o
    lo = Vector((min(v.co.x for v in bm.verts), min(v.co.y for v in bm.verts), min(v.co.z for v in bm.verts)))
    hi = Vector((max(v.co.x for v in bm.verts), max(v.co.y for v in bm.verts), max(v.co.z for v in bm.verts)))
    for axis in range(3):
        n = Vector((0, 0, 0))
        n[axis] = 1.0
        count = int((hi[axis] - lo[axis]) / spacing)
        for i in range(1, count + 1):
            co = Vector(lo)
            co[axis] = lo[axis] + i * spacing
            geom = bm.verts[:] + bm.edges[:] + bm.faces[:]
            bmesh.ops.bisect_plane(bm, geom=geom, plane_co=co, plane_no=n)
    bm.to_mesh(me)
    bm.free()
    me.update()
    return o


def _fbm(p, octaves=4):
    return noise.fractal(p, 1.0, 2.0, octaves)   # about -1..1


def _smooth(a, b, x):
    t = max(0.0, min(1.0, (x - a) / (b - a))) if b != a else 0.0
    return t * t * (3 - 2 * t)


def weather(o, profile, seed=0, strength=1.0):
    """Mixes grime, dust, wear, stains and specks into the object's vertex colours (see the module notes)."""
    pf = PROFILES[profile]
    densify(o, pf.get('cuts', 0.0))
    me = o.data
    if 'Col' not in me.color_attributes:
        return o
    ca = me.color_attributes['Col']
    bm = bmesh.new()
    bm.from_mesh(me)
    bm.verts.ensure_lookup_table()
    bm.normal_update()
    # curvature: mean height of the neighbours above the vertex's tangent plane (+ = concave), smoothed twice
    curv = [0.0] * len(bm.verts)
    for v in bm.verts:
        s, k = 0.0, 0
        for e in v.link_edges:
            d = e.other_vert(v).co - v.co
            L = d.length
            if L > 1e-7:
                s += d.dot(v.normal) / L
                k += 1
        curv[v.index] = s / k if k else 0.0
    for _ in range(2):
        nxt = curv[:]
        for v in bm.verts:
            nb = [curv[e.other_vert(v).index] for e in v.link_edges]
            if nb:
                nxt[v.index] = (curv[v.index] + sum(nb) / len(nb)) * 0.5
        curv = nxt
    rnd = random.Random(seed)
    off = Vector((rnd.uniform(-50, 50), rnd.uniform(-50, 50), rnd.uniform(-50, 50)))
    grime_c, dust_c = _lin(pf['grime']), _lin(pf['dust'])
    wear_c = _lin(pf['wear']) if pf.get('wear') else None
    stain_cs = [_lin(h) for h in pf['stains']]
    rim_c = _lin(pf['rim']) if pf.get('rim') else None
    speck_c = _lin('#2e261d')
    sc = pf['stain_scale']
    mix = {}
    for v in bm.verts:
        p = v.co + off
        n = v.normal
        patch = _smooth(-0.15, 0.55, _fbm(p * (1.0 / 0.12)))            # where layers show at all
        g = _smooth(0.02, 0.25, curv[v.index]) * (0.5 + 0.5 * patch)
        g = max(g, _smooth(pf['ground'], 0.0, v.co.z) * (0.55 + 0.45 * patch))
        d = _smooth(0.55, 0.95, n.z) * _smooth(-0.2, 0.5, _fbm(p * (1.0 / 0.07) + Vector((3, 1, 7))))
        w = _smooth(0.05, 0.3, -curv[v.index]) * _smooth(-0.1, 0.4, _fbm(p * (1.0 / 0.03) + Vector((9, 2, 4)))) if wear_c else 0.0
        st_n = _fbm(p * (1.0 / sc) + Vector((5, 8, 2)), 5)
        lo, hi = pf.get('stain_band', (0.18, 0.42))
        st = _smooth(lo, hi, st_n)
        # a tide line: the stain's edge a shade darker, as a dried water mark or a smear's rim
        rim = max(0.0, 1.0 - abs(st_n - (lo + hi) * 0.5) / max(0.01, (hi - lo) * 0.7)) if pf.get('rim') else 0.0
        if pf.get('stain_up'):   # spills settle on the floor of a tray, not up its outside walls
            up = _smooth(0.3, 0.8, n.z)
            st *= up
            rim *= up
        st_i = int((_fbm(p * (1.0 / (sc * 3)) + Vector((1, 4, 6)), 2) + 1) * 0.5 * len(stain_cs)) % len(stain_cs)
        sp = _smooth(0.62, 0.7, noise.noise(p * (1.0 / 0.006))) * pf['specks']
        mix[v.index] = (g, d, w, st, st_i, sp, rim)
    bm.free()
    k = strength
    for poly in me.polygons:
        for li, vi in zip(poly.loop_indices, poly.vertices):
            g, d, w, st, st_i, sp, rim = mix[vi]
            c = ca.data[li].color
            base = Vector((c[0], c[1], c[2]))
            a = c[3]
            if wear_c is not None:
                base = base.lerp(wear_c, min(1.0, w * pf.get('wear_amt', 0.3) * k))
            base = base.lerp(stain_cs[st_i], min(1.0, st * pf['stain_amt'] * k))
            if rim_c is not None:
                base = base.lerp(rim_c, min(1.0, rim * pf.get('rim_amt', 0.4) * k))
            base = base.lerp(grime_c, min(1.0, g * pf['grime_amt'] * k))
            base = base.lerp(dust_c, min(1.0, d * pf['dust_amt'] * k))
            base = base.lerp(speck_c, min(1.0, sp * k))
            ca.data[li].color = (base.x, base.y, base.z, a)
    return o
