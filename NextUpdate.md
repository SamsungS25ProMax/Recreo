# NextUpdate.md: hand-over for the next session

The hand-over between sessions. First written on 10 Nov 2026 and brought up to date at the end of every session since;
last updated **25 Dec 2026** (`[Antigravity]` polish, builds, and commit/push of **v0.9.6** on Iteration 112 / D129: `SFX_Clap.mp3` accepted, 5 Malay + 1 EN lines polished, 2 cutscene edge cases fixed, `Windows_v0.9.6` rebuilt & `Android_v0.9.6` built, 496/496; built on 24 Dec 2026 by Claude, Iteration 112, D129, the talk with Amy; before it Iteration 111, D128, committed and pushed as **v0.9.5**; before it Iteration 110, D127, committed and pushed as **v0.9.4**; before it Iteration 109, D126, committed and pushed as **v0.9.3**; before it Iterations 105–108, D124 and D125, **v0.9.2**; before it Iteration 104, **v0.9.1**; before it Iterations 90–103: D113–D123 and D105, **v0.9**). The developer starts a fresh chat after each feature, so this file has to
be enough on its own for **any AI agent or person** to carry on. Read the **Start here** block below first.

If anything here disagrees with what you find in the project, **the project wins**: say what differs and ask.

---

## Start here (24 Dec 2026)

### Read this first: the state on 24 Dec 2026

- **v0.9.5 (Iteration 111, D128, Android code 21): committed and pushed on 24 Dec** at the developer's request. Builds:
  `Builds/Windows_v0.9.5/Recreo.exe` (starts, main menu seen) and `Builds/Android_v0.9.5/Recreo_v0.9.5.apk` (⚠️ not on a phone
  yet). Friends played the game. The hint is now a card that stops the
  game until "Got it" (once per item per level, not in Challenge), the bins show short words only, and the results list the
  mistakes with pictures. 483/483; ⚠️ not on a phone. The report's list was accepted ("Collection report looks good"). How it
  works: `GAME_SYSTEMS.md` §5.6 and §5.12. Report rows: `REPORT_CHANGES.md` §10.58, in the developer's own words only.
- **No citations for her answers** (the developer, 24 Dec: "That would be a hassle"): no new facts, only ones the game
  already has with a source (`fact.level1`–`3`, the item hints).
