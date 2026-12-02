"""The menu town's polish (28 Nov 2026), after the developer's screenshots of the walkable town:
"the yellow and black block is not connected. The building should also connect (pilar) and the floor is also
seperated. Electric pole is also floating and on the road ... Remove the dirt grey thing under the tree" and "The
place holder tree is also planted on the cement thing".

Run in Diorama_Menu.blend through the Blender MCP:
    exec(open(r"D:/Recreo/Recreo/BlenderSource/Dioramas/menu_town_polish.py", encoding="utf-8").read())
    polish_all()
then save (compress=True) and export with dio_kit: dio.export('Menu'). Each step checks what is already done, so the
script is safe to run again.

- Kerb: the blocks were 0.98 m with 2 cm gaps and stood 8 cm above the pavement; now each is 1.00 m (they meet, the
  bevels read as joints) and 1 cm above its pavement (near 0.18 m, far 0.22 m).
- Arcade: each shop had its own pillar at both ends, so two pillars stood side by side at every party wall, and the
  arcade floors had 5 cm gaps. Now one pillar (with its base and capital) stands on each party wall, and the floors
  meet.
- Electric poles: they stood in the road (y 3.4, 17 cm above the road's top); now on the far pavement between the
  drain covers and the arcade (y 5.3), standing on it; the wires move with them.
- Street trees: the tree pits (soil and an iron grate) are replaced by grass beds with a low concrete edge.
- Found on the way (the same day): the scooters parked where the first pole now stands moved 0.9 m left; the awnings
  stretched back into their pillars (they hung in the air once the pillars moved onto the party walls); the pavement's
  groove strips (1.3 cm proud) and the drain covers (3 cm proud) lowered to 4-5 mm, so the litter piles lie flat on
  them instead of cutting into them.
"""
import bpy, bmesh, math, sys, importlib.util
from mathutils import Vector


def _load(name, path):
    spec = importlib.util.spec_from_file_location(name, path)
    m = importlib.util.module_from_spec(spec); sys.modules[name] = m; spec.loader.exec_module(m)
    return m


dio = _load('dio', r"D:/Recreo/Recreo/BlenderSource/Dioramas/dio_kit.py")

PAVE_NEAR, PAVE_FAR = 0.18, 0.22          # the pavements' tops
POLE_Y = 5.3                               # the poles' new line on the far pavement


def bounds(o):
    pts = [o.matrix_world @ Vector(c) for c in o.bound_box]
    return (Vector((min(p.x for p in pts), min(p.y for p in pts), min(p.z for p in pts))),
            Vector((max(p.x for p in pts), max(p.y for p in pts), max(p.z for p in pts))))


def move(o, d):
    o.matrix_world.translation += d


def kerb_flush():
    """Kerb blocks 1.00 m long (touching) and 1 cm above their pavement."""
    done, n = set(), 0
    for o in [o for o in bpy.data.objects if o.name.startswith('Kerb_') and o.type == 'MESH']:
        lo, hi = bounds(o)
        top = (PAVE_NEAR if lo.y < 1 else PAVE_FAR) + 0.01
        if abs((hi.x - lo.x) - 1.0) < 0.004 and abs(hi.z - top) < 0.004:
            continue
        if o.data.name in done:
            continue
        done.add(o.data.name)
        mw, inv = o.matrix_world, o.matrix_world.inverted()
        cx = (lo.x + hi.x) / 2
        sx = 1.0 / (hi.x - lo.x)
        sz = (top - lo.z) / (hi.z - lo.z)
        for v in o.data.vertices:
            w = mw @ v.co
            w.x = cx + (w.x - cx) * sx
            w.z = lo.z + (w.z - lo.z) * sz
            v.co = inv @ w
        o.data.update()
        n += 1
    return f'kerb blocks reshaped: {n}'


