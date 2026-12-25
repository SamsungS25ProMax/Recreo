# Poly Haven textures and models (CC0)

Downloaded on 3 Dec 2026 for the tutorial's sky island (D86), with the developer's approval ("Textured and asset
can be imported"; later the same day: "use imported trees", "Lantern need details too", "Flowers and bush look too
ugly. It need to be detailed"). All files are 1k JPGs from polyhaven.com.

Licence: **CC0 1.0** (public domain, https://polyhaven.com/license). No credit is required; the game's credits
(`CreditsTool`, `credits.models.body`) name every author anyway.

## How they are used

- **Textures** (this folder, `Textures/`): the diffuse (colour) map is the Diorama shader's `_BaseMap`; since the
  3 Dec polish the OpenGL normal map (`_nor_gl_`) is its `_BumpMap` too (imported as Normal map). The roughness/AO
  (`_arm_`, `_rough_`) maps are not used in Unity: the toon shading has no roughness.
- **Models**: their source glTFs are kept outside Assets, in `BlenderSource/ThirdParty/PolyHaven/<id>/`.
  `BlenderSource/Dioramas/sky_island_assets.py` loads them in headless Blender, thins them for the game (Decimate,
  a share of the leaves kept) and places them; they reach Unity inside `Diorama_SkyIsland.fbx`, not as separate
  models. Only their colour and normal pictures are copied here.

## Textures (surfaces)

| File | Asset | Author | Page | Used for |
|---|---|---|---|---|
| `castle_wall_slates_diff_1k.jpg`, `_nor_gl_` | Castle Wall Slates | Rob Tuytel | https://polyhaven.com/a/castle_wall_slates | the bridge, its parapets and posts, the tower's walls (SKY_Stone) |
| `aerial_rocks_02_diff_1k.jpg`, `_nor_gl_` | Aerial Rocks 02 | Rob Tuytel | https://polyhaven.com/a/aerial_rocks_02 | the islands' rocky undersides (SKY_Rock) |
| `leafy_grass_diff_1k.jpg`, `_nor_gl_` | Leafy Grass | Charlotte Baglioni | https://polyhaven.com/a/leafy_grass | the islands' grass tops (SKY_Grass) |
| `red_slate_roof_tiles_01_diff_1k.jpg`, `_nor_gl_` | Red Slate Roof Tiles 01 | Rob Tuytel | https://polyhaven.com/a/red_slate_roof_tiles_01 | the tower's roof (SKY_Roof) |
| `old_planks_02_diff_1k.jpg`, `_nor_gl_` | Old Planks 02 | Rob Tuytel | https://polyhaven.com/a/old_planks_02 | the door, the sign, the bench (SKY_Wood) |
| `stone_pathway_diff_1k.jpg` | Stone Pathway | Amal Kumar | https://polyhaven.com/a/stone_pathway | the bridge's deck (SKY_Path) |
| `rocky_trail_diff_1k.jpg`, `_nor_gl_` | Rocky Trail | Amal Kumar | https://polyhaven.com/a/rocky_trail | the worn trails on both islands (SKY_Trail, see-through edges); replaced the hexagonal stepping stones on 3 Dec |

## Models (their pictures here, their meshes in the island's FBX)

| Files | Asset | Authors | Page | Used for |
|---|---|---|---|---|
| `island_tree_02_diff/nor_gl`, `_leaves_`, `_branches_` | Island Tree 02 | Rob Tuytel, Rico Cilliers | https://polyhaven.com/a/island_tree_02 | the two trees (TreeA, TreeB, a warmer copy), a quarter of the leaves kept (PH_TreeBark, PH_TreeLeaves, PH_TreeBranches) |
| `flower_gazania_diff/nor_gl` | Flower Gazania | James Ray Cock, Jenelle van Heerden | https://polyhaven.com/a/flower_gazania | flower patches, the tower's pots (PH_Gazania) |
| `periwinkle_plant_diff/nor_gl` | Periwinkle Plant | Amal Kumar | https://polyhaven.com/a/periwinkle_plant | flower patches, the tower's pots (PH_Periwinkle) |
| `celandine_01_diff/nor_gl` | Celandine 01 | Rob Tuytel, Rico Cilliers | https://polyhaven.com/a/celandine_01 | flower patches (PH_Celandine) |
| `dandelion_01_diff/nor_gl` | Dandelion 01 | Rob Tuytel, Rico Cilliers | https://polyhaven.com/a/dandelion_01 | flower patches (PH_Dandelion) |
| `fern_02_diff/nor_gl` | Fern 02 | Rob Tuytel, Rico Cilliers | https://polyhaven.com/a/fern_02 | ferns by the pond and the tower, a pot (PH_Fern) |
| `wooden_lantern_01_diff/nor_gl`, `_glass_diff` | Wooden Lantern 01 | James Ray Cock | https://polyhaven.com/a/wooden_lantern_01 | the six bridge lanterns, 1.3 × its size, with a candle and flame of our own (PH_Lantern, PH_LanternGlass) |
| `rock_moss_set_01_diff/nor_gl` | Rock Moss Set 01 | Kless Gyzen | https://polyhaven.com/a/rock_moss_set_01 | the pond's ring of rocks and pebbles, the floating rocks (PH_MossRock) |

Downloaded but not used (kept in `BlenderSource/ThirdParty/PolyHaven/` for later): Moss 01 (Rob Tuytel) and Shrub
Sorrel 01 (Rico Cilliers).

Source URLs: `https://api.polyhaven.com/files/<id>` lists each file; downloads come from `https://dl.polyhaven.org/`
(fetched with `curl -4`: the IPv6 route fails here).
