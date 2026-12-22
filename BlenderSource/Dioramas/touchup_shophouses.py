"""22 Dec 2026 (D113 touch-up): the menu town's shophouse row, plain and in one colour.

    blender -b Diorama_Menu.blend      --python-exit-code 1 -P touchup_shophouses.py
    blender -b ../Town/Town_Walk.blend --python-exit-code 1 -P touchup_shophouses.py     (the row's two ends)

The first version that morning (a colour, a crown, tiles and a name for every shop) was too busy: "We are not making a
circus here". Now every shop has the same cream wall and green shutters, a stepped crown, plain pilasters, one cornice
and a flat window head; no signs, no names and no awnings. Party walls break up the long roof.
Everything new is named <shop>_Front, so running it again replaces it. Save and export are at the end of the file.
"""
import os
import sys

import bpy
from mathutils import Vector

sys.path.insert(0, r'D:/Recreo/Recreo/BlenderSource/Dioramas')
import dio_kit as dio

O = bpy.data.objects
WALL, CREAM, SHADE, SHUTTER, BASE, ROLLER, FRAME = ('#ecd3a4', '#f6eedc', '#d9cdb4', '#3f6f60', '#8d7a63', '#a9a79c',
                                                             '#5b4636')
HALF = 2.3


def span(o):
    xs = [(o.matrix_world @ Vector(c)).x for c in o.bound_box]
    return min(xs), max(xs)


def stretch(o, z0, z1):
    """Move the top and bottom of an upright part, keeping its width."""
    inv, mw = o.matrix_world.inverted(), o.matrix_world
    mid = sum((mw @ v.co).z for v in o.data.vertices) / len(o.data.vertices)
    for v in o.data.vertices:
        p = mw @ v.co
        p.z = z1 if p.z > mid else z0
        v.co = inv @ p


def shopfront(shop, b, coll, cx):
    """The ground floor (22 Dec 2026, later): the bars of the lit shopfronts hung free of their frame. The kopitiam
    (Shop1) gets a whole frame; the other lit "houses" are closed with a roller shutter like their neighbours."""
    if shop == 'Shop1':
        for o in [o for o in O if o.name.startswith('Shop1_ShopMullion')]:
            O.remove(o, do_unlink=True)
        for x in (cx - 1.88, cx - 0.62, cx + 0.62, cx + 1.88):                          # posts, floor to lintel
            b.box(x - 0.06, x + 0.06, 9.24, 9.4, 0.28, 3.2, FRAME)
        b.box(cx - 1.94, cx + 1.94, 9.25, 9.4, 2.72, 2.8, FRAME)                        # the transom rail
        b.box(cx - 1.94, cx + 1.94, 9.22, 9.4, 0.28, 0.4, FRAME)                        # the sill
        doors = O['Kopi_Doors']                                                         # its doors hang on the left post
        doors.location.x += cx - 1.84 - span(doors)[0]
        return
    for o in [o for o in O if o.name.startswith((shop + '_ShopGlass', shop + '_ShopFrame', shop + '_ShopMullion',
                                                 shop + '_ShutterRib')) or o.name == shop + '_Shutter']:
        O.remove(o, do_unlink=True)
    b.box(cx - 1.85, cx + 1.85, 9.33, 9.4, 0.28, 3.2, ROLLER)
    for k in range(13):                                                                 # slats: a lit face and a dark gap
        z = 0.5 + k * 0.2
        b.box(cx - 1.85, cx + 1.85, 9.3, 9.33, z, z + 0.16, ROLLER)
    b.box(cx - 1.95, cx + 1.95, 9.12, 9.4, 3.1, 3.42, SHADE)                            # the roller's box
    b.box(cx - 1.85, cx + 1.85, 9.26, 9.34, 0.28, 0.4, BASE)                            # the bottom rail and its handle
    b.box(cx - 0.2, cx + 0.2, 9.21, 9.27, 0.42, 0.48, FRAME)
    for sx in (-1, 1):                                                                  # the side tracks
        b.box(cx + sx * 1.9 - 0.06, cx + sx * 1.9 + 0.06, 9.24, 9.4, 0.28, 3.12, SHADE)


def front(shop, coll, last):
    """The front of one shop ('Shop3', 'Row_Shop2'); last: the right end of a row, which needs its own right edge."""
    x0, x1 = span(O[shop + '_Upper'])
    cx = (x0 + x1) / 2
    for o in [o for o in O if o.name.startswith(shop + '_')]:
        part = o.name[len(shop) + 1:]
        if part in ('Front', 'Name', 'Goods', 'Pediment', 'Sign', 'SignPanel'):
            O.remove(o, do_unlink=True)
        elif part in ('Upper', 'Ground', 'Parapet'):
            dio.paint(o, dio.col(WALL))
        elif part.startswith('PillarBase'):
            dio.paint(o, dio.col(BASE))
        elif part == 'Shutter' or part.startswith('ShutterRib'):
            dio.paint(o, dio.col(ROLLER))
        elif part.startswith('Shutter'):
            dio.paint(o, dio.col(SHUTTER))
        elif part.startswith('WinBar'):                       # the bars stopped short of their frames
            stretch(o, 4.8, 6.43)
    b = dio.Batch()
    for w, z0, z1 in ((1.35, 7.98, 8.36), (0.75, 8.36, 8.72)):                         # the stepped crown
        b.box(cx - w, cx + w, 6.98, 7.22, z0, z1, WALL)
        b.box(cx - w - 0.06, cx + w + 0.06, 6.92, 7.27, z1 - 0.02, z1 + 0.07, CREAM)
    for px in [x0] + ([x1] if last else []):
        b.box(px - 0.16, px + 0.16, 6.87, 7.03, 4.05, 7.24, CREAM)                      # a pilaster
        b.side([(7.24, 7.2), (16.2, 7.2), (16.2, 7.5), (11.73, 9.98), (7.24, 7.5)], px - 0.12, px + 0.12, SHADE)
    b.box(x0 + 0.16, x1 - 0.16, 6.8, 7.02, 7.08, 7.24, CREAM)                           # one cornice
    a, z = span(O[shop + '_WinFrame0'])[0], span(O[shop + '_WinFrame2'])[1]
    b.box(a - 0.05, z + 0.05, 6.72, 7.02, 6.56, 6.68, CREAM)                            # one flat head over the windows
    shopfront(shop, b, coll, cx)
    o = b.make(shop + '_Front')
    coll.objects.link(o)
    return o.name


walk = 'Town_Walk' in bpy.data.filepath
for o in [o for o in O if o.name.startswith(('Awn_Shop', 'Row_Awn_Shop'))]:
    O.remove(o, do_unlink=True)
if walk:
    made = [front(f'Row_Shop{n}', bpy.data.collections['Row'], n in (3,)) for n in (4, 5, 6, 1, 2, 3)]
else:
    row = [10, 7, 0, 1, 2, 3, 4, 5, 6, 8, 9]
    made = [front(f'Shop{n}', dio.collection(), n == 9) for n in row]
bpy.context.view_layer.update()
print('DONE clashes', [c for c in dio.clash_report(made) if c[1][:c[1].rfind('_')] != c[0][:-6] and not c[1].startswith(('Shop', 'Row_Shop'))])
print('DONE floats', dio.float_report(made))
bpy.ops.wm.save_as_mainfile(filepath=bpy.data.filepath, compress=True)
