# Unity Architecture Guide: Loosely Coupled, MVC-Style

A reusable set of conventions for small-to-medium Unity projects. The aim: every script has one job,
depends on as few other scripts as possible, and can be changed without breaking unrelated features.

> Examples use `Game` as the root namespace and `Assets/_Project/` as the root folder.
> Replace both with your project's name when reusing this guide.

---

## 1. Goals

- **Change one thing, touch one place.** Swapping art, tweaking points, or redesigning a screen should not
  require editing gameplay logic.
- **No hidden dependencies.** A script's dependencies are visible in its fields or constructor, never
  discovered at runtime with `Find`.
- **Testable logic.** Game rules live in plain C# classes that can be unit tested without entering Play Mode.
- **Pragmatic, not academic.** Use the structure where it pays off. A 10-line script that spins an icon
  does not need three classes (see [section 14](#14-when-to-bend-the-rules)).

---

## 2. The layers

| Layer | What it is | May know about | Must never touch |
|---|---|---|---|
| **Data** | `ScriptableObject` assets: content and tuning (items, levels, config values) | Nothing | Runtime state, scenes |
| **Model** | Plain C# classes holding runtime state and game rules. Raise C# events when state changes | Data | `MonoBehaviour`, `GameObject`, UI, scenes, Views, Controllers |
| **View** | `MonoBehaviour`s that display things and report input | Its own child components | Models, Controllers, other Views, game rules |
| **Controller** | Plain C# class that connects a Model to its Views and reacts to input | Model, Views, Services, Data | Other features' Models or Views |
| **Service** | Long-lived, cross-cutting systems (audio, scene loading, saving) behind an interface | Core | Gameplay Models or Views |
| **Installer** | One `MonoBehaviour` per scene (or per screen, when one scene holds several screens: the menu since D70), the *composition root*. Creates Models and wires Controllers to the scene's Views | Everything in its scene | Game rules (it only wires) |

Views are **passive**: they never read a Model. Controllers push data into them. (Strictly speaking this
is the MVP flavour of MVC, which suits Unity's UI well.)

---

## 3. Dependency direction

```
                 Installer (one per scene)
                     │  creates & wires
         ┌───────────┼──────────────┐
         ▼           ▼              ▼
       View ◄─── Controller ───► Model ───► Data (ScriptableObjects)
         │  calls    ▲    calls     │
         └─ events ──┘◄── events ───┘
                     │
                     ▼
           Core: Services, EventBus     ← depends on nothing in the game
```

- Arrows point one way. When a Model or View needs to tell someone something, it **raises an event**.
  It never calls "up".
- **Core** (EventBus, service registry, scene loading, bootstrap) depends on nothing game-specific. That is
  what lets you copy it into your next project unchanged.

---

## 4. How the pieces talk

| From → To | Mechanism | Example |
|---|---|---|
| Controller → View | Direct method call | `scoreView.Show(120)` |
| View → Controller | C# `event` on the View | `binView.ItemDropped += OnItemDropped` |
| Controller → Model | Direct method call | `score.Add(10)` |
| Model → Controller | C# `event` on the Model | `score.Changed += scoreView.Show` |
| Feature → Feature | `EventBus<T>` with a struct event | `EventBus<ItemSorted>.Publish(...)` |
| Anything → Service | Interface, passed in by the Installer | `audio.PlaySfx(clip)` |

If you catch yourself writing `someOtherFeature.SomeView.DoThing()`, publish an event instead.

---

## 5. Folder structure

```
Assets/
  ThirdParty/<Name>/            ← downloaded code and art, each with its LICENSE and a SOURCE.md (where, version, date)
  _Project/                     ← everything you made; third-party assets stay outside
    Art/
      Placeholder/              ← temporary art; must be empty before release
      Sprites/
      UI/
      Models/                   ← FBX models, their textures and extracted materials
      Shaders/                  ← shaders only
      Materials/                ← materials (one subfolder per purpose, e.g. ToonStyles/, Fonts/)
      RenderTextures/           ← saved render textures (e.g. a 3D model shown in the UI)
      PostProcessing/           ← URP Volume profiles
    Audio/
      Music/
      SFX/
    Data/                       ← ScriptableObject ASSETS (.asset files)
      Config/                   ← rules and tuning (e.g. ScoringConfig, PlayFieldConfig: see section 9)
      Levels/
      Items/
    Editor/                     ← Editor-only tools, e.g. the Configuration window   (Game.Editor.asmdef)
    Prefabs/
      UI/
    Resources/
      Systems.prefab            ← persistent services; the only thing in Resources
    Scenes/
    Scripts/
      Core/                     ← reusable across projects   (Game.Core.asmdef)
      Data/                     ← ScriptableObject CLASS definitions
      Features/
        MainMenu/
        Gameplay/
          Model/
          View/
          Controller/
          GameplayInstaller.cs
        Audio/
      Game.asmdef
    Tests/
      EditMode/                 ← (Game.Tests.EditMode.asmdef)
```

Render pipeline assets (the URP asset and its renderers) live in `Assets/Settings/`, next to `_Project/`.

Outside `Assets/` (Unity doesn't import them): source files for art tools (Recreo: `BlenderSource/`, the `.blend`
files) and retired assets (`Archive/`). Packages from the Package Manager live in `Packages/` and `Library/`, not here.

Organise by **feature first, then by layer**. Everything about the main menu lives in one folder, and
removing a feature means deleting one folder.

---

## 6. Assembly definitions (compile-time guard rails)

| Assembly | Folder | References |
|---|---|---|
| `Game.Core` | `Scripts/Core` | none |
| `Game` | `Scripts/` (everything except Core) | `Game.Core`, `UnityEngine.UI`, `Unity.TextMeshPro`, `Unity.InputSystem` (if used) |
| `Game.Tests.EditMode` | `Tests/EditMode` | `Game`, `Game.Core` (create it via *Create → Testing → Tests Assembly Folder*, Editor platform only) |
| `Game.Editor` | `Editor/` | `Game`, `Game.Core`; **Include Platforms: Editor only**, so its tools never go into a build |

Why bother:

- If Core ever references gameplay code, **it will not compile**. The dependency rule is enforced, not
  just hoped for.
- Changing a gameplay script no longer recompiles Core, so iteration is faster.

> A script belongs to the nearest `.asmdef` above it in the folder tree, so `Scripts/Core` uses
> `Game.Core` while everything else under `Scripts/` uses `Game`.

---

## 7. Templates

### 7.1 Data: ScriptableObject

```csharp
using UnityEngine;

namespace Game.Data
{
    [CreateAssetMenu(menuName = "Game/Config/Scoring")]
    public class ScoringConfig : ScriptableObject
    {
        [SerializeField] int pointsPerCorrect = 10;
        [SerializeField, Range(0f, 1f)] float threeStarAccuracy = 0.9f;
        [SerializeField, Range(0f, 1f)] float twoStarAccuracy = 0.7f;
        [SerializeField, Range(0f, 1f)] float oneStarAccuracy = 0.5f;

        public int PointsPerCorrect => pointsPerCorrect;
        public float ThreeStarAccuracy => threeStarAccuracy;
        public float TwoStarAccuracy => twoStarAccuracy;
        public float OneStarAccuracy => oneStarAccuracy;
    }
}
```

Data assets are **read-only at runtime**. Never write to a ScriptableObject from code during play: in the
Editor the change leaks into the asset itself. (The developer changing one by hand in the Inspector during Play
Mode is different, and useful: see section 9.)

### 7.2 Model: plain C#, raises events

```csharp
using System;

namespace Game.Gameplay
{
    public class ScoreModel
    {
        public event Action<int> Changed;

        public int Value { get; private set; }

        public void Add(int points)
        {
            Value += points;
            Changed?.Invoke(Value);
        }

        public void Reset()
        {
            Value = 0;
            Changed?.Invoke(Value);
        }
    }
}
```

Rules that do not need state are even simpler as pure static functions:

```csharp
namespace Game.Gameplay
{
    public static class StarRating
    {
        public static int Calculate(float accuracy, Data.ScoringConfig config)
        {
            if (accuracy >= config.ThreeStarAccuracy) return 3;
            if (accuracy >= config.TwoStarAccuracy) return 2;
            if (accuracy >= config.OneStarAccuracy) return 1;
            return 0;
        }
    }
}
```

### 7.3 View: displays things, reports input

```csharp
using TMPro;
using UnityEngine;

namespace Game.Gameplay
{
    public class ScoreView : MonoBehaviour
    {
        [SerializeField] TMP_Text label;

        public void Show(int score) => label.text = $"Score: {score}";
    }
}
```

A View that reports input translates Unity callbacks into plain C# events. It does **not** decide what
the input means:

```csharp
using System;
using UnityEngine;
using UnityEngine.UI;

namespace Game.MainMenu
{
    public class MainMenuView : MonoBehaviour
    {
        [SerializeField] Button playButton;
        [SerializeField] Button quitButton;

        public event Action PlayClicked;
        public event Action QuitClicked;

        void Awake()
        {
            playButton.onClick.AddListener(() => PlayClicked?.Invoke());
            quitButton.onClick.AddListener(() => QuitClicked?.Invoke());
        }
    }
}
```

### 7.4 Controller: connects Model ↔ View

Model → View:

```csharp
using System;

namespace Game.Gameplay
{
    public class ScoreController : IDisposable
    {
        readonly ScoreModel model;
        readonly ScoreView view;

        public ScoreController(ScoreModel model, ScoreView view)
        {
            this.model = model;
            this.view = view;

            model.Changed += view.Show;
            view.Show(model.Value);
        }

        public void Dispose() => model.Changed -= view.Show;
    }
}
```

View input → action:

```csharp
using System;
using Game.Core;
using UnityEngine;

namespace Game.MainMenu
{
    public class MainMenuController : IDisposable
    {
        readonly MainMenuView view;
        readonly ISceneLoader scenes;

        public MainMenuController(MainMenuView view, ISceneLoader scenes)
        {
            this.view = view;
            this.scenes = scenes;

            view.PlayClicked += OnPlayClicked;
            view.QuitClicked += OnQuitClicked;
        }

        void OnPlayClicked() => scenes.Load(SceneNames.Gameplay);
        void OnQuitClicked() => Application.Quit();

        public void Dispose()
        {
            view.PlayClicked -= OnPlayClicked;
            view.QuitClicked -= OnQuitClicked;
        }
    }
}
```

Controllers are plain classes by default. Make one a `MonoBehaviour` only if it genuinely needs
`Update` or coroutines.

### 7.5 Installer: the scene's composition root

```csharp
using System;
using System.Collections.Generic;
using Game.Data;
using UnityEngine;

namespace Game.Gameplay
{
    public class GameplayInstaller : MonoBehaviour
    {
        [Header("Data")]
        [SerializeField] ScoringConfig scoring;

        [Header("Views")]
        [SerializeField] ScoreView scoreView;

        readonly List<IDisposable> disposables = new();

        void Start()
        {
            var score = new ScoreModel();
            disposables.Add(new ScoreController(score, scoreView));
            // ...create the other models and controllers for this scene here
        }

        void OnDestroy()
        {
            foreach (var disposable in disposables) disposable.Dispose();
            disposables.Clear();
        }
    }
}
```

The Installer is the **only** script that knows how its scene fits together. Every reference is assigned
in the Inspector, so a missing one shows up as an empty slot on one object instead of a
`NullReferenceException` somewhere else.

### 7.6 EventBus (Core): cross-feature events

```csharp
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Core
{
    /// Publish/subscribe for events that cross feature boundaries.
    /// Usage: EventBus<LevelCompleted>.Publish(new LevelCompleted(3));
    public static class EventBus<T> where T : struct
    {
        static Action<T> handlers;

        static EventBus() => EventBusRegistry.Register(() => handlers = null);

        public static void Subscribe(Action<T> handler) => handlers += handler;
        public static void Unsubscribe(Action<T> handler) => handlers -= handler;
        public static void Publish(T evt) => handlers?.Invoke(evt);
    }

    static class EventBusRegistry
    {
        static readonly List<Action> clearers = new();

        public static void Register(Action clear) => clearers.Add(clear);

        // Drops stale subscribers when entering Play Mode with domain reload disabled.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ClearAll()
        {
            foreach (var clear in clearers) clear();
        }
    }
}
```

Events are small, immutable structs named in the past tense:

```csharp
namespace Game.Gameplay
{
    public readonly struct ItemSorted
    {
        public readonly bool Correct;
        public ItemSorted(bool correct) => Correct = correct;
    }
}
```

Every `Subscribe` has a matching `Unsubscribe`: `OnEnable`/`OnDisable` in MonoBehaviours, `Dispose` in
plain classes.

```csharp
void OnEnable()  => EventBus<ItemSorted>.Subscribe(OnItemSorted);
void OnDisable() => EventBus<ItemSorted>.Unsubscribe(OnItemSorted);
```

Use the bus **sparingly**, for "something happened that other features might care about". Inside a single
feature, plain C# events are clearer.

### 7.7 Services and bootstrap (Core)

The service registry:

```csharp
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Core
{
    public static class Services
    {
        static readonly Dictionary<Type, object> registry = new();

        public static void Register<T>(T service) where T : class => registry[typeof(T)] = service;

        public static T Get<T>() where T : class =>
            registry.TryGetValue(typeof(T), out var service)
                ? (T)service
                : throw new InvalidOperationException(
                    $"{typeof(T).Name} is not registered. Is Resources/Systems.prefab set up?");

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset() => registry.Clear();
    }
}
```

The bootstrap spawns one persistent `Systems` prefab before any scene loads:

```csharp
using UnityEngine;

namespace Game.Core
{
    public static class Bootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Init()
        {
            var prefab = Resources.Load<GameObject>("Systems");
            if (prefab == null)
            {
                Debug.LogError("Resources/Systems.prefab not found; services are unavailable.");
                return;
            }

            var systems = Object.Instantiate(prefab);
            systems.name = "Systems";
            Object.DontDestroyOnLoad(systems);
        }
    }
}
```

A service is an interface plus a component on the `Systems` prefab, and it registers itself in `Awake`:

```csharp
using UnityEngine;

namespace Game.Core
{
    public interface IAudioService
    {
        void PlaySfx(AudioClip clip);
        void PlayMusic(AudioClip clip);
    }

    public class AudioService : MonoBehaviour, IAudioService
    {
        [SerializeField] AudioSource musicSource;
        [SerializeField] AudioSource sfxSource;

        void Awake() => Services.Register<IAudioService>(this);

        public void PlaySfx(AudioClip clip)
        {
            if (clip != null) sfxSource.PlayOneShot(clip);
        }

        public void PlayMusic(AudioClip clip)
        {
            if (clip == null || musicSource.clip == clip) return;
            musicSource.clip = clip;
            musicSource.Play();
        }
    }
}
```

Scene loading follows the same pattern, so controllers never call `SceneManager` directly:

```csharp
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.Core
{
    public interface ISceneLoader
    {
        void Load(string sceneName);
    }

    public class SceneLoader : MonoBehaviour, ISceneLoader
    {
        void Awake() => Services.Register<ISceneLoader>(this);

        public void Load(string sceneName) => SceneManager.LoadScene(sceneName);
    }
}
```

Why this setup: you can press **Play in any scene** and the services already exist. There is no
"remember to start from the Boot scene" rule.

Only **Installers** call `Services.Get<T>()`. They pass the service into controllers through the
constructor, so Views and Models never see the registry.

---

## 8. Scenes, prefabs and placeholders

- **One scene per major screen**, except the menu: since D70 (14 Nov 2026) the main menu, Recycling Guide,
  Achievements, Leaderboard and Settings are panels of one scene over one 3D town (`MenuScreens`), so moving between
  them loads nothing; each screen keeps its own installer, built when the screen is shown (`OnEnable`) and tidied when
  it is hidden (`OnDisable`). Overlays (pause, results) are panels inside a scene,
  shown and hidden by their controller.
- **Scene names live in one place**, never as string literals scattered around the code:
  ```csharp
  public static class SceneNames
  {
      public const string MainMenu = "MainMenu";
      public const string Gameplay = "Gameplay";
  }
  ```
- **Every reusable UI piece is a prefab** (buttons, bins, popups), so one change updates every copy.
- **Build permanent content in the Editor (editor-first).** Screens, HUDs, panels, cameras and 3D set-ups (a model with
  its own camera and a saved render texture, a 3D background) are saved scene objects, prefabs and assets, visible and
  editable in Edit Mode before pressing Play. A panel that starts hidden is saved switched off in place. Scripts update
  these objects through `[SerializeField]` references; they don't build permanent UI in `Awake`/`Start`/`OnEnable`.
  Only truly dynamic things are created while the game runs (randomly spawned items, pooled objects, list rows made
  from data, per-instance material copies), and their documentation says why and how they are edited in the Editor
  (their prefab or Config asset). An Editor tool that builds a set-up (e.g. *Rebuild … rigs*) saves the scene, so the
  result is ordinary saved content.
- **Placeholder art** lives in `Art/Placeholder/` and is referenced only from Data assets and prefabs,
  never loaded by path in code. Replacing it with final art means swapping a sprite in the Inspector, with
  **zero code changes**. Before release, delete the folder: any "Missing" references that appear show
  exactly what still needs real art.

---

## 9. Tuning values: everything adjustable by hand (the Configuration window)

Any number that changes how the game **looks, feels or plays** must be adjustable in the Inspector, without
touching code, so the developer can fix anything that "doesn't look right". In Recreo they are all reachable from
one Editor window, **Recreo → Configuration (tuning)**.

**Where a value lives**

| Kind of value | Where | Example |
|---|---|---|
| A game rule (points, lives, time limits, how long items last) | The feature's Data asset (one per level or per mode) | `LevelData.itemLifetimeSeconds`, `ChallengeConfig`, `ScoringConfig` |
| Look and feel shared by several scenes (sizes, spacing, colours, 3D framing, effect timings) | One Config asset for the area | `PlayFieldConfig` (item size, timer outline, 3D items and bins, lids, clock warning) |
| How one prefab animates (hover scale, glide time) | `[SerializeField]` fields on the prefab's View | `DraggableItemView.dragScale` on `UI_ItemCard` |
| Layout of one screen | The scene or prefab's RectTransforms | the results card's positions |

**Not allowed for a tunable value:** a `const` or a literal in code; the same field copied onto an object in
several scenes (the copies drift apart); a value that is only right after a code change. True constants stay in
code: maths (2π), file and key names, and limits that define a rule and are covered by its tests.

**How to make a value tunable**

1. Put it in the Config asset as a `[SerializeField]` field with a **`[Tooltip]`** (what it does, its unit, what
   happens at the extremes) and, for numbers, a **`[Range]`** that keeps it in a working range. Group fields with
   `[Header]`.
2. Give it a **default in the field initializer equal to the shipped value** (`float itemSize = 190f;`). Then
   *Reset to defaults* (in the Configuration window, or the Inspector's ⋮ menu) brings back exactly what shipped.
3. **Read it where it is used, not once in `Awake`.** A Controller reads `config.ItemSize` each time it creates an
   item; a per-frame effect reads `config.SpinDegreesPerSecond` in `Update`. A change made during Play Mode then
   shows at once or on the next item.
4. **Pass it in, don't look it up.** The Installer holds the Config in a `[SerializeField]` slot (checked by its
   reference check) and passes it to Controllers. Views receive the values they need from a Controller
   (`view.SetSize(size, overhang)`). The exception: a View that needs many values every frame (a renderer, a
   spinner) may hold the Config in its own slot, like `ModelStage`.
5. **Add a check** for values that would break the game (sizes ≤ 0, stops out of order, a missing layer) to the
   content tests, and let rule tests use a Config made with `ScriptableObject.CreateInstance<T>()`, so they test the
   shipped defaults.
6. **Show it in the Configuration window.** A new Config asset gets a tab (or joins an existing one) in
   `Editor/ConfigurationWindow.cs`: find the asset, then draw its normal Inspector with `Editor.CreateEditor(asset)`. The
   window adds no rules of its own.

**Why a ScriptableObject and not a field on a scene object:** changes made to a scene object during Play Mode are
**thrown away** when Play stops; changes to an asset are **kept**. So the developer can play, adjust until it looks
right, stop, and the value stays. (It also means a test change must be undone by hand, or with *Reset to
defaults*.)

```csharp
[CreateAssetMenu(menuName = "Game/Config/Play Field")]
public class PlayFieldConfig : ScriptableObject
{
    [Header("Items on screen")]
    [Tooltip("Width and height of an item on screen, in pixels of the 1920 × 1080 layout.")]
    [SerializeField, Range(100f, 400f)] float itemSize = 190f;

    public float ItemSize => itemSize;
}

// In the Controller, read when used:
view.SetSize(look.ItemSize, look.ModelOverhang);
```

---

## 10. Rules checklist

**Do**

- Use `[SerializeField]` private fields, exposed through read-only properties when other code needs them.
- Assign references in the Inspector, and wire objects together in the Installer.
- Put any number someone might tweak (points, thresholds, speeds, sizes, colours, timings, item lists) in a Data
  asset, with a tooltip, a range and the shipped value as its default, and show it in the Configuration window (section 9).
- Give each class one responsibility. If its name needs "And" or "Manager", consider splitting it.
- Unsubscribe from every event you subscribe to.
- Write game rules as plain C# so they can be unit tested.

**Don't**

- Use `GameObject.Find`, `FindFirstObjectByType`, `FindObjectsByType`, `SendMessage`, or tag/name
  lookups to reach other objects.
- Put `public static Instance` singletons on gameplay classes. The `Services` registry is the one exception.
- Put game rules in Views (for example, scoring inside `OnDrop`).
- Let a View reference another View or a Model.
- Poll in `Update()` for things that could be events (for example, re-reading the score every frame).
- Write to ScriptableObjects at runtime.
- Wire game logic through Inspector `UnityEvent`s. They are invisible in code and break silently on rename.
  (They are fine for purely cosmetic effects.)
- Hard-code scene names, tags, or resource paths outside one constants class.
- Use a `const` or literal for a value someone may want to tune, or copy a tuning field onto objects in several
  scenes (section 9).

---

## 11. Naming conventions

| Kind | Pattern | Example |
|---|---|---|
| Data (ScriptableObject) | `XxxData` / `XxxConfig` | `LevelData`, `ScoringConfig` |
| Model | `XxxModel` | `ScoreModel`, `LevelModel` |
| View | `XxxView` | `ScoreView`, `BinView` |
| Controller | `XxxController` | `SortingController` |
| Installer | `XxxInstaller` | `GameplayInstaller` |
| Service | `IXxxService` + `XxxService` | `IAudioService`, `AudioService` |
| Event struct | Past tense | `ItemSorted`, `LevelCompleted` |
| Event handler | `OnXxx` | `OnItemSorted` |
| Fields | `camelCase` | `scoreView` |
| Properties, methods, types | `PascalCase` | `PointsPerCorrect` |

---

## 12. Testing

Because Models and rules are plain C#, they can be tested in **Edit Mode**: no Play Mode, and each test
runs in milliseconds.

```csharp
using Game.Gameplay;
using NUnit.Framework;

public class ScoreModelTests
{
    [Test]
    public void Add_RaisesChangedWithNewTotal()
    {
        var model = new ScoreModel();
        int reported = -1;
        model.Changed += value => reported = value;

        model.Add(10);
        model.Add(10);

        Assert.AreEqual(20, reported);
    }
}
```

Run the tests from **Window → General → Test Runner**. These tests double as evidence for a project's
functional testing.

---

## 13. Worked example: one interaction, end to end

In Recreo, the player drops an item card into a bin:

1. **`BinView`** (View) receives Unity's `OnDrop` callback and raises `ItemDropped(bin, card)`. It does
   not know whether the drop was correct.
2. **`ItemFieldPresenter`** (Controller) looks up which item that card shows and raises `Dropped(item, bin)`.
3. **`SortingController`** (Controller) handles it and calls `levelModel.Sort(item, bin.Category)`.
4. **`LevelModel`** (Model) applies the rules: points for this item's attempt go to `ScoreModel` if correct;
   a wrong drop is counted, and the guide is due after enough mistakes. It returns a `SortResult`.
5. **`SortingController`** publishes `EventBus<ItemSorted>` and asks the presenter to show the result:
   the card shrinks into the bin and the bin shows "+10", or the card goes back and the bin shows "Salah".
6. **`GameAudio`** (Audio feature) hears `ItemSorted`, picks the clip from the `AudioConfig` asset, and
   calls `IAudioService.PlaySfx`. Gameplay code never references audio. `AchievementTracker` and
   `RecyclingGuideTracker` hear the same message.
7. **`HudView`** shows the new score through `ScoreModel.Changed` → `ScoreController`.

What a change touches:

| Change | Edit | Untouched |
|---|---|---|
| New correct-sort sound | `AudioConfig` asset | All code |
| Different points or star thresholds | `ScoringConfig` asset | All code |
| Bigger items, slower spin, other outline colours | `PlayFieldConfig` asset (Recreo → Configuration) | All code |
| Items last longer in Level 2 | `Level_2` asset (Item Lifetime Seconds) | All code |
| Redesign how bins look | `BinView` prefab | Rules, controllers |
| Change the sorting rules | `LevelModel` | Views, audio |
| Remove audio entirely | Delete `Features/Audio` | Gameplay still compiles |

---

## 14. When to bend the rules

- **Tiny, self-contained behaviours** (spinning icon, parallax background, button hover tween) can be one
  `MonoBehaviour`. They don't need a Model or Controller.
- **Don't create an interface** until there are two implementations or you need a fake in a test.
  Services are the exception, because many places depend on them.
- **If a controller would contain one line of wiring**, let the Installer do it directly.
- **Cross-cutting display helpers may read one service.** A label component that shows fixed text in the
  current language (for example `LocalizedText`) can call `Services.TryGet<ILocalizationService>()` in
  `OnEnable` and refresh on `LanguageChanged`. It holds no game logic, and wiring every fixed label
  through an Installer would add work without reducing coupling. Text that depends on game state
  (scores, timers, results) still goes through a Controller. The animation helper `UiTween` is the second
  example: it reads the player's Reduce animations setting (`IMotionSettings`, through
  `MotionPreference.Reduced`) so every tween can jump to its end without each view being handed the
  setting. Like `LocalizedText`, it only changes how things look, never what the game does.
- **A renderer-like View may hold its tuning Config itself** (section 9, step 4): `ModelStage` reads sizes,
  angles and the spin speed from `PlayFieldConfig` every frame, so it has its own slot for it instead of being
  handed dozens of values.
- **Editor tools** (the Configuration window) live in their own Editor-only assembly and only draw existing Inspectors;
  they never hold game rules.
- **Per-frame work** (such as a countdown) stays in a plain-C# Controller with a `Tick(float)` method; the
  scene's Installer forwards `Update` to it. The rule itself lives in a testable Model.

The goal is fewer surprises, not more files.
