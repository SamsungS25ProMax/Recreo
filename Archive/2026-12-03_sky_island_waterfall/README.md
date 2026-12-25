# Sky island waterfall (archived 3 Dec 2026)

The developer asked on 3 Dec 2026: "Remove the waterfall, just a pond will do." The tutorial's sky island (D86) kept
its pond; the stream and the waterfall (the `Water_Fall` ribbon in `Diorama_SkyIsland.fbx`) were taken out of
`BlenderSource/Dioramas/build_sky_island.py`, `water()`.

- `SKY_Water.mat`: the stream and waterfall's material (Recreo/3D/Water, flow 0.9 m/s, ripple size 0.3 m, bank foam
  0.6, waterfall foam 0.85, opacity 0.8, foam streaks tiled 1.6 × 0.35). To bring the waterfall back, move it back to
  `Assets/_Project/Art/Materials/Dioramas/SkyIsland/` with its .meta, restore the ribbon in `water()` (the removed code is in `water_fall_code.py` here) and the
  material block in `SkyIslandTool.Materials()`.

The same day the leaf bushes (`Bush0`–`Bush6`, `sky_island_assets.leaf_bush`) were removed from the island too
("Remove the bush too"); they were generated geometry with no asset of their own, so nothing else is archived.
