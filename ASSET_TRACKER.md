# Recreo Asset Tracker

The working list of every **placeholder** that needs real art or sound, and every **finished asset that needs
updating**. Started 8 Nov 2026 from a scan of the project (the files below were checked in `Assets/_Project/`).

- This file is the to-do list. `DEVELOPMENT_LOG.md` §A8 is the record for the report (final source, tool, licence,
  process screenshot). When an asset is replaced, update both.
- **Status:** ⬜ to do · 🟨 being made · 🔍 made, to check in Unity · ✅ replaced and seen in the game · ➖ keep as it is.
- **Priority:** **P1** seen all the time (do first) · **P2** seen often · **P3** rare, or fine as it is for now.
- The canvas is designed at **1920 × 1080** (it scales to other screens), so sizes below are for that.

---

## 1. What to use for each kind of asset

You'll make the 3D in Blender. For everything else, a suggestion per kind of asset (all free):

| Kind | Recommended | Alternatives | Licence to check |
|---|---|---|---|
| 3D items and bins | **Blender** (you) | — | Your own work |
| Level backgrounds (campus, kitchen, gotong-royong) | **Blender**: a simple low-poly scene, rendered at 1920 × 1080. Same style as the 3D items, so the game looks like one set | An AI image tool (D19 allows AI art; keep the prompts and dates for the disclosure). Or your own photos (a generic campus, a kitchen), softened in an editor | Own work; for AI, the tool's terms must allow academic use |
| Menu and screen backgrounds (now flat colours) | The same as the level backgrounds: one soft, blurred scene, or a gradient with simple shapes made in Figma/Inkscape | AI image tool | As above |
| Buttons, panels, cards | **Figma** (free, in the browser; Claude can also work in Figma through its connector) or **Inkscape** (free, offline). Export PNG | Start from **Kenney UI Pack** (kenney.nl, CC0) and recolour it | Own work / CC0 |
| Icons (pause, settings, help, trophy, podium, close, check, lock, snowflake, star) | One icon set so they match: **Google Material Symbols** (Apache 2.0) or **Lucide** (ISC), exported from Figma as white PNGs | **Kenney Game Icons** (CC0); game-icons.net (CC BY 3.0: needs a credit) | Record the set and licence in §A8 |
| Effect sprites (glow, ring, sparkle star) | Figma or **Krita** (free): soft white shapes | Kenney Particle Pack (CC0) | CC0 / own |
| Fonts | **Google Fonts** (SIL Open Font Licence): a rounded display font for titles (e.g. Fredoka, Baloo 2) and a clear body font (e.g. Nunito, Inter). Turn them into TextMeshPro font assets in Unity | — | OFL: free to bundle |
| App icon | A Blender render of a bin (or the logo), finished in Figma | — | Own work |
| Sound effects | Keep **Kenney** (CC0, already in); listen and replace weak ones from Kenney or **Freesound** (filter: CC0) | jsfxr (makes retro blips); trim and level in **Audacity** | CC0 only, or credit CC BY |
| Music | Keep **MintoDog** (CC0, already in) unless you dislike a track | OpenGameArt (CC0 filter) | CC0 |

**Art direction** (from §A8): adult players, so a clean, flat, modern look with clear icons, not a children's style.
The four bins differ by colour **and** label. Pick **one** icon set and **one** font pair and use them everywhere.

**For the report (Chapter 4.4):** take a screenshot of the tool while you make each asset (Blender, Figma, the AI
prompt screen, Audacity). §A8 asks for these "process screenshots".

---

## 2. How to swap in a real asset

**Easiest: drop the file in, tell Claude.** Put the new file in its final folder (below) and say which row it
replaces. Claude points every scene and prefab at it through the Unity Editor, checks it in Edit Mode and Play, moves
the placeholder to `Archive/`, and updates this file and §A8.

| Kind | Put the final file in | Notes |
|---|---|---|
| UI sprites and icons | `Assets/_Project/Art/UI/` (new folder) | PNG with transparency. **Make them white** (or light grey for shading): the game tints most UI images with colours set in the scenes, so white art keeps every colour working. Full-colour art also works; the tint is then set to white |
| 9-slice panels and buttons | `Art/UI/` | Square PNG (e.g. 256 × 256) with plain, even edges; the corners (about 40–64 px) don't stretch. Claude sets the slice borders |
| Backgrounds | `Assets/_Project/Art/Backgrounds/` (new folder) | JPG or PNG, at least 1920 × 1080 (2560 × 1440 is better), 16:9. Keep the middle and bottom calm: the bins and items sit there |
| Fonts | `Assets/_Project/Art/Fonts/` (new folder) | The .ttf/.otf and its licence file |
| 3D models | `Assets/_Project/Art/Models/Bins/` or `Items/` | FBX with the **same file name** as the old one: Unity keeps every reference. Keep the object names, pivot, scale and front direction (see the Blender prompt) |
| Sounds | `Assets/_Project/Audio/SFX/` or `Music/` | OGG (or WAV); note the source and licence |

**Quick swap (keeps every reference at once):** overwriting a file with the **same name and format** keeps Unity's
link to it (the `.meta` file stays). Fine for 3D models and sounds. For sprites, prefer the new folders above, so no
final art is left with a `PH_` name.

**After new 3D bins:** run **Recreo → Tools → Rebuild main menu bin rigs** (in MainMenu) and **Rebuild play field bin
rigs (open scene)** (in Gameplay, then Challenge), and re-render the bin stills (row 3D-04).

---

## 3. 3D assets (Blender)

