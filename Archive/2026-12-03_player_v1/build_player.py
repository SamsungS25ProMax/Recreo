"""Recreo player character (walkable town, 28 Nov 2026): a toy-like young adult built from simple parts with the
diorama kit, so it matches the town's look (vertex colours, DIO_Solid -> Recreo/3D/Diorama in Unity).

Run in Blender through the MCP:
    exec(open(r"D:/Recreo/Recreo/BlenderSource/Characters/build_player.py", encoding="utf-8").read())

Parts are separate objects so Unity can swing them while walking (CharacterWalkMotion):
    Player_Body  origin at the feet (0, 0, 0)
    Player_ArmL / Player_ArmR  origin at the shoulder
    Player_LegL / Player_LegR  origin at the hip joint
The figure faces -Y in Blender (eyes at -Y, backpack at +Y). Height about 1.55 m, head a little large so it reads from the isometric camera (the town is in metres).
export_player() writes Assets/_Project/Art/Models/Characters/PH_Character_Player.fbx (a placeholder: ASSET_TRACKER.md).
"""
import importlib.util, sys, os, math
import bpy
from mathutils import Vector

spec = importlib.util.spec_from_file_location("dio", r"D:/Recreo/Recreo/BlenderSource/Dioramas/dio_kit.py")
dio = importlib.util.module_from_spec(spec); sys.modules["dio"] = dio; spec.loader.exec_module(dio)

SHIRT = '#3f9a5c'    # Recreo green T-shirt
JEANS = '#3b5a86'
SKIN = '#c68a5e'
HAIR = '#2b2320'
SHOE = '#ecebe6'
SOLE = '#5b5f66'
PACK = '#c8453b'
EYE = '#1d1b1a'


def build():
    dio.clear_scene()
    dio.collection('Player')
    parts = {}

    # ---- body: hips, torso, neck, head, hair, eyes, backpack (all still relative to each other)
    body = [
        dio.box('hips', (0.34, 0.21, 0.15), (0, 0, 0.72), JEANS, bevel=0.04),
        dio.box('torso', (0.4, 0.24, 0.42), (0, 0, 0.98), SHIRT, bevel=0.08),
        dio.box('collar', (0.2, 0.15, 0.03), (0, -0.005, 1.195), SHIRT, bevel=0.012),
        dio.cyl('neck', 0.055, 0.08, (0, 0, 1.22), SKIN, verts=16),
        dio.ball('head', 0.2, (0, 0, 1.4), SKIN, scale=(1.0, 0.95, 1.04)),
        dio.ball('hair', 0.21, (0, 0.035, 1.465), HAIR, scale=(1.03, 0.98, 0.8)),
        dio.ball('fringe', 0.1, (0.05, -0.14, 1.525), HAIR, scale=(1.4, 0.6, 0.55)),
        dio.ball('eyeL', 0.026, (-0.07, -0.183, 1.4), EYE, segs=12),
        dio.ball('eyeR', 0.026, (0.07, -0.183, 1.4), EYE, segs=12),
        dio.box('pack', (0.3, 0.13, 0.32), (0, 0.18, 0.99), PACK, bevel=0.05),
        dio.box('pack_pocket', (0.21, 0.05, 0.12), (0, 0.255, 0.9), PACK, bevel=0.02),
    ]
    parts['Player_Body'] = dio.assemble(body, 'Player_Body', pivot=(0, 0, 0))

    # ---- arms: sleeve, forearm, hand; origin at the shoulder so Unity can swing them
    for side, sx in (('L', -1), ('R', 1)):
        sh = Vector((0.235 * sx, 0, 1.14))
        el = Vector((0.265 * sx, 0, 0.98))
        wr = Vector((0.275 * sx, 0, 0.82))
        arm = [
            dio.ball('shoulder' + side, 0.075, sh, SHIRT, segs=16),
            dio.limb('sleeve' + side, sh, el, 0.072, 0.066, SHIRT),
            dio.limb('fore' + side, el + Vector((0, 0, 0.02)), wr, 0.05, 0.044, SKIN),
            dio.ball('hand' + side, 0.05, wr + Vector((0, 0, -0.03)), SKIN, segs=14),
        ]
        o = dio.join(arm, 'Player_Arm' + side, apply=True)
        dio.set_origin(o, sh)
        parts[o.name] = o

    # ---- legs: jeans and a trainer; origin at the hip joint
    for side, sx in (('L', -1), ('R', 1)):
        hip = Vector((0.1 * sx, 0, 0.72))
        ank = Vector((0.105 * sx, 0, 0.12))
        leg = [
            dio.limb('thigh' + side, hip, ank, 0.078, 0.062, JEANS),
            dio.box('shoe' + side, (0.12, 0.25, 0.1), (0.105 * sx, -0.035, 0.065), SHOE, bevel=0.035),
            dio.box('sole' + side, (0.125, 0.255, 0.03), (0.105 * sx, -0.035, 0.015), SOLE, bevel=0.01),
        ]
        o = dio.join(leg, 'Player_Leg' + side, apply=True)
        dio.set_origin(o, hip)
        parts[o.name] = o

    return parts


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


if __name__ == "__main__" or True:
    PARTS = build()
