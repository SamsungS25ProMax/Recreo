# Blender Asset Log (Recreo)

Context file for Claude. **Read this first in any new chat that works in `D:\Blender Asset`.** It records what
has been made, how, and the rules that keep new assets consistent. The game itself is tracked in the developer's
`DEVELOPMENT_LOG.md` (in the Recreo Unity project). That log is the master record for the game. This file covers
the Blender side and the setup notes from earlier chats.

**Items done:** 36 / 36 (six items swapped on 2026-10-24, see §12)
**Last updated:** 2026-12-23 (session lines at the end)

- **Update rule:** every finished 3D asset updates this file (tracker row, detail block, session line). Items do
  this automatically through `kit.finish(...)` (§1). Anything else is updated by hand.
- **Status legend:** ⬜ Planned · 🟨 In progress · ✅ Done · ⚠ Needs checking
- **Developer:** QuarrelHamizan (Quarrel), final-year CS/Multimedia student at UiTM Melaka. Plain, casual
  English; short paragraphs; lead with the answer.
- **Don't** commit, push or change the Unity project from a Blender session unless the developer asks.
- All paths below are relative to `D:\Blender Asset\Recreo` unless they start with `D:\`.

---

## 1. How to work (helper script)

`Scripts/recreo_kit.py` holds everything shared: the item list, materials, a small texture painter (in mm on the
printed surface), UV helpers, the camera and light framing, render, FBX export, saving and the log update. Load it
at the top of every Blender script:

```python
import importlib.util
spec = importlib.util.spec_from_file_location("recreo_kit", r"D:\Blender Asset\Recreo\Scripts\recreo_kit.py")
kit = importlib.util.module_from_spec(spec); spec.loader.exec_module(kit)

