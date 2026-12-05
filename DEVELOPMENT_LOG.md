# Recreo Development Log

Running record of what was built, how each script works, how it was tested, and what changed from
the Chapter 3 design. Each section is tagged with the report section it feeds (**→ Report x.y**).
The report structure follows the guidance sample (*Sample Report I.pdf*): Chapter 4 *Design and
Development*, Chapter 5 *Result and Analysis*, Chapter 6 *Conclusion and Recommendation*.

- **Status legend:** ⬜ Planned · 🟨 In progress · ✅ Done · 🔁 Changed from design · ➕ Added (not in Chapter 3) · ❌ Dropped
- **Update rule:** every working session adds an iteration entry (A3), updates every table it touched, and brings
  "Project at a glance" below up to date.
- **Evidence rule:** test results, screenshots and beta data are recorded only when actually observed.

---

## Project at a glance (read this first)

**Where things stand (5 Dec 2026).**

- **Version 0.8**, the beta build, committed and pushed as `8296440` on `renderer-universal` (4 Dec). The docs of
  4–6 Dec (the beta feedback, the Start here block, `AGENTS.md`, Blender 5.2) were committed and pushed on 6 Dec.
- **The beta test took place on 4 Dec 2026.** The testers' comments, as the developer remembered them, are in §B4
  (F1–F7).
- **The next work** is to brainstorm a fix for each comment with the developer, before building anything
  (`NextUpdate.md` 0.000000). After that:
  - the gameplay audio update (§C3);
  - B3 live levels;
  - the beta's numbers for the report (`REPORT_CHANGES.md` U151).
- **Edit Mode tests:** 413/413 (4 Dec).
- **Decisions:** D1–D89 (next free D90).
- **Blender:** **5.2.5 LTS only** (`D:\BLENDER 5.2.5\blender.exe`) from 6 Dec 2026; never 4.4.3, not even for old files.
  All 29 `.blend` files made in 4.4 open in 5.2.5 (checked 6 Dec). See §A1 and `NextUpdate.md` Start here → Tools.
- **A new agent** starts with `NextUpdate.md`'s **Start here** block (`AGENTS.md` at the project root points there).
- The notes in italics below are the session-by-session history, newest first.

*Updated 2026-12-04 (evening): **Iterations 61–70 (v0.8) committed and pushed** as `8296440` on `renderer-universal` (the developer: "First let's commit and push v0.8 to github"); the URP settings files and the dynamic font atlases left out as before, `Archive/PlayerPrefsBackups/` not committed. The developer's beta feedback (F1–F7, from memory) is in §B4 with proposals in `NextUpdate.md` 0.000000, nothing built yet; the rest of the list: the audio update, B3 and the beta results for U151: `NextUpdate.md` 0.000000.* Before it: *Updated 2026-12-04 (after the beta): **No game change. The skipped `REPORT_CHANGES.md` rows are written** (the developer's reminder): §10.12 the sky island and the player figure v3 (U139–U149), §10.13 the v0.8 builds and the beta (U150–U151), and U108 corrected to v0.8 (earlier that day, from the report folder's session: §10.11 the two Google Forms, U136–U138). The beta took place on 4 Dec; the developer is back with feedback to work through next.* Before it: *Updated 2026-12-04 (about 1 a.m.): **Iteration 70: the v0.8 beta builds; the game frozen for the beta.** The developer: "Let's do Beta builds now, we'll freeze the game build for now. This update version number to v0.8. Make an android and desktop build in D:\Recreo\Recreo\Builds". Player Settings → Version 0.8, Android version code 11, the main menu's saved label "v0.8"; 413/413 Edit Mode tests; built `Builds/Android_v0.8/Recreo_v0.8.apk` (115 MB, IL2CPP ARM64, package `com.recreo.game`, version code 11, signed with Unity's debug key) and `Builds/Windows_v0.8/Recreo.exe` (the folder 309 MB, Mono, x64). Both builds succeeded; each report counts the same third-party shader error (the NiloCat toon style, not the one the game uses). The Windows build started and ran for 30 s with no exceptions (NavMesh warnings at start-up, see Iteration 70); the APK was not tried on a phone. Not committed. Next: the beta; then, before anything else, the `REPORT_CHANGES.md` rows the developer asked to be reminded of.* Before it: *Updated 2026-12-04: **Iteration 69: the tutorial's sky island (D86), its polish and the player figure v3.** The tutorial now starts outside (the developer, 3 Dec 2026: "Let's make a fantasy looking corridor, player walk on a stone bridge, a sky island. So player feel relaxed. Textured and asset can be imported."). The first Journey, or How to Play → Play the Tutorial, opens a sky island in the MainMenu scene: two floating islands joined by a stone bridge at golden hour, with a small stone tower whose door leads into the practice room. Two lessons there teach tap-to-move (tap the ground, twice; the click ripple and tap sound of D84) and a place's card (tap the tower door or follow the green path, then Go inside); the practice room's count goes on from them ("3 / 16"). The island was built in Blender's background mode (the live session crashed twice), with eight Poly Haven CC0 models and seven CC0 textures, a new water shader, a wind ambience and a handheld camera wobble (in the walkable town too; off with Reduce animations). After the developer's reviews (3–4 Dec): semi-realistic water, the bridge's gap closed, the lanterns lit at the top, imported trees and flowers, a worn trail; the waterfall and the bushes removed, the pond closed by a ring of rocks; medium-poly pots with soil and an empty slat crate; and the player figure rebuilt twice (v3: the original simple face, one smooth hair shell, the straps into the bag's corners, continuous arms and legs with mitten hands, trainers, a rounded backpack and seat). Island 400,659 triangles, figure 26,560. 413/413 Edit Mode tests; not committed. Seen in Play: the first island build's two lessons and the pond; ⚠️ the later polish and figure v3 only in Blender renders and the Scene view. Next: the developer's look, then their choice of the gameplay audio update they raised on 4 Dec (§C3), B3 or the beta builds.* Before it: *Updated 2026-12-03 (evening): **Iteration 68: the bin labels' text drawn smoothly in the pixel look (a fix of D88).** The developer found the names on the play-field bins' labels too pixelated to read (screenshot, 3 Dec: "Let's not freeze our game yet, fix this first, the text is too pixelated"). Two causes: the selected toon style, Recreo Cel + Ink, has Pixel Size 2, so `PixelSample` drew the bins in 2-texel blocks; and the label pictures had no mipmaps, so their thin strokes broke up when the 640 × 880 picture was shrunk to about 180 px. Fixed: the eight label pictures have mipmaps (Trilinear); the three Recreo toon shaders mark a bin label's pixels (alpha 250/255, `_RecreoCrisp`, set by `BinView` in the label's MaterialPropertyBlock) and `PixelSample` reads the label smoothly where it finds the mark, while the rest of the bin keeps its blocks. A Sandbox switch: PlayFieldConfig → Crisp Bin Labels (on). Seen in Play: Levels 1 and 3, both looks, and the switch off (the blocks come back). 410/410 Edit Mode tests; not committed. Next: the tutorial's walkable area (D86); the build freeze waits until then.* Before it: *Updated 2026-12-03 (morning): **Iteration 67: batch contamination and the Results' collection report (D89).** In Levels 2 and 3 each wrong item dropped on a bin makes that bin a step dirtier (a grime tint on the 3D bin); the third makes it contaminated: it glows a murky olive, shows "Contaminated! Hold to clean" and refuses drops. Holding it and hitting one skill check round cleans and empties it, but its batch (the items sorted into it since it was last emptied) goes to landfill and their points come off the score ("−N" over the bin). Emptying a full bin keeps its points but not its dirt; a bin still contaminated when the level ends loses its batch too. Off in Level 1 and in Challenge. The results card moves left for a **collection report** column: a verdict on the bins (Levels 2–3) and up to five of the player's mistakes, "item → bin" with the bin's name in its colour, then "+N more". Two new tutorial lessons (12 "A dirty bin", 13 "A contaminated bin"; the door is now lesson 14) and a fifth How to Play line. Built by Recreo → Tools → Contamination → Build; seen in Play (Level 2: the dirt, the refusal, a clean, End Game with a dirty bin, the report; the tutorial's lessons 12–14). 409/409 Edit Mode tests; not committed. Next: the tutorial's walkable area (D86), `NextUpdate.md` 0.00000.* Before it: *Updated 2026-12-03 (early morning): **Iteration 66: the bin labels on the 3D bins, in two looks (D88), and the practice room's cabinet repainted.** The floating logo sticker (D67) and the bins' name tag are gone: each bin's picture and English name are printed on the 3D bin's own label, so the label tilts, shades and gets dirty with the bin and never sticks out past it. Two looks drawn in Figma, swapped live in Recreo → Sandbox → Items & 3D → Bin Label Style: Marker Sticker (the default: paper tinted toward the bin's colour, two bits of tape, a hand-drawn icon, Permanent Marker) and Stencil Spray (the bin's deep colour sprayed on, Saira Stencil One). The menu town's bins and the bin still pictures show the Marker label. The practice room's cabinet, whose baked chipped-paint texture looked patchy white, is repainted in clean flat colours. Seen in Play (Level 1: Marker, Stencil picked live, back to Marker); the menu town's bins and the cabinet seen in Blender. 398/398 Edit Mode tests; not committed. Next: contamination + Results verdict, `NextUpdate.md` 0.00000.* Before it: *Updated 2026-12-02 (late night): **Iteration 65: the kraft cursor set (D85), and taps behind a litter pile.** On Windows (and in the Editor) the mouse now shows the game's own cursors, drawn in Figma beside direction V: an ink arrow, a green arrow over buttons and town spots, a smaller lighter arrow while the button is held, an open hand over an item and a closed hand while carrying one (the hands redrawn once at the developer's word). Android is unchanged. The developer's bug is fixed: a tap on the paving behind a spot's litter pile walked the player to the front of the pile (one tall invisible box round the pile and sign caught it); each spot's tap area now hugs the pile (a shape made from its mesh), the sign's board and pole, and the "!". Built by Recreo → Tools → UI kit → Cursor set and Recreo → Tools → Town → Fit spot tap areas; seen in Play (the walk behind the pile, the cursor's choice on the menu, in the town and in Level 1). 398/398 Edit Mode tests; not committed. Next: contamination + Results verdict, `NextUpdate.md` 0.00000.* Before it: *Updated 2026-12-02 (night): **Iteration 64: the click ripple in the walkable town (D84).** A tap in the walkable town that sends the player walking now shows a small green ripple on the ground where the figure walks to (a ring that grows and fades while four chevrons close in on it, about 0.4 s; at a spot's stand point for a spot) and plays a soft tap sound (Kenney's drop_002 from Interface Sounds, CC0, downloaded with the developer's yes); with Reduce animations on there is no ripple (the sound stays). Drawn from the Figma components Click/Ring and Click/Chevron; four saved copies in a pool under the town. Built by Recreo → Tools → Town → Build tap ripples; seen in Play on a street tap. 396/396 Edit Mode tests; not committed. Next: the kraft cursor set (D85), `NextUpdate.md` 0.00000.* Before it: *Updated 2026-12-02 (end of the day): **Iteration 63: the main menu logo (D83), and a bookmark line on the book icon.** The main menu's title is now the game's logo: "Recreo" in Permanent Marker (Font Diner, Apache 2.0) on the kraft board, tilted −1.5°, held by two strips of cream tape, with direction V's "this side up" arrows almost touching the right tape (Figma direction U's marker look, the developer's choice); the whole logo at 80 % so the tape clears the "i". The font is in the credits. The Recycling Guide's book icon has a short line at its bottom right, almost in line with the cover (the developer's request). Built by Recreo → Tools → UI kit → Main menu logo; seen in Edit Mode and in Play (English, 16:9). 395/395 Edit Mode tests; not committed. Next: the click ripple (D84), `NextUpdate.md` 0.00000.* Before it: *Updated 2026-12-02 (later still): **Iteration 62: the credits (D82).** An "i" button, first in the main menu's top-right icon row, opens a scrolling credits card over the main menu (a pop-up like the mode choice): the developer, supervisor and programme (placeholders until the developer gives the names), the two CC BY 4.0 models in full (purepoly's trees, patrakeevasveta's bicycle), the Poly Haven furniture, fonts, sounds and music, code and packages, Blender and Figma; every line in both string tables (Malay drafts). Built by Recreo → Tools → Credits → Build credits; seen in Play in English (opened, scrolled, closed, no errors). 394/394 Edit Mode tests; not committed. Next: the main menu logo (D83), `NextUpdate.md` 0.00000.* Before it: *Updated 2026-12-02 (later): **Iteration 61: the game is now version 0.7 (D87), and the main menu's version is cream stencil text.** The developer renumbered the versions for the beta (the first number is 0 until the game is finished): v0.1 = v1.0–v1.1, v0.2 = v1.2–v1.3, v0.3 = v1.4–v1.5, v0.4 = v1.6, v0.5 = v1.7, v0.6 = v1.8, v0.7 = the beta (2 Dec). Player Settings → Version 0.7, Android version code 10; the bottom-left label in Saira Stencil One, cream with an ink outline (a kraft chip behind it was tried and removed at the developer's word). 393/393 Edit Mode tests; not committed. Next: credits (D82), `NextUpdate.md` 0.00000.* Before it: *Updated 2026-12-02: **No game change. Iterations 53–60 committed and pushed as `1690fb3` on `renderer-universal`.** The developer's order for the rest of the beta week, one feature per session (they clear the chat between features): credits behind an info button (D82), the main menu logo in U's marker look with V's arrows (D83), a click ripple in the walkable town (D84), a kraft cursor set on Windows (D85), contamination + Results verdict, a walkable area leading to the tutorial's practice room (D86), then B3. Info button, cursors, ripple and logo drawn in Figma (not exported yet). Details: `NextUpdate.md` 0.00000.* Before it: *Updated 2026-12-01 (evening): **Iteration 60: the tutorial's hand replaced by a cardboard cursor with a tap ring, and the Freeze button restyled as the kit's kraft card with icy liquid (both designed in Figma beside direction V); NOT committed; 393/393.** Before it: *Updated 2026-12-01: **Iteration 59 (D81): the tutorial level: a practice room (a small Blender room with Poly Haven props and a door to the town), 12 lessons played once before the first Journey (every mechanic, bins arriving one by one with PrimeTween, a pointing hand, a Skip button, a new 11th achievement for walking through the door), replayable from How to Play; NOT committed; 393/393 Edit Mode tests; the developer tests it (`NextUpdate.md` 0.0000).** Before it: *Updated 2026-11-30 (late evening): **Iteration 58: the menu town's bicycle replaced by "Old red bicycle" by patrakeevasveta (Sketchfab, CC BY 4.0, cleaned in Blender), and Iteration 57: the walkable town's hedge rebuilt (a clipped Ixora hedge with flower clusters in concrete planters) with the bollards clear of it; NOT committed, with Iterations 53–56 (`NextUpdate.md` 0.000).** Before it: *Updated 2026-11-30: **Iteration 56 (D80): everyday clutter in the menu town, rubbish bits round each spot that tidy away with its litter, steam on the kopitiam's cups, and the Recycling Corner (cage and Challenge spot) moved to the hedge kerb; built with Iterations 53–55 and NOT committed; the developer tests it.** Before it: *Updated 2026-11-28 (late evening): **Iterations 53–55 (bins v4, the town's polish, its natural disorder, the bus stop and its poster slot, D79) are built and NOT committed; the developer tests it.** Before it: *Updated 2026-11-28 (end of the day): **v1.8, branch `renderer-universal`, last commit `7d6b6fd` (committed and pushed): the walkable town (D76, Iteration 50), the beta scope (D77), the town's touch-up for the walking camera with border fog, grouped bins and the purepoly forest pack (D78, Iteration 51) and a landmark at each spot (Iteration 52); 375/375 Edit Mode tests. The beta test is on Friday 4 Dec 2026 (build frozen Thursday 3 Dec); the week plan and the hand-over are `NextUpdate.md` section 0.** Before that, 2026-11-23 (**D72, the cardboard UI (Figma direction V "Kotak Stensil"), built on every screen in Iteration 48, not committed, waiting for the developer's test**; How to Play the same size as Play, Iteration 47; earlier: Iterations 34–43 committed as `be8679e` on `main`, pushed by the developer; **the move from the 2D Renderer to the Universal Renderer, stage B, D71, on the branch `renderer-universal`: B0 (main cameras on `RendererMain`), B1 (measured on a phone: fine) and B2 (the main menu over the live 3D town) built, committed and pushed on 23 Nov; next: the developer picks one of three Figma UI directions (L, M, N; Iteration 47), then B3 (level backgrounds and bins) and the 30/60 fps setting (D72); the How to Play button is now the same size as Play (the supervisor's request, Iteration 47); the tutorial waits for its diorama** (`NextUpdate.md`); beta-test build due early December 2026). Before that, 2026-11-14 (**v1.7 committed and pushed** on 4 Nov as "Recreo v1.7": D58–D65, Iterations 18–22. **Iterations 23–32** (the editor-first fixes, the four 3D dioramas D66, bins v3, the bin logo sticker D67) **committed and pushed on 14 Nov 2026** before v1.8 starts. **v1.8 is in progress** (`NextUpdate.md` section 7; Iteration 34: the UI mockup in Figma, Web and Android on the PC look; Iteration 36: the pixel UI kit, D68; Iterations 37–43: the main menu town reworked for the camera shots, the camera moves between the menu screens, D69, and the menu's five screens in one scene, D70); 362 / 362 unit tests). A self-contained summary for a new chat session, or for reading this file outside the Unity
project (for example in the report folder). The details are in the sections it points to.*

**What Recreo is.** The developer's UiTM final-year project (BSc Multimedia Computing): a 2D drag-and-drop
waste-sorting game that teaches adults (18+) to sort household waste into Malaysia's four recycling bins: Kertas
(Paper, blue), Plastik & Logam (Plastic & Metal, orange), Kaca (Glass, brown) and Sisa Am (General Waste, grey). Made
in Unity 6.3 (2D UI with live 3D items and bins since v1.5) for Windows and Android (Web was dropped for the beta, D77). Malay by default, English in Settings. The evaluation measures
**motivation only**, with the RIMMS questionnaire (12 items on Keller's ARCS model) in a beta test with about 30 adults.
**Keller's ARCS model is the project's framework** (D55, 31 Oct): the IPO model is being removed from the report, and
Chapter 4 explains the features through ARCS (§A9).

**The report.** Chapters 1–3 were rewritten on 11–19 Oct 2026 (Chapter 1 v5.4, Chapter 2 v1.6, Chapter 3 v1.3) and are
complete; they are the reference, and the game changes where the two differ. The current file is
`FYP_Report_v11_REFINED_v2.pdf` (31 Oct); its Chapter 3 describes the game as of v1.3, so everything since is a
Chapter 4 design change (§A6). Chapters 4–6 are written from this log:
Part A → Chapter 4 (Design and Development), Part B → Chapter 5 (Result and Analysis), Part C → Chapter 6 (Conclusion
and Recommendation). Report changes caused by later decisions are listed in `REPORT_CHANGES.md`. The supervisor's
change requests arrive as `GAME_UPDATE_*.md` files. Final submission: around January 2027.

**Where the game is now.** **v1.6** (Player Settings 1.6, Android code 7), built on 31 Oct 2026 (Iterations 15–16, and
a Windows build of it in Iteration 17), on
top of **v1.5** (29 Oct, Iteration 13: 3D items and bins, `GAME_UPDATE_2026-10-24.md`) and the sandbox (30 Oct,
Iteration 14). **All three were committed on 3 Nov 2026 as "Recreo v1.6"** (the developer's request; they push it themselves). v1.6: End Game in the pause menu (D49), the nickname asked on the
Challenge end card (D50), and four play-field extras: a Skill check quick-time event (D56, which replaced the first
version, the Perfect drop, D51, after the developer played it), Mystery items (D52), Freeze with a meter (D53, D57)
and Rescue (D54). **v1.7 (3–4 Nov, committed and pushed on 4 Nov 2026 as "Recreo v1.7"; Player Settings 1.7, Android code 8):** visual effects for the 3D items and bins (D58): toon
shading, studio lighting, sharper pictures and soft shadows, each switchable in the Sandbox's Visual Effects tab, all on
by default; and the **menu look** (D59): soft shadows under buttons, cards, rows and titles, a vignette and gradient over
the background, live 3D bins on the main menu and post-processing, on every menu screen, each switchable in the
Sandbox's Menu Look tab. **4 Nov (D60):** a toon style dropdown with five shaders to test (two of this project's, three
downloaded), the main menu fully visible in Edit Mode (permanent 3D bin rigs, saved materials, the version text) and
the asset folders tidied. **Later on 4 Nov (D61–D64):** a new default toon style, **Recreo Pixel Cel** (a refined Cel +
Ink drawn in coarse, deliberate pixels), with matching ink outlines on the UI of every screen (D61); the Freeze button
as a circle that fills with icy liquid and glows when ready (D62); a red glow on a wrong bin and a green glow on the
guide's hint instead of the yellow rectangle (D63); and **full bins** (D64): in Levels 2–3 and Challenge a bin fills
after 4 / 3 / 4 items, refuses drops, and is emptied by holding it and passing one skill check round. Four free packages
were installed (UIEffect, UI Particle, SoftMaskForUGUI, Unity Recorder). **Evening of 4 Nov (D65, after the developer
played D61–D64):** the Sandbox's Visual Effects tab shows the picked style's own settings (Pixel Size and every shader
value, live); Pixel Cel's Pixel Size 4 → 2 ("too pixelated"); Sharper pictures no longer blurs the pixel look; full
bins no longer carry over between levels, only sorted items fill them (misses don't), and the capacities are
**0 / 4 / 6** for the levels and **8** for Challenge. v1.6 was **pushed to GitHub** on 3 Nov, v1.7 on 4 Nov (at the developer's request, pushed by Claude). v1.4 was committed and pushed on 29 Oct as "Recreo v1.4" (`aa737ee`, with the v1.3 work). v1.4's step 7
(builds and phone checks) and step 8 (final logs) are **on hold** (the developer's choice, 29 Oct).

**The game as built (v1.6).**
- **Main menu:** Play opens a mode choice, *Kembara* (Journey) or *Cabaran* (Challenge); How to Play; icons for the
  Recycling Guide, Achievements, Leaderboard and Settings; Quit; the version number.
- **Journey:** three levels in real-life settings (university campus, home kitchen, gotong-royong) with 2 / 3 / 4 bins,
  6 / 12 / 18 items and 45 / 60 / 80 s. After a 3-2-1, items appear at random spots (2 / 3 / 4 at once, lasting
  10 / 8 / 6 s). Each item is a slowly spinning 3D model with a white outline that drains like a clock and turns
  yellow, orange and red before it vanishes; a bin's lid opens while an item is dragged over it. Points: +10 first
  try, +5 second, +2 later, plus a time bonus; a wrong drop sends the item back, and the guide explains the right bin
  after repeated mistakes; a missed item flies into its bin. Results: score, time bonus, total, personal best, missed
  items, 0–3 stars (first-try accuracy), a Malaysian recycling fact, and Menu / Retry Level / Next Level. Finishing
  Level 3 asks for a nickname.
- **Play-field extras (v1.6, both modes):** a gold **skill check token** appears now and then (once per level by
  default; each level's count is set in the Sandbox); tapping it pauses the game for **5 skill check rounds** (Space or
  tap when the needle is in the green, each round harder), and the hits give a **points multiplier** for the next 5
  sorts (×1.2 to ×2; in Challenge also +1 s per hit); **Mystery items** drawn as a dark silhouette until pointed at (from Level 2; +5 or
  +1 s on a first try); **Freeze**, earned by 5 first-try sorts in a row (a ring around its button fills as you go),
  stops every item's countdown for 3 s (button or F); a missed item can be **rescued** with a tap while it flies to its bin (it comes back for 3 s and earns half).
- **Challenge:** all four bins and 36 items; 60 s, +10 points and +2 s per first-try sort, 3 lives, faster every 5
  sorts; a combo (+15) after 5 first-try sorts in a row; rare golden items (double points, +3 s, 60 % of the time); a
  best score and a
  device-only top-10 leaderboard for players who finished Journey and chose a nickname (a player with no nickname is
  asked on the end card; the Leaderboard screen has no Change nickname since v1.6).
- **Progress:** a Recycling Guide of 36 item cards unlocked by first-try sorts; 10 achievements; personal bests per
  level and rank titles from the best stars (Perantis Kitar Semula, Pengasing Bijak, Pakar Kitar Semula, Wira Sisa).
- **Feedback and polish:** points or "Salah" at the bins, opening bin lids, a streak message, pop-up
  panels, a scene fade, button press feedback, an animated results card, menu idle motion, sounds for every event and
  three music tracks.
- **Settings:** language, music and sound-effects volume, a "Kurangkan animasi" (Reduce animations) checkbox, Reset
  progress (keeps the leaderboard) and Clear leaderboard. The pause menu has Resume, Restart, Settings and End Game
  (v1.6: a level ends with its results, a Challenge run as at 0:00).
- **Art and sound:** 3D models of the 36 items (generated with Claude's help through a Blender add-on and checked by
  the developer) and the 4 bins (modelled by the developer), live 3D in play, renders and stills elsewhere (D46, D48);
  placeholder CC0 background photos and generated icons; Kenney CC0 sound effects and MintoDog CC0 music.

**Code and quality.** Loosely coupled layers: data (ScriptableObjects), models (plain C#), passive views, controllers,
and one installer per scene, with an event bus between features (`UNITY_ARCHITECTURE.md`). Every value that changes
how the game looks or plays can be tuned by hand in the Inspector, all in one window, **Recreo → Sandbox** (30 Oct
2026; `UNITY_ARCHITECTURE.md` §9). 353 automated unit tests pass (14 Nov 2026, after Iteration 36), and the features have been checked in Play Mode in the Editor (§A10, which also lists what hasn't:
a real mouse or touch drag, the F and Space keys, the sounds by ear, anything on a phone, the 3D frame time on Web and Android). **A Windows build of
v1.6 exists** (31 Oct 2026, `Builds/Windows_v1.6/Recreo.exe`, zipped as `Builds/Recreo_v1.6_Windows.zip`, 52.7 MB),
made for the developer to send to their lecturer to test; the older Windows v1.2 build is kept. No Web or Android
build yet.

**What comes next.**
000. **(21 Nov) Commit and push, then the renderer move (`NextUpdate.md` sections 0 and 8).** The developer: "my next plan is to push this to github and move my game project to 3d rendering pipeline instead of stuck in 2d pipeline, which is a massive changes." Checked on 21 Nov: only the Main Cameras (the UI and the menu's post-processing) draw with the 2D Renderer; every 3D picture already comes from a Universal Renderer (`Renderer3D`, `RendererDiorama`) through render textures. So the move has a small stage A (the main camera on a Universal Renderer; the four `Global Light 2D` objects removed) and an optional large stage B (the 3D world drawn directly by the main camera, which changes the dioramas, items, bins, drag input and the pixel look). **The developer chose stage B (21 Nov):** "We need to do Stage B, save that for the next chat session." Proposed phases B0–B7 in `NextUpdate.md` 8.5 (the renderer switch, measure first, main menu, the levels' backgrounds and bins, the items, the pixel look, Challenge, clean-up); the next session confirms the order and the open questions in 8.4 before changing anything.
00. **(14 Nov) v1.8, agreed with the developer; follow `NextUpdate.md` section 7 (V1 to V6):** a 2D UI mockup in
   Figma with 2–3 style directions (first); camera moves through the main menu's town between the main menu and the
   Recycling Guide, Achievements, Leaderboard and Settings (Cinemachine), with a touch-up of the town; a school
   classroom diorama after the developer's reference picture; a tutorial level before Level 1 (every lesson, bins
   arriving one by one, a Skip button, an achievement, no Guide cards, score not recorded), replayable from How to
   Play; How to Play rebuilt as pages from the same lessons; the chosen UI kit on every screen with heart icons for
   Challenge's lives. Later: a new bin design (`Screenshot/Bin_v1.png`) and Challenge's background.
0. **(10 Nov) A new session starts from `NextUpdate.md`** (the hand-over written for the next chat, which the developer plans to run on Opus 5.5: the leftover tasks step by step, then the next steps). The developer tests Iterations 28 and 29 themselves (Iteration 29: clearer bin logos, the menu's floating parts, the kitchen drawn twice as often for its fan). For Iteration 28: the scenery fixes from their seven screenshots, the
   kitchen's spinning fan and replaceable picture, the bins v3 (logos, dirty and full versions) and the ink fix for
   the black spot on items. Claude did not Play-test any of it, at the developer's request ("Fix and don't test the
   game, let me test it myself"); the checklist is in §A3 Current status. Earlier: **(8 Nov)** the developer
   looks at the four 3D dioramas (D66: main menu and Levels 1–3; Sandbox → Visual Effects to tune, fog included). The other placeholders
   are listed in `ASSET_TRACKER.md` (the developer chooses the icon set, the font pair and the 2D tools).
   Earlier: **(3–4 Nov)** The developer looks at the visual effects (D58) and picks a toon style from the dropdown (D60: Recreo →
   Sandbox → Visual Effects → Selected Style, during a level or Challenge), and the menu look (D59: the Menu Look tab),
   and says which to keep (v1.7 is committed with everything on; dropping an effect is a later change). Next after that: the **tutorial
   level** the developer plans (not designed yet: ask what it should teach and how it fits the flowchart before
   building; it may also answer §C3 idea 13).
1. The developer tests v1.5 and v1.6 (in the Editor and in the Windows v1.6 build, which they are sending to their
   lecturer). v1.6 was committed on 3 Nov at their request. The developer said on 31 Oct: "I'll test it myself,
   I don't report anything that mean it's good": no report from them means no problem was found; don't re-test what
   they are testing unless asked.
2. The Web and Android builds and the phone checks (v1.4 step 7, on hold; a Windows build of v1.6 was made on 31 Oct
   for the lecturer): the developer's phone (touch, keyboard, layout, Android Back button) and the 3D frame time.
3. The final logs pass (v1.4 step 8, on hold).
4. Then the beta test (Friday 4 Dec 2026; the week plan is `NextUpdate.md` section 0.3) and Chapters 4–6. Next free decision number: **D90** (D89 batch contamination and the collection report, 3 Dec; D88 the bin labels on the 3D bins, 3 Dec; D82 the credits, D83 the main menu logo, D84 the click ripple and D85 the kraft cursor set, 2 Dec; D86 the tutorial's sky island, 3–4 Dec; D87 the version 0.7; D81 the tutorial level with its practice room and door, 1 Dec; D80 the everyday clutter, the tidying rubbish and the Recycling Corner at the hedge kerb, 30 Nov; D71 the renderer move, 21 Nov; D72 the cardboard UI, 23 Nov; D73 reserved for the 30/60 fps choice; D74–D75 for the tutorial and How to Play; D76 the walkable town, D77 the beta scope and D78 the town's touch-up and D79 bins v4 and the town's polish, 28 Nov).

**Open threads (updated 6 Dec 2026).**
- **Blender 5.2.5 LTS from 6 Dec** (instead of 4.4.3): run one full build script in 5.2 and check its QA report before the next Blender work (⚠️ not yet done); `NextUpdate.md` Start here → Tools.
- **After the beta (4 Dec): Iterations 61–70 committed and pushed as `8296440`.** The developer's beta feedback, given from memory on the evening of 4 Dec, is in §B4 (F1–F7: Android lag and a 60 fps option, the pace and a skill check warning, a loading screen, glass / plastic / metal looks, unreadable bin labels, item detail, names and two questioned bins, the tutorial's Skip button); proposals in `NextUpdate.md` 0.000000, nothing built yet. Then the gameplay audio update, B3, and the beta's numbers for `REPORT_CHANGES.md` U151; one feature per session, in the order the developer picks (`NextUpdate.md` 0.000000).
- **The v0.8 beta builds (Iteration 70, 4 Dec), the game frozen for the beta:** `Builds/Android_v0.8/Recreo_v0.8.apk` (115 MB, IL2CPP ARM64, package `com.recreo.game`, version code 11, signed with Unity's debug key) and `Builds/Windows_v0.8/Recreo.exe` (the folder 309 MB, Mono, x64). Waiting for the developer's own try on Windows and on their phone (walking in the town and on the sky island first: the builds log NavMesh warnings at start-up that the Editor never shows). The skipped `REPORT_CHANGES.md` rows were written on 4 Dec after the beta (§10.12–10.13, U139–U151; U108 now v0.8).
- **The tutorial's sky island (D86), built 3–4 Dec (Iteration 69), not committed: waiting for the developer's look in Play** at the polished island (the pond's rocks, the pots and crate, the trees and flowers, the lanterns) and at the player figure v3 walking (on the island and in the town). The Malay text is a draft; Android's cost of the island (about 400k triangles) is not measured. The developer's next idea (4 Dec): **the gameplay audio** ("most use plain 8-bit audio"), proposed in §C3 and waiting for their choice.
- **The beta week, one feature per session (the developer's order, 2 Dec; `NextUpdate.md` 0.00000):** credits (D82) done in Iteration 62, not committed, waiting for the developer's look (Malay text, a phone) and for the **names** that replace the placeholders (developer, supervisor, programme and faculty). The main menu logo (D83) done in Iteration 63 (Permanent Marker, in the credits too; the book icon's bookmark line), not committed, waiting for the developer's look on a narrow window and a phone. The click ripple (D84) done in Iteration 64 (with a tap sound, Kenney's drop_002, CC0), not committed, waiting for the developer's look and listen: a spot tap, the sound, Reduce animations, quick taps, a phone. The kraft cursor set (D85) done in Iteration 65, with the fix for taps behind a litter pile, not committed, waiting for the developer's look on Windows: the cursors' size and crispness, a high-DPI screen, a rescuable item's arrow, the Windows build. The bin labels on the 3D bins (D88) done in Iteration 66, not committed. **Batch contamination and the Results' collection report (D89) done in Iteration 67**, not committed, waiting for the developer's test: three wrong items on one bin in Level 2 or 3, a clean, the report (Level 1: mistakes only), the tutorial's lessons 12–13, the Malay text, the two placeholder sounds, a phone; and the choices made while building it (Iteration 67, *Choices made*). Iteration 68 (3 Dec, evening) made the bin labels' text readable in the pixel look (the developer's screenshot; "Let's not freeze our game yet"). The tutorial's walkable area (D86) was built on 3–4 Dec as a sky island (Iteration 69; it teaches tap-to-move), then polished with the player figure v3. Next: the developer's look, then their choice of the gameplay audio update, B3 or the beta builds. Iterations 61–69 are not committed.
- **The walkable town (D76, D78), committed and pushed on 28 Nov (`a6e2352`, `7d6b6fd`): waiting for the developer's own play-test** of the touched-up town (camera, rings and path, fog at the street's ends, the four landmarks). The **CC BY credit** for "Free Low Poly Forest" by purepoly is in the game's credits since Iteration 62 (D82); still open in the report (`REPORT_CHANGES.md` U94, U106); the 14 town strings' Malay drafts; the player figure is a placeholder (ASSET_TRACKER ENC-10). The full GAME_SYSTEMS write-up of the town follows after the beta (a summary is in §10.14).
- **The beta week (D77):** next are the black bin lids, then B3 (live levels), contamination with the Results verdict (built 3 Dec, D89, Iteration 67), How to Play pages, 30/60 fps (D73), Windows and Android builds (`NextUpdate.md` 0.3).
- **The cardboard UI (D72), built 23 Nov (Iteration 48), not committed.** Every screen in Figma direction V ("Kotak
  Stensil", https://www.figma.com/design/DbXwJNShXhvWpHKIFiGp2E?node-id=25-2882); the developer tests it in Malay and on a phone. The chalkboard skill check
  stays. Report: the UI screenshots and the font credits change (`REPORT_CHANGES.md`).
- **Renderer move (D71), in progress on the branch `renderer-universal`.** Phase **B0 built on 21 Nov (Iteration 44)**: the main cameras on `RendererMain`, a Universal Renderer; the game should look the same; Edit Mode only, waiting for the developer's test. Next: **B1, measure** the cost of drawing the town live. The developer's answers to `NextUpdate.md` 8.4 (all six recommendations) and the beta-test deadline (early December 2026) are in 8.4. Iterations 34–43 were **committed on 21 Nov as `be8679e`** (192 files; Python caches and `.blend1` backups now kept out of the repo); the developer pushes it. Background: the move from the 2D Renderer to the Universal Renderer: **the developer chose stage B** (the 3D world drawn directly; the report calls Recreo a 2D game, so it is a Chapter 4 design change). Findings, phases B0–B7 and the open questions (order, branch, 2D packages, the supervisor, a phone fallback, the pixel look): `NextUpdate.md` section 8.
- **v1.8 (14 Nov 2026): in progress.** The plan and the developer's answers are in `NextUpdate.md` section 7. Built
  so far: Web and Android on the PC look (Iteration 34), the UI mockup in Figma (V1, Iterations 34–35; direction H
  chosen), and **the pixel UI kit on every screen (V6, Iteration 36, D68): waiting for the developer's look in the game.**
  **V2 done (Iterations 37–43, D69, D70):** the four camera shots accepted, the town reworked for them (then the boxes and
  awnings fixed from the developer's screenshots, 440,169 triangles), and the camera moves built with Cinemachine:
  **waiting for the developer's look in the game.** Next: V3 (classroom). Iterations 23–32 were committed and pushed first, at the
  developer's request ("just incase something breaks"). Their new rules: Tutorial and How to Play must be updated with
  every new mechanic; ask before raising a Blender triangle limit (the main menu town's was raised to about 450k for
  the new camera shots); use a package rather than an own script where one fits. Their new bin design
  (`Screenshot/Bin_v1.png`) waits for a later update (3D-09), and so does Challenge's background (2D-25).
- **Bin logo sticker, redesigned after the developer's look (Iteration 32, 13 Nov 2026): waiting for their next look.** They saw the first sticker in Play (`Screenshot/Binlook_horrible.png`: "the logo look horrible"), gave two reference pictures (`PictureReference/TrashBinLogo/`) and asked for Figma. The sticker is now a white rounded card with the bin's pictogram in its colour and its name on a coloured band, designed in Figma (https://www.figma.com/design/UzInOQUgTbVndfUZ15PpJS) and exported to `Art/Bins/BinSticker_<Category>.png`; the game writes the name on the band in the player's language. Size 128 units, in Sandbox → Items & 3D → *Bin logo and name*. Seen in Edit Mode only.
- **Diorama Viewer (Iteration 32, 13 Nov 2026): built at the developer's request, for them to try.** Recreo → Diorama Viewer opens and closes a window that shows any of the four dioramas with its real light (the Scene view shows them dark: it draws with the 2D renderer).
- **The bin's name tag covered the new logo (the developer's test, 13 Nov 2026): answered the same day by D67 (Iteration 31), then redesigned (Iteration 32, above).** Each play-field bin now shows its logo as a big sticker on its front and the name tag is off; the size, the place and both switches are in Recreo → Sandbox → Items & 3D → *Bin logo and name*. Seen in Edit Mode only: **waiting for the developer's look in the game.** How it came up: the
  developer played Levels 1–3 and could not judge the logos: "the text placeholder is still in level 1, 2 and 3 of the
  game, so I don't know." The white name tag (D26, kept by D48) sits in the middle of the label, where the logo's
  picture is. Options put to them: move the name under the logo (keep both), remove the tag, or leave it. They wanted to
  clarify before choosing; nothing was changed. Whatever they choose is a new decision (D67) and touches
  `UI_Bin.prefab` (`BinView` → Label) and perhaps the logo's place on the label. The same test: the kitchen fan "is
  fine".
- **D61–D65 (Iterations 21–22) are built and tested, and committed and pushed with the rest of v1.7 on 4 Nov.** The developer played D61–D64 on 4 Nov and
  reported four things, all fixed in D65 (Iteration 22): Pixel Cel too pixelated, Sharper pictures making it blurrier,
  the bin fill carrying over between levels, and bins filling too fast; they also asked for a setting for each shader
  (Sandbox → Visual Effects → *Selected style settings*). 323 / 323 Edit Mode tests pass; full bins (filling, refusal,
  the check, a miss, a hit, the reset between levels, misses not counting) and the pixel look with Sharper pictures
  were checked in Play from code. **Not seen by Claude yet:** the red/green bin glows, the Freeze liquid, the UI ink,
  a real mouse hold (the developer has played them and reported nothing about them). The soft list edges
  (SoftMaskForUGUI) are planned but not applied. **Next:** the developer's verdict on the new numbers (capacities
  0 / 4 / 6 / 8, Pixel Size 2); a Windows v1.7 build if the lecturer should see it.
- **3D diorama backgrounds (D66, 8 Nov 2026), in progress.** The developer asked for 3D backgrounds for each level and
  the main menu, beautiful (lighting, bloom, shaders) but light on Web and Android, and chose: a diorama look, a live
  scene refreshed slowly (10 per second on PC, 5 on Web/Android), subtle motion, toon but softer with tilt-shift, rich
  effects with a lighter Web/Android setting, **Claude builds them fully in Blender** (Blender MCP), a town recycling
  corner for the menu, Challenge plain for now, not too low-poly. **Done:** the main menu's diorama (Iteration 24) and
  the three level dioramas, wired per level, with per-diorama fog in the Sandbox, no overlapping faces and more detail
  (Iteration 25), sharper pictures and more settings (Iteration 26), and props rebuilt from real parts with checks for
  clipping and floating, a real-size kitchen and the Melaka, Malaysia and Sabah flags on the campus (Iteration 27),
  and the faults the developer circled in seven screenshots fixed, with a ceiling fan that spins and a kitchen
  picture that can be replaced from the Sandbox (Iteration 28, 10 Nov); the menu's
  older floating parts connected (sills, shutters, lantern cords, canopy bars) and the kitchen drawn twice as often
  so its fan turns smoothly (Iteration 29, 10 Nov).
  **Next:** the developer's own test of Iterations 28–29 (not Play-tested by Claude); Web/Android frame time (the scenes
  are now about 235k to 349k triangles). Brief: `BlenderSource/PROMPT_dioramas.md`; how it works: `GAME_SYSTEMS.md` §5.29.
- **Bins v3 and the item ink fix (Iteration 28, 10 Nov 2026), built, not seen in Play.** Each bin now has a picture
  logo on its label (an image, `Art/Models/Bins/BinLogo_<NAME>.png`, swappable), small polish parts, and a dirty and a
  full version (12 FBX; `CategoryCatalog` → Bin Model Dirty / Bin Model Full are set). Claude added these in Blender on
  top of the developer's v2 bins (`recreo_bins_v3.blend`; v2 untouched), so the developer should check them. The black
  spot on thin items (sardine tin, coffee jar) came from the ink outline, not the models: fixed in the two ink shaders
  with a new value, Ink Depth Push. **Next:** the developer's test; a logo PNG swapped later does not reach the bins
  inside the main menu's diorama until that scene is exported again. **Iteration 29 (10 Nov):** the logo pictures
  were redrawn so each bin has its own silhouette (the developer: "The bin logo should be easy for player to
  recognize"); the four bin still pictures (How to Play cards) were rendered again with the new logos on 13 Nov
  (Iteration 30: Recreo → Tools → Render bin still pictures).
- **Real assets (8 Nov 2026).** The developer wants to replace the placeholders (3D in Blender, 2D still to choose)
  before more features. `ASSET_TRACKER.md` lists them with IDs, priorities and recommended tools (Figma or Inkscape
  for UI, one icon set and one Google Fonts pair, Blender or an AI tool for backgrounds) and how Claude wires a
  delivered file in. P1: the panel/button sprite, the round button, the menu and HUD icons, the star, the fonts, the
  three level backgrounds and the menu background, bins v3, and an app icon before the next build for others.
  `UI_FeedbackPopup.prefab` is unused since D30: ask before archiving it.
- **Editor-first rule (8 Nov 2026).** The developer extended the "Unity practice" rule in `CLAUDE.md` with their "Unity
  Editor-First Development Rules" (author permanent content in Edit Mode, serialized references, runtime creation only
  for dynamic things, validate Edit and Play, report the changed objects per feature). An audit found the project
  mostly following it and four gaps, **all fixed the same day at the developer's request (Iteration 23, not
  committed):** permanent 3D bin rigs in Gameplay and Challenge, the Freeze button saved on, Level 1's background
  saved on the scenery, and a `CanvasGroup` on `UI_GuideCard`. Runtime creation is now only for spawned items, pooled
  item slots, data-driven rows and cards, the Systems prefab and per-instance material copies. After changing a bin
  FBX, also run Recreo → Tools → **Rebuild play field bin rigs (open scene)** in Gameplay and in Challenge.
- **The toon styles (D60).** The dropdown defaults to Recreo Toon. Three styles come from outside (Unity Toon Shader,
  NiloCat Toon Lit, DELTation Toon), with their licences in `Assets/ThirdParty/*/SOURCE.md`; if the developer drops a
  style, remove its package or folder and its template too. DELTation has no outline (needs a renderer feature).
- **The menu look (D59).** On all six menu screens, all on; the developer compares the switches in the Sandbox's Menu
  Look tab. After the final 2D art replaces a menu screen, run Recreo → Tools → Apply menu look to open scene again.
  The developer was working in the Editor at the same time on 3 Nov (they raised `PlayFieldConfig` → Outline Width to
  12.16 and set a new Level 1 best); both were left as they are.
- **The visual effects (D58).** Built and on by default; the developer compares them in the Sandbox. Screen-wide
  effects (background blur, vignette, colour grading) and particle effects were deliberately left for after the final
  2D art (§C3 ideas 14–16). The Recycling Guide and How to Play still show the Blender renders, which don't have the
  toon look (re-render them once the look is settled, idea 16).
- **The tutorial level** (the developer's plan, 3 Nov): not designed yet.
- **The lecturer's test.** The developer is sending `Builds/Recreo_v1.6_Windows.zip` to their lecturer. Feedback will
  come through the developer (perhaps as a `GAME_UPDATE_*.md` file, like the supervisor's). Treat it like supervisor
  feedback: plan it, ask what's unclear, record new decisions from D58, and make a new build with a new version
  (v1.7) when the game changes.
- **A question the developer hasn't answered yet (31 Oct):** should How to Play explain the v1.6 extras (the skill
  check token, the Freeze meter, mystery silhouettes, the rescue tap)? It's idea 13 in §C3. Don't build it unless they
  say yes.
- **How the developer works now:** they test everything themselves and only report problems ("I dont report anything
  that mean it's good"); don't drive long play-throughs of things they are testing. No commit until they say so.
- **All `GAME_UPDATE_*.md` files are applied** (10-19 in Iteration 11, 10-22 in Iteration 12, 10-24 in Iteration 13;
  10-11 is historical). A newer one is new work.

**Waiting on the developer:** which visual effects (D58), menu effects (D59) and toon style (D60, D61) to keep; how full bins (D64) feel and the Blender bins with logos, dirty and full versions (the prompt is in `BlenderSource/PROMPT_bins_v3_logos_dirty_full.md`); and the go-ahead to commit them; the tutorial level's
design; their lecturer's feedback on the Windows v1.6 build; an answer on explaining the v1.6
extras in How to Play (§C3 idea 13); testing v1.5 (the 3D items and bins, the timer outline, the lids) and v1.6 (End Game,
the nickname on the Challenge end card, the skill check, Mystery, Freeze and its meter, Rescue, with a real mouse and
the F and Space keys) and
the go-ahead to commit; listening to the sounds and music; watching the animations by eye; reviewing the Malay draft texts (now
including the six new items) and item classifications; their own beta-test notes; which proposed ideas in §C3 to
build.

**Where to look.** Live status and every session's notes: §A3 (*Current status*, then the latest iteration).
Decisions D1–D71: §A6. ARCS mapping: §A9. Scripts: §A4. Storyboard trace: §A7. Assets and licences: §A8. Tests: §A10. Future work: §C3.
In the Unity project also: `GAME_SYSTEMS.md` (how every mechanic works, for the developer), `REPORT_CHANGES.md`,
`UNITY_ARCHITECTURE.md`, `CLAUDE.md` (rules for AI sessions).

---

## Part A: Chapter 4, Design and Development

### A1. Requirement analysis → Report 4.2

#### Hardware → Report 4.2.1

| Component | Specification |
|---|---|
| Processor | AMD Ryzen 5 7535HS |
| Memory | 32 GB RAM |
| Graphics | NVIDIA RTX 2050 4 GB |
| Storage | 1 TB SSD |
| Operating system | Windows 11 |
| Input | Mouse or trackpad; touch on Android and in the web build (drag-and-drop) |
| Test devices (D16) | Samsung Galaxy S25 (One UI 9, Android 17); a phone or tablet browser for the web build |

#### Software → Report 4.2.2

The sample report gives each tool a short paragraph plus a screenshot of its interface.

| Software | Version | Used for | Interface screenshot |
|---|---|---|---|
| Unity Editor | 6000.3.25f1 (Unity 6.3), URP 17.3.0, 2D Renderer | Building and assembling the game | ⬜ |
| C# / Visual Studio | — | Writing scripts | ⬜ |
| Blender | 4.4.3 until 5 Dec 2026; **5.2.5 LTS only from 6 Dec 2026** (the developer's switch; `D:\BLENDER 5.2.5\`; all 29 `.blend` files made in 4.4 open in it) | The 3D models (D46): the 36 item models were generated with Claude's help through a Blender add-on and checked by the developer; the 4 bins were modelled by the developer (report v11 §3.2.2). Exported as FBX for the live 3D in play (D48) and as 512 × 512 renders for the item pictures | ⬜ |
| AI image generator (tool ⬜ to choose) | — | Final 2D assets other than the items and bins (backgrounds, buttons, icons) in a clean, flat style (D19, narrowed by D46); disclose in the report | ⬜ |
| Canva | — | Listed in the report's Table 3.7: cleaning up, cropping and cutting out 2D images (if needed) | ⬜ |
| Audacity | — | Sound assets | ⬜ |
| Git + GitHub (private repository) | Git 2.52 | Version control and an off-computer backup; Claude Code and MCP files are left out by `.gitignore` (2026-10-13) | ⬜ |
| Claude Code + Funplay Unity MCP | — | AI-assisted scene setup, scripting and verification (disclose as with the Ch3 wireframes); Claude also generated the item models through a Blender add-on (D46) | ⬜ |

Supporting packages: uGUI 2.0.0 (includes TextMeshPro), Input System 1.20.0, Unity Test Framework 1.6.0.

Build targets:

| Target | Purpose | Status |
|---|---|---|
| Windows standalone (64-bit, offline .exe) | Main build | ✅ **v1.6, 2026-10-31:** `Builds/Windows_v1.6/Recreo.exe`, 136.4 MB, 0 errors, 0 warnings, built in 76 s (Mono, Direct3D 12, full-screen window by default); for sending, `Builds/Recreo_v1.6_Windows.zip` (52.7 MB, 200 files in a `Recreo_v1.6` folder, without `Recreo_BurstDebugInformation_DoNotShip`, which Unity says not to ship). Started in a 1280 × 720 window: main menu ("v1.6"), mode choice and Level 1 with the 3D items seen; the player log has no game errors (only Unity's analytics servers unreachable). Made for the developer's lecturer to test. Earlier: ✅ v1.2, 2026-10-11: `Builds/Windows_v1.2/Recreo.exe`, 105.2 MB, 0 errors, 0 warnings, 12-second headless start-up test clean. The v1.1 build is kept in `Builds/Windows/` |
| Web (WebGL) | Beta testing from a link, on computers, phones and tablets; also how Apple (iPhone, iPad, Mac) users play (D16) | ⬜ Settings prepared (gzip with decompression fallback, 1280×720 page); needs Unity's *Web Build Support* module, which is not installed |
| Android (APK) | Native app for Android phones and tablets, installed directly from the APK file (D16) | ⬜ Needs Unity's *Android Build Support* module (with the Android SDK, NDK and OpenJDK). Still to do: lock to landscape, make the Back button act like Pause / Back, check text size on a small phone |

No native Apple build (D16): it would need a Mac, Xcode and a paid Apple Developer account.

### A2. Overall process (GDLC) → Report 4.3.1

The sample report summarises its methodology phases with a process figure. For Recreo this is the
GDLC, with the production iterations below as evidence of the iterative cycle.

| GDLC phase | What happened | Dates | Evidence |
|---|---|---|---|
| Initiation | Game concept, target users, scope (Chapter 1–3) | Proposal semester | Report Ch 1–3 |
| Pre-production | Flowchart, storyboard, level/scoring design, asset list | Proposal semester | Report Ch 3 |
| Production | See iteration log (A3) | from 2026-10-07 | A3 |
| Testing | Alpha (A10), beta (Part B) | Alpha from 2026-10-07 | A10 |
| Release | Windows, Web and Android builds from one project (D16); Web build for beta testing | Windows 2026-10-11 (v1.2) and 2026-10-31 (v1.6, sent to the lecturer); Android test builds 21 and 28 Nov; **the beta builds, Windows and Android, 2026-12-04 (v0.8)**; Web dropped (D77) | A1 |

Semester 6 plan (draft, 2026-10-11; adjust to the faculty's dates when known). Final submission around
**January 2027**.

| Period | Work |
|---|---|
| 11–18 Oct 2026 | Report overhaul, Chapters 1–3 (`REPORT_CHANGES.md`). On 17 Oct the developer also asked for game changes: the main menu, lower bins, and items that appear and disappear (Iterations 7–9) |
| 19 Oct – mid Nov | Install the Web and Android modules; first Web and Android builds; alpha tests on every platform (A10). M1–M4, the harder levels and the placeholder photos were built early, on 11 Oct (v1.2, Iteration 4) |
| Mid Nov – early Dec | Final AI art and sound; developer review of the Malay text and item classifications; retest |
| December | Beta test: 30 adults, RIMMS questionnaire (A11) |
| Late Dec 2026 – Jan 2027 | Chapters 4–6 from this log; final builds; submission |

### A3. Iteration log (GDLC production cycle) → Report 4.3.1

One entry per working session: goal → built → informal test → issues → next.

Version numbers, shown bottom-left on the main menu (read from Player Settings → Version). **Renumbered on 2 Dec 2026 (D87, the developer's mapping):** the game is a beta, so the first number is 0 until the finished game. The old numbers stay in commit messages ("Recreo v1.7"), the tag `v1.8-beta-fallback` and the older entries of this log; read them with this table (v0.1 = v1.0–v1.1, v0.2 = v1.2–v1.3, v0.3 = v1.4–v1.5, v0.4 = v1.6, v0.5 = v1.7, v0.6 = v1.8, v0.7 = the beta).

| Version | Date | What changed | Iteration |
|---|---|---|---|
| **v0.1** (was v1.0) | 2026-10-07 | First playable prototype (children 7–9; organic / inorganic / scheduled waste) | 1 |
| **v0.1** (was v1.1) | 2026-10-11 | Adults 18+, four Malaysian bins, timer, achievements, Malay / English, facts | 2 |
| **v0.2** (was v1.2) | 2026-10-11 | Contamination rate, Recycling Guide, Challenge mode, real-life settings, harder levels | 4 |
| **v0.2** (was v1.3) | 2026-10-17 | New main menu with a mode choice, lower bins, items that appear and disappear (feedback at the bins, names on hover, countdown, streak), item photos, sound effects; on 18 Oct (before the developer's test and commit) a sound slot for every event and Retry Level; on 22 Oct the Level 2 fact from the refined report (D36). Android version code 4 | 7–11 |
| **v0.3** (was v1.4) | 2026-10-29 | Background music; UI animation with a Reduce animations setting (D37); personal bests and rank titles (D38); a contamination meter on each bin (D39); Challenge combo and golden item (D40); nickname and device-only leaderboard (D41); pause menu Restart and Settings (D42); results buttons Menu, Retry, Next (D43); sound sliders (D44). Android version code 5. Committed with the v1.3 work on 29 Oct; builds (step 7) on hold | 12 |
| **v0.3** (was v1.5) | 2026-10-29 | 3D items and bins (D46, D48): spinning items, a timer outline instead of the card and blink, bin lids that open on drag-over; six items swapped (D45); the Blender item pictures; the contamination rate and bin meters removed (D47); golden items last 60 % of the time (D40). Android version code 6. Committed with v1.6 on 3 Nov | 13 |
| **v0.4** (was v1.6) | 2026-10-31 | End Game in the pause menu (D49); the nickname asked on the Challenge end card, Change nickname removed (D50); a skill check quick-time event (D56, replacing the Perfect drop, D51), Mystery items (D52), Freeze with a meter (D53, D57), Rescue a missed item (D54). Android version code 7. Committed on 3 Nov 2026 as "Recreo v1.6" (with v1.5 and Iteration 14's sandbox). Windows build made on 31 Oct for the lecturer (Iteration 17) | 15–17 |
| **v0.5** (was v1.7) | 2026-11-04 | Visual effects for the 3D items and bins (D58): toon shading, studio lighting, sharper pictures, soft shadows; the menu look (D59): UI shadows, backdrop, live 3D menu bins, post-processing; each switchable in the Sandbox; on 4 Nov a toon style dropdown, the main menu visible in Edit Mode, tidy folders (D60); later on 4 Nov the Recreo Pixel Cel style and UI ink (D61), the Freeze liquid meter (D62), bin glows (D63) and full bins (D64); in the evening per-style settings in the Sandbox, the Sharper pictures fix and the full-bin fixes (D65). Android version code 8. Committed and pushed on 4 Nov 2026 as "Recreo v1.7". No build yet | 18–22 |
| **v0.6** (was v1.8) | 2026-11-28 (work from 14 Nov) | The v1.8 UI mockup and the pixel kit (D68), camera moves and the one-scene menu (D69–D70), the move to the Universal Renderer (D71, B0–B2), the cardboard UI (D72), the walkable town and its touch-ups (D76–D80), the tutorial level (D81). Version 1.8 was set with the Iterations 47–49 commit (`7e011c7`); Android version code 9; tag `v1.8-beta-fallback` | 34–60 |
| **v0.7** | 2026-12-02 | **The beta (4 Dec 2026).** Renumbered from 1.8 (D87); the version label in cream stencil text; then this week's features as far as they are built (credits, the logo, the click ripple, cursors, contamination, the tutorial's walk-in area, B3). Android version code 10 | 61– |
| **v0.8** | 2026-12-04 | **The beta builds** (Windows and Android, 4 Dec 2026), the game frozen for the beta: v0.7's features with the tutorial's sky island and the player figure v3 (Iteration 69). Android version code 11 | 70 |

Iteration 3 was planning only, so it has no version.

#### Current status (update at the end of every session)

**As of 2026-12-06, later (no game change):** the docs of 4–6 Dec committed and pushed on top of `8296440` (the developer: "Commit and push"): the beta feedback F1–F7, `NextUpdate.md`'s Start here block (with "If you are not Claude Code" and "Lessons learned", copied from Claude's private memory so other agents can continue), `AGENTS.md`, and the move to Blender 5.2.5. Still left out, as always: the URP settings files, the dynamic font atlases and `Archive/PlayerPrefsBackups/`. Next: the beta fixes, **smallest first** (the developer: "We'll fix smaller stuff first before the big stuff that require alot of work"): F7 → F5 → F2 → F3 → F6 → F4 → F1, one per session, each talked through with the developer before it is built (`NextUpdate.md` Start here → The next task).

**As of 2026-12-06 (no game change):** **Blender 5.2.5 LTS replaces 4.4.3** (the developer: "There's new Blender 5.2, keep in mind we're going to use this now instead of 4.4"). It is installed at `D:\BLENDER 5.2.5\blender.exe`. **Strictly 5.2** (the developer: "We are strictly going to use blender 5.2 now"): 4.4.3, still installed at `D:\BLENDER\`, is not used at all. **All 29 `.blend` files in the project (all saved by 4.4) were opened in 5.2.5, headless and without saving: all open without errors.** Two archived copies of the menu diorama (`Archive/Dioramas_v3`, `_v4`) can't find their bin-logo pictures, because the archive move broke the paths; the current file is complete. How the files look in 5.2 was not checked. The first save in 5.2 converts a file, and Git keeps the 4.4 versions. A headless probe in 5.2.5 found that the calls our Blender scripts use still work (`use_nodes` deprecated with a warning; `BLENDER_EEVEE_NEXT` gone, but the two scripts that set it fall back to `BLENDER_EEVEE`). ⚠️ No full build script has been run in 5.2 yet. The Blender MCP add-on file is in 5.2's add-ons folder; the developer enables it there. Details: `NextUpdate.md` Start here → Tools; `REPORT_CHANGES.md` U153.

**As of 2026-12-04, evening (no game change; Edit Mode tests 413/413):** **Iterations 61–70 (v0.8) committed and pushed** as `8296440` on `renderer-universal`. Left out on purpose, as before: `Assets/Settings/UniversalRP.asset`, `UniversalRenderPipelineGlobalSettings.asset` and the dynamic font atlases (Archivo Bold / ExtraBold / Medium, Saira Stencil One, LiberationSans); `Archive/PlayerPrefsBackups/` stays local. The beta took place on 4 Dec; the developer's feedback, given from memory that evening, is in §B4 (F1–F7), with draft proposals in `NextUpdate.md` 0.000000, to brainstorm with the developer before anything is built. On 5 Dec the hand-over was made readable for any agent: `NextUpdate.md` now opens with a **Start here** block (the project, the state, the next task, the rules in short, the docs checklist, a map of the files, tools and traps), and a short `AGENTS.md` at the project root (the developer: "Yes, add it") points other AI tools (Codex, Cursor, Gemini…) to it, since `CLAUDE.md` is not in Git.

**As of 2026-12-04, about 1 a.m. (Iteration 70; Iterations 61–70 committed on 4 Dec evening as `8296440`; Edit Mode tests 413/413):** **the v0.8 beta builds; the game is frozen for the beta (the developer's choice).** Player Settings → Version **0.8** (was 0.7), Android Bundle Version Code **11** (was 10), `MenuScreens/Screen_MainMenu/MainMenuCanvas/VersionLabel` saved as "v0.8" in MainMenu. Built from the Editor with `BuildPipeline.BuildPlayer`: `Builds/Android_v0.8/Recreo_v0.8.apk` (115 MB, IL2CPP ARM64, package `com.recreo.game`, version code 11, signed with Unity's debug key) and `Builds/Windows_v0.8/Recreo.exe` (the folder 309 MB, Mono, x64). The Editor's build target is now **StandaloneWindows64** (it was Android). The Windows build was started once (windowed, 30 s): it ran; its log had no exceptions, only NavMesh warnings at start-up, D3D12's info-queue note and an offline Unity Cloud request. Its saved progress was backed up before (`Archive/PlayerPrefsBackups/build_prefs_2026-12-04_before_v0.8_check.reg`) and restored after (identical). ⚠️ Not tried: the APK on a phone, walking in either build, the whole game in a build. Next: the beta; afterwards first the skipped `REPORT_CHANGES.md` rows (the developer asked to be reminded; written 4 Dec after the beta, §10.12–10.13), then their choice of the audio update, B3 or other work.

**As of 2026-12-04 (Iteration 69; Iterations 61–69 not committed; Edit Mode tests 413/413):** **the tutorial's sky island (D86), its polish and the player figure v3.** New: `SkyIslandInstaller`, `SkyIslandController`, `SkyIslandView` (Tutorial), `HandheldCamera` (Common), `Editor/SkyIslandTool.cs` (Recreo → Tools → Tutorial → Build sky island), `Art/Shaders/Water.shader`; in the MainMenu scene `Dioramas/SkyIsland` (the Blender model `Diorama_SkyIsland.fbx` with its places, door, sun, wind and player), `MenuScreens/Screen_SkyIsland` and the Cinemachine shot `Shot_SkyIsland`; `Scenes/MainMenu/NavMesh_SkyIsland.asset`; the lessons `Lesson_I1_Walk` and `Lesson_I2_Door`; the materials in `Art/Materials/Dioramas/SkyIsland/`; the Poly Haven textures in `Assets/ThirdParty/PolyHaven/`; `Audio/Ambience/amb_wind_sky_island.wav`. Changed: the first Journey and How to Play's Play the Tutorial open the island first (`JourneyRoute.EnterSkyIsland`), the practice room counts on from it ("3 / 16"), the walkable town's camera wobbles too (DioramaConfig → Handheld camera; off with Reduce animations), the Diorama shader takes normal maps and can draw both sides. The player figure (`PH_Character_Player.fbx`) is v3 (26,560 triangles, 1.62 m; v1 and v2 archived). Seen in Play: the first island build's two lessons (English) and the pond after the waterfall's removal. ⚠️ Not seen in Play: the later polish (pond rocks, pots, crate), the figure v3 walking, Go inside → the practice room at "3 / 16", both Skips, Malay, a phone, Android's cost. PlayerPrefs backups: `Archive/PlayerPrefsBackups/editor_prefs_2026-12-03_before_D86.reg`, `prefs_2026-12-03_pond.reg`. Next: the developer's look; then their choice of the gameplay audio update (§C3), B3 or the beta builds (`NextUpdate.md` 0.00000).

**As of 2026-12-03, evening (Iteration 68; Iterations 61–68 not committed; Edit Mode tests 410/410):** **the bin labels' text drawn smoothly in the pixel look (a fix of D88; no new decision).** Changed: `Art/Shaders/Toon.shader`, `ToonCelInk.shader`, `ToonPixelCel.shader` (a hidden `_RecreoCrisp`: an opaque surface with it on writes alpha 250/255), `PixelSample.shader` (reads the exact texel's alpha; where it is 250/255 the picture is read smoothly, not in blocks; an alpha over 0.97 is drawn as 1), `PlayFieldConfig` → Crisp Bin Labels (on; Sandbox → Items & 3D, under Bin Label Style), `BinView.ApplyLabel` (sets `_RecreoCrisp` on the label face's renderers, together with the Stencil picture when that look is on), the import settings of the eight `Art/Models/Bins/BinLabel_*.png` (mipmaps on, Trilinear, anisotropic 4), `ContentTests` (+1: `TheBinLabels_StayReadable_InThePixelLook`). No scene or prefab changed; `PlayFieldConfig.asset` gained `crispBinLabels: 1`. Seen in Play (Gameplay, Levels 1 and 3, Marker Sticker and Stencil Spray; the switch off brings the blocks back); console: no errors (only the old convex-mesh warning on `Mess_GotongRoyong`). ⚠️ Not seen: Challenge, a phone, the Windows build, the Recreo Toon and Recreo Pixel Cel styles with the mark (Cel + Ink is the selected one). Figures: `Screenshot/bin_labels_crisp_before_after.png` (switch off, on, Stencil Spray), `Screenshot/bin_labels_crisp_level3.png`. Next: the tutorial's walkable area (D86), `NextUpdate.md` 0.00000.

**As of 2026-12-03, morning (Iteration 67; Iterations 61–67 not committed; Edit Mode tests 409/409):** **batch contamination and the Results' collection report (D89).** New: `BinContaminationState` (Model: the steps of dirt, the batch, `Clean` → `BatchLoss`, `BankBatch`, `Soil`), `ContaminationTool` (Recreo → Tools → Contamination → Build (data, text, results card)), `BinContaminationTests` (10). Changed: `LevelData` → Contaminate After (Levels 1/2/3 = 0/3/3); `PlayFieldConfig` → *Bin contamination (D89)* (Grime Color, Max Grime 0.6, Contaminated Glow Color, Contaminated Glow Strength 0.8; Sandbox → Items & 3D); `AudioConfig` → Bin Contaminated / Bin Cleaned (placeholders reused: `lowDown.ogg`, `maximize_004.ogg`); `BinFillController` (dirt per bin, `AddWrong`, `IsContaminated`, the hold cleans a contaminated bin before it empties a full one, `Cleaned`, `TakeContaminatedBatches`); `SortingController` (a contaminated bin refuses first, a wrong drop dirties the bin, a correct sort's points join the batch, contaminated batches forfeited at the level's end); `LevelModel` (`ForfeitBatch`, `Mistakes`); `LevelResult`; `LevelFlowController` (the report's text); `ResultsView` (the report column); `BinView` (`ShowContamination`, the grime tint, one tag, `BinFeedback.Lost`); `ModelGlowView` (a steady murky glow); `GameAudio`; `GameplayEvents` (`BinContaminated`, `BinCleaned`); the tutorial (`TutorialMechanic.Contamination`, goals `BinContaminated` / `BinCleaned`, `TutorialLesson` → Soil Steps / Soil Bin, `TutorialConfig` → Contaminate After 3, `TutorialScoring.Forfeit`, `TutorialController`, `TutorialTool` rows 12–14). Persistent objects: `UI_ResultsPanel` → `Card/Report` (saved inactive: title plate, `Verdict`, `MistakesPanel` with `Row_1`–`Row_6`, `More`), `UI_Bin` → `FullTag` taller (360 × 100 at y 275), the lessons `Lesson_12_DirtyBin`, `Lesson_13_CleanBin` and `Lesson_14_Finish` (moved from `Lesson_12_Finish`), `TutorialConfig`'s list, the three level assets, `AudioConfig`, both string tables; no scene changed. Seen in Play (Gameplay scene, English, drops through `BinView.OnDrop` and the hold's completion called from code): Level 2's dirt, contamination at 3, the refusal, a clean (−10), End Game with a dirty bin (its batch forfeited), the report (verdict, coloured bin names, "+7 more"), the tutorial's lessons 12 → 13 → 14; no console errors. ⚠️ Not seen: Challenge's results after the change (in code the report stays hidden and the card centred), Level 1's report, the "no points lost" verdict on screen, the forfeit at a natural time-out, the "−N" over the bin (seen through the score), the sounds by ear, the Malay text on screen, a real mouse hold, a phone. PlayerPrefs backed up (`Archive/PlayerPrefsBackups/editor_prefs_2026-12-03_before_D89.reg`) and identical after the Play checks (nothing to restore). **For the developer:** play Level 2 or 3 and drop three wrong items on one bin, hold it to clean it, read the report; play Level 1 (the report shows mistakes only); replay the tutorial from How to Play (lessons 12–13); read the Malay text; listen to the two sounds; and confirm or turn back the choices listed in Iteration 67.

**As of 2026-12-03, early morning (Iteration 66; Iterations 61–66 not committed; Edit Mode tests 398/398):** **the bin labels on the 3D bins (D88), and the practice room's cabinet.** Each bin's picture and English name are on the 3D model's label face (`<NAME>_Logo`), in two looks: **Marker Sticker** (`Art/Models/Bins/BinLabel_<NAME>.png`, the model's own picture, so Edit Mode, the stills and the menu town show it) and **Stencil Spray** (`BinLabel_<NAME>_Stencil.png`, used in Play only). `PlayFieldConfig` → Bin Label Style (Sandbox → Items & 3D) picks one, live; `BinView.ApplyLabel` sets the picture through a MaterialPropertyBlock on the label face; `CategoryCatalog` → Bin Label Marker / Bin Label Stencil. Removed: `UI_Bin` → `Body/Logo` with `NameTag/Label`, PlayFieldConfig's *Bin logo and name* settings, the catalog's Bin Logo; the four `BinSticker_*.png` archived in `Archive/2026-12-02_bin_stickers_D67/`. Rebuilt: the play-field bin rigs (Gameplay, Challenge), the four bin stills, the menu town's bins (`Diorama_Menu.blend` → `.fbx`). The practice room's cabinet repainted by `BlenderSource/Dioramas/practice_cabinet_paint.py` (`Diorama_Practice.blend` → `.fbx`). Figma: "Recreo - Bin labels v4", section *Bin labels v7 (in the game)*. Seen in Play in Level 1 (both looks, the switch both ways, no errors); ⚠️ not seen: the menu town's bins and the cabinet in Unity (seen in Blender), a dirty or full bin's label, Challenge, a phone. Funplay's `prepare_editor` failed again (OPERATION_JOURNAL_UNAVAILABLE; it compiled, then could not save its journal); `execute_code` worked. **For the developer:** play Levels 1–2 and Challenge, try both looks in the Sandbox (Items & 3D → Bin label), look at the menu town's bins and the tutorial's cabinet, and say whether the name on the label is big enough. Next: feature 5, contamination + Results verdict. Before it: **As of 2026-12-02, late night (Iteration 65; Iterations 61–65 not committed; Edit Mode tests 398/398):** **the kraft cursor set (D85), and taps behind a litter pile.** `CursorService` (new, on the root of `Resources/Systems.prefab` next to `AudioService`, registered as `ICursorService`) shows five cursors from `Data/Config/CursorConfig.asset` on Windows and in the Editor: Default (ink arrow), Hover (dark green arrow: an interactable button, a town spot, a missed item that can be rescued), Press (a smaller, lighter arrow while the mouse button is held, not while carrying), Grab (an open hand over an item that can be picked up) and Drag (a closed hand while an item is held). The pictures are `Art/UI/Cursors/Cursor_*.png` (48 px, Figma export frames `2028:5158`–`2028:5162`, imported as Texture Type Cursor); `DraggableItemView` tells the service its cursor through `ICursorHint`; `TownController` reports the hover over a spot. Android: nothing changes. CursorConfig → Use In Editor turns them off in the Editor only. Built by Recreo → Tools → UI kit → Cursor set (Systems prefab) (`Editor/CursorTool.cs`). The tap bug: each spot's single 3.6 × 1.9 m box is replaced by four triggers that hug the pile (`TapArea_Pile`, a convex mesh collider made from the pile's mesh), the sign's board and pole (`TapArea_SignBoard`, `TapArea_SignPole`) and the "!" (`Marker/TapArea`); `TownSpotView` → More Tap Areas and `Owns(Collider)`; Recreo → Tools → Town → Fit spot tap areas (MainMenu, open scene) (`Editor/TownTapAreaTool.cs`), also run by Build town. Seen in Play: a click behind the Campus pile walked the player there; the cursor's choice read back on the menu, in the town and in Level 1 (no errors). ⚠️ Not seen: the cursors on screen (the system cursor isn't in screenshots), a high-DPI screen, a rescuable item's arrow, the Windows build. Funplay's `execute_code` works again after the Editor restart. **For the developer:** move the mouse over the menu, the town and a level (pick up and carry an item; Rescue in Level 2), tap behind the piles in the town, and say if the cursors look too small or too big. Next: feature 5, contamination + Results verdict. Before it: **As of 2026-12-02, night (Iteration 64; Iterations 61–64 not committed; Edit Mode tests 396/396):** **the click ripple in the walkable town (D84).** A tap that sends the player walking (`TownPlayerView.WalkTo` succeeds) shows a ripple at the destination: a green ring (#5DBB63, dark ink edge) grows from 0.3 to 1.05 m and fades while four chevrons close in from 0.85 to 0.25 m, in 0.4 s on unscaled time (one PrimeTween value tween; colour and fade by a MaterialPropertyBlock). A spot tap shows it at the spot's stand point. Reduce animations on: no ripple, the sound stays. The tap sound is `Audio/SFX/drop_002.ogg` (Kenney, Interface Sounds, CC0; downloaded with the developer's yes), `AudioConfig` → Town Tap at 0.45 through the new `TownWalkStarted` message and `PlaySfx(clip, volumeScale)`. Saved: prefab `Prefabs/Town/Town_TapRipple`, pool `Dioramas/Diorama_Menu/Town/TapRipples` with four inactive copies, `TownInstaller` → Ripples; textures `Art/Models/Town/TOWN_ClickRing.png`, `TOWN_ClickChevron.png` (from Figma; kept out of `Art/UI` so they get mipmaps), materials `TOWN_ClickRing`, `TOWN_ClickChevron`. Built and rebuilt by Recreo → Tools → Town → Build tap ripples (MainMenu, open scene) (`Editor/TapRippleTool.cs`). Seen in Play on a street tap (no errors); ⚠️ not seen: a spot tap, the sound heard, Reduce animations, the real speed by eye, quick taps, a phone. Funplay's `execute_code` stopped working mid-session (its execution journal could not be read; the Editor tool was run from its menu instead); restarting the Unity Editor should fix it. **For the developer:** walk the town with a mouse and on the phone: tap the street and a spot, listen to the tap, tap quickly, and try Reduce animations. Next: feature 4, the kraft cursor set (D85). Before it: **As of 2026-12-02, end of the day (Iteration 63; Iterations 61–63 not committed; Edit Mode tests 395/395):** **the main menu logo (D83).** `MainMenuCanvas/TitlePlate` is restyled in place as the logo the developer chose from Figma (direction U's marker plate with V's arrows): "Recreo" in **Permanent Marker** (Font Diner, Apache License 2.0; `Assets/ThirdParty/PermanentMarker/`, `Art/Fonts/PermanentMarker SDF.asset`) at 156 pt in ink on the kraft board, tilted −1.5°, a soft drop shadow, two cream tapes (`TapeLeft`, `TapeRight`) and the "this side up" arrows (`Arrows`, `Px_TitleArrows` from Figma) moved up to almost touch the right tape at the developer's word. The whole logo is at 80 % so its right tape clears the "i" button. Permanent Marker is in the credits (`credits.fonts.body`, both languages). Built and rebuilt by Recreo → Tools → UI kit → Main menu logo (MainMenu, open scene) (`Editor/MenuLogoTool.cs`). The Recycling Guide's book icon (`Px_IconBook.png`) has a short bookmark line at its bottom right, almost in line with the cover (the developer's request; original archived in `Archive/2026-12-02_book_icon/`). Seen in Edit Mode and in Play (English, 16:9; no errors); ⚠️ not seen on a 4:3 window or a phone. **For the developer:** look at the logo and the book icon in the game, on a narrow window and on the phone. Next: feature 3, the click ripple (D84). Before it: **As of 2026-12-02, later still (Iteration 62; Iterations 61–62 not committed; Edit Mode tests 394/394):** **the credits (D82).** An "i" button, first in the main menu's top-right icon row (now five buttons, 140 apart), opens `CreditsPanel`, a pop-up card like the mode choice with a scrolling list: an intro, Made by (the developer, supervisor and programme as **placeholders**), 3D models (the two CC BY 4.0 credits in full, the Poly Haven CC0 furniture, everything else made in Blender), fonts, sound and music, code and packages, tools, and a thank-you line. 16 new string keys in both tables (Malay drafts). Built and rebuilt by Recreo → Tools → Credits → Build credits (MainMenu, open scene) (`Editor/CreditsTool.cs`); the icon `Px_IconInfo` exported from Figma. Seen in Play in English (opened by a click, scrolled to the end, closed; no errors); ⚠️ not seen in Malay, with a real wheel or finger drag, or on a phone. **For the developer:** open the credits in both languages, check the Malay drafts, and give the exact names for the three placeholder lines. Funplay's `prepare_editor` fails this session (its operation journal file can't be saved, OPERATION_JOURNAL_UNAVAILABLE); `execute_code` without skip_refresh still refreshes and compiles. Next: feature 2, the main menu logo (D83). Before it: **As of 2026-12-02, later (Iteration 61; not committed; Edit Mode tests 393/393):** the game is **version 0.7** (D87; was 1.8): Player Settings → Version 0.7, Android version code 10, the old numbers mapped as v0.1 = v1.0–v1.1, v0.2 = v1.2–v1.3, v0.3 = v1.4–v1.5, v0.4 = v1.6, v0.5 = v1.7, v0.6 = v1.8, v0.7 = the beta. The main menu's version label is cream Saira Stencil One with an ink outline at the bottom left (no box). Seen in the Game view in Edit Mode; ⚠️ not seen in Play or on a phone. **For the developer:** look at the bottom-left corner of the main menu. Next: feature 1, credits (D82). Before it: **As of 2026-12-02 (no game change):** Iterations 53–60 are **committed and pushed as `1690fb3`** on `renderer-universal` (the URP settings and the four font atlases left out on purpose, as before). The developer chose the next features and their order on 2 Dec and asked for **one feature per session**, with the markdown files updated as soon as each is done: credits behind an info button (D82), the main menu logo (D83), a click ripple (D84), a kraft cursor set (D85), contamination + Results verdict, the tutorial's walkable area (D86), then B3. The plan, the Figma node IDs and the build notes: `NextUpdate.md` 0.00000. The Figma pieces (info icon, five cursors, ripple ring and chevron, the logo) are drawn but not yet checked by eye or exported. Blender was not connected on 2 Dec. Before it: **As of 2026-12-01, evening, after Iteration 60 (Iterations 53–60 NOT committed at the time; 393/393):** the tutorial's pointing hand is now a cardboard cursor with a tap ring, and the Freeze button (levels and Challenge) is the kit's kraft card with icy liquid and an ink snowflake, both designed in Figma beside direction V (Iteration 60). **For the developer:** look at both in play (a level's Freeze charging, ready and running; Challenge). Before it: **As of 2026-12-01, after Iteration 59 (branch `renderer-universal`; Iterations 53–59 NOT committed; Edit Mode tests 393/393).** Iteration 59, D81: **the tutorial level.** The first Journey on a device opens a practice room (Gameplay scene, its own small Blender room with a cabinet and shelves from Poly Haven, CC0) and plays 12 lessons, one per mechanic; the bins arrive one by one (PrimeTween); a pointing hand and a speech bubble guide each step; a lesson whose items are gone before its goal starts again (a few times at most); the last lesson opens the room's door, and walking through it unlocks the 11th achievement ("Sedia Mengasing / Ready to Sort") and opens the walkable town. Skip (or End Game) leaves without the achievement. The score is shown, never saved; practice sorts unlock no achievement and no Recycling Guide card. How to Play has a "Main Tutorial / Play the Tutorial" button. **For the developer:** play the whole tutorial once from Journey (your progress was restored after Claude's test, so it will run), both languages; review the 35 Malay drafts; say whether the room and the hand look right (the hand is a placeholder, `PH_TutorialHand`). Before it: **As of 2026-11-30, late evening, after Iteration 58 (branch `renderer-universal`; Iterations 53–58 NOT committed; Iteration 58: the menu town's bicycle from Sketchfab ("Old red bicycle" by patrakeevasveta, CC BY 4.0: a credit is needed, like purepoly's trees); Iteration 57: the hedge along the walkable town's kerb rebuilt as a clipped Ixora hedge in concrete planters, the bollards clear of it; Edit Mode tests 375/375; the developer tests it).** Before that: **as of 2026-11-30, after Iteration 56 (branch `renderer-universal`; Iterations 53–56 NOT committed; Iteration 56, D80: the menu town's everyday clutter, rubbish bits that tidy with each spot, kopitiam steam, the Recycling Corner at the hedge kerb; Edit Mode tests 375/375; the developer tests it).** Before that: **as of 2026-11-28, late evening, after Iteration 55 (branch `renderer-universal`; Iterations 53–55 NOT committed; Iteration 55: the bus-stop sign clear of the roof and on its pole, the spot rings removed, an image slot for the bus-stop poster in Sandbox → Town; Iteration 54: the menu town's scooters, bins, pots, stools and boxes made less regular, D79; bins v4 (lids like the photos, baked grime, detailed full bins, the Figma labels) and the town's polish (D79); the developer tests it).** Before that: **as of 2026-11-28, after Iteration 52. Iterations 47–49 and version 1.8 committed (`7e011c7`, `4c67958`, tag `v1.8-beta-fallback`, a backup APK built); Iteration 50 committed and pushed on 28 Nov; Iterations 51–52 committed as `7d6b6fd` and pushed on 28 Nov (the URP settings and the font atlases left out on purpose, `NextUpdate.md` 0.0). The beta test is on Friday 4 Dec 2026; the week plan is `NextUpdate.md` section 0.**

- **Iteration 70 (4 Dec, not committed; Edit Mode tests 413/413; the Windows build started and ran; ⚠️ the APK not on a phone): the v0.8 beta builds, Windows and Android; the game frozen for the beta.** Write-up: Iteration 70 below; how to build: `GAME_SYSTEMS.md` §10.6.
- **Iteration 69 (3–4 Dec, not committed; Edit Mode tests 413/413; seen in Play: the island's two lessons in its first build, the pond; ⚠️ the later polish, figure v3 walking, Go inside → the practice room, both Skips, Malay, a phone): the tutorial's sky island (D86), its polish and the player figure v3.** Write-up: Iteration 69 below; how it works: `GAME_SYSTEMS.md` §5.32.
- **Iteration 68 (3 Dec, not committed; Edit Mode tests 410/410; seen in Play in Levels 1 and 3, both looks; ⚠️ Challenge, a phone, the other two Recreo styles): the bin labels' text drawn smoothly in the pixel look (a fix of D88).** Write-up: Iteration 68 below; how it works: `GAME_SYSTEMS.md` §5.9 (*Crisp bin labels*) and §5.25.
- **Iteration 67 (3 Dec, not committed; Edit Mode tests 409/409; seen in Play in Level 2 and the tutorial; ⚠️ Challenge, Level 1's report, the sounds, Malay, a phone): batch contamination and the Results' collection report (D89).** Write-up: Iteration 67 below; how it works: `GAME_SYSTEMS.md` §5.31 (the report: §5.12; the lessons: §5.30).
- **Iteration 66 (2–3 Dec, not committed; Edit Mode tests 398/398; seen in Play in Level 1; ⚠️ the menu town's bins and the cabinet seen in Blender only, dirty/full bins, Challenge, a phone): the bin labels on the 3D bins in two looks (D88), and the practice room's cabinet repainted.** Write-up: Iteration 66 below; how it works: `GAME_SYSTEMS.md` §5.9 (*The bin labels on the 3D bins, in two looks*) and §5.30 (the cabinet).
- **Iteration 65 (2 Dec, not committed; Edit Mode tests 398/398; seen in Play: the walk behind a pile and the cursor's choice; ⚠️ the cursors on screen, high-DPI, the Windows build): the kraft cursor set (D85) and taps behind a litter pile.** Write-up: Iteration 65 below; how it works: `GAME_SYSTEMS.md` §10.18 (the tap areas: §10.14).
- **Iteration 64 (2 Dec, not committed; Edit Mode tests 396/396; seen in Play on a street tap; ⚠️ spot tap, sound, Reduce animations, phone): the click ripple in the walkable town (D84) and its tap sound.** Write-up: Iteration 64 below; how it works: `GAME_SYSTEMS.md` §10.17.
- **Iteration 63 (2 Dec, not committed; Edit Mode tests 395/395; seen in Edit Mode and in Play in English at 16:9; ⚠️ 4:3, phone): the main menu logo (D83) and the book icon's bookmark line.** Write-up: Iteration 63 below; how it works: `GAME_SYSTEMS.md` §10.16.
- **Iteration 62 (2 Dec, not committed; Edit Mode tests 394/394; seen in Play in English by clicks on the real UI; ⚠️ Malay, real wheel/drag, phone): the credits behind an "i" button (D82).** Write-up: Iteration 62 below; how it works: `GAME_SYSTEMS.md` §10.15.
- **Iteration 61 (2 Dec, not committed; 393/393; seen in the Game view in Edit Mode): version 0.7 and the cream stencil version label (D87).** Write-up: Iteration 61 below.
- **Iteration 59 (1 Dec, not committed; Edit Mode tests 393/393; checked in Play from code: lessons 1–5 by real drags, then the door lesson, the door into the town, Skip from How to Play; ⚠️ lessons 6–11 not played through, the developer tests them): the tutorial level (D81).** Write-up: Iteration 59 below; how it works: `GAME_SYSTEMS.md` §5.30.
- **Iteration 58 (30 Nov, not committed; Edit Mode tests 375/375; asset-qa clean; seen in Blender and the Scene view, ⚠️ not in Play): the menu town's bicycle from Sketchfab.** "Old red bicycle" by patrakeevasveta (CC BY 4.0), its colours baked into vertex colours, real spokes instead of painted discs, flipped and coplanar parts fixed, the loose mudguard attached, a kickstand added; where the old one stood. **For the developer:** look at it from the walking camera and the main menu; decide where the CC BY credits (purepoly, patrakeevasveta) go in the game.
- **Iteration 57 (30 Nov, not committed; Edit Mode tests 375/375; asset-qa clean; seen in Blender and the Scene view, ⚠️ not in Play): the hedge rebuilt, the bollards clear of it.** A clipped Ixora hedge (leaf clumps, 228 flower heads of small four-petal florets on leaf rosettes) in weathered concrete planters with soil; the bollards turned with domed tops and moved onto the verge between the kerb and the planters. **For the developer:** walk along the kerb by the Recycling Corner and look at the hedge and bollards. The bicycle followed in Iteration 58.
- **Iteration 56 (30 Nov, not committed; Edit Mode tests 375/375; checked piece by piece in Blender and seen in Unity's Scene view, ⚠️ not in Play): everyday clutter, tidying rubbish, kopitiam steam, the Recycling Corner at the hedge kerb (D80).** Lived-in things in the menu town (the kopitiam's A-frame menu board, stacked chairs, bottle crates, gas cylinder; a tap with a coiled hose and a pail; a penyapu lidi and dustpan; a helmet on a scooter); flattened cardboard, newspaper bundles, cans, bottles and flyers round each spot, under its Mess so they vanish with its litter; steam rising from the two kopi cups (a particle system); the drop-off cage turned round against the hedge kerb with the Challenge spot beside it. **For the developer:** walk the town (the kopitiam, the hose corner by Shop 4, the broom by Shop 5, the new Recycling Corner, each spot before and after cleaning it); look at the steam in the main menu and the town.
- **Iteration 55 (28 Nov, late evening, not committed; Edit Mode tests 375/375; seen in Edit Mode): the bus-stop sign, no spot rings, a poster image slot (D79).** **For the developer:** drop an image on Recreo → Sandbox → Town → *Campus Bus Stop: the poster on the bus shelter*.
- **Iteration 54 (28 Nov, late evening, not committed; Edit Mode tests 375/375; checked in Blender): the menu town's natural disorder (D79).** Scooters, bins, potted plants, stools, tables, drop-off boxes, shrubs, the bicycle and the parked cars each turned and nudged a little (seeded, nothing made to clip or float), so the street looks lived in, not lined up. **For the developer:** look at the main menu's town and walk past the kopitiam and the bins. **Next (chosen by the developer):** everyday clutter to make the town more alive (`NextUpdate.md` 0.0a).
- **Iteration 53 (28 Nov, late evening, not committed; Edit Mode tests 375/375; seen in Edit Mode and Blender, not in Play): bins v4 and the town's polish (D79).** The bins' lids like the developer's photos in the body's colour, baked grime, full bins with detailed rubbish under a 30° lid, wordless labels designed in Figma; the town's kerb, pillars, floors, poles, awnings, chairs and bus shelter connected, the litter resting on the real floor (no bag through another), grass beds under the trees, no cones or tape, the player on the paving (NavMesh height mesh), a fixed bubble tea, and the border fog closer and tunable in Recreo → Sandbox → Town. **For the developer:** play a level to a full bin (Level 2+), walk the town (the piles, the House's step, a locked spot, both street ends), tune the fog in the Sandbox's Town tab.
- **Iteration 52 (28 Nov, committed and pushed, `7d6b6fd`; Edit Mode tests 375/375; checked in Play from code): a landmark at each town spot** (D78): a bus shelter with a recycling poster and a bus-stop sign, a shophouse dressed as a home (door, grille gate, shoes, laundry rack), a gotong-royong khemah with table, cooler and chairs, a green recycling drop-off cage; each an obstacle on the walking area; the House's sign moved out from under the awnings. **For the developer:** look at each landmark while walking.
- **Iteration 51 (28 Nov, committed and pushed with 52; Edit Mode tests 375/375; checked in Play from code): D78, the walkable town's touch-up.** A higher, wider walking camera that looks ahead; finding aids (rings, a bobbing "!", a dotted path to the next spot, barrier tape on locked spots, bigger signs named in Edit Mode, the hint on a kraft chip); the world closed off (a kerb, verge and hedge behind the walking area, three more shophouses at each end of the row, border fog, trees and grass from the purepoly forest pack, CC BY 4.0); in the menu town the four bins grouped under the recycling sign, the right-hand scooters removed and the paving grid completed. **For the developer:** play the town (walk to each end, the path, a locked spot), say whether the rings, signs and fog look right, and choose where the CC BY credit goes in the game.
- **Iteration 50 (28 Nov, committed and pushed; Edit Mode tests 374/374; the developer played the town; the return from a level checked in Play from code): D76, the walkable town, and D77, the beta scope.** Journey opens the menu town as a screen: tap to walk, four spots with litter piles that lead into the levels and turn clean (messy → clean). New player figure and litter models (Blender, vertex-colour grime, game copies reduced to 180k triangles), the Diorama shader's See-through mode, `Editor/TownTool.cs`, AI Navigation package, 14 strings (Malay drafts). **For the developer:** play Journey from the menu (walk, the spot card, Level 1, back to the town), review the Malay, say how the litter and the figure look in the game.
**As of 2026-11-23, after Iteration 48 (on the branch `renderer-universal`; Iterations 47–48 not committed; v1.7 committed and pushed on 4 Nov; Iterations 23–33 committed and pushed on 14 Nov; Iterations 34–43 committed on 21 Nov as `be8679e`, pushed by the developer). v1.8 is in progress: `NextUpdate.md` section 7. v1.4's steps 7–8 (builds, final logs) are on hold.**

- **Iteration 49 (23 Nov, not committed): D72, the Recycling Guide as in the mockup.** Bin tabs, a 6 × 2 grid,
  locked cards as a circle and "?", a pop-up card with each item's new description and the developer's editable note
  (string tables), no count line; every screen's Back button a small arrow button. Then the same day: flat items on
  one baseline, the Figma trophy, the item pictures filmed in the toon style, and those pictures no longer cropped
  (each sprite now covers the whole picture). 366 / 366 tests; seen in Play in English. **For the developer:** review
  the Malay descriptions and notes, edit the notes, check a locked card.
- **Iteration 48 (23 Nov, not committed): D72, the cardboard UI (Figma direction V) on every screen.** Redrawn kit
  sprites (dashed cut lines, drawn Tiled), Archivo and Saira Stencil One, green / blue / red / kraft buttons, stencil
  titles on plates (also on the Pause, Results and nickname cards), kraft chips under the HUD's score, timer and
  level, the main menu's title lowered below the icon buttons; the chalkboard skill check kept. 365 / 365 tests; seen
  in Play in English. **For the developer:** every screen in Malay, Challenge (hearts), the nickname card, a phone.
- **Iteration 47 (23 Nov, not committed): How to Play the same size as Play** (the supervisor's request), and the
  Figma redesign, directions L–V; the developer picked V.
- **Iteration 46 (21 Nov, branch `renderer-universal`, committed and pushed 23 Nov): D71 phase B2, the main menu over the live 3D town.** The town's camera draws to the screen every frame with the menu's camera stacked on top; no town picture; Depth of Field for the tilt-shift; a Calm Volume for the side screens' blur and wash. 365 / 365 tests; seen in Play from code. **For the developer:** every icon button and Back with the mouse, Reduce animations on, dioramas off in the Sandbox, a 19.5:9 window; tune the blur in Sandbox → Visual Effects (bottom).
- **Iteration 45 (21 Nov, branch `renderer-universal`, committed `337e22f`): D71 phase B1, measuring.** In the Editor one draw of the menu town costs ≈ 3.5 ms GPU + 0.9 ms CPU (RTX 2050 laptop). A test scene `Scenes/Tests/B1_TownLive.unity` (the town drawn to the screen every frame) built as an Android development build, `Builds/B1_Android/Recreo_B1_TownLive.apk`. **The developer's phone:** about 30 fps (Unity's mobile cap; the game sets no target frame rate), ≈ 5 ms CPU and ≈ 5 ms GPU a frame with the town drawn every frame: fine, no fallback needed. Next: B2.
- **Iteration 44 (21 Nov, branch `renderer-universal`, committed `6c52fc1`): D71 phase B0, the main cameras on a Universal Renderer.** New `RendererMain` at index 0 of `UniversalRP.asset` instead of the 2D Renderer; the four Global Light 2D removed; `Renderer2D` archived. Before/after pictures compared in Edit Mode; 364 / 364 tests; **the developer played it on 21 Nov: "Looks the same".** Next: B1 (measure).
- **21 Nov: Iterations 34–43 committed as `be8679e`** ("Recreo v1.8 (part 1): pixel UI kit, menu camera moves, menu screens in one scene"); **the developer pushes it themselves**. With it: `__pycache__/` and `*.pyc` in `.gitignore`, the old cache files and the seven `.blend1` backups out of the repo (both still on disk). Next: the questions in `NextUpdate.md` 8.4, then phase B0.
- **21 Nov: hand-over to a new chat (no project change).** The developer's next steps: commit and push Iterations 34–43, then move from the 2D Renderer to the Universal Renderer (planned D71); **they chose stage B**, the 3D world drawn directly by the main camera. `NextUpdate.md` section 0 has the commit checks, section 8 the findings, the phases B0–B7 (8.5) and the questions to ask first (8.4). No problem reported with Iteration 43 since 14 Nov.

- **Iteration 43 (14 Nov, not committed; seen in Play from code): D70, the menu's five screens in one scene.** No
  loading between the main menu and its four screens any more (worst frame 13–36 ms); the four old scenes archived.
  **For the developer:** each icon button and Back with the mouse; Reduce animations on; a level's Menu button; edit a
  screen with Recreo → Tools → Menu screens → Preview.
- **Iteration 42 (14 Nov, not committed): load first, fly after.** The stutter after the flight was the scene switch's
  long frame (about 0.4 s in the Editor); it now falls on the still picture after the buttons fade, and the next
  screen does the flight. **For the developer:** check by eye; say if the short pause after the click bothers them (the
  full fix is a persistent town scene with the screens loaded on top, a bigger change).
- **Iteration 41 (14 Nov, not committed): a smooth entrance after a move.** The next screen's elements fade in while
  rising into place one after another; style, curve, time, stagger, rise, grow and delay in Sandbox → Visual Effects →
  `DioramaConfig` → *Menu screen entrance after a move*; flight time = Move Seconds. **For the developer:** try the
  styles and curves and pick one.
- **Iteration 40 (14 Nov, not committed): the blank light-blue screen during a move (the developer's test), fixed.**
  The town picture now sits on its own `BackgroundCanvas` behind the UI, because Unity stops drawing a canvas whose
  root CanvasGroup is at 0. Seen in Play from code; **the developer retests the moves.**
- **Iteration 39 (14 Nov, not committed; seen in Play from code): D69, camera moves between the menu screens (V2
  done).** Recycling Guide, Achievements, Leaderboard and Settings show the town from their own spots; the camera
  flies there and back with Cinemachine, without the fade to black; their background is blurred and washed light.
  362 / 362 tests. **For the developer to check:** each icon button and Back with a real mouse; how the flight feels
  (Sandbox → Visual Effects → `DioramaConfig` → Move Seconds, Screen Blur, Screen Wash); the short pause before the
  next screen's buttons appear (about 1.7 s in the Editor; check in a build); Reduce animations on (every screen should
  fade as before).

- **Iteration 38 (14 Nov, not committed; seen in Edit Mode, not in Play): the drop-off's boxes and the shop awnings
  fixed from the developer's screenshots.** Hollow open boxes with paper inside; curved striped awnings under the shop
  signs, fixed to the pillars; the signs now meet the cornice. 440,169 triangles. **For the developer to check:** the
  boxes and awnings close up (Diorama Viewer) and in the game; whether the lanterns hidden behind the awnings in the
  main menu's view should hang lower.

- **Iteration 37 (14 Nov, not committed; seen in Edit Mode, not in Play): the main menu town reworked for the four
  camera shots (V2).** Potted plants, the kopitiam's open front, a real-sized recycling drop-off, a park bench and
  four fuller street trees; 427,745 triangles (limit about 450k). The four shot cameras are saved in the .blend and
  the FBX. 353 / 353 tests. **For the developer to check:** the main menu's town in the game (the trees, the bench,
  the drop-off); the four shots are seen in the game once the rest of V2 is built.

- **Iteration 36 (14 Nov, not committed; seen in Edit Mode, not in Play): D68, the pixel UI kit on every screen.**
  Direction H everywhere (pixel boxes and icons, Pixelify Sans and Press Start 2P), every title on a cardboard plate,
  the skill check as a compact chalkboard card with the multiplier in its ring, Challenge's lives as hearts. Commands in
  Recreo → Tools → UI kit; how it works: `GAME_SYSTEMS.md` §10.11. 353 / 353 tests. **For the developer to check:**
  every screen and pop-up in the game, the skill check (a token in a level, a full bin's check), a life lost in
  Challenge, both languages, and whether the soft shadows and UI ink (Sandbox → Menu Look) still suit the pixel look.

- **Iteration 34 (14 Nov, not committed): the phone preset switch; the UI mockup.** Web and Android now use the PC
  look; Sandbox → Visual Effects → `DioramaConfig` → **Web And Android Use PC Look** switches the lighter preset back
  on if a phone lags. The v1.8 UI mockup (V1) is in Figma: https://www.figma.com/design/gkltyihLhYdBZ1I8FlKvZn (A
  Sticker, B Shop signboard, C Bold toon). New command Recreo → Tools → Save diorama pictures (open scene). 352 / 352
  tests. **Iteration 35 (same day):** eight more directions (D to K) and the skill check redesigned in all eleven, in
  the same Figma file; G's Achievements rows still run off the bottom (Figma's call limit stopped the fix).
  **Chosen:** H · Piksel, with G's chalkboard for the skill check and F's cardboard for the game title, all in the
  pixel fonts (`NextUpdate.md` V6).

- **Iteration 33 (14 Nov): the v1.8 plan; the work so far committed and pushed.** Nothing in the game changed. The
  plan and the developer's answers: `NextUpdate.md` section 7 (V1 2D UI mockup in Figma, V2 camera moves between the
  menu screens, V3 classroom diorama, V4 tutorial level, V5 How to Play as lessons, V6 the UI kit and hearts for
  lives). Waiting for the developer: the four open questions there; then V1.

- **Version:** v1.7 (Player Settings → Version 1.7, Android version code 8; set 4 Nov 2026, with the main menu's saved version text). Chapter 3's wireframes
  come from v1.3 screenshots.
- **Git:** "Recreo v1.4" (`aa737ee`) committed and pushed on 29 Oct 2026 at the developer's request (Iterations 7–12).
  **"Recreo v1.6" committed on 3 Nov 2026** at the developer's request, with v1.5 (Iteration 13), the sandbox
  (Iteration 14) and v1.6 (Iterations 15–17); the developer pushes it themselves. The `Archive/` folder at the project
  root (outside `Assets`: the archived item assets, photos and contamination scripts) went into that commit as a
  backup. **Pushed to GitHub on 3 Nov 2026 at the developer's request** (`aa737ee..9b8d1ea`). **"Recreo v1.7" committed
  and pushed on 4 Nov 2026** at the developer's request (Iterations 18–22, D58–D65, with the folder moves to `Archive/`
  and `BlenderSource/`; Claude pushed it this time, as asked). **Iterations 23–33 committed and pushed on 14 Nov 2026**
  at the developer's request, before v1.8 ("commit and push this version to github first just incase something
  breaks"; Claude pushed it). Don't commit or push later work until the developer says so.
- **Iteration 32 (13 Nov, not committed; seen in Edit Mode, not in Play): the logo sticker redesigned in Figma; the
  Diorama Viewer.**
  - The sticker of Iteration 31 (below) looked "horrible" to the developer in Play. It is now a white rounded card
    with the pictogram and a name band, after their two reference pictures, drawn in Figma. `UI_Bin` →
    `Body/Logo/NameTag` writes the bin's name on the band. Settings (Sandbox → Items & 3D → *Bin logo and name*): Bin
    Logo Sticker, **Bin Logo Size** (128), Bin Logo Offset, Bin Name Tags (on). Bin Name Offset is gone.
  - The label on the 3D bins is hidden while the sticker shows (also in the saved rigs, so Edit Mode matches).
  - **Recreo → Diorama Viewer**: choose the same command again, or close its tab, to close it.
  - 351 / 351 tests. **For the developer to check:** the stickers in Levels 1–3 and Challenge, the names in both
    languages, a drop and a hold on a sticker; the viewer (drag to turn, right or middle drag to move, wheel to zoom).
- **Iteration 31 (13 Nov, not committed; seen in Edit Mode, not in Play): D67, a big logo sticker on each bin.**
  The developer: "Make the logo big enough and clear enough for player to recognize what bin is it, add a setting for
  me to adjust the size if possible." Each play-field bin (`UI_Bin` → `Body/Logo`) shows its logo picture as a sticker
  about 156 units square on its front; the white name tag is off. Settings: Recreo → Sandbox → **Items & 3D** →
  *Bin logo and name (D67)*: Bin Logo Sticker, **Bin Logo Size**, Bin Logo Offset, Bin Name Tags, Bin Name Offset; they
  apply at once in Play. 351 / 351 tests. **For the developer to check:** the stickers in Levels 1–3 and Challenge
  (size, and that a drop on the sticker still goes into the bin), with a lid opening, on a dirty and a full bin.
- **Iteration 30 (13 Nov, not committed): the bin stills rendered again; a menu command for it.** Recreo → Tools →
  **Render bin still pictures** (open Gameplay, Challenge or MainMenu first) overwrites the four
  `Art/Bins/Bin_<Category>.png` from the bin models, lid shut, in the selected toon style. Run it after a bin model or
  a logo changes. `NextUpdate.md` task 1 is done. 350 / 350 tests. **Waiting for the developer:** what to do with the
  bin's name tag, which covers the logo in the levels (Open threads). From their test on 13 Nov: the fan is fine.
- **Iteration 29 (10 Nov, not committed; NOT Play-tested): clearer bin logos, the menu's floating parts, a smoother
  fan.**
  - Built: the four logo pictures redrawn (`BinLogo_<NAME>.png`; a ribbed water bottle and a drink can; a long-necked
    bottle and a jar with shine streaks; a tied bag and an apple core; bigger recycling arrows), also on the bins in
    the menu background; a contact sheet of the 12 bins (`BlenderSource/Recreo3DAssets/Renders/Bins_v3/`); the menu's
    81 floating parts connected and its shop canopies fixed to their signs; each diorama's look has **Refresh Boost**
    (Kitchen 2: drawn 20 times a second on PC, 10 on Web/Android).
  - Checked by Claude: 349 / 349 Edit Mode tests, console without errors, the kit's reports in Blender, one look
    through the menu's camera. Nothing in Play.
  - The four bin still pictures were left with the first logos that day (a script that writes files was refused by
    the session's permission check); done on 13 Nov with a menu command (Iteration 30).
  - Add to the developer's test list: the logos on the bins in a level and on the menu (can each bin be told apart at
    a glance?), the menu's shophouses (canopies, lanterns on their cords), the fan's smoothness in Level 2.
- **Iteration 28 (10 Nov, not committed; NOT Play-tested, the developer tests it): scenery fixes, bins v3, ink
  fix.**
  - Built: the faults circled in the developer's seven screenshots (`Screenshot/`) fixed in Blender and all four
    dioramas exported again; the kitchen's fan spins (Sandbox → Visual Effects → `DioramaConfig` → Motion → Fan
    Speed) and its picture frame takes any image (the *Kitchen: the picture in the frame* drop box above `DioramaConfig`, with Zoom and
    Offset); bins v3 (logo image, polish, dirty, full); Ink Depth Push in the Cel + Ink and Pixel Cel shaders
    (Sandbox → Visual Effects → *Selected style settings*).
  - Checked by Claude: 347 / 347 Edit Mode tests, console without errors, the kit's reports in Blender, the bin logo
    and hinge and the item ink in Edit Mode pictures. Nothing in Play.
  - **The developer's test list:**
    1. Main menu: street trees clear of the kerb in tree pits, the new recycling sign, smaller lanterns, the v3 bins
       in the background and the four live menu bins with their logos.
    2. Level 1: the raised walkway, the entrance palms in their beds, the grass fading out with no hard edge, the
       decoration round the faculty.
    3. Level 2: the fan turning (and still with Reduce animations), paired cabinet handles, no white sack, the wok,
       a picture dropped into the frame (a wide and a tall image).
    4. Level 3: the playground and its slide, brooms and rakes leaning or lying, the bags, leaf piles, wheelbarrow and
       banner, the decoration round the houses.
    5. Bins in Levels 2–3 and Challenge: the logo above the name tag, the dirty version as the bin fills, the full
       version with its lid ajar when full, clean again after emptying; lids still open on drag-over.
    6. Items: no black spot on the sardine tin and the coffee jar (or any other) in the selected toon style.
  - If something looks wrong: Ink Depth Push 0 gives the old outline back; Fan Speed 0 stops the fan; clearing the
    picture shows the painted landscape again. `GAME_SYSTEMS.md` §5.29 and §5.9.
- **Iteration 27 (8 Nov, not committed): D66 continued:** detailed props built from real parts (scooters, bicycles,
  cars, chairs, 30-odd kitchen items, each checked close up), placed on the ground and checked for clipping and
  floating; the kitchen rebuilt at real size; the campus flags now Melaka, Malaysia and Sabah. Waiting for the
  developer's review; then the bin logos.
- **Iteration 26 (8 Nov, not committed): D66 continued:** sharper diorama pictures (preset resolution and
  anti-aliasing), per-diorama look settings in the Sandbox, the main menu's bins inside its diorama, no visible edges
  (the kitchen closed in), more detail. Waiting for the developer's review; then the bin logos.
- **Iteration 25 (8 Nov, not committed): D66 continued, the three level dioramas** (Gameplay → `Dioramas/Diorama_Campus`,
  `Diorama_Kitchen`, `Diorama_GotongRoyong`; `SceneryView` switches them per level), per-diorama fog in the Sandbox,
  no overlapping faces, more detail. Bin logos not done yet. `GAME_SYSTEMS.md` §5.29.
- **Iteration 24 (8 Nov, not committed): D66, the main menu's 3D diorama** (`MainMenu` → `Dioramas/Diorama_Menu`,
  `MainMenuCanvas/Diorama`; Recreo → Tools → Rebuild diorama rigs (open scene); settings in Sandbox → Visual Effects →
  `DioramaConfig`). Level dioramas not built yet. `GAME_SYSTEMS.md` §5.29.
- **Iteration 23 (8 Nov, not committed):** the editor-first fixes: bin rigs in Gameplay and Challenge
  (`ModelStage/BinRigs`, `RT_PlayBin_*`, Recreo → Tools → Rebuild play field bin rigs), `HUD/FreezeButton` saved on,
  Level 1's background saved on Gameplay's scenery, `UI_GuideCard`'s `CanvasGroup`. `GAME_SYSTEMS.md` §5.9. Also not
  committed: the developer's own Funplay MCP update to 0.7.5 (`Packages/manifest.json`, `packages-lock.json`).
- **Unit tests:** **362 / 362** Edit Mode tests passed on 2026-11-14 after Iteration 43 (the old navigation and per-scene checks replaced); 367 / 367 after Iteration 41 (+5 `MenuEntranceTests`); 362 / 362 after Iteration 39 (+4 `MenuNavigationTests`, +5 content checks); 353 / 353 after Iteration 37 (no new tests) and after Iteration 36 (+1 `PixelUiKit_FontsAndSkillCheckAreWired`); 352 / 352 the same day after Iteration 34 (`DioramaConfigTests`: the Web/Android preset test became two); 351 / 351 on 2026-11-13 after Iteration 31 (+1 content check); 350 / 350 the same day after Iteration 30 (+1 content check); 349 / 349 on 2026-11-10 after Iteration 29 (+2 `DioramaConfigTests`); 347 / 347 the same day after Iteration 28 (+5 `DioramaConfigTests` cases, +1 content check); 341 / 341 on 2026-11-08 after Iteration 27 (and after Iteration 26); 340 / 340 after Iteration 25 (+6 `DioramaConfigTests`, +4 content checks); 330 / 330 after Iteration 24 (+3 `DioramaConfigTests`, +1 content check); 326 after Iteration 23.
  Before that, 323 / 323 on 2026-11-04 after Iteration 22 (Iteration 21 added
  `BinFillTests` (6) and five content cases; Iteration 22 changed two of them for the new capacities and added a check
  that misses don't fill bins).
- **Iteration 22 (D65, in v1.7, tested):** Sandbox → Visual Effects → *Selected style settings* (the picked style's
  Pixel Size and shader values, live in Play); Pixel Cel Pixel Size 2; the pixel blocks and ink keep their size with
  Sharper pictures; full bins: emptied between levels, only sorts fill them (`PlayFieldConfig` → Misses Fill Bins,
  off), capacities 0 / 4 / 6 and Challenge 8. `GAME_SYSTEMS.md` §5.25 and §5.28.
- **Iteration 21 (D61–D64, in v1.7; tested with Iteration 22):** Recreo Pixel Cel is the default toon style (Sandbox → Visual
  Effects; Pixel Size on the style), UI ink outlines (Sandbox → Menu Look → UI ink), the Freeze liquid meter
  (`PlayFieldConfig` → Freeze meter look), the bin glows (→ Bin feedback) and full bins (→ Full bins; each level's Bin
  Capacity, and Challenge's). `GAME_SYSTEMS.md` §5.25–§5.28.
- **Toon styles (D60, in v1.7):** Recreo → Sandbox → Visual Effects → Selected Style (Recreo Toon, Recreo Cel + Ink,
  Unity Toon Shader, NiloCat Toon Lit, DELTation Toon, None); templates in `Art/Materials/ToonStyles/`; third-party
  sources and licences in `Assets/ThirdParty/`. The main menu's 3D bins are permanent rigs (Recreo → Tools → Rebuild main
  menu bin rigs after a bin FBX changes). `GAME_SYSTEMS.md` §5.24.1 and §10.10.
- **Visual effects (D58, in v1.7):** toon shading, studio lighting, sharper pictures and soft shadows on the 3D
  items and bins, all on, each switchable in Recreo → Sandbox → Visual Effects (`VisualEffectsConfig.asset`).
  `GAME_SYSTEMS.md` §5.24 explains them.
- **Menu look (D59, in v1.7):** soft UI shadows, a backdrop (vignette and gradient), live 3D menu bins and
  post-processing on the six menu screens, each switchable in Recreo → Sandbox → Menu Look (`UiLookConfig.asset`, and
  the `MenuPostProfile` Volume profile). `GAME_SYSTEMS.md` §10.10 explains them; Recreo → Tools → Apply menu look to open
  scene sets a scene up.
- **Framework:** ARCS (D55). §A9 maps every feature to Keller's twelve ARCS subcategories; the IPO model is being
  removed from the report by the developer (`REPORT_CHANGES.md` §8 lists where it appears).
- **Sandbox:** Recreo → Sandbox (tuning) shows every tunable value, including v1.6's (`PlayFieldConfig`,
  `ScoringConfig`, `ChallengeConfig`, and on each level how many skill check tokens appear, when and for how long).
- **Waiting on the developer:**
  - testing v1.5 and v1.6 by hand (the 3D items and bins, the lids, End Game, the nickname on the Challenge end card,
    the skill check with a real mouse, a finger and Space, Mystery items at their natural chance, Freeze and its meter
    with the button and the F key, a Rescue tap) and the go-ahead to commit;
  - the Malay drafts: v1.6's strings (`pause.end` "Tamatkan Permainan", `results.levelEnded` "Tahap Ditamatkan",
    `skill.title` "Ujian Kemahiran!", `skill.hint`, `skill.result`, `hud.multiplier` "×{0} · {1} lagi",
    `feedback.mystery` "Misteri!", `guide.missedNoteRescue` "Ketik untuk selamatkan!", `nickname.joinTitle`,
    `leaderboard.needNickname`, `leaderboard.empty`), the six new items (D45) and earlier drafts;
  - listening to the music and the sounds, including v1.6's (§A8), and watching the animations by eye;
  - which of the proposed ideas in §C3 to build, if any (idea 13, explaining the v1.6 extras in How to Play, was put
    to them on 31 Oct with no answer yet); the ⚠ item classifications (§A7);
  - their lecturer's feedback on the Windows v1.6 build.
- **Not yet seen in Play Mode:** a real mouse drag and a touch tap (tests send pointer events from code); the F and
  Space keys (simulated keys don't reach an unfocused Game view); Mystery items in Challenge; a mystery or golden item
  at its natural chance; several sounds (§A10).
- **Builds:** **Windows v1.6** (31 Oct 2026, Iteration 17): `Builds/Windows_v1.6/Recreo.exe` and the zip to send,
  `Builds/Recreo_v1.6_Windows.zip` (52.7 MB). The developer is sending it to their lecturer to test; any feedback will
  come from the developer (probably as a markdown file, like the supervisor's updates). `Builds/` is ignored by Git, so
  builds are never committed. The Windows v1.2 build (`Builds/Windows_v1.2/`) and an older `Builds/Windows/` are kept.
  The game has changed since (v1.7, committed 4 Nov, Player Settings already 1.7), so a new build will show v1.7 and
  can be told apart from the lecturer's; the steps are in `GAME_SYSTEMS.md` §10.6. The developer installed Unity's Web Build
  Support and Android Build Support (with OpenJDK and the Android SDK & NDK) on 2026-10-22. The first Web and Android
  builds (v1.4 step 7, on hold) are needed before the alpha platform tests (TC01–TC07 and TC30 on each platform,
  Chapter 3 Table 3.8) and the beta test, and now also to measure the 3D frame time on a phone and in a browser.
- **Report:** the current file is `FYP_Report_v11_REFINED_v2.pdf`; its Chapter 3 describes v1.3, so v1.4–v1.6 are
  Chapter 4 design changes (§A6). `REPORT_CHANGES.md` §8 lists the v1.6 rows and where the IPO model appears. Any
  changes the supervisor asks for come as a markdown file. Final submission around January 2027.
- **Next:** the developer's verdict on the visual effects (D58–D63), full bins (D64) and D65's numbers (capacities
  0 / 4 / 6 / 8, Pixel Size 2); then the tutorial level (to be designed with the developer); the
  builds and phone checks stay on hold. Next free decision number: D68.
- **Good to know:** the Editor's saved language is English (Settings), and Reduce animations is off. The Editor's
  PlayerPrefs hold the developer's own progress (on 31 Oct: bests for Levels 1–2, four achievements, Guide cards, a
  Challenge best of 90; no nickname, Journey mark or leaderboard rows yet). Take a fresh backup at the start of every
  session (registry `HKCU\Software\Unity\UnityEditor\DefaultCompany\Recreo`, read with `reg export`) and never
  restore an older one: the developer plays between sessions. On 31 Oct every test left them identical to that
  backup. A built game keeps its own progress under `HKCU\Software\DefaultCompany\Recreo`; back that up too before
  running a build, and restore it after.
- **Session tooling:** save the open scene before running the tests (an unsaved scene makes Unity show a "Scene(s) Have
  Been Modified" dialog that blocks the Editor and the MCP until someone answers it). A build is started from
  `execute_code` with `EditorApplication.delayCall` + `BuildPipeline.BuildPlayer` (about 80 s) and its result read from
  `Editor.log`; `GAME_SYSTEMS.md` §10.6 has the steps by hand. Simulated keys (F, Space) don't reach an unfocused Game
  view, so key shortcuts stay ⚠️ for the developer. The Guide cards the developer had unlocked for the six removed items stay saved but are
  ignored. The background photos are CC0 placeholders (§A8). `FeedbackView` and `UI_FeedbackPopup` are unused and can
  be archived. The 3D models are copies: the developer's working files are in `BlenderSource/` at the project root (moved out of Assets on 4 Nov 2026). The Game view doesn't redraw while Unity is in the background: to check Edit Mode, render the camera into a picture from code.

#### Iteration 0: Planning and architecture (2026-10-07)
- **Goal:** Confirm Unity feasibility and set up the code architecture before production.
- **Built:**
  - Verified the Unity Editor connection (Funplay MCP) and the starting 2D URP project (`SampleScene` with
    a camera and a global 2D light).
  - Reviewed the Chapter 3 design artefacts (flowchart, storyboard, level/scoring design, asset list).
  - Wrote `UNITY_ARCHITECTURE.md`, a loosely coupled Data / Model / View / Controller architecture with
    a per-scene Installer, event bus, and service registry.
  - Set up this log, aligned to the structure of the guidance sample report.
- **Tested:** Not applicable (no code yet).
- **Issues found:** Design inconsistencies in the report (see A6).
- **Next:** Core framework and the gameplay prototype with placeholder art.

#### Iteration 1: Playable prototype with placeholder art (2026-10-07)
- **Goal:** Build every storyboard screen and the full sorting loop (all 3 levels), following the
  architecture guide, with placeholder art and no sound files yet.
- **Built:**
  - Code: `Recreo.Core` (event bus, services, bootstrap, scene loader, audio service) and `Recreo`
    (data, models, views, controllers, installers) as separate assemblies, plus 32 Edit Mode unit tests.
    See A4.
  - Data: scoring settings, category catalog (names, reasons, bin colours), audio config (empty), the
    36 draft waste items and 3 levels (8 / 12 / 16 items), all editable in the Inspector without code.
  - Art: 8 generated white placeholder sprites (panel, circle, star, tick, cross, pause, bin, image icon),
    tinted in Unity.
  - UI prefabs: button, item card, bin, category card, feedback popup, hint banner, results panel, pause panel.
  - Scenes: `MainMenu`, `HowToPlay`, `Gameplay` (in Build Settings in that order); persistent
    `Resources/Systems.prefab`. The template's `SampleScene` became `MainMenu`.
  - TextMeshPro essential resources imported (default font).
- **Tested:** UI audit of all scenes and prefabs (no missing references, sprite-border or invisible-blocker
  issues). Full play-through in Play Mode at 1920×1080: all 3 levels, the retry / guide / partial-points
  rules, results and stars, pause, and every menu button. Results in A10.
- **Issues found:**
  - How to Play: the "Try dragging me!" caption overlapped the example item card. Moved it left (fixed, rechecked).
  - Tooling, not a game defect: the MCP drag tool sends a whole drag in a single frame, which Unity
    ignores. Drags were instead driven frame by frame through the Input System for testing.
- **Unit tests:** 32 / 32 passed (run after MCP tool exposure was set to `full`).
- **Next:** Developer reviews the item list. Then real art (Canva) and sound (Audacity), make a Windows
  build and test TC07 in it.

#### Iteration 2: Adult players, four bins, timer, achievements, Malay and English (2026-10-11)
- **Goal:** Apply the design changes decided on 11 October 2026 (decisions D9–D15; the target audience and
  bin change were approved by the supervisor) while keeping the architecture.
- **Built:**
  - Four Malaysian bins (Paper, Plastic & Metal, Glass, General Waste), shown 2 → 3 → 4 across the levels.
    The new 36-item list, with an `isTricky` flag on 10 items. Hazardous items removed; the
    old item assets were archived in `Data/_Retired/Items_2026-10-07`, not deleted.
  - Per-level timer (60 / 90 / 120 s) with a time bonus. HUD countdown turns red in the last 10 s;
    "Masa tamat, teruskan!" when time runs out (the level carries on). The timer stops on pause and the
    moment the last item is sorted.
  - 8 achievements saved on the device, a pop-up toast on a persistent overlay, an Achievements screen,
    and Reset progress (with confirmation) in Settings.
  - Language: key-based string tables (Malay default, English), `LocalizationService` in Core,
    `LocalizedText` for fixed labels, a Settings screen. The choice is saved on the device. 120 strings
    per language.
  - Results screen: items score, time bonus, total, stars and the level's recycling fact (its source is
    stored but not shown).
  - Two new scenes (Achievements, Settings), 5 in Build Settings. Canvases switched to *Expand* scaling,
    so the whole 1920×1080 layout always fits the screen. A "rotate your device" prompt in portrait.
    No Quit button in the web build.
  - Tests: 96 Edit Mode tests (was 32), including the timer, every achievement rule, the language
    lookup and checks on the real content.
  - Windows build made; web build settings prepared.
- **Tested:** 96 / 96 unit tests; UI audit clean; full play-through in Malay covering every new feature,
  a language switch and restart, a touch drag, and the time-out (A10); the Windows build starts without
  errors (12-second headless smoke test).
- **Issues found:**
  - How to Play: the 3 existing category cards kept their old 500-pixel width (a prefab instance keeps
    its own root size), so 4 cards ran off the screen. Set to 400 (fixed, rechecked).
  - "Tahap Seterusnya" wrapped onto two lines in its button. Button labels now shrink to fit one line,
    28–52 pt (fixed, measured).
  - Deleting the old item assets was blocked as irreversible; they were moved to an archive folder instead.
  - Unity's Web Build Support module is not installed, so the web build could not be made yet.
  - Editor only: a URP "More than one global light" message appears while editor scripts open or copy
    scenes. Each scene has exactly one global light and the message never appeared in Play Mode.
- **Next:** Install Web Build Support and make the web build; try it in a browser on a computer, a phone
  and a tablet. The developer reviews all Malay text and the ⚠ item classifications. Real art (clean, flat,
  adult style) and sound; retest TC06 and TC07.

#### Iteration 3: Final design for the report overhaul (2026-10-11, planning only)
- **Goal:** The supervisor approved a full overhaul of report Chapters 1–3, due within a week. Fix the final
  design so the overhauled chapters describe it, while the game is still an early prototype (start of
  semester 6).
- **Decided:**
  - D16: Windows, Web and Android from one Unity project; no native Apple build.
  - D17: the evaluation measures motivation only (supervisor), with the RIMMS questionnaire. The
    supervisor reviews design choices together with the report.
  - D18 (confirmed by the developer): mechanics for adult players M1–M4 and harder levels; M5 deferred.
  - D19: final art is AI-generated; placeholders are used until then, including free-licensed photos for
    backgrounds.
  - Details and reasons in A6. `REPORT_CHANGES.md` was rewritten as a chapter-by-chapter checklist for the
    overhaul.
- **Built:** Nothing in the game. Documentation only.
- **Tested:** Not applicable.
- **Issues found:** None.
- **Next:** The developer writes the overhauled Chapters 1–3 (due about 18 October). The confirmed mechanics
  were built the same day (Iteration 4).

#### Iteration 4: Mechanics for adult players, v1.2 (2026-10-11)
- **Goal:** Build the confirmed D18 mechanics (M1–M4 and harder levels; M5 deferred) and show a version
  number, while the developer writes the report.
- **Built:**
  - **M1 Contamination rate:** `LevelModel` counts wrong drops; results line "Kadar pencemaran: 14% (1 daripada
    7 masukan ke tong yang salah)" with a one-line explanation. Also shown at the end of a Challenge run.
  - **M2 Recycling Guide:** a new scene with 36 item cards in level order (6 × 6) and a detail panel (bin,
    reason, hint). A card unlocks the first time its item is sorted right on the first try, in a level or in
    Challenge mode. Locked cards show the name and a lock, never the bin. Saved on the device. New achievement
    Panduan Lengkap / Guide Complete.
  - **M3 Challenge mode:** a new scene reusing the gameplay views. All four bins; items from all 36 in shuffled
    rounds; 60 s to start; a first-try sort gives +10 points and +2 s. A wrong drop costs one of 3 lives and
    shows the guide at once; the item must still be sorted, for 0 points. The run ends when lives or time run
    out. End screen: score, best score ("Rekod Baharu!" for a new best), first-try count, contamination rate
    and a fact; Play Again or Menu. Best score saved on the device. New achievement Juara Cabaran / Challenge
    Champion (200 points in one run).
  - **M4 Real-life settings:** Level 1 university campus, Level 2 home kitchen, Level 3 gotong-royong
    (community clean-up). The setting's name appears under the level number and a placeholder photo fills
    the background behind a light tint (photos and licences in A8).
  - **Harder levels:** 6 / 12 / 18 items (was 8 / 12 / 16) and 45 / 60 / 80 s (was 60 / 90 / 120). Items
    regrouped to fit each setting and its bins; tricky items 0 / 3 / 7 (D20).
  - **Main menu:** two-column button grid with Cabaran and Panduan Kitar Semula added; Keluar (Quit) moved to
    the bottom-right corner; "v1.2" in the bottom-left corner, read from Player Settings (Version 1.2;
    Android version code 3).
  - Reset progress also clears the Recycling Guide cards and the Challenge best score. Achievement rows made
    shorter so 10 fit on one screen.
  - 26 new text keys in both languages (BM is a draft); 7 scenes in Build Settings.
  - Code: 18 new script files and 22 changed (A4); 4 new test classes; 130 Edit Mode tests (was 96).
- **Tested:** 130 / 130 unit tests. A check of every serialized reference in all scenes and prefabs (the only
  empty one is an optional label left empty on purpose). Play Mode in Malay: main menu; a Challenge run (a
  correct drop, wrong drops with the guide, the end by time-out, a new best score); the Recycling Guide
  (unlocked and locked cards); Level 1 with one mistake (results: 14 % contamination, 2 stars); the Level 2
  setting; the Achievements screen with 10 rows. Windows v1.2 build and start-up test. Details in A10.
- **Issues found:**
  - The Recycling Guide's card prefab reference did not save the first time, so the screen stayed empty with an
    error in the Console. Re-assigned and saved; the reference check now passes (defect #4).
  - Tooling, not a game defect: with the Unity window in the background, Play Mode stopped advancing frames
    during MCP testing. It was allowed to run in the background for each test session only. The project
    setting is unchanged, so builds still pause when they lose focus.
  - Many free campus photos showed a university's name or logo, which a placeholder should not; one without was
    chosen.
- **Next:** The developer reviews the new Malay text and the regrouped levels, and tries Challenge mode and the
  Recycling Guide. Then the Web and Android modules and builds; real art and sound.

#### Iteration 5: Edit-mode label fix (2026-10-13)
- **Goal:** Fix labels that looked wrong in the Unity Editor when the game is not running (reported by the
  developer with a screenshot).
- **Built:** Every label with a `LocalizedText` component now also stores its Malay text, so the Editor
  preview matches what players see. 19 labels updated in 4 scenes and 4 prefabs, including the Challenge and
  Recycling Guide buttons (both showed "Main") and the Recycling Guide title (showed "Pencapaian").
  Placeholder text added to the labels that code fills in (Recycling Guide detail panel, Challenge lives).
- **Tested:** Labels read back from the saved scenes; 130 / 130 unit tests.
- **Issues found:** Defect #5 (A10). No change to the game while it runs.
- **Next:** As Iteration 4.

#### Iteration 6: Game systems documentation (2026-10-17)
- **Goal:** A beginner-friendly developer guide to how every mechanic in v1.2 actually works.
- **Built:** `GAME_SYSTEMS.md`, covering:
  - the start-up sequence, the layers, the EventBus messages (who sends, who listens), the saved data, every
    scene's Inspector references (read from the scenes), and Unity / C# concepts explained;
  - per mechanic: purpose, flow, scripts, design decisions, limits, failure cases, testing and debugging, and
    what is verified or not tested yet.
  CLAUDE.md now requires the file to be updated whenever a mechanic changes. One code comment
  (`RotateDeviceOverlay`) no longer refers to an old planning note.
- **Tested:** No game change. Facts checked against the project (overlay sorting order 100, the
  "Clear All PlayerPrefs" menu, company name `DefaultCompany`, no tags / layers / Animator in use).
- **Issues found:** None. The verification marks show several v1.2 behaviours still not tested in Play Mode
  (listed in GAME_SYSTEMS.md and A10).
- **Next:** As Iteration 4.

#### Iteration 7: Main menu redesign and hover feedback (2026-10-17)
- **Goal:** A less cluttered main menu (developer's request): one Play button, a mode choice, How to Play
  under Play, icon buttons in the corners, and a visible reaction when the pointer is over any button.
- **Built:**
  - Main menu: a big **Main** (Play) button in the centre with **Cara Bermain** (How to Play, light blue)
    under it. Top right: three round icon buttons, **?** (Recycling Guide), a **trophy** (Achievements) and a
    **gear** (Settings). Bottom right: a round **X** (Quit). The version stays bottom-left.
  - **Mode choice:** Main opens a "Pilih Mod" panel with two cards, **Kembara** (Journey: the three levels)
    and **Cabaran** (Challenge), each with a one-line description, and an X to close it (D24).
  - **Hover feedback** (`HoverFeedback`, new): every button in the game grows a little while the pointer is
    over it (on touch screens: while pressed). It uses real time, so it also works in the pause menu. The icon
    buttons and the X also show their name in a small label while hovered (D25).
  - 3 placeholder icons (`PH_Trophy`, `PH_Gear`, `PH_Question`, generated with Python); 4 new text keys in
    both languages (150 per language).
  - Code: 1 new script (`HoverFeedback`), 2 changed (`MainMenuView`, `MainMenuController`).
- **Tested:** 130 / 130 unit tests; reference check (only the optional tooltip slots are empty). Play Mode:
  layout; hover on the gear (grows, shows "Settings"); Main opens the mode choice; hover on Kembara; the X
  closes it; Kembara opens Level 1; Cabaran opens Challenge; hover on Resume while paused (game time frozen);
  ?, trophy and gear open their screens and Back returns; the X logs the Editor quit message (A10).
- **Issues found:**
  - Unity can't move a child object inside a prefab copy, so three icon labels first stayed on top of their
    icons. The icon buttons were unpacked from `UI_Button` (they no longer look like it) and the labels moved
    into the tooltips.
  - Play and How to Play briefly had two `HoverFeedback` components (one added in the scene, one inherited
    once the prefab got it). The scene copies were removed and a check confirmed none are left.
  - A colour change on the How to Play prefab copy was not kept until it was saved as a proper override.
- **Next:** The developer decides whether this is v1.3. Then as Iteration 4.

#### Iteration 8: Lower bins, no green ground (2026-10-17)
- **Goal:** Free up the bottom of the play screen (developer's request with a screenshot): remove the green bar
  and lower the bins so only about three quarters of each can shows.
- **Built:**
  - The green `Ground` strip removed from `Gameplay` and `Challenge` (the main menu keeps its ground and
    decorative bins, as the developer chose).
  - `UI_Bin.prefab` made square (320 × 320) with the can centred; the row of bins anchored 68 px above the
    bottom edge, so the bottom quarter of each can's drawing (about 68 of 270 px) is below the screen.
  - The bin's name moved from under the can to a small white tag in the middle of the can. The developer chose
    this over a placeholder icon; the final bin art will have its own logo there and the tag will go (D26).
  - No script changes.
- **Tested:** 130 / 130 unit tests. Play Mode: Level 1 (campus photo to the bottom edge, two lowered bins with
  name tags); a wrong drop shows the guide and the yellow glow around the correct bin; Challenge (four lowered
  bins, warm background, no ground). Readback after reopening both scenes.
- **Issues found:**
  - Each bin copy in the scenes overrides its own size, so the new size had to be set on all eight copies, not
    only on the prefab.
  - Tooling: with the Unity window not focused, simulated mouse drags were ignored by the input module (focus
    setting "Pointers and keyboards respect Game view focus"). The wrong drop was tested by sending the drop
    event to the bin directly, which runs the same game code.
- **Next:** As Iteration 7. Optional: move the item card a little lower, since there is now more free space.

#### Iteration 9: Items that appear and disappear (2026-10-17)
- **Goal:** The developer's request: real pictures for the items; an item's name on hover or tap; items that
  appear at random places and disappear if not sorted in time (faster, and more of them, in harder levels), with a
  warning before they go. Four extras were proposed and approved: a missed item shows its bin, a streak counter, a
  3-2-1 start and free sound effects.
- **Developer's answers to the open questions:** a missed item is gone for good and counts like a wrong first try
  ("Terlepas" on the results, not counted as contamination); keep the level clock and time bonus; Challenge mode
  works the same way, and a missed item costs a life.
- **Built:**
  - **Item field** (D27, D28): after "3, 2, 1, Mula!", items pop up at random free spots (never under the guide
    banner, at least 230 px apart when there is room), up to 2 / 3 / 4 at once in Levels 1 / 2 / 3. Each lasts
    10 / 8 / 6 s and blinks red for its last 2 s; dragging pauses its countdown. A wrong drop sends it back to its
    spot. A level ends when every item is sorted or missed; the clock and bonus work as before.
  - **Missed items** (D27, D32): the card shows "Sepatutnya: Kertas" (Belongs in: Paper) for 0.6 s, flies into its
    correct bin, and the bin shows "Terlepas!". The results add "Terlepas: N".
  - **Challenge** (D29): the same field; a missed item costs a life; it starts at 2 items and 9 s, and every 5
    sorted items adds one item on screen (up to 5) and takes 0.5 s off (down to 4 s).
  - **Feedback at the bins** (D30): the full-screen Correct / Incorrect popup is gone. "+10" rises over the bin
    as it bounces; "Salah" as it shakes. The guide banner moved to the right side.
  - **Name bubble** (D31): pointing at a card (or tapping it) grows it a little and fades in its name above it.
  - **Streak** (D32): "x3 berturut-turut!" from 2 first-try sorts in a row; display only.
  - **Pictures and sounds** (D33): 36 free-licence photos from Wikimedia Commons, cropped square, as placeholder
    item pictures (sources and licences in A8); 7 CC0 sound effects by Kenney (correct, wrong, missed, click,
    countdown tick, "go", level complete). Music is still empty.
  - How to Play: the four steps rewritten for the new loop and the layout fixed; the example card shows the
    newspaper photo. 5 new text keys (155 per language).
  - **Version 1.3** (the developer's decision, covering Iterations 7–9): Player Settings → Version 1.3, Android
    version code 4; the main menu shows "v1.3".
  - Code: 8 new scripts (`ItemField`, `FieldItem`, `SpawnPositions`, `StreakCounter`, `ItemFieldPresenter`,
    `ItemLayerView`, `StreakView`, `CountdownView`); 18 changed; 3 new test classes and the level, Challenge,
    result and content tests updated (152 tests).
- **Tested:** 152 / 152 unit tests; reference check of every scene and prefab (only the optional slots are
  empty). Play Mode, Level 1, Level 2 and Challenge (A10): countdown, random spots, hover name, correct and wrong
  drops, guide, blink, missed item note and flight, results with "Terlepas", streak, difficulty step, run ending by
  lost lives, Play Again, pause and resume with items on screen, Level 3 with 4 items, all 36 photos on cards, the
  correct-drop sound firing.
- **Issues found:** defects 6–9 in A10 (all fixed and retested). Tooling: the Editor's video decoder was not
  available, so animations were checked with the game slowed down (time scale 0.06–0.3) and screenshots; Wikimedia
  downloads took 21 s each until IPv4 was forced (an IPv6 time-out on this PC). One search result marked "CC0" was
  a photo of branded cereal packaging uploaded under the brand's name, so it was replaced with an ordinary
  CC BY-SA photo. The developer found the first plastic food container photo too dark to recognise; it was
  swapped for a clear container with an orange lid.
- **Next:** The developer tests v1.3 before committing it to GitHub, and listens to the 7 sounds (swapping any
  that don't fit, A8). Still to see in Play Mode: pausing during the countdown, a real mouse drag, a tap on a
  touch screen. No Windows build of v1.3 yet. Update the overhauled Chapter 3 (REPORT_CHANGES U55–U57 and the
  rows marked for 17 Oct).

#### Iteration 10: A sound slot for everything, and Retry Level (2026-10-18)
- **Goal:** The developer's request: make sure every sound can be replaced in its own slot (they could not find
  one for button clicks), and add a retry button to each level. Also: suggest further improvements for approval.
- **Built:**
  - **Sound slots** (D35): `AudioConfig` grouped into Music, Buttons, Items, Clock and rounds, and Progress, with
    a tooltip on every slot saying when it plays. New slots: Challenge music, hover, item appears, pick up, guide,
    item warning, streak, clock low (10 s left), time up, Challenge over, new record, achievement, Recycling Guide
    card (22 in all). 9 new Kenney CC0 sounds fill most of them; music, hover, item appears and item warning are
    left empty on purpose (they could get noisy). The click slot already existed and all 34 buttons already sent
    the click event; it just had no slot on the buttons themselves, and its sound is very short (0.1 s).
  - Eight new EventBus messages so `GameAudio` can hear each moment without gameplay code knowing about audio:
    `UiHovered`, `ItemAppeared`, `ItemPickedUp`, `ItemWarned`, `StreakReached`, `ClockLow`, `TimeUp`, and
    `AchievementShown` from the achievement pop-up.
  - **Retry Level** (D34): the results card has **Ulang Tahap** (Retry Level) between Next and Menu (all three now
    320 × 110), on every level including Level 3. It restarts the same level from 0 with the countdown. Not in
    Challenge mode, where "Main Lagi" already does this.
  - `AchievementTracker` now remembers finished and 3-star levels by level number, so a retried level counts once
    (otherwise Juara Kitar Semula could never unlock after a retry).
  - 1 new text key (`results.retry`, 156 per language). Code: 12 scripts changed; 3 new tests.
- **Tested:** 155 / 155 unit tests. Script check: all 34 buttons have the click component. Play Mode (Level 1, in
  English): the results card shows Next Level, Retry Level, Menu; Retry restarts Level 1 (score 0, 0:45,
  countdown); the new messages fire (item appears, countdown, click, streak 2–5, item warning, level complete);
  no Console errors.
- **Issues found:** Design issue caught before it shipped: counting finished levels would have broken Juara Kitar
  Semula once a level could be retried. The developer then found the three results buttons off-centre while beta
  testing (defect 10, A10): the row was narrower than the buttons. I had checked the screenshot and missed it.
- **Docs:** `GAME_SYSTEMS.md` §3.5 explains how to change any sound and how to add background music (which slot
  plays in which scene, import settings, volume, free sources, recording licences).
- **Next:** The developer listens to all the sounds and tests v1.3 before committing. Suggestions for more
  engaging play were given for approval (none built).

#### Iteration 11: Match the game to the refined report (2026-10-19 plan, done 2026-10-22)
- **Goal:** Compare v1.3 with the refined report chapters (Chapter 1 v5.4, Chapter 2 v1.6, Chapter 3 v1.3, 19 Oct)
  and change the game where they disagree (`GAME_UPDATE_2026-10-19.md`). The version stays at 1.3.
- **Built:**
  - **Level 2 fact (D36):** now "Malaysia produces an estimated 38,427 tonnes of solid waste a day, about 1.17 kg per
    person." / "Malaysia menghasilkan anggaran 38,427 tan sisa pepejal sehari, iaitu kira-kira 1.17 kg bagi setiap
    orang." (BM is a draft for the developer to review). Source in `Level_2.asset`: MIDA (2021), was Zainal (2024).
    It matches Chapter 2 §2.1.2. Challenge mode picks from the same three facts, so its end screen shows it too.
  - **Already matching, no change:** the English texts Chapter 3 quotes (A10); the item-warning sound slot stays
    empty (D35; Chapter 3 v1.3 no longer lists a warning sound); Player Settings → Version stays 1.3. `ContentTests`
    only checks that each fact has text and a source, so it needed no change.
  - **Background music: candidates only, nothing assigned.** Free CC0 loops from OpenGameArt for the developer to
    listen to and pick (the developer chooses; none has been heard yet). Kenney's music pack holds short jingles
    (already used for level complete and Challenge over), not background loops, so the candidates come from
    OpenGameArt instead. All are marked CC0 and loopable on their pages:

    | Slot | Candidate | Author | Page | Feel |
    |---|---|---|---|---|
    | menuMusic | Cozy Puzzle Title | MintoDog | https://opengameart.org/content/cozy-puzzle-title | Calm, brass and flute, 95 BPM |
    | | Vintage Menu | iamoneabe | https://opengameart.org/content/vintage-menu | Lo-fi synthwave, about 5 min |
    | | Menu Music | wipics | https://opengameart.org/content/menu-music-1 | Short electronic menu loop |
    | gameplayMusic | Cozy Puzzle In-Game 2 | MintoDog | https://opengameart.org/content/cozy-puzzle-in-game-2 | Relaxed, brass, synth, piano, 90 BPM |
    | | Cozy Puzzle In-Game 1 | MintoDog | https://opengameart.org/content/cozy-puzzle-in-game-1 | Bossa nova, sax and flute, 118 BPM |
    | | Happy Clappy Loop | OwlishMedia | https://opengameart.org/content/happy-clappy-loop | Cheerful piano (WAV only) |
    | challengeMusic | Sci-fi Puzzle In-Game 1 | MintoDog | https://opengameart.org/content/sci-fi-puzzle-in-game-1 | Fast synth / EDM, 138 BPM |
    | | Head in the Sand (seamless loop) | congusbongus | https://opengameart.org/content/head-in-the-sand-seamless-loop | Upbeat NES-style chiptune, short |
    | | Music Loops: `fast_background` | pauliuw | https://opengameart.org/content/music-loops | Fast loop from a puzzle-game pack (seamless loop not stated) |

    The three MintoDog tracks come from one collection ("For Puzzle Game"), so they would sound like one set.
  - Docs: D36 (A6), the results facts (A7), the Android test device (A1), the beta plan (A11, Chapter 3 Table 3.9),
    Microsoft Excel as the analysis tool (B1), the final RIMMS wording with the Malay items (B2); `REPORT_CHANGES.md`
    marked for the refined chapters; `GAME_SYSTEMS.md` §5.12 explains where the facts live and how to change one.
  - Code: none. Assets: both string tables (`fact.level2`), `Levels/Level_2.asset` (`factSource`).
- **Tested:** 155 / 155 unit tests. Play Mode (A10): Level 2 results in English and in Malay (Chapter 3 TC23), the
  fact on two lines at 28 pt, not shrunk or overflowing; a Challenge end screen showing the Level 2 fact (Malay);
  defect 10 rechecked (the three results buttons centred, in English and Malay); "Ulang Tahap" fits its button; no
  Console errors or warnings.
- **Issues found:** None in the game. Tooling: leaving a scene resets `Time.timeScale` to 1 (`PauseController.Dispose`),
  so a test speed-up has to be set again in each scene. Switching the language in the middle of a scene (a test
  shortcut) leaves the bins' name tags in the old language; players can only switch in Settings, where every screen
  rebuilds its text on loading (`GAME_SYSTEMS.md` §3.7).
- **Next:** The developer reviews the Malay Level 2 fact and listens to the music candidates; the chosen tracks go
  into `AudioConfig` and §A8. Then the Web and Android modules and builds (§A2).

#### Iteration 12: Polish, personal bests, contamination meter, Challenge combo and golden item, leaderboard (from 2026-10-22, in progress)
- **Goal:** v1.4 from `GAME_UPDATE_2026-10-22.md`: UI animation (D37), personal bests and rank titles (D38), a
  contamination meter on each bin (D39), Challenge combo and golden item (D40), a nickname and a device-only Challenge
  leaderboard (D41). All Chapter 4 changes: the Journey rules, the Challenge base rules, the 10 achievements and the mode
  choice stay as Chapters 1–3 describe them. Built in steps; the developer checks each one before the next.
- **The developer's answers (2026-10-22):** the MintoDog music set; Reset progress **keeps** the leaderboard, and a
  separate "Clear leaderboard" button empties it (so scores build up across testers on a shared laptop); add the
  Reduce animations setting; the developer installs the Web and Android build modules before the builds.
- **Step 0, music (done 2026-10-22):** the three slots filled with MintoDog's CC0 loops (§A8), finishing the 19 Oct
  update. Checked in Play Mode: the menu, Gameplay and Challenge each play their own track, and the menu track carries
  on between menu screens (clip and play position read back). No Console errors. Not yet listened to.
- **Step 1, easing, scene fade and pop-up panels (D37; done 2026-10-22):**
  - New `Ease` curves in Core (OutQuad, OutCubic, InCubic, OutBack). `UiTween` rebuilt on one `Run` routine with
    easing and a real-time option, plus `Fade` and `ScaleTo`; the older tweens behave as before.
  - Scene changes fade to dark and back (0.25 s each way, real time): `SceneLoader` with a new
    `Systems/Overlay/SceneFade` layer. Clicks are blocked during the fade, and a second load request is ignored.
  - New `PopupPanel`: the mode choice, pause, results and reset-confirmation panels fade in while their card grows
    from 90 % with a springy ease (0.25 s); closing is faster (0.15 s) and lets clicks through at once.
  - Pause → Menu keeps the game frozen under the fade (`PauseController` no longer resets the time itself).
  - Tested: 159 / 159 unit tests (4 new `EaseTests`). Play Mode (A10): every panel's open and close values, the fade
    (including the double-load guard and Pause → Menu, recorded frame by frame); no Console errors or warnings.
  - Issues: none. Tooling: the MCP connection dropped once during a recompile; the status read was repeated.
- **Step 2, personal bests and rank titles (D38) and the developer's additions (D42–D44; done 2026-10-22):**
  - **Asked for by the developer on 22 Oct, on top of the update:** Restart and Settings in the pause menu, with the
    pause card re-laid out (D42); the results buttons swapped so Next is on the right (D43); sound settings (D44).
    Their answers: the pause Settings button opens a small settings card (the game stays paused); two volume
    sliders, Music and Sound effects.
  - **Personal bests (D38):** each Journey level keeps its best total and, separately, its most stars, on the device
    (`personalBests`). The results card shows "Terbaik: N" under the total, a gold "Rekod baharu!" badge left of the
    stars when the total beats the best (a first finish with points counts), and a teal "Naik pangkat!" badge with the
    new title right of the stars when the summed best stars reach a new rank. Ranks in `RankConfig.asset`: Perantis
    Kitar Semula 0–2, Pengasing Bijak 3–5, Pakar Kitar Semula 6–8, Wira Sisa 9. The Achievements screen shows
    "[title] · N daripada 9 bintang". Reset progress clears the bests.
  - **Pause menu (D42):** Sambung, Mula Semula, Tetapan, Menu on a taller card (720 × 800). Mula Semula restarts the
    level from 0 with the countdown (in Challenge: a fresh run). Tetapan swaps in a settings card with the volume
    sliders and Kembali.
  - **Results buttons (D43):** Menu, Ulang Tahap, Tahap Seterusnya (Challenge: Menu, Main Lagi).
  - **Sound settings (D44):** Muzik and Kesan bunyi sliders (0–100 %) on the Settings screen and the pause card, in one
    shared prefab (`UI_AudioSettings`). They scale the existing mix (music 0.6, effects 1), apply at once, and are saved
    half a second after the last change (`audio.musicVolume`, `audio.sfxVolume`). Reset keeps them, like the language.
  - **New Malay strings (drafts for the developer):** Terbaik: {0}; Rekod baharu!; Naik pangkat!\n{0}; {0} · {1} daripada
    {2} bintang; Perantis Kitar Semula; Pengasing Bijak; Pakar Kitar Semula; Wira Sisa; Mula Semula; Bunyi; Muzik; Kesan
    bunyi; {0}% (169 keys per language).
  - Code: 6 new scripts, 16 changed (A4); 2 new test classes and a new content test (179 tests).
  - Tested: 179 / 179 unit tests. Play Mode in English and Malay (A10): the Settings screen and the volume slider; Level 1
    results with Best, both badges and the new button order; a worse retry with no badges; the pause card, its settings
    card and Restart (levels and Challenge); the Achievements rank line before and after Reset; the Challenge end card;
    no Console errors or warnings.
  - Issues: the Malay rank-up title ("Pakar Kitar Semula") wrapped to three small lines; the badge was widened to
    290 px (now two lines at full size, measured). Tooling: Unity's modal "Scene(s) Have Been Modified" dialog blocked
    the Editor once when a scene was opened right after another was saved and marked dirty again (no real change);
    the developer clicked Save. Scenes are now saved before another is opened. The MCP code-history list is capped at
    50 entries, so replaying by index ran the wrong snippet once (it pressed Pause on the results card; undone).
    The Reset test cleared the Editor's own achievements and Recycling Guide progress.
- **Step 3, contamination meter on each bin (D39; done 2026-10-24):**
  - Each bin shows its own contamination rate during play: wrong drops into that bin ÷ all drops into it (a wrong drop
    counts against the bin it went into). A small white pill on the can holds a bar that goes from green to red and the
    percentage; the bar slides to the new value over 0.2 s (game time) together with the bounce or shake. It stays
    hidden until the first drop into that bin, and every level, retry, restart and Challenge run starts with the meters
    hidden. The results card's overall rate is unchanged.
  - **Placement (a change from the update):** above the name tag, not under it. The bins' lower quarter is off-screen
    (D26), so under the tag only about 36 px of can is visible, too close to the screen edge on a phone. The pill was
    enlarged once (170 × 34 → 200 × 40, label 22 → 26 pt) after the first screenshot, for phones.
  - Code: `BinContamination` (new model), `LevelModel.PerBin` / `ChallengeModel.PerBin`, `BinView.ShowContamination` /
    `HideMeter`, the controllers; 1 new text key (`bin.contamination`, "{0}%"; 170 per language); `UI_Bin.prefab`
    gets `Meter`. 6 new tests (185).
  - Tested: 185 / 185 unit tests. Play Mode (A10): a level (paper item into Plastic & Metal then Paper: 100 % red and
    0 % green), Challenge (the same with a banana peel; the bar reached full width 0.2 s later), Restart hiding every
    meter in both modes; no Console errors or warnings.
  - Issues: none in the game. In the test, a Challenge run ended by missed items before the test's drops arrived, so
    they were (correctly) ignored; the check was repeated after Play Again.
  - **Noted for later (the developer, 24 Oct):** Blender 3D models for the 36 items and a bin are in
    `Assets/_Project/Recreo3DAsset` (with renders, textures and `BLENDER_ASSET_LOG.md`). They will replace the bin and
    item art later; not used by the game yet (§A8).
- **Step 4, Challenge combo and golden item (D40; done 2026-10-24):**
  - **Combo:** from 5 first-try sorts in a row, each further first-try sort scores +15 instead of +10 (the +2 s stays). A
    wrong drop, a missed item or a sort after a mistake ends it. While it is on, "Kombo!" shows under the streak message
    and the points over the bin are 35 % bigger.
  - **Golden item:** after 5 sorts in a run, each new item has a 1-in-12 chance of being golden, never two on screen at
    once. Gold frame, an orange glow that pulses and a short sparkle when it appears. First try: double points (+20, or
    +30 in a combo) and +3 s, with gold points text. A wrong drop or a miss costs one life, like any item. The end card
    adds "Item emas: N daripada M".
  - All numbers in `ChallengeConfig` (combo after 5 → +15; golden after 5 sorts, 1 in 12, × 2, +3 s). The model takes an
    optional golden roll, so the tests (and the Play Mode check) can force a golden item.
  - Sound slots `comboStart` and `goldenAppear` added with their EventBus messages, left empty until step 6.
  - New Malay strings (drafts): "Item emas: {0} daripada {1}", "Kombo!" (172 keys per language). New placeholder sprite
    `PH_Glow` (a soft round glow, generated with Python).
  - Code: 12 scripts changed, 1 new test class (12 tests; 197 in all). Assets: `ChallengeConfig.asset`, `UI_ItemCard`
    (Glow, Sparkle), `UI_ResultsPanel` (GoldenLabel), `Challenge.unity` (ComboLabel).
  - Tested: 197 / 197 unit tests. Play Mode in Challenge, English and Malay, with the golden chance forced to always hit
    after 5 sorts (A10): the combo after 5 in a row, a golden item sorted in the combo (+30 in gold, +3 s), one missed,
    the end card line, the glow and stars; no Console errors or warnings.
  - Issues: the first glow (pale gold, 300 px) was invisible on Challenge's cream background; it was made orange-gold,
    larger (340 px), with a gentler fade and a stronger pulse, and then showed clearly. One of my own new tests had a
    wrong expected total (95 instead of 80: 5 × 10 + 2 × 15); the game was right and the test was fixed. The Test
    Runner showed Unity's "Scene(s) Have Been Modified" dialog once (a prefab edit had re-dirtied the open scene); the
    developer clicked Save. Scenes are now saved before tests run.
- **Step 5, nickname and device-only Challenge leaderboard (D41; done 2026-10-25):**
  - **Who can join:** a player who has finished all three Journey levels on this device and has chosen a nickname.
    Finishing Level 3 marks Journey as finished (`journey.finished`). On the Level 3 results, Selesai opens the nickname
    pop-up ("Kembara selesai!") with the saved nickname already typed in; Simpan or Langkau then goes to the menu. This
    happens after every finished Journey.
  - **Nickname:** 3–12 letters, numbers or spaces (spaces at the ends are trimmed); Simpan stays off until the text is
    valid. The pop-up asks for a nickname, not a real name. Kept only on the device (`player.nickname`).
  - **Leaderboard:** the top 10 Challenge scores on this device, one row per nickname (upper and lower case count as the
    same name; a better score replaces the row, an equal or lower one doesn't), highest first, the older score first on
    a tie; a score of 0 isn't entered. Saved as JSON in one PlayerPrefs value (`leaderboard.challenge`).
  - **Challenge end card:** a new line under "Item emas": "Tempat ke-N di papan pendahulu!" when the score placed;
    "Tamatkan ketiga-tiga tahap Kembara untuk menyertai papan pendahulu." before Journey is finished; "Pilih nama
    samaran di skrin Papan Pendahulu untuk menyertainya." when Journey is finished but no nickname is set (a case the
    update doesn't cover); nothing when the score didn't place.
  - **Leaderboard screen** (new scene `Leaderboard`, built from the Achievements layout, Build Settings index 7): title,
    "Cabaran · skor pada peranti ini", up to 10 rows (rank in a gold, silver or bronze circle for the top 3, nickname,
    score, date dd/MM/yyyy), the player's own row highlighted, an empty-state message, "Tukar nama samaran" (only once
    Journey is finished, opens the same pop-up) and Kembali. It plays the menu music.
  - **Main menu:** a fourth round icon (podium, new `PH_Podium`) with the hover label "Papan Pendahulu"; the icons are
    140 px apart (?, trophy, podium, gear). The title moved down 40 px so the ? button no longer touches it at 16:9.
  - **Settings:** "Kosongkan papan pendahulu" beside Reset progress, with its own confirmation. Reset progress now also
    clears the nickname and the Journey mark, **keeps the leaderboard** (the developer's choice), and its confirmation
    says so. Both buttons share one confirmation panel; its question is now set from code.
  - **New Malay strings (drafts for the developer):** Papan Pendahulu; Cabaran · skor pada peranti ini; Belum ada skor.
    Tamatkan ketiga-tiga tahap Kembara, pilih nama samaran, kemudian main Cabaran.; Tukar nama samaran; Tempat ke-{0}
    di papan pendahulu!; Tamatkan ketiga-tiga tahap Kembara untuk menyertai papan pendahulu.; Pilih nama samaran di
    skrin Papan Pendahulu untuk menyertainya.; Kembara selesai!; Tukar nama samaran anda; Pilih nama samaran untuk
    papan pendahulu Cabaran pada peranti ini.; 3–12 huruf, nombor atau ruang. Gunakan nama samaran, bukan nama
    sebenar.; Nama samaran anda; Simpan; Langkau; Kosongkan papan pendahulu; Padam semua skor dalam papan pendahulu
    Cabaran pada peranti ini? Tindakan ini tidak boleh dibatalkan.; Papan pendahulu telah dikosongkan.; and the
    reworded Reset question (190 keys per language).
  - Code: 10 new scripts (the Leaderboard feature), 13 changed, plus the test helpers (A4); 2 new test classes (29 tests;
    226 in all). Assets: `UI_NicknamePanel`, `UI_LeaderboardRow`, `Leaderboard.unity`, `PH_Podium` (new);
    `UI_ResultsPanel` (LeaderboardLabel), `MainMenu`, `Gameplay` (NicknamePanel), `Settings`, both string tables.
  - Tested: 226 / 226 unit tests. Play Mode in English and Malay (A10): the menu icons; the empty and full Leaderboard
    screen; the nickname rules and Save; all four end-card cases; Level 3 → Finish → pop-up → Skip → menu; Reset and
    Clear leaderboard; no Console errors or warnings.
  - Issues (all fixed and re-checked, A10 defects 11–14): the fourth icon crowded the title at 16:9; the leaderboard
    scores showed at 26 pt (a size limit copied from the achievement row) and the tenth row nearly touched the bottom
    buttons; the Malay pop-up title and the Malay "join the leaderboard" line each wrapped onto two lines.
  - Tooling: Unity left one new script (`LeaderboardSubmission.cs`) out of its compile list, even after a forced
    re-import and a clean rebuild, and the Editor then stayed in "compiling" until the developer clicked its window.
    Moving the file out and putting it back as a fresh file fixed it (the stale copy is in the session's scratch
    folder, not in the project). Once, Unity stopped answering while opening a scene; the developer dealt with the
    Editor window. The Editor's own PlayerPrefs were backed up before testing and restored after each Play Mode
    session.
- **Step 6, the rest of the animations, Reduce animations and the new sounds (D37; done 2026-10-25):**
  - **Buttons:** every button now squashes to 95 % while pressed and springs back with a small overshoot when released
    (`HoverFeedback`, real time, so it also works in the pause menu).
  - **Main menu (new `MenuIdleMotion`, real time):** the title floats 6 px up and down every 4 s; every 3–5 s one
    decorative bin wiggles (up to 6°, from its base); the Play button gives a small pulse (to 106 %) every 4 s until it
    is pressed.
  - **Countdown:** each step punches in from 140 % and the numbers fade out in the last 40 % of their time ("Mula!"
    stays solid). Game time, so it freezes on pause.
  - **HUD (game time):** the score counts up over 0.3 s; in Challenge the lives label shakes and flashes red when a
    life is lost; in the last 10 seconds the clock pulses once a second.
  - **Results card (real time):** after it pops in, the total counts up (0.6 s), the three stars pop in one by one,
    then the "New best!" and "Rank up!" badges, then the buttons fade in (about 1.5 s in all). A tap anywhere on the
    panel skips to the end. Challenge: the score counts up, then the buttons.
  - **Lists (new `ListStagger`, real time):** the Achievements rows, Recycling Guide cards and Leaderboard rows fade
    and slide in one after another (0.03 s apart); locked achievements keep their faded look.
  - **Recycling Guide:** the detail panel fades in when a card is picked.
  - **Reduce animations (the developer's choice, 22 Oct):** a new "Kurangkan animasi" checkbox in Settings
    (`settings.reduceMotion`, kept by Reset, like the language). When on, every UI tween jumps to its end, the scene
    change is a cut, the menu, the glow pulses and the button squash stay still, and the results card and lists
    appear at once. Information still shows: the points over the bins, the lives turning red, the clock turning red,
    the warning blink. Gameplay timings don't change (item lifetimes, the blink, the 1.3 s before the results).
  - **Sounds (Kenney CC0, chosen by name and length, not yet listened to; §A8):** new slots `starPop`, `personalBest`
    and `rankUp`, each with its EventBus message from the results reveal (published by `LevelFlowController` from the
    view's events); the empty `comboStart` and `goldenAppear` slots filled. A skipped reveal (a tap, or Reduce
    animations) plays no star or badge sounds; the level-complete jingle still plays.
  - **Settings layout:** language (label 345, buttons 250), sound (50), Kurangkan animasi (−150), Reset and Clear
    leaderboard (−270), status (−360).
  - New Malay string (draft): "Kurangkan animasi" (191 keys per language).
  - Code: 3 new scripts (`MotionSettingsService` with `IMotionSettings` and `MotionPreference`, `MenuIdleMotion`,
    `ListStagger`); 18 changed (A4; `BinView`: with Reduce animations the points over a bin fade without rising). No new unit tests: the step changes only how things look; the logic it touches is
    already covered (226 tests). Assets: `Systems.prefab` (MotionSettingsService), `UI_ResultsPanel` (CanvasGroup on
    the button row), `MainMenu` (MenuIdleMotion; decorative bins pivoted at their base), `Achievements`,
    `Leaderboard`, `RecyclingGuide` (ListStagger; the detail's CanvasGroup), `Settings` (the new row and the
    re-spacing), `AudioConfig.asset` (5 slots), 5 sounds in `Audio/SFX/`, both string tables.
  - Tested: 226 / 226 unit tests. Play Mode (A10), with values read frame by frame: the menu motion, the press and
    spring-back, the list stagger, the Guide fade, the countdown punch and fade, the score count-up, the clock pulse,
    the life-lost flash, the full results reveal with its sound events, tap-to-skip, pause during the countdown, and
    Reduce animations (a cut, a still menu, an instant list and results card); Settings in English and Malay
    (screenshots). No errors from the game in the Console.
  - Issues: "Bunyi" sat only about 10 px under the language buttons after the re-spacing; the language block was moved
    up 15 px. One of my own test scripts threw an exception (it looked for the menu before it had loaded); the game was
    not involved.
  - **Follow-up the same day (the developer's request):** the Reduce animations control became a **checkbox** that can
    be ticked or cleared, instead of a button reading "Hidup" / "Mati". The row is "[ ] Kurangkan animasi": a white
    box with a dark outline and a teal tick (`PH_Check`); a click on the box or the label ticks it. `SettingsView` now
    has a `Toggle` and reports `ReduceMotionChanged(bool)`; `UiClickSound` also works on checkboxes, so ticking makes
    the click sound. The `settings.on` / `settings.off` texts were removed (191 keys per language). Tested: 226 / 226;
    Play Mode (A10): a click on the label ticked it (setting on, saved, one click sound), it stayed ticked after leaving
    and coming back, a click on the box cleared it; English and Malay screenshots; no Console errors. The Editor's
    saved data was restored to its state before the check (the developer's own 78 % music volume kept).
- **Steps 7–8:** to come (version 1.4 and builds; logs).

#### Iteration 13: 3D items and bins, six item swaps, no contamination rate (2026-10-29, v1.5)
- **Goal:** the developer's request (29 Oct): put v1.4's steps 7 and 8 on hold, commit and push v1.4, then build
  v1.5: apply `GAME_UPDATE_2026-10-24.md`; swap the waste items and bins to the developer's 3D models; open a bin's lid
  while an item is dragged over it and close it when the item is dragged away; make the 3D items spin slowly; and give
  each item a white highlight at its edge that also serves as its timer, turning yellow, orange and red before it
  disappears.
- **The developer's answers (29 Oct):** Version 1.4 (Android 5) before the commit and 1.5 (Android 6) at the end; a
  slow turntable spin while the item is on screen, stopped while it is dragged or the game is paused, and still with
  Reduce animations; hide the models' English title and keep the game's own name tag (Malay / English); **scrap the
  blink and the card frame**; the highlight copies the Roblox ProximityPrompt: it follows the item's outline and works
  like a fill bar that **drains clockwise from 12 o'clock**; white until half the time is left, then yellow (50 %),
  orange (30 %), red (15 % to empty); golden items keep their glow and sparkle. Later the same day: **a golden item's
  outline drains faster because it is rare** (chosen: it lasts 60 % of a normal item's time), and update the report's
  markdown files.
- **Decision numbers:** the 10-24 update calls its decisions D42–D44, but those were already used (Iteration 12). They
  became **D45** (item swaps), **D46** (Blender 3D art) and **D47** (contamination rate and bin meters removed); the 3D
  presentation is **D48** (§A6).
- **Part 0, v1.4 committed (done 29 Oct):** Version 1.4 and Android code 5 set; the docs brought up to date; commit
  `aa737ee` "Recreo v1.4" (653 files, the v1.3 work included) pushed to the private GitHub backup.
- **Part A, six item swaps (D45):**
  - Six new `WasteItemData` assets in the same level slots and catalog places: `plastic_milk_bottle` (Level 2 #9,
    Plastic & Metal, ★), `fruit_tray` (#23, Plastic & Metal, ★), `used_paper_towel` (#31, General, ★),
    `dirty_food_container` (#33, General, ★), `disposable_diaper` (#34, General, not tricky), `plastic_cutlery` (#36,
    General, ★). Tricky items stay 0 / 3 / 7. Level 2's bins now hold Paper 3, Plastic & Metal 5, Glass 4 items.
  - The six old item assets archived (not deleted) to `Archive/2026-10-24_items/` at the project root.
  - Text: the 12 old keys removed, the 12 new ones added (the update's Malay drafts); the Glass sentence is now "Botol
    dan balang kaca yang kosong boleh dikitar semula." / "Empty glass bottles and jars can be recycled." The other bin
    sentences and How to Play mention none of the removed items.
  - Tests that named old ids now use new ones: `ContentTests` (the 10 tricky ids), `GuideMessageTests`
    (`coffee_jar`), `RecyclingGuideTrackerTests` and `AchievementTrackerTests` (`used_paper_towel`).
- **Part B, contamination rate and bin meters removed (D47):**
  - Nothing else used the drop counts (stars and achievements use first-try accuracy), so they went too:
    `LevelResult` (wrong drops, all drops, percentage), `LevelModel` and `ChallengeModel` (`WrongDropCount`,
    `DropCount`, `ContaminationRate`, `PerBin`), the meter calls in `SortingController`, `ChallengeController` and
    `LevelFlowController`, `ResultsView`'s line, `BinView`'s meter, two `TextKeys`.
  - `Contamination.cs`, `BinContamination.cs` and their two test classes archived to `Archive/2026-10-29_contamination/`;
    the Challenge drop-count test removed.
  - `UI_ResultsPanel`: `Contamination` and `ContaminationNote` removed and the gap closed (card 1100 × 940; stars and
    badges at −455, golden line −425, leaderboard line −475, fact −645). `UI_Bin`: `Meter` removed. Strings
    `results.contamination`, `results.contaminationNote` and `bin.contamination` removed (188 keys per language).
- **Part C, the Blender pictures (D46):** the developer's 36 renders copied to `Art/Items/` (Sprite, max 512, no
  mipmaps) and set as every item's icon; the How to Play example item shows the newspaper render; the 36 Wikimedia
  placeholder photos archived to `Archive/2026-10-24_item_photos/` once a search showed nothing pointed at them (the
  How to Play scene still did; it was fixed first). The pictures show in the Recycling Guide and How to Play; in play
  the items are 3D.
- **Part D, live 3D (D46, D48):**
  - **Rendering:** a second URP renderer, `Renderer3D` (Universal Forward, renderer index 1; the 2D renderer stays the
    default), a `Models3D` layer (8), and a `ModelStage` in Gameplay and Challenge (5000 units to the side, a key and a
    fill light). Each item and bin gets a small orthographic camera that draws only that layer into a render texture
    with a transparent background; a `RawImage` in the UI shows it. The UI, drag and drop and every animation stay 2D.
  - **Assets:** the 36 item FBX and the 4 bin FBX (`FBX/Bins_v2`) copied to `Art/Models/`; textures found by name
    (copied next to the models); 109 materials extracted as URP Lit, 8 of them set to transparent by hand (the PET
    bottle, the glass items, the rinsed and dirty containers, the fruit tray, the vinegar); every item and bin model
    assigned (`WasteItemData.model`, `CategoryCatalog.binModel`).
  - **Items:** spin 60° per second (one turn in 6 s) on game time; still while held or paused; held at a three-quarter
    angle with Reduce animations; framed so they never leave the picture while spinning. `UI_ItemCard` lost its `Frame`
    and `Face`; its `Body/Model` RawImage is 240 × 240.
  - **Timer outline:** a new UI shader, `Recreo/UI/ItemOutline`: it paints the empty pixels within 5 texels of the item
    (so the outline follows the item's shape), shows only the part from `1 − fill` to 1 clockwise from 12 o'clock, and
    adds a thin soft dark edge outside it so the white outline also shows on the light backgrounds (my addition, after
    the white edge was faint on the campus photo; the developer can turn it off with one value). The colour comes from
    `LifetimeColour` (white above 55 %, yellow at 50 %, orange at 30 %, red from 15 %; tested). `ItemFieldPresenter.Tick`
    passes time left ÷ lifetime every frame; `ItemWarned` still fires at 2 s for its (empty) sound slot.
  - **Bins:** the 3D bins with their English title hidden and the game's name tag on the label panel; the lid
    (`<NAME>_LidHinge`) turns −110° over 0.2 s when an item is dragged over the bin, closes when it leaves, stays open
    0.35 s while a dropped item goes in, and every lid closes when a drag ends elsewhere (game time; instant with
    Reduce animations). `UI_Bin`: `Body/Model` RawImage 400 × 500 (the can draws about 180 × 330 with its bottom
    quarter off-screen, as D26); the points text moved up to 210.
  - **Golden items (D40 changed):** `ChallengeConfig.goldenLifetimeFactor` = 0.6; `ChallengeModel.TryMakeGolden`
    multiplies the golden item's lifetime and time left by it, so its outline drains about 1.7 × faster (tested).
  - **Bin pictures:** the 4 bins rendered once in Unity to `Art/Bins/` (512 × 512, lid shut, no title) and set as
    `CategoryCatalog.binPicture`; used for the main menu's decorative bins (now 240 × 240) and the How to Play cards
    (`CategoryCardView` takes a picture), as the bins' look in the Editor, and as the fallback without a model stage.
  - **The bins in the Editor (the developer's question, 29 Oct: why can't I see the bins in the Scene view?):** the 3D
    bins only exist in Play Mode, and outside it each bin's empty `Model` RawImage drew a white box; the four joined
    into one white rectangle over the bins. `Body/Model` now starts switched off in `UI_Bin` (`BinView.Setup` turns it
    on) and each scene bin's `Body` shows its picture, so the Editor shows the bins; `BinView.Setup` also takes the
    picture for the no-stage fallback.
- **Code (A4):** new `ModelStage` (with `ModelSlot`), `LifetimeColour`, the `ItemOutline` shader and material,
  `LifetimeColourTests`. Changed: `WasteItemData`, `CategoryCatalog`, `ChallengeConfig`, `ChallengeModel`, `FieldItem`
  (`LifetimeSeconds` settable inside the game assembly), `DraggableItemView` (rewritten), `BinView`, `Bins`,
  `ItemLayerView`, `ItemFieldPresenter`, `CategoryCardView`, `HowToPlayController`, `LevelModel`, `LevelResult`,
  `ResultsView`, `SortingController`, `ChallengeController`, `LevelFlowController`, `TextKeys`,
  `MotionSettingsService` (comment), `Recreo.asmdef` (the URP runtime references), tests. Archived: `Contamination`,
  `BinContamination`, `ContaminationTests`, `BinContaminationTests`.
- **Version:** Player Settings 1.5, Android code 6 (set at the end, as agreed).
- **Tested:** 221 / 221 Edit Mode tests (226 − 16 contamination tests − 1 drop-count test + 8 `LifetimeColour` + 2
  golden lifetime + 2 content checks). Play Mode (A10): Level 1, Level 3 and Challenge runs; spin, pause, held items,
  Reduce animations and the lid sequence read back as values; the timer outline, the golden glow, the missed flight,
  the results card without the contamination line, the menu, How to Play and the Recycling Guide in screenshots;
  English and Malay; 16:9 and 19.5:9 (2340 × 1080); frame time in the Editor about 5.3 ms CPU, 1.3 ms GPU. The Editor's
  PlayerPrefs restored afterwards (checked identical).
- **Issues found and fixed (A10 defects 15–19):** the models showed their backs; their textures were missing on
  import; the lid didn't open (the hinge is named `PAPER_LidHinge`, not `LidHinge`); the bins drew at about half the
  old width with the name tag half off the label panel; and the white box over the bins in the Editor.
- **Not done:** Level 2 not played since the swap; a real mouse or touch drag; every model watched spinning by eye; the
  3D frame time on the web build and a phone (with the builds, on hold). v1.5 not committed.

#### Iteration 14: The sandbox, every value adjustable by hand (2026-10-30, still v1.5)
- **Goal:** the developer's request (30 Oct): "Is there a sandbox setting where I can adjust waste item size and the
  waste item disappear time? Make sure everything can be adjusted manually by me just in case something doesn't look
  right", and add the rule to `UNITY_ARCHITECTURE.md` for future scripts and mechanics.
- **What existed:** the item lifetimes were already Inspector values (each `LevelData`, `ChallengeConfig`). The item
  size was not one setting: `ItemLayerView.itemSize` only spaced the items out and the card's real size was fixed in
  `UI_ItemCard`; the 3D values sat on each scene's `ModelStage` (two copies), and the outline colours, the item
  warning time, the spawn spacing, the clock's red time and the pause before the results were code constants.
- **Built:**
  - `PlayFieldConfig` (Data, `Data/Config/PlayFieldConfig.asset`): item size and the 3D picture's overhang, spawn
    spacing, warning time; the 3D items (picture size, camera angle, padding, spin, resting angle); the timer
    outline (width, dark edge, colour stops and colours); the 3D bins (size on screen, picture width, camera angle,
    padding, turn, lid angle and timing); rendering (renderer, layer, anti-aliasing, ambient); the clock's red time
    and the pause before the results. Every field has a tooltip, a range and the shipped value as its default.
  - The values are read while the game runs: `GameplayInstaller` and `ChallengeInstaller` pass the asset to
    `ItemFieldPresenter` (size, spacing, warning, outline style, colours through `LifetimeColour.For(f, config)`, the
    results delay), `TimerController` (red clock) and, through the presenter, `SortingController` and
    `ChallengeController`; `ModelStage` holds it itself (it needs many values every frame); `BinView` reads the lid and
    size from the stage. `DraggableItemView` gained `SetSize`, `SetOutlineStyle` and `SetTimeLeft(fraction, colour)`.
  - **Recreo → Sandbox (tuning)**, an Editor-only window (`Editor/SandboxWindow.cs`, assembly `Recreo.Editor`) with
    five tabs: Items & 3D (`PlayFieldConfig`, with Reset to defaults), Levels (the three `LevelData`, where each
    item's lifetime is), Challenge, Scoring, and Feel (the item and bin prefabs' animation values). It draws the normal
    Inspectors, so it adds no rules.
  - `UNITY_ARCHITECTURE.md` §9 (new): where each kind of value lives, what isn't allowed (constants and per-scene
    copies of tunable values), the six steps to make a value tunable, and why an asset (its Play Mode changes are
    kept). Checklist, folder map, assemblies and the worked example updated; sections renumbered 10–14.
- **Tested:** 223 / 223 Edit Mode tests (+1 `LifetimeColourTests`: the defaults are the developer's stops; +1
  `ContentTests`: the asset's values work). Play Mode (A10): Item Size 260 and Spin 0 set on the asset during a
  Challenge run: the next item appeared at 260 px (its 3D picture 310 px) and the items stopped turning; both set back
  and checked equal to the defaults. The window's tabs seen in screenshots. No Console errors.
- **Found:** the Editor's saved progress had changed since 29 Oct (new achievements, a Challenge best of 200, a new
  nickname and leaderboard row, better personal bests): the developer's own play. It was left as it is; from now on a
  fresh backup is taken at the start of each session.
- **Not done:** Reset to defaults and Save clicked by a person.

#### Iteration 15: End Game, the nickname on the end card, four play-field extras, ARCS (2026-10-31, v1.6)
- **Goal:** the developer's requests (31 Oct): finish the sandbox notes; "remove the change nickname from leaderboard,
  it only able to change the name at the top"; when the player pauses and presses Menu "the game would also calculate
  the result" (rename it "End the game", with the usual end card); "add a skill check like dead by daylight … it reward
  player with more time or other reward"; brainstorm more mechanics; and, for the report (`FYP_Report_v11_REFINED_v2.pdf`),
  "ignore the IPO model framework since it will be removed later, I will use ARCS model as my framework", updating the
  Chapter 4 notes. The developer chose from the options offered: End in Journey = results, not a finish; End in
  Challenge = like time running out; the nickname asked on the Challenge end card; Perfect drop; Rescue, Mystery item
  and Freeze, in both modes.
- **Built:**
  - **End Game (D49):** the pause card's Menu became "Tamatkan Permainan" / "End Game". `PauseController` raises
    `EndRequested`; the installers connect it to `LevelFlowController.EndLevel` (unsorted items missed, no time bonus,
    "Level Ended", no best, rank-up, Journey mark or finish achievement) and `ChallengeController.EndNow` (as at 0:00).
    `LevelModel.EndEarly`, `LevelResult.EndedEarly`, `SortingController.EndEarly`, `AchievementTracker` skips ended
    levels; `PauseView.endButton` keeps the old reference through `[FormerlySerializedAs]`.
  - **Nickname (D50):** Change nickname and the Leaderboard scene's pop-up deleted; `ChallengeController` opens a
    `NicknamePrompt` ("Join the leaderboard") over the end card when a player with Journey finished but no nickname
    ends a run with points; Save enters that score at once (`ResultsView.SetLeaderboardLine`). A `UI_NicknamePanel`
    copy added to `Challenge.unity`.
  - **Perfect drop (D51; replaced later that day by the skill check quick-time event, D56, Iteration 16):** `SkillCheck` (Model) and `SkillRingView` (a ring with a green zone and needle on each
    bin's lid, its own canvas so the held item never covers it); `BinView` reports drag enter and exit;
    `ItemFieldPresenter` runs the check on game time and reports `perfect` with each drop; +3 points
    (`ScoringConfig`) or +2 s (`ChallengeConfig`); "+13 Tepat!".
  - **Mystery item (D52):** `TryMakeMystery` in both models (Level 2 on / after 5 Challenge sorts, 1 in 8, one at a
    time, never golden); `_Silhouette` in `ItemOutline.shader`; `DraggableItemView.SetMystery` / `Reveal`; +5 points or
    +1 s on a first try.
  - **Freeze (D53):** `FreezeCharge` (Model) and `FreezeController`; `ItemField.Frozen`; a snowflake `FreezeButton`
    (generated `PH_Snowflake`) under the pause button in both scenes, with a countdown; the F key through the Input
    System (`Recreo.asmdef` now references `Unity.InputSystem`); icy outlines while it runs.
  - **Rescue (D54):** a missed item stays tappable while it holds and flies to its bin ("Tap to rescue!");
    `ItemField.Return`, `FieldItem.Rescued`; half points, never a first try; the miss (and a Challenge life) counts only
    when it lands; `SortingController` was rewritten around `OnMissed` / `OnRescued` / `CountMiss`.
  - Five EventBus messages and `AudioConfig` slots, filled with Kenney CC0 sounds (§A8); 6 new strings, 2 removed and 1 reworded (192 per
    table); every new number in `PlayFieldConfig`, `ScoringConfig` or `ChallengeConfig`, so it shows in the Sandbox.
  - Version 1.6, Android code 7.
  - **Docs:** §A9 rewritten for ARCS (D55); D46 corrected (the item models were generated with Claude's help through
    a Blender add-on and checked by the developer; the bins are the developer's); the IPO wording in §A4 replaced;
    `GAME_SYSTEMS.md` sections 5.19–5.23; `REPORT_CHANGES.md` §8.
- **Tested:** 259 / 259 Edit Mode tests (+36: `SkillCheckTests` 6, `FreezeChargeTests` 6, `LevelModelTests` +12,
  `ChallengeModelTests` +5, `ItemFieldTests` +3, `AchievementTrackerTests` +2, `LevelResultTests` +1,
  `ChallengeComboGoldenTests` +1). Play Mode checks in §A10 (End Game in Levels 1 and 3 and Challenge; the nickname
  prompt; Perfect drop; Mystery, Freeze and Rescue in Level 2 and Challenge; English and Malay). PlayerPrefs backed up
  at the start and compared after each test session: identical.
- **Issues found:**
  - The old Menu bug couldn't be reproduced: pressing Menu from code loaded the main menu in both modes, and no
    `LevelCompleted` or `ChallengeFinished` was published. Recorded as defect 20; the button no longer exists.
  - The nickname prompt would have opened after a 0-point run; guarded.
  - A missed item's outline would have been repainted every frame while it flew (it stays on the field to be
    tappable); the presenter now leaves rescuable items alone.
  - The F key couldn't be checked: the Editor sends keys only to a focused Game view.
- **Next:** the developer tests v1.5 and v1.6 (real mouse, F key, sounds by ear, Malay drafts) and says when to
  commit; then the builds (on hold).

#### Iteration 16: The skill check becomes a quick-time event, the Freeze meter (2026-10-31, still v1.6)
- **Goal:** the developer's feedback after playing v1.6 (31 Oct): "for the skill check, I actually don't want it to be
  that way, player won't have enough time to finish the level, the UI is small and blocked by the waste item the player
  dragged … Instead I want a quick time event, an item (placeholder) when player clicked (or tap), game is paused and
  player perform skill check (press space or tap), 5 times, the skill check become harder. More successful skill check
  mean better reward … with sound cue"; "the power up (freeze) should have a meter for player to track"; the
  leaderboard's empty text still told players to choose a nickname first; and, while planning, "make sure the QTE item
  spawn quantity can be controlled for each level in sandbox mode and any other relevant setting". The developer's
  answers: multiplier + time; once per level and more in Challenge; all 5 rounds played, hits counted; a ring around the
  Freeze button. Planned and approved before building.
- **Built:**
  - **Perfect drop removed (D51 → D56):** the ring on `UI_Bin`, `BinView`'s drag events and ring methods, the
    presenter's bin check, the `perfect` parameter, `SortResult.Perfect`, the perfect-drop points and seconds, the
    `feedback.perfect` string and the `PerfectDropped` event.
  - **Skill check (D56):** `SkillCheckSeries` (5 rounds, 1.6 s / 70° easing to 0.8 s / 30°, hits counted; reuses
    `SkillCheck`), `SkillTokenSchedule` (a level's count spread over its window; Challenge after 8 sorts, 1 in 4, 20 s
    apart, optional limit), `SkillMultiplier` (×1.2 … ×2 for the next 5 sorts that earn points);
    `SkillCheckController` (token, `Time.timeScale` 0, pause button off, rounds on real time, at most 0.05 s a frame,
    result 1.4 s), `SkillTokenView`, `SkillCheckPanelView`; `LevelModel` / `ChallengeModel.ApplySkillReward`;
    `HudView.ShowMultiplier`; Challenge +1 s per hit. Prefabs `UI_SkillToken`, `UI_SkillCheckPanel` (its ring copied
    from the bin's), placed in both scenes; a multiplier line on the score row.
  - **Sandbox:** each `LevelData` has Skill Tokens (0–5, default 1), Skill Token From / To (0.3 / 0.7) and Skill Token
    Seconds (5); `ChallengeConfig` the spawn rules, the most per run, the multiplier table, sorts and seconds per hit;
    `ScoringConfig` the levels' table and sorts; `PlayFieldConfig` the rounds, timings and token look.
  - **Freeze meter (D57):** `FreezeCharge.Progress`; `FreezeController` pushes a `FreezeMeter` (charging, ready,
    running); `HudView` shows the button all through play with a filling ring (`Meter` over `MeterTrack`), greyed until
    full, pulsing when ready, draining while it runs; hidden between levels.
  - **Leaderboard text (defect 21):** `leaderboard.empty` now says to finish Journey, play Challenge and choose a
    nickname when the run ends.
  - Sounds: `skillToken` (`maximize_008`), `skillHit` (the old perfect-drop slot, `confirmation_003`), `skillMiss`
    (`error_004`), `skillDone` (`jingles_PIZZI05`), `skillPerfect` (`jingles_STEEL05`); 7 new strings, 1 removed, 1
    reworded (198 per table).
- **Tested:** 294 / 294 Edit Mode tests (+39: `SkillCheckSeriesTests` 8, `SkillTokenScheduleTests` 10,
  `SkillMultiplierTests` 9, `LevelModelTests` +5, `ChallengeModelTests` +3, `ContentTests` +3, `FreezeChargeTests` +1;
  −4 perfect-drop tests). Play Mode (§A10): the token, the paused game, the rounds, 3/5 and 2/5 results, "+14 ×1.4",
  Challenge 5/5 (+5 s, Malay), the meter at 3/5, ready and running, three tokens in Level 1 when set in the Sandbox,
  the Leaderboard text in both languages. PlayerPrefs backed up at the start; identical at the end.
- **Issues found:**
  - The first frame after the tap could carry a long real-time step and push the needle past round 1's zone (a
    test made it a miss). Fixed: a frame moves the needle at most 0.05 s (defect 22).
  - Starting the tests with an unsaved scene opened Unity's "Scene(s) Have Been Modified" dialog and stopped the Editor
    until the developer answered it (a tooling note, not a game defect).
- **Next:** the developer tests the skill check by hand (mouse, finger, Space) and listens to its sounds.

#### Iteration 17: Windows build of v1.6 for the lecturer (2026-10-31)
- **Goal:** the developer's request: "Can you build an .exe file for this game? I want to send it to my lecturer for him
  to test it", and to bring the logs up to date so a new session understands the context at once.
- **Built:**
  - `Builds/Windows_v1.6/Recreo.exe` (Windows 64-bit, all 8 scenes, version 1.6): **Succeeded**, 136.4 MB, 0 errors,
    0 warnings, 76 s, through `BuildPipeline.BuildPlayer` (started from the Editor after the scenes were checked saved).
  - `Builds/Recreo_v1.6_Windows.zip` (52.7 MB): the whole build in one `Recreo_v1.6` folder, without
    `Recreo_BurstDebugInformation_DoNotShip`; the archive checked as complete.
  - `GAME_SYSTEMS.md` §10.6: how to make a Windows build and what to tell a tester.
- **Tested:** the build started in a 1280 × 720 window: the main menu in Malay with "v1.6", Main → the mode choice →
  Kembara → Level 1 with its 3D items, bins and the Freeze button (screenshots). The player log has no game errors;
  Unity's analytics servers couldn't be reached (harmless offline). Mouse clicks reached the buttons. The developer
  then said they would test it themselves ("no need to test the game, I'll test it myself, I dont report anything that
  mean it's good"), so testing stopped there. The build's own saved progress (registry
  `HKCU\Software\DefaultCompany\Recreo`, separate from the Editor's) was backed up before the run and restored
  after (identical).
- **Note for testers:** the game is not signed, so Windows SmartScreen may say "Windows protected your PC": click
  **More info → Run anyway**. Unzip the whole folder first (the .exe needs `Recreo_Data`, `UnityPlayer.dll` and the rest
  beside it). Progress is saved per Windows user on that PC.
- **Next:** the developer sends the zip to the lecturer and tests it themselves; feedback comes through the developer.

#### Iteration 18: v1.6 committed; visual effects for the 3D items and bins (2026-11-03, the v1.7 work)
- **Goal:** the developer asked what post-processing and visual effects would hide the low-poly look and make the game
  look polished, whether it was a good time to add them (everything except the items and bins is still a placeholder,
  the bins have no logo yet, and a tutorial level is planned), and if so to make them switchable in the Sandbox. Then,
  mid-session: "commit v1.6 first".
- **The answer given:** full-screen post-processing can't reach the models (they are drawn into render textures, and
  the UI is on overlay canvases drawn after post-processing), so the effects belong where the models are drawn. Effects
  on the final 3D items and bins are worth doing now (they survive the art swap, and the look should be settled
  before the December beta); effects that depend on the backgrounds and UI (background blur, vignette, colour grading,
  particles) should wait for the final 2D art. The developer chose all four model effects, look first, tutorial after.
- **Committed (the developer's request):** "Recreo v1.6" (`9b8d1ea`, 749 files: v1.5, the sandbox and v1.6, with the
  `Archive/` folder as a backup); the docs' commit status updated first; no AI attribution. The developer pushes it.
- **Built (D58):**
  - `VisualEffectsConfig` (asset in `Data/Config/`), a sixth Sandbox tab, **Visual Effects**, with Reset to defaults.
  - **Toon shading:** a new URP shader, `Recreo/3D/Toon` (banded light from the key, fill and back lights, a crisp
    highlight, a rim, the studio reflection; URP Lit's property names, so a run-time copy of each material keeps its
    texture, colour and see-through settings). `ModelStage` swaps the models' materials for those copies, and back.
  - **Studio lighting:** a `BackLight` (directional, behind the models on the upper right, opposite the key light)
    under `ModelStage` in both scenes; a studio reflection cubemap made in code (`StudioReflection`) set as the
    scene's reflection while it is on.
  - **Sharper pictures:** render textures × 2 (items 512 × 512, bins 640 × 800) with mipmaps and trilinear filtering;
    the timer outline's widths are multiplied by the picture's scale so it looks the same.
  - **Soft shadows:** `Body/Shadow` in `UI_ItemCard` and `UI_Bin` with `ModelShadowView` and a new UI shader,
    `Recreo/UI/SoftShadow` (a blurred copy of the picture's shape), offset down and right.
- **Tested:** 301 / 301 Edit Mode tests (+6 `VisualEffectsTests`, +1 content check). Play Mode: Level 3 and Challenge
  in English with all four on, then toon shading, studio lighting and soft shadows switched off and on during play
  (screenshots compared); the values read back (textures, mipmaps, materials, reflection, globals, 8 of 8 shadows);
  studio lighting measured from the render textures (it changes the URP Lit and the toon versions); no Console errors;
  the Sandbox tab (screenshot). Details in §A10.
- **Issue found and fixed:** with the back light 27° above level and a 0.3 rim, the bins' lid tops washed out (the
  camera sees them from slightly above, so they caught both); the back light was lowered to 12° (0.7 bright) and the
  rim narrowed to 0.22, and those became the defaults.
- **Two slips during the session, both caught before saving:** a `??` on a Unity object (the rule in `CLAUDE.md`)
  left a light-less `BackLight` in the open Gameplay scene; and the config asset, loaded before a scene opened, was
  unloaded with it, so Challenge's slot stayed empty at first. Both redone and read back from the scene files.
- **Saved data:** the developer's PlayerPrefs were backed up first. The Level 3 test run (its items all missed while a
  screenshot was taken) unlocked "no_hints"; it was removed and the PlayerPrefs checked identical to the backup.
- **Not done:** Sharper pictures switched off live; a mystery, golden, missed or held item with its shadow; all 36
  models by eye; the frame time and memory on a phone or in the Web build; re-rendering the item pictures and bin
  stills with the new look (waits for the developer's choice). Not committed.
- **Next:** the developer compares the effects in the Sandbox and says which to keep and when to commit; then the
  tutorial level, designed with them first.

#### Iteration 19: v1.6 pushed; the menu look (2026-11-03, the v1.7 work)
- **Goal:** the developer's request: push v1.6 to GitHub; then, since D58 only reaches the 3D items and bins, add
  post-processing and visual effects to the menus too, switchable, without getting in the way of replacing the
  placeholder UI and backgrounds later. They also asked whether this log carries dates (it does: iteration headings,
  decision rows, test rows and the version table; kept that way).
- **The developer's answers (3 Nov):** all menu screens (not the in-game HUD or cards); all four effects (soft UI
  shadows, live 3D menu bins, vignette and gradient, real post-processing); switches in the Sandbox only (nothing in
  the game's Settings); push first.
- **Pushed:** `git push origin main` (`aa737ee..9b8d1ea`, "Recreo v1.6"). D58 and D59 stay uncommitted.
- **Built (D59):**
  - `UiLookConfig` (asset in `Data/Config/`), registered as a service by `SystemsInstaller` (new Ui Look slot on
    `Systems.prefab`); a seventh Sandbox tab, **Menu Look**, with the config (Reset to defaults) and the Volume profile.
  - **Soft UI shadows:** `UiSoftShadow` (a mesh effect: one extra quad in the element's own mesh, drawn first) and the
    `Recreo/UI/Shadowed` shader (`M_UiShadowed`): a soft rounded rectangle for sliced pictures, a blurred copy for
    simple pictures; `UiShadowGeometry` for the maths. Titles: `UiTextShadow` (TextMeshPro underlay).
  - **Backdrop:** `BackdropView` + `Recreo/UI/Backdrop` (`M_Backdrop`): a vignette and a gradient over the background.
  - **Menu 3D bins:** a `ModelStage` in `MainMenu` (copied from Gameplay with its three lights), `MenuBinView` on the
    four decorative bins, wired by `MainMenuInstaller`; `MenuIdleMotion` pops a bin's lid when it wiggles.
  - **Post-processing:** the six menu canvases drawn by their camera (Screen Space – Camera); camera post-processing on;
    a global `PostVolume` with `MenuPostProfile` (Color Adjustments, Bloom; Vignette present but off); `MenuPostView`
    switches it.
  - **Recreo → Tools → Apply menu look to open scene** (`MenuLookTool`, idempotent) set up the six scenes; shadows also
    on the `UI_AchievementRow`, `UI_LeaderboardRow`, `UI_CategoryCard` and `UI_GuideCard` (its Background) prefabs.
    `UI_Button` was left alone (the pause and results cards use it too); the menu copies have the shadow as overrides.
- **Tested:** 308 / 308 Edit Mode tests (+6 `UiLookTests`, +1 content check). Play Mode: the main menu with everything
  on and everything off (screenshots), the mode choice pop-up, How to Play, the Recycling Guide (after its fade-in),
  Achievements, Leaderboard and Settings (screenshots); a lid popping during a wiggle (seen in a screenshot); no
  Console errors. Details in §A10.
- **Issues found and fixed:** the vignette stopped at the main menu's green ground strip (the backdrop was under
  `Ground`; now above it, under the bins); the 3D menu bins were about 20 % bigger than the pictures (Menu Bin Scale 0.68);
  the saturation boost made the bins' yellow label neon (+10 → +4); a content check mistook a Light's `m_RenderMode` for
  a canvas's (it now reads Canvas blocks only). An error "More than one global light" came from opening Gameplay next
  to MainMenu while copying the stage, not from the game; it didn't come back.
- **Saved data:** compared with the session's backup: only Unity's test record and the developer's own new Level 1
  best (102 → 138, they were playing in the Editor at the same time) differ. `PlayFieldConfig` → Outline Width also
  changed to 12.16 by the developer; left as it is.
- **Not done:** a real mouse and the How to Play practice drag on the camera-drawn canvases; the Settings confirm pop-up
  and rows close up; Reduce animations; a phone and the Web build. Not committed.
- **Next:** the developer compares the menu effects and says which to keep and when to commit; then the tutorial level.

#### Iteration 20: Toon style dropdown, the main menu visible in Edit Mode, tidy folders (2026-11-04, the v1.7 work)
- **Goal:** the developer's request, passed on from a Gemini-written prompt: the main menu showed a white screen and
  "v1.5" in Edit Mode; make the 3D background, shader materials, post-processing and version text permanent scene
  objects and saved assets, visible without Play, with scripts using `[SerializeField]` references; a cartoonish shader
  chosen from a dropdown, with downloadable shaders to test; and (added mid-session) every asset in its proper folder.
- **Findings, explained to the developer:** the white screen was my D59 mistake. Empty RawImages (the Backdrop, the
  menu bins' Model and Shadow) draw as white boxes, the same mistake as on 29 Oct. The version label was plain scene
  text that only Play replaced. The post-processing Volume and profile were already permanent. The play field's items
  must stay runtime-created (they are spawned at random); fixed things can be authored.
- **The developer's answers (4 Nov):** permanent 3D rigs for the menu bins (the toon style applied in Play); all four
  shaders to test (Unity Toon Shader, NiloCat Toon Lit, a new Recreo Cel + Ink, DELTation Toon); one dropdown
  everywhere; move the Blender working folder and `Data/_Retired` out of Assets.
- **Built (D60):**
  - **Folders:**
    - the four `M_*.mat` → `Art/Materials/`; `MenuPostProfile` → `Art/PostProcessing/`; new `Art/RenderTextures/`,
      `Art/Materials/ToonStyles/`, `Art/Materials/Fonts/`, `Assets/ThirdParty/`. Moved with `AssetDatabase.MoveAsset`,
      so references kept their IDs;
    - `Assets/_Project/Recreo3DAsset/` → `BlenderSource/` and `Data/_Retired/` → `Archive/2026-10-07_retired_items/`,
      both by `git mv` (history kept; staged, not committed), after checking that no game asset referenced them;
    - the empty template folder `Assets/Scenes` removed.
  - **Toon styles:** `ToonStyle` list and `selectedStyle` in `VisualEffectsConfig`, drawn as a dropdown
    (`ToonStylePopupDrawer`); `ModelStage.ToonCopy` per style from a template material.
    - the new `Recreo/3D/Cel Ink` shader (two tones, an inverted-hull ink outline in pixels);
    - Unity Toon Shader 0.16.1-preview (package), DELTation Toon 0.4.8 (git package);
    - NiloCat Toon Lit (MIT, files in `Assets/ThirdParty/NiloCatToonLit/`);
    - a "None" entry.
  - **Edit Mode:**
    - `ModelRig` and `ModelStage.AdoptRig`; Recreo → Tools → Rebuild main menu bin rigs built four rigs with saved
      `RT_MenuBin_*` render textures;
    - backdrop, shadow and title-preset materials saved in all six menu scenes;
    - `UiSoftShadow` runs in Edit Mode (`UiLookSource`);
    - the main menu's ambient light and version text ("v1.6") saved.
- **Tested:**
  - 312 / 312 Edit Mode tests (+3 content checks, +1 `VisualEffectsTests`);
  - the folder moves first: 0 broken references, 28 / 28 content tests;
  - Edit Mode: the main menu rendered directly from its camera, showing the backdrop, 3D bins, shadows and v1.6 (the
    Game view itself doesn't redraw while Unity is in the background);
  - Play: every style picked during Level 3 (comparison screenshots); the main menu rigs on Cel + Ink; Console clean;
  - PlayerPrefs identical to the session's backup. Details in §A10.
- **Issues found and fixed:**
  1. `ModelRig` drew its camera during a script reload, before URP was ready. That broke URP for the session (black
     Game view, "Blitter is already initialized" thousands of times); it now waits and checks the pipeline, and a
     recompile reset URP.
  2. Cel + Ink drew a dark fill through see-through materials; the ink pass is now off for them (not seen since).
  3. NiloCat was washed out under the stage's four lights; its template was toned down (not seen since).
- **Not done:** DELTation's outline (needs a renderer feature); the toon style in Edit Mode (Edit Mode shows the models'
  own materials); a phone and the Web build. Not committed.
- **Next:** the developer picks a style and the effects to keep; then the commit and the tutorial level.

#### Iteration 21: Pixel Cel, UI ink, the Freeze liquid meter, bin glows, full bins (2026-11-04, the v1.7 work)
- **Goal:** the developer's requests (4 Nov): keep the Gemini prompt's rules in `CLAUDE.md`; the Cel + Ink look on the
  whole game; a new shader, a refined Cel + Ink with an intentional low-resolution look; the Freeze button as a circle
  that fills like a meter and glows when ready; a red, glowing cue on a wrong drop instead of the "ugly rectangle yellow
  highlight"; a new mechanic where bins get dirty and fill up, and a full bin must be held and emptied with a skill
  check; useful packages; and a prompt for editing the bins in Blender (logos, more polish, dirty and full versions).
- **The developer's answers (4 Nov):** the new shader on every 3D item and bin plus matching ink on the UI (no
  full-screen filter); low resolution on the 3D models only; a liquid fill from the bottom; a red flash on the wrong bin
  and a green glow on the correct one; only the full bin refuses drops; hold about 0.5 s, then one round with the game
  paused, a miss lets them hold again; Levels 2–3 and Challenge (4 / 3 / 4 items); UIEffect, UI Particle, Unity
  Recorder and any other free package that adds polish.
- **Finding, explained to the developer:** the yellow rectangle wasn't the wrong-drop feedback: it was the guide's hint
  on the *correct* bin (`BinView.SetHighlighted`), shown after repeated mistakes.
- **Built:**
  - **Rules:** a "Unity practice" section in `CLAUDE.md` (permanent things saved in scenes and assets and visible in
    Edit Mode, `[SerializeField]` references, only spawned things made at run time, assets in their folders, check Edit
    Mode too), and a memory entry.
  - **Packages:** UIEffect 5.11.7, ParticleEffectForUGUI (UI Particle) 4.14.2, SoftMaskForUGUI 3.6.5 (all mob-sakai,
    MIT, git packages) and Unity Recorder 5.1.7; each compiled with a clean Console.
  - **D61:** the `Recreo/3D/Pixel Cel` shader (`ToonPixelCel.shader`: light, mid and a coloured shade, colours
    posterized to 7 levels per channel, a crisp rim band, ink in pixels) and its template `TS_RecreoPixelCel`, first in
    the style list and selected; `ToonStyle.pixelSize` (Pixel Cel 4, others 1), sent to the shaders as
    `_RecreoPixelSize` by `ModelStage`; `ItemOutline.shader` and a new `Recreo/UI/PixelSample` material
    (`M_PixelSample`, on the bins' Model RawImages in `UI_Bin` and the main menu) sample the pictures in coarse pixels.
    UI ink: `UiSoftShadow` draws an ink ring (rounded rectangles and sprites; `UiShadowed.shader` marks 3 and 4),
    `UiTextShadow` a TextMeshPro outline on titles, set in `UiLookConfig` → UI ink outlines; `UiSoftShadow` added to
    the `UI_Button` prefab (every button in the game) and Recreo → Tools → Apply UI decor to open scene (play screens)
    run on Gameplay and Challenge.
  - **D62:** `Recreo/UI/Liquid Fill` (`LiquidFill.shader`, `M_LiquidFill`): the round Freeze button's `Liquid` fills from
    the bottom with a gentle wave; when ready a halo (`FreezeGlow`) pulses, a UIEffect shine sweeps the icon and a UI
    Particle sparkle (`UI_SparkleBurst`) plays once. The ring (`Meter`) was removed. Colours in `PlayFieldConfig`.
  - **D63:** `ModelGlowView` on `UI_Bin` → `Body/Glow`: a blurred, coloured copy of the 3D bin; red flash on a wrong
    drop (0.55 s), green pulse on the guide's hint. The flat highlight stays only for a bin without 3D.
  - **D64:** `BinFill` (model), `BinFillController` (shared by both modes, like `FreezeController`), `BinView` hold
    (`IPointerDownHandler`, `IPointerUpHandler`), its Full tag, hold ring and sparkle, `ModelStage.SwapModel` and
    `CategoryCatalog` → dirty and full models (empty until the art exists; meanwhile the bin is tinted towards a dirt
    colour), `ItemFieldPresenter.Refuse`, `BinFilled` and `BinEmptied` events with two sound slots, five text keys
    (Malay drafts), `LevelData.binCapacity` (0 / 4 / 3) and `ChallengeConfig.binCapacity` (4).
  - **Blender prompt:** `BlenderSource/PROMPT_bins_v3_logos_dirty_full.md` (logos, polish, `_Dirty` and `_Full`
    versions, the names and settings that must not change, and how to bring them into Unity).
- **Tested:** the code and the shaders compile (no messages). **Not yet:** the Edit Mode tests (the Editor closed as
  the run started; result unknown), and every Play check. Nothing in this iteration is ✅ yet.
- **Not done:** the soft list edges with SoftMaskForUGUI; the dirty and full bin models (waiting for the developer's
  Blender work); phone and Web. Not committed.
- **Next:** reopen the project, run the tests, check the four changes in Play and Edit Mode, then the developer's verdict.
- **Update (evening, Iteration 22):** the tests ran (323 / 323) and the checks were done after the developer's own test;
  see Iteration 22.

#### Iteration 22: per-style settings, the Sharper pictures fix, full-bin fixes (2026-11-04 evening, D65)
- **Goal:** the developer played D61–D64 and asked (4 Nov, evening): "add a setting to control setting for each shader
  if possible, the pixel cel shading look good but the asset look too pixelated now. Turning on sharper picture also
  for some reason make it more blurry. Then, I tested the game and for some reason, the trash filled up meter is shared
  across level and the trash filled up way too quickly, is there setting to control this in tuning (sandbox) setting?"
  Also: keep every markdown file up to date so a new chat session can pick up at once and for the report.
- **The developer's answers:** only sorted items fill bins (misses no longer do; a Sandbox switch can turn them back on);
  capacities: first "double them" (0 / 8 / 6, Challenge 8), then, after Claude corrected its own advice (at 8 no Level 2
  bin could ever fill: its fullest bin, Plastic & Metal, gets 5 items), **Level 2 4, Level 3 6, Challenge 8**.
- **Found:**
  - *"Shared across levels":* `BinFillController.Reset` (level end, restart) closed the check but left the bins full and
    dirty until the next level's "Go", so the next level's 3-2-1 (and the results) showed the old "Full!" tags and dirt.
  - *Too fast:* with misses counting and 4 / 3 / 4, nearly every bin filled. Items per bin: Level 2 Paper 3, Plastic &
    Metal 5, Glass 4; Level 3 Paper 3, Plastic & Metal 3, Glass 2, General Waste 10.
  - *Sharper pictures blurrier:* the pixel block size was Pixel Size × the *current* Picture Scale for every picture,
    but each picture keeps the scale it was made with, so switching Sharper pictures on during play doubled the blocks
    of the pictures already on screen; and the ink outline was measured in render-texture pixels, so in a 2× picture it
    was half as thick and broke up inside the blocks.
  - *While testing the new Sandbox section:* a style's template values never reached the models (`ToonCopy` →
    `CopyPropertiesFromMaterial(own)` reset them to the shader's defaults); unnoticed because both Recreo templates
    still had the default values.
- **Built:**
  - `BinFillController.Reset` empties every bin; `AddMissed` (counts only with `PlayFieldConfig` → **Misses Fill Bins**,
    new, off); `SortingController` and `ChallengeController` call it for a landed miss. `Level_3` Bin Capacity 6,
    `ChallengeConfig` 8 (and its code default); Level 2 stays 4.
  - `ModelStage`: the globals `_RecreoItemTexel` and `_RecreoBinTexel` (one texel of a normal-size picture) instead of
    multiplying the pixel size; `_RecreoPictureScale` set before each of its cameras draws
    (`RenderPipelineManager.beginCameraRendering`, `cameraScales`); `RefreshStyles()` (a static version number; the
    stage remakes its toon copies); `KeepStyleValues` (puts the template's own values back after copying the model's).
    `ItemOutline.shader` and `PixelSample.shader` use the texel globals; `ToonPixelCel.shader` and `ToonCelInk.shader`
    multiply the ink width by the picture scale.
  - `SandboxWindow.DrawStyleSettings`: *Selected style settings* at the top of the Visual Effects tab (Pixel Size and the
    template's shader values as a list, hiding the values each model overwrites); a change calls
    `ModelStage.RefreshStyles()`.
  - `TS_RecreoPixelCel`'s style: Pixel Size 4 → 2. `ContentTests`: capacities 0 / 4 / 6, Challenge 8, Misses Fill Bins
    off.
- **Tested:** 323 / 323 Edit Mode tests (twice, after the last code change too). Play Mode (Gameplay, from code: drops
  through `BinView.OnDrop`, the hold through `OnHoldCompleted`, presses through `OnPressed`): 11 s with no drops → 2
  misses, every bin still 0; sorts add one each; the 4th Plastic & Metal sort makes it full ("Full! Hold to empty"
  shown, tint (0.76, 0.71, 0.65)); a 5th drop is refused and the item stays on the field; the check opens with
  `timeScale` 0; a press outside the zone leaves it full and time returns to 1 after the result; a press in the zone
  empties it (tag off, tint white); restarting into Level 3 shows every bin at 0 during the 3-2-1 (capacity 6 after
  "Go"). Sharper pictures switched off (Level 2 restarted, 1× pictures) and back on mid-level: the item and the bins kept
  the same block size (bins pixel-identical in the screenshots). A template change (Palette Levels 7 → 3 → 7) reached
  all 80 model copies at once. The Sandbox section seen in a screenshot. Console clean; the saved data identical to the
  start-of-session backup (only the Test Runner's own entry differs).
- **Not seen:** a real mouse or finger hold; Challenge's full bins in Play; how Pixel Size 2 looks to the developer.
- **Next:** the developer's verdict.
- **Committed (same evening):** the developer asked to commit and push. v1.6 was already committed, so this is v1.7:
  Player Settings → Version 1.7, Android version code 8, and the main menu's saved version text `v1.7` (ContentTests
  checks it; 323 / 323 afterwards); committed as "Recreo v1.7" and pushed to GitHub.

#### Iteration 23: editor-first fixes (2026-11-08)
- **Goal:** the developer asked Claude to "develop this like a human" and gave "Unity Editor-First Development Rules"
  to keep in `CLAUDE.md` (permanent content authored in Edit Mode as saved objects and prefabs, serialized references,
  no permanent UI built in code, runtime creation only for dynamic things, save and confirm, validate in Edit and Play,
  preserve working content, report the changed objects per feature), and to be told what was already done. Then:
  "do 1, 2, 3 and 4" (the four gaps the audit found).
- **Audit (before any change):** already in place: every screen, the HUD and its panels, the bins and the main menu's
  3D bins are saved scene content; scripts use `[SerializeField]` slots (the only lookup is the UI look config in Edit
  Mode); no permanent UI is built in code; hidden panels are saved switched off in place. Runtime creation only for
  spawned items, pooled 3D item slots, data-driven rows and cards, the Systems prefab and per-instance material copies.
  Edit Mode: the main menu looked as in Play; Gameplay showed flat bins, no background and no Freeze button.
- **Built (and the persistent objects):**
  1. **Bin rigs in the play scenes.** New tool **Recreo → Tools → Rebuild play field bin rigs (open scene)**
     (`MenuLookTool.RebuildPlayBinRigs`; the rig-building code is now shared with the main menu's tool as
     `BuildBinRig`, and `RigTexture` takes a name prefix). Run in both scenes, it made `ModelStage/BinRigs/BinRig_Paper`,
     `_PlasticMetal`, `_Glass`, `_General` (each `ModelRig` + `Pivot` + the bin FBX instance + `Camera`), the assets
     `Art/RenderTextures/RT_PlayBin_<Category>.renderTexture` (shared by both scenes), and scene overrides on each
     `PlayArea/Bins/Bin_<Category>` (`UI_Bin` instance): BinView → Rig, `Body/Model` texture and on, `Body/Shadow`
     texture and `M_SoftShadow`, `Body` see-through. Code: `BinView` (new `rig` slot; `Setup` adopts the rig, renting a
     slot only as a fallback), `ModelStage.AdoptRig` (refuses an incomplete rig), `ModelRig` (comment).
  2. **Freeze button:** `GameplayCanvas/HUD/FreezeButton` saved switched on in Gameplay and Challenge (`HudView.Awake`
     already hides it in Play until the meter shows; no code change).
  3. **Scenery:** Gameplay's `Scenery/Picture` saves Level 1's `BG_Campus` (aspect 1.778), with `Picture` and `Tint` on;
     each level still sets its own picture in Play. Challenge has no scenery.
  4. **List items:** `UI_GuideCard.prefab` got a `CanvasGroup` (the two row prefabs had one); `ListStagger` keeps its
     fallback but warns in the Editor.
  - `ContentTests` +3 (the rigs, textures and Freeze button in both scenes; the saved background; the list prefabs'
    `CanvasGroup`). `CLAUDE.md` → "Unity practice: editor-first development"; memory updated.
- **Tested:** 326 / 326 Edit Mode tests. Edit Mode screenshots (`capture_scene_view` with the overlay canvas): Gameplay
  shows the campus background, the Freeze button and the four 3D bins; Challenge its four 3D bins with soft shadows.
  Play (Gameplay, Level 1): no bin slot made at run time (3 item slots only); every bin's slot is its rig with the toon
  style; Glass and General hidden as Level 1 asks; the Paper lid opened 110°; `SwapModel` replaced a rig's model (the
  path the dirty and full bins use); the bins looked as before in a screenshot. Console clean; saved data identical to
  the session's backup.
- **Not seen:** Challenge in Play with the rigs (only Edit Mode); a dirty or full model on a rig (no art yet).
- **Next:** the developer's check and the commit when they say so.

#### Iteration 24: 3D diorama backgrounds, the main menu (2026-11-08, D66)
- **Goal:** the developer: "I also wanted a 3d Background for each level and main menu, but would this make website and
  android version laggy? Let's discuss first, since I wanna make it look beautiful", then "I also wanted a lighting,
  bloom and shaders that look nice to see", and after the plan: "proceed, don't make the diorama too low poly".
- **The developer's answers (plan, 8 Nov):** a diorama look; live but refreshed slowly; subtle motion; toon, softer,
  tilt-shift; rich effects with a lighter Web/Android setting; Claude builds the dioramas fully in Blender; the menu a
  town recycling corner; Challenge plain for now; design first, measure later.
- **Built (and the persistent objects):**
  - **Blender** (through the Blender MCP, Blender 4.4.3): `BlenderSource/Dioramas/Diorama_Menu.blend`. It has:
    - seven two-storey shophouses (five-foot way, pillars with capitals, signboards, rolling shutters and lit
      shopfronts, upper windows with shutters, parapets, pediments, terracotta roofs with tile rows and ridge caps,
      air-conditioners);
    - 14 red lanterns, a street with yellow-and-black kerbs and drain covers, street lamps, overhead wires on poles;
    - four trees, nine potted plants, a bench, a bicycle, a recycling drop-off (cardboard bundles, a crate of
      bottles, a sign);
    - a skyline, hills, four clouds, a gradient sky and the `DioramaCamera`;
    - about 97k triangles.

    Brief for all four: `BlenderSource/PROMPT_dioramas.md`. Export: `Art/Models/Dioramas/Diorama_Menu.fbx` (the still
    parts joined into three meshes, 31 moving parts, the camera).
  - **Unity, new:**
    - `Art/Shaders/Diorama.shader` (toon, vertex colours, shadows, haze, wind, glow, unlit sky, DepthOnly and
      ShadowCaster passes);
    - `Art/Shaders/DioramaView.shader` + `M_DioramaView.mat` (tilt-shift, softening);
    - `Scripts/Data/DioramaConfig.cs` + `Data/Config/DioramaConfig.asset`;
    - `Scripts/Features/Gameplay/View/DioramaRig.cs`, `DioramaMotion.cs`;
    - `Assets/Settings/RendererDiorama.asset` (renderer index 2, post-processing);
    - `Art/Materials/Dioramas/Menu/DIO_Solid|Foliage|Glow|Sky.mat`;
    - `Art/RenderTextures/RT_Diorama_Menu.renderTexture` (1280 × 720 HDR, mipmaps);
    - `Art/PostProcessing/DioramaPost_Menu.asset` (bloom, colour adjustments, neutral tonemapping);
    - the layer **Diorama3D** (9);
    - `Tests/EditMode/DioramaConfigTests.cs`.
  - **Changed:**
    - `Editor/MenuLookTool.cs`: Recreo → Tools → **Rebuild diorama rigs (open scene)**;
    - `Editor/SandboxWindow.cs`: `DioramaConfig` in the Visual Effects tab;
    - `ModelRig`: redraws in Edit Mode when its texture is released;
    - `ContentTests` +1.
  - **Scene `MainMenu`:**
    - `Dioramas/Diorama_Menu` (the rig: FBX instance, `Camera`, `Sun`, `Volume`);
    - `MainMenuCanvas/Diorama` (RawImage), above Background and Backdrop, below the bins;
    - `Ground` saved off (shown only with dioramas off);
    - Diorama3D removed from the other cameras' culling masks.
- **Found and fixed while building:**
  - the FBX camera's clip planes came in ×100 (near 30 m), so the street was cut away;
  - its physical camera's angle was copied for a 3:2 frame (too wide);
  - without a DepthOnly pass only the ink drew (the renderer primes depth);
  - the sky gradient was mostly out of view (redone);
  - the menu's own softening plus the diorama's washed it out (eased: saturation and contrast 1.05);
  - saving assets released the saved render textures (a black background and missing bins in Edit Mode until a
    reload: `DioramaRig` and `ModelRig` now redraw);
  - a `RenderSettings.sun` swap proved unneeded (an identical picture without it) and was writing the Sun into the
    scene: removed, and the scene's sun left empty as committed.
- **Tested:** 330 / 330 Edit Mode tests. Edit Mode: the diorama texture and the main menu with the bins on its pavement
  (screenshots). Play: drawn every 0.1 s with its camera off; a lantern swayed 2.75° and a cloud drifted 0.7 m in
  1.5 s; bloom on and hard shadows on the PC preset; the 3D bins unaffected by the diorama Sun. One draw ≈ 0.68 ms CPU
  in the Editor. Saved data unchanged.
- **Not seen:** the developer's look; the light preset by eye; Web and Android frame time (design first, the
  developer's choice).
- **Later the same day:** the developer saw two trees cutting through the overhead wires; the wires now hang only between
  the poles (x -12, 3, 12; the right pole moved in from 18), clear of both trees, and the FBX was exported again. The
  diorama helpers are now saved as `BlenderSource/Dioramas/dio_kit.py` (Blender had been restarted).
- **Next:** the developer's verdict on the look; then the campus, kitchen and gotong-royong dioramas and their wiring in
  Gameplay (`SceneryView` picks the level's rig; the photo stays as the fallback).

#### Iteration 25: the level dioramas, fog, no overlapping faces (2026-11-08, D66 continued)
- **Goal:** the developer: "Where's other background for each level?", then while it was built: "make sure that the
  environment look nice and pleasant to the eyes", "make sure nothing is overlapping for the diorama, such as fighting
  for X, Y or Z axis", "Make the diorama a bit more detailed too please, I said not too low poly", "Fix a few error
  like tree branches not connecting", and "Make the diorama have a more complex poly please … import some asset online
  if necessary … add some fog for render distance, which is adjustable in tuning mode (sandbox mode)". They also asked
  for the bin logos as a 2D image on each bin (not done yet, see Next) and what the slight camera shake on the main
  menu is called (answer: the camera sway, `DioramaConfig` → Camera Sway Degrees, 0.25°; 0 turns it off).
- **Built (and the persistent objects):**
  - **Blender** (through the Blender MCP; each level scene is made by a script, so it can be rebuilt and tuned):
    - `BlenderSource/Dioramas/build_campus.py` → `Diorama_Campus.blend` (Level 1): a faculty with a tiered limas roof,
      portico, sign and louvred windows; a covered walkway, lawn with grass, flower beds, flags, a wakaf, path lights,
      bollards, scooters and bicycles; hills and other blocks.
    - `build_kitchen.py` → `Diorama_Kitchen.blend` (Level 2): a cut-away Malaysian kitchen (gas stove and wok, sink under
      a grilled window with curtains, rice cooker, spice shelves, fridge, nako window, wall fan, door, kopitiam table
      with red stools); a garden outside with banana plants, palms and a laundry line.
    - `build_gotongroyong.py` → `Diorama_GotongRoyong.blend` (Level 3): terrace houses with porches, gates and cars; a
      road and drain; a playground; a khemah with drink coolers and bunting; rubbish bags, leaf piles, stick brooms,
      rakes, a wheelbarrow, a blank banner.
    - Triangles: menu about 117k (trees redone), campus about 222k, kitchen about 105k, gotong-royong about 214k (the developer asked for more detail; the budget went from about 150k to about 300k, which costs only on the 5 or 10 draws a second).
    - `dio_kit.py` gained: `clear_scene`, `prism`, `limb` (a cylinder from one point to another), `banana`, `frond`,
      `lawn_skin` (painted grass patches), `grass` (tufts on `DIO_Grass`), `zfight_report` (overlapping faces); trees
      rebuilt with limbs that grow from the trunk into the leaf clusters plus leaf tufts; palms with a continuous
      trunk and curved, folded fronds; rounder cylinders (32 sides).
    - **Main menu:** the overlapping faces fixed (shutters, pillar capitals, roof tile rows, parapet caps, window bars,
      pavement grooves), the trees rebuilt, exported again.
    - **Overlaps:** every diorama's `zfight_report()` is empty (two tiny hits under 0.002 m² left: a sign's crest and a
      kerb stripe's end).
    - **Online assets:** none used. The Blender MCP's asset libraries (Poly Haven, Sketchfab, Poly Pizza) are switched
      off in the add-on, the Unity Asset Store needs the developer's account, and free stylised models are mostly
      low-poly; detail was modelled instead.
  - **Unity:**
    - `SceneryView`: `levelDioramas` (element 0 = Level 1); `Show(levelNumber, sprite)` switches on only that level's rig
      and falls back to the photo and tint. `LevelFlowController.StartLevel` passes the level number.
    - `DioramaRig`: `ShowNow()`; `dioramaName`; `ApplyFog()` (the config's fog on its renderers through a
      MaterialPropertyBlock, and its camera's clear colour; Edit Mode redraws when the fog changes).
    - `DioramaConfig`: `DioramaFog` (on, colour, start, end, strength) per diorama, `FogFor(name)`. Shown in Sandbox →
      Visual Effects.
    - `Diorama.shader`: Ink Width 0 draws no outline at all.
    - `Editor/MenuLookTool.cs`: Gameplay pictures (`Scenery/Diorama_<Name>`, photo and tint as fallbacks, only Level 1
      saved on), `SceneryView.levelDioramas`, an AspectRatioFitter (Envelope Parent, 16:9) on every diorama picture
      (the menu's too), the rig's diorama name, the `DIO_Grass` material; fixed: its culling-mask step stripped
      Diorama3D from rigs saved off (`GetComponentInParent<DioramaRig>(true)`).
    - `ModelStage.OnDestroy`: the same inactive-parent mistake tried to destroy the saved `RT_PlayBin_*` textures of
      hidden bins when the scene closed ("Destroying assets is not permitted", 4 errors, since Iteration 23); fixed.
    - New assets: `Art/Materials/Dioramas/Campus|Kitchen|GotongRoyong/DIO_*.mat` (5 each), `DIO_Grass` for all four,
      `Art/RenderTextures/RT_Diorama_Campus|Kitchen|GotongRoyong`, `Art/PostProcessing/DioramaPost_Campus|Kitchen|GotongRoyong`,
      `Art/Models/Dioramas/Diorama_Campus|Kitchen|GotongRoyong.fbx`.
    - Scenes: **Gameplay** → `Dioramas/Diorama_Campus` (on), `Diorama_Kitchen`, `Diorama_GotongRoyong` (saved off),
      `Scenery/Diorama_<Name>` pictures, `Scenery/Picture` and `Tint` saved off, `SceneryView.levelDioramas`.
      **MainMenu** → the rig rebuilt (new export, fog name), `Diorama` picture with its AspectRatioFitter.
    - Tests: `DioramaConfigTests` +6 (fog), `ContentTests` +4 (each level's diorama assets and wiring).
  - A mis-named export (`Diorama_DoorFrameT.fbx`, a loop variable overwritten in the build) was moved to
    `Archive/StrayExports/` before Unity imported it.
- **Tested:** 340 / 340 Edit Mode tests (after +6 `DioramaConfigTests` and +4 content checks). Each level diorama rendered in Unity (texture screenshots). Play: Level 1 showed the campus behind the HUD with the bins on the plaza; `SceneryView.Show(2)` and `Show(3)` switched to the kitchen and the taman (screenshots). After the fix, no errors on leaving Play. Saved data unchanged (only Unity's own session keys and the test runner's record differ).
- **Not seen:** the developer's look at the three levels; a full play-through of Levels 2–3; the fog tuned by eye in
  the Sandbox; Web/Android frame time with the heavier scenes.
- **Next:** the bin logos (a 2D logo image on each bin's label panel through its UVs: the developer asked on 8 Nov);
  the developer's verdict on the dioramas (if the HUD text is hard to read over the busy tops, a soft band behind it
  is an option to propose); enabling an asset library in the Blender MCP add-on if they want online models.

#### Iteration 26: sharper dioramas, more settings, the menu's bins in the scene, no visible edges (2026-11-08, D66 continued)
- **Goal:** the developer: "Please adjust the background, it look low resolution right now, make it adjustable in tuning
  along with other relevant setting that should be there. For the four bin in the main menu, can you place it in the
  background inside the Main Menu background? Also, add more polygons budget for more detailed and nicer background.
  Inside some background, I can see pass the boundary at the edge of the screen where player shouldn't see. After that I
  will review, then we proceed to bin logos later."
- **Built (and the persistent objects):**
  - **Sharper picture:** each preset now has **Resolution** (picture height, 16:9), **Anti-aliasing** and **Grass**: PC
    2560 x 1440, 4x; Web/Android 1280 x 720, 2x. In Play the rig draws into a texture of that size (made at run time
    when it differs from the saved one, released when the rig switches off). The saved `RT_Diorama_*` textures are now
    1920 x 1080, 4x (Edit Mode). The tilt-shift was eased (Blur 1.2, Focus Band 0.28), since its blur read as low
    resolution.
  - **Per-diorama look** (`DioramaConfig` → *Each diorama's look*, Sandbox → Visual Effects): the fog (as before) plus the
    sun's strength, colour, height and direction, shadow strength, bloom strength, exposure, saturation and ink width.
    `DioramaFog` became `DioramaLook` (the saved fog values carried over through `FormerlySerializedAs`).
  - **The main menu's bins in the diorama:** the four bin models (the developer's FBX) imported into
    `Diorama_Menu.blend`, their material colours turned into vertex colours, 1.6 m tall, two at each side of the near
    pavement (moved in from under the exit button after a first look). The UI bins (`MainMenuCanvas/…/BinsDecor`) are
    saved off and show only with dioramas off (the rig's fallback). While dioramas are on, the bins don't wiggle or pop
    their lids (they are part of the slowly drawn picture).
  - **No visible edges:** the menu's street, pavements, kerbs, drain covers and road markings now run to x +-60 with a wide
    ground under everything, plus two more shophouses at each end of the row; the near pavement reaches below the
    picture. The kitchen is now seen from inside: a ceiling (cornice, panel lines, two tube lights, a ceiling fan), side
    walls and floor past the picture's edges, the camera at eye height; outside shows only through the window. The
    room's shell uses a new material **`DIO_NoShadow`** (the tool switches its shadows off), so the ceiling doesn't
    shade the whole room.
  - **More detail:** menu: a kopitiam corner (marble tables, red stools), striped awnings over every shopfront, six
    scooters, two cars, planters (`BlenderSource/Dioramas/build_menu_details.py`); kitchen: a plate rack, a water
    dispenser, a plant shelf, a shoe rack. Triangles: menu about 242k, kitchen about 117k, campus about 222k,
    gotong-royong about 214k.
  - Fixes: a stray cone (left by a failed Blender call) inside a menu tree trunk, removed; the new shophouses' parapet caps
    moved off their neighbours'; `dio_kit.zfight_report(skip_down=False)` now also checks faces looking down (the
    kitchen's camera is under a ceiling).
  - Code: `DioramaConfig` (preset resolution, anti-aliasing, grass; `DioramaLook`, `LookFor`), `DioramaRig`
    (`ApplyResolution`, live texture, grass switch, `ApplyLook`), `Editor/MenuLookTool.cs` (saved texture size, the
    menu's `BinsDecor` as a fallback, `DIO_NoShadow`), `DioramaConfigTests` (+1, renamed to the look).
  - Scenes: MainMenu (rig rebuilt; `BinsDecor` saved off), Gameplay (rigs rebuilt). Assets: `DioramaConfig.asset`
    (presets, blur, band), `RT_Diorama_*` (1920 x 1080), `Art/Materials/Dioramas/<Name>/DIO_NoShadow.mat` (new).
- **Tested:** 341 / 341 Edit Mode tests. Play: the kitchen drawn at 2560 x 1440 (4x) behind Level 2's HUD; the main menu
  with its four bins in the scene and the UI bins hidden (screenshots). Console clean; saved data unchanged.
- **Not seen:** the developer's review; the light preset by eye; Web/Android frame time with the larger pictures.
- **Next:** the developer reviews; then the bin logos (they will also need doing on the menu diorama's bins).

#### Iteration 27: props that look like the real thing, connected and not clipping; the campus flags (2026-11-08, D66 continued)
- **Goal:** the developer, after looking at Iteration 26: "some of the asset look terrible, the motorcycle and bicycle is
  clipping in Main Menu background and University. The kitchen asset also look terrible and not connected, it suppose to
  look detailed, is it not possible without connecting to Image generation model? Fix the mistake in blender." Then:
  "Look at the kitchenware, some of it are so low-detailed and ugly, let's just make the asset appearance look more
  higher-poly, when you are making an asset please make sure one by one that it look like what it suppose to look. In
  the university background, the flag should have Melaka flag, Malaysia flag and Sabah flag, replace the three old
  flag. Then tell me, how to prompt you better for a better looking asset for my game?"
- **What was wrong:** the scooters and bicycles were a few boxes and torus rings. They were joined around their first
  part's middle, then moved by that middle, so they sank 0.3 m into the pavement or plaza. The cars sank 0.5 m into the
  road, the gotong-royong chairs 0.45 m into the lawn, the campus benches 0.48 m. The menu's scooters also stood inside
  the street trees' trunks. The kitchen was a 9.6 m hall with small, simple props standing apart (flat-board banana
  leaves, shelf brackets and a plate rack in the air). Joining parts also kept only the first part's bevel or
  subdivision and applied it to all of them.
- **Built (Blender, all through the Blender MCP; no image or 3D generator, no online assets: the add-on's libraries
  and generators are all off):**
  - **`dio_kit.py` (the kit), new tools:**
    - `lathe` (round things turned from a profile) and `shell` (a wall thickness for vessels);
    - `tube` and `rounded` (bent metal: frames, handles, hoses);
    - `hull(soft=True)` (moulded panels: a block that can slant and taper, rounded and smoothed);
    - `arc_shell` (mudguards), `cut` (holes: the sink, wheel arches), `torus`, `ball`;
    - `assemble` (joins parts with the origin on the ground, each part's modifiers applied first);
    - `place_on_ground` (rays down under each wheel or foot, a cluster of five so a gap between paving tiles can't fool
      it, a warning when the ground is uneven);
    - `clash_report` (objects passing through others), `float_report` (objects touching nothing), beside
      `zfight_report`;
    - `LOD` ('low' for vehicles seen across a street: about a third of the triangles).
  - **The kit's new models:**
    - `scooter`: moulded body, seat, leg shield, headlamp, mirrors, forks, disc-brake wheels, mudguards, exhaust, grab
      rail, number plate, side stand it leans on;
    - `bicycle`: diamond frame, 18-spoke wheels, mudguards, chain ring and cranks, saddle, wire basket, kickstand;
    - `car`: a hatchback with cut wheel arches, glass cabin with pillars, lights, bumpers, alloys, black plates;
    - `plastic_chair`, `bike_hoop`;
    - `flag`: the Jalur Gemilang, Melaka and Sabah, built from strips with the crescent, stars and Mount Kinabalu on
      both faces, gently waving;
    - `banana` remade: a stem with sheath rings, leaves growing from the crown, a young leaf, a hanging bunch with its
      jantung.
  - **`kitchen_props.py` (new), each item built in a preview row and checked close up one by one before use:**
    - cookware and appliances: wok, pot, kettle, rice cooker, air pot, gas stove, LPG tank, tap, fridge, microwave,
      ceiling fan, tube light, wall clock;
    - tableware and food: mug, glass of teh, jars, kicap and oil bottles, plates, bowls, dish rack, tudung saji,
      chopping board with cleaver, onions, chillies, bananas, oranges;
    - utensils, furniture and plants: ladle, sudip, pail, kerusi plastik, rice sack, potted pandan and herbs.
    - Fixes found while looking: a stool that read as a waste bin (rebuilt with legs), a broken star and a Pac-Man
      crescent on the flags, leaf thickness on small plants.
  - **Kitchen v2 (`build_kitchen.py` rewritten; v1 archived in `Archive/Dioramas_v1/`):** a real-size room, 6 m wide
    and 2.9 m high, seen from inside.
    - The counter: sage cabinets with doors, drawers and bar handles; a sink cut into the top with a tap; a tiled
      backsplash.
    - The stove with a wok and a pot under a chimney hood, an upper cabinet with hanging ladles and sudip, jars and
      bottles, the gas tank with its hose over the counter's edge.
    - The window: grilled, with open nako louvres, curtains on a rod, pandan on the sill.
    - Shelves on brackets, a fridge with a microwave on top, a wall clock, a ceiling fan and a tube light.
    - The back door: open, with a grille gate onto a porch with pot plants and laundry.
    - A dining table with a tudung saji and red stools, a rug and a pail. Outside: bananas and palms.
    - About 228k triangles. `float_report` empty; no visible coplanar faces.
  - **Menu:** `build_menu_details.py` v2. Six scooters angle-parked between the street trees and the kopitiam (off the
    drain covers), the cars on the road, the bicycle rebuilt, kopitiam marble tables and plastic stools; `clash_report`
    empty. About 333k triangles (was 242k).
  - **Campus:** `build_campus_props.py` (new, run at the end of `build_campus.py`).
    - The three flags: Melaka, Malaysia (centre, highest), Sabah, on poles with bases, finials and halyards.
    - Park benches with wooden slats on cast-iron ends.
    - A hoop bicycle rack with three bicycles; four scooters.
    - Also fixed: the right bench moved off a bollard, the wakaf bench given legs, flowers set into their shrubs.
    - About 281k triangles.
  - **Gotong-royong:** the kit's car (in the house porches) and plastic chairs.
    - Also fixed: the bunting now hangs from the valance, the banner is tied to its poles, the gloves rest on the
      barrow, and the drain has a channel for its water.
    - About 254k triangles. `float_report` and `zfight_report` empty.
- **Unity (persistent objects):** the four FBX re-exported, then Recreo → Tools → Rebuild diorama rigs in MainMenu
  (`Diorama` rig) and Gameplay (`Dioramas/Diorama_Campus`, `_Kitchen`, `_GotongRoyong`); both scenes saved. No code
  changed.
- **Docs and memory:** `BlenderSource/PROMPT_dioramas.md` (the props rules); memory: the developer's asset standard.
- **Tested:**
  - 341 / 341 Edit Mode tests.
  - Play (screenshots): the kitchen, campus and gotong-royong behind the game HUD (switched with
    `SceneryView.Show`), and the main menu. Console clean; saved data unchanged (only Unity's session keys differ).
- **Not seen:** the developer's review; Web/Android frame time with the heavier menu (333k triangles, drawn 5 times a
  second there).
- **Next:** the developer reviews; then the bin logos.

#### Iteration 28: the developer's screenshot fixes, a spinning fan and a replaceable picture, bins v3, the black spot on items (2026-11-10, D66 continued)
- **Goal (the developer's words):**
  - 8 Nov: "please update the bin in blender for all bin asset that needed, and make sure there is nothing wrong
    with it." Asked on 10 Nov, they chose the full v3 set (logos, polish, a dirty and a full version of each bin) and
    the logo as an image on the label (so a PNG can be swapped later).
  - 10 Nov, with seven screenshots (`Screenshot/menu1`, `level1mistake1`–`3`, `level2mistake`, `level3mistake`,
    `wasteitemproblem`): "for main menu, the tree is too close to the side of the road, also the green signboard (I
    assume it is recycling sign) at the main menu isn't detailed enough, the lantern is also a bit too big. Next level
    1, the walkpath is buried on the ground which I circled red, and the tree around the main entrance is floating.
    The grass also end awkwardly, like there's a boundary for grass and diorama background. Level 2, the ceilling fan
    should spin and make it controllable in tuning setting. The kitchen counter bottom drawer handle is misaligned,
    remove the white "tong gas" also, the black wok should also be detailed, for the picture frame, make a setting
    where I can drag and drop an image to replace it (and possible crop to fit the picture frame dimension). For level
    3 mistake, some asset is wrong and some isn't detailed enough. For example, the kid playground slider isn't placed
    correctly. There is floating broom and the pile of leaves and trashbag isn't detailed enough. The area around the
    house also lack decoration (same goes for university building at level 1)."
  - "There's also something wrong with the item, a black spot on the bottom based on the screenshot." Offered a fix in
    the models or in the shaders, they chose the shaders.
  - "Fix and don't test the game, let me test it myself." So nothing in this iteration was Play-tested by Claude.
- **What was wrong (found in the build scripts and the screenshots):**

  | Where | Fault | Cause |
  |---|---|---|
  | Menu | Tree bases on the kerb | Trunks 0.6–1 m from the kerb; the root flare overlapped it |
  | Level 1 | Walkway had no floor | Its floor's top was at 0.18 m, below the lawn (0.24) and the plaza (0.20) |
  | Level 1 | Entrance palms floating | Bases at the deck's height (0.8 m) but standing beside the deck, over the lawn |
  | Level 1 | Grass ended in a hard line | The lawn was a raised 60 × 16 m box on a flat, empty, different green |
  | Level 2 | Handles misaligned | Each handle straddled the corner of its door's raised panel |
  | Level 2 | White "tong gas" | It was the rice sack; it read as a gas cylinder |
  | Level 3 | Slide lying wrong | Its tilt had the wrong sign: the low end at the tower, the high end in the air |
  | Level 3 | Floating brooms and rakes | They leaned towards a point in the air |
  | Level 3 | Bags, leaf piles, banner, wheelbarrow too plain | Each was one to three squashed blobs or boxes |
  | Items | Black triangle on the sardine tin and the coffee jar | See "The black spot" below |

- **Built in Blender (through the Blender MCP; no generators, no online assets):**
  - **The kit (`BlenderSource/Dioramas/dio_kit.py`):**
    - three new checks, because the old ones missed these faults: `ground_report` (anything tagged as standing must
      have its base within 2 cm of the surface under it), `floor_report` and `lean_report` (anything built as leaning
      must touch a real support); `checks()` runs all six reports;
    - `ground_blend` (a ground that fades from the lawn's green to the far green, replacing the raised lawn box);
    - `photo_panel` (a flat panel with UVs for a picture);
    - `LOD = 'far'` (no subdivision, six-sided tubes) for props seen from far away;
    - the export keeps `Spin_*` and `Photo_*` objects apart, as it does `Sway_*` and `Drift_*`;
    - two new materials: `DIO_Photo` (a picture, no ink, no shadow) and `DIO_Leaves` (a little wind, no ink).
  - **`yard_props.py` (new):** rubbish bags with gathered necks and knots, leaf piles (a rounded heap covered in single
    leaves), lidi broom, leaf rake, `lean_against` (a ray finds the real support) and `lay_down`, wheelbarrow, banner
    with eyelets, cords and picture symbols, play tower with a slide built from its end points, swing set, spring
    rider, seesaw, council bin, post box, clothes rack, satellite dish, planter box, handrail, bunting, tree pit,
    recycling sign, utility pole and wire.
  - **Kitchen (`build_kitchen.py`, `kitchen_props.py`):** frame-and-panel cabinet doors in pairs with the handles on
    the meeting stiles, centred drawer handles; the rice sack removed; the wok rebuilt (seasoned and worn skins, rolled
    rim, rivets, ferrule, wooden grip with a hanging ring, loop handle, a sudip in it); the ceiling fan split into a
    fixed part and `Spin_CeilingFan`; `Photo_Picture` in the frame, inside a raised moulding. 235,042 triangles.
  - **Gotong-royong (`build_gotongroyong.py`):** the playground rebuilt (tower with slide, swings, spring rider,
    seesaw); brooms and rakes lean on real supports or lie on the grass; bag heaps, five leaf piles, the wheelbarrow
    and the banner rebuilt; round the houses: gutters and downpipes, porch lamps, door mats, shoe racks, council bins,
    post boxes, satellite dishes, scooters and bicycles under porches, clothes racks, small flags, a car and a scooter
    on the road, three street poles with wires. 278,723 triangles.
  - **Campus (`build_campus.py`, `build_campus_props.py`):** a raised walkway slab with kerbs, a step and joints; the
    entrance palms in round beds on the ground; the lawn's box replaced by the blended ground with grass thinning out;
    decoration: handrails and lamp posts at the steps, planters, a recycling-bin trio and a bench, bunting, wall lamps,
    window blinds, side hedges, a side road with two cars, five more trees. 348,928 triangles.
  - **Menu (`build_menu_details.py`):** the four street trees moved back from the kerbs into tree pits; lanterns at
    70 %; the recycling sign rebuilt (post, rounded board with a border, three separate arrows, a strip in the four bin
    colours; no words); the four bins replaced by the v3 bins with their logos as modelled shapes (this scene has no
    image textures). 342,589 triangles.
  - The scripts, `.blend` files and FBX from before this iteration are in `Archive/Dioramas_v2/`.
  - **Bins v3 (`BlenderSource/Recreo3DAssets/`):** `recreo_bins_v3.blend` (a copy; `recreo_bins_v2.blend` untouched),
    `Scripts/bin_logos.py` and `Scripts/build_bins_v3.py`. Kept: every object name, the hierarchy, `<NAME>_LidHinge`,
    the size and the colours.
    - Logo: `<NAME>_Logo`, a small square on the label's upper part with the picture `BinLogo_<NAME>.png` (512 × 512,
      drawn from flat shapes by the script, no words): two sheets (Paper), a bottle and a can (Plastic & Metal), a
      bottle and a jar (Glass), a tied rubbish bag (General Waste); the three recyclable bins also carry the recycling
      arrows.
    - Polish: a frame round the label, hub caps, a hinge bar, a lid rim, a band round the body.
    - Dirty: drips, grime, smudges and lid blotches as thin dark shapes (they stay readable in the pixel style).
    - Full: the dirty bin plus a liner, a heap and rubbish that suits the bin, the lid resting open about 20°.
    - 12 FBX in `FBX/Bins_v3/`; 2,623 faces (clean), 2,664 (dirty), 3,181–3,527 (full).
- **The black spot.** The meshes and textures were clean. The ink outline (an enlarged copy of the model drawn in
  black, back faces only) also drew the inner side of thin two-sided shells (labels, tins: 42 shells in 28 of the 36
  items) and pushed it sideways through the outer side. Proved by drawing an item with the ink switched off on one
  label. Fix in `ToonCelInk.shader` and `ToonPixelCel.shader`: **Ink Depth Push** (`_InkDepthPush`, 0–6, default 2)
  moves the ink back in depth by a multiple of its own width, so it stays behind the surface it outlines. A side
  effect: the thin outline round a shallow inset panel (the bin's label) goes, which is why the v3 bins got a
  modelled label frame.
- **Built in Unity (code):**
  - `DioramaConfig`: Motion → **Fan Speed** (turns per second, 0–3, default 0.5); each diorama's look gains
    **Picture**, **Picture Zoom** (1–4) and **Picture Offset**; `DioramaLook.PictureTiling` (the crop so an image
    fills the frame without stretching).
  - `DioramaMotion`: turns `Spin_*` objects round the vertical axis; still with Reduce animations.
  - `DioramaRig`: shows `Photo_*` panels only when a picture is set and gives them the picture and its crop.
  - `Diorama.shader`: an optional picture (`_BaseMap`, white by default) multiplied into the colour.
  - `MenuLookTool`: the two new material kinds; fills the rig's spinning list; picture panels cast no shadow.
  - `SandboxWindow`: the *Kitchen: the picture in the frame* drop box in Visual Effects (a texture from the Project window, or a
    .png/.jpg file dropped from Windows, which is copied to `Art/Dioramas/Photos/`), with Clear.
  - Tests: `DioramaConfigTests` +5 cases (the fan's default; a wide, a tall and a matching picture fill the frame; zoom
    and offset stay inside the image); `ContentTests` +1 (every bin has its dirty and full models, each with a lid
    hinge and a logo that has its picture).
- **Unity (persistent objects created or changed):**
  - Scenes, saved: **MainMenu** (`Dioramas/Diorama_Menu` rig and the four menu bin rigs rebuilt), **Gameplay**
    (`Dioramas/Diorama_Campus`, `Diorama_Kitchen` with one spinning object and one picture panel,
    `Diorama_GotongRoyong`; `ModelStage/BinRigs` rebuilt), **Challenge** (`ModelStage/BinRigs` rebuilt).
  - Assets: the four diorama FBX (`Art/Models/Dioramas/`); `DIO_Photo` and `DIO_Leaves` materials
    (`Art/Materials/Dioramas/<Name>/`); 12 bin FBX and four `BinLogo_<NAME>.png` (`Art/Models/Bins/`; the four clean
    bins kept their file names); `Data/Config/CategoryCatalog.asset` (Bin Model Dirty and Bin Model Full for all four);
    the four stills `Art/Bins/Bin_<Category>.png` rendered again; the three shaders above.
  - Archived: the v2 bin FBX and the old stills (`Archive/2026-11-10_bins_v2/`).
  - Scripts: `DioramaConfig`, `DioramaMotion`, `DioramaRig`, `MenuLookTool`, `SandboxWindow`, `DioramaConfigTests`,
    `ContentTests`.
- **Tested (by Claude):**
  - 347 / 347 Edit Mode tests (10 Nov); the console shows no errors.
  - Blender: `checks()` clean for the kitchen, the gotong-royong and the campus; every new prop looked at close up in
    a preview row before it was placed; each scene looked at through its camera.
  - Unity Edit Mode: the logo material has its picture, the full bin's hinge rests at −20°, the stills show the logos;
    a contact sheet of 40 models before and after the ink fix (`Library/FunplayMcp/Screenshots/it28_ink_before.png`,
    `it28_ink_after.png`): the black spots are gone.
- **Not seen (the developer tests these; see the list in Current status):** anything in Play: the spinning fan, the
  picture drop box and its crop, the dirty and full bins switching during a level, the menu's bin rigs, the dioramas
  behind the HUD, the ink fix in a real level.
- **Issues found and left:**
  - The menu's older parts still list many small gaps in `float_report` (shop sills, shutters, awning rails, one
    car): not touched, not circled by the developer.
  - The planned contact sheet of the 12 bin renders (`Renders/Bins_v3/`) was not made; the bins were checked in the
    viewport and in Unity.
  - The v3 FBX carry no title text (the game hid it anyway and shows the name tag).
  - Web/Android frame time not measured; the menu and the campus are near the 350k-triangle limit.
- **Next:** the developer's test; then whatever they report.

#### Iteration 29: bin logos that are easy to tell apart, the menu's floating parts, a smoother fan, the hand-over file (2026-11-10)
- **Goal (the developer's words):** "The bin logo should be easy for player to recognize." Then: "Do the one with
  small to medium usage, also fix the menu's older parts that you still haven't touched. Medium to large usage and the
  next step that I am not aware of will be done in next chat with Opus 5.5 ... Make a markdown file called
  "NextUpdate.md" that serve as instruction for remaining leftover, make a detail instruction for Opus 5.5". They will
  add the features their supervisor recommends in a later session. Still no Play testing by Claude.
- **What was wrong with the first logos:** Plastic & Metal and Glass were both "a dark bottle with a white label
  beside a round container"; at the bin's size in the game they could not be told apart. The recycling arrows were
  three small loose darts. General Waste was a plain bag.
- **Built:**
  - **Logo pictures, version 2** (`BlenderSource/Recreo3DAssets/Scripts/bin_logos.py`; the first set is in
    `Archive/2026-11-10_logos_v1/`):
    - Plastic & Metal: a fat ribbed water bottle with a wide screw cap, and a drink can with an oval top, a ring pull
      and a shine;
    - Glass: a slim long-necked bottle and a jar with a lid, both with white shine streaks. Not a drinking glass,
      which Claude first proposed: drinking glasses are not collected with bottles and jars, so the picture would
      teach the wrong thing;
    - General Waste: the tied bag with an apple core beside it (food waste), no arrows. One food item, not two as
      first proposed: two would be too small to read;
    - Paper: kept;
    - the recycling symbol: three thick arrows chasing round a triangle, a quarter bigger.
    - The logos are images, so only the four PNGs changed (`Art/Models/Bins/BinLogo_<NAME>.png`); no bin FBX was
      exported again.
  - **Contact sheet of the 12 bins** (clean, dirty, full): `BlenderSource/Recreo3DAssets/Renders/Bins_v3/` (12
    pictures and `Bins_v3_ContactSheet.png`), the check left out of Iteration 28.
  - **The menu's older parts** (`BlenderSource/Dioramas/fix_menu_gaps.py`, new; `build_menu_details.py`).
    `float_report` listed 81 objects touching nothing:

    | Objects | Gap | Fix |
    |---|---|---|
    | 33 window sills | 2.5 cm in front of the upper wall | Pushed back into the wall |
    | 66 window shutters (16 listed) | About 2 cm beside their window frame | Slid to overlap the frame by 4 mm |
    | 3 shop-front frames | 5 cm in front of the ground floor | Pushed back |
    | 22 lanterns | Their cords ended 27 cm under the ceiling | Each cord lengthened to the ceiling; the lantern sways from that point |
    | 11 canopy bars | Hanging 0.5 m under each canopy's raised front edge | Built under that edge |
    | 1 car | 2.6 cm above the road | Set down |

    Found while fixing: the canopies ran through their shop signs to the pillars behind (now they end in the sign's
    front); the two far street trees, moved back from the kerb in Iteration 28, passed through two canopies (those
    two canopies are gone). About 342k triangles.
  - **Refresh Boost:** `DioramaLook` → *Drawn more often* → Refresh Boost (1–4, default 1); `DioramaConfig.RefreshFor`
    (the preset's rate times the boost, at most 30 a second); `DioramaRig` uses it. Saved: Kitchen 2.
  - **`NextUpdate.md`** (project root): the hand-over for the next session.
- **Three mistakes made and caught while working (for the record, and now rules in `PROMPT_dioramas.md`):**
  - The lanterns share one mesh. Joining a cord into it and moving its origin dropped every lantern's body 0.5 m.
    Caught by reading the heights back; the file was reopened from disk and the script now gives each lantern its own
    mesh copy first.
  - The new bins were lifted 1.4 m: the ray that looks for the ground hit the bin's own back handle. `ground_report`
    caught it; the ground is now measured before the bin is placed.
  - Canopies sloping down to the street (the "correct" way) were tried: from the camera they hide most of every shop
    sign and the lanterns' tops. Dropped; the canopies stay propped open as before, now connected.
- **Unity (persistent objects created or changed):**
  - Scene **MainMenu**, saved: `Dioramas/Diorama_Menu` rig rebuilt from the new FBX.
  - Assets: `Art/Models/Dioramas/Diorama_Menu.fbx`; the four `Art/Models/Bins/BinLogo_<NAME>.png`;
    `Data/Config/DioramaConfig.asset` (Kitchen → Refresh Boost 2).
  - Scripts: `DioramaConfig`, `DioramaRig`, `DioramaConfigTests` (+2).
  - Archived: `Archive/2026-11-10_logos_v1/` (the first logos, their script and the four stills),
    `Archive/Dioramas_v3/` (the menu's .blend, FBX and script before this iteration).
- **Tested (by Claude):** 349 / 349 Edit Mode tests; console without errors; Blender: `float_report`,
  `ground_report`, `lean_report` and `floor_report` empty for the menu, `zfight_report` only the four old parapet-cap
  pairs (0.3 mm) and the cups on the kopitiam tables; the logos looked at as a sheet at full and at bin size; the
  menu looked at through its camera in Blender.
- **Not done:** the four bin still pictures (see Current status). **Not seen:** anything in Play.
- **Next:** `NextUpdate.md`.

#### Iteration 30: the bin still pictures rendered again, with a menu command (2026-11-13)
- **Goal (the developer's words):** "Let's just the first item on the NextUpdate.md here, render the four stills." Also:
  "the text placeholder is still in level 1, 2 and 3 of the game, so I don't know. Then fan is fine in level 2, make
  sure I can adjust the setting. Also where is the setting to replace the image in picture frame at level 2?" They also
  said the Blender MCP now has Poly Haven and Sketchfab switched on (nothing was imported; ask first, and record the
  licence of anything used).
- **Built:**
  - **Recreo → Tools → Render bin still pictures** (`MenuLookTool.RenderBinStills`). For each category in
    `CategoryCatalog` it builds a temporary, unsaved set-up (the bin's FBX on a pivot turned like the play field's
    bins, a camera with the play field's view direction, sized so the whole closed bin fills the picture with 4 % of
    air), gives the model the selected toon style, draws it once into a temporary 512 × 512 texture, turns the edge
    pixels into plain colour with alpha, and writes the PNG over the file behind that category's Bin Picture (so the
    Sprite settings stay). Everything temporary is destroyed; the open scene is not changed. It needs a scene with a
    `ModelStage` (its lights light the bins).
  - `ModelStage`: the code that makes a styled copy of a material is now the static `StyledCopy(effects, material)`
    (the stage's `ToonCopy` calls it and keeps its cache), and the toon shaders' shared values are set by the static
    `SetToonGlobals(effects)`, so the tool styles a bin exactly as the game does. No change in behaviour in Play.
  - `MenuLookTool`: the bin camera's settings moved into `ConfigureBinCamera`, shared by the rigs and the stills.
  - `ContentTests`: +1 (every bin has a 512 × 512 PNG still picture).
- **Two tries before the framing was right:** the play field's framing leaves room for the open lid and lets the bin
  run off the bottom (the bin was small in the picture); the play field's padding alone cut the lid and the base. The
  size is now measured from the bin's corners as the camera sees them.
- **Unity (persistent objects created or changed):** the four `Art/Bins/Bin_<Category>.png` (rendered with Gameplay
  open; the Iteration 28 versions are in `Archive/2026-11-10_logos_v1/`); scripts `MenuLookTool`, `ModelStage`,
  `ContentTests`. No scene, prefab or config asset changed.
- **Answered:** Fan Speed and the kitchen's Refresh Boost are in Recreo → Sandbox → Visual Effects → `DioramaConfig`
  (Motion → Fan Speed; Each diorama's look → Kitchen → Refresh Boost), and apply at once in Play; the picture is the
  box *Kitchen: the picture in the frame*, just above `DioramaConfig` in the same tab.
- **Tested:** 350 / 350 Edit Mode tests; the console line of the tool; two of the four pictures looked at (the new
  logos, the whole bin inside the picture: its edges at 110–402 across and 16–498 down, for all four); `git status`
  shows no scene changed. **Seen by the developer in Play (13 Nov):** the kitchen fan is fine.
- **Not seen:** the How to Play cards with the new stills.
- **Open:** the name tag covering the logo in the levels (Open threads); the developer is deciding.

#### Iteration 31: a big logo sticker on each bin, with a size setting (2026-11-13, D67)
- **Goal (the developer's words):** after testing Levels 1–3: "the text placeholder is still in level 1, 2 and 3 of the
  game, so I don't know" (the white name tag covered the new logo), then: "Make the logo big enough and clear enough
  for player to recognize what bin is it, add a setting for me to adjust the size if possible." They also asked why the
  3D dioramas look dark when looked at in the Editor (answered, below).
- **What was wrong:** the logo on the 3D bin's label is 0.29 m wide, which is about 88 units on the 1920 × 1080 screen
  (each object in it about 35), and it reaches the screen through the bin's small 320 × 400 picture. The name tag
  (180 × 64, in the middle of the bin) lay over its lower half, where the objects are. No size of the 3D logo could
  fix that: the label panel is only 0.32 m wide.
- **Decision D67:** in play the logo is a flat sticker drawn by the UI on the bin's front, not the small one on the
  model; the name tag is switched off, because the developer called it a placeholder (as D26 had: "until the final bin
  art (with its own logo at the centre) replaces it"). Both are switches, so either can come back.
- **Built:**
  - `UI_Bin.prefab`: **`Body/Logo`** (an Image with a dark outline, between `Body/Model` and `Body/HoldRing`; 156 ×
    156 at (0, 20); it does not catch clicks, so drops and the hold still reach the bin). `NameTag` saved off and
    moved to (0, 196), just above the lid, so that switching names back on does not cover the sticker. `BinView` →
    **Logo** and **Name Tag** slots wired.
  - `CategoryCatalog`: **Bin Logo** per category (the same `BinLogo_<NAME>.png` the 3D label uses; they were already
    imported as sprites).
  - `PlayFieldConfig` → *Bin logo and name (D67)*: Bin Logo Sticker (on), Bin Logo Size (156; 60–300), Bin Logo Offset
    (0, 20), Bin Name Tags (off), Bin Name Offset (0, 196).
  - `BinView`: `Setup` takes the logo sprite; `ApplyLogoLayout` (every frame, writes only on a change) sizes and places
    the sticker, hides the small logo on the 3D model while the sticker is on (also after a swap to the dirty or full
    model), and shows or hides the name tag. A bin without 3D shows no sticker and always shows its name.
  - `Bins.Setup` passes `entry.BinLogo`.
  - `ContentTests`: +1 (the catalog's logos, the settings' defaults, the prefab's two slots, the sticker has a picture
    and does not catch clicks).
- **Unity (persistent objects created or changed):** prefab `Prefabs/UI/UI_Bin.prefab` (new `Body/Logo`; `NameTag`
  off and moved; `BinView` slots); scenes **Gameplay** and **Challenge**, saved (each of the four bins' `Body/Logo`
  carries its own category's sprite, so Edit Mode shows the right logos); `Data/Config/CategoryCatalog.asset` (Bin
  Logo ×4); scripts `PlayFieldConfig`, `CategoryCatalog`, `BinView`, `Bins`, `ContentTests`.
- **Answered (no change made):** the dioramas look dark in the Scene view because the Scene view draws with the
  game's main renderer, the 2D one, which gives 3D models no sun; in the game each diorama is drawn by its own camera
  with the 3D renderer and its own Sun. To see one as the game shows it: its picture
  `Art/RenderTextures/RT_Diorama_<Name>`, or select the rig's `Camera` (the Scene view's camera preview), or open the
  `.blend` in Blender. Changing the default renderer or adding lights to "fix" the Scene view would change how the
  items and bins are lit in the game.
- **Tested:** 351 / 351 Edit Mode tests; the Gameplay scene in Edit Mode, before and after
  (`Library/FunplayMcp/Screenshots/it31_before.png`, `it31_after.png`): four stickers, each bin's own logo, no name
  tags, nothing white.
- **Not seen:** anything in Play: the stickers during a level, a drop landing on a sticker, the lid opening above it,
  the dirty and full bins behind it, the size changed live in the Sandbox, 19.5:9.
- **Next:** the developer's look; then `NextUpdate.md`.

#### Iteration 32: the logo sticker redesigned in Figma after the developer's references; the Diorama Viewer (2026-11-13, D67 continued)
- **Goal (the developer's words):** "Take a look at ... Binlook_horrible.png, the logo look horrible." Then: "Refer to
  image I uploaded in ... PictureReference\TrashBinLogo, there are 2 images, for the reference of trashbin logo" and
  "Use figma if possible for the logo." About the dark dioramas: "Yes please, add a small viewer window and tell me how
  to toggle it on and off."
- **What was wrong with the first sticker (Iteration 31):** it was the square label picture in a black frame, as wide
  as the bin, so in Play the bin's whole front looked like a pasted box.
- **Tried first and replaced:** a die-cut pictogram (the picture alone with a white backing and a dark edge, no box;
  `bin_logos.sticker()`, drawn with Pillow). It was wired in and looked right in Edit Mode, then the developer's
  references arrived, which show a different style. The four pictures are kept in `Archive/2026-11-13_stickers_v1/`.
- **The references** (`PictureReference/TrashBinLogo/Example_trash_logo.jpg`, `Example_trash_logo_2.jpg`): square
  stickers with rounded corners on white, a pictogram in one colour, and the bin's name in white capitals on a band of
  that colour.
- **Built:**
  - **In Figma** (file "Recreo - Bin logo stickers", https://www.figma.com/design/UzInOQUgTbVndfUZ15PpJS, in the developer's drafts): four components
    `BinSticker/Paper`, `/PlasticMetal`, `/Glass`, `/General`, each 512 × 512: a white card (72 corner radius, a dark
    8 px edge), the pictogram as editable vector shapes in the bin's colour (blue #1E73C8, orange #E8760A, brown
    #7A4E24, charcoal #3F444A), and an empty band of the same colour. Two rows beside them show the stickers with the
    English and the Malay names. The pictograms are the shapes of `bin_logos.py`, imported as SVG.
  - **Exported** as PNG to `Art/Bins/BinSticker_<Category>.png` (the band has no text: the name must follow the
    player's language, so the game writes it).
  - **`UI_Bin.prefab`:** `NameTag` is now a child of `Body/Logo`, anchored over the band (its white plate switched
    off, its text white, bold, sized to fit); `Body/Logo` has no Outline component; 128 × 128 at (0, 13).
  - **`PlayFieldConfig`:** Bin Logo Size 128, Bin Logo Offset (0, 13), Bin Name Tags on (the name on the band); Bin
    Name Offset removed. **`BinView.ApplyLogoLayout`:** hides the model's whole label (`<NAME>_Label`: panel, frame and
    small logo) while the sticker shows; the name tag follows Bin Name Tags; a bin without a stage keeps the prefab's
    layout. **`CategoryCatalog`:** Bin Logo → the four stickers.
  - **`MenuLookTool.BuildBinRig`:** can save the model's label off; *Rebuild play field bin rigs* does so while the
    sticker is on, so Edit Mode shows what the game shows. Run in Gameplay and Challenge.
  - **`DioramaViewerWindow`** (new, Editor only; Recreo → Diorama Viewer, a toggle with a tick): its own preview scene
    (Unity's `PreviewRenderUtility`), a copy of the chosen diorama's FBX, a camera on the diorama renderer, a sun from
    `DioramaConfig`. Buttons: the diorama, Game camera, Whole scene, Sun from settings. Nothing in the open scene or in
    any asset changes.
- **A fault found while building the viewer:** its first picture was as dark as the Scene view. URP reads a camera's
  own renderer choice only for Game cameras; the utility's camera is a Preview camera, so it was drawn with the default
  2D renderer. Fixed by making it a Game camera (checked with a picture before and after).
- **Unity (persistent objects created or changed):** prefab `Prefabs/UI/UI_Bin.prefab`; scenes **Gameplay** and
  **Challenge**, saved (bin rigs rebuilt with the labels off; each bin's sticker); `CategoryCatalog.asset`,
  `PlayFieldConfig.asset`; the four `Art/Bins/BinSticker_<Category>.png` (new); scripts `PlayFieldConfig`, `BinView`,
  `MenuLookTool`, `ContentTests`, new `Editor/DioramaViewerWindow.cs`; `BlenderSource/.../bin_logos.py` (`sticker()`).
- **How the Editor was driven:** the session's Unity tool connection was down, so the same Funplay server was called
  over HTTP from small Python scripts (its own safety checks left on).
- **Tested:** 351 / 351 Edit Mode tests; Gameplay in Edit Mode (`Library/FunplayMcp/Screenshots/it32_bins2.png`):
  four white cards with the right pictograms and the Malay names on their bands; the viewer window with the campus
  lit (`it32_viewer.png`); the Figma sheet looked at once.
- **Not seen:** anything in Play; the English names on the bands; the viewer's mouse controls (they need a person).
- **Next:** the developer's look.

#### Iteration 33: planning v1.8; Iterations 23–32 committed and pushed (2026-11-14)
- **Goal (the developer's words):** "We still need to make a background for other view such as leaderboard, recycling
  guide, setting, achievements and refine how to play section. We also need to add how to play level before level 1
  and in how to play section just incase player wanted to try tutorial again. Then we have to make the 2D UI too. What
  is the plan here?" Then, choosing from Claude's plan: "Option A look cool, is it possible to make the camera
  transition to that spot instead just teleporting? ... We need to use Cinemachine right? I would like a classroom
  shot for the tutorial level and in How to Play, keep in mind Tutorial and How to play need to be updated if we ever
  added new mechanic to the game (Which we will later). For the 2D UI, make a mockup first, also, I want heart icons
  for lives instead of just number. Make sure the theme match the game." Finally: "before doing all this, commit and
  push this version to github first just incase something breaks. Record what needed to be updated too."
- **Planning only; no game change.** The agreed v1.8 plan (V1 to V6), every answer of the developer and four open
  questions are in `NextUpdate.md` section 7. Decision numbers D68–D71 are planned there and given when built.
- **New rules from the developer:** Tutorial and How to Play are updated with every new mechanic (so both are planned
  as data: one lesson and one page per mechanic); ask before raising a Blender triangle limit (the main menu town's
  was raised to about 450k for the new camera shots: `BlenderSource/PROMPT_dioramas.md`); use a package rather than
  an own script where one fits (Cinemachine for the camera moves; a tween package for the bins sliding in the
  tutorial).
- **Reference pictures from the developer:** `Screenshot/diorama_tutorial_reference.webp` (the classroom, for V3) and
  `Screenshot/Bin_v1.png` (a new bin design, for a later update).
- **Git:** before v1.8, Iterations 23–33 were committed and pushed to GitHub at the developer's request
  (`Archive/` and `BlenderSource/` included as before; no AI attribution in the message).
- **Changed:** `NextUpdate.md` (section 0 and section 7), this log, `ASSET_TRACKER.md` (DIO-05, 2D-17, 3D-09, 2D-24),
  `BlenderSource/PROMPT_dioramas.md` (the town's triangle limit).
- **Tested:** nothing to test (no game change). The Editor had no unsaved scene before the commit.
- **Next:** the developer's answers to the open questions; then V1, the UI mockup in Figma.

#### Iteration 34: the phone preset switch; the v1.8 UI mockup in Figma, three directions (2026-11-14)
- **Goal (the developer's words):** "Use PrimeTween. For V1, 1. Yes use same setting, can this be made toggleable in
  sandbox setting just incase it lag for phone? 2. PrimeTween. 3. Yes, but skip doesn't earn achievement. 4. Yes, but
  no four bins please, that would ruin the aesthetic, and add nice evening lighting with volumetric lighting for window
  light, make it look nice. 5. Yes." (Answers to `NextUpdate.md` section 7's open questions.) They also asked why
  Blender wasn't used for the mockup's background (answered: Blender draws its own shading, not the game's).
- **Built:**
  - **Web and Android use the PC look (D66 amended):** `DioramaConfig` → **Web And Android Use PC Look** (on by
    default). On, the browser and Android get the PC preset (10 draws a second, bloom, shadows, full resolution); off,
    the lighter preset as before. A switch in Sandbox → Visual Effects, as the developer asked, in case a phone lags.
    `DioramaConfigTests`: the old "Web and Android get the light preset" test became two (the switch on by default;
    off gives the light preset, a PC never changes).
  - **Recreo → Tools → Save diorama pictures (open scene)** (`Editor/DioramaPictureExport.cs`, new): saves each
    switched-on diorama picture of the open scene as a PNG in `Screenshots/Dioramas/` (ignored by Git). Made because
    the mockup needed the town as it looks now (the saved pictures were from 8 Nov) and Unity had no way to save it;
    it will also give the report's figures. Not asked for by the developer; offered to remove it if unwanted.
  - **The v1.8 UI mockup (V1)** in a new Figma file in the developer's drafts, "Recreo - UI mockup v1.8"
    (https://www.figma.com/design/gkltyihLhYdBZ1I8FlKvZn): three directions, each with the main menu over the real
    town picture, the Challenge HUD with **three heart icons for lives** (two full, one empty), the Achievements
    screen over the town blurred and dimmed (11 achievements, the new tutorial one first), and a kit sheet (buttons,
    icon buttons, hearts and star, achievement rows, the tutorial's speech bubble and pointing hand, fonts and
    colours). Everything is editable: 17 components per direction, the screens built from their instances. The bins and
    items on the HUD are the game's own pictures.
    - **A · Pelekat (Sticker):** from the bin stickers: white die-cut edges round coloured faces, ink outlines, the
      bin colours; Fredoka Bold + Nunito.
    - **B · Papan Tanda (Shop signboard):** from the menu town: enamel signboards with a cream inner frame, rivets,
      slab capitals, old-shop green, red and mustard; Patua One + Nunito.
    - **C · Toon Tebal (Bold toon):** chunky pill buttons, thick ink outlines, lit top and shaded bottom like Pixel
      Cel, hard shadows, bright colours; Lilita One + Nunito. Noted as possibly young for adult players.
    - Malay drafts in the mockup: the tutorial achievement "Sedia Mengasing" ("Tamatkan tutorial."), the bubble "Seret
      surat khabar ini ke tong Kertas.", "Langkau" (Skip), "Kombo ×5 +15", "5 / 11 dibuka". The Recycling Guide icon
      is an open book instead of "?" in all three (a suggestion).
  - **Git:** `*.blend1` and `*.blend2` (Blender's automatic backups) added to `.gitignore`, and the seven tracked
    `.blend1` files untracked (they stay on disk); this goes into the next commit.
- **Answers recorded** (`NextUpdate.md` section 7): PrimeTween for the bins sliding in the tutorial; the tutorial
  saves no personal best and no rank title, and Skip does not earn the achievement; the classroom made Malaysian
  (recycling posters instead of the scrolls, the Jalur Gemilang, a wall clock, a timetable), **no bins in it**, with an
  **evening light and volumetric light through the windows**.
- **Unity (persistent objects created or changed):** scripts `DioramaConfig` (new field, `PresetFor`),
  `DioramaConfigTests` (+1), new `Editor/DioramaPictureExport.cs`. No scene, prefab or asset changed
  (`DioramaConfig.asset` takes the new field's default, on, when it is next saved).
- **Tested:** 352 / 352 Edit Mode tests; console without errors; the town picture saved by the new command and looked
  at; the three directions looked at in Figma (one picture each: no clipped text or overlaps).
- **Not seen:** the switch on a real phone or browser (no build yet).
- **Next:** the developer picks a direction (or mixes them); then V2.

#### Iteration 35: eight more UI directions and the skill check redesign, in the mockup (2026-11-14)
- **Goal (the developer's words):** "Make a more mockup for me to choose from whitout deleting A, B and C. Make a
  broad range of design. Skill check also need redesign UI, remove "Skill Check!" and make the UI cleaner and
  compact." On the classroom's window light: "(a) but I'll check if it look nice myself" (modelled light beams
  with drifting dust, `NextUpdate.md` V3).
- **Built (Figma only; nothing in Unity):** the same file (https://www.figma.com/design/gkltyihLhYdBZ1I8FlKvZn) now
  has eleven directions, each with Main menu, Challenge HUD (hearts), Achievements, **Skill check** and a kit:
  - D · Bersih (clean minimal: no outlines, white cards, soft shadows; Plus Jakarta Sans);
  - E · Kaca (smoked frosted glass over the town; Outfit);
  - F · Kotak Kitar (recycled cardboard: kraft, dashed stitching, tape, marker lettering; Permanent Marker and Patrick Hand);
  - G · Papan Hitam (chalkboard in wooden frames, chalk lettering; Caveat Brush and Kalam);
  - H · Piksel (pixel boxes with stepped corners, 8-bit hearts; Press Start 2P and Pixelify Sans);
  - I · Tegas (neo-brutalist: flat blocks, black borders, hard offset shadows; Archivo Black and Space Grotesk);
  - J · Songket (maroon, teal and gold with the pucuk rebung motif; Yeseva One and Nunito);
  - K · Papan Tanda Jalan (Malaysian road signs: green and blue plates, white inset border; Barlow Condensed).
  - **The skill check, redesigned in all eleven:** no title; one compact card with the ring (a marker on the ring),
    the multiplier earned so far in its middle, five pips, and a Space keycap with "atau ketik"; the result shows the
    multiplier, "+3 s" and "untuk 5 isihan seterusnya". To be built in Unity with the chosen kit (V6).
- **How:** one builder script for all directions (each direction is a set of values), kept in the Figma file's
  hidden plugin data so later calls reuse it; every screen and component is editable.
- **Tested:** each new direction looked at once in Figma; a measurement found one fault: **G's Achievements rows run
  off the bottom** (the last row ends at 1138 of 1080). The fix was not applied: the Figma connector stopped with
  "You've reached the Figma MCP tool call limit on the Starter plan". Everything else fits (rows end between 952
  and 1043).
- **Left in the file:** the hidden builder (plugin data named `recreo`/`lib`, not visible on the canvas); remove it
  once a direction is chosen.
- **Next:** the developer picks; the G fix when the Figma limit allows (or by hand: smaller text in G's two Row
  components).
- **The developer's pick (same day):** "I like H design especially the font but for skill check I want the
  chalkboard UI and Recycled Cardboard UI for the game title, but the font should still be in Pixel retro." H ·
  Piksel everywhere, the skill check in G's chalkboard style, the game title in F's cardboard style, all in the pixel
  fonts (Press Start 2P, Pixelify Sans). Recorded in `NextUpdate.md` V6; the decision number (planned D71) is given
  when it is built. Figma's MCP allows 20 calls a month on the developer's plan, all used on 14 Nov.

#### Iteration 36: the pixel UI kit on every screen; cardboard titles; the chalkboard skill check; hearts for lives (2026-11-14, D68)
- **Goal (the developer's words):** after choosing direction H ("I like H design especially the font but for skill check
  I want the chalkboard UI and Recycled Cardboard UI for the game title, but the font should still be in Pixel retro"):
  "1. Go with pixel frame. 2. Actually modify that too" (the screen titles on cardboard as well), "3. Yes built to
  unity. 4. Yes, use you recommendation" (the UI kit before the camera moves, classroom and tutorial). They also asked
  whether a newer Blender would help (answered: stay on 4.4.3 until v1.8's Blender work is done). *(6 Dec 2026: the
  developer moved to Blender 5.2.5 LTS, see §A1.)*
- **Built:**
  - **Fonts:** Pixelify Sans Regular and Bold (static weights from the designer's repository) and Press Start 2P, SIL
    OFL, in `Assets/ThirdParty/PixelifySans/` and `PressStart2P/` with SOURCE.md; every character the string tables use
    is in them (checked). TextMeshPro SDF font assets in `Art/Fonts/` (dynamic, the game's 116 characters baked in).
  - **Sprites:** `ArtSource/UI/make_pixel_ui.py` draws 23 pixel PNGs into `Art/UI/` at 6 texture pixels per art pixel:
    `Px_Box` (grey, for tinted boxes), `Px_Card` (cream, for white panels), `Px_Circle`, `Px_Ring`, `Px_HeartFull`,
    `Px_HeartEmpty`, `Px_Chalkboard`, `Px_Cardboard` and 15 icons (`Px_Icon*`).
  - **Editor commands** (`Editor/UiKitTool.cs`, Recreo → Tools → UI kit) and an import rule (`PixelUiImport`): see
    `GAME_SYSTEMS.md` §10.11. Run once each.
  - **The swap:** 16 prefabs and all eight scenes; no prefab or scene uses `PH_RoundedRect`, `PH_Circle`, `PH_Ring`,
    `PH_Star`, the icon placeholders or LiberationSans any more (one input field's own font set by hand). Round menu
    buttons became square pixel buttons, as in the mockup; the Freeze button stayed round (its liquid is a circle).
  - **Titles:** the seven titles ("RECREO", "Pilih Mod", and the five screen titles) sit on a cardboard plate that
    grows with the text, in Press Start 2P, dark brown; the main menu's idle float moves the plate.
  - **Skill check:** `UI_SkillCheckPanel` is a 520 × 640 chalkboard card; a short chalk marker rides a pixel ring;
    the middle shows the multiplier earned so far (`SkillCheckController.Multipliers`, given by both installers);
    square pips; a "Space" keycap and "atau ketik"; the title only for the bin check (D64). Strings: new
    `skill.orTap` ("atau ketik" / "or tap") and `skill.key` ("Space"); `skill.result` and `skill.resultTime`
    shortened to "untuk {3} isihan seterusnya" ("· +{4} s" in Challenge), since the multiplier is in the ring.
  - **Hearts:** Challenge's `HUD/Lives` row of three pixel hearts in place of the lives text (`HudView.ShowLives`;
    the level label saved off); a lost life empties its heart with a pop and shakes the row (no pop with Reduce
    animations).
  - **Test:** `ContentTests` +1 (`PixelUiKit_FontsAndSkillCheckAreWired`).
- **Unity (persistent objects created or changed):** scenes MainMenu, HowToPlay, RecyclingGuide, Achievements,
  Leaderboard, Settings (sprites, fonts, `TitlePlate` objects), Gameplay and Challenge (sprites, fonts, Freeze button;
  Challenge's `HUD/Lives` with `Heart1..3`); prefabs `UI_AchievementRow`, `UI_AudioSettings`, `UI_Bin`, `UI_Button`,
  `UI_CategoryCard`, `UI_FeedbackPopup`, `UI_GuideCard`, `UI_HintBanner`, `UI_ItemCard`, `UI_LeaderboardRow`,
  `UI_NicknamePanel`, `UI_PausePanel`, `UI_ResultsPanel`, `UI_SkillCheckPanel` (restyled), `UI_SkillToken`, `Systems`;
  assets `Art/Fonts/*.asset` ×3, `Art/UI/Px_*.png` ×23, `StringTable_ms` and `_en`; scripts `HudView`,
  `ChallengeController`, `SkillCheckController`, `SkillCheckPanelView`, `GameplayInstaller`, `ChallengeInstaller`,
  `ContentTests`, new `Editor/UiKitTool.cs`; `ArtSource/UI/make_pixel_ui.py` (new, outside Assets).
- **Tested:** 353 / 353 Edit Mode tests; console without errors; seen in Edit Mode (Game view): the main menu (pixel
  buttons and icons, the cardboard title), Achievements (its title), Challenge (hearts, pause, countdown, texts); the
  skill check prefab and the scenes' Freeze buttons read back from the saved files.
- **Not seen:** anything in Play: the skill check overlay drawn (its prefab saves hidden), a heart emptying, the list
  rows and pop-up cards, the English titles on their plates, 19.5:9 screens. The D59 soft shadows and UI ink are still
  on; whether they suit the pixel boxes is for the developer to judge (Sandbox → Menu Look).
- **Mistake made and fixed:** setting the Freeze button's sprite with the MCP property tool left it empty (the tool
  loaded the PNG as a texture, not as its sprite); caught by the readback and fixed with a command that uses the Editor
  API (*Round Freeze buttons*).
- **Next:** the developer's look in the game; then V2 (camera moves), V3 (classroom), V4 (tutorial), V5 (How to Play).

#### Iteration 37: the main menu town reworked for the four new camera shots (2026-11-14, V2, part of planned D69)
- **Goal (the developer's words):** the four shots for Recycling Guide, Achievements, Leaderboard and Settings were
  accepted ("That will do for now, I will comment if there camera need modification. Like I said, Main Menu need
  rework since Camera will show close up asset right?"), then: "Do it now, if more triangles is needed, ask for
  permission from me first. Do it step-by-step for better output."
- **Built (Blender, `BlenderSource/Dioramas/build_menu_closeups.py`, new; the props in `menu_props.py`, new):** each
  prop was made in a preview row and checked close up one by one before it was placed; each step was checked with the
  kit's clash and float reports.
  - **Step 1a, the five-foot way's potted plants:** nine identical pots with one green blob each became glazed pots in
    four glazes with a coloured band, holding an areca palm or a rubber plant in turn; 25 cm further from the
    shopfronts and grown away from the wall, so no leaf passes into a shop.
  - **Step 1b, the kopitiam's open front (the Achievements shot):** in front of its lit interior: folding doors pushed
    to one side, a drinks stall with a display case, a drinks fridge with a dark inside, a chalk menu board and a wall
    clock hanging on the window bars.
  - **Step 2, the recycling drop-off (the Recycling Guide shot):** the metre-wide cardboard slabs and the crate of six
    giant bottles became real-sized things: two bundles of flattened cardboard tied with twine, an open box on top, a
    second box on the ground and a 6 × 4 crate of green, brown and clear bottles.
  - **Step 3, the bench (the Settings shot):** a slatted park bench with cast-iron sides and armrests.
  - **Step 4, the roofs (the Leaderboard shot, from 22 m up):** looked at and left as they are.
  - **Step 5, the four street trees:** angsana-like trees with forking limbs and a full crown of about 40 soft clumps,
    in place of a dozen big lumps; the far two grow out over the street instead of into the shophouses.
  - **Recycling Guide's camera** moved closer once the drop-off was real-sized: (1.7, -7.6, 1.55) → (1.6, -3.1, 0.85).
  - **The kit (`dio_kit.py`):** the export also writes the four `DioramaCamera_*` shot cameras, and triangulates the
    meshes (Unity dropped about 370 polygons of the solid mesh as "self-intersecting").
- **Unity:** `MenuLookTool` → *Rebuild diorama rigs* now takes the FBX camera named `DioramaCamera` for the rig (the FBX
  carries five cameras now) and saves every FBX camera off. Rig rebuilt in MainMenu (35 sway, 4 drift).
- **Unity (persistent objects created or changed):** `Art/Models/Dioramas/Diorama_Menu.fbx` (re-exported); scene
  MainMenu (`Dioramas/Diorama_Menu` rebuilt, with the four shot cameras inside, saved off); script
  `Editor/MenuLookTool.cs`. Outside Assets: `Diorama_Menu.blend` (the four cameras saved), `dio_kit.py`,
  `menu_props.py` and `build_menu_closeups.py` (new). The versions before: `Archive/Dioramas_v4/`.
- **Tested:** in Blender: the clash and float reports clean for everything the script made (only the cups and glasses
  standing on tables, known and accepted); 427,745 triangles (the limit agreed on 14 Nov: about 450k). In Unity: the FBX
  imports without warnings (Editor.log); 353 / 353 Edit Mode tests; console without errors; the main menu seen in Edit
  Mode (Game view) with the new trees, bench, drop-off and plants.
- **Not seen:** anything in Play; the four shots in Unity (the scenes have no rigs yet: the next part of V2).
- **Mistakes made and fixed:** the kit's `assemble` reset the rotation of a prop's first part (fixed by baking each
  part's rotation first); a ground ray started too high and stood a pot on top of a stack of doors (rays now start at
  1.2 m); the plants first grew into the shop walls and the far trees into the shophouses (both now grow away from the
  wall); the first export left out the shot cameras, and Unity's rig picked the wrong FBX camera and left the others on.
- **Next:** the rest of V2: a rig in Recycling Guide, Achievements, Leaderboard and Settings; the Cinemachine shots
  (one shared prefab); the moves with the UI fade.

#### Iteration 38: open cardboard boxes and curved shop awnings, from the developer's screenshots (2026-11-14)
- **Goal (the developer's words, with four screenshots `Screenshot/somethingneedfixing*.png`):** "The box and the other
  thing have a mistake, the box doesn't have a hole, make a box in blender that have it's asset. and make the other
  roof thing properly, i think they need a curve and it misplaced." Then: "After that then, we'll continue to v2."
- **Built (Blender; `menu_props.py`, `build_menu_closeups.py` steps 2 and 6, `build_menu_details.py`):**
  - **The boxes** (`cardboard_box`, rewritten): hollow, a floor and four walls of 5 mm board (light outside, darker
    inside); four flaps hinged at the rim, each half the box's depth as on a real box (the old end flaps were as long
    as the box was wide, so they crossed), opened outwards with the front flap hanging down the front; the label
    moved below it. Paper for recycling inside, so the opening reads: a stack of folded newspapers and two magazines
    with crumpled paper on top, or, in the second box, a flattened cereal box leaning at the back.
  - **The awnings** (`shop_awning`, new): the flat striped boards fixed halfway up each shop sign and raised towards
    the street became curved (quarter-round) striped canvas awnings under the signs: the stripes run front to back, a
    scalloped valance, closed end panels, a rail and two ribs. Each spans the shop's two pillars, its rail and end
    panels fixed to their fronts; the canvas passes 2 cm under the sign and its scallops end about 2.3 m above the
    pavement. Same nine shops and colours.
  - **The signs** hung 10 cm under the cornice, held up only by the old boards: each now meets its cornice.
  - `build_menu_details.py` no longer builds the flat canopies (switched off, kept for the record).
- **Unity (persistent objects created or changed):** `Art/Models/Dioramas/Diorama_Menu.fbx` (re-exported); scene
  MainMenu (`Dioramas/Diorama_Menu` rebuilt). No script changed.
- **Tested:** in Blender: no floating parts; the clash report lists only intended contacts (each awning's rail and end
  panels ending on the pillar fronts, the stacked cardboard); 440,169 triangles (limit about 450k). Looked at close up,
  through the Recycling Guide camera and through the main menu camera. In Unity: the FBX imports with no warning; the
  main menu seen in Edit Mode; the scene saved.
- **A trade-off to show the developer:** from the main menu's high camera the awnings now hide most of the red
  lanterns hanging in the five-foot way (they still show from street level and in the close shots). Lowering them
  would bring them to head height. Not changed; for the developer to judge.
- **Not seen:** anything in Play.

#### Iteration 39: camera moves between the menu screens, with Cinemachine (2026-11-14, V2, D69)
- **Goal (the developer's words):** "is it possible to make the camera transition to that spot instead just
  teleporting? ... We need to use Cinemachine right?", "I want us to use package for this if possible instead of
  script first", and after Iteration 38: "After that then, we'll continue to v2."
- **Built:**
  - **The town on four more screens:** Recycling Guide, Achievements, Leaderboard and Settings each have the main
    menu's town rig (`Dioramas/Diorama_Menu`) at their own Blender camera, with the picture (`Diorama`) above their
    flat `Background`.
  - **Cinemachine 3.1.7:** the rig's camera has a `CinemachineBrain` on Manual Update (`DioramaRig` updates it each
    frame, then adds the camera sway, then draws); under each of the five Blender cameras a `Shot` with a
    `CinemachineCamera`; the scene's own shot has priority 10.
  - **The move** (`MenuCameraMoves`, `MenuNavigation`): the screen's buttons fade out (0.25 s), the target shot's
    priority rises and Cinemachine eases the camera there (1.2 s); the next scene loads in the background during the
    flight (`SceneLoader.LoadWithoutFade`, `allowSceneActivation`) and opens without the fade to black; its buttons
    fade in. The town is drawn every frame during the flight. Main menu ↔ the four screens only; How to Play, Journey
    and Challenge keep the fade; Reduce animations or dioramas off: the fade.
  - **A calm background on the four screens:** the town behind their text is blurred (2 mip levels) and washed
    towards a light cream (0.35), fading in with the buttons. A first try darkened it instead: Settings' small dark
    labels were then harder to read, so the wash replaced it. New shader values `_BlurMin`, `_Wash`, `_WashColor`;
    the screens' picture uses `M_DioramaView_Screen` (Edit Mode shows the same).
  - **Settings** (Sandbox → Visual Effects → `DioramaConfig` → *Menu camera moves (D69)*): Menu Camera Moves, Move
    Seconds, UI Fade Seconds, Screen Blur, Screen Wash, Screen Wash Colour.
  - **Tests:** `MenuNavigationTests` (4) and `ContentTests.MenuScreens_ShowTheTown_WithAShotForEveryScreen` (5 cases).
- **Unity (persistent objects created or changed):** scenes MainMenu, RecyclingGuide, Achievements, Leaderboard,
  Settings (`Dioramas/Diorama_Menu` with `MenuCameraMoves`, `Camera` + `CinemachineBrain`, five `Shot` objects; the
  canvas's `CanvasGroup`; `Diorama` picture with its own `CanvasGroup`; the installer's Moves slot); asset
  `Art/Materials/M_DioramaView_Screen.mat` (new); `DioramaConfig.asset` (new fields, defaults); shader
  `DioramaView.shader`; scripts `MenuCameraMoves`, `MenuNavigation` (new), `DioramaRig`, `DioramaMotion`,
  `DioramaConfig`, `SceneLoader`, `MainMenuController`/`Installer`, `AchievementsController`/`Installer`,
  `LeaderboardController`/`Installer`, `RecyclingGuideController`/`Installer`, `SettingsController`/`Installer`,
  `Editor/MenuLookTool.cs`, `Recreo.asmdef` and `Recreo.Editor.asmdef` (Unity.Cinemachine), tests
  `MenuNavigationTests` (new), `ContentTests`.
- **Tested:** 362 / 362 Edit Mode tests; the five scenes rebuilt and saved clean (not changed again on opening). In
  Play, driven from code: main menu → Achievements → main menu (camera positions logged along the flight, UI faded out
  and back in, clicks working after), → Settings, → Leaderboard, → Recycling Guide and back; screenshots of each
  screen; console without errors or warnings.
- **Found:** in the Editor the flight itself had no slow frame (about 160 frames a second), but opening the next scene
  took one long frame (about 1.7 s) after the camera had stopped, even with the loading done during the flight; the
  picture holds still on the arrival view meanwhile. To check in a build (⚠️).
- **Mistakes made and fixed:** the rig updated the brain in Edit Mode too, which marked each scene as changed every time
  it opened (Edit Mode now uses the camera the tool saved); the first calm background darkened the town (see above).
- **Not seen:** a real mouse click, Reduce animations on, Web and Android, a build.
- **Next:** the developer's look; then V3 (the classroom diorama).

#### Iteration 40: the blank light-blue screen during a camera move, fixed (2026-11-14, D69)
- **Reported by the developer:** "I clicked setting, I saw a camera movement than my screen turned blue-ish, after
  that it snap to setting menu with the background". They asked whether it came from switching from MainMenu to
  Settings.
- **Cause (found by reproducing it):** not the scene switch. The move fades the screen's buttons with a CanvasGroup on
  the root of the UI canvas, and the town picture was a child of that canvas, with its own CanvasGroup set to Ignore
  Parent Groups. Unity still reported the picture as fully visible, but **it stops drawing a whole canvas whose root
  CanvasGroup is at alpha 0**: once the buttons had faded (0.25 s), nothing of the canvas was drawn and the screen
  showed the camera's clear colour (#E0F5ED, light blue after post-processing) for the rest of the flight. Setting the
  main menu's group to 0 by hand, with no move and no scene change, turned the screen the same colour. The scene
  switch only added the pause before Settings appeared (the known ~1.7 s in the Editor). Two of Claude's own
  screenshots in Iteration 39 were this blank screen and had been taken for stale frames: a mistake.
- **Fixed:** each menu screen has a **`BackgroundCanvas`** (a root canvas with the same camera, plane distance and
  scaling as the UI canvas, one step lower in the sorting order, no raycaster) holding the flat `Background` and the
  town picture `Diorama`; the fade stays on the UI canvas, so it can no longer hide the town. Built by *Rebuild diorama
  rigs* (`EnsureBackgroundCanvas`, `MenuUiCanvas`), which also moves a picture made by the earlier version and drops
  its CanvasGroup; *Apply menu look* gives the background canvas no Backdrop. `ContentTests` now checks each menu scene
  has a `BackgroundCanvas`.
- **Unity (persistent objects created or changed):** scenes MainMenu, RecyclingGuide, Achievements, Leaderboard,
  Settings (new root `BackgroundCanvas` with `Background` and `Diorama` moved into it); scripts `Editor/MenuLookTool.cs`,
  `MenuCameraMoves` (tooltip), `ContentTests`.
- **Tested:** 362 / 362 Edit Mode tests; the five scenes rebuilt and saved clean; in Play (from code), a 3-second flight
  to Settings: screenshots during the flight show the town with the buttons faded out (and Settings loading in the
  background), then the Settings screen with its buttons and soft background.
- **Not seen:** a real mouse click (the developer retests).

#### Iteration 41: a smooth entrance after a camera move, with Sandbox settings (2026-11-14, D69)
- **Goal (the developer's words):** "Is there a setting that I can control to make the flight time faster or slower?
  Also, make the UI appear smoothly, which transition is best for this? Not just pop out instantly after flight, also
  can be controlled in Sandbox mode please."
- **Answer and cause:** the flight time already was a setting (Sandbox → Visual Effects → `DioramaConfig` → Move
  Seconds). The pop: the buttons faded in over 0.25 s from the screen's first frame, and in the Editor the first frames
  after a scene opens are slow (317 ms measured), so the fade was over in one or two frames. The lists' rows also slid
  in while the screen was still hidden.
- **Built:** `MenuCameraMoves.Appear`: waits for two quick frames and Appear Delay, then fades the UI in while each of
  the UI canvas's elements rises into place, one after another from the top (recommended: Fade And Rise, the usual
  screen entrance, and the way the list rows already come in); no frame moves it on by more than 1/30 s; elements moved
  by other scripts (the floating title) are followed. `MenuEntrance` (the timing maths). `ListStagger` waits until its
  screen can be seen. New `DioramaConfig` settings under *Menu screen entrance after a move*: Appear Style (Fade, Fade
  And Rise, Fade And Grow), Appear Ease (Smooth, Gentle, Springy), Appear Seconds, Appear Stagger, Appear Rise, Appear
  Grow From, Appear Delay; UI Fade Seconds renamed UI Fade Out Seconds (the saved value carries over).
- **Unity (persistent objects created or changed):** `Data/Config/DioramaConfig.asset` (new fields, defaults); scripts
  `MenuCameraMoves`, `MenuEntrance` (new), `DioramaConfig`, `ListStagger`; tests `MenuEntranceTests` (new),
  `MenuNavigationTests`. No scene changed.
- **Tested:** in Play from code, main menu → Achievements: the entrance logged each frame (see `GAME_SYSTEMS.md` §10.12
  checks) and Achievements → main menu (the floating title followed without a jump); 367 / 367 Edit Mode tests.
- **Not seen:** by eye, the other styles and curves (the developer compares them in the Sandbox).

#### Iteration 42: load first, fly after (2026-11-14, D69)
- **Reported by the developer:** "There's minor stutter after the camera finish the flight. The stutter appear briefly
  then the UI menu would come. Is it because the scene is loading? How to patch this up?" Then: "Maybe it's my mistake
  for choosing 2D pipeline for this project..."
- **Cause (measured):** yes, the scene switch. A timeline logged in Play: the camera stopped at 0.6 s (their Move
  Seconds, 0.6), Settings opened at 0.59 s, then frames of 377 ms and 57 ms. The Profiler shows what fills them:
  `Application.LoadLevelAsync Integrate` (setting up the new scene's objects, about 340 ms) and
  `GarbageCollectAssetsProfile` (clearing unused assets after a scene change, about 50 ms). Not the 2D renderer: the
  town has its own 3D renderer, and a scene switch costs the same in any pipeline (less in a built game).
- **Fixed ("load first, fly after"):** the screen being left only fades its buttons out (camera still) and hands over;
  the next screen opens, its long frame falling on a still picture, starts its camera at the previous screen's spot
  (static `flyFrom`, that shot at priority 20) and, after two quick frames, flies to its own; then its elements come in.
- **Unity (persistent objects created or changed):** scripts `MenuCameraMoves`, `MenuNavigation` (comments). No scene or
  asset changed.
- **Tested:** in Play from code, timelines: main menu → Settings (opened 0.51 s, 348 ms frame at 0.58 s, flight 0.60–1.20 s
  without a slow frame, buttons in at 1.60 s) and Settings → main menu (387 ms frame before a smooth flight 0.63–1.24 s);
  367 / 367 Edit Mode tests.
- **Left as it is:** the long frame itself (now before the flight). Removing it would need the town kept in one scene
  that stays loaded, with the five screens' UI loaded on top (additive scenes): a bigger change, offered to the
  developer, not done.
- **Not seen:** by eye; a build.

#### Iteration 43: the menu's five screens in one scene (2026-11-14, D70)
- **Goal (the developer's words):** "So all the scene will left unused right? But it will fix the loading issue? Nothing
  will cause problem?", "Isn't it a better practice to just use all in one single scene menu? Make it easier and less
  complex.", then "Yes. Proceed".
- **Found first (measured):** opening Settings, town and all, on top of the current screen had no frame over 23 ms; the
  ~0.4 s frame came from the full scene swap (closing the old scene and the clean-up of unused assets in one frame), not
  from the town. Only the main menu opened the four screens (checked), so the change stayed contained.
- **Built:**
  - **`MenuScreens`** (new, with `MenuScreen` and `IMenuScreens`): one screen shown at a time; a switch switches the
    next screen on hidden (its lists build at the click), flies the camera (Cinemachine priorities) while the current
    screen fades out and is switched off, then brings the next screen in (the entrance of Iteration 41); instant with
    Reduce animations or moves off. Always starts on the main menu.
  - **The merge** (Recreo → Tools → Menu screens → *Merge the four menu screens into MainMenu*, run once): each screen's
    canvas and installer moved into MainMenu under `MenuScreens/Screen_<Name>`, canvases pointed at the menu's camera;
    their cameras, event systems, lights, post-processing and town copies stayed behind; the four scenes out of Build
    Settings and archived with `git mv` to `Archive/2026-11-14_menu_scenes/Scenes/`.
  - The four screens' installers build their controllers on `OnEnable` and dispose them on `OnDisable`; their Back
    shows the main menu; `AchievementsView.ClearRows` and `RecyclingGuideView.ClearCards` (new) and
    `LeaderboardView.ClearRows` empty a list before it is filled again; `ListStagger` waits for its screen in real time.
  - `DioramaRig` updates the brain with at most 1/30 s a frame (a slow frame slows the flight instead of making the
    camera jump; seen once when a test's own compile froze the game).
  - *Preview: <screen>* commands to see and edit each screen in Edit Mode.
  - Removed and archived: `MenuCameraMoves`, `MenuNavigation` (`IMenuMoves`), `MenuNavigationTests`,
    `M_DioramaView_Screen.mat`; `ISceneLoader.LoadWithoutFade`; four `SceneNames` constants.
  - Tests: `MenuScreensTests` (3, new); `ContentTests.MenuScene_HasTheFiveScreens_OverOneTown` replaces the five
    per-scene checks; the menu-look checks now cover MainMenu and HowToPlay.
- **Unity (persistent objects created or changed):** scene MainMenu (`MenuScreens` with `Screen_MainMenu`,
  `Screen_RecyclingGuide`, `Screen_Achievements`, `Screen_Leaderboard`, `Screen_Settings`, each with its canvas and
  installer; the rig rebuilt); scenes RecyclingGuide, Achievements, Leaderboard, Settings archived; Build Settings (4
  scenes); scripts `MenuScreens` (new), `MainMenuController`/`Installer`, `AchievementsController`/`Installer`/`View`,
  `LeaderboardController`/`Installer`/`View`, `RecyclingGuideController`/`Installer`/`View`,
  `SettingsController`/`Installer`, `ListStagger`, `DioramaRig`, `SceneLoader`, `SceneNames`, `Editor/MenuLookTool.cs`;
  tests `MenuScreensTests` (new), `ContentTests`.
- **Tested:** the merge read back (no broken reference, every installer slot filled, every canvas on the menu's camera);
  in Play from code, every screen and back twice: worst frame 13–26 ms (Recycling Guide 36–47 ms while building its
  cards at the click), each flight 0.6 s, the lists the same on the second visit (10 achievements, 1 leaderboard row,
  36 cards); Achievements and Settings seen in Play and in Edit Mode (Preview); 362 / 362 Edit Mode tests (run through
  Unity's Test Runner API: the MCP's test tool was stuck on a run started while the developer was in Play Mode).
- **Mistake made and fixed:** a Preview left the scene showing Settings when it was saved; switched back to the main
  menu and saved (the game starts on the main menu either way).
- **Not seen:** a real mouse, Reduce animations on, a level → Menu, a build.

#### Iteration 44: the main cameras on a Universal Renderer, phase B0 of the renderer move (2026-11-21, D71)
- **Goal (the developer's words):** "move my game project to 3d rendering pipeline instead of stuck in 2d pipeline,
  which is a massive changes", then "We need to do Stage B" (the 3D world drawn directly by the main camera). On 21 Nov
  they accepted the six recommendations in `NextUpdate.md` 8.4 ("Yes, all six"): the phase order B0–B7, a branch
  (`renderer-universal`), the 2D packages kept until B7, the supervisor told before the look changes (B2 onwards),
  V3–V5 after N2, a 10-a-second fallback for phones if needed, the pixel look decided at B5. Beta-test build: early
  December 2026.
- **Before it:** Iterations 34–43 committed on `main` as `be8679e` (the developer pushes it); this work is on the new
  branch `renderer-universal`.
- **Built (phase B0, stage A of `NextUpdate.md` 8.3):**
  - **`RendererMain.asset`** (new, `Assets/Settings/`): a copy of `Renderer3D` with Post Process Data set to URP's own
    `PostProcessData` (the 2D Renderer had it; without it the menus' bloom and colour adjustments stop) and
    Intermediate Texture *Auto* instead of *Always* (no extra full-screen copy when a camera doesn't need one).
  - **`UniversalRP.asset`:** index 0 now `RendererMain` instead of `Renderer2D`; indexes 1 (`Renderer3D`) and 2
    (`RendererDiorama`) unchanged, because `PlayFieldConfig.rendererIndex` and `MenuLookTool.EnsureDioramaRenderer`
    rely on them. Every quality level uses this asset.
  - **The four scenes:** the `Global Light 2D` deleted in MainMenu (saved on *Preview: Main menu*), HowToPlay,
    Gameplay and Challenge. The Main Cameras were not changed (renderer "default"; post-processing on in MainMenu and
    HowToPlay, off in the levels and Challenge; culling masks as before).
  - **Archived:** `Renderer2D.asset` (nothing referred to it after the switch, checked with a reference scan) and a copy
    of the old `UniversalRP.asset`, in `Archive/2026-11-21_renderer2d/`.
  - **Tests:** `ContentTests` +2: the URP asset lists RendererMain / Renderer3D / RendererDiorama, all Universal, the
    default is 0 and RendererMain has post-processing data, `PlayFieldConfig` still uses index 1, `Renderer2D` gone;
    no Light2D in any Build Settings scene.
- **Unity (persistent objects created or changed):** asset `Assets/Settings/RendererMain.asset` (new);
  `Assets/Settings/UniversalRP.asset`; scenes MainMenu, HowToPlay, Gameplay, Challenge (the 2D light removed);
  `Assets/Settings/Renderer2D.asset` archived; test script `ContentTests`. No game script changed.
- **Tested:** each scene's Main Camera reports `UniversalRenderer`; before/after pictures (960 × 540, Edit Mode) of the
  main menu, Achievements (Preview), How to Play, Level 1 and Challenge compared pixel by pixel: How to Play identical
  (post-processing on), the others differ only where the town's trees and flags or the Freeze button moved between
  captures (0.02–3.4 % of pixels, no colour shift); 364 / 364 Edit Mode tests; console clean.
- **The developer's test (21 Nov 2026, in Play):** "Looks the same".
- **Not seen:** the Scene view's new lighting of the dioramas, a build, Web and Android.
- **Next:** **B1, measure first** (the cost of drawing the town live every frame).
- **Committed** on 21 Nov 2026 as `6c52fc1` on `renderer-universal`, at the developer's request (the three font assets
  whose glyph atlases Unity filled while drawing the scenes were left out).

#### Iteration 45: phase B1, measuring the cost of drawing the town every frame (2026-11-21, D71)
- **Goal:** the developer chose "Editor + Android phone" for B1: measure in the Editor, and give them an Android
  development build to measure on their phone, before B2 rebuilds the main menu.
- **In the Editor** (Play Mode, main menu idle; laptop GPU NVIDIA GeForce RTX 2050, CPU AMD Ryzen 5 7535HS, Direct3D
  12; the town's picture 2560 × 1440, 4× MSAA, HDR): town drawn 10 times a second, GPU 2.4 ms a frame on average (95th
  percentile 5.8 ms); drawn every frame, GPU 5.7–6.2 ms (p95 8.7–9.3 ms), the extra draw 0.9 ms of CPU. One draw of
  the town ≈ 3.5 ms of GPU on this PC. Saved progress unchanged afterwards (only Unity's own session counters moved).
- **For the phone:** new test scene `Assets/_Project/Scenes/Tests/B1_TownLive.unity` (a copy of MainMenu's `Dioramas`,
  439,437 triangles, its `DioramaRig` off and the camera drawing to the screen every frame with bloom), checked in Edit
  Mode by rendering its camera (sky, roofs and pavement, nothing black). Not in the game's Build Settings.
- **The Android build:** the Editor was switched to Android (101 s of re-import), a **development build of that one
  scene** made from code (IL2CPP, ARM64, an .apk; 483 s; 0 errors) with Frame Timing Stats on for the build only (so the
  Rendering Debugger shows GPU times), then switched back to Windows (10 s) and Frame Timing Stats saved off again:
  `Builds/B1_Android/Recreo_B1_TownLive.apk` (68 MB; `Builds/` is not in Git). Its package id is still Unity's template
  `com.DefaultCompany.urp_2d` (to settle before a real Android build, T4).
- **Unity's own changes from the switch, not committed:** URP's shader prefiltering values in `UniversalRP.asset`
  (recomputed at each build), a resource entry in `UniversalRenderPipelineGlobalSettings.asset`, Android's batching
  defaults in `ProjectSettings.asset`, and a `.utmp/` temp folder at the project root.
- **Tested:** 364 / 364 Edit Mode tests after the round trip (MainMenu open again).
- **The developer's phone** (21 Nov 2026, their screenshot of Display Stats; model not given; the town drawn every
  frame): 34.8 fps average (min 23.9), frame time 32.75 ms, CPU main thread 4.55 ms, render thread 1.72 ms, **present
  wait 28.18 ms**, GPU 4.74 ms average (max 6.88; URP warns that GPU timings on tile-based phone GPUs may be inexact).
  Reading: the phone is held at about 30 fps by Unity's default for mobile (the game never sets
  `Application.targetFrameRate`), and spends most of each frame waiting; the work itself (≈ 5 ms CPU, ≈ 5 ms GPU)
  would fit 60 fps on paper. **Result:** drawing the whole town every frame is fine on this phone; no fallback and no
  lightening needed before B2 (question 5 answered by the measurement). Not measured: 60 fps, a warm phone after a
  few minutes. Found on the way: the whole game runs at 30 fps on Android today, for the same reason.
- **Committed** on 21 Nov 2026 as `337e22f` on `renderer-universal` (with `.utmp/` in `.gitignore`). The developer's
  answers the same day: B2's blur, wash and tilt-shift with **URP's Depth of Field**; a **30/60 fps choice in Settings**
  (default 60; planned D72); commit B1.

#### Iteration 46: phase B2, the main menu over the live 3D town (2026-11-21, D71)
- **Goal (the developer's words):** "When will we modify the canvas so it display the real 3D diorama instead of
  through 2d plane like a TV?", then "Yes, start B2" (the plan put to them: the town's camera draws to the screen, the
  menu on top, Depth of Field for the blur).
- **Built:**
  - **`DioramaRig` → Draws To Screen** (new saved checkbox) and **Calm Volume** (new slot): the camera stays switched
    on and draws itself every frame (Edit Mode too); the rig still flies it with Cinemachine, sways it and applies the
    look and the preset; the Calm Volume's weight follows `Calm` (the side screens' blur and wash, faded by
    `MenuScreens` as before); with dioramas off the camera keeps running with culling mask 0 (the UI camera needs a Base
    camera) and the fallbacks show. New `PreviewCalm` (Edit Mode) and `RenderPictureInto` (a picture without the UI).
  - **`MenuLookTool` → Rebuild diorama rigs** builds this for the menu scene: the town camera Base, to the screen, SMAA,
    `Main Camera` an Overlay in its stack; `CalmVolume` (priority 20, weight 0) with the new profile
    `Art/PostProcessing/DioramaCalm_Menu.asset` (Gaussian Depth of Field 0–25 m, radius 1.5; Color Adjustments exposure
    +0.45, contrast −30, saturation −25, a cream filter); a Gaussian **Depth of Field** added once to `DioramaPost_Menu`
    (45–130 m, radius 1) in place of the picture's tilt-shift; the `Diorama` RawImage removed; `Background`, `Ground`
    and `BinsDecor` as fallbacks. A rebuild keeps tuned values. *Preview: <screen>* sets the calm weight.
  - `DioramaPictureExport` draws the menu's town once into a Full HD texture; the Sandbox's Visual Effects tab shows both
    menu profiles; `DioramaConfig`'s tilt-shift and Screen Blur / Wash tooltips say they now apply to the levels only.
  - Tests: `ContentTests` +1 (`MainMenu_DrawsItsTownLive_WithTheUiStackedOnTop`), the two menu checks updated.
- **Unity (persistent objects created or changed):** scene MainMenu (rig rebuilt: `Dioramas/Diorama_Menu` with its
  `Camera` (Base, stack), `Volume`, new `CalmVolume`; `Main Camera` Overlay; `BackgroundCanvas/Diorama` deleted;
  `Background` saved off); assets `Art/PostProcessing/DioramaCalm_Menu.asset` (new), `DioramaPost_Menu.asset` (+Depth
  of Field); scripts `DioramaRig`, `DioramaConfig`, `Editor/MenuLookTool.cs`, `Editor/DioramaPictureExport.cs`,
  `Editor/SandboxWindow.cs`, `ContentTests`. The levels (Gameplay) are unchanged until B3; `RT_Diorama_Menu` and
  `M_DioramaView` stay in the project (the levels use `M_DioramaView`; the texture is archived in B7).
- **Tested:** the rebuilt scene read back (every slot and setting above); in Play from code, the main menu over the
  live town with the menu on top, and Achievements reached by its camera move with the town blurred and washed
  (screenshots); 365 / 365 Edit Mode tests.
- **Not seen:** a real mouse on every icon button and Back, Reduce animations on, dioramas off, 19.5:9 (the wider
  screen shows a little more town at the sides), the Depth of Field on a phone. The saved progress was not compared
  with the backup this time (two days passed and the developer plays between sessions); the check only showed the main
  menu and opened Achievements.
- **Committed** on 23 Nov 2026 with the docs, at the developer's request ("Commit and push to github first for v1.8"),
  as `dad4cae`, and pushed (`renderer-universal` is now on GitHub).

#### Iteration 47: How to Play the same size as Play (2026-11-23, amends D68)
- **Goal (the developer's words):** "My supervisor wanted the how to play button to be the same size as the play
  button. How do we adjust this?", then "Yes, same size now".
- **Built:** MainMenu → `MenuScreens/Screen_MainMenu/MainMenuCanvas/MenuButtons/HowToPlayButton`: 400 × 96 →
  **560 × 150** (Play's size), its label's auto-size maximum 52 → **84 pt** (Play's), the label's padding copied
  from Play's, moved from y −195 to **−200** so a 30-unit gap stays between the buttons. Saved.
- **Unity (persistent objects changed):** scene MainMenu (`HowToPlayButton` and its label). No script changed.
- **Tested:** seen in Play (screenshot): both buttons the same size, nothing over the town's bins or the title.
- **Also discussed:** the tutorial level waits for the tutorial (classroom) diorama (the developer: "We'll do this
  later along with tutorial diorama").
- **The Figma UI redesign (same session; the developer: "Let's redesign the 2D UI using figma mockup. Nice looking
  design", then "3 fresh directions" on all four screen groups):** a new page **v1.9 UI directions** in the file
  "Recreo - UI mockup v1.8" (https://www.figma.com/design/gkltyihLhYdBZ1I8FlKvZn?node-id=25-2882), three directions, each with ten 1920 × 1080 screens (main
  menu, mode choice, gameplay HUD, skill check, results, pause, Recycling Guide, Achievements, Leaderboard, Settings)
  and a kit of Figma components (buttons, icon buttons, HUD chip, achievement and leaderboard rows, guide card):
  **L Tanah Liat** (soft clay: puffy buttons with a solid lip, cream panels, Baloo 2 + Nunito), **M Kertas Lapis**
  (layered paper craft: paper sheets on coloured backing, tape, letter tiles, Grandstander + Mali) and **N Lencana**
  (embroidered badges: stitched patches, ribbon titles, green, navy, cream and gold, Bowlby One SC + Nunito Sans).
  Real Malay text from the string tables; backgrounds are the game's own town and Level 1 campus pictures (the
  campus exported with Recreo → Tools → Save diorama pictures and uploaded); How to Play the same size as Play in
  all three. Each screen checked by screenshot; faults fixed (small buttons' labels, the results buttons, the
  leaderboard's rank circles). The builder is stored in the file (`getSharedPluginData('recreo', 'lib19')`).
  The developer then asked for more options ("Isn't there more option that I can choose?") and, while they were
  being built, for a **mature** look: "I want UI that look mature, because this game target audience is for 18 years
  old and above." Six more directions on the same page and builder: **O Daun** (botanical eco), **P Neon Pasar
  Malam** (night-market neon), **Q Kilat** (glossy arcade), then three aimed at adults: **R Majalah** (editorial:
  warm paper panels, Fraunces serif titles, DM Sans uppercase buttons, forest/terracotta/sand), **S Kaca Gelap**
  (dark frosted glass that blurs the town, one mint accent, Manrope) and **T Papan Tanda Awam** (civic wayfinding:
  black and white, square corners, Archivo, the four bin colours as a band under every title). Judged against the
  brief: L, M, O and Q read young; N and P are in between; R, S and T are the mature ones. Each button row shares one
  label size. Then the developer: "I want an intuitive UI like v1.8 UI mockup recycled cardboard" (direction F of
  14 Nov). The mockup file sat in another person's Figma folder on a Starter plan, whose MCP call limit ran out; the
  developer duplicated it into their own copy (https://www.figma.com/design/DbXwJNShXhvWpHKIFiGp2E?node-id=25-2882), and two more directions were built
  there: **U Kotak Kitar** (F refined: kraft-board panels with a dark brown edge and dashed cut lines, tape on titles,
  the marker face only for titles and the logo, Nunito for all other text; green = go, blue = secondary, red = stop)
  and **V Kotak Stensil** (the same cardboard as a shipping box: stencil titles in Saira Stencil One, Archivo with
  uppercase buttons, no tape or tilt). The copy is now the working file. **The developer picked V** ("V · Kotak
  Stensil"), with the title moved down below the top-right buttons (done in Figma too); built in Unity in Iteration 48
  (D72).
  The Figma account now has a Full seat on the student team plan (no more 20-calls-a-month limit).

#### Iteration 48: the cardboard UI, direction V "Kotak Stensil", on every screen (2026-11-23, D72)
- **Goal (the developer's words):** after the Figma directions L–V (Iteration 47), "V · Kotak Stensil", then "But move
  the title down a bit since it's overlapping with the top right button"; in the follow-up questions: download the two
  fonts ("Yes, download them"), keep the chalkboard skill check ("Keep the chalkboard"), all screens at once ("All
  screens at once (Recommended)").
- **Built:**
  - **Sprites redrawn in place.** `ArtSource/UI/make_cardboard_ui.py` (new, Python + Pillow, drawn 4× and scaled down)
    overwrites the kit's PNGs under their old names (`Art/UI/Px_*.png`), so every prefab and scene that uses them
    follows without rewiring: `Px_Box` (grey cardboard box with a dark edge, a 5-unit lip and a dashed cut line, tinted
    by the game), `Px_Card` and `Px_Cardboard` (kraft #DFC497 with a dark brown edge #4E3A26 and a brown cut line),
    new `Px_Paper` (light paper #F6EBD6 for the fact panel, the hint banner and the nickname box), `Px_Circle`,
    `Px_Ring`, the two hearts (red with a dark edge; hollow kraft) and the 15 line icons. All 64 × 69 boxes have
    9-slice borders 22 / 27 / 22 / 22 (the bottom holds the lip); the middle is exactly one dash period (20), so the
    boxes are drawn **Tiled** and the dashes keep their length on any size. `Px_Chalkboard` is unchanged. The v1.8
    pixel PNGs and `make_pixel_ui.py` are archived in `Archive/2026-11-23_pixel_ui_kit/`.
  - **Fonts:** **Archivo** (Medium for text, Bold for bold text, ExtraBold for button labels) and **Saira Stencil One**
    (titles), both SIL OFL, downloaded to `Assets/ThirdParty/Archivo/` and `SairaStencilOne/` with OFL.txt and
    SOURCE.md; four TextMeshPro font assets in `Art/Fonts/` (Archivo Medium's weight 700 is the real Bold). Pixelify
    Sans, Press Start 2P and their font assets are archived (nothing uses them; a content test checks).
  - **`Editor/CardboardKitTool.cs` (new):** Recreo → Tools → UI kit → *Apply the cardboard look (D72)* (and a dry
    run). Each tinted box takes a role from its v1.8 colour: yellow (go) → **green** #2F6B3F, mint (again) → **blue**
    #2F5F8A, coral (stop) → **red** #B23B2A, pale blue and grey → the **kraft** card; the mockup's exceptions by name
    (End Game red, Reset progress kraft, the two mode cards kraft, How to Play blue, New best gold). Boxes and cards
    draw Tiled (Sliced when small); fonts move to Archivo and Saira; button labels in capitals (a TMP style, the string
    tables are unchanged), cream on green, blue and red, ink on kraft; text colours to V's ink #2A1D11, muted brown,
    green and gold; the colours the views apply at run time (stars, rank badges, guide cards, the timer, the language
    buttons, the feedback card) to V's palette. Only a value that differs is written, so prefab instances keep
    inheriting, and running it again changes nothing (checked).
  - **Titles** (`UiKitTool` → *Put titles on cardboard*): Saira Stencil One in ink, capitals, a little spaced; plates
    with tighter padding; and now also the headings of the Pause card, its Settings card, the Results card and the
    nickname card. **The main menu's title plate moved down 46 units** so it no longer reaches the row of icon buttons.
  - **HUD chips** (*Add HUD chips*): the score, the timer and the level sit on small kraft chips, as in the mockup, so
    the ink text reads over any part of the 3D scene; each chip is a sibling just behind its label, sized for the
    longest text in either language (HudView moves and hides the labels, so the chips are not their parents). Challenge
    has no level chip (its hearts take that place).
  - **`SettingsView`:** two new slots, the language buttons' labels, so the chosen language's label is cream on its
    green box and the other ink on the kraft one.
  - **`UI_GuideCard`:** the item name kept inside the card's cut line (insets 12 / 15, auto-size down to 10 pt).
- **Unity (persistent objects changed):** every prefab with a box, card or text (`UI_AchievementRow`,
  `UI_AudioSettings`, `UI_Bin`, `UI_Button`, `UI_CategoryCard`, `UI_FeedbackPopup`, `UI_GuideCard`, `UI_HintBanner`,
  `UI_ItemCard`, `UI_LeaderboardRow`, `UI_NicknamePanel`, `UI_PausePanel`, `UI_ResultsPanel`, `UI_SkillCheckPanel`,
  `UI_SkillToken`, `Systems`) and the scenes MainMenu, HowToPlay, Gameplay and Challenge; new objects
  `TitlePlate` (four panel headings), `HUD/ScoreLabelChip`, `TimerLabelChip`, `LevelLabelChip` (Gameplay; Challenge
  without the level chip). Scripts: `UiKitTool` (changed), `CardboardKitTool` (new), `SettingsView` (changed),
  `ContentTests` (changed).
- **Tested:** 365 / 365 Edit Mode tests (the UI kit check now names the cardboard fonts and fails if a scene or prefab
  still uses a pixel font). Seen in Play (screenshots, English, 16:9): the main menu (the title clear of the icon
  buttons), Recycling Guide, Achievements, Leaderboard, Settings (the language swap), the mode choice, the Level 1 HUD
  with its chips, Pause, Results, the chalkboard skill check (shown by hand), How to Play. No console errors.
- **Issues found and fixed on the way:** the tool first missed the title font after a scene switch (Unity unloads
  assets the closed scene used; the tool now reloads its fonts per scene and matches the old fonts by name); a prefab
  instance kept the old font's material (fixed by the tool); the title plates sat over the screens' subtitles (tighter
  padding); a re-run put the chips in front of their labels (sibling order fixed).
- **Not seen yet (the developer tests):** Malay, 19.5:9, the Challenge HUD with hearts, the nickname card, the feedback
  card, the hint banner, the achievement toast, the Recycling Guide names after their fix, a phone.

#### Iteration 49: the Recycling Guide as in the mockup; item descriptions and notes; Back as an icon (2026-11-23, D72)
- **Goal (the developer's words):** with a screenshot of the V mockup's Recycling Guide, "Update the Recycling guide to
  be like this too please, along with the back button". Their answers: details in a **pop-up card**; a locked card shows
  a **circle and "?"**; **no count line**; and "Use /humanizer skills for description of every item, along with comment
  about the item that I can edit myself. For example, for soda can, \"A generic soda can to avoid copyright 0_0\"."
- **Built:**
  - **Tabs and grid:** four bin tabs under the title (the open one in its bin's colour with a cream label, the others
    kraft) over a 6 × 2 grid of 230 × 272 portrait cards (picture on top, name below); the screen opens on Paper; a tab
    click rebuilds the grid and replays the cards' entrance (`ListStagger.Replay`, new).
  - **Locked cards:** a blank muted-brown circle and "?" (new key `recyclingGuide.lockedName`), no name or picture, on a
    darker, slightly see-through card; the bin strip is gone (the tab says the bin).
  - **Pop-up card** (`DetailPopup`, saved inactive, a `PopupPanel`): picture, name, the bin pill, the item's
    description, the bin's reason, the hint, the developer's note (italic, small), a ✕ button, and a light cream wash
    behind it that also closes it. The side panel, its "pick a card" line and the count line are removed.
  - **Descriptions and notes:** `item.<id>.desc` and `item.<id>.note` for all 36 items in both string tables, written
    after a look at each item's picture and with the humanizer skill's rules (plain sentences, no dashes, nothing
    invented beyond the picture and the bin); the drink can's note is the developer's own example; the Malay ones are
    drafts. The developer edits them in the string tables (GAME_SYSTEMS §7.2).
  - **Back buttons:** the Back button of the Recycling Guide, Achievements, Leaderboard, Settings and How to Play is a
    112 × 112 kraft square with the back arrow, bottom left, as in the mockup (its text label saved off).
  - **Tools:** `Editor/GuideScreenTool.cs` (new): Recreo → Tools → UI kit → *Recycling Guide: tabs, grid and pop-up
    (D72)* and *Back buttons as icons (D72)*; both safe to run again (checked by running twice).
- **Unity (persistent objects changed):** scene MainMenu (`RecyclingGuideCanvas`: new `Tabs` with four `Tab_*`,
  `Cards` resized, new `DetailPopup` with `Backdrop`, `Card`, `Card/Text`, `Card/CloseButton`; removed `CountLabel`
  and `Detail` (its parts moved into the pop-up); the four `BackButton`s), scene HowToPlay (`BackButton`),
  `UI_GuideCard.prefab`, `StringTable_ms` and `StringTable_en` (+73 keys each). Scripts: `RecyclingGuideView`,
  `RecyclingGuideController`, `GuideCardView`, `ListStagger`, `TextKeys` (changed), `GuideScreenTool` (new),
  `UiKitTool`, `ContentTests` (changed).
- **Tested:** 366 / 366 Edit Mode tests (+1: every item has a description in both languages, notes in both or neither,
  the "?" key). Seen in Play (English, screenshots): the Paper and Plastic & Metal tabs, the pop-up of the drink can and
  of the sardine tin (with its hint and note), ✕ closing it and clearing the selection, the look of locked cards (shown
  by hand, no saved data changed), the new Back button. No console errors.
- **Issues found:** a dark backdrop barely showed over the menu (a red test colour did show), so the backdrop is a light
  cream wash instead; the cause was not looked into (C2). Long names on two lines touched the pictures (pictures made
  smaller).
- **Not seen yet (the developer tests):** Malay, a locked card's pop-up, the backdrop click, the other screens' new
  Back buttons, a phone.
- **Fix after the developer's screenshots (same day):** "Left over rice, aluminium food tray and envelope is too high
  up", then "Egg tray and clear plastic fruit tray is also high up". The pictures are centred in square images, so a
  flat item floated in the middle of the box while bottles reached its bottom. `GuideCardView` now lowers each picture
  until its visible bottom rests on one baseline just above the name (`pictureBaseline`, 4 units), reading where the
  visible part ends from the sprite's tight outline (`Sprite.vertices`); the art files are unchanged. Seen in Play on
  the Paper, Plastic & Metal and General Waste tabs. The developer also asked whether the cards could use the levels'
  shading; it can (the levels film the real 3D models with the same toon and Pixel Cel look), not built yet (C3).
- **Then (same day), the developer: "The achievement logo doesn't look the same as the one in figma and scrap the
  live card model. Only picture of item with shading."** Built: (1) `Px_IconTrophy` redrawn in
  `make_cardboard_ui.py` after the mockup's trophy (a wide cup with a round bottom, a loop handle each side, a stem
  that flares into the base, a base line; Figma's stroke); (2) Recreo → Tools → **Render item pictures (toon style)**
  (`MenuLookTool.RenderItemPictures`, new): films each of the 36 item models once the way the levels show them (rest
  angle, view direction, the selected toon style, the scene's `ModelStage` lights, ink outline scaled to the picture),
  framed tightly, and writes the 512 × 512 picture over `Art/Items/Item_<id>.png`; the Blender renders are archived in
  `Archive/2026-11-23_item_renders/`. Seen: all 36 on a contact sheet, the Paper tab in Play, the new trophy in the
  main menu. Note: the pictures must be filmed again after a toon style change in the Sandbox.
- **Then (same day), the developer, with screenshots of the four tabs: "Some of the item look like it's been badly
  cropped. Correct it".** Cause: the item PNGs are imported with Sprite Mode *Multiple*, and each one's single sprite
  still had the rectangle cut around the old Blender render's visible part (the drink can: 198 × 381 pixels from
  x 157, y 66). Writing a new picture over the PNG keeps that rectangle, so it sliced through the new pictures, which
  are framed differently. Fix: `MenuLookTool.FullSpriteRect` (new) sets each sprite's rectangle to the whole 512 × 512
  picture and keeps the sprite's name and ID, so every `WasteItemData.icon` still points to it. `RenderItemPictures`
  now calls it after each picture, and it was run once on the 36 pictures already there (36 widened, all read back as
  512 × 512). `Recreo.Editor.asmdef` now references `Unity.2D.Sprite.Editor` (the sprite editor's data API). The art
  files are unchanged. Seen in Play: all four tabs with every picture whole, and the greasy pizza box's pop-up; no
  console errors. 366 / 366 Edit Mode tests. Only the Recycling Guide shows these pictures (the levels show the 3D
  models; the flat picture is only a fallback for a scene without a `ModelStage`).

#### Iteration 50: the beta scope, the walkable town and its litter (2026-11-28, D76, D77)

**Why.** The developer read `Gameplan/` (26 Nov, with the supervisor's critique) and decided for the Friday 4 Dec beta:
"the 3D must be implemented", then "I want an area where player can walk though ... tap to move" (an isometric,
tap-to-move town, not first- or third-person), then "Walk + live levels" (items keep today's drag until after the beta).
Scope and plan: `NextUpdate.md` section 0. Docs are light this week (the developer agreed); the full GAME_SYSTEMS.md
write-up follows after the beta.

**Built.** (1) Committed Iterations 47–49 with version 1.8 / Android code 9 / package `com.recreo.game`, Android
landscape-only, tag `v1.8-beta-fallback` and a backup APK. (2) Player figure in Blender (`BlenderSource/Characters/`).
(3) Four litter piles (`BlenderSource/Town/`), revised after the developer's screenshots (bags, bubble tea, cans,
clamshell, cardboard bundle, carrier bags), with grime, dust, stains and wear painted into the vertex colours following
the `blender-texturing` skill, and game copies reduced to 45k triangles each with the `blender-game-optimization`
skill's budgets (the full ones ~2.1 M triangles, which the developer rightly feared would lag). (4) The Diorama shader's
optional See-through mode and `DIO_Clear.mat`. (5) `Features/Town` (route, rules, controller, views, installer),
`TownConfig`, Journey routed through the town, `TownTests` (8), 14 strings. (6) `TownTool` built the town into MainMenu
(player, spots, NavMesh, follow shot, Screen_Town). (7) 28 Blender skills installed in `.claude/skills/`.

**Tests.** Edit Mode 374/374 (28 Nov). The developer played the town on 28 Nov and reported three faults, fixed the same
day: the spot card's text inside the title plate, the "Clean up" label off centre, Results' Menu button leaving the town
(now only "To Town" and Retry; the town opens at once on return). The litter looked missing because the developer's
save already cleans every spot (correct); `TownConfig` → Preview All Dirty shows it for testing. The player figure is a
placeholder (ASSET_TRACKER ENC-10).

#### Iteration 51: the walkable town's touch-up (2026-11-28, D78)

**Why.** The developer: "Since we're making a walkable environment now, the main menu need major touch up." The menu
town was built for the main menu's far shot; the walking camera showed it from close up: mostly floor, four spots that
looked alike on one strip of pavement, signs reading "Label" in Edit Mode, and the world ending in a flat green plane
behind the walking area and past the shophouse row. Claude proposed a beta-sized pass (camera, readable spots, closing
the world, landmarks if time allows); the developer: "Yes, start". During the work the developer added: "Use fog to close
the world border. Also, the 4 coloured bin should be grouped together instead of seperated. The motorcycle at the right
side should be removed", then the paving's missing cross lines ("Should it be fixed or remove the vertical strip?":
Claude recommended fixing it), then "There's also asset from free-low-poly-forest folder that look suitable".

**Built.** (1) Camera: `TownConfig` → Camera Offset (-4, 12, 15), new Aim Offset (0, 0.5, -4.5) (the camera looks a few
metres ahead of the player), field of view 30. (2) Finding aids (`TownSpotView`, new `TownPathView`,
`TownRules.NextSpot`): a dashed ring round each spot (pulsing green while open and dirty, grey while locked, gone when
clean), the "!" bobbing, a dotted green path along the NavMesh to the next spot to clean, cones and barrier tape round a
locked spot, signposts 1.7× with the Malay name saved in Edit Mode; shown only on the town screen. The hint sits on a
kraft chip. (3) The world closed off: `BlenderSource/Town/build_town_walk.py` → `Town_Walk.blend` →
`Art/Models/Town/Town_Walk.fbx`: three more shophouse units at each end of the row (two objects, so only the end in view
is drawn), a kerb, a grass verge and a clipped Ixora hedge with gaps, bollards; the walking area now stops at the kerb.
(4) Border fog: the Diorama shader fades everything past a line round the town into its haze colour (two global values;
off by default, so the levels and the menu's own shots are unchanged); `TownBorderFog` on the town rig fades it in when
the town screen opens. (5) Trees at both street ends (in the fog) and grass clumps in the hedge's gaps, from "Free Low
Poly Forest" by purepoly (CC BY 4.0): six meshes, the palette texture baked into vertex colours. (6) Menu town
(`BlenderSource/Dioramas/menu_walk_fixes.py`): the four bins in one row under the recycling sign (Paper, Plastic &
Metal, Glass, General Waste), the drop-off pile and bicycle moved aside, the three right-hand scooters deleted, the
paving's lines stopped at the pavement's edge and five more cross lines (2 × 1.2 m slabs throughout); the Recycling
Corner spot moved 0.7 m forward with its sign on the right. (7) `TownTool`: Add finding aids, Place walk models (both safe
to run again; Build runs them too).

**Triangles.** Town_Walk: row ends 21.6k each, edge 18.5k, trees 10k each end, grass 20k, tape 2k per locked spot. Not
measured on a phone yet.

**Tests.** Edit Mode 375/375 (new: `TownTests.PathPointsToTheFirstOpenDirtySpotInPlayOrder`). Checked in Play from code
(English): the main menu shows no rings, markers, path or fog; the town screen shows them by the save (Community Yard
open and pulsing, Recycling Corner locked with its tape, the cleaned spots plain), the path to Community Yard, the fog at
the street's end, the grouped bins. Not seen: a real tap walk, a phone, the Malay text on the signs in Play.

**Not done.** Landmarks at the spots (a bus shelter, a house front, a community hall canopy, a recycling cage) were in
the plan "as time allows" and wait for the developer. The CC BY credit needs a place in the game (there is no credits
screen) and in the report.

#### Iteration 52: a landmark at each town spot (2026-11-28, D78)

**Why.** The developer, after Iteration 51: "Landmarks next". The four spots still read alike from the walking camera;
each now has a landmark that says what its card says.

**Built** (`BlenderSource/Town/build_town_walk.py` → `add_landmarks()`, exported in `Town_Walk.fbx` as one object each):
- **Campus Bus Stop** (`Landmark_BusStop`, 0.8k triangles): a steel bus shelter at the kerb behind the spot, its bench
  facing the road, a recycling poster (the four bins' colours) on the back panel the camera sees, a blue bus-stop sign
  with a white bus.
- **The House** (`Landmark_Home`, 1.4k): shophouse unit 2 lived in as a home: a wooden double door with a white grille
  gate in front of its shutter, slippers on a doormat, a shoe rack, a laundry rack (ampaian) with clothes. Its signpost
  moved forward onto the open pavement: at its old place the shop awnings hid the 1.7× board.
- **Community Yard** (`Landmark_Khemah`, 7.1k, mostly the chairs): a white gotong-royong canopy (khemah) with a blue and
  white valance, a folding table with a drinks cooler, bottles and a box of gloves, three plastic chairs.
- **Recycling Corner** (`Landmark_Cage`, 1.3k): a green wire drop-off cage round the cardboard and bottle crate beside the
  grouped bins, with a sign board in the four bins' colours.

Each landmark is an obstacle on the walking area (`TownTool` → Place walk models gives each `Landmark_*` its own
NavMeshModifier); every spot's stand point is still reachable from the start (path check from code: all complete).

**Tests.** Edit Mode 375/375. Checked in Play from code from the walking camera (all four landmarks) and in Edit Mode
(the House's sign). The developer's save now has Level 3 finished with 0 stars (played during the session), so the
Recycling Corner shows open and Community Yard dirty, as the rules say. Not seen: a phone, the developer's own look.

#### Iteration 53: bins v4 and the town's polish (2026-11-28, D79)

**Why.** The developer's notes the same evening, each with screenshots:
- **Lids:** first black lids for the bins (built, exported, then turned down: "The bin lid look ugly and the trash is
  clipping, can't you replicate this bin lid design?", with two photos of real wheelie bins; asked about the colour:
  "Same as body (photos)").
- **Dirt and rubbish:** "The dirty smudging (the brown thing) look ugly apply the blender skills and make the litter
  detailed, increase the triangle limit."
- **Label:** "use figma to replace this bad looking poster".
- **The town:** litter clipping with the floor, kerb blocks not connected, double pillars and gaps in the arcade floor,
  electric poles floating in the road, the player floating, cones and tape clipping ("just remove cone and tape thing"),
  loose and floating assets, "Remove the dirt grey thing under the tree", the placeholder trees "planted on the cement",
  the fog "isn't close enough, make it so I can adjust the fog in sandbox mode", "the blue trashbag is also clipping",
  "this boba drink not rendering correctly", and "check the whole scene if there's any asset that look unfinished and
  fix it".

**Built: bins v4** (`BlenderSource/Recreo3DAssets/recreo_bins_v4.blend`, `Scripts/build_bins_v4.py`; v3 untouched):
- **Lid** like the photos, in the body's colour:
  - a plate with a chamfered top edge and a deep skirt with a step near its bottom;
  - a raised panel and a finger tab;
  - two carry loops at the back corners.
- **Grime** baked from a procedural layer stack (the blender-texturing skill) into `BinGrime_<NAME>.png` (1024²) for the
  Dirty and Full versions:
  - dark runs from under the rim and a darker, uneven base;
  - small splashes, pale scuffs low down, old stains and grime in the corners;
  - a dirtier inside and a fine dust film.

  All of it is darker or paler shades of the body's own colour, with no brown shapes. The v3 dirt shapes are removed.
- **Full bins:**
  - The lid now rests at 30° (v3 rested at 20°, and the rubbish poked through it).
  - A black liner is folded over the front rim.
  - Detailed rubbish from the town's litter builders, built low-poly:
    - Paper: crumpled paper, sheets, open boxes, a bundle.
    - Plastic & Metal: cans with ring-pulls, PET bottles, carrier bags.
    - Glass: glass bottles and jars.
    - General Waste: bin bags, food boxes, carriers, paper, cans.
  - Each piece is dropped onto the heap by ray casts and kept under the lid's underside.
  - About 11–27k triangles of rubbish per bin. A check with the lid at 30° found no rubbish inside the lid.
  - Colours come from one 128 px palette, `BinRubbish_Palette.png`, so each full bin needs one material.
- **Label:** designed in Figma (new file "Recreo - Bin labels v4", https://www.figma.com/design/lERjqaZc2Sv4TrHQfMFYsl,
  components `BinLabel/<NAME>`, pictograms in `Scripts/bin_label_svgs.py`):
  - a card in the bin's deep colour with a band carrying a white recycling symbol (General Waste: a wheelie bin);
  - a big pictogram, a rule, and three chips showing what goes in;
  - no words, so it suits both languages.

  Exported to `BinLabel_<NAME>.png` (640 × 880) and covers the whole label panel. The panel takes the deep colour.
- **QA** (blender-asset-qa) on the Plastic & Metal bin. No floating parts, and the bins sit on the ground. Accepted:
  - "no UV map" on the flat-colour parts;
  - collapsed UVs on the rubbish (the palette, by design);
  - 0.4 mm label bands on the drinks;
  - the rubbish touching the lid while the lid is shut in the source file.
- **Unity:**
  - The 12 FBX and 9 PNG are in `Art/Models/Bins/`. The palette texture uses Point filtering with no mipmaps.
  - `BinLogo_<NAME>.png` and the black-lid FBX are moved to `Archive/2026-11-28_bins_black_lids/`.
  - Rebuilt: the main menu bin rigs, the play field bin rigs in Gameplay and Challenge, and the bin still pictures.
- **Menu town:** the four bins were rebuilt from the clean FBX (`Dioramas/menu_bins_from_fbx.py`, formerly
  `menu_black_lids.py`). The label is copied in as a 24 × 33 grid of vertex colours.

**Built: the town's polish:**
- **Menu town** (`Dioramas/menu_town_polish.py`):
  - **Kerb:** the blocks are 1.00 m (they meet) and 1 cm above the pavement.
  - **Arcade:** one shared pillar on each party wall, the floors fitted to their shops, and the awnings reaching into
    their pillars.
  - **Electric poles and wires:** moved from the road onto the far pavement (y 5.3), standing on it; the scooters there
    moved 0.9 m.
  - **Tree pits:** replaced by grass beds with a concrete edge.
  - **Groove strips and drain covers:** lowered to 4–5 mm.
  - The bins as above.
  - The float report is clean.
- **Walk models** (`Town/walk_polish.py`, `build_town_walk.py`):
  - **Khemah plastic chairs:** rebuilt (`dio_kit.plastic_chair`). The legs stand on the paving, and the arms run from the
    seat into the backrest.
  - **Bus-shelter back panel:** now runs from post to post.
  - **Edge kerb:** the blocks meet.
  - **Row ends:** one pillar per party wall, the floors meet, and the awnings reach into their pillars.
  - **Street-end trees:** each stands in a grass bed (`Walk_Beds`, `Walk_BedGrass`).
  - **Cones and tape:** no longer exported.
- **Litter piles** (`Town/build_town_props.py`, `spot_ground.json` from `Town/sample_spot_ground.py`):
  - The floor round each spot, and the furniture there (stools, tables, bins, bicycle, signpost), was sampled from the
    menu town in the pile's own axes.
  - Every piece rests on the real floor, and a piece over furniture is left out.
  - The bags are pushed apart until they only touch, and loose pieces are pushed out of them.
  - Bubble tea: the cup and lid are now single clear skins, and the tea is solid above the pearls.
- **Unity:**
  - **Spots:** each spot stands at its floor's height (0.18–0.22 m; every spot was at 0.2).
  - **Cones and tape:** the tape objects are removed and `TownTool` no longer adds them.
  - **NavMesh:** rebaked with a height mesh. It had stood about 12 cm above the paving, so the player floated.
  - **`DIO_Clear`:** casts no shadows.
  - **Border fog:**
    - Its numbers moved to `TownConfig` → Border fog, read every frame by `TownBorderFog` → Config.
    - It now starts closer: Half Length 19 m (was 26), Near Edge 13.5 m (was 16), Fade 7 m (was 10).
    - It is tunable in the new Recreo → Sandbox → **Town** tab.

**Found and fixed on the way:**
- The menu town's awnings hung loose once the pillars moved.
- Two arcade floors shared one mesh.
- This log's template comment had swallowed Iterations 50–52 (they did not show when the file is rendered).

**Tests.** Edit Mode 375/375. Seen in Edit Mode, in the Scene view:
- the paper bin's still picture;
- the House and Campus piles;
- the bubble tea;
- the kerb, the shared pillar, the tree bed.

Seen in Blender: the four bins with grime, the full bins with the lid at 30°, the labels, the chairs.

⚠️ Not seen: anything in Play (the bins' lids opening, full and dirty bins in a level, walking in the town with the new
NavMesh), a phone.

#### Iteration 54: the menu town's natural disorder (2026-11-28, D79)

**Why.** The developer: "the motorcycle, trashbin, plant in the pot and somethings look way too organized, almost
robotic", then "please do it for me".

**Built** (`BlenderSource/Dioramas/menu_natural_disorder.py`, run once in `Diorama_Menu.blend`):
- 40 objects or groups, each with a small random turn and nudge from a fixed seed (54):
  - **Scooters:** up to 15° and 18 cm, so they no longer stand 1 m apart in 5° steps.
  - **Bins:** up to 6° and 8 cm, so they are no longer in a ruler-straight row.
  - **Pots and their plants:** turned freely, nudged up to 14 cm, sized 90–110 %.
  - **Kopitiam tables:** turned with their cup and glass.
  - **Stools:** pulled out up to 12 cm.
  - **Drop-off boxes, bundles and crate:** turned up to 9°.
  - **Planter shrubs:** turned and sized.
  - **Bicycle and the two parked cars:** small turns and nudges.
- A move is kept only if the object then touches nothing it didn't touch before (overlap test against its neighbours,
  floors excepted); otherwise it is tried at half the size. 36 were moved fully, 4 at half size, none dropped.
- Turns are about each object's own origin on the ground, so everything stays standing. The float report is clean.
- **Afterwards:**
  - `Diorama_Menu.fbx` exported.
  - `Town/sample_spot_ground.py` run again (the furniture round the spots moved), then the litter piles rebuilt and
    exported (`Props_Town.fbx`).
  - In Unity: Place walk models (the walking area rebaked round the moved things).

**Tests.** Edit Mode 375/375. Seen in Blender (the kopitiam front, the scooters, the pots, the bins). ⚠️ Not seen in
Play.

#### Iteration 55: the bus-stop sign, no spot rings, an image slot for the bus-stop poster (2026-11-28, D79)

**Why.** The developer, with screenshots: "The bus stop sign is clipping with the pole and the bus stop roof. Remove the
green circle thing around the litter, it look ugly. Add an option in sandbox tuning for adding an image to this poster
placeholder at bus stop."

**Built:**
- **Bus-stop sign** (`build_town_walk.py` → `bus_stop()`): moved out to x1 + 0.6 (its board had cut the shelter roof's
  edge), and the board now sits on top of its pole (the pole ran up through its face).
- **Spot rings:** removed from all four spots. `TownTool` no longer makes them (Add finding aids, Place walk models), and
  `TownSpotView` → Ring is empty. A locked spot now shows only its card; an open one its "!".
- **Bus-stop poster:**
  - The painted placeholder (bins and lines) is gone. The poster's picture is its own quad in `Town_Walk.fbx`
    (`Poster_BusStop`, 1.14 × 1.44 m) on its own material, `Art/Materials/Town/TOWN_BusPoster.mat` (the Diorama shader,
    so it takes the town's light and haze).
  - New `TownPosterView` (on the quad, `[ExecuteAlways]`) puts `TownConfig` → Bus stop poster on it, cropped to fill
    (the kitchen frame's rule), with Poster Zoom and Poster Offset. With no picture set it shows the placeholder
    `Art/Models/Town/PH_BusStopPoster.png`.
  - Recreo → Sandbox → Town has a drop box for it: an image from the Project window, or a file from a Windows folder,
    which is copied into `Art/Dioramas/Photos`.

**Tests.** Edit Mode 375/375. Seen in Edit Mode (Scene view): the sign clear of the roof, the poster with the
placeholder, no rings.

**Fixed the same evening:** the swept leaves had gone from Community Yard's pile (the developer: "What happened to the leave
asset here?"). Iteration 53's settling treated the loose leaves as one piece; it touched a bag, could not be pushed
clear and was left out, so only the bare brown mound showed. `build_town_props._settle` now moves the mound and its
leaves together, out from the bags, onto the floor, and never leaves them out. The piles are rebuilt. ⚠️ Not seen in Play, and no picture dropped in yet.

#### Iteration 56: everyday clutter, rubbish that tidies, kopitiam steam, the Recycling Corner at the hedge kerb (2026-11-30, D80)

**Why.** The developer had asked for the town to feel "more alive" and, of four options, chose only everyday clutter
("Make sure to use all those blender skills installed to make the asset polished"); asked whether the clutter gets
cleaner as each level is finished: "Rubbish bits tidy"; the kopitiam's steam "should use unity particle system". During
the work: "Put the landmark cage near the ref edge kerb" (the spot with it), then "Please turn the cage backward, player
would be partially hidden when walking infront of it".

**Built.**
- **Lived-in clutter** (`BlenderSource/Dioramas/menu_clutter.py`, collection `Clutter`, part of `Diorama_Menu.fbx`):
  the kopitiam's A-frame chalkboard menu by the kerb, four plastic chairs stacked by its pillar, two bottle crates (the
  top one of empties), its LPG cylinder with the hose into the stall; a tap on Shop 3's pillar with a garden hose coiled
  on the arcade floor and a pail; a penyapu lidi leaning on Shop 5's pillar with a dustpan; a helmet on a scooter's seat.
  The Home landmark already has slippers and a shoe rack, so no slippers were added.
- **Rubbish that tidies** (`Tidy_*`, same script, exported apart to `Art/Models/Town/Town_Tidy.fbx`, one object per
  spot): flyers, a can and a bottle at the bus stop; a newspaper bundle, a flattened box and a bottle at the house; cans,
  a bottle and a flattened box at the community yard; two flattened boxes, a newspaper bundle and two glass bottles by
  the cage. `TownTool` → Place walk models puts each set under its spot's `Mess`, so it disappears with the litter pile.
- **Steam:** `TownTool` → *Add kopitiam steam* saves `Dioramas/Diorama_Menu/KopitiamSteam/Cup0, Cup1` (a particle system
  each, at most 14 soft puffs, `Art/Materials/Town/TOWN_Steam.mat`: URP Particles/Unlit with Unity's built-in soft
  particle texture).
- **Recycling Corner at the hedge kerb:** the cage (`build_town_walk.recycling_cage`) at x -1.3 to 1.45, y -12.8 to
  -10.95 (Blender), turned round so its bars and sign face the street; its boxes moved and turned with it
  (`move_recycling_corner.py`); the Challenge spot at Unity rig-local (-3.9, 0.18, 9.9), beside the cage on the side away
  from the camera (`TownTool` → Spots, `sample_spot_ground.py` → SPOTS); only the Challenge pile re-sampled and rebuilt.
- Each piece built at the origin, weathered in its vertex colours (`Town/weathering.py`), turned and nudged from a fixed
  seed, dropped onto the real floor and clash-checked against the town, the piles, signs and landmarks.

**Tests.** Edit Mode 375/375. Blender: no clashes, nothing floating, every piece looked at close up; asset-qa clean
except UV findings (accepted: the Diorama shader colours from vertex colours, nothing is textured or baked) and a few
hidden coplanar faces (accepted: inside the A-frame's stiles, a nested chair leg and the broom's tie, too small to see
from the walking camera). Triangles: about 23k in all (the menu town was about 440k). Unity: all four stand points on
the rebaked walking area; the tidy sets under each Mess where they were built; the cage, pile and sign seen in the Scene
view from the walking camera's side. ⚠️ Not seen in Play (the steam moving, a spot cleaning up with its rubbish).

#### Iteration 57: the hedge rebuilt (Ixora in planters), the bollards clear of it (2026-11-30)

**Why.** The developer, with two screenshots of the hedge by the Recycling Corner: "Bush look ugly and less detailed, the
pillar thing also overlap with it. Fix it and use blender skills for proper asset". The first hedge (Iteration 51) was a
bevelled box on a brown slab with red icosphere blobs 22–32 cm across (they read as red rocks) and darker blobs on top
(green rocks); the bollards stood half on the slab. In the same message the developer also asked for a more detailed
bicycle from Sketchfab or Poly Haven (below: waiting).

**Built** (`BlenderSource/Town/build_town_walk.py` → *hedge v2*: `build_hedge()`, `rebuild_hedge()`, `clear_grass()`;
the blender-core, blender-workflow-recipes, blender-stylized-npr and blender-asset-qa skills):
- **Concrete planters** (`Edge_Planter*`): a 7 cm rim (one piece, the bed cut out with a boolean) 26 cm high, weathered in
  its vertex colours with a new `concrete` profile in `Town/weathering.py` (soil splash at the foot, rain streaks, pale
  worn arrises), and a lumpy soil grid with bits of mulch (`Edge_Planter*Soil`).
- **A clipped Ixora hedge** (`Edge_Hedge*`): a rounded box, voxel-remeshed (5 cm), pushed out into leaf clumps about 19 cm
  across (3D Voronoi cells with a crease between them, a slow wave so it isn't clipped quite straight), a little narrower
  at the top and thinning near the soil; coloured per clump (five greens, darker creases, lighter tops, a little
  yellow-green new growth, darker near the foot) and decimated to 480 triangles a metre.
- **Ixora flowers** (`Edge_Ixora*`, 228 heads): each head a flattish dome covered by twelve four-petal florets (red to
  orange-red, a small yellow eye), 12–16 cm across, in clusters of one to four on the top and upper sides, each on a
  rosette of three leaves that root into the hedge and arch over it; a few fallen florets on the soil.
- **Bollards** (`Edge_Bollard0–25`): turned with a domed top and the black band painted in, weathered, on the verge at
  y -13.40 (Blender), 6 cm behind the kerb and 15 cm in front of the planters (they had stood in the slab).
- The pieces keep the first hedge's places and lengths (`HEDGE_SEGS`), so the grass clumps in its gaps still fit;
  `clear_grass()` moved the eight clumps that touched a planter, hedge or bollard by about 20 cm.
- `export_walk()` now writes the 92 m edge in four chunks along the street (`Walk_Edge0–3`, `Walk_EdgeLeaves0–3`), so
  Unity draws only the chunks in view. Placed with Recreo → Tools → Town → Place walk models (walking area rebaked).
- The file before (the first hedge): `Archive/2026-11-30_hedge_v1/Town_Walk_before_hedge_v2.blend`.

**Tests.** asset-qa (`qa_check.py`, game profile) on each of the 11 hedge sets and on the bollards with the verge: no
z-fighting, nothing floating, no non-manifold or inverted parts. Accepted: no UV maps (the Diorama shader reads vertex
colours; nothing in the town is textured), n-gons on the planter rims' flat faces (the FBX is exported triangulated),
open edges where the hedge stands in the soil, at the soil grid's edges inside the rim and on the single-sided florets
and leaves. Fixed on the way: florets 4 mm above their dome and leaves up to 3 cm above the hedge (floating), leaf tips
lying in a clump's plane (z-fighting). `dio.clash_report`: nothing passes through anything apart from each bollard's
3 cm footing in the verge. Triangles: the edge from 8.8k to about 90k (about 23k solid, 67k foliage), in four chunks.
Edit Mode 375/375. Seen close up in Blender and in Unity's Scene view (the toon look). ⚠️ Not seen in Play.

**Waiting.** The bicycle: Poly Haven has none; on Sketchfab "Old red bicycle" by patrakeevasveta (CC BY, about 18k faces,
a red roadster with mudguards, chain guard and rear rack) fits the town, but the Blender MCP refused the import because
its Blender add-on is older than the server (protocol 16 of 17); the update (`uvx mcp-for-blender install-addon`, then
restart Blender) is for the developer to run. Done the same evening: Iteration 58.

#### Iteration 58: the menu town's bicycle from Sketchfab (2026-11-30)

**Why.** The developer, with a screenshot of the menu town's bicycle (`Det_Bicycle`, built from tubes by
`dio_kit.bicycle`): "fix the bicycle, it doesn't look detailed and there's some part disconnected, you can import from
sketchfab or polyhaven, blender is connected to the website"; then, after updating the Blender add-on: "Updated, import
it".

**Built** (`BlenderSource/Dioramas/bicycle_roadster.py` → `Bicycle_Roadster.blend`, then into `Diorama_Menu.blend`;
the blender-core, blender-workflow-recipes (cleaning downloaded assets) and blender-asset-qa skills):
- **The model:** "Old red bicycle" by patrakeevasveta (Sketchfab, CC BY 4.0; credit in
  `Assets/ThirdParty/old-red-bicycle/SOURCE.md`), a red roadster with mudguards, chain guard, rear rack and a sprung
  saddle, imported at 1.8 m long.
- **Colours:** the 4K base colour texture averaged per face (five samples weighted by alpha) into the `Col` vertex
  colours, since the Diorama shader reads no textures; the deep oxblood red (sRGB about #590a08, nearly black under the
  toon shading) lifted to the town's red (#b8352c on average, each face keeping its own brightness); saddle and grips a
  little lighter. (A first, per-channel lift turned brown faces green; replaced by the brightness-only one.)
- **Spokes:** the model's spokes were painted on two see-through discs, which vertex colours can't show (the wheels came
  out as grey discs); the discs were removed and 72 spokes modelled (36 a wheel, crossing, from the hub flanges into the
  rim). First as round tubes: in Unity the shader's ink outline (back faces pushed a fixed number of pixels) turned them
  into black bars; now flat ribbons facing the side every camera sees, which have no back face to ink.
- **Clean-up:** the UV-seam duplicates welded (4,235 vertices) and every face's winding made consistent (some pieces were
  flipped, which Unity, culling back faces, would have shown as holes); custom normals cleared, smooth by 45 degrees;
  the rear mudguard, which touched nothing (4 mm clear of its stays), moved onto them; 323 coplanar triangle pairs
  (washers, caps, the crank spider on the chainring, a headset part) separated by lifting the smaller part 1.2-6 mm or
  the smaller face 1.3 mm.
- **Stance:** pitched 0.71 degrees so both tyres touch the ground (the model rested on its rear tyre); a kickstand added
  (clamp on the left chainstay, leg, foot pad) and the bicycle leaned 4 degrees onto it, like the old one; placed where
  the old bicycle stood (6.82, -2.97, heading 2.7 degrees), on `Pavement_Near` under both tyres and the foot, keeping the
  name `Det_Bicycle` (other scripts use it). Unity: Diorama_Menu.fbx reimported, Place walk models (walking area rebaked).

**Tests.** asset-qa (game profile): no z-fighting, nothing floating, no inconsistent winding, no non-manifold or inverted
parts, on the ground. Accepted: zero-area UVs on the 72 spoke ribbons and the stand (the town draws no textures),
41% UV overlap (the texture is no longer used), 4 n-gons (the FBX is exported triangulated) and 54 hidden back-to-back
face pairs inside the model's parts (a few dozen triangles). `dio.clash_report` and `float_report`: clear. Triangles:
18,124 (the old bicycle 6,976); the menu town 454,193 (about 1% over the ~450k noted in Iteration 37). Edit Mode 375/375.
Seen in Blender and in Unity's Scene view (toon shading). ⚠️ Not seen in Play. The same bicycle could also replace the
campus rack's three and the gotong-royong porch's (still `dio_kit.bicycle`): not done, ask.

**Tool notes.** The Blender MCP's Sketchfab import can time out and still land a minute later (Blender stops
responding while it downloads): check the scene before retrying. The importer deletes its download afterwards.

#### Iteration 59: the tutorial level, its practice room and the door to the town (2026-12-01, D81)

**Why.** The developer: "Let's make a tutorial level including simple environment for tutorial. No need for diorama.
After that update the relevant markdown file", then during the work: "Add a door that lead to town after tutorial",
"Make sure asset is detailed even if this is a pixel-looking game" and "you're allowed to import asset from sketchfab or
polyhaven". Asked three questions, the developer chose: the tutorial runs the **first time Journey is pressed, then the
town** (replay from How to Play); a **simple 3D room**; **all lessons as agreed** on 14 Nov (`NextUpdate.md` V4). The
classroom diorama (V3) is dropped for the tutorial.

**Built.**
- **Lessons as data** (`Data/Tutorial/Lessons/Lesson_01…12`, `TutorialConfig`): drag into a bin (Paper arrives);
  point or tap to read a name (Plastic & Metal); a wrong bin on purpose (Glass), then the guide; the timer outline and
  the rescue tap (the game slows to 0.35 while the item flies); sorting the rescued item; points (a Next button); the
  skill check token (General Waste arrives); Freeze (a ready charge); a mystery item; a full bin to hold and empty; the
  door. A new mechanic is a new `TutorialMechanic` value and lesson asset (ContentTests fails without one).
- **Code** (`Scripts/Features/Tutorial/`): `TutorialController` runs the lessons on the real play field (items, bins,
  Freeze, skill check, full bins, pause); `TutorialLessonSequence` + `TutorialStep` (goals, retries, pass after the
  tries); `TutorialScoring` (level points, never saved; the guide on the first mistake); `TutorialProgressStore`
  (seen / finished, cleared by Reset progress); `TutorialOverlayView` (bubble, Skip, Next, hand, door button);
  `PracticeRoomView` (the door swing, the doorway on screen); `TutorialEvents` (`TutorialCompleted`,
  `TutorialLessonStarted`). `BinRowMotion` (bins arriving, PrimeTween). Changed: `GameplayInstaller` (levels or
  tutorial), `JourneyRoute` (`EnterTutorial`), `MainMenuController` (first Journey), How to Play (button),
  `ItemField.WaitsForMore`, `FreezeCharge.Grant` / `FreezeController.Grant`, `BinFillController.FillUp`,
  `ItemFieldPresenter.ViewOf`, `ItemLayerView.KeepClearToo`, `HudView` (timer chip, anchors), `SceneryView`
  (practice room), `DioramaRig.Camera`, `ItemSorted` / `ItemMissed` (`Practice`), `AchievementTracker`,
  `RecyclingGuideTracker`, `SystemsInstaller`, `SettingsInstaller`, `AchievementIds` (11th), `TextKeys`.
- **The practice room** (`BlenderSource/Dioramas/build_practice_room.py` → `Diorama_Practice.blend` →
  `Art/Models/Dioramas/Diorama_Practice.fbx`, 125k triangles): a community recycling centre's briefing room seen from
  the back: plank floor, sage tongue-and-groove panelling, a window with herbs and a blind, a whiteboard with the four
  bins drawn in marker and the recycling arrows, a cork board, a clock, three recycling posters, tube lights, two
  potted palms, a box of paper, a cardboard bundle, a bottle crate; **from Poly Haven (CC0):** "Painted Wooden Cabinet"
  and "Painted Wooden Shelves" by Kirill Sannikov, cut into a finer grid and their textures baked into vertex colours
  (the Diorama shader reads no textures), the shelves stocked with jars, bottles and newspapers; **the door**: a green
  four-panel door with a glass panel, lever, lock plate, kick plate and hinges (`Hinge_Door`, its origin on the hinge),
  a frame (`Mark_Doorway`), a green sign with an arrow and a row of shophouses, a doormat; outside: pavement, kerb, road,
  shophouses, trees and sky, seen when the door opens. `dio_kit.export` keeps `Hinge_` and `Mark_` objects apart.
- **Unity** (Recreo → Tools → Tutorial → Build tutorial, and → Add tutorial button): the practice room's rig
  (`Dioramas/Diorama_Practice`, drawn like the level backgrounds), `GameplayCanvas/Tutorial` (saved switched off),
  `BinRowMotion` on `PlayArea/Bins`, the strings, the achievement, the lesson assets; How to Play's `TutorialButton`.
- **Package:** PrimeTween 1.5.3 (Kyrylo Kuzyk; free for games, installed from npm as its licence asks), after the
  developer's go-ahead ("Yeah I'll allow it. Next time just ask if you want to install anything").

**Tests.** 393/393 Edit Mode (+15 `TutorialTests`, +3 content checks; the Gameplay rig count 3 → 4). Blender:
asset-qa passes for the door and frame, whiteboard, posters, cabinet and shelves (z-fighting fixed in the frame
corners, whiteboard frame, kick plate, lever and poster arrows); `clash_report` and `float_report` clear except contacts
(things resting or fixed). In Play from code: lessons 1–5 by real drags (score 10 → 20 → 25 with the second-try +5,
the guide banner and green glow, the bins sliding in); a jump to lesson 12: the door swings into the room, the "To
Town" sign and the hand show; a click on the door opens the walkable town and unlocks `tutorial_done` (practice sorts
unlocked nothing); How to Play → the tutorial → Skip → back to How to Play. No console errors. The developer's saved
progress was restored after the test. ⚠️ Not played: lessons 6–11 (rescue, Freeze, token, mystery, full bin) in one
run, the slow motion, a phone, Malay.

**Next.** The developer plays the tutorial; then the beta week plan (`NextUpdate.md` 0.3).

#### Iteration 60: the tutorial's cursor and the cardboard Freeze button, designed in Figma (2026-12-01)

**Why.** The developer, with two screenshots from their own play of the tutorial: "the hand look broken, replace it
with cursor instead that fit the art style. Use figma if possible", then of the Freeze button: "This also need to be
improved, it look ugly and doesn't fit the game art style". (The Freeze button had been left round on purpose when the
cardboard kit went on in D72, so it was the one button without the kit's look.)

**Built.**
- **Figma** (file "Recreo - UI mockup v1.8 (Copy)", page "v1.9 UI directions", frame "Tutorial cursor & Freeze (D81, 1
  Dec 2026)" beside direction V): the kit's values read from V's own Pause button (kraft `#DFC497`, a 3 px edge and a
  solid 5 px bottom edge in `#4E3A26`, a dashed cut line 7 px in, ink `#2A1D11` icons at 2.6 px); a **cursor** (an
  arrow started with Figma's vector generator, then refined: kraft fill, ink outline, the dark offset edge) as the
  component `Tutorial/Cursor`, a dashed **tap ring** `Tutorial/TapRing`, and a **Freeze** component set `HUD/Freeze`
  in three states (charging: icy liquid rising inside the cut line, faint snowflake; ready: full, glowing; running:
  draining, the seconds in Archivo ExtraBold), with V's Pause button beside it for comparison. Five export frames,
  exported at 2× (PNG, transparent) to `Art/UI/`: `Px_Cursor`, `Px_TapRing`, `Px_FreezeTank`, `Px_IconSnowflakeLine`,
  `Px_FreezeGlow`.
- **The tutorial's pointer:** `TutorialOverlayView` → `pointer` (was `hand`, kept by `FormerlySerializedAs`) shows
  `Px_Cursor` at 96 px with its tip (−27, 37.5) on the target; it taps (backs off down-right and comes in) instead of
  bobbing, and a new `tapRing` pulses at the tip on each tap and at the start and end of a demonstrated drag (still and
  faint with Reduce animations). `TutorialTool` builds `Tutorial/Cursor` and `Tutorial/TapRing`; `PH_TutorialHand` is
  archived (`Archive/2026-12-01_tutorial_hand/`).
- **The Freeze button** (Recreo → Tools → UI kit → **Cardboard Freeze buttons (Gameplay, Challenge)**,
  `CardboardKitTool.CardboardFreezeButtons`): the Pause button's kraft card (`Px_Card`, Tiled, the same 110 px), the
  liquid clipped to the cut line (`Px_FreezeTank`, inset 6.9 px, same `M_LiquidFill`), the thin ink snowflake
  (`Px_IconSnowflakeLine`; charging ink at 55 %, ready full ink), the countdown in ink, a rounded-square ready glow
  (`Px_FreezeGlow`); `PlayFieldConfig` → liquid `#78B4E6`, surface `#DDF1FF`, ready glow `#7CC8FF`. Saved in both
  scenes. Replaces `UiKitTool`'s "Round Freeze buttons" (D68).

**Tests.** 393/393 Edit Mode. Seen in Play (from code): the cursor demonstrating the first drag; lesson 9 with the
Freeze button ready (kraft card full of icy liquid, glowing, ink snowflake) next to the Pause button, the cursor tapping
it with its ring. ⚠️ Not seen: the charging and running states in play, Challenge's HUD, a phone.

#### Iteration 61: the version renumbered to 0.7 for the beta; the version label restyled (2026-12-02, D87)

**Why.** The developer: "since this is still beta, I would like to re-evaluate the project version, what version is my game currently? 1.9 right? Can we change the first number to 0 since it's beta?", then "We'll turn it to v0.7", with the mapping for the older versions ("0.1 (1.0, 1.1), 0.2 (1.2, 1.3), 0.3 (1.4, 1.5), 0.4 (1.6), 0.5 (1.7), 0.6 (1.8)"), then "Add a version number on bottom left of main menu interface. Use a proper font to make it look nice." and "Remove the box interface for the version number, just text would be fine." The game was at 1.8; "v1.9" was only the name of the Figma UI page and the cardboard look (D72), never a game version.

**Built.**
- Player Settings → Version **0.7** (was 1.8) and Android Bundle Version Code **10** (was 9; Android installs an update only if its code is higher, so 0.7 installs over 1.8). The saved label text in `MainMenu` is `v0.7` (`ContentTests` checks it).
- The old numbers renumbered in the version table above (v0.1 = v1.0–v1.1, v0.2 = v1.2–v1.3, v0.3 = v1.4–v1.5, v0.4 = v1.6, v0.5 = v1.7, v0.6 = v1.8, v0.7 = the beta); commit messages, the tag `v1.8-beta-fallback` and older entries keep the old names.
- `MainMenuCanvas/VersionLabel` (the label was already there: small Archivo Medium in ink at 80 %, lost over the town): Saira Stencil One 34, letter spacing 4, cream `#F6EBD6` with an ink outline from a saved material preset (`Art/Materials/Fonts/SairaStencilOne SDF Version Outline.mat`: outline 0.24, face dilate 0.12), at (28, 24) from the bottom-left corner. Built by a new Editor tool, Recreo → Tools → UI kit → **Version label (MainMenu, open scene)** (`CardboardKitTool.VersionLabel`). A kraft chip behind the text (`Px_Card`, like the HUD chips) was tried first and removed at the developer's word; the tool deletes an old `VersionChip` when run again.

**Tests.** 393/393 Edit Mode. Read back: `ProjectSettings.asset` `bundleVersion: 0.7`, `AndroidBundleVersionCode: 10`; the scene's `m_text: v0.7`. Seen in the Game view in Edit Mode (cream stencil "v0.7" readable over the pavement and the leaf litter). ⚠️ Not seen in Play or on a phone.

**Changed:** `ProjectSettings/ProjectSettings.asset`; `Assets/_Project/Scenes/MainMenu.unity` (VersionLabel only); `Assets/_Project/Editor/CardboardKitTool.cs` (`VersionLabel`, `OutlinePreset`); new `Assets/_Project/Art/Materials/Fonts/SairaStencilOne SDF Version Outline.mat`.

#### Iteration 62: the credits behind an "i" button (2026-12-02, D82)

**Why.** Feature 1 of the developer's list for the beta week (`NextUpdate.md` 0.00000). The beta on 4 Dec is the first
build given to other people, and two models are under CC BY 4.0, whose licence *requires* a credit with the title, the
author, a link, the licence and whether it was changed: "Free Low Poly Forest" by purepoly (the town's trees and grass)
and "Old red bicycle" by patrakeevasveta (the town's bicycle). The fonts (OFL) and the MIT code expect one too, and
crediting the CC0 assets is good practice. The developer asked whether credits are necessary (yes, for those reasons),
chose an info button in the main menu's icon row opening a pop-up card rather than a menu screen of its own, and asked
for **placeholders** for the names ("Placeholders for now"); they did not pick an AI-assistance line.

**Built.**
- `MainMenuCanvas/IconButtons/InfoButton`: a fifth kraft icon button, first in the row (left of the Recycling Guide),
  a copy of the Settings button with the icon `Px_IconInfo` and the tooltip "Kredit" / "Credits". The row is now
  700 × 130 with the five buttons 140 apart (x −625, −485, −345, −205, −65 from the right edge).
- `MainMenuCanvas/CreditsPanel`: a copy of the mode choice pop-up (`ModePanel`, with `PopupPanel`'s fade and springy
  scale), saved **inactive**: the card 1240 × 740 at y −40, the title plate "KREDIT" / "CREDITS", the close button (X),
  and a scrolling list (`ScrollRect`, a masked viewport, a self-sizing content of 14 texts, a slim scrollbar on the
  right in the kit's tan colours): an intro line, six sections (Made by, 3D models, Fonts, Sound and music, Code and
  packages, Tools) and a thank-you line. The list returns to the top each time the card opens.
- The text: 16 new keys (`menu.credits`, `credits.*`) in both string tables (names and titles untranslated; Malay
  drafts for the developer). The developer, supervisor and programme are placeholders in square brackets.
- `MainMenuView`: slots `creditsButton`, `creditsPanel`, `creditsCloseButton`, `creditsScroll`; events
  `CreditsClicked`, `CreditsCloseClicked`; `ShowCredits(bool)`. `MainMenuController` opens and closes it. No EventBus
  message (nothing outside the main menu needs to know).
- `Editor/CreditsTool.cs`: Recreo → Tools → Credits → **Build credits (MainMenu, open scene)**, safe to run again
  (it rebuilds the button and the panel from the Settings button and `ModePanel`, writes the strings, wires the slots
  and saves the scene). Run it again after changing the credits text in `CreditsTool.Strings()`.
- `Art/UI/Px_IconInfo.png`: the "i" icon, exported from the Figma frame `Export/Px_IconInfo` (node `2028:5153`, 96 px,
  white; drawn on the same 24-unit grid as `Px_IconHelp`), imported with the gear icon's settings.
- After the first look in Play the card was 1240 × 840 and covered the icon row, and the ink scrollbar handle was too
  heavy: the card was made 1240 × 740 at y −40 and the handle tan.

**Tests.** 394/394 Edit Mode (one new: `ContentTests.MainMenu_HasTheCredits_WithTheRequiredCcByCredits`, which checks
the button, the panel saved inactive, the four slots wired, and that both languages carry the two CC BY credits in
full: title, author, link, licence, licence link, "modified"). Play Mode, English, by simulated clicks on the real UI:
the "i" opens the card, the list scrolls to the thank-you line, X closes it; no console errors ✅. ⚠️ Not seen: the
Malay text in Play, a real mouse wheel or finger drag, a 19.5:9 phone, Reduce animations. Known: the RECREO plate's top
edge shows above the card behind the dim layer, as it does with the mode choice; accepted.

**Changed:** `Assets/_Project/Scenes/MainMenu.unity` (`IconButtons` and its four buttons moved, new `InfoButton` and
`CreditsPanel`, `MainMenuView` slots); `Assets/_Project/Scripts/Features/MainMenu/MainMenuView.cs`;
`Assets/_Project/Scripts/Features/MainMenu/MainMenuController.cs`; `Assets/_Project/Data/Localization/StringTable_ms.asset`
and `StringTable_en.asset` (16 keys); `Assets/_Project/Tests/EditMode/ContentTests.cs`; new
`Assets/_Project/Editor/CreditsTool.cs` and `Assets/_Project/Art/UI/Px_IconInfo.png`.

#### Iteration 63: the main menu logo, and a bookmark line on the book icon (2026-12-02, D83)

**Why.** Feature 2 of the developer's list for the beta week (`NextUpdate.md` 0.00000). The developer chose, from the
Figma mockups, direction U's marker look for the RECREO plate with direction V's "this side up" arrows, for the main
menu logo only (every other title keeps V's stencil plate), approved downloading the Permanent Marker font, and asked
for the font to be added to the credits. While it was being built they asked for the arrows to sit at the top-right
tape ("Make the upward arrow to the top right tape for the title screen, almost touching"), and for a "book line" on
the Recycling Guide icon, drawn in red on a screenshot ("instead make it black"), then "can push it more to the right?"
and "Make it almost in line with the book cover".

**Built.**
- `MenuScreens/Screen_MainMenu/MainMenuCanvas/TitlePlate`, restyled in place (so the idle motion's reference and its
  place are kept): the word "Recreo" in Permanent Marker, 156 pt, ink #2C1E12, on the Tiled kraft board; the layout
  padding worked out from the word's measured size so the plate is Figma's 866 × 252; tilted −1.5° (clockwise); a soft
  drop shadow (`UiSoftShadow` with `M_UiShadowed`); no soft shadow on the word. Three new children, ignored by the
  layout group: `TapeLeft` and `TapeRight` (cream #F3E3B5 at 88 %, 150 × 44, −8° and 7°, on the top corners) and
  `Arrows` (`Px_TitleArrows`, 70 × 60). The whole logo is shown at **80 %**: at full size its right tape covered the
  "i" button of the icon row (Iteration 62).
- The arrows: first at Figma's place (y −76 from the plate's top-right corner), then moved up to −48 at the
  developer's word, so their tips almost touch the slanted tape.
- `Assets/ThirdParty/PermanentMarker/`: `PermanentMarker-Regular.ttf` (from github.com/google/fonts,
  `apache/permanentmarker/`), `LICENSE.txt` (Apache License 2.0), `SOURCE.md` (Font Diner, the credit line). Its
  TextMeshPro asset `Art/Fonts/PermanentMarker SDF.asset` is made with the kit's settings (`UiKitTool.MakeFont`).
- `Art/UI/Px_TitleArrows.png`: the arrows, downloaded from the Figma export frame `Export/Px_TitleArrows` (node
  `2028:5214`, 210 × 180, ink at 75 %).
- `Editor/MenuLogoTool.cs`: Recreo → Tools → UI kit → **Main menu logo (MainMenu, open scene)**, safe to run again.
- The credits: `credits.fonts.body` now also names "Permanent Marker by Font Diner, Apache License 2.0 (the game's
  logo)" (Malay draft: "… (logo permainan)"); *Build credits* run again (the string tables and `CreditsPanel`).
- `Art/UI/Px_IconBook.png`: a short line down the pages at the book's bottom right (x 19.5 of the 24-unit grid, y 18 to
  23), half a unit inside the cover's right side; tried at x 17 first, moved right twice at the developer's word. The
  original is archived in `Archive/2026-12-02_book_icon/`. Pillow is not installed (installing needs the developer's
  OK), so the PNG was redrawn from the original with .NET's System.Drawing in PowerShell (drawn 4× and scaled down, the
  kit's stroke and round caps); `ArtSource/UI/make_cardboard_ui.py` (`i_book`) has the same line so a later run of the
  script makes the same icon.

**Tests.** 395/395 Edit Mode (one new: `ContentTests.MainMenu_Logo_IsTheMarkerPlate_AndItsFontIsCredited`: the font
asset and its licence, the scene on the font, `TapeLeft`, `TapeRight`, `Arrows` and the arrows sprite, and both
languages crediting Permanent Marker, Font Diner and the Apache License 2.0). Edit Mode screenshots: the plate, the
tapes, the arrows ✅. Play Mode, English, 16:9: the logo floats with the menu, tilted and at 80 %, the right tape clear
of the "i", no console errors ✅; the book icon's line ✅. ⚠️ Not seen: a 4:3 window, a 19.5:9 phone, Reduce animations,
the credits' new font line on screen. Known: after the icon PNG was reimported, the Edit Mode Game view drew the book
button empty until Play (an Editor redraw; the file and Play are fine).

**Changed:** `Assets/_Project/Scenes/MainMenu.unity` (`TitlePlate`, `Title`; new `Arrows`, `TapeLeft`, `TapeRight`;
`CreditsPanel` rebuilt); `Assets/_Project/Editor/CreditsTool.cs` (the fonts line);
`Assets/_Project/Data/Localization/StringTable_ms.asset` and `StringTable_en.asset` (`credits.fonts.body`);
`Assets/_Project/Tests/EditMode/ContentTests.cs`; `Assets/_Project/Art/UI/Px_IconBook.png`;
`ArtSource/UI/make_cardboard_ui.py`. New: `Assets/_Project/Editor/MenuLogoTool.cs`,
`Assets/ThirdParty/PermanentMarker/` (TTF, licence, SOURCE.md), `Assets/_Project/Art/Fonts/PermanentMarker SDF.asset`,
`Assets/_Project/Art/UI/Px_TitleArrows.png`, `Archive/2026-12-02_book_icon/Px_IconBook.png`.

#### Iteration 64: the click ripple in the walkable town, with a tap sound (2026-12-02, D84)

**Why.** Feature 3 of the developer's list for the beta week (`NextUpdate.md` 0.00000). In the walkable town nothing
showed where a tap had landed, so a tap on a far corner seemed to do nothing until the figure turned. The developer
checked the Figma pieces (Click/Ring `2028:5087`, Click/Chevron `2028:5091`, frame `2028:4972`) and the plan, then
answered Claude's four questions: the ripple also appears at a spot's stand point when a spot is tapped ("Yes
appear"); none at all with Reduce animations ("No ripple"); no tutorial lesson or How to Play page for it now ("Ok,
just click/tap to move tutorial": tap-to-move is to be taught in the tutorial's walkable area, D86); and a tap sound
("I want it!"). They approved downloading Kenney's Interface Sounds (CC0) and copying one sound.

**Built.**
- The textures: `Art/Models/Town/TOWN_ClickRing.png` (256 px) and `TOWN_ClickChevron.png` (128 px), downloaded from
  the Figma export frames `Export/Px_ClickRing` (`2028:5206`) and `Export/Px_ClickChevron` (`2028:5210`). First saved
  as `Art/UI/Px_ClickRing.png` and `Px_ClickChevron.png`, where `UiKitTool`'s import rule made them UI sprites without
  mipmaps; moved with `AssetDatabase.MoveAsset` (their GUIDs kept) next to `TOWN_PathDot`, and imported as plain
  textures with mipmaps, clamped and trilinear, so the thin ink edge doesn't shimmer on the slanted ground.
- The materials `Art/Materials/Town/TOWN_ClickRing.mat` and `TOWN_ClickChevron.mat`: URP Unlit, transparent, white
  (`TownTool.UnlitMaterial`, now `internal`, like `TOWN_PathDots`).
- The prefab `Prefabs/Town/Town_TapRipple.prefab` (new folder `Prefabs/Town`): root on the Diorama3D layer with a
  `NavMeshModifier` that ignores the NavMesh build and a `TapRippleView`; children `Ring` and `Chevron_N/E/S/W`, flat
  quads without colliders, shadows, probes or motion vectors, each chevron turned to point at the middle. Saved
  half-way through its animation so it can be seen in the Prefab view.
- The scripts: `TapRippleView` (one ripple: one PrimeTween value tween from 0 to 1 over 0.4 s on unscaled time; the
  ring grows 0.3→1.05 m with an ease-out and fades from 45 %; the chevrons close in 0.85→0.25 m and fade from 60 %;
  tint #5DBB63 and alpha through a `MaterialPropertyBlock`); `TapRipplePool` (four saved ripples; nothing with Reduce
  animations; a free ripple, or the oldest restarted); `TownEvents.TownWalkStarted` (a new EventBus message).
- The hook: `TownPlayerView.WalkTo` raises a new C# event `WalkStarted` with the NavMesh point once `SetDestination`
  succeeds (the "line 55" place named in the plan); `TownController` plays the ripple there and publishes
  `TownWalkStarted`; `TownInstaller` has a new Ripples slot and hides every ripple when the town screen closes.
- The sound: `Audio/SFX/drop_002.ogg` (Kenney, Interface Sounds, CC0, 0.19 s; the pack was downloaded into the
  scratchpad and only this file copied); `AudioConfig` has a new Walkable town group (Town Tap, Town Tap Volume 0.45);
  `AudioService.PlaySfx(clip, volumeScale)`; `GameAudio` plays it on `TownWalkStarted`. Kenney's packs are already in
  the credits (Iteration 62).
- The scene `MainMenu`: `Dioramas/Diorama_Menu/Town/TapRipples` (`TapRipplePool`) with `Ripple_1` … `Ripple_4`
  (prefab copies, saved inactive); `MenuScreens/Screen_Town/TownInstaller` → Ripples.
- `Editor/TapRippleTool.cs`: Recreo → Tools → Town → **Build tap ripples (MainMenu, open scene)**, which does all the
  above (textures, materials, prefab, pool, wiring, sound slot) and saves the scene. Safe to run again.

**Tests.** 396/396 Edit Mode (one new: `ContentTests.Town_HasTheClickRipple_SavedPoolPrefabAndSound`). Play Mode,
English, 16:9: a street tap walked the player and showed the ripple at the destination, green with its dark edge, flat
on the ground, the chevrons pointing inward, hidden behind nearer objects; no console errors ✅ (watched with the
ripples' Seconds at 40 in Play Mode only). ⚠️ Not seen: a spot tap's ripple, the sound heard, Reduce animations, the
real 0.4 s, quick taps, a phone. PlayerPrefs unchanged apart from Unity's session counters.

**Issues found.** (1) The textures as `Art/UI/Px_*` became sprites without mipmaps: moved (above). (2) Funplay's
`execute_code` stopped working mid-session (its execution journal, `journal.json`, could not be read back although
the file is valid JSON; its recovery tool failed); clearing its history was not done. The tool was run from its menu
(`execute_menu_item`) and checked with the structured read tools. A restart of the Unity Editor should fix it.
(3) The content test first failed to compile (the test file has no `using UnityEngine;`; the types are written in full,
and the `NavMeshModifier` is found by type name because the test assembly doesn't reference Unity.AI.Navigation).

**Changed:** `Assets/_Project/Scripts/Features/Town/View/TownPlayerView.cs`, `Controller/TownController.cs`,
`TownInstaller.cs`; `Assets/_Project/Scripts/Core/Services/AudioService.cs`; `Assets/_Project/Scripts/Data/AudioConfig.cs`;
`Assets/_Project/Scripts/Features/Audio/GameAudio.cs`; `Assets/_Project/Editor/TownTool.cs`;
`Assets/_Project/Tests/EditMode/ContentTests.cs`; `Assets/_Project/Data/Config/AudioConfig.asset`;
`Assets/_Project/Scenes/MainMenu.unity`. New: `Assets/_Project/Scripts/Features/Town/View/TapRippleView.cs`,
`View/TapRipplePool.cs`, `TownEvents.cs`; `Assets/_Project/Editor/TapRippleTool.cs`;
`Assets/_Project/Prefabs/Town/Town_TapRipple.prefab`; `Assets/_Project/Art/Materials/Town/TOWN_ClickRing.mat`,
`TOWN_ClickChevron.mat`; `Assets/_Project/Art/Models/Town/TOWN_ClickRing.png`, `TOWN_ClickChevron.png`;
`Assets/_Project/Audio/SFX/drop_002.ogg`.

#### Iteration 65: the kraft cursor set, and taps behind a litter pile (2026-12-02, D85)

**Why.** Feature 4 of the developer's list for the beta week (`NextUpdate.md` 0.00000): the kraft cursor set on
Windows (D85). In the same message the developer reported a bug with a screenshot (red circles on the paving behind the
Recycling Corner and Campus Bus Stop piles): "when I click a place above the trash, it will make the player go toward
infront of the bin". The first two Figma hands were turned down ("the finger look thin and the thumb look abnormal");
the redrawn hands were approved ("Use these"). Claude's other questions were left unanswered, so Claude's
recommendations were used: Press shows while the mouse button is held anywhere (a street click too) but not while an
item is carried; a missed item that can be rescued shows the Hover arrow; no Settings switch (the Windows build always
shows the cursors; CursorConfig → Use In Editor turns them off in the Editor).

**The bug.** Each spot had one invisible trigger box on its root (Iteration 50), 3.6 m wide and 1.9 m tall, round the
pile and the sign. The town camera looks down at about 30°, so a ray aimed at paving just behind a pile entered the top
of that box first; `TownController` took the spot and walked the player to its stand point in front of the pile.

**Built.**
- **Tap areas that hug what can be seen** (`Editor/TownTapAreaTool.cs`, Recreo → Tools → Town → **Fit spot tap areas
  (MainMenu, open scene)**; `TownTool`'s Build town calls it for each spot it builds). The root box is removed; each
  spot gets four triggers on the Diorama3D layer:
  - `TapArea_Pile`: a **convex mesh collider made from the pile's own mesh** (`Mess`), on a child placed exactly where
    `Mess` is. A box round the pile was tried first: its top corners stood above the heap's sloping edges and still
    caught about a metre of paving behind it. Unity's triggers must be convex, so the hull fills the heap's hollows.
  - `TapArea_SignBoard` (a box round the sign's vertices above 1.9 m, padded 6 cm, at least 0.3 m deep) and
    `TapArea_SignPole` (a 0.3 m square from the ground to the board, in the middle of the sign's base plate: the pole's
    mesh has vertices only at its two ends, so a box round "the pole's vertices" came out empty at first).
  - `Marker/TapArea`: a 0.6 × 1.05 × 0.35 m box round the bobbing "!", centred on the glyph, moving with it.
  `TownSpotView` has a new list **More Tap Areas** (board, pole, marker) and `Owns(Collider)`; `TownController` finds
  the spot with `SpotOf(collider)`. The pile's area is switched off once the spot is clean (as before).
- **The cursor art:** five 48 px cursors drawn in Figma beside direction V (file "Recreo - UI mockup v1.8 (Copy)",
  frame "Main menu extras · V"; components Cursor/Default `2028:4990`, Cursor/Hover `2028:5000`, Cursor/Press
  `2028:5010`, Cursor/Grab `2028:5031`, Cursor/Drag `2028:5065`; the two hands redrawn once with fuller fingers and a
  natural thumb), exported from `Export/Cursor_Default` … `Export/Cursor_Drag` (`2028:5158`–`2028:5162`) into
  `Art/UI/Cursors/Cursor_Default.png`, `Cursor_Hover.png`, `Cursor_Press.png`, `Cursor_Grab.png`, `Cursor_Drag.png`
  (a folder of their own: `Art/UI/Px_*` files become sprites). All have a thick cream edge and a soft shadow, like the
  kit's stickers. Default: an ink arrow; Hover: a dark green arrow; Press: a smaller, lighter green arrow; Grab: an
  open dark green hand; Drag: a closed lighter green hand.
- **`CursorConfig`** (`Scripts/Data/CursorConfig.cs`, new; asset `Data/Config/CursorConfig.asset`) with the
  `CursorKind` enum (Default, Hover, Press, Grab, Drag), a picture and a hotspot per kind (the arrows' tip (4, 3), the
  open hand's palm (24, 22), the closed hand's middle (24, 24)) and **Use In Editor** (on).
- **`CursorService`** (`Scripts/Features/Cursors/CursorService.cs`, new, namespace `Recreo.Cursors`) on the root of
  `Resources/Systems.prefab` next to `AudioService`, registered as `ICursorService`. Each LateUpdate it picks a cursor:
  (1) mouse button held: the pressed object's `HeldCursor` (Drag for an item), otherwise Press; (2) pointer over the
  interface: the top object's `ICursorHint`, Hover over an interactable `Selectable`, otherwise Default; (3) otherwise
  the world hover a 3D screen reported (Hover over a town spot), otherwise Default. `Cursor.SetCursor` runs only when
  the choice changes; `OnDisable` puts the system arrow back. Windows and the Editor only (`#if UNITY_STANDALONE_WIN ||
  UNITY_EDITOR`); on Android it is registered and does nothing.
- **`ICursorHint`** on `DraggableItemView`: Grab over an item that can be picked up, Hover over a missed item that can
  be rescued, Drag while one is held or carried. A rescuable item now catches the pointer (`blocksRaycasts` on in
  `VanishInto`) so the service can see it (its tap already worked through its own handler).
- **The town's hover:** `TownController.UpdateHover` casts the same ray as a tap each frame (only while the service is
  active) and reports Hover over a spot's tap area; `TownInstaller` passes the service in; `Dispose` clears it.
- `Editor/CursorTool.cs`: Recreo → Tools → UI kit → **Cursor set (Systems prefab)** imports the five pictures as
  Texture Type Cursor (readable, no mipmaps, uncompressed, point filter, clamped), fills `CursorConfig` and adds and
  wires `CursorService` on the Systems prefab. Safe to run again.

**Tests.** 398/398 Edit Mode (two new: `ContentTests.Town_SpotTapAreas_HugThePileSignAndMarker`, which reads the saved
MainMenu scene and checks `TownSpotView.Owns`, and `ContentTests.Cursors_AreImportedConfiguredAndInTheSystemsPrefab`).
Edit Mode ray checks from the town camera: every ray aimed at paving 0.3 m or more behind a heap's outline reaches the
tap floor. Play Mode (English, 16:9, input queued through the Input System): a click on the paving behind the Campus
pile walked the player there, 0.13 m from the aim, not to the front of the pile ✅; the service's choice read back:
Hover over the Play button, Default over empty menu, Press while held, Default after release ✅; in the town, Hover over
a pile, Default behind it, Hover over the Back button ✅; in Level 1, Grab over an item, Drag on the press and while
dragging, Grab after release ✅. No console errors or warnings. ⚠️ Not seen: the cursors' look on screen (the system
cursor is not in screenshots: size, crispness, high-DPI screens), a rescuable item's Hover (Level 2), the Windows build,
Android. PlayerPrefs restored to the start-of-session backup
(`Archive/PlayerPrefsBackups/editor_prefs_2026-12-02_2120_before_D85.reg`).

**Issues found.** (1) The first pile box still caught taps behind the heap (above): replaced by the convex hull. (2) The
pole box came out empty (the pole's mesh has no vertices along its length): placed from the base plate. (3) A press on
an item gave Press, not Drag: `wasPressedThisFrame` can be missed by a frame, so the service now notes the pressed
object on the first frame it sees the button held. (4) A Python insertion into `ContentTests.cs` turned `\n` escapes
into real line breaks and the file into CRLF; rewritten from a scratch file and put back to LF. (5) Funplay's
`execute_code` works again after the Editor restart (Iteration 64's journal problem is gone).

**Changed:** `Assets/_Project/Scripts/Features/Gameplay/View/DraggableItemView.cs`;
`Assets/_Project/Scripts/Features/Town/Controller/TownController.cs`, `TownInstaller.cs`, `View/TownSpotView.cs`;
`Assets/_Project/Editor/TownTool.cs`; `Assets/_Project/Tests/EditMode/ContentTests.cs`;
`Assets/_Project/Resources/Systems.prefab`; `Assets/_Project/Scenes/MainMenu.unity`. New:
`Assets/_Project/Scripts/Data/CursorConfig.cs`; `Assets/_Project/Scripts/Features/Cursors/CursorService.cs`;
`Assets/_Project/Editor/TownTapAreaTool.cs`, `CursorTool.cs`; `Assets/_Project/Data/Config/CursorConfig.asset`;
`Assets/_Project/Art/UI/Cursors/Cursor_Default.png`, `Cursor_Hover.png`, `Cursor_Press.png`, `Cursor_Grab.png`,
`Cursor_Drag.png`.

#### Iteration 66: the bin labels on the 3D bins, in two looks; the practice room's cabinet (2026-12-02 to 03, D88)

**Why.** The developer sent two screenshots: the Paper bin, whose D67 logo sticker (a white card drawn by the UI over
the bin) poked past the bin's edge, and the practice room's white cabinet, which looked patchy. They asked: "The paper
logo is going over the bin. Can we redesign the bin label and stick it to the bin instead of just overlapping it?
Voxel looking icon for 4 of the bin. Remove the bin text label", and "Yes, fix it too" for the cabinet. The direction
changed several times, the last word winning:
- a voxel set (isometric blocks, icon only) was drawn in Figma and turned down: "Don't make it voxel-like. A logo that
  look good ingame, not too commercial and not minecraft-looking. I have a suggestion, maybe making the outline follow
  the bin colour?";
- then "Let's just add text label too, since trashbin have that, underneath the logo", with **English only** and a
  cream decal picked from two flat looks; that decal was turned down too: "I don't want a corporate looking logo";
- three hand-made trials followed (marker sticker, stencil spray, a third), and the developer chose: "I want marker
  sticker but the paper should match the bin colour slightly. Just add both stencil spray and marker sticker, make it
  so that I can swap it in sandbox setting";
- and on where it goes: "But shouldnt this go to blender so it would stick to the bin?" Yes: the label is printed on
  the 3D bin's own label face, and the UI sticker and name tag are removed.

**Built.**
- **The two label sets in Figma** (file "Recreo - Bin labels v4", https://www.figma.com/design/lERjqaZc2Sv4TrHQfMFYsl,
  section *Bin labels v7 (in the game)*; components `BinLabel v7 Marker/<NAME>` 14:3, 14:25, 14:50, 14:71 and
  `BinLabel v7 Stencil/<NAME>` 14:99, 14:125, 14:159, 14:185; 640 × 880, the label panel's shape), built by
  `BlenderSource/Recreo3DAssets/Scripts/bin_labels_v7.js` with the Figma MCP. Both: a flat icon of what goes in, outlined
  in the bin's deep colour, and the English name under it (a long name breaks after "&" or at its space before it
  shrinks).
  - **Marker Sticker:** the sticker's paper (#FFFDF7) tinted 20 % toward the bin's colour, turned −2.5°, a soft shadow,
    a paper texture, two bits of tape; the icon with wobbly lines and its colours a little off the lines; the name in
    Permanent Marker 92.
  - **Stencil Spray:** the bin's colour with the icon and name sprayed in its deep colour (lines 30 wide), rough edges
    (Figma's texture effect) and a soft overspray at 22 %; the name in Saira Stencil One 118.
  - Exported 1×: Marker over `Assets/_Project/Art/Models/Bins/BinLabel_<NAME>.png` and
    `BlenderSource/Recreo3DAssets/Textures/BinLabel_<NAME>.png` (the bins' FBX find them by name, so the bins show it
    with no new export); Stencil as `BinLabel_<NAME>_Stencil.png` in both folders (new; import settings copied from the
    Marker pictures).
- **`PlayFieldConfig`**: the `BinLabelStyle` enum (Marker Sticker, Stencil Spray) and **Bin Label Style** under the
  header *Bin label (D88)*, default Marker Sticker. The Sandbox's Items & 3D tab draws PlayFieldConfig's Inspector, so
  the switch is there with no Sandbox change. The D67 fields (Bin Logo Sticker, Size, Offset, Bin Name Tags) are gone.
- **`CategoryCatalog.Entry`**: **Bin Label Marker** and **Bin Label Stencil** (Texture2D) instead of Bin Logo (Sprite),
  and `BinLabel(style)`. The four entries filled and read back.
- **`BinView`**: `Setup(name, colour, model, picture, markerLabel, stencilLabel)`; `ApplyLabel(force)` runs in Setup,
  every frame (writing only when the label style or the toon style changes) and after a dirty or full model swap: for
  Stencil Spray it sets a MaterialPropertyBlock with the stencil picture (`_BaseMap`, `_MainTex` and the toon style's
  own texture names) on the renderers under `<NAME>_Logo`; for Marker it clears the block, so the model's own picture
  shows. A block, not a material, because `ModelStage` swaps the bins' materials for toon copies. The `label`, `logo` and
  `nameTag` slots, `FindModelLabel` and `ApplyLogoLayout` are removed; the name is kept in `DisplayName`.
- **`Bins.Setup`** passes the two pictures.
- **`UI_Bin.prefab`**: `Body/Logo` (with `NameTag/Label`) removed (Prefab contents API); the Gameplay and Challenge bins'
  unused overrides removed; their bin rigs rebuilt (Recreo → Tools → Rebuild play field bin rigs) with the model's
  label left on (`MenuLookTool.BuildBinRig` lost its `hideLabel` flag); both scenes saved.
- **Bin stills** rendered again (Recreo → Tools → Render bin still pictures, `Art/Bins/Bin_<Category>.png`), so How to
  Play and the Recycling Guide show the Marker label.
- **The menu town's bins** rebuilt in `Diorama_Menu.blend` by `menu_bins_from_fbx.py` (the label as a 24 × 33 vertex-colour
  grid), saved, exported (`Diorama_Menu.fbx`).
- **The practice room's cabinet** (Poly Haven "Painted Wooden Cabinet", CC0): its colour texture had been baked into
  vertex colours on a fine grid (Iteration 59), and the chipped paint came out as grey and brown blotches. New script
  `BlenderSource/Dioramas/practice_cabinet_paint.py` finds the cabinet's 13 mesh islands and gives each part one colour:
  off-white paint #DED7C7 on the body, drawers and doors; dark wood #422C1E on the top; dark metal #242221 on the pulls,
  knob and hinges; and a dark wood #5C4634 on the hidden faces inside (a ray from the face along its normal hits the
  cabinet), so the gaps between the drawers and doors stay dark. `Diorama_Practice.blend` saved and exported. No geometry
  changed (so no asset-qa pass was needed; the faces, UVs and normals are as before).
- Archived: the four `Art/Bins/BinSticker_*.png` (+ meta) in `Archive/2026-12-02_bin_stickers_D67/`; the bins v4 labels in
  `Archive/2026-12-02_bin_labels_v4/`; the turned-down Figma scripts `voxel_bin_labels.js` (v5) and `flat_bin_labels.js`
  (v6) in `Archive/2026-12-02_bin_label_trials/` (each folder with a README). Screenshots of the trials:
  `Screenshot/bin_labels_v5_voxel.png`, `bin_labels_v6_AB.png`, `bin_labels_v7_trials.png`, `bin_labels_v7.png`.

**Tests.** 398/398 Edit Mode (`TheBinLogoSticker_IsSetUp_InTheCatalogThePrefabAndTheScenes` replaced by
`TheBinLabels_AreOnThe3DBins_InTwoLooks`: both pictures per bin, 640 × 880, in `Art/Models/Bins`, paired by name;
every clean, dirty and full model's `_Logo` uses the Marker picture; Marker is the default; no `Logo` or `NameTag` left
in `UI_Bin`). Edit Mode readback: the eight rigs' labels on with the Marker picture; the Paper still looked at. Play
(Gameplay scene, Level 1, English): the Marker labels on Paper and Plastic & Metal ✅; Bin Label Style set to Stencil
Spray during play: the stencil on both, property blocks read back (`Screenshot/bin_labels_D88_stencil_play.png`) ✅;
set back to Marker: both blocks cleared ✅; no console errors. The menu town's bins and the cabinet seen in Blender
(material view) ✅; ⚠️ not seen in Unity: the Game view showed a stale frame in Edit Mode and the Scene view's aligned
capture showed only the UI; the cabinet is in the tutorial, which needs a Journey start. ⚠️ Also not seen: a bin hidden
at the start catching up when it shows (Level 1's Glass and General kept no block while hidden, as expected), a dirty or
full bin's label, a toon style change while Stencil is picked, Challenge, a phone. PlayerPrefs backed up first
(`Archive/PlayerPrefsBackups/editor_prefs_2026-12-03_0205_before_D88.reg`) and identical after both Play checks;
PlayFieldConfig left on Marker Sticker.

**Issues found.** (1) The first Python edit of `BinView.cs` failed: its doc comment is indented 4 spaces, not 8. (2) A
bash heredoc with long quoted text broke; the docs were updated from scratch Python files instead. (3) Funplay's
`prepare_editor` compiled but could not save its journal (OPERATION_JOURNAL_UNAVAILABLE), as in Iteration 62;
`execute_code` (which refreshes first) was used instead. (4) `execute_code`'s file guard blocks `File.WriteAllBytes`,
so the menu could not be rendered to a PNG from code; not bypassed.

**Changed:** `Assets/_Project/Scripts/Features/Gameplay/View/BinView.cs`, `Bins.cs`;
`Assets/_Project/Scripts/Data/CategoryCatalog.cs`, `PlayFieldConfig.cs`; `Assets/_Project/Editor/MenuLookTool.cs`;
`Assets/_Project/Tests/EditMode/ContentTests.cs`; `Assets/_Project/Prefabs/UI/UI_Bin.prefab`;
`Assets/_Project/Scenes/Gameplay.unity`, `Challenge.unity`; `Assets/_Project/Data/Config/CategoryCatalog.asset`,
`PlayFieldConfig.asset`; `Assets/_Project/Art/Models/Bins/BinLabel_{PAPER,PLASTIC_METAL,GLASS,GENERAL}.png` (and the
BlenderSource copies); `Assets/_Project/Art/Bins/Bin_{Paper,PlasticMetal,Glass,General}.png`;
`BlenderSource/Dioramas/Diorama_Menu.blend`, `Diorama_Practice.blend`; `Assets/_Project/Art/Models/Dioramas/Diorama_Menu.fbx`,
`Diorama_Practice.fbx`. New: `Assets/_Project/Art/Models/Bins/BinLabel_<NAME>_Stencil.png` (4, with meta; copies in
`BlenderSource/Recreo3DAssets/Textures/`); `BlenderSource/Recreo3DAssets/Scripts/bin_labels_v7.js`;
`BlenderSource/Dioramas/practice_cabinet_paint.py`. Persistent GameObjects: `UI_Bin` → `Body/Logo` removed; the
Gameplay and Challenge `ModelStage/BinRigs/BinRig_<Category>` rebuilt (their labels on).

#### Iteration 67: batch contamination and the Results' collection report (2026-12-03, D89)

**Why.** Feature 5 of the developer's beta-week list (`NextUpdate.md` 0.00000): the supervisor's contamination idea
with the developer's own rules. The brief (3 Dec 2026): "each wrong sort makes the bin it was dropped on visibly
dirtier, and at a set number of wrong sorts the bin is contaminated; a contaminated bin refuses drops until it is
cleaned; cleaning is a hold plus one skill check round; cleaning empties the bin and takes away that batch's points;
off in Level 1, and not in Challenge for now. It is a new mechanic, so it also needs a tutorial lesson and a How to Play
mention." The open questions were asked before building, and the developer took every recommended answer:
- contaminated after **3** wrong sorts on one bin, set per level (Level 1 = 0, off);
- the look: a grime tint on the 3D bin plus a murky glow and a "Contaminated! Hold to clean" tag;
- **the dirt stays**: no early clean; emptying a full bin sends its batch to recycling (its points are safe) but keeps
  the dirt;
- the Results: a column on the right, "Laporan Kutipan / Collection report", with the verdict and up to five rows
  "Item → Bin" (the bin's name in its colour), then "+N more"; Level 1 shows the mistakes only; Challenge unchanged;
- contaminated wins over full (one hold cleans and empties);
- **two** tutorial lessons ("A dirty bin", "A contaminated bin"), the door lesson moving to 14.

The supervisor's version contaminated a bin with **one** dirty item; the developer's rule counts wrong sorts instead
(`REPORT_CHANGES.md` §10.9 records the difference for the report).

**Built.**
- **Model.** `BinContaminationState` (new, plain C#, one per bin): `Limit` (0 = off), `WrongSorts`, `IsContaminated`,
  `Dirt` (0 to 1), the batch (`BatchItems`, `BatchPoints`); `AddWrong()` (true when it contaminates; nothing when off
  or already contaminated), `AddToBatch(points)`, `BankBatch()` (a full bin emptied: points safe, dirt kept),
  `Clean()` → `BatchLoss` (items, points; the bin clean and empty), `Soil(steps, limit)` (the tutorial),
  `Reset(limit)`. `LevelModel`: `ForfeitBatch(loss)` takes the batch's points off the score (never below 0) and counts
  `ContaminatedBins`, `ItemsLost`, `PointsLost`; `Mistakes`, the items dropped in a wrong bin or let run out, each once,
  in order. `LevelResult` carries `ContaminationOn`, `ContaminatedBins`, `ItemsLost`, `PointsLost`.
- **Data.** `LevelData` → **Contaminate After** (0–10; `Level_1` 0, `Level_2` 3, `Level_3` 3). `PlayFieldConfig` →
  *Bin contamination (D89)*: Grime Color (0.42, 0.38, 0.20), Max Grime 0.6, Contaminated Glow Color (0.55, 0.60, 0.12),
  Contaminated Glow Strength 0.8 (of Glow Strength); the Sandbox's Items & 3D tab shows them (it draws
  PlayFieldConfig's Inspector). `AudioConfig` → Bin Contaminated, Bin Cleaned. `TutorialConfig` → Contaminate After
  (3). `TutorialLesson` → Soil Steps, Soil Bin; `TutorialMechanic.Contamination` (added at the end of the enum: the
  lesson assets store the number); `TutorialGoal.BinContaminated`, `BinCleaned`. New `TextKeys` for the tag, the
  check's title and results, the feedback, the report.
- **Controllers.** `BinFillController` keeps one `BinContaminationState` per bin beside its `BinFill`: `Begin(capacity,
  contaminateAfter)`, `IsContaminated`, `AddWrong` (raises `BinContaminated`), `Soil`, `TakeContaminatedBatches`; `Add`
  now takes the sort's points for the batch; a completed hold on a contaminated bin opens the one-round check titled
  "Clean the bin!" (even if the bin is also full); a hit cleans and empties it, shows "−N", raises `BinCleaned` and
  its `Cleaned` event; a miss leaves it ("Still contaminated. Hold it again"). Emptying a full, clean bin banks its
  batch. `SortingController`: a drop on a contaminated bin is refused first ("Contaminated!", not judged: no attempt,
  no penalty, no dirt), then the full-bin refusal; a correct sort's points join the batch; a wrong drop makes the bin
  a step dirtier; `OnBinCleaned` → `LevelModel.ForfeitBatch`; `ForfeitContaminated()` at the level's end (all items
  done, or End Game) forfeits the batches of bins left contaminated. `LevelFlowController.AddReport` builds the
  report's text: the verdict (only where contamination is on) and the mistake rows, each bin name in the bin's colour
  darkened 30 % to read on paper; with more mistakes than rows, the last row becomes "+N more".
- **Views.** `BinView.ShowContamination(dirt, contaminated, tag, look)`: the grime tint multiplies the fill's tint;
  one tag above the bin (contaminated wins over "Full!"); the hold works on a contaminated bin; `BinFeedback.Lost`
  ("−30" in red, without the shake or the red flash). `ModelGlowView.SetContaminated`: a steady murky glow, under the
  red flash of a wrong drop and the hint's green. `ResultsView`: `ResultsDisplay` → `ShowReport`, `Verdict`,
  `Mistakes`, `MoreMistakes`, `NoMistakes`; new slots `card`, `cardShift` (−282), `reportColumn`, `verdictLabel`,
  `mistakeRows`, `moreMistakesLabel`; the card moves left while the report shows, so the two stay centred; without it
  (Challenge) the card stays in the middle.
- **Events and sounds.** `BinContaminated`, `BinCleaned` on the EventBus; `GameAudio` plays the two new slots. Both are
  placeholders reused from other events: `lowDown.ogg` (also the missed item's) and `maximize_004.ogg` (also the golden
  item's), `ASSET_TRACKER.md` AU-06.
- **Editor tool.** `ContaminationTool` (Recreo → Tools → Contamination → Build (data, text, results card)): sets the
  three levels, fills the two sound slots if they are empty, writes the strings in both tables, makes `UI_Bin`'s tag
  taller (360 × 100 at y 275, for the two-line text), rebuilds `UI_ResultsPanel` → `Card/Report` (a 540-wide column
  24 px right of the card: a copy of the card's title plate, "Laporan Kutipan / Collection Report"; `Verdict`;
  `MistakesPanel`, a copy of the fact panel's look titled "Kesilapan anda / Your mistakes", with `Row_1`–`Row_6`
  (one line each, no wrap, auto-size) and `More` in Row_6's place; saved inactive), wires `ResultsView`, and runs
  `TutorialTool.BuildLessons()`. Re-runnable (it rebuilds the column).
- **Tutorial.** `TutorialTool` rows: `12_DirtyBin` (the drink can; the Paper bin soiled 2 of 3; goal: the can dropped
  on the Paper bin contaminates it; another bin gives the retry text), `13_CleanBin` (the Paper bin contaminated 3 of 3;
  goal: cleaned, and the can sorted, since the lesson waits for a clear field; the pointer on the bin), `14_Finish` (the
  door, moved from `12_Finish` with `AssetDatabase.MoveAsset`, so its GUID and the config's reference are kept).
  `TutorialController` soils the lesson's bin, refuses drops on a contaminated bin, dirties a soiled bin on a wrong
  drop, and takes a cleaned batch's points off the practice score (`TutorialScoring.Forfeit`). Text in both tables
  (Malay drafts).
- **How to Play.** A fifth line in `howto.steps`: "5. Wrong items make a bin dirty. Too many and it's contaminated:
  hold it to clean it, but its points are lost." (Malay draft beside it.)

**Choices made while building (for the developer to confirm; each is easy to turn back).**
1. A bin still contaminated when the level ends (the last item sorted or missed, or End Game) loses its batch as if it
   had been cleaned, and counts in the verdict. Without this, the verdict said "All bins clean" over a dirty bin, and
   leaving a bin dirty kept its points. (`SortingController.ForfeitContaminated`.)
2. A bin contaminated while empty: the verdict says "Contaminated bins: 1. They were empty, so no points were lost."
   instead of "Items sent to landfill: 0 (−0 points)".
3. Wording against the approved drafts: "Items sent to landfill: {0}" (no "1 items"), the tag on two lines, a shorter
   step 5.
4. Items End Game counts as missed are not listed as mistakes (only wrong drops and items that ran out).
5. A drop on a contaminated bin is refused before it is judged (no attempt, no penalty, no more dirt), like a full bin.

**Tests.** 409/409 Edit Mode: +10 `BinContaminationTests` (6 for `BinContaminationState`: dirt steps to the limit,
limit 0 is off, cleaning loses the batch, emptying keeps the points but not the dirt, `Soil`, `Reset`; 4 for
`LevelModel` / `LevelResult`: `ForfeitBatch` takes the points and counts the loss, never below 0, the mistakes list,
the result's numbers) and +1 content check, `Contamination_LevelsLookSoundsTextAndReportAreSet` (the levels' 0/3/3,
the grime and glow values, the two sounds, `ResultsView`'s report slots and the column saved inactive, every new key
in both tables, step 5 in `howto.steps`, the two lessons soiling 2 and 3 with the dirty lesson first). Play (Gameplay
scene, English, from code: drops through `BinView.OnDrop`, the hold's completion called directly): Level 2, three
wrong items on one bin: a step of grime each, contaminated at the third (tag, glow), a drop refused ✅; cleaned with a
hit: the score −10, the bin clean and empty ✅; the report: "1 bin contaminated. Items sent to landfill: 1 (−10
points).", the mistakes with coloured bin names, "+7 more" ✅; End Game with a bin left contaminated: its batch
forfeited and counted ✅; the tutorial's lessons 12 → 13 → 14 (the can contaminates the Paper bin, the clean, the can
sorted, the door lesson) ✅; no console errors ✅. ⚠️ Not seen: Challenge's results (in code the report is hidden and
the card centred), Level 1's report, the "no points lost" verdict on screen (its code path and key are checked), the
forfeit when time runs out, the "−N" over the bin (seen through the score), the sounds by ear, the Malay text on
screen, a real mouse hold and drag, a phone. The glow is subtle (olive against the bins' colours). PlayerPrefs backed
up first (`Archive/PlayerPrefsBackups/editor_prefs_2026-12-03_before_D89.reg`) and identical after the Play checks.

**Issues found.** (1) The two-word tag wrapped into the bin's float text: an explicit line break and a taller tag box.
(2) The verdict overlapped the mistakes panel: the verdict moved up, the panel to y −290. (3) Long mistake rows
wrapped: one line each, no wrap, auto-size. (4) "All bins clean" after End Game with a bin left contaminated: the
level-end forfeit (choice 1). (5) "0 (−0 points)" for a bin contaminated while empty: the new verdict (choice 2). (6)
Tooling: an `execute_code` call interrupted by a recompile (`not_executed`) was run again under a new request key;
`dynamic` isn't available in `execute_code` (CS0656); bash `sleep` is blocked, so PowerShell's `Start-Sleep` was used.
Noticed in passing, not fixed (it was there before): the guide's hint box text runs out of its box for the milk
bottle's longer hint (§C2).

**Changed:** `Assets/_Project/Scripts/Data/LevelData.cs`, `PlayFieldConfig.cs`, `AudioConfig.cs`, `TutorialConfig.cs`,
`TutorialLesson.cs`, `TextKeys.cs`; `Scripts/Features/Gameplay/Model/LevelModel.cs`, `LevelResult.cs`;
`Scripts/Features/Gameplay/Controller/BinFillController.cs`, `SortingController.cs`, `LevelFlowController.cs`;
`Scripts/Features/Gameplay/View/BinView.cs`, `ModelGlowView.cs`, `ResultsView.cs`;
`Scripts/Features/Gameplay/GameplayEvents.cs`; `Scripts/Features/Audio/GameAudio.cs`;
`Scripts/Features/Tutorial/Controller/TutorialController.cs`, `Model/TutorialScoring.cs`;
`Assets/_Project/Editor/TutorialTool.cs`; `Assets/_Project/Tests/EditMode/ContentTests.cs`;
`Assets/_Project/Prefabs/UI/UI_ResultsPanel.prefab`, `UI_Bin.prefab`; `Data/Levels/Level_1.asset`, `Level_2.asset`,
`Level_3.asset`; `Data/Config/AudioConfig.asset`; `Data/Localization/StringTable_ms.asset`, `StringTable_en.asset`;
`Data/Tutorial/TutorialConfig.asset` and the lesson assets (rebuilt by the tool). New:
`Scripts/Features/Gameplay/Model/BinContaminationState.cs`, `Editor/ContaminationTool.cs`,
`Tests/EditMode/BinContaminationTests.cs`, `Data/Tutorial/Lessons/Lesson_12_DirtyBin.asset`,
`Lesson_13_CleanBin.asset`; moved: `Lesson_12_Finish.asset` → `Lesson_14_Finish.asset`. Persistent GameObjects:
`UI_ResultsPanel` → `Card/Report` (new, inactive) and `UI_Bin` → `FullTag` (resized). No scene changed.

#### Iteration 68: the bin labels' text drawn smoothly in the pixel look (2026-12-03, a fix of D88)

**Why.** The developer, 3 Dec 2026, with a screenshot of the Paper, Plastic & Metal and Glass bins: "Let's not freeze
our game yet, fix this first, the text is too pixelated." The names on the bins' labels (D88) could not be read.

**Cause.** Two things together. (1) The selected toon style, Recreo Cel + Ink (`VisualEffectsConfig` → Selected Style
2), has Pixel Size 2, so `PixelSample` draws each bin's picture in blocks of 2 × 2 texels of the normal-size bin picture
(320 px wide): the name, about 10 px tall on a 1920 × 1080 screen, came out as a few blocks. (2) The label pictures
(640 × 880) had no mipmaps, so when the 3D bin was drawn into its render texture the label, shrunk to about 180 px wide,
was read one texel here and there, and the thin strokes broke up even before the blocks.

**Built.**
- The eight label pictures (`Art/Models/Bins/BinLabel_{PAPER,PLASTIC_METAL,GLASS,GENERAL}.png` and their `_Stencil`
  copies): mipmaps on, Trilinear, anisotropic level 4 (set through their TextureImporter; still Sprite, 640 × 880).
- A **crisp mark** in the three Recreo toon shaders (`Toon.shader`, `ToonCelInk.shader`, `ToonPixelCel.shader`): a
  hidden property `_RecreoCrisp` (0 by default); an opaque surface with it on writes alpha 250/255 instead of 1 into the
  bin's render texture. Its colour and shading don't change.
- `PixelSample.shader`: reads the alpha of the exact texel under the pixel (no filtering). Where it is 250/255 the pixel
  belongs to a label, so the picture is read smoothly (with the mipmaps) instead of in blocks; any alpha above 0.97 is
  drawn as 1, so the label is never see-through. The bin's own edges can't carry the mark by chance: with 4×
  anti-aliasing their alphas come in quarters (0, 0.25, 0.5, 0.75, 1).
- `PlayFieldConfig` → *Bin label (D88)* → **Crisp Bin Labels** (on): the Sandbox switch (Items & 3D). Off = the label in
  blocks like the rest of the bin.
- `BinView.ApplyLabel`: with the switch on, the label face's MaterialPropertyBlock also sets `_RecreoCrisp` = 1 (next
  to the Stencil picture when that look is on); a change of the switch is picked up live.
- `ContentTests.TheBinLabels_StayReadable_InThePixelLook` (+1): the switch on by default, mipmaps and Trilinear on the
  eight pictures, `_RecreoCrisp` in the three Recreo toon shaders, and `PixelSample` looking for the mark.

**Tests.** 410/410 Edit Mode (+1 content check). Play (Gameplay, 1920 × 1080, Cel + Ink at Pixel Size 2): Level 1's
Paper and Plastic & Metal labels read cleanly with Marker Sticker and with Stencil Spray; with the switch off the blocks
came back (as in the developer's screenshot); Level 3 showed all four (Paper, Plastic + Metal, Glass, General Waste)
readable. The bins' outlines, lids and ink stayed in blocks; the labels were not see-through. Console: no errors (only
the old convex-mesh warning on `Mess_GotongRoyong`). PlayerPrefs unchanged (backup
`Archive/PlayerPrefsBackups/editor_prefs_2026-12-03_before_crisp_labels.reg`). Figures:
`Screenshot/bin_labels_crisp_before_after.png` (top: switch off; middle: on; bottom: Stencil Spray) and
`Screenshot/bin_labels_crisp_level3.png`.

**Limits.** The three third-party toon styles have no mark, so with one of them and a Pixel Size above 1 the labels
would be in blocks again (all three ship at Pixel Size 1, which has no blocks). The label is drawn smoothly as a whole,
so its edge against the bin is smooth while the bin's own edge is in blocks; in the screenshots it did not stand out.
The Edit Mode picture of the play-field bins is unchanged (`BinView` runs in Play only). ⚠️ Not seen: Challenge, a
phone, the Windows build, the Recreo Toon and Recreo Pixel Cel styles.

**Files.** Changed: `Assets/_Project/Art/Shaders/Toon.shader`, `ToonCelInk.shader`, `ToonPixelCel.shader`,
`PixelSample.shader`; `Scripts/Data/PlayFieldConfig.cs`; `Scripts/Features/Gameplay/View/BinView.cs`;
`Tests/EditMode/ContentTests.cs`; `Data/Config/PlayFieldConfig.asset` (`crispBinLabels: 1`); the eight
`Art/Models/Bins/BinLabel_*.png.meta` (import settings). New: `Screenshot/bin_labels_crisp_before_after.png`,
`Screenshot/bin_labels_crisp_level3.png`. Persistent GameObjects, prefabs and scenes: none changed.

**Report.** `REPORT_CHANGES.md` §10.10 (U133–U135): retake bin screenshots, 410 tests and defect 50, a sentence in §4.4.

#### Iteration 70: the v0.8 beta builds, Windows and Android (2026-12-04)

**Why.** The developer, 4 Dec 2026 (just after midnight, the beta day): "Let's do Beta builds now, we'll freeze the game
build for now. This update version number to v0.8. Make an android and desktop build in D:\Recreo\Recreo\Builds".

**Done.**
- Version: Player Settings → Version **0.8** (was 0.7), Android Bundle Version Code **11** (was 10); the main menu's
  saved label `MenuScreens/Screen_MainMenu/MainMenuCanvas/VersionLabel` set to "v0.8" and MainMenu saved (read back:
  `ProjectSettings.asset` `bundleVersion: 0.8`, `AndroidBundleVersionCode: 11`; `MainMenu.unity` `m_text: v0.8`). Not a
  new decision: §10.6's rule (up by 0.1 for a build for other people). The version table in §A3 has the row.
- Edit Mode tests: **413/413** after the bump (`ContentTests` compares the label with Player Settings).
- **Android:** `Builds/Android_v0.8/Recreo_v0.8.apk`, **115 MB** (120,004,736 bytes), an .apk (not an App Bundle),
  IL2CPP, ARM64, package `com.recreo.game`, release (not a development build), signed with Unity's debug key (no custom
  keystore: fine for installing by hand, not for the Play Store). The four scenes (MainMenu, HowToPlay, Gameplay,
  Challenge). Built in 8 min 53 s; result Succeeded, 2 errors, 6 warnings.
- **Windows:** `Builds/Windows_v0.8/Recreo.exe` with `Recreo_Data`, `UnityPlayer.dll`, `UnityCrashHandler64.exe`,
  `MonoBleedingEdge`, `D3D12`; the folder **309 MB**; Mono, x64. Built in 2 min 5 s; result Succeeded, 1 error,
  3 warnings. To send it, zip the folder without `Recreo_BurstDebugInformation_DoNotShip` (`GAME_SYSTEMS.md` §10.6).
- **The errors** in both reports are the same third-party shader: `SimpleURPToonLitExample(With Outline)` (NiloCat Toon
  Lit, one of the toon style dropdown's three third-party styles, D60) uses `LODFadeCrossFade`, which this URP version
  doesn't declare, so it doesn't compile for gles3, Vulkan and D3D11. The game draws with Recreo Cel + Ink
  (`VisualEffectsConfig` → Selected Style 2), and the style can only be changed in the Editor's Sandbox, so players never
  see it. Not fixed (the game is frozen).
- **Start-up check (Windows):** launched windowed at 1280 × 720 for 30 s with its own log: it ran; no exceptions. The log
  shows `Failed to create agent because there is no valid NavMesh` (twice) and `… not close enough to the NavMesh` (once)
  at start-up, which the Editor never prints: in the build the walking areas' NavMesh data is added when their
  NavMeshSurface wakes, possibly after the player figures' agents. The town and the sky island both put their player on
  the walking area with `NavMeshAgent.Warp` when their screen opens, which should set the agent up then; ⚠️ not tried in
  a build. Also in the log: D3D12's "failed to query info queue interface" and a Unity Cloud request that timed out
  (offline), both harmless. The build's saved progress (`HKCU\Software\DefaultCompany\Recreo`) was backed up before
  (`Archive/PlayerPrefsBackups/build_prefs_2026-12-04_before_v0.8_check.reg`) and restored after: the run had saved its
  window size and session ids; the key is now identical to the backup.
- The Editor's active build target is now **StandaloneWindows64** (the Windows build switched it from Android).

**Limits.** ⚠️ The APK was not installed on a phone; the Windows build was only started (no menu, level, town or island
tried); walking in a build not tried (see the NavMesh warnings above). The sky island's cost on Android is still not
measured.

**Files.** Changed: `ProjectSettings/ProjectSettings.asset` (version, version code), `Assets/_Project/Scenes/MainMenu.unity`
(the version label). New (not in Git): `Builds/Android_v0.8/`, `Builds/Windows_v0.8/`;
`Archive/PlayerPrefsBackups/build_prefs_2026-12-04_before_v0.8_check.reg`. Persistent GameObjects: `VersionLabel`'s text.

**Report.** `REPORT_CHANGES.md` §10.13 (written 4 Dec 2026 after the beta, at the developer's reminder): U108
corrected to v0.8; U150 the builds for Chapter 4's release (the APK's package, size and signing; the Windows folder);
U151 the beta's build, date and context, with the participants and platforms left for the developer's numbers.

#### Iteration 69: the tutorial's sky island, its polish and the player figure v3 (2026-12-03 to 04, D86)

**Why.** Feature 6 of the beta-week list (`NextUpdate.md` 0.00000): the tutorial's own walkable area, which should
teach tap-to-move (the developer, 2 Dec: "just click/tap to move tutorial"). Asked what place it should be, the
developer answered (3 Dec 2026): "Let's make a fantasy looking corridor, player walk on a stone bridge, a sky island.
So player feel relaxed. Textured and asset can be imported." Later the same day they asked for "an ambient noise,
like a strong wind" and "make the player camera wobbly, like it is being handheld, apply this to player camera in town
too", and then reviewed the island and the player figure from screenshots until 4 Dec.

**Built (the first island, 3 Dec).**
- **The island** (`BlenderSource/Dioramas/build_sky_island.py` with the shared `dio_kit.py`): two floating islands
  (grass tops, rocky undersides) joined by a stone arch bridge, a small stone tower with a red slate roof and a door on
  its hinge (`Hinge_Door`), a sign ("Practice Tower"), a bench, a golden-hour sky dome, a sea of clouds, drifting
  clouds and seven floating rocks that bob. The walking area and the door's tap area are marks in the model
  (`Mark_WalkArea`, `Mark_TapArea`). Exported as `Art/Models/Dioramas/Diorama_SkyIsland.fbx` on the Diorama3D layer, far
  from the town (x ≈ 1000, y ≈ −1000), so the menu camera never sees both.
- **Built in Blender's background mode.** The live (MCP) session crashed Blender twice (defect 51), so
  `run_sky_island.py` builds the island headless: an empty file, the build, a check of every mesh's attribute lengths
  (the cause of the autosave crash), the save to `Diorama_SkyIsland.blend`, the asset QA report, the FBX export and,
  with `--shots`, review renders.
- **In Unity** (`Editor/SkyIslandTool.cs`, Recreo → Tools → Tutorial → Build sky island, MainMenu open; re-runnable):
  places the model at `Dioramas/SkyIsland` with its materials (`Art/Materials/Dioramas/SkyIsland/`), empties at the
  marks (the start, the spot to tap, the door's stand point and target), the door's trigger, the island's own sun, the
  wind's AudioSource, the player (a copy of the town's `TownPlayerView` figure), bakes `NavMesh_SkyIsland.asset`, makes
  the screen `MenuScreens/Screen_SkyIsland` (its canvas with a copy of the town's spot card and of the practice room's
  tutorial overlay, a green path and four click ripples) and the Cinemachine shot `Shot_SkyIsland`, and wires them.
- **Scripts.** `SkyIslandInstaller` (the screen's installer: the camera from `TutorialConfig`, the wind, the controller),
  `SkyIslandController` (plain C#: the two lessons, taps, the door's card, Go inside, Skip), `SkyIslandView` (passive:
  the places, the door's swing, the sun swap, the wind's fade, the bobbing rocks), `HandheldCamera` (the walking
  cameras' wobble). Details in §A4 and `GAME_SYSTEMS.md` §5.32.
- **The way in.** The first Journey on a device opens the island (behind a fade) instead of the practice room; How to
  Play → Play the Tutorial loads the menu scene, which opens the island at once (`JourneyRoute.EnterSkyIsland`,
  `TakeOpenSkyIsland`). Go inside swings the door open (0.9 s) and loads the practice room, whose count goes on from the
  island's two lessons (`JourneyRoute.EnterTutorial(fromHowToPlay, stepsBefore)`: "3 / 16"). Skip goes back to How to
  Play when it came from there; from the first Journey it marks the tutorial as seen and opens the walkable town. With
  the dioramas switched off, the practice room opens straight away as before.
- **Two lessons** (`Data/Tutorial/Lessons/Lesson_I1_Walk.asset`, `Lesson_I2_Door.asset`; `TutorialConfig` → Sky Island
  Lessons; new `TutorialMechanic` values Walk and SpotCard, goals Walked and Door, pointers Floor and Door): "Walk
  around" (tap the ground twice; the pointer taps a spot on the grass) and "Into the tower" (tap the door or follow the
  green path; the door's card "Practice Tower" opens with Go inside). How to Play's step 6 mentions them. Malay drafts.
- **The wind** (`Audio/Ambience/amb_wind_sky_island.wav`, 30 s loop, made by `ArtSource/Audio/make_wind_ambience.py`):
  fades in over 1.5 s when the island opens, out when it closes, at 0.55 × the sound effects volume.
- **The handheld wobble**: the island's shot and the walkable town's shot carry a saved
  `CinemachineBasicMultiChannelPerlin` with Cinemachine's Handheld Normal Mild profile; `HandheldCamera.Apply` sets its
  gains from `DioramaConfig` → Handheld camera (on, amplitude 0.8, frequency 0.6), or 0 with Reduce animations on.
- **Shaders.** `Diorama.shader` takes a normal map (`_BumpMap`, keyword `_NORMALMAP`) and a Cull setting (`_Cull`, Off
  for the two-sided grass, leaves and flowers). New `Water.shader` (Recreo/3D/Water): moving ripples from three layers
  of gradient noise, a shallow-to-deep colour, the golden-hour sky's reflection by the Fresnel term, a sun glint, foam
  at the rim, all from masks in the pond mesh's vertex colours; nothing in C# drives it.
- **The credits** (`CreditsTool`) name every Poly Haven author.

**Polish after the developer's reviews (3–4 Dec).**
- "Water doesn't look nice, it should look semi realistic": the water shader above (first with square noise that drew
  pale squares, defect 54).
- "There's a gap at the bridge, it is not connected and look seperated": one solid parapet per side, joined to the deck
  and the posts (defect 52).
- "Lantern light isn't even put all the way up" and "Latern need details too": six of Poly Haven's Wooden Lantern 01 on
  the bridge posts (1.3 × its size) with our own candle and flame inside the glass (defect 53).
- "use imported trees, the trees you made look horrible and there's no texture for the wood": two of Poly Haven's
  Island Tree 02 (a quarter of the leaves kept); "Flowers and bush look too ugly. It need to be detailed. Ditch low
  polygon style": Poly Haven's gazania, periwinkle, celandine, dandelion and fern; "The path also look horrible": a
  worn trail with the Rocky Trail texture and see-through edges instead of the stepping stones (first invisible in
  Unity, defect 55). Seven CC0 surface textures with their normal maps on the stone, rock, grass, roof and wood.
- "Remove the waterfall, just a pond will do" (the waterfall archived in `Archive/2026-12-03_sky_island_waterfall/`) and
  "Remove the bush too" (generated geometry, nothing to archive).
- "The rock didn't cover the pond fully": mossy rocks (Rock Moss Set 01) set on the pond's rim with pebbles in the gaps
  (defect 56).
- "just fix the pot overlapping with each other and put a soil, make a proper medium poly pot": three lathe-turned pots
  with a foot and a rim band, on saucers, with soil and pebbles, apart from each other; the grass kept clear (defect
  57). "Remove this thing on top of a crate, and the white box thing. Tweak the crate to look like a proper medium poly
  crate": a slat crate (three planks a side, a hand-hold, corner posts, battens, floor planks, nails), empty.
- Island after the polish: 403,709 triangles in Blender, 400,659 in Unity; `Diorama_SkyIsland.fbx` 18.8 MB. QA: only
  three small overlaps under the islands (`IslandA_Hang1/2/4`), out of sight.

**The player figure v2 and v3 (3–4 Dec).** The developer: "give a proper hair and less blocky body, arm should be
longer, like normal human. Give the player an vertical oval eye instead of black dot." v2 (locks of hair, a face with
eye shine, brows and a smile, longer arms) was turned down: "Too ugly. Remove that shine in the eyes, eyebrows and the
mouth, keep near similar to the original version, the hair too", "Fix the hair, there's so many problem", "Shoulder and
the bag strap doesnt connect all the way", "Hand also look wrong, don't make it detailed but tweak it", "Shoes also
look wrong, are you sure that you sculpted it correctly?", "Back doesn't look too detailed and his butt look off." v3
(`BlenderSource/Characters/build_player.py`, rewritten; defect 58):
- the original simple face: two vertical oval eyes, the ears and a small nose; no shine, brows or mouth;
- the hair as one smooth shell over the scalp, its hairline a smooth curve with a slightly ragged fringe, its edge
  rolled under into the scalp (no locks, no stepped edge, no bun);
- a torso that slopes from the neck to the shoulders, so the sleeve meets it without a dip;
- arms and legs as continuous lofts (no rings at the elbow, wrist or knee), longer arms (the fingertips at 0.58 m),
  flat mitten hands with a thumb;
- the straps over the shoulders, down the chest and under the arms into the bag's lower corners, with buckles;
- trainers built from rounded shapes: a sole with a darker outsole, a toe cap, a green heel tab and laces;
- a rounded backpack with a darker base, a front pocket, two zips with pullers and a loop; two seat halves and a crotch
  fill under the jeans.
26,560 triangles, 1.62 m tall; the pivots and names the walk animation uses are unchanged. Exported to
`Art/Models/Characters/PH_Character_Player.fbx` (745 KB; still a placeholder, ENC-10) and `Character_Player.blend`;
v1 and v2 archived (`Archive/2026-12-03_player_v1/`, `Archive/2026-12-03_player_v2_locks/`). In Unity the town's and
the island's player references bound again; seen in the Scene view (`Screenshot/D86_Player_v3_Island_Scene.png`,
`D86_Player_v3_Island_Back.png`).

**Tests.** 413/413 Edit Mode (+3: `TownTests.SkyIslandFromHowToPlayOpensOnceThenCountsItsLessons`,
`TownTests.SkyIslandFromJourneyOpensInPlaceAndIsForgottenLater`, `ContentTests.Tutorial_SkyIsland_WalkThenDoor_SavedInTheMainMenu`;
the menu-screens and lesson checks extended for the island). Play (MainMenu, 1920 × 1080, English, the first island
build): lesson 1 ("Walk around", "1 / 16") with the pointer and two walks, lesson 2 with the green path and the door's
card ("Practice Tower", "Go inside") (`Screenshot/sky_island_D86_lesson1_walk.png`, `_lesson2_door.png`,
`_door_card.png`); after the waterfall's removal, the pond in Play (`Screenshot/D86_SkyIsland_PondOnly_Play.png`). The
later polish was checked in Blender renders and the Unity Scene view (`Screenshot/D86_SkyIsland_PondRocks_After.png`,
the two player shots). Console: no errors after the last rebuild. PlayerPrefs backups:
`Archive/PlayerPrefsBackups/editor_prefs_2026-12-03_before_D86.reg`, `prefs_2026-12-03_pond.reg`.

**Limits.** ⚠️ Not seen in Play: the polished island (rocks, pots, crate, trees, flowers, lanterns), the figure v3
walking, Go inside → the practice room at "3 / 16", both Skips, the wobble's feel, the wind's loudness, Malay, a phone.
The island is about 400k triangles and drawn live: its cost on Android is not measured (the town is about 440k). The
Poly Haven source files take about 63 MB outside Assets (`BlenderSource/ThirdParty/PolyHaven/`). The figure is still a
placeholder: its hair is one shell, a slight crease shows where the sleeve meets the torso, and it has no rig of its
own (the walk swings its parts on their pivots).

**Files.** New: `Scripts/Features/Tutorial/SkyIslandInstaller.cs`, `Tutorial/Controller/SkyIslandController.cs`,
`Tutorial/View/SkyIslandView.cs`, `Scripts/Features/Common/HandheldCamera.cs`, `Editor/SkyIslandTool.cs`,
`Art/Shaders/Water.shader`; `Data/Tutorial/Lessons/Lesson_I1_Walk.asset`, `Lesson_I2_Door.asset`;
`Scenes/MainMenu/NavMesh_SkyIsland.asset`; `Art/Models/Dioramas/Diorama_SkyIsland.fbx` and
`Art/Models/Dioramas/SkyIsland/` (`T_SKY_WaterStreaks.png`); `Art/Materials/Dioramas/SkyIsland/`;
`Assets/ThirdParty/PolyHaven/` (SOURCE.md and the textures); `Audio/Ambience/amb_wind_sky_island.wav`;
`BlenderSource/Dioramas/build_sky_island.py`, `sky_island_assets.py`, `run_sky_island.py`, `Diorama_SkyIsland.blend`;
`BlenderSource/ThirdParty/PolyHaven/`; `ArtSource/Audio/make_wind_ambience.py`; the screenshots above. Changed:
`Data/TutorialConfig.cs`, `TutorialLesson.cs`, `DioramaConfig.cs`, `TextKeys.cs`; `Town/Model/JourneyRoute.cs`,
`Town/TownInstaller.cs`; `Common/MenuScreens.cs`; `MainMenu/MainMenuController.cs`, `MainMenuInstaller.cs`;
`HowToPlay/HowToPlayController.cs`; `Tutorial/Controller/TutorialController.cs`, `Tutorial/View/TutorialOverlayView.cs`;
`Core/Services/SceneLoader.cs` (`FadeThrough`); `Art/Shaders/Diorama.shader`; `Editor/TutorialTool.cs`,
`CreditsTool.cs`; `Tests/EditMode/ContentTests.cs`, `TownTests.cs`; the string tables;
`Art/Models/Characters/PH_Character_Player.fbx`, `BlenderSource/Characters/build_player.py`, `Character_Player.blend`.
Persistent GameObjects and scenes: MainMenu (`Dioramas/SkyIsland` and its children, `MenuScreens/Screen_SkyIsland`,
`Shot_SkyIsland`; the town's shot gained its noise component). Archived: the waterfall, the player v1 and v2.

**Report.** `REPORT_CHANGES.md` §10.12, U139–U149 (written 4 Dec 2026 after the beta, at the developer's reminder):
the flowchart, a new storyboard scene (the sky island), 16 lessons, the asset list and Poly Haven, Blender's
background mode and Cinemachine's noise, ARCS (a proposal), test cases, 413 tests and defects 51–58, limitations,
screenshots.

<!-- Template for new entries:
#### Iteration N: <title> (YYYY-MM-DD)
- **Goal:**
- **Built:**
- **Tested:** (informal check in Play Mode / unit tests run)
- **Issues found:**
- **Next:**
-->

### A4. Architecture and scripts → Report 4.3 (scripts)

The sample report shows script figures, each with a paragraph on what it does. For Recreo, use C# code
excerpts of the key methods (marked ⭐ below) rather than whole files.

#### Architecture overview

Loosely coupled layering; full rules in `UNITY_ARCHITECTURE.md`.

| Layer | Role in Recreo |
|---|---|
| Data (ScriptableObjects) | Waste items (with their 3D model and picture) and the item catalog, levels (incl. time limit, setting and fact), scoring, Challenge rules, bin colours, 3D models and pictures, achievement order, the two string tables |
| Model (plain C#) | Score, level rules, the items on screen (spawning, lifetimes, misses) and where they appear, streak, timer, results, star rating, the timer outline's colour, guide message, Challenge rules, shuffle bag, achievement and Recycling Guide unlock rules, language lookup |
| View (MonoBehaviours) | Bins (with their own feedback and 3D lid), item cards (3D models with the timer outline) and the area they appear in, the 3D model stage, setting background, HUD (incl. timer and streak), countdown, hint / results / pause, Recycling Guide cards and detail, achievement rows and toast, settings |
| Controller | Sorting, the item field on screen, level flow, Challenge run, timer, pause, score, menus, Recycling Guide, settings, achievements, toast queue |
| Installer | One per scene, plus `SystemsInstaller` on the persistent prefab |
| Services (Core) | Audio, scene loading, localization; the achievement, Recycling Guide, Challenge best-score, personal-best, leaderboard and player-profile stores are registered by `SystemsInstaller` |

Scenes: `MainMenu` · `HowToPlay` · `Gameplay` · `Challenge` · `RecyclingGuide` · `Achievements` · `Settings` · `Leaderboard` (since v1.4, D41).
Pause and Level Complete are panels inside `Gameplay` (and reused in `Challenge`); correct and incorrect feedback appears at the bins (D30). The persistent `Systems` prefab carries an overlay canvas with
the achievement toast and the rotate-your-device prompt.

#### Script reference

All scripts live under `Assets/_Project/Scripts/` (assemblies `Recreo.Core` and `Recreo`) and
`Assets/_Project/Tests/EditMode/` (`Recreo.Tests.EditMode`). ⭐ = good candidate for a report figure.
➕ = not in the original plan; 🔁 = replaces a planned script.

| Script | Layer | Feature | Responsibility | Depends on | Status |
|---|---|---|---|---|---|
| `EventBus<T>` | Core | — | Cross-feature publish/subscribe. Clears its subscribers on every Play, because this project has domain reload disabled | — | ✅ |
| `Services` | Core | — | Registry for long-lived services (`Get`, `TryGet`); only Installers and `LocalizedText` read it | — | ✅ |
| `Bootstrap` | Core | — | Spawns `Resources/Systems.prefab` before the first scene, so Play works from any scene | — | ✅ |
| `SceneLoader` / `ISceneLoader` | Core | — | Loads scenes by name; since v1.4 fades the screen out, loads the scene in the background (`LoadSceneAsync`) and fades back in, blocking clicks and ignoring a second request meanwhile (D37); with Reduce animations a cut instead of a fade; since 14 Nov 2026 (D69) `LoadWithoutFade(scene, ready)`: loads in the background during a camera move (`allowSceneActivation` off) and opens the scene, without the fade, once `ready()` is true; `LoadWithoutFade` removed again in Iteration 43 (D70: the menu screens no longer load scenes) | `Services`, `Ease`, `MotionPreference` | ✅ 2026-10-25; `LoadWithoutFade` ✅ 2026-11-14 (Play, from code) |
| `MotionSettingsService` / `IMotionSettings` / `MotionPreference` ➕ | Core | — | The Reduce animations setting (D37; since v1.5 also no item spin and instant lids): saved in PlayerPrefs `settings.reduceMotion`, raises `Changed`; on the Systems prefab; `MotionPreference.Reduced` is the quick read used by `UiTween` and the scene fade | `Services` | ✅ 2026-10-25 |
| `Ease` ➕ | Core | — | Easing curves (Linear, OutQuad, OutCubic, InCubic, OutBack) shared by `UiTween`, `PopupPanel` and the scene fade (D37) | — | ✅ 2026-10-22 |
| `AudioService` / `IAudioService` | Core | — | Looping music and one-shot sound effects; empty clips are skipped; since v1.4 the player's music and sound-effects volumes (0–1) scale the mix and are saved half a second after the last change (D44). Since 2 Dec 2026 (D84) also `PlaySfx(clip, volumeScale)` (a share of the sound-effects volume) | `Services` | ✅ 2026-10-22 |
| `References` ➕ | Core | — | Installer safety check: logs every unassigned Inspector reference by name | — | ✅ |
| `StringTable` ➕ | Core | Localization | One language's text as key → value pairs (ScriptableObject) | — | ✅ 2026-10-11 |
| `Localizer` ➕ ⭐ | Core | Localization | Lookup with fallback: current language → English → the key itself; reports missing keys once | — | ✅ 2026-10-11 |
| `LocalizationService` / `ILocalizationService` ➕ | Core | Localization | Loads the tables, remembers the chosen language on the device, raises `LanguageChanged` | `Localizer`, `StringTable` | ✅ 2026-10-11 |
| `SceneNames` | Data | — | Single source of scene names (now 8, with `Leaderboard` since v1.4) | — | ✅ 2026-10-25 |
| `TextKeys` ➕ | Data | — | Every text key used from code, plus the naming rules for item, category and achievement keys Since 4 Nov: the five full-bin keys (`bin.*`, `feedback.binFull`). Since D89: the contamination tag, check title and results, feedback, and the collection report's keys | — | ✅ 2026-10-25 · D89 ✅ 2026-12-03 |
| `WasteCategory` 🔁 | Data | Gameplay | Enum: Paper, PlasticMetal, Glass, General (was Organic, Inorganic, Scheduled) | — | ✅ 2026-10-11 |
| `WasteItemData` 🔁 | Data | Gameplay | One item: id (for its text keys), icon (the Blender render), 3D model (since v1.5, D48), category, `isTricky` | `WasteCategory` | ✅ 2026-10-29 |
| `LevelData` 🔁 | Data | Gameplay | Level number, bins in play, items, time limit, items at once, item lifetime and gap (D27), real-life setting (name key and background picture), fact key and source; since v1.6 how many skill check tokens appear, when and for how long (D56; set per level in the Sandbox) Since 4 Nov (D64): Bin Capacity (0 / 4 / 6 since D65; was 0 / 4 / 3). Since D89: Contaminate After (wrong sorts on one bin that contaminate it; 0 = off; 0/3/3) | `WasteItemData` | ✅ 2026-10-31 · D89 ✅ 2026-12-03 |
| `ScoringConfig` 🔁 | Data | Gameplay | Points by attempt (10 / 5 / 2), time bonus per second (1), star thresholds (90 / 70 / 50 %); since v1.6 the skill check reward (×1.2 … ×2 for 5 sorts; D56), mystery items (from Level 2, 1 in 8, +5; D52) and a rescued item's share (0.5; D54) | — | ✅ 2026-10-31 |
| `CategoryCatalog` 🔁 | Data | Gameplay | Per category: the bin colour, and since v1.5 its 3D model and still picture (D48); names and sentences are in the string tables Since 4 Nov (D64): optional dirty and full bin models (empty until the art exists) Since 2 Dec 2026 (D88): Bin Label Marker and Bin Label Stencil (the two label pictures for the 3D bin's front) and `BinLabel(style)`, instead of D67's Bin Logo | `WasteCategory` | ✅ 2026-10-29 |
| `AchievementCatalog` ➕ | Data | Achievements | Display order of the 10 achievement ids | — | ✅ 2026-10-11 |
| `RankConfig` ➕ | Data | Progress | Rank title tiers (minimum best stars → title key) and the most stars (9) (D38) | — | ✅ 2026-10-22 |
| `PersonalBests` / `LevelBest` / `PersonalBestResult` / `PersonalBestFormat` ➕ ⭐ | Model | Progress | Each level's best total and best stars, never lowered and kept separately; whether a result is a new best; the star total; the saved text format (D38) | `IPersonalBestStore` | ✅ 2026-10-22 |
| `IPersonalBestStore` / `PlayerPrefsPersonalBestStore` ➕ | Model | Progress | The bests in one PlayerPrefs value; cleared by Reset progress | `PersonalBestFormat` | ✅ 2026-10-22 |
| `RankTitle` ➕ | Model | Progress | The rank title (and its position) for a star total (D38) | `RankConfig` | ✅ 2026-10-22 |
| `WasteItemCatalog` ➕ | Data | Recycling Guide, Challenge | All 36 items in level order: the Guide's card order and Challenge mode's item pool | `WasteItemData` | ✅ 2026-10-11 |
| `ChallengeConfig` ➕ | Data | Challenge | Start time (60 s), +2 s and +10 points per first-try sort, 3 lives, the difficulty steps (D29), end-of-run facts; the combo (after 5, +15) and golden items (after 5 sorts, 1 in 12, × 2, +3 s; since v1.5 they last 60 % of the time, `goldenLifetimeFactor`) (D40); since v1.6 the skill check tokens (after 8 sorts, 1 in 4, 20 s apart, a limit, 5 s each) and reward (the multiplier table and sorts, +1 s per hit; D56), mystery items (after 5 sorts, 1 in 8, +1 s) and a rescued item's share (0.5) Since 4 Nov (D64): Bin Capacity (8 since D65; was 4) | — | ✅ 2026-10-31 |
| `AudioConfig` | Data | Audio | Every sound in the game, one slot each (36 since v1.6: 3 music, 33 effects, incl. the skill check token, hit, miss, done and perfect (D56), mystery, Freeze earned and used, rescue (D52–D54), and the combo and golden-item slots of D40 and the star, new-best and rank-up slots of D37) in five groups with tooltips (D35); filled with Kenney CC0 sounds and the MintoDog music, some left empty on purpose (D33) Since 4 Nov (D64): Bin Full and Bin Emptied. Since 2 Dec (D84): the Walkable town group, Town Tap (`drop_002`) and Town Tap Volume (0.45). Since D89: Bin Contaminated, Bin Cleaned (placeholders reused) | — | ✅ 2026-10-31 · D89 ⚠️ not listened to |
| `ScoreModel` | Model | Gameplay | Holds the level's items score; raises `Changed` | — | ✅ |
| `SortResult` ➕ | Model | Gameplay | Outcome of one drop: correct?, attempt number, points, show guide?; since v1.6 `MysteryBonus` (D52) and `Multiplier` (D56; `Perfect`, D51, was removed) | `WasteItemData` | ✅ 2026-10-31 |
| `LevelModel` ⭐ | Model | Gameplay | Shuffled order items appear in (`TakeNext`), points by attempt per item, guide rule (D7a), missed items (D27), completion (all sorted or missed), first-try accuracy, `GuideShown`, `AllFirstTry`. The drop counts and contamination rate were removed in v1.5 (D47). Since v1.6: `EndEarly` / `EndedEarly` (D49), `TryMakeMystery(item, roll)` and the mystery bonus (D52), a rescued item's half points and no first-try credit (D54), `ApplySkillReward` and the multiplier (D56). Since 3 Dec (D89): `ForfeitBatch(loss)` (a cleaned or left-contaminated bin's batch: its points off, never below 0; `ContaminatedBins`, `ItemsLost`, `PointsLost`) and `Mistakes` (wrong drops and real misses, each once, for the results' report) | `LevelData`, `ScoringConfig`, `ScoreModel`, `FieldItem` | ✅ 2026-10-31 · D89 ✅ 2026-12-03 (Play, from code) |
| `LevelTimer` ➕ ⭐ | Model | Gameplay | Countdown: tick, pause, stop, time-up (raised once), time bonus, m:ss display, extra time for Challenge mode (`AddSeconds`) | — | ✅ 2026-10-11 |
| `LevelResult` ➕ | Model | Gameplay | A finished level: items score, time bonus, total, stars, perfect?, guide shown?, time left, missed items (the drop counts went in v1.5, D47); since v1.6 `EndedEarly` (no time bonus, D49). Since D89: `ContaminationOn`, `ContaminatedBins`, `ItemsLost`, `PointsLost` | `LevelModel`, `LevelTimer`, `ScoringConfig` | ✅ 2026-10-31 · D89 ✅ 2026-12-03 |
| `BinContaminationState` ➕ | Model | Gameplay | (D89, 3 Dec 2026) Batch contamination of one bin: steps of dirt from wrong sorts up to `Limit` (0 = off), `IsContaminated`, `Dirt` 0–1, the batch (items and points sorted in since it was last emptied); `AddWrong`, `AddToBatch`, `BankBatch` (a full bin emptied: points safe, dirt kept), `Clean` → `BatchLoss`, `Soil` (the tutorial), `Reset`; with `BatchLoss` (items, points) | — | ✅ 2026-12-03 (10 unit tests; Play, from code) |
| `Contamination` ➕ | Model | Gameplay | Wrong drops ÷ all drops, and as a rounded percentage (M1) | — | ❌ Archived 2026-10-29 (D47), in `Archive/2026-10-29_contamination/` |
| `BinContamination` ➕ | Model | Gameplay | Each bin's own contamination rate, for the bin meters (D39) | `Contamination` | ❌ Archived 2026-10-29 (D47) |
| `LifetimeColour` ➕ ⭐ | Model | Gameplay | The timer outline's colour for the share of time an item has left: white above 55 %, yellow at 50 %, orange at 30 %, red from 15 %, blended between (D48); since 30 Oct the stops and colours come from `PlayFieldConfig` (`For(fraction, config)`) | — | ✅ 2026-10-30 |
| `ShuffleBag<T>` ➕ | Model | Gameplay | Hands out every item once per round in random order, never the same item twice in a row | — | ✅ 2026-10-11 |
| `ItemField` ➕ ⭐ | Model | Gameplay | The items on screen (D27): spawns one when there is room and the gap has passed, counts down each item's life (not while dragged), reports the ones that run out; since v1.6 `Frozen` (no countdown moves, D53) and `Return(item, lifetime)` for a rescued item (D54) | `FieldItem` | ✅ 2026-10-31 |
| `FieldItem` ➕ | Model | Gameplay | One item on screen: its data, lifetime, time left, wrong drops so far, held?, golden? (D40); since v1.5 the lifetime can be shortened inside the game assembly (a golden item); since v1.6 `IsMystery` (D52) and `Rescued` (D54) | `WasteItemData` | ✅ 2026-10-31 |
| `SkillCheck` ➕ ⭐ | Model | Gameplay | One skill check round: a needle sweeping from 12 o'clock and a green zone placed at random; `IsInZone`; the random roll is passed in, so it is tested. Was the Perfect drop on the bins (D51); since D56 run by `SkillCheckSeries` | — | ✅ 2026-10-31 |
| `SkillCheckSeries` / `SkillCheckSettings` ➕ ⭐ | Model | Gameplay | The skill check quick-time event (D56): 5 rounds, each faster with a smaller zone (eased from the first to the last), a press in the zone is a hit, outside or none is a miss; every round played, the hits counted; the zone always ends before 12 o'clock | `SkillCheck` | ✅ 2026-10-31 |
| `SkillTokenSchedule` ➕ | Model | Gameplay, Challenge | When a skill check token is due (D56): a level's count spread over its window (one random moment per part); Challenge after N sorts, by chance, a cooldown, a limit per run | — | ✅ 2026-10-31 |
| `SkillMultiplier` ➕ | Model | Gameplay, Challenge | The skill check reward (D56): the multiplier for a number of hits from a table, for the next sorts that earn points, rounded | — | ✅ 2026-10-31 |
| `FreezeCharge` ➕ | Model | Gameplay | The Freeze rules (D53): first-try sorts in a row charge it (up to a limit), `Use` starts it, `Tick` counts down on game time; since D57 `Progress` for the meter, `Off`, `Seconds` | — | ✅ 2026-10-31 |
| `SpawnPositions` ➕ ⭐ | Model | Gameplay | A random free spot for a new item: inside the area, outside the banner, away from other items | — | ✅ 2026-10-17 |
| `StreakCounter` ➕ | Model | Gameplay | First-try sorts in a row, for the streak message (D32) | — | ✅ 2026-10-17 |
| `StarRating` ⭐ | Model | Gameplay | First-try accuracy → 0–3 stars | `ScoringConfig` | ✅ |
| `GuideMessage` 🔁 ⭐ | Model | Gameplay | Builds the guide text in the current language: correct bin + bin's sentence + item hint | `ILocalizationService`, `TextKeys` | ✅ 2026-10-11 |
| `SkillTokenAppeared`, `SkillCheckRoundEnded`, `SkillCheckFinished`, `MysteryItemAppeared`, `FreezeCharged`, `FreezeUsed`, `ItemRescued` ➕ | Event | Gameplay | v1.6's messages, for their sounds (D52–D54, D56; `PerfectDropped`, D51, was removed) | — | ✅ 2026-10-31 |
| `PlayStarted`, `ItemSorted`, `ItemMissed`, `CountdownTicked`, `LevelCompleted` 🔁 | Event | Gameplay | EventBus messages; carry the attempt, tricky flag, item id and the `LevelResult`, so Audio, Achievements and the Recycling Guide can react without gameplay knowing about them. `ItemMissed` and `CountdownTicked` added 2026-10-17; `ItemAppeared`, `ItemPickedUp`, `ItemWarned`, `StreakReached`, `ClockLow`, `TimeUp` added 2026-10-18 for their sounds (D35); `ResultStarShown`, `PersonalBestShown`, `RankUpShown` added 2026-10-25 for the results reveal's sounds (D37) | — | ✅ 2026-10-25 |
| `AchievementIds` ➕ | Model | Achievements | The 10 ids | — | ✅ 2026-10-11 |
| `IAchievementStore` / `PlayerPrefsAchievementStore` ➕ | Model | Achievements | Unlocked ids saved on the device (through `PlayerPrefsIdSet`); `ResetAll` for Settings | — | ✅ 2026-10-11 |
| `AchievementTracker` ➕ ⭐ | Model | Achievements | All 10 unlock rules; listens to `PlayStarted`, `ItemSorted`, `ItemMissed` (breaks the streak), `LevelCompleted`, `GuideCardUnlocked`, `ChallengeFinished`; finished and 3-star levels kept by level number, so a retried level counts once (D34); since v1.6 an ended level (D49) unlocks no finish achievement | `IAchievementStore`, `EventBus` | ✅ 2026-10-31 |
| `DraggableItemView` ⭐ | View | Gameplay | The item (since 3 Nov also a soft shadow slot it hands the stage, and outline widths multiplied by the picture's `PixelScale`, D58): since v1.5 its spinning 3D model from the model stage (or the picture without one) and the timer outline (`SetTimeLeft`), no card, frame or blink (D48); drag (mouse or touch), name bubble on hover or tap (D31), glide back home, shrink into the bin, the missed-item note and flight (D32); the golden look: pulsing glow and sparkle (D40); since 30 Oct `SetSize` (Item Size, overhang), `SetOutlineStyle` and `SetTimeLeft(fraction, colour)`, pushed by the presenter from `PlayFieldConfig`; since v1.6 the mystery silhouette and `Reveal` (D52), and the rescue tap while a missed item holds and flies, `Rescue` (D54) | `UiTween`, `ModelStage`, `LifetimeColour` | ✅ 2026-10-31 |
| `BinView` ⭐ | View | Gameplay | Labelled bin: since v1.5 the 3D bin from the model stage, whose lid opens while an item is dragged over it and while one goes in (D48), or its still picture without one; reports which card was dropped, grows on hover, pulses when highlighted by the guide, shows "+10" / "Salah" / "Terlepas!" above itself with a bounce or shake (D30); with Reduce animations the text fades without rising (D37). The v1.4 meter was removed (D47); since 30 Oct its 3D size and lid timing come from the stage's `PlayFieldConfig`. The v1.6 Perfect drop ring and drag events (D51) were removed again on 31 Oct (D56). Since 3 Nov a soft shadow slot it hands the stage (D58) Since 4 Nov (D63) a red glow on a wrong drop and a green glow for the guide's hint (`ModelGlowView`), the flat highlight only without 3D; (D64) press and hold a full bin (`IPointerDownHandler`, `IPointerUpHandler`, `HoldCompleted`), the Full tag, hold ring and emptied sparkle, `SetVariants`, `ShowFill` (dirt tint or the dirty / full model), `PlayEmptied` Since 8 Nov (editor-first): a `rig` slot; `Setup` adopts the scene's saved rig (`ModelStage.AdoptRig`), renting a slot only if it is missing. Since 3 Dec (D89): `ShowContamination` (a grime tint with each wrong sort, one tag where contaminated wins over full, the hold on a contaminated bin), `BinFeedback.Lost` ("−N" in red) | `UiTween`, `ModelStage` | ✅ 2026-10-31; D67 (13 Nov 2026): the logo sticker (`Body/Logo`) and the name tag follow `PlayFieldConfig` → Bin logo and name (`ApplyLogoLayout`), seen in Edit Mode, ⚠️ not in Play; **D88 (2 Dec 2026): sticker, name tag and `ApplyLogoLayout` removed; `ApplyLabel` puts the Marker or Stencil picture on the 3D bin's label face (`<NAME>_Logo`) through a MaterialPropertyBlock, live from `PlayFieldConfig` → Bin Label Style**, ✅ 3 Dec 2026 (Play, Level 1, both looks) · D89 ✅ 2026-12-03 (Play, from code) · Crisp Bin Labels (fix of 3 Dec 2026): `ApplyLabel` also sets `_RecreoCrisp` on the label face, ✅ 2026-12-03 (Play, Levels 1 and 3, both looks) |
| `SkillRingView` ➕ | View | Gameplay | The skill check's ring in the overlay (D56): green zone (a radial-filled ring) and needle; draws only. (Until D56 it sat on each bin's lid, D51) | — | ✅ 2026-10-31 |
| `SkillTokenView` ➕ | View | Gameplay | The skill check token on the field (D56): a gold coin with a star, a ring that drains with its time, a gentle pulse on game time; reports the tap | — | ✅ 2026-10-31 |
| `SkillCheckPanelView` ➕ | View | Gameplay | The skill check overlay (D56): dim layer, title, ring, 5 round pips, hint, result; Space (Input System) or a pointer down anywhere is a press; pops in through `PopupPanel` (real time) Since 4 Nov (D64): `Open(rounds, title)` with an optional title (Title Label slot) (D68) `valueLabel` and `ShowValue`; the title shows only for a check that passes one (D64), so the "Skill check!" title is gone; compact chalkboard card. | `SkillRingView`, `PopupPanel` | ✅ 2026-10-31 |
| `ModelStage` / `ModelSlot` ➕ ⭐ | View (helper) | Gameplay | The off-screen 3D studio (D48): one orthographic camera and render texture per item and bin on the `Models3D` layer, drawn with the 3D renderer; rents and pools item slots, frames items for their spin and bins with the lid open, hides the bins' English title, spins items on game time (still with Reduce animations), finds the lid hinge; since 30 Oct every number it uses is in `PlayFieldConfig` (its own Inspector slot), read live; a pooled slot whose texture size no longer matches is replaced. Since 3 Nov (D58) it also applies `VisualEffectsConfig` every frame: toon shading (each model's URP Lit materials swapped for `Recreo/3D/Toon` copies, made once and kept; switched back live), studio lighting (its `BackLight` and the studio reflection cubemap, the scene's own reflection put back when off), sharper pictures (texture sizes × Picture Scale with mipmaps; `ModelSlot.PixelScale`) and the shader's global values. Since 4 Nov (D60): `ToonCopy` per toon style (a copy of the style's template; all properties for the Recreo styles, picture and colour for downloaded shaders; Recreo Toon for see-through materials a style can't draw; no ink on them), `AdoptRig` for permanent rigs, public `FrameBin` and `Bounds` for the rig tool, and rig render textures kept on destroy Since 4 Nov (D61): the global `_RecreoPixelSize` from the picked style's Pixel Size; (D64) `SwapModel`; (D65, evening) the texel globals `_RecreoItemTexel` / `_RecreoBinTexel` instead of Pixel Size × Picture Scale, `_RecreoPictureScale` per camera (`beginCameraRendering`, `cameraScales`) for the ink, `RefreshStyles()` and `KeepStyleValues` (template values kept in the copies) | URP (`UniversalAdditionalCameraData`), `UiTween`, `StudioReflection` | ✅ 2026-11-04 |
| `PlayFieldConfig` ➕ | Data | Gameplay, Challenge | The play field's look and feel in one asset (30 Oct): item size and overhang, spacing, warning time; the 3D items and bins; the timer outline and its colours; the lid; rendering; the clock's red time and the pause before the results; since v1.6 the skill check's rounds, timings and token look (D56), the mystery silhouette, Freeze and Rescue timings (D52–D54). Read while the game runs; tooltips, ranges, defaults = shipped values (`UNITY_ARCHITECTURE.md` §9) Since 4 Nov: Freeze meter look (D62), Bin feedback (D63) and Full bins (D64); (D65) Misses Fill Bins (off) Since 2 Dec 2026 (D88): `BinLabelStyle` (Marker Sticker, Stencil Spray) and Bin Label Style, instead of D67's Bin logo and name settings. Since D89: *Bin contamination* (Grime Color, Max Grime, Contaminated Glow Color and Strength). Since 3 Dec 2026 (a fix of D88): Crisp Bin Labels (on) | — | ✅ 2026-10-31 · D89 ✅ 2026-12-03 · Crisp Bin Labels ✅ 2026-12-03 (Play) |
| `VisualEffectsConfig` ➕ | Data | Gameplay, Challenge | (3 Nov 2026, D58) How the 3D items and bins look: the switches and values for toon shading, studio lighting, sharper pictures and soft shadows, with tooltips and ranges; `PictureScale`; holds the toon shader so builds include it. Shown in the Sandbox's Visual Effects tab, read live. Since D60 also the toon styles (`ToonStyle`: name, template, copy-all, texture and colour slots, see-through support) and `selectedStyle` Since 4 Nov (D61): each style's Pixel Size; Recreo Pixel Cel first and selected | — | ✅ 2026-11-03 |
| `ModelShadowView` ➕ | View | Gameplay | (D58) The soft shadow behind a 3D item or bin (`Body/Shadow` in `UI_ItemCard` and `UI_Bin`): follows the model `RawImage`'s texture, size and place with an offset; blur, strength and colour from the stage's `VisualEffectsConfig`, read every frame | `ModelStage` | ✅ 2026-11-03 |
| `StudioReflection` ➕ | View (helper, static) | Gameplay | (D58) The studio reflection made in code: `ColourFor(direction)` (ceiling, walls, floor, two soft boxes; pure maths, tested) and `Create()` (a 64 × 64 cubemap with mipmaps) | `VisualEffectsConfig` | ✅ 2026-11-03 |
| `Toon` (shader `Recreo/3D/Toon`) ➕ | Shader | Gameplay | (D58) Toon shading for the models: URP Lit's property names, banded light from every directional light, a crisp highlight, a rim, the studio reflection; keeps see-through blend settings; global values set by `ModelStage`; since 3 Dec 2026 the crisp-label mark (`_RecreoCrisp`: alpha 250/255 on an opaque surface) | — | ✅ 2026-11-03 · the mark ⚠️ not seen with this style |
| `SoftShadow` (shader `Recreo/UI/SoftShadow`) and `M_SoftShadow` ➕ | Shader | Gameplay | (D58) A blurred dark copy of a render texture's shape, for `ModelShadowView`; keeps the UI shader parts (masking, clipping, fades) | — | ✅ 2026-11-03 |
| `UiLookConfig` ➕ | Data | Menus | (3 Nov 2026, D59) How the menu screens look: the switches and values for soft UI and text shadows, the backdrop (vignette, gradient), the menu 3D bins and post-processing (with its Volume profile); registered as a service by `SystemsInstaller`; shown in the Sandbox's Menu Look tab, read live Since 4 Nov (D61): UI ink outlines | — | ✅ 2026-11-03 |
| `UiSoftShadow` / `UiShadowGeometry` ➕ | View helper / pure maths | Menus | (D59) A soft shadow under a UI element, added to the element's own mesh (a `BaseMeshEffect`), drawn by `Recreo/UI/Shadowed` as a soft rounded rectangle (sliced pictures) or a blurred copy (simple pictures); rebuilt only when a value changes; since D60 also in Edit Mode (`[ExecuteAlways]`, `UiLookSource`). The maths (shape, corner radius, texture coordinates, blur) is tested Since 4 Nov (D61): an ink ring too (marks 3 and 4 of `Recreo/UI/Shadowed`); on `UI_Button`, so every button | `UiLookConfig` (service) | ✅ 2026-11-03 |
| `UiTextShadow` ➕ | View helper | Menus | (D59) A soft shadow under a title through TextMeshPro's underlay Since 4 Nov (D61): the TMP outline (title ink) | `UiLookConfig` (service) | ✅ 2026-11-03 |
| `BackdropView` ➕ | View helper | Menus | (D59) The vignette and gradient over a menu's background, through `Recreo/UI/Backdrop` | `UiLookConfig` (service) | ✅ 2026-11-03 |
| `MenuPostView` ➕ | View helper | Menus | (D59) On a menu camera: switches its post-processing and the `PostVolume` from the config | `UiLookConfig` (service), URP | ✅ 2026-11-03 |
| `MenuBinView` ➕ | View | MainMenu | (D59) A decorative bin on the main menu: the live 3D bin (since D60 its permanent `ModelRig`, adopted by the stage; before, rented) or the still picture, its shadow, and `PopLid` | `ModelStage`, `ModelShadowView`, `UiTween` | ✅ 2026-11-03 |
| `MenuLookTool` ➕ | Editor tool | — | (D59) Recreo → Tools → Apply menu look to open scene (camera canvases, post-processing, Volume, backdrop, shadows; idempotent) and Add menu shadow to selected prefabs; since D60 it also saves the backdrop and shadow materials and the title-shadow presets, and Rebuild main menu bin rigs builds the permanent rigs Since 4 Nov (D61): Apply UI decor to open scene (play screens); title presets with an ink outline; (8 Nov) Recreo → Tools → Rebuild play field bin rigs (open scene) (`RebuildPlayBinRigs`), with the rig code shared as `BuildBinRig` and `RigTexture(prefix, …)`; (D66) Recreo → Tools → Rebuild diorama rigs (open scene) (`RebuildDioramaRigs`: material remap, rig, camera from the FBX, Sun, Volume, texture, post profile, the menu's picture, other cameras' culling masks; the Diorama3D layer and the diorama renderer made if missing); since 10 Nov (Iteration 28) the material kinds `DIO_Photo` and `DIO_Leaves`, the rig's spinning list from `Spin_*`, no shadows from `Photo_*`; since 13 Nov (Iteration 30) Recreo → Tools → Render bin still pictures (`RenderBinStills`: the four bin stills from the models, in the selected style; `ConfigureBinCamera` shared with the rigs); since 14 Nov (Iteration 37) the diorama rig takes the FBX camera named `DioramaCamera` (the menu FBX also carries four shot cameras) and saves every FBX camera off; since 14 Nov 2026 (Iteration 39, D69) *Rebuild diorama rigs* also builds the town in Recycling Guide, Achievements, Leaderboard and Settings (each at its own Blender camera) and, in all five menu scenes, the CinemachineBrain (Manual Update), a `Shot` CinemachineCamera under each Blender camera (the scene's own at priority 10), `MenuCameraMoves`, the CanvasGroups and the installer's Moves slot (`MenuShots`), and the screens' picture material (`EnsureScreenViewMaterial`); since Iteration 40 the menu screens' `Background` and town picture go on their own `BackgroundCanvas` behind the UI canvas (`EnsureBackgroundCanvas`, `MenuUiCanvas`), and *Apply menu look* gives that canvas no Backdrop; since Iteration 43 (D70) the menu scene only: `SetUpMenuScreens` (the `MenuScreens` root, `Screen_<Name>` per screen, CanvasGroups, every installer's Screens slot), Recreo → Tools → Menu screens → *Merge the four menu screens into MainMenu (one time)* and *Preview: <screen>*; the screens' picture material removed; since 21 Nov 2026 (D71 B2) the menu's rig draws to the screen: `StackMenuUiCamera` (Main Camera an Overlay in the town camera's stack), `MenuFallbacks` (the `Diorama` RawImage removed; Background, Ground and BinsDecor as fallbacks), `EnsureMenuDepthOfField` (added once to `DioramaPost_Menu`), `EnsureMenuCalmProfile` (`DioramaCalm_Menu`), the `CalmVolume`; *Preview* sets the calm weight Since 23 Nov 2026 (D72) also *Render item pictures (toon style)*: films the 36 item models once in the selected toon style and writes them over `Art/Items/Item_<id>.png` (the Recycling Guide's pictures), then `FullSpriteRect` (new, same day): sets each picture's sprite rectangle to the whole picture, keeping its name and ID, so no old crop cuts the new picture (needs the `Unity.2D.Sprite.Editor` reference, added to `Recreo.Editor.asmdef`). Since 2 Dec 2026 (D88): `BuildBinRig` no longer hides the model's label (its `hideLabel` flag removed) | — | ✅ 2026-11-03 (the 10 Nov additions: rigs rebuilt in Edit Mode, ⚠️ not seen in Play) |
| `UiShadowed`, `Backdrop` (shaders) ➕ | Shader | Menus | (D59) The shadow-capable UI material and the backdrop | — | ✅ 2026-11-03 |
| `ModelRig` ➕ | View | MainMenu, Gameplay, Challenge | (4 Nov 2026, D60) A permanent 3D model set-up in a scene (model, pivot, orthographic camera, a saved RenderTexture asset), visible in Edit Mode; the stage adopts it in Play. Draws itself once in Edit Mode, after a reload has settled and only with URP running; since 8 Nov 2026 also the play field's four bins (`ModelStage/BinRigs`, Gameplay and Challenge); since 8 Nov (D66) it draws again in Edit Mode when its saved texture has been released (saving assets did that) | — | ✅ 2026-11-04 |
| `DioramaRig` ➕ | View | MainMenu, Gameplay, RecyclingGuide, Achievements, Leaderboard, Settings | (8 Nov 2026, D66) One 3D diorama background, saved in the scene: its camera (off, drawn by hand Refresh Per Second times a second from `DioramaConfig`'s PC or Web/Android preset), Sun, Volume (bloom follows the preset) and saved texture; copies the tilt-shift and softening onto its picture's material copy; hides the picture and shows its fallback objects when dioramas are off; draws once in Edit Mode and again when its texture is released; since 10 Nov (Iteration 28) `Photo_*` panels: shown only when the diorama's look has a Picture, given the picture and its crop (`DioramaLook.PictureTiling`) through a property block (⚠️ not seen in Play); (Iteration 29) draws `RefreshFor` times a second (the kitchen twice as often); since 14 Nov 2026 (D69) **Brain** and **Motion** slots: on the menu screens it updates the Cinemachine brain every frame (`PlaceCamera`), draws every frame while `Moving`, and blurs and washes its picture by `Calm`; since 21 Nov 2026 (D71 B2) **Draws To Screen** and **Calm Volume** slots: the menu's camera stays on and draws the town to the screen every frame as a Base camera with the UI camera stacked on it, the Calm Volume's weight follows `Calm`, dioramas off = culling mask 0 (and its Volumes off); `PreviewCalm` (Edit Mode), `RenderPictureInto` (a picture without the UI) | `DioramaConfig`, URP (`UniversalAdditionalCameraData`, `Volume`, `Bloom`) | ✅ 2026-11-08 (B2: the menu over the live town seen in Play from code, 21 Nov 2026) |
| `DioramaMotion` ➕ | View | MainMenu, Gameplay, RecyclingGuide, Achievements, Leaderboard, Settings | (D66) The diorama's gentle life: `Sway_*` objects lean, `Drift_*` clouds drift, the camera sways a little; game time, still with Reduce animations; lists filled by the tool; since 10 Nov (Iteration 28) `Spin_*` objects (the kitchen's fan) turn round the vertical axis at Fan Speed (⚠️ not seen in Play); since 14 Nov 2026 (D69) `CameraFollowsBrain` and `SwayCamera()`: on the menu screens the sway is added after the Cinemachine brain has placed the camera | `DioramaConfig`, `UiTween` | ✅ 2026-11-08 |
| `MenuCameraMoves` / `IMenuMoves` / `MenuNavigation` ➕ | View / interface / static helper | MainMenu, RecyclingGuide, Achievements, Leaderboard, Settings | (14 Nov 2026, D69) The camera moves between the menu screens. `MenuCameraMoves` (on each scene's `Dioramas/Diorama_Menu`): five shots (scene name + CinemachineCamera), the scene's own (`home`), the brain, the rig, the canvas's CanvasGroup, `calmBackground`; `CanMoveTo` (moves on, dioramas on, Reduce animations off, a shot, not already moving), `MoveTo` (fade the UI and the calm out, raise the target shot's priority, wait for the brain's blend, then `arrived`), and on arrival in the next scene the UI and calm fade in (static `arrivingByMove`). `MenuNavigation.Go(scene, scenes, moves)`: a move with the scene loading in the background, or the usual fade. Used by `MainMenuController` (four icon buttons) and the four screens' Back buttons; since Iteration 41 the entrance after a move (`Appear`: waits for the slow first frames, then fades the UI in while each element rises or grows into place, staggered from the top, every frame's step capped) with its timing in `MenuEntrance` (static, tested by `MenuEntranceTests`); `ListStagger` waits until its screen is visible; since Iteration 42 *load first, fly after*: `MoveTo` only fades the UI out and hands over (static `flyFrom`); the next screen's `Awake` starts the camera at that screen's shot (priority 20) and `Arrive` flies it home after `Settle`, then `Appear`; **replaced on 14 Nov 2026 (Iteration 43, D70) by `MenuScreens`** and archived in `Archive/2026-11-14_menu_scenes/Scripts/` | `DioramaConfig`, `DioramaRig`, Cinemachine (`CinemachineBrain`, `CinemachineCamera`), `ISceneLoader`, `Ease`, `MotionPreference` | ✅ 2026-11-14 (all four moves and back, in Play from code; `MenuNavigationTests`) |
| `MenuScreens` (+ `MenuScreen`, `IMenuScreens`) ➕ | View / enum / interface | MainMenu | (14 Nov 2026, D70) The menu scene's five screens: one `Entry` per screen (root `Screen_<Name>`, its canvas's CanvasGroup, its CinemachineCamera); `Awake` starts on the main menu; `Show` → `Switch`: the next screen on (hidden), the shot priorities and the brain's blend, the current screen's `FadeOut` and switch-off, the wait for the flight, the next screen's `Appear` (the entrance, Iteration 41); instant with Reduce animations or moves off; static `IsCalm`, `Animates` (tested in `MenuScreensTests`) | `DioramaConfig`, `DioramaRig`, Cinemachine, `MenuEntrance`, `Ease`, `MotionPreference` | ✅ 2026-11-14 (every screen and back twice, in Play from code) |
| `DioramaConfig` ➕ | Data | MainMenu, Gameplay, the four menu screens | (D66) Dioramas on/off; the PC and Web/Android presets (refresh per second, bloom, shadows) and `PresetFor(platform, inEditor)`; since 14 Nov 2026 (Iteration 34) **Web And Android Use PC Look** (on: Web and Android get the PC preset; off: the light one); Preview Light Preset; motion; tilt-shift and softening (Sandbox → Visual Effects); since 10 Nov (Iteration 28) Fan Speed, and per diorama a Picture with Zoom and Offset and the crop maths `PictureTiling`; (Iteration 29) per diorama a Refresh Boost and `RefreshFor(diorama, preset)` (draws a second, at most 30); since 14 Nov 2026 (D69) *Menu camera moves*: Menu Camera Moves, Move Seconds, UI Fade Seconds, Screen Blur, Screen Wash, Screen Wash Colour; since 21 Nov 2026 (D71 B2) the tilt-shift and Screen Blur / Wash apply to the levels' pictures only (tooltips say so) | — | ✅ 2026-11-14 (`DioramaConfigTests`: the switch on by default and off) |
| `DioramaViewerWindow` ➕ | Editor tool | — | (13 Nov 2026) Recreo → Diorama Viewer (a toggle): a window that shows a diorama's FBX with its real light in its own preview scene (`PreviewRenderUtility`), a Game-type camera on the diorama renderer, the sun from `DioramaConfig`; orbit, pan and zoom; changes nothing in a scene or asset | `DioramaConfig`, URP | ✅ 2026-11-13 the lit picture seen (window capture); ⚠️ mouse controls not tried |
| `DioramaPictureExport` ➕ | Editor tool | — | (14 Nov 2026, Iteration 34) Recreo → Tools → Save diorama pictures (open scene): draws each switched-on `DioramaRig` of the open scene once and saves its texture as `Screenshots/Dioramas/<rig>.png` (outside Assets, ignored by Git), turned from the linear half-float texture into sRGB first. For UI mock-ups over the real background and the report's figures; changes no scene or asset; since 21 Nov 2026 (D71 B2) the menu's town, which has no texture any more, is drawn once into a Full HD texture (`DioramaRig.RenderPictureInto`) | — | ✅ 2026-11-14 (the menu picture saved and looked at) |
| `GuideScreenTool` ➕ | Editor tool | — | (23 Nov 2026, D72) Recreo → Tools → UI kit: *Recycling Guide: tabs, grid and pop-up (D72)* (restyles `UI_GuideCard`, builds the four tabs, resizes the grid, turns the side panel into the `DetailPopup` pop-up, removes the count line, wires `RecyclingGuideView`) and *Back buttons as icons (D72)* (every screen's Back button a 112 × 112 arrow button); safe to run again | `UiKitTool`, TextMeshPro | ✅ 2026-11-23 (ran twice; seen in Play) |
| `CardboardKitTool` ➕ | Editor tool | — | (23 Nov 2026, D72) Recreo → Tools → UI kit: *Apply the cardboard look (D72)* (every prefab and scene: each tinted box's role from its v1.8 colour, with the mockup's exceptions by name; Tiled boxes; Archivo and Saira; capital button labels cream or ink by their box; V's text colours; the views' run-time colours; a value only where it differs; reloads its assets after each scene switch), *Report what the cardboard look would change* (dry run), *Add HUD chips (Gameplay, Challenge)* (a kraft chip behind the score, timer and level labels, sized for the longest text) | `UiKitTool`, TextMeshPro | ✅ 2026-11-23 (ran; a second run changes nothing; screens seen in Play) |
| `UiKitTool` (+ `PixelUiImport`) ➕ | Editor tool | — | (since 23 Nov 2026, D72: *Create font assets* makes the Archivo Medium / Bold / ExtraBold and Saira Stencil One assets; *Put titles on cardboard* also does the Pause, Results and nickname headings, Saira in ink capitals with tighter plates; `PixelUiImport` has the cardboard borders 22/27/22/22, `Px_Paper`, bilinear filtering and full-rect meshes, point filtering only for the chalkboard) (14 Nov 2026, D68) Recreo → Tools → UI kit: *Create pixel font assets* (TextMeshPro SDF assets from the fonts in `Assets/ThirdParty/`, Pixelify Sans Bold linked as the Regular's weight 700), *Apply pixel UI to prefabs and scenes* (swaps the `PH_` sprites and LiberationSans for the kit everywhere, a value only where it differs), *Put titles on cardboard (all scenes)* (a `TitlePlate` that grows with the title; idle motion moves the plate), *Restyle the skill check overlay (chalkboard)*, *Add hearts to the Challenge HUD*, *Round Freeze buttons*. `PixelUiImport` gives every `Art/UI/Px_*.png` its import settings and 9-slice borders | — | ✅ 2026-11-14 (each command run once; results read back) |
| `Diorama` (shader `Recreo/3D/Diorama`) and `DioramaView` (shader `Recreo/UI/DioramaView`) ➕ | Shader | MainMenu, Gameplay | (D66) The diorama's toon shader (vertex colours, shadows, haze, wind, glow, unlit sky, DepthOnly and ShadowCaster passes) and the UI shader that shows its picture (tilt-shift from mipmaps, saturation, contrast, brightness, tint); since 10 Nov (Iteration 28) `Diorama` takes an optional picture (`_BaseMap`, white by default); since 14 Nov 2026 (D69) `DioramaView` has `_BlurMin` (blur everywhere) and `_Wash`/`_WashColor` (towards a light cream) for the four menu screens, with their saved material `M_DioramaView_Screen` | — | ✅ 2026-11-08 (the picture ⚠️ not seen) |
| `UiLookSource` ➕ | Helper (static) | Menus | (D60) Where the menu helpers get `UiLookConfig`: the service in Play, the asset through the Editor in Edit Mode | `Services`, `AssetDatabase` (Editor only) | ✅ 2026-11-04 |
| `ToonStylePopupDrawer` ➕ | Editor tool | — | (D60) Draws `selectedStyle` as a dropdown of the toon styles' names | — | ✅ 2026-11-04 |
| `ToonCelInk` (shader `Recreo/3D/Cel Ink`) ➕ | Shader | Gameplay, menus | (D60) Two-tone cel shading and an inverted-hull ink outline in pixels; URP Lit property names Since 4 Nov (D65): ink width × `_RecreoPictureScale`; since 10 Nov (Iteration 28) Ink Depth Push (`_InkDepthPush`): the ink sits behind the surface it outlines, which removes the black spots on thin shells; since 3 Dec 2026 the crisp-label mark (`_RecreoCrisp`) | — | ✅ 2026-11-04; the push ✅ 2026-11-10 in Edit Mode pictures, ⚠️ not seen in Play · the mark ✅ 2026-12-03 (Play) |
| `ToonPixelCel` (shader `Recreo/3D/Pixel Cel`) ➕ | Shader | Gameplay, menus | (4 Nov 2026, D61) The default toon style: three tones, colours posterized to a limited palette, a crisp rim and highlight, an inverted-hull ink outline in pixels; URP Lit property names Since D65: ink width × `_RecreoPictureScale`; Pixel Size 2; since 10 Nov (Iteration 28) Ink Depth Push, as in Cel Ink; since 3 Dec 2026 the crisp-label mark (`_RecreoCrisp`) | — | ✅ 2026-11-04 (tests; Play screenshots) · the mark ⚠️ not seen with this style |
| `PixelSample` (shader `Recreo/UI/PixelSample`) and `M_PixelSample` ➕ | Shader | Gameplay, MainMenu | (D61) A UI shader that samples a RawImage's picture in coarse pixels (`_RecreoPixelSize`, `tex2Dgrad`); on the bins' Model RawImages Since D65: blocks in normal-size bin texels (`_RecreoBinTexel`). Since 3 Dec 2026 a bin label marked by the toon shaders (alpha 250/255) is read smoothly, not in blocks | — | ✅ 2026-11-04 (Play screenshots) · crisp labels ✅ 2026-12-03 (Play) |
| `LiquidFill` (shader `Recreo/UI/Liquid Fill`) and `M_LiquidFill` ➕ | Shader | Gameplay, Challenge | (D62) Fills a sprite's shape from the bottom with a coloured liquid, a wave and a bright surface line | — | ⚠️ compiles; not seen |
| `ModelGlowView` ➕ | View | Gameplay, Challenge | (D63) A coloured, blurred copy of the 3D bin behind it (`Body/Glow`): `FlashWrong` (red, 0.55 s), `SetHint` (green pulse); real time; values from `PlayFieldConfig` → Bin feedback. Since D89: `SetContaminated`, a steady murky glow under the red flash and the hint | `ModelStage`, `SoftShadow` shader, `UiTween` | ⚠️ · D89 ✅ 2026-12-03 (Play; subtle) |
| `BinFill` ➕ ⭐ | Model | Gameplay, Challenge | (D64) How full one bin is: capacity (0 = off), count, `IsFull`, `Fullness`, `Add`, `Empty`, `Reset` | — | ✅ 2026-11-04 (`BinFillTests`) |
| `BinFillController` ➕ ⭐ | Controller | Gameplay, Challenge | (D64) Full bins for both modes: one `BinFill` per bin, refuses drops through `IsFull`, the hold → one-round skill check with the game paused, emptying on a hit; `BinFilled` / `BinEmptied` Since D65: `Reset` empties every bin; `AddMissed` (only with Misses Fill Bins on). Since 3 Dec (D89): batch contamination, one `BinContaminationState` per bin: `AddWrong`, `IsContaminated`, `Soil`, the hold cleans a contaminated bin first (one round, "Clean the bin!"), a hit cleans and empties it and raises `Cleaned` / `BinCleaned`; emptying a full bin banks its batch; `TakeContaminatedBatches` at the level's end | `BinView`, `SkillCheckSeries`, `SkillCheckPanelView`, `SkillCheckController`, `HudView`, `ILocalizationService`, `EventBus` | ✅ 2026-11-04 (Play, from code) · D89 ✅ 2026-12-03 (Play, from code) |
| `SandboxWindow` ➕ | Editor tool | — | Recreo → Sandbox (tuning): one window showing the Inspectors of `PlayFieldConfig`, `VisualEffectsConfig` (since 3 Nov, the Visual Effects tab, D58), `UiLookConfig` and its Volume profile (the Menu Look tab, D59), the three levels, `ChallengeConfig`, `ScoringConfig` and the item and bin prefabs; Save; Reset to defaults for `PlayFieldConfig` (assembly `Recreo.Editor`, never in a build); since 4 Nov (D65) *Selected style settings* at the top of Visual Effects (`DrawStyleSettings`: the picked style's Pixel Size and its template's shader values, live through `ModelStage.RefreshStyles`); (D66) `DioramaConfig` in the Visual Effects tab; since 10 Nov (Iteration 28) the *Kitchen: the picture in the frame* drop box above it (`DrawPictureDrop`, `ImportPhoto`: a Project texture or an image file from Windows, copied to `Art/Dioramas/Photos/`; ⚠️ not tried by hand); since 21 Nov 2026 (D71 B2) the Visual Effects tab also shows the main menu town's two Volume profiles (`DioramaPost_Menu` with its Depth of Field, `DioramaCalm_Menu`) | the tuning assets | ✅ 2026-11-04; since 28 Nov (D79) a **Town** tab: `TownConfig` (walking, camera, spots and the border fog) |
| `TownConfig`, `TownBorderFog`, `TownTool` ✏️ (Iteration 53) | Data / View / Editor tool | — | 28 Nov 2026 (D79): `TownConfig` → Border fog (Half Length 19, Near Edge 13.5, Fade 7, Strength, Blend Seconds); `TownBorderFog` → Config reads them every frame (its own fields only without a config); `TownTool`: spots at their floor's height, no cones or tape (any left are removed, `lockedMark` cleared), the walking area baked with a height mesh (`buildHeightMesh`), `DIO_Clear` without a shadow pass. Full write-up of the town scripts after the beta (GAME_SYSTEMS §10.14) |
| `TutorialLesson`, `TutorialConfig` ➕ | Data | Tutorial | (D81) One lesson: mechanic, bubble text keys, bins that arrive, items and their seconds, extras (mystery, token, ready Freeze, full bin, open door, slow missed flight), goal and count, clear field, tries, pointer. The config: the lessons in order and the feel (spawn gap, delay between lessons, bin arrival, slow motion, token seconds, full-bin capacity, door swing). Since D89: `TutorialMechanic.Contamination`, goals `BinContaminated` / `BinCleaned`, Soil Steps and Soil Bin | — | ✅ 2026-12-01 · D89 ✅ 2026-12-03 |
| `TutorialLessonSequence`, `TutorialStep` ➕ ⭐ | Model | Tutorial | (D81) Progress through the lessons: `Report(goal)`, `CanAdvance(itemsLeft)`, `Retry()` (true until the lesson's tries are used, then the lesson is passed), `Advance`, `Restart` | — | ✅ 2026-12-01 (`TutorialTests`) |
| `TutorialScoring` ➕ | Model | Tutorial | (D81) A level's points (attempts, rescued half, mystery bonus, skill multiplier) without a level's end; a wrong drop always asks for the guide; `Reset`. Since D89: `Forfeit(points)` for a cleaned bin's batch | `ScoringConfig`, `ScoreModel`, `SkillMultiplier` | ✅ 2026-12-01 (`TutorialTests`) · D89 ✅ 2026-12-03 |
| `ITutorialProgressStore` / `PlayerPrefsTutorialProgressStore` ➕ | Model | Tutorial | (D81) `tutorial.seen` (finished or skipped) and `tutorial.finished` in PlayerPrefs; `Mark(finished)`; cleared by Reset progress | — | ✅ 2026-12-01 |
| `TutorialCompleted`, `TutorialLessonStarted` ➕ | Event | Tutorial | (D81) The door was walked through (the achievement); a lesson started | — | ✅ 2026-12-01 |
| `TutorialController` ➕ ⭐ | Controller | Tutorial | (D81) Runs the lessons on the play field instead of `LevelFlowController` + `SortingController`: bins arriving, bubble and hand, items per lesson, the goals (sorts, wrong drop, miss, rescue, skill check, Freeze, emptied bin, Next, door), retries, slow motion for the rescue, the door, Skip / End Game, Restart. Since D89: the dirty-bin lessons: `Soil` at a lesson's start, a contaminated bin refuses drops, a soiled bin gets dirtier on a wrong drop, a clean takes the batch's points off | the play field's controllers and views, `JourneyRoute`, `ITutorialProgressStore` | ✅ 2026-12-01 (lessons 1–5 and 12 in Play; 6–11 ⚠️) · D89 ✅ 2026-12-03 (Play, from code) |
| `TutorialOverlayView` ➕ | View | Tutorial | (D81) `GameplayCanvas/Tutorial`: bubble (title, text, step, Next), Skip, the pointing hand (follows a target or demonstrates a drag; still with Reduce animations), the door button and its "Ke Bandar" sign | PrimeTween, `UiTween` | ✅ 2026-12-01 |
| `PracticeRoomView` ➕ | View | Tutorial | (D81) On the practice room's rig: `OpenDoor` (swing, drawing the room every frame), `CloseDoor`, `TryDoorwayRect` (the doorway on screen for the door button) | `DioramaRig` | ✅ 2026-12-01 |
| `BinRowMotion` ➕ | View | Gameplay (tutorial) | (D81) Bins arriving one by one: the new bin pops up from below while the others slide aside (layout off during the move); `ShowOnly`; PrimeTween | PrimeTween | ✅ 2026-12-01 |
| `TutorialTool` ➕ | Editor tool | Tutorial | (D81) Recreo → Tools → Tutorial → Build tutorial (Gameplay): lessons, config, strings, achievement, rigs (with the practice room), door wiring, overlay, bin row, HUD timer chip, installer slots; → Add tutorial button (HowToPlay). Since D89: lessons 12 "A dirty bin" and 13 "A contaminated bin", the door lesson moved to 14 (`Renamed`, `AssetDatabase.MoveAsset`) | `MenuLookTool`, `UiKitTool` | ✅ 2026-12-01 · D89 ✅ 2026-12-03 |
| `ContaminationTool` ➕ | Editor tool | Gameplay, Tutorial | (D89) Recreo → Tools → Contamination → Build (data, text, results card): the levels' Contaminate After 0/3/3, the two sound slots if empty, the strings in both tables, `UI_Bin`'s taller tag, `UI_ResultsPanel` → `Card/Report` (built and wired to `ResultsView`, saved inactive), then `TutorialTool.BuildLessons()`; re-runnable | `UiKitTool`, `TutorialTool` | ✅ 2026-12-03 |
| `CardboardKitTool.CardboardFreezeButtons` ✏️ (Iteration 60) | Editor tool | Gameplay, Challenge | Recreo → Tools → UI kit → Cardboard Freeze buttons: the Freeze button as the kit's kraft card (`Px_Card`), the liquid inside the cut line (`Px_FreezeTank`), an ink line snowflake, the ready glow (`Px_FreezeGlow`), the liquid/surface/glow colours in `PlayFieldConfig` and the icon colours in `HudView`; saves both scenes. Replaces `UiKitTool.RoundFreezeButtons` (D68) | `UiKitTool` | ✅ 2026-12-01 (seen in Play: ready state) |
| `CardboardKitTool.VersionLabel` ✏️ (Iteration 61) | Editor tool | MainMenu | Recreo → Tools → UI kit → Version label (MainMenu, open scene): `MainMenuView`'s version label as cream Saira Stencil One with an ink outline (the saved preset `SairaStencilOne SDF Version Outline.mat`, made or updated by `OutlinePreset`), bottom left; deletes an old `VersionChip` (D87) | `UiKitTool` | ✅ 2026-12-02 (seen in the Game view, Edit Mode) |
| `CreditsTool` ➕ (Iteration 62) | Editor tool | MainMenu | (D82) Recreo → Tools → Credits → Build credits (MainMenu, open scene): the credits text in both string tables (`Strings()`: 16 keys), the icon import (`Px_IconInfo` like `Px_IconGear`), `IconButtons/InfoButton` (a copy of `SettingsButton`; the row widened to five), `CreditsPanel` (a copy of `ModePanel` with a `ScrollRect` list: one heading and one body text per section, a slim scrollbar; saved off), `MainMenuView`'s four credits slots; saves the scene. Safe to run again. (Iteration 63) the fonts line names Permanent Marker (D83) | `UiKitTool` | ✅ 2026-12-02 (Play: opened, scrolled, closed) |
| `MenuLogoTool` ➕ (Iteration 63) | Editor tool | MainMenu | (D83) Recreo → Tools → UI kit → Main menu logo (MainMenu, open scene): makes `PermanentMarker SDF` the first time, restyles `TitlePlate` / `Title` in place (Permanent Marker 156 pt, ink; padding from the measured word so the plate is Figma's 866 × 252; −1.5°, scale 0.8; `UiSoftShadow`), remakes `Arrows`, `TapeLeft`, `TapeRight` (`Piece()`: corner anchors, ignored by the layout group); saves the scene. Safe to run again | `UiKitTool` (`MakeFont`, `LoadSprite`) | ✅ 2026-12-02 (Edit Mode and Play) |
| `TapRippleView` ➕ (Iteration 64) | View | MainMenu (walkable town) | (D84) One click ripple on the ground: `Play(ground)` (5 cm up, switched on, one PrimeTween value tween 0→1 over `seconds` on unscaled time, switched off at the end), `Hide()`, `Apply(t)` (the ring grows 0.3→1.05 m with an ease-out and fades from 45 %; four chevrons close in 0.85→0.25 m and fade from 60 %; tint #5DBB63 × alpha in a `MaterialPropertyBlock`), `ChevronRotation(i)`, `Playing`, `StartedAt` | PrimeTween | ✅ 2026-12-02 (Play, street tap) |
| `TapRipplePool` ➕ (Iteration 64) | View | MainMenu (`Town/TapRipples`) | (D84) The four saved ripples (`ripples` slot): `Play(ground)` returns at once with Reduce animations (`MotionPreference.Reduced`), else plays the first free ripple or restarts the oldest; `HideAll()`; `Count` | `TapRippleView`, `MotionPreference` | ✅ 2026-12-02 (street tap); ⚠️ Reduce animations, quick taps |
| `TownEvents` ➕ (Iteration 64) | Feature (message) | Town | (D84) `TownWalkStarted` (readonly struct, `Destination`): published by `TownController` when a tap has sent the player walking; heard by `GameAudio` | `EventBus` | ⚠️ the sound not heard |
| `TownPlayerView`, `TownController`, `TownInstaller` ✏️ (Iteration 64) | View / Controller / Installer | MainMenu (walkable town) | (D84) `TownPlayerView`: `event Action<Vector3> WalkStarted`, raised in `WalkTo` after `SetDestination` succeeds (the snapped point). `TownController`: optional `TapRipplePool ripples` argument after `path`; `OnWalkStarted` plays the ripple and publishes `TownWalkStarted`; unsubscribed in `Dispose`. `TownInstaller`: new slot Ripples, passed to the controller; `OnDisable` calls `HideAll` | `TapRipplePool`, `EventBus` | ✅ 2026-12-02 (street tap) |
| `TapRippleTool` ➕ (Iteration 64) | Editor tool | MainMenu | (D84) Recreo → Tools → Town → Build tap ripples (MainMenu, open scene): the two textures' import (Default, mipmaps, clamped, trilinear), the materials `TOWN_ClickRing` / `TOWN_ClickChevron` (`TownTool.UnlitMaterial`), the prefab `Prefabs/Town/Town_TapRipple` (root on Diorama3D with a `NavMeshModifier` ignoring the build, a ring and four chevron quads without colliders or shadows, saved at `Apply(0.5)`), the pool `Town/TapRipples` with `PoolSize` 4 inactive copies, `TownInstaller` → Ripples, `AudioConfig` → Town Tap = `drop_002`; saves the scene. Safe to run again | `TownTool` | ✅ 2026-12-02 (run from its menu; readback) |
| `TownTool` ✏️ (Iteration 64) | Editor tool | — | `UnlitMaterial` is now `internal` so `TapRippleTool` makes its materials the same way (no other change) | — | ✅ 2026-12-02 |
| `CursorConfig`, `CursorKind` ➕ (Iteration 65) | Data (ScriptableObject, enum) | — (`Data/Config/CursorConfig.asset`) | (D85) The five cursors: `CursorKind` (Default, Hover, Press, Grab, Drag); a `CursorLook` (picture, hotspot from the top-left) per kind; `UseInEditor` (show them in the Editor's Play Mode, on); `Get(kind)`; `Set(kind, texture, hotspot)` (Editor only, for `CursorTool`) | — | ✅ 2026-12-02 (readback, content test) |
| `CursorService`, `ICursorService`, `ICursorHint` ➕ (Iteration 65) | Service (MonoBehaviour on the Systems prefab) | every scene | (D85) Picks and shows a cursor each LateUpdate: the mouse button held → the pressed object's `HeldCursor`, else Press; over the interface → the top object's `ICursorHint.HoverCursor`, Hover over an interactable `Selectable`, else Default; otherwise the world hover (`SetWorldHover`, from the town), else Default. `Active` only on Windows and in the Editor (with Use In Editor); `Cursor.SetCursor` only when the choice changes; the system arrow back in `OnDisable` | `CursorConfig`, `Services`, `EventSystem`, Input System `Mouse` | ✅ 2026-12-02 (the choice read back in Play); ⚠️ the look on screen, the Windows build |
| `DraggableItemView` ✏️ (Iteration 65) | View | Gameplay, Challenge, Tutorial | (D85) Implements `ICursorHint`: `HoverCursor` is Grab while the item can be picked up and Hover while a missed item can be rescued; `HeldCursor` is Drag while it is held or carried. A missed item that can be rescued now catches the pointer (`blocksRaycasts` on in `VanishInto`) so the service can see it | `ICursorHint` | ✅ 2026-12-02 (Grab, Drag); ⚠️ the rescue arrow |
| `TownController`, `TownInstaller`, `TownSpotView` ✏️ (Iteration 65) | Controller / Installer / View | MainMenu (walkable town) | `TownSpotView`: a new `moreTapAreas` list (board, pole, marker) and `Owns(Collider)`; the pile's area is still switched off when the spot is clean. `TownController`: `SpotOf(collider)` finds the spot by any of its areas; `UpdateHover()` at the start of each Tick casts the tap ray from the mouse and reports Hover over a spot to the optional `ICursorService` argument (after `ripples`); `Dispose` clears it. `TownInstaller` passes the service from `Services` | `ICursorService`, `TownSpotView` | ✅ 2026-12-02 (Play: the walk behind the pile, the hover) |
| `TownTapAreaTool` ➕ (Iteration 65) | Editor tool | MainMenu | Recreo → Tools → Town → Fit spot tap areas (MainMenu, open scene). Per spot: removes the old box on the root; makes `TapArea_Pile` (a convex trigger mesh collider from `Mess`'s mesh, at its pose), `TapArea_SignBoard` (round the sign's vertices above 1.9 m, padded 6 cm, at least 0.3 m deep), `TapArea_SignPole` (a 0.3 m square in the middle of the sign's base plate, up to the board) and `Marker/TapArea` (0.6 × 1.05 × 0.35 m round the "!"), all triggers on Diorama3D; wires `tapArea` and `moreTapAreas`; saves the scene. `Fit(view)` is also called by `TownTool` | `TownSpotView` | ✅ 2026-12-02 |
| `CursorTool` ➕ (Iteration 65) | Editor tool | — (Systems prefab) | (D85) Recreo → Tools → UI kit → Cursor set (Systems prefab): imports the five pictures as Texture Type Cursor (readable, no mipmaps, uncompressed, point filter, clamped), fills `CursorConfig` with them and their hotspots, and adds `CursorService` to the Systems prefab's root with its config | `CursorConfig`, `CursorService` | ✅ 2026-12-02 |
| `TownTool` ✏️ (Iteration 65) | Editor tool | MainMenu | `BuildSpot` no longer puts one box on the spot's root; it calls `TownTapAreaTool.Fit` | `TownTapAreaTool` | ✅ 2026-12-02 |
| `SkyIslandInstaller` ➕ (Iteration 69) | Installer | MainMenu | (D86) On `MenuScreens/Screen_SkyIsland`: when the screen is switched on it sets the island's shot (`TutorialConfig` offset, aim, field of view, damping; `HandheldCamera.Apply`), opens the island (sun, wind) and builds `SkyIslandController`; disposes it when switched off; the wind follows the sound effects slider | `SkyIslandView`, `TownPlayerView`, `TownHudView`, `TutorialOverlayView`, `TutorialConfig`, `MenuScreens`, `DioramaConfig`, `Services` | 🧪 2026-12-03 (first build seen in Play) |
| `SkyIslandController` ➕ ⭐ (Iteration 69) | Controller | MainMenu | (D86) Plain C#: the island's two lessons through `TutorialLessonSequence` (walk twice; the door's card and Go inside), taps raycast against the ground and the door's trigger, the pointer's anchor, the green path, ripples and `TownWalkStarted`, the cursor over the door, Go inside (door swing, then `JourneyRoute.EnterTutorial(…, 2)` and Gameplay), Skip (How to Play, or the town with the tutorial marked seen) | `JourneyRoute`, `ISceneLoader`, `IMenuScreens`, `ILocalizationService`, `ITutorialProgressStore`, `ICursorService`, `TapRipplePool`, `TownPathView` | 🧪 2026-12-03 (lessons 1–2 seen; ⚠️ Go inside, Skips) |
| `SkyIslandView` ➕ (Iteration 69) | View | MainMenu | (D86) On `Dioramas/SkyIsland`: the places (start, spot to tap, door stand and target, door trigger), the door's swing (95°, `doorSign`), its own sun instead of the town's while shown, the wind's fade, the bobbing rocks (0.35 m, 6 s); `TryScreenPoint` | — | 🧪 2026-12-03 |
| `HandheldCamera` ➕ (Iteration 69) | View helper | MainMenu | (D86) Sets a walking shot's `CinemachineBasicMultiChannelPerlin` gains from `DioramaConfig` → Handheld camera, 0 with Reduce animations | `DioramaConfig`, `MotionPreference` | ⚠️ not judged in Play |
| `SkyIslandTool` ➕ (Iteration 69) | Editor tool | MainMenu | (D86) Recreo → Tools → Tutorial → Build sky island: places `Diorama_SkyIsland.fbx`, its materials and marks, the door trigger, sun, wind, player, NavMesh, screen, canvas, shot (with the noise) and wires them; also adds the noise to the town's shot; saves MainMenu | `SkyIslandView`, `SkyIslandInstaller`, NavMeshSurface | ✅ 2026-12-04 (rebuilt, saved) |
| `Water.shader` ➕ (Iteration 69) | Shader | MainMenu | (D86) Recreo/3D/Water: gradient-noise ripples, shallow-to-deep colour, sky reflection (Fresnel), sun glint, rim foam from the pond's vertex colours, the Diorama shader's haze | — | ✅ 2026-12-03 (the pond in Play) |
| `Diorama.shader` ✏️ (Iteration 69) | Shader | every diorama | (D86) A normal map (`_BumpMap`, `_NORMALMAP`) and a Cull setting (`_Cull`, Off = two-sided) | — | ✅ 2026-12-03 |
| `build_sky_island.py`, `sky_island_assets.py`, `run_sky_island.py` ➕ (Iteration 69) | Blender scripts | — | (D86) The island's layout, islands, bridge, tower, pond, pots and crate; the Poly Haven models thinned and placed, the trail, grass and lanterns; the headless build with attribute checks, QA, review shots and the FBX export | `dio_kit.py`, blender-asset-qa | ✅ 2026-12-04 |
| `build_player.py` ✏️ (Iteration 69) | Blender script | — | (D86) The player figure v3: lofts for the torso, limbs, straps and zips; superellipsoids for the shoes and backpack; one hair shell; exports `PH_Character_Player.fbx` | `dio_kit.py` | ✅ 2026-12-04 (renders, Scene view; ⚠️ walking in Play) |
| Changed for the sky island (D86) ✏️ | — | — | `TutorialConfig` (Sky Island Lessons, island camera, walk speed, arrive distance, door seconds, wind); `TutorialLesson` (`TutorialMechanic` Walk, SpotCard; goal Walked; pointers Floor, Door); `JourneyRoute` (`EnterSkyIsland`, `TakeOpenSkyIsland`, `SkyIslandFromHowToPlay`, `TutorialStepsBefore`); `MenuScreens` (`MenuScreen.SkyIsland`); `MainMenuController`/`Installer` (the first Journey and How to Play open the island); `HowToPlayController`; `TutorialController` (counts on from the island); `TutorialOverlayView` (works on a camera-drawn canvas); `TownInstaller` (the wobble); `DioramaConfig` (Handheld camera); `SceneLoader.FadeThrough`; `TextKeys` (Island*); `TutorialTool` (the island's lessons, How to Play step 6); `CreditsTool` (Poly Haven authors) | — | 🧪 2026-12-03 |
| `TutorialOverlayView` ✏️ (Iteration 60) | View | Tutorial | `hand` → `pointer` (`FormerlySerializedAs`), the cursor taps instead of bobbing; new `tapRing` pulsing at the tip | — | ✅ 2026-12-01 |
| Changed for the tutorial (D81) ✏️ | — | — | `ItemField.WaitsForMore`; `FreezeCharge.Grant`, `FreezeController.Grant`; `BinFillController.FillUp`; `ItemFieldPresenter.ViewOf`; `ItemLayerView.KeepClearToo`; `HudView` (`timerChip`, `SetTimerVisible`, `ScoreAnchor`, `FreezeAnchor`); `SceneryView` (`practiceDiorama`, `ShowPractice`); `DioramaRig.Camera`; `ItemSorted`/`ItemMissed.Practice`; `AchievementTracker` (ignores practice, `OnTutorialCompleted`); `RecyclingGuideTracker` (ignores practice); `AchievementIds.TutorialDone`; `JourneyRoute` (`EnterTutorial`, `InTutorial`, `TutorialFromHowToPlay`); `MainMenuController`/`Installer` (first Journey); `HowToPlayView`/`Controller`/`Installer` (tutorial button); `GameplayInstaller` (levels or tutorial); `SystemsInstaller`, `SettingsInstaller` (the store); `MenuLookTool` (the Practice rig); `dio_kit.export` (`Hinge_`, `Mark_`) | — | ✅ 2026-12-01 |
| `ItemOutline` (shader) and `M_ItemOutline` ➕ | Shader | Gameplay | The timer outline drawn by the item's RawImage: outline from the render's alpha, clockwise drain from 12 o'clock (`_Fill`), colour (`_OutlineColor`), a soft dark edge (D48); since v1.6 the mystery silhouette (`_Silhouette`, `_SilhouetteColor`, D52) Since 4 Nov (D61): samples the picture in coarse pixels (`_RecreoPixelSize`); since D65 in normal-size item texels (`_RecreoItemTexel`) | — | ✅ 2026-10-31 |
| `HudView` 🔁 | View | Gameplay | Score, level and setting name, countdown (warning colour), time-up message, pause button; receives ready-made text; since v1.4 the score counts up, the lives shake and flash red when one is lost (`ShowLifeLost`), and the clock pulses each second in its last 10 s (D37); since v1.6 the Freeze button with its countdown and the F key (`FreezeClicked`, D53), its meter ring (`ShowFreeze(FreezeMeter)`, D57), the skill check multiplier line (`ShowMultiplier`) and `SetPauseEnabled` (D56) Since 4 Nov (D62): the Freeze button's liquid (`_Fill`), ready halo, UIEffect shine and sparkle; `SetFreezeLook` (D68, 14 Nov 2026) Challenge's lives as hearts: `lifeHearts`, `heartFull`, `heartEmpty`, `heartPopScale`; `HasHearts`, `ShowLives(left)` (hides the level label); `ShowLifeLost` pops the emptied heart and shakes the row (without hearts: the label as before). | `UiTween`, Input System | ✅ 2026-10-31 |
| `FeedbackView` | View | Gameplay | Correct / Incorrect popup; closes itself after 1.5 s and raises `Hidden` | `UiTween` | ❌ Not used since 2026-10-17 (D30); kept, to be archived |
| `HintView` ➕ | View | Gameplay | Guide banner (right side since 2026-10-17) that stays up until that item is sorted or missed | — | ✅ |
| `ResultsView` 🔁 | View | Gameplay | Items score, time bonus, total, missed items (the contamination rate went in v1.5, D47), stars (can be hidden), fact, Menu / Retry Level (D34) / Next Level (in that order since D43); "Finish" after Level 3; reused for the end of a Challenge run (no Retry); pops in and out through `PopupPanel` (D37); the level's best, "New best!" and "Rank up!" badges that pop in beside the stars (D38); in Challenge the golden-items line (D40) and the leaderboard line (D41; `SetLeaderboardLine` since v1.6, D50); "Level Ended" as the title of an ended level (D49); the reveal (D37): the total counts up, the stars and badges pop in one by one (raising `StarShown`, `NewBestShown`, `RankUpShown`), the buttons fade in; a tap skips to the end. Since 3 Dec (D89): the collection report column (`Card/Report`, saved inactive): the verdict, up to 6 rows of mistakes or "+N more", the "no mistakes" line; the card moves left by Card Shift while it shows (levels only) | `PopupPanel`, `UiTween` | ✅ 2026-10-25 · D89 ✅ 2026-12-03 (Play) |
| `SceneryView` ➕ | View | Gameplay | The level's setting picture: fills the screen without stretching, under a light tint (M4) | — | ✅ 2026-10-11 |
| `Bins` ➕ | View helper | Gameplay | Gives every bin its name (current language), colour, 3D model and picture (v1.5); used by levels and Challenge mode Since 4 Nov (D64): also the dirty and full models (`SetVariants`) Since 2 Dec 2026 (D88): the two label pictures instead of the logo | `CategoryCatalog` | ✅ 2026-10-29 |
| `PauseView` | View | Gameplay | Resume / Restart / Settings (D42) / End Game (D49, was Menu; `endButton` keeps the old reference through `FormerlySerializedAs`); swaps to the settings card with the volume sliders and Back; pops in and out through `PopupPanel` (D37) | `PopupPanel` | ✅ 2026-10-31 |
| `AudioSettingsView` / `AudioSettingsController` ➕ | V / C | Common | The Music and Sound-effects sliders with their percentages (`UI_AudioSettings.prefab`), on the Settings screen and the pause card; a slider move sets the volume through `IAudioService` (D44) | `IAudioService`, `ILocalizationService` | ✅ 2026-10-22 |
| `ItemLayerView` ➕ | View | Gameplay | The area items appear in; creates the cards and hands them the model stage (v1.5); the spawn area and the keep-clear areas (the banner); since 30 Oct no item size of its own: `SpawnArea(size)` and `Blocked(size)` take Item Size from the presenter | `ModelStage` | ✅ 2026-10-30 |
| `StreakView` ➕ | View | Gameplay | "x3 berturut-turut!" for a moment (D32); "Kombo!" under it in Challenge while the combo is on (D40) | `UiTween` | ✅ 2026-10-24 |
| `CountdownView` ➕ | View | Gameplay | "3, 2, 1, Mula!" before a level or a run; game time, so pause stops it (D32); each step punches in from 140 % and the numbers fade out (D37) | `UiTween` | ✅ 2026-10-25 |
| `UiTween` | Common | — | Small coroutine animations, all through one `Run` routine with an easing curve and a game-time or real-time clock (D37): `Fade`, `ScaleTo`, `CountUp`, pop-in, glide, shake, pulse; real-time glide for overlays; with Reduce animations every tween jumps to its end and the pulses hold still (`Reduced`) | `Ease`, `MotionPreference` | ✅ 2026-10-25 |
| `ListStagger` ➕ | Common | — | Fades and slides a list's items in one after another when the screen opens (0.03 s apart, real time), after the layout has placed them; keeps each item's own alpha; nothing with Reduce animations (D37). On the Achievements, Recycling Guide and Leaderboard lists Since 8 Nov: each row/card prefab carries its `CanvasGroup`; the fallback that adds one warns in the Editor | `UiTween` | ✅ 2026-10-25 |
| `PopupPanel` ➕ | Common | — | Opens and closes a pop-up panel: fade in with the card growing from 90 % (OutBack, 0.25 s, real time); closing lets clicks through at once and is faster (D37). `SetOpen` is what views call | `UiTween`, `Ease` | ✅ 2026-10-22 |
| `UiClickSound` ➕ | Common | — | Publishes `UiClicked` so the Audio feature can play the click cue; on a `Button`, or since 2026-10-25 a `Toggle` (checkbox) | `EventBus` | ✅ 2026-10-25 |
| `LocalizedText` ➕ | Common | Localization | Fixed label text in the current language, refreshed live on language change | `ILocalizationService` | ✅ 2026-10-11 |
| `RotateDeviceOverlay` ➕ | Common | — | Shows "please turn your device to landscape" on portrait screens | — | ✅ 2026-10-11 |
| `HoverFeedback` ➕ | Common | — | Grows a button while the pointer is over it (real time, so it works while paused); can show a tooltip; resets when the button is hidden. On every button in the game (D25). Publishes `UiHovered` for the hover sound (D35). Since v1.4 a press squashes it to 95 % and the release springs back; `Pulse()` for the Play button; keeps its size with Reduce animations (D37) | `EventBus`, `UiTween` | ✅ 2026-10-25 |
| `IResettableProgress` / `PlayerPrefsIdSet` ➕ | Common | — | What Reset progress clears; a set of ids saved in one PlayerPrefs value, shared by the achievement and Recycling Guide stores | — | ✅ 2026-10-11 |
| `ScoreController` | Controller | Gameplay | Keeps the HUD score in step with `ScoreModel` (passes the number and its text, so the HUD can count up) | `ScoreModel`, `HudView`, `ILocalizationService` | ✅ 2026-10-25 |
| `SortingController` ⭐ | Controller | Gameplay | A level's rules on the item field: drop → `LevelModel.Sort` → accept or reject (with the guide); time out → miss; streak; raises `AllItemsDone` and, after the last animation, `LevelFinished`; `Abort` stops a level and clears its items for Restart (D42); since 30 Oct the pause before the results comes from `PlayFieldConfig` through the presenter (was 1.3 s in code). Rewritten in v1.6: `EndEarly` (D49), mystery items on spawn (D52), Freeze progress (D53), and the rescue window: a miss counts only when it lands (`OnMissed`, `OnRescued`, `CountMiss`, D54); the level's skill check tokens and reward (`OfferSkillCheck`, `OnSkillCompleted`, D56) Since 4 Nov (D64): full bins refuse drops before judging (`BinFillController.IsFull`, `ItemFieldPresenter.Refuse`); correct sorts fill bins (landed misses only with Misses Fill Bins on, D65). Since 3 Dec (D89): a contaminated bin refuses a drop before anything else; a wrong drop dirties the bin (`AddWrong`); a correct sort's points join the bin's batch; `OnBinCleaned` → `ForfeitBatch`; `ForfeitContaminated` at the level's end | `LevelModel`, `ItemField`, `ItemFieldPresenter`, `StreakView`, `FreezeController`, `SkillCheckController`, `SkillTokenSchedule` | ✅ 2026-10-31 · D89 ✅ 2026-12-03 (Play, from code) |
| `ItemFieldPresenter` ➕ | Controller | Gameplay | Shows an `ItemField` as cards, for the levels and Challenge mode: places new cards (with the item's model and picture), tracks card ↔ item, reports drops and misses, plays accept / reject / miss and the guide; feeds every card's timer outline each frame and closes the bin lids when a drag ends (v1.5, D48); publishes `ItemAppeared`, `ItemPickedUp`, `ItemWarned` for their sounds; `MarkGolden` and the points style (normal, bonus, golden) for Challenge (D40); since 30 Oct takes `PlayFieldConfig` (item size, spacing, warning time, outline style and colours, results delay); since v1.6 `FreeSpot` for the skill check token (D56; the Perfect drop check, D51, was removed), `MarkMystery` (D52), `SetFrozen` (D53), `ShowMissed` with rescue and landing callbacks and `Rescue` (D54) Since 4 Nov (D64): `Refuse` (the item goes home, the bin shows "Penuh!") | `ItemLayerView`, `BinView`, `HintView`, `SpawnPositions` | ✅ 2026-10-31 |
| `FreezeController` ➕ | Controller | Gameplay, Challenge | The Freeze power-up (D53): records each judged sort and miss, shows the HUD button and its meter (D57), uses a charge on click or F, holds the field and tints the outlines while it runs; reset each level or run Since 4 Nov (D62): passes the liquid's colours and the halo colour to the HUD | `FreezeCharge`, `HudView`, `ItemFieldPresenter`, `ItemField` | ✅ 2026-10-31 |
| `SkillCheckController` ➕ | Controller | Gameplay, Challenge | The skill check (D56): puts the token on a free spot and counts its life (game time); a tap pauses the game (`Time.timeScale` 0, pause button off), opens the overlay and runs the rounds on real time (at most 0.05 s a frame); raises `Completed(hits, rounds)` for the mode's reward; holds the result, then resumes; `Reset` at the end of a level or run (D68) `Multipliers` (the mode's table, set by the installer) and `ShowEarned`: the multiplier earned so far in the middle of the ring after each hit. | `SkillCheckSeries`, `SkillTokenView`, `SkillCheckPanelView`, `HudView`, `ItemFieldPresenter` | ✅ 2026-10-31 |
| `TimerController` ➕ | Controller | Gameplay | Ticks the level timer, updates the HUD only when the shown second changes, shows the time-up message (not in Challenge mode, where time-up ends the run); publishes `ClockLow` and `TimeUp` for their sounds; since 30 Oct the clock turns red at `PlayFieldConfig.ClockWarningSeconds` (was a constant 10) | `LevelTimer`, `HudView` | ✅ 2026-10-30 |
| `LevelFlowController` 🔁 | Controller | Gameplay | Sets up each level (bins, setting name and picture, HUD, timer), plays the 3-2-1, ticks the clock and the items only while the level runs, stops the timer when every item is done, builds the results (incl. missed items, the level's personal best and any rank-up, D38), publishes `PlayStarted` / `CountdownTicked` / `LevelCompleted`; `Restart` from the pause menu (D42); the final level's result marks Journey as finished, and Finish opens the nickname pop-up before the menu (D41); passes the total for the count-up and turns the results reveal's events into `ResultStarShown`, `PersonalBestShown`, `RankUpShown` (D37); since v1.6 `EndLevel` (End Game, D49: no best, rank-up or Journey mark; Finish after an ended Level 3 goes to the menu). Since D89: `AddReport` fills the results' collection report (the verdict where contamination is on; the mistakes, bin names in the bins' colours, "+N more") | `LevelModel`, `TimerController`, `SortingController`, `CountdownView`, `ResultsView`, `ISceneLoader`, `PersonalBests`, `RankConfig`, `IPlayerProfileStore`, `NicknamePrompt` | ✅ 2026-10-25 · D89 ✅ 2026-12-03 |
| `PauseController` | Controller | Gameplay | Pause freezes game time and the timer; Resume / Restart (raises `RestartRequested`, D42) / Settings card / End Game (resumes, then raises `EndRequested`, D49; since v1.6 it loads no scene); `Dispose` restores time | `HudView`, `PauseView` | ✅ 2026-10-31 |
| `GameplayInstaller` | Installer | Gameplay | Wires the Gameplay scene and forwards `Update` to the level flow (clock and items); connects Restart and (v1.6) End Game to the level flow and the pause card's sliders to the audio service; creates the nickname prompt (D41), the `FreezeController` (D53) and the `SkillCheckController` (D56; Skill Token and Skill Panel slots, and `Update` passes it real time); since 30 Oct a Play Field slot (`PlayFieldConfig`), passed to the timer and presenter Since 4 Nov (D64): makes the `BinFillController`, passes it real time (D68) hands `ScoringConfig.SkillMultipliers` to the skill check. | All of the above | ✅ 2026-10-31 |
| `MainMenuView` / `MainMenuController` / `MainMenuInstaller` | V / C / I | MainMenu | (Since D59 the installer also hands the four `MenuBinView`s their 3D models.) Play opens the mode choice, which pops in (Kembara → Gameplay, Cabaran → Challenge, X closes it; D37 since 2026-10-22); How to Play; icon buttons for Recycling Guide, Achievements, Leaderboard (D41) and Settings; Quit as an X (hidden in the web build); version label; since 14 Nov 2026 (D69) the installer has a **Moves** slot (`MenuCameraMoves`) and the four icon buttons go through `MenuNavigation.Go` (a camera move, or the fade); since Iteration 43 (D70) the four icon buttons call `IMenuScreens.Show` (the installer's slot is **Screens**); since Iteration 62 (D82) an "i" button opens the credits pop-up (view: `creditsButton`, `creditsPanel`, `creditsCloseButton`, `creditsScroll`, events `CreditsClicked` / `CreditsCloseClicked`, `ShowCredits(bool)`, which puts the list back at the top; controller: `OnCreditsClicked` / `OnCreditsCloseClicked`) | `ISceneLoader`, `ILocalizationService` | ✅ 2026-10-25; credits ✅ 2026-12-02 (Play) |
| `MenuIdleMotion` ➕ | View (motion) | MainMenu | (Since D59 a wiggling bin also pops its 3D lid, `MenuBinView.PopLid`.) The title floats, a decorative bin wiggles every 3–5 s, the Play button pulses every 4 s until pressed; real time; still with Reduce animations (D37) | `HoverFeedback`, `UiTween` | ✅ 2026-10-25 |
| `CategoryCardView` | View | HowToPlay | One example bin with its name and teaching sentence; since v1.5 the 3D bin's still picture | — | ✅ 2026-10-29 |
| `HowToPlayView` / `HowToPlayController` / `HowToPlayInstaller` | V / C / I | HowToPlay | Fills the 4 category cards in the current language (with the bin pictures since v1.5); Back | `ISceneLoader`, `ILocalizationService`, `CategoryCatalog` | ✅ 2026-10-29 |
| `AchievementsView` / `AchievementRowView` / `AchievementsController` / `AchievementsInstaller` ➕ | V / C / I | Achievements | Count, the rank title and best stars (D38), and one row per achievement, locked or unlocked; Back; since 14 Nov 2026 (D69) the installer has a **Moves** slot (`MenuCameraMoves`) and Back goes through `MenuNavigation.Go` (a camera move, or the fade); since Iteration 43 (D70) a panel of the MainMenu scene: the installer builds on `OnEnable` and disposes on `OnDisable`, Back calls `IMenuScreens.Show(MainMenu)`, the list is cleared before it is filled (Screens slot) | `IAchievementStore`, `AchievementCatalog`, `PersonalBests`, `RankConfig` | ✅ 2026-10-22 |
| `AchievementToastView` / `AchievementToastController` ➕ | V / C | Achievements | Queued "Achievement unlocked!" pop-ups that work on every screen and while paused; publishes `AchievementShown` as each one appears, for its sound | `ILocalizationService` | ✅ 2026-10-18 |
| `SettingsView` / `SettingsController` / `SettingsInstaller` ➕ | V / C / I | Settings | Language buttons, the sound sliders (D44), the Reduce animations checkbox (a `Toggle`, D37, `IMotionSettings`), Reset progress and Clear leaderboard (D41) sharing one confirmation that pops in (its question set from code); Reset clears every `IResettableProgress` (now including the personal bests and the player profile) and keeps the leaderboard; since 23 Nov 2026 (D72) `malayLabel` / `englishLabel` with `selectedLabelColor` (cream) and `unselectedLabelColor` (ink), swapped with the buttons' colours; Back; since 14 Nov 2026 (D69) the installer has a **Moves** slot (`MenuCameraMoves`) and Back goes through `MenuNavigation.Go` (a camera move, or the fade); since Iteration 43 (D70) a panel of the MainMenu scene: the installer builds on `OnEnable` and disposes on `OnDisable`, Back calls `IMenuScreens.Show(MainMenu)`, the list is cleared before it is filled (Screens slot) | `ILocalizationService`, `IAudioService`, the five resettable stores, `ILeaderboardStore` | ✅ 2026-10-25 |
| `SystemsInstaller` ➕ | Installer | Systems | Persistent prefab (since D59 also registers `UiLookConfig` as a service): registers the achievement, Recycling Guide, Challenge best-score and (since v1.4) personal-best, leaderboard and player-profile stores, attaches the achievement and Recycling Guide trackers, runs the toast queue | `WasteItemCatalog` | ✅ 2026-10-25 |
| `ChallengeModel` / `ChallengeSortResult` ➕ ⭐ | Model | Challenge | One run's rules: shuffled items, +10 and +2 s per first-try sort, a life lost per wrong drop or missed item, the guide at once, 0 points after a mistake, more items and shorter lifetimes every 5 sorts (M3, D29); the combo and golden items (`FirstTryRun`, `ComboActive`, `TryMakeGolden`, golden counts; D40); since v1.5 a golden item's lifetime × 0.6; since v1.6 `TryMakeMystery` and +1 s (D52), a rescued item's 5 points, no time, combo ended (D54), `ApplySkillReward` (the multiplier and +1 s per hit, D56) | `ShuffleBag`, `ChallengeConfig`, `ScoreModel`, `FieldItem` | ✅ 2026-10-31 |
| `IChallengeBestStore` / `PlayerPrefsChallengeBestStore` ➕ | Model | Challenge | Best score on the device; `Submit` says whether a score is a new best | — | ✅ 2026-10-11 |
| `ChallengeFinished` ➕ | Event | Challenge | Score and new-best flag, for achievements | — | ✅ 2026-10-11 |
| `ComboStarted`, `GoldenItemAppeared` ➕ | Event | Challenge | The combo turned on; a golden item appeared; for their sounds (D40) | — | ✅ 2026-10-24 |
| `ChallengeController` / `ChallengeInstaller` ➕ | C / I | Challenge | The run on the gameplay views: 3-2-1, the item field, drops and misses (the HUD's life-lost flash, D37), difficulty steps; ends on 0 lives or 0:00 after the last animation; end-of-run screen with the leaderboard line (D41) and the score counting up; Play Again; the installer connects the pause card's Restart to `Begin` (D42); since 30 Oct the pause before the end card comes from `PlayFieldConfig`, and the installer has a Play Field slot. Since v1.6: `EndNow` for End Game (D49); the nickname prompt over the end card for a player with no nickname, then the score entered (D50; a Nickname Panel slot); mystery items after the golden roll (D52); Freeze (D53); the rescue window, so a life is lost only when a missed item lands (D54); skill check tokens and the reward, with the installer's Skill Token and Skill Panel slots (D56) Since 4 Nov (D64): full bins as in the levels (capacity from `ChallengeConfig`); the installer makes the `BinFillController`; (D65) `AddMissed` for a landed miss (D68) `ShowLives` uses the HUD's hearts when it has them; the installer hands `ChallengeConfig.SkillMultipliers` to the skill check. | Challenge model, `ItemFieldPresenter`, gameplay views, `TimerController`, `LeaderboardSubmission`, `NicknamePrompt`, `FreezeController`, `SkillCheckController` | ✅ 2026-10-31 |
| `NicknameRules` ➕ | Model | Leaderboard | What counts as a nickname: 3–12 characters after trimming, letters, numbers and spaces only (D41) | — | ✅ 2026-10-25 |
| `LeaderboardModel` / `LeaderboardEntry` / `LeaderboardJson` ➕ ⭐ | Model | Leaderboard | The leaderboard rules: top 10, one row per nickname (case ignored, keeping its best), highest first, older first on a tie, 0 not entered; `Submit` returns the rank or 0; the entries written to and read from JSON (a damaged value reads as empty) (D41) | `NicknameRules` | ✅ 2026-10-25 |
| `LeaderboardSubmission` / `LeaderboardOutcome` ➕ | Model | Leaderboard | Offers a Challenge score to the leaderboard: needs Journey finished, then a nickname; saves a placed score; says which of the four end-card lines applies (D41) | `IPlayerProfileStore`, `ILeaderboardStore`, `LeaderboardModel` | ✅ 2026-10-25 |
| `ILeaderboardStore` / `PlayerPrefsLeaderboardStore` ➕ | Model | Leaderboard | The leaderboard as JSON in one PlayerPrefs value; **not** cleared by Reset progress, only by its own `Clear` (the developer's choice) (D41) | `LeaderboardJson` | ✅ 2026-10-25 |
| `IPlayerProfileStore` / `PlayerPrefsPlayerProfileStore` ➕ | Model | Leaderboard | The nickname and whether Journey has been finished on this device; cleared by Reset progress (D41) | `NicknameRules` | ✅ 2026-10-25 |
| `NicknamePanelView` / `NicknamePrompt` ➕ | V / C | Leaderboard | The nickname pop-up (`UI_NicknamePanel`): title, message, text box, rules, Save (off until valid) and Skip; the prompt fills in the saved nickname, saves the cleaned one and tells its caller whether it was saved. Used after Level 3 and, since v1.6, on the Challenge end card ("Join the leaderboard", D50); no longer on the Leaderboard screen | `IPlayerProfileStore`, `ILocalizationService`, `PopupPanel` | ✅ 2026-10-25 |
| `LeaderboardView` / `LeaderboardRowView` / `LeaderboardController` / `LeaderboardInstaller` ➕ | V / C / I | Leaderboard | The Leaderboard screen: up to 10 rows (`UI_LeaderboardRow`: rank circle in gold, silver or bronze for the top 3, nickname, score, date), the player's row highlighted, the empty state, Back (D41); Change nickname removed in v1.6 (D50); since 14 Nov 2026 (D69) the installer has a **Moves** slot (`MenuCameraMoves`) and Back goes through `MenuNavigation.Go` (a camera move, or the fade); since Iteration 43 (D70) a panel of the MainMenu scene: the installer builds on `OnEnable` and disposes on `OnDisable`, Back calls `IMenuScreens.Show(MainMenu)`, the list is cleared before it is filled (Screens slot) | `ILeaderboardStore`, `IPlayerProfileStore`, `ISceneLoader` | ✅ 2026-10-31 |
| `IRecyclingGuideStore` / `PlayerPrefsRecyclingGuideStore` ➕ | Model | Recycling Guide | Unlocked cards saved on the device (M2) | `PlayerPrefsIdSet` | ✅ 2026-10-11 |
| `RecyclingGuideTracker` / `GuideCardUnlocked` ➕ ⭐ | Model / Event | Recycling Guide | Unlocks an item's card on its first first-try sort, in a level or a Challenge run; publishes the new count | `EventBus` | ✅ 2026-10-11 |
| `GuideCardView` / `RecyclingGuideView` / `RecyclingGuideController` / `RecyclingGuideInstaller` ➕ | V / C / I | Recycling Guide | Grid of 36 cards (locked or unlocked) and the detail panel, which fades in on each pick (D37); Back; since 14 Nov 2026 (D69) the installer has a **Moves** slot (`MenuCameraMoves`) and Back goes through `MenuNavigation.Go` (a camera move, or the fade); since Iteration 43 (D70) a panel of the MainMenu scene: the installer builds on `OnEnable` and disposes on `OnDisable`, Back calls `IMenuScreens.Show(MainMenu)`, the list is cleared before it is filled (Screens slot) Since 23 Nov 2026 (D72): bin tabs (`ShowTab`, `TabClicked`; the controller opens on Paper and shows one bin at a time), the cards' entrance replayed on a tab change, a locked card as a blank circle and "?", and a pop-up card (`ShowDetail`, `CloseDetail`, `DetailClosed`) with the item's description (`item.<id>.desc`) and the developer's note (`item.<id>.note`); no count or pick line. | `WasteItemCatalog`, `CategoryCatalog`, `IRecyclingGuideStore` | ✅ 2026-10-25 |
| `GameAudio` | Feature | Audio | One `AudioConfig` slot per EventBus message: clicks, hover, items (appear, pick up, sort, guide, warning, miss, streak), countdown, clock low, time up, level complete, Challenge over or new record, achievement, Recycling Guide card, combo start and golden item (D40), the results reveal's star, new best and rank up (D37), and since v1.6 the skill check token, hit, miss, done and perfect (D56), mystery, Freeze earned and used, rescue (D52–D54); menu, gameplay and Challenge music Since 4 Nov: `BinFilled`, `BinEmptied`. Since 2 Dec (D84): `TownWalkStarted` → Town Tap at Town Tap Volume. Since D89: `BinContaminated`, `BinCleaned` sounds | `EventBus`, `AudioService`, `AudioConfig` | ✅ 2026-10-31 · D89 ⚠️ not listened to |
| Test classes ➕ | Tests | — | 294 Edit Mode test cases (see A10); `TestData` has in-memory versions of every store, the leaderboard and player profile included | — | ✅ 294/294 pass (2026-10-31) |

#### Script details

Each entry becomes one script figure and its explanatory paragraph.

##### `LevelModel` (Model, Gameplay) ⭐
- **Purpose:** All the rules of one level, in plain C# with no Unity scene objects, so it can be unit tested.
- **Since D89 (3 Dec 2026):** `ForfeitBatch(BatchLoss)` takes a contaminated bin's batch off the score (never below 0)
  and counts `ContaminatedBins`, `ItemsLost`, `PointsLost` for the results; `Mistakes` lists each item dropped in a
  wrong bin or let run out, once, in order (End Game's unsorted items are not in it). The dirt itself is not here: it
  belongs to the bins (`BinContaminationState`, below).
- **Key members:** `TakeNext()`; `Sort(FieldItem item, WasteCategory chosen)` → `SortResult`; `Miss(item)`;
  `IsComplete` (every item sorted or missed); `FirstTryAccuracy`.
- **Collaborates with:** `ScoreModel` (adds points), `ScoringConfig` (points per attempt), `FieldItem` (its wrong
  drops; several items are on screen at once, so each keeps its own count).
- **Excerpt for report:** `Sort` (correct → points for this item's attempt; wrong → the item goes back) and
  `ShouldGuide` (guide on the mistake that leaves only the correct bin: `wrongAttempts >= binCount - 1`).

##### `StarRating` (Model, Gameplay) ⭐
- **Purpose:** Table 3.2 star rule as one pure function.
- **Key members:** `Calculate(float accuracy, ScoringConfig config)` → 0–3.
- **Excerpt for report:** the whole function (four lines), to show the 90 / 70 / 50 % thresholds.

##### `GuideMessage` (Model, Gameplay) ⭐
- **Purpose:** Turns a mistake into a teaching moment (ARCS Confidence: learning requirements, §A9), in the current
  language.
- **Key members:** `Build(WasteItemData item, ILocalizationService text)`.
- **Excerpt for report:** the whole function: "Item ini dimasukkan ke tong **X**." + the bin's sentence + the
  item's hint when it has one.

##### `LevelTimer` (Model, Gameplay) ⭐
- **Purpose:** The level countdown and time bonus (D11) as plain C#, so every rule is unit tested.
- **Key members:** `Tick(seconds)`, `Pause()`, `Resume()`, `Stop()`, event `TimeRanOut` (raised once),
  `TimeBonus(pointsPerSecond)`, `Format(seconds)` → "m:ss".
- **Excerpt for report:** `Tick` and `TimeBonus` (no bonus once time is up; running out never ends the level).

##### `AchievementTracker` (Model, Achievements) ⭐
- **Purpose:** All 8 unlock rules (D12) in one class that only listens to gameplay events, so gameplay code
  never mentions achievements.
- **Key members:** `OnPlayStarted`, `OnItemSorted`, `OnLevelCompleted`, event `Unlocked`.
- **Excerpt for report:** `OnLevelCompleted`, which shows Perfect Level, Speed Sorter, No Hints, Recycling
  Champion and All Done together.

##### `Localizer` (Core) ⭐
- **Purpose:** Language lookup with a safe fallback (D13): Malay → English → the key itself.
- **Key members:** `Get`, `TryGet`, `Format`, `SetLanguage`, events `LanguageChanged` and `MissingKey`.
- **Excerpt for report:** `TryGet` and `Get`, to explain why a missing Malay string never shows a blank.

##### `DraggableItemView` (View, Gameplay) ⭐
- **Purpose:** Drag-and-drop (storyboard A1), the name bubble (D31), and since v1.5 the item's spinning 3D model with
  its timer outline (D48). Only moves and shows the item; never decides if a drop is right.
- **Key members:** `OnBeginDrag` / `OnDrag` / `OnEndDrag`, `OnPointerEnter` / `Exit` / `Click`, `UseStage(stage)`,
  `Show(name, model, picture)`, `SetTimeLeft(fraction)`, `ReturnHome()`, `AcceptInto(bin)`, `VanishInto(bin, note)`.
- **Excerpt for report:** `OnBeginDrag` (turns off its own raycast blocking so the bin underneath receives the drop)
  and `OnDrag` (moves with the pointer, corrected for screen scaling).

##### `BinView` (View, Gameplay) ⭐
- **Purpose:** The drop target. Reports `ItemDropped(this, card)`; grows on hover; pulses when the guide
  highlights it; shows the feedback above itself (D30); since v1.5 shows the 3D bin and opens its lid (D48).
- **Key members:** `Setup(name, colour, model, picture, markerLabel, stencilLabel)`, `SetLidOpen(open)`,
  `CloseLidIfIdle()`, `OnPointerEnter` / `OnPointerExit` / `OnDrop`, `ShowFeedback`, `SetHighlighted`; since D88
  `ApplyLabel(force)`, which puts the picked label picture on the 3D bin's label face with a MaterialPropertyBlock
  (since 3 Dec 2026 also `_RecreoCrisp`, so the pixel look draws the label smoothly: Crisp Bin Labels).
- **Excerpt for report:** `OnDrop`, to show that the view only reports and leaves the judging to the controller;
  `ShowFeedback` for the feedback that replaced the popup; `ApplyLid` (the hinge turned by a fraction of −110°).

##### `ModelStage` (View helper, Gameplay) ⭐
- **Purpose:** Shows live 3D models inside a 2D UI (D48): each model gets an orthographic camera that draws only the
  `Models3D` layer with the 3D renderer into a render texture, which a `RawImage` shows.
- **Key members:** `RentItem(prefab)` / `RentBin(prefab)` → `ModelSlot` (`Texture`, `Spinning`, `FindPart`);
  `Return(slot)`; `Update` (the spin); `FrameItem` / `FrameBin`.
- **Excerpt for report:** `CreateSlot` (camera, renderer index, culling mask, render texture) and `FrameItem` (the
  footprint radius, so a spinning item never leaves its picture).

##### `BinContaminationState` (Model, Gameplay) ➕
- **Purpose:** Batch contamination of one bin (D89): how many wrong sorts were dropped on it, whether that makes it
  contaminated, and what its batch (the items sorted into it since it was last emptied, and their points) would cost
  if it were cleaned. Plain C#, so it is unit tested.
- **Key members:** `Limit` (wrong sorts that contaminate it; 0 = off); `WrongSorts`; `IsContaminated`; `Dirt` (0 to 1,
  for the grime tint); `BatchItems`, `BatchPoints`; `AddWrong()` → true when this sort contaminated it; `AddToBatch(points)`;
  `BankBatch()` (a full bin emptied: the batch went to recycling, the dirt stays); `Clean()` → `BatchLoss` (the batch
  lost, the bin clean and empty); `Soil(steps, limit)` (the tutorial); `Reset(limit)`.
- **Collaborates with:** `BinFillController` (one per bin, beside `BinFill`), which reports a clean's `BatchLoss` to
  the mode; `LevelModel.ForfeitBatch` takes it off the score.
- **Design note:** not the v1.4 contamination meter (D39, removed in D47), which showed a share of wrong drops as a bar;
  this one has a consequence (a refused bin, lost points) and is shown on the bin itself.

##### `SortingController` (Controller, Gameplay) ⭐
- **Purpose:** The core play loop in code: the player's choice → the drop → feedback, plus v1.6's extras (mystery
  items, Freeze progress, the rescue window, the skill check tokens and their reward).
- **Key members:** `Begin(LevelModel)`, `Tick(seconds)`, `EndEarly()`, `OnDropped(item, bin)`, `OnMissed(item)`,
  `OnRescued(item)`, `CountMiss(item)`, `OfferSkillCheck()`, `OnSkillCompleted(hits, rounds)`, events `AllItemsDone`
  and `LevelFinished`.
- **Collaborates with:** `LevelModel`, `ItemField`, `ItemFieldPresenter`, `StreakView`; publishes `ItemSorted` and
  `ItemMissed`.
- **Excerpt for report:** `OnDropped`, the clearest single view of the game's core loop, and `OnMissed` with its
  two outcomes (rescued, or counted when it lands).

##### `SkillCheckSeries` and `SkillCheck` (Model, Gameplay) ⭐
- **Purpose:** The skill check quick-time event's rules (D56) in plain C#, so they are unit tested with a fixed roll:
  5 rounds, each harder, hits counted. `SkillCheck` is one round (the needle and the zone).
- **Key members:** `SkillCheckSeries.Begin()`, `Tick(seconds)`, `Press()`, `Difficulty(round)`, events
  `RoundStarted`, `RoundEnded`, `Completed`; `SkillCheck.Start(...)`, `IsInZone`.
- **Excerpt for report:** `Difficulty` (the straight-line easing from the first round to the last) and `IsInZone`,
  the one line that decides a hit: `(NeedleDegrees − ZoneStartDegrees + 360) % 360 <= ZoneDegrees`.

##### `LifetimeColour` (Model, Gameplay) ⭐
- **Purpose:** The timer outline's colour (D48) as one pure function, so the developer's colour rule is unit tested.
  (It replaces `Contamination` as a report figure; the contamination rate was removed in v1.5, D47.)
- **Key members:** `For(fractionLeft)`; the stops `WhiteUntil` 0.55, `YellowAt` 0.5, `OrangeAt` 0.3, `RedAt` 0.15.
- **Excerpt for report:** the whole function (five lines), next to the shader's drain test (`turn >= 1 - _Fill`).

##### `ChallengeModel` (Model, Challenge) ⭐
- **Purpose:** The rules of one Challenge run (M3), in plain C# so they are unit tested.
- **Key members:** `TakeNext()`, `Sort(FieldItem, WasteCategory)` → `ChallengeSortResult` (the `SortResult`, seconds
  added, lives left); `Miss(item)`; `MaxOnScreen`, `LifetimeSeconds` (the difficulty steps, D29); `LivesLeft`,
  `IsOutOfLives`, `FirstTryCount`, `MissedCount`; `TryMakeGolden(item)` (D40, a golden item's lifetime × 0.6 since v1.5).
- **Excerpt for report:** `Sort` (first try: +10 and +2 s; after a mistake: 0 points; wrong: a life lost and the
  guide at once) and the two difficulty properties.

##### `LeaderboardModel` (Model, Leaderboard) ⭐
- **Purpose:** The rules of the device-only Challenge leaderboard (D41), in plain C# so they are unit tested.
- **Key members:** `Submit(nickname, score, when)` → rank (1 = top) or 0; `RankOf(nickname)`; `Entries` (best first, at
  most `Capacity` = 10); `SameName(a, b)`. `LeaderboardJson.Write` / `Read` keep the entries in one PlayerPrefs value.
- **Collaborates with:** `LeaderboardSubmission.Enter`, which first checks that Journey is finished and a nickname is
  set, and saves the board only when the score placed.
- **Excerpt for report:** `Submit` (ignore 0; keep a nickname's best; add, sort by score, then date, then entry order;
  keep the top 10; return the new row's rank).

##### `RecyclingGuideTracker` (Model, Recycling Guide) ⭐
- **Purpose:** Unlocks Recycling Guide cards (M2) by listening to `ItemSorted`, so neither the levels nor
  Challenge mode know the Guide exists.
- **Key members:** `OnItemSorted`, `UnlockedCount`, `TotalCount`; publishes `GuideCardUnlocked`.
- **Excerpt for report:** `OnItemSorted` (first-try correct only; known items only; announce each card once).

##### `ItemField` (Model, Gameplay) ⭐
- **Purpose:** The items on screen (D27) as plain C#, so spawning, lifetimes and misses are unit tested without
  a scene.
- **Key members:** `Tick(seconds)`, `Remove(item)`, `SetHeld(item, held)`, `Stop()`; events `Spawned`, `Expired`;
  `MaxOnScreen`, `LifetimeSeconds`, `SpawnDelaySeconds` (changeable during play).
- **Collaborates with:** a `Func<WasteItemData>` that hands out the next item (`LevelModel.TakeNext` or
  `ChallengeModel.TakeNext`), so it doesn't know which mode it serves.
- **Excerpt for report:** `Tick` (count down every item not being dragged, expire the ones at 0, then spawn one
  if there is room and the gap has passed).

##### `SpawnPositions` (Model, Gameplay) ⭐
- **Purpose:** A random spot for a new item that avoids the guide banner and other items.
- **Key members:** `Pick(area, blocked, taken, minDistance, random)`.
- **Excerpt for report:** the whole function (random tries, skip blocked points, accept the first one far enough
  from the others, otherwise the farthest point found).

##### `ItemFieldPresenter` (Controller, Gameplay)
- **Purpose:** Shows an `ItemField` with item cards, for the levels and Challenge mode alike, and plays every
  result (accept, reject with the guide, the miss animation). It holds no rules.
- **Key members:** `Bind(field)`, `Tick()`, `Accept`, `Reject`, `ShowMissed`, `ClearAll`; events `Dropped`, `Missed`.
- **Excerpt for report:** `ShowMissed` (a missed item still teaches: it flies into its correct bin with a note).

##### `GameplayInstaller` (Installer, Gameplay)
- **Purpose:** Composition root: the only place that knows how the Gameplay scene fits together.
- **Excerpt for report:** `Start()`, to illustrate the loosely coupled architecture (models, controllers and views
  created and connected in one place).

##### `TutorialController` and `TutorialLessonSequence` (Controller / Model, Tutorial) ⭐
- **Purpose:** the tutorial level (D81): every mechanic taught in order, on the real play field, with each lesson a data
  asset, so a new mechanic is a new lesson rather than new code.
- **Key members:** `Begin`, `Tick`, `Restart`, `End`; `StartLesson` (bins arrive, bubble, extras, items), `Report(goal)`
  → `TryAdvance`, `CheckItemsGone` (retry or pass), `OpenDoor`, `Leave(finished)`. The model: `Report`, `CanAdvance`,
  `Retry`, `Advance`.
- **Excerpt for report:** `CheckItemsGone` with `TutorialLessonSequence.Retry` (a lesson starts again when its items are
  gone before the goal, and is passed after its tries, so no player gets stuck: ARCS Confidence, success
  opportunities).

##### `CreditsTool` (Editor tool, MainMenu) and the credits in `MainMenuView`
- **Purpose:** the credits (D82): the game names every third-party asset it uses, including the two CC BY 4.0 models
  whose licence requires it, behind an "i" button on the main menu. Built in the Editor and saved in the scene
  (editor-first), with every line in the string tables.
- **Key members:** `CreditsTool.Build()` (strings, icon import, `BuildInfoButton`, `BuildPanel` → `BuildList`, wiring,
  save), `Strings()` (the text in both languages), `Sections` (the order); `MainMenuView.ShowCredits(bool)`.
- **Excerpt for report:** `BuildList` (a `ScrollRect` with a masked viewport and a self-sizing content of localized
  texts) or `MainMenuView.ShowCredits` (the pop-up reused from the mode choice, the list reset to the top); the test
  `ContentTests.MainMenu_HasTheCredits_WithTheRequiredCcByCredits`, which guards the required credits.

##### `MenuLogoTool` (Editor tool, MainMenu)
- **Purpose:** the main menu logo (D83): rebuilds the saved title plate as the Figma logo (U's marker plate with V's
  arrows) in the Editor and saves the scene (editor-first: nothing about the logo happens at run time).
- **Key members:** `Build()` (the font asset, the word, the padding from `TMP_Text.GetPreferredValues`, the plate's
  tilt, scale and shadow, the pieces, save); `Piece()` (a corner-anchored Image outside the layout group); the
  constants (`PlateSize`, `FontSize`, `TextLift`, `Tilt`, `Scale`, `Tapes`, `ArrowsCentre`) in Figma's pixels.
- **Excerpt for report:** the padding worked out from the measured word, so the plate keeps the design's size whatever
  the font's line box.

##### `TapRippleView`, `TapRipplePool` and `TapRippleTool` (View / Editor tool, the walkable town)
- **Purpose:** the click ripple (D84): where a tap sends the player, a ring and four chevrons on the ground, so
  the player sees at once that the tap was understood (ARCS Confidence).
- **Key members:** `TapRippleView.Play(ground)`, `Apply(t)` (one number from 0 to 1 drives the ring's size, the
  chevrons' places and both fades), `ChevronRotation(i)`; `TapRipplePool.Play(ground)` (the Reduce animations check,
  then a free or the oldest ripple), `HideAll()`; `TownPlayerView.WalkStarted` → `TownController.OnWalkStarted` (the
  ripple and `TownWalkStarted`); `TapRippleTool.Build()` (textures, materials, prefab, pool, wiring, save).
- **Excerpt for report:** `TapRippleView.Apply` (a single value tween animating five parts through a
  `MaterialPropertyBlock`, no material copies) or the view → controller → EventBus → `GameAudio` path, which keeps
  sound out of the town's code.

##### `CursorService`, `CursorConfig` and `CursorTool` (Service / Data / Editor tool, every scene)
- **Purpose:** the kraft cursor set (D85): on Windows the mouse shows what a click will do (a button or a town spot,
  an item to pick up, an item being carried), in the kit's look (ARCS Confidence, with a little Attention).
- **Key members:** `CursorService.Choose()` (the three rules in order), `TopHit(screen)` (`EventSystem.RaycastAll`),
  `HoverOn(top)`, `Alive(hint)` (a destroyed object counts as none), `Show(kind)` (only on a change);
  `ICursorHint` (on `DraggableItemView`); `ICursorService.SetWorldHover` (from `TownController.UpdateHover`);
  `CursorConfig.Get(kind)`; `CursorTool.Build()`.
- **Excerpt for report:** `CursorService.Choose()`: one short list of rules covers the whole game, and objects that
  want their own cursor answer through an interface (`ICursorHint`), so the service knows nothing about items or the
  town.

##### `TownTapAreaTool` (Editor tool, the walkable town)
- **Purpose:** the fix for taps behind a litter pile (Iteration 65): each spot's tap areas follow the shapes that can
  be seen, so a tap on the paving behind a pile walks there.
- **Key members:** `Fit(view)`, `Hull(root, mess, mesh, layer)` (a convex trigger from the pile's mesh),
  `LocalBounds(root, filter, keep, out bounds)` (a box round chosen vertices in the spot's space), `Box(...)`;
  `TownSpotView.Owns(collider)`; `TownController.SpotOf(collider)`.
- **Excerpt for report:** `Hull` and its comment (a box's top corners stand above a heap's sloping sides and hide the
  ground behind it from the slanted camera; a convex mesh follows the slopes).

##### `SkyIslandInstaller`, `SkyIslandController` and `SkyIslandView` (Installer / Controller / View, the tutorial's sky island) ⭐
- **Purpose:** the tutorial's first two lessons on a walkable sky island (D86) before the practice room: tap-to-move,
  then a place's card and its Go inside button.
- **Key members:** `SkyIslandInstaller.OnEnable` / `OnDisable` / `ApplyCamera`; `SkyIslandController.Open`, `Tick`,
  `OnWalkStarted` (ripple, `TownWalkStarted`, the Walked goal), `OnArrived` (the card), `OnEnter` (door, then
  `GoInside`), `OnSkip`, `Point` / `MoveAnchor` (the pointer follows a world point); `SkyIslandView.Enter`, `Exit`,
  `OpenDoor`, `TryScreenPoint`, `EditorWire`.
- **Excerpt for report:** `OnSkip` (the two ways out) and `GoInside` (`route.EnterTutorial(FromHowToPlay,
  config.SkyIslandLessons.Count)`: the practice room counts on from the island).

##### `HandheldCamera` (View helper, the walking cameras)
- **Purpose:** the handheld wobble the developer asked for, on the island and in the walkable town, and its off switch
  for players who need a steady camera.
- **Key members:** `Apply(shot, config)`: amplitude and frequency gains from `DioramaConfig`, 0 with Reduce animations.

##### `SkyIslandTool` (Editor tool, MainMenu) and the Blender builders
- **Purpose:** the island authored as saved scene objects (editor-first): the tool places and wires what the Blender
  scripts export; `run_sky_island.py` builds the model headless so a crash can't take a live session down.
- **Key members:** `SkyIslandTool.Build()`; `run_sky_island.py` `attribute_problems()` (the check that stops a save
  with mesh attributes out of step); `build_player.py` `loft()`, `superellipsoid()`, `hair_shell()`.
- **Excerpt for report:** `attribute_problems()` and its comment (the cause of the autosave crash, defect 51).

### A5. Game flow → Report 4.3.2

The final flowchart is Figure 3.3 updated with the changes in A6 (How to Play branch, Menu return,
Pause). Redraw it once production is complete.

Flow as implemented and verified in Play Mode (2026-10-11):

- **Main menu (Malay by default, since 2026-10-17):** Main (Play) → "Pilih Mod": Kembara → Gameplay,
  Cabaran → Challenge, X → back to the menu. Cara Bermain (How to Play) → Back. Icons at the top right:
  ? (Recycling Guide) → Back; trophy (Achievements) → Back; podium (Leaderboard, since v1.4) → Back (Change nickname
  removed in v1.6, D50); gear (Settings) → language, sound sliders, Reset progress and Clear leaderboard
  (each with a confirmation) → Back. X at the bottom right (Quit) closes the Windows build (not shown in the web build).
- **Level start:** the setting (campus, kitchen, gotong-royong) with its picture, the bins for that level
  (2 / 3 / 4) and the timer (45 / 60 / 80 s) appear, then "3, 2, 1, Mula!" (since 2026-10-17).
- **Gameplay loop (since 2026-10-17, D27):** items appear at random spots, up to 2 / 3 / 4 at once → the player
  drags one to a bin → correct?
  - **Yes:** points for this item's attempt (+10 / +5 / +2) rise over the bin, which bounces; the item is gone.
  - **No:** "Salah" over the bin, which shakes; no points; the item goes back to its spot (with the guide on the
    mistake that leaves only the correct bin).
  - **Not sorted in time** (10 / 8 / 6 s; since v1.5 its outline drains and turns yellow, orange, red): the item
    shows its correct bin, flies into it, and is missed (no points, not right first time).
    Since v1.6 a tap on it while it flies rescues it (D54): it comes back for 3 s, earns half, and is missed for good
    if it runs out again; otherwise the miss counts when it lands.
  - **Since v1.6 (D52, D53, D56):** a gold skill check token appears once per level (by default, at a random point
    between 30 % and 70 % of the items); tapping it pauses the game for 5 skill check rounds (Space or tap in the green,
    each harder); the hits set a points multiplier for the next 5 sorts. From Level 2 some items appear as silhouettes
    (mystery items, +5 on a first try). Five first-try sorts in a row earn a Freeze (button or F: every item's
    countdown stops for 3 s; a ring around the button shows the progress, D57).
  - **Timer:** runs throughout, stops on pause. At 0:00 it shows "Masa tamat, teruskan!" and the level
    carries on with no time bonus.
- **End of level:** every item sorted or missed → the timer stops → results (items score + time bonus = total,
  missed items, stars, recycling fact) → Menu, Retry Level, or Next Level. After Level 3 (which
  marks Journey as finished): Finish → the nickname pop-up (Save or Skip) → main menu (since v1.4, D41).
- **Challenge:** "3, 2, 1, Mula!" → items appear as in the levels → correct first try: +10 and +2 s; wrong: a life
  lost, the guide shows, the item goes back (0 points if sorted later); missed: a life lost. Every 5 sorts, one
  more item at once and a shorter lifetime. The run ends at 0 lives or 0:00 → end screen (since v1.4 with the
  leaderboard line: the place, or how to join; since v1.6 a player who finished Journey but has no nickname is asked
  for one there, and the score is entered on Save, D50) → Play Again, or Menu. The v1.6 extras work the same in
  Challenge (skill check tokens after 8 sorts by chance, +1 s per hit as well as the multiplier; mystery +1 s) and a
  life is lost only when a missed item lands.
- **Recycling Guide:** cards unlock during levels and Challenge runs, on first-try correct sorts. On the
  screen: pick a card → its bin, reason and hint (or how to unlock it) → Back.
- **Achievements:** a toast appears on any screen when one unlocks.
- **Pause:** Resume, Restart, Settings (the sound sliders), or End Game (Restart and Settings since v1.4, D42; End
  Game since v1.6, D49, replacing Menu): a level ends with its results ("Level Ended", items left missed, no bonus,
  not a finish), a Challenge run ends as at 0:00; the end card then offers Menu, Retry or Next as usual.

| Item | Status |
|---|---|
| Final flowchart redrawn with A6 changes | ⬜ |

### A6. Design changes from Chapter 3 → Report 4.3.2 / 4.3.3

Record every place where the build differs from, or fills a gap in, the Chapter 3 design, with the reason.

**Baseline:** in rows 1–24, "Chapter 3 says" means the June 2026 proposal (`FYP_Report_version9_corrected.pdf`).
The overhauled report is complete: Chapter 1 v5.4, Chapter 2 v1.6 and Chapter 3 v1.3 (rewritten 11–19 October 2026).
It already describes the game as of v1.3 (rows 1–24 and decisions up to D35), as checked in Iteration 11
(`GAME_UPDATE_2026-10-19.md`). Where the game and the refined chapters differed, the game was changed to match (D36).
So Chapter 4 only needs to explain changes made **after** the overhaul. **Since 31 Oct 2026 the baseline is
`FYP_Report_v11_REFINED_v2.pdf`**, whose Chapter 3 describes the game as of v1.3 (items blink for their last 2 s, the
items and bins as 2D sprites rendered from 3D, pause offers resume or menu); every decision from D37 on is a
Chapter 4 design change. From now on, "Chapter 3 says" means the
refined Chapter 3 v1.3, and each new difference gets a row or decision here with its date. If the supervisor asks
for changes, the developer passes them on in a markdown file (like `GAME_UPDATE_2026-10-19.md`); record the changes
they cause here, and in `REPORT_CHANGES.md` if the report's text must change.

| # | Chapter 3 says | Implementation does | Reason | Date |
|---|---|---|---|---|
| 1 | Flowchart (Fig 3.3) moves to the next item after an error; Scene 5 says "Try again" | Wrong sort: error cue, no points, **retry the same item** (follows Scene 5) | Developer decision (D1): the player corrects their own mistake before moving on. Fig 3.3's "No" branch must loop back to "Player drags item" | 2026-10-07 |
| 2 | Flowchart has no How to Play branch | How to Play reachable from the main menu | Storyboard Scene 2 requires it | 2026-10-07 |
| 3 | Flowchart ends at "Next level? No → End" | Results screen's Menu button returns to the main menu | Storyboard Scene 6 has a Menu button | 2026-10-07 |
| 4 | Pause button (Scene 3, B1) has no pause screen | Pause panel with Resume and Menu | Needed for the pause button to function | 2026-10-07 |
| 5 | Scene 3 always shows three bins | ❌ **Retired 2026-10-11**, replaced by row 12 (D10). Was: Level 1 shows only the Organic and Inorganic bins; Levels 2–3 show all three | Matches Table 3.2 (Level 1 uses two categories); developer decision (D3) | 2026-10-07 |
| 6 | §1.4 defines inorganic as paper and plastic | ❌ **Retired 2026-10-11**, replaced by row 12 (D10). Was: inorganic also includes glass and metal | Covers common household items (cans, jars); developer decision (D5) | 2026-10-07 |
| 7 | Scene 5 shows only "Try again" | "Try again" first; on the mistake that leaves only the correct bin, a **guide message** names the correct bin and why, and the correct bin is highlighted. Rule: guide when `wrongAttempts >= binCount - 1`, so Level 1 (2 bins) on the 1st mistake, Level 2 (3 bins) on the 2nd, Level 3 (4 bins) on the 3rd (D7a) | Turns repeated mistakes into teaching (cognitive outcome) before the answer is forced by elimination; developer decision (D7, D7a) | 2026-10-07 |
| 8 | Table 3.2: +10 per correct sort; stars by accuracy | Points depend on the attempt: **+10** first try, **+5** second try, **+2** any later try. Stars use **first-try accuracy** (first-try correct ÷ items in level); thresholds unchanged (90/70/50%) | With retry, every item ends up correct, so a flat +10 would give everyone full marks. Reduced points still reward persistence, while stars measure real accuracy. Developer decision (D8). Values live in `ScoringConfig` | 2026-10-07 |
| 9 | Scene 2 shows example bins and items (G1) | The example item can be dragged (it glides back), with the caption "Try dragging me!"; each bin card shows its teaching sentence | Lets the player practise the drag before playing | 2026-10-07 |
| 10 | Scene 5 is one popup | The "Incorrect" popup (cross, "Try again" or "Here's a hint!") closes after 1.5 s, while the guide itself stays in a **Hint banner** beside the item until the item is sorted | Lets players read the guide at their own pace | 2026-10-07 |

| 11 | Target users: primary school children aged 7–9 (§1.4) | **Adults aged 18 and above**; beta testers are mainly university students | Supervisor-approved change of target audience (D9) | 2026-10-11 |
| 12 | Organic / inorganic / scheduled waste (§1.4, Chapter 2) | The **four common Malaysian recycling bins**: Paper (blue), Plastic & Metal (orange), Glass (brown), General Waste (neutral dark grey; no official colour is implied). Levels show 2 → 3 → 4 bins | Matches the bins players actually see in Malaysia (D10) | 2026-10-11 |
| 13 | Self-paced, no time pressure (§3.2.2) | **Per-level timer** 60 / 90 / 120 s; +1 point per full second left. At 0:00, "Masa tamat, teruskan!" and no bonus, but the level does not end. Stars unchanged | Adds challenge for adult players without ending the level on a mistake (D11) | 2026-10-11 |
| 14 | No achievements | **8 achievements** saved on the device; toast on unlock; Achievements screen; Reset progress in Settings | Supports motivation, the affective outcome (D12) | 2026-10-11 |
| 15 | English only (D4, 2026-10-07) | **Malay by default**, English selectable in Settings; the choice is saved on the device | Local audience (D13) | 2026-10-11 |
| 16 | No facts | One short Malaysian recycling **fact per level** on the results screen; its source is stored with it (Level 1: Ng et al., 2023; Level 2: MIDA, 2021; Level 3: Zainal, 2024) | Connects play to the report's context (D14); Level 2 source changed by D36 | 2026-10-11, 2026-10-22 |
| 17 | Scheduled waste category with 9 hazardous items | **Hazardous items removed**: none of the four bins is correct for them | Avoids teaching a wrong bin; listed as future work (D15) | 2026-10-11 |
| 18 | Windows desktop application (§1.4, §3.2.5) | ⬜ **Windows, Web and Android** from one Unity project. No native Apple build; iPhone, iPad and Mac users play the Web version in a browser. Windows done; Web and Android need their build modules | Reaches more players, and lets beta testers play from a link. Apple builds need a Mac, Xcode and a paid developer account (D16) | 2026-10-11 |
| 19 | Motivation of children; Smileyometer and Fun Toolkit; parental consent (§3.2.4) | **Motivation only**, measured with RIMMS (Loorbach et al., 2015; 12 items on Keller's ARCS dimensions, 5-point scale), and informed consent. The supervisor reviews it with the overhauled report | Supervisor: one evaluation objective keeps the questionnaire phase manageable (D17) | 2026-10-11 |
| 20 | Score, levels, stars and feedback are the only motivation features | ✅ Mechanics for adult players M1–M4 below, plus harder levels, built in v1.2; M5 deferred | Adults need more challenge and goals to stay motivated (D18) | 2026-10-11 |
| 21 | Canva graphics in a child-friendly style (Table 3.3, Table 3.5) | **AI-generated art** in a clean, flat style. Until then, generated placeholder shapes, and free-licensed photos (source and licence recorded in A8) as placeholder backgrounds and, from 2026-10-17 to 2026-10-29, item pictures (D33). 🔁 **Changed 2026-10-29 for the items and bins:** the developer's own Blender 3D models (D46), shown live in 3D in play (D48) | Faster to produce a consistent set of 36+ items; the AI tool is disclosed in the report (D19) | 2026-10-11, 2026-10-29 |
| 22 | One item at a time; the flowchart's loop is "show item → drag → feedback → next item" | Items **appear at random spots, several at once**, and **disappear** if not sorted in time (they blink first). A missed item counts as not right first time and is listed on the results; Challenge mode works the same, and a miss costs a life. Harder levels: more items at once, shorter lifetimes | Developer's request: more pace and attention for adult players (D27–D29) | 2026-10-17 |
| 23 | Scenes 4 and 5 are popups (Correct, Incorrect) | No popups: the points or "Salah" appear over the bin, which bounces or shakes; the guide banner stays on the right | With several items on screen, a popup would block play (D30) | 2026-10-17 |
| 24 | Items show a picture only | Hovering over an item (or tapping it) grows it and shows its name in a small bubble; a missed item shows its correct bin; a streak message; "3, 2, 1" before each level; sound effects | Developer's request and approved extras (D31, D32) | 2026-10-17 |
| 25 | (Refined Ch3 v1.3–v1.7) 2D item and bin graphics; items blink before they vanish; the item list with milk carton, aerosol can, receipt, broken mirror, broken ceramic plate, chip packet | Since v1.5: **live 3D items and bins** (the developer's Blender models): each item spins slowly and a white outline around it drains clockwise like a clock, turning yellow, orange and red (no card, no blink); the bin's lid opens while an item is dragged over it; six items replaced by source-backed ones | The developer's request after modelling every item and bin (D46, D48); the supervisor's content check (D45) | 2026-10-29 |
| 26 | (Ch3 asset design) The items and bins as they come from Blender | Since 3 Nov (v1.7 work): the 3D items and bins drawn with **toon shading, studio lighting, sharper pictures and a soft shadow**, each switchable in the Sandbox | Hides the low-poly look and makes the models read better against the background (D58) | 2026-11-03 |
| 27 | (Ch3 storyboard, every menu scene) Flat 2D menu screens | Since 3 Nov (v1.7 work): soft shadows under buttons, cards, rows and titles, a vignette and gradient over the background, live 3D bins on the main menu, and post-processing, each switchable in the Sandbox | Makes the placeholder menus look finished without changing their layout; works with any later art (D59) | 2026-11-03 |
| 28 | (Ch3 asset design) The 3D items and bins in one look | Since 4 Nov (v1.7 work): a choice of toon styles in a dropdown (Recreo Toon, Recreo Cel + Ink, Unity Toon Shader, NiloCat Toon Lit, DELTation Toon, None), three of them free third-party shaders | The developer wanted a more cartoonish look and to compare shaders (D60) | 2026-11-04 |
| 29 | (Ch3 asset design) Smooth 3D items and bins; flat UI | Since 4 Nov (v1.7 work): the default toon style is **Recreo Pixel Cel**, drawn in coarse, deliberate pixels with a limited palette and an ink outline, and the UI on every screen has matching ink outlines | The developer liked Cel + Ink and wanted a polished, consistent look on the whole game (D61) | 2026-11-04 |
| 30 | (Ch3 storyboard, gameplay scene) The Freeze button with a ring around it (D57) | Since 4 Nov: a round button that fills with icy liquid from the bottom and glows, shines and sparkles when ready | The developer's request (D62) | 2026-11-04 |
| 31 | (Ch3 storyboard, Incorrect feedback and the guide) A yellow highlight on the correct bin | Since 4 Nov: a red glow flashes on the wrong bin; the guide's hint is a soft green glow on the correct bin | The developer found the rectangle ugly (D63) | 2026-11-04 |
| 32 | (Ch3 flowchart, the sorting loop) Bins take any number of items | Since 4 Nov, in Levels 2–3 and Challenge: a bin fills after 4 / 6 / 8 sorted items (first 4 / 3 / 4, with misses counting; changed by D65 the same evening) and refuses drops until the player holds it and passes one skill check round | A new mechanic the developer asked for (D64, D65) | 2026-11-04 |
| 33 | (Ch3 asset design, storyboard backgrounds) 2D backgrounds (Canva/AI art) behind the menu and the levels | Since 8 Nov (v1.7 work): **3D diorama backgrounds**, detailed miniature scenes made in Blender, drawn live a few times a second with toon shading, bloom, haze, gentle motion and a tilt-shift blur; the main menu first, the levels next, Challenge plain | The developer wanted a more beautiful game that still runs well on Web and Android (D66) | 2026-11-08 |

Achievements (D12):

| Id | BM | EN | Unlocks when |
|---|---|---|---|
| `first_sort` | Langkah Pertama | First Sort | Any item sorted correctly |
| `perfect_level` | Sempurna | Perfect Level | A level finished with every item right on the first try |
| `speed_sorter` | Pantas | Speed Sorter | A level finished with at least half the time left |
| `streak_5` | Lima Berturut-turut | Five in a Row | 5 first-try correct sorts in a row |
| `tricky_master` | Mata Helang | Sharp Eye | 5 tricky items right on the first try in one play |
| `no_hints` | Tanpa Bantuan | No Hints Needed | Level 3 finished without the guide appearing |
| `three_stars_all` | Juara Kitar Semula | Recycling Champion | 3 stars on all three levels in one play |
| `finish_all` | Tamat | All Done | All three levels finished |

Mechanics for adult players (D18, confirmed by the developer 2026-10-11). The ARCS column says which part
of motivation each feature targets, so the report can justify it; the RIMMS questionnaire measures the
same four parts (D17). A = Attention, R = Relevance, C = Confidence, S = Satisfaction.

| Code | Mechanic | What the player sees | ARCS | Effort | Status |
|---|---|---|---|---|---|
| M1 | **Contamination rate** | Results screen: "Kadar pencemaran / Contamination rate: x %" = wrong drops ÷ all drops in the level, with a one-line explanation that one wrong item can spoil a whole load of recyclables | R, S | Low: the level already counts wrong attempts | ✅ v1.2; ❌ **removed in v1.5** (D47, 2026-10-29): it measured mistakes in the game, not real contamination |
| M2 | **Recycling Guide** ("Panduan Kitar Semula") | A menu screen of item cards. A card unlocks when that item is first sorted correctly, and shows the item, its bin, the reason and the hint. Saved on the device. New achievement "Panduan Lengkap / Guide Complete" for all cards | C, S | Low–medium: one screen, a saved set of item ids | ✅ v1.2; unlocks on a first-try sort (D21) |
| M3 | **Challenge mode** ("Mod Cabaran") | From the menu: endless sorting with all four bins and items from the whole pool; the run ends after 3 mistakes (wrong drops or, since 2026-10-17, missed items) or at 0:00; best score saved on the device. New achievement "Juara Cabaran / Challenge Champion" for a set score | A, S | Medium: a separate rule set reusing the sorting views | ✅ v1.2; rules in D22, D29 |
| M4 | **Real-life settings** | Each level takes place somewhere familiar, e.g. Level 1 home kitchen, Level 2 office or campus, Level 3 food court or pasar malam. A background per level, and items that fit the place | A, R | Low code; mostly art and choosing items | ✅ v1.2 with placeholder photos; settings in D20 |
| M5 | **Prepare before binning** | Some items need a step first (rinse a jar, empty a bottle, remove food) before they count as recyclable | R | High: new interactions and rules | Deferred ("ignore first"); future work (C3) |
| — | **Harder levels for adults** | Level 1 becomes a short tutorial; more look-alike items in Levels 2–3; tighter time limits. Exact values set from alpha playtesting | A, C | Low: data only | ✅ v1.2: 6 / 12 / 18 items, 45 / 60 / 80 s; since 2026-10-17 also 2 / 3 / 4 items at once and 10 / 8 / 6 s per item (D27) |

Kept features mapped the same way: drag-and-drop and the timer (A); Malaysian bins, Malay language and facts
(R); levels 2 → 3 → 4 bins, the guide and How to Play (C); points, stars, time bonus and achievements (S).

Considered and not planned: online leaderboards (accounts, personal data and a server, and they would
make beta sessions differ), CO₂ or "impact" statistics (hard to source reliably), quizzes (a second kind of
outcome, against the motivation-only evaluation).

Decided where Chapter 3 is silent:

| # | Decision | Date |
|---|---|---|
| D2 | Next Level is available whatever the star rating; after Level 3 the results screen offers Finish → main menu | 2026-10-07 |
| D4 → D13 | Game language: English (2026-10-07), replaced by Malay default with English in Settings (2026-10-11) | 2026-10-11 |
| D6 | Score is per level and resets at the start of each level | 2026-10-07 |
| — | An item dropped outside any bin snaps back to its start position, no penalty | 2026-10-07 |
| — | Item order is shuffled each play | 2026-10-07 |
| — | ~~Feedback popups close automatically after about 1.5 s~~ Replaced by D30 (no popups) | 2026-10-07 |
| — | Landscape, 1920×1080 reference resolution | 2026-10-07 |
| — | No level select; every session starts at Level 1. Saved on the device: achievements, the language, and (with M2, M3) the Recycling Guide cards and the Challenge best score | 2026-10-11 |
| — | Reset progress also clears the Recycling Guide cards and the Challenge best score (with M2, M3) | 2026-10-11 |
| — | Settings and Achievements are separate screens reachable from the main menu | 2026-10-11 |
| — | Canvas scaling "Expand": the whole 1920×1080 layout always fits the screen; portrait screens show a "rotate your device" prompt | 2026-10-11 |
| — | The web build has no Quit button (a game cannot close a browser tab) | 2026-10-11 |
| — | Reset progress asks for confirmation first | 2026-10-11 |
| — | The timer stops the moment the last item is sorted (since 2026-10-17: sorted or missed), so the last animation doesn't eat into the bonus | 2026-10-11 |
| — | Button labels shrink to fit one line (28–52 pt), for longer Malay labels | 2026-10-11 |
| D20 | Settings in this order: university campus (Paper, Plastic & Metal), home kitchen (+ Glass), gotong-royong community clean-up (+ General Waste). Planned as kitchen, office or campus, food court; reordered so each setting's items fit its bins (glass jars in the kitchen; food and dirty items at the clean-up). Items regrouped by setting; tricky items 0 / 3 / 7 | 2026-10-11 |
| D21 | A Recycling Guide card unlocks only on a first-try correct sort, not after the guide has given the answer. Cards are in level order, so a locked card's position does not give away its bin | 2026-10-11 |
| D22 | Challenge rules: 60 s to start; +10 points and +2 s per first-try sort; 3 lives; after a mistake the guide shows at once and the item must still be sorted, for 0 points; the run ends at 0 lives or 0:00; Juara Cabaran at 200 points | 2026-10-11 |
| D23 | Version numbers: v1.0 first prototype, v1.1 the 11 October changes, v1.2 the adult mechanics, v1.3 the 17 October changes (menu, lower bins, items that appear and disappear); shown bottom-left on the main menu, read from Player Settings (how to change it: `GAME_SYSTEMS.md` §10.6) | 2026-10-11, v1.3 on 2026-10-17; renumbered by D87 (2026-12-02): v1.x → v0.x |
| — | ~~Main menu buttons in two columns; Quit in the bottom-right corner~~ Replaced by D24 | 2026-10-11 |
| D24 | Main menu redesigned (developer's request): one Play button that opens a mode choice, **Kembara** (Journey; the three levels, named for travelling campus → kitchen → gotong-royong) or **Cabaran** (Challenge); How to Play under Play; Recycling Guide (?), Achievements and Settings as icons at the top right; Quit as an X at the bottom right | 2026-10-17 |
| D26 | No green ground strip in the play screens; bins anchored low so the bottom quarter of each can is off-screen; the bin's name sits on a white tag in the middle of the can until the final bin art (with its own logo at the centre) replaces it. 🔁 Since v1.5 the cans are the developer's 3D bins; their English title is hidden and the **tag stays**, on the label panel, in the player's language (the developer's choice, D48). 🔁 Since 10 Nov 2026 (bins v3, the developer's request) each bin also carries a picture logo above the tag, an image that can be swapped, and has a dirty and a full version for D64 | 2026-10-17, 2026-10-29, 2026-11-10 |
| D25 | Every button grows slightly under the pointer (on touch: while pressed). Icon-only buttons also show their name while hovered, so the ? is not mistaken for help | 2026-10-17 |
| D27 | Items appear at random free spots (never under the guide banner, spread out when there is room), several at once: 2 / 3 / 4 in Levels 1 / 2 / 3, with a 0.8 / 0.7 / 0.6 s gap. Each lasts 10 / 8 / 6 s and blinks red for its last 2 s (🔁 since v1.5 a draining timer outline instead, D48); dragging pauses its countdown. A wrong drop sends it back to its spot (D1 still applies while it lasts). An item not sorted in time is **missed for good**: no points, not right first time (it lowers the stars like a mistake), shown as "Terlepas: N" on the results, and **not** counted as contamination (nothing went into a wrong bin) | 2026-10-17 |
| D28 | The level clock and time bonus stay. A new item appears whenever there is room; the level ends when every item has been sorted or missed | 2026-10-17 |
| D29 | Challenge mode uses the same item field. A missed item costs a life. It starts with 2 items at once lasting 9 s; every 5 sorted items add one more (up to 5) and take 0.5 s off (down to 4 s); 0.7 s gap | 2026-10-17 |
| D30 | No Correct / Incorrect popup: "+10" (or +5, +2) rises over the bin as it bounces; "Salah" (in Challenge, "Nyawa tinggal: N") as it shakes; "Terlepas!" when a missed item lands. The guide banner moved to the right side | 2026-10-17 |
| D31 | Pointing at an item (or tapping it on a touch screen) grows it a little and fades in its name in a small bubble above it | 2026-10-17 |
| D32 | Extras approved by the developer: a missed item shows "Sepatutnya: [bin]" and flies into its correct bin; a streak message from 2 first-try sorts in a row (display only, no points); "3, 2, 1, Mula!" before each level and Challenge run (the clock waits); free sound effects | 2026-10-17 |
| D34 | Retry Level: every level's results card has "Ulang Tahap" (Retry Level) between Next and Menu; it restarts the same level from scratch (score 0, full clock, countdown, reshuffled items). It is not a new play, so "in one play" achievements carry on and count each level once, by its number. Challenge keeps its "Main Lagi" (Play Again) instead | 2026-10-18 |
| D35 | Every sound has its own slot in `AudioConfig` (22: menu, gameplay and Challenge music; click, hover; item appears, pick up, correct, wrong, guide, item warning, missed, streak; countdown, "go", clock low, time up, level complete, Challenge over, new record; achievement, Recycling Guide card). Slots may be left empty for silence | 2026-10-18 |
| D33 | Placeholder item pictures: free-licence photos from Wikimedia Commons (public domain, CC0, CC BY, CC BY-SA), cropped square, recorded in A8 until the AI art replaces them (🔁 replaced by the developer's Blender renders on 2026-10-29, D46; the photos are archived). Sound effects: Kenney's CC0 packs. Music still to choose | 2026-10-17 |
| D37 | **UI animation and polish** (v1.4, `GAME_UPDATE_2026-10-22.md` §2; ARCS: **Attention**). Short (0.15–0.35 s), eased animations that feel quick, never childish: scene fade, pop-up panels, button press, menu idle motion, countdown punch, score count-up, lives and timer feedback, an animated results card, list stagger, Recycling Guide cross-fade, and a Reduce animations setting (the developer's choice). Gameplay animations use game time (they freeze on pause); menus, panels and overlays use real time. All built (Iteration 12 steps 1 and 6). **Reduce animations** (the developer's choice): every UI tween jumps to its end, a scene change is a cut, idle motion and pulses stay still; information (points, red lives and clock, the blink) still shows and gameplay timings don't change; a skipped results reveal plays no star or badge sounds. New sounds for the results reveal (star, new best, rank up) | 2026-10-22, completed 2026-10-25 |
| D40 | **Challenge combo and golden item** (v1.4, `GAME_UPDATE_2026-10-22.md` §5; ARCS: **Attention, Satisfaction**). Challenge only, every number in `ChallengeConfig`. Combo: from 5 first-try sorts in a row, each further first-try sort scores +15 instead of +10 (time bonus unchanged); a wrong drop, a miss or a sort after a mistake ends it; "Combo!" shows with the streak. Golden item: after 5 sorts, a new item has a 1-in-12 chance of being golden (never two at once); first try double points (+20, +30 in a combo) and +3 s; mistakes cost one life as usual; the end card shows "Golden items: N of M". The base Challenge rules and Challenge Champion (200 points) don't change, so the achievement is easier to reach. 🔁 **Changed 2026-10-29 (the developer's request):** a golden item lasts 60 % of a normal item's time (`goldenLifetimeFactor`), because it is rare, so its timer outline drains faster | 2026-10-24, 2026-10-29 |
| D39 | ❌ **Removed in v1.5 (D47, 2026-10-29).** **Contamination meter on each bin** (v1.4, `GAME_UPDATE_2026-10-22.md` §4; ARCS: **Relevance**). Each bin shows its own contamination rate during play (wrong drops into it ÷ all drops into it) as a bar from green to red with the percentage, animated with the bin's bounce or shake, hidden until the first drop into it, and reset every level, retry, restart and Challenge run. Placed **above** the name tag rather than under it, because the bins' lower quarter is off-screen (D26) and under the tag is too close to the screen edge on a phone | 2026-10-24 |
| D38 | **Personal bests and rank titles** (v1.4, `GAME_UPDATE_2026-10-22.md` §3; ARCS: **Confidence, Satisfaction**). Each Journey level keeps its best total and best stars on the device; the results card shows "Best", a "New best!" badge and a "Rank up!" badge; ranks from the summed best stars (0–2 Recycling Rookie, 3–5 Smart Sorter, 6–8 Recycling Expert, 9 Waste Warrior; thresholds and titles in `RankConfig`); the Achievements screen shows the rank. A first finish with points counts as a new best. Reset progress clears the bests | 2026-10-22 |
| D41 | **Nickname and device-only Challenge leaderboard** (v1.4, `GAME_UPDATE_2026-10-22.md` §6; ARCS: **Satisfaction, Attention**). A player who has finished all three Journey levels on the device can choose a nickname (3–12 letters, numbers or spaces); the pop-up opens on Finish after every completed Journey and asks for a nickname, not a real name. Challenge scores then go on a top-10 leaderboard kept **only on the device** (no accounts, no network, no personal data): one row per nickname, highest first, older first on a tie. The end card shows the place, or how to join (finish Journey; or, a case the update doesn't cover, choose a nickname on the Leaderboard screen). New Leaderboard screen and main-menu icon. **Reset progress keeps the leaderboard** and clears the nickname and the Journey mark; a separate "Clear leaderboard" button in Settings empties it (the developer's choice, 22 Oct, so scores build up across testers on a shared beta laptop; this changes the update's §1 and §6). The online leaderboard stays future work (§C3) | 2026-10-25 |
| D42 | **Pause menu: Restart and Settings** (the developer's request, 22 Oct; not in the update). The pause card has Resume, Restart, Settings and Menu. Restart starts the level again from 0 with the countdown (not a new play, like Retry Level) or, in Challenge, a fresh run. Settings opens a small settings card over the paused game with the sound sliders; language and Reset progress stay on the Settings screen | 2026-10-22 |
| D43 | **Results buttons reordered** (the developer's request, 22 Oct): Menu, Retry Level, Next Level, so the button that moves on is on the right where players expect it (Challenge: Menu, Play Again) | 2026-10-22 |
| D44 | **Sound settings** (the developer's request, 22 Oct): Music and Sound-effects volume sliders (0–100 %) on the Settings screen and the pause menu's settings card; saved on the device; Reset progress keeps them, like the language | 2026-10-22 |
| D45 | **Six items replaced after the supervisor's content check** (`GAME_UPDATE_2026-10-24.md` §1, its "D42"), each named in a source: milk carton → plastic milk bottle (now Plastic & Metal), aerosol can → clear plastic fruit tray, receipt → used paper towel, broken mirror → dirty food container, broken ceramic plate → disposable diaper, chip packet → disposable plastic spoon and fork. Same levels and slots; tricky items stay 0 / 3 / 7 (the fruit tray is now tricky, the diaper isn't). Sources: Teh (2020), Luo et al. (2019), Razali et al. (2019). The Glass guide sentence no longer mentions mirrors and plates | 2026-10-24, built 2026-10-29 |
| D46 | **The items and bins are 3D models made in Blender 4.4.3** (the update's "D43", extended to the bins). 🔁 **Corrected 2026-10-31** (this row and earlier notes said the developer made every model): the **36 item models were generated with Claude's help through a Blender add-on and checked by the developer**; the **4 bins were modelled by the developer** (report v11 §3.2.2, p. 52). Rendered as 2D sprites for the item pictures (Recycling Guide, How to Play) and used as live 3D models in play (D48). Replaces the AI-generated images planned in D19 for the 36 items and the 4 bins; backgrounds, buttons and icons are still 2D. The placeholder item photos were removed (archived). The report's AI-use disclosure must cover the item models | 2026-10-24, built 2026-10-29, corrected 2026-10-31 |
| D47 | **Contamination rate removed** (the update's "D44"): the results line and its note, the Challenge end screen's line, and the v1.4 bin meters (D39), after the supervisor's review and the developer's decision. It measured mistakes in the game, not real contamination. The report (Chapters 1–3, 24 Oct) no longer mentions it. M1 and D39 removed | 2026-10-24, built 2026-10-29 |
| D48 | **Live 3D presentation** (the developer's request, 29 Oct; ARCS: **Attention**). Items and bins drawn live in 3D through render textures. Each item turns slowly (60° a second) while on screen, stops while dragged or paused, and stays still with Reduce animations. No card, frame or blink: a white **timer outline** follows the item's shape and drains clockwise from 12 o'clock like a fill bar (after Roblox's ProximityPrompt), white until about half the time is left, then yellow (50 %), orange (30 %), red (15 % to empty); it still drains with Reduce animations because it is information. A bin's **lid** opens while an item is dragged over it, closes when it leaves, and stays open a moment while an item goes in; the bins' English title is hidden and the game's name tag stays. Golden items keep their glow and sparkle (and last 60 % of the time, D40). Still pictures of the 3D bins on the main menu and in How to Play | 2026-10-29 |
| D49 | **End Game replaces Menu in the pause menu** (the developer's request, 31 Oct, after seeing results appear behind Menu; not reproduced, A10 defect 20). "Tamatkan Permainan" / "End Game". **Journey: results, not a finish** (the developer's choice): items not yet sorted count as missed, no time bonus, the card says "Level Ended" with Menu / Retry / Next; no personal best, rank-up, finish achievement or Journey mark, and an ended Level 3 asks for no nickname. **Challenge: like time running out**: the usual end card, and the best score, leaderboard and Challenge Champion count it. ARCS: Confidence (personal control) | 2026-10-31 |
| D50 | **Change nickname removed; the nickname asked on the Challenge end card** (the developer's request: the button only moved the highlight, old rows kept the old name). A player who finished Journey but has no nickname is asked ("Join the leaderboard") when a Challenge run with points ends; Save enters that run's score. Existing rows keep their names. Changes D41's "choose a nickname on the Leaderboard screen" | 2026-10-31 |
| D51 | ❌ **Replaced the same day by D56** (the developer, after playing it: players had no time for it, and the ring was small and hidden by the dragged item). **Perfect drop skill check** (the developer's idea, after Dead by Daylight; both modes; ARCS: Attention, Satisfaction). While an item is held over a bin (any bin, so it never gives the answer away), a ring on the lid shows a needle sweeping from 12 o'clock (one turn per 1.2 s, game time) and a 45° green zone placed at random. Letting go in the zone on the right bin: +3 points in a level, +2 s in Challenge, "Tepat!"; a wrong bin gets nothing extra and no penalty. The needle moves with Reduce animations (it is the mechanic). Chosen over a "bonus clock" ring (C3) | 2026-10-31 |
| D52 | **Mystery item** (the developer's choice from the brainstorm; both modes; ARCS: Attention, inquiry arousal). A new item may appear as a dark silhouette (from Level 2; in Challenge after 5 sorts; 1 in 8; one at a time; never golden) and reveals itself when pointed at, tapped or picked up. Sorted right on the first try: +5 points or +1 s | 2026-10-31 |
| D53 | **Freeze power-up** (the developer's choice; both modes; ARCS: Confidence, personal control; Satisfaction). 5 first-try sorts in a row earn a Freeze (at most 1 saved); a snowflake button under Pause (or F) stops every item's countdown for 3 s, outlines turning icy blue; the level clock and new items carry on | 2026-10-31 |
| D54 | **Rescue a missed item** (the developer's choice; both modes; ARCS: Confidence, success opportunities and personal control). While a missed item holds with its note and flies to its bin (1.1 s, game time, the same with Reduce animations), a tap brings it back for 3 s. It earns half its points (no time in Challenge), never counts as a first try, and a second miss is final. The miss, and in Challenge the life, count only when it lands | 2026-10-31 |
| D55 | **ARCS is the project's framework; the IPO model is dropped from the report** (the developer's decision, 31 Oct). Chapter 4 explains the features through Keller's ARCS model and its twelve subcategories (§A9), the same model the RIMMS questionnaire measures. The developer removes IPO from Chapters 1–3 (`REPORT_CHANGES.md` §8 lists where it appears) | 2026-10-31 |
| D56 | **Skill check quick-time event** (the developer's request after playing v1.6, 31 Oct; replaces D51; both modes; ARCS: Attention, Satisfaction). A gold token appears on the field; tapping it pauses the game (`Time.timeScale` 0, pause button off) for **5 skill check rounds**: Space or a tap/click while the needle is in the green, each round faster with a smaller zone (1.6 s / 70° to 0.8 s / 30°). All rounds are played and the hits counted (the developer's choice). Reward (the developer's choice): a points multiplier for the next 5 sorts that earn points, ×1.2 / 1.4 / 1.6 / 1.8 / 2 for 1–5 hits, and in Challenge +1 s per hit; 0 hits nothing. Sounds for the token, each hit and miss, and the result (a bigger one for 5/5). **When:** Journey once per level by default, at a random moment between 30 % and 70 % of its items; Challenge after 8 sorts, 1 in 4 per correct sort, at least 20 s apart (the developer's choice). Every number is in the Sandbox, and **each level's token count (0–5), window and token lifetime are set per level** (the developer's request) | 2026-10-31 |
| D57 | **Freeze meter** (the developer's request after playing v1.6; changes D53; ARCS: Confidence, personal control; Relevance, goal orientation). The snowflake button shows all through a level or run with a ring that fills one fifth per first-try sort (a mistake or miss empties it), greyed until full; full = bright, pulsing and usable; while a Freeze runs the ring drains over its 3 s | 2026-10-31 |
| D58 | **Visual effects for the 3D items and bins** (the developer's request, 3 Nov 2026, to hide the low-poly look; ARCS: **Attention**, perceptual arousal). Four effects, each with its own switch in the Sandbox (Visual Effects tab, `VisualEffectsConfig`), all on by default: **toon shading** (flat bands of light, a rim, a crisp highlight; the models' URP Lit materials are swapped at run time for copies on a toon shader), **studio lighting** (a back light and a soft studio reflection on shiny materials), **sharper pictures** (the 3D pictures drawn twice as big and scaled down) and **soft shadows** (a soft copy of each item's and bin's shape behind it). Effects on the models, not full-screen post-processing, because the models are drawn into render textures and the UI is drawn after post-processing. Screen-wide effects (background blur, vignette, colour grading) and particles wait for the final 2D art (§C3) | 2026-11-03 |
| D59 | **Menu look** (the developer's request, 3 Nov 2026; ARCS: **Attention**, perceptual arousal). On every menu screen (Main menu with the mode choice, How to Play, Recycling Guide, Achievements, Leaderboard, Settings), not in play: **soft UI shadows** (buttons, icon buttons, pop-up cards, list rows, Recycling Guide cards; text shadows on titles), a **backdrop** (vignette and gradient over the background, under the buttons), **live 3D bins** on the main menu with D58's effects (a lid pops when a bin wiggles) and **post-processing** (the menu canvases drawn by their camera; Color Adjustments and Bloom from a Volume profile). Each has its own switch in the Sandbox (Menu Look tab), and the profile's effects their own checkboxes; switches in the Sandbox only, not in the game's Settings (the developer's choice). Every effect reads the art that is there, so replacing the placeholders keeps them working; Recreo → Tools → Apply menu look to open scene sets up a rebuilt screen | 2026-11-03 |
| D60 | **Toon style dropdown, an Edit Mode-visible main menu, tidy folders** (the developer's request, 4 Nov 2026, from a Gemini-written prompt; ARCS: **Attention**, perceptual arousal). A **Selected Style** dropdown (Sandbox → Visual Effects) sets the toon style of every 3D item and bin in play and on the menu, live: Recreo Toon (default), **Recreo Cel + Ink** (new: two tones and an ink outline), **Unity Toon Shader** (Unity's package, Unity Companion License), **NiloCat Toon Lit** (MIT), **DELTation Toon** (MIT; no outline), None. Each style is a template material; see-through materials use Recreo Toon in styles that can't draw them. The main menu shows its real look in Edit Mode: its four 3D bins are **permanent rigs** with saved render textures (the toon style is applied in Play), and the backdrop, shadow and title materials and the version text are saved. The play field still creates its items at run time (they are spawned at random). Every asset in its folder: materials in Art/Materials, the profile in Art/PostProcessing, render textures in Art/RenderTextures, downloads in Assets/ThirdParty with their licences, the Blender working files in BlenderSource/ and retired items in Archive/ (both outside Assets) | 2026-11-04 |
| D61 | **Recreo Pixel Cel and UI ink** (the developer's request, 4 Nov 2026; ARCS: **Attention**, perceptual arousal). A new toon style, **Recreo Pixel Cel** (`Recreo/3D/Pixel Cel`), the new default: a refined Cel + Ink with three tones (light, mid, a coloured shade), colours posterized to a limited palette, a crisp rim and an ink outline, and an **intentional low-resolution look**: the 3D items' and bins' pictures are sampled in coarse square pixels (the style's Pixel Size, 4). Text and the UI stay sharp. The other styles stay in the dropdown. The UI on every screen gets **ink outlines** matching the models' (buttons, cards, titles; switchable in the Menu Look tab). No full-screen filter | 2026-11-04 |
| D62 | **Freeze liquid meter** (the developer's request, 4 Nov 2026; changes D57; ARCS: Confidence, personal control). The Freeze button is a circle that fills with icy liquid from the bottom as first-try sorts build up (the same 5-sort rule), with a gentle wave; when ready it glows, a shine sweeps across it and a sparkle plays once. Reduce animations keeps the fill and a steady glow only | 2026-11-04 |
| D63 | **Bin glows** (the developer's request, 4 Nov 2026; ARCS: Confidence, learning requirements). A wrong drop flashes a red glow around the bin it was dropped on; the guide's hint (after repeated mistakes) is a soft, pulsing green glow on the correct bin, replacing the yellow rectangle. The glow follows the 3D bin's shape | 2026-11-04 |
| D64 | **Full bins** (the developer's request, 4 Nov 2026; ARCS: **Attention**, variability; **Confidence**, personal control). In Levels 2 and 3 and in Challenge every item that goes into a bin (a correct sort, or a missed item flying in) fills it; after 4 / 3 / 4 items it is **full**, shows "Penuh! Tahan untuk kosongkan" and refuses drops (the item goes back with "Penuh!", with no attempt counted and no penalty). Holding the full bin (mouse or finger, 0.5 s) pauses the game for **one skill check round**: a hit empties it, a miss leaves it full and the player can hold it again. Level 1 has no full bins. Until the developer's dirty and full bin models exist, a bin is tinted towards a dirt colour as it fills; the models will be swapped in at half full and when full with no code change. **Changed the same evening by D65** (capacities 4 / 6 / 8, misses don't fill bins) | 2026-11-04 |
| D65 | **After the developer's first test of D61–D64** (4 Nov 2026, evening; ARCS: **Confidence**, personal control and fair challenge). (1) **Full bins:** only the player's sorted items fill a bin (a missed item no longer does; a Sandbox switch, Misses Fill Bins, turns it back on); the capacities are **Level 2 4, Level 3 6, Challenge 8** (Level 1 none), chosen from each level's items per bin so that about one bin per level has to be emptied (was 4 / 3 / 4); the bins are emptied when a level ends or restarts, so a level never shows the last one's full bins. (2) **The pixel look:** Pixel Cel's Pixel Size 2 (was 4, "too pixelated"); the blocks and the ink keep their size with Sharper pictures. (3) **Per-style settings:** the Sandbox's Visual Effects tab shows the picked style's Pixel Size and every value of its shader, live in Play | 2026-11-04 |
| D66 | **3D diorama backgrounds** (the developer's request, 8 Nov 2026; ARCS: **Attention**, perceptual arousal). The main menu and each level get a detailed 3D miniature scene (a diorama) behind the UI, built in Blender by Claude through the Blender MCP (the developer reviews): the menu a recycling corner in a Malaysian town; Level 1 a generic campus, Level 2 a home kitchen, Level 3 a gotong-royong clean-up; Challenge stays plain for now. Each is drawn live by its own camera but only 10 times a second (5 on Web and Android), with toon shading, shadows, haze, wind sway, glowing lamps with bloom and colour grading, and shown with a tilt-shift blur and softer colours so the items and bins stay in front. Web and Android got a lighter preset (no bloom, no shadows); **since 14 Nov 2026 they use the PC preset** (the developer: "Let the phone have the same setting as PC, I will test it if it stutter myself"), and the lighter preset stays as a switch (Sandbox → Visual Effects → `DioramaConfig` → Web And Android Use PC Look) in case a phone lags. Not too low-poly (the developer; later "more complex poly", so up to about 300k triangles). Each diorama has its own distance fog, tunable in the Sandbox, and no overlapping faces (the developer asked). The photos stay as the fallback. Built: the main menu (Iteration 24), the three levels (Iteration 25). Since 10 Nov (Iteration 28): the kitchen's ceiling fan spins (Fan Speed in the Sandbox) and its picture frame shows any image the developer drops into the Sandbox, cropped to the frame (both asked by the developer) | 2026-11-08, 2026-11-10 |
| D67 | **A logo sticker on each bin, with its name on it** (the developer's requests after testing, 13 Nov 2026; ARCS: **Confidence**, learning requirements: the player sees at a glance which bin is which). In Levels 1–3 and Challenge each bin carries a sticker on its front: a white rounded card with the bin's pictogram in its colour and its name on a coloured band, in the player's language. It replaces the small logo on the model's label and the separate white name tag of D26, which covered that logo. Designed in Figma after two reference pictures the developer supplied (Iteration 32; the first version, a framed square picture, looked "horrible" to them in play). The sticker's size and place, and switches for the sticker and the name, are in the Sandbox (Items & 3D → Bin logo and name) | 2026-11-13 |
| D68 | **The pixel UI kit (v1.8)** (the developer's choice from eleven mockup directions, 14 Nov 2026: "I like H design especially the font but for skill check I want the chalkboard UI and Recycled Cardboard UI for the game title, but the font should still be in Pixel retro", then the cardboard for the screen titles too; ARCS: **Attention**, perceptual arousal, and **Confidence**, learning requirements: lives and the skill check read at a glance). Every screen uses direction H "Piksel": pixel boxes with stepped corners, a lit top and a shaded bottom, square-cornered pixel icons, and the fonts Pixelify Sans (text) and Press Start 2P (titles), both under the SIL Open Font Licence. Every title (the game title and the screen titles) sits on a recycled-cardboard plate. The skill check overlay is a compact chalkboard card with a pixel wooden frame: no "Skill check!" title (only the bin check of D64 shows one), a marker riding the ring instead of a long needle, the multiplier earned so far in its middle, a "Space" keycap with "atau ketik", and a shorter result line. Challenge shows its lives as three pixel hearts; a lost life empties one with a pop. The sprites are drawn by a script (`ArtSource/UI/make_pixel_ui.py`) and applied by Editor commands (Recreo → Tools → UI kit). **Amended 23 Nov 2026 (the supervisor's request, Iteration 47):** the main menu's How to Play button is the same size as Play (560 × 150, label up to 84 pt) | 2026-11-14 |
| D69 | **Camera moves between the menu screens (v1.8)** (the developer's request, 14 Nov 2026: "Option A look cool, is it possible to make the camera transition to that spot instead just teleporting? ... We need to use Cinemachine right?", then "I want us to use package for this if possible instead of script first"; ARCS: **Attention**, perceptual arousal). Recycling Guide, Achievements, Leaderboard and Settings no longer have a flat background: each shows the main menu's 3D town (D66) from its own spot (the recycling drop-off, the kopitiam, the street from above, the bench), set as cameras in the town's Blender file. Going between the main menu and those four screens flies the camera from one spot to the other with **Cinemachine** (Unity's camera package): the screen's buttons fade out, the camera eases there in about 1.2 s, and the next screen appears without the fade to black, its buttons fading in. On the four screens the town behind the text is blurred a little and washed light, so the text reads well. How to Play, Journey and Challenge keep the fade to black; with Reduce animations on, every screen fades as before. The times, the blur and the wash are developer settings (Sandbox) | 2026-11-14 |
| D70 | **The menu's five screens in one scene (v1.8)** (the developer's suggestion after the stutter, 14 Nov 2026: "Isn't it a better practice to just use all in one single scene menu? Make it easier and less complex." and "Yes. Proceed"; ARCS: **Attention**, the moves stay smooth). The main menu, Recycling Guide, Achievements, Leaderboard and Settings are no longer five scenes, each with its own copy of the 3D town, but panels of one menu scene over one town, one shown at a time. Going between them loads nothing, so the pause when a screen opened (about 0.4 s in the Editor) is gone; the camera flies from one screen's spot to the next and the screen comes in. Each screen is still built fresh each time it is shown, so its numbers are always current. How to Play, the levels and Challenge stay separate scenes | 2026-11-14 |
| D71 | **The move from the URP 2D Renderer to the Universal Renderer, stage B (v1.8)** (the developer, 21 Nov 2026: "move my game project to 3d rendering pipeline instead of stuck in 2d pipeline, which is a massive changes", then "We need to do Stage B"; ARCS: **Attention**, a livelier 3D world). In the end the main camera draws the town, the bins and the items as one 3D scene with the UI on top, instead of each being filmed into a picture first; built in phases B0–B7, each tested by the developer before the next, on the branch `renderer-universal`. **B0 (21 Nov 2026, Iteration 44):** the main cameras use a Universal Renderer (`RendererMain`) instead of the 2D Renderer; the game looks and plays the same. **B1 (Iteration 45):** measured: the town drawn every frame costs a phone about 5 ms CPU and 5 ms GPU. **B2 (Iteration 46):** the main menu's town is drawn live, straight to the screen, with the menu on top (camera stacking); its tilt-shift became URP's Depth of Field and the side screens' blur and wash a second Volume (the developer chose Depth of Field, accepting a different look). The later phases change how the game is presented (the report calls Recreo a 2D drag-and-drop game): a Chapter 4 design change, and the developer tells the supervisor before the look changes (B2 onwards) | 2026-11-21 |
| D72 | **The cardboard UI (v1.9 look)** (the developer's pick from the Figma directions L–V, 23 Nov 2026: "I want UI that look mature, because this game target audience is for 18 years old and above", "I want an intuitive UI like v1.8 UI mockup recycled cardboard", then "V · Kotak Stensil" and "move the title down a bit since it's overlapping with the top right button"; ARCS: **Relevance**, familiarity (recycled cardboard for a recycling game, a grown-up look for adults), and **Attention**). Replaces the pixel look of D68 on every screen: kraft-cardboard panels and buttons with a dark edge and a dashed cut line, like a shipping box; titles printed in a stencil face (Saira Stencil One) on cardboard plates, everything else in Archivo with capital button labels; green = go (Play, Resume, Next), blue = again or learn (Retry, Restart, How to Play), red = stop (End Game, Clear leaderboard), kraft for everything else; the HUD's score, timer and level on small kraft chips; the main menu's title moved down, clear of the icon buttons. The chalkboard skill check (D68) stays, with the new fonts. **Then (Iteration 49):** the Recycling Guide as in the mockup: one bin per tab, locked cards a blank circle and "?", the details in a pop-up card with a description and an editable developer's note for every item, no count line; every Back button a small arrow button | 2026-11-23 |
| D76 | **The walkable town** (the developer, 28 Nov 2026: "I want an area where player can walk though... like habbo hotel, tap to move", "Not fps or thirdperson"; ARCS: **Attention**, inquiry, and **Satisfaction**, a town that visibly gets cleaner). Play → Journey opens the menu's 3D town as a screen; a fixed three-quarter camera follows a player figure who walks where the player taps (NavMesh); four spots with litter piles lead into Level 1–3 and Challenge; a spot turns clean when its level is finished with at least 1 star (messy → clean, the developer's choice, after the name recreō, "restore"); a later spot opens when the previous level is finished; Results lead back to the town | 2026-11-28 |
| D77 | **The beta scope** (the developer, 28 Nov 2026, beta on Friday 4 Dec): the walkable town, the level dioramas drawn live with 3D bins (phase B3), the supervisor's batch contamination with a Results verdict and mistakes list, How to Play pages, the 30/60 fps setting (D73), Windows and Android builds (Web dropped, as in report v14); items as 3D objects (B4), 3D inspect, the tutorial level and new levels after the beta; dropped: "when in doubt, use General", a fine joke, RM values | 2026-11-28 |
| D78 | **The walkable town's touch-up** (the developer, 28 Nov 2026: "the main menu need major touch up", "Use fog to close the world border", "the 4 coloured bin should be grouped together", "The motorcycle at the right side should be removed", the forest pack "look suitable"; ARCS: **Attention**, a town worth looking at up close, and **Relevance**, the four Malaysian bins together as one recycling station). A higher camera that looks ahead; finding aids on the town screen only (rings, "!", a path to the next spot, tape round locked spots, bigger named signs); the world closed by a kerb, verge and hedge, longer shophouse row, border fog and trees; the menu town's bins grouped under the recycling sign, the right-hand scooters removed, the paving grid completed; trees and grass from "Free Low Poly Forest" by purepoly (CC BY 4.0, credit needed) | 2026-11-28 |
| D79 | **Bins v4 and the town's polish** (the developer, 28 Nov 2026, with screenshots: the black lids "look ugly", "can't you replicate this bin lid design?" with two photos, lids "Same as body"; "the dirty smudging (the brown thing) look ugly", "make the litter detailed, increase the triangle limit"; "use figma to replace this bad looking poster"; the town "look too unpolished": clipping litter, loose kerb blocks, double pillars, a floating pole in the road, a floating player, "just remove cone and tape thing", trees "planted on the cement", "make it so I can adjust the fog in sandbox mode"; ARCS: **Attention**, a believable, finished town and bins, and **Relevance**, bins like real Malaysian wheelie bins). Bins: the lid shaped like the photos in the body's colour; baked grime instead of the flat brown shapes; full bins with a liner and detailed rubbish under a lid resting 30° open; a wordless label designed in Figma (a symbol, a pictogram, three items that go in). Town: kerb, pillars, floors, poles, awnings and furniture made to connect; litter resting on the real floor with no bag through another; grass beds under the trees; the cones and barrier tape round locked spots removed (part of D78; a locked spot keeps its grey ring and its card); the player on the paving; the border fog closer and tunable in the Sandbox | 2026-11-28 |
| D80 | **Everyday clutter, rubbish that tidies, and the Recycling Corner at the hedge kerb** (the developer, 28–30 Nov 2026: the town "more alive" through everyday clutter only, polished with the Blender skills; "Rubbish bits tidy"; the kopitiam's steam as "unity particle system"; "Put the landmark cage near the ref edge kerb", the spot with it; "turn the cage backward"; ARCS: **Attention**, a lived-in street, and **Satisfaction**, each spot visibly cleaner, its stray rubbish gone too, once its level is done). Lived-in things (a menu board, stacked chairs, crates, a gas cylinder, a hose and pail, a broom and dustpan, a helmet) stay; rubbish bits round each spot vanish with its litter pile; steam rises from the kopitiam's cups; the drop-off cage stands against the hedge kerb, facing the street, with the Challenge spot beside it | 2026-11-30 |
| D81 | **The tutorial level, its practice room and the door to the town** (the developer, 1 Dec 2026: "make a tutorial level including simple environment for tutorial. No need for diorama", "Add a door that lead to town after tutorial", "Make sure asset is detailed even if this is a pixel-looking game", "you're allowed to import asset from sketchfab or polyhaven"; chosen from three questions: first Journey then the town, a simple 3D room, all lessons as agreed on 14 Nov (planned D74); ARCS: **Confidence**, learning requirements and success opportunities, **Satisfaction**, an achievement for finishing). The first Journey on a device plays 12 lessons, one per mechanic, in a practice room (instead of the planned classroom diorama, V3); bins arrive one by one (PrimeTween); a pointing hand and a bubble; a score shown but never saved; practice sorts unlock nothing; a lesson starts again if its items are gone before its goal, and is passed after its tries; the last lesson opens the room's door, which leads to the walkable town and unlocks the 11th achievement "Sedia Mengasing / Ready to Sort" (Skip doesn't); replay from How to Play. Amends D76's Journey route (first Journey → tutorial → town) | 2026-12-01 |
| D82 | **The credits behind an "i" button** (the developer, 2 Dec 2026: asked whether credits are necessary, then chose an info button in the main menu's icon row opening a pop-up card, not a menu screen, and "Placeholders for now" for the names; no AI-assistance line chosen; ARCS: none directly, a licence duty and good practice; Iteration 62). A fifth kraft icon button "i" (left of the Recycling Guide) opens a scrolling credits card over the main menu: the developer, supervisor and programme (placeholders), the 3D models (the two CC BY 4.0 models in full: title, author, link, licence, "modified"; the Poly Haven CC0 furniture; everything else made for Recreo in Blender), fonts (OFL), sound and music (CC0), code and packages (Unity, MIT, Unity Companion License), Blender and Figma; every line in the string tables. Not in the report's Chapter 3, which has no credits screen (`REPORT_CHANGES.md` U106) | 2026-12-02 |
| D83 | **The main menu logo in direction U's marker look with V's arrows** (the developer, 2 Dec 2026: chose U's look for the RECREO plate, "Permanent Marker font, tilt −1.5°, two cream tapes", with V's "this side up" arrows, "main menu logo only", approved downloading the font, "add the font to the credits"; then "Make the upward arrow to the top right tape for the title screen, almost touching"; ARCS: Attention, perceptual arousal, as part of the menu look; Iteration 63). The main menu's title plate shows "Recreo" in Permanent Marker (Font Diner, Apache License 2.0) on the kraft board, tilted −1.5°, with two cream tapes and the arrows; shown at 80 % so its right tape clears the "i" button (D82); every other title keeps D72's stencil plate. Permanent Marker is named in the credits. Same session, at the developer's request: a bookmark line on the Recycling Guide's book icon, "almost in line with the book cover". Replaces the main menu's Saira Stencil "RECREO" of D72 (`REPORT_CHANGES.md` U111–U113) | 2026-12-02 |
| D84 | **A click ripple and a tap sound in the walkable town** (the developer, 2 Dec 2026, feature 3 of the beta-week list: approved the plan, the Figma pieces Click/Ring and Click/Chevron; answers to Claude's questions: "1. Yes appear" (also at a spot's stand point when a spot is tapped), "2. No ripple" (none with Reduce animations), "3. Ok, just click/tap to move tutorial" (no lesson or How to Play page for the ripple; tap-to-move to be taught in the tutorial's walkable area, D86), "4. I want it!" (the tap sound); approved downloading Kenney's Interface Sounds, CC0, and copying one sound; ARCS: Confidence, immediate feedback that a tap was understood; Iteration 64). A tap that sends the player walking shows, at the destination, a green ring that grows and fades while four chevrons close in on it (about 0.4 s), drawn in 3D on the ground by the town camera, and plays a soft tap sound (`drop_002`, quieter than a button click); with Reduce animations on there is no ripple, only the sound. Four saved ripples are reused; nothing is made at run time. New in the report as a Chapter 4 design change (`REPORT_CHANGES.md` U114–U117) | 2026-12-02 |
| D85 | **A kraft cursor set on Windows** (the developer, 2 Dec 2026, feature 4 of the beta-week list: "Do Kraft cursor set next"; the first hands turned down, "the finger look thin and the thumb look abnormal", the redrawn ones approved, "Use these"; for the questions left unanswered Claude's recommendations were used: Press while the button is held anywhere but not while carrying, Hover over a missed item that can be rescued, no Settings switch; ARCS: Confidence (the cursor shows what a click will do) and Attention (the kit's look); Iteration 65). On Windows and in the Editor the mouse shows five 48 px cursors drawn in Figma beside direction V, each with a thick cream edge and a soft shadow: Default (an ink arrow), Hover (a dark green arrow, over an interactable button, a town spot or a missed item that can be rescued), Press (a smaller, lighter green arrow while the mouse button is held), Grab (an open hand over an item that can be picked up) and Drag (a closed hand while an item is held or carried). Android has no mouse pointer and is unchanged; CursorConfig → Use In Editor turns the set off in the Editor only. In the same session the developer's bug was fixed (not a decision): a tap on the paving behind a spot's litter pile walked the player to the front of it; each spot's tap areas now hug its pile, sign and "!". New in the report as a Chapter 4 design change (`REPORT_CHANGES.md` U118–U121) | 2026-12-02 |
| D86 | **The tutorial starts on a walkable sky island** (the developer, 2–3 Dec 2026: "just click/tap to move tutorial"; asked what place: "Let's make a fantasy looking corridor, player walk on a stone bridge, a sky island. So player feel relaxed. Textured and asset can be imported."; later "an ambient noise, like a strong wind" and "make the player camera wobbly, like it is being handheld, apply this to player camera in town too"). The first Journey (and How to Play → Play the Tutorial) opens a sky island in the MainMenu scene: two floating islands, a stone bridge and a tower whose door leads into the practice room (D81). Two lessons there: walk by tapping the ground (twice; the click ripple and tap sound, D84) and a place's card (tap the door or follow the green path, then Go inside); the practice room's lessons count on from them ("3 / 16"). Skip returns to How to Play, or from the first Journey opens the town with the tutorial marked seen. Imported CC0 models and textures from Poly Haven (trees, flowers, fern, lanterns, mossy rocks; stone, rock, grass, roof, wood, path); our own water shader and wind. A handheld camera wobble on the island and in the town (DioramaConfig, on; off with Reduce animations). After the developer's reviews: no waterfall or bushes, a pond ringed by rocks, medium-poly pots and crate, and the player figure v3 (the original simple face, smooth hair, connected straps, continuous limbs, trainers, a rounded backpack). Built in Iteration 69. A Chapter 4 design change; its `REPORT_CHANGES.md` rows wait until the developer asks (4 Dec 2026: "no need to write report yet") | 2026-12-03 |
| D87 | **The version counts below 1.0 for the beta; the version label restyled** (the developer, 2 Dec 2026: "since this is still beta ... Can we change the first number to 0 since it's beta?", "We'll turn it to v0.7", the mapping "0.1 (1.0, 1.1), 0.2 (1.2, 1.3), 0.3 (1.4, 1.5), 0.4 (1.6), 0.5 (1.7), 0.6 (1.8)", then "Use a proper font to make it look nice" and "just text would be fine"). Player Settings → Version **0.7** (was 1.8), Android version code 10; the old numbers read as v0.1 = v1.0–v1.1, v0.2 = v1.2–v1.3, v0.3 = v1.4–v1.5, v0.4 = v1.6, v0.5 = v1.7, v0.6 = v1.8, v0.7 = the beta (§A3's table); commit messages and the tag keep the old names. The main menu's version is cream Saira Stencil One with an ink outline, no box. D82–D86 are reserved for the planned features (`NextUpdate.md` 0.00000). **4 Dec 2026:** the beta builds are **v0.8** (Android code 11; Iteration 70), by the usual rule for a build for other people | 2026-12-02 |
| D88 | **The bin labels on the 3D bins, in two looks; the D67 sticker and the name tag removed** (the developer, 2 Dec 2026, with a screenshot of the Paper bin's sticker poking past its edge: "Can we redesign the bin label and stick it to the bin instead of just overlapping it?"; a voxel look turned down, "not minecraft-looking"; "Let's just add text label too, since trashbin have that, underneath the logo", English only; a flat decal turned down, "I don't want a corporate looking logo"; then "I want marker sticker but the paper should match the bin colour slightly. Just add both stencil spray and marker sticker, make it so that I can swap it in sandbox setting", and "shouldnt this go to blender so it would stick to the bin?"; ARCS: Confidence, learning requirements (which bin is which), and Attention (a hand-made look); Iteration 66). Each bin's picture (a flat icon of what goes in, outlined in the bin's deep colour) and its **English** name are printed on the 3D model's own label face, so the label tilts, shades and gets dirty with the bin, in two looks drawn in Figma: **Marker Sticker** (the default: a paper sticker tinted toward the bin's colour, with tape, a hand-drawn icon, Permanent Marker) and **Stencil Spray** (the bin's deep colour sprayed on, Saira Stencil One), swapped live by PlayFieldConfig → Bin Label Style (Sandbox → Items & 3D). This replaces D67's UI sticker with its name in the player's language: the name is now English in both languages, as on real Malaysian bins. The menu town's bins and the still pictures show the Marker look. In the same session (not a decision) the practice room's cabinet was repainted in flat colours. New in the report as a Chapter 4 design change (`REPORT_CHANGES.md` U122–U125). **Fix of 3 Dec 2026 (Iteration 68, not a new decision):** the label text was too pixelated in the toon style's pixel look (the developer's screenshot); the labels are now drawn smoothly while the bin keeps its blocks (PlayFieldConfig → Crisp Bin Labels, on; `REPORT_CHANGES.md` U133–U135) | 2026-12-02 |
| D89 | **Batch contamination of the bins, and a collection report on the Results** (the supervisor's idea, with the developer's rules, 3 Dec 2026: "each wrong sort makes the bin it was dropped on visibly dirtier, and at a set number of wrong sorts the bin is contaminated; a contaminated bin refuses drops until it is cleaned; cleaning is a hold plus one skill check round; cleaning empties the bin and takes away that batch's points; off in Level 1, and not in Challenge for now"; the open questions answered with every recommended option; ARCS: Relevance (a real consequence of contaminated recycling in Malaysia: the batch goes to landfill), Confidence (feedback on mistakes, the report) and Satisfaction (a fair, visible consequence); Iteration 67). In Levels 2 and 3 each wrong item dropped on a bin makes it a step dirtier (a grime tint on the 3D bin); the **third** (each level's Contaminate After; Level 1 = 0, off) contaminates it: a murky glow, the tag "Contaminated! Hold to clean", and it refuses drops (not judged, no penalty). Holding it and hitting **one skill check round** cleans and empties it; its **batch** (the items sorted into it since it was last emptied) goes to landfill, so their points come off the score ("−N"). Emptying a full bin (D64) keeps its points but not its dirt; contaminated wins over full. A bin still contaminated when the level ends loses its batch too. The Results card moves left for a **collection report** column ("Laporan Kutipan / Collection Report"): a verdict on the bins (Levels 2–3: "All bins clean: your recycling reached the recycling centre." or "1 bin contaminated. Items sent to landfill: N (−P points).") and the player's mistakes, "Item → Bin" with the bin's name in its colour, up to five rows then "+N more"; Level 1 shows the mistakes only; Challenge unchanged. Two tutorial lessons (12 "A dirty bin", 13 "A contaminated bin"; the door lesson is now 14) and a fifth How to Play line. Differs from the supervisor's rule (one dirty item contaminates a bin): `REPORT_CHANGES.md` §10.9. Not the v1.4 contamination meter (D39, removed in D47). |
| D36 | The Level 2 results fact is now "an estimated 38,427 tonnes of solid waste a day, about 1.17 kg per person" (MIDA, 2021), to match Chapter 2 §2.1.2 of the refined report. It replaces the 11 October "about 39,000 tonnes" (Zainal, 2024). The Levels 1 and 3 facts already match the report | 2026-10-22 |

No open design decisions. The item counts and time limits (6 / 12 / 18, 45 / 60 / 80 s), and the items at once
and lifetimes (2 / 3 / 4, 10 / 8 / 6 s; Challenge 2 → 5, 9 → 4 s), are starting values, to be confirmed or
adjusted after playtesting with adults.

Changes the report text needs because of these decisions, plus errors found in the report, are tracked
in `REPORT_CHANGES.md`.

### A7. Final storyboard → Report 4.3.3

The sample report rebuilds the storyboard from **real game screenshots**, with each multimedia element
labelled using the Chapter 3 codes. This table traces every Chapter 3 element to what implements it,
so each scene's screenshot can be labelled directly.

| Scene | Code | Element (Table 3.1) | Implemented as | Status |
|---|---|---|---|---|
| 1 Main Menu | T1 | Game title | `MainMenuCanvas/TitlePlate/Title`: since D83 (2 Dec 2026) the logo "Recreo" in Permanent Marker on a tilted kraft plate with two tapes (`TapeLeft`, `TapeRight`) and "this side up" arrows (`Arrows`), at 80 %; before it Saira Stencil "RECREO" on a cardboard plate (D72) | ✅ (Play, 2 Dec 2026) |
| | G1 | Background | `Background`, `Ground`, 4 decorative bins: since v1.5 still pictures of the developer's 3D bins (`Art/Bins/`, 240 × 240); since D59 the live 3D bins (`MenuBinView`), a `Backdrop` (vignette, gradient) and post-processing; since 8 Nov 2026 (D66) a 3D diorama of a town recycling corner behind it all (`Dioramas/Diorama_Menu`, shown by `MainMenuCanvas/Diorama`), `Ground` only as the fallback | ✅ |
| | B1 | Play button (opens the mode choice, D24) | `MenuButtons/PlayButton` ("Main" / "Play"), centre | ✅ |
| | B2 | How-to-play button | `MenuButtons/HowToPlayButton` ("Cara Bermain"), under Play | ✅ |
| | ➕ B4 | Achievements button (D12) | `IconButtons/AchievementsButton` (trophy icon, top right) | ✅ |
| | ➕ B5 | Settings button (D13) | `IconButtons/SettingsButton` (gear icon, top right) | ✅ |
| | ➕ B8 | Leaderboard button (D41) | `IconButtons/LeaderboardButton` (podium icon, `PH_Podium`, top right, between the trophy and the gear; hover label "Papan Pendahulu") | ✅ |
| | ➕ B7 | Recycling Guide button (M2) | `IconButtons/RecyclingGuideButton` (book icon `Px_IconBook`, top right; a bookmark line at its bottom right since 2 Dec 2026) | ✅ |
| | ➕ B9 | Credits button (D82) | `IconButtons/InfoButton` ("i" icon, `Px_IconInfo`, first in the top-right row; hover label "Kredit" / "Credits") | ✅ (Play, 2 Dec 2026) |
| | B3 | Quit button | `QuitButton` (X icon, bottom right; hidden in the web build) | ✅ |
| | ➕ A1 | Hover feedback (D25) | `HoverFeedback` on every button; icon buttons show their name (`Tooltip`); since v1.4 a press squashes to 95 % and springs back (D37) | ✅ |
| | ➕ A2 | Idle motion (D37) | `MenuIdleMotion` on `MainMenuCanvas`: the title floats, a decorative bin wiggles, the Play button pulses until pressed | ✅ |
| ➕ 1a Mode choice (D24) | T1 | Title | `ModePanel/Card/Title` ("Pilih Mod") | ✅ |
| | ➕ A1 | Pop-in (D37) | `ModePanel` `PopupPanel`: fades in, card grows from 90 % | ✅ |
| | B1 | Journey | `ModePanel/Card/JourneyButton` ("Kembara" + description) → Gameplay | ✅ |
| | B2 | Challenge (M3) | `ModePanel/Card/ChallengeButton` ("Cabaran" + description) → Challenge | ✅ |
| | B3 | Close | `ModePanel/Card/CloseButton` (X icon) | ✅ |
| ➕ 1b Credits (D82) | T1 | Title | `CreditsPanel/Card/TitlePlate` ("KREDIT" / "CREDITS") | ✅ (Play, 2 Dec 2026) |
| | T2 | Credits list | `CreditsPanel/Card/Scroll` (a `ScrollRect` with a slim scrollbar): intro, Made by (placeholders), 3D models (the two CC BY 4.0 credits in full), fonts, sound and music, code and packages, tools, thank-you line; back at the top each time it opens | ✅ (Play, English, 2 Dec 2026); ⚠️ Malay |
| | A1 | Pop-in | `CreditsPanel` `PopupPanel` (as the mode choice) | ✅ |
| | B1 | Close | `CreditsPanel/Card/CloseButton` (X icon) | ✅ (Play, 2 Dec 2026) |
| | ➕ T2 | Version (D23) | `VersionLabel`, bottom-left ("v0.7" since D87: cream Saira Stencil One with an ink outline) | ✅ |
| | S1 | Background music | `GameAudio` → `AudioConfig.MenuMusic` (slot ready, no clip yet) | 🟨 |
| 2 How to Play | T1 | Instruction text | `Title` + `Instructions` (4 steps: items appear and vanish, drag to the right bin, point or tap for the name, first try and time bonus) + the bin cards' sentences | ✅ |
| | G1 | Example bins and items | 4 `UI_CategoryCard`s (Paper, Plastic & Metal, Glass, General Waste) with the 3D bins' still pictures (v1.5) + draggable `ExampleItem` with the newspaper's Blender render, caption under it (A6 #9) | ✅ |
| | B1 | Back button | `BackButton` | ✅ |
| | S1 | Background music | `GameAudio` → `AudioConfig.MenuMusic` (slot ready, no clip yet) | 🟨 |
| | ➕ B2 | Play the tutorial (D81) | `TutorialButton` (green, top right, "Main Tutorial" / "Play the Tutorial") → the tutorial; its Skip returns here | ✅ |
| ➕ 2a (i) Sky island (D86, the tutorial's start) | G1 | The sky island | `Dioramas/SkyIsland` (`Diorama_SkyIsland.fbx`: two floating islands, the stone bridge with lanterns, the tower, the pond in its rocks, trees, flowers, pots, crate, bench, sign), shown by `MenuScreens` → SkyIsland through `Shot_SkyIsland` | ✅ (first build in Play; ⚠️ the polish in the Scene view only) |
| | T1 | Lesson bubble | `Screen_SkyIsland/IslandCanvas` overlay (a copy of the practice room's bubble): "Walk around", "1 / 16"; "Into the tower", "2 / 16" | ✅ |
| | B1 | Skip | The bubble's Skip → How to Play, or the walkable town (the tutorial marked seen) | ⚠️ not seen |
| | G2 | Pointer | The tutorial cursor taps a spot on the grass, then the tower's door | ✅ |
| | A1 | Walking by tapping | The player walks where the ground is tapped (`TownPlayerView`, `NavMesh_SkyIsland`), with the click ripple and tap sound (D84) | ✅ |
| | B2 | The tower door's card | A copy of the town's spot card: "Practice Tower", Go inside → the door swings open → the practice room at "3 / 16" | ✅ card; ⚠️ Go inside not seen |
| | G3 | Green path | `TownPathView` from the player to the door during the door lesson | ✅ |
| | S1 | Wind | `SkyIslandView` → wind (`amb_wind_sky_island.wav`), fading in and out | ⚠️ not judged |
| | A2 | Living island | Bobbing rocks, drifting clouds, flowing water (`Water.shader`), swaying plants; the handheld camera wobble | ✅ water; ⚠️ the wobble not judged |
| ➕ 2a Tutorial (D81) | G1 | The practice room | `Dioramas/Diorama_Practice` (Blender room, Poly Haven cabinet and shelves) shown by `SceneryView.ShowPractice` | ✅ |
| | T1 | Lesson bubble | `GameplayCanvas/Tutorial/Bubble` (title, text, "3 / 12"; "3 / 16" since D86, after the sky island's two lessons; Next) on the left; the guide banner keeps the right | ✅ |
| | B1 | Skip | `Bubble/SkipButton` → the town (or How to Play) | ✅ |
| | G2 | Pointer | `Tutorial/Cursor` (`Px_Cursor`, Figma) and `Tutorial/TapRing`: the cursor taps the lesson's target, or demonstrates a drag; the ring pulses at its tip (Iteration 60; was the placeholder hand) | ✅ |
| | A1 | Bins arriving | `BinRowMotion`: a bin pops up, the others slide aside | ✅ |
| | B2 | The door to the town | `Hinge_Door` swings open; `Tutorial/DoorButton` over the doorway with the "Ke Bandar" sign | ✅ |
| ➕ 2b Walkable town (D76) | A1 | Click ripple (D84) | `Dioramas/Diorama_Menu/Town/TapRipples` (`TapRipplePool`, four saved `Town_TapRipple` copies): a green ring and four closing chevrons where a tap sends the player (a spot's stand point for a spot), with the tap sound (`AudioConfig` → Town Tap); none with Reduce animations. The town's other elements are traced with the town's full write-up after the beta | ✅ (Play, street tap, 2 Dec 2026); ⚠️ spot tap, sound |
| 3 Gameplay | T1 | Score | `HUD/ScoreLabel` ("Skor: 0") | ✅ |
| | T2 | Level indicator | `HUD/LevelLabel` ("Tahap 1") | ✅ |
| | ➕ T3 | Timer (D11) | `HUD/TimerLabel` (m:ss, red in the last 10 s) | ✅ |
| | ➕ T4 | Time-up message (D11) | `HUD/TimeUpLabel` ("Masa tamat, teruskan!") | ✅ |
| | G1 | Labelled bins | `PlayArea/Bins`: 4 × `UI_Bin`: since v1.5 the developer's 3D bins (`Body/Model`, from the `ModelStage`) in their colours, **and** the name on a tag on the label panel; bottom quarter off-screen, D26; 2 / 3 / 4 shown by level; since 10 Nov 2026 the v3 bins with a picture logo and dirty and full versions (⚠️ v3 not seen in Play); since 13 Nov 2026 (D67) a big logo sticker (`Body/Logo`) on each bin's front and the name tag off (⚠️ not seen in Play); **since 2 Dec 2026 (D88) no sticker or tag: the bin's picture and English name printed on the 3D bin's label, Marker Sticker or Stencil Spray (Sandbox)**; since 3 Dec 2026 (Iteration 68) the label drawn smoothly in the pixel look, so its name reads | ✅ (D88: Play, Level 1, 3 Dec 2026; the readable label: Play, Levels 1 and 3, 3 Dec 2026) |
| | G2 | Waste items (D27) | Items (`UI_ItemCard`: since v1.5 the item's live 3D model, D48) created in `PlayArea/ItemLayer` at random spots, 2 / 3 / 4 at once | ✅ |
| | ➕ A6 | Spinning 3D items (D48) | `ModelStage` turns each item 60° a second; still while dragged, paused or with Reduce animations | ✅ |
| | ➕ A7 | Timer outline (D48) | The item's `Body/Model` RawImage with the `Recreo/UI/ItemOutline` shader: white outline draining clockwise from 12 o'clock, turning yellow, orange, red | ✅ |
| | ➕ A9 | The 3D look (D58) | Toon shading, studio lighting and sharper pictures on the stage's models (`ModelStage`, `Recreo/3D/Toon`); a soft shadow behind each item and bin (`Body/Shadow`, `ModelShadowView`); each switchable in the Sandbox | ✅ |
| All screens (Windows) | ➕ A15 | Mouse cursors (D85) | `Resources/Systems` → `CursorService` with `Data/Config/CursorConfig` (five `Art/UI/Cursors/Cursor_*` pictures): a green arrow over buttons and the town's spots (their fitted tap areas, Iteration 65), an open hand over an item, a closed hand while carrying it; none on Android | ✅ (Play, the cursor's choice read back, 2 Dec 2026); ⚠️ the look on screen |
| All menu scenes | ➕ A10 | The menu look (D59) | Soft shadows (`UiSoftShadow`, `UiTextShadow`), `Backdrop` (`BackdropView`), post-processing (`PostVolume`, `MenuPostView`), each switchable in the Sandbox | ✅ |
| | ➕ A11 | Toon styles (D60) | Selected Style dropdown (`VisualEffectsConfig`, `ToonStylePopupDrawer`); `ModelStage.ToonCopy`; the main menu's permanent bin rigs (`ModelRig`) | ✅ |
| | ➕ A12 | Pixel Cel and UI ink (D61) | The default style `Recreo/3D/Pixel Cel` (`TS_RecreoPixelCel`, Pixel Size 2 since D65); coarse pixels through `ItemOutline` and `M_PixelSample`; its settings in Sandbox → Visual Effects → Selected style settings; UI ink from `UiSoftShadow` / `UiTextShadow` on every screen | ✅ pixel look (Play, 4 Nov); ⚠️ UI ink not seen by Claude |
| Gameplay, Challenge | ➕ A13 | Bin glows (D63) | `UI_Bin` → `Body/Glow` (`ModelGlowView`): red on a wrong drop, green for the guide's hint | ⚠️ |
| Gameplay (Levels 2–3), Challenge | ➕ A14 | Full bins (D64, D65) | `BinFillController`, `BinView` (Full tag, hold ring, sparkle), the skill check panel with "Kosongkan tong!"; capacities 4 / 6 / 8, sorted items only | ✅ Level 2 (Play, from code, 4 Nov); ⚠️ Challenge, a real hold |
| | ➕ A8 | Bin lid (D48) | `BinView.SetLidOpen`: the 3D bin's `LidHinge` turns −110° while an item is dragged over the bin | ✅ |
| | B1 | Pause button | `HUD/PauseButton` | ✅ |
| | ➕ B2 | Freeze button (D53) | `HUD/FreezeButton` (snowflake `PH_Snowflake`, under Pause; since D57 shown all through play with a filling ring (`Meter`), since D62 a round button filling with icy liquid (`Liquid`, `M_LiquidFill`) that glows (`FreezeGlow`), shines and sparkles when ready, greyed until full; counts down 3, 2, 1 while it runs; key F) | ✅ |
| | ➕ A9 | Skill check (D56; replaced the Perfect drop ring, D51) | `PlayArea/ItemLayer/SkillToken` (gold coin, star, draining ring) → `SkillCheckPanel` ("Ujian Kemahiran!", ring with green zone and needle, 5 pips, hint, result "3/5 · ×1.6 untuk 5 isihan seterusnya"); `HUD/MultiplierLabel` ("×1.6 · 5 lagi"); "+16 ×1.6" over the bin | ✅ |
| | ➕ A10 | Mystery item (D52) | The item's 3D model as a dark silhouette (`_Silhouette` in the outline shader) until pointed at; "+15 Misteri!" | ✅ |
| | ➕ A11 | Rescue (D54) | The missed item's bubble: "Sepatutnya: … / Ketik untuk selamatkan!"; a tap glides it home | ✅ |
| | A1 | Drag-and-drop animation | `DraggableItemView`: grows while dragged (mouse or touch), glides back, shrinks into the bin; bins grow on hover | ✅ |
| | ➕ A3 | Item name on hover or tap (D31) | The card's `Bubble` (name, fades in) | ✅ |
| | ➕ A4 | Vanishing warning and missed item (D27, D32) | Since v1.5 the timer outline (A7) instead of the red frame and blink; "Sepatutnya: …" in the bubble, then the item flies into its bin; the bin shows "Terlepas!" | ✅ |
| | ➕ T6 | Streak (D32) | `HUD/StreakLabel` ("x3 berturut-turut!") | ✅ |
| | ➕ T7 | Bin contamination meter (D39) | ❌ Removed in v1.5 (D47) | — |
| | ➕ G4 | Countdown (D32) | `Countdown` ("3", "2", "1", "Mula!"); each step punches in and the numbers fade out (D37) | ✅ |
| | ➕ A5 | HUD feedback (D37) | The score counts up; the clock pulses each second in its last 10 s; in Challenge the lives shake and flash red when one is lost | ✅ |
| | S1 | Correct sound | `GameAudio` → `AudioConfig.Correct` (`confirmation_001`, Kenney CC0) | ✅ (not yet listened to) |
| | S2 | Error sound | `GameAudio` → `AudioConfig.Error` (`error_008`) | ✅ (not yet listened to) |
| | ➕ S3 | Missed and countdown sounds | `AudioConfig.Missed` (`lowDown`), `Countdown` (`bong_001`), `CountdownGo` (`highUp`) | ✅ (not yet listened to) |
| 4 Correct Feedback (at the bin, D30) | T1 | Points awarded | The bin's `Float` label ("+10", "+5" or "+2", green, rising) | ✅ |
| | G1 | Correct icon | ❌ Removed with the popup (D30); the green points and the bounce show it | — |
| | A1 | Positive feedback animation | The card shrinks into the bin; the bin bounces | ✅ |
| | S1 | Correct sound | as Scene 3 S1 | ✅ |
| 5 Incorrect Feedback (at the bin, D30) | T1 | Try-again message (see A6 #1) | The bin's `Float` label ("Salah", red); the card glides back to its spot | ✅ |
| | ➕ T2 | Guide message (A6 #7, #10) | `PlayArea/HintBanner` on the right ("Petunjuk"; text from `GuideMessage`) | ✅ |
| | G1 | Error icon | ❌ Removed with the popup (D30); the red text and the shake show it | — |
| | A1 | Error feedback animation | The bin shakes (`UiTween.Shake`) | ✅ |
| | ➕ A2 | Correct-bin highlight (A6 #7) | `UI_Bin/Highlight` pulsing behind the correct bin | ✅ |
| | S1 | Error sound | as Scene 3 S2 | ✅ |
| 6 Level Complete | T1 | Level score | `ResultsPanel/Card`: `Title` ("Tahap Ditamatkan" after End Game, D49), `ItemsScore`, `TimeBonus`, `Total` (D11) | ✅ |
| | G1 | Star or result graphic | `ResultsPanel/Card/Stars` (3 stars, gold or grey) | ✅ |
| | ➕ T2 | Recycling fact (D14) | `ResultsPanel/Card/FactPanel` ("Tahukah anda?" + fact) | ✅ |
| | B1 | Next level button | `.../NextButton` ("Tahap Seterusnya"; "Selesai" after Level 3, which opens the nickname pop-up, D41); on the right since D43 | ✅ |
| | B2 | Menu button | `.../MenuButton` (hidden after Level 3); on the left since D43 | ✅ |
| | ➕ B3 | Retry level (D34) | `.../RetryButton` ("Ulang Tahap", soft green, in the middle; every level) | ✅ |
| | ➕ T5 | Personal best (D38) | `ResultsPanel/Card/BestLabel` ("Terbaik: 166") | ✅ |
| | ➕ G2 | New best and rank-up badges (D38) | `Card/NewBestBadge` (gold, "Rekod baharu!", left of the stars), `Card/RankUpBadge` (teal, "Naik pangkat!" + title, right of the stars); pop in | ✅ |
| | ➕ A1 | Results reveal (D37) | The total counts up, the stars pop in one by one (each lit star with a sound), then the badges (with their sounds), then `Card/Buttons` fades in; a tap skips to the end | ✅ |
| | ➕ T4 | Missed items (D27) | `ResultsPanel/Card/Missed` ("Terlepas: 2") | ✅ |
| | S1 | Completion sound | `GameAudio` → `AudioConfig.LevelComplete` (`jingles_PIZZI01`) | ✅ (not yet listened to) |
| ➕ 7 Pause (A6 #4) | T1 | Title | `PausePanel/Card/Title` ("Dijeda") | ✅ |
| | ➕ A1 | Pop-in (D37) | `PausePanel` `PopupPanel` (real time, so it animates while paused) | ✅ |
| | B1 | Resume button | `PausePanel/Card/ResumeButton` ("Sambung") | ✅ |
| | ➕ B3 | Restart (D42) | `PausePanel/Card/RestartButton` ("Mula Semula", soft green) | ✅ |
| | ➕ B4 | Settings (D42) | `PausePanel/Card/SettingsButton` ("Tetapan") → `PausePanel/SettingsCard` (title, the sound sliders, "Kembali") | ✅ |
| | B2 | Menu button → 🔁 **End Game** (D49) | `PausePanel/Card/EndButton` ("Tamatkan Permainan"; was `MenuButton` until v1.6) | ✅ |
| ➕ 8 Achievements (D12) | T1 | Title | `AchievementsCanvas/Title` ("Pencapaian") | ✅ |
| | T2 | Count | `CountLabel` ("4 daripada 10 dibuka") | ✅ |
| | ➕ T3 | Rank title (D38) | `RankLabel` ("Pengasing Bijak · 3 daripada 9 bintang") | ✅ |
| | ➕ G2 | Background (D69) | `BackgroundCanvas/Diorama` of the MainMenu scene (D70; the screen is `MenuScreens/Screen_Achievements`): the 3D town seen at the kopitiam, blurred and washed light; reached by a camera move from the main menu (`MenuCameraMoves`) | ✅ (Play, 14 Nov 2026) |
| | G1 | Achievement list | `Rows`: 10 × `UI_AchievementRow` (tick or lock, name, description); the rows fade and slide in one by one (`ListStagger`, D37) | ✅ |
| | B1 | Back button | `BackButton` | ✅ |
| ➕ 9 Settings (D13) | T1 | Title | `SettingsCanvas/Title` ("Tetapan") | ✅ |
| | B1 / B2 | Language buttons | `MalayButton` ("Bahasa Melayu"), `EnglishButton` ("English"); the current one is highlighted | ✅ |
| | ➕ G1 | Sound sliders (D44) | `AudioSettings` (`UI_AudioSettings`): "Bunyi", Muzik and Kesan bunyi sliders with percentages | ✅ |
| | ➕ G2 | Background (D69) | The town at the bench and the orange bin (MainMenu's `BackgroundCanvas/Diorama`; D70: `MenuScreens/Screen_Settings`), blurred and washed light; camera move from the main menu | ✅ (Play, 14 Nov 2026) |
| | ➕ B6 | Reduce animations (D37) | `ReduceMotionToggle`: a checkbox (`Box` with a teal `Checkmark`) and its label "Kurangkan animasi"; ticked = on | ✅ |
| | B3 | Reset progress | `ResetButton` → `ConfirmPanel` ("Ya, padam" / "Batal"; pops in, D37) → `StatusLabel`; since v1.4 also clears the nickname and keeps the leaderboard (D41) | ✅ |
| | ➕ B5 | Clear leaderboard (D41) | `ClearLeaderboardButton` ("Kosongkan papan pendahulu", beside Reset) → the same `ConfirmPanel` with its own question → `StatusLabel` | ✅ |
| | B4 | Back button | `BackButton` | ✅ |
| ➕ Overlay | G1 | Achievement toast (D12) | `Systems/Overlay/AchievementToast` (star, "Pencapaian dibuka!", name); appears on any screen | ✅ |
| | G2 | Rotate-device prompt | `Systems/Overlay/RotateDeviceOverlay` (portrait screens only) | ✅ |
| | ➕ G3 | Scene fade (D37) | `Systems/Overlay/SceneFade` (dark navy layer; fades out and in on every scene change) | ✅ |
| | ➕ G4 | Camera move (D69) | Main menu ↔ Recycling Guide, Achievements, Leaderboard, Settings: the buttons fade, the town's camera flies (Cinemachine, 1.2 s), no black fade and, since D70, no loading: the screens are panels of one scene (`MenuScreens`) | ✅ (Play, 14 Nov 2026) |
| 3 Gameplay | ➕ G3 | Real-life setting background (M4) | `Scenery` (`SceneryView`: photo from `LevelData.background`, filled without stretching, 45 % white tint) | ✅ |
| | ➕ T5 | Setting name (M4) | `HUD/SettingLabel` ("Kampus universiti", "Dapur rumah", "Gotong-royong") | ✅ |
| | ➕ G (D89) | Dirty and contaminated bins | Each `UI_Bin`'s 3D bin tinted towards grime per wrong sort; contaminated: a murky glow (`ModelGlowView`) and `FullTag` reading "Tercemar! Tahan untuk bersihkan"; "−N" over the bin when cleaned (Levels 2–3) | ✅ |
| 6 Level Complete | ➕ T3 | Contamination rate (M1) | ❌ Removed in v1.5 (D47); the card closed up to 1100 × 940 | — |
| 6 Level Complete | ➕ T4 | Collection report (D89) | `ResultsPanel/Card/Report` beside the card (the card moves left): `TitlePlate` ("Laporan Kutipan"), `Verdict` (Levels 2–3), `MistakesPanel` ("Kesilapan anda", `Row_1`–`Row_6` "Item → Bin", `More` "+N more"); hidden in Challenge | ✅ |
| ➕ 10 Recycling Guide (M2) | T1 | Title | `RecyclingGuideCanvas/Title` ("Panduan Kitar Semula") | ✅ |
| | T2 | Count | `CountLabel` ("1 daripada 36 kad dibuka") | ✅ |
| | G1 | Card grid | `Cards`: 36 × `UI_GuideCard` in a 6 × 6 grid (bin-colour strip when unlocked, lock when locked) | ✅ |
| | G2 | Detail panel | `Detail`: icon, name, bin pill, bin sentence, item hint; or how to unlock the card; fades in on each pick, and the cards come in one by one (D37) | ✅ |
| | ➕ G3 | Background (D69) | The town at the recycling drop-off (MainMenu's `BackgroundCanvas/Diorama`; D70: `MenuScreens/Screen_RecyclingGuide`), blurred and washed light; camera move from the main menu | ✅ (Play, 14 Nov 2026) |
| | B1 | Back button | `BackButton` | ✅ |
| ➕ 11 Challenge mode (M3) | T1 | Score | `HUD/ScoreLabel` | ✅ |
| | T2 | Lives | `HUD/LevelLabel` ("Nyawa: 3") | ✅ |
| | T3 | Countdown | `HUD/TimerLabel` (starts at 1:00; +2 s per first-try sort) | ✅ |
| | T4 | Rules | `HUD/RulesLabel` | ✅ |
| | G1 | Bins and items | As Scene 3 (items appear and vanish; more at once as the run goes on, D29), always all four bins; warmer background | ✅ |
| | G2 | End-of-run screen | `ResultsPanel` reused: "Cabaran Tamat!" or "Rekod Baharu!", first-try count, best score, score, missed items, "Item emas: N daripada M" (D40), the leaderboard line (`Card/LeaderboardLabel`, D41), fact; no stars | ✅ |
| | ➕ T5 | Combo (D40) | `HUD/StreakLabel/ComboLabel` ("Kombo!", under the streak message) and bigger points text over the bin | ✅ |
| | ➕ G3 | Golden item (D40) | An orange glow behind the item (`Glow`, `PH_Glow`) and a sparkle (`Sparkle`, 4 stars); its timer outline drains faster (60 % of the time, v1.5); gold "+20" / "+30" over the bin. The gold card frame went with the card in v1.5 | ✅ |
| | B1 / B2 | Play Again / Menu | `NextButton` ("Main Lagi"), `MenuButton` | ✅ |
| | B3 | Pause | As Scene 7 | ✅ |
| | ➕ G4 | Nickname pop-up on the end card (D50) | The Challenge scene's `NicknamePanel` ("Sertai papan pendahulu"), for a player who finished Journey without a nickname | ✅ |
| | ➕ B4 | Freeze; the v1.6 extras | As Scene 3 (B2, A9–A11); the skill check adds +1 s per hit as well | ✅ |
| ➕ 12 Leaderboard (D41) | T1 | Title | `LeaderboardCanvas/Title` ("Papan Pendahulu") | ✅ |
| | ➕ G2 | Background (D69) | The street seen from above (MainMenu's `BackgroundCanvas/Diorama`; D70: `MenuScreens/Screen_Leaderboard`), blurred and washed light; camera move from the main menu | ✅ (Play, 14 Nov 2026) |
| | T2 | Subtitle | `Subtitle` ("Cabaran · skor pada peranti ini") | ✅ |
| | G1 | Score list | `Rows`: up to 10 × `UI_LeaderboardRow` (rank circle, gold / silver / bronze for the top 3; nickname; score; date); the player's row highlighted | ✅ |
| | T3 | Empty state | `EmptyLabel` ("Belum ada skor. …") | ✅ |
| | B1 | Change nickname | ❌ Removed in v1.6 (D50); the nickname is asked on the Challenge end card instead | — |
| | B2 | Back button | `BackButton` | ✅ |
| ➕ 13 Nickname pop-up (D41) | T1 | Title | `NicknamePanel/Card/Title` ("Kembara selesai!" after Level 3; since v1.6 "Sertai papan pendahulu" on the Challenge end card, D50; the Leaderboard screen's "Tukar nama samaran anda" went with the button) | ✅ |
| | T2 | Message and rules | `Card/Message`, `Card/Rules` ("3–12 huruf, nombor atau ruang. Gunakan nama samaran, bukan nama sebenar.") | ✅ |
| | G1 | Text box | `Card/Input` (`TMP_InputField`, the saved nickname filled in) | ✅ |
| | B1 / B2 | Save / Skip | `Card/SaveButton` ("Simpan", off until the nickname is valid), `Card/SkipButton` ("Langkau") | ✅ |

🟨 = wired in code and data, waiting for the sound files (now only the music). "Not yet listened to": the clip is
assigned and the sound was seen to start, but nobody has heard it yet.

#### Waste item list

**Status: DRAFT (the 11 October 2026 list, regrouped into the three settings in v1.2, D20, with six items replaced
after the supervisor's content check on 24 October, D45), in the game and awaiting the developer's review of the
Malay text and the ⚠ classifications** (check against SWCorp or recycler guidance before the beta test). Each item
also has the developer's 3D model and Blender render (D46).
Each item is a data asset in `Assets/_Project/Data/Items/`; its names and hint are in the two string tables
(`item.<id>`, `item.<id>.hint`). ★ = `isTricky` (counts towards Sharp Eye).

| Level | # | Id | Item (EN) | Item (BM) | Bin | Hint (EN) |
|---|---|---|---|---|---|---|
| 1 | 1 | `office_paper` | Office paper | Kertas pejabat | Paper | |
| 1 | 2 | `envelope` | Envelope | Sampul surat | Paper | |
| 1 | 3 | `newspaper` | Newspaper | Surat khabar | Paper | |
| 1 | 4 | `drink_can` | Drink can | Tin minuman | Plastic & Metal | |
| 1 | 5 | `plastic_water_bottle` | Plastic water bottle | Botol air plastik | Plastic & Metal | |
| 1 | 6 | `yoghurt_cup` | Yoghurt cup | Cawan yogurt | Plastic & Metal | Rinse it first. |
| 2 | 7 | `cereal_box` | Cereal box | Kotak bijirin | Paper | |
| 2 | 8 | `egg_tray` ★ | Egg tray | Bekas telur kertas | Paper | Made from paper pulp. |
| 2 | 9 | `plastic_milk_bottle` ★ | Plastic milk bottle | Botol susu plastik | Plastic & Metal | It's a plastic bottle, not a paper carton. Rinse it first. |
| 2 | 10 | `cardboard_box` | Cardboard box | Kotak kadbod | Paper | |
| 2 | 11 | `sardine_tin` | Sardine tin | Tin sardin | Plastic & Metal | Rinse it first. |
| 2 | 12 | `biscuit_tin` | Biscuit tin | Tin biskut | Plastic & Metal | |
| 2 | 13 | `detergent_bottle` | Detergent bottle | Botol pencuci | Plastic & Metal | |
| 2 | 14 | `aluminium_tray` ★ | Aluminium food tray (clean) | Bekas aluminium (bersih) | Plastic & Metal | Metal, as long as it's clean. |
| 2 | 15 | `jam_jar` | Jam jar | Balang jem | Glass | |
| 2 | 16 | `soy_sauce_bottle` | Soy sauce bottle | Botol kicap | Glass | |
| 2 | 17 | `coffee_jar` | Coffee jar (glass) | Balang kopi (kaca) | Glass | |
| 2 | 18 | `vinegar_bottle` | Vinegar bottle | Botol cuka | Glass | |
| 3 | 19 | `magazine` | Magazine | Majalah | Paper | |
| 3 | 20 | `paper_bag` | Paper bag | Beg kertas | Paper | |
| 3 | 21 | `toilet_roll_tube` | Toilet roll tube | Tiub tisu tandas | Paper | |
| 3 | 22 | `plastic_food_container` | Plastic food container (rinsed) | Bekas makanan plastik (dibilas) | Plastic & Metal | Rinsed containers can be recycled. |
| 3 | 23 | `fruit_tray` ★ | Clear plastic fruit tray | Dulang buah plastik | Plastic & Metal | Clear plastic food trays can be recycled. |
| 3 | 24 | `shampoo_bottle` | Shampoo bottle | Botol syampu | Plastic & Metal | Rinse it first. |
| 3 | 25 | `glass_bottle` | Glass bottle | Botol kaca | Glass | |
| 3 | 26 | `glass_juice_bottle` | Glass juice bottle | Botol jus kaca | Glass | |
| 3 | 27 | `banana_peel` | Banana peel | Kulit pisang | General Waste | Food waste is not recyclable. |
| 3 | 28 | `leftover_rice` | Leftover rice | Sisa nasi | General Waste | |
| 3 | 29 | `used_tissue` | Used tissue | Tisu terpakai | General Waste | Dirty paper can't be recycled. |
| 3 | 30 | `greasy_pizza_box` ★ | Greasy pizza box | Kotak piza berminyak | General Waste | Oil and food stop paper from being recycled. |
| 3 | 31 | `used_paper_towel` ★ | Used paper towel | Tuala kertas terpakai | General Waste | Dirty, wet paper can't be recycled. |
| 3 | 32 | `paper_coffee_cup` ★ ⚠ | Paper coffee cup | Cawan kopi kertas | General Waste | It has a plastic lining inside. |
| 3 | 33 | `dirty_food_container` ★ | Dirty food container | Bekas makanan kotor | General Waste | Food left inside stops it from being recycled. |
| 3 | 34 | `disposable_diaper` | Disposable diaper | Lampin pakai buang | General Waste | Used diapers are general waste. |
| 3 | 35 | `styrofoam_box` ★ ⚠ | Styrofoam food box | Bekas makanan polistirena | General Waste | Usually not accepted for recycling in Malaysia. |
| 3 | 36 | `plastic_cutlery` ★ | Disposable plastic spoon and fork | Sudu dan garpu plastik | General Waste | Disposable cutlery is usually not recycled. |

Replaced on 24 Oct (D45; sources in the update): milk carton (was Paper, ⚠), empty aerosol can (⚠), receipt (⚠),
broken mirror, broken ceramic plate, chip packet. The Malay names and hints of the six new items are the update's
drafts. Level 2's bins now hold Paper 3, Plastic & Metal 5 and Glass 4 items.

Level 3 look-alike pairs: plastic food container (rinsed) vs dirty food container vs styrofoam box; used paper towel
vs paper bag and magazine (and the greasy pizza box); plastic cutlery and the fruit tray vs the other plastics. Since
v1.2, cereal box (Level 2) vs greasy pizza box are in different levels; Challenge mode mixes all 36.

Removed (D15): AA battery, button battery, old mobile phone, phone charger, broken earphones, printer ink
cartridge, fluorescent tube, leftover paint can, insect spray can.

Guide message format, as implemented in `GuideMessage`: "Item ini dimasukkan ke tong **[bin]**." /
"This item goes in the **[bin]** bin.", then the bin's sentence, then the item's hint if it has one.

| Bin | Colour | Sentence (BM) | Sentence (EN) |
|---|---|---|---|
| Kertas / Paper | Blue | Kertas dan kotak yang bersih dan kering boleh dikitar semula. | Clean, dry paper and cardboard can be recycled. |
| Plastik & Logam / Plastic & Metal | Orange | Botol plastik, bekas plastik dan tin yang sudah dibilas boleh dikitar semula. | Rinsed plastic bottles, plastic containers and cans can be recycled. |
| Kaca / Glass | Brown | Botol dan balang kaca yang kosong boleh dikitar semula. (Until 2026-10-29: "… Cermin dan pinggan pecah tidak boleh.", D45) | Empty glass bottles and jars can be recycled. |
| Sisa Am / General Waste | Neutral dark grey | Sisa makanan dan barang kotor atau bercampur yang tidak boleh dikitar semula dibuang di sini. | Food waste and dirty or mixed items that cannot be recycled go here. |

Results facts (D14; the source is stored in each `LevelData`, not shown in the game):

| Level | Fact (EN) | Source |
|---|---|---|
| 1 | Malaysia recycled 31.5% of its waste in 2021, short of its 40% target for 2025. | Ng et al. (2023) |
| 2 | Malaysia produces an estimated 38,427 tonnes of solid waste a day, about 1.17 kg per person. (BM draft: Malaysia menghasilkan anggaran 38,427 tan sisa pepejal sehari, iaitu kira-kira 1.17 kg bagi setiap orang.) Changed on 2026-10-22 (D36); was "about 39,000 tonnes … every day" (Zainal, 2024) | MIDA (2021) |
| 3 | Food waste is the biggest part of Malaysian household waste, at 30.6%. | Zainal (2024) |

### A8. Asset design → Report 4.4

**v1.9 UI kit, cardboard (D72, 23 Nov 2026).** Fonts: Archivo (Omnibus-Type, Medium, Bold and ExtraBold, from
github.com/Omnibus-Type/Archivo) and Saira Stencil One (Omnibus-Type, from github.com/google/fonts), both SIL Open
Font Licence 1.1, in `Assets/ThirdParty/Archivo/` and `SairaStencilOne/` with a SOURCE.md each; their TextMeshPro font
assets are in `Art/Fonts/`. UI sprites: the kit's `Art/UI/Px_*.png` redrawn as cardboard (and the new `Px_Paper`),
the project's own work, drawn by `ArtSource/UI/make_cardboard_ui.py` (Python, Pillow) after Figma direction V
(https://www.figma.com/design/DbXwJNShXhvWpHKIFiGp2E?node-id=25-2882); `Px_Chalkboard` is still the v1.8 pixel art. The v1.8 pixel sprites, script and
fonts are archived in `Archive/2026-11-23_pixel_ui_kit/`. Process figures for the report: the Figma page with the
directions L–V and screenshots of the game's screens.

**Credits (D82, 2 Dec 2026, Iteration 62).** `Art/UI/Px_IconInfo.png` (the "i" icon of the credits button, 96 × 96,
white on transparent): the project's own work, drawn in Figma beside direction V (frame "Main menu extras · V",
export frame `Export/Px_IconInfo`, node `2028:5153`, on the same 24-unit grid as `Px_IconHelp`) and exported as PNG.
The credits text lists every third-party asset in this section with its source and licence; it is kept in the string
tables (`credits.*`) and written by `Editor/CreditsTool.cs` (`Strings()`). The two **CC BY 4.0** models are credited
in full there, as their licence requires: "Free Low Poly Forest" by purepoly (https://skfb.ly/oq6IA) and "Old red
bicycle" by patrakeevasveta (sketchfab.com), both marked "modified". The names of the developer, the supervisor and
the programme are placeholders (`ASSET_TRACKER.md`). Fonts added later must be added to the credits too (Permanent
Marker was, D83).

**Main menu logo (D83, 2 Dec 2026, Iteration 63).** Font: **Permanent Marker** Regular by Font Diner (Copyright 2010
Font Diner, Inc.), Apache License 2.0, downloaded with the developer's OK from github.com/google/fonts
(`apache/permanentmarker/`) into `Assets/ThirdParty/PermanentMarker/` with `LICENSE.txt` and `SOURCE.md`; made into
`Art/Fonts/PermanentMarker SDF.asset`; used for the main menu logo only and named in the credits. `Art/UI/Px_TitleArrows.png`
(the "this side up" arrows on the logo, 210 × 180): the project's own work, drawn in Figma in direction V and exported
from `Export/Px_TitleArrows` (node `2028:5214`). `Art/UI/Px_IconBook.png` (the Recycling Guide's icon) gained a bookmark
line at its bottom right; the original is archived in `Archive/2026-12-02_book_icon/`.

**Click ripple (D84, 2 Dec 2026, Iteration 64).** `Art/Models/Town/TOWN_ClickRing.png` (256 px) and
`TOWN_ClickChevron.png` (128 px): the project's own work, drawn in Figma in direction V (frame "Main menu extras · V",
components Click/Ring `2028:5087` and Click/Chevron `2028:5091`) and exported from `Export/Px_ClickRing` (`2028:5206`)
and `Export/Px_ClickChevron` (`2028:5210`); white with a dark ink edge, tinted green in the game. Kept in
`Art/Models/Town` (textures on 3D quads with mipmaps), not `Art/UI`. Materials `Art/Materials/Town/TOWN_ClickRing.mat`,
`TOWN_ClickChevron.mat` (URP Unlit, transparent); prefab `Prefabs/Town/Town_TapRipple.prefab`. Sound:
`Audio/SFX/drop_002.ogg` from Kenney's Interface Sounds (CC0), downloaded with the developer's yes on 2 Dec 2026;
only that file was copied into the project.

**Kraft cursor set (D85, 2 Dec 2026, Iteration 65).** `Art/UI/Cursors/Cursor_Default.png`, `Cursor_Hover.png`,
`Cursor_Press.png`, `Cursor_Grab.png`, `Cursor_Drag.png` (48 × 48 px): the project's own work, drawn in Figma in
direction V (frame "Main menu extras · V", components Cursor/Default `2028:4990`, Cursor/Hover `2028:5000`,
Cursor/Press `2028:5010`, Cursor/Grab `2028:5031`, Cursor/Drag `2028:5065`; the two hands redrawn once at the
developer's word) and exported from `Export/Cursor_Default` … `Export/Cursor_Drag` (`2028:5158`–`2028:5162`).
Imported as Texture Type Cursor (readable, no mipmaps, uncompressed, point filter); kept in a folder of their own
because `Art/UI/Px_*` pictures become sprites. Their hotspots are in `Data/Config/CursorConfig.asset`. Final art,
not placeholders.

**The sky island (D86, 3–4 Dec 2026, Iteration 69).** Modelled by Claude in Blender's background mode (`BlenderSource/Dioramas/build_sky_island.py`, `sky_island_assets.py`, `run_sky_island.py`, with the shared `dio_kit.py`), checked with the blender-asset-qa report and by the developer from screenshots, exported as `Art/Models/Dioramas/Diorama_SkyIsland.fbx` (18.8 MB, 400,659 triangles in Unity): the islands, the bridge and its parapets, the tower and its door, the pond and its rocks, the trails, the bench and sign, three pots and a slat crate, the floating rocks and clouds. Imported, CC0, from Poly Haven (`Assets/ThirdParty/PolyHaven/SOURCE.md`): eight models (Island Tree 02, Flower Gazania, Periwinkle Plant, Celandine 01, Dandelion 01, Fern 02, Wooden Lantern 01, Rock Moss Set 01), thinned in Blender and baked into the island's FBX, and seven surface textures (Castle Wall Slates, Aerial Rocks 02, Leafy Grass, Red Slate Roof Tiles 01, Old Planks 02, Stone Pathway, Rocky Trail); every author is named in the credits. Our own: the water shader (`Art/Shaders/Water.shader`) and its streak picture (`Art/Models/Dioramas/SkyIsland/T_SKY_WaterStreaks.png`), and the wind (`Audio/Ambience/amb_wind_sky_island.wav`, made by `ArtSource/Audio/make_wind_ambience.py`). The player figure (`PH_Character_Player.fbx`, still a placeholder) is v3, 26,560 triangles. Removed at the developer's request: the waterfall (archived in `Archive/2026-12-03_sky_island_waterfall/`) and the leaf bushes (generated, nothing to archive). `ASSET_TRACKER.md` DIO-08 to DIO-11, AU-07, ENC-10.

**Contamination sounds (D89, 3 Dec 2026, Iteration 67).** No new file: `AudioConfig` → Bin Contaminated uses
`Audio/SFX/lowDown.ogg` (also the missed item's sound) and Bin Cleaned `Audio/SFX/maximize_004.ogg` (also the golden
item's), both Kenney CC0 already in the project. Placeholders until distinct sounds are chosen (`ASSET_TRACKER.md`
AU-06). The contaminated bin's look uses no new art: a tint and a glow from `PlayFieldConfig`.

**Bin labels (D88, 2 Dec 2026, Iteration 66).** `Art/Models/Bins/BinLabel_<NAME>.png` (Marker Sticker) and
`BinLabel_<NAME>_Stencil.png` (Stencil Spray), 640 × 880 each, for Paper, Plastic & Metal, Glass and General Waste: the
project's own work, drawn in Figma with Claude's help through the Figma connection and checked by the developer (file
"Recreo - Bin labels v4", section *Bin labels v7 (in the game)*, built by
`BlenderSource/Recreo3DAssets/Scripts/bin_labels_v7.js`). Fonts: Permanent Marker (Apache 2.0, already in the credits)
and Saira Stencil One (SIL OFL). They replace the D67 stickers (`Art/Bins/BinSticker_*.png`, archived in
`Archive/2026-12-02_bin_stickers_D67/`) and the bins v4 wordless labels (`Archive/2026-12-02_bin_labels_v4/`). Final art
for the beta. Process figures for the report: the voxel (v5), flat (v6) and hand-made (v7) trials in
`Screenshot/bin_labels_v5_voxel.png`, `bin_labels_v6_AB.png`, `bin_labels_v7_trials.png`, and the final set in
`bin_labels_v7.png`.

**Bin labels, import settings (3 Dec 2026, Iteration 68).** The eight label pictures now have mipmaps (Trilinear,
anisotropic 4), so their text shrinks cleanly into the bins' render textures; the pictures themselves are unchanged.
Before and after: `Screenshot/bin_labels_crisp_before_after.png`, `bin_labels_crisp_level3.png`.

**The practice room's cabinet (2 Dec 2026, Iteration 66).** Poly Haven's "Painted Wooden Cabinet" (CC0) in
`Diorama_Practice.blend` keeps its shape but no longer its baked photo colours: `practice_cabinet_paint.py` gives it
flat colours (off-white paint, a dark wood top, dark metal handles), because the baked chipped paint read as patchy
white in the game.

**v1.8 UI kit (D68, 14 Nov 2026; replaced by D72).** Fonts: Pixelify Sans Regular and Bold (Stefie Justprince, from
github.com/eifetx/Pixelify-Sans) and Press Start 2P (CodeMan38, from Google Fonts), both SIL Open Font Licence 1.1,
in `Assets/ThirdParty/` with a SOURCE.md each; their TextMeshPro font assets are in `Art/Fonts/`. UI sprites: 23
pixel-art PNGs in `Art/UI/Px_*.png`, the project's own work, drawn by `ArtSource/UI/make_pixel_ui.py` (Python, Pillow)
after mockup direction H. Process figures for the report: the Figma file with the eleven directions
(https://www.figma.com/design/gkltyihLhYdBZ1I8FlKvZn) and a contact sheet of the sprites. The placeholders `PH_RoundedRect`,
`PH_Circle`, `PH_Ring`, `PH_Star` and the icon placeholders are no longer used by any prefab or scene (still in
`Art/Placeholder/`; archive them once the developer has seen the kit).

**Working list:** `ASSET_TRACKER.md` (8 Nov 2026) lists every placeholder and asset to update, where it is used, what
to use to replace it, and how to swap it in. This section stays the record for the report: when an asset is replaced,
fill its row here (tool, source, licence, process screenshot).

The sample report shows the asset creation process (design-tool screenshots of the main page,
characters, buttons). With AI art (D19), the process screenshots are: the prompt and the generated
options in the AI tool, then any clean-up in the image editor. Capture these, and Audacity screenshots,
while making the real assets.

| Asset | Type | Tool | Placeholder or final | Process screenshot | Status |
|---|---|---|---|---|---|
| Backgrounds (menu, Challenge, Recycling Guide and other screens) | Sprite | AI image tool | Placeholder (flat colours) | ⬜ | 🟨 |
| Setting backgrounds ×3 (M4: campus, home kitchen, gotong-royong) | Sprite | AI image tool | Placeholder CC0 photos (table below) | ⬜ | 🟨 |
| Bins (×4: Paper, Plastic & Metal, Glass, General Waste) | 3D model (FBX) + still picture (PNG) | Blender 4.4.3 (modelled by the developer; `recreo_bins_v2.blend`, `FBX/Bins_v2/`); stills rendered in Unity | **Final** (D46): live 3D in play with an opening lid (`Art/Models/Bins/`, D48); still pictures `Art/Bins/Bin_<category>.png` (512 × 512, lid shut, no English title) for the menu and How to Play. Until 2026-10-29: `PH_Bin`, tinted per bin | ⬜ (Blender screenshots) | ✅ |
| Bins v3 (10 Nov 2026): logo, polish, dirty and full versions (12 FBX, 4 logo PNG) | 3D model (FBX) + logo image (PNG) + still picture (PNG) | Blender 4.4.3 (added by Claude through the Blender MCP on top of the developer's v2 bins, for the developer to check; `recreo_bins_v3.blend`, `Scripts/build_bins_v3.py`, `Scripts/bin_logos.py`, `FBX/Bins_v3/`); stills rendered in Unity | Final, to review: `Art/Models/Bins/Bin_<NAME>.fbx`, `_Dirty.fbx`, `_Full.fbx`, `BinLogo_<NAME>.png` (swap the PNG to change a logo); v2 in `Archive/2026-11-10_bins_v2/` | ⬜ (Blender screenshots) | 🟨 seen in Edit Mode (logo, hinge, stills); ⚠️ not seen in Play |
| Bin logo pictures, version 2 (10 Nov 2026, Iteration 29) | PNG ×4 (512 × 512) + a contact sheet of the 12 bins | Drawn from flat shapes by `Scripts/bin_logos.py` (run in Blender); contact sheet rendered in Blender (Workbench) | Final, to review: `Art/Models/Bins/BinLogo_<NAME>.png`; the first set in `Archive/2026-11-10_logos_v1/`; sheet in `BlenderSource/Recreo3DAssets/Renders/Bins_v3/` | ✅ the contact sheet can serve as the process picture | 🟨 seen as pictures and on the bins in Blender; ⚠️ not seen in Play; the bin stills `Art/Bins/` not rendered again yet |
| Waste items (×36) | 3D model (FBX, textures) + render (PNG) | Blender 4.4.3 (generated with Claude's help through a Blender add-on, checked by the developer; D46 corrected 31 Oct) | **Final** (D46): live 3D in play (`Art/Models/Items/`, 38 textures, D48); the developer's 512 × 512 renders in `Art/Items/` for the Recycling Guide and How to Play. Placeholder free-licence photos until 2026-10-29 (D33; archived, see below) | ⬜ (Blender screenshots) | ✅ |
| 3D materials (×109) | Material | Unity (extracted from the FBX files as URP Lit) | 8 set to transparent by hand (the PET water bottle, glass, the rinsed and dirty containers, the fruit tray, the vinegar liquid); may need tuning by eye | — | 🟨 |
| Timer outline shader (D48) | Shader + material | Unity (written by hand, `Art/Shaders/ItemOutline.shader`, `Art/Materials/M_ItemOutline.mat` since 4 Nov) | Final | — | ✅ |
| Visual effects shaders (D58) | Shaders + material | Unity (written by hand: `Art/Shaders/Toon.shader` `Recreo/3D/Toon`, `SoftShadow.shader` + `M_SoftShadow.mat`); the studio reflection is made in code | Final (values tunable in the Sandbox) | — | ✅ |
| Menu look shaders and profile (D59) | Shaders + materials + Volume profile | Unity (written by hand: `Art/Shaders/UiShadowed.shader` + `M_UiShadowed.mat`, `Backdrop.shader` + `M_Backdrop.mat`; `Data/Config/MenuPostProfile.asset`) | Final (values tunable in the Sandbox; re-tune the colour grading with the final art) | — | ✅ |
| Toon style templates and shaders (D60) | Materials, shaders, packages | `Art/Materials/ToonStyles/TS_*.mat` (5); `Art/Shaders/ToonCelInk.shader` (written by hand); **Unity Toon Shader** 0.16.1-preview (Unity Technologies, Unity Companion License, package); **NiloCat Toon Lit** (ColinLeung-NiloCat, MIT, commit fbe276e, `Assets/ThirdParty/NiloCatToonLit/`); **DELTation Toon** 0.4.8 (Vladislav Kantaev, MIT, git package, commit 6981f7d). Credits and sources in `Assets/ThirdParty/*/SOURCE.md` | For testing; the developer picks one | — | ✅ |
| Menu bin render textures (D60) | Render texture assets | `Art/RenderTextures/RT_MenuBin_<Category>.renderTexture` (640 × 800, 4× MSAA, mipmaps), made by Recreo → Tools → Rebuild main menu bin rigs | Final | — | ✅ |
| Play field bin render textures (8 Nov 2026, editor-first) | Render texture assets | `Art/RenderTextures/RT_PlayBin_{Paper,PlasticMetal,Glass,General}.renderTexture` (made by Recreo → Tools → Rebuild play field bin rigs; shared by Gameplay and Challenge) | Final | — | ✅ seen in Edit Mode and Play (8 Nov) |
| 3D diorama backgrounds (D66) | Blender scenes (FBX) + shaders, materials, render textures, post profiles, a renderer | Blender 4.4.3 (built by Claude through the Blender MCP, reviewed by the developer; `BlenderSource/Dioramas/`, brief `BlenderSource/PROMPT_dioramas.md`); Unity (written by hand: `Diorama.shader`, `DioramaView.shader`) | **All four built** (Iterations 24–28). After Iteration 28 (10 Nov): menu about 342k triangles, campus 349k, kitchen 235k, gotong-royong 279k; after Iteration 37 (14 Nov) the menu 427,745 (its props reworked for the v1.8 camera shots), after Iteration 38 440,169 (curved awnings, hollow boxes); to review by the developer (`ASSET_TRACKER.md` DIO-01 to DIO-04) | ⬜ (Blender and Unity screenshots to take for §4.4) | 🟨 seen in Edit Mode and Play up to Iteration 27 (8 Nov); the Iteration 28 versions checked in Blender and rebuilt in Unity, ⚠️ not seen in Play |
| Pixel Cel, pixel-sample and liquid shaders (D61, D62) | Shaders + materials | Unity (written by hand: `Art/Shaders/ToonPixelCel.shader` + `TS_RecreoPixelCel.mat`, `PixelSample.shader` + `M_PixelSample.mat`, `LiquidFill.shader` + `M_LiquidFill.mat`; `ItemOutline.shader` and `UiShadowed.shader` extended) | Final (values to tune in Sandbox → Visual Effects → Selected style settings) | — | ✅ Pixel Cel and pixel sample seen in Play (4 Nov); ⚠️ liquid |
| UI sparkle (D62, D64) | Prefab + material | `Prefabs/UI/UI_SparkleBurst.prefab` (UI Particle + a ParticleSystem), `Art/Materials/M_UiSparkle.mat` (UI/Default with the placeholder `PH_Star`) | Placeholder star | — | ⚠️ |
| Polish packages (D61–D64) | Packages (git) | **UIEffect** 5.11.7 (shine on the Freeze icon), **ParticleEffectForUGUI** (UI Particle) 4.14.2 (sparkles), **SoftMaskForUGUI** 3.6.5 (installed for soft list edges, not used yet), all by mob-sakai, MIT licence, from GitHub; **Unity Recorder** 5.1.7 (Unity, for recording gameplay videos; Editor only) | Tools | — | ✅ installed, compile |
| Full-bin sounds (D64) | Audio (OGG) | Kenney CC0 (already in the project): `lowThreeTone.ogg` (bin full), `maximize_006.ogg` (bin emptied) | Placeholder | — | ⚠️ not heard |
| Dirty and full bin models (D64) | 3D models (FBX) | Blender (the developer; prompt in `BlenderSource/PROMPT_bins_v3_logos_dirty_full.md`, also adding logos to the bins) | Not made yet: a dirt tint stands in | ⬜ | ⬜ |
| 3D renderer (D48) | URP renderer asset | Unity (`Assets/Settings/Renderer3D.asset`, renderer index 1; layer `Models3D`) | Final | — | ✅ |
| The developer's Blender working folder | .blend files, renders, FBX exports, `BLENDER_ASSET_LOG.md` | Blender | Kept as the developer's working copy; since 4 Nov 2026 in `BlenderSource/` at the project root, outside Assets (was `Assets/_Project/Recreo3DAsset/`); the game uses the copies above | — | — |
| Buttons and icons | Sprite | AI image tool or image editor | Placeholder (`PH_RoundedRect`, `PH_Circle`, `PH_Pause`, `PH_Lock`, and since 2026-10-17 `PH_Trophy`, `PH_Gear`, `PH_Question` for the menu icons; since 2026-10-25 `PH_Podium`, the Leaderboard icon, generated with Python like the others; since 2026-10-31 `PH_Ring` (the skill check ring, the token's timer and the Freeze meter) and `PH_Snowflake`, the Freeze button, D53, D56, D57; the token is `PH_Circle` + `PH_Star`) | ⬜ | 🟨 |
| Feedback icons (correct, error), stars, achievement star | Sprite | AI image tool or image editor | Placeholder (`PH_Star`; `PH_Check` and `PH_Cross` were only used by the popup, removed in D30) | ⬜ | 🟨 |
| Golden item glow (D40) | Sprite | Python (Pillow), generated | Placeholder `PH_Glow` (a soft white round glow, tinted orange-gold in Unity; added 2026-10-24) | — | 🟨 |
| Background music (menu, gameplay, Challenge) | Audio | CC0 music loops (OpenGameArt) | Three MintoDog CC0 loops, chosen by the developer on 2026-10-22 from the Iteration 11 candidates (table below); not yet listened to | — | 🟨 |
| SFX: one slot per event (33 since v1.6, D35), e.g. click, pick up, correct, wrong, guide, missed, streak, combo, golden item, countdown, clock low, time up, level complete, Challenge over, new record, achievement, star, new best, rank up, the skill check token, hit, miss, done and perfect, mystery item, Freeze earned and used, rescue | Audio | Kenney CC0 packs (Audacity if edited) | Kenney sounds in 30 slots (table below); hover, item appears and item warning empty on purpose; to be listened to and possibly swapped | ⬜ | 🟨 |
| Fonts (display, body) | Font | — | Default TMP (LiberationSans) | — | 🟨 |
| String tables (BM, EN), 198 entries each (v1.5: 12 item keys swapped, 3 contamination keys removed, the Glass sentence changed; v1.6: +6 for End Game, the end-card nickname, Perfect drop, Mystery and Rescue, −2 for Change nickname, and one reworded; then for the skill check +7, −1 (`feedback.perfect`), and `leaderboard.empty` reworded) | Data | Unity | Draft; BM to be reviewed | — | 🟨 |
| Scenes: MainMenu, HowToPlay, Gameplay, Challenge, RecyclingGuide, Achievements, Settings, and since v1.4 Leaderboard | Scene | Unity | — | — | ✅ |
| UI prefabs (15 since v1.6 with `UI_SkillToken` and `UI_SkillCheckPanel`; incl. `UI_GuideCard` and, since v1.4, `UI_AudioSettings`, `UI_NicknamePanel` and `UI_LeaderboardRow`) | Prefab | Unity | — | — | ✅ |
| `RankConfig` (rank titles, D38) | Data | Unity | — | — | ✅ |
| `Systems` (incl. overlay canvas) | Prefab (Resources) | Unity | — | — | ✅ |

Art direction for the real assets: the players are adults, so a clean, flat, modern style with clear icons
rather than a children's style. The four bins must differ by colour **and** label.

AI art plan (D19; since D46 only for the backgrounds, buttons and icons: the items and bins are the developer's Blender
models):
- Choose one AI image tool and check that its terms allow use in an academic project. Record its name and
  version in A1.
- Write one fixed **style prompt** and reuse it for every asset so the set looks consistent. Item sprites:
  one object, plain or transparent background, the same angle and lighting.
- Keep every prompt and the date (a simple list is enough) for the AI-use disclosure and for the 4.4
  process screenshots.
- Check every item image against the real object: an AI image of a "milk carton" or "aerosol can" must look
  like the Malaysian product players actually see.

Placeholder photo backgrounds (D19): only photos whose licence allows free reuse, such as Pexels, Unsplash,
or CC0 / public-domain images on Wikimedia Commons. Record each one below **before** it goes into the game.
Gameplay backgrounds get a dark or blurred overlay so the bins and items stay readable. All photos are
replaced by the final art.

| File | Used for | Source URL | Author | Licence | Added |
|---|---|---|---|---|---|
| `Art/Placeholder/Backgrounds/BG_Campus.jpg` | Level 1, university campus | https://commons.wikimedia.org/wiki/File:IIUM_03122025_04.jpg | Azrifrb | CC0 1.0 | 2026-10-11 |
| `Art/Placeholder/Backgrounds/BG_Kitchen.jpg` | Level 2, home kitchen | https://commons.wikimedia.org/wiki/File:Blue_white_kitchen_interior_(Unsplash).jpg (originally https://unsplash.com/photos/kdwahpWYfQo) | NeONBRAND | CC0 1.0 | 2026-10-11 |
| `Art/Placeholder/Backgrounds/BG_GotongRoyong.jpg` | Level 3, gotong-royong (a park in Kuala Lumpur) | https://commons.wikimedia.org/wiki/File:Bukit_Kiara_Park_3.jpg | Slleong | CC0 1.0 | 2026-10-11 |

All three were downloaded from Wikimedia Commons at 1920 px wide; the licence is the one on each file page.
CC0 needs no credit, but the sources are listed so the report can show where the placeholders came from. The
campus photo shows a real Malaysian university (no name or logo in view); the final AI art should be a generic
campus.

Placeholder item pictures (D33), 2026-10-17 to 2026-10-29: 36 free-licence photos from Wikimedia Commons (public
domain, CC0, CC BY, CC BY-SA), cropped square. They were replaced by the developer's Blender renders (D46) and moved,
with their `.meta` files, to `Archive/2026-10-24_item_photos/` at the project root; their sources, authors and licences
are in the Git history of this file (commit `aa737ee`) if the report needs them. Since no photo is in the game any
more, the CC BY and CC BY-SA credit requirement no longer applies to the items.

Sound effects (D33), added 2026-10-17: Kenney (kenney.nl), packs *Interface Sounds*, *Digital Audio* and
*Music Jingles*, all CC0 1.0 (no credit required; the pack licence is kept in `Audio/SFX/Kenney_License.txt`).
Chosen by name and length, **not yet listened to**.

| File (`Audio/SFX/`) | Used for | Pack | Length |
|---|---|---|---|
| `confirmation_001.ogg` | Correct drop | Interface Sounds | 0.29 s |
| `error_008.ogg` | Wrong drop | Interface Sounds | 0.14 s |
| `click_001.ogg` | Button click | Interface Sounds | 0.10 s |
| `lowDown.ogg` | Missed item | Digital Audio | 0.78 s |
| `bong_001.ogg` | Countdown "3, 2, 1" | Interface Sounds | 0.12 s |
| `highUp.ogg` | Countdown "Mula!" | Digital Audio | 0.55 s |
| `jingles_PIZZI01.ogg` | Level complete | Music Jingles | 1.00 s |
| `pluck_001.ogg` | Picking up an item (added 2026-10-18) | Interface Sounds | 0.10 s |
| `question_001.ogg` | The guide appears | Interface Sounds | 0.49 s |
| `maximize_006.ogg` | Streak message | Interface Sounds | 0.38 s |
| `switch_002.ogg` | Clock turns red (10 s left) | Interface Sounds | 0.61 s |
| `lowThreeTone.ogg` | Time up | Digital Audio | 1.02 s |
| `jingles_NES05.ogg` | Challenge run over | Music Jingles | 0.91 s |
| `jingles_STEEL01.ogg` | Challenge new best score | Music Jingles | 1.38 s |
| `jingles_STEEL00.ogg` | Achievement pop-up | Music Jingles | 0.93 s |
| `glass_001.ogg` | Recycling Guide card unlocked | Interface Sounds | 0.28 s |
| `glass_002.ogg` | A lit star on the results card (added 2026-10-25, D37) | Interface Sounds | 0.13 s |
| `jingles_PIZZI04.ogg` | "New best!" badge (added 2026-10-25) | Music Jingles | 0.56 s |
| `powerUp7.ogg` | "Rank up!" badge (added 2026-10-25) | Digital Audio | 0.52 s |
| `phaserUp3.ogg` | Challenge combo starts (added 2026-10-25, D40) | Digital Audio | 0.52 s |
| `maximize_004.ogg` | A golden item appears (added 2026-10-25, D40) | Interface Sounds | 0.42 s |
| `confirmation_003.ogg` | A skill check hit (added 2026-10-31 for the Perfect drop, D51; the slot became `skillHit`, D56) | Interface Sounds | 0.32 s |
| `maximize_008.ogg` | A skill check token appears (added 2026-10-31, D56) | Interface Sounds | 0.23 s |
| `error_004.ogg` | A skill check miss (added 2026-10-31, D56) | Interface Sounds | 0.10 s |
| `jingles_PIZZI05.ogg` | A skill check ends with 1–4 hits (added 2026-10-31, D56) | Music Jingles | 0.54 s |
| `jingles_STEEL05.ogg` | A skill check ends 5/5 (added 2026-10-31, D56) | Music Jingles | 0.94 s |
| `question_002.ogg` | A mystery item appears (added 2026-10-31, D52) | Interface Sounds | 0.33 s |
| `powerUp2.ogg` | A Freeze is earned (added 2026-10-31, D53) | Digital Audio | 0.47 s |
| `glass_005.ogg` | A Freeze starts (added 2026-10-31, D53) | Interface Sounds | 0.11 s |
| `pepSound1.ogg` | A missed item is rescued (added 2026-10-31, D54) | Digital Audio | 0.52 s |
| `drop_002.ogg` | A tap in the walkable town sends the player walking (added 2026-12-02, D84; volume 0.45) | Interface Sounds | 0.19 s |

Background music, added 2026-10-22 (the developer chose the MintoDog set from the Iteration 11 candidates). All from
MintoDog's "For Puzzle Game" collection on OpenGameArt, **CC0** (no credit required), downloaded as OGG and imported
with Load Type *Streaming* and Vorbis compression. Not yet listened to by the developer.

| File (`Audio/Music/`) | Slot | Source | Author | Licence | Length | Added |
|---|---|---|---|---|---|---|
| `cozy_puzzle_title_bpm95.ogg` | menuMusic | https://opengameart.org/content/cozy-puzzle-title | MintoDog | CC0 | 60.6 s | 2026-10-22 |
| `cozy_puzzle_in-game_2_bpm90.ogg` | gameplayMusic | https://opengameart.org/content/cozy-puzzle-in-game-2 | MintoDog | CC0 | 128.0 s | 2026-10-22 |
| `sci-fi_puzzle_in-game_1_bpm138.ogg` | challengeMusic | https://opengameart.org/content/sci-fi-puzzle-in-game-1 | MintoDog | CC0 | 139.1 s | 2026-10-22 |

To swap in real art: assign the sprite to the item's `WasteItemData.icon`, or to the Image in the prefab.
Once `Art/Placeholder/` can be deleted without "Missing" references appearing, all placeholders are gone.

### A9. Implementation of the ARCS model → Report 4.5

The sample report maps each component of its learning model to a game screenshot with a paragraph. Recreo's
framework is **Keller's ARCS model** (D55, 31 Oct 2026; report v11 §2.3.5, Table 2.2 and Figure 2.5), which replaces
the IPO model the earlier notes used. ARCS has four parts, each with three subcategories (Keller, 2010). The tables
below map every feature to the subcategory it serves, so each row can become a screenshot with a paragraph. The same
four parts are what the RIMMS questionnaire measures (3 items each; report Table 3.11 in v11, check the numbering in the
final report), so Chapter 5's results (Part B) can be read against these features.

**Attention: catching and keeping the player's interest**

| Subcategory | Realised in Recreo by | Script(s) / asset(s) | Screenshot | Status |
|---|---|---|---|---|
| A1 Perceptual arousal (surprise, sensory change) | The camera flying through the town between the menu screens (D69); 3D diorama backgrounds with gentle motion, glowing lamps and a tilt-shift miniature look (D66); live 3D items that spin, bin lids that open on drag-over and the draining timer outline (D48), drawn with toon shading, studio lighting and soft shadows (D58); menus with soft shadows, a backdrop, live 3D bins and post-processing (D59); a choice of cartoon styles (D60) and the pixel-art look with ink on the models and the UI (D61); the Freeze button's liquid, glow and sparkle (D62); points, "Salah" and "Terlepas!" bursting over the bins (D30); the golden item's glow and sparkle (D40); UI animation (D37); the skill check's sudden pause and its overlay (D56); sound effects and music | `ModelStage`, `VisualEffectsConfig`, `Toon` shader, `ModelShadowView`, `DraggableItemView`, `BinView`, `ItemOutline` shader, `UiTween`, `GameAudio`, `AudioConfig` | ⬜ | ✅ |
| A2 Inquiry arousal (curiosity, a problem to solve) | **Mystery items** (silhouettes, D52); look-alike "tricky" items; the skill check token: what does it give? (D56); locked Recycling Guide cards; "Tahukah anda?" facts on the results | `LevelModel.TryMakeMystery`, `SkillCheck`, `RecyclingGuideView`, `LevelData` (facts) | ⬜ | ✅ |
| A3 Variability (changing pace and format) | Items appear at random spots and vanish (D27); three real-life settings (M4); two modes, Journey and Challenge (M3); Challenge's difficulty steps, combo and golden items (D29, D40); the skill check, Freeze and Rescue change the rhythm (D53, D54, D56); bins that fill up and must be emptied with a skill check (D64) | `ItemField`, `SpawnPositions`, `SceneryView`, `ChallengeModel`, `FreezeController`, `SkillCheckController` | ⬜ | ✅ |

**Relevance: connecting the game to what the player knows and wants**

| Subcategory | Realised in Recreo by | Script(s) / asset(s) | Screenshot | Status |
|---|---|---|---|---|
| R1 Goal orientation (clear goals and their use) | Each level's goal (sort every item, stars for first-try accuracy); achievements; personal bests and rank titles (D38); completing the Recycling Guide; the Freeze meter shows the next goal (D57) | `StarRating`, `AchievementTracker`, `PersonalBests`, `RankTitle`, `RecyclingGuideTracker` | ⬜ | ✅ |
| R2 Motive matching (fits adults' motives) | A choice of play style: Journey (learn the bins) or Challenge (score attack); a device leaderboard with a nickname (D41, D50); optional skill (the skill check, D56) and strategy (when to Freeze) for players who want more | `MainMenuController` (mode choice), `ChallengeController`, `LeaderboardModel`, `NicknamePrompt` | ⬜ | ✅ |
| R3 Familiarity (links to everyday experience) | A UI made of recycled cardboard, like a shipping box, for a game about recycling, in a grown-up style for adults (D72); Malaysia's four recycling bins and their colours (D10); 36 everyday household items; campus, home kitchen and gotong-royong settings (M4); Malay by default (D13); Malaysian recycling facts (D14) | `CategoryCatalog`, `WasteItemData`, `LevelData`, string tables | ⬜ | ✅ |

**Confidence: helping the player expect to succeed, and feel in control**

| Subcategory | Realised in Recreo by | Script(s) / asset(s) | Screenshot | Status |
|---|---|---|---|---|
| C1 Learning requirements (what success looks like) | How to Play (the four bins and their sentences, a drag to try); "3, 2, 1, Mula!"; the Challenge rules line; the guide explaining each repeated mistake (D7); a red glow on the wrong bin and a green glow on the right one (D63) | HowToPlay scene, `CountdownView`, `GuideMessage`, `HintView` | ⬜ | ✅ |
| C2 Success opportunities (challenge that grows) | Bins introduced 2 → 3 → 4 across the levels, Level 1 as a warm-up; partial points on a retry (+5, +2, D8); the guide before elimination; a missed item can be rescued (D54) | `LevelData` ×3, `LevelModel`, `ItemFieldPresenter` | ⬜ | ✅ |
| C3 Personal control (success comes from the player's choices) | Sort the items in any order; Freeze when the player chooses, with its meter showing how close it is (D53, D57, D62); when to empty a full bin (D64); whether to take the skill check (D56); the rescue tap (D54); pause, Restart, Retry Level and End Game (D34, D42, D49); Reduce animations, sound sliders and language | `DraggableItemView`, `FreezeController`, `PauseController`, `SettingsController` | ⬜ | ✅ |

**Satisfaction: making success feel rewarding and fair**

| Subcategory | Realised in Recreo by | Script(s) / asset(s) | Screenshot | Status |
|---|---|---|---|---|
| S1 Intrinsic reinforcement (enjoying the success itself) | Recycling Guide cards unlocked by the player's own first-try sorts (M2); the streak message; the green pips of a skill check; the results reveal | `RecyclingGuideTracker`, `StreakView`, `BinView`, `ResultsView` | ⬜ | ✅ |
| S2 Extrinsic rewards (points, badges) | Points, time bonus and stars; achievements and their toasts; "New best!" and "Rank up!" badges (D38); combo and golden items (D40); the skill check multiplier (D56) and the mystery bonus (D52); the leaderboard place | `ScoreModel`, `LevelResult`, `AchievementToastView`, `ResultsView`, `ChallengeModel` | ⬜ | ✅ |
| S3 Equity (consistent, fair rules) | The same rules and numbers for every player (10 / 5 / 2 points, stars from first-try accuracy, the guide rule), shown in How to Play and the Challenge rules line; a rescued item earns only half; an ended level isn't a finish (D49); every value in one place (the Sandbox) | `ScoringConfig`, `ChallengeConfig`, `LevelModel`, `ChallengeModel` | ⬜ | ✅ |

**The tutorial (D81, 1 Dec 2026)** adds to **C1 learning requirements** (each rule is shown, with a pointing hand,
just before the player needs it; bins arrive one at a time), **C2 success opportunities** (each lesson's goal is small
and achievable; a lesson whose items are gone starts again and is passed after a few tries; the guide appears on the
first mistake), **C3 personal control** (Skip, replay from How to Play) and **S2 extrinsic rewards** (the "Sedia
Mengasing / Ready to Sort" achievement at the door). Scripts: `TutorialController`, `TutorialLessonSequence`,
`TutorialOverlayView`; the lessons in `Data/Tutorial/`.

**The credits (D82, 2 Dec 2026)** have no ARCS role: they are there because the CC BY 4.0 licences require them and as
good practice for the other assets, so they are left out of the tables above.

**The main menu logo (D83, 2 Dec 2026)** belongs with the menu look (D59, D72) under **Attention (A1, perceptual
arousal)**: a hand-made, taped-up title is the first thing the player sees. It adds no mechanic and is not measured on
its own.

**The click ripple and tap sound (D84, 2 Dec 2026)** belong under **Confidence (feeling in control)**:
each tap in the walkable town is answered at once, with a mark where the player will walk and a sound,
so the player knows the game understood them before the figure has turned. With Reduce animations only the sound
is left. Not measured on its own.

**The kraft cursor set (D85, 2 Dec 2026)** belongs under **Confidence (feeling in control)**, with a little
**Attention (A1)**: the cursor changes before the click, so the player can see what a click will do (a green arrow
over anything that responds, an open hand over an item to pick up, a closed hand while carrying it), and its kraft
look matches the rest of the kit. Windows only. Not measured on its own.

**The bin labels on the 3D bins (D88, 2 Dec 2026)** belong under **Confidence (C1, learning requirements)**, like
D67 before them: the player sees at a glance which bin takes what (the icon of what goes in, the bin's name, its
colour), now on the bin itself; and a little **Attention (A1)**: a hand-made marker sticker or a sprayed stencil, not a
corporate decal. Not measured on its own. Since 3 Dec 2026 (Iteration 68) the name on the label is also readable in
the pixel look, which this Confidence point depends on: before the fix it broke into blocks (defect 50).

**Batch contamination and the collection report (D89, 3 Dec 2026)** belong mainly under **Relevance (R1, goal
orientation; R3, familiarity)**: a contaminated bin sends its whole batch to landfill, which is what happens to a
contaminated recycling batch in real life, so a wrong sort now has the consequence the game teaches about; and under
**Confidence (C3, personal control)**: the dirt builds up one visible step at a time, so the player sees the risk
before the bin is lost and can stop it; the report then lists each mistake with its right bin. A little
**Satisfaction (S3, equity)**: the loss is the bin's own batch, shown as "−N", not a hidden penalty. Not measured on its
own.

**The tutorial's sky island (D86, 3–4 Dec 2026)** belongs mainly under **Confidence (C1, learning requirements; C2, success opportunities)**: the first two lessons ask for one thing each (walk by tapping, open a place's card), with a pointer and before any sorting, so the player starts with two easy successes that the walkable town then asks for again; and under **Attention (A1, perceptual arousal; A2, inquiry arousal)**: a new, living place (floating islands, moving water, wind, bobbing rocks, a gently moving camera) opens the tutorial, and the tower's door invites the player in. A little **Confidence (C3, personal control)**: Skip is always there, and Reduce animations steadies the camera. The developer's aim was that the player should "feel relaxed". Not measured on its own.

Motivation through these four parts is the **only outcome evaluated** (D17), with RIMMS in the beta test (Part B).
Sorting accuracy (stars) and the guide's explanations are built in but not formally measured, so the report should
present them as design features, not as results.

Screenshots stay ⬜ until the real art is in; placeholder screenshots are not suitable for the report.

### A10. Alpha testing (black-box) → Report 4.6 (or 5.x, confirm with supervisor)

The sample report has no functional testing section, but Recreo's Chapter 3 commits to one (Table 3.6).

**Method (2026-10-11):** Unity Editor Play Mode, Game view at 16:9 (868×488), placeholder art, Malay
unless stated. Drags used real Input System mouse events, one per frame, through Unity's EventSystem;
button clicks used the MCP click tool. Two test shortcuts, both disclosed: jumping straight to Level 3,
and fast-forwarding the Level 3 timer to 0:00 instead of waiting 2 minutes.

| Test ID | Function | Input / action | Expected result | Actual result | Pass/Fail | Date |
|---|---|---|---|---|---|---|
| TC01 | Start game | Click Play on the main menu | Level 1 loads and the first waste item is displayed | Level 1 with "Skor: 0", "Tahap 1", 1:00 timer, the Kertas and Plastik & Logam bins and the first item | Pass | 2026-10-11 |
| TC02 | Correct sort | Drag an item into its matching bin | Points awarded, positive feedback shown | "Betul!" with green tick; +10 on a first try, +5 on a second try, +2 on a 4th try | Pass | 2026-10-11 |
| TC03 | Incorrect sort | Drag an item into a non-matching bin | Error cue shown, no points awarded | "Salah" with red cross; score unchanged; the same item returned for another try | Pass | 2026-10-11 |
| TC04 | Score update | Complete several correct sorts | On-screen score increases by the correct amount | Perfect run: 80 / 120 / 160 items score. Second run, Level 3: 152 (2 + 15 × 10). All match hand calculation | Pass | 2026-10-11 |
| TC05 | Level progression | Sort all items in a level | Results screen shown; next level can be started | L1: 80 + 29 = 109, 3★; L2: 120 + 68 = 188, 3★; L3: 160 + 90 = 250, 3★, "Semua Tahap Selesai!" with only "Selesai" → main menu | Pass | 2026-10-11 |
| TC06 | Audio feedback | Perform a correct and an incorrect sort | Correct and error sounds play as appropriate | Sort events fire and `GameAudio` receives them, but there are no sound files yet, so nothing is heard | Not yet testable | 2026-10-11 |
| TC07 | Quit | Click Quit | Game returns to the menu or closes as expected | Windows build made and starts without errors; the Quit click itself still needs a manual check in the built game | Pending: manual check in `Builds/Windows/Recreo.exe` | 2026-10-11 |

New checks for the 11 October changes (candidate test cases for REPORT_CHANGES U28):

| Check | Result | Evidence | Date |
|---|---|---|---|
| Level 1 shows 2 bins, Level 2 shows 3, Level 3 shows 4 | Pass | Screenshots: Kertas + Plastik & Logam; + Kaca; + Sisa Am | 2026-10-11 |
| Guide appears on the 3rd mistake in Level 3 | Pass | Mistakes 1 and 2 gave "Cuba lagi"; mistake 3 gave "Lihat petunjuk!", the hint banner (bin, sentence, item hint) and the Sisa Am highlight | 2026-10-11 |
| Timer counts down | Pass | 1:00 → 0:44 → 0:36 in Level 1 | 2026-10-11 |
| Timer stops on pause | Pass | 59.67 s left before and after 6.85 real seconds paused | 2026-10-11 |
| Timer gives the time bonus | Pass | Timer froze at the last item (1:09 → bonus +68, Level 2) | 2026-10-11 |
| "Time's up" at 0:00 without ending the level | Pass | 0:00 in red, "Masa tamat, teruskan!", item still playable; results then showed bonus +0 and 3★ | 2026-10-11 |
| Each achievement unlocks once and shows a toast | Pass | Perfect run unlocked all 8 (toasts seen: Sempurna, Pantas, Mata Helang, Tamat, Juara Kitar Semula); no repeat toasts for already-unlocked ones | 2026-10-11 |
| Achievements screen lists them | Pass | "8 daripada 8 dibuka", ticks and descriptions | 2026-10-11 |
| Achievements that should not unlock, don't | Pass | Second run (mistakes, time-out, one level only): No Hints, Perfect Level, Speed Sorter, Recycling Champion stayed locked | 2026-10-11 |
| Language switch updates all visible text | Pass | Settings → English: every label changed at once | 2026-10-11 |
| Language is remembered after restart | Pass | Stopped and restarted Play Mode: main menu in English | 2026-10-11 |
| Reset progress clears achievements | Pass | Confirmation dialog → "Kemajuan telah dipadam."; store 0 unlocked, saved value deleted | 2026-10-11 |
| Results screen shows the fact for that level in the chosen language | Pass | Malay facts for Levels 1, 2 and 3 | 2026-10-11 |
| Drag-and-drop works with touch | Pass (Editor) | Simulated touchscreen finger dragged an item into the right bin; score +10 | 2026-10-11 |
| Web build: drag-and-drop with mouse and touch | Pending | Web Build Support module not installed | — |
| Rotate-device prompt in portrait | Not yet tested | Needs a phone or a portrait browser window (web build) | — |
| No errors in the Console during the play-through | Pass | 0 errors; no missing-text warnings | 2026-10-11 |

7 October checks (still valid): pause and resume; Pause → Menu; How to Play → Back; score resets each level.

Checks for v1.2 (Iteration 4), Play Mode in Malay; candidate test cases for REPORT_CHANGES U53:

| Check | Result | Evidence | Date |
|---|---|---|---|
| Main menu shows 6 buttons in two columns, Quit bottom-right, "v1.2" bottom-left | Pass | Screenshot | 2026-10-11 |
| Level 1: campus picture, "Kampus universiti", 2 bins, 0:45; Level 2: kitchen picture, "Dapur rumah", 3 bins, 1:00 | Pass | Screenshots | 2026-10-11 |
| Contamination rate on the results screen | Pass | Level 1 with 1 wrong drop of 7: "Kadar pencemaran: 14% (1 daripada 7 …)"; items 55, bonus +19, total 74, 2 stars | 2026-10-11 |
| Challenge: first-try sort gives +10 and the next item | Pass | "Skor: 10", next item shown | 2026-10-11 |
| Challenge: a wrong drop costs a life and shows the guide and the correct bin at once | Pass | "Nyawa: 2", hint banner, Kertas bin highlighted, same item kept | 2026-10-11 |
| Challenge: the run ends at 0:00 and shows the end screen | Pass | "Rekod Baharu!", first-try 1, best 10, score 10, contamination 67 % (2 of 3), fact, Main Lagi / Menu, no stars | 2026-10-11 |
| Recycling Guide: a first-try sort unlocks that item's card; a wrongly sorted item stays locked | Pass | "1 daripada 36 kad dibuka": Resit unlocked (sorted right first time in Challenge), Majalah locked (sorted wrongly) | 2026-10-11 |
| Recycling Guide: detail panel for unlocked and locked cards | Pass | Resit: "Tong: Sisa Am", bin sentence, hint. Majalah: lock and how to unlock it | 2026-10-11 |
| Achievements screen fits 10 rows | Pass | "4 daripada 10 dibuka" with all 10 rows on screen | 2026-10-11 |
| No errors in the Console | Pass after fix | One error before defect #4 was fixed; none after | 2026-10-11 |
| Challenge: run ends after 3 wrong drops | Not yet seen in Play Mode | Covered by `ChallengeModelTests` | — |
| Level 3 picture, Reset progress clearing the Guide and best score, language switch on the new screens | Not yet tested | — | — |

Checks for the main menu redesign (Iteration 7), Play Mode:

| Check | Result | Evidence | Date |
|---|---|---|---|
| Layout: Play centre, How to Play under it, ?, trophy and gear top right, X bottom right, version bottom left | Pass | Screenshot | 2026-10-17 |
| Hover: the gear grows and shows its name | Pass | Screenshot: larger gear, "Settings" label | 2026-10-17 |
| Main opens the mode choice; the X closes it | Pass | Panel shown with Journey and Challenge cards; closed after X | 2026-10-17 |
| Kembara opens Level 1; Cabaran opens Challenge | Pass | Active scene Gameplay, then Challenge | 2026-10-17 |
| Hover works while paused (time scale 0) | Pass | Resume grew to 1.06 with time scale 0 | 2026-10-17 |
| ?, trophy and gear open Recycling Guide, Achievements and Settings; Back returns | Pass | Active scenes read back | 2026-10-17 |
| X (Quit) | Pass in the Editor | Logged "Quit requested…"; closing the real build is still TC07 | 2026-10-17 |
| Malay labels on the new menu | Not yet seen | The Editor was set to English from an earlier test | — |
| Touch: press feedback on a phone | Not yet tested | — | — |

Checks for the lower bins (Iteration 8), Play Mode:

| Check | Result | Evidence | Date |
|---|---|---|---|
| No green ground in Level 1; the photo reaches the bottom edge | Pass | Screenshot | 2026-10-17 |
| About three quarters of each can visible; name tag in the middle of the can | Pass | Screenshots, Level 1 and Challenge | 2026-10-17 |
| A wrong drop on a lowered bin: "Incorrect", guide, yellow glow around the correct bin | Pass | Screenshot (drop event sent to the bin directly) | 2026-10-17 |
| A real mouse drag onto a lowered bin | Not yet seen | The Editor wasn't focused, so simulated drags were ignored | — |
| Malay names on the tags (e.g. "Plastik & Logam" fits) | Not yet seen | The Editor was set to English | — |

Checks for items that appear and disappear (Iteration 9), Play Mode in Malay. Method: Unity was not focused, so
Play Mode ran with *Run In Background* switched on for the session only, and drops were sent to the bin's drop
handler directly (the same game code a real drag reaches). To capture animations, the game was slowed down
(time scale 0.06–0.3) and screenshots taken; the Editor's video decoder was not available.

| Check | Result | Evidence | Date |
|---|---|---|---|
| "3, 2, 1, Mula!" at the start of a level and of each Challenge run | Pass | "3" on screen at the start; the countdown ended on "Mula!" (read back) | 2026-10-17 |
| Items appear at random spots: up to 2 at once in Level 1, 3 in Level 2 | Pass | Screenshots | 2026-10-17 |
| Pointing at an item shows its name in a bubble | Pass | Screenshot ("Sampul surat") | 2026-10-17 |
| Correct drop: "+10" over the bin, score up | Pass | Screenshot: "Skor: 10", "+10" over Kertas | 2026-10-17 |
| Wrong drop in Level 1: "Salah" over the bin, the guide on the right, the correct bin glowing | Pass | Screenshot | 2026-10-17 |
| An item blinks red in its last 2 seconds | Pass | Screenshots (red frame, faded card); blink value read back | 2026-10-17 |
| A missed item shows "Sepatutnya: [bin]", flies into that bin, and the bin shows the missed text | Pass after fix (defects 6, 7) | Screenshots at 0.06× speed: "Sepatutnya: Sisa Am", the card in flight, the text over Sisa Am | 2026-10-17 |
| The level ends when every item is sorted or missed; "Terlepas" on the results | Pass | Level 1 with 1 sorted and 5 missed: items 10, bonus +12, total 22, "Terlepas: 5", contamination 50 % (1 of 2), 0 stars | 2026-10-17 |
| Challenge: streak message | Pass | "x2", "x4", "x6 berturut-turut!" read back after 2, 4 and 6 first-try sorts | 2026-10-17 |
| Challenge: harder after 5 sorts | Pass | After 6 sorts: 3 items at once, 8.5 s lifetime (read back) | 2026-10-17 |
| Challenge: a wrong drop costs a life, with the guide and the glow | Pass | Screenshot: "Nyawa: 2", "Nyawa tinggal: 2" over Plastik & Logam, guide for Kaca, Kaca glowing | 2026-10-17 |
| Challenge: a missed item costs a life | Pass | Lives 3 → 2 → 1 as items ran out (screenshots) | 2026-10-17 |
| Challenge: the run ends when the lives run out | Pass | 3 misses: "Cabaran Tamat!", "Terlepas: 3". 1 wrong drop and 2 misses: "Rekod Baharu!", score 60, "Terlepas: 2", contamination 14 % (1 of 7) | 2026-10-17 |
| Challenge: Main Lagi starts a fresh run | Pass | Score 0, 3 lives, 1:00, countdown, new items | 2026-10-17 |
| All 36 item photos on their cards | Pass | All 36 cards laid out in Play Mode (screenshot) | 2026-10-17 |
| How to Play with the new steps | Pass after fix (defect 9) | Screenshot | 2026-10-17 |
| A correct drop plays a sound (TC06) | Started, not heard | The sound-effects AudioSource was playing right after the drop; nobody has listened to it yet | 2026-10-17 |
| Pause with items on screen (Challenge) | Pass | Paused with one item at 8.77 s left: after about 19 real seconds it still had 8.77 s and the clock still showed 1:00; the pause overlay's scrim was on top of the card (raycast), so it couldn't be dragged; after Sambung the clock and items ran again | 2026-10-17 |
| Pause during the countdown | Not yet tested | The click landed just after "Mula!" | — |
| Level 3: gotong-royong photo, "Tahap 3", four bins, 4 items at once with 6 s lifetimes | Pass | Screenshot (test shortcut: jumped straight to Level 3) | 2026-10-17 |
| A real mouse drag, and a tap on a touch screen | Not yet seen | See the method note above | — |
| Main menu shows "v1.3" after the version change | Pass | Screenshot | 2026-10-17 |
| Challenge: the bin's text for a missed item after defect 8's fix | Pass | Two misses: Kertas and Kaca showed "Terlepas!"; the HUD showed "Nyawa: 1" | 2026-10-17 |

Checks for Iteration 10 (sound slots and Retry Level), Play Mode in English (the Editor's saved language):

| Check | Result | Evidence | Date |
|---|---|---|---|
| Every button sends the click event | Pass | Script check: 34 of 34 buttons in the 7 scenes and the prefabs have `UiClickSound` | 2026-10-18 |
| The results card shows Next Level, Retry Level and Menu | Pass | Screenshot (Level 1) | 2026-10-18 |
| Retry Level restarts the same level from scratch | Pass | Screenshot: Level 1, Score 0, 0:45, countdown "3" | 2026-10-18 |
| The new sound messages fire during play | Pass | Logged: item appears (8), countdown steps, button click, streak 2–5, item warning (2), level complete | 2026-10-18 |
| Each new sound fits its moment | Not yet listened to | — | — |
| Clock low, time up, pick up, guide, achievement, new record and Guide card sounds | Not yet triggered in Play Mode | Same `GameAudio` path as the ones that fired | — |
| Retry Level in Malay ("Ulang Tahap") fits the button | Pass | Read back in Play Mode on 2026-10-22: one line at 47.6 pt, not overflowing (screenshot of the Level 2 results in Malay) | 2026-10-22 |

Checks for Iteration 11 (matching the refined report, `GAME_UPDATE_2026-10-19.md` §2–4). Method: Play Mode from
`MainMenu` → Main → Kembara; Level 1 was left alone (all 6 items were missed while the test was being set up), Next
Level opened Level 2, and its items were dropped into their correct bins through the bins' drop handler (the same game
code a real drag reaches). The Malay run used Retry Level after switching the language. The Challenge runs were sped up
(time scale 5) and left to end by missed items, until the Level 2 fact came up (third run). Disclosed test shortcuts:
the drops sent to the bins, the language switch during play, and the speed-up.

| Check | Result | Evidence | Date |
|---|---|---|---|
| Level 2 results show the new fact in English (TC23) | Pass | Screenshot: "Malaysia produces an estimated 38,427 tonnes of solid waste a day, about 1.17 kg per person." on 2 lines at 28 pt in the 920 × 108 fact box, not overflowing; items 120, bonus +52, total 172, 3 stars, contamination 0 % (0 of 12) | 2026-10-22 |
| Level 2 results show the new fact in Malay (TC23) | Pass | Screenshot: "Malaysia menghasilkan anggaran 38,427 tan sisa pepejal sehari, iaitu kira-kira 1.17 kg bagi setiap orang." on 2 lines at 28 pt, not overflowing | 2026-10-22 |
| Challenge end screen shows the Level 2 fact | Pass | Screenshot (Malay), 2 lines at 28 pt; the first two runs showed the Level 1 fact | 2026-10-22 |
| The Levels 1 and 3 facts unchanged | Pass | Level 1 results (English) and string tables read back; Level 3 fact read from both string tables | 2026-10-22 |
| The English texts Chapter 3 quotes match the game | Pass | English string table read and the keys traced in code: Incorrect (wrong drop, `feedback.incorrect`), Missed! (`feedback.missed`), Belongs in: [bin] (`guide.missedNote`), 3, 2, 1, Go! (digits in code, `countdown.go`), x2 / x3 in a row! (`streak.label`), Try dragging me!, x of 36 cards unlocked (`recyclingGuide.count`), Journey, Challenge, Next Level, Retry Level, Menu, Finish, Play Again, Resume, and all 10 achievement names as listed. "Plastic & Metal" kept (the report's "Plastic and Metal" is fine) | 2026-10-22 |
| The item-warning sound slot is empty (D35) | Pass | `AudioConfig.asset` read back: `itemWarning` is None; the three music slots are also still empty | 2026-10-22 |
| Version stays 1.3 | Pass | Player Settings not changed (`ProjectSettings.asset` last modified 2026-10-17) | 2026-10-22 |
| No errors or warnings in the Console | Pass | Console read after the runs | 2026-10-22 |

Checks for v1.4 step 1 (easing, scene fade, pop-up panels; Iteration 12), Play Mode in English. Method: the panels were
opened and closed by invoking their buttons, and their `CanvasGroup` alpha and card size were read back right after the
click and again a moment later; the Pause → Menu fade was recorded frame by frame by an Editor update hook; Level 1
was finished with drops sent to the bins' drop handler. The animations were not watched by eye (the Editor's video
decoder is unavailable); still screenshots show the end states.

| Check | Result | Evidence | Date |
|---|---|---|---|
| Mode choice pops in and out | Pass | Right after Main: alpha 0.00, card 0.900; a moment later 1.00 and 1.000 (screenshot). Right after X: clicks released at once (blocks raycasts off); then switched off, alpha 0, card reset to 1 | 2026-10-22 |
| Pause card pops in while the game is paused | Pass | Right after Pause: time scale 0, alpha 0.00, card 0.900; a moment later alpha 1.00, card 1.000 with time scale still 0 (screenshot) | 2026-10-22 |
| Results card pops in at the end of a level and out on Next Level | Pass | First frame open: alpha 0.00, card 0.900; then 1.00 and 1.000 (screenshot); right after Next: clicks released; then off, and the HUD showed Level 2 | 2026-10-22 |
| Reset confirmation pops in and out | Pass | Right after Reset: alpha 0.00, card 0.900; then 1.00, 1.000 (screenshot); Cancel released clicks at once | 2026-10-22 |
| A scene change fades, blocks clicks, and ignores a second request | Pass | Two `Load` calls in a row (Gameplay, then Settings): clicks blocked at once, the game arrived in Gameplay, then the fade cleared and clicks were released | 2026-10-22 |
| Pause → Menu: fade while the game stays frozen | Pass | Recorded: the fade reached alpha 1.00, time scale stayed 0 until the scene changed, the main menu opened with time scale 1, then the fade cleared | 2026-10-22 |
| Easing curves (unit tests) | Pass | 4 `EaseTests` | 2026-10-22 |
| No errors or warnings in the Console | Pass | Console read after the checks | 2026-10-22 |
| The animations look smooth and well timed to a person | Not yet seen | Values and stills only | — |
| Challenge end card and pause card pop-in | Not yet checked separately | Same prefabs as the levels | — |

Checks for v1.4 step 2 (personal bests and ranks D38; pause Restart and Settings D42; button order D43; sound sliders
D44), Play Mode in English, then Malay. Method as in step 1; levels finished with drops sent to the bins' drop handler;
the worse retry and the Challenge end were sped up (time scale 4–5) and left to run out. The Reset test cleared the
Editor's own progress (achievements, Recycling Guide cards).

| Check | Result | Evidence | Date |
|---|---|---|---|
| Settings screen with the sound sliders | Pass | Screenshots in English and Malay; both rows and "Bunyi" fit | 2026-10-22 |
| Music slider changes the volume at once and is saved | Pass | Slider set to 0.5: label "50%", music source 0.30 (0.6 × 0.5), saved value 0.5 half a second later | 2026-10-22 |
| First finish of Level 1: best, new-best and rank-up badges | Pass | Screenshot: total 96, "Best: 96", "New best!", "Rank up! Smart Sorter", 3 stars | 2026-10-22 |
| Results buttons in the order Menu, Retry Level, Next Level | Pass | Screenshots (English and Malay); Challenge end card: Menu, Play Again | 2026-10-22 |
| A worse retry keeps the best and shows no badges | Pass | Screenshot: total 12, "Best: 96", no badges | 2026-10-22 |
| Pause card with Resume, Restart, Settings, Menu | Pass | Screenshots in English and Malay; every label on one line at full size | 2026-10-22 |
| Pause → Settings card → Back | Pass | Settings card with the sliders showing the saved 50 %; Back returned to the main card | 2026-10-22 |
| Pause → Restart (Level 2) | Pass | Before: score 10, 0:45, 3 cards; after: score 0, 1:00, Level 2, countdown "3", cards removed, pause card closed | 2026-10-22 |
| Pause → Restart (Challenge) | Pass | Before: lives 1, 0:50; after: lives 3, 1:00 | 2026-10-22 |
| Challenge end card has no best line or badges | Pass | Screenshot | 2026-10-22 |
| Achievements rank line | Pass | "Smart Sorter · 3 of 9 stars" (screenshot) with bests `1:96:3` | 2026-10-22 |
| Malay: a better Level 1 total and the first Level 2 finish | Pass | Level 1: 97 beat 96 → "Rekod baharu!" only; Level 2: "Rekod baharu!" and "Naik pangkat! Pakar Kitar Semula" (screenshots) | 2026-10-22 |
| Reset progress clears the bests, keeps the volumes and the language | Pass | Saved bests deleted; music volume still 0.5; language still Malay; Achievements: "Perantis Kitar Semula · 0 daripada 9 bintang" | 2026-10-22 |
| No errors or warnings in the Console | Pass | Console read after the checks | 2026-10-22 |
| Rank-up badge fits "Pakar Kitar Semula" after widening | Measured, not yet seen | TMP preferred size: two lines at 26 pt in 270 × 88 | — |
| Restart while dragging, or in the 1.3 s before the results; Level 3 and Wira Sisa | Not yet tested | — | — |

Checks for v1.4 step 3 (contamination meter on each bin, D39), Play Mode in English. Drops sent to the bins' drop
handler as before.

| Check | Result | Evidence | Date |
|---|---|---|---|
| Meters hidden at the start of a level | Pass | All four bins' meters at alpha 0 (two of them in hidden bins) | 2026-10-24 |
| A wrong then a right drop (Level 1) | Pass | Envelope into Plastic & Metal, then Paper: Plastic & Metal "100%", full red bar (100 px of 100); Paper "0%", empty green bar (screenshot) | 2026-10-24 |
| The same in Challenge, and the bar's animation | Pass | Banana peel into Paper, then General Waste: Paper "100%", General Waste "0%"; frozen in the drop's frame the bar was still empty, 0.35 s later it was full (116 px of 116; screenshots) | 2026-10-24 |
| Pause → Restart hides every meter | Pass | Challenge: all four at alpha 0, bars empty. Level 1: Paper "100%" after a wrong drop, then alpha 0 after Restart | 2026-10-24 |
| No errors or warnings in the Console | Pass | Console read after the checks | 2026-10-24 |
| Readable on a real phone in landscape | Not yet tested | Step 7 (Galaxy S25) | — |

Checks for v1.4 step 4 (Challenge combo and golden item, D40), Play Mode in English, then Malay. Method: drops sent
to the bins' drop handler; for the test only, the run's golden roll was set to 0 so a golden item appeared as soon as
the rules allowed (after 5 sorts); the run end was sped up (time scale 5). The game was frozen (time scale 0) for
the screenshots.

| Check | Result | Evidence | Date |
|---|---|---|---|
| The combo turns on after 5 first-try sorts in a row | Pass | Points +10 × 5, then "x5 in a row!" with "Combo!" under it (screenshot) | 2026-10-24 |
| A golden item appears only after 5 sorts and looks golden | Pass | Appeared after the 5th sort; gold frame (screenshot). Malay run: glow (alpha 0.95) and the four stars visible (screenshot) | 2026-10-24 |
| A golden item sorted first try during the combo | Pass | "+30" over Paper in gold (#D99900) at 1.35× size, the clock 1:06 → 1:09 (+3 s), score 50 → 80, "x6 in a row!" and "Combo!" (screenshot) | 2026-10-24 |
| A missed golden item, and a miss ending the combo | Pass | Run end: golden 1 of 2, combo off, first-try run 0 | 2026-10-24 |
| End card golden line | Pass | "Golden items: 1 of 2" (English); "Item emas: 0 daripada 1" (Malay) (screenshots) | 2026-10-24 |
| No errors or warnings in the Console | Pass | Console read after the checks | 2026-10-24 |
| A golden item at its natural 1-in-12 chance; combo and golden sounds | Not yet tested | Slots empty until step 6 | — |
| The volume sliders heard by a person | Not yet listened to | — | — |

Checks for v1.4 step 5 (nickname and leaderboard, D41), Play Mode in English, then Malay. Method: buttons pressed
through their click events; leaderboard rows and the player's nickname and Journey mark set through the stores (made-up
names); Challenge runs sorted by a test script that drops each item into its correct bin and ends the run at a set
score (or soon after the countdown); Level 3 reached by restarting the level flow at its last level, then sorted the
same way. The Editor's PlayerPrefs were backed up first and restored afterwards (checked identical).

| Check | Result | Evidence | Date |
|---|---|---|---|
| Main menu: four icons, the title clear of them | Pass | ?, trophy, podium, gear 140 px apart; after defect 11 the title no longer touches the ? button (screenshots) | 2026-10-25 |
| Leaderboard screen, empty | Pass | Title, subtitle, the empty-state message, no Change nickname (Journey not finished), Back (screenshot) | 2026-10-25 |
| Leaderboard screen, full | Pass | 10 of 11 entered names shown, highest first; gold, silver and bronze circles; "Amirul" (rank 3) highlighted; dates dd/MM/yyyy; Change nickname shown (screenshots) | 2026-10-25 |
| Nickname rules on the text box | Pass | "Ab", "Ali!", spaces only and 13 letters: Save off; "Kak Long": Save on; saved "Kak Long"; the highlight left Amirul's row (screenshot) | 2026-10-25 |
| End card: score placed | Pass | Run ended at 170 with a full board (lowest 110): "#8 on the leaderboard!" (170 ties Ravi's older 170, so Ravi stays 7th) (screenshot) | 2026-10-25 |
| End card: score not placed | Pass | A run that ended at 20 with a full board: no leaderboard line (screenshot) | 2026-10-25 |
| End card: Journey not finished | Pass | "Finish all three Journey levels to join the leaderboard." (screenshot); Malay on one line after defect 14 (screenshot) | 2026-10-25 |
| End card: no nickname | Pass | "Choose a nickname on the Leaderboard screen to join." (screenshot) | 2026-10-25 |
| Level 3 marks Journey as finished; Finish opens the pop-up | Pass | `journey.finished` = 1 after the Level 3 results; Finish → "Journey complete!" with "Kak Long" filled in (screenshot) | 2026-10-25 |
| Skip goes to the menu, nickname kept | Pass | Scene MainMenu, nickname still "Kak Long" | 2026-10-25 |
| Settings layout and both confirmations (Malay) | Pass | Reset and Clear leaderboard side by side; each opens the panel with its own question, both fit (screenshots) | 2026-10-25 |
| Reset progress keeps the leaderboard | Pass | Before: nickname "Kak Long", Journey finished, 10 rows. After: no nickname, Journey not finished, 10 rows; "Kemajuan telah dipadam." | 2026-10-25 |
| Clear leaderboard empties only the leaderboard | Pass | 0 rows, the saved value gone, language still Malay; "Papan pendahulu telah dikosongkan." | 2026-10-25 |
| Pop-up and Leaderboard screen in Malay | Pass | "Tukar nama samaran anda" on one line after defect 13; Save tinted when off; all labels fit (screenshots) | 2026-10-25 |
| No errors or warnings in the Console | Pass | Console read after the checks | 2026-10-25 |
| Typing with a real keyboard, and the phone keyboard (APK, phone browser) | Not yet tested | Text set from code in the Editor; phone keyboards in step 7 | — |

Checks for v1.4 step 6 (animations, Reduce animations and sounds, D37), Play Mode in English (Settings in Malay
too). Method: a test script read the animated values every frame (or every 0.07–0.15 s) and wrote them to the log;
presses sent through the EventSystem's pointer events; levels sorted by the same test script as in step 5; the
Editor's PlayerPrefs restored afterwards (checked identical). Nobody watched the animations by eye.

| Check | Result | Evidence | Date |
|---|---|---|---|
| Menu idle motion | Pass | Over 9 s: title y 284–296 (home 290), Play button up to 1.060, a bin tilted 5.3° | 2026-10-25 |
| Button press and release | Pass | How to Play: hover 1.080, pressed 0.950, release peak 1.093, settled 1.080, after leaving 1.000 | 2026-10-25 |
| List stagger (Achievements) | Pass | Rows went from 0 to their own alpha one after another over about 0.4 s; locked rows ended at 0.60, unlocked at 1.00 | 2026-10-25 |
| Recycling Guide detail fade and card grid | Pass | Detail alpha 0.00 at the pick, 0.66 after 0.08 s, 1.00 after 0.38 s; the 36 cards back in their grid (screenshot) | 2026-10-25 |
| Countdown punch and fade | Pass | "3": scale 1.40 → 1.00; alpha 1.00 → 0.73 → 0.45 → 0.16 over the end of the step | 2026-10-25 |
| Score count-up | Pass | "Score: 0" → "Score: 8" 0.12 s after a +10 → "Score: 10" | 2026-10-25 |
| Results reveal and its sounds | Pass | Level 1 (new best, rank up): total 0 → 58 → 88 → 98 → 100 over 0.6 s; stars popped (overshoot 1.1) at 0.75, 0.91, 1.06 s; new-best badge 1.21 s, rank-up 1.36 s; buttons visible at 1.51 s. Sound messages: 3 stars, 1 new best, 1 rank up (screenshot of the end state) | 2026-10-25 |
| Tap to skip | Pass | 0.3 s in ("Total: 88", no stars, buttons hidden) → after a tap: "Total: 100", 3 stars, buttons shown and clickable | 2026-10-25 |
| Clock pulse in the last 10 s (Challenge) | Pass | Clock set to 10.6 s: 2 pulses in 2.2 s, up to 1.18 | 2026-10-25 |
| Life lost (Challenge) | Pass | A wrong drop: "Lives: 2", the label turned #DB4236 at once and shook up to 9.2 px; 0.9 s later back to #263D4C and its place | 2026-10-25 |
| Pause during the countdown | Pass | Paused on "3"; still "3" 1.5 s later (time scale 0) | 2026-10-25 |
| Reduce animations | Pass | Turned on in Settings (first as a button, then re-checked as a checkbox: below), saved as 1. Then: the scene fade went 1.00 → 0.00 with nothing between; title fixed at 290, Play never above 1.000, a pressed button stayed 1.000; the Achievements rows at their own alpha at once; Level 1's results card opened at full size with "Total: 100", 3 stars and the buttons; the "+10" over a bin stayed at y 175 (with Reduce off it rose to 205 in 0.3 s) | 2026-10-25 |
| Settings layout with the new row | Pass | English and Malay fit (screenshots, with the checkbox ticked) | 2026-10-25 |
| The Reduce animations checkbox | Pass | A click on the label: ticked, setting on, saved as 1, one click sound; still ticked after going to the menu and back; a click on the box: cleared, saved as 0 | 2026-10-25 |
| The five new sounds heard by a person | Not yet listened to | — | — |
| The animations watched by eye, and on a phone | Not yet tested | Step 7 | — |

Checks for v1.5 (Iteration 13: the 3D items and bins, D45–D48), Play Mode in English and Malay. Method: test scripts
sent pointer events (drag start, enter, exit, drop) to the views from code and read the values back; screenshots of
frozen moments (time scale 0); a Game view at 2340 × 1080 for the phone shape; the Editor's PlayerPrefs backed up and
restored afterwards (checked identical). Nobody dragged with a real mouse or watched by eye.

| Check | Result | Evidence | Date |
|---|---|---|---|
| Items render as 3D models with their textures, facing front; the clear bottle see-through | Pass | Level 1 and 3 screenshots (after defects 15 and 16) | 2026-10-29 |
| The timer outline hugs the item, drains clockwise from 12 o'clock, white → yellow → red | Pass | Screenshots: a full white outline (yoghurt cup), a yellow half outline on the right side gone (envelope), short red arcs at 11 o'clock (drink can, milk bottle) | 2026-10-29 |
| Spin speed, and still while paused | Pass | Running: 125° → 155° in 0.5 s (60°/s); paused: 125° → 125° | 2026-10-29 |
| A held item stops spinning and its outline holds; both resume on release | Pass | Held: 220° and fill 0.439 for 0.6 s; released: 244°, fill 0.394 | 2026-10-29 |
| Reduce animations: no spin, instant lid | Pass | Items at 200° and still; lid 1.00 at once on enter, 0.00 at once on exit; the setting restored | 2026-10-29 |
| Lid: open on drag-over, closed when dragged away, open while an item goes in, closed after | Pass | Lid amount 1.00 → 0.00 → 1.00 (0.15 s after the drop) → 0.00 (0.75 s after); Level 1 screenshot: the Paper lid opens backwards on its hinge | 2026-10-29 |
| A missed item: no outline, the "Belongs in" bubble, flight to its bin | Pass | Challenge screenshot frozen 0.18 s after an item ran out | 2026-10-29 |
| Golden glow behind a 3D item | Pass | Challenge screenshot (the glow turned on by the test) | 2026-10-29 |
| Golden item lasts 60 % of the time | Pass (unit tests) | `ChallengeComboGoldenTests` | 2026-10-29 |
| No contamination line, no gap: Challenge end card | Pass | Screenshots at 16:9 and 2340 × 1080 | 2026-10-29 |
| The four 3D bins at 19.5:9, name tags on the label panels, Malay labels | Pass | Screenshots (2340 × 1080; Malay: Kertas, Plastik & Logam, Kaca, Sisa Am) | 2026-10-29 |
| Level 3 with the new items and four 3D bins | Pass | Screenshot | 2026-10-29 |
| Main menu decorative bins, How to Play bin cards and newspaper, Recycling Guide grid show the new pictures | Pass | Screenshots (the Guide: 23 of 36 unlocked on the Editor's save, the six new items locked) | 2026-10-29 |
| The invisible bin body still receives a real pointer; the space above the can doesn't | Pass | EventSystem raycast: `Bin_Paper/Body` hit over the can; nothing 90 px above it | 2026-10-29 |
| The Editor shows the bins outside Play Mode | Pass (after defect 19) | Scene view screenshot | 2026-10-29 |
| Frame time with 2 items and 4 bins (Editor) | Measured | 5.31 ms CPU, 1.31 ms GPU (30-frame average) | 2026-10-29 |
| Level 2 since the item swap; a real mouse or touch drag; the 3D frame time in a browser and on a phone | Not yet tested | — | — |

Checks for the sandbox (Iteration 14), Play Mode, Challenge scene. Method: values set on the asset from code (as the
Inspector would) during a run, then read back; the asset set back afterwards and compared with a fresh instance.

| Check | Result | Evidence | Date |
|---|---|---|---|
| Item Size changed during play reaches the next item | Pass | Item Size 190 → 260: the next new item was 260 px, its 3D picture 310 px (screenshot: a bigger sardine tin) | 2026-10-30 |
| Spin changed during play applies at once | Pass | Spin 60 → 0: item angles 302.5° and 260.4° unchanged over the next item's arrival | 2026-10-30 |
| The asset back to its defaults | Pass | Every field equal to a fresh `PlayFieldConfig` | 2026-10-30 |
| The Sandbox window | Pass | Items & 3D, Levels and Feel tabs drawn (screenshots); minimum size so no field is cut off | 2026-10-30 |
| Reset to defaults and Save clicked by a person | Not yet tested | — | — |

Checks for v1.6 (Iteration 15), Play Mode, 31 Oct 2026. Method: pointer events (enter, click, drop) sent from code
through the views, as in earlier checks; a mystery item and a run-out forced from code; time frozen for screenshots;
PlayerPrefs backed up at the start and compared after (identical).

| Check | Result | Evidence | Date |
|---|---|---|---|
| End Game in Level 1 | Pass | "Level Ended", total 10, bonus 0, missed 5; best 98 unchanged | 2026-10-31 |
| End Game in Level 3 during the 3-2-1 | Pass | Missed 18; Finish → main menu; no nickname pop-up, no Journey mark | 2026-10-31 |
| End Game in Challenge | Pass | The end card; with no nickname, the "Join the leaderboard" pop-up; Save → "#3 on the leaderboard!" | 2026-10-31 |
| "Tamatkan Permainan" fits on one line | Pass | 39.2 pt (screenshot, Malay) | 2026-10-31 |
| Perfect drop in and out of the zone (D51; replaced by the skill check, D56, the same day) | Pass | "+13 Perfect!" when let go in the zone, "+10" outside; the ring drawn over the lid above the held item (screenshot) | 2026-10-31 |
| Mystery item in Level 2 | Pass | Silhouette (screenshot); pointed at → silhouette 0 and the name back; Plastic & Metal → "+15 Mystery!", score 0 → 15; Malay "+15 Misteri!" | 2026-10-31 |
| Freeze in Level 2 | Pass | Button after 5 first-try sorts; pressed → item times 7.29 s and 7.99 s unchanged after 1.2 s, a new item appeared, clock 0:58 → 0:57, icy outlines, countdown 3 → 2; after 3 s the button hid and the field ran again (screenshots) | 2026-10-31 |
| Freeze button in Challenge | Pass | Under the pause button, clear of the Lives label (screenshot) | 2026-10-31 |
| Rescue in Level 2 | Pass | Note "Belongs in: Plastic & Metal / Tap to rescue!" on two lines; missed 0 during the window; tapped → back with 3 s; sorted → "+5", score 15 → 20, first tries unchanged | 2026-10-31 |
| A missed item that lands; a second run-out | Pass | Untapped: missed 0 in the window, +1 when it landed; a rescued item running out again: +1 at once, plain note, a tap does nothing | 2026-10-31 |
| Rescue in Challenge | Pass | Lives 3 in the window and after the tap; 3 → 2 when an untapped item landed | 2026-10-31 |
| Malay rescue note | Pass | "Sepatutnya: Kaca / Ketik untuk selamatkan!" on two lines (screenshot) | 2026-10-31 |
| No Console errors from the game | Pass | Only an error from a test script of mine (a null lookup), none from the game | 2026-10-31 |
| The F key | Not tested | The simulated key didn't reach the unfocused Game view (the Input System sends keys only to a focused Game view in the Editor) | — |
| A real mouse drag and a finger; Mystery in Challenge; mystery at its natural chance; the new sounds by ear | Not yet tested | — | — |

Checks for Iteration 16 (the skill check, the Freeze meter, the leaderboard text), Play Mode, 31 Oct 2026. Method: as
above; presses sent through `SkillCheckPanelView.OnPointerDown` when the needle was (or wasn't) in the zone; tokens
forced from code with `Offer`; the result held on screen for screenshots; PlayerPrefs backed up and compared (identical).

| Check | Result | Evidence | Date |
|---|---|---|---|
| The token appears on the field | Pass | Level 1: a gold coin with a star and a draining ring at a free spot (screenshot); Level 1's schedule target: after 2 items | 2026-10-31 |
| Tapping it pauses the game | Pass | `Time.timeScale` 0, overlay open, pause button off, token gone; the clock stayed at 0:44 through all the rounds | 2026-10-31 |
| Five rounds, each harder | Pass | 1.60 s / 70°, 1.40 / 60°, 1.20 / 50°, 1.00 / 40°, 0.80 / 30° read back | 2026-10-31 |
| Hits and misses counted | Pass | Hit, miss, hit, miss, hit → 3/5, ×1.6 for 5 sorts; another run 2/5 → "2/5 · ×1.4 for the next 5 sorts" with red, red, green, red, green pips (screenshot) | 2026-10-31 |
| The game resumes and the multiplier applies | Pass | timeScale 1, pause on; the next sort "+14 ×1.4", score 0 → 14, HUD "×1.4 · 5 left" → "×1.4 · 4 left" (screenshot) | 2026-10-31 |
| Challenge reward, Malay | Pass | 5/5 → "5/5 · ×2 untuk 5 isihan seterusnya, +5 s" on two lines (screenshot), clock 59.69 → 64.69 s, HUD "×2 · 5 lagi", lives 3 | 2026-10-31 |
| Token count per level in the Sandbox | Pass | Level 1 Skill Tokens 3 → targets 2, 3, 4 → three tokens appeared after items 2, 3 and 4 of 6; set back to 1 and read back on all three levels | 2026-10-31 |
| The skill check's sound messages | Pass | `SkillCheckRoundEnded` ×5 and `SkillCheckFinished` (2/5, 3/5, 5/5) published | 2026-10-31 |
| Freeze meter | Pass | 3/5 → ring 0.60, button greyed and not pressable; 5/5 → full, bright, pressable; pressed → ring 0.67 after 1 s, "2" (screenshots) | 2026-10-31 |
| The empty Leaderboard text | Pass | "Belum ada skor. Tamatkan ketiga-tiga tahap Kembara, kemudian main Cabaran. Anda akan memilih nama samaran apabila Cabaran tamat." and the English, three lines at most; no Change nickname button (screenshots) | 2026-10-31 |
| No Console errors | Pass | none from the game | 2026-10-31 |
| Space, a real tap, the sounds by ear | Not tested | — | — |

Checks for Iteration 18 (visual effects, D58), Play Mode, 3 Nov 2026, Game view 1170 × 658, English. Method: Level 3
started from code, Challenge from the scene; time slowed to 0.01 after the items appeared, for screenshots; the
switches changed on the asset from code during play; values read back from the stage; studio lighting measured by
reading the render textures with it on and off. PlayerPrefs backed up and restored (identical, see Iteration 18).

| Check | Result | Evidence | Date |
|---|---|---|---|
| Toon shading on items and bins (flat bands, rim, highlight); every model on `Recreo/3D/Toon` | Pass | Level 3 and Challenge screenshots; the stage's renderers all use the toon shader | 2026-11-03 |
| Soft shadows behind the items (down and right) and the bins (right) | Pass | screenshots; 8 of 8 shadow images showing | 2026-11-03 |
| Toon shading, studio lighting and soft shadows off during play: the models back on URP Lit, no shadows; on again | Pass | screenshots of the same frozen frame, on and off | 2026-11-03 |
| Studio lighting changes the models (back light and reflection), with URP Lit and with toon shading | Pass | mean colour change 1.5 % (Lit) and 1.3 % (toon) over about 696 000 model pixels; the scene's reflection set to the studio cubemap at 0.6 | 2026-11-03 |
| Sharper pictures: items 512 × 512, bins 640 × 800, with mipmaps and trilinear filtering; the timer outline still the same thickness | Pass | values read from the slot cameras; screenshots | 2026-11-03 |
| The bins' lid tops not washed out | Fail, then Pass | the first look (back light at 27°, rim 0.3) washed them out; 12° and 0.22 fixed it (screenshots before and after) | 2026-11-03 |
| No Console errors or warnings with all four on (Level 3, Challenge) | Pass | Console empty | 2026-11-03 |
| The Sandbox's Visual Effects tab | Pass | screenshot | 2026-11-03 |
| Sharper pictures switched off live; a mystery, golden, missed or held item with its shadow; all 36 models by eye; a phone and the Web build | Not tested | — | — |

Checks for Iteration 19 (the menu look, D59), Play Mode, 3 Nov 2026, Game view 1170 × 658, English. Method: started
from the main menu; the switches changed on the asset from code during play; the mode choice opened by invoking the
Play button; the other screens loaded from code; PlayerPrefs compared with the session's backup.

| Check | Result | Evidence | Date |
|---|---|---|---|
| Main menu: soft shadows under the Play, How to Play, icon and Quit buttons; the title's shadow; vignette and gradient; live 3D bins; colour grading | Pass | screenshot | 2026-11-03 |
| All six switches off during play: the flat v1.6 menu (still bin pictures); on again | Pass | screenshots side by side | 2026-11-03 |
| The vignette covers the ground strip; the 3D bins about the old pictures' size; no neon label | Fail, then Pass | first look: vignette stopped at the ground, bins 20 % bigger, saturation +10 too strong; fixed (backdrop after Ground, Menu Bin Scale 0.68, saturation +4) | 2026-11-03 |
| The mode choice: shadows under the card and the Journey, Challenge and close buttons | Pass | screenshot | 2026-11-03 |
| A wiggling bin pops its lid | Pass | screenshot (the orange bin's lid open during its wiggle) | 2026-11-03 |
| How to Play, Recycling Guide (card shadows after the fade-in), Achievements, Leaderboard, Settings: titles, buttons, backdrop, post-processing | Pass | screenshots | 2026-11-03 |
| No Console errors on the menu screens | Pass | Console empty | 2026-11-03 |
| A real click and hover, the How to Play practice drag, the Settings confirm pop-up, Reduce animations, a phone and the Web build | Not tested | — | — |

Checks for Iteration 20 (D60), 4 Nov 2026, English. Method: Edit Mode checked by rendering the main menu camera into
a picture from code (the Game view doesn't redraw while Unity is in the background); Play: Level 3 started from code,
time slowed after the items appeared, each style picked on the asset from code; PlayerPrefs compared with the
session's backup (identical).

| Check | Result | Evidence | Date |
|---|---|---|---|
| After the folder moves: no broken reference, content tests pass | Pass | 0 broken references (scene scan); 28 / 28 ContentTests | 2026-11-04 |
| All five style shaders compile in Unity 6.3 | Pass | shader messages: 0 errors | 2026-11-04 |
| Edit Mode main menu: backdrop, 3D bins from their saved render textures, button and title shadows, "v1.6" | Pass | rendered picture | 2026-11-04 |
| Each style during Level 3: every item and bin changes; the looks differ as described | Pass | six screenshots of the same frozen frame, compared | 2026-11-04 |
| The main menu rigs take the style in Play | Pass | Cel + Ink: ink outlines on the bins (screenshot); every rig renderer on Recreo/3D/Cel Ink | 2026-11-04 |
| URP keeps working after a script reload with the rigs in the scene | Fail, then Pass | first version: black Game view and "Blitter is already initialized" errors (a camera drawn during the reload); fixed, Console clean afterwards | 2026-11-04 |
| Cel + Ink on see-through materials; NiloCat after toning down; DELTation outline | Not tested | fixed or tuned in code and material, not seen since; DELTation outline not set up | — |

Checks for Iteration 62 (the credits, D82), 2 Dec 2026, Play Mode in English (the Editor's saved language). Method:
the Game view captured in Play (`Application.runInBackground` on for the session); the "i" and X buttons pressed with
the MCP click tool on their screen positions, through Unity's EventSystem; the list scrolled by setting the
`ScrollRect`'s position from code. Nothing saved was touched.

| Check | Result | Evidence | Date |
|---|---|---|---|
| The "i" button is in the icon row, first, the same size as the others; its tooltip says "Credits" | Pass | screenshot | 2026-12-02 |
| Pressing "i" opens the credits card over the main menu with its title, list and X | Pass | screenshot | 2026-12-02 |
| The card clears the icon row (after the fix: first 1240 × 840, it covered the row) | Fail, then Pass | two screenshots | 2026-12-02 |
| The list scrolls to the end ("Thank you for playing!") and the scrollbar follows | Pass | screenshot | 2026-12-02 |
| X closes the card; the main menu works again | Pass | screenshot; Play pressed afterwards opened the mode choice | 2026-12-02 |
| No errors in the Console while opening, scrolling and closing | Pass | Console read | 2026-12-02 |
| The Malay text in Play; a real mouse wheel and finger drag; a 19.5:9 phone; Reduce animations | Not tested | for the developer | — |

Checks for Iteration 63 (the main menu logo, D83, and the book icon), 2 Dec 2026. Method: the Game view captured in Edit
Mode and in Play (English, 16:9, `Application.runInBackground` on), the plate's transform read from code; nothing saved
was touched in Play.

| Check | Result | Evidence | Date |
|---|---|---|---|
| The logo shows "Recreo" in Permanent Marker on the kraft board, tilted, with two tapes and the arrows, in Edit Mode | Pass | screenshot | 2026-12-02 |
| The arrows almost touch the right tape (after the developer's request; first at Figma's place, lower down) | Pass | screenshot | 2026-12-02 |
| In Play the logo floats with the menu, keeps its tilt (z 358.5°) and its 80 % scale | Pass | screenshot, transform read | 2026-12-02 |
| The right tape clears the "i" button (first at full size, it covered it) | Fail, then Pass | two screenshots | 2026-12-02 |
| No errors in the Console in Play | Pass | Console read | 2026-12-02 |
| The book icon shows the bookmark line almost in line with the cover (after two moves to the right) | Pass | screenshots in Play | 2026-12-02 |
| A 4:3 window; a 19.5:9 phone; Reduce animations; the credits' new font line on screen | Not tested | for the developer | — |

Checks for Iteration 64 (the click ripple, D84), 2 Dec 2026. Method: Play Mode in MainMenu (English, 16:9), Play →
Journey, taps by simulated mouse clicks on the Game view (new Input System route); the Game view recorded and its
frames read; the ripples' Seconds raised to 40 in Play Mode only (tool calls take longer than 0.4 s), which Unity
reverted on leaving Play; saved objects read back in Edit Mode. PlayerPrefs compared before and after: unchanged
apart from Unity's own session counters.

| Check | Result | Evidence | Date |
|---|---|---|---|
| The tool saves the prefab (a ring, four chevrons, no colliders, layer Diorama3D, NavMeshModifier ignoring the build), the pool of four inactive copies and the installer slot | Pass | readback, content test | 2026-12-02 |
| The two textures import as plain textures with mipmaps (first saved in `Art/UI` as `Px_Click*`, where the UI rule made them sprites without mipmaps; moved to `Art/Models/Town`) | Fail, then Pass | import settings read | 2026-12-02 |
| A street tap walks the player and shows the ripple at the destination: a green ring with its dark edge, flat on the ground at the camera's slant, the chevrons pointing inward, hidden behind nearer objects | Pass | recorded frames, screenshots | 2026-12-02 |
| `AudioConfig` → Town Tap is `drop_002` at 0.45 | Pass | readback | 2026-12-02 |
| No errors in the Console in Play | Pass | Console read | 2026-12-02 |
| A spot tap's ripple at the stand point; the sound heard; Reduce animations giving no ripple; the real 0.4 s by eye; quick taps reusing the pool; a phone | Not tested | for the developer (the last tap failed: the Game view had lost focus) | — |

Checks for Iteration 65 (the kraft cursor set, D85, and taps behind a litter pile), 2 Dec 2026. Method: Edit Mode ray
casts from the town camera at points on the paving behind each pile; Play Mode in MainMenu and Level 1 (English, 16:9),
mouse input queued through the Input System (`InputSystem.QueueStateEvent`) and `CursorService`'s choice read back from
code (the system cursor is not drawn in screenshots); for the item checks the game's time was stopped (`Time.timeScale`
0, put back to 1) so the item stayed put; saved objects read back in Edit Mode. PlayerPrefs restored to the backup
taken at the start of the session.

| Check | Result | Evidence | Date |
|---|---|---|---|
| Rays from the town camera at paving 0.3 m or more behind each heap's outline reach the tap floor, not the spot (the first try, a box round the pile, still caught about a metre behind it) | Fail, then Pass | ray casts in Edit Mode | 2026-12-02 |
| The tool saves four tap areas per spot (pile hull, sign board, sign pole, marker), all triggers on Diorama3D and wired to `TownSpotView` (the pole box first came out empty) | Fail, then Pass | readback, content test | 2026-12-02 |
| A click on the paving behind the Campus pile walks the player there (0.13 m from the aim), not to the front of the pile | Pass | screenshot, player position read | 2026-12-02 |
| Main menu: Hover over Play, Default over empty space, Press while the button is held, Default after release | Pass | the service's choice read back | 2026-12-02 |
| Walkable town: Hover over a pile (on and off screen), Default on the paving behind it, Hover over the Back button | Pass | the service's choice read back | 2026-12-02 |
| Level 1: Grab over an item, Drag on the press (Press at first: fixed) and while dragging, Grab after release | Fail, then Pass | the service's choice read back | 2026-12-02 |
| No errors or warnings in the Console in Play | Pass | Console read | 2026-12-02 |
| The cursors' look on screen (size, crispness), a high-DPI screen, a rescuable item's Hover (Level 2), the Windows build, Android unchanged | Not tested | for the developer | — |

Platform checks (D16; candidate test cases for REPORT_CHANGES U49). Run TC01–TC07 on each platform.

| Check | Windows | Web, computer browser | Web, phone browser | Android APK |
|---|---|---|---|---|
| Starts with no errors | ✅ v1.6, 2026-10-31 (windowed; player log clean apart from Unity's unreachable analytics servers); ✅ v1.2, 2026-10-11 (headless) | ⬜ | ⬜ | ⬜ |
| TC01–TC05 (play, sorting, score, levels) | TC01 ✅ v1.6, 2026-10-31 (Main → Kembara → Level 1 with its items); TC02–TC05 ⬜ (the developer and their lecturer are testing the v1.6 build) | ⬜ | ⬜ | ⬜ |
| Drag-and-drop | ⬜ mouse | ⬜ mouse | ⬜ touch | ⬜ touch |
| TC06 sounds | ⬜ | ⬜ (browsers start sound only after the first click or tap) | ⬜ | ⬜ |
| TC07 Quit | ⬜ | Not applicable (no Quit button) | Not applicable | ⬜ |
| Language and achievements remembered after restart | ⬜ | ⬜ | ⬜ | ⬜ |
| Landscape layout; rotate prompt in portrait | ⬜ | ⬜ | ⬜ | ⬜ (locked to landscape) |
| Android Back button | — | — | — | ⬜ |

Defects found during alpha testing:

| # | Test ID | Defect | Fix | Retest result |
|---|---|---|---|---|
| 1 | — (layout) | How to Play: "Try dragging me!" caption overlapped the example item card (2026-10-07) | Moved the caption left of the card | Pass |
| 2 | — (layout) | How to Play: the 3 older category cards kept their old 500-pixel width, so 4 cards ran off the screen (2026-10-11) | Set all 4 cards to 400 pixels | Pass (screenshot) |
| 3 | — (layout) | "Tahap Seterusnya" wrapped onto two lines in the results button (2026-10-11) | Button labels shrink to fit one line (28–52 pt) | Pass (measured: 1 line at 41.7 pt) |
| 4 | — (wiring) | Recycling Guide stayed empty: its card prefab reference had not saved, so the Console showed "The Object you want to instantiate is null" (2026-10-11, v1.2) | Re-assigned and saved; a reference check of every scene and prefab added to the testing routine | Pass (36 cards shown) |
| 5 | — (Editor only) | In the Editor (not playing), the Challenge and Recycling Guide menu buttons showed "Main", copied from the Play button; the game itself showed the right labels (2026-10-13) | Every `LocalizedText` label now stores its Malay text for the Editor preview (19 labels) | Pass (labels read back) |
| 6 | — (feedback) | A missed item's note ("Sepatutnya: …") shrank with the card as it flew into the bin, so it couldn't be read, and the bin's "Terlepas!" overlapped the arriving card (2026-10-17) | The card now stays put for 0.6 s showing the note, then flies in over 0.5 s while the note fades; the bin's text appears when it lands; the end of a level or run waits 1.3 s for it | Pass (screenshots) |
| 7 | — (layout) | Longer notes such as "Sepatutnya: Plastik & Logam" shrank to 16 pt to fit the fixed-width name bubble (2026-10-17) | The bubble grows to fit its text, at 24 pt | Pass (screenshot) |
| 8 | — (Challenge) | A missed item's bin said "Nyawa tinggal: 2" as it landed, after another miss had already left 1 life (the HUD showed 1) (2026-10-17) | The bin now says "Terlepas!"; the HUD shows the lives at once | Pass (label text read back) |
| 9 | — (layout) | How to Play: the new, longer steps ran into the "Cuba seret saya!" caption (2026-10-17) | Steps box widened (text shrinks to fit, 28–36 pt); caption centred under the example card | Pass (screenshot) |
| 11 | — (layout) | Main menu: with the fourth icon (D41) the ? button touched the top of the title's "O" at 16:9 (2026-10-25) | Title moved down 40 px | Pass (screenshot) |
| 12 | — (layout) | Leaderboard: the scores showed at 26 pt, smaller than the names (a size limit copied from the achievement row), and the tenth row nearly touched the bottom buttons (2026-10-25) | Scores fixed at 36 pt, dates at 26 pt; row gap 4 px and the list moved up | Pass (screenshot) |
| 13 | — (layout) | Nickname pop-up: the Malay title "Tukar nama samaran anda" wrapped onto two lines (2026-10-25) | Title on one line, shrinking to fit (40–68 pt) | Pass (screenshot) |
| 14 | — (layout) | Challenge end card: the Malay "join the leaderboard" line wrapped onto two lines and touched the golden-items line (2026-10-25) | The line stays on one line and shrinks to fit (22–32 pt) | Pass (screenshot) |
| 15 | — (3D) | The 3D items and bins showed their backs: Blender's front faces away from Unity's camera (2026-10-29) | The model stage turns items 200° and bins 180° (`itemRestYaw`, `binYaw`) | Pass (screenshots) |
| 16 | — (3D) | The models imported without their textures (2026-10-29) | Textures copied next to the models and found by name on import; materials extracted | Pass (screenshots) |
| 17 | — (3D) | The bin lid didn't open: the hinge is named `PAPER_LidHinge` (one prefix per bin), not `LidHinge` (2026-10-29) | `ModelSlot.FindPart` also matches a name ending in `_LidHinge` | Pass (lid values and screenshot) |
| 18 | — (layout) | The 3D bins drew at about half the old bins' width, mostly off-screen, with the name tag half off the label panel (2026-10-29) | Bin render area 400 × 500 (texture 320 × 400), points text moved up | Pass (screenshots at 16:9 and 19.5:9) |
| 19 | — (Editor only) | Outside Play Mode a white rectangle covered the bins: each bin's `Model` RawImage had no texture yet and drew white (found by the developer, 2026-10-29) | `Body/Model` starts switched off; each scene bin's `Body` shows its still picture | Pass (Scene view screenshot) |
| 21 | — (text) | The empty Leaderboard said "Finish all three Journey levels, choose a nickname, then play Challenge", but since D50 there is nowhere to choose a nickname before playing (found by the developer, 2026-10-31) | `leaderboard.empty` now says the nickname is chosen when the run ends (both languages) | Pass (screenshots in Malay and English) |
| 22 | — (skill check) | The first frame after the token was tapped could carry a long real-time step, so the needle jumped past round 1's zone and the round counted as a miss (found in testing, 2026-10-31) | One frame moves the needle at most 0.05 s | Pass (hit, miss, hit, miss, hit came out exactly as pressed) |
| 20 | — (pause) | Pressing Menu in the pause card showed the level results or the Challenge end card (reported by the developer, 2026-10-31). **Not reproduced:** pressing Menu from code loaded the main menu in both modes, and no `LevelCompleted` or `ChallengeFinished` was published | The button became End Game (D49), which shows the end card on purpose; the Menu path no longer exists | Pass (End Game checks above); the original cause unknown |
| 23 | — (full bins) | The fill carried over between levels: the next level's 3-2-1 and the results showed the last level's "Full!" tags and dirt (reported by the developer as "shared across level", 2026-11-04) | `BinFillController.Reset` empties every bin (D65) | Pass (Play: every bin 0 in Level 3's 3-2-1 after a Level 2 run) |
| 24 | — (full bins) | Bins filled "way too quickly" (the developer, 2026-11-04): missed items counted, and 4 / 3 / 4 filled nearly every bin | Only sorted items fill bins (Misses Fill Bins off); capacities 4 / 6 / 8 (D65) | Pass (Play: 2 misses filled nothing; Plastic & Metal full at its 4th sort) |
| 25 | — (pixel look) | Switching Sharper pictures on made the models blurrier (the developer, 2026-11-04): the block size doubled on pictures made before the switch, and the ink was half as thick in a 2× picture | Blocks in normal-size texels; ink × each camera's picture scale (D65) | Pass (screenshots before and after the switch: same block size) |
| 26 | — (toon styles) | A style's template values (tones, palette, rim, ink) never reached the models: copying the model's material reset them to the shader's defaults (found while testing the new Sandbox section, 2026-11-04) | `ModelStage.KeepStyleValues` | Pass (Palette Levels 7 → 3 reached all 80 copies, then back to 7) |
| 27 | — (dioramas) | The menu diorama drew only one dark blob: the FBX camera's clip planes came in ×100 (near 30 m), and without a DepthOnly pass the depth-primed renderer dropped the colour pass (found while building, 2026-11-08) | The tool sets the clip planes; the shader has a DepthOnly pass | Pass (the full street in the texture) |
| 28 | — (dioramas) | The menu went black and its 3D bins vanished in Edit Mode after assets were saved: saving released the saved render textures, and rigs only drew when the scene opened (2026-11-08) | `DioramaRig` and `ModelRig` redraw when their texture is released | Pass (saved, then the menu showed again with no reload) |
| 29 | — (dioramas) | A swap of `RenderSettings.sun` while drawing the diorama was writing the diorama Sun into the main menu scene (2026-11-08) | Removed: a pixel comparison showed the same picture without it (URP limits each camera to lights on its layers); the scene's sun left empty | Pass (`ContentTests` checks the empty sun) |
| 30 | — (3D items) | A black triangle at the bottom of the sardine tin's and the coffee jar's label (found by the developer, screenshot, 2026-11-10). The ink outline also drew the inner side of thin two-sided shells and pushed it through the outer side (42 shells in 28 of 36 items) | Ink Depth Push in `ToonCelInk` and `ToonPixelCel`: the ink is moved back in depth by a multiple of its width | Pass in Edit Mode (pictures of 40 models before and after); ⚠️ not seen in Play, the developer retests |
| 31 | — (dioramas) | Ten faults circled by the developer in seven screenshots (2026-11-10): trees on the kerb, a plain recycling sign and big lanterns (menu); a buried walkway, floating palms and a hard grass edge (Level 1); misaligned handles, a sack that read as a gas cylinder and a plain wok (Level 2); a slide tilted the wrong way, floating brooms and plain bags and leaf piles (Level 3) | Rebuilt in Blender (Iteration 28); three new checks in the kit (`ground_report`, `floor_report`, `lean_report`) so the same faults are caught before export | Checked in Blender (reports clean for the three levels, camera views); ⚠️ the developer retests in the game |
| 32 | — (bins) | The Plastic & Metal and Glass logos looked alike (both a bottle beside a round container); the developer: "The bin logo should be easy for player to recognize" (2026-11-10) | Each logo redrawn with its own silhouette; bigger recycling arrows (Iteration 29) | Looked at as pictures at full and at bin size; ⚠️ the developer retests in the game |
| 33 | — (dioramas) | Main menu background: 81 older parts touched nothing (sills, shutters, lantern cords, canopy bars, a car); canopies ran through the shop signs; two tree trunks passed through canopies (found with the kit's reports, 2026-11-10) | `fix_menu_gaps.py` and `build_menu_details.py` (Iteration 29) | Reports empty in Blender; ⚠️ the developer retests in the game |
| 34 | — (bins) | In Levels 1–3 the bin's name tag lay over the logo's picture, and the logo itself was only about 88 units wide (found by the developer while testing, 2026-11-13) | D67: a logo sticker about 156 units square on the bin's front, drawn by the UI; the name tag off; size and switches in the Sandbox (Iteration 31) | Seen in Edit Mode (screenshots before and after); ⚠️ the developer retests in the game |
| 35 | — (bins) | The first logo sticker (D67) looked "horrible" in play: a framed square picture as wide as the bin (found by the developer, screenshot, 2026-11-13) | Redesigned in Figma after the developer's two reference pictures: a smaller white rounded card with the pictogram and the name on a band (Iteration 32) | Seen in Edit Mode (screenshot); ⚠️ the developer retests in the game |
| 36 | — (editor) | The 3D dioramas look dark in the Scene view (asked by the developer, 2026-11-13): it draws with the 2D renderer, which gives 3D models no sun. Not a fault of the game | A viewer window (Recreo → Diorama Viewer) | The campus seen lit in the window |
| 37 | — (dioramas) | Unity dropped about 370 polygons of the main menu town's solid mesh on import ("self-intersecting and has been discarded"), after the new props and trees (found in the console, 2026-11-14) | The Blender kit triangulates every mesh on export (`dio_kit.export`) | Pass (the FBX imported again with no such warning in Editor.log) |
| 38 | — (dioramas) | Main menu town: the drop-off's open boxes were solid blocks with flaps on top ("the box doesn't have a hole"), their end flaps too long; the striped canopies were flat boards fixed halfway up the shop signs, raised towards the street ("they need a curve and it misplaced"); the signs were held up only by those boards (found by the developer, four screenshots, 2026-11-14) | Hollow boxes with flaps hinged at the rim and paper inside; curved awnings under the signs, fixed to the pillars; signs moved up to the cornice (Iteration 38) | Pass in Blender (no floating parts, close-up and camera looks); ⚠️ the developer retests in the game |
| 39 | — (menu moves) | During a camera move the screen turned plain light blue until the next screen appeared (found by the developer, 14 Nov 2026): fading the UI canvas's root CanvasGroup to 0 made Unity stop drawing the whole canvas, the town picture included, although the picture's own CanvasGroup ignored parent groups | The town picture and the flat Background moved to their own `BackgroundCanvas` behind the UI canvas (Iteration 40) | Pass (Play, from code: screenshots during a 3 s flight show the town) |
| 40 | — (menu moves) | A brief stutter after the camera's flight, before the next screen's buttons came in (found by the developer, 14 Nov 2026): the scene switch's long frame (about 0.4 s in the Editor: the new scene's set-up and the clean-up of unused assets) fell just as the camera came to rest | Load first, fly after: the long frame now falls on the still picture after the buttons fade; the next screen flies the camera (Iteration 42) | Pass (Play, from code: no slow frame during either flight) |
| 41 | — (menu moves) | After Iteration 42 a long frame (about 0.35–0.4 s in the Editor) remained when a menu screen opened, now on a still picture after the buttons' fade; measured to come from the full scene swap, not from loading the town (the developer asked how to remove it, 14 Nov 2026) | D70: the five menu screens are panels of one scene, so a switch loads nothing (Iteration 43) | Pass (Play, from code: worst frame 13–36 ms on every switch, twice) |
| 10 | — (layout) | Results card: Next Level, Retry Level and Menu sat off-centre to the right and Menu stuck out of the card. The three buttons (1020 px) were wider than their 900 px row, and a layout group only centres children that fit (found by the developer while beta testing, 2026-10-18) | Row widened to 1040 px (the card is 1100 px) | Pass (screenshots 2026-10-22: Level 1 and Level 2 results in English, Level 2 in Malay; all three buttons centred inside the card) |
| 42 | — (walkable town) | A click on the paving just behind a spot's litter pile walked the player to the front of the pile, not to where they clicked (found by the developer, 2 Dec 2026, with a screenshot of the Recycling Corner and Campus Bus Stop piles): each spot's one invisible tap box (3.6 m wide, 1.9 m tall) stood in the way of the slanted camera's ray | Each spot's tap areas hug what can be seen: a convex mesh collider made from the pile's mesh, boxes round the sign's board and pole, and one round the "!" (Iteration 65, `TownTapAreaTool`) | Pass (Edit Mode rays behind each pile; Play: a click behind the Campus pile walked there, 2 Dec 2026) |
| 43 | — (bins) | The Paper bin's logo sticker (D67, a card drawn by the UI over the 3D bin) poked past the bin's edge (found by the developer, 2 Dec 2026, screenshot) | D88: no UI sticker; the bin's picture and name printed on the 3D bin's own label face, so it can never stick out (Iteration 66) | Pass (Play, Level 1, 3 Dec 2026: the labels on the bins in both looks) |
| 44 | — (tutorial room) | The practice room's white cabinet looked patchy (found by the developer, 2 Dec 2026, screenshot): the Poly Haven model's chipped-paint texture, baked into vertex colours, came out as grey and brown blotches | Repainted in flat colours by `practice_cabinet_paint.py` (paint, wood top, metal handles, dark insides), Iteration 66 | Pass in Blender (3 Dec 2026); ⚠️ not yet seen in the tutorial |
| 45 | — (bins, D89) | The contaminated tag's text wrapped and ran into the bin's float text ("+10", "Salah") above it (found in the Play check, 3 Dec 2026) | An explicit line break ("Contaminated!" / "Hold to clean") and a taller tag box, 360 × 100 at y 275 (`ContaminationTool.SetBinTag`), Iteration 67 | Pass (Play, Level 2, 3 Dec 2026) |
| 46 | — (results, D89) | The report's verdict overlapped its mistakes panel (Play check, 3 Dec 2026) | The verdict moved up (y −140), the panel down to y −290 | Pass (Play, 3 Dec 2026) |
| 47 | — (results, D89) | Long mistake rows wrapped onto two lines (Play check, 3 Dec 2026) | One line each, no wrap, auto-size 28 → 18 pt | Pass (Play, English, 3 Dec 2026); ⚠️ Malay not seen |
| 48 | — (results, D89) | After End Game with a bin still contaminated, the verdict said "All bins clean" and the bin kept its points (Play check, 3 Dec 2026) | Bins left contaminated at the level's end lose their batches like cleaned ones (`SortingController.ForfeitContaminated`) | Pass (Play, End Game, 3 Dec 2026); ⚠️ a time-out not seen |
| 49 | — (results, D89) | A bin contaminated while empty gave "Items sent to landfill: 0 (−0 points)" (Play check, 3 Dec 2026) | A separate verdict: "Contaminated bins: N. They were empty, so no points were lost." | ⚠️ The new line not seen on screen; its key and code path checked (ContentTests) |
| 50 | — (bins, D88) | The bins' label text was too pixelated to read (found by the developer, 3 Dec 2026, screenshot of the Paper, Plastic & Metal and Glass bins): the toon style's Pixel Size 2 blocks, and label pictures without mipmaps | Mipmaps on the eight label pictures; the Recreo toon shaders mark the label and `PixelSample` draws it smoothly (PlayFieldConfig → Crisp Bin Labels, on) | Pass (Play, Levels 1 and 3, both looks, 3 Dec 2026); ⚠️ a phone |
| 51 | — (Blender, D86) | Blender crashed twice while the sky island was built through the live MCP session (3 Dec 2026): once in its autosave (the waterfall's UV layer had been written through a stale reference), once inside an operator | The stale reference fixed; the island is built in Blender's background mode (`run_sky_island.py`), which checks every mesh's attribute lengths before saving | Pass (every later build headless, no crash) |
| 52 | — (island, D86) | A gap between the bridge and its parapets: they looked separate (the developer, 3 Dec 2026) | One solid parapet per side, joined to the deck and the posts | Pass (Blender renders, Scene view) |
| 53 | — (island, D86) | The lanterns' light was not at their top (the developer, 3 Dec 2026) | Poly Haven's Wooden Lantern on top of each post, with our own candle and flame inside its glass | Pass (Blender renders) |
| 54 | — (water, D86) | The new water shader drew pale squares, then thin seam lines, on the pond (Claude's check, 3 Dec 2026) | Gradient noise with an integer hash instead of square-grid value noise; `#pragma target 3.5` | Pass (Play, the pond) |
| 55 | — (island, D86) | The worn trail was invisible in Unity (its faces were wound the wrong way, so back-face culling hid them) | The trail's faces turned the right way in the builder | Pass (Scene view) |
| 56 | — (island, D86) | The water showed through gaps in the pond's rocks (the developer, 3 Dec 2026) | The rocks set on the pond's rim, overlapping, with pebbles in the gaps | Pass (Scene view, `Screenshot/D86_SkyIsland_PondRocks_After.png`); ⚠️ not in Play |
| 57 | — (island, D86) | The tower's pots overlapped each other and had no soil; the crate carried odd items and a white box (the developer, 3–4 Dec 2026) | Medium-poly lathe pots set apart, on saucers, with soil and pebbles, the grass kept clear; an empty slat crate | Pass (Blender renders, Scene view); ⚠️ not in Play |
| 58 | — (player, D86) | The player figure v2 (the developer, 3–4 Dec 2026): eye shine, brows and a mouth that looked wrong, the hair full of problems, the straps stopping short of the shoulders, rings at the joints and a blob hand, shoes "like a ball on a plate" (their words: "are you sure that you sculpted it correctly?"), a plain back and an odd seat | Figure v3: the original simple face, one smooth hair shell, straps into the bag's lower corners with buckles, continuous arms and legs with mitten hands, trainers with sole, toe cap, heel tab and laces, a rounded backpack, a filled seat | Pass (Blender renders, Scene view); ⚠️ not seen walking in Play |

Automated unit tests (Edit Mode), run through the Unity Test Runner (assembly `Recreo.Tests.EditMode`):
**413 / 413 passed**, 0 failed, 0 skipped, on 2026-12-04 (again after Iteration 70's version bump, before the beta builds;
first after Iteration 69: +2 `TownTests` for the sky island's route, +1 content check, the island saved in the main menu);
410 / 410 on 2026-12-03 (after Iteration 68: +1 content check, the crisp bin labels);
409 / 409 on 2026-12-03 (after Iteration 67: +10 `BinContaminationTests`, +1 content check, contamination);
398 / 398 on 2026-12-03 (after Iteration 66: a content check replaced, the bin labels);
398 / 398 on 2026-12-02 (after Iteration 65: +2 content checks, the spot tap areas and the cursor set);
396 / 396 on 2026-12-02 (after Iteration 64: +1 content check, the click ripple);
395 / 395 on 2026-12-02 (after Iteration 63: +1 content check, the logo);
394 / 394 on 2026-12-02 (after Iteration 62: +1 content check, the credits);
393 / 393 on 2026-12-02 (after Iteration 61, no new test);
393 / 393 on 2026-12-01 (after Iteration 59: +15 `TutorialTests`, +3 tutorial content checks, the Gameplay rig count 3 → 4);
366 / 366 on 2026-11-23 (after the item pictures' crop fix, Iteration 49; no new test);
366 / 366 on 2026-11-23 (after Iteration 49: +1 content check, the items' descriptions and notes);
365 / 365 on 2026-11-23 (after Iteration 48: the UI kit check rewritten for the cardboard fonts, no new test);
365 / 365 on 2026-11-21 (after Iteration 46: +1 content check, the menu's live town; two menu checks updated);
364 / 364 on 2026-11-21 (after Iteration 44: +2 content checks, the renderers and no Light2D);
362 / 362 on 2026-11-14 (after Iteration 43: −4 `MenuNavigationTests` and −5 per-scene content checks, archived or replaced; +3 `MenuScreensTests`, +1 content check);
367 / 367 on 2026-11-14 (after Iteration 41: +5 `MenuEntranceTests`);
362 / 362 on 2026-11-14 (after Iterations 39–40: +4 `MenuNavigationTests`, +5 content checks, one per menu scene);
353 / 353 on 2026-11-14 (after Iterations 36–38: +1 content check in 36);
352 / 352 on 2026-11-14 (after Iteration 34: +1 `DioramaConfigTests`);
351 / 351 on 2026-11-13 (after Iteration 31: +1 content check);
350 / 350 on 2026-11-13 (after Iteration 30: +1 content check);
349 / 349 on 2026-11-10 (after Iteration 29: +2 `DioramaConfigTests`);
347 / 347 on 2026-11-10 (after Iteration 28: +5 `DioramaConfigTests` cases, +1 content check);
341 / 341 on 2026-11-08 (after Iterations 26–27); 340 / 340 (after Iteration 25);
330 / 330 on 2026-11-08 (after Iteration 24: +3 `DioramaConfigTests`, +1 content check);
326 / 326 earlier on 2026-11-08 (after Iteration 23: +3 content checks);
323 / 323 on 2026-11-04 evening (after Iterations 21–22: +6 `BinFillTests`, +5 content cases);
312 / 312 earlier on 2026-11-04 (after Iteration 20: +3 content checks, +1 `VisualEffectsTests`);
308 / 308 on 2026-11-03 (after Iteration 19: +6 `UiLookTests`, +1 content check);
301 / 301 earlier that day (after Iteration 18: +6 `VisualEffectsTests`, +1 content check);
294 / 294 on 2026-10-31 (after Iteration 16: +39 tests, −4 perfect-drop tests); 259 / 259
earlier that day (after Iteration 15, v1.6: +36 tests); 223 / 223 on 2026-10-30
(after Iteration 14, the sandbox: +1 colour-defaults test, +1 content check; 221 / 221 on 2026-10-29 after Iteration 13, v1.5: the 16 contamination tests and one
Challenge drop-count test went, 12 new tests came; 226 / 226 on 2026-10-25 after Iteration 12 step 5; 197 / 197 after step 4; 185 / 185 after step 3; 179 / 179
after step 2; 159 / 159 after step 1; 155 / 155 after Iteration 11 and on 2026-10-18 after Iteration 10; 152 / 152 on
2026-10-17; 130 / 130 on 2026-10-11 for v1.2).
To re-run: Window → General → Test Runner → EditMode → Run All.

| Test class | What it verifies | Tests | Passing | Date |
|---|---|---|---|---|
| `LevelModelTests` | Score reset, every item handed out once, +10 / +5 / +2, a wrong drop and retry, guide timing with 2, 3 and 4 bins, mistakes counted per item, `GuideShown`, `AllFirstTry`, completion by sorts and misses, first-try accuracy with misses, no sorting or missing after completion; v1.6: ending early misses the rest (3), mystery items (not in Level 1, the chance, one at a time, +5 first try, nothing after a mistake; 5), a rescued item's half points and attempt 2, a rescued mystery item without its bonus (2), the skill check multiplier (next sort, 5 sorts, 0 hits, a wrong drop uses none, replaced; 5) | 30 | 30 / 30 | 2026-10-31 |
| `ItemFieldTests` | First item at once; items one gap apart up to the maximum; an item expires when its time runs out; a held item doesn't; a removed item frees its place after the gap; empty once every item has come and gone; new settings apply to new items; stop freezes the field; v1.6: a frozen field holds every countdown but still spawns; `Return` brings a missed item back with a new life and no new-item event, and does nothing once stopped | 11 | 11 / 11 | 2026-10-31 |
| `SkillCheckTests` | Starts at 12 o'clock outside the zone; the needle turns once per sweep and wraps; inside the zone is perfect and just outside isn't; the zone starts within its limits (lowest and highest roll); a stopped check is never perfect (D51) | 6 | 6 / 6 | 2026-10-31 |
| `FreezeChargeTests` | A Freeze after 5 first-try sorts in a row; a mistake restarts the count; charges stop at the maximum; using one and its game-time countdown; one at a time; 0 charges = off (D53); the meter's progress (D57) | 7 | 7 / 7 | 2026-10-31 |
| `SkillCheckSeriesTests` | The first round is the easiest; each round faster with a smaller zone; a press in the zone hits, outside misses; no press past the zone misses; presses between rounds ignored and the next round after the gap; every round played, the hits counted; the zone ends before 12 o'clock (D56) | 8 | 8 / 8 | 2026-10-31 |
| `SkillTokenScheduleTests` | A level: none for 0, one in the window's middle, still due until it appears, three spread out (2 rolls), never more than items − 1; Challenge: after 8 sorts and by chance, the cooldown, the limit per run, never at 0 chance (D56) | 10 | 10 / 10 | 2026-10-31 |
| `SkillMultiplierTests` | The multiplier for 0, 1, 3, 5, 9 hits; an empty table; 0-point sorts use no sort; rounding; 1 or no sorts clears it (D56) | 9 | 9 / 9 | 2026-10-31 |
| `SpawnPositionsTests` | Inside the area; outside blocked areas; far enough from other items when there is room; still inside the area when crowded | 4 | 4 / 4 | 2026-10-17 |
| `StreakCounterTests` | Grows on first tries; restarts on a later try or a reset | 2 | 2 / 2 | 2026-10-17 |
| `ScoringTests` | Points table, time bonus default, star thresholds (incl. exact 90 / 70 / 50 %), `ScoreModel` | 16 | 16 / 16 | 2026-10-17 |
| `LevelTimerTests` | Countdown, never below 0, pause / resume, stop, time-up raised once, bonus, no bonus after time-up, m:ss format, extra time (and none after time-up) | 18 | 18 / 18 | 2026-10-17 |
| `LevelResultTests` | Total = items + bonus; no bonus after time-out; stars ignore time; missed items counted and costing stars; an ended level has no bonus (D49) | 5 | 5 / 5 | 2026-10-31 |
| `AchievementTrackerTests` | Every rule for all 10 achievements, including the cases that must not unlock; unlock once; reset; a missed item breaks the streak; a retried level counts once (with 3 stars on a retry, or not finished at all); an ended level unlocks no finish achievement (2, D49) | 28 | 28 / 28 | 2026-10-31 |
| `LocalizerTests` | Current language, switch + event, unknown language, fallback to English, empty text falls back, missing key returns the key (reported once), `TryGet`, `Format` | 9 | 9 / 9 | 2026-10-17 |
| `GuideMessageTests` | Bin name and sentence in the message; hint added only when it exists | 3 | 3 / 3 | 2026-10-17 |
| `EventBusTests` | Publish reaches subscribers; unsubscribe stops delivery | 2 | 2 / 2 | 2026-10-17 |
| `EaseTests` | Every easing curve starts at 0 and ends at 1; out-curves start fast and `InCubic` slow; `OutBack` overshoots a little (between 5 and 15 %) | 4 | 4 / 4 | 2026-10-22 |
| `ContentTests` | (since 3 Dec 2026, Iteration 68: `TheBinLabels_StayReadable_InThePixelLook`: Crisp Bin Labels on, mipmaps on the label pictures, the mark in the three Recreo toon shaders and in `PixelSample`) (since 3 Dec 2026, D89: `Contamination_LevelsLookSoundsTextAndReportAreSet`: Levels 1–3 Contaminate After 0/3/3, the grime and glow values, the two sound slots, `UI_ResultsPanel`'s report slots and its column saved inactive, every new key in both tables, step 5 in `howto.steps`, the dirty-bin lesson soiling one wrong sort short of the limit before the clean lesson, which starts contaminated) (since 2 Dec 2026, D88: `TheBinLogoSticker_IsSetUp_InTheCatalogThePrefabAndTheScenes` replaced by `TheBinLabels_AreOnThe3DBins_InTwoLooks`: both label pictures per bin, 640 × 880, paired by name, every bin model's `_Logo` on the Marker picture, Marker the default, no `Logo` or `NameTag` in `UI_Bin`) (since 23 Nov 2026, D72: `PixelUiKit_FontsAndSkillCheckAreWired` became `UiKit_FontsAndSkillCheckAreWired`: the four cardboard font assets, Archivo's bold weight, no scene or prefab on a pixel font, the chalkboard skill check) (39 since 8 Nov: the play scenes' bin rigs, textures and saved Freeze button (2 cases), Gameplay's saved background, the list prefabs' `CanvasGroup`; 36 since 4 Nov, D61–D65; 31 since 4 Nov, D60: the style templates, the main menu rigs and saved version text, the menus' saved backdrop materials, no blank RawImage, the folder layout; 28 since 3 Nov, D59: the menu look's config, profile and Systems slot, every menu scene's camera canvas, `MenuPostView` and `Backdrop`, the four menu bins; 27 since 3 Nov: `VisualEffectsConfig` exists with the toon shader, picture sizes under 2048, both prefabs' shadows wired; 26 since 31 Oct: each level's skill check settings work, 3 levels; 23 since 30 Oct: `PlayFieldConfig` exists with working values; 22 since v1.5: every item has a 3D model; every bin has a model and a picture; the tricky ids updated for D45) Both string tables: same keys, no duplicates, no empty text; every code key, item, category, achievement and fact has text; the 10 tricky items; levels 2 / 3 / 4 bins, 6 / 12 / 18 items, 45 / 60 / 80 s, setting name and picture; every item in exactly one level; the item catalog in level order; Challenge config and its facts; every `LocalizedText` key in scenes and prefabs exists; each level's items at once and lifetime (longer than the 2 s warning); every item has a picture; the rank titles (`RankConfig` starts at 0, goes up, every title has text, 9 stars at most) | 26 | 26 / 26 (D68, +1) `PixelUiKit_FontsAndSkillCheckAreWired`: the three font assets, the Bold weight link, the chalkboard card, the wired ring label, the title saved off. (D71 B0, 21 Nov 2026, +2) `Urp_MainCamerasUseTheUniversalRenderer_AndIndexesOneAndTwoStay`: the three renderers in order, all Universal, RendererMain with post-processing data, `PlayFieldConfig` on index 1, `Renderer2D` archived; `BuildScenes_HaveNoLight2D`. (D71 B2, 21 Nov 2026, +1) `MainMenu_DrawsItsTownLive_WithTheUiStackedOnTop`: Draws To Screen, the Overlay UI camera in the town camera's stack, no `Diorama` RawImage and no `RT_Diorama_Menu`, the calm Volume, Depth of Field in both profiles, Color Adjustments in the calm one; the two menu checks now expect that set-up. (D82, 2 Dec 2026, +1) `MainMenu_HasTheCredits_WithTheRequiredCcByCredits`: the "i" button, the panel saved off, the four slots, both languages carrying the two CC BY credits in full. (D83, 2 Dec 2026, +1) `MainMenu_Logo_IsTheMarkerPlate_AndItsFontIsCredited`: the Permanent Marker font asset and licence, the scene on the font, the tapes and arrows with their sprite, both languages crediting the font. (D84, 2 Dec 2026, +1) `Town_HasTheClickRipple_SavedPoolPrefabAndSound`: the ripple prefab (view, ring, four chevrons each pointing at the middle, no colliders, layer Diorama3D, a NavMeshModifier ignoring the build), both textures plain with mipmaps, the saved pool in MainMenu (three or more prefab copies), the tap sound wired with a volume of 0.05–1. (Iteration 65, 2 Dec 2026, +2) `Town_SpotTapAreas_HugThePileSignAndMarker`: each of the four spots has a pile, sign board and sign pole tap area in the saved MainMenu, its Tap Area slot and exactly three More Tap Areas filled, the pile areas convex trigger mesh colliders, and `TownSpotView.Owns` answers for its own areas only; `Cursors_AreImportedConfiguredAndInTheSystemsPrefab` (D85): `CursorConfig` exists, every kind has a picture in `Art/UI/Cursors` imported as a readable Cursor texture without mipmaps and a hotspot inside it, and the Systems prefab's `CursorService` uses that config. | 2026-10-31 |
| `RankTitleTests` | The rank title at every boundary (0, 2/3, 5/6, 8/9); the rank position goes up with each title; 9 stars at most | 9 | 9 / 9 | 2026-10-22 |
| `PersonalBestsTests` | A first finish with points is a new best (without points it isn't, but is saved); a worse result never lowers a best; total and stars kept separately; an equal total isn't new; nothing saved when nothing changes; the star total; reset; the saved text written and read back, damaged parts skipped | 10 | 10 / 10 | 2026-10-22 |
| `ContaminationTests`, `BinContaminationTests` | (archived with the contamination rate, D47) | 0 (was 10 + 6) | — | 2026-10-29 |
| `BinContaminationTests` (new, D89; the old class of that name is archived, above) | `BinContaminationState`: each wrong sort a step dirtier until the limit contaminates the bin, limit 0 is off, cleaning loses the batch and leaves the bin clean and empty, emptying a full bin keeps its points but not its dirt, `Soil`, `Reset` with a new limit; `LevelModel`: `ForfeitBatch` takes the points off and counts the loss, never below 0, the mistakes list (wrong drops and misses, each once, in order); `LevelResult` carries the numbers and whether contamination was on | 10 | 10 / 10 | 2026-12-03 |
| `LifetimeColourTests` | The timer outline's colour (since 30 Oct from a `PlayFieldConfig` made in the test, whose defaults must be the developer's stops): white at 100, 80 and 55 % left; yellow, orange and red at their stops; a blend between; red at 10 % and 0; out-of-range values clamped | 9 | 9 / 9 | 2026-10-30 |
| `VisualEffectsTests` | (4 Nov, D60: no styles = none picked, an out-of-range pick kept inside the list) (3 Nov, D58) The picture scale with Sharper pictures on (the setting) and off (1); toon shading off without a shader; the studio reflection: the ceiling brighter than the floor, the set colours without soft boxes, white in the top soft box, opaque even for a zero direction | 7 | 7 / 7 | 2026-11-04 |
| `UiLookTests` | (3 Nov, D59) The shadow's shape choice; the corner radius (the border as drawn, at most half the shorter side, 0 without a border); texture coordinates past a picture's edge; the blur in texture units; the config ships with the effects on and has no post-processing without a profile | 6 | 6 / 6 | 2026-11-03 |
| `ChallengeModelTests` | Start state (incl. 2 items, 9 s); first try +10 and +2 s; wrong drop costs a life and shows the guide; 0 points after a mistake; a missed item costs a life; 3 mistakes or misses end the run; harder every 5 sorts up to the limits; no repeats within a round (the drop-count test went with D47); v1.6: mystery items only after 5 sorts, +1 s (2); a rescued item's 5 points, no time, combo ended, no life lost; the skill check reward (+1 s per hit and ×1.6, a 0-point sort uses none, 0 hits; 3) | 14 | 14 / 14 | 2026-10-31 |
| `ChallengeComboGoldenTests` | The combo from the 6th first-try sort (points 10 ×5, 15, 15; total 80); active after 5 with the time bonus unchanged; ended by a wrong drop, a miss or a later-try sort; no golden item before 5 sorts; the chance decides; never two at once; a golden item stays after a wrong drop and leaves when missed; golden +20 and +3 s; +30 in a combo; its mistakes cost one life and earn nothing later; a golden item lasts 60 % of a normal item, a normal item keeps its time (v1.5); a golden item is never a mystery item (v1.6) | 15 | 15 / 15 | 2026-10-31 |
| `NicknameRulesTests` | Valid nicknames (3 and 12 characters, a space, digits); wrong lengths, empty and spaces only rejected; symbols, underscores and tags rejected; spaces at the ends trimmed before the length check | 14 | 14 / 14 | 2026-10-25 |
| `LeaderboardTests` | Highest first with the rank returned; top 10 only (a low score not entered, the lowest dropped); one row per nickname ignoring case, a better score replaces it; a worse or equal score doesn't; ties: older first, then the first entered; 0 not entered; JSON round trip; a damaged save reads as empty (3 cases); joining: Journey not finished, no nickname, placed and saved with its rank, not placed and not saved | 15 | 15 / 15 | 2026-10-25 |
| `ShuffleBagTests` | Every item once per round, reshuffles, never the same item twice in a row, empty pool rejected | 4 | 4 / 4 | 2026-10-17 |
| `RecyclingGuideTrackerTests` | Unlock on a first-try sort only (not after a mistake, not on a wrong drop), unknown ids ignored, each card announced once, the last card completes the Guide | 6 | 6 / 6 | 2026-10-17 |

### A11. Evaluation phase (beta plan) → Report 4.7

Matches Chapter 3 Table 3.9 of the refined report (19 Oct 2026).

| Item | Detail |
|---|---|
| Participants | 30, **aged 18 and above**, mainly university students (D9), recruited by **convenience sampling** |
| Sample size | 30, from Cochran's formula: 95 % confidence (z = 1.96), p = 0.5, 18 % margin of error → 1.96² × 0.5 × 0.5 ÷ 0.18² = 29.64, rounded up to 30 |
| Consent | **Informed consent only** (no parent consent or child assent needed); responses anonymised |
| Location / date(s) | |
| How they play | The **web version**, on the tester's own phone or laptop, or on the developer's laptop; Android users may install the APK instead (D16) |
| Procedure | An **in-person session run by the developer** (decided 19 Oct 2026): briefing and informed consent → play (How to Play, the three Journey levels and at least one Challenge run) → the questionnaire, on the same Google Form. **Since 4 Dec 2026: two Google Forms**, consent (the ERC 2 information sheet) before playing and the questionnaire after it (see Questionnaire) |
| What is measured | **Motivation only** (D17, supervisor) |
| Instrument | **RIMMS** (Loorbach et al., 2015; short form of Keller's IMMS): 12 items, 3 per ARCS dimension (Attention, Relevance, Confidence, Satisfaction), reworded for Recreo (final wording in B2, Chapter 3 Table 3.10) |
| Questionnaire | One Google Form, in **BM and English**: consent, age group, student or not, platform used, then the 12 RIMMS items on a **5-point scale** (1 = Not true … 5 = Very true). **4 Dec 2026 (the developer): two forms.** Form 1, before playing: the full ERC 2 information sheet (BM or English) and the six consent statements. Form 2, after playing: RIMMS v2.1 as above, with its own consent section (neither form collects names, so they can't be matched); age group, student, platform and the 12 items are optional, since ERC 2 lets participants skip any question. Built by the scripts in the report folder's `ERC FORMS\MYERCFORM\`; report wording in `REPORT_CHANGES.md` U136–U138 |
| Build version tested | |

---

## Part B: Chapter 5, Result and Analysis

The sample report presents one table per dimension (response frequencies, mean, standard deviation,
total mean). Each table is followed by a paragraph citing the most common response as (n = x, y%), then
an overall table with a total average mean and an overall percentage (mean ÷ 5 × 100).

### B1. Participants → Report 5.1

| Item | Value |
|---|---|
| Total respondents (n) | |
| Age groups (18–20 / 21–23 / 24–26 / 27+) | |
| Students / non-students | |
| Platform used (Web on computer / Web on phone or tablet / Android APK / Windows) | |
| Gender breakdown (if collected) | |
| Analysis tool | Microsoft Excel: frequency, percentage, mean, standard deviation, and Cronbach's alpha for each ARCS part |
| Raw data file location | |

### B2. Findings by dimension → Report 5.2

Instrument: RIMMS (D17). Answer scale as in the original: 1 = Not true, 2 = Slightly true, 3 = Moderately
true, 4 = Mostly true, 5 = Very true. No item is reverse-worded, so no recoding is needed.

**The item wording is final** (Chapter 3 Table 3.10, checked by the developer on 19 Oct 2026). It was adapted the
way Loorbach et al. (2015) adapted "this lesson" to their own material: each item keeps its meaning, with "this
lesson" becoming Recreo. The code in brackets is the item's code in Keller's IMMS, so it can be traced to the
original. There is no back-translation step (decided 19 Oct 2026). The Malay wording, as used on the Google Form:

Scale: 1 = Tidak benar, 2 = Sedikit benar, 3 = Sederhana benar, 4 = Kebanyakannya benar, 5 = Sangat benar.

| Code | Bahasa Melayu |
|---|---|
| AT1 | Kualiti teks dan gambar dalam Recreo membantu mengekalkan perhatian saya. |
| AT2 | Cara maklumat disusun pada skrin membantu mengekalkan perhatian saya. |
| AT3 | Kepelbagaian item, tahap dan maklum balas membantu mengekalkan perhatian saya pada permainan ini. |
| RE1 | Jelas kepada saya bagaimana kandungan Recreo berkaitan dengan perkara yang sudah saya ketahui. |
| RE2 | Recreo memberi gambaran bahawa cara mengasingkan sisa dengan betul berbaloi untuk diketahui. |
| RE3 | Kandungan Recreo akan berguna kepada saya. |
| CO1 | Semasa bermain Recreo, saya yakin bahawa saya boleh belajar tong yang betul bagi setiap item. |
| CO2 | Selepas bermain Recreo seketika, saya yakin bahawa saya boleh mengasingkan sisa ke dalam tong yang betul. |
| CO3 | Susunan permainan yang baik membantu saya yakin bahawa saya akan mempelajari kandungannya. |
| SA1 | Saya sangat seronok bermain Recreo sehingga saya ingin tahu lebih lanjut tentang kitar semula. |
| SA2 | Saya benar-benar seronok bermain Recreo. |
| SA3 | Saya gembira bermain permainan yang direka dengan baik seperti ini. |

#### Attention → Report 5.2.1

| Code | Statement | 1 | 2 | 3 | 4 | 5 | Mean | Std. Dev. |
|---|---|---|---|---|---|---|---|---|
| AT1 | The quality of the text and pictures in Recreo helped to hold my attention. (11A03) | | | | | | | |
| AT2 | The way the information is arranged on the screen helped keep my attention. (17A06) | | | | | | | |
| AT3 | The variety of items, levels, and feedback helped keep my attention on the game. (28A10) | | | | | | | |
| | **Total mean** | | | | | | | |

#### Relevance → Report 5.2.2

| Code | Statement | 1 | 2 | 3 | 4 | 5 | Mean | Std. Dev. |
|---|---|---|---|---|---|---|---|---|
| RE1 | It is clear to me how the content of Recreo is related to things I already know. (06R01) | | | | | | | |
| RE2 | Recreo gives the impression that sorting waste correctly is worth knowing. (23R06) | | | | | | | |
| RE3 | The content of Recreo will be useful to me. (33R09) | | | | | | | |
| | **Total mean** | | | | | | | |

#### Confidence → Report 5.2.3

| Code | Statement | 1 | 2 | 3 | 4 | 5 | Mean | Std. Dev. |
|---|---|---|---|---|---|---|---|---|
| CO1 | As I played Recreo, I was confident that I could learn which bin each item goes in. (13C05) | | | | | | | |
| CO2 | After playing Recreo for a while, I was confident that I could sort waste into the right bins. (25C07) | | | | | | | |
| CO3 | The good organisation of the game helped me be confident that I would learn the content. (35C09) | | | | | | | |
| | **Total mean** | | | | | | | |

#### Satisfaction → Report 5.2.4

| Code | Statement | 1 | 2 | 3 | 4 | 5 | Mean | Std. Dev. |
|---|---|---|---|---|---|---|---|---|
| SA1 | I enjoyed Recreo so much that I would like to know more about recycling. (14S02) | | | | | | | |
| SA2 | I really enjoyed playing Recreo. (21S03) | | | | | | | |
| SA3 | It was a pleasure to play such a well-designed game. (36S06) | | | | | | | |
| | **Total mean** | | | | | | | |

### B3. Overall findings → Report 5.3

| Dimension | Total mean |
|---|---|
| Attention | |
| Relevance | |
| Confidence | |
| Satisfaction | |
| **Total average mean (overall motivation)** | |
| **Overall percentage** | |
| Cronbach's α per dimension (Excel, B1; the RIMMS paper reports .82–.90) | |

### B4. Observations during play sessions

Difficulties, commonly mis-sorted items, comments. Useful for the discussion and for 6.2 and 6.3.

- **The beta, 4 Dec 2026 (v0.8; Android APK and Windows).** The testers' comments as the developer remembered them
  that evening. Nothing was written down during the sessions, so these are the developer's recollection, not form
  data; the number of testers behind each comment is not known. The proposed fixes are in `NextUpdate.md` 0.000000
  (F1–F7).
  - **F1, performance on Android:** the game lagged on mid-range phones and a "flagship killer" (Poco F6), although it
    runs at Android's default 30 fps; it ran smoothly on the developer's Samsung S25. Testers asked for a 60 fps
    option.
  - **F2, pace:** the game felt too fast-paced; the skill check has no warning sound before it starts.
  - **F3, transitions:** from the town into Levels 1–3, and from the sky island into the practice room, the game starts
    too suddenly; testers suggested a loading screen to give them a moment to take in that a level is starting.
  - **F4, telling materials apart (commonly confused items):** glass and plastic bottles look the same, and metal items
    (for example the drink can) have no shine, so they are hard to recognise as metal.
  - **F5, the bin labels:** hard to read on a PC and unreadable on Android, where they are very small.
  - **F6, the items:** the 3D items need more detail; some testers questioned whether disposable cutlery belongs in
    General waste and the aluminium tray in Plastic & Metal; the items need clear names and explanations.
  - **F7, the tutorial's Skip button:** on the sky island it is big and eye-catching, and some testers pressed it as
    soon as they arrived, without thinking.

---

## Part C: Chapter 6, Conclusion and Recommendation

### C1. Project conclusion → Report 6.1

The sample report restates each objective and the problem statements, and says how each was met.

| Objective (§1.3) | Evidence | Where in report |
|---|---|---|
Wording from the overhaul (REPORT_CHANGES U30, U31). Update it to match the submitted report.

| Objective (§1.3) | Evidence | Where in report |
|---|---|---|
| Design game elements for a 2D educational game on recycling | Flowchart, storyboard, level/scoring design, asset list | Ch 3, Ch 4 |
| Develop a **multi-platform** 2D educational game focusing on recycling | Windows, Web and Android builds (A1) | Ch 4 |
| Evaluate the effectiveness of the game in enhancing **users'** motivation to learn about recycling | RIMMS results (Part B) | Ch 5 |

| Problem statement (§1.2) | How Recreo addresses it | Evidence |
|---|---|---|
| Adults know recycling matters but still put items in the wrong bin, which contaminates recyclables | | |
| Little practical knowledge of the four-bin system and of look-alike items | | |
| Low motivation to keep recycling | | |

### C2. Project limitations → Report 6.2

- **(4 Dec 2026, the beta)** The v0.8 build lagged on mid-range Android phones and on a Poco F6, though it runs at
  Android's default 30 fps; it was smooth on a Samsung S25. The cause is not measured yet (the developer's report,
  §B4 F1; the fix is planned in `NextUpdate.md` 0.000000). Update or remove this when the fix is built.
- **(3 Dec 2026, Iteration 68)** The crisp bin labels need the Recreo toon shaders: with a third-party toon style and a
  Pixel Size above 1 the labels would be in blocks again (all three ship at Pixel Size 1). The Edit Mode picture of the
  play-field bins doesn't use it.
- **(3 Dec 2026, D89)** Batch contamination is off in Level 1 and not in Challenge (the developer's choice, "for
  now"); the Results' report lists only wrong drops and items that ran out, not the items End Game counts as missed;
  the contaminated glow is subtle (a murky olive beside the bins' own colours); the two contamination sounds are reused
  placeholders. Noticed while testing it, there before: the guide's hint box text runs out of its box for the milk
  bottle's longer hint.
- **(23 Nov 2026, found while building D72)** A dark, see-through layer over the menu screens barely darkens them
  since the renderer move (D71 B2); a red test layer did show. The Recycling Guide's pop-up uses a light cream wash
  instead. The cause has not been looked into; the other pop-ups have no dim.

Record these as they are discovered. Do not wait until the end.

- Hazardous and e-waste items (batteries, electronics, lamps, paint, pesticide) are not covered, because
  none of the four bins is correct for them (D15).
- Malay and English only.
- No native Apple (iOS, iPadOS, macOS) app: Apple users play the web version in a browser (D16). The
  Android app is installed from an APK file, not from the Play Store.
- Landscape only; text is small on small phone screens.
- The visual effects (D58) draw the 3D pictures twice as big: about 100 MB of video memory in Challenge. Not yet
  measured on a phone or in a browser; Picture Scale or anti-aliasing can be lowered in the Sandbox if needed.
- The Recycling Guide and How to Play show the Blender renders and bin stills, which don't have the in-game toon look.
- The menu look (D59) draws the menus through post-processing and the main menu through four bin cameras; not yet
  measured on a phone or in a browser (each effect can be switched off in the Sandbox if needed).
- Edit Mode shows the 3D bins with their own materials; the picked toon style appears only in Play (D60). The DELTation
  toon style has no outline, because its outline needs a URP renderer feature that wasn't added.
- Three toon styles are third-party (Unity Toon Shader is a preview package; DELTation is unmaintained and verified
  upstream only on Unity 2021.3); a Unity upgrade could break them. The two Recreo styles have no such risk.
- The dioramas (D66) are drawn only a few times a second, so their motion is gentle on purpose; their graphics cost on a
  phone and in a browser is not measured yet. Only the main menu's diorama exists so far.
- The pixel look (D61) is applied when the 3D picture is shown, so it doesn't make the 3D cameras cheaper; it shows
  only in Play (Edit Mode shows the models' own materials).
- The Freeze shine and the sparkles use two free packages (UIEffect, UI Particle); a Unity upgrade may need newer
  versions of them.
- Full bins (D64) are emptied by holding the bin with a pointer, so a keyboard-only player can't empty one. The dirty
  and full bins are a colour tint until the developer's models exist. The capacities (Level 2 4, Level 3 6, Challenge 8;
  D65) were set from the levels' items per bin, so changing a level's items changes how often its bins fill; they are
  still to be confirmed by playtesting.
- The evaluation measures motivation only (D17), so it shows nothing about learning gains or a change in
  real recycling behaviour.
- No level select; every session starts at Level 1.
- Items disappear on a timer (D27), which may be hard for players who drag slowly or have limited hand
  movement; there is no slower setting.
- A fixed set of 36 items; the order is shuffled, but the items are the same on every play.
- Progress (achievements, Recycling Guide cards, Challenge best score) is saved per device and browser; there
  are no accounts, so it doesn't follow the player to another device.
- The live 3D items and bins (D48) need one small camera each (up to 9 at once in Challenge). Light in the Editor
  (about 5 ms a frame), but not yet measured in a browser or on a phone; if they are slow there, the texture sizes can
  be lowered or the bins shown as their still pictures.
- Flat items (envelope, newspaper, egg tray) look thin when the spin shows them edge-on.
- The bins' still pictures (menu, How to Play) were rendered once; if a bin model changes they must be rendered again.
- A golden item late in a Challenge run lasts only 2.4 s (60 % of 4 s), which may be hard for slow players.
- The skill check's last rounds are hard on purpose (a 30° zone in a 0.8 s turn is open for about 0.07 s); players
  with slower reactions earn a smaller multiplier. Space needs a keyboard; on a phone the tap is the way. The check
  pauses the game, which also pauses Challenge's clock, so a 5-round check (about 7 s) costs no time.
- Below 20 frames a second the skill check's needle runs slower than set (a frame moves it at most 0.05 s, so a hitch
  can't skip a zone).
- The rescue window (1.1 s, D54) is short; a player who drags slowly may not notice it in time.
- The Freeze's F key needs a keyboard; on phones the button is the only way. Nothing in How to Play explains the
  snowflake and its meter, the skill check token, the silhouettes or the rescue tap yet.
- A mystery item reveals itself as soon as it is pointed at (D52), so with a mouse the "???" name is rarely seen; the
  curiosity comes from the silhouette alone.
- Ending a level early (D49) still lets achievements earned by the sorts made before it unlock (first sort, a
  5-streak, Sharp Eye); only the finish achievements are skipped.
- (Iterations 28–29) The kitchen's fan is part of a background that is not drawn every frame. Since Iteration 29 the
  kitchen is drawn 20 times a second on PC and 10 on Web and Android (Refresh Boost 2), which costs frame time there
  (not measured yet); above about 1.5 turns a second the fan still looks jumpy.
- (Iteration 30) The bin still pictures are lit by the scene's lights only: the studio reflection the game adds in
  Play is not in them, so a still is a little flatter than the bin in a level.
- (D67) The logo sticker is a flat picture drawn over the 3D bin: it does not take the toon or pixel look, does not
  tilt with the bin, and stays clean on a dirty bin. A long name ("Plastik & Logam") is written small on its band.
  The main menu's bins and the still pictures keep the small logo on the model.
- (Iteration 32) The Diorama Viewer shows a diorama without bloom, tilt-shift, fog or motion, which the game adds
  on its own camera and picture.
- (Iteration 28) The bins inside the main menu's diorama carry their logos as modelled shapes, so a logo PNG swapped
  later changes the game's bins but not those until that scene is exported again.
- (Iteration 28) With Ink Depth Push, the thin outline round a shallow inset panel is no longer drawn (the v3 bins have
  a modelled label frame for this reason).

- (Iteration 59, D81) The tutorial's rescue lesson slows the game to 0.35 while the item flies; pausing during that
  moment resumes at normal speed. A lesson that is not met within its tries is passed, so a player can finish the
  tutorial without having done every step. The door button's place is worked out from the room's camera; with the
  dioramas switched off in the Sandbox the room isn't drawn and the button stays where it was saved. (The placeholder
  hand was replaced by a Figma cursor in Iteration 60.)

- (Iteration 62, D82) The credits' links are text, not clickable (a phone tap could open a browser by mistake, and the
  beta needs only the credit itself). The full texts of the MIT and OFL licences are not shipped in the build; the
  credits name the licence only, which may not be enough for a public release (check before one). The names of the
  developer, the supervisor and the programme are placeholders until the developer gives them. Esc does not close the
  credits (no menu pop-up closes on Esc).
- (Iteration 63, D83) The logo is shown at 80 % of the Figma size so its right tape clears the "i" button on a 16:9
  screen; a narrower window (4:3) may bring the tape close to the icon row again (not looked at). The tapes are plain
  cream rectangles (no torn ends). The book icon was redrawn by a PowerShell script (Pillow is not installed); the
  Python script that makes the kit's icons was changed to match but not run.
- (Iteration 64, D84) The ripple marks where the player will walk to, not the exact point tapped (a tap on a wall shows
  it on the nearest walkable ground). The tap sound plays on every walk-starting tap, also with Reduce animations;
  there is no separate setting for it (the sound-effects slider covers it). The ripple is not taught in the tutorial
  or How to Play yet (planned with the tutorial's walkable area, D86; since Iteration 69 the sky island's walking lesson shows it). Its real speed, the spot tap, the sound and a
  phone were not checked by Claude (the developer tests them).
- (Iteration 65, D85) The cursors are Windows only (Android has no mouse pointer; the Web build was dropped, D77).
  They are hardware cursors at a fixed 48 px: Windows does not scale them for a high-DPI screen or its large-cursor
  setting, so they may look small on a 4K screen (not looked at). The pile's tap area is the heap's convex hull, so a
  tap into a hollow of the heap or at the very edge of its outline, or on the "!" above it, still counts as the spot;
  behind the Kitchen spot (the town's edge) there is no walkable ground, so a tap there does nothing. Claude's checks
  queued the mouse input and read the chosen cursor from code; the cursors themselves were not seen on screen.
- (Iteration 69, D86) The sky island is about 400k triangles, drawn live like the town (about 440k): its frame time on Android is not measured. The Poly Haven source files take about 63 MB outside Assets. The tutorial's island is seen in Play only in its first build (English) and with the pond; the later polish (rocks, pots, crate, trees, lanterns) only in Blender renders and the Scene view; Go inside → the practice room at "3 / 16" and both Skips were not seen. The Malay lesson text is a draft. The handheld wobble is on by default; only Reduce animations or `DioramaConfig` → Handheld camera turn it off (there is no setting of its own in the game). The player figure is still a placeholder (26,560 triangles): one hair shell, a slight crease where the sleeve meets the torso, no rig (the walk swings its parts on their pivots); v3 was not seen walking in Play.
- (Iteration 70, the v0.8 builds) The Android build is signed with Unity's debug key (installable by hand, not for the Play Store) and was not tried on a phone; the Windows build was only started. Both builds report a shader error in the third-party NiloCat Toon Lit style (`LODFadeCrossFade` undeclared on gles3, Vulkan, D3D11): that style can only be picked in the Editor's Sandbox and the game uses Recreo Cel + Ink, so players don't see it, but it would draw wrongly if ever selected in a build. At start-up the builds log NavMesh agent warnings that the Editor doesn't; walking in a build was not tried.

### C3. Future work → Report 6.3

Ideas deferred during development, with the reason they were deferred.

- Batch contamination in Challenge (D89): left out "for now" by the developer (3 Dec 2026), so Challenge's fast run
  stays as it was for the beta.
- A hazardous / e-waste category and its disposal routes (D15).
- Native Apple builds, and publishing on the Google Play Store (D16).
- "Prepare before binning" (M5: rinse, empty, remove food): deferred because it needs new interactions
  and rules (D18).
- Online leaderboards: deferred because they need accounts, personal data and a server, and would make
  beta sessions differ (D18). A leaderboard kept only on the device, with a nickname, was built instead in v1.4
  (D41).
- Measuring knowledge gain or real recycling behaviour (e.g. pre/post test): left out to keep the
  evaluation to one objective (D17).
- Level select or saved progress: deferred to keep beta sessions identical (everyone starts at Level 1).
- Larger item pool with random selection per level: deferred until the core list is verified.
- An accessibility setting to slow items down or stop them disappearing (D27), for players who drag slowly.

**Proposed to the developer on 2026-10-18, awaiting approval (nothing built).** Effort: L = low, M = medium. The
developer was told 1, 2, 4 and 6 give the most for the least work. Anything built after the Chapter 3 overhaul is
recorded as a Chapter 4 change (§A6).

| # | Idea | ARCS | Effort |
|---|---|---|---|
| 1 | **Mistakes review** on the results screen: the items put in a wrong bin or missed, each with its picture and its correct bin | C, R | L–M |
| 2 | **Level intro card** before the countdown, e.g. "Tahap 2 · Dapur rumah · New bin: Kaca" with that bin's rule | C | L |
| 3 | **Contamination meter** on each bin that fills red with wrong drops, so M1 is visible during play. ✅ Built in v1.4 (D39, 2026-10-24); ❌ removed with the contamination rate in v1.5 (D47) | R | M |
| 4 | **Animated results:** the total counts up and the stars pop in one by one, each with a sound. ✅ Built in v1.4 (D37, 2026-10-25) | S | L |
| 5 | **Livelier drag:** the item tilts while carried; the bin lid opens on hover. The lid ✅ built in v1.5 with the developer's 3D bins (D48); the tilt not built | A | L |
| 6 | **Background music** from CC0 loops for the three empty music slots (also asked for by `GAME_UPDATE_2026-10-19.md`; candidates listed in A3, Iteration 11, 2026-10-22) | A | L |
| 7 | **Golden item** in Challenge: rare, glowing, double points and +3 s. ✅ Built in v1.4 (D40, 2026-10-24) | A | M |
| 8 | **Combo bonus** in Challenge only: from 5 in a row, +15 per sort until a mistake (level scoring unchanged). ✅ Built in v1.4 (D40, 2026-10-24) | S, A | L |
| 9 | **Restart** in the pause menu, to retry mid-level. ✅ Built in v1.4 at the developer's request (D42, 2026-10-22) | C | L |
| 10 | **Relaxed mode** in Settings: items last 50 % longer (same as the accessibility idea above) | C | L–M |

**Ideas from the 31 Oct brainstorm that weren't chosen** (the developer picked Perfect drop, Mystery item, Freeze and
Rescue, D51–D54; the Perfect drop then became the skill check quick-time event, D56):

| # | Idea | ARCS | Effort |
|---|---|---|---|
| 11 | **Bonus-clock skill check:** a ring that appears now and then on the HUD; tapping it in the zone adds time to the clock. Not chosen; the skill check token (D56) later took a similar shape, but pauses the game and gives a multiplier | A, S | M |
| 12 | **Bin shuffle:** in later levels or Challenge the bins swap places now and then, so the player must read the labels, not remember positions | A, C | M |
| 13 | **Introduce the v1.6 extras in How to Play** (the ring, the silhouette, the snowflake, the rescue tap), or with a one-time tip the first time each appears | C | L |

**Visual ideas left for after the final 2D art** (3 Nov 2026, with D58; they depend on the final backgrounds and UI):

| # | Idea | ARCS | Effort |
|---|---|---|---|
| 14 | **Screen-wide look:** soften the background (a pre-blurred picture, a vignette as a UI image) and/or colour-grade the whole screen (needs the canvases on *Screen Space – Camera*) | A | L (blur, vignette) – M (grading) |
| 15 | **Particle effects:** a sparkle or puff at the bin on a correct drop, frost for Freeze, confetti for 3 stars; following Reduce animations | A, S | M |
| 16 | **Re-render the item pictures and bin stills** (Recycling Guide, How to Play, menu) with the chosen look, and the bins again once they have their logos. On 23 Nov 2026 the developer asked whether the Recycling Guide's cards could have the levels' shading ("is it impossible to apply shader and cel shading for the item here same as in the level?"): possible either live (each card films its 3D model with the levels' `ModelStage`, toon or Pixel Cel, a slow spin, up to 12 small cameras while the guide is open; about 1–2 hours) or as pictures filmed once by an editor command (no run-time cost, no spin, re-run after a style change). **The item pictures were built the same day** (the developer: "scrap the live card model. Only picture of item with shading."; Recreo → Tools → Render item pictures (toon style)); the How to Play and menu bin stills were already filmed this way (Render bin still pictures) | A | ✅ items, 23 Nov 2026 |

---

**Deferred on 1 Dec 2026 (the developer: "we'll do most of this later after more important stuff"):**
- **Audio:** footsteps for the walking player in the town, livelier background music (the developer finds the current
  tracks "too bland"), and more sound effects (e.g. the door, the bins arriving, the tutorial's steps). Ask before
  choosing tracks; record licences in `ASSET_TRACKER.md`.
- **Script folders:** move the flat feature folders (HowToPlay, MainMenu, Settings, Common) into Model / View /
  Controller and give a few scripts clearer names (`Bins` → `BinSetup`, `References` → `InspectorReferences`, the
  dioramas' scripts into their own feature); **after the beta** (the developer's choice, 1 Dec 2026).

**Raised on 4 Dec 2026 (the developer: "I think gameplay audio need a bit of an update since most use plain 8-bit audio"):** a gameplay audio update, proposed as a list with effort in the reply of 4 Dec (natural, foley-style sounds in place of the 8-bit ones for picking up and dropping items, a right and a wrong sort, the bins' lids, items appearing and vanishing, the timer's last seconds, the skill check, Freeze, the results and the stars; footsteps in the town and on the island; livelier music). Waiting for the developer's choice; any download needs their OK and its licence in `ASSET_TRACKER.md`. It covers the audio items deferred on 1 Dec above.

## Appendix: Screenshot and figure checklist

| For report section | Figure | File | Captured |
|---|---|---|---|
| 4.2.2 | Unity Editor interface | | ⬜ |
| 4.2.2 | Visual Studio interface | | ⬜ |
| 4.2.2 | Blender interface (the item and bin models, D46) | | ⬜ |
| 4.2.2 | AI image tool interface (and the image editor, if used) | | ⬜ |
| 4.2.2 | Audacity interface | | ⬜ |
| 4.3 | Script excerpts (⭐ scripts in A4) | | ⬜ |
| 4.3.1 | GDLC overall process figure | | ⬜ |
| 4.3.2 | Final flowchart | | ⬜ |
| 4.3.3 | One labelled screenshot per screen (9: menu, how to play, gameplay, correct, incorrect + hint, results, pause, achievements, settings, Recycling Guide, Challenge mode) plus the toast | | ⬜ |
| 4.4 / 4.6 | The bin labels' text before and after the crisp-label fix (Iteration 68, defect 50): switch off, on, Stencil Spray (Level 1) | `Screenshot/bin_labels_crisp_before_after.png` | ✅ 3 Dec 2026 |
| 4.3.3 | Gameplay's four bins with readable labels (Level 3; a crop of the bottom of the screen, not a whole screen) | `Screenshot/bin_labels_crisp_level3.png` | ✅ 3 Dec 2026 |
| 4.3.3 | The tutorial's sky island, lesson 1 ("Walk around", "1 / 16", the pointer on the grass) | `Screenshot/sky_island_D86_lesson1_walk.png` | ✅ 3 Dec 2026 (the first build: retake after the polish) |
| 4.3.3 | The sky island, lesson 2 (the green path to the tower door) | `Screenshot/sky_island_D86_lesson2_door.png` | ✅ 3 Dec 2026 (the first build: retake) |
| 4.3.3 | The tower door's card ("Practice Tower", Go inside) | `Screenshot/sky_island_D86_door_card.png` | ✅ 3 Dec 2026 (the first build: retake, also in Malay) |
| 4.4 | The sky island saved in Edit Mode (editor-first) | `Screenshot/sky_island_D86_editmode_overview.png` | ✅ 3 Dec 2026 |
| 4.4 / 4.6 | The pond after the waterfall's removal and with its ring of rocks (defect 56) | `Screenshot/D86_SkyIsland_PondOnly_Play.png`, `D86_SkyIsland_PondOnly_SceneClose.png`, `D86_SkyIsland_PondOnly_SceneClose_After.png`, `D86_SkyIsland_PondRocks_After.png` | ✅ 3 Dec 2026 |
| 4.4 | The player figure v3 on the island, front three-quarter and back (defect 58) | `Screenshot/D86_Player_v3_Island_Scene.png`, `D86_Player_v3_Island_Back.png` | ✅ 4 Dec 2026 (Scene view) |
| 4.3.3 | The polished sky island in Play (pots, crate, rocks, the figure v3 walking) | | ⬜ |
| 4.4 | Asset design process (Blender modelling and rendering of the items and bins; AI prompts and outputs for the rest, clean-up, Audacity) | | ⬜ |
| 4.6 | The game running on each platform (Windows, Web in a browser, Android phone) | | ⬜ |
| 4.5 | ARCS screenshots: one per subcategory or feature group (A9), e.g. the spinning items and lids (A1), a mystery item (A2), the skill check token and overlay (A1, A2), the Freeze button and its meter and icy outlines (C3), a rescue note (C2), the results badges (S2) | | ⬜ |
