"""The walk models' polish (28 Nov 2026), after the developer's screenshots of the walkable town (with
menu_town_polish.py for the menu town itself): "Some asset is not connected and straight up floating ... The cone is
clipping with many object, just remove cone and tape thing ... The place holder tree is also planted on the cement
thing ... check the whole scene if there's any asset that look unfinished and fix it."

Run in Town_Walk.blend through the Blender MCP, after build_town_walk.py's definitions are loaded:
    exec(open(r"D:/Recreo/Recreo/BlenderSource/Town/build_town_walk.py", encoding="utf-8").read())   # defines only
    exec(open(r"D:/Recreo/Recreo/BlenderSource/Town/walk_polish.py", encoding="utf-8").read())
    polish_walk(); then save and export_walk()

- Landmarks rebuilt: the khemah's plastic chairs (dio_kit.plastic_chair rebuilt so legs and arms meet the seat) and
  the bus shelter's back panel (now runs post to post).
- The edge kerb's blocks meet (they had 2 cm gaps).
- The row's ends: one pillar on each party wall (each copied unit brought both of its own), the arcade floors meet,
  and the awnings reach into their pillars; where the row meets the menu town's end units, the row's pillar goes
  (the menu town keeps its own).
- The trees at the street's ends stand in grass beds with a concrete edge (they stood on the paving).
- The cones and barrier tape (Spot_Tape) are no longer exported (the developer: remove them).
"""
import bpy, math
from mathutils import Vector

MENU_END_PILLARS = (-25.05, 25.05)        # the menu town's own end pillars (centres, x), kept


def _vb(o):
    ws = [o.matrix_world @ v.co for v in o.data.vertices]
    return (Vector((min(w.x for w in ws), min(w.y for w in ws), min(w.z for w in ws))),
            Vector((max(w.x for w in ws), max(w.y for w in ws), max(w.z for w in ws))))


def _stretch_x(o, nl, nr):
    if o.data.users > 1:
        o.data = o.data.copy()
    lo, hi = _vb(o)
    mw, inv = o.matrix_world.copy(), o.matrix_world.inverted()
    for v in o.data.vertices:
        w = mw @ v.co
        w.x = nl + (w.x - lo.x) / (hi.x - lo.x) * (nr - nl)
        v.co = inv @ w
    o.data.update()


def edge_kerb_meet():
    n = 0
    for o in [o for o in bpy.data.objects if o.name.startswith('Edge_Kerb') and o.type == 'MESH']:
        lo, hi = _vb(o)
        if hi.x - lo.x < 0.995:
            c = (lo.x + hi.x) / 2
            _stretch_x(o, c - 0.5, c + 0.5)
            n += 1
    return f'edge kerb blocks: {n}'


def row_floors():
    n = 0
    for f in [o for o in bpy.data.objects if o.name.startswith('Row_') and o.name.endswith('_ArcadeFloor')]:
        g = bpy.data.objects.get(f.name.replace('_ArcadeFloor', '_Ground'))
        if g is None:
            continue
        glo, ghi = _vb(g)
        lo, hi = _vb(f)
        if abs(lo.x - glo.x) > 0.002 or abs(hi.x - ghi.x) > 0.002:
            _stretch_x(f, glo.x, ghi.x)
            n += 1
    return f'row floors: {n}'


def _parts(prefix, side):
    return [bpy.data.objects.get(f'{prefix}_{p}{side}') for p in ('Pillar', 'PillarBase', 'Capital')]