def close_floor_gaps():
    """Arcade floors stretched to their shop's own width (its Ground block), so neighbours meet (they had 5 cm gaps).
    Some floors shared one mesh, so each gets its own copy first."""
    n = 0
    for o in [o for o in bpy.data.objects if o.name.endswith('_ArcadeFloor')]:
        g = bpy.data.objects.get(o.name.replace('_ArcadeFloor', '_Ground'))
        if g is None:
            continue
        if o.data.users > 1:
            o.data = o.data.copy()
        gx = [(g.matrix_world @ v.co).x for v in g.data.vertices]
        mw, inv = o.matrix_world.copy(), o.matrix_world.inverted()
        ws = [mw @ v.co for v in o.data.vertices]
        lo, hi = min(w.x for w in ws), max(w.x for w in ws)
        if abs(lo - min(gx)) < 0.002 and abs(hi - max(gx)) < 0.002:
            continue
        for v, w in zip(o.data.vertices, ws):
            w = w.copy()
            w.x = min(gx) + (w.x - lo) / (hi - lo) * (max(gx) - min(gx))
            v.co = inv @ w
        o.data.update()
        n += 1
    return f'floors fitted: {n}'


def share_pillars():
    """At each party wall the right-hand pillar of one shop and the left-hand pillar of the next stood side by side;
    the first moves onto the wall line (its base and capital with it) and the second is removed."""
    n = 0
    shops = sorted({o.name.split('_')[0] for o in bpy.data.objects if o.name.endswith('_Pillar1')})
    for s in shops:
        p1 = bpy.data.objects.get(s + '_Pillar1')
        if p1 is None:
            continue
        c1 = (bounds(p1)[0] + bounds(p1)[1]) / 2
        for o in bpy.data.objects:
            if not o.name.endswith('_Pillar0') or o.name.startswith(s + '_'):
                continue
            c0 = (bounds(o)[0] + bounds(o)[1]) / 2
            if abs(c0.x - c1.x) < 0.6 and abs(c0.y - c1.y) < 0.05:
                other = o.name.split('_')[0]
                d = Vector(((c0.x - c1.x) / 2, 0, 0))
                for part in ('Pillar1', 'PillarBase1', 'Capital1'):
                    q = bpy.data.objects.get(f'{s}_{part}')
                    if q is not None:
                        move(q, d)
                for part in ('Pillar0', 'PillarBase0', 'Capital0'):
                    q = bpy.data.objects.get(f'{other}_{part}')
                    if q is not None:
                        bpy.data.objects.remove(q, do_unlink=True)
                n += 1
                break
    return f'pillars shared: {n}'


def poles_to_pavement():
    """The electric poles and their wires from the road onto the far pavement."""
    poles = [o for o in bpy.data.objects if o.name.startswith('WirePole')]
    if not poles:
        return 'no poles'
    y = (bounds(poles[0])[0].y + bounds(poles[0])[1].y) / 2
    dy = POLE_Y - y
    if abs(dy) < 0.01:
        return 'poles already on the pavement'
    for o in poles + [o for o in bpy.data.objects if o.name.startswith('Wire') and not o.name.startswith('WirePole')]:
        move(o, Vector((0, dy, 0)))
    for o in poles:                                   # stand on the pavement
        lo = bounds(o)[0]
        move(o, Vector((0, 0, PAVE_FAR - 0.005 - lo.z)))
    return f'poles moved {dy:+.2f} m'


