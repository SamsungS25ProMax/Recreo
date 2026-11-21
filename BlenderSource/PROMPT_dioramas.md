# Recreo dioramas: brief (D66, 8 Nov 2026)

Four 3D backgrounds, built by Claude in Blender through the Blender MCP and reviewed by the developer. Each is a small
miniature scene ("diorama") seen from one fixed camera, shown behind the game's UI in Unity with a toon shader, bloom,
haze, wind sway and a tilt-shift blur (`GAME_SYSTEMS.md`, the diorama section).

| File (`BlenderSource/Dioramas/`) | Used for | Scene |
|---|---|---|
| `Diorama_Menu.blend` | Main menu | A recycling corner in a Malaysian town: a row of two-storey shophouses with a five-foot way across a quiet street, trees, a street lamp, a bicycle, plants; the near pavement is where the menu's four bins stand (two left, two right) |
| `Diorama_Campus.blend` | Level 1 | A generic university campus (no real university): a faculty building, a covered walkway, lawn, trees, benches, scooters, a bicycle rack, and the flags of Melaka, Malaysia and Sabah |
| `Diorama_Kitchen.blend` | Level 2 | A Malaysian home kitchen seen from inside (6 m wide, real size, since 8 Nov 2026 v2): counter with stove and hood, sink under a grilled nako window, rice cooker, shelves, fridge, a back door with a grille gate, a small dining table with a tudung saji; a garden outside |
| `Diorama_GotongRoyong.blend` | Level 3 | A neighbourhood clean-up: a taman street or park, bags, tools, a canopy (khemah), trees |

## Rules for every scene

- **Camera:** one camera named `DioramaCamera`, 16:9, fixed. Its framing is copied to Unity.
- **Layout on screen:** the bottom quarter is ground (the UI bins stand there). The middle stays calm: items (levels)
  or the title and buttons (menu) sit over it. Detail goes to the sides and the back.