| ID | Asset | In the game now | What's needed | Where it shows | Pri | Status |
|---|---|---|---|---|---|---|
| 3D-01 | Bins ×4, version 3 | `Art/Models/Bins/Bin_<NAME>.fbx`: **v3 since 10 Nov 2026** (the developer's v2 plus a picture logo `BinLogo_<NAME>.png`, a label frame, hub caps, a hinge bar, a lid rim and a body band; added by Claude through the Blender MCP; source `BlenderSource/Recreo3DAssets/recreo_bins_v3.blend`, `Scripts/build_bins_v3.py`, `Scripts/bin_logos.py`) | **Review.** To change a logo, overwrite `BinLogo_<NAME>.png` (512 × 512, the label's colour as background); no Blender needed. The v2 FBX are in `Archive/2026-11-10_bins_v2/` | Every level, Challenge, main menu | P1 | 🔍 built 10 Nov 2026 (Iteration 28), seen in Edit Mode, not seen in Play; the developer's review; **logo pictures redrawn the same day (Iteration 29)** so each bin has its own silhouette (first set in `Archive/2026-11-10_logos_v1/`); contact sheet `BlenderSource/Recreo3DAssets/Renders/Bins_v3/Bins_v3_ContactSheet.png`; **13 Nov (D67):** in play the logo is shown as a big sticker on the bin's front (`UI_Bin` → `Body/Logo`, the same PNG through `CategoryCatalog` → Bin Logo; size in the Sandbox), so a replaced `BinLogo_<NAME>.png` changes the sticker and the model's label together; **28 Nov 2026 (Iteration 53, D79): bins v4** (`recreo_bins_v4.blend`, `Scripts/build_bins_v4.py`): the lid like the developer's photos in the body's colour (raised panel, skirt, finger tab, carry loops) and a label designed in Figma ("Recreo - Bin labels v4", https://www.figma.com/design/lERjqaZc2Sv4TrHQfMFYsl, exported to `BinLabel_<NAME>.png`, 640 × 880, no words; pictograms in `Scripts/bin_label_svgs.py`); to change a label, edit its `BinLabel/<NAME>` component and export it over the PNG. `BinLogo_<NAME>.png` and the black-lid FBX are in `Archive/2026-11-28_bins_black_lids/`. 🔍 seen in Blender and in the still pictures, not in Play; the developer's review |
| 3D-02 | Dirty bins ×4 | `Art/Models/Bins/Bin_<NAME>_Dirty.fbx` (10 Nov 2026: drips, grime, smudges and lid blotches as thin dark shapes); set in `CategoryCatalog` → Bin Model Dirty | **Review** | Levels 2–3, Challenge, from half full | P2 | 🔍 built 10 Nov 2026, not seen in Play; the developer's review; **28 Nov 2026 (v4):** the flat dark shapes replaced by baked grime (`BinGrime_<NAME>.png`, 1024², material `Bin_<NAME>_Grime`: runs from the rim, a darker base, splashes, scuffs, stains, corner grime, dust, in shades of the body's colour); 🔍 seen in Blender, not in Play |
| 3D-03 | Full bins ×4 | `Art/Models/Bins/Bin_<NAME>_Full.fbx` (10 Nov 2026: the dirty bin plus a liner, a heap and rubbish that suits the bin, lid resting open about 20°); set in `CategoryCatalog` → Bin Model Full | **Review** | When a bin is full | P2 | 🔍 built 10 Nov 2026, not seen in Play; the developer's review; **28 Nov 2026 (v4):** the grime, a black liner over the front rim and detailed rubbish (cans, PET bottles, glass bottles and jars, crumpled paper, sheets, boxes, bags; 11–27k triangles) under a lid resting 30° open (v3: 20°, the rubbish showed through it), colours from `BinRubbish_Palette.png` (Point, no mipmaps); 🔍 seen in Blender, not in Play |
| 3D-04 | Bin still pictures ×4 | `Art/Bins/Bin_<Category>.png` (512 × 512, rendered on 13 Nov 2026 by Recreo → Tools → Render bin still pictures: from the v3 models with the redrawn logos, lid shut, in the selected toon style; older stills in `Archive/`) | Run the command again whenever a bin model or a logo changes | How to Play, the main menu when 3D bins are off, the fallback without 3D | P2 | 🔍 rendered 13 Nov 2026 (Iteration 30); the developer's review; re-rendered 28 Nov 2026 from bins v4 |
| ENC-10 | **PH_ Player figure** (walkable town) | `Art/Models/Characters/PH_Character_Player.fbx` (28 Nov 2026: a toy-like young adult built by Claude in Blender, `BlenderSource/Characters/build_player.py` → `Character_Player.blend`; arms and legs are separate parts swung by `CharacterWalkMotion`, no rig) | **Placeholder (the developer, 28 Nov 2026).** Replace with the final character: keep the parts `Player_Body`, `Player_ArmL/R`, `Player_LegL/R` with pivots at the shoulders and hips (or switch `CharacterWalkMotion` to an Animator for a rigged model); facing +Z in Unity, about 1.55 m tall, vertex colours or a material on `Recreo/3D/Diorama` | The walkable town (MainMenu → `Dioramas/Diorama_Menu/Town/Player/Model`) | P1 | 🧪 placeholder, seen in Play by the developer on 28 Nov |
| ENC-11 | **PH_ Bus stop poster** (walkable town) | `Art/Models/Town/PH_BusStopPoster.png` (570 × 720, a plain green recycling-poster stand-in drawn by Claude, 28 Nov 2026, Iteration 55) | **Placeholder.** Any poster image: drop it on Recreo → Sandbox → Town → *Campus Bus Stop: the poster on the bus shelter* (it goes into `TownConfig` → Bus Stop Poster and is cropped to fill a 1.14 × 1.44 m portrait poster; Poster Zoom and Offset move the crop); then archive the placeholder | The bus shelter at Campus Bus Stop (walkable town, main menu town) | P3 | ⬜ placeholder |
| ENC-01 | Litter piles ×4 + signpost (walkable town) | `Art/Models/Town/Props_Town.fbx` (game copies, 45k triangles each) from `BlenderSource/Town/Props_Town.blend` (full detail; `build_town_props.py`, `town_props_v4.py`, `weathering.py`) | **Review.** Rebuild: run the script in Blender (2–3 min), save, then `export_props()` | The walkable town (`Town/Spots/Spot_*/Mess`, `Sign`) | P1 | 🔍 built 28 Nov 2026 after several rounds of the developer's screenshots |
| ENC-02 | Walkable town surroundings: shophouse row ends, kerb, verge, hedge, bollards, the locked spot's tape (28 Nov 2026, D78) | `Art/Models/Town/Town_Walk.fbx` from `BlenderSource/Town/Town_Walk.blend` (`build_town_walk.py`: `build()` then `export_walk()`; `add_forest()` alone replants the trees and grass; `rebuild_hedge()` alone rebuilds the hedge, planters and bollards); placed by Recreo → Tools → Town → Place walk models (rebakes the walking area) | **Review** in Play | The walkable town (MainMenu → `Dioramas/Diorama_Menu/Town_Walk`, tapes under `Town/Spots/Spot_*/Tape`) | P1 | 🔍 built 28 Nov 2026 (Iteration 51), checked in Play from code; **30 Nov (Iteration 57):** the hedge rebuilt as a clipped Ixora hedge with flower clusters in concrete planters, the bollards clear of it (asset-qa clean, seen in the Scene view, not in Play); the developer's look |
| ENC-05 | The menu town's bicycle: **"Old red bicycle" by patrakeevasveta (Sketchfab, CC BY 4.0)** in place of `dio_kit.bicycle`'s tube model | `BlenderSource/Dioramas/Bicycle_Roadster.blend` (`bicycle_roadster.py`: texture baked into vertex colours, modelled spokes, welded and fixed, kickstand), placed as `Det_Bicycle` in `Diorama_Menu.blend` → `Diorama_Menu.fbx`; credit in `Assets/ThirdParty/old-red-bicycle/SOURCE.md` | **Credit it** in the game (with purepoly's, ENC-03) and in the report's credits appendix; **Review** in Play | The menu town's near pavement (main menu and walkable town) | P2 | 🔍 30 Nov 2026 (Iteration 58): asset-qa clean, 18,124 triangles, seen in Blender and the Scene view, not in Play; the developer's look. The campus rack's three bicycles and the gotong-royong porch's are still `dio_kit.bicycle` |
| ENC-04 | Spot landmarks ×4: bus shelter (Campus Bus Stop), home front (The House), khemah (Community Yard), recycling drop-off cage (Recycling Corner) (28 Nov 2026, Iteration 52) | In `Town_Walk.fbx` (`Landmark_BusStop`, `Landmark_Home`, `Landmark_Khemah`, `Landmark_Cage`), built by `build_town_walk.py` → `add_landmarks()` (then `export_walk()` and Recreo → Tools → Town → Place walk models) | **Review** in Play | The walkable town, behind each spot | P1 | 🔍 built 28 Nov 2026, checked in Play from code; the developer's look |
| ENC-03 | Trees ×12 and grass clumps ×40 from **"Free Low Poly Forest" by purepoly (CC BY 4.0)** | In `Town_Walk.fbx` (`Walk_TreesLeft/Right`, `Walk_Grass`): six meshes of `Assets/ThirdParty/free-low-poly-forest/` (see its `SOURCE.md`), palette baked into vertex colours | **Credit it** in the game (no credits screen yet: the developer chooses where) and in the report's credits appendix | The walkable town's street ends (in the border fog) and the hedge's gaps | P1 | 🔍 placed 28 Nov 2026 (Iteration 51); credit not yet shown in the game |
| 3D-05 | Waste items ×36 | `Art/Models/Items/*.fbx` (made with Claude's help through a Blender add-on, checked by you) | **Optional update:** a polish pass so all 36 share one level of detail; Malaysian-looking labels | Every level, Challenge | P3 | ➖ (final unless you want a pass) |
| 3D-06 | Item pictures ×36 | `Art/Items/Item_<name>.png` (512 × 512). **Since 23 Nov 2026 filmed in Unity in the game's toon style** (the developer: "Only picture of item with shading.") by Recreo → Tools → Render item pictures (toon style), from the item models, as the levels show them; your Blender renders are in `Archive/2026-11-23_item_renders/` | **Run the command again** if 3D-05 changes an item or the toon style changes (Sandbox → Visual Effects); it also sets each PNG's sprite to the whole picture, so an old crop can't cut it. To swap in a picture by hand, check in the Sprite Editor that the sprite covers the whole picture | Recycling Guide (cards and pop-up), How to Play | P3 | ✅ 23 Nov 2026 (seen in Play) |
| 3D-07 | 3D materials ×109 | `Art/Models/Materials/` (extracted from the FBX as URP Lit; 8 set to see-through by hand) | **Check by eye:** glass, clear plastic and dirty containers in the toon style | Items in play | P3 | ⬜ |
| 3D-08 | (If you choose Blender backgrounds) three scenes | — | **New:** campus, kitchen, gotong-royong scenes to render (see 2D-20) | — | P1 | ⬜ (decide the route) |
| 3D-09 | Bins, a new design (later update, not v1.8) | The v3 bins (3D-01 to 3D-03) | The developer's new bin design: `Screenshot/Bin_v1.png` (14 Nov 2026: "If possible, I want to revamp the bin design, but that at a later update"). Not looked at in detail yet. Keep the object names, `<NAME>_LidHinge`, the pivot and the front direction, plus dirty and full versions; then rebuild the rigs and the stills | Every level, Challenge, main menu | P2 | ⬜ later update |

**3D diorama backgrounds (D66, built by Claude in Blender through the Blender MCP; brief `BlenderSource/PROMPT_dioramas.md`;
how they work: `GAME_SYSTEMS.md` §5.29):**

| ID | Diorama | Blender file → FBX | Shows | Pri | Status |
|---|---|---|---|---|---|
| DIO-01 | Main menu: a recycling corner in a Malaysian town (shophouses, lanterns, street, trees, a recycling drop-off) | `BlenderSource/Dioramas/Diorama_Menu.blend` → `Art/Models/Dioramas/Diorama_Menu.fbx` | MainMenu | P1 | 🔍 built 8 Nov 2026 (wires between poles; trees with connected branches; no overlapping faces), seen in Edit Mode and Play; the developer's review; **10 Nov 2026 (Iteration 28):** street trees moved off the kerb into tree pits, lanterns at 70 %, a new recycling sign, the four bins replaced by the v3 bins (logos as modelled shapes); about 342k triangles; not seen in Play; the developer's review; **Iteration 29 (10 Nov):** 81 older floating parts connected (sills, shutters, lantern cords, canopy bars), canopies fixed to the shop signs, the bins with the redrawn logos; not seen in Play; **Iteration 37 (14 Nov):** reworked for the four v1.8 camera shots (`build_menu_closeups.py`, `menu_props.py`): glazed potted plants, the kopitiam's open front (doors, drinks stall, fridge, menu board, clock), a real-sized drop-off (cardboard bundles, boxes, a 6 × 4 bottle crate), a park bench, four fuller street trees; the four shot cameras saved; 427,745 triangles (limit about 450k); exported triangulated; seen in Edit Mode, not in Play; the versions before in `Archive/Dioramas_v4/`; **Iteration 38 (14 Nov), from the developer's screenshots:** hollow open boxes with paper inside, curved striped awnings under the shop signs (fixed to the pillars), signs moved up to the cornice; 440,169 triangles; not seen in Play; **Iteration 51 (28 Nov, D78, the developer's requests):** the four bins in one row under the recycling sign, the three right-hand scooters removed, the paving's lines stopped at the pavement's edge with five more cross lines (`menu_walk_fixes.py`); seen in Play from code; **Iteration 53 (28 Nov, D79, the developer's screenshots):** kerb blocks meet and sit 1 cm above the pavement, one pillar per party wall, arcade floors meet, awnings into their pillars, the electric poles on the far pavement (standing on it, wires moved), scooters moved, tree pits replaced by grass beds, groove strips and drain covers lowered, the bins rebuilt from v4 (`menu_town_polish.py`, `menu_bins_from_fbx.py`); float report clean; seen in Edit Mode, not in Play; **Iteration 54 (28 Nov):** the scooters, bins, pots, stools, tables, boxes, shrubs, bicycle and cars turned and nudged a little so the street looks lived in (`menu_natural_disorder.py`, seed 54); **Iteration 56 (30 Nov, D80):** everyday clutter (the kopitiam's A-frame menu, stacked chairs, bottle crates, gas cylinder; a tap, coiled hose and pail; a penyapu lidi and dustpan; a helmet on a scooter), about 23k triangles with the tidy sets (`menu_clutter.py`, seed 56), clash- and float-checked, asset-qa clean apart from UVs (unused) and hidden coplanar faces; the drop-off boxes moved into the cage at the hedge kerb (`move_recycling_corner.py`); the rubbish bits round the spots exported apart as `Art/Models/Town/Town_Tidy.fbx` (under each spot's Mess in Unity); seen in Blender and the Scene view, not in Play |
| DIO-02 | Level 1: a generic university campus (faculty with a tiered limas roof and portico, covered walkway, lawn with grass, flower beds, the flags of Melaka, Malaysia and Sabah, wakaf, scooters, a bicycle rack) | `BlenderSource/Dioramas/Diorama_Campus.blend` (script `build_campus.py`) → `Diorama_Campus.fbx` | Gameplay, Level 1 | P1 | 🔍 built 8 Nov 2026, seen in Unity (texture and Play); the developer's review; **10 Nov 2026 (Iteration 28):** raised walkway, entrance palms in beds on the ground, the lawn fading out with no hard edge, decoration round the faculty (handrails, lamps, planters, a bin trio, a bench, bunting, blinds, hedges, a side road with cars); about 349k triangles; not seen in Play; the developer's review |
| DIO-03 | Level 2: a Malaysian home kitchen seen from inside, real size (v2, 8 Nov 2026): cabinets with a sink, gas stove with wok and pot under a hood, upper cabinet with hanging utensils, a grilled window with open nako louvres and curtains, shelves, fridge with a microwave, rice cooker, air pot, dish rack, gas tank, a back door with a grille gate, a dining table with a tudung saji and red stools; a garden with banana plants and laundry outside | `Diorama_Kitchen.blend` (`build_kitchen.py`) → `Diorama_Kitchen.fbx` | Gameplay, Level 2 | P1 | 🔍 built 8 Nov 2026, seen in Unity (texture and Play); the developer's review; **10 Nov 2026 (Iteration 28):** paired cabinet handles, the rice sack removed, a detailed wok, a ceiling fan that spins (Fan Speed), a picture frame that takes any image (Sandbox → Visual Effects → *Kitchen: the picture in the frame*; images kept in `Art/Dioramas/Photos/`); about 235k triangles; not seen in Play; the developer's review |
| DIO-04 | Level 3: a gotong-royong clean-up in a taman (terrace houses with porches and cars, road and drain, playground, a khemah with drink coolers and bunting, rubbish bags, leaf piles, stick brooms, a wheelbarrow, a blank banner) | `Diorama_GotongRoyong.blend` (`build_gotongroyong.py`) → `Diorama_GotongRoyong.fbx` | Gameplay, Level 3 | P1 | 🔍 built 8 Nov 2026, seen in Unity (texture and Play); the developer's review; **10 Nov 2026 (Iteration 28):** the playground rebuilt (tower with slide, swings, spring rider, seesaw), brooms and rakes leaning on real supports, detailed bags, leaf piles, wheelbarrow and banner, decoration round the houses; about 279k triangles; not seen in Play; the developer's review |
| DIO-05 | Tutorial and How to Play: a school classroom after the developer's reference (`Screenshot/diorama_tutorial_reference.webp`: an old wooden classroom seen from the back, beamed wooden ceiling, hanging tube lamps, panelled walls, blackboard and lectern, rows of two-seat wooden desks, tall windows left, frosted windows right), made Malaysian (to agree with the developer) | `BlenderSource/Dioramas/Diorama_Classroom.blend` (script `build_classroom.py`) → `Diorama_Classroom.fbx` (planned) | Gameplay (the tutorial level), HowToPlay | P1 | ❌ not built for the tutorial: the developer chose a simple practice room instead ("No need for diorama", 1 Dec 2026, D81; DIO-06). Still possible later for How to Play's background (2D-24) |
| DIO-06 | **The tutorial's practice room** (D81, 1 Dec 2026): a community recycling centre's briefing room seen from the back: plank floor, sage tongue-and-groove panelling, a window with potted herbs and a blind, a whiteboard with the four bins drawn in marker and the recycling arrows, a cork notice board, a wall clock, three recycling posters, tube lights, two potted palms, a box of paper, a cardboard bundle, a bottle crate, a doormat; **the door to the town** (`Hinge_Door`, a green four-panel door with a glass panel, lever, lock plate, kick plate and hinges, origin on the hinge; frame `Mark_Doorway`; a green sign with an arrow and shophouses); outside: pavement, kerb, road, shophouses, trees, sky | `BlenderSource/Dioramas/build_practice_room.py` → `Diorama_Practice.blend` → `Art/Models/Dioramas/Diorama_Practice.fbx` (125k triangles) | Gameplay, the tutorial (`Dioramas/Diorama_Practice`) | P1 | 🔍 built 1 Dec 2026 (Iteration 59): asset-qa passes for the door, frame, whiteboard, posters, cabinet and shelves; clash and float reports clear; seen in Play (from code); the developer's review |
| DIO-07 | **Poly Haven props in the practice room** (CC0, no credit required; credited anyway in the report): "Painted Wooden Cabinet" and "Painted Wooden Shelves" by Kirill Sannikov (https://polyhaven.com/a/painted_wooden_cabinet, https://polyhaven.com/a/painted_wooden_shelves) | In `Diorama_Practice.blend` as `Cabinet` and `Shelves` (imported at 1k; cut into a finer grid and their colour textures baked into vertex colours by `place_imported()`; about 9.8k triangles each); the shelves dressed with jars, bottles and newspapers (`dress_shelves()`) | Optional: none (CC0) | The practice room | P3 | ✅ 1 Dec 2026 |

After a new export: open the scene and run **Recreo → Tools → Rebuild diorama rigs (open scene)**.

Your Blender working files stay in `BlenderSource/` (log: `BlenderSource/Recreo3DAssets/BLENDER_ASSET_LOG.md`).

---

## 4. 2D assets

### 4.1 UI shapes and icons (all in `Art/Placeholder/`, white shapes generated with Python)

| ID | Placeholder | Size now | Used in | What's needed | Pri | Status |
|---|---|---|---|---|---|---|
| 2D-01 | `PH_RoundedRect.png` (9-sliced, 40 px borders) | 128 × 128 | Every button (`UI_Button`), card, panel and row: 14 prefabs, 5 scenes and `Systems` | A **panel/button set**: one rounded panel, optionally with a soft inner shade; 9-slice | P1 | 🔍 14 Nov 2026 (D68): `Px_Card` (white panels) and `Px_Box` (tinted boxes); seen in Edit Mode, not in Play |
| 2D-02 | `PH_Circle.png` | 128 × 128 | Round icon buttons (main menu icons, pause, Freeze), the skill check panel and token, `UI_AudioSettings`, `UI_LeaderboardRow` | A round button base | P1 | 🔍 14 Nov 2026 (D68): `Px_Box` (round menu buttons, now square) and `Px_Circle` (tokens, knobs, Freeze); seen in Edit Mode, not in Play |
| 2D-33 | ~~`PH_TutorialHand.png`~~ → **`Art/UI/Px_Cursor.png`** + `Px_TapRing.png` (1 Dec 2026, Iteration 60: the developer found the hand "broken" and asked for a cursor in the art style, designed in Figma: frame "Tutorial cursor & Freeze (D81, 1 Dec 2026)" beside direction V; components `Tutorial/Cursor`, `Tutorial/TapRing`) | 256 × 256 (shown at 96), ring 192 (72) | The tutorial's pointer (`GameplayCanvas/Tutorial/Cursor`, `TapRing`) | — | P2 | ✅ done; the hand archived in `Archive/2026-12-01_tutorial_hand/` |
| 2D-34 | **The Freeze button in the cardboard kit** (Iteration 60, the developer: the round button "look ugly and doesn't fit the game art style"): `Px_Card` (the Pause button's card), new `Px_FreezeTank` (the liquid's shape inside the cut line), `Px_IconSnowflakeLine` (ink line snowflake), `Px_FreezeGlow`; Figma component set `HUD/Freeze` (charging, ready, running) | 196, 192, 352 px | `HUD/FreezeButton` in Gameplay and Challenge | — | P1 | 🔍 built 1 Dec 2026; ready state seen in Play; the developer's look |
| 2D-03 | `PH_Pause.png` | 128 × 128 | HUD pause button (Gameplay, Challenge) | Icon | P1 | 🔍 14 Nov 2026 (D68): `Px_IconPause`; seen in Edit Mode, not in Play |
| 2D-04 | `PH_Gear.png` | 256 × 256 | Main menu → Settings | Icon | P1 | 🔍 14 Nov 2026 (D68): `Px_IconGear`; seen in Edit Mode, not in Play |
| 2D-05 | `PH_Question.png` | 256 × 256 | Main menu → How to Play | Icon | P1 | 🔍 14 Nov 2026 (D68): `Px_IconBook` (the Recycling Guide button); seen in Edit Mode, not in Play |
| 2D-06 | `PH_Trophy.png` | 256 × 256 | Main menu → Achievements | Icon | P1 | 🔍 14 Nov 2026 (D68): `Px_IconTrophy`; seen in Edit Mode, not in Play |
| 2D-07 | `PH_Podium.png` | 256 × 256 | Main menu → Leaderboard | Icon | P1 | 🔍 14 Nov 2026 (D68): `Px_IconPodium`; seen in Edit Mode, not in Play |
| 2D-08 | `PH_Cross.png` | 256 × 256 | Main menu → Quit (the ✕ button) | Icon | P1 | 🔍 14 Nov 2026 (D68): `Px_IconCross`; seen in Edit Mode, not in Play |
| 2D-09 | `PH_Star.png` | 256 × 256 | Results stars, the skill check token, the achievement pop-up (`Systems`), the golden item, the UI sparkle (`M_UiSparkle`) | A star (results) and a small sparkle star (can be two files) | P1 | 🔍 14 Nov 2026 (D68): `Px_IconStar`; seen in Edit Mode, not in Play |
| 2D-10 | `PH_Check.png` | 256 × 256 | Settings toggle (Reduce animations), achievement rows (unlocked) | Icon | P2 | 🔍 14 Nov 2026 (D68): `Px_IconCheck`; seen in Edit Mode, not in Play |
| 2D-11 | `PH_Lock.png` | 256 × 256 | Locked achievements and locked Recycling Guide cards | Icon | P2 | 🔍 14 Nov 2026 (D68): `Px_IconLock`; seen in Edit Mode, not in Play |
| 2D-12 | `PH_Snowflake.png` | 128 × 128 | Freeze button icon (Gameplay, Challenge) | Icon | P2 | 🔍 14 Nov 2026 (D68): `Px_IconSnowflake`; seen in Edit Mode, not in Play |
| 2D-13 | `PH_Ring.png` | 256 × 256 | Skill check ring, the token's timer, the full bin's hold ring (`UI_Bin`) | A clean ring (used Filled/Radial, so it must be a full, even ring) | P2 | 🔍 14 Nov 2026 (D68): `Px_Ring`; seen in Edit Mode, not in Play |
| 2D-14 | `PH_Glow.png` | 256 × 256 | Golden item glow (`UI_ItemCard`), the Freeze ready halo (HUD) | A soft round glow | P3 | ➖ (fine as it is) |
| 2D-15 | `PH_ItemIcon.png` | 256 × 256 | Default picture in `UI_ItemCard`, `UI_GuideCard` (replaced in play by the item's own picture) | Only a fallback | P3 | ➖ |
| 2D-16 | `PH_Bin.png` | 256 × 256 | Default picture in `UI_Bin`, `UI_CategoryCard` (replaced in play by the bin's picture) | Only a fallback | P3 | ➖ |
| 2D-17 | None: Challenge shows its lives as text (`ChallengeController.ShowLives`, key `challenge.lives`) | — | Challenge HUD | **Heart icons for lives** (the developer, 14 Nov 2026): a full and an empty heart; a lost life empties one | P1 | 🔍 14 Nov 2026 (D68): `Px_HeartFull` and `Px_HeartEmpty` in Challenge's `HUD/Lives`; seen in Edit Mode, not in Play |

### 4.2 Backgrounds

**Since 8 Nov 2026 (D66) the menu and level backgrounds become 3D dioramas** (section 3, rows DIO-01 to DIO-04): the
level photos below stay only as the fallback when dioramas are switched off. Challenge (2D-25) and the other menu
screens (2D-24) are unchanged.

| ID | Placeholder | Used in | What's needed | Pri | Status |
|---|---|---|---|---|---|
| 2D-20 | `Art/Placeholder/Backgrounds/BG_Campus.jpg` (CC0 photo of a real Malaysian university) | Level 1 (`Level_1.asset`); also saved on Gameplay's scenery for Edit Mode | Replaced by the campus diorama (DIO-02); the photo stays as the fallback | P1 | ➖ superseded by DIO-02 |
| 2D-21 | `BG_Kitchen.jpg` (CC0 photo) | Level 2 | Replaced by the kitchen diorama (DIO-03); fallback | P1 | ➖ superseded by DIO-03 |
| 2D-22 | `BG_GotongRoyong.jpg` (CC0 photo of a KL park) | Level 3 | Replaced by the gotong-royong diorama (DIO-04); fallback | P1 | ➖ superseded by DIO-04 |
| 2D-23 | Flat colour `Background` image in MainMenu (and its `Ground` strip) | Main menu | Replaced by the menu diorama (DIO-01); `Ground` is now the fallback only | P1 | ✅ 8 Nov 2026 (DIO-01) |
| 2D-24 | Flat colour `Background` in HowToPlay, RecyclingGuide, Achievements, Leaderboard, Settings | Menu screens | One shared soft background (or the menu's, blurred) | P2 | 🔍 14 Nov 2026 (D69, Iteration 39; since D70 the four screens are panels of MainMenu sharing its town): Recycling Guide, Achievements, Leaderboard and Settings show the menu town (DIO-01) from their own spots, blurred and washed light, with camera moves (Cinemachine) from the main menu; the developer's review. ⬜ How to Play gets the classroom (DIO-05, V3) |
| 2D-25 | Flat colour `Background` in Challenge | Challenge | A background (Challenge has no setting picture) | P2 | ⬜ |

The game puts a 45 % white tint over level pictures and a vignette over menu backgrounds, so busy art still reads.

### 4.3 Fonts, app icon, splash

| ID | Now | What's needed | Pri | Status |
|---|---|---|---|---|
| 2D-30 | All text uses **LiberationSans** (TextMeshPro's default), titles with a saved shadow/ink preset (`Art/Materials/Fonts/LiberationSans SDF Title Shadow.mat`) | A display font (titles) and a body font, made into TextMeshPro font assets; the title preset re-made for the new font | P1 | 🔍 23 Nov 2026 (D72): **Archivo** (Medium text, Bold, ExtraBold buttons) and **Saira Stencil One** (titles), both by Omnibus-Type, SIL OFL, `Assets/ThirdParty/` + `Art/Fonts/`; seen in Play (English); replaced D68's Pixelify Sans and Press Start 2P (archived in `Archive/2026-11-23_pixel_ui_kit/`) |
| 2D-31 | **No app icon** (Player Settings → Icon is empty, so builds show Unity's default icon) | An app icon: 1024 × 1024 PNG (Unity makes the smaller sizes; Android also wants an adaptive icon: foreground + background) | P1 before a build for others | ⬜ |
| 2D-32 | Unity's splash screen only (no logo) | Optional: a Recreo logo on the splash | P3 | ⬜ |

---

## 5. Audio

| ID | Now | What's needed | Pri | Status |
|---|---|---|---|---|
| AU-01 | 30 sound effects, Kenney CC0 (`Audio/SFX/`, list in §A8), chosen by name and length, **not yet listened to** | Listen to each in the game; replace the ones that don't fit (same slot in `AudioConfig`) | P2 | ⬜ |
| AU-02 | Full-bin sounds (D64): `lowThreeTone.ogg` (bin full) and `maximize_006.ogg` (bin emptied) are reused from other events | Distinct sounds for "bin full" and "bin emptied" | P2 | ⬜ |
| AU-03 | Music: three MintoDog CC0 loops (menu, levels, Challenge), not yet listened to | Listen; keep or replace | P3 | ⬜ |
| AU-04 | **Deferred (the developer, 1 Dec 2026: "the background music feel too bland for me"; "we'll do most of this later"):** livelier music, footsteps for the walking player in the town, more sound effects (the tutorial's door, bins arriving, lesson steps) | Pick tracks and sounds with the developer (ask before downloading); new `AudioConfig` slots for footsteps and the door; licences recorded here | P2 (after the beta) | ⬜ |

---

## 6. Not used any more

| ID | Asset | Note | Status |
|---|---|---|---|
| X-01 | `Prefabs/UI/UI_FeedbackPopup.prefab` (uses `PH_Check`, `PH_Cross`) | Not used by any scene since D30 (feedback moved to the bins). Can be archived to `Archive/` (ask first) | ⬜ ask |

---

## 7. Adding a new placeholder (for the future)

1. Name it `PH_<What>` and put it in `Assets/_Project/Art/Placeholder/` (sprites) or the matching folder, so
   placeholders are easy to find.
2. Add a row here (next free ID in its section) with where it is used and what the real asset should be.
3. Mark it as a placeholder in `DEVELOPMENT_LOG.md` §A8.

When it is replaced: set the row to ✅ with the date, fill §A8 (tool, source, licence, process screenshot), and archive
the placeholder once nothing uses it. All placeholders are gone when `Art/Placeholder/` can be archived without
"Missing" references appearing.

---

## 8. Suggested order

1. **Decide the look:** one icon set, one font pair, the background route (Blender or AI). Make one test screen
   (the main menu) before doing all of it.
2. **P1 UI:** 2D-01 to 2D-09, fonts (2D-30), then backgrounds (2D-20 to 2D-23).
3. **3D bins v3** (3D-01), then their stills (3D-04), then dirty and full bins (3D-02, 3D-03). **Built 10 Nov 2026 (Iteration 28); to review.**
4. App icon (2D-31) before the next build for other people.
5. P2 and P3 items, sounds by ear.

## 9. Change log

| Date | Change |
|---|---|
| 2026-12-01 | Iteration 60: 2D-33 done (the tutorial's cursor and tap ring from Figma replace `PH_TutorialHand`, archived); 2D-34 the Freeze button restyled as the kit's kraft card (four new `Art/UI/Px_` sprites from Figma) |
| 2026-12-01 | Iteration 59 (D81): DIO-06 the tutorial's practice room built (Blender, with the door to the town); DIO-07 two Poly Haven props (CC0); 2D-33 `PH_TutorialHand` placeholder; DIO-05 (classroom) not built for the tutorial; AU-04 the developer's deferred audio wishes. **Package:** PrimeTween 1.5.3 by Kyrylo Kuzyk (npm `com.kyrylokuzyk.primetween`, its own licence: free in games and other products, not to be resold or redistributed as source; installed from npm as the licence asks), used for the bins arriving and the tutorial bubble's pop |
| 2026-11-30 | Iteration 58: ENC-05 done: the menu town's bicycle is "Old red bicycle" by patrakeevasveta (Sketchfab, CC BY 4.0, cleaned in Blender; credit needed in the game, like ENC-03); DIO-01 about 454k triangles |
| 2026-11-30 | Iteration 57: ENC-02's hedge rebuilt (a clipped Ixora hedge with 228 flower heads in weathered concrete planters; the bollards turned and moved clear of it), about 90k triangles in four chunks; ENC-03's grass clumps that touched it moved about 20 cm. ENC-05 added: the menu town's bicycle, waiting for the Sketchfab import |
| 2026-11-23 | Iteration 49, fix: 3D-06 pictures no longer cropped. Each PNG's sprite rectangle (Sprite Mode Multiple) was still the old render's crop; now the whole 512 × 512 picture, same sprite IDs. The tool does this by itself from now on |
| 2026-11-23 | Iteration 49: 3D-06 item pictures re-filmed in the toon style from the models (Render item pictures (toon style)); the Blender renders archived in `Archive/2026-11-23_item_renders/`. `Px_IconTrophy` redrawn as the Figma mockup's trophy |
| 2026-11-23 | Iteration 48 (D72): the kit redrawn as **cardboard** after Figma direction V "Kotak Stensil" by `ArtSource/UI/make_cardboard_ui.py` (same `Art/UI/Px_*.png` names, so 2D-01 to 2D-13 and 2D-17 keep their files; new `Px_Paper.png`; `Px_Chalkboard` unchanged); 2D-30 now Archivo and Saira Stencil One. The pixel sprites, their script and fonts archived in `Archive/2026-11-23_pixel_ui_kit/`. Still 🔍 until the developer has seen them in Malay and on a phone |
| 2026-11-14 | Iteration 39 (D69): 2D-24 done for four screens (the menu town from their own spots, blurred and washed light, with camera moves); new material `Art/Materials/M_DioramaView_Screen.mat` |
| 2026-11-14 | Iteration 38: DIO-01's open boxes and shop awnings fixed from the developer's four screenshots (`Screenshot/somethingneedfixing*.png`); 440,169 triangles |
| 2026-11-14 | Iteration 37: DIO-01 reworked for the four v1.8 camera shots (props and trees for the close-ups, the shot cameras saved); 427,745 triangles; the version before in `Archive/Dioramas_v4/` |
| 2026-11-14 | Iteration 36 (D68): the pixel kit built and swapped in everywhere: 2D-01 to 2D-13, 2D-17 (hearts) and 2D-30 (fonts) now 🔍, with the new files in `Art/UI/` and `Art/Fonts/`; the placeholders are unused (archive them after the developer's look). Still to do: 2D-31 (app icon) |
| 2026-11-14 | The developer chose the UI direction: **H · Piksel** (pixel boxes, 8-bit hearts; fonts Press Start 2P and Pixelify Sans, OFL) for 2D-01 to 2D-17 and 2D-30, the skill check in G's chalkboard style, the game title in F's cardboard style, all in the pixel fonts (`NextUpdate.md` V6) |
| 2026-11-14 | Iteration 35: the mockup widened to eleven directions (A to K) with the skill check overlay redesigned in each; still to pick |
| 2026-11-14 | Iteration 34: the v1.8 UI mockup (three directions for 2D-01 to 2D-17 and 2D-30) in the Figma file "Recreo - UI mockup v1.8" (https://www.figma.com/design/gkltyihLhYdBZ1I8FlKvZn); the developer picks one before anything is drawn for Unity. DIO-05: no bins in the classroom, evening light with volumetric window light |
| 2026-11-14 | Iteration 33 (v1.8 plan): new rows DIO-05 (classroom diorama for the tutorial and How to Play), 2D-17 (heart icons for Challenge's lives) and 3D-09 (the developer's new bin design, a later update); 2D-24 planned as camera shots of the menu town; the town's triangle limit raised to about 450k |
| 2026-11-13 | Iteration 32: the play field's bin logo stickers are now designed in Figma (file "Recreo - Bin logo stickers", https://www.figma.com/design/UzInOQUgTbVndfUZ15PpJS) and exported to `Art/Bins/BinSticker_<Category>.png` (white card, pictogram, name band; the game writes the name). To change one: edit its component in Figma and export it over the PNG. The first cut-out versions are in `Archive/2026-11-13_stickers_v1/`. `CategoryCatalog` → Bin Logo points to them; `BinLogo_<NAME>.png` stays the picture on the 3D model's label (menu bins, stills) |
| 2026-11-13 | Iteration 31 (D67): the bin logos (3D-01) are also the play field's logo stickers (`CategoryCatalog` → Bin Logo); the name tag is off |
| 2026-11-13 | Iteration 30: 3D-04 rendered again with the redrawn logos, by a new menu command (Recreo → Tools → Render bin still pictures). Open: the bin's name tag covers the logo in the levels (the developer is deciding) |
| 2026-11-10 | Iteration 29: the four bin logo pictures redrawn (3D-01); 3D-04 (stills) out of date until rendered again; DIO-01's older floating parts connected (`fix_menu_gaps.py`); the versions before in `Archive/2026-11-10_logos_v1/` and `Archive/Dioramas_v3/` |
| 2026-11-10 | Iteration 28: 3D-01 to 3D-04 built (bins v3 with picture logos, dirty and full versions, new stills; v2 archived in `Archive/2026-11-10_bins_v2/`); DIO-01 to DIO-04 rebuilt from the developer's seven screenshots (the versions before in `Archive/Dioramas_v2/`); DIO-03 gains a spinning fan and a replaceable picture. All to review: nothing was seen in Play |
| 2026-11-08 | D66: rows DIO-01 to DIO-04 (3D dioramas); the menu diorama built (DIO-01, to review); the level photos (2D-20 to 2D-22) superseded by the level dioramas, kept as the fallback; 2D-23 done by DIO-01 |
| 2026-11-08 | Iteration 27: props rebuilt from real parts and placed on the ground (scooters, bicycles, cars, chairs, benches; they had sunk into the ground); DIO-03 rebuilt at real size with about thirty detailed kitchen items; DIO-02's flags now Melaka, Malaysia and Sabah; the first versions archived in `Archive/Dioramas_v1/` |
| 2026-11-08 | Iteration 26: the menu's four bins modelled into DIO-01 (from the developer's bin FBX; the bin logos, when done, must go on these too); DIO-01 widened (no visible edges) with more props; DIO-03 closed in (ceiling); sharper pictures |
| 2026-11-08 | Iteration 25: DIO-02 to DIO-04 built and wired into Gameplay (to review); no online assets used (the Blender MCP's asset libraries are off, and free stylised models are low-poly) |
| 2026-11-08 | Created from a scan of the project: 16 placeholder sprites (13 to replace, 3 fallbacks to keep), 3 placeholder photos, flat-colour backgrounds in 8 scenes, the default font, no app icon, 3D bins v3 / dirty / full, sounds to review, one unused prefab |
