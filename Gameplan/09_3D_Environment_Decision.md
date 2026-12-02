# 09. Walkable 3D world or 2.5D? (decision note, 26 Nov 2026)

The question: should Recreo become a 3D environment the player walks around in, or stay 2.5D? Where would they walk, would it use the diorama shader, and can Android run it at 30 fps or more?

## Short answer

**Stay 2.5D for the core sorting, and make the diorama alive and explorable without free walking.** Add movement as **camera journeys** (glides along a path or hops between spots) instead of a walking character with a joystick. A walkable hub is possible later, but it isn't the best use of time before beta.

## Why not free walking (for the sorting itself)

1. **Walking isn't the lesson.** Every second spent steering a character is a second not spent deciding bins. That is the extraneous cognitive load your report already warns about (✅ Plass et al., 2015).
2. **Phones.** Most beta testers play on their own Android phones. Free walking needs a virtual joystick plus camera control plus drag-to-bin at the same time. That's three thumb jobs on a small screen, and it's hard to get right in a week.
3. **No clear goal for walking.** You said yourself you can't think where the player would walk. That's a design signal: if the walking has no job, it's padding.
4. **Scope.** A character, animations, collisions, a camera that never clips through walls, and dioramas that look good from every angle (today they're built for one camera, and the backs and sides are unfinished). That's weeks, not days.
5. **The dioramas are designed as miniatures** seen from a fixed camera (`GAME_SYSTEMS.md` §5.29). Walking inside them breaks the tilt-shift "small world" look that makes them charming.

## What to do instead: three ways to make 3D matter

### Option A. "Living diorama" (recommended first, after B3–B4)
The camera stays mostly fixed, like now, but the **world becomes something you interact with**:
- bins stand *in* the scene (Stage B, B3), and items are real scene objects (B4);
- litter lies *in* the diorama (on the bench, near the drain) and you tap it to pick it up and sort it;
- the scene restores as you sort well (idea C1, Recreō);
- the camera does small pushes and pans at key moments (contaminated bin, Aftermath beat).

Effort: M on top of B3–B4. Fits phones. Reuses everything you have.

### Option B. "On-rails clean-up walk" (best answer to "where would they walk?")
The camera **glides along a set path** through the level by itself, like a walk, with no joystick needed. Items appear along the route and you sort them as you pass. Your Cinemachine dolly/spline tooling (D69 menu camera moves) already does the camera part.
- **Level 3 Gotong-royong is perfect for this:** the clean-up crew walks down a kampung street, past the drain, the surau, the warung, and the rubbish piles up as you go. It's a real gotong-royong walk.
- **Campus:** hop between 3 stations (cafeteria → lecture hall corridor → bus stop), one wave each, with "Kuliah tamat!" as the rush-hour wave.
- **Kitchen:** stays fixed (it's one room), maybe one pan from counter to sink to fridge.
- Pace can tighten as the level goes on, which gives the escalating tension adults want.

Effort: M–L per level. Each diorama needs its route modelled and checked from every point on the path, within its triangle limit.

### Option C. Walkable hub (post-beta / Future Work)
If you still want real walking, put it in **the menu town**, not in the levels. The player walks a small avatar around the town to choose levels (the campus gate, the house, the community hall), see the town heal as they progress (idea F1), and visit the Recycling Guide at the recycling corner. Walking there is optional and never timed, so it doesn't fight with sorting.

Effort: L–XL (character, controls, collisions, town backs and sides finished).

## Would it use the same shader as the diorama?

**Yes, reuse it.** `Recreo/3D/Diorama` (`Art/Shaders/Diorama.shader`) gives the Pixel Cel toon look (three tones, soft rim, thin ink) on vertex colours, plus distance haze. Using it everywhere keeps one visual style, and it's already tuned per level through `DioramaConfig` → `DioramaLook` and `MaterialPropertyBlock`.
- **Items and bins** keep their own toon shader (`ToonPixelCel`), which already matches.
- **A walking character (Option C only)** should be modelled in Blender with vertex colours, like the dioramas, and use the same shader so it doesn't look pasted in.
- **What changes:** the tilt-shift/blur becomes URP Depth of Field (already done for the menu in B2). With a moving camera (B or C), the haze needs tuning so far objects don't pop in, and backs and sides of buildings need finishing because the camera now sees them.

## Can Android run it at 30 fps or more?

**30 fps: yes, based on your own measurement. 60 fps: likely on your phone, but not yet measured.**

From `DEVELOPMENT_LOG.md` Iteration 45 (21 Nov 2026), the menu town (~439k triangles) drawn every frame on your phone:
- 34.8 fps average (min 23.9), frame time 32.75 ms;
- but the real work was only **≈ 4.6 ms CPU and ≈ 4.7 ms GPU**. Most of the frame (28 ms) was **waiting**, because the game never sets `Application.targetFrameRate`, so Unity caps phones at 30 fps.
- On paper that work fits inside 16.7 ms, which is what 60 fps needs. **D73 (the 30/60 fps setting)** will let you check it.

What a walking or moving camera adds, and how to keep it safe:
| Extra cost | Keep it safe by |
|---|---|
| More of the scene visible as the camera moves | Keep each level ≤ ~350k triangles (menu ≤ 450k), LODs on far props, occlusion culling for Option C |
| Character animation (Option C) | One low-poly skinned mesh, simple Animator |
| Physics (throwing, piles in bins) | Cap active rigidbodies; simple colliders |
| Shadows / bloom | Already switchable in the Web/Android preset (`DioramaConfig`) |

**Target hardware (the developer, 26 Nov 2026): entry-level gaming desktop + mid-range Android and above**, argued as accessibility (see `06` §4; the income claim is dropped). The phone measured above is very likely your own Galaxy S25 (the report's test device), which is a flagship. A mid-range phone's GPU can be several times slower, so the ~5 ms GPU figure may become roughly 10–20 ms there (an estimate, not measured). That means:
- **30 fps is the safe target** for mid-range with today's dioramas. Make 30 the default on Android if the mid-range test is tight, with 60 as the option (D73 currently plans default 60).
- **Option A (living diorama) and Option B (on-rails walk)** should fit at 30 fps if each level stays within its triangle budget and the Web/Android preset turns shadows/bloom down.
- **Option C (free walking)** is the riskiest on mid-range: more of the world on screen, a skinned character and physics.
- Borrow a mid-range phone (for example a Galaxy A-series or a Redmi Note) for one test session. Its numbers are better evidence for Ch5 than your flagship's.

**Not measured yet, test before beta:** 60 fps, a warm phone after 5–10 minutes of play (thermal throttling), the Web build in a browser, and **a mid-range Android phone**. Your beta testers will use their own phones, which may be much weaker than yours. That one matters most.

## Recommendation

1. **Before beta:** no walking. Do the Tier 1 fun features (`05_Roadmap.md`) and D73, and measure 60 fps plus a mid-range phone.
2. **After beta:** Stage B B3–B4 → Option A (living diorama) → Option B for Level 3 (gotong-royong walk) as the showpiece of "Recreo is a 3D game".
3. **Option C** (walkable menu town hub) only if time is left, otherwise Chapter 6 Future Work.

## Sources to flag for the report

| Claim | Source |
|---|---|
| Free navigation adds load that competes with the learning task | ✅ Plass et al. (2015); 📚 Mayer (2009) coherence principle; 📚 Darken, R. P., & Sibert, J. L. (1996). Wayfinding strategies and behaviors in large virtual worlds. *CHI '96*, 142–149. 🔎 |
| More immersion doesn't automatically mean more learning | 📚 Makransky, Terkildsen & Mayer (2019); Makransky & Petersen (2021) CAMIL 🔎 |
| Why 3D still helps (presence, interest, relevance of a familiar local place) | 📚 Makransky & Petersen (2021); ✅ Keller (2010) Relevance; ✅ Tan & Nurul-Asna (2023) on immersion in serious games |
| Phone frame-rate behaviour (30 fps default, `targetFrameRate`) | 📚 Unity Manual / Scripting API page for `Application.targetFrameRate` (credible technical source, cite with access date) |
| Frame-time results | Your own measurements (Ch5), no external source needed |
| Gotong-royong as a Malaysian community practice (if you describe the walk that way) | ✅ Already used as a setting; add a source only if you make claims about the practice itself |
