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

*Updated 2026-10-25. A self-contained summary for a new chat session, or for reading this file outside the Unity
project (for example in the report folder). The details are in the sections it points to.*

**What Recreo is.** The developer's UiTM final-year project (BSc Multimedia Computing): a 2D drag-and-drop
waste-sorting game that teaches adults (18+) to sort household waste into Malaysia's four recycling bins: Kertas
(Paper, blue), Plastik & Logam (Plastic & Metal, orange), Kaca (Glass, brown) and Sisa Am (General Waste, grey). Made
in Unity 6.3 (2D, uGUI) for Windows, Web and Android. Malay by default, English in Settings. The evaluation measures
**motivation only**, with the RIMMS questionnaire (12 items on Keller's ARCS model) in a beta test with about 30 adults.

**The report.** Chapters 1–3 were rewritten on 11–19 Oct 2026 (Chapter 1 v5.4, Chapter 2 v1.6, Chapter 3 v1.3) and are
complete; they are the reference, and the game changes where the two differ. Chapters 4–6 are written from this log:
Part A → Chapter 4 (Design and Development), Part B → Chapter 5 (Result and Analysis), Part C → Chapter 6 (Conclusion
and Recommendation). Report changes caused by later decisions are listed in `REPORT_CHANGES.md`. The supervisor's
change requests arrive as `GAME_UPDATE_*.md` files. Final submission: around January 2027.

**Where the game is now.** **v1.4** (Player Settings 1.4, Android code 5), committed to Git on 29 Oct 2026 as "Recreo
v1.4" and pushed to the developer's private GitHub backup. That commit also holds the v1.3 work, which was never
committed on its own. Of v1.4's eight steps (`GAME_UPDATE_2026-10-22.md`, Iteration 12), steps 0–6 are done; step 7
(builds and phone checks) and step 8 (final logs) are **on hold** (the developer's choice, 29 Oct). Next: **v1.5**
(Iteration 13): `GAME_UPDATE_2026-10-24.md` and the developer's 3D items and bins.

**The game as built (v1.3 plus v1.4 steps 0–6).**
- **Main menu:** Play opens a mode choice, *Kembara* (Journey) or *Cabaran* (Challenge); How to Play; icons for the
  Recycling Guide, Achievements, Leaderboard and Settings; Quit; the version number.
- **Journey:** three levels in real-life settings (university campus, home kitchen, gotong-royong) with 2 / 3 / 4 bins,
  6 / 12 / 18 items and 45 / 60 / 80 s. After a 3-2-1, items appear at random spots (2 / 3 / 4 at once, lasting
  10 / 8 / 6 s, blinking before they vanish). Points: +10 first try, +5 second, +2 later, plus a time bonus; a wrong
  drop sends the item back, and the guide explains the right bin after repeated mistakes; a missed item flies into its
  bin. Results: score, time bonus, total, personal best, missed items, contamination rate, 0–3 stars (first-try
  accuracy), a Malaysian recycling fact, and Menu / Retry Level / Next Level. Finishing Level 3 asks for a nickname.
- **Challenge:** all four bins and 36 items; 60 s, +10 points and +2 s per first-try sort, 3 lives, faster every 5
  sorts; a combo (+15) after 5 first-try sorts in a row; rare golden items (double points, +3 s); a best score and a
  device-only top-10 leaderboard for players who finished Journey and chose a nickname.
- **Progress:** a Recycling Guide of 36 item cards unlocked by first-try sorts; 10 achievements; personal bests per
  level and rank titles from the best stars (Perantis Kitar Semula, Pengasing Bijak, Pakar Kitar Semula, Wira Sisa).
- **Feedback and polish:** points or "Salah" at the bins, a contamination meter on each bin, a streak message, pop-up
  panels, a scene fade, button press feedback, an animated results card, menu idle motion, sounds for every event and
  three music tracks.
- **Settings:** language, music and sound-effects volume, a "Kurangkan animasi" (Reduce animations) checkbox, Reset
  progress (keeps the leaderboard) and Clear leaderboard. The pause menu has Resume, Restart, Settings and Menu.
- **Art and sound:** placeholder item photos (Wikimedia Commons) and generated icons; Kenney CC0 sound effects and
  MintoDog CC0 music. The developer's Blender renders of the items and bins (in `Assets/_Project/Recreo3DAsset/`) are
  not used yet.

**Code and quality.** Loosely coupled layers: data (ScriptableObjects), models (plain C#), passive views, controllers,
and one installer per scene, with an event bus between features (`UNITY_ARCHITECTURE.md`). 226 automated unit tests
pass (25 Oct 2026), and the features have been checked in Play Mode in the Editor (§A10, which also lists what hasn't:
a real mouse or touch drag, the sounds by ear, anything on a phone). Only a Windows v1.2 build exists so far.

**What comes next.**
1. v1.4 step 7: Version 1.4 and Android code 5; Windows, Web and Android builds; checks on the developer's phone
   (touch, keyboard, layout, Android Back button). To be done in a new session.
2. v1.4 step 8: the final logs pass for v1.4.
3. `GAME_UPDATE_2026-10-24.md`, planned first: six item swaps, the Blender item pictures, and removing the contamination
   rate and the bin meter. Its decision numbers D42–D44 are already used here, so it becomes D45–D47 (next free: D45).
4. Then the beta test (December) and Chapters 4–6.

**Waiting on the developer:** listening to the sounds and music; watching the v1.4 animations by eye; reviewing the
Malay draft texts and item classifications; their own beta-test notes; which proposed ideas in §C3 to build.

**Where to look.** Live status and every session's notes: §A3 (*Current status*, then the latest iteration).
Decisions D1–D44: §A6. Scripts: §A4. Storyboard trace: §A7. Assets and licences: §A8. Tests: §A10. Future work: §C3.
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
| AI image generator (tool ⬜ to choose) | — | Final graphic assets in a clean, flat style (D19); disclose in the report | ⬜ |
| Canva or another image editor | — | Cleaning up, cropping and cutting out the AI images (if needed) | ⬜ |
| Audacity | — | Sound assets | ⬜ |
| Git + GitHub (private repository) | Git 2.52 | Version control and an off-computer backup; Claude Code and MCP files are left out by `.gitignore` (2026-10-13) | ⬜ |
| Claude Code + Funplay Unity MCP | — | AI-assisted scene setup, scripting and verification (disclose as with the Ch3 wireframes) | ⬜ |

Supporting packages: uGUI 2.0.0 (includes TextMeshPro), Input System 1.20.0, Unity Test Framework 1.6.0.

Build targets:

| Target | Purpose | Status |
|---|---|---|
| Windows standalone (64-bit, offline .exe) | Main build | ✅ v1.2, 2026-10-11: `Builds/Windows_v1.2/Recreo.exe`, 105.2 MB, 0 errors, 0 warnings, 12-second headless start-up test clean. The v1.1 build is kept in `Builds/Windows/` |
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
| Release | Windows, Web and Android builds from one project (D16); Web build for beta testing | Windows 2026-10-11; Web and Android pending | A1 |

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

Version numbers, shown bottom-left on the main menu (read from Player Settings → Version):

| Version | Date | What changed | Iteration |
|---|---|---|---|
| v1.0 | 2026-10-07 | First playable prototype (children 7–9; organic / inorganic / scheduled waste) | 1 |
| v1.1 | 2026-10-11 | Adults 18+, four Malaysian bins, timer, achievements, Malay / English, facts | 2 |
| v1.2 | 2026-10-11 | Contamination rate, Recycling Guide, Challenge mode, real-life settings, harder levels | 4 |
| v1.3 | 2026-10-17 | New main menu with a mode choice, lower bins, items that appear and disappear (feedback at the bins, names on hover, countdown, streak), item photos, sound effects; on 18 Oct (before the developer's test and commit) a sound slot for every event and Retry Level; on 22 Oct the Level 2 fact from the refined report (D36). Android version code 4 | 7–11 |
| v1.4 | 2026-10-29 | Background music; UI animation with a Reduce animations setting (D37); personal bests and rank titles (D38); a contamination meter on each bin (D39); Challenge combo and golden item (D40); nickname and device-only leaderboard (D41); pause menu Restart and Settings (D42); results buttons Menu, Retry, Next (D43); sound sliders (D44). Android version code 5. Committed with the v1.3 work on 29 Oct; builds (step 7) on hold | 12 |

Iteration 3 was planning only, so it has no version.

#### Current status (update at the end of every session)

**As of 2026-10-25, after Iteration 11 and steps 0–6 of Iteration 12 (v1.4, in progress; steps 7–8 to come), plus the
Reduce animations checkbox. Step 7 starts in a new session.**

- **Version:** v1.4 (Player Settings → Version 1.4, Android version code 5; set 29 Oct 2026). Chapter 3's wireframes
  come from v1.3 screenshots.
- **Git:** "Recreo v1.4" committed and pushed on 29 Oct 2026 at the developer's request (Iterations 7–12: v1.3 and
  v1.4 together). Work after that is uncommitted. **Don't commit or push again until the developer says so.**
- **Unit tests:** 226 / 226 Edit Mode tests pass (2026-10-25, after Iteration 12 step 6).
- **Waiting on the developer:**
  - their beta-test report on v1.3;
  - reviewing the new Malay Level 2 fact (D36), which is a draft;
  - listening to the background music (the MintoDog set they chose on 22 Oct, now in the three slots, §A8);
  - their OK after each step of v1.4 (`GAME_UPDATE_2026-10-22.md`, Iteration 12, in progress);
  - reviewing the new Malay strings from steps 2, 4, 5 and 6 (rank titles, best and badges, Mula Semula, the sound
    labels, "Item emas: {0} daripada {1}", "Kombo!", the leaderboard and nickname text, and "Kurangkan animasi";
    listed in Iteration 12), all drafts;
  - listening to the five new sounds from step 6 (star pop, new best, rank up, combo, golden item; §A8);
  - watching the v1.4 animations by eye (the checks read the values frame by frame; §A10);
  - listening to the sounds and swapping any that don't fit (`AudioConfig`, how-to in `GAME_SYSTEMS.md` §3.5);
  - which of the proposed ideas in §C3 to build, if any;
  - reviewing the Malay text and the ⚠ item classifications (§A7).
- **Not yet seen in Play Mode:** a real mouse drag and a touch tap (tests send drops
  to the bin directly); the clock-low, time-up, pick-up, guide, achievement, new-record and Recycling Guide card
  sounds.
- **Builds:** only the Windows v1.2 build exists (`Builds/Windows_v1.2/`). No v1.3 build. The developer installed
  Unity's Web Build Support and Android Build Support (with OpenJDK and the Android SDK & NDK) on 2026-10-22; the
  first Web and Android builds come with v1.4 (Iteration 12, step 7), needed before the alpha platform tests
  (TC01–TC07 and TC30 on each platform, Chapter 3 Table 3.8) and the beta test.
- **Report:** Chapters 1–3 were rewritten on 11–19 Oct 2026 (Chapter 1 v5.4, Chapter 2 v1.6, Chapter 3 v1.3), are
  complete, and are now the reference: where the game and the refined report differ, the game changes. Any changes
  the supervisor asks for will come from the developer as a markdown file (like `GAME_UPDATE_2026-10-19.md`). The
  final submission (game and Chapters 4–6) is around January 2027.
- **Next:** v1.4 step 7 (Version 1.4 and Android code 5, Windows / Web / Android builds, checks on the developer's
  phone), then step 8 (final logs). After that `GAME_UPDATE_2026-10-24.md` (six item swaps, the Blender item
  pictures from `Assets/_Project/Recreo3DAsset/Recreo3DAssets/`, removing the contamination rate and the bin meter),
  planned first; its decision numbers D42–D44 are already taken, so it becomes D45–D47.
- **Good to know:** the Editor's saved language is English (Settings), and Reduce animations is off. The Editor has
  no nickname, Journey mark or leaderboard saved: the step 5 and 6 tests used made-up names and scores, and the
  Editor's PlayerPrefs were restored from a backup after each test session (checked identical). The item photos are placeholders, and most
  need a credit if the game is shared (§A8). `FeedbackView` and `UI_FeedbackPopup` are unused and can be archived.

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
| Data (ScriptableObjects) | Waste items and the item catalog, levels (incl. time limit, setting and fact), scoring, Challenge rules, bin colours, achievement order, the two string tables |
| Model (plain C#) | Score, level rules, the items on screen (spawning, lifetimes, misses) and where they appear, streak, timer, results, star rating, contamination rate, guide message, Challenge rules, shuffle bag, achievement and Recycling Guide unlock rules, language lookup |
| View (MonoBehaviours) | Bins (with their own feedback), item cards and the area they appear in, setting background, HUD (incl. timer and streak), countdown, hint / results / pause, Recycling Guide cards and detail, achievement rows and toast, settings |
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
| `SceneLoader` / `ISceneLoader` | Core | — | Loads scenes by name; since v1.4 fades the screen out, loads the scene in the background (`LoadSceneAsync`) and fades back in, blocking clicks and ignoring a second request meanwhile (D37); with Reduce animations a cut instead of a fade | `Services`, `Ease`, `MotionPreference` | ✅ 2026-10-25 |
| `MotionSettingsService` / `IMotionSettings` / `MotionPreference` ➕ | Core | — | The Reduce animations setting (D37): saved in PlayerPrefs `settings.reduceMotion`, raises `Changed`; on the Systems prefab; `MotionPreference.Reduced` is the quick read used by `UiTween` and the scene fade | `Services` | ✅ 2026-10-25 |
| `Ease` ➕ | Core | — | Easing curves (Linear, OutQuad, OutCubic, InCubic, OutBack) shared by `UiTween`, `PopupPanel` and the scene fade (D37) | — | ✅ 2026-10-22 |
| `AudioService` / `IAudioService` | Core | — | Looping music and one-shot sound effects; empty clips are skipped; since v1.4 the player's music and sound-effects volumes (0–1) scale the mix and are saved half a second after the last change (D44) | `Services` | ✅ 2026-10-22 |
| `References` ➕ | Core | — | Installer safety check: logs every unassigned Inspector reference by name | — | ✅ |
| `StringTable` ➕ | Core | Localization | One language's text as key → value pairs (ScriptableObject) | — | ✅ 2026-10-11 |
| `Localizer` ➕ ⭐ | Core | Localization | Lookup with fallback: current language → English → the key itself; reports missing keys once | — | ✅ 2026-10-11 |
| `LocalizationService` / `ILocalizationService` ➕ | Core | Localization | Loads the tables, remembers the chosen language on the device, raises `LanguageChanged` | `Localizer`, `StringTable` | ✅ 2026-10-11 |
| `SceneNames` | Data | — | Single source of scene names (now 8, with `Leaderboard` since v1.4) | — | ✅ 2026-10-25 |
| `TextKeys` ➕ | Data | — | Every text key used from code, plus the naming rules for item, category and achievement keys | — | ✅ 2026-10-25 |
| `WasteCategory` 🔁 | Data | Gameplay | Enum: Paper, PlasticMetal, Glass, General (was Organic, Inorganic, Scheduled) | — | ✅ 2026-10-11 |
| `WasteItemData` 🔁 | Data | Gameplay | One item: id (for its text keys), optional icon, category, `isTricky` | `WasteCategory` | ✅ 2026-10-11 |
| `LevelData` 🔁 | Data | Gameplay | Level number, bins in play, items, time limit, items at once, item lifetime and gap (D27), real-life setting (name key and background picture), fact key and source | `WasteItemData` | ✅ 2026-10-17 |
| `ScoringConfig` 🔁 | Data | Gameplay | Points by attempt (10 / 5 / 2), time bonus per second (1), star thresholds (90 / 70 / 50 %) | — | ✅ 2026-10-11 |
| `CategoryCatalog` 🔁 | Data | Gameplay | Bin colour per category (names and sentences moved to the string tables) | `WasteCategory` | ✅ 2026-10-11 |
| `AchievementCatalog` ➕ | Data | Achievements | Display order of the 10 achievement ids | — | ✅ 2026-10-11 |
| `RankConfig` ➕ | Data | Progress | Rank title tiers (minimum best stars → title key) and the most stars (9) (D38) | — | ✅ 2026-10-22 |
| `PersonalBests` / `LevelBest` / `PersonalBestResult` / `PersonalBestFormat` ➕ ⭐ | Model | Progress | Each level's best total and best stars, never lowered and kept separately; whether a result is a new best; the star total; the saved text format (D38) | `IPersonalBestStore` | ✅ 2026-10-22 |
| `IPersonalBestStore` / `PlayerPrefsPersonalBestStore` ➕ | Model | Progress | The bests in one PlayerPrefs value; cleared by Reset progress | `PersonalBestFormat` | ✅ 2026-10-22 |
| `RankTitle` ➕ | Model | Progress | The rank title (and its position) for a star total (D38) | `RankConfig` | ✅ 2026-10-22 |
| `WasteItemCatalog` ➕ | Data | Recycling Guide, Challenge | All 36 items in level order: the Guide's card order and Challenge mode's item pool | `WasteItemData` | ✅ 2026-10-11 |
| `ChallengeConfig` ➕ | Data | Challenge | Start time (60 s), +2 s and +10 points per first-try sort, 3 lives, the difficulty steps (D29), end-of-run facts; the combo (after 5, +15) and golden items (after 5 sorts, 1 in 12, × 2, +3 s) (D40) | — | ✅ 2026-10-24 |
| `AudioConfig` | Data | Audio | Every sound in the game, one slot each (27: 3 music, 24 effects, incl. the combo and golden-item slots of D40 and the star, new-best and rank-up slots of D37) in five groups with tooltips (D35); filled with Kenney CC0 sounds and the MintoDog music, some left empty on purpose (D33) | — | ✅ 2026-10-25 |
| `ScoreModel` | Model | Gameplay | Holds the level's items score; raises `Changed` | — | ✅ |
| `SortResult` ➕ | Model | Gameplay | Outcome of one drop: correct?, attempt number, points, show guide? | `WasteItemData` | ✅ |
| `LevelModel` ⭐ | Model | Gameplay | Shuffled order items appear in (`TakeNext`), points by attempt per item, guide rule (D7a), missed items (D27), completion (all sorted or missed), first-try accuracy, `GuideShown`, `AllFirstTry`, wrong drops and the contamination rate (M1), each bin's own rate (`PerBin`, D39) | `LevelData`, `ScoringConfig`, `ScoreModel`, `FieldItem`, `BinContamination` | ✅ 2026-10-24 |
| `LevelTimer` ➕ ⭐ | Model | Gameplay | Countdown: tick, pause, stop, time-up (raised once), time bonus, m:ss display, extra time for Challenge mode (`AddSeconds`) | — | ✅ 2026-10-11 |
| `LevelResult` ➕ | Model | Gameplay | A finished level: items score, time bonus, total, stars, perfect?, guide shown?, time left, wrong drops and all drops (contamination), missed items | `LevelModel`, `LevelTimer`, `ScoringConfig` | ✅ 2026-10-17 |
| `Contamination` ➕ ⭐ | Model | Gameplay | Wrong drops ÷ all drops, and as a rounded percentage (M1) | — | ✅ 2026-10-11 |
| `BinContamination` ➕ | Model | Gameplay | Each bin's own contamination rate (wrong drops into it ÷ all drops into it), for the bin meters (D39) | `Contamination` | ✅ 2026-10-24 |
| `ShuffleBag<T>` ➕ | Model | Gameplay | Hands out every item once per round in random order, never the same item twice in a row | — | ✅ 2026-10-11 |
| `ItemField` ➕ ⭐ | Model | Gameplay | The items on screen (D27): spawns one when there is room and the gap has passed, counts down each item's life (not while dragged), reports the ones that run out | `FieldItem` | ✅ 2026-10-17 |
| `FieldItem` ➕ | Model | Gameplay | One item on screen: its data, lifetime, time left, wrong drops so far, held?, golden? (D40) | `WasteItemData` | ✅ 2026-10-24 |
| `SpawnPositions` ➕ ⭐ | Model | Gameplay | A random free spot for a new item: inside the area, outside the banner, away from other items | — | ✅ 2026-10-17 |
| `StreakCounter` ➕ | Model | Gameplay | First-try sorts in a row, for the streak message (D32) | — | ✅ 2026-10-17 |
| `StarRating` ⭐ | Model | Gameplay | First-try accuracy → 0–3 stars | `ScoringConfig` | ✅ |
| `GuideMessage` 🔁 ⭐ | Model | Gameplay | Builds the guide text in the current language: correct bin + bin's sentence + item hint | `ILocalizationService`, `TextKeys` | ✅ 2026-10-11 |
| `PlayStarted`, `ItemSorted`, `ItemMissed`, `CountdownTicked`, `LevelCompleted` 🔁 | Event | Gameplay | EventBus messages; carry the attempt, tricky flag, item id and the `LevelResult`, so Audio, Achievements and the Recycling Guide can react without gameplay knowing about them. `ItemMissed` and `CountdownTicked` added 2026-10-17; `ItemAppeared`, `ItemPickedUp`, `ItemWarned`, `StreakReached`, `ClockLow`, `TimeUp` added 2026-10-18 for their sounds (D35); `ResultStarShown`, `PersonalBestShown`, `RankUpShown` added 2026-10-25 for the results reveal's sounds (D37) | — | ✅ 2026-10-25 |
| `AchievementIds` ➕ | Model | Achievements | The 10 ids | — | ✅ 2026-10-11 |
| `IAchievementStore` / `PlayerPrefsAchievementStore` ➕ | Model | Achievements | Unlocked ids saved on the device (through `PlayerPrefsIdSet`); `ResetAll` for Settings | — | ✅ 2026-10-11 |
| `AchievementTracker` ➕ ⭐ | Model | Achievements | All 10 unlock rules; listens to `PlayStarted`, `ItemSorted`, `ItemMissed` (breaks the streak), `LevelCompleted`, `GuideCardUnlocked`, `ChallengeFinished`; finished and 3-star levels kept by level number, so a retried level counts once (D34) | `IAchievementStore`, `EventBus` | ✅ 2026-10-18 |
| `DraggableItemView` ⭐ | View | Gameplay | The item card: drag (mouse or touch), name bubble on hover or tap (D31), red blink before it vanishes, glide back home, shrink into the bin, the missed-item note and flight (D32); the golden look: gold frame, pulsing glow, sparkle (D40) | `UiTween` | ✅ 2026-10-24 |
| `BinView` ⭐ | View | Gameplay | Labelled bin: reports which card was dropped, grows on hover, pulses when highlighted by the guide, shows "+10" / "Salah" / "Terlepas!" above itself with a bounce or shake (D30); its contamination meter (bar and percentage, hidden until the first drop, D39); with Reduce animations the text fades without rising (D37) | `UiTween` | ✅ 2026-10-25 |
| `HudView` 🔁 | View | Gameplay | Score, level and setting name, countdown (warning colour), time-up message, pause button; receives ready-made text; since v1.4 the score counts up, the lives shake and flash red when one is lost (`ShowLifeLost`), and the clock pulses each second in its last 10 s (D37) | `UiTween` | ✅ 2026-10-25 |
| `FeedbackView` | View | Gameplay | Correct / Incorrect popup; closes itself after 1.5 s and raises `Hidden` | `UiTween` | ❌ Not used since 2026-10-17 (D30); kept, to be archived |
| `HintView` ➕ | View | Gameplay | Guide banner (right side since 2026-10-17) that stays up until that item is sorted or missed | — | ✅ |
| `ResultsView` 🔁 | View | Gameplay | Items score, time bonus, total, missed items, contamination rate, stars (can be hidden), fact, Menu / Retry Level (D34) / Next Level (in that order since D43); "Finish" after Level 3; reused for the end of a Challenge run (no Retry); pops in and out through `PopupPanel` (D37); the level's best, "New best!" and "Rank up!" badges that pop in beside the stars (D38); in Challenge the golden-items line (D40) and the leaderboard line (D41); the reveal (D37): the total counts up, the stars and badges pop in one by one (raising `StarShown`, `NewBestShown`, `RankUpShown`), the buttons fade in; a tap skips to the end | `PopupPanel`, `UiTween` | ✅ 2026-10-25 |
| `SceneryView` ➕ | View | Gameplay | The level's setting picture: fills the screen without stretching, under a light tint (M4) | — | ✅ 2026-10-11 |
| `Bins` ➕ | View helper | Gameplay | Gives every bin its name (current language) and colour; used by levels and Challenge mode | `CategoryCatalog` | ✅ 2026-10-11 |
| `PauseView` | View | Gameplay | Resume / Restart / Settings / Menu (D42); swaps to the settings card with the volume sliders and Back; pops in and out through `PopupPanel` (D37) | `PopupPanel` | ✅ 2026-10-22 |
| `AudioSettingsView` / `AudioSettingsController` ➕ | V / C | Common | The Music and Sound-effects sliders with their percentages (`UI_AudioSettings.prefab`), on the Settings screen and the pause card; a slider move sets the volume through `IAudioService` (D44) | `IAudioService`, `ILocalizationService` | ✅ 2026-10-22 |
| `ItemLayerView` ➕ | View | Gameplay | The area items appear in; creates the cards; the spawn area and the keep-clear areas (the banner) | — | ✅ 2026-10-17 |
| `StreakView` ➕ | View | Gameplay | "x3 berturut-turut!" for a moment (D32); "Kombo!" under it in Challenge while the combo is on (D40) | `UiTween` | ✅ 2026-10-24 |
| `CountdownView` ➕ | View | Gameplay | "3, 2, 1, Mula!" before a level or a run; game time, so pause stops it (D32); each step punches in from 140 % and the numbers fade out (D37) | `UiTween` | ✅ 2026-10-25 |
| `UiTween` | Common | — | Small coroutine animations, all through one `Run` routine with an easing curve and a game-time or real-time clock (D37): `Fade`, `ScaleTo`, `CountUp`, pop-in, glide, shake, pulse; real-time glide for overlays; with Reduce animations every tween jumps to its end and the pulses hold still (`Reduced`) | `Ease`, `MotionPreference` | ✅ 2026-10-25 |
| `ListStagger` ➕ | Common | — | Fades and slides a list's items in one after another when the screen opens (0.03 s apart, real time), after the layout has placed them; keeps each item's own alpha; nothing with Reduce animations (D37). On the Achievements, Recycling Guide and Leaderboard lists | `UiTween` | ✅ 2026-10-25 |
| `PopupPanel` ➕ | Common | — | Opens and closes a pop-up panel: fade in with the card growing from 90 % (OutBack, 0.25 s, real time); closing lets clicks through at once and is faster (D37). `SetOpen` is what views call | `UiTween`, `Ease` | ✅ 2026-10-22 |
| `UiClickSound` ➕ | Common | — | Publishes `UiClicked` so the Audio feature can play the click cue; on a `Button`, or since 2026-10-25 a `Toggle` (checkbox) | `EventBus` | ✅ 2026-10-25 |
| `LocalizedText` ➕ | Common | Localization | Fixed label text in the current language, refreshed live on language change | `ILocalizationService` | ✅ 2026-10-11 |
| `RotateDeviceOverlay` ➕ | Common | — | Shows "please turn your device to landscape" on portrait screens | — | ✅ 2026-10-11 |
| `HoverFeedback` ➕ | Common | — | Grows a button while the pointer is over it (real time, so it works while paused); can show a tooltip; resets when the button is hidden. On every button in the game (D25). Publishes `UiHovered` for the hover sound (D35). Since v1.4 a press squashes it to 95 % and the release springs back; `Pulse()` for the Play button; keeps its size with Reduce animations (D37) | `EventBus`, `UiTween` | ✅ 2026-10-25 |
| `IResettableProgress` / `PlayerPrefsIdSet` ➕ | Common | — | What Reset progress clears; a set of ids saved in one PlayerPrefs value, shared by the achievement and Recycling Guide stores | — | ✅ 2026-10-11 |
| `ScoreController` | Controller | Gameplay | Keeps the HUD score in step with `ScoreModel` (passes the number and its text, so the HUD can count up) | `ScoreModel`, `HudView`, `ILocalizationService` | ✅ 2026-10-25 |
| `SortingController` ⭐ | Controller | Gameplay | A level's rules on the item field: drop → `LevelModel.Sort` → accept or reject (with the guide); time out → miss; streak; raises `AllItemsDone` and, after the last animation, `LevelFinished`; `Abort` stops a level and clears its items for Restart (D42) | `LevelModel`, `ItemField`, `ItemFieldPresenter`, `StreakView` | ✅ 2026-10-22 |
| `ItemFieldPresenter` ➕ | Controller | Gameplay | Shows an `ItemField` as cards, for the levels and Challenge mode: places new cards, tracks card ↔ item, reports drops and misses, plays accept / reject / miss, the blink and the guide; publishes `ItemAppeared`, `ItemPickedUp`, `ItemWarned` for their sounds; `MarkGolden` and the points style (normal, bonus, golden) for Challenge (D40) | `ItemLayerView`, `BinView`, `HintView`, `SpawnPositions` | ✅ 2026-10-24 |
| `TimerController` ➕ | Controller | Gameplay | Ticks the level timer, updates the HUD only when the shown second changes, shows the time-up message (not in Challenge mode, where time-up ends the run); publishes `ClockLow` and `TimeUp` for their sounds | `LevelTimer`, `HudView` | ✅ 2026-10-18 |
| `LevelFlowController` 🔁 | Controller | Gameplay | Sets up each level (bins, setting name and picture, HUD, timer), plays the 3-2-1, ticks the clock and the items only while the level runs, stops the timer when every item is done, builds the results (incl. contamination and missed items, the level's personal best and any rank-up, D38), publishes `PlayStarted` / `CountdownTicked` / `LevelCompleted`; `Restart` from the pause menu (D42); the final level's result marks Journey as finished, and Finish opens the nickname pop-up before the menu (D41); passes the total for the count-up and turns the results reveal's events into `ResultStarShown`, `PersonalBestShown`, `RankUpShown` (D37) | `LevelModel`, `TimerController`, `SortingController`, `CountdownView`, `ResultsView`, `ISceneLoader`, `PersonalBests`, `RankConfig`, `IPlayerProfileStore`, `NicknamePrompt` | ✅ 2026-10-25 |
| `PauseController` | Controller | Gameplay | Pause freezes game time and the timer; Resume / Restart (raises `RestartRequested`, D42) / Settings card / Menu (Menu keeps the game frozen under the scene fade; `Dispose` restores time) | `HudView`, `PauseView`, `ISceneLoader` | ✅ 2026-10-22 |
| `GameplayInstaller` | Installer | Gameplay | Wires the Gameplay scene and forwards `Update` to the level flow (clock and items); connects Restart to the level flow and the pause card's sliders to the audio service; creates the nickname prompt (D41) | All of the above | ✅ 2026-10-25 |
| `MainMenuView` / `MainMenuController` / `MainMenuInstaller` | V / C / I | MainMenu | Play opens the mode choice, which pops in (Kembara → Gameplay, Cabaran → Challenge, X closes it; D37 since 2026-10-22); How to Play; icon buttons for Recycling Guide, Achievements, Leaderboard (D41) and Settings; Quit as an X (hidden in the web build); version label | `ISceneLoader`, `ILocalizationService` | ✅ 2026-10-25 |
| `MenuIdleMotion` ➕ | View (motion) | MainMenu | The title floats, a decorative bin wiggles every 3–5 s, the Play button pulses every 4 s until pressed; real time; still with Reduce animations (D37) | `HoverFeedback`, `UiTween` | ✅ 2026-10-25 |
| `CategoryCardView` | View | HowToPlay | One example bin with its name and teaching sentence | — | ✅ |
| `HowToPlayView` / `HowToPlayController` / `HowToPlayInstaller` | V / C / I | HowToPlay | Fills the 4 category cards in the current language; Back | `ISceneLoader`, `ILocalizationService` | ✅ 2026-10-11 |
| `AchievementsView` / `AchievementRowView` / `AchievementsController` / `AchievementsInstaller` ➕ | V / C / I | Achievements | Count, the rank title and best stars (D38), and one row per achievement, locked or unlocked; Back | `IAchievementStore`, `AchievementCatalog`, `PersonalBests`, `RankConfig` | ✅ 2026-10-22 |
| `AchievementToastView` / `AchievementToastController` ➕ | V / C | Achievements | Queued "Achievement unlocked!" pop-ups that work on every screen and while paused; publishes `AchievementShown` as each one appears, for its sound | `ILocalizationService` | ✅ 2026-10-18 |
| `SettingsView` / `SettingsController` / `SettingsInstaller` ➕ | V / C / I | Settings | Language buttons, the sound sliders (D44), the Reduce animations checkbox (a `Toggle`, D37, `IMotionSettings`), Reset progress and Clear leaderboard (D41) sharing one confirmation that pops in (its question set from code); Reset clears every `IResettableProgress` (now including the personal bests and the player profile) and keeps the leaderboard; Back | `ILocalizationService`, `IAudioService`, the five resettable stores, `ILeaderboardStore` | ✅ 2026-10-25 |
| `SystemsInstaller` ➕ | Installer | Systems | Persistent prefab: registers the achievement, Recycling Guide, Challenge best-score and (since v1.4) personal-best, leaderboard and player-profile stores, attaches the achievement and Recycling Guide trackers, runs the toast queue | `WasteItemCatalog` | ✅ 2026-10-25 |
| `ChallengeModel` / `ChallengeSortResult` ➕ ⭐ | Model | Challenge | One run's rules: shuffled items, +10 and +2 s per first-try sort, a life lost per wrong drop or missed item, the guide at once, 0 points after a mistake, more items and shorter lifetimes every 5 sorts (M3, D29); each bin's own rate (`PerBin`, D39); the combo and golden items (`FirstTryRun`, `ComboActive`, `TryMakeGolden`, golden counts; D40) | `ShuffleBag`, `ChallengeConfig`, `ScoreModel`, `FieldItem`, `BinContamination` | ✅ 2026-10-24 |
| `IChallengeBestStore` / `PlayerPrefsChallengeBestStore` ➕ | Model | Challenge | Best score on the device; `Submit` says whether a score is a new best | — | ✅ 2026-10-11 |
| `ChallengeFinished` ➕ | Event | Challenge | Score and new-best flag, for achievements | — | ✅ 2026-10-11 |
| `ComboStarted`, `GoldenItemAppeared` ➕ | Event | Challenge | The combo turned on; a golden item appeared; for their sounds (D40) | — | ✅ 2026-10-24 |
| `ChallengeController` / `ChallengeInstaller` ➕ | C / I | Challenge | The run on the gameplay views: 3-2-1, the item field, drops and misses (the HUD's life-lost flash, D37), difficulty steps; ends on 0 lives or 0:00 after the last animation; end-of-run screen with the leaderboard line (D41) and the score counting up; Play Again; the installer connects the pause card's Restart to `Begin` (D42) | Challenge model, `ItemFieldPresenter`, gameplay views, `TimerController`, `LeaderboardSubmission` | ✅ 2026-10-25 |
| `NicknameRules` ➕ | Model | Leaderboard | What counts as a nickname: 3–12 characters after trimming, letters, numbers and spaces only (D41) | — | ✅ 2026-10-25 |
| `LeaderboardModel` / `LeaderboardEntry` / `LeaderboardJson` ➕ ⭐ | Model | Leaderboard | The leaderboard rules: top 10, one row per nickname (case ignored, keeping its best), highest first, older first on a tie, 0 not entered; `Submit` returns the rank or 0; the entries written to and read from JSON (a damaged value reads as empty) (D41) | `NicknameRules` | ✅ 2026-10-25 |
| `LeaderboardSubmission` / `LeaderboardOutcome` ➕ | Model | Leaderboard | Offers a Challenge score to the leaderboard: needs Journey finished, then a nickname; saves a placed score; says which of the four end-card lines applies (D41) | `IPlayerProfileStore`, `ILeaderboardStore`, `LeaderboardModel` | ✅ 2026-10-25 |
| `ILeaderboardStore` / `PlayerPrefsLeaderboardStore` ➕ | Model | Leaderboard | The leaderboard as JSON in one PlayerPrefs value; **not** cleared by Reset progress, only by its own `Clear` (the developer's choice) (D41) | `LeaderboardJson` | ✅ 2026-10-25 |
| `IPlayerProfileStore` / `PlayerPrefsPlayerProfileStore` ➕ | Model | Leaderboard | The nickname and whether Journey has been finished on this device; cleared by Reset progress (D41) | `NicknameRules` | ✅ 2026-10-25 |
| `NicknamePanelView` / `NicknamePrompt` ➕ | V / C | Leaderboard | The nickname pop-up (`UI_NicknamePanel`): title, message, text box, rules, Save (off until valid) and Skip; the prompt fills in the saved nickname, saves the cleaned one and tells its caller whether it was saved. Used after Level 3 and on the Leaderboard screen (D41) | `IPlayerProfileStore`, `ILocalizationService`, `PopupPanel` | ✅ 2026-10-25 |
| `LeaderboardView` / `LeaderboardRowView` / `LeaderboardController` / `LeaderboardInstaller` ➕ | V / C / I | Leaderboard | The Leaderboard screen: up to 10 rows (`UI_LeaderboardRow`: rank circle in gold, silver or bronze for the top 3, nickname, score, date), the player's row highlighted, the empty state, Change nickname (once Journey is finished), Back (D41) | `ILeaderboardStore`, `IPlayerProfileStore`, `NicknamePrompt`, `ISceneLoader` | ✅ 2026-10-25 |
| `IRecyclingGuideStore` / `PlayerPrefsRecyclingGuideStore` ➕ | Model | Recycling Guide | Unlocked cards saved on the device (M2) | `PlayerPrefsIdSet` | ✅ 2026-10-11 |
| `RecyclingGuideTracker` / `GuideCardUnlocked` ➕ ⭐ | Model / Event | Recycling Guide | Unlocks an item's card on its first first-try sort, in a level or a Challenge run; publishes the new count | `EventBus` | ✅ 2026-10-11 |
| `GuideCardView` / `RecyclingGuideView` / `RecyclingGuideController` / `RecyclingGuideInstaller` ➕ | V / C / I | Recycling Guide | Grid of 36 cards (locked or unlocked) and the detail panel, which fades in on each pick (D37); Back | `WasteItemCatalog`, `CategoryCatalog`, `IRecyclingGuideStore` | ✅ 2026-10-25 |
| `GameAudio` | Feature | Audio | One `AudioConfig` slot per EventBus message: clicks, hover, items (appear, pick up, sort, guide, warning, miss, streak), countdown, clock low, time up, level complete, Challenge over or new record, achievement, Recycling Guide card, combo start and golden item (D40), the results reveal's star, new best and rank up (D37); menu, gameplay and Challenge music | `EventBus`, `AudioService`, `AudioConfig` | ✅ 2026-10-25 |
| Test classes ➕ | Tests | — | 226 Edit Mode test cases (see A10); `TestData` has in-memory versions of every store, the leaderboard and player profile included | — | ✅ 226/226 pass (2026-10-25) |

#### Script details

Each entry becomes one script figure and its explanatory paragraph.

##### `LevelModel` (Model, Gameplay) ⭐
- **Purpose:** All the rules of one level, in plain C# with no Unity scene objects, so it can be unit tested.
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
- **Purpose:** Turns a mistake into a teaching moment (cognitive outcome of the IPO model), in the current language.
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
- **Purpose:** Drag-and-drop (storyboard A1), the name bubble (D31) and the vanishing warning (D27). Only moves and
  shows the card; never decides if a drop is right.
- **Key members:** `OnBeginDrag` / `OnDrag` / `OnEndDrag`, `OnPointerEnter` / `Exit` / `Click`, `SetWarning`,
  `ReturnHome()`, `AcceptInto(bin)`, `VanishInto(bin, note)`, `Show(name, icon)`.
- **Excerpt for report:** `OnBeginDrag` (turns off its own raycast blocking so the bin underneath receives the drop)
  and `OnDrag` (moves with the pointer, corrected for screen scaling).

##### `BinView` (View, Gameplay) ⭐
- **Purpose:** The drop target. Reports `ItemDropped(this, card)`; grows on hover; pulses when the guide
  highlights it; shows the feedback above itself (D30).
- **Excerpt for report:** `OnDrop`, to show that the view only reports and leaves the judging to the controller;
  `ShowFeedback` for the feedback that replaced the popup.

##### `SortingController` (Controller, Gameplay) ⭐
- **Purpose:** The IPO "Process" loop in code: user judgement → behaviour (drop) → system feedback.
- **Key members:** `Begin(LevelModel)`, `Tick(seconds)`, `OnDropped(item, bin)`, `OnMissed(item)`, events
  `AllItemsDone` and `LevelFinished`.
- **Collaborates with:** `LevelModel`, `ItemField`, `ItemFieldPresenter`, `StreakView`; publishes `ItemSorted` and
  `ItemMissed`.
- **Excerpt for report:** `OnDropped`, the clearest single view of the game's core loop, and `OnMissed`.

##### `Contamination` (Model, Gameplay) ⭐
- **Purpose:** The contamination rate (M1) as one pure function, shared by the levels and Challenge mode.
- **Key members:** `Rate(wrongDrops, totalDrops)`, `Percent(wrongDrops, totalDrops)`.
- **Excerpt for report:** both functions (two lines each), with the link to real-life contamination in the
  report's problem statement.

##### `ChallengeModel` (Model, Challenge) ⭐
- **Purpose:** The rules of one Challenge run (M3), in plain C# so they are unit tested.
- **Key members:** `TakeNext()`, `Sort(FieldItem, WasteCategory)` → `ChallengeSortResult` (the `SortResult`, seconds
  added, lives left); `Miss(item)`; `MaxOnScreen`, `LifetimeSeconds` (the difficulty steps, D29); `LivesLeft`,
  `IsOutOfLives`, `FirstTryCount`, `WrongDropCount`, `MissedCount`, `DropCount`.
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

### A5. Game flow → Report 4.3.2

The final flowchart is Figure 3.3 updated with the changes in A6 (How to Play branch, Menu return,
Pause). Redraw it once production is complete.

Flow as implemented and verified in Play Mode (2026-10-11):

- **Main menu (Malay by default, since 2026-10-17):** Main (Play) → "Pilih Mod": Kembara → Gameplay,
  Cabaran → Challenge, X → back to the menu. Cara Bermain (How to Play) → Back. Icons at the top right:
  ? (Recycling Guide) → Back; trophy (Achievements) → Back; podium (Leaderboard, since v1.4) → Change nickname
  (once Journey is finished), Back; gear (Settings) → language, sound sliders, Reset progress and Clear leaderboard
  (each with a confirmation) → Back. X at the bottom right (Quit) closes the Windows build (not shown in the web build).
- **Level start:** the setting (campus, kitchen, gotong-royong) with its picture, the bins for that level
  (2 / 3 / 4) and the timer (45 / 60 / 80 s) appear, then "3, 2, 1, Mula!" (since 2026-10-17).
- **Gameplay loop (since 2026-10-17, D27):** items appear at random spots, up to 2 / 3 / 4 at once → the player
  drags one to a bin → correct?
  - **Yes:** points for this item's attempt (+10 / +5 / +2) rise over the bin, which bounces; the item is gone.
  - **No:** "Salah" over the bin, which shakes; no points; the item goes back to its spot (with the guide on the
    mistake that leaves only the correct bin).
  - **Not sorted in time** (10 / 8 / 6 s; it blinks red for the last 2 s): the item shows its correct bin, flies
    into it, and is missed (no points, not right first time).
  - **Timer:** runs throughout, stops on pause. At 0:00 it shows "Masa tamat, teruskan!" and the level
    carries on with no time bonus.
- **End of level:** every item sorted or missed → the timer stops → results (items score + time bonus = total,
  missed items, contamination rate, stars, recycling fact) → Menu, Retry Level, or Next Level. After Level 3 (which
  marks Journey as finished): Finish → the nickname pop-up (Save or Skip) → main menu (since v1.4, D41).
- **Challenge:** "3, 2, 1, Mula!" → items appear as in the levels → correct first try: +10 and +2 s; wrong: a life
  lost, the guide shows, the item goes back (0 points if sorted later); missed: a life lost. Every 5 sorts, one
  more item at once and a shorter lifetime. The run ends at 0 lives or 0:00 → end screen (since v1.4 with the
  leaderboard line: the place, or how to join) → Play Again, or Menu.
- **Recycling Guide:** cards unlock during levels and Challenge runs, on first-try correct sorts. On the
  screen: pick a card → its bin, reason and hint (or how to unlock it) → Back.
- **Achievements:** a toast appears on any screen when one unlocks.
- **Pause:** Resume, Restart, Settings (the sound sliders), or Menu (Restart and Settings since v1.4, D42).

| Item | Status |
|---|---|
| Final flowchart redrawn with A6 changes | ⬜ |

### A6. Design changes from Chapter 3 → Report 4.3.2 / 4.3.3

Record every place where the build differs from, or fills a gap in, the Chapter 3 design, with the reason.

**Baseline:** in rows 1–24, "Chapter 3 says" means the June 2026 proposal (`FYP_Report_version9_corrected.pdf`).
The overhauled report is complete: Chapter 1 v5.4, Chapter 2 v1.6 and Chapter 3 v1.3 (rewritten 11–19 October 2026).
It already describes the game as of v1.3 (rows 1–24 and decisions up to D35), as checked in Iteration 11
(`GAME_UPDATE_2026-10-19.md`). Where the game and the refined chapters differed, the game was changed to match (D36).
So Chapter 4 only needs to explain changes made **after** the overhaul. From now on, "Chapter 3 says" means the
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
| 21 | Canva graphics in a child-friendly style (Table 3.3, Table 3.5) | **AI-generated art** in a clean, flat style. Until then, generated placeholder shapes, and free-licensed photos (source and licence recorded in A8) as placeholder backgrounds and, since 2026-10-17, item pictures (D33) | Faster to produce a consistent set of 36+ items; the AI tool is disclosed in the report (D19) | 2026-10-11 |
| 22 | One item at a time; the flowchart's loop is "show item → drag → feedback → next item" | Items **appear at random spots, several at once**, and **disappear** if not sorted in time (they blink first). A missed item counts as not right first time and is listed on the results; Challenge mode works the same, and a miss costs a life. Harder levels: more items at once, shorter lifetimes | Developer's request: more pace and attention for adult players (D27–D29) | 2026-10-17 |
| 23 | Scenes 4 and 5 are popups (Correct, Incorrect) | No popups: the points or "Salah" appear over the bin, which bounces or shakes; the guide banner stays on the right | With several items on screen, a popup would block play (D30) | 2026-10-17 |
| 24 | Items show a picture only | Hovering over an item (or tapping it) grows it and shows its name in a small bubble; a missed item shows its correct bin; a streak message; "3, 2, 1" before each level; sound effects | Developer's request and approved extras (D31, D32) | 2026-10-17 |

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
| M1 | **Contamination rate** | Results screen: "Kadar pencemaran / Contamination rate: x %" = wrong drops ÷ all drops in the level, with a one-line explanation that one wrong item can spoil a whole load of recyclables | R, S | Low: the level already counts wrong attempts | ✅ v1.2 |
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
| D23 | Version numbers: v1.0 first prototype, v1.1 the 11 October changes, v1.2 the adult mechanics, v1.3 the 17 October changes (menu, lower bins, items that appear and disappear); shown bottom-left on the main menu, read from Player Settings (how to change it: `GAME_SYSTEMS.md` §10.6) | 2026-10-11, v1.3 on 2026-10-17 |
| — | ~~Main menu buttons in two columns; Quit in the bottom-right corner~~ Replaced by D24 | 2026-10-11 |
| D24 | Main menu redesigned (developer's request): one Play button that opens a mode choice, **Kembara** (Journey; the three levels, named for travelling campus → kitchen → gotong-royong) or **Cabaran** (Challenge); How to Play under Play; Recycling Guide (?), Achievements and Settings as icons at the top right; Quit as an X at the bottom right | 2026-10-17 |
| D26 | No green ground strip in the play screens; bins anchored low so the bottom quarter of each can is off-screen; the bin's name sits on a white tag in the middle of the can until the final bin art (with its own logo at the centre) replaces it | 2026-10-17 |
| D25 | Every button grows slightly under the pointer (on touch: while pressed). Icon-only buttons also show their name while hovered, so the ? is not mistaken for help | 2026-10-17 |
| D27 | Items appear at random free spots (never under the guide banner, spread out when there is room), several at once: 2 / 3 / 4 in Levels 1 / 2 / 3, with a 0.8 / 0.7 / 0.6 s gap. Each lasts 10 / 8 / 6 s and blinks red for its last 2 s; dragging pauses its countdown. A wrong drop sends it back to its spot (D1 still applies while it lasts). An item not sorted in time is **missed for good**: no points, not right first time (it lowers the stars like a mistake), shown as "Terlepas: N" on the results, and **not** counted as contamination (nothing went into a wrong bin) | 2026-10-17 |
| D28 | The level clock and time bonus stay. A new item appears whenever there is room; the level ends when every item has been sorted or missed | 2026-10-17 |
| D29 | Challenge mode uses the same item field. A missed item costs a life. It starts with 2 items at once lasting 9 s; every 5 sorted items add one more (up to 5) and take 0.5 s off (down to 4 s); 0.7 s gap | 2026-10-17 |
| D30 | No Correct / Incorrect popup: "+10" (or +5, +2) rises over the bin as it bounces; "Salah" (in Challenge, "Nyawa tinggal: N") as it shakes; "Terlepas!" when a missed item lands. The guide banner moved to the right side | 2026-10-17 |
| D31 | Pointing at an item (or tapping it on a touch screen) grows it a little and fades in its name in a small bubble above it | 2026-10-17 |
| D32 | Extras approved by the developer: a missed item shows "Sepatutnya: [bin]" and flies into its correct bin; a streak message from 2 first-try sorts in a row (display only, no points); "3, 2, 1, Mula!" before each level and Challenge run (the clock waits); free sound effects | 2026-10-17 |
| D34 | Retry Level: every level's results card has "Ulang Tahap" (Retry Level) between Next and Menu; it restarts the same level from scratch (score 0, full clock, countdown, reshuffled items). It is not a new play, so "in one play" achievements carry on and count each level once, by its number. Challenge keeps its "Main Lagi" (Play Again) instead | 2026-10-18 |
| D35 | Every sound has its own slot in `AudioConfig` (22: menu, gameplay and Challenge music; click, hover; item appears, pick up, correct, wrong, guide, item warning, missed, streak; countdown, "go", clock low, time up, level complete, Challenge over, new record; achievement, Recycling Guide card). Slots may be left empty for silence | 2026-10-18 |
| D33 | Placeholder item pictures: free-licence photos from Wikimedia Commons (public domain, CC0, CC BY, CC BY-SA), cropped square, recorded in A8 until the AI art replaces them. Sound effects: Kenney's CC0 packs. Music still to choose | 2026-10-17 |
| D37 | **UI animation and polish** (v1.4, `GAME_UPDATE_2026-10-22.md` §2; ARCS: **Attention**). Short (0.15–0.35 s), eased animations that feel quick, never childish: scene fade, pop-up panels, button press, menu idle motion, countdown punch, score count-up, lives and timer feedback, an animated results card, list stagger, Recycling Guide cross-fade, and a Reduce animations setting (the developer's choice). Gameplay animations use game time (they freeze on pause); menus, panels and overlays use real time. All built (Iteration 12 steps 1 and 6). **Reduce animations** (the developer's choice): every UI tween jumps to its end, a scene change is a cut, idle motion and pulses stay still; information (points, red lives and clock, the blink) still shows and gameplay timings don't change; a skipped results reveal plays no star or badge sounds. New sounds for the results reveal (star, new best, rank up) | 2026-10-22, completed 2026-10-25 |
| D40 | **Challenge combo and golden item** (v1.4, `GAME_UPDATE_2026-10-22.md` §5; ARCS: **Attention, Satisfaction**). Challenge only, every number in `ChallengeConfig`. Combo: from 5 first-try sorts in a row, each further first-try sort scores +15 instead of +10 (time bonus unchanged); a wrong drop, a miss or a sort after a mistake ends it; "Combo!" shows with the streak. Golden item: after 5 sorts, a new item has a 1-in-12 chance of being golden (never two at once); first try double points (+20, +30 in a combo) and +3 s; mistakes cost one life as usual; the end card shows "Golden items: N of M". The base Challenge rules and Challenge Champion (200 points) don't change, so the achievement is easier to reach | 2026-10-24 |
| D39 | **Contamination meter on each bin** (v1.4, `GAME_UPDATE_2026-10-22.md` §4; ARCS: **Relevance**). Each bin shows its own contamination rate during play (wrong drops into it ÷ all drops into it) as a bar from green to red with the percentage, animated with the bin's bounce or shake, hidden until the first drop into it, and reset every level, retry, restart and Challenge run. Placed **above** the name tag rather than under it, because the bins' lower quarter is off-screen (D26) and under the tag is too close to the screen edge on a phone | 2026-10-24 |
| D38 | **Personal bests and rank titles** (v1.4, `GAME_UPDATE_2026-10-22.md` §3; ARCS: **Confidence, Satisfaction**). Each Journey level keeps its best total and best stars on the device; the results card shows "Best", a "New best!" badge and a "Rank up!" badge; ranks from the summed best stars (0–2 Recycling Rookie, 3–5 Smart Sorter, 6–8 Recycling Expert, 9 Waste Warrior; thresholds and titles in `RankConfig`); the Achievements screen shows the rank. A first finish with points counts as a new best. Reset progress clears the bests | 2026-10-22 |
| D41 | **Nickname and device-only Challenge leaderboard** (v1.4, `GAME_UPDATE_2026-10-22.md` §6; ARCS: **Satisfaction, Attention**). A player who has finished all three Journey levels on the device can choose a nickname (3–12 letters, numbers or spaces); the pop-up opens on Finish after every completed Journey and asks for a nickname, not a real name. Challenge scores then go on a top-10 leaderboard kept **only on the device** (no accounts, no network, no personal data): one row per nickname, highest first, older first on a tie. The end card shows the place, or how to join (finish Journey; or, a case the update doesn't cover, choose a nickname on the Leaderboard screen). New Leaderboard screen and main-menu icon. **Reset progress keeps the leaderboard** and clears the nickname and the Journey mark; a separate "Clear leaderboard" button in Settings empties it (the developer's choice, 22 Oct, so scores build up across testers on a shared beta laptop; this changes the update's §1 and §6). The online leaderboard stays future work (§C3) | 2026-10-25 |
| D42 | **Pause menu: Restart and Settings** (the developer's request, 22 Oct; not in the update). The pause card has Resume, Restart, Settings and Menu. Restart starts the level again from 0 with the countdown (not a new play, like Retry Level) or, in Challenge, a fresh run. Settings opens a small settings card over the paused game with the sound sliders; language and Reset progress stay on the Settings screen | 2026-10-22 |
| D43 | **Results buttons reordered** (the developer's request, 22 Oct): Menu, Retry Level, Next Level, so the button that moves on is on the right where players expect it (Challenge: Menu, Play Again) | 2026-10-22 |
| D44 | **Sound settings** (the developer's request, 22 Oct): Music and Sound-effects volume sliders (0–100 %) on the Settings screen and the pause menu's settings card; saved on the device; Reset progress keeps them, like the language | 2026-10-22 |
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
| 1 Main Menu | T1 | Game title | `MainMenuCanvas/Title` ("RECREO") | ✅ |
| | G1 | Background | `Background`, `Ground`, 4 decorative bins in the Malaysian bin colours (placeholder) | ✅ |
| | B1 | Play button (opens the mode choice, D24) | `MenuButtons/PlayButton` ("Main" / "Play"), centre | ✅ |
| | B2 | How-to-play button | `MenuButtons/HowToPlayButton` ("Cara Bermain"), under Play | ✅ |
| | ➕ B4 | Achievements button (D12) | `IconButtons/AchievementsButton` (trophy icon, top right) | ✅ |
| | ➕ B5 | Settings button (D13) | `IconButtons/SettingsButton` (gear icon, top right) | ✅ |
| | ➕ B8 | Leaderboard button (D41) | `IconButtons/LeaderboardButton` (podium icon, `PH_Podium`, top right, between the trophy and the gear; hover label "Papan Pendahulu") | ✅ |
| | ➕ B7 | Recycling Guide button (M2) | `IconButtons/RecyclingGuideButton` (? icon, top right) | ✅ |
| | B3 | Quit button | `QuitButton` (X icon, bottom right; hidden in the web build) | ✅ |
| | ➕ A1 | Hover feedback (D25) | `HoverFeedback` on every button; icon buttons show their name (`Tooltip`); since v1.4 a press squashes to 95 % and springs back (D37) | ✅ |
| | ➕ A2 | Idle motion (D37) | `MenuIdleMotion` on `MainMenuCanvas`: the title floats, a decorative bin wiggles, the Play button pulses until pressed | ✅ |
| ➕ 1a Mode choice (D24) | T1 | Title | `ModePanel/Card/Title` ("Pilih Mod") | ✅ |
| | ➕ A1 | Pop-in (D37) | `ModePanel` `PopupPanel`: fades in, card grows from 90 % | ✅ |
| | B1 | Journey | `ModePanel/Card/JourneyButton` ("Kembara" + description) → Gameplay | ✅ |
| | B2 | Challenge (M3) | `ModePanel/Card/ChallengeButton` ("Cabaran" + description) → Challenge | ✅ |
| | B3 | Close | `ModePanel/Card/CloseButton` (X icon) | ✅ |
| | ➕ T2 | Version (D23) | `VersionLabel`, bottom-left ("v1.3") | ✅ |
| | S1 | Background music | `GameAudio` → `AudioConfig.MenuMusic` (slot ready, no clip yet) | 🟨 |
| 2 How to Play | T1 | Instruction text | `Title` + `Instructions` (4 steps: items appear and vanish, drag to the right bin, point or tap for the name, first try and time bonus) + the bin cards' sentences | ✅ |
| | G1 | Example bins and items | 4 `UI_CategoryCard`s (Paper, Plastic & Metal, Glass, General Waste) + draggable `ExampleItem` with the newspaper photo, caption under it (A6 #9) | ✅ |
| | B1 | Back button | `BackButton` | ✅ |
| | S1 | Background music | `GameAudio` → `AudioConfig.MenuMusic` (slot ready, no clip yet) | 🟨 |
| 3 Gameplay | T1 | Score | `HUD/ScoreLabel` ("Skor: 0") | ✅ |
| | T2 | Level indicator | `HUD/LevelLabel` ("Tahap 1") | ✅ |
| | ➕ T3 | Timer (D11) | `HUD/TimerLabel` (m:ss, red in the last 10 s) | ✅ |
| | ➕ T4 | Time-up message (D11) | `HUD/TimeUpLabel` ("Masa tamat, teruskan!") | ✅ |
| | G1 | Labelled bins | `PlayArea/Bins`: 4 × `UI_Bin` (colour **and** name on a tag in the middle of the can; bottom quarter off-screen, D26); 2 / 3 / 4 shown by level | ✅ |
| | G2 | Waste items (D27) | Item cards (`UI_ItemCard`: photo, D33) created in `PlayArea/ItemLayer` at random spots, 2 / 3 / 4 at once | ✅ |
| | B1 | Pause button | `HUD/PauseButton` | ✅ |
| | A1 | Drag-and-drop animation | `DraggableItemView`: grows while dragged (mouse or touch), glides back, shrinks into the bin; bins grow on hover | ✅ |
| | ➕ A3 | Item name on hover or tap (D31) | The card's `Bubble` (name, fades in) | ✅ |
| | ➕ A4 | Vanishing warning and missed item (D27, D32) | Red frame and blink for the last 2 s; "Sepatutnya: …" in the bubble, then the card flies into its bin; the bin shows "Terlepas!" | ✅ |
| | ➕ T6 | Streak (D32) | `HUD/StreakLabel` ("x3 berturut-turut!") | ✅ |
| | ➕ T7 | Bin contamination meter (D39) | Each `UI_Bin`'s `Meter`: a white pill above the name tag with a green-to-red bar and "33%"; hidden until the first drop into that bin | ✅ |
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
| 6 Level Complete | T1 | Level score | `ResultsPanel/Card`: `Title`, `ItemsScore`, `TimeBonus`, `Total` (D11) | ✅ |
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
| | B2 | Menu button | `PausePanel/Card/MenuButton` | ✅ |
| ➕ 8 Achievements (D12) | T1 | Title | `AchievementsCanvas/Title` ("Pencapaian") | ✅ |
| | T2 | Count | `CountLabel` ("4 daripada 10 dibuka") | ✅ |
| | ➕ T3 | Rank title (D38) | `RankLabel` ("Pengasing Bijak · 3 daripada 9 bintang") | ✅ |
| | G1 | Achievement list | `Rows`: 10 × `UI_AchievementRow` (tick or lock, name, description); the rows fade and slide in one by one (`ListStagger`, D37) | ✅ |
| | B1 | Back button | `BackButton` | ✅ |
| ➕ 9 Settings (D13) | T1 | Title | `SettingsCanvas/Title` ("Tetapan") | ✅ |
| | B1 / B2 | Language buttons | `MalayButton` ("Bahasa Melayu"), `EnglishButton` ("English"); the current one is highlighted | ✅ |
| | ➕ G1 | Sound sliders (D44) | `AudioSettings` (`UI_AudioSettings`): "Bunyi", Muzik and Kesan bunyi sliders with percentages | ✅ |
| | ➕ B6 | Reduce animations (D37) | `ReduceMotionToggle`: a checkbox (`Box` with a teal `Checkmark`) and its label "Kurangkan animasi"; ticked = on | ✅ |
| | B3 | Reset progress | `ResetButton` → `ConfirmPanel` ("Ya, padam" / "Batal"; pops in, D37) → `StatusLabel`; since v1.4 also clears the nickname and keeps the leaderboard (D41) | ✅ |
| | ➕ B5 | Clear leaderboard (D41) | `ClearLeaderboardButton` ("Kosongkan papan pendahulu", beside Reset) → the same `ConfirmPanel` with its own question → `StatusLabel` | ✅ |
| | B4 | Back button | `BackButton` | ✅ |
| ➕ Overlay | G1 | Achievement toast (D12) | `Systems/Overlay/AchievementToast` (star, "Pencapaian dibuka!", name); appears on any screen | ✅ |
| | G2 | Rotate-device prompt | `Systems/Overlay/RotateDeviceOverlay` (portrait screens only) | ✅ |
| | ➕ G3 | Scene fade (D37) | `Systems/Overlay/SceneFade` (dark navy layer; fades out and in on every scene change) | ✅ |
| 3 Gameplay | ➕ G3 | Real-life setting background (M4) | `Scenery` (`SceneryView`: photo from `LevelData.background`, filled without stretching, 45 % white tint) | ✅ |
| | ➕ T5 | Setting name (M4) | `HUD/SettingLabel` ("Kampus universiti", "Dapur rumah", "Gotong-royong") | ✅ |
| 6 Level Complete | ➕ T3 | Contamination rate (M1) | `ResultsPanel/Card/Contamination` + `ContaminationNote` | ✅ |
| ➕ 10 Recycling Guide (M2) | T1 | Title | `RecyclingGuideCanvas/Title` ("Panduan Kitar Semula") | ✅ |
| | T2 | Count | `CountLabel` ("1 daripada 36 kad dibuka") | ✅ |
| | G1 | Card grid | `Cards`: 36 × `UI_GuideCard` in a 6 × 6 grid (bin-colour strip when unlocked, lock when locked) | ✅ |
| | G2 | Detail panel | `Detail`: icon, name, bin pill, bin sentence, item hint; or how to unlock the card; fades in on each pick, and the cards come in one by one (D37) | ✅ |
| | B1 | Back button | `BackButton` | ✅ |
| ➕ 11 Challenge mode (M3) | T1 | Score | `HUD/ScoreLabel` | ✅ |
| | T2 | Lives | `HUD/LevelLabel` ("Nyawa: 3") | ✅ |
| | T3 | Countdown | `HUD/TimerLabel` (starts at 1:00; +2 s per first-try sort) | ✅ |
| | T4 | Rules | `HUD/RulesLabel` | ✅ |
| | G1 | Bins and items | As Scene 3 (items appear and vanish; more at once as the run goes on, D29), always all four bins; warmer background | ✅ |
| | G2 | End-of-run screen | `ResultsPanel` reused: "Cabaran Tamat!" or "Rekod Baharu!", first-try count, best score, score, missed items, contamination, "Item emas: N daripada M" (D40), the leaderboard line (`Card/LeaderboardLabel`, D41), fact; no stars | ✅ |
| | ➕ T5 | Combo (D40) | `HUD/StreakLabel/ComboLabel` ("Kombo!", under the streak message) and bigger points text over the bin | ✅ |
| | ➕ G3 | Golden item (D40) | A card with a gold frame, an orange glow (`Glow`, `PH_Glow`) and a sparkle (`Sparkle`, 4 stars); gold "+20" / "+30" over the bin | ✅ |
| | B1 / B2 | Play Again / Menu | `NextButton` ("Main Lagi"), `MenuButton` | ✅ |
| | B3 | Pause | As Scene 7 | ✅ |
| ➕ 12 Leaderboard (D41) | T1 | Title | `LeaderboardCanvas/Title` ("Papan Pendahulu") | ✅ |
| | T2 | Subtitle | `Subtitle` ("Cabaran · skor pada peranti ini") | ✅ |
| | G1 | Score list | `Rows`: up to 10 × `UI_LeaderboardRow` (rank circle, gold / silver / bronze for the top 3; nickname; score; date); the player's row highlighted | ✅ |
| | T3 | Empty state | `EmptyLabel` ("Belum ada skor. …") | ✅ |
| | B1 | Change nickname | `ChangeNicknameButton` ("Tukar nama samaran"; only once Journey is finished) → `NicknamePanel` | ✅ |
| | B2 | Back button | `BackButton` | ✅ |
| ➕ 13 Nickname pop-up (D41) | T1 | Title | `NicknamePanel/Card/Title` ("Kembara selesai!" after Level 3; "Tukar nama samaran anda" from the Leaderboard screen) | ✅ |
| | T2 | Message and rules | `Card/Message`, `Card/Rules` ("3–12 huruf, nombor atau ruang. Gunakan nama samaran, bukan nama sebenar.") | ✅ |
| | G1 | Text box | `Card/Input` (`TMP_InputField`, the saved nickname filled in) | ✅ |
| | B1 / B2 | Save / Skip | `Card/SaveButton` ("Simpan", off until the nickname is valid), `Card/SkipButton` ("Langkau") | ✅ |

🟨 = wired in code and data, waiting for the sound files (now only the music). "Not yet listened to": the clip is
assigned and the sound was seen to start, but nobody has heard it yet.

#### Waste item list

**Status: DRAFT (the 11 October 2026 list, regrouped into the three settings in v1.2, D20), in the game and
awaiting the developer's review of the
Malay text and the ⚠ classifications** (check against SWCorp or recycler guidance before the beta test).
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
| 2 | 9 | `milk_carton` ★ ⚠ | Milk carton | Kotak susu | Paper | Mostly paper, with thin layers inside. |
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
| 3 | 23 | `aerosol_can` ⚠ | Empty aerosol can | Tin aerosol kosong | Plastic & Metal | Only when it is completely empty. |
| 3 | 24 | `shampoo_bottle` | Shampoo bottle | Botol syampu | Plastic & Metal | Rinse it first. |
| 3 | 25 | `glass_bottle` | Glass bottle | Botol kaca | Glass | |
| 3 | 26 | `glass_juice_bottle` | Glass juice bottle | Botol jus kaca | Glass | |
| 3 | 27 | `banana_peel` | Banana peel | Kulit pisang | General Waste | Food waste is not recyclable. |
| 3 | 28 | `leftover_rice` | Leftover rice | Sisa nasi | General Waste | |
| 3 | 29 | `used_tissue` | Used tissue | Tisu terpakai | General Waste | Dirty paper can't be recycled. |
| 3 | 30 | `greasy_pizza_box` ★ | Greasy pizza box | Kotak piza berminyak | General Waste | Oil and food stop paper from being recycled. |
| 3 | 31 | `receipt` ★ ⚠ | Receipt | Resit | General Waste | Shiny receipt paper is not recyclable. |
| 3 | 32 | `paper_coffee_cup` ★ ⚠ | Paper coffee cup | Cawan kopi kertas | General Waste | It has a plastic lining inside. |
| 3 | 33 | `broken_mirror` ★ | Broken mirror | Cermin pecah | General Waste | A mirror isn't bottle glass. |
| 3 | 34 | `broken_ceramic_plate` ★ | Broken ceramic plate | Pinggan seramik pecah | General Waste | Ceramic isn't glass. |
| 3 | 35 | `styrofoam_box` ★ ⚠ | Styrofoam food box | Bekas makanan polistirena | General Waste | Usually not accepted for recycling in Malaysia. |
| 3 | 36 | `chip_packet` ★ | Chip packet | Paket kerepek | General Waste | Mixed plastic and foil layers. |

Level 3 look-alike pairs: paper bag and magazine vs greasy pizza box and receipt; glass bottle vs broken
mirror; plastic food container vs styrofoam box. Since v1.2, cereal box (Level 2) vs greasy pizza box and
vinegar bottle (Level 2) vs broken mirror are in different levels; Challenge mode mixes all 36.

Removed (D15): AA battery, button battery, old mobile phone, phone charger, broken earphones, printer ink
cartridge, fluorescent tube, leftover paint can, insect spray can.

Guide message format, as implemented in `GuideMessage`: "Item ini dimasukkan ke tong **[bin]**." /
"This item goes in the **[bin]** bin.", then the bin's sentence, then the item's hint if it has one.

| Bin | Colour | Sentence (BM) | Sentence (EN) |
|---|---|---|---|
| Kertas / Paper | Blue | Kertas dan kotak yang bersih dan kering boleh dikitar semula. | Clean, dry paper and cardboard can be recycled. |
| Plastik & Logam / Plastic & Metal | Orange | Botol plastik, bekas plastik dan tin yang sudah dibilas boleh dikitar semula. | Rinsed plastic bottles, plastic containers and cans can be recycled. |
| Kaca / Glass | Brown | Botol dan balang kaca boleh dikitar semula. Cermin dan pinggan pecah tidak boleh. | Glass bottles and jars can be recycled. Broken mirrors and plates cannot. |
| Sisa Am / General Waste | Neutral dark grey | Sisa makanan dan barang kotor atau bercampur yang tidak boleh dikitar semula dibuang di sini. | Food waste and dirty or mixed items that cannot be recycled go here. |

Results facts (D14; the source is stored in each `LevelData`, not shown in the game):

| Level | Fact (EN) | Source |
|---|---|---|
| 1 | Malaysia recycled 31.5% of its waste in 2021, short of its 40% target for 2025. | Ng et al. (2023) |
| 2 | Malaysia produces an estimated 38,427 tonnes of solid waste a day, about 1.17 kg per person. (BM draft: Malaysia menghasilkan anggaran 38,427 tan sisa pepejal sehari, iaitu kira-kira 1.17 kg bagi setiap orang.) Changed on 2026-10-22 (D36); was "about 39,000 tonnes … every day" (Zainal, 2024) | MIDA (2021) |
| 3 | Food waste is the biggest part of Malaysian household waste, at 30.6%. | Zainal (2024) |

### A8. Asset design → Report 4.4

The sample report shows the asset creation process (design-tool screenshots of the main page,
characters, buttons). With AI art (D19), the process screenshots are: the prompt and the generated
options in the AI tool, then any clean-up in the image editor. Capture these, and Audacity screenshots,
while making the real assets.

| Asset | Type | Tool | Placeholder or final | Process screenshot | Status |
|---|---|---|---|---|---|
| Backgrounds (menu, Challenge, Recycling Guide and other screens) | Sprite | AI image tool | Placeholder (flat colours) | ⬜ | 🟨 |
| Setting backgrounds ×3 (M4: campus, home kitchen, gotong-royong) | Sprite | AI image tool | Placeholder CC0 photos (table below) | ⬜ | 🟨 |
| Bin sprites (×4: Paper, Plastic & Metal, Glass, General Waste) | Sprite | AI image tool | Placeholder (`PH_Bin`, tinted per bin; label below each) | ⬜ | 🟨 |
| Waste item sprites (×36) | Sprite | AI image tool | Placeholder free-licence photos, square-cropped (table below, D33) | ⬜ | 🟨 |
| 3D models for the items (×36) and a bin (General) | FBX, Blender files, renders, textures | Blender (the developer) | Made by the developer, in `Assets/_Project/Recreo3DAsset` (notes in its `BLENDER_ASSET_LOG.md`); **not used by the game yet**. To replace the placeholder item photos and bin sprites later (noted 2026-10-24); the art decision (D19, AI-generated art) will need updating then | — | 🟨 |
| Buttons and icons | Sprite | AI image tool or image editor | Placeholder (`PH_RoundedRect`, `PH_Circle`, `PH_Pause`, `PH_Lock`, and since 2026-10-17 `PH_Trophy`, `PH_Gear`, `PH_Question` for the menu icons; since 2026-10-25 `PH_Podium`, the Leaderboard icon, generated with Python like the others) | ⬜ | 🟨 |
| Feedback icons (correct, error), stars, achievement star | Sprite | AI image tool or image editor | Placeholder (`PH_Star`; `PH_Check` and `PH_Cross` were only used by the popup, removed in D30) | ⬜ | 🟨 |
| Golden item glow (D40) | Sprite | Python (Pillow), generated | Placeholder `PH_Glow` (a soft white round glow, tinted orange-gold in Unity; added 2026-10-24) | — | 🟨 |
| Background music (menu, gameplay, Challenge) | Audio | CC0 music loops (OpenGameArt) | Three MintoDog CC0 loops, chosen by the developer on 2026-10-22 from the Iteration 11 candidates (table below); not yet listened to | — | 🟨 |
| SFX: one slot per event (24 since v1.4, D35), e.g. click, pick up, correct, wrong, guide, missed, streak, combo, golden item, countdown, clock low, time up, level complete, Challenge over, new record, achievement, star, new best, rank up | Audio | Kenney CC0 packs (Audacity if edited) | Kenney sounds in 21 slots (table below); hover, item appears and item warning empty on purpose; to be listened to and possibly swapped | ⬜ | 🟨 |
| Fonts (display, body) | Font | — | Default TMP (LiberationSans) | — | 🟨 |
| String tables (BM, EN), 170 entries each (14 added in v1.4 so far) | Data | Unity | Draft; BM to be reviewed | — | 🟨 |
| Scenes: MainMenu, HowToPlay, Gameplay, Challenge, RecyclingGuide, Achievements, Settings, and since v1.4 Leaderboard | Scene | Unity | — | — | ✅ |
| UI prefabs (13, incl. `UI_GuideCard` and, since v1.4, `UI_AudioSettings`, `UI_NicknamePanel` and `UI_LeaderboardRow`) | Prefab | Unity | — | — | ✅ |
| `RankConfig` (rank titles, D38) | Data | Unity | — | — | ✅ |
| `Systems` (incl. overlay canvas) | Prefab (Resources) | Unity | — | — | ✅ |

Art direction for the real assets: the players are adults, so a clean, flat, modern style with clear icons
rather than a children's style. The four bins must differ by colour **and** label.

AI art plan (D19):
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

Placeholder item pictures (D33), added 2026-10-17. Found with the Wikimedia Commons search, keeping only public
domain, CC0, CC BY and CC BY-SA files; downloaded at 500 px, cropped square around the object (vinegar bottle:
padded with white instead), saved at most 512 px. Licences: 14 CC BY-SA 4.0, 5 CC BY-SA 3.0 (one is the Spanish 3.0 port), 2 CC BY-SA 2.0,
3 CC BY 4.0, 2 CC BY 2.0, 4 CC0, 6 public domain. **CC BY and CC BY-SA require a credit** (author, licence, link)
wherever the game is shared; cropping makes the CC BY-SA ones adaptations under the same licence. If any of these
photos are still in the build given to beta testers, add a credits screen (or a credits file with the build)
first. Some photos show brand packaging (cereal, detergent, shampoo, vinegar); the AI art removes this.

| File (`Art/Placeholder/Items/`) | Source (Wikimedia Commons file page) | Author | Licence | Added |
|---|---|---|---|---|
| `Item_aerosol_can.jpg` | https://commons.wikimedia.org/wiki/File:Spray_on_deodorant.jpg | Malinaccier | Public domain | 2026-10-17 |
| `Item_aluminium_tray.jpg` | https://commons.wikimedia.org/wiki/File:Aluminium_take-out_tray.jpg | SKopp | CC BY-SA 3.0 | 2026-10-17 |
| `Item_banana_peel.jpg` | https://commons.wikimedia.org/wiki/File:Banane-A-05_cropped.jpg | Priwo | Public domain | 2026-10-17 |
| `Item_biscuit_tin.jpg` | https://commons.wikimedia.org/wiki/File:Biscuit_tin_with_pictures_of_old_sports,_ca_1930,_pic1.JPG | Alf van Beem | CC0 | 2026-10-17 |
| `Item_broken_ceramic_plate.jpg` | https://commons.wikimedia.org/wiki/File:Broken_Plate.jpg | ProjectManhattan | CC BY-SA 3.0 | 2026-10-17 |
| `Item_broken_mirror.jpg` | https://commons.wikimedia.org/wiki/File:001_2012_02_03_Spiegel.jpg | Friedrich Haag | CC BY-SA 4.0 | 2026-10-17 |
| `Item_cardboard_box.jpg` | https://commons.wikimedia.org/wiki/File:Open_cardboard_box_husky.png | Husky | Public domain | 2026-10-17 |
| `Item_cereal_box.jpg` | https://commons.wikimedia.org/wiki/File:Three_boxes_of_breakfast_cereal_atop_fridge.jpg | Infrogmation | CC BY-SA 4.0 | 2026-10-17 |
| `Item_chip_packet.jpg` | https://commons.wikimedia.org/wiki/File:Opened_bag_of_Ruffles_All_Dressed_potato_chips_(cropped).jpg | Ser Amantio di Nicolao | CC BY-SA 4.0 | 2026-10-17 |
| `Item_coffee_jar.jpg` | https://commons.wikimedia.org/wiki/File:Instant_Coffee_Grains_Inside_Jar.jpeg | SAM31416 | CC BY-SA 4.0 | 2026-10-17 |
| `Item_detergent_bottle.jpg` | https://commons.wikimedia.org/wiki/File:Liquid_detergent.JPG | Mk2010 | CC BY-SA 3.0 | 2026-10-17 |
| `Item_drink_can.jpg` | https://commons.wikimedia.org/wiki/File:Drinking_can_ring-pull_tab.jpg | Marcos André | CC BY 2.0 | 2026-10-17 |
| `Item_egg_tray.jpg` | https://commons.wikimedia.org/wiki/File:Empty_cardboard_egg_crate.jpg | ChimaBee | CC BY-SA 4.0 | 2026-10-17 |
| `Item_envelope.jpg` | https://commons.wikimedia.org/wiki/File:1942_-_American_Paper_Box_Co_-_Envelope_-_Allentown_PA.jpg | Self Scanned | Public domain | 2026-10-17 |
| `Item_glass_bottle.jpg` | https://commons.wikimedia.org/wiki/File:Clear_empty_glass_bottle.jpg | Santeri Viinamäki | CC BY-SA 4.0 | 2026-10-17 |
| `Item_glass_juice_bottle.jpg` | https://commons.wikimedia.org/wiki/File:Frucade_glass_bottle.JPG | KF (English Wikipedia) | Public domain | 2026-10-17 |
| `Item_greasy_pizza_box.jpg` | https://commons.wikimedia.org/wiki/File:PizzaLeah_-_2021-10-23_-_Sarah_Stierch_07.jpg | Missvain | CC BY 4.0 | 2026-10-17 |
| `Item_jam_jar.jpg` | https://commons.wikimedia.org/wiki/File:Jam_jar,_Kazakhstan.jpg | Nurken | CC BY-SA 4.0 | 2026-10-17 |
| `Item_leftover_rice.jpg` | https://commons.wikimedia.org/wiki/File:A_bowl_of_rice.jpg | Douglas Perkins | CC0 | 2026-10-17 |
| `Item_magazine.jpg` | https://commons.wikimedia.org/wiki/File:Cycling_magazines_-_bike_magazines.jpg | Alextredz | CC BY-SA 4.0 | 2026-10-17 |
| `Item_milk_carton.jpg` | https://commons.wikimedia.org/wiki/File:1969_-_Freemans_Milk_Carton_Ad_-_Dorney_Park_-_Allentown_PA.jpg | unknown | Public domain | 2026-10-17 |
| `Item_newspaper.jpg` | https://commons.wikimedia.org/wiki/File:Vecteezy_stack-of-newspaper_1961329.jpg | Bernerlover | CC BY 4.0 | 2026-10-17 |
| `Item_office_paper.jpg` | https://commons.wikimedia.org/wiki/File:Nominet-2021-egm-members-list-on-paper-575-pages.jpg | Simon Blackler (Krystal Hosting t/a PublicBenefit.uk) | CC BY 4.0 | 2026-10-17 |
| `Item_paper_bag.jpg` | https://commons.wikimedia.org/wiki/File:Brown_Bag_(with_staple).jpg | Jeffrey Beall | CC BY-SA 2.0 | 2026-10-17 |
| `Item_paper_coffee_cup.jpg` | https://commons.wikimedia.org/wiki/File:Hot_Stopper_in_the_lid_of_a_paper_coffee_cup_with_a_cardboard_sleeve.jpeg | Supuhstar | CC BY-SA 4.0 | 2026-10-17 |
| `Item_plastic_food_container.jpg` | https://commons.wikimedia.org/wiki/File:Tupperware-PP.jpg | Serg!o | CC BY-SA 3.0 es | 2026-10-17 (replaced a darker photo the same day) |
| `Item_plastic_water_bottle.jpg` | https://commons.wikimedia.org/wiki/File:Bottle_of_Water.jpg | Jiafei Slay Queen | CC0 | 2026-10-17 |
| `Item_receipt.jpg` | https://commons.wikimedia.org/wiki/File:Tower_records_Dublin_receipt_2016.jpg | Joehawkins | CC BY-SA 4.0 | 2026-10-17 |
| `Item_sardine_tin.jpg` | https://commons.wikimedia.org/wiki/File:Sardines_in_a_can.jpg | jules | CC BY 2.0 | 2026-10-17 |
| `Item_shampoo_bottle.jpg` | https://commons.wikimedia.org/wiki/File:Care_peach_shampoo_(2019)_05.jpg | Donald Trung Quoc Don (Chữ Hán: 徵國單) - Wikimedia Commons.… | CC BY-SA 4.0 | 2026-10-17 |
| `Item_soy_sauce_bottle.jpg` | https://commons.wikimedia.org/wiki/File:Lee_Kum_Kee_soy_sauce.jpg | 2003 LN6 | CC BY-SA 4.0 | 2026-10-17 |
| `Item_styrofoam_box.jpg` | https://commons.wikimedia.org/wiki/File:Hefty_square_styrofoam_food_container_open.JPG | BrokenSphere | CC BY-SA 3.0 | 2026-10-17 |
| `Item_toilet_roll_tube.jpg` | https://commons.wikimedia.org/wiki/File:How_We_Roll_-_52_Stories_-_Pt_1_(3164059182).jpg | GorillaSushi from Aurora, IL, US | CC BY-SA 2.0 | 2026-10-17 |
| `Item_used_tissue.jpg` | https://commons.wikimedia.org/wiki/File:Crumpled_tissue_paper.jpg | Uraniumneptuniumplutonium929394 | CC0 | 2026-10-17 |
| `Item_vinegar_bottle.jpg` | https://commons.wikimedia.org/wiki/File:Chinkiang-vinegar-5.jpg | Groogle | CC BY-SA 4.0 | 2026-10-17 |
| `Item_yoghurt_cup.jpg` | https://commons.wikimedia.org/wiki/File:Yogurt_vainilla_soja.jpg | Urci dream | CC BY-SA 4.0 | 2026-10-17 |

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

### A9. Implementation of the IPO model → Report 4.5

The sample report maps each component of its learning model to a game screenshot with a paragraph.
For Recreo, map each part of the IPO model (Figure 2.3) to the feature that realises it.

| IPO component | Realised in Recreo by | Script(s) / asset(s) | Screenshot | Status |
|---|---|---|---|---|
| Input: Instructional content | The **four Malaysian recycling bins** (Paper, Plastic & Metal, Glass, General Waste) and their sentences; 36 everyday items; one recycling fact per level; How to Play screen | `WasteItemData`, `LevelData`, `CategoryCatalog`, string tables, HowToPlay scene | ⬜ | ✅ |
| Input: Game characteristics | 2D visuals, drag-and-drop, 3 levels (2 → 3 → 4 bins), **items that appear and disappear** (more at once and shorter-lived in harder levels), **timer and time bonus**, **achievements**, score, sound, Malay / English | `DraggableItemView`, `BinView`, `ItemField`, `LevelData` ×3, `LevelTimer`, `AchievementTracker`, `HudView`, `LocalizationService` | ⬜ | ✅ |
| Process: User judgement | Player sees several items appear and the labelled bins, and decides which to sort first and where; pointing at an item shows its name | Gameplay scene, `DraggableItemView` (name bubble) | ⬜ | ✅ |
| Process: User behaviour | Player drags each item into a bin before it disappears | `DraggableItemView`, `BinView`, `SortingController` | ⬜ | ✅ |
| Process: System feedback | Points or "Salah" at the bin, the bin's contamination meter (D39), the guide, a missed item flying into its correct bin, the streak, score update, the 3-2-1 and the clock, achievement toasts, sounds; on the results, the personal best and rank (D38) | `BinView`, `BinContamination`, `HintView` + `GuideMessage`, `ItemFieldPresenter`, `StreakView`, `CountdownView`, `TimerController`, `AchievementToastView`, `GameAudio`, `ScoreModel`, `PersonalBests` | ⬜ | ✅ |
| Outcome: Skill-based | Sorting accuracy shown as a 0–3 star rating | `LevelModel.FirstTryAccuracy`, `StarRating`, `ResultsView` | ⬜ | ✅ |
| Outcome: Cognitive | Bins introduced progressively across levels; the guide explains each mistake; look-alike items in Level 3; facts on the results screen | `LevelData` ×3, `GuideMessage` | ⬜ | ✅ |
| Outcome: Affective | Motivation, the **only outcome evaluated** (D17), measured by the beta questionnaire | Part B | — | ⬜ |
| Input: Game characteristics, new (D18) | Contamination rate (M1), Recycling Guide (M2), Challenge mode (M3), real-life settings (M4), harder levels; in v1.4 the bin meters (D39), the Challenge combo and golden items (D40), personal bests and ranks (D38), the nickname and device-only leaderboard (D41) | `Contamination`, `BinContamination`, `RecyclingGuideTracker`, `ChallengeModel`, `SceneryView`, `LevelData` ×3, `PersonalBests`, `LeaderboardModel` | ⬜ | ✅ |

The skill-based and cognitive outcomes are built into the game but not formally measured (D17). The report
should present them as design features, not as results.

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

Platform checks (D16; candidate test cases for REPORT_CHANGES U49). Run TC01–TC07 on each platform.

| Check | Windows | Web, computer browser | Web, phone browser | Android APK |
|---|---|---|---|---|
| Starts with no errors | ✅ v1.2, 2026-10-11 (headless start-up test) | ⬜ | ⬜ | ⬜ |
| TC01–TC05 (play, sorting, score, levels) | ⬜ | ⬜ | ⬜ | ⬜ |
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
| 10 | — (layout) | Results card: Next Level, Retry Level and Menu sat off-centre to the right and Menu stuck out of the card. The three buttons (1020 px) were wider than their 900 px row, and a layout group only centres children that fit (found by the developer while beta testing, 2026-10-18) | Row widened to 1040 px (the card is 1100 px) | Pass (screenshots 2026-10-22: Level 1 and Level 2 results in English, Level 2 in Malay; all three buttons centred inside the card) |

Automated unit tests (Edit Mode), run through the Unity Test Runner (assembly `Recreo.Tests.EditMode`):
**226 / 226 passed**, 0 failed, 0 skipped, on 2026-10-25 (after Iteration 12 step 5; 197 / 197 after step 4; 185 / 185 after step 3; 179 / 179
after step 2; 159 / 159 after step 1; 155 / 155 after Iteration 11 and on 2026-10-18 after Iteration 10; 152 / 152 on
2026-10-17; 130 / 130 on 2026-10-11 for v1.2).
To re-run: Window → General → Test Runner → EditMode → Run All.

| Test class | What it verifies | Tests | Passing | Date |
|---|---|---|---|---|
| `LevelModelTests` | Score reset, every item handed out once, +10 / +5 / +2, a wrong drop and retry, guide timing with 2, 3 and 4 bins, mistakes counted per item, `GuideShown`, `AllFirstTry`, completion by sorts and misses, first-try accuracy with misses, no sorting or missing after completion | 15 | 15 / 15 | 2026-10-17 |
| `ItemFieldTests` | First item at once; items one gap apart up to the maximum; an item expires when its time runs out; a held item doesn't; a removed item frees its place after the gap; empty once every item has come and gone; new settings apply to new items; stop freezes the field | 8 | 8 / 8 | 2026-10-17 |
| `SpawnPositionsTests` | Inside the area; outside blocked areas; far enough from other items when there is room; still inside the area when crowded | 4 | 4 / 4 | 2026-10-17 |
| `StreakCounterTests` | Grows on first tries; restarts on a later try or a reset | 2 | 2 / 2 | 2026-10-17 |
| `ScoringTests` | Points table, time bonus default, star thresholds (incl. exact 90 / 70 / 50 %), `ScoreModel` | 16 | 16 / 16 | 2026-10-17 |
| `LevelTimerTests` | Countdown, never below 0, pause / resume, stop, time-up raised once, bonus, no bonus after time-up, m:ss format, extra time (and none after time-up) | 18 | 18 / 18 | 2026-10-17 |
| `LevelResultTests` | Total = items + bonus; no bonus after time-out; stars ignore time; missed items counted and costing stars | 4 | 4 / 4 | 2026-10-17 |
| `AchievementTrackerTests` | Every rule for all 10 achievements, including the cases that must not unlock; unlock once; reset; a missed item breaks the streak; a retried level counts once (with 3 stars on a retry, or not finished at all) | 26 | 26 / 26 | 2026-10-18 |
| `LocalizerTests` | Current language, switch + event, unknown language, fallback to English, empty text falls back, missing key returns the key (reported once), `TryGet`, `Format` | 9 | 9 / 9 | 2026-10-17 |
| `GuideMessageTests` | Bin name and sentence in the message; hint added only when it exists | 3 | 3 / 3 | 2026-10-17 |
| `EventBusTests` | Publish reaches subscribers; unsubscribe stops delivery | 2 | 2 / 2 | 2026-10-17 |
| `EaseTests` | Every easing curve starts at 0 and ends at 1; out-curves start fast and `InCubic` slow; `OutBack` overshoots a little (between 5 and 15 %) | 4 | 4 / 4 | 2026-10-22 |
| `ContentTests` | Both string tables: same keys, no duplicates, no empty text; every code key, item, category, achievement and fact has text; the 10 tricky items; levels 2 / 3 / 4 bins, 6 / 12 / 18 items, 45 / 60 / 80 s, setting name and picture; every item in exactly one level; the item catalog in level order; Challenge config and its facts; every `LocalizedText` key in scenes and prefabs exists; each level's items at once and lifetime (longer than the 2 s warning); every item has a picture; the rank titles (`RankConfig` starts at 0, goes up, every title has text, 9 stars at most) | 20 | 20 / 20 | 2026-10-22 |
| `RankTitleTests` | The rank title at every boundary (0, 2/3, 5/6, 8/9); the rank position goes up with each title; 9 stars at most | 9 | 9 / 9 | 2026-10-22 |
| `PersonalBestsTests` | A first finish with points is a new best (without points it isn't, but is saved); a worse result never lowers a best; total and stars kept separately; an equal total isn't new; nothing saved when nothing changes; the star total; reset; the saved text written and read back, damaged parts skipped | 10 | 10 / 10 | 2026-10-22 |
| `ContaminationTests` | Percentage and rounding (0, 20, 33, 67, 13, 100 %), no drops = 0 %, wrong and total drops counted in a level, carried into `LevelResult` | 10 | 10 / 10 | 2026-10-17 |
| `BinContaminationTests` | An empty bin is at 0 with no drops; each bin counts only its own drops (33 % and 100 % cases); a wrong drop counts against the bin it went into; a missed item is not a drop; Challenge records per bin; a new level starts clean | 6 | 6 / 6 | 2026-10-24 |
| `ChallengeModelTests` | Start state (incl. 2 items, 9 s); first try +10 and +2 s; wrong drop costs a life and shows the guide; 0 points after a mistake; a missed item costs a life; 3 mistakes or misses end the run; harder every 5 sorts up to the limits; drop counts; no repeats within a round | 9 | 9 / 9 | 2026-10-17 |
| `ChallengeComboGoldenTests` | The combo from the 6th first-try sort (points 10 ×5, 15, 15; total 80); active after 5 with the time bonus unchanged; ended by a wrong drop, a miss or a later-try sort; no golden item before 5 sorts; the chance decides; never two at once; a golden item stays after a wrong drop and leaves when missed; golden +20 and +3 s; +30 in a combo; its mistakes cost one life and earn nothing later | 12 | 12 / 12 | 2026-10-24 |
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
| Procedure | An **in-person session run by the developer** (decided 19 Oct 2026): briefing and informed consent → play (How to Play, the three Journey levels and at least one Challenge run) → the questionnaire, on the same Google Form |
| What is measured | **Motivation only** (D17, supervisor) |
| Instrument | **RIMMS** (Loorbach et al., 2015; short form of Keller's IMMS): 12 items, 3 per ARCS dimension (Attention, Relevance, Confidence, Satisfaction), reworded for Recreo (final wording in B2, Chapter 3 Table 3.10) |
| Questionnaire | One Google Form, in **BM and English**: consent, age group, student or not, platform used, then the 12 RIMMS items on a **5-point scale** (1 = Not true … 5 = Very true) |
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

-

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

Record these as they are discovered. Do not wait until the end.

- Hazardous and e-waste items (batteries, electronics, lamps, paint, pesticide) are not covered, because
  none of the four bins is correct for them (D15).
- Malay and English only.
- No native Apple (iOS, iPadOS, macOS) app: Apple users play the web version in a browser (D16). The
  Android app is installed from an APK file, not from the Play Store.
- Landscape only; text is small on small phone screens.
- The evaluation measures motivation only (D17), so it shows nothing about learning gains or a change in
  real recycling behaviour.
- No level select; every session starts at Level 1.
- Items disappear on a timer (D27), which may be hard for players who drag slowly or have limited hand
  movement; there is no slower setting.
- A fixed set of 36 items; the order is shuffled, but the items are the same on every play.
- Progress (achievements, Recycling Guide cards, Challenge best score) is saved per device and browser; there
  are no accounts, so it doesn't follow the player to another device.

### C3. Future work → Report 6.3

Ideas deferred during development, with the reason they were deferred.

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
| 1 | **Mistakes review** on the results screen: the items put in a wrong bin or missed, each with its photo and its correct bin | C, R | L–M |
| 2 | **Level intro card** before the countdown, e.g. "Tahap 2 · Dapur rumah · New bin: Kaca" with that bin's rule | C | L |
| 3 | **Contamination meter** on each bin that fills red with wrong drops, so M1 is visible during play. ✅ Built in v1.4 (D39, 2026-10-24) | R | M |
| 4 | **Animated results:** the total counts up and the stars pop in one by one, each with a sound. ✅ Built in v1.4 (D37, 2026-10-25) | S | L |
| 5 | **Livelier drag:** the item tilts while carried; the bin lid opens on hover (the real lid needs the AI bin art) | A | L |
| 6 | **Background music** from CC0 loops for the three empty music slots (also asked for by `GAME_UPDATE_2026-10-19.md`; candidates listed in A3, Iteration 11, 2026-10-22) | A | L |
| 7 | **Golden item** in Challenge: rare, glowing, double points and +3 s. ✅ Built in v1.4 (D40, 2026-10-24) | A | M |
| 8 | **Combo bonus** in Challenge only: from 5 in a row, +15 per sort until a mistake (level scoring unchanged). ✅ Built in v1.4 (D40, 2026-10-24) | S, A | L |
| 9 | **Restart** in the pause menu, to retry mid-level. ✅ Built in v1.4 at the developer's request (D42, 2026-10-22) | C | L |
| 10 | **Relaxed mode** in Settings: items last 50 % longer (same as the accessibility idea above) | C | L–M |

---

## Appendix: Screenshot and figure checklist

| For report section | Figure | File | Captured |
|---|---|---|---|
| 4.2.2 | Unity Editor interface | | ⬜ |
| 4.2.2 | Visual Studio interface | | ⬜ |
| 4.2.2 | AI image tool interface (and the image editor, if used) | | ⬜ |
| 4.2.2 | Audacity interface | | ⬜ |
| 4.3 | Script excerpts (⭐ scripts in A4) | | ⬜ |
| 4.3.1 | GDLC overall process figure | | ⬜ |
| 4.3.2 | Final flowchart | | ⬜ |
| 4.3.3 | One labelled screenshot per screen (9: menu, how to play, gameplay, correct, incorrect + hint, results, pause, achievements, settings, Recycling Guide, Challenge mode) plus the toast | | ⬜ |
| 4.4 | Asset design process (AI prompts and outputs, clean-up, Audacity) | | ⬜ |
| 4.6 | The game running on each platform (Windows, Web in a browser, Android phone) | | ⬜ |
| 4.5 | IPO component screenshots (A9) | | ⬜ |
