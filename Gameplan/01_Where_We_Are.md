# 01. Where we are

## The game today (as described in FYP Report v14)

- Unity, C#, Windows + Android. Report describes "a flat play field with a 2D interface" while items, bins and backgrounds are 3D models (Ch3 §3.2.1).
- Four categories with Malaysian bin colours: Paper (blue), Plastic & Metal (orange), Glass (brown), General Waste (grey). 36 everyday items, checked against Luo et al. (2019), Razali et al. (2019), Teh (2020) (Appendix D).
- **Journey**: 3 levels (Campus, Home Kitchen, Gotong-royong), 2 → 3 → 4 bins, 6 / 12 / 18 items, item lifetimes 10 / 8 / 6 s.
- **Challenge**: all 4 bins, 60 s, 3 lives, combo after 5 first-try sorts, golden items.
- Scoring: +10 first try, +5 second, +2 later; time bonus 1 pt/s left; stars from first-try accuracy (90 / 70 / 50%).
- Extras: Skill check token (5 rounds, pauses game, up to ×2), Mystery silhouettes (revealed on hover), Freeze (3 s), Rescue tap (half points), Full bins in L2–L3 (pause + 1 skill-check round to empty).
- Evaluation: 30 adults (mostly UiTM Jasin students), **RIMMS** (12 items, ARCS), motivation only, measured once after play.

## What the critique says (24 Nov 2026)

1. Engineering is strong, gameplay design is behind it.
2. Six reasons it feels flat for adults: thin core decision, momentum-killing pauses, free mystery reveals, low stakes in Journey, undocumented mechanics, unvetted audio/stiff drag feel.
3. Supervisor's request (a tangible consequence for repeated wrong sorting) is the biggest educational gap. Recommended 3 layers: **batch contamination**, **messy diorama + smog shift**, **collection verdict + mistake review**.
4. Pre-beta: Tier 1 = consequence system, onboarding/How to Play, audio + feel, 60 fps + Web/Android builds.

## What the "Game update prompt" proposes

A detailed build brief for the 3-layer consequence system: contamination after N wrong drops (default 2, or 1 for dirty/food items) into recyclable bins only; bin swaps to dirty model and refuses drops; clean items in that batch are forfeited; "Live Bin Clearing" toggle; `BinContaminated` EventBus event; diorama Degradation 0–3 with `Mess_1..3` Blender prop groups; 1.2 s Aftermath beat; Collection Verdict line on Results.

## What the project's own markdown files add (read 26 Nov 2026)

From `CLAUDE.md`, `DEVELOPMENT_LOG.md`, `NextUpdate.md`, `GAME_SYSTEMS.md`, `REPORT_CHANGES.md`, `UNITY_ARCHITECTURE.md`:

- **Course:** UiTM CS253, Bachelor of Computer Science (Hons.) Multimedia Computing. Final submission around January 2027.
- **Where the code is:** v1.8 in progress on branch `renderer-universal`. Renderer Stage B (D71): B0–B2 built (main menu draws the live 3D town). **B3 (level backgrounds + bins as scene objects) and B4 (items as 3D scene objects with raycast drag) are next.** Iterations 47–49 (D72 cardboard UI, Recycling Guide) not committed. 366 / 366 Edit Mode tests.
- **Decision numbers:** D73 is reserved for the 30/60 fps setting, D74 for the tutorial level, D75 for How to Play. **New ideas from this Gameplan start at D76.**
- **Already in `DEVELOPMENT_LOG.md` §C3 and still waiting for approval:** #1 Mistakes review, #2 Level intro card, #5 drag tilt (lid done, tilt not), #10 Relaxed mode, #12 Bin shuffle, #13 explain extras in How to Play, #15 particle effects. Several Gameplan ideas reuse these, so they don't need to be re-invented.
- **Previously removed:** a contamination *meter/rate* (D39, removed in D47 after the supervisor's review). The new batch-contamination idea must be explained as different (it models a real batch being rejected, not an error percentage).
- **"Prepare before binning" (M5)** was deferred in D18 because it needed new interactions. With 3D interaction now allowed, that reason no longer holds.
- **Standing rules that affect every idea:** How to Play and the Tutorial must be updated with every new mechanic; every tunable value goes in the Sandbox; plain C# models with Edit Mode tests; EventBus between features; ask before raising a Blender triangle limit; prefer a package over an own script; archive, never delete.
- **Report status:** v14 already describes "a flat 2D interface laid over live 3D scenes". `REPORT_CHANGES.md` U90/U91 already track the "2D game" wording. With the new title making Recreo a 3D game, Ch2's line "A 2D layout keeps things simple" (citing Plass et al., 2015) is the main sentence that now needs a new justification.

## Constraints we're designing under

- **Audience 18+**, mostly university students, mostly on their own Android phones.
- **Beta build due early December 2026** (about 1–2 weeks from today). Anything big must be honestly labelled post-beta or Future Work.
- **3D is now allowed** for anything. But Ch1–3 currently justify a 2D interface with Plass et al. (2015); going 3D in gameplay means rewriting that justification (see `07_Report_Impact.md`).
- Architecture rules from `UNITY_ARCHITECTURE.md` (plain C# models + tests, EventBus, Sandbox tunables) still apply to any build.
- RIMMS measures **motivation**, not knowledge. Every new feature should be mappable to an ARCS part so Ch4 §4.5 stays coherent.
