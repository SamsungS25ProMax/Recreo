# Free Low Poly Forest (3D models)

- Source: Sketchfab, https://skfb.ly/oq6IA ("Free Low Poly Forest"), downloaded on 26 Nov 2026.
- Creator: purepoly (Pure Poly).
- Licence: Creative Commons Attribution 4.0 (CC BY 4.0), https://creativecommons.org/licenses/by/4.0/ (`LICENSE.txt`
  in this folder). Free to use and change in a game, as long as the credit below is shown.
- Files, unchanged from the download: `source/Mining_Pack_Free.fbx` (the creator's file name; one binary FBX, 7.4,
  centimetres, a whole forest scene of 1,249 objects, about 1.06 million triangles) and
  `textures/PP_Color_Palette.png` (256 × 256 colour palette). All models share one material, `PP_Standard_Material`,
  coloured through their UVs on the palette; the meshes have no vertex colours.
- Used in Recreo: only six meshes, the clean single copies named `.001` in the FBX (the rest of the scene is not used):

  | Mesh | Triangles | Size (W × D × H) |
  |---|---|---|
  | PP_Tree_02.001 | 1,704 | 4.3 × 4.0 × 7.1 m |
  | PP_Tree_10.001 | 1,576 | 3.6 × 3.7 × 6.2 m |
  | PP_Birch_Tree_05.001 | 1,520 | 5.0 × 4.3 × 8.3 m |
  | PP_Birch_Tree_06.001 | 1,890 | 5.9 × 5.2 × 8.9 m |
  | PP_Grass_11.001 | 440 | 0.3 × 0.4 × 0.4 m |
  | PP_Grass_15.001 | 534 | 0.4 × 0.4 × 0.4 m |

- **Where it is used (28 Nov 2026, Iteration 51, D78):** the walkable town in the MainMenu scene, through
  `Art/Models/Town/Town_Walk.fbx` (built by `BlenderSource/Town/build_town_walk.py` → `add_forest()`): 12 trees at the
  two ends of the street (`Walk_TreesLeft`, `Walk_TreesRight`) and 40 grass clumps in the hedge's gaps and on the verge
  (`Walk_Grass`).
- **Changes made:** only the six meshes above are used; each is scaled to metres, its origin moved to the middle of its
  base, and the palette texture baked into its vertex colours (sampled at each corner's UV) so it draws with Recreo's
  `Recreo/3D/Diorama` shader (toon shading, ink, haze); the two "birch" meshes are used as they are (they look like
  conifers). The FBX and the palette in this folder are unchanged.
- Credit for the report and the credits screen: "Free Low Poly Forest" (https://skfb.ly/oq6IA) by purepoly, licensed
  under CC BY 4.0 (http://creativecommons.org/licenses/by/4.0/).
