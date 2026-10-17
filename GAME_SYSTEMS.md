# Recreo Game Systems

How every part of Recreo works, written for a developer who is still learning Unity and C#. It describes
the game **as it is actually built**, not as it is planned. Planned work lives in `DEVELOPMENT_LOG.md`
and the report checklist in `REPORT_CHANGES.md`.

- **Version described:** v1.2 (Git commit `17e1edc`, 13 Oct 2026), plus the changes in the change log
  at the end of this file.
- **Engine:** Unity 6.3 (6000.3.25f1), 2D URP, uGUI with TextMeshPro, new Input System.
- **Where the code lives:** `Assets/_Project/Scripts/`. Tests: `Assets/_Project/Tests/EditMode/`.

**Verification marks used in this file**

| Mark | Meaning |
|---|---|
| ✅ | Seen working in Unity Play Mode (date given) |
| 🧪 | Covered by automatic unit tests (130 Edit Mode tests, all passing on 13 Oct 2026) |
| ⚠️ | **Not tested yet.** The code exists, but nobody has watched it work |

**Keeping this file accurate.** Every time a mechanic is added or changed:
1. Update the section for that mechanic (scripts, flow, Inspector references, tests).
2. Add a row to the change log (section 17).
3. Mark anything untested with ⚠️. Never describe planned features as if they exist.

---

## Contents

