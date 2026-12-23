"""The shophouses' three air conditioners (23 Dec 2026, D126), after the developer: "the air conditioner in the main menu
town doesn't look as detailed". Each AirCon<n> of Diorama_Menu.blend is built again in its own place: a rounded outdoor
unit sitting on the ledge over the shopfront, under the window sill, its fan in a dark well behind a round guard, slots in its side, a service cover, and
two pipes that bend from the cover into the wall (the old pipe hung in the air in front of the shutters).

    blender -b Diorama_Menu.blend -P menu_aircons.py       (saves nothing: the caller saves and exports)
"""
import math, random, sys
import bpy
from mathutils import Vector

dio = sys.modules['dio']
WALL, LEDGE = 7.0, 4.06                         # the upper wall's face, the top of the ledge below it
BODY, EDGE, WELL, STEEL = '#eceee8', '#c9cfcc', '#3a444c', '#8a9298'


def unit(name, cx, cz, seed):
    """cx, cz: the middle of the cabinet (0.86 x 0.27 x 0.50), which stands 3 cm off the wall."""
    rnd = random.Random(seed)
    y0, y1 = WALL - 0.30, WALL - 0.03           # front, back
    w, h = 0.43, 0.25
    fx, r = cx - 0.12, 0.2                    # the fan's middle
    p = [dio.box(f'{name}_Body', (2 * w, y1 - y0, 2 * h), (cx, (y0 + y1) / 2, cz), BODY, bevel=0.025, segments=2),
         dio.box(f'{name}_Top', (2 * w + 0.02, y1 - y0 + 0.02, 0.022), (cx, (y0 + y1) / 2, cz + h), EDGE, bevel=0.008, segments=1)]
    b = dio.Batch()
    ring = lambda rad, y, n=24: [(fx + math.cos(k / n * math.tau) * rad, y, cz + math.sin(k / n * math.tau) * rad) for k in range(n)]
    b.quad(ring(r, y0 - 0.004), WELL)                                        # the well, then the blades, then the hub
    for k in range(5):
        a = k / 5 * math.tau + rnd.random()*0.2
        tip = lambda t, q: (fx + math.cos(a + t) * r * q, y0 - 0.010, cz + math.sin(a + t) * r * q)
        b.quad([tip(0, 0.2), tip(0.05, 0.93), tip(0.5, 0.93), tip(0.75, 0.6), tip(0.9, 0.2)], '#717d86')
    b.quad(ring(0.05, y0 - 0.016, 10), EDGE)
    for x in range(6):                                                       # slots in the front's narrow side
        b.face(cx + 0.17, cx + 0.36, cz - 0.19 + x * 0.04, cz - 0.174 + x * 0.04, y0 - 0.004, '#8d979c')
    b.face(cx + 0.17, cx + 0.36, cz + 0.12, cz + 0.165, y0 - 0.004, '#3f7fb5')    # the maker's plate, no name on it
    for sx in (-1, 1):                                                       # slots in both ends
        for k in range(6):
            z, x = cz - 0.16 + k * 0.06, cx + sx * (w + 0.004)
            q = [(x, y0 + 0.06, z), (x, y1 - 0.06, z), (x, y1 - 0.06, z + 0.022), (x, y0 + 0.06, z + 0.022)]
            b.quad(q if sx > 0 else q[::-1], '#8d979c')
    m = b.make(f'{name}_Face')
    bpy.context.scene.collection.objects.link(m)
    p.append(m)
    for k, q in enumerate((1.0, 0.72, 0.42)):                                # the guard: three rings and four bars
        p.append(dio.tube(f'{name}_Ring{k}', [Vector(c) for c in ring(r * q, y0 - 0.026, 18)] + [Vector(ring(r * q, y0 - 0.026, 18)[0])],
                          0.0065 if k else 0.011, EDGE, sides=4, caps=False))
    for k in range(4):
        a = k / 4 * math.pi + math.pi / 8
        d = Vector((math.cos(a), 0, math.sin(a))) * (r + 0.004)
        c = Vector((fx, y0 - 0.028, cz))
        p.append(dio.limb(f'{name}_Bar{k}', c - d, c + d, 0.005, 0.005, EDGE, verts=4))
    for sx in (-0.28, 0.28):                                                 # two rubber feet on the ledge
        p.append(dio.box(f'{name}_Foot{sx}', (0.07, 0.23, 0.036), (cx + sx, WALL - 0.14, cz - h - 0.016), '#4a4f52', bevel=0))
    # the service cover on the right end and the two wrapped pipes, down and into the wall
    ex = cx + w
    p.append(dio.box(f'{name}_Cover', (0.03, 0.14, 0.18), (ex + 0.013, y1 - 0.12, cz - 0.08), EDGE, bevel=0.006, segments=1))
    for k, (dy, rad, colour) in enumerate(((-0.15, 0.017, '#e2dfd4'), (-0.09, 0.012, '#b9793f'))):
        pts = [(ex + 0.02, y1 + dy, cz - 0.05 - k * 0.04), (ex + 0.075 + k * 0.035, y1 + dy, cz - 0.05 - k * 0.04), (ex + 0.075 + k * 0.035, y1 + dy, cz - 0.19),
               (ex + 0.075 + k * 0.035, WALL + 0.02, cz - 0.19)]
        p.append(dio.tube(f'{name}_Pipe{k}', dio.rounded(pts, 0.035, steps=3), rad, colour, sides=6))
    p.append(dio.cyl(f'{name}_Sleeve', 0.06, 0.012, (ex + 0.092, WALL - 0.005, cz - 0.19), '#d8d3c6', verts=10, bevel=0,
                     rot=(math.pi / 2, 0, 0)))
    return dio.join(p, name)


def rebuild():
    out = {}
    for k, name in enumerate(('AirCon0', 'AirCon2', 'AirCon5')):
        old = bpy.data.objects[name]
        coll, x0 = old.users_collection[0], min((old.matrix_world @ Vector(c)).x for c in old.bound_box)
        if old.get('v2'):
            continue
        me = old.data
        bpy.data.objects.remove(old, do_unlink=True)
        bpy.data.meshes.remove(me)
        o = unit(name, x0 + 0.40, LEDGE + 0.034 + 0.25, k)
        o['v2'] = True
        for c in list(o.users_collection):
            c.objects.unlink(o)
        coll.objects.link(o)
        out[name] = sum(len(f.vertices) - 2 for f in o.data.polygons)
    return out