coll, root = kit.begin("office_paper")      # clears + isolates the item, places it on the grid
# ... kit.part(name, bmesh, [materials]) for each part (local coordinates, base at z = 0)
kit.frame("office_paper")                   # aim camera + lights, then check through the camera
kit.finish("office_paper", detail_md, note, textures=["T_OfficePaper_Print"])
```

`finish` renders `Renders/Item_<id>.png`, exports `FBX/Item_<id>.fbx` (root moved to the origin for export),
unhides all items, saves the scene to `recreo_items.blend` and updates this log (tracker row, detail block between
the `<!-- ITEM:id -->` markers, a session line, the done count). Rebuilding an item replaces its block.

The working scene is `Recreo_Items`. The Blender window must be on that scene. **Main working file:
`all36items.blend`** (saved by the developer on 2026-10-23 with all 36 items). Open it in Blender to continue; it also
holds Blender's default `Scene` (cube, camera, light), which the kit ignores. `kit.finish` still writes a scene-only
copy to `recreo_items.blend`, so after new work also save `all36items.blend` (Ctrl+S) to keep the two in step.
Items sit on a grid, 6 per row in level order, 0.8 m apart.

Blender MCP tips:
- Opening another .blend from code might drop the MCP connection (not tested), so it was avoided. Saving one
  scene as its own file uses `bpy.data.libraries.write(...)` without touching the open file.
- To look at another file's objects, link them temporarily with `bpy.data.libraries.load(path, link=True)`, then
  remove the library.
- Procedural (node-only) materials don't survive FBX export, so printed designs are generated as PNG textures with
  the `Canvas` painter and mapped with explicit UVs.
- Lessons from the 36 items: never copy an updated `recreo_kit.py` in the same batch as a script that loads it (it
  may load the old copy); `Canvas` sizes are millimetres; turn Solidify's Even Thickness off on sheets with zigzag
  or sharp folds; glossy flat faces reflect the key light and render pure white, so keep them matte; pale label
  backs glare through clear glass, so tint them; a `grid()` surface's normals depend on how `fn` maps u and v, so
  check which side the print lands on.
- See-through items (`kit.clear_mat`) use EEVEE "Blended" transparency with a facing-based alpha. That only works
  in Blender; in Unity they need a transparent material set up by hand.

## 2. Tools and connection

| Tool | Version / detail |
|---|---|
| Blender | 4.4.3, EEVEE Next |
| Blender MCP addon | mcp-for-blender, addon 1.8, protocol 14. Claude drives Blender through the Claude desktop app link to the PC (device `gojosatoru`, Windows 11) |
| Asset libraries in the addon | Poly Haven and Sketchfab on; Poly Pizza and all AI 3D generators off. Not used: every item is modelled from scratch |
| Unity (for the game) | 6000.3.25f1 (Unity 6.3 LTS), URP 2D, project at `D:\Recreo\Recreo` |
| Claude Code | 2.1.289, model Opus 5.5 (xhigh), Claude Pro plan |

## 3. Folder map

| Path | What it is |
|---|---|
| `BLENDER_ASSET_LOG.md` | This file |
| `Scripts/recreo_kit.py` | Shared helper script (§1) |
| `all36items.blend` | **Main working file** (saved by the developer, 2026-10-23): scene `Recreo_Items` with all 36 items, camera and lights, plus Blender's default `Scene` |
| `recreo_items.blend` | Scene-only copy written automatically by `kit.finish`. Scene `Recreo_Items`: all waste items, camera `Item_Camera`, lights in `Render_Rig`, world `Recreo_Item_World` |
| `Renders/Item_<id>.png` | Item sprites, 512 × 512, transparent |
| `FBX/Item_<id>.fbx` | Item models for Unity, textures embedded |
| `Textures/T_<Name>_<Part>.png` | Generated print textures |
| `Recreo_Items_ContactSheet.png` | All 36 sprites on one sheet, level order, with a bin-colour marker under each (for checking and for the report) |
| `recreo_bins_v2.blend` | **Current bins**: game labels, no "PLEASE RECYCLE" (§8) |
| `recreo_bins.blend`, `Bin_GENERAL.fbx` | Original bins from an earlier session (old labels), kept unchanged |
| `D:\Blender Asset\FunProject\` | Practice pieces, not for Recreo: `diamond_sword.blend` (§8), `FurnitureSet.blend` (not reviewed) |

## 4. How 3D fits into Recreo (2D game)

Recreo is a 2D drag-and-drop recycling game for **adults 18+**. Players sort 36 waste items into four Malaysian
bins. Art direction from the development log: **clean, flat, modern, clear icons**, not a children's style; the
bins differ by colour **and** label; **no brand packaging**.

Agreed approach (2026-10-23):
1. **Pre-render (main path).** Model in Blender, render transparent PNGs, use them as sprites in Unity.
2. **Real 3D (only for one or two showcase moments),** such as an item spinning on a reward screen.

Ideas list: (1) bins with a lid that opens when an item is dragged near; (2) the 36 waste items; (3) "before and
after" frames, like a can crushing; (4) "what it becomes" showcase (bottles → t-shirt, cans → bike, paper →
notebook); (5) background props; (6) 3D coins, medals and badges.

**Report impact (tell the developer, don't edit their log):** decision D19 in `DEVELOPMENT_LOG.md` says the final
art is AI-generated *images*. Using Blender renders is a design change: it needs a new decision entry (§A6), the
asset table (§A8) and software table (§A1, add Blender) updated, Blender process screenshots for report §4.4, and a
disclosure that the modelling was AI-assisted (Claude through the Blender MCP). The renders also replace the
placeholder Wikimedia photos, so those photo credits are no longer needed.

## 5. Item asset standard

| Setting | Value |
|---|---|
| Naming | Collection `Item_<CamelId>` (e.g. `Item_DrinkCan`), root empty `Item_<id>` (game id), parts `<CamelId>_<Part>` parented to the root |
| Scale | Real-world size in metres, base at z = 0, centred on the root |
| Style | Clean low/mid-poly, smooth shading with sharp edges over 35°, small bevels, matte surfaces unless the real thing is shiny. Generic designs: no logos, no readable text (text is drawn as grey bars) |
| Camera | `Item_Camera`, orthographic, from direction (0.35, −1, 0.45), re-aimed per item by `kit.frame` so the item fills 80 % of the frame |
| Lights (`Render_Rig`) | Area lights aimed at the item centre, 0.6 m away for small items (further and stronger for big ones, same look): Key 6.3 W from (−0.8, −1, 1); Fill 2.5 W, slightly blue, from (1, −0.8, 0.3); Rim 6 W from (0.6, 1, 0.8). Lowered on 2026-10-23 (the first values blew white paper out) |
| World | `Recreo_Item_World`, grey (0.55, 0.57, 0.6), strength 0.45 (hidden by the transparent film) |
| Render | EEVEE Next, 512 × 512, transparent film, PNG RGBA, colour management **Standard** |
| FBX | Selected only, Empty + Mesh, FBX Units Scale, bake space transform, forward −Z, up Y, modifiers applied, smoothing Face, textures copied and embedded |

## 6. Item tracker

| # | Id | Item | Bin | Status | Files | Notes |
|---|---|---|---|---|---|---|
| 1 | `office_paper` | Office paper | Paper | ✅ | `Renders/Item_office_paper.png`, `FBX/Item_office_paper.fbx`, `Textures/T_OfficePaper_Print.png` | Fanned A4 stack leaning back, printed top sheet |
| 2 | `envelope` | Envelope | Paper | ✅ | `Renders/Item_envelope.png`, `FBX/Item_envelope.fbx`, `Textures/T_Envelope_Back.png` | Brown kraft envelope, back with V flap |
| 3 | `newspaper` | Newspaper | Paper | ✅ | `Renders/Item_newspaper.png`, `FBX/Item_newspaper.fbx`, `Textures/T_Newspaper_Front.png` | Folded newspaper, generic front page |
| 4 | `drink_can` | Drink can | Plastic & Metal | ✅ | `Renders/Item_drink_can.png`, `FBX/Item_drink_can.fbx`, `Textures/T_DrinkCan_Paint.png` | Re-rendered with the lower standard lighting |
| 5 | `plastic_water_bottle` | Plastic water bottle | Plastic & Metal | ✅ | `Renders/Item_plastic_water_bottle.png`, `FBX/Item_plastic_water_bottle.fbx`, `Textures/T_WaterBottle_Label.png` | Clear PET bottle, blue label and ribbed cap |
| 6 | `yoghurt_cup` | Yoghurt cup | Plastic & Metal | ✅ | `Renders/Item_yoghurt_cup.png`, `FBX/Item_yoghurt_cup.fbx`, `Textures/T_YoghurtCup_Label.png`, `Textures/T_YoghurtCup_Lid.png` | Strawberry-style cup, foil peeled back |
| 7 | `cereal_box` | Cereal box | Paper | ✅ | `Renders/Item_cereal_box.png`, `FBX/Item_cereal_box.fbx`, `Textures/T_CerealBox_Front.png`, `Textures/T_CerealBox_Side.png` | Side barcode fixed (stripes were full height) |
| 8 | `egg_tray` | Egg tray | Paper | ✅ | `Renders/Item_egg_tray.png`, `FBX/Item_egg_tray.fbx`, `Textures/T_EggTray_Pulp.png` | 30-egg grey pulp tray, tilted back |
| 9 | `plastic_milk_bottle` | Plastic milk bottle | Plastic & Metal | ✅ | `Renders/Item_plastic_milk_bottle.png`, `FBX/Item_plastic_milk_bottle.fbx`, `Textures/T_MilkBottle_Label.png` | White HDPE jug, blue cap, drop label |
| 10 | `cardboard_box` | Cardboard box | Paper | ✅ | `Renders/Item_cardboard_box.png`, `FBX/Item_cardboard_box.fbx`, `Textures/T_CardboardBox_Label.png` | Open kraft box with flaps and a shipping label |
| 11 | `sardine_tin` | Sardine tin | Plastic & Metal | ✅ | `Renders/Item_sardine_tin.png`, `FBX/Item_sardine_tin.fbx`, `Textures/T_SardineTin_Label.png` | Tall red sardine can with ring pull |
| 12 | `biscuit_tin` | Biscuit tin | Plastic & Metal | ✅ | `Renders/Item_biscuit_tin.png`, `FBX/Item_biscuit_tin.fbx`, `Textures/T_BiscuitTin_Front.png`, `Textures/T_BiscuitTin_Side.png`, `Textures/T_BiscuitTin_Lid.png` | Blue and gold square tin with lid |
| 13 | `detergent_bottle` | Detergent bottle | Plastic & Metal | ✅ | `Renders/Item_detergent_bottle.png`, `FBX/Item_detergent_bottle.fbx`, `Textures/T_Detergent_Label.png` | Teal jug with handle, shirt-and-bubbles label |
| 14 | `aluminium_tray` | Aluminium food tray (clean) | Plastic & Metal | ✅ | `Renders/Item_aluminium_tray.png`, `FBX/Item_aluminium_tray.fbx` | Clean foil takeaway tray, crinkled walls |
| 15 | `jam_jar` | Jam jar | Glass | ✅ | `Renders/Item_jam_jar.png`, `FBX/Item_jam_jar.fbx`, `Textures/T_JamJar_Gingham.png`, `Textures/T_JamJar_Label.png` | Label back tinted jam-red (pale back glared through the glass) |
| 16 | `soy_sauce_bottle` | Soy sauce bottle | Glass | ✅ | `Renders/Item_soy_sauce_bottle.png`, `FBX/Item_soy_sauce_bottle.fbx`, `Textures/T_SoySauce_Label.png` | Dark glass kicap bottle, red cap, yellow label |
| 17 | `coffee_jar` | Coffee jar (glass) | Glass | ✅ | `Renders/Item_coffee_jar.png`, `FBX/Item_coffee_jar.fbx`, `Textures/T_CoffeeJar_Label.png` | Label back tinted dark brown (pale back glared through the glass) |
| 18 | `vinegar_bottle` | Vinegar bottle | Glass | ✅ | `Renders/Item_vinegar_bottle.png`, `FBX/Item_vinegar_bottle.fbx`, `Textures/T_Vinegar_Label.png` | Clear condiment bottle, flip cap, pale vinegar |
| 19 | `magazine` | Magazine | Paper | ✅ | `Renders/Item_magazine.png`, `FBX/Item_magazine.fbx`, `Textures/T_Magazine_Cover.png` | Glossy coral cover, leaf and sun, page edges |
| 20 | `paper_bag` | Paper bag | Paper | ✅ | `Renders/Item_paper_bag.png`, `FBX/Item_paper_bag.fbx`, `Textures/T_PaperBag_Front.png` | Kraft shopping bag with rope handles |
| 21 | `toilet_roll_tube` | Toilet roll tube | Paper | ✅ | `Renders/Item_toilet_roll_tube.png`, `FBX/Item_toilet_roll_tube.fbx`, `Textures/T_ToiletRoll_Outer.png` | Cardboard tube with spiral seam, on its side |
| 22 | `plastic_food_container` | Plastic food container (rinsed) | Plastic & Metal | ✅ | `Renders/Item_plastic_food_container.png`, `FBX/Item_plastic_food_container.fbx` | Clear tub, orange lid propped open |
| 23 | `fruit_tray` | Clear plastic fruit tray | Plastic & Metal | ✅ | `Renders/Item_fruit_tray.png`, `FBX/Item_fruit_tray.fbx`, `Textures/T_FruitTray_Sticker.png` | Clear PET punnet with ribs and a fruit sticker |
| 24 | `shampoo_bottle` | Shampoo bottle | Plastic & Metal | ✅ | `Renders/Item_shampoo_bottle.png`, `FBX/Item_shampoo_bottle.fbx`, `Textures/T_Shampoo_Body.png` | Pink oval bottle, white flip-top |
| 25 | `glass_bottle` | Glass bottle | Glass | ✅ | `Renders/Item_glass_bottle.png`, `FBX/Item_glass_bottle.fbx` | Empty clear soda-style bottle, green tint |
| 26 | `glass_juice_bottle` | Glass juice bottle | Glass | ✅ | `Renders/Item_glass_juice_bottle.png`, `FBX/Item_glass_juice_bottle.fbx`, `Textures/T_JuiceBottle_Label.png` | Wide-mouth glass bottle, orange cap and label |
| 27 | `banana_peel` | Banana peel | General Waste | ✅ | `Renders/Item_banana_peel.png`, `FBX/Item_banana_peel.fbx`, `Textures/T_Banana_Skin.png` | Four-flap peel with brown tips and spots |
| 28 | `leftover_rice` | Leftover rice | General Waste | ✅ | `Renders/Item_leftover_rice.png`, `FBX/Item_leftover_rice.fbx`, `Textures/T_Rice_BananaLeaf.png` | Rice mound on a banana leaf |
| 29 | `used_tissue` | Used tissue | General Waste | ✅ | `Renders/Item_used_tissue.png`, `FBX/Item_used_tissue.fbx` | Crumpled tissue ball with two loose flaps |
| 30 | `greasy_pizza_box` | Greasy pizza box | General Waste | ✅ | `Renders/Item_greasy_pizza_box.png`, `FBX/Item_greasy_pizza_box.fbx`, `Textures/T_PizzaBox_Lid.png`, `Textures/T_PizzaBox_LidInside.png`, `Textures/T_PizzaBox_Floor.png` | Open box, greasy lid and floor, leftover crust |
| 31 | `used_paper_towel` | Used paper towel | General Waste | ✅ | `Renders/Item_used_paper_towel.png`, `FBX/Item_used_paper_towel.fbx`, `Textures/T_PaperTowel_Print.png` | Stained, crinkled kitchen-roll sheet |
| 32 | `paper_coffee_cup` | Paper coffee cup | General Waste | ✅ | `Renders/Item_paper_coffee_cup.png`, `FBX/Item_paper_coffee_cup.fbx`, `Textures/T_CoffeeCup_Print.png`, `Textures/T_CoffeeCup_Sleeve.png` | Takeaway cup, kraft sleeve, dark lid |
| 33 | `dirty_food_container` | Dirty food container | General Waste | ✅ | `Renders/Item_dirty_food_container.png`, `FBX/Item_dirty_food_container.fbx` | The #22 tub with leftover curry and rice, lid open |
| 34 | `disposable_diaper` | Disposable diaper | General Waste | ✅ | `Renders/Item_disposable_diaper.png`, `FBX/Item_disposable_diaper.fbx`, `Textures/T_Diaper_Print.png` | Fastened diaper, stars print, blue tapes |
| 35 | `styrofoam_box` | Styrofoam food box | General Waste | ✅ | `Renders/Item_styrofoam_box.png`, `FBX/Item_styrofoam_box.fbx`, `Textures/T_Styrofoam_Beads.png` | White foam clamshell, lid open |
| 36 | `plastic_cutlery` | Disposable plastic spoon and fork | General Waste | ✅ | `Renders/Item_plastic_cutlery.png`, `FBX/Item_plastic_cutlery.fbx` | White PS spoon and fork, crossed (fork rebuilt after review) |

## 7. Item details

<!-- ITEM:drink_can -->
### #4 Drink can (`drink_can`, Plastic & Metal)
- **Size:** 66 × 115 mm (standard Malaysian 320–330 ml can).
- **Parts:** `DrinkCan_Body` (revolved profile, 48 segments: domed bottom, foot ring, body, neck taper, rolled rim,
  countersunk lid; slot 0 aluminium, slot 1 paint on the straight wall only), `DrinkCan_Mouth` (teardrop opening
  score), `DrinkCan_Tab` (oval pull tab with finger hole, Solidify + Bevel, tilted 3°), `DrinkCan_Rivet`.
- **Materials:** `DrinkCan_Aluminium` (#c9ced3, metallic 0.85, rough 0.28), `DrinkCan_Aluminium_Dark` (#8e959c),
  `DrinkCan_Paint` (texture `T_DrinkCan_Paint`, metallic 0.15, rough 0.32, coat 0.35).
- **Print (generic):** deep green #0f6b4f lower half with 46 white bubble dots (seed 7), a wavy white band
  (`v + 0.06·sin(2θ)`), a thin lime #74c43c stripe, a second white line, lime top. 1024 × 512, made with numpy.
- **UVs:** body only, u = angle ÷ 2π, v = height ÷ 115.2 mm.
- **Not done yet:** crushed version for the reward frames.
- **Bounding box:** 66 × 66 × 115 mm · **Faces (with modifiers):** 1239 · **Camera ortho scale:** 0.1736
<!-- /ITEM:drink_can -->

<!-- ITEM:office_paper -->
### #1 Office paper (`office_paper`, Paper)
- **Size:** A4 sheets, 210 × 297 mm.
- **Pose:** a fanned stack of four sheets (rotated −7°, 5°, −2°, 1°) leaning back 55° from its bottom edge, so it
  reads in the fixed camera view (flat paper becomes a thin sliver at that angle).
- **Parts:** `OfficePaper_Sheet1–3` (plain), `OfficePaper_Top` (printed, top-right corner curls up). Each is a
  10 × 14 grid with a slight sag, Solidify 0.4 mm.
- **Materials:** `OfficePaper_White` (#e4e4de, rough 0.85; darker than the top so the edges show),
  `OfficePaper_Print` (texture `T_OfficePaper_Print`, rough 0.8).
- **Print (generic):** dark heading bar, thin blue rule, grey text bars, a light table block. 512 × 724 px.
- **Bounding box:** 251 × 184 × 272 mm · **Faces (with modifiers):** 1312 · **Camera ortho scale:** 0.4301
<!-- /ITEM:office_paper -->

<!-- ITEM:envelope -->
### #2 Envelope (`envelope`, Paper)
- **Size:** DL envelope, 220 × 110 mm, 2.5 mm thick.
- **Look:** brown kraft (common for official letters in Malaysia), shown from the back so the V flap reads.
  Leans back 55° from its bottom edge, like the office paper.
- **Parts:** `Envelope_Body` (bevelled board; printed back face), `Envelope_Flap` (triangular top flap, 0.6 mm,
  bevelled, sitting on the back).
- **Materials:** `Envelope_Back` (texture `T_Envelope_Back`: side flaps darker, bottom flap lighter, seam lines),
  `Envelope_Kraft` (#9c703f, edges and front), `Envelope_Flap` (#b88b56).
- **Bounding box:** 220 × 65 × 92 mm · **Faces (with modifiers):** 46 · **Camera ortho scale:** 0.2865
<!-- /ITEM:envelope -->

<!-- ITEM:newspaper -->
### #3 Newspaper (`newspaper`, Paper)
- **Size:** folded broadsheet, 290 × 380 × 8 mm.
- **Pose:** leans back 50° from its bottom edge, turned −8°.
- **Parts:** `Newspaper_Folded`: one extruded cross-section with a square right edge and a rounded fold on the
  left; Bevel 0.6 mm.
- **Materials:** `Newspaper_Front` (texture `T_Newspaper_Front`), `Newspaper_Paper` (#cfccc2, edges and back).
- **Print (generic, no real masthead):** dark masthead block with a blank panel, headline bars, a blue-grey photo
  box with simple hills and a sun, caption, text columns, a second headline. Newsprint tint. 580 × 760 px.
- **Bounding box:** 322 × 288 × 296 mm · **Faces (with modifiers):** 53 · **Camera ortho scale:** 0.5092
<!-- /ITEM:newspaper -->

<!-- ITEM:plastic_water_bottle -->
### #5 Plastic water bottle (`plastic_water_bottle`, Plastic & Metal)
- **Size:** 500 ml PET bottle, 65 × 205 mm.
- **Parts:** `WaterBottle_Body` (revolved shell, 48 segments: domed base, a grip ring below the label, three above,
  shoulder, neck ring and finish), `WaterBottle_Cap` (revolved, 60 segments, every other side vertex pushed in
  3.5 % for ribs), `WaterBottle_Label` (open cylinder 52–112 mm, Solidify 0.3 mm inwards with a pale inner side).
- **Materials:** `WaterBottle_PET` (see-through, `kit.clear_mat`, #cfe8f4, alpha 0.10 → 0.7 at the edges),
  `WaterBottle_Cap` (#1f78c8), `WaterBottle_Label` (texture `T_WaterBottle_Label`), `WaterBottle_LabelBack`.
- **Print (generic):** blue vertical gradient, two white waves, a water-drop icon front and back, white text bars.
- **Unity note:** the PET material is transparent only in Blender; give it a transparent URP material if the FBX
  is used.
- **Bounding box:** 65 × 65 × 205 mm · **Faces (with modifiers):** 1908 · **Camera ortho scale:** 0.2682
<!-- /ITEM:plastic_water_bottle -->

<!-- ITEM:yoghurt_cup -->
### #6 Yoghurt cup (`yoghurt_cup`, Plastic & Metal)
- **Size:** 150 g cup, 78 mm across the rim, 73 mm tall (lid peeled up adds height).
- **Look:** open and empty (the game's hint is "Rinse it first"): the foil lid is peeled back from the front.
- **Parts:** `YoghurtCup_Cup` (one revolved closed shell, 56 segments: outer wall, rolled rim, inner wall; label
  on the outer wall only), `YoghurtCup_Lid` (28 × 28 grid mapped to a disc; the front part curls up and back
  around a hinge 6 mm behind the centre, curl radius 11 mm; Solidify 0.25 mm with a silver underside).
- **Materials:** `YoghurtCup_Label` (texture `T_YoghurtCup_Label`), `YoghurtCup_Plastic` (#f3f2ee),
  `YoghurtCup_LidPrint` (texture `T_YoghurtCup_Lid`), `YoghurtCup_Foil` (#d9dde2, metallic 0.9).
- **Print (generic):** white cup with a pink wave band, a strawberry icon front and back, pink and white bars; lid
  with a pink ring and a strawberry.
- **Bounding box:** 78 × 78 × 108 mm · **Faces (with modifiers):** 2296 · **Camera ortho scale:** 0.1733
<!-- /ITEM:yoghurt_cup -->

<!-- ITEM:cereal_box -->
### #7 Cereal box (`cereal_box`, Paper)
- **Size:** 190 × 65 × 280 mm.
- **Parts:** `CerealBox_Box` (bevelled box, 1.2 mm; front/back, sides and top/bottom on separate materials),
  `CerealBox_TopSeam` (thin strip along the top fold).
- **Materials:** `CerealBox_Front` (texture `T_CerealBox_Front`), `CerealBox_Side` (texture `T_CerealBox_Side`),
  `CerealBox_Board` (#f28d22).
- **Print (generic, no brand):** orange-to-yellow gradient with a sun burst, a blank red banner where a logo would
  be, a blue bowl of cereal flakes and milk, a small white flash; side has a nutrition panel (grey bars), a red
  block and a barcode.
- **Bounding box:** 190 × 65 × 281 mm · **Faces (with modifiers):** 80 · **Camera ortho scale:** 0.3828
<!-- /ITEM:cereal_box -->

<!-- ITEM:egg_tray -->
### #8 Egg tray (`egg_tray`, Paper)
- **Size:** 30-egg paper-pulp tray (6 × 5 cups on a 48 mm pitch), about 304 × 259 mm; cups and peaks span about
  50 mm.
- **Pose:** tilted back 18° so the cups read in the camera view.
- **Parts:** `EggTray_Tray`: one 96 × 80 grid shaped by `z = −A·sign(f)·|f|^0.6`, f = (cos + cos)/2 per cell (cups
  at the cell centres, pointed peaks at the corners), easing into a sloped outer flange; Solidify 2.2 mm.
- **Materials:** `EggTray_Pulp` (texture `T_EggTray_Pulp`: grey-beige with grain and light/dark flecks, rough 0.95).
- **Bounding box:** 304 × 259 × 127 mm · **Faces (with modifiers):** 15712 · **Camera ortho scale:** 0.4656
<!-- /ITEM:egg_tray -->

<!-- ITEM:milk_carton -->
### (Removed 2026-10-24, replaced by `plastic_milk_bottle`) #9 Milk carton (`milk_carton`, Paper; ⚠ classification awaiting the developer's review)
- **Size:** 1 L gable-top carton, 70 × 70 mm base, 195 mm body, 242 mm to the top of the fin.
- **Parts:** `MilkCarton_Body` (box, front/back and sides printed), `MilkCarton_Gable` (triangular prism roof,
  ridge along x), `MilkCarton_Fin` (sealed top fin), `MilkCarton_Cap` (ribbed screw cap on the front slope,
  tilted 46.6° to sit flat on it).
- **Materials:** `MilkCarton_Front` (texture `T_MilkCarton_Front`), `MilkCarton_Side` (texture
  `T_MilkCarton_Side`), `MilkCarton_White` (#f4f4f1), `MilkCarton_Cap` (#1f6fc0).
- **Print (generic):** white with a pale-blue top, a blue wave band at the bottom, a blank blue banner, a glass of
  milk and a drop; side has a nutrition panel and a barcode.
- **Bounding box:** 70 × 72 × 242 mm · **Faces (with modifiers):** 312 · **Camera ortho scale:** 0.3099
<!-- /ITEM:milk_carton -->

<!-- ITEM:cardboard_box -->
### #10 Cardboard box (`cardboard_box`, Paper)
- **Size:** 300 × 220 × 200 mm regular slotted box, 4 mm board; flaps 110 mm.
- **Pose:** open: back flap up and tilted back 18°, side flaps tilted out 24°, front flap folded forward and down
  (122°) so the inside shows.
- **Parts:** `CardboardBox_Body` (open-top box, Solidify 4 mm inwards, lighter inside), four `CardboardBox_Flap*`
  (bevelled boards hinged at the top edges; the face toward the box uses the inside colour),
  `CardboardBox_Label` (shipping label decal on the front wall).
- **Materials:** `CardboardBox_Kraft` (#a8773f), `CardboardBox_Inside` (#c39660), `CardboardBox_Label` (texture
  `T_CardboardBox_Label`: blank heading, grey bars, barcode).
- **Bounding box:** 389 × 346 × 305 mm · **Faces (with modifiers):** 159 · **Camera ortho scale:** 0.5491
<!-- /ITEM:cardboard_box -->

<!-- ITEM:sardine_tin -->
### #11 Sardine tin (`sardine_tin`, Plastic & Metal)
- **Size:** tall round 425 g can, 76 × 113 mm.
- **Parts:** `SardineTin_Can` (revolved tinplate body, 56 segments: double-seamed rims top and bottom, countersunk
  lid with a score ring), `SardineTin_Label` (open cylinder 10–102 mm, Solidify 0.3 mm), `SardineTin_Ring`
  (ring pull, tube swept round an oval), `SardineTin_Tab`, `SardineTin_Rivet`.
- **Materials:** `SardineTin_Tinplate` (#c6cbd0, metallic 0.9), `SardineTin_Label` (texture
  `T_SardineTin_Label`), `SardineTin_LabelBack`.
- **Print (generic, no brand):** red label, dark red top and bottom bands, a yellow wave, two white fish, a tomato
  on a white disc ("in tomato sauce"), a white name panel left blank.
- **Bounding box:** 76 × 76 × 113 mm · **Faces (with modifiers):** 1526 · **Camera ortho scale:** 0.1772
<!-- /ITEM:sardine_tin -->

<!-- ITEM:biscuit_tin -->
### #12 Biscuit tin (`biscuit_tin`, Plastic & Metal)
- **Size:** square tin with a lift-off lid, 200 mm body (lid 206 mm), 132 mm tall with the lid.
- **Parts:** `BiscuitTin_Body` (rounded-square prism, corner radius 22 mm, Bevel 1.5 mm; flat front/back and
  sides printed, corners plain), `BiscuitTin_Lid` (rounded-square prism overlapping the body by 12 mm, gold
  sides, printed top, Bevel 3 mm).
- **Materials:** `BiscuitTin_Front`, `BiscuitTin_Side`, `BiscuitTin_LidTop` (textures `T_BiscuitTin_Front`,
  `T_BiscuitTin_Side`, `T_BiscuitTin_Lid`), `BiscuitTin_Blue` (#1d4fa3, metallic 0.35, coat 0.4),
  `BiscuitTin_Gold` (#d4a32a, metallic 0.85).
- **Print (generic, no brand):** royal blue with gold bands; front panel with a round cookie, a cracker and a pink
  wafer under a blank red ribbon; sides with gold rings; lid with a gold frame and a cookie medallion.
- **Lesson:** `Canvas` sizes are in millimetres. Passing metres put every drawing off the canvas on the first try.
- **Bounding box:** 206 × 206 × 132 mm · **Faces (with modifiers):** 436 · **Camera ortho scale:** 0.3281
<!-- /ITEM:biscuit_tin -->

<!-- ITEM:detergent_bottle -->
### #13 Detergent bottle (`detergent_bottle`, Plastic & Metal)
- **Size:** about 2 L HDPE jug, 130 × 82 mm body, 256 mm to the top of the cap (155 mm wide with the handle).
- **Parts:** `Detergent_Body` (lofted rounded-rectangle sections that taper into a shoulder shifted to the left,
  Subdivision 1), `Detergent_Handle` (tube swept over the top-right and down the side, flattened for a grip),
  `Detergent_Cap` (ribbed screw cap), `Detergent_Label` (front decal).
- **Materials:** `Detergent_HDPE` (#13a1b4, rough 0.35, coat 0.25), `Detergent_Cap` (#0e4e8c),
  `Detergent_Label` (texture `T_Detergent_Label`).
- **Print (generic, no brand):** white label with a blank pink banner, a blue T-shirt with bubbles, grey bars, a
  teal wave at the bottom.
- **Bounding box:** 155 × 82 × 256 mm · **Faces (with modifiers):** 1390 · **Camera ortho scale:** 0.3421
<!-- /ITEM:detergent_bottle -->

<!-- ITEM:aluminium_tray -->
### #14 Aluminium food tray, clean (`aluminium_tray`, Plastic & Metal)
- **Size:** rectangular foil takeaway tray, 180 × 120 mm base, 220 × 160 mm at the top, 45 mm deep, flange to
  243 × 183 mm. Turned −12°.
- **Look:** clean and empty (the game's hint: "Metal, as long as it's clean"); no lid.
- **Parts:** `AluTray_Tray`: lofted rounded rectangles (9 wall levels with random radial crinkles, stronger round the
  corners, seed 14), a flat flange and a lip curling down; recessed bottom panel; Solidify 0.4 mm.
- **Materials:** `AluTray_Foil` (#d3d7dc, metallic 1.0, rough 0.28).
- **Bounding box:** 276 × 230 × 46 mm · **Faces (with modifiers):** 1302 · **Camera ortho scale:** 0.3784
<!-- /ITEM:aluminium_tray -->

<!-- ITEM:jam_jar -->
### #15 Jam jar (`jam_jar`, Glass)
- **Size:** 72 × 96 mm glass jar (82 × 105 mm with the cloth).
- **Parts:** `JamJar_Jar` (revolved glass shell with a short screw neck), `JamJar_Lid` (red metal lid),
  `JamJar_Cloth` (40 × 40 grid draped over the lid with a 7-wave hem, corners trimmed round, Solidify 0.6 mm),
  `JamJar_Twine` (tube ring), `JamJar_Label` (band 22–68 mm, Solidify 0.3 mm).
- **Materials:** `Glass_Clear` (shared see-through glass, #e3f1ec, alpha 0.08 → 0.72), `JamJar_Lid` (#c4322e),
  `JamJar_Gingham` (texture `T_JamJar_Gingham`, red-and-white check), `JamJar_Twine`, `JamJar_Label` (texture
  `T_JamJar_Label`: cream with burgundy rules and a pair of cherries), `JamJar_LabelBack` (#8a1f2e jam red: seen through the glass it reads as jam left inside; a pale back showed as a glaring white band).
- **Unity note:** the glass is transparent only in Blender.
- **Bounding box:** 82 × 83 × 105 mm · **Faces (with modifiers):** 4640 · **Camera ortho scale:** 0.168
<!-- /ITEM:jam_jar -->

<!-- ITEM:soy_sauce_bottle -->
### #16 Soy sauce bottle (`soy_sauce_bottle`, Glass)
- **Size:** kicap-style glass bottle, 64 × 276 mm with the cap.
- **Parts:** `SoySauce_Bottle` (revolved shell: body, sloped shoulder, long neck, lip), `SoySauce_Cap` (red),
  `SoySauce_Label` (band 40–142 mm, Solidify 0.3 mm), `SoySauce_NeckBand` (red band on the neck).
- **Materials:** `Glass_DarkSauce` (see-through dark brown, #2b1707, alpha 0.86 → 0.98, so it reads as dark glass
  or sauce), `SoySauce_Cap` / `SoySauce_Red` (#c8241f), `SoySauce_Label` (texture `T_SoySauce_Label`),
  `SoySauce_LabelBack`.
- **Print (generic, no brand):** yellow label with red top and bottom bands, a blank white name panel, a green
  soybean pod, brown bars.
- **Bounding box:** 65 × 65 × 276 mm · **Faces (with modifiers):** 1504 · **Camera ortho scale:** 0.3465
<!-- /ITEM:soy_sauce_bottle -->

<!-- ITEM:coffee_jar -->
### #17 Coffee jar, glass (`coffee_jar`, Glass)
- **Size:** instant-coffee jar, 85 × 149 mm with the lid.
- **Parts:** `CoffeeJar_Jar` (revolved glass shell with a broad shoulder and wide neck), `CoffeeJar_Lid` (dark
  brown, 72 ribs), `CoffeeJar_Label` (band 24–100 mm, Solidify 0.3 mm).
- **Materials:** `Glass_Clear` (shared), `CoffeeJar_Lid` (#3b2416), `CoffeeJar_Label` (texture
  `T_CoffeeJar_Label`), `CoffeeJar_LabelBack` (#4a2c17 dark brown; a pale back glared through the glass).
- **Print (generic, no brand):** brown gradient with a cream top band and gold rules, a blank gold name panel, a
  steaming white cup on a saucer, three coffee beans.
- **Bounding box:** 86 × 86 × 149 mm · **Faces (with modifiers):** 1032 · **Camera ortho scale:** 0.2208
<!-- /ITEM:coffee_jar -->

<!-- ITEM:vinegar_bottle -->
### #18 Vinegar bottle (`vinegar_bottle`, Glass)
- **Size:** condiment-style glass bottle, 63 × 224 mm with the cap.
- **Look:** clear glass, short neck, green flip-top cap and pale vinegar inside (about 70 % full). A first
  version with green glass and a long neck looked like a wine bottle, so it was rebuilt.
- **Parts:** `Vinegar_Bottle` (revolved shell), `Vinegar_Liquid` (inner revolve, flat top at 115 mm),
  `Vinegar_Cap`, `Vinegar_CapNozzle`, `Vinegar_CapTab`, `Vinegar_Label` (band 30–125 mm, Solidify 0.3 mm).
- **Materials:** `Glass_Clear` (shared), `Vinegar_Liquid` (see-through pale yellow, #f1dc8f), `Vinegar_Cap`
  (#2f8a3e), `Vinegar_Label` (texture `T_Vinegar_Label`), `Vinegar_LabelBack`.
- **Print (generic, no brand):** white label with green bands, a blank green name panel, a golden drop and a leaf,
  grey bars.
- **Bounding box:** 64 × 64 × 224 mm · **Faces (with modifiers):** 1472 · **Camera ortho scale:** 0.2835
<!-- /ITEM:vinegar_bottle -->

<!-- ITEM:magazine -->
### #19 Magazine (`magazine`, Paper)
- **Size:** 210 × 275 mm, 5 mm thick.
- **Pose:** leans back 52° from its bottom edge, turned 10°, slight bulge, bottom-right corner lifting.
- **Parts:** `Magazine_Body`: 14 × 18 grid, Solidify 5 mm (front cover, dark back cover, white page edges on the
  rim via `material_offset_rim`).
- **Materials:** `Magazine_Cover` (texture `T_Magazine_Cover`, glossy: rough 0.25, coat 0.3), `Magazine_Back`
  (#1d2a44), `Magazine_Pages` (#f2f1ec).
- **Print (generic, no title):** coral gradient, yellow sun, a stylised green leaf, a navy masthead strip with
  blocky white shapes instead of letters, white cover-line bars, a yellow badge, a barcode.
- **Bounding box:** 249 × 258 × 222 mm · **Faces (with modifiers):** 568 · **Camera ortho scale:** 0.3801
<!-- /ITEM:magazine -->

<!-- ITEM:paper_bag -->
### #20 Paper bag (`paper_bag`, Paper)
- **Size:** kraft shopping bag, 240 × 130 × 300 mm (383 mm to the top of the handles).
- **Parts:** `PaperBag_Body` (six-sided outline with the side gussets folded in 26 mm, open top, Solidify 0.7 mm
  with a lighter inside), `PaperBag_HandleFront` / `PaperBag_HandleBack` (paper rope arches, 2.8 mm tubes).
- **Materials:** `PaperBag_Front` (texture `T_PaperBag_Front`: kraft with grain and faint vertical fibres, a darker
  top hem, a white leaf stamp and a bar), `PaperBag_Kraft` (#ab7b45), `PaperBag_Inside` (#c49a62),
  `PaperBag_Rope` (#9a6a36).
- **Note:** the first stamp (leaf in a ring with a line across) read like a "no" sign, so it became a plain leaf.
- **Bounding box:** 240 × 130 × 383 mm · **Faces (with modifiers):** 356 · **Camera ortho scale:** 0.5283
<!-- /ITEM:paper_bag -->

<!-- ITEM:toilet_roll_tube -->
### #21 Toilet roll tube (`toilet_roll_tube`, Paper)
- **Size:** 45 × 98 mm cardboard tube, 1.2 mm wall.
- **Pose:** lying on its side, turned −38° so the opening faces the camera.
- **Parts:** `ToiletRoll_Tube`: revolved closed wall profile (outer, ends, inner), 48 segments; outer wall printed,
  inner wall and ends plain.
- **Materials:** `ToiletRoll_Outer` (texture `T_ToiletRoll_Outer`: brown board with grain, a spiral seam (dark line
  with a light edge) and a few white tissue scraps near one end), `ToiletRoll_Inner` (#c09264).
- **Bounding box:** 105 × 96 × 45 mm · **Faces (with modifiers):** 192 · **Camera ortho scale:** 0.1135
<!-- /ITEM:toilet_roll_tube -->

<!-- ITEM:plastic_food_container -->
### #22 Plastic food container, rinsed (`plastic_food_container`, Plastic & Metal)
- **Size:** 170 × 120 × 68 mm clear tub (182 × 132 mm lid); 191 × 144 × 113 mm as posed.
- **Look:** clear tub with an orange lid, matching the placeholder photo the developer approved; lid propped up at
  the front (tilted −14°, turned 4°) so the empty inside shows.
- **Parts:** `Container_Body` (lofted rounded rectangles with a flange, Solidify 1 mm), `Container_Lid` (lofted
  skirt, rim and raised centre panel, Solidify 1.2 mm).
- **Materials:** `Container_PP` (see-through, #eef4f6, alpha 0.10 → 0.65), `Container_Lid` (#f07a1a).
- **Unity note:** the tub is transparent only in Blender.
- **Bounding box:** 191 × 144 × 113 mm · **Faces (with modifiers):** 652 · **Camera ortho scale:** 0.2692
<!-- /ITEM:plastic_food_container -->

<!-- ITEM:aerosol_can -->
### (Removed 2026-10-24, replaced by `fruit_tray`) #23 Empty aerosol can (`aerosol_can`, Plastic & Metal; ⚠ classification awaiting the developer's review)
- **Size:** 53 × 202 mm with the spray button.
- **Look:** a generic air freshener with no cap, so the spray button shows. Deliberately not insect spray (hazardous
  items were removed from the game, D15).
- **Parts:** `Aerosol_Can` (revolved: domed base, body, shoulder dome, valve cup; printed body, steel ends),
  `Aerosol_Actuator` (white button with a top sloping to the front), `Aerosol_Nozzle` (dark spray hole).
- **Materials:** `Aerosol_Print` (texture `T_Aerosol_Print`, metallic 0.3, coat 0.35), `Aerosol_Steel`
  (#c9cdd2), `Aerosol_Actuator` (#f2f2f0), `Aerosol_NozzleHole`.
- **Print (generic, no brand):** lavender-to-sky gradient, a white wave, white and lilac flowers, a blank white name
  panel, white bars.
- **Bounding box:** 53 × 53 × 202 mm · **Faces (with modifiers):** 1104 · **Camera ortho scale:** 0.2547
<!-- /ITEM:aerosol_can -->

<!-- ITEM:shampoo_bottle -->
### #24 Shampoo bottle (`shampoo_bottle`, Plastic & Metal)
- **Size:** 250 ml oval squeeze bottle, 70 × 42 mm, 209 mm with the cap.
- **Parts:** `Shampoo_Body` (lofted ellipses, 48 points: base, body, shoulder, neck; printed all round),
  `Shampoo_Cap` (white elliptical flip-top), `Shampoo_CapLine` (thin grey band marking the flip lid).
- **Materials:** `Shampoo_Body` (texture `T_Shampoo_Body`, rough 0.3, coat 0.35), `Shampoo_Cap` (#f6f4f2),
  `Shampoo_CapLine`.
- **Print (generic, no brand):** pink-to-blush gradient; white front label with a blank pink name panel, three pink
  hair waves, bubble rings, grey bars.
- **Bounding box:** 70 × 42 × 209 mm · **Faces (with modifiers):** 582 · **Camera ortho scale:** 0.2662
<!-- /ITEM:shampoo_bottle -->

<!-- ITEM:glass_bottle -->
### #25 Glass bottle (`glass_bottle`, Glass)
- **Size:** 250 ml soda-style bottle, 62 × 198 mm.
- **Look:** empty, no label, no cap, faint green bottle-glass tint. Kept clearly non-alcoholic (no beer or wine
  shape) and different from the labelled juice bottle.
- **Parts:** `GlassBottle_Bottle`: one revolved shell, 64 segments: thick base, four embossed grip rings, long
  shoulder, neck with a crown-cap lip, open mouth with a short inner wall.
- **Materials:** `Glass_ClearBottle` (see-through, #bfe3cc, alpha 0.07 → 0.85 at the edges).
- **Unity note:** transparent only in Blender.
- **Bounding box:** 62 × 62 × 198 mm · **Faces (with modifiers):** 1984 · **Camera ortho scale:** 0.2669
<!-- /ITEM:glass_bottle -->

<!-- ITEM:glass_juice_bottle -->
### #26 Glass juice bottle (`glass_juice_bottle`, Glass)
- **Size:** 300 ml wide-mouth bottle, 64 × 161 mm with the cap.
- **Parts:** `JuiceBottle_Bottle` (revolved glass shell, rounded shoulder, wide neck), `JuiceBottle_Cap` (orange
  metal twist cap, 64 ribs), `JuiceBottle_Label` (band 26–98 mm, Solidify 0.3 mm).
- **Materials:** `Glass_Clear` (shared), `JuiceBottle_Cap` (#f08a1c, metallic 0.55), `JuiceBottle_Label`
  (texture `T_JuiceBottle_Label`), `JuiceBottle_LabelBack` (#c9772a; a pale back showed as a glaring white patch
  through the glass).
- **Print (generic, no brand):** orange label with darker bands and yellow rules, an orange slice with two leaves,
  a blank white name panel, pale bars.
- **Bounding box:** 64 × 64 × 161 mm · **Faces (with modifiers):** 1096 · **Camera ortho scale:** 0.219
<!-- /ITEM:glass_juice_bottle -->

<!-- ITEM:banana_peel -->
### #27 Banana peel (`banana_peel`, General Waste)
- **Size:** about 200 × 209 × 63 mm as laid out.
- **Pose:** lying on the ground, four flaps spread out from the bottom end with its dark nub on top.
- **Parts:** `Banana_Flap1–4` (8 × 22 grids shaped as tapering strips that arch down to the ground, cupped across,
  tips curling up, each slightly twisted; faces reversed so the skin is on top; Solidify 2.2 mm with the cream inner
  side underneath), `Banana_Base` (revolved stub), `Banana_Nub` (dark tip).
- **Materials:** `Banana_Skin` (texture `T_Banana_Skin`: yellow fading toward the tip, which browns, small brown
  spots, a faint ridge line), `Banana_Inner` (#efe6c4), `Banana_Nub` (#4a3214).
- **Note:** first try had the cream side up (grid normals pointed down) and long thin flaps like a starfish.
- **Bounding box:** 200 × 209 × 63 mm · **Faces (with modifiers):** 1852 · **Camera ortho scale:** 0.2905
<!-- /ITEM:banana_peel -->

<!-- ITEM:leftover_rice -->
### #28 Leftover rice (`leftover_rice`, General Waste)
- **Size:** about 195 × 160 × 40 mm.
- **Look:** a mound of cooked rice on a torn piece of banana leaf (leftover nasi); both are food waste, so the bin
  stays General Waste.
- **Parts:** `Rice_Leaf` (24 × 16 grid with gentle waves, corners trimmed to a leaf outline, Solidify 0.6 mm,
  turned −15°), `Rice_Core` (dome under the grains, 92 × 80 × 34 mm), `Rice_Grains` (636 small ellipsoids,
  6.2 × 2.3 mm, 6 × 4 segments, random positions and angles with seed 28; 16 loose on the leaf).
- **Materials:** `Rice_BananaLeaf` (texture `T_Rice_BananaLeaf`: green with a pale midrib and diagonal veins,
  glossy), `Rice_LeafBack` (#5d9b4c), `Rice_Grain` (#ebe6d8), `Rice_Core` (#d9d3c2).
- **Bounding box:** 195 × 160 × 40 mm · **Faces (with modifiers):** 16424 · **Camera ortho scale:** 0.2605
<!-- /ITEM:leftover_rice -->

<!-- ITEM:used_tissue -->
### #29 Used tissue (`used_tissue`, General Waste)
- **Size:** crumpled ball about 77 × 75 × 69 mm.
- **Parts:** `Tissue_Ball` (icosphere, 5 subdivisions, pushed out with Perlin fractal noise plus sharp ridged
  creases (`ridge^8`), squashed to 80 % height; smooth shading with sharp edges over 42°), `Tissue_Flap1–2` (small
  crinkled grid flaps sticking out, Solidify 0.6 mm).
- **Materials:** `Tissue_Paper` (#c6c8c4, rough 0.95; a brighter white clipped to pure white under the lights).
- **Note:** took four tries: too spiky, then too smooth (marshmallow), then too faceted.
- **Bounding box:** 77 × 75 × 69 mm · **Faces (with modifiers):** 5792 · **Camera ortho scale:** 0.1132
<!-- /ITEM:used_tissue -->

<!-- ITEM:greasy_pizza_box -->
### #30 Greasy pizza box (`greasy_pizza_box`, General Waste)
- **Size:** 300 × 300 × 40 mm box; 304 × 378 × 344 mm with the lid open.
- **Look:** lid opened back (−104°) so the greasy inside of the lid faces the camera; oil ring, grease blotches,
  cheese bits and crumbs on the floor; one leftover crust. This is why it goes in General Waste ("Oil and food stop
  paper from being recycled").
- **Parts:** `PizzaBox_Base` (open tray, Solidify 3 mm), `PizzaBox_Lid` (board hinged at the back: printed outside,
  greasy inside), `PizzaBox_LidFront` (front flap), `PizzaBox_FloorDecal`, `PizzaBox_Crust` (tapered tube arc).
- **Materials:** `PizzaBox_LidTop` (texture `T_PizzaBox_Lid`: red pizza icon, blank banner, stains; on the outside,
  not seen in the sprite), `PizzaBox_LidInside` (texture `T_PizzaBox_LidInside`), `PizzaBox_Floor` (texture
  `T_PizzaBox_Floor`), `PizzaBox_Board` (#a87c4a), `PizzaBox_Inside` (#c9b08a), `PizzaBox_Crust` (#b8752c).
- **Note:** a nearly closed lid hid both the print and the grease from this camera angle, so the lid was opened
  right back.
- **Bounding box:** 304 × 378 × 344 mm · **Faces (with modifiers):** 301 · **Camera ortho scale:** 0.6079
<!-- /ITEM:greasy_pizza_box -->

<!-- ITEM:receipt -->
### (Removed 2026-10-24, replaced by `used_paper_towel`) #31 Receipt (`receipt`, General Waste; ⚠ classification awaiting the developer's review)
- **Size:** 80 mm thermal-paper strip, 190 mm long; 106 × 132 × 111 mm as posed.
- **Pose:** the bottom 45 mm curls forward into a loose roll (radius 12 mm); the rest leans back 48°; slight cup
  across the width; turned 14°.
- **Parts:** `Receipt_Strip`: 16 × 48 grid with a zigzag torn top edge; Solidify 0.3 mm with **Even Thickness off**
  (with it on, the zigzag corners shot spikes out to 2.4 m).
- **Materials:** `Receipt_Print` (texture `T_Receipt_Print`: blank shop name, item rows with prices, dashed
  separators, bold total, barcode; a little glossy, like thermal paper), `Receipt_Back` (#e2e1dc).
- **Bounding box:** 106 × 132 × 111 mm · **Faces (with modifiers):** 1664 · **Camera ortho scale:** 0.1877
<!-- /ITEM:receipt -->

<!-- ITEM:paper_coffee_cup -->
### #32 Paper coffee cup (`paper_coffee_cup`, General Waste; ⚠ classification awaiting the developer's review)
- **Size:** 12 oz takeaway cup, 60 mm base, 92 mm rim, 124 mm with the lid.
- **Parts:** `CoffeeCup_Cup` (revolved closed shell: outer wall, rolled rim, inner wall; print on the outer wall),
  `CoffeeCup_Sleeve` (kraft band 30–78 mm following the taper, Solidify 1.2 mm outwards), `CoffeeCup_Lid` (dark
  dome lid with a raised drinking ring, Solidify 0.7 mm), `CoffeeCup_SipHole` (rounded dark slot).
- **Materials:** `CoffeeCup_Print` (texture `T_CoffeeCup_Print`: white with terracotta lines and a ring of coffee
  beans), `CoffeeCup_Inside`, `CoffeeCup_Sleeve` (texture `T_CoffeeCup_Sleeve`: kraft with vertical ribs),
  `CoffeeCup_SleeveInside`, `CoffeeCup_Lid` (#2c2b2e), `CoffeeCup_Hole`.
- **Note:** no green circle or anything close to a well-known coffee brand.
- **Bounding box:** 96 × 96 × 124 mm · **Faces (with modifiers):** 1946 · **Camera ortho scale:** 0.2
<!-- /ITEM:paper_coffee_cup -->

<!-- ITEM:broken_mirror -->
### (Removed 2026-10-24, replaced by `dirty_food_container`) #33 Broken mirror (`broken_mirror`, General Waste)
- **Size:** 200 × 150 × 4 mm bare mirror pane; 204 × 180 × 138 mm as posed.
- **Pose:** propped up (leaning back 62° from its bottom edge), shattered from an impact point into nine wedge
  shards, each tilted slightly and slid outward (seed 33); one shard has fallen flat on the ground in front,
  leaving a gap.
- **Parts:** `Mirror_Shard1–9` (extruded wedge outlines, 98.5 % size for crack gaps; mirror face, dark backing,
  green glass edges).
- **Materials:** `Mirror_Surface` (texture `T_Mirror_Surface`: blue-grey gradient with diagonal white glints;
  matte on purpose, because a glossy mirror reflected the key light and rendered pure white), `Mirror_Backing`
  (#3d4248), `Mirror_GlassEdge` (#7fb8a4).
- **Look-alike pair in Level 3:** glass bottle vs broken mirror (game design, D20).
- **Bounding box:** 204 × 180 × 138 mm · **Faces (with modifiers):** 49 · **Camera ortho scale:** 0.2717
<!-- /ITEM:broken_mirror -->

<!-- ITEM:broken_ceramic_plate -->
### (Removed 2026-10-24, replaced by `disposable_diaper`) #34 Broken ceramic plate (`broken_ceramic_plate`, General Waste)
- **Size:** 250 mm dinner plate, 23 mm tall; pieces spread over about 313 × 289 mm.
- **Look:** white glaze with a blue rim band and a thin blue ring; broken into four pieces that have spread apart
  (one tilted up), plus five small chips.
- **Parts:** `Plate_Piece1–4` (revolved plate profile with foot ring, well and rim, 72 segments, cut with two
  `bisect_plane` cuts through an off-centre point at 8°, 100°, 178° and 268°; holes filled as unglazed break faces;
  pushed 16–28 mm outward), `Plate_Chip1–5`.
- **Materials:** `Plate_Glaze` (#e0ddd4, coat 0.4), `Plate_BlueRim` (#2350a0), `Plate_Break` (#d9d0c0, matte).
- **Bounding box:** 313 × 289 × 29 mm · **Faces (with modifiers):** 1221 · **Camera ortho scale:** 0.4402
<!-- /ITEM:broken_ceramic_plate -->

<!-- ITEM:styrofoam_box -->
### #35 Styrofoam food box (`styrofoam_box`, General Waste; ⚠ classification awaiting the developer's review)
- **Size:** clamshell 185 × 135 mm, 32 mm tray + 32 mm lid; 185 × 236 × 155 mm with the lid open.
- **Look:** white expanded polystyrene, lid opened back on its hinge (−118°), empty.
- **Parts:** `Styrofoam_Tray` (lofted rounded rectangles with a flange, Solidify 2.5 mm), `Styrofoam_Lid` (the
  same shape mirrored, built with the hinge at its origin, Solidify 2.5 mm), `Styrofoam_Tab` (front latch tab).
- **Materials:** `Styrofoam_EPS` (texture `T_Styrofoam_Beads`: light grey with 2,200 faint bead rings, seed 35,
  rough 0.95).
- **Look-alike pair in Level 3:** plastic food container vs styrofoam box (D20).
- **Bounding box:** 185 × 236 × 155 mm · **Faces (with modifiers):** 422 · **Camera ortho scale:** 0.3119
<!-- /ITEM:styrofoam_box -->

<!-- ITEM:chip_packet -->
### (Removed 2026-10-24, replaced by `plastic_cutlery`) #36 Chip packet (`chip_packet`, General Waste)
- **Size:** 160 × 230 mm pillow bag, puffed about 22 mm each side; 179 × 171 × 179 mm as posed.
- **Pose:** leans back 50° from its bottom seal, turned −8°.
- **Parts:** `ChipPacket_Front` and `ChipPacket_Back`: two 24 × 40 grids meeting at the edges; the body puffs out
  (`sin^0.55` across, `sin^0.45` along, a little noise crinkle) and pulls the sides in; 20 mm crimped seals at both
  ends with ridges and zigzag cut edges.
- **Materials:** `ChipPacket_Front` (texture `T_ChipPacket_Front`: orange-yellow gradient, red striped seals, a
  blank red banner, a heap of potato chips, a green badge, white bars; slight metallised sheen), `ChipPacket_Back`
  (#e8701a).
- **Note:** the first, shinier film glared over the chips, so the sheen was reduced.
- **Bounding box:** 179 × 171 × 179 mm · **Faces (with modifiers):** 1920 · **Camera ortho scale:** 0.3076
<!-- /ITEM:chip_packet -->

<!-- ITEM:plastic_milk_bottle -->
### #9 Plastic milk bottle (`plastic_milk_bottle`, Plastic & Metal; replaces `milk_carton`, D42)
- **Size:** about 2 L HDPE milk jug, 110 × 110 mm body, 242 mm to the top of the cap.
- **Look:** white jug with a loop handle on the shoulder, blue ribbed cap, a front label with a milk drop and grey
  text bars, blue wave at the bottom. Turned 25° so the handle shows on the right.
- **Parts:** `MilkBottle_Body` (lofted rounded squares into a round neck, `swap_helpers.loft`, Subdivision 1,
  Solidify 1.2 mm), `MilkBottle_Handle` (tube along a Bézier arc, flattened to 62 %), `MilkBottle_Cap` (revolved,
  ribbed), `MilkBottle_Label` (band 40–135 mm, cylindrical UVs).
- **Materials:** `MilkBottle_HDPE` (#d6d9d3, rough 0.42), `MilkBottle_Cap` (#1f5fa8), `MilkBottle_Label`
  (texture `T_MilkBottle_Label`).
- **Source for the bin:** Teh (2020), HDPE "white milk bottles" are recyclable.
- **Bounding box:** 151 × 148 × 242 mm · **Faces (with modifiers):** 3362 · **Camera ortho scale:** 0.3185
<!-- /ITEM:plastic_milk_bottle -->

<!-- ITEM:fruit_tray -->
### #23 Clear plastic fruit tray (`fruit_tray`, Plastic & Metal; replaces `aerosol_can`, D42)
- **Size:** fruit punnet, 168 × 108 mm at the rim (180 × 120 mm flange), 60 mm deep.
- **Look:** clear PET tray, empty and clean, vertical ribs on the walls, floor ridges, a small fruit sticker on
  the front (no brand). Turned 8°.
- **Parts:** `FruitTray_Body` (lofted rounded rectangles with a flat flange, open top, Solidify 0.9 mm),
  `FruitTray_Rib_*` (14 thin bevelled bars tilted with the walls), `FruitTray_Ridge_*` (5 floor ridges),
  `FruitTray_Sticker` (44 × 28 mm decal).
- **Materials:** `FruitTray_PET` (see-through, #eaf2f2, alpha 0.12 → 0.70), `FruitTray_Rib`, `FruitTray_Sticker`
  (texture `T_FruitTray_Sticker`).
- **Unity note:** see-through only in Blender (same as the other clear items).
- **Source for the bin:** Teh (2020), PET "food trays" are recyclable.
- **Bounding box:** 196 × 145 × 60 mm · **Faces (with modifiers):** 1396 · **Camera ortho scale:** 0.2514
<!-- /ITEM:fruit_tray -->

<!-- ITEM:used_paper_towel -->
### #31 Used paper towel (`used_paper_towel`, General Waste; replaces `receipt`, D42)
- **Size:** one kitchen-roll sheet, 230 × 210 mm, leaning back about 55° from its bottom edge with a soft curl
  (like the office paper), so it reads in the fixed camera view.
- **Look:** crinkled sheet with a quilted dot emboss, a perforated top edge and an oily curry-brown stain with
  splashes. Turned −8°.
- **Parts:** `PaperTowel_Sheet` (80 × 76 grid: ridged noise crinkles, broad waves and one diagonal crease, pinched
  in at the middle; Solidify 0.5 mm, Even Thickness off).
- **Materials:** `PaperTowel_Print` (texture `T_PaperTowel_Print`: #bdbeb9 base, darker than real white so it
  doesn't clip; rough 0.95).
- **Look-alike in Level 3:** paper bag and magazine (Paper) vs used paper towel (General Waste).
- **Source for the bin:** Teh (2020), paper towels are residual waste; Luo et al. (2019), people wrongly put
  paper towels in the paper bin.
- **Bounding box:** 240 × 118 × 194 mm · **Faces (with modifiers):** 12472 · **Camera ortho scale:** 0.3121
<!-- /ITEM:used_paper_towel -->

<!-- ITEM:dirty_food_container -->
### #33 Dirty food container (`dirty_food_container`, General Waste; replaces `broken_mirror`, D42)
- **Size:** the same tub and lid as #22 (177 × 127 × 68 mm tub), so the two read as a look-alike pair.
- **Look:** the clear tub with leftover curry, potato and chicken chunks, a clump of rice and loose grains, and
  curry smears on the walls; the orange lid swung open at the back. The plastic is tinted slightly cloudy.
- **Parts:** `DirtyContainer_Body` and `DirtyContainer_Lid` (copies of the #22 meshes, Solidify as #22),
  `DirtyContainer_Curry` (flattened sphere with noise, 136 × 88 mm), `DirtyContainer_Chunks` (7 bevelled cubes),
  `DirtyContainer_Rice` (squashed noisy icosphere), `DirtyContainer_Grains` (40 grains, seed 33),
  `DirtyContainer_Smears` (4 thin blobs on the inner walls).
- **Materials:** `DirtyContainer_PP` (see-through, #efe6d6), `DirtyContainer_Curry` (#7e300b, glossy),
  `DirtyContainer_Potato` (#d8a23a), `DirtyContainer_Rice` (#c9c2af), `DirtyContainer_Smear` (#9a4314),
  `Container_Lid` (shared with #22).
- **Look-alike in Level 3:** plastic food container, rinsed (#22, Plastic & Metal) vs dirty food container
  (General Waste) vs styrofoam box (#35).
- **Source for the bin:** Razali et al. (2019), dirty or contaminated waste is residual waste.
- **Bounding box:** 199 × 188 × 161 mm · **Faces (with modifiers):** 3454 · **Camera ortho scale:** 0.3012
<!-- /ITEM:dirty_food_container -->

<!-- ITEM:disposable_diaper -->
### #34 Disposable diaper (`disposable_diaper`, General Waste; replaces `broken_ceramic_plate`, D42)
- **Size:** fastened baby diaper, about 154 × 104 mm at the waist, 112 mm tall.
- **Look:** the "worn" brief shape everyone recognises (waist opening, leg openings, blue side tapes), light blue
  waistband, yellow stars and blue dots; shown clean. Turned −12°. Two earlier tries (a rolled bundle, an open flat
  diaper) didn't read as a diaper in the camera view.
- **Parts:** `Diaper_Body` (lofted rounded rectangles from a narrow crotch to the waist, open top, side faces
  removed below the tapes for the leg openings, light noise; Solidify 6 mm inwards, Subdivision 2),
  `Diaper_Tape_L/R` (bevelled tabs).
- **Materials:** `Diaper_Print` (texture `T_Diaper_Print`, planar on the front: #b9bdbf base, waistband #9cbdd3,
  stars #e9bd4f), `Diaper_Tape` (#3d8fd1).
- **Source for the bin:** Razali et al. (2019), disposable diapers are residual waste.
- **Bounding box:** 173 × 135 × 110 mm · **Faces (with modifiers):** 9644 · **Camera ortho scale:** 0.2331
<!-- /ITEM:disposable_diaper -->

<!-- ITEM:plastic_cutlery -->
### #36 Disposable plastic spoon and fork (`plastic_cutlery`, General Waste; replaces `chip_packet`, D42)
- **Size:** spoon about 150 mm, fork 177 mm, laid crossed and tilted 22° towards the camera.
- **Look:** plain white polystyrene takeaway cutlery, no print.
- **Parts:** `Spoon_Handle` (flat tapered tube with a slight upward bend), `Spoon_Bowl` (half sphere, Solidify
  1.2 mm); `Fork_Body` (rebuilt 2026-10-24 after the developer's review: one outline with a rounded handle end, a
  narrow neck, a head widening to 25 mm and four tapered tines 4.7 mm wide with rounded tips and rounded gap roots,
  filled with `triangle_fill`, bent so the head rises towards the tips and the handle end lifts; Solidify 1.9 mm,
  Bevel 0.6 mm). Grouped under the empties `Spoon` and `Fork`.
- **Materials:** `Cutlery_PS` (#bcbfbb, rough 0.32, coat 0.3; darker than real white so it doesn't clip).
- **Look-alike in Level 3:** looks like the recyclable plastics but goes to General Waste.
- **Source for the bin:** Teh (2020), polystyrene disposable cutlery is not generally recycled.
- **Bounding box:** 125 × 170 × 72 mm · **Faces (with modifiers):** 1480 · **Camera ortho scale:** 0.1798
<!-- /ITEM:plastic_cutlery -->

<!-- ITEM-DETAILS:END -->

## 8. Bins (`recreo_bins_v2.blend`) ✅ labels fixed 2026-10-23

Four wheelie bins (made in an earlier session) with lids, wheels, handles and a label panel, about
0.62 × 0.72 × 0.94 m each, matte materials. **`recreo_bins_v2.blend` is the current version**; `recreo_bins.blend`
is the untouched original (labels CANS / PAPER / PLASTIC / GENERAL with "PLEASE RECYCLE" under each).

v2 changes (developer's request, 2026-10-23):
- Titles now use the game's English bin names: **PAPER**, **PLASTIC & METAL**, **GLASS**, **GENERAL WASTE** (the
  two long names on two lines). Text size 0.076, centred on the panel.
- "PLEASE RECYCLE" text deleted from all four bins.
- Text outline offset set to 0 (it was 2.5 mm for bold letters; at the smaller size it filled in the R and M, so
  "PAPER" read "PAPEP").
- Objects, meshes, curves and materials renamed to match: `CANS_*` → `PLASTIC_METAL_*`, `PLASTIC_*` → `GLASS_*`
  (e.g. `Bin_PLASTIC_METAL`, `Bin_GLASS`, `Bin_GLASS_Body`). `PAPER_*` and `GENERAL_*` unchanged.
- Body colours were not changed.

| Bin (v2) | Body colour | Label panel | Matches the game? |
|---|---|---|---|
| `Bin_PAPER` | Blue | Light blue | ✅ Paper (Kertas), blue |
| `Bin_PLASTIC_METAL` | Orange | Pale yellow | ✅ Plastic & Metal (Plastik & Logam), orange |
| `Bin_GLASS` | Brown / tan | Green | ✅ Glass (Kaca), brown (this one is a light tan) |
| `Bin_GENERAL` | Grey | Blue-grey | ✅ General Waste (Sisa Am); the game asks for neutral dark grey, this is lighter |

Still open (not asked yet): the labels are English only, while the game defaults to Malay and switches language;
white text on the pale yellow and light-blue panels is low contrast; `Bin_GENERAL.fbx` was exported from the
original file and still has the old label. The faces that looked missing in an earlier linked preview are fine in
the file itself (checked 2026-10-23).

### Bins v2 (`recreo_bins_v2.blend`, checked and exported 2026-10-24)

The developer made `recreo_bins_v2.blend` with the four game bins. Checked against the game (§4): names, colours and
label text are all right.

| Root | Body colour | Label panel | Text |
|---|---|---|---|
| `Bin_PAPER` | Blue | Light blue | PAPER |
| `Bin_PLASTIC_METAL` | Orange | Yellow | PLASTIC & METAL (two lines) |
| `Bin_GLASS` | Brown | Green | GLASS |
| `Bin_GENERAL` | Grey | Blue-grey | GENERAL WASTE (two lines) |

Each bin: 18 mesh parts + a `LidHinge` empty (the lid pivots on it, so Unity can open it) + the title. In Blender
the lid is driven by a custom property `lid_open` (0 to 1) on the bin root: the hinge's X rotation = −110° × lid_open
(driver `-var*1.92`). The driver doesn't go into the FBX; in Unity, open a lid by rotating `LidHinge` on X (0° closed,
about −110° open). The Paper bin had `lid_open` = 1; set to 0 on 2026-10-24 (developer's request), re-exported, and
`recreo_bins_v2.blend` saved, so all four FBX files now have the lid closed.

Exported to `FBX/Bins_v2/Bin_<NAME>.fbx` (one per bin, root at the origin). FBX can't carry text objects, so each
title was converted to a temporary mesh (`<NAME>_Title_Mesh`, child of the label) just for the export; the .blend
is unchanged. **`bake_space_transform` is off for the bins**: with it on, everything parented below a child (the lid
under `LidHinge`, the title under the label) came out in the wrong place. Unity may show the root rotated −90° on X,
which is normal for Blender FBX. Re-imported all four to check: lids and titles in place.

Not changed (developer to decide): the white titles are hard to read on the light labels (PAPER, PLASTIC & METAL);
the old `Bin_GENERAL.fbx` in the main folder and `recreo_bins.blend` are from the first session and out of date.

### Bins v3 (`recreo_bins_v3.blend`, built and exported 2026-11-10)

The developer asked (8 Nov) to "update the bin in blender for all bin asset that needed, and make sure there is nothing
wrong with it", and chose (10 Nov) the full set: logos, polish, and a dirty and a full version of each bin, with the
logo as an image on the label. Claude added the parts through the Blender MCP in a copy of v2; `recreo_bins_v2.blend`
is untouched. The developer checks the result. Brief: `BlenderSource/PROMPT_bins_v3_logos_dirty_full.md`.

**Kept from v2:** every object name and `<NAME>_` prefix, the hierarchy, `<NAME>_LidHinge` and its place, the `lid_open`
driver, the size, the body and label colours, matte materials.

**Scripts (`Scripts/`):**
- `bin_logos.py`: each logo as a list of flat convex shapes in a unit square (`LOGOS`), the ink colour per bin (`INK`),
  and `draw(name, bg, path)`, which paints the shapes into a 512 × 512 PNG on the label's own colour.
- `build_bins_v3.py`: `build_bin(name)` adds the new parts to one bin; `export_bin(name, variant)` and `export_all()`
  write the FBX. Each Blender MCP call starts with an empty namespace, so run the script and the export in the same
  call.

**New parts on every bin:**

| Objects | What |
|---|---|
| `<NAME>_Logo` | A 0.30 m square just in front of the label's upper part, with UVs, on the material `Bin_<NAME>_Logo`, whose image is `Textures/BinLogo_<NAME>.png`. No words. PAPER: two sheets; PLASTIC_METAL: a bottle and a can; GLASS: a bottle and a jar; GENERAL: a tied rubbish bag. The three recyclable bins also carry the three recycling arrows |
| `<NAME>_V3_*` | Polish: a frame round the label, a hub cap and lugs on each wheel, a hinge bar, a darker lid rim, a band round the body |
| `<NAME>_Dirt_*` | Dirty version: drips from under the lid, grime round the base and wheels, smudges on the label, blotches on the lid, as thin dark matte shapes (not a texture, so they stay readable in the game's pixel style) |
| `<NAME>_Full_*` | Full version: a black liner over the rim, a heap, and rubbish that suits the bin (crumpled paper and a box corner; bottles and cans; glass bottles; tied bags) |

In the .blend the dirt and full objects are hidden in the viewport; the export shows what each version needs.

**Export (`FBX/Bins_v3/`, 12 files):** `Bin_<NAME>.fbx` (clean), `Bin_<NAME>_Dirty.fbx`, `Bin_<NAME>_Full.fbx`.
- `bake_space_transform` off (as v2), `path_mode` STRIP, so the FBX looks for `BinLogo_<NAME>.png` next to itself.
- The title text is not exported (the game hid it and shows its own name tag).
- The full version is exported with `lid_open` = 20 / 110, so its lid rests open about 20°; the game reads the lid's
  rest angle from the model.
- Faces: 2,623 (clean), 2,664 (dirty), 3,181 to 3,527 (full).

**In Unity:** the 12 FBX and the four PNG are in `Assets/_Project/Art/Models/Bins/` (the clean bins kept their file
names); the v2 FBX and the old stills are in `Archive/2026-11-10_bins_v2/`. `CategoryCatalog.asset` has the dirty and
full model of each bin. To change a logo later, overwrite the PNG in Unity's folder; Blender is not needed.

**The menu background** (`Dioramas/Diorama_Menu.blend`) has its own copies of the v3 clean bins, with the same logo
shapes as coloured geometry (that scene uses no image textures; `build_menu_details.py` reads `bin_logos.LOGOS`).

**Checked:** hinge name and lid parenting, root at the origin, size unchanged, the logo readable at the game's bin size
(the first drawings read small: the shapes were scaled up and the square enlarged), the logo's picture and the full
bin's −20° hinge read back in Unity. **Not seen:** the bins in a running level (the developer tests them).

**Logo pictures, version 2 (the same day, Iteration 29).** The developer: "The bin logo should be easy for player to
recognize." The first Plastic & Metal and Glass pictures were both a dark bottle with a white label beside a round
container. Redrawn in `Scripts/bin_logos.py` (the first version of the script and its four PNGs are in
`Archive/2026-11-10_logos_v1/`):

| Bin | Picture |
|---|---|
| PAPER | Two sheets (kept) |
| PLASTIC_METAL | A fat ribbed water bottle with a wide screw cap; a drink can with an oval top, a ring pull and a shine |
| GLASS | A slim long-necked bottle and a jar with a lid, both with white shine streaks (not a drinking glass: those are not collected with bottles and jars) |
| GENERAL | A tied rubbish bag and an apple core; no arrows |

The recycling symbol (`arrows`) is now three thick arrows chasing clockwise round a triangle, a quarter bigger. Only
the PNGs changed (`Textures/BinLogo_<NAME>.png`, copied to Unity's `Art/Models/Bins/`); the FBX were not exported
again. To redraw: change the shapes, then in Blender, with `recreo_bins_v3.blend` open, call
`bin_logos.draw(name, bg, path)` for each bin, where `bg` is the label's colour (the first pixel of the current PNG:
PAPER 0.4235, 0.7686, 0.9647; PLASTIC_METAL 0.9922, 0.9451, 0.349; GLASS 0.349, 0.8078, 0.6275; GENERAL 0.5373,
0.6667, 0.7686), and save the file. Shapes must be convex (the painter fills convex shapes only); cut a hollow with
a shape in the `'bg'` colour, as the apple core's bites are.

**Contact sheet (Iteration 29):** `Renders/Bins_v3/Bin_<NAME>.png`, `_Dirty.png`, `_Full.png` (384 × 480, Workbench,
the title hidden) and `Bins_v3_ContactSheet.png` (columns: the four bins; rows: clean, dirty, full).

## 9. Diamond sword (`D:\Blender Asset\FunProject\diamond_sword.blend`) ✅ 2026-10-23

Practice piece from a reference image (teal-to-green crystal blade), not for Recreo. Root `Diamond_Sword`:
`Blade` (octagonal crystal, inset fuller), `Blade_Collar`, `Guard_Core`, `Guard_Collar_L/R`, `Guard_Arm_L/R`
(brass), `Grip_Ring_Top`, `Grip` (leather), `Grip_Ring_Bottom`, `Pommel_Gem`. Crystal materials use a vertical
colour ramp on generated Z. No camera or lights in that scene.

## 10. Setup notes from the first chat (Unity, Funplay MCP, Claude Code)

- **Unity version:** Unity 6.3 LTS (6000.3.25f1), supported until December 2027. Stay on it until graduation.
  Web and Android modules added 2026-10-22.
- **New project:** Universal 2D template at `D:\Recreo\Recreo`. "Auto Graphics API" notice confirmed (DirectX 11
  kept). A deprecated In App Purchasing package appeared; not needed.
- **Funplay MCP (Unity ↔ Claude Code):** from `https://github.com/FunplayAI/funplay-unity-mcp.git`, port 22704
  (pinned). On Windows the one-click Configure writes the project key with backslashes, which Claude Code doesn't
  read, so the entry was added by hand from the project root:
  `claude mcp add --transport http funplay-recreo http://127.0.0.1:22704/`. Remove with
  `claude mcp remove funplay-recreo` (add `-s local` or `-s user` if not found). Project Skills installed. Tool
  exposure `full`. v0.6.10 installed, v0.7.0 available (updated skills and a screenshot fix, no tool changes);
  roll back by adding `#v0.6.10` to the package URL in `Packages/manifest.json`.