1. [The big picture](#1-the-big-picture)
2. [Unity and C# concepts used in this project](#2-unity-and-c-concepts-used-in-this-project)
3. [Core services](#3-core-services)
4. [Game data (ScriptableObjects)](#4-game-data-scriptableobjects)
5. [Level gameplay](#5-level-gameplay)
6. [Challenge mode](#6-challenge-mode)
7. [Recycling Guide](#7-recycling-guide)
8. [Achievements](#8-achievements)
9. [Settings: language and Reset progress](#9-settings-language-and-reset-progress)
10. [Main menu and version label](#10-main-menu-and-version-label)
11. [How to Play](#11-how-to-play)
12. [Rotate-device prompt](#12-rotate-device-prompt)
13. [Saved data](#13-saved-data)
14. [Tags, layers, Animator and physics](#14-tags-layers-animator-and-physics)
15. [Unit tests](#15-unit-tests)
16. [General debugging guide](#16-general-debugging-guide)
17. [Change log for this file](#17-change-log-for-this-file)

---

## 1. The big picture

### 1.1 What the game does

The player drags waste items into the correct Malaysian recycling bin: Kertas (Paper, blue), Plastik &
Logam (Plastic & Metal, orange), Kaca (Glass, brown) and Sisa Am (General Waste, grey). There are three
levels (2, 3 and 4 bins), a Challenge mode, a Recycling Guide collection, achievements, and Malay /
English text.

### 1.2 Folder map

```
Assets/_Project/
  Art/Placeholder/            generated placeholder sprites; Backgrounds/ has 3 CC0 photos
  Data/                       ScriptableObject assets (items, levels, config, string tables)
  Prefabs/UI/                 reusable UI pieces (button, bin, item card, panels, cards, rows)
  Resources/Systems.prefab    the persistent "Systems" object (services, saved progress, overlay)
  Scenes/                     7 scenes (see 1.6)
  Scripts/
    Core/                     assembly Recreo.Core: event bus, services, scene loading, audio, localization
    Data/                     ScriptableObject classes and key/name lists
    Features/                 one folder per feature: Gameplay, Challenge, RecyclingGuide,
                              Achievements, Settings, MainMenu, HowToPlay, Audio, Systems, Common
  Tests/EditMode/             unit tests (assembly Recreo.Tests.EditMode)
```

### 1.3 The layers (how the code is organised)

Every feature is split into the same small pieces. This keeps scripts independent: you can change one
without breaking the others. The full rules are in `UNITY_ARCHITECTURE.md`.

| Layer | What it is | Knows about | Example |
|---|---|---|---|
| **Data** | ScriptableObject assets you edit in the Inspector | Nothing else | `LevelData`, `ScoringConfig` |
| **Model** | Plain C# classes holding the rules and state. No Unity scene objects, so they can be unit tested | Data | `LevelModel`, `LevelTimer`, `ChallengeModel` |
| **View** | MonoBehaviours on GameObjects. They show things and report input through C# events. They never decide rules | Nothing else | `BinView`, `HudView`, `ResultsView` |
| **Controller** | Plain C# classes that connect models to views: "when the view reports X, ask the model, then update the view" | Models, views, services | `SortingController`, `ChallengeController` |
| **Installer** | One MonoBehaviour per scene. Its `Start()` creates the models and controllers and plugs them together. The only script that knows how the scene fits together | Everything in its scene | `GameplayInstaller` |
| **Services** | Long-lived helpers shared by all scenes (scene loading, text, audio, saved progress) | — | `ILocalizationService`, `ISceneLoader` |
| **EventBus** | A message board for news that crosses features ("an item was sorted") | — | `EventBus<ItemSorted>` |

Rule of thumb: **views report, controllers decide, models remember.** Gameplay code never mentions
achievements, audio or the Recycling Guide. Those features listen to EventBus messages instead.

### 1.4 What happens when the game starts

```
1. Unity starts, before any scene loads
   └─ Bootstrap.Init()                    [RuntimeInitializeOnLoadMethod(BeforeSceneLoad)]
       └─ creates Resources/Systems.prefab and marks it DontDestroyOnLoad (it survives scene changes)
           ├─ SceneLoader.Awake          registers ISceneLoader          (runs early: order -1000)
           ├─ AudioService.Awake         registers IAudioService         (order -1000)
           ├─ LocalizationService.Awake  loads the string tables, reads the saved language,
           │                             registers ILocalizationService  (order -1000)
           ├─ SystemsInstaller.Awake     creates the three saved-progress stores and registers them,
           │                             attaches the AchievementTracker and RecyclingGuideTracker
           └─ GameAudio.OnEnable         subscribes to sound-worthy events
2. The first scene loads (MainMenu in a build, or whichever scene is open in the Editor)
   └─ every object's Awake → OnEnable, then every Start
       └─ the scene's Installer.Start() reads Services and builds that scene's controllers
3. Each frame: Update (only the Gameplay and Challenge installers use it, to tick the timer)
4. Leaving the scene: Installer.OnDestroy() calls Dispose() on its controllers (unsubscribes events)
```

Because the Systems object is made before any scene, you can press Play in **any** scene and the
services exist.

### 1.5 How scenes change

Buttons never load scenes themselves. A view raises an event (for example `MainMenuView.PlayClicked`),
its controller calls `ISceneLoader.Load(SceneNames.Gameplay)`, and `SceneLoader` calls Unity's
`SceneManager.LoadScene`. Scene names are written only once, in `SceneNames.cs`.

### 1.6 Scenes (Build Settings order)

| # | Scene | Installer | What it is |
|---|---|---|---|
| 0 | `MainMenu` | `MainMenuInstaller` | Title, 6 buttons, Quit, version label |
| 1 | `HowToPlay` | `HowToPlayInstaller` | Four bin cards and a practice item |
| 2 | `Gameplay` | `GameplayInstaller` | The three levels, with Correct / Incorrect, Pause and Results as panels |
| 3 | `Challenge` | `ChallengeInstaller` | Challenge mode; reuses the Gameplay panels |
| 4 | `RecyclingGuide` | `RecyclingGuideInstaller` | The 36 item cards |
| 5 | `Achievements` | `AchievementsInstaller` | The 10 achievements |
| 6 | `Settings` | `SettingsInstaller` | Language and Reset progress |

Every scene has a Main Camera, a Global Light 2D, one Canvas and an EventSystem with an
`InputSystemUIInputModule` (this module turns mouse and touch input into UI events).

---

## 2. Unity and C# concepts used in this project

Read this once; the later sections assume these ideas.

**GameObject and component.** Everything in a scene is a GameObject. What it does comes from the
components attached to it (Image, Button, your own scripts). A script that can be attached is a
`MonoBehaviour`.

**MonoBehaviour lifecycle.** Unity calls special methods by name, in this order:
`Awake()` (object created; set up yourself), `OnEnable()` (object switched on), `Start()` (just before
the first frame; everything else has done its `Awake`, so it's safe to look things up), `Update()`
(every frame), `OnDisable()` and `OnDestroy()` (clean up). Recreo's views use `Awake` to hook up their
buttons; installers use `Start` to build controllers; installers use `OnDestroy` to clean up.

**`[SerializeField]` and Inspector references.** A private field marked `[SerializeField]` appears in
the Inspector, so you can drag an object or asset into it. Recreo's scripts get almost everything this
way instead of searching the scene at run time. If a slot is empty, the installer logs
`'<name>' is not assigned in the Inspector` (see `References`, 3.6).

**ScriptableObject.** A data asset stored in the project (a `.asset` file), not in a scene. You create
them through `[CreateAssetMenu]` (right-click → Create → Recreo → …) and edit them in the Inspector.
All levels, items and settings are ScriptableObjects, so game numbers change without touching code.

**Prefab.** A saved GameObject you can reuse (`.prefab`). Changing the prefab changes every copy, unless
a copy overrides that value. `UI_ResultsPanel` is used by both Gameplay and Challenge.

**Plain C# class vs MonoBehaviour.** Models and controllers are ordinary classes created with `new`.
They aren't attached to GameObjects and have no `Update`. That makes them easy to unit test.

**C# events (`event Action`).** A way for one object to say "this happened" without knowing who
listens. Example: `public event Action PauseClicked;` and later `PauseClicked?.Invoke();` (the `?.`
means "only if someone is listening"). Listeners subscribe with `+=` and unsubscribe with `-=`.
Forgetting `-=` is a classic bug: the old listener keeps running after its scene is gone.

**`IDisposable` / `Dispose()`.** A standard C# way to say "clean me up". Every controller unsubscribes
its events in `Dispose()`, and installers call it in `OnDestroy()`.

**Interface (`ISceneLoader`, `IAchievementStore` …).** A promise of which methods a class has, without
saying how they work. Code that uses `IAchievementStore` doesn't care whether progress is saved in
PlayerPrefs or (in tests) in memory.

**`struct`, `readonly struct`.** A small value type that is copied, not shared. All EventBus messages are
`readonly struct`s, so nobody can change a message after it is sent.

**Generics (`EventBus<T>`, `ShuffleBag<T>`).** One class that works for many types. `EventBus<ItemSorted>`
and `EventBus<LevelCompleted>` are two separate message boards made from the same code.

**`static` class.** A class with no instances, used for helpers and shared registries (`Services`,
`EventBus`, `UiTween`, `Contamination`).

**Coroutine (`IEnumerator`, `yield return`).** A method that runs a little each frame. `UiTween` uses
coroutines for all animations ("move a bit, wait one frame, repeat"). Important: a coroutine stops if its
GameObject is switched off. That's why `FeedbackView` hides itself with a CanvasGroup instead of
`SetActive(false)`.

**`Time.timeScale`, `Time.deltaTime`, unscaled time.** `deltaTime` is the seconds since the last frame,
multiplied by `timeScale`. Pause sets `timeScale` to 0, so everything that uses `deltaTime` (timers,
tweens, `WaitForSeconds`) freezes. The achievement toast uses *unscaled* time so it still moves while
paused.

**uGUI (Canvas, RectTransform, anchors).** All of Recreo is UI. A Canvas draws UI; its CanvasScaler is set
to 1920×1080 with "Expand", so the whole layout always fits the screen. A RectTransform's anchors decide
which part of the parent it sticks to (a corner, an edge, or the middle).

**EventSystem and pointer interfaces.** The EventSystem finds which UI element is under the pointer and
calls interface methods on it: `IBeginDragHandler`, `IDragHandler`, `IEndDragHandler` (the item),
`IDropHandler` and `IPointerEnterHandler` (the bins). Only elements with a Graphic whose
**Raycast Target** is on can receive these.

**CanvasGroup.** Controls a whole UI branch at once: `alpha` (see-through), `blocksRaycasts` (can it be
clicked or dropped on) and `interactable`.

**PlayerPrefs.** Unity's simple save system: key → number or text, kept on the device (section 13).

**Domain reload disabled (Enter Play Mode Options).** This project starts Play Mode fast by *not*
resetting static variables. So static registries clear themselves with
`[RuntimeInitializeOnLoadMethod(SubsystemRegistration)]` (`Services.Reset`, `EventBusRegistry.ClearAll`).
If you add a new static field, clear it the same way.

**`[DefaultExecutionOrder(-1000)]`.** Makes a script's `Awake` run before the others. The core services
use it so they are registered before anyone asks for them.

**Assembly definitions (`.asmdef`).** Split the code into separately compiled parts: `Recreo.Core` (no
game knowledge), `Recreo` (the game; may use Core) and `Recreo.Tests.EditMode`. Core can't accidentally
depend on game code, because it can't see it.

**TextMeshPro (`TMP_Text`).** The text component used for every label.

---

## 3. Core services

Folder: `Assets/_Project/Scripts/Core/` (assembly `Recreo.Core`), plus `Features/Systems/` and
`Features/Audio/`.

### 3.1 Bootstrap and the Systems prefab

- **`Bootstrap`** (static): `Init()` runs before the first scene, loads `Resources/Systems.prefab`,
  creates it and calls `DontDestroyOnLoad`. If the prefab is missing it logs
  `Resources/Systems.prefab not found; services are unavailable.`
- **`Systems.prefab`** contains:

| Object | Components |
|---|---|
| `Systems` | 2 × `AudioSource` (music, sound effects), `AudioService`, `SceneLoader`, `GameAudio`, `LocalizationService`, `SystemsInstaller` |
| `Systems/Overlay` | Canvas (Screen Space Overlay, sorting order 100, so it draws above every scene's canvas), CanvasScaler, GraphicRaycaster |
| `Systems/Overlay/AchievementToast` | `CanvasGroup`, `AchievementToastView` (section 8) |
| `Systems/Overlay/RotateDeviceOverlay` | `RotateDeviceOverlay`; child `Panel/Message` with `LocalizedText` (section 12) |

- **`SystemsInstaller`** (Inspector: `toast`, `items` = `WasteItemCatalog.asset`, and three PlayerPrefs
  keys).
  - `Awake()`: creates and registers `IAchievementStore`, `IRecyclingGuideStore` and
    `IChallengeBestStore`; creates and attaches `AchievementTracker` and `RecyclingGuideTracker`.
    These are in `Awake` so scene installers can use them in their `Start`.
  - `Start()`: creates `AchievementToastController`.
  - `OnDestroy()`: disposes the trackers and the toast controller.

### 3.2 Services registry

`Services` (static) is a dictionary from an interface type to the object that provides it.

- `Register<T>(service)`: called by services in `Awake`.
- `Get<T>()`: returns it, or throws `"<T> is not registered. Is Resources/Systems.prefab set up?"`.
- `TryGet<T>(out service)`: the same, without throwing.
- `Reset()`: clears the dictionary when Play starts (see "domain reload" in section 2).

**Rule:** only installers (and the display helper `LocalizedText`) read `Services`. Controllers receive
what they need through their constructor. This makes the dependencies visible and testable.

Registered services: `ISceneLoader`, `IAudioService`, `ILocalizationService`, `IAchievementStore`,
`IRecyclingGuideStore`, `IChallengeBestStore`.

### 3.3 EventBus (cross-feature messages)

`EventBus<T>` has `Subscribe(handler)`, `Unsubscribe(handler)` and `Publish(message)`. Each message type
has its own list of listeners. All lists are emptied when Play starts.

| Message | Published by | Listened to by | Carries |
|---|---|---|---|
| `PlayStarted` | `LevelFlowController.Begin`, `ChallengeController.Begin` | `AchievementTracker` (resets "in one play" counters) | — |
| `ItemSorted` | `SortingController` and `ChallengeController`, after **every** drop into a bin | `AchievementTracker`, `RecyclingGuideTracker`, `GameAudio` | correct?, attempt (1 = first try), guide shown?, tricky?, item id |
| `LevelCompleted` | `LevelFlowController`, when a level's results open | `AchievementTracker`, `GameAudio` | `LevelResult`, total levels, final level? |
| `GuideCardUnlocked` | `RecyclingGuideTracker` | `AchievementTracker` (Guide Complete) | item id, unlocked count, total |
| `ChallengeFinished` | `ChallengeController.Finish` | `AchievementTracker` (Challenge Champion) | score, new best? |
| `UiClicked` | `UiClickSound` on every button | `GameAudio` | — |

### 3.4 SceneLoader

`SceneLoader : ISceneLoader` (on Systems, order −1000). `Load(name)` calls `SceneManager.LoadScene(name)`.
The scene must be in Build Settings, or Unity logs an error and nothing happens.

### 3.5 Audio

- **`AudioService : IAudioService`**: `PlaySfx(clip)` plays a one-shot sound; `PlayMusic(clip)` swaps the
  looping music (it does nothing if the same clip is already playing). Empty clips are skipped.
- **`GameAudio`** (on Systems) turns events into sound: correct / error cue on `ItemSorted`, a
  level-complete cue on `LevelCompleted`, a click on `UiClicked`. On every scene load it plays the gameplay
  music in the `Gameplay` scene and the menu music everywhere else, **including Challenge**.
- **`AudioConfig.asset`**: slots for 2 music tracks and 4 sound effects. **All slots are empty**, so the
  game is silent.

| Check | Status |
|---|---|
| Sounds play | ⚠️ Not testable until clips are added |
| Challenge gets its own music | Not built (it uses the menu music) |

### 3.6 References (Inspector safety check)

`References.AllAssigned(owner, (name, value), …)` logs every empty Inspector slot by name and returns
false. Installers call it first and stop if anything is missing. This gives a clear message instead of a
`NullReferenceException` later.

### 3.7 Localization (Malay and English)

| Script | Role |
|---|---|
| `StringTable` (ScriptableObject) | One language's text: a list of key → value. Assets: `Data/Localization/StringTable_ms.asset`, `StringTable_en.asset` (146 entries each) |
| `Localizer` (plain C#) | The lookup rules: current language → English → the key itself. Reports each missing key once |
| `LocalizationService : ILocalizationService` (on Systems) | Loads both tables, reads the saved language (PlayerPrefs `language`, default `ms`), raises `LanguageChanged`, saves the choice in `SetLanguage` |
| `LocalizedText` (component) | Put it on a TMP label with a `key`; it shows that key's text and updates live when the language changes |
| `TextKeys` (static) | Every key used from code, plus helpers such as `ItemName(item)` → `item.<id>` |

**Two kinds of text:**
1. **Fixed labels** (button names, titles): a `LocalizedText` component with a key. The label's own TMP
   text is only a preview for the Editor; it is overwritten when the game runs.
2. **Text built by code** (score, timer, results): controllers call `text.Get(key)` or
   `text.Format(key, values)`, e.g. `"Skor: {0}"` → `"Skor: 55"`.

**To add a new piece of text:**
1. Add the key and value to **both** string tables (Inspector, `entries` list).
2. Fixed label → add `LocalizedText` and type the key. Code → add a `const` in `TextKeys`.
3. Set the label's preview text to the Malay value, so the Editor shows the right words.
4. Run the tests: `ContentTests` fails if a key is missing in either language.

**If a key is missing,** the game shows the key itself (e.g. `menu.challenge`) and logs
`Localization: no text for key '…'`.

**Limitation:** text built by code is not refreshed when the language changes on the same screen. This
only matters on the Settings screen, which shows fixed labels only. Every other screen rebuilds its text
when it loads.

---

## 4. Game data (ScriptableObjects)

All in `Assets/_Project/Data/`. Change these in the Inspector; no code changes needed.

| Asset | Class | Holds |
|---|---|---|
| `Items/Item_<id>.asset` (36) | `WasteItemData` | `id` (used for text keys), `icon` (empty = placeholder), `category`, `isTricky` |
| `Levels/Level_1..3.asset` | `LevelData` | level number, bins in play, items, time limit, setting key, background picture, fact key and source |
| `Config/WasteItemCatalog.asset` | `WasteItemCatalog` | all 36 items in level order (Recycling Guide order; Challenge pool) |
| `Config/ScoringConfig.asset` | `ScoringConfig` | points by attempt `{10, 5, 2}` (the last repeats), stars at 90 / 70 / 50 % first-try accuracy, time bonus 1 per second |
| `Config/ChallengeConfig.asset` | `ChallengeConfig` | 60 s start, +2 s and +10 points per first-try sort, 3 lives, facts `fact.level1..3` |
| `Config/CategoryCatalog.asset` | `CategoryCatalog` | the colour of each bin |
| `Config/AchievementCatalog.asset` | `AchievementCatalog` | the 10 achievement ids in display order |
| `Config/AudioConfig.asset` | `AudioConfig` | music and sound slots (empty) |
| `Localization/StringTable_ms/en.asset` | `StringTable` | all visible text |

**Current levels**

| Level | Setting (key) | Bins | Items | Tricky | Time | Background |
|---|---|---|---|---|---|---|
| 1 | Kampus universiti (`setting.campus`) | Paper, Plastic & Metal | 6 | 0 | 45 s | `BG_Campus.jpg` |
| 2 | Dapur rumah (`setting.kitchen`) | + Glass | 12 | 3 | 60 s | `BG_Kitchen.jpg` |
| 3 | Gotong-royong (`setting.gotongRoyong`) | all four | 18 | 7 | 80 s | `BG_GotongRoyong.jpg` |

The full item list per level is in `DEVELOPMENT_LOG.md` §A7.

**Rules the tests enforce** (`ContentTests`): the right counts of items, bins and seconds per level,
every item in exactly one level, every item's bin present in its level, the catalog in level order, and
every key present in both languages. If you change a level on purpose, update `ContentTests` too.

---

## 5. Level gameplay

Scene `Gameplay`. Folder `Scripts/Features/Gameplay/`.

### 5.1 Purpose

The core loop of the game: one item at a time, drag it to a bin, get feedback, retry the same item until
it is right, then see the results. Three levels in a row, with a timer, a time bonus, stars, a
contamination rate and a fact.

### 5.2 Scripts

| Script | Layer | Responsibility |
|---|---|---|
| `GameplayInstaller` | Installer | Builds everything in `Start()`; ticks the timer in `Update()`; disposes in `OnDestroy()` |
| `LevelFlowController` | Controller | Sets up each level, opens the results, moves to the next level or the menu |
| `SortingController` | Controller | The drop → check → feedback → retry-or-next loop |
| `TimerController` | Controller | Ticks the `LevelTimer` and updates the HUD clock |
| `ScoreController` | Controller | Keeps the HUD score in step with `ScoreModel` |
| `PauseController` | Controller | Pause / Resume / Menu |
| `LevelModel` | Model | One level's rules and state (queue, retries, points, guide, accuracy, contamination) |
| `LevelTimer` | Model | The countdown and time bonus |
| `ScoreModel` | Model | The level's items score; raises `Changed` |
| `SortResult` | Model | The outcome of one drop |
| `LevelResult` | Model | Everything the results screen and achievements need |
| `StarRating`, `Contamination`, `GuideMessage` | Model (static) | Stars from accuracy; wrong ÷ all drops; the guide sentence |
| `DraggableItemView` | View | The item card you drag |
| `BinView` | View | A bin that reports drops |
| `Bins` | View helper | Gives every bin its name and colour |
| `HudView` | View | Score, level, setting name, clock, time-up message, pause button |
| `FeedbackView` | View | The "Betul!" / "Salah" popup |
| `HintView` | View | The guide banner |
| `ResultsView` (+ `ResultsDisplay`) | View | The results card |
| `PauseView` | View | The pause card |
| `SceneryView` | View | The level's background photo |
| `GameplayEvents.cs` | Events | `PlayStarted`, `ItemSorted`, `LevelCompleted` |

### 5.3 Execution flow

```
Main menu → "Main" → SceneLoader.Load("Gameplay")
GameplayInstaller.Start()
  ├─ checks every Inspector slot (References.AllAssigned)
  ├─ new ScoreModel, TimerController, SortingController, LevelFlowController, PauseController
  ├─ PauseController.PausedChanged → TimerController.SetPaused
  └─ flow.Begin()
       ├─ EventBus: PlayStarted
       └─ StartLevel(0)
            ├─ hide results; show only this level's bins; HUD "Tahap 1" and "Kampus universiti"
            ├─ SceneryView.Show(level background)
            ├─ TimerController.Begin(new LevelTimer(45))
            └─ SortingController.Begin(new LevelModel(...))  → shows the first item

Every frame: GameplayInstaller.Update → TimerController.Tick(Time.deltaTime)

Player drops the item on a bin
  BinView.OnDrop → BinView.ItemDropped(bin) → SortingController.OnItemDropped(bin)
    ├─ LevelModel.Sort(bin.Category) → SortResult
    ├─ EventBus: ItemSorted (achievements, Recycling Guide and audio react)
    ├─ item.SetInteractable(false)        (no second drop while the popup shows)
    ├─ correct:  item shrinks into the bin, guide cleared, popup "Betul!" "+10"
    │            if it was the last item → AllItemsSorted → TimerController.Stop()
    └─ wrong:    item glides home; popup "Salah" + "Cuba lagi",
                 or the guide (banner + correct bin glows) + "Lihat petunjuk!"
  1.5 s later FeedbackView.Hidden → SortingController.OnFeedbackHidden
    ├─ wrong → item can be dragged again (same item)
    ├─ correct, more items → next item
    └─ correct, last item → LevelFinished → LevelFlowController.OnLevelFinished
         ├─ LevelResult.Create(...)
         ├─ EventBus: LevelCompleted
         └─ ResultsView.Show(...)  → "Tahap Seterusnya" → StartLevel(next)
                                     or "Selesai" after Level 3 → main menu
```

### 5.4 Drag and drop

**`DraggableItemView`** (on `PlayArea/WasteItem`; needs a `CanvasGroup`).
- `Awake`: remembers its start position ("home"), its root Canvas and the placeholder icon.
- `Show(name, sprite)`: switches on, returns home, pops in.
- `OnBeginDrag`: only if interactable. Turns off `blocksRaycasts` on its own CanvasGroup. **This is the key
  trick:** while the card is under the pointer, the EventSystem must "see through" it to find the bin
  underneath. Also grows to 110 %.
- `OnDrag`: moves by `eventData.delta / canvas.scaleFactor` (the canvas is scaled to fit the screen, so
  pixel movement has to be converted).
- `OnEndDrag`: turns raycasts back on. If no controller handled the drop, the card glides home.
- `ReturnHome()` (wrong bin, or dropped on nothing) and `AcceptInto(bin)` (shrinks into the bin, then
  switches itself off). Both are called by the controller.

**`BinView`** (on each `Bin_<Category>`; implements `IDropHandler`, `IPointerEnterHandler`,
`IPointerExitHandler`).
- `OnDrop`: raises `ItemDropped(this)`. It never judges the drop.
- Grows to 108 % while something is dragged over it. `SetHighlighted(true)` pulses the yellow
  `Highlight` image (used by the guide).

> **Why the drop is "handled" before the drag ends:** Unity calls the bin's `OnDrop` *before* the item's
> `OnEndDrag`. So by the time `OnEndDrag` runs, the controller has already called `ReturnHome` or
> `AcceptInto`, which set `dropHandled`, and the card doesn't glide home twice.

### 5.5 Rules: retry, points, guide, stars (`LevelModel`, `ScoringConfig`, `StarRating`)

- **Queue:** the level's items are shuffled with a Fisher–Yates shuffle (`System.Random`).
- **Retry:** a wrong drop keeps the same item (decision D1).
- **Points by attempt:** 1st try +10, 2nd +5, any later +2; a wrong drop gives 0.
- **Guide** (D7a): shown on the mistake that leaves only the correct bin untried:
  `wrongAttempts >= max(1, binCount − 1)`. So Level 1 shows it on the 1st mistake, Level 2 on the 2nd and
  Level 3 on the 3rd. The text comes from `GuideMessage.Build`: "Item ini dimasukkan ke tong **X**." + the
  bin's sentence + the item's hint, if it has one.
- **Stars** from first-try accuracy (items right first time ÷ items): ≥ 90 % = 3, ≥ 70 % = 2, ≥ 50 % = 1.
  Time never affects stars.
- `GuideShown` (any guide this level) and `AllFirstTry` feed the achievements.

### 5.6 Timer and time bonus (`LevelTimer`, `TimerController`)

- Counts down from the level's limit. `Tick(seconds)` does nothing while paused, stopped or at 0.
- Reaching 0 raises `TimeRanOut` **once**. The HUD shows "Masa tamat, teruskan!". **The level does not
  end**; there is just no bonus.
- `Stop()` freezes it the moment the last item is sorted, so the last popup doesn't eat into the bonus.
- **Time bonus** = full seconds left × 1 point (0 after time-up).
- The clock shows `m:ss`, rounded up (it starts at 0:45 and shows 0:00 only when time is up). It turns red
  in the last 10 seconds. The HUD is only updated when the shown text or colour changes, not every frame.

### 5.7 Contamination rate (M1)

- `LevelModel.WrongDropCount` counts drops into a wrong bin; `DropCount` = correct + wrong drops.
- `Contamination.Rate(wrong, total)` = wrong ÷ total (0 if nothing was dropped);
  `Contamination.Percent` rounds it to a whole percent, halves upward (12.5 % → 13 %).
- The results card shows "Kadar pencemaran: 14% (1 daripada 7 masukan ke tong yang salah)" and a note
  that one wrong item can contaminate the other recyclables.
- Drops that miss every bin are **not** counted (the item just returns).

### 5.8 Real-life settings (M4)

- `LevelData` has `settingKey` (the place name) and `background` (a Sprite).
- `LevelFlowController.StartLevel` calls `hud.ShowSetting(...)` and `scenery.Show(background)`.
- **`SceneryView`** (object `GameplayCanvas/Scenery`, which has a `RectMask2D`):
  - `Picture`: an Image with an `AspectRatioFitter` in **Envelope Parent** mode. It fills the screen without
    stretching, and the `RectMask2D` crops the overflow. The script sets the ratio from the sprite.
  - `Tint`: a 45 % white image so the bins and text stay readable.
  - With no sprite, both are hidden and the plain background shows.
- The `Ground` strip (85 % opaque) sits above the photo, behind the bins.
- The photos are CC0 placeholders (sources in `DEVELOPMENT_LOG.md` §A8).

### 5.9 Results and the next level

`LevelResult.Create` collects: items score, time bonus, total, stars, all-first-try, guide shown, time left
and limit, wrong drops and all drops. `ResultsView.Show(ResultsDisplay)` fills the card. `ResultsDisplay` is
a struct of ready-made text, so the view never builds sentences itself. After Level 3, the Next button says
"Selesai" (Finish) and the Menu button is hidden.

### 5.10 Pause

The HUD pause button → `PauseController`: `Time.timeScale = 0`, the pause card opens, and `PausedChanged(true)`
pauses the timer. Resume sets `timeScale` back to 1. Menu sets it to 1 and loads the main menu.
`Dispose()` always restores `timeScale = 1`, so a paused game never carries into the next scene. The popup
timer and all tweens freeze too, because they use scaled time.

### 5.11 Required GameObjects and Inspector references (Gameplay scene)

| GameObject | Component | Inspector references |
|---|---|---|
| `GameplayInstaller` | `GameplayInstaller` | levels = Level_1, 2, 3; scoring = `ScoringConfig`; categories = `CategoryCatalog`; hud; scenery; item = `PlayArea/WasteItem`; bins = 4 `BinView`s; feedback; hint = `PlayArea/HintBanner`; results; pause |
| `GameplayCanvas/HUD` | `HudView` | scoreLabel, levelLabel, settingLabel, timerLabel, timeUpLabel, pauseButton; colours #263D4C / #DB4236 |
| `GameplayCanvas/Scenery` | `SceneryView` (+ `RectMask2D`) | picture and fitter = `Scenery/Picture`, tint = `Scenery/Tint` |
| `PlayArea/Bins/Bin_Paper`, `_PlasticMetal`, `_Glass`, `_General` | `BinView` (from `UI_Bin.prefab`) | category; body; label; highlight; hoverScale 1.08 |
| `PlayArea/WasteItem` | `DraggableItemView` + `CanvasGroup` (from `UI_ItemCard.prefab`) | icon, nameLabel; dragScale 1.1, return 0.2 s, accept 0.25 s |
| `PlayArea/HintBanner` | `HintView` (from `UI_HintBanner.prefab`) | messageLabel |
| `GameplayCanvas/FeedbackPopup` | `FeedbackView` + `CanvasGroup` (from `UI_FeedbackPopup.prefab`) | card, icon, title, detail; tick and cross sprites; display 1.5 s |
| `GameplayCanvas/ResultsPanel` | `ResultsView` (from `UI_ResultsPanel.prefab`) | title, itemsScore, timeBonus, total, contamination, starsGroup, 3 stars, fact, next button and label, menu button |
| `GameplayCanvas/PausePanel` | `PauseView` (from `UI_PausePanel.prefab`) | resume, menu |

The bins' `category` must match their name; `Bins.Setup` gives them their text and colour at run time.

### 5.12 Design decisions, assumptions and limits

- **Retry the same item** instead of moving on (D1): the player fixes their own mistake.
- **Reduced points on retries** (D8): because every item ends up correct, a flat +10 would give everyone full
  marks.
- **The guide arrives before elimination would force the answer** (D7a).
- **Time-out never ends a level** (D11): adults get pressure without being punished mid-level.
- **Assumption:** each level's items only use that level's bins (checked by `ContentTests`).
- **Limitation:** no level select; every play starts at Level 1. The score is per level.
- **Failure case:** if a bin's `category` is wrong in the Inspector, items are judged against the wrong
  bin. No test catches this; check the four bins after editing the scene.

### 5.13 How to test and debug

**Manual test (Play from `MainMenu`):**
1. Main → Level 1 shows the campus photo, "Kampus universiti", 0:45, two bins.
2. Drop an item in the right bin → "Betul!" +10, the next item appears.
3. Drop one in the wrong bin → "Salah" and the guide (Level 1 has 2 bins), the item comes back.
4. Pause → the clock stops; Resume → it carries on.
5. Finish the level → results with bonus, contamination, stars and a fact → Tahap Seterusnya.
6. Level 3: make 3 mistakes on one item → the guide appears only on the 3rd.

**Debugging:**
- Nothing happens on drop → check the EventSystem exists, the bin's `Body` image has Raycast Target on,
  and no invisible panel is on top (a popup's `CanvasGroup.blocksRaycasts`).
- The item can't be dragged → it's non-interactable while a popup shows; if it stays stuck, the popup's
  `Hidden` event never fired (is `Time.timeScale` still 0?).
- The clock doesn't move → paused, stopped after the last item, or (in the Editor) Play Mode isn't running
  in the background.

### 5.14 Verification

| Check | Status |
|---|---|
| Rules: points, retry, guide timing, accuracy, timer, bonus, contamination, results | 🧪 |
| Levels 1–2 with v1.2 settings, contamination 14 % with one mistake | ✅ 11 Oct 2026 |
| Full three-level play-through, guide on the 3rd mistake, pause, time-out (v1.1 data) | ✅ 11 Oct 2026 |
| Touch drag (simulated in the Editor) | ✅ 11 Oct 2026 |
| Level 3 with its v1.2 photo and 18 items in Play Mode | ⚠️ |
| Touch drag on a real phone (Web / Android) | ⚠️ |

---

## 6. Challenge mode

Scene `Challenge`. Folder `Scripts/Features/Challenge/`. Decision D22.

### 6.1 Purpose

An endless-style run for adults: score as much as possible against the clock with 3 lives. It reuses the
gameplay views (bins, item card, popup, guide, results card, pause).

### 6.2 Rules

- All four bins; items from all 36, in shuffled rounds (`ShuffleBag`: every item once per round, never the
  same item twice in a row).
- 60 seconds to start. A first-try correct sort: +10 points and +2 seconds.
- A wrong drop: −1 life (of 3), the guide shows at once, and the item stays. Sorting it afterwards gives 0
  points and no time.
- The run ends when lives reach 0 (after the popup closes) or the clock reaches 0.
- The best score is saved on the device (PlayerPrefs `challenge.best`).

### 6.3 Scripts

| Script | Layer | Responsibility |
|---|---|---|
| `ChallengeInstaller` | Installer | Builds the run in `Start()`; ticks the timer in `Update()` |
| `ChallengeController` | Controller | The run loop, the end of the run, Play Again |
| `ChallengeModel` (+ `ChallengeSortResult`) | Model | Lives, score, counts, the current item |
| `ShuffleBag<T>` | Model | Shuffled rounds without repeats |
| `IChallengeBestStore` / `PlayerPrefsChallengeBestStore` | Model | Best score; `Submit(score)` returns true for a new best |
| `ChallengeFinished` | Event | Score and new-best flag, for achievements |
| `ChallengeConfig` | Data | Start time, bonus time, points, lives, facts |
| Reused | — | `TimerController` (with the time-up message off), `ScoreController`, `PauseController`, the gameplay views, `LevelTimer.AddSeconds`, `Contamination` |

### 6.4 Execution flow

```
ChallengeInstaller.Start → new TimerController(showTimeUpMessage: false), ChallengeController,
                           PauseController, ScoreController → challenge.Begin()
Begin()
  ├─ EventBus: PlayStarted
  ├─ hide results / popup / guide, show all bins, hide the setting label
  ├─ new ChallengeModel (lives 3, score 0, first item from the bag)
  ├─ new LevelTimer(60), listen for TimeRanOut, TimerController.Begin
  └─ HUD "Nyawa: 3", show the item
Drop → ChallengeModel.Sort → EventBus: ItemSorted (with the item id)
  ├─ first try: +10, timer.AddSeconds(2), "Betul!" "+10", next item after the popup
  ├─ after a mistake: "Betul!" "+0", next item after the popup
  └─ wrong: life lost, guide + correct bin glows, "Salah" "Nyawa tinggal: 2", same item
           (at 0 lives: the run ends when the popup closes)
TimeRanOut → stop accepting drops; end now, or when the current popup closes
Finish()
  ├─ timer.Stop, best.Submit(score)
  ├─ EventBus: ChallengeFinished
  └─ results card: "Cabaran Tamat!" or "Rekod Baharu!", first-try count, best score, score,
     contamination, a random fact, no stars; "Main Lagi" → Begin() again, "Menu" → main menu
```

### 6.5 Required GameObjects and Inspector references (Challenge scene)

The scene is a copy of `Gameplay` with these differences:
- `ChallengeInstaller` replaces `GameplayInstaller`: items = `WasteItemCatalog`; config = `ChallengeConfig`;
  categories = `CategoryCatalog`; and the same view slots (hud, item, 4 bins, feedback, hint, results, pause).
- There is no `Scenery` object. The `Background` is a warmer colour (#FFF1DC).
- `HUD/LevelLabel` shows the lives, and `HudView.settingLabel` is empty on purpose.
- `HUD/RulesLabel` has `LocalizedText` key `challenge.rules`.

### 6.6 Design decisions, limits and failure cases

- **Wrong drops cost a life and show the answer at once**, so a run can't get stuck. Making the player
  still sort the item keeps the "fix your own mistake" idea from the levels.
- **0 points after a mistake** stops players from scoring by guessing.
- `PlayStarted` is published at the start of each run, so "in one play" achievement counters (streak,
  tricky items) count per run.
- **Limitation:** Challenge uses the menu music (`GameAudio` only switches music for the `Gameplay` scene).
- **Limitation:** there is no "3, 2, 1" countdown; the clock starts as soon as the scene opens.
- **Failure case:** if `WasteItemCatalog` is empty, `ShuffleBag` throws `ArgumentException` when the run
  starts.

### 6.7 How to test and debug

1. Main menu → Cabaran → 1:00, "Nyawa: 3", all four bins, the rules line.
2. Right first time → "+10", the clock jumps by 2 s, the next item.
3. Wrong → "Nyawa: 2", the guide and the glowing bin; sort it → "+0".
4. Three wrong drops, or wait until 0:00 → the end card. The first run shows "Rekod Baharu!".
5. Main Lagi → a fresh run (score 0, 3 lives, 1:00).

If the end card never appears, check the popup closed (`Hidden`) and `Time.timeScale` is 1.

### 6.8 Verification

| Check | Status |
|---|---|
| Model rules (points, time, lives, guide, end at 0 lives, no repeats in a round) | 🧪 |
| Correct drop, wrong drop with guide, end by time-out, "Rekod Baharu!", contamination 67 % | ✅ 11 Oct 2026 |
| Run ending after 3 wrong drops (in Play Mode) | ⚠️ |
| Main Lagi (Play Again) | ⚠️ |
| Pause during a run | ⚠️ |

---

## 7. Recycling Guide

Scene `RecyclingGuide`; tracker on the Systems prefab. Folder `Scripts/Features/RecyclingGuide/`.
Decision D21.

### 7.1 Purpose

A collection of 36 item cards. A card unlocks the first time its item is sorted **right on the first try**,
in a level or in Challenge mode. An unlocked card shows the bin, the bin's sentence and the item's hint.

### 7.2 Scripts

| Script | Layer | Responsibility |
|---|---|---|
| `RecyclingGuideTracker` | Model (on Systems, via `SystemsInstaller`) | Listens to `ItemSorted`. On a first-try correct sort of a known item, unlocks it and publishes `GuideCardUnlocked` with the new count |
| `GuideCardUnlocked` | Event | Item id, unlocked count, total; `IsComplete` when all are unlocked |
| `IRecyclingGuideStore` / `PlayerPrefsRecyclingGuideStore` | Model | Unlocked ids saved in PlayerPrefs `recyclingGuide.unlocked`, through `PlayerPrefsIdSet` |
| `RecyclingGuideInstaller` | Installer | Builds the controller |
| `RecyclingGuideController` | Controller | Makes one card per catalog item, shows the count, handles selection |
| `RecyclingGuideView` (+ `GuideCardDetail`) | View | The count label, the card grid, the detail panel, Back |
| `GuideCardView` | View (`UI_GuideCard.prefab`) | One card: locked (grey, lock, name only) or unlocked (white, bin-colour strip); click → `Clicked` |

### 7.3 Execution flow

```
Anywhere (level or Challenge): ItemSorted(correct, attempt 1, id)
  → RecyclingGuideTracker.OnItemSorted → store.Unlock(id) (only the first time)
  → EventBus: GuideCardUnlocked(id, count, 36) → AchievementTracker (Guide Complete at 36/36)

Main menu → Panduan Kitar Semula → RecyclingGuideInstaller.Start → RecyclingGuideController
  ├─ for each item in WasteItemCatalog (level order): view.AddCard() → card.Show(name, icon, unlocked?, bin colour)
  ├─ "N daripada 36 kad dibuka"
  └─ the detail panel says "Pilih kad …"
Click a card → Select → ShowDetail
  ├─ unlocked: icon, name, "Tong: <bin>" pill in the bin colour, the bin's sentence, the item's hint
  └─ locked: lock, name, "Isih item ini dengan betul pada cubaan pertama untuk membuka kad ini."
```

### 7.4 Required GameObjects and Inspector references

| GameObject | Component | Inspector references |
|---|---|---|
| `RecyclingGuideInstaller` | `RecyclingGuideInstaller` | items = `WasteItemCatalog`; categories = `CategoryCatalog`; view |
| `RecyclingGuideCanvas` | `RecyclingGuideView` | countLabel; cardContainer = `Cards`; **cardPrefab = `UI_GuideCard.prefab`**; backButton; pickLabel; detailContent = `Detail/Content`; detailIcon; detailName; binPill and binPillBackground = `Content/BinPill`; binLabel; explanationLabel; hintLabel; lockedIcon = `PH_Lock` |
| `RecyclingGuideCanvas/Cards` | `GridLayoutGroup` | 6 columns, cells 170 × 114, spacing 10 (fits 36 cards without scrolling) |
| `UI_GuideCard.prefab` | `Button`, `UiClickSound`, `GuideCardView` | background, binStrip, icon, nameLabel, selectedFrame, lockedIcon |

### 7.5 Design decisions, limits and failure cases

- **First try only:** a card can't be "earned" after the guide has given the answer.
- **Cards in level order**, not grouped by bin, so a locked card's position doesn't reveal its bin.
- **Limitation:** the grid has no scrolling. More than 36 items would run off the panel; a `ScrollRect`
  would be needed.
- **Limitation:** item icons are placeholders until the AI art is in.
- **Failure case (has happened, defect #4):** if `cardPrefab` is empty, the screen stays empty and the
  Console shows `The Object you want to instantiate is null`.

### 7.6 How to test and debug

1. Note the count on the Recycling Guide screen.
2. Play a level or a Challenge run and sort one new item right first time, and another one wrong first.
3. Back on the Recycling Guide: the count went up by one; the first item is unlocked, the second is still
   locked.
4. Settings → Reset progress → all cards are locked again.

### 7.7 Verification

| Check | Status |
|---|---|
| Tracker rules (first try only, known ids only, announced once, completion) | 🧪 |
| A card unlocked by a Challenge sort; a wrongly sorted item stays locked; detail panel for both | ✅ 11 Oct 2026 |
| Reset progress clears the cards | ⚠️ |
| English text on this screen | ⚠️ |
| Guide Complete achievement in Play Mode (all 36) | ⚠️ |

---

## 8. Achievements

Tracker on Systems; screen `Achievements`. Folder `Scripts/Features/Achievements/`.

### 8.1 The 10 achievements (`AchievementTracker`)

| Id | Malay | Unlocks when | Listens to |
|---|---|---|---|
| `first_sort` | Langkah Pertama | any correct sort | `ItemSorted` |
| `streak_5` | Lima Berturut-turut | 5 first-try sorts in a row in one play | `ItemSorted` |
| `tricky_master` | Mata Helang | 5 tricky items right first time in one play | `ItemSorted` |
| `perfect_level` | Sempurna | a level with every item right first time | `LevelCompleted` |
| `speed_sorter` | Pantas | a level finished with at least half the time left | `LevelCompleted` |
| `finish_all` | Tamat | Level 3 finished | `LevelCompleted` |
| `no_hints` | Tanpa Bantuan | Level 3 finished without the guide appearing | `LevelCompleted` |
| `three_stars_all` | Juara Kitar Semula | 3 stars on all three levels in one play | `LevelCompleted` |
| `guide_complete` | Panduan Lengkap | all 36 Recycling Guide cards | `GuideCardUnlocked` |
| `challenge_champion` | Juara Cabaran | 200 points in one Challenge run | `ChallengeFinished` |

"In one play" counters (streak, tricky, levels completed, three-star levels) reset on `PlayStarted`, which
is published at the start of Level 1 and at the start of every Challenge run.

### 8.2 Scripts and flow

```
Any event above → AchievementTracker (on Systems) → store.Unlock(id) returns true only the first time
  → tracker.Unlocked(id) → AchievementToastController.Enqueue(id)
  → AchievementToastView.Show("Pencapaian dibuka!", name): slides in, waits 2.5 s, slides out
     (real time, so it works while paused; several unlocks queue one after another)
Achievements screen → AchievementsController: one UI_AchievementRow per id in AchievementCatalog,
  ticked or locked; "N daripada 10 dibuka"
```

| Script | Role |
|---|---|
| `AchievementIds` | the 10 ids (must match `AchievementCatalog` and the text keys; a test checks this) |
| `IAchievementStore` / `PlayerPrefsAchievementStore` | unlocked ids in PlayerPrefs `achievements.unlocked` |
| `AchievementTracker` | all unlock rules; public handlers so tests can call them directly |
| `AchievementToastController` / `AchievementToastView` | the queued pop-up on the Systems overlay |
| `AchievementsInstaller` / `AchievementsController` / `AchievementsView` / `AchievementRowView` | the Achievements screen (catalog = `AchievementCatalog`; rowPrefab = `UI_AchievementRow.prefab`; rows container `Rows` with a `VerticalLayoutGroup`, spacing 6, rows 70 high) |

**To add an achievement:** add the id to `AchievementIds.All` and `AchievementCatalog.asset`; add
`achievement.<id>.name` and `.desc` to both string tables; add the rule to `AchievementTracker`; add tests.
The screen fits 10 rows; an 11th needs a layout change.

### 8.3 Limits

- A toast shows only the **first** time an achievement unlocks on that device.
- Achievements are saved per device / browser (no accounts).

### 8.4 Verification

| Check | Status |
|---|---|
| Every rule, including the cases that must not unlock | 🧪 |
| The original 8 unlocking in a perfect run, toasts, the list, Reset (v1.1) | ✅ 11 Oct 2026 |
| The screen with 10 rows | ✅ 11 Oct 2026 |
| Guide Complete and Challenge Champion unlocking in Play Mode | ⚠️ |

---

## 9. Settings: language and Reset progress

Scene `Settings`. Folder `Scripts/Features/Settings/`.

- **Language:** `SettingsView` raises `LanguageChosen("ms" / "en")` → `SettingsController` →
  `ILocalizationService.SetLanguage` saves PlayerPrefs `language` and raises `LanguageChanged` → every
  `LocalizedText` refreshes at once. The chosen button is highlighted (#FFB803).
- **Reset progress:** Reset → a confirmation card → Ya, padam → `ResetAll()` on every
  `IResettableProgress` (the achievement store, the Recycling Guide store and the Challenge best score) →
  "Kemajuan telah dipadam." The language choice is **not** reset.
- **Inspector:** `SettingsInstaller.view` = `SettingsCanvas`; `SettingsView` has the Malay, English, Reset,
  Confirm, Cancel and Back buttons, the `ConfirmPanel` and the `StatusLabel`.
- **Adding something new to reset:** make its store implement `IResettableProgress` and add it to the list in
  `SettingsInstaller`.

| Check | Status |
|---|---|
| Language switch and memory after restart (v1.1) | ✅ 11 Oct 2026 |
| Reset clears achievements (v1.1) | ✅ 11 Oct 2026 |
| Reset also clears the Recycling Guide and the best score | ⚠️ |

---

## 10. Main menu and version label

Scene `MainMenu`. Folder `Scripts/Features/MainMenu/`.

- `MainMenuView` (on `MainMenuCanvas`) raises one event per button: Main, Cabaran, Cara Bermain, Panduan
  Kitar Semula, Pencapaian, Tetapan, Keluar. `MainMenuController` loads the matching scene.
- **Quit** calls `Application.Quit()`. It is hidden in the web build (a page can't close its own browser
  tab) and does nothing inside the Editor (it logs a note instead).
- **Version label** (bottom-left): `text.Format("menu.version", Application.version)` → "v1.2".
  `Application.version` is **Player Settings → Version** (currently 1.2; Android version code 3). To release
  a new version, change it there; the label and the build follow automatically (decision D23).
- **Layout:** the six buttons sit in a 2-column `GridLayoutGroup` (`MenuButtons`); Quit sits in the
  bottom-right corner, outside the grid.

| Check | Status |
|---|---|
| Buttons, layout, version label | ✅ 11 Oct 2026 |
| Quit closes the Windows build (TC07) | ⚠️ |

---

## 11. How to Play

Scene `HowToPlay`. `HowToPlayController` fills four `CategoryCardView`s (Card_Paper, Card_PlasticMetal,
Card_Glass, Card_General) with each bin's name, sentence and colour. `ExampleItem` is a
`DraggableItemView` with no controller: you can drag it, and it always glides home because nothing handles
the drop. Back → main menu. ✅ 11 Oct 2026 (v1.1).

---

## 12. Rotate-device prompt

`RotateDeviceOverlay` (on the Systems overlay) checks every frame whether the screen is taller than wide,
and shows "Sila pusingkan peranti anda ke mod landskap." in portrait. It only changes the panel when the
orientation flips. ⚠️ Not yet tested on a real phone or in a portrait browser window.

---

## 13. Saved data

| PlayerPrefs key | Holds | Written by | Cleared by Reset progress |
|---|---|---|---|
| `language` | `ms` or `en` | `LocalizationService` | No |
| `achievements.unlocked` | comma-separated achievement ids | `PlayerPrefsAchievementStore` | Yes |
| `recyclingGuide.unlocked` | comma-separated item ids | `PlayerPrefsRecyclingGuideStore` | Yes |
| `challenge.best` | best Challenge score | `PlayerPrefsChallengeBestStore` | Yes |

**Where PlayerPrefs live:** Windows build: the registry, `HKEY_CURRENT_USER\Software\DefaultCompany\Recreo`.
Editor: a separate place under `…\Unity\UnityEditor\DefaultCompany\Recreo`, so Editor progress and build
progress are separate. Web build: the browser's storage for that site. Android: the app's private storage.

**To start fresh while testing:** Settings → Reset progress. To reset the language as well, use
**Edit → Clear All PlayerPrefs** in the Editor.

---

## 14. Tags, layers, Animator and physics

- **Tags and layers:** none are used. Everything is found through Inspector references.
- **Animator:** not used; there are no Animator Controllers or parameters. All movement is done by
  `UiTween` coroutines (`Scale`, `Move`, `MoveAndScale`, `Shake`, `PulseAlpha`, and `MoveUnscaled` for the
  toast).
- **Physics:** none. No colliders or Rigidbodies; drag and drop goes through the UI EventSystem and each
  Canvas's GraphicRaycaster.

---

## 15. Unit tests

Run them from **Window → General → Test Runner → EditMode → Run All**. 130 tests, all passing on 13 Oct 2026.

| Test class | Tests | Covers |
|---|---|---|
| `LevelModelTests` | 15 | shuffle, retry, points, guide timing, accuracy |
| `ScoringTests` | 16 | points table, stars, `ScoreModel` |
| `LevelTimerTests` | 18 | countdown, pause, stop, time-up once, bonus, format, extra time |
| `LevelResultTests` | 3 | total, no bonus after time-up, stars ignore time |
| `ContaminationTests` | 10 | percentages and rounding, level drop counts, `LevelResult` |
| `ChallengeModelTests` | 7 | Challenge rules |
| `ShuffleBagTests` | 4 | rounds, reshuffle, no repeats, empty pool |
| `RecyclingGuideTrackerTests` | 6 | unlock rules |
| `AchievementTrackerTests` | 22 | all 10 achievements |
| `LocalizerTests` | 9 | language lookup and fallback |
| `GuideMessageTests` | 3 | the guide sentence |
| `EventBusTests` | 2 | publish / unsubscribe |
| `ContentTests` | 15 | the real data: text in both languages, items, levels, catalogs, Challenge facts, keys in scenes |

Tests use `TestData` (makes in-memory items and levels), `FakeText` (in-memory string tables) and in-memory
stores, so they never touch PlayerPrefs or scenes. **Not covered by unit tests:** views, scene wiring, layout,
and anything you can only see. Those need the Play Mode checks in each section.

---

## 16. General debugging guide

| What you see | Likely cause | What to do |
|---|---|---|
| Console: `<Object>: '<field>' is not assigned in the Inspector.` | an empty Inspector slot on an installer | select that object and fill the slot |
| Console: `<IService> is not registered. Is Resources/Systems.prefab set up?` | the Systems prefab is missing or broken, or a store wasn't registered | check `Resources/Systems.prefab` exists and its scripts have no "Missing script" |
| A label shows a key such as `menu.challenge` | the key is missing from a string table | add it to both tables; run `ContentTests` |
| Labels look wrong in the Editor but right in the game | the preview text on a `LocalizedText` label is out of date | set the TMP text to the Malay value (defect #5) |
| The item won't drop into a bin | no EventSystem; Raycast Target off on the bin; a panel blocking raycasts | check each in the Inspector while playing |
| The game feels frozen after Pause or a scene change | `Time.timeScale` is still 0 | `PauseController.Dispose` resets it; check that nothing else sets it |
| The clock doesn't move in the Editor | Play Mode pauses while Unity is in the background (Player Settings → Run In Background is off, which is what the builds should do) | click inside the Game view so Unity has focus; don't change the Player Setting just for testing |
| A listener runs twice, or after its scene closed | a missing `-=` in `Dispose` / `OnDisable` | make sure every `+=` has a matching `-=` |
| A scene change isn't kept | the scene wasn't saved | File → Save, then check the file in Git |
| An achievement or card "won't unlock" | it was already unlocked earlier on this device | Settings → Reset progress, then try again |
| Something changed by mistake | — | `git restore <file>` puts back the last committed version |

**Useful habits:** keep the Console open while playing (errors show in red); select a GameObject while
playing to see its live values in the Inspector; run the unit tests after every code change.

---

## 17. Change log for this file

| Date | What changed in the game | Files | Notes |
|---|---|---|---|
| 2026-10-17 | No game change. Created this file, describing v1.2 as built (commit `17e1edc`). Fixed a code comment in `RotateDeviceOverlay` that pointed to an old planning note | `GAME_SYSTEMS.md` (new), `CLAUDE.md` (the rule to keep this file in sync), `Assets/_Project/Scripts/Features/Common/RotateDeviceOverlay.cs` (comment only) | Verification marks come from the Play Mode checks recorded in `DEVELOPMENT_LOG.md` §A10 |
