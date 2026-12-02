"""Menu town fixes for the walkable town (28 Nov 2026, Iteration 51), at the developer's request after walking it:
- "the 4 coloured bin should be grouped together instead of separated": the four bins (two pairs 18 m apart) now stand
  in one row under the recycling sign, in the game's order left to right on screen (Paper, Plastic & Metal, Glass,
  General Waste); the drop-off boxes and crate move 2.4 m right and the bicycle 2 m right to make room;
- "the motorcycle at the right side should be removed": the three scooters parked on the far pavement's right
  (Det_Scooter3-5, x 11-15) are deleted; the left group stays;
- "the floor also have a missing strip": the paving lines along y ran 25 m back, past the pavement's end (13 m) onto
  the grass, and the cross lines stopped 5.9 m from the kerb, so most of the pavement read as long stripes. The lines
  now stop at the pavement's edge and five more cross lines continue the 1.2 m spacing (2 x 1.2 m slabs throughout).

Safe to run again (moves go to fixed places). Run in Diorama_Menu.blend through the Blender MCP:
    exec(open(r"D:/Recreo/Recreo/BlenderSource/Dioramas/menu_walk_fixes.py", encoding="utf-8").read())
then save and export with dio_kit: dio.export('Menu').
"""
import bpy

O = bpy.data.objects

for n in ('Det_Scooter3', 'Det_Scooter4', 'Det_Scooter5'):
    if O.get(n):
        O.remove(O[n], do_unlink=True)

for n, x in (('Bin_PAPER', -1.74), ('Bin_PLASTIC_METAL', -0.58), ('Bin_GLASS', 0.58), ('Bin_GENERAL', 1.74)):
    b = O[n]
    b.location = (x, -3.45, 0.18)

# drop-off pile: first places (closeups script) + 2.4 m; bicycle: x 4.8 + 2.0
DROP_X = {'Drop_Box0': 1.03, 'Drop_Box1': 1.85, 'Drop_Bundle0': 1.05, 'Drop_Bundle1': 1.07, 'Drop_Crate': 2.6}
for n, x in DROP_X.items():
    if O.get(n):
        O[n].location.x = x + 2.4
O['Det_Bicycle'].location.x = 6.8

for o in [o for o in O if o.name.startswith('PavementGroove_X')]:
    mw = o.matrix_world
    inv = mw.inverted()
    for v in o.data.vertices:
        w = mw @ v.co
        if w.y < -12.9:
            w.y = -12.96
            v.co = inv @ w
    o.data.update()

src = O['PavementGroove_Y0']   # y -5.9
for k, y in enumerate((-7.1, -8.3, -9.5, -10.7, -11.9), start=4):
    name = f'PavementGroove_Y{k}'
    if O.get(name):
        O.remove(O[name], do_unlink=True)
    c = src.copy()
    c.data = src.data.copy()
    c.name = name
    c.location.y = src.location.y + (y - (-5.9))
    for coll in src.users_collection:
        coll.objects.link(c)
