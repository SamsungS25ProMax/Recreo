# CSP650 Mock Presentation & Viva Coaching Guide

> **For Antigravity, Claude Code, or any AI agent:** Read this file whenever the developer asks to learn how Recreo works, prepare for their **UiTM CSP650 mock presentation / viva**, or practise answering examiner questions. Created on **18 Dec 2026 (by Antigravity)** at the developer's request.

---

## 1. How to coach the developer

1. **Ask which mode they want first** (pick one):
   - **Mode A — Guided Walkthrough:** Teach one module at a time in plain English (3–5 short bullets + a quick diagram/example), then check understanding with 1 easy question before moving on.
   - **Mode B — Mock Viva Drill (Examiner Roleplay):** Act as a friendly-but-sharp UiTM CSP650 examiner. Ask **one** question at a time, wait for the developer's spoken/typed answer, grade it honestly (Clarity, Technical Depth, Alignment with Report), and give a tightened 20–30 second version they can actually say out loud.
   - **Mode C — Slide-by-Slide Pitch Rehearsal:** Walk through their actual slide deck / talking script, cut filler, sharpen transitions, and time each section (typically 10–15 minutes + Q&A).
2. **Voice & framing rules (critical for viva):**
   - Teach them to speak as **the system designer and developer** explaining *why* each engineering and design decision was made — clear, confident, plain English, no robotic academic fluff.
   - Never bring internal dev-log noise (patch numbers, minor bug fixes, git history, or coding-agent chatter) into presentation answers. Focus on the **finished architecture, design rationale, and user impact**.
   - Ground every fact in the real project files (`UNITY_ARCHITECTURE.md`, `GAME_SYSTEMS.md`, `DEVELOPMENT_LOG.md`, and the latest CSP650 report). Never invent metrics or features.

---

## 2. The 7 modules to cover