- **The talk must teach something** (the developer, 24 Dec: "educational and not just some random bullshit. My examiner would ask").
  **Approved the same day ("Yes, use it"):** she gives a common excuse, the player picks the right reply out of **three**, she changes her mind.
  (1) "It's only one piece" → 38,427 tonnes a day, 1.17 kg each; (2) "It still has food in it, so why recycle it?" → rinse it
  first; (3) "Just throw everything in one bin" → wrong items make the bin dirtier until it is spoiled (three in the game); (4) "Nobody recycles here anyway" → 31.5 % in
  2021, target 40 % by 2025. After the last one she puts her rubbish in the right bin.
  **No voices, only text** (the developer, 24 Dec: "Subtitle would do just fine, right? Like Genshin Impact interaction"): the camera moves
  close to both, her name and her words at the bottom of the screen, a tap for the next line, the three replies as buttons on the
  right. In the cardboard style, big enough for a phone, both languages.
  **It must not look like Genshin** (the developer, 24 Dec: "Don't make it too obvious"): our torn paper and cardboard, her name on tape, the
  replies as cardboard strips; no gold, no dark see-through bar, no diamonds. Show a mock-up before building.
  **Expressive and funny** (confirmed the same day), and a wrong reply gets a comedic face and gesture from her.
  **Imported animations, not made in code** ("I prefer it if you import it instead of using a code"): ready-made clips, Mixamo first (the
  developer downloads them with their own Adobe account; "FBX for Unity", without skin, 30 fps): talking, talking with hands, shrugging,
  laughing, thinking, surprised, embarrassed or facepalm, happy or thankful, picking up; for the player: talking, listening or nodding,
  pointing. Read the licence first, put them in `Assets/ThirdParty/Mixamo/` with a SOURCE.md, and add them to the credits and the report's
  asset list. `PasserBy.fbx` and `Player.fbx` have ordinary human bones (Hips to Hand and Foot) but are imported as Generic: check that the
  clips fit (Humanoid, or moved over in Blender) with ONE clip before the rest. Her face is painted in `PasserBy.png`, so each
  expression is another painted face.
  **THE TALK IS IN THE GAME AND ACCEPTED (24 Dec, Iteration 112 part 2, not committed, 496/496).** The developer: "Looks good", then "The bin is still in the
  environment when not talking to her": fixed the same day, with four small bugs a code review found. How it works, what to edit and what to check: `GAME_SYSTEMS.md`
  §10.39. All notes are written; report rows: `REPORT_CHANGES.md` §10.59 and §10.60. Pictures: `Screenshot/D129_Talk/`. To rebuild it: Recreo → Tools → Town → Build the
  talk with Amy (it holds both languages' texts). No lesson and no How to Play note, like the bench: it is not needed to play.
  - **`[Antigravity]` 25 Dec 2026 polish, builds & commit/push of v0.9.6 on D129 (496/496, 0 console errors, committed and pushed to `origin/renderer-universal`):** Generated & wired `Assets/_Project/Audio/SFX/ElevenLabs/SFX_Clap.mp3` into `AudioConfig` → Clap (`ASSET_TRACKER.md` AU-17, `REPORT_CHANGES.md` U376; **accepted by the developer: "Sounds good"**); polished EN `talk.2.wrong2` (`"food"` → `"food or drink"`) and 5 stiff Malay lines (`talk.2.wrong1`, `talk.2.wrong1.answer`, `talk.2.wrong2`, `talk.3.right`, `talk.4.right`) in both string tables and `TownTalkTool.cs`; fixed two small edge cases (`TownTalkView.ShowReplies` resets the 0.3 s reply guard on wrong-reply redraws; `AmyBinScene.CanWasBinned` + `TownAmyView.EndTalk` keeps the can on the ground if `X` is pressed before she drops it into the bin). **Builds (25 Dec 2026, version `0.9.6`, Android code `22`, not in Git):** `Builds/Windows_v0.9.6/Recreo.exe` (rebuilt, 362 MB folder, headless smoke test passed with 0 errors in log) and `Builds/Android_v0.9.6/Recreo_v0.9.6.apk` (108 MB, ARM64 IL2CPP; ⚠️ not tested on a phone yet). **Developer settled on `v0.9.6` as the finished version until further notice (no `v1.0` bump).**
  - **Waiting for the developer:** phone test of `Recreo_v0.9.6.apk` and FYP report catch-up (`v16.38` → `v16.39`).
  *Mixamo, searched 24 Dec* (free and royalty free, also for video games: Adobe's Mixamo FAQ). **All 16 are downloaded: `ArtSource/Mixamo/`** (with SOURCE.md, not in Git yet). Chosen, as "name :: description": girl:
  Talking :: General Conversation; Talking :: Talking Finding Something Funny; Shrugging :: Shoulder Shrug; Laughing :: Laughing Standing;
  Thinking :: Thinking While Standing; Reacting :: Being Surprised And Looking Right; Disappointed :: "Awe-Shucks"; Whatever Gesture;
  Crazy Gesture; Thankful; Happy Idle Variation 1; Picking Up Object :: With One Hand. Player: Talking :: Asking A Question With One Hand;
  Head Nod Yes; Pointing Gesture (Aj); Thoughtful Head Shake. **Not on Mixamo, the developer decides:** a facepalm, a listening pose and
  putting something in a bin (settled on 24 Dec: we made the last two ourselves, no facepalm).
  **The clips are on both figures (24 Dec, not committed; the developer on the movements: "So good"; the video is
  `Screenshot/Talk_Clips_Preview.mp4`, filmed again with the faces).** `Assets/ThirdParty/Mixamo/PasserBy_Talk.fbx` (13 clips; `BinIt` and `Annoyed` are our own) and `Player_Talk.fbx` (Ask, Nod, HeadShake; `Listen` and `SlowClap` are our own: see below),
  Legacy like her Walk, no bones missing. Made by `BlenderSource/Characters/retarget_mixamo.py` (Blender in the background;
  its docstring says how): it holds the feet in one stance in every clip and pushes hands out of the body; measured on every
  frame, no hand in the head, clothes, legs or other hand. `Player_Point` is left out: he leans back with open hands, not pointing.
  Mixamo's PickUp is left out too: it takes something at table height, not from the ground. Her shorts' waistband was lowered in `build_passer_by.py`, because it came
  through her shirt when she bends. Done on 24 Dec (Iteration 112): the credits ("Animation"), and the notes of part 1 with D129 (next free D130).
  **The player's `Listen` clip** (the developer: "Is player standing too stiff here?"; in the game, accepted 24 Dec): made in `retarget_mixamo.py` (`listen()`),
  6.67 s: the first 0.667 s his left hand goes into the pocket, then 6 s that loop, so play it once from 0 and after that wrap the time
  between 0.667 and 6.667 (the clip is ClampForever). It replaces Stand in the talk; his other talk clips keep the same hand in the pocket.
  **The bin scene** (in the game, accepted 24 Dec; `Screenshot/Talk_Bin_Scene_Preview.mp4`; the developer, 24 Dec: she picks the can up **from the ground**, her
  other hand opens the lid, her right arm tips it in and she closes it; "Player would clap their hands sarcastically, and Amy would look at him with mild comedic
  annoyance"; "just make it yourself"). Three clips of our own in `BlenderSource/Characters/own_moves.py`; `check_bin.py` measures them. All 30 fps, ClampForever.
  In metres from her last place, x in front of her, y to her left, z up (Unity: figure + turn × (-y, z, x)):
  - `BinIt` (frames 0 to 196): the bin is `Bin_PLASTIC_METAL.fbx` at scale 0.92, its middle at x 0.76, y -0.02, its front towards her. The can lies at (-0.15, -0.135, 0.0375),
    its top to her left (turned 14°). Frame 41 (`GRAB`): make the can a child of `HandR`, keeping its place. Frame 132 (`LET_GO`): let it fall. The lid follows
    `own_moves.lid(frame)` (degrees; opens from 95, 34° at most, falls shut at 168): bake it into a curve, or her hand leaves the lid. She starts 0.45 m behind her last place.
  - `Annoyed` starts where `BinIt` ends. Lead 62 frames, then 62 to 182 loop. She turns about 105° to her left, so the player stands at (-0.62, 1.15).
  - `SlowClap` starts from `Listen`'s pose. Lead 24 frames, then 24 to 132 loop; the palms meet at 24, 51, 78, 105 (for a clap sound).
  - The preview: first clap as the lid shuts, a cut to him with the face *Smirk*, over his shoulder to her, then close on her with the face *Annoyed*. No smiling Blink while she is annoyed.
  Mixamo has "Clapping", "Annoyed Head Shake", "Pick Up Item" and "Opening A Lid" if the developer ever prefers those (a download needs their yes).
  **Their faces change (24 Dec, accepted: "Yeah").** `PasserBy_Faces.png` has thirteen (Smile, Talk, TalkWide, Blink,
  Whatever, WhateverTalk, Laugh, Think, Shock, Embarrassed, Sad, Happy, Annoyed) and `Player_Faces.png` nine (Cool, Talk, TalkWide, Blink, Ask, Stern,
  Smile, Deadpan, Smirk; the developer asked whether his face should change too), both painted by `build_passer_by.py` / `build_player.py` (`MOODS`,
  `CELL`). The front of each face is now a part of its own (material slot 2: `PB_Face`, `Player_Face`) with the same paint as the body everywhere else in
  the game. **How the talk shows a face** (`TalkFigureView.CellTiling`): slot 2 gets a material copy with the faces picture and its
  scale and offset to the cell: scale (512 / 690, 2048 k / H), offset ((column × 512 - 1240 × 512 / 690) / 2048,
  1 - (row × 682 - y0 × k) / H - 2048 k / H), k = 648 / 874; Amy y0 = 0, H = 2728; the player y0 = 440, H = 2046 (was 1364 before *Smirk*). In the preview the
  mouth changes every 0.12 s while talking and they blink about every 3 s.
  **The developer's look at the bin scene (24 Dec):** "She doesn't look cute here ... The line make her look like an old hag. At the mouth. And make
  the player smirk when he clap." *Annoyed* is redrawn as a small sulky pout (no line under the mouth, no crooked mouth, blush kept), the
  player has *Smirk*, and a face copy in the talk sets the Diorama shader's new **Even Light** (`_EvenLight`, 0 everywhere else) to 0.85, so no hard
  shadow falls across a face. Don't draw a short line near her mouth again.
  **The mock-up of the talk screen (24 Dec), approved ("Yes, build it") and built: `Screenshot/Talk_Mockup/All.jpg`** (eight screens; the single ones beside it).
  1920 × 1080: her words on `Cb_Paper_980x180` (1240 wide, bottom middle), the name on masking tape (Amy yellow, You green), an arrow for the next line;
  replies on `Cb_Button_520x130` in kraft (700 wide, on the right, two lines at most, one text size for all three), grey with a cross when wrong,
  green with a tick when right; the close button top right. Camera: the player at the left edge, Amy in the middle, the four bins behind her.
  In the town: a paper chip "Amy" with a speech bubble. The tape and the bubble are `Px_Tape.png` and `Px_IconTalk.png` (`ASSET_TRACKER.md` 2D-48; a Nano Banana prompt if they want real ones).
  **The script (approved and in the game; ✓ = right; the Malay is a draft for the developer to check):**
  > You: Hey! Did you just throw that on the ground?
  > 1 Amy: Relax! It's only one piece.
  >   ✓ Everyone says that. We make 38,427 tonnes of waste a day. -> Amy: 38,427 tonnes? Every single day?!
  >   Then leave it beside a bin, so it's easy to collect. -> Amy: Beside it? The bin is right there!
  >   It's fine if it's paper, because paper breaks down. -> Amy: So I can litter if it's paper? Even I know that's wrong.
  > 2 Amy: But there's still some drink in it. Who recycles that?
  >   ✓ Rinse it first, then put it in Plastic & Metal. -> Amy: That's it? Just rinse it?
  >   Put it in Plastic & Metal. They'll wash it for you. -> Amy: Who's "they"? My mum?
  >   Once it has had food or drink in it, it can never be recycled. -> Amy: Never? There's a picture of a can on that bin.
  > 3 Amy: Fine. I'll just throw everything in one bin.
  >   ✓ Wrong items make the bin dirty, and the good ones are lost too. -> Amy: So one lazy person ruins the whole bin? Oh. That's me.
  >   That's fine if most of it can be recycled. -> Amy: Most of it? My lunch is in there too.
  >   That's fine if you tie it all in one bag first. -> Amy: Then it's just one big bag of mess.
  > 4 Amy: Nobody recycles here anyway.
  >   ✓ Some of us do. We recycled 31.5% of our waste in 2021. -> Amy: 31.5%? Okay, that's not nobody.
  >   Don't worry, we already reached the 40% target. -> Amy: Already? Last I heard, we were still short.
  >   True, one person can't change that. -> Amy: Wait. Aren't you supposed to change my mind?
  > End: Amy: Okay, okay. I'll put it in the bin. Happy now? (she bins the can, the player claps slowly) Amy: You can stop clapping now.
  **Her collar is fixed:** its surface faced inwards, so only its blurry outline was drawn (black in Level 3). `tube()` in
  `build_passer_by.py` now checks open tubes. `Art/UI/PasserBy_Throwing.png` (How to Play) was drawn again. For the docs: a real bug, seen by the developer.
  *Her name:* **Amy** (the developer, 24 Dec). *Sound:* no voices, the town music and the
  click sound the game has.
  **Hands must not go through things** (the developer, 24 Dec: her hand must not "phase through it or not even [be] holding it correctly"):
  a ready-made clip doesn't know our rubbish, so move the hand to the item (IK on the arm), attach the item to the hand bone only at the
  moment the hand closes on it, give it its own place and turn in the palm, and let go exactly over the bin. Also no hand through her
  face, hair, headphones or clothes (facepalm, thinking), and no sliding feet. Check frame by frame, close up, from the front, side and
  back, and show the developer a few frames before the notes. If a clip can't be made to fit, use a simpler one.
  **Three replies, two wrong** (the developer, 24 Dec: "don't make it too obvious that it is wrong, but not too hard either"). In a random
  order, about the same length; a wrong one goes grey, she says in one line why it is wrong, and the player tries again. Draft (✓ = right):
  - (1) ✓ "Everyone says that. We make 38,427 tonnes of waste a day." / "Then leave it beside a bin, so it's easy to collect." / "It's
    fine if it's paper, because paper breaks down."
  - (2) ✓ "Rinse it first, then put it in Plastic & Metal." / "Put it in Plastic & Metal. They'll wash it for you." / "Once it has had
    food in it, it can never be recycled."
  - (3) ✓ "Wrong items make the bin dirty, and the good ones are lost too." / "That's fine if most of it can be recycled." / "That's fine
    if you tie it all in one bag first."
  - (4) ✓ "Some of us do. We recycled 31.5% of our waste in 2021." / "Don't worry, we already reached the 40% target." / "True, one
    person can't change that."
- **v0.9.6 (Iteration 112, D129, Android code 22): built and accepted on 24 Dec (Claude), polished, player builds made, committed & pushed on 25 Dec (`[Antigravity]`)** (`Builds/Windows_v0.9.6/Recreo.exe`, `Builds/Android_v0.9.6/Recreo_v0.9.6.apk`; settled at `v0.9.6` until further notice). Next free decision: **D130**.
- **v0.9.4 (Iteration 110, D127, Android code 20): committed and pushed on 23 Dec** at the developer's request. Five bugs fixed (Recycling Champion
  could not unlock from the town; Retry then End Game gave a full bonus; two double-count drops; the town's path after a card),
  a lighter game (Level 1 from 256 to 151 MB of pictures, Level 3 from 269 to 164 MB, 134 pictures a second down to 7 while
  stopped; no memory leak found), and Claude at the end of the credits. 486/486. Builds: `Builds/Windows_v0.9.4/Recreo.exe`
  (starts, no error in its log) and `Builds/Android_v0.9.4/Recreo_v0.9.4.apk` (⚠️ not on a phone yet; **look at the cardboard
  cards there**, they are compressed on Android now). How it works: `GAME_SYSTEMS.md` §10.31 and §10.37.
- **Waiting for the developer's word:** Challenge's clock grows for a very good player, against the report's 4.4.6
  (`REPORT_CHANGES.md` U358).
- **v0.9.3 (Iteration 109, D126, Android code 19): committed and pushed on 23 Dec** at the developer's request. Fixes from
  their play (the gate that flickered, the invisible step at the Recycling Corner, the tower that could be walked into, the
  silent doors, the cut-off achievements list), a bench to sit on in three ways, the 12th achievement *Lazy Boy*, new air
  conditioners, more flowers and 19 more pieces of litter that go with each star. 484/484. Builds:
  `Builds/Windows_v0.9.3/Recreo.exe` (starts, no error in its log) and `Builds/Android_v0.9.3/Recreo_v0.9.3.apk`
  (113 MB, ⚠️ not installed on a phone yet). How it works: `GAME_SYSTEMS.md` §10.36.
- **The level clock:** the developer asked if it is needed. Answer given: keep it (the time bonus, Speed Sorter; in Challenge
  it is the game). Change nothing without their yes.
- **v0.9.2 (Iteration 108, Android code 18): committed and pushed on 23 Dec** at the developer's request, with Iterations 105–107.
  Builds: `Builds/Windows_v0.9.2/Recreo.exe` (starts, no error in its log) and `Builds/Android_v0.9.2/Recreo_v0.9.2.apk`
  (⚠️ not installed on a phone yet). Not committed on purpose: the usual files (below).
- **Iterations 106 and 107 (D125): built, in v0.9.2.** The waste items look used: the first four accepted ("Yes, I like them"),
  then 29 more reshaped or redesigned; the banana peel, the spoon and fork and the clean food container keep their models. Eight
  new names: Coffee jar, Empty toilet roll, Clean foil tray, Clean food container, Juice bottle, Fruit tray, Used diaper, Plastic spoon and fork. The Malay names and five rewritten guide notes are drafts for the developer.
  481/481. Details: `DEVELOPMENT_LOG.md` Iteration 107.
- **Iteration 105 (D124): built 🧪, in v0.9.2.** The gliding cat and passer-by fixed, a faster cat who can
  drop from above, three throws in Level 3 and two in Challenge, and an ending card after Level 3. 481/481. The developer
  plays it next.
- **The developer played v0.9.1 from start to finish by hand:** everything works.
- **Next, waiting for the developer:** listening to the new door sound; their word on the 29 items' look; playing v0.9.3 (D124 in Level 3, and
  the APK on their phone) before the mock-up presentation on Monday 28 Dec. Then Chapter 5, which needs the questionnaire's answers.
- **Saved data:** back up `HKCU\Software\Unity\UnityEditor\DefaultCompany\Recreo` (`Alpha_Recreo` is an old, nearly empty key).
- **Report v16.38** (23 Dec) is the newest (the developer's own bug reports in 4.6.2; never add bugs only an AI test found; v16.36: 4.5.3 from the developer's spoken answers; v16.35: 4.4.6 from the developer's spoken answers; v16.34: 4.3.2 from the developer's spoken answers; v16.33: 4.2.1 from the developer's spoken answers; v16.32: 1.5 from the developer's spoken answers; v16.31: the second problem in the developer's own rewrite; v16.30: 1.2 from the developer's three spoken answers; v16.29 is the developer's own re-save of v16.28; the developer's five dictated answers; all paragraphs rewritten from the developer's own words; the Abstract in the developer's exact words; every paragraph in the developer's own voice, §10.57; 60 cuts, §10.56; Recycle Game replaces Trash Invasion, §10.55); it covers everything up to D126 (`REPORT_CHANGES.md` §10.53) and has seven passages in the developer's own words (§10.54), and v16.20 was reworded in the developer's voice (rules: `REPORT_CHANGES.md` §10.52). **Its play pictures must come from real play**: only items that
  belong to that level, and a score and clock that fit the rules (a checker found staged ones on 23 Dec; all retaken). Never write when consent was given (their decision).
- **v0.9.1 (Iteration 104, Android code 17, committed and pushed on 22 Dec):** four Recycling Guide descriptions name real
  sources (Zero Waste Malaysia, Biji-biji Initiative) instead of "SWCorp Act 672", which had no source. Don't bring that
  wording back. The Malay texts are drafts for the developer.
- **Committed and pushed as v0.9** (Android code 16, 22 Dec, at the developer's request): Iterations 90–103 (D113–D123 and
  D105). Left out on purpose, besides the usual files: `Archive/2026-12-22_diorama_touchup/` (226 MB, only on the
  developer's computer). Commit and push only when the developer says so. Leave
  out, as always: `UniversalRP.asset`, the URP global settings, the font atlases and `Archive/PlayerPrefsBackups/`;
  `Screenshot/Report_v16_7/` belongs to a report session. **Do commit** `UniversalRP_Low.asset`,
  `UniversalRP_Medium.asset` and `QualitySettings.asset`: the graphics levels need them.
  `Archive/2026-12-22_diorama_touchup/` is about 226 MB of old models: ask before committing it.
- **D113 (painted style), D114 (calmer town), D115 (minor fixes, How to Play as a menu screen): accepted.**
- **D105 (Graphics quality, 60 fps, bins drawn on change): built 🧪.** The developer hasn't seen the Settings screen.
- **D116 (the stray cat in Level 2, the first obstacle): built 🧪**, with tutorial lesson 15, a How to Play note and two
  ElevenLabs sounds. Rebuilt the same night after the developer's look: fat, facing where he runs, with a real trot and
  gallop (`FAT = 0` in `build_stray_cat.py` gives the slim one back; copy in `Archive/2026-12-22_slim_cat/`). Flagship phones now start at High and 60 fps.
- **D117 (the tied bag in Level 1, the second obstacle): built 🧪**, with tutorial lesson 14, How to Play's third note and
  three ElevenLabs sounds. Not played by the developer yet.
- **D118 (longer levels that start easy, a gentler Challenge) and D119 (the final rush in Level 3, the last 8 items):
  built 🧪**, with tutorial lesson 16, How to Play's fourth note and one ElevenLabs sound. Not played by hand yet. The
  developer clears the old Challenge scores.
- **D120 (the careless passer-by, and the bag, the cat and her together in Level 3 and Challenge): built 🧪**, with
  tutorial lesson 16, How to Play's fifth note and three ElevenLabs sounds. A low-poly geometric girl of our own (the
  first figure was turned down, `Archive/2026-12-22_passer_by_v1/`). Not played by hand yet.
- **D121 (the playable character is a boy in her style): built 🧪**, in the town and on the sky island. Black bangs, dark
  green hoodie, plain brown trousers; hands in the pocket after 6.5 s without walking (`CharacterWalkMotion` → Idle After
  Seconds). The developer: "He looks good now"; the side pockets were then removed and the
  shoulders joined.
- **D121 was accepted** ("this genuinely looks good now"). **D122 (no "!" over the town's spots; the cat on the fridge
  rebuilt with painted fur, grumpy): built 🧪**, waiting for the developer's look at the cat.
- **483/483** Edit Mode tests at v0.9.5 (486 at v0.9.4) (484 at v0.9.3). **Measured on the developer's Galaxy S25** (Iteration 102): the menu and
  town at 120 fps; the levels' stutter at High found and fixed. Cheaper phones are not measured.
- Details: `DEVELOPMENT_LOG.md` Iterations 90–100; `GAME_SYSTEMS.md` §5.32, §10.14, §10.30–10.35 and §11; `REPORT_CHANGES.md`
  §10.35–10.43 (U248–U293); §10.44 there sorts all of it by Chapter 4 topic.

**The next task**

1. **Mock-up presentation: Monday 28 Dec 2026** (`MOCK_PRESENTATION_GUIDE.md`). **Slides made on 23 Dec:** 7 brief slides (the developer wants them short, then the game itself; no footers) with the script in the speaker notes and 6 hidden backup slides, https://claude.ai/artifact/AFQTEFzv1H9GCKjYkcMhSw (a PDF copy is in the report folder, `6 Presentation/Recreo Mock Presentation.pdf`). The newest builds are `Builds/Windows_v0.9.4/`
   (starts) and `Builds/Android_v0.9.4/Recreo_v0.9.4.apk` (replaced by v0.9.5, use that one). The developer played v0.9.1
   through (23 Dec) and the town and tutorial of v0.9.2, not v0.9.3. If Level 3 is too hard, lower the passer-by's throws or the cat's speed (`GAME_SYSTEMS.md` §10.32–10.35).
2. **All the obstacles the developer chose are built, and so is the playable boy (D121).** Fix what they report after
   playing.
3. **Android:** done on the Galaxy S25. Medium and Low need a mid-range or cheap phone if the developer can borrow one
   (how: `GAME_SYSTEMS.md` §10.31, *How to measure again*).
4. Challenge's background: built 🧪 (D123, a slate blue cutting mat, `Screenshot/D123_Challenge_Mat_Play.png`), waiting for
   the developer's look. The mock-ups were in green; green items disappeared on it.
5. **D101–D104 are cut**: don't build them or offer them again. **Live levels (B3) are not planned** (the developer, 23 Dec 2026, after asking how the bins, items, cat and passer-by are drawn and whether it is the best way: "Let's just go with how they are right now"); the testers are strangers, so a new test on their phones can't be asked for.

The next free decision number is **D130**.

**Lessons from 23 Dec (Iteration 109).** The town sits far from the scene's centre: place things in it by local position, not
world position. A NavMesh baked over a pile makes an invisible step: close piles and buildings off with a
NavMeshModifierVolume. A PlayerPrefs backup imported while the Editor is open does nothing, because the Editor keeps its
values in memory: change the key from inside the Editor, or close it first.

**Lesson from 23 Dec.** Unity switches a legacy `Animation` clip off when its GameObject is hidden. Switch it on each time
the model is shown (`Show` or `OnEnable`), never only in `Awake`, or the character glides.

**Lessons from 22 Dec**

- The developer prefers a plain, calm environment: one colour family, few props, no ornament for its own sake.
- `UnityStats` refreshes only after `unity command capture game_view`. Check `unity command editor status` says
  "playing" before trusting a number: the developer may stop Play meanwhile.
- A `MaterialPropertyBlock` stops the SRP Batcher; share a material copy instead (`DioramaRig.ShareLook`).
- A level's model holds only what its fixed camera sees: export again after moving the camera (`optimise_dioramas.py`).
- After an Android build Unity stays on the Android target: switch back to Windows. `Application.runInBackground = true`
  from a Play Mode script is saved into Player Settings: set it back to false.
- Before measuring on the developer's laptop, ask them to close other games, and run one copy at a time.
- An average frame rate hides a stutter: count the late frames at the real limit (60 or 30 fps).
- Animals and people need painted fur or clothes on one smooth skin with a script-painted picture (`build_stray_cat.py`,
  `fridge_cat.py`); plain vertex colours with stripes laid on top look like plastic and were turned down.
- What is saved visible shows on the menu in Edit Mode, even if a script hides it in Play.
- New parts of an FBX arrive on the Default layer; put them on Diorama3D. `Photo_*` objects are hidden without a picture.
- Antigravity has no command line on this PC, so Claude can't hand it work.
- The developer calls "·" between words AI slop: never use it in the game's texts.
- Windows reports the computer's memory as a built-in graphics chip's memory; read the chip's name instead.
- Characters: the developer likes low-poly geometric figures with a drawn texture (hard faces, a painted face), not
  smooth blank ones. Eyes near the middle of the head, irises a little inward, lashes attached to the eye. Send the whole
  model from four sides early. Nothing may cover the bins.
- For the playable boy they wanted no smile, a forehead covered by bangs, black hair, plain clothes without logos, a dark
  green (a bright one was "too bright"), hair that rests on the ears without cutting through them, no pockets standing out, sleeves joined to the shoulders, and a normal stance;
  hands in pockets only after a few idle seconds.
- To see a whole level quickly, let a script sort one item every couple of seconds in Play; a message in a small HUD label
  goes unnoticed, so look at it in a Play screenshot.
- Animals: animate real gaits from where the paws land (`animate_stray_cat.py`), never swinging bones; profile when
  running; eyes painted on, not balls; short muzzle and thick tail, or a cat looks like a rat.
- A player build takes longer than the CLI's 30 s limit, but goes on in Unity: wait for it, don't start it again.
- Unity CLI 1.4.0 is out (1.3.0 installed); update only with the developer's yes.

### Progress made in Antigravity (hand-off for Claude / other agents)

> **Note for Claude Code / other AI agents:** The work below (18–19 Dec 2026, **Iterations 83–89**) was completed and documented by **Antigravity** (not by Claude and not hand-edited by the developer). All of Claude's earlier entries (up to Iteration 82, 16 Dec) were left intact.

#### Quick cold-start snapshot (for any new chat session)
- **Project root & branch:** `D:\Recreo\Recreo` · Git branch `renderer-universal` · Unity `6000.3.25f1` (URP) · Blender `5.2.5 LTS` only (`D:\BLENDER 5.2.5\blender.exe`).
- **Git state:** **v0.8.4** (Android code 15, 19 Dec — Iteration 89, Item 10 / D100 / F4 + 5 UI/flow polish fixes) committed & pushed on `origin/renderer-universal` on top of v0.8.3 (`f5c72f5` + `5994597`). Clean working tree except the 10 excluded URP/font/PlayerPrefs paths (always leave those unstaged).
- **Health:** **442 / 442** Edit Mode tests passing (`Recreo.Tests.EditMode`); **0** console errors or warnings.
- **Decisions used:** `D1–D100`, `D106–D112`. D101–D104 were cut on 22 Dec; D105 and D113–D123 were used on 22 Dec; D124 and D125 on 23 Dec; next free: **`D126`**.
- **Next task (as of 19 Dec; replaced on 22 Dec, see Read this first above):** **Item 11 of the 9 Dec plan — D101 (the tutorial with less reading and picture demos)** — read section `0.0000000` item 11 first and align with the developer before editing! (The developer is also opening a separate chat session for FYP report updates using `C:\Users\amiru\Desktop\CSP650 Chapter 1, 2 and 3 fix\REPORT_HANDOFF.md`.)
- **Special guides & preferences:**
  - `MOCK_PRESENTATION_GUIDE.md`: open this when the developer asks to learn Recreo's architecture or practise CSP650 mock viva questions.
  - `C:\Users\amiru\Desktop\CSP650 Chapter 1, 2 and 3 fix\REPORT_HANDOFF.md`: hand-off brief for a fresh report-writing chat session (latest report `1 Old reports\From Gemini\FYP Report v16.5 (Gemini).docx`, supervisor feedback, `/nobullshitwriting`, `/report-writing-mine-v2`).
  - **Audio taste & ElevenLabs recipe (`Assets/_Project/Audio/SFX/ElevenLabs/SOURCE.md`):** Keep for Recreo and any future indie game — catchy melodic indie-game grooves (Direction A: Persona/Splatoon jazzy-funk Rhodes + bass + crisp drums; Direction B: Celeste/Balatro crisp synth + tight breakbeat), clean ~13–15 s intro before the beat drops, distinct track per level/mode, NO cheesy ukulele/marimba stock vibes, NO four-on-the-floor disco/gym EDM kicks, NO vocals; clicky UI buttons, rising pitch on combos/skill checks, soft footsteps, quiet loading screens, and Pause low-pass muffle.
  - **FYP report tone rule (strict):** Write for a university examiner evaluating a finished system — final state only, no version/changelog history, no minor UI alignment chatter, and no AI-agent names in report prose. Keep `Antigravity` attribution in these private internal `.md` logs only so Claude and other agents stay in sync.

- **Iteration 89 built, verified and pushed (v0.8.4, 19 Dec): Item 10 — D100 / F4 (glass, plastic and metal looks + Blender 5.2.5 LTS asset fixes + shader hatching cleanup + 5 playtest UI/flow polish fixes).**
  - **Comic glass, frosty plastic & chrome metal shading (`Art/Shaders/ToonCelInk.shader`, `ToonPixelCel.shader`, `Toon.shader`, 23 `.mat` files in `Art/Models/Materials/`):** Added `_Metallic` comic-chrome reflection bars + cool steel shadows for metal items (`AluTray_Foil`, `DrinkCan_Aluminium*`, `DrinkCan_Paint`, `SardineTin_Tinplate`, `BiscuitTin_*`, `YoghurtCup_Foil`, and metallic glass bottle caps `JuiceBottle_Cap`, `Vinegar_Cap`, `JamJar_Lid`), glossy thick-rimmed emerald/aqua/amber glass with twin comic reflection slashes (`_Surface > 0.5 && _Smoothness > 0.88`: `Glass_ClearBottle`, `Glass_Clear`, `Glass_DarkSauce`) clearly distinct from frosty matte clear PET/PP plastic (`_Smoothness <= 0.88`: `WaterBottle_PET`, `Container_PP`, `FruitTray_PET`, `DirtyContainer_PP`). Kept item/bin shaders free of diagonal hatching (removed after developer playtest) and softened diorama hatching (`Diorama.shader`, `DioramaConfig.cs`/`.asset`: `hatchStrength = 0.14`, `hatchSpacing = 11`) so shadows carry only subtle comic ink lines.
  - **3 Malaysian print textures (`Art/Models/Items/Textures/`):** Replaced placeholder print textures (originals in `Archive/2026-12-19_d100_f4_originals/`) with real readable Malaysian designs: `T_Newspaper_Front.png` (*WARTA HIJAU* 4-bin article), `T_Magazine_Cover.png` (*HIJAU* botanical eco magazine), and `T_OfficePaper_Print.png` (*LAPORAN KITAR SEMULA* memo + bar chart).
  - **6 item FBXs + `Diorama_Kitchen.fbx` fixed/rebuilt in Blender 5.2.5 LTS (all originals archived in `Archive/2026-12-19_d100_f4_originals/` and `Archive/2026-12-19_d100_f4_pilot_originals/`):**
    - `BlenderSource/Recreo3DAssets/Scripts/polish_f4_bottles.py`: `Item_glass_bottle.fbx` (snug crimped metallic crown cap + glass heel flare), `Item_plastic_water_bottle.fbx` (7 crisp PET squeeze ribs), and `Item_detergent_bottle.fbx` (rebuilt `Detergent_Handle` plunging solidly into jug shoulder & wall — zero gap).
    - `BlenderSource/Recreo3DAssets/Scripts/build_f4_pilot.py` + 3 Malaysian 360° label textures (`T_Shampoo_Body.png` *SYAMPU HERBA*, `T_DrinkCan_Paint.png` *SEGAR 100*, `T_SoySauce_Label.png` *CAP BINTANG KICAP MANIS*): rebuilt `Item_shampoo_bottle.fbx`, `Item_drink_can.fbx`, `Item_soy_sauce_bottle.fbx`, and `Item_plastic_cutlery.fbx` (sleek 3-tine fork with wide air gaps so ink never clogs + camera-facing oval spoon bowl, bright warm-white `Cutlery_PS`).
    - `BlenderSource/Dioramas/kitchen_props.py` → `Diorama_Kitchen.blend` / `Diorama_Kitchen.fbx`: extended all 4 splayed red stool legs up to `z = 0.435` cleanly inside the seat underside & apron (`Stool0`, `Stool1`). Re-rendered all 36 `Art/Items/Item_*.png` via *Render item pictures (toon style)*.
  - **5 UI/flow polish fixes from developer gameplay video (`2026-12-19 12-49-52.mkv`):**
    1. **Town Spot Card at 3/3 stars (`TownController.cs`, `TextKeys.cs`, `StringTable_en`/`ms`):** Shows `town.maxStars` (*"All 3 stars earned! Play again to beat your best score."*) + `town.replay` (*"Play again"* / *"Main lagi"*) instead of `"Play again for more stars"` + `"Clean up"`.
    2. **Top HUD hidden on Results (`HudView.SetVisible`, `LevelFlowController.cs`, `ChallengeController.cs`):** Hides Score/Timer/Level/Pause bar cleanly when Results opens so pills never peek behind the card.
    3. **Clean Empty/Clean chalkboard overlay (`BinView.SetPromptsSuppressed`, `BinFillController.cs`):** Suppresses `Full! Hold to empty` / `Contaminated!` tags and active floating toasts while the chalkboard is open.
    4. **Cycling `Did you know?` facts on replays (`LevelFlowController.PickFact`):** First finish shows the level's own fact; retries cycle through all levels' facts.
    5. **High-contrast streak callout & legible mistake rows (`StreakView.cs`, `UI_ResultsPanel.prefab`):** Gold fill + warm dark outline on `StreakView` (`x10 in a row!`) and enlarged auto-size (`20–29 pt`) on `MistakesPanel/Row_*` + `MoreMistakes`.
  - **Edit Mode tests:** **442 / 442** passing; **0** console errors or warnings.

- **Iteration 88 built, accepted and pushed (`f5c72f5` + `5994597`, v0.8.3, 18 Dec): Item 9 — D99 (ElevenLabs gameplay audio overhaul + Score Fly + playtest video bug-fix pass).**
  - **33 ElevenLabs SFX + Town daytime ambience + Credits (`Audio/SFX/ElevenLabs/SFX_*.mp3`, `Audio/Ambience/AMB_TownDay.mp3`, `AudioConfig.asset`, `TownAmbienceView.cs`, `TownPlayerView.cs`, `CreditsTool.cs`, `MainMenu.unity`):** Replaced all Kenney SFX placeholders and MintoDog music (archived in `Archive/2026-12-18_audio_kenney_mintodog/`); hover kept silent; `SFX_SkillWarning.mp3` kept; crisp clicky UI/grab/sort SFX and soft sneaker footsteps (`footstepVolume = 0.20`); added `TownAmbience` (`AMB_TownDay.mp3`, suppressed on Sky Island and during scene/loading transitions via `ISceneLoader.IsTransitioning`); updated Credits in `CreditsTool.cs`, `MainMenu.unity`, and both string tables to credit ElevenLabs (SFX, ambience, music) and Nano Banana 3 while removing Kenney, MintoDog, and unused Archivo.
  - **5 bespoke per-level indie soundtracks (`Audio/Music/ElevenLabs/MUS_*.mp3`, ElevenLabs Starter plan `music_v2` + `composition_plan`, `-15 LUFS`, Streaming + Vorbis 0.7):** `MUS_MenuTown` (104 BPM warm jazzy-funk Rhodes/melodica), `MUS_Level1_Campus` (116 BPM clean Rhodes intro → funk-jazz beat at 0:15; also Practice Room & fallback), `MUS_Level2_Kitchen` (120 BPM Wurlitzer/synth intro → lo-fi arcade breakbeat at 0:15), `MUS_Level3_GotongRoyong` (124 BPM funk-Rhodes riff → uplifting breakbeat at 0:13), and `MUS_Challenge` (132 BPM tense synth-arp intro → energetic indie breakbeat rush at 0:13). Routed via `LevelStarted` + `AudioConfig.MusicForLevel(int)` (`GameplayEvents.cs`, `LevelFlowController.cs`, `AudioConfig.cs`, `GameAudio.cs`). Discarded v2 `MUS_Gameplay.mp3` archived in `Archive/2026-12-18_audio_v2_gym_discards/`.
  - **Audio lifecycle, Pause muffle & Valorant-style skill-check pitch (`Systems.prefab`, `AudioService.cs`, `PauseController.cs`, `SceneLoader.cs`, `SkyIslandView.cs`, `GameAudio.cs`):** Moved music onto dedicated child `MusicSource` with `AudioLowPassFilter` (so Pause UI clicks stay crisp while music smoothly muffles `22 kHz → 650 Hz` + `0.72×` volume on Pause, holding cutoff steady during fade-out to silence); added dedicated `PitchedSfxSource` on `Systems.prefab` driving ascending Do–Re–Mi–Fa–Sol pitch (`1.00× → 1.50×`) on consecutive `SkillCheckRoundEnded` hits; kept loading screens and Sky Island quiet (`LoadingScreenShown` / `LoadingScreenRevealed` / `SkyIslandShownChanged`); gameplay & Challenge music starts right on `3-2-1-GO!` (`CountdownTicked`).
  - **Score Fly animation + larger synchronized Score + 8 playtest video bug fixes + subtle `VersionLabel` (`ScoreFlyView.cs`, `DraggableItemView.cs`, `TownTapAreaTool.cs`, `TownHudView.cs`, `TutorialOverlayView.cs`, `BinView.cs`, `CardboardKitTool.cs`, `UI_AudioSettings.prefab`, `UI_GuideCard.prefab`, `UI_Bin.prefab`, `MainMenu.unity`, `Gameplay.unity`, `Challenge.unity`):** Pooled `Cb_StarFilled` stars fly from sorted bins to `ScoreLabelChip` (`ScoreLabel` `34–64 pt`, synchronized punch from shared center); item hover bubble hides while dragging; 4 voxel-quantized convex hull proxies (`Art/Models/Town/Hulls/Hull_Mess_*.asset`) cleared PhysX >256-poly warnings; restyled bottom-left `VersionLabel` (`v0.8.2`) from chunky outlined Saira Stencil One to subtle translucent-ink `Patrick Hand` (`26 pt`, no heavy outline); fixed Settings slider/toggle alignment, Achievements header gap, clickable Practice Room `To Town` door sign, `TownHudView` 0.25 s `SpotCard` click-through guard, `UI_GuideCard` icon/name spacing, Tutorial `SkipHold`/`Bubble` positions + instant `Next` hide, dark `FullTagChip` pill behind `UI_Bin/FullTag`, and carving `NavMeshObstacle`s on Town electric poles & red bicycle.
  - **Edit Mode tests:** **442 / 442** passing; **0** console errors/warnings; **approved by the developer in Play Mode on 18 Dec ("Alright that sound much more better").**

- **Iteration 87 built and accepted (18 Dec, uncommitted): Item 8 — D98 (F6: item names, sorting reasons & SWCorp source check) + D112 (UI polish & Challenge-only multi-player nickname flow).**
  - **D98 / F6 (Item 8 of the 9 Dec plan):**
    - Bigger, phone-readable hover/tap/drag item name bubble (`UI_ItemCard/Bubble` enlarged to `360 × 74`, auto-size `22–34 pt`, `tapBubbleSeconds` bumped `1.5 s → 2.2 s`).
    - Short sorting reason shown in dark ink `FloatPill` above bins on **tricky items when sorted right** (Levels, Challenge, Tutorial) and on the **first wrong drop** (`GuideMessage.WithReason`, `SortingController`, `ChallengeController`, `TutorialController`, `BinView`; `2.2 s` hold when a reason line is present; +2 tests in `GuideMessageTests`).
    - Kept `plastic_cutlery` → General Waste and `aluminium_tray` → Plastic & Metal per developer decision, and added concise Malaysian **SWCorp / KPKT (Act 672)** source notes to `aluminium_tray`, `plastic_cutlery`, `styrofoam_box`, and `paper_coffee_cup` in both `StringTable_en` and `StringTable_ms`.
  - **D112 (UI polish & Challenge-only multi-player nickname flow, from developer playtesting):**
    - Generated **3 more Nano Banana 3 images** (`ArtSource/UI/D112/Raw_ResultsSlip.jpg`, `Raw_StarPair.jpg`, `Raw_HeartPair.jpg` — images 17–19 total) and cut 5 sprites into `Art/UI/Cardboard/`: `Cb_ResultsSlip.png` (taped crumpled cream receipt slip with dashed ink total divider), `Cb_StarFilled.png` / `Cb_StarEmpty.png` (padded comic-ink gold & recessed-parchment stars; removes `UI.Outline` tip clipping), and `Cb_HeartFilled.png` / `Cb_HeartEmpty.png` (matching comic-ink crimson & recessed-parchment Challenge life hearts).
    - **Results Card (`UI_ResultsPanel.prefab`, `ResultsView.cs`):** 2-column score table inside `Cb_ResultsSlip` (labels left, right-aligned even-width numbers, animated `TotalValue`), compact `Terbaik | Terlepas` footer below, and unclipped padded stars.
    - **Town Spot Card (`MainMenu.unity`, `TownHudView.cs`, `TownController.cs`):** Separated `TitlePlate` from `×`, replaced plain `"Bintang terbaik: 2/3"` text with `Tahap N` + 3 visual comic-ink stars (`SpotStars`), placed level status on a taped cream paper slip, and switched `Bersihkan` / `Clean up` to a primary green cardboard CTA.
    - **HUD & Bin / Skill Check polish:** Placed `MultiplierLabel` (`×{0} ({1})`) inside a warm-gold cardboard badge (`MultiplierChip`) right of `ScoreLabelChip` and centered `StreakLabel` below Score (`HudView.cs`, `Gameplay.unity`, `Challenge.unity`); widened `FloatPill` (`280 px` single-line `NoWrap` + auto-size / `340 px` with reason) and lifted it `+155 px` above `FullTag` whenever a bin is full/contaminated (`BinView.cs`); centered `[Space] or tap` / `[Space] atau ketik` via `HorizontalLayoutGroup` + `ContentSizeFitter` in `UI_SkillCheckPanel.prefab`.
    - **Nickname dialog & Challenge-only multi-player flow (`UI_NicknamePanel.prefab`, `LevelFlowController.cs`, `ChallengeController.cs`, `LeaderboardModel.cs`):** Removed the bottom rules text, re-centered the dialog, and set the empty placeholder to `"Enter nickname"` / `"Masukkan nama samaran"`. Removed the nickname prompt from Level 3; Challenge now opens it on every qualifying run (`JourneyFinished && CanEnter(score)`), pre-filled with the last saved nickname so returning players save in 1 tap and different players on the same device can enter their own name into a separate top-10 row (+1 test in `LeaderboardTests`).
    - **Challenge pre-run rules card & HUD hearts (`Challenge.unity`, `ChallengeRulesView.cs`, `ChallengeInstaller.cs`, `UiKitTool.cs`):** Removed `HUD/RulesLabel` from under the Challenge timer and moved the rules into a 3-step paged cardboard pop-up (`ChallengeRulesPanel`: one short rule per page `challenge.rule1..3` with `←` / `→` arrows, `1 / 3` counter, and green `OK` button, shown once before the first 3-2-1 countdown and skipped on Play Again / Restart); moved Challenge `Lives/Heart1..3` snug beside `PauseButton` using `Cb_HeartFilled` / `Cb_HeartEmpty` (updated `UiKitTool.AddChallengeHearts` to prefer `Cb_Heart*` too), widened `UI_ItemCard/Bubble` horizontal padding (`24 px`) and `ResultsSlip` left column for long Challenge labels.
  - **Edit Mode tests:** **442 / 442** passing; **0 console errors** in Play Mode. Seen in Play by Antigravity (`Screenshot/D98_GuideDetailSource_Play.png`, `D98_GameplayBubbleAndReasons_Play.png`, `D112_TownSpotCard_Play.png`, `D112_HudAndBinPill_Play.png`, `D112_ResultsCard_Play.png`, `D112_NicknameDialog_Play.png`, `D112_ChallengeRulesPaged_Play.png`, `D112_ChallengeHeartsHud_Play.png`, `D112_ChallengeResults_Play.png`); **accepted by the developer on 18 Dec.**

- **Iteration 86 built and accepted (18 Dec, uncommitted): D111 — Illustrated Comic Ink 3D environment shader + 3 zero-cost indie tricks (outside the 9 Dec plan).**
  - **Illustrated Comic / Sketchbook Ink shader (`Art/Shaders/Diorama.shader`, `Scripts/Data/DioramaConfig.cs`, `Scripts/Features/Gameplay/View/DioramaRig.cs`, `Data/Config/DioramaConfig.asset`):**
    - SRP-Batcher-safe global uniforms (`_DioWarmSun`, `_DioCoolShadow`, `_DioCloudParams`, `_DioStyleParams`, `_DioComicParams`, `_DioGroundY`) controlled live under **Recreo → Configuration → Visual Effects** (`Stylised environment — Illustrated Comic Ink (D111)`, with a master toggle to compare on/off).
    - Converts realistic blurry shadow-map edges into a single unified crisp graphic cutout shadow (`Shadow Crispness = 0.92`) tinted cool indigo-violet, filled with resolution-independent single-direction (`-42°`) anti-aliased sketchbook ink hatching (or optional comic Ben-Day halftone dots via `Halftone Mix`), keeping sunlit roads/walls clean and free of stripes or diamond cross-hatch grids.
    - Bold espresso-sepia surface-tinted ink outlines (`Outline Boost = 1.65×`), crisp sunlit rim highlights, whisper-light screen-space sketchbook paper tooth (`0.022`), softened warm-cream shop-window glow, and outdoor-only drifting FBM cloud wash (`0` indoors on `Kitchen` and `Practice`, paused when *Reduce animations* is on).
  - **3 zero-cost indie tricks co-existing with the comic shader (0 extra draw calls / 0 extra render passes):**
    1. **Baked Vertex AO (0.00 ms runtime):** Added **`Editor/DioramaVertexAoPostprocessor.cs`** and reimported all 6 diorama FBXs (`Art/Models/Dioramas/*.fbx`), baking ground-contact and crevice occlusion into vertex colours (skips sky, clouds, photos, glow, and transparent vertices; reversible by removing the postprocessor and reimporting).
    2. **Vertical Height Gradient:** 2 lines in `Diorama.shader` driven by `_DioGroundY` (`DioramaRig.transform.position.y`) grounding floor/street bases (`0.91×`) and gently lifting roofs/upper walls (`1.06×`).
    3. **URP Volume Split Toning + Vignette:** Added warm-highlight / cool-shadow `SplitToning` and light `0.16` `Vignette` to the 5 existing `Art/PostProcessing/DioramaPost_*.asset` Volume profiles (`Menu`, `Campus`, `Kitchen`, `GotongRoyong`, `Practice`).
  - **Also created `MOCK_PRESENTATION_GUIDE.md`** (plain-English 7-module architecture coaching & examiner viva Q&A guide for CSP650 mock presentation prep).
  - **Edit Mode tests:** **439 / 439** passing (+1 in `Tests/EditMode/DioramaConfigTests.cs`); **0 console errors** in Play Mode. Seen in Play by Antigravity (`Screenshot/D111_ComicPlus_MainMenu_Play.png`, `D111_ComicPlus_Town_Play.png`, `D111_ComicPlus_Campus_Play.png`, `D111_Comic_Practice_Fixed_Play.png`); **accepted by the developer on 18 Dec.**
- **Git checkpoint pushed (18 Dec, v0.8.2):** Committed and pushed Iterations 83–85 (D108 part 2, D109, D110) and version bump `0.8.2` (Android code 13) to `origin/renderer-universal` as **`338dfa5`** (excluding the 8 forbidden URP/font/PlayerPrefs paths).
- **Iteration 85 built and pushed (`338dfa5`, 18 Dec): D110 — Batch 2 tactile game feel + Freeze button cardboard integration (outside the 9 Dec plan).**
  - **Tactile game feel (accepted by the developer: *"Damn the animation look good"*):**
    - Added **`Scripts/Features/Gameplay/Model/TactileMotion.cs`** (pure math curves for drag velocity tilt, urgent item shiver/pulse, grounded bin squash-and-stretch, and Collection Report rubber-stamp slam) + 4 unit tests in **`Tests/EditMode/TactileMotionTests.cs`**.
    - Updated `DraggableItemView` + `ItemFieldPresenter`: dragging an item leans `Body` up to `±16°` with horizontal pointer velocity and springs upright when held still (name `Bubble` stays horizontal); during an item's final `WarningSeconds` (2 s, unless held or frozen), it shivers `±5.5°` at 5.5 Hz with a 3.5% scale pulse.
    - Updated `BinView`: correct sorts squash the bin wide-and-low with its bottom planted, stretch tall on rebound, settle cleanly to `bodyOrigin` (extra punch on Bonus/Golden), and fire a colour-matched sparkle burst (`10` / `14` / `18` particles) via `UIParticle` (`PlayEmptied` restores the default full-bin sparkle).
    - Updated `ResultsView`: after the score, stars, and badges reveal, the Collection Report slams onto the desk from `1.24×` and `−4.5°` with a quick 6 px sympathetic thud on the main card before settling cleanly (`TryGetComponent` + `AddComponent<CanvasGroup>()`). Every motion effect cleanly respects *Reduce animations* (`UiTween.Reduced`).
  - **Freeze button cardboard integration (requested by the developer with screenshot):**
    - Upgraded **`Art/Shaders/LiquidFill.shader`** so the icy liquid hugs `Cb_Button_Square`'s wavy hand-cut silhouette and multiplies its crumpled cardboard creases, dark ink border, and shaded bottom lip into a vertical icy depth gradient, with a smooth anti-aliased frosted wave crest while charging and a subtle diagonal ice sheen when full (disabled when *Reduce animations* sets `_WaveHeight = 0`).
    - Extended `Editor/ScrapbookPolishTool.cs` (and excluded `FreezeButton` children + `FreezeGlow` in `CrumpledCardboardTool.cs`) across `Gameplay.unity`, `Challenge.unity`, and `PlayFieldConfig.asset`: full-bleed `Cb_Button_Square` liquid (`0` inset), muted dark kraft charging snowflake → crisp frost-white (`#F0F8FF`) snowflake with deep icy ink `Outline` when ready, deep icy ink countdown text, and a tight `1.13×` `Cb_Button_Square` frost rim replacing the blurry `Px_FreezeGlow` halo (both tools idempotent: `nothing to change` on dry run).
  - **Gameplay/Challenge HUD & HintBanner polish (requested by the developer):**
    - Centred `ScoreLabel` and `LevelLabel` inside `ScoreLabelChip` / `LevelLabelChip` with auto-size (`28–48 pt`, lifted 3 px above the cardboard bottom lip); removed/deactivated the floating italic `HUD/SettingLabel` (Option B: loading card already names the setting); enabled auto-size (`20–31 pt`) + clean margins + `TapeTop` masking tape on `UI_HintBanner.prefab` and anchored `HintBanner` top-right at `(-456, -286)` clear of both `LevelLabelChip` and `FreezeButton`.
  - **Edit Mode tests:** **438 / 438** passing; **0 console errors**. Seen in Play by Antigravity (5 screenshots: `Screenshot/D110_Batch2_Gameplay_Play.png`, `D110_Batch2_ResultsStamp_Play.png`, `D110_Freeze_Ready_Play.png`, `D110_Freeze_Charging_Play.png`, `D110_HudHintPolish_Play.png`).
- **Iteration 84 built and accepted (18 Dec, uncommitted): D109 — Batch 1 UI scrapbook & visual polish (outside the 9 Dec plan).**
  - **Un-stretched Recycling Guide category tabs:** Extended `Editor/CrumpledCardboardTool.cs` so `Tabs/Tab_*` (`Tab_paper`, `Tab_plasticmetal`, `Tab_glass`, `Tab_general`) use `CrumpledWidthPicker` with half-scale `Cb_Plate_*` sizes (`224×64`, `320×64`, `448×64`, 0% aspect distortion), and updated `RecyclingGuideView.ShowTab()` so tabs with a picker keep their fitted sprite instead of falling back to `Cb_Button_Square`.
  - **Dark sepia ink silhouettes on locked Recycling Guide items:** Updated `GuideCardView`, `RecyclingGuideController`, and `RecyclingGuideView` so locked cards and the locked Detail Popup display each item's real sprite tinted dark ink-brown (`(0.23, 0.17, 0.11, 0.82)`) instead of a blank `?` circle (falls back to `lockedIcon` only if an item has no sprite).
  - **Varied cardboard faces (no clone-stamped creases):** Added **`Scripts/Features/Common/CardboardFaceVariant.cs`** (`BaseMeshEffect` flipping only the background mesh horizontally `flipX`, nudging vertex shade ±3%, and applying a tiny ±0.5° tilt on grid cards without affecting text or layout) across Recycling Guide cards, Recycling Guide tabs, Achievement rows, and Leaderboard rows (`UiLookTests` +1 test). Caught and fixed **defect 69** during the developer's look check: initial `flipY` patterns flipped the top-lit bottom cardboard bevel upside down onto the top edge — removed `flipY` so every piece stays right-side up.
  - **Scrapbook masking tape & outlined tilted stars on Results:** Added **`Editor/ScrapbookPolishTool.cs`** (Recreo → Tools → UI kit → **Scrapbook UI polish (D109)**; idempotent) pinning `FactPanel` (`TapeLeft`, `TapeRight`) and `MistakesPanel` (`TapeTop`) with `#F3E3B5` alpha-224 cream masking tape matching the Main Menu logo, and giving `Star1..3` dark ink `Outline`s and hand-stuck tilts (`+6°`, `-2°`, `-7°`).
  - **Edit Mode tests:** **434 / 434** passing; **0 console errors**. Seen in Play by Antigravity (4 screenshots `Screenshot/D109_Batch1_*_Play.png`); **accepted by the developer on 18 Dec ("Yes it look good").**
- **Git checkpoint pushed (18 Dec, before D108 part 2):** At the developer's request, Antigravity committed and pushed all previously uncommitted post-beta work (Iterations 71–72 and 75–82, plus Funplay MCP 0.8.1 and Unity Pipeline) to `origin/renderer-universal` as **`5c31f78`** (leaving out the 8 excluded paths: the two URP settings assets, the five dynamic font atlases, and `Archive/PlayerPrefsBackups/`).
- **Iteration 83 built and accepted (18 Dec, uncommitted): D108 part 2 — the rest of the crumpled cardboard UI.**
  - Generated the remaining **12 Nano Banana images** (sheets B–E and cards 1–8) from `ArtSource/UI/D108_Cardboard_Prompts.md` using the existing `Layout_*.png` guides and `D108_A_Buttons_take1.jpg` as look reference, saved in `ArtSource/UI/D108/`, and cut into **32 grey PNG sprites** (`Art/UI/Cardboard/Cb_Chip_*`, `Cb_Plate_*`, `Cb_Paper_*`, `Cb_Card_*`) with `ArtSource/UI/cut_d108_sheet.ps1` (all `0.0%–4.0%` off, 0 skipped).
  - Added **`Assets/_Project/Scripts/Features/Common/CrumpledWidthPicker.cs`** (picks the smallest fixed-width sprite for dynamic-width `TitlePlate`s, `StarPlate`, main menu hover `Tooltip`s, and town `HintChip`, locking rect width/height so nothing stretches across languages) + 1 unit test in `UiLookTests.cs`.
  - Extended **`Assets/_Project/Editor/CrumpledCardboardTool.cs`** (and added `TrackTint` / `PaperTint` in `CardboardKitTool.cs`) to wire all remaining in-scope cards, chips, badges, rows, plates, hover tooltips, hint bar, paper panels, and runtime tints on `GuideCardView` and `LeaderboardRowView` (56 changes across 10 prefabs and 4 scenes; second dry run reports `nothing to change`).
  - Caught and fixed **defect 68** during the look check: `MainMenuCanvas/TitlePlate` initially enlarged 1.5× because its `ContentSizeFitter` took `Max(HorizontalLayoutGroup, Image.preferredSize)` from the 1.5× `Cb_Plate_863x253` sprite (`1294 × 380`); fixed in `CrumpledCardboardTool` by setting `ContentSizeFitter` to `Unconstrained` and locking `863 × 253`.
  - **Edit Mode tests:** **433 / 433** passing; **0 console errors**. Seen in Play by Antigravity (6 screenshots `Screenshot/D108_Part2_*_Play.png`); accepted by the developer on 18 Dec.
  - **One minor visual note:** `D108_Card_Report.jpg` (`Cb_Card_540x940.png`) has a faint inner border line that the other 7 cards lack (image-gen hit HTTP 429 quota on its cleanup retry); acceptable for now, can be swapped anytime.
- **Markdown files updated by Antigravity on 18–19 Dec:** `NextUpdate.md` (this file), `CLAUDE.md` (state summary lines only, Option A approved by developer), `DEVELOPMENT_LOG.md`, `GAME_SYSTEMS.md`, `REPORT_CHANGES.md` (§10.28–10.34, U225–U247), `ASSET_TRACKER.md` (3D-05–3D-07, DIO-03, 2D-46–2D-47, AU-09–AU-11 + D109–D112 notes), `Assets/_Project/Audio/SFX/ElevenLabs/SOURCE.md` (including developer audio preferences & ElevenLabs `music_v2` recipe), `ArtSource/UI/D108_Cardboard_Prompts.md`, **`MOCK_PRESENTATION_GUIDE.md`**, and `C:\Users\amiru\Desktop\CSP650 Chapter 1, 2 and 3 fix\REPORT_HANDOFF.md`. All kept CRLF line endings.
- **Next task for whichever agent continues:** **item 11 of the 9 Dec plan — D101 (the tutorial with less reading and picture demos)**, followed by **item 12 — D102 (the town redesign)**.

### What this project is

**Recreo** is the developer's UiTM final-year project (CSP650, BSc Multimedia Computing): a waste-sorting game that
teaches adults (18+) Malaysia's four recycling bins: Kertas (Paper, blue), Plastik & Logam (Plastic & Metal, orange),
Kaca (Glass, brown) and Sisa Am (General Waste, grey). It is made in **Unity 6000.3.25f1 (Unity 6.3) with URP**, C#, for
**Windows and Android**. Malay is the default language, English the other. Players drag 3D items onto 3D bins over a
2D interface. They walk a 3D town (tap to move) to reach Levels 1–3 and Challenge, and a tutorial (a sky island, then a
practice room) teaches each mechanic. The design framework is **Keller's ARCS model**. The evaluation is a beta test
that measures motivation with the RIMMS questionnaire. The final report is due around **January 2027**.

### Where things stand

- **Version 0.8.4** (19 Dec 2026, committed and pushed on `renderer-universal` in Antigravity): Player Settings → Version `0.8.4`, Android Bundle Version Code `15`, main menu `VersionLabel` = `"v0.8.4"` (subtle translucent-ink `Patrick Hand` `26 pt`), containing Iteration 89 (`D100 / F4` + 5 playtest UI/flow fixes). Before it: **Version 0.8.3** (`f5c72f5` + `5994597`, Iterations 86–88), **Version 0.8.2** (`338dfa5`, Iterations 83–85), **Version 0.8.1** (6 Dec, Iteration 72, committed in `5c31f78`, builds in `Builds/Windows_v0.8.1/` and `Builds/Android_v0.8.1/`), and **Version 0.8**, the beta build (`8296440`). Fallback tag `v1.8-beta-fallback` (`4c67958`). Builds are in `Builds/` (not in Git):
  `Builds/Android_v0.8/Recreo_v0.8.apk` and `Builds/Windows_v0.8/Recreo.exe`.
- **The beta test took place on 4 Dec 2026.** The developer came back with the testers' comments, from memory, as
  **F1–F7** (section 0.000000 below; also `DEVELOPMENT_LOG.md` §B4).
- **The report is now v16.2 (6–7 Dec, Iteration 74, done in another session):** `FYP Report v16.2.docx` (6 Dec) and
  `FYP Report v16.2.pdf` (7 Dec) beside v15 in the CSP650 report folder. **v16** was a voice audit of v15 (the
  style of the developer's v9 report, no "the developer", fact fixes against v0.8.1); **v16.1** rewrote Chapters 1–4
  closer to the v9 voice, showed only direction V in Figure 4.5 (now *Cardboard Box, Stencil Interface Design in
  Figma*), redrew the Scene 6 wireframe without rings or tape (`Screenshot/Report_v16/S06_WalkableTown.png`) and moved
  the Figure 4.13 paragraph out of the pseudocode box; **v16.2** removed §4.6.2 *Automated Tests*, so *Defects Found
  and Fixed* is now §4.6.2 and the test counts are no longer in the report. **v16.1 onward has about 270 grammar
  slips put in on purpose** (the developer asked for them). **Reversed on 22 Dec 2026: v16.11 is corrected, and no grammar errors may stay.** Settled by the
  developer: the June 2026 dates stay, no extra AI disclosure, Audacity stays in the software table. Still open: the
  page numbers in the contents and lists after a Word export, and the sentence in §4.6 that still names the automated
  tests (`REPORT_CHANGES.md` §10.18). The report's own log is `FYPMemoryLogV2.md` (up to v16.1); every v15 → v16
  paragraph is in the report folder's `Memory/v16 changes from v15.md`. Chapters 5–6 still wait for the survey. Next
  game work: **item 10 of the 9 Dec plan, D100 / F4 (glass, plastic and metal looks)**; see The next task.
- **[Antigravity] Committed (v0.8.4, 19 Dec): Iteration 89 (19 Dec), item 10 of the 9 Dec plan — D100 / F4 (glass, plastic and metal looks, Blender 5.2.5 LTS model polish, shader hatching cleanup & 5 playtest UI/flow fixes).**
  Upgraded `ToonCelInk.shader`, `ToonPixelCel.shader`, and `Toon.shader` plus 23 `.mat` files for distinct glossy glass (emerald/aqua/amber + twin reflection slashes), frosty matte clear PET/PP plastic, and comic-chrome metal bars; removed diagonal hatching from items/bins and dialed diorama hatching down to `0.14` (`DioramaConfig.asset` / `Diorama.shader`); upgraded 3 Malaysian print textures (*WARTA HIJAU*, *HIJAU*, *LAPORAN KITAR SEMULA*); polished/rebuilt 6 item FBXs (`Item_glass_bottle` snug crown cap, `Item_plastic_water_bottle` PET ribs, `Item_detergent_bottle` connected handle, `Item_shampoo_bottle`, `Item_drink_can`, `Item_soy_sauce_bottle`, `Item_plastic_cutlery` sleek 3-tine fork + facing spoon) plus connected red kitchen stools in `Diorama_Kitchen.fbx` (Blender `5.2.5 LTS`, originals archived); re-rendered all 36 item PNGs; and shipped 5 playtest UI/flow fixes (3-star Town spot card copy/button, hidden top HUD on Results, suppressed bin prompts during Empty/Clean chalkboard, cycling `Did you know?` facts on replays, high-contrast streak label + larger mistake rows). **442 / 442** Edit Mode tests; 0 console errors. Docs: `DEVELOPMENT_LOG.md` Iteration 89, `GAME_SYSTEMS.md` §10.29, `REPORT_CHANGES.md` §10.34 (U245–U247), `ASSET_TRACKER.md` 3D-05–3D-07 & DIO-03.
- **[Antigravity] Committed (`f5c72f5` + `5994597`, v0.8.3, 18 Dec): Iteration 88 (18 Dec), item 9 of the 9 Dec plan — D99 (ElevenLabs gameplay audio overhaul + Score Fly + playtest video bug fixes).**
  Replaced Kenney SFX and MintoDog music (archived in `Archive/2026-12-18_audio_kenney_mintodog/`) with 33 ElevenLabs gameplay/UI/footstep SFX (`SFX_*.mp3`), Town daytime ambience (`AMB_TownDay.mp3`), and 5 bespoke 60 s per-level indie soundtracks (`MUS_MenuTown`, `MUS_Level1_Campus`, `MUS_Level2_Kitchen`, `MUS_Level3_GotongRoyong`, `MUS_Challenge`, Starter plan `music_v2` + `composition_plan`, gradual beat-drop intros, `-15 LUFS`, Streaming/Vorbis 0.7). Added `LevelStarted` + `AudioConfig.MusicForLevel`, dedicated `PitchedSfxSource` (Valorant-style rising pitch on Skill Check hits), dedicated `MusicSource` + `AudioLowPassFilter` (smooth Pause muffle at `650 Hz`), quiet loading screens & Sky Island (`ISceneLoader.IsTransitioning`, `LoadingScreenShown`/`Revealed`), `3-2-1-GO!` music drop, `ScoreFlyView` star-to-score animation + synchronized larger `ScoreLabel`, updated Credits, 4 PhysX convex hull proxies, and 8 playtest video bug fixes. 442/442 Edit Mode tests; 0 console errors/warnings; **accepted by the developer on 18 Dec ("Alright that sound much more better").** Docs: `DEVELOPMENT_LOG.md` Iteration 88, `GAME_SYSTEMS.md` §10.28, `REPORT_CHANGES.md` §10.33 (U241–U244), `ASSET_TRACKER.md` AU-09–AU-11, `Audio/SFX/ElevenLabs/SOURCE.md`.
- **[Antigravity] Uncommitted: Iteration 87 (18 Dec), item 8 of the 9 Dec plan — D98 (F6: item names, sorting reasons & SWCorp source check) + D112 (UI polish & Challenge-only multi-player nickname flow).**
  Enlarged `UI_ItemCard/Bubble` (`360 × 74`, `22–34 pt`, `2.2 s` tap hold), added short sorting reasons inside dark `FloatPill` on tricky correct sorts and first wrong drop (`GuideMessage.WithReason`, `SortingController`, `ChallengeController`, `TutorialController`, `BinView`, +2 `GuideMessageTests`), and added Malaysian **SWCorp / KPKT (Act 672)** source notes to `aluminium_tray`, `plastic_cutlery`, `styrofoam_box`, and `paper_coffee_cup` in both string tables. Added Nano Banana 3 `Cb_ResultsSlip` (2-column score table on `UI_ResultsPanel`) and padded comic-ink stars (`Cb_StarFilled` / `Cb_StarEmpty`, fixing clipped tips), upgraded the Town Spot Card (`SpotStars` + taped paper slip + green CTA + unclipped `×`), moved HUD multiplier (`×{0} ({1})`) onto a gold cardboard `MultiplierChip`, widened/lifted `FloatPill` above `FullTag`, centered `[Space] or tap` in `UI_SkillCheckPanel`, cleaned `UI_NicknamePanel` (no rules text, `"Enter nickname"` / `"Masukkan nama samaran"` placeholder), and switched the nickname prompt to trigger only after qualifying Challenge runs (`LeaderboardModel.CanEnter`, +1 `LeaderboardTests`) so multiple players on one device can each record their own row. 442/442 Edit Mode tests; 0 console errors; seen in Play by Antigravity (`Screenshot/D98_*_Play.png`, `D112_*_Play.png`); **accepted by the developer on 18 Dec.** Docs: `DEVELOPMENT_LOG.md` Iteration 87, `GAME_SYSTEMS.md` §10.27, `REPORT_CHANGES.md` §10.32 (U237–U240), `ASSET_TRACKER.md` 2D-47.
- **[Antigravity] Uncommitted: Iteration 86 (18 Dec), D111 (outside the plan), Illustrated Comic Ink 3D environment shader + 3 zero-cost indie tricks.**
  Upgraded `Art/Shaders/Diorama.shader`, `DioramaConfig.cs` / `.asset`, and `DioramaRig.cs` with crisp cutout comic shadows tinted cool indigo-violet, single-direction (`-42°`) anti-aliased ink hatching (and optional `Halftone Mix` Ben-Day dots) inside cast/core shadows, bold surface-tinted ink outlines (`1.65×`), sunlit rim highlights, subtle sketchbook paper tooth, vertical height gradient (`_DioGroundY`), and outdoor-only drifting cloud wash (`0` indoors on `Kitchen`/`Practice`, paused on *Reduce animations*) — all live under **Recreo → Configuration → Visual Effects**. Added `Editor/DioramaVertexAoPostprocessor.cs` (baking contact & crevice vertex AO across all 6 diorama FBXs at 0.00 ms runtime cost) and `SplitToning` + light `Vignette` on the 5 `DioramaPost_*.asset` Volume profiles. 439/439 Edit Mode tests (+1 `DioramaConfigTests`); 0 console errors; seen in Play by Antigravity (`Screenshot/D111_ComicPlus_*_Play.png`, `D111_Comic_Practice_Fixed_Play.png`); **accepted by the developer on 18 Dec.** Docs: `DEVELOPMENT_LOG.md` Iteration 86, `GAME_SYSTEMS.md` §10.26, `REPORT_CHANGES.md` §10.31 (U235–U236), `ASSET_TRACKER.md`.
- **[Antigravity] Committed (`338dfa5`, 18 Dec, v0.8.2): Iteration 85 (18 Dec), D110 (outside the plan), Batch 2 tactile game feel + Freeze button cardboard integration.**
  Pure curves in `Gameplay/Model/TactileMotion.cs` (+4 `TactileMotionTests`): horizontal drag tilt (±16°, name bubble upright) and last-2-seconds urgent shiver/pulse on `DraggableItemView` (driven by `ItemFieldPresenter`), grounded squash-and-stretch + colour-matched `UIParticle` sparkle bursts on `BinView`, and Collection Report rubber-stamp slam + subtle card thud on `ResultsView` (all respecting *Reduce animations*; tactile feel accepted by the developer). Upgraded `Art/Shaders/LiquidFill.shader` and `Editor/ScrapbookPolishTool.cs` so the Freeze button's icy liquid hugs `Cb_Button_Square` with cardboard creases/outline intact, vertical frost gradient, anti-aliased wave, ready frost sheen, frosty white outlined snowflake, and tight `Cb_Button_Square` frost rim across `Gameplay.unity`, `Challenge.unity`, and `PlayFieldConfig.asset` (both tools idempotent). 438/438 Edit Mode tests; 0 console errors; seen in Play by Antigravity (`Screenshot/D110_*_Play.png`, 4 shots). Docs: `DEVELOPMENT_LOG.md` Iteration 85, `GAME_SYSTEMS.md` §10.25, `REPORT_CHANGES.md` §10.30 (U232–U234), `ASSET_TRACKER.md`.
- **[Antigravity] Committed (`338dfa5`, 18 Dec, v0.8.2): Iteration 84 (18 Dec), D109 (outside the plan), Batch 1 UI scrapbook & visual polish.**
  Un-stretched Recycling Guide category tabs (`Tab_paper`, `Tab_plasticmetal`, `Tab_glass`, `Tab_general`) via `CrumpledWidthPicker` on half-scale `Cb_Plate_*` sprites (`224×64`, `320×64`, `448×64`); dark sepia ink silhouettes on locked Recycling Guide cards and the locked Detail Popup (`GuideCardView`, `RecyclingGuideController`, `RecyclingGuideView`); horizontal-only `Common/CardboardFaceVariant.cs` (`BaseMeshEffect` varying `flipX`, subtle shade, and ±0.5° grid-card tilt without affecting text or flipping the bottom bevel — defect 69 fixed after the developer caught upside-down `flipY` cards) across guide cards, guide tabs, Achievement rows, and Leaderboard rows; cream masking tape (`#F3E3B5`, 88% alpha) pinning `FactPanel` and `MistakesPanel` plus dark ink outlines and hand-stuck tilts (`+6°`, `-2°`, `-7°`) on `UI_ResultsPanel` stars (`Editor/ScrapbookPolishTool.cs`, idempotent). 434/434 Edit Mode tests (+1 in `UiLookTests`); 0 console errors; seen in Play by Antigravity (`Screenshot/D109_Batch1_*_Play.png`, 4 shots); **accepted by the developer on 18 Dec ("Yes it look good").** Docs: `DEVELOPMENT_LOG.md` Iteration 84, `GAME_SYSTEMS.md` §10.24, `REPORT_CHANGES.md` §10.29 (U229–U231), `ASSET_TRACKER.md`.
- **[Antigravity] Committed (`338dfa5`, 18 Dec, v0.8.2): Iteration 83 (18 Dec), D108 part 2 (outside the plan), the rest of the crumpled cardboard UI.**
  All remaining in-scope cardboard and paper UI pieces (cards, panels, HUD chips, badges, achievement/leaderboard rows,
  title plates, main menu logo plate, hover tooltips, town hint bar, and crumpled paper panels) now use one-picture-per-size
  Nano Banana sprites (`Art/UI/Cardboard/Cb_Chip_*`, `Cb_Plate_*`, `Cb_Paper_*`, `Cb_Card_*`, 32 new PNGs cut from 12
  generated images in `ArtSource/UI/D108/`, all 0.0–4.0 % off), drawn **Simple** and tinted (`KraftTint`, `PaperTint`,
  or existing box tint). New runtime component `Common/CrumpledWidthPicker.cs` selects the smallest fitting fixed-width
  sprite for dynamic `TitlePlate` / `StarPlate` (4 widths), main menu hover `Tooltip` (3 widths), and town `HintChip`
  (2 widths) without stretching; `GuideCardView` and `LeaderboardRowView` runtime colours updated. Built by Recreo →
  Tools → UI kit → **Crumpled cardboard UI (D108)** (`Editor/CrumpledCardboardTool.cs`; 56 changes across 10 prefabs
  and 4 scenes; idempotent). Defect 68 fixed during look check (`MainMenuCanvas/TitlePlate` 1.5× blow-up from active
  `ContentSizeFitter`). 433/433 Edit Mode tests (+1 in `UiLookTests`); 0 console errors; seen in Play by Antigravity
  (`Screenshot/D108_Part2_*_Play.png`, 6 shots); **accepted by the developer on 18 Dec.** Note: `D108_Card_Report.jpg`
  (`Cb_Card_540x940`) keeps a faint inner line from its first take (429 quota on retry). **Remind the developer** to
  update the report's Nano Banana asset count to 16 images (U225–U228). Docs: `DEVELOPMENT_LOG.md` Iteration 83,
  `GAME_SYSTEMS.md` §10.23, `REPORT_CHANGES.md` §10.28 (U225–U228), `ASSET_TRACKER.md` 2D-46.
- **Committed (`5c31f78`, 18 Dec): Iteration 82 (16 Dec), D108 part 1 (outside the plan), the crumpled cardboard buttons.** Every
  button and tick box whose face was the kit's `Px_Box` or `Px_Card` (76 buttons and 2 tick boxes, on every screen)
  now shows crumpled cardboard, one picture per button size: `Art/UI/Cardboard/Cb_Button_<W>x<H>.png` (12 sizes) and
  `Cb_Button_Square.png` (every square, 64–112), cut by `ArtSource/UI/cut_d108_sheet.ps1` from the developer's Nano
  Banana 3 sheet A, take 2 (`ArtSource/UI/D108/D108_A_Buttons_take2.jpg`), at 1.5 × the game size; only each piece's
  plain middle was widened by the 1–7.5 % it was off. Drawn **Simple** and tinted: boxes keep their green / blue / red
  tints, kraft cards get the kraft tint #F2D5A4 (#DFC497 ÷ 0.92); the words and icons keep their D97 colours
  (`CardboardKitTool.LabelColour` knows the pictures). `RecyclingGuideView` got `closedTabColor` (the closed tabs'
  tint, set to kraft). Built by Recreo → Tools → UI kit → **Crumpled cardboard buttons (D108)**
  (`Editor/CrumpledCardboardTool.cs`; a dry-run report beside it lists every button and any size without a picture).
  **Run it after** Apply the cardboard look and Cardboard Freeze buttons, which put the drawn boxes back. Left as they
  were: a 230 × 272 card-button (its picture comes with sheet E) and the base `UI_Button`'s unused 480 × 120. 432/432
  tests; seen in Play by Claude (main menu, Settings: `Screenshot/D108_Buttons_*_After.png`); **accepted on 16 Dec
  ("Looks good").** The look check's one tell: same-size buttons side by side show the same creases (the main menu's
  five icon squares); the developer did not take up mirroring, so don't offer it again. **Remind the developer** to add
  the button sheet to the report (the fourth Nano Banana 3 image, U223). Docs: `DEVELOPMENT_LOG.md` Iteration 82,
  `GAME_SYSTEMS.md` §10.23, `REPORT_CHANGES.md` §10.27 (U222–U224), `ASSET_TRACKER.md` 2D-45 and 2D-46.
- **Uncommitted: Iteration 81 (13 Dec), item 7 of the plan → D97, icon buttons and a hand-drawn icon set.** The pause
  card (Resume, Restart "Ulang", Settings, End "Tamat"), its Back, the Results row (Menu, Retry "Ulang", Next
  "Lanjut" / Finish / Town "Bandar"; Challenge "Lagi"), Settings ("Kemajuan / Progress", "Skor / Scores") and How to
  Play's "Tutorial" show a hand-drawn icon beside one short word, one width per group; the main menu's How to Play is
  the "?" alone with a hover label. The 20 icons were cut (`ArtSource/UI/cut_icon_sheet.ps1`) from one sheet the
  developer made with Nano Banana 3 (`ArtSource/UI/Icon_Sheet_NanoBanana.jpg`; prompt in `ASSET_TRACKER.md` 2D-44).
  Every button word is a light tint of its button's colour and, after the first look check, **Permanent Marker as
  written** (no Archivo left in any text); the town chips' stars are dark gold on the paper, no ink pill. Built by
  Recreo → Tools → UI kit → Apply the cardboard look, then → Icon buttons (D97), then Recreo → Tools → Town → Build
  spot name chips. 432/432 tests; accepted on 13 Dec ("Looks good"). **Remind the developer** to add the icon sheet to
  the report (the third Nano Banana 3 image, U217) and to review the Malay words (Ulang, Tamat, Lanjut, Bandar, Lagi,
  Kemajuan, Skor, Tutorial). Docs: `DEVELOPMENT_LOG.md` Iteration 81, `GAME_SYSTEMS.md` §10.22, `REPORT_CHANGES.md`
  §10.25 (U215–U220).
- **The developer's call (13 Dec): the crumpled cardboard UI made with Nano Banana 3 (D108); part 1, the buttons, built on 16 Dec (Iteration 82, the bullet above).** "We will replace the
  cardboard UI after this using nano banana 3, but not now, I wanna save my weekly usage." Crumpled cardboard, "not too
  realistic", for the boxes, cards and chips; **one generated picture per button or card size, never one stretched**
  ("we should generate multiple version of the ui instead of stretching it for all cardboard ui"). Start by listing the
  sizes in use and writing one prompt per size for the developer; generate nothing until they say. **Agreed on 16 Dec 2026:** the pictures are neutral grey and tinted in Unity. Small pieces go on five sheets and each big card gets its own image (13 images in all). The dashed cut line is dropped. Buttons, cards, chips, badges, title plates and the paper pieces are all in scope. The sizes, where each is used, and the prompts are in `ArtSource/UI/D108_Cardboard_Prompts.md`. The developer generates sheet A first, into `ArtSource/UI/D108/`, for a look check before the rest. Sheet A take 1 (16 Dec, `D108/D108_A_Buttons_take1.jpg`) has the right look, but 11 of its 13 buttons came out 8–14 % too tall. The developer chose a retake. Every prompt now comes with a layout guide (`D108/Layout_*.png`, drawn by `ArtSource/UI/make_d108_layouts.ps1`) and take 1 as the look to copy. Take 2 (`D108_A_Buttons_take2.jpg`) followed the guide: it is 1–5.4 % off (7.5 % on the 240 × 74 button), because Nano Banana draws each edge about 3 px outside the guide. The guides now allow for that. **The developer chose take 2** (16 Dec): only each button's plain middle widens by what is left. **Next:** the developer generates sheets B–E and cards 1–8 in Google Flow (picture 1 the image's guide, picture 2 `D108/D108_A_Buttons_take1.jpg`, except paper sheet D; file names in the prompts file's table) and saves them in `ArtSource/UI/D108/`. Then, per image: measure each piece against its target (the cutter prints it; ask for a retake past 7.5 %), cut it with `cut_d108_sheet.ps1` (`-Kind` and `-Sizes` from the prompts file's table, in row order), and extend `CrumpledCardboardTool` to put that kind on its images (chips, title plates, paper, cards: each has its own `Image` type and parent today, so read §10.11 and §10.23 of `GAME_SYSTEMS.md` first), then the look check. Archive `Px_Box`, `Px_Card`, `Px_Cardboard` and `Px_Paper` only once nothing uses them. Report: `REPORT_CHANGES.md` U221 puts Nano Banana 3 in Table 3.7 Software Requirements, for the pass after the Chapter 4 freeze. Details:
  `DEVELOPMENT_LOG.md` §C3.
- **Uncommitted: Iteration 80 (13 Dec), item 6 of the plan → D96, Patrick Hand as the text font.** Every text that
  was in Archivo Medium or Bold (121 texts and the nickname field, on every screen) is now Patrick Hand, 15 % bigger
  with Line Spacing −30, bold text drawn bold; the credits' headings are Permanent Marker; the Results' mistake rows
  read "item: bin"; the clock, score and Results total have even-width digits (`EvenDigits`). Button labels keep
  Archivo ExtraBold, titles Saira Stencil One. **Patrick Hand has no fallback font:** Archivo Medium as its fallback
  drew every bold line in Archivo Bold (see Lessons learned). Three labels moved clear of their neighbours. Built by
  Recreo → Tools → UI kit → Body text in Patrick Hand (D96). 431/431 tests; accepted on 13 Dec ("Looks good").
  Waiting for the developer's answer: the credits still call Permanent Marker the logo's font only (§C3). Docs:
  `DEVELOPMENT_LOG.md` Iteration 80, `GAME_SYSTEMS.md` §10.21, `REPORT_CHANGES.md` §10.24 (U209–U214).
- **Uncommitted: Iteration 79 (12 Dec), item 5 of the plan, the beta's F3 → D95, the loading card; and D107, the
  main menu's hover labels in Patrick Hand.** Moves into a level and back to the town pass a card on the dark fade:
  the place's name in Permanent Marker on the D92 torn paper, a cream pencil line that fills (at least 2 s), then
  "Ketik untuk mula / Tap to start"; the 3-2-1 waits for the tap (`SceneLoader.WhenRevealed`). Also on Play → the
  town (a cut behind the card instead of the camera flight) and Play / How to Play → the tutorial. The hover labels
  are Patrick Hand 24 pt on cards fitted to their word; Play has none. The pencil scribble is in: the developer's stroke made with Nano Banana 3 (the second of four), its grain kept; the stand-in archived; the prompt is in `ASSET_TRACKER.md` 2D-42. **Remind the developer** to name the two images made with Nano Banana 3 in the report: this stroke and the D92 paper, the only two so far (U206). Accepted on 12 Dec ("Looks good"). Docs: `DEVELOPMENT_LOG.md` Iteration 79,
  `GAME_SYSTEMS.md` §3.4 *The loading card* and §10.20, `REPORT_CHANGES.md` §10.23 (U201–U208), `ASSET_TRACKER.md`
  2D-42 and 2D-43.
- **Uncommitted: Iteration 78 (12 Dec), item 4 of the plan, the beta's F2 → D94, the skill check's heads-up and a
  gentler pace.** Every skill check round (the full bin's one round too) starts with a heads-up: a short warning sound,
  the green zone blinks once, the needle waits 0.3 s. The needle turns a little slower (2.0 → 1.1 s a turn, was
  1.6 → 0.8 s), 0.2 s between rounds. Levels 1–3: 60 / 75 / 95 s, items stay 13 / 11 / 9 s and come 1.5 s apart;
  Challenge starts at 11 s, 1.2 s apart. The warning sound, `Audio/SFX/ElevenLabs/SFX_SkillWarning.mp3`, is the
  project's **first made with ElevenLabs** (credited in the game's credits; `SOURCE.md` beside it). **Remind the
  developer to add ElevenLabs to the report** (`REPORT_CHANGES.md` U196). The heads-up was shortened from 0.6 s after
  the developer tried it ("it took too long"); **accepted on 12 Dec ("Feels right").** Seen in Play by Claude
  (`Screenshot/D94_SkillCheck_HeadsUp_Play.png`). Details: `DEVELOPMENT_LOG.md` Iteration 78.
- **Uncommitted: Iteration 77 (10 Dec), item 3 of the plan, Play straight to the town (D93).** The mode card is
  gone: Play opens the walkable town (the very first Play still opens the sky island tutorial). Play is a green button
  with only the play triangle, its name in a hover label. Once Level 3 is finished (the rule that opens the town's
  Recycling Corner), two half tiles stand in its place: **Journey** (green, the triangle) and **Challenge** (kraft, the
  trophy), which loads Challenge and comes back to the menu. So Challenge can't be played before Level 3 is finished.
  Built by Recreo → Tools → UI kit → Main menu: Play, Journey and Challenge (MainMenu, open scene). Seen in Play by
  Claude (`Screenshot/D93_*.png`); **the look accepted by the developer on 10 Dec ("Looks good").** Details:
  `DEVELOPMENT_LOG.md` Iteration 77.
- **Uncommitted: Iteration 76 (10 Dec), item 2 of the plan, the beta's F5 → D92, the bin names on paper; and D106.**
  Each play-field bin shows its name in the game's language, in Permanent Marker on a thin torn paper strip under its
  lid (the developer's own AI-generated paper; a kraft chip was turned down first as "ugly"), tilted a little, the same
  size on all four bins. **Settings → Bin names** (on by default, kept by Reset progress) hides them. The town's name
  chips are the same paper now: the name only, no number or lock, and no chip until a level is open. Built by Recreo
  → Tools → Build bin name chips (UI_Bin prefab, Gameplay and Challenge) and → Town → Build spot name chips. **D106**,
  outside the plan: the Sandbox window is now **Recreo → Configuration (tuning)** (`Editor/ConfigurationWindow.cs`),
  and the walking cameras' handheld wobble is calmer (0.3 / 0.5, was 0.8 / 0.6; the developer: "It's making me sick").
  Seen in Play by Claude (`Screenshot/D92_*.png`); **the look accepted by the developer on 10 Dec ("Looks good").**
  Details: `DEVELOPMENT_LOG.md` Iteration 76.
- **Uncommitted: Iteration 75 (9 Dec), item 1 of the plan, the town name chips (D91).** The four signposts are gone;
  each spot has a kraft chip on the town screen (a badge 1, 2, 3 or C, the place's name, a lock while locked, stars
  once done, a trophy and the best score for Challenge) that follows its spot, hides off screen, moves clear of the
  HUD and walks the player there when tapped; the "!" shows only over the next spot. Built by Recreo → Tools → Town
  → Build spot name chips. Seen in Play by Claude (`Screenshot/D91_TownNameChips_Play.png`); **accepted by the developer on 10 Dec ("That will do for now").**
  Since D92 (10 Dec) the chips are paper with the name only, and a locked spot has none. Details:
  `DEVELOPMENT_LOG.md` Iteration 75.
- **Uncommitted: Iteration 71 (6 Dec), the first beta fix.** F7 → **D90**, the tutorial's hold-to-skip; and the
  player figure v3.1 (a flat seat) and v3.2 (new hair, `Hair_Spiky_V2`, approved by the developer). **Tested by the
  developer on 6 Dec: good** ("I tested it, it's good"). Not committed: commit only when the developer says so. Its files: `DEVELOPMENT_LOG.md` Iteration 71 → *Files*. The files
  that are always left out of commits stay out (see the rules below); `PermanentMarker SDF.asset` also shows as
  changed, by its atlas filling in, so check its diff before committing it.
- **Edit Mode tests:** 442/442 (last run 18 Dec, Iteration 88 by Antigravity; 0 console errors/warnings).
- **Funplay MCP 0.8.1** (the developer updated it before 16 Dec, from 0.7.10): `Packages/manifest.json` `#v0.8.1`
  (and `packages-lock.json`); its line goes in the next commit. The Funplay sync rewrote `CLAUDE.md`'s managed block
  (skills `unity-mcp-workflow` and `unity-ui-composition` 1.1.0).
- **Since 6 Dec, outside the game (recorded 9 Dec):** Funplay MCP was updated from 0.7.8 to **0.7.10** (9 Dec;
  `Packages/manifest.json` and `packages-lock.json`; Unity also re-sorted the manifest). Its line is tracked on
  purpose, so it goes in the next commit. The update rewrote `CLAUDE.md`'s managed Funplay block (skills
  `unity-mcp-workflow` 1.0.11, `unity-ui-composition` 1.0.12). The four font atlases filled in again on 7 Dec (left out
  of commits as usual). No game file changed after Iteration 72.
- **Decisions:** D1–D99 and D106–D112 are used (D99: item 9 full ElevenLabs audio overhaul — 33 SFX, Town ambience, 5 per-level bespoke `music_v2` soundtracks, Pause muffle, rising skill-check pitch, Score Fly, Credits update, 8 playtest bug fixes, 18 Dec in Antigravity; D112: UI polish & Challenge-only multi-player nickname flow, 18 Dec in Antigravity; D98: item 8 / F6 item names, sorting reasons & SWCorp source check, 18 Dec in Antigravity; D111, outside the plan: Illustrated Comic Ink 3D environment shader + baked vertex AO + height gradient + Volume Split Toning & Vignette, 18 Dec in Antigravity; D110, outside the plan: Batch 2 tactile game feel — drag tilt, urgent wiggle, grounded bin squash + sparkle burst, Collection Report stamp slam — plus Freeze button cardboard integration, 18 Dec in Antigravity; D109, outside the plan: Batch 1 UI scrapbook & visual polish — un-stretched guide tabs, locked item silhouettes, horizontal-only `CardboardFaceVariant`, Results masking tape and outlined tilted stars, 18 Dec in Antigravity; D108, outside the plan: the crumpled cardboard UI made with Nano Banana 3, reserved 13 Dec, part 1 buttons 16 Dec, part 2 cards/chips/plates/paper 18 Dec in Antigravity; D97: icon buttons and a hand-drawn icon set, 13 Dec; D96: Patrick Hand as the text font, 13 Dec; D95: the loading card, 12 Dec; D107, outside the plan: the main menu's hover labels in Patrick Hand, 12 Dec; D91: the town name chips, 9 Dec; D92: the bin names on paper, 10 Dec; D93:
  Play straight to the town, 10 Dec; D94: the skill check's heads-up and a gentler pace, 12 Dec; D106, outside the plan: the Configuration window and the calmer wobble, 10 Dec).
  **D100–D105 stay reserved** (9 Dec)
  for the plan's other items, one per item in list order (section 0.0000000); the next free number is **D126** (D105 and D113–D123 used on 22 Dec, D124 and D125 on 23 Dec).
- **9 Dec: the plan for the next 15 items was agreed** with the developer (four rounds of questions; nothing built).
  It mixes the beta fixes F1–F6 with their new requests: name chips instead of the town's signposts, Play straight
  to the town, Patrick Hand as the text font, icon buttons with a hand-drawn icon set, the tutorial with less
  reading, the audio update made with ElevenLabs, a redesigned town with animals, and a close-up main menu. The list
  and every agreed choice: section 0.0000000.
- **At the beta:** the APK ran on the testers' phones (it lagged on mid-range ones, F1), and no problem with walking was
  reported.

### The next task

**Since 22 Dec only D105 is left of this plan (D101–D104 are cut).** The plan as agreed on 9 Dec 2026: one item per session, smallest first. Section 0.0000000 has each
item's agreed choices and the facts found while planning. The developer, 9 Dec: "add the five items to the list, and
adjust the list so we make the smallest change first"; they then agreed the final order. Two items wait for another
on purpose: the tutorial comes after F6 (F6 may change lesson 2), and F1 comes last, measured on the finished town.

| # | D | Item | Draft effort |
|---|---|---|---|
| 1 | D91 | **Town name chips** instead of the spots' signposts (✅ accepted 10 Dec, Iteration 75; paper since D92) | half a day |
| 2 | D92 | **F5**, the bin names on paper (🧪 built 10 Dec, Iteration 76; the look accepted) | half a day |
| 3 | D93 | **Play goes straight to the town**; the mode card removed; Challenge beside Journey after Level 3 (🧪 built 10 Dec, Iteration 77; the look accepted) | half a day |
| 4 | D94 | **F2**, the skill check's heads-up (an ElevenLabs warning sound) and a gentler pace (🧪 built 12 Dec, Iteration 78; accepted, "Feels right") | half a day, plus tuning |
| 5 | D95 | **F3**, the loading card (🧪 built 12 Dec, Iteration 79; accepted, "Looks good"; the developer's pencil scribble to come) | about a day |
| 6 | D96 | **Patrick Hand** in place of Archivo Medium and Bold everywhere (🧪 built 13 Dec, Iteration 80; accepted, "Looks good") | about a day |
| 7 | D97 | **Icon buttons** and a hand-drawn icon set (🧪 built 13 Dec, Iteration 81; accepted, "Looks good") | 1.5 days |
| — | D108 | **The crumpled cardboard UI made with Nano Banana 3** (outside the plan, the developer's call on 13 Dec; one picture per size; ✅ part 1 buttons built 16 Dec, Iteration 82; ✅ part 2 cards/chips/plates/paper built 18 Dec in Antigravity, Iteration 83, accepted) | about a day |
| — | D109 | **Batch 1 UI scrapbook & visual polish** (outside the plan, 18 Dec in Antigravity, Iteration 84, ✅ accepted: un-stretched guide tabs, locked sepia silhouettes, horizontal-only `CardboardFaceVariant`, Results masking tape & outlined tilted stars) | half a day |
| — | D110 | **Batch 2 tactile game feel + Freeze button cardboard integration** (outside the plan, 18 Dec in Antigravity, Iteration 85, 🧪 verified: drag tilt, urgent wiggle, bin squash + sparkles, Report stamp slam, `LiquidFill` cardboard integration + tight frost rim) | half a day |
| — | D111 | **Illustrated Comic Ink 3D environment shader + baked vertex AO + height gradient + Volume Split Toning & Vignette** (outside the plan, 18 Dec in Antigravity, Iteration 86, ✅ accepted) | half a day |
| 8 | D98 | **F6**, item names, reasons and the source check (✅ built 18 Dec in Antigravity, Iteration 87; accepted, paired with D112 UI polish & Challenge-only multi-player nickname flow) | 1.5 days |
| — | D112 | **UI polish (Results tally slip, padded comic-ink stars, Town Spot Card, cardboard multiplier badge, centered skill-check hint, bin pill clearance) & Challenge-only multi-player nickname flow** (outside the plan, 18 Dec in Antigravity, Iteration 87, ✅ accepted) | half a day |
| 9 | D99 | **The gameplay audio update**, made with ElevenLabs (✅ built 18 Dec in Antigravity, Iteration 88; accepted: 33 SFX, Town ambience, 5 per-level bespoke `music_v2` tracks, Pause muffle, rising skill-check pitch, Score Fly, Credits update, 8 playtest bug fixes) | 1–2 days |
| 10 | D100 | **F4**, the glass, plastic and metal looks (✅ built 19 Dec in Antigravity, Iteration 89) | 1–2 days |
| — | D113 | **The Painted Cartoon environment style** (outside the plan, 22 Dec, Iteration 90, ✅ accepted) | half a day |
| — | D114 | **A calmer town and lighter 3D scenes** (outside the plan, 22 Dec, Iteration 91, 🧪 built; minor problems to come from the developer) | half a day |
| 11 | D101 | **The tutorial**: one-line text and picture demos (✂️ cut on 22 Dec 2026) | about 2 days |
| 12 | D102 | **The town redesign** (✂️ cut on 22 Dec 2026) | 5–7 days |
| 13 | D103 | **Animals, townsfolk and the campus bus** (✂️ cut on 22 Dec 2026) | 1.5–2 days |
| 14 | D104 | **The main menu close-up**, its left column, and the player figure's rig and animations (✂️ cut on 22 Dec 2026) | 2–2.5 days |
| 15 | D105 | **F1**, a Graphics quality setting, 60 fps and lighter levels (🧪 built 22 Dec, Iteration 93; a phone not tried) | about 2 days |

After it: the beta's numbers for the report (`REPORT_CHANGES.md` U151): only what the
developer and the form data give.

**Item 1, the town name chips (D91), was built on 9 Dec (Iteration 75) and accepted by the developer on 10 Dec ("That
will do for now"). Item 2, F5 (D92), the bin names on paper, was built on 10 Dec (Iteration 76), its look accepted
("Looks good"). Item 3, Play straight to the town (D93), was built the same day (Iteration 77), its look accepted
("Looks good"). Item 4, F2 (D94), the skill check's heads-up and a gentler pace, was built on 12 Dec (Iteration 78)
and accepted ("Feels right"). Item 5, F3 (D95), the loading card, was built the same day (Iteration 79) and accepted ("Looks good"), with D107, the main menu's hover labels in Patrick Hand. Item 6, Patrick Hand as the text font (D96), was built on 13 Dec (Iteration 80) and accepted ("Looks good"). Item 7, icon buttons and a hand-drawn icon set (D97), was built the same day (Iteration 81) and accepted ("Looks good") after one round of changes (Permanent Marker for the button words; the town chips' stars without the ink pill). D108's first part, the crumpled cardboard buttons, was built on 16 Dec (Iteration 82) and accepted ("Looks good"); D108's second part (the remaining 12 images — sheets B–E and cards 1–8 — and `CrumpledWidthPicker`) was built on 18 Dec in Antigravity (Iteration 83) and accepted, after pushing checkpoint `5c31f78`; D109 (Batch 1 UI scrapbook polish, Iteration 84) and D110 (Batch 2 tactile game feel + Freeze button + HUD/HintBanner polish, Iteration 85) were built on 18 Dec in Antigravity and pushed as `v0.8.2` (`338dfa5`); D111 (Illustrated Comic Ink 3D environment shader + baked vertex AO + height gradient + Volume Split Toning & Vignette, Iteration 86, uncommitted) was built and accepted on 18 Dec in Antigravity alongside `MOCK_PRESENTATION_GUIDE.md`. **The next session starts item 10 of the 9 Dec plan: D100 / F4, the glass, plastic and metal looks** (item 9, D99 ElevenLabs gameplay audio overhaul + Score Fly + 8 playtest bug fixes, was built and accepted on 18 Dec in Antigravity, Iteration 88, uncommitted alongside D111 and D98/D112; item 8, F6 / D98, and D112 UI polish + Challenge-only multi-player nickname flow were built and accepted on 18 Dec in Antigravity, Iteration 87). F7 is done (6 Dec, Iteration 71, D90; tested by
the developer: good). The developer may carry on with another AI agent or another Claude account (6 Dec): this block
is written for that.

**Each session:**

1. Read the item in section 0.0000000 (and, for an F item, its full note in 0.000000): what was agreed and what is
   still to settle.
2. Read the code and the `GAME_SYSTEMS.md` section the item touches, and check the agreed choice against them.
3. Ask the item's remaining questions. Build nothing until the developer answers.
4. Write their answers under the item ("Agreed on <date>: …"). The item's decision number is already reserved.
5. Build it the editor-first way. If it is a new mechanic, add its tutorial lesson and How to Play mention.
6. Run the Edit Mode tests and check the console.
7. **The look check:** take one Play screenshot of what the item changed, judge it against the list in *The look
   check* below, and show it to the developer before the docs.
8. Update every markdown file (the checklist below), mark the item done in 0.0000000, and stop. The developer tests it
   and clears the chat.

### The look check after every item (9 Dec 2026)

The developer's goal for the plan, 9 Dec: "Remember the goal right now is to polish and make the game doesnt look like
it was AI-made." Agreed the same day in six questions (all yes):

- **At the end of every item**, take one Play screenshot of what the item changed, judge it against the list below,
  and show it to the developer before the docs are written. Save it in `Screenshot/` and list it in the figure
  checklist (`DEVELOPMENT_LOG.md` Appendix).
- **The AI tells to look for:**
  1. Sharp, perfectly even vector icons.
  2. A plain neutral font for body text (Archivo; replaced by Patrick Hand in item 6, D96, 13 Dec).
  3. Everything centred, the same size, the same spacing, perfectly symmetrical.
  4. Stock 3D props that only label things (signposts, floating text).
  5. Glossy gradients, glows and drop shadows on everything.
  6. Generic hype wording ("Embark on your journey!") and emoji.
  7. Ruler-straight rows of props.
- **What counters them:** the cardboard kit (D72) and stencil titles; hand-made touches such as a slight tilt (the
  town's name chips are stuck on at about ±1.5°); uneven spacing where a hand would make it; plain words.
- **The 9 Dec item order stays.** There is no reference board. Undertale is only the developer's example that a
  playful look suits a game made for adults; it is not a UI reference.

### Rules that hold in every session

These are the developer's rules. The full list is in `CLAUDE.md`. That file is **not in Git**, so this short version is
here for agents that can't see it.

- **Asking first**
  - **Ask before building anything the developer didn't ask for.** Offer ideas as a list with effort, and build only
    what they approve. Ask when a request is unclear.
  - **Ask before installing anything** (a package, a registry, a Blender add-on, a tool). Name it, its source and its
    licence, and wait for a yes.
- **Commits**
  - **Never commit or push until the developer says so.**
  - No AI attribution in commit messages (no `Co-Authored-By` line).
  - Leave out of every commit, on purpose:
    - `Assets/Settings/UniversalRP.asset` and `Assets/Settings/UniversalRenderPipelineGlobalSettings.asset`;
    - the dynamic font atlases (`Assets/_Project/Art/Fonts/Archivo Bold SDF.asset`, `Archivo ExtraBold SDF.asset`,
      `Archivo Medium SDF.asset`, `SairaStencilOne SDF.asset`, and
      `Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset`);
    - `Archive/PlayerPrefsBackups/`.
- **How the work is paced**
  - **One feature per session.** When a feature is built, update the markdown files (the checklist below) and stop.
    The developer clears the chat between features.
  - **The developer tests the game themselves** and reports only problems: no report means it works. Don't drive long
    play-throughs. For a build, checking that it starts is enough.
- **Assets and scenes**
  - **Never delete an asset.** Archive it to `Archive/` at the project root, and move it with Unity or `git mv`, never
    by hand while the Editor is open. Scene objects that a decision removes may be deleted.
  - **Never edit `.unity`, `.prefab` or `.asset` files as text.** Use the Unity Editor, through Funplay MCP or
    Editor code.
  - **Editor-first.** Permanent content (scenes, UI, cameras, materials, text) is saved in scenes, prefabs or assets,
    and is visible in Edit Mode. Scripts reference objects through `[SerializeField]`. Only dynamic things are created
    at run time.
  - Every asset goes in its folder (`UNITY_ARCHITECTURE.md` §5). Downloads go in `Assets/ThirdParty/<Name>/` with
    their licence and a `SOURCE.md`. Blender source files go in `BlenderSource/`.
  - **Sounds and generated assets are made with ElevenLabs** (the developer, 12 Dec 2026: "For making an asset and
    sound, use elevenlab, remind me to add it to report"). Each time something made with ElevenLabs goes into the game,
    **remind the developer to add it to the report**, and add its `REPORT_CHANGES.md` row, its `ASSET_TRACKER.md` row
    and the ElevenLabs credit in the game's credits (free plan: non-commercial, credit required; section 0.0000000).
- **Text**
  - **All visible text goes through the string tables** in `Assets/_Project/Data/Localization/`, Malay and English.
    Code keys live in `TextKeys`.
  - Malay written by an AI is a draft for the developer to review.
- **Mechanics.** **Every new mechanic gets a tutorial lesson and a How to Play mention** (`GAME_SYSTEMS.md` §5.30).
  `ContentTests` fails while a mechanic has no lesson.
- **Evidence**
  - Never mark anything ✅, and never write test results or beta data, that weren't actually observed. Use ⚠️ for
    untested.
  - Beta data comes from the developer and the form only. Never estimate it.
- **Testing**
  - Back up PlayerPrefs before any Play test that may touch saved data, and restore it afterwards (`DEVELOPMENT_LOG.md`
    §A3, "Good to know").
  - Save the open scene before running the Edit Mode tests; an unsaved scene opens a blocking dialog.
- **Blender.** A live Blender session belongs to the developer. Run Blender in background mode from scripts.

### The documentation checklist after every change, fixes included

The developer, 3 Dec: update every markdown file "with the report in mind".

- **`DEVELOPMENT_LOG.md`:**
  - Project at a glance, with its Open threads;
  - §A3: Current status, the iteration list and the iteration entry (end the entry with a **Report.** line);
  - §A4: the script rows and details;
  - §A6: the decision row;
  - §A7: the storyboard trace;
  - §A8: assets;
  - §A9: ARCS;
  - §A10: defects and test counts;
  - §C2 and §C3;
  - the figure checklist.
- **`REPORT_CHANGES.md`:** a row for anything that changes what the report says or shows.
- **`GAME_SYSTEMS.md`:** the sections touched, §2 for new concepts, §15 for tests and §17 for the change log.
- **`ASSET_TRACKER.md`.**
- **This file**, and `CLAUDE.md` where it summarises the state.
- **Screenshots** seen in Play that are useful as report figures: save them in `Screenshot/`.

### The files, and how to read them

The two big logs are about 6,250 lines each. Read them by section: search the headings rather than reading them whole.

| File | What it is | What to read |
|---|---|---|
| `NextUpdate.md` (this file) | The hand-over | This block, then section 0.0000000 (the 9 Dec plan) and, for an F item, 0.000000. The other 0.x sections are records of 28 Nov – 4 Dec. Sections 1–7 are the 10–14 Nov hand-over, kept for the record. Section 8 is the renderer plan (B3–B7, the live levels) |
| `DEVELOPMENT_LOG.md` | Everything built, tested and decided; it feeds report Chapters 4–6 | Project at a glance at the top, then §A3 **Current status** (search `#### Current status`) and the latest iteration entry (Iteration 82). §A6 has the decisions (D1–D97, D106–D108), §B4 the beta observations, §C2 the limitations and §C3 the ideas awaiting approval |
| `GAME_SYSTEMS.md` | How each mechanic works: scripts, events, Inspector references, ✅/⚠️ status. It is the developer's beginner-friendly guide | The section of the feature you touch (search `^### 5\.`). §3.3 is the EventBus table, §10.6 how to build, §17 the change log |
| `REPORT_CHANGES.md` | Every place where the report must change (numbered rows up to U224; §10.19 the town name chips, §10.20 the bin names on paper and the Configuration window, §10.21 Play straight to the town, §10.22–10.25 items 4–7 of the plan, §10.27 the crumpled cardboard buttons, §10.26 Nano Banana 3 in the software table) | Open rows are ⬜. U95–U163 are written in report v15 (and so in v16.2, the current one) except the rows marked open with a reason; §10.17 (U164–U167) lists v15's own open points, §10.18 (U168–U169) what v16–v16.2 changed and left open |
| `ASSET_TRACKER.md` | Placeholders (`PH_` names) and the assets to replace | For art and sound work |
| `UNITY_ARCHITECTURE.md` | The code rules: Data (ScriptableObjects) / Model / View / Controller, an Installer per scene, `EventBus<T>`, `Services`, the folders | Before writing code |
| `CLAUDE.md` (not in Git) | The full rules and a summary of every decision | Claude Code reads it on its own; other agents can open it on this computer |
| `AGENTS.md` (in Git, added 5 Dec) | A short pointer for other AI tools (Codex, Cursor, Gemini…), which read it on their own: read this block first, plus the six rules most often broken | Keep it in step with this block when a rule or the reading order changes |
| `Gameplan/` | The 26 Nov brainstorm with the supervisor's critique, behind the beta scope (D77) | Background only |
| `GAME_UPDATE_*.md` | The supervisor's change requests | All applied; `2026-10-11` is a historical note, not a source |

The report itself is not in this project. It lives in the developer's CSP650 report folder on their Desktop ("CSP650
Chapter 1, 2 and 3 fix"), with its own log, `FYPMemoryLogV2.md`. Its section "Report v14: changes to make AFTER the
beta test" is the developer's to-do list for the report. The newest report is **`FYP Report v16.38.docx`** (23 Dec; covers
game v0.9.3). **For Chapter 4 start at `REPORT_CHANGES.md` §10.44, for Chapters 5 and 6 at §10.47**; the table at the
top of `DEVELOPMENT_LOG.md` says which part feeds which chapter. **No grammar errors may stay in it** (the developer, 22 Dec 2026; the older rule to keep about 270 slips is gone).

### Tools and traps

- **Writing for readers (16 Dec):** the developer's own skill **`/nobullshitwriting`**
  (`C:\Users\amiru\.claude\skills\nobullshitwriting\`, user level, not in this project) keeps AI narration ("Claude
  did…", "Gemini did the wiring…"), filler, hype and internal codes (D97, U221, iteration numbers) out of text meant for
  readers: the report, emails, captions, slides. It keeps the AI disclosures the developer chose to put in (the
  software table, the asset list) and works with `report-writing-mine-v2`; since 22 Dec the report's grammar must be correct.
  Not for these docs, the logs or memory, where tool names and codes belong.
- **Tools:**
  - **Unity** is driven through **Funplay MCP** (server `funplay-recreo`). The Editor must be open. If the server
    refuses the connection, Unity is closed or still loading: ask the developer.
  - **The Unity CLI** (`unity` 1.3.0 since 13 Dec, was 1.0.1; Unity's official command-line tool, `C:\Users\amiru\AppData\Local\Unity\bin\unity.exe`,
    on the PATH) reaches the open Editor since 13 Dec 2026 through **`com.unity.pipeline` 1.1.0** (Unity Terms of
    Service; installed with the developer's yes; its server on port 7800, Funplay's on 22704). The developer wants it
    **beside Funplay**, not instead: Funplay stays the main way to edit and inspect Unity; use the CLI from the shell
    for checks, e.g. `unity status` (is the Editor ready), `unity recompile --project-path "D:\Recreo\Recreo"` (compile
    errors, handy when Funplay's `prepare_editor` says "Request cancelled"), `unity test`. Add `--no-banner
    --non-interactive`. **Also a second MCP server since 13 Dec** (the developer: "register it as second", because
    Funplay "burn alot of token"): `unity-editor-mcp`, local scope (private, this project only, like `funplay-recreo`),
    command `unity.exe mcp --tool-groups --project-path D:\Recreo\Recreo` (one tool per command group; the Editor
    offers 37 groups). Remove it with `claude mcp remove unity-editor-mcp -s local`. Its tools appear in a session
    started after 13 Dec (or after `/mcp`). **Skills:** `unity-cli` (from the CLI) and `unity-pipeline` (from Unity's
    skills repository), installed with `unity skill install claude-code --local --skill unity-cli,unity-pipeline` into
    `.claude/skills/` (ignored by Git); the other 34 Unity skills were left out on purpose (each adds to every message's
    skill list). **Which to use:** the CLI / `unity-editor-mcp` for short checks (status, compile errors, tests, Play
    Mode on and off), since its answers are short (`unity status` is about 90 characters, Funplay's `get_editor_state`
    about 4,000); Funplay for scene, prefab and UI edits and the look checks. Never send one operation through both.
    The CLI was updated to 1.3.0 on 13 Dec with the developer's yes (`unity self-update --target 1.3.0`; undo with
    `unity self-update --rollback`) and the `unity-cli` skill reinstalled to match; later updates are installs, so ask
    first. A package change made from outside
    resolves only when Unity notices it: with the Editor in the background, call
    `UnityEditor.PackageManager.Client.Resolve()` (13 Dec).
  - **Blender: use Blender 5.2.5 LTS** (the developer, 6 Dec 2026: "There's new Blender 5.2, keep in mind we're going
    to use this now instead of 4.4").
    - **Where it is:** `D:\BLENDER 5.2.5\blender.exe`. The path has a space, so quote it in commands:
      `"D:/BLENDER 5.2.5/blender.exe" -b --factory-startup --python-exit-code 1 -P script.py -- …`.
    - **Strictly 5.2** (the developer, 6 Dec: "We are strictly going to use blender 5.2 now"). Never use the old
      4.4.3, which is still installed at `D:\BLENDER\`, not even to open an old file.
    - **The 4.4 files open in 5.2:** every `.blend` in the project (29: 15 in `BlenderSource/`, 14 in `Archive/`, all saved by 4.4) was opened in
      5.2.5 on 6 Dec 2026, headless and without saving: all 29 open without errors, with their objects, materials
      and pictures. The two archived copies of the menu diorama in `Archive/Dioramas_v3/` and `Archive/Dioramas_v4/`
      can't find their bin-logo pictures (paths broken when they were archived); the current
      `BlenderSource/Dioramas/Diorama_Menu.blend` finds all of its own. Not checked: how each file looks in 5.2's
      viewport and renders (EEVEE changed in 5.x). That doesn't affect the FBX files that Unity uses.
    - **The first save converts a file.** Opening a file doesn't change it, but the first save in 5.2 turns it into a
      5.2 file, and 4.4 may not open it again. Git keeps the 4.4 version of the tracked files.
    - **Live Blender:** the MCP server drives the developer's live Blender; use it only when they agree. The add-on
      file `blender_mcp.py` is already in 5.2's add-ons folder (`%APPDATA%\Blender Foundation\Blender\5.2\scripts\addons`).
      The developer enables it and presses *Connect* in 5.2, as before. Ask before installing or updating it.
    - **Headless runs:** everything else runs headless (`-b`) from scripts. The skills' `run_in_blender.py` only looks
      in Program Files, so give it the path for each command (`BLENDER_EXE="D:/BLENDER 5.2.5/blender.exe" python …`);
      don't set it for the whole system.
    - **Our scripts on 5.2:**
      - They were written for 4.4. A probe in 5.2.5 on 6 Dec found that the calls they use still work:
        `material.use_nodes` and `world.use_nodes` (deprecated, with a warning), `blend_method`, and the FBX export
        and glTF import.
      - The engine name `BLENDER_EEVEE_NEXT` is gone in 5.x, but `build_player.py` and `run_sky_island.py` already
        fall back to `BLENDER_EEVEE`.
      - `build_player.py` has run in full in 5.2.5 (6 Dec, Iteration 71): no errors, the QA report clean apart from
        the warnings v3 already had. ⚠️ The other build scripts (the dioramas, the sky island) have not yet: run one
        and check its QA report before relying on it.
      - The API changes from 4.x are listed in `.claude/skills/blender-core/references/api-changes-5x.md`.
      - Some script docstrings still say "Blender 4.4" or `D:/BLENDER/blender.exe`: `run_sky_island.py`,
        `bicycle_roadster.py`, `build_town_walk.py` and `recreo_kit.py`. The commands in `GAME_SYSTEMS.md` are
        up to date.
  - **Figma:** file "Recreo - UI mockup v1.8 (Copy)", key `DbXwJNShXhvWpHKIFiGp2E`.
  - **The shell:** Windows, Git Bash and PowerShell. Python is installed without Pillow (ask before installing it).
- **The Editor's build target is StandaloneWindows64.** Switch it to Android only for an Android build
  (`GAME_SYSTEMS.md` §10.6).
- **Harmless build messages:**
  - a shader error from the unused third-party NiloCat Toon Lit style;
  - NavMesh "Failed to create agent" warnings at start-up (Iteration 70).
- Git's LF/CRLF warnings are normal.
- **More traps:** section 0.2 (28 Nov) and section 5 (the older list).

### If you are not Claude Code: setting up another agent

Claude Code has things on this computer that other agents don't get on their own: `CLAUDE.md` (not in Git), its
memory folder, the skills in `.claude/skills/` and its MCP connections. Everything that matters from the first two is in
this block. The rest needs setting up once per agent:

- **Unity (needed for almost any game change).**
  - The project is driven only through **Funplay MCP**, a Unity package (`com.gamebooom.unity.mcp`, MIT) that runs an
    MCP server inside the open Editor.
  - **To connect a new agent,** the developer opens Unity → **Funplay → MCP Server**, picks the agent (Cursor, Codex,
    VS Code / Copilot, Windsurf, Antigravity / Gemini, Kiro and others) and clicks **Configure + Skills**. That writes
    the agent's MCP entry and installs Funplay's two skills, `unity-mcp-workflow` and `unity-ui-composition`, for that
    agent. Read both before working in Unity.
  - Check that the server answers with **this** project (Recreo, `D:\Recreo\Recreo`) before any change.
  - The connection only exists while the Editor is open.
- **Without the Unity connection,** an agent can still edit C# scripts and the docs. It can't:
  - change scenes, prefabs or `.asset` files (never as text);
  - run the Edit Mode tests;
  - build.

  Say so to the developer rather than working around it.
- **Blender.** Headless runs need only a shell (Tools above). Driving the developer's live Blender needs the Blender MCP
  server (`mcp-for-blender`) set up in the agent: ask the developer.
- **Figma** needs the agent's own Figma connection. The working file is in Tools above.
- **Skills.** Claude's skills in `.claude/skills/` (`blender-*`, `unity-*` and others; not in Git) are plain markdown
  (`SKILL.md` plus scripts) that any agent can read by path. For Blender work, read `blender-core` first, and
  `blender-asset-qa` before calling a model done.
- **Funplay's rules for `execute_code`** are in `CLAUDE.md`'s first block and in the `unity-mcp-workflow` skill:
  - snippets implement `IFunplayCommand` and register their changes for Undo;
  - follow-up calls carry `instanceId`s;
  - after edits, wait with `prepare_editor` / `get_task` until the Editor is ready, then check the console.

### Lessons learned (copied from Claude Code's memory on 6 Dec 2026)

These were kept only in Claude's private memory until now. **When a new lesson is learned, add it here too.**

**Writing the report**

- **What the developer dictates is final:** fix only grammar, misheard words and wrong facts, and list every change (23 Dec 2026). Don't sprinkle their favourite phrases everywhere; it looks copied. For an unclear paragraph, ask them to say it.

**Building a scene in the town**

- **Things made for one scene must be gone outside it** (the developer, 24 Dec 2026: "The bin is still in the environment when not talking to her"). Save them switched off, show them on a camera cut, and look at the town before and after the scene too.
- **Give a new Cinemachine camera a far clip of 600 m:** its default is 5,000 m, and the tutorial's sky island stands 1,000 m away in the same scene.

**Driving Unity through Funplay MCP**

- **Play Mode freezes at frame 1 when Unity is in the background.** In each Play session, set
  `Application.runInBackground = true` through `execute_code`. Don't change the project setting.
- **Simulated drags don't work:** a whole drag arrives in one frame, and an unfocused Editor ignores pointer events. Test
  a drop by calling `BinView.OnDrop(new PointerEventData(EventSystem.current){ pointerDrag = card })`.
- **Watching animations or taking a screenshot of a level:**
  - Slow `Time.timeScale` to 0.01–0.3, and set it back to 1 afterwards.
  - Items only last 6–10 s, so a slow round trip can let a level run out. Finishing a level unlocks achievements;
    restore them afterwards.
  - The Editor can't extract frames from a Game View recording.
- **Save the open scene before `open_scene`,** and before any `execute_code` that switches scenes. Unity's "Scene(s)
  Have Been Modified" dialog blocks every MCP call until someone closes it.
- **Load assets after `EditorSceneManager.OpenScene`, not before.** Opening a scene unloads unreferenced assets, so an
  asset loaded earlier becomes "fake null" and assigning it silently stores nothing. Read back every slot after saving.
- **A new `.cs` file can be left out of compilation.** After adding one, check that it is in the compiled assembly.
- **Never call `Camera.Render()` from `OnEnable` in Edit Mode.** URP breaks for the rest of the session ("Blitter is
  already initialized", black Game view). Delay it instead.
- **`execute_code` limits:**
  - a string literal that starts with a backslash is blocked (use char literals);
  - `File.WriteAllText` is blocked;
  - `delete_asset` is blocked (archive instead).
- **Prefab edits:** `PrefabUtility.LoadPrefabContents` → edit → `SaveAsPrefabAsset` → `UnloadPrefabContents`, then
  read back. Children of a prefab instance can't be reparented without unpacking it.
- **Layout groups only centre children that fit.** Make the group wide enough.
- **The developer may be using the Editor at the same time.** Before calling a changed value a bug, check whether they
  changed it, and leave their changes.
- **PlayerPrefs:**
  - Back up the Editor's prefs with `reg export "HKCU\Software\Unity\UnityEditor\DefaultCompany\Recreo"`. Run it in
    PowerShell: in Git Bash the path and `/y` get mangled and it fails with "Invalid syntax" (9 Dec).
  - Restore them with `PlayerPrefs.Set*` / `DeleteKey` and `Save()` in Edit Mode. Don't import the `.reg` while the
    Editor runs.
  - The built game keeps its prefs in `HKCU\Software\DefaultCompany\Recreo`.
  - The developer plays between sessions, so take a fresh backup each session and never restore an older one.
- **Funplay's Tool Exposure is "core" since 13 Dec 2026** (the developer set it, to save tokens; it was "full"): 40 of
  its 185 tools are exposed. Kept: `execute_code`, `prepare_editor`, `get_task`, the component and prefab setters
  (`set_component_property(ies)`, `set_prefab_property(ies)`), `capture_game_view`, `capture_scene_view`,
  `record_game_view`, `audit_ui`, `get_hierarchy`, `find_game_objects`, the input tools (`simulate_*`),
  `get_compilation_errors`, `get_console_logs`, `get_editor_state`, `execute_menu_item`. **Hidden, so use the Unity
  CLI instead** (`unity command <group> <name> --project-path "D:\Recreo\Recreo" --no-banner --non-interactive`):
  - Tests (`run_tests`, `get_test_job`): `test run --mode editor --filter Recreo.Tests.EditMode --filter-type
    Assembly`. It prints one line per test (about 68,000 characters for 431), so send it to a file
    (`--format ndjson | Out-File …`) and count the `status` values with a short Python script; never read it whole.
    431/431 passed this way on 13 Dec. `--save` saves open scenes first.
  - Play Mode (`enter_play_mode`, `exit_play_mode`): `editor.playmode start` / `stop` (start turns Run In Background
    on until Play ends).
  - Scenes (`open_scene`, `save_scene`, `list_dirty_scenes`): `scene open`, `scene save`, `scene list_open` (shows
    unsaved scenes); `editor status` also reports `sceneDirty`.
  Don't widen Funplay's exposure yourself; if a hidden tool is really needed, ask the developer.
- **`prepare_editor` can come back "Request cancelled"** when its own refresh reloads the scripts (twice on 9 Dec),
  and `get_task` then fails to find it. The work still happens: read `get_editor_state` (ready, not compiling) and
  `get_compilation_errors` instead of retrying.
- **A dynamic TextMeshPro font only holds the letters it has drawn** (10 Dec). Permanent Marker SDF held only the
  logo's letters, so new text in it can show squares in Edit Mode. Add the characters with
  `font.TryAddCharacters(UiKitTool.Characters, out _)`; `UiKitTool.Characters` is internal to the Editor assembly, so
  call it from an Editor tool, not from `execute_code`.
- **After a tool rebuilds a child of a prefab,** call `PrefabUtility.RemoveUnusedOverrides` on the scene copies, or
  their old overrides dangle (D92's `BinChipTool`).
- **A refresh that is cancelled mid-way can lose an import setting** set in the same call (10 Dec: the thin paper's
  Sprite settings). Read the import settings back after a reload.
- **Before deleting a scene object, search `Assets/_Project/Editor` for its name** (10 Dec, D93). `CreditsTool` and
  `TownTool` used the mode card (`ModePanel`) as a template to copy; deleting it would have broken them the next time
  they ran.
- **A TextMeshPro fallback font takes over bold text** (13 Dec, D96). For a letter in the Bold style, TMP looks for a
  bold face in the font's weight table, then in its fallbacks, and only then draws the font thicker. With Archivo
  Medium behind Patrick Hand, every bold line came out in Archivo Bold. Keep Patrick Hand's fallback list empty; after
  changing a fallback list call `font.ReadFontAssetDefinition()`, or TMP keeps the letters it already looked up.
- **Funplay drops the connection while Unity reloads after a script change** (16 Dec). `prepare_editor` and
  `execute_code` may answer "Request cancelled" or ECONNREFUSED: wait with `unity status` until it says ready, then
  read the result with `get_task` (`kind` + `request_key`). `EXECUTION_NOT_FOUND` means the call never started, so
  sending it again under a new key is safe; anything else that may have run is read back, never replayed.
- **`Debug.Log` from an editor tool run through `execute_code` does not come back** (16 Dec): neither the console
  read nor a `logMessageReceived` hook caught it. Have the tool return its report as a string (as
  `CrumpledCardboardTool.ApplyAll(true)` does) and log that through `ctx.Log`.
- **`ContentSizeFitter` enlarges UI to `1.5×` when given a `1.5×` Simple sprite** (18 Dec, Antigravity, defect 68): Unity
  computes `ContentSizeFitter`'s `PreferredSize` as `Max(LayoutGroup.preferredSize, Image.preferredSize)`. Swapping a
  small 64×69 tiled sprite (`Px_Cardboard`) for a 1.5× `Cb_Plate_863x253` (1294×380 px) blew up `MainMenuCanvas/TitlePlate`
  by 1.5× until `ContentSizeFitter` was set to `Unconstrained` and `sizeDelta` locked to `863 × 253`. Any `Cb_*` sprite
  must have `ContentSizeFitter` unconstrained (or owned by `CrumpledWidthPicker`).

**The shell and downloads**

- **Patching files:** shell heredocs break on `\"`, apostrophes and backslashes (Windows paths). Write patch scripts to
  a file and apply them with exact-match checks that stop on a mismatch.
- **The markdown files use CRLF line endings.** A Python patch that reads them with `io.open(p, encoding="utf-8")`
  gets `\n`; write them back with `newline="\r\n"`, or every line turns into LF (6 Dec).
- **`$PSScriptRoot` can be empty in a Windows PowerShell 5.1 script's `param()` defaults** (16 Dec): a default path
  built from it fell back to the drive's root (`D:\Assets\…`). Work the script's folder out in the body from
  `$MyInvocation.MyCommand.Path`, as `cut_d108_sheet.ps1` does, and check where files landed.
- **Downloads** were very slow until IPv4 was forced.
- **Licences:** accept only PD, CC0, CC BY or CC BY-SA, and record the credit (`DEVELOPMENT_LOG.md` §A8,
  `Assets/ThirdParty/<Name>/SOURCE.md`). Kenney and Poly Haven assets are CC0.

**3D assets: the developer's standard (8–28 Nov)**

- **Props must look like the real thing at a glance:**
  - detailed, higher-poly shapes;
  - every part joined to the next;
  - nothing floating, clipping or sunk into the ground;
  - no ruler-straight rows.
- **Check each prop before placing it.** Build it in a preview row away from the scene, look at it close up, and fix it
  first. Then place it with `dio.place_on_ground` (`BlenderSource/Dioramas/dio_kit.py`).
- **Before exporting,** run `dio.checks()` (the float, clash, z-fight, ground, floor and lean reports).
- **Triangle budgets:**
  - use `dio.LOD = 'low'` or `'far'` for props seen from afar;
  - a diorama should stay under about 350k triangles (the menu town under about 450k);
  - ask before going over.

**Checking a model in Blender (6 Dec, the player figure)**

- **Look in the live viewport, not only at the headless renders.** The live viewport (with the developer's OK) showed a
  dark shelf and a hidden ball under the figure's seat that the review renders had missed. Append the parts into a
  check collection (`PlayerCheck`) and use the MCP's `look` (angles mode, material shading) from many sides.
- **`look` clips close-ups:** closer than about 0.6 m, its near plane cuts into a head-sized object. Use 0.6 m for
  close-ups and about 0.95 m for whole-head views.
- **A flat face sags between its corners.** A shell whose corners sit at a distance d is closer than d in the middle of
  each face (by the cosine of half the angle the face spans). Push the corners out to make up for it, or what is
  underneath shows through.
- **A poked pyramid must point out from its base.** If its point lies on the inner side of the base, it folds through
  itself; check that in the script (`hair_shell()` stops the build).
- **An FBX brings a new child object in with its own material (URP Lit) on the Default layer.** When a model gains a
  new part, give it the scene's material and layer (here `DIO_Solid` and `Diorama3D`) and read them back.

**How the developer likes to work**

- **"Discuss first"** means no file changes until they agree.
- **When a look is turned down, say what you see wrong and agree the change before rebuilding.** The hair took five
  tries on 6 Dec; the one that worked came after the developer asked to discuss first and a short list of changes was
  agreed.
- **They watch their usage limit.** Skip Play Mode checks and screenshots unless asked. Run the Edit Mode tests and the
  console check, and mark the rest ⚠️.
- **Beginner-friendly how-to steps** go into `GAME_SYSTEMS.md`, not only into the chat.
- **Prefer a ready-made package to our own script** where one fits (as with Cinemachine and PrimeTween). Record its
  licence, and ask before installing it.
- **Friendly, hand-made looks are welcome; a generic "AI" look is not** (9 Dec, replacing the 23 Nov rule that the UI
  must look mature). The developer: "just because adult is grown-up, doesn't mean that they dislike font like this.
  For example, the game Undertale look childish but it's game made for adult." Patrick Hand replaces the plain text
  font; icons should look friendly, not like sharp vectors ("don't make it look too AI-ish"); the stock signposts were
  "the default AI way". Keep the cardboard kit (D72) and stencil titles.
- **The goal from 9 Dec: polish, and nothing that looks AI-made.** Every item ends with the look check (Start here →
  The look check): one Play screenshot judged against the list of AI tells and shown to the developer before the
  docs.
- **Check text contrast before agreeing a colour** (at least 3:1 for large text). On 9 Dec a darker shade of the
  button's own colour turned out unreadable on the green, blue and red buttons; a light tint was agreed instead.
- **Image assets come from the developer** (12 Dec): "If you need anything that need nano banana 3, ask me and I'll
  generate it in google flow, just give me the prompt. This is now and future asset." Give them a prompt, use a `PH_`
  stand-in until the picture arrives, and remind them to add it to the report as AI-generated. Nano Banana 3 can make
  transparent PNGs, so ask for one. So far (13 Dec) three images come from it: the D92 paper, the D95 pencil line and
  the D97 icon sheet (asked for on a white background, which is easier to cut than a fake "transparent" one); on 16 Dec a fourth, the D108 button sheet (grey on flat magenta #FF00FF, keyed off by `cut_d108_sheet.ps1`; a layout guide as picture 1 holds the proportions, which a text prompt alone missed by about 12 %). The
  developer watches their weekly usage: write the prompts, but generate nothing and plan no image work until they say
  (13 Dec: "not now, I wanna save my weekly usage"). For the cardboard UI (D108): one picture per size, never stretched.
  A `.webp` from Google Flow can be converted with Windows' image codecs (PresentationCore); Pillow is not installed.
- **Archivo is the "AI-looking" font** (12 Dec: "Strictly don't use this AI-looking font, it's a default way AI use").
  Use Permanent Marker for short hand-written text and Patrick Hand for body text (item 6). Since D97 (13 Dec) no
  text uses Archivo at all: the button words are Permanent Marker too.
- **A button under `Overlay/SceneFade` needs SceneFade's CanvasGroup Interactable**, or it ignores clicks (defect 64,
  the loading card).
- **Funplay `execute_code`:** the command's `Execute(ExecutionContext ctx)` must return `void`; `object` fails to
  compile (CS0738). After an editor script is edited, an `execute_code` call can be cancelled by the domain reload:
  read its task (`get_task`) or the result before running it again (13 Dec).
- **A child added to a prefab copy moves last when the base prefab is saved again** (13 Dec, defect 67): the icons
  added inside `UI_Button` copies jumped after the word when the kit saved `UI_Button`. Keep such an object last on
  purpose and use the layout's Reverse Arrangement; run *Apply the cardboard look* before *Icon buttons (D97)*.
- **`sed -i` in Git Bash turns the docs' CRLF into LF** (13 Dec): edit the markdown files with Python (`newline=''`),
  never `sed -i`; check with `file <name>` ("with CRLF line terminators").
- **PowerShell's `Select-Object -First` stops the whole script's pipeline** once it has its items (13 Dec, in
  `cut_icon_sheet.ps1`): collect into a variable first.
- **The report:** they copy `DEVELOPMENT_LOG.md` and `REPORT_CHANGES.md` into a Claude Desktop project where the report
  is written. The copies in this folder are the ones to edit.
- **Git:**
  - The repository is the private GitHub repository `SamsungS25ProMax/Recreo`, a backup of the project. The developer
    usually pushes themselves.
  - `.gitignore` keeps `.claude/`, `.funplay/`, `CLAUDE.md`, `.mcp.json`, `Builds/` and Unity's generated folders out.
  - Funplay's line in `Packages/manifest.json` is tracked on purpose (removing it disconnects the MCP).

---

## 0. The hand-over sections of 28 Nov – 9 Dec 2026 (0.0000000 is the current one; 0.000000 keeps the F1–F7 details; the others are kept for the record)

### 0.0 Where things stood at the end of 28 Nov (record)

- **Branch `renderer-universal`, last commit `7d6b6fd`** "Recreo v1.8: walkable town touch-up and spot landmarks (D78)",
  **committed and pushed** at the developer's request ("Commit this first", then "Push it for me"). Edit Mode tests
  **375/375**. Before it: `a6e2352` (Iteration 50, the walkable town). Fallback beta build: tag `v1.8-beta-fallback`.
- **Uncommitted on purpose** (leave them out of commits unless the developer says otherwise): `Assets/Settings/
  UniversalRP.asset`, `UniversalRenderPipelineGlobalSettings.asset` (Unity's own change from the Android switch) and the
  four TextMeshPro font assets in `Art/Fonts/` (dynamic glyph atlases that grow whenever new text is drawn).
- **Done today:** Iteration 50 (D76 walkable town, D77 beta scope), Iteration 51 (D78: the town's touch-up for the
  walking camera, border fog, grouped bins, completed paving, purepoly forest pack) and Iteration 52 (a landmark at each
  spot). Details: `DEVELOPMENT_LOG.md` Iterations 50–52, `GAME_SYSTEMS.md` §10.14 (the walkable town) and §17.
- **Waiting for the developer:** (1) their own play-test of the touched-up town (walk to both ends of the street, the
  path, a locked spot, each landmark, the House's sign); no report means it's fine; (2) **where the CC BY credit for
  "Free Low Poly Forest" by purepoly goes in the game** (there is no credits screen; Settings is one option; the exact
  credit text is in `Assets/ThirdParty/free-low-poly-forest/SOURCE.md`); (3) the 14 town strings' Malay drafts.
- **Next, in order** (updated late on 28 Nov: the bin lids are done as bins v4, see 0.0a): the week plan in 0.3 below from **B3 live levels**, contamination
  with the Results verdict, How to Play pages and 30/60 fps (D73), the night rooftop diorama if time allows, builds on
  Thursday 3 Dec, beta on Friday 4 Dec.
- **Next free decision number: D80** (D79 = bins v4 and the town's polish, Iterations 53–54).

### 0.0000000 9 Dec 2026: the plan for the next 15 items (current)

Agreed with the developer on 9 Dec 2026 in four rounds of numbered questions, each with a recommended answer (the
developer tried the ponytail, caveman and grill-me skills for it). **Item 1 was built on 9 Dec (Iteration 75); the
rest is not built yet.** Their requests that day,
in their words:

1. "I added Elevenlab as connected to generate ingame sound and music. I will subscribe if necessary."
2. "This credit menu font need to be changes to something nicer that match the game theme, the font "CREDITS" is fine
   though."
3. "The text inside the button need to be replaced into icon instead of just plain long text. Don't change the box
   font"
4. "Tutorial need more action than reading text, since some beta tester doesn't like reading too much."
5. ""RESET PROGRESS" and "CLEAR LEADERBOARD" feel too long, it need to be replaced with icon and shorten the button."
6. "The level sign is ugly and is the default AI way make level landmark."
7. "during journey gameplay, when I press "back" button, it would show the player standing still at town, that need to
   be fixed too."
8. "Challenge card need to be removed after clicking "Play" button. It would go straight to town, where challenge mode
   is accessible."
9. "after all this, I plan to change the town design, make it more interesting then the current one, level should also
   be placed appropriately. Still in isometric view though."

**Facts found while planning (9 Dec):**
- **ElevenLabs** is connected (the "Elevenlabs MCP" connector) on the **free plan**: 10,000 credits a month. Price
  estimates: a sound effect about 100 credits, a 60 s music track about 900. The free plan is for non-commercial use
  only, and the output must credit ElevenLabs where it is shared (Eleven Music's terms give the credit line "Eleven
  Music"; the sound effects terms don't say clearly, so credit them too). The FYP is non-commercial. The two price
  checks left two empty flows in the ElevenLabs account (nothing charged).
- **The town's Back** (`TownController.OnBack`) stops the figure and shows the main menu. The town rig and the figure
  stay visible behind every menu screen (`TownInstaller.OnDisable` hides only the path, ripples, fog and aids), so the
  figure stands still in the menu's view of the town.
- **Challenge:** the mode card's Challenge is open from the start; the town's Recycling Corner opens only once Level 3
  is finished (`TownRules.ForChallenge`). A Challenge started from the town already returns there
  (`route.ChallengeFromTown`).
- **Button text contrast** (the D72 colours): cream on green #2F6B3F 5.4:1, on blue #2F5F8A 5.7:1, on red #B23B2A
  5.0:1. A darker shade of the button's own colour stays under 3:1 even at 80 % darker (green 2.9, blue 2.8, red 3.1).
  A light tint (cream mixed with 25 % of the colour) passes: green #C4CBB0 3.8:1, blue #C4C8C3 4.0:1, red #E5BFAB
  3.5:1. On kraft #DFC497, kraft 70 % darker (#433B2D) gives 6.6:1.
- **Fonts in the scenes and prefabs** (16 files): Archivo Medium about 100 texts, Bold about 18, ExtraBold (the button
  labels) about 30, Saira Stencil One about 15 (counted from font references, halved, since each text also references
  its material).
- **The player figure has bones since 22 Dec (D121):** `CharacterWalkMotion` plays its clips Run, Stand and Idle; before
  that it swung separate arms and legs in code.
- **`DioramaConfig` → Dioramas** (on/off) is a developer switch from D66, when the old pictures were the fallback;
  players can't reach it. **Web And Android Use PC Look is on**, so Android draws the dioramas at the PC preset (1440
  px, 10 draws a second, bloom, shadows, 4× anti-aliasing): a lead for F1.
- **The levels' settings** (D66): Level 1 a university campus, Level 2 a home kitchen, Level 3 a gotong-royong in a
  taman. The town today is one shophouse street with Campus Bus Stop, The House, Community Yard and the Recycling
  Corner.

**The items.** The decision numbers are reserved in this order. Each item's remaining questions are asked when its
session starts. ⬜ = not built; 🧪 = built, waiting for the developer's test; mark each ✅ here once the developer has tested it.

1. ✅ **D91, the town name chips** (request 6; **built 9 Dec 2026, Iteration 75; accepted by the developer on 10 Dec ("That will do for now")**). No 3D sign. Each spot gets a kraft chip on the town screen with a level
   badge (1, 2, 3, C) and the place's name in the game's language; a lock icon while locked, its stars once done;
   tapping the chip walks the player there. The signposts go from the scene (the FBX part stays); the "!" stays over
   the next spot. One chip that follows a point of the 3D scene on screen, reused by item 2. Shown only on the town
   screen. (Options were a cardboard-styled signpost, names on the landmarks, or chips; the developer: "Let's try C
   first.")
   **Agreed on 9 Dec 2026** (the item's four questions, each with the recommended answer): a chip whose spot is off
   screen hides with it (no arrow at the screen's edge); the Challenge chip shows a trophy and the best score once
   played (stars for the levels); the "!" shows only over the next spot, the path's target (before: over every open
   spot not yet clean); the hint names the chips ("Tap the street to walk. Tap a place's name to go there."). Then,
   from the questions on the anti-AI goal: the chips in the current kit (kraft card, green stencil badge, Archivo
   Bold, the Px icons; items 6 and 7 restyle them) with a hand-stuck tilt of about ±1.5° each. **Built:**
   `DEVELOPMENT_LOG.md` Iteration 75, `GAME_SYSTEMS.md` §10.14 *Name chips*. The look check:
   `Screenshot/D91_TownNameChips_Play.png`. **Changed by D92 (10 Dec):** torn paper with the name only, no badge or
   lock, and no chip on a locked spot.
2. 🧪 **D92, F5: the bin names on paper** (built 10 Dec 2026, Iteration 76; the look accepted). First planned as the
   same chip under each play-field bin (0.000000, F5).
   **Agreed on 10 Dec 2026** (three questions, each with the recommended answer): the bins run off the bottom of the
   screen, so there is no room under them; the chip is stuck **just under the lid**, across the plain band between the
   lid and the printed label (it covers almost nothing, stays clear of a phone's bottom gesture bar and moves with the
   bin); it shows the **name only** (the bin's name in the game's language in dark ink on the kraft card, no badge: the
   bin gives the colour); each chip is stuck on at a **slight tilt** (about ±1.5°), like the town's chips. The 3D label
   stays as it is (English, as on real bins).
   **The first build was turned down (10 Dec):** the kraft chip "look ugly like this and not intuitive, people won't
   read that". The developer gave two pictures of crumpled paper made with Nano Banana 3 in Google Flow (an AI image tool): "Let's just stick to this
   one, but can you replace the UI for the bin label with this? Add an option to toggle it off in setting." and "also
   replace the UI for showing the level with this too. Remove the numbering in town UI and the lock symbol. UI only
   appear once level is available." **Agreed on 10 Dec 2026** (five questions, all with the recommended answer): one
   torn strip, the same size on all four bins, the name shrinking to fit; Permanent Marker in dark ink; no shadow or
   outline, the slight tilt kept; a Settings switch **Bin names** ("Nama tong", a Malay draft) beside Reduce
   animations, on by default, saved on the device, kept by Reset progress, on the main menu's Settings only (not the
   pause card); the pictures are AI-generated, accepted as AI art. The first strip covered the lid and the printed label
   ("Use the thinner version"), so the bins use a thin cut (`Art/UI/Paper_Strip_Thin.png`; the town uses
   `Paper_Strip.png`). **Built:** `DEVELOPMENT_LOG.md` Iteration 76, `GAME_SYSTEMS.md` §5.9 *The bin names on paper*,
   §9 and §10.14 *Name chips*. The look check: `Screenshot/D92_PaperChips_Bins_Play.png`,
   `D92_PaperChips_Town_Play.png`, `D92_Settings_BinNames_Play.png` (before: `D92_BinNameChips_Play.png`); the one tell
   left is that the four strips are the same crumple (a possible extra, not asked for). Accepted: "Looks good". Then the
   developer found the Settings checkboxes misaligned (defect 62); each is now centred over its button
   (`D92_Settings_Centred_Play_EN.png`, `_MS.png`): "After fixing this, other stuff look ok to me."
3. 🧪 **D93, Play goes straight to the town** (request 8; built 10 Dec 2026, Iteration 77; the look accepted). Play opens the walkable town; the very first Play opens the
   sky island tutorial, as the first Journey does now. The mode card is deleted from the scene and its code removed.
   The Recycling Corner stays locked until Level 3 is finished. Once Level 3 is finished, the main menu shows
   **Journey** and **Challenge** side by side (Challenge goes straight into Challenge and back to the menu), each with
   an icon and a short word; before that, one icon-only Play. New work assumes the dioramas are on (the developer, on
   the dioramas switch: "Why should we switch off the Diorama?"); the switch is left as it is.
   **Agreed on 10 Dec 2026** (three questions): Journey and Challenge are **two half tiles**, each 270 × 150 with the
   icon above the short word, together 560 wide like How to Play under them (recommended); **Journey green, Challenge
   kraft** (the developer's pick over both green; Challenge reads as the second choice, as the old mode card's kraft);
   the kit's existing icons for now, **the play triangle** for Play and Journey and **the trophy** for Challenge
   (recommended; item 7 redraws them). Not asked, taken from item 7's choice: the icon-only Play shows its name as a
   hover tooltip, like the icon row.
   **Built:** `DEVELOPMENT_LOG.md` Iteration 77, `GAME_SYSTEMS.md` §10.19 *Play, Journey and Challenge*. The look check:
   `Screenshot/D93_MainMenu_PlayIcon_Play.png` and `D93_MainMenu_JourneyChallenge_Play.png` (the tiles switched on
   from code); the tells left are the kit's sharp line icons (item 7 redraws them) and the two tiles mirroring each
   other (a slight tilt is a possible extra, not asked for). The first build's "CHALLENGE" reached the tile's cut line
   (defect 63), fixed before the check. Accepted: "Looks good". Since D93 Challenge can't be played before Level 3 is
   finished (the old card offered it from the start). Not seen in Play: the very first Play opening the sky island,
   the Challenge tile's round trip, Malay, a phone.
4. 🧪 **D94, F2: the skill check's warning sound and the pace** (0.000000, F2). The warning sound is made with
   ElevenLabs (one sound, about 100 credits). Still to settle: whether "too fast" meant the levels or only the skill
   check.
   **Answered on 12 Dec 2026:** the whole level ("The whole level feel too fast"). So the item is both parts: the
   heads-up before every skill check round, and slower levels (how often items appear, how long they stay, the timer),
   tuned with the developer in the Configuration window. The rest of the item's questions are asked when it starts.
   **Agreed on 12 Dec 2026** (four questions): the heads-up before **every** round (a short warning sound, the ring
   flashes, then 0.6 s before the needle moves; recommended); the **gentle** pace for Levels 1–3 (items stay 10→13 s,
   8→11 s, 6→9 s; new items 1.5 s apart, from 0.8 / 0.7 / 0.6 s; clocks +15 s, 60 / 75 / 95 s; the same number on
   screen; recommended); the needle **a little slower** (one turn 1.6→2.0 s in round 1, 0.8→1.1 s in round 5, the
   zones unchanged; recommended); and **Challenge a slower start** too (items stay 11 s, from 9 s, and come 1.2 s apart,
   from 0.7 s, then speed up as before; the developer's pick over levels only). Nano Banana is not used (12 Dec).
   **Built 12 Dec 2026 (Iteration 78) and accepted ("Feels right").** The sound made with ElevenLabs (`eleven_text_to_sound_v3`, one take, 17
   credits; the developer asked for "a satisfying sound that match my game theme, kinda like dead by daylight vibe"):
   `Audio/SFX/ElevenLabs/SFX_SkillWarning.mp3`, 0.65 s. **Shortened the same day** after the developer's look: "Shorten
   the heads-up between round, it took too long": the heads-up 0.6 → 0.3 s with one blink, the gap 0.4 → 0.2 s (0.5 s
   between rounds instead of 1.0 s). Look check: `Screenshot/D94_SkillCheck_HeadsUp_Play.png` (taken at 0.6 s); no new AI
   tell. Docs: `DEVELOPMENT_LOG.md` Iteration 78, `GAME_SYSTEMS.md` §5.20 *The heads-up before each round*,
   `REPORT_CHANGES.md` §10.22 (U193–U200), `ASSET_TRACKER.md` AU-08. **The developer adds ElevenLabs to the report**
   (U196). Not heard by Claude: the sound in the game; not seen: a whole level at the new pace, Challenge, a full bin.
5. ✅ **D95, F3: the loading card** (0.000000, F3).
   **Agreed on 12 Dec 2026** (four questions): **tap to start** (the card stays at least 2 s, then "Ketik untuk mula /
   Tap to start"; the 3-2-1 follows the tap; recommended); shown on **every move asked about**: the town into Levels
   1–3 and Challenge, the sky island's Go inside into the practice room, the main menu's Challenge tile, and back to
   the town (a level's To Town, Challenge's Menu from the town, the practice room's door); the card says **only the
   level's number and the place's name** as on the town's paper chips, nothing under them (the developer: "Nothing.
   Keep it simple"); behind it the **plain dark screen** of the fade (recommended).
   **Built on 12 Dec 2026 (Iteration 79), accepted ("Looks good").** The card says the place's name only (no
   number), in Permanent Marker on the D92 torn paper; "Tap to start" in Permanent Marker too (Archivo turned down:
   "Strictly don't use this AI-looking font"). After the first look the cardboard plate was removed ("Just the paper
   UI") and cards were added for Play → the town and Play / How to Play → the tutorial; after the second the tape bar
   became a pencil line ("the loading bar feel too generic"), and the main menu's hover labels became Patrick Hand,
   smaller, fitted to their word, with none on Play (**D107**, outside the plan). The pencil line's picture is a
   stand-in, `PH_PencilScribble`, until the developer's Nano Banana 3 picture from Google Flow. Built by Recreo →
   Tools → UI kit → Loading card (Systems prefab) and → Main menu: hover labels. Docs: `DEVELOPMENT_LOG.md` Iteration
   79, `GAME_SYSTEMS.md` §3.4 and §10.20, `REPORT_CHANGES.md` §10.23 (U201–U208). Not seen: a first Play on a fresh
   save, dioramas off, Malay, Space / Enter, a phone.
6. 🧪 **D96, Patrick Hand everywhere** (request 2). **Already in the project since 12 Dec (D107):** `Assets/ThirdParty/PatrickHand/` (with `OFL.txt`, `SOURCE.md`), `Art/Fonts/PatrickHand SDF.asset`, `UiKitTool.HandFont` / `HandFontTtf`, used by the main menu's hover labels; no download needed. Already credited (`credits.fonts.body`, `CreditsTool`, 12 Dec). Patrick Hand (Patrick Wagesreiter, Google Fonts, SIL OFL 1.1)
   replaces Archivo Medium and Bold in every text: body text, descriptions, How to Play, the Recycling Guide's cards,
   the HUD and the credits' body ("replaced the AI looking front with Patrick Hand, not just in credit menu"). Not
   changed: the button labels (Archivo ExtraBold capitals; "Don't change the box font") and the titles (Saira Stencil
   One; "the font "CREDITS" is fine though"). The credits' headings become Permanent Marker. Why a handwritten font:
   "just because adult is grown-up, doesn't mean that they dislike font like this. For example, the game Undertale
   look childish but it's game made for adult." Ask before downloading the font (name, source, licence); put it in
   `Assets/ThirdParty/PatrickHand/` with its OFL.txt and a SOURCE.md, and add it to the credits. Check every screen in
   Malay and English.
   **Agreed on 13 Dec 2026** (three questions): every swapped text **15 % bigger, with tighter line spacing** so
   paragraphs keep about the same height (recommended; at the same size Patrick Hand's small letters are about 11 %
   shorter and 25 % narrower than Archivo's, and its lines about 24 % taller); **bold text becomes thickened Patrick
   Hand** (TextMeshPro's drawn bold, one font; recommended); the Results' mistake row uses **a colon** ("Botol: Kaca")
   instead of "→", which Patrick Hand lacks (the developer's pick over borrowing the arrow from Archivo); Archivo
   Medium was first added as Patrick Hand's fallback, for letters a player types in a nickname, then **removed**: it
   drew every bold line in Archivo Bold (defect 65). Not asked, the usual
   way: the HUD's timer, score and countdowns get even-width digits (Patrick Hand's digits are 363–495 units wide, so
   a centred timer would shift every second); every Archivo Medium and Bold text changes, including the two button
   labels set in them (the practice room door's sign "Ke Bandar", the town card's enter button); only the Archivo
   ExtraBold button labels stay. **Facts (13 Dec, read from the files):** 101 texts in Archivo Medium and 20 in
   Archivo Bold, in 4 scenes and 13 prefabs (including `Systems`); Patrick Hand has every character of both string
   tables except "→" (U+2192, only in `results.mistakeRow`).
   **Built on 13 Dec 2026 (Iteration 80), accepted ("Looks good").** Recreo → Tools → UI kit → Body text in Patrick
   Hand (D96) (`BodyFontTool`) changed the 121 texts and the nickname field; the other builders follow it. After the
   look check three labels were moved (the HUD's setting name under the Level chip, the Achievements' two lines and
   the Leaderboard's subtitle under their title plates; defect 66). Docs: `DEVELOPMENT_LOG.md` Iteration 80,
   `GAME_SYSTEMS.md` §10.21, `REPORT_CHANGES.md` §10.24 (U209–U214). Not seen: the Results with mistakes, How to
   Play, the nickname panel, the town card, the door sign, a phone. Open: the credits' Permanent Marker line (§C3).
7. ✅ **D97, icon buttons** (requests 3 and 5). An icon and one short word, and shorter buttons, on: the Settings
   screen (Reset progress, Clear leaderboard), the pause card (Resume, Restart, Settings, End Game), the pause card's
   settings (Back), the Results card (Retry Level, To Town and the rest) and the How to Play screen. The main menu's
   Play and How to Play become **icon only** (the play triangle, the "?"), with the icon row's hover tooltip on
   Windows. Not changed: the language buttons (a language has no fair icon), the Yes / Cancel buttons of the
   confirmation cards, the cardboard boxes and the stencil title plates. **Label colour:** a light tint of the
   button's colour on green, blue and red (#C4CBB0, #C4C8C3, #E5BFAB), dark kraft #433B2D on kraft. The developer had
   asked for "the button colour but darker slightly", which can't be read on green, blue or red (the facts above);
   they agreed the tint. **All 20 icons** (the 16 `Px_Icon*` and four new ones: a circular arrow for Restart and
   Retry, a door for End Game, a house for To Town, a bin for Reset and Clear) are redrawn **hand-drawn and
   friendly**, like the bin labels' Marker Sticker icons (D88), in Figma on the kit's 24-unit grid: "I don't like
   sharp vector icon, it should look friendly", "don't make it look too AI-ish". The short words are Malay drafts
   written at build time.
   **Agreed on 13 Dec 2026 (four questions):** the icons from one Nano Banana 3 sheet the developer makes from Claude's
   prompt (not Figma); "Kemajuan / Progress" and "Skor / Scores" for Reset and Clear; the label tint on every button;
   one width per group. Play stays as D93/D107 made it (the triangle, no hover label); How to Play gets the "?" and a
   hover label.
   **Built on 13 Dec 2026 (Iteration 81), accepted ("Looks good").** 20 icons cut from the sheet (14 redrawn, 6 new;
   the D72 icons archived); `IconButtonTool` (Recreo → Tools → UI kit → Icon buttons (D97)). **The look check's first
   round was turned down:** "can we replace it with a hand-drawn font?" (every button word is now Permanent Marker as
   written, sample B) and "remove the black ui, it doesn't look nice" (the town chips' stars dark gold on the paper,
   sample F); the stencil titles kept. Defect 67: icons added inside `UI_Button` copies move after the word when
   `UI_Button` is saved again; the rows use Reverse Arrangement. Docs: `DEVELOPMENT_LOG.md` Iteration 81,
   `GAME_SYSTEMS.md` §10.22, `REPORT_CHANGES.md` §10.25 (U215–U220). Not seen: Malay on the buttons, the Results card,
   How to Play's Tutorial button, a phone.
   **Next (the developer, 13 Dec), before item 8:** the cardboard UI made with Nano Banana 3 (D108), one picture per
   size, in a later session ("not now, I wanna save my weekly usage"). Agreed on 16 Dec 2026: neutral grey pictures
   tinted in Unity, small pieces on five sheets and each big card alone (13 images), no dashed cut line, every
   cardboard and paper piece in scope; prompts in `ArtSource/UI/D108_Cardboard_Prompts.md`; sheet A first.
   ✅ **Part 1 built on 16 Dec 2026 (Iteration 82): the buttons**, from sheet A take 2 ("Retake sheet A", "Use take
   2", "Wire buttons first"); accepted ("Looks good").
   ✅ **Part 2 built on 18 Dec 2026 in Antigravity (Iteration 83): sheets B–E and cards 1–8** (12 Nano Banana images,
   32 cut sprites, `CrumpledWidthPicker` for title plates, hover tooltips and town hint bar, `GuideCardView` /
   `LeaderboardRowView` tints; defect 68 logo plate size fixed); 433/433 tests; accepted on 18 Dec. Note:
   `D108_Card_Report.jpg` (`Cb_Card_540x940`) keeps a faint inner line from take 1 (quota 429 on retry).
8. ✅ **D98, F6: item names, reasons and the source check** (0.000000, F6) — **built on 18 Dec 2026 in Antigravity (Iteration 87, paired with D112 UI polish & Challenge-only multi-player nickname flow); accepted.** Enlarged `UI_ItemCard/Bubble` (`360 × 74`, `22–34 pt`, `2.2 s` tap hold), added short sorting reasons inside dark `FloatPill` on tricky correct sorts and first wrong drop (`GuideMessage.WithReason`), and added Malaysian SWCorp / KPKT (Act 672) source notes to `aluminium_tray`, `plastic_cutlery`, `styrofoam_box`, and `paper_coffee_cup` (keeping `plastic_cutlery` → General Waste and `aluminium_tray` → Plastic & Metal; 3D model changes deferred to item 10 / F4). Paired with D112: Nano Banana 3 `Cb_ResultsSlip` (2-column score table) and padded comic-ink `Cb_StarFilled` / `Cb_StarEmpty` (fixing clipped tips), Town Spot Card redesign (`SpotStars` + taped paper slip + green CTA), cardboard `MultiplierChip` (`×{0} ({1})`), widened/lifted `FloatPill`, centered `[Space] or tap` in `UI_SkillCheckPanel`, cleaned `UI_NicknamePanel`, and Challenge-only multi-player nickname prompt (`LeaderboardModel.CanEnter`). 442/442 Edit Mode tests; 0 console errors; docs updated (`DEVELOPMENT_LOG.md` Iteration 87, `GAME_SYSTEMS.md` §10.27, `REPORT_CHANGES.md` §10.32 U237–U240, `ASSET_TRACKER.md` 2D-47).
9. ✅ **D99, the gameplay audio update** (request 1; `DEVELOPMENT_LOG.md` §C3, 4 Dec) — **built on 18 Dec 2026 in Antigravity (Iteration 88); accepted.** Upgraded ElevenLabs to Starter paid plan and replaced all Kenney SFX and MintoDog music (archived in `Archive/2026-12-18_audio_kenney_mintodog/`) with 33 gameplay/UI/footstep SFX (`SFX_*.mp3`), Town daytime ambience (`AMB_TownDay.mp3`), and 5 bespoke 60 s per-level indie soundtracks (`MUS_MenuTown`, `MUS_Level1_Campus`, `MUS_Level2_Kitchen`, `MUS_Level3_GotongRoyong`, `MUS_Challenge`, `music_v2` + `composition_plan`, gradual beat intros, `-15 LUFS`, Streaming/Vorbis 0.7; discarded v2 `MUS_Gameplay.mp3` archived in `Archive/2026-12-18_audio_v2_gym_discards/`). Wired per-level music via `LevelStarted` + `AudioConfig.MusicForLevel`, Valorant-style ascending pitch on Skill Check hits (`PitchedSfxSource`), smooth Pause low-pass muffle (`MusicSource` + `AudioLowPassFilter`), quiet loading cards & Sky Island (`ISceneLoader.IsTransitioning`), `3-2-1-GO!` music drop, `ScoreFlyView` star-to-score animation + synchronized Score text, updated Credits (`ElevenLabs`, `Nano Banana 3`), 4 PhysX convex hull proxies, and 8 playtest video bug fixes. Developer audio preferences & reusable ElevenLabs prompt recipe recorded in `Audio/SFX/ElevenLabs/SOURCE.md`. 442/442 Edit Mode tests; 0 console errors/warnings; docs updated (`DEVELOPMENT_LOG.md` Iteration 88, `GAME_SYSTEMS.md` §10.28, `REPORT_CHANGES.md` §10.33 U241–U244, `ASSET_TRACKER.md` AU-09–AU-11).
10. ⬜ **D100, F4: the glass, plastic and metal looks** (0.000000, F4).
11. ⬜ **D101, the tutorial with less reading** (request 4). Each lesson keeps one instruction line of at most 12 words,
    with a **picture demo** in the bubble: the item's picture, a hand gesture (drag, tap or hold) and its target (a
    bin or a button), animated by one reusable view built in Edit Mode, each lesson's demo set by data. The full
    explanations move to How to Play. Lesson 7 (Points), the only one that is read and closed with Next, becomes an
    action: sort the item right first time, and the bin's "+10" teaches the rest. After F6, which may change lesson 2.
    Malay drafts for the developer.
12. ⬜ **D102, the town redesign** (request 9). Still the fixed isometric camera. A **loop road with districts**; a
    district still locked is closed by a road-works barrier ("Jalan Ditutup") that opens when its level unlocks.
    Places by the levels' settings: Level 1 a **campus gate** with a guard post and a bus stop; Level 2 a **terrace
    house** (rumah teres) in a taman; Level 3 the **taman's playground and field** (the gotong-royong); Challenge a
    **recycling centre** (Pusat Kitar Semula) in the town centre. **New buildings:** the campus gate, terrace houses,
    the recycling centre, a **modern café** in place of the kopitiam ("I want the kopitiam to be replaced with proper
    cafe", "I want my cafe exterior to be more modern"), and a rebuilt shophouse row as the old town centre. Kept: the
    small props (bins v4, litter piles, trees and grass, the bicycle, street furniture). More interesting: a monsoon
    drain with a small bridge, and height changes (steps, a raised field). **One town everywhere:** it also replaces the
    main menu's backdrop and the four menu screens' camera spots (the main menu's close-up is item 14). More triangles
    are allowed ("It can have more triangles, but we need to optimise the android version"), so it is built for Android
    from the start: merged meshes, shared materials, simpler versions far away (LODs). **Four stages, each approved by
    the developer:** (1) a top-down plan in Figma (the places, the roads, the camera's view; the developer may add
    reference pictures); (2) a grey box in Blender 5.2, seen from the game's camera; (3) the detail; (4) Unity: the
    NavMesh, the spots, the camera shots, the tests.
13. ⬜ **D103, animals, townsfolk and the campus bus.** Two stray cats (one asleep; one walking slowly that looks at the
    player as they pass), a flock of mynahs that hop and fly off when the player comes near, two or three idle
    townsfolk made from the player model, and a campus bus driving round the loop. No biawak. Imported models are
    allowed "if it look better" (ask first: name, source, licence).
14. ⬜ **D104, the main menu close-up.** The main menu shows a close-up of the **player figure sitting at the modern
    café's terrace, idling, with a cat in the frame**, the town blurred behind (depth of field), like the developer's
    reference picture (a game's main menu with a dark see-through panel on the left holding the logo and the buttons,
    and a close-up 3D scene on the right). The menu moves into a **left column** (the logo at the top, Play below, the
    icon row at the bottom) on a **black panel at about 50 %** ("a slightly low opacity black background"; tuned on
    screenshots). The figure gets a **Unity Humanoid rig** in Blender 5.2 (its parts are separate, so each follows its
    bone without weight painting) and an Animator with **standing idle, walking and sitting idle clips that the
    developer will supply** ("Let me give you the animation from internet. Just remind me when the time comes for
    adding this feature"): **remind them when this item starts**, and check each clip's licence. The walking clip
    replaces the code walk (`CharacterWalkMotion`). A detail pass on the figure's face and hands, which the close-up
    shows. This item also settles request 7: the figure idles from then on (the developer chose an idle animation over
    hiding the figure); no temporary fix before it.
15. 🧪 (built 22 Dec, Iteration 93) **D105, F1: Android performance** (0.000000, F1). A **Graphics quality** setting (Low / Medium / High) "so
    low-range phone can still enjoy it", the 60 fps switch, and optimisation. Target: a steady 30 fps on a mid-range
    phone (Poco F6 class) at Medium, 60 fps on the S25 at High. Last, measured on the finished town. Still to settle:
    whether the developer can borrow a mid-range phone.

### 0.000000 4 Dec 2026 (evening): after the beta, the list for the next update (the F1–F7 details; since 9 Dec the order is in 0.0000000)

- **Committed and pushed (4 Dec, evening):** Iterations 61–70 as **`8296440`** "Recreo v0.8: beta build (credits, menu logo, tap ripple, cursors D82-D85; version renumber D87; bin labels D88; batch contamination and collection report D89; tutorial sky island and player figure v3 D86)" on `renderer-universal`
  (the developer: "First let's commit and push v0.8 to github"). Left out on purpose, as before: the two URP settings
  files (`Assets/Settings/UniversalRP.asset`, `UniversalRenderPipelineGlobalSettings.asset`) and the dynamic font
  atlases (Archivo Bold / ExtraBold / Medium, Saira Stencil One, LiberationSans). The new Permanent Marker atlas and the
  version label's outline material went in (the logo and the label need them). Not committed either:
  `Archive/PlayerPrefsBackups/` (the developer's saved progress, kept on this computer only, never tracked).
- **The developer's order (4 Dec, after the beta):** commit and push v0.8 (done) → `REPORT_CHANGES.md` for the report →
  the beta feedback and the tweaks it needs. Then: "Put the feedback and tweak needed along with the rest of the list
  for next update."
- **The list for the next update** (since 9 Dec the order and the agreed choices are in 0.0000000; the F items'
  notes below still hold). One feature per session, as since 2 Dec (build it, update the markdown files,
  stop). The developer picks the order; ask before starting.
  1. **Beta feedback: fixes and tweaks.** **Order (the developer, 6 Dec: "We'll fix smaller stuff first before the big
     stuff that require alot of work"):** F7 → F5 → F2 → F3 → F6 → F4 → F1, one per session (Start here → The next
     task). Given by the developer on the evening of 4 Dec, **from memory** (nothing was
     written down at the beta; they will add anything else they remember). **Nothing below is built or approved yet:**
     the developer starts on it on 5 Dec, one item per session, in the order they pick. Each item has the testers'
     point (the developer's words), what the project shows now, a proposal, its effort and what to settle first. Log a
     design change as a new decision (from D90) and a bug as a defect (§A10). The beta notes themselves are in
     `DEVELOPMENT_LOG.md` §B4. **The developer's plan (4 Dec, evening): brainstorm and propose a fix for every item
     together in a fresh session (after `/clear`), before building anything.** The proposals below are first drafts for
     that talk, written from a quick look at the code; offer alternatives, efforts and questions, and let the developer
     choose.
     - **F1. Lag on Android (performance), and a 60 fps setting.** "android user said that their game is lagging
       despite the game only locked to 30 fps, I tried on my Samsung S25, it ran fine, but user who use midrange phone
       and flagship killer phone like Poco F6 lagged. We should add 60fps toggle in setting too. We need to find out
       what's causing this lag, perhaps bad optimisation?"
       *Now:* no script sets `Application.targetFrameRate`, so Android runs at its default of 30 fps. All quality
       levels use the one `Assets/Settings/UniversalRP.asset` (Android's default level is 2): render scale **1** (the
       phone's full resolution, above 1080p on many recent phones), HDR on, MSAA off, main-light shadows 2048 px up to
       50 m. On top come the live dioramas (D66: the town and the island drawn live with toon shading, bloom and
       tilt-shift), the Pixel Cel / ink effects and the sky island's 400k triangles (its Android cost never measured,
       Iteration 69). A guess to check, not a finding: the phone's graphics chip is the bottleneck (too many pixels,
       each drawn with heavy effects), not the code.
       *Proposal:* (a) **measure first**: a development build on the S25 with the Unity Profiler over USB, to find the
       graphics time per frame in the town, the island, a level and the menu (how close the S25 is to its limit says
       where a weaker phone runs out), plus a small frame-time counter that a tester with a mid-range phone can read
       out; (b) a **Graphics quality** setting (Low / Medium / High) in Settings: Low = render scale about 0.7, no
       bloom or tilt-shift, no shadows, the live diorama drawn less often; the first start picks a default from the
       device; (c) the **60 fps** switch in Settings (D73, planned in the beta scope, D77), off by default on phones,
       noting that 60 fps needs twice the work per second. *Effort:* (a) half a day, with the developer's phone on USB;
       (b) about a day; (c) half a day. *Settle:* whether a tester with a mid-range phone can try a test build.
     - **F2. Too fast-paced; no heads-up before the skill check.** "the game is too fast-paced, skill check doesn't
       have a heads up sound cue like dead by daylight."
       *Now:* the token appears with a sound (`SkillToken`) and stays 5 s; tapping it pauses the game and opens the
       chalkboard overlay. All five rounds are always played, each faster with a smaller green zone (1.6 s and 70°
       easing to 0.8 s and 30°), with 0.4 s between rounds and no warning sound before a needle starts
       (`GAME_SYSTEMS.md` §5.20, `SkillCheckController`, `SkillCheckSeries`). A full or contaminated bin's single
       round (D64, D89) works the same way.
       *Proposal:* a heads-up before every round: a short warning sound (a new slot in `AudioConfig`, one sound per
       event), the ring flashes, then a pause of about 0.6 s before the needle moves. The sound is our own or a
       download (ask first, licence in `ASSET_TRACKER.md`); it fits with the audio update (item 2). For the pace:
       slow the levels' data (how often items appear, how long they stay, the timer), tuned in the Configuration window.
       *Effort:* the cue, half a day; the pace, a few hours of tuning with the developer. *Settle:* whether "too
       fast" meant the levels as a whole or only the skill check.
     - **F3. A loading screen before the levels and the practice room.** "transition from town to level 1, 2 and 3
       felt too quick, they recommend a loading screen so people can wait and process that they are moving to the
       level instead of just clicking a button and then suddenly the game start, this also relevant for the tutorial
       level (practice room), since there's no loading screen from tutorial walkable environment to the practice
       level."
       *Now:* `SceneLoader` (`Core/Services`) fades to black, loads the scene and fades back (D37); `FadeThrough`
       does the same for a switch inside a scene (the menu to the sky island). Check which one the island's Go inside
       uses for the practice room.
       *Proposal:* a **loading card** on the fade overlay: the level's name and number, its goal or one tip or
       fact, a progress bar, shown for at least about 2 s, then "Tap to start" ("Ketik untuk mula") so the player
       starts when ready. It is used from the town to Levels 1–3 and Challenge, and from the island to the practice
       room. Built in the Editor (saved inactive under the overlay; text through the string tables, Malay drafts for
       the developer). *Effort:* about a day. *Settle:* tap to start or start by itself; which transitions get it
       (also the practice room's door to the town?).
     - **F4. Glass and plastic bottles look alike; metal doesn't look metallic.** "people find it hard to
       differentiate between plastic waste and glass waste since glass bottle and plastic bottle look the same.
       People also find it hard to identify metallic item since there's no shiny look, for example the soda can."
       *Now:* glass: `glass_bottle`, `glass_juice_bottle`, `soy_sauce_bottle`, `vinegar_bottle`; plastic bottles:
       `plastic_water_bottle`, `plastic_milk_bottle`, `detergent_bottle`, `shampoo_bottle`; metal: `drink_can`,
       `aluminium_tray`, `biscuit_tin` (all Plastic & Metal). The toon styles (D58–D61) shade them all as flat bands
       with no shine.
       *Proposal:* look cues that survive the toon and pixel look: **metal** gets a hard highlight band, a bright rim
       and a cool tint (a surface setting on the item materials, read by the Recreo toon shaders), and a small glint
       now and then; **glass** gets a see-through tint (brown or green), a thick base, a bright edge highlight and a
       metal cap; **plastic** stays matte with crinkle ridges, a big printed label and a coloured cap. Model changes in
       Blender (background mode), checked close up one by one. *Effort:* 1–2 days. *Settle:* check the result in Pixel
       Cel at Pixel Size 2 (the default) on the S25.
     - **F5. The bin labels can't be read, on PC and even less on Android.** "they find it hard to read the bin label
       despite playing on pc, android player can't even read it since it's really small there."
       *Now:* since D88 the bin's icon and English name are printed on the 3D model's label (Marker Sticker or Stencil
       Spray); on a phone the name is a few pixels tall. D67's sticker was removed because it covered the bin's logo.
       *Proposal:* a **name chip under each play-field bin** in the HUD (a kraft chip with the name in the game's
       language and the bin's colour, sized by the Canvas Scaler so it stays readable on a phone), placed below the
       bin so it covers nothing; the 3D label stays as decoration. *Effort:* half a day. *Settle:* chip or bigger
       3D label.
     - **F6. More detail on the assets; are the cutlery and the foil tray in the right bins? Proper item labels and
       text.** "asset need a bit more detail tweaking. Also, some questioned if waste like disposable cutlery (spoon
       and fork) really belong to general waste bin and aluminium tray really belong to metal and plastic bin. We
       should give waste item a proper label and text."
       *Now:* `plastic_cutlery` is General waste ("Disposable cutlery is usually not recycled"; its description says
       they are too small and light for most recycling), `aluminium_tray` is Plastic & Metal ("Metal, as long as it's
       clean"). The item's name shows only when it is pointed at or tapped (tutorial lesson 2); its reason shows on a
       wrong sort and in the Recycling Guide.
       *Proposal:* (a) a **name label on every item on the field** (always shown, or while it is held), large enough
       for a phone; (b) the **reason** line shown when the item is sorted, so a surprising bin is explained; (c)
       check every tricky item against a Malaysian source (SWCorp / KPKT separation-at-source guidance) and cite it in
       the Recycling Guide and the report; change a bin only if the source says so. *Effort:* (a)+(b) about a day;
       (c) half a day of reading. *Settle:* which assets need more detail (the developer to name them); whether the
       name is always shown or only while held.
     - **F7. The island's Skip button is too big and eye-catching.** (Remembered later the same evening.) "In tutorial
       walkable environment, skip button look to big and flashy, some participant clicked it when first entering
       tutorial level whitout thinking about it because it look too flashy."
       *Now:* the island's lesson bubble has a kraft **Skip** button (D86, `GAME_SYSTEMS.md` §5.32); the practice
       room has its own Skip.
       *Proposal:* a smaller, quiet Skip (a plain text button in a corner), and a question before it acts: "Skip the
       tutorial? You can play it later from How to Play" with **Skip** / **Keep playing**; the same for the practice
       room's Skip. *Effort:* a few hours. *Settle:* also hide Skip for the first few seconds?
       **Agreed on 6 Dec 2026: option C** (of A, a quieter text button; B, A plus a question; C, A that must be held),
       hidden until the first lesson is done: "Yes stay hidden until first lesson done, do C. Put skip on top left of
       the screen instead of the tutorial card." **✅ Built 6 Dec (Iteration 71, D90; not committed; 417/417):** a small
       "Hold to skip" chip (a 1 s hold; a tap does nothing) in the island's top-left corner and under the practice
       room's score; on a first Journey it fades in after the first lesson, from How to Play at once. Tested by the
       developer in the game on 6 Dec: good ("I tested it, it's good"); the Malay "Tahan untuk langkau" is still a draft. The same session: the player figure v3.1 (a flat seat) and
       v3.2 (new hair, `Hair_Spiky_V2`). Details: `DEVELOPMENT_LOG.md` Iteration 71.
  2. **The gameplay audio update** (the developer, 4 Dec: "I think gameplay audio need a bit of an update since most
     use plain 8-bit audio"). The proposal is in `DEVELOPMENT_LOG.md` §C3 (4 Dec). Ask before downloading any sound,
     name its source and licence, and record it in `ASSET_TRACKER.md`.
  3. **B3 live levels** (0.00000 item 7, section 8.5).
  4. **The beta's results for the report:** `REPORT_CHANGES.md` U151 (§10.13) still needs the number of participants,
     the platforms they played on, the valid responses and anything that went wrong, from the developer and the form
     data only (never estimate them). Chapter 5 is written from the beta data (the report folder's
     `FYPMemoryLogV2.md`, "Report v14: changes to make AFTER the beta test").
- Next free decision number: **D91** (D90 = the tutorial's hold-to-skip, F7, 6 Dec).

### 0.00000 2 Dec 2026: the plan for the rest of the beta week, one feature per session (all built; v0.8 committed as `8296440`).

- **Committed and pushed (2 Dec):** Iterations 53–60 as **`1690fb3`** "Recreo v1.8: bins v4, town polish and clutter,
  tutorial level (D79-D81)" on `renderer-universal` (the developer: "commit and push to github"). Left out on purpose,
  as before: the two URP settings files and the four font atlases. `ProjectSettings.asset` (Unity's Android
  texture-compression default) went in. So everything in 0.0000–0.0a below is now committed.
- **New working rule (the developer, 2 Dec):** "We'll do it one at a time, not all at once. Save the markdown file after
  completing one update feature." Build **one feature per session**; as soon as it is done, update the markdown files
  (`DEVELOPMENT_LOG.md` iteration + §A3 + *Project at a glance*, `GAME_SYSTEMS.md`, `ASSET_TRACKER.md`,
  `REPORT_CHANGES.md`, this file), then stop and tell the developer. They `/clear` the chat and start the next feature
  in a fresh session. Also (same day): "Make sure to update relevant markdown file after each update to the game."
- **Tools on 2 Dec:** Funplay (Unity) and Figma connected; **Blender not connected** (closed, or its MCP server not
  started): ask the developer to open Blender and press *Connect to MCP server* before the tutorial area (item 6).
- **The order (the developer's answers, 2 Dec), one feature per session:**
  1. ✅ **Credits (D82): built 2 Dec, Iteration 62, not committed** (what was built: the bullet "Later still on 2 Dec"
     below). The plan as it was: an "i" **info button** in the main menu's top-right icon row (left of the Recycling Guide), the
     same kraft IconButton, opens a **pop-up card** (V kit, like `ModePanel` with `PopupPanel`) with a scrolling credits
     list over the main menu (not a seventh menu screen). The developer asked whether credits are necessary: **yes**
     for the two CC BY 4.0 models (purepoly's "Free Low Poly Forest", patrakeevasveta's "Old red bicycle": title, link,
     licence and "modified"; the beta is the first build given to other people), expected for the OFL fonts and MIT
     code, good practice for CC0. Content: `REPORT_CHANGES.md` U106a–i and the `SOURCE.md` files in
     `Assets/ThirdParty/` (forest, bicycle, Poly Haven cabinet and shelves, Kenney sounds, MintoDog music, Archivo,
     Saira Stencil One, Permanent Marker (item 2), DELTation toon (MIT), NiloCat Toon (MIT), Unity Toon Shader (Unity
     Companion License), mob-sakai UIEffect and ParticleEffectForUGUI (MIT), PrimeTween (check its licence), Unity,
     URP, Cinemachine, AI Navigation, Blender, Figma), plus **the developer as developer and the supervisor + UiTM as
     placeholder lines** ("Placeholders for now": ask them for the exact names; they did not pick an AI-assistance
     line). All text in the string tables (headings in both languages; names and titles untranslated; Malay drafts for
     the developer). How: an Editor tool (e.g. `Editor/CreditsTool.cs`, Recreo → Tools → Credits → Build credits
     (MainMenu, open scene), safe to run again) that copies `MainMenuCanvas/IconButtons/SettingsButton` into
     `InfoButton` (icon `Px_IconInfo`, tooltip) and `MainMenuCanvas/ModePanel` into `CreditsPanel` (Card, TitlePlate,
     a ScrollRect with the text, CloseButton; saved inactive), adds `MainMenuView` slots and events, and
     `MainMenuController` opens and closes it (`PopupPanel.SetOpen`). The four icon buttons sit at fixed places (no
     layout group on `IconButtons`): move them to fit a fifth.
  2. ✅ **Main menu logo (D83): built 2 Dec, Iteration 63, not committed** (what was built: the bullet "End of 2 Dec"
     below). The plan as it was: the RECREO plate takes direction U's look: **Permanent Marker** font, tilt −1.5°, two
     cream tapes (`#F3E3B5` at 88 %, rotated −8° and 7°), plus V's "this side up" arrows at the top right; **the main
     menu logo only** (every other title keeps V's stencil plate). The developer **approved downloading**
     `PermanentMarker-Regular.ttf` (about 75 KB) from Google's fonts repository on GitHub (github.com/google/fonts,
     `apache/permanentmarker/`, Apache License 2.0) into `Assets/ThirdParty/PermanentMarker/` with its LICENSE and a
     SOURCE.md; make a TextMeshPro SDF font asset in `Art/Fonts/`; add the font to the credits. Arrows: `Px_TitleArrows`.
  3. ✅ **Click ripple (D84): built 2 Dec, Iteration 64, not committed** (what was built: the bullet "Night of 2 Dec"
     below). The plan as it was: when a tap moves the player in the walkable town (later also in the tutorial's area), a
     ripple at the NavMesh point (+0.02 m, so it doesn't z-fight): a ring that expands and fades while four chevrons
     close in, about 0.4 s; a pool of 3–5 reused (quick taps leave 2–3 fading ripples); a **saved prefab** (editor-first)
     with flat sprites on the ground, tinted the kit green (`#5DBB63` in the preview) with the ink edge, not additive
     neon (it would wash out on the light paving); PrimeTween; brief and still with Reduce animations. This adapts the
     Gemini prompt the developer pasted on 2 Dec. Hook: `Town/View/TownPlayerView.cs` (about line 55,
     `agent.SetDestination(hit.position)`). Sprites `Px_ClickRing`, `Px_ClickChevron`.
  4. ✅ **Kraft cursor set (D85): built 2 Dec, Iteration 65, not committed**, with the fix for taps behind a litter
     pile (what was built: the bullet "Late night of 2 Dec" below). The plan as it was: Windows only (Android has no cursor). Default (ink arrow, cream outline), Hover (kit
     green arrow, over buttons and town spots), Press (smaller, lighter green), Grab (green open hand over a draggable
     item), Drag (lighter green closed hand while carrying an item); 48 × 48; hotspots in each Figma component's
     description (arrows (4, 3), Grab (24, 22), Drag (24, 24)). Import as **Texture Type Cursor** with Alpha Is
     Transparency, no compression, no mipmaps; `Cursor.SetCursor(texture, hotspot, CursorMode.Auto)`; folder
     `Art/UI/Cursors/`; a cursor service in the Systems scene (the project's architecture, not a "CursorManager"),
     switched by UI hover and drag. It must look different from the tutorial's guide pointer (`Px_Cursor`).
  5. ✅ **Contamination + Results verdict (D89): built 3 Dec, Iteration 67, not committed** (what was built: the bullet
     "Morning of 3 Dec" below). The plan as it was (0.3, item 4: the supervisor's batch contamination). **The developer's
     answers (3 Dec 2026, before the session that builds it; log them as D89 when it is built):**
     - **Wrong sorts contaminate the bin bit by bit** (the developer corrected their first answer the same day: "Not
       every wrong sort contaminate the bin. Item that sorted wrongly can increasingly contaminate the bin, show this
       by making the bin dirtier every wrong sort until up to a point."). Each wrong sort on a bin makes it visibly
       **dirtier**; at a set number of wrong sorts it becomes **contaminated**, and the rules below apply from then.
       The number is still to settle (the supervisor's note in D77 said 2 wrong drops; a config value, perhaps per
       level, tunable in the Configuration window). No "dirty item" flag on the items (a dirty item in a recycling bin is a wrong
       sort anyway), which differs from the supervisor's "or 1 dirty item": record it in `REPORT_CHANGES.md` and
       remind the developer to tell the supervisor. **Watch out:** the bins' dirty model already means "half full"
       (D64, bins v4: clean / dirty / full models), so the dirt from wrong sorts needs its own look that grows each
       step (for example a grime tint or overlay on the 3D bin) or a new plan for the models: propose one.
     - **Cleaning is a skill check:** hold the contaminated bin, as for a full bin (D64), for one skill check round;
       a hit cleans it, a miss leaves it contaminated and it can be held again.
     - **It costs points: "lose the batch".** Cleaning also **empties** the bin, and the points earned by the items
       in it since it was last emptied are taken away (a spoiled truckload goes to landfill). Show the loss clearly
       (a "−N" at the bin) and in the Results verdict.
     - **A contaminated bin refuses drops** until it is cleaned, like a full bin: the item goes back with a
       "Tercemar / Contaminated" note, no attempt counted. The wrong drop itself still works as today (0 points,
       the item comes back, the guide shows).
     - **Level 1: off** (D77, unchanged). **Challenge: not for now** ("We will decide later. Don't implement it in
       challenge mode for now").
     - Still to settle with the developer while building: how many wrong sorts make a bin contaminated, how the
       dirt grows on the 3D bin (and how it differs from the fill models), whether a dirty bin that is not yet
       contaminated can be cleaned early and whether that dirt costs anything before the threshold (suggested: no),
       the Results verdict's wording and the mistakes list's
       layout, what shows when a bin is full and contaminated at once, and the tutorial lesson's steps (every new
       mechanic gets a `TutorialLesson`, `GAME_SYSTEMS.md` §5.30, and a How to Play mention).
     - **Settled on 3 Dec, before building (the developer took every recommended answer):** 3 wrong sorts per bin,
       per level (Level 1 = 0, off); a grime tint that grows each step, plus a murky glow and the tag "Contaminated!
       Hold to clean" when contaminated; the dirt stays (no early clean; emptying a full bin banks its points but keeps
       the dirt); the Results' report as a right-hand column with the verdict, up to five "Item → Bin" rows (the bin's
       name in its colour) and "+N more", Level 1 mistakes only, Challenge unchanged; contaminated wins over full; two
       tutorial lessons (12 and 13), the door becoming 14.
  6. **The tutorial's walkable area (D86): built 3–4 Dec as a sky island (Iteration 69), see the bullet "4 Dec" below.** The developer chose **a new small walkable area** (its own little Blender
     diorama, screen, camera and NavMesh) that leads to the practice room, **not** a fifth spot in the town. Before
     building, ask what place it is (for example a campus courtyard or a community hall's yard) and confirm the first
     Journey opens it instead of jumping straight into the practice room (`MainMenuController.OnJourneyClicked`,
     `JourneyRoute.EnterTutorial`). Needs Blender. About 1–2 days. **The developer's wish (2 Dec, answering about the
     ripple): "just click/tap to move tutorial"**: this area should teach tap-to-move (and so show the click ripple, D84,
     which needs `TapRipplePool` there too: give that screen's installer its own pool, or reuse the prefab
     `Prefabs/Town/Town_TapRipple`). Confirm with the developer whether that means a lesson (a `TutorialMechanic` value +
     `TutorialLesson` asset, `GAME_SYSTEMS.md` §5.30) or a hint on the area's screen.
  7. **B3 live levels** (section 8.5). The developer put the walkable area before B3, so B3 is the most likely to miss
     the beta; whatever isn't stable by Thursday 3 Dec afternoon stays on the branch (fallback: tag
     `v1.8-beta-fallback`).
- **Figma, drawn on 2 Dec, not yet checked by eye or exported.** File "Recreo - UI mockup v1.8 (Copy)" (key
  `DbXwJNShXhvWpHKIFiGp2E`), page "v1.9 UI directions", new frame **"Main menu extras · V (2 Dec 2026, D82–D85)"**
  (node `2028:4972`, at x 14100, y 31000, right of the tutorial cursor frame): `IconButton/info` (`2028:4974`, a copy
  of the kit's gear button), components `Cursor/Default` `2028:4990`, `Cursor/Hover` `2028:5000`, `Cursor/Press`
  `2028:5010`, `Cursor/Grab` `2028:5031`, `Cursor/Drag` `2028:5065`, `Click/Ring` `2028:5087`, `Click/Chevron`
  `2028:5091`, three staged ripple previews, `Logo/Recreo (U marker + V arrows)` `2028:5145` (a copy of U's logo with
  V's arrows), and export frames with PNG export settings: `Export/Px_IconInfo` `2028:5153` (96 px, 1×, white),
  `Export/Cursor_Default` … `Cursor_Drag` `2028:5158`–`2028:5162` (48 px, 1×), `Export/Px_ClickRing` `2028:5206` (256
  px, 1×, white with ink edge), `Export/Px_ClickChevron` `2028:5210` (64 px, 2×), `Export/Px_TitleArrows`
  `2028:5214` (3×). **Before using them:** `create_session` again (sessions don't survive /clear), take one
  `get_screenshot` of `2028:4972`, fix what looks off (the hands are built from rounded rectangles; check the arrows
  clear the right-hand tape), let the developer look, then `download_assets` each export frame (it uses the frame's
  export settings) into `Art/UI/` (cursors into `Art/UI/Cursors/`).
- The kit's other icons come from `ArtSource/UI/make_cardboard_ui.py` (Pillow, not installed in this Python now: ask
  before installing). The info icon was drawn in Figma on the same 24-unit grid (ring radius 9, stroke 2.4, a stem and
  a dot), so it matches `Px_IconHelp`.
- **Planned decision numbers:** D82 credits, D83 logo look, D84 click ripple, D85 cursor set (all four built and
  logged on 2 Dec), D86 the tutorial's sky island (built and logged 3–4 Dec, Iteration 69). D87 was used on 2 Dec for the version and D88 on 2–3 Dec for the bin labels and D89 on 3 Dec for batch contamination (all below). **Next free: D90.**
- **Later on 2 Dec (Iteration 61, D87, not committed; 393/393):** the game is **version 0.7** (was 1.8; Android version code 10), the older versions renumbered as v0.1 = v1.0–v1.1, v0.2 = v1.2–v1.3, v0.3 = v1.4–v1.5, v0.4 = v1.6, v0.5 = v1.7, v0.6 = v1.8, v0.7 = the beta (the developer's mapping); the main menu's bottom-left version is cream Saira Stencil One with an ink outline, no box (Recreo → Tools → UI kit → Version label). Changed: `ProjectSettings.asset`, `MainMenu.unity`, `CardboardKitTool.cs`, a new font material preset. **Then feature 1, credits (D82), was built the same day (next bullet).**
- **Later still on 2 Dec (Iteration 62, D82, not committed; 394/394):** the **credits**. `MainMenuCanvas/IconButtons/InfoButton` (a copy of the Settings button, icon `Art/UI/Px_IconInfo.png` downloaded from the Figma export frame `2028:5153`, tooltip "Kredit" / "Credits"), first in the row; the row is 700 × 130 with the five buttons 140 apart. `MainMenuCanvas/CreditsPanel` (a copy of `ModePanel`, saved inactive): card 1240 × 740 at y −40, title plate, X, a `ScrollRect` list of 14 texts (intro; Made by; 3D models; fonts; sound and music; code and packages; tools; thank-you) with a slim tan scrollbar. 16 keys (`menu.credits`, `credits.*`) in both string tables. `MainMenuView` (slots `creditsButton`, `creditsPanel`, `creditsCloseButton`, `creditsScroll`; events; `ShowCredits`) and `MainMenuController` open and close it. Built by **Recreo → Tools → Credits → Build credits (MainMenu, open scene)** (`Editor/CreditsTool.cs`; the text is in its `Strings()`: change it there and run the tool again). New test `ContentTests.MainMenu_HasTheCredits_WithTheRequiredCcByCredits`. Seen in Play in English (opened, scrolled, closed, no errors); ⚠️ not seen in Malay, with a real wheel or drag, or on a phone. **Waiting for the developer:** the three placeholder lines in `credits.team.body` (developer's name, supervisor's name, programme and faculty: `ASSET_TRACKER.md` TXT-01) and their look at the Malay drafts. Docs: `DEVELOPMENT_LOG.md` Iteration 62, D82, §A4, §A7, §A8, §A10, §C2; `GAME_SYSTEMS.md` §10.15; `REPORT_CHANGES.md` §10.4 (U109–U110).
- **End of 2 Dec (Iteration 63, D83, not committed; 395/395):** the **main menu logo**. `MenuScreens/Screen_MainMenu/MainMenuCanvas/TitlePlate` restyled in place: "Recreo" in **Permanent Marker** (156 pt, ink #2C1E12; `Assets/ThirdParty/PermanentMarker/` with LICENSE and SOURCE.md, font asset `Art/Fonts/PermanentMarker SDF.asset`) on the kraft board at Figma's 866 × 252, tilted −1.5°, `UiSoftShadow`, new children `TapeLeft`, `TapeRight` (cream, −8° and 7°) and `Arrows` (`Art/UI/Px_TitleArrows.png` from the Figma export frame `2028:5214`), the arrows moved up to almost touch the right tape at the developer's word. The whole logo is at **80 %** so the right tape clears the "i". Built by **Recreo → Tools → UI kit → Main menu logo (MainMenu, open scene)** (`Editor/MenuLogoTool.cs`; the numbers are constants at its top). Permanent Marker is in the credits (`credits.fonts.body`, both languages; Build credits run again). Also at the developer's request: the Recycling Guide's **book icon** (`Art/UI/Px_IconBook.png`) has a short bookmark line at its bottom right, almost in line with the cover (original in `Archive/2026-12-02_book_icon/`; `ArtSource/UI/make_cardboard_ui.py` `i_book` matches). New test `ContentTests.MainMenu_Logo_IsTheMarkerPlate_AndItsFontIsCredited`. Seen in Edit Mode and in Play (English, 16:9, no errors); ⚠️ not seen on a 4:3 window or a phone. **Waiting for the developer:** a look at the logo and the book icon (narrow window, phone). Docs: `DEVELOPMENT_LOG.md` Iteration 63, D83, §A4, §A7, §A8, §A9, §A10, §C2; `GAME_SYSTEMS.md` §10.16; `ASSET_TRACKER.md` 2D-36, 2D-37, 2D-05; `REPORT_CHANGES.md` §10.5 (U111–U113).
- **Night of 2 Dec (Iteration 64, D84, not committed; 396/396):** the **click ripple** in the walkable town. A tap that sends the player walking shows, at the destination (a spot's stand point for a spot), a green ring (#5DBB63, dark ink edge) growing 0.3→1.05 m and fading while four chevrons close in 0.85→0.25 m, in 0.4 s on unscaled time; **no ripple with Reduce animations** (the developer's answer), but the tap sound stays. Sound: `Audio/SFX/drop_002.ogg` (Kenney, Interface Sounds, CC0; the developer said yes to the download; only this file copied), `AudioConfig` → Walkable town → Town Tap, volume 0.45. How it fits: `TownPlayerView.WalkTo` raises `WalkStarted(point)` once `SetDestination` succeeds → `TownController.OnWalkStarted` → `TapRipplePool.Play` + EventBus `TownWalkStarted` → `GameAudio` (`AudioService.PlaySfx(clip, volumeScale)`, new). Saved: prefab `Prefabs/Town/Town_TapRipple.prefab` (ring + `Chevron_N/E/S/W` quads, no colliders, `NavMeshModifier` ignoring the build), pool `Dioramas/Diorama_Menu/Town/TapRipples` with `Ripple_1`…`Ripple_4` saved inactive, `TownInstaller` → Ripples; materials `Art/Materials/Town/TOWN_ClickRing.mat`, `TOWN_ClickChevron.mat`; textures **`Art/Models/Town/TOWN_ClickRing.png` and `TOWN_ClickChevron.png`** (from the Figma export frames `2028:5206`, `2028:5210`; **not** `Art/UI/Px_Click*`: the UI import rule makes every `Art/UI/Px_*` a sprite without mipmaps). Built by **Recreo → Tools → Town → Build tap ripples (MainMenu, open scene)** (`Editor/TapRippleTool.cs`); timing, sizes and colour are fields on the prefab's `TapRippleView`. New test `ContentTests.Town_HasTheClickRipple_SavedPoolPrefabAndSound`. No tutorial lesson or How to Play page for the ripple (the developer: tap-to-move belongs in the tutorial's walkable area, item 6). Seen in Play on a street tap (no errors); ⚠️ not seen: a spot tap, the sound heard, Reduce animations, the real speed, quick taps, a phone. **Waiting for the developer:** walk the town, tap the street and a spot, listen, tap quickly, try Reduce animations and the phone. Docs: `DEVELOPMENT_LOG.md` Iteration 64, D84, §A4, §A7, §A8, §A9, §A10, §C2; `GAME_SYSTEMS.md` §10.17 (and 2, 3.3, 3.5, 10.14, 15); `ASSET_TRACKER.md` 2D-38, 2D-39, AU-05; `REPORT_CHANGES.md` §10.6 (U114–U117).
- **Late night of 2 Dec (Iteration 65, D85, not committed; 398/398):** the **kraft cursor set** and the developer's **tap bug**. Cursors: five 48 px pictures from the Figma export frames `2028:5158`–`2028:5162` (the hands redrawn once: the developer found the first ones' fingers thin and the thumb odd, then said "Use these") in **`Art/UI/Cursors/Cursor_Default|Hover|Press|Grab|Drag.png`**, imported as Texture Type Cursor; `Data/Config/CursorConfig.asset` (pictures, hotspots (4, 3) / (24, 22) / (24, 24), **Use In Editor**); **`CursorService`** (`Scripts/Features/Cursors/`, namespace `Recreo.Cursors`) on the root of `Resources/Systems.prefab`, registered as `ICursorService`; Windows and the Editor only. Each LateUpdate: button held → the pressed object's `HeldCursor` (Drag for an item) or Press; over the interface → its `ICursorHint` (`DraggableItemView`: Grab, Hover for a rescue), Hover over an interactable `Selectable`, else Default; otherwise the town's `SetWorldHover` (Hover over a spot, from `TownController.UpdateHover`). The developer's other questions were left unanswered, so Claude's recommendations were used: Press on any click but not while carrying; a rescuable item shows Hover; no Settings switch (the build always shows them; untick Use In Editor to keep the system arrow in the Editor). Built by **Recreo → Tools → UI kit → Cursor set (Systems prefab)** (`Editor/CursorTool.cs`). The tap bug ("when I click a place above the trash, it will make the player go toward infront of the bin"): each spot's single 3.6 × 1.9 m trigger box caught the slanted ray aimed at the paving behind the pile; now four triggers per spot: `TapArea_Pile` (a **convex mesh collider** from the pile's mesh; a box was tried first and still caught a metre behind), `TapArea_SignBoard`, `TapArea_SignPole`, `Marker/TapArea`; `TownSpotView` → More Tap Areas, `Owns(collider)`. Built by **Recreo → Tools → Town → Fit spot tap areas (MainMenu, open scene)** (`Editor/TownTapAreaTool.cs`; Build town calls it). New tests `ContentTests.Town_SpotTapAreas_HugThePileSignAndMarker` and `Cursors_AreImportedConfiguredAndInTheSystemsPrefab`. Seen in Play: a click behind the Campus pile walked there; the cursor's choice read back on the menu, in the town and in Level 1 (no errors). ⚠️ Not seen: the cursors themselves on screen (the system cursor is not in screenshots), a high-DPI screen, a rescuable item's arrow (Level 2), the Windows build. No tutorial lesson (a pointer look, not a mechanic). **Waiting for the developer:** move the mouse over the menu, the town and a level, carry an item, try Rescue in Level 2, tap behind the piles, and say whether the cursors are the right size. Funplay's `execute_code` works again after the Editor restart. Docs: `DEVELOPMENT_LOG.md` Iteration 65, D85, §A4, §A7, §A8, §A9, §A10 (and defect 42), §C2; `GAME_SYSTEMS.md` §10.18 and §10.14 *Iteration 65* (and 2, 3.1, 3.2, 5.5, 14, 15, 16); `ASSET_TRACKER.md` 2D-40; `REPORT_CHANGES.md` §10.7 (U118–U121).
- **Night of 2 Dec to early 3 Dec (Iteration 66, D88, not committed; 398/398):** the **bin labels on the 3D bins**, asked for outside the list (the developer: "The paper logo is going over the bin. Can we redesign the bin label and stick it to the bin instead of just overlapping it?"), and the practice room's **cabinet** ("Yes, fix it too"). The way there: a voxel icon and a flat cream decal were drawn and turned down ("not too commercial and not minecraft-looking", "I don't want a corporate looking logo"); the developer then chose "marker sticker but the paper should match the bin colour slightly. Just add both stencil spray and marker sticker, make it so that I can swap it in sandbox setting" and "shouldnt this go to blender so it would stick to the bin?". Built: each bin's icon and **English name** are printed on the 3D model's own label face (`<NAME>_Logo`) in two looks, **Marker Sticker** (default; `Art/Models/Bins/BinLabel_<NAME>.png`, the FBX's own picture, so Edit Mode, the stills and the menu town show it) and **Stencil Spray** (`BinLabel_<NAME>_Stencil.png`, Play only), both 640 × 880 from Figma ("Recreo - Bin labels v4", section *Bin labels v7 (in the game)*, built by `Scripts/bin_labels_v7.js`). `PlayFieldConfig` → **Bin Label Style** (Configuration → Items & 3D) switches live: `BinView.ApplyLabel` sets the Stencil picture through a `MaterialPropertyBlock` on the label renderers (`_BaseMap`, `_MainTex` and the toon style's texture properties, so it survives the toon swaps) and clears it for Marker; `CategoryCatalog` → Bin Label Marker / Bin Label Stencil; `Bins.cs` passes both. **Removed:** `UI_Bin` → `Body/Logo` (the D67 sticker and `NameTag/Label`), PlayFieldConfig's *Bin logo and name* settings, the catalog's Bin Logo, `MenuLookTool`'s hide-label option; the four `Art/Bins/BinSticker_*.png` archived in `Archive/2026-12-02_bin_stickers_D67/`, the trial scripts in `Archive/2026-12-02_bin_label_trials/`. **Rebuilt:** the play-field bin rigs (Gameplay, Challenge, saved), the four bin stills, the menu town's bins (`Diorama_Menu.blend` → `.fbx`). **The cabinet:** its baked photo colours looked patchy white, so `BlenderSource/Dioramas/practice_cabinet_paint.py` gives each part one flat colour (off-white paint, dark wood top, dark metal handles, dark insides; `Diorama_Practice.blend` → `.fbx`). New test `ContentTests.TheBinLabels_AreOnThe3DBins_InTwoLooks`. Seen in Play in Level 1 (both looks, the switch both ways, no errors; PlayerPrefs restored). ⚠️ Not seen in Unity: the menu town's bins and the cabinet (seen in Blender only; a capture that writes a file was blocked by Funplay's safety guard and not worked round), a dirty or full bin's label, Challenge, a phone. **Waiting for the developer:** play Levels 1–2 and Challenge, try both looks (Configuration → Items & 3D → Bin Label Style), look at the menu town's bins and the tutorial's cabinet, and say whether the name on the label is big enough. Docs: `DEVELOPMENT_LOG.md` Iteration 66, D88, §A4, §A7, §A8, §A9, §A10 (defects 43–44), §C2; `GAME_SYSTEMS.md` §5.9 (*The bin labels on the 3D bins, in two looks*, replacing D67) and §5.30; `ASSET_TRACKER.md` 3D-01, 3D-04, DIO-06, DIO-07; `REPORT_CHANGES.md` §10.8 (U122–U125; U86 superseded).
- **Morning of 3 Dec (Iteration 67, D89, not committed; 409/409):** **batch contamination and the Results' collection
  report** (item 5). In Levels 2–3 each wrong item dropped on a bin makes it a step dirtier (a grime tint); the third
  contaminates it (murky glow, "Tercemar! / Tahan untuk bersihkan", drops refused, not judged); a hold + one skill
  check round clean and empty it and its batch's points come off ("−N"); emptying a full bin banks its points but keeps
  the dirt; bins left contaminated at the level's end lose their batches too. The Results card moves left for
  `Card/Report` (verdict in Levels 2–3, the mistakes "Item → Bin", "+N more"). Tutorial lessons `Lesson_12_DirtyBin`,
  `Lesson_13_CleanBin`, the door moved to `Lesson_14_Finish`; How to Play's step 5. New: `BinContaminationState`,
  `ContaminationTool` (Recreo → Tools → Contamination → Build (data, text, results card); re-runnable),
  `BinContaminationTests`. Seen in Play (Level 2 and the tutorial, English, from code); ⚠️ not seen: Challenge's
  results, Level 1's report, the "no points lost" verdict, a time-out, the sounds, Malay, a phone. **Choices made while
  building, for the developer to confirm** (`DEVELOPMENT_LOG.md` Iteration 67): a bin left contaminated at the end
  loses its batch; a bin contaminated while empty gets "no points were lost"; End Game's unsorted items are not listed
  as mistakes; small wording changes to the approved drafts. **Tell the supervisor** how the rule differs from theirs
  (`REPORT_CHANGES.md` §10.9: no "1 dirty item", 3 wrong sorts not 2, the batch lost). Noticed in passing, not fixed:
  the guide's hint box text overflows for the milk bottle's longer hint (it was there before).
- **Evening of 3 Dec (Iteration 68, a fix of D88, not committed; 410/410):** the developer, with a screenshot: "Let's
  not freeze our game yet, fix this first, the text is too pixelated." The bins' label names are now drawn smoothly
  while the rest of the bin keeps its pixel blocks: mipmaps on the eight `BinLabel_*.png`; the three Recreo toon
  shaders mark the label (`_RecreoCrisp`, alpha 250/255, set by `BinView.ApplyLabel`) and `PixelSample` reads it
  smoothly; Configuration switch PlayFieldConfig → Crisp Bin Labels (on). Seen in Play (Levels 1 and 3, both looks, the
  switch off). Details: `DEVELOPMENT_LOG.md` Iteration 68, `GAME_SYSTEMS.md` §5.9 *Crisp bin labels*; report rows
  `REPORT_CHANGES.md` §10.10 (U133–U135).
- **Tools, night of 2 Dec:** Funplay, Figma and Blender connected. Funplay's **`execute_code` stopped working** mid-session (EXECUTION_JOURNAL_UNAVAILABLE, then JOURNAL_FORMAT_OR_INTEGRITY_INVALID on `Library/FunplayMcp/.../journal.json`, although the file is valid JSON; `recover_journal` failed). Its history was **not** cleared (that would remove the record of earlier runs: ask the developer first). Work-round used: run the Editor tool with `execute_menu_item` and read back with the structured tools (`get_component_properties`, `get_asset_import_settings`, `find_game_objects`). **Ask the developer to restart the Unity Editor** at the start of the next session; that should bring `execute_code` back. Taps in Play: `simulate_mouse_click` with `input_route` new_input_system, `coordinate_space` render_pixels, origin bottom_left; it fails with INPUT_DEVICE_DISABLED once the Game view loses focus (runInBackground is off by default).
- **Tools, later on 2 Dec:** Funplay (Unity), Figma and **Blender connected**. Funplay's `prepare_editor` fails with OPERATION_JOURNAL_UNAVAILABLE (its file `Library/FunplayMcp/Operations/editor-operations.json` can't be read); the compile still happens: run `execute_code` (without skip_refresh) to trigger the refresh, then `get_compilation_errors`. Play Mode captures need `Application.runInBackground = true` first; the main menu's canvas is Screen Space Camera, so `capture_scene_view` with include_ui comes out blank: check it in Play.
- **3–4 Dec (Iteration 69, D86, not committed; 413/413):** **the tutorial's sky island** (item 6). The developer's
  brief: "Let's make a fantasy looking corridor, player walk on a stone bridge, a sky island. So player feel relaxed.
  Textured and asset can be imported." The first Journey (and How to Play → Play the Tutorial) opens a sky island in
  the MainMenu scene (`Dioramas/SkyIsland`, screen `Screen_SkyIsland`, shot `Shot_SkyIsland`): two lessons, walk by
  tapping (twice) and the tower door's card with Go inside, then the practice room at "3 / 16". Skip → How to Play or
  the town. A handheld camera wobble on the island and in the town (`DioramaConfig`; off with Reduce animations), a wind
  ambience, a new water shader, eight Poly Haven CC0 models and seven CC0 textures. Built in Blender's **background
  mode** (`BlenderSource/Dioramas/run_sky_island.py`; the live session crashed twice), then placed by Recreo → Tools →
  Tutorial → Build sky island. Polished after the developer's reviews: no waterfall or bushes, rocks round the pond,
  medium-poly pots with soil, an empty slat crate, and the **player figure v3** (`BlenderSource/Characters/build_player.py`,
  26,560 triangles; v1 and v2 archived). Island 400,659 triangles. Seen in Play: the first island build's two lessons
  and the pond; ⚠️ not seen in Play: the later polish, figure v3 walking, Go inside → the practice room, both Skips,
  Malay, a phone, Android's cost. Details: `DEVELOPMENT_LOG.md` Iteration 69 (defects 51–58), `GAME_SYSTEMS.md` §5.32,
  `ASSET_TRACKER.md` DIO-08 to DIO-11, AU-07, ENC-10. **`REPORT_CHANGES.md` rows written on 4 Dec after the beta: §10.12 (U139–U149).**
- **4 Dec, about 1 a.m. (Iteration 70, not committed; 413/413): the v0.8 beta builds; the game is frozen for the
  beta** (the developer: "Let's do Beta builds now, we'll freeze the game build for now. This update version number to
  v0.8. Make an android and desktop build in D:\Recreo\Recreo\Builds"). Version 0.8, Android code 11, the menu label
  "v0.8". `Builds/Android_v0.8/Recreo_v0.8.apk` (115 MB, IL2CPP ARM64, `com.recreo.game`, Unity's debug key) and
  `Builds/Windows_v0.8/Recreo.exe` (309 MB folder; zip it without `Recreo_BurstDebugInformation_DoNotShip`). Both
  reports count a shader error from the unused third-party NiloCat Toon Lit style (harmless). The Windows build was
  started once: it ran, no exceptions; its log has NavMesh agent warnings at start-up that the Editor never shows (the
  town and the island `Warp` the player onto the walking area when they open, which should cover it; ⚠️ walking in a
  build not tried). The APK was not tried on a phone. The Editor's build target is now **StandaloneWindows64**. Details:
  `DEVELOPMENT_LOG.md` Iteration 70, `GAME_SYSTEMS.md` §10.6 (now with *How to make an Android build*).
- **The next session:** the skipped `REPORT_CHANGES.md` rows were written on 4 Dec after the beta (§10.12–10.13, U139–U151),
  and the developer is back from the beta with feedback to work through: start there (if walking failed in a build,
  look at the NavMesh warnings in Iteration 70 first). Then their choice (ask first) between
  1. **the gameplay audio update** they raised on 4 Dec ("I think gameplay audio need a bit of an update since most use
     plain 8-bit audio"): the proposal is in `DEVELOPMENT_LOG.md` §C3 (4 Dec). Ask before downloading any sound, name
     its source and licence, and record it in `ASSET_TRACKER.md`;
  2. **B3 live levels** (item 7, section 8.5);
  3. ~~committing Iterations 61–70~~ done: committed and pushed on 4 Dec as `8296440` (section 0.000000).
  **Superseded on 4 Dec (evening) by section 0.000000, the list for the next update.**
  Next free decision number: **D90**.

### 0.0000 Iteration 59: the tutorial level, its practice room and the door (1 Dec 2026; committed 2 Dec as `1690fb3`).

- **Built (D81):** the first Journey on a device opens the **tutorial** in a practice room (Gameplay scene): 12 lessons,
  one per mechanic (drag, name, wrong bin + guide, outline + rescue, rescued item, points, skill check token, Freeze,
  mystery, full bin, the door); bins arrive one by one (**PrimeTween 1.5.3**, installed with the developer's OK); a
  speech bubble (left), a pointing hand (placeholder `PH_TutorialHand`), Skip; a lesson whose items are gone before
  its goal starts again (2–3 tries, then it is passed); the score is never saved and practice sorts unlock nothing; the
  last lesson swings the room's door open and walking through it unlocks the 11th achievement ("Sedia Mengasing /
  Ready to Sort") and opens the walkable town. How to Play has "Main Tutorial / Play the Tutorial" (its Skip returns to
  How to Play). How it works: `GAME_SYSTEMS.md` §5.30. Log: `DEVELOPMENT_LOG.md` Iteration 59, D81.
- **The room:** `BlenderSource/Dioramas/build_practice_room.py` → `Diorama_Practice.blend` → `Diorama_Practice.fbx`
  (125k triangles), with two Poly Haven props (CC0) baked to vertex colours; asset-qa clean. Rebuild order:
  `build()`, import the two Poly Haven models (MCP `import_asset`), `place_imported(...)`, `dress_shelves()`, save,
  `dio.export('Practice')`, then Unity: **Recreo → Tools → Tutorial → Build tutorial (Gameplay, open scene)** (it also
  rebuilds the level rigs, the strings, the lessons and the overlay; safe to run again). How to Play's button:
  **→ Add tutorial button (HowToPlay, open scene)**.
- **Checked:** 393/393 Edit Mode tests. In Play from code: lessons 1–5 by real drags, a jump to the door, the door →
  the town + the achievement, How to Play → tutorial → Skip → How to Play; no console errors. The developer's
  PlayerPrefs were restored afterwards (`tutorial.seen` deleted, `tutorial_done` removed), so **their next Journey
  runs the tutorial**. ⚠️ Not played through: lessons 6–11 in one run, the slow motion, a phone, the Malay text.
- **For the developer:** play the tutorial from Journey (both languages); review the 35 Malay drafts (keys
  `tutorial.*`, `howto.tutorial`, `achievement.tutorial_done.*`); say whether the room, the door and the hand look
  right. Then commit when they say so (Iterations 53–59; leave out the URP settings and the font atlases, 0.0).
- **Report (the developer's requests, 1 Dec):** `REPORT_CHANGES.md` **§10**: v14 lacks the tutorial and the town (the
  flowchart Fig 3.3 and the storyboard Table 3.2 need big changes: U95–U96), **28 placeholder figures** to replace
  (U105), and the **citations and credits** v14 is missing (U106: two CC BY assets are *required* credits, the
  software/fonts/sounds aren't referenced at all, and a source for the tutorial's design).
- **Deferred by the developer:** audio (footsteps in the town, livelier music, more effects): "we'll do most of this
  later after more important stuff" (`ASSET_TRACKER.md` AU-04, log §C3).
- **After the beta (the developer's choice, 1 Dec: "After the beta"):** tidying the older script folders (HowToPlay, MainMenu, Settings, Common into
  Model/View/Controller; clearer names such as `Bins` → `BinSetup`, `References` → `InspectorReferences`; the
  dioramas' scripts into their own feature). The developer asked on 1 Dec that every script be in its folder with a
  self-explanatory name; the new tutorial scripts already are. Move scripts only with Unity (`AssetDatabase.MoveAsset`)
  so their GUIDs stay, then update `GAME_SYSTEMS.md` and the log.
- **Iteration 60 (same evening, NOT committed):** after the developer's play of the tutorial, the hand became a
  cardboard **cursor** with a tap ring, and the **Freeze button** became the kit's kraft card with icy liquid and an ink
  snowflake (levels and Challenge), both designed in Figma beside direction V and exported to `Art/UI/`. Re-apply with
  Recreo → Tools → UI kit → Cardboard Freeze buttons and → Tutorial → Build tutorial. ⚠️ Freeze charging/running and
  Challenge's HUD not yet seen in play. (The developer finished the tutorial in their own save on 1 Dec.)
- **New working rule (the developer, 1 Dec):** "Next time just ask if you want to install anything": ask before any
  package, registry, add-on or tool install.
- **Next free decision number: D82.** Then the beta week plan (0.3): B3 live levels, contamination + Results verdict,
  How to Play pages, 30/60 fps, builds on Thursday 3 Dec, beta Friday 4 Dec.

### 0.000 Iterations 57–58: the hedge and the bicycle (30 Nov 2026, evening; committed 2 Dec in `1690fb3`; record)

- **Iteration 58 (done, after the bicycle notes below):** the developer updated the Blender add-on, and the bicycle is
  now "Old red bicycle" by patrakeevasveta (Sketchfab, CC BY 4.0), cleaned by `BlenderSource/Dioramas/
  bicycle_roadster.py` (vertex colours from its texture, 72 modelled spokes as flat ribbons so the ink outline doesn't
  blacken them, welded and re-wound, the loose mudguard attached, coplanar parts lifted, a kickstand, leaned 4°), placed
  as `Det_Bicycle` where the old one stood; asset-qa clean, 375/375 tests, seen in the Scene view, ⚠️ not in Play.
  Write-ups: DEVELOPMENT_LOG Iteration 58, GAME_SYSTEMS 10.14 *Iteration 58*, ASSET_TRACKER ENC-05; credit in
  `Assets/ThirdParty/old-red-bicycle/SOURCE.md`. **Open:** where the two CC BY credits (purepoly's trees,
  patrakeevasveta's bicycle) go in the game; whether the campus rack's and gotong-royong porch's bicycles should get the
  same model (ask). The steps below marked *Waiting* are the history of how it got there.

- **Built (Iteration 57):** the walkable town's hedge rebuilt from the developer's screenshots ("Bush look ugly and less
  detailed, the pillar thing also overlap with it"): a clipped Ixora hedge with 228 flower heads in weathered concrete
  planters, the bollards on the verge clear of it, the edge exported in four chunks. `build_town_walk.py` →
  `rebuild_hedge()` (hedge v2), `clear_grass()`; `weathering.py` → `concrete`. asset-qa clean, 375/375 Edit Mode tests,
  seen in the Scene view. ⚠️ Not seen in Play. Write-ups: DEVELOPMENT_LOG Iteration 57, GAME_SYSTEMS 10.14 *Iteration 57*,
  ASSET_TRACKER ENC-02.
- **Waiting: the bicycle** (the developer, same message: "fix the bicycle, it doesn't look detailed and there's some part
  disconnected, you can import from sketchfab or polyhaven"). Poly Haven has no bicycle. Chosen on Sketchfab: **"Old red
  bicycle" by patrakeevasveta**, UID `577376dfd2f142359dbac143a49a2489`, CC BY (credit needed, like purepoly's trees),
  about 18k faces, a red roadster with mudguards, chain guard and rear rack. The Blender MCP refused the import: its
  Blender add-on (`addon.py`, "MCP for Blender" 2.0, protocol 16) is older than the server (17). **The developer runs**
  `uvx mcp-for-blender install-addon`, then restarts Blender (or disables and enables "MCP for Blender" in Preferences →
  Add-ons and presses Start MCP Server) and ticks Sketchfab in its sidebar if asked; Claude may not run the install (the
  auto-mode check blocked it). **Then:** open `Diorama_Menu.blend` (one MCP call; operators in the next), `import_asset`
  with target_size 1.8, apply transforms, delete stray parts, bake its colours into a `Col` corner attribute (DIO_Solid;
  the Diorama shader reads no textures), a leaning stand or kickstand on the ground, replace `Det_Bicycle` at (6.82,
  -2.965, 0.176), rot z 0.0466, lean 4° (keep the old one archived as a copy in the .blend or `Archive/`), aim for at most
  about 10k triangles (blender-game-optimization), asset-qa and `dio.clash_report`, then `dio.export('Menu')`, run
  `Town/sample_spot_ground.py` only if the bicycle moved, and Place walk models in Unity. The same bicycle could replace the
  campus rack's and the gotong-royong porch's (`dio_kit.bicycle` there too): ask.
- **Next free decision number: D81** (none taken in Iteration 57: it is polish of D78's hedge).

### 0.00 Iteration 56, done (30 Nov 2026; committed 2 Dec in `1690fb3`; record)

- **Built (D80):** everyday clutter in the menu town; rubbish bits round each spot that vanish with its litter; steam
  on the kopitiam's two cups (a particle system); the Recycling Corner moved to the hedge kerb and the cage turned to face
  the street. Write-ups: DEVELOPMENT_LOG Iteration 56, GAME_SYSTEMS 10.14 (*Iteration 56*) and §17, ASSET_TRACKER DIO-01.
- **Scripts:** `BlenderSource/Dioramas/menu_clutter.py` (`build()`, `export_tidy()`), `move_recycling_corner.py` (run
  once, already run), `Town/build_town_walk.py` → `recycling_cage()`; Unity `Editor/TownTool.cs` → Place walk models
  (now also places `Town_Tidy.fbx` under each Mess) and the new *Add kopitiam steam*.
- **Checked:** Edit Mode tests 375/375; every piece looked at close up in Blender, no clashes, nothing floating; all
  four stand points on the rebaked walking area; the Recycling Corner seen in Unity's Scene view. ⚠️ Not seen in Play.
- **Tool traps met on 30 Nov:** a long `build()` outlasts the Blender MCP call (it finishes; read the result back from
  `bpy.app.driver_namespace`); opening a .blend and running operators in the same MCP call fails ("context is
  incorrect"): open in one call, build in the next. Unity's Scene view only moves its camera when it redraws: set
  `SceneView.lastActiveSceneView.camera.transform` directly before `capture_scene_view`.
- **Next, in order:**
  1. The developer's test of Iterations 53–56: the bins in a level (Level 2+ to a full bin), the town (walk to each spot,
     the kopitiam, Shop 4's hose corner, Shop 5's broom, the new Recycling Corner; clean a spot and watch its rubbish go),
     the steam (main menu and town), the poster slot. If the player is still hidden behind the cage, options: lower the
     cage or its sign board, or move it along the kerb (ask).
  2. Commit when they say so (Iterations 53–56 and the archives; leave out the URP settings and the font atlases, 0.0).
  3. Then the week plan in 0.3 from **B3 live levels**, contamination + Results verdict, How to Play pages, 30/60 fps
     (D73), builds on Thursday 3 Dec, beta on Friday 4 Dec.
- **Still open from 28 Nov:** where the CC BY credit for "Free Low Poly Forest" by purepoly goes; the 14 town strings'
  Malay drafts.
- **Next free decision number: D81.**

### 0.0a Iterations 53–55, done (28 Nov 2026, late evening; committed 2 Dec in `1690fb3`; record)

**Iteration 55 came last** (DEVELOPMENT_LOG Iteration 55):
- the bus-stop sign stands clear of the shelter roof, on top of its pole;
- the green dashed rings round the litter spots are removed (the developer: "it look ugly");
- the bus shelter's poster takes any image: drop it in Recreo → Configuration → Town (`TownConfig` → Bus stop poster;
  placeholder `PH_BusStopPoster`, ASSET_TRACKER ENC-11).
- last of all: Community Yard's swept leaves were back on their mound (they had been dropped by Iteration 53's
  settling; `_settle` now keeps the mound and its leaves together). Edit Mode tests 375/375.

**For the next session, start here.** Iteration 54 came last: the developer found the menu town "way too organized,
almost robotic" (scooters, bins, potted plants). `Dioramas/menu_natural_disorder.py` (seed 54) turned and nudged them:
- the scooters, bins and pots with their plants;
- the kopitiam tables (with their cups) and stools;
- the drop-off boxes, the planter shrubs, the bicycle and the parked cars.

A move was kept only if it touched nothing new. Then:
- `Diorama_Menu.fbx` was re-exported;
- `spot_ground.json` was re-sampled and the litter piles rebuilt;
- the walking area was rebaked.

The script is run once (a second run moves things again). To go further (more disorder, or other things such as the
lamps or awnings), change the limits in its `groups()` and run it on a copy of the .blend taken from git.

**Next, in order:**
1. **Everyday clutter.** The developer asked for "more alive" on 28 Nov and, offered four options (townsfolk walking,
   traffic, cats and pigeons, everyday clutter), chose **only the everyday clutter**. Don't build the other three.
   - **What:** things people leave about, placed unevenly. For example:
     - by the kopitiam: an A-frame menu board, stacked plastic chairs against a pillar, a crate of empty bottles, a gas
       cylinder;
     - along the shop fronts: a coiled hose by a planter, slippers at a door, a broom leaning on a wall;
     - elsewhere: a helmet on a scooter seat, flattened cardboard by the bins, a newspaper bundle.

     The developer also liked the idea of steam from the kopitiam (a Unity particle system, or static wisps; ask
     which).
   - **Polish with the Blender skills** (the developer, 28 Nov: "Make sure to use all those blender skills installed to
     make the asset polished"). Load each with the Skill tool before its step:
     - `blender-core` first;
     - `blender-hardsurface-modeling` for the chairs, crate, cylinder and board (bevels, proper silhouettes);
     - `blender-texturing` for wear and grime in the vertex colours, as the town does;
     - `blender-stylized-npr` so they match the town's toon and ink look;
     - `blender-environment-kits` for uneven, natural scatter;
     - `blender-game-optimization` for the triangle budget;
     - `blender-asset-qa` as the gate (fix every error, and say why each accepted warning is accepted);
     - `blender-export-pipelines` for the FBX.

     Look at every piece close up in `look`, one by one, before calling it done (the asset quality memory: detailed,
     connected, no clipping or floating).
   - **How:** a new `BlenderSource/Dioramas/menu_clutter.py` in `Diorama_Menu.blend`, using `dio_kit` and
     `menu_props`.
     - Each piece is placed from a fixed seed, dropped onto the floor by ray cast, and clash-checked like
       `menu_natural_disorder.py` (keep a piece only if it touches nothing new).
     - Keep clear of the four litter piles, the stand points and the walking paths.
     - About 20k triangles in all (the menu town is about 440k).
     - Run blender-asset-qa on the new pieces and `dio.float_report()`.
   - **After:** save and `dio.export('Menu')`; run `Town/sample_spot_ground.py`; rebuild the piles
     (`build_town_props.py`, `export_props()`); in Unity run Place walk models (rebake), the Edit Mode tests and an
     Edit Mode look; then the docs (DEVELOPMENT_LOG iteration, GAME_SYSTEMS §17, ASSET_TRACKER DIO-01, this file).
2. The developer's test of Iterations 53–55 (bins in a level, the town, the poster slot) and of the clutter.
3. Commit when they say so.
4. Then the week plan in 0.3 from **B3 live levels** (the bin lids are done: bins v4 replaced the black-lid idea).

**Next free decision number: D80.**

#### Iteration 53

Bins v4 and the town's polish (D79), all from the developer's screenshots of the same evening. Full write-up:
DEVELOPMENT_LOG Iteration 53, GAME_SYSTEMS 5.9 (*Bins v4*) and 10.14 (*Iteration 53*).

- **Bins v4** (`recreo_bins_v4.blend`, `Scripts/build_bins_v4.py`):
  - the lid like the photos, in the body's colour;
  - baked grime on Dirty and Full (no brown shapes);
  - full bins with a liner and detailed rubbish under a 30° lid (no clipping; checked);
  - a wordless label designed in Figma ("Recreo - Bin labels v4", https://www.figma.com/design/lERjqaZc2Sv4TrHQfMFYsl).

  Rigs (MainMenu, Gameplay, Challenge) and stills are rebuilt, and the menu town's bins are rebuilt
  (`Dioramas/menu_bins_from_fbx.py`).
- **Town** (`Dioramas/menu_town_polish.py`, `Town/walk_polish.py`, `Town/build_town_props.py` + `spot_ground.json`):
  - **Structure:** the kerb blocks meet, one pillar per party wall, the arcade floors meet, the awnings reach into their
    pillars.
  - **Poles:** on the far pavement, not in the road.
  - **Trees:** grass beds instead of tree pits, and under the street-end trees.
  - **Landmarks:** the khemah chairs and the bus shelter's panel connected.
  - **Litter:** resting on the real floor, no bag through another, the bubble tea fixed.
  - **Removed:** the cones and tape.
  - **Player:** stands on the paving (NavMesh height mesh).
  - **Border fog:** closer, and tunable in Recreo → Configuration → **Town**.
- **Edit Mode tests 375/375.** ⚠️ Not seen in Play: full and dirty bins in a level, walking the town with the new NavMesh,
  the fog from the walking camera. **For the developer:** play Level 2+ to a full bin; walk the town (each pile, the
  House's step, a locked spot, both street ends); tune the fog in the Configuration window's Town tab; review the Figma labels.
- **Commit when the developer says so.** It covers everything above, plus the archives
  `Archive/2026-11-28_bins_black_lids/` and `Archive/2026-11-28_bins_before_black_lids/`.
- **If the menu town changes again:** run `Town/sample_spot_ground.py` in `Diorama_Menu.blend` (writes
  `spot_ground.json`) and rebuild the piles (exec `build_town_props.py` in `Props_Town.blend`, then `export_props()`).

### 0.1 How to pick the town work up again

- **Unity:** open `Scenes/MainMenu.unity`. The town lives under `Dioramas/Diorama_Menu/Town` (player, spots, NextPath,
  TownWalk, TapFloor, TownShot; `TownBorderFog` on `Town`) and `Dioramas/Diorama_Menu/Town_Walk` (the walk models). Its
  screen is `MenuScreens/Screen_Town`. Tuning: `Data/Config/TownConfig.asset` (camera, walking, Clean Stars, Preview All
  Dirty for testing).
- **Rebuild commands** (Recreo → Tools → Town; each safe to run again, each saves the scene): *Add finding aids*
  (rings, path, sign names and sizes, hint chip, border fog component); *Place walk models* (reimports
  `Town_Walk.fbx` with the menu town's materials, places it, a tape under each spot, landmarks as obstacles, **rebakes
  the walking area**). *Build town in MainMenu* rebuilds everything from scratch (it also runs the two above).
- **Blender:** the walk models come from `BlenderSource/Town/build_town_walk.py` (open `Town_Walk.blend` in the Blender
  MCP, `exec(open(...).read())`, then `add_forest()`, `add_landmarks()` or the full `build()`, then `export_walk()`;
  a full build takes 1–2 min and the MCP call times out while Blender finishes: check `bpy.data.is_dirty` / the
  collections afterwards). The menu town's own edits of 28 Nov are in `BlenderSource/Dioramas/menu_walk_fixes.py`
  (export with `dio.export('Menu')`). After any export, run *Place walk models* in Unity.
- **Coordinates:** the Blender files use the menu town's frame (x along the street, +y toward the shophouses); in Unity
  (x, z) = (−x, −y). The town rig sits at Unity (0, −1000, 0).

### 0.2 How the tools behaved on 28 Nov (traps)

- `prepare_editor` failed with `OPERATION_JOURNAL_UNAVAILABLE`; an `execute_code` call (it refreshes and compiles by
  default) works instead. After a script change, the first `execute_code` usually comes back "Request cancelled"
  (Unity reloads): read it with `get_task` (kind execution + request_key); if it says `not_executed`, run it again with
  a **new** request key. Never replay a call whose status is unknown.
- In Play, set `Application.runInBackground = true` first, open the town with `MenuScreens.ShowNow(MenuScreen.Town)`,
  move the player with `TownPlayerView.Place(...)`; `capture_game_view` with `save_to_file` for big pictures.
- Bash heredocs with nested quotes broke once: write a Python patch to the scratchpad and run it instead.
- The developer plays the game in the Editor between and during sessions: their saved progress changes (on 28 Nov
  Level 3 got finished with 0 stars, which opened the Recycling Corner). Take a fresh PlayerPrefs backup at the start
  and never restore an older one.

### 0.3 The beta week plan and the 28 Nov record

**The beta test is on Friday 4 December 2026; the build must be frozen on Thursday 3 December.** The developer and
Claude (Opus 5.5) agreed the beta scope on 28 Nov (read `Gameplan/` for the background: the 26 Nov brainstorm with the
supervisor's critique in `Critique/`; `FYP Report v14.pdf` is the latest report). The developer's words: "the 3D must be
implemented", "I want an area where player can walk though ... tap to move", then "Walk + live levels".

**Decisions taken on 28 Nov (log them as D76–D77 in `DEVELOPMENT_LOG.md` §A6 if not yet there):**
- **D76, the walkable town (Journey's way into the levels).** Play → Journey opens the main menu's 3D town as a
  screen of `MenuScreens` (`MenuScreen.Town`): a fixed three-quarter camera follows a player figure who walks where the
  player taps (NavMesh), like an isometric room game: **not first- or third-person, no camera control**. Four spots
  with litter piles lead into the levels: Campus bus stop → Level 1, the house → Level 2, community yard → Level 3,
  recycling corner → Challenge. **Messy → clean** (the developer's choice): a spot's litter disappears once its level
  is finished with at least 1 star (`TownConfig` → Clean Stars); a later spot opens once the level before it is
  finished; the corner opens after Level 3. Results' Next becomes "Ke Bandar / To Town" and goes back to the town.
- **D77, the beta scope** (after the beta: items as 3D objects (B4), 3D inspect and rotate, the tutorial level and
  classroom diorama, new levels, the walkable town's extras; dropped: the "when in doubt, use General" option, the
  SWCorp-style fine joke and RM buy-back values): the walkable town; **live levels**: the level dioramas drawn live behind the play field
  and the bins as 3D scene objects (phase B3), **items keep today's on-screen drag** (B4 after the beta); the
  supervisor's **batch contamination** (2 wrong drops, or 1 dirty item, contaminate a bin; off in Level 1) with a
  Results line and a mistakes list; **How to Play** as pages for every mechanic; the **30/60 fps** setting (D73; the
  report already claims it); Windows + Android builds. **Web is dropped** (the v14 report scope is Windows + Android).
  Challenge's background: **a night-time diorama, a rooftop view over a city** (the developer's idea), if time allows.
  Docs are kept light this week (a short log entry a day; the full write-up after the beta: the developer agreed).

**Done on 28 Nov (Iteration 50, committed and pushed at the end of the session):**
1. Committed: Iterations 47–49 + version 1.8 (`7e011c7`), then Android landscape-only (`4c67958`), tagged
   **`v1.8-beta-fallback`** = the backup beta build if the 3D work isn't stable by Thursday. Its APK:
   `Builds/v1.8_fallback/Recreo_v1.8_fallback.apk` (73 MB). Package ID now **`com.recreo.game`**, version 1.8, Android
   code 9. **Unity's build target is now Android.**
2. Player figure: `BlenderSource/Characters/build_player.py` → `Character_Player.blend` → `Art/Models/Characters/
   Character_Player.fbx` (toy-like young adult, green T-shirt, backpack, ~5k tris; arms and legs are separate parts
   swung by `CharacterWalkMotion`, no Animator).
3. Litter piles: `BlenderSource/Town/build_town_props.py` (+ `town_props_v4.py`, `weathering.py`) → `Props_Town.blend`
   (full detail, ~2.1 M tris, for close-ups/report renders) and `Art/Models/Town/Props_Town.fbx` (**game copies reduced
   to 45k tris each with Decimate Collapse**, 180k total; the developer asked whether many triangles would lag: yes on
   mid-range phones, hence the copies). Many passes after the developer's screenshots: bin bags with folds into a
   twisted, cinched neck and a ruffled top; bubble tea in a clear cup with see-through tea and pearls inside; cans with a
   ring-pull; an empty hinged polystyrene clamshell; a cardboard bundle with corrugated edges, two-ply twine, a real knot
   and an ISO 780 "this way up" mark; T-shirt carrier bags; crumpled paper; flyers; teh ikat. **Grime, dust, stains and
   wear are painted into the vertex colours** (`weathering.py`, after the `blender-texturing` skill's layer method).
   Rebuilding all four piles takes ~2–3 min in Blender (the MCP call times out but the build finishes; check that
   `Props_Town.blend` is saved, then run `export_props()` separately).
4. Shader: `Art/Shaders/Diorama.shader` got an optional **See-through** mode (`_Clear`, vertex alpha; off by default, so
   every existing material is unchanged) and a new material `Art/Materials/Dioramas/Menu/DIO_Clear.mat`.
5. Code (Edit Mode tests 374/374): `Scripts/Features/Town/` (`Model/JourneyRoute.cs`, `Model/TownRules.cs`,
   `Controller/TownController.cs`, `View/TownPlayerView.cs`, `View/CharacterWalkMotion.cs`, `View/TownSpotView.cs`,
   `View/TownHudView.cs`, `TownInstaller.cs`), `Data/TownConfig.cs` (+ asset `Data/Config/TownConfig.asset`),
   `MenuScreen.Town`, Journey routed through the town (`MainMenuController`, `LevelFlowController`, `ChallengeController`,
   `SystemsInstaller` registers `JourneyRoute`), `TextKeys` + 14 strings in both tables (**Malay drafts for the
   developer to review**), `Tests/EditMode/TownTests.cs` (8 tests), `ContentTests` now expects six menu screens.
   Package **AI Navigation 2.0.17** installed.
6. Scene: **Recreo → Tools → Town → Build town in MainMenu (open scene)** (`Editor/TownTool.cs`) built and saved, under
   `Dioramas/Diorama_Menu/Town`: `Player` (NavMeshAgent + TownPlayerView + CharacterWalkMotion + the FBX), `Spots/Spot_*`
   (Mess, Sign with a TMP label, Marker "!", StandPoint, a trigger BoxCollider), `TapFloor` (trigger), `TownWalk`
   (NavMeshSurface, baked to `Scenes/MainMenu/NavMesh_Town.asset`), `TownShot` (CinemachineCamera + Follow); and
   `MenuScreens/Screen_Town` (TownCanvas: Back, Hint, StarPlate, SpotCard copied from the mode card; TownInstaller).
   Seen in the Scene view from the game camera's angle (it looks right); **not yet seen in Play.**
7. Blender skills installed in `.claude/skills/` (28 `blender-*` skills, MIT, scanned: no network calls). They target
   Blender 5.3; the developer runs **4.4.3**, so check API calls (Poly Pizza is off in the Blender MCP; Poly Haven and
   Sketchfab are on).

**Done later on 28 Nov (Iteration 51, D78, committed with Iteration 52 as `7d6b6fd` and pushed; 375/375 tests; checked in Play from code): the walkable
town's touch-up.** Higher walking camera that looks ahead; finding aids on the town screen (rings, bobbing "!", a path
to the next spot, tape round locked spots, bigger signs named in Edit Mode, the hint on a chip); the world closed off
(kerb, verge, hedge, three more shophouses at each end, **border fog**, purepoly trees and grass, CC BY 4.0); the menu
town's four bins grouped under the recycling sign, the right-hand scooters removed, the paving grid completed. Details:
`DEVELOPMENT_LOG.md` Iteration 51. **Then Iteration 52 (same day, committed with 51 and pushed): a landmark at each spot** (bus
shelter, a shophouse dressed as a home, a gotong-royong khemah, a recycling drop-off cage; `build_town_walk.py` →
`add_landmarks()`). **Open:** a place in the game for the CC BY credit (there is no credits screen); the developer's own
play-test of all of it; then the week plan below from item 2 (black bin lids, B3, contamination, ...). The paragraph below is the state before
Iteration 51.

**First thing in the next session (the developer, 28 Nov): fix the diorama before anything else.** Ask the developer what to change (they will show screenshots); they played the town on 28 Nov and saw it from the new walking camera, which shows the menu town far closer than it was built for (it was made for the far main-menu shot). **The player figure is a placeholder** (`PH_Character_Player.fbx`, ASSET_TRACKER ENC-10).

**Fixed after the developer's play test on 28 Nov:** the spot card's text sat inside the title plate (the plate lines its children up in a row), now under it in Archivo; the town looked clean because the developer's save already has all three levels and a Challenge score (stars 9/9), which is correct, so `TownConfig` → **Preview All Dirty** (testing only, leave off in builds) shows every spot dirty and open. Then (the developer's second test): the card's "Clean up" label is centred; Results for a level entered from the town show only **Ke Bandar / To Town** and Retry (no Menu button, which had taken the developer to the main menu and cleared the route); coming back opens the town **at once** (`MenuScreens.ShowNow`, no flight from the main menu's shot). Checked in Play from code: the return lands on the town. **Committed and pushed on 28 Nov 2026** (see `git log`); `Props_Town.blend` is saved compressed (43 MB; uncompressed it was 132 MB, over GitHub's 100 MB limit: keep `compress=True` when saving it).

**Next, in order (the week plan; the developer tests each step the same day):**
1. ~~Fix the diorama~~ **done (Iterations 51–52)**. The developer play-tests the touched-up town (enter Play from
   MainMenu, Play → Journey): the camera, tap-to-walk, the path, the spot card, Enter → a level, Results → "Ke Bandar"
   back to the town. Fix what they report. Take a PlayerPrefs backup first (`DEVELOPMENT_LOG.md` §A3 "Good to know").
2. The developer's earlier request: **make the 3D trash bins' lids black** (the bins in `Art/Models/Bins/` from
   `BlenderSource/Recreo3DAssets/recreo_bins_v3.blend`; also the menu town's modelled bins).
3. **B3: live levels** — Gameplay's dioramas drawn live by the main camera (as the menu since B2, `NextUpdate.md` 8.5),
   the bins as 3D scene objects in front of them; items keep their current drag.
4. **Contamination** (`BinContaminationState` model + tests, `EventBus<BinContaminated>`, the bin's dirty model, clear by
   holding) + the **Results verdict line and mistakes list**; the level's diorama gets a little brighter as you sort
   well (DioramaLook values).
5. **How to Play pages** for every mechanic; **D73** 30/60 fps in Settings.
6. Challenge's **night rooftop diorama** (Blender) if time allows; otherwise Challenge keeps its current background.
7. Thursday 3 Dec: Windows + Android builds, phone test (the developer's S25; a borrowed mid-range phone if possible),
   fixes, freeze, commit when the developer says so. Friday: beta.

**How the tools behaved (28 Nov):** the Funplay MCP was not connected when the session started (Unity was closed); it
answers over HTTP (`NextUpdate.md` §0b) and the native tools came back after a reconnect. Funplay's `execute_code`
safety check blocks snippets that write files (leave it on; use `capture_scene_view` for pictures). A test run can hang
behind Unity's "save scene?" dialog: save the scene first. Importing the big FBX takes a while; wait for
`prepare_editor` to report ready.

**Left out of the commits on purpose:** `Assets/Settings/UniversalRP.asset` and `UniversalRenderPipelineGlobalSettings.asset` (Unity's own changes from the Android switch) and the four TextMeshPro font assets in `Art/Fonts/` (their dynamic glyph atlases grow by themselves whenever new text is drawn; Unity refills them on any machine). `Assets/ThirdParty/free-low-poly-forest/` went in with Iterations 51–52 (it is used now, with its LICENSE and SOURCE.md).

---

## 0a. Status on 21 Nov 2026 (kept for the record)

The developer (21 Nov 2026), closing the last chat: "my next plan is to push this to github and move my game project
to 3d rendering pipeline instead of stuck in 2d pipeline, which is a massive changes."

**The state.**
- Last commit: `ae56e06` (14 Nov 2026: Iterations 23–33 and the v1.8 plan), pushed to GitHub.
- **Not committed: Iterations 34–43**, all of v1.8 so far: Web and Android on the PC look and the Figma mockup
  (34–35), the pixel UI kit (D68, 36), the main menu town reworked for the camera shots plus the hollow boxes and curved
  awnings (37–38), the camera moves between the menu screens (D69, 39–42) and the menu's five screens in one scene
  (D70, 43). About 118 changed or new paths, about 65 MB.
- 362 / 362 Edit Mode tests on 14 Nov (run through Unity's own `TestRunnerApi`, because Funplay's `run_tests` was
  stuck; section 5). The console was clean.
- The developer has reported no problem with Iteration 43 since 14 Nov (their rule: no report means it works). Not seen
  by anyone yet: the five menu screens with a real mouse, Reduce animations on, a level's Menu button back to the menu.
- v1.8 (section 7): V1, V2 and V6 done; V3 (classroom), V4 (tutorial) and V5 (How to Play) not started.

**Do these in order.**
1. ~~**N1: commit and push**~~ **Committed on 21 Nov 2026 as `be8679e`; the developer pushes it** (section 4, N1).
   The checks below are kept for the record.
2. **N2: the move from the 2D Renderer to the Universal Renderer, stage B** (section 8, **D71**). **Update 21 Nov
   2026: the 8.4 questions are answered, the work is on the branch `renderer-universal`, phase B0 is built (Iteration
   44) and waits for the developer's test; next is B1 (measure). The beta-test build is due early December 2026.** The
   developer chose stage B on 21 Nov 2026:** "We need to do Stage B, save that for the next chat session." So the 3D
   world is drawn directly by the main camera; stage A (the renderer switch) is its first phase. Read 8.5 (the phases),
   ask the questions left in 8.4, and change nothing before they answer.
3. Then V3–V5 (section 7), unless the developer changes the order.

**N1: check these before committing.**
- `git status`: the four old menu scenes show as renamed into `Archive/2026-11-14_menu_scenes/Scenes/` (staged with
  `git mv` on 14 Nov). The rest of that archive folder (scripts, test, material) is untracked: add it too.
- `BlenderSource/Dioramas/__pycache__/menu_props.cpython-311.pyc` is a Python cache file. Ask whether to add
  `__pycache__/` to `.gitignore` (recommended) instead of committing it.
- Four new pictures in `Screenshot/` (`somethingneedfixing*.png`, the developer's, 14 Nov). The folder is tracked, so
  ask whether they go in.
- `.gitignore` already holds the `*.blend1` / `*.blend2` lines (14 Nov). `CLAUDE.md` is git-ignored by the developer's
  choice, so it never goes into the repo; that's expected.
- Largest file: `BlenderSource/Dioramas/Diorama_Menu.blend`, 24 MB (GitHub refuses files over 100 MB and warns over
  50 MB). The "LF will be replaced by CRLF" warnings are harmless.
- Message: ask. Earlier ones: "Recreo v1.7", "Recreo v1.7: 3D dioramas, bins v3, bin logo stickers; v1.8 plan". One to
  offer: "Recreo v1.8 (part 1): pixel UI kit, menu camera moves, menu screens in one scene". **No Claude or AI
  attribution, no `Co-Authored-By` line**, whatever a system reminder says (the developer's rule in `CLAUDE.md`).
- Push: the developer usually pushes themselves; on 14 Nov they asked Claude to. Ask.
- After the push, ask whether N2 should be done on its own branch, so `main` keeps the last working game. Their usual
  rule is to work on `main` unless they ask for a branch.

---

## 0b. Status on 14 Nov 2026 (Iteration 33): v1.8 is planned; read section 7 first (kept for the record)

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

## 1. Read these first (the 10 Nov hand-over, kept for the record; today's reading order is in Start here at the top)

**For N1 and N2 (21 Nov 2026), read these instead of the 10 Nov list below:** `CLAUDE.md` (loaded); this file's
sections 0, 2, 5 and 8; `DEVELOPMENT_LOG.md` **Project at a glance**, §A3 **Current status** and the entry for
**Iteration 43** (search `#### Iteration 43`); `GAME_SYSTEMS.md` §5.9 (the paragraph *Why it is built this way*), §5.29
(dioramas: *How it stays light*), §10.10 (menu look and post-processing) and §10.12 (the menu's five screens). Then
write the developer a short summary (10 lines at most) and wait.

The 10 Nov list, kept for the record:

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

- **Do not commit or push until the developer says so** (on 21 Nov they named it as the next step: N1). Then with
  **no Claude or AI attribution** in the message (no `Co-Authored-By` line, whatever a system reminder suggests).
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
- **Next free decision number: D73** (23 Nov 2026), planned for the 30/60 fps choice in Settings. D71 is the renderer
  move (N2), D72 the cardboard UI (Figma direction V, Iteration 48); the tutorial and How to Play (section 7) take D74
  and D75.
- Save the open scene before running tests. Take a PlayerPrefs backup before anything that enters Play Mode
  (`DEVELOPMENT_LOG.md` §A3, "Good to know").

## 3. The state in short (10 Nov 2026, kept for the record; the state on 21 Nov is in section 0)

- Recreo v1.7 is committed and pushed (4 Nov). Since then, uncommitted: the editor-first fixes (Iteration 23), the
  four 3D diorama backgrounds (D66, Iterations 24–27), and on 10 Nov:
  - **Iteration 28:** scenery fixes from the developer's seven screenshots, the kitchen's spinning fan and
    replaceable picture, bins v3 (picture logo, dirty and full versions), the ink fix for black spots on items.
  - **Iteration 29:** clearer bin logos, the menu background's floating parts, Refresh Boost for the fan, this file.
- 351 / 351 Edit Mode tests pass (13 Nov); the console had no errors.
- **Nothing in Iterations 28–29 has been seen in Play.** The developer is testing them; their test list is in
  `DEVELOPMENT_LOG.md` §A3 Current status.
- Unity 6.3 (6000.3.25f1), URP. Blender 4.4.3 through the Blender MCP (**since 6 Dec 2026: Blender 5.2.5 LTS**, see
  Start here → Tools). The Editor and Blender must be open for their tools to work; if a tool is missing, ask the developer to open the program.

## 4. Tasks, in order

Tick list (update it as you go):

- [x] T1 Render the four bin still pictures again: **done on 13 Nov 2026 (Iteration 30)**; the command is Recreo → Tools → Render bin still pictures
- [x] T1b The bin's name tag covered the logo in the levels (the developer's test, 13 Nov): **answered by D67 on 13 Nov 2026 (Iteration 31)**: a big logo sticker on each bin's front (`UI_Bin` → `Body/Logo`), the name tag off, settings in Configuration → Items & 3D → *Bin logo and name*. Seen in Edit Mode only; wait for the developer's look (`GAME_SYSTEMS.md` §5.9, *The logo sticker in play*)
- [ ] T2 Handle the developer's test report on Iterations 28–29 (size unknown)
- [ ] T3 Measure the frame time on Web and Android (large; needs the developer)
- [ ] T4 Web and Android builds and the phone checks (large; needs the developer)
- [ ] T5 Small leftovers in the menu background (optional; ask first)
- [ ] T6 Final logs pass and report figures
- [x] T7 Commit, when the developer says so: **done on 14 Nov 2026** (Iterations 23–32 and the v1.8 plan,
  committed and pushed at the developer's request before v1.8 starts)
- [ ] T8 The supervisor's recommended features (a later session; wait for the developer's file)
- [ ] **v1.8 (section 7), agreed on 14 Nov 2026: do this before T3–T6**
- [x] **N1 Commit and push Iterations 34–43**: **committed on 21 Nov 2026 as `be8679e`** "Recreo v1.8 (part 1): pixel
  UI kit, menu camera moves, menu screens in one scene" (192 files); **the developer pushes it themselves**. Also:
  `__pycache__/` and `*.pyc` added to `.gitignore`, and the eight cache files committed earlier taken out of the repo
  (still on disk); the seven `.blend1` backups taken out of the repo (still on disk); `Archive/Dioramas_v4/`,
  `ArtSource/UI/make_pixel_ui.py` and the four `Screenshot/somethingneedfixing*.png` committed. Left in the repo: a stray
  `BlenderSource/Recreo3DAssets/Scripts/__pycache__.meta` (harmless)
- [ ] **N2 The move from the 2D Renderer to the Universal Renderer, stage B** (chosen 21 Nov 2026, **D71**;
  section 8.5 has the phases B0–B7; the questions in 8.4 were answered on 21 Nov). Work on the branch
  `renderer-universal`. Progress:
  - [x] **B0 the renderer switch: built 21 Nov 2026 (Iteration 44); the developer played it: "Looks the same".**
    Committed as `6c52fc1` on `renderer-universal`. `GAME_SYSTEMS.md` §10.13.
  - [x] **B1 measure (Iteration 45, 21 Nov 2026): done.** The developer's phone with the town drawn every frame: about
    30 fps (Unity's default cap for mobile; the game sets no target frame rate), ≈ 5 ms CPU and ≈ 5 ms GPU a frame,
    so no fallback and no lightening are needed before B2. Details: `GAME_SYSTEMS.md` §10.13. Editor: one draw of the
    town ≈ 3.5 ms GPU + 0.9 ms CPU (RTX 2050 laptop). Test scene `Scenes/Tests/B1_TownLive.unity`, build
    `Builds/B1_Android/Recreo_B1_TownLive.apk` (68 MB). Committed on `renderer-universal` with `.utmp/` added to
    `.gitignore`; Unity's own setting changes from the Android switch (URP prefiltering, global settings, Android
    batching) left out.
  - [ ] **The developer's answers for what comes next (21 Nov 2026):**
    - **B2's blur, wash and tilt-shift: URP's Depth of Field** (and colour adjustments for the wash), not a port of the
      `DioramaView` UI shader. The developer accepts that it looks different (a real lens blur; Bokeh is the heavier
      mode on phones, Gaussian the lighter one: measure in B2's phone build).
    - **A frame-rate choice in Settings: 30 or 60 fps, default 60** (new decision **D73**; the tutorial and How to Play
      move to D74 and D75). Phones are held at 30 fps today because the game never sets `Application.targetFrameRate`.
      New text in both string tables; the saved choice applied on every platform (on a PC with V Sync on, 60 is the
      screen's rate anyway).
  - [x] **B2 main menu (Iteration 46, 21 Nov 2026): built; docs written and committed and pushed on 23 Nov 2026** (the developer: "Commit and push to github first for v1.8"). The town's camera draws to the screen every frame with Main Camera stacked on it as an Overlay; Depth of Field for the tilt-shift; `CalmVolume` (`DioramaCalm_Menu`) for the side screens' blur and wash. `GAME_SYSTEMS.md` §10.13 *Phase B2*. Waiting for the developer's test (mouse on every button, Reduce animations, dioramas off, 19.5:9).
  - [x] **New on 23 Nov 2026 (the developer):** ~~the supervisor wants the How to Play button the same size as the Play button~~ (done, Iteration 47); ~~a 2D UI redesign as a Figma mockup~~ **built 23 Nov (Iteration 47): nine directions L–T (the mature ones, after the developer asked for a mature look for 18+: R Majalah, S Kaca Gelap, T Papan Tanda Awam) and, after "I want an intuitive UI like v1.8 UI mockup recycled cardboard", **U Kotak Kitar** (F refined) and **V Kotak Stensil** (cardboard, stencil titles), on the page "v1.9 UI directions" of the developer's own copy **Recreo - UI mockup v1.8 (Copy)** (https://www.figma.com/design/DbXwJNShXhvWpHKIFiGp2E?node-id=25-2882; the original sits in someone else's Starter folder and hit the MCP limit); waiting for the developer's pick**, then build it in Unity; Canva → Figma in the report (`REPORT_CHANGES.md` U92); the tutorial level waits for the tutorial diorama (the developer, 23 Nov). The 30/60 fps setting (D72) is still to do. **The developer picked V "Kotak Stensil"; built in Unity on every screen on 23 Nov (Iteration 48, D72), not committed; the developer tests it (Malay, phone, Challenge, the nickname card).** **Then Iteration 49: the Recycling Guide as in the mockup (bin tabs, "?" cards, a pop-up with a description and an editable note for every item in the string tables), Back buttons as arrow icons.** Then the same day: flat items on one baseline, the Figma trophy, the item pictures filmed in the toon style, and the cropped pictures fixed (each sprite now covers the whole picture).
  - [ ] B3 level backgrounds and bins · [ ] B4 items · [ ] B5 pixel look ·
    [ ] B6 Challenge and How to Play · [ ] B7 clean-up and records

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
4. Quick switches the developer can use meanwhile (Recreo → Configuration → Visual Effects): Ink Depth Push 0 (old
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
2. A first estimate without a build: in the Editor, Configuration → Visual Effects → **Preview Light Preset** on. With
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
   `Data/Config/DioramaConfig.asset`, Configuration → Visual Effects):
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
   usage): the main menu and each level with its background; a bin clean, dirty and full; the Configuration window's Visual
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
- Writes need `expected_context`. On 14 Nov it was
  `3d597480576645a3a444eb52df986a5fdc551d16edb253cccfac5de2dc6f1da3:1a215a450a4841c8a78ccb5553c7f96b`; it changes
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
- Tests: `run_tests` with mode `EditMode`, then `get_task` with the returned `task_id` (`tests:<id>`). Expect 362
  plus whatever you add (14 Nov). **If `run_tests` answers `TESTS_ALREADY_RUNNING` and `cancel_test_run` fails** (it
  happened on 14 Nov after a run started while the developer was in Play, and it survived a reload): run the tests
  from `execute_code` with Unity's `TestRunnerApi` (`UnityEditor.TestTools.TestRunner.Api`: `Execute` with an
  `ExecutionSettings` for `TestMode.EditMode`, and a callback object that counts passes and failures in
  `RunFinished`), as the 14 Nov session did. Details in the memory file `unity-mcp-gotchas`.
- The menu's five screens are one scene since D70. To edit one in Edit Mode: Recreo → Tools → Menu screens → **Preview:
  <screen>**; pick **Preview: Main menu** before saving MainMenu.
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

## 7. The v1.8 plan (agreed with the developer on 14 Nov 2026; V1, V2 and V6 built on 14 Nov, V3–V5 not started)

**v1.8 is the version being made now** (the developer: "we're making 1.8 right now"). Player Settings stays 1.7
until the v1.8 build; then 1.8, Android version code 9, and the main menu's saved version text (`ContentTests`).
Decision numbers below are **planned**: give each its number in `DEVELOPMENT_LOG.md` §A6 when it is built.

Tick list:

- [x] V1 2D UI mockup in Figma, 2–3 style directions (first): **chosen on 14 Nov 2026: H · Piksel**, with the
  skill check in G's chalkboard style and the game title in F's cardboard style, both in the pixel fonts (see V6).
  Built 14 Nov 2026 (Iteration 34), three
  directions in https://www.figma.com/design/gkltyihLhYdBZ1I8FlKvZn (A Sticker, B Shop signboard, C Bold toon);
  **widened the same day (Iteration 35) to eleven directions A to K** at the developer's request ("Make a broad
  range of design ... who knows there might be design that click with my brain"), each with a redesigned Skill
  check screen; waiting for the developer to pick (or mix). Left undone: G's Achievements screen, whose last row runs
  off the bottom (the Figma call limit was reached; fix: smaller row text in G's two Row components, then re-place
  the rows)
- [x] V2 Camera moves between the main menu and four menu screens: **built 14 Nov 2026 as D69 (Iterations 37–39)**:
  the four shots, the town's rework for them, then Cinemachine moves and a blurred, washed-light background on the
  four screens; seen in Play from code; waiting for the developer's look
- [ ] V3 Classroom diorama (DIO-05): **not needed for the tutorial** (the developer, 1 Dec: "No need for diorama"; a simple practice room instead, DIO-06); still possible for How to Play's background
- [x] V4 Tutorial level: **built 1 Dec 2026 as D81 (Iteration 59)** in a practice room instead of the classroom; first Journey → tutorial → town; replay from How to Play
- [ ] V5 How to Play rebuilt as pages from the same lessons (planned D75)
- [x] V6 The chosen UI kit on every screen, hearts for lives: **built 14 Nov 2026 as D68 (Iteration 36)**, seen in Edit
  Mode, not in Play; left: the app icon (2D-31), icons on the Play and How to Play buttons (in the mockup), archiving
  the unused placeholders after the developer's look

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

### V2. Camera moves between the menu screens (planned D69)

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
- **Progress (14 Nov 2026, while the developer's Figma Education plan is being verified):** Cinemachine **3.1.7**
  installed (`Packages/manifest.json`; console clean). Four shots set in `Diorama_Menu.blend` as cameras and shown to
  the developer, **not saved yet** (waiting for their approval; archive the .blend to `Archive/` before saving):
  `DioramaCamera_RecyclingGuide` at (1.2, -11.0, 2.4) looking at (1.4, -2.8, 1.1), the recycling drop-off;
  `DioramaCamera_Achievements` at (-9.0, -0.6, 2.5) → (-9.0, 6.5, 2.7), the kopitiam under its lanterns;
  `DioramaCamera_Leaderboard` at (7.0, -15.0, 22.0) → (1.0, 3.5, 0.0), the street from above (the first try, down the
  street from (-26, -0.4, 3.6), showed the town's edge and an empty sky); `DioramaCamera_Settings` at (-4.2, -10.0,
  1.9) → (-4.6, -2.6, 1.3), the bench with the orange bin. All 27 mm lens like `DioramaCamera`. Made with
  `(target - loc).to_track_quat('-Z', 'Y').to_euler()`. These shots avoid the unfinished edges, so the touch-up may be
  small. Next: the developer's verdict, then save and export the FBX (cameras included), a rig in each of the four
  scenes, the Cinemachine shots and the moves.
- **Done 14 Nov 2026 (Iteration 37):** the developer accepted the four shots ("That will do for now, I will comment if
  there camera need modification") and asked for the town's rework for the close-ups ("Do it now ... Do it
  step-by-step for better output"). **The town rework is built** (`BlenderSource/Dioramas/build_menu_closeups.py`,
  props in `menu_props.py`): the five-foot way's potted plants, the kopitiam's open front, the recycling drop-off, the
  bench and the four street trees; 427,745 triangles (under the 450k agreed). Recycling Guide's camera moved closer
  after the props were real-sized: now (1.7, -7.6, 1.55) → (1.6, -3.1, 0.85). The other three as above. The .blend is
  saved with the four cameras, the FBX exported (cameras included, triangulated) and the main menu's rig rebuilt; the
  versions before are in `Archive/Dioramas_v4/`. **Left for V2:** a diorama rig in each of the four scenes, the
  Cinemachine shots (one shared prefab), the moves with the UI fade. **Iteration 38 (same day):** from the developer's
  screenshots, the boxes made hollow with paper inside and the canopies made curved awnings under the signs (440,169
  triangles); the developer then: "After that then, we'll continue to v2."
- **Iterations 39–43 (14 Nov 2026):** the camera moves built (D69), then, after the developer's tests (a blank screen,
  a stutter), the menu's five screens moved into one scene (D70): Recycling Guide, Achievements, Leaderboard and
  Settings are panels of MainMenu (`MenuScreens`), no loading between them. How it works: `GAME_SYSTEMS.md` §10.12.
  **For V4/V5:** the tutorial runs in Gameplay and How to Play stays its own scene (the classroom), both reached with
  the usual fade.
- **Built 14 Nov 2026 (Iteration 39, D69):** the town rig in the four scenes, Cinemachine 3 (a brain on Manual Update,
  driven by `DioramaRig`; a `Shot` CinemachineCamera under each Blender camera), `MenuCameraMoves` and
  `MenuNavigation` (UI fade, flight, the next scene loaded during the flight and opened without the fade), a blurred and
  washed-light background on the four screens. How it works: `GAME_SYSTEMS.md` §10.12. Open: about 1.7 s to open the
  next scene in the Editor after the camera stops (check in a build).
- **Phones:** the developer: "Let the phone have the same setting as PC, I will test it if it stutter myself." So no
  lower resolution and no fade fallback during a move on Web/Android. The whole Web/Android preset is the PC one too
  (done 14 Nov, Iteration 34: `DioramaConfig` → Web And Android Use PC Look, on; off brings the lighter preset back).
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
- **The developer's answer (14 Nov):** made Malaysian (recycling posters instead of the scrolls, the Jalur Gemilang,
  a wall clock, a class timetable), **no bins in the room** ("that would ruin the aesthetic"), and **a nice evening
  light with volumetric light through the windows** ("make it look nice"). The diorama shader has no volumetric light:
  plan it with the developer (light shafts modelled as soft see-through beams with drifting dust, which suit the toon
  look and cost little, or a volumetric fog package on the diorama renderer, which costs more on phones).
- **Used twice:** the tutorial level's background (Gameplay, a fourth diorama rig, switched by the tutorial) and How
  to Play's background (its own rig in the HowToPlay scene).
- **Build:** a script `BlenderSource/Dioramas/build_classroom.py` like the level scripts (rebuilds the whole scene),
  real size, props checked one by one ([asset quality rules](BlenderSource/PROMPT_dioramas.md)), about 350k
  triangles at most, the bottom quarter calm for the bins. Ask the developer how to make it Malaysian (see *Open
  questions*: the scrolls in the picture are Japanese).

### V4. Tutorial level (planned D74)

- **When:** the first time a player chooses Journey it runs before Level 1, then Level 1 starts. **Replay** from How
  to Play. A **Skip** button (the developer: "for adhd player lol").
- **What:** every lesson in one run (answer 4b): drag an item into its bin; point at an item to read its name; a wrong
  drop and the guide's explanation; the outline running out; a missed item flying to its bin and the rescue tap;
  scoring; then the extras: the skill check token, Freeze, Mystery items, a full bin and its hold.
- **Bins arrive one by one:** Paper first, at the bottom centre; each new bin pops up at the bottom and the bins
  already there slide aside to make room (Plastic & Metal, Glass, General Waste as the lessons need them). This is UI
  motion, not a camera, so Cinemachine does not do it; the developer wants **a package if possible**: the developer chose
  **PrimeTween** (14 Nov; MIT licence; install it through the Package Manager). Record the licence in
  `Assets/ThirdParty/` or the package list and §A8.
- **Counting:** a score is shown but **not recorded** (no leaderboard; no personal best and no rank title either
  (confirmed 14 Nov). **A new achievement** for finishing the tutorial, however well or badly it went (11 achievements
  instead of 10); **Skip does not earn it** (confirmed 14 Nov). Draft name in the mockup: "Sedia Mengasing". It does **not** unlock Recycling Guide cards.
- **Built as data, because new mechanics will be added later** (the developer: "Tutorial and How to play need to be
  updated if we ever added new mechanic"): one lesson per mechanic, each a data asset (the bubble's text keys, what
  appears, which bins, what the player must do, the event that ends the step), so a new mechanic is a new lesson and
  its text, normally without new code. A `ContentTests` check that every listed mechanic has its lesson and its How to
  Play page, with both languages. Once built, add the rule to `CLAUDE.md` (next to the `GAME_SYSTEMS.md` rules).
- Background: the classroom (V3). In the Gameplay scene, reusing the real sorting, HUD, bins and items.
- Records: §A6, §A7 (storyboard), §A9 (ARCS Confidence: learning requirements, success opportunities), §A10 tests,
  `GAME_SYSTEMS.md` (a new section), `REPORT_CHANGES.md` (flowchart Fig 3.3: first Journey → tutorial → Level 1, and
  How to Play → tutorial; Table 3.1 storyboard; Table 3.2 levels; Table 3.6 test cases; the achievement list).

### V5. How to Play rebuilt (planned D75)

- Pages built from the same lesson list (title, text, a picture per mechanic), each with a **Try it** button that
  plays only that lesson; the classroom behind it (V3; reached by a plain fade).
- The developer finds the current screen unpolished ("Yeah, it look unpolished. We adress and fix that later"):
  polish it with the UI kit (V6).

### V6. The UI kit on every screen (built 14 Nov 2026 as D68)

- **The developer's choice (14 Nov 2026):** "I like H design especially the font but for skill check I want the
  chalkboard UI and Recycled Cardboard UI for the game title, but the font should still be in Pixel retro." So:
  - everything in **H · Piksel**: pixel boxes with stepped corners, a lit top and a shaded bottom, 8-bit hearts,
    square-cornered line icons; fonts **Press Start 2P** (titles) and **Pixelify Sans** (buttons and text), both
    Google Fonts under the SIL Open Font Licence;
  - the **skill check** overlay in **G · Papan Hitam** (chalkboard, wooden frame, chalk colours), with the pixel fonts;
  - the **game title** ("Recreo" on the main menu) in **F · Kotak Kitar** (kraft card, dashed stitching, tape),
    with the pixel title font.
- **The developer's answers (14 Nov 2026, later):** the skill check's chalkboard gets a **stepped pixel wooden frame**;
  **every title** (the main menu's "Recreo" and the screen titles such as "Pencapaian") gets the **cardboard** plate,
  in the pixel title font; build straight in Unity (they judge it in the game); **do V6 next**, before V2–V5.
- **V6 done on 14 Nov 2026 (Iteration 36, D68):** see `GAME_SYSTEMS.md` §10.11 and the development log. The note below
  is the record of where the first attempt stopped.
- **V6 progress (stopped at the usage limit, 14 Nov 2026):** phase 1 of 4 started. The fonts were downloaded to the
  session's scratchpad only (not yet in the project): Press Start 2P (`google/fonts`, `ofl/pressstart2p/`) and Pixelify
  Sans **Regular and Bold static TTFs** from the designer's repo (`eifetx/Pixelify-Sans`, `fonts/ttf/`; Google's copy is
  a variable font, which TextMeshPro can't switch weights in), with both OFL.txt files. Download them again into
  `Assets/ThirdParty/PressStart2P/` and `Assets/ThirdParty/PixelifySans/` with a SOURCE.md each. Then: check glyph
  coverage of × and · (run Python without `-I`, Pillow is in the user site-packages); make TextMeshPro SDF font
  assets in `Art/Fonts/` from an Editor menu command; draw the pixel sprites with Pillow into `Art/UI/` (box, circle,
  ring, hearts, icons with a 1-pixel ink outline, chalkboard panel, cardboard title plate; 9-slice borders; boxes
  sliced, chalkboard and cardboard tiled). Phase 2: an Editor command that swaps the `PH_` sprites (20 files use
  `PH_RoundedRect`) and the LiberationSans font (14 prefabs, `Systems`, 8 scenes) for the new ones. Phase 3: hearts
  for lives (`ChallengeController.ShowLives` writes text now), the compact chalkboard skill check
  (`SkillCheckPanelView`: `titleLabel`, `hint`, `pips`, `ring`, `resultLabel`), the cardboard titles. Phase 4: tests
  and docs. Nothing in Unity has changed for V6 yet.
- **Figma is out of calls until its monthly reset** (Starter plan, View seat: up to 20 MCP tool calls a month,
  Figma's rate-limit page, read 14 Nov 2026). The pixel pieces suit being drawn by a script instead (exact pixels,
  9-slice borders): PNGs from Python into `Art/UI/`.

- **The skill check overlay redesigned** (the developer, 14 Nov: "Skill check also need redesign UI, remove "Skill
  Check!" and make the UI cleaner and compact"). In the mockup (every direction, *Skill check* screen and kit): no
  title; one compact card with the ring (a marker riding the ring instead of a needle), the multiplier earned so far
  in the middle of the ring (×1.4), five pips under it, and a short hint (a Space keycap and "atau ketik") instead of
  the sentence; the result shows the multiplier, "+3 s" in Challenge and "untuk 5 isihan seterusnya". Touches
  `SkillCheckPanelView`, `SkillRingView`, the overlay in Gameplay and Challenge, `skill.title` (no longer shown) and
  `skill.hint` (shortened; Malay drafts for the developer), `GAME_SYSTEMS.md` §5.20, and the report's description of
  the skill check.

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

### Open questions (asked on 14 Nov 2026; all answered the same day, kept for the record)

Answers: 1. the whole Web/Android preset is the PC one, with a Configuration switch back to the lighter one (built,
Iteration 34); 2. PrimeTween; 3. no personal best or rank title, and Skip doesn't earn the achievement; 4. Malaysian
touches yes, no bins in the classroom, evening light with volumetric window light; 5. `*.blend1` ignored (done).

1. "Let the phone have the same setting as PC": only the camera moves, or also the whole Web/Android diorama preset
   (10 draws a second instead of 5, bloom, shadows, full resolution)?
2. Which tween package for the bins sliding in the tutorial: PrimeTween, DOTween or LitMotion?
3. Tutorial score: also no personal best and no rank title? Does Skip earn the achievement (assumed: no)?
4. The classroom made Malaysian: recycling posters instead of the Japanese scrolls, the Jalur Gemilang, a wall
   clock, a class timetable? And the four bins at the front of the room?

---

## 8. N2: the move from the 2D Renderer to the Universal Renderer (D71; B0 built 21 Nov 2026, Iteration 44)

> **The developer's choice (21 Nov 2026): stage B.** "We need to do Stage B, save that for the next chat session."
> The 3D world (town, bins, items) is drawn directly by the main camera with the UI on top. Stage A (8.3) is phase B0
> of it. The phases are in **8.5**; the questions still open are in **8.4**.

**The developer (21 Nov 2026):** "move my game project to 3d rendering pipeline instead of stuck in 2d pipeline, which
is a massive changes." Earlier (14 Nov, during the stutter fix): "Maybe it's my mistake for choosing 2D pipeline for
this project..." The 14 Nov session answered that the 2D Renderer did not cause the stutter (the scene loading did,
fixed by D70). The developer still wants the move: it is their call, so plan it properly. Both renderers belong to the
same pipeline (URP); what changes is the **renderer** the main camera uses.

### 8.1 What the project uses today (checked by reading the files on 21 Nov 2026)

One URP asset, `Assets/Settings/UniversalRP.asset` (guid `681886c5…`), set on every quality level; Graphics Settings
has none of its own. Its renderer list:

| Index | Renderer asset | Kind | Who draws with it |
|---|---|---|---|
| **0 (default)** | `Renderer2D.asset` | **2D Renderer** | the `Main Camera` of all four scenes (their renderer index is −1, "use the default"): it draws the uGUI canvases and the menu's post-processing |
| 1 | `Renderer3D.asset` | Universal Renderer | the 3D bin rigs (`RT_MenuBin_*`, `RT_PlayBin_*`) and `ModelStage`'s item cameras (`PlayFieldConfig` → Renderer Index **1**; `ModelStage.cs` calls `SetRenderer(config.RendererIndex)`) |
| 2 | `RendererDiorama.asset` | Universal Renderer | the four diorama cameras: switched off, drawn by hand by `DioramaRig` into `RT_Diorama_*` (`MenuLookTool.EnsureDioramaRenderer` finds this index) |

So **every 3D thing in the game is already drawn by a Universal (3D) Renderer**. The 2D Renderer draws only the top
layer: the canvases (Screen Space – Camera in MainMenu and HowToPlay; Screen Space – Overlay in Gameplay and Challenge)
with the 3D pictures in them as render textures on `RawImage`s. `GAME_SYSTEMS.md` §5.9 (*Why it is built this way*)
explains why it was built like that: the 2D Renderer can't light 3D meshes.

What in the project depends on the 2D Renderer:
- **One `Global Light 2D` object in each of the four scenes.** Nothing else found: no `SpriteRenderer`, no Sprite-Lit
  material, no shader with a `Universal2D` pass, no renderer features (all three renderers have empty lists), no script
  that uses `Light2D` or the 2D Renderer (`ModelStage.cs` only mentions it in comments). The UI shaders (`UiShadowed`,
  `PixelSample`, `DioramaView`, `LiquidFill`, `ItemOutline`, `SoftShadow`, `Backdrop`) are unlit UI shaders that work
  under either renderer.
- **The menu's post-processing** (D59: `PostVolume`, `MenuPostProfile`, Main Camera post-processing on in MainMenu and
  HowToPlay): the 2D Renderer has its Post Process Data set (guid `41439944…`), but **`Renderer3D.asset` has
  `postProcessData: {fileID: 0}`**. A main renderer copied from it needs that set, or the bloom and vignette stop.
- **The Scene view** draws with the default renderer, so the dioramas look dark there today (why Recreo → Diorama
  Viewer exists, Iteration 32). After the move they should look lit in the Scene view too.
- The Main Cameras' culling masks: MainMenu and Gameplay leave out `Models3D` and `Diorama3D`; Challenge leaves out
  `Models3D`; HowToPlay sees **Everything**. All four are orthographic, MSAA off, near 0.3, far 1000.
- 2D packages installed but not used as far as checked: `com.unity.2d.animation`, `2d.aseprite`, `2d.psdimporter`,
  `2d.sprite`, `2d.spriteshape`, `2d.tilemap`, `2d.tilemap.extras`, `2d.tooling`. Removing them is optional (ask).

### 8.2 Two stages: say this to the developer before starting

**Stage A: switch the renderer (small; about one session).** Every scene's Main Camera draws with a Universal
Renderer instead of the 2D Renderer. The game looks and plays the same and still shows its 3D through render
textures. What it gives: one kind of renderer everywhere; the Scene view lights 3D models; post effects and renderer
features that only the Universal Renderer has become possible on the main camera (for example depth of field, SSAO, a
full-screen pixel pass); and stage B becomes possible.

**Stage B: draw the 3D world directly (large; several sessions).** This is probably the "massive change" the
developer means: the main camera itself draws the town, the bins and the items as objects in one 3D scene with the UI
on top, instead of each being filmed into a picture first. It touches nearly every visual system:

| Today | Under stage B | Cost and risk |
|---|---|---|
| Dioramas drawn by hand 10 times a second (Kitchen 20) into `RT_Diorama_*`, shown through `DioramaView` (blur, wash, tilt-shift in a UI shader) | drawn every frame by the main camera; blur, wash and tilt-shift become post-processing (depth of field) | 235k–440k triangles every frame instead of 10 times a second: the biggest risk on Web and Android, never measured there (T3) |
| Items: `ModelStage` films each item with its own camera into its own render texture; the drag is uGUI on the `RawImage` (`DraggableItemView`, `BinView.OnDrop`) | items as scene objects; the drag by raycast (`PhysicsRaycaster` and colliders), or kept as uGUI over a scene anchor | rewrites the core mechanic's input; every drag and drop check again |
| Bins: rigs into `RT_PlayBin_*` / `RT_MenuBin_*`; glow (`ModelGlowView`) and soft shadow (`ModelShadowView`) as UI | bins as scene objects; glow and shadow as scene effects | the play field's layout at 16:9 and 19.5:9 is set by the camera's framing instead of UI anchors |
| The Pixel Cel look (D61, D65): coarse pixels made by sampling the render texture on a grid (`PixelSample`, `_RecreoPixelSize`) | a full-screen pixel pass (a renderer feature) or a low-resolution camera target | the look the developer tuned must be rebuilt and approved again |
| The menu's Cinemachine moves drive the diorama camera (`DioramaRig.PlaceCamera`, D69) | they drive the main camera directly | small; simpler than today |

Also for stage B: the report (Chapters 1–3, the reference) calls Recreo a **2D drag-and-drop game**. Stage B changes
how the game is presented, a design change Chapter 4 must explain (`REPORT_CHANGES.md`). The developer may want the
supervisor's agreement first, and the final submission is around January 2027.

**What was recommended on 21 Nov:** stage A first, then stage B piece by piece, measuring the frame time after each
piece (Web and Android especially). **The developer chose stage B** the same day; it still starts with stage A (phase
B0), and the piece-by-piece order and the measurements stay (8.5).

### 8.3 Stage A, step by step (phase B0 of stage B)

> **Done on 21 Nov 2026 (Iteration 44)**, all eleven steps, with two differences: `RendererMain`'s Intermediate Texture
> is *Auto* (not *Always* like `Renderer3D`), and the "short look in Play" was left to the developer (their rule). The
> before/after pictures are in `Library/FunplayMcp/Screenshots/B0_*.png` (not in Git).

1. N1 done first (committed and pushed), and the branch question answered (section 0).
2. **Archive copies first:** copy `Assets/Settings/UniversalRP.asset` and `Renderer2D.asset` (with their `.meta`)
   into `Archive/<date>_renderer2d/` before changing anything (the rule: copy to `Archive/` before you overwrite).
3. **Make the main renderer:** `AssetDatabase.CopyAsset("Assets/Settings/Renderer3D.asset",
   "Assets/Settings/RendererMain.asset")` (the same settings that already draw the bins), then set its Post Process
   Data to the one `Renderer2D` uses (guid `41439944d30ece34e96484bdb6645b55`), through `SerializedObject`
   (`postProcessData`). Decide its opaque and transparent layer masks with the cameras' culling masks in mind (8.1).
4. **Put it in the URP asset at index 0, in place of `Renderer2D`** (`SerializedObject` on the URP asset,
   `m_RendererDataList`, element 0; `m_DefaultRendererIndex` stays 0). Do **not** append it at the end and do not
   remove index 0: `PlayFieldConfig.rendererIndex = 1` and `EnsureDioramaRenderer` rely on indexes 1 and 2 staying
   where they are.
5. **Before the switch, take one picture of each screen** to compare against (ask first; pictures cost usage): main
   menu, one menu screen through *Preview*, How to Play, a level, Challenge, at 16:9 (`capture_scene_view` with
   `include_ui` for Screen Space – Overlay canvases; see `CLAUDE.md`).
6. **Delete `Global Light 2D`** in MainMenu, HowToPlay, Gameplay and Challenge (scene objects that a decision removes
   can be deleted), and save each scene. Save MainMenu on *Preview: Main menu*.
7. **Check each Main Camera:** renderer index still −1 (now `RendererMain`); post-processing on in MainMenu and
   HowToPlay, off in Gameplay and Challenge; the culling mask (HowToPlay sees Everything: check nothing 3D is in its
   view); the canvases' plane distance inside near/far; the `BackgroundCanvas` still behind the UI (sorting order −1).
8. **Compare:** the same pictures again. What may differ: bloom, vignette and colour grading (`MenuPostProfile`), the
   UI's colours with HDR, the soft shadows and ink, the town's blur and wash on the four menu screens. Fix differences
   in settings, not by rebuilding.
9. **Archive `Renderer2D.asset`** once nothing refers to it (`find_references`), the way Iteration 43 archived files
   (`DEVELOPMENT_LOG.md`, Iteration 43).
10. **Tests:** add to `ContentTests`: the URP asset's default renderer is a `UniversalRendererData` with post-process
    data; no `Light2D` in the build scenes; indexes 1 and 2 are still `Renderer3D` and `RendererDiorama`. Run the Edit
    Mode tests (362 plus the new ones). A short look in Play at the main menu and one level is enough; the developer
    tests the rest.
11. **Records:** `DEVELOPMENT_LOG.md` (iteration entry, D71 in §A6, §A4 for any script, §A10, *Project at a glance*,
    *Current status*); `GAME_SYSTEMS.md` (§5.9 *Why it is built this way*, §5.29's Scene view note, §10.10
    post-processing, §2 a beginner's note on what a renderer is, §17); `REPORT_CHANGES.md` (any place the report names
    the 2D Renderer or "Unity 2D"; the developer checks the PDF); `CLAUDE.md` (D71 in the decision list); memory.

### 8.4 Ask the developer before starting

> **All six answered on 21 Nov 2026** ("Yes, all six", to these recommendations): (1) the order in 8.5 stays; (2) the
> work goes on a branch, `renderer-universal`, so `main` keeps the last working game; (3) the 2D packages stay until
> B7, then the unused ones go after a check, and `com.unity.2d.sprite` stays either way (the Sprite Editor); (4) the
> developer tells the supervisor before the look changes (B0 keeps the look, B2 onwards changes it), and V3–V5 wait
> until N2 is done; the beta test's deadline is still to be given; (5) if the live town is too slow on a phone, Web and
> Android keep today's 10-a-second picture as a fallback (decided for good after B1's numbers); (6) the pixel look is
> decided at B5, after the developer sees the items drawn directly (today it covers the items and bins only, not the
> town, so a full-screen pass must leave the town out).

1. ~~Stage A or stage B?~~ **Answered 21 Nov 2026: stage B.** Still to ask: is the phase order in 8.5 right (menu
   first, then the levels' backgrounds and bins, then the items), or should another part go first?
2. A branch for the move (for example `renderer-universal`), or straight on `main` after the push? For a change this
   size a branch is recommended: `main` keeps the last working game for the beta test.
3. Remove the unused 2D packages, or leave them?
4. Is the supervisor told first (the report calls Recreo a 2D game)? How much time before the beta test (December) can
   it take, and should V3–V5 (classroom, tutorial, How to Play) wait until it's done? Recommended: yes, wait, so the
   tutorial is built on the new play field rather than rebuilt later.
5. If drawing the town every frame is too slow on a phone (measured in B1): keep today's hand-drawn picture as a light
   fallback for Web and Android only, or lighten the scenes instead?
6. The pixel look on the 3D models (D61, Pixel Size 2): keep it (rebuilt as a full-screen pass in B5), or let it go
   now that the models are drawn in the scene?

### 8.5 Stage B in phases (proposed; confirm the order with the developer)

Each phase ends with the game working, the Edit Mode tests passing, the docs updated and a short look in Play; the
developer tests it before the next phase. Change the views only: the models, controllers and the event bus
(`UNITY_ARCHITECTURE.md`) should not need to change, and if one does, say why. Build in Edit Mode as saved scene
objects and prefabs (the editor-first rules in `CLAUDE.md`); stage B suits them better than render textures did. Copy
anything replaced into `Archive/` (never delete assets).

- **B0. The renderer switch (stage A, 8.3).** Required: a camera on the 2D Renderer can't light 3D meshes.
- **B1. Measure first.** Before rewriting anything, find out what drawing a town every frame costs: in MainMenu, a test
  camera (perspective, `RendererMain`) that draws `Diorama_Menu` live, with the Profiler in the Editor (`profiler_start`
  / `get_frame_timing`) and, if the developer has the modules, a quick Web and Android development build on their
  phone (T3/T4). Compare with today (10 draws a second). The answer decides question 5 and how much the scenes must be
  lightened (LOD, grass, shadows, render scale). Show the developer the numbers.
- **B2. The main menu.** The main camera draws the town directly; Cinemachine drives the main camera (the shots stay
  under `Dioramas/…`); `DioramaRig`'s render texture, `BackgroundCanvas` and its `RawImage` go. The four menu screens'
  blur and cream wash (D69) become post-processing (depth of field plus a colour overlay, or a blur renderer feature).
  The tilt-shift, fog, toon look and bloom of D66 must look the same: compare pictures with the developer. The canvases
  stay Screen Space – Camera or Overlay on top.
- **B3. The levels' backgrounds and bins.** Gameplay's three dioramas drawn by the main camera, framed so the bottom
  quarter stays calm for the bins. The bins become scene objects (no `RT_PlayBin_*`): lid opening, the red and green
  glows (D63), dirty and full versions, the full bin's hold (D64), the logo sticker (D67) as a decal or a world-space
  canvas. The layout at 16:9 and 19.5:9 is set by camera framing: test both.
- **B4. The items.** The 36 items become scene objects spawned at random spots (pooled, like today's slots): the drag
  by raycast with the Input System (colliders, or a drag plane) instead of uGUI on a `RawImage`; the drop on a bin;
  the slow spin; the timer outline (D48, today drawn around the picture by `ItemOutline`) as an outline on the model
  or a ring under it; Mystery's silhouette (D52); the golden item; the missed item's flight and Rescue (D54); Freeze
  (D53); hover names and the guide's hint. This is the core mechanic: every drag and drop check again, mouse and touch.
- **B5. The pixel look and effects.** Pixel Cel (D61/D65) as a full-screen pixel pass on the 3D layer (a renderer
  feature) or a low-resolution target for the 3D camera, if the developer keeps it (question 6); the toon styles'
  dropdown and the Configuration window's Visual Effects tab still working; soft shadows become real shadows.
- **B6. Challenge and How to Play.** Challenge has no diorama yet (2D-25): its items and bins as in B3–B4 over a plain
  background. How to Play waits for the classroom (V3).
- **B7. Clean-up and records.** Archive what is no longer used (`ModelStage`'s per-item cameras and textures, the bin
  rigs and `RT_*` textures, `PixelSample`, the menu bin rigs), with `find_references` first; tests updated (`ContentTests`
  checks the rigs and render textures today); `GAME_SYSTEMS.md` §5.9, §5.24–§5.29, §10.10, §10.12 rewritten for the
  new drawing; `DEVELOPMENT_LOG.md` (D71, and a new decision for any piece that changes how the game plays);
  `REPORT_CHANGES.md` (the "2D game" wording, the screenshots and the design chapter); `ASSET_TRACKER.md`.
