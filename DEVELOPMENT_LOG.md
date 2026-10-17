# Recreo Development Log

Running record of what was built, how each script works, how it was tested, and what changed from
the Chapter 3 design. Each section is tagged with the report section it feeds (**→ Report x.y**).
The report structure follows the guidance sample (*Sample Report I.pdf*): Chapter 4 *Design and
Development*, Chapter 5 *Result and Analysis*, Chapter 6 *Conclusion and Recommendation*.

- **Status legend:** ⬜ Planned · 🟨 In progress · ✅ Done · 🔁 Changed from design · ➕ Added (not in Chapter 3) · ❌ Dropped
- **Update rule:** every working session adds an iteration entry (A3) and updates every table it touched.
- **Evidence rule:** test results, screenshots and beta data are recorded only when actually observed.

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
| Test devices (D16) | Android phone (model, Android version: ⬜ to record); a phone or tablet browser for the web build |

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
| 11–18 Oct 2026 | Report overhaul, Chapters 1–3 (`REPORT_CHANGES.md`). No game changes needed |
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

Iteration 3 was planning only, so it has no version.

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
| Model (plain C#) | Score, level rules, timer, results, star rating, contamination rate, guide message, Challenge rules, shuffle bag, achievement and Recycling Guide unlock rules, language lookup |
| View (MonoBehaviours) | Bins, draggable item, setting background, HUD (incl. timer), feedback / hint / results / pause, Recycling Guide cards and detail, achievement rows and toast, settings |
| Controller | Sorting, level flow, Challenge run, timer, pause, score, menus, Recycling Guide, settings, achievements, toast queue |
| Installer | One per scene, plus `SystemsInstaller` on the persistent prefab |
| Services (Core) | Audio, scene loading, localization; the achievement, Recycling Guide and Challenge best-score stores are registered by `SystemsInstaller` |

Scenes: `MainMenu` · `HowToPlay` · `Gameplay` · `Challenge` · `RecyclingGuide` · `Achievements` · `Settings`.
Correct, Incorrect, Pause and Level Complete are panels inside `Gameplay` (and reused in `Challenge`). The persistent `Systems` prefab carries an overlay canvas with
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
| `SceneLoader` / `ISceneLoader` | Core | — | Loads scenes by name | `Services` | ✅ |
| `AudioService` / `IAudioService` | Core | — | Looping music and one-shot sound effects; empty clips are skipped | `Services` | ✅ |
| `References` ➕ | Core | — | Installer safety check: logs every unassigned Inspector reference by name | — | ✅ |
| `StringTable` ➕ | Core | Localization | One language's text as key → value pairs (ScriptableObject) | — | ✅ 2026-10-11 |
| `Localizer` ➕ ⭐ | Core | Localization | Lookup with fallback: current language → English → the key itself; reports missing keys once | — | ✅ 2026-10-11 |
| `LocalizationService` / `ILocalizationService` ➕ | Core | Localization | Loads the tables, remembers the chosen language on the device, raises `LanguageChanged` | `Localizer`, `StringTable` | ✅ 2026-10-11 |
| `SceneNames` | Data | — | Single source of scene names (now 7) | — | ✅ |
| `TextKeys` ➕ | Data | — | Every text key used from code, plus the naming rules for item, category and achievement keys | — | ✅ 2026-10-11 |
| `WasteCategory` 🔁 | Data | Gameplay | Enum: Paper, PlasticMetal, Glass, General (was Organic, Inorganic, Scheduled) | — | ✅ 2026-10-11 |
| `WasteItemData` 🔁 | Data | Gameplay | One item: id (for its text keys), optional icon, category, `isTricky` | `WasteCategory` | ✅ 2026-10-11 |
| `LevelData` 🔁 | Data | Gameplay | Level number, bins in play, items, time limit, real-life setting (name key and background picture), fact key and source | `WasteItemData` | ✅ 2026-10-11 |
| `ScoringConfig` 🔁 | Data | Gameplay | Points by attempt (10 / 5 / 2), time bonus per second (1), star thresholds (90 / 70 / 50 %) | — | ✅ 2026-10-11 |
| `CategoryCatalog` 🔁 | Data | Gameplay | Bin colour per category (names and sentences moved to the string tables) | `WasteCategory` | ✅ 2026-10-11 |
| `AchievementCatalog` ➕ | Data | Achievements | Display order of the 10 achievement ids | — | ✅ 2026-10-11 |
| `WasteItemCatalog` ➕ | Data | Recycling Guide, Challenge | All 36 items in level order: the Guide's card order and Challenge mode's item pool | `WasteItemData` | ✅ 2026-10-11 |
| `ChallengeConfig` ➕ | Data | Challenge | Start time (60 s), +2 s and +10 points per first-try sort, 3 lives, end-of-run facts | — | ✅ 2026-10-11 |
| `AudioConfig` | Data | Audio | Slots for 2 music tracks and 4 sound cues (currently empty) | — | ✅ |
| `ScoreModel` | Model | Gameplay | Holds the level's items score; raises `Changed` | — | ✅ |
| `SortResult` ➕ | Model | Gameplay | Outcome of one drop: correct?, attempt number, points, show guide? | `WasteItemData` | ✅ |
| `LevelModel` ⭐ | Model | Gameplay | Shuffled item queue, retry of the same item, points by attempt, guide rule (D7a), first-try accuracy, `GuideShown`, `AllFirstTry`, wrong drops and the contamination rate (M1) | `LevelData`, `ScoringConfig`, `ScoreModel` | ✅ 2026-10-11 |
| `LevelTimer` ➕ ⭐ | Model | Gameplay | Countdown: tick, pause, stop, time-up (raised once), time bonus, m:ss display, extra time for Challenge mode (`AddSeconds`) | — | ✅ 2026-10-11 |
| `LevelResult` ➕ | Model | Gameplay | A finished level: items score, time bonus, total, stars, perfect?, guide shown?, time left, wrong drops and all drops (contamination) |
| `Contamination` ➕ ⭐ | Model | Gameplay | Wrong drops ÷ all drops, and as a rounded percentage (M1) | — | ✅ 2026-10-11 |
| `ShuffleBag<T>` ➕ | Model | Gameplay | Hands out every item once per round in random order, never the same item twice in a row | — | ✅ 2026-10-11 | `LevelModel`, `LevelTimer`, `ScoringConfig` | ✅ 2026-10-11 |
| `StarRating` ⭐ | Model | Gameplay | First-try accuracy → 0–3 stars | `ScoringConfig` | ✅ |
| `GuideMessage` 🔁 ⭐ | Model | Gameplay | Builds the guide text in the current language: correct bin + bin's sentence + item hint | `ILocalizationService`, `TextKeys` | ✅ 2026-10-11 |
| `PlayStarted`, `ItemSorted`, `LevelCompleted` 🔁 | Event | Gameplay | EventBus messages; carry the attempt, tricky flag, item id and the `LevelResult`, so Audio, Achievements and the Recycling Guide can react without gameplay knowing about them | — | ✅ 2026-10-11 |
| `AchievementIds` ➕ | Model | Achievements | The 10 ids | — | ✅ 2026-10-11 |
| `IAchievementStore` / `PlayerPrefsAchievementStore` ➕ | Model | Achievements | Unlocked ids saved on the device (through `PlayerPrefsIdSet`); `ResetAll` for Settings | — | ✅ 2026-10-11 |
| `AchievementTracker` ➕ ⭐ | Model | Achievements | All 10 unlock rules; listens to `PlayStarted`, `ItemSorted`, `LevelCompleted`, `GuideCardUnlocked`, `ChallengeFinished` | `IAchievementStore`, `EventBus` | ✅ 2026-10-11 |
| `DraggableItemView` ⭐ | View | Gameplay | The item card: drag (mouse or touch), glide back home, shrink into the bin | `UiTween` | ✅ |
| `BinView` ⭐ | View | Gameplay | Labelled bin: reports drops, grows on hover, pulses when highlighted by the guide | `UiTween` | ✅ |
| `HudView` 🔁 | View | Gameplay | Score, level and setting name, countdown (warning colour), time-up message, pause button; receives ready-made text | — | ✅ 2026-10-11 |
| `FeedbackView` | View | Gameplay | Correct / Incorrect popup; closes itself after 1.5 s and raises `Hidden` | `UiTween` | ✅ |
| `HintView` ➕ | View | Gameplay | Guide banner that stays up while the player retries | — | ✅ |
| `ResultsView` 🔁 | View | Gameplay | Items score, time bonus, total, contamination rate, stars (can be hidden), fact, Next Level / Menu; "Finish" after Level 3; reused for the end of a Challenge run |
| `SceneryView` ➕ | View | Gameplay | The level's setting picture: fills the screen without stretching, under a light tint (M4) | — | ✅ 2026-10-11 |
| `Bins` ➕ | View helper | Gameplay | Gives every bin its name (current language) and colour; used by levels and Challenge mode | `CategoryCatalog` | ✅ 2026-10-11 | — | ✅ 2026-10-11 |
| `PauseView` | View | Gameplay | Resume / Menu | — | ✅ |
| `UiTween` | Common | — | Small coroutine animations: pop-in, glide, shake, pulse; real-time glide for overlays | — | ✅ 2026-10-11 |
| `UiClickSound` ➕ | Common | — | Publishes `UiClicked` so the Audio feature can play the click cue | `EventBus` | ✅ |
| `LocalizedText` ➕ | Common | Localization | Fixed label text in the current language, refreshed live on language change | `ILocalizationService` | ✅ 2026-10-11 |
| `RotateDeviceOverlay` ➕ | Common | — | Shows "please turn your device to landscape" on portrait screens | — | ✅ 2026-10-11 |
| `IResettableProgress` / `PlayerPrefsIdSet` ➕ | Common | — | What Reset progress clears; a set of ids saved in one PlayerPrefs value, shared by the achievement and Recycling Guide stores | — | ✅ 2026-10-11 |
| `ScoreController` | Controller | Gameplay | Keeps the HUD score in step with `ScoreModel` | `ScoreModel`, `HudView`, `ILocalizationService` | ✅ |
| `SortingController` ⭐ | Controller | Gameplay | Drop → rule check → feedback → retry or next item; raises `AllItemsSorted` and `LevelFinished` | Gameplay models and views | ✅ 2026-10-11 |
| `TimerController` ➕ | Controller | Gameplay | Ticks the level timer, updates the HUD only when the shown second changes, shows the time-up message (not in Challenge mode, where time-up ends the run) | `LevelTimer`, `HudView` | ✅ 2026-10-11 |
| `LevelFlowController` 🔁 | Controller | Gameplay | Sets up each level (bins, setting name and picture, HUD, timer), stops the timer at the last item, builds the results (incl. contamination), publishes `PlayStarted` / `LevelCompleted` | `LevelModel`, `TimerController`, `SortingController`, `ResultsView`, `ISceneLoader` | ✅ 2026-10-11 |
| `PauseController` | Controller | Gameplay | Pause freezes game time and the timer; Resume / Menu | `HudView`, `PauseView`, `ISceneLoader` | ✅ 2026-10-11 |
| `GameplayInstaller` | Installer | Gameplay | Wires the Gameplay scene and forwards `Update` to the timer | All of the above | ✅ 2026-10-11 |
| `MainMenuView` / `MainMenuController` / `MainMenuInstaller` | V / C / I | MainMenu | Play, Challenge, How to Play, Recycling Guide, Achievements, Settings, Quit (hidden in the web build), version label | `ISceneLoader`, `ILocalizationService` | ✅ 2026-10-11 |
| `CategoryCardView` | View | HowToPlay | One example bin with its name and teaching sentence | — | ✅ |
| `HowToPlayView` / `HowToPlayController` / `HowToPlayInstaller` | V / C / I | HowToPlay | Fills the 4 category cards in the current language; Back | `ISceneLoader`, `ILocalizationService` | ✅ 2026-10-11 |
| `AchievementsView` / `AchievementRowView` / `AchievementsController` / `AchievementsInstaller` ➕ | V / C / I | Achievements | Count and one row per achievement, locked or unlocked; Back | `IAchievementStore`, `AchievementCatalog` | ✅ 2026-10-11 |
| `AchievementToastView` / `AchievementToastController` ➕ | V / C | Achievements | Queued "Achievement unlocked!" pop-ups that work on every screen and while paused | `ILocalizationService` | ✅ 2026-10-11 |
| `SettingsView` / `SettingsController` / `SettingsInstaller` ➕ | V / C / I | Settings | Language buttons, Reset progress with confirmation (clears every `IResettableProgress`), Back | `ILocalizationService`, the three stores | ✅ 2026-10-11 |
| `SystemsInstaller` ➕ | Installer | Systems | Persistent prefab: registers the achievement, Recycling Guide and Challenge best-score stores, attaches the achievement and Recycling Guide trackers, runs the toast queue | `WasteItemCatalog` | ✅ 2026-10-11 |
| `ChallengeModel` / `ChallengeSortResult` ➕ ⭐ | Model | Challenge | One run's rules: shuffled items, +10 and +2 s per first-try sort, a life lost per wrong drop, the guide at once, 0 points after a mistake (M3) | `ShuffleBag`, `ChallengeConfig`, `ScoreModel` | ✅ 2026-10-11 |
| `IChallengeBestStore` / `PlayerPrefsChallengeBestStore` ➕ | Model | Challenge | Best score on the device; `Submit` says whether a score is a new best | — | ✅ 2026-10-11 |
| `ChallengeFinished` ➕ | Event | Challenge | Score and new-best flag, for achievements | — | ✅ 2026-10-11 |
| `ChallengeController` / `ChallengeInstaller` ➕ | C / I | Challenge | The run loop on the gameplay views; ends on 0 lives or 0:00; end-of-run screen; Play Again | Challenge model, gameplay views, `TimerController` | ✅ 2026-10-11 |
| `IRecyclingGuideStore` / `PlayerPrefsRecyclingGuideStore` ➕ | Model | Recycling Guide | Unlocked cards saved on the device (M2) | `PlayerPrefsIdSet` | ✅ 2026-10-11 |
| `RecyclingGuideTracker` / `GuideCardUnlocked` ➕ ⭐ | Model / Event | Recycling Guide | Unlocks an item's card on its first first-try sort, in a level or a Challenge run; publishes the new count | `EventBus` | ✅ 2026-10-11 |
| `GuideCardView` / `RecyclingGuideView` / `RecyclingGuideController` / `RecyclingGuideInstaller` ➕ | V / C / I | Recycling Guide | Grid of 36 cards (locked or unlocked) and the detail panel; Back | `WasteItemCatalog`, `CategoryCatalog`, `IRecyclingGuideStore` | ✅ 2026-10-11 |
| `GameAudio` | Feature | Audio | Plays the cue for each sort, level completion and click, and the music for each scene | `EventBus`, `AudioService`, `AudioConfig` | ✅ |
| Test classes ➕ | Tests | — | 130 Edit Mode test cases (see A10) | — | ✅ 130/130 pass |

#### Script details

Each entry becomes one script figure and its explanatory paragraph.

##### `LevelModel` (Model, Gameplay) ⭐
- **Purpose:** All the rules of one level, in plain C# with no Unity scene objects, so it can be unit tested.
- **Key members:** `Sort(WasteCategory chosen)` → `SortResult`; `CurrentItem`; `IsComplete`; `FirstTryAccuracy`.
- **Collaborates with:** `ScoreModel` (adds points), `ScoringConfig` (points per attempt).
- **Excerpt for report:** `Sort` (correct → points for this attempt and the next item; wrong → same item stays) and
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
- **Purpose:** Drag-and-drop (storyboard A1). Only moves the card; never decides if a drop is right.
- **Key members:** `OnBeginDrag` / `OnDrag` / `OnEndDrag`, `ReturnHome()`, `AcceptInto(bin)`, `Show(name, icon)`.
- **Excerpt for report:** `OnBeginDrag` (turns off its own raycast blocking so the bin underneath receives the drop)
  and `OnDrag` (moves with the pointer, corrected for screen scaling).

##### `BinView` (View, Gameplay) ⭐
- **Purpose:** The drop target. Reports `ItemDropped(this)`; grows on hover; pulses when the guide highlights it.
- **Excerpt for report:** `OnDrop`, to show that the view only reports and leaves the judging to the controller.

##### `SortingController` (Controller, Gameplay) ⭐
- **Purpose:** The IPO "Process" loop in code: user judgement → behaviour (drop) → system feedback.
- **Key members:** `Begin(LevelModel)`, `OnItemDropped(BinView)`, `OnFeedbackHidden()`, event `LevelFinished`.
- **Collaborates with:** `LevelModel`, `FeedbackView`, `HintView`, `BinView`, `DraggableItemView`; publishes `ItemSorted`.
- **Excerpt for report:** `OnItemDropped`, the clearest single view of the game's core loop.

##### `Contamination` (Model, Gameplay) ⭐
- **Purpose:** The contamination rate (M1) as one pure function, shared by the levels and Challenge mode.
- **Key members:** `Rate(wrongDrops, totalDrops)`, `Percent(wrongDrops, totalDrops)`.
- **Excerpt for report:** both functions (two lines each), with the link to real-life contamination in the
  report's problem statement.

##### `ChallengeModel` (Model, Challenge) ⭐
- **Purpose:** The rules of one Challenge run (M3), in plain C# so they are unit tested.
- **Key members:** `Sort(WasteCategory)` → `ChallengeSortResult` (the `SortResult`, seconds added, lives left);
  `LivesLeft`, `IsOutOfLives`, `FirstTryCount`, `WrongDropCount`, `DropCount`.
- **Excerpt for report:** `Sort` (first try: +10 and +2 s, next item; after a mistake: 0 points; wrong: a life
  lost and the guide at once).

##### `RecyclingGuideTracker` (Model, Recycling Guide) ⭐
- **Purpose:** Unlocks Recycling Guide cards (M2) by listening to `ItemSorted`, so neither the levels nor
  Challenge mode know the Guide exists.
- **Key members:** `OnItemSorted`, `UnlockedCount`, `TotalCount`; publishes `GuideCardUnlocked`.
- **Excerpt for report:** `OnItemSorted` (first-try correct only; known items only; announce each card once).

##### `GameplayInstaller` (Installer, Gameplay)
- **Purpose:** Composition root: the only place that knows how the Gameplay scene fits together.
- **Excerpt for report:** `Start()`, to illustrate the loosely coupled architecture (models, controllers and views
  created and connected in one place).

### A5. Game flow → Report 4.3.2

The final flowchart is Figure 3.3 updated with the changes in A6 (How to Play branch, Menu return,
Pause). Redraw it once production is complete.

Flow as implemented and verified in Play Mode (2026-10-11):

- **Main menu (Malay by default, v1.2):** Main (Play) → Gameplay; Cabaran (Challenge) → Challenge;
  Cara Bermain (How to Play) → Back; Panduan Kitar Semula (Recycling Guide) → Back; Pencapaian
  (Achievements) → Back; Tetapan (Settings) → language, Reset progress (with confirmation) → Back;
  Keluar (Quit, bottom-right) closes the Windows build (not shown in the web build).
- **Level start:** the setting (campus, kitchen, gotong-royong) with its picture, the bins for that level
  (2 / 3 / 4) and the timer (45 / 60 / 80 s) appear.
- **Gameplay loop:** show item → player drags it to a bin → correct?
  - **Yes:** points for this attempt (+10 / +5 / +2), "Betul!" popup, next item.
  - **No:** "Salah" popup ("Cuba lagi", or the guide on the mistake that leaves only the correct
    bin), no points, same item again.
  - **Timer:** runs throughout, stops on pause. At 0:00 it shows "Masa tamat, teruskan!" and the level
    carries on with no time bonus.
- **End of level:** the timer stops at the last item → results (items score + time bonus = total,
  contamination rate, stars, recycling fact) → Next Level, or Menu. After Level 3: Finish → main menu.
- **Challenge:** item → drag → correct first try: +10 and +2 s, next item; wrong: a life lost, the guide shows,
  sort the same item (0 points). The run ends at 0 lives or 0:00 → end screen → Play Again, or Menu.
- **Recycling Guide:** cards unlock during levels and Challenge runs, on first-try correct sorts. On the
  screen: pick a card → its bin, reason and hint (or how to unlock it) → Back.
- **Achievements:** a toast appears on any screen when one unlocks.
- **Pause:** Resume, or Menu.

| Item | Status |
|---|---|
| Final flowchart redrawn with A6 changes | ⬜ |

### A6. Design changes from Chapter 3 → Report 4.3.2 / 4.3.3

Record every place where the build differs from, or fills a gap in, the Chapter 3 design, with the reason.

**Baseline:** "Chapter 3 says" means the June 2026 proposal (`FYP_Report_version9_corrected.pdf`). The
overhauled report (due about 18 October 2026) will include rows 1–21, so after it is submitted, Chapter 4
only needs to explain changes made **after** the overhaul. Mark those rows from then on with their date.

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
| 16 | No facts | One short Malaysian recycling **fact per level** on the results screen; its source is stored with it (Level 1: Ng et al., 2023; Levels 2–3: Zainal, 2024) | Connects play to the report's context (D14) | 2026-10-11 |
| 17 | Scheduled waste category with 9 hazardous items | **Hazardous items removed**: none of the four bins is correct for them | Avoids teaching a wrong bin; listed as future work (D15) | 2026-10-11 |
| 18 | Windows desktop application (§1.4, §3.2.5) | ⬜ **Windows, Web and Android** from one Unity project. No native Apple build; iPhone, iPad and Mac users play the Web version in a browser. Windows done; Web and Android need their build modules | Reaches more players, and lets beta testers play from a link. Apple builds need a Mac, Xcode and a paid developer account (D16) | 2026-10-11 |
| 19 | Motivation of children; Smileyometer and Fun Toolkit; parental consent (§3.2.4) | **Motivation only**, measured with RIMMS (Loorbach et al., 2015; 12 items on Keller's ARCS dimensions, 5-point scale), and informed consent. The supervisor reviews it with the overhauled report | Supervisor: one evaluation objective keeps the questionnaire phase manageable (D17) | 2026-10-11 |
| 20 | Score, levels, stars and feedback are the only motivation features | ✅ Mechanics for adult players M1–M4 below, plus harder levels, built in v1.2; M5 deferred | Adults need more challenge and goals to stay motivated (D18) | 2026-10-11 |
| 21 | Canva graphics in a child-friendly style (Table 3.3, Table 3.5) | **AI-generated art** in a clean, flat style. Until then, generated placeholder shapes, and free-licensed photos (source and licence recorded in A8) as placeholder backgrounds | Faster to produce a consistent set of 36+ items; the AI tool is disclosed in the report (D19) | 2026-10-11 |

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
| M3 | **Challenge mode** ("Mod Cabaran") | From the menu: endless sorting with all four bins and items from the whole pool; the run ends after 3 wrong drops; best score saved on the device. New achievement "Juara Cabaran / Challenge Champion" for a set score | A, S | Medium: a separate rule set reusing the sorting views | ✅ v1.2; rules in D22 |
| M4 | **Real-life settings** | Each level takes place somewhere familiar, e.g. Level 1 home kitchen, Level 2 office or campus, Level 3 food court or pasar malam. A background per level, and items that fit the place | A, R | Low code; mostly art and choosing items | ✅ v1.2 with placeholder photos; settings in D20 |
| M5 | **Prepare before binning** | Some items need a step first (rinse a jar, empty a bottle, remove food) before they count as recyclable | R | High: new interactions and rules | Deferred ("ignore first"); future work (C3) |
| — | **Harder levels for adults** | Level 1 becomes a short tutorial; more look-alike items in Levels 2–3; tighter time limits. Exact values set from alpha playtesting | A, C | Low: data only | ✅ v1.2: 6 / 12 / 18 items, 45 / 60 / 80 s |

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
| — | Feedback popups close automatically after about 1.5 s (Scenes 4–5 have no OK button) | 2026-10-07 |
| — | Landscape, 1920×1080 reference resolution | 2026-10-07 |
| — | No level select; every session starts at Level 1. Saved on the device: achievements, the language, and (with M2, M3) the Recycling Guide cards and the Challenge best score | 2026-10-11 |
| — | Reset progress also clears the Recycling Guide cards and the Challenge best score (with M2, M3) | 2026-10-11 |
| — | Settings and Achievements are separate screens reachable from the main menu | 2026-10-11 |
| — | Canvas scaling "Expand": the whole 1920×1080 layout always fits the screen; portrait screens show a "rotate your device" prompt | 2026-10-11 |
| — | The web build has no Quit button (a game cannot close a browser tab) | 2026-10-11 |
| — | Reset progress asks for confirmation first | 2026-10-11 |
| — | The timer stops the moment the last item is sorted, so the last popup doesn't eat into the bonus | 2026-10-11 |
| — | Button labels shrink to fit one line (28–52 pt), for longer Malay labels | 2026-10-11 |
| D20 | Settings in this order: university campus (Paper, Plastic & Metal), home kitchen (+ Glass), gotong-royong community clean-up (+ General Waste). Planned as kitchen, office or campus, food court; reordered so each setting's items fit its bins (glass jars in the kitchen; food and dirty items at the clean-up). Items regrouped by setting; tricky items 0 / 3 / 7 | 2026-10-11 |
| D21 | A Recycling Guide card unlocks only on a first-try correct sort, not after the guide has given the answer. Cards are in level order, so a locked card's position does not give away its bin | 2026-10-11 |
| D22 | Challenge rules: 60 s to start; +10 points and +2 s per first-try sort; 3 lives; after a mistake the guide shows at once and the item must still be sorted, for 0 points; the run ends at 0 lives or 0:00; Juara Cabaran at 200 points | 2026-10-11 |
| D23 | Version numbers: v1.0 first prototype, v1.1 the 11 October changes, v1.2 the adult mechanics; shown bottom-left on the main menu, read from Player Settings | 2026-10-11 |
| — | Main menu buttons in two columns; Quit in the bottom-right corner | 2026-10-11 |

No open design decisions. The item counts and time limits (6 / 12 / 18, 45 / 60 / 80 s) are starting values,
to be confirmed or adjusted after playtesting with adults.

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
| | B1 | Play button | `MenuButtons/PlayButton` ("Main" / "Play") | ✅ |
| | B2 | How-to-play button | `MenuButtons/HowToPlayButton` | ✅ |
| | ➕ B4 | Achievements button (D12) | `MenuButtons/AchievementsButton` | ✅ |
| | ➕ B5 | Settings button (D13) | `MenuButtons/SettingsButton` | ✅ |
| | ➕ B6 | Challenge button (M3) | `MenuButtons/ChallengeButton` ("Cabaran") | ✅ |
| | ➕ B7 | Recycling Guide button (M2) | `MenuButtons/RecyclingGuideButton` ("Panduan Kitar Semula") | ✅ |
| | B3 | Quit button | `QuitButton`, bottom-right corner (hidden in the web build) | ✅ |
| | ➕ T2 | Version (D23) | `VersionLabel`, bottom-left ("v1.2") | ✅ |
| | S1 | Background music | `GameAudio` → `AudioConfig.MenuMusic` (no clip yet) | 🟨 |
| 2 How to Play | T1 | Instruction text | `Title` + `Instructions` (4 steps, incl. the time bonus) + the bin cards' sentences | ✅ |
| | G1 | Example bins and items | 4 `UI_CategoryCard`s (Paper, Plastic & Metal, Glass, General Waste) + draggable `ExampleItem` (A6 #9) | ✅ |
| | B1 | Back button | `BackButton` | ✅ |
| | S1 | Background music | `GameAudio` → `AudioConfig.MenuMusic` (no clip yet) | 🟨 |
| 3 Gameplay | T1 | Score | `HUD/ScoreLabel` ("Skor: 0") | ✅ |
| | T2 | Level indicator | `HUD/LevelLabel` ("Tahap 1") | ✅ |
| | ➕ T3 | Timer (D11) | `HUD/TimerLabel` (m:ss, red in the last 10 s) | ✅ |
| | ➕ T4 | Time-up message (D11) | `HUD/TimeUpLabel` ("Masa tamat, teruskan!") | ✅ |
| | G1 | Labelled bins | `PlayArea/Bins`: 4 × `UI_Bin` (colour **and** label); 2 / 3 / 4 shown by level | ✅ |
| | G2 | Waste item | `PlayArea/WasteItem` (`UI_ItemCard`, placeholder icon + name) | ✅ |
| | B1 | Pause button | `HUD/PauseButton` | ✅ |
| | A1 | Drag-and-drop animation | `DraggableItemView`: grows while dragged (mouse or touch), glides back, shrinks into the bin; bins grow on hover | ✅ |
| | S1 | Correct sound | `GameAudio` → `AudioConfig.Correct` (no clip yet) | 🟨 |
| | S2 | Error sound | `GameAudio` → `AudioConfig.Error` (no clip yet) | 🟨 |
| 4 Correct Feedback | T1 | Points awarded | `FeedbackPopup/Card/Detail` ("+10", "+5" or "+2") under "Betul!" | ✅ |
| | G1 | Correct icon | `FeedbackPopup/Card/Icon` (green tick) | ✅ |
| | A1 | Positive feedback animation | Popup card pops in (`UiTween.Scale`) | ✅ |
| | S1 | Correct sound | as Scene 3 S1 | 🟨 |
| 5 Incorrect Feedback | T1 | Try-again message (see A6 #1) | `FeedbackPopup/Card/Detail`: "Cuba lagi" or "Lihat petunjuk!" under "Salah" | ✅ |
| | ➕ T2 | Guide message (A6 #7, #10) | `PlayArea/HintBanner` ("Petunjuk"; text from `GuideMessage`) | ✅ |
| | G1 | Error icon | `FeedbackPopup/Card/Icon` (red cross) | ✅ |
| | A1 | Error feedback animation | Popup pops in, then shakes (`UiTween.Shake`) | ✅ |
| | ➕ A2 | Correct-bin highlight (A6 #7) | `UI_Bin/Highlight` pulsing behind the correct bin | ✅ |
| | S1 | Error sound | as Scene 3 S2 | 🟨 |
| 6 Level Complete | T1 | Level score | `ResultsPanel/Card`: `Title`, `ItemsScore`, `TimeBonus`, `Total` (D11) | ✅ |
| | G1 | Star or result graphic | `ResultsPanel/Card/Stars` (3 stars, gold or grey) | ✅ |
| | ➕ T2 | Recycling fact (D14) | `ResultsPanel/Card/FactPanel` ("Tahukah anda?" + fact) | ✅ |
| | B1 | Next level button | `.../NextButton` ("Tahap Seterusnya"; "Selesai" after Level 3) | ✅ |
| | B2 | Menu button | `.../MenuButton` (hidden after Level 3) | ✅ |
| | S1 | Completion sound | `GameAudio` → `AudioConfig.LevelComplete` (no clip yet) | 🟨 |
| ➕ 7 Pause (A6 #4) | T1 | Title | `PausePanel/Card/Title` ("Dijeda") | ✅ |
| | B1 | Resume button | `PausePanel/Card/ResumeButton` ("Sambung") | ✅ |
| | B2 | Menu button | `PausePanel/Card/MenuButton` | ✅ |
| ➕ 8 Achievements (D12) | T1 | Title | `AchievementsCanvas/Title` ("Pencapaian") | ✅ |
| | T2 | Count | `CountLabel` ("4 daripada 10 dibuka") | ✅ |
| | G1 | Achievement list | `Rows`: 10 × `UI_AchievementRow` (tick or lock, name, description) | ✅ |
| | B1 | Back button | `BackButton` | ✅ |
| ➕ 9 Settings (D13) | T1 | Title | `SettingsCanvas/Title` ("Tetapan") | ✅ |
| | B1 / B2 | Language buttons | `MalayButton` ("Bahasa Melayu"), `EnglishButton` ("English"); the current one is highlighted | ✅ |
| | B3 | Reset progress | `ResetButton` → `ConfirmPanel` ("Ya, padam" / "Batal") → `StatusLabel` | ✅ |
| | B4 | Back button | `BackButton` | ✅ |
| ➕ Overlay | G1 | Achievement toast (D12) | `Systems/Overlay/AchievementToast` (star, "Pencapaian dibuka!", name); appears on any screen | ✅ |
| | G2 | Rotate-device prompt | `Systems/Overlay/RotateDeviceOverlay` (portrait screens only) | ✅ |
| 3 Gameplay | ➕ G3 | Real-life setting background (M4) | `Scenery` (`SceneryView`: photo from `LevelData.background`, filled without stretching, 45 % white tint) | ✅ |
| | ➕ T5 | Setting name (M4) | `HUD/SettingLabel` ("Kampus universiti", "Dapur rumah", "Gotong-royong") | ✅ |
| 6 Level Complete | ➕ T3 | Contamination rate (M1) | `ResultsPanel/Card/Contamination` + `ContaminationNote` | ✅ |
| ➕ 10 Recycling Guide (M2) | T1 | Title | `RecyclingGuideCanvas/Title` ("Panduan Kitar Semula") | ✅ |
| | T2 | Count | `CountLabel` ("1 daripada 36 kad dibuka") | ✅ |
| | G1 | Card grid | `Cards`: 36 × `UI_GuideCard` in a 6 × 6 grid (bin-colour strip when unlocked, lock when locked) | ✅ |
| | G2 | Detail panel | `Detail`: icon, name, bin pill, bin sentence, item hint; or how to unlock the card | ✅ |
| | B1 | Back button | `BackButton` | ✅ |
| ➕ 11 Challenge mode (M3) | T1 | Score | `HUD/ScoreLabel` | ✅ |
| | T2 | Lives | `HUD/LevelLabel` ("Nyawa: 3") | ✅ |
| | T3 | Countdown | `HUD/TimerLabel` (starts at 1:00; +2 s per first-try sort) | ✅ |
| | T4 | Rules | `HUD/RulesLabel` | ✅ |
| | G1 | Bins and item | As Scene 3, always all four bins; warmer background | ✅ |
| | G2 | End-of-run screen | `ResultsPanel` reused: "Cabaran Tamat!" or "Rekod Baharu!", first-try count, best score, score, contamination, fact; no stars | ✅ |
| | B1 / B2 | Play Again / Menu | `NextButton` ("Main Lagi"), `MenuButton` | ✅ |
| | B3 | Pause | As Scene 7 | ✅ |

🟨 = wired in code and data, waiting for the sound files.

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
| 2 | Malaysia throws away about 39,000 tonnes of solid waste every day. | Zainal (2024) |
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
| Waste item sprites (×36) | Sprite | AI image tool | Placeholder (`PH_ItemIcon` + item name) | ⬜ | 🟨 |
| Buttons and icons | Sprite | AI image tool or image editor | Placeholder (`PH_RoundedRect`, `PH_Pause`, `PH_Lock`) | ⬜ | 🟨 |
| Feedback icons (correct, error), stars, achievement star | Sprite | AI image tool or image editor | Placeholder (`PH_Check`, `PH_Cross`, `PH_Star`) | ⬜ | 🟨 |
| Background music | Audio | Audacity | Not yet (slots ready in `AudioConfig`) | ⬜ | ⬜ |
| SFX: correct, error, click, level complete | Audio | Audacity | Not yet (slots ready in `AudioConfig`) | ⬜ | ⬜ |
| Fonts (display, body) | Font | — | Default TMP (LiberationSans) | — | 🟨 |
| String tables (BM, EN), 146 entries each | Data | Unity | Draft; BM to be reviewed | — | 🟨 |
| Scenes: MainMenu, HowToPlay, Gameplay, Challenge, RecyclingGuide, Achievements, Settings | Scene | Unity | — | — | ✅ |
| UI prefabs (10, incl. `UI_GuideCard`) | Prefab | Unity | — | — | ✅ |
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

To swap in real art: assign the sprite to the item's `WasteItemData.icon`, or to the Image in the prefab.
Once `Art/Placeholder/` can be deleted without "Missing" references appearing, all placeholders are gone.

### A9. Implementation of the IPO model → Report 4.5

The sample report maps each component of its learning model to a game screenshot with a paragraph.
For Recreo, map each part of the IPO model (Figure 2.3) to the feature that realises it.

| IPO component | Realised in Recreo by | Script(s) / asset(s) | Screenshot | Status |
|---|---|---|---|---|
| Input: Instructional content | The **four Malaysian recycling bins** (Paper, Plastic & Metal, Glass, General Waste) and their sentences; 36 everyday items; one recycling fact per level; How to Play screen | `WasteItemData`, `LevelData`, `CategoryCatalog`, string tables, HowToPlay scene | ⬜ | ✅ |
| Input: Game characteristics | 2D visuals, drag-and-drop, 3 levels (2 → 3 → 4 bins), **timer and time bonus**, **achievements**, score, sound, Malay / English | `DraggableItemView`, `BinView`, `LevelData` ×3, `LevelTimer`, `AchievementTracker`, `HudView`, `LocalizationService` | ⬜ | ✅ |
| Process: User judgement | Player sees one item and the labelled bins | Gameplay scene | ⬜ | ✅ |
| Process: User behaviour | Player drags the item into a bin | `DraggableItemView`, `BinView`, `SortingController` | ⬜ | ✅ |
| Process: System feedback | Correct / incorrect popup, guide, score update, countdown, achievement toasts, sounds | `FeedbackView`, `HintView` + `GuideMessage`, `TimerController`, `AchievementToastView`, `GameAudio`, `ScoreModel` | ⬜ | ✅ |
| Outcome: Skill-based | Sorting accuracy shown as a 0–3 star rating | `LevelModel.FirstTryAccuracy`, `StarRating`, `ResultsView` | ⬜ | ✅ |
| Outcome: Cognitive | Bins introduced progressively across levels; the guide explains each mistake; look-alike items in Level 3; facts on the results screen | `LevelData` ×3, `GuideMessage` | ⬜ | ✅ |
| Outcome: Affective | Motivation, the **only outcome evaluated** (D17), measured by the beta questionnaire | Part B | — | ⬜ |
| Input: Game characteristics, new (D18) | Contamination rate (M1), Recycling Guide (M2), Challenge mode (M3), real-life settings (M4), harder levels | `Contamination`, `RecyclingGuideTracker`, `ChallengeModel`, `SceneryView`, `LevelData` ×3 | ⬜ | ✅ |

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

Automated unit tests (Edit Mode), run through the Unity Test Runner (assembly `Recreo.Tests.EditMode`):
**130 / 130 passed**, 0 failed, 0 skipped, on 2026-10-11 (v1.2). To re-run: Window → General → Test Runner →
EditMode → Run All.

| Test class | What it verifies | Tests | Passing | Date |
|---|---|---|---|---|
| `LevelModelTests` | Score reset, shuffle, +10 / +5 / +2, retry keeps the item, guide timing with 2, 3 and 4 bins, `GuideShown`, `AllFirstTry`, completion, first-try accuracy | 15 | 15 / 15 | 2026-10-11 |
| `ScoringTests` | Points table, time bonus default, star thresholds (incl. exact 90 / 70 / 50 %), `ScoreModel` | 16 | 16 / 16 | 2026-10-11 |
| `LevelTimerTests` | Countdown, never below 0, pause / resume, stop, time-up raised once, bonus, no bonus after time-up, m:ss format, extra time (and none after time-up) | 18 | 18 / 18 | 2026-10-11 |
| `LevelResultTests` | Total = items + bonus; no bonus after time-out; stars ignore time | 3 | 3 / 3 | 2026-10-11 |
| `AchievementTrackerTests` | Every rule for all 10 achievements, including the cases that must not unlock; unlock once; reset | 22 | 22 / 22 | 2026-10-11 |
| `LocalizerTests` | Current language, switch + event, unknown language, fallback to English, empty text falls back, missing key returns the key (reported once), `TryGet`, `Format` | 9 | 9 / 9 | 2026-10-11 |
| `GuideMessageTests` | Bin name and sentence in the message; hint added only when it exists | 3 | 3 / 3 | 2026-10-11 |
| `EventBusTests` | Publish reaches subscribers; unsubscribe stops delivery | 2 | 2 / 2 | 2026-10-11 |
| `ContentTests` | Both string tables: same keys, no duplicates, no empty text; every code key, item, category, achievement and fact has text; the 10 tricky items; levels 2 / 3 / 4 bins, 6 / 12 / 18 items, 45 / 60 / 80 s, setting name and picture; every item in exactly one level; the item catalog in level order; Challenge config and its facts; every `LocalizedText` key in scenes and prefabs exists | 15 | 15 / 15 | 2026-10-11 |
| `ContaminationTests` | Percentage and rounding (0, 20, 33, 67, 13, 100 %), no drops = 0 %, wrong and total drops counted in a level, carried into `LevelResult` | 10 | 10 / 10 | 2026-10-11 |
| `ChallengeModelTests` | Start state; first try +10 and +2 s and next item; wrong drop costs a life, keeps the item, shows the guide; 0 points after a mistake; 3 wrong drops end the run; drop counts; no repeats within a round | 7 | 7 / 7 | 2026-10-11 |
| `ShuffleBagTests` | Every item once per round, reshuffles, never the same item twice in a row, empty pool rejected | 4 | 4 / 4 | 2026-10-11 |
| `RecyclingGuideTrackerTests` | Unlock on a first-try sort only (not after a mistake, not on a wrong drop), unknown ids ignored, each card announced once, the last card completes the Guide | 6 | 6 / 6 | 2026-10-11 |

### A11. Evaluation phase (beta plan) → Report 4.7

| Item | Detail |
|---|---|
| Participants | 30, **aged 18 and above**, mainly university students (D9) |
| Consent | **Informed consent only** (no parent consent or child assent needed); responses anonymised |
| Location / date(s) | |
| How they play | The **web build**, from a link (computer, or phone / tablet in landscape); Android users may install the APK instead (D16) |
| Procedure | Brief → play session → questionnaire |
| What is measured | **Motivation only** (D17, supervisor) |
| Instrument | **RIMMS** (Loorbach et al., 2015; short form of Keller's IMMS): 12 items, 3 per ARCS dimension (Attention, Relevance, Confidence, Satisfaction), reworded for Recreo (draft in B2) |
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
| Analysis tool | SPSS / Excel |
| Raw data file location | |

### B2. Findings by dimension → Report 5.2

Instrument: RIMMS (D17). Answer scale as in the original: 1 = Not true, 2 = Slightly true, 3 = Moderately
true, 4 = Mostly true, 5 = Very true. No item is reverse-worded, so no recoding is needed.

**Item wording is a DRAFT** (2026-10-11), adapted the way Loorbach et al. (2015) adapted "this lesson" to
their own material: each item keeps its meaning, with "this lesson" becoming Recreo. The code in
brackets is the item's code in Keller's IMMS, so it can be traced to the original. Still to do: the
developer reviews the wording, translates it into BM, and ideally has someone translate the BM back into
English to check it.

#### Attention → Report 5.2.1

| Code | Statement | 1 | 2 | 3 | 4 | 5 | Mean | Std. Dev. |
|---|---|---|---|---|---|---|---|---|
| AT1 | The quality of the text and pictures in Recreo helped to hold my attention. (11A03) | | | | | | | |
| AT2 | The way the information is arranged on the screen helped keep my attention. (17A06) | | | | | | | |
| AT3 | The variety of items, levels and feedback helped keep my attention on the game. (28A10) | | | | | | | |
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
| Cronbach's α per dimension (optional; the RIMMS paper reports .82–.90) | |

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
  beta sessions differ (D18).
- Measuring knowledge gain or real recycling behaviour (e.g. pre/post test): left out to keep the
  evaluation to one objective (D17).
- Level select or saved progress: deferred to keep beta sessions identical (everyone starts at Level 1).
- Larger item pool with random selection per level: deferred until the core list is verified.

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
