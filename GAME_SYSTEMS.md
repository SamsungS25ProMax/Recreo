# Recreo Game Systems

How every part of Recreo works, written for a developer who is still learning Unity and C#. It describes
the game **as it is actually built**, not as it is planned. Planned work lives in `DEVELOPMENT_LOG.md`
and the report checklist in `REPORT_CHANGES.md`.

- **Version described: v0.9.3** (23 Dec 2026, Iterations up to 109). The rest of this paragraph is history in the old numbering (D87 renumbered v1.x to v0.x): v1.6 (31 Oct 2026: End Game in the pause menu, the nickname asked on the Challenge end card,
  and four play-field extras: a Skill check quick-time event, Mystery items, Freeze with its meter, Rescue; the Skill
  check replaced the first Perfect drop on the same day, D56). v1.5 (29 Oct: the 3D items and bins, the
  timer outline, the six new items, no contamination rate) and v1.6 were committed on 3 Nov 2026 as "Recreo v1.6".
  v1.4 is Git commit `aa737ee` ("Recreo v1.4", with the v1.3 work); v1.2 is `17e1edc`. The change log at the end of this file lists
  everything since. **v1.6 was pushed to GitHub on 3 Nov 2026.** **Since 3 Nov 2026 (not committed):** visual effects
  for the 3D items and bins (D58, section 5.24), the menu look (D59, section 10.10), and on 4 Nov (D60) a toon style
  dropdown with five shaders to test (section 5.24.1), the main menu visible in Edit Mode (permanent bin rigs, section
  10.10) and tidy asset folders (section 1.2).
- **Engine:** Unity 6.3 (6000.3.25f1), 2D URP, uGUI with TextMeshPro, new Input System.
- **Builds:** Windows v1.6 in `Builds/Windows_v1.6/` (zip `Builds/Recreo_v1.6_Windows.zip`, 31 Oct 2026, for the
  developer's lecturer); how to build: section 10.6.
- **Where the code lives:** `Assets/_Project/Scripts/`. Tests: `Assets/_Project/Tests/EditMode/`.

**Verification marks used in this file**

| Mark | Meaning |
|---|---|
| ✅ | Seen working in Unity Play Mode (date given) |
| 🧪 | Covered by automatic unit tests (312 Edit Mode tests, all passing on 4 Nov 2026) |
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
10. [Main menu, Play, Journey and Challenge, and hover feedback](#10-main-menu-play-journey-and-challenge-and-hover-feedback)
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
  Art/Items/                  the 36 item pictures: Blender renders of the item models (section 5.11)
  Art/Bins/                   still pictures of the 4 3D bins, rendered in Unity (menu, How to Play; section 5.9)
  Art/Models/                 the 3D models: Items/ (36 FBX, Textures/; generated with Claude through a Blender
                              add-on and checked by the developer, D46), Bins/ (4 FBX, the developer's), Materials/
                              (the extracted URP Lit materials) (section 5.9); Dioramas/ (the 3D backgrounds exported
                              from BlenderSource/Dioramas/, D66, 5.29)
  Art/Shaders/                shaders only: ItemOutline (the timer outline, 5.9); Toon, ToonCelInk, ToonPixelCel,
                              SoftShadow, PixelSample (5.24, 5.25); LiquidFill (5.26); UiShadowed, Backdrop (10.10);
                              Diorama, DioramaView (5.29)
  Art/Materials/              materials (since 4 Nov 2026, D60): M_ItemOutline, M_SoftShadow, M_UiShadowed, M_Backdrop,
                              M_PixelSample, M_LiquidFill, M_UiSparkle, M_DioramaView; ToonStyles/ (one template per
                              toon style, 5.24.1); Fonts/ (title-shadow presets); Dioramas/<Name>/ (each diorama's own
                              DIO_Solid, DIO_Foliage, DIO_Glow, DIO_Sky, 5.29)
  Art/RenderTextures/         saved render textures: RT_MenuBin_<Category> (the main menu bin rigs, 10.10),
                              RT_PlayBin_<Category> (the play field's bin rigs, 5.9), RT_Diorama_<Name> (5.29)
  Art/PostProcessing/         URP Volume profiles: MenuPostProfile (the menus, 10.10), DioramaPost_<Name> (5.29)
  Art/Placeholder/            generated placeholder sprites and icons; Backgrounds/ has 3 CC0 photos
  Audio/SFX/                  30 CC0 sound effects by Kenney (section 3.5; list in DEVELOPMENT_LOG.md §A8)
  Audio/Music/                3 CC0 music loops by MintoDog (section 3.5)
  Data/                       ScriptableObject assets (items, levels, config, string tables)
  (moved 4 Nov 2026) the developer's Blender working folder is now BlenderSource/ at the project root, outside
                              Assets (Unity no longer imports it; the game uses the copies in Art/Models and Art/Items),
                              and the items retired on 7 Oct are in Archive/2026-10-07_retired_items/
  Prefabs/UI/                 reusable UI pieces (button, bin, item card, panels, cards, rows)
  Resources/Systems.prefab    the persistent "Systems" object (services, saved progress, overlay)
  Scenes/                     3 scenes (see 1.6)
  Scripts/
    Core/                     assembly Recreo.Core: event bus, services, scene loading (with the fade), audio,
                              localization, easing curves (Motion/Ease.cs)
    Data/                     ScriptableObject classes and key/name lists
    Features/                 one folder per feature: Gameplay, Challenge, RecyclingGuide,
                              Achievements, Progress (personal bests and ranks), Leaderboard (nickname
                              and leaderboard), Settings, MainMenu, HowToPlay, Audio, Systems, Common,
                              and since v1.8 Town (the walkable town), Tutorial and Cursors (D85)
  Editor/                     Editor-only tools (assembly Recreo.Editor, never in a build): the Configuration window
                              (Recreo → Configuration (tuning), section 4.1)
  Tests/EditMode/             unit tests (assembly Recreo.Tests.EditMode)
Assets/Settings/              the URP assets: UniversalRP (the pipeline), RendererMain (the main cameras: UI and the
                              menus' post-processing; replaced Renderer2D on 21 Nov 2026, D71, §10.13), Renderer3D (the
                              item and bin cameras), RendererDiorama (the diorama cameras, with post-processing for
                              bloom, D66)
BlenderSource/                outside Assets: the Blender working files (Recreo3DAssets/, Dioramas/) and the briefs
                              (PROMPT_bins_v3_logos_dirty_full.md, PROMPT_dioramas.md)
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
| 0 | `MainMenu` | `MainMenuInstaller` and the four screens' installers | **The menu scene** (since D70, 14 Nov 2026): the 3D town and five screens, one shown at a time (`MenuScreens`, §10.12): the main menu (title, Play (since D93 straight to the walkable town; Journey and Challenge tiles once Level 3 is finished), How to Play, four corner icons, Quit X, version label), the **Recycling Guide** (the 36 item cards, `RecyclingGuideInstaller`), **Achievements** (the 10 achievements, `AchievementsInstaller`), the **Leaderboard** (the device's top 10 Challenge scores, `LeaderboardInstaller`, §6.10) and **Settings** (language, sound sliders, Reset progress, Clear leaderboard, `SettingsInstaller`) |
| 1 | `HowToPlay` | `HowToPlayInstaller` | Four bin cards and a practice item |
| 2 | `Gameplay` | `GameplayInstaller` | The three levels; feedback appears at the bins; Pause and Results are panels |
| 3 | `Challenge` | `ChallengeInstaller` | Challenge mode; reuses the Gameplay panels |

Until 14 Nov 2026 the Recycling Guide, Achievements, Settings and Leaderboard were scenes of their own (4 to 7); since
D70 they are panels of the menu scene, so switching to them loads nothing. Their old scene files are in
`Archive/2026-11-14_menu_scenes/Scenes/`.

Every scene has a Main Camera and an EventSystem with an `InputSystemUIInputModule` (this module turns mouse and touch
input into UI events); the menu scene has one canvas per screen and the town's `BackgroundCanvas`. (Until 21 Nov 2026
each scene also had a Global Light 2D, a light for the 2D Renderer; D71 removed it, §10.13.)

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
`EventBus`, `UiTween`, `LifetimeColour`).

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
After a tool rebuilds part of a prefab, the scene copies may keep overrides that point at objects that no longer
exist; `PrefabUtility.RemoveUnusedOverrides` drops them (D92's `BinChipTool`).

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
(0,0 = bottom-left, 0.5,0.5 = centre, 0,0.5 = middle of the left edge). The menu's decorative bins have their pivot
at the middle of their bottom edge (0.5,0), so making them bigger keeps them standing on the ground.

**Coordinate spaces (`Rect`, `InverseTransformPoint`).** Every RectTransform measures positions from its own
pivot. To compare the Freeze button's area with the item layer's, `ItemLayerView` converts the button's corners
into the layer's coordinates with `InverseTransformPoint`.

**Layout components (`HorizontalLayoutGroup`, `ContentSizeFitter`).** A layout group arranges and sizes its
children; a size fitter resizes the object to fit them. Together they make the item's name bubble as wide as its
text. **Watch out:** a layout group that doesn't control its children's size only centres them when they
fit inside it. If they are wider, it starts at its left edge and lets them spill out to the right, so the row
looks shifted. Make the group at least as wide as its children plus the spacing.

**A scrolling list (`ScrollRect`, `RectMask2D`, `Scrollbar`; first used for the credits, D82).** A `ScrollRect` is a
window you can drag (or turn the mouse wheel over) to move a taller object, its **Content**, up and down. It needs
three parts: the **Viewport** (the window: a `RectMask2D` cuts off anything outside its rectangle, and a clear `Image`
lets a finger grab the list between the lines), the **Content** inside it (anchored to the viewport's top, with a
`VerticalLayoutGroup` that stacks the texts and a `ContentSizeFitter` set to Preferred Size so it grows as tall as
they are), and optionally a **Scrollbar** whose handle shows where you are. `verticalNormalizedPosition` is the place
in the list from 1 (top) to 0 (bottom); `scrollSensitivity` is how far one mouse-wheel step moves; Elastic lets the
list stretch a little past its ends and spring back. A list taller than its window scrolls; a shorter one doesn't.

**TextMeshPro (`TMP_Text`).** The text component used for every label.

**Dynamic font asset (TextMeshPro).** A TMP font asset in *Dynamic* mode draws each letter into its atlas (its
picture of letters) the first time some text needs it. In Play that happens by itself; in Edit Mode a letter it has
never drawn can show as an empty square. `TMP_FontAsset.TryAddCharacters(text, out missing)` draws a set of letters
ahead of time (D92: `BinChipTool` adds every character the game uses to Permanent Marker, which held only the logo's).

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

The next ideas came with the 3D items and bins (v1.5, section 5.9).

**Render texture and `RawImage`.** A camera normally draws to the screen. Give it a `RenderTexture` (its
`targetTexture`) and it draws into that picture instead, every frame. A `RawImage` is the UI component that shows any
texture (an `Image` only shows Sprites). So "a small camera looking at a 3D bin, drawing into a texture, shown by a
RawImage" puts a live 3D model inside a 2D UI. If the camera clears to a colour with alpha 0, the picture is see-through
around the model.

**Render pipeline renderers (URP).** `Assets/Settings/UniversalRP.asset` lists the *renderers* the cameras may use; a
renderer is the recipe a camera follows to draw a frame. All three are **Universal (Forward)** renderers, which light
3D models with ordinary lights: index 0, `RendererMain.asset`, is the default (the main cameras, the Scene view);
index 1, `Renderer3D.asset`, draws the items and bins; index 2, `RendererDiorama.asset`, the dioramas. A camera picks
one in its `UniversalAdditionalCameraData` (`SetRenderer(1)`); the main camera keeps the default. Until 21 Nov 2026
index 0 was the **2D Renderer** (made for sprites and 2D lights; it can't light 3D meshes), which is why the 3D was
filmed by separate cameras in the first place (§5.9, §10.13).

**Layers and culling masks.** Every GameObject is on one of 32 layers. A camera's *culling mask* says which layers it
draws, and a light's says which layers it lights. The 3D models live on their own layer, `Models3D` (8): the stage
cameras and lights see only that layer, and the main camera leaves it out, so nothing gets drawn twice.

**Shader and material.** A shader is a small program the graphics card runs for every pixel; a material is a shader
plus its settings (colours, numbers, textures). Changing a material changes every object that uses it, so each item
card makes its **own copy** (`new Material(outlineMaterial)`) before setting its timer value, and destroys it when the
card goes. `Shader.PropertyToID("_Fill")` turns a property name into a number once, which is faster to set every frame.

**Premultiplied alpha.** In a picture rendered over a transparent black background, the edge pixels' colours are
already multiplied by their alpha (a half-covered red pixel is stored as dark red at 50 %). Such a picture must be
blended with `One OneMinusSrcAlpha`, not the usual `SrcAlpha OneMinusSrcAlpha`, or its edges look dark. The outline
shader does this; the bin pictures were un-multiplied before being saved as PNG.

**Shaders, toon shading and global shader values (D58).** A *shader* is a small program the graphics card runs for
every pixel of a model to decide its colour; a *material* is a shader plus its settings (texture, colour, smoothness).
URP Lit, the models' own shader, shades smoothly from light to dark. *Toon shading* (also called cel shading, after
cartoon animation cels) cuts that gradient into a few flat bands, which makes simple, low-poly shapes look drawn on
purpose. Most shader values belong to one material, but a *global* value (`Shader.SetGlobalFloat`) is shared by every
material that reads it, which is how one Configuration slider changes every model at once. `new Material(shader)` and
`CopyPropertiesFromMaterial` make a copy at run time that uses another shader but keeps the values whose names match;
Unity's `??` must not be used on such objects (an unassigned Unity object is "fake null").

**Rim light and the view direction.** N·V (the dot product of the surface's normal and the direction to the camera)
is 1 where a surface faces the camera and 0 where it turns away, at the model's edges. A shader can add light where
it is low: a *rim light*, the thin bright edge photographers get from a light behind the subject.

**Cubemaps and reflections.** A *cubemap* is six square pictures, one for each direction (left, right, up, down,
front, back), like the inside of a box around a point. A shiny material looks up the colour in the direction its
reflection points. `RenderSettings.customReflectionTexture` gives a scene its own reflection cubemap; Recreo makes a
simple studio one in code (`StudioReflection`), so no image file is needed.

**Overlay or camera canvases, and post-processing (D59).** A canvas set to *Screen Space – Overlay* is drawn last,
straight onto the screen, after every camera, so post-processing never touches it. *Screen Space – Camera* makes a
camera draw the canvas, so whatever that camera does afterwards (its post-processing) applies to the UI too. The menus
use the camera mode; the levels and Challenge keep Overlay. URP's post-processing is set up with a **Volume** (a
component) that points to a **Volume profile** (an asset listing the effects, such as Color Adjustments and Bloom, each
with its own checkbox); a *global* Volume affects every camera that has Post Processing ticked.

**Prefabs, packages and third-party code (D60).** Code you didn't write goes outside `Assets/_Project`. A **package**
(Window → Package Manager, listed in `Packages/manifest.json`) lives in `Library/PackageCache` and isn't part of
`Assets` at all: Unity's Toon Shader and the DELTation shader came that way. Files copied from the internet go in
`Assets/ThirdParty/<Name>/` with their licence and a `SOURCE.md` (where, which version, when).

**Render texture assets and Edit Mode (D60).** A render texture made in code exists only while the game runs. Saved
as an asset (`.renderTexture`) it can be assigned in the Inspector, so a RawImage shows it in Edit Mode too. Its
picture isn't saved, though: a camera has to draw into it after the Editor starts. `[ExecuteAlways]` makes a script run
in Edit Mode as well as in Play.

**Inverted hull outline (D60).** A cheap cartoon outline: the model is drawn a second time, pushed out a little along
its normals, showing only its back faces, in one dark colour. The front of the model covers the middle, so only a rim
of the second copy shows: an ink line. Recreo Cel + Ink pushes by a fixed number of pixels, so small and large items
get the same line. Hard edges (a box's corners) can show small gaps.

**PropertyDrawer (D60).** An Editor-only class that draws one kind of field differently in the Inspector. The toon style
is an `int` with a `[ToonStylePopup]` attribute, and `ToonStylePopupDrawer` draws it as a dropdown of the style names.

**Mesh effects and signed distances (D59).** Unity builds each UI element as a small mesh (two triangles for a simple
picture, more for a sliced one). A *mesh effect* (`BaseMeshEffect`) gets that mesh before it is drawn and may add to it,
which is how Unity's own Shadow and Outline components work, and how `UiSoftShadow` adds its shadow quad. A *signed
distance* is how far a point is from a shape's edge: negative inside, positive outside. A shader that knows it can
draw a perfectly soft edge at any size, with no picture.

**Supersampling and mipmaps.** Drawing a picture at twice the size it is shown and then shrinking it averages four
pixels into one, which smooths edges and keeps small details (*supersampling*). *Mipmaps* are smaller copies of a
texture (½, ¼, …) made in advance; when the picture is shown smaller than its size, the graphics card reads the
copy that fits (*trilinear filtering* blends between two), instead of skipping pixels, which would shimmer.

**FBX import, materials and transparency.** An FBX file from Blender carries meshes, a hierarchy of named parts
(such as `PAPER_LidHinge`) and material descriptions. Unity turns it into a model prefab; its materials were
*extracted* into `Art/Models/Materials/` so they can be edited. Glass and clear plastic need their material's
**Surface Type** set to Transparent (URP Lit) and a base colour with alpha below 1; Blender's own see-through settings
don't come across. Blender's "front" faces away from Unity's camera, which is why the stage turns items and bins
180° (`itemRestYaw`, `binYaw`). *Triangulation (14 Nov 2026):* a Blender face may have many corners, but a graphics
card only draws triangles, so every face is cut into triangles somewhere. If Unity does it on import, it can give up on
a bent face ("self-intersecting and has been discarded") and leave a hole; the diorama kit cuts the faces in Blender
before export. *Several cameras in one FBX:* each Blender camera becomes a GameObject with a `Camera`; a camera that
is switched on draws to the screen, so the diorama tool saves them off and copies only the one it needs.

**Cinemachine, screens as panels, CanvasGroup groups (D69, D70).** Cinemachine is Unity's camera package: a
*CinemachineCamera* marks a spot with a lens, and the *CinemachineBrain* on the real camera follows the live one,
*blending* (flying) to a new one when its *priority* is higher. One scene can hold several *screens as panels*: only
one is switched on, and a component's `OnEnable`/`OnDisable` run each time its panel is switched on or off (the menu's
installers build and tidy there; since D93 `MainMenuView` raises a plain C# event, `Shown`, from `OnEnable`, so its
controller can check again whether to show Play or the Journey and Challenge tiles, 10.19). A *CanvasGroup* fades a whole UI branch; at alpha 0 Unity stops drawing that canvas
altogether. All three are used by the menu's screens (§10.12).

**Rotations (`Quaternion`).** Unity stores rotations as quaternions. `Quaternion.Euler(0, 200, 0)` turns 200° around
the vertical axis; `Quaternion.AngleAxis(-110, Vector3.right)` turns −110° around X; multiplying two rotations applies
one after the other. The lid is opened with `closedRotation * AngleAxis(-110 × amount, X)`, so 0 is closed and 1 is
fully open, around the hinge's own axis.

**Object pooling (`Stack<T>`).** Making a camera and a render texture for every item that appears, and destroying them
when it goes, would be wasteful. `ModelStage` keeps the finished item slots in a `Stack` (a pile: `Push` puts one on
top, `Pop` takes the top one) and reuses them.

**Inspector attributes (`[Header]`, `[Tooltip]`, `[Range]`).** Small labels in front of a field that only change how
the Inspector shows it: `[Header("Timer outline")]` puts a bold title above a group, `[Tooltip("...")]` is the text
you see when the mouse rests on the field, and `[Range(100, 400)]` turns a number into a slider that can't leave that
range. Every value in `PlayFieldConfig` has all three, so you can tell what it does without opening the code.

**Changing assets during Play Mode.** Unity throws away changes made to **scene objects** while playing (they come
back when Play stops), but changes to an **asset** (a ScriptableObject, a material, a prefab) are **kept**, because
the asset is a file in the project, not part of the scene. That is why the tuning values live in assets: you can play,
adjust until it looks right, stop, and the new value stays. The flip side: a value changed "just to try" stays too, so
set it back (or press *Reset to defaults* in the Configuration window).

**Renaming a saved field (`[FormerlySerializedAs]`).** A scene stores each Inspector reference under the field's
name. Rename the field in code and Unity no longer finds the old value, so the slot comes up empty. Writing
`[FormerlySerializedAs("menuButton")] [SerializeField] Button endButton;` tells Unity to read the old name once. The
pause card's Menu button became End Game this way (D49) without re-assigning anything.

**A canvas inside a canvas (`overrideSorting`).** A UI element is drawn in hierarchy order, so a dragged item (the
last child of the play area) covers everything under it. Giving an object its own `Canvas` component with
**Override Sorting** ticked and a higher **Order in Layer** (20 here) draws it on top no matter where it sits in the
hierarchy. The first version of the skill check (the Perfect drop ring on each bin, D51) used this so the held item
never hid it; the ring was removed when the check became a pop-up (D56), and nothing uses this now.

**Filled images (`Image.Type.Filled`).** An Image set to *Filled*, *Radial 360* shows only part of its sprite, like a
pie: `fillAmount` 0.125 shows one eighth. With *Fill Origin* Top and *Clockwise*, the slice starts at 12 o'clock. The
skill check's green zone is a ring sprite filled to its width (70° ≈ 0.19) and then rotated to where it starts; the
Freeze meter and the skill check token's timer are the same kind of ring, filled to how far along they are.

**Pausing with `Time.timeScale` and running on real time.** `Time.timeScale = 0` stops game time: `Time.deltaTime`
becomes 0, so everything that moves on it (items, the clock, tweens on game time) freezes. `Time.unscaledDeltaTime`
keeps the real time between frames. The pause menu and the skill check (D56) both set `timeScale` to 0; the skill
check's needle is moved with `unscaledDeltaTime` (the installer's `Update` passes it in), so it runs while everything
else is frozen. Only one of them can be open at a time: the pause button is switched off while the check runs.

**Reading a key with the Input System.** The project uses the new Input System (Edit → Project Settings → Player →
Active Input Handling). `Keyboard.current` is the keyboard (null on a phone without one), and
`Keyboard.current.fKey.wasPressedThisFrame` is true only on the frame F goes down. The code that reads it must be in an
assembly that references `Unity.InputSystem` (`Recreo.asmdef` does since v1.6). In the Editor, keys only reach the game
while the **Game view has focus** (click it first).

**Passing randomness in (`Func<float>`, a roll).** A rule that depends on luck is hard to test. So the rule takes the
random number from outside: `SkillCheck` gets a `Func<float>` (a small function that returns a number from 0 to 1) in
its constructor, and `TryMakeMystery(item, roll)` gets the number as an argument. The game passes a real random
number; a test passes 0 ("always lucky") or 0.99 ("never").

**Posterize (a limited palette, D61).** Rounding each colour channel to a few steps: with 7 levels, red can only be
0, 1/6, 2/6 … 1. `round(c * (levels − 1)) / (levels − 1)` does it. Smooth gradients become a few flat bands, like
pixel art drawn with a small set of colours.

**Point sampling and coarse pixels (D61).** A shader reads a texture at a coordinate (UV). Rounding the coordinate down
to a grid first, `floor(uv * size / block) * block / size`, makes every screen pixel in one block read the same texel,
so the picture shows big square pixels. The project's UI shaders use `tex2Dgrad` with the original UV's slopes, so the
graphics card still picks the right mip level and the blocks have no seams. The block size comes from a *global*
shader value (`Shader.SetGlobalFloat("_RecreoPixelSize", …)`), which every material that declares it can read.

**Press and hold (`IPointerDownHandler`, `IPointerUpHandler`, D64).** The EventSystem calls `OnPointerDown` when a
mouse button or finger goes down on a UI element and `OnPointerUp` when it comes up (even if it moved away). A "hold"
is a timer started in `OnPointerDown`, counted in `Update`, and cancelled by `OnPointerUp` or `OnPointerExit`; when it
reaches the hold time, the view raises an event. `eventData.dragging` tells a drag apart from a press.

**A hold that drains back, and canvases of different shapes (D90).** The tutorial's Skip (§5.30) is a press and hold
whose progress is a number from 0 to 1 (`HoldProgress`, plain C#). While it is held the number rises by
`deltaTime / holdSeconds` each frame. If the player lets go, it falls back to 0 over 0.3 s instead of jumping, so the
ring visibly empties and a second try starts from nothing. It counts in *unscaled* time (`Time.unscaledDeltaTime`),
so it also works while the game is slowed down. Where a corner element sits matters on screens of different shapes. A
canvas that scales to fit the screen's width (the island's) gets taller on a 20:9 phone, while one that matches width
and height half-and-half (Gameplay's) changes in both directions. Two things anchored to *different* places (the middle
of the left edge and the top-left corner) can then slide into each other. Two things anchored to the *same* corner
keep their distance on every shape. That is why the lesson bubble and the Skip chip are both anchored top left.

**A ring from a signed distance (D61).** The signed distance (see *Mesh effects and signed distances* above) is 0 on a
shape's edge, negative inside and positive outside. A ring of width *w* around the edge is the pixels where it is
between 0 and *w*: `1 − smoothstep(w − 0.75, w + 0.75, d)` (and outside the shape), with the 0.75-pixel smoothstep
giving it a crisp but not jagged edge.

**Drawing a camera by hand (D66).** A camera that is switched off (`enabled = false`) draws nothing by itself;
`camera.Render()` makes it draw once, right now, into its target texture. The diorama uses this to draw only 10 times a
second instead of every frame.

**Vertex colours (D66).** Besides positions and normals, a mesh can store a colour per vertex corner. Blender's colour
attribute `Col` is exported in the FBX, and a shader reads it as `COLOR`, so a whole scene can share one material and
still have every object in its own colour.

**Mipmaps as a cheap blur (D66).** A texture with mipmaps keeps smaller and smaller copies of itself (½, ¼, …). Reading a
smaller copy and stretching it back gives a blurred picture almost for free; `tex2Dlod` picks which copy. The diorama's
tilt-shift reads a smaller copy the further a pixel is from the sharp band.

**Editor windows and Editor-only code.** Code in an assembly whose platform is **Editor** only (here
`Assets/_Project/Editor/`, `Recreo.Editor.asmdef`) runs inside the Unity Editor and is left out of every build. An
`EditorWindow` is a panel like the Inspector or the Console; `[MenuItem("Recreo/Configuration (tuning)")]` adds it to the
menu bar. `Editor.CreateEditor(asset)` makes the same Inspector Unity would show for that asset, and
`editor.OnInspectorGUI()` draws it inside the window, with undo and saving working as usual.

**Sprite Mode and the sprite rectangle (§7.2).** A PNG becomes usable in UI as a *sprite*. With Sprite Mode
**Single** the sprite is the whole picture; with **Multiple** the PNG can hold several sprites, each a rectangle
inside the picture with its own name and ID (you see them in the Sprite Editor, from the PNG's Inspector). An Image
or a ScriptableObject field stores the sprite's ID, so a rectangle can change without breaking any reference, but
only the part inside the rectangle is drawn. In code, the Editor reads and writes these rectangles through
`ISpriteEditorDataProvider` (package `com.unity.2d.sprite`, assembly `Unity.2D.Sprite.Editor`).

---

**Lessons as data (D81, §5.30).** Instead of writing each tutorial step in code, each step is a ScriptableObject asset
(`TutorialLesson`) that only *describes* the step: its text keys, its items, what it sets up and what ends it. One
controller reads the list and plays any lesson the same way. Adding a step is then mostly adding an asset, and the
designer can reorder or retune lessons in the Inspector.

**A tween library (PrimeTween, D81).** A *tween* moves a value (a position, a scale) from A to B over time with an
easing curve. PrimeTween does it without coroutines or per-object components: `Tween.UIAnchoredPosition(rect, target,
seconds, Ease.OutBack)` returns a handle you can stop or complete; a `Sequence` chains delays and callbacks. It runs on
game time unless told otherwise, so pausing (timeScale 0) pauses it too.

**Time.timeScale for slow motion (D81).** `Time.timeScale` multiplies game time: 1 is normal, 0 is paused, 0.35 is
slow motion. Everything ticked with `Time.deltaTime` (items, flights, the field) slows down; anything on unscaled time
(the menus, the hand) doesn't. Whoever changes it must put it back (the tutorial does when the rescue ends).

**A value tween (PrimeTween `Tween.Custom`, D84).** Besides moving a position or scale, PrimeTween can run a plain
number from 0 to 1 and call your method with it each frame: `Tween.Custom(this, 0f, 1f, seconds, (self, t) =>
self.Apply(t), Ease.Linear, useUnscaledTime: true)`. One tween then drives several things at once (the ripple's ring
and its four chevrons). Passing `this` as the target lets the lambda use `self` instead of capturing variables, which
avoids a small memory allocation each time. `useUnscaledTime: true` keeps it running when the time scale is 0.

**Hardware cursors (`Cursor.SetCursor`, D85).** `UnityEngine.Cursor.SetCursor(texture, hotspot, CursorMode.Auto)`
hands a picture to the operating system, which draws it as the mouse pointer: it never lags behind the mouse and costs
the game nothing, but it is not in the game's screenshots. The picture must be imported with Texture Type **Cursor**
(readable, no mipmaps). The **hotspot** is the pixel that points, counted from the picture's top-left corner.
`SetCursor(null, …)` gives back the system arrow. The code is compiled only for Windows and the Editor with
`#if UNITY_STANDALONE_WIN || UNITY_EDITOR`, a *preprocessor directive*: code between `#if` and `#endif` is left out of
every other build (Android has no mouse pointer).

**Asking an object through an interface (`GetComponentInParent<ICursorHint>()`, D85).** `GetComponent` and
`GetComponentInParent` also find a component by an interface it implements. The cursor service asks the object under
the pointer for an `ICursorHint` without knowing what it is, so any view can choose its own cursor by implementing two
properties. Kept as an interface, a destroyed object is no longer "fake null" to `==` (see above), so the service
checks `hint is UnityEngine.Object o && o == null`.

**Nullable values (`CursorKind?`, D85).** A `?` after a value type (an enum, a number) lets it also hold `null`,
meaning "no answer". `a ?? b` takes `b` when `a` is null. `ICursorHint.HoverCursor` returns null for "use the usual
choice". (This is safe on enums and numbers; the warning above is about Unity objects.)

**Convex mesh colliders as triggers (Iteration 65).** A `MeshCollider` uses a mesh's shape for raycasts and
collisions. A *trigger* (Is Trigger) only reports hits and blocks nothing. Unity requires a trigger mesh collider to
be **convex**, so it builds the mesh's convex hull (the shape cling film would make round it, hollows filled; at most
255 triangles). The town's pile tap areas use one, so a slanted ray just behind a heap misses it, which a box round
the heap does not.

**Rich text colour tags (TextMeshPro, D89).** A TMP text can colour part of a line with a tag in the string itself:
`Sardine tin → <color=#1F5C99>Plastic & Metal</color>` draws the bin's name in that colour and the rest in the
label's own colour. `ColorUtility.ToHtmlStringRGB(colour)` turns a Unity `Color` into the six hex digits. The tags
only work while the label's **Rich Text** box is ticked (it is, by default). The results' mistakes list uses it.

**Moving an asset keeps its GUID (`AssetDatabase.MoveAsset`, D89).** Every asset has a GUID in its `.meta` file, and
other assets point at it by that GUID, not by its name. Moving or renaming it with `AssetDatabase.MoveAsset` (or in
the Project window) keeps the GUID, so everything that used it still does. Deleting it and making a new one does not.
`TutorialTool` moves `Lesson_12_Finish` to `Lesson_14_Finish` this way, so `TutorialConfig`'s list keeps it.

**An alpha mark (a hidden signal in a picture, Iteration 68).** A render texture keeps four numbers per pixel: red,
green, blue and alpha (how solid it is). One shader can write a value into alpha that never happens by itself (here
250/255, about 0.98), and a later shader reading the picture can look for it, like an invisible stamp. The Recreo toon
shaders stamp a bin label's pixels; `PixelSample` sees the stamp and draws those pixels smoothly. It only works because
nothing else writes that value: a solid bin writes 1, the empty background 0, and the anti-aliased edges only quarters.
`tex2Dlod` at a texel's centre reads that one texel exactly, with nothing blended in from its neighbours (§5.9,
*Crisp bin labels*).

**Gradient noise and an integer hash (the water shader, D86).** A shader can't store random numbers, so it makes
them from the position: a *hash* turns a grid cell's two whole numbers into a number that looks random. *Value noise*
gives each cell corner one random height and blends them, which shows the square grid as pale squares when it is lit
(defect 54). *Gradient noise* gives each corner a random slope instead, so the bumps fall between the corners and the
grid disappears. The first hash used `sin` and `frac`, which loses precision on some GPUs and drew thin seam lines; the
integer hash (PCG, whole-number arithmetic, `#pragma target 3.5`) gives the same numbers everywhere. Three layers of it,
each turned and moving, bend the water's normal into ripples (§5.32).

**Back-face culling and winding (D86).** To save time a GPU draws only the side of a triangle that faces the camera.
Which side is the front comes from the order of its three corners (its *winding*): counter-clockwise seen from the
front in Blender. A mesh built with its corners the other way round is drawn from below only, so from above it is
invisible: that is what happened to the trail (defect 55). Blender's viewport draws both sides, so it looked fine there.
Thin things that are seen from both sides (grass blades, leaves, petals) use the Diorama shader's **Cull Off** setting
(`_Cull`), which draws both sides.

**Normal maps (D86).** A normal map is a picture whose colours are directions: for each pixel, which way the surface
faces. The shader lights each pixel by that direction instead of the flat triangle's, so the stones of a wall or the
planks of a door look bumpy without extra triangles. Its texture must be imported as **Normal map** (so Unity reads it
as directions, not colours), and the Poly Haven `_nor_gl_` files are the OpenGL kind Unity expects. The Diorama shader
uses one when its `_BumpMap` slot is filled (keyword `_NORMALMAP`).

**Lofts and superellipsoids (the Blender builders, D86; used by the player figure until 22 Dec 2026, D121).** The figure was made by Python code, not by hand. A
*loft* sweeps a ring (an oval cross-section) along a smooth curve through a few points (a Catmull-Rom curve) and joins
the rings into a tube, with rounded caps: one loft makes a whole arm from the shoulder to the fingertips, so there is
no seam at the elbow or the wrist for the ink outline to catch. A *superellipsoid* is a rounded box: two exponents say
how square or how round it is (0.3 is nearly a box, 1 a plain ellipsoid), which gives the shoes' soles and the
backpack their soft-cornered shapes.

**A closed mesh, poking faces into pyramids, and a child object in an FBX (the old player figure's hair, 6 to 22 Dec 2026).** A mesh
is *closed* (also called *manifold* or watertight) when every edge is shared by exactly two faces: there are no holes,
so it looks solid from every side. The hair (`Hair_Spiky_V2`) starts as a cap of flat faces over the head. To
*poke* a face, the face is taken out and a new point (the *apex*) is added outside it; each edge of the hole is then
joined to the apex by a triangle. The result is a pyramid with as many sides as the face had edges (4 for a square, 5
for a pentagon), and the mesh stays closed. If the apex ends up on the inside of the face instead, the pyramid folds
through itself, so the build script checks every one. A flat face is a straight cut between its corners, so it sits
closer to the head in its middle than at its corners: the script pushes the corners out a little further to make up
for it. In Blender, one object can be the *child* of another (its *parent*). The FBX keeps that, so in Unity the hair
is a child GameObject of `Player_Body` and moves with it. A child keeps its own material and layer, which the scene
tools set to the body's.

**Cinemachine noise (the handheld wobble, D86).** A `CinemachineBasicMultiChannelPerlin` component on a Cinemachine
camera shakes it a little every frame, following a *noise profile* (here Cinemachine's own Handheld Normal Mild). Its
**Amplitude Gain** scales how far it moves and **Frequency Gain** how fast; both at 0 means no wobble. The component is
saved on the shot in Edit Mode; `HandheldCamera.Apply` only sets the two gains when the screen opens. Since D106
(10 Dec 2026) they are 0.3 and 0.5, calmer than the first 0.8 and 0.6.

**Background mode (Blender, D86).** `blender.exe -b` runs Blender without a window: it reads a script with `-P`, does
the work and quits. Nothing the person has open is touched, and a crash only ends that run. `--python-exit-code 1`
makes a Python error end the run with an error code, so a broken build can't be mistaken for a good one.
**Since 6 Dec 2026 the project uses only Blender 5.2.5 LTS**, at `D:\BLENDER 5.2.5\blender.exe` (the developer: "We are
strictly going to use blender 5.2 now"). Its folder name has a space, so put the path in quotes in a command. Every
`.blend` made with 4.4.3 opens in 5.2.5 (all 29 checked on 6 Dec). The first save in 5.2 converts a file to 5.2. The build scripts were
written for 4.4; a probe found the calls they use still work in 5.2.5. `build_player.py` has run in full in 5.2.5
(6 Dec, no errors); ⚠️ the other build scripts (the dioramas, the sky island) have not yet.

**Interface over a point of the 3D scene (the town's name chips, D91).** A camera can say where a point of the world
lands in its picture: `Camera.WorldToViewportPoint` gives x and y from 0 (left, bottom) to 1 (right, top), and z, the
distance in front of the camera (below 0 when the point is behind it). Multiplying x and y by the size of a
full-screen RectTransform gives the place inside it, whatever the screen's size or the Canvas Scaler's settings.
Cinemachine moves the camera late in each frame (in `LateUpdate`), so a chip placed in `Update` would trail a frame
behind while the camera moves. `Canvas.preWillRenderCanvases` is an event Unity raises just before it draws the
canvases, after every `LateUpdate`, so a chip placed then always matches the picture. `IEquatable<T>` on a struct
(here `SpotChip`) lets a test compare two values field by field.

**A font's fallback list (TextMeshPro, D96).** A TMP font asset can list other fonts as fallbacks. When a text needs a
character the font lacks, TMP looks in the fallbacks in order, and if none has it, it draws a square from its default
font (LiberationSans). For **bold** text TMP looks harder: first for a real bold face in the font's weight table, then
in the fallbacks, and only then does it draw the font's own letters thicker. So a fallback that has a bold face of its
own takes over every bold line (this happened with Archivo behind Patrick Hand: the credits' intro came out in Archivo
Bold). TMP also remembers where it found each bold letter (the font's lookup table); after removing a fallback,
`fontAsset.ReadFontAssetDefinition()` makes it forget.

**Drawn bold (`FontStyles.Bold`, D96).** A font with one weight can still look bold: with the Bold style and no bold
face to use, TMP draws each letter's outline a little wider (the font asset's Bold Weight setting says how much) and
spaces the letters a little more. Patrick Hand has one weight, so every text that was in Archivo Bold is Patrick Hand
with the Bold style.

**Even-width digits (the `<mspace>` tag, D96).** Patrick Hand's digits are of different widths (a "1" is narrow, a
"7" wide), so a centred clock or a score that counts up would shift sideways each time a digit changes. TMP's
rich-text tag `<mspace=0.5em>…</mspace>` gives every character inside it the same width (here half the font size), as
a typewriter does. `EvenDigits.InText("1:05")` wraps each run of digits in it; `EvenDigits.InFormat("Skor: {0}")`
wraps the `{0}` of a format. The text needs Rich Text on (TMP's default).

**Line height and Line Spacing (TextMeshPro, D96).** Each font says how tall a line is (from the top of its tallest
letters to the bottom of its lowest): Archivo about 1.09 times the font size, Patrick Hand about 1.35. TMP's **Line
Spacing** (in hundredths of the font size) adds to or takes from the gap between lines, so −30 brings Patrick Hand's
paragraphs back near Archivo's height. It does not change the height of a single line, so a one-line label in a
tight box can spill a few pixels above and below its box: harmless unless something sits right there (the three
layout fixes in §10.21).

**Added with Patrick Hand as the text font (D96, 13 Dec 2026, §10.21):** a font's fallback list, drawn bold, even-width
digits, line height and Line Spacing.

**A layout group's Reverse Arrangement (D97).** A `HorizontalLayoutGroup` places its children from left to right in
the Hierarchy's order. With **Reverse Arrangement** ticked it places them in the opposite order, so the last child is
drawn on the left. The icon buttons use it: the `Icon` is the button's last child but appears before the word.

**Objects added to a prefab copy (D97).** When a scene or another prefab holds a copy (an *instance*) of a prefab, you
can add a child to the copy without changing the prefab itself: Unity saves it as an *added object* of that copy. Such
an object has no fixed place among the prefab's own children: whenever the prefab is saved again, Unity puts the added
object after them. So a sibling order set by hand on an added object does not last. The icon buttons keep the `Icon`
last on purpose and let Reverse Arrangement draw it first (defect 67, §10.22).

**Added with the icon buttons (D97, 13 Dec 2026, §10.22):** Reverse Arrangement, objects added to a prefab copy.

**An Image's type, and one picture per size (D108).** A uGUI `Image` draws its sprite in one of four ways: **Simple**
(the whole picture stretched over the rectangle), **Sliced** (the corners kept as they are and the middle stretched:
"9-slice", with the borders set in the Sprite Editor), **Tiled** (the corners kept and the middle repeated) and
**Filled** (part of it, for meters). The D72 kit draws one small box, 64 × 69 pixels, Tiled or Sliced at every size.
Crumpled cardboard can't be cut that way: its creases would end at the slice lines or repeat. So since D108 each
button size has its own picture, made in the button's own proportions, and is drawn **Simple**: "stretched", but by
nothing, because the picture already has the button's shape. The price: a button of a new size needs a new picture.

**Tinting a grey picture (D108).** An `Image`'s **Color** multiplies every pixel of its sprite: a white pixel shows
the colour itself, a grey one a darker shade of it, and transparent stays transparent. The crumpled cardboard pictures
are light grey (their middle grey is 0.92, the same as the D72 box's body, 235 / 255), so the kit divides each colour
by 0.92 before using it (`CardboardKitTool.Lift`, `KraftTint`). The cardboard's flat parts then show exactly the
colour (green #2F6B3F, kraft #DFC497 …) and its creases and edges darker and lighter shades of it. One grey picture
therefore serves every colour, and a colour can change at run time (the language buttons, the guide's tabs).

**A three-part stretch when cutting (D108, `ArtSource/UI/cut_d108_sheet.ps1`).** A generated piece is rarely exactly
the button's proportions (take 2 was 1–7.5 % too narrow). Instead of squeezing the whole piece, the script scales it
evenly to the button's height, keeps its two ends (28 % of its width each, where most creases are) as drawn and
widens only the middle, which is calm cardboard. This happens once, when the picture is made, not in Unity.

**Added with the crumpled cardboard (D108, 16 Dec 2026, §10.23):** an Image's type and one picture per size, tinting
a grey picture, a three-part stretch when cutting.

**Added with the name chips (D91, 9 Dec 2026, §10.14):** interface kept over a point of the 3D scene.

**Added with the hold-to-skip (D90, 6 Dec 2026, §5.30):** a hold that drains back, and canvases of different shapes.
With the player figure's new hair (6 Dec 2026, §5.32): a closed mesh, poking faces into pyramids, and a child object in
an FBX.

**Added with the sky island (D86, 3–4 Dec 2026, §5.32):** gradient noise and an integer hash, back-face culling and winding, normal maps, lofts and superellipsoids, Cinemachine noise, Blender's background mode.

**Added with the crisp bin labels (Iteration 68, 3 Dec 2026, §5.9):** an alpha mark; it also relies on mipmaps
(*Supersampling and mipmaps* above).

**Added with batch contamination (D89, 3 Dec 2026, §5.31):** rich text colour tags, moving an asset keeps its GUID.

**Added with the cursor set and the tap areas (D85, 2 Dec 2026, §10.18, §10.14):** hardware cursors, asking an object
through an interface, nullable values, convex mesh colliders as triggers.

**Added with the click ripple (D84, 2 Dec 2026, §10.17):** a value tween. It also uses a saved pool (four copies of
a prefab saved in the scene, reused in turn, unlike the `Stack<T>` pool above, which makes its objects at run time)
and a `MaterialPropertyBlock` (§5, the bins) for its colour and fade.

**Added with the tutorial (D81, 1 Dec 2026, §5.30):** lessons as data, a tween library, `Time.timeScale` for slow motion.

**Added with the item picture fix (23 Nov 2026, §7.2):** Sprite Mode and the sprite rectangle.

**Added with the cardboard UI (D72, 23 Nov 2026, §10.11):** sibling order (draw order in a canvas), TMP font style
flags (capitals on screen only), Tiled images for repeating dashes.

**Added with the v1.8 UI kit (14 Nov 2026, §10.11):** 9-slice and tiled images, SDF font assets, AssetPostprocessor.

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
| `Systems` | 2 × `AudioSource` (music, sound effects), `AudioService`, `SceneLoader`, `GameAudio`, `LocalizationService`, `SystemsInstaller`, and since v1.4 `MotionSettingsService` (the Reduce animations setting, section 3.8), and since 2 Dec 2026 `CursorService` (the kraft cursors on Windows, D85, section 10.18) |
| `Systems/Overlay` | Canvas (Screen Space Overlay, sorting order 100, so it draws above every scene's canvas), CanvasScaler, GraphicRaycaster |
| `Systems/Overlay/SceneFade` | Full-screen `Image` (dark navy #16232B, Raycast Target on) and `CanvasGroup` (alpha 0, blocks raycasts off). The **first** child, so the toast and the rotate prompt draw above it. Assigned to `SceneLoader.fade` (section 3.4) |
| `Systems/Overlay/AchievementToast` | `CanvasGroup`, `AchievementToastView` (section 8) |
| `Systems/Overlay/RotateDeviceOverlay` | `RotateDeviceOverlay`; child `Panel/Message` with `LocalizedText` (section 12) |

- **`SystemsInstaller`** (Inspector: `toast`, `items` = `WasteItemCatalog.asset`, and the PlayerPrefs keys, all
  listed in section 13).
  - `Awake()`: creates and registers `IAchievementStore`, `IRecyclingGuideStore`, `IChallengeBestStore`, and since
    v1.4 `IPersonalBestStore`, `ILeaderboardStore` and `IPlayerProfileStore`, and since 3 Nov 2026 the `UiLookConfig`
    asset itself (its **Ui Look** slot; the menus' effects read it, section 10.10); creates and attaches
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
`IPlayerProfileStore`, `IMotionSettings`, (D59) `UiLookConfig`, registered by its class (no interface: it is
only read), and (D85) `ICursorService` (section 10.18).

### 3.3 EventBus (cross-feature messages)

`EventBus<T>` has `Subscribe(handler)`, `Unsubscribe(handler)` and `Publish(message)`. Each message type
has its own list of listeners. All lists are emptied when Play starts.

| Message | Published by | Listened to by | Carries |
|---|---|---|---|
| `PlayStarted` | `LevelFlowController.Begin` (only when the play starts at Level 1, since Iteration 110: every town spot loads the scene again), `ChallengeController.Begin` | `AchievementTracker` (resets "in one play" counters) | — |
| `ItemSorted` | `SortingController` and `ChallengeController`, after **every** drop into a bin | `AchievementTracker`, `RecyclingGuideTracker`, `GameAudio` | correct?, attempt (1 = first try), guide shown?, tricky?, item id |
| `ItemMissed` | `SortingController` and `ChallengeController` (`CountMiss`), when a missed item **lands** in its bin without being rescued, or at once when a rescued item runs out again (D54) | `AchievementTracker` (breaks the streak), `GameAudio` | item id, tricky? |
| `CountdownTicked` | `LevelFlowController`, `ChallengeController`, for each step of "3, 2, 1, Mula!" | `GameAudio` | is it "Mula!"? |
| `LevelCompleted` | `LevelFlowController`, when a level's results open | `AchievementTracker`, `GameAudio` | `LevelResult`, total levels, final level? |
| `GuideCardUnlocked` | `RecyclingGuideTracker` | `AchievementTracker` (Guide Complete), `GameAudio` | item id, unlocked count, total |
| `ChallengeFinished` | `ChallengeController.Finish` | `AchievementTracker` (Challenge Champion), `GameAudio` | score, new best? |
| `UiClicked` | `UiClickSound` on every button and the Reduce animations checkbox; `LoadingCardView` on Space / Enter (D95) | `GameAudio` | — |
| `UiHovered` | `HoverFeedback`, when the pointer moves onto a button | `GameAudio` | — |
| `TownWalkStarted` | `TownController.OnWalkStarted`, when a tap in the walkable town (the street or a spot) has sent the player walking (D84); `SkyIslandController.OnWalkStarted`, the same on the tutorial's sky island (D86) | `GameAudio` (the tap sound) | the destination on the walking area |
| `BenchRested` | `TownController.Rest`, once each time the player has sat on the town's bench for more than 5 seconds (D126) | `AchievementTracker` (Lazy Boy) | — |
| `TutorialDoorOpened` | `SkyIslandController.OnEnter` (the tower's door) and `TutorialController.OpenDoor` (the practice room's door) (D126) | `GameAudio` | — |
| `TalkMoment` | `TownAmyView`, for `AmyBinScene`: at the end of the talk Amy takes her can, it falls into the bin, the player's palms meet (D129) | `GameAudio` | which of the three (`TalkMomentKind`) |
| `ItemAppeared`, `ItemPickedUp`, `ItemWarned` | `ItemFieldPresenter`: a card is created; a drag starts; an item reaches its last 2 s (once per item; there is no blink since v1.5, the timer outline shows it) | `GameAudio` | — |
| `StreakReached` | `SortingController`, `ChallengeController`, when the streak message shows | `GameAudio` | the streak count |
| `ClockLow`, `TimeUp` | `TimerController`: the clock turns red; it reaches 0:00 | `GameAudio` | — |
| `AchievementShown` | `AchievementToastController`, when a toast appears | `GameAudio` | achievement id |
| `ComboStarted` | `ChallengeController`, the moment the combo turns on (D40) | `GameAudio` | — |
| `GoldenItemAppeared` | `ChallengeController`, when a new item turns golden (D40) | `GameAudio` | — |
| `ResultStarShown`, `PersonalBestShown`, `RankUpShown` | `LevelFlowController`, from the results card's `StarShown` (lit stars only), `NewBestShown`, `RankUpShown` during its reveal (D37) | `GameAudio` | — |
| `SkillTokenAppeared` | `SkillCheckController.Offer`, when a skill check token appears (D56) | `GameAudio` | — |
| `SkillCheckRoundWarned` | `SkillCheckController` and `BinFillController`, when a skill check round's heads-up starts (D94, 12 Dec 2026): every round of the token's check and the full bin's one round | `GameAudio` | — |
| `SkillCheckRoundEnded` | `SkillCheckController`, after each round (D56) | `GameAudio` | hit? |
| `SkillCheckFinished` | `SkillCheckController`, when all the rounds are played (D56) | `GameAudio` | hits, rounds |
| `MysteryItemAppeared` | `SortingController`, `ChallengeController`, when a new item becomes a mystery item (D52) | `GameAudio` | — |
| `FreezeCharged`, `FreezeUsed` | `FreezeController`: a Freeze was earned; one was used (D53) | `GameAudio` | — |
| `ItemRescued` | `SortingController`, `ChallengeController`, when a missed item is tapped back (D54) | `GameAudio` | — |
| `BinFilled`, `BinEmptied` | `BinFillController`: a bin became full; a full bin was emptied by a hit (D64) | `GameAudio` | the bin's category |
| `BinContaminated` | `BinFillController.AddWrong` (a wrong sort made a bin contaminated) and `Soil` (the tutorial soiled a bin to its limit) (D89) | `GameAudio`, `TutorialController` (lesson 12's goal) | the bin's category |
| `BinCleaned` | `BinFillController`, when a contaminated bin is cleaned by a hit (D89) | `GameAudio` | the bin's category, items lost, points lost |
| `CatAppeared`, `CatStopped` | `CatController`: the stray cat runs in; he was tapped in time (D116) | `GameAudio` | — |
| `BagLanded`, `BagTapped`, `BagOpened` | `BagController`: the tied bag lands, is tapped, opens (D117) | `GameAudio` | — |
| `FinalRushStarted` | `SortingController`: the first rush item appears; `TutorialController`: the rush lesson starts (D119) | `GameAudio` | — |
| `PasserByAppeared`, `ItemThrown`, `ItemHitScreen` | `PasserByController`: she walks in, lets go of an item; `ItemHitScreen`: it hits the screen (D120) | `GameAudio` | — |
| `TutorialLessonStarted` | `TutorialController.StartLesson` (D81) | — (for sounds and tests later) | lesson index |
| `TutorialCompleted` | `TutorialController`, when the player taps the open door (D81) | `AchievementTracker` (`tutorial_done`) | — |

**The tutorial (D81)** publishes `ItemSorted` and `ItemMissed` too (from `TutorialController`), with **`Practice =
true`**: `GameAudio` plays their sounds; `AchievementTracker` and `RecyclingGuideTracker` ignore them. It publishes no
`PlayStarted` or `LevelCompleted`. `MysteryItemAppeared`, `ItemRescued`, `FreezeCharged`/`FreezeUsed`,
`SkillTokenAppeared`, `BinFilled`/`BinEmptied` and `BinContaminated`/`BinCleaned` come from the same controllers as in a level (sections 5.30, 5.31).

End Game (D49) adds no message either: the pause controller raises a C# event that the installer connects to the
level flow or the Challenge controller (section 5.19), and the ended level's `LevelCompleted` carries `EndedEarly`.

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

**The menu's screens don't load scenes (D70, 14 Nov 2026).** Recycling Guide, Achievements, Leaderboard and Settings
are panels of the menu scene, shown by `MenuScreens` (§10.12). A `LoadWithoutFade` that loaded them during a camera
move (D69, Iterations 39–42) was removed with them; `Load` (with the fade) remains for everything else.

**Inspector:** `fade` (the `SceneFade` CanvasGroup; empty = instant scene changes, as before) and `fadeSeconds`; since D95 `loadingCard` and `cardMinSeconds` (below).
The scene must be in Build Settings, or Unity logs an error; the screen then fades back to the same scene.

**Leaving a paused level:** Pause → Menu no longer sets `Time.timeScale` back to 1 itself. The game stays frozen
under the fade, and `PauseController.Dispose` restores normal time when the old scene closes. Before v1.4 the game
ran for a moment, which would now show under the fade.

| Check | Status |
|---|---|
| A scene change fades out and in; clicks are blocked meanwhile; a second `Load` during the fade is ignored | ✅ 22 Oct 2026 (fade values read back; two `Load` calls in a row ended in the first scene) |
| Pause → Menu: the screen goes fully dark, game time stays frozen during the fade-out, the menu opens with normal time | ✅ 22 Oct 2026 (recorded frame by frame) |
| With Reduce animations: a cut (the fade's alpha went 1 → 0 with nothing between) | ✅ 25 Oct 2026 |

#### The loading card (D95, 12 Dec 2026, Iteration 79)

**Purpose.** The beta's F3: from the town into a level, the game started straight after the fade. Now the moves into
a level and back to the town pass a **loading card** on the dark fade: the place's name hand-written on a torn paper
strip, a pencil line that fills under it, then "Ketik untuk mula / Tap to start". The level's 3-2-1 starts only after
the tap, so the player begins when ready (ARCS: Confidence, personal control).

**Where it shows.** Each caller passes a card; every other `Load` fades as before, with no card.

| Move | Card says | Called by |
|---|---|---|
| Town → Level 1–3 | the spot's name (`town.spot*`) | `TownController` → `LoadingCards.Place` |
| Town → Challenge; main menu's Challenge tile | "Sudut Kitar Semula" / "Recycling Corner" | `TownController`, `MainMenuController` → `LoadingCards.Challenge` |
| Main menu's Play → the town (in-scene) | "Bandar" / "Town" | `MainMenuController.StartJourney` → `FadeThrough(…, LoadingCards.Town)` |
| Main menu's first Play → the sky island (in-scene); How to Play → Play the Tutorial | "Tutorial" | `MainMenuController`, `HowToPlayController` → `LoadingCards.Tutorial` |
| Sky island's Go inside → the practice room; Play without the island | "Bilik Latihan" / "Practice Room" | `SkyIslandController`, `MainMenuController` → `LoadingCards.Practice` |
| A level's To Town, Challenge's Menu (from the town), the practice room's door, the island's Skip | "Bandar" / "Town" | `LevelFlowController`, `ChallengeController`, `TutorialController`, `SkyIslandController` → `LoadingCards.Town` |

**Scripts.**
- `LoadingCard` (Core, a `readonly struct`): only `Name`. `ILoadingCardView` (Core): `Show(card)`, `SetProgress(0–1)`,
  `ShowReady()`, `Tapped`, `Hide()`. They are in Core because `Recreo.Core` has no TextMeshPro or UI.
- `LoadingCards` (Town, Model, static): builds each card from the string tables. Tested by
  `TownTests.LoadingCards_SayThePlacesName`.
- `LoadingCardView` (Common, View) on the card: shows the name (and hides the paper when the name is empty), sets the
  pencil line's `fillAmount`, blinks "Tap to start" on unscaled time (`blinkSeconds` 1.6, `blinkLow` 0.45), and counts
  a click on its full-screen button, or Space / Enter (which publishes `UiClicked` so the click sound plays), as the tap.
- `SceneLoader` (Core): `Load(name, card)` fades to dark, shows the card, loads the scene in the background, then runs
  `HoldCard`. `FadeThrough(action, card)` does the same around an in-scene switch (the town and the sky island are
  screens of the MainMenu scene, D70). `HoldCard` fills the line with the slower of the load's progress (÷ 0.9) and
  the time since the card appeared over `cardMinSeconds` (2 s), sets it full, calls `ShowReady`, waits for `Tapped`,
  then runs every action queued with `WhenRevealed`, and fades back in.
- `WhenRevealed(action)`: the Gameplay and Challenge installers hand their `Begin` (which starts the 3-2-1) to it. With
  no card waiting it runs at once, so scenes loaded without a card behave as before.

**Execution flow.** Tap a town spot → `TownController` → `scenes.Load(Gameplay, LoadingCards.Place(...))` → fade to
dark (0.25 s) → card shown, line at 0 → `LoadSceneAsync` → `GameplayInstaller` builds the level and calls
`WhenRevealed(Begin)` (queued) → line fills to 2 s → full, "Tap to start" blinks → tap → `Begin` runs (3-2-1) → card
hidden, fade back in.

**GameObjects and Inspector.** On `Resources/Systems.prefab`: `Overlay/SceneFade/LoadingCard` (saved **inactive**): a
full-screen clear `Image` + `Button` + `UiClickSound` + `LoadingCardView`; children `Paper` (the D92 torn paper
`Paper_Strip`, 560 × 212, tilted 1.2°) with `Name` (Permanent Marker, auto-size 30–66, ink #2A1D11), `PencilLine` (a
cream Image of type **Filled**, Horizontal, origin Left (§2 *Filled images*), 480 × 60, tilted −1.4°; at 0.6 in Edit
Mode so it is visible) and `TapHint` (Permanent Marker 40, cream, `LocalizedText` `loading.tap`, saved off).
`LoadingCardView` slots: Paper, Name Text, Bar (`PencilLine`'s object), Line (its Image), Tap Hint, Tap Area.
`SceneLoader` slots: Loading Card (the view), Card Min Seconds (2). **SceneFade's CanvasGroup must be Interactable**,
or the card's button ignores taps (defect 64). Built and rebuilt by **Recreo → Tools → UI kit → Loading card (Systems
prefab)** (`Editor/LoadingCardTool.cs`), which also writes `loading.tap`, `loading.town` and `loading.tutorial` in both
tables.

**The pencil line's picture.** `Art/UI/Pencil_Scribble.png` (1420 × 103), from the developer's stroke made with
Nano Banana 3 in Google Flow (the source is kept in `ArtSource/UI/Pencil_Scribble_NanoBanana.webp` and `.png`).
`LoadingCardTool.ImportScribble("<path>")` makes it: a picture with a transparent background keeps its own alpha, and
its grey shading becomes the grain (the lighter grains drawn fainter, down to `GrainFloor` 0.35, spread between the
5th and 95th percentile of the stroke's darkness), so the cream line still looks like graphite; a stroke on white paper
has its darkness turned into alpha instead. Either way the stroke becomes white with alpha, cropped, and the Image's
cream colour tints it. Run the menu item again after an import. If `Pencil_Scribble.png` is missing, the tool draws a
stand-in, `Art/Placeholder/PH_PencilScribble.png` (the first one is archived; `ASSET_TRACKER.md` 2D-42).

**Design notes.** The card stays at least 2 s even when the scene is ready sooner, so the name can be read. Play → the
town cuts behind the card instead of D69's camera flight (the town's Back still flies). Retry, the next level, the main
menu and How to Play keep the plain fade. The name only, no level number (the developer: "Nothing. Keep it simple").

**Debugging.**

| Symptom | Check |
|---|---|
| A tap does nothing; the level never starts | SceneFade's CanvasGroup → Interactable; the card's Button → Interactable; an EventSystem in the new scene |
| No card, a plain fade | the caller passes no card, or `SceneLoader` → Loading Card is empty |
| The 3-2-1 starts under the card | the installer calls `Begin` itself instead of `WhenRevealed(Begin)` |
| The line never fills | `PencilLine`'s Image is not Filled, or has no sprite |
| A white box | the Image's sprite is missing: run the tool again |
| The name is in the wrong language | the key in `LoadingCards`, or the string tables |

**How to test.** `TownTests.LoadingCards_SayThePlacesName`, `ContentTests.LoadingCard_IsOnTheFadeLayer_SavedOff_AndWired`
(§15). By hand: take a PlayerPrefs backup; Play → "Town" → tap; a spot → its name → tap → 3-2-1; To Town → "Town";
How to Play → Play the Tutorial → "Tutorial"; Go inside → "Practice Room"; try Space and Enter; restore the backup.

**Verification.** ✅ 12 Dec 2026 in Play (Claude, English): Play → the "Town" card → tap → the town; How to Play → the
"Tutorial" card → the sky island at lesson 1/16; town → Level 1 and back (first build, with the plate); the line at
60 % shown from code; no console errors. 430/430 Edit Mode tests. Accepted by the developer ("Looks good"). ⚠️ Not seen:
a first Play on a fresh save, Play with dioramas off (the practice room card), Malay, the 2 s fill by eye, Space /
Enter, a phone.

### 3.5 Audio

- **`AudioService : IAudioService`**: `PlaySfx(clip)` plays a one-shot sound (since D84 also `PlaySfx(clip, volumeScale)`, the same at a share of the sound-effects volume, 0 to 1: used for the town tap, which plays on every tap and so is quieter); `PlayMusic(clip)` swaps the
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
| Walkable town | townTap (+ townTapVolume, 0.45) | a tap in the walkable town sends the player walking, with the click ripple (D84) | `TownWalkStarted` (`TownController`) | `drop_002` (Kenney Interface Sounds, CC0) |
| Tutorial | doorOpened | one of the tutorial's two doors opens (D126) | `TutorialDoorOpened` | `SFX_DoorOpened` (ElevenLabs, 0.78 s) |
| The talk with Amy | clap | the player's palms meet, once per clap (D129); picking up and binning the can reuse the pickUp and correct slots | `TalkMoment` | (empty) |
| Items | itemAppear | a new item appears | `ItemAppeared` (`ItemFieldPresenter`) | (empty) |
| | pickUp | the player starts dragging an item | `ItemPickedUp` (`ItemFieldPresenter`) | `pluck_001` |
| | correct | right bin | `ItemSorted` | `confirmation_001` |
| | error | wrong bin | `ItemSorted` | `error_008` |
| | guide | the guide appears (with the error sound) | `ItemSorted` (guide shown) | `question_001` |
| | itemWarning | an item has 2 s left (once per item) | `ItemWarned` (`ItemFieldPresenter`) | (empty) |
| | missed | an item disappears | `ItemMissed` | `lowDown` |
| | streak | the streak message appears | `StreakReached` (`SortingController`, `ChallengeController`) | `maximize_006` |
| | comboStart | Challenge: the combo turns on (D40) | `ComboStarted` (`ChallengeController`) | `phaserUp3` |
| | goldenAppear | Challenge: a golden item appears (D40) | `GoldenItemAppeared` (`ChallengeController`) | `maximize_004` |
| | skillToken | a skill check token appears (D56) | `SkillTokenAppeared` | `maximize_008` |
| | skillWarning | the heads-up before each skill check round, the full bin's one round included (D94) | `SkillCheckRoundWarned` (`SkillCheckController`, `BinFillController`) | `ElevenLabs/SFX_SkillWarning` (made with ElevenLabs, AI-generated; 0.65 s) |
| | skillHit | a skill check round is hit (D56; was the Perfect drop's slot, kept with `FormerlySerializedAs`) | `SkillCheckRoundEnded` (hit) | `confirmation_003` |
| | skillMiss | a skill check round is missed | `SkillCheckRoundEnded` (miss) | `error_004` |
| | skillDone | a skill check ends with 1 to 4 hits (0 hits: no extra sound) | `SkillCheckFinished` | `jingles_PIZZI05` |
| | skillPerfect | a skill check ends with every round hit | `SkillCheckFinished` (all hit) | `jingles_STEEL05` |
| | mysteryAppear | a mystery item appears (D52) | `MysteryItemAppeared` | `question_002` |
| | freezeCharged | a Freeze is earned (D53) | `FreezeCharged` (`FreezeController`) | `powerUp2` |
| | freezeUsed | a Freeze starts (D53) | `FreezeUsed` (`FreezeController`) | `glass_005` |
| | itemRescued | a missed item is tapped back (D54) | `ItemRescued` | `pepSound1` |
| | binContaminated | a wrong sort makes a bin contaminated (D89) | `BinContaminated` (`BinFillController`) | `lowDown` (placeholder, also the missed item's) |
| | binCleaned | a contaminated bin is cleaned; its batch is lost (D89) | `BinCleaned` (`BinFillController`) | `maximize_004` (placeholder, also the golden item's) |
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
or every item about to vanish could get noisy (Level 3 has 4 items at once). Drop a clip in to switch any of them on.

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
background photos.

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
| The v1.6 sounds (the five skill check sounds, mystery, Freeze earned and used, rescue) fit their moments (heard by a person); chosen by name and length only | ⚠️ |
| The skill check's warning sound (D94) plays at each round's heads-up and suits the game (heard by a person) | ⚠️ not heard by Claude (its length and loudness measured); the developer accepted the heads-up after trying it, 12 Dec 2026 ("Feels right") |
| The skill check's round, finish and token messages fire in play (hit, miss, 3/5, 5/5) | ✅ 31 Oct 2026 (counted in Play Mode) |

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
| Credits (D82; the mode choice used it until D93) | `MainMenu`: `MainMenuCanvas/CreditsPanel` | `MainMenuView.ShowCredits` |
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
| List stagger | `ListStagger` on `Rows` (Achievements, Leaderboard) and `Cards` (Recycling Guide) | real | after one frame (the installer has filled the list and the layout has placed it), each item fades from 0 to its own alpha and slides up 24 px, `delayBetween` (0.03 s) after the one before, in `itemSeconds` (0.25). Needs a `CanvasGroup` on the container and on each item: the row and card prefabs carry their own (`UI_AchievementRow`, `UI_LeaderboardRow`, and since 8 Nov 2026 `UI_GuideCard`); a missing one is still added as a fallback, with a warning in the Editor |
| Guide detail | `RecyclingGuideView.detailGroup` (`Detail/Content`) | real | fades from 0 to 1 in `detailFadeSeconds` (0.2) on every pick |

**Reduce animations (D37, the developer's choice).** Settings → "Kurangkan animasi" (section 9). The setting lives in
`MotionSettingsService` (Core, on the Systems prefab, interface `IMotionSettings`, PlayerPrefs `settings.reduceMotion`,
kept by Reset like the language). `MotionPreference.Reduced` is a one-line read of it, and `UiTween.Reduced` passes it
on. When it is on:
- `UiTween.Run` (and so every tween built on it, `PopupPanel` included) jumps straight to its end; `PulseAlpha` holds
  still; the scene change is a cut (section 3.4);
- `HoverFeedback` keeps buttons at their size (the tooltip still shows), `MenuIdleMotion` stays still, `ListStagger`
  does nothing, and the results card opens at its end state with no reveal sounds;
- since v1.5 (D48) the 3D items don't spin (they stay at their resting angle) and the bin lids snap open and shut;
- **information still shows**: the points over a bin still appear (they rise only when animations are on), the lives
  still turn red for the same time, the clock still turns red, the items' timer outlines still drain and change colour;
- **gameplay timings don't change**: item lifetimes, the pause before the results (Results Delay Seconds, 1.3 s).

Why `UiTween` reads a service: views shouldn't each be handed the setting, and `UiTween` only changes how things look.
`UNITY_ARCHITECTURE.md` §14 lists it next to `LocalizedText` as the allowed exception.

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
| `Items/Item_<id>.asset` (36) | `WasteItemData` | `id` (used for text keys), `icon` (the Blender render, section 5.11; empty = placeholder), `model` (the 3D model, section 5.9), `category`, `isTricky` |
| `Levels/Level_1..3.asset` | `LevelData` | level number, bins in play, items, time limit, **items at once, item lifetime, gap between items**, setting key, background picture, fact key and source |
| `Config/WasteItemCatalog.asset` | `WasteItemCatalog` | all 36 items in level order (Recycling Guide order; Challenge pool) |
| `Config/ScoringConfig.asset` | `ScoringConfig` | points by attempt `{10, 5, 2}` (the last repeats), stars at 90 / 70 / 50 % first-try accuracy, time bonus 1 per second |
| `Config/ChallengeConfig.asset` | `ChallengeConfig` | 90 s start (60 s before D118), +2 s and +10 points per first-try sort, 3 lives; difficulty: 2 → 5 items at once, 13 → 4 s lifetime (11 s before D118), a step every 8 sorts (−0.75 s; every 5 sorts, −0.5 s before D118), 1.2 s gap (0.7 s before D94); facts `fact.level1..3`; since v1.4 the combo (after 5 first-try sorts in a row, +15) and golden items (after 5 sorts, 1 in 12, × 2 points, +3 s; since v1.5 they last 60 % of a normal item's time, `goldenLifetimeFactor`) (section 6.9) |
| `Config/CategoryCatalog.asset` | `CategoryCatalog` | each bin's colour, and since v1.5 its 3D model (`binModel`) and still picture (`binPicture`) (section 5.9) |
| `Config/AchievementCatalog.asset` | `AchievementCatalog` | the 10 achievement ids in display order |
| `Config/AudioConfig.asset` | `AudioConfig` | every sound: 3 music slots and 19 sound-effect slots (section 3.5) |
| `Config/PlayFieldConfig.asset` | `PlayFieldConfig` | the play field's look and feel, since 30 Oct 2026: item size and spacing, the item-warning time, the timer outline (width, dark edge, colour stops and colours), the 3D items (picture size, camera angle, padding, spin, resting angle) and bins (size on screen, picture width, camera angle, padding, turn, lid angle and timing), the 3D rendering settings, the clock's red time and the pause before the results (section 4.1); the skill check's numbers (section 5.20), since D94 with Skill Warn Seconds (0.3 s) |
| `Config/RankConfig.asset` | `RankConfig` | the rank titles (D38): Rookie from 0 stars, Smart Sorter from 3, Expert from 6, Waste Warrior at 9; most stars 9 (section 5.18) |
| `Localization/StringTable_ms/en.asset` | `StringTable` | all visible text |

**Current levels**

| Level | Setting (key) | Bins | Items | Tricky | Time | At once | Lifetime | Gap | Background |
|---|---|---|---|---|---|---|---|---|---|
| 1 | Kampus universiti (`setting.campus`) | Paper, Plastic & Metal | 6 | 0 | 60 s | 2 | 13 s | 1.5 s | `BG_Campus.jpg` |
| 2 | Dapur rumah (`setting.kitchen`) | + Glass | 12 | 3 | 75 s | 3 | 11 s | 1.5 s | `BG_Kitchen.jpg` |
| 3 | Gotong-royong (`setting.gotongRoyong`) | all four | 18 | 7 | 95 s | 4 | 9 s | 1.5 s | `BG_GotongRoyong.jpg` |

Since D94 (12 Dec 2026, the beta's F2, "The whole level feel too fast"): the time limits were 45 / 60 / 80 s, the
lifetimes 10 / 8 / 6 s and the gaps 0.8 / 0.7 / 0.6 s. `ContentTests` (`Levels_MatchTheDesign`,
`Levels_SpawnSettingsGetHarder`) checks the new values, so change the tests too if you tune them.

The full item list per level is in `DEVELOPMENT_LOG.md` §A7.

**Rules the tests enforce** (`ContentTests`): the right counts of items, bins and seconds per level, the items
at once and lifetimes above (a lifetime must be longer than the 2-second warning), every item has a picture and a
3D model, every bin has a 3D model and a picture, every item in exactly one level, every item's bin present in its level, the catalog in level order, and every
key present in both languages. If you change a level on purpose, update `ContentTests` too.
`PlayFieldConfig` must exist with working values: sizes above 0, picture sizes of at least 64, item padding of at least
1, the outline's colour shares in order, the lid's hold time at least its opening time, and its layer present.

### 4.1 The Configuration window: tuning by hand (Recreo → Configuration; called the Sandbox until 10 Dec 2026, D106)

**Every number that changes how the game looks or plays can be changed in the Inspector, without code** (the
developer's request, 30 Oct 2026; the rule for new code is in `UNITY_ARCHITECTURE.md` §9). To see them all in one
place, open **Recreo → Configuration (tuning)** in Unity's menu bar. The window has seven tabs; each draws the normal
Inspector of the assets below, so editing there is the same as selecting the asset and editing it in the Inspector.

| Tab | Asset(s) | What you can change |
|---|---|---|
| Items & 3D | `Data/Config/PlayFieldConfig.asset` | Item size, how far the 3D picture reaches past it (room for the outline), spacing between items, the warning time; the 3D items' picture size, camera angle, padding (lower = bigger model), spin speed and resting angle; the timer outline's width, dark edge, colour stops and colours; the bins' size on screen, picture width, camera angle, padding, turn, lid angle, lid speed and hold time; renderer, layer, anti-aliasing, ambient light; when the clock turns red; the pause before the results; since v1.6 the skill check (rounds, the first and last round's sweep time and zone width, where a zone may start, the pause between rounds, how long the result stays, the token's size and pulse), the mystery silhouette (colour, reveal time), Freeze (sorts in a row to earn one, how many can be saved, how long, the icy colour) and Rescue (how long a missed item can be tapped, how long it then stays) |
| Visual Effects (since 3 Nov 2026, D58) | `Data/Config/VisualEffectsConfig.asset` | How the 3D items and bins look, each effect with its own switch (section 5.24): **Toon Shading** (bands, band softness, highlight, rim strength, width and colour), **Studio Lighting** (back light brightness, colour and angle, reflection strength, the studio's ceiling, wall and floor colours, soft box brightness), **Sharper Pictures** (picture scale), **Soft Shadows** (item and bin offset, softness, strength, colour) |
| Levels | `Data/Levels/Level_1..3.asset` | Bins, items, time limit, items at once, **how long each item lasts before it disappears (Item Lifetime Seconds)**, the easier start (Start Max On Screen, Start Lifetime Seconds; D118), the final rush (Rush Items, Rush Max On Screen, Rush Spawn Delay Seconds; D119), the gap between items, setting, fact; since v1.6 **how many skill check tokens appear in the level (Skill Tokens, 0–5)**, the part of the level they appear in (Skill Token From / To) and how long each stays (Skill Token Seconds) |
| Challenge | `Data/Config/ChallengeConfig.asset` | Start time, lives, points, extra time, how long items last at the start and at the hardest, the difficulty steps, the combo, golden items and their shorter life; since v1.6 the skill check tokens (after how many sorts, the chance, the cooldown, the most per run, how long each stays) and reward (the multiplier for each number of hits, for how many sorts, seconds per hit), mystery items (after how many sorts, the chance, the extra second) and a rescued item's share of the points |
| Scoring | `Data/Config/ScoringConfig.asset` | Points by attempt, time bonus, star thresholds; since v1.6 the levels' skill check reward (the multiplier for each number of hits, for how many sorts), mystery items (from which level, the chance, the bonus) and a rescued item's share of the points |
| Menu Look (since 3 Nov 2026, D59) | `Data/Config/UiLookConfig.asset` and `Art/PostProcessing/MenuPostProfile.asset` (moved there 4 Nov) | The menu screens' look, each with its own switch (section 10.10): **Ui Shadows** (offset, softness, spread, strength, colour), **Text Shadows** (offset, softness, strength), **Vignette** (strength, start, softness, colour), **Gradient** (top and bottom colours), **Menu 3D Bins** (size, how long a lid pops), **Post Processing**; under it the profile: Color Adjustments, Bloom, Vignette, each with a checkbox |
| Feel | `Prefabs/UI/UI_ItemCard.prefab` (`DraggableItemView`), `Prefabs/UI/UI_Bin.prefab` (`BinView`) | Hover and drag growth, glide back, shrink into the bin, a missed item's pause and flight, the name bubble, the golden sparkle; the bin's hover size and its points text |

**How it behaves**
- Changes are saved in the assets right away (the **Save** button writes them to disk now), can be undone with
  Ctrl+Z, and **stay after Play Mode stops** (section 2). Hover over a field for its tooltip.
- During Play Mode: the spin, the outline colours, the lids and the clock change at once; the item size, spacing
  and outline width apply to the next item; texture sizes and the bins' framing apply when the scene starts again.
  A level's settings (lifetime, items at once) apply when that level starts.
- **Reset to defaults** (Items & 3D, Visual Effects and Menu Look tabs) puts `PlayFieldConfig`, `VisualEffectsConfig`
  or `UiLookConfig` back to the values the game shipped with, after asking (the toon shader and post profile slots are
  kept; the profile's own values have no reset). The other assets have no such
  button, because a level's "defaults" would empty its item list.
- Visual Effects: every switch and value applies at once during Play Mode, except Picture Scale (the next item; the
  bins only after Recreo → Tools → Rebuild play field bin rigs, since their render textures are saved assets, 8 Nov
  2026).
- Since 4 Nov 2026: Items & 3D also has *Freeze meter look (D62)*, *Bin feedback (D63)* and *Full bins (D64)*
  (sections 5.26–5.28); Visual Effects → Styles has each style's **Pixel Size** (D61, section 5.25); Menu Look has *UI
  ink outlines*; Levels and Challenge have **Bin Capacity** (0 = bins never fill).
- Since 8 Nov 2026 (D66): Visual Effects also shows `DioramaConfig`, the 3D diorama backgrounds (on/off, the PC and
  Web/Android presets, Preview Light Preset, motion, tilt-shift and softening; section 5.29).
- Since later on 4 Nov 2026: Visual Effects starts with *Selected style settings*, the picked style's Pixel Size and
  every value of its shader (its template material's Inspector), live in Play Mode (section 5.25); Items & 3D → Full
  bins has **Misses Fill Bins** (section 5.28).
- The **Levels** and **Challenge** values are the report's numbers (Chapter 3, Table 3.2): `ContentTests` checks them,
  so changing one on purpose means updating `ContentTests` and recording it in `DEVELOPMENT_LOG.md` (§A6).
- Not in the Configuration window: each screen's layout (positions and sizes of buttons, labels and cards are in the scenes and
  prefabs), the sounds (`AudioConfig.asset`, section 3.5), the texts (the string tables, section 3.7), and a few
  rules defined by the report and covered by tests (the achievement targets 5 / 5 / 200, the nickname's 3–12
  characters, the 10 leaderboard rows).

**Where the values are used** (so you know what a field affects): `ItemFieldPresenter` reads the item size, overhang,
spacing, warning time and outline style when it creates an item, the outline colours every frame (through
`LifetimeColour.For(fraction, config)`), and passes the pause before the results to `SortingController` and
`ChallengeController`; `TimerController` reads the clock's red time; `ModelStage` reads the 3D values (and holds the
config itself, in its own Inspector slot); `BinView` reads the bin size and the lid values from the stage's config.
`GameplayInstaller` and `ChallengeInstaller` have a **Play Field** slot, checked at start like their other slots.

| Check | Status |
|---|---|
| The asset's values work (sizes, order of the colour stops, the layer) | 🧪 (`ContentTests`) |
| The outline colours come from the config; its defaults are the developer's stops | 🧪 (`LifetimeColourTests`) |
| Item Size changed to 260 during a Challenge run: the next item appeared at 260 px (its 3D picture 310 px); Spin set to 0: the items stopped turning; both set back afterwards (checked equal to the defaults) | ✅ 30 Oct 2026 |
| The Configuration window: the five tabs draw their Inspectors (screenshots of Items & 3D, Levels and Feel) | ✅ 30 Oct 2026 |
| The Visual Effects tab (the sixth) draws `VisualEffectsConfig` | ✅ 3 Nov 2026 (screenshot) |
| The Menu Look tab (the seventh) draws `UiLookConfig` and the profile | ⚠️ (built; not looked at) |
| Reset to defaults, and Save, clicked by a person | ⚠️ |

---

## 5. Level gameplay

Scene `Gameplay`. Folder `Scripts/Features/Gameplay/`. Rebuilt on 17 Oct 2026 around items that appear and
disappear (decisions D27–D32).

### 5.1 Purpose

The core loop of the game. After a "3, 2, 1, Mula!" countdown, waste items pop up at random places on the
screen, a few at a time. The player drags each one into a bin before it disappears. A wrong bin sends the item
back to where it was, to try again while it lasts. Since v1.5 the items and bins are 3D models: each item turns
slowly, and a white outline around it drains like a clock and turns yellow, orange and red as its time runs out. An
item left too long flies into its correct bin and is **missed**. A level ends when every item has been sorted or
missed. Three levels in a row, each harder than the last (more items at once, shorter lifetimes), with a clock, a
time bonus, stars and a fact.

### 5.2 Scripts

| Script | Layer | Responsibility |
|---|---|---|
| `GameplayInstaller` | Installer | Builds everything in `Start()`; calls `LevelFlowController.Tick` from `Update()`; disposes in `OnDestroy()` |
| `LevelFlowController` | Controller | Sets up each level, plays the countdown, ticks the clock and the items while the level runs, opens the results, moves to the next level or the menu |
| `SortingController` | Controller | A level's rules on top of the items on screen: drop → `LevelModel.Sort` → feedback; time out → miss; finishes the level |
| `ItemFieldPresenter` | Controller | Shows an `ItemField` on screen, for the levels **and** Challenge mode: creates a card for each item, remembers which card is which item, reports drops and misses, plays the results (into the bin, back home, or the miss animation). It holds no rules |
| `TimerController` | Controller | Ticks the `LevelTimer` and updates the HUD clock |
| `ScoreController` | Controller | Keeps the HUD score in step with `ScoreModel` |
| `PauseController` | Controller | Pause / Resume / Restart / Settings / End Game (raises `RestartRequested`, `EndRequested`) |
| `FreezeController` | Controller | The Freeze power-up (D53, section 5.22): counts first-try sorts, shows the HUD button and its meter (D57), holds the field while it runs |
| `SkillCheckController` | Controller | The skill check (D56, section 5.20): shows the token, pauses the game when it is tapped, runs the rounds on real time, reports the hits |
| `LevelModel` | Model | One level's rules and state: the shuffled order items appear in, points per attempt, the guide rule, missed items, accuracy |
| `ItemField` | Model | The items on screen: spawns one when there is room, counts down each item's life, reports the ones that run out |
| `FieldItem` | Model | One item on screen: which item, time left, wrong drops so far, whether it is being dragged |
| `SpawnPositions` | Model (static) | Picks a random free spot for a new item |
| `StreakCounter` | Model | First-try sorts in a row, for the streak message |
| `SkillCheck` | Model | One skill check round: the needle and the green zone (section 5.20) |
| `SkillCheckSeries` (+ `SkillCheckSettings`) | Model | The skill check's 5 rounds, each harder, and the hits (D56) |
| `SkillTokenSchedule` | Model | When a token is due: a level's count over its window; Challenge's chance, cooldown and limit (D56) |
| `SkillMultiplier` | Model | The reward: a points multiplier for the next few sorts that earn points (D56) |
| `FreezeCharge` | Model | The Freeze rules: earning, saving and using a charge, the seconds left, the meter's progress (D53, D57) |
| `LevelTimer` | Model | The countdown clock and time bonus |
| `ScoreModel` | Model | The level's items score; raises `Changed` |
| `SortResult` | Model | The outcome of one drop |
| `LevelResult` | Model | Everything the results screen and achievements need, including missed items |
| `StarRating`, `GuideMessage` | Model (static) | Stars from accuracy; the hint card's one reason |
| `LifetimeColour` | Model (static) | The timer outline's colour for the share of time an item has left (section 5.9) |
| `DraggableItemView` | View | One item: its spinning 3D model (or picture), the timer outline, drag, hover / tap name bubble, the animations |
| `ItemLayerView` | View | The area items appear in; creates the cards (and hands them the model stage); says where they may go |
| `BinView` | View | A bin: its 3D model and lid, reports drops, shows "+10" / "Salah" / "Terlepas!" above itself with a bounce or shake |
| `SkillTokenView` | View | The skill check token on the field: a gold coin with a draining ring (D56) |
| `SkillCheckPanelView` | View | The skill check overlay: ring, round pips, hint, result; reports Space, clicks and taps (D56) |
| `SkillRingView` | View | The ring in the overlay: green zone and needle |
| `ModelStage` (+ `ModelSlot`) | View | The off-screen 3D studio: one small camera and render texture per item and bin (section 5.9) |
| `Bins` | View helper | Gives every bin its name, colour and 3D model |
| `HudView` | View | Score, level, setting name, clock, time-up message, pause button; since v1.6 the Freeze button with its meter, countdown and the F key, and the skill check multiplier line |
| `HintView` | View | The hint card (D128) |
| `HintController` | Controller | Stops the game while the hint card is read (D128) |
| `MistakeRowView` | View | One mistake in the results: two pictures, two names (D128) |
| `StreakView` | View | "x3 berturut-turut!" for a moment |
| `CountdownView` | View | The big "3, 2, 1, Mula!" |
| `ResultsView` (+ `ResultsDisplay`) | View | The results card |
| `PauseView` | View | The pause card |
| `SceneryView` | View | The level's background photo |
| `GameplayEvents.cs` | Events | `PlayStarted`, `ItemSorted`, `ItemMissed`, `CountdownTicked`, `LevelCompleted`, and the sound messages (section 3.3), including v1.6's `SkillTokenAppeared`, `SkillCheckRoundEnded`, `SkillCheckFinished`, `MysteryItemAppeared`, `FreezeCharged`, `FreezeUsed`, `ItemRescued` |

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
        │         → presenter makes a card at a random free spot, with the item's 3D model and name
        └─ ItemFieldPresenter.Tick: every card's timer outline = time left ÷ lifetime (section 5.9);
             an item reaching its last 2 s → EventBus: ItemWarned (once)

Player drags a card over a bin → BinView.OnPointerEnter → the lid opens; dragged away → OnPointerExit → it closes
Player drops a card on a bin
  BinView.OnDrop → the lid stays open 0.35 s, then closes; ItemDropped(bin, card) → presenter finds the FieldItem
                   → SortingController.OnDropped
    ├─ LevelModel.Sort(item, bin.Category) → SortResult
    ├─ EventBus: ItemSorted (achievements, Recycling Guide and audio react)
    ├─ correct: item leaves the field, card shrinks into the bin, bin bounces with "+10", streak +1
    │           ("x2 berturut-turut!" from 2 in a row)
    └─ wrong:   card glides back to its spot (its time keeps running), bin shakes with "Salah",
                streak reset; on the mistake that leaves only the right bin: guide banner + that bin glows

An item runs out → SortingController.OnMissed
  ├─ LevelModel.Miss, streak reset, EventBus: ItemMissed (sound, achievements)
  └─ the outline is gone; the card shows "Sepatutnya: Kertas" in its bubble for 0.6 s, flies into the right bin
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
HUD). `SpawnArea(size)` is that rectangle shrunk by half an item (95 px at the default Item Size of 190), so a whole
item always fits. `Blocked` lists
the `keepClear` rectangles (the Freeze button, since D128) in the layer's coordinates, grown by half a card. `SpawnPositions.Pick`
tries up to 40 random points: it skips blocked ones and returns the first point at least Min Spawn Distance (230 px,
`PlayFieldConfig`) from every card
already on screen. If none is far enough (a crowded screen), it returns the free point farthest from the others.

**Level settings** (`LevelData`, also checked by `ContentTests`):

| Level | Items | At once | Lifetime | Gap |
|---|---|---|---|---|
| 1 | 6 | 2 | 13 s | 1.5 s |
| 2 | 12 | 3 | 11 s | 1.5 s |
| 3 | 18 | 4 | 9 s | 1.5 s |

(Since D94, 12 Dec 2026; before, 10 / 8 / 6 s and 0.8 / 0.7 / 0.6 s. The levels still get harder through more items
at once and shorter lifetimes; the gap is the same in each.)

### 5.5 The item card (`DraggableItemView`, `UI_ItemCard.prefab`)

```
UI_ItemCard (190 × 190 in the prefab, resized to Item Size by SetSize; invisible Image that catches the pointer;
             CanvasGroup; DraggableItemView)
  Glow   (340 × 340, PH_Glow, off; the golden item's glow, D40)
  Body   (stretched; grows on hover)
    → Model (RawImage, 240 × 240: 25 px past the card on each side, so the outline fits; material M_ItemOutline)
    → Icon  (Image, 164 × 164, preserve aspect; the flat picture, used only without a model stage)
  Sparkle → Star1..4 (the golden item's burst, D40)
  Bubble (CanvasGroup, alpha 0; HorizontalLayoutGroup + ContentSizeFitter: grows to fit its text)
    → Name (white, bold, 24 pt, one line)
```

Since v1.5 (D48) there is **no card**: no white face, no frame, no blink. The item is its own 3D model with an outline
that hugs its shape and works as its clock (section 5.9).

- `UseStage(stage)`: `ItemLayerView.Create` hands every new card the scene's `ModelStage`.
- `SetHome(position)` / `Show(name, model, picture)`: places the card and sets the name. With a stage and a model it
  rents a slot (`stage.RentItem(model)`), shows the slot's texture in `Model` with its own copy of the outline material,
  and sets the outline full (`SetTimeLeft(1)`). Otherwise (How to Play has no stage) it shows the flat `picture` in
  `Icon`. Then it pops in.
- **Size (since 30 Oct).** `SetSize(size, overhang)` (from the presenter, from `PlayFieldConfig`): the card becomes
  size × size, the `Model` reaches overhang pixels past it on each side, and the glow, sparkle and flat picture are
  scaled by size ÷ 190 (the prefab's size, read in `Awake`).
- **Timer outline.** `SetOutlineStyle(width, edgeStrength, edgeWidth)` sets the outline's thickness and dark edge on
  the card's material copy when it appears. `SetTimeLeft(fraction, colour)` (from the presenter, every frame) sets
  `_Fill` and `_OutlineColor`; the presenter works out the colour with `LifetimeColour.For(fraction, config)`. It
  skips the work when the fraction hasn't changed (a held item's time stops).
- **Spin.** `Update` sets `slot.Spinning = !dragging`, so the model stops turning while it is carried.
- **Name bubble (D31).** `Update` fades the bubble in (0.15 s) while the pointer is over the card, while it is
  dragged, or for 1.5 s after a tap (`OnPointerClick`; phones have no hover). The card body also grows to 108 % on
  hover. Both use **unscaled** time. The bubble sizes itself to the text, so long names and notes stay at 24 pt.
- **Drag.** `OnBeginDrag`: turns off its own `blocksRaycasts` (so the bin under the pointer receives the drop),
  grows to 110 %, moves to the front (`SetAsLastSibling`) and raises `DragStarted` (the presenter marks the item
  as held). `OnDrag` moves by `eventData.delta / canvas.scaleFactor`. `OnEndDrag` turns raycasts back on, glides
  home if nobody handled the drop, and raises `DragEnded`.
- **Golden (Challenge, D40).** `SetGolden(true)` (from `ItemFieldPresenter.MarkGolden`): the `Glow` behind the item
  appears and its alpha pulses (0.55–1, game time), and the four `Sparkle` stars burst out once (grow, drift outwards
  and fade over 0.5 s). Since v1.5 there is no gold frame (there is no frame); its outline drains like any other, but
  faster, because a golden item lasts 60 % of the time (section 6.9).
- **Results.** `ReturnHome()` (glide back, 0.2 s), `AcceptInto(bin)` (shrink into the bin, 0.25 s),
  `VanishInto(bin, note)` (missed: the outline goes, hold 0.6 s showing the note, then fly into the bin over 0.5 s
  while the bubble fades), `FadeOut()` (shrink away where it is; end of a Challenge run). Each hides the card at the
  end and calls back; the presenter then destroys it. `OnDestroy` gives the slot back to the stage and destroys the
  material copy.
- **Cursor (D85, Windows).** The card implements `ICursorHint` (section 10.18): an open hand (Grab) over it while it
  can be picked up, a closed hand (Drag) while it is held or dragged, and the green arrow (Hover) while a missed item
  can be rescued. For that, `VanishInto` now turns `blocksRaycasts` on for a rescuable item (so the pointer reaches it).

> **Why the drop is "handled" before the drag ends:** Unity calls the bin's `OnDrop` *before* the card's
> `OnEndDrag`. So by the time `OnEndDrag` runs, the controller has already called `ReturnHome` or `AcceptInto`,
> which set `dropHandled`, and the card doesn't glide home twice.

### 5.6 Feedback at the bins (`BinView`) (D30)

Short words only (since D128); the reason is on the hint card. `ShowFeedback(text, kind)`:
- floats the bin's `Float` label up 90 px over 0.9 s and fades it: green for `Correct` ("+10", "+5", "+2"), red for
  `Wrong` ("Salah", or in Challenge "Nyawa tinggal: 2"), grey for `Missed` ("Terlepas!");
- bounces the can (115 % → 100 %) for a correct drop, or shakes it for a wrong one.

The v1.4 contamination meter is gone (D47, `GAME_UPDATE_2026-10-24.md`). Since v1.5 the can is the developer's 3D bin
and its **lid** opens while an item is dragged over it (section 5.9).

`OnDrop` raises `ItemDropped(this, card)`; it never judges. While something is dragged over it, the bin grows to
108 % and its lid opens. `SetHighlighted(true)` makes the right bin glow green (the guide).

**The hint card (D128, 24 Dec 2026).** Testers had no time to read a hint while the clock ran, so the hint now stops
the game. ✅ in Play (24 Dec); ⚠️ not on a phone.

1. `LevelModel.Sort` says the guide is due (section 5.7) and `SortingController` calls `ItemFieldPresenter.Reject(…, true)`.
2. The presenter makes the right bin glow green and calls `HintController.Show(item)`.
3. `HintController` returns at once if this item already had its card in this level (`seen`, a `HashSet`: a list without
   doubles that answers "is it in here?" quickly). Otherwise it sets `Time.timeScale = 0`, switches the Pause button off and
   opens the card. Everything that counts with `Time.deltaTime` stops: the clock, the items, the cat, the bag, the passer-by.
4. `HintView` (`GameplayCanvas/HintPanel`, prefab `UI_HintPanel`, saved switched off) shows `WasteItemData.Icon`, the bin's
   `BinPicture` from `CategoryCatalog`, both names and `GuideMessage.Reason`: the item's own reason, or its bin's sentence.
5. "Got it", Space or Enter → `Closed` → `timeScale = 1` and Pause works again.

`ItemFieldPresenter.Bind` (a new level, Restart, Retry) calls `HintController.Reset`, so every item may show its card again.
Challenge passes `null` instead of a controller: the glow and "Lives left" only. The tutorial uses the same card.

*Debugging:* no card → is `GameplayInstaller → Hint` set, and did this item have its card already? The game stays frozen →
something closed the card without `Closed`; only `HintView.Close` may close it. A new item without a reason shows its bin's
sentence. *Test:* Level 1, drop an item in a wrong bin: the clock must stand still until "Got it"; the same item wrong
again must not open the card.

### 5.7 Rules: retry, points, guide, misses, stars (`LevelModel`, `ScoringConfig`, `StarRating`)

- **Order:** the level's items are shuffled (Fisher–Yates, `System.Random`); `TakeNext()` hands them out in that
  order.
- **Retry:** a wrong drop sends that item back; it can be tried again while it lasts (D1).
- **Points by attempt** (per item): 1st try +10, 2nd +5, any later +2; a wrong drop gives 0.
- **Guide** (D7a): shown on the mistake that leaves only that item's correct bin untried:
  `item.WrongAttempts >= max(1, binCount − 1)`. Level 1 on the 1st mistake, Level 2 on the 2nd, Level 3 on the 3rd.
  The green glow is cleared when that item is sorted or missed. The hint card itself: section 5.6.
- **Missed** (D27): an item that runs out gives 0 points, counts in `MissedCount`, and was never right first time,
  so it lowers the stars like a mistake.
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
- **Clock.** Counts down from the level's limit (90 / 120 / 160 s since D118; 60 / 75 / 95 s since D94). Reaching 0 raises `TimeRanOut` once and the HUD
  shows "Masa tamat, teruskan!": the level carries on (items keep coming), with no bonus (D28).
- **Stop.** The clock freezes the moment every item has been sorted or missed.
- **Time bonus** = full seconds left × 1 point (0 after time-up).
- The clock shows `m:ss`, rounded up, and turns red in the last 10 seconds (Clock Warning Seconds, `PlayFieldConfig`); since v1.4 it also pulses once a
  second while red (`HudView.ShowTime`, D37). The score on the HUD counts up to each new value (0.3 s). Since D96 the
  clock's and the score's digits are drawn even-width (`EvenDigits`, §10.21), so the numbers don't shift as they change.

### 5.9 3D items and bins: model stage, timer outline, lid (D46, D48)

Since v1.5 the 36 waste items and the four bins are the developer's own **Blender models** (D46), shown live in 3D
(D48, the developer's request, 29 Oct 2026): each item turns slowly while it is on screen, a white outline around it
drains like a clock, and a bin's lid opens while an item is dragged over it. The rest of the game is still 2D.

**Why it is built this way.** All of Recreo is uGUI on *Screen Space – Overlay* canvases, drawn by the URP **2D
Renderer**. That renderer can't light 3D meshes, and an overlay canvas is always drawn on top of any camera. So the
models are not put on the canvas: each one is filmed by its own small camera, far away from the UI, into a **render
texture**, and the UI shows that texture in a `RawImage` (section 2). The item and bin cards stay ordinary UI, so
dragging, dropping, hover, the guide and every animation work exactly as before. *Since 21 Nov 2026 (D71, phase B0)
the main camera draws with a Universal Renderer too (`RendererMain`, §10.13), so the reason above no longer holds;
the models are still filmed into render textures until the later phases of the move (B3–B4) put them in the scene.*

**Parts**

| Part | Where | What it does |
|---|---|---|
| `Renderer3D.asset` | `Assets/Settings/`, renderer **index 1** of `UniversalRP.asset` | A URP Universal (Forward) renderer, no post-processing, so the stage cameras can light 3D models. Index 0 (`RendererMain`, a Universal Renderer since D71; the 2D Renderer before 21 Nov 2026) is the default for the main camera |
| Visual effects (D58) | `VisualEffectsConfig`, `BackLight`, the toon and soft shadow shaders | Since 3 Nov 2026 the stage also applies toon shading, studio lighting, sharper pictures and the values for soft shadows: section 5.24 |
| Layer `Models3D` | layer 8 (Project Settings → Tags and Layers) | Everything in the stage is on it; the stage cameras draw and the stage lights light only this layer; the main camera's culling mask leaves it out |
| `ModelStage` | GameObject `ModelStage` in `Gameplay` and `Challenge`, at (5000, 0, 0), children `KeyLight` and `FillLight` (directional, no shadows, culling mask `Models3D`) | Rents a **slot** per item and per bin; spins the items; sets a flat ambient light in `Awake` |
| `ModelSlot` | made by the stage at run time: `ItemSlot` / `BinSlot` → `Pivot` (holds the model) + `Camera` | `Texture` (what the UI shows), `Spinning`, `FindPart(name)` |
| Models | `Art/Models/Items/Item_<id>.fbx` (36), `Art/Models/Bins/Bin_<CATEGORY>.fbx` (4; since bins v3, 10 Nov 2026, also `Bin_<CATEGORY>_Dirty.fbx`, `_Full.fbx` and the logo pictures `BinLogo_<CATEGORY>.png`); materials in `Art/Models/Materials/` (URP Lit), textures in `Art/Models/Items/Textures/` | Assigned in `WasteItemData.model` and `CategoryCatalog` → `binModel` |
| `Recreo/UI/ItemOutline` | `Art/Shaders/ItemOutline.shader`, material `M_ItemOutline.mat` | The timer outline, drawn by the item's `RawImage` |
| `LifetimeColour` | `Gameplay/Model/LifetimeColour.cs` (static) | The outline's colour for the share of time left |
| Bin pictures | `Art/Bins/Bin_Paper.png`, `_PlasticMetal`, `_Glass`, `_General` (512 × 512) | Stills of the 3D bins (lid shut, no English title) for the main menu's decorative bins and the How to Play cards; `CategoryCatalog` → `binPicture` |

**A slot.** `CreateSlot` makes a `Pivot` and a `Camera`: orthographic (no perspective, so the model's size doesn't
depend on its distance), clearing to transparent black, culling mask `Models3D`, renderer index 1, no HDR, no
shadows, drawing into a `RenderTexture` (items 256 × 256, bins 320 × 400, 32-bit colour with alpha, 4× anti-aliasing).
Slots are placed 10 units apart along X, so each camera sees only its own model.

**Items: flow**

```
ItemLayerView.Create() → view.UseStage(stage)
ItemFieldPresenter places a card → view.Show(name, item.Data.Model, item.Data.Icon)
  → stage.RentItem(model)
       a free slot from the pool (Stack), or a new one
       Instantiate the FBX under the Pivot; every part on layer Models3D; centred on the pivot (renderer bounds)
       Pivot turned to itemRestYaw (200°: the FBX's front faces away in Unity, so 180° + 20°)
       FrameItem: camera from itemViewDirection (a little above and to the right, like the renders); orthographic size
         from the item's height and its footprint radius (the widest it can get while spinning) × itemPadding 1.15
       Spinning = true
  → RawImage.texture = slot.Texture; RawImage.material = a copy of M_ItemOutline
  presenter: view.SetSize(Item Size, Model Overhang); view.SetOutlineStyle(width, dark edge); SetTimeLeft(1, white)
Every frame
  ModelStage.Update: every spinning slot turns spinDegreesPerSecond (60°) × Time.deltaTime around the vertical axis
                     (game time: pausing stops it); with Reduce animations every item is held at itemRestYaw instead
  DraggableItemView.Update: slot.Spinning = !dragging (a carried item stands still)
  ItemFieldPresenter.Tick: f = item.TimeLeft / item.LifetimeSeconds; view.SetTimeLeft(f, LifetimeColour.For(f, config))
The card is destroyed (sorted, missed, end of run) → OnDestroy → stage.Return(slot): model destroyed, camera off,
  slot pushed back for the next item; the material copy destroyed
```

**The timer outline** (the developer's idea, after Roblox's ProximityPrompt ring). The shader runs for every pixel of
the item's `RawImage` (240 × 240, a little larger than the card, so the outline has room):
- **Outline.** If this pixel is empty (alpha 0 in the render) but one of the pixels around it, up to `_OutlineWidth`
  (5) texels away, belongs to the item, it is painted `_OutlineColor`. It looks in 16 directions at the full width and
  8 at half. So the outline follows the item's own shape, whatever angle the spin shows.
- **Drain.** The pixel's angle around the centre is turned into a number from 0 to 1, clockwise from 12 o'clock
  (`frac(atan2(x, y) / 2π + 1)`). The outline is drawn only where that number is at least `1 − _Fill`. At `_Fill` 1 the
  ring is whole; as `_Fill` goes down it empties **clockwise from the top**; at 0 it is gone.
- **Dark edge.** A soft dark band `_EdgeWidth` (2) texels outside the outline at `_EdgeAlpha` (0.45), so a white
  outline still shows on the light backgrounds (the campus photo; Challenge was cream until D123). Set **Dark Edge Strength** to 0
  in `PlayFieldConfig` to turn it off. (The width and edge on `M_ItemOutline` itself are only its starting values;
  each item's copy gets the config's.)
- It keeps the standard UI shader parts (stencil, `RectMask2D` clipping, vertex colour), so a CanvasGroup fade and the
  missed-item flight still work. It blends premultiplied (section 2).

**Colour** (`LifetimeColour.For(fraction, config)`, the developer's choice; the shares and colours are fields in
`PlayFieldConfig`): white while more than about half the time is left (55 %),
then quickly yellow at 50 %, orange at 30 %, red at 15 %, red to the end. Between those points it blends.

| Time left | Colour |
|---|---|
| 100–55 % | white |
| 55 → 50 % | white → yellow (1, 0.86, 0.18) |
| 50 → 30 % | yellow → orange (1, 0.55, 0.1) |
| 30 → 15 % | orange → red (0.9, 0.18, 0.14) |
| under 15 % | red |

The outline follows the item's own clock, so it freezes while the item is held (its life pauses) and while the game
is paused, and it still drains with Reduce animations (it is information, not decoration). A golden item's whole life
is 60 % of a normal one, so its outline drains about 1.7 × faster (section 6.9). `ItemWarned` still fires at 2 s left,
for the warning sound slot.

**Permanent bin rigs (editor-first, 8 Nov 2026).** The developer's editor-first rule (`CLAUDE.md`) asks for fixed
content to be built in the Editor, so the four bins of Gameplay and Challenge now have saved rigs, like the main menu's
(D60, section 10.10), and the scenes show their real 3D bins in Edit Mode:
- **Objects:** `ModelStage/BinRigs/BinRig_<Category>` (a `ModelRig`: `Pivot` with an instance of the bin's FBX, its
  English title switched off, and an orthographic `Camera` on the `Models3D` layer with the 3D renderer). Each draws
  into a saved `Art/RenderTextures/RT_PlayBin_<Category>.renderTexture` (Bin Texture Width/Height × Picture Scale, the
  anti-aliasing and mipmaps of the settings; shared by both scenes, which are never open together). The rigs sit at
  y = 100 under the stage, away from the item slots it makes in Play.
- **Wiring (scene overrides on each `UI_Bin` instance):** `BinView` → **Rig**; `Body/Model` (RawImage) shows the texture
  and is saved switched on; `Body/Shadow` shows it through `M_SoftShadow`, offset by Bin Shadow Offset; `Body` (the
  drop target) is saved see-through (alpha 0), as `BinView.Setup` makes it in Play.
- **In Play:** `BinView.Setup` → `ModelStage.AdoptRig(rig)` (the toon style, the picture scale for the ink, the lid
  hinge); nothing is created. `SwapModel` works on a rig too (the dirty and full models, D64). Without a rig (or an
  incomplete one: no camera, pivot, model or texture) it falls back to `RentBin` as before.
- **Made by** **Recreo → Tools → Rebuild play field bin rigs (open scene)** (`MenuLookTool.RebuildPlayBinRigs`, sharing
  `BuildBinRig` and `RigTexture` with the menu's tool). Run it with Gameplay open, then with Challenge open, after
  changing a bin's FBX (the logos, D64's models), Bin Texture Width/Height, Picture Scale or the bin framing; it
  replaces the old rigs and saves the scene.
- **Edit Mode** shows the models' own materials (the toon style is applied in Play), lit by the scene's ambient light,
  which the tool sets to `PlayFieldConfig.Ambient`. A rig draws itself once when the scene opens (`ModelRig`).
- **Limits:** the bins' picture size no longer follows Picture Scale or Bin Texture Size live: rebuild the rigs. A bin
  hidden in a level (Level 1 shows two) keeps its camera running, as the rented slots did.

**Bins: model and lid**

```
Bins.Setup → bin.Setup(name, colour, entry.BinModel)
  → since 8 Nov 2026: stage.AdoptRig(bin's saved rig) (see "Permanent bin rigs" below); only if the rig is missing:
  → stage.RentBin(model): a new slot (not pooled), the FBX turned binYaw (180°) so its label faces the camera,
    the model's English title (*_Title_Mesh / *_Title) switched off, FrameBin: framed with the lid shut **and**
    fully open, so the open lid stays in the picture
  → lidHinge = slot.FindPart("LidHinge")   (matches "PAPER_LidHinge" and so on: an exact name or one ending in
                                            "_LidHinge"); lidClosed = its rotation
  → Model (RawImage).texture = slot.Texture; the Body image becomes invisible (alpha 0) but stays the drop target
BinView.OnPointerEnter while dragging → hover scale + SetLidOpen(true)
BinView.OnPointerExit → SetLidOpen(false), unless an item is going in
BinView.OnDrop → HoldLidOpen: open for lidHoldSeconds (0.35 s), then close; ItemDropped as before
ItemFieldPresenter.OnDragEnded → every bin.CloseLidIfIdle()   (a drag that ended anywhere else)
SetLidOpen: a 0.2 s tween (UiTween.Run, game time, OutCubic) of lidHinge.localRotation =
            lidClosed × AngleAxis(lidOpenDegrees × amount, lidAxis)   (−110° around the hinge's X axis);
            with Reduce animations it jumps
```

The bin's `Model` RawImage (Bin Size in `PlayFieldConfig`, 400 × 500, anchored to the bottom centre of the 300 × 300 `Body`, raycast off) draws the
can about 180 px wide and 330 px tall, standing on the body's bottom edge. With the bins anchored low (D26), the
bottom quarter is still off-screen. The bin's name and picture are on the can's label panel (D88: printed on the
model; until 2 Dec 2026 a UI name tag, then the D67 sticker, sat there). The points text (`Float`) moved from 175 to 210 px above the bin's centre, above the taller can. Without a
stage or a model, `Setup` shows the bin's still picture on the `Body` instead (or, with no picture either, the old flat
sprite in the bin's colour).

**In the Editor (not playing)** there are no 3D bins yet: the stage makes them when Play starts. So each scene bin's
`Body` uses its still picture (white, preserve aspect), and `Body/Model` is switched **off** in `UI_Bin` until
`Setup` turns it on, because a `RawImage` with no texture draws a plain white box (four of them joined into one big
white rectangle over the bins until this was fixed on 29 Oct). In Play Mode the body turns invisible and the 3D bin
draws over it. The real models are under `ModelStage` at x = 5000: in Play Mode, select `ModelStage` in the Hierarchy
and press F in the Scene view to see them.

**Bin pictures.** The four PNGs were rendered once in Unity (29 Oct) from the same models with the same camera angle,
lid shut and title hidden, then un-premultiplied and imported as Sprites. The main menu's `BinsDecor/Bin1..4` show them
(240 × 240, white, preserve aspect, pivot at the bottom so they still stand on the ground); `CategoryCardView.Setup`
shows them on the How to Play cards (`HowToPlayController` passes `entry.BinPicture`; without one it tints the old
placeholder). They don't update by themselves: if a bin model or a bin logo changes, render them again with
**Recreo → Tools → Render bin still pictures** (13 Nov 2026, `MenuLookTool.RenderBinStills`):
1. Open Gameplay, Challenge or MainMenu (the tool uses that scene's `ModelStage` lights).
2. Choose the menu command. The Console prints one line with the four files.
3. Nothing else to do: the four PNGs are overwritten in place (their Sprite settings stay) and the scene is not
   changed.

*How it works.* For each category in `CategoryCatalog` it makes a temporary, unsaved set-up far from the stage: the
bin's FBX on a pivot turned like the play field's bins (Bin Yaw), and a camera with the play field's view direction.
The camera's size is measured from the bin's corners, so the whole closed bin fills the picture with 4 % of air (the
play field's own framing leaves room for the open lid). The model gets the selected toon style through
`ModelStage.StyledCopy` (the same code the game uses), the camera draws once into a temporary 512 × 512 texture, and
the picture is read back and written as a PNG. *New concept, premultiplied alpha:* the camera draws on transparent
black, so a half-covered pixel at the bin's edge holds its colour already multiplied by how much of it is covered; a
sprite wants the plain colour with the coverage as alpha, so the tool divides it back (`Unpremultiply`).

*Limits.* The studio reflection the game adds in Play is not in a still, so it is a little flatter than the bin in a
level. If the Console says the render pipeline is not running, click the Game view once and run it again.

**Bins v3: logo, polish, dirty and full versions (10 Nov 2026, Iteration 28).** The developer asked for the bins to be
updated in Blender ("for all bin asset that needed") and chose the full set, with the logo as an image on the label.
Claude added the new parts through the Blender MCP on top of the developer's v2 bins; the developer checks them.

| Piece | Where | What it is |
|---|---|---|
| Source | `BlenderSource/Recreo3DAssets/recreo_bins_v3.blend` (`recreo_bins_v2.blend` is untouched) | The four bins with the new parts; the dirt and overflow objects are hidden in the viewport |
| Scripts | `BlenderSource/Recreo3DAssets/Scripts/bin_logos.py`, `build_bins_v3.py` | `bin_logos.draw` paints each logo from flat shapes into a PNG; `build_bin(name)` adds the parts; `export_all()` writes the 12 FBX to `FBX/Bins_v3/` |
| Clean bins | `Art/Models/Bins/Bin_PAPER.fbx`, `Bin_PLASTIC_METAL.fbx`, `Bin_GLASS.fbx`, `Bin_GENERAL.fbx` (same file names as v2, so every reference held) | v2 plus `<NAME>_Logo` and `<NAME>_V3_*` (a frame round the label, hub caps, a hinge bar, a lid rim, a band round the body); 2,623 faces |
| Dirty bins | `Bin_<NAME>_Dirty.fbx` | The clean bin plus `<NAME>_Dirt_*`: drips, grime, smudges and lid blotches as thin dark shapes |
| Full bins | `Bin_<NAME>_Full.fbx` | The dirty bin plus `<NAME>_Full_*`: a black liner over the rim, a heap and rubbish that suits the bin; the lid rests open about 20° |
| Logos | `Art/Models/Bins/BinLogo_<NAME>.png` (512 × 512, on the label's own colour, no words) | Version 2 (Iteration 29). Paper: two sheets; Plastic & Metal: a ribbed water bottle and a drink can; Glass: a long-necked bottle and a jar, with shine streaks; General Waste: a tied rubbish bag and an apple core. The three recyclable bins also carry the recycling arrows |
| Wiring | `Data/Config/CategoryCatalog.asset` → each category's **Bin Model**, **Bin Model Dirty**, **Bin Model Full** | Section 5.28 (*Dirt*) explains when each shows |

- **Logo pictures, version 2 (10 Nov 2026, Iteration 29).** The developer: "The bin logo should be easy for player to recognize." In the first set the Plastic & Metal and the Glass pictures were both a dark bottle with a white label beside a round container, so each logo was redrawn with its own silhouette (the table above) and the recycling arrows were made bigger. Glass shows a bottle and a jar, not a drinking glass: drinking glasses are not collected with bottles and jars. Only the four PNGs changed; the first set is in `Archive/2026-11-10_logos_v1/`. To redraw them, change the shapes in `Scripts/bin_logos.py` and run its `draw(name, bg, path)` in Blender for each bin (`bg` is the label's colour, the PNG's corner pixel), then copy the PNGs to `Art/Models/Bins/`. A contact sheet of the 12 bins is in `BlenderSource/Recreo3DAssets/Renders/Bins_v3/Bins_v3_ContactSheet.png`.
- **How the logo reaches the screen.** `<NAME>_Logo` is a small square with UVs (*new concept, UV:* the coordinates that
  say which part of a picture lands on which part of a mesh), on its own material `Bin_<NAME>_Logo`, whose picture is
  the PNG. The toon styles are URP Lit-named, so `ModelStage.ToonCopy` carries the picture into the selected style like
  it does for the items' textures. The logo sits on the label's upper part; the game's name tag covers the middle.
- **To change a logo:** overwrite `BinLogo_<NAME>.png` with another 512 × 512 PNG (keep the label's colour as its
  background). No Blender needed. Then render the bin stills again (Recreo → Tools → Render bin still pictures). The bins inside the main menu's
  diorama have the logo as modelled shapes (that scene uses no image textures), so they change only when
  `Diorama_Menu` is exported again.
- **What the game still relies on:** the names. `BinView` finds `<NAME>_LidHinge` by its suffix and reads the lid's
  rest angle from the model, so the full bin keeps its lid ajar and still opens it on drag-over. The v3 FBX carry no
  title text (the game hid it anyway).
- **After a bin FBX changes:** Recreo → Tools → *Rebuild main menu bin rigs* (MainMenu open) and *Rebuild play field bin
  rigs* (Gameplay, then Challenge), and *Render bin still pictures*.

**Bins v4: the lid from the developer's photos, baked grime, detailed full bins, Figma labels (28 Nov 2026, Iteration
53, D79).** Built in Blender by Claude (`BlenderSource/Recreo3DAssets/recreo_bins_v4.blend`, `Scripts/build_bins_v4.py`;
v3 untouched). Same object names, hinge and pivot as v3, so nothing in the game's code changed.

- **Lid.** In the body's colour, like two photos of Malaysian wheelie bins:
  - a plate with a chamfered top edge;
  - a deep skirt with a step near its bottom, rising at the back so it clears the hinge;
  - a raised panel, a finger tab at the front, and two carry loops at the back (`<NAME>_V4_LidLoopL/R`).

  `<NAME>_Lid`, `_LidTop` and `_LidGrip` stay children of `<NAME>_LidHinge`.
- **Grime** (Dirty and Full only).
  - **What it is:** a picture, `BinGrime_<NAME>.png` (1024²), on material `Bin_<NAME>_Grime`, which has a white base
    colour times the picture. It covers the body, the lid and the loops, unwrapped together.
  - **How it was made:** baked with Cycles from a procedural stack, the blender-texturing skill's method of one
    physical cause per layer, times noise:
    - runs of dirt from under the rim, each its own length;
    - a darker, uneven tide line at the base, with small splashes;
    - pale scuffs low down, old stains, grime in corners (ambient occlusion);
    - a dirtier inside and a fine dust film on what faces up.
  - **Colours:** darker or paler shades of the body's own colour, so it reads as weathered plastic.
  - **Why a picture:** the game's toon shaders read a picture, not vertex colours.
- **Full bins.**
  - The lid rests **30°** open (v3: 20°, and the rubbish showed through it).
  - A black liner is folded over the front rim and the front of the sides. It stops short of the back, where the lid's
    skirt comes down.
  - Detailed rubbish from the town's litter builders, built with fewer sides so it isn't decimated into shards:
    - Paper: crumpled paper, sheets, two open boxes, a bundle.
    - Plastic & Metal: cans, PET bottles, carrier bags.
    - Glass: glass bottles and jars.
    - General Waste: three bin bags, food boxes, carriers, paper, cans.
  - Each piece settles into the lowest of several spots on the heap (rays from its lowest points), stays inside the
    walls below the rim, and is pushed under the lid's underside.
  - All the rubbish is one object, `<NAME>_Full_Rubbish`, on one material, `Bin_Rubbish`. Each face's UVs point at its
    colour in `BinRubbish_Palette.png` (16 × 16 colours of 8 px; Point filter, no mipmaps, so colours don't bleed).
  - 11–27k triangles of rubbish per bin.
- **Label.**
  - **Design:** in Figma, file "Recreo - Bin labels v4" (https://www.figma.com/design/lERjqaZc2Sv4TrHQfMFYsl),
    components `BinLabel/PAPER`, `/PLASTIC_METAL`, `/GLASS`, `/GENERAL`, built from `Scripts/bin_label_svgs.py`. Each
    has:
    - a white card in the bin's deep colour;
    - a band with a white recycling symbol (General Waste: a wheelie bin);
    - a big pictogram, and three chips showing what goes in.

    No words, so it suits both languages.
  - **Export:** to `BinLabel_<NAME>.png` (640 × 880, the panel's own shape), next to the FBX.
  - **On the model:** `<NAME>_Logo` now covers the whole label panel, and the panel (`Bin_<NAME>_Label`) takes the deep
    colour.
  - **Replaced on 2 Dec 2026 (D88)** by the Marker Sticker and Stencil Spray labels, with the bin's name: see *The bin
    labels on the 3D bins, in two looks* below (the v4 pictures are in `Archive/2026-12-02_bin_labels_v4/`).
- **The menu town's four bins** are rebuilt from the clean FBX by `BlenderSource/Dioramas/menu_bins_from_fbx.py`. The
  label is copied into a 24 × 33 grid of vertex colours, because the menu town has no textures.
- **Unity.**
  - Files: the 12 FBX plus `BinGrime_*`, `BinLabel_*` and `BinRubbish_Palette` in `Art/Models/Bins/`. The FBX find
    them by name (path mode Strip).
  - Archived: `BinLogo_<NAME>.png` and the black-lid FBX (an earlier attempt the same day) in
    `Archive/2026-11-28_bins_black_lids/`. The v3 originals are in `Archive/2026-11-28_bins_before_black_lids/`.
  - Rebuilt with the commands above: the rigs and the stills.
  - Since D88 the model's label is what the player sees in play too (the D67 sticker is gone).
- **Status:** ⚠️ Not seen in Play (a full bin with its lid at 30°, the grime in a level). Seen in Blender and in the still
  pictures.

**The bin labels on the 3D bins, in two looks (D88, 2 Dec 2026).** The developer's screenshot showed the D67 sticker
(a white card drawn by the UI over the bin) poking past the Paper bin's edge. They asked: "Can we redesign the bin
label and stick it to the bin instead of just overlapping it?" After turning down a voxel look ("not
minecraft-looking") and a clean flat decal ("I don't want a corporate looking logo"), they chose: "I want marker
sticker but the paper should match the bin colour slightly. Just add both stencil spray and marker sticker, make it so
that I can swap it in sandbox setting", and agreed that the label belongs on the 3D bin itself ("shouldnt this go to
blender so it would stick to the bin?"). So since D88 there is **no UI sticker and no name tag**: the bin's picture and
its name are printed on the label panel of the 3D model, so the label tilts, shades, pixelates and gets dirty with the
bin and can never stick out past it.

*The two looks.* Both show a flat icon of what goes in (Paper: sheets and a box; Plastic & Metal: a bottle and a can;
Glass: a wine bottle and a jar; General Waste: a tied bag and an apple core), outlined in the bin's own deep colour, and
the bin's **English** name under it (the developer's choice: real Malaysian bins are labelled in English, and a picture
can't follow the language setting).
- **Marker Sticker** (the default): a paper sticker tinted 20 % toward the bin's colour, stuck on slightly crooked
  (−2.5°) with two bits of tape, the icon drawn by hand (wobbly lines, colours filled a little off the lines) and the name
  in Permanent Marker (the main menu logo's font, D83).
- **Stencil Spray:** sprayed straight onto the bin through a stencil, in the bin's deep colour only, with rough edges
  and a soft overspray; the name in Saira Stencil One (the UI kit's title font, D72).

| Piece | Where | What it does |
|---|---|---|
| The design | Figma file "Recreo - Bin labels v4" (https://www.figma.com/design/lERjqaZc2Sv4TrHQfMFYsl), section *Bin labels v7 (in the game)*, components `BinLabel v7 Marker/<NAME>` and `BinLabel v7 Stencil/<NAME>` (640 × 880, the label panel's shape) | The source. Built by `BlenderSource/Recreo3DAssets/Scripts/bin_labels_v7.js` (run with the Figma MCP's `use_figma`) |
| The Marker pictures | `Art/Models/Bins/BinLabel_<NAME>.png` (and the same files in `BlenderSource/Recreo3DAssets/Textures/`) | The model's own label picture: the FBX's `Bin_<NAME>_Logo` material finds it by name. So Edit Mode, the still pictures and the menu town all show the Marker look |
| The Stencil pictures | `Art/Models/Bins/BinLabel_<NAME>_Stencil.png` (also copied to `BlenderSource/Recreo3DAssets/Textures/`) | Only used in Play, when the Configuration window picks Stencil Spray. Same import settings as the Marker ones (sRGB, alpha is transparency, max 2048; since 3 Dec 2026 mipmaps on, Trilinear, see *Crisp bin labels* below) |
| The pictures per bin | `CategoryCatalog.asset` → each category's **Bin Label Marker** and **Bin Label Stencil** (Texture2D) | `CategoryCatalog.Entry.BinLabel(style)` gives the one for a style; `Bins.Setup` passes both to `BinView.Setup` |
| The switch | `PlayFieldConfig.asset` → *Bin label (D88)* → **Bin Label Style** (`BinLabelStyle` enum: Marker Sticker, Stencil Spray) | Recreo → Configuration → Items & 3D (the tab draws PlayFieldConfig's Inspector, so the field appears there by itself). Changes at once, also during play |
| The label face | `<NAME>_Logo` on each 3D bin (a child of `<NAME>_Label`, which is the panel with its frame) | `BinView` finds it with `slot.FindPart("Logo")` and sets its picture |
| Code | `BinView.ApplyLabel(force)` | Below |

*What `ApplyLabel` does.* It runs in `Setup`, every frame in `Update`, and again after a swap to the dirty or full model
(`ShowFill`), because the new model has its own label face.
1. It reads `stage.Config.BinLabelStyle` and the selected toon style. If neither changed since the last time (and it
   isn't forced), it stops, so most frames cost nothing.
2. **Stencil Spray:** it fills a `MaterialPropertyBlock` (per-renderer values over a material, explained in section 5.29, *New concept, MaterialPropertyBlock*) with the stencil picture under `_BaseMap` and `_MainTex`,
   and under the selected toon style's own texture names (`ToonStyle.TextureProperties`; a third-party toon shader may
   call its picture something else), and sets that block on every renderer under `<NAME>_Logo`.
3. **Marker Sticker:** it clears the block (`SetPropertyBlock(null)`), so the renderer shows its material's own picture,
   which is the Marker one. (Since 3 Dec 2026 the block also carries the crisp mark when Crisp Bin Labels is on, so it is cleared only
   with that switch off: see *Crisp bin labels* below.)

*Why a MaterialPropertyBlock and not a new material.* `ModelStage` swaps every bin renderer's materials for toon copies
when toon shading or the style changes (D58, D60). A material set by `BinView` would be overwritten by that swap; a
property block belongs to the renderer and survives it, and nothing is copied. (The SRP Batcher can't batch a renderer
that has a block; four label faces is nothing.)

*What was removed.* `UI_Bin.prefab` → `Body/Logo` (the sticker Image) with `NameTag/Label` (the name text);
`BinView`'s `label`, `logo` and `nameTag` slots, `FindModelLabel` and `ApplyLogoLayout`; `PlayFieldConfig`'s Bin Logo
Sticker, Bin Logo Size, Bin Logo Offset and Bin Name Tags; `CategoryCatalog`'s Bin Logo. *Rebuild play field bin rigs*
no longer saves the model's label off. The four sticker pictures are archived in `Archive/2026-12-02_bin_stickers_D67/`,
the turned-down Figma scripts (voxel v5, flat v6) in `Archive/2026-12-02_bin_label_trials/`, and the bins v4 labels
in `Archive/2026-12-02_bin_labels_v4/`. `BinView.Setup` still takes the bin's name (kept in `DisplayName`), but nothing
on screen shows it now.

*The label panel's colour.* The panel round the label face (`Bin_<NAME>_Label`, built in `build_bins_v4.py` in the
bin's deep colour) shows as a darker frame round the sticker, like a recessed label holder. It was left as it is; to
change it, edit `LABEL_DEEP` in `build_bins_v4.py` and export the 12 bin FBX again.

*To change a label.* Edit its component in Figma (or the colours and shapes in `bin_labels_v7.js` and run it again),
export it 1× as PNG over the file above (Marker: both copies), then in Unity run Recreo → Tools → Render bin still
pictures (for How to Play and the Recycling Guide), and rebuild the menu town's bins in Blender
(`menu_bins_from_fbx.py` in `Diorama_Menu.blend`, save, `dio.export('Menu')`), because the menu town copies the Marker
picture into vertex colours. The bin FBX don't need exporting again: they read the PNG by name.

*How to test.* Start Level 1: both bins show the Marker label on their fronts. Open Recreo → Configuration → Items & 3D and
set Bin Label Style to Stencil Spray: the labels change at once; set it back. Change the toon style in the Visual
Effects tab while Stencil Spray is picked: the stencil stays. Play Level 2 until a bin is dirty and full: its label
keeps the picked look.

*Debugging.* The label face shows the Marker look while Stencil Spray is picked: the category's Bin Label Stencil is
empty in the catalog, or the model has no object ending in `_Logo`. The label is blank white: the Marker PNG is not
next to the FBX under its exact name (reimport the FBX). A bin hidden at the start of a level (Level 1's Glass and
General) catches up as soon as it shows, because `Update` only runs on an active bin.

*Limits.* The name is in English in both languages. The label is small on screen (the panel is about 90 × 100 units on
a 1920 × 1080 screen), so the name is readable but small. The menu town's bins show only the Marker look, as a 24 × 33
grid of vertex colours.

**Crisp bin labels (a fix of D88, 3 Dec 2026).** The developer found the label text "too pixelated" in Play (a
screenshot of the Paper, Plastic & Metal and Glass bins). The selected toon style, Recreo Cel + Ink, has Pixel Size 2,
so the bins' pixel look (`PixelSample`, section 5.25) drew the whole bin, label included, in 2-texel blocks; and the
label pictures had no mipmaps, so their thin strokes broke up when the label was shrunk into the bin's render texture.
Now the label is drawn smoothly while the rest of the bin keeps its blocks.

*New concept: mipmaps.* A mipmap chain is a set of smaller copies of a texture (½, ¼, ⅛ … of its size) made when it is
imported. When a texture is drawn much smaller than it really is, the GPU reads the copy closest to the size on screen,
so every screen pixel gets the average of the texels it covers. Without them it picks one texel here and there, and thin
lines (like a marker stroke) break up or flicker. Trilinear filtering also blends between two neighbouring copies.

*New concept: an alpha mark.* The bin's render texture has four channels (red, green, blue, alpha). An opaque surface
normally writes alpha 1; around the bin the texture is transparent (alpha 0), and at the bin's anti-aliased edges alpha
comes only in quarters (4× MSAA: 0.25, 0.5, 0.75). So a value like 250/255 (0.98) can't occur by chance, and a shader
can write it on purpose to tell a later shader "this pixel is a label".

| Piece | Where | What it does |
|---|---|---|
| The switch | `PlayFieldConfig.asset` → *Bin label (D88)* → **Crisp Bin Labels** (on) | Recreo → Configuration → Items & 3D, under Bin Label Style. Off = the label in blocks like the bin (the look before the fix) |
| The mark | `Toon.shader`, `ToonCelInk.shader`, `ToonPixelCel.shader` → hidden property `_RecreoCrisp` (0 by default) | With it at 1, an opaque surface writes alpha 250/255 instead of 1; colour and shading don't change. The three third-party styles don't have it |
| Who sets it | `BinView.ApplyLabel` | Puts `_RecreoCrisp` = 1 in the label face's MaterialPropertyBlock (the same block that carries the Stencil picture), so only `<NAME>_Logo` is marked |
| Who reads it | `PixelSample.shader` | Reads the alpha of the exact texel under the pixel (`tex2Dlod` at the texel's centre, no filtering). 250/255 (± 0.006) → the picture is read smoothly, with `tex2Dgrad` and the mipmaps; anything else → blocks as before. An alpha above 0.97 is then drawn as 1, so the label isn't see-through |
| The pictures | the eight `Art/Models/Bins/BinLabel_*.png` | Mipmaps on, Trilinear, anisotropic level 4 (still Sprite, 640 × 880) |

*What `ApplyLabel` does now.* Step 1 also reads `stage.Config.CrispBinLabels` and stops only if the style, the toon
style and the switch are all unchanged. The block is cleared and filled every time: `_RecreoCrisp` = 1 when the switch is
on, plus the Stencil picture when that look is on. Each label renderer gets the block if either is set, or no block
(`SetPropertyBlock(null)`) when the Marker look is on with the switch off.

*How to test.* Start Level 1 with the default Cel + Ink style: the names "PAPER" and "PLASTIC + METAL" read cleanly
while the bins' outlines and lids stay in blocks. Configuration → Items & 3D → untick Crisp Bin Labels: the names break into
blocks at once; tick it again. Swap Bin Label Style to Stencil Spray: still smooth. Level 3 shows all four.

*Debugging.* Still in blocks: the switch is off; the selected toon style is a third-party one (no `_RecreoCrisp`); the
label face isn't found (`slot.FindPart("Logo")`); the surface is see-through (`_Surface` 1, the mark is opaque only).
A label that looks faintly see-through: the PixelSample fix for alpha > 0.97 is missing. Odd smooth dots elsewhere on a
bin: something else writes alpha near 250/255 (check a new shader on the bins). `ContentTests.TheBinLabels_StayReadable_InThePixelLook`
checks the switch, the mipmaps and both shaders' parts.

**The bin names on paper (D92, 10 Dec 2026, Iteration 76).** *Each play-field bin shows its name in the player's
language, hand-written on a torn paper strip under its lid (the beta's F5: the testers found the 3D label hard to read,
on a phone most of all).*
- **What the player sees.** Across the plain band between the lid and the printed label, a thin strip of crumpled paper
  with the bin's name in Permanent Marker, dark ink (#2A1D11), tilted a little (Paper 1.3°, Plastic & Metal −1.5°,
  Glass 0.7°, General Waste −1.1°). All four strips are 220 × 52 canvas units; the name shrinks (32 → 16 pt) to fit on
  one line. No shadow or outline. Settings → Bin names off hides them (section 9).
- **How it runs.** `Bins.Setup` calls `BinView.Setup(name, …)`, which writes `nameChip.text` and shows the strip
  (`nameChip`'s parent, `NameChip`) only while `BinNamesSetting.On`. It is read when a level, Challenge or the practice
  room sets up its bins, so a change in Settings shows from the next level. Nothing else touches it.
- **Why a child of the bin's picture.** `NameChip` is a child of `Body/Model` (the RawImage that shows the 3D bin),
  anchored at 0.435 of its height. So it keeps its place on the bin whatever Bin Size is, bounces and shakes with the
  bin, draws under the hold ring, and needs no `WorldPointFollower` (the town's chips need one because they follow a
  point of a 3D scene).
- **Prefab and Inspector.** `UI_Bin.prefab` → `Body/Model/NameChip`: Image (`Art/UI/Paper_Strip_Thin.png`, Simple,
  Raycast Target off, 220 × 52, anchors and pivot at (0.5, 0.435)) → child `Name`: TextMeshPro in Permanent Marker SDF,
  ink, centred, no wrapping, auto-size 16–32, inset 14 left and right and 6 top and bottom, Raycast Target off.
  `BinView` → Name Chip = `Name`. In Gameplay and Challenge each bin's `NameChip` has its own Z rotation and the Malay
  name (prefab overrides), so Edit Mode reads right; in Play `Setup` writes the name in the game's language.
- **The tool.** Recreo → Tools → **Build bin name chips (UI_Bin prefab, Gameplay and Challenge)**
  (`Editor/BinChipTool.cs`). It won't run while the open scene has unsaved changes. It adds the game's characters to
  the Permanent Marker font asset (a dynamic font that held only the logo's letters, section 2), rebuilds `NameChip`,
  wires the slot, sets the tilts and Malay names in both scenes, removes overrides the rebuild left dangling and saves.
  Safe to run again. The look is set by its constants: `BandHeight` (0.435), `PaperSize` (220 × 52), `TextInset`,
  `FontMax` / `FontMin` (32 / 16), `Tilts`, `Ink`.
- **The pictures.** `Art/UI/Paper_Strip.png` (512 × 194: the developer's AI-generated paper, made with Nano Banana 3, its background removed;
  used by the town's chips) and `Art/UI/Paper_Strip_Thin.png` (512 × 121: its middle cut out, the torn top and bottom
  edges kept; used by the bins). Import: Sprite (Single), mipmaps on (both are drawn small), Clamp, Bilinear;
  `Paper_Strip` has a border (40, 30, 40, 30) for slicing. `ASSET_TRACKER.md` 2D-41.
- **Design choices.** Under the lid, because the bins run off the bottom of the screen (no room under them) and the band
  there is plain. The name only, because the bin's colour already says the rest. One size for all four so the row
  stays even, each with a slight tilt so it looks stuck on by hand (the look check, `NextUpdate.md`). The 3D label (D88)
  stays English, as on real Malaysian bins. A first version on a kraft chip (Archivo Bold) was turned down ("it look
  ugly like this and not intuitive"); the first paper strip (220 × 84) covered the lid and the printed label (defect
  61), so the bins use the thin cut.
- **Limits.** The four strips are the same picture, only tilted differently. The setting applies from the next level and
  is not on the pause card. A long name gets smaller text.
- **Debugging.**
  - No strip → Settings → Bin names is off (PlayerPrefs `settings.binNames` = 0), or `BinView` → Name Chip is empty
    (run the tool).
  - A square instead of a letter in Edit Mode → run the tool again (it adds the characters).
  - The strip over the lid or the label → change `BandHeight` or `PaperSize` in the tool and run it.
  - A strip with no tilt → the tool tilts Gameplay's and Challenge's bins only.
- **How to test.** Back up PlayerPrefs. Play Level 3 or Challenge (four bins): each strip under its lid, the name
  readable, the printed label clear. Switch to Malay and look again. Settings → untick Bin names → start a level: no
  strips; tick it again. `ContentTests.TheBinNameChips_AreUnderTheLid_AndWired` checks the prefab, the picture, the
  slot, the Settings switch and the string.
- **Status.** ✅ Play, Claude, 10 Dec 2026 (Challenge, English, 1920 × 1080, `Screenshot/D92_PaperChips_Bins_Play.png`);
  the look accepted by the developer. ⚠️ Not seen: Malay, Levels 1–3, the practice room, Bin names off in a level, a
  dirty or contaminated bin with its strip, a phone.

| Check | Status |
|---|---|
| Labels readable in Play with Cel + Ink at Pixel Size 2 (Levels 1 and 3, Marker Sticker and Stencil Spray) | ✅ 3 Dec 2026 (screenshots) |
| The switch off brings the blocks back, live | ✅ 3 Dec 2026 |
| The Recreo Toon and Recreo Pixel Cel styles with the mark; Challenge; a phone | ⚠️ not seen |

| Check | Status |
|---|---|
| Both pictures per bin, 640 × 880, in `Art/Models/Bins`; Marker is the default; no Logo or NameTag in `UI_Bin`; every bin model's `_Logo` uses the Marker picture | ✅ 2 Dec 2026 (`ContentTests.TheBinLabels_AreOnThe3DBins_InTwoLooks`) |
| The play-field rigs rebuilt in Gameplay and Challenge with their labels on; the four stills rendered again (the Paper still looked at) | ✅ 2 Dec 2026 (Edit Mode readback) |
| In Play, Level 1: the Marker labels on Paper and Plastic & Metal; Stencil Spray picked during play shows the stencil on both; back to Marker clears it | ✅ 3 Dec 2026 (screenshot `Screenshot/bin_labels_D88_stencil_play.png`, property blocks read back) |
| The menu town's four bins with the Marker mosaic | ✅ 3 Dec 2026 (in Blender); ⚠️ not seen in Unity |
| A hidden bin catching up when it shows, a dirty or full bin's label, a toon style change while Stencil is picked, Challenge, a phone | ⚠️ not seen (the developer tests it) |
- **Debugging.** *A white or blank square on the label:* the logo material lost its picture; the PNG must sit next to
  the FBX under its exact name, then reimport the FBX. *No dirty or full bin in a level:* that level's Bin Capacity is
  0 (Level 1), or the category's slot in `CategoryCatalog` is empty (the bin is then only tinted). *The lid snaps shut
  on a full bin:* the hinge's rest angle was not read from the new model (look at `BinView`, where it sets `lidClosed`).

| Check | Status |
|---|---|
| Every bin has its clean, dirty and full models, each with a `_LidHinge` and a `_Logo` that has its picture | ✅ 10 Nov 2026 (`ContentTests.EveryBin_HasItsDirtyAndFullModels_AndALogo`) |
| The logo material's picture and the full bin's hinge at −20°, read back in Edit Mode; the four stills rendered again with the logos | ✅ 10 Nov 2026 (Edit Mode) |
| The version 2 logos as pictures (full size and at the bin's size) and on the 12 bins in Blender (contact sheet) | ✅ 10 Nov 2026 (pictures) |
| The four bin stills (`Art/Bins/`) rendered by the menu command with the version 2 logos; the whole bin inside each picture | ✅ 13 Nov 2026 (two pictures looked at; all four measured) |
| The How to Play cards showing the new stills | ⚠️ not seen |
| In Play: the logo above the name tag in the selected style, the lid opening, the dirty and full versions appearing as a bin fills, the menu's bin rigs | ⚠️ not seen (the developer tests Iteration 28) |

**Settings.** Since 30 Oct 2026 every number above (picture sizes, camera angles, padding, spin, resting angle, bin
size, turn, lid angle and timing, renderer index, layer, anti-aliasing, ambient light, outline width, dark edge, colour
stops and colours) is a field of `PlayFieldConfig`, shared by both scenes (section 4.1). Scene references: `ModelStage`
→ config (the asset), keyLight, fillLight; `BinView` → stage, model (`Body/Model`); `ItemLayerView` → stage;
`DraggableItemView` → model (`Body/Model`), icon, outlineMaterial = `M_ItemOutline`.

**Design decisions and limits**
- **Render textures, not a 3D scene,** so the whole UI (layout, drag and drop, the canvases, the animations) stays as
  it was. The cost is one camera per item and bin.
- **Performance:** up to 5 item cameras (Challenge) and 4 bin cameras, each drawing a small texture. In the Editor
  with Challenge running: about 5.3 ms CPU and 1.3 ms GPU per frame (29 Oct). **Not yet measured in the web build or
  on a phone** (step 7). If it is slow there: lower the texture sizes or the anti-aliasing in `PlayFieldConfig`, or draw the
  bins only while a lid moves.
- **Glass and clear plastic** are URP Lit materials set to Transparent with a lower alpha (water bottle, the glass
  items, the rinsed and dirty containers, the fruit tray, the vinegar), set by hand because Blender's see-through
  settings don't export. They may need tuning by eye.
- **Flat items look thin edge-on** while they spin (envelope, newspaper, egg tray): the turntable shows every side,
  as the developer asked.
- **The outline is drawn around the render texture's pixels**, so it can't go past the `Model` RawImage's edge; the
  framing leaves 15 % room (`itemPadding`).
- **Failure case:** if the bin's hinge isn't found (a renamed part in a new FBX), the lid simply doesn't move. If the
  `Models3D` layer is missing, the stage warns in the Console and uses layer 0, and the main camera would draw the
  models too.

**How to test**
1. Play a level: every item turns slowly (about one turn in 6 s) and has a white outline. Pause: the turning and the
   outline stop. Hold an item: it stops turning and its outline holds.
2. Leave an item: the outline empties clockwise from 12 o'clock and turns yellow, orange, red; at 0 the item flies
   into its bin with no outline.
3. Drag an item over a bin: the lid opens; drag it away: the lid closes; drop it in: the lid stays open a moment.
4. Settings → Kurangkan animasi on: items stand still at their resting angle, lids snap.
5. Challenge: a golden item has the glow behind it and its outline drains faster.

| Check | Status |
|---|---|
| The outline's colour at each stop and in between, white above half, red at the end, values clamped | 🧪 (`LifetimeColourTests`) |
| Every item has a model; every bin has a model and a picture | 🧪 (`ContentTests`) |
| A golden item lasts 60 % of a normal item; a normal item keeps its time | 🧪 (`ChallengeComboGoldenTests`) |
| Items render with their textures, facing front, the clear bottle see-through; bins face front with their label panel | ✅ 29 Oct 2026 (Level 1, screenshots) |
| The outline hugs the item, drains clockwise and changes colour (white, yellow, red arcs seen) | ✅ 29 Oct 2026 (Levels 1 and 3, Challenge; screenshots) |
| Spin: 60°/s running (125° → 155° in 0.5 s), still while paused, still while held (220° → 220°, outline held at 0.439), resumes on release | ✅ 29 Oct 2026 (values read in Challenge) |
| Lid: open on drag-over (1.00), closed when dragged away (0.00), open while an item goes in (1.00), closed after (0.00); opens backwards on its hinge | ✅ 29 Oct 2026 (Challenge, values read; Level 1 screenshot) |
| Reduce animations: items held at 200°, the lid jumps open and shut | ✅ 29 Oct 2026 (values read) |
| A missed item flies to its bin with no outline and the "Belongs in" bubble | ✅ 29 Oct 2026 (Challenge, screenshot) |
| The golden glow behind a 3D item | ✅ 29 Oct 2026 (Challenge, `SetGolden` called by the test) |
| Bins at 16:9 and 19.5:9 (2340 × 1080), name tags on the label panels, Malay and English | ✅ 29 Oct 2026 (screenshots) |
| Menu decorative bins and How to Play cards show the bin pictures | ✅ 29 Oct 2026 (screenshots) |
| The invisible bin body still catches a real pointer over the can; the empty space above it (where the lid opens) catches nothing | ✅ 29 Oct 2026 (EventSystem raycast at both points, Challenge) |
| The Editor shows the bin pictures (no white box) outside Play Mode | ✅ 29 Oct 2026 (Scene view screenshot, Challenge) |
| A real mouse drag over a bin (the tests sent pointer events from code) | ⚠️ |
| Frame time in the web build and on a phone | ⚠️ (step 7) |
| The look of every one of the 36 models while spinning, by eye | ⚠️ |

### 5.10 Real-life settings (M4)

- `LevelData` has `settingKey` (the place name) and `background` (a Sprite). `LevelFlowController.StartLevel`
  calls `hud.ShowSetting(...)` and `scenery.Show(background)`.
- **`SceneryView`** (`GameplayCanvas/Scenery`, with a `RectMask2D`): `Picture` has an `AspectRatioFitter` in
  **Envelope Parent** mode (fills the screen without stretching; the mask crops the overflow); `Tint` is a 45 %
  white layer so the bins and cards stay readable. With no sprite, both are hidden. Since 8 Nov 2026 (editor-first) the
  scene saves Level 1's picture (`BG_Campus`) on `Picture`, with `Picture` and `Tint` switched on, so Edit Mode shows a
  background; each level still sets its own in Play (Challenge has no scenery).
- The background photos are CC0 placeholders (sources in `DEVELOPMENT_LOG.md` §A8).

### 5.11 Item pictures

Since v1.5 (D46) each `WasteItemData.icon` is the developer's **Blender render** of the item, `Art/Items/Item_<id>.png`
(36 files, 512 × 512 with a transparent background), imported as Sprites (no mipmaps, max size 512, alpha is
transparency). In play the item is its live 3D model (section 5.9); the picture is used where a flat image fits: the
Recycling Guide grid and detail, and the How to Play example item (the newspaper). It is also the fallback if an item
has no model. To change one, import a new Sprite and drag it into the item's `icon` field.
`ContentTests.EveryItem_HasAPicture` fails if any item has none.

The 36 Wikimedia Commons placeholder photos (D33) were used from 17 to 29 Oct 2026; they are archived outside the
project (`Archive/2026-10-24_item_photos/`), so the game no longer needs their credits.

### 5.12 Results and the next level

`LevelResult.Create` collects: items score, time bonus, total, stars, all-first-try, guide shown, time left and
limit, **missed items**, and since D89 the contaminated bins and what they cost (the collection report, below). (The wrong and total drop counts went with the contamination rate in v1.5, D47.) `ResultsView.Show(ResultsDisplay)` fills the card, including
the line "Terlepas: 2" and, since v1.4, the level's best ("Terbaik: 166") with the "Rekod baharu!" and
"Naik pangkat!" badges (section 5.18). After Level 3, Next says "Selesai" (Finish) and the Menu button is hidden.
Since v1.4 the Level 3 result also marks Journey as finished on the device. (The nickname is asked only after a
Challenge run since D112.)

**The ending (D124, 23 Dec 2026).** After Level 3's results, Next hides them and opens `GameplayCanvas/JourneyEndPanel`
(`JourneyEndView`, saved switched off): "All levels complete!" and an invitation to Challenge. `LevelFlowController`
listens to its two events: **Challenge** calls `JourneyRoute.EnterChallenge` and loads Challenge; **Town** leaves as Next
did before. A level ended from the pause menu skips the card. Its texts are `ending.*` in both string tables. If it never
shows, `GameplayInstaller` → Journey End is empty. ✅ The card and both buttons, in Play.

**Card layout (top to bottom):** title; items score, time bonus, **total**, best, missed; the stars, with the
"Rekod baharu!" badge on their left and the "Naik pangkat!" badge on their right; the fact; the buttons **Menu, Ulang
Tahap, Tahap Seterusnya** (v1.4, the developer's request: the forward button sits on the right, where players expect
it; D43). The contamination line and its note were removed in v1.5 (D47) and the gap closed: the card is now
1100 × 940, with the stars and badges at −455, the fact panel at −645 (Challenge: the golden line at −425, the
leaderboard line at −475).

**The collection report (D89, 3 Dec 2026).** Since Iteration 67 a level's results (not Challenge's) have a column
beside the card, `Card/Report`, and the card moves left by **Card Shift** (−282) so the two stay centred together.
Top to bottom: a title plate, "Laporan Kutipan" / "Collection Report"; the **verdict** (Levels 2–3 only, where bin
contamination is on): "Semua tong bersih: kitar semula anda sampai ke pusat kitar semula." / "All bins clean: your
recycling reached the recycling centre.", or "1 tong tercemar. Barang ke tapak pelupusan: 2 (−20 mata)." / "1 bin
contaminated. Items sent to landfill: 2 (−20 points).", or (more bins) "{0} bins contaminated. …", or, when every
contaminated bin was empty, "Contaminated bins: 1. They were empty, so no points were lost."; then the **mistakes**
panel, "Kesilapan anda" / "Your mistakes": one row per item the player dropped in a wrong bin or let run out, each
once, in the order it happened. Since D128 a row has the item's picture and name, the right bin's name in its colour
(darkened 30 % so it reads on the paper), an arrow and the bin's picture, and the list scrolls; with no mistakes, "Tiada kesilapan. Syabas!" / "No
mistakes. Well done!". Level 1 shows the mistakes only (no verdict). Items that End Game counts as missed are not
listed. `LevelResult` now also carries `ContaminationOn`, `ContaminatedBins`, `ItemsLost` and `PointsLost`;
`LevelFlowController.AddReport` turns them and `LevelModel.Mistakes` into `ResultsDisplay` → `ShowReport`, `Verdict`,
`Mistakes` (`ResultsMistake`), `NoMistakes`; `ResultsView.ShowReport` copies `UI_MistakeRow` into `MistakesPanel/List` once
per mistake (made while playing, because their number differs; edit the prefab) and uses the copies again next time. How the bins get contaminated:
section 5.31.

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
**Sambung** (Resume), **Mula Semula** (Restart), **Tetapan** (Settings) and, since v1.6, **Tamatkan Permainan** (End
Game, D49), which replaced **Menu**. End Game is described in section 5.19.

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
 Because the items, the countdown, the timer outlines, the 3D spin, the bin lids and every tween use game time,
everything on the field freezes. The hover bubble and button hover use real time, so they still respond. Resume sets `timeScale` back to
1. End Game resumes first and then ends the level or run, so its results animate normally. `Dispose()` always
restores `timeScale = 1` when the scene closes.

### 5.14 Required GameObjects and Inspector references (Gameplay scene)

| GameObject | Component | Inspector references |
|---|---|---|
| `GameplayInstaller` | `GameplayInstaller` | levels = Level_1, 2, 3; scoring = `ScoringConfig`; categories = `CategoryCatalog`; ranks = `RankConfig`; playField = `PlayFieldConfig` (since 30 Oct); hud; scenery; itemLayer = `PlayArea/ItemLayer`; bins = 4 `BinView`s; hint = `GameplayCanvas/HintPanel` (D128); streak = `HUD/StreakLabel`; countdown = `GameplayCanvas/Countdown`; results; pause; pauseAudioSettings = `PausePanel/SettingsCard/AudioSettings`; nicknamePanel = `GameplayCanvas/NicknamePanel` (D41); since v1.6 skillToken = `PlayArea/ItemLayer/SkillToken`, skillPanel = `GameplayCanvas/SkillCheckPanel` (D56) |
| `GameplayCanvas/HUD` | `HudView` | scoreLabel, levelLabel, settingLabel, timerLabel, timeUpLabel, pauseButton; scoreCountSeconds 0.3, lifeLostColor red, lifeLostSeconds 0.35, timerPulseScale 1.18; since v1.6 freezeButton = `HUD/FreezeButton`, freezeIcon = `HUD/FreezeButton/Icon`, freezeLabel = `HUD/FreezeButton/Countdown`, freezeMeter = `HUD/FreezeButton/Meter` (D57; freezeChargingIcon, freezeReadyIcon, freezeReadyPulse 1.08), multiplierLabel = `HUD/MultiplierLabel` (D56) (sections 5.20, 5.22) |
| `GameplayCanvas/HUD/ScoreLabelChip`, `TimerLabelChip`, `LevelLabelChip` (D72, 23 Nov 2026; Challenge has no level chip) | `Image` (`Px_Card`, Tiled, raycast off) | Kraft chips just before (behind) their labels, sized for the longest text; made by Recreo → Tools → UI kit → *Add HUD chips* (§10.11). Not referenced by any script |
| `GameplayCanvas/HUD/MultiplierLabel` (off; shown by code) | `TextMeshProUGUI` | top-left anchored at (580, −80), 360 × 56, 40 pt bold orange, left-aligned, on the score row ("×1.6 · 5 lagi") |
| `GameplayCanvas/HUD/FreezeButton` (saved on since 8 Nov 2026 so it can be edited in the Scene view; `HudView.Awake` hides it in Play until the meter shows) | `Image`, `Button`, `UiClickSound`, `HoverFeedback` (a copy of `PauseButton`) | 110 × 110 at (−95, −205), under the pause button; ice blue (0.55, 0.85, 1); `MeterTrack` (150 × 150 `PH_Ring`, pale) and `Meter` (150 × 150 `PH_Ring`, blue, Filled, Radial 360, top, clockwise) behind the icon; `Icon` = `PH_Snowflake` in dark blue; `Countdown` = a TMP label filling the button, 60 pt bold, off until a Freeze runs |
| `GameplayCanvas/HUD/StreakLabel` | `StreakView` + `CanvasGroup` | label (orange, at 320, −150); showSeconds 1.1, fadeSeconds 0.3 |
| `GameplayCanvas/Scenery` | `SceneryView` (+ `RectMask2D`) | picture, fitter, tint |
| `PlayArea/Bins` | `HorizontalLayoutGroup` | anchored to the bottom edge at y = 68, 1500 × 320, so the bottom quarter of every can is off-screen (D26) |
| `PlayArea/Bins/Bin_Paper`, `_PlasticMetal`, `_Glass`, `_General` | `BinView` (from `UI_Bin.prefab`, 320 × 320) | category; body (300 × 300, the drop target); label; highlight; hoverScale 1.08; floatLabel = `Float` (at 0, 210); colours; since v1.5 stage = `ModelStage`, model = `Body/Model` (RawImage 400 × 500, bottom centre, off until `Setup`), the bin size and lid timing come from `PlayFieldConfig` through the stage (section 5.9); each bin's `Body` shows its still picture in the Editor. The v1.4 `Meter` was removed (D47) |
| `GameplayCanvas/HintPanel` | `HintView` + `PopupPanel` + `CanvasGroup` (`UI_HintPanel.prefab`) | itemPicture, itemLabel, binPicture, binLabel, reasonLabel, okButton; saved switched off, after `Countdown` (Gameplay only) |
| `PlayArea/ItemLayer` | `RectTransform` (stretched; left 60, right 60, bottom 240, top 210) + `ItemLayerView` | area = itself; itemPrefab = `UI_ItemCard`; keepClear = `HUD/FreezeButton`; stage = `ModelStage` (v1.5). The item size is no longer here: it is Item Size in `PlayFieldConfig`. Must be the **last** child of `PlayArea`, so cards are drawn above the bins |
| `GameplayCanvas/Countdown` | `CountdownView` + `CanvasGroup` | label (220 pt, teal); stepSeconds 0.7. Placed just before `ResultsPanel` |
| `GameplayCanvas/ResultsPanel` | `ResultsView`, `CanvasGroup`, `PopupPanel` card = `Card` (from `UI_ResultsPanel.prefab`, 1100 × 940) | title, itemsScore, timeBonus, total, bestLabel (`Card/BestLabel`), missedLabel, starsGroup, 3 stars, fact, next button and label, menu button, retryButton (`Card/Buttons/RetryButton`, label `LocalizedText` key `results.retry`); newBestBadge (`Card/NewBestBadge`, gold, label key `results.newBest`), rankUpBadge (`Card/RankUpBadge`, teal, 290 × 100) and rankUpLabel; buttonsGroup = `Card/Buttons` (`CanvasGroup`); startDelaySeconds 0.2, countSeconds 0.6, stepSeconds 0.15, popSeconds 0.3, buttonsFadeSeconds 0.2 |
| `GameplayCanvas/PausePanel` | `PauseView`, `CanvasGroup`, `PopupPanel` (from `UI_PausePanel.prefab`) | resume, restart, settings, endButton = `Card/EndButton` (label key `pause.end`; was `menuButton` / `MenuButton` until v1.6) (all on `Card`, 720 × 800); mainCard = `Card`; settingsCard = `SettingsCard` (1000 × 600, off by default); settingsBackButton = `SettingsCard/BackButton`; swapSeconds 0.2; PopupPanel card = `Card` |
| `PausePanel/SettingsCard/AudioSettings` | `AudioSettingsView` (from `UI_AudioSettings.prefab`) | musicSlider, musicValueLabel, sfxSlider, sfxValueLabel (section 9) |
| `ModelStage` (scene root, at 5000, 0, 0; layer `Models3D`) | `ModelStage`, children `KeyLight`, `FillLight`, `BackLight` (D58) (directional lights) | config = `PlayFieldConfig`, effects = `VisualEffectsConfig` (D58), keyLight, fillLight, backLight. The main camera's culling mask leaves out `Models3D` |
| `GameplayCanvas/NicknamePanel` (off by default) | `NicknamePanelView`, `CanvasGroup`, `PopupPanel` (from `UI_NicknamePanel.prefab`) | placed right after `ResultsPanel` so it draws above it; section 6.10 |
| `PlayArea/ItemLayer/SkillToken` (off) | `SkillTokenView`, `Button`, `UiClickSound` (from `UI_SkillToken.prefab`, 110 × 110, centre anchors like an item) | button = itself (target `Body/Coin`); timeRing = `TimeRing` (`PH_Ring`, gold, Filled, Radial 360, top, clockwise, 18 px outside); body = `Body` (`Coin` = `PH_Circle` gold, `Star` = `PH_Star` white) |
| `GameplayCanvas/SkillCheckPanel` (off; the last child, so it draws above everything) | `SkillCheckPanelView`, `CanvasGroup`, `PopupPanel` card = `Card` (from `UI_SkillCheckPanel.prefab`) | `Scrim` (black 55 %, catches the taps); `Card` 760 × 820: `Title` (`LocalizedText` `skill.title`), ring = `Card/Ring` (`SkillRingView`, 360 px: `Track` pale, `Zone` green Filled, `Needle` 12 × 168 navy, `Hub`), pips = `Card/Pips/Pip1..5` (`PH_Circle` 44 px), hint = `Card/Hint` (`skill.hint`), resultLabel = `Card/Result` (40 pt bold orange, off) |

`UI_ItemCard.prefab` (`DraggableItemView`): body, model = `Body/Model` (RawImage, material `M_ItemOutline`), icon =
`Body/Icon`, outlineMaterial = `M_ItemOutline`, bubble, nameLabel; dragScale 1.1, hoverScale 1.08, returnSeconds 0.2,
acceptSeconds 0.25, missedHoldSeconds 0.6, vanishSeconds 0.5, bubbleFadeSeconds 0.15, tapBubbleSeconds 1.5; glow =
`Glow` (the first child, 340 × 340, sprite `PH_Glow`, orange-gold, off by default), sparkles = `Sparkle/Star1..4`
(44 × 44 `PH_Star`, at ±92), sparkleSeconds 0.5. The v1.4 `Frame` and `Face` were removed in v1.5 (D48). The outline
material also paints the mystery silhouette (v1.6, section 5.21).

`UI_Bin.prefab` had a `SkillRing` over its lid for the first skill check (D51, 31 Oct); it was deleted when the check
became the pop-up (D56). Its ring was copied into `UI_SkillCheckPanel`.

The bins' `category` must match their name; `Bins.Setup` gives them their text, colour and 3D model at run time.

### 5.15 Design decisions, assumptions and limits

- **Items appear and disappear** (D27) so adults feel time pressure on every item, not only on the level clock.
  Harder levels raise it with more items at once and shorter lifetimes.
- **A missed item is gone for good** and counts like a mistake (no first-try credit). It flies into its right bin
  with a note, so even a miss teaches.
- **Retry the same item** (D1) still holds while the item lasts.
- **A held item never vanishes:** the countdown pauses while it is dragged.
- **Feedback at the bin instead of a popup** (D30): with several items on screen, a popup would block play.
- **The clock and bonus stay** (D28): the level ends when every item is done, so finishing faster still pays.
- **Assumption:** each level's items only use that level's bins (checked by `ContentTests`).
- **Limitation:** there is no level list; an open level is played again from its spot in the town (D76). The score is per level.
- **Limitation:** on a very crowded screen (Level 3, 4 cards) a new card may appear closer than 230 px to another;
  `SpawnPositions` then picks the emptiest spot it found.
- **Limitation:** the 3D items and bins cost one small camera each (section 5.9); not yet measured on a phone.
- **Failure case:** if `ItemLayer` is not the last child of `PlayArea`, cards are drawn under the bins or the
  banner. If its rectangle is too small for a card, `SpawnArea` becomes inverted and every card appears at its
  centre.
- **Failure case:** if a bin's `category` is wrong in the Inspector, items are judged against the wrong bin.
- **The bin's name** is printed on the 3D bin's label in English (D88, 2 Dec 2026); the UI name tag that showed it in
  the player's language (the developer's choice on 29 Oct) and the D67 sticker are gone. The 3D bins' old English
  title mesh (`_Title`) is still hidden.

### 5.16 How to test and debug

**Manual test (Play from `MainMenu`, Main → Kembara):**
1. "3, 2, 1, Mula!" with a beep each; the clock (0:45) starts only after "Mula!".
2. Items appear one by one, never under the Freeze button, up to 2 at once (3 in Level 2, 4 in Level 3).
3. Point at a card: it grows a little and its name fades in above it. On a phone: tap it.
4. Drop one in the right bin → "+10" rises over the bin, the bin bounces. Two in a row → "x2 berturut-turut!".
5. Drop one in the wrong bin → "Salah", the bin shakes, the card returns to its spot. Level 1: the hint card too, and everything waits for "Faham".
6. Leave an item alone: its outline empties clockwise and turns yellow from about 5 s (Level 1), then orange and
   red; at 10 s it shows "Sepatutnya: …", flies into its bin, and the bin shows "Terlepas!".
7. Pause while items are on screen: nothing moves or vanishes; Resume carries on.
8. When every item is done: results with bonus, "Terlepas: N", stars and a fact.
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
| An item shows as a flat picture, or a bin as a flat colour | the scene's `ModelStage` isn't assigned on `ItemLayerView` or the `BinView`s, or the item / category has no model (section 5.9) |

### 5.17 Verification

| Check | Status |
|---|---|
| Rules: spawning, gaps, lifetimes, held items, misses, points, retry, guide, accuracy, timer, bonus, results | 🧪 |
| Countdown, items at random spots, hover name bubble, correct drop (+10, bounce), wrong drop ("Salah", shake, guide, glow), red blink (replaced by the timer outline in v1.5), missed item note and flight, "Terlepas!", results with "Terlepas: 5", Level 2 with 3 items | ✅ 17 Oct 2026 |
| The 3D items, timer outline, spin and bin lids | see section 5.9 |
| The 36 Blender renders in the Recycling Guide grid | ✅ 29 Oct 2026 (screenshot) |
| The results card with no contamination line and no gap (Challenge end card) | ✅ 29 Oct 2026 (16:9 and 19.5:9) |
| Level 3 with the new items (four 3D bins, 4 items at once) | ✅ 29 Oct 2026 (screenshot); Level 2 ⚠️ not played since the item swap |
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

### 5.19 End Game from the pause menu (D49)

**Purpose.** v1.6 replaced the pause card's **Menu** with **Tamatkan Permainan / End Game** (the developer's request,
31 Oct). It used to leave for the main menu; the developer had seen the level results (or the Challenge end card)
appear after pressing it, which couldn't be reproduced from code (A10 defect 20). Now ending is deliberate and always
shows the normal end card, so the player still chooses Menu, Retry or Next there.

**Rules (the developer's choices).**
- **Journey: results, not a finish.** Every item not yet sorted (on screen or still to come) counts as missed, there
  is no time bonus, and the card's title says **"Tahap Ditamatkan" / "Level Ended"** with the usual Menu / Retry /
  Next. An ended level is **not a finish**: no personal best saved and no rank-up (the card shows the existing best),
  no finish achievements (perfect, speed, no hints, three stars, all done), no Journey mark, and after Level 3 Finish
  goes straight to the menu (no nickname pop-up).
- **Challenge: like time running out.** The run ends at once with the usual end card; the best score, the leaderboard
  and Challenge Champion count it.
- It works during the 3-2-1 too: the countdown stops and every item counts as missed.

**Flow.**
```
PauseView.EndClicked → PauseController.OnEndClicked: resume (timeScale 1) → EndRequested
  Journey:   GameplayInstaller wired EndRequested → LevelFlowController.EndLevel()
               countdown.Stop(); level = sorting.EndEarly()   (Abort + LevelModel.EndEarly)
               (no level yet, in the 3-2-1: a new LevelModel, EndEarly)
               timers.Stop(); OnLevelFinished(level) → LevelResult(EndedEarly) → results "Level Ended"
  Challenge: ChallengeInstaller wired EndRequested → ChallengeController.EndNow() → EndRun() → end card
```

**Scripts.** `LevelModel.EndEarly()` (MissedCount = items − sorted, `EndedEarly` = true; does nothing once complete);
`LevelResult.EndedEarly` (time bonus 0); `SortingController.EndEarly()`; `LevelFlowController.EndLevel()` (skips
`PersonalBests.Submit`, the rank-up and `MarkJourneyFinished` when ended; `OnNextClicked` sends an ended final level to
the menu); `AchievementTracker.OnLevelCompleted` returns early for an ended level; `ChallengeController.EndNow()`;
`PauseView` (`endButton`, event `EndClicked`; `[FormerlySerializedAs("menuButton")]` keeps the old reference);
`PauseController` no longer loads scenes (no `ISceneLoader`). Text keys `pause.end`, `results.levelEnded`.

**Inspector.** `UI_PausePanel/Card/EndButton` (renamed from `MenuButton`), label `LocalizedText` key `pause.end`
(one line; "Tamatkan Permainan" fits at 39 pt).

**Limits.** An ended level's missed items and score still appear on the card and in `LevelCompleted`, so an
achievement that counts sorts made *before* ending (Mata Helang, the streak) can still unlock: only the finish
achievements are skipped. There is no confirmation step: the player has already paused.

**How to test.** Level 1 → pause → End Game → "Level Ended", bonus 0, missed = items left, best unchanged. Level 3 in
the 3-2-1 → End Game → missed 18 → Finish → menu, no nickname pop-up. Challenge → End Game → the end card.

| Check | Status |
|---|---|
| Ending early misses the rest; an ended result has no bonus; an ended level unlocks no finish achievement | 🧪 |
| Level 1 ended: "Level Ended", total 10, bonus 0, missed 5, best 98 unchanged | ✅ 31 Oct 2026 |
| Level 3 ended in the countdown: missed 18; Finish → menu, no nickname pop-up, no Journey mark | ✅ 31 Oct 2026 |
| Challenge ended: the end card; the nickname prompt (section 6.10) | ✅ 31 Oct 2026 |
| "Tamatkan Permainan" on one line (Malay) | ✅ 31 Oct 2026 (39.2 pt) |
| The old Menu bug (results after Menu) reproduced | Not reproduced from code (defect 20) |

### 5.20 Skill check quick-time event (D56; replaced the Perfect drop, D51)

**Purpose.** A short, focused timing challenge after Dead by Daylight's skill checks (ARCS **Attention**: perceptual and
inquiry arousal; **Satisfaction**: extrinsic rewards). The first version (D51, the same morning) put a small ring on the
hovered bin's lid while an item was dragged; the developer found players had no time for it and the ring was hidden
by the dragged item, so it was replaced (31 Oct) by a quick-time event that pauses the game.

**What the player sees.**
1. A gold **token** (a coin with a star, pulsing, a ring around it draining) appears at a free spot on the field, with a
   sound. It stays 5 s (game time) unless tapped.
2. **Tap or click it:** the game pauses (everything freezes, the pause button is switched off) and an overlay pops in:
   "Ujian Kemahiran!" / "Skill check!", a big ring with a green zone, five round pips and the hint "Tekan Space atau
   ketik bila jarum dalam zon hijau" / "Press Space or tap when the needle is in the green".
3. **Five rounds.** In each, the needle makes one turn from 12 o'clock. **Space, a click or a tap anywhere on the
   overlay** while the needle is in the green is a **hit** (green pip, a "ding"); pressing outside the green, or not
   pressing before the needle has passed it, is a **miss** (red pip, a buzz). All five rounds are always played; each is
   faster with a smaller zone (2.0 s / 70° easing to 1.1 s / 30° since D94; 1.6 → 0.8 s before), with 0.2 s between
   rounds (0.4 s before D94). **Since D94 each round starts with a heads-up:** a short warning sound, the green zone
   blinks once, and the needle waits 0.3 s at 12 o'clock before it turns (see *The heads-up before each round* below).
4. **Result** for 1.4 s, e.g. "3/5 · ×1.6 untuk 5 isihan seterusnya" (Challenge adds ", +3 s"), with a jingle (a
   bigger one for 5/5). Then the overlay closes and the game carries on.
5. **The reward:** a points multiplier for the **next 5 sorts that earn points**: 1 hit ×1.2, 2 ×1.4, 3 ×1.6, 4 ×1.8,
   5 ×2 (0 hits: nothing). It multiplies a sort's final points (mystery, combo and golden bonuses included), rounded.
   In Challenge each hit also adds **+1 s** to the clock. The HUD shows "×1.6 · 5 lagi" beside the score, counting
   down; a multiplied sort reads "+16 ×1.6" over the bin. A new reward replaces the old one.

**The overlay since v1.8 (D68, 14 Nov 2026).** The developer: "Skill check also need redesign UI, remove "Skill
Check!" and make the UI cleaner and compact", in the chalkboard style with a pixel frame and the pixel fonts. So the card
is a 520 × 640 chalkboard (`Px_Chalkboard`); there is no title, except for a check that passes one (D64's bin check);
the ring is a pixel ring (`Px_Ring`: a dark track, the green zone) and a short chalk-yellow **marker** rides it (the
`Needle` still turns, but only its `Marker` child shows); the middle of the ring shows the **multiplier earned so far**
(`Value`, "×1" then "×1.2", "×1.4"... after each hit: `SkillCheckController.Multipliers` is the mode's table, given by
`GameplayInstaller` and `ChallengeInstaller`); the pips are small pixel squares (chalk green hit, chalk pink miss); the
hint is a "Space" keycap and "atau ketik" (`skill.key`, `skill.orTap`); the result line only says how long the bonus
lasts ("untuk 5 isihan seterusnya", in Challenge "· +3 s"), since the multiplier is already in the ring. The look is
made by Recreo → Tools → UI kit → *Restyle the skill check overlay (chalkboard)* (§10.11). ⚠️ Not seen in Play yet.

**When tokens appear (all in the Configuration window).**
- **Journey:** each level's **Skill Tokens** (default 1, 0–5) are spread over the part of the level set by **Skill Token
  From / To** (default 30 %–70 % of its items sorted or missed): the window is cut into equal parts and each token gets
  a random moment in its part. One token on screen at a time; a level can't have more than its items minus one.
- **Challenge:** after **8** sorts, each correct sort has a **1-in-4** chance, at least **20 s** (game time) apart, at
  most **Skill Max Per Run** per run (0 = no limit).

**Flow.**
```
SortingController (after a sort or a miss) / ChallengeController (after a correct sort)
    → SkillTokenSchedule.IsDue(...) && SkillCheckController.Offer(seconds) → MarkOffered
SkillCheckController.Offer → token.Show(presenter.FreeSpot()) → SkillTokenAppeared
    Tick(game dt): the token's life; at 0 it hides
SkillTokenView clicked → SkillCheckController: Time.timeScale = 0, hud.SetPauseEnabled(false), panel.Open,
    new SkillCheckSeries(settings from PlayFieldConfig).Begin()
series.RoundStarted → RoundWarned (D94) → panel.FlashRing(0.3 s) + EventBus: SkillCheckRoundWarned → GameAudio: skillWarning
Installer Update → SkillCheckController.TickUnscaled(real dt, at most 0.05 s a frame) → series.Tick
    → panel.SetNeedle (only outside the gap and the heads-up, so the needle rests at 12 o'clock while the zone blinks)
SkillCheckPanelView.Pressed (Space, pointer down) → series.Press → RoundEnded → pip + SkillCheckRoundEnded
series.Completed(hits) → SkillCheckFinished → Completed(hits, rounds)
    → the mode: level.ApplySkillReward(hits) / model.ApplySkillReward(hits) + timer.AddSeconds → ShowResult, HUD
after 1.4 s (real time) → panel.Close, Time.timeScale = 1, pause button on
```

**Scripts.**
- `SkillCheckSeries` (Model; `SkillCheckSettings` holds the numbers): `Begin`, `Tick(real seconds)`, `Press` (ignored
  between rounds and, since D94, during the heads-up), `Difficulty(round)`, `InGap`, `InWarning` (D94), events
  `RoundStarted`, `RoundWarned(round)` (D94), `RoundEnded(round, hit)`, `Completed(hits)`. Each round
  uses `SkillCheck` (the needle and zone; `IsInZone`). The zone always ends before 12 o'clock, so a needle that has
  passed it is a miss.
- `SkillTokenSchedule` (Model): `ForLevel(items, count, from, to, roll)`, `ForChallenge(afterSorts, oneIn, cooldown,
  maxPerRun)`, `IsDue`, `Tick`, `MarkOffered`.
- `SkillMultiplier` (Model): `For(table, hits)`, `Set`, `Apply(points, out used)`; `LevelModel.ApplySkillReward`,
  `ChallengeModel.ApplySkillReward` (returns the seconds); `SortResult.Multiplier`.
- `SkillCheckController` (Controller, made by both installers): `Offer`, `Tick`, `TickUnscaled`, `ShowResult`,
  `ShowMultiplier`, `Reset` (end of a level or run: hides the token, closes the overlay and restores time), event
  `Completed`.
- Views: `SkillTokenView`, `SkillCheckPanelView` (since D94 `FlashRing(seconds)`), `SkillRingView` (since D94
  `Flash(seconds)`); `HudView.ShowMultiplier`, `SetPauseEnabled`.
- Settings: each `LevelData` (skillTokens 1, skillTokenFrom 0.3, skillTokenTo 0.7, skillTokenSeconds 5);
  `ScoringConfig` (skillMultipliers 1, 1.2, 1.4, 1.6, 1.8, 2; skillMultiplierSorts 5); `ChallengeConfig` (skillAfterSorts
  8, skillOneIn 4, skillCooldownSeconds 20, skillMaxPerRun 0, skillTokenSeconds 5, the same table and sorts,
  skillSecondsPerHit 1); `PlayFieldConfig` (skillRounds 5, first/last sweep 2.0 / 1.1 s, first/last zone 70 / 30°,
  zone between 90° and 270°, gap 0.2 s, heads-up 0.3 s (`skillWarnSeconds`, D94), result 1.4 s, token size 110, pulse
  1.12 every 0.8 s; the sweeps were 1.6 / 0.8 s and the gap 0.4 s before D94).
- Text keys `skill.title`, `skill.hint`, `skill.result`, `skill.resultTime`, `skill.none`, `hud.multiplier`,
  `feedback.multiplied`. Sounds: section 3.5.

**Design decisions and limits.**
- The game is really paused (like the pause menu), so the check costs no time: the clock, the items, Freeze and a
  rescue in flight all wait.
- A slow frame moves the needle at most 0.05 s, so a hitch can't skip a whole zone (found in testing: the first frame
  after the tap could make round 1 an unfair miss). Below 20 frames a second the needle simply slows down.
- Reduce animations doesn't stop the needle (it is the mechanic); the token's pulse stops.
- Space needs a keyboard; on a phone the tap is the way. In the Editor, Space only reaches the game while the Game view
  has focus.
- The token can be ignored; nothing is lost.

**How to test.** Play Level 1: a token appears after 2 to 4 of its 6 items have been sorted or missed (30 %–70 %). Tap it; the clock stops;
press in and out of the green; the result shows the multiplier; the next sorts read "+14 ×1.4". To see more tokens,
set Level 1's Skill Tokens to 3 in the Configuration window (then back to 1).

| Check | Status |
|---|---|
| The rounds (harder each round, hits and misses, no press = miss, presses ignored between rounds, all rounds played, the zone before 12 o'clock); the schedule (0, 1, 3 tokens; the window; items − 1; Challenge sorts, chance, cooldown, limit); the multiplier (table, 5 sorts, rounding, 0-point sorts, replaced); Challenge seconds | 🧪 (`SkillCheckSeriesTests`, `SkillTokenScheduleTests`, `SkillMultiplierTests`, `SkillCheckTests`, `LevelModelTests`, `ChallengeModelTests`, `ContentTests`) |
| Level 1: the token on the field (screenshot); tapped → timeScale 0, overlay open, pause button off, clock frozen at 0:44; rounds 1.6 s / 70° → 0.8 s / 30° read back; result "3/5" (hit, miss, hit, miss, hit) → ×1.6 for 5; another run "2/5 · ×1.4 for the next 5 sorts" on screen; closed → time back to 1, pause on; the next sort "+14 ×1.4", score 0 → 14, HUD "×1.4 · 4 left" | ✅ 31 Oct 2026 (presses sent from code, screenshots) |
| Challenge (Malay): 5/5 → "5/5 · ×2 untuk 5 isihan seterusnya, +5 s", clock 59.69 → 64.69 s, HUD "×2 · 5 lagi" | ✅ 31 Oct 2026 |
| The Configuration window: Level 1 Skill Tokens set to 3 → tokens after 2, 3 and 4 of its 6 items; set back to 1 (read back) | ✅ 31 Oct 2026 |
| Space and a real tap; the sounds by ear | ⚠️ |

#### The heads-up before each round (D94, 12 Dec 2026, Iteration 78)

**Purpose.** At the beta (4 Dec) testers found the game too fast, and the skill check's needle started the moment a
round began, with no warning (F2). Now every round, and the full bin's one round (section 5.28), starts with a
heads-up: a short warning sound, the green zone blinks once to a pale yellow and back, and the needle waits 0.3 s at
12 o'clock before it turns. ARCS: **Attention** (A1, perceptual arousal) and **Confidence** (C2, success
opportunities). The same item made the needle a little slower and the levels gentler (section 4, Current levels;
section 6.2 for Challenge's start).

**How it works, step by step.**
1. `SkillCheckSeries.StartRound` sets up the round's `SkillCheck`, raises `RoundStarted`, then, if
   `SkillCheckSettings.WarnSeconds` is above 0, sets `InWarning = true`, `warnLeft = WarnSeconds` and raises
   `RoundWarned(round)`.
2. `SkillCheckController.OnRoundWarned` (the token's check) and `BinFillController.OnRoundWarned` (the full bin's
   round) call `panel.FlashRing(look.SkillWarnSeconds)` and publish `SkillCheckRoundWarned` on the `EventBus`.
3. `GameAudio` hears `SkillCheckRoundWarned` and plays `AudioConfig.SkillWarning` (`SFX_SkillWarning`).
4. `SkillRingView.Flash(seconds)` reads the zone's colour, then in its `Update` (on `Time.unscaledDeltaTime`, because the
   game is paused at `Time.timeScale` 0) lerps the zone towards **Flash Color** and back in a sine hump, **Flash Blinks**
   times (1) over the heads-up, and puts the colour back at the end. `Show()` and `OnDisable` stop a blink in progress.
5. While `InWarning`, `SkillCheckSeries.Tick` only counts `warnLeft` down; when it reaches 0, `InWarning` turns off and
   the **next** tick starts the sweep (time left over from the heads-up is dropped, so the needle always starts at
   12 o'clock). `Press` returns false during it, so an early press is neither a hit nor a miss.
6. The controllers draw the needle only when `!series.InGap && !series.InWarning`.

**Settings (Configuration window → `PlayFieldConfig`, under *Skill check: the rounds*).** Skill Warn Seconds **0.3** (0 to 2; 0 turns the
heads-up off: no sound, no blink, no wait). On the ring (`UI_SkillCheckPanel` → Ring → `SkillRingView`): Flash Color
(pale yellow, #FFED8C) and Flash Blinks (1, 1 to 4). Sound: `AudioConfig` → Skill Warning.

**Tuned with the developer.** The first build waited 0.6 s with two blinks and kept the 0.4 s gap, so a round came
1.0 s after the last; the developer: "Shorten the heads-up between round, it took too long". Now 0.3 s with one blink
and a 0.2 s gap, 0.5 s in all; the developer: "Feels right".

**Limits.** The heads-up is added to every round while the game is paused, so it costs no play time; a five-round
check is about 1.5 s longer. The blink is a colour change only, so it stays with Reduce animations on. The sound was
made with ElevenLabs on its free plan (non-commercial use, credited in the game's credits).

**How to test.** Play Level 1 and tap the token: each round the sound plays and the zone blinks while the needle waits
at 12 o'clock, then it turns; press Space during the blink: nothing happens. Hold a full bin in Level 2: its one round
starts the same way. Set Skill Warn Seconds to 0 in the Configuration window: the rounds start at once, as before D94
(then set it back to 0.3).

**Debugging.** No sound: check `AudioConfig` → Skill Warning and the sound volume. No blink: check the ring's Flash
Blinks (1 or more) and that Flash Color differs from the zone's colour. The needle moves during the blink: a
controller is setting it without the `InWarning` check.

| Check | Status |
|---|---|
| With a heads-up every round is warned and the needle waits; every round is still played; without one no round is warned; the saved values (0.3 s, 0.2 s gap, 2.0 / 1.1 s, the sound set, Challenge 11 s and 1.2 s) | 🧪 (`SkillCheckSeriesTests`, `ContentTests.SkillCheck_HasAHeadsUp_ASlowerNeedle_AndChallengeStartsSlower`) |
| Level 1: the token's overlay opened in its heads-up, the needle at 12 o'clock, the zone mid-blink, the clock at 0:44 of 60 s; sweep 2.0 s and zone 70° read back (`Screenshot/D94_SkillCheck_HeadsUp_Play.png`, at the first 0.6 s setting) | ✅ 12 Dec 2026 (Play, English) |
| The sound by ear; the 0.3 s setting in Play; a full bin's heads-up; Challenge; a phone; Malay | ⚠️ (the developer tried the 0.3 s heads-up and accepted it, 12 Dec 2026) |

### 5.21 Mystery item (D52)

**Purpose.** Now and then a new item appears as a **dark silhouette** (ARCS **Attention**: curiosity). Point at it,
tap it or pick it up and its colours fade in (0.25 s) with its name. Sorted right **on the first try**: +5 points in a
level ("+15 Misteri!"), +1 second in Challenge. After a mistake it scores as usual.

**When.** In Journey from Level 2 (Level 1 is the warm-up); in Challenge after 5 sorts. Each new item has a 1-in-8
chance, never two mystery items at once, and never a golden item.

**Flow.** `ItemField.Spawned` → `SortingController.OnItemSpawned` (Challenge: after the golden roll) →
`level.TryMakeMystery(item, random.NextDouble())` → `presenter.MarkMystery(item)` → `DraggableItemView.SetMystery`
(silhouette 1, name "???") and `MysteryItemAppeared`. `OnPointerEnter`, `OnPointerClick`, `OnBeginDrag` → `Reveal()`;
a miss or an accept reveals it at once.

**How the silhouette is drawn.** `ItemOutline.shader` has `_Silhouette` (0–1) and `_SilhouetteColor`: the item's own
pixels are blended towards the colour, `tex.rgb = lerp(tex.rgb, _SilhouetteColor.rgb * tex.a, _Silhouette)`; the
outline isn't touched, so the timer still shows. Without a 3D model (How to Play) the picture is tinted instead.

**Scripts and settings.** `FieldItem.IsMystery`; `LevelModel.TryMakeMystery` / `ChallengeModel.TryMakeMystery`
(remember the one on screen, cleared when it is sorted or missed); `SortResult.MysteryBonus`; `ScoringConfig`
mysteryFromLevel 2, mysteryOneIn 8, mysteryBonusPoints 5; `ChallengeConfig` mysteryAfterSorts 5, mysteryOneIn 8,
mysteryBonusSeconds 1; `PlayFieldConfig` silhouetteColor, mysteryRevealSeconds. Key `feedback.mystery`. Sound
`mysteryAppear`.

**Limits.** The name bubble only shows on hover, which also reveals the item, so "???" is rarely seen. A mystery item
dropped without a hover (a very fast drag) shows its colours as it goes in.

| Check | Status |
|---|---|
| Not in Level 1; the chance; one at a time; +5 first try, nothing after a mistake; Challenge after 5 sorts, +1 s; never golden; a rescued mystery item gets no bonus | 🧪 |
| Level 2: the detergent bottle drawn as a dark silhouette with its white outline; pointed at → colours back, name shown; dropped in Plastic & Metal → "+15 Mystery!", score 0 → 15 | ✅ 31 Oct 2026 (the mystery forced from code) |
| Malay "+15 Misteri!" | ✅ 31 Oct 2026 |
| At its natural 1-in-8 chance; in Challenge in Play Mode | ⚠️ |

### 5.22 Freeze power-up (D53)

**Purpose.** A reward for a good run that the player decides when to use (ARCS **Confidence**: personal control;
**Satisfaction**). **5 first-try sorts in a row** earn a **Freeze** (at most 1 saved). Press the snowflake button under the pause button
(or **F**) and every item's countdown stops for **3 seconds**: their outlines turn icy blue and the button counts down
3, 2, 1. The level clock keeps running and new items still appear.

**The meter (D57, the developer's request after playing v1.6; since 4 Nov a liquid fill instead of the ring, D62,
section 5.26).** The button is visible all the time a level or run is
played. A blue ring around it filled one fifth per first-try sort, over a pale track (now the liquid rises a fifth); until it is full the button is
greyed and can't be pressed. Full: the button is bright, its ring pulses gently, and it can be used. While a Freeze runs
the ring drains over its 3 s. Between levels (and on the results card) the button is hidden.

**What counts.** A first-try correct sort adds one; a wrong drop, a sort after a mistake or a miss starts again from
0. A sort that earns a Freeze while one is saved does nothing extra.

**Flow.**
```
SortingController / ChallengeController: freeze.Record(firstTry) on every judged sort and miss
FreezeController.Record → FreezeCharge.Record → (charged) FreezeCharged → Apply
    → hud.ShowFreeze(FreezeMeter: charging with Progress, or ready)
HudView: FreezeButton clicked, or F (Update, only while the game isn't paused) → FreezeClicked
FreezeController.OnFreezeClicked → FreezeCharge.Use → FreezeUsed → Apply:
    field.Frozen = true (ItemField.Tick skips every countdown), presenter.SetFrozen(true) (icy outlines),
    hud.ShowFreeze(FreezeMeter: running, the ring = seconds left / 3, "3")   ... FreezeController.Tick (game time)
    counts down ... → all back
```
Each level or run starts with no Freeze (`FreezeController.Reset`).

**Scripts and settings.** `FreezeCharge` (Model, tested); `FreezeController` (Controller, made by both installers);
`ItemField.Frozen`; `ItemFieldPresenter.SetFrozen`; `HudView` (freezeButton, freezeIcon, freezeLabel, freezeMeter,
`FreezeClicked`, `ShowFreeze(FreezeMeter)`); `FreezeCharge.Progress`, `Off`, `Seconds`. The level's end and a Challenge
run's end reset it (`FreezeController.Reset(null)`), which hides the button. `PlayFieldConfig` freezeStreak 5, freezeMaxCharges 1 (0 turns Freeze off), freezeSeconds 3,
freezeColor (0.55, 0.85, 1). Icon `Art/Placeholder/PH_Snowflake.png` (generated with Python). Sounds `freezeCharged`,
`freezeUsed`.

**Limits.** The F key needs a keyboard; on a phone the button is the only way. In the Editor the key only works while
the Game view has focus. The button doesn't explain itself: a first-time player may not know what the snowflake does
(How to Play doesn't mention it yet).

| Check | Status |
|---|---|
| Earning (5 in a row), a mistake restarts, the maximum, using it, game-time countdown; a frozen field holds every countdown but still spawns | 🧪 (`FreezeChargeTests`, `ItemFieldTests`) |
| Level 2: the button appeared on the 5th first-try sort; pressed → items' time held (7.29 s and 7.99 s unchanged after 1.2 s), a new item appeared, the clock went 0:58 → 0:57, outlines icy blue, the button showed 3 then 2 (greyed while running); after 3 s the button hid and the field ran again | ✅ 31 Oct 2026 (screenshots) |
| Challenge: the button under the pause button, clear of the Lives label | ✅ 31 Oct 2026 (screenshot) |
| The F key | ⚠️ (the simulated key didn't reach the unfocused Game view) |
| The meter's progress (a fifth per sort, emptied by a miss, full when ready, empty after use) | 🧪 (`FreezeChargeTests`) |
| The meter in Level 1: 3/5 → ring 0.60, greyed, can't be pressed; 5/5 → full, bright, can be pressed; pressed → ring 0.67 after 1 s, "2" | ✅ 31 Oct 2026 (screenshots) |

### 5.23 Rescue a missed item (D54)

**Purpose.** A second chance (ARCS **Confidence**: personal control). When an item runs out, it still shows "Sepatutnya:
Kaca / Ketik untuk selamatkan!" ("Belongs in: Glass / Tap to rescue!") and flies to its bin. **Tap or click it during
those 1.1 seconds** and it glides back to its spot with 3 seconds to live. The miss (and in Challenge the life) only
counts when it **lands**.

**The catch.** A rescued item earns **half** its points (5 instead of 10 on a first try; no time in Challenge), never
counts as a first try (no star credit, no streak, no combo, no Guide card, no Freeze progress; it is reported as
attempt 2) and can't be rescued twice: if it runs out again, it is missed at once with the plain note.

**Flow.**
```
ItemField.Tick → Expired(item) → presenter.Missed → SortingController / ChallengeController.OnMissed
  first time:  presenter.ShowMissed(item, rescue note, "Terlepas!", rescued: OnRescued, landed: CountMiss)
               the card stays mapped and tappable while it holds and flies (DraggableItemView.VanishInto)
    tap  → OnRescued → field.Return(item, 3 s) (Rescued = true) → presenter.Rescue → ItemRescued
    land → CountMiss → level.Miss / model.Miss (a life), ItemMissed, streak and Freeze reset, CheckDone
  already rescued: plain note, CountMiss at once
```
The level can't finish while an item is in the air: it isn't counted yet, so `IsComplete` stays false until it
lands.

**Reduce animations.** The window is game time and doesn't shorten: the item holds still long enough for the whole
1.1 s (`hold = max(missedHold, window − flight)`, or the whole window without the flight).

**Scripts and settings.** `FieldItem.Rescued`; `ItemField.Return(item, lifetime)` (no `Spawned`, so it isn't a new
item); `LevelModel.Sort` / `ChallengeModel.Sort` (half points, attempt 2); `ItemFieldPresenter.ShowMissed(…, rescued,
landed)`, `Rescue`, `RescueLifetimeSeconds` (and a `rescuable` set so its outline isn't repainted while it flies);
`DraggableItemView.VanishInto(…, rescued, window)`, `Rescue()`. `PlayFieldConfig` rescueWindowSeconds 1.1,
rescueLifetimeSeconds 3; `ScoringConfig` and `ChallengeConfig` rescuePointsFactor 0.5. Key `guide.missedNoteRescue`.
Sound `itemRescued`.

| Check | Status |
|---|---|
| Return brings it back with a new life and no new-item event, not after the field stops; half points, attempt 2, no first-try credit (both modes); no life lost for a rescued sort | 🧪 |
| Level 2: the note on two lines; miss not counted during the window; tapped → back with 3 s; sorted → "+5" (score 15 → 20), first tries unchanged | ✅ 31 Oct 2026 (pointer events from code, screenshots) |
| Untapped: the miss counts when it lands; a rescued item running out again: missed at once, plain note, a tap does nothing | ✅ 31 Oct 2026 |
| Challenge: lives 3 while it flies and after the tap; 3 → 2 when an untapped item lands | ✅ 31 Oct 2026 |
| Malay note "Sepatutnya: Kaca / Ketik untuk selamatkan!" on two lines | ✅ 31 Oct 2026 |
| A real tap on a phone; with Reduce animations on | ⚠️ |

### 5.24 Visual effects for the 3D items and bins (D58)

**Purpose.** The developer asked (3 Nov 2026) for effects that hide how low-poly the 3D items and bins are and make
them look finished, each one switchable in the Configuration window so they can be compared. Ordinary full-screen post-processing
(a URP *Volume* with bloom or colour grading on the main camera) can't do this in Recreo: the models are drawn by the
stage's small cameras into render textures (section 5.9), and the UI canvases are *Screen Space – Overlay*, which
Unity draws after any post-processing. So the four effects work where the models are drawn:

| Effect | What you see | How it works | Where |
|---|---|---|---|
| **Toon shading** | Each model is lit in a few flat bands (light, mid, dark) with a soft step between them, a thin rim of light along its edges and a crisp highlight on shiny materials, instead of URP Lit's smooth gradient. Low-poly faces then look like a drawing style, not like cheap 3D | `ModelStage` swaps every model's URP Lit materials for copies that use the `Recreo/3D/Toon` shader | `Art/Shaders/Toon.shader`, `ModelStage` |
| **Studio lighting** | A third light from behind (upper right, opposite the key light) catches the models' edges; cans, tins, glass and glossy paper reflect a soft "photo studio" (a light ceiling with a soft box, grey walls, a dark floor) | A `BackLight` (directional) under `ModelStage`; a cubemap made in code (`StudioReflection`) set as the scene's reflection | `ModelStage`, `StudioReflection.cs`, `BackLight` in both scenes |
| **Sharper pictures** | Cleaner edges and sharper labels, most on screens bigger than 1080p | Each render texture is made Picture Scale (2) times wider and taller, with mipmaps, and the UI scales it down | `ModelStage` (`CreateSlot`) |
| **Soft shadows** | A soft dark copy of each item's and bin's shape behind it, down and to the right (away from the key light), so they stand off the background photo | A second `RawImage` (`Body/Shadow`) shows the same render texture through the `Recreo/UI/SoftShadow` shader | `ModelShadowView.cs`, `SoftShadow.shader`, `M_SoftShadow.mat`, `UI_ItemCard`, `UI_Bin` |

All four are **on** by default. Every switch and value is in `Data/Config/VisualEffectsConfig.asset`, shown in the
Configuration's **Visual Effects** tab (section 4.1). Only the play field (Gameplay, Challenge) has 3D, so the menus, How to
Play and the Recycling Guide (which show the Blender renders and bin stills, section 5.11) don't change.

**Scripts and assets**

| File | Layer | Responsibility |
|---|---|---|
| `Data/VisualEffectsConfig.cs` (+ `Data/Config/VisualEffectsConfig.asset`) | Data | The four switches and their values, with tooltips and ranges; `PictureScale` (Picture Scale with Sharper pictures on, else 1); `ToonShading` is false if the toon shader slot is empty, so the models keep their own materials instead of breaking. Holds the toon shader so builds include it |
| `Gameplay/View/ModelStage.cs` | View helper | Since D58 also: holds `effects` and `backLight` (Inspector slots); `ApplyLook()` in `Awake` and every `Update`; `ToonCopy()` makes one toon copy per material and keeps it; `ApplyMaterials(slot)` puts the toon copies or the model's own materials on a slot; `Scaled(size)` multiplies texture sizes; `Effects` for the shadows |
| `ModelSlot` (in `ModelStage.cs`) | — | New: `PixelScale` (how much bigger the picture is drawn), and the model's renderers and their own materials (to switch back) |
| `Gameplay/View/StudioReflection.cs` | View helper (static) | `ColourFor(direction, config)`: the studio's colour in one direction (pure maths, tested); `Create(config)`: a 64 × 64-per-face cubemap with mipmaps |
| `Gameplay/View/ModelShadowView.cs` | View | On `Body/Shadow`: every `LateUpdate` shows or hides itself, copies the model `RawImage`'s texture, size and place, adds the offset, and sets the blur, strength and colour on its own material copy |
| `Art/Shaders/Toon.shader` (`Recreo/3D/Toon`) | Shader | The banded lighting, highlight, rim and reflection (below) |
| `Art/Shaders/SoftShadow.shader` (`Recreo/UI/SoftShadow`) + `M_SoftShadow.mat` | UI shader | Averages the picture's alpha over a disc (21 samples) and paints it in the shadow colour |
| `DraggableItemView`, `BinView` | View | New optional `shadow` slot; they hand it the stage (`UseStage`). `DraggableItemView` keeps its outline widths and multiplies them by the slot's `PixelScale` (`ApplyOutlineStyle`) |

**Execution flow**

```
Scene starts → ModelStage.Awake
  remember the scene's reflection settings; ApplyLook(force)
Every frame → ModelStage.Update → ApplyLook
  Shader.SetGlobalFloat/Color: _RecreoToonBands, _RecreoBandSoftness, _RecreoHighlight, _RecreoRim, _RecreoRimWidth,
                               _RecreoRimColor, _RecreoReflection (0 with Studio lighting off)
  Toon shading switched?  → ApplyMaterials on every live slot (toon copies, or the models' own materials)
  BackLight: on/off with Studio lighting; intensity, colour and angle from the config
  Studio lighting on: (re)make the cubemap if its colours changed; RenderSettings.defaultReflectionMode = Custom,
                      customReflectionTexture = the cubemap, reflectionIntensity = Reflection Strength
  Studio lighting off: the scene's own reflection settings put back
RentItem / RentBin
  texture size × PictureScale (at most 2048); mipmaps + trilinear filtering when > 1
  Place: remember each renderer's materials, ApplyMaterials (toon if on)
DraggableItemView.Show → ApplyOutlineStyle: outline width × slot.PixelScale (same thickness on screen)
ModelShadowView.LateUpdate (each item and bin)
  show only if Soft shadows is on and the model RawImage is showing a texture
  copy the model's anchors, size and position + Item / Bin Shadow Offset
  _Radius = Shadow Softness ÷ the model's width (so the blur is the same on screen at any texture size)
ModelStage.OnDestroy → the scene's reflection put back; the cubemap and the toon copies destroyed
```

**The toon shader, step by step** (`Recreo/3D/Toon`, one pass, `UniversalForward`)
1. Colour = the material's texture × colour (same names as URP Lit: `_BaseMap`, `_BaseColor`), so the copy looks like
   the original before lighting.
2. Light = the ambient light (`SampleSH`, the flat ambient `ModelStage` sets) + for each directional light (key,
   fill, back) its colour × `Band(N·L)`. `Band` cuts the 0–1 brightness into `_RecreoToonBands` steps; each step's edge
   is softened by `_RecreoBandSoftness`.
3. See-through materials keep their own blend settings (`_SrcBlend`, `_DstBlend`, `_ZWrite`, copied from URP Lit).
   URP's "preserve specular" blend multiplies only the colour by alpha, and the shader does the same.
4. Highlight: a crisp spot where the surface faces halfway between the key light and the camera, sized by the
   material's smoothness, `_RecreoHighlight` strong.
5. Rim: where the surface turns away from the camera (`1 − N·V` above `1 − _RecreoRimWidth`), `_RecreoRim` strong.
6. Reflection: the studio cubemap (`GlossyEnvironmentReflection`), stronger on smoother materials and at grazing
   angles, `_RecreoReflection` strong (0 with Studio lighting off).
7. Opaque models write alpha 1, so the render texture stays transparent around them (the timer outline needs that).

**Required objects and Inspector references**
- `ModelStage` (Gameplay and Challenge): **Effects** = `VisualEffectsConfig.asset`, **Back Light** = its child
  `BackLight` (directional light, layer `Models3D`, culling mask `Models3D`, no shadows; its angle in the scene is only
  a starting value, the stage sets it from the config).
- `UI_ItemCard` → `Body/Shadow` (RawImage, raycast off, before `Body/Model`) with `ModelShadowView`: source =
  `Body/Model`, Shadow Material = `M_SoftShadow`, Is Bin off; `DraggableItemView` → Shadow = it.
- `UI_Bin` → `Body/Shadow` the same, Is Bin **on**; `BinView` → Shadow = it.
- `VisualEffectsConfig` → Toon Shader = `Recreo/3D/Toon`.

**Design decisions and limits**
- **Effects on the models, not on the screen.** Full-screen post-processing would need the canvases moved to *Screen
  Space – Camera* (a big change for drag and drop and the layering), and it would also change the background photos
  and UI, which are placeholders. Effects that touch the screen (blurring the background, a vignette, colour grading,
  particle effects) wait for the final 2D art (D58).
- **Material copies at run time, not new material files.** The 109 extracted URP Lit materials stay as they are, so
  turning toon shading off gives back exactly the v1.6 look, and the developer can still tune a material in one place.
- **The shader's values are global,** so the Configuration window changes every model at once without touching any material.
- **The shadow is a UI layer, not part of the render texture.** The timer outline paints around every non-empty
  pixel of the picture, so a shadow inside it would be outlined too.
- **A bin's shadow falls to the right,** because each bin is drawn after the one on its left: a shadow to the left
  would be drawn over the neighbouring bin.
- **Tuned after the first look (3 Nov):** with the back light 27° above level and a rim 0.3 wide, the bins' lid tops
  (which the camera sees from slightly above) caught both and washed out; 12° and 0.22 fixed it.
- **Cost:** Sharper pictures at 2 draws 4 × the pixels: about 1 MB per item and 2 MB per bin colour buffer, times 4
  with anti-aliasing (roughly 100 MB of video memory in Challenge, with 5 items and 4 bins). Fine on the PC; **not yet
  measured on a phone or in the Web build**. If it is slow there: Picture Scale 1.5, or Anti Aliasing 2 in
  `PlayFieldConfig`.
- **The item pictures elsewhere don't match.** The Recycling Guide and How to Play use the Blender renders, the menu
  the bin stills (section 5.11). Once the developer settles on the look, they can be rendered again with the toon
  shader.
- **Failure cases:** an empty Toon Shader slot leaves the models on URP Lit (ContentTests catches it); an empty Effects
  slot logs an error and uses defaults without a toon shader; an empty Back Light slot just means no back light; a
  material whose properties don't use URP Lit's names would draw white with toon shading on.

**How to test**
1. Play a level or Challenge and open **Recreo → Configuration → Visual Effects**.
2. Switch **Toon Shading** off and on: the models change at once between smooth shading and flat bands.
3. Switch **Studio Lighting** off: the edges lose their back light and shiny items lose their reflection.
4. Switch **Soft Shadows** off: the soft shapes behind items and bins disappear.
5. Switch **Sharper Pictures** off: the next item that appears uses a 256 px picture (select `ModelStage` → an
   `ItemSlot` → `Camera` and look at its Target Texture). The bins change when the scene starts again.
6. Press **Reset to defaults** to go back to the shipped values (the toon shader slot is kept).

**Debugging**
- *Models are white or pink with toon shading on:* the shader failed to compile (Console) or a material doesn't use
  URP Lit's property names. Switch toon shading off to compare.
- *Nothing changes when a switch is flipped:* is the scene's `ModelStage` → Effects the same asset the Configuration window shows?
- *No shadows:* the prefab's `Body/Shadow` needs its source and material (ContentTests checks both), and the scene
  needs a model stage.
- *The outline looks thinner or thicker than before:* `DraggableItemView` multiplies its widths by the slot's
  `PixelScale`; check that the presenter's `SetOutlineStyle` still runs after `Show`.

| Check | Status |
|---|---|
| The config's picture scale with Sharper pictures on and off; toon shading off without a shader; the studio's colours (ceiling brighter than floor, the set colours without soft boxes, white in the top soft box, opaque) | 🧪 (`VisualEffectsTests`, 6) |
| The asset exists with the toon shader; picture sizes stay under 2048; both prefabs' shadows have a source and a material | 🧪 (`ContentTests`) |
| Toon shading on items and bins: flat bands, rim, highlight; every model on `Recreo/3D/Toon` | ✅ 3 Nov 2026 (Level 3 and Challenge, screenshots; shaders read back) |
| Soft shadows behind items (down right) and bins (right); 8 of 8 showing | ✅ 3 Nov 2026 (Level 3 and Challenge, screenshots) |
| Toon shading, studio lighting and soft shadows switched off during play: the models back on URP Lit, no shadows; switched on again | ✅ 3 Nov 2026 (Level 3, screenshots) |
| Studio lighting changes the models' colours with URP Lit and with toon shading (mean change 1.5 % and 1.3 %); the reflection set to the studio cubemap | ✅ 3 Nov 2026 (measured from the render textures) |
| Sharper pictures: items 512 × 512, bins 640 × 800, mipmaps, trilinear; the timer outline the same thickness on screen | ✅ 3 Nov 2026 (values read; screenshot) |
| No errors or warnings in the Console with all four on | ✅ 3 Nov 2026 |
| The Visual Effects tab in the Configuration window | ✅ 3 Nov 2026 (screenshot) |
| Sharper pictures switched off live (the next item at 256 px) | ⚠️ |
| A mystery silhouette, a golden item, a missed item's flight and a held item with its shadow | ⚠️ |
| Each of the 36 models by eye with toon shading, especially the glass and clear plastic | ⚠️ |
| Reset to defaults clicked by a person | ⚠️ |
| Frame time and memory on a phone and in the Web build | ⚠️ (with the builds) |

#### 5.24.1 Toon styles: the dropdown (D60, 4 Nov 2026)

The developer asked for a more cartoonish look that can be picked from a list ("like a spinner in Android Studio"), with
downloadable shaders to try. **Recreo → Configuration → Visual Effects → Selected Style** is now a dropdown. It changes every
3D item and bin, in play and on the main menu, at once (also during Play Mode).

| Style | Shader | Where it comes from | Look | See-through glass and plastic |
|---|---|---|---|---|
| **Recreo Toon** (the default) | `Recreo/3D/Toon` | this project (D58) | 3 soft bands of light, rim, highlight; its values are the Toon shading fields | yes |
| **Recreo Cel + Ink** | `Recreo/3D/Cel Ink` (`Art/Shaders/ToonCelInk.shader`) | this project (D60) | two tones (light, shade) and a black **ink outline**, the most cartoon-like | yes (no ink on them) |
| **Unity Toon Shader** | `Toon/Toon` | Unity's official package `com.unity.toonshader` 0.16.1-preview (Unity Companion License) | anime-style cel shading with a soft second shade | drawn with Recreo Toon |
| **NiloCat Toon Lit** | `SimpleURPToonLitExample(With Outline)` | ColinLeung-NiloCat, MIT, copied to `Assets/ThirdParty/NiloCatToonLit/` | soft cel shading (its template was toned down: it was washed out under the stage's four lights) | drawn with Recreo Toon |
| **DELTation Toon** | `DELTation/Toon Shader` | Delt06/urp-toon-shader 0.4.8, MIT, git package | ramp shading, warm colours; **no outline** (its outline needs a renderer feature that wasn't added) | drawn with Recreo Toon |
| **None** | the models' own URP Lit | — | as in v1.6 | — |

**How a style is applied.** Each style in `VisualEffectsConfig` → Styles has:
- a **template material** in `Art/Materials/ToonStyles/` (`TS_*.mat`): its shader and its own look. Change a
  downloaded style's look by editing its template, for example NiloCat's brightness or Unity Toon Shader's shade
  colours;
- **Copy All Properties** for the two Recreo styles: every same-named value is copied from the model's own material,
  including its see-through settings;
- for the downloaded shaders, only the model's picture and colour, into the slots named in **Texture Properties** and
  **Color Properties**. Unity Toon Shader takes its picture from `_MainTex` and its shade maps, not `_BaseMap`.

`ModelStage.ToonCopy` makes one copy per style and material and keeps it, so switching styles back and forth is
instant. A see-through material on a style that can't draw one uses Recreo Toon. Cel + Ink switches its ink pass off
on see-through materials, which would otherwise show the ink through the glass as a dark fill.

**The dropdown** is an ordinary `int` (`selectedStyle`) with a `[ToonStylePopup]` attribute. `ToonStylePopupDrawer`
(Editor only) draws it as a list of the style names (section 2, PropertyDrawer). An index outside the list is kept
inside it (`SelectedStyleIndex`).

| Check | Status |
|---|---|
| All five style shaders compile in Unity 6.3 (no errors) | ✅ 4 Nov 2026 (shader messages read) |
| Each style picked during Level 3: every item and bin changes at once; the look per style (comparison screenshots) | ✅ 4 Nov 2026 |
| The main menu's bins take the picked style in Play (Cel + Ink: ink outlines on the bins) | ✅ 4 Nov 2026 (screenshot; every rig renderer on `Recreo/3D/Cel Ink`) |
| No Console errors while switching | ✅ 4 Nov 2026 |
| The style list (a working shader per template, the pick inside the list); an out-of-range pick | 🧪 (`ContentTests`, `VisualEffectsTests`) |
| Cel + Ink on glass and clear plastic without the dark fill (the fix) | ⚠️ (the ink pass is switched off for them in code; not seen since) |
| NiloCat after toning its template down | ⚠️ (not seen since) |
| DELTation's outline (needs a renderer feature) | not set up |

---

### 5.25 Recreo Pixel Cel and UI ink (D61, 4 Nov 2026)

**Purpose.** The developer liked Recreo Cel + Ink and asked for it on the whole game, refined, with an intentional
low-resolution look. Two parts: a new default toon style for every 3D item and bin, and matching ink outlines on the
UI of every screen (ARCS **Attention**, perceptual arousal). There is no full-screen filter: text and the UI stay sharp,
only the 3D models are drawn in coarse pixels.

**Part 1: the Recreo Pixel Cel style.** `Art/Shaders/ToonPixelCel.shader` (`Recreo/3D/Pixel Cel`), with its template
`Art/Materials/ToonStyles/TS_RecreoPixelCel.mat`, is the first style in `VisualEffectsConfig` → Styles and the one
selected. It works like Cel + Ink (section 5.24.1: URP Lit property names, so `ModelStage.ToonCopy` copies each
model's picture and colour into it), with:
- **three tones** instead of two: lit, mid (`_MidColor`) and a coloured shade (`_ShadeColor`), split at
  `_LitThreshold` (0.45) and `_ShadeThreshold` (0), softened by `_CelSoftness` (0.02);
- **a limited palette**: each colour channel is rounded to `_PaletteLevels` steps (7); see *posterize* in section 2;
- a crisp **rim** band (`_RimColor`, `_RimStrength` 0.35, `_RimWidth` 0.18) and a highlight (`_Highlight` 0.4);
- an **ink outline** (`_OutlineWidth` 5 px, `_OutlineColor`), the inverted-hull pass (`SRPDefaultUnlit`); see-through
  copies switch that pass off, as in Cel + Ink.

**Ink Depth Push (10 Nov 2026, Iteration 28): the black spot on thin items.** The developer saw a black triangle at the
bottom of the sardine tin's and the coffee jar's label.
- *How the ink works.* The ink pass draws the model a second time, a few pixels bigger, in the ink colour, and only its
  **back faces** (`Cull Front`). Behind a solid object those back faces show only as a rim round the silhouette.
- *What went wrong.* A label or a tin wall is a thin sheet given thickness in Blender (Solidify), so it has an outer
  and an inner side a fraction of a millimetre apart. The inner side faces backwards, so the ink pass drew it too, and
  the sideways push moved it through the outer side: a black patch. 42 such shells exist in 28 of the 36 items; the
  meshes and textures themselves were clean.
- *The fix (the developer chose the shaders over changing 28 models).* `ToonCelInk.shader` and `ToonPixelCel.shader`
  have a new value, **Ink Depth Push** (`_InkDepthPush`, 0 to 6, default 2). After the sideways push, the ink vertex is
  also moved **away from the camera** by that many times its own width, so the ink always lies a little behind the
  surface it outlines. *New concept, depth:* besides its colour, every pixel remembers how far from the camera it is,
  and a later pixel is drawn only if it is nearer; moving the ink back makes it lose against the real surface.
- *Where to tune it.* Configuration → Visual Effects → *Selected style settings* (the selected style's shader values). 0 =
  the old behaviour. Raise it if a spot comes back on some item; lower it if an outline you want goes missing.
- *Side effect.* The thin outline round a shallow inset detail (the bin's label panel) is no longer drawn; the v3 bins
  have a modelled frame round the label instead. Outer silhouettes are unchanged.

| Check | Status |
|---|---|
| A contact sheet of 40 models before and after the fix: the black spots are gone (`Library/FunplayMcp/Screenshots/it28_ink_before.png`, `it28_ink_after.png`) | ✅ 10 Nov 2026 (Edit Mode pictures, Cel + Ink) |
| The same in a real level, and in Pixel Cel | ⚠️ not seen (the developer tests Iteration 28) |

**The low-resolution look.** Each `ToonStyle` now has a **Pixel Size** (1 to 12; Pixel Cel **2** since the
developer's first test on 4 Nov, "too pixelated" at 4; the others 1 = off). `ModelStage.ApplyLook` sends it to every
shader as the global `_RecreoPixelSize`; with toon shading off, or the None style, it is 1. It also sends the size of
one texel of a *normal-size* item picture (`_RecreoItemTexel`, from Item Texture Size) and bin picture
(`_RecreoBinTexel`, from Bin Texture Width/Height). A block is Pixel Size of those texels, so it is the same size on
screen whatever size the render texture really is. Two UI shaders read them and sample the 3D picture on a coarse
grid, so each block of pixels shows one colour (see *point sampling* in section 2):
- `Recreo/UI/ItemOutline` (every item; the timer outline becomes pixel-art too);
- `Recreo/UI/PixelSample` (`Art/Materials/M_PixelSample.mat`), new, on the bins' `Body/Model` RawImage in `UI_Bin` and
  on the main menu's four bins.
`OnDestroy` puts the global back to 1, so the menu and the play screens don't keep each other's value.
Since 3 Dec 2026 `PixelSample` leaves a bin's label out of the blocks: the Recreo toon shaders mark the label's pixels
(alpha 250/255) and `PixelSample` reads those smoothly, so the name stays readable (section 5.9, *Crisp bin labels*).

**Sharper pictures with the pixel look (fixed 4 Nov 2026).** The developer found that switching Sharper pictures on
made the models *more* blurry. Two causes, both fixed:
- The block size used to be Pixel Size × the *current* Picture Scale, sent to every picture at once. A picture keeps
  the size it was made with (an item's until it is returned, a bin's until the scene starts again), so switching
  Sharper pictures on during play doubled the blocks on every picture made before the switch. The blocks are now
  measured in normal-size texels (above), so every picture shows the same block size.
- The ink outline (Pixel Cel and Cel + Ink) was measured in pixels of the render texture, so in a 2× picture it was
  half as thick on screen and broke up inside the blocks. `ModelStage` now listens to
  `RenderPipelineManager.beginCameraRendering` and, just before each of *its own* cameras draws, sets the global
  `_RecreoPictureScale` to that camera's picture scale (`cameraScales`, filled in `CreateSlot` and `AdoptRig`); the two
  shaders multiply the ink width by it. Other cameras leave the value alone.

**Selected style settings (4 Nov 2026).** The developer asked for a setting for each shader. At the top of
**Configuration → Visual Effects** there is now a *Selected style settings* section for the style picked in Selected Style:
its **Pixel Size** and every value of its shader, drawn by the template material's own Inspector (for Pixel Cel:
tones, thresholds, palette levels, rim, highlight, ink width and colour; a downloaded shader lists its own values).
The values are drawn as a plain list with `MaterialEditor.ShaderProperty` (the material's full Inspector, with its
header and preview, didn't draw inside the window's scroll view). Values each model puts in its own copy are hidden,
because changing them would do nothing: the style's picture and colour slots, and for this project's shaders the URP Lit
ones (base map and colour, smoothness, the see-through and blend settings). Pick another style to see its settings. A
change shows at once in Play Mode: `ConfigurationWindow.DrawStyleSettings` calls `ModelStage.RefreshStyles()`, which raises a
static version number; every stage's `ApplyLook` sees it, destroys its toon copies and makes fresh ones from the
template.

**A bug this found (fixed 4 Nov 2026).** For this project's shaders (Copy All Properties), `ToonCopy` makes the copy
from the template and then calls `CopyPropertiesFromMaterial(own)` to take the model's picture, colour and see-through
settings. That call also resets every value the model's material doesn't have (the tones, palette, rim, ink) to the
shader's defaults, so the template's own values never reached the models. It didn't show before because both Recreo
templates still had the default values (checked). `ModelStage.KeepStyleValues` now puts those values back from the
template after the copy. The values are saved in the template material
(`Art/Materials/ToonStyles/TS_*.mat`), like every Configuration change. Recreo Toon's values stay under *Toon shading*, because
they are global. An Undo (Ctrl+Z) of a template value changes the asset but reaches the models only on the next change
or style switch.

**Part 2: UI ink.** `UiLookConfig` → *UI ink outlines (D61)*: **Ui Ink** (on), **Ink Width** (2.5 px), **Ink Color**
(a dark plum, 90 %), **Title Ink** (on), **Title Ink Width** (0.12).
- `UiSoftShadow` adds a second quad to the element's mesh (after the shadow, before the element), drawn by
  `Recreo/UI/Shadowed` as **mark 3** (a crisp ring around a rounded rectangle, from its signed distance; section 2) or
  **mark 4** (a ring around a sprite's shape, from its alpha grown outwards by 16 samples).
- `UiTextShadow` switches on TextMeshPro's outline on titles (keyword, width, colour from the config); the title-shadow
  preset materials (`Art/Materials/Fonts/`) have it too, so Edit Mode shows it.
- `UiSoftShadow` is now on the `UI_Button` prefab, so every button in the game has the shadow and ink (the menu scenes'
  own added copies were reverted first, so none has two).
- **Recreo → Tools → Apply UI decor to open scene (play screens)** (`MenuLookTool.ApplyDecorOnly`) does the UI part of
  the menu look for Gameplay and Challenge: the canvases' extra texture channels, `UiSoftShadow` + `M_UiShadowed` on
  every button's picture and every `Card`, and `UiTextShadow` on every `Title`. No backdrop, camera canvas or
  post-processing. It was run on both scenes (7 shadows each, the titles) and saves the scene.

**Where to tune it.** Configuration → Visual Effects → *Selected style settings* (Pixel Size and the template's palette
levels, tones, rim and ink width, saved on `TS_RecreoPixelCel.mat`), and Configuration → Menu Look → UI ink outlines.

**Limits.** The pixel look is applied when the picture is shown, not rendered at low resolution, so the 3D cameras
still cost the same. Pixel Size is in picture pixels: on a very small screen the blocks are smaller. The Recycling
Guide and How to Play still show the Blender renders (no pixel look). Edit Mode shows the models' own materials
(section 5.24.1), so the pixel look appears in Play only; the UI ink shows in Edit Mode.

**Debugging.** No pixels: check that toon shading is on, the picked style has a template and Pixel Size above 1, and
that the RawImage uses `M_PixelSample` (bins) or `M_ItemOutline` (items). Blurry blocks: the RawImage's material isn't
the pixel one. Blocks of different sizes on items and bins: `_RecreoItemTexel` / `_RecreoBinTexel` aren't set (no
`ModelStage` in the scene, or a shader without them). Thin or broken ink with Sharper pictures: the camera isn't in the
stage's `cameraScales`. A Configuration style change that doesn't show: the stage didn't see `RefreshStyles` (a new style
needs Play Mode). No ink on a button: the canvas needs the extra texture channels (run the decor tool) and the graphic
needs `M_UiShadowed`.

| Check | Status |
|---|---|
| The shaders compile (Pixel Cel, PixelSample, ItemOutline, UiShadowed) | ✅ 4 Nov 2026 (no messages) |
| Pixel Cel is in the list with a working template and a pixel size; M_PixelSample works | ✅ 4 Nov 2026 (`ContentTests`) |
| The developer's own test: the pixel look looked good but too pixelated at 4 (now 2); Sharper pictures made it blurrier (fixed, above) | Reported by the developer, 4 Nov 2026 |
| The pixel look on items and bins in Play (Level 2, Pixel Size 2), with Sharper pictures off and on | ✅ 4 Nov 2026 (screenshots) |
| The menu bins in the pixel look; switching styles back and forth | ⚠️ (the developer has played it; not seen by Claude) |
| Selected style settings: the section draws (screenshot) and a template change reaches every model in Play (Palette Levels 7 → 3 → 7 on 80 copies) | ✅ 4 Nov 2026 |
| UI ink on buttons, cards and titles in Edit Mode and Play, on menus and the play screens | ⚠️ (not seen yet) |

### 5.26 Freeze liquid meter (D62, 4 Nov 2026)

**The cardboard look (Iteration 60, 1 Dec 2026).** The developer found the round blue button "ugly" and out of the
art style, so it is now **the kit's kraft card, like the Pause button** (designed in Figma beside direction V): `FreezeButton`
uses `Px_Card` (Tiled, 110 px), `Liquid` uses `Px_FreezeTank` (the dashed cut line's rounded square, inset 6.9 px; the
same `M_LiquidFill`, so the meter rises inside the cut line), `Icon` is the thin ink snowflake `Px_IconSnowflakeLine`
(`HudView` → Freeze Charging Icon ink at 55 %, Freeze Ready Icon full ink), the countdown is ink, and `FreezeGlow` is a
soft rounded square (`Px_FreezeGlow`). Colours in `PlayFieldConfig`: Freeze Liquid `#78B4E6`, Surface `#DDF1FF`, Ready
Glow `#7CC8FF`. Made by Recreo → Tools → UI kit → **Cardboard Freeze buttons (Gameplay, Challenge)** (safe to run again;
it replaces the old "Round Freeze buttons"). ✅ Ready state seen in Play (the tutorial's lesson 9); ⚠️ charging and
running, and Challenge's HUD, not yet seen.

**Purpose.** The developer wanted the Freeze button round, filling "like a meter" and glowing when ready, instead of a
ring filling around it. The rule doesn't change (section 5.22: 5 first-try sorts in a row); only the look does (ARCS
**Confidence**, personal control: the player sees how close the power-up is).

**What the player sees.** A dark round button under Pause. As first-try sorts build up, icy liquid rises inside it
from the bottom, with a gentle wave and a bright line on its surface. When full (ready): a soft halo behind it pulses,
a shine sweeps across the snowflake and a small sparkle bursts once. While a Freeze runs the liquid drains over its
3 s. With Reduce animations: no wave, pulse, shine or sparkle; the liquid and a steady halo stay.

**Objects (Gameplay and Challenge, `HUD`):**
- `FreezeButton`: `PH_Circle`, colour (0.12, 0.2, 0.28, 0.55); children `Liquid` (an Image with `M_LiquidFill`,
  6 px inside the edge), `Icon` (the snowflake, with a UIEffect component set to the Shiny transition and a disabled
  `UIEffectTweener` that plays the sweep), `Sparkle` (a `UI_SparkleBurst` instance).
- `FreezeGlow`: a `PH_Glow` image just before the button (so it's drawn behind it), saved inactive.
- The old `Meter` ring and its track were deleted; `HudView` → Freeze Meter is empty (the code still supports a ring
  for a scene without the liquid).

**Code.** `Art/Shaders/LiquidFill.shader` (`Recreo/UI/Liquid Fill`): `_Fill` 0–1, `_LiquidColor`, `_SurfaceColor`,
`_WaveHeight`, `_SurfaceWidth`; the liquid is cut to the sprite's own shape (its alpha), so it stays inside the circle.
`HudView`:
- `Awake` gives the liquid its own copy of the material (so changing it doesn't change the asset) and hides the ring;
- `ShowFreeze(FreezeMeter)` sets `_Fill`, shows the halo and enables the shine when ready, and plays the sparkle on the
  frame it becomes ready;
- `Update` pulses the halo (alpha and scale);
- `SetFreezeLook(liquid, surface, wave, glow)` is called by `FreezeController.Apply` with `PlayFieldConfig` →
  *Freeze meter look (D62)*: Freeze Liquid Color, Freeze Surface Color, Freeze Wave Height (0.025), Freeze Ready Glow
  Color. Change them in Configuration → Items & 3D.
- `OnDestroy` destroys the material copy.

`UI_SparkleBurst` (`Prefabs/UI/`): a `UIParticle` (the UI Particle package, so particles draw inside a UI canvas) with
a child ParticleSystem: a burst of 16 stars (`M_UiSparkle`, `PH_Star`), unscaled time, not playing on awake.

**Limits.** The shine and sparkle come from packages (UIEffect, UI Particle); a Unity upgrade could need new versions.
The halo is the same placeholder glow sprite as elsewhere.

| Check | Status |
|---|---|
| The shader compiles; the objects are wired in both scenes | ✅ 4 Nov 2026 (no messages; read back) |
| The liquid's level matches the meter, the halo, shine and sparkle when ready, draining while running | ⚠️ (not seen yet) |
| Reduce animations: a flat, still liquid and a steady halo | ⚠️ |

### 5.27 Bin glows instead of the yellow rectangle (D63, 4 Nov 2026)

**Purpose.** The developer found "an ugly rectangle yellow highlight" when an item went into the wrong bin. That
rectangle was actually the **guide's hint on the correct bin** (`BinView.SetHighlighted`, shown after repeated
mistakes). Now (ARCS **Confidence**, learning requirements: clear feedback):
- a **wrong drop** flashes a **red glow** around the bin it was dropped on, fading over 0.55 s;
- the **guide's hint** is a soft **green glow** that pulses on the correct bin until the item is sorted.
The glow follows the 3D bin's own outline (it isn't a box).

**How it works.** `ModelGlowView` (new, View) on `UI_Bin` → `Body/Glow` (a RawImage, the first child of Body, so it is
drawn behind Shadow and Model; saved off, so nothing shows in Edit Mode). In `LateUpdate` it uses the same render
texture as the bin's model and draws it through its own copy of the soft shadow material (`Recreo/UI/SoftShadow`,
section 5.24) in a colour, with no offset, a little larger (Glow Spread, kept centred whatever the pivot), blurred
(Glow Softness). `FlashWrong()` starts the red flash; `SetHint(bool)` turns the green pulse on or off. Both run on
real time, so the hint keeps pulsing when the game is paused. `BinView` calls them: `ShowFeedback(Wrong)` →
`FlashWrong`; `SetHighlighted(on)` → `SetHint(on)` when the bin is 3D. The flat `highlight` Image is now only the
fallback for a bin without a 3D model. `BinView.Setup` passes the stage (`glow.UseStage`).

**Settings.** `PlayFieldConfig` → *Bin feedback (D63)*: Wrong Glow Color (red), Hint Glow Color (green), Glow Spread
(16 px), Glow Softness (18), Glow Strength (0.85), Wrong Flash Seconds (0.55), Hint Pulse Seconds (0.9). With Reduce
animations the hint is steady.

**Debugging.** No glow: `UI_Bin` → BinView → Glow empty, the glow material empty, or the bin has no 3D model (then the
old highlight shows). A box-shaped glow: the source RawImage isn't the bin's `Body/Model`.

| Check | Status |
|---|---|
| `UI_Bin`'s glow is wired | 🧪 (`ContentTests`, not run yet) |
| Red flash on a wrong drop; green pulse on the guide's hint; nothing in Edit Mode | ⚠️ (not seen yet) |

### 5.28 Full bins (D64, 4 Nov 2026)

**Purpose.** A new mechanic the developer asked for: bins get dirty and fill up; a full bin takes no more items until
the player holds it and passes a skill check (ARCS **Attention**, variability; **Confidence**, personal control). In
Levels 2 and 3 and in Challenge; Level 1 stays a warm-up.

**Rules.**
- Every item the player sorts into a bin adds one. A wrong drop doesn't (the item comes back), and since 4 Nov a
  missed item flying into its bin doesn't either (`PlayFieldConfig` → **Misses Fill Bins**, off; switch it on to count
  them again).
- After **Bin Capacity** items the bin is **full**: Level 1 0 (never), Level 2 **6** (4 before D118), Level 3 **6**, Challenge **8**
  (`LevelData` → Bin Capacity, `ChallengeConfig` → Bin Capacity; 0 turns it off). The first values (4 / 3 / 4, with
  misses counting) filled bins too quickly in the developer's test; the levels' items per bin decided the new ones:
  Level 2 has Paper 3, Plastic & Metal 5, Glass 4, so at 4 Plastic & Metal fills once (and Glass on its last item);
  Level 3 has Paper 3, Plastic & Metal 3, Glass 2, General Waste 10, so at 6 only General Waste fills, once.
- A full bin shows a pulsing tag, "Penuh! Tahan untuk kosongkan" ("Full! Hold to empty"), and **refuses drops**: the
  item glides back with "Penuh!" over the bin. The drop isn't judged: no attempt, no penalty, no change to the streak
  or the Freeze meter. Only that bin is blocked.
- **Hold** the full bin (mouse button or finger down on it) for **0.5 s** (a ring fills while you hold; letting go or
  leaving the bin cancels). Then the game **pauses** and the skill check panel opens with **one round** titled "Kosongkan
  tong!" ("Empty the bin!"): press Space or tap when the needle is in the green (since D94 the round starts with the
  heads-up of section 5.20: the warning sound, a blink, the needle waiting 0.3 s). **Hit:** the bin is emptied (sparkle,
  a bounce, a sound, "Tong dikosongkan!"). **Miss:** it stays full ("Masih penuh. Tahan sekali lagi"); hold it again.
- Not while paused or during the token's skill check (the hold is ignored while `Time.timeScale` is 0). The bins are
  emptied when a level or run ends, restarts or begins, so the next level's 3-2-1 and the results never show the
  last level's dirt and "Full!" tags (fixed 4 Nov 2026: the developer saw the fill carry over between levels, because
  `Reset` used to leave the bins as they were until the next level's "Go").
- **Dirt.** Since bins v3 (10 Nov 2026, section 5.9) every category has a dirty and a full model in
  `CategoryCatalog` → **Bin Model Dirty** and **Bin Model Full**: the bin swaps to the dirty model from half full
  (Dirty Model From, 0.5) and to the full model when full, and back to the clean one when emptied
  (`ModelStage.SwapModel`; the lid hinge is found again on the new model). With a slot left empty, the 3D bin is
  instead tinted towards a dirt colour as it fills (up to Max Dirt, 45 %), as it was before the models existed.
  ⚠️ The swap with the real models has not been seen in Play yet.

**Since D89 (3 Dec 2026)** the same bins can also be **contaminated** by wrong sorts (section 5.31). The two share
the hold and the one-round check: a contaminated bin is cleaned first, even if it is also full ("contaminated wins"),
and cleaning empties it too. Emptying a full bin now also **banks** its batch: the items in it went to recycling, so
their points are safe from a later contamination (the dirt from wrong sorts stays).

**Scripts.**
- `BinFill` (Model, plain C#, tested): `Capacity`, `Count`, `IsFull`, `Fullness` (0–1), `Add()` (true on the item that
  makes it full; nothing when off or already full), `Empty()`, `Reset(capacity)`.
- `BinFillController` (Controller, made by both installers, like `FreezeController`): one `BinFill` per bin;
  `Begin(capacity)`, `IsFull(category)`, `Add(category)` (a sort; publishes `BinFilled` when it becomes full),
  `AddMissed(category)` (a missed item: calls `Add` only with Misses Fill Bins on),
  `TickUnscaled(dt)` (the check's needle, then its result; called from the installer's `Update` with real time),
  `Reset()` (closes any check and empties every bin), `IsOpen`. It listens to each bin's `HoldCompleted` and the panel's `Pressed`. On a hold it makes a
  one-round `SkillCheckSeries` (sweep Empty Sweep Seconds 1.3, zone Empty Zone Degrees 55°, the zone placed between
  Skill Zone Earliest and Latest), sets `Time.timeScale` to 0, switches the pause button off and opens the panel with
  its own title. On completion: hit → `Empty`, `BinView.ShowFill`, `PlayEmptied`, `BinEmptied`; then the result for
  Skill Result Seconds, and `Close` restores time and the pause button.
- `SortingController` / `ChallengeController`: `binFill.Begin(capacity)` at the start; before judging a drop,
  `if (binFill.IsFull(bin.Category)) presenter.Refuse(...)`; `binFill.Add` on a correct sort and `binFill.AddMissed`
  when a missed item lands; `binFill.Reset()` when the level or run ends or restarts.
- `ItemFieldPresenter.Refuse(item, bin, text)`: the item goes home and the bin shows the text (as a Missed feedback).
- `BinView`: now also `IPointerDownHandler` and `IPointerUpHandler` (see *press and hold* in section 2); fields
  **Full Tag** (TMP text at (0, 260), saved off), **Hold Ring** (`Body/HoldRing`, `PH_Ring` filled radial, saved off),
  **Emptied Burst** (`Body/EmptiedBurst`, a sparkle instance); `event HoldCompleted`; `SetVariants(dirty, full)` (from
  `Bins`); `ShowFill(fullness, isFull, tagText, look)`; `PlayEmptied()`.
- `SkillCheckPanelView.Open(rounds, title)`: an optional title (the token's check keeps "Ujian Kemahiran!"); its
  **Title Label** slot is wired in `UI_SkillCheckPanel`.
- Events `BinFilled`, `BinEmptied` (category) → `GameAudio` → `AudioConfig` **Bin Full** (`lowThreeTone.ogg`) and **Bin
  Emptied** (`maximize_006.ogg`), Kenney CC0 placeholders.
- Text keys (`TextKeys`): `bin.fullTag`, `bin.emptyTitle`, `bin.emptied`, `bin.stillFull`, `feedback.binFull` (Malay
  drafts for the developer to review).

**Settings.** `PlayFieldConfig` → *Full bins (D64)*: Misses Fill Bins (off), Empty Hold Seconds 0.5, Empty Sweep Seconds
1.3, Empty Zone Degrees 55, Dirt Color, Max Dirt 0.45, Dirty Model From 0.5 (Configuration → Items & 3D). Capacities:
**Configuration → Levels → each level's Bin Capacity** and **Configuration → Challenge → Bin Capacity** (a lower number fills
sooner; 0 = never).

**Design decisions and limits.** A refused drop costs nothing, so a full bin slows the player down without punishing
them. A missed item still flies into a full bin (it just doesn't count). The hold needs a pointer on the bin: a
keyboard-only player can't empty a bin. The capacities are set from the levels' item lists, so changing a level's
items changes how often its bins fill. How to Play doesn't explain it yet.

**How to test.** Level 2: sort 4 Plastic & Metal items → the tag shows and the bin is tinted; drop the fifth on it → it
comes back with "Penuh!"; hold the bin → after the ring fills, the panel opens and the game is paused; miss → still full;
hold again and hit → emptied, sparkle, normal play. Let items run out: no bin fills. Finish or restart the level: the
next 3-2-1 shows clean bins. Level 1: no bin fills. Challenge: after 8.

**Debugging.** Nothing fills: the level's Bin Capacity is 0, or the installer's `BinFillController` isn't created. The
hold does nothing: the bin isn't full, the game is paused, the bin's Image isn't a raycast target, or `HoldCompleted`
has no listener. The game stays paused: the panel's result never closed (look for an exception in the Console).

| Check | Status |
|---|---|
| Filling, full at capacity, no more when full, capacity 0, emptying, a new capacity | ✅ 4 Nov 2026 (`BinFillTests`) |
| Capacities 0 / 4 / 6 / 8, Misses Fill Bins off, the bin prefab wired, the five text keys | ✅ 4 Nov 2026 (`ContentTests`) |
| Level 2 in Play (drops through `BinView.OnDrop`, the hold through `OnHoldCompleted`): misses fill nothing; each sort adds one; the next level's 3-2-1 shows empty bins | ✅ 4 Nov 2026 (read back, see below) |
| Level 2 full bin: full at the 4th Plastic & Metal sort, the tag ("Full! Hold to empty") and tint, the 5th drop refused (the item stays on the field), the check opening with the game paused, a press outside the zone (still full, then time back to 1), a press in the zone (emptied, tag off, tint gone) | ✅ 4 Nov 2026 (read back in Play; the hold itself was started from code, not a real mouse) |
| The developer's own test: the fill "shared across levels" and filling too fast (both fixed above) | Reported by the developer, 4 Nov 2026 |
| The v3 dirty and full models set for all four bins | ✅ 10 Nov 2026 (`ContentTests`) |
| The dirty and full models appearing and going in Play | ⚠️ not seen (the developer tests Iteration 28) |
| A real mouse hold and a finger on a phone; Challenge in Play | ⚠️ |
| A real mouse hold and a finger on a phone | ⚠️ |

### 5.29 3D diorama backgrounds (D66, 8 Nov 2026)

**Purpose.** The developer wanted real 3D backgrounds for the main menu and each level, beautiful (lighting, bloom,
nice shaders) without making the Web and Android versions lag. Each background is a **diorama**: a small, detailed
miniature scene seen from one fixed camera, with the bins standing in front of it (ARCS **Attention**, perceptual
arousal). **Built (8 Nov 2026):** the main menu (a recycling corner in a Malaysian town) and the three levels: Level 1 a
university campus, Level 2 a Malaysian home kitchen (a cut-away room), Level 3 a gotong-royong clean-up in a taman. A
level's photo is now only the fallback (dioramas switched off). Challenge stays plain (the developer's choice).

*Since 21 Nov 2026 (D71 phase B2) the main menu's town is no longer a picture: its camera draws it straight to the
screen every frame, with the menu on top (§10.13, Phase B2). What follows still describes the three level dioramas
until B3, and the menu's town before B2.*

**How it stays light.** The diorama has its own camera, which is switched off and drawn by hand only **10 times a
second** (not every frame). Between draws the background is one picture, as cheap as the old photo. One draw costs
about 0.7 ms of CPU in the Editor (8 Nov; the graphics card's cost on a phone and in a browser is not measured yet).
*Since 22 Dec 2026 (D105) the preset follows the player's graphics quality, on every device: see §10.31. The switch described next is gone.*
**Since 14 Nov 2026 Web and Android get the same look as a PC** (the developer: "Let the phone have the same setting as
PC, I will test it if it stutter myself"): 10 draws a second, bloom, shadows, full resolution. If a phone or a browser
lags, switch off **Web And Android Use PC Look** (Configuration → Visual Effects → `DioramaConfig`, under the two presets):
they then use the lighter preset (5 draws a second, 1280 × 720, no bloom, no shadows). *New concept, preset:* a saved
set of values chosen as a group; `DioramaConfig.PresetFor(platform, inEditor)` picks one for the device the game runs
on. A PC is never affected by the switch.

**The pieces (all saved, so Edit Mode shows the real background):**

| Piece | Where | What it does |
|---|---|---|
| The Blender scene | `BlenderSource/Dioramas/Diorama_Menu.blend`, exported to `Art/Models/Dioramas/Diorama_Menu.fbx` | Built by Claude through the Blender MCP (`BlenderSource/PROMPT_dioramas.md` is the brief; the helpers are `BlenderSource/Dioramas/dio_kit.py`). About 97k triangles: seven two-storey shophouses with a five-foot way, signboards, shutters and lit shopfronts, red lanterns, a tiled roof, a street with yellow-and-black kerbs, street lamps, overhead wires, trees, potted plants, a bench, a bicycle, a recycling drop-off (cardboard, a crate of bottles, a sign), a low skyline, hills, clouds and a gradient sky. Colours are vertex colours from one palette. The still parts are joined into `Static_Solid`, `Static_Glow` and `Static_Sky` on export; the moving parts stay apart: `Sway_*` (trees, plants, lanterns) and `Drift_*` (clouds) |
| The rig | MainMenu → `Dioramas/Diorama_Menu` (`DioramaRig` + `DioramaMotion`), far below the UI | The FBX instance on the **Diorama3D** layer (new, 9), a `Camera` (framing copied from the FBX's `DioramaCamera`), a `Sun` (directional, culling mask Diorama3D) and a `Volume` (its post-processing) |
| The picture | `Art/RenderTextures/RT_Diorama_Menu.renderTexture` | 1280 × 720, HDR (so bloom has bright values to work with), 2× MSAA, mipmaps (for the tilt-shift) |
| Shown by | MainMenu → `MainMenuCanvas/Diorama` (a RawImage with `M_DioramaView`), above `Background` and `Backdrop`, below the bins, title and buttons | `Recreo/UI/DioramaView`: tilt-shift and softening (below) |
| Its renderer | `Assets/Settings/RendererDiorama.asset` (index 2 in `UniversalRP.asset`) | A copy of `Renderer3D` with post-processing data, so bloom works. The item and bin cameras keep `Renderer3D` |
| Its post-processing | `Art/PostProcessing/DioramaPost_Menu.asset` | Bloom (threshold 1, intensity 0.8), Color Adjustments (exposure +0.1, contrast +6, saturation +10), Tonemapping (Neutral). Only the diorama camera sees it (Volume on Diorama3D, the camera's volume mask) |
| Its materials | `Art/Materials/Dioramas/Menu/DIO_Solid`, `DIO_Foliage` (wind on), `DIO_Glow` (glow 2.5), `DIO_Sky` (unlit); later `DIO_Grass` and `DIO_NoShadow`; since 10 Nov `DIO_Photo` (a picture: no ink, casts no shadow) and `DIO_Leaves` (a little wind, no ink) | On `Recreo/3D/Diorama`; the FBX's Blender materials are remapped to them by name (its import settings) |
| Settings | `Data/Config/DioramaConfig.asset` (Configuration → Visual Effects, under the toon settings) | On/off; since D105 one preset for each graphics quality (*Pc* = High, *Medium*, *Light* = Low; the switch and *Preview Light Preset* named here are gone); before, the PC and Web/Android presets (refresh per second, bloom, shadows, **resolution** (picture height, 16:9), **anti-aliasing**, **grass**); **Web And Android Use PC Look** (14 Nov 2026; on: the browser and Android use the PC preset, off: the lighter one); *Preview Light Preset* (Editor); sway, drift and camera sway (the slight camera movement; 0 = still), **Fan Speed** (10 Nov); tilt-shift band, blur and softening; **each diorama's look**: fog, sun (strength, colour, height, direction), shadow strength, bloom strength, exposure, saturation, ink width, a **Picture** with Zoom and Offset, and **Refresh Boost** (below) |
| The menu's bins | Inside `Diorama_Menu.blend` (the developer's four bin models, imported, colours turned into vertex colours, 1.6 m tall, two at each side of the near pavement) | Since 8 Nov 2026 they are part of the diorama; the UI bins (`BinsDecor`) are the rig's fallback and show only with dioramas off. Since 10 Nov the v3 bins, with their logos as modelled shapes |
| The level dioramas | `BlenderSource/Dioramas/Diorama_Campus.blend`, `Diorama_Kitchen.blend`, `Diorama_GotongRoyong.blend`, each made by a script next to it (`build_campus.py`, `build_kitchen.py`, `build_gotongroyong.py`: run it in Blender through the MCP to rebuild the scene) → `Art/Models/Dioramas/Diorama_<Name>.fbx` | **Campus:** a faculty with a tiered *limas* roof, a portico, a sign, louvred windows; a covered walkway, a lawn with grass, flower beds, flags, a *wakaf*, path lights, bollards, scooters and bicycles, hills and other blocks far behind. **Kitchen:** a gas stove with a wok, a sink under a grilled window with curtains, a rice cooker, spice shelves, a fridge, a *nako* louvre window, a wall fan, a kopitiam table with red stools; outside a garden with banana plants, palms and a laundry line. **Gotong-royong:** two-storey terrace houses (porches, gates, cars), a road and drain, a playground, a *khemah* with drink coolers and bunting, rubbish bags, leaf piles, *penyapu lidi* brooms, rakes, a wheelbarrow, a blank banner |
| Their rigs and pictures | Gameplay → `Dioramas/Diorama_Campus`, `Diorama_Kitchen`, `Diorama_GotongRoyong`; pictures `GameplayCanvas/…/Scenery/Diorama_<Name>` (RawImages above the photo and its tint) | Only Level 1's rig and picture are saved on, and the photo and tint are saved off, so Edit Mode shows the campus. `SceneryView` switches them per level |

**The diorama shader (`Art/Shaders/Diorama.shader`, `Recreo/3D/Diorama`).** Pixel Cel's toon look (three tones, a soft
rim, a thin ink outline) on the vertex colours (Blender exports sRGB; the shader makes them linear), plus:
- **shadows** from the Sun, softened (Shadow Strength);
- **haze (the fog)**: colour fades towards the Haze Colour with distance, which gives depth. The values come from
  the config's fog for each diorama (below); the material's own values are only the default;
- **wind**: with Wind on, leaves and plants sway, more at the top;
- **glow**: Emission above 0 makes lamps, lanterns and lit windows brighter than white, which bloom picks up;
- **unlit** for the sky;
- **Even Light** (24 Dec 2026, 0 = off): in the painted style, how much a surface ignores shadows, so a hard shadow can't
  cut across a talking face. Only the painted faces in the talk with Amy use it (0.85, section 10.39).
Its own passes include DepthOnly (see *Debugging*) and a ShadowCaster that sways like the colour pass. An Ink Width of 0
draws no outline at all (glow, sky and grass): the outline's vertices are moved out of view.

**Each diorama's look (8 Nov 2026; first the fog, "adjustable in tuning mode", then "other relevant setting").** Each
diorama has an entry in `DioramaConfig` → *Each diorama's look* (`DioramaLook`): the **fog** (On, Colour, Start and End
in metres from its camera, Strength), the **sun** (strength, colour, height, direction) and **shadow strength**, the
**bloom strength**, **exposure** and **saturation** of its own grading (Play), and the **ink width**. For the fog: Defaults: Menu 30–110 m 0.75, Campus and
Gotong-royong 35–140 m 0.7, Kitchen 14–70 m 0.55 (a smaller scene). `DioramaRig.ApplyLook` puts fog, shadow strength
and ink on its own renderers through a `MaterialPropertyBlock` (the saved materials keep their values; renderers saved
without ink, the grass, stay without), sets the Sun and the camera's clear colour, and in Play the bloom and grading on
the Volume's own copy of its profile, only when a value has changed (`DioramaLook.Key`).

**Resolution.** The saved `RT_Diorama_*` textures are 1920 x 1080 with 4x anti-aliasing (Edit Mode). In Play the rig
draws into a texture of the preset's size (PC 2560 x 1440, 4x; Web/Android 1280 x 720, 2x), made at run time when it
differs from the saved one and released when the rig switches off (a runtime copy for live tuning, so the saved asset
never changes). The developer found 1280 x 720 (and the tilt-shift's blur, now eased) low resolution.

**No visible edges (8 Nov 2026).** Nothing past a scene's boundary may show: the menu's street and pavements run far
past both sides with a wide ground beneath and more shophouses at the ends; the kitchen is seen from inside (a ceiling,
walls and floor past the picture's edges), its walls and ceiling on **`DIO_NoShadow`** (seen and lit, casting no shadow,
so the ceiling doesn't shade the room). Check a new diorama through its camera in Blender for gaps at the edges. In Edit Mode a change in the Configuration window redraws the picture at once.
*New concept, MaterialPropertyBlock:* per-renderer values that override a material's without copying or changing the
material asset.

**Grass and materials.** Lawns get a painted skin (`dio_kit.lawn_skin`: soft light and dark patches in the vertex
colours) and grass tufts (`dio_kit.grass`: five thin two-sided blades each, a few thousand per lawn) on a fifth
material, **`DIO_Grass`** (wind on, Ink Width 0, so the thin blades don't turn dark). The tool creates it with the others.

**No overlapping faces (8 Nov 2026, the developer asked).** Two faces in the same plane, facing the same way, flicker in
Unity ("z-fighting"). `dio_kit.zfight_report()` lists every such pair of objects in the open Blender scene (faces looking
straight down are skipped: the cameras are always above them). Every diorama was checked and fixed (parts moved a few
millimetres apart or made to meet edge to edge); the build scripts print the report. Trees were also redone so every
branch starts inside the trunk and ends inside a leaf cluster (the developer saw branches not connecting).

**Props that look like the real thing (8 Nov 2026, Iteration 27).** The developer found the first scooters,
bicycles and kitchenware "terrible", clipping and "not connected", and asked that each asset be checked one by one.

*What was wrong.* The first props were a few boxes joined around their first part's middle and then moved by that
middle, so they sank 0.3–0.5 m into the ground. Joining also kept only the first part's bevel.

*The kit's tools now (`BlenderSource/Dioramas/dio_kit.py`):*
- `lathe` turns a profile (radius and height points) into a round object: a wok, a cup, a gas tank.
- `tube` bends a pipe through points: a bicycle frame, a handle, a gas hose.
- `hull(soft=True)` makes a moulded panel: a scooter body, a fridge.
- `assemble` joins the parts with the origin on the ground, after applying each part's own modifiers.
- `place_on_ground` puts a prop down: it casts rays down under its wheels or feet (five per point, so the gap between
  two paving tiles can't fool it) and warns when the ground under it is uneven.
- `clash_report`, `float_report` and `zfight_report` check a finished scene.

*The models.*
- In the kit: a scooter, a bicycle, a hatchback car, a plastic chair, a bike hoop, the flags of Malaysia, Melaka and
  Sabah (both faces, waving), and a banana plant.
- In `kitchen_props.py`: about thirty kitchen items.
- Each was built in a preview row, looked at close up and fixed before use.

*Detail and cost.* `dio.LOD = 'low'` (vehicles across a street) subdivides moulded panels once instead of twice and
uses lighter wheels, about a third of the triangles. Triangles after Iteration 27: menu about 333k, campus 281k, gotong-royong 254k,
kitchen 228k.

*The kitchen (v2)* is a real-size room (6 m wide, 2.9 m high) seen from inside; everything in it rests on, hangs from
or is fixed to something (the float report is empty).

The rules are in `BlenderSource/PROMPT_dioramas.md` (*Props*).

**Iteration 28 (10 Nov 2026): the screenshot fixes, the fan, the picture, and checks for standing and leaning.**
The developer circled faults in seven screenshots (`Screenshot/`): trees on the kerb, a plain recycling sign and big
lanterns (menu); a buried walkway, floating palms, a hard grass edge and a bare building (Level 1); misaligned
handles, a sack that read as a gas cylinder, a plain wok, a fan that should spin and a picture that should be
replaceable (Level 2); a slide tilted the wrong way, floating brooms, plain bags and leaf piles and bare houses
(Level 3). All were rebuilt in Blender and the four scenes exported again.

*The spinning fan.*
- In Blender the fan is two objects: `CeilingFan` (canopy and rod, fixed) and `Spin_CeilingFan` (motor and blades,
  with its origin on the rod's axis). The export keeps any `Spin_*` object apart instead of joining it into the
  static mesh.
- The tool puts every `Spin_*` object in `DioramaMotion` → **Spinning**. Each frame the script sets its rotation to
  its rest rotation turned round the world's up axis by `time × Fan Speed` turns.
- **Fan Speed** is in `DioramaConfig` → Motion (Configuration → Visual Effects): turns per second, 0 to 3, default 0.5;
  0 = still. Reduce animations also stops it.
- A background is not drawn every frame, so a fast part jumps between draws. For this, each diorama's look has
  **Refresh Boost** (*Drawn more often*, 1 to 4; Iteration 29): the diorama is drawn that many times as often as the
  preset's Refresh Per Second, never more than 30 a second (`DioramaConfig.RefreshFor`). The kitchen is saved at 2:
  20 draws a second on PC, 10 on Web/Android. At 0.5 turns a second the blades then move 9° a draw on PC. It costs
  frame time, most on Web and Android (not measured); set it back to 1 if the kitchen level is slow there.

*The replaceable picture.*
- In Blender the frame on the kitchen wall holds a painted landscape and, just in front of it, a flat panel
  `Photo_Picture` with UVs covering the whole panel, on the material `DIO_Photo` (`dio_kit.photo_panel`).
- `Diorama.shader` now multiplies its colour by an optional picture (`_BaseMap`; white when there is none, so every
  other material looks as before).
- `DioramaConfig` → *Each diorama's look* → Kitchen has **Picture**, **Picture Zoom** (1 to 4) and **Picture Offset**
  (−1 to 1 each way). `DioramaRig.ApplyLook`:
  - with no picture, switches the panel's renderer off, so the painted landscape shows;
  - with a picture, switches it on and gives it the picture and a **tiling and offset**
    (`DioramaLook.PictureTiling`) through a property block.
- *New concept, tiling and offset:* two pairs of numbers on a texture. Tiling says how much of the image is spread
  over the mesh (1 = all of it, 0.5 = half), offset says where that window starts. A wide image in a narrower frame
  gets a tiling below 1 across, so its sides are cut off instead of the image being squeezed: that is the crop. Zoom
  shrinks the window further; Offset slides it, and never past the image's edge.
- **How to use it:** Recreo → Configuration → Visual Effects → the *Kitchen: the picture in the frame* box above `DioramaConfig`. Drag a
  texture from the Project window onto it, or drop a .png / .jpg file from Windows Explorer (the file is copied to
  `Assets/_Project/Art/Dioramas/Photos/` and set to Clamp). **Clear** brings the painted landscape back.
- Only the kitchen has a frame. The picture is a developer setting; players cannot change it in the game.

*The new checks (`dio_kit.py`).* The older reports could not see the faults in the screenshots: a palm 0.5 m above the
lawn still "touched" the deck beside it, and a broom leaning on nothing touched the ground.
- `mark_standing(obj)` tags anything that must stand on the ground (the kit's trees, palms and lamps tag themselves,
  and so does everything `place_on_ground` puts down). `ground_report()` then casts rays down under and beside each
  base and lists any whose base is more than 2 cm above or 12 cm below the surface.
- `mark_floor` / `floor_report()` do the same for floors and slabs that must not be buried under their neighbours.
- `mark_leaning` / `lean_report()`: anything built as leaning must touch a real support near its top.
  `yard_props.lean_against` finds that support with a ray; `lay_down` lays the thing on the grass instead.
- `dio.checks()` runs all six reports; the build scripts call it at the end. Run it before every export.

*New props (`BlenderSource/Dioramas/yard_props.py`).* Rubbish bags (gathered neck, knot with ears, creases), leaf piles
(a rounded heap covered in single leaves on `DIO_Leaves`), a lidi broom, a leaf rake, a wheelbarrow, a banner with
eyelets, cords and picture symbols, a play tower whose slide is built from its two end points (so it cannot tilt the
wrong way), a swing set, a spring rider, a seesaw, a council bin, a post box, a clothes rack, a satellite dish, a
planter box, a handrail, bunting, a tree pit, a recycling sign and a utility pole with wires.

*The grass edge.* `dio_kit.ground_blend` replaces the campus's raised lawn box: one ground whose colour fades from the
lawn's green to the far green over its margins, with the grass tufts thinning out with distance.

*Detail and cost.* `dio.LOD = 'far'` (props far from the camera: no subdivision, six-sided tubes, half the segments).
Triangles after Iteration 28: campus 348,928, menu 342,589, gotong-royong 278,723, kitchen 235,042. The limit used
is about 350k a scene.

The scripts and files from before this iteration are in `Archive/Dioramas_v2/`.

**Iteration 29 (10 Nov 2026): the menu's older parts.** The menu scene was built step by step, without one script, and
`float_report` still listed 81 of its older objects as touching nothing. `BlenderSource/Dioramas/fix_menu_gaps.py`
(run with `Diorama_Menu.blend` open; each object is changed once and marked with the custom property `gapfix`) pushes
the 33 window sills into the wall, slides the 66 shutters onto their window frames, pushes three shop-front frames
back, lengthens each lantern's cord up to the ceiling (the lantern now sways from there) and sets one car down on the
road. In `build_menu_details.py` the shop canopies are now built from their two edges: propped open with the front
edge raised (so the camera still sees the signs and lanterns), the bar under that edge, the back edge ending in the
shop sign instead of running through it, and no canopy where a street tree stands. The four bins carry the version 2
logos. The files from before are in `Archive/Dioramas_v3/`.

*Three lessons (also in `PROMPT_dioramas.md`):*
- Objects can **share mesh data** (the 22 lanterns did). Editing one then edits all: give the object its own copy
  first (`o.data = o.data.copy()`).
- **Measure the ground before placing** an object on it: a ray cast afterwards can hit the object itself.
- **Look through the camera before changing a slope or a size.** Canopies sloping down to the street are "more
  correct", but from this camera they hide the shop signs.

**Iteration 37 (14 Nov 2026): the town reworked for four camera shots (v1.8, V2).** In v1.8 the Recycling Guide,
Achievements, Leaderboard and Settings screens will show the main menu's town from four other spots, with the camera
flying between them (planned D69; the flying is not built yet). Those spots come much closer to some props than the
main menu's camera, so the developer asked for the town to be reworked for them, step by step, and to be asked before
going over about 450k triangles.

- **The four shots** are cameras saved in `Diorama_Menu.blend` and exported in the FBX next to the main menu's
  `DioramaCamera`. All have the same 27 mm lens. Blender position → the point it looks at (metres; Blender's z is up):

  | Camera | From | Looks at | What it shows |
  |---|---|---|---|
  | `DioramaCamera_RecyclingGuide` | (1.7, -7.6, 1.55) | (1.6, -3.1, 0.85) | the recycling drop-off: cardboard bundles, boxes, the bottle crate |
  | `DioramaCamera_Achievements` | (-9.0, -0.6, 2.5) | (-9.0, 6.5, 2.7) | the kopitiam's open front under its lanterns |
  | `DioramaCamera_Leaderboard` | (7.0, -15.0, 22.0) | (1.0, 3.5, 0.0) | the street from above |
  | `DioramaCamera_Settings` | (-4.2, -10.0, 1.9) | (-4.6, -2.6, 1.3) | the park bench and the orange bin |

  In Unity they sit inside the FBX under `Dioramas/Diorama_Menu/Diorama_Menu`, saved **off** (only the rig's own
  `Camera` draws); each has a child `Shot` with a CinemachineCamera, used by the camera moves between the menu
  screens (§10.12, D69).
- **What changed in the town** (`BlenderSource/Dioramas/build_menu_closeups.py`; the props are functions in
  `menu_props.py`, each checked close up in a preview row first). The script removes everything it made last time and
  builds it again, so it can be run again:
  1. the five-foot way's potted plants: glazed pots in four glazes with an areca palm or a rubber plant, grown away from
     the shop walls (`facing`);
  2. the kopitiam's open front: folding doors, a drinks stall, a drinks fridge with a dark inside, a chalk menu board
     and a wall clock on the window bars;
  3. the recycling drop-off at real size: two twine-tied bundles of flattened cardboard, an open box on top, a second
     box, a 6 × 4 bottle crate;
  4. a slatted park bench with cast-iron sides;
  5. the four street trees: forking limbs and about 40 soft leaf clumps each; the far two grow over the street, away
     from the shophouses (`wall_y`). Same object names as before (`Sway_Tree*`), so they still sway.

  The roofs were looked at from the Leaderboard shot (22 m up) and left as they are. Total: 427,745 triangles.
- **Fixed the same day from the developer's screenshots (Iteration 38):** the drop-off's boxes are hollow
  (`menu_props.cardboard_box`: 5 mm walls, light outside and darker inside, four flaps hinged at the rim and each half
  the box's depth, paper inside), and the shop canopies are curved striped awnings **under** the shop signs
  (`menu_props.shop_awning`, step 6 of `build_menu_closeups.py`): a quarter-round canvas with a scalloped valance,
  closed ends, a rail and ribs, fixed to the fronts of the shop's two pillars. The signs now meet the cornice above
  them (they had been held up only by the old flat boards). Total: 440,169 triangles. From the main menu's high camera
  the awnings hide most of the five-foot way's lanterns; they show from street level.
- **Two kit changes (`dio_kit.export`):** it exports the `DioramaCamera_*` cameras too, and it **triangulates** every
  mesh. *New concept, triangulation:* a 3D face can have more than three corners in Blender, but a graphics card draws
  only triangles, so every face is cut into triangles at some point. Unity's own cutting gave up on about 370 bent,
  many-cornered faces of the town ("self-intersecting and has been discarded" in the console) and left holes; Blender
  cuts them cleanly before export.

*Lessons (also in `PROMPT_dioramas.md`):*
- `dio.assemble` reset the rotation of a prop's first part. Bake each part's rotation into its mesh first
  (`menu_props._bake`).
- Measure the ground with rays that start **below** anything tall (1.2 m): a ray from 3 m landed on a stack of doors
  and stood a pot on top of them.
- Grow plants and tree crowns **away from walls** (a `facing` or `wall_y` rule), then check with `clash_report`.
- Stack things in layers of their exact height (the cardboard bundles: 0.103 m with the twine) so they rest on each
  other; the clash report lists resting contacts, which are fine.

**Looking at a diorama in the Editor: the Diorama Viewer (13 Nov 2026, Iteration 32).** In the Scene view a diorama
looked dark. Nothing was broken: the Scene view draws everything with the project's default renderer, which was the 2D
one until 21 Nov 2026, and that renderer gives 3D models no sun. *Since D71 (phase B0, §10.13) the default is
`RendererMain`, a Universal Renderer, so the Scene view should light the dioramas with their own Sun (⚠️ not looked at
yet); the viewer still works and stays useful for turning around a diorama.* In the game each diorama is drawn by its own camera, which
uses the diorama renderer and has its own Sun. Don't change the default renderer or add lights to brighten the Scene
view: the items and bins would be lit differently in the game.

- **Open it:** menu **Recreo → Diorama Viewer**. **Close it:** the same menu command again (a tick shows beside it
  while the window is open), or the window's tab.
- **Use it:** choose a diorama at the top left. Drag to turn, drag with the right or middle button to move, roll the
  wheel to zoom. **Game camera** goes back to the view the game uses; **Whole scene** steps back until everything
  fits; **Sun from settings** switches between the sun of `DioramaConfig` and a plain light from behind you (to look
  into dark corners).
- **How it works (`Editor/DioramaViewerWindow.cs`).** The window has a small scene of its own, made with Unity's
  `PreviewRenderUtility` (*new concept:* a hidden scene with a camera and lights that Editor windows use for
  previews; nothing in it is saved). It puts a copy of the diorama's FBX there, sets the camera to the diorama
  renderer and the light to the diorama's sun, and draws when you move. It changes no scene and no asset.
- **One trap, kept in a comment in the code:** URP only honours a camera's own renderer choice for *Game* cameras. A
  preview camera is drawn with the default renderer (the 2D one until D71), so the first try was as dark as the Scene
  view; the window sets its camera's type to Game.
- **Saving a diorama's picture as a PNG (14 Nov 2026):** Recreo → Tools → **Save diorama pictures (open scene)**
  (`Editor/DioramaPictureExport.cs`). It draws each switched-on diorama of the open scene once and writes its picture to
  `Screenshots/Dioramas/<rig name>.png` at the project root (outside Assets, ignored by Git), for UI mock-ups and the
  report's figures. Gameplay keeps only Level 1's rig on, so there it saves the campus; switch another rig on (without
  saving the scene) to save that one. The picture is the camera's own (fog, light, bloom), without the tilt-shift and
  colour softening the screen adds. *New concept, linear and sRGB colour:* the game does its lighting maths in
  "linear" numbers and the screen shows "sRGB" ones; the tool copies the picture into an sRGB texture before saving,
  otherwise the PNG would come out far too dark.
- **Not in the viewer:** bloom, the tilt-shift blur, the fog and the gentle motion (the game adds those on its own
  camera and picture), and a picture dropped into the kitchen's frame. For the exact game picture, look at
  `Art/RenderTextures/RT_Diorama_<Name>` or select the rig's `Camera`.

| Check | Status |
|---|---|
| The window opens from the menu and shows the campus lit, with the toon look | ✅ 13 Nov 2026 (window capture `it32_viewer.png`) |
| Turning, moving and zooming with the mouse; the other three dioramas; closing with the menu command | ⚠️ not tried by hand (they need a person at the mouse) |

**On the picture (`Art/Shaders/DioramaView.shader`).** Sharp in a horizontal band (Focus Centre 0.42 ± 0.2), blurred
more and more above and below it (up to 2 mip levels) for the miniature feel; then saturation 1.05, contrast 1.05,
brightness 0.97 and a light tint (4 %). These came from the developer's first look: softer values plus the menu's own
post-processing washed the scene out.

**Code.**
- `SceneryView` (View, Gameplay): `Show(levelNumber, sprite)` (called by `LevelFlowController.StartLevel`) switches on
  only that level's rig (`levelDioramas`, element 0 = Level 1) and asks it `ShowNow()`; other rigs and their pictures
  are switched off. If the level has no rig, or dioramas are off, it shows the photo and its tint instead.
- `DioramaRig` (View, `[ExecuteAlways]`):
  - In Play, `Update` reads `DioramaConfig.Current` (the preset for this device) and counts down real time. Every
    1 / Refresh Per Second it calls `RenderNow()` (`Camera.Render()` on the switched-off camera). It switches bloom
    (the Volume's own copy of the profile) and the Sun's shadows to the preset, and copies the tilt-shift and
    softening values onto its picture's material copy.
  - With dioramas off it hides its picture and shows its Fallback Only objects (the menu's `Ground` strip; in Gameplay
    the level photo and its tint).
  - `ShowNow()` (a level has just switched it on): applies on/off, preset and fog and draws at once, so the previous
    level's picture never flashes.
  - `ApplyLook` (since 10 Nov 2026) also handles `Photo_*` renderers: off without a Picture, on with one, with the
    picture and its crop in a property block.
  - In Edit Mode it draws once when the scene opens, and again whenever its texture has been released. Saving
    assets releases saved render textures: before this fix the menu went black and its bins disappeared until a
    reload. `ModelRig` got the same fix.
- `DioramaMotion` (View): `Sway_*` objects lean ±2.5° around their own origin, `Drift_*` clouds drift ±4 m very
  slowly, and the camera sways ±0.25°. It runs on game time and stands still with Reduce animations. The lists are
  filled by the tool, with no searching while the game runs. Since 10 Nov 2026, **Spinning** (`Spin_*`, the kitchen's
  fan) turns round the vertical axis at `DioramaConfig.FanSpeed` turns a second.
- **Recreo → Tools → Rebuild diorama rigs (open scene)** (`MenuLookTool.RebuildDioramaRigs`), for each diorama of the
  open scene whose FBX exists:
  - remaps the FBX's materials;
  - builds the rig, camera, Sun, Volume, render texture and post profile; the rig's camera copies the FBX camera
    named `DioramaCamera` (since 14 Nov 2026 the menu FBX also has four `DioramaCamera_*` shot cameras), and every
    camera inside the FBX is saved off;
  - in the main menu, wires the `Diorama` picture and makes `Ground` a fallback; in Gameplay, makes a
    `Scenery/Diorama_<Name>` picture per level (photo and tint as fallbacks), saves only Level 1's on, and fills
    `SceneryView.levelDioramas`; every picture gets an AspectRatioFitter (Envelope Parent, 16:9) so it never stretches;
  - sets each rig's diorama name (for its fog);
  - fills the rig's sway, drift and spinning lists from the object names, and switches shadow casting off on
    `Photo_*` panels;
  - removes Diorama3D from every other camera's culling mask;
  - saves the scene.
  Run it again after a new export from Blender.

**Why it was built this way (and what was found).**
- *Live, not a picture:* the developer chose a live scene, refreshed slowly, so it can move (sway, drift) and match the
  toon items; drawing it by hand keeps the cost of a picture.
- *Its own renderer:* bloom needs post-processing data on the renderer; changing `Renderer3D` would have touched every
  item and bin camera.
- *Lights:* URP gives a camera only the lights whose culling mask shares its layers. The diorama camera (Diorama3D) is
  lit by its Sun, and the item and bin cameras (Models3D) keep the key light. A first version swapped
  `RenderSettings.sun` while drawing; a test showed the picture was identical without it (pixel for pixel), and the
  swap was writing the Sun into the scene, so it was removed. The main menu leaves `RenderSettings.sun` empty, as
  before (a content test checks this).
- *The FBX camera:* Blender's camera arrives as a physical camera (27 mm lens, 36 mm sensor fitted to the width), so the
  tool works out the 16:9 vertical angle (about 41°) instead of copying the 3:2 one. Its clip planes arrive ×100
  (centimetres), so the tool sets 0.5 and 400 m.

**Limits.** The graphics cost on a phone and in a browser is not measured yet (the developer chose design first); the
level dioramas are heavier than the menu's (up to about 300k triangles, the developer asked for more detail), which
matters only on the 5 or 10 draws a second. No online assets are used: the Blender MCP's asset libraries are off, and
free stylised models are mostly low-poly. The HUD text sits over the busy tops of the scenes (trees, roofs); if it is
hard to read, a soft band behind the HUD is an option (ask first). The tilt-shift is a mip blur, softer than a true depth-of-field. The background moves
at 10 (or 5) steps a second, which suits gentle motion but would look choppy for fast motion (the kitchen is drawn twice as often for
its fan: Refresh Boost). Only the kitchen has a picture frame, and its picture is a developer setting, not a player's.

**Debugging.**
- *Only a dark blob, or nothing:* the camera's near plane (FBX clip ×100), or a shader without a DepthOnly pass. The
  renderer draws depth first and then colour only where it matches, so without DepthOnly only the ink pass showed.
- *A black or empty background in Edit Mode:* the texture was released; it redraws on the next Editor tick. Otherwise,
  run the tool again.
- *No glow:* Preview Light Preset is on, the platform preset has bloom off, the renderer has no post-processing data,
  or the material's Glow is 0.
- *The bins lit oddly:* check that every light's culling mask is only its own layer (Models3D or Diorama3D).
- *A level diorama is only its clear colour:* its camera's culling mask lost Diorama3D. The tool's last step strips
  that layer from other cameras and must skip the diorama's own, also when the rig is saved off
  (`GetComponentInParent<DioramaRig>(true)`: without `true` an inactive parent isn't found; this happened on 8 Nov).
- *"A polygon of Mesh ... is self-intersecting and has been discarded" on import (holes in the scene):* the FBX was
  exported without triangulation; export again with `dio_kit.export` (it triangulates). Old warnings stay in the
  console until it is cleared: look in `Editor.log` after the last "Start importing ... Diorama_<Name>.fbx" line.
- *The diorama shows the wrong view, or another camera also draws:* the FBX has several cameras; the rig must copy
  `DioramaCamera` and leave the shot cameras off. Run Rebuild diorama rigs again.
- *A flicker where two parts meet:* run `dio_kit.zfight_report()` in Blender on that diorama's file and move the parts it
  names a few millimetres apart; export again and rebuild the rigs.
- *The fan doesn't turn:* Fan Speed is 0, Reduce animations is on, or `DioramaMotion` → Spinning is empty (run
  Rebuild diorama rigs; the FBX must contain `Spin_CeilingFan` as its own object).
- *The dropped picture doesn't show:* the Kitchen look's Picture slot is empty, the rig has no `Photo_Picture` child
  (export and rebuild), or its material isn't `DIO_Photo`. *It looks stretched:* the panel's UVs don't cover 0 to 1,
  or the tiling was not applied (look at `DioramaRig.ApplyLook`).
- *A tree, post or broom floating or leaning on nothing; a floor buried:* run `dio_kit.checks()` on the file and read
  `ground_report`, `floor_report` and `lean_report`.
- *Something sunk into the ground, passing through something, or hanging in the air:* run `dio_kit.clash_report(names)`
  and `dio_kit.float_report()` on the file. Rebuild a sunk prop with `place_on_ground` instead of setting its
  location (see *Props* above).

**How to test.**
- Open MainMenu: the diorama shows in Edit Mode.
- Play: the lanterns glow, trees and lanterns sway, clouds drift.
- In Configuration → Visual Effects:
  - switch Dioramas off: the flat background and the Ground strip come back;
  - switch Preview Light Preset on: no bloom or shadows, half the refresh rate;
  - move Focus Centre and Blur, and watch the miniature effect change.
- Level 2 (Iteration 28): the ceiling fan turns; change Fan Speed in the Configuration window and it follows; switch Reduce
  animations on and it stops. Drop a wide and a tall image on the *Kitchen: the picture in the frame* box: each fills the frame without
  stretching; Zoom and Offset move the crop; Clear brings the landscape back.

| Check | Status |
|---|---|
| Shaders compile; the rig, texture, materials, renderer, layer and config are saved and wired | ✅ 8 Nov 2026 (`ContentTests`, readback) |
| The preset choice (Web/Android light, PC full) | ✅ 8 Nov 2026 (`DioramaConfigTests`) |
| Web And Android Use PC Look (removed 22 Dec 2026, D105) | — |
| The PC look on a real phone and in a browser (smooth or not) | ⚠️ not seen (no Web or Android build yet; the developer tests it) |
| The menu diorama in Edit Mode (with the bins on its pavement) and its texture picture | ✅ 8 Nov 2026 (screenshots) |
| Play: drawn every 0.1 s with the camera off; a lantern swayed 2.75° and a cloud moved 0.7 m in 1.5 s; bloom and hard shadows on the PC preset | ✅ 8 Nov 2026 (read back) |
| The developer's look at it; the light preset by eye; Web and Android frame time | ⚠️ |
| Level dioramas: built, each rendered in Unity (texture), and switched per level in Play (`SceneryView.Show(2/3)`) | ✅ 8 Nov 2026 (screenshots) |
| Fog values per diorama; Gameplay rigs, pictures and `levelDioramas` saved | ✅ 8 Nov 2026 (`DioramaConfigTests`, `ContentTests`) |
| A full play-through of Levels 2 and 3 with their dioramas; fog changed by eye in the Configuration window; the grass in motion | ⚠️ |
| The fan's default speed; the crop for a wide, a tall and a matching image; zoom and offset stay inside the image | ✅ 10 Nov 2026 (`DioramaConfigTests`) |
| Iteration 28 in Blender: `checks()` clean for the kitchen, the gotong-royong and the campus; each scene seen through its camera | ✅ 10 Nov 2026 (Blender) |
| The menu's older parts: many small gaps still listed by `float_report` (shop sills, shutters, awning rails, one car) | ⚠️ left as they were |
| Iteration 28 in Unity: the four FBX imported, rigs rebuilt (Kitchen: one spinning object, one picture panel), scenes saved, no console errors | ✅ 10 Nov 2026 (Edit Mode) |
| Iteration 28 in Play: the fan turning, the picture drop box and its crop, the rebuilt scenes behind the HUD | ⚠️ not seen (the developer tests it) |
| Refresh Boost: a new look is not boosted; the saved Kitchen is 2; never above 30 draws a second | ✅ 10 Nov 2026 (`DioramaConfigTests`) |
| Iteration 29 in Blender: the menu's `float_report`, `ground_report`, `lean_report`, `floor_report` empty; one look through its camera | ✅ 10 Nov 2026 (Blender) |
| Iteration 29 in Unity: the menu FBX imported (342,461 triangles), its rig rebuilt, MainMenu saved, no console errors | ✅ 10 Nov 2026 (Edit Mode) |
| Iteration 29 in Play: the menu's shophouses, the fan drawn twice as often, its cost on Web/Android | ⚠️ not seen |

### 5.30 The tutorial level and its practice room (D81, 1 Dec 2026, Iteration 59)

**Purpose.** A new player learns every mechanic once, one at a time, before the real levels: drag, read a name, a wrong
bin and the guide, the timer outline and the rescue tap, points, the skill check token, Freeze, a mystery item, a
full bin, and (since D89) a dirty and a contaminated bin. It is a **level of its own in the Gameplay scene**, played in a small practice room, on the real play field
(the same items, bins, HUD, Freeze, skill check and pause as a level). It ends at the room's door, which leads into the
walkable town (§10.14). ARCS: Confidence (C1 learning requirements, C2 success opportunities, C3 control), Satisfaction
(the achievement).

**When it runs.**
- The **first time Journey is pressed** on a device (`ITutorialProgressStore.Seen` is false): since D86 (3 Dec 2026)
  `MainMenuController` first opens the tutorial's **sky island**, a screen of the menu scene, behind a fade
  (`JourneyRoute.EnterSkyIsland(false, false)`; §5.32). Its tower door's Go inside calls
  `JourneyRoute.EnterTutorial(false, 2)` and loads Gameplay, so the practice room's steps go on from the island's two
  ("3 / 20"). With the dioramas switched off there is no island: `EnterTutorial(false)` and Gameplay at once, as before
  D86. Afterwards Journey opens the town as before.
- **How to Play → "Main Tutorial / Play the Tutorial"** (`HowToPlayView.tutorialButton`): since D86
  `EnterSkyIsland(true)` and the MainMenu scene, which opens the island at once (`TakeOpenSkyIsland`); Go inside
  then calls `EnterTutorial(true, 2)`.
- `GameplayInstaller` checks `route.InTutorial`: if true it builds `TutorialController` **instead of**
  `LevelFlowController` + `SortingController` (only one of them may handle drops); the shared pieces (HUD, presenter,
  Freeze, skill check, full bins, pause, score) are made as usual.
- **The door** (last lesson): `store.Mark(true)`, `TutorialCompleted` (→ achievement `tutorial_done`), then
  `route.ReturnToTown(0)` and the main menu, which opens the town at once. **Skip** (held for a second since D90,
  below; or pause → End Game):
  `store.Mark(false)`, no achievement, then the town, or back to How to Play when it was opened from there. Pause →
  Restart starts again at lesson 1.

**Hold to skip (D90, 6 Dec 2026, Iteration 71; the beta's F7).** At the beta (4 Dec) some testers pressed the old Skip
the moment they arrived on the sky island, without reading anything. It was a big kraft button, and in the first
lesson it was the only button in the bubble. The developer chose a hold, a place in the corner and a delay:
- *Hold, not tap.* Skip is now a small chip, "Hold to skip" ("Tahan untuk langkau", a Malay draft), with a ring.
  `HoldButtonView` fills the ring while a finger or the mouse button stays down on the chip. After `TutorialConfig` →
  Skip Hold Seconds (1 s) it raises `Held` once, and the controller leaves the tutorial as Skip always did. If the
  player lets go or slides off early, the ring drains back in 0.3 s, so a quick tap never skips. The counting is plain
  C# (`HoldProgress`), tested.
- *Hidden at first on the first Journey.* `TutorialSkipRule.Visible(fromHowToPlay, lessonsDone)` decides. From How to
  Play the chip shows at once, because the player chose to play the tutorial again. On the first Journey it appears,
  fading in over 0.4 s (at once with Reduce animations), when the first lesson is done: the island's "Walk around",
  or the practice room's lesson 1 when the dioramas are off. Once shown it stays, also after pause → Restart.
- *Where.* On the island, in the screen's top-left corner (32, −32). In the practice room, top left under the score
  chips (18, −140), because the score fills that corner. The bubble is anchored top left on both canvases (40, −210),
  so the chip and the bubble keep their distance on every screen shape (§2).
- *Look.* A dark ink box at 62 % (the Next button's `Px_Box` picture, tinted), a faint cream ring (`Px_Ring`, 30 %)
  with a cream fill and the skip icon, and cream text in the body font at 24 pt: about 300 × 52 px. The pointer shows
  the button cursor over it (D85).
- *Made by* Recreo → Tools → Tutorial → Rebuild Skip (open scene), which runs `TutorialTool.BuildSkip` on every
  tutorial overlay in the open scene. Build tutorial and Build sky island call it too. The chip is saved switched off
  as `SkipHold`; the old `Bubble/SkipButton` is deleted.

**The lessons are data** (`Data/Tutorial/`). `TutorialConfig` lists the `TutorialLesson` assets in order; each lesson
says:

| Field | Meaning |
|---|---|
| Mechanic | which `TutorialMechanic` it teaches (ContentTests: every mechanic needs a lesson) |
| Title / Body / Retry Key | string-table keys of the bubble (Retry: shown when the lesson starts again) |
| Add Bins | bins that arrive at the start (they pop up; the others slide aside, `BinRowMotion`) |
| Items, Item Seconds | the items that appear (in order) and how long each lasts; 0 = no countdown |
| Mystery, Offer Token, Charge Freeze, Fills Bin (+ Fill Bin), Soil Steps (+ Soil Bin), Opens Door, Slow Missed Flight | the extra the lesson sets up (Soil Steps, D89: that bin starts with this many steps of dirt, out of `TutorialConfig` → Contaminate After, 3) |
| Goal, Goal Count, Clear Field | what ends it (`Continue` = Next button, `SortCorrect`, `WrongDrop`, `Missed`, `Rescued`, `SkillCheckDone`, `FreezeUsed`, `BinEmptied`, `BinContaminated`, `BinCleaned`, `Door`), how often, and whether its items must also be gone |
| Max Tries | how many times it starts again when its items are gone before the goal; after that it is **passed**, so nobody gets stuck (0 = no limit) |
| Pointer (+ Point Bin) | what the hand points at: an item, a drag from the item to a bin, a bin, the score, Freeze, the token, the door |

The 14 lessons (12 until D89 added two on 3 Dec 2026; made by Recreo → Tools → Tutorial → Build tutorial, from the table in `TutorialTool.Lessons()`; running
it again resets them, so edit the table there or the assets afterwards):

| # | Asset | Teaches | Bins | Items | Goal |
|---|---|---|---|---|---|
| 1 | `Lesson_01_Drag` | drag into a bin | + Paper | newspaper | sort it (hand shows the drag) |
| 2 | `Lesson_02_ItemName` | point or tap for the name | + Plastic & Metal | drink can | sort it |
| 3 | `Lesson_03_WrongBin` | a wrong drop | + Glass | glass bottle | drop it in a wrong bin (2 tries) |
| 4 | `Lesson_04_Guide` | the guide and the green glow | | (the bottle) | sort it |
| 5 | `Lesson_05_Outline` | the timer outline, the rescue tap | | magazine, 6 s | rescue it (slow motion while it flies; 3 tries) |
| 6 | `Lesson_06_Rescue` | a rescued item's half points | | (the magazine) | sort it |
| 7 | `Lesson_07_Scoring` | points, time bonus, stars | | | Next |
| 8 | `Lesson_08_SkillCheck` | the skill check token | + General Waste | | finish a check (the token comes back) |
| 9 | `Lesson_09_Freeze` | Freeze | | banana peel, cereal box, 9 s | press Freeze, then sort both (3 tries) |
| 10 | `Lesson_10_Mystery` | a mystery item | | jam jar (mystery) | sort it |
| 11 | `Lesson_11_FullBin` | a full bin | (Paper made full) | envelope | empty the bin, then sort the envelope |
| 12 | `Lesson_12_DirtyBin` | a dirty bin (D89) | (Paper soiled 2 of 3) | drink can | drop the can in the Paper bin on purpose: it becomes contaminated (another bin: the retry text) |
| 13 | `Lesson_13_CleanBin` | cleaning a contaminated bin (D89) | (Paper contaminated, 3 of 3) | (the can) | hold the Paper bin and hit the check, then sort the can into Plastic & Metal (Clear Field; the cleaned batch's points come off the practice score) |
| 14 | `Lesson_14_Finish` | the door to the town | | | tap the door (was lesson 12; moved with `AssetDatabase.MoveAsset`, so its GUID and the config's reference are kept) |

**How a lesson runs** (`TutorialController.StartLesson`): `TutorialLessonStarted` is published; arriving bins pop up;
the bubble shows the title, text and "3 / 14" (Next only for `Continue`); the extras are set up (`freeze.Grant()`,
`binFill.FillUp(bin, capacity)`, `binFill.Soil(bin, steps, limit)` (D89), `skill.Offer(seconds)`, `room.OpenDoor`); the lesson's items are queued for the field
(a lesson without items keeps the ones already out, or brings back the last ones if none is left); the hand points.
Then the player's actions are **reported** (`Report(goal)`): sorts and wrong drops from the presenter's `Dropped`,
misses and rescues from `Missed` and the rescue tap, the skill check's `Completed`, and `FreezeUsed` / `BinEmptied` / `BinContaminated`
from the EventBus, and a clean from `BinFillController.Cleaned` (D89). When `TutorialLessonSequence.CanAdvance` (goal met, and with Clear Field no item left) the next
lesson starts after `NextLessonDelaySeconds`. When the lesson's items are all gone and the goal isn't met,
`CheckItemsGone` asks `Retry()`: show the retry text and the items again, or pass the lesson.

**Scripts** (`Scripts/Features/Tutorial/`):

| Script | Layer | Job |
|---|---|---|
| `Data/TutorialLesson.cs` (with the enums `TutorialMechanic`, `TutorialGoal`, `TutorialPointer`) | Data | one lesson (table above) |
| `Data/TutorialConfig.cs` | Data | the lessons in order; HUD keys; Spawn Delay, Next Lesson Delay, Bin Arrive Seconds, Slow Motion Scale (0.35), Token Seconds (30), Full Bin Capacity (4), Door Open Seconds and Degrees; Skip Hold Seconds (1 s, D90) |
| `Model/TutorialStep.cs`, `Model/TutorialLessonSequence.cs` ⭐ | Model | which lesson, how much of its goal, retries; plain C#, tested |
| `Model/TutorialScoring.cs` | Model | a level's points (`ScoringConfig`): +10 / +5 / +2, half for a rescued item, the mystery bonus, the skill multiplier; a wrong drop always asks for the guide; the score is never saved |
| `Model/TutorialSkipRule.cs` | Model | when Skip shows (D90): at once from How to Play; on the first Journey once the first lesson is done. Plain C#, tested |
| `Model/TutorialProgressStore.cs` | Model | `ITutorialProgressStore` / `PlayerPrefsTutorialProgressStore`: `Seen`, `Finished`, `Mark(finished)`, `ResetAll` (Reset progress) |
| `TutorialEvents.cs` | Event | `TutorialCompleted`, `TutorialLessonStarted(index)` |
| `Controller/TutorialController.cs` ⭐ | Controller | everything above; `Begin`, `Tick` (game time), `Restart`, `End` |
| `View/TutorialOverlayView.cs` | View | the bubble, the hold-to-skip chip (D90: `SkipHeld`, `SetSkipVisible`, `SetSkipHoldSeconds`), Next, the hand and the door button (below) |
| `View/PracticeRoomView.cs` | View | the door: `CloseDoor`, `OpenDoor(seconds, degrees)` (draws the room every frame while it swings), `TryDoorwayRect` (the doorway on screen) |
| `Features/Gameplay/View/BinRowMotion.cs` | View | bins arriving: `ShowOnly`, `Arrive` (PrimeTween; the row's layout off while they move) |
| `Features/Common/HoldButtonView.cs` | View | (D90) a button that acts only when held: fills its ring, raises `Held` once, fades in when shown; can be reused for other holds |
| `Features/Common/HoldProgress.cs` | Model | (D90) the hold's progress from 0 to 1, with the drain; plain C#, tested |
| `Editor/TutorialTool.cs` | Editor | its menu commands; since D90 also Rebuild Skip (open scene), `BuildSkip` |

**Scene objects and Inspector references** (all saved; made by the tool):
- `GameplayCanvas/Tutorial` (**saved switched off**; `TutorialOverlayView`), above `PlayArea`, under the 3-2-1 and the
  panels: `Bubble` (a copy of the hint banner's paper card, anchored top left at (40, −210) since D90; `Title`, `Body`,
  `Step`, `NextButton` green with `LocalizedText`; its kraft `SkipButton` was deleted by D90), `SkipHold` (D90, saved
  off, top left at (18, −140): `HoldButtonView`, `CanvasGroup`, `HorizontalLayoutGroup`, `ContentSizeFitter`; children
  `Ring` with `Fill` (Image Filled, Radial 360, from the top, clockwise) and `Icon`, and `Label` with `LocalizedText`
  `tutorial.skip`), `TapRing` (`Px_TapRing`, 72 px) and `Cursor` (`Px_Cursor`, 96 px;
  both raycast off, so they never block a drag; Fingertip −27, 37.5: the arrow's tip; designed in Figma, Iteration 60), `DoorButton` (an invisible Image + Button laid over the doorway; child `Sign`, a kraft chip
  "Ke Bandar"). Slots: bubble, title/body/step labels, Next, Skip Hold (D90; on `HoldButtonView`: fill = `Ring/Fill`, group =
  its CanvasGroup), hand, fingertip, bob, drag seconds, door button,
  door label.
- `Dioramas/Diorama_Practice` (a `DioramaRig` like the levels', made by Rebuild diorama rigs from
  `Art/Models/Dioramas/Diorama_Practice.fbx`, saved switched off) with `PracticeRoomView` (rig, `Hinge_Door`,
  `Mark_Doorway`'s renderer, Swing Sign −1 = into the room); its picture `GameplayCanvas/Scenery/Diorama_Practice`.
  `SceneryView.practiceDiorama` points at it; `ShowPractice()` switches the level rigs off.
- `PlayArea/Bins` → `BinRowMotion` (its `HorizontalLayoutGroup`). `HUD` → `HudView.timerChip` (hidden with the timer).
- `GameplayInstaller` → Tutorial (the config), Tutorial Overlay, Practice Room, Bin Row.
- How to Play: `HowToPlayCanvas/TutorialButton` → `HowToPlayView.tutorialButton`.

**What the tutorial does not do (on purpose):** no clock (the timer is hidden), no 3-2-1, no results, no personal
best, no leaderboard, no rank title. Its `ItemSorted` / `ItemMissed` carry **`Practice = true`**: `GameAudio` plays
their sounds, `AchievementTracker` and `RecyclingGuideTracker` ignore them. It publishes no `PlayStarted`. The rescue
lesson sets `Time.timeScale` to 0.35 while the missed item flies and back to 1 when it is rescued or lands.

**The practice room** (Blender, `BlenderSource/Dioramas/build_practice_room.py` → `Diorama_Practice.blend`): run
`build()`, then import the two Poly Haven models (Blender MCP `import_asset`, polyhaven, models, 1k:
`painted_wooden_cabinet`, `painted_wooden_shelves`), then `place_imported([...names], id)` for each (joins, cuts into a
finer grid, bakes the texture into the `Col` vertex colours, stands it against the wall), `dress_shelves()`, then
`practice_cabinet_paint.py` (2 Dec 2026: the cabinet's baked chipped-paint texture read as a patchy white in the game, so
each part gets one clean colour: off-white paint #DED7C7 on the body, drawers and doors, dark wood #422C1E on the top,
dark metal on the pulls, knob and hinges, and a dark wood #5C4634 on the hidden faces inside, found by a ray from each
face along its normal), save, and `dio.export('Practice')`. Then in Unity: Recreo → Tools → Tutorial → Build tutorial. The door must stay `Hinge_Door`
(origin on the hinge) and the frame `Mark_Doorway`; `dio_kit.export` keeps both as their own objects.

**Edit or add a lesson.** Change the row in `TutorialTool.Lessons()` (and its text in `Strings()`), then run Build
tutorial; or edit the lesson asset in the Inspector (the tool would overwrite it on its next run). A **new mechanic**:
add a `TutorialMechanic` value, a lesson, its text in both tables; if its goal is new, add a `TutorialGoal` value and
one `Report(...)` call where the event happens. ContentTests checks every mechanic has a lesson, every lesson's text
exists in both languages and every item's bin has arrived by its lesson.

**Debugging.**
- *The tutorial never opens from Journey:* `tutorial.seen` is set (Settings → Reset progress, or delete the key);
  `MainMenuInstaller` found no `ITutorialProgressStore` (is `SystemsInstaller` on the Systems prefab?).
- *Gameplay starts Level 1 instead:* `GameplayInstaller` has an empty Tutorial, Tutorial Overlay or Bin Row slot (the
  Console lists empty slots); run Build tutorial.
- *A lesson never ends:* check its Goal and that the event reaches `Report` (e.g. Freeze: the button must be visible,
  which needs Charge Freeze); with Clear Field it also waits for its items.
- *The hand points at nothing:* the target isn't there yet (an item that hasn't appeared, the token not offered).
- *The door button is in the wrong place:* the room's camera or picture changed; `TryDoorwayRect` recomputes it at the
  last lesson; with dioramas off it uses the saved place.
- *Bins jump instead of sliding:* Reduce animations is on (by design), or PrimeTween is missing (compile errors).
- *Skip never appears (D90):* on a first Journey it waits until the first lesson is done (by design). Otherwise
  `TutorialOverlayView` → Skip Hold is empty or `SkipHold` is missing: open the scene (Gameplay, and MainMenu for the
  island) and run Recreo → Tools → Tutorial → Rebuild Skip (open scene).
- *The ring fills but nothing happens:* the controller listens to `SkipHeld`; look in the console for an exception.
- *The ring fills too fast or too slowly:* `TutorialConfig` → Skip Hold Seconds (the controllers set the chip's time
  from it).

**How to test.** Reset progress (or delete `tutorial.seen`), Play from MainMenu → Play → Journey: every lesson in
order, both languages, Skip (D90: hidden until the first lesson is done, a quick tap does nothing, a 1 s hold skips),
pause → Restart (Skip stays) and End Game, How to Play → Play the Tutorial → Skip, shown at once (back to How to
Play), the door → the town and the achievement toast. Unit tests: `TutorialTests` (18) and the tutorial's content
checks (since D90 also `Tutorial_SkipIsHoldToSkip_SavedInBothOverlays`).
**Status:** lessons 1–5 and the door ✅ seen in Play (Iteration 59, from code with real drags); Skip from How to Play ✅ (the old
button, before D90); ⚠️ lessons 6–11 not yet played through, the slow motion not seen, ⚠️ not on a phone, ⚠️ Malay not
reviewed. **D90's hold-to-skip** (6 Dec): 🧪 417/417 Edit Mode tests, seen in Edit Mode only
(`Screenshot/F7_HoldToSkip_PracticeRoom_EditMode.png`, the ring shown at 60 %); ✅ tested by the developer in the game
on 6 Dec ("I tested it, it's good"; not item by item); ⚠️ a phone and the Malay text not confirmed.

**Limitations.** Pausing during the slow motion resumes at normal speed. A passed lesson lets a player finish without
doing every step. The hand is a placeholder. With dioramas off there is no room (plain background) and the door button
keeps its saved place. On a first Journey Skip can't be used during the first lesson (on purpose, D90), and a hold
takes a second, which a player who wants to leave at once may find slow.

### 5.31 Batch contamination and the collection report (D89, 3 Dec 2026, Iteration 67)

**Purpose.** A wrong sort now has a lasting, visible consequence, the one the game teaches about: in real recycling a
contaminated batch is sent to landfill. The supervisor suggested contamination; the developer set the rules (3 Dec
2026). ARCS: **Relevance** (a real consequence), **Confidence** (the dirt builds up one visible step at a time, so the
player can see the risk and stop it; the report then shows each mistake with its right bin), a little **Satisfaction**
(a fair loss: the bin's own batch, shown as "−N"). Levels 2 and 3 only: **off in Level 1** (a warm-up) and **not in
Challenge** "for now".

**Rules (as built).**
- Each bin keeps its own count. Every **wrong item dropped on a bin** makes *that* bin one step dirtier: the 3D bin is
  tinted a little more towards a grime colour (on top of the full-bin models, section 5.28). Items that run out and
  fly into their bin don't count, and neither does a correct sort.
- At **Contaminate After** wrong sorts on one bin (`LevelData`; Level 1 **0** = off, Level 2 **3**, Level 3 **3**) the
  bin is **contaminated**: it reaches the full grime tint (Max Grime), glows a steady murky olive, and its tag reads
  "Tercemar! / Tahan untuk bersihkan" ("Contaminated! / Hold to clean", two lines). It plays the Bin Contaminated
  sound.
- A contaminated bin **refuses drops** until it is cleaned: the item glides back with "Tercemar!" over the bin. The
  drop isn't judged: no attempt, no penalty, no change to the streak, the Freeze meter or the dirt. Only that bin is
  blocked.
- **Cleaning** is the full bin's hold (Empty Hold Seconds, 0.5 s) and **one skill check round**, titled "Bersihkan
  tong!" ("Clean the bin!"), with the game paused. **Hit:** the bin is clean (no grime, no glow) and empty, "Tong
  dibersihkan. Isinya ke tapak pelupusan." ("Bin cleaned. Its contents went to landfill."), and its **batch is lost**:
  "−N" in red over the bin and N points off the score (never below 0). **Miss:** it stays contaminated ("Masih
  tercemar. Tahan sekali lagi"); hold it again.
- **The batch** is what was sorted into the bin since it was last emptied or cleaned: its items and the points each
  correct sort earned there (with any mystery bonus or multiplier). **Emptying a full bin** (section 5.28) sends the
  batch to recycling: its points are safe from then on, but **the dirt stays** (only cleaning removes it). There is no
  early clean of a dirty, not-yet-contaminated bin.
- **Contaminated wins over full:** a bin that is both shows the contaminated tag, and one hold cleans and empties it.
- **At the level's end** (the last item sorted or missed, or End Game) a bin still contaminated loses its batch as if
  it had been cleaned, and counts in the verdict (so leaving a bin dirty never keeps its points; a choice made while
  building it, Iteration 67). A new level starts with every bin clean and empty.
- **The Results** show a collection report (section 5.12): the verdict on the bins and the list of mistakes.

**Execution flow.**
1. `SortingController.Begin` → `binFill.Begin(level.Data.BinCapacity, level.Data.ContaminateAfter)`: every bin gets a
   fresh `BinFill` and a fresh `BinContaminationState(limit)`.
2. A drop → `SortingController.OnDropped`: first `binFill.IsContaminated(bin)` → `presenter.Refuse(…, "Tercemar!")`
   and stop; then the full-bin check; then `LevelModel.Sort`.
3. A correct sort → `binFill.Add(bin, points)`: one more item in the bin's fill and its batch.
4. A wrong sort → `presenter.Reject(…)` (the item goes home, the guide if due), then `binFill.AddWrong(bin)`:
   `BinContaminationState.AddWrong()` adds a step; `BinView.ShowContamination` redraws the tint, glow and tag; when it
   became contaminated, `BinContaminated` is published (the sound). `LevelModel` adds the item to `Mistakes`.
5. The player holds the bin → `BinView.HoldCompleted` → `BinFillController.OnHoldCompleted`: contaminated → a cleaning
   check (`cleaning = true`), else full → an emptying check; time stops; the panel opens with the title.
6. A hit → `OnCompleted`: `state.Clean()` returns a `BatchLoss`; the bin is redrawn, bounces and shows "−N";
   `BinCleaned` is published (the sound) and the C# event `Cleaned(category, loss)` → `SortingController.OnBinCleaned`
   → `LevelModel.ForfeitBatch(loss)`. (An emptying hit calls `state.BankBatch()` instead.)
7. The level ends → `SortingController.CheckDone` (or `EndEarly`) → `ForfeitContaminated()`:
   `binFill.TakeContaminatedBatches()` → `ForfeitBatch` for each, then `binFill.Reset()`.
8. `LevelResult.Create` copies `ContaminatedBins`, `ItemsLost`, `PointsLost` and whether it was on;
   `LevelFlowController.AddReport` writes the verdict and the rows; `ResultsView.ShowReport` shows them.

**Scripts.**
- `BinContaminationState` (Model, plain C#, `Gameplay/Model/BinContaminationState.cs`, new): one per bin. `Limit`
  (0 = off), `WrongSorts`, `IsContaminated` (`Limit > 0 && WrongSorts >= Limit`), `Dirt` (0 to 1, for the tint),
  `BatchItems`, `BatchPoints`; `AddWrong()` (true on the sort that contaminates it; nothing when off or already
  contaminated), `AddToBatch(points)`, `BankBatch()`, `Clean()` → `BatchLoss`, `Soil(steps, limit)` (the tutorial),
  `Reset(limit)`. `BatchLoss` is a `readonly struct` with `Items` and `Points`.
- `BinFillController` (section 5.28): a second dictionary, `dirt`, of `BinContaminationState` per category.
  `Begin(capacity, contaminateAfter = 0)`; `IsContaminated(category)`; `AddWrong(category)`; `Add(category, points)`
  (the batch); `Soil(category, steps, limit)`; `TakeContaminatedBatches()`; the C# event `Cleaned`; `Reset()` also
  cleans every bin. `Show(bin)` draws both the contamination and the fill.
- `SortingController`: the refusal, `AddWrong`, the batch's points, `OnBinCleaned`, `ForfeitContaminated` (above).
  `ChallengeController` calls `binFill.Begin(config.BinCapacity)` with no limit and never `AddWrong`, so Challenge is
  unchanged.
- `LevelModel`: `ForfeitBatch(BatchLoss)` (points off, never below 0; counts `ContaminatedBins`, `ItemsLost`,
  `PointsLost`; an empty batch still counts the bin) and `Mistakes` (each item once, in order; wrong drops and real
  misses). `LevelResult`: `ContaminationOn`, `ContaminatedBins`, `ItemsLost`, `PointsLost`.
- `BinView.ShowContamination(dirt, contaminated, tagText, look)`: keeps the dirt and redraws: the 3D bin's colour is
  the fill's tint (section 5.28) times `Color.Lerp(white, GrimeColor, dirt × MaxGrime)`; `glow.SetContaminated`; the
  one tag (`FullTag`): contaminated wins over full. The hold works on a contaminated bin. `ShowFeedback(text,
  BinFeedback.Lost)`: the "−N" in the wrong colour, without the shake or the red flash.
- `ModelGlowView.SetContaminated(on)`: a steady glow (Contaminated Glow Color at Glow Strength × Contaminated Glow
  Strength) whenever nothing stronger shows: the red flash of a wrong drop and the hint's green win over it.
- `LevelFlowController.AddReport` and `ResultsView.ShowReport` (section 5.12).
- `GameAudio`: `BinContaminated` → Bin Contaminated, `BinCleaned` → Bin Cleaned.
- Tutorial (section 5.30): `TutorialMechanic.Contamination`; `TutorialGoal.BinContaminated`, `BinCleaned`;
  `TutorialLesson` → Soil Steps, Soil Bin; `TutorialConfig` → Contaminate After (3); `TutorialController` soils the
  lesson's bin, refuses drops on a contaminated bin, calls `AddWrong` on a wrong drop (only a soiled bin has a
  limit, so only it gets dirtier), and on `Cleaned` calls `TutorialScoring.Forfeit(points)`.
- `ContaminationTool` (Editor, `Editor/ContaminationTool.cs`, new): **Recreo → Tools → Contamination → Build (data,
  text, results card)**. Sets the three levels (0/3/3), fills the two sound slots only if they are empty, writes the
  strings in both tables, makes `UI_Bin`'s tag 360 × 100 at y 275, rebuilds `UI_ResultsPanel` → `Card/Report` and
  wires `ResultsView`, runs `TutorialTool.BuildLessons()`. Running it again rebuilds the report column and the
  lessons (hand changes to them are lost).
- Text keys (`TextKeys`): `bin.contaminatedTag`, `bin.cleanTitle`, `bin.cleaned`, `bin.stillContaminated`,
  `feedback.binContaminated`, `feedback.batchLost`, `results.reportTitle`, `results.verdictClean`, `results.verdictOne`,
  `results.verdictMany`, `results.verdictNoLoss`, `results.mistakesTitle`, `results.mistakeRow`, `results.mistakesMore`,
  `results.noMistakes`; the tutorial's `tutorial.dirtyBin.*` and `tutorial.cleanBin.*`; How to Play's `howto.steps`
  gained step 5. Malay drafts for the developer to review.

**Events.** `BinContaminated` (category) and `BinCleaned` (category, items, points), both from `BinFillController`
(section 3.3). The score change goes through the C# event `BinFillController.Cleaned`, not the EventBus, because the
mode that owns the score (the level or the tutorial) must take the points off, not any listener.

**Required objects and Inspector values.**
- `UI_Bin.prefab`: `FullTag` (TMP, 360 × 100 at (0, 275), saved off) shows both tags; **Glow** (`ModelGlowView`) on
  the bin. No new slot on `BinView`.
- `UI_ResultsPanel.prefab` → `Card/Report` (saved **inactive**): `TitlePlate`, `Verdict`, `MistakesPanel` →
  `MistakesTitle`, `Row_1` … `Row_6` (one line each, no wrap, auto-size 32 → 20.5 pt in Patrick Hand since D96; was
  Archivo 28 → 18 pt), `More` (at Row_6's place). A row reads "item: bin" (`results.mistakeRow` = "{0}: {1}" since D96,
  13 Dec 2026; it was "{0} → {1}", but Patrick Hand has no arrow).
  `ResultsView` → *Collection report (D89)*: **Card** (`Card`), **Card Shift** (−282), **Report Column**
  (`Card/Report`), **Verdict Label**, **Mistake Rows** (the six rows), **More Mistakes Label**.
- `LevelData` (each level, Configuration → Levels): **Contaminate After** (0–10; 0 = off).
- `PlayFieldConfig` → *Bin contamination (D89)* (Configuration → Items & 3D): **Grime Color** (0.42, 0.38, 0.20), **Max
  Grime** 0.6, **Contaminated Glow Color** (0.55, 0.60, 0.12), **Contaminated Glow Strength** 0.8. The hold and the
  check's sweep and zone are the full bins' (*Full bins (D64)*).
- `AudioConfig` → **Bin Contaminated** (`lowDown.ogg`), **Bin Cleaned** (`maximize_004.ogg`): placeholders reused from
  other events (`ASSET_TRACKER.md` AU-06).
- `TutorialConfig` → **Contaminate After** (3); `Lesson_12_DirtyBin` (Soil Steps 2), `Lesson_13_CleanBin` (Soil Steps 3).
- No scene object, tag, layer or Animator parameter is new.

**Design decisions and limits.**
- The supervisor's version contaminated a bin with **one** dirty item; the developer's rule counts **3 wrong sorts on
  one bin**, so a single slip is a warning, not a loss (`REPORT_CHANGES.md` §10.9).
- A refused drop costs nothing, as with a full bin. The points lost are only the bin's batch, never the player's whole
  score, and the score never goes below 0.
- Dirt is per bin and never fades by itself: a player who keeps dropping wrong items on one bin will lose that bin's
  batch; spreading mistakes over bins delays it (3 per bin). With 3 and the levels' item counts, a careless Level 3
  can contaminate more than one bin.
- The tint is the only "dirtier" sign before contamination (no number), and the glow is subtle against the bins' own
  colours: tune Max Grime and the glow in the Configuration window if testers miss it.
- The hold needs a pointer on the bin (no keyboard clean), as for full bins.
- The mistakes list holds wrong drops and items that ran out; End Game's unsorted items are counted as missed but not
  listed. A long list scrolls (D128).
- Failure cases: `ContentTests` fails if one of `ResultsView`'s report slots is empty; if a level's Contaminate After is 0 nothing gets dirty.

**How to test.** Level 2 (Configuration → Levels → Level 2 → Contaminate After 3): drop a wrong item on one bin three times
→ each time a little more grime; the third time the glow, the tag and the sound; drop any item on it → it comes back
with "Tercemar!", nothing else changes; sort a few items correctly into *another* bin, then hold the contaminated bin →
the check; miss → still contaminated; hold and hit → clean, empty, "−N" (the points of what it held) and the score
lower by that. Fill a bin to full, empty it, then contaminate it → it holds nothing, so "no points were lost". Leave a
bin contaminated and press End Game → its batch counts in the verdict. Results: the verdict, the mistakes in order with
their pictures, scrolling past four; Level 1: mistakes only; Challenge: no report, the card in the middle. Tutorial:
How to Play → Play the Tutorial, lessons 12 and 13. In Malay too.

**Debugging.**
- Nothing gets dirty: the level's Contaminate After is 0, or the drop is a correct one (only wrong sorts count), or
  you are in Challenge or Level 1.
- The bin doesn't look dirtier: Max Grime is 0, or the toon style hides the tint (the tint multiplies the model's
  colour); look at `BinContaminationState.WrongSorts` in the debugger.
- No glow: Contaminated Glow Strength or Glow Strength is 0, or a red flash or the hint's glow is showing (they win).
- The hold does nothing: the bin is neither contaminated nor full, the game is paused, or another check is open.
- The points don't come off: `SortingController` isn't subscribed to `BinFillController.Cleaned` (the installer), or
  the batch was empty (emptied before it was contaminated).
- No report on the Results: `ResultsView` → Report Column is empty (run Recreo → Tools → Contamination → Build), or it
  is Challenge (no report by design).
- A row reads "item: bin" without colour: the label's Rich Text is off.

| Check | Status |
|---|---|
| Dirt steps, contamination at the limit, limit 0 off, cleaning loses the batch, emptying banks it and keeps the dirt, `Soil`, `Reset` | ✅ 3 Dec 2026 (`BinContaminationTests`) |
| `ForfeitBatch` (points off, never below 0, counts), the mistakes list, the result's numbers | ✅ 3 Dec 2026 (`BinContaminationTests`) |
| Levels 0/3/3, the look values, the sounds, the report slots and column saved inactive, the keys in both tables, How to Play's step 5, lessons 12–13 | ✅ 3 Dec 2026 (`ContentTests`) |
| Level 2 in Play (drops through `BinView.OnDrop`, the hold's completion called from code): a step of grime per wrong sort, contaminated at the third (tag on two lines, glow), a drop refused; a clean with a hit, the score −10 | ✅ 3 Dec 2026 |
| End Game with a bin still contaminated: its batch forfeited and counted | ✅ 3 Dec 2026 |
| The report: "1 bin contaminated. Items sent to landfill: 1 (−10 points).", the mistakes with coloured bin names, "+7 more" | ✅ 3 Dec 2026 (English) |
| The tutorial's lessons 12 → 13 → 14 (the can contaminates the Paper bin, the clean, the can sorted, the door) | ✅ 3 Dec 2026 |
| The "no points lost" verdict on screen; the forfeit when time runs out; the "−N" over the bin (seen through the score) | ⚠️ not seen |
| Challenge's results unchanged (in code: no report, the card centred); Level 1's report (mistakes only) | ⚠️ not seen |
| The sounds by ear; the Malay text on screen; a real mouse hold and drag; a phone | ⚠️ |

---

### 5.32 The tutorial's sky island (D86, 3–4 Dec 2026, Iteration 69)

**Purpose.** The tutorial starts outside, on a small walkable sky island, before the practice room (§5.30). It
teaches the two things the walkable town (§10.14) asks for and the practice room can't: **walking by tapping the
ground** and **a place's card with its Enter button**. The developer's brief (3 Dec 2026): "Let's make a fantasy looking
corridor, player walk on a stone bridge, a sky island. So player feel relaxed. Textured and asset can be imported."
ARCS: Confidence (C1, C2: one easy thing per lesson, with a pointer), Attention (A1, A2: a living new place, a door
that invites the player in), Confidence C3 (Skip, held for a second once the first lesson is done, D90; Reduce animations
steadies the camera).

**What the player sees.** Two floating islands at golden hour, joined by a stone arch bridge with lanterns; on the
far island a small stone tower with a red slate roof, a sign ("Practice Tower"), pots and a crate by its door; on the
near one a pond in a ring of mossy rocks, trees, ferns and flowers, a bench, worn trails. Floating rocks bob, clouds
drift, the water ripples, the plants sway, the wind blows, and the camera moves a little as if held by hand.

**Execution flow.**
1. *The way in.* The first Journey on a device: `MainMenuController` calls `route.EnterSkyIsland(false, false)` and
   `scenes.FadeThrough(() => screens.ShowNow(MenuScreen.SkyIsland))` (a fade to black, the switch, a fade back; the
   camera cuts instead of flying). How to Play → Play the Tutorial: `route.EnterSkyIsland(true)` and the MainMenu
   scene loads; `MainMenuController` reads `route.TakeOpenSkyIsland()` once and opens the island at once. With the
   dioramas switched off (no island) both go straight to the practice room as before.
2. *The screen opens.* `MenuScreens` switches `Screen_SkyIsland` on, so `SkyIslandInstaller.OnEnable` runs: it checks
   its references (`References.AllAssigned`), gets the services, sets the shot (`ApplyCamera`: field of view, the follow
   offset (0, 7.5, −9.5) and the fixed look towards the aim (0, 0.6, 2.2), damping 0.6, then `HandheldCamera.Apply`),
   calls `island.Enter` (the island's own sun on and the town's off, the door shut, the wind fading in over 1.5 s to
   0.55 × the sound effects volume) and builds `SkyIslandController`, then `Open()`: the player at `StartPoint` facing
   `TapHere`, the card and path hidden, lesson 1 shown.
3. *Each frame* (`SkyIslandInstaller.Update`, only once the canvas is interactable): the wind follows the slider, then
   `controller.Tick(unscaled time)`. A press that is not over the interface (`EventSystem.RaycastAll`) is raycast
   against the tap mask (Diorama3D: the ground's and the door's triggers). The door in the door lesson walks the
   player to `DoorStand` (or opens the card at once when already there); anything else walks to the hit point (the
   door outside its lesson walks to its stand too). `TownPlayerView.WalkTo` samples the NavMesh and raises
   `WalkStarted`.
4. *Lesson 1, "Walk around"* (`Lesson_I1_Walk`, goal Walked × 2, pointer Floor). On `WalkStarted` the controller plays a
   click ripple at the destination, publishes `TownWalkStarted` (→ `GameAudio`'s tap sound, as in the town) and reports
   Walked. After the second walk the lesson ends and the next starts `NextLessonDelaySeconds` later.
5. *Lesson 2, "Into the tower"* (`Lesson_I2_Door`, goal Door, pointer Door). The green path (`TownPathView`) runs from
   the player to `DoorStand`; the pointer taps the doorway. When the player arrives after a door tap, `OnArrived` opens
   the card (a copy of the town's spot card: "Practice Tower", its text, Go inside). Close hides it again; a tap on the
   island also closes it.
6. *Go inside* (`OnEnter`): Door is reported, the pointer and path hide, the player stops, `island.OpenDoor(0.9 s)`
   swings `Hinge_Door` 95° into the tower (at once with Reduce animations); then `GoInside` calls
   `route.EnterTutorial(FromHowToPlay, 2)` and loads Gameplay, where the practice room shows "3 / 20".
7. *Skip* (`OnSkip`, on the overlay's `SkipHeld`. Since D90 it is a chip in the screen's top-left corner, hidden in
   lesson 1 on a first Journey, that acts after a 1 s hold; §5.30): from How to Play, back to How to Play; from the first Journey, `store.Mark(false)` (the tutorial
   counts as seen, no achievement, as a Skip in the practice room) and the walkable town through a fade.
8. *The screen closes* (`OnDisable`): the controller is disposed (all its event handlers removed, the cursor's hover
   cleared), the wind fades out, the town's sun comes back, the path, ripples and pointer hide.

**Scripts.**

| Script | Kind | Responsibility |
|---|---|---|
| `Features/Tutorial/SkyIslandInstaller.cs` | MonoBehaviour (composition root) on `MenuScreens/Screen_SkyIsland` | Builds and disposes the controller with the screen; the shot's settings; the wind's volume |
| `Features/Tutorial/Controller/SkyIslandController.cs` | plain C# (`IDisposable`) | The two lessons (`TutorialLessonSequence`, the practice room's rules), taps, the card, Go inside, Skip, the pointer's anchor, path, ripples, the cursor over the door |
| `Features/Tutorial/View/SkyIslandView.cs` | MonoBehaviour (passive) on `Dioramas/SkyIsland` | The places, the door's swing, the sun swap, the wind's fade, the bobbing rocks; `TryScreenPoint` |
| `Features/Common/HandheldCamera.cs` | static helper | The walking shots' wobble from `DioramaConfig` (also used by `TownInstaller`) |
| `Editor/SkyIslandTool.cs` | Editor tool | Recreo → Tools → Tutorial → Build sky island (MainMenu, open scene): builds, wires and saves everything below |
| `Art/Shaders/Water.shader` | shader (Recreo/3D/Water) | The pond's water |
| Reused | — | `TownPlayerView` (the walking figure), `TownHudView` (the card), `TutorialOverlayView` (bubble, the hold-to-skip chip, pointer), `HoldButtonView` and `TutorialSkipRule` (D90), `TownPathView`, `TapRipplePool`, `TutorialLessonSequence`, `DioramaMotion` (the clouds), the Diorama shader's wind (the plants) |

**Events.** Publishes `TownWalkStarted` (the tap sound). Listens to C# events, not the EventBus: `TownPlayerView`
`WalkStarted` and `Arrived`; `TownHudView` `EnterClicked` and `CloseClicked`; `TutorialOverlayView` `NextClicked` and
`SkipHeld` (D90; `SkipClicked` until then); `ILocalizationService.LanguageChanged` (the lesson's text is shown again). It publishes no
`TutorialCompleted`: the achievement belongs to the practice room's door.

**Scene objects (MainMenu, all saved in Edit Mode).**
- `Dioramas/SkyIsland` (Diorama3D layer, 1000 m along x from the dioramas' root, beyond the town camera's 400 m reach):
  the model `Diorama_SkyIsland` (its `Mark_*` hidden), `Places` (`StartPoint`, `TapHere`, `DoorStand`, `DoorTarget`,
  empties put at the Blender marks), `Taps` (`TapGround`, `DoorTap`: trigger copies of the marks' meshes), `IslandWalk`
  (NavMeshSurface over `Mark_WalkArea`, baked to `Scenes/MainMenu/NavMesh_SkyIsland.asset`), `Player` (a copy of the
  town's figure with `TownPlayerView` and a NavMeshAgent), `DoorPath` (LineRenderer + `TownPathView`), the click ripples,
  `Sun` (saved off), `Wind` (AudioSource, `amb_wind_sky_island.wav`, loop), the sign's `SignLabel`, `Shot_SkyIsland`
  (CinemachineCamera + CinemachineFollow + CinemachineBasicMultiChannelPerlin), and `SkyIslandView` + `DioramaMotion` on
  the root.
- `MenuScreens/Screen_SkyIsland` (saved off): `IslandCanvas` (a copy of the town's canvas: its `SpotCard` is the door's
  card; the star plate, hint and Back removed), the tutorial overlay copied from Gameplay's practice room (since D90 its
  `SkipHold` sits in the screen's top-left corner at (32, −32) and the bubble is anchored top left), `PointerAnchor`,
  and `SkyIslandInstaller`.
- **Inspector references** (`SkyIslandInstaller`): island, player, card, ui (the canvas's CanvasGroup), overlay,
  pointerAnchor, islandCamera (the menu rig's camera), tapMask = Diorama3D, config = `TutorialConfig`, screens, shot =
  `Shot_SkyIsland`, path, ripples, dioramas = `DioramaConfig`. `SkyIslandView`: the five places, door = `Hinge_Door`,
  doorSign, doorDegrees 95, sun, townSun (`Diorama_Menu/Sun`), wind, bobbing (`Bob_*`), bobMetres 0.35, bobSeconds 6.
- Created at run time: nothing permanent. The controller is plain C#; the ripples are the saved copies reused.

**Configuration.** `Data/Tutorial/TutorialConfig.asset` → Sky Island Lessons (`Lesson_I1_Walk`, `Lesson_I2_Door`) and
*Sky island (D86)*: Island Camera Offset (0, 7.5, −9.5), Island Aim Offset (0, 0.6, 2.2), Island Field Of View 40,
Island Follow Damping 0.6, Island Walk Speed 3.2 m/s, Island Arrive Distance 0.9 m, Island Door Seconds 0.9, Wind
Volume 0.55, Wind Fade Seconds 1.5. `Data/Config/DioramaConfig.asset` → *Handheld camera*: on, Amplitude 0.3, Frequency
0.5 (0.8 and 0.6 until D106, 10 Dec 2026, when the developer said the wobble made them feel sick). The lessons' text is in the string tables (`tutorial.islandWalk.*`,
`tutorial.islandDoor.*`, `tutorial.island.*`; Malay drafts), written by `TutorialTool`; How to Play's step 6
mentions the island. New `TutorialMechanic` values Walk and SpotCard, goal `Walked` (and `Door` reused), pointers
`Floor` and `Door`, all added at the end of their enums (the assets store the number).

**The art.**
- *The model.* `BlenderSource/Dioramas/build_sky_island.py` (layout, islands, bridge, tower, pond, pots, crate) and
  `sky_island_assets.py` (the Poly Haven models thinned with Decimate and placed, the trail, the grass blades, the
  lanterns' candles, the rocks) are run by `run_sky_island.py` in Blender's background mode (§2): build, attribute check,
  save to `Diorama_SkyIsland.blend`, QA report, export to `Art/Models/Dioramas/Diorama_SkyIsland.fbx` (400,659
  triangles in Unity), and with `--shots DIR` review renders. Command:
  `cd BlenderSource/Dioramas && "D:/BLENDER 5.2.5/blender.exe" -b --factory-startup --python-exit-code 1 -P run_sky_island.py -- [--no-export] [--shots DIR]`
  (Blender 5.2.5 only, since 6 Dec 2026. The island was first built with 4.4.3, and its `.blend` opens in 5.2.5).
  Then run Recreo → Tools → Tutorial → Build sky island in Unity.
- *Materials.* `Art/Materials/Dioramas/SkyIsland/`: `SKY_*` (Stone, Rock, Grass, Roof, Wood, Path, Trail) with the
  Poly Haven pictures and their normal maps (`Assets/ThirdParty/PolyHaven/Textures/`, CC0, `SOURCE.md`), `PH_*` for the
  imported models, `DIO_*` for the sky, glow, foliage and grass, `SKY_Pond` on `Recreo/3D/Water`. The Diorama shader
  now takes a normal map and can draw both sides (`_Cull` Off for grass, leaves and petals).
- *The water* (`Recreo/3D/Water`): three layers of gradient noise bend the normal (ripples that drift); a
  shallow-to-deep colour from the mesh's depth mask, lit by the sun; the golden-hour sky reflected by the Fresnel term
  (more at grazing angles); a sun glint; foam round the rim from the foam mask, broken up by noise and the streak picture
  `T_SKY_WaterStreaks.png`; the same distance haze as the islands. The masks are the pond mesh's vertex colours (red =
  foam, blue = depth, alpha = opacity), written in Blender. It moves with `_Time`, so it also moves in Edit Mode.
- *The wind*: `Audio/Ambience/amb_wind_sky_island.wav` (our own, `ArtSource/Audio/make_wind_ambience.py`).
- *The player figure* (`Art/Models/Characters/Player.fbx`, D121, 22 Dec 2026; shared with the town): a boy with black hair,
  a plain dark green hoodie and plain brown trousers, built, painted, rigged and animated by
  `BlenderSource/Characters/build_player.py`. It replaced the figure without bones (v3.2, in
  `Archive/2026-12-22_player_v3_2/`).
  - *Two meshes*: `Player_Mesh` (body and clothes) and `Player_Hair`. The hair casts no shadow, because its thin locks
    threw streaks on the cheeks. Both use `DIO_Player.mat`, a copy of that place's `DIO_Solid` with `Player.png` on it
    (one in `Materials/Dioramas/Menu`, one in `…/SkyIsland`), so he is lit like the place he stands in.
  - *Three clips* (bones and clips are explained in §10.32): `Run`, one cycle of two steps, 2.16 m; `Stand`, 4 s, arms
    down, breathing; `Idle`, 0.67 s of putting the hands in the pocket, then 4 s that loop.
  - *Who plays them*: `CharacterWalkMotion` on `Player`. Each frame it reads the NavMeshAgent's speed. Above 0.2 m/s it
    blends to Run and sets `normalizedSpeed = speed / stride` (cycles a second), so the feet keep pace with the ground.
    Below that it blends to Stand and counts the seconds; at **Idle After Seconds** (6.5) it blends to Idle. A script sets
    Idle's time itself, so the reach plays once and only the rest repeats. The next walk resets the count.
  - *Settings* (Inspector of `Player` → Character Walk Motion): Agent, Clips (the `Model`'s Animation), Stride (printed
    by the build script; change it only with the clip), Blend Seconds 0.15, Idle After Seconds 6.5.
  - *Changing him*: edit the colours or shapes in `build_player.py`; run it with Python (paints the picture), then with
    Blender `-b --factory-startup --python-exit-code 1 -P build_player.py` (exports the FBX; add `-- sheet.png` to render
    review pictures instead). The script stops if hair cuts through an ear, and ends with `trim_hidden.py`, which takes
    away faces no camera can see (4,368 triangles since 26 Dec). In Unity with MainMenu open: Recreo → Tools →
    Town → **Refresh the player figure (MainMenu scene)**, which replaces only the `Model` child of both players.
  - *Checked* ✅ 22 Dec in Play: jog, stand, pocket after 6.5 s, jog again. ⚠️ Not on a phone.

**Design decisions.** A screen of the menu scene, not a scene of its own, so it reuses the town's player, card, path,
ripples, cursor and camera rig, and opening it loads nothing. Far from the town (1000 m), so one camera never sees both,
with its own sun swapped in because a directional light lights every Diorama3D object. The island's two lessons use
the practice room's lesson rules and overlay, so the count runs on across both (20 steps since D120). The figure and the island
are built by scripts, so a change is a re-run, not hand work, and Blender runs headless so a crash can't take a live
session down (defect 51).

**Limitations and failure cases.** About 400k triangles drawn live; Android's frame time is not measured. If the island
is missing from the scene (or dioramas are off), the tutorial opens straight in the practice room. A tap outside the
NavMesh (a cliff edge) does nothing beyond the nearest walkable point within 2.5 m. A tap on the door in the walking
lesson only walks there (no card). The wobble is on by default; only Reduce animations or DioramaConfig → Handheld
camera turn it off. The player's hair and hood have no motion of their own, and his face has one painted expression. If he
stands frozen or in a T-pose, `CharacterWalkMotion` has lost Clips or a clip's name changed (it asks for `Run`, `Stand`
and `Idle`); if he is grey or unlit, his material is not `DIO_Player`: run *Refresh the player figure* for both.

**Debugging.**
- *The island screen opens black or shows the town:* run Recreo → Tools → Tutorial → Build sky island again; check
  `SkyIslandInstaller`'s references in the Inspector (the console names a missing one) and that `Shot_SkyIsland` is the
  shot `MenuScreens` uses for SkyIsland.
- *Taps do nothing:* the tap mask must be Diorama3D, `TapGround` must be a trigger on that layer, the canvas's
  CanvasGroup must be interactable, and `NavMesh_SkyIsland.asset` must be baked (rebuild).
- *The card never opens:* the door must be tapped during lesson 2, and the player must reach `DoorStand` within Island
  Arrive Distance.
- *The trail, grass or a flower is invisible from above:* wrong winding or Cull Back on a one-sided mesh (§2).
- *Pale squares or seams on the water:* the Water shader must compile at target 3.5 (gradient noise and the integer
  hash).
- *The camera shakes too much or not at all:* DioramaConfig → Handheld camera; Reduce animations turns it off; an
  older scene without the noise component needs the tool again (`HandheldCamera.Apply` returns false).

**How to test.** Edit Mode tests: `TownTests.SkyIslandFromHowToPlayOpensOnceThenCountsItsLessons`,
`TownTests.SkyIslandFromJourneyOpensInPlaceAndIsForgottenLater`, `ContentTests.Tutorial_SkyIsland_WalkThenDoor_SavedInTheMainMenu`
(the lessons in order, their text in both languages, the saved objects and assets). In Play: Settings → Reset progress
(back up PlayerPrefs first), Play → Journey: the island opens; tap the grass twice; follow the path to the door; Go
inside → the practice room at "3 / 20". Also How to Play → Play the Tutorial → Skip, shown at once and held for a second (back to How to Play), and
Skip on the first Journey (hidden in lesson 1, then in the top-left corner; held, the town opens).

**Status.** ✅ Seen in Play (3 Dec, English, the first island build): lesson 1 with the pointer and two walks, lesson 2
with the path and the door's card; the pond after the waterfall's removal. 🧪 413/413 Edit Mode tests. ⚠️ Not seen in
Play: the later polish (rocks round the pond, pots, crate), the figure v3 walking, Go inside → the practice room at
"3 / 16", both Skips, the wobble's feel, the wind's loudness, Malay, a phone. Since 6 Dec (Iteration 71): 🧪 417/417
Edit Mode tests; the hold-to-skip chip in the island's corner (D90) and the figure v3.1–v3.2 (the flat seat, the new
hair) were seen in Edit Mode and Blender, then ✅ tested by the developer in the game on 6 Dec ("I tested it, it's good"; not item by
item).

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
- **Harder as it goes** (D29): it starts with 2 items at once, each lasting 11 s (9 s before D94, 12 Dec 2026). Every
  5 sorted items add one more item on screen (up to 5) and take 0.5 s off the lifetime (down to 4 s). Gap between
  items: 1.2 s (0.7 s before D94). The slower start is the developer's choice for the beta's F2 ("Yes, a slower
  start"); `ChallengeConfig` → Start Lifetime Seconds and Spawn Delay Seconds.
- The run ends when lives reach 0 or the clock reaches 0. The best score is saved on the device (PlayerPrefs
  `challenge.best`).
- **Combo and golden items (v1.4, D40)**: see section 6.9. The rules above don't change.
- **v1.6:** End Game ends the run like 0:00 (section 5.19); skill check tokens after 8 sorts, the reward adds 1 s per
  hit and a multiplier (5.20); mystery items after 5
  sorts, +1 s (5.21); Freeze (5.22); a missed item can be rescued, so its life is only lost when it lands, and a rescued
  item earns 5 points and no time (5.23).

### 6.3 Scripts

| Script | Layer | Responsibility |
|---|---|---|
| `ChallengeInstaller` | Installer | Builds the run in `Start()`; calls `ChallengeController.Tick` from `Update()` |
| `ChallengeController` | Controller | The run: countdown, the item field, drops and misses (with the rescue window), golden and mystery items, difficulty, the end of the run (`EndNow` for End Game), Play Again, and the nickname prompt on the end card (D50) |
| `FreezeController`, `SkillCheckController`, `NicknamePrompt` | Controller | Freeze (section 5.22); the skill check (5.20); the nickname pop-up when a player with no nickname finishes a run (section 6.10) |
| `ChallengeModel` (+ `ChallengeSortResult`) | Model | Lives, score, counts, `TakeNext()`, `Sort(item, bin)`, `Miss(item)`, and the current `MaxOnScreen` and `LifetimeSeconds` |
| `ShuffleBag<T>` | Model | Shuffled rounds without repeats |
| `IChallengeBestStore` / `PlayerPrefsChallengeBestStore` | Model | Best score; `Submit(score)` returns true for a new best |
| `ChallengeFinished` | Event | Score and new-best flag, for achievements and the end sound |
| `ComboStarted`, `GoldenItemAppeared` | Event | The combo turned on; a golden item appeared (for their sounds, D40) |
| `LeaderboardSubmission` (Leaderboard feature) | Model | Offers the run's score to the device leaderboard and says which end-card line to show (section 6.10) |
| `ChallengeConfig` | Data | Start time, bonus time, points, lives, the difficulty settings, facts |
| Reused | — | `ItemFieldPresenter`, `ItemField`, `StreakCounter`, `TimerController` (time-up message off), `ScoreController`, `PauseController`, the gameplay views, `ModelStage` (the scene has its own), `LevelTimer.AddSeconds` |

### 6.4 Execution flow

```
ChallengeInstaller.Start → new TimerController(showTimeUpMessage: false), ItemFieldPresenter,
                           ChallengeController, PauseController, ScoreController → challenge.Begin()
Begin()
  ├─ EventBus: PlayStarted
  ├─ hide results; remove any cards (presenter.ClearAll); hide the streak; show all bins; hide the setting label
  ├─ new ChallengeModel (lives 3, score 0), new LevelTimer(60), HUD "Nyawa: 3"
  └─ CountdownView.Play("3", "2", "1", "Mula!")
       └─ when it ends: new ItemField(model.TakeNext, model.MaxOnScreen, model.LifetimeSeconds, spawn delay 1.2 s), playing = true
Every frame (Tick): while playing, the clock and the field; always the timer outlines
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
     "Item emas: N daripada M", the leaderboard line, a random fact, no stars; "Main Lagi" → Begin()
     again, "Menu" → main menu
```

### 6.5 Required GameObjects and Inspector references (Challenge scene)

**The background (D123, 22 Dec 2026).** `ChallengeCanvas/Background` is an Image with the sprite `Art/Textures/Challenge/TX_CuttingMat.png` and Image Type **Tiled**: Unity repeats the 640 px square to fill any screen shape, so nothing stretches on a wide phone. It is a slate blue cutting mat with faint lines and nothing on it moves, so the player can watch the items. It is not green because the green glass bottle, the can and the jars disappeared on green. To change the colours, edit the numbers at the top of `ArtSource/draw_cutting_mat.py` and run it with the path of the picture. If lines or gaps show between the squares, check the picture's Wrap Mode is Repeat and its Mesh Type is Full Rect.


The scene is a copy of `Gameplay` with these differences:
- `ChallengeInstaller` replaces `GameplayInstaller`: items = `WasteItemCatalog`; config = `ChallengeConfig`;
  categories = `CategoryCatalog`; playField = `PlayFieldConfig`; hud; itemLayer; 4 bins; hint; streak; countdown; results; pause;
  pauseAudioSettings = `PausePanel/SettingsCard/AudioSettings`; since v1.6 nicknamePanel = the canvas's
  `NicknamePanel` (a `UI_NicknamePanel` copy right after `ResultsPanel`, off by default). Pause → Mula Semula calls
  `ChallengeController.Begin` (a fresh run, like Main Lagi); the run that was stopped is not scored or saved. Pause →
  Tamatkan Permainan calls `ChallengeController.EndNow` (section 5.19).
- `HUD/FreezeButton` (with its meter), `HUD/MultiplierLabel`, `PlayArea/ItemLayer/SkillToken` and
  `ChallengeCanvas/SkillCheckPanel` as in Gameplay (section 5.14); `ChallengeInstaller` skillToken and skillPanel.
- `PlayArea/ItemLayer`, `HUD/StreakLabel`, `ChallengeCanvas/Countdown` and the banner position are set up exactly
  as in Gameplay (section 5.14).
- There is no `Scenery` object. The `Background` is a warmer colour (#FFF1DC). No ground strip; low bins (D26).
- `HUD/LevelLabel` shows the lives, and `HudView.settingLabel` is empty on purpose.
- `HUD/RulesLabel` has `LocalizedText` key `challenge.rules` ("…Salah atau terlepas: hilang satu nyawa.").
- `HUD/StreakLabel/ComboLabel` (v1.4): "Kombo!" (`LocalizedText` key `challenge.combo`, 36 pt bold, gold, 46 px under
  the streak text, off by default) = `StreakView.comboLabel`. The Gameplay scene's streak has no combo label.
- The results card's `Card/GoldenLabel` (`UI_ResultsPanel`, at −425, near where a level's stars are) shows the golden
  line, and `Card/LeaderboardLabel` (at −475, teal, one line that shrinks to fit, 22–32 pt) the leaderboard line (D41).
  Both are hidden in the levels. (Both moved up 55 px in v1.5 when the contamination line went.)
- `ModelStage` (with its key, fill and back lights and the `VisualEffectsConfig`, D58) is set up as in Gameplay
  (sections 5.9 and 5.24); `ItemLayerView` and the four bins point to it.

### 6.6 Design decisions, limits and failure cases

- **Wrong drops cost a life and show the answer at once,** so a run can't get stuck.
- **Missed items cost a life** too, so ignoring hard items isn't a strategy.
- **0 points after a mistake** stops players from scoring by guessing.
- **The bin says "Terlepas!", not the lives left,** for a missed item: the note lands about a second after the miss,
  and another miss may have changed the count by then. The HUD updates the lives at once.
- **Difficulty grows with sorted items, not with time,** so a slow player isn't overwhelmed before they've
  sorted anything.
- **The 3D items and bins** work as in the levels (section 5.9); up to 5 items spin at once late in a run.
- `PlayStarted` is published at the start of each run, so "in one play" achievement counters count per run.
- Challenge has its own, faster track (`challengeMusic`); if that slot is emptied, it plays the gameplay music.
- **Failure case:** if `WasteItemCatalog` is empty, `ShuffleBag` throws `ArgumentException` when the run starts.

### 6.7 How to test and debug

1. Main menu → Cabaran (once Level 3 is finished, D93; or the town's Recycling Corner) → "3, 2, 1, Mula!", then 1:00, "Nyawa: 3", all four bins, the rules line.
2. Right first time → "+10", the clock jumps by 2 s.
3. After 5 sorts, a third item can be on screen.
4. Wrong → "Nyawa: 2", the guide and the glowing bin; sort it → "+0".
5. Let an item run out → its outline drains to red, it flies into its bin, "Terlepas!", "Nyawa" drops by one.
6. Lose all lives, or wait until 0:00 → the end card. The first run shows "Rekod Baharu!".
7. Main Lagi → a fresh run (countdown, score 0, 3 lives, 1:00).

If the end card never appears, check `Time.timeScale` is 1 and that the Console has no errors.

### 6.8 Verification

| Check | Status |
|---|---|
| Model rules (points, time, lives for drops and misses, difficulty steps and limits, no repeats in a round) | 🧪 |
| Countdown; correct drops with +10 and the streak; difficulty after 5 sorts (3 items, 8.5 s); wrong drop with "Nyawa tinggal: 2", guide and glow; red blink; missed item note and flight; run ending by lost lives (all misses; and 1 wrong + 2 misses) with "Rekod Baharu!", "Terlepas: 2", contamination 14 %; Main Lagi (the blink and the contamination line are gone since v1.5) | ✅ 17 Oct 2026 |
| v1.5: the 3D items and bins, the lid sequence, the golden glow, the missed flight, Reduce animations; the end card without contamination; English and Malay; 16:9 and 19.5:9 | ✅ 29 Oct 2026 (section 5.9) |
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

If it turns golden: `FieldItem.IsGolden` is set and, since v1.5, its **lifetime and time left are multiplied by
`goldenLifetimeFactor` (0.6)**: it is rare, so it doesn't stay long, and its timer outline drains about 1.7 × faster
(the developer's request, 29 Oct). Then the glow and sparkle show (section 5.5) and `GoldenItemAppeared` is
published. Sorted right on the first try it scores `comboPoints` or `pointsPerFirstTry` × `goldenPointsMultiplier`
(+20, or +30 in a combo) and adds `goldenSeconds` (+3 s); the points over the bin are gold and bigger
(`BinFeedback.Golden`). A wrong drop or a miss costs one life, like any item; sorted after a mistake it earns nothing.
It is the same waste item underneath, so the Recycling Guide and the achievements treat it normally. The end card
adds **"Item emas: N daripada M"** (golden items sorted right first time, out of those that appeared).

**Random source.** The model takes an optional `goldenRoll` function; the game uses the run's random numbers, and
the tests pass a fixed value to force a golden item (or none).

**Design decisions and limits.** Challenge Champion stays at 200 points, so the combo and golden items make it easier
to reach. A golden item that appears late in a run (4 s lifetime) lasts only 2.4 s; the factor is in `ChallengeConfig`
(0.2–1) if that proves too hard. A golden item can appear while the combo is on (+30 is the most one item can give). The golden chance and
the combo are per run; Main Lagi and Restart start them again.

**How to test.** Play a Challenge run and sort 5 items right in a row: "Kombo!" appears; the 6th scores +15 (bigger
text). Keep going: about one item in 12 after the 5th sort is golden (orange glow, stars; its outline drains faster);
sort it first try for +20 / +30 in gold and +3 s. Let one run out, then check the end card's golden line. To force a golden item
while testing, lower **Golden One In** to 1 in `ChallengeConfig` (and set it back to 12).

| Check | Status |
|---|---|
| Combo from the 6th first-try sort; ended by a wrong drop, a miss or a later-try sort; golden points and time with and without the combo; never two golden items; none before 5 sorts; a golden item's mistakes cost one life | 🧪 |
| 5 sorts in a row (+10 each), "x5 in a row! / Combo!"; the golden item appears (gold frame); sorted in the combo: "+30" in bigger gold text, +3 s (1:06 → 1:09), score 50 → 80, "x6 in a row! / Combo!" | ✅ 24 Oct 2026 (golden chance forced by the test) |
| End card "Golden items: 1 of 2" after one golden item was sorted and one missed; the miss ended the combo | ✅ 24 Oct 2026 |
| Malay: "Kombo!", the glow and the four stars visible around the golden card, end card "Item emas: 0 daripada 1" | ✅ 24 Oct 2026 |
| A golden item lasts 60 % of a normal item (lifetime and time left), a normal item keeps its time | 🧪 |
| v1.5: the glow behind a golden 3D item | ✅ 29 Oct 2026 (`SetGolden` called by the test) |
| A golden item's faster outline in a real run | ⚠️ |
| A golden item at its natural 1-in-12 chance in a normal run; its sounds (slots empty) | ⚠️ |

### 6.10 Nickname and device-only leaderboard (D41)

*Since D70 (14 Nov 2026) the Leaderboard screen is a panel of the MainMenu scene (`MenuScreens/Screen_Leaderboard`, holding `LeaderboardCanvas` and `LeaderboardInstaller`), shown by `MenuScreens` (§10.12); its installer builds its controller each time the screen is shown. Where this section says "scene", read "screen".*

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
| `LeaderboardInstaller` | `LeaderboardInstaller` | view = `LeaderboardCanvas` (since v1.6 no nickname panel: D50) |
| `LeaderboardCanvas` | `LeaderboardView` | rowContainer = `Rows` (a `VerticalLayoutGroup`, 1200 × 740 at y −40, spacing 4); rowPrefab = `UI_LeaderboardRow`; emptyLabel = `EmptyLabel` (key `leaderboard.empty`); backButton = `BackButton`; the four circle colours. `ChangeNicknameButton` and the scene's `NicknamePanel` were deleted in v1.6 (D50) |
| `Title`, `Subtitle` | `LocalizedText` | `leaderboard.title`, `leaderboard.subtitle` |
| `UI_LeaderboardRow.prefab` (1200 × 70) | `LeaderboardRowView`, `CanvasGroup` | background = itself (white, cream when highlighted); rankBadge = `RankBadge` (`PH_Circle`, 54 px) with rankLabel = `RankBadge/RankLabel`; nameLabel = `Name` (34 pt); scoreLabel = `Score` (36 pt bold); dateLabel = `Date` (26 pt) |
| `UI_NicknamePanel.prefab` (copy of the pause panel) | `NicknamePanelView`, `CanvasGroup`, `PopupPanel` (card = `Card`, 1000 × 720) | titleLabel = `Card/Title` (no `LocalizedText`: set from code; one line, 40–68 pt); input = `Card/Input` (`TMP_InputField`, 640 × 110; placeholder key `nickname.placeholder`); saveButton = `Card/SaveButton` (`nickname.save`); skipButton = `Card/SkipButton` (`nickname.skip`); `Card/Message` (`nickname.message`) and `Card/Rules` (`nickname.rules`) are fixed labels |

The Gameplay scene has a copy of the pop-up (`GameplayCanvas/NicknamePanel`, section 5.14), and since v1.6 so does the
Challenge scene (section 6.5).

**Change nickname removed; the nickname asked on the Challenge end card (v1.6, D50).** The Leaderboard screen's
Change nickname button confused players: old rows kept the old name and only the highlight moved. It is gone. Instead,
a player who has finished Journey but has no nickname (they pressed Langkau after Level 3) is asked when a Challenge
run with points ends: `ChallengeController.Finish` sees `LeaderboardOutcome.NeedNickname` and opens the pop-up over the
end card with the title **"Sertai papan pendahulu" / "Join the leaderboard"** (key `nickname.joinTitle`). **Simpan**
saves the nickname and enters that run's score at once (`LeaderboardSubmission.Enter` again); the end card's line
changes to the place, or "not placed" (`ResultsView.SetLeaderboardLine`). **Langkau** leaves the line as "Pilih nama
samaran untuk menyertai papan pendahulu." (key `leaderboard.needNickname`). A 0-point run doesn't ask. Existing rows
keep their names.

**Design decisions and limits.**
- **Device only** (D41): no server, no accounts, no personal data. An online leaderboard stays future work.
- The leaderboard isn't tied to a person: anyone on the device can type any nickname, including someone else's.
  Fine for a classroom or beta test; not a secure ranking.
- The date is the device's clock; a wrong clock gives a wrong date (it only matters for ties).
- **Not covered by the update:** what to show when Journey is finished but no nickname was chosen (the player pressed
  Langkau). Since v1.6 the next Challenge run with points asks for one on its end card (D50).
- A nickname can't be changed once saved, except by Reset progress (which also clears the Journey mark).
- **Failure cases:** a damaged `leaderboard.challenge` value reads as an empty board (and is overwritten by the next
  placed score). If the pop-up isn't assigned on `GameplayInstaller`, the installer logs it and the scene doesn't start.

**How to test.**
1. Settings → Reset progress. Leaderboard screen → the empty message, which since 31 Oct says to finish Journey,
   play Challenge and choose a nickname when the run ends (key `leaderboard.empty`; it used to say "choose a nickname,
   then play Challenge", but there is nowhere to choose one first since D50; defect 21).
2. Play a Challenge run → the end card says to finish Journey.
3. Play Kembara to the end → Selesai → the pop-up. Type "Al" (Save stays off), then a valid nickname → Simpan → menu.
4. Play Challenge with points → "Tempat ke-1 di papan pendahulu!". The Leaderboard screen shows your row highlighted.
5. With Journey finished and no nickname (Langkau after Level 3): play Challenge with points → the pop-up "Join the
   leaderboard" over the end card → Simpan → the end card shows the place.
6. Settings → Kosongkan papan pendahulu → Ya, padam → the Leaderboard screen is empty again.

| Check | Status |
|---|---|
| The rules (order, top 10, one row per nickname, ties, 0 ignored, rank returned); JSON round trip and damaged saves; joining (Journey, nickname, placed, not placed); nickname rules | 🧪 |
| Leaderboard screen empty (no Change nickname) and full (10 rows, gold / silver / bronze, own row highlighted, dates) | ✅ 25 Oct 2026 (English and Malay) |
| Nickname pop-up: invalid names keep Save off; Save stores the cleaned nickname; the highlight follows it | ✅ 25 Oct 2026 |
| End card: placed (#8 with a full board, the tie rule), not placed, Journey not finished, no nickname | ✅ 25 Oct 2026 (English; the Journey line in Malay too) |
| Level 3 → Journey finished → Selesai → pop-up → Langkau → menu, nickname kept | ✅ 25 Oct 2026 |
| Typing with a real keyboard (the tests set the text from code); the phone keyboard on Android and in a phone browser | ⚠️ |
| v1.6: Challenge end with no nickname → the pop-up; Save → "#3 on the leaderboard!" | ✅ 31 Oct 2026 |
| v1.6: the Leaderboard screen without Change nickname, with the new empty text in Malay and English | ✅ 31 Oct 2026 (screenshots) |

---

### Lives as hearts (v1.8, D68, 14 Nov 2026)

The developer: "I want heart icons for lives instead of just number." Challenge's HUD has a `Lives` row
(`ChallengeCanvas/HUD/Lives`, `Heart1..3`, pixel hearts `Px_HeartFull` and `Px_HeartEmpty`) where the "Nyawa: 3" text
was; that label is saved off. `ChallengeController.ShowLives` calls `HudView.ShowLives(livesLeft)` when the HUD has
hearts (`HasHearts`): one full heart per life left, an empty one per life lost. `HudView.ShowLifeLost` then pops the
heart that has just emptied (×1.35, `heartPopScale`) and shakes the row; with Reduce animations there is no pop. A HUD
without hearts (Gameplay) still writes the lives as text, as before. *Limit:* the scene has three hearts, matching
`ChallengeConfig`'s three lives; more lives would need more hearts in the row. *To test:* start a Challenge (three full
hearts), drop an item in a wrong bin (the third heart empties with a pop), let one run out (the second empties).
⚠️ Not seen in Play yet.

## 7. Recycling Guide

*Since D70 (14 Nov 2026) the Recycling Guide screen is a panel of the MainMenu scene (`MenuScreens/Screen_RecyclingGuide`, holding `RecyclingGuideCanvas` and `RecyclingGuideInstaller`), shown by `MenuScreens` (§10.12); its installer builds its controller each time the screen is shown. Where this section says "scene", read "screen".*

Tracker on the Systems prefab. Folder `Scripts/Features/RecyclingGuide/`. Decisions D21, D72 (tabs and pop-up).

### 7.1 Purpose

A collection of 36 item cards. A card unlocks the first time its item is sorted **right on the first try**,
in a level or in Challenge mode. Since D72 (23 Nov 2026, the cardboard UI; the developer: "Update the Recycling guide
to be like this too please, along with the back button", with the Figma mockup) the screen shows **one bin at a
time**: four tabs (Kertas, Plastik & Logam, Kaca, Sisa Am) over a 6 × 2 grid of that bin's cards. A locked card shows
only a blank circle and "?"; a click on any card opens a **pop-up card** with the item's picture, name, bin, its
**description**, the bin's reason, its hint and the developer's **note**. There is no count line any more (the
developer's choice).

### 7.2 Scripts

| Script | Layer | Responsibility |
|---|---|---|
| `RecyclingGuideTracker` | Model (on Systems, via `SystemsInstaller`) | Listens to `ItemSorted`. On a first-try correct sort of a known item, unlocks it and publishes `GuideCardUnlocked` with the new count |
| `GuideCardUnlocked` | Event | Item id, unlocked count, total; `IsComplete` when all are unlocked |
| `IRecyclingGuideStore` / `PlayerPrefsRecyclingGuideStore` | Model | Unlocked ids saved in PlayerPrefs `recyclingGuide.unlocked`, through `PlayerPrefsIdSet` |
| `RecyclingGuideInstaller` | Installer | Builds the controller |
| `RecyclingGuideController` | Controller | Opens on the Paper tab; on a tab click (`TabClicked(index)`) clears the grid and makes one card per item of that bin (catalog order), "?" for a locked one; on a card click fills a `GuideCardDetail` and opens the pop-up; on `DetailClosed` clears the selection; Back → `IMenuScreens.Show(MainMenu)`; `Dispose` closes the pop-up |
| `RecyclingGuideView` (+ `GuideCardDetail`) | View | The tabs (`ShowTab(index, binColor)`: the open tab is `Px_Box` tinted with its bin colour, cream label; the others the kraft card, ink label), the card grid (`AddCard`, `ClearCards`, `ReplayCardEntrance`), the pop-up (`ShowDetail`, `CloseDetail`; the ✕ and the cream backdrop close it), Back |
| `GuideCardView` | View (`UI_GuideCard.prefab`) | One portrait card: picture on top, name below; locked = a blank circle (`Px_Circle`, muted brown) and "?" on a darker, slightly see-through card; click → `Clicked`. Every item picture rests on the same baseline (`pictureBaseline`, 4 units above the picture box's bottom): the sprite's tight outline (`Sprite.vertices`) says where its visible part ends, and the picture is lowered by the difference, so flat items (rice, banana peel, trays, envelope, egg tray) no longer float above the bottles (the developer's screenshots, 23 Nov 2026) |
| `ListStagger` | Common | `Replay()` plays the cards' entrance again after a tab change |
| `GuideScreenTool` | Editor | Recreo → Tools → UI kit → *Recycling Guide: tabs, grid and pop-up (D72)* builds the saved objects below (safe to run again); *Back buttons as icons (D72)* |

*Item pictures (23 Nov 2026, the developer: "scrap the live card model. Only picture of item with shading."):* the
cards and the pop-up show each item's `Icon` (`Art/Items/Item_<id>.png`), which is now filmed from the item's 3D model
in the game's toon style by Recreo → Tools → **Render item pictures (toon style)** (`MenuLookTool.RenderItemPictures`):
the levels' rest angle and view direction (`PlayFieldConfig`), the selected toon style's materials
(`ModelStage.StyledCopy`), the open scene's `ModelStage` lights, the ink outline scaled to the picture, framed tightly
(a still doesn't turn), 512 × 512, written over the PNG so its import settings stay. Open MainMenu, Gameplay or
Challenge first (their `ModelStage` lights the items). **Run it again after changing the toon style** in Configuration →
Visual Effects or an item model: the pictures don't follow by themselves. The Blender renders they replaced are in
`Archive/2026-11-23_item_renders/`.

*Why a picture can look cropped, and the fix (23 Nov 2026, the developer: "Some of the item look like it's been badly
cropped"):* the item PNGs are imported with **Sprite Mode: Multiple**, so each PNG holds one sprite (for example
`Item_drink_can_0`) with its own rectangle inside the picture, and `WasteItemData.icon` points to that sprite by its
ID. Writing a new picture over the PNG keeps the old rectangle, which had been cut around the old render, so it sliced
the new picture. `MenuLookTool.FullSpriteRect(path)` sets the rectangle to the whole picture (0, 0, 512 × 512) and
keeps the sprite's name and ID, so nothing has to be wired again. `RenderItemPictures` calls it for every picture it
writes. **If a picture looks cut again:** select the PNG, open the Sprite Editor and check that the sprite's
rectangle covers the whole picture, or run *Render item pictures (toon style)* again.

**Four items that look used (D125, 23 Dec 2026).** The diaper, the used tissue, the toilet roll tube and the drink can were
remodelled by `BlenderSource/Recreo3DAssets/Scripts/build_used_items.py` (run it with Blender 5.2.5 in background mode; the
command is at the top of the file). It writes the FBX files; copy them over the ones in `Art/Models/Items/`. The names stay
the same, so Unity keeps every reference. Each item has a triangle limit in `BUDGET`, and the script stops when a mesh goes
over it or has an open edge (an open edge breaks the ink outline). A *triangle* is the smallest piece of a 3D surface: fewer
of them means less work for the phone. After a model changes, film only its picture with
`MenuLookTool.RenderItemPictures("drink_can")`, or run the menu command for all 36.

**The other items (D125 part 2, Iteration 107, the same day).** 29 more items were reshaped by `Scripts/use_items.py` (Blender 5.2.5
in background mode, as above). Their textures are painted by `paint_used_items.py` and `paint_labels.py` in the same folder, which
run with normal Python and Pillow, not Blender: `python paint_labels.py OUT_DIR`. Eight items also have new names,
only in the string tables (`item.<id>`): the ids, and so the saved cards, did not change. After a model changes, run *Render item
pictures (toon style)*, or the guide keeps showing the old one. If words on a label read backwards, that face's texture
coordinates are mirrored: see `unmirror` in `use_items.py`.


*Text keys (`TextKeys`):* `item.<id>.desc` (every item, both languages: `ContentTests` checks), `item.<id>.note` (the
developer's note: optional, but in both languages or neither), `recyclingGuide.lockedName` ("?"). **To edit a
description or a note:** open `Data/Localization/StringTable_ms` and `StringTable_en` in the Inspector, find the
key (for example `item.drink_can.note`) and change its value; the game shows it the next time the pop-up opens. To
hide a note, delete its key from both tables. The 36 descriptions and notes were written on 23 Nov 2026 (the
developer: "Use /humanizer skills for description of every item, along with comment about the item that I can edit
myself"; the drink can's note is the developer's own example); the Malay ones are drafts for the developer to review.

### 7.3 Execution flow

```
Anywhere (level or Challenge): ItemSorted(correct, attempt 1, id)
  → RecyclingGuideTracker.OnItemSorted → store.Unlock(id) (only the first time)
  → EventBus: GuideCardUnlocked(id, count, 36) → AchievementTracker (Guide Complete at 36/36)

Main menu → Panduan Kitar Semula → RecyclingGuideInstaller → RecyclingGuideController
  └─ ShowBin(0): view.ShowTab(0, Paper blue); for each Paper item: AddCard → card.Show(name or "?", icon, unlocked?)
Click a tab i → ShowBin(i): ShowTab, ClearCards, the bin's cards, ReplayCardEntrance
Click a card → Select → view.ShowDetail → PopupPanel opens (grows in, the cream backdrop fades in)
  ├─ unlocked: picture, name, "Tong: <bin>" pill in the bin colour, description, the bin's reason, hint, note
  └─ locked: blank circle, "?", "Isih item ini dengan betul pada cubaan pertama untuk membuka kad ini."
✕ or a click on the backdrop → CloseDetail → DetailClosed → the selection is cleared
```

### 7.4 Required GameObjects and Inspector references

| GameObject | Component | Inspector references |
|---|---|---|
| `RecyclingGuideInstaller` | `RecyclingGuideInstaller` | items = `WasteItemCatalog`; categories = `CategoryCatalog`; view |
| `RecyclingGuideCanvas` | `RecyclingGuideView` | cardContainer = `Cards`; **cardPrefab = `UI_GuideCard.prefab`**; cardEntrance = `Cards`' `ListStagger`; backButton; tabs = the four `Tabs/Tab_*` buttons in WasteCategory order and tabLabels = their `Label`s; openTabSprite and closedTabSprite = `Cb_Button_Square` (since D108; were `Px_Box` and `Px_Card`), closedTabColor = the kraft tint #F2D5A4 (since D108; white by default); detailPopup = `DetailPopup`; closeButton = `DetailPopup/Card/CloseButton`; backdropButton = `DetailPopup/Backdrop`; detailIcon = `Card/Icon`; detailName, binPill (+ binPillBackground, binLabel), descriptionLabel, explanationLabel, hintLabel, noteLabel = `Card/Text/...`; lockedIcon = `Px_Circle` |
| `RecyclingGuideCanvas/Tabs` | `HorizontalLayoutGroup`, `ContentSizeFitter` | Top centre at y −248, 64 high, 22 apart; each `Tab_<bin>` is a Tiled kraft `Image`, `Button`, `UiClickSound`, `HoverFeedback`, a padding layout and a `Label` (`LocalizedText` key `category.<bin>`, Archivo ExtraBold 26, capitals). Saved with Paper open, as the screen opens |
| `RecyclingGuideCanvas/Cards` | `GridLayoutGroup`, `CanvasGroup`, `ListStagger` | 1520 × 571 at (0, −100); 6 columns, cells 230 × 272, spacing 28 × 27 (the biggest bin, Plastic & Metal, has 11 items) |
| `RecyclingGuideCanvas/DetailPopup` (saved **inactive**) | `CanvasGroup`, `PopupPanel` (card = `Card`) | `Backdrop` (full-screen cream #F6EBD6 at 60 %, a `Button` that closes); `Card` (1240 × 680, Tiled kraft, soft shadow) with `Icon` (360 × 360, left), `Text` (a `VerticalLayoutGroup`, middle left: `Name` Archivo Bold 52, `BinPill` that grows with its label, `Description` 32 ink, `Explanation` 28 muted, `Hint` Bold 28 green, `Note` 24 italic muted; a hidden line takes no space) and `CloseButton` (88 × 88, ✕) |
| `UI_GuideCard.prefab` | `Button`, `UiClickSound`, `GuideCardView`, `HoverFeedback`, `CanvasGroup` | background (Tiled kraft), binStrip (saved off: the tab says the bin), icon (150 × 150, top), nameLabel (bottom, two lines, 14–24 pt), selectedFrame, lockedIcon = `Px_Circle`, lockedIconColor muted brown, lockedBackground a darker kraft, a little see-through |

### 7.5 Design decisions, limits and failure cases

- **First try only:** a card can't be "earned" after the guide has given the answer.
- **One bin per tab (D72, the mockup):** a locked card's tab now tells its bin; the item itself stays a secret (no
  name, no picture) until it is sorted right first time. Before D72 all 36 cards were in one grid in level order.
- **The pop-up replaces the side panel** so the grid can be full width, as in the mockup; the teaching text (bin,
  reason, hint) is kept and the item's description and the developer's note are new.
- **The backdrop is a light cream wash**, like the menu screens' washed town. A dark dim was tried first: over the
  menu it barely shows (seen 23 Nov 2026; the cause was not looked into; the other pop-ups have no dim either).
- **Limitation:** a bin with more than 12 items would need a third row (or scrolling); today the most is 11.
- **Failure case (has happened, defect #4):** if `cardPrefab` is empty, the screen stays empty and the Console shows
  `The Object you want to instantiate is null`. If a tab does nothing, check the view's `tabs` array (four buttons in
  WasteCategory order).

*New concept.* **Layout groups that skip switched-off children**: a `VerticalLayoutGroup` only arranges active
children, so hiding the hint or the note (`SetActive(false)`) closes the gap; that is why each line of the pop-up is
its own object.

### 7.6 How to test and debug

1. Open the Recycling Guide: the Paper tab is open (blue) and its cards are shown, two rows at most.
2. Click each tab: its colour fills the tab and the grid changes to that bin's cards, which come in one by one.
3. Click an unlocked card: the pop-up shows the picture, name, bin, description, reason, hint (if any) and note.
   Close it with ✕ and again by clicking outside the card.
4. Click a locked card: the pop-up shows "?" and how to unlock it, nothing else.
5. Play a level, sort one new item right first time, come back: that card now shows its picture and name.
6. Settings → Reset progress → all cards show "?" again.

### 7.7 Verification

| Check | Status |
|---|---|
| Tracker rules (first try only, known ids only, announced once, completion) | 🧪 |
| A card unlocked by a Challenge sort; a wrongly sorted item stays locked; detail panel for both | ✅ 11 Oct 2026 (the old side panel) |
| Tabs: Paper open first, Plastic & Metal opens in orange with its 11 cards; the pop-up with description, reason, hint and note; ✕ closes it and clears the selection | ✅ 23 Nov 2026 (Play, English, screenshots) |
| A locked card's look (circle and "?") | ✅ 23 Nov 2026 (shown by hand in Play; no saved data changed) |
| Flat items rest on the baseline like the tall ones (Paper, Plastic & Metal and General Waste tabs) | ✅ 23 Nov 2026 (Play, screenshots) |
| The item pictures in the toon style with ink outlines (Paper tab; all 36 on a contact sheet) | ✅ 23 Nov 2026 |
| No picture cropped: all four tabs and a pop-up (the greasy pizza box) | ✅ 23 Nov 2026 (Play, screenshots) |
| A locked card's pop-up; the backdrop click; Malay; Reset progress clears the cards | ⚠️ not seen |
| Guide Complete achievement in Play Mode (all 36) | ⚠️ |

---

## 8. Achievements

*Since D70 (14 Nov 2026) the Achievements screen is a panel of the MainMenu scene (`MenuScreens/Screen_Achievements`, holding `AchievementsCanvas` and `AchievementsInstaller`), shown by `MenuScreens` (§10.12); its installer builds its controller each time the screen is shown. Where this section says "scene", read "screen".*

Tracker on Systems; screen `Achievements`. Folder `Scripts/Features/Achievements/`.

### 8.1 The 12 achievements (`AchievementTracker`)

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
| `tutorial_done` | Sedia Mengasing (draft) | the tutorial finished through its door (D81; Skip doesn't count) | `TutorialCompleted` |
| `lazy_boy` | Si Pemalas (draft) | more than 5 seconds on the town's bench (D126) | `BenchRested` |

**All rows must fit (D126).** The list has no scrolling. Twelve rows fit because `UI_AchievementRow` is 62 units high and
`AchievementsCanvas/Rows` is 810 high. For a 13th achievement, make the rows lower again or add a `ScrollRect` (a panel
whose content can be dragged up and down).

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

*Since D70 (14 Nov 2026) the Settings screen is a panel of the MainMenu scene (`MenuScreens/Screen_Settings`, holding `SettingsCanvas` and `SettingsInstaller`), shown by `MenuScreens` (§10.12); its installer builds its controller each time the screen is shown. Where this section says "scene", read "screen".*

Scene `Settings`. Folder `Scripts/Features/Settings/`.

- **Language:** `SettingsView` raises `LanguageChosen("ms" / "en")` → `SettingsController` →
  `ILocalizationService.SetLanguage` saves PlayerPrefs `language` and raises `LanguageChanged` → every
  `LocalizedText` refreshes at once. The chosen button is green and its label cream; the other is a light kraft
  track with an ink label (since D72, 23 Nov 2026: `SettingsView.selectedColor` / `unselectedColor` and the label slots
  `malayLabel` / `englishLabel` with `selectedLabelColor` / `unselectedLabelColor`; before that the chosen button was
  yellow #FFB803).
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
- **Bin names (D92, 10 Dec 2026):** a checkbox beside Reduce animations, "[ ] Nama tong" ("Bin names"; the Malay is
  a draft); ticked = on, the default. `SettingsView.BinNamesChanged(on)` → `SettingsController.OnBinNamesChanged` →
  `BinNamesSetting.On` (PlayerPrefs `settings.binNames`, 1 or 0, saved at once). When the screen opens the controller
  calls `SettingsView.ShowBinNames(BinNamesSetting.On)`. What it changes: the paper name strips under the bins' lids
  (section 5.9), from the next level. Reset progress keeps it. Not on the pause card's settings.
- **Graphics and Smoother motion (D105, 22 Dec 2026):** three buttons (Low, Medium, High; the chosen one is green) and a
  checkbox; section 10.31. With them the screen became two columns: language (x −455) and sound on the left, graphics
  and the three checkboxes (x 455) on the right, Reset and Clear in the middle at y −270. The positions given under
  *Inspector* below are the earlier ones.
- **Clear leaderboard (v1.4, D41):** "Kosongkan papan pendahulu" → the same confirmation card with its own question →
  Ya, padam → `ILeaderboardStore.Clear()` → "Papan pendahulu telah dikosongkan." Nothing else is touched.
- **One confirmation, two questions.** `SettingsController` remembers which button opened the card (`confirmingClear`)
  and calls `SettingsView.ShowConfirm(message)` with `settings.resetConfirm` or `settings.clearLeaderboardConfirm`;
  Confirm then does that one action. The card's `Message` therefore has no `LocalizedText` (code sets it each time).
- **Inspector:** `SettingsInstaller.view` = `SettingsCanvas`; `SettingsInstaller.audioSettings` =
  `SettingsCanvas/AudioSettings`; `SettingsView` has the Malay, English, Reset, Clear leaderboard, Confirm, Cancel and
  Back buttons, the `ConfirmPanel`, `confirmMessage` = `ConfirmPanel/Card/Message` (auto-size 28–40 pt) and the
  `StatusLabel`; reduceMotionToggle = `ReduceMotionToggle` (640 × 80 at (−340, −150) since D92; before, 600 × 80 at (0, −150): `Toggle` with targetGraphic =
  `Box` and graphic = `Box/Checkmark`, plus `UiClickSound` and `HoverFeedback` 1.04). Its children: `Box` (64 × 64,
  white `PH_RoundedRect` with a dark 3 px `Outline`), `Box/Checkmark` (`PH_Check`, teal #299E8F, shown when ticked) and
  `ReduceMotionLabel` (key `settings.reduceMotion`, left-aligned to the right of the box, 30–40 pt). Clicking the label
  ticks the box too, because the click passes up to the `Toggle` on the row. binNamesToggle = `BinNamesToggle` (D92: a
  copy of `ReduceMotionToggle`, 640 × 80 at (340, −150), its label `BinNamesLabel` with key `settings.binNames`). Since
  defect 62 (10 Dec 2026) both rows have a **Horizontal Layout Group** (Middle Center, spacing 20, controls child size,
  no force expand), the `Box` a **Layout Element** (64 × 64) and the label a fixed 40 pt (no auto-size, no wrapping), so
  each box and label sit centred over the button below, whatever the language. The screen is saved inactive, so a
  layout group only moves them once the screen is shown; their saved positions were laid out once in Edit Mode. Layout (centre y): Bahasa label 345, language buttons 250, the
  sound block 50 (900 × 250), Reduce animations (x −340) and Bin names (x 340) at −150, Reset (−340, −270) and Clear leaderboard (340, −270), both 640 ×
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

## 10. Main menu, Play, Journey and Challenge, and hover feedback

Scene `MainMenu`. Folder `Scripts/Features/MainMenu/`; the hover script is
`Scripts/Features/Common/HoverFeedback.cs`. Redesigned on 17 Oct 2026 (decisions D24 and D25). Since 10 Dec 2026 (D93) there is
no mode choice: Play goes straight to the walkable town, and Journey and Challenge stand side by side once Level 3 is
finished (10.19).

### 10.1 Purpose and layout

One obvious way to start (a big Play button) instead of six equal buttons, with the less-used screens as
small icons in the corners.

| Where | Element | What it does |
|---|---|---|
| Top centre | The logo: **Recreo** in Permanent Marker on a tilted kraft plate with two tapes and ↑↑ (since 2 Dec 2026, D83) | Floats gently (`MenuIdleMotion`); 10.16 |
| Centre | **Play**, 560 × 150, green, only the play triangle (since D93; no hover label since D107, 12 Dec 2026) | Opens the walkable town; the tutorial the first time (10.19) |
| Centre, once Level 3 is finished (D93) | **Kembara** (Journey: green, the triangle) and **Cabaran** (Challenge: kraft, the trophy), 270 × 150 each, in Play's place | Journey as Play; Challenge → `Challenge` (10.19) |
| Under Play | **Cara Bermain** (How to Play), 400 × 96, light blue | Opens How to Play |
| Top right (`IconButtons`) | **i** (since 2 Dec 2026, D82) | Opens the credits (10.15) |
| | **book** (a bookmark line at its bottom right since 2 Dec 2026) | Opens the Recycling Guide |
| | **trophy** | Opens Achievements |
| | **podium** (since v1.4, D41) | Opens the Leaderboard |
| | **gear** | Opens Settings |
| Bottom right | **X** | Quits (hidden in the web build) |
| Bottom left | `v0.7` | The version: cream stencil text with an ink outline (10.6) |
| Over everything, hidden until **i** | **Kredit** panel (`CreditsPanel`, D82) | A scrolling list of who made the game and every asset, font, sound and tool used; **X** closes it (10.15) |

The normal mode is called **Kembara / Journey** because the player travels through three places: campus,
home kitchen, gotong-royong. Until D93 Play opened a mode card with a one-line description of each mode; since then a
new player goes straight into Journey, and the choice appears once they have finished it (10.19).

### 10.2 Execution flow

```
MainMenuInstaller.Start() → new MainMenuController(view, ISceneLoader, ILocalizationService, IMenuScreens, JourneyRoute,
                              hasTown, ITutorialProgressStore, hasSkyIsland, IPersonalBestStore, lastJourneyLevel 3)
  ├─ version label = text.Format("menu.version", Application.version)   → "v0.8.1"
  ├─ Quit hidden if the game runs in a browser (WebGL)
  ├─ credits hidden; ShowModes(): one Play, or Journey and Challenge once Level 3 is finished (D93, 10.19)
  └─ subscribes to the view's events, and Shown → ShowModes
Main menu shown again (its panel switched back on) → view.Shown → ShowModes()
Play          → OnPlayClicked      → StartJourney()                      (D93)
Kembara tile  → OnJourneyClicked   → StartJourney()
                StartJourney: the tutorial the first time (the sky island, D86; the practice room without it, D81),
                              else the walkable town (10.14), else (dioramas off) Level 1
Cabaran tile  → OnChallengeClicked → route.Clear(); scenes.Load("Challenge")
Cara Bermain  → scenes.Load("HowToPlay")
i             → OnCreditsClicked      → view.ShowCredits(true)   (the CreditsPanel pops in, list at the top; D82)
  X           → OnCreditsCloseClicked → view.ShowCredits(false)
book / trophy / podium / gear → screens.Show(RecyclingGuide / Achievements / Leaderboard / Settings)   (panels of this scene, 10.12)
X (Quit)      → Application.Quit()   (in the Editor it only logs "Quit requested…")
Leaving the scene → MainMenuInstaller.OnDestroy → controller.Dispose() unsubscribes every event
```

The credits panel's dark background (an Image with Raycast Target on) covers the whole screen, so while it is
open, clicks can't reach the menu behind it (the mode panel worked the same way until D93).

### 10.3 Scripts

| Script | Layer | Important members |
|---|---|---|
| `MainMenuView` | View (on `MainMenuCanvas`) | Fields for every button (since D93 the tiles `journeyButton` and `challengeButton`), the credits (D82: `creditsButton`, `creditsPanel`, `creditsCloseButton`, `creditsScroll`) and the version label. Events: `PlayClicked`, `JourneyClicked`, `ChallengeClicked`, `HowToPlayClicked`, `RecyclingGuideClicked`, `AchievementsClicked`, `LeaderboardClicked`, `SettingsClicked`, `QuitClicked`, `CreditsClicked`, `CreditsCloseClicked`, and `Shown` (raised in `OnEnable`, D93). Methods: `ShowModes(bool)` (D93: one Play, or the two tiles; with a tile slot empty, always Play), `HasModeTiles`, `ShowCredits(bool)`, `SetQuitVisible(bool)`, `ShowVersion(string)`. In `Awake` it connects each button's `onClick` to its event |
| `MainMenuController` | Controller | Decides what each click does (table above); never touches GameObjects directly. Since D93 `StartJourney` (Play and Journey) and `ShowModes` (asks `TownRules.JourneyAndChallengeOnMenu`) |
| `MainMenuInstaller` | Installer | Checks `view` is assigned, creates the controller, disposes it on destroy. Since D93 its **Last Journey Level** slot (`Level_3`) and `IPersonalBestStore` from `Services` decide when the tiles show |
| `HoverFeedback` | Common | 10.4 |
| `CreditsTool` | Editor (`Editor/CreditsTool.cs`) | Recreo → Tools → Credits → Build credits (MainMenu, open scene): the credits text, the "i" button and the pop-up (10.15) |
| `MenuLogoTool` | Editor (`Editor/MenuLogoTool.cs`) | Recreo → Tools → UI kit → Main menu logo (MainMenu, open scene): the logo's font asset, the plate's look, its tapes and arrows (10.16) |
| `MenuPlayTool` | Editor (`Editor/MenuPlayTool.cs`) | Recreo → Tools → UI kit → Main menu: Play, Journey and Challenge (MainMenu, open scene): the icon-only Play, the two tiles, the mode card removed (10.19) |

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
  the credits panel closes) would still be big the next time it appears.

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
| Play | 1.06 (it is already big) | its `Tooltip` (since D93, `menu.play`) |
| Journey and Challenge tiles (D93; the mode cards until then, 1.05) | 1.06 | — |
| Menu icon buttons (i, book, trophy, podium, gear) and the Quit X | 1.12 | their `Tooltip` child |
| Credits X, HUD pause button | 1.12 / 1.08 | — |
| `UI_GuideCard.prefab` (Recycling Guide cards) | 1.05 (the cards are only 10 px apart) | — |

On 17 Oct 2026 every one of the 28 buttons in the 7 scenes had exactly one `HoverFeedback`, plus the 36
Recycling Guide cards created at run time.

**Adding a new button:** use `UI_Button.prefab` and it already has the component. For a button made from
scratch, add `HoverFeedback` once. If the button is a copy of a prefab that already has it, **don't** add a
second one: two copies fight over the size and the button jitters.

### 10.5 Required GameObjects and Inspector references (MainMenu scene)

| GameObject | Component | Inspector references |
|---|---|---|
| `MainMenuInstaller` | `MainMenuInstaller` | view = `MainMenuCanvas`; since D59 stage = `ModelStage`, categories = `CategoryCatalog`, bins = `BinsDecor/Bin1..4` (section 10.10); since D93 lastJourneyLevel = `Data/Levels/Level_3.asset` |
| `ModelStage` (D59) | `ModelStage`, children `KeyLight`, `FillLight`, `BackLight` | a copy of the Gameplay stage (config, effects, lights) for the menu's live 3D bins |
| `PostVolume`, `Main Camera` (D59) | `Volume` (global, `MenuPostProfile`); camera with Post Processing on, `MenuPostView`, culling mask without `Models3D` | section 10.10 |
| `MainMenuCanvas` | `MenuIdleMotion` (v1.4, D37) | title = `Title`; bins = `BinsDecor/Bin1..4` (pivot at the bottom centre, so they rock on the ground; since v1.5 240 × 240 showing the 3D bin pictures `Art/Bins/Bin_<category>.png`, section 5.9); playButton = `MenuButtons/PlayButton`'s `HoverFeedback`; titleFloatPixels 6, titleFloatSeconds 4, wiggleEverySeconds 3–5, wiggleDegrees 6, wiggleSeconds 0.6, pulseEverySeconds 4 |
| `MainMenuCanvas` | `MainMenuView` | playButton = `MenuButtons/PlayButton`; howToPlayButton = `MenuButtons/HowToPlayButton`; creditsButton = `IconButtons/InfoButton`; recyclingGuideButton, achievementsButton, leaderboardButton, settingsButton = `IconButtons/…`; quitButton = `QuitButton`; versionLabel = `VersionLabel`; journeyButton, challengeButton = `MenuButtons/JourneyButton`, `MenuButtons/ChallengeButton` (D93); creditsPanel = `CreditsPanel`, creditsCloseButton = `CreditsPanel/Card/CloseButton`, creditsScroll = `CreditsPanel/Card/Scroll` (D82) |
| `IconButtons` | `RectTransform` | top right, at (−30, −30), 700 × 130 since D82 (was 560). The five icons are 110 × 110, 140 px apart: i at −625, book −485, trophy −345, podium −205, gear −65 |
| `IconButtons/InfoButton` (D82) | a copy of `SettingsButton` | `Icon` = `Art/UI/Px_IconInfo.png` (Figma); `Tooltip/Label` key `menu.credits` |
| `CreditsPanel` (D82, saved **off**) | first a copy of the mode choice's panel (removed by D93; *Build credits* now rebuilds it from itself): `Image` (55 % black, blocks clicks), `CanvasGroup`, `PopupPanel` (card = `Card`) | `Card` 1240 × 740 at y −40 → `TitlePlate/Title` (`credits.title`), `Scroll` (`ScrollRect`) with `Viewport` and `Scrollbar`, `CloseButton` (10.15) |
| `IconButtons/RecyclingGuideButton`, `AchievementsButton`, `LeaderboardButton`, `SettingsButton`, and `QuitButton` | `Image` (`PH_Circle`, #8FC9E6), `Button`, `UiClickSound`, `HoverFeedback` (tooltip = its `Tooltip`) | children: `Icon` (`PH_Question` / `PH_Trophy` / `PH_Podium` / `PH_Gear` / `PH_Cross`, #263D4C); `Tooltip` (off by default) → `Label` with `LocalizedText` (`menu.recyclingGuide` / `menu.achievements` / `menu.leaderboard` / `menu.settings` / `menu.quit`) |
| `TitlePlate` (the logo, D83) | `Image` (Tiled `Px_Cardboard`, material `M_UiShadowed`), `HorizontalLayoutGroup`, `ContentSizeFitter`, `UiSoftShadow`; rotated −1.5°, scale 0.8 | children `Title` (TMP "Recreo", `PermanentMarker SDF`, 156 pt, ink #2C1E12), `Arrows` (`Px_TitleArrows`), `TapeLeft`, `TapeRight` (cream Images, no sprite); centre anchor at y ≈ 248. `MenuIdleMotion.title` = `TitlePlate` (10.16) |
| `MenuButtons/PlayButton` (D93) | `Image` (green `Px_Box`), `Button`, `UiClickSound`, `UiSoftShadow`, `HoverFeedback` (1.06, tooltip = its `Tooltip`) | children: `Label` (`menu.play`, switched off), `Icon` (`Px_IconPlay`, cream, 110 × 110 at (0, 3)), `Tooltip` (off; a copy of the Settings button's, at Play's right edge, (16, 0), 170 × 50, its `Label` key `menu.play`) |
| `MenuButtons/JourneyButton`, `MenuButtons/ChallengeButton` (D93, saved **off**) | instances of `UI_Button.prefab`: `Image` (Journey green `Px_Box` #337444, Challenge kraft `Px_Card`), `Button`, `UiClickSound`, `UiSoftShadow`, `HoverFeedback` (1.06) | 270 × 150 at (−145, −20) and (145, −20); `Icon` at (0, 20) (Journey `Px_IconPlay` 88 px cream, Challenge `Px_IconTrophy` 60 px ink); `Label` along the bottom (Archivo ExtraBold caps, 22–30 pt; `menu.journey` cream, `menu.challenge` ink). The mode card (`ModePanel`) was here until D93 |

`PlayButton` and `HowToPlayButton` are copies of `UI_Button.prefab`. **Since 23 Nov 2026 they are the same size** (the supervisor's request): both 560 × 150 with their label auto-sized up to 84 pt; How to Play sits 30 units below Play (anchored y −20 and −200); only the colour (yellow Play, blue How to Play) tells them apart. Since D72 Play is green, and since D93 it shows only its icon. To change it yourself: open MainMenu (Recreo → Tools → Menu screens → Preview: Main menu), select `MenuScreens/Screen_MainMenu/MainMenuCanvas/MenuButtons/HowToPlayButton`, set its Rect Transform's Width and Height, and its child label's Auto Size Max on the TextMeshPro component, then save the scene. The four icon buttons were **unpacked**
(no longer linked to the prefab), because their children had to change, which a prefab copy doesn't allow.
So restyling `UI_Button` doesn't change them.

### 10.6 Version label

The main menu shows the game's version at the bottom left ("v0.8.1"). `MainMenuController` builds it with
`text.Format("menu.version", Application.version)`, and `Application.version` is whatever is typed in
**Player Settings → Version**. Nothing in the code needs to change for a new version (decision D23).

**Current values (26 Dec 2026):** Version **0.9.8**, Android Bundle Version Code **24**. (Before: 0.9.7 and 23, 26 Dec; 0.9.6 and 22, 25 Dec; 0.9.5 and 21, 24 Dec; 0.9.4 and 20, 23 Dec; 0.9.3 and 19, 23 Dec; 0.9.2 and 18, 23 Dec; 0.9.1 and 17, 22 Dec; 0.9 and 16, 22 Dec; 0.8.4 and 15, 19 Dec; 0.8.1 and 12, 6 Dec; 0.8 and 11, 4 Dec; 0.7 and 10, 2 Dec.)

**Renumbered on 2 Dec 2026 (D87):** the game is a beta, so the first number is 0 until the finished game (the developer's mapping: v0.1 = v1.0–v1.1, v0.2 = v1.2–v1.3, v0.3 = v1.4–v1.5, v0.4 = v1.6, v0.5 = v1.7, v0.6 = v1.8, v0.7 = the beta). The old numbers still appear in commit messages, the tag `v1.8-beta-fallback` and older notes; the table below gives both.

**How the label looks (D87):** Saira Stencil One (the kit's title font) at 34, letter spacing 4, cream `#F6EBD6` with an ink outline, 28 × 24 units in from the bottom-left corner, no box. The outline comes from the saved TMP material preset `Art/Materials/Fonts/SairaStencilOne SDF Version Outline.mat` (a copy of the font's material with Outline on: width 0.24, colour ink `#2A1D11`, face dilate 0.12 so the cream letters stay thick). A **material preset** is how TextMesh Pro gives one label an outline or shadow without changing every text that uses the font. To restyle it, change the values in `CardboardKitTool.VersionLabel` and run Recreo → Tools → UI kit → **Version label (MainMenu, open scene)** with `MainMenu` open; or select `MainMenuCanvas/VersionLabel` and change it in the Inspector, then save the scene.

**Since 4 Nov 2026 (D60)** the label's text is also saved in the scene ("v0.8.1"), so Edit Mode shows the right
version. When you change Player Settings → Version, also change `MainMenuCanvas/VersionLabel`'s text in the
`MainMenu` scene. `ContentTests` fails until the two match.

| Version | Date | What it contains |
|---|---|---|
| v0.1 (was v1.0) | 7 Oct 2026 | First playable prototype |
| v0.1 (was v1.1) | 11 Oct 2026 | Adults 18+, four Malaysian bins, timer, achievements, Malay / English, facts |
| v0.2 (was v1.2) | 11 Oct 2026 | Contamination rate, Recycling Guide, Challenge mode, real-life settings, harder levels |
| v0.2 (was v1.3) | 17 Oct 2026 | New main menu, lower bins, items that appear and disappear (feedback at the bins, names on hover, countdown, streak), item photos, sound effects |
| v0.3 (was v1.4) | 29 Oct 2026 | Music, UI animation and Reduce animations, personal bests and ranks, bin meters, Challenge combo and golden item, nickname and leaderboard, pause Restart and Settings, sound sliders |
| v0.3 (was v1.5) | 29 Oct 2026 | 3D items and bins (spinning items, a timer outline, bin lids), six items swapped, the Blender pictures, contamination rate and bin meters removed, golden items shorter-lived |
| v0.4 (was v1.6) | 31 Oct 2026 | End Game in the pause menu, the nickname asked on the Challenge end card (Change nickname removed), the Skill check quick-time event (replacing the first Perfect drop), Mystery items, Freeze with its meter, Rescue a missed item |
| v0.5 (was v1.7) | 4 Nov 2026 | Visual effects and toon styles (D58, D60, D61), the menu look (D59), the Freeze liquid meter, bin glows, full bins (D62–D65), 3D dioramas (D66) |
| v0.6 (was v1.8) | 28 Nov 2026 | Camera moves and the one-scene menu (D69, D70), the Universal Renderer (D71), the cardboard UI (D72), the walkable town (D76–D80), the tutorial (D81) |
| v0.7 | 2 Dec 2026 | Renumbered (D87), the version label in cream stencil text, then this week's features (credits, logo, click ripple, cursors, bin labels, batch contamination, the sky island) |
| v0.8 | 4 Dec 2026 | **The beta builds** (Windows and Android), the game frozen for the beta: everything up to Iteration 69 (the tutorial's sky island and the player figure v3) |
| v0.8.1 | 6 Dec 2026 | **The builds for the supervisor** (Windows and Android): v0.8 with the first beta fix, the tutorial's hold-to-skip (D90, F7), the player figure v3.2, and the credits' real names (Iteration 72) |
| v0.9 | 22 Dec 2026 | The obstacles, longer levels, the new character, the painted look and the graphics settings (Iterations 90–103) |
| v0.9.1 | 22 Dec 2026 | v0.9 with the sources on four Recycling Guide cards corrected (Iteration 104) |
| v0.9.2 | 23 Dec 2026 | No more gliding, a tougher cat and passer-by, the ending card (D124), waste items that look used and eight new names (D125) (Iterations 105–108) |
| v0.9.3 | 23 Dec 2026 | Fixes in the town and the tutorial, a bench to sit on, the 12th achievement and a more detailed town (D126) (Iteration 109) |
| v0.9.4 | 23 Dec 2026 | Five bugs fixed, a lighter game (less memory, fewer pictures drawn), Claude in the credits (D127) (Iteration 110) |
| v0.9.5 | 24 Dec 2026 | The hint card that stops the game, pictures in the list of mistakes (D128) (Iteration 111) |
| v0.9.6 | 25 Dec 2026 | The talk with Amy in the town (D129) (Iteration 112) |
| v0.9.7 | 26 Dec 2026 | Amy's shoulders and chin fixed, clearer replies in the talk, her Malay lines softer (Iteration 113) |
| v0.9.8 | 26 Dec 2026 | The player, Amy and the cat repaired and made lighter; Level 1's fact with the 2025 recycling rate; one of Amy's excuses answered correctly (Iteration 114) |

**How to change the version yourself:**
1. In Unity, open **Edit → Project Settings…** and pick **Player** in the list on the left.
2. At the top of the Player page, find **Version** (just under Company Name and Product Name). Type the new number
   without the "v", for example `0.8`. This one field is used by every platform (Windows, Web and Android).
3. **Android only:** click the Android tab (the robot icon), open **Other Settings**, and under *Identification*
   raise **Bundle Version Code** by one (4 → 5). Android refuses to install an update whose code isn't higher than
   the one already installed. It is never shown to players.
4. Save with **File → Save Project** (Project Settings are saved to `ProjectSettings/ProjectSettings.asset`).
5. Press Play in `MainMenu` and check the bottom-left label shows the new number. Builds made after this carry the
   new version too.
6. Record it: add a row to the version table in `DEVELOPMENT_LOG.md` §A3 (and to the table above).

**When to use which number:** go up by 0.1 (0.7 → 0.8) for a set of changes you would show your supervisor or
testers; 1.0 is the finished game (D87: below 1.0 means a beta). There is no need to change the version for every
small fix: change it when you make a build for other people, so the label tells you which build they played.

**How to make a Windows build (the .exe) yourself** (the v1.6 build for the lecturer was made this way on 31 Oct 2026):
1. Save the open scene (**File → Save**), and check the version (above).
2. **File → Build Profiles** (Unity 6), pick **Windows**, and check the **Scene List** has all 3 scenes ticked, with
   `MainMenu` first (MainMenu, Gameplay, Challenge; since D70 the other menu screens, and since D115 How to Play, are
   panels of MainMenu).
3. Click **Build**, make an empty folder such as `Builds/Windows_v0.8`, and name the file `Recreo.exe`. It takes about
   a minute and a half. `Builds/` is ignored by Git, so builds are never committed.
4. The game is the **whole folder**, not just the .exe: `Recreo.exe`, `Recreo_Data`, `UnityPlayer.dll`,
   `UnityCrashHandler64.exe`, `MonoBleedingEdge` and `D3D12`. Leave out `Recreo_BurstDebugInformation_DoNotShip`
   (Unity's own note says not to ship it). Zip the rest and send the zip.
5. Tell the tester: unzip everything first, then run `Recreo.exe`. The game isn't signed, so Windows may say "Windows
   protected your PC": click **More info → Run anyway**. Alt+Enter switches between full screen and a window.
6. A build keeps its own saved progress (the registry key `HKEY_CURRENT_USER\Software\DefaultCompany\Recreo`),
   separate from the Editor's, so your Editor progress isn't in it and the tester starts fresh.
7. Record it in `DEVELOPMENT_LOG.md` (§A1 build targets, §A3 Current status).

**The same from a terminal** (v0.9.5 was made this way on 24 Dec 2026, with the Editor open and not in Play Mode). A
*CLI* is a program you control by typing commands; the Unity CLI sends them to the open Editor:
- `unity command build run --target StandaloneWindows64 --output-path Builds/Windows_v0.9.5/Recreo.exe --confirm true`
  (for Android: `--target Android` and a path that ends in `.apk`). It answers at once and builds in the background.
- `unity command build status` says building or completed, with the size, the time and the errors. The error from the
  NiloCat example shader is old and harmless.
- After a switch to Android, wait until the scripts have compiled. Otherwise the build is refused ("Scripts are compiling").
- An Android build leaves the Editor on Android. Go back with `unity command build.target switch --target
  StandaloneWindows64 --confirm true`.

**How to make an Android build (the .apk) yourself** (the v0.8 beta build was made this way on 4 Dec 2026, from code
with `BuildPipeline.BuildPlayer`; the menus do the same):
1. Save the open scene and check the version and the Bundle Version Code (above).
2. **File → Build Profiles**, pick **Android** and press **Switch Platform** if it isn't the active one (a few minutes
   of re-importing). Check the same 3 scenes are ticked, `MainMenu` first.
3. In the profile, leave **Build App Bundle (Google Play)** off (an .apk installs by hand; an .aab is only for the Play
   Store) and **Development Build** off. Player Settings already has IL2CPP, ARM64 and the package `com.recreo.game`.
4. Click **Build** and save it as, for example, `Builds/Android_v0.8/Recreo_v0.8.apk`. It takes about 9 minutes (IL2CPP
   turns the C# into C++ first). Ship only the .apk; the `_BackUpThisFolder_ButDontShipItWithYourGame` and
   `BurstDebugInformation_DoNotShip` folders stay with you.
5. Install it: copy the .apk to the phone and open it (allow installing from unknown sources when asked), or with the
   phone plugged in and USB debugging on, `adb install -r Recreo_v0.8.apk`. Without a custom keystore Unity signs it
   with its debug key: fine for testers, not for the Play Store.
6. The build reports a shader error from the third-party NiloCat Toon Lit style (`LODFadeCrossFade`): harmless, the game
   doesn't use that style (§10.6 note, `DEVELOPMENT_LOG.md` Iteration 70).

**If the label is wrong:** it still shows the old number → the project wasn't saved, or the Editor was in Play Mode
when you typed (Play Mode changes to Project Settings are kept, but check the field after stopping). It shows
`menu.version` → the text key is missing from a string table (`ContentTests` would fail).

### 10.7 Design decisions, limits and failure cases

- **Play goes straight to the walkable town** (D93, 10 Dec 2026; before it Play asked for a mode first). A new player
  is not asked to choose between modes they don't know yet; the choice appears once Level 3 is finished, as two tiles
  in Play's place (10.19).
- **Corner icons for the less-used screens.** Because "?" usually means help, every icon shows its name on
  hover.
- **Grow on hover** as well as the existing colour tint (a slight darkening): a size change is easier to
  notice.
- **Limitation:** on touch screens the icon names only appear while the icon is pressed.
- **Limitation:** there is no keyboard or controller navigation (for example, Esc doesn't close the
  credits).
- **Failure case:** if `playButton` or another required button is empty in the Inspector, `MainMenuView.Awake`
  throws a `NullReferenceException` and no menu button works. An empty `journeyButton` or `challengeButton`, or an empty
  Last Journey Level on the installer (it warns), only means the tiles never show and Play stays (10.19).

### 10.8 How to test and debug

1. Play from `MainMenu`: Play (only the triangle) in the centre, Cara Bermain under it, five square icons at the top
   right, an X at the bottom right, the version at the bottom left.
2. Move the mouse over each icon: it grows and shows its name.
3. Hover Play: it grows and shows "Main" / "Play" to its right. Play → the walkable town (the tutorial on a device
   that has not seen it).
4. With Level 3 finished: Kembara and Cabaran stand in Play's place; Kembara → the town, Cabaran → Challenge, its Menu
   → back here. Reset progress in Settings → back to the one Play.
5. In a level, Pause and hover Resume: it still grows while the game is paused.
6. **i** → the credits pop in at the top of the list; scroll with the wheel or by dragging; X closes them (10.15).

| Problem | Check |
|---|---|
| Play does nothing | `MainMenuView.playButton` is assigned; Console for a `NullReferenceException` |
| The tiles never show after Level 3 | `MainMenuInstaller` → Last Journey Level = `Level_3` (a warning when empty); `MainMenuView` → Journey Button and Challenge Button; run *Main menu: Play, Journey and Challenge* (10.19) |
| **i** does nothing | `MainMenuView.creditsButton` and `creditsPanel` are assigned (run Recreo → Tools → Credits → Build credits) |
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
| The "i" button in the icon row; a click opens the credits (English), the list scrolls to its end, X closes them; no console errors (D82) | ✅ 2 Dec 2026 (Play, simulated clicks, screenshots) |
| The credits in Malay, the mouse wheel and a finger drag on the list, a phone's 19.5:9 screen (D82) | ⚠️ |
| (D93) No personal bests: one icon-only Play and no tiles; the tiles switched on from code (`ShowModes(true)`), both labels 30 pt; Settings and back brings the one Play back; Play opens the town; no console errors | ✅ 10 Dec 2026 (Play, English, screenshots) |
| (D93) The first Play opening the sky island, the Challenge tile's round trip, Play's hover label, the tiles after a real Level 3 finish, Malay, a phone | ⚠️ |
| The new menu in Malay (the Editor was set to English during the test) | ⚠️ |
| Press feedback on a touch screen | ⚠️ |

### 10.10 Menu look: shadows, backdrop, 3D bins, post-processing (D59)

**Purpose.** The developer asked (3 Nov 2026) for the menus to look more polished too, with every effect switchable in
the Configuration window, and for it not to get in the way of replacing the placeholder UI and backgrounds later. Four effects on
**every menu screen** (Main menu (with its mode choice until D93), How to Play, Recycling Guide, Achievements, Leaderboard,
Settings), not in the levels or Challenge (their HUD, pause and results cards are unchanged):

| Effect | What you see | How it works |
|---|---|---|
| **Soft UI shadows** | A soft shadow under every button, icon button, pop-up card, list row and Recycling Guide card; a soft shadow under every screen title | `UiSoftShadow` adds one extra quad to the element's own mesh, drawn first (behind), which the `Recreo/UI/Shadowed` material draws as a soft rounded rectangle (sliced pictures: buttons, cards, rows) or as a blurred copy of the picture (simple pictures: circles, icons, any irregular art). Titles use TextMeshPro's own underlay (`UiTextShadow`) |
| **Backdrop** | The screen's corners gently darker (vignette) and a soft light-to-dark gradient, over the background but under the buttons | `BackdropView` on a full-screen `Backdrop` RawImage placed just after the scene's `Background` (and the main menu's `Ground`), drawn with `Recreo/UI/Backdrop` |
| **Menu 3D bins** | The main menu's four bins are the live 3D bins, with toon shading, studio lighting and a soft shadow (D58); when a bin wiggles its lid pops open | A `ModelStage` in `MainMenu` (a copy of the Gameplay one); `MenuBinView` on each `BinsDecor/Bin1..4` rents its bin; `MenuIdleMotion` calls `PopLid` when it wiggles a bin |
| **Post-processing** | Slightly more contrast and colour, and a soft bloom on the brightest parts | Each menu canvas is drawn by the scene's camera (*Screen Space – Camera*) so URP post-processing reaches it; a global `PostVolume` uses `Art/PostProcessing/MenuPostProfile.asset` (Color Adjustments: contrast +8, saturation +4; Bloom: threshold 0.95, intensity 0.3; Vignette: present but off, because the backdrop has one); `MenuPostView` on the camera switches it |

All on by default. The switches and values are in `Data/Config/UiLookConfig.asset`, shown in the Configuration window's **Menu Look**
tab together with the profile (each post-processing effect has its own checkbox there). Post-processing also needs
the main camera's **renderer** to carry *Post Process Data*: since 21 Nov 2026 that renderer is `RendererMain` (D71,
§10.13; before, the 2D Renderer), and `ContentTests` fails if its data is missing.

**Why it won't get in the way of the final art.** Every effect reads whatever is there while the game runs:
- the shadows take each element's own picture and size, so a new button sprite gets a matching shadow;
- the backdrop draws no picture of its own, so any background can go underneath;
- post-processing works on the finished screen.

Things to know when the final art arrives:
- if the new art already has shadows or a vignette drawn into it, switch the matching effect off (or remove
  `UiSoftShadow` from those elements);
- re-tune Color Adjustments once the final colours exist;
- after rebuilding a screen (new objects instead of new sprites), run **Recreo → Tools → Apply menu look to open
  scene** again.

**Scripts and assets**

| File | Layer | Responsibility |
|---|---|---|
| `Data/UiLookConfig.cs` (+ `Data/Config/UiLookConfig.asset`) | Data | The switches and values (shadows, text shadows, vignette, gradient, menu 3D bins and their size and lid time, post-processing and its profile), tooltips and ranges, read live |
| `Systems/SystemsInstaller.cs` | Installer | Since D59 also registers the `UiLookConfig` asset (its **Ui Look** slot) as a service in `Awake` |
| `Common/UiSoftShadow.cs` | View helper (`BaseMeshEffect`) | Adds the shadow quad to its element's mesh (`ModifyMesh`); checks the config every `LateUpdate` and rebuilds the mesh only when a value changes; switches on the canvas's extra texture channels the shader needs; puts the `M_UiShadowed` material on its element |
| `Common/UiShadowGeometry.cs` | Pure maths (static) | Which shape (`AutoShape`), the corner radius from a sliced picture's border (`CornerRadius`), the texture coordinates past a picture's edge (`Uv`), the blur in texture units (`UvRadius`); unit tested |
| `Common/UiTextShadow.cs` | View helper | Turns TextMeshPro's underlay on or off in the text's own material copy and sets its colour, offset and softness |
| `Common/BackdropView.cs` | View helper | Sets the backdrop material's gradient and vignette values from the config every frame; hides itself when both are off |
| `Common/MenuPostView.cs` | View helper | On the menu camera: switches its post-processing and the Volume's weight from the config, and gives the Volume the config's profile |
| `MainMenu/MenuBinView.cs` | View | One decorative bin: since D60 `Show(stage)` hands its permanent rig to the stage (`AdoptRig`); before, `Show(stage, model)` rented the 3D bin; shows it or the still picture by the switch; `PopLid()` opens the lid, holds it (Lid Pop Seconds) and closes it, on real time |
| `MainMenu/MainMenuInstaller.cs` | Installer | Since D59 also: hands each `MenuBinView` its category's model from `CategoryCatalog` (optional slots **Stage**, **Categories**, **Bins**) |
| `MainMenu/MenuIdleMotion.cs` | View helper | Since D59: the optional **Bin Views** slot; a wiggling bin also pops its lid |
| `Art/Shaders/UiShadowed.shader` (`Recreo/UI/Shadowed`) + `M_UiShadowed.mat` | UI shader | Draws the element like Unity's default UI shader, and the shadow quad by its mark: 1 = rounded rectangle (a signed distance, below), 2 = blurred picture (21 samples, nothing outside the picture's own texture rectangle) |
| `Art/Shaders/Backdrop.shader` (`Recreo/UI/Backdrop`) + `M_Backdrop.mat` | UI shader | The gradient and the vignette in one pass |
| `Art/PostProcessing/MenuPostProfile.asset` (in `Data/Config` until 4 Nov) | URP Volume profile | Color Adjustments, Bloom, Vignette (off) |
| `Editor/MenuLookTool.cs` | Editor tool | **Recreo → Tools → Apply menu look to open scene** (canvases to the camera, camera post-processing, `PostVolume`, `MenuPostView`, `Backdrop`, shadows on every button picture and every `Card`, text shadows on every `Title`; adds only what is missing, then saves); **Recreo → Tools → Add menu shadow to selected prefabs** |

**Execution flow**

```
Game start → Bootstrap → Systems prefab → SystemsInstaller.Awake → Services.Register(UiLookConfig)
A menu scene loads
  Canvas (Screen Space – Camera) is drawn by Main Camera, which has post-processing on
  MenuPostView.LateUpdate: camera post-processing = Post Processing switch; PostVolume weight 1 or 0
  BackdropView.LateUpdate: gradient colours and vignette from the config (0 strength when switched off)
  UiSoftShadow.LateUpdate: any shadow value changed? → graphic.SetVerticesDirty()
    → Unity rebuilds the element's mesh → UiSoftShadow.ModifyMesh:
       bounds of the element's own vertices → a quad grown by softness + spread, moved by the offset
       sliced picture (or none): mark 1 + point, half size, corner radius, softness
       simple picture:           mark 2 + texture coordinates carried past the edges, blur radius, picture rectangle
       the shadow quad first, then the element → drawn behind it, in one draw call with it
  UiTextShadow.LateUpdate: underlay on/off and its values when they change
Main menu only
  MainMenuInstaller.Start → each MenuBinView.Show(stage, category's BinModel) → ModelStage.RentBin
  MenuBinView.LateUpdate: 3D bin or still picture by the switch; its size = Bin Size × Menu Bin Scale
  MenuIdleMotion: picks a bin to wiggle → binViews[i].PopLid()
```

**The rounded-rectangle shadow (a signed distance).** For each pixel of the shadow quad the shader works out how far it
is from the edge of a rounded rectangle the size of the element (negative inside, positive outside), and turns that
distance into darkness with a soft step `Softness` pixels wide. So the edge is equally soft all round and the corners
are round, whatever the element's size, with no picture needed.

**Required objects and Inspector references (each menu scene, set by the tool)**
- `Main Camera`: Render Post Processing on; `MenuPostView` → Volume = `PostVolume`.
- `PostVolume` (scene root): `Volume`, Global, Profile = `MenuPostProfile`.
- The canvas: Render Mode *Screen Space – Camera*, Render Camera = `Main Camera`, Plane Distance 10.
- `Backdrop` (canvas child, just after `Background` / `Ground`): `RawImage` (raycast off), `BackdropView` → Backdrop
  Material = `M_Backdrop`. Since 8 Nov 2026 (D66) the main menu's `Diorama` picture sits just above it (the diorama
  is already softened, and the backdrop's gradient over it washed it out), so on the main menu the backdrop shows only
  when dioramas are off (section 5.29).
- Every button's picture and every `Card`: `UiSoftShadow` → Shadowed Material = `M_UiShadowed` (Shape Auto, Corner Radius
  −1 = from the picture, Strength 1). The list-row prefabs `UI_AchievementRow`, `UI_LeaderboardRow`, `UI_CategoryCard`
  (root) and `UI_GuideCard` (its `Background`) have it on the prefab. `UI_Button` itself does not, because it is also
  used in the pause and results cards; the menu copies have it as a scene override.
- Every `Title`: `UiTextShadow`.
- `MainMenu` only:
  - `ModelStage` (with `KeyLight`, `FillLight`, `BackLight`, as in Gameplay);
  - `Main Camera`'s culling mask leaves out `Models3D`;
  - `BinsDecor/Bin1..4`: `MenuBinView` (Category; Model = child `Model`, RawImage 320 × 400 anchored bottom centre;
    Shadow = child `Shadow`, `ModelShadowView`, Is Bin on);
  - `MainMenuInstaller` → Stage, Bins = the four (since D60 each `MenuBinView` has its **Rig**, a permanent
    `ModelRig` under `ModelStage/MenuBinRigs`; the Categories slot is gone);
  - `MainMenuCanvas` → `MenuIdleMotion` → Bin Views = the four, in the same order as Bins.
- `Systems.prefab` → `SystemsInstaller` → Ui Look = `UiLookConfig`.

**Since D60 (4 Nov 2026): what Edit Mode shows.** The developer reported that Edit Mode showed a white screen and
"v1.5". Two causes:
- the Backdrop and the menu bins' Model and Shadow were RawImages with no texture, which Unity draws as plain white
  boxes;
- the version label was plain scene text that only Play replaced.

Now everything is saved in the scene and its assets:
- **Backdrop:** each scene's `Backdrop` RawImage has `M_Backdrop` saved on it (its values match `UiLookConfig`'s
  defaults). `BackdropView` makes its live copy in Play.
- **Menu bins: permanent rigs.** `ModelStage/MenuBinRigs/BinRig_<Category>` (`ModelRig`) is built by **Recreo → Tools →
  Rebuild main menu bin rigs**. Each rig is an instance of the bin's FBX (a prefab instance, so a new export with the
  logos updates it), a `Pivot`, and an orthographic `Camera` drawing into a saved
  `Art/RenderTextures/RT_MenuBin_<Category>.renderTexture` (640 × 800, 4× MSAA, mipmaps). Each `MenuBinView`'s
  `Model` and `Shadow` RawImages show that texture. In Play, `MainMenuInstaller` → `MenuBinView.Show(stage)` →
  `ModelStage.AdoptRig(rig)`, which applies the toon style; nothing is created. The still picture (the bin's `Image`)
  is saved switched off; it shows only with Menu 3D Bins off. Since 8 Nov 2026 the play field's bins have rigs too
  (section 5.9, *Permanent bin rigs*), built by the same code (`BuildBinRig`).
- **Lighting:** the main menu scene's own ambient light is set to `PlayFieldConfig.Ambient`, so Edit Mode is lit like
  Play. Edit Mode shows the models' own materials; the toon style is applied in Play.
- **Soft UI shadows** also show in Edit Mode. `UiSoftShadow` runs in Edit Mode (`[ExecuteAlways]`) and gets the config
  from `UiLookSource`: the service in Play, the asset through the Editor in Edit Mode. The canvases' extra texture
  channels and every shadowed element's `M_UiShadowed` material are saved in the scenes.
- **Titles** use a saved TextMeshPro material preset with the shadow (`Art/Materials/Fonts/<font> Title Shadow.mat`),
  which `UiTextShadow` adjusts in Play.
- **Version text:** saved as "v1.6". `ContentTests` fails if it no longer matches Player Settings → Version (section
  10.6).

The play field (Gameplay, Challenge) still rents its slots at run time, because its items are spawned at random.

**Lesson (4 Nov):** `ModelRig` draws itself once in Edit Mode so its texture isn't empty after the Editor starts.
Calling `camera.Render()` directly in `OnEnable` during a script reload ran before URP was ready. That broke URP for
the whole session: a black Game view and endless "Blitter is already initialized" errors. It now waits
(`EditorApplication.delayCall`) and draws only if the pipeline is running; a script recompile cleared the broken
state.

**Design decisions and limits**
- **The shadow lives in the element's own mesh,** not in a separate object. A separate object would have to sit
  before the element in the hierarchy, which upsets layout groups, lists and the code that counts their children.
  This way the shadow scales with a hover, fades with a CanvasGroup and needs no extra draw call.
- **Two shapes,** because a sliced button stretches its middle: blurring its picture would only blur the corners. A
  computed rounded rectangle gives an even soft edge; any other picture is blurred as it is.
- **Screen Space – Camera on the menus only.** Post-processing can't reach an Overlay canvas. The menus have no
  drag-and-drop except How to Play's practice item, which moves by `delta ÷ scaleFactor` and works the same in camera
  mode. The levels and Challenge stay Overlay (their 3D works differently, D58). The scene fade and the toasts (the
  Systems overlay) stay Overlay, so they are drawn on top, unprocessed.
- **No tonemapping** in the profile, so the UI's colours stay as designed apart from the small grading. **Saturation
  was lowered from +10 to +4** on the first look (3 Nov), because the 3D bins' yellow label looked neon.
- **The backdrop sits under the main menu's bins,** so the corner vignette doesn't darken them. It was put after
  `Ground` (not just after `Background`) so the vignette covers the whole scenery evenly.
- **Not covered by the tool:** the Recycling Guide's detail panel and other panels not named `Card` (add a
  `UiSoftShadow` by hand if wanted), Toggles and Sliders (Settings).
- **Cost:** the menus now draw through post-processing (one extra full-screen pass or two) and the main menu has four
  bin cameras. Fine on the PC; **not yet measured on a phone or in the Web build.**
- **Failure cases:**
  - the Systems prefab's Ui Look slot empty → a warning, and the menus show no effects;
  - a shadow on an element whose canvas doesn't pass the extra texture channels → `UiSoftShadow` switches them on
    by itself;
  - a canvas left on Overlay → no post-processing on it (`ContentTests` catches it);
  - a material other than `M_UiShadowed` on a shadowed element → the shadow quad draws as a flat coloured box (put
    `M_UiShadowed` back, or remove the component).

**How to test**
1. Play from the main menu and open **Recreo → Configuration → Menu Look**.
2. Switch each of **Ui Shadows**, **Text Shadows**, **Vignette**, **Gradient**, **Menu 3D Bins** and **Post Processing**
   off and on: the menu changes at once. Watch a bin wiggle: its lid pops open.
3. Open the mode choice, then each menu screen: the shadows, backdrop and post-processing are on all of them.
4. In the profile, untick Bloom or Color Adjustments to see each one alone.
5. After replacing a menu screen's art, run **Recreo → Tools → Apply menu look to open scene**.

**Debugging**
- *No effects anywhere:* `Systems.prefab` → `SystemsInstaller` → Ui Look is empty (Console warning), or the switch is off.
- *A button without a shadow:* it has no `UiSoftShadow`, or its picture's alpha is 0 (the tool skips invisible pictures).
- *A shadow drawn as a hard box:* the element's material isn't `M_UiShadowed`.
- *No post-processing on a screen:* its canvas is still Overlay, or the camera has no `MenuPostView`; run the tool.
- *Flat bins on the main menu:* `MainMenuInstaller` → Stage or Categories empty, or Menu 3D Bins off.

| Check | Status |
|---|---|
| The shape choice, corner radius, texture coordinates past the edge, blur radius; the config ships with the effects on and no post-processing without a profile | 🧪 (`UiLookTests`, 6) |
| The config and its profile; the Systems service slot; every menu scene's camera-drawn canvas, `MenuPostView`, `Backdrop`; four `MenuBinView`s | 🧪 (`ContentTests`) |
| Main menu with all effects: soft shadows under buttons and icons, the title's shadow, vignette and gradient, live 3D bins, colour grading | ✅ 3 Nov 2026 (screenshots, all on and all off) |
| The mode choice pop-up: card and button shadows; a bin's lid popping during its wiggle | ✅ 3 Nov 2026 (screenshot) |
| How to Play, Recycling Guide (card shadows), Achievements, Leaderboard, Settings: titles, buttons, backdrop, post-processing | ✅ 3 Nov 2026 (screenshots) |
| All six switches off during play, then on again | ✅ 3 Nov 2026 (main menu screenshots) |
| No Console errors on the menu screens | ✅ 3 Nov 2026 |
| A real click, hover and the How to Play practice drag with the camera-drawn canvas | ⚠️ |
| The achievement and leaderboard rows' shadows close up; the Settings confirm pop-up | ⚠️ |
| Reduce animations (no wiggle, so no lid pop) | ⚠️ |
| Frame time on a phone and in the Web build | ⚠️ |

---

### 10.11 The UI kit: cardboard (D72, 23 Nov 2026; before it the pixel kit, D68)

**Since D108 (16–18 Dec 2026, §10.23)** every in-scope cardboard and paper UI piece (buttons, tick boxes, cards,
panels, HUD chips, Results badges, achievement/leaderboard rows, title plates, the main menu logo plate, hover
tooltips, the town hint bar and paper panels) uses crumpled cardboard / crumpled paper pictures, one per size, made
with Nano Banana (part 1 buttons on 16 Dec; part 2 cards/chips/plates/paper on 18 Dec in Antigravity). Only the
chalkboard skill check, sliders, dark tooltips, bin highlight, guide selected frame and bin pill keep the drawn kit
described here. Run this section's tools before the D108 tool, never after: they put the drawn boxes back.

**Purpose.** Every panel, button, icon and text of the game comes from one kit. Since 23 Nov 2026 it is Figma
direction V, **"Kotak Stensil"** (https://www.figma.com/design/DbXwJNShXhvWpHKIFiGp2E?node-id=25-2882): recycled cardboard like a shipping box, chosen by the
developer after asking for a mature look for adults and an intuitive one like the v1.8 cardboard mockup (D72; ARCS
**Relevance**, familiarity, and **Attention**). It replaced the pixel kit of D68 (14 Nov), whose files are archived in
`Archive/2026-11-23_pixel_ui_kit/`. The chalkboard skill check of D68 stays (the developer's choice), with the new
fonts.

**The look.** Kraft board #DFC497 with a dark brown edge #4E3A26, a 5-unit lip below and a dashed "cut line" just
inside the edge. Colours by meaning: **green** #2F6B3F = go (Play, Resume, Next level, Save), **blue** #2F5F8A = again or
learn (Retry, Restart, How to Play; the volume sliders), **red** #B23B2A = stop (End Game, Clear leaderboard, Confirm),
**kraft** = everything else (Menu, Back, Settings, the icon buttons, the mode cards until D93 and since then the Challenge tile, Reset progress), **gold** #E8B23E
for highlights and stars, light paper #F6EBD6 for the fact panel, the hint banner and the nickname box. Text in ink
#2A1D11 (muted #6A5642 for second lines); labels on green, blue and red buttons in cream #F6EBD6. Titles in **Saira
Stencil One** on cardboard plates (capitals, slightly spaced); everything else in **Archivo** (Medium, Bold for bold
text, ExtraBold in capitals for button labels). **Since D96 (13 Dec 2026) every text that was in Archivo Medium or
Bold is Patrick Hand** (bold text drawn bold) and the credits' headings Permanent Marker; only the button labels keep
Archivo ExtraBold (§10.21). The kit's tool still makes the Archivo font assets, and its *Add HUD chips* sizes the HUD's
chips from samples with even-width digits.

**The pieces.**

| Piece | Where | What it is |
|---|---|---|
| Sprite script | `ArtSource/UI/make_cardboard_ui.py` (outside Assets) | Draws each sprite 4× larger and scales it down (smooth edges). Run `python ArtSource/UI/make_cardboard_ui.py`; it overwrites the PNGs under their old names, so nothing needs rewiring. It prints each box's borders |
| Sprites | `Assets/_Project/Art/UI/Px_*.png` ("Px_" now just means "kit piece") | `Px_Box` (grey box, tinted by the game: its body is 235 grey, so a tint is divided by 0.92 to show the tint itself; the edge and cut line become a dark and a light shade of it), `Px_Card` and `Px_Cardboard` (kraft, used white), `Px_Paper` (light paper), all 64 × 69; `Px_Circle` (grey disc, tinted), `Px_Ring` (white ring, drawn Filled/Radial), `Px_HeartFull` (red) and `Px_HeartEmpty` (hollow kraft), 15 white line icons `Px_Icon*`, and `Px_Chalkboard` (still the v1.8 pixel art) |
| Import rule | `Editor/UiKitTool.cs` → `PixelUiImport` | Every `Art/UI/Px_*.png` becomes a sprite with its 9-slice borders (boxes, cards, plates and paper 22/27/22/22: left, bottom, right, top; the bottom holds the lip; chalkboard 24/30/24/24), no compression, bilinear filtering (point only for the chalkboard) and a full-rect mesh (needed for Tiled drawing) |
| Fonts | `Assets/ThirdParty/Archivo/` (Medium, Bold, ExtraBold), `SairaStencilOne/`, each with OFL.txt and SOURCE.md | SIL Open Font Licence |
| Font assets | `Art/Fonts/Archivo Medium SDF`, `Archivo Bold SDF`, `Archivo ExtraBold SDF`, `SairaStencilOne SDF` | TextMeshPro, dynamic; weight 700 of Archivo Medium is the real Bold face |
| Apply tool | `Editor/CardboardKitTool.cs` | Below |
| Title tool | `UiKitTool.PutTitlesOnCardboard` | Below |

**The commands (Recreo → Tools → UI kit; each is safe to run again and writes a value only where it differs, so prefab
instances in scenes keep inheriting from their prefab).**
1. *Create font assets*: the four font assets (skips existing ones).
2. *Apply the cardboard look (D72)* (`CardboardKitTool.ApplyAll`; *Report what the cardboard look would change* is the
   dry run): opens every prefab under `Assets/_Project`, then every scene in `Scenes/`, and
   - gives each tinted `Px_Box` its role from its v1.8 colour (table `BoxRoles`: yellow → green, mint → blue, coral →
     red, pale blue and grey → the kraft card, cream → paper, dark blue-grey → ink), with the mockup's exceptions by
     object name (`RoleByName`: EndButton red, ResetButton kraft, JourneyButton and ChallengeButton kraft, HowToPlayButton
     blue, NewBestBadge gold); a slider's fill and background become blue and a light kraft track;
   - draws boxes and cards **Tiled** (Sliced when smaller than 70 × 60);
   - moves texts from the pixel fonts to Archivo (a button's `Label` to ExtraBold in capitals, a mode card's `Name` to
     Bold) and Press Start 2P to Saira; colours a button's texts cream or ink by how dark its box is; moves other text
     colours to V's (table `TextColours`; HUD accents, chalk and white-on-dark texts keep theirs);
   - sets the colours the views apply at run time (table `Fields`: `ResultsView` stars, `LeaderboardView` rank badges,
     `GuideCardView` and `RecyclingGuideView` locked colours, `HudView` timer colours, `AchievementRowView`,
     `FeedbackView`, `SettingsView`); and wires `SettingsView`'s two label slots.
3. *Put titles on cardboard*: every text in the title font gets a `TitlePlate` parent (a Tiled `Px_Cardboard`, a
   Horizontal Layout Group, a Content Size Fitter) that grows with the text; since D72 also the headings of
   `UI_PausePanel` (Card and SettingsCard), `UI_ResultsPanel` and `UI_NicknamePanel` (table `PanelTitles`). The title is
   Saira in ink capitals, 128 on the main menu and 56 elsewhere, its line box trimmed (negative top and bottom margins)
   so the plate hugs the word. Since D83 (2 Dec 2026) the main menu's logo is in Permanent Marker, so this step (it
   only picks texts in the title font) leaves it alone; the logo has its own tool (10.16).
4. *Add HUD chips (Gameplay, Challenge)*: a kraft chip (`HUD/ScoreLabelChip`, `TimerLabelChip`, `LevelLabelChip`) just
   behind each label, sized for the longest text the label shows in either language ("Skor: 8888", "8:88",
   "Tahap 3"), aligned with the text (left, centre or right). A label saved off gets no chip (Challenge's level label,
   replaced by the hearts).
5. *Restyle the skill check overlay (chalkboard)*, *Add hearts to the Challenge HUD*, *Round Freeze buttons*: as in v1.8
   (§5.20, §6); they now use the Archivo fonts.

**Why some choices.** The sprites are redrawn under the old file names (not new files) so that every reference in every
prefab and scene stays valid. The chips are siblings of the HUD labels, not their parents, because `HudView` moves the
level label (`levelHome`) and switches labels on and off; a parent with a layout group would fight both. The tool
reloads its sprites and fonts after opening each scene, because opening a scene unloads assets the closed one used and
an old reference would no longer match; the pixel fonts are matched by name for the same reason.

*New concepts.* **Tiled** image: the corners stay fixed while the edges and the middle repeat, so the 20-unit dash
pattern keeps its rhythm on any size of button (a Sliced image would stretch the dashes). **Sibling order**: inside a
canvas, children are drawn in Hierarchy order, the later one on top, so a chip must come just before its label. **Font
style flags** (TMP `FontStyles.UpperCase`): the text is shown in capitals while the string tables keep normal case.

**To change the look.** Colours, edge, lip, cut line and icons: edit `make_cardboard_ui.py` and run it (the PNGs are
reimported with the same settings). A border size: change it in the script and in `PixelUiImport.Borders`. A button's
role: change its tint in the Inspector (Image colour = the wanted colour ÷ 0.92, or run the tool after adding its
name to `RoleByName`). A chip's size: run *Add HUD chips* again after changing the label's font size.

**Limits.** Archivo ExtraBold capitals are wide: long labels shrink (auto-size) rather than wrap. The pixel-art
chalkboard is the one piece in the old style (the developer's choice). The leaderboard's own-row highlight is a
multiply tint on kraft (yellower, not lighter). The HUD chips do not grow at run time: a score above 8888 would reach the
chip's edge. Malay labels are longer than English ones: check every screen in Malay.

**Debugging.** *A box drawn white or square:* its Image has no sprite or lost Tiled mode; run *Apply the cardboard look*.
*Dashes stretched:* the Image is Sliced, not Tiled. *A warning about Tiled and the sprite's mesh:* reimport the PNG (the
rule sets a full-rect mesh). *Text drawn as boxes or garbled:* a text has the old font's material with the new font;
re-run the apply tool (it fixes stale materials). *A chip in front of its text:* run *Add HUD chips* again (it fixes the
order). *A label hard to read:* its button's box colour decides cream or ink; check the tint.

| Check | Status |
|---|---|
| The tool ran on every prefab and scene; a second run changes nothing; no scene or prefab uses a pixel font | ✅ 23 Nov 2026 (read back; `ContentTests`) |
| Main menu (title clear of the icon buttons), mode choice, Recycling Guide, Achievements, Leaderboard, Settings (the language buttons swap colours), How to Play, the Level 1 HUD with its chips, Pause, Results, the chalkboard skill check | ✅ 23 Nov 2026 (Play, English, 16:9, screenshots; the skill check shown by hand) |
| The Recycling Guide's long item names inside their cards after the inset fix | ⚠️ not seen |
| Every screen in Malay; 19.5:9 and a phone; Challenge with hearts; the nickname card; the feedback card; the hint banner; the achievement toast | ⚠️ not seen (the developer tests it) |

**Changed by D97 (13 Dec 2026, §10.22).** Every button word, and every icon on a button, is a light tint of its
button's colour: #C4CBB0 on green, #C4C8C3 on blue, #E5BFAB on red, dark kraft #433B2D on kraft
(`CardboardKitTool.LabelColourFor`; the skill check and the Freeze button keep their own colours). The kit's button
font (`UiKitTool.ButtonFont`) is **Permanent Marker**, as written, at 1.15 times the old size (`ButtonMarkerScale`); the
apply tool turns any text still in Archivo ExtraBold into it and takes capitals, bold and letter spacing off button-font
text. The icons (`Art/UI/Px_Icon*.png`) are hand-drawn, cut from one Nano Banana 3 sheet.

**Before D72: the pixel kit (D68, 14 Nov 2026).** Direction H "Piksel": pixel boxes with stepped corners, pixel icons,
Pixelify Sans and Press Start 2P, cardboard title plates; made by `make_pixel_ui.py` and *Apply pixel UI to prefabs and
scenes* (still in the menu: it only swaps the old `PH_` placeholders, so it changes nothing now). Archived on 23 Nov 2026.

### 10.12 The menu's five screens and the camera moves (D69, D70, v1.8, 14 Nov 2026)

**Purpose.** The developer asked for backgrounds on the Recycling Guide, Achievements, Leaderboard and Settings screens,
and for the camera to **move** to them instead of jumping: "is it possible to make the camera transition to that spot
instead just teleporting? ... We need to use Cinemachine right?" (D69). Those four screens show the main menu's 3D town
(Diorama_Menu, §5.29), each from its own spot, and going there from the main menu (or back) flies the camera through
the town. Since D70 ("Isn't it a better practice to just use all in one single scene menu? Make it easier and less
complex." "Yes. Proceed") the five screens are **panels of one scene** over one town, so a switch loads nothing.
How to Play, Journey and Challenge are other scenes and keep the fade to black. ARCS **Attention**: the world reacts to
the player's choice and the menus feel like one place.

**What the player sees.** They press, say, the trophy button. The main menu's buttons and text fade out (0.25 s) as the
camera flies from the main menu's spot to the kopitiam (Move Seconds, easing in and out). Then the Achievements screen
comes in: its title, labels, list and Back button fade in while sliding up a little into place, one after another
from the top; the list's rows follow with their own slide-in; the town behind them blurs a little and turns paler, so
the text reads well. Back does the same in reverse.

**How it was reached (the history, for the report).** D69 first kept each screen as a scene of its own with its own
copy of the town (Iterations 39–42): a move loaded the next scene in the background and opened it without the fade.
The developer's tests found a blank light-blue screen during the flight (Iteration 40: the town picture was inside the
canvas that faded) and a stutter when the camera stopped (Iteration 42: opening a scene cost one long frame, about
0.35–0.4 s in the Editor, measured with the Profiler). Measuring further showed the long frame came from the scene swap
itself, not from the town. D70 removed the swap: one menu scene, five panels.

**Execution flow (a switch).**
1. `MainMenuController.OnAchievementsClicked` calls `screens.Show(MenuScreen.Achievements)` (`IMenuScreens`).
2. `MenuScreens.Show` ignores the call while a switch is running or for the screen already shown; otherwise it starts
   `Switch(target)`.
3. `Switch`: the current screen's buttons stop taking clicks; the **next screen is switched on at once, hidden**
   (alpha 0): its installer's `OnEnable` builds its controller, which fills its lists (a list's `ListStagger` waits
   until its screen can be seen). The target shot gets priority 10, the others 0, and the brain's Default Blend is set
   to Ease In Out over Move Seconds, so Cinemachine starts flying. Meanwhile the current screen fades out (UI Fade Out
   Seconds; on the four screens the town's blur and wash fade with it) and is then switched off (its installer's
   `OnDisable` disposes its controller).
4. When the brain's blend has ended (with a time limit), `Appear` brings the next screen in (DioramaConfig → *Menu
   screen entrance*, §10.12 settings below): its canvas fades in (and the blur and wash on the four screens, `Calm`)
   while each of its elements that doesn't cover the whole screen rises or grows into place, from the top down, Appear
   Stagger apart; no frame moves it on by more than 1/30 s; an element moved by something else (the main menu's
   floating title) is followed, so nothing jumps. Clicks work once it has finished.
5. With Reduce animations on, Menu Camera Moves off, or dioramas off, the switch is instant: a camera cut, no fades.
6. Every frame, `DioramaRig.Update` calls `brain.ManualUpdate` with at most 1/30 s (a slow frame, such as a screen
   building its 36 cards at the click, then slows the flight a little instead of making the camera jump), then
   `DioramaMotion.SwayCamera()` (the tiny sway on top), then draws: every frame while `Moving`, otherwise 10 times a
   second. **Since D71 B2 (21 Nov 2026)** the town's camera draws itself every frame, straight to the screen, and the
   blur and wash behind the four screens are the Calm Volume's weight (= `Calm`) instead of the picture's shader
   values (§10.13, Phase B2). `MenuScreens` itself did not change.

**Scripts.**
- `MenuScreens` (View, `Features/Common/MenuScreens.cs`, on the root `MenuScreens` object of MainMenu), implements
  `IMenuScreens`; also the `MenuScreen` enum (MainMenu, RecyclingGuide, Achievements, Leaderboard, Settings). Fields:
  `config`, `rig`, `brain`, `screens` (one `Entry` per screen: `id`, `root` = `Screen_<Name>`, `ui` = its canvas's
  CanvasGroup, `shot` = its CinemachineCamera). `Awake` (execution order −100, before the installers) always starts on
  the main menu: only its root on, its shot at priority 10, the picture sharp. `Show`, `Switch`, `FadeOut`, `Appear`.
  Static helpers `IsCalm(screen)` (every screen but the main menu) and `Animates(config, reduceAnimations)`, tested in
  `MenuScreensTests`.
- `MenuEntrance` (static, `Features/Common/MenuEntrance.cs`): the entrance's timing (`Progress`, `Total`, `Curve`,
  `MaxStep`), tested in `MenuEntranceTests`.
- The four screens' installers (`RecyclingGuideInstaller`, `AchievementsInstaller`, `LeaderboardInstaller`,
  `SettingsInstaller`) build their controllers in **`OnEnable`** and dispose them in **`OnDisable`** (they used
  `Start`/`OnDestroy` as scenes), so a screen always shows the saved progress as it is now. Their controllers take an
  `IMenuScreens`: Back calls `screens.Show(MenuScreen.MainMenu)`. `MainMenuInstaller` keeps `Start`/`OnDestroy` (the
  main menu's controller lives as long as the scene); `MainMenuController` shows the four screens and loads How to
  Play, Journey and Challenge with the fade. Every installer has a **Screens** slot.
- `AchievementsView.ClearRows`, `RecyclingGuideView.ClearCards` (and `LeaderboardView.ClearRows`): a screen shown a
  second time starts from an empty list; the old rows are switched off at once, then destroyed.
- `ListStagger`: waits (up to ten seconds) until its screen can be seen before its rows come in.
- `DioramaRig`: **Brain** and **Motion** slots, `PlaceCamera()` (the capped brain update), `Moving`, `Calm`.
  `DioramaMotion.CameraFollowsBrain`, `SwayCamera()`. `Recreo/UI/DioramaView`: `_BlurMin`, `_Wash`, `_WashColor`.
- `MenuLookTool`: *Rebuild diorama rigs (open scene)* builds the town in MainMenu with the brain, a `Shot` under each
  Blender camera and the screens (`SetUpMenuScreens`: the `MenuScreens` root, a `Screen_<Name>` per screen holding
  `<Name>Canvas` and `<Name>Installer`, the CanvasGroups, every installer's Screens slot; only Screen_MainMenu saved
  on). Recreo → Tools → **Menu screens** → *Merge the four menu screens into MainMenu (one time)* (done on 14 Nov 2026)
  and *Preview: Main menu / Recycling Guide / Achievements / Leaderboard / Settings*.
- Removed (archived in `Archive/2026-11-14_menu_scenes/`): `MenuCameraMoves`, `MenuNavigation` / `IMenuMoves`,
  `MenuNavigationTests`, `M_DioramaView_Screen.mat`, the four scenes; `ISceneLoader.LoadWithoutFade`; the four
  `SceneNames` constants.

*New concepts.* **Cinemachine** (a Unity package, `com.unity.cinemachine` 3.1.7) moves cameras for you: a
**CinemachineCamera** is a "virtual camera", a spot with a lens; the **CinemachineBrain** on the real camera copies the
live virtual camera's spot every update, and when a higher-**priority** one goes live it **blends** (flies) there over
the brain's *Default Blend* time and curve. *Manual Update* means the brain only moves the camera when a script calls
`ManualUpdate()`: here the rig, just before it draws. **Screens as panels:** one scene holds several screens; only one
is switched on (`SetActive`). A component's `OnEnable` runs each time its object is switched on and `OnDisable` each
time it is switched off, which is why the installers build there. A **CanvasGroup** fades a whole UI branch; at
alpha 0 Unity stops drawing that canvas altogether, so the town picture has its own canvas.

**Required objects and Inspector references** (MainMenu; all made by the tool):
- `MenuScreens` (root) with `MenuScreens` (Config, Rig, Brain, five Screens), children `Screen_MainMenu` (saved on),
  `Screen_RecyclingGuide`, `Screen_Achievements`, `Screen_Leaderboard`, `Screen_Settings` (saved off), each holding
  `<Name>Canvas` (Screen Space – Camera, the Main Camera, a CanvasGroup) and `<Name>Installer` (its Screens slot =
  MenuScreens).
- `BackgroundCanvas` (root; same camera, plane distance and scaling, Sort Order one lower, no raycaster) with the flat
  `Background` and the town picture `Diorama` (`M_DioramaView`).
- `Dioramas/Diorama_Menu` with `DioramaRig` (Brain, Motion set) and `DioramaMotion`; its `Camera` with a
  `CinemachineBrain` (Update Method **Manual Update**, Ignore Time Scale on, Default Blend Ease In Out); under the FBX
  instance, each `DioramaCamera` / `DioramaCamera_<Screen>` has a child `Shot` with a `CinemachineCamera` (lens = the
  rig camera's). Moving a camera in Blender and exporting moves its shot; then run *Rebuild diorama rigs* in MainMenu.

**To see or edit a screen in Edit Mode:** Recreo → Tools → Menu screens → *Preview: <screen>* (switches that screen
on, the others off, and puts the town camera at its spot; the town stays sharp in Edit Mode, the blur and wash are
Play-only). Edit it in the Hierarchy under `MenuScreens/Screen_<Name>`. Choose *Preview: Main menu* before saving if
you want Edit Mode to open on the main menu; the game starts on the main menu either way.

**Settings** (Configuration → Visual Effects → `DioramaConfig`), read at each switch, so a change in Play applies to the next:
- *Menu camera moves (D69)*: **Menu Camera Moves** (on), **Move Seconds** (the flight time: 1.2; 0.3 to 3, lower is
  faster), **UI Fade Out Seconds** (0.25), **Screen Blur** (2 mip levels), **Screen Wash** (0.35), **Screen Wash
  Colour** (cream).
- *Menu screen entrance after a move*: **Appear Style** (Fade, **Fade And Rise** (default), Fade And Grow), **Appear
  Ease** (**Smooth** (default), Gentle, Springy), **Appear Seconds** (0.5), **Appear Stagger** (0.07 s), **Appear Rise**
  (32), **Appear Grow From** (0.92), **Appear Delay** (0.05 s).

*Why Fade And Rise:* a short fade with a small upward slide, one element after another from the top, is the usual way a
new screen enters, and it matches how the lists' rows (`ListStagger`) come in, so the menus feel like one family.

**Design decisions and limits.**
- *Cinemachine, not our own script*, at the developer's request ("I want us to use package for this if possible").
- *The shots come from Blender:* the five cameras are saved in `Diorama_Menu.blend` and exported in the FBX.
- *One menu scene (D70):* no loading between the five screens (measured: every switch's worst frame 13–36 ms in the
  Editor, against 350–400 ms with separate scenes), one town instead of five copies, no hand-over between scenes. The
  cost: the menu scene is bigger (it opens a little slower from a level, behind the usual fade), and the five screens
  are edited in one Hierarchy (Preview commands above).
- *The town on its own canvas:* Unity stops drawing a whole canvas whose root CanvasGroup is at alpha 0, even
  children whose own CanvasGroup ignores parent groups (found in Iteration 40), so the town picture is on
  `BackgroundCanvas` and each screen fades only its own canvas.
- *Blur and wash instead of darkening:* the screens' text is dark, so a paler background reads better.
- *Screens are rebuilt on each visit*, like the scenes were, so their numbers are always current (after Reset progress,
  a new achievement, a cleared leaderboard).

**How to test.** Open MainMenu, press Play; press each icon button and then Back. Expect: the buttons fade, the camera
flies, the screen comes in without any pause, the town behind it blurs and pales, Back flies home; a second visit shows
the same number of rows. Switch Reduce animations on in Settings: every switch is then instant.

**Debugging.**
- *A screen never comes in, or Back does nothing:* its installer's Screens slot is empty, or MenuScreens has no entry
  for it (run *Rebuild diorama rigs* in MainMenu; the console names a missing `<Name>Canvas` or `<Name>Installer`).
- *A list shows its rows twice:* its view lost its Clear call (AchievementsView.ClearRows, RecyclingGuideView.ClearCards).
- *The camera jumps instead of flying:* Default Blend set to Cut, Move Seconds very low, or Reduce animations on.
- *The screen turns plain light blue during a switch:* the town picture is inside a screen's canvas; the tool puts it on
  `BackgroundCanvas`.
- *Edit Mode opens on another screen:* the scene was saved during a Preview; choose *Preview: Main menu* and save.

| Check | Status |
|---|---|
| The merge: the four screens' canvases and installers moved, no broken reference, every installer slot filled, every canvas on the menu's camera, the four scenes out of Build Settings and archived | ✅ 14 Nov 2026 (read back) |
| Every screen and back, twice, in Play from code: worst frame 13–26 ms (Recycling Guide 36–47 ms while building its cards at the click), each flight 0.6 s (the developer's Move Seconds), lists the same on the second visit (10, 1, 36) | ✅ 14 Nov 2026 (logged) |
| Achievements and Settings seen in Play and in Edit Mode (Preview) | ✅ 14 Nov 2026 (screenshots) |
| A real mouse; Reduce animations on; a level → Menu; a build; the phone | ⚠️ not seen (the developer tests it) |

### 10.13 The renderers: from the 2D Renderer to the Universal Renderer (D71, phase B0, 21 Nov 2026)

**Purpose.** The developer asked to move the game "to 3d rendering pipeline instead of stuck in 2d pipeline" and chose
**stage B**: in the end the main camera itself will draw the town, the bins and the items as one 3D scene, with the UI
on top. That is done in phases (B0–B7, `NextUpdate.md` 8.5), each tested by the developer before the next. **Phase B0
only changes which renderer the main cameras use.** The game looks and plays the same: the 3D is still filmed into
render textures (§5.9, §5.29) until the later phases. What B0 gives: one kind of renderer everywhere, and the
Universal Renderer's features become possible on the main camera (depth of field, SSAO, full-screen passes), which the
later phases need.

*New concept, renderer:* URP (the Universal Render Pipeline) is the project's whole drawing system; a **renderer** is
one recipe inside it that a camera follows to draw a frame. The **2D Renderer** is made for sprites and 2D lights and
can't light 3D meshes; the **Universal Renderer** lights 3D meshes with ordinary lights (directional, point, spot) and
draws UI and sprites just as well. Both belong to URP, so materials, shaders and post-processing stay the same.

**The renderers now** (`Assets/Settings/UniversalRP.asset`, used by every quality level):

| Index | Asset | Kind | Who draws with it |
|---|---|---|---|
| **0 (default)** | `RendererMain.asset` (new) | Universal (Forward) | the `Main Camera` of all four scenes (their Renderer is "default", index −1): the canvases, the menus' post-processing; also the Scene view and Editor previews |
| 1 | `Renderer3D.asset` | Universal (Forward) | the item and bin cameras (`ModelStage`, the bin rigs; `PlayFieldConfig` → Renderer Index **1**) |
| 2 | `RendererDiorama.asset` | Universal (Forward) | the four diorama cameras (`DioramaRig`; `MenuLookTool.EnsureDioramaRenderer` finds it by name) |

`RendererMain` is a copy of `Renderer3D` with two changes: **Post Process Data** set to URP's own `PostProcessData`
asset (without it the main menu's and How to Play's bloom and colour adjustments, §10.10, would stop) and
**Intermediate Texture** set to *Auto* (`Renderer3D` uses *Always*; *Auto* skips an extra full-screen copy when a camera
doesn't need it, cheaper on phones). Its layer masks are *Everything*; each camera's culling mask decides what it draws.

**What changed in B0.**
- The URP asset's index 0 points to `RendererMain` instead of `Renderer2D`. Indexes 1 and 2 stayed where they were, on
  purpose: code and settings find them by number.
- The `Global Light 2D` object in MainMenu, HowToPlay, Gameplay and Challenge was deleted (a 2D Renderer light; the
  Universal Renderer ignores it). The UI never used it: uGUI is unlit.
- `Renderer2D.asset` and the old `UniversalRP.asset` are in `Archive/2026-11-21_renderer2d/` (nothing referred to the
  2D Renderer after the switch).
- No script and no camera setting changed. The 2D packages are still installed (the developer's choice: they are
  checked and the unused ones removed in B7; `com.unity.2d.sprite` stays for the Sprite Editor).

**How to check it in the Editor.** Select `Assets/Settings/UniversalRP.asset`: *Renderer List* shows RendererMain,
Renderer3D, RendererDiorama. Select a scene's `Main Camera`: *Renderer* says *Default Renderer (RendererMain)*.
`ContentTests` checks both (`Urp_MainCamerasUseTheUniversalRenderer_AndIndexesOneAndTwoStay`,
`BuildScenes_HaveNoLight2D`).

**If something looks wrong (debugging).**
- *The menus lost their bloom or colour:* `RendererMain` → Post-processing → Data is empty, or the Main Camera's
  Post Processing box is off (MainMenu and HowToPlay have it on; Gameplay and Challenge off).
- *A 3D item or bin looks black or a different colour:* it is drawn by renderer 1, not by `RendererMain`; check
  `PlayFieldConfig` → Renderer Index is still 1 and the URP asset's index 1 is still `Renderer3D`.
- *A diorama is missing or unlit:* the same for index 2 (`RendererDiorama`).
- *Something 3D appears in front of the UI:* a camera's culling mask now matters more, because the main camera can
  light 3D. MainMenu and Gameplay leave out `Models3D` and `Diorama3D`; Challenge leaves out `Models3D`; HowToPlay sees
  Everything but has no 3D object in its view.
- *To go back:* copy the two files from `Archive/2026-11-21_renderer2d/` over the current ones (with the Editor
  closed), or put `Renderer2D` back at index 0 and re-add a Global Light 2D.

**Checks**

| Check | Status |
|---|---|
| Each Main Camera draws with the Universal Renderer (read from the camera in the open scene) | ✅ 21 Nov 2026 (Edit Mode) |
| Before/after pictures of the main menu, Achievements (Preview), How to Play, Level 1 and Challenge at 960 × 540, compared pixel by pixel: How to Play identical; the others differ only where the town's trees, flags and the Freeze button move between the two captures (0.02–3.4 % of pixels, no colour shift) | ✅ 21 Nov 2026 (Edit Mode) |
| 364 / 364 Edit Mode tests; console clean | ✅ 21 Nov 2026 |
| The game in Play: the main menu and its camera moves, How to Play, a level, Challenge | ✅ 21 Nov 2026, the developer's test: "Looks the same" |
| A build; Web and Android | ⚠️ not seen |
| The Scene view now shows the dioramas lit (it uses `RendererMain`) | ⚠️ not looked at |

**Phase B1: measuring first (21 Nov 2026, Iteration 45).** Before anything is rebuilt, B1 measures what drawing the
main menu's town **every frame** costs (B2 will draw it that way, instead of 10 times a second into a picture).

*In the Editor* (the developer's laptop: NVIDIA GeForce RTX 2050, AMD Ryzen 5 7535HS, Direct3D 12; Play Mode, the
main menu idle, the town's picture 2560 × 1440 with 4× anti-aliasing, as on a PC):

| The town drawn | Graphics card time a frame (average / 95th percentile) | Main thread |
|---|---|---|
| 10 times a second (today) | 2.4 ms / 5.8 ms | 5.2 ms a frame |
| every frame | 5.7–6.2 ms / 8.7–9.3 ms | 6.0 ms a frame; the extra draw itself 0.9 ms of CPU |

So on this PC one draw of the town costs about 3.5 ms of graphics time and 0.9 ms of CPU, well inside the 16.7 ms a
frame has at 60 frames a second. The real question is a phone, measured with the test build below. (*95th
percentile:* 95 frames in 100 were at least this fast; it shows the slow frames an average hides.)

*On a phone:* the test scene `Assets/_Project/Scenes/Tests/B1_TownLive.unity` (not in the game's Build Settings) holds a
copy of the main menu's town (439,437 triangles) with its camera drawing straight to the screen every frame, with bloom
(renderer `RendererDiorama`), which is what B2 will do. Its `DioramaRig` is switched off, because that script draws the
camera by hand into a render texture; so the town has no fog or camera sway there and may look slightly different from
the game: it is a speed test, not a look test. An Android development build of this one scene is made for the
developer's phone; there, **URP's Rendering Debugger** shows the frame time: tap the screen with three fingers twice
(or press Ctrl+Backspace on a keyboard), open **Display Stats**. *New concept, development build:* a build with Unity's
debugging tools left in (slower to start, never sent to players); the Rendering Debugger only exists in these.

The build: `Builds/B1_Android/Recreo_B1_TownLive.apk` (68 MB, 21 Nov 2026; not in Git). How it was made, to repeat it
later: switch the Editor to Android (File → Build Profiles → Android → Switch Platform, about 2 minutes the first
time), tick **Development Build**, put only `Scenes/Tests/B1_TownLive` in the scene list, turn on Player Settings →
Other Settings → **Frame Timing Stats** (for the GPU times), build an .apk (not an App Bundle), then switch back to
Windows and turn Frame Timing Stats off again. In Iteration 45 this was done from code in about 8 minutes.

| B1 check | Status |
|---|---|
| Editor numbers (table above) | ✅ 21 Nov 2026 (Play Mode, measured from code) |
| The test scene draws the town (rendered once in Edit Mode: sky, roofs, pavement) | ✅ 21 Nov 2026 |
| The .apk builds without errors | ✅ 21 Nov 2026 |
| The town on the developer's phone: frame rate, frame time, GPU time | ✅ 21 Nov 2026 (the developer's screenshot of Display Stats; numbers below) |
| The same at 60 frames a second, and after a few minutes (a warm phone) | ⚠️ not measured |

*The phone's numbers* (the developer's phone, model not given; the town drawn every frame, about 10 seconds in):

| Frame Stats | Average | Min | Max |
|---|---|---|---|
| Frame rate | 34.8 fps | 23.9 | 178.8 |
| Frame time | 32.75 ms | 5.59 | 41.84 |
| CPU main thread | 4.55 ms | 1.61 | 31.84 |
| CPU render thread | 1.72 ms | 1.25 | 8.83 |
| CPU present wait | 28.18 ms | 0.01 | 38.86 |
| GPU frame | 4.74 ms | 3.99 | 6.88 |

**How to read them.** The phone runs at about **30 frames a second because Unity caps phones at 30 by default**:
the game never sets a target frame rate (`Application.targetFrameRate`), and on Android Unity then aims for 30 (the
Quality level's V Sync setting doesn't apply there). That is why "present wait" is 28 ms: of each 33 ms frame, the phone
spends about 5 ms working (CPU) and then waits for its turn to show the frame. The graphics card's time, 4.7 ms on
average and 6.9 ms at most, fits a 60 fps frame (16.7 ms) on paper; URP warns that GPU timings on phones' tile-based
graphics chips may not be accurate, so this is a good sign, not a promise. **Conclusion for B1:** drawing the whole town
every frame is not too slow for this phone; no fallback is needed for now (question 5 in `NextUpdate.md` 8.4), and
the town doesn't need lightening before B2. The full game also runs at 30 fps on Android today, for the same reason.

**Phase B2: the main menu over the live town (21 Nov 2026, Iteration 46).** The developer asked for the menu to show "the
real 3D diorama instead of through 2d plane like a TV". Since B2 the menu scene has no town picture at all: the town's
own camera draws the 3D town straight to the screen every frame, and the menu's canvases are drawn on top of it by a
second camera. The levels keep their picture until B3.

*New concept, camera stacking:* in URP a **Base** camera draws a frame from scratch (it clears the screen first); an
**Overlay** camera listed in a Base camera's *Stack* draws on top of what the Base camera drew, without clearing it.
Here the town's camera (`Dioramas/Diorama_Menu/Camera`, perspective, the one Cinemachine flies between the screens) is
the Base camera, and `Main Camera` (orthographic, drawing the five screens' canvases, Screen Space – Camera) is its
Overlay. Each camera's own post-processing applies to what has been drawn up to that point: the town's Volumes (bloom,
colour, Depth of Field) only touch the town, so the text is never blurred; the menu's `PostVolume` (§10.10) applies
over both, as it did over the town picture before.

| Piece | Where | What it does |
|---|---|---|
| `DioramaRig` → **Draws To Screen** (ticked) | `Dioramas/Diorama_Menu` | The camera stays switched on and draws itself every frame, in Edit Mode too (no texture, no `RenderNow`). The rig still flies it (Cinemachine brain), sways it, applies the look (fog, sun, bloom, shadows) and fades the calm Volume |
| Town camera | `Dioramas/Diorama_Menu/Camera` | Render Type **Base**, Stack: `Main Camera`; renderer `RendererDiorama`; **SMAA** anti-aliasing (the picture had 4× MSAA; the pipeline's MSAA is off, so on screen edges are smoothed after drawing) |
| `Main Camera` | menu scene root | Render Type **Overlay**; draws the canvases; its post-processing (`MenuPostView`) as before |
| Town Volume | `Diorama_Menu/Volume`, profile `Art/PostProcessing/DioramaPost_Menu` | Its bloom, colour and tonemapping as before, plus a new **Depth of Field** (Gaussian: start 45 m, end 130 m, radius 1): the far rooftops, skyline and hills soften, the street and bins stay sharp. It replaces the picture's tilt-shift (the developer chose URP's Depth of Field, 21 Nov) |
| **Calm Volume** (new) | `Diorama_Menu/CalmVolume`, profile `Art/PostProcessing/DioramaCalm_Menu` (new) | The blur and cream wash behind Recycling Guide, Achievements, Leaderboard and Settings: Depth of Field over the whole town (Gaussian 0–25 m, radius 1.5) and Color Adjustments (exposure +0.45, contrast −30, saturation −25, a cream colour filter). Priority 20 (above the town's 10); its **weight** is saved at 0 and follows `DioramaRig.Calm`, which `MenuScreens` fades with the screen's buttons exactly as before (§10.12) |
| Fallbacks | `BackgroundCanvas/Background`, `MainMenuCanvas/Ground`, `BinsDecor` | Shown only with dioramas switched off. The flat Background is now a fallback too, otherwise it would cover the town. With dioramas off the town's camera keeps running (the UI camera needs a Base camera) but its culling mask is 0, so it draws only its clear colour |

*Tuning:* Recreo → Configuration → **Visual Effects**, at the bottom: both profiles, each override with its own tick box.
Gaussian blurs only what is far; **Bokeh** blurs near and far (closer to the old tilt-shift) but costs more on phones.
The old *Tilt-shift and softening* and *Screen Blur / Screen Wash* values in `DioramaConfig` now apply to the levels'
pictures only (their tooltips say so). In Edit Mode, Recreo → Tools → Menu screens → **Preview:** a side screen also
sets the calm Volume's weight to 1, so the blur shows; **Preview: Main menu** puts it back to 0 (choose it before
saving MainMenu).

*Made by the tool:* Recreo → Tools → **Rebuild diorama rigs** with MainMenu open builds all of this (and keeps the
Depth of Field and calm values already tuned). *Save diorama pictures* draws the town once into a Full HD texture
without the UI.

*If something looks wrong:* the town is missing behind the menu → the town camera is switched off or not Base, or
`Main Camera` is not in its Stack; the menu text is blurred → the Depth of Field is in a Volume on the Default layer
(the UI camera's) instead of `Diorama3D`; the side screens are not blurred → `CalmVolume`'s profile is empty or the
rig's Calm Volume slot is empty; the flat Background covers the town → it is not in the rig's Fallback Only list.

| B2 check | Status |
|---|---|
| The rebuilt scene read back: Draws To Screen on, Base + Overlay stack, both Volumes and profiles, the `Diorama` RawImage gone, the fallbacks off | ✅ 21 Nov 2026 |
| Play: the main menu over the live town with the menu on top; Achievements reached by its camera move, with the town blurred and washed | ✅ 21 Nov 2026 (screenshots, from code) |
| 365 / 365 Edit Mode tests | ✅ 21 Nov 2026 |
| A real mouse on every icon button and Back; Reduce animations on; dioramas off in the Configuration window; 19.5:9 (a wider screen shows a little more town at the sides) | ⚠️ the developer tests it |
| The Depth of Field's look and cost on a phone (Gaussian vs Bokeh) | ⚠️ not measured |

### 10.14 The walkable town (D76, D78; 28 Nov 2026, Iterations 50–52)

*A summary for the beta week (the developer agreed the full write-up comes after the beta). Scripts in
`Scripts/Features/Town/`, the editor tool in `Editor/TownTool.cs`.*

**What it is.** Play (Play → Journey until D93) no longer starts Level 1 straight away: it opens the main menu's 3D town as a sixth
menu screen (`MenuScreen.Town`). A fixed three-quarter camera follows a player figure who walks where the player taps
(Unity's NavMesh), like an isometric room game; there is no camera control. Four **spots** lead into the game: Campus
Bus Stop → Level 1, The House → Level 2, Community Yard → Level 3, Recycling Corner → Challenge. Each spot has a litter
pile that disappears once its level is finished with at least **Clean Stars** (default 1), so the town gets visibly
cleaner (ARCS Satisfaction); a spot opens once the level before it is finished, the corner after Level 3. Results'
Next becomes "Ke Bandar / To Town" and comes back to the town.

**How a visit runs.**
1. `MainMenuController` (Play, or the Journey tile once Level 3 is finished, D93) shows `MenuScreen.Town`; `MenuScreens` flies the camera to the town shot.
2. `TownInstaller.OnEnable` (on `MenuScreens/Screen_Town`) sets the camera from `TownConfig` (since D86 with the handheld
   wobble, `HandheldCamera.Apply` from `DioramaConfig`, §5.32; none with Reduce animations), turns on the border fog,
   builds a `TownController` and calls `Open`: every spot shows its state (`TownRules`), the star total and hint are
   written, the player is placed (at the spot they come back from, or at `StartPoint`), and a spot just cleaned plays
   its burst.
3. Each frame `TownController.Tick` reads a tap (Input System pointer; taps on the interface are ignored), raycasts the
   `Diorama3D` layer: a spot's tap area (its pile; Iteration 65) walks the player to its stand point; a tap on a spot's name chip (D91) does the same; anywhere else walks there
   (`TownPlayerView.WalkTo`, a NavMeshAgent). On arrival the spot's card opens (title, level, stars, clean or not,
   locked text); Enter stores the choice in `JourneyRoute` and loads Gameplay (or Challenge).
4. After the level, Results' "Ke Bandar" calls `JourneyRoute.ReturnToTown`; the menu scene opens the town at once
   (`MenuScreens.ShowNow`) and celebrates the spot if it turned clean.
5. Back (or leaving the screen) clears the route; `TownInstaller.OnDisable` hides the path, the fog and every spot's
   finding aids, so the main menu's own view of the town shows none of them.

**Scripts.**

| Script | Kind | Job |
|---|---|---|
| `Model/TownRules.cs` | plain C# | `ForLevel` / `ForChallenge`: a spot's state (Unlocked, Finished, Cleaned, Stars) from the saved bests; `NextSpot`: the first open dirty spot in play order (the path's target); `ChipFor`: what a spot's name chip shows (D91) |
| `Model/JourneyRoute.cs` | plain C# service (registered by `SystemsInstaller`) | Remembers that a level was entered from the town, which level, and the spot to celebrate on return |
| `Controller/TownController.cs` | plain C# | Taps, walking, the spot card, Enter/Back, the stars total, the path's target (`UpdateGuide`), name chip taps (`OnChipClicked`, D91) |
| `TownInstaller.cs` | MonoBehaviour (composition root) | Builds the controller when the screen opens; camera from `TownConfig` (Camera Offset, Aim Offset, Field Of View, Follow Damping); fog on/off |
| `View/TownPlayerView.cs`, `View/CharacterWalkMotion.cs` | views | The NavMeshAgent walk and arrival; the figure's clips Run, Stand and Idle (D121, §5.32) |
| `View/TownSpotView.cs` | view | One spot: litter, its name chip (Chip, D91; the sign's name until then), clean-up burst; `HideAids`; its tap area (Tap Area, the pile's, off once clean) and `Owns(collider)` (Iteration 65). The green "!" over the next spot was removed on 22 Dec 2026 (D122). Its Locked Mark (the cones and tape) is empty since Iteration 53 and its Ring since Iteration 55 (both removed at the developer's request) |
| `View/TownSpotChipView.cs` | view | (D91) One spot's name chip on the town screen: badge, name, lock, stars or trophy and best score; `Show`, `Clicked`. See *Name chips* below |
| `Common/WorldPointFollower.cs` | view | (D91) Keeps a chip over its spot's `ChipAnchor`, hides it off screen, moves it clear of the HUD |
| `View/TownPathView.cs` | view | The dotted green line to the next spot: `NavMesh.CalculatePath` five times a second, drawn by a saved LineRenderer whose dots drift toward the spot |
| `View/TownPosterView.cs` | view (`[ExecuteAlways]`) | The bus shelter's poster (Iteration 55): `TownConfig` → Bus stop poster (or `PH_BusStopPoster`) on `Town_Walk/Poster_BusStop`'s material `TOWN_BusPoster`, cropped to fill with Poster Zoom / Offset; set an image in Recreo → Configuration → Town |
| `View/TownBorderFog.cs` | view (`[ExecuteAlways]`) | Sets the Diorama shader's two globals `_TownFogBox`, `_TownFogParams`: past Half Length (26 m) along the street or Near Edge (16 m) toward the camera, the town fades into its haze colour over Fade (10 m); fades in and out over 1 s with the screen; Preview In Edit Mode to tune it |
| `View/TownHudView.cs` | view | Back, hint (on a kraft chip), star plate, the spot card |
| `View/TapRippleView.cs`, `View/TapRipplePool.cs` | views | The click ripple where a tap sends the player (D84, section 10.17) |
| `Data/TownConfig.cs` | ScriptableObject (`Data/Config/TownConfig.asset`) | Clean Stars, Arrive Distance, walking speed, camera, **Preview All Dirty** (testing only: every spot open and dirty) |

**Scene objects (MainMenu).** `Dioramas/Diorama_Menu/Town`: `Player`, `StartPoint`, `Spots/Spot_*` (each: `Mess`,
`ChipAnchor` (D91; until then a `Sign` with its `Label`), `Ring`, `Tape`, `StandPoint`, and the trigger tap area `TapArea_Pile` (Iteration 65)), `NextPath`
(LineRenderer + TownPathView), `TapFloor` (a trigger the taps hit), `TownWalk` (NavMeshSurface, baked to
`Scenes/MainMenu/NavMesh_Town.asset`; volume x ±20, z −8 to 13: the pavements, the road and the arcade), `TownShot`
(CinemachineCamera + CinemachineFollow), and `TownBorderFog` on `Town` itself. `Dioramas/Diorama_Menu/Town_Walk`: the
walk models (`Town_Walk.fbx`: row ends, kerb and hedge, trees and grass, the four `Landmark_*`, a hidden source tape).
`MenuScreens/Screen_Town`: `TownCanvas` (TownHudView; its first child `SpotChips` holds the four spots' name chips, D91, and Amy's, D129) and `TownInstaller` (references: hud, ui, player, spots,
startPoint, townCamera, tapMask = Diorama3D, config, screens, shot, path, borderFog, amy, talkView, talkConfig (D129, 10.39), ripples (D84: `Town/TapRipples`, four saved `Town_TapRipple` copies, 10.17)); `Town` → TownBorderFog → Config = TownConfig (Iteration 53). All saved in Edit Mode; only the
path's points and the aids' pulse change at run time.

**Models and where they come from.** Litter and signpost (the signpost not placed since D91; the FBX keeps it): `Art/Models/Town/Props_Town.fbx` (`BlenderSource/Town/
build_town_props.py`). Row ends, edge, tape, trees, grass, landmarks: `Art/Models/Town/Town_Walk.fbx`
(`build_town_walk.py`). The menu town's own fixes (bins grouped, scooters removed, paving): `BlenderSource/Dioramas/
menu_walk_fixes.py`. Player: `Player.fbx` (D121, §5.32). Ring: `Mesh_SpotRing.asset` and
`Art/Materials/Town/TOWN_SpotRing.mat` (URP Unlit, transparent); path: `TOWN_PathDot.png` and `TOWN_PathDots.mat`.

**Editor commands** (Recreo → Tools → Town): *Build town in MainMenu* (everything from scratch), *Add finding aids*,
*Place walk models (… and rebake)*, *Fit spot tap areas (MainMenu, open scene)* (Iteration 65), *Build spot name chips (MainMenu, open scene)* (D91) and
*Build tap ripples* (10.17); all but the first are safe to run again and save the scene.

**How to test.** Take a PlayerPrefs backup. Enter Play in MainMenu, then Play. Walk with clicks; check the path
leads to the next dirty spot, a locked spot's card says which level opens it, Enter starts the level, "Ke Bandar"
returns to the town at that spot. Walk to both ends of the street (the fog) and past each landmark (the player goes
round them). To see every spot dirty on a finished save, tick `TownConfig` → Preview All Dirty (untick before a build).

**Debugging.** Taps do nothing → `TownInstaller` → Tap Mask must be Diorama3D, the screen's CanvasGroup must be
interactable, `TapFloor` must exist. A tap on the paving behind a pile walks the player to the pile, or a tap on a
pile does nothing → run *Fit spot tap areas* and check the spot's `TownSpotView` → Tap Area. The player won't move or walks through things → run *Place walk models* (rebakes;
the landmarks' NavMeshModifiers must not be set to Ignore). No path → `TownInstaller` → Path, and is any spot open and
dirty? Rings or the path on the main menu → `HideAids` runs in `TownSpotView.Awake` and `TownInstaller.OnDisable`. No fog →
`TownInstaller` → Border Fog; the shader globals are zero whenever `TownBorderFog` is off (so the levels never get it).
A name chip missing, misplaced or not walking the player there → *Name chips (D91)* below (until D91 a sign's place
was `TownTool` → SpotDef Sign At).

**Iteration 53 (28 Nov 2026, D79: the developer's screenshots of the town).**
- **Border fog.** Its numbers are in `TownConfig` → Border fog: Half Length 19 m, Near Edge 13.5 m, Fade 7 m, Strength,
  Blend Seconds. `TownBorderFog` → Config reads them every frame (its own fields only without a config).
  - Tune them in **Recreo → Configuration → Town**. They change at once in Play with the town open; in Edit Mode, tick
    Preview In Edit Mode on `Town` → TownBorderFog.
  - The fog now starts closer: it was 26 / 16 / 10.
- **No cones or tape.** No cones or tape round a locked spot (the developer: they clipped through things). A locked
  spot keeps its grey ring and its card. `TownSpotView` → Locked Mark is empty; `TownTool` no longer adds them and
  removes any left.
- **Heights.**
  - Each spot stands at the floor under its middle (Campus and Community Yard 0.185, Recycling Corner 0.18, the House on
    the far pavement 0.22; all were 0.2).
  - The walking area is baked with a **height mesh** (`NavMeshSurface` → Build Height Mesh), so the player stands on the
    paving. Before, the agent stood about 12 cm up on the voxel NavMesh.
- **Litter piles** (`BlenderSource/Town/build_town_props.py`):
  - **Floor data:** `spot_ground.json` holds the floor heights and the furniture round each spot, in the pile's own
    axes (the yaw Unity gives it). It is sampled from `Diorama_Menu.blend`.
  - **Resting:** every piece rests on that floor; pieces over stools, tables, bins, the bicycle or the signpost are left
    out; bags are pushed apart until they only touch, and loose pieces are pushed out of them.
  - **Leaves:** Community Yard's swept leaves (mound and single leaves) move together and are never left out (fixed the
    same evening: they had been dropped, leaving a bare mound).
  - **Bubble tea:** a single clear skin for the cup and the lid, the tea solid above the pearls. The clear material
    (`DIO_Clear`) casts no shadow.
  - **After the menu town changes**, run `Town/sample_spot_ground.py` in `Diorama_Menu.blend` and rebuild the piles.
- **The menu town** (`menu_town_polish.py`):
  - the kerb blocks meet; one pillar per party wall; the arcade floors meet; the awnings reach into their pillars;
  - the electric poles and wires on the far pavement;
  - grass beds instead of tree pits; groove strips and drain covers almost flush.
- **The walk models** (`walk_polish.py`): the khemah's chairs rebuilt so every part connects, the bus shelter's back
  panel post to post, the edge kerb and the row ends fixed, the street-end trees in grass beds.
- **Status:** ⚠️ Not seen in Play: walking on the new NavMesh, the fog from the walking camera, a locked spot without
  tape.

**Limitations.** The street trees' crowns can hide the player at the far corners of the walking area. The town adds
about 115k triangles of walk models to the menu town (about 440k); not measured on a phone. The CC BY credit for the
forest pack has no place in the game yet.

| Check | Status |
|---|---|
| Walking, the spot card, Enter → Level 1, "Ke Bandar" back to the town | ✅ 28 Nov 2026 (the developer, Iteration 50) |
| Camera, rings, "!", path, tape, signs, hint chip, fog at the street's end, grouped bins, landmarks, the main menu without aids | ✅ 28 Nov 2026 (screenshots in Play, from code) |
| `TownRules` (including `NextSpot`) and `JourneyRoute` | 🧪 `TownTests` (11; +2 for the sky island's route, D86) |
| Every spot's stand point reachable after the landmarks | ✅ 28 Nov 2026 (path check from code) |
| Real taps on a phone, the frame time with the walk models, Malay text on the signs in Play | ⚠️ not tested |

#### Iteration 56: everyday clutter, rubbish that tidies, kopitiam steam, the Recycling Corner at the hedge kerb (30 Nov 2026, D80)

- **What the player sees.** The menu town has things people leave about: the kopitiam's chalkboard menu, stacked
  chairs, crates of empties and its gas cylinder; a tap and coiled hose with a pail; a broom and dustpan; a helmet on a
  scooter. Steam rises from the two kopi cups on the kopitiam's tables. Round each litter spot lie a few stray
  recyclables (flyers, cans, bottles, flattened boxes, a newspaper bundle); they disappear together with the spot's litter
  pile once its level earns a star. The Recycling Corner (the Challenge spot) is now at the hedge kerb beside the green
  drop-off cage, which faces the street.
- **How it works.** Nothing new runs in the game: the lived-in clutter is part of the menu town's model; each rubbish set
  (`Tidy_Campus`, `Tidy_Kitchen`, `Tidy_GotongRoyong`, `Tidy_Challenge` from `Art/Models/Town/Town_Tidy.fbx`) is a child
  of its spot's `Mess`, which `TownSpotView` already shows only while the spot is dirty (`mess.SetActive(!Cleaned)`).
  The steam is two particle systems saved in the scene (`Dioramas/Diorama_Menu/KopitiamSteam/Cup0`, `Cup1`; loop,
  prewarmed, 6 puffs a second, at most 14, world space, layer Diorama3D, `Art/Materials/Town/TOWN_Steam.mat`). A
  particle system is used because the steam moves; it is made once in the Editor (not at run time) and edited in its
  Inspector, or rebuilt with Recreo → Tools → Town → *Add kopitiam steam*.
- **Rebuilding.** Blender: `BlenderSource/Dioramas/menu_clutter.py` in `Diorama_Menu.blend` (`build()`, then save,
  `dio.export('Menu')` and `export_tidy()`); the cage in `Town/build_town_walk.py` → `recycling_cage()`. Unity: Recreo →
  Tools → Town → *Place walk models* (reimports the walk models, puts each rubbish set under its Mess, rebakes the walking
  area) and *Add kopitiam steam*. The Challenge spot's position is in `TownTool` → Spots and in
  `Town/sample_spot_ground.py` → SPOTS (keep them the same).
- **Status.** 375/375 Edit Mode tests; seen in Blender and in the Scene view. ⚠️ Not seen in Play: the steam moving and a
  spot's rubbish vanishing when it is cleaned.

#### Iteration 57: the hedge rebuilt, the bollards clear of it (30 Nov 2026)

- **What the player sees.** Along the bottom of the walking view, behind the kerb, a clipped Ixora hedge with clusters
  of small red-orange flowers stands in low concrete planters with soil, broken by gaps of grass; the short concrete
  bollards (domed tops, a black band) stand on the verge between the kerb and the planters, touching neither.
- **How it works.** Nothing runs in the game: it is part of `Art/Models/Town/Town_Walk.fbx`. The hedge and its flowers use
  the menu town's `DIO_Foliage` material (the Diorama shader with wind: they sway together, since each flower set has
  its hedge piece's origin); the planters, soil and bollards use `DIO_Solid`. Colour is in the vertex colours only, like
  the rest of the town. The edge is four objects of each kind along the street (`Walk_Edge0–3`, `Walk_EdgeLeaves0–3`, cut
  at x -23, 0 and 23 in Blender), so Unity's frustum culling skips the chunks the walking camera can't see.
- **Rebuilding.** Blender, with `Town_Walk.blend` open: `exec(open(r"D:/Recreo/Recreo/BlenderSource/Town/build_town_walk.py",
  encoding="utf-8").read()); rebuild_hedge()` (about 11 s: removes the old edge pieces, builds planters, hedge, flowers
  and bollards, then moves any grass clump that touches them), save with `compress=True`, then `export_walk()`. Unity:
  Recreo → Tools → Town → *Place walk models*. Tuning is at the top of the hedge v2 section: `HEDGE_SEGS` (places and
  lengths), `HEDGE_TRIS_PER_M` (the hedge's triangle budget), `G` (greens), `IXORA` (flower colours), the flower density
  in `_flowers()` (`L * 3.4` heads a piece).
- **If something looks wrong.** Flowers hanging in the air or sunk in the hedge: they are ray cast onto the hedge, so
  rebuild after changing the hedge (`rebuild_hedge()` does both). A grass clump in a planter: `clear_grass()`. Bollards in
  a planter: `BOLLARD_Y` must stay between the kerb's back (y -13.22) and the planter's front (`HEDGE_Y + PLANTER_W / 2`).
- **Status.** asset-qa clean for every hedge set (UVs, n-gons and open edges accepted, see DEVELOPMENT_LOG Iteration 57);
  375/375 Edit Mode tests; seen in Blender and the Scene view. ⚠️ Not seen in Play.

#### Iteration 58: the menu town's bicycle from Sketchfab (30 Nov 2026)

- **What the player sees.** The red bicycle on the near pavement (main menu and walkable town) is now a detailed
  roadster (mudguards, chain guard, rear rack, sprung saddle, spoked wheels) standing on its kickstand, leaning a little.
- **How it works.** Nothing runs in the game: `Det_Bicycle` is part of the menu town's model (`Diorama_Menu.fbx`,
  joined into `Static_Solid` with the menu town's `DIO_Solid` material). It comes from "Old red bicycle" by
  patrakeevasveta on Sketchfab (CC BY 4.0: the credit is in `Assets/ThirdParty/old-red-bicycle/SOURCE.md` and must be
  shown in the game, like purepoly's trees). Its texture was baked into vertex colours because the Diorama shader uses
  none. The spokes are flat ribbons facing the side every town camera looks from: the shader's ink outline draws each
  back face pushed out a fixed number of pixels, so round spokes turned into black bars, and a ribbon seen face-on has
  no back face. Seen from the other side (no camera does) they would show as ink lines only.
- **Rebuilding.** `BlenderSource/Dioramas/bicycle_roadster.py` (its header lists the steps): with
  `Bicycle_Roadster.blend` open and its object deleted, import the model with the Blender MCP (`import_asset`, Sketchfab
  UID `577376dfd2f142359dbac143a49a2489`, target size 1.8; it may time out and still arrive a minute later), then
  `build('bicycle_bicycle_0')` and `save_source()`; open `Diorama_Menu.blend`, `place_in_menu()`, save,
  `dio.export('Menu')`; in Unity, Recreo → Tools → Town → *Place walk models* (rebakes the walking area round it).
- **If something looks wrong.** Grey discs in the wheels: the painted-spoke discs came back (`remove_spoke_discs`).
  Black spokes: round spokes (keep the ribbons). A part missing in Unity but present in Blender: a flipped face (the
  weld step makes the winding consistent). Green or odd colours: the colour grading's red test (`grade()`).
- **Status.** asset-qa clean (zero-area UVs on the spokes and stand, the unused texture's UV overlap, 4 n-gons and 54
  hidden back-to-back pairs accepted, see DEVELOPMENT_LOG Iteration 58); 18,124 triangles; 375/375 Edit Mode tests;
  seen in Blender and the Scene view. ⚠️ Not seen in Play.

#### Iteration 65: tap areas that hug the pile, the sign and the "!" (2 Dec 2026)

> **Since 22 Dec 2026 (D122) only `TapArea_Pile` is left.** The sign's two areas went with the signs (D91) and the
> "!" with its area on 22 Dec, so `TownSpotView` has no More Tap Areas list any more. The rest below tells how it was built.

- **The bug** (the developer's screenshot, 2 Dec): a click on the paving just behind a spot's litter pile walked the
  player to the front of the pile. Each spot had one invisible trigger box on its root, 3.6 m wide and 1.9 m tall,
  round the pile and the sign. The town camera looks down at about 30°, so a ray aimed at the paving behind the pile
  went through the top of that box first, and `TownController` took it as a tap on the spot.
- **Now** each spot has four smaller triggers round what can be seen, all on the Diorama3D layer:
  - `TapArea_Pile`: a **convex mesh collider** made from the litter pile's own mesh (`Mess`), on a child placed
    exactly where `Mess` is (the pile model stays a plain model). Unity's triggers must be convex, so it is the heap's
    convex hull (its outline with the hollows filled). A box round the pile was tried first: its top corners stood
    above the heap's sloping edges and still hid about a metre of paving behind it. Switched off once the spot is clean,
    as before.
  - `TapArea_SignBoard`: a box round the sign's board (its vertices more than 1.9 m above the spot's root), 6 cm bigger
    on every side and at least 0.3 m deep (the board is 0.16 m thick).
  - `TapArea_SignPole`: a 0.3 m square from the ground up to the board, in the middle of the sign's base plate (the
    pole's mesh has vertices only at its two ends, so its place is read from the plate).
  - `Marker/TapArea`: a 0.6 × 1.05 × 0.35 m box round the bobbing "!", a child of `Marker`, so it moves with it.
- **Code.** `TownSpotView` → **Tap Area** (the pile's) and the new list **More Tap Areas** (board, pole, marker);
  `Owns(collider)` says whether a collider is one of them. `TownController.SpotOf(collider)` asks each spot. The walking
  area is baked from render meshes, so the triggers don't change where the player can walk. The same areas give the
  green arrow over a spot on Windows (10.18).
- **The tool.** `Editor/TownTapAreaTool.cs`, menu **Recreo → Tools → Town → Fit spot tap areas (MainMenu, open
  scene)**: removes the old box, measures the pile and sign models, makes or updates the four areas, wires them and
  saves the scene. Safe to run again; run it after a pile or sign model changes. *Build town in MainMenu* calls it for
  each spot it builds. The sizes are constants at the top of the tool (Board Split 1.9 m, Board Pad 0.06 m, Board Min
  Depth 0.3 m, Pole Width 0.3 m, Marker Size).
- **Limits.** The hull fills the heap's hollows, so a tap into a hollow, at the very edge of the outline or on the "!"
  still counts as the spot. Behind the House (Kitchen) spot, at the town's edge, there is no walkable ground, so a tap
  there does nothing.
- **How to test.** Play; click the paving just behind each pile (the developer's red circles were behind
  the Recycling Corner and Campus Bus Stop piles): the player walks there. Click the pile, the sign's board, its pole
  and the "!": the player walks to the spot. `ContentTests.Town_SpotTapAreas_HugThePile_AndNoMarker` (renamed in D91 and D122) checks the saved
  scene (since D122: four pile areas, no "!" and no sign areas; the slots filled, the pile areas convex trigger mesh colliders) and `TownSpotView.Owns`.
- **Status.** ✅ 2 Dec 2026: Edit Mode rays from the town camera at paving 0.3 m or more behind each heap's outline reach
  the tap floor; in Play a click behind the Campus pile walked the player there (0.13 m from the aim). ⚠️ Not seen: the
  other three spots in Play, a phone.

**Name chips (D91, 9 Dec 2026, Iteration 75; paper since D92, 10 Dec 2026, Iteration 76).** *The town's places are
named by chips on the screen instead of the signposts (the developer: "the default AI way make level landmark").*
- **Since D92.** The developer: "replace the UI for showing the level with this too. Remove the numbering in town UI and
  the lock symbol. UI only appear once level is available." Each chip is now a torn paper strip (`Paper_Strip`, the
  same paper as the bins' names, section 5.9) with the place's name in Permanent Marker (34 pt, ink). The badge, the
  "C", the lock, the name's muted colour and the soft shadow are gone, and a locked spot has **no chip** (it keeps its
  tape, D78). The stars and Challenge's trophy and best score stay. **Since D97 (13 Dec):** the ink pill behind the
  stars and the trophy is gone; they sit on the paper in dark gold #B07414 at 34 (an empty star in ink at 30 %), and
  the best score is in ink (§10.22). The points below describe the D91 build; where they name the badge, the lock or
  the ink pill, read them with this in mind.
- **What the player sees.** Over each spot's litter pile, on the town screen only, a kraft chip: a green stencil badge
  with the level (1, 2, 3; C for the Recycling Corner), the place's name, then a lock (locked), nothing (open, not yet
  finished), three stars on an ink pill (finished; gold for each one earned) or a gold trophy and the best score
  (Challenge, once played). A locked chip has a muted badge and name. Each is tilted a little (−1.5°, 1.2°, −0.8°,
  1.5°). Tapping one walks the player to its spot.
- **How it runs.**
  1. `TownController.Refresh` works out each spot's `SpotState` (as before).
  2. It calls `spot.Show(state)`: the litter, or the clean place.
  3. It calls `spot.Chip.Show(name, TownRules.ChipFor(state, isChallenge, best))`; the name comes from the spot's Name
     Key. Since D92 `Show` hides the chip (`SetActive(false)`) while its status is Locked; before, a badge (the Level
     Number, or `town.chipChallenge` "C") came first.
  4. `TownController` subscribes to each chip's `Clicked` when it is built (unsubscribes in `Dispose`). A click closes an
     open card (`CloseCardForWalk`) and calls `WalkToSpot`: the spot opens at once when the player is already within
     Arrive Distance, otherwise `TownPlayerView.WalkTo` the stand point, and the card opens on arrival.
  5. Every frame the chip's own `WorldPointFollower` keeps it over its `ChipAnchor` (section 2, *Interface over a point
     of the 3D scene*).
- **`TownRules.ChipFor(state, isChallenge, challengeBest)`.** Not unlocked → Locked; unlocked, not finished → Open;
  finished → Stars (clamped 0–3) for a level, Best (the best score, at least 0) for Challenge. It returns a `SpotChip`
  (Status, Value).
- **Inspector references.**
  - `WorldPointFollower`: Target (the spot's ChipAnchor), World Camera (`Dioramas/Diorama_Menu/Camera`, the
    TownInstaller's Town Camera), Offset (0, 6), Margin 0.02, Group (the chip's CanvasGroup), Keep Clear Of (StarPlate,
    HintChip, BackButton).
  - `TownSpotChipView`: Button, Name Label, Star Row, Stars (3), Star Earned / Empty, Best Row, Best Score (since D92;
    the badge, the name colours and the lock slots are gone).
  - `TownSpotView` → Chip: the slot that links a spot to its chip.
- **Scene objects (MainMenu).**
  - `Dioramas/Diorama_Menu/Town/Spots/Spot_*/ChipAnchor`: an empty 0.3 m above the pile's highest point. Move it in
    the Scene view to move the chip.
  - `MenuScreens/Screen_Town/TownCanvas/SpotChips` (full screen, the canvas's first child, so the chips draw under the
    HUD) → `Chip_Campus`, `Chip_Kitchen`, `Chip_GotongRoyong`, `Chip_Challenge`.
  - Each chip (since D92): Image `Paper_Strip` (Sliced, Pixels Per Unit Multiplier 2.5), CanvasGroup, Horizontal
    Layout Group (padding 24, 26, 12, 14) with a Content Size Fitter (the chip grows with the name), Button (no
    transition), `UiClickSound`, `HoverFeedback`, `WorldPointFollower`, `TownSpotChipView`; children `Name`,
    `Stars/Star1–3`, `Best/Trophy`, `Best/Score`. (D91: `Px_Card`, `UiSoftShadow`, `Badge/Number`, `Lock`.) The
    pivot is at the chip's bottom middle, so it stands on its anchor.
  - Gone: each spot's `Sign` with its `TapArea_SignBoard` and `TapArea_SignPole`.
- **The tool.** Recreo → Tools → Town → **Build spot name chips (MainMenu, open scene)** (`Editor/TownChipTool.cs`). Safe
  to run again: it rebuilds the chips but keeps each ChipAnchor where it is. The look is set by constants at the top of
  the tool (anchor height, offset, tilts, colours). It also writes the hint and, if it removed a sign, rebakes
  `TownWalk`. *Build town in MainMenu* calls it. In Edit Mode every chip shows, open, so all four can be seen and
  edited (since D92; the game hides the locked ones).
- **Tap areas.** The sign's two tap areas went with it; *Fit spot tap areas* deletes any left, and the content check is
  now `Town_SpotTapAreas_HugThePile_AndNoMarker`.
- **Design choices.**
  - On the screen, not in the 3D scene: the names stay readable at any distance and in the kit's look, and no prop
    only labels things (tell 4 of the look check, `NextUpdate.md`).
  - Viewport mapping (0–1 times the parent's size) instead of screen pixels, so the Canvas Scaler doesn't matter.
  - Placed just before the canvases are drawn, after Cinemachine moves the camera, so the chips never trail a frame.
  - The chips sit under the HUD and move clear of it rather than covering it.
- **Limits.**
  - A chip whose spot is off screen hides; there is no arrow at the edge (the developer's choice).
  - Chips move clear of the HUD but not of each other.
  - The overlap check ignores the chip's small tilt.
  - The follower needs a full-screen parent and a camera that draws the whole screen.
- **Debugging.**
  - No chips → the town screen must be open (they live on `TownCanvas`), and `SpotChips` must be active. Each chip's
    `WorldPointFollower` needs Target and World Camera (run the tool again).
  - A chip in the wrong place → move its `ChipAnchor`; check World Camera is `Diorama_Menu/Camera`.
  - A chip never shows → its anchor may be behind the camera or outside the margin (the chip's CanvasGroup alpha stays
    0).
  - A tap on a chip does nothing → its CanvasGroup must be interactable (it is off while hidden), its Button must
    exist, and `TownSpotView` → Chip must point to it (the controller subscribes through that slot).
  - A chip missing on an open spot, shown on a locked one, or the wrong stars → `TownRules.ChipFor` and the saved
    bests (§13).
  - A chip under the star plate, the hint or Back → its Keep Clear Of list.
- **How to test.** Take a PlayerPrefs backup, then Play in MainMenu → Play.
  1. Check that each open spot has its chip (name, stars) and that a locked spot has none.
  2. Walk until a spot leaves the screen (its chip goes), then come back.
  3. Tap a chip: the player walks there and the card opens.
  4. Check the green dotted path leads to the next spot to clean.
  5. Switch to Malay and look again.
  `TownTests.NameChipShowsALockTheBestStarsOrTheBestChallengeScore` and `ContentTests.Town_SpotNameChips_AreSavedAndWired`
  check the rule and the saved scene.
- **Status.** ✅ Play, Claude, 9 Dec 2026 (English, 1920 × 1080): The House 2 stars, Community Yard 3 stars, Recycling
  Corner trophy 425, Campus hidden off screen, the new hint; a chip tap brought the player to the Recycling Corner and
  opened its card; The House's chip clear of the star plate after the fix for defect 60. ⚠️ Not seen: Malay, a locked
  chip in Play, other aspect ratios, a phone, the developer's test.
- **Status since D92.** ✅ Play, Claude, 10 Dec 2026 (English, fresh progress: Campus Bus Stop's paper chip only, the
  locked spots without one; `Screenshot/D92_PaperChips_Town_Play.png`); the look accepted by the developer. ⚠️ Not
  seen: a finished spot's stars and Challenge's trophy on the paper, Malay, a phone.

### 10.15 Credits (D82, 2 Dec 2026, Iteration 62)

**Purpose.** The beta (4 Dec 2026) is the first build given to other people, so the game must credit what it uses.
Two models are **CC BY 4.0** and *require* a credit that names the title, the creator, the source, the licence and
that they were changed: purepoly's "Free Low Poly Forest" (the walkable town's trees and grass) and patrakeevasveta's
"Old red bicycle" (the menu town's bicycle). The fonts (SIL Open Font License) and the MIT code expect a credit;
the CC0 sounds, music and Poly Haven props don't need one, but naming them is good practice. The credits sit behind
an **"i" info button** at the left of the main menu's icon row and open as a **pop-up card** over the main menu, like
the mode choice did until D93, not as a menu screen of its own (the camera stays where it is). It is not a game mechanic, so it has
no tutorial lesson or How to Play page. ARCS: none directly (it is information, not motivation).

**The last lines (D127, 23 Dec 2026)** name Claude by Anthropic (`credits.claude`), with the pixel mascot under them (`Content/ClaudeMascot`, an `Image` with a `LayoutElement` 96 high; `Art/UI/Credits/Credits_ClaudeMascot.png`). ⚠️ *Build credits* makes the text again but not the picture: add the Image by hand after running it.

**What the player sees.** Hover the "i": it grows and shows "Kredit / Credits". Click it: the dark layer fades in and
the kraft card grows into place (`PopupPanel`, 3.8), with "KREDIT" on its stencil plate and a list that starts at the
top: a one-line description of Recreo; *Dibangunkan oleh / Made by* (developer, supervisor, the UiTM final-year
project: **placeholders in brackets** until the developer gives the names); *Model 3D / 3D models* (the two CC BY
models with their links and "modified", the two Poly Haven props, the CC BY licence link, and that every other
model was made for Recreo in Blender); *Fon / Fonts*; *Bunyi dan muzik / Sound and music* (Kenney's three packs,
MintoDog's three tracks); *Perisian dan kod / Software and code* (Unity's packages, PrimeTween, mob-sakai's three
packages, the two MIT toon shaders); *Alat / Tools* (Blender, Figma); "Terima kasih kerana bermain! / Thank you for
playing!". The list scrolls (mouse wheel, drag, or the slim scrollbar at the right). X closes the card.

**How it works.**
```
MainMenuView.Awake → creditsButton.onClick → CreditsClicked;  creditsCloseButton.onClick → CreditsCloseClicked
MainMenuController (constructor) → view.ShowCredits(false)   (closed when the menu opens)
i → OnCreditsClicked      → view.ShowCredits(true)  → PopupPanel.SetOpen(creditsPanel, true); Content back to the top
X → OnCreditsCloseClicked → view.ShowCredits(false) → PopupPanel.SetOpen(creditsPanel, false)
Each text's LocalizedText puts in the Malay or English line from the string tables (3.7).
```
No EventBus message is involved: only the main menu needs to know, so the view's own C# events are enough (the same
as the mode choice had). `ShowCredits` puts the list back at the top by setting the Content's `anchoredPosition.y` to 0
(the Content's pivot is at its top), not with `verticalNormalizedPosition`, because a panel that was just switched on
hasn't rebuilt its layout yet and a normalized position could be lost. The view's credits fields are null-checked, so
a MainMenu scene without the credits still works (the "i" just isn't there).

**Scripts.** `MainMenuView` (fields `creditsButton`, `creditsPanel`, `creditsCloseButton`, `creditsScroll`; events
`CreditsClicked`, `CreditsCloseClicked`; method `ShowCredits(bool)`), `MainMenuController` (`OnCreditsClicked`,
`OnCreditsCloseClicked`, subscribed in the constructor and removed in `Dispose`), and the Editor tool `CreditsTool`.

**The objects (saved in MainMenu, built by `CreditsTool`).**
| Object | What it is |
|---|---|
| `MainMenuCanvas/IconButtons/InfoButton` | A copy of `SettingsButton` (kraft card, `Button`, `UiClickSound`, `HoverFeedback`, `UiSoftShadow`) with `Icon` = `Art/UI/Px_IconInfo.png` (white, tinted ink; drawn in Figma on the kit's 24-unit icon grid, file "Recreo - UI mockup v1.8 (Copy)", frame `Export/Px_IconInfo`, imported like `Px_IconGear`) and `Tooltip/Label` key `menu.credits`. The row grew to 700 × 130 and the other four buttons kept their places |
| `MainMenuCanvas/CreditsPanel` (saved **off**, last child so it covers everything) | First a copy of `ModePanel` (removed by D93; *Build credits* now rebuilds the card from itself): full-screen 55 % black `Image` that blocks clicks, `CanvasGroup`, `PopupPanel` (card = its `Card`) |
| `…/Card` | Kraft card, 1240 × 740, 40 below the middle (its top stays under the icon row, also on a 19.5:9 phone) |
| `…/Card/TitlePlate/Title` | Saira Stencil One on the cardboard plate, key `credits.title` |
| `…/Card/Scroll` | `ScrollRect` (vertical only, Elastic 0.1, inertia, wheel sensitivity 40, scrollbar always shown); 70 in from the sides, 168 below the top, 46 above the bottom |
| `…/Scroll/Viewport` | `RectMask2D` + a clear `Image` (catches drags); 40 narrower than Scroll, for the scrollbar |
| `…/Viewport/Content` | `VerticalLayoutGroup` (spacing 6, padding 4/4/4/24, controls the children's width and height) + `ContentSizeFitter` (vertical: Preferred Size); 14 texts named after their keys: a heading (Permanent Marker 34 since D96, was Archivo Bold; ink, 22 above it) and a body (Patrick Hand 30 since D96, was Archivo Medium 26; ink, 10 between paragraphs) per section; the first and last lines centred (Patrick Hand 34.5 drawn bold, was Archivo Bold 30). Raycast Target off on the texts |
| `…/Scroll/Scrollbar` | 14 wide at the right: kraft track `#C1A47E`, muted brown handle `#6A5642` (`Sliding Area/Handle`) |
| `…/Card/CloseButton` | The mode panel's X, drawn over the list |

**Changing the text.** Every line is in `Data/Localization/StringTable_ms.asset` and `StringTable_en.asset` (keys
`menu.credits`, `credits.title`, `credits.intro`, `credits.<section>.heading` and `.body` for team, models, fonts,
sound, code and tools, `credits.thanks`). Edit them there, in both tables; a body's lines are separated by line
breaks. **The developer's, supervisor's and programme names** are the bracketed placeholders in `credits.team.body`.
Running *Build credits* again writes the tool's text back (its table is `CreditsTool.Strings()`), so after editing
the tables by hand, copy the change into `Strings()` too, or don't run the tool again. A new section needs a pair in
`CreditsTool.Sections` and its keys in `Strings()`, then *Build credits*. A new asset that needs a credit (for
example the Permanent Marker font for the logo, D83, added on 2 Dec 2026): add it to the right body in `Strings()`
and run the tool.

**Rebuilding.** Open MainMenu (Recreo → Tools → Menu screens → Preview: Main menu), then **Recreo → Tools → Credits →
Build credits (MainMenu, open scene)**. It sets the strings, imports the icon, deletes and re-copies `InfoButton`
and `CreditsPanel` (so hand changes to them are lost: change the tool instead), wires `MainMenuView` and saves the
scene. To look at the card in Edit Mode, tick `CreditsPanel` on, look, and tick it off again before saving.

**Design decisions and limits.**
- A pop-up, not a seventh menu screen (the developer, 2 Dec 2026): it opens instantly over the main menu, needs no
  camera spot in the town, and reuses the look and animation the mode choice had (removed by D93).
- One text per section rather than one long text: each heading and body is translated on its own, and the layout
  grows with the text, so a longer Malay line can't overflow.
- The links are plain text (not clickable): the beta needs the credit shown, not a browser. The MIT licences ask for
  their full notice "in all copies"; showing the name and licence here is the usual practice for games, and the full
  texts stay with the packages (⚠️ ship them as a text file if the university or a store asks).
- The developer's, supervisor's and programme names are placeholders ("Placeholders for now", 2 Dec 2026); no AI
  credit line was chosen (`REPORT_CHANGES.md` U106j).
- Failure cases: an empty `creditsButton` / `creditsPanel` slot → the "i" does nothing (the null checks keep the rest
  of the menu working); `Px_IconInfo.png` missing → the copied button keeps the gear icon (the tool reports it); a
  `credits.*` key missing in one table → `ContentTests` fails.

**How to test.** Play from MainMenu: hover the "i" (grows, "Kredit"); click it (the card pops in at the top of the
list); scroll to "Terima kasih kerana bermain!" with the wheel and by dragging; X closes it; open it again (back at
the top); switch the language in Settings and open it again; with Reduce animations on it still opens and closes.
`ContentTests.MainMenu_HasTheCredits_WithTheRequiredCcByCredits` checks the button, the panel saved off, the four
view slots and that both tables keep the two CC BY credits (title, creator, link, licence link, "modified" twice).

| Problem | Check |
|---|---|
| The "i" isn't there | run *Build credits* with MainMenu open |
| The "i" does nothing | `MainMenuView` → Credits Button / Credits Panel; Console for errors |
| The list doesn't scroll | `Scroll` → Content and Viewport are set; `Content` has its `ContentSizeFitter`; the text is taller than the window |
| The list opens halfway down | `Content`'s pivot must be y 1 (top) |
| A line shows a key name (`credits.…`) | the key is missing in that language's table |
| A drag on the list moves nothing | `Viewport`'s clear `Image` has Raycast Target on |

**Verification.** ✅ 2 Dec 2026 in Play (English, simulated clicks, screenshots): the "i" opens the card under the
icon row, the list scrolls to its end, X closes it, no console errors; the icon row in Edit Mode. 394/394 Edit Mode
tests. ⚠️ Not seen: the Malay text in Play, a real mouse wheel and finger drag, a phone's 19.5:9 screen, Reduce
animations on.

### 10.16 Main menu logo (D83, 2 Dec 2026, Iteration 63)

**Purpose.** The game's name on the main menu is its logo, so it gets a look of its own: the word **Recreo** written in
marker on a piece of kraft board stuck up with two strips of tape, with "this side up" arrows at its top right. The
developer chose this on 2 Dec 2026 from the Figma mockups: direction U's marker plate with direction V's arrows, for the
main menu logo only. Every other title (the menu screens, Pause, Results, the nickname card) keeps V's stencil plate.

**Where in Figma.** File "Recreo - UI mockup v1.8 (Copy)", frame "Main menu extras · V", component
"Logo/Recreo (U marker + V arrows)" (node `2028:5145`); the arrows are node `2028:5214`.

**What is in the scene** (`MainMenu`, `MenuScreens/Screen_MainMenu/MainMenuCanvas/TitlePlate`, all saved, visible in
Edit Mode):

| Object | Components | Values |
|---|---|---|
| `TitlePlate` | `Image` (Tiled `Px_Cardboard`, white, material `M_UiShadowed`, no raycast), `HorizontalLayoutGroup`, `ContentSizeFitter`, `UiSoftShadow` | z rotation −1.5° (clockwise), scale 0.8; padding 170 / 170 / 11 / 19, so the plate is Figma's 866 × 252 (253 after rounding) |
| `TitlePlate/Title` | `TextMeshProUGUI` (and a disabled `UiTextShadow`) | "Recreo", `PermanentMarker SDF`, 156 pt, ink #2C1E12, centred, no wrap, no raycast |
| `TitlePlate/Arrows` | `Image` (`Px_TitleArrows`, preserve aspect), `LayoutElement` (ignore layout) | 70 × 60, anchored to the plate's top-right corner, centre (−93, −48), so the arrow tips almost touch the right tape |
| `TitlePlate/TapeLeft` | `Image` (no sprite), `LayoutElement` (ignore layout) | 150 × 44, cream #F3E3B5 at 88 %, top-left corner, centre (39, −16), −8° |
| `TitlePlate/TapeRight` | same | top-right corner, centre (−51, 7), 7° |

The children are drawn in that order, so the tapes lie over the board and the arrows. `MainMenuCanvas`'s
`MenuIdleMotion` still floats `TitlePlate` (it only moves `anchoredPosition`), and the `MenuScreens` entrance multiplies
the stored scale, so the 0.8 is kept. No script reads the logo at run time: it is plain saved UI.

**Assets.**
- `Assets/ThirdParty/PermanentMarker/PermanentMarker-Regular.ttf` with `LICENSE.txt` (Apache License 2.0) and
  `SOURCE.md` (Font Diner, Google Fonts); the font is credited in the credits (10.15, `credits.fonts.body`).
- `Art/Fonts/PermanentMarker SDF.asset`: a dynamic TMP font asset made by `UiKitTool.MakeFont` (SDFAA, 72 pt sampling,
  padding 7, 1024 atlas). Permanent Marker draws lower case as small capitals, so "Recreo" looks like the design.
- `Art/UI/Px_TitleArrows.png`: the two arrows exported from Figma (210 × 180, ink at 75 %), imported as a Sprite by
  the `PixelUiImport` rule for `Px_*` files.

**The tool.** `Editor/MenuLogoTool.cs`, menu **Recreo → Tools → UI kit → Main menu logo (MainMenu, open scene)**.
`Build()`:
1. checks that `MainMenu` is the open scene and makes the font asset if it is missing;
2. finds `TitlePlate` and its `Title` under `MenuScreens` (D70) and restyles them in place, so the idle motion's
   reference and the plate's position are kept;
3. measures the word with `TMP_Text.GetPreferredValues` and sets the layout padding so the plate is Figma's size
   whatever the font's line box (`TextLift` 4 px raises the word a little, as in Figma);
4. tilts and scales the plate, adds `UiSoftShadow` with `M_UiShadowed`;
5. deletes and remakes `Arrows`, `TapeLeft` and `TapeRight` (`Piece()`: anchored to a plate corner, centre pivot,
   ignored by the layout group);
6. saves the scene and reports the word's size, the plate's size and the padding.

All the numbers are constants at the top of the file, in Figma's pixels. It is safe to run again.

**Design decisions and limits.**
- Scaled to 80 %: at Figma's full size the right tape would cover the "i" button (10.15). At 0.8 it clears the icon
  row by about 20 px on a 16:9 screen. ⚠️ A narrower window (4:3) or a phone's 19.5:9 screen has not been looked at.
- The arrows were moved up from Figma's y −76 to −48 at the developer's word ("Make the upward arrow to the top right
  tape ..., almost touching").
- The tapes are plain cream rectangles, as in Figma (no torn edges).
- No soft text shadow on the word: it smudges dark lettering on cardboard (the same rule as the other plates).
- *Put titles on cardboard* (10.11) skips the logo because it only picks texts in the Saira title font; if somebody
  sets the logo back to Saira, that step would restyle it as a stencil plate again.
- Failure cases: `PermanentMarker SDF.asset` missing → the word falls back to TMP's default font (run the tool to make
  it again); the tool run with another scene open → "open the MainMenu scene first"; `TitlePlate` renamed or moved →
  "...TitlePlate/Title (with its layout group) not found".

**How to test.** Open `MainMenu` in Edit Mode: the logo is tilted, taped and has its arrows. Press Play: the logo floats
gently with the menu, the tapes and arrows move with it, the "i" at the top right is not covered. Try a 4:3 and a 19.5:9
Game view. `ContentTests.MainMenu_Logo_IsTheMarkerPlate_AndItsFontIsCredited` checks the font asset and licence, that
the scene uses the font, the three pieces and the arrows sprite, and that both string tables credit Permanent Marker.

| Problem | Check |
|---|---|
| The logo is in the stencil font again | someone ran *Put titles on cardboard* after setting the logo to Saira; run *Main menu logo* |
| Squares instead of letters | `PermanentMarker SDF.asset` lost its atlas or the TTF moved: run *Main menu logo* (it remakes the font) |
| The tape covers the "i" | the plate's scale (should be 0.8) or the icon row moved; `MenuLogoTool.Scale` |
| The logo doesn't float | `MainMenuCanvas` → `MenuIdleMotion` → Title must be `TitlePlate` |
| The tapes sit wrongly after a size change | the tapes are anchored to the plate's corners: change `PlateSize` / padding, run the tool again |

**The book icon (same day).** At the developer's request the Recycling Guide's book icon (`Px_IconBook.png`, top right
of the main menu) has a short bookmark line at its bottom right, half a unit inside the cover's right side (x 19.5 of the
24-unit grid, from y 18 to 23), "almost in line with the book cover". The original is archived in
`Archive/2026-12-02_book_icon/`; `ArtSource/UI/make_cardboard_ui.py` (`i_book`) draws the same line. The icon is white
and tinted ink by the button, like the other icons.

**Verification.** ✅ 2 Dec 2026 in Edit Mode (scene view and Game view screenshots: the plate, tapes and arrows) and in
Play (English, 16:9): the logo floats, tilted at 80 %, the arrows nearly touch the right tape, no console errors; the
book icon's new line seen in Play. 395/395 Edit Mode tests. ⚠️ Not seen: 4:3 and phone screens, Reduce animations on,
the Malay menu in Play (the logo itself has no translated text).

### 10.17 Click ripple in the walkable town (D84, 2 Dec 2026, Iteration 64)

**Purpose.** In the walkable town (10.14) the player taps where the figure should walk. Until now nothing showed where
the tap landed, so a tap on a far corner felt like nothing happened until the figure turned. Now a small green **ripple**
appears on the ground at the place the figure walks to: a ring grows and fades while four chevrons close in on it, in
about 0.4 s, with a soft tap sound. It is Recreo's version of the "click to move" marker of many games (ARCS: Confidence,
the player sees that the tap was understood). Designed in Figma beside direction V; the developer approved the plan and
asked for the sound on 2 Dec 2026.

**Where in Figma.** File "Recreo - UI mockup v1.8 (Copy)", frame "Main menu extras · V" (node `2028:4972`): the
components **Click/Ring** (`2028:5087`) and **Click/Chevron** (`2028:5091`), exported from the frames
**Export/Px_ClickRing** (`2028:5206`, 256 px) and **Export/Px_ClickChevron** (`2028:5210`, 128 px). The ring is the kit
green with a dark ink edge; the chevron is a small green arrowhead with the same edge.

**When it shows (the developer's answers, 2 Dec).**
- A tap on the **street** (anywhere on the walking area): at the point the figure walks to (the nearest walkable
  point under the tap).
- A tap on a **spot** (Level 1–3, Challenge): at that spot's stand point, where the figure walks to.
- Only when the walk really starts: a tap that finds no walkable point shows nothing (and plays no sound).
- **Reduce animations on: no ripple at all** (the sound still plays: it is a sound, not motion).
- Quick taps: up to four ripples fade at once; a fifth tap restarts the oldest.
- Nothing about the ripple is taught in the tutorial or How to Play for now (the developer: the tutorial's walkable
  area, D86, will teach tap-to-move itself).

**How it runs.**
1. `TownController.Tick` reads a tap and calls `TownPlayerView.WalkTo(point)` (10.14, step 3).
2. `WalkTo` snaps the point to the NavMesh (`NavMesh.SamplePosition`) and calls `agent.SetDestination`. Only if that
   succeeds it raises its C# event **`WalkStarted(destination)`**, with the snapped point.
3. `TownController.OnWalkStarted` (subscribed in its constructor, removed in `Dispose`):
   - calls `TapRipplePool.Play(destination)` if the installer gave it a pool;
   - publishes **`TownWalkStarted`** on the EventBus (3.3).
4. `TapRipplePool.Play` returns at once when `MotionPreference.Reduced` is on. Otherwise it picks the first saved
   ripple that is not playing (or the one that started longest ago) and calls its `Play`.
5. `TapRippleView.Play` moves the ripple to the point (5 cm up, so it clears the paving), switches it on and starts one
   PrimeTween value tween from 0 to 1 over `seconds`, on **unscaled time**. Each step calls `Apply(t)`, which sets the
   ring's size and the chevrons' places, sizes and alpha. When the tween ends the ripple switches itself off.
6. `GameAudio` hears `TownWalkStarted` and plays `AudioConfig` → Town Tap at Town Tap Volume (3.5).
7. When the town screen closes, `TownInstaller.OnDisable` calls `TapRipplePool.HideAll()`, so no ripple is left on
   the main menu's view of the town.

**What one ripple does over its 0.4 s** (`TapRippleView.Apply(t)`, t from 0 to 1):

| Part | Size or place | Alpha |
|---|---|---|
| Ring | grows from 0.3 m to 1.05 m wide, fast at first then slowing (ease-out) | full until 45 % of the time, then fades to 0 |
| Four chevrons (N, E, S, W) | start 0.85 m from the middle and close in to 0.25 m (smooth start and end); each 0.2 m wide, pointing at the middle | fade in over the first 8 %, full until 60 %, then fade to 0 |

The colours are not in the materials: both materials are white and the textures are white with a dark edge, so the
view multiplies them by its **tint** (#5DBB63, the kit green) through a `MaterialPropertyBlock` (`_BaseColor`, with the
alpha in it). The dark ink edge stays dark whatever the tint. No material is copied at run time.

**Scripts.**

| Script | Kind | Job |
|---|---|---|
| `View/TapRippleView.cs` | view (MonoBehaviour, on the prefab root) | One ripple: `Play(ground)`, `Hide()`, `Apply(t)` (also used by the tool to save the prefab half-way, so it can be seen in the Prefab view), `ChevronRotation(i)` (the turn that lays a chevron flat pointing at the middle), `Playing`, `StartedAt` |
| `View/TapRipplePool.cs` | view (MonoBehaviour, on `Town/TapRipples`) | Holds the saved ripples (`ripples` slot); `Play(ground)` (skips with Reduce animations; picks a free or the oldest ripple), `HideAll()`, `Count` |
| `TownEvents.cs` | message | `TownWalkStarted` (readonly struct; `Destination`) |
| `View/TownPlayerView.cs` (changed) | view | New `event Action<Vector3> WalkStarted`, raised in `WalkTo` after `SetDestination` succeeds |
| `Controller/TownController.cs` (changed) | plain C# | New optional constructor argument `ripples` (after `path`); `OnWalkStarted` plays the ripple and publishes `TownWalkStarted` |
| `TownInstaller.cs` (changed) | composition root | New slot **Ripples** (`TapRipplePool`), passed to the controller; `OnDisable` hides all ripples |
| `Core/Services/AudioService.cs`, `Data/AudioConfig.cs`, `Audio/GameAudio.cs` (changed) | service, data, view | `PlaySfx(clip, volumeScale)`; the Walkable town slots `townTap`, `townTapVolume`; `TownWalkStarted` → the tap sound |
| `Editor/TapRippleTool.cs` | Editor tool | Builds everything below (see "The tool") |

**What is saved (all visible in Edit Mode).**
- Prefab **`Prefabs/Town/Town_TapRipple.prefab`**: root `Town_TapRipple` (layer Diorama3D; `NavMeshModifier` with
  Ignore From Build, so a rebake of the walking area never counts it; `TapRippleView`), children `Ring` (a quad laid
  flat, `TOWN_ClickRing.mat`) and `Chevron_N`, `Chevron_E`, `Chevron_S`, `Chevron_W` (quads laid flat and turned to point
  inward, `TOWN_ClickChevron.mat`). The quads have **no collider** (taps go through them to the floor), cast and receive
  no shadows, use no light or reflection probes and draw no motion vectors. Saved half-way through (`Apply(0.5)`).
- Scene `MainMenu`: **`Dioramas/Diorama_Menu/Town/TapRipples`** (`TapRipplePool`) with four prefab copies
  `Ripple_1` … `Ripple_4`, saved **inactive** (they show only while they play); `MenuScreens/Screen_Town/TownInstaller`
  → Ripples = that pool.
- Materials `Art/Materials/Town/TOWN_ClickRing.mat`, `TOWN_ClickChevron.mat`: URP Unlit, transparent, white (made by
  `TownTool.UnlitMaterial`, like `TOWN_PathDots`).
- Textures `Art/Models/Town/TOWN_ClickRing.png` (256 px) and `TOWN_ClickChevron.png` (128 px), from the Figma exports.
  Imported as plain textures (Default, sRGB, alpha is transparency, mipmaps, clamped, trilinear, aniso 4). They are not
  in `Art/UI`: the `PixelUiImport` rule turns every `Art/UI/Px_*` file into a UI sprite without mipmaps, and on a slanted
  ground the thin ink edge would shimmer without mipmaps.
- Sound `Audio/SFX/drop_002.ogg` (Kenney, "Interface Sounds", CC0; 0.19 s), in `AudioConfig.asset` → Town Tap, at Town
  Tap Volume 0.45. Kenney's sounds are already named in the credits (10.15).

**Why the copies are saved, not made at run time.** The ripples are a pool of saved objects (editor-first rule): you
can select `Ripple_1`, switch it on and see it in the Scene view; the prefab holds the look. Only their place, size and
alpha change while playing. Four is enough for quick taps (each lasts 0.4 s).

**The tool.** `Editor/TapRippleTool.cs`, menu **Recreo → Tools → Town → Build tap ripples (MainMenu, open scene)**:
sets the two textures' import, makes the two materials, saves the prefab, rebuilds `Town/TapRipples` with `PoolSize`
(4) copies, wires `TownInstaller` → Ripples and `AudioConfig` → Town Tap, and saves the scene. Safe to run again (it
rebuilds its own prefab and pool). Change the ripple's timing, sizes and colour on the prefab's `TapRippleView`, not in
the tool.

**Inspector settings** (`Town_TapRipple` → `TapRippleView`):

| Field | Default | What it does |
|---|---|---|
| Ring, Chevrons | the five quads | the renderers it animates (chevrons in the order N, E, S, W) |
| Seconds | 0.4 | how long one ripple lasts |
| Ring Fade From, Chevron Fade From | 0.45, 0.6 | when each part starts to fade, as a share of the time |
| Ring Start Size, Ring End Size | 0.3, 1.05 m | the ring's width at the start and the end |
| Chevron Start Radius, Chevron End Radius | 0.85, 0.25 m | how far from the middle the chevrons start and end |
| Chevron Size | 0.2 m | one chevron's width |
| Tint | #5DBB63 | multiplies the white parts |
| Lift | 0.05 m | the height above the walking area (the same as the dotted path) |

`AudioConfig` → Walkable town → **Town Tap** (the clip; empty = silent) and **Town Tap Volume** (0 to 1, a share of the
sound-effects slider).

**Design decisions and limits.**
- The ripple is drawn by the town camera, in 3D on the ground, not as UI, so it sits in the scene with the right depth
  (a lamp post or the figure in front of it hides it) and is seen at the camera's slant like the dotted path.
- The ripple marks where the figure **will walk to**, not the exact pixel tapped: a tap on a wall or a tree shows the
  ripple on the nearest walkable ground, which is what the player needs to know.
- With Reduce animations the ripple is skipped completely (the developer's choice), but the sound stays, so a tap still
  has feedback.
- Unscaled time: the town is a menu screen; if anything ever pauses the time scale, a ripple must not freeze on the street.
- The tap sound plays on every walk-starting tap, so it is quieter than a button click (0.45).
- Failure cases: `TownInstaller` → Ripples empty → no ripple, everything else works (the slot is optional); the pool's
  list empty → no ripple; the textures moved back into `Art/UI` → they become sprites without mipmaps (the content test
  fails); `AudioConfig` → Town Tap empty → silent taps.

**How to test.** Take a PlayerPrefs backup. Enter Play in `MainMenu`, Play → Journey. Tap the street: the figure walks
and a green ring with closing chevrons appears where it walks to, then fades; a soft tap sounds. Tap a spot's sign: the
ripple shows at the spot's stand point. Tap quickly four or five times: several ripples fade at once, nothing sticks.
Press Back: no ripple stays on the main menu. Settings → Reduce animations on, Journey again: taps walk the figure with
the sound but no ripple. To watch one slowly, set `Ripple_1` … `Ripple_4` → Seconds to 5 in Play Mode (it reverts on
leaving Play). `ContentTests.Town_HasTheClickRipple_SavedPoolPrefabAndSound` checks the prefab (view, ring, four
chevrons each pointing at the middle, no colliders, layer Diorama3D, NavMeshModifier ignoring the build), both textures
imported as plain textures with mipmaps, the saved pool in the scene (at least three copies of the prefab), and the tap
sound wired with a volume between 0.05 and 1.

| Problem | Check |
|---|---|
| No ripple at all | Reduce animations on? `TownInstaller` → Ripples set? `TapRipples` → Ripples list filled? Run *Build tap ripples* |
| A white or black square instead of a ring | the materials lost their texture or became opaque: run *Build tap ripples* |
| The ring flickers or is half hidden by the paving | `TapRippleView` → Lift (0.05) |
| The thin edge shimmers at a distance | the textures' mipmaps are off (moved into `Art/UI`?): move them back to `Art/Models/Town` and run the tool |
| Chevrons point outward | `TapRippleView.ChevronRotation` changed: run the tool again (it re-lays the chevrons) and the content test |
| A ripple stays on the main menu | `TownInstaller.OnDisable` must call `HideAll` |
| No tap sound | `AudioConfig` → Town Tap, the sound-effects slider, `GameAudio` on Systems |
| The figure walks oddly round the ripple | the prefab's `NavMeshModifier` must Ignore From Build; rebake the walking area (Place walk models) |

**Verification.** ✅ 2 Dec 2026 in Play (English, 16:9, a street tap by simulated click): the figure walked and the
ripple appeared at its destination, a green ring with its dark edge, flat on the ground at the camera's slant, the
chevrons pointing inward, behind nearer objects; no console errors (watched with Seconds raised to 40 in Play Mode
only, as tool calls are slower than 0.4 s). ✅ Saved objects read back (prefab, pool of four, slots, the textures'
import, the sound slot). 396/396 Edit Mode tests. ⚠️ Not seen: a spot tap's ripple at the stand point, the tap sound
heard, Reduce animations giving no ripple, the real 0.4 s by eye, quick taps reusing the pool, a phone.

### 10.18 Kraft cursor set (D85, 2 Dec 2026, Iteration 65)

**Purpose.** On Windows the mouse pointer was the system's white arrow, the one thing on screen not in the cardboard
kit's look, and it never showed what a click would do. Now the game draws its own cursors, and the cursor changes
before the click: a green arrow over anything that responds, an open hand over an item that can be picked up, a closed
hand while carrying it (ARCS: Confidence, with a little Attention). Android has no mouse pointer, so nothing changes
there. Designed in Figma beside direction V; the developer turned down the first hands ("the finger look thin and the
thumb look abnormal") and approved the redrawn ones on 2 Dec 2026.

**The five cursors** (`CursorKind`, 48 × 48 px, each with a thick cream edge and a soft shadow, like the kit's stickers):

| Kind | Picture | Shown when | Hotspot (px from the top-left) |
|---|---|---|---|
| Default | ink arrow | nothing else applies | (4, 3), the tip |
| Hover | dark green arrow | over an interactable button (any `Selectable`: buttons, toggles, sliders, dropdowns), over a town spot (its tap areas, 10.14), over a missed item that can be rescued (D54) | (4, 3) |
| Press | a smaller, lighter green arrow | while the left mouse button is held, wherever it went down (a street click too), unless an item was pressed | (4, 3) |
| Grab | open hand | over an item that can be picked up | (24, 22), the palm |
| Drag | closed hand | while an item is held: from the press, through the drag, until the button is let go | (24, 24), the middle |

These rules are Claude's recommendations, used because the developer left the questions unanswered: Press shows on any
click but not while carrying; a rescuable item shows Hover (it is tapped, not carried); there is no Settings switch.

**Where in Figma.** File "Recreo - UI mockup v1.8 (Copy)", frame "Main menu extras · V": the components
**Cursor/Default** (`2028:4990`), **Cursor/Hover** (`2028:5000`), **Cursor/Press** (`2028:5010`), **Cursor/Grab**
(`2028:5031`), **Cursor/Drag** (`2028:5065`), exported 48 px from the frames **Export/Cursor_Default** …
**Export/Cursor_Drag** (`2028:5158`–`2028:5162`). The hotspots are written on the components.

**How it runs.**
1. `Bootstrap` creates the Systems prefab before the first scene (3.1). `CursorService` sits on its root next to
   `AudioService`, so it lives for the whole game. Its `Awake` (`[DefaultExecutionOrder(-1000)]`, before other
   scripts) registers it as `ICursorService` and decides whether it is **Active**: only in a Windows build or the
   Editor (`#if UNITY_STANDALONE_WIN || UNITY_EDITOR`), only with a `CursorConfig`, and in the Editor only while
   CursorConfig → **Use In Editor** is ticked. If active it shows Default.
2. Each frame, in `LateUpdate` (after the EventSystem and the scene's scripts have handled the pointer), `Choose()`
   picks a cursor, in this order:
   1. **The left button is held.** On the first frame it sees the button held, it notes the object under the pointer
      (`pressedOn`, its `ICursorHint`). While held, it shows that object's `HeldCursor` (Drag for an item), else Press.
   2. **The pointer is over the interface** (`EventSystem.RaycastAll` finds a raycast target; the first hit is the top
      one). The top object's `ICursorHint.HoverCursor` if it has one, else Hover over an interactable `Selectable`,
      else Default (a panel, a picture, text).
   3. **Otherwise** the world hover a 3D screen reported with `SetWorldHover` (Hover over a town spot), else Default.
3. `Show(kind)` calls `Cursor.SetCursor(picture, hotspot, CursorMode.Auto)` only when the choice changes (2). An empty
   picture slot shows the system arrow.
4. The walkable town reports its hover: `TownController.UpdateHover()`, at the start of each `Tick`, only while the
   service is Active, casts the same ray a tap would (Diorama3D, triggers included) from the mouse and calls
   `SetWorldHover(Hover)` if it hits one of a spot's tap areas, else `SetWorldHover(null)`. `Dispose` (the town
   screen closing) sets it back to null. A pointer over the town's own buttons still gets the interface's answer
   first (rule 2).
5. Items answer through `ICursorHint` (`DraggableItemView`, 5.5): `HoverCursor` is Grab while the item can be picked
   up, Hover while a missed item can be rescued, else null; `HeldCursor` is Drag while it is held or being dragged.
   A rescuable item now has its `CanvasGroup` → `blocksRaycasts` on (in `VanishInto`), so the service's raycast sees it.
6. `OnDisable` (leaving Play Mode, quitting) gives back the system arrow.

**Scripts.**

| Script | Kind | Job |
|---|---|---|
| `Scripts/Data/CursorConfig.cs` | ScriptableObject (`Data/Config/CursorConfig.asset`) + enum `CursorKind` | One `CursorLook` (Texture, Hotspot) per kind; Use In Editor; `Get(kind)`; `Set(...)` for the tool (Editor only) |
| `Scripts/Features/Cursors/CursorService.cs` | MonoBehaviour service (Systems prefab) + interfaces `ICursorService`, `ICursorHint` | The choice above; `Active`; `SetWorldHover(kind)` |
| `Scripts/Features/Gameplay/View/DraggableItemView.cs` (changed) | view | Implements `ICursorHint` (Grab, Hover for a rescue, Drag) |
| `Scripts/Features/Town/Controller/TownController.cs`, `TownInstaller.cs` (changed) | controller, composition root | `UpdateHover`; the optional `ICursorService` constructor argument (after `ripples`), from `Services.TryGet` in the installer |
| `Editor/CursorTool.cs` | Editor tool | Builds the set (below) |

The service lives in the `Recreo` assembly (not `Recreo.Core` with `AudioService`) because it reads `CursorConfig`,
which is in `Scripts/Data`, and Core cannot see Data. Its namespace is `Recreo.Cursors`, not `Recreo.Pointer`, because a
`Pointer` namespace would hide the Input System's `Pointer` class that `TownController` uses.

**What is saved (all visible in Edit Mode).**
- `Art/UI/Cursors/Cursor_Default.png`, `Cursor_Hover.png`, `Cursor_Press.png`, `Cursor_Grab.png`, `Cursor_Drag.png`:
  imported as **Texture Type Cursor**, readable, no mipmaps, uncompressed, point filter, clamped. They have a folder of
  their own: the `Art/UI/Px_*` import rule would make them UI sprites.
- `Data/Config/CursorConfig.asset`: the five pictures and hotspots, Use In Editor on.
- `Resources/Systems.prefab` → root → `CursorService` → Config = `CursorConfig`.

**The tool.** `Editor/CursorTool.cs`, menu **Recreo → Tools → UI kit → Cursor set (Systems prefab)**: sets the five
pictures' import, makes or updates `CursorConfig` with the pictures and the Figma hotspots, and adds `CursorService` to
the Systems prefab's root with its config (opening the prefab's contents and saving them). Safe to run again. To change
a picture, export it from Figma at 48 px over the old file and run the tool; to move a hotspot, change it in
`CursorConfig` (or in the tool's `Set` list, so a rerun keeps it).

**Inspector settings** (`Data/Config/CursorConfig`):

| Field | Default | What it does |
|---|---|---|
| Use In Editor | on | show the kraft cursors in the Editor's Play Mode; untick to keep the system arrow while working (the Windows build always shows them) |
| Default Cursor, Hover, Press, Grab, Drag → Texture | the five pictures | an empty slot shows the system arrow for that kind |
| … → Hotspot | (4, 3) arrows, (24, 22) Grab, (24, 24) Drag | the pixel that points, from the picture's top-left |

**Design decisions and limits.**
- **Hardware cursors** (`CursorMode.Auto`): Windows draws them, so they never lag behind the mouse, cost nothing in the
  game's frame and work over every scene and pop-up. But Windows draws them at their own size (48 px) whatever the
  screen's scaling or its large-cursor setting, so on a 4K screen they may look small (not looked at).
- One service for the whole game: views that want their own cursor implement `ICursorHint`; the service knows nothing
  about items or the town (loose coupling, `UNITY_ARCHITECTURE.md`).
- The press is noted on the first frame the service sees the button held, not from `wasPressedThisFrame`, which a frame
  can miss (seen with queued input): otherwise a press on an item could show Press instead of Drag.
- The town's hover ray runs only while the service is Active, so Android does no extra work.
- Failure cases: no `CursorConfig` → a warning in the Console and the system arrow; Use In Editor off → the system
  arrow in the Editor only; a picture imported as something other than Cursor → Unity warns that it is not a cursor
  texture and may draw it wrongly (the content test fails); a view that blocks raycasts over an item would hide its
  Grab.

**How to test.** In the Editor (Use In Editor on) enter Play in `MainMenu`. Move over Play: a green arrow; over empty
space: the ink arrow; hold the button: the lighter, smaller arrow. Play → Journey: over a litter pile, its sign or the
"!": the green arrow; on the paving behind the pile: the ink arrow. Start Level 1: over an item an open hand; press and
drag it: a closed hand; let go: the open hand again. In Level 2, let an item vanish and point at it while it can be
rescued: the green arrow. In a Windows build all of the same. `ContentTests.Cursors_AreImportedConfiguredAndInTheSystemsPrefab`
checks the config, that every kind has a picture in `Art/UI/Cursors` imported as a readable Cursor texture without
mipmaps and a hotspot inside it, and that the Systems prefab's `CursorService` uses that config.

| Problem | Check |
|---|---|
| Always the system arrow | Editor: CursorConfig → Use In Editor; the Systems prefab has `CursorService` with its Config (run the tool); a warning "no CursorConfig" in the Console |
| The cursor points a little off (clicks land beside the tip) | the kind's Hotspot in `CursorConfig` |
| A blurred or fringed cursor | the picture's import: run the tool (Cursor, point filter, no mipmaps, uncompressed) |
| No hand over an item | the item's `CanvasGroup` must block raycasts while it can be picked up; something above it in the canvas catching the pointer |
| No green arrow over a town spot | the spot's tap areas (run *Fit spot tap areas*, 10.14); `TownInstaller` gets the service from `Services` |
| The cursor stays a hand after the item is gone | a destroyed item counts as none (`Alive`); if it stays, check for a script error in the Console |

**Verification.** ✅ 2 Dec 2026 in Play (English, 16:9; mouse input queued through the Input System and the service's
choice read back from code): the main menu (Hover over Play, Default over empty space, Press while held, Default after
release), the walkable town (Hover over a pile on and off screen, Default on the paving behind it, Hover over Back) and
Level 1 (Grab over an item, Drag on the press and while dragging, Grab after release); no console errors. ✅ Saved
assets read back. 398/398 Edit Mode tests. ⚠️ Not seen: the cursors themselves on screen (the system cursor is not in
screenshots: their size, crispness and a high-DPI screen), a rescuable item's Hover, the Windows build, Android
unchanged.

### 10.19 Play, Journey and Challenge (D93, 10 Dec 2026, Iteration 77)

**What it is.** Item 3 of the plan agreed on 9 Dec 2026 (the developer: "Challenge card need to be removed after
clicking "Play" button. It would go straight to town, where challenge mode is accessible."). The mode card is gone.
Play goes straight to the walkable town (10.14), or, the very first time, the tutorial's sky island (D86). Play shows
only the play triangle; its name is in a hover label. Once Level 3 is finished, two half tiles stand in Play's place:
**Kembara / Journey** (green, the triangle) does what Play does; **Cabaran / Challenge** (kraft, the trophy) loads
Challenge, whose Menu button comes back to the main menu. The developer chose the half tiles, the colours ("Journey
green, Challenge kraft") and the icons on 10 Dec. Not a game mechanic, so no tutorial lesson.

**The rule.** `TownRules.JourneyAndChallengeOnMenu(lastLevelNumber, finished)` is true once the last Journey level (3)
is finished (it has a personal best). It gives the same answer as `TownRules.ForChallenge(…).Unlocked`, the rule that
opens the town's Recycling Corner, so the menu and the town never disagree. Until then Challenge can't be played
anywhere (the old card offered it from the start).

**How it runs.**
1. `MainMenuInstaller.Start` gets `IPersonalBestStore` from `Services` and passes the level number of its **Last
   Journey Level** slot (`Level_3`) to `MainMenuController`.
2. The controller calls `ShowModes()` at once: `view.ShowModes(rule)` shows Play, or hides it and shows the two tiles.
3. The main menu is a panel of the menu scene (10.12): it is switched off while another screen shows, and back on when
   the player returns. `MainMenuView.OnEnable` raises `Shown`, and the controller runs `ShowModes()` again, so a Level
   3 finished during this visit, or Reset progress in Settings, shows at once.
4. Play or Kembara → `StartJourney()`: the tutorial if it has not been seen (the sky island behind a fade; the practice
   room if there is no island), else `screens.Show(MenuScreen.Town)` (the camera flies to the town), else (the
   dioramas off) Level 1.
5. Cabaran → `route.Clear()` and `scenes.Load("Challenge")`. Challenge's Menu then goes to the main menu because the
   route is empty (from the town's corner the route says "back to the town").

**C# note: an event raised from `OnEnable`.** A view doesn't know when its controller wants to refresh, but it does
know when its GameObject is switched on: Unity calls `OnEnable` every time. Raising a plain C# event there
(`Shown?.Invoke()`) lets the controller react without the view calling the controller, so the view stays passive. The
`?.` skips the call while nobody has subscribed: the first `OnEnable` runs when the scene loads, before the installer's
`Start` builds the controller, which is why the controller also calls `ShowModes()` in its constructor.

**In the Editor.** Everything is saved in MainMenu (editor-first). Select
`MenuScreens/Screen_MainMenu/MainMenuCanvas/MenuButtons/JourneyButton` or `ChallengeButton` and tick it on to see or
edit it in the Scene view; untick it before saving (the controller shows them at run time). To rebuild: open MainMenu,
Recreo → Tools → UI kit → **Main menu: Play, Journey and Challenge (MainMenu, open scene)**, then save the scene. It is
safe to run again: it re-applies the sizes, pictures and labels, and skips the mode card once it is gone.

| What | Where to change it |
|---|---|
| Which level unlocks the tiles | `MainMenuInstaller` → Last Journey Level |
| Tile size and gap, icon and label sizes | `MenuPlayTool`'s values (then run it again), or by hand in the Scene view |
| Colours | `CardboardKitTool`'s roles (Journey Primary = green, Challenge Neutral = kraft) |
| Words | the string tables: `menu.journey`, `menu.challenge`, `menu.play` (Play's hover label) |

| Problem | Check |
|---|---|
| The tiles never show after Level 3 | the installer's Last Journey Level (`Level_3`; a warning in the Console when empty); the view's Journey Button and Challenge Button; Level 3 really finished on this device |
| The tiles show on a new device | the Last Journey Level slot points at Level 1 or 2 |
| Play still opens a card | an old copy of the scene: run the tool and save |
| Challenge's Menu goes to the town | the route was not cleared (`OnChallengeClicked` clears it) |
| Play's name never shows | `PlayButton` → `HoverFeedback` → Tooltip is its `Tooltip` |

**How to test.** `TownTests.MainMenuShowsJourneyAndChallengeOnceTheRecyclingCornerOpens` and
`ContentTests.MainMenu_PlayGoesToTheTown_WithJourneyAndChallengeTiles_AndNoModeCard` (section 15). By hand: take a
PlayerPrefs backup; on a fresh save Play stands alone and opens the sky island; finish Levels 1–3 and come back: the
tiles; Cabaran → Challenge → Menu → the main menu with the tiles; Reset progress → the one Play. Restore the backup.

**Verification.** ✅ 10 Dec 2026 in Play (Claude, English, 1920 × 1080): one icon-only Play without bests
(`Screenshot/D93_MainMenu_PlayIcon_Play.png`); the tiles switched on from code, both labels 30 pt
(`D93_MainMenu_JourneyChallenge_Play.png`); Settings and back brought Play back; Play opened the town; no console
errors. 422/422 Edit Mode tests. The look accepted by the developer ("Looks good"). ⚠️ Not seen: the first Play
opening the sky island, the Challenge tile's round trip, the hover label, the tiles after a real Level 3 finish, Malay,
a phone.

**Files.** `Scripts/Features/MainMenu/MainMenuView.cs`, `MainMenuController.cs`, `MainMenuInstaller.cs`,
`Scripts/Features/Town/Model/TownRules.cs`, `Editor/MenuPlayTool.cs`; changed so they no longer need the mode card:
`Editor/CreditsTool.cs`, `TownTool.cs`, `CardboardKitTool.cs` (the tiles' colours); `Scenes/MainMenu.unity`; both
string tables (`menu.chooseMode`, `menu.journeyDesc`, `menu.challengeDesc` removed).

### 10.20 The hover labels in Patrick Hand (D107, 12 Dec 2026, Iteration 79)

**Purpose.** The developer found the "RECYCLING GUIDE" hover card's text too big, "almost touching the UI border", and
asked for a pencil-like font, smaller, and no hover label on Play.

**What it is.** Every `Tooltip` under the main menu's buttons (Credits, Recycling Guide, Achievements, Leaderboard,
Settings, Quit; shown by `HoverFeedback`, §10.3) uses **Patrick Hand** (Patrick Wagesreiter, SIL OFL 1.1,
`Assets/ThirdParty/PatrickHand/`; TMP asset `Art/Fonts/PatrickHand SDF.asset`) at a fixed 24 pt, in normal case,
centred, on one line. Each kraft card has a `HorizontalLayoutGroup` (padding 26 left and right, control child size)
and a `ContentSizeFitter` (horizontal: Preferred Size), so it is as wide as its word plus the padding (§2 *Layout
components*). The cards keep their pivot on the right edge, so they hang left from the button's right edge and the
Settings card stays on screen. `PlayButton` has no `Tooltip` any more. Since D97 (13 Dec) How to Play is the "?" alone
and has a seventh hover label, copied from Settings' (§10.22).

**Built by** Recreo → Tools → UI kit → Main menu: hover labels (MainMenu, open scene) (`Editor/MenuTooltipTool.cs`):
it makes the font asset (`UiKitTool.MakeFont`, the kit's characters), calls `MenuPlayTool.RemoveTooltip`, then sets
each label and card. `CardboardKitTool` skips labels whose parent is `Tooltip` when it turns button labels into
capitals, so running it again keeps them in normal case. Save the scene afterwards. The font is credited in the credits (`credits.fonts.body`, written by `CreditsTool`, §10.15).

| Symptom | Check |
|---|---|
| A label in capitals again | `CardboardKitTool` from before 12 Dec, or the label's Font Style → UpperCase: run the hover labels tool |
| A card too wide or too narrow | the card's `ContentSizeFitter` (Horizontal Preferred) and `HorizontalLayoutGroup` (Control Child Size → Width) |
| Squares instead of letters | the Patrick Hand asset lacks a character: run the tool again (it adds the kit's characters) |

**How to test.** `ContentTests.MenuHoverLabels_AreInPatrickHand_AndPlayHasNoTooltip` (the font files, the asset, six
`Tooltip`s in MainMenu, all in Patrick Hand). By hand: hover each icon in both languages.

**Verification.** ✅ 12 Dec 2026 in Play (Claude, English): the Recycling Guide's card fitted to its word
(`Screenshot/D95_MenuHoverLabel_PatrickHand_Play.png`); the look accepted ("Looks good"). ⚠️ Not seen: Malay, the
Quit card, a phone.

### 10.21 Body text in Patrick Hand (D96, 13 Dec 2026, Iteration 80)

**Purpose.** Item 6 of the 9 Dec plan. The developer asked for Patrick Hand everywhere, not only in the hover labels
("replaced the AI looking front with Patrick Hand, not just in credit menu"), and counts a plain neutral body font as
one of the AI tells (`NextUpdate.md` Start here → The look check). Archivo ExtraBold stays on the button labels ("Don't
change the box font") and Saira Stencil One on the titles. **Changed by D97 (13 Dec):** the button labels are
Permanent Marker as written since the icon buttons' look check (§10.22).

**What changed.**
- **Every text that was in Archivo Medium or Archivo Bold is Patrick Hand** (Patrick Wagesreiter, SIL OFL 1.1; the
  asset `Art/Fonts/PatrickHand SDF.asset`, made for D107): 121 texts (101 Medium, 20 Bold) and the nickname field's
  own font, in 13 prefabs (the Results card, the skill check, the nickname panel, the leaderboard and achievement rows,
  the bins, the guide cards, `Systems` and others) and 4 scenes (MainMenu, Gameplay, Challenge, HowToPlay). Two button
  labels were in those weights and changed too (the practice room door's sign "Ke Bandar", the town card's enter
  button).
- **15 % bigger, with tighter lines.** Patrick Hand reads smaller than Archivo (its small letters are 11 % shorter and
  its letters 25 % narrower) and its lines are taller (1.35 against 1.09 times the font size). So each text's size,
  and its auto-size range, is ×1.15 rounded to half a point (`UiKitTool.BodySize`), and its Line Spacing is 30 lower
  (`UiKitTool.BodyLineSpacing`), so paragraphs keep about the same height (§2 *Line height and Line Spacing*).
- **Bold is drawn.** A text that was in Archivo Bold has the Bold style; TMP draws Patrick Hand's letters thicker (§2
  *Drawn bold*). Patrick Hand has **no fallback font** (§2 *A font's fallback list*).
- **The credits' seven headings (six until D129 added Animation) are Permanent Marker** (the logo's font, D83), at their size.
- **The mistake row has a colon**: `results.mistakeRow` is "{0}: {1}" ("Botol kaca: Kaca"), because Patrick Hand has
  no "→" (the developer's choice over borrowing the arrow from Archivo).
- **Numbers that change on screen have even-width digits**: the HUD's clock and score (`HudView.ShowTime`,
  `ShowScore`) and the Results' total and its count-up (`ResultsView`) go through `EvenDigits` (§2 *Even-width digits*).
- **Three places got a little room** after the look check, because the bigger text is taller: the setting's name
  under the Level chip in the Gameplay HUD ("University campus" reached 22 px under the chip; moved to y −168), the
  Achievements screen's two lines under the title (`CountLabel` to y −164; `RankLabel` to y −199 at 30 pt, its
  Archivo size, as it touched the first row), and the Leaderboard's subtitle (y −164).

**How it is built.** Recreo → Tools → UI kit → **Body text in Patrick Hand (D96)** (`Editor/BodyFontTool.cs`). It
refuses while a scene has unsaved changes. Then:
1. `SetUpFont`: makes or loads the Patrick Hand asset, clears its fallback list (and its lookup table), and adds the
   kit's characters (`UiKitTool.Characters`) to its atlas.
2. Writes `results.mistakeRow` in both string tables.
3. Opens every prefab under `Assets/_Project` (`PrefabUtility.LoadPrefabContents`, then `SaveAsPrefabAsset`), then every
   scene in `Assets/_Project/Scenes`, and changes each text in Archivo Medium or Bold (font, material, size, auto-size
   range, Line Spacing, Bold; a credits heading to Permanent Marker; " → " in a saved sample text to ": "), and an
   input field's own font. A text inside a prefab instance is skipped: its prefab is changed itself (no scene overrides
   the font of one), so nothing is scaled twice. A text already in Patrick Hand is never touched, so running it again
   changes nothing.
4. `ApplyNudges`: the three layout fixes above, from the `Nudges` table (scene, parent, object, y, size); idempotent.
5. Reopens the scene that was open and logs every change as "[Patrick Hand] …".

The other builders follow the new fonts, so running them again keeps D96: `GuideScreenTool` (the Recycling Guide's
cards and pop-up: names drawn bold), `CreditsTool` (headings Permanent Marker, body Patrick Hand, the intro and the
thanks drawn bold), `TownTool` (the town card's text), `TownChipTool` (Challenge's best score), `ContaminationTool` (the
sample row with a colon), `CardboardKitTool` (a hover label stays in Patrick Hand and in normal case; *Add HUD chips*
sizes each chip from an even-digit sample such as "Score: 8888"). `UiKitTool.BodyFont` and `BodyBoldFont` both point at
Patrick Hand; the Archivo paths are `ArchivoMediumFont` and `ArchivoBoldFont`.

**Scripts.**
| Script | Layer | Role |
|---|---|---|
| `EvenDigits` (Common) ➕ | static helper (runtime) | `Open` / `Close` (`<mspace=0.5em>`), `InFormat(format)` wraps `{0}`, `InText(text)` wraps each run of digits |
| `HudView` ✏️ | View | `ShowScore` wraps the format; `ShowTime` keeps the plain text in `shownTime` (to see whether the second changed, for the red pulse) and shows it with even digits |
| `ResultsView` ✏️ | View | the total's format and its count-up through `EvenDigits.InFormat`; a total shown at once through `InText` |
| `BodyFontTool` ➕ | Editor tool | the swap above |

**Limits and failure cases.**
- A nickname letter outside the Latin alphabet (Chinese, Tamil) shows as a square, as it did with Archivo: neither font
  has those letters, and a fallback font was removed because it broke bold text.
- Patrick Hand at small sizes (under about 20 pt) is thin; drawn bold helps but is not a real bold face.
- A one-line label in a tight box can spill a few pixels above and below; three were moved, others are harmless.
- The skill check's hint and Challenge's "Kombo!" are wider than their boxes, as they were in Archivo (centred, so they
  spill evenly).

| Symptom | Check |
|---|---|
| Bold text in a sans font (Archivo-like) | Patrick Hand has a fallback again: the font asset → Fallback Font Assets must be empty; run the tool (it clears it and its lookup table) |
| Squares instead of letters | a character missing from the atlas: run the tool (it adds the kit's characters); a non-Latin nickname letter has no fix (above) |
| A clock or score that shifts sideways | the label's Rich Text off, or a format set without `EvenDigits` |
| "<mspace=0.5em>" shown as text | Rich Text off on that label |
| A text back in Archivo after running an old tool | run *Body text in Patrick Hand (D96)* again; `ContentTests.BodyText_IsPatrickHand` names the file |

**How to test.** `ContentTests.BodyText_IsPatrickHand`: no scene or prefab refers to Archivo Medium or Bold (as a text's
or an input field's font), Patrick Hand has no fallback, MainMenu has the credits headings (seven since D129) and Permanent Marker,
neither language's mistake row has "→", and `EvenDigits` wraps digits as expected. By hand: read every screen in both
languages (Settings → Language), look at the HUD's clock as it counts down, finish a level with mistakes and read the
Results' rows.

**Verification.** ✅ 13 Dec 2026 in Play (Claude): the credits (English: Permanent Marker headings, the intro drawn
bold in Patrick Hand), Level 1's HUD (Score, the clock, Level 1, "University campus" clear of the chip), the
Achievements (Malay and English, before and after the layout fix), the Leaderboard and Settings (Malay), and a locked
Recycling Guide card (English); the developer accepted the look ("Looks good"). Edit Mode tests 431/431. ⚠️ Not seen in
Play: the Results with mistakes (only the prefab's sample row, "Tin sardin: Plastik & Logam"), How to Play, the
nickname panel, the town card, the practice room's door sign, the skill check's hint, the feedback pop-ups,
Challenge's HUD, a phone.

### 10.22 Icon buttons and the hand-drawn icon set (D97, 13 Dec 2026, Iteration 81)

**Purpose.** Item 7 of the 9 Dec plan: an icon beside one short word, and shorter buttons, so a button is recognised
at a glance; the kit's icons redrawn by hand. The developer: "I don't like sharp vector icon, it should look
friendly", "don't make it look too AI-ish". After the first look check: "can we replace it with a hand-drawn font?" and,
about the town chips' ink pill, "remove the black ui, it doesn't look nice".

**What the player sees.**
- **The pause card:** Resume (play triangle), Restart (circular arrow, "Ulang / Restart"), Settings (gear), End (door,
  "Tamat / End"), all 340 wide; its settings card's Back (arrow), 300 wide.
- **The Results row:** Menu (three lines), Retry (circular arrow, "Ulang / Retry") and Next, 270 wide each. Next shows
  "Lanjut / Next" with an arrow, "Selesai / Finish" with a tick after Level 3, "Bandar / Town" with a house when the
  level was opened from the town, and in Challenge "Lagi / Again" with the circular arrow.
- **Settings:** Reset progress and Clear leaderboard as "Kemajuan / Progress" and "Skor / Scores", each with the bin,
  370 wide; the language buttons keep their words (both at 42, inside the dashed cut line).
- **How to Play:** Tutorial (triangle, "Tutorial"), 300 wide. **The main menu:** How to Play is the "?" alone, its name
  in a hover label (Windows; on a phone the label never shows). Play keeps its triangle and no label (D107).
- Every button word is in **Permanent Marker** as written, in a light tint of its button's colour (§10.11). Not
  changed: the Yes / Cancel buttons of the confirmation cards, the boxes, the stencil title plates.
- **The town chips:** stars and Challenge's trophy in dark gold straight on the paper, no ink pill (§10.14).

**How it is built** (Edit Mode; each tool reports what it changed and can run again).
1. `ArtSource/UI/cut_icon_sheet.ps1` (PowerShell, run by hand) cuts `ArtSource/UI/Icon_Sheet_NanoBanana.jpg` (the
   developer's Nano Banana 3 sheet, 20 drawings) into 128 × 128 transparent PNGs, `Art/UI/Px_Icon<Name>.png`.
2. Recreo → Tools → UI kit → **Apply the cardboard look** (`CardboardKitTool`): the word and icon tints, the marker font
   (texts in Archivo ExtraBold become Permanent Marker ×1.15, without capitals). **Run it first:** it saves `UI_Button`,
   which re-places the icons of step 3 (see the limit below).
3. Recreo → Tools → UI kit → **Icon buttons (D97)** (`IconButtonTool`): for each group (`Pause`, `PauseBack`,
   `Results`, `Settings`, `HowTo`) it gives each button an `Icon` image and a `HorizontalLayoutGroup` (icon, spacing,
   word, centred, Reverse Arrangement on), writes the short words in both string tables (`Words`, Malay drafts),
   measures the widest word of the group in both languages (and the words the code sets, `runtimeKeys`) and sets one
   width for all, within `maxWidth`. It fills `ResultsView`'s icon slots, fits the language words (`LanguageWords`)
   and turns the main menu's How to Play into the "?" with a hover label (`MenuTooltipTool` restyles it).
4. Recreo → Tools → Town → **Build spot name chips** (`TownChipTool`): the chips without the pill.

**Scripts.**
| Script | Layer | Role |
|---|---|---|
| `ResultsView` ✏️ | View | `ResultsNextIcon` (Next, Finish, Town, Again); shows `ResultsDisplay.NextIcon` on `nextButtonIcon` from the sprites `nextIcon`, `finishIcon`, `townIcon`, `againIcon` |
| `LevelFlowController` ✏️ | Controller | sets `NextIcon` to Town (opened from the town), Finish (Level 3) or Next |
| `ChallengeController` ✏️ | Controller | sets `NextIcon = Again` |
| `SettingsView` ✏️ | View | the language buttons' word colours (#C4CBB0 on the chosen green one, #433B2D on kraft) |
| `TownSpotChipView` ✏️ | View | `starEarned` #B07414, `starEmpty` ink at 30 % |
| `IconButtonTool` ➕ | Editor tool | step 3 above |
| `CardboardKitTool`, `UiKitTool`, `TownChipTool`, `GuideScreenTool`, `SkyIslandTool`, `TownTool`, `MenuPlayTool`, `TutorialTool` ✏️ | Editor tools | the tints, the marker font, the chips; the other builders use `UiKitTool.ButtonFont`, so running them again keeps D97 |

**Inspector references.** `ResultsPanel` (`UI_ResultsPanel` prefab) → `ResultsView`: Next Button Icon = `Card/Buttons/
NextButton/Icon`; Next / Finish / Town / Again Icon = `Px_IconNext`, `Px_IconCheck`, `Px_IconHouse`, `Px_IconRestart`.
Each icon button: `Icon` (an `Image`, the last child) and `Label` under a `HorizontalLayoutGroup` with Reverse
Arrangement on; the button's `LayoutElement`/size set by the tool.

**Limits and failure cases.**
- **An icon added inside a `UI_Button` copy moves after the word whenever `UI_Button` is saved again** (§2 *Objects
  added to a prefab copy*; defect 67). The tool keeps the icon last and relies on Reverse Arrangement; if that box is
  unticked by hand, the icons go to the right.
- The short words are Malay drafts for the developer to review. A longer word in a new translation makes the whole
  group wider, up to `maxWidth`, then the word shrinks (auto-size down to the group's minimum).
- The Journey and Challenge tiles keep their words at 30 (a 44-high word box).
- The hover label of How to Play shows only with a mouse.

| Symptom | Check |
|---|---|
| Icons on the right of their words | the row's Reverse Arrangement is off, or the icon is not the last child: run *Icon buttons (D97)* again |
| A word in capitals or in Archivo | run *Apply the cardboard look* (it turns Archivo ExtraBold into the marker), then *Icon buttons* |
| Buttons of one card with different widths | a button renamed or moved out of its group's parent: the tool's log names what it could not find |
| Next shows the wrong icon | `ResultsView`'s four icon slots empty: run the tool; or the controller did not set `NextIcon` |
| A black pill behind the town chips' stars | run *Build spot name chips* again |

**How to test.** `ContentTests.IconButtons_ShowAHandDrawnIconBesideOneShortWord` (every group: icon and word, one
width, the agreed words, the icon on the left with Reverse Arrangement, the pause words in Permanent Marker without
capitals or bold, no Archivo ExtraBold in any scene or prefab, the town chips' Stars and Best rows without an Image) and
`MenuHoverLabels_AreInPatrickHand_AndPlayHasNoTooltip` (seven labels). By hand: pause a level and open its settings,
finish a level from the town and from the main menu (Next's icon), open Settings in both languages, hover the main
menu's "?".

**Verification.** ✅ 13 Dec 2026 in Play (Claude, English): the main menu's "?", Settings (Progress, Scores, the
language words inside the cut line), the pause card with the marker words, the town chips without the pill (states set
in memory); the developer accepted the look ("Looks good"). Edit Mode tests 432/432. ⚠️ Not seen in Play: Malay on these
buttons, the Results card, How to Play's Tutorial button, the nickname panel, the Journey and Challenge tiles in the
marker font, a phone.

### 10.23 The crumpled cardboard buttons (D108, part 1, 16 Dec 2026, Iteration 82)

**Purpose.** The developer's call on 13 Dec, outside the 9 Dec plan: the drawn cardboard UI replaced with **crumpled
cardboard, "not too realistic"**, made with Nano Banana 3, with **one picture per size, not one picture stretched**.
Part of the 9 Dec goal: "polish and make the game doesnt look like it was AI-made". Part 1 (this section) is the
buttons; the cards, chips, title plates and paper follow when the developer has made their pictures (the plan and the
prompts: `ArtSource/UI/D108_Cardboard_Prompts.md`).

**What the player sees.** Every button and the two tick boxes in Settings are crumpled cardboard instead of the drawn
box with its dashed cut line: green (Play, Resume, Save, Next, Journey, the chosen language), blue (How to Play,
Restart, Retry, the guide's open tab in its bin's colour), red (End, Scores, Yes) and kraft (Settings, Back, Skip,
Menu, Progress, Cancel, Challenge, Enter, every square icon button, the tick boxes, the closed guide tabs). The words
and icons are as before (D97). The cards, chips, title plates, sliders and paper still look as in §10.11.

**Where the pictures come from.**
1. The developer made sheet A in Google Flow with Nano Banana 3 from the prompt in the prompts file: picture 1 the
   layout guide `ArtSource/UI/D108/Layout_A_Buttons.png` (made by `ArtSource/UI/make_d108_layouts.ps1`: light-grey
   shapes of the 13 button sizes on magenta, a little smaller than wanted, because the model draws the edges about
   3 px outside the guide), picture 2 take 1 (`D108_A_Buttons_take1.jpg`) for the look. The result is
   `ArtSource/UI/D108/D108_A_Buttons_take2.jpg` (2720 × 1530, 13 grey pieces on #FF00FF).
2. `ArtSource/UI/cut_d108_sheet.ps1` (Windows PowerShell 5.1 with System.Drawing, nothing to install) cuts it:
   ```
   powershell -ExecutionPolicy Bypass -File ArtSource/UI/cut_d108_sheet.ps1 -Sheet ArtSource/UI/D108/D108_A_Buttons_take2.jpg -Kind Button -Sizes 560x150,520x130,440x110,400x110,370x110,340x120,320x110,300x110,300x100,270x150,270x110,240x74,112x112
   ```
   It keys the magenta off (a pixel's magenta amount min(R, B) − G gives its coverage, and its grey is G divided by
   the coverage), finds the pieces, reads them in rows top to bottom and left to right to match `-Sizes`, and writes
   each at `-Scale` (1.5) times its size in the game to `Assets/_Project/Art/UI/Cardboard/Cb_<Kind>_<W>x<H>.png` (a
   square one: `Cb_<Kind>_Square.png`), with the three-part stretch of §2 (`-Cap` 0.28). A piece more than `-MaxOff`
   (8) percent off is skipped and reported: ask the developer for a retake. It prints each piece's size and error.
3. Unity imports the PNGs with the kit's rule (`UiKitTool.PixelUiImport`, which since D108 also covers
   `Art/UI/Cardboard/Cb_*`): Sprite, Single, uncompressed, bilinear, clamp, no borders, full-rect mesh.

**The tool: `Editor/CrumpledCardboardTool.cs`.** Recreo → Tools → UI kit → **Crumpled cardboard buttons (D108)**, and
**Report what the crumpled cardboard buttons would change** (a dry run that lists every button by picture).
- `ApplyAll(dryRun)` opens every prefab under `Assets/_Project` (`PrefabUtility.LoadPrefabContents`) and every scene
  in `Assets/_Project/Scenes`, applies `ApplyTo` and saves what changed, then reopens the scene that was open. It
  refuses to start while the open scene has unsaved changes. After each scene opens it loads the sprites again
  (opening a scene unloads assets the closed one used) and carries the report on.
- `Load` reads the pictures from `Folder` (`Art/UI/Cardboard/`): the size comes from the file name
  (`Cb_Button_340x120` → 340 × 120), `Cb_Button_Square` is the square. It also loads `Px_Box` and `Px_Card`.
- `ApplyTo` takes the face (`targetGraphic`) of every `Button` and `Toggle`. Only a face whose sprite is `Px_Box`,
  `Px_Card` or already a crumpled picture is touched. `PictureFor(size)` picks the picture whose size is within
  `SizeSlack` (3 units) of the face's rectangle, or the square for a square face from `SquareMin` 60 to `SquareMax`
  116. The face gets the picture, **Image Type Simple**, Preserve Aspect off, Pixels Per Unit Multiplier 1, and its
  colour: a box keeps its tint; a card (white until now) gets `CardboardKitTool.KraftTint` (#DFC497 ÷ 0.92 = #F2D5A4).
  A face of a size with no picture is left alone and listed ("no picture for 230x272 (Px_Card) ×1").
- `RecyclingGuideView`'s `openTabSprite` and `closedTabSprite` become the square and `closedTabColor` the kraft tint:
  `ShowTab` swaps the tabs' sprites and colours at run time (open: its bin's colour ÷ 0.92; closed: `closedTabColor`).
- Every value is set only where it differs (`UiKitTool.Mark` records prefab-instance changes), so running it again
  changes nothing and copies of a prefab keep inheriting from it.

**How it fits with the kit (`CardboardKitTool`, §10.11).** `IsCrumpled(sprite)` (a name starting `Cb_`) and
`IsBoard(sprite)` let the kit treat the pictures as button faces: `LabelColour` gives a crumpled face the D97 word
colour from its tint (green → #C4CBB0, blue → #C4C8C3, red → #E5BFAB, the language track and the kraft tint → dark
kraft #433B2D), so Apply the cardboard look still finds nothing to change after D108, and `IconButtonTool`
(`LabelColourFor`) colours new icons right. **Order matters:** Apply the cardboard look (D72) and Cardboard Freeze
buttons set `Px_Box` / `Px_Card` again on the faces they handle, so run the D108 tool after them.

**What it changed (16 Dec 2026).** 76 buttons and 2 tick boxes in `UI_PausePanel` (5), `UI_ResultsPanel` (3),
`UI_NicknamePanel` (2), MainMenu (37), Gameplay (3), Challenge (2) and HowToPlay (2) (the Gameplay and Challenge
copies of the panels inherit the rest). The sizes: 560 × 150 (Play, How to Play), 520 × 130 (the town's and island's
Enter), 440 × 110 (the language pair), 400 × 110 (Confirm, Cancel), 370 × 110 (Progress, Scores), 340 × 120 (the
pause card), 320 × 110 (Save, Skip), 300 × 110 (the pause settings' Back), 300 × 100 (How to Play's Tutorial),
270 × 150 (Journey, Challenge), 270 × 110 (the Results row), 240 × 74 (the tutorial's Next), and the square (the
HUD's Pause and Freeze 110, the Back buttons 112, the guide's tabs 100, Quit and Close 90 and 88, the main menu's icon
buttons, the tick boxes 64). Left as they were: a 230 × 272 card-button (its picture comes with sheet E) and the base
`UI_Button` prefab's 480 × 120 default, which no copy keeps.

**Inspector references.** None new on the buttons (only their `Image` values change). `RecyclingGuideView`:
`openTabSprite`, `closedTabSprite` (both `Cb_Button_Square`), `closedTabColor` (#F2D5A4).

**Design decisions.** Grey pictures tinted in Unity (one picture for every colour; the developer's choice of 16 Dec).
The dashed cut line dropped. Pictures at 1.5 × the game size, so they stay sharp on a 1920 × 1080 screen and above.
Simple, not Sliced or Tiled (the creases must not be cut). The two ends kept as drawn when cutting (the creases near
the corners are what reads as crumpled).

**Limitations and failure cases.**
- Buttons of one size share one picture, so side by side they show the same creases (the main menu's five icon
  squares). The developer did not take up mirroring every other copy.
- A button resized by hand, or a new button size, keeps its box (or keeps a picture of the wrong size if it was
  already crumpled and then resized past the slack): it needs its own picture from the developer, then a run of the
  tool. The dry run lists faces without a picture.
- Running Apply the cardboard look (D72) or Cardboard Freeze buttons afterwards puts the drawn boxes back on the faces
  they handle: run the D108 tool again.
- Until the other pictures arrive, crumpled buttons sit on drawn cards with dashed cut lines.
- A picture is cut for one size: making a button bigger by scaling its object (not its rectangle) would stretch it.

**Debugging.**
1. A button still shows the dashed box: run the dry run and look for its size under "no picture for"; check its
   rectangle (a layout group may size it) and that the face is the button's `targetGraphic`.
2. A kraft button looks grey: its colour is white; run the tool (it gives cards the kraft tint), or set the colour to
   #F2D5A4.
3. A word or icon in the wrong colour after running the kit: check `CardboardKitTool.LabelColour` sees the face as
   crumpled (the sprite's name must start with `Cb_`).
4. A closed guide tab looks grey: `RecyclingGuideView.closedTabColor` is white; run the tool.
5. The picture looks soft or blocky: check its import (Sprite, uncompressed, bilinear, no mipmaps) and that the PNG is
   1.5 × the button size.
6. Re-cutting a sheet: the cutter's report must show the same number of pieces as sizes, in the same row order.

**How to test.** Run the dry run (it should say "nothing to change" after the tool has run, apart from the faces
without a picture). In Play: the main menu, Settings (switch the language: the green and kraft faces swap), the
Recycling Guide (switch tabs), a level's HUD and pause card, the Results, the nickname card in Challenge, the town's
spot card and the tutorial's Next. Edit Mode tests: 432 (no new test).

**Verification.** ✅ 16 Dec 2026 in Play (Claude, English, 1920 × 1080): the main menu and Settings
(`Screenshot/D108_Buttons_MainMenu_After.png`, `D108_Buttons_Settings_After.png`); read back after saving (the pause
card's faces, sprites and colours); the developer accepted the look ("Looks good"). Edit Mode tests 432/432.

**Part 2 — Cards, chips, badges, rows, title plates, hover tooltips, hint bar and paper (18 Dec 2026, Iteration 83 — Antigravity).**
- **12 remaining Nano Banana images** generated over the layout guides (`ArtSource/UI/D108/D108_B_ChipsBadges.jpg`, `D108_C_TitlePlates.jpg`, `D108_D_Paper.jpg`, `D108_E_SmallCards.jpg`, and `D108_Card_Results/Report/Nickname/Wide/Confirm/Spot/Pause/Feedback.jpg`, using `D108_A_Buttons_take1.jpg` as look reference except paper sheet D) and cut by `ArtSource/UI/cut_d108_sheet.ps1` into **32 grey PNGs** (`0.0–4.0 %` off, 0 skipped): 10 `Cb_Chip_*`, 5 `Cb_Plate_*`, 5 `Cb_Paper_*`, and 12 `Cb_Card_*` (45 `Cb_*` sprites in total with sheet A).
- **Dynamic-width picker (`Scripts/Features/Common/CrumpledWidthPicker.cs`).** Holds a serialized ascending list of `Option { width, height, sprite }` and a `TMP_Text` label. On `OnEnable`, on `ILocalizationService.LanguageChanged`, and whenever `label.text` changes in `LateUpdate`, it measures the label's preferred width at target font size plus layout padding and non-label siblings, picks the smallest fitting option (`PickIndex`), swaps the `Image` sprite (`Simple`), locks `RectTransform` width and height (and `LayoutElement` if inside a parent layout group), so nothing stretches when switching between Malay and English. Used by all non-logo `TitlePlate`s and `StarPlate` (4 widths: 462 / 660 / 924 / 1254 × 132, capped to parent card width when inside a card), the 7 main menu hover `Tooltip`s (3 widths: 150 / 250 / 350 × 50), and the town's `HintChip` (2 widths: 1200 / 1400 × 70).
- **Extended `Editor/CrumpledCardboardTool.cs`** (menu renamed to **Recreo → Tools → UI kit → Crumpled cardboard UI (D108)** and dry-run report beside it; `CardboardKitTool` adds `TrackTint` and `PaperTint`): wires buttons/toggles (including `UI_GuideCard/Background` 230×272), the main menu logo plate (`Cb_Plate_863x253`, locking `sizeDelta` to `863 × 253` and setting `ContentSizeFitter` to `Unconstrained` so the 1.5× sprite's `preferredSize` does not enlarge the logo — defect 68), all pickers, all 5 crumpled paper panels (`PaperTint`), all fixed-size cards/chips/badges/rows (matching `SettingsCard` 1000×600 → `Cb_Card_1240x740` and `DetailPopup/Card` 1240×680 → `Cb_Card_1000x540` by aspect ratio within 2.5 %), and runtime colours on `GuideCardView` (`unlockedBackground` = kraft, `lockedBackground` = `TrackTint`) and `LeaderboardRowView` (`normalColor` = kraft, `highlightColor` = warm gold kraft). Out of scope and untouched: chalkboard skill check, sliders, dark tooltips (`SkipHold`, item `Bubble`, `AchievementToast/Panel`), bin `Highlight`, guide `SelectedFrame` and `BinPill`, and the unused base `UI_Button` root.
- **What it changed (18 Dec 2026):** 56 changes across 10 prefabs (`UI_AchievementRow`, `UI_CategoryCard`, `UI_FeedbackPopup`, `UI_GuideCard`, `UI_HintBanner`, `UI_ItemCard`, `UI_LeaderboardRow`, `UI_NicknamePanel`, `UI_PausePanel`, `UI_ResultsPanel`) and 4 scenes (`MainMenu`, `Gameplay`, `Challenge`, `HowToPlay`); second dry run reports `nothing to change`.
- **Verification (Part 2):** ✅ 18 Dec 2026 in Play (Antigravity, English, 1920 × 1080, 0 console errors): Main Menu logo (`Screenshot/D108_Part2_MainMenu_Play.png`, after fixing defect 68), Recycling Guide (`D108_Part2_RecyclingGuide_Play.png`), Achievements (`D108_Part2_Achievements_Play.png`), Walkable Town (`D108_Part2_Town_Play.png`), Gameplay HUD (`D108_Part2_Gameplay_HUD_Play.png`), and Results + Collection Report (`D108_Part2_Results_Play.png`); accepted by the developer on 18 Dec. Edit Mode tests **433/433** (+1 in `UiLookTests`: `CrumpledWidthPicker_PicksSmallestFittingOption_AndFallsBackToLargest`). ⚠️ Not seen in Play: Challenge HUD, How to Play, Pause card, Nickname card, Confirm card, SpotCard, Feedback popup, Malay language switch on pickers, phone screen. Known visual note: `D108_Card_Report.jpg` (`Cb_Card_540x940`) keeps a faint inner border line from its first take (image-gen hit 429 quota on retry).

### 10.24 Scrapbook UI polish (D109, Batch 1, 18 Dec 2026, Iteration 84 — Antigravity)

Four targeted polish upgrades layered on top of D108's crumpled cardboard UI without adding new texture files:
- **Un-stretched Recycling Guide category tabs:** `CrumpledCardboardTool` now builds `tabOptions` from half-scale `Cb_Plate_*` sprites (`224×64` from `Cb_Plate_462x132`, `320×64` from `Cb_Plate_660x132`, `448×64` from `Cb_Plate_924x132` — 0% aspect distortion, 3× pixel density) and wires `Tabs/Tab_*` (`Tab_paper`, `Tab_plasticmetal`, `Tab_glass`, `Tab_general`) through `CrumpledWidthPicker` + `LayoutElement`. `RecyclingGuideView.ShowTab()` skips overwriting `image.sprite` when a tab has a `CrumpledWidthPicker`.
- **Dark sepia ink silhouettes on locked Recycling Guide items:** `GuideCardView` and `RecyclingGuideView` carry a serialized `lockedSilhouetteColor` (`(0.23, 0.17, 0.11, 0.82)`). `RecyclingGuideController.Select()` passes `item.Icon` even for locked items (still showing `"?"` as the name and hiding explanation/bin/hint), so both the card grid and Detail Popup display the item's dark ink silhouette instead of a generic `?` circle (falling back to `lockedIcon` only when `sprite == null`).
- **Varied cardboard faces (`Scripts/Features/Common/CardboardFaceVariant.cs`):** A `BaseMeshEffect` on repeated cardboard `Image`s (`UI_GuideCard/Background`, `UI_AchievementRow`, `UI_LeaderboardRow`, and `Tabs/Tab_*`). `ModifyMesh` flips only that `Graphic`'s mesh horizontally (`flipX` — never `flipY`, so the top-lit dark bottom cardboard bevel always stays at the bottom; see defect 69), nudges vertex shade `0.96–1.02`, and optionally tilts grid cards ±0.5° around their mesh centre without flipping or tilting child text or fighting `LayoutGroup`s. `RecyclingGuideView.AddCard`, `AchievementsView.AddRow`, and `LeaderboardView.AddRow` call `ApplyIndex(...)` deterministically per item.
- **Scrapbook masking tape & outlined tilted stars on Results (`Editor/ScrapbookPolishTool.cs`):** Recreo → Tools → UI kit → **Scrapbook UI polish (D109)** (plus a dry-run report) pins `UI_ResultsPanel`'s `FactPanel` (`TapeLeft` −9°, `TapeRight` +8°) and `MistakesPanel` (`TapeTop` −2.5°) with `#F3E3B5` (88% alpha) `LayoutElement.ignoreLayout` cream masking tape matching `MenuLogoTool`, and gives `Card/Stars/Star1..3` dark ink `Outline`s (`#3A2716`, 84% alpha, `3.5 × −3.5`) and playful hand-stuck tilts (`+6°`, `−2°`, `−7°`). Both tools are idempotent (`nothing to change` on dry run).
- **Verification:** ✅ 18 Dec 2026 in Play (Antigravity, English, 1920 × 1080, 0 console errors): Recycling Guide (`Screenshot/D109_Batch1_RecyclingGuide_Play.png`, verified right-side up after defect 69), locked Detail Popup (`D109_Batch1_GuideDetailLocked_Play.png`), Achievements (`D109_Batch1_Achievements_Play.png`), and Results + Collection Report (`D109_Batch1_Results_Play.png`); accepted by the developer ("Yes it look good"). Edit Mode tests **434/434** (+1 in `UiLookTests`: `CardboardFaceVariant_ProducesVariedBoundedPatternsAndHandlesNegativeIndices`). ⚠️ Not seen in Play: populated Leaderboard rows, Malay Recycling Guide tabs, phone screen.

### 10.25 Tactile game feel & Freeze button cardboard integration (D110, Batch 2, 18 Dec 2026, Iteration 85 — Antigravity)

- **Pure motion curves (`Scripts/Features/Gameplay/Model/TactileMotion.cs`):** Stateless helpers (`DragTiltAngle`, `UrgentWiggleAngle`, `UrgentPulseScale`, `SquashScale`, `StampSlam`) tested by `TactileMotionTests` (4 tests) and bypassed whenever `UiTween.Reduced` (*Reduce animations*) is enabled.
- **Drag tilt & last-2-seconds urgent wiggle (`DraggableItemView.cs`, `ItemFieldPresenter.cs`):** Dragging leans `Body` up to `±16°` with smoothed horizontal velocity and springs back upright when held still (sibling `Bubble` stays level). `ItemFieldPresenter.Tick` calls `SetUrgent(warn && !frozen)` during `WarningSeconds` (2 s), making expiring items shiver `±5.5°` at 5.5 Hz with a 3.5% scale pulse until picked up, frozen, or rescued.
- **Grounded bin squash-and-stretch + sparkle burst (`BinView.cs`):** On `Correct`, `Bonus`, and `Golden` sorts, `DropPoint` squashes wide and low with its bottom planted (`(s.y - 1) * height * 0.35`), stretches tall, and settles cleanly to `bodyOrigin` (`1.0×` / `1.25×` strength). `EmitSortBurst` tints `emptiedBurst` (`UIParticle`) to a bright bin tint (or `goldenColor`), sets `10` / `14` / `18` particles, and calls `Stop` + `Play(true)` so `UIParticle` renders them; `PlayEmptied()` restores the cached full-bin burst defaults.
- **Collection Report rubber-stamp slam (`ResultsView.cs`):** When `ShowReport` is true, `Reveal()` holds `reportColumn` hidden (`alpha = 0, scale = 1.24, tilt = −4.5°`) until the stars and badges finish, then slams it onto the desk over `0.24 s` with a quick 6 px sympathetic thud on the main `card` at impact (`k >= 0.65`). Uses `TryGetComponent` + `AddComponent<CanvasGroup>()`. Tap-to-skip and *Reduce animations* snap cleanly to rest.
- **Freeze button cardboard integration (`Art/Shaders/LiquidFill.shader`, `Editor/ScrapbookPolishTool.cs`):** `LiquidFill.shader` now reads `_MainTex.rgb` alongside `_MainTex.a`, normalizing `Cb_Button_Square`'s neutral body (`÷ 0.9216`) so its wavy hand-cut ink border, creases, and shaded bottom lip stay visible through a vertical icy gradient, anti-aliased frosted wave crest, and subtle diagonal ready sheen (off when `_WaveHeight == 0`). `ScrapbookPolishTool` sets `FreezeButton/Liquid` full-bleed onto `Cb_Button_Square` (`0` inset), gives `FreezeButton/Icon` muted dark kraft while charging (`#433B2D`, 59%) and crisp frost-white (`#F0F8FF`) with a deep icy-blue `Outline` (`#1D3E5C`) when ready, sets countdown text to deep icy ink (`#16324A`), and swaps `FreezeGlow` from blurry `Px_FreezeGlow` to a tight `1.13×` `Cb_Button_Square` frost rim across `Gameplay.unity`, `Challenge.unity`, and `PlayFieldConfig.asset`. `CrumpledCardboardTool.IsExcluded` skips `FreezeButton` children and `FreezeGlow` so both tools stay idempotent (`nothing to change`).
- **HUD & HintBanner polish (`Editor/ScrapbookPolishTool.cs`):** `ScoreLabel` and `LevelLabel` are centred inside `ScoreLabelChip` / `LevelLabelChip` with auto-size (`28–48 pt`); `HUD/SettingLabel` is unlinked and deactivated (the loading card already introduces the setting); `UI_HintBanner` enables auto-size (`20–31 pt`), clean inner margins, and a top `TapeTop` masking-tape strip, anchored top-right at `(-456, -286)` clear of `LevelLabelChip` and `FreezeButton` (`Screenshot/D110_HudHintPolish_Play.png`).
- **Verification:** ✅ 18 Dec 2026 in Play (Antigravity, English, 1920 × 1080, 0 console errors): `Screenshot/D110_Batch2_Gameplay_Play.png` (tilted dragged item + squashed bin + colour-matched sparkles), `D110_Batch2_ResultsStamp_Play.png` (Collection Report settled cleanly after slam), `D110_Freeze_Ready_Play.png` (100% icy cardboard + frost-white outlined snowflake + tight rim), `D110_Freeze_Charging_Play.png` (55% smooth wave inside wavy border). Edit Mode tests **438/438** (+4 `TactileMotionTests`). Tactile feel accepted by developer (*"Damn the animation look good"*); ⚠️ Challenge Freeze button, active Freeze countdown text, Reduce animations live, and phone screen not yet seen in Play.

### 10.26 Illustrated Comic Ink 3D environment shader & 3 zero-cost indie tricks (D111, 18 Dec 2026, Iteration 86 — Antigravity)

- **Shader pass (`Art/Shaders/Diorama.shader`, `DioramaConfig.cs` / `.asset`, `DioramaRig.cs`):** Uses SRP-Batcher-safe global uniforms (`_DioWarmSun`, `_DioCoolShadow`, `_DioCloudParams`, `_DioStyleParams`, `_DioComicParams`, `_DioGroundY`) set in `DioramaRig.ApplyStylisedGlobals()` and live-tunable under **Recreo → Configuration → Visual Effects** (`Stylised environment — Illustrated Comic Ink (D111)`). Snaps soft shadow maps into one unified crisp cool-tinted cutout shadow (`Shadow Crispness = 0.92`), applies resolution-independent (`1080p`-normalised) single-direction (`-42°`) anti-aliased sketchbook ink hatching (or optional comic Ben-Day halftone dots via `Halftone Mix`) inside cast shadows and core shadows (`_ShadeThreshold`), boosts outlines (`1.65×`) in dark surface-tinted espresso-sepia ink, adds sunlit rim highlights, whisper-light screen-space sketchbook paper tooth (`0.022`), gently warmed shop-window emission, a 2-line vertical world-height gradient (`_DioGroundY`), and an outdoor-only FBM cloud wash (`0` indoors on `Kitchen`/`Practice`, paused when `UiTween.Reduced` is on).
- **Baked Vertex AO (`Editor/DioramaVertexAoPostprocessor.cs`):** Import-time `O(N)` 3D occupancy-grid + ground-seam occlusion baker across all 6 `Art/Models/Dioramas/*.fbx` models (0.00 ms runtime; skips sky, clouds, photos, glow, and transparent vertices). Removing the script and reimporting restores original vertex colours cleanly.
- **URP Volume Split Toning & Vignette:** Added warm-highlight / cool-shadow `SplitToning` and light `0.16` `Vignette` to the 5 existing `Art/PostProcessing/DioramaPost_*.asset` Volume profiles (0 extra render passes; automatically turns off on the `Light` preset if post-processing is disabled).
- **Verification:** ✅ 18 Dec 2026 in Play (Antigravity, English, 1920 × 1080, 0 console errors): `Screenshot/D111_ComicPlus_MainMenu_Play.png`, `D111_ComicPlus_Town_Play.png`, `D111_ComicPlus_Campus_Play.png`, and `D111_Comic_Practice_Fixed_Play.png`; accepted by the developer. Edit Mode tests **439/439** (+1 in `DioramaConfigTests`). ⚠️ Not visually re-captured after vertex AO + Volume grading: `Kitchen`, `GotongRoyong`, `Practice`, `Halftone Mix > 0`, and phone screen.

### 10.27 F6 item names, sorting reasons & SWCorp source check (D98) + UI polish & Challenge-only multi-player nickname flow (D112, 18 Dec 2026, Iteration 87 — Antigravity)

- **Play-field item names & sorting reasons (`UI_ItemCard.prefab`, `DraggableItemView`, `GuideMessage.WithReason`, `SortingController`, `ChallengeController`, `TutorialController`, `UI_Bin.prefab`, `BinView`):** `UI_ItemCard/Bubble` is `360 × 74` (`22–34 pt` auto-size) and holds for `2.2 s` on tap. Tricky correct sorts (Levels, Challenge, Tutorial) and first wrong drops append a short `<color=#F6F2E9><size=64%>` sorting reason line inside `UI_Bin`'s dark charcoal `FloatPill` (`floatGroup` `CanvasGroup`, `2.2 s` hold). Single-line pills are `280 px` (`NoWrap`, `26–40 pt` auto-size) and reason pills `340 px`; whenever `Holdable` is true (bin full or contaminated), `FloatPill` starts `+155 px` higher so it stays clear of `FullTag`.
- **Sources on the four commonly questioned items (corrected on 22 Dec 2026, Iteration 104):** the descriptions of `aluminium_tray` and `paper_coffee_cup` name Zero Waste Malaysia, and those of `styrofoam_box` and `plastic_cutlery` the Biji-biji Initiative (Teh, 2020). They are plain text in the two string tables (`item.<id>.desc`), shown only on the Recycling Guide's detail card; the short hint above the bin is a separate key (`item.<id>.hint`). The older SWCorp wording described next had no source behind it and is gone.
- **(History, until v0.9) SWCorp / KPKT Act 672 sources (`StringTable_en.asset`, `StringTable_ms.asset`):** Kept `plastic_cutlery` → General Waste and `aluminium_tray` → Plastic & Metal, adding concise Act 672 / SWCorp source notes to `aluminium_tray`, `plastic_cutlery`, `styrofoam_box`, and `paper_coffee_cup`.
- **Results tally slip & unclipped comic-ink stars (`UI_ResultsPanel.prefab`, `ResultsView`, `Cb_ResultsSlip.png`, `Cb_StarFilled.png`, `Cb_StarEmpty.png`):** Optional 2-column fields (`itemsValueLabel`, `timeBonusValueLabel`, `totalValueLabel`, `metaLabel`) split `"Label: Value"` across the taped crumpled receipt slip (`TotalValue` animates right-aligned with even-width digits) with a `Terbaik | Terlepas` footer below; `Star1..3` use the padded comic-ink star pair (`starOnSprite` / `starOffSprite`, `Color.white`, `UI.Outline` removed so tips never clip).
- **Town Spot Card, HUD Multiplier Badge & Skill Check Hint (`MainMenu.unity`, `TownHudView`, `TownController`, `HudView`, `Gameplay.unity`, `Challenge.unity`, `UI_SkillCheckPanel.prefab`):** Town `SpotCard` separates `TitlePlate` from `CloseButton`, shows `Tahap N` + 3 visual comic-ink stars in `SpotStars` (distinct from town chip `Stars` checked by `ContentTests`), wraps status text in a taped `Cb_Paper_560x260` note, and uses a green cardboard `EnterButton`. HUD `MultiplierLabel` (`×{0} ({1})`) sits inside a warm-gold cardboard `MultiplierChip` (`Cb_Chip_230x72`, `#FCC143`) at `x = 452` beside `ScoreLabelChip`, with `StreakLabel` centered at `x = 226`. `UI_SkillCheckPanel/Card/Hint` uses a centered `HorizontalLayoutGroup` + `ContentSizeFitter` so `[Space] or tap` / `[Space] atau ketik` centers automatically in both languages.
- **Challenge-only multi-player nickname flow (`UI_NicknamePanel.prefab`, `LevelFlowController`, `ChallengeController`, `LeaderboardModel`):** Removed `Card/Rules` and set `nickname.placeholder` to `"Enter nickname"` / `"Masukkan nama samaran"`. Level 3 no longer opens the nickname dialog; `ChallengeController.Finish` opens it on every qualifying run (`profile.JourneyFinished && new LeaderboardModel(leaderboard.Load()).CanEnter(model.Score)`), pre-filled with the last saved nickname so returning players confirm in 1 tap while other players on the same device can type their own nickname into a separate top-10 row.
- **Challenge pre-run rules card & HUD hearts (`Challenge.unity`, `ChallengeRulesView`, `ChallengeInstaller`, `UiKitTool`, `Cb_HeartFilled.png`, `Cb_HeartEmpty.png`):** Removed `HUD/RulesLabel` from below the Challenge timer and moved the rules into a 3-step paged cardboard pop-up (`ChallengeRulesPanel`: `challenge.rule1..3` shown one at a time with `←` / `→` arrows, `1 / 3` counter, and green `OK` button) shown once after the loading card clears before the first 3-2-1 countdown (Play Again and Restart skip it). Moved Challenge `Lives/Heart1..3` snug beside `PauseButton` using `Cb_HeartFilled` / `Cb_HeartEmpty` (and updated `UiKitTool.AddChallengeHearts` to prefer `Cb_Heart*`). Also padded `UI_ItemCard/Bubble` (`24 px` left/right) and widened `ResultsSlip` left labels for Challenge Results.
- **Verification:** ✅ 18 Dec 2026 in Play (Antigravity, Malay & English, 0 console errors): `Screenshot/D98_GuideDetailSource_Play.png`, `D98_GameplayBubbleAndReasons_Play.png`, `D112_TownSpotCard_Play.png`, `D112_HudAndBinPill_Play.png`, `D112_ResultsCard_Play.png`, `D112_NicknameDialog_Play.png`, `D112_ChallengeRulesPaged_Play.png`, `D112_ChallengeHeartsHud_Play.png`, `D112_ChallengeResults_Play.png`; accepted by the developer. Edit Mode tests **442/442** (+2 `GuideMessageTests`, +1 `LeaderboardTests`). ⚠️ Phone aspect ratio not captured separately.

### 10.28 ElevenLabs audio overhaul, per-level soundtracks, Score Fly & playtest video polish (D99, 18 Dec 2026, Iteration 88 — Antigravity)

- **Audio assets & `AudioConfig` (`AudioConfig.cs`, `AudioConfig.asset`, `Audio/SFX/ElevenLabs/`, `Audio/Ambience/`, `Audio/Music/ElevenLabs/`):** Replaced all Kenney SFX and MintoDog loops (archived in `Archive/2026-12-18_audio_kenney_mintodog/`) with 33 ElevenLabs gameplay/UI/footstep SFX (`SFX_*.mp3`, hover silent, `SFX_SkillWarning.mp3` kept), Town daytime ambience (`AMB_TownDay.mp3`), and 5 bespoke 60 s `music_v2` soundtracks (`MUS_MenuTown`, `MUS_Level1_Campus`, `MUS_Level2_Kitchen`, `MUS_Level3_GotongRoyong`, `MUS_Challenge`, Starter plan `composition_plan`, gradual beat-drop intros, `-15 LUFS`, Streaming + Vorbis 0.7). `AudioConfig` adds `AudioClip[] levelMusic` + `MusicForLevel(int levelNumber)` falling back to `gameplayMusic` (which plays in Practice Room and as fallback). Developer audio preferences and reusable prompt recipe are recorded in `Audio/SFX/ElevenLabs/SOURCE.md`.
- **Audio service, Pause low-pass muffle & rising skill-check pitch (`Systems.prefab`, `AudioService.cs`, `GameAudio.cs`, `GameplayEvents.cs`, `LevelFlowController.cs`, `PauseController.cs`, `SceneLoader.cs`, `SkyIslandView.cs`):**
  - `Systems.prefab` splits music onto a dedicated child `MusicSource` with `AudioLowPassFilter` (`22 kHz` unmuffled) so `AudioService.SetMusicMuffled(bool)` sweeps `22 kHz ↔ 650 Hz` logarithmically + `0.72×` volume on `GameplayPaused` without muffling Pause UI clicks; cutoff holds steady during fade-out to silence (`targetMusic == null && musicFade != null`).
  - Dedicated `PitchedSfxSource` on `Systems.prefab` (`AudioService.PlaySfxPitched`) plays `SFX_SkillHit` with ascending Do–Re–Mi–Fa–Sol pitch (`1.00×`, `1.122×`, `1.260×`, `1.335×`, `1.498×`) driven by `SkillCheckRoundEnded.HitCount`.
  - `LevelFlowController.StartLevel` publishes `LevelStarted(data.LevelNumber)`; `SceneLoader` publishes `LoadingScreenShown` / `LoadingScreenRevealed` on scene loads and exposes `ISceneLoader.IsTransitioning`; `SkyIslandView` publishes `SkyIslandShownChanged`. `GameAudio` fades music out (`0.35 s`) on loading screens, Sky Island, and `3-2-1` countdowns, then starts `config.MusicForLevel(activeLevelNumber)` / `config.ChallengeMusic` right on `CountdownTicked(IsGo: true)` (or `GameplayMusic` on `TutorialLessonStarted`).
- **Town ambience & footsteps (`TownAmbienceView.cs`, `TownPlayerView.cs`, `MainMenu.unity`):** `TownAmbience` loops `AMB_TownDay.mp3` at `0.28 × SfxVolume` and smoothly fades to `0` whenever `skyIsland.Shown` or `sceneLoader.IsTransitioning` is true (keeping the `TOWN` loading card silent). `TownPlayerView` plays `SFX_Footstep.mp3` at `footstepVolume = 0.20`.
- **Score Fly animation, Credits & playtest video bug fixes (`ScoreFlyView.cs`, `DraggableItemView.cs`, `TownTapAreaTool.cs`, `TownHudView.cs`, `TutorialOverlayView.cs`, `BinView.cs`, `CreditsTool.cs`, `UI_AudioSettings.prefab`, `UI_GuideCard.prefab`, `UI_Bin.prefab`, `MainMenu.unity`, `Gameplay.unity`, `Challenge.unity`):**
  - Editor-first `ScoreFlyLayer` (`ScoreFlyView`, 15 pooled `Cb_StarFilled` stars) launches stars from sorted bins to `ScoreLabelChip` with synchronized punch on `ScoreLabel` (`34–64 pt` auto-size, shared center pivot `(226.25, -78)`).
  - Credits updated (`CreditsTool.cs`, `MainMenu.unity`, both string tables) to credit ElevenLabs & Nano Banana 3 and drop Kenney, MintoDog, and Archivo.
  - Fixed: `DraggableItemView` hides hover bubble while dragging; 4 voxel-quantized convex hull proxies (`Art/Models/Town/Hulls/Hull_Mess_*.asset`) eliminate PhysX >256-poly warnings; Settings slider/toggle alignment, Achievements header gap, Practice Room `To Town` door sign `raycastTarget`, `TownHudView` `0.25 s` click-through guard, `UI_GuideCard` icon/name spacing, Tutorial `SkipHold`/`Bubble` positions + instant `Next` hide, dark `FullTagChip` pill on `UI_Bin`, and carving `NavMeshObstacle`s on Town poles & red bicycle.
- **Verification:** ✅ 18 Dec 2026 in Play (audited across 3 gameplay recordings + live developer audition, 0 console errors/warnings): `Screenshot/D99_SettingsFix_Play.png`, `D99_AchievementsFix_Play.png`; accepted by developer (*"Alright that sound much more better"*). Edit Mode tests **442/442**.

### 10.29 Glass, plastic & metal shading, Blender 5.2.5 LTS item polish & playtest UI/flow fixes (D100 / F4, 19 Dec 2026, Iteration 89 — Antigravity)

- **Material-distinct toon shaders (`ToonCelInk.shader`, `ToonPixelCel.shader`, `Toon.shader`, 23 `.mat` files):** Added `_Metallic` comic-chrome diagonal reflection bars and cool steel shadows for metal items and metallic glass caps; split transparent shading by `_Smoothness` so glossy glass (`> 0.88`, emerald/aqua/amber with Fresnel ink silhouette rim and twin cartoon white reflection slashes) reads unmistakably apart from frosty matte clear PET/PP plastic (`<= 0.88`). Removed diagonal hatching from opaque items/bins and dialed diorama hatching down to `0.14` (`Diorama.shader`, `DioramaConfig.cs`/`.asset`, `hatchSpacing = 11`).
- **Malaysian print art & Blender 5.2.5 LTS geometry (`polish_f4_bottles.py`, `build_f4_pilot.py`, `kitchen_props.py`):** Replaced 3 paper textures (`T_Newspaper_Front`, `T_Magazine_Cover`, `T_OfficePaper_Print`) with readable Malaysian designs; rebuilt/polished 6 item FBXs (`Item_glass_bottle` snug crown cap, `Item_plastic_water_bottle` 7 PET ribs, `Item_detergent_bottle` solidly embedded handle, `Item_shampoo_bottle`, `Item_drink_can`, `Item_soy_sauce_bottle`, `Item_plastic_cutlery` sleek 3-tine fork + facing oval spoon) and extended red stool legs into the seat underside in `Diorama_Kitchen.fbx`; re-rendered all 36 `Art/Items/Item_*.png` (all originals archived).
- **5 Playtest UI/flow polish fixes (`TextKeys.cs`, `TownController.cs`, `HudView.cs`, `LevelFlowController.cs`, `ChallengeController.cs`, `BinView.cs`, `BinFillController.cs`, `StreakView.cs`, `StringTable_en`/`ms`, `UI_ResultsPanel.prefab`):**
  - `TownController.ShowCard` switches to `town.maxStars` + `town.replay` at 3/3 stars.
  - `HudView.SetVisible(bool)` hides the top HUD bar & Pause button while Results is open and restores it on level/Challenge start.
  - `BinView.SetPromptsSuppressed(bool)` clears full/contaminated badges and floating toasts while `BinFillController`'s Empty/Clean chalkboard is open.
  - `LevelFlowController.PickFact` keeps the level's own fact on first finish and cycles through all levels' facts on replays.
  - `StreakView` applies high-contrast gold text with a dark warm outline; `UI_ResultsPanel.prefab` enlarges `MistakesPanel/Row_*` + `MoreMistakes` auto-size to `20–29 pt`.
- **Verification:** 🧪 442/442 Edit Mode tests; 0 console errors; item renders and Blender kitchen stool close-up visually verified (19 Dec 2026); ⚠️ live Play pass on the 5 UI/flow tweaks + fixed stools awaiting developer check.

### 10.30 The Painted Cartoon style, the calmer town and the lighter scenes (D113, D114; 22 Dec 2026, Iterations 90–91)

**What it is.** A second look for the 3D environments, a plainer town, and less work for the graphics card.

**Switching the style.** Recreo → Configuration → Visual Effects → *Environment Style*: **Painted Cartoon** (on now) or **Comic Ink** (D111). `DioramaConfig.environmentStyle` holds it, `DioramaRig` sends it to `Diorama.shader` as a global value (`_DioStyleParams.w` = 2 for painted). The wavy edge of the shadows is part of the style.

**Three words to know.**
- *Triangle*: every 3D shape is made of them. The diorama shader draws each shape three times (colour, shadow, ink outline), so one triangle saved counts three times.
- *Batch* (draw call): one order from the processor to the graphics card. Many small orders are slow, often slower than many triangles, above all on phones.
- *SRP Batcher*: Unity's way of making orders cheap when objects use the same shader and plain materials. A `MaterialPropertyBlock` (settings placed on one object) switches it off for that object.

**How the code saves draws.**
- `DioramaRig.ApplyLook` runs when the look changes. In Play it calls `ShareLook` for each object: the rig makes one copy of each material, puts the fog, shadow and ink values in it, and all its objects share it. `OnDestroy` removes the copies. In Edit Mode, and for `Photo_*` pictures, it still uses a property block, so the saved materials never change.
- `MenuBinView.DrawRig` switches a menu bin's whole rig on in `OnEnable` and off in `OnDisable` (only its camera until 23 Dec 2026, but `ModelStage` switched that on again once a second). Over the 3D town those bins are off, so nothing draws them.

**How the models are made lighter.** Close Blender's copy of the file, then run, from `BlenderSource/Dioramas`: `blender -b Diorama_<Name>.blend --python-exit-code 1 -P optimise_dioramas.py -- <Name>`. It gives bevels one step, reduces heavy props through a modifier named `Lite`, saves and exports. `RULES` in that file lists how much of each prop stays. For the walk area and the litter use `../Town/optimise_town.py`.

**Good to know / what can go wrong.**
- A hole at the edge of a level's picture after moving its camera: the export leaves out what the fixed camera can't see. Move `DioramaCamera` in the .blend and export again.
- A new part of the town is invisible in Unity: new parts arrive on the *Default* layer; set them to *Diorama3D*.
- The kopitiam's menu is a picture: change the lines in `ArtSource/draw_kopitiam_menu.ps1`, run it with the path of `Art/Textures/Town/TX_KopitiamMenu.png`. Its object is `Static_MenuBoard`; never name it `Photo_*`, or the rig hides it.
- **The cat on the kopitiam's fridge** (D122) is made by `BlenderSource/Dioramas/fridge_cat.py`: it writes `FridgeCat.blend` and the painted fur `Art/Textures/Town/TX_FridgeCat.png` (add `-- sheet.png` to also render a review sheet). Then run `optimise_dioramas.py -- Menu`, which copies him onto the fridge and exports the town. In Unity he is `Static_CatFur` with the material `DIO_CatFur` (a copy of `DIO_MenuBoard` with his picture), a still model: 9,295 triangles, one draw.
- The script stops if two parts of him share one place in the picture (it showed as a white patch on his tail). Lower the unwrap angle if it does.

**How to measure.** Play → Game view → *Stats* shows Batches and Tris. On 22 Dec on the PC: menu 0.64 M / 194, town 0.79 M / 201, sky island 0.83 M / 137, Levels 1–3 about 390–420 batches (mostly bins and items, not yet reduced).

**Status:** ✅ seen in Play on the PC (menu, town, sky island, Levels 1–3), 443/443 tests. ⚠️ Android not tried; no frame rate measured.

**Older sections:** where §10 mentions the town's shop signs, striped awnings, 22 lanterns or three scooters, D114 has removed them.

### 10.31 Graphics quality, 60 fps and drawing bins on change (D105, 22 Dec 2026, Iteration 93)

**Purpose.** The game should run on a low-range phone and on a computer without a graphics card.

**What the player sees.** Settings → Graphics: **Low**, **Medium**, **High**, and the checkbox **Smoother motion (60 fps)** (cleared = 30 fps). Both work at once, are saved, and stay after Reset progress.

**How it works.**
1. `Bootstrap` calls `GraphicsSetting.Apply()` before the first scene.
2. `GraphicsSetting.Level` reads PlayerPrefs `settings.graphics` (0 Low, 1 Medium, 2 High). Without a saved choice `DefaultLevel` picks one: a phone gets Medium, or Low with under about 6 GB of memory, or High with a flagship's memory (about 8 GB) and graphics chip (`Flagship` reads the chip's name; such a phone also starts at 60 fps); a PC gets High, or Medium when the graphics chip's name says it is built into the processor.
3. `Apply` switches Unity's **quality level** (*new concept*: a named set of drawing settings in Project Settings → Quality) to the one with the same name. Low, Medium and High each have their own URP asset, which holds the picture size (**render scale**: 0.7 draws the picture at 70 % and enlarges it), HDR and the shadow map.
4. `Application.targetFrameRate` becomes 60 or 30 (`settings.sixtyFps`; on by default on a PC, off on a phone). vSync is off, because Unity ignores the target while it is on.
5. `DioramaRig` reads `DioramaConfig.Current`, the preset of the chosen level, every frame, so the 3D scene changes at once too.

| | Low | Medium | High |
|---|---|---|---|
| URP asset (`Assets/Settings/`) | `UniversalRP_Low`: 0.7, no HDR, shadow map 1024 | `UniversalRP_Medium`: 0.85, 2048 | `UniversalRP`: 1.0, 2048 |
| `DioramaConfig` preset | *Light*: 5 draws a second, 720 lines, no bloom, shadows or tilt-shift | *Medium*: 10, 1080, no edge smoothing (2 samples until Iteration 102) | *Pc*: 10, 1440 (4 samples until Iteration 110; URP ignored them); **on a phone Medium's preset** |

**Why a phone at High uses Medium's preset** (Iteration 102). The 3D room behind a level is redrawn 10 times a second (the kitchen 20). On a Galaxy S25 at 60 fps each frame has 16.7 ms, and a redraw at 1440 lines did not fit in it, so 10 frames a second came late: a stutter that the average frame rate hides. `DioramaConfig.PresetFor(level, phone)` gives a phone the 1080-line picture; its screen is 1080 pixels high, so the larger one was wasted. The main menu and the town are drawn straight to the screen and are not affected.

**Bins drawn on change.** Each 3D bin has its own camera that draws it into a picture. `ModelStage.LateUpdate` compares where the bin's parts are with where they were when last drawn, and switches the camera on only when something moved, when its model or look changed (`ApplyMaterials` clears `DrawnPose`), or after one second. The one-second redraw covers a value changed in the Configuration window or a phone that lost its pictures in the background. Since Iteration 110 (23 Dec 2026) items follow the same rule: they draw every frame while they turn, and stop while the game is paused, during a skill check, while dragged or with Reduce animations. Only one timed redraw happens in a frame, so the bins no longer all draw at once. The 3D room is redrawn a tenth as often while the game is stopped (`DioramaRig.Update`).

**Scripts.** `GraphicsSetting` (Core), `SettingsView.GraphicsChosen` / `SixtyFpsChanged` → `SettingsController`, `DioramaConfig.PresetFor(GraphicsLevel)`, `ModelStage`, `FrameBench` (development builds only), `GraphicsQualityTool` (Editor).

**Inspector.** `SettingsView`: *Graphics Buttons* and *Graphics Labels* (Low, Medium, High in this order), *Sixty Fps Toggle*. Rebuild with Recreo → Tools → Graphics quality. To tune a level, change its URP asset and its preset (Configuration → Visual Effects).

**Measured.** Measured on 22 Dec 2026 with a Windows development build on the built-in graphics of the developer's laptop (AMD Radeon Graphics in a Ryzen 5 7535HS, its RTX 2050 not used), 5 seconds a screen.

| Screen (1920 × 1080, no frame limit) | High | Medium | Low |
|---|---|---|---|
| Main menu | 14.6 ms (69 fps) | 11.6 ms (86 fps) | 7.4 ms (135 fps) |
| Walkable town | 14.6 ms (69 fps) | 12.1 ms (83 fps) | 7.4 ms (135 fps) |
| Level 3 | 5.9 ms (168 fps) | 4.7 ms (213 fps) | 5.2 ms (192 fps) |
| Level 2 | 5.4 ms (185 fps) | 4.6 ms (216 fps) | 4.9 ms (204 fps) |
| Level 3, the slowest 5 % of frames | 21.8 ms | 10.3 ms | 9.0 ms |

**Measured on a phone** (Samsung Galaxy S25, 2340 × 1080, 22 Dec 2026, a development build).

| No frame limit (the screen stops at 120) | High (before the fix) | Medium | Low |
|---|---|---|---|
| Main menu | 119 fps | 120 fps | 119 fps |
| Walkable town | 120 fps | 120 fps | 119 fps |
| Level 3 | 92 fps | 101 fps | 116 fps |
| Level 2 | 103 fps | 101 fps | 114 fps |

| At High and 60 fps, 5 seconds | Late frames before | Late frames after |
|---|---|---|
| Level 3 | 46 of 249 | 3 of 299 and 2 of 300 |
| Level 2 | not measured | 1 of 300, twice |
| The room not redrawn at all (Level 3) | 0 of 301 | 0 of 301 |

A *late frame* took more than one and a half times its share (25 ms at 60 fps). No other phone was measured.

**The room is never larger than the screen** (Iteration 103). `DioramaPreset.HeightFor(screenHeight)` takes the smaller of the preset's lines and the screen's height, and never asks for less than 1080 because of the screen, so a PC at High draws 1080 lines on a Full HD screen and 1440 on a larger one. `DioramaRig.ApplyResolution` uses it.

| Laptop at High, 1920 × 1080, no frame limit, the slowest 5 % of frames | Before | After |
|---|---|---|
| Built-in chip, Level 3 | 27.0 ms | 8.8 ms |
| Built-in chip, Level 2 | 15.9 ms | 11.2 ms |
| RTX 2050, Level 3 | 6.9 ms | 3.5 ms |
| RTX 2050, Level 2 | 4.2 ms | 3.7 ms |

The menu and the town hardly changed (they are drawn straight to the screen). The older build is from earlier on 22 Dec, so it also lacks the last obstacles and the new character.

**How to measure again.** Close every other game and program that uses the graphics card and run one copy at a time (with another game open, Level 3 showed 20 fps instead of over 300). Make a **Development Build**, then run it with `-bench` (add `-force-d3d11 -force-device-index 1` for this laptop's built-in chip). It closes itself; search its log for `BENCH`. On a phone, a development build shows the frame time at the top. Over USB: `adb shell am start -S -n com.recreo.game/com.unity3d.player.UnityPlayerGameActivity --ez bench true`, then `adb logcat -s Unity` and look for `BENCH`. To find what makes a level slow, add `--ei level 3 --es tries 'as-is;still;small={"pc":{"resolution":1080}}'`: it measures the level at High and 60 fps once for each name, with that change laid over `DioramaConfig`; `still` stops the room's redraws. On a phone at High change `medium`, not `pc`.

**If something is wrong.**
- *A bin looks frozen or late:* is `ModelStage` active, and is the part that changed one of the slot's `Renderers`? A change that moves nothing and doesn't go through `ApplyMaterials` waits up to a second.
- *A level changes nothing:* Project Settings → Quality must have levels named Low, Medium and High, each with its own URP asset (a test checks this).
- *Stuck at 30 fps:* the checkbox, or the phone's own battery saver.

| Check | Status |
|---|---|
| Settings in English and Malay; the menu and Level 1 at Low; Level 1 at Medium | ✅ 22 Dec 2026 (Play) |
| Level 1: 386 batches a frame before, 36 on most frames after (137 when the background redraws) | ✅ 22 Dec 2026 (Play) |
| A moved bin part switches that bin's camera on for one frame | ✅ 22 Dec 2026 (read back in Play) |
| Levels 2 and 3 and Level 3's look on a Galaxy S25 | ✅ 22 Dec 2026 (test build) |
| Presets, first-start levels, quality levels and wiring | ✅ `DioramaConfigTests`, `ContentTests` |
| An Android phone; 30 fps by eye; a first start without a saved choice | ⚠️ |

### 10.32 The stray cat (D116, 22 Dec 2026, Iteration 94)

**Purpose.** An obstacle that breaks up the dragging: the player must watch the field and act fast.

**What the player sees.** Three times in Level 2 and twice in Level 3 a ginger cat runs in, or drops from above (D124), takes an item and runs to the other side. Tap him and he drops it; if he gets off the screen with it, it is a miss.

**How it works.**
1. `SortingController.SendObstacle` asks a schedule (`SkillTokenSchedule`, the one the skill check tokens use) if a visit is due, and calls `CatController.TryStart(field)`. It waits while a token or a skill check is up.
2. `CatRun.Pick` chooses a random item that nobody holds and that will still be there when he arrives. He comes from the side nearer the item, so he crosses more of the screen with it and there is time to tap.
3. Each frame `Tick` moves `CatRun` (*plain C#*: only a position and a state, Arriving, Carrying or Leaving) and places the view. On the grab the item is *held*, so its countdown stops, and it follows his mouth.
4. **Tapped:** the item goes back to its place, he flees, `CatStopped` is published. **Escaped:** `SortingController.OnCatEscaped` removes the item and counts the miss.
5. If the player picks the item up before he gets there, he leaves with nothing.

**The drop from above (D124, 23 Dec 2026).** In the levels and Challenge, `TryStart(field, true)` picks the drop half of the time. `CatRun.Start` then gets a height (one screen) and begins in the state **Falling**: only `Height` goes down, at Cat Fall Speed, and his mouth is already over the item. At 0 he grabs it (Carrying), or leaves if it was taken or he was tapped in the air. `CatView` holds one moment of the gallop (Fall Pose), tilts him nose down (Fall Tilt) and squashes him for Land Seconds. The tutorial calls `TryStart(field)`, so there he only runs in.

**Why the clips are switched on in `Show`.** *New concept, legacy Animation states*: each clip has an on/off switch (`enabled`), and Unity turns it off whenever the model's GameObject is hidden. The model is hidden between visits, so switching the clips on once in `Awake` made him glide from the next visit on (fixed on 23 Dec; the same in `PasserByView`, and `OnEnable` in `CharacterWalkMotion`).

**The run.** *New concept, bones*: a model's skin can follow a skeleton, so bending a bone bends the leg. *New concept, animation clip*: a saved list of bone poses over time. `StrayCat.fbx` has two, one stride each: **Trot** (diagonal legs together; he comes in and carries) and **Gallop** (back feet, then front feet, his spine stretching and folding; he flees). `CatView` doesn't play them by the clock: it moves the clip on by the distance he covered (`trotStride`, `gallopStride`), so his paws don't slide at any speed, and blends between the two over `changeSeconds`. Reduce animations keeps him in one pose. He has his own small camera (`ModelStage/CatRig`) that draws him into `RT_StrayCat`, shown on a button; `ModelSlot.Redraw` asks for a new picture each time he moves.

The clips are made in Blender by `animate_stray_cat.py`: it says where each paw is through the stride, and *inverse kinematics* works out the knee and elbow angles that reach it.

**Inspector.** `PlayFieldConfig`: Cat Size, Cat Run / Carry / Flee / Fall Speed (900 / 650 / 1200 / 1700 pixels a second). `LevelData`: Cat Visits (0 = none), Cat From, Cat To (share of the level's items). `AudioConfig`: Cat Appear, Cat Stopped. `CatView` on `PlayArea/ItemLayer/StrayCat`: Gaits, Trot Stride, Gallop Stride, Change Seconds. `GameplayInstaller`: Cat.

**The model since 26 Dec (Iteration 114).** 6,784 triangles instead of 26,724, one even mesh of four-sided faces (*topology*: how the faces are laid out; even faces bend cleanly at the joints and cost less to draw). His eyes are turned outwards, so from the side one full eye shows, which is meant. The numbers are `EYE_TURN`, `EYE_GAP`, `TILT` and `LID` at the eyes in the script. ✅ Seen in Play in Level 2.

**Changing the model.** Edit `BlenderSource/Characters/build_stray_cat.py` (`FAT`: 0 = slim, 1 = fat), run it with Blender 5.2.5 in background mode, then `animate_stray_cat.py` on the `StrayCat.blend` it made (that one writes the FBX). Copy the two strides it prints into `CatView`'s Trot Stride and Gallop Stride, open Gameplay and run Recreo → Tools → Obstacles → Build the stray cat, then Recreo's How to Play tool if his picture should change there too.

**If something is wrong.**
- *His legs don't move:* the clips must be switched on in `CatView.Show` (above); the FBX's Rig must be Legacy (None drops the bones; Generic makes clips that can't be set by hand), and Settings → Reduce animations must be off.
- *His paws slide:* Trot Stride and Gallop Stride don't match what `animate_stray_cat.py` printed.
- *He is invisible:* `CatRig/Pivot/StrayCat` must sit at local 0, 0, 0 in front of its camera.
- *He never comes:* Cat Visits is 0, or every item was held or about to run out.

| Check | Status |
|---|---|
| Arrives, takes an item; a tap returns it; an escape is a miss | ✅ 22 Dec 2026 (Play, visits started from code) |
| Tutorial lesson 15 (14 until D117) and its second try; How to Play's note, English | ✅ 22 Dec 2026 (Play) |
| Which item he takes, the states, the drop | ✅ `CatRunTests` |
| The drop in Level 3; his legs on three visits in a row | ✅ 23 Dec 2026 (Play, started from code) |
| A whole Level 2 with his own visits, the sounds, Malay, Reduce animations, a phone | ⚠️ |

### 10.33 The tied bag (D117, 22 Dec 2026, Iteration 95)

**Purpose.** Level 1's obstacle: a gentle surprise that asks for taps instead of a drag, then a small rush of items.

**What the player sees.** After the first item a tied rubbish bag drops onto the field. Three taps open it and three items fly out.

**How it works.**
1. `SortingController.SendObstacle` checks the bag's schedule (`LevelData`: Bag Items, Bag At) and calls `BagController.TryStart(field, 3)`. Only one obstacle is out at a time, and none during a skill check.
2. `ItemField.Reserve(3)` takes the next three items out of the level's queue without showing them. They are the level's own items, so the count, stars and time stay the same.
3. The bag lands at a free spot. `ItemFieldPresenter.KeepClear` holds that spot, so new items appear beside it.
4. Each tap reaches `BagView` (a *Button*), which only reports it. `BagController` counts: before the last tap the bag shakes; on the last one `ItemField.Spill` puts all three on the field at once, past the usual limit, and `FlyFrom` glides each from the bag to its place. Their countdown starts now.
5. No new item appears until the field is back under its limit.
6. A bag nobody opens stays. When the time runs out, its items are unsorted and count as missed, as always.

**Its look.** Two saved pictures, tied and open, drawn once by the tool from the 3D models in the game's toon style. `BagView` moves them: drop, shake, slump, fade. Reduce animations keeps them still.

**Inspector.** `PlayFieldConfig`: Bag Size, Bag Taps. `LevelData`: Bag Items (0 = no bag), Bag At (share of the level's items). `AudioConfig`: Bag Landed, Bag Tapped, Bag Opened. `BagView` on `PlayArea/ItemLayer/TiedBag` (saved switched off): Tied, Open, Drop Height, Drop Seconds, Open Seconds. `GameplayInstaller`: Bag.

**Changing the model.** Edit `BlenderSource/Obstacles/build_tied_bag.py`, run it with Blender 5.2.5 in background mode, open Gameplay and run Recreo → Tools → Obstacles → Build the tied bag. Run it again after a change of the toon style too: the pictures don't follow it by themselves. The tool also sets Level 1's Bag Items to 3.

**If something is wrong.**
- *It never lands:* Bag Items is 0, a skill check token is waiting on the field, or no item is left to put in it.
- *Taps do nothing:* something covers it; it must be the last child of `ItemLayer` while it is up.

| Check | Status |
|---|---|
| Lands by its schedule in Level 1, three taps, three items spill, the level ends (6 of 6 then, 12 of 12 since D118) | ✅ 22 Dec 2026 (Play, taps from code) |
| Tutorial lesson 14, its items sorted, the next lesson starts; How to Play's note, English | ✅ 22 Dec 2026 (Play) |
| Reserving and spilling items | ✅ `TiedBagTests` |
| A full Level 1 by hand, the sounds, Malay, Reduce animations, a phone | ⚠️ |

### 10.34 The pace of a level and the final rush (D118, D119; 22 Dec 2026, Iterations 96–97)

**Purpose.** A level starts easy and slowly gets harder; Level 3 ends with a rush for double points.

**How the pace works.**
1. `LevelModel.Progress` goes from 0 (first item) to 1 (last item), by how many items have come out.
2. `MaxOnScreen` and `LifetimeSeconds` move from the level's start values to its end values with it. This is *linear interpolation* (`Mathf.Lerp`): halfway through the level, the value is halfway between the two.
3. `SortingController.Tick` copies them into the `ItemField` every frame. An item keeps the lifetime it appeared with.
4. The order is random, but look-alike items (the tricky ones) wait until about a third of the level has passed (`TrickyFrom`).

| | Level 1 | Level 2 | Level 3 | Challenge |
|---|---|---|---|---|
| Items | 12 | 20 | 28 | endless |
| Clock | 90 s | 120 s | 160 s | 90 s |
| At once | 1 → 2 | 2 → 3 | 2 → 4, rush 5 | 2 → 5 |
| An item stays | 16 → 13 s | 14 → 11 s | 12 → 9 s, rush 12 s | 13 → 4 s |
| Bins hold | no limit | 6 | 6 | unchanged |

**How the rush works.**
1. `LevelModel.InRush` is true while the last Rush Items (8) come out. From then on the pace is Rush Max On Screen, Rush Spawn Delay Seconds and the level's start lifetime.
2. At its first item `SortingController` shows `RushBanner` and publishes `FinalRushStarted`; `GameAudio` plays the whistle.
3. `LevelModel` doubles the points (`RushPoints`) before the skill check's multiplier.
4. No skill check token and no obstacle start during the rush.

**Inspector.** `LevelData`: the start values and the three Rush fields (Rush Items 0 = no rush). `ChallengeConfig`: Start Seconds, Start Lifetime Seconds, Items Per Step, Lifetime Step Seconds. `AudioConfig`: Final Rush. `GameplayInstaller`: Rush Banner, the saved object `GameplayCanvas/HUD/RushBanner` (a `StreakView` with Own Look on, so it keeps its ink on paper; Show Seconds 2.2). Text key `rush.banner`.

**If something is wrong.**
- *The rush never comes:* Rush Items is 0 in the level's asset.
- *The banner doesn't show:* `GameplayInstaller` → Rush Banner is empty; the Console names it.
- *A level feels too hard at the start:* raise Start Lifetime Seconds or lower Start Max On Screen. The end has its own values.

| Check | Status |
|---|---|
| Levels 1–3 from the first item to the last, the pace changing, the rush at the 21st item with 5 at once | ✅ 22 Dec 2026 (Play, sorted by a script) |
| The rush lesson, then the door; How to Play's fourth note, English | ✅ 22 Dec 2026 (Play) |
| Pace, rush, double points, look-alikes later | ✅ `LevelPaceTests` |
| Challenge's new numbers | 🧪 `ContentTests` checks them; not played |
| By hand, the sound by ear, Malay on screen, a phone | ⚠️ |

### 10.35 The careless passer-by and the obstacle mix (D120, 22 Dec 2026, Iteration 98)

**Purpose.** An item that arrives in an unexpected way, and three obstacles that mix in Level 3 and Challenge.

**How she works.**
1. `SortingController.SendObstacle` (levels), `ChallengeController.SendObstacle` (Challenge) or the tutorial's lesson calls `PasserByController.TryStart(field, count)`: three items in Level 3 (Passer Items), two in Challenge (Obstacle Passer Items) since D124, one in the tutorial. It *reserves* the next items, so she never adds to the total. She throws them one after another.
2. `PasserByWalk` (plain C#) picks a side at random and moves her across. It says when she takes the item out and when she lets go.
3. `PasserByView` plays two animation clips of `PasserBy.fbx`. **Walk** follows the distance she covers, so her feet don't slide. **Throw** plays once, on the upper body only (*mixing transforms*: the clip moves just the bones it is given), while the legs keep walking.
4. While she holds it, the item's card follows her hand and its countdown stands still (`FieldItem.Held`).
5. `ItemFieldPresenter.ThrowAtScreen` flies the card at the screen: it grows to Thrown Item Scale, sticks for a moment, then drops to a free spot. Its countdown starts there.

She stands first under `PlayArea`, so the bins and the items are drawn over her. Taps go through her.

**How Challenge chooses.** A counter runs only while no obstacle and no skill check is out. At 0 one of the three comes, never the same twice in a row; then the counter starts at `ChallengeModel.ObstacleGapSeconds` (15 s, 1.5 s less at each step, at least 6 s). If the cat finds no item he can reach, the next frame tries again. A cat that escapes counts as a miss, so a heart is lost. The end of the run removes whatever is out.

| Script | Job |
|---|---|
| `PasserByWalk` | Position, direction, the moments of the throw |
| `PasserByController` | Reserves, carries and throws; `Busy`; publishes the events |
| `PasserByView` | Her picture, both clips, the place of her hand |
| `ChallengeController`, `ChallengeModel` | Which obstacle comes in Challenge, and when |
| `PasserByTool` | Builds her into the open Gameplay or Challenge scene |

**Inspector.** `PlayFieldConfig`: Passer By Size (700 px), Passer By Speed (430 px a second), Thrown Item Scale. `LevelData`: Passer Visits (0 = none), Passer Items, Passer From, Passer To. `ChallengeConfig`: Obstacle Gap Seconds, Obstacle Gap Step Seconds, Obstacle Min Gap Seconds, Obstacle Bag Items, Obstacle Passer Items. `AudioConfig`: Passer By, Item Thrown, Hit Screen. Both installers: Cat, Bag, Passer By.

**Changing the model.** Edit `BlenderSource/Characters/build_passer_by.py`. Run it with Python (it paints `PasserBy.png`), then with Blender 5.2.5 in background mode (it writes `PasserBy.fbx` and `PasserBy.blend`; since 26 Dec it ends with `trim_hidden.py`, which takes away faces no camera can see, 4,830 triangles). Then open Gameplay and run Recreo → Tools → Obstacles → Build the passer-by; the same in Challenge.

**If something is wrong.**
- *She never comes in a level:* Passer Visits is 0, or the rush began first (nothing starts during it).
- *She slides without moving her legs:* the Walk clip has no weight (`PasserByView.Awake` sets it to 1) or is switched off (`Show` switches it on, section 10.32).
- *Her face is in big blocks:* her Picture must have no material; the pixel material's blocks are a share of the picture.
- *She covers the bins:* `PasserBy` must be the first child of `PlayArea`.

**Limits.** She is one person every time. Her size and pace are estimates, not tested with players.

| Check | Status |
|---|---|
| Both directions, one throw, the item sorted afterwards, Level 3 to its end with all three obstacles and the rush | ✅ 22 Dec 2026 (Play, sorted by a script) |
| Her legs on three walks in a row; all three throws in Level 3, both in Challenge | ✅ 23 Dec 2026 (Play, started from code) |
| Challenge: all three, one at a time | ✅ 22 Dec 2026 (Play, one run of 76 s) |
| Lesson 16; How to Play's note, English and Malay | ✅ 22 Dec 2026 (Play) |
| The walk, the throw's moment; Challenge's shrinking gap | ✅ `PasserByTests`, `ChallengeModelTests` |
| By hand, the sounds by ear, a phone | ⚠️ |

### 10.36 The bench, the closed walking areas and the door sound (D126, 23 Dec 2026, Iteration 109)

**What it is.** In the walkable town the player can sit on the bench. It is only for fun: no points, no lesson. More than
five seconds there unlocks *Lazy Boy*.

**How it works, step by step.**

1. `TownController` gets a tap in the town. If the thing hit is the bench's tap area (`TownSeatView.Owns`), it calls
   `WalkToSeat`.
2. `TownPlayerView.WalkTo` walks the figure to the front of the bench over the **NavMesh** (the map of the ground where he
   may walk).
3. On arrival `TownPlayerView.SitOn(seat)` takes over. The bench itself is not on the NavMesh, so the
   `NavMeshAgent` (Unity's walking component) is told not to move the figure (`updatePosition = false`), and
   `MoveOffWalk` moves him the last half metre and turns him round.
4. When he is in place, `CharacterWalkMotion.Sitting` becomes true and the sitting clip fades in. The first second of a clip
   is the sitting down; the rest repeats.
5. A second tap on the bench calls `ChangeSitPose`: the next of `SitCool`, `Sit`, `SitLean`. A tap anywhere else walks him
   away, and the next time he sits in another way.
6. While he sits, `TownController.Rest` counts the seconds. When they pass 5 it publishes `BenchRested`, and
   `AchievementTracker` unlocks `lazy_boy`.

**Objects and references (scene `MainMenu`).** `Town/BenchSeat`: `TownSeatView` and a trigger collider on the
`Diorama3D` layer. The object's position is where the feet go, and its blue arrow (forward) is the way he looks.
`TownInstaller` → **Seat** and `TownPlayerView` → **Motion** must be filled. `Player.fbx` holds the three clips.

**The walking areas.** Two places let the figure go where he should not:

- *An invisible step.* The NavMesh was baked over the edge of a litter pile, and **Step Height** (how high he may climb)
  was 0.75 m. Now `TownTool.KeepPileOffTheWalk` puts a **NavMeshModifierVolume** (a box that marks its inside as Not
  Walkable) round the pile, and the step height is 0.3 m. `ContentTests.TownWalk_HasNoStepsToClimb` checks the whole town.
- *The tower.* `SkyIslandTool.KeepOutOfThings` does the same for the sky island's tower, pots, step, bench and sign.
  `TowerTap` is a tap area round the tower that counts as a tap on its door.

After you move something solid in the town or on the island, bake again: select the object with the **NavMeshSurface** and
press **Bake**, or run Recreo → Tools → Tutorial → Close the sky island's tower.

**The litter.** `Town_Tidy.fbx` has 19 more pieces. They are part of each spot's mess, so `TownSpotView` hides them with
the pile once the level has a star.

**If something goes wrong.**

| What you see | Look at |
|---|---|
| He walks to the bench but does not sit | `TownInstaller` → Seat, `TownPlayerView` → Motion |
| A tap on the bench does nothing | the collider of `BenchSeat`: its layer (`Diorama3D`) and its place over the bench |
| He sits beside the bench or in the air | the position and rotation of `BenchSeat` |
| He slides or stands while seated | the clips `Sit`, `SitCool`, `SitLean` on `Player.fbx` (`ContentTests.TownBench_CanBeSatOn` checks them) |
| He climbs something again | bake the NavMesh again and run the tests |

**How to test it.** Play → the town → tap the bench, wait six seconds (the pop-up), tap it again, then tap a spot's name.

**Status.** ✅ Seen in Play on 23 Dec (taps sent by a script): sitting, changing, getting up, the achievement, the tower.
⚠️ Not on a phone; the door sound was played but not listened to; the practice room's door was not run.

### 10.37 Dropping, Retry and the town's cards: three rules to keep (Iteration 110, 23 Dec 2026)

- **A bin takes only a card that is being dragged** (`DraggableItemView.Dragging`). Unity also sends `OnDrop` for a card that was only pressed, for example a missed item on its way to its bin. A test script that calls `OnDrop` itself must drag the card first. 🧪 `BinDropTests`
- **Retry goes through `Restart()`**, which stops the finished level (`sorting.Abort()`). Otherwise End Game during the 3-2-1 reads the old level's results. ✅
- **`TownHudView.CardOpen` is a flag**, not `activeSelf`: a closing card is still active for a moment, and the path to the next spot was not drawn again. ✅

**If an "in one play" achievement does not unlock:** it needs the levels from Level 1 onwards without closing the game. `PlayStarted` clears the counters.

### 10.38 In plain words: who films what in a level (23 Dec 2026)

A level looks like one place, but it is several live pictures in layers, like a weather presenter in front of a map. Everything is 3D; each thing stands in its own empty studio, far from the others, and its own camera films it on a clear background.

| Films | Cameras | When it draws |
|---|---|---|
| The room (`Dioramas/Diorama_...`) | 1 | About 10 times a second; slower while the game is stopped |
| The bins (`ModelStage/BinRigs`) | 4, one each | Only when something changes, and at least once a second |
| The items (`ModelStage`) | 1 each: 2, 3 and 4 at a time in Levels 1 to 3, 5 in the final rush | While the item turns; then the camera is switched off and used again |
| The cat (`CatRig`) and the passer-by (`PasserByRig`) | 1 each | Only while they are on screen: she walks in place and her picture slides across |
| Everything together (`Main Camera`) | 1 | Every frame |

From back to front: the room, the passer-by, the bins, the items, the HUD. **The town and the main menu work differently:** the bins and the player really stand in the 3D town, and one camera films it all.

*Why:* a flat picture is easy to drag and drop on, and the bins stay the same size and clear in every level. *Cost:* more memory than one camera for everything, and the room's light does not fall on the bins. The developer chose to keep it (23 Dec 2026).

### 10.39 The talk with Amy (D129, 24 Dec 2026, Iteration 112)

**What it is.** After Level 3 the careless passer-by, Amy, stands in the walkable town. The player asks why she litters and answers her excuses. It is for fun and to make the player think: no points, nothing is saved, it can be played again.

**How it works, step by step.**

1. `TownInstaller` asks `TownRules.AmyIsHere`: she is there when Level 3 has a result, or when the device remembers the finished Journey (`journey.finished`). `TownController` then calls `TownAmyView.SetShown(true)`, and the hint becomes "Tap Amy to talk to her" until the player has talked to her in this visit.
2. A tap on her tap area (`TownAmyView.Owns`) or on her paper chip walks the player to `StandPoint`. On arrival `TownController` hides the town's interface (`TownHudView.SetTalking`) and calls `TalkController.Begin`.
3. `TalkController` makes a new `TalkModel`. The model only knows which step the talk is at: opening, excuse, choosing, wrong, right, giving in, bin scene, last line, over. `TalkController` reads the words and movements for that step from `TownTalkConfig` and passes them to the views.
4. `TownTalkView` writes the line letter by letter. A first tap shows the whole line, the next tap goes on. With *Reduce animations* the line is there at once.
5. At an excuse three replies come up in a random order. In the asset the **first reply is always the right one**. A wrong one goes grey with a cross, Amy says why, and it can't be picked again. The right one goes green with a tick.
6. After the last excuse the camera cuts to the bin (`TownAmyView.StartBinScene`). `AmyBinScene` moves the can, the lid and the camera by the time of Amy's own movement, so they can't run ahead of her hands.
7. After her last line, or when the close button is pressed, `TownAmyView.EndTalk` puts everything back: the player, Amy, the can (left on the ground unless `AmyBinScene.CanWasBinned` is true, `[Antigravity]` 25 Dec), the bin, the camera, the fog. `TownTalkView.ShowReplies` refreshes its 0.3 s reply guard on every redraw (including after a wrong reply), and `AudioConfig.clap` plays `SFX_Clap.mp3` on each `TalkMomentKind.Clapped` (`[Antigravity]` 25 Dec).

**Who does what.**

| Script | Kind | Its job |
|---|---|---|
| `TownTalkConfig` | Data (`Data/Config/TownTalkConfig.asset`) | every line's text key, who says it, each figure's movement and face; the letters per second |
| `TalkModel` | Model | the steps, the shuffled replies, which were tried |
| `TalkController` | Controller | runs the talk from the first line to `Ended` |
| `TownAmyView` | View (`Town/Amy`) | shows her, moves both figures and the camera, starts and ends the scene |
| `TalkFigureView` | View (`Town/Amy` and the player) | plays one figure's movements, paints its face, moves its mouth, blinks |
| `AmyBinScene` | View (`Town/Amy/BinScene`) | the can, the lid, the claps, the camera's cuts |
| `TownTalkView`, `TalkReplyView` | View (`TownCanvas/Talk`) | the paper, the name tapes, the three cards, the close button |
| `EvenLines` | helper | breaks a two-line text where both lines are about equally long |
| `TownTalkTool` | Editor | builds all of it: Recreo → Tools → Town → Build the talk with Amy |

**New concepts.**

- *Animation layers.* Unity's older `Animation` component can play clips on numbered layers, and a higher layer covers a lower one. The town's walking clips are on layer 0 and the talk's clips on layer 1, so the talk covers the walk and leaves it untouched.
- *Painted faces.* Each figure has one picture with all its faces in a grid. The front of the head has a material slot of its own. `TalkFigureView.CellTiling` works out which part of the picture that slot shows (its *tiling and offset*), and a `MaterialPropertyBlock` (section 5.29) sets it for that one figure.
- *A camera shot by priority.* `TalkShot` is a Cinemachine camera with priority 0. While they talk it gets 20, more than the town's own shot (10), so the real camera flies to it.

**Objects and references (scene `MainMenu`).**

| Object | What is on it |
|---|---|
| `Dioramas/Diorama_Menu/Town/Amy` | `TownAmyView`; children `Figure` (`TalkFigureView`), `TapArea` (a trigger on the `Diorama3D` layer), `StandPoint`, `ChipAnchor`, `TalkShot`, `View_Both`, `View_Replies`, `BinScene` |
| `…/Amy/BinScene` | `AmyBinScene`; `Bin` and `BinShadow` (in its **Only In Scene** list, saved switched off), `Can`, `ClapPlace` |
| `MenuScreens/Screen_Town/TownCanvas/Talk` | `TownTalkView`, saved switched off |
| `…/TownCanvas/SpotChips/Chip_Amy` | her paper chip |
| `TownInstaller` | the slots **Amy**, **Talk View** and **Talk Config** must be filled |

**To change something.**

- *The words:* both string tables, keys `talk.*`. `TownTalkTool` holds the same texts and writes them again when it runs, so change them there too.
- *Movements and faces:* `TownTalkConfig.asset`. The movement's name must be a clip of `PasserBy_Talk.fbx` or `Player_Talk.fbx`.
- *One more excuse:* add it to the asset (the right reply first, three replies in all, 64 letters each at most) and its texts to both tables. No game code changes, but change the 4 in `TownTalkTests.Config_HasFourExcuses_WithTextsInBothLanguages`, or that test fails.
- *A clap sound:* `AudioConfig` → **Clap**.
- After Recreo → Tools → Town → **Refresh the player figure**, run **Build the talk with Amy** again: the refresh replaces the player's model, which `TalkFigureView` points to.

**Decisions and limits.**

- She is saved switched on, so she can be seen and moved in the Editor. In the game `TownAmyView.Start` hides her unless the town has asked for her.
- The bin of the ending is there only during the ending. It appears and leaves on a camera cut, so nobody sees it pop up. The four bins at the kerb are part of the town.
- The bin's own parts cast no shadow, because the shadow map is too coarse that close. `BinShadow`, a box nobody sees, casts it.
- `TalkShot` sees 600 m far. The tutorial's sky island stands 1,000 m away in the same scene and would show in the sky.
- A reply can be picked 0.3 s after it appears, so a quick tap on the line before does not pick one unread.
- No tutorial lesson and no How to Play note: the talk is not a mechanic of a level, and the town's hint names it.
- There are no voices.

**If something goes wrong.**

| What you see | Look at |
|---|---|
| Amy is not in the town | is Level 3 finished on this save? `TownInstaller` → Amy, Talk View, Talk Config |
| A tap on her does nothing | the collider of `TapArea` and its layer (`Diorama3D`) |
| A key like `talk.2.right` instead of words | the key is missing in both string tables, or misspelt in `TownTalkConfig` (missing only in Malay: the English line shows) |
| She stands still while talking; the Console says "no movement called …" | the movement's name in `TownTalkConfig`, the clips in `TalkFigureView` → Moves |
| Her face is wrong or cut off | `TalkFigureView` → Faces, Face Slot (1), Body Top |
| The lid or the can does not follow her hands | `AmyBinScene` → Lid Degrees, Grab, Let Go; they fit the clip `BinIt` only |
| The bin stands in the town | `AmyBinScene` → Only In Scene must hold `Bin` and `BinShadow` |

**How to test it.** With Level 3 finished: Play → the town → tap Amy. Pick a wrong reply once, then the right ones to the end. Do it again and press the close button halfway. Then once in Malay and once with Reduce animations.

**Status.** ✅ Seen in Play on 24 Dec (taps sent by a script): the whole talk in English at 16:9 and in Malay at a phone's shape, closing at three moments, leaving the town, Reduce animations, a new save. 🧪 `TownTalkTests` (13). ⚠️ Not on a phone. ⚠️ Two Malay lines were replaced on 26 Dec with the developer's own (`talk.open`, `talk.1.wrong2.answer`), and Amy says "saya" and "awak", never "aku" or "kau", and the player's name tag is "Awak" (✅ seen in Play in Malay). Six wrong replies and Amy's answers were rewritten in English the same day, so that each is good advice with a wrong method (✅ seen in Play); the Malay still has the old ones. Amy's model got shoulders like the player's (the sleeves grow out of the jacket) and a rounder chin the same day (✅ seen in Play; `build_passer_by.py`, same skeleton and clips). On 26 Dec (Iteration 114) the wrong reply about the 40% target was corrected in both languages, because the target was passed in 2025 (✅ the whole talk seen in Play again).

## 11. How to Play

*Rebuilt on 22 Dec 2026 (D115). Before that it was its own scene, `HowToPlay`, with numbered steps and an item to drag; that scene is in `Archive/2026-12-22_howtoplay_scene/`.*

How to Play is a screen of the MainMenu scene (`MenuScreens` → HowToPlay, §10.12), shown over the town like Settings. It has the four bin cards (name, sentence and picture from `CategoryCatalog`), five notes (the third shows the tied bag and the stray cat, D116–D117; the fourth the passer-by, D120; the fifth the final rush, D119), the Tutorial button and Back. `HowToPlayInstaller` builds `HowToPlayController` each time the screen is shown.

- **Tutorial** → `JourneyRoute.EnterSkyIsland(true)` → the sky island. `true` remembers that the player came from here, so Skip comes back (`ReturnToHowToPlay`, then the menu opens the screen through `TakeOpenHowToPlay`).
- **Rebuild:** `HowToPlayTool` (Recreo → Tools). Running it again replaces the screen's contents.
- **Texts:** `howto.*` in both string tables. A test (`Texts_HaveNoMiddleDots`) fails if any text uses "·".

**The walkable town's house front.** `TownInstaller.homeFront` (`Town_Walk/Landmark_Home`) is saved off and switched on only while the town is open, because it showed behind the main menu.

✅ Seen in Play, 22 Dec 2026. ⚠️ The house front appearing during the camera flight into the town was not watched.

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
| `tutorial.seen` | 1 once the tutorial was finished or skipped (the first Journey then opens the town) | `PlayerPrefsTutorialProgressStore` | Yes |
| `tutorial.finished` | 1 once the tutorial was finished through its door | `PlayerPrefsTutorialProgressStore` | Yes |
| `settings.reduceMotion` | 1 when Reduce animations is on (missing = off) | `MotionSettingsService` | No |
| `settings.graphics` | 0 Low, 1 Medium, 2 High (missing = picked for the device) | `GraphicsSetting` | No |
| `settings.sixtyFps` | 1 = 60 fps, 0 = 30 (missing = on for a PC, off for a phone) | `GraphicsSetting` | No |

**Where PlayerPrefs live:** Windows build: the registry, `HKEY_CURRENT_USER\Software\DefaultCompany\Recreo`.
Editor: a separate place under `…\Unity\UnityEditor\DefaultCompany\Recreo`, so Editor progress and build
progress are separate. Web build: the browser's storage for that site. Android: the app's private storage.

**Removed items (v1.5, D45):** a device that had unlocked Recycling Guide cards for the six removed items keeps those
ids in `recyclingGuide.unlocked`; the Guide ignores ids it doesn't know, so they do no harm, and the six new items
start locked.

**To start fresh while testing:** Settings → Reset progress (and Clear leaderboard). To reset the language as well,
use **Edit → Clear All PlayerPrefs** in the Editor.

---

## 14. Tags, layers, Animator and physics

- **Tags:** none are used. Everything is found through Inspector references.
- **Layers:** since v1.5 one: `Models3D` (layer 8), for the 3D models in the model stage (section 5.9). The main
  camera leaves it out; the stage cameras and lights see only it. Since D66 also `Diorama3D` (layer 9), the dioramas'
  models: the walkable town's taps and the cursor's hover raycast only this layer (`TapFloor` and the spots' tap
  areas, section 10.14).
- **Animator:** not used; there are no Animator Controllers or parameters. All movement is done by
  `UiTween` coroutines (`Run`, `Fade`, `ScaleTo`, `Scale`, `Move`, `MoveAndScale`, `Shake`, `PulseAlpha`, and
  `MoveUnscaled` for the toast, `CountUp` for numbers), `PopupPanel` for pop-up panels, `SceneLoader` for the scene
  fade, and the small motion components `HoverFeedback`, `MenuIdleMotion` and `ListStagger`, all shaped by the `Ease`
  curves (section 3.8). No animation packages (such as DOTween) are used.
- **Physics:** no Rigidbodies. Colliders only in the walkable town: triggers that the taps' raycasts hit (`TapFloor`
  and each spot's tap areas, the pile's a convex mesh collider, Iteration 65). The play field's drag and drop goes
  through the UI EventSystem and each Canvas's GraphicRaycaster.

---

## 15. Unit tests

Run them from **Window → General → Test Runner → EditMode → Run All**. **496 tests, all passing on 26 Dec 2026** (Iteration 114: a reply in the talk may be 84 letters, 64 before; Iteration 113: no new ones; Iteration 112: +13, `TownTalkTests`; before that 483, Iteration 111: the hint card's slots, four tests of removed sentences gone; before that 486 on 23 Dec; Iteration 109: +3, the bench, no steps in the town, Lazy Boy; before that 481 the same day: the cat's drop and three throws; before that 478 on 22 Dec, +5, Iteration 103: the 3D room no larger than the screen); 473 earlier that day (+5, Iteration 98: `PasserByTests`, `ChallengeModelTests`); 468 earlier that day (+6, Iteration 96: `LevelPaceTests`); 443 earlier that day (+1, Iteration 90, D113: the Painted Cartoon style in `DioramaConfigTests`); 442 on 18 Dec 2026 (+3, Iteration 87 in Antigravity, D98 & D112: +2 `GuideMessageTests` for `WithReason`, +1 `LeaderboardTests.CanEnter_ChecksRoomAndLowestScore`); 439 earlier on 18 Dec 2026 (+1, Iteration 86 in Antigravity, D111: `DioramaConfigTests.StylisedEnvironment_SuppressesCloudShadowsIndoors_AndZeroesAllEffectsWhenOff`); 438 earlier on 18 Dec 2026 (+4, Iteration 85 in Antigravity, D110: `TactileMotionTests` covering drag tilt, urgent wiggle/pulse, grounded bin squash-and-stretch, and Collection Report stamp slam); 434 earlier on 18 Dec 2026 (+1, Iteration 84 in Antigravity, D109: `UiLookTests.CardboardFaceVariant_ProducesVariedBoundedPatternsAndHandlesNegativeIndices`); 433 earlier on 18 Dec 2026 (+1, Iteration 83 in Antigravity, D108 part 2: `UiLookTests.CrumpledWidthPicker_PicksSmallestFittingOption_AndFallsBackToLargest`); 432 on 16 Dec 2026 (Iteration 82, D108 part 1: no new test); 432 on 13 Dec 2026 (+1, Iteration 81, D97: `ContentTests.IconButtons_ShowAHandDrawnIconBesideOneShortWord`); 431 earlier on 13 Dec (+1, Iteration 80, D96: `ContentTests.BodyText_IsPatrickHand`); 430 on 12 Dec (+4, Iteration 79, D95 and D107: `TownTests.LoadingCards_SayThePlacesName`, `ContentTests.LoadingCard_IsOnTheFadeLayer_SavedOff_AndWired` and `MenuHoverLabels_AreInPatrickHand_AndPlayHasNoTooltip` among them); 426 earlier that day (+4, Iteration 78, D94: `SkillCheckSeriesTests.WithAHeadsUp_EveryRoundIsWarned_AndTheNeedleWaits`, `WithAHeadsUp_EveryRoundIsStillPlayed`, `WithoutAHeadsUp_NoRoundIsWarned` and `ContentTests.SkillCheck_HasAHeadsUp_ASlowerNeedle_AndChallengeStartsSlower`; `Levels_MatchTheDesign` and `Levels_SpawnSettingsGetHarder` now check 60 / 75 / 95 s, 13 / 11 / 9 s and 1.5 s; two `ChallengeModelTests` now expect the 11 s start of `ChallengeConfig`'s new defaults). 422 on 10 Dec 2026 (+2, Iteration 77, D93: `TownTests.MainMenuShowsJourneyAndChallengeOnceTheRecyclingCornerOpens` and `ContentTests.MainMenu_PlayGoesToTheTown_WithJourneyAndChallengeTiles_AndNoModeCard`). 420 earlier that day (+1, Iteration 76, D92's paper name strips: `ContentTests.TheBinNameChips_AreUnderTheLid_AndWired`; `Town_SpotNameChips_AreSavedAndWired` now checks the chips without the badge and the lock). 419 on 9 Dec 2026 (+2, Iteration 75, D91's name chips: `TownTests.NameChipShowsALockTheBestStarsOrTheBestChallengeScore` and `ContentTests.Town_SpotNameChips_AreSavedAndWired`; `Town_SpotTapAreas_HugThePileSignAndMarker` renamed `…HugThePileAndMarker`). 417 on 6 Dec 2026 (+4, Iteration 71, D90's hold-to-skip: `TutorialTests.HoldToSkip_CompletesOnceAfterHoldingLongEnough`, `TutorialTests.HoldToSkip_AQuickTapNeverSkips_AndAnEarlyReleaseDrains`, `TutorialTests.SkipRule_HiddenOnTheFirstJourneyUntilTheFirstLessonIsDone`, `ContentTests.Tutorial_SkipIsHoldToSkip_SavedInBothOverlays`). 413 passed on 4 Dec 2026 (+3, Iteration 69, the sky island: `TownTests.SkyIslandFromHowToPlayOpensOnceThenCountsItsLessons`, `TownTests.SkyIslandFromJourneyOpensInPlaceAndIsForgottenLater`, `ContentTests.Tutorial_SkyIsland_WalkThenDoor_SavedInTheMainMenu`). 410 passed on 3 Dec 2026 (+1 content check, Iteration 68: `TheBinLabels_StayReadable_InThePixelLook`). 409 passed earlier that day (+10 `BinContaminationTests` and +1 content check, Iteration 67, D89). 398 passed on 2 Dec 2026 (+2 content checks, Iteration 65: `Town_SpotTapAreas_HugThePileSignAndMarker` and, for the cursor set D85, `Cursors_AreImportedConfiguredAndInTheSystemsPrefab`). 396 earlier that day (+1 content check for the click ripple, D84: `Town_HasTheClickRipple_SavedPoolPrefabAndSound`). 395 earlier that day (+1 content check for the logo, D83: `MainMenu_Logo_IsTheMarkerPlate_AndItsFontIsCredited`). 394 earlier that day (+1 content check for the credits, D82: `MainMenu_HasTheCredits_WithTheRequiredCcByCredits`). 393 on 1 Dec 2026 (+15 `TutorialTests`, +3 tutorial content checks, D81). 330 tests passed on 8 Nov 2026
(the diorama: +3 `DioramaConfigTests`, +1 content check; before that +3 content checks for the editor-first changes). 323 tests passed on 4 Nov 2026 (after
D61–D64 and D65; Iteration 21 added 6 `BinFillTests` and 5 content cases). Save
the open scene first: with unsaved changes Unity asks whether to save them, and the run waits for the answer.

| Test class | Tests | Covers |
|---|---|---|
| `LevelModelTests` | 30 | order, retry, points, guide timing, misses, completion, accuracy; v1.6: ending early (3), mystery items (5), rescued items (2), the skill check multiplier (5) |
| `ItemFieldTests` | 11 | first item, gaps, the maximum on screen, expiry, held items, freed places, empty field, new settings, stop; v1.6: a frozen field, `Return` (2) |
| `SkillCheckSeriesTests` | 8 | the first round is the easiest; each round faster with a smaller zone; a press in the zone hits, outside misses; no press past the zone misses; presses between rounds ignored, the next round after the gap; every round played and the hits counted; the zone ends before 12 o'clock |
| `SkillTokenScheduleTests` | 10 | a level: no tokens for 0, one in the window's middle, still due until it appears, three spread out (2 rolls), never more than items − 1; Challenge: after 8 sorts and by chance, a cooldown, the limit per run, never at 0 chance |
| `SkillMultiplierTests` | 9 | the value for each number of hits (5 cases), an empty table, 0-point sorts don't use a sort, rounding, 1 or no sorts clears it |
| `SkillCheckTests` | 6 | starts at 12 o'clock outside the zone; one turn per sweep and wrap-around; in the zone and just outside; the zone within its limits (2 rolls); a stopped check is never perfect |
| `BinFillTests` | 6 | (D64) one item at a time, full at capacity; a full bin takes no more; fullness; capacity 0 never fills; emptying; a new capacity, and a negative one means off |
| `BinContaminationTests` | 10 | (D89) a step of dirt per wrong sort until the limit contaminates the bin; limit 0 is off; cleaning loses the batch and leaves the bin clean and empty; emptying a full bin keeps its points but not its dirt; `Soil`; `Reset` with a new limit; `LevelModel.ForfeitBatch` takes the points and counts the loss, never below 0; the mistakes list; `LevelResult` carries the numbers (the old class of that name went with the contamination rate, D47) |
| `DioramaConfigTests` | 13 | (D66, D111) Web/Android presets, per-diorama fog/refresh/picture tiling, and (18 Dec, D111, Antigravity) stylised environment indoor cloud suppression and zero-out when toggled off |
| `FreezeChargeTests` | 7 | earning after 5 in a row, a mistake restarts, the maximum, using one and its countdown, one at a time, 0 = off; the meter's progress |
| `TutorialTests` | 18 | (D81) a lesson ends when its goal happens often enough; other goals ignored; Clear Field waits for the items; retries and the pass after the tries; no limit; restart; finished; scoring (a wrong drop guides; second-try points; a rescued item's share; reset); the item field that waits for more; `FreezeCharge.Grant`; the route (from Journey, from How to Play, a level never as the tutorial); the door's achievement and practice sorts unlocking nothing; (D90) a hold completes once after the hold time, a quick tap never completes and an early release drains, Skip hidden on the first Journey until the first lesson is done |
| `TownTests` | 14 | (12 Dec, D95: each loading card's name) (D76) the town's rules and `JourneyRoute`; (D86) the sky island from How to Play opens once and counts its two lessons into the practice room, and from the first Journey opens in place and is forgotten later; (D91) what a spot's name chip shows (a lock, open, stars clamped 0–3, Challenge's best score); (D93) when the main menu shows Journey and Challenge (the same rule as the Recycling Corner) |
| `TownTalkTests` | 13 | (24 Dec, D129) the steps of the talk, a wrong reply tried again, the shuffled replies, when Amy is in the town, every line has its text in both languages and its movement in the models, even line breaks, the scene's references, the bin saved switched off, how far the camera sees, every clap counted |
| `SpawnPositionsTests` | 4 | inside the area, outside blocked areas, distance from other items, crowded fallback |
| `StreakCounterTests` | 2 | grows on first tries, restarts on a retry or reset |
| `ScoringTests` | 16 | points table, stars, `ScoreModel` |
| `LevelTimerTests` | 18 | countdown, pause, stop, time-up once, bonus, format, extra time |
| `LevelResultTests` | 5 | total, no bonus after time-up, stars ignore time, missed items; an ended level (no bonus) |
| `ChallengeModelTests` | 14 | Challenge rules, misses, difficulty steps (the drop-count test went with the contamination rate, D47); v1.6: mystery items (2), a rescued item, the skill check reward (3) |
| `LifetimeColourTests` | 9 | (since 30 Oct with a `PlayFieldConfig` made in the test, whose defaults must be the developer's stops) the timer outline's colour: white while more than half is left, yellow / orange / red at their stops, a blend between, red near the end, out-of-range values clamped |
| `ChallengeComboGoldenTests` | 15 | combo from the 6th first-try sort and its points total; active after 5 in a row with the time bonus unchanged; ended by a wrong drop, a miss, a later-try sort; no golden item before 5 sorts; the chance decides; never two at once; stays after a wrong drop, leaves when missed; golden +20 and +3 s; +30 in a combo; a golden item's mistakes cost one life and earn nothing later; a golden item lasts 60 % of a normal item, a normal item keeps its time; a golden item is never a mystery item |
| `ShuffleBagTests` | 4 | rounds, reshuffle, no repeats, empty pool |
| `RecyclingGuideTrackerTests` | 6 | unlock rules |
| `AchievementTrackerTests` | 29 | all 12 achievements; a miss breaks the streak; a retried level counts once; an ended level unlocks no finish achievement (2) |
| `LocalizerTests` | 9 | language lookup and fallback |
| `GuideMessageTests` | 1 | the hint card's reason |
| `EventBusTests` | 2 | publish / unsubscribe |
| `EaseTests` | 4 | every easing curve starts at 0 and ends at 1; out-curves start fast, `InCubic` slow; `OutBack` overshoots a little |
| `VisualEffectsTests` | 7 | (D60) no styles = none picked, an out-of-range pick kept inside the list; (D58) the picture scale with Sharper pictures on and off; toon shading off without a shader; the studio reflection's colours (ceiling brighter than floor, the set colours without soft boxes, white in the top soft box, opaque) |
| `UiLookTests` | 8 | (D59) the shadow's shape choice, the corner radius (border as drawn, at most half the shorter side, 0 without a border), texture coordinates past a picture's edge, the blur in texture units; the config ships with the effects on and has no post-processing without a profile; (18 Dec, D108 part 2, Antigravity) `CrumpledWidthPicker.PickIndex` smallest fitting option and fallback; (18 Dec, D109, Antigravity) `CardboardFaceVariant.PatternFor` alternating horizontal `flipX`, never `flipY`, bounded shade/tilt and negative index safety |
| `TactileMotionTests` | 4 | (18 Dec, D110, Antigravity) `TactileMotion` drag velocity tilt sign and clamp, urgent item wiggle symmetry and scale pulse, grounded bin squash-and-stretch phases and rest endpoints, and Collection Report rubber-stamp slam drop/impact/settle |
| `ContentTests` | 46 | (13 Dec, D96: no text or input field in Archivo Medium or Bold in any scene or prefab, Patrick Hand without a fallback font, the credits headings (seven since D129) in Permanent Marker, no "→" in the mistake row, `EvenDigits`) (12 Dec, D95: the loading card on SceneFade, saved off, wired, interactable, the PencilLine a Filled Image; D107: the hover labels in Patrick Hand, none on Play) (10 Dec, D93: no `ModePanel` in MainMenu; Play and the Journey and Challenge tiles saved and wired; the installer's Last Journey Level is `Level_3`; `menu.play`, `menu.journey`, `menu.challenge` in both tables) (10 Dec, D92: the bins' paper name strips under the lid on the thin paper, wired to BinView; the Settings → Bin names switch wired; `settings.binNames` in both tables; the town chips' slots without the badge and the lock) (9 Dec, D91: the four name chips saved and wired, each with its follower's target, camera and group, four ChipAnchors, no sign label left; the tap-area check expects no sign areas) (8 Nov, D66: the main menu's diorama rig, motion, texture, view material, post profile and config are saved and used; the FBX; the four diorama materials on a working `Recreo/3D/Diorama`; the Diorama3D layer; the diorama renderer has post-processing and is in the URP list; `RenderSettings.sun` left empty) (8 Nov, editor-first: Gameplay and Challenge each have four bin rigs, every BinView points at its rig and the scene uses the four `RT_PlayBin` textures, `HUD/FreezeButton` saved on (2 cases); Gameplay saves Level 1's background; the three list prefabs have a `CanvasGroup`) (D61–D65: Pixel Cel is in the list with its shader and a pixel size above 1, every pixel size at least 1, `M_PixelSample` and `M_LiquidFill` work; each level's bin capacity 0 / 4 / 6 (3 cases); Challenge's 8, Misses Fill Bins off, the full-bin and glow timings, `UI_Bin`'s glow, full tag, hold ring and sparkle wired, the five new text keys) (D60: the style templates work and live in ToonStyles, the pick is in the list; the main menu's four rigs, their render textures and the saved version text; every menu backdrop's saved material; no blank RawImage (a white box in Edit Mode); the folder layout) the real data (since 30 Oct also `PlayFieldConfig`'s values; since 3 Nov `VisualEffectsConfig`, its toon shader and the prefabs' shadows, and the menu look: the config and profile, the Systems slot, every menu scene's camera canvas, `MenuPostView` and `Backdrop`, the four menu bins): text in both languages, items and their pictures and 3D models, bins and their models and pictures, levels and their spawn settings, catalogs, Challenge facts, the rank titles (`RankConfig`: starts at 0, goes up, every title has text, 9 stars at most), keys in scenes; each level's skill check settings (3); (D90) the hold-to-skip saved in both tutorial overlays, its key in both languages, Skip Hold Seconds within 0.5–2 |
| `RankTitleTests` | 9 | the title at every boundary (0, 2/3, 5/6, 8/9), the rank goes up with each title, 9 stars at most |
| `NicknameRulesTests` | 14 | valid nicknames; wrong lengths, empty and spaces only rejected; symbols rejected; trimming before the length check |
| `LeaderboardTests` | 15 | order and rank; top 10; one row per nickname ignoring case; a worse or equal score ignored; both tie rules; 0 ignored; JSON round trip; damaged saves; joining (Journey not finished, no nickname, placed and saved, not placed and not saved) |
| `PersonalBestsTests` | 10 | a first finish with points is a new best (without points it isn't); a worse result never lowers a best; total and stars kept separately; an equal total isn't new; nothing saved when nothing changes; the star total; reset; the saved text written and read back, damaged parts skipped |

Tests use `TestData` (makes in-memory items and levels), `FakeText` (in-memory string tables) and in-memory
stores, so they never touch PlayerPrefs or scenes. `ContaminationTests` and `BinContaminationTests` (16 tests) were
archived with the contamination rate in v1.5 (D47). **Not covered by unit tests:** views, scene wiring, layout,
and anything you can only see. Those need the Play Mode checks in each section.

---

## 16. General debugging guide

**v1.6 extras, quick checks.**
- *No skill check token:* check the level's Skill Tokens (0 = none) and that the window (From / To) falls inside the
  level; in Challenge it needs 8 sorts, luck (1 in 4) and the 20 s cooldown. Both installers need their Skill Token
  and Skill Panel slots. Make the check easier while testing: `PlayFieldConfig` → First / Last Zone Degrees 150.
- *The game stays frozen after a skill check:* the overlay restores `Time.timeScale` when it closes and when the level
  or run ends (`Reset`); if a script error stopped it halfway, the Console shows it.
- *Never a mystery item:* none in Level 1; in Challenge only after 5 sorts. Set Mystery One In to 1 in
  `ScoringConfig` / `ChallengeConfig` to see one every time (set it back to 8).
- *The Freeze button never appears:* `HudView.freezeButton` must be assigned (both scenes); Freeze Max Charges 0
  turns it off; a wrong drop or a miss restarts the count. F does nothing while paused, or in the Editor until you
  click the Game view.
- *A missed item can't be tapped:* only the first time it runs out, and only before it lands (1.1 s). If the whole
  level ends early with an item still flying, the miss is counted when it lands.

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
| A bin's label shows the wrong look, or is blank | the bin's name and picture are on the 3D model's label face (D88): check the category's Bin Label Marker and Bin Label Stencil in `CategoryCatalog`, and that the Marker PNG sits next to the FBX; section 5, *The bin labels on the 3D bins* |
| A pop-up panel appears with no animation | it has no `PopupPanel`, or its `CanvasGroup` is missing | section 3.8 |
| A pop-up panel stays see-through, or its card stays small | its `PopupPanel.card` is empty, or the coroutine was stopped because a parent was switched off | assign **Card**; open the panel with `PopupPanel.SetOpen` |
| The screen stays dark after a click, or clicks do nothing for a moment | the scene fade is running (0.5 s); if it never ends, the scene name is not in Build Settings (Console error) | section 3.4 |
| A row of buttons looks shifted to the right, or one sticks out of its card | the buttons are wider than their layout group | widen the group (section 2, layout components) |
| A button jitters, or grows on hover more than others | two `HoverFeedback` components on one button | keep one (section 10.4) |
| Items don't appear, or never vanish | the countdown hasn't finished, the game is paused, or a slot on the installer is empty | section 5.16 |
| Items are suddenly huge or tiny, don't spin, or the outline looks different | a value in `PlayFieldConfig` was changed (perhaps during Play Mode, where asset changes stay) | Recreo → Configuration → Items & 3D → Reset to defaults, or set the field back (section 4.1) |
| Console: `ModelStage: no PlayFieldConfig is assigned` | the scene's `ModelStage` has an empty Config slot (it then uses the defaults) | drag `Data/Config/PlayFieldConfig.asset` into it |
| Items are flat pictures, or bins flat colours | the scene's `ModelStage` isn't assigned (`ItemLayerView.stage`, each `BinView.stage`), or the item or category has no model | section 5.9 |
| Models white or pink, no shadows, or a Configuration switch changes nothing | the toon shader, the prefab's `Body/Shadow`, or the scene `ModelStage`'s Effects slot | section 5.24 |
| Console: `ModelStage: no VisualEffectsConfig is assigned` | the scene's `ModelStage` has an empty Effects slot | drag `Data/Config/VisualEffectsConfig.asset` into it |
| Black Game view, endless "Blitter is already initialized" errors | URP failed to start once in this session (4 Nov: a camera drawn during a script reload) | find the first error in Editor.log; fix it, then recompile (or restart Unity) to reset URP |
| White boxes in Edit Mode | an enabled RawImage with no texture and no material (ContentTests names it) | give it its texture or material, or switch it off in the scene |
| A toon style looks wrong or pink | its template material in Art/Materials/ToonStyles, or the shader failed in this Unity version | pick another style; check the template's shader in the Inspector |
| A menu screen without shadows, backdrop or post-processing | `Systems.prefab` → Ui Look empty, a switch off, or the scene not set up | section 10.10; Recreo → Tools → Apply menu look to open scene |
| A 3D model shows its back, or is pink | the stage's yaw values changed (items 200, bins 180); pink = a material lost its shader (re-extract, URP Lit) | section 5.9 |
| A big white box over the bins in the Editor | `UI_Bin`'s `Body/Model` was left switched on (it must start off; `BinView.Setup` turns it on) | section 5.9 |
| A bin's lid never opens | the FBX's hinge isn't named `LidHinge` or `<NAME>_LidHinge`; or Reduce animations is on and you expected motion | section 5.9 |
| Items don't spin | the game is paused, the item is held, or Reduce animations is on | section 5.9 |
| The models also appear somewhere on screen | the main camera's culling mask includes `Models3D` | section 5.9 |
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
| The mouse shows the Windows arrow, not the kraft cursors | CursorConfig → Use In Editor is off (Editor only), or the Systems prefab's `CursorService` has no Config | section 10.18 |
| A tap behind a litter pile walks the player to the pile | the spot's tap areas are out of date | Recreo → Tools → Town → Fit spot tap areas; section 10.14 |
| Something changed by mistake | — | `git restore <file>` puts back the last committed version |

**Useful habits:** keep the Console open while playing (errors show in red); select a GameObject while
playing to see its live values in the Inspector; run the unit tests after every code change.

---

## 17. Change log for this file

| Date | What changed in the game | Files | Notes |
|---|---|---|---|
| 2026-12-26 | **Iteration 114: the characters repaired and lighter, the 2025 recycling rate, v0.9.8** (sections 10.6, 5.32, 10.32, 10.35, 10.39): clean chins, plain ears, even light, the cat's new body and eyes; Level 1's fact and Amy's fourth excuse use 40.99% for 2025 | `build_player.py`, `build_passer_by.py`, `build_stray_cat.py`, `trim_hidden.py` (new), the three FBX files and their pictures, both string tables, `TownTalkTool`, `TownTalkTests` | 496/496; the talk and the cat seen in Play; ⚠️ not in a build, not on a phone |
| 2026-12-22 | **The cat's third version (D116): fat, looks where he runs, a real trot and gallop** (section 10.32) | `CatView`, `CatController`, `CatTool`, `build_stray_cat.py`, `animate_stray_cat.py` (new) | 462/462 tests; filmed in Play |
| 2026-12-26 | **Iteration 113: Amy's model and the words of the talk, v0.9.7** (sections 10.6, 10.39) | `build_passer_by.py`, `PasserBy.fbx`, `PasserBy.png`, `PasserBy_Faces.png`, both string tables, `TownTalkTool`, the `VersionLabel` in `MainMenu`. No script of the game changed |
| 2026-12-25 | **`[Antigravity]` Iteration 112 (D129) polish, v0.9.6 builds & push: clap SFX accepted, dialogue polish, two cutscene edge cases, Windows + Android v0.9.6 built** (section 10.39) | New: `Audio/SFX/ElevenLabs/SFX_Clap.mp3`. Changed: `AudioConfig.asset` (`clap`), `TownTalkView`, `AmyBinScene`, `TownAmyView`, `TownTalkTool`, `StringTable_en`, `StringTable_ms`, `Audio/SFX/ElevenLabs/SOURCE.md`, `REPORT_CHANGES.md` | 496/496 tests; 0 console errors; `SFX_Clap` accepted; `Builds/Windows_v0.9.6` rebuilt + `Builds/Android_v0.9.6/Recreo_v0.9.6.apk` built (⚠️ APK not on a phone yet); committed & pushed `v0.9.6` |
| 2026-12-24 | **Iteration 112 (D129, part 2): the talk with Amy in the walkable town** (new section 10.39; sections 3.3, 3.5, 5, 15) | New: `TownTalkConfig`, `TalkModel`, `TalkController`, `TownAmyView`, `AmyBinScene`, `TalkFigureView`, `TownTalkView`, `TalkReplyView`, `EvenLines`, `TownTalkTool`, `TownTalkTests`. Changed: `TownController`, `TownInstaller`, `TownRules`, `TownEvents`, `TownHudView`, `TownPlayerView`, `GameAudio`, `AudioConfig`, `TextKeys`, both string tables, `MainMenu.unity`, `ContentTests` | 496/496 tests; played by script in the Editor; ⚠️ not on a phone |
| 2026-12-24 | **Iteration 112 (D129, part 1): the credits have an Animation section (Mixamo by Adobe)** (section 10.15). The figures got a face slot, new clips and finger joints, used since part 2 | `CreditsTool`, `TownTool` (`DressPlayer` fills every material slot), `PasserByTool`, both string tables, `MainMenu.unity`, `ContentTests` | 483/483; the credits seen in the Editor; nothing else changes in the game |
| 2026-12-24 | **Iteration 111 (D128): the hint card stops the game, once per item per level; the results' mistakes have pictures and scroll; version 0.9.5** (sections 5.5, 5.6, 5.12, 5.13, 5.31, 15) | `HintController`, `MistakeRowView` (new), `HintView`, `GuideMessage`, `ItemFieldPresenter`, `SortingController`, `ChallengeController`, `TutorialController`, `ResultsView`, `LevelFlowController`, `BinView`, `UI_HintPanel`, `UI_MistakeRow`, `UI_ResultsPanel` | Friends' feedback; 483/483; ⚠️ not on a phone |
| 2026-12-23 | **Iteration 110: five bugs fixed, a lighter game, Claude in the credits (D127), version 0.9.4** (sections 3.3, 10.6, 10.15, 10.30, 10.31, 10.37) | `LevelFlowController`, `BinView`, `DraggableItemView`, `TownHudView`, `MenuBinView`, `ModelStage`, `DioramaRig`, `CreditsTool`, `DioramaConfig.asset`, `MainMenu.unity`, sound and cardboard import settings, `BinDropTests` (new) | 486/486 tests; played by script in the Editor; ⚠️ not on a phone |
| 2026-12-23 | **Iteration 109 (D126): a bench to sit on, Lazy Boy, a more detailed town, closed walking areas, a door sound; version 0.9.3** (sections 3.3, 3.5, 8.1, 10.6, 10.36) | `TownSeatView` (new), `TownPlayerView`, `CharacterWalkMotion`, `TownController`, `TownInstaller`, `TownPathView`, `TownEvents`, `TutorialEvents`, `SkyIslandController`, `TutorialController`, `GameAudio`, `AudioConfig`, `AchievementIds`, `AchievementTracker`, `TownTool`, `SkyIslandTool`; `MainMenu.unity`, `UI_AchievementRow` | 484/484 tests; ⚠️ not on a phone |
| 2026-12-23 | **Iteration 108: version 0.9.2 and its builds** (section 10.6). How to build from a terminal added; the number of scenes corrected to 3 (How to Play has been a panel of MainMenu since D115) | `ProjectSettings`, `MainMenu.unity` (the label). No mechanic or script changed | 481/481 tests; the Windows build starts; ⚠️ the APK not on a phone |
| 2026-12-23 | **Iteration 107 (D125 part 2): 29 more items reshaped, eight new names** (the item pictures part of the Recycling Guide section) | 29 `Item_*.fbx`, their textures, five materials, all 36 item pictures, `StringTable_en`, `StringTable_ms`, `use_items.py`, `paint_used_items.py`, `paint_labels.py`. No mechanic or script changed. `Challenge.unity`: the clock behind the rules card says 1:30, not 1:00 | 481/481 tests; seen in Play |
| 2026-12-23 | **Iteration 106 (D125): four items that look used** (the item pictures part of the Recycling Guide section) | Four `Item_*.fbx` and their pictures, `T_Diaper_Print`, `T_ToiletRoll_Outer`, `ToiletRoll_Inner.mat`, `Tissue_Paper.mat`, `MenuLookTool.RenderItemPictures(ids)`, `build_used_items.py`, `paint_used_items.py`. No mechanic changed | 481/481 tests; three of the four seen in Level 3 in Play |
| 2026-12-23 | **Iteration 105 (D124): no more gliding, a faster cat who can drop from above, several throws, and the ending card** (sections 5.12, 10.32, 10.35) | `CatRun`, `CatController`, `CatView`, `PasserByWalk`, `PasserByView`, `CharacterWalkMotion`, `SortingController`, `ChallengeController`, `LevelFlowController`, `JourneyEndView` (new), `GameplayInstaller`, `PlayFieldConfig`, `LevelData`, `ChallengeConfig`, both string tables, Gameplay scene | 481/481 tests; seen in Play |
| 2026-12-22 | **Version 0.9.1, Iteration 104:** the sources on four Recycling Guide descriptions corrected (section 10.27) | `StringTable_en`, `StringTable_ms`, `MainMenu.unity`, `ProjectSettings` | 478/478 tests; two cards seen in Play; the Windows build starts |
| 2026-12-22 | **Version 0.9** (Player Settings 0.9, Android code 16; the main menu's saved version text `v0.9`), Iterations 90–103 | `ProjectSettings`, `MainMenu.unity` | 478/478 tests |
| 2026-12-22 | **Iteration 103 (D105): the levels' 3D room no larger than the screen, on a PC too** (section 10.31) | `DioramaConfig` (`HeightFor`, `WidthOf`), `DioramaRig`, `DioramaConfigTests` | 478/478 tests; measured on the laptop's two graphics chips |
| 2026-12-22 | **Iteration 102 (D105): measured on a Galaxy S25; the levels' stutter at High fixed** (section 10.31) | `DioramaConfig` (`PresetFor`, Medium without edge smoothing), `FrameBench`, `DioramaConfigTests` | 473/473 tests; measured before and after on the phone |
| 2026-12-22 | **Iteration 101 (D123): a calm cutting mat behind Challenge** (section 6.5) | `TX_CuttingMat.png` (new), `draw_cutting_mat.py` (new), Challenge scene | 473/473 tests; seen in Play |
| 2026-12-22 | **Iteration 100 (D122): no "!" over the town's spots, and a new cat on the fridge** (sections 10.14 and the lighter scenes) | `TownSpotView`, `TownController`, `TownTool`, `TownTapAreaTool`, `ContentTests`, `fridge_cat.py` (new), `optimise_dioramas.py`, `Diorama_Menu.fbx`, `TX_FridgeCat.png`, `DIO_CatFur.mat`, MainMenu | 473/473 tests; seen in Play |
| 2026-12-22 | **Iteration 99 (D121): the playable boy, with bones, a jog, a stance and a pocket idle** (sections 5.32, 10.14) | `CharacterWalkMotion` (rewritten), `TownTool`, `SkyIslandTool`, `TownConfig`, `Diorama.shader` (Ink pass), `build_player.py` (rewritten), `Player.fbx`, `Player.png`, MainMenu | 473/473 tests; seen in Play |
| 2026-12-22 | **Iteration 98 (D120): the careless passer-by; the bag, the cat and her in Level 3 and Challenge** (sections 3.3, 10.35, 11; 18 lessons, 20 steps with the sky island) | `PasserByWalk`, `PasserByController`, `PasserByView`, `PasserByTool`, `PasserByTests` (new); `ChallengeController`, `ChallengeModel`, `ChallengeConfig`, `ChallengeInstaller`, `SortingController`, `ItemFieldPresenter`, `CatTool`, `BagTool`, Level 3 | 473/473 tests; see 10.35 for what was seen |
| 2026-12-22 | **Iterations 96–97 (D118, D119): longer levels that start easy, a gentler Challenge, the final rush in Level 3** (sections 3.3, 10.34, 11; 17 lessons, 19 steps with the sky island) | `LevelData`, `LevelModel`, `SortingController`, `StreakView`, `GameplayInstaller`, `TutorialController`, `TutorialTool`, `HowToPlayTool`, `LevelPaceTests` (new), Levels 1–3, `ChallengeConfig` | 468/468 tests; see 10.34 for what was seen |
| 2026-12-22 | **Iteration 95 (D117): the tied bag in Level 1** (sections 3.3, 10.33, 11; the tutorial now has 16 lessons, 18 steps with the sky island) | `BagController`, `BagView`, `BagTool` (new); `ItemField`, `ItemFieldPresenter`, `SortingController`, `TutorialController` and others (Iteration 95) | 462/462 tests; see 10.33 for what was seen |
| 2026-12-22 | **Iteration 94 (D116): the stray cat in Level 2; flagship phones start at High and 60 fps** (sections 3.3, 10.31, 10.32; the tutorial now has 15 lessons, 17 steps with the sky island) | `CatRun`, `CatController`, `CatView`, `CatTool` (new); `SortingController`, `ItemFieldPresenter`, `TutorialController`, `ModelStage`, `GraphicsSetting` and others (Iteration 94) | 460/460 tests; see 10.32 for what was seen |
| 2026-12-22 | **Iterations 92–93 (D115, D105): How to Play as a menu screen, minor fixes; Graphics quality, 60 fps and bins drawn only when they change** (sections 9, 10.31, 11, 13) | `GraphicsSetting`, `FrameBench`, `GraphicsQualityTool`, `HowToPlayTool` (new); `ModelStage`, `DioramaRig`, `DioramaConfig`, `Bootstrap`, `SettingsView`, `SettingsController`, `MenuScreens`, `JourneyRoute`, `HowToPlayController`, `TownInstaller`; `MainMenu.unity` | Seen in Play on the PC, measured on a built-in graphics chip; Android not tried |
| 2026-12-22 | **Iterations 90–91 (D113, D114): the Painted Cartoon environment style, the calmer town and lighter 3D scenes** (section 10.30) | `Diorama.shader`, `DioramaConfig`, `DioramaRig`, `MenuBinView`, `TownSpotView`, `TownTool`, `MenuLookTool`, both scenes, all diorama and town models | Seen in Play on the PC; Android not tried |
| 2026-12-19 | **[Antigravity] Iteration 89 (D100 / item 10, F4): glass, plastic & metal comic shading, Malaysian print art, 6 polished item FBXs + fixed kitchen stools, shader hatching cleanup & 5 playtest UI/flow fixes** (section 10.29). Upgraded toon shaders & 23 materials for distinct glossy glass, frosty clear plastic, and comic-chrome metal; removed item/bin hatching and dialed diorama hatching to `0.14`; replaced 3 paper textures with readable Malaysian print art; polished/rebuilt 6 item FBXs + connected red kitchen stools in `Diorama_Kitchen.fbx` (Blender 5.2.5 LTS, originals archived); re-rendered all 36 item PNGs; added 3-star Town spot card copy/button, HUD hide on Results, bin prompt suppression during Empty/Clean chalkboard, cycling replay facts, high-contrast streak callout, and larger mistake rows | New `polish_f4_bottles.py`, `build_f4_pilot.py`, `T_{Shampoo_Body,DrinkCan_Paint,SoySauce_Label}.png`; changed `ToonCelInk`, `ToonPixelCel`, `Toon`, `Diorama` shaders, `DioramaConfig.cs`/`.asset`, 23 `.mat`, 3 print PNGs, 7 FBXs, 36 item PNGs, `kitchen_props.py`, `TextKeys.cs`, `TownController.cs`, `HudView.cs`, `LevelFlowController.cs`, `ChallengeController.cs`, `BinView.cs`, `BinFillController.cs`, `StreakView.cs`, both string tables, `UI_ResultsPanel.prefab` | 442/442 Edit Mode tests; 0 errors; item PNGs & stool close-up verified; ⚠️ live Play check of 5 UI/flow tweaks pending |
| 2026-12-18 | **[Antigravity] Iteration 88 (D99 / item 9): ElevenLabs audio overhaul, 5 per-level bespoke soundtracks, Pause low-pass muffle, rising skill-check pitch, Score Fly, Credits update & 8 playtest video bug fixes** (sections 10.28, 15). Replaced Kenney SFX & MintoDog music (archived) with 33 ElevenLabs SFX, `AMB_TownDay.mp3`, and 5 bespoke 60 s `music_v2` soundtracks (`MUS_MenuTown`, `MUS_Level1_Campus`, `MUS_Level2_Kitchen`, `MUS_Level3_GotongRoyong`, `MUS_Challenge`, Starter plan `composition_plan`, gradual intros, `-15 LUFS`, Streaming/Vorbis 0.7). Added per-level music routing (`LevelStarted`, `AudioConfig.MusicForLevel`), `PitchedSfxSource` (ascending skill-check pitch), `MusicSource` + `AudioLowPassFilter` (Pause muffle), quiet loading cards & Sky Island (`ISceneLoader.IsTransitioning`), `3-2-1-GO!` music drop, `ScoreFlyView` star flight, updated Credits, 4 PhysX convex hulls, and 8 playtest video bug fixes | New `Audio/SFX/ElevenLabs/SFX_*.mp3` (33), `AMB_TownDay.mp3`, `MUS_*.mp3` (5), `TownAmbienceView.cs`, `ScoreFlyView.cs`, `Hull_Mess_*.asset` (4); changed `AudioConfig.cs`/`.asset`, `AudioService.cs`, `GameAudio.cs`, `GameplayEvents.cs`, `LevelFlowController.cs`, `PauseController.cs`, `SceneLoader.cs`, `SkyIslandView.cs`, `TownPlayerView.cs`, `TownHudView.cs`, `TownTapAreaTool.cs`, `DraggableItemView.cs`, `BinView.cs`, `TutorialOverlayView.cs`, `CreditsTool.cs`, `Systems.prefab`, `UI_AudioSettings`, `UI_GuideCard`, `UI_Bin`, `MainMenu`/`Gameplay`/`Challenge`, both string tables, `SOURCE.md` | Verified across 3 playtest videos + live developer audition (0 errors/warnings); accepted (*"Alright that sound much more better"*); 442/442 |
| 2026-12-18 | **[Antigravity] Iteration 87 (D98 / item 8 F6 + D112): item names, sorting reasons, SWCorp Act 672 source notes, Nano Banana Results tally slip & padded comic-ink stars, Town Spot Card, cardboard HUD multiplier badge, centered skill-check hint & Challenge-only multi-player nickname flow** (sections 10.27, 15). Enlarged `UI_ItemCard/Bubble` (`360×74`, `2.2 s`), added `GuideMessage.WithReason` inside dark `FloatPill` (widened & lifted `+155 px` above `FullTag` when `Holdable`), added SWCorp Act 672 source notes to 4 look-alike items, added `Cb_ResultsSlip` 2-column Results table + padded `Cb_StarFilled`/`Cb_StarEmpty` (removing clipped `UI.Outline`), upgraded Town `SpotCard` (`SpotStars` + taped paper + green CTA), put HUD multiplier (`×{0} ({1})`) on gold cardboard `MultiplierChip`, centered `[Space] or tap` in `UI_SkillCheckPanel`, cleaned `UI_NicknamePanel`, and moved nickname prompt to qualifying Challenge runs only (`LeaderboardModel.CanEnter`) | New `Art/UI/Cardboard/Cb_{ResultsSlip,StarFilled,StarEmpty}.png`; changed `GuideMessage.cs`, `SortingController.cs`, `ChallengeController.cs`, `TutorialController.cs`, `BinView.cs`, `DraggableItemView.cs`, `HudView.cs`, `LevelFlowController.cs`, `LeaderboardModel.cs`, `ResultsView.cs`, `TownHudView.cs`, `TownController.cs`, `GuideMessageTests.cs`, `LeaderboardTests.cs`; prefabs `UI_ItemCard`, `UI_Bin`, `UI_NicknamePanel`, `UI_ResultsPanel`, `UI_SkillCheckPanel`; scenes `MainMenu`, `Gameplay`, `Challenge`; both string tables | Seen in Play by Antigravity (6 shots, Malay & English, 0 errors); accepted by developer; 442/442; ⚠️ Challenge end card & phone not captured separately |
| 2026-12-18 | **[Antigravity] Iteration 86 (D111): Illustrated Comic Ink 3D environment shader + 3 zero-cost indie tricks** (sections 10.26, 15). Upgraded `Diorama.shader`, `DioramaConfig`, and `DioramaRig` with crisp cool-tinted cutout cast shadows, single-direction `-42°` anti-aliased ink hatching (and optional `Halftone Mix` halftone dots) inside cast/core shadows, bold `1.65×` surface-tinted ink outlines, rim highlights, sketchbook paper tooth, vertical height gradient (`_DioGroundY`), and outdoor-only cloud wash (`0` indoors, paused on Reduce animations), live under Configuration → Visual Effects. Added `DioramaVertexAoPostprocessor` (import-time vertex AO across 6 diorama FBXs) and `SplitToning` + `0.16` `Vignette` on 5 `DioramaPost_*.asset` Volume profiles | New `Editor/DioramaVertexAoPostprocessor.cs`, `MOCK_PRESENTATION_GUIDE.md`; changed `Art/Shaders/Diorama.shader`, `DioramaConfig.cs` / `.asset`, `DioramaRig.cs`, `DioramaConfigTests.cs`, 5 `DioramaPost_*.asset` Volume profiles | Seen in Play by Antigravity (`MainMenu`, `Town`, `Campus`, `Practice`; 0 errors); accepted by developer; 439/439; ⚠️ `Kitchen`/`GotongRoyong`/`Practice` post-AO, `Halftone Mix > 0`, phone not seen |
| 2026-12-18 | **[Antigravity] Iteration 85 (D110): Batch 2 tactile game feel + Freeze button cardboard integration** (sections 10.25, 15). Added `TactileMotion` (+4 tests) for velocity drag tilt (±16°), last-2-seconds urgent item shiver/pulse, grounded bin squash-and-stretch + colour-matched `UIParticle` sparkle bursts, and Collection Report rubber-stamp slam + card thud (all respecting Reduce animations). Upgraded `LiquidFill.shader` and `ScrapbookPolishTool` so the Freeze button's icy fill hugs `Cb_Button_Square` with creases/outline/bottom lip intact, vertical frost gradient, smooth wave crest, subtle ready sheen, frost-white outlined snowflake, and tight 1.13× cardboard-shaped frost rim (`Gameplay.unity`, `Challenge.unity`, `PlayFieldConfig.asset`) | New `Scripts/Features/Gameplay/Model/TactileMotion.cs`, `Tests/EditMode/TactileMotionTests.cs`; changed `DraggableItemView.cs`, `ItemFieldPresenter.cs`, `BinView.cs`, `ResultsView.cs`, `Art/Shaders/LiquidFill.shader`, `Editor/ScrapbookPolishTool.cs`, `Editor/CrumpledCardboardTool.cs`; `PlayFieldConfig.asset`, `Gameplay.unity`, `Challenge.unity` | Seen in Play by Antigravity (Gameplay drag tilt, bin squash + sparkles, Results stamp slam, Freeze ready 100% & charging 55%; 0 errors); tactile feel accepted by developer; 438/438; ⚠️ Challenge Freeze, running countdown, Reduce animations live, phone not seen |
| 2026-12-18 | **[Antigravity] Iteration 84 (D109): Batch 1 UI scrapbook & visual polish** (sections 10.24, 15). Un-stretched Recycling Guide category tabs (`CrumpledWidthPicker` on half-scale `Cb_Plate_*` sprites), dark sepia ink silhouettes on locked Recycling Guide cards and locked Detail Popup, horizontal-only `CardboardFaceVariant` (`BaseMeshEffect`, defect 69 fixed after removing `flipY`) across guide cards/tabs and achievement/leaderboard rows, and cream masking tape (`FactPanel`, `MistakesPanel`) + dark ink outlines and hand-stuck tilts on `UI_ResultsPanel` stars (`ScrapbookPolishTool`) | New `Scripts/Features/Common/CardboardFaceVariant.cs`, `Editor/ScrapbookPolishTool.cs`; changed `Editor/CrumpledCardboardTool.cs`, `GuideCardView.cs`, `RecyclingGuideController.cs`, `RecyclingGuideView.cs`, `AchievementsView.cs`, `LeaderboardView.cs`, `Tests/EditMode/UiLookTests.cs`; prefabs `UI_GuideCard`, `UI_AchievementRow`, `UI_LeaderboardRow`, `UI_ResultsPanel`; scene `MainMenu.unity` | Seen in Play by Antigravity (Recycling Guide Paper & Plastic+Metal, locked Detail Popup, Achievements, Results + Report; 0 errors); accepted by developer ("Yes it look good"); 434/434; ⚠️ Leaderboard rows, Malay tabs, phone not seen |
| 2026-12-18 | **[Antigravity] Iteration 83 (D108, part 2): the rest of the crumpled cardboard UI** (sections 10.11, 10.23, 15). Generated and cut the remaining 12 Nano Banana images (sheets B–E, cards 1–8) into 32 grey PNG sprites (`Cb_Chip_*`, `Cb_Plate_*`, `Cb_Paper_*`, `Cb_Card_*`); added `CrumpledWidthPicker` for fixed-width title plates, hover tooltips and the town hint bar; extended `CrumpledCardboardTool` to wire all remaining in-scope cards, chips, badges, rows, plates, logo plate, tooltips, hint bar, paper panels and `GuideCardView` / `LeaderboardRowView` runtime colours (56 changes across 10 prefabs and 4 scenes). Fixed defect 68 (`MainMenuCanvas/TitlePlate` 1.5× size blow-up from `ContentSizeFitter`) | New `Scripts/Features/Common/CrumpledWidthPicker.cs`, `ArtSource/UI/D108/D108_{B,C,D,E}_*.jpg` + `D108_Card_*.jpg` (12), `Art/UI/Cardboard/Cb_{Chip,Plate,Paper,Card}_*.png` (32); changed `Editor/CrumpledCardboardTool.cs`, `Editor/CardboardKitTool.cs`, `Tests/EditMode/UiLookTests.cs`; 10 UI prefabs; scenes MainMenu, Gameplay, Challenge, HowToPlay | Seen in Play by Antigravity (MainMenu, Recycling Guide, Achievements, Town, Gameplay HUD, Results + Report; 0 errors); accepted by developer; 433/433; ⚠️ Challenge, HowToPlay, Pause, Nickname, Confirm, SpotCard, Feedback, Malay, phone not seen |
| 2026-12-16 | **Iteration 82 (D108, part 1): the crumpled cardboard buttons** (sections 2, 7, 10.11, the new 10.23, 15). Every button and tick box whose face was the kit's box or card shows crumpled cardboard, one picture per size (cut from the developer's Nano Banana 3 sheet A, take 2), drawn Simple and tinted (boxes keep their tints, cards get the kraft tint); the guide's tabs swap to the square with a kraft `closedTabColor`; the kit's word colours know the new pictures | New `Editor/CrumpledCardboardTool.cs`, `ArtSource/UI/cut_d108_sheet.ps1`, `Art/UI/Cardboard/Cb_Button_*.png` (13); changed `CardboardKitTool.cs`, `UiKitTool.cs`, `RecyclingGuideView.cs`; prefabs `UI_PausePanel`, `UI_ResultsPanel`, `UI_NicknamePanel`; scenes MainMenu, Gameplay, Challenge, HowToPlay | Seen in Play: main menu, Settings; accepted by the developer ("Looks good"); 432/432 |
| 2026-12-13 | **Iteration 81 (D97): icon buttons and the hand-drawn icon set** (sections 2, 10.11, 10.14, 10.20, 10.21, the new 10.22, 15). A hand-drawn icon beside one short word on the pause card, its Back, the Results row (Next's icon chosen at run time), Settings' Progress and Scores and How to Play's Tutorial, one width per group; How to Play on the main menu the "?" with a hover label; 20 icons cut from the developer's Nano Banana 3 sheet; every button word a tint of its button's colour and, after the look check, in Permanent Marker as written; the town chips' stars dark gold on the paper, no ink pill. Defect 67 (the icon order after a prefab save) fixed with Reverse Arrangement. 432/432 | `IconButtonTool` (new), `ResultsView`, `LevelFlowController`, `ChallengeController`, `SettingsView`, `TownSpotChipView`, `UiKitTool`, `CardboardKitTool`, `TownChipTool`, `GuideScreenTool`, `SkyIslandTool`, `TownTool`, `MenuPlayTool`, `TutorialTool`, `ContentTests`; `cut_icon_sheet.ps1`; 20 icons; 4 prefabs, 4 scenes, both string tables | Seen in Play by Claude (English); accepted ("Looks good"); ⚠️ Malay, the Results card, a phone not seen |
| 2026-12-13 | **Iteration 80 (D96): body text in Patrick Hand** (sections 2, 5.8, 5.31, 10.11, 10.15, the new 10.21, 15). Every text in Archivo Medium or Bold (121, and the nickname field) is Patrick Hand, 15 % bigger with Line Spacing −30, bold drawn; the credits' headings Permanent Marker; the mistake row "{0}: {1}"; even-width digits on the HUD's clock and score and the Results' total; no fallback font (it broke bold text); three labels moved clear of their neighbours. Button labels (Archivo ExtraBold) and titles unchanged | `EvenDigits.cs` (new), `HudView.cs`, `ResultsView.cs`, `Editor/BodyFontTool.cs` (new), `UiKitTool.cs`, `GuideScreenTool.cs`, `CreditsTool.cs`, `TownChipTool.cs`, `TownTool.cs`, `CardboardKitTool.cs`, `ContaminationTool.cs`, `ContentTests.cs`; 13 prefabs, 4 scenes, both string tables, `PatrickHand SDF.asset` | Seen in Play by Claude (Malay and English); accepted ("Looks good"); ⚠️ the Results with mistakes, How to Play, the nickname panel and a phone not seen |
| 2026-12-12 | **Iteration 79 (D95, the beta's F3): the loading card; (D107) the main menu's hover labels in Patrick Hand** (sections 3.3, 3.4 with the new *The loading card*, 10.1, 10.20, 15). Moves into a level and back to the town pass a card on the dark fade (the place's name on torn paper, a pencil line, "Tap to start"); the 3-2-1 waits for the tap through `WhenRevealed`. The hover labels are Patrick Hand 24 pt on cards fitted to their word; Play has none | `LoadingCard.cs`, `LoadingCardView.cs`, `LoadingCards.cs`, `SceneLoader.cs`, the controllers and installers that pass a card, `LoadingCardTool.cs`, `MenuTooltipTool.cs`, `MenuPlayTool.cs`, `CardboardKitTool.cs`, `UiKitTool.cs`, `TextKeys.cs`, `TownTests.cs`, `ContentTests.cs`; `Systems.prefab`, `MainMenu.unity`, both string tables | Seen in Play by Claude; accepted ("Looks good"); the pencil line became the developer's Nano Banana 3 stroke, grain kept, later that day |
| 2026-12-12 | **Iteration 78 (D94, the beta's F2): the skill check's heads-up and a gentler pace** (sections 3.3, 3.5, 4, 5.4, 5.8, 5.20 with the new *The heads-up before each round*, 5.28, 6.2, 6.4, 15). Every skill check round (the full bin's one round too) starts with a heads-up: a warning sound made with ElevenLabs, the zone blinks once, the needle waits 0.3 s. The needle turns in 2.0 → 1.1 s (was 1.6 → 0.8 s) with 0.2 s between rounds (was 0.4 s). Levels 1–3: 60 / 75 / 95 s, items stay 13 / 11 / 9 s, 1.5 s apart (were 45 / 60 / 80 s, 10 / 8 / 6 s, 0.8 / 0.7 / 0.6 s). Challenge starts at 11 s, 1.2 s apart (was 9 s, 0.7 s). ElevenLabs credited in the game's credits | `SkillCheckSeries.cs`, `SkillCheckController.cs`, `BinFillController.cs`, `SkillCheckPanelView.cs`, `SkillRingView.cs`, `GameplayEvents.cs`, `GameAudio.cs`, `AudioConfig.cs`, `PlayFieldConfig.cs`, `ChallengeConfig.cs` (defaults 11 s, 1.2 s), `CreditsTool.cs`, `SkillCheckSeriesTests.cs`, `ContentTests.cs`, `ChallengeModelTests.cs` (the 11 s start); `PlayFieldConfig.asset`, `AudioConfig.asset`, `ChallengeConfig.asset`, `Level_1`–`3.asset`, both string tables, `MainMenu.unity` (credits text); new `Audio/SFX/ElevenLabs/SFX_SkillWarning.mp3` and `SOURCE.md` | ✅ the heads-up seen in Play (Level 1, at 0.6 s); the developer accepted the 0.3 s version ("Feels right"); ⚠️ the sound not heard by Claude, a whole level at the new pace, Challenge and a full bin not seen |
| 2026-12-10 | **Iteration 77 (D93): Play straight to the town; Journey and Challenge on the main menu once Level 3 is finished** (sections 1, 2, 3.8, 6.7, 10, 10.1–10.5, 10.7–10.11, 10.14, 10.15, the new 10.19, 15). The mode card is removed: Play (only its icon, the name in a hover label) opens the walkable town, the tutorial the first time; once Level 3 is finished, Journey (green) and Challenge (kraft) tiles stand in Play's place. `MainMenuView` (`ShowModes`, `Shown`), `MainMenuController` (`StartJourney`, `ShowModes`), `MainMenuInstaller` (Last Journey Level), `TownRules.JourneyAndChallengeOnMenu`; new `Editor/MenuPlayTool.cs`; `CreditsTool`, `TownTool` and `CardboardKitTool` no longer need the mode card. 422/422 | `MainMenuView.cs`, `MainMenuController.cs`, `MainMenuInstaller.cs`, `TownRules.cs`, `MenuPlayTool.cs`, `CreditsTool.cs`, `TownTool.cs`, `CardboardKitTool.cs`, `TownTests.cs`, `ContentTests.cs`, `MainMenu.unity`, both string tables | Seen in Play by Claude; the look accepted by the developer; ⚠️ the first Play's tutorial, the Challenge tile's round trip, Malay, a phone |
| 2026-12-10 | **Iteration 76 (D92): the bin names on paper (the beta's F5); the town's name chips in the same paper** (sections 2, 5.9, 9, 10.14, 15). Each play-field bin shows its name in the game's language, in Permanent Marker on a thin torn paper strip (`Paper_Strip_Thin`, from the developer's AI-generated paper, made with Nano Banana 3) under its lid, tilted a little, the same size on all four bins; Settings → Bin names (on by default, kept by Reset progress) hides them. The town's chips are now paper (`Paper_Strip`, sliced) with the name only: no badge, lock, "C" or shadow, and a chip shows only once its level is open. A first kraft version was turned down; the first paper strip covered the lid (defect 61) | New: `Core/Settings/BinNamesSetting.cs`, `Editor/BinChipTool.cs`, `Art/UI/Paper_Strip.png`, `Paper_Strip_Thin.png`. Changed: `BinView`, `SettingsView`, `SettingsController`, `TownSpotChipView`, `TownController`, `TextKeys`, `TownChipTool`, `WorldPointFollower` (comment), `ContentTests`; `UI_Bin.prefab`, `Gameplay.unity`, `Challenge.unity`, `MainMenu.unity` (`BinNamesToggle`, the chips), both string tables, `PermanentMarker SDF.asset` | 420/420 tests. ✅ Play, Claude (Challenge, the town, Settings; English). Then defect 62: the Settings checkboxes centred over their buttons (a Horizontal Layout Group per row), ✅ Play in English and Malay. ⚠️ Malay bins, Levels 1–3, the practice room, the switch off in a level, a phone |
| 2026-12-10 | **D106: the Sandbox window renamed Configuration; a calmer camera wobble** (sections 2, 4.1, 5.32 and every mention before this log). Recreo → Configuration (tuning), window "Recreo Configuration", `Editor/ConfigurationWindow.cs`; DioramaConfig → Handheld camera 0.3 / 0.5 (was 0.8 / 0.6) after the developer said the wobble made them feel sick | `Editor/ConfigurationWindow.cs` (moved from `SandboxWindow.cs`, GUID kept), `DioramaConfig.cs`; the word in 25 scripts, two shaders, two tests | ✅ the menu item opens the window; ⚠️ the calmer wobble not seen in Play |
| 2026-12-09 | **Iteration 75 (D91): the walkable town's places named by chips on the screen instead of signposts** (sections 2, 10.14, 15). New `WorldPointFollower` (Common) and `TownSpotChipView` (Town); `TownRules.ChipFor`; `TownSpotView` → Chip, the "!" only over the next spot; `TownController` chip taps; new tool Recreo → Tools → Town → Build spot name chips; the signs and their tap areas removed, the walking area rebaked; the hint names the chips; defect 60 (a chip under the star plate) fixed with Keep Clear Of. 419 tests | `WorldPointFollower.cs`, `TownSpotChipView.cs`, `TownChipTool.cs` (new); `TownRules.cs`, `TownSpotView.cs`, `TownController.cs`, `TextKeys.cs`, `TownTool.cs`, `TownTapAreaTool.cs`, `TownTests.cs`, `ContentTests.cs`; `MainMenu.unity`, `NavMesh_Town.asset`, both string tables | ✅ Play (Claude, 9 Dec); ⚠️ the developer's test, Malay, a phone |
| 2026-12-06 | **Iteration 72: version 0.8.1 and its builds for the supervisor; the credits' names filled in** (section 10.6). Player Settings → Version 0.8.1, Android Bundle Version Code 12, the saved label "v0.8.1". The credits' "Made by" lines now carry the names from the report's title and approval pages (the developer: "Use the one inside the report"): `CreditsTool.Strings()` and both string tables (`credits.team.body`), and the credits body text saved in MainMenu (Malay). The credits tool was not rerun (only that key was written, so nothing else in the panel changed) | Changed: `Editor/CreditsTool.cs`; both string tables; the MainMenu scene; `ProjectSettings.asset` | 🧪 417/417. Windows build started for 30 s with no errors or exceptions in its log (the known NavMesh start-up warnings); ⚠️ the APK not tried on a phone, the credits not seen in Play |
| 2026-12-06 | **Iteration 71 (D90): the tutorial's Skip is held, not tapped, and waits for the first lesson (beta feedback F7); the player figure v3.1 with a flat seat and v3.2 with new hair** (sections 2, 5.30, 5.32, 15). Skip is a small ink chip, "Hold to skip", in the island's top-left corner and under the practice room's score; its ring fills in 1 s while it is held and drains if the player lets go; on the first Journey it appears once the first lesson is done, from How to Play at once. The bubble is anchored top left. The figure's round seat balls are gone and its pelvis is rounded down (25,408 triangles). Then its smooth hair became `Hair_Spiky_V2`, a separate child of `Player_Body`: 40 chunky, faceted low-poly clumps on a cap just larger than the head, three hero peaks, five bangs lying on the forehead, a temple piece and a sideburn on each side, the ears clear (the developer's reference and brief; approved: "Looks right"); 23,000 triangles, 1.66 m; in MainMenu its material and layer set to the body's. §2 gains *A closed mesh, poking faces into pyramids, and a child object in an FBX* | New: `HoldProgress.cs`, `HoldButtonView.cs`, `TutorialSkipRule.cs`. Changed: `TutorialOverlayView.cs`, `TutorialController.cs`, `SkyIslandController.cs`, `TutorialConfig.cs`, `TextKeys.cs`, `TutorialTool.cs`, `SkyIslandTool.cs`, `TutorialTests.cs`, `ContentTests.cs`; the Gameplay and MainMenu scenes; both string tables; `build_player.py`, `Character_Player.blend`, `PH_Character_Player.fbx` | 🧪 417/417. ✅ Tested by the developer in the game on 6 Dec ("I tested it, it's good"; not item by item); ⚠️ a phone and the Malay text not confirmed |
| 2026-12-06 | No game change. **Blender 5.2.5 LTS replaces 4.4.3, strictly** (the developer's switch; all 29 `.blend` files made in 4.4 open in 5.2.5): the background-mode note in section 2 and the two build commands in 5.32 now use `"D:/BLENDER 5.2.5/blender.exe"` | `GAME_SYSTEMS.md` | ⚠️ The build scripts were written for 4.4; a probe found their calls still work in 5.2.5, but no full build has been run in 5.2 yet (since then: `build_player.py`, Iteration 71) |
| 2026-12-04 | **Iteration 70: the v0.8 beta builds** (section 10.6). Version 0.8, Android code 11, the saved label "v0.8"; `Builds/Android_v0.8/Recreo_v0.8.apk` (115 MB, IL2CPP ARM64) and `Builds/Windows_v0.8/Recreo.exe` (309 MB); the game frozen for the beta. §10.6: current values, the version table, 4 scenes (not 8), and a new *How to make an Android build* | `ProjectSettings.asset`, `MainMenu.unity` | 413/413; the Windows build started and ran; ⚠️ the APK not on a phone |
| 2026-12-04 | **Iteration 69 (D86): the tutorial's sky island, its polish and the player figure v3** (new section 5.32; sections 2, 3.3, 5.30, 10.14, 15). The first Journey (and How to Play → Play the Tutorial) opens a walkable sky island in the MainMenu scene before the practice room: lesson 1 walk by tapping (twice; ripple and tap sound), lesson 2 the tower door's card and Go inside; the practice room counts on ("3 / 16"); Skip goes back to How to Play or into the town. Handheld wobble on the island's and the town's shots (DioramaConfig; off with Reduce animations). The island built in Blender's background mode with Poly Haven CC0 models and textures, a new water shader, a wind ambience; polished after the developer's reviews (no waterfall or bushes, rocks round the pond, pots with soil, an empty crate). The player figure v3 (26,560 triangles) | New: `SkyIslandInstaller.cs`, `SkyIslandController.cs`, `SkyIslandView.cs`, `HandheldCamera.cs`, `Editor/SkyIslandTool.cs`, `Art/Shaders/Water.shader`, `Lesson_I1_Walk.asset`, `Lesson_I2_Door.asset`, `NavMesh_SkyIsland.asset`, `Diorama_SkyIsland.fbx`, `Art/Materials/Dioramas/SkyIsland/`, `Assets/ThirdParty/PolyHaven/`, `amb_wind_sky_island.wav`, `BlenderSource/Dioramas/*sky_island*.py`. Changed: `TutorialConfig`, `TutorialLesson`, `DioramaConfig`, `TextKeys`, `JourneyRoute`, `MenuScreens`, `MainMenuController`, `MainMenuInstaller`, `HowToPlayController`, `TutorialController`, `TutorialOverlayView`, `TownInstaller`, `SceneLoader`, `Diorama.shader`, `TutorialTool`, `CreditsTool`, `ContentTests`, `TownTests`, `PH_Character_Player.fbx`, `build_player.py`; MainMenu.unity | ✅ the first island build's lessons and the pond seen in Play; ⚠️ the polish and the figure v3 walking not seen in Play; 413/413 |
| 2026-12-03 | **Iteration 68 (a fix of D88): the bin labels' text drawn smoothly in the pixel look** (sections 5.9, 5.25, 15). The developer found the label names too pixelated (screenshot). The eight label pictures have mipmaps; the three Recreo toon shaders mark a bin label's pixels (alpha 250/255, `_RecreoCrisp`, set by `BinView.ApplyLabel`) and `PixelSample` reads them smoothly while the rest of the bin keeps its blocks; Sandbox switch PlayFieldConfig → Crisp Bin Labels (on) | `Art/Shaders/Toon.shader`, `ToonCelInk.shader`, `ToonPixelCel.shader`, `PixelSample.shader`; `PlayFieldConfig.cs` and `.asset`; `BinView.cs`; `ContentTests.cs`; the eight `BinLabel_*.png.meta` | ✅ Play, Levels 1 and 3, both looks, the switch off and on; 410/410. ⚠️ Challenge, a phone, the other two Recreo styles |
| 2026-12-03 | **Iteration 67 (D89): batch contamination and the Results' collection report** (new section 5.31; sections 2, 3.3, 3.5, 5.12, 5.28, 5.30, 11, 15). In Levels 2–3 each wrong item dropped on a bin makes it a step dirtier (grime tint); the third contaminates it (murky glow, "Contaminated! Hold to clean", drops refused); a hold and one skill check round clean and empty it and its batch's points are lost ("−N"); emptying a full bin banks its points but keeps the dirt; bins left contaminated at the level's end lose their batches too. Off in Level 1 and Challenge. The Results card moves left for a collection report: the verdict (Levels 2–3) and up to five mistakes "Item → Bin" with the bin's name in its colour, then "+N more". Tutorial lessons 12–13 (the door is 14); How to Play step 5 | New: `BinContaminationState.cs`, `ContaminationTool.cs`, `BinContaminationTests.cs`, `Lesson_12_DirtyBin`, `Lesson_13_CleanBin`; moved `Lesson_12_Finish` → `Lesson_14_Finish`. Changed: `LevelData`, `PlayFieldConfig`, `AudioConfig`, `TutorialConfig`, `TutorialLesson`, `TextKeys`, `LevelModel`, `LevelResult`, `BinFillController`, `SortingController`, `LevelFlowController`, `BinView`, `ModelGlowView`, `ResultsView`, `GameplayEvents`, `GameAudio`, `TutorialController`, `TutorialScoring`, `TutorialTool`, `ContentTests`; `UI_ResultsPanel.prefab` (`Card/Report`), `UI_Bin.prefab` (`FullTag`), `Level_1–3`, `AudioConfig.asset`, both string tables, `TutorialConfig.asset` | 409/409 Edit Mode. Seen in Play in Level 2 and the tutorial (English); ⚠️ Challenge, Level 1's report, the "no points lost" verdict, a time-out, the sounds, Malay, a phone. Malay strings are drafts |
| 2026-12-03 | **Iteration 66 (D88): the bin labels on the 3D bins, in two looks; the practice room's cabinet repainted.** The D67 UI sticker and the name tag are gone; each bin's picture and English name are printed on the 3D model's label face, in two looks drawn in Figma: Marker Sticker (the default: a bin-tinted paper sticker with tape, a hand-drawn icon, Permanent Marker) and Stencil Spray (the bin's deep colour sprayed on, Saira Stencil One), swapped by PlayFieldConfig → Bin Label Style in the Sandbox, live, through a MaterialPropertyBlock on `<NAME>_Logo` (`BinView.ApplyLabel`). The menu town's bins and the bin stills rebuilt with the Marker label. The practice room's Poly Haven cabinet repainted in flat colours (`practice_cabinet_paint.py`). Section 5 (*The bin labels on the 3D bins, in two looks*, replacing the D67 section), 5.15, the troubleshooting table, section 5.30 (the cabinet) | Changed: `BinView.cs`, `Bins.cs`, `CategoryCatalog.cs`, `PlayFieldConfig.cs`, `Editor/MenuLookTool.cs`, `ContentTests.cs`; `UI_Bin.prefab`, `Gameplay.unity`, `Challenge.unity`, `CategoryCatalog.asset`, `PlayFieldConfig.asset`; `Art/Models/Bins/BinLabel_<NAME>.png` (Marker), `Art/Bins/Bin_<Category>.png` (stills), `Diorama_Menu.fbx`/`.blend`, `Diorama_Practice.fbx`/`.blend`. New: `BinLabel_<NAME>_Stencil.png` (4), `bin_labels_v7.js`, `practice_cabinet_paint.py`. Archived: `BinSticker_*.png`, the v4 labels, the v5/v6 trial scripts | 398 / 398 tests. Seen in Play (Level 1): Marker, Stencil Spray picked live, back to Marker. The menu town's bins and the cabinet seen in Blender only. Not yet: a dirty or full bin's label, Challenge, a phone, the cabinet in the tutorial |
| 2026-12-02 | **Iteration 65 (D85): the kraft cursor set, and taps behind a litter pile** (new section 10.18; section 10.14, *Iteration 65*). On Windows and in the Editor `CursorService` (Systems prefab) shows five 48 px cursors from Figma: an ink arrow, a green arrow over buttons, town spots and rescuable items, a lighter arrow while the button is held, an open hand over an item and a closed hand while carrying it; Android unchanged. Each spot's one tall tap box replaced by four triggers round its pile (a convex mesh collider from the pile's mesh), sign board, sign pole and "!", so a tap on the paving behind a pile walks there | New: `Scripts/Data/CursorConfig.cs`, `Scripts/Features/Cursors/CursorService.cs`, `Editor/CursorTool.cs`, `Editor/TownTapAreaTool.cs`; `Data/Config/CursorConfig.asset`; `Art/UI/Cursors/Cursor_*.png` (5). Changed: `DraggableItemView` (`ICursorHint`, a rescuable item catches the pointer), `TownController` (`SpotOf`, `UpdateHover`), `TownInstaller`, `TownSpotView` (More Tap Areas, `Owns`), `Editor/TownTool.cs` (calls the tap-area tool), `ContentTests` (+2), `Systems.prefab` (`CursorService`), `MainMenu.unity` (the tap areas) | 398/398 Edit Mode tests. ✅ Seen in Play: a click behind the Campus pile walks there; the cursor's choice read back on the menu, in the town and in Level 1. ⚠️ Not seen: the cursors on screen, a high-DPI screen, a rescuable item's arrow, the Windows build |
| 2026-12-02 | **Iteration 64 (D84): the click ripple in the walkable town.** A tap that sends the player walking shows a green ring with four chevrons closing in on it at the destination (a spot's stand point for a spot), in about 0.4 s, and plays a soft tap sound (Kenney's drop_002, CC0); none with Reduce animations on (the sound stays). Four saved ripples in a pool under `Town`, a prefab drawn from the Figma components Click/Ring and Click/Chevron. Sections changed: 2 (a value tween), 3.3 (`TownWalkStarted`), 3.5 (`PlaySfx` with a volume, the Walkable town slot), 10.14 (scripts and scene objects), 10.17 (new), 15 | New: `Scripts/Features/Town/View/TapRippleView.cs`, `View/TapRipplePool.cs`, `TownEvents.cs`, `Editor/TapRippleTool.cs`; `Prefabs/Town/Town_TapRipple.prefab`; `Art/Materials/Town/TOWN_ClickRing.mat`, `TOWN_ClickChevron.mat`; `Art/Models/Town/TOWN_ClickRing.png`, `TOWN_ClickChevron.png`; `Audio/SFX/drop_002.ogg`. Changed: `TownPlayerView` (`WalkStarted`), `TownController`, `TownInstaller` (Ripples), `AudioService`, `AudioConfig` (+`AudioConfig.asset`), `GameAudio`, `Editor/TownTool.cs` (`UnlitMaterial` internal), `ContentTests` (+1), `MainMenu.unity` (`Town/TapRipples`, the slot) | 396/396 Edit Mode tests. ✅ Seen in Play: a street tap's ripple at the destination. ⚠️ Not seen: a spot tap, the sound heard, Reduce animations, the real speed by eye, quick taps, a phone |
| 2026-12-02 | **Iteration 62 (D82): the credits behind an "i" button.** A fifth icon button at the left of the main menu's icon row opens a pop-up card (a copy of the mode choice) with a scrolling list of credits: Recreo, the team (placeholder names), the 3D models (the two required CC BY 4.0 credits, the Poly Haven props), fonts, sounds and music, software and code, tools. All text in both string tables (16 keys, Malay drafts). Sections changed: 2 (a scrolling list), 10.1, 10.2 (12 events; the icon screens are panels since D70), 10.3, 10.4, 10.5, 10.7, 10.8, 10.9, 10.15 (new), 15 | Changed: `MainMenuView.cs`, `MainMenuController.cs`, `ContentTests.cs` (+1), `MainMenu.unity` (`IconButtons/InfoButton`, `CreditsPanel`, the icon row 700 wide), `StringTable_ms.asset`, `StringTable_en.asset`. New: `Editor/CreditsTool.cs`, `Art/UI/Px_IconInfo.png` (Figma) | 394/394 tests. Seen in Play (English): open, scroll to the end, close, no errors. ⚠️ Malay in Play, a real wheel and drag, a phone not seen. Debugging: 10.15 |
| 2026-12-02 | **Iteration 63 (D83): the main menu logo, and a bookmark line on the book icon.** The RECREO plate takes Figma direction U's marker look with V's arrows: "Recreo" in Permanent Marker (Font Diner, Apache 2.0) on the kraft board, tilted −1.5°, two cream tapes, the "this side up" arrows almost touching the right tape, the whole logo at 80 % so the tape clears the "i". The font is credited. The Recycling Guide's book icon gains a short line at its bottom right, almost in line with the cover. Sections changed: 10.1, 10.3, 10.5, 10.11, 10.15, 10.16 (new), 15 | Changed: `MainMenu.unity` (`TitlePlate`, `Title`; new `Arrows`, `TapeLeft`, `TapeRight`; `CreditsPanel` rebuilt), `CreditsTool.cs` (fonts line), `ContentTests.cs` (+1), both string tables, `Px_IconBook.png`, `ArtSource/UI/make_cardboard_ui.py`. New: `Editor/MenuLogoTool.cs`, `ThirdParty/PermanentMarker/` (TTF, licence, SOURCE.md), `Art/Fonts/PermanentMarker SDF.asset`, `Art/UI/Px_TitleArrows.png` (Figma), `Archive/2026-12-02_book_icon/` | 395/395 tests. Seen in Edit Mode and Play (English, 16:9): the logo floats, no errors; the book icon's line. ⚠️ 4:3 and phone screens not seen. Debugging: 10.16 |
| 2026-12-02 | **Iteration 61 (D87): version 0.7 and the version label restyled.** The versions renumbered for the beta (v0.1 = v1.0–v1.1, v0.2 = v1.2–v1.3, v0.3 = v1.4–v1.5, v0.4 = v1.6, v0.5 = v1.7, v0.6 = v1.8, v0.7 = the beta); Player Settings → Version 0.7, Android version code 10. The main menu's version is cream Saira Stencil One with an ink outline (a saved TMP material preset), no box; a new Editor tool builds it. Section 10.6 (current values, the renumbering, how the label looks, the version table) and the main menu table updated | `ProjectSettings.asset`; `MainMenu.unity` (VersionLabel); `CardboardKitTool.cs` (`VersionLabel`, `OutlinePreset`); new `Art/Materials/Fonts/SairaStencilOne SDF Version Outline.mat` | 393 / 393 tests. Seen in the Game view in Edit Mode; ⚠️ not in Play or on a phone |
| 2026-12-01 | **Iteration 60: the tutorial's cursor and the cardboard Freeze button (Figma).** The pointing hand became a cardboard cursor that taps its target, with a tap ring (section 5.30); the Freeze button became the kit's kraft card with the icy liquid inside its cut line and an ink snowflake (section 5.26) | `TutorialOverlayView` (`pointer`, `tapRing`), `TutorialTool`, `CardboardKitTool` (Cardboard Freeze buttons), `PlayFieldConfig.asset`, Gameplay and Challenge scenes; new `Art/UI/Px_Cursor`, `Px_TapRing`, `Px_FreezeTank`, `Px_IconSnowflakeLine`, `Px_FreezeGlow` (from Figma); `PH_TutorialHand` archived | 393/393. Seen in Play: the cursor's drag demo, Freeze ready. ⚠️ Charging/running and Challenge not seen |
| 2026-12-01 | **Iteration 59 (D81): the tutorial level, its practice room and the door to the town** (new section 5.30). The first Journey on a device (or How to Play → Play the Tutorial) runs 12 lessons in a practice room on the real play field: bins arrive one by one (PrimeTween), a bubble and a pointing hand, lessons as data, retries then a pass, a score never saved, practice sorts unlocking nothing; the last lesson opens the room's door into the walkable town and unlocks the 11th achievement. Sections changed: 2 (three concepts), 3.3 (two messages, `Practice`), 5.30 (new), 8.1 (11 achievements), 11 (the button), 13 (two keys), 15 (tests) | New: `Scripts/Features/Tutorial/` (`TutorialController`, `TutorialLessonSequence`, `TutorialStep`, `TutorialScoring`, `TutorialProgressStore`, `TutorialEvents`, `TutorialOverlayView`, `PracticeRoomView`), `Data/TutorialLesson.cs`, `Data/TutorialConfig.cs`, `Gameplay/View/BinRowMotion.cs`, `Editor/TutorialTool.cs`, `Tests/EditMode/TutorialTests.cs`; data `Data/Tutorial/` (12 lessons, config); art `Art/Models/Dioramas/Diorama_Practice.fbx`, `Art/Placeholder/PH_TutorialHand.png`; Blender `BlenderSource/Dioramas/build_practice_room.py`, `Diorama_Practice.blend`. Changed: `GameplayInstaller`, `JourneyRoute`, `MainMenuController`/`Installer`, `HowToPlayView`/`Controller`/`Installer`, `ItemField`, `FreezeCharge`, `FreezeController`, `BinFillController`, `ItemFieldPresenter`, `ItemLayerView`, `HudView`, `SceneryView`, `DioramaRig`, `GameplayEvents`, `AchievementTracker`, `AchievementIds`, `RecyclingGuideTracker`, `SystemsInstaller`, `SettingsInstaller`, `TextKeys`, `MenuLookTool`, `dio_kit.py`, `ContentTests`, `Recreo.asmdef` (PrimeTween), `Packages/manifest.json` | 393/393 Edit Mode. Seen in Play from code: lessons 1–5 and 12, the door into the town, Skip from How to Play. ⚠️ Lessons 6–11 in one run, the slow motion, a phone and the Malay text are for the developer's test |
| 2026-11-30 | **Iteration 58: the menu town's bicycle from Sketchfab** ("Old red bicycle" by patrakeevasveta, CC BY 4.0; section 10.14, *Iteration 58*). No code change; `Det_Bicycle` in the menu town's model replaced | New: Blender `Dioramas/bicycle_roadster.py`, `Dioramas/Bicycle_Roadster.blend`; `Assets/ThirdParty/old-red-bicycle/` (SOURCE.md, LICENSE.txt). Changed: `Dioramas/Diorama_Menu.blend`; replaced `Art/Models/Dioramas/Diorama_Menu.fbx`; MainMenu scene (Place walk models), `NavMesh_Town.asset` (rebaked) | asset-qa clean (accepted findings listed in DEVELOPMENT_LOG Iteration 58); 375/375 Edit Mode tests; seen in Blender and the Scene view. ⚠️ Not seen in Play. Debugging: section 10.14, *Iteration 58* |
| 2026-11-30 | **Iteration 57: the hedge rebuilt (Ixora in concrete planters), the bollards clear of it** (section 10.14, *Iteration 57*). No code change in the game; the edge is now four chunks along the street (`Walk_Edge0–3`, `Walk_EdgeLeaves0–3`) so unseen parts are culled | Changed: Blender `Town/build_town_walk.py` (hedge v2: `build_hedge`, `rebuild_hedge`, `clear_grass`; `build_edge` and `_export_walk` use them), `Town/weathering.py` (a `concrete` profile), `Town/Town_Walk.blend`. Replaced: `Art/Models/Town/Town_Walk.fbx`; MainMenu scene (`Town_Walk` re-placed), `NavMesh_Town.asset` (rebaked) | asset-qa clean (UVs, n-gons, open edges accepted); 375/375 Edit Mode tests; seen in Blender and the Scene view. ⚠️ Not seen in Play. Debugging: section 10.14, *Iteration 57* |
| 2026-11-30 | **Iteration 56 (D80): everyday clutter, rubbish that tidies, kopitiam steam, the Recycling Corner at the hedge kerb** (section 10.14, *Iteration 56*). Lived-in clutter is part of `Diorama_Menu.fbx`; each spot's rubbish set (`Town_Tidy.fbx` → `Tidy_<Spot>`) sits under the spot's `Mess`, so `TownSpotView` hides it with the litter (no code change); the kopitiam steam is two saved particle systems; the cage and the Challenge spot moved to the hedge kerb, the cage turned to face the street | Changed: `Editor/TownTool.cs` (Spot_Challenge position, `PlaceTidy` in Place walk models, new *Add kopitiam steam*); MainMenu scene (Spot_Challenge, `Tidy_*` under each Mess, `KopitiamSteam`), `NavMesh_Town.asset`. New: `Art/Models/Town/Town_Tidy.fbx`, `Art/Materials/Town/TOWN_Steam.mat`; Blender `Dioramas/menu_clutter.py`, `Dioramas/move_recycling_corner.py`. Replaced: `Diorama_Menu.fbx`, `Town_Walk.fbx`, `Props_Town.fbx` (Challenge pile only); changed `dio_kit.export` (skips `Tidy_`, `Ref_`), `build_town_walk.recycling_cage`, `Town/sample_spot_ground.py`, `Town/spot_ground.json` | 375/375 Edit Mode tests; seen in Blender close up and in Unity's Scene view. ⚠️ Not seen in Play. Debugging: rubbish not vanishing when a spot is clean → it must be a child of that spot's `Mess` (run Place walk models again); no steam → `Dioramas/Diorama_Menu/KopitiamSteam` exists and its renderers use `TOWN_Steam`; the player can't reach the Recycling Corner → rerun Place walk models (rebakes) |
| 2026-11-28 | **Iteration 55 (D79): the bus-stop sign, no spot rings, a poster image slot.** The bus-stop sign stands clear of the shelter roof on top of its pole; the dashed rings round the spots are gone; the bus shelter's poster is its own quad (`Poster_BusStop`) whose picture comes from `TownConfig` → Bus stop poster (new `TownPosterView`, cropped to fill, Zoom and Offset), with a drop box in Recreo → Sandbox → Town | New: `Town/View/TownPosterView.cs`, `Art/Materials/Town/TOWN_BusPoster.mat`, `Art/Models/Town/PH_BusStopPoster.png`. Changed: `TownConfig.cs`, `Editor/TownTool.cs` (`RemoveRing`, `PosterMaterial`, the poster in Place walk models), `Editor/SandboxWindow.cs` (`DrawPosterDrop`), `BlenderSource/Town/build_town_walk.py`; `Town_Walk.fbx`; scene MainMenu | 375/375 Edit Mode tests; seen in Edit Mode. ⚠️ Not in Play. Debugging: the poster shows the placeholder → TownConfig → Bus Stop Poster is empty; it shows nothing → `Poster_BusStop` must have TOWN_BusPoster and TownPosterView (run Place walk models) |
| 2026-11-28 | **Iteration 54 (D79): the menu town's natural disorder.** Scooters, bins, potted plants, kopitiam tables and stools, drop-off boxes, planter shrubs, the bicycle and the parked cars each turned and nudged a little (seed 54; a move kept only if it touches nothing new), so the town no longer looks lined up. No game code changed | New: `BlenderSource/Dioramas/menu_natural_disorder.py`. Replaced: `Diorama_Menu.fbx`, `Props_Town.fbx` (piles rebuilt round the moved furniture), `Town/spot_ground.json`, `NavMesh_Town.asset`; scene MainMenu | Seen in Blender; ⚠️ not in Play. To undo, take `Diorama_Menu.blend` from git (it is run once: a second run moves things again) |
| 2026-11-28 | **Iteration 53 (D79): bins v4 and the town's polish.** Bins: the lid like the developer's photos in the body's colour, baked grime (Dirty, Full), full bins with a liner and detailed rubbish under a lid resting 30° open, wordless labels designed in Figma (section 5.9, *Bins v4*). Town (section 10.14, *Iteration 53*): the border fog's numbers in `TownConfig` → Border fog, read by `TownBorderFog` → Config every frame and tunable in Recreo → Sandbox → Town (closer: Half Length 19, Near Edge 13.5, Fade 7); spots at their floor's height; no cones or tape round locked spots; the walking area baked with a height mesh (the player stood 12 cm up); `DIO_Clear` casts no shadow; the litter piles rest on the real floor with no bag through another; the menu town's kerb, pillars, floors, poles, awnings and the walk models' chairs, bus shelter and tree beds fixed | Changed: `Data/TownConfig.cs`, `Town/View/TownBorderFog.cs`, `Editor/SandboxWindow.cs`, `Editor/TownTool.cs`; `TownConfig.asset`, `DIO_Clear.mat`, `NavMesh_Town.asset`; scenes MainMenu, Gameplay, Challenge. Replaced: the 12 bin FBX, the 4 stills, `Diorama_Menu.fbx`, `Town_Walk.fbx`, `Props_Town.fbx`. New: `BinGrime_*.png`, `BinLabel_*.png`, `BinRubbish_Palette.png`; Blender `recreo_bins_v4.blend`, `build_bins_v4.py`, `bin_label_svgs.py`, `menu_town_polish.py`, `menu_bins_from_fbx.py`, `Town/walk_polish.py`, `Town/sample_spot_ground.py` → `Town/spot_ground.json`; changed `dio_kit.plastic_chair`, `build_town_walk.py`, `build_town_props.py`. Archived: `Archive/2026-11-28_bins_black_lids/` | 375/375 Edit Mode tests; seen in Edit Mode (piles, bubble tea, kerb, pillar, tree bed, stills) and Blender. ⚠️ Not seen in Play or on a phone. Debugging: fog not changing → `Town` → TownBorderFog → Config must be `TownConfig`; player floating again → the TownWalk NavMeshSurface needs Build Height Mesh (Place walk models sets it); a pile cutting the floor → rebuild the piles (`build_town_props.py`) after the menu town changes, from a fresh `spot_ground.json` |
| 2026-11-28 | **Iteration 52 (D78): a landmark at each town spot.** Four new objects in `Town_Walk.fbx` placed by Recreo → Tools → Town → Place walk models: `Landmark_BusStop` (Campus Bus Stop), `Landmark_Home` (The House: shophouse unit 2 dressed as a home), `Landmark_Khemah` (Community Yard), `Landmark_Cage` (Recycling Corner). Each has its own `NavMeshModifier` (not ignored), which overrides the model's "ignore", so it is an obstacle on the baked walking area. The House's signpost moved out from under the awnings (`TownTool` → SpotDef Sign At) | `Editor/TownTool.cs`, MainMenu scene, `Art/Models/Town/Town_Walk.fbx`, `BlenderSource/Town/build_town_walk.py` | ⚠️ checked in Play from code only. If the player walks through a landmark: run Place walk models again (it rebakes the walking area) and check the landmark's NavMeshModifier is not set to Ignore |
| 2026-11-28 | **Iteration 51 (D78): the walkable town's touch-up.** Walking camera higher and wider, aimed a few metres ahead (`TownConfig` → Camera Offset, new Aim Offset, Field Of View). Finding aids, on the town screen only: a dashed ring per spot (`TownSpotView` → Ring: pulses green while open and dirty, grey while locked, hidden when clean), a bobbing "!", cones and tape round a locked spot (Locked Mark), a dotted path along the NavMesh to the next spot to clean (new `TownPathView` on `Town/NextPath`; `TownRules.NextSpot` picks the first open dirty spot in play order; hidden while a card is open); `TownSpotView.HideAids` keeps them off the main menu. Border fog: the Diorama shader's `BorderFog` fades everything past a line round the town (both street ends, behind the hedge) into the haze colour through two globals; new `TownBorderFog` (on `Town`) sets them and fades the fog in and out with the town screen (Half Length 26 m, Near Edge 16 m, Fade 10 m). New `Town_Walk.fbx` (row ends, kerb, verge, hedge, bollards, tape, purepoly trees and grass); the walking area stops at the kerb. Menu town: bins grouped, right-hand scooters removed, paving grid completed | `TownConfig.cs`, `TownInstaller.cs`, `TownController.cs`, `TownRules.cs`, `TownSpotView.cs`, `TownPathView.cs` (new), `TownBorderFog.cs` (new), `Diorama.shader`, `Editor/TownTool.cs` (Add finding aids, Place walk models), `TownTests.cs`, MainMenu scene, `Art/Models/Town/Town_Walk.fbx`, `Mesh_SpotRing.asset`, `TOWN_PathDot.png`, `Art/Materials/Town/TOWN_SpotRing.mat`, `TOWN_PathDots.mat`, `Diorama_Menu.fbx` | 375/375 tests; checked in Play from code, ⚠️ not seen by the developer, not on a phone. The full write-up of the walkable town (D76, D78) follows after the beta, as agreed. Debugging: no fog → is `Town` → TownBorderFog wired to `TownInstaller` → Border Fog? No path → `TownInstaller` → Path, and a baked NavMesh; rings showing on the main menu → `HideAids` runs in `TownSpotView.Awake` and `TownInstaller.OnDisable` |
| 2026-11-23 | **Iteration 49, fix: some item pictures were cropped on the Recycling Guide** (the developer's screenshots). Each item PNG's sprite kept the rectangle of the old Blender render and cut the new picture; new `MenuLookTool.FullSpriteRect` sets every sprite rectangle to the whole picture (same name and ID), and *Render item pictures* calls it. §7.2, §7.7, §2 (Sprite Mode) | `Editor/MenuLookTool.cs`, `Editor/Recreo.Editor.asmdef` (+ `Unity.2D.Sprite.Editor`); the 36 `Art/Items/Item_*.png.meta` (sprite rectangles) | 36 widened and read back as 512 × 512; seen in Play on all four tabs and a pop-up; 366 / 366 tests |
| 2026-11-23 | **Iteration 49: the item pictures in the toon style; the Figma trophy.** New Recreo → Tools → Render item pictures (toon style) films the 36 item models once, as the levels show them, and writes the pictures over `Art/Items/Item_<id>.png` (the Blender renders archived); `Px_IconTrophy` redrawn after the mockup (wide cup, two handles, a flaring stem, a base). §7.2, §10.11 | `Editor/MenuLookTool.cs`, `ArtSource/UI/make_cardboard_ui.py`, `Art/Items/Item_*.png` (36), `Art/UI/Px_IconTrophy.png` | Seen in Play (screenshots) |
| 2026-11-23 | **Iteration 49, fix: the flat items sat too high on the Recycling Guide cards** (the developer: leftover rice, aluminium tray, envelope, egg tray, fruit tray). `GuideCardView` lowers each picture so its visible bottom rests on one baseline above the name, read from the sprite's tight outline; the art is unchanged. §7.2, §7.7 | `GuideCardView.cs` | Seen in Play on three tabs (screenshots) |
| 2026-11-23 | **Iteration 49 (D72): the Recycling Guide as in the V mockup; Back buttons as icons.** Four bin tabs over a 6 × 2 grid of portrait cards; a locked card is a blank circle and "?"; a pop-up card instead of the side panel, with each item's new description and the developer's note (36 of each, both languages, written with the humanizer rules); no count line; every screen's Back button (four menu screens, How to Play) a small square button with the back arrow. §7 rewritten | `RecyclingGuideView.cs`, `RecyclingGuideController.cs`, `GuideCardView.cs`, `ListStagger.cs` (`Replay`), `TextKeys.cs`, `Editor/GuideScreenTool.cs` (new), `UiKitTool.cs` (`SetStrings` public), `ContentTests.cs` (+1); `UI_GuideCard.prefab`; scenes MainMenu, HowToPlay; both string tables | 366 / 366 tests; seen in Play (English); Malay and a locked card's pop-up ⚠️ not seen |
| 2026-11-23 | **Iteration 48 (D72): the cardboard UI, Figma direction V "Kotak Stensil", on every screen.** Kit sprites redrawn as cardboard (dashed cut lines, Tiled), new `Px_Paper`; Archivo and Saira Stencil One instead of Pixelify Sans and Press Start 2P (archived); green / blue / red / kraft buttons by meaning; stencil titles on plates, now also on the Pause, Results and nickname cards; the main menu's title moved down below the icon buttons; kraft chips behind the HUD's score, timer and level; the language buttons' labels swap colour; the guide cards' names inside the cut line; the chalkboard skill check kept. §10.11 rewritten; §9 (language buttons), §5 HUD objects, §2 concepts | `ArtSource/UI/make_cardboard_ui.py` (new), `Art/UI/Px_*.png`, `Px_Paper.png` (new), fonts and font assets, `Editor/CardboardKitTool.cs` (new), `Editor/UiKitTool.cs`, `SettingsView.cs`, `ContentTests.cs`; every UI prefab; scenes MainMenu, HowToPlay, Gameplay, Challenge | 365 / 365 tests; seen in Play in English (screenshots); Malay, phone, Challenge and the nickname card ⚠️ not seen |
| 2026-11-23 | **Iteration 47: How to Play the same size as Play (the supervisor's request).** `HowToPlayButton` 560 × 150 (was 400 × 96), label up to 84 pt (was 52), moved to y −200 to keep a 30-unit gap. Section 10 (main menu objects) | Scene MainMenu | Seen in Play (screenshot, 23 Nov 2026) |
| 2026-11-21 | **Iteration 46 (D71, phase B2): the main menu over the live 3D town.** The town's camera draws to the screen every frame as a Base camera with `Main Camera` (the UI) stacked on it as an Overlay; the town picture is gone; the tilt-shift is Depth of Field in `DioramaPost_Menu`; the side screens' blur and wash are a new Calm Volume (`DioramaCalm_Menu`) faded with `Calm`; the flat Background became a fallback. Sections 10.13 (*Phase B2*), 2 (camera stacking, in 10.13) | Changed: `DioramaRig` (Draws To Screen, Calm Volume, `PreviewCalm`, `RenderPictureInto`), `Editor/MenuLookTool.cs` (builds it), `Editor/DioramaPictureExport.cs`, `Editor/SandboxWindow.cs`, `DioramaConfig` (tooltips), `ContentTests` (+1, 2 updated); MainMenu rebuilt; new `Art/PostProcessing/DioramaCalm_Menu.asset`; `DioramaPost_Menu` (+Depth of Field) | 365 / 365 tests; seen in Play from code. The developer's test pending |
| 2026-11-21 | **Iteration 45 (D71, phase B1): measuring the town drawn every frame.** Editor numbers (one draw ≈ 3.5 ms GPU + 0.9 ms CPU on the developer's laptop); a test scene with the town drawn straight to the screen every frame, built as an Android development build for the developer's phone (Rendering Debugger → Display Stats). Section 10.13 (*Phase B1*) | New `Assets/_Project/Scenes/Tests/B1_TownLive.unity`; build `Builds/B1_Android/Recreo_B1_TownLive.apk` | 364 / 364 tests. **The phone's numbers: waiting for the developer** |
| 2026-11-21 | **Iteration 44 (D71, phase B0): the main cameras on a Universal Renderer.** New `RendererMain` (a copy of `Renderer3D` with URP's Post Process Data and Intermediate Texture *Auto*) replaces the 2D Renderer at index 0 of `UniversalRP.asset`; indexes 1 and 2 unchanged; the Global Light 2D removed from the four scenes; `Renderer2D` and the old URP asset archived. The game looks the same (before/after pictures compared). Sections 10.13 (new), 2 (*Render pipeline renderers*), 1 (folders, scenes), 5.9, 5.29 (Scene view), 10.10 | New `Assets/Settings/RendererMain.asset`; changed `UniversalRP.asset`, scenes MainMenu, HowToPlay, Gameplay, Challenge; `ContentTests` +2; archived `Renderer2D.asset` | 364 / 364 tests; Edit Mode only. **Not seen in Play** (the developer tests it) |
| 2026-11-14 | **Iteration 43 (D70): the menu's five screens in one scene.** Recycling Guide, Achievements, Leaderboard and Settings became panels of MainMenu (`MenuScreens/Screen_<Name>`) over one town; switching loads nothing (worst frame 13–36 ms instead of ~0.4 s); the four screens' installers build on `OnEnable`, dispose on `OnDisable`; lists clear before refilling; the camera's step per frame capped; Preview commands for Edit Mode; the four scenes archived | New `MenuScreens` (+ `MenuScreen`, `IMenuScreens`), `MenuScreensTests`; changed: the five menu controllers and installers, `AchievementsView`, `RecyclingGuideView`, `LeaderboardView`, `ListStagger`, `DioramaRig`, `SceneLoader`, `SceneNames`, `MenuLookTool`, `ContentTests`; MainMenu; archived: `MenuCameraMoves`, `MenuNavigation`, `MenuNavigationTests`, `M_DioramaView_Screen.mat`, four scenes | §1.6, §3.4, §10.12 rewritten. Seen in Play from code; ⚠️ a real mouse, a build |
| 2026-11-14 | **Iteration 42: load first, fly after.** The stutter after the flight was the scene switch's long frame (Profiler: the new scene's set-up and the clean-up of unused assets, about 0.4 s in the Editor). The screen being left now only fades its buttons; the next screen opens (its long frame on a still picture) and flies its camera from the previous screen's spot to its own, then its elements come in | `MenuCameraMoves` (`Move`, `Awake`, `Arrive`, `Settle`, static `flyFrom`), `MenuNavigation` (comments) | §10.12 (execution flow, design decisions, checks). Seen in Play from code (timeline); ⚠️ by eye, in a build |
| 2026-11-14 | **Iteration 41: a smooth entrance after a move, with Sandbox settings.** The next screen's elements fade in while rising into place one after another (style, curve, time, stagger, rise, grow, delay in `DioramaConfig`); it waits for the slow first frames and caps each frame's step, which had made the 0.25 s fade look instant; lists wait until their screen is visible; UI Fade Seconds renamed UI Fade Out Seconds | `MenuCameraMoves`, `MenuEntrance` (new), `DioramaConfig`, `ListStagger`, `MenuEntranceTests` (new), `MenuNavigationTests` | §10.12 (execution flow, scripts, settings, debugging, checks). Seen in Play from code (values); ⚠️ by eye |
| 2026-11-14 | **Iteration 40: the blank light-blue screen during a move, fixed.** The town picture and the flat Background moved to their own `BackgroundCanvas` behind each menu screen's UI canvas: Unity stops drawing a canvas whose root CanvasGroup is at 0, so fading the buttons hid the town | `Editor/MenuLookTool.cs`, `MenuCameraMoves` (tooltip), `ContentTests`; the five menu scenes | §10.12 (required objects, design decisions, debugging, checks). Seen in Play from code; ⚠️ the developer retests |
| 2026-11-14 | **Iteration 39 (D69): camera moves between the menu screens.** Recycling Guide, Achievements, Leaderboard and Settings show the main menu's town from their own spots; the camera flies there and back with Cinemachine (a brain on Manual Update driven by `DioramaRig`, a `Shot` under each Blender camera), the next scene loads during the flight and opens without the fade; the four screens' town is blurred and washed light | `MenuCameraMoves`, `MenuNavigation` (new), `DioramaRig`, `DioramaMotion`, `DioramaConfig`, `SceneLoader`, the five menu controllers and installers, `DioramaView.shader`, `MenuLookTool`, `MenuNavigationTests` (new), `ContentTests`; the five menu scenes; `M_DioramaView_Screen.mat` | New §10.12; §5.29 (pointer); §2 (Cinemachine and the rest). Seen in Play from code; ⚠️ a real mouse, Reduce animations, a build |
| 2026-11-14 | **Iteration 38: open boxes and curved awnings (the developer's screenshots).** The drop-off's boxes are hollow with paper inside; the shop canopies are curved striped awnings under the signs, fixed to the pillars; the signs meet the cornice; 440,169 triangles | `BlenderSource/Dioramas/menu_props.py`, `build_menu_closeups.py`, `build_menu_details.py`; `Diorama_Menu.fbx`; MainMenu | §5.29 (Iteration 37 paragraph, the fix). Seen in Edit Mode, ⚠️ not in Play |
| 2026-11-14 | **Iteration 37: the main menu town reworked for the v1.8 camera shots.** Potted plants, the kopitiam's open front, a real-sized recycling drop-off, a park bench and four fuller street trees, made for the four shots of Recycling Guide, Achievements, Leaderboard and Settings (saved as `DioramaCamera_*` in the .blend and the FBX); 427,745 triangles. The kit exports the shot cameras and triangulates; the rig copies `DioramaCamera` and saves the FBX cameras off | `BlenderSource/Dioramas/build_menu_closeups.py`, `menu_props.py` (new), `dio_kit.py`; `Diorama_Menu.fbx`; MainMenu; `Editor/MenuLookTool.cs` | §5.29 (Iteration 37 paragraph, the tool's camera step, two debugging entries), §2 (triangulation, several cameras in one FBX). The camera moves themselves are not built yet. Seen in Edit Mode, ⚠️ not in Play |
| 2026-11-14 | **Iteration 36 (D68): the pixel UI kit on every screen.** Direction H: pixel boxes, pixel icons, Pixelify Sans and Press Start 2P; every title on a cardboard plate; the skill check as a compact chalkboard card with the multiplier in its ring and no title; Challenge's lives as hearts. Sections 10.11 (new), 5.20 (*The overlay since v1.8*), 6 (*Lives as hearts*), 2 | Changed: `HudView`, `ChallengeController`, `SkillCheckController`, `SkillCheckPanelView`, `GameplayInstaller`, `ChallengeInstaller`, `ContentTests` (+1); new `Editor/UiKitTool.cs`, `ArtSource/UI/make_pixel_ui.py`, `Art/UI/Px_*.png` ×23, `Art/Fonts/*` ×3, `Assets/ThirdParty/PixelifySans`, `PressStart2P`; 16 prefabs, 8 scenes, both string tables | 353 / 353 tests; Edit Mode pictures of three screens. **Not seen in Play** |
| 2026-11-14 | **Iteration 34: Web and Android use the PC look; saving diorama pictures.** `DioramaConfig` → Web And Android Use PC Look (on by default; off brings back the lighter preset if a phone lags), at the developer's request. New command Recreo → Tools → Save diorama pictures (open scene). Section 5.29 (*How it stays light*, the settings row, the checks, *Saving a diorama's picture*) | Changed: `DioramaConfig` (`webAndAndroidUsePcLook`, `PresetFor`), `DioramaConfigTests`; new `Editor/DioramaPictureExport.cs` | 352 / 352 tests; the town picture saved and looked at. **Not seen on a phone or in a browser** |
| 2026-11-13 | **Iteration 32: the logo sticker redesigned in Figma; the Diorama Viewer.** The sticker is a white rounded card with the bin's pictogram and its name on a coloured band (after the developer's reference pictures), exported from Figma; the name is written by the game on the band; the model's label is hidden behind it, in Play and in the saved rigs. New Editor window Recreo → Diorama Viewer shows a diorama with its real light. Sections 5.9 (*The logo sticker in play*, rewritten), 5.29 (*Looking at a diorama in the Editor*) | Changed: `PlayFieldConfig` (size 128, names on, Bin Name Offset removed), `BinView` (`FindModelLabel`, `ApplyLogoLayout`), `Editor/MenuLookTool.cs` (`BuildBinRig` label switch), `ContentTests`; new `Editor/DioramaViewerWindow.cs`, `Art/Bins/BinSticker_*.png` ×4; prefab `UI_Bin` (`Body/Logo/NameTag`); scenes Gameplay and Challenge (rigs rebuilt); `CategoryCatalog.asset`, `PlayFieldConfig.asset` | 351 / 351 tests; Edit Mode screenshot of the bins; the viewer captured lit. **Not seen in Play** |
| 2026-11-13 | **D67: a big logo sticker on each play-field bin; the name tag off.** The logo is drawn by the UI on the bin's front (`Body/Logo`), about 156 units square instead of 88, and the small logo on the 3D model is hidden while it shows. Size, place and switches in the Sandbox (Items & 3D → Bin logo and name). Section 5.9 (*The logo sticker in play*) | Changed: `PlayFieldConfig` (five settings), `CategoryCatalog` (`binLogo`), `BinView` (`logo`, `nameTag`, `ApplyLogoLayout`, `Setup`), `Bins`, `ContentTests` (+1); prefab `UI_Bin` (new `Body/Logo`, `NameTag` off and moved); scenes Gameplay and Challenge (each bin's logo); `CategoryCatalog.asset` | 351 / 351 tests; Gameplay seen in Edit Mode (screenshots). **Not seen in Play** |
| 2026-11-13 | **Iteration 30: Recreo → Tools → Render bin still pictures.** The four bin stills (How to Play cards, the menu without 3D) are rendered from the bin models by a menu command, in the selected toon style, and now show the redrawn logos. Section 5.9 (*Bin pictures*, *Bins v3*) | Changed: `Editor/MenuLookTool.cs` (`RenderBinStills`, `Unpremultiply`, `ConfigureBinCamera`), `ModelStage` (static `StyledCopy`, `SetToonGlobals`, `PictureScaleProperty`; `ToonCopy` calls `StyledCopy`), `ContentTests` (+1); the four `Art/Bins/Bin_*.png` | 350 / 350 tests; two pictures looked at, all four measured; no scene changed. The developer's test the same day: the fan is fine; the bin's name tag covers the logo (open) |
| 2026-11-10 | **Iteration 29: clearer bin logos, the menu's floating parts, Refresh Boost.** The four logo pictures redrawn so each bin has its own silhouette; a contact sheet of the 12 bins. The menu diorama's 81 floating parts connected, its canopies fixed to the shop signs, two canopies under trees removed. Each diorama's look has Refresh Boost (Kitchen 2, for its fan). Sections 5.9 (*Logo pictures, version 2*), 5.29 (*The spinning fan*, *Iteration 29*) | Changed: `DioramaConfig` (`refreshBoost`, `RefreshFor`), `DioramaRig`, `DioramaConfigTests` (+2), `DioramaConfig.asset`, the four `BinLogo_*.png`, `Diorama_Menu.fbx` and .blend, `BlenderSource/Recreo3DAssets/Scripts/bin_logos.py`, `BlenderSource/Dioramas/build_menu_details.py`; new `BlenderSource/Dioramas/fix_menu_gaps.py`, `Renders/Bins_v3/`, `NextUpdate.md`; scene MainMenu (rig rebuilt). Archived: `Archive/2026-11-10_logos_v1/`, `Archive/Dioramas_v3/` | 349 / 349 tests; console without errors; Blender reports and pictures. **Nothing seen in Play. Not done: the four bin stills still show the first logos** |
| 2026-11-10 | **Iteration 28: the developer's screenshot fixes, a spinning fan, a replaceable picture, bins v3, the black spot on items.** Scenery faults from seven screenshots rebuilt in Blender (all four dioramas); three new kit checks (`ground_report`, `floor_report`, `lean_report`). The kitchen's fan spins (Fan Speed) and its frame shows a dropped image, cropped to fit. Each bin has a picture logo, polish, and a dirty and a full model. Ink Depth Push in the two ink shaders removes black patches on thin shells. Sections 5.9 (*Bins v3*), 5.25 (*Ink Depth Push*), 5.28 (*Dirt*), 5.29 (*Iteration 28*, *Code*, *Debugging*, *How to test*) | Changed: `DioramaConfig`, `DioramaMotion`, `DioramaRig`, `Editor/MenuLookTool.cs`, `Editor/SandboxWindow.cs`, `Diorama.shader`, `ToonCelInk.shader`, `ToonPixelCel.shader`, `DioramaConfigTests`, `ContentTests`; `CategoryCatalog.asset`; scenes MainMenu, Gameplay, Challenge (rigs rebuilt). New: 8 bin FBX (`_Dirty`, `_Full`) and 4 `BinLogo_*.png`, `DIO_Photo` and `DIO_Leaves` materials, `BlenderSource/Dioramas/yard_props.py`, `Recreo3DAssets/recreo_bins_v3.blend`, `Scripts/bin_logos.py`, `Scripts/build_bins_v3.py`. Replaced: the 4 clean bin FBX, the 4 diorama FBX, the 4 bin stills. Archived: `Archive/Dioramas_v2/`, `Archive/2026-11-10_bins_v2/` | 347 / 347 tests; console without errors; Blender checks; Edit Mode pictures (logo, hinge, ink before and after). **Nothing seen in Play:** the developer asked to test it themselves |
| 2026-11-08 | **D66: props that look like the real thing, connected and not clipping; the campus flags.** The kit gained lathe, tube, moulded-panel, boolean and placement tools (`place_on_ground`) and two checks (`clash_report`, `float_report`); new scooter, bicycle, car, plastic chair, bike hoop, banana and flag models (Malaysia, Melaka, Sabah); `kitchen_props.py` with about thirty items, each checked close up. The kitchen rebuilt at real size; the menu's, campus's and gotong-royong's vehicles, benches and chairs replaced (they had sunk 0.3–0.5 m); floating pieces fixed. Section 5.29 (*Props*, *Debugging*) | Changed: `BlenderSource/Dioramas/dio_kit.py`, `build_kitchen.py` (v2), `build_menu_details.py` (v2), `build_campus.py`, `build_gotongroyong.py`, `PROMPT_dioramas.md`; new `kitchen_props.py`, `build_campus_props.py`; the four .blend and FBX; scenes MainMenu and Gameplay (rigs rebuilt). The first versions archived in `Archive/Dioramas_v1/`. No code changed | 341 / 341 tests; Play: the three levels and the menu (screenshots); console clean; saved data unchanged. Not yet: the developer's review, Web/Android frame time |
| 2026-11-08 | **D66: sharper dioramas, each diorama's look, the menu's bins in the scene, no visible edges.** Preset resolution (PC 2560 x 1440, Web/Android 1280 x 720), anti-aliasing and grass; saved pictures 1920 x 1080; eased tilt-shift. Per-diorama look: fog, sun, shadows, bloom, exposure, saturation, ink (Sandbox). The four bins modelled into the menu diorama (UI bins as the fallback). The menu's street widened with more shophouses; the kitchen closed in (ceiling, `DIO_NoShadow`); more props. Section 5.29 updated | Changed: `DioramaConfig` (`DioramaLook`, preset fields), `DioramaRig` (`ApplyResolution`, `ApplyLook`, grass), `Editor/MenuLookTool.cs`, `DioramaConfigTests`; scenes MainMenu, Gameplay; `DioramaConfig.asset`, `RT_Diorama_*`; new `DIO_NoShadow` materials, `BlenderSource/Dioramas/build_menu_details.py` | 341 / 341 tests; Play: the kitchen at 2560 x 1440, the menu with its bins in the scene (screenshots); console clean. Not yet: the developer's review, Web/Android |
| 2026-11-08 | **D66 continued: the three level dioramas, fog, no overlapping faces.** Campus, kitchen and gotong-royong dioramas (built from scripts in `BlenderSource/Dioramas/`, about 105k–222k triangles, grass tufts, fuller tree canopies) behind Levels 1–3; `SceneryView` switches on only the current level's rig (the photo and tint are the fallback). Per-diorama fog in `DioramaConfig` (Sandbox → Visual Effects), applied by the rig through a MaterialPropertyBlock. Every diorama checked for overlapping faces (`dio_kit.zfight_report`) and fixed, the menu's included; trees with connected branches. Two fixes: the rig tool stripped the diorama layer from rigs saved off, and `ModelStage` tried to destroy hidden bins' saved textures on closing (both `GetComponentInParent(true)`). Section 5.29 updated | Changed: `SceneryView` (`levelDioramas`, `Show(level, sprite)`), `LevelFlowController`, `DioramaRig` (`ShowNow`, `dioramaName`, `ApplyFog`), `DioramaConfig` (`DioramaFog`, `FogFor`), `Diorama.shader` (no ink at width 0), `ModelStage.OnDestroy`, `Editor/MenuLookTool.cs` (Gameplay pictures, `DIO_Grass`, AspectRatioFitter, fog name, the culling fix), `DioramaConfigTests` (+6), `ContentTests` (+4). New: the level FBX, .blend and build scripts, `Art/Materials/Dioramas/<Name>/` (5 each), `RT_Diorama_<Name>`, `DioramaPost_<Name>`. Scenes: `Gameplay.unity` (three rigs, `Scenery/Diorama_<Name>`, photo and tint saved off), `MainMenu.unity` (rig rebuilt) | 340 / 340 tests. Each level rendered in Unity; Play: Levels 1–3 switched by `SceneryView`; no errors on leaving Play; saved data unchanged. Not yet: the developer's look, a full play-through of Levels 2–3, fog by eye, Web/Android frame time |
| 2026-11-08 | **D66: 3D diorama backgrounds, the main menu first.** A detailed Blender diorama of a recycling corner in a Malaysian town (built by Claude through the Blender MCP, ~97k triangles) behind the main menu: its own camera drawn by hand 10 times a second (5 on Web/Android) into a 1280 × 720 HDR picture, a new toon shader with shadows, haze, wind and glow, its own renderer with bloom and colour grading, and a tilt-shift miniature blur and softening where it's shown. Saved rig, visible in Edit Mode; settings in Sandbox → Visual Effects. Rigs (diorama and menu bins) now redraw in Edit Mode when saving assets released their texture. New section 5.29; sections 2, 4.1, 15 updated | New: `Gameplay/View/DioramaRig.cs`, `DioramaMotion.cs`, `Data/DioramaConfig.cs` + asset, `Art/Shaders/Diorama.shader`, `DioramaView.shader`, `Art/Materials/M_DioramaView.mat`, `Art/Materials/Dioramas/Menu/*` (4), `Art/RenderTextures/RT_Diorama_Menu`, `Art/PostProcessing/DioramaPost_Menu`, `Art/Models/Dioramas/Diorama_Menu.fbx`, `Assets/Settings/RendererDiorama.asset`, `BlenderSource/Dioramas/Diorama_Menu.blend`, `BlenderSource/PROMPT_dioramas.md`, `DioramaConfigTests`. Changed: `Editor/MenuLookTool.cs` (Rebuild diorama rigs), `Editor/SandboxWindow.cs`, `ModelRig` (redraw when released), `ContentTests`; `MainMenu.unity` (rig, `Diorama` picture, Ground as fallback, culling masks), `UniversalRP.asset` (renderer list), TagManager (Diorama3D) | 330 / 330 tests. Edit Mode and Play checked (screenshots, read back). Not yet: the developer's look, the level dioramas, Web/Android frame time |
| 2026-11-08 | **Editor-first fixes** (the developer's new rule in `CLAUDE.md`, and the four gaps an audit found). (1) **Permanent bin rigs in Gameplay and Challenge**: `ModelStage/BinRigs`, saved `RT_PlayBin_*` textures, `BinView` → Rig (adopted in Play, a rented slot only as a fallback); new tool Recreo → Tools → Rebuild play field bin rigs (open scene). (2) `HUD/FreezeButton` saved switched on in both scenes. (3) Gameplay's `Scenery/Picture` saves Level 1's background. (4) `UI_GuideCard` has its own `CanvasGroup`; `ListStagger` warns in the Editor if an item lacks one. No gameplay change. Sections 3.8, 4.1, 5.9, 5.10, 10.10, 15 updated | New: `Art/RenderTextures/RT_PlayBin_{Paper,PlasticMetal,Glass,General}.renderTexture`. Changed: `BinView` (`rig`), `ModelStage` (`AdoptRig` guard and comment), `ModelRig` (comment), `ListStagger`, `Editor/MenuLookTool.cs` (`RebuildPlayBinRigs`, shared `BuildBinRig`, `RigTexture` prefix), `ContentTests` (+3). Assets: `Gameplay.unity`, `Challenge.unity`, `UI_GuideCard.prefab` | 326 / 326 tests. Edit Mode screenshots of both scenes (3D bins, background, Freeze button). Play: no bin slot made, each bin on its rig with the toon style, the lid opens (110°), `SwapModel` works on a rig; Console clean |
| 2026-11-04 | **Version 1.7** (Player Settings 1.7, Android code 8; the main menu's saved version text `v1.7`), committed and pushed as "Recreo v1.7" with D58–D65 | `ProjectSettings`, `MainMenu.unity` | 323 / 323 tests |
| 2026-11-04 | **D65, after the developer's first test of D61–D64.** (1) **Selected style settings** in the Sandbox's Visual Effects tab: the picked style's Pixel Size and all its shader values, live in Play (`ModelStage.RefreshStyles`). (2) Pixel Cel's **Pixel Size 4 → 2** ("too pixelated"). (3) **Sharper pictures no longer blurs the pixel look:** blocks are measured in normal-size texels (`_RecreoItemTexel`, `_RecreoBinTexel`) instead of Pixel Size × the current Picture Scale, and the ink width is multiplied by each camera's picture scale (`_RecreoPictureScale`, set in `beginCameraRendering`). (4) **Full bins:** the fill no longer carries over to the next level (`BinFillController.Reset` empties the bins); only sorted items fill bins (**Misses Fill Bins**, off); capacities **0 / 4 / 6** and Challenge **8** (were 0 / 4 / 3 and 4). Sections 4.1, 5.25, 5.28, 15 updated | Changed: `ModelStage`, `ItemOutline.shader`, `PixelSample.shader`, `ToonPixelCel.shader`, `ToonCelInk.shader`, `Editor/SandboxWindow.cs`, `BinFillController`, `SortingController`, `ChallengeController`, `PlayFieldConfig`, `ChallengeConfig`, `ContentTests`; assets `VisualEffectsConfig`, `Level_3`, `ChallengeConfig` | 323 / 323 tests. Full bins checked in Play (Level 2, read back); the pixel look with Sharper pictures: switched off and on during Level 2, the item and bin blocks stayed the same size (bins pixel-identical in screenshots); a template change reached all 80 model copies in Play; the Sandbox section seen in a screenshot |
| 2026-11-04 | **D61–D64** (the developer's requests). **D61:** a new default toon style, **Recreo Pixel Cel** (three tones, a limited palette, a crisp rim, ink), drawn in coarse pixels through the global `_RecreoPixelSize` (the style's new Pixel Size); ink outlines on the UI of every screen (`UiSoftShadow` marks 3–4, TMP outline on titles; `UiSoftShadow` on `UI_Button`; the decor tool run on Gameplay and Challenge). **D62:** the Freeze button is a circle that fills with icy liquid (`Recreo/UI/Liquid Fill`) and glows, shines (UIEffect) and sparkles (UI Particle) when ready; the ring was removed. **D63:** a red glow flashes on a wrong bin and the guide's hint is a green glow (`ModelGlowView`) instead of the yellow rectangle. **D64: full bins**: in Levels 2–3 and Challenge a bin fills after 4 / 3 / 4 items, refuses drops, and is emptied by a 0.5 s hold and one skill check round (game paused); a placeholder dirt tint until the dirty and full models exist. Packages installed: UIEffect, UI Particle, SoftMaskForUGUI, Unity Recorder. New sections 5.25–5.28; sections 2 (posterize, point sampling, press and hold, a ring from a signed distance), 3.3 (`BinFilled`, `BinEmptied`), 4.1, 5.22, 15 updated | New: `ToonPixelCel.shader`, `PixelSample.shader`, `LiquidFill.shader`, `M_PixelSample`, `M_LiquidFill`, `M_UiSparkle`, `TS_RecreoPixelCel`, `UI_SparkleBurst.prefab`, `ModelGlowView`, `BinFill`, `BinFillController`, `BinFillTests`. Changed: `VisualEffectsConfig`, `ModelStage`, `ItemOutline.shader`, `UiShadowed.shader`, `UiSoftShadow`, `UiTextShadow`, `UiLookConfig`, `MenuLookTool`, `HudView`, `FreezeController`, `BinView`, `Bins`, `SkillCheckPanelView`, `ItemFieldPresenter`, `SortingController`, `ChallengeController`, both installers, `LevelData`, `ChallengeConfig`, `PlayFieldConfig`, `CategoryCatalog`, `AudioConfig`, `GameAudio`, `GameplayEvents`, `TextKeys`, `ContentTests`; the string tables, `UI_Bin`, `UI_Button`, `UI_SkillCheckPanel`, Levels 1–3, Gameplay, Challenge, MainMenu | Compiles; **tests and Play checks not done yet** (the Editor closed as the test run started), so every new check is 🧪 or ⚠️. Malay strings are drafts |
| 2026-11-04 | **D60: toon style dropdown, the main menu visible in Edit Mode, tidy folders** (the developer's request, passed on from a Gemini-written prompt). A **Selected Style** dropdown in the Sandbox's Visual Effects tab: Recreo Toon, the new **Recreo Cel + Ink** (two tones, ink outline), **Unity Toon Shader** (official package), **NiloCat Toon Lit** (MIT, copied to ThirdParty), **DELTation Toon** (MIT package, no outline), None; each from a template material, switched live. The main menu's four 3D bins became **permanent rigs** with saved render textures, so Edit Mode shows them; the backdrops, shadows, title shadows and the version text are saved too (no more white boxes or "v1.5"). Materials moved to Art/Materials, the profile to Art/PostProcessing; the Blender working folder to BlenderSource/ and the retired items to Archive/, both outside Assets. New sections 5.24.1 and the D60 part of 10.10; sections 1.2, 2, 10.6, 15, 16 updated | New: `Gameplay/View/ModelRig.cs`, `Common/UiLookSource.cs`, `Editor/ToonStylePopupDrawer.cs`, `Art/Shaders/ToonCelInk.shader`, `Art/Materials/ToonStyles/TS_*.mat` (5), `Art/RenderTextures/RT_MenuBin_*` (4), `Art/Materials/Fonts/* Title Shadow.mat`, `Assets/ThirdParty/` (NiloCat files, three SOURCE.md). Changed: `VisualEffectsConfig` (`ToonStyle`, styles, `selectedStyle`), `ModelStage` (`ToonCopy` per style, `AdoptRig`, public `FrameBin` and `Bounds`), `MenuBinView`, `MainMenuInstaller`, `UiSoftShadow`, `MenuLookTool` (saved materials, title presets, Rebuild main menu bin rigs), `ContentTests`, `VisualEffectsTests`, `UiLookConfig` (tooltip). Packages: `com.unity.toonshader`, `com.deltation.toon-shader`. Moved: the four `M_*.mat`, `MenuPostProfile`, `Recreo3DAsset`, `_Retired` | Display only. 312 / 312 tests. Every style seen in Level 3 and Cel + Ink on the menu rigs in Play; Edit Mode checked by rendering the camera directly (the Game view doesn't redraw while Unity is in the background). A first version broke URP for the session (see 10.10's lesson) and was fixed |
| 2026-11-03 | **Menu look (D59)**, the developer's request, on every menu screen, each effect with its own switch in a new **Menu Look** tab of the Sandbox: **soft UI shadows** (a shadow quad added to each button's, card's and row's own mesh, drawn as a soft rounded rectangle or a blurred copy of the picture; TextMeshPro underlay on titles), a **backdrop** (vignette and gradient over the background), **live 3D bins** on the main menu (with D58's effects; the lid pops when a bin wiggles) and **post-processing** (the menu canvases drawn by their camera; a Volume with Color Adjustments and Bloom). All on. A new editor tool applies the look to a scene and can be run again after the art is replaced. v1.6 was pushed to GitHub first. New section 10.10; sections 2, 4.1, 10.5, 15, 16 updated | New: `Data/UiLookConfig.cs` + `UiLookConfig.asset`, `Data/Config/MenuPostProfile.asset`, `Common/UiSoftShadow.cs`, `UiShadowGeometry.cs`, `UiTextShadow.cs`, `BackdropView.cs`, `MenuPostView.cs`, `MainMenu/MenuBinView.cs`, `Art/Shaders/UiShadowed.shader` + `M_UiShadowed.mat`, `Backdrop.shader` + `M_Backdrop.mat`, `Editor/MenuLookTool.cs`, `UiLookTests`. Changed: `SystemsInstaller`, `MainMenuInstaller`, `MenuIdleMotion`, `SandboxWindow`, `Recreo.Editor.asmdef` (UI, TextMeshPro, URP), `ContentTests`. Assets: `Systems.prefab`, the six menu scenes, `UI_AchievementRow`, `UI_LeaderboardRow`, `UI_GuideCard`, `UI_CategoryCard` | Display only; no rule changed. The config is Data registered as a service and read by small cosmetic helpers (UNITY_ARCHITECTURE §14, like `LocalizedText`). 308 / 308 tests. Seen in Play Mode on all six menu screens, on and off; not yet with a real mouse, on a phone or in the Web build |
| 2026-11-03 | **Visual effects for the 3D items and bins (D58)**, the developer's request, each with its own switch in a new **Visual Effects** tab of the Sandbox: **toon shading** (the models' URP Lit materials swapped at run time for copies on a new `Recreo/3D/Toon` shader: flat bands of light, a rim, a crisp highlight), **studio lighting** (a back light behind the models and a studio reflection made in code), **sharper pictures** (render textures drawn 2 × bigger with mipmaps, the timer outline kept the same thickness) and **soft shadows** (a blurred copy of each item's and bin's shape behind it). All on by default. Screen-wide effects (background blur, vignette, colour grading, particles) wait for the final 2D art. New section 5.24; sections 2 (shaders and toon shading, rim light, cubemaps, supersampling and mipmaps), 4.1, 5.9, 5.14, 6.5, 15, 16 updated. v1.6 had been committed earlier the same day | New: `Data/VisualEffectsConfig.cs` + `Data/Config/VisualEffectsConfig.asset`, `Gameplay/View/ModelShadowView.cs`, `Gameplay/View/StudioReflection.cs`, `Art/Shaders/Toon.shader`, `Art/Shaders/SoftShadow.shader` + `M_SoftShadow.mat`, `VisualEffectsTests`. Changed: `ModelStage` (`ModelSlot.PixelScale`), `DraggableItemView`, `BinView`, `Editor/SandboxWindow.cs`, `ContentTests`. Assets: `UI_ItemCard` and `UI_Bin` (`Body/Shadow`), `Gameplay` and `Challenge` (`ModelStage` → Effects, new `BackLight`) | Views only: no game rule changed. The values are Data read live, as `UNITY_ARCHITECTURE.md` §9 asks; the shadows read the config through the stage (§14's renderer exception). 301 / 301 tests. Seen in Play Mode (Level 3, Challenge) on and off; not yet on a phone or in the Web build |
| 2026-10-31 | No game change. **Windows build of v1.6** made for the developer's lecturer (`Builds/Windows_v1.6/Recreo.exe`, 136.4 MB; zip `Builds/Recreo_v1.6_Windows.zip`, 52.7 MB). Section 10.6 now explains how to make a Windows build and what to tell a tester | `GAME_SYSTEMS.md`, `DEVELOPMENT_LOG.md` (Iteration 17) | 0 errors, 0 warnings; the build started and reached Level 1; the developer tests the rest |
| 2026-10-31 | **v1.6, after the developer's first play: the skill check becomes a quick-time event (D56), the Freeze meter (D57), the empty leaderboard text (defect 21).** The Perfect drop ring on the bins is gone (too little time, hidden by the dragged item). Instead a gold token appears now and then (each level's count, window and lifetime in the Sandbox; Challenge by chance with a cooldown); tapping it pauses the game for 5 skill check rounds (Space or tap, each harder); the hits give a points multiplier for the next 5 sorts (×1.2 to ×2) and in Challenge +1 s each; sounds for the token, each hit or miss and the result. The Freeze button is always shown during play with a ring that fills a fifth per first-try sort, greyed until full, pulsing when ready, draining while it runs. The empty Leaderboard no longer says to choose a nickname first. Section 5.20 rewritten; sections 2, 3.3, 3.5, 4.1, 5.2, 5.14, 5.22, 6.2, 6.3, 6.5, 6.10, 10.6, 15, 16 updated | New: `Gameplay/Model/SkillCheckSeries.cs` (`SkillCheckSettings`), `SkillTokenSchedule.cs`, `SkillMultiplier.cs`, `Gameplay/Controller/SkillCheckController.cs`, `Gameplay/View/SkillTokenView.cs`, `SkillCheckPanelView.cs`, `SkillCheckSeriesTests`, `SkillTokenScheduleTests`, `SkillMultiplierTests`, prefabs `UI_SkillToken`, `UI_SkillCheckPanel`, 4 Kenney sounds. Changed: `SkillCheck`, `SkillRingView` (comments), `BinView` (ring and drag events removed), `ItemFieldPresenter` (no bin check; `FreeSpot`), `LevelModel`, `ChallengeModel`, `SortResult`, `FreezeCharge`, `FreezeController`, `HudView` (`FreezeMeter`, `ShowMultiplier`, `SetPauseEnabled`), `SortingController`, `ChallengeController`, both installers, `LevelData`, `ScoringConfig`, `ChallengeConfig`, `PlayFieldConfig`, `AudioConfig`, `GameAudio`, `GameplayEvents`, `TextKeys`, tests. Assets: `UI_Bin` (SkillRing deleted), `Gameplay` and `Challenge` (token, overlay, meter, multiplier label), the levels and configs, `AudioConfig.asset`, both string tables (198 each) | The rules are plain C# (tested); `SkillCheckController` is shared by both modes like `FreezeController`, and each mode decides when a token is due and what the hits are worth. The pause is a real `timeScale` pause; the check runs on real time from the installers' `Update`. 294 / 294 tests. Seen in Play Mode (Level 1 and Challenge, English and Malay) with presses sent from code |
| 2026-10-31 | **v1.6: End Game, the nickname on the Challenge end card, and four play-field extras** (the developer's requests, D49–D54). The pause card's Menu became **End Game**: a level ends with results ("Level Ended", items left missed, no bonus, not a finish), a Challenge run ends like 0:00. Change nickname left the Leaderboard screen; a player with no nickname is asked when a Challenge run ends. **Perfect drop:** a ring on the hovered bin's lid; letting go in its green zone gives +3 points or +2 s. **Mystery item:** a dark silhouette that reveals itself when pointed at; +5 points or +1 s on a first try. **Freeze:** 5 first-try sorts in a row earn a snowflake button (or F) that stops every item's countdown for 3 s. **Rescue:** a missed item can be tapped while it flies to its bin; it comes back for 3 s and earns half. New sections 5.19–5.23; sections 2, 3.3, 3.5, 4.1, 5.2, 5.13, 5.14, 6.2, 6.3, 6.5, 6.10, 15, 16 updated | New: `Gameplay/Model/SkillCheck.cs`, `FreezeCharge.cs`, `Gameplay/View/SkillRingView.cs`, `Gameplay/Controller/FreezeController.cs`, `SkillCheckTests`, `FreezeChargeTests`, `Art/Placeholder/PH_Ring.png`, `PH_Snowflake.png` (generated), 5 Kenney sounds in `Audio/SFX/`. Changed: `LevelModel`, `LevelResult`, `ChallengeModel`, `SortResult`, `FieldItem`, `ItemField`, `ScoringConfig`, `ChallengeConfig`, `PlayFieldConfig`, `AudioConfig`, `GameAudio`, `GameplayEvents`, `ItemFieldPresenter`, `SortingController` (rewritten), `ChallengeController`, `LevelFlowController`, `PauseController`, `PauseView`, `AchievementTracker`, `BinView`, `DraggableItemView`, `HudView`, `ResultsView`, `LeaderboardView`, `LeaderboardController`, `LeaderboardInstaller`, `GameplayInstaller`, `ChallengeInstaller`, `TextKeys`, `ItemOutline.shader`, `Recreo.asmdef` (Input System), tests. Assets: `UI_PausePanel`, `UI_Bin` (SkillRing), `Gameplay` and `Challenge` (FreezeButton; Challenge also NicknamePanel), `Leaderboard` (button and panel deleted), the three config assets, `AudioConfig.asset`, both string tables (192 each) | The rules are plain C# models (tested with fixed rolls); controllers ask them and tell the views; sounds go through five new EventBus messages; End Game reaches the flow through a `PauseController` event wired by each installer. Every number is in a config asset and shows in the Sandbox. 259 / 259 tests. Seen in Play Mode (End Game, nickname, Perfect drop, Mystery, Freeze, Rescue; English and Malay) with pointer events sent from code; not yet with a real mouse, finger or the F key, and the sounds not heard |
| 2026-10-30 | **The sandbox: every look-and-feel value adjustable by hand** (the developer's request). New `PlayFieldConfig` asset with the item size and spacing, the warning time, the timer outline (width, dark edge, colour stops and colours), the 3D items and bins (sizes, angles, padding, spin, lid), the rendering settings, the clock's red time and the pause before the results, all with tooltips and ranges, read while the game runs. New **Recreo → Sandbox (tuning)** window showing it with the levels, Challenge, scoring and the item and bin prefabs. Item size is now one setting (it used to be fixed in the prefab, with a separate spacing value per scene); the 3D values moved from each scene's `ModelStage` into the shared asset; four code constants became settings. No change to how the game looks: the defaults are the shipped values. New section 4.1; sections 1.2, 2 (Inspector attributes, assets in Play Mode, Editor windows), 3.8, 4, 5.4, 5.5, 5.8, 5.9, 5.14, 6.5, 15, 16 updated | New: `Data/PlayFieldConfig.cs`, `Data/Config/PlayFieldConfig.asset`, `Editor/SandboxWindow.cs`, `Editor/Recreo.Editor.asmdef`. Changed: `LifetimeColour` (reads the config), `ModelStage`, `BinView`, `DraggableItemView` (`SetSize`, `SetOutlineStyle`, `SetTimeLeft(fraction, colour)`), `ItemLayerView` (no item size of its own), `ItemFieldPresenter`, `TimerController`, `SortingController`, `ChallengeController`, `GameplayInstaller`, `ChallengeInstaller`, `LifetimeColourTests`, `ContentTests`; `UNITY_ARCHITECTURE.md` (new §9, the rule for every future value). Assets: `Gameplay.unity`, `Challenge.unity` (the Play Field and Config slots) | The config is Data; installers pass it to controllers, which push values into the views; only `ModelStage` holds it itself, because it needs many values every frame. 223 / 223 tests. Live change of the item size and spin seen in Play Mode (Challenge), then set back |
| 2026-10-29 | **v1.5: the developer's 3D items and bins (D46, D48), `GAME_UPDATE_2026-10-24.md` (D45–D47), golden items shorter-lived.** Items and bins are the developer's Blender models, drawn live by small cameras into render textures: each item spins slowly (stops while held or paused, still with Reduce animations); a white outline around the item drains clockwise from 12 o'clock and turns yellow, orange and red as its time runs out (no card, no frame, no blink); a bin's lid opens while an item is dragged over it and closes when it leaves or has gone in; the game's own name tag stays on the bin. Six items swapped (milk carton → plastic milk bottle, aerosol can → clear plastic fruit tray, receipt → used paper towel, broken mirror → dirty food container, broken ceramic plate → disposable diaper, chip packet → plastic spoon and fork); the Glass sentence updated; the item pictures are the Blender renders; the contamination rate and the bin meters removed; a golden item lasts 60 % of a normal one. New section 5.9 (replaces the contamination rate); sections 1.2, 2 (render texture, renderers, layers, shaders and materials, premultiplied alpha, FBX import, quaternions, pooling), 3.3, 3.5, 3.8, 4, 5.1–5.7, 5.11–5.17, 6.3–6.9, 10.5, 10.6, 11, 13–16 updated | New: `Gameplay/View/ModelStage.cs` (`ModelSlot`), `Gameplay/Model/LifetimeColour.cs`, `Art/Shaders/ItemOutline.shader` + `M_ItemOutline.mat`, `Assets/Settings/Renderer3D.asset`, `LifetimeColourTests`; 36 + 4 FBX, 38 textures, 109 materials, 36 renders, 4 bin pictures, 6 item assets. Changed: `WasteItemData` (`model`), `CategoryCatalog` (`binModel`, `binPicture`), `ChallengeConfig` (`goldenLifetimeFactor`), `ChallengeModel`, `FieldItem`, `DraggableItemView`, `BinView` (`Setup` also takes the picture), `Bins`, `ItemLayerView`, `ItemFieldPresenter`, `CategoryCardView`, `HowToPlayController`, `LevelModel`, `LevelResult`, `ResultsView`, `SortingController`, `ChallengeController`, `LevelFlowController`, `TextKeys`, `MotionSettingsService` (comment), `Recreo.asmdef` (URP references), tests. Archived: `Contamination`, `BinContamination` and their tests. Assets: `UI_ItemCard`, `UI_Bin`, `UI_ResultsPanel`, `Gameplay`, `Challenge`, `MainMenu`, `HowToPlay` scenes, `UniversalRP.asset`, `TagManager` (layer 8), the levels and catalogs, both string tables (188 each). Version 1.5, Android code 6 | The models are views only: `ModelStage` is a view helper the installer-made views share; the rules (lifetimes, golden factor, colour) stay in plain C# and are tested. 221 / 221 tests. Seen in Play Mode (Levels 1 and 3, Challenge, menu, How to Play, Recycling Guide; English and Malay; 16:9 and 19.5:9); not yet on a phone or in the web build |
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