- **Session order:** open Unity, wait for "Running on http://127.0.0.1:22704/", then start Claude Code in
  `D:\Recreo\Recreo`. If it won't connect: `/mcp` → `funplay-recreo` → Reconnect. Leave "Enable MCP Server" ticked.
- **Claude Code:** 2.1.289 for Opus 5.5. Chrome browser tools left off. After a Windows update the `claude` command
  vanished from PATH; fixed by adding `%USERPROFILE%\.local\bin` back to the user PATH and opening a new terminal.

## 11. Next steps

- ✅ The 36 waste items (tracker §6), finished 2026-10-23. See `Recreo_Items_ContactSheet.png`.
- ⬜ Developer reviews the set (item looks). The ⚠ classifications were settled on 2026-10-24 by the content check
  (§12): milk carton, aerosol can and receipt were replaced; paper coffee cup and styrofoam box have a source (Teh, 2020).
- ✅ Six replacement items modelled, rendered and exported (2026-10-24, §12). Contact sheet redrawn with the new set
  (old one in `Renders/_removed_2026-10-24/`). `all36items.blend` saved.
- ⬜ In Unity: import the sprites (`Renders/`) into `WasteItemData.icon`, or the FBX files for any real-3D moment.
  See-through items (water bottle, the glass items, food container) need a transparent URP material if the FBX is used.
