"""22 Dec 2026 (D113 touch-up): lighter walk-area and litter models.

    blender -b Town_Walk.blend  --python-exit-code 1 -P optimise_town.py     (run ../Dioramas/touchup_shophouses.py first)
    blender -b Props_Town.blend --python-exit-code 1 -P optimise_town.py
"""
import sys

import bpy

sys.path.insert(0, r'D:/Recreo/Recreo/BlenderSource/Dioramas')
sys.path.insert(0, r'D:/Recreo/Recreo/BlenderSource/Town')
import dio_kit as dio

if 'Town_Walk' in bpy.data.filepath:
    import build_town_walk as walk
    dio.lighten({'Edge_Hedge': 0.4, 'Edge_Ixora': 0.6, 'Forest_Tree': 0.7})
    bpy.ops.wm.save_as_mainfile(filepath=bpy.data.filepath, compress=True)
    print('DONE export', walk.export_walk())
else:
    import build_town_props as props
    print('DONE export', props.export_props(game_tris=14000))