### Module 1 — Project Identity, Problem, Objectives & Scope
- **What Recreo is:** A Malaysian 3D-over-2D educational waste-sorting game for **adults aged 18+** (built in Unity 6.3 URP, C#, targeting **Windows** and **Android**, **Malay** default with **English** toggle).
- **The 4 Malaysian bins (SWCorp separation-at-source):**
  1. **Kertas / Paper** (Blue)
  2. **Plastik & Logam / Plastic & Metal** (Orange)
  3. **Kaca / Glass** (Brown)
  4. **Sisa Am / General Waste** (Grey)
  - *Out of scope (deliberate boundary):* Hazardous waste (batteries, e-waste, chemicals) — none of the four household bins accepts them.
- **Core problem:** Adults know recycling matters, yet still sort look-alike or contaminated items into the wrong bin (causing batch contamination) and lose motivation to practise.
- **Evaluation focus:** Measures **motivation to learn** (affective outcome) using the **RIMMS** questionnaire (12 items, 5-point Likert scale) rather than a knowledge pre/post exam (agreed with supervisor).

### Module 2 — Educational Design Framework (Keller's ARCS Model)
Be ready to map every major game feature directly to **A-R-C-S**:
- **Attention (A):** Live spinning 3D items & opening lids, mystery silhouette items, urgent expiring-item cues, tactile drag tilt & bin squash/sparkles, skill-check quick-time event, colourful handcrafted cardboard aesthetic.
- **Relevance (R):** Everyday Malaysian household items (sardine tin, Milo-style cartons, greasy pizza box, yoghurt cup), authentic Malaysian 4-bin colours & labels, real-life walkable town settings (University Campus, Kitchen, Gotong-Royong), Malay/English toggle, sourced Malaysian recycling facts on Results.
- **Confidence (C):** Guided sky-island & practice-room tutorial (one mechanic per step, hold-to-skip), gentle level progression (2 → 3 → 4 bins), retry after mistake with contextual Hint banner, Rescue missed item, Freeze power-up, *Reduce animations* & *Bin names* accessibility toggles.
- **Satisfaction (S):** Immediate floating points & sparkle feedback, 1–3 star ratings, personal bests & rank titles, 11 unlockable achievements, unlockable Recycling Guide field cards, Challenge mode + local top-10 leaderboard, Collection Report showing whether the recycling truck could accept clean bins.

### Module 3 — Methodology (GDLC)
- Follows the **Game Development Life Cycle (GDLC)**: Initiation → Pre-Production (concept, flowchart, storyboard, Figma wireframes) → Production (iterative Unity & Blender cycles) → Testing (automated unit tests + black-box alpha testing) → Beta Testing (4 Dec 2026 with adult testers; feedback F1–F7 drove real post-beta refinements like hold-to-skip, clearer bin name strips, gentler skill-check heads-up, and loading cards) → Release.

### Module 4 — Software Architecture (`UNITY_ARCHITECTURE.md`)
How to explain Recreo's architecture cleanly in **30 seconds**:
- **Layered separation (no spaghetti MonoBehaviours):**
  1. **Data (`ScriptableObject`):** Levels, waste items, categories, audio, tuning configs — designers tweak numbers in the Inspector without touching code.
  2. **Model (Pure C# classes, zero Unity dependencies):** All game rules — scoring, timers, bin fill, batch contamination, skill checks, achievements, leaderboard, tactile motion curves. *Why it matters:* Because Models don't depend on Unity scenes, we run **438+ fast Edit Mode NUnit tests** automatically to prove game rules never break!
  3. **View (Passive `MonoBehaviour`s):** Only draws UI/3D state and raises C# events (`ItemDropped`, `PauseClicked`). Contains no game rules.
  4. **Controller (Pure C#):** Connects Model and View, listens to View events, updates Models, and tells Views what to show.
  5. **Wiring & Decoupling:**
     - **Scene Installers** (`MainMenuInstaller`, `GameplayInstaller`, `ChallengeInstaller`) wire dependencies cleanly in one place per scene.
     - **`Services`** locator holds cross-scene services (localization, audio, save stores, scene loader, cursor).
     - **`EventBus<T>`** broadcasts decoupled gameplay events (`ItemSorted`, `BinContaminated`, `SkillCheckCompleted`) so audio, achievements, and Recycling Guide unlock automatically without tightly coupling controllers.

### Module 5 — Core Gameplay & Progression Systems
- **Play flow:** Main Menu → Walkable 3D Town (first-time players enter Sky Island → Practice Room tutorial) → Levels 1–3 (2 / 3 / 4 bins, batch contamination active in Levels 2–3) → Challenge Mode unlocks after Level 3 (3 lives, rising speed, combos, golden items, top-10 local leaderboard).
- **3D items & bins over 2D UI (`ModelStage`):** Renders live 3D Blender models on a dedicated `Models3D` layer into RenderTextures (`ItemOutline` drains clockwise around the item's silhouette; bins open lids on hover and visually dirty/fill).
- **Batch contamination & Collection Report:** Three wrong drops contaminate a bin so it refuses drops until held & cleaned via a skill check — forfeiting that bin's current batch points, teaching the real-world cost of throwing dirty/wrong items into recycling bins.

### Module 6 — Art Direction, UI & Rendering Pipeline
- **Engine & Pipeline:** Unity 6.3 with **Universal Render Pipeline (URP)** Universal Renderer (`RendererMain` for the live 3D town/dioramas + UI overlay).
- **Visual identity:** Handcrafted **recycled cardboard & scrapbook** UI (Figma Direction V "Kotak Stensil", permanent marker & handwritten Patrick Hand fonts, one-picture-per-size crumpled cardboard & paper sprites tinted in Unity, masking tape pins, custom `LiquidFill` shader for the Freeze meter) paired with stylised low-poly 3D Blender environments and custom URP toon/diorama shaders.
- **Editor-first tooling:** Custom Unity Editor tools (`Assets/_Project/Editor/`) apply layouts, UI kits, and scene wiring idempotently so prefabs and scenes stay consistent without manual hand-editing.

### Module 7 — Testing, Quality & Examiner Viva Q&A Bank
Drill these realistic UiTM CSP650 examiner questions (aim for crisp 20–30 second answers):
1. *"Why did you target adults (18+) instead of primary school children like most recycling games?"*
2. *"Why does your evaluation measure motivation (RIMMS) instead of a pre-test / post-test knowledge quiz?"*
3. *"How does your game specifically reflect Keller's ARCS model? Give one concrete example for each letter."*
4. *"Explain your Unity code architecture. Why didn't you just put logic inside standard MonoBehaviour scripts?"*
5. *"Why did you use an EventBus and ScriptableObjects? What problem do they solve?"*
6. *"Why are there 4 bins and why are batteries / e-waste excluded?"*
7. *"How did your beta test feedback actually change the game?"* (Give 2–3 crisp examples: hold-to-skip in tutorial, bin names on torn paper strips, gentler skill-check heads-up + loading card.)
8. *"Why is the Challenge leaderboard device-only instead of online?"* (No server/account friction, works offline on campus/Android, keeps scope focused on educational motivation rather than backend ops.)
9. *"How do you keep performance smooth on Android phones with 3D scenes and custom shaders?"* (Low-poly Blender dioramas, single-pass mobile-friendly URP shaders, lightweight presets/toggles, object pooling & RenderTexture sizing.)
10. *"How did you verify that your game rules and localization actually work without bugs?"* (Automated Edit Mode NUnit suite checking scoring, contamination, skill checks, progression, and ensuring every Malay/English localization key exists, plus black-box playtesting.)
11. *"What makes your game look cohesive instead of using mismatched stock assets?"* (Unified recycled-cardboard scrapbook UI, consistent Malaysian 4-bin colour coding, custom Blender dioramas and items, custom URP stylised shaders.)
12. *"What are the main limitations of your current system, and what would you add in future work?"* (Hazardous waste / e-waste drop-off guidance, cloud/online leaderboard, iOS native build requiring macOS/Xcode, expanded Malaysian neighbourhoods & audio polish.)

---

## 3. Quick cheat-sheet for the developer's whiteboard diagram

```
  [ScriptableObject Data]  (Levels, Items, Configs)
             │
             ▼
     [Pure C# Model]  ◄────►  [Controller]  ◄────►  [Passive Unity View]
     (Rules & Math;                 │                (UI, 3D Models, Input)
      438+ Unit Tests)              ▼
                              [EventBus<T>]  ──► Audio, Achievements, Guide
                              [Services]     ──► Localization, Save, SceneLoader
```