- ⬜ Developer decides whether the 3D renders replace the planned AI images (log it in `DEVELOPMENT_LOG.md`).
- ✅ Bins: labels changed to Paper, Plastic & Metal, Glass, General Waste in `recreo_bins_v2.blend` (2026-10-23).
- ⬜ Bins: Malay labels or a bilingual/icon version? Darker grey for General Waste? Re-export the FBX from v2?
- ⬜ Crushed-can frames for the correct-drop reward.
- 🔍 Bins v3 (logos, polish, dirty, full) built 2026-11-10 (§8, *Bins v3*): the developer reviews them in the game.

## 12. Item swap after the supervisor's content check (2026-10-24, D42)

The supervisor asked for a source for every item's bin. Six items either went against a source or had none, so
they were replaced by items a source names (decision D42 in `DEVELOPMENT_LOG.md`, written by the Unity update
`GAME_UPDATE_2026-10-24.md`). Same level and slot as before; tricky items stay 0 / 3 / 7.

| # | Removed | New | Bin | Tricky | Source |
|---|---|---|---|---|---|
| 9 | `milk_carton` | `plastic_milk_bottle` | Plastic & Metal (was Paper) | ★ | Teh (2020): HDPE white milk bottles |
| 23 | `aerosol_can` | `fruit_tray` | Plastic & Metal | ★ | Teh (2020): PET food trays |
| 31 | `receipt` | `used_paper_towel` | General Waste | ★ | Teh (2020); Luo et al. (2019) |
| 33 | `broken_mirror` | `dirty_food_container` | General Waste | ★ | Razali et al. (2019): dirty or contaminated waste |
| 34 | `broken_ceramic_plate` | `disposable_diaper` | General Waste | — | Razali et al. (2019): disposable diapers |
| 36 | `chip_packet` | `plastic_cutlery` | General Waste | ★ | Teh (2020): polystyrene disposable cutlery |