def row_pillars():
    """One pillar per party wall in the row's ends; at the junctions with the menu town the row's pillar goes."""
    pillars = {}
    for o in bpy.data.objects:
        if o.name.startswith('Row_') and ('_Pillar0' in o.name or '_Pillar1' in o.name) and 'Base' not in o.name:
            lo, hi = _vb(o)
            pillars[o.name] = (lo.x + hi.x) / 2
    removed, moved = [], []
    names = sorted(pillars, key=lambda n: pillars[n])
    used = set()
    for a, b in zip(names, names[1:]):
        if a in used or b in used:
            continue
        if abs(pillars[a] - pillars[b]) < 0.6:              # two pillars side by side on one party wall
            mid = (pillars[a] + pillars[b]) / 2
            pa, side_a = a.rsplit('_Pillar', 1)
            pb, side_b = b.rsplit('_Pillar', 1)
            for q in _parts(pa, side_a):
                if q is not None:
                    q.matrix_world.translation.x += mid - pillars[a]
            for q in _parts(pb, side_b):
                if q is not None:
                    bpy.data.objects.remove(q, do_unlink=True)
            used |= {a, b}
            moved.append(a); removed.append(b)
    for n in names:                                         # the junctions with the menu town
        if n in used or bpy.data.objects.get(n) is None:
            continue
        if any(abs(pillars[n] - m) < 0.6 for m in MENU_END_PILLARS):
            pre, side = n.rsplit('_Pillar', 1)
            for q in _parts(pre, side):
                if q is not None:
                    bpy.data.objects.remove(q, do_unlink=True)
            removed.append(n)
    return f'row pillars: shared {len(moved)}, removed {len(removed)}'


def row_awnings():
    cents = sorted(list(MENU_END_PILLARS) + [(_vb(o)[0].x + _vb(o)[1].x) / 2 for o in bpy.data.objects
                                             if o.name.startswith('Row_') and '_Pillar' in o.name
                                             and 'Base' not in o.name and o.type == 'MESH'])
    n = 0
    for a in [o for o in bpy.data.objects if o.name.startswith('Row_Awn_')]:
        lo, hi = _vb(a)
        mid = (lo.x + hi.x) / 2
        left = max((c for c in cents if c < mid), default=None)
        right = min((c for c in cents if c > mid), default=None)
        if left is None or right is None or right - left > 6:
            continue
        _stretch_x(a, left + 0.05, right - 0.05)
        n += 1
    return f'row awnings: {n}'


def tree_beds(size=2.0):
    """A grass bed with a concrete edge under each tree at the street's ends (they stood on the paving)."""
    made = 0
    old = bpy.data.collections.get('TreeBeds')
    if old:
        for o in list(old.objects):
            bpy.data.objects.remove(o, do_unlink=True)
    for t in [o for o in bpy.data.objects if o.name.startswith('Forest_Tree')]:
        ws = [t.matrix_world @ v.co for v in t.data.vertices]
        z0 = min(w.z for w in ws)
        base = [w for w in ws if w.z < z0 + 0.25]
        cx, cy = sum(w.x for w in base) / len(base), sum(w.y for w in base) / len(base)
        z = NEAR_TOP if cy < 1 else 0.22
        hs = size / 2
        p = [dio.box(f'Bed_{t.name}_Grass', (size - 0.14, size - 0.14, 0.05), (cx, cy, z + 0.012), '#5f9a44', bevel=0)]
        for nm, sx, sy, ox, oy in (('L', 0.08, size, -hs + 0.04, 0), ('R', 0.08, size, hs - 0.04, 0),
                                   ('F', size - 0.16, 0.08, 0, -hs + 0.04), ('B', size - 0.16, 0.08, 0, hs - 0.04)):
            p.append(dio.box(f'Bed_{t.name}_Edge{nm}', (sx, sy, 0.08), (cx + ox, cy + oy, z + 0.02), '#cfc8ba',
                             bevel=0.01))
        bed = dio.join(p, f'Bed_{t.name}', apply=True)
        r = hs - 0.12
        tufts = dio.grass(f'Bed_{t.name}_Tufts', [(cx - r, cy - r, cx + r, cy + r)], 60, z + 0.037, seed=made + 11,
                          exclude=[(cx - 0.35, cy - 0.35, cx + 0.35, cy + 0.35)], height=(0.06, 0.14))
        for o in (bed, tufts):
            _move_to(o, 'TreeBeds')
        made += 1
    return f'tree beds: {made}'


def polish_walk():
    return [str(add_landmarks()), edge_kerb_meet(), row_floors(), row_pillars(), row_awnings(), tree_beds()]
