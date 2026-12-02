"""The Recycling Corner moves to the hedge kerb (30 Nov 2026, Iteration 56; the developer: "Put the landmark cage near
the ref edge kerb", then "Move the spot too").

The drop-off cage (Landmark_Cage, Town/build_town_walk.py → recycling_cage()) stood by the four grouped bins at x 2.85 to
5.6, y -4.3 to -2.45. It now stands against the kerb at the near pavement's back edge (the kerb runs along y -13.0;
the hedge is behind it), at x -1.3 to 1.45, y -12.8 to -10.95: the same cage moved straight across, its front with the
wide bars still facing the walking camera. Its contents, the menu town's drop-off boxes (Drop_Box0/1, Drop_Bundle0/1,
Drop_Crate, which this file holds), move with it by the same offset.

The Challenge spot (Editor/TownTool.cs → Spots, Town/sample_spot_ground.py → SPOTS) moves to Blender (3.9, -9.9),
Unity rig-local (-3.9, 9.9): right of the cage, so from the camera (12 m up, 15 m back and 4 m to the right of the
player) the cage never stands between the camera and the litter pile (about 0.3 m of pavement between them); the
stand point (2 m toward the camera) is 1.1 m from the kerb.

Run once in Diorama_Menu.blend through the Blender MCP (a second run would move the boxes again):
    exec(open(r"D:/Recreo/Recreo/BlenderSource/Dioramas/move_recycling_corner.py", encoding="utf-8").read())
    move_drop_boxes()
    turn_drop_boxes()
"""
import bpy
from mathutils import Vector

OLD_CAGE = (2.85, -4.3)          # x0, front y of the cage before
NEW_CAGE = (-1.3, -12.8)         # after: x0 2.75 m wide, front 0.2 m off the kerb (y -13.0)
DELTA = Vector((NEW_CAGE[0] - OLD_CAGE[0], NEW_CAGE[1] - OLD_CAGE[1], 0.0))
DROP = ('Drop_Box0', 'Drop_Box1', 'Drop_Bundle0', 'Drop_Bundle1', 'Drop_Crate')


CAGE_MID = Vector((NEW_CAGE[0] + 2.75 / 2, NEW_CAGE[1] + 1.85 / 2, 0.0))


def turn_drop_boxes():
    """Then (same day, the developer: "Please turn the cage backward") the cage is turned round on the spot, its front
    to the street: its contents turn with it, 180 degrees about the cage's middle (run once, after move_drop_boxes)."""
    from mathutils import Matrix
    M = Matrix.Translation(CAGE_MID) @ Matrix.Rotation(3.141592653589793, 4, 'Z') @ Matrix.Translation(-CAGE_MID)
    turned = []
    for n in DROP:
        o = bpy.data.objects.get(n)
        if o is not None:
            o.matrix_world = M @ o.matrix_world
            turned.append(n)
    bpy.context.view_layer.update()
    return turned


def move_drop_boxes():
    moved = []
    for n in DROP:
        o = bpy.data.objects.get(n)
        if o is None:
            continue
        o.matrix_world = Matrix_translate(DELTA) @ o.matrix_world
        moved.append(n)
    bpy.context.view_layer.update()
    return moved


def Matrix_translate(v):
    from mathutils import Matrix
    return Matrix.Translation(v)