What was moved (nothing deleted):
- The six old item collections are in `Removed_2026_10_24` (excluded from the view layer, not rendered).
- Their renders and FBX files are in `Renders/_removed_2026-10-24/` and `FBX/_removed_2026-10-24/`. Textures stay.
- The old detail blocks below are kept and marked "Removed".
- `Scripts/recreo_kit.py` ITEMS list updated (backup: `Scripts/recreo_kit_backup_2026-10-24.py`). This log's backup:
  `BLENDER_ASSET_LOG.md.backup_2026-10-24`.

---

## Session log

### 2026-10-23, Session 1
- Deleted the default scene objects and built the diamond sword (FunProject).
- Agreed the 3D-in-2D approach and the ideas list (§4).
- Read `DEVELOPMENT_LOG.md` (v1.3, Iteration 12 in progress) for the item list and art direction.
- Built the drink can in the new scene `Recreo_Items` with the render rig; label texture, sprite, FBX, saved as
  `recreo_items.blend`.
- Found the bin naming and colour mismatch (§8).
- Wrote the first version of this file (at `D:\Blender Asset\`).

### 2026-10-23, Session 2: all 36 items
- Developer asked for all 36 items, the log updated after every asset, and the log kept in this folder. Moved the
  log here, added the tracker and `Scripts/recreo_kit.py`.
- 2026-10-23 14:05: ✅ #4 Drink can. Generic green can with a pull tab; re-rendered with the shared kit
- 2026-10-23 14:08: ✅ #1 Office paper. Fanned A4 stack leaning back, printed top sheet
- 2026-10-23 14:08: ✅ #4 Drink can. Re-rendered with the lower standard lighting
- 2026-10-23 14:09: ✅ #2 Envelope. Brown kraft envelope, back with V flap
- 2026-10-23 14:10: ✅ #3 Newspaper. Folded newspaper, generic front page
- 2026-10-23 14:11: ✅ #5 Plastic water bottle. Clear PET bottle, blue label and ribbed cap
- 2026-10-23 14:13: ✅ #6 Yoghurt cup. Strawberry-style cup, foil peeled back
- 2026-10-23 14:14: ✅ #7 Cereal box. Generic orange cereal box with a bowl graphic
- 2026-10-23 14:16: ✅ #8 Egg tray. 30-egg grey pulp tray, tilted back
- 2026-10-23 14:16: ✅ #9 Milk carton. 1 L gable-top, white and blue, screw cap
- 2026-10-23 14:17: ✅ #10 Cardboard box. Open kraft box with flaps and a shipping label
- 2026-10-23 14:18: ✅ #11 Sardine tin. Tall red sardine can with ring pull
- 2026-10-23 14:20: ✅ #12 Biscuit tin. Blue and gold square tin with lid
- 2026-10-23 14:21: ✅ #13 Detergent bottle. Teal jug with handle, shirt-and-bubbles label
- 2026-10-23 14:22: ✅ #14 Aluminium food tray (clean). Clean foil takeaway tray, crinkled walls
- 2026-10-23 14:23: ✅ #15 Jam jar. Glass jar, gingham cloth lid, cherry label
- 2026-10-23 14:23: ✅ #16 Soy sauce bottle. Dark glass kicap bottle, red cap, yellow label
- 2026-10-23 14:24: ✅ #17 Coffee jar (glass). Glass jar, dark lid, brown coffee label
- 2026-10-23 14:25: ✅ #18 Vinegar bottle. Clear condiment bottle, flip cap, pale vinegar
- 2026-10-23 14:27: ✅ #19 Magazine. Glossy coral cover, leaf and sun, page edges
- 2026-10-23 14:27: ✅ #7 Cereal box. Side barcode fixed (stripes were full height)
- 2026-10-23 14:27: ✅ #9 Milk carton. Side barcode fixed (stripes were full height)
- 2026-10-23 14:28: ✅ #20 Paper bag. Kraft shopping bag with rope handles
- 2026-10-23 14:29: ✅ #21 Toilet roll tube. Cardboard tube with spiral seam, on its side
- 2026-10-23 14:29: ✅ #22 Plastic food container (rinsed). Clear tub, orange lid propped open
- 2026-10-23 14:30: ✅ #23 Empty aerosol can. Lavender air-freshener can, spray button showing
- 2026-10-23 14:31: ✅ #24 Shampoo bottle. Pink oval bottle, white flip-top
- 2026-10-23 14:31: ✅ #25 Glass bottle. Empty clear soda-style bottle, green tint
- 2026-10-23 14:32: ✅ #26 Glass juice bottle. Wide-mouth glass bottle, orange cap and label
- 2026-10-23 14:33: ✅ #27 Banana peel. Four-flap peel with brown tips and spots
- 2026-10-23 14:34: ✅ #28 Leftover rice. Rice mound on a banana leaf
- 2026-10-23 14:36: ✅ #29 Used tissue. Crumpled tissue ball with two loose flaps
- 2026-10-23 14:38: ✅ #30 Greasy pizza box. Open box, greasy lid and floor, leftover crust
- 2026-10-23 14:39: ✅ #31 Receipt. Curling thermal receipt, zigzag torn top
- 2026-10-23 14:40: ✅ #32 Paper coffee cup. Takeaway cup, kraft sleeve, dark lid
- 2026-10-23 14:41: ✅ #33 Broken mirror. Shattered propped mirror, one shard fallen
- 2026-10-23 14:43: ✅ #34 Broken ceramic plate. White plate with blue rim in four pieces
- 2026-10-23 14:44: ✅ #35 Styrofoam food box. White foam clamshell, lid open
- 2026-10-23 14:45: ✅ #36 Chip packet. Puffy orange snack bag with crimped seals
- 2026-10-23 14:46: ✅ #15 Jam jar. Label back tinted jam-red (pale back glared through the glass)
- 2026-10-23 14:46: ✅ #17 Coffee jar (glass). Label back tinted dark brown (pale back glared through the glass)
- 2026-10-23 14:48: all 36 items done. Reviewed them together on a contact sheet; fixed the jam jar and coffee jar label backs.
  The working scene `Recreo_Items` was appended into the untitled .blend open in Blender at the time (that file was
  not saved); the saved copy is `recreo_items.blend`.
- 2026-10-23 15:01: the developer saved the whole session as `all36items.blend` in this folder; it is now the main working file
  (§1, §3).
- 2026-10-23 21:17: bins v2: game labels (PAPER / PLASTIC & METAL / GLASS / GENERAL WASTE), "PLEASE RECYCLE" removed, text
  offset fixed, CANS/PLASTIC objects renamed; saved as `recreo_bins_v2.blend` (original kept).

### 2026-10-24 21:09, Session 3: six replacement items (D42)
- Swapped six items after the supervisor's content check (§12). Old ones moved, not deleted.
- 2026-10-24 21:11: ✅ #9 Plastic milk bottle. White HDPE jug, blue cap, drop label
- 2026-10-24 21:11: ✅ #23 Clear plastic fruit tray. Clear PET punnet with ribs and a fruit sticker
- 2026-10-24 21:13: ✅ #31 Used paper towel. Stained, crinkled kitchen-roll sheet
- 2026-10-24 21:14: ✅ #33 Dirty food container. The #22 tub with leftover curry and rice, lid open
- 2026-10-24 21:16: ✅ #34 Disposable diaper. Fastened diaper, stars print, blue tapes
- 2026-10-24 21:16: ✅ #36 Disposable plastic spoon and fork. White PS spoon and fork, crossed
- 2026-10-24 21:24: ✅ #36 Disposable plastic spoon and fork. White PS spoon and fork, crossed (fork rebuilt after review)
- 2026-10-24 21:31: checked `recreo_bins_v2.blend` (labels right) and exported the four bins to `FBX/Bins_v2/`.
- 2026-12-23: D125, `disposable_diaper`, `used_tissue`, `toilet_roll_tube` and `drink_can` remodelled to look used by `Scripts/build_used_items.py` (Blender 5.2.5, background) and `Scripts/paint_used_items.py`; saved in `used_items.blend`. Their blocks above describe the October models.
- 2026-12-23: D125 part 2, 29 more items reshaped by `Scripts/use_items.py`, textures by `Scripts/paint_used_items.py` and `Scripts/paint_labels.py`; saved in `used_items_2.blend`. `banana_peel`, `plastic_cutlery` and `plastic_food_container` keep their October models. Eight items have new names in the game (the tables above keep the October names; the file names stay): Aluminium food tray → Clean foil tray; Coffee jar (glass) → Coffee jar; Toilet roll tube → Empty toilet roll; Plastic food container → Clean food container; Clear plastic fruit tray → Fruit tray; Glass juice bottle → Juice bottle; Disposable diaper → Used diaper; Disposable plastic spoon and fork → Plastic spoon and fork.
- 2026-12-23: the items of D125 are in the v0.9.2 builds (Windows and Android). No model changed.
- 2026-12-23: no waste item changed for v0.9.3. The town did (D126): `BlenderSource/Dioramas/menu_aircons.py` (three air conditioners, 811 triangles each), `menu_clutter.py` (19 more pieces of litter), `BlenderSource/Town/build_town_walk.py` (the gate, flowers, leaves) and `BlenderSource/Characters/build_player.py` (three sitting clips), all in Blender 5.2.5, background.
<!-- SESSION-LOG:END -->
