# Old red bicycle (3D model)

- Source: Sketchfab, "Old red bicycle", UID `577376dfd2f142359dbac143a49a2489`
  (https://sketchfab.com/3d-models/old-red-bicycle-577376dfd2f142359dbac143a49a2489), imported on 30 Nov 2026 through
  the Blender MCP's Sketchfab import (glTF with a 4096 × 4096 base colour, metal/roughness and normal texture).
- Creator: patrakeevasveta.
- Licence: Creative Commons Attribution 4.0 (CC BY 4.0), https://creativecommons.org/licenses/by/4.0/ (`LICENSE.txt`
  in this folder; Sketchfab lists it as "CC Attribution"). Free to use and change in a game, as long as the credit
  below is shown.
- Files: none kept here. The download is not stored in the project; the cleaned mesh is in
  `BlenderSource/Dioramas/Bicycle_Roadster.blend` (made by `bicycle_roadster.py`, which also records every change) and
  in the game through `Art/Models/Dioramas/Diorama_Menu.fbx` (object `Det_Bicycle`, joined into `Static_Solid`).
- **Where it is used (30 Nov 2026, Iteration 58):** the menu town's bicycle on the near pavement, seen in the main menu
  and the walkable town (MainMenu scene).
- **Changes made:** taken out of its Sketchfab hierarchy and set at 1.8 m long; the base colour texture averaged per
  face into vertex colours (Recreo's `Recreo/3D/Diorama` shader uses no textures), the red lifted from a deep oxblood
  to the town's red and the saddle and grips a little lighter; the two see-through discs with painted spokes replaced by
  72 modelled spokes; seams welded and the faces' winding made consistent; the rear mudguard moved 2.5 mm onto its stays;
  coplanar washers, caps and plates lifted 1.2-6 mm off their neighbours; pitched 0.71 degrees so both tyres touch the
  ground, a kickstand added and the bicycle leaned 4 degrees onto it.
- Credit for the report and the credits screen: "Old red bicycle"
  (https://sketchfab.com/3d-models/old-red-bicycle-577376dfd2f142359dbac143a49a2489) by patrakeevasveta, licensed under
  CC BY 4.0 (http://creativecommons.org/licenses/by/4.0/); modified.
