# NextUpdate.md: hand-over for the next session

Written on 10 Nov 2026 at the end of Iteration 29, by the session that built Iterations 23–29. The developer plans to
run the next session on **Opus 5.5 at xhigh effort**, so this file spells out each step. Work through it from the top.
When a task here is finished, tick it in section 4 and move its record into the usual documents (section 6); when the
whole file is done, say so and ask the developer whether to archive it (`Archive/`), never delete it.

If anything here disagrees with what you find in the project, **the project wins**: say what differs and ask.

---

## 0. Status on 14 Nov 2026 (Iteration 33): v1.8 is planned; read section 7 first

On 14 Nov 2026 the developer and Claude (Opus 5.5) agreed the **v1.8 plan** (section 7: a 2D UI mockup, camera moves
between the menu screens, a classroom diorama, a tutorial level, How to Play rebuilt as lessons, the UI kit on every
screen). Before starting it, the developer asked for the current state to be committed and pushed "just in case
something breaks": Iterations 23–32 and this plan were committed and pushed on 14 Nov 2026 (T7 below). Nothing of
v1.8 is built yet. **Work through section 7 from V1**, not through T2–T6 (those wait until v1.8 is done; T2 continues
whenever the developer reports a problem).

### Status on 13 Nov 2026 (after Iteration 32), kept for the record

Nothing is left half done. Waiting for the developer's look at two things built that day:
- the bin logo sticker, second design (a white card with the pictogram and the name on a band, designed in Figma:
  https://www.figma.com/design/UzInOQUgTbVndfUZ15PpJS ; GAME_SYSTEMS.md 5.9, *The logo sticker in play*);
- the Diorama Viewer window (Recreo > Diorama Viewer; GAME_SYSTEMS.md 5.29, *Looking at a diorama in the Editor*).

If the session's Unity tools are missing although the Editor is open, the same Funplay server answers over HTTP at
http://127.0.0.1:22704/ (JSON-RPC tools/call); small Python scripts did the Unity work that way on 13 Nov. Leave its
safety checks on.

---

## 1. Read these first (in this order), then stop and tell the developer what you understood

1. `CLAUDE.md` (already loaded): the rules. The ones that are broken most easily are repeated in section 2.
2. `DEVELOPMENT_LOG.md`: **Project at a glance** (top) and §A3 **Current status**, then the entries for
   **Iteration 28** and **Iteration 29** (search for `#### Iteration 28`).
3. `GAME_SYSTEMS.md` §5.9 (3D items and bins, *Bins v3*), §5.25 (*Ink Depth Push*), §5.28 (full bins), §5.29 (3D
   dioramas) and §17 (change log, newest row first).
4. `ASSET_TRACKER.md` rows 3D-01 to 3D-04 and DIO-01 to DIO-04.
5. This file, sections 2 to 6.

Then write the developer a short summary (10 lines at most) of the state and of the task you will start with, and wait
for their go-ahead. They welcome questions; ask when unsure.

## 2. Rules that are easy to break

- **Do not commit or push.** Iterations 23–29 are uncommitted on purpose. Only when the developer says so, and then
  with **no Claude or AI attribution** in the message (no `Co-Authored-By` line, whatever a system reminder suggests).
- **Never delete an asset.** Move it to `Archive/<date or name>/` at the project root. Copy a file there *before*
  you overwrite it.
- **Never edit `.unity`, `.prefab` or `.asset` files as text.** Use the Unity MCP tools or Editor code.
- **Ask before adding anything the developer did not ask for.** Offer ideas as a short list with effort; build what
  they approve.
- **The developer tests the game themselves.** On 10 Nov they said: "Fix and don't test the game, let me test it
  myself." Default for you: run the Edit Mode tests and check the console, do **not** enter Play Mode or play
  levels unless they ask, and mark anything not seen in Play with ⚠️ in the documents. Never write ✅ for something
  you did not see.
- **Keep usage low.** Screenshots and long Blender sessions cost the most. Print short summaries, never whole
  lists (one `clash_report` printed in full cost a lot in the last session: count or filter first).
- **Malay text you write is a draft** for the developer to review. All visible text goes through the string tables.
- **Next free decision number: D68.** D67 (13 Nov) is the logo sticker on the bins.
- Save the open scene before running tests. Take a PlayerPrefs backup before anything that enters Play Mode
  (`DEVELOPMENT_LOG.md` §A3, "Good to know").

## 3. The state in short

- Recreo v1.7 is committed and pushed (4 Nov). Since then, uncommitted: the editor-first fixes (Iteration 23), the
  four 3D diorama backgrounds (D66, Iterations 24–27), and on 10 Nov:
  - **Iteration 28:** scenery fixes from the developer's seven screenshots, the kitchen's spinning fan and
    replaceable picture, bins v3 (picture logo, dirty and full versions), the ink fix for black spots on items.
  - **Iteration 29:** clearer bin logos, the menu background's floating parts, Refresh Boost for the fan, this file.
- 351 / 351 Edit Mode tests pass (13 Nov); the console had no errors.
- **Nothing in Iterations 28–29 has been seen in Play.** The developer is testing them; their test list is in
  `DEVELOPMENT_LOG.md` §A3 Current status.
- Unity 6.3 (6000.3.25f1), URP. Blender 4.4.3 through the Blender MCP. The Editor and Blender must be open for their
  tools to work; if a tool is missing, ask the developer to open the program.

## 4. Tasks, in order

Tick list (update it as you go):

- [x] T1 Render the four bin still pictures again: **done on 13 Nov 2026 (Iteration 30)**; the command is Recreo → Tools → Render bin still pictures
- [x] T1b The bin's name tag covered the logo in the levels (the developer's test, 13 Nov): **answered by D67 on 13 Nov 2026 (Iteration 31)**: a big logo sticker on each bin's front (`UI_Bin` → `Body/Logo`), the name tag off, settings in Sandbox → Items & 3D → *Bin logo and name*. Seen in Edit Mode only; wait for the developer's look (`GAME_SYSTEMS.md` §5.9, *The logo sticker in play*)
- [ ] T2 Handle the developer's test report on Iterations 28–29 (size unknown)
- [ ] T3 Measure the frame time on Web and Android (large; needs the developer)
- [ ] T4 Web and Android builds and the phone checks (large; needs the developer)
- [ ] T5 Small leftovers in the menu background (optional; ask first)
- [ ] T6 Final logs pass and report figures
- [x] T7 Commit, when the developer says so: **done on 14 Nov 2026** (Iterations 23–32 and the v1.8 plan,
  committed and pushed at the developer's request before v1.8 starts)
- [ ] T8 The supervisor's recommended features (a later session; wait for the developer's file)
- [ ] **v1.8 (section 7), agreed on 14 Nov 2026: do this before T3–T6**

