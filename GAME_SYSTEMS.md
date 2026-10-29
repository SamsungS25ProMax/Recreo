# Recreo Game Systems

How every part of Recreo works, written for a developer who is still learning Unity and C#. It describes
the game **as it is actually built**, not as it is planned. Planned work lives in `DEVELOPMENT_LOG.md`
and the report checklist in `REPORT_CHANGES.md`.

- **Version described:** v1.4 (committed to Git as "Recreo v1.4" on 29 Oct 2026, together with the v1.3 work). v1.2 is
  Git commit `17e1edc`; the change log at the end of this file lists everything since.
- **Engine:** Unity 6.3 (6000.3.25f1), 2D URP, uGUI with TextMeshPro, new Input System.
- **Where the code lives:** `Assets/_Project/Scripts/`. Tests: `Assets/_Project/Tests/EditMode/`.

**Verification marks used in this file**

| Mark | Meaning |
|---|---|
| ✅ | Seen working in Unity Play Mode (date given) |
| 🧪 | Covered by automatic unit tests (226 Edit Mode tests, all passing on 25 Oct 2026) |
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
9. [Settings: language, sound and Reset progress](#9-settings-language-sound-and-reset-progress)
10. [Main menu, mode choice and hover feedback](#10-main-menu-mode-choice-and-hover-feedback)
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
English text. Items pop up at random places, a few at a time, and disappear if they are not sorted in time.

### 1.2 Folder map

```
Assets/_Project/
  Art/Placeholder/            generated placeholder sprites; Backgrounds/ has 3 CC0 photos;
                              Items/ has 36 free-licence item photos (section 5.11)
  Audio/SFX/                  16 CC0 sound effects by Kenney (section 3.5)
  Audio/Music/                3 CC0 music loops by MintoDog (section 3.5)
  Data/                       ScriptableObject assets (items, levels, config, string tables)
  Recreo3DAsset/              the developer's Blender models (36 items and a bin) with renders and textures;
                              **not used by the game yet**: they will replace the placeholder photos and bin sprites
  Prefabs/UI/                 reusable UI pieces (button, bin, item card, panels, cards, rows)
  Resources/Systems.prefab    the persistent "Systems" object (services, saved progress, overlay)
  Scenes/                     8 scenes (see 1.6)
  Scripts/
    Core/                     assembly Recreo.Core: event bus, services, scene loading (with the fade), audio,
                              localization, easing curves (Motion/Ease.cs)
    Data/                     ScriptableObject classes and key/name lists
    Features/                 one folder per feature: Gameplay, Challenge, RecyclingGuide,
                              Achievements, Progress (personal bests and ranks), Leaderboard (nickname
                              and leaderboard), Settings, MainMenu, HowToPlay, Audio, Systems, Common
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
           ├─ SystemsInstaller.Awake     creates the saved-progress stores (achievements, Recycling Guide,
           │                             Challenge best, personal bests, leaderboard, player profile) and registers them,
           │                             attaches the AchievementTracker and RecyclingGuideTracker
           └─ GameAudio.OnEnable         subscribes to sound-worthy events
2. The first scene loads (MainMenu in a build, or whichever scene is open in the Editor)
   └─ every object's Awake → OnEnable, then every Start
       └─ the scene's Installer.Start() reads Services and builds that scene's controllers
3. Each frame: Update (only the Gameplay and Challenge installers use it, to tick the clock and the items)
4. Leaving the scene: Installer.OnDestroy() calls Dispose() on its controllers (unsubscribes events)
```

Because the Systems object is made before any scene, you can press Play in **any** scene and the
services exist.

### 1.5 How scenes change

Buttons never load scenes themselves. A view raises an event (for example `MainMenuView.JourneyClicked`),
its controller calls `ISceneLoader.Load(SceneNames.Gameplay)`, and `SceneLoader` fades the screen to dark, loads the
scene with Unity's `SceneManager.LoadSceneAsync`, and fades back in (section 3.4, D37). Scene names are written only
once, in `SceneNames.cs`.

### 1.6 Scenes (Build Settings order)

| # | Scene | Installer | What it is |
|---|---|---|---|
| 0 | `MainMenu` | `MainMenuInstaller` | Title, Play (opens the mode choice), How to Play, four corner icons, Quit X, version label |
| 1 | `HowToPlay` | `HowToPlayInstaller` | Four bin cards and a practice item |
| 2 | `Gameplay` | `GameplayInstaller` | The three levels; feedback appears at the bins; Pause and Results are panels |
| 3 | `Challenge` | `ChallengeInstaller` | Challenge mode; reuses the Gameplay panels |
| 4 | `RecyclingGuide` | `RecyclingGuideInstaller` | The 36 item cards |
| 5 | `Achievements` | `AchievementsInstaller` | The 10 achievements |
| 6 | `Settings` | `SettingsInstaller` | Language, sound sliders, Reset progress, Clear leaderboard |
| 7 | `Leaderboard` | `LeaderboardInstaller` | The device's top 10 Challenge scores and Change nickname (since v1.4, section 6.10) |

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
GameObject is switched off. That's why `StreakView` and `CountdownView` hide themselves with a CanvasGroup
(alpha 0) instead of `SetActive(false)`.

**`Time.timeScale`, `Time.deltaTime`, unscaled time.** `deltaTime` is the seconds since the last frame,
multiplied by `timeScale`. Pause sets `timeScale` to 0, so everything that uses `deltaTime` (timers,
tweens, `WaitForSeconds`) freezes. The achievement toast uses *unscaled* time so it still moves while
paused.

**uGUI (Canvas, RectTransform, anchors).** All of Recreo is UI. A Canvas draws UI; its CanvasScaler is set
to 1920×1080 with "Expand", so the whole layout always fits the screen. A RectTransform's anchors decide
which part of the parent it sticks to (a corner, an edge, or the middle).

**EventSystem and pointer interfaces.** The EventSystem finds which UI element is under the pointer and
calls interface methods on it: `IBeginDragHandler`, `IDragHandler`, `IEndDragHandler` (the item),
`IDropHandler` and `IPointerEnterHandler` (the bins), `IPointerEnterHandler` / `IPointerExitHandler`
(`HoverFeedback` and the item card, the "pointer is over me" and "pointer left" events), and
`IPointerClickHandler` (a tap on an item card, or on the results panel to skip its reveal), and
`IPointerDownHandler` / `IPointerUpHandler` (a finger or mouse button going down and up; `HoverFeedback` squashes a
button while it is held). Only elements with a Graphic whose **Raycast Target** is on can receive these. A click on a
child that has no handler is passed up to the nearest parent that has one.

**Prefab copies (instances) and overrides.** A copy of a prefab placed in a scene stays linked to the prefab.
You can change its values (these become "overrides" in bold in the Inspector) and add components, but Unity
does **not** let you move or delete objects inside the copy. To restructure one, right-click → Prefab →
Unpack Completely; it then becomes an ordinary object with no link to the prefab. Changes made from code to a
prefab copy must be recorded (via `SerializedObject` or `PrefabUtility.RecordPrefabInstancePropertyModifications`)
or Unity forgets them when the scene reloads.

**CanvasGroup.** Controls a whole UI branch at once: `alpha` (see-through), `blocksRaycasts` (can it be
clicked or dropped on) and `interactable`.

**Easing.** An animation runs from 0 % to 100 % of its time. Moving at the same speed the whole way looks
mechanical, so an *easing curve* reshapes the progress: "ease-out" starts fast and slows into place, "ease-out-back"
overshoots slightly and settles back, like a spring. In code a curve is just a function from 0–1 to 0–1, such as
`Ease.OutCubic(0.5f)` → 0.875 (already 87.5 % of the way after half the time). See `Ease` (section 3.8).

**Loading a scene in the background (`SceneManager.LoadSceneAsync`).** `LoadScene` swaps the scene in one go;
`LoadSceneAsync` returns an `AsyncOperation` that loads it while frames keep running, so a fade can stay on screen
until the new scene is ready. A coroutine can wait for it with `while (!operation.isDone) yield return null;`.

**Waiting in real time (`WaitForSecondsRealtime`).** `WaitForSeconds` follows game time, so it never ends while
the game is paused (time scale 0). `WaitForSecondsRealtime` counts real seconds; the results reveal and the list
stagger use it because they run while the game's clock is irrelevant.

**Rotating around a pivot.** A RectTransform turns around its pivot. The menu's decorative bins have their pivot at
the middle of their bottom edge, so a wiggle rocks them on the ground instead of spinning them around their centre.

**PlayerPrefs.** Unity's simple save system: key → number or text, kept on the device (section 13).

**Slider (UI).** Unity's `Slider` component: a bar with a handle the player drags; `value` runs from `minValue` to
`maxValue` (0 to 1 for the volumes) and `onValueChanged` is raised every time it moves. `SetValueWithoutNotify`
sets it from code without raising that event (so loading the saved volume doesn't count as a change).

**Saving after a short pause ("debouncing").** A slider sends a new value every frame while it is dragged. Writing
to the device each time would be wasteful, so `AudioService` changes the volume at once but only saves it once the
slider has been still for half a second.

**Domain reload disabled (Enter Play Mode Options).** This project starts Play Mode fast by *not*
resetting static variables. So static registries clear themselves with
`[RuntimeInitializeOnLoadMethod(SubsystemRegistration)]` (`Services.Reset`, `EventBusRegistry.ClearAll`).
If you add a new static field, clear it the same way.

**`[DefaultExecutionOrder(-1000)]`.** Makes a script's `Awake` run before the others. The core services
use it so they are registered before anyone asks for them.

**Assembly definitions (`.asmdef`).** Split the code into separately compiled parts: `Recreo.Core` (no
game knowledge), `Recreo` (the game; may use Core) and `Recreo.Tests.EditMode`. Core can't accidentally
depend on game code, because it can't see it.

**Creating and destroying objects at run time (`Instantiate`, `Destroy`).** `Instantiate(prefab, parent)` makes a
new copy of a prefab while the game runs; `Destroy(gameObject)` removes it at the end of the frame. Item cards
are made this way: one per item that appears, destroyed after its animation.

**Delegates and lambdas (`Func<T>`, `Action`, `() => …`).** A delegate is a variable that holds a method.
`ItemField` receives a `Func<WasteItemData>` ("a method that returns the next item"), so it can ask for items
without knowing whether they come from a level or from Challenge mode. A lambda is a small unnamed method written
in place, such as `() => Object.Destroy(view.gameObject)`, passed as "what to do when the animation ends".

**`internal`.** Visible only inside the same assembly. `FieldItem.TimeLeft` has an `internal set`, so the game's
models can change it but nothing outside the game assembly can.

**`HashSet<T>`.** A collection that holds each value at most once; adding a value that is already there does
nothing. `AchievementTracker` keeps finished level numbers in one, so a retried level isn't counted twice.

**`Dictionary<TKey, TValue>`.** A lookup table. `ItemFieldPresenter` keeps two: item → card and card → item, so
a drop on a card can be traced back to its item and vice versa.

**Pivot.** The point of a RectTransform that its position is measured from, and that it grows or shrinks around
(0,0 = bottom-left, 0.5,0.5 = centre, 0,0.5 = middle of the left edge). The bin meter's `Fill` has its pivot on the
left edge, so making it wider grows it to the right, like a progress bar.

**Coordinate spaces (`Rect`, `InverseTransformPoint`).** Every RectTransform measures positions from its own
pivot. To compare the hint banner's area with the item layer's, `ItemLayerView` converts the banner's corners
into the layer's coordinates with `InverseTransformPoint`.

**Layout components (`HorizontalLayoutGroup`, `ContentSizeFitter`).** A layout group arranges and sizes its
children; a size fitter resizes the object to fit them. Together they make the item's name bubble as wide as its
text. **Watch out:** a layout group that doesn't control its children's size only centres them when they
fit inside it. If they are wider, it starts at its left edge and lets them spill out to the right, so the row
looks shifted. Make the group at least as wide as its children plus the spacing.

**TextMeshPro (`TMP_Text`).** The text component used for every label.

**Text box (`TMP_InputField`).** TextMeshPro's typing field, used for the nickname. `text` holds what was typed;
`onValueChanged` is raised on every keystroke, `onSubmit` when Enter is pressed; `characterLimit` caps the length;
`SetTextWithoutNotify` fills it from code without raising `onValueChanged`. On a phone, tapping it opens the
on-screen keyboard. Its children are `Text Area/Placeholder` (the grey hint shown while it is empty) and
`Text Area/Text` (what was typed).

**Saving objects as text (`[Serializable]`, `JsonUtility`).** PlayerPrefs only stores numbers and text, so a list
of leaderboard rows is turned into one JSON string (`{"entries":[{"nickname":"Siti","score":340,…}]}`).
`JsonUtility.ToJson(obj)` writes it and `JsonUtility.FromJson<T>(json)` reads it back. It only handles classes
marked `[Serializable]` and their **public fields** (not properties), and it can't save a bare list, which is why
`LeaderboardJson` wraps the list in a small `Saved` class. Damaged text throws an `ArgumentException`, which the
reader catches and treats as an empty board.

**LINQ (`using System.Linq`).** Ready-made methods for working with lists: `OrderByDescending(e => e.score)` sorts
highest first, `ThenBy(...)` breaks ties, `Take(10)` keeps the first ten, `FirstOrDefault(...)` finds a match or
returns null, `Where(...)` filters. `LeaderboardModel` uses them to keep the board in order.

**`enum` and the `switch` expression.** An `enum` is a named set of choices, such as `LeaderboardOutcome { NeedJourney,
NeedNickname, Placed, NotPlaced }`. A `switch` expression picks a value for each choice in one statement:
`outcome switch { LeaderboardOutcome.Placed => "...", _ => "" }`, where `_` means "anything else".

**Comparing text without caring about capitals.** `string.Equals(a, b, StringComparison.OrdinalIgnoreCase)` treats
"Ali" and "ALI" as the same name; the leaderboard uses it so one person can't get two rows by changing case.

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
| `Systems` | 2 × `AudioSource` (music, sound effects), `AudioService`, `SceneLoader`, `GameAudio`, `LocalizationService`, `SystemsInstaller`, and since v1.4 `MotionSettingsService` (the Reduce animations setting, section 3.8) |
| `Systems/Overlay` | Canvas (Screen Space Overlay, sorting order 100, so it draws above every scene's canvas), CanvasScaler, GraphicRaycaster |
| `Systems/Overlay/SceneFade` | Full-screen `Image` (dark navy #16232B, Raycast Target on) and `CanvasGroup` (alpha 0, blocks raycasts off). The **first** child, so the toast and the rotate prompt draw above it. Assigned to `SceneLoader.fade` (section 3.4) |
| `Systems/Overlay/AchievementToast` | `CanvasGroup`, `AchievementToastView` (section 8) |
| `Systems/Overlay/RotateDeviceOverlay` | `RotateDeviceOverlay`; child `Panel/Message` with `LocalizedText` (section 12) |

- **`SystemsInstaller`** (Inspector: `toast`, `items` = `WasteItemCatalog.asset`, and the PlayerPrefs keys, all
  listed in section 13).
  - `Awake()`: creates and registers `IAchievementStore`, `IRecyclingGuideStore`, `IChallengeBestStore`, and since
    v1.4 `IPersonalBestStore`, `ILeaderboardStore` and `IPlayerProfileStore`; creates and attaches
    `AchievementTracker` and `RecyclingGuideTracker`.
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
`IRecyclingGuideStore`, `IChallengeBestStore`, and since v1.4 `IPersonalBestStore`, `ILeaderboardStore`,
`IPlayerProfileStore` and `IMotionSettings`.

### 3.3 EventBus (cross-feature messages)

`EventBus<T>` has `Subscribe(handler)`, `Unsubscribe(handler)` and `Publish(message)`. Each message type
has its own list of listeners. All lists are emptied when Play starts.

| Message | Published by | Listened to by | Carries |
|---|---|---|---|
| `PlayStarted` | `LevelFlowController.Begin`, `ChallengeController.Begin` | `AchievementTracker` (resets "in one play" counters) | — |
| `ItemSorted` | `SortingController` and `ChallengeController`, after **every** drop into a bin | `AchievementTracker`, `RecyclingGuideTracker`, `GameAudio` | correct?, attempt (1 = first try), guide shown?, tricky?, item id |
| `ItemMissed` | `SortingController.OnMissed`, `ChallengeController.OnMissed`, when an item runs out | `AchievementTracker` (breaks the streak), `GameAudio` | item id, tricky? |
| `CountdownTicked` | `LevelFlowController`, `ChallengeController`, for each step of "3, 2, 1, Mula!" | `GameAudio` | is it "Mula!"? |
| `LevelCompleted` | `LevelFlowController`, when a level's results open | `AchievementTracker`, `GameAudio` | `LevelResult`, total levels, final level? |
| `GuideCardUnlocked` | `RecyclingGuideTracker` | `AchievementTracker` (Guide Complete), `GameAudio` | item id, unlocked count, total |
| `ChallengeFinished` | `ChallengeController.Finish` | `AchievementTracker` (Challenge Champion), `GameAudio` | score, new best? |
| `UiClicked` | `UiClickSound` on every button and the Reduce animations checkbox | `GameAudio` | — |
| `UiHovered` | `HoverFeedback`, when the pointer moves onto a button | `GameAudio` | — |
| `ItemAppeared`, `ItemPickedUp`, `ItemWarned` | `ItemFieldPresenter`: a card is created; a drag starts; a card starts blinking (once per item) | `GameAudio` | — |
| `StreakReached` | `SortingController`, `ChallengeController`, when the streak message shows | `GameAudio` | the streak count |
| `ClockLow`, `TimeUp` | `TimerController`: the clock turns red; it reaches 0:00 | `GameAudio` | — |
| `AchievementShown` | `AchievementToastController`, when a toast appears | `GameAudio` | achievement id |
| `ComboStarted` | `ChallengeController`, the moment the combo turns on (D40) | `GameAudio` | — |
| `GoldenItemAppeared` | `ChallengeController`, when a new item turns golden (D40) | `GameAudio` | — |
| `ResultStarShown`, `PersonalBestShown`, `RankUpShown` | `LevelFlowController`, from the results card's `StarShown` (lit stars only), `NewBestShown`, `RankUpShown` during its reveal (D37) | `GameAudio` | — |

The nickname and leaderboard (D41) add no messages: the Journey flow and the Challenge controller use the two stores
directly, the same way they use the personal bests and the best score (section 6.10).

### 3.4 SceneLoader

`SceneLoader : ISceneLoader` (on Systems, order −1000). Since v1.4 (D37) scene changes fade:

1. `Load(name)` starts a coroutine and sets `loading`. While it is set, any other `Load` call is **ignored**, so a
   double click can't load two scenes.
2. The `SceneFade` layer (on the Systems overlay) starts blocking clicks and fades from clear to dark over
   `fadeSeconds` (0.25 s), with the `Ease.OutCubic` curve and **real time**, so it also runs from the pause menu.
3. `SceneManager.LoadSceneAsync(name)` loads the scene in the background; the dark layer stays up until it is ready.
4. The layer fades back to clear (0.25 s) and lets clicks through again.

**Reduce animations (D37):** with the setting on, steps 2 and 4 are instant: the screen goes dark, the scene loads,
and the screen comes back, with no fade in between (a cut).

**Inspector:** `fade` (the `SceneFade` CanvasGroup; empty = instant scene changes, as before) and `fadeSeconds`.
The scene must be in Build Settings, or Unity logs an error; the screen then fades back to the same scene.

**Leaving a paused level:** Pause → Menu no longer sets `Time.timeScale` back to 1 itself. The game stays frozen
under the fade, and `PauseController.Dispose` restores normal time when the old scene closes. Before v1.4 the game
ran for a moment, which would now show under the fade.

| Check | Status |
|---|---|
| A scene change fades out and in; clicks are blocked meanwhile; a second `Load` during the fade is ignored | ✅ 22 Oct 2026 (fade values read back; two `Load` calls in a row ended in the first scene) |
| Pause → Menu: the screen goes fully dark, game time stays frozen during the fade-out, the menu opens with normal time | ✅ 22 Oct 2026 (recorded frame by frame) |
| With Reduce animations: a cut (the fade's alpha went 1 → 0 with nothing between) | ✅ 25 Oct 2026 |

### 3.5 Audio

- **`AudioService : IAudioService`**: `PlaySfx(clip)` plays a one-shot sound; `PlayMusic(clip)` swaps the
  looping music (it does nothing if the same clip is already playing). Empty clips are skipped. Since v1.4 it also
  holds the player's **`MusicVolume`** and **`SfxVolume`** (0 to 1, from the sliders; section 9), saved in PlayerPrefs
  `audio.musicVolume` and `audio.sfxVolume` half a second after the last change. Reset progress keeps them.
- **`GameAudio`** (on Systems) turns EventBus messages into sound, one `AudioConfig` slot per message (table
  below). On every scene load it plays the menu, gameplay or Challenge music.
- **`AudioConfig.asset`** (`Data/Config/`) holds **every** sound in the game, one slot each. Buttons, items and
  bins have no audio fields of their own: they only announce what happened, and `GameAudio` picks the slot. So
  to change any sound, you only ever edit this one asset.

**Every sound slot** (sound effects are CC0 by Kenney, kenney.nl, in `Audio/SFX/`; no credit required):

| Group | Slot | Plays when | Message (source) | Clip now |
|---|---|---|---|---|
| Music | menuMusic | a menu screen loads | scene loaded | `cozy_puzzle_title_bpm95` |
| | gameplayMusic | `Gameplay` loads | scene loaded | `cozy_puzzle_in-game_2_bpm90` |
| | challengeMusic | `Challenge` loads (empty → uses gameplayMusic) | scene loaded | `sci-fi_puzzle_in-game_1_bpm138` |
| Buttons | click | any button is clicked, or a checkbox ticked | `UiClicked` (`UiClickSound`, on every button and the Reduce animations checkbox) | `click_001` |
| | hover | the pointer moves onto a button | `UiHovered` (`HoverFeedback`) | (empty) |
| Items | itemAppear | a new item appears | `ItemAppeared` (`ItemFieldPresenter`) | (empty) |
| | pickUp | the player starts dragging an item | `ItemPickedUp` (`ItemFieldPresenter`) | `pluck_001` |
| | correct | right bin | `ItemSorted` | `confirmation_001` |
| | error | wrong bin | `ItemSorted` | `error_008` |
| | guide | the guide appears (with the error sound) | `ItemSorted` (guide shown) | `question_001` |
| | itemWarning | an item starts blinking (once per item) | `ItemWarned` (`ItemFieldPresenter`) | (empty) |
| | missed | an item disappears | `ItemMissed` | `lowDown` |
| | streak | the streak message appears | `StreakReached` (`SortingController`, `ChallengeController`) | `maximize_006` |
| | comboStart | Challenge: the combo turns on (D40) | `ComboStarted` (`ChallengeController`) | `phaserUp3` |
| | goldenAppear | Challenge: a golden item appears (D40) | `GoldenItemAppeared` (`ChallengeController`) | `maximize_004` |
| Clock and rounds | countdown | "3", "2", "1" | `CountdownTicked` | `bong_001` |
| | countdownGo | "Mula!" | `CountdownTicked` (last step) | `highUp` |
| | clockLow | the clock turns red (10 s left) | `ClockLow` (`TimerController`) | `switch_002` |
| | timeUp | the clock reaches 0:00 | `TimeUp` (`TimerController`) | `lowThreeTone` |
| | levelComplete | a level's results open | `LevelCompleted` | `jingles_PIZZI01` |
| | challengeOver | a Challenge run ends, no new best | `ChallengeFinished` | `jingles_NES05` |
| | newRecord | a Challenge run ends with a new best | `ChallengeFinished` (new best) | `jingles_STEEL01` |
| Progress | achievementUnlocked | an achievement pop-up appears | `AchievementShown` (`AchievementToastController`) | `jingles_STEEL00` |
| | guideCardUnlocked | a Recycling Guide card unlocks | `GuideCardUnlocked` | `glass_001` |
| | starPop | the results card shows a lit star (one at a time, D37) | `ResultStarShown` (`LevelFlowController`) | `glass_002` |
| | personalBest | the results card shows "Rekod baharu!" (D38) | `PersonalBestShown` (`LevelFlowController`) | `jingles_PIZZI04` |
| | rankUp | the results card shows "Naik pangkat!" (D38) | `RankUpShown` (`LevelFlowController`) | `powerUp7` |

The empty slots are empty **on purpose**: a sound on every hover, every new item
or every blink could get noisy (Level 3 has 4 items at once). Drop a clip in to switch any of them on.

The star, new-best and rank-up sounds only play during the animated reveal. If the player taps to skip it, or Reduce
animations is on, the card shows its end state without them (the level-complete jingle still plays), so three stars
never sound at once.

**How to change a sound:**
1. Put the new sound file (`.ogg`, `.wav` or `.mp3`) anywhere under `Assets/_Project/Audio/`. Short sound effects:
   select the file and set **Load Type** to *Decompress On Load* in the Inspector (the others already are).
2. Select `Assets/_Project/Data/Config/AudioConfig.asset`. The Inspector lists the slots in the groups above; hover
   over a slot's name to see when it plays.
3. Drag the sound file onto the slot (or click the small circle next to it and pick one). To silence a sound, select
   the slot and press Delete, so it shows *None*.
4. Press Play and trigger the moment. Record any new sound's source and licence in `DEVELOPMENT_LOG.md` §A8.

The sounds were chosen by name and length **without being listened to**. The pack licence is kept as
`Audio/SFX/Kenney_License.txt`.

**Background music.** There are three music slots, and between them they cover every scene:

| Slot | Plays in | If the slot is empty |
|---|---|---|
| menuMusic | `MainMenu`, `HowToPlay`, `RecyclingGuide`, `Achievements`, `Settings` | the music stops |
| gameplayMusic | `Gameplay` (all three levels, the results and the pause card) | the music stops |
| challengeMusic | `Challenge` | the gameplay music plays instead |

How it works: every time a scene loads, `GameAudio.OnSceneLoaded` picks the slot for that scene and calls
`AudioService.PlayMusic`. If the same clip is already playing it is left alone, so the menu music carries on
without restarting as you move between the menu screens. Music keeps playing while the game is paused.

**The tracks now** (added 22 Oct 2026, chosen by the developer; all CC0 by MintoDog on OpenGameArt, from the "For
Puzzle Game" collection, so they sound like one set; no credit required):

| Slot | File (`Audio/Music/`) | Length | Source |
|---|---|---|---|
| menuMusic | `cozy_puzzle_title_bpm95.ogg` | 60.6 s | https://opengameart.org/content/cozy-puzzle-title |
| gameplayMusic | `cozy_puzzle_in-game_2_bpm90.ogg` | 128.0 s | https://opengameart.org/content/cozy-puzzle-in-game-2 |
| challengeMusic | `sci-fi_puzzle_in-game_1_bpm138.ogg` | 139.1 s | https://opengameart.org/content/sci-fi-puzzle-in-game-1 |

All three are imported with **Load Type** *Streaming* and *Vorbis* compression.

**How to add or swap background music:**
1. Get a music file you are allowed to use (see "Where to find free sounds" below) and put it in
   `Assets/_Project/Audio/Music/` (make the folder: right-click `Audio` → Create → Folder).
2. Select the file. In the Inspector set **Load Type** to *Streaming* (music is long, so Unity reads it bit by bit
   instead of holding it all in memory), keep **Compression Format** *Vorbis*, and press **Apply**.
3. Select `Data/Config/AudioConfig.asset` and drag the file onto **Menu Music**, **Gameplay Music** and/or
   **Challenge Music**. You can use the same file in several slots.
4. Press Play in `MainMenu`, then go into a level and back, to hear each track start and stop.

The music **loops** (the music AudioSource has *Loop* ticked), so choose a track made to loop, or one where a
restart isn't noticeable. In the web build, browsers only allow sound after the player's first click or tap, so
the menu music starts then.

**Changing the volume.** There are two layers:
1. **The mix (developer).** Open `Assets/_Project/Resources/Systems.prefab` and select the `Systems` object. It has
   two **Audio Source** components: the one with **Loop** ticked is the music (Volume 0.6), the other is the sound
   effects (Volume 1). Change **Volume** (0 to 1) and save the prefab. This sets how loud music is compared with the
   effects.
2. **The player's volume (since v1.4).** The Music and Sound effects sliders (Settings screen, and the pause menu's
   settings card) multiply that mix: at 50 % the music plays at 0.6 × 0.5 = 0.3. At 0 % the effects aren't played
   at all.

There is no volume per slot: if one sound is much louder than the rest, lower it in the file itself (for example
Audacity → Effect → Normalize), or pick another clip.

**Where to find free sounds and music:**
- **Kenney** (kenney.nl): CC0, no credit needed. All the current effects come from here.
- **OpenGameArt.org**: filter the licence to **CC0** for music loops that need no credit.
- **Freesound.org**: filter the licence to **Creative Commons 0**; mostly effects, some loops.
- Music marked **CC BY** (for example Kevin MacLeod's on incompetech.com) is fine too, but needs a credit (title,
  author, licence) wherever the game is shared.

Whatever you use, write the file name, source link, author and licence in `DEVELOPMENT_LOG.md` §A8, as for the
photos.

**Want a different track for each screen** (for example calm music in the Recycling Guide only)? That needs one
more slot per screen in `AudioConfig` and one line in `GameAudio.OnSceneLoaded`; ask for it as a change.

| Check | Status |
|---|---|
| The sound-effects AudioSource plays on a correct drop | ✅ 17 Oct 2026 |
| Every button has `UiClickSound` (34 in 7 scenes and the prefabs) | ✅ 18 Oct 2026 (checked by script) |
| The new messages fire in play: item appears, countdown steps, click, streak 2–5, item warning, level complete | ✅ 18 Oct 2026 (logged in Play Mode) |
| Each sound fits its moment (heard by a person) | ⚠️ |
| Clock low, time up, pick up, guide, achievement, new record, Recycling Guide card sounds in Play Mode | ⚠️ (not yet triggered in Play Mode) |
| Each scene plays its own track (menu, Gameplay, Challenge); the menu track carries on between menu screens | ✅ 22 Oct 2026 (clip and play position read back in Play Mode) |
| The music tracks fit the game (heard by a person) | ⚠️ |
| The results reveal publishes its sound messages (3 stars, new best, rank up, in order) | ✅ 25 Oct 2026 (counted in Play Mode) |
| The five sounds added on 25 Oct fit their moments (heard by a person) | ⚠️ |

### 3.6 References (Inspector safety check)

`References.AllAssigned(owner, (name, value), …)` logs every empty Inspector slot by name and returns
false. Installers call it first and stop if anything is missing. This gives a clear message instead of a
`NullReferenceException` later.

### 3.7 Localization (Malay and English)

| Script | Role |
|---|---|
| `StringTable` (ScriptableObject) | One language's text: a list of key → value. Assets: `Data/Localization/StringTable_ms.asset`, `StringTable_en.asset` (156 entries each) |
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

### 3.8 Animation helpers: easing, UiTween and pop-up panels (D37)

v1.4 makes the interface feel smoother for adult players (decision D37, aimed at **Attention** in the ARCS model):
short animations (0.15–0.35 s) with easing, never slow or childish. Everything uses three small pieces.

**`Ease`** (Core, `Scripts/Core/Motion/Ease.cs`): easing curves (section 2). `Linear`, `OutQuad`, `OutCubic`
(fast start, soft stop), `InCubic` (slow start, for things leaving) and `OutBack` (overshoots about 10 %, then
settles: a springy pop). It lives in Core because `SceneLoader` (Core) needs it and Core can't see game code.

**`UiTween`** (Common): coroutine animations. Since v1.4 they all go through one routine:

| Method | What it does | Clock |
|---|---|---|
| `Run(duration, unscaled, ease, apply)` | The general tween: every frame it calls `apply` with the eased progress (0 → 1); it always ends with `apply(1)`. A duration of 0, or Reduce animations, jumps to the end | either |
| `CountUp(label, format, from, to, duration, unscaled)` | Counts a number in a label, e.g. "Skor: {0}" from 40 to 50 (`OutCubic`) | either |
| `Fade(group, to, duration, unscaled)` | A CanvasGroup's alpha from its current value | either |
| `ScaleTo(target, to, duration, unscaled)` | Size from the current one | either |
| `Scale`, `Move`, `MoveAndScale`, `Shake`, `PulseAlpha` | The older tweens (bins, items, countdown, streak, guide glow), unchanged in behaviour; with Reduce animations `PulseAlpha` holds the brightest value | game time |
| `MoveUnscaled` | The achievement toast's slide | real time |

**Which clock?** Gameplay animations (items, bins, countdown, HUD) use **game time**, so they freeze when the game
is paused. Menus, pop-up panels, the scene fade and the toast use **real time** (`unscaled: true`), so they still
move in the pause menu, where `Time.timeScale` is 0.

**`PopupPanel`** (Common, `Scripts/Features/Common/PopupPanel.cs`): opens and closes a pop-up panel.
- `Show()`: switches the panel on, then over 0.25 s (real time) the whole panel fades in (its `CanvasGroup` alpha
  0 → 1) while the `card` grows from 90 % to full size with `OutBack`. It can be clicked straight away.
- `Hide()`: stops blocking clicks **at once**, fades out and shrinks back to 90 % with `InCubic` (0.15 s), then
  switches the panel off. A panel that was never opened, or is already off, closes instantly (so a panel left
  switched on in the scene doesn't flash at the start).
- `PopupPanel.SetOpen(panel, open)`: what the views call. It animates if the object has a `PopupPanel`, and
  otherwise simply switches it on or off.
- **Inspector:** `card` (the white card inside the panel), `showSeconds` 0.25, `hideSeconds` 0.15, `startScale` 0.9.
  Needs a `CanvasGroup` on the same object (added automatically).

| Panel | Where | Opened by |
|---|---|---|
| Mode choice | `MainMenu`: `MainMenuCanvas/ModePanel` | `MainMenuView.ShowModeChoice` |
| Pause | `UI_PausePanel.prefab` (Gameplay, Challenge); its settings card swaps in with a small grow (`PauseView.ShowSettings`) | `PauseView.Show` / `Hide` |
| Results | `UI_ResultsPanel.prefab` (Gameplay, Challenge) | `ResultsView.Show` / `Hide` |
| Reset confirmation | `Settings`: `SettingsCanvas/ConfirmPanel` | `SettingsView.ShowConfirm` |

**To give a new panel the animation:** select its root object (the one with the dark layer), Add Component →
`PopupPanel`, drag its card into **Card**, and open or close it with `PopupPanel.SetOpen(panel, true/false)`.

**Limitation:** the panel's dark layer fades together with the card; there is no separate timing for the two.

**The rest of the v1.4 animations (step 6, 25 Oct 2026).**

| What | Where | Clock | How |
|---|---|---|---|
| Button press | every button (`HoverFeedback`) | real | squashes to `pressScale` (0.95) in `seconds` (0.1); on release springs back with `OutBack` in `releaseSeconds` (0.22). `Pulse()` adds one grow-and-settle (`pulseAmount` 0.06, `pulseSeconds` 0.6) on top, so one component owns the button's size |
| Menu idle motion | `MainMenuCanvas` (`MenuIdleMotion`) | real | title floats `titleFloatPixels` (6) every `titleFloatSeconds` (4); one of the four `BinsDecor` bins wiggles (`wiggleDegrees` 6, `wiggleSeconds` 0.6) after a random 3–5 s; `playButton.Pulse()` every `pulseEverySeconds` (4) until Play is pressed |
| Countdown | `CountdownView` | game | each step: scale `punchScale` (1.4) → 1 in `punchSeconds` (0.25, `OutBack`); "3", "2", "1" fade out after `fadeFrom` (60 %) of their 0.7 s |
| Score | `HudView.ShowScore(score, format)` | game | counts up over `scoreCountSeconds` (0.3); a lower score (new level or run) shows at once |
| Lives lost (Challenge) | `HudView.ShowLifeLost()` (called by `ChallengeController`) | game | the lives label turns `lifeLostColor` and shakes (10 px, 0.35 s), then fades back to its colour (0.3 s) |
| Clock, last 10 s | `HudView.ShowTime` | game | each new second while red: scale `timerPulseScale` (1.18) → 1 in 0.3 s |
| Results reveal | `ResultsView` | real | see section 5.12 |
| List stagger | `ListStagger` on `Rows` (Achievements, Leaderboard) and `Cards` (Recycling Guide) | real | after one frame (the installer has filled the list and the layout has placed it), each item fades from 0 to its own alpha and slides up 24 px, `delayBetween` (0.03 s) after the one before, in `itemSeconds` (0.25). Needs a `CanvasGroup` on the container; adds one to each item if missing |
| Guide detail | `RecyclingGuideView.detailGroup` (`Detail/Content`) | real | fades from 0 to 1 in `detailFadeSeconds` (0.2) on every pick |

**Reduce animations (D37, the developer's choice).** Settings → "Kurangkan animasi" (section 9). The setting lives in
`MotionSettingsService` (Core, on the Systems prefab, interface `IMotionSettings`, PlayerPrefs `settings.reduceMotion`,
kept by Reset like the language). `MotionPreference.Reduced` is a one-line read of it, and `UiTween.Reduced` passes it
on. When it is on:
- `UiTween.Run` (and so every tween built on it, `PopupPanel` included) jumps straight to its end; `PulseAlpha` holds
  still; the scene change is a cut (section 3.4);
- `HoverFeedback` keeps buttons at their size (the tooltip still shows), `MenuIdleMotion` stays still, `ListStagger`
  does nothing, and the results card opens at its end state with no reveal sounds;
- **information still shows**: the points over a bin still appear (they rise only when animations are on), the lives
  still turn red for the same time, the clock still turns red, the item's warning blink is unchanged;
- **gameplay timings don't change**: item lifetimes, the blink, the 1.3 s before the results.

Why `UiTween` reads a service: views shouldn't each be handed the setting, and `UiTween` only changes how things look.
`UNITY_ARCHITECTURE.md` §13 lists it next to `LocalizedText` as the allowed exception.

| Check | Status |
|---|---|
| `Ease` curves start at 0, end at 1; `OutBack` overshoots a little | 🧪 |
| Mode choice, pause card, results card and reset confirmation: open at alpha 0 and 90 %, settle at alpha 1 and full size; on closing, clicks pass through at once and the panel switches off | ✅ 22 Oct 2026 (values read back in Play Mode; the pause card while the game was paused) |
| The animations seen by eye (smoothness, timing) | ⚠️ (checked through values and still screenshots only) |
| Challenge's end card and pause card | ⚠️ (same prefabs as the levels, not checked separately) |
| Press 0.95 and spring-back (peak 1.093); menu idle motion (title 284–296, Play 1.06, a bin 5.3°); countdown punch and fade; score count-up; clock pulse; lives flash and shake; list stagger (locked rows keep 0.60); Guide detail fade | ✅ 25 Oct 2026 (values read in Play Mode) |
| Reduce animations: still menu and buttons, a cut, instant list and results card; the "+10" over a bin stays at y 175 (rises to 205 with it off) | ✅ 25 Oct 2026 (values read in Play Mode) |
| The step 6 animations watched by eye, and on a phone | ⚠️ |

---

## 4. Game data (ScriptableObjects)

All in `Assets/_Project/Data/`. Change these in the Inspector; no code changes needed.

| Asset | Class | Holds |
|---|---|---|
| `Items/Item_<id>.asset` (36) | `WasteItemData` | `id` (used for text keys), `icon` (the photo, section 5.11; empty = placeholder), `category`, `isTricky` |
| `Levels/Level_1..3.asset` | `LevelData` | level number, bins in play, items, time limit, **items at once, item lifetime, gap between items**, setting key, background picture, fact key and source |
| `Config/WasteItemCatalog.asset` | `WasteItemCatalog` | all 36 items in level order (Recycling Guide order; Challenge pool) |
| `Config/ScoringConfig.asset` | `ScoringConfig` | points by attempt `{10, 5, 2}` (the last repeats), stars at 90 / 70 / 50 % first-try accuracy, time bonus 1 per second |
| `Config/ChallengeConfig.asset` | `ChallengeConfig` | 60 s start, +2 s and +10 points per first-try sort, 3 lives; difficulty: 2 → 5 items at once, 9 → 4 s lifetime, a step every 5 sorts (−0.5 s), 0.7 s gap; facts `fact.level1..3`; since v1.4 the combo (after 5 first-try sorts in a row, +15) and golden items (after 5 sorts, 1 in 12, × 2 points, +3 s) (section 6.9) |
| `Config/CategoryCatalog.asset` | `CategoryCatalog` | the colour of each bin |
| `Config/AchievementCatalog.asset` | `AchievementCatalog` | the 10 achievement ids in display order |
| `Config/AudioConfig.asset` | `AudioConfig` | every sound: 3 music slots and 19 sound-effect slots (section 3.5) |
| `Config/RankConfig.asset` | `RankConfig` | the rank titles (D38): Rookie from 0 stars, Smart Sorter from 3, Expert from 6, Waste Warrior at 9; most stars 9 (section 5.18) |
| `Localization/StringTable_ms/en.asset` | `StringTable` | all visible text |

**Current levels**

| Level | Setting (key) | Bins | Items | Tricky | Time | At once | Lifetime | Gap | Background |
|---|---|---|---|---|---|---|---|---|---|
| 1 | Kampus universiti (`setting.campus`) | Paper, Plastic & Metal | 6 | 0 | 45 s | 2 | 10 s | 0.8 s | `BG_Campus.jpg` |
| 2 | Dapur rumah (`setting.kitchen`) | + Glass | 12 | 3 | 60 s | 3 | 8 s | 0.7 s | `BG_Kitchen.jpg` |
| 3 | Gotong-royong (`setting.gotongRoyong`) | all four | 18 | 7 | 80 s | 4 | 6 s | 0.6 s | `BG_GotongRoyong.jpg` |

The full item list per level is in `DEVELOPMENT_LOG.md` §A7.

**Rules the tests enforce** (`ContentTests`): the right counts of items, bins and seconds per level, the items
at once and lifetimes above (a lifetime must be longer than the 2-second warning), every item has a picture,
every item in exactly one level, every item's bin present in its level, the catalog in level order, and every
key present in both languages. If you change a level on purpose, update `ContentTests` too.

---

## 5. Level gameplay

Scene `Gameplay`. Folder `Scripts/Features/Gameplay/`. Rebuilt on 17 Oct 2026 around items that appear and
disappear (decisions D27–D32).

### 5.1 Purpose

The core loop of the game. After a "3, 2, 1, Mula!" countdown, waste items pop up at random places on the
screen, a few at a time. The player drags each one into a bin before it disappears. A wrong bin sends the item
back to where it was, to try again while it lasts. An item left too long blinks red, then flies into its
correct bin and is **missed**. A level ends when every item has been sorted or missed. Three levels in a row,
each harder than the last (more items at once, shorter lifetimes), with a clock, a time bonus, stars, a
contamination rate and a fact.

### 5.2 Scripts

| Script | Layer | Responsibility |
|---|---|---|
| `GameplayInstaller` | Installer | Builds everything in `Start()`; calls `LevelFlowController.Tick` from `Update()`; disposes in `OnDestroy()` |
| `LevelFlowController` | Controller | Sets up each level, plays the countdown, ticks the clock and the items while the level runs, opens the results, moves to the next level or the menu |
| `SortingController` | Controller | A level's rules on top of the items on screen: drop → `LevelModel.Sort` → feedback; time out → miss; finishes the level |
| `ItemFieldPresenter` | Controller | Shows an `ItemField` on screen, for the levels **and** Challenge mode: creates a card for each item, remembers which card is which item, reports drops and misses, plays the results (into the bin, back home, or the miss animation). It holds no rules |
| `TimerController` | Controller | Ticks the `LevelTimer` and updates the HUD clock |
| `ScoreController` | Controller | Keeps the HUD score in step with `ScoreModel` |
| `PauseController` | Controller | Pause / Resume / Menu |
| `LevelModel` | Model | One level's rules and state: the shuffled order items appear in, points per attempt, the guide rule, missed items, accuracy, contamination |
| `ItemField` | Model | The items on screen: spawns one when there is room, counts down each item's life, reports the ones that run out |
| `FieldItem` | Model | One item on screen: which item, time left, wrong drops so far, whether it is being dragged |
| `SpawnPositions` | Model (static) | Picks a random free spot for a new item |
| `StreakCounter` | Model | First-try sorts in a row, for the streak message |
| `LevelTimer` | Model | The countdown clock and time bonus |
| `ScoreModel` | Model | The level's items score; raises `Changed` |
| `SortResult` | Model | The outcome of one drop |
| `LevelResult` | Model | Everything the results screen and achievements need, including missed items |
| `StarRating`, `Contamination`, `GuideMessage` | Model (static) | Stars from accuracy; wrong ÷ all drops; the guide sentence |
| `DraggableItemView` | View | One item card: drag, hover / tap name bubble, warning blink, the animations |
| `ItemLayerView` | View | The area items appear in; creates the cards; says where they may go |
| `BinView` | View | A bin: reports drops, shows "+10" / "Salah" / "Terlepas!" above itself with a bounce or shake |
| `Bins` | View helper | Gives every bin its name and colour |
| `HudView` | View | Score, level, setting name, clock, time-up message, pause button |
| `HintView` | View | The guide banner |
| `StreakView` | View | "x3 berturut-turut!" for a moment |
| `CountdownView` | View | The big "3, 2, 1, Mula!" |
| `ResultsView` (+ `ResultsDisplay`) | View | The results card |
| `PauseView` | View | The pause card |
| `SceneryView` | View | The level's background photo |
| `GameplayEvents.cs` | Events | `PlayStarted`, `ItemSorted`, `ItemMissed`, `CountdownTicked`, `LevelCompleted` |

`FeedbackView` and `UI_FeedbackPopup.prefab` (the old full-screen "Betul!" / "Salah" popup) still exist but are
**no longer used** by any scene (D30). They can be archived.

### 5.3 Execution flow

```
Main menu → Main → Kembara → SceneLoader.Load("Gameplay")
GameplayInstaller.Start()
  ├─ checks every Inspector slot (References.AllAssigned)
  ├─ new ScoreModel, TimerController, ItemFieldPresenter, SortingController, LevelFlowController, PauseController
  └─ flow.Begin()
       ├─ EventBus: PlayStarted
       └─ StartLevel(0)
            ├─ hide results; show only this level's bins; HUD "Tahap 1" and "Kampus universiti"; background photo
            ├─ TimerController.Begin(new LevelTimer(45))          (the clock shows 0:45 but doesn't move yet)
            └─ CountdownView.Play("3", "2", "1", "Mula!")          (0.7 s each; each step → EventBus: CountdownTicked)
                 └─ when it ends: SortingController.Begin(new LevelModel(...)), playing = true

Every frame: GameplayInstaller.Update → LevelFlowController.Tick(Time.deltaTime)
  └─ only while playing: TimerController.Tick, then SortingController.Tick
        ├─ ItemField.Tick: count down every item not being dragged
        │    ├─ an item reaches 0 → removed → Expired → presenter → SortingController.OnMissed
        │    └─ room on screen and the gap has passed → LevelModel.TakeNext() → Spawned
        │         → presenter makes a card at a random free spot, with the item's photo and name
        └─ ItemFieldPresenter.Tick: items with 2 s or less left blink red

Player drops a card on a bin
  BinView.OnDrop → ItemDropped(bin, card) → presenter finds the FieldItem → SortingController.OnDropped
    ├─ LevelModel.Sort(item, bin.Category) → SortResult
    ├─ EventBus: ItemSorted (achievements, Recycling Guide and audio react)
    ├─ correct: item leaves the field, card shrinks into the bin, bin bounces with "+10", streak +1
    │           ("x2 berturut-turut!" from 2 in a row)
    └─ wrong:   card glides back to its spot (its time keeps running), bin shakes with "Salah",
                streak reset; on the mistake that leaves only the right bin: guide banner + that bin glows

An item runs out → SortingController.OnMissed
  ├─ LevelModel.Miss, streak reset, EventBus: ItemMissed (sound, achievements)
  └─ the card stops blinking, shows "Sepatutnya: Kertas" in its bubble for 0.6 s, flies into the right bin
     (0.5 s), and that bin shows "Terlepas!"

Every item sorted or missed → field stopped, clock stopped (AllItemsDone)
  1.3 s later (so the last animation finishes) → LevelFinished → LevelFlowController.OnLevelFinished
    ├─ LevelResult.Create(...)
    ├─ EventBus: LevelCompleted
    └─ ResultsView.Show(...)  → "Tahap Seterusnya" → StartLevel(next)   or "Selesai" after Level 3 → menu
                                "Ulang Tahap" → StartLevel(same level) (D34)
```

### 5.4 Items on screen (`ItemField`, `FieldItem`, `SpawnPositions`, `ItemLayerView`)

**`ItemField`** is plain C# (no GameObjects), so all its rules are unit tested. It is created for each level with
four things: a function that hands out the next item (`LevelModel.TakeNext`, which returns `null` when every item
has appeared), the maximum on screen, the lifetime and the gap between two items appearing.

`Tick(seconds)`, called every frame while the level runs:
1. For every item **not being dragged**: `TimeLeft -= seconds`. At 0 the item is removed and `Expired` is raised.
   A held item can't disappear, so the player is never robbed mid-drag.
2. If there is room (`Active.Count < MaxOnScreen`), more items are left and the gap (`SpawnDelaySeconds`) has
   passed since the last item appeared or left: take the next item and raise `Spawned`.

`Remove(item)` (a correct sort) frees the place; the next item still waits for the gap, so items don't pop up
the instant one leaves. `Stop()` freezes everything at the end. `MaxOnScreen` and `LifetimeSeconds` can be
changed during play; new items use the new values (Challenge mode uses this).

**`FieldItem`**: `Data` (the `WasteItemData`), `LifetimeSeconds`, `TimeLeft`, `WrongAttempts` (for the points and
the guide; a wrong drop no longer belongs to "the current item", because there are several), `Held`.
`IsAboutToVanish(2)` is true in the last 2 seconds. Its setters are `internal`, so only code inside the game's
assembly (the models) can change them.

**Where an item appears.** `ItemLayerView` (object `PlayArea/ItemLayer`) is a rectangle stretched over the play
area: 60 px from the left and right, 240 px from the bottom (above the bins) and 210 px from the top (below the
HUD). `SpawnArea` is that rectangle shrunk by half a card (95 px), so a whole card always fits. `Blocked` lists
the `keepClear` rectangles (the hint banner) in the layer's coordinates, grown by half a card. `SpawnPositions.Pick`
tries up to 40 random points: it skips blocked ones and returns the first point at least 230 px from every card
already on screen. If none is far enough (a crowded screen), it returns the free point farthest from the others.

**Level settings** (`LevelData`, also checked by `ContentTests`):

| Level | Items | At once | Lifetime | Gap |
|---|---|---|---|---|
| 1 | 6 | 2 | 10 s | 0.8 s |
| 2 | 12 | 3 | 8 s | 0.7 s |
| 3 | 18 | 4 | 6 s | 0.6 s |

### 5.5 The item card (`DraggableItemView`, `UI_ItemCard.prefab`)

```
UI_ItemCard (190 × 190; invisible Image that catches the pointer; CanvasGroup; DraggableItemView)
  Body   (CanvasGroup: blinks)  → Frame (rounded square, dark blue / red), Face (white), Icon (the photo, 164 × 164)
  Bubble (CanvasGroup, alpha 0; HorizontalLayoutGroup + ContentSizeFitter: grows to fit its text)
    → Name (white, bold, 24 pt, one line)
```

- `SetHome(position)` / `Show(name, photo)`: places the card, sets the name and photo (or the placeholder icon if the
  item has none), and pops it in.
- **Name bubble (D31).** `Update` fades the bubble in (0.15 s) while the pointer is over the card, while it is
  dragged, or for 1.5 s after a tap (`OnPointerClick`; phones have no hover). The card body also grows to 108 % on
  hover. Both use **unscaled** time. The bubble sizes itself to the text, so long names and notes stay at 24 pt.
- **Warning (D27).** `SetWarning(true)` (from the presenter, for the last 2 s): the frame turns red and the body's
  alpha pulses between 0.4 and 1 (`Mathf.Cos(Time.time * 12)`). It uses game time, so it freezes while paused.
- **Drag.** `OnBeginDrag`: turns off its own `blocksRaycasts` (so the bin under the pointer receives the drop),
  grows to 110 %, moves to the front (`SetAsLastSibling`) and raises `DragStarted` (the presenter marks the item
  as held). `OnDrag` moves by `eventData.delta / canvas.scaleFactor`. `OnEndDrag` turns raycasts back on, glides
  home if nobody handled the drop, and raises `DragEnded`.
- **Golden (Challenge, D40).** `SetGolden(true)` (from `ItemFieldPresenter.MarkGolden`): the frame turns gold, the
  `Glow` behind the card appears and its alpha pulses (0.55–1, game time), and the four `Sparkle` stars burst out once
  (grow, drift outwards and fade over 0.5 s). In the last 2 s the red warning frame still wins.
- **Results.** `ReturnHome()` (glide back, 0.2 s), `AcceptInto(bin)` (shrink into the bin, 0.25 s),
  `VanishInto(bin, note)` (missed: hold 0.6 s showing the note, then fly into the bin over 0.5 s while the bubble
  fades), `FadeOut()` (shrink away where it is; end of a Challenge run). Each hides the card at the end and calls
  back; the presenter then destroys it.

> **Why the drop is "handled" before the drag ends:** Unity calls the bin's `OnDrop` *before* the card's
> `OnEndDrag`. So by the time `OnEndDrag` runs, the controller has already called `ReturnHome` or `AcceptInto`,
> which set `dropHandled`, and the card doesn't glide home twice.

### 5.6 Feedback at the bins (`BinView`) (D30)

There is no full-screen popup any more, so play never stops. `ShowFeedback(text, kind)`:
- floats the bin's `Float` label up 90 px over 0.9 s and fades it: green for `Correct` ("+10", "+5", "+2"), red for
  `Wrong` ("Salah", or in Challenge "Nyawa tinggal: 2"), grey for `Missed` ("Terlepas!");
- bounces the can (115 % → 100 %) for a correct drop, or shakes it for a wrong one;
- since v1.4 the controller also updates the bin's **contamination meter** in the same frame (section 5.9, D39).

`OnDrop` raises `ItemDropped(this, card)`; it never judges. While something is dragged over it, the bin grows to
108 %. `SetHighlighted(true)` pulses the yellow `Highlight` behind it (the guide).

The **guide banner** (`PlayArea/HintBanner`) now sits on the right (centre 620, 200; 560 × 260) and is listed in
the item layer's `keepClear`, so items never appear under it.

### 5.7 Rules: retry, points, guide, misses, stars (`LevelModel`, `ScoringConfig`, `StarRating`)

- **Order:** the level's items are shuffled (Fisher–Yates, `System.Random`); `TakeNext()` hands them out in that
  order.
- **Retry:** a wrong drop sends that item back; it can be tried again while it lasts (D1).
- **Points by attempt** (per item): 1st try +10, 2nd +5, any later +2; a wrong drop gives 0.
- **Guide** (D7a): shown on the mistake that leaves only that item's correct bin untried:
  `item.WrongAttempts >= max(1, binCount − 1)`. Level 1 on the 1st mistake, Level 2 on the 2nd, Level 3 on the 3rd.
  It is cleared when that item is sorted or missed.
- **Missed** (D27): an item that runs out gives 0 points, counts in `MissedCount`, and was never right first time,
  so it lowers the stars like a mistake. It is **not** a drop, so it doesn't change the contamination rate.
- **The level is complete** when `SortedCount + MissedCount` reaches the number of items.
- **Stars** from first-try accuracy (items right first time ÷ all items): ≥ 90 % = 3, ≥ 70 % = 2, ≥ 50 % = 1.
  Time never affects stars.
- **Streak** (D32, display only): `StreakCounter` counts first-try sorts in a row; a wrong drop, a later-try sort
  or a miss restarts it. From 2 in a row, `StreakView` shows "x2 berturut-turut!" for about 1.5 s. It never
  changes the points.
- `GuideShown` (any guide this level) and `AllFirstTry` feed the achievements.

### 5.8 Countdown, timer and time bonus (`CountdownView`, `LevelTimer`, `TimerController`)

- **3-2-1 (D32).** Before each level, `CountdownView.Play` shows "3", "2", "1", "Mula!" (0.7 s each, big teal text
  that punches in from 140 % and, for the numbers, fades out towards the end of its step; D37). The clock and the
  items wait until it ends. It counts game time, so pausing during the countdown pauses it (✅ 25 Oct 2026). Each step raises `Stepped`, which `LevelFlowController`
  turns into `EventBus<CountdownTicked>` for the beep (and a different sound for "Mula!").
- **Clock.** Counts down from the level's limit (45 / 60 / 80 s). Reaching 0 raises `TimeRanOut` once and the HUD
  shows "Masa tamat, teruskan!": the level carries on (items keep coming), with no bonus (D28).
- **Stop.** The clock freezes the moment every item has been sorted or missed.
- **Time bonus** = full seconds left × 1 point (0 after time-up).
- The clock shows `m:ss`, rounded up, and turns red in the last 10 seconds; since v1.4 it also pulses once a
  second while red (`HudView.ShowTime`, D37). The score on the HUD counts up to each new value (0.3 s).

### 5.9 Contamination rate (M1)

- `WrongDropCount` counts drops into a wrong bin; `DropCount` = correct sorts + wrong drops. Missed items and drops
  that miss every bin are **not** counted.
- `Contamination.Rate(wrong, total)` = wrong ÷ total (0 if nothing was dropped); `Percent` rounds it, halves up.
- The results card shows "Kadar pencemaran: 14% (1 daripada 7 masukan ke tong yang salah)" and a short note.

**Contamination meter on each bin (v1.4, D39; ARCS: Relevance).** The results card's rate is for the whole level;
the meters make it visible **during play, bin by bin**, so the player sees which bin they are spoiling.

- **Value** = wrong drops into this bin ÷ all drops into this bin. A wrong drop counts against the bin it went
  into (the bin it would contaminate), not the item's own bin. A correct drop lowers the rate. Missed items are not
  drops.
- **Model:** `BinContamination` (`Gameplay/Model/BinContamination.cs`): `Record(bin, wrong)`, `Drops`, `WrongDrops`,
  `HasDrops`, `Rate` and `Percent`, reusing `Contamination.Rate` / `Percent`. `LevelModel.PerBin` and
  `ChallengeModel.PerBin` each own one and record inside `Sort`; a new level, retry, restart or Challenge run creates
  a new model, so the counts start at 0.
- **Flow:** `SortingController.OnDropped` (and `ChallengeController.OnDropped`) → `model.Sort` → `bin.ShowContamination(
  PerBin.Rate(bin), "33%")`, in the same frame as the bounce or shake. `LevelFlowController.StartLevel` and
  `ChallengeController.Begin` call `HideMeter()` on every bin.
- **View:** `BinView.ShowContamination(rate, text)`: the meter appears (it is hidden until the first drop into that bin),
  the `Fill` bar slides to the new width over 0.2 s of **game time** (`Ease.OutCubic`, so it freezes on pause) and its
  colour goes from green (0 %) to red (100 %); the label shows the percentage (`bin.contamination`, "{0}%").
  `HideMeter()` hides and empties it.
- **Where it sits:** a small white pill (200 × 40) on the can **just above the name tag**, under the lid. The update
  suggested under the name tag, but the bins' lower quarter is off-screen (D26): under the tag only about 36 px of can
  is visible, too close to the screen edge on a phone. Above the tag it stays readable (about 115–155 px above the
  bottom edge at 1080 px).
- **Design decisions:** shown per bin and only after its first drop, so a clean bin doesn't nag; the results card's
  overall rate is unchanged.
- **Limitation:** the label is 26 pt on a 1080-px-high layout, so on a small phone it is small (the alpha test on the
  Galaxy S25 will tell). When the final bin art arrives (the developer's 3D bins), the meter may need moving.

| Check | Status |
|---|---|
| Per-bin counts, rates, the bin a wrong drop counts against, misses ignored, a new level starts clean (levels and Challenge) | 🧪 |
| Level 1: a paper item dropped into Plastic & Metal, then into Paper → Plastic & Metal shows 100 % (full red bar), Paper 0 % (empty green bar); the other bins stay hidden | ✅ 24 Oct 2026 |
| Challenge: the same with a banana peel (Paper 100 %, General Waste 0 %); the bar reaches full width 0.2 s later | ✅ 24 Oct 2026 |
| Pause → Restart hides every meter (Challenge and Level 1) | ✅ 24 Oct 2026 |
| Readable on a real phone in landscape | ⚠️ (step 7, Galaxy S25) |

### 5.10 Real-life settings (M4)

- `LevelData` has `settingKey` (the place name) and `background` (a Sprite). `LevelFlowController.StartLevel`
  calls `hud.ShowSetting(...)` and `scenery.Show(background)`.
- **`SceneryView`** (`GameplayCanvas/Scenery`, with a `RectMask2D`): `Picture` has an `AspectRatioFitter` in
  **Envelope Parent** mode (fills the screen without stretching; the mask crops the overflow); `Tint` is a 45 %
  white layer so the bins and cards stay readable. With no sprite, both are hidden.
- The photos are CC0 placeholders (sources in `DEVELOPMENT_LOG.md` §A8).

### 5.11 Item pictures

Each `WasteItemData.icon` is a photo in `Art/Placeholder/Items/Item_<id>.jpg` (36 files): free-licence photos from
Wikimedia Commons (public domain, CC0, CC BY or CC BY-SA), cropped square, at most 512 px, imported as Sprites
(no mipmaps, max size 512). They are **placeholders** until the AI art (D19, D33); sources, authors and licences
are in `DEVELOPMENT_LOG.md` §A8. CC BY and CC BY-SA photos need a credit wherever the game is shared. To change a
picture, import a new Sprite and drag it into the item's `icon` field. `ContentTests.EveryItem_HasAPicture`
fails if any item has none.

### 5.12 Results and the next level

`LevelResult.Create` collects: items score, time bonus, total, stars, all-first-try, guide shown, time left and
limit, wrong drops, all drops and **missed items**. `ResultsView.Show(ResultsDisplay)` fills the card, including
the line "Terlepas: 2" and, since v1.4, the level's best ("Terbaik: 166") with the "Rekod baharu!" and
"Naik pangkat!" badges (section 5.18). After Level 3, Next says "Selesai" (Finish) and the Menu button is hidden.
Since v1.4 the Level 3 result also marks Journey as finished on the device, and Selesai opens the nickname pop-up
before the main menu (section 6.10).

**Card layout (top to bottom):** title; items score, time bonus, **total**, best, missed, contamination and its note;
the stars, with the "Rekod baharu!" badge on their left and the "Naik pangkat!" badge on their right; the fact; the
buttons **Menu, Ulang Tahap, Tahap Seterusnya** (v1.4, the developer's request: the forward button sits on the
right, where players expect it; D43). The card is 1100 × 1000 with no spare room: a longer line needs another
moved.

**The recycling fact (D14, D36).** Each level's `LevelData` has a `factKey` (`fact.level1`, `fact.level2`,
`fact.level3`) and a `factSource` (the citation, kept for the report and never shown in the game).
`LevelFlowController.OnLevelFinished` puts `text.Get(level.Data.FactKey)` on the card. Challenge mode's end screen
picks one of the same three keys at random (`ChallengeConfig` facts), so a changed fact shows up there too. The
facts and their sources must match the report; the current ones are listed in `DEVELOPMENT_LOG.md` §A7.

The fact line is `Card/FactPanel/FactText`: 920 × 108 px, 28 pt, **no** auto-size (the text never shrinks), so
three lines fit. The longest fact, Level 2 in Malay, takes two lines (✅ 22 Oct 2026, both languages).

**How to change a fact:**
1. Select `Data/Localization/StringTable_ms.asset`, find the `fact.levelN` entry in its `entries` list and type the new
   Malay text. Do the same in `StringTable_en.asset` for the English text.
2. Select `Data/Levels/Level_N.asset` and type the new citation into **Fact Source** (for example `MIDA (2021)`).
3. Play the level to its results in both languages (Settings → language) and check the fact still fits in three
   lines. If it needs more, shorten it, or make `FactText` taller in `UI_ResultsPanel.prefab`.
4. Run the tests: `ContentTests` fails if a fact has no text in either language or no source.
5. Record the change in `DEVELOPMENT_LOG.md` (§A6 decision, §A7 facts table).

The card pops in (and out when the next level starts) through its `PopupPanel` (section 3.8).

**The reveal (v1.4, D37; real time).** After the card pops in, `ResultsView` shows it in order:
1. after `startDelaySeconds` (0.2) the total counts up from 0 over `countSeconds` (0.6), using `TotalValue` and
   `TotalFormat` from `ResultsDisplay` (Challenge: the score);
2. the three stars pop in one by one (`popSeconds` 0.3 with `OutBack`, `stepSeconds` 0.15 apart), raising
   `StarShown(lit)` for each;
3. the "Rekod baharu!" badge (`NewBestShown`), then "Naik pangkat!" (`RankUpShown`), when they apply;
4. the buttons fade in (`buttonsGroup`, the `CanvasGroup` on `Card/Buttons`, 0.2 s). Until then they can't be clicked.

`LevelFlowController` turns the three events into EventBus messages for their sounds (section 3.3). A **tap anywhere
on the panel** (not on a button: the buttons can't be clicked yet) calls `ResultsView.OnPointerClick`, which stops the
reveal and shows the end state at once. With Reduce animations the card opens at its end state. The whole reveal takes
about 1.5 s.

**Retry (D34).** Every level's results also have **Ulang Tahap** (Retry Level), between Menu and Next. It raises
`ResultsView.RetryClicked`; `LevelFlowController.OnRetryClicked` calls `StartLevel` with the same level, so the
level starts fresh: score 0, a full clock, the countdown, the items reshuffled. It is not a new play, so
`PlayStarted` is not published and "in one play" achievement counts carry on (section 8). Challenge mode hides
the button (`ShowRetryButton` is false), because its own Next button already says "Main Lagi" (Play Again).
The three buttons are 320 × 110 with 30 px between them (`Card/Buttons`, a `HorizontalLayoutGroup`, which places
them in their child order: Menu, Retry, Next); Retry is soft green so it stands apart from Next (yellow, the main
choice) and Menu (blue). In Challenge mode the row shows Menu, Main Lagi. The `Buttons` row is 1040 px
wide so all three (1020 px) fit inside it: a layout group only centres its children when they fit (section 2).

### 5.13 Pause

The HUD pause button → `PauseController`: `Time.timeScale = 0`, the pause card pops in (real time, section 3.8),
`PausedChanged(true)` pauses the timer. Since v1.4 (D42, the developer's request) the card has four buttons:
**Sambung** (Resume), **Mula Semula** (Restart), **Tetapan** (Settings) and **Menu**.

- **Restart:** `PauseController.OnRestartClicked` resumes (time back to 1, `PausedChanged(false)`) and raises
  `RestartRequested`. The installer connects it to `LevelFlowController.Restart` (levels) or `ChallengeController.Begin`
  (Challenge). `Restart` calls `SortingController.Abort` (stops the item field, removes every card, clears the guide
  and the streak, cancels a pending finish) and then `StartLevel` for the same level: score 0, full clock, countdown.
  Like Retry Level it is **not** a new play, so "in one play" achievements carry on. In Challenge it starts a fresh
  run (a new play), exactly like Main Lagi. There is no confirmation: the player has already paused, so it takes two
  deliberate taps.
- **Settings:** swaps the main card for the **settings card** (`SettingsCard`: title, the volume sliders from
  `UI_AudioSettings`, **Kembali**). The game stays paused. Language and Reset progress are only on the Settings screen,
  because switching language mid-level wouldn't refresh the text that code built (section 3.7).
 Because the items, the countdown, the blink and every tween use game time, everything on the field
freezes. The hover bubble and button hover use real time, so they still respond. Resume sets `timeScale` back to
1; Menu loads the main menu and leaves the game frozen under the scene fade (section 3.4). `Dispose()` always
restores `timeScale = 1` when the scene closes.

### 5.14 Required GameObjects and Inspector references (Gameplay scene)

| GameObject | Component | Inspector references |
|---|---|---|
| `GameplayInstaller` | `GameplayInstaller` | levels = Level_1, 2, 3; scoring = `ScoringConfig`; categories = `CategoryCatalog`; ranks = `RankConfig`; hud; scenery; itemLayer = `PlayArea/ItemLayer`; bins = 4 `BinView`s; hint = `PlayArea/HintBanner`; streak = `HUD/StreakLabel`; countdown = `GameplayCanvas/Countdown`; results; pause; pauseAudioSettings = `PausePanel/SettingsCard/AudioSettings`; nicknamePanel = `GameplayCanvas/NicknamePanel` (D41) |
| `GameplayCanvas/HUD` | `HudView` | scoreLabel, levelLabel, settingLabel, timerLabel, timeUpLabel, pauseButton; scoreCountSeconds 0.3, lifeLostColor red, lifeLostSeconds 0.35, timerPulseScale 1.18 |
| `GameplayCanvas/HUD/StreakLabel` | `StreakView` + `CanvasGroup` | label (orange, at 320, −150); showSeconds 1.1, fadeSeconds 0.3 |
| `GameplayCanvas/Scenery` | `SceneryView` (+ `RectMask2D`) | picture, fitter, tint |
| `PlayArea/Bins` | `HorizontalLayoutGroup` | anchored to the bottom edge at y = 68, 1500 × 320, so the bottom quarter of every can is off-screen (D26) |
| `PlayArea/Bins/Bin_Paper`, `_PlasticMetal`, `_Glass`, `_General` | `BinView` (from `UI_Bin.prefab`, 320 × 320) | category; body; label; highlight; hoverScale 1.08; floatLabel = `Float` (at 0, 175); colours; meter = `Meter` (CanvasGroup, at 0, 64, 200 × 40, alpha 0), meterFill = `Meter/Track/Fill` (pivot on the left; the track is 116 × 14), meterFillImage, meterLabel = `Meter/Label` (26 pt); meterCleanColor green, meterDirtyColor red; meterSeconds 0.2 |
| `PlayArea/HintBanner` | `HintView` (from `UI_HintBanner.prefab`) | messageLabel; at (620, 200), 560 × 260 |
| `PlayArea/ItemLayer` | `RectTransform` (stretched; left 60, right 60, bottom 240, top 210) + `ItemLayerView` | area = itself; itemPrefab = `UI_ItemCard`; keepClear = `HintBanner`; itemSize 190. Must be the **last** child of `PlayArea`, so cards are drawn above the bins and the banner |
| `GameplayCanvas/Countdown` | `CountdownView` + `CanvasGroup` | label (220 pt, teal); stepSeconds 0.7. Placed just before `ResultsPanel` |
| `GameplayCanvas/ResultsPanel` | `ResultsView`, `CanvasGroup`, `PopupPanel` card = `Card` (from `UI_ResultsPanel.prefab`) | title, itemsScore, timeBonus, total, bestLabel (`Card/BestLabel`), missedLabel, contamination, starsGroup, 3 stars, fact, next button and label, menu button, retryButton (`Card/Buttons/RetryButton`, label `LocalizedText` key `results.retry`); newBestBadge (`Card/NewBestBadge`, gold, label key `results.newBest`), rankUpBadge (`Card/RankUpBadge`, teal, 290 × 100) and rankUpLabel; buttonsGroup = `Card/Buttons` (`CanvasGroup`); startDelaySeconds 0.2, countSeconds 0.6, stepSeconds 0.15, popSeconds 0.3, buttonsFadeSeconds 0.2 |
| `GameplayCanvas/PausePanel` | `PauseView`, `CanvasGroup`, `PopupPanel` (from `UI_PausePanel.prefab`) | resume, restart, settings, menu (all on `Card`, 720 × 800); mainCard = `Card`; settingsCard = `SettingsCard` (1000 × 600, off by default); settingsBackButton = `SettingsCard/BackButton`; swapSeconds 0.2; PopupPanel card = `Card` |
| `PausePanel/SettingsCard/AudioSettings` | `AudioSettingsView` (from `UI_AudioSettings.prefab`) | musicSlider, musicValueLabel, sfxSlider, sfxValueLabel (section 9) |
| `GameplayCanvas/NicknamePanel` (off by default) | `NicknamePanelView`, `CanvasGroup`, `PopupPanel` (from `UI_NicknamePanel.prefab`) | placed right after `ResultsPanel` so it draws above it; section 6.10 |

`UI_ItemCard.prefab` (`DraggableItemView`): body, bodyGroup, frame, icon, bubble, nameLabel; dragScale 1.1, hoverScale
1.08, returnSeconds 0.2, acceptSeconds 0.25, missedHoldSeconds 0.6, vanishSeconds 0.5, bubbleFadeSeconds 0.15,
tapBubbleSeconds 1.5, frame colours dark blue and red; since v1.4 glow = `Glow` (the first child, 340 × 340, sprite
`PH_Glow`, orange-gold, off by default), sparkles = `Sparkle/Star1..4` (44 × 44 `PH_Star`, at ±92), goldenFrameColor,
sparkleSeconds 0.5.

The bins' `category` must match their name; `Bins.Setup` gives them their text and colour at run time.

### 5.15 Design decisions, assumptions and limits

- **Items appear and disappear** (D27) so adults feel time pressure on every item, not only on the level clock.
  Harder levels raise it with more items at once and shorter lifetimes.
- **A missed item is gone for good** and counts like a mistake (no first-try credit), but not as contamination,
  because nothing went into a wrong bin. It flies into its right bin with a note, so even a miss teaches.
- **Retry the same item** (D1) still holds while the item lasts.
- **A held item never vanishes:** the countdown pauses while it is dragged.
- **Feedback at the bin instead of a popup** (D30): with several items on screen, a popup would block play.
- **The clock and bonus stay** (D28): the level ends when every item is done, so finishing faster still pays.
- **Assumption:** each level's items only use that level's bins (checked by `ContentTests`).
- **Limitation:** no level select; every play starts at Level 1. The score is per level.
- **Limitation:** on a very crowded screen (Level 3, 4 cards) a new card may appear closer than 230 px to another;
  `SpawnPositions` then picks the emptiest spot it found.
- **Limitation:** the item photos come from different sources, so their style varies until the AI art (D19).
- **Failure case:** if `ItemLayer` is not the last child of `PlayArea`, cards are drawn under the bins or the
  banner. If its rectangle is too small for a card, `SpawnArea` becomes inverted and every card appears at its
  centre.
- **Failure case:** if a bin's `category` is wrong in the Inspector, items are judged against the wrong bin.
- **The name tag on the bins is temporary** (D26); when it goes, `BinView.label` must become optional.

### 5.16 How to test and debug

**Manual test (Play from `MainMenu`, Main → Kembara):**
1. "3, 2, 1, Mula!" with a beep each; the clock (0:45) starts only after "Mula!".
2. Items appear one by one, never under the hint banner, up to 2 at once (3 in Level 2, 4 in Level 3).
3. Point at a card: it grows a little and its name fades in above it. On a phone: tap it.
4. Drop one in the right bin → "+10" rises over the bin, the bin bounces. Two in a row → "x2 berturut-turut!".
5. Drop one in the wrong bin → "Salah", the bin shakes, the card returns to its spot. Level 1: the guide too.
6. Leave a card alone: after 8 s (Level 1) it blinks red; at 10 s it shows "Sepatutnya: …", flies into its bin, and
   the bin shows "Terlepas!".
7. Pause while items are on screen: nothing moves or vanishes; Resume carries on.
8. When every item is done: results with bonus, "Terlepas: N", contamination, stars and a fact.
9. Ulang Tahap → the same level again from 0, with the countdown.

**Debugging:**

| Problem | Check |
|---|---|
| No items appear | the countdown finished ("Mula!" shown); `GameplayInstaller.itemLayer` and `UI_ItemCard` are assigned; `Time.timeScale` is 1; the level has items |
| Items appear under the banner | the banner is in `ItemLayerView.keepClear` |
| Cards sit behind the bins | `ItemLayer` must be the last child of `PlayArea` |
| Nothing happens on drop | an EventSystem exists; the bin's `Body` has Raycast Target on; no invisible panel blocks raycasts |
| Items never vanish | `LevelFlowController.Tick` is called (Update) and `playing` is true; a card stuck as "held" (a drag that never ended) |
| The name bubble text is tiny | the bubble needs its `HorizontalLayoutGroup` and `ContentSizeFitter`, and the label auto-size off |
| The level never ends | an item is neither sorted nor missed: is the field stopped early? Check the Console |
| The clock doesn't move in the Editor | Play Mode pauses while Unity is in the background (see section 16) |

### 5.17 Verification

| Check | Status |
|---|---|
| Rules: spawning, gaps, lifetimes, held items, misses, points, retry, guide, accuracy, timer, bonus, contamination, results | 🧪 |
| Countdown, items at random spots, hover name bubble, correct drop (+10, bounce), wrong drop ("Salah", shake, guide, glow), red blink, missed item note and flight, "Terlepas!", results with "Terlepas: 5", Level 2 with 3 items | ✅ 17 Oct 2026 |
| The 36 photos on the cards | ✅ 17 Oct 2026 (all 36 laid out in Play Mode) |
| Streak message ("x2", "x4", "x6") | ✅ 17 Oct 2026 (Challenge) |
| Correct-drop sound fires (AudioSource playing) | ✅ 17 Oct 2026; **whether each sound fits** ⚠️ (not listened to) |
| Pause with items on screen (nothing moves, the card can't be dragged, Resume carries on) | ✅ 17 Oct 2026 (Challenge) |
| Pause during the countdown | ✅ 25 Oct 2026 (Challenge: stayed on "3" for 1.5 s while paused) |
| Results reveal: total 0 → 100 in 0.6 s, stars at 0.75 / 0.91 / 1.06 s, new best 1.21 s, rank up 1.36 s, buttons at 1.51 s; a tap skips to the end | ✅ 25 Oct 2026 (Level 1, values read; screenshot of the end state) |
| Level 3 (gotong-royong, four bins, 4 items at once) | ✅ 17 Oct 2026 |
| Tap-to-show-name on a touch screen | ⚠️ |
| A real mouse drag (all drop tests sent the drop to the bin directly; see `DEVELOPMENT_LOG.md` A10) | ⚠️ |
| Retry Level: three buttons on the results card; Retry restarts the level (score 0, full clock, countdown) | ✅ 18 Oct 2026 (Level 1, English) |
| "Ulang Tahap" fits its button in Malay | ✅ 22 Oct 2026 (one line, 47.6 pt) |
| The three results buttons centred in the card (defect 10 fix) | ✅ 22 Oct 2026 (English and Malay) |
| The Level 2 fact (D36) on the results card in both languages, and on a Challenge end screen | ✅ 22 Oct 2026 |
| Results buttons in the order Menu, Ulang Tahap, Tahap Seterusnya (and Menu, Main Lagi in Challenge) | ✅ 22 Oct 2026 (English and Malay) |
| Pause card with four buttons, in English and Malay (all on one line at full size) | ✅ 22 Oct 2026 |
| Pause → Tetapan → settings card with the sliders (showing the saved volume), Kembali back to the main card | ✅ 22 Oct 2026 |
| Pause → Mula Semula: score 0, full clock, countdown, the cards removed, the pause card closed | ✅ 22 Oct 2026 (Level 2, English) |
| Restart while dragging an item, or during the 1.3 s before the results | ⚠️ |
| Level 3 results mark Journey as finished; Selesai opens the nickname pop-up (saved nickname filled in); Langkau → main menu | ✅ 25 Oct 2026 (English; Level 3 reached by restarting the flow at its last level) |

### 5.18 Personal bests and rank titles (D38)

v1.4 gives each player something of their own to beat (ARCS: **Confidence** and **Satisfaction**). Folder
`Scripts/Features/Progress/`.

| Script | Layer | Responsibility |
|---|---|---|
| `PersonalBests` | Model | The rules: `Submit(level, total, stars)` keeps the **highest total** and, separately, the **most stars** for each level (a best never goes down, and a fast run with fewer stars can't lower the stars). Returns a `PersonalBestResult`: the best total after this result, whether this total beat the old best (a first finish counts if it scored points), and the star total before and after. `TotalStars` adds up the best stars of every level |
| `LevelBest` | Model | One level's best: `Total` and `Stars` |
| `IPersonalBestStore` / `PlayerPrefsPersonalBestStore` | Model | Keeps the bests on the device, all in one PlayerPrefs value `personalBests` (`PersonalBestFormat` writes and reads `level:total:stars;…`, skipping damaged parts). Cleared by Reset progress |
| `RankTitle` | Model (static) | `Index(stars, ranks)` and `Key(stars, ranks)`: the highest tier whose minimum the stars reach |
| `RankConfig` | Data | The tiers (minimum stars → title key) and the most stars (9) |

**Ranks** (best stars summed over the three levels, 0–9; the Malay titles are drafts):

| Stars | Malay | English | Key |
|---|---|---|---|
| 0–2 | Perantis Kitar Semula | Recycling Rookie | `rank.rookie` |
| 3–5 | Pengasing Bijak | Smart Sorter | `rank.smartSorter` |
| 6–8 | Pakar Kitar Semula | Recycling Expert | `rank.expert` |
| 9 | Wira Sisa | Waste Warrior | `rank.warrior` |

**Flow.** `LevelFlowController.OnLevelFinished`, after building the `LevelResult`:
```
best   = bests.Submit(levelNumber, result.Total, result.Stars)      (every result, retries too)
rankUp = RankTitle.Index(best.StarsAfter) > RankTitle.Index(best.StarsBefore)
results card: Best = "Terbaik: {best total}"; IsNewBest → "Rekod baharu!" badge;
              rankUp → "Naik pangkat!\n{new title}" badge
```
`ResultsView` shows the badges beside the stars and pops them in (real time, 0.3 s after the card opens; the rank-up
0.15 s later). They are tilted a little, like stickers. Challenge mode leaves the best line and the badges hidden.
The Achievements screen shows the current rank (section 8).

**Design decisions.** The first finish of a level counts as a new best (as Challenge's "Rekod Baharu!" does on the
first run), but only if it scored points. "Terbaik" shows the best **after** this result, so it equals the total when
the badge shows. Bests are per device (no accounts); on a shared laptop, Reset progress between players clears them.

**To change the ranks:** select `Data/Config/RankConfig.asset`; edit a tier's **Min Stars** or **Title Key** (add the
title's text to both string tables). The first tier must start at 0 and the tiers must go up; `ContentTests` checks
this and that every title has text. If a level is added, raise **Max Stars** (3 per level).

**Debugging.** The saved value is readable: in the Editor, `PlayerPrefs.GetString("personalBests")` (or the registry,
section 13) shows e.g. `1:97:3;2:166:3`.

| Check | Status |
|---|---|
| The rules (boundaries, never lower, separate total and stars, saving, format) | 🧪 |
| First finish of Level 1: "Best: 96", "New best!", "Rank up! Smart Sorter" | ✅ 22 Oct 2026 (English) |
| A worse retry: "Best: 96" kept, no badges | ✅ 22 Oct 2026 |
| Malay: Level 1 total 97 beat 96 → "Rekod baharu!" only; Level 2 first finish → "Rekod baharu!" and "Naik pangkat! Pakar Kitar Semula" | ✅ 22 Oct 2026 |
| The rank-up badge after widening it to 290 px: "Pakar Kitar Semula" on two lines at full size | Measured (TMP preferred size), not yet seen on screen ⚠️ |
| Achievements rank line: "Smart Sorter · 3 of 9 stars" | ✅ 22 Oct 2026 |
| Level 3 and "Wira Sisa" (9 stars) | ⚠️ |

---

## 6. Challenge mode

Scene `Challenge`. Folder `Scripts/Features/Challenge/`. Decisions D22 and D29.

### 6.1 Purpose

A score-attack run for adults: sort as many items as possible against the clock with 3 lives. Items appear and
disappear exactly as in the levels (section 5), and the run gets harder as it goes. It reuses the gameplay
views and the same `ItemFieldPresenter`.

### 6.2 Rules

- All four bins; items from all 36, in shuffled rounds (`ShuffleBag`: every item once per round, never the same
  item twice in a row). The bag never runs out.
- "3, 2, 1, Mula!" first, then 60 seconds on the clock. A first-try correct sort: +10 points and +2 seconds.
- A wrong drop: −1 life (of 3) and the guide shows at once; the item returns to its spot. Sorting it afterwards
  gives 0 points and no time.
- A **missed** item (it ran out): −1 life (D29).
- **Harder as it goes** (D29): it starts with 2 items at once, each lasting 9 s. Every 5 sorted items add one more
  item on screen (up to 5) and take 0.5 s off the lifetime (down to 4 s). Gap between items: 0.7 s.
- The run ends when lives reach 0 or the clock reaches 0. The best score is saved on the device (PlayerPrefs
  `challenge.best`).
- **Combo and golden items (v1.4, D40)**: see section 6.9. The rules above don't change.

### 6.3 Scripts

| Script | Layer | Responsibility |
|---|---|---|
| `ChallengeInstaller` | Installer | Builds the run in `Start()`; calls `ChallengeController.Tick` from `Update()` |
| `ChallengeController` | Controller | The run: countdown, the item field, drops and misses, difficulty, the end of the run, Play Again |
| `ChallengeModel` (+ `ChallengeSortResult`) | Model | Lives, score, counts, `TakeNext()`, `Sort(item, bin)`, `Miss(item)`, and the current `MaxOnScreen` and `LifetimeSeconds` |
| `ShuffleBag<T>` | Model | Shuffled rounds without repeats |
| `IChallengeBestStore` / `PlayerPrefsChallengeBestStore` | Model | Best score; `Submit(score)` returns true for a new best |
| `ChallengeFinished` | Event | Score and new-best flag, for achievements and the end sound |
| `ComboStarted`, `GoldenItemAppeared` | Event | The combo turned on; a golden item appeared (for their sounds, D40) |
| `LeaderboardSubmission` (Leaderboard feature) | Model | Offers the run's score to the device leaderboard and says which end-card line to show (section 6.10) |
| `ChallengeConfig` | Data | Start time, bonus time, points, lives, the difficulty settings, facts |
| Reused | — | `ItemFieldPresenter`, `ItemField`, `StreakCounter`, `TimerController` (time-up message off), `ScoreController`, `PauseController`, the gameplay views, `LevelTimer.AddSeconds`, `Contamination` |

### 6.4 Execution flow

```
ChallengeInstaller.Start → new TimerController(showTimeUpMessage: false), ItemFieldPresenter,
                           ChallengeController, PauseController, ScoreController → challenge.Begin()
Begin()
  ├─ EventBus: PlayStarted
  ├─ hide results; remove any cards (presenter.ClearAll); hide the streak; show all bins; hide the setting label
  ├─ new ChallengeModel (lives 3, score 0), new LevelTimer(60), HUD "Nyawa: 3"
  └─ CountdownView.Play("3", "2", "1", "Mula!")
       └─ when it ends: new ItemField(model.TakeNext, model.MaxOnScreen, model.LifetimeSeconds, 0.7 s), playing = true
Every frame (Tick): while playing, the clock and the field; always the blink
Drop → ChallengeModel.Sort → EventBus: ItemSorted
  ├─ first try: +10 (+15 in a combo; × 2 if golden), clock +2 s (+3 s if golden), the points over the bin (bigger in a
  │   combo, gold if golden), streak (with "Kombo!" while the combo is on); field.MaxOnScreen / LifetimeSeconds updated
  ├─ after a mistake: "+0"
  └─ wrong: a life lost (the HUD's lives shake and flash red), guide + glowing bin, "Nyawa tinggal: 2" over the bin;
     at 0 lives → EndRun
A new item appears → ChallengeModel.TryMakeGolden → if golden: presenter.MarkGolden, EventBus: GoldenItemAppeared
Item runs out → ChallengeModel.Miss → a life lost (and the combo ends), EventBus: ItemMissed, HUD lives updated at once,
                "Sepatutnya: …" note and flight into the right bin, "Terlepas!" when it lands; at 0 lives → EndRun
Clock reaches 0 → EndRun
EndRun: stop the field and the clock; 1.3 s later (the last animation) → Finish()
Finish()
  ├─ remove the cards, hide the streak, best.Submit(score)
  ├─ EventBus: ChallengeFinished
  ├─ LeaderboardSubmission.Enter(profile, leaderboard, score, now)   (section 6.10)
  └─ results card: "Cabaran Tamat!" or "Rekod Baharu!", first-try count, best score, score, "Terlepas: N",
     contamination, "Item emas: N daripada M", the leaderboard line, a random fact, no stars; "Main Lagi" → Begin()
     again, "Menu" → main menu
```

### 6.5 Required GameObjects and Inspector references (Challenge scene)

The scene is a copy of `Gameplay` with these differences:
- `ChallengeInstaller` replaces `GameplayInstaller`: items = `WasteItemCatalog`; config = `ChallengeConfig`;
  categories = `CategoryCatalog`; hud; itemLayer; 4 bins; hint; streak; countdown; results; pause;
  pauseAudioSettings = `PausePanel/SettingsCard/AudioSettings`. Pause → Mula Semula calls `ChallengeController.Begin`
  (a fresh run, like Main Lagi); the run that was stopped is not scored or saved.
- `PlayArea/ItemLayer`, `HUD/StreakLabel`, `ChallengeCanvas/Countdown` and the banner position are set up exactly
  as in Gameplay (section 5.14).
- There is no `Scenery` object. The `Background` is a warmer colour (#FFF1DC). No ground strip; low bins (D26).
- `HUD/LevelLabel` shows the lives, and `HudView.settingLabel` is empty on purpose.
- `HUD/RulesLabel` has `LocalizedText` key `challenge.rules` ("…Salah atau terlepas: hilang satu nyawa.").
- `HUD/StreakLabel/ComboLabel` (v1.4): "Kombo!" (`LocalizedText` key `challenge.combo`, 36 pt bold, gold, 46 px under
  the streak text, off by default) = `StreakView.comboLabel`. The Gameplay scene's streak has no combo label.
- The results card's `Card/GoldenLabel` (`UI_ResultsPanel`, at −480 where a level's stars are) shows the golden line,
  and `Card/LeaderboardLabel` (at −530, teal, one line that shrinks to fit, 22–32 pt) the leaderboard line (D41).
  Both are hidden in the levels.

### 6.6 Design decisions, limits and failure cases

- **Wrong drops cost a life and show the answer at once,** so a run can't get stuck.
- **Missed items cost a life** too, so ignoring hard items isn't a strategy.
- **0 points after a mistake** stops players from scoring by guessing.
- **The bin says "Terlepas!", not the lives left,** for a missed item: the note lands about a second after the miss,
  and another miss may have changed the count by then. The HUD updates the lives at once.
- **Difficulty grows with sorted items, not with time,** so a slow player isn't overwhelmed before they've
  sorted anything.
- **The bin meters (D39)** work as in the levels (section 5.9): `ChallengeModel.PerBin`, and every run (Main Lagi or
  Restart) starts with the meters hidden.
- `PlayStarted` is published at the start of each run, so "in one play" achievement counters count per run.
- Challenge has its own, faster track (`challengeMusic`); if that slot is emptied, it plays the gameplay music.
- **Failure case:** if `WasteItemCatalog` is empty, `ShuffleBag` throws `ArgumentException` when the run starts.

### 6.7 How to test and debug

1. Main menu → Main → Cabaran → "3, 2, 1, Mula!", then 1:00, "Nyawa: 3", all four bins, the rules line.
2. Right first time → "+10", the clock jumps by 2 s.
3. After 5 sorts, a third item can be on screen.
4. Wrong → "Nyawa: 2", the guide and the glowing bin; sort it → "+0".
5. Let an item run out → it blinks, flies into its bin, "Terlepas!", "Nyawa" drops by one.
6. Lose all lives, or wait until 0:00 → the end card. The first run shows "Rekod Baharu!".
7. Main Lagi → a fresh run (countdown, score 0, 3 lives, 1:00).

If the end card never appears, check `Time.timeScale` is 1 and that the Console has no errors.

### 6.8 Verification

| Check | Status |
|---|---|
| Model rules (points, time, lives for drops and misses, difficulty steps and limits, no repeats in a round) | 🧪 |
| Countdown; correct drops with +10 and the streak; difficulty after 5 sorts (3 items, 8.5 s); wrong drop with "Nyawa tinggal: 2", guide and glow; red blink; missed item note and flight; run ending by lost lives (all misses; and 1 wrong + 2 misses) with "Rekod Baharu!", "Terlepas: 2", contamination 14 %; Main Lagi | ✅ 17 Oct 2026 |
| Run ending at 0:00 | ✅ 11 Oct 2026 (before items disappeared); ⚠️ since |
| Pause during a run, and Resume | ✅ 17 Oct 2026 |
| Pause → Mula Semula during a run: 3 lives and 1:00 again | ✅ 22 Oct 2026 |
| End card buttons Menu, Main Lagi; no best line or badges | ✅ 22 Oct 2026 |
| "Terlepas!" on the bin for a missed item (after the defect 8 fix) | ✅ 17 Oct 2026 |
| The end card's leaderboard line in all four cases | ✅ 25 Oct 2026 (section 6.10) |
| A life lost: the lives label red (#DB4236) and shaking (up to 9 px), back to normal after 0.9 s; the clock pulses in its last 10 s | ✅ 25 Oct 2026 |

### 6.9 Combo bonus and golden items (D40)

v1.4 adds two Challenge-only twists (ARCS: **Attention** and **Satisfaction**). Every number is in `ChallengeConfig`.

**Combo.** `ChallengeModel.FirstTryRun` counts first-try sorts in a row; a wrong drop, a missed item or a sort after a
mistake sets it back to 0. Once it reaches `comboAfterFirstTries` (5), `ComboActive` is true and every further
first-try sort scores `comboPoints` (+15) instead of +10. The +2 s doesn't change. While the combo is on, the streak
message shows **"Kombo!"** under it and the points over the bin are 35 % bigger (`BinFeedback.Bonus`). The
controller publishes `ComboStarted` the moment it turns on. The streak counter (display) and the Five in a Row
achievement are unchanged.

**Golden item.** `ChallengeController` listens to the item field's `Spawned` (after the presenter, so the card already
exists) and asks `ChallengeModel.TryMakeGolden(item)`:
- only after `goldenAfterSorts` (5) items have been sorted this run;
- never while another golden item is on screen (the model remembers it until it is sorted or missed);
- then a roll from 0 to 1 must be under 1 / `goldenOneIn` (1 in 12, about 8 %).

If it turns golden: `FieldItem.IsGolden` is set, the card turns gold (section 5.5), and `GoldenItemAppeared` is
published. Sorted right on the first try it scores `comboPoints` or `pointsPerFirstTry` × `goldenPointsMultiplier`
(+20, or +30 in a combo) and adds `goldenSeconds` (+3 s); the points over the bin are gold and bigger
(`BinFeedback.Golden`). A wrong drop or a miss costs one life, like any item; sorted after a mistake it earns nothing.
It is the same waste item underneath, so the Recycling Guide and the achievements treat it normally. The end card
adds **"Item emas: N daripada M"** (golden items sorted right first time, out of those that appeared).

**Random source.** The model takes an optional `goldenRoll` function; the game uses the run's random numbers, and
the tests pass a fixed value to force a golden item (or none).

**Design decisions and limits.** Challenge Champion stays at 200 points, so the combo and golden items make it easier
to reach. A golden item can appear while the combo is on (+30 is the most one item can give). The golden chance and
the combo are per run; Main Lagi and Restart start them again.

**How to test.** Play a Challenge run and sort 5 items right in a row: "Kombo!" appears; the 6th scores +15 (bigger
text). Keep going: about one item in 12 after the 5th sort is golden (gold frame, orange glow, stars); sort it first
try for +20 / +30 in gold and +3 s. Let one run out, then check the end card's golden line. To force a golden item
while testing, lower **Golden One In** to 1 in `ChallengeConfig` (and set it back to 12).

| Check | Status |
|---|---|
| Combo from the 6th first-try sort; ended by a wrong drop, a miss or a later-try sort; golden points and time with and without the combo; never two golden items; none before 5 sorts; a golden item's mistakes cost one life | 🧪 |
| 5 sorts in a row (+10 each), "x5 in a row! / Combo!"; the golden item appears (gold frame); sorted in the combo: "+30" in bigger gold text, +3 s (1:06 → 1:09), score 50 → 80, "x6 in a row! / Combo!" | ✅ 24 Oct 2026 (golden chance forced by the test) |
| End card "Golden items: 1 of 2" after one golden item was sorted and one missed; the miss ended the combo | ✅ 24 Oct 2026 |
| Malay: "Kombo!", the glow and the four stars visible around the golden card, end card "Item emas: 0 daripada 1" | ✅ 24 Oct 2026 |
| A golden item at its natural 1-in-12 chance in a normal run; its sounds (slots empty) | ⚠️ |

### 6.10 Nickname and device-only leaderboard (D41)

v1.4 lets players compare Challenge scores on the same device (ARCS: **Satisfaction**, **Attention**). Scene
`Leaderboard`, folder `Scripts/Features/Leaderboard/`. Nothing leaves the device: no accounts, no network.

**Who can join.** Only a player who has **finished all three Journey levels** on this device **and** chosen a
**nickname**. So the leaderboard rewards people who learned the bins first, and a beta tester who only plays Challenge
isn't on it.

**The rules (`LeaderboardModel`).**
- Top 10 (`Capacity`). Highest score first; on a tie the **older** score stays above (it got there first), and if two
  scores have the same date, the one entered first.
- One row per nickname. "Ali" and "ALI" count as the same name. A better score replaces the row (and takes the new
  spelling); an equal or lower score is ignored.
- A score of 0 is never entered.
- `Submit(nickname, score, when)` returns the new row's rank (1 = top), or 0 if it wasn't saved.

**What counts as a nickname (`NicknameRules`).** 3 to 12 characters after the spaces at the ends are trimmed; letters,
numbers and spaces only. The pop-up says to use a nickname, not a real name (it is shown to anyone using the device).

**Scripts.**

| Script | Layer | Responsibility |
|---|---|---|
| `NicknameRules` | Model | `Clean(raw)` (trim) and `IsValid(raw)` |
| `LeaderboardModel`, `LeaderboardEntry`, `LeaderboardJson` | Model | The rules above; one row (`nickname`, `score`, `dateTicks`, `order`, all public fields so `JsonUtility` can save them); writing and reading the JSON (section 2) |
| `LeaderboardSubmission`, `LeaderboardOutcome` | Model | `Enter(profile, store, score, when)`: Journey not finished → `NeedJourney`; no nickname → `NeedNickname`; otherwise submit, and save only if it placed → `Placed` (with `Rank`) or `NotPlaced` |
| `ILeaderboardStore` / `PlayerPrefsLeaderboardStore` | Model | `Load`, `Save`, `Clear`; PlayerPrefs `leaderboard.challenge`. **Not** an `IResettableProgress` (see below) |
| `IPlayerProfileStore` / `PlayerPrefsPlayerProfileStore` | Model | `Nickname` (empty if none), `JourneyFinished`, `SetNickname` (saves the cleaned name), `MarkJourneyFinished`; PlayerPrefs `player.nickname`, `journey.finished`. Cleared by Reset progress |
| `NicknamePanelView` | View | The pop-up (`UI_NicknamePanel.prefab`): `Open(title, prefill)`, `Close()`, `SetSaveEnabled(bool)`, `Text`; events `TextChanged`, `SaveClicked`, `SkipClicked`. Enter in the text box counts as Save when Save is on |
| `NicknamePrompt` | Controller | Runs the pop-up: `Open(titleKey, onDone)` fills in the saved nickname, keeps Save on only while the text is valid, saves the cleaned nickname on Save, and calls `onDone(true)` (saved) or `onDone(false)` (skipped) |
| `LeaderboardView`, `LeaderboardRowView` | View | The screen: `ClearRows`, `AddRow(rank, nickname, score, date, highlight)` (picks the gold, silver or bronze circle for ranks 1–3), `ShowEmpty`, `SetChangeNicknameVisible`; events `BackClicked`, `ChangeNicknameClicked`. A row: `Show(rank, colour, nickname, score, date, highlight)` |
| `LeaderboardController` | Controller | Fills the rows (date as dd/MM/yyyy), highlights the row whose nickname matches the player's, shows the empty state; Change nickname (only once Journey is finished) → the prompt → rows refreshed; Back → main menu |
| `LeaderboardInstaller` | Installer | Creates the prompt and the controller from `ILeaderboardStore`, `IPlayerProfileStore`, `ILocalizationService`, `ISceneLoader` |

**Execution flow.**

```
Journey:  Level 3 finished → LevelFlowController.OnLevelFinished → profile.MarkJourneyFinished()
          Selesai → nickname.Open("nickname.title", _ => scenes.Load(MainMenu))
              ├─ the pop-up opens with the saved nickname; typing → TextChanged → Save on/off (NicknameRules.IsValid)
              ├─ Simpan → profile.SetNickname(text) → onDone(true) → main menu
              └─ Langkau → onDone(false) → main menu (any saved nickname is kept)
Challenge: Finish() → LeaderboardSubmission.Enter(profile, leaderboard, score, DateTime.Now)
              ├─ NeedJourney  → "Tamatkan ketiga-tiga tahap Kembara untuk menyertai papan pendahulu."
              ├─ NeedNickname → "Pilih nama samaran di skrin Papan Pendahulu untuk menyertainya."
              ├─ Placed (N)   → board saved → "Tempat ke-N di papan pendahulu!"
              └─ NotPlaced    → no line
Leaderboard screen: LeaderboardInstaller.Start → LeaderboardController → rows from store.Load()
              Tukar nama samaran → the same pop-up ("nickname.changeTitle") → Simpan → rows refreshed
```

**Reset progress keeps the leaderboard** (the developer's choice, 22 Oct): on a shared beta laptop, each tester resets
before playing, and the scores should build up across testers. Reset clears the nickname and the Journey mark (the
profile store is in the reset list), so the next tester has to finish Journey and choose their own nickname. **Clear
leaderboard** in Settings (section 9) empties the board on its own.

**Changing a nickname** doesn't rename old rows: the old nickname's row stays, and new scores go under the new one.

**Required GameObjects and Inspector references.**

| GameObject | Component | Inspector references |
|---|---|---|
| `LeaderboardInstaller` | `LeaderboardInstaller` | view = `LeaderboardCanvas`; nicknamePanel = `LeaderboardCanvas/NicknamePanel` |
| `LeaderboardCanvas` | `LeaderboardView` | rowContainer = `Rows` (a `VerticalLayoutGroup`, 1200 × 740 at y −40, spacing 4); rowPrefab = `UI_LeaderboardRow`; emptyLabel = `EmptyLabel` (key `leaderboard.empty`); changeNicknameButton = `ChangeNicknameButton` (540 × 90, bottom right, key `leaderboard.changeNickname`); backButton = `BackButton`; the four circle colours |
| `Title`, `Subtitle` | `LocalizedText` | `leaderboard.title`, `leaderboard.subtitle` |
| `UI_LeaderboardRow.prefab` (1200 × 70) | `LeaderboardRowView`, `CanvasGroup` | background = itself (white, cream when highlighted); rankBadge = `RankBadge` (`PH_Circle`, 54 px) with rankLabel = `RankBadge/RankLabel`; nameLabel = `Name` (34 pt); scoreLabel = `Score` (36 pt bold); dateLabel = `Date` (26 pt) |
| `UI_NicknamePanel.prefab` (copy of the pause panel) | `NicknamePanelView`, `CanvasGroup`, `PopupPanel` (card = `Card`, 1000 × 720) | titleLabel = `Card/Title` (no `LocalizedText`: set from code; one line, 40–68 pt); input = `Card/Input` (`TMP_InputField`, 640 × 110; placeholder key `nickname.placeholder`); saveButton = `Card/SaveButton` (`nickname.save`); skipButton = `Card/SkipButton` (`nickname.skip`); `Card/Message` (`nickname.message`) and `Card/Rules` (`nickname.rules`) are fixed labels |

The Gameplay scene has a copy of the pop-up (`GameplayCanvas/NicknamePanel`, section 5.14); the Challenge scene doesn't
need one.

**Design decisions and limits.**
- **Device only** (D41): no server, no accounts, no personal data. An online leaderboard stays future work.
- The leaderboard isn't tied to a person: anyone on the device can type any nickname, including someone else's.
  Fine for a classroom or beta test; not a secure ranking.
- The date is the device's clock; a wrong clock gives a wrong date (it only matters for ties).
- **Not covered by the update:** what to show when Journey is finished but no nickname was chosen (the player pressed
  Langkau). The game says to choose one on the Leaderboard screen.
- **Failure cases:** a damaged `leaderboard.challenge` value reads as an empty board (and is overwritten by the next
  placed score). If the pop-up isn't assigned on `GameplayInstaller`, the installer logs it and the scene doesn't start.

**How to test.**
1. Settings → Reset progress. Leaderboard screen → the empty message, no Change nickname.
2. Play a Challenge run → the end card says to finish Journey.
3. Play Kembara to the end → Selesai → the pop-up. Type "Al" (Save stays off), then a valid nickname → Simpan → menu.
4. Play Challenge with points → "Tempat ke-1 di papan pendahulu!". The Leaderboard screen shows your row highlighted.
5. Leaderboard → Tukar nama samaran → a new nickname → the highlight moves (your old row stays).
6. Settings → Kosongkan papan pendahulu → Ya, padam → the Leaderboard screen is empty again.

| Check | Status |
|---|---|
| The rules (order, top 10, one row per nickname, ties, 0 ignored, rank returned); JSON round trip and damaged saves; joining (Journey, nickname, placed, not placed); nickname rules | 🧪 |
| Leaderboard screen empty (no Change nickname) and full (10 rows, gold / silver / bronze, own row highlighted, dates) | ✅ 25 Oct 2026 (English and Malay) |
| Nickname pop-up: invalid names keep Save off; Save stores the cleaned nickname; the highlight follows it | ✅ 25 Oct 2026 |
| End card: placed (#8 with a full board, the tie rule), not placed, Journey not finished, no nickname | ✅ 25 Oct 2026 (English; the Journey line in Malay too) |
| Level 3 → Journey finished → Selesai → pop-up → Langkau → menu, nickname kept | ✅ 25 Oct 2026 |
| Typing with a real keyboard (the tests set the text from code); the phone keyboard on Android and in a phone browser | ⚠️ |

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
| `RecyclingGuideCanvas` | `RecyclingGuideView` | countLabel; cardContainer = `Cards`; **cardPrefab = `UI_GuideCard.prefab`**; backButton; pickLabel; detailContent = `Detail/Content`; detailGroup = the `CanvasGroup` on `Detail/Content` (fades in on each pick, 0.2 s, D37); detailIcon; detailName; binPill and binPillBackground = `Content/BinPill`; binLabel; explanationLabel; hintLabel; lockedIcon = `PH_Lock` |
| `RecyclingGuideCanvas/Cards` | `GridLayoutGroup`, `CanvasGroup`, `ListStagger` | 6 columns, cells 170 × 114, spacing 10 (fits 36 cards without scrolling); the cards come in one by one (section 3.8) |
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
| `streak_5` | Lima Berturut-turut | 5 first-try sorts in a row in one play (a missed item breaks the run) | `ItemSorted`, `ItemMissed` |
| `tricky_master` | Mata Helang | 5 tricky items right first time in one play | `ItemSorted` |
| `perfect_level` | Sempurna | a level with every item right first time | `LevelCompleted` |
| `speed_sorter` | Pantas | a level finished with at least half the time left | `LevelCompleted` |
| `finish_all` | Tamat | Level 3 finished | `LevelCompleted` |
| `no_hints` | Tanpa Bantuan | Level 3 finished without the guide appearing | `LevelCompleted` |
| `three_stars_all` | Juara Kitar Semula | 3 stars on all three levels in one play (a retried level counts once, with its best result) | `LevelCompleted` |
| `guide_complete` | Panduan Lengkap | all 36 Recycling Guide cards | `GuideCardUnlocked` |
| `challenge_champion` | Juara Cabaran | 200 points in one Challenge run | `ChallengeFinished` |

**Rank line (v1.4, D38).** Under the count, the screen shows the rank title and the best stars, for example
"Pengasing Bijak · 4 daripada 9 bintang" (`AchievementsView.rankLabel`, filled by `AchievementsController` from
`PersonalBests.TotalStars` and `RankConfig`; section 5.18).

"In one play" counters (streak, tricky, levels completed, three-star levels) reset on `PlayStarted`, which
is published at the start of Level 1 and at the start of every Challenge run. Since Retry (D34), the levels
completed and the 3-star levels are kept as **sets of level numbers** (`HashSet<int>`), not counts, so playing
Level 1 twice still counts as one level. (With plain counts, a retry would push the count past 3 and Juara Kitar
Semula could never unlock.)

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
| `AchievementsInstaller` / `AchievementsController` / `AchievementsView` / `AchievementRowView` | the Achievements screen (catalog = `AchievementCatalog`; ranks = `RankConfig`; rowPrefab = `UI_AchievementRow.prefab`; rows container `Rows` with a `VerticalLayoutGroup` (spacing 6, rows 70 high), a `CanvasGroup` and `ListStagger` (rows come in one by one, D37); `CountLabel` at −158 (36 pt) and `RankLabel` at −198 (30 pt)) |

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

## 9. Settings: language, sound and Reset progress

Scene `Settings`. Folder `Scripts/Features/Settings/`.

- **Language:** `SettingsView` raises `LanguageChosen("ms" / "en")` → `SettingsController` →
  `ILocalizationService.SetLanguage` saves PlayerPrefs `language` and raises `LanguageChanged` → every
  `LocalizedText` refreshes at once. The chosen button is highlighted (#FFB803).
- **Sound (v1.4, D44, the developer's request):** two sliders, **Muzik** and **Kesan bunyi** (0–100 %), in the shared
  prefab `UI_AudioSettings` (`AudioSettingsView`). The same prefab sits on this screen and on the pause menu's settings
  card. `AudioSettingsController` shows the saved volumes when the screen opens; a slider move sets
  `IAudioService.MusicVolume` / `SfxVolume` at once and updates the percentage (`settings.volumePercent`); the service
  saves it (section 3.5).
- **Reset progress:** Reset → a confirmation card (pops in, `PopupPanel` on `ConfirmPanel`, section 3.8) → Ya, padam → `ResetAll()` on every
  `IResettableProgress` (the achievement store, the Recycling Guide store, the Challenge best score and, since v1.4,
  the personal bests and the player profile: nickname and Journey mark) → "Kemajuan telah dipadam." The language, the
  volumes and the **leaderboard** are **not** reset (section 6.10).
- **Reduce animations (v1.4, D37, the developer's choice):** a checkbox, "[ ] Kurangkan animasi"; ticked = on. A
  `Toggle` (Unity's checkbox component: `isOn` is ticked or not, `onValueChanged` is raised when the player changes
  it, `SetIsOnWithoutNotify` sets it from code without raising the event). `SettingsView.ReduceMotionChanged(on)` →
  `SettingsController` → `IMotionSettings.SetReduceMotion(on)` (saved at once in `settings.reduceMotion`). When the
  screen opens, the controller calls `SettingsView.ShowReduceMotion(on)` so the box matches the saved setting. What it
  changes: section 3.8. Reset progress keeps it.
- **Clear leaderboard (v1.4, D41):** "Kosongkan papan pendahulu" → the same confirmation card with its own question →
  Ya, padam → `ILeaderboardStore.Clear()` → "Papan pendahulu telah dikosongkan." Nothing else is touched.
- **One confirmation, two questions.** `SettingsController` remembers which button opened the card (`confirmingClear`)
  and calls `SettingsView.ShowConfirm(message)` with `settings.resetConfirm` or `settings.clearLeaderboardConfirm`;
  Confirm then does that one action. The card's `Message` therefore has no `LocalizedText` (code sets it each time).
- **Inspector:** `SettingsInstaller.view` = `SettingsCanvas`; `SettingsInstaller.audioSettings` =
  `SettingsCanvas/AudioSettings`; `SettingsView` has the Malay, English, Reset, Clear leaderboard, Confirm, Cancel and
  Back buttons, the `ConfirmPanel`, `confirmMessage` = `ConfirmPanel/Card/Message` (auto-size 28–40 pt) and the
  `StatusLabel`; reduceMotionToggle = `ReduceMotionToggle` (600 × 80 at (0, −150): `Toggle` with targetGraphic =
  `Box` and graphic = `Box/Checkmark`, plus `UiClickSound` and `HoverFeedback` 1.04). Its children: `Box` (64 × 64,
  white `PH_RoundedRect` with a dark 3 px `Outline`), `Box/Checkmark` (`PH_Check`, teal #299E8F, shown when ticked) and
  `ReduceMotionLabel` (key `settings.reduceMotion`, left-aligned to the right of the box, 30–40 pt). Clicking the label
  ticks the box too, because the click passes up to the `Toggle` on the row. Layout (centre y): Bahasa label 345, language buttons 250, the
  sound block 50 (900 × 250), Reduce animations −150, Reset (−340, −270) and Clear leaderboard (340, −270), both 640 ×
  110 with labels that shrink to fit (32–52 pt), status −360; the confirmation card is 1000 × 540; `ConfirmPanel`
  stays the last child so it draws on top.
- **Adding something new to reset:** make its store implement `IResettableProgress` and add it to the list in
  `SettingsInstaller`.

| Check | Status |
|---|---|
| Language switch and memory after restart (v1.1) | ✅ 11 Oct 2026 |
| Reset clears achievements (v1.1) | ✅ 11 Oct 2026 |
| Reset also clears the Recycling Guide and the best score | ⚠️ |
| Reset clears the personal bests (rank back to Perantis, 0 of 9) and keeps the volumes and the language | ✅ 22 Oct 2026 (values read back; Malay) |
| Music slider: the volume changes at once (0.6 × 50 % = 0.30) and is saved half a second later; the pause card shows the same value | ✅ 22 Oct 2026 |
| The sliders heard by a person (does the music get quieter?) | ⚠️ |
| Settings screen layout in English and Malay | ✅ 22 Oct 2026 (screenshots) |
| Reset and Clear leaderboard side by side; each confirmation's question fits (Malay) | ✅ 25 Oct 2026 (screenshots) |
| Reset clears the nickname and the Journey mark and keeps the leaderboard (10 rows before and after) | ✅ 25 Oct 2026 (values read back) |
| Clear leaderboard empties only the leaderboard (language kept) | ✅ 25 Oct 2026 (values read back) |
| Reduce animations checkbox: a click on the label or the box ticks or clears it, the setting is saved, it stays ticked after leaving the screen, it clicks; fits in English and Malay | ✅ 25 Oct 2026 (values read, screenshots) |

---

## 10. Main menu, mode choice and hover feedback

Scene `MainMenu`. Folder `Scripts/Features/MainMenu/`; the hover script is
`Scripts/Features/Common/HoverFeedback.cs`. Redesigned on 17 Oct 2026 (decisions D24 and D25).

### 10.1 Purpose and layout

One obvious way to start (a big Play button) instead of six equal buttons, with the less-used screens as
small icons in the corners.

| Where | Element | What it does |
|---|---|---|
| Centre | **Main** (Play), 560 × 150, yellow | Opens the mode choice |
| Under Play | **Cara Bermain** (How to Play), 400 × 96, light blue | Opens How to Play |
| Top right (`IconButtons`) | **?** | Opens the Recycling Guide |
| | **trophy** | Opens Achievements |
| | **podium** (since v1.4, D41) | Opens the Leaderboard |
| | **gear** | Opens Settings |
| Bottom right | **X** | Quits (hidden in the web build) |
| Bottom left | `v1.3` | The version (10.6) |
| Over everything, hidden until Play | **Pilih Mod** panel (`ModePanel`) | **Kembara** (Journey: the three levels) → `Gameplay`; **Cabaran** (Challenge) → `Challenge`; **X** closes the panel |

The normal mode is called **Kembara / Journey** because the player travels through three places: campus,
home kitchen, gotong-royong. Each mode card has a one-line description so new players know what they're
choosing.

### 10.2 Execution flow

```
MainMenuInstaller.Start() → new MainMenuController(view, ISceneLoader, ILocalizationService)
  ├─ version label = text.Format("menu.version", Application.version)   → "v1.3"
  ├─ Quit hidden if the game runs in a browser (WebGL)
  ├─ mode panel hidden
  └─ subscribes to the view's 10 events
Main          → OnPlayClicked      → view.ShowModeChoice(true)   (the ModePanel pops in, section 3.8)
  Kembara     → OnJourneyClicked   → scenes.Load("Gameplay")
  Cabaran     → OnChallengeClicked → scenes.Load("Challenge")
  X           → OnModeCloseClicked → view.ShowModeChoice(false)
Cara Bermain  → scenes.Load("HowToPlay")
? / trophy / podium / gear → scenes.Load("RecyclingGuide" / "Achievements" / "Leaderboard" / "Settings")
X (Quit)      → Application.Quit()   (in the Editor it only logs "Quit requested…")
Leaving the scene → MainMenuInstaller.OnDestroy → controller.Dispose() unsubscribes all 10 events
```

The mode panel's dark background (an Image with Raycast Target on) covers the whole screen, so while it is
open, clicks can't reach the menu behind it.

### 10.3 Scripts

| Script | Layer | Important members |
|---|---|---|
| `MainMenuView` | View (on `MainMenuCanvas`) | Fields for every button, the mode panel and the version label. Events: `PlayClicked`, `JourneyClicked`, `ChallengeClicked`, `ModeCloseClicked`, `HowToPlayClicked`, `RecyclingGuideClicked`, `AchievementsClicked`, `LeaderboardClicked`, `SettingsClicked`, `QuitClicked`. Methods: `ShowModeChoice(bool)`, `SetQuitVisible(bool)`, `ShowVersion(string)`. In `Awake` it connects each button's `onClick` to its event |
| `MainMenuController` | Controller | Decides what each click does (table above); never touches GameObjects directly |
| `MainMenuInstaller` | Installer | Checks `view` is assigned, creates the controller, disposes it on destroy |
| `HoverFeedback` | Common | 10.4 |

### 10.4 Hover feedback (every button in the game)

**What it does.** While the pointer is over a button, the button grows a little (8 % by default). When the
pointer leaves, it shrinks back. Icon-only buttons also show their name in a small label (a tooltip). On a
phone there is no hover: Unity sends "pointer enter" when a finger touches, so the button grows while it is
pressed and shrinks when the finger lifts.

**How it works (`HoverFeedback`).**
- It implements `IPointerEnterHandler` and `IPointerExitHandler` (section 2), so the EventSystem calls
  `OnPointerEnter` / `OnPointerExit` on it.
- `Awake` remembers the button's normal scale and finds its `Button` (a `Selectable`). Disabled buttons don't
  grow.
- `OnPointerEnter` sets the target size to `hoverScale`, shows the tooltip and publishes `UiHovered` (for the hover
  sound, empty by default; section 3.5); `OnPointerExit` sets it back to 1 and hides the tooltip.
- `Update` moves the current size towards the target a little every frame (`Mathf.MoveTowards`), using
  **`Time.unscaledDeltaTime`**. Real time matters: in the pause menu `Time.timeScale` is 0, and anything using
  normal time would freeze.
- `OnDisable` snaps the button back to normal size. Without it, a button hidden while hovered (for example when
  the mode panel closes) would still be big the next time it appears.

**Press and release (v1.4, D37).** It also implements `IPointerDownHandler` / `IPointerUpHandler`: pressing squashes
the button to `pressScale` (0.95), releasing springs it back past its size and settles (`OutBack`, `releaseSeconds`
0.22). Each change of state starts a short tween from the current size, so quick taps never jump. `Pulse()` adds a
one-off grow-and-settle on top (used by `MenuIdleMotion` for the Play button, so only this component sets the button's
size). With Reduce animations on, the button keeps its size (the tooltip still shows).

**Inspector:** `hoverScale` (how big; 1.08 by default), `pressScale` (0.95), `seconds` (how fast; 0.1),
`releaseSeconds` (0.22), `tooltip` (optional GameObject to show while hovered), `pulseAmount` (0.06), `pulseSeconds`
(0.6).

| Where | hoverScale | tooltip |
|---|---|---|
| `UI_Button.prefab` (so every copy has it: menu, results, pause, settings, Back buttons) | 1.08 | — |
| Main (Play) | 1.06 (it is already big) | — |
| Mode cards (Kembara, Cabaran) | 1.05 | — |
| Menu icon buttons (?, trophy, podium, gear) and the Quit X | 1.12 | their `Tooltip` child |
| Mode panel X, HUD pause button | 1.12 / 1.08 | — |
| `UI_GuideCard.prefab` (Recycling Guide cards) | 1.05 (the cards are only 10 px apart) | — |

On 17 Oct 2026 every one of the 28 buttons in the 7 scenes had exactly one `HoverFeedback`, plus the 36
Recycling Guide cards created at run time.

**Adding a new button:** use `UI_Button.prefab` and it already has the component. For a button made from
scratch, add `HoverFeedback` once. If the button is a copy of a prefab that already has it, **don't** add a
second one: two copies fight over the size and the button jitters.

### 10.5 Required GameObjects and Inspector references (MainMenu scene)

| GameObject | Component | Inspector references |
|---|---|---|
| `MainMenuInstaller` | `MainMenuInstaller` | view = `MainMenuCanvas` |
| `MainMenuCanvas` | `MenuIdleMotion` (v1.4, D37) | title = `Title`; bins = `BinsDecor/Bin1..4` (pivot at the bottom centre, so they rock on the ground); playButton = `MenuButtons/PlayButton`'s `HoverFeedback`; titleFloatPixels 6, titleFloatSeconds 4, wiggleEverySeconds 3–5, wiggleDegrees 6, wiggleSeconds 0.6, pulseEverySeconds 4 |
| `MainMenuCanvas` | `MainMenuView` | playButton = `MenuButtons/PlayButton`; howToPlayButton = `MenuButtons/HowToPlayButton`; recyclingGuideButton, achievementsButton, leaderboardButton, settingsButton = `IconButtons/…`; quitButton = `QuitButton`; versionLabel = `VersionLabel`; modePanel = `ModePanel`; journeyButton, challengeButton, modeCloseButton = `ModePanel/Card/…` |
| `IconButtons` | `RectTransform` | top right, at (−30, −30), 560 × 130. The four icons are 110 × 110, 140 px apart: ? at −485, trophy −345, podium −205, gear −65 |
| `IconButtons/RecyclingGuideButton`, `AchievementsButton`, `LeaderboardButton`, `SettingsButton`, and `QuitButton` | `Image` (`PH_Circle`, #8FC9E6), `Button`, `UiClickSound`, `HoverFeedback` (tooltip = its `Tooltip`) | children: `Icon` (`PH_Question` / `PH_Trophy` / `PH_Podium` / `PH_Gear` / `PH_Cross`, #263D4C); `Tooltip` (off by default) → `Label` with `LocalizedText` (`menu.recyclingGuide` / `menu.achievements` / `menu.leaderboard` / `menu.settings` / `menu.quit`) |
| `Title` | TMP text ("RECREO", 200 pt) | centre anchor at y 290 (was 330 before v1.4: moved down 40 px so the ? icon doesn't touch it at 16:9) |
| `ModePanel` (off by default) | `Image` (55 % black, blocks clicks), `CanvasGroup`, `PopupPanel` (card = `Card`) | `Card` → `Title` (`menu.chooseMode`), `JourneyButton` (`Name` = `menu.journey`, `Description` = `menu.journeyDesc`), `ChallengeButton` (`menu.challenge`, `menu.challengeDesc`), `CloseButton` (`Icon` = `PH_Cross`) |

`PlayButton` and `HowToPlayButton` are copies of `UI_Button.prefab`. The four icon buttons were **unpacked**
(no longer linked to the prefab), because their children had to change, which a prefab copy doesn't allow.
So restyling `UI_Button` doesn't change them.

### 10.6 Version label

The main menu shows the game's version at the bottom left ("v1.3"). `MainMenuController` builds it with
`text.Format("menu.version", Application.version)`, and `Application.version` is whatever is typed in
**Player Settings → Version**. Nothing in the code needs to change for a new version (decision D23).

**Current values (29 Oct 2026):** Version **1.4**, Android Bundle Version Code **5**.

| Version | Date | What it contains |
|---|---|---|
| v1.0 | 7 Oct 2026 | First playable prototype |
| v1.1 | 11 Oct 2026 | Adults 18+, four Malaysian bins, timer, achievements, Malay / English, facts |
| v1.2 | 11 Oct 2026 | Contamination rate, Recycling Guide, Challenge mode, real-life settings, harder levels |
| v1.3 | 17 Oct 2026 | New main menu, lower bins, items that appear and disappear (feedback at the bins, names on hover, countdown, streak), item photos, sound effects |
| v1.4 | 29 Oct 2026 | Music, UI animation and Reduce animations, personal bests and ranks, bin meters, Challenge combo and golden item, nickname and leaderboard, pause Restart and Settings, sound sliders |

**How to change the version yourself:**
1. In Unity, open **Edit → Project Settings…** and pick **Player** in the list on the left.
2. At the top of the Player page, find **Version** (just under Company Name and Product Name). Type the new number
   without the "v", for example `1.4`. This one field is used by every platform (Windows, Web and Android).
3. **Android only:** click the Android tab (the robot icon), open **Other Settings**, and under *Identification*
   raise **Bundle Version Code** by one (4 → 5). Android refuses to install an update whose code isn't higher than
   the one already installed. It is never shown to players.
4. Save with **File → Save Project** (Project Settings are saved to `ProjectSettings/ProjectSettings.asset`).
5. Press Play in `MainMenu` and check the bottom-left label shows the new number. Builds made after this carry the
   new version too.
6. Record it: add a row to the version table in `DEVELOPMENT_LOG.md` §A3 (and to the table above).

**When to use which number:** go up by 0.1 (1.3 → 1.4) for a set of changes you would show your supervisor or
testers; save 2.0 for the final submitted version if you like. There is no need to change the version for every
small fix: change it when you make a build for other people, so the label tells you which build they played.

**If the label is wrong:** it still shows the old number → the project wasn't saved, or the Editor was in Play Mode
when you typed (Play Mode changes to Project Settings are kept, but check the field after stopping). It shows
`menu.version` → the text key is missing from a string table (`ContentTests` would fail).

### 10.7 Design decisions, limits and failure cases

- **Play asks for a mode first,** so there is one clear starting point and both modes are explained before
  playing.
- **Corner icons for the less-used screens.** Because "?" usually means help, every icon shows its name on
  hover.
- **Grow on hover** as well as the existing colour tint (a slight darkening): a size change is easier to
  notice.
- **Limitation:** on touch screens the icon names only appear while the icon is pressed.
- **Limitation:** there is no keyboard or controller navigation (for example, Esc doesn't close the mode
  panel).
- **Failure case:** if `modePanel`, `journeyButton`, `challengeButton` or `modeCloseButton` is empty in the
  Inspector, `MainMenuView.Awake` throws a `NullReferenceException` and no menu button works.

### 10.8 How to test and debug

1. Play from `MainMenu`: Main in the centre, Cara Bermain under it, four round icons at the top right, an X
   at the bottom right, `v1.3` at the bottom left.
2. Move the mouse over each icon: it grows and shows its name.
3. Main → the "Pilih Mod" panel. Hover a card (it grows). X → the panel closes.
4. Main → Kembara → Level 1. Back to the menu (Pause → Menu) → Main → Cabaran → Challenge.
5. In a level, Pause and hover Resume: it still grows while the game is paused.

| Problem | Check |
|---|---|
| Main does nothing | `MainMenuView.modePanel` is assigned; Console for a `NullReferenceException` |
| A button doesn't grow | it has a `HoverFeedback`; its `Image` has Raycast Target on; the button is interactable |
| A button jitters or grows twice | it has two `HoverFeedback` components; remove the extra one |
| Text sits on top of an icon | the `Label` must be inside `Tooltip`, not directly under the button |
| A tooltip never shows | `HoverFeedback.tooltip` is empty |

### 10.9 Verification

| Check | Status |
|---|---|
| Layout, hover on the gear with its name, mode panel open and close, Kembara → Level 1, Cabaran → Challenge, the three icons open their screens, hover while paused | ✅ 17 Oct 2026 |
| Quit X in the Editor (logs the message) | ✅ 17 Oct 2026 |
| Four icons with the podium; the title clear of them at 16:9; podium → Leaderboard | ✅ 25 Oct 2026 (screenshots) |
| Idle motion (title 284–296, Play pulse 1.06, a bin 5.3°) and the press and spring-back | ✅ 25 Oct 2026 (values read) |
| Quit closes the Windows build (TC07) | ⚠️ |
| The new menu in Malay (the Editor was set to English during the test) | ⚠️ |
| Press feedback on a touch screen | ⚠️ |

---

## 11. How to Play

Scene `HowToPlay`. `HowToPlayController` fills four `CategoryCardView`s (Card_Paper, Card_PlasticMetal,
Card_Glass, Card_General) with each bin's name, sentence and colour. The `Instructions` text (key `howto.steps`)
has four steps: items appear and vanish if left; drag each to the right bin; point at or tap an item to see its
name; first try scores most, finishing fast gives a time bonus. It sits on the left (1180 × 270, auto-size
28–36 pt). `ExampleItem` is a copy of `UI_ItemCard` showing the newspaper photo, with no controller: you can drag
it and it always glides home, because nothing handles the drop. Its caption "Cuba seret saya!" is centred under
it. Back → main menu. Layout ✅ 17 Oct 2026; dragging the example ✅ 11 Oct 2026 (v1.1).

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
| `personalBests` | each level's best total and best stars, as `level:total:stars;…` (e.g. `1:97:3;2:166:3`) | `PlayerPrefsPersonalBestStore` | Yes |
| `audio.musicVolume`, `audio.sfxVolume` | the player's volumes, 0–1 (default 1) | `AudioService` | No |
| `leaderboard.challenge` | the top 10 Challenge scores as JSON (`{"entries":[{"nickname":…,"score":…,"dateTicks":…,"order":…}]}`) | `PlayerPrefsLeaderboardStore` | **No** (Settings → Clear leaderboard) |
| `player.nickname` | the player's nickname (empty or missing = none) | `PlayerPrefsPlayerProfileStore` | Yes |
| `journey.finished` | 1 once Level 3 has been finished on this device | `PlayerPrefsPlayerProfileStore` | Yes |
| `settings.reduceMotion` | 1 when Reduce animations is on (missing = off) | `MotionSettingsService` | No |

**Where PlayerPrefs live:** Windows build: the registry, `HKEY_CURRENT_USER\Software\DefaultCompany\Recreo`.
Editor: a separate place under `…\Unity\UnityEditor\DefaultCompany\Recreo`, so Editor progress and build
progress are separate. Web build: the browser's storage for that site. Android: the app's private storage.

**To start fresh while testing:** Settings → Reset progress (and Clear leaderboard). To reset the language as well,
use **Edit → Clear All PlayerPrefs** in the Editor.

---

## 14. Tags, layers, Animator and physics

- **Tags and layers:** none are used. Everything is found through Inspector references.
- **Animator:** not used; there are no Animator Controllers or parameters. All movement is done by
  `UiTween` coroutines (`Run`, `Fade`, `ScaleTo`, `Scale`, `Move`, `MoveAndScale`, `Shake`, `PulseAlpha`, and
  `MoveUnscaled` for the toast, `CountUp` for numbers), `PopupPanel` for pop-up panels, `SceneLoader` for the scene
  fade, and the small motion components `HoverFeedback`, `MenuIdleMotion` and `ListStagger`, all shaped by the `Ease`
  curves (section 3.8). No animation packages (such as DOTween) are used.
- **Physics:** none. No colliders or Rigidbodies; drag and drop goes through the UI EventSystem and each
  Canvas's GraphicRaycaster.

---

## 15. Unit tests

Run them from **Window → General → Test Runner → EditMode → Run All**. 226 tests, all passing on 25 Oct 2026.

| Test class | Tests | Covers |
|---|---|---|
| `LevelModelTests` | 15 | order, retry, points, guide timing, misses, completion, accuracy |
| `ItemFieldTests` | 8 | first item, gaps, the maximum on screen, expiry, held items, freed places, empty field, new settings, stop |
| `SpawnPositionsTests` | 4 | inside the area, outside blocked areas, distance from other items, crowded fallback |
| `StreakCounterTests` | 2 | grows on first tries, restarts on a retry or reset |
| `ScoringTests` | 16 | points table, stars, `ScoreModel` |
| `LevelTimerTests` | 18 | countdown, pause, stop, time-up once, bonus, format, extra time |
| `LevelResultTests` | 4 | total, no bonus after time-up, stars ignore time, missed items |
| `ContaminationTests` | 10 | percentages and rounding, level drop counts, `LevelResult` |
| `BinContaminationTests` | 6 | an empty bin is at 0; each bin counts only its own drops; a wrong drop counts against the bin it went into; a missed item is not a drop; Challenge records per bin; a new level starts clean |
| `ChallengeModelTests` | 9 | Challenge rules, misses, difficulty steps |
| `ChallengeComboGoldenTests` | 12 | combo from the 6th first-try sort and its points total; active after 5 in a row with the time bonus unchanged; ended by a wrong drop, a miss, a later-try sort; no golden item before 5 sorts; the chance decides; never two at once; stays after a wrong drop, leaves when missed; golden +20 and +3 s; +30 in a combo; a golden item's mistakes cost one life and earn nothing later |
| `ShuffleBagTests` | 4 | rounds, reshuffle, no repeats, empty pool |
| `RecyclingGuideTrackerTests` | 6 | unlock rules |
| `AchievementTrackerTests` | 26 | all 10 achievements; a miss breaks the streak; a retried level counts once |
| `LocalizerTests` | 9 | language lookup and fallback |
| `GuideMessageTests` | 3 | the guide sentence |
| `EventBusTests` | 2 | publish / unsubscribe |
| `EaseTests` | 4 | every easing curve starts at 0 and ends at 1; out-curves start fast, `InCubic` slow; `OutBack` overshoots a little |
| `ContentTests` | 20 | the real data: text in both languages, items and their pictures, levels and their spawn settings, catalogs, Challenge facts, the rank titles (`RankConfig`: starts at 0, goes up, every title has text, 9 stars at most), keys in scenes |
| `RankTitleTests` | 9 | the title at every boundary (0, 2/3, 5/6, 8/9), the rank goes up with each title, 9 stars at most |
| `NicknameRulesTests` | 14 | valid nicknames; wrong lengths, empty and spaces only rejected; symbols rejected; trimming before the length check |
| `LeaderboardTests` | 15 | order and rank; top 10; one row per nickname ignoring case; a worse or equal score ignored; both tie rules; 0 ignored; JSON round trip; damaged saves; joining (Journey not finished, no nickname, placed and saved, not placed and not saved) |
| `PersonalBestsTests` | 10 | a first finish with points is a new best (without points it isn't); a worse result never lowers a best; total and stars kept separately; an equal total isn't new; nothing saved when nothing changes; the star total; reset; the saved text written and read back, damaged parts skipped |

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
| A scene change isn't kept | the scene wasn't saved, or a change to a prefab copy wasn't recorded as an override | File → Save; for prefab copies change values in the Inspector (or record them from code) |
| A bin's name is missing or sits under the bin | `Label` must be inside the bin's `NameTag`; the tag must be the last child so it draws on top of the can |
| A pop-up panel appears with no animation | it has no `PopupPanel`, or its `CanvasGroup` is missing | section 3.8 |
| A pop-up panel stays see-through, or its card stays small | its `PopupPanel.card` is empty, or the coroutine was stopped because a parent was switched off | assign **Card**; open the panel with `PopupPanel.SetOpen` |
| The screen stays dark after a click, or clicks do nothing for a moment | the scene fade is running (0.5 s); if it never ends, the scene name is not in Build Settings (Console error) | section 3.4 |
| A row of buttons looks shifted to the right, or one sticks out of its card | the buttons are wider than their layout group | widen the group (section 2, layout components) |
| A button jitters, or grows on hover more than others | two `HoverFeedback` components on one button | keep one (section 10.4) |
| Items don't appear, or never vanish | the countdown hasn't finished, the game is paused, or a slot on the installer is empty | section 5.16 |
| A bin meter never appears | nothing has been dropped into that bin yet (by design), or `BinView.meter` is empty on `UI_Bin` | section 5.9 |
| A bin meter shows the percentage but the bar doesn't move | the game is paused (the bar uses game time), or `meterFill`'s pivot isn't on the left | section 5.9 |
| A sound doesn't play | its `AudioConfig` slot is empty, or (Web) the browser waits for the first click | fill the slot; click once in a browser |
| An achievement or card "won't unlock" | it was already unlocked earlier on this device | Settings → Reset progress, then try again |
| "Rekod baharu!" never shows | the level's best is already higher on this device | Settings → Reset progress clears the bests |
| No sound at all, or no music | a volume slider is at 0 % (Settings, or the pause menu's settings card) | move it up; the volumes are not cleared by Reset |
| The end card says "finish Journey" although you did | Reset progress was used since (it clears the Journey mark), or Level 3 was left before its results | finish Level 3 again |
| My score isn't on the leaderboard | it was 0, it didn't beat your nickname's best, or it was below the 10th row | section 6.10 |
| The nickname pop-up's Simpan stays grey | the nickname is under 3 or over 12 characters, or has a symbol | section 6.10 |
| Nothing animates anywhere (panels just appear, scene changes cut) | Reduce animations is on | Settings → clear the Kurangkan animasi box |
| The results buttons can't be clicked | the reveal is still running (about 1.5 s), or `buttonsGroup` is empty on `ResultsView` | tap the card to skip; section 5.12 |
| A list's items stay invisible | the container has no `CanvasGroup`, or something stopped the screen's coroutines | section 3.8 (list stagger) |
| Restart leaves old cards on screen | `SortingController.Abort` wasn't called (the installer's `RestartRequested` wiring) | section 5.13 |
| Something changed by mistake | — | `git restore <file>` puts back the last committed version |

**Useful habits:** keep the Console open while playing (errors show in red); select a GameObject while
playing to see its live values in the Inspector; run the unit tests after every code change.

---

## 17. Change log for this file

| Date | What changed in the game | Files | Notes |
|---|---|---|---|
| 2026-10-25 | **Reduce animations is a checkbox** (the developer's request): "[ ] Kurangkan animasi", ticked = on, instead of a button reading "Hidup" / "Mati". Ticking makes the click sound. Sections 3.5, 9 and 16 updated | Changed: `SettingsView` (`Toggle`, `ReduceMotionChanged(bool)`), `SettingsController`, `UiClickSound` (works on a `Toggle` too), `TextKeys` (`SettingsOn` / `SettingsOff` removed). Assets: `Settings.unity` (`ReduceMotionToggle` replaces `ReduceMotionButton`), both string tables (`settings.on` / `settings.off` removed, 191 each) | Same view → controller → service path as before. 226 / 226 tests. Seen in Play Mode in English and Malay |
| 2026-10-25 | **v1.4 step 6: the rest of the animations, Reduce animations and new sounds (D37).** Buttons squash when pressed and spring back; the main menu's title floats, a bin wiggles and Play pulses; the countdown punches and fades; the score counts up, the lives flash and shake, the clock pulses in its last 10 s; the results card reveals the total, stars, badges and buttons in order (tap to skip); lists come in one by one; the Guide's detail fades in. Reduce animations (Settings) makes every UI tween instant and the scene change a cut, without hiding information or changing gameplay timings. Five sounds added (star, new best, rank up, combo, golden item). Sections 2, 3.1–3.5, 3.8, 5.8, 5.12, 5.14, 5.17, 6.4, 6.8, 7.4, 8.2, 9, 10.4, 10.5, 10.9, 13, 14, 16 updated | New: `Core/Motion/MotionSettingsService.cs` (`IMotionSettings`, `MotionPreference`), `MainMenu/MenuIdleMotion.cs`, `Common/ListStagger.cs`. Changed: `SceneLoader`, `UiTween`, `HoverFeedback`, `BinView` (the points text doesn't rise with Reduce animations), `CountdownView`, `HudView`, `ScoreController`, `ResultsView`, `LevelFlowController`, `ChallengeController`, `GameplayEvents` (+3 messages), `AudioConfig` (+3 slots), `GameAudio`, `RecyclingGuideView`, `SettingsView`, `SettingsController`, `SettingsInstaller`, `TextKeys`; `UNITY_ARCHITECTURE.md` §13. Assets: `Systems.prefab`, `UI_ResultsPanel.prefab`, `MainMenu`, `Achievements`, `Leaderboard`, `RecyclingGuide`, `Settings` scenes, `AudioConfig.asset`, 5 sounds in `Audio/SFX/`, both string tables (+3, 193 each) | Views still only show things; the results reveal reports its moments through C# events and `LevelFlowController` publishes them for `GameAudio`. The setting is a Core service on the Systems prefab; `UiTween` reads it (an allowed exception, like `LocalizedText`). 226 / 226 tests. Checked in Play Mode by reading the animated values frame by frame; not yet watched by eye or heard |
| 2026-10-25 | **v1.4 step 5: nickname and device-only Challenge leaderboard (D41).** Finishing Level 3 marks Journey as finished; Selesai then opens a nickname pop-up (3–12 letters, numbers or spaces). Challenge scores of players with a finished Journey and a nickname go on a top-10 leaderboard kept on the device; the end card shows the place or how to join. New Leaderboard screen and main-menu podium icon (title moved down 40 px); Settings has Clear leaderboard; Reset progress clears the nickname and Journey mark and keeps the leaderboard. New section 6.10; sections 1.2, 1.4, 1.6, 2 (text box, JSON, LINQ, enum and switch, case-insensitive compare), 3.1–3.3, 5.12, 5.14, 5.17, 6.3–6.5, 6.8, 9, 10, 13, 15, 16 updated | New: `Features/Leaderboard/` (`NicknameRules`, `LeaderboardModel`, `LeaderboardStores`, `LeaderboardSubmission`, `NicknamePanelView`, `LeaderboardRowView`, `LeaderboardView`, `NicknamePrompt`, `LeaderboardController`, `LeaderboardInstaller`), `NicknameRulesTests`, `LeaderboardTests`, `Art/Placeholder/PH_Podium.png` (generated). Changed: `SceneNames`, `TextKeys`, `SystemsInstaller`, `ResultsView`, `MainMenuView`, `MainMenuController`, `LevelFlowController`, `GameplayInstaller`, `ChallengeController`, `ChallengeInstaller`, `SettingsView`, `SettingsController`, `SettingsInstaller`, `TestData`. Assets: `UI_NicknamePanel.prefab`, `UI_LeaderboardRow.prefab`, `Leaderboard.unity` (new, Build Settings 7); `UI_ResultsPanel.prefab` (LeaderboardLabel), `MainMenu`, `Gameplay`, `Settings` scenes, both string tables (+18, one reworded; 190 each) | The rules are plain C# models (tested); two new stores registered by `SystemsInstaller` like the others; the Journey flow and Challenge controller use them through their constructors; no new EventBus messages. The leaderboard store is deliberately not in the Reset list. 226 / 226 tests. Seen in Play Mode in English and Malay; phone keyboards not yet tested |
| 2026-10-24 | **v1.4 step 4: Challenge combo and golden item (D40).** From 5 first-try sorts in a row, each further first-try sort scores +15 ("Kombo!" under the streak, bigger points text); a wrong drop, a miss or a later-try sort ends it. After 5 sorts, a new item has a 1-in-12 chance of being golden (never two at once): gold frame, orange glow, a sparkle; first try +20 (+30 in a combo) and +3 s, gold points text. The end card adds the golden line. All numbers in `ChallengeConfig`. New section 6.9; sections 3.3, 3.5, 4, 5.5, 5.14, 6.2–6.5, 15 updated | New: `ChallengeComboGoldenTests`, `Art/Placeholder/PH_Glow.png` (generated). Changed: `ChallengeModel` (+`ChallengeSortResult`), `ChallengeConfig`, `ChallengeController`, `ChallengeEvents` (+2 messages), `FieldItem` (`IsGolden`), `ItemFieldPresenter` (`MarkGolden`, `Accept` kind), `BinView` (`Bonus`, `Golden`), `DraggableItemView` (`SetGolden`), `StreakView` (combo label), `ResultsView` (golden line), `AudioConfig` and `GameAudio` (2 empty slots), `TextKeys`. Assets: `ChallengeConfig.asset`, `UI_ItemCard.prefab` (Glow, Sparkle), `UI_ResultsPanel.prefab` (GoldenLabel), `Challenge.unity` (ComboLabel), both string tables (+2, 172 each) | The rules live in `ChallengeModel` (tested with a fixed golden roll); the controller asks the model and tells the views; the sounds go through two new EventBus messages. The levels don't change. 197 / 197 tests. Seen in Play Mode in English and Malay; the golden chance was forced for the test |
| 2026-10-24 | **v1.4 step 3: contamination meter on each bin (D39).** Each bin shows its own contamination rate during play (wrong drops into it ÷ all drops into it) in a small pill above its name tag: a bar from green to red and the percentage, animated with the bounce or shake; hidden until the first drop into the bin; reset at the start of each level, retry, restart and Challenge run. Works in both modes; the results card's overall rate is unchanged. Sections 1.2 (the developer's 3D assets folder, not used yet), 2 (pivot), 5.6, 5.9, 5.14, 6.6, 15, 16 updated | New: `Gameplay/Model/BinContamination.cs`, `BinContaminationTests`. Changed: `BinView`, `LevelModel`, `ChallengeModel`, `SortingController`, `ChallengeController`, `LevelFlowController`, `TextKeys`. Assets: `UI_Bin.prefab` (`Meter`), both string tables (+`bin.contamination`, 170 each) | The rule lives in the models (`PerBin`), the controllers pass the rate to the bin view, and the view only draws it. 185 / 185 tests. Seen in Play Mode in a level and in Challenge; not yet on a phone |
| 2026-10-22 | **v1.4 step 2: personal bests and rank titles (D38), plus the developer's requests: pause menu Restart and Settings (D42), results buttons Menu / Retry / Next (D43), sound sliders (D44).** Each level keeps its best total and best stars; the results card shows "Terbaik", a "Rekod baharu!" badge and a "Naik pangkat!" badge; the Achievements screen shows the rank title and best stars; Reset clears the bests. The pause card has Resume, Restart, Settings, Menu; Restart starts the level (or a Challenge run) again; Settings opens a card with the volume sliders. The Settings screen has Music and Sound-effects sliders, saved on the device. New section 5.18; sections 1.2, 2, 3.2, 3.5, 3.8, 4, 5.12–5.14, 5.17, 6.5, 6.8, 8, 9, 13, 15, 16 updated | New: `Data/RankConfig.cs`, `Features/Progress/Model/PersonalBests.cs`, `PersonalBestStore.cs`, `RankTitle.cs`, `Common/AudioSettingsView.cs`, `AudioSettingsController.cs`, `RankTitleTests`, `PersonalBestsTests`. Changed: `AudioService`, `PauseView`, `PauseController`, `SortingController` (`Abort`), `LevelFlowController` (`Restart`, bests), `ResultsView`, `GameplayInstaller`, `ChallengeInstaller`, `AchievementsView` / `Controller` / `Installer`, `SystemsInstaller`, `SettingsInstaller`, `SettingsController` (comment), `TextKeys`, `TestData`, `ContentTests`. Assets: `RankConfig.asset`, `UI_AudioSettings.prefab` (new), `UI_PausePanel.prefab`, `UI_ResultsPanel.prefab`, `Gameplay`, `Challenge`, `Settings`, `Achievements` scenes, both string tables (+13 keys, 169 each) | Restart reaches the scene's flow through a `PauseController.RestartRequested` event wired by the installer, so the pause controller doesn't know levels from Challenge. Personal bests are a new service registered by `SystemsInstaller`, like the other stores. 179 / 179 tests. Seen in Play Mode in English and Malay (5.17, 5.18, 6.8, 9) |
| 2026-10-22 | **v1.4 step 1: easing, scene fade, pop-up panels** (D37). New `Ease` curves (Core); `UiTween` rebuilt on one `Run` routine with easing and a real-time option (old tweens unchanged), plus `Fade` and `ScaleTo`; scene changes fade out and in (`SceneLoader`, `Systems/Overlay/SceneFade`), with clicks blocked and double loads ignored; the mode choice, pause, results and reset-confirmation panels pop in and out (`PopupPanel`); Pause → Menu keeps the game frozen under the fade. New section 3.8; sections 1.2, 1.5, 2, 3.1, 3.4, 5.12–5.14, 9, 10.2, 10.5, 14, 15, 16 updated | New: `Core/Motion/Ease.cs`, `Common/PopupPanel.cs`, `Tests/EditMode/EaseTests.cs`. Changed: `UiTween`, `SceneLoader`, `MainMenuView`, `PauseView`, `ResultsView`, `SettingsView`, `PauseController`. Assets: `Systems.prefab` (SceneFade), `UI_ResultsPanel.prefab`, `UI_PausePanel.prefab` (CanvasGroup + PopupPanel), `MainMenu.unity` (ModePanel), `Settings.unity` (ConfirmPanel) | Views still only show things: they call `PopupPanel.SetOpen` instead of `SetActive`; no controller or model changed except `PauseController` (one line). 159 / 159 tests. Seen in Play Mode through values read back and screenshots; not yet watched by eye |
| 2026-10-22 | **Background music** (v1.4 work, step 0; finishes the 19 Oct update): the three music slots now hold CC0 loops by MintoDog (menu: Cozy Puzzle Title; levels: Cozy Puzzle In-Game 2; Challenge: Sci-fi Puzzle In-Game 1), imported as Streaming / Vorbis. Sections 1.2, 3.5, 4 and 6.6 updated | `Audio/Music/` (3 new `.ogg` files), `Data/Config/AudioConfig.asset` | No code change: `GameAudio.OnSceneLoaded` already picks the slot per scene. Seen in Play Mode: each scene plays its own track and the menu track carries on between menu screens. Not yet listened to by the developer |
| 2026-10-22 | **Level 2 fact** (D36), to match the refined report (Chapter 2 §2.1.2): "Malaysia produces an estimated 38,427 tonnes of solid waste a day, about 1.17 kg per person." (BM draft: "Malaysia menghasilkan anggaran 38,427 tan sisa pepejal sehari, iaitu kira-kira 1.17 kg bagi setiap orang."); source MIDA (2021), was Zainal (2024). Section 5.12 now explains where the facts live, the size of the fact line and how to change a fact; 5.17 updated | Both string tables (`fact.level2`), `Levels/Level_2.asset` (`factSource`) | No code change. Data only, so it reaches the results card and the Challenge end screen through the existing `LevelData` → `LevelFlowController` / `ChallengeConfig` → `ChallengeController` path. 155 / 155 tests. Seen in Play Mode in both languages; defect 10 (results buttons) and "Ulang Tahap" also checked |
| 2026-10-18 | **Fix:** the results buttons (Next Level, Retry Level, Menu) were shifted right, with Menu sticking out of the card. The `Card/Buttons` row was 900 px wide but the three buttons need 1020 px; it is now 1040 px. Sections 2, 5.12 and 16 explain the layout rule | `UI_ResultsPanel.prefab` | Found by the developer while beta testing (defect 10). Not yet re-checked in Play Mode |
| 2026-10-18 | No game change. Section 3.5 now explains background music (which slot plays in which scene, how to add a track, volume, where to find free sounds and how to record their licence); 10.4 and 5.17 updated for the hover sound and Retry Level | `GAME_SYSTEMS.md`, `UNITY_ARCHITECTURE.md` (worked example brought up to date), `DEVELOPMENT_LOG.md` | — |
| 2026-10-18 | **Every sound has a slot** (D35) and **Retry Level** (D34). `AudioConfig` now has 22 slots in groups (music, buttons, items, clock and rounds, progress), each with a tooltip; new slots: challenge music, hover, item appear, pick up, guide, item warning, streak, clock low, time up, Challenge over, new record, achievement, Recycling Guide card (9 filled with Kenney CC0 sounds, 4 left empty on purpose). Results card: "Ulang Tahap" restarts the same level. `AchievementTracker` counts finished and 3-star levels by level number. Sections 2, 3.3, 3.5 (rewritten, with how to change a sound), 4, 5.3, 5.12, 5.14, 5.16, 8, 15 updated | Changed: `AudioConfig`, `GameAudio`, `GameplayEvents` (6 new messages), `HoverFeedback` (`UiHovered`), `AchievementToastController` (`AchievementShown`), `ItemFieldPresenter`, `SortingController`, `ChallengeController`, `TimerController`, `ResultsView`, `LevelFlowController`, `AchievementTracker`, `AchievementTrackerTests` (+3). Assets: `AudioConfig.asset`, `UI_ResultsPanel.prefab` (RetryButton), both string tables (+`results.retry`, 156 entries), 9 sounds in `Audio/SFX/` | Sounds still go only through EventBus → `GameAudio`, so no gameplay script knows about audio. 155 / 155 tests. Seen in Play Mode: Retry restarts Level 1; the new messages fire. Not yet listened to |
| 2026-10-17 | **Version 1.3** (developer's decision): Player Settings → Version 1.3, Android Bundle Version Code 4; the menu shows "v1.3". The plastic food container photo was swapped for a clearer one (a clear container with an orange lid). Section 10.6 now explains how to change the version yourself | `ProjectSettings/ProjectSettings.asset`; `Art/Placeholder/Items/Item_plastic_food_container.jpg` | No code change. "v1.3" seen on the main menu in Play Mode |
| 2026-10-17 | **Items appear and disappear** (D27–D33): items pop up at random free spots, several at once, and vanish if not sorted in time (blinking red for the last 2 s); a missed item shows its right bin and flies into it; harder levels have more items at once and shorter lifetimes; Challenge uses the same field, a miss costs a life and the run speeds up every 5 sorts; feedback moved from a popup to the bins ("+10" bounce, "Salah" shake, "Terlepas!"); hover or tap shows an item's name in a bubble; "3, 2, 1, Mula!" before each level and run; a streak message; 7 CC0 sound effects; 36 item photos; "Terlepas: N" on the results. Sections 1, 2, 3.3, 3.5, 3.7, 4, 5 (rewritten), 6 (rewritten), 8, 11, 15, 16 updated | New: `ItemField`, `FieldItem`, `SpawnPositions`, `StreakCounter`, `ItemFieldPresenter`, `ItemLayerView`, `StreakView`, `CountdownView`, 4 test classes. Changed: `LevelModel`, `LevelResult`, `SortingController`, `LevelFlowController`, `GameplayInstaller`, `DraggableItemView`, `BinView`, `ResultsView`, `GameplayEvents`, `ChallengeModel`, `ChallengeController`, `ChallengeInstaller`, `LevelData`, `ChallengeConfig`, `AudioConfig`, `TextKeys`, `AchievementTracker`, `GameAudio`, tests. Assets: `UI_ItemCard`, `UI_Bin`, `UI_ResultsPanel`, `Gameplay`, `Challenge`, `HowToPlay`, the 3 levels, both string tables, `AudioConfig`, 36 item assets; `Art/Placeholder/Items/` (36 photos), `Audio/SFX/` (7 sounds) | Gameplay still reports through views → controllers → models; new cross-feature news goes through two new EventBus messages (`ItemMissed`, `CountdownTicked`), so Audio and Achievements react without the gameplay code knowing them. `FeedbackView` / `UI_FeedbackPopup` are no longer used. 152 / 152 tests; Play Mode checks in 5.17 and 6.8; sounds not yet listened to |
| 2026-10-17 | **Lower bins, no green ground** (D26): removed the `Ground` strip from Gameplay and Challenge; bins lowered so the bottom quarter of each can is off-screen; the name moved from under the bin to a white tag in the middle of the can (a stand-in for the logo the final art will have). Sections 5.8, 5.11, 5.12, 6.5 and 16 updated | `UI_Bin.prefab`; `Gameplay.unity`, `Challenge.unity` | No script changes; `BinView` and `Bins.Setup` work as before because the `Label` object is the same, just moved. Verified in Play Mode (levels and Challenge; the guide's glow) |
| 2026-10-17 | **Main menu redesign** (D24, D25): Play opens a mode choice (Kembara / Cabaran); How to Play under Play; ?, trophy and gear icons at the top right; Quit as an X at the bottom right; every button grows on hover (new `HoverFeedback`), icon buttons show their name. Sections 1.5, 1.6, 2, 10 and 16 updated | `MainMenuView.cs`, `MainMenuController.cs` (changed); `HoverFeedback.cs` (new); `MainMenu.unity`, `Gameplay.unity`, `Challenge.unity` (pause button), `UI_Button.prefab`, `UI_GuideCard.prefab`; `PH_Trophy`, `PH_Gear`, `PH_Question` (new icons); both string tables (+4 keys) | Integrates through the existing view → controller → `ISceneLoader` path; no new events or services. Verified in Play Mode (10.9); not yet seen in Malay or on touch |
| 2026-10-17 | No game change. Created this file, describing v1.2 as built (commit `17e1edc`). Fixed a code comment in `RotateDeviceOverlay` that pointed to an old planning note | `GAME_SYSTEMS.md` (new), `CLAUDE.md` (the rule to keep this file in sync), `Assets/_Project/Scripts/Features/Common/RotateDeviceOverlay.cs` (comment only) | Verification marks come from the Play Mode checks recorded in `DEVELOPMENT_LOG.md` §A10 |