- **Detail:** not blocky low-poly (the developer, 8 Nov): bevelled edges, smooth shading, rich props. Up to about
  350k triangles per scene (raised from 150k as the developer asked for more detail). **The main menu town: up to
  about 450k** (raised on 14 Nov 2026 at the developer's request, for the v1.8 camera shots, which show more of it).
  **Ask the developer before raising any limit again** (their rule, 14 Nov 2026).
- **Colour:** each object's colour is a **vertex colour** (colour attribute `Col`) from one shared palette, so the scene
  needs only a few materials:
  - `DIO_Solid`: everything that doesn't move;
  - `DIO_Foliage`: leaves and plants, with wind sway in Unity;
  - `DIO_Glow`: lamps and lit windows, which glow with bloom;
  - later: `DIO_Sky` (unlit), `DIO_Grass` (blades, no ink), `DIO_NoShadow` (walls and ceilings that must not shade a
    room), and since 10 Nov 2026 `DIO_Photo` (a picture panel with UVs) and `DIO_Leaves` (loose leaves, no ink).
- **Moving parts by name:** `Sway_*` (trees, plants, flags: a gentle sway), `Drift_*` (clouds: a slow drift) and, since
  10 Nov 2026, `Spin_*` (a ceiling fan: turns round the vertical axis; put its origin on the axis).
- **Replaceable pictures:** a `Photo_*` panel (`dio.photo_panel`) just in front of a painted picture; Unity shows it
  only when the developer has dropped an image in the Sandbox, cropped to the panel's shape.
- **Scale:** metres, ground at z = 0.
- **Export:** FBX to `Assets/_Project/Art/Models/Dioramas/Diorama_<Name>.fbx`, with these settings:
  - Mesh, Empty and Camera; FBX Units Scale; forward −Z, up Y; modifiers applied; smoothing Face;
  - colour attributes exported.
- **Unity:** after a new export, open the scene and run Recreo → Tools → Rebuild diorama rigs (open scene).

## Props: look like the real thing, connected, nothing clipping (the developer, 8 Nov 2026)

"When you are making an asset please make sure one by one that it look like what it suppose to look." The first
scooters, bicycles and kitchenware were boxes; they sank into the ground, stood in tree trunks and hung in the air.

- **Model real parts** with the kit (`Dioramas/dio_kit.py`):
  - `lathe` (round things turned from a profile: pots, cups, bottles, gas tanks);
  - `tube` and `rounded` (frames, handles, hoses, rails);
  - `hull(soft=True)` (moulded panels: scooter and car bodies, appliances);
  - `arc_shell` (mudguards); `torus`, `ball`; `cut` (holes: sinks, wheel arches).
- **Ready-made props:**
  - in the kit: `scooter`, `bicycle`, `car`, `plastic_chair`, `bike_hoop`, `flag` (Malaysia, Melaka, Sabah), `banana`;
  - in `Dioramas/kitchen_props.py`: the kitchen's 30-odd items.
- **Build at the origin, then place:**
  - each prop is built at the origin with its base at z = 0, joined with `assemble` (its origin stays on the ground);
  - it is placed with `place_on_ground(builder, name, x, y, rot, footprint=...)`, which looks down for the ground
    under its wheels or feet;
  - never move a joined object by its middle (the first scooters and cars sank 0.3–0.5 m that way).
- **One by one:**
  - build a new prop in a preview row away from the scene;
  - `look` at it close up from two angles;
  - fix it until it reads as what it is, then place it.
- **Before export, run `dio.checks()`** (all six reports):
  - `float_report()`: things touching nothing;
  - `clash_report(names)`: things passing through others; joins meant to happen, like a handle into a door, are fine;
  - `zfight_report()`: coplanar faces;
  - `ground_report()`: anything tagged with `mark_standing` (trees, palms, posts, everything `place_on_ground` puts
    down) whose base is above or below the surface under it;
  - `floor_report()`: floors and slabs (`mark_floor`) buried under their neighbours;
  - `lean_report()`: anything built as leaning (`mark_leaning`) that touches no real support.
- **Triangles:**
  - keep a diorama under about 350k (the main menu town: about 450k since 14 Nov 2026); ask the developer before
    going over a limit;
  - props seen from across a street use `dio.LOD = 'low'` (one subdivision instead of two, lighter wheels);
  - props far from the camera use `'far'` (no subdivision, six-sided tubes);
  - the close-up kitchen uses `'high'`.

## What the developer's screenshots taught (10 Nov 2026, Iteration 28)

The developer circled faults that the first three checks could not see. Rules that follow:

- **Standing things stand on what is under them.** A palm beside a raised deck was given the deck's height and hung
  0.5 m over the lawn. Place trees, posts and poles with `place_on_ground`, or tag them and read `ground_report`.
- **A floor must be the highest thing where it lies.** The walkway's floor was 6 cm under the lawn. Tag floors with
  `mark_floor`.
- **Leaning things lean on something.** Use `yard_props.lean_against` (it finds the support with a ray) or `lay_down`.
- **Build sloped things from their two end points** (the slide from the deck's edge to the mat), never from a centre
  and an angle: the first slide's angle had the wrong sign.
- **Keep trees clear of kerbs** (1 m from the root flare) and give street trees a tree pit.
- **No hard edge where the ground ends.** Use `ground_blend` and let grass thin out with distance; fill the far sides
  with hedges, trees and paths.
- **Handles sit on a door's frame**, clear of its raised panel; pair doors so the handles meet.
- **If a prop can be mistaken for something else, remove or redesign it** (the rice sack read as a gas cylinder).
- **Soft things need their tell-tale parts:** a bag its gathered neck and knot, a leaf pile its single leaves.
- **Bare walls and empty ground read as unfinished:** give buildings gutters, lamps, mats, bins, post boxes, plants.

Added on the same day (Iteration 29, the menu's older parts; `Dioramas/fix_menu_gaps.py`):

- **Objects can share mesh data** (the menu's 22 lanterns did). Editing one mesh then changes all of them. Before
  joining into an object or moving its origin, give it its own copy: `if o.data.users > 1: o.data = o.data.copy()`.
- **Measure the ground before you put the object there.** A ray cast after placing a bin hit the bin's own handle
  and lifted it 1.4 m.
- **Read the result back** (heights, counts) after every scripted change, and run `dio.checks()`: both mistakes
  above were caught that way, before export.
- **Look through the camera before changing a slope or a size.** The menu's canopies are propped open (front edge
  raised). Sloping them down is "more correct", but from the high camera it hides the shop signs and the lanterns.
- **Print reports filtered or counted**, never whole: a full clash list of 250 pairs is costly and unreadable.
- A canopy, an awning or a banner ends **at** the thing it is fixed to (1 cm inside it), not through it.

More props for this are in `Dioramas/yard_props.py` (bags, leaf piles, brooms, rakes, wheelbarrow, banner, playground
equipment, council bin, post box, clothes rack, satellite dish, planter, handrail, bunting, tree pit, recycling sign,
utility pole and wire).

Added on 14 Nov 2026 (Iteration 37, the main menu's town reworked for the v1.8 camera shots; `Dioramas/build_menu_closeups.py`,
props in `Dioramas/menu_props.py`):

- **Ask the developer before going over a triangle limit.** The town's is about 450k (it was about 342k); it ended at
  427,745.
- **Build and check each new prop in a preview row first**, close up, one by one, before placing it in the scene.
- **`dio.assemble` resets the rotation of a prop's first part.** Bake each part's rotation into its mesh before
  assembling (`menu_props._bake`), and turn the whole prop with `assemble`'s `rot` or `lean`.
- **Start ground rays below anything tall** (1.2 m for the town). A ray from 3 m landed on a stack of folding doors and
  stood a pot on top of them. Remove what a script built last time before it measures the ground again.
- **Grow plants and tree crowns away from walls** (`facing` for potted plants, `wall_y` for the far street trees);
  fronds and limbs that reach a wall pass through it.
- **Glass you can't see through looks like a wall.** The display case and the fridge door are frames only, with the
  things inside them visible.
- **Stack in layers of the exact height** (a twine-tied cardboard bundle: 0.103 m); `clash_report` lists resting
  contacts, which are fine.
- **Export triangulated** (`dio_kit.export` does it since this day). Unity dropped about 370 bent, many-cornered faces
  as "self-intersecting" and left holes.
- **Shot cameras** (`DioramaCamera_<Screen>`) are saved in the .blend and exported with the main `DioramaCamera`; Unity's
  rig copies only `DioramaCamera` and keeps the others off.

Added later the same day (Iteration 38, from the developer's screenshots of the boxes and the canopies):

- **An open container must be hollow.** A box with flaps on a solid top reads as a block ("the box doesn't have a
  hole"). Build walls with a thickness, a darker inside, and put something in it.
- **Copy the real object's proportions:** a box's four flaps are each half the box's depth, so they meet in the middle
  when shut.
- **Every part must hang on something real.** The shop signs were held only by the old canopies; replacing a part
  means checking what it was holding up (`float_report` after removing it).
- **Awnings go under the sign and curve down towards the street,** fixed to the building (here the pillars' fronts),
  never across the sign.