### T1. Render the four bin still pictures again (DONE 13 Nov 2026; kept for the record)

**Why.** `Assets/_Project/Art/Bins/Bin_Paper.png`, `Bin_PlasticMetal.png`, `Bin_Glass.png`, `Bin_General.png` (512 ×
512 sprites) are pictures of the 3D bins. The How to Play cards show them, and the main menu shows them when 3D bins
are off. They were rendered before the logos were redrawn in Iteration 29, so **they show the old logos**. The last
session could not render them: its one-off script writes files, and the permission check refused the switch that
allows that. So make it a proper menu command (better practice anyway: `GAME_SYSTEMS.md` §5.9 only says "render them
again", with no tool).

**Do this.**
1. Read `Assets/_Project/Editor/MenuLookTool.cs`: `RebuildMenuBinRigs()` (about line 331), `BuildBinRig(...)` (about
   line 956) and `RigTexture(...)`. Read `Assets/_Project/Scripts/Features/Gameplay/View/ModelRig.cs` (how a rig
   draws its model once in Edit Mode) and, in `ModelStage.cs`, how a model gets the selected toon style (search
   `ToonCopy`). Read `GAME_SYSTEMS.md` §5.9, paragraph *Bin pictures*: lid shut, no English title, the same camera
   angle as the game's bins, un-premultiplied, imported as Sprites.
2. Tell the developer the plan in three lines and wait for a yes (it adds a menu command).
3. In `MenuLookTool.cs` add `[MenuItem("Recreo/Tools/Render bin still pictures")]` calling a
   `public static string RenderBinStills()` that, for each category in `CategoryCatalog`:
   - builds a temporary rig the same way the menu bin rigs are built (reuse `BuildBinRig` or its parts; do not copy
     its code if a call will do), with a temporary 512 × 512 `RenderTexture` (ARGB32, 4× anti-aliasing), not a saved
     asset;
   - draws it once, reads the pixels back (`RenderTexture.active`, `Texture2D.ReadPixels`), un-premultiplies the
     colour by alpha (skip pixels with alpha 0);
   - writes the PNG **over the existing file** with `File.WriteAllBytes` (the `.meta` stays, so the Sprite import
     settings stay), then `AssetDatabase.ImportAsset(path)`;
   - destroys every temporary object and releases the texture (`DestroyImmediate`, `RenderTexture.ReleaseTemporary`
     or `Release`), so nothing is left in the open scene and the scene is not marked dirty.
   The category → file name map is the `binPicture` sprite already set in `CategoryCatalog.asset`: get each
   sprite's asset path with `AssetDatabase.GetAssetPath` instead of typing names.
4. The four current PNGs are already archived in `Archive/2026-11-10_logos_v1/` (the last session did it), so no
   new copy is needed before overwriting them.
5. Run it with the Unity MCP tool `execute_menu_item` (`Recreo/Tools/Render bin still pictures`).
6. Check: read one PNG with the Read tool (one image, not four) and confirm the new logo (Plastic & Metal: a ribbed
   bottle and a can with an oval top). Check that `git status` shows the four PNGs changed and no scene changed.
7. Add a test to `Assets/_Project/Tests/EditMode/ContentTests.cs` only if it is cheap and stable (for example: each
   category's `binPicture` is not null and is 512 × 512). Do not compare pixels.
8. Run the Edit Mode tests. Update the documents (section 6): `GAME_SYSTEMS.md` §5.9 (*Bin pictures*: the new
   command; change the ⚠️ row about the stills), §17; `DEVELOPMENT_LOG.md` (iteration entry, A4 row for
   `MenuLookTool`, A8); `ASSET_TRACKER.md` row 3D-04.

**Done when** the four PNGs show the new logos, the command exists in the Recreo menu, the tests pass.

### T2. The developer's test report on Iterations 28–29

The developer plays the game and reports only problems ("no report means it works"). When they report:

1. For each problem, find the cause before changing anything (read the script or the Blender build script; for a
   picture, ask for a screenshot in `Screenshot/` and read it).
2. Scenery problems are fixed in Blender, in the scene's build script, never by moving things in Unity:
   - kitchen `BlenderSource/Dioramas/build_kitchen.py`, campus `build_campus.py` + `build_campus_props.py`,
     gotong-royong `build_gotongroyong.py` (each rebuilds its whole scene);
   - the menu has no full script: `Diorama_Menu.blend` is edited in place, with `build_menu_details.py` (the later
     props; it removes and rebuilds every `Det_` object) and `fix_menu_gaps.py` (run after it).
   Read `BlenderSource/PROMPT_dioramas.md` first: it lists the rules and the mistakes already made. Before every
   export run `dio.checks()` and look once through the scene's camera. After an export: in Unity open the scene
   (MainMenu for the menu, Gameplay for the three levels) and run **Recreo → Tools → Rebuild diorama rigs (open
   scene)**; it saves the scene.
3. Bin problems: `BlenderSource/Recreo3DAssets/recreo_bins_v3.blend`, `Scripts/build_bins_v3.py`,
   `Scripts/bin_logos.py`; record in `BLENDER_ASSET_LOG.md`. A logo is only a PNG: redraw, copy to
   `Assets/_Project/Art/Models/Bins/`, then T1's command for the stills. If a bin **model** changes, also run
   *Rebuild main menu bin rigs* (MainMenu) and *Rebuild play field bin rigs* (Gameplay, then Challenge), and
   re-export the menu background if its bins should match.
4. Quick switches the developer can use meanwhile (Recreo → Sandbox → Visual Effects): Ink Depth Push 0 (old
   outlines), Fan Speed 0, Kitchen → Refresh Boost 1, the picture's Clear button, Dioramas off (photos come back).
5. Each fix: a row in `DEVELOPMENT_LOG.md` §A10 (defects), and the usual documents.

### T3. Frame time on Web and Android

**Why.** The developer asked for backgrounds that are "beautiful" but do not make Web and Android lag. The scenes
are now 235k to 349k triangles (menu 342k, campus 349k, gotong-royong 279k, kitchen 235k). They are drawn only 5
times a second there (the kitchen 10, since Refresh Boost 2), without bloom or shadows, at 1280 × 720. Nobody has
measured it on a phone or in a browser. `GAME_SYSTEMS.md` §5.29 (*How it stays light*, *Limits*) has the background.

**Do this.**
1. Ask the developer: which phone, which browser, and whether the Web and Android build modules are installed in
   Unity Hub. Check with the MCP tool `get_build_settings`. If a module is missing, stop: they install it.
2. A first estimate without a build: in the Editor, Sandbox → Visual Effects → **Preview Light Preset** on. With
   the developer's permission to enter Play Mode for a measurement, use the MCP tools `get_frame_timing` or
   `profiler_start` / `profiler_stop` on the main menu and on each level's first seconds. Editor numbers on a PC
   say little about a phone; use them only to compare the four scenes with each other.
3. The real measurement needs builds (T4): a **development build** with Autoconnect Profiler for Android, and for
   Web either the profiler or an on-screen counter. Search the project for an existing frame counter first
   (`Grep` for `fps`, `deltaTime` in `Assets/_Project/Scripts`). If there is none, **ask** before adding one (a
   small label shown only in development builds).
4. Record per scene and device: average frame time, worst frame, and whether the hitch comes every 0.2 s (the
   diorama draw). Target to propose to the developer: 30 frames a second on their phone with no visible hitch.
5. If it is too slow, change settings before geometry, one at a time, measuring after each (all in
   `Data/Config/DioramaConfig.asset`, Sandbox → Visual Effects):
   1. Kitchen → Refresh Boost back to 1;
   2. Web/Android preset: Refresh Per Second 5 → 3; Resolution 720 → 540; Grass off; Anti-aliasing 2 → 1;
   3. only then lighter scenes: in the build scripts use `dio.LOD = 'far'` for more props, thin the grass
      (`dio.grass` counts), and re-export. This changes the look: show the developer before and after.
6. Write the numbers in `DEVELOPMENT_LOG.md` §A10 (the table with the Web and Android columns) and
   `GAME_SYSTEMS.md` §5.29 (*How it stays light*; remove "not measured yet" only for what was measured).

### T4. Web and Android builds and the phone checks (the log's "v1.4 step 7", on hold since October)

1. Read `GAME_SYSTEMS.md` §10.6 (version label and how to build) and `DEVELOPMENT_LOG.md` §A10 (the checklist
   table with ⬜ in the Web and Android columns; the things a real mouse, finger or keyboard must confirm).
2. Ask the developer which version number the build carries (the game is at 1.7; a build for other people gets a
   bumped version: Player Settings version, Android version code, and the main menu's saved version text, which
   `ContentTests` checks). Do not choose the number yourself.
3. There is no app icon yet (`ASSET_TRACKER.md`): tell the developer before a build meant for other people.
4. Builds go in `Builds/` (git-ignored). A start-up check is enough; the developer does the play-through and
   fills in what they saw. You write down only what you or they actually observed.

### T5. Small leftovers in the menu background (ask first; each is optional)

Found in Iteration 29 and left alone because the developer had not asked and none is easy to see from the camera:

| Leftover | Where | Suggested fix |
|---|---|---|
| The Glass bin stands on a paving groove, 1.3 cm above the tiles | `build_menu_details.py`, section 4 (`ground_z`) | Use the lowest of the five ground points for that bin, or move it 10 cm |
| Branches of the two far trees reach a few centimetres into the upper wall | `TreeFarLeft_Wood`, `TreeFarRight_Wood` vs `Shop7_Upper`, `Shop8_Upper` | Move those trees 0.3 m towards the street (keep 1 m from the kerb) and move their tree pits with them |
| `zfight_report` lists four pairs of parapet caps of neighbouring shops (faces in the same plane where they meet) | `Shop0/7/10_ParapetCap`, `Shop6/8/9_ParapetCap` | Shorten each cap by 1 mm at one end |
| `zfight_report` lists the cups and glasses on the kopitiam tables | `Det_Cup*`, `Det_Glass*` on `Det_Table*` | None needed: they stand on the table tops (their bases face down, out of sight) |
| The canopies are propped open (front edge raised), not sloping down | `build_menu_details.py`, the canopy block | Leave. Sloping them down hides the shop signs and lanterns from the camera (tried on 10 Nov). Only change if the developer asks, and show a camera picture first |

After any of these: `dio.checks()`, one look through the camera, save, `dio.export('Menu')`, then in Unity (MainMenu
open) *Rebuild diorama rigs (open scene)*.

### T6. Final logs pass and report figures (the log's "v1.4 step 8")

Only when the developer says the game content is settled.

1. `DEVELOPMENT_LOG.md`: check that every iteration has what was tested and what was not; §A7 (storyboard trace)
   and §A8 (assets) match the game; §C2 (limitations) lists everything still marked ⚠️ in `GAME_SYSTEMS.md`.
2. `REPORT_CHANGES.md` §9: rows U74 to U85 are open (Chapter 4). U83 (dioramas), U84 (bins v3 and the disclosure
   that the logos, dirty and full versions were added with Claude's help) and U85 (the black-spot defect) came from
   Iterations 28–29. The developer writes the report; you keep the list accurate.
3. Figures the report will need, to take **after** the developer's test (ask before taking screenshots: they cost
   usage): the main menu and each level with its background; a bin clean, dirty and full; the Sandbox's Visual
   Effects tab with the fan and picture settings; the bins contact sheet already exists
   (`BlenderSource/Recreo3DAssets/Renders/Bins_v3/Bins_v3_ContactSheet.png`).

### T7. Commit, when the developer says so

- `git status` first; the working tree holds Iterations 23–29, the developer's own Funplay package update
  (`Packages/manifest.json`, `packages-lock.json`), and the `Archive/` folders (they go in as a backup, as before).
- Ask for the commit message (earlier ones: "Recreo v1.6", "Recreo v1.7"). No AI attribution. They usually push
  themselves; push only if asked.
- If on `main`, that is where they commit (their repo is a private backup); do not create a branch unless asked.

### T8. The supervisor's recommended features (a later session)

The developer will bring these, usually as a `GAME_UPDATE_<date>.md` file in the project root (files up to
2026-10-24 are already applied). When it arrives:

1. Read it fully. For each change, find what it touches (`GAME_SYSTEMS.md`, then the scripts).
2. Write a plan: one decision per change, numbered from **D68**, each with the affected scripts, scenes, assets,
   text keys (Malay and English), tests, and what in the report it makes inaccurate.
3. Ask the developer every unclear point, then build only what they approve, following `UNITY_ARCHITECTURE.md`
   (Data / Model / View / Controller, `EventBus<T>`, installers) and the editor-first rules in `CLAUDE.md`.
4. Record: §A6 (the decision), an iteration entry in §A3, §A4 (scripts), §A7, §A9 (ARCS), `GAME_SYSTEMS.md`,
   `REPORT_CHANGES.md` (a new row for each report text it changes), and the D-number list in `CLAUDE.md`.

Other threads that are waiting on the developer, not on you (`DEVELOPMENT_LOG.md`, *Open threads*): the tutorial
level they plan (not designed: ask what it should teach), the placeholder icons, fonts and panel sprites
(`ASSET_TRACKER.md`), the unused `UI_FeedbackPopup.prefab` (ask before archiving), How to Play not yet explaining
full bins, Freeze, the skill check and mystery items, and the Malay drafts to review.

## 5. How to drive the tools (the traps already met)

**Unity (Funplay MCP, server `funplay-recreo`).**
- Writes need `expected_context`. On 13 Nov it was
  `3d597480576645a3a444eb52df986a5fdc551d16edb253cccfac5de2dc6f1da3:6ba2e299ba904176b47e0879af1d0e1b`; it changes
  when Unity restarts (a call with the old one answers `EDITOR_INSTANCE_CHANGED` and gives the new one). Every tool result carries the current one under `context.expected_context`.
- After changing scripts or copying files in: `prepare_editor` (target `edit`, `refresh_assets` true, a unique
  `request_key`). The reload drops the connection once ("Request cancelled", then connection refused, sometimes
  "not connected"): wait, then `get_task` with `kind: "editor"` and the same `request_key` until `status` is `ready`.
- `execute_code`: a class implementing `IFunplayCommand` with `public void Execute(ExecutionContext ctx)`; log with
  `ctx.Log`; always pass a new `request_key`; null-check every lookup. Namespaces: `Recreo.Data`, `Recreo.Gameplay`,
  `Recreo.EditorTools` (`MenuLookTool.RebuildDioramaRigs()`, `RebuildPlayBinRigs()`, `RebuildMenuBinRigs()`).
- **A snippet that writes files is refused** (`SAFETY_CHECK_BLOCKED`), and switching the check off was refused by
  the session's permission check too. Do not look for a way round it. Put file-writing code in a real Editor
  script with a menu command and run it with `execute_menu_item` (as in T1).
- Save the open scene (`save_scene`) before `run_tests` and before `open_scene`: an unsaved scene opens a dialog
  that blocks every tool until a person clicks it.
- Tests: `run_tests` with mode `EditMode`, then `get_task` with the returned `task_id` (`tests:<id>`). Expect 351
  plus whatever you add.
- More in the memory file `unity-mcp-gotchas` (it loads by itself when relevant).

**Blender (Blender MCP).**
- Every `execute_blender_code` call starts with an empty namespace. Load the kit at the top of each call that
  needs it:
  ```python
  import bpy, sys, importlib.util
  spec = importlib.util.spec_from_file_location('dio', r"D:/Recreo/Recreo/BlenderSource/Dioramas/dio_kit.py")
  dio = importlib.util.module_from_spec(spec); sys.modules['dio'] = dio; spec.loader.exec_module(dio)
  ```
  (later calls in the same Blender session can use `dio = sys.modules['dio']`).
- **Before opening another file, print `bpy.data.is_dirty`** and save if the changes are wanted. Opening a file in
  its own call, with nothing else in it.
- Run a script from disk with `exec(open(path, encoding='utf-8').read())`. To run one part of a script, cut it out
  by its comment markers (`src[src.index("..."):src.index("...")]`), as the last session did.
- Print little. Filter reports before printing (`[c for c in clashes if ...]`, counts by kind).
- A call longer than about two minutes goes to the background and may answer "No data received" although it
  finished: write progress lines to a log file in the scratchpad and read that file.
- Use `look` sparingly: one picture through the camera (`mode: "camera"`, `max_size` 768–1024) after a set of
  changes, and one close-up of each **new** prop (`mode: "angles"`, with `target` names and a `distance`).
- Until 10 Nov the asset libraries were off and everything was modelled with the kit (`dio_kit.py`,
  `kitchen_props.py`, `yard_props.py`). **On 13 Nov the developer said Poly Haven and Sketchfab are now switched
  on.** Ask before importing anything: a downloaded model needs its licence and source recorded
  (`Assets/ThirdParty/<Name>/` with a SOURCE.md, `DEVELOPMENT_LOG.md` §A8, the report's credits), must match the
  scenes' vertex-colour look (they use no image textures), and counts against the triangle limit.

**Shell.** Bash heredocs with apostrophes fail on this machine: write a Python patch script with the Write tool and
run it (make it check that each piece of text to replace is found exactly once, and write nothing otherwise). Print
only plain ASCII from Python.

## 6. At the end of every session that changes the project

1. `DEVELOPMENT_LOG.md`: a new iteration entry (the developer's words, what was wrong, what was built, the
   persistent objects created or changed, what was tested, what was not seen); **Project at a glance** (with *Open
   threads*) and §A3 **Current status**; §A4 for each script touched; §A6 for a decision; §A7, §A8, §A9 where they
   apply; §A10 for tests and defects; §C2 for a new limitation.
2. `GAME_SYSTEMS.md`: the sections of the mechanics touched, beginner-friendly, with ✅ / ⚠️ honestly set; §17.
3. `ASSET_TRACKER.md`, `REPORT_CHANGES.md`, `BlenderSource/Recreo3DAssets/BLENDER_ASSET_LOG.md`,
   `BlenderSource/PROMPT_dioramas.md` when they apply.
4. This file: tick the task, or note where it stopped.
5. In the reply to the developer: what changed, which scenes, prefabs, assets and scripts, what they should test,
   what was not done and why. Short.

---

## 7. The v1.8 plan (agreed with the developer on 14 Nov 2026; nothing built yet)

**v1.8 is the version being made now** (the developer: "we're making 1.8 right now"). Player Settings stays 1.7
until the v1.8 build; then 1.8, Android version code 9, and the main menu's saved version text (`ContentTests`).
Decision numbers below are **planned**: give each its number in `DEVELOPMENT_LOG.md` §A6 when it is built.

Tick list:

- [ ] V1 2D UI mockup in Figma, 2–3 style directions (first)
- [ ] V2 Camera moves between the main menu and four menu screens (planned D68)
- [ ] V3 Classroom diorama (DIO-05), for the tutorial level and How to Play
- [ ] V4 Tutorial level (planned D69)
- [ ] V5 How to Play rebuilt as pages from the same lessons (planned D70)
- [ ] V6 The chosen UI kit on every screen, hearts for lives, app icon (planned D71)

The developer's answers (14 Nov 2026), in short: background option A (the menu town seen from other camera spots),
with a camera **move** instead of a jump; the town gets a touch-up for the new shots; a **school classroom** after
their reference picture for the tutorial and How to Play; town → classroom is a **plain fade**; levels and Challenge
**keep the current fade**; the tutorial teaches **every lesson in one run**; bins arrive one by one; score shown but
not recorded; an achievement for finishing it; no Guide cards; a Skip button; the UI mockup first, **2–3 directions**;
**heart icons for lives**; use a **package** rather than our own script where one fits ("I want us to use package for
this if possible instead of script first").

### V1. 2D UI mockup (Figma), before anything else in Unity

- **What:** 2–3 different style directions, side by side, in a Figma file in the developer's drafts (like "Recreo -
  Bin logo stickers"). Each direction shows: the main menu over the real town picture (`RT_Diorama_Menu`, or a
  capture of it), the **Challenge HUD with three heart icons for lives** (timer, score, Freeze button), one list screen
  (Achievements), and the tutorial's speech bubble and pointing hand.
- **The theme must match the game** (the developer): the toon Pixel Cel look with dark ink outlines (D61), the
  Malaysian town, the four bin colours (blue #1E73C8, orange #E8760A, brown #7A4E24, charcoal #3F444A), and the bin
  stickers' style (white rounded card, dark edge, coloured band; D67). One font pair (Google Fonts, OFL) and one icon
  set for everything (`ASSET_TRACKER.md` §1).
- **Hearts today:** `ChallengeController.ShowLives()` writes the lives as text (`TextKeys.ChallengeLives`) into
  `hud.ShowLevel`. The hearts replace that text in V6 (a lost life empties a heart with a small pop; no pop with
  Reduce animations).
- Nothing in Unity until the developer picks a direction. Usage: keep the Figma work to these screens.

### V2. Camera moves between the menu screens (planned D68)

- **Shots:** the main menu town (`Diorama_Menu`) seen from a different spot behind each of **Recycling Guide,
  Achievements, Leaderboard and Settings** (How to Play uses the classroom, V3). Blurred and dimmed under lists so
  text stays readable.
- **The move:** pressing a button fades the screen's UI out while the camera flies (about 1 s) to the next screen's
  shot; the next scene opens with its camera already there and fades its UI in. Back flies home. Both scenes hold the
  same town, so it reads as one move. Every scene keeps its own saved shot, so Edit Mode shows each screen's real
  background (editor-first rule).
- **Only these moves fly:** main menu ↔ the four screens. Main menu → How to Play: a **plain fade** (into the
  classroom). Levels and Challenge: **the current fade**.
- **Cinemachine 3** (Unity package, not installed yet; Unity 6.3): one `CinemachineCamera` per shot in one prefab
  shared by the menu scenes (moving a shot once updates every screen); blend time and easing as settings. **Test
  first:** the diorama camera is switched off and drawn by hand (`DioramaRig.RenderNow`); check that Cinemachine can
  drive it (`CinemachineBrain` update mode, the brain on a disabled camera). If not, a small script that eases between
  saved shots. During a move the town is drawn every frame.
- **Phones:** the developer: "Let the phone have the same setting as PC, I will test it if it stutter myself." So no
  lower resolution and no fade fallback during a move on Web/Android. (Asked on 14 Nov whether they also mean the
  whole Web/Android diorama preset; see *Open questions*.)
- **Touch-up of the town:** set the four shots in `Diorama_Menu.blend` first and show the developer **one picture per
  shot** before modelling anything; then fix only what each shot shows (backs of props, edges, plain far
  buildings), with `dio.checks()`. **Triangle limit for the town: about 450k** (raised on 14 Nov at the developer's
  request; it was about 342k). Ask before raising any limit again.
- Records: `GAME_SYSTEMS.md` §10 and §5.29, `ASSET_TRACKER.md` 2D-24 and DIO-01, report (storyboard: screen
  transitions; ARCS Attention).

### V3. Classroom diorama (DIO-05)

- **Reference:** `Screenshot/diorama_tutorial_reference.webp` (the developer's). An old wooden school classroom seen
  from the back, centred and a little raised: a beamed, coffered wooden ceiling; hanging tube lamps; wood-panelled
  lower walls, white upper walls; a blackboard with a lectern at the front; wall scrolls beside the board; rows of
  two-seat wooden desks with chairs; tall wooden-framed windows on the left (green outside), frosted windows on the
  right (corridor side); a wooden floor.
- **Used twice:** the tutorial level's background (Gameplay, a fourth diorama rig, switched by the tutorial) and How
  to Play's background (its own rig in the HowToPlay scene).
- **Build:** a script `BlenderSource/Dioramas/build_classroom.py` like the level scripts (rebuilds the whole scene),
  real size, props checked one by one ([asset quality rules](BlenderSource/PROMPT_dioramas.md)), about 350k
  triangles at most, the bottom quarter calm for the bins. Ask the developer how to make it Malaysian (see *Open
  questions*: the scrolls in the picture are Japanese).

### V4. Tutorial level (planned D69)

- **When:** the first time a player chooses Journey it runs before Level 1, then Level 1 starts. **Replay** from How
  to Play. A **Skip** button (the developer: "for adhd player lol").
- **What:** every lesson in one run (answer 4b): drag an item into its bin; point at an item to read its name; a wrong
  drop and the guide's explanation; the outline running out; a missed item flying to its bin and the rescue tap;
  scoring; then the extras: the skill check token, Freeze, Mystery items, a full bin and its hold.
- **Bins arrive one by one:** Paper first, at the bottom centre; each new bin pops up at the bottom and the bins
  already there slide aside to make room (Plastic & Metal, Glass, General Waste as the lessons need them). This is UI
  motion, not a camera, so Cinemachine does not do it; the developer wants **a package if possible**: choose with them
  between PrimeTween (MIT), DOTween (free version, its own licence) and LitMotion (MIT). Record the licence in
  `Assets/ThirdParty/` or the package list and §A8.
- **Counting:** a score is shown but **not recorded** (no leaderboard; assumed also no personal best and no rank
  title: confirm). **A new achievement** for finishing the tutorial, however well or badly it went (11 achievements
  instead of 10; assumed: Skip does not earn it, confirm). It does **not** unlock Recycling Guide cards.
- **Built as data, because new mechanics will be added later** (the developer: "Tutorial and How to play need to be
  updated if we ever added new mechanic"): one lesson per mechanic, each a data asset (the bubble's text keys, what
  appears, which bins, what the player must do, the event that ends the step), so a new mechanic is a new lesson and
  its text, normally without new code. A `ContentTests` check that every listed mechanic has its lesson and its How to
  Play page, with both languages. Once built, add the rule to `CLAUDE.md` (next to the `GAME_SYSTEMS.md` rules).
- Background: the classroom (V3). In the Gameplay scene, reusing the real sorting, HUD, bins and items.
- Records: §A6, §A7 (storyboard), §A9 (ARCS Confidence: learning requirements, success opportunities), §A10 tests,
  `GAME_SYSTEMS.md` (a new section), `REPORT_CHANGES.md` (flowchart Fig 3.3: first Journey → tutorial → Level 1, and
  How to Play → tutorial; Table 3.1 storyboard; Table 3.2 levels; Table 3.6 test cases; the achievement list).

### V5. How to Play rebuilt (planned D70)

- Pages built from the same lesson list (title, text, a picture per mechanic), each with a **Try it** button that
  plays only that lesson; the classroom behind it (V3; reached by a plain fade).
- The developer finds the current screen unpolished ("Yeah, it look unpolished. We adress and fix that later"):
  polish it with the UI kit (V6).

### V6. The UI kit on every screen (planned D71)

- After the developer picks a direction in V1: export the pieces to `Art/UI/`, fonts to `Art/Fonts/` (TextMeshPro
  font assets), swap them into the prefabs and scenes, archive the `PH_` placeholders, re-run *Apply menu look to open
  scene*, check every screen at 16:9 and 19.5:9. `ASSET_TRACKER.md` 2D-01 to 2D-16, 2D-17 (hearts), 2D-30 (fonts),
  2D-31 (app icon, before the v1.8 build).
- The hearts in Challenge (V1).

### Later, not in v1.8 (the developer's words)

- **A new bin design:** `Screenshot/Bin_v1.png` (the developer's new bin; "If possible, I want to revamp the bin
  design, but that at a later update"). Not looked at in detail yet. `ASSET_TRACKER.md` row 3D-09.
- **Challenge's background** (2D-25): "Let's think of challenge background later."
- Then T3–T6 (frame time, builds, phone checks, final logs) with the v1.8 build.

### Open questions (asked on 14 Nov 2026; record the answers here)

1. "Let the phone have the same setting as PC": only the camera moves, or also the whole Web/Android diorama preset
   (10 draws a second instead of 5, bloom, shadows, full resolution)?
2. Which tween package for the bins sliding in the tutorial: PrimeTween, DOTween or LitMotion?
3. Tutorial score: also no personal best and no rank title? Does Skip earn the achievement (assumed: no)?
4. The classroom made Malaysian: recycling posters instead of the Japanese scrolls, the Jalur Gemilang, a wall
   clock, a class timetable? And the four bins at the front of the room?