def tree_beds():
    """Each street tree's pit (soil and an iron grate) becomes a grass bed with a low concrete edge."""
    n = 0
    for pit in [o for o in bpy.data.objects if o.name.startswith('Det_TreePit_')]:
        tree = pit.name[len('Det_TreePit_'):]
        lo, hi = bounds(pit)
        cx, cy, size = (lo.x + hi.x) / 2, (lo.y + hi.y) / 2, hi.x - lo.x
        z = PAVE_NEAR if cy < 1 else PAVE_FAR
        bpy.data.objects.remove(pit, do_unlink=True)
        hs = size / 2
        p = [dio.box(f'Det_TreeBed_{tree}_Grass', (size - 0.14, size - 0.14, 0.05), (cx, cy, z + 0.012), '#5f9a44',
                     bevel=0)]
        for nm, sx, sy, ox, oy in (('L', 0.08, size, -hs + 0.04, 0), ('R', 0.08, size, hs - 0.04, 0),
                                   ('F', size - 0.16, 0.08, 0, -hs + 0.04), ('B', size - 0.16, 0.08, 0, hs - 0.04)):
            p.append(dio.box(f'Det_TreeBed_{tree}_Edge{nm}', (sx, sy, 0.08), (cx + ox, cy + oy, z + 0.02), '#cfc8ba',
                             bevel=0.01))
        bed = dio.join(p, f'Det_TreeBed_{tree}', apply=True)
        r = size / 2 - 0.12
        tufts = dio.grass(f'Det_TreeBed_{tree}_Tufts', [(cx - r, cy - r, cx + r, cy + r)], 45, z + 0.037,
                          seed=n + 5, exclude=[(cx - 0.3, cy - 0.3, cx + 0.3, cy + 0.3)], height=(0.06, 0.14))
        for o in (bed, tufts):
            for c in list(o.users_collection):
                c.objects.unlink(o)
            dio.collection().objects.link(o)
        n += 1
    return f'tree beds: {n}'


def scooters_clear_pole(dx=-0.9):
    """The parked scooters Det_Scooter0-2 stood where WirePole0 now is; they move left together."""
    s = [o for o in bpy.data.objects if o.name.startswith('Det_Scooter')]
    if s and bounds(s[0])[0].x < -16.0:
        return 'scooters already moved'
    for o in s:
        move(o, Vector((dx, 0, 0)))
    return f'scooters moved: {len(s)}'


def awnings_into_pillars():
    """Each awning reaches 5 cm into the pillars on both sides (they ended short once the pillars moved)."""
    def vb(o):
        ws = [o.matrix_world @ v.co for v in o.data.vertices]
        return min(w.x for w in ws), max(w.x for w in ws)
    cents = sorted(sum(vb(o)) / 2 for o in bpy.data.objects
                   if o.type == 'MESH' and '_Pillar' in o.name and 'Base' not in o.name)
    n = 0
    for a in [o for o in bpy.data.objects if o.name.startswith('Awn_')]:
        if a.data.users > 1:
            a.data = a.data.copy()
        lo, hi = vb(a)
        mid = (lo + hi) / 2
        left = max((c for c in cents if c < mid), default=None)
        right = min((c for c in cents if c > mid), default=None)
        if left is None or right is None or right - left > 6:
            continue
        nl, nr = left + 0.05, right - 0.05
        mw, inv = a.matrix_world.copy(), a.matrix_world.inverted()
        for v in a.data.vertices:
            w = mw @ v.co
            w.x = nl + (w.x - lo) / (hi - lo) * (nr - nl)
            v.co = inv @ w
        a.data.update()
        n += 1
    return f'awnings: {n}'


def flatten(prefix, top):
    """Lowers every object named prefix* so its top is at `top` (its bottom stays)."""
    done, n = set(), 0
    for o in [o for o in bpy.data.objects if o.name.startswith(prefix) and o.type == 'MESH']:
        if o.data.name in done:
            continue
        done.add(o.data.name)
        mw, inv = o.matrix_world.copy(), o.matrix_world.inverted()
        ws = [mw @ v.co for v in o.data.vertices]
        lo, hi = min(w.z for w in ws), max(w.z for w in ws)
        if hi <= top + 1e-4:
            continue
        for v, w in zip(o.data.vertices, ws):
            w = w.copy()
            w.z = lo + (w.z - lo) * (top - lo) / (hi - lo)
            v.co = inv @ w
        o.data.update()
        n += 1
    return n


def polish_all():
    out = [kerb_flush(), close_floor_gaps(), share_pillars(), poles_to_pavement(), tree_beds(), scooters_clear_pole(),
           awnings_into_pillars(), f"grooves lowered: {flatten('PavementGroove', 0.1845)}",
           f"drain covers lowered: {flatten('DrainCover', 0.224)}"]
    bpy.context.view_layer.update()
    return out
