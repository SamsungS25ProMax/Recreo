# 04. 3D opportunities (now that 3D is allowed)

You already have real 3D items, bins and dioramas. Until now they were "3D pictures on a 2D play field". These are the ideas where actual 3D interaction adds **fun and learning**, not just looks. Ranked by value-for-effort.

## 3D-1. Inspect & rotate (best adult idea) — M/L
Hold an item to lift it into a close-up; drag to rotate it in 3D. Some items hide the deciding detail:
- a grease stain on the *underside* of a pizza box,
- leftover rice *inside* a food container,
- a recycling resin code moulded on the *bottom* of a plastic tub,
- a crack in a glass jar,
- a plastic lining visible on the rim of a paper cup.

Quick glance = faster but risky; inspect = safe but costs time. That's a genuine adult decision (P1 + P2), and it's only possible in 3D.
- 📚 **SOURCE NEEDED**: curiosity/inquiry — Loewenstein (1994), Malone (1981). Inspection gameplay as precedent — cite *Papers, Please* (Pope, 2013) as a game reference in Ch2 if your faculty allows game citations.
- 📚 **SOURCE NEEDED** for resin codes if you show them (ASTM D7611 or a Malaysian guide) 🔎, and for "cracked/broken glass goes in General" if you use it (check against Luo et al. 2019 ✅ which mentions broken glass).

## 3D-2. Bins that fill up visibly — M
Open or translucent bins where sorted items **pile up physically**. Contaminants sit in the pile with a spreading stain decal. The contamination lesson lands exactly where the player is already looking (fixes the critique's "peripheral blindness" problem).
- Reuses existing item meshes; use simplified colliders and cap the pile at ~8 visible items per bin for mobile.

## 3D-3. Diorama restoration you can see during play — M
Instead of a blurred static backdrop, ease the tilt-shift blur and let the scene react live: litter props vanish on correct streaks, a stray cat returns, lights brighten. Pairs with idea C1 (Recreō: restore).
- Sources: Cialdini et al. (1990), Keizer et al. (2008) — see `06`.

## 3D-4. Flick/throw physics — M
Optional throw control with an arc preview. Style points for distance; spills if you miss (item rolls on the floor and must be picked up). Great on phones.
- Risk: touch precision on small screens. Keep drag as default.

## 3D-5. Camera moments — S/M
Short Cinemachine beats you already have tooling for: a quick push-in on the bin when it gets contaminated, a 1.2 s pan over the restored (or ruined) diorama before Results ("Aftermath beat" from the update prompt).

## 3D-6. Recycling centre "Night Shift" mode — XL (post-beta / Future Work)
A third mode set inside a 3D material recovery facility: items ride a conveyor belt; you pull contaminants off and push items down the right chute. Speed rises each shift; a supervisor NPC rates your purity %. Shows players *what happens after the bin*, which no reviewed app does.
- 📚 **SOURCE NEEDED**: how a MRF works and why contamination matters there (an industry or government report, e.g. a US EPA or WRAP page, or a Malaysian MRF news feature) 🔎.

## 3D-7. Full 3D play inside the diorama (Renderer Stage B, B3–B4) — XL, but already planned
Bins placed in the scene, raycast drag in world space. This is exactly `NextUpdate.md` §8.5 phases **B3** (level backgrounds and bins as scene objects) and **B4** (items as scene objects, raycast drag with the Input System).

**Key point now that the title is 3D:** B3–B4 are the *gateway* for 3D-1 (inspect), 3D-2 (bins that fill), 3D-3 (live restoration) and 3D-4 (throw). Once items and bins are real scene objects, those ideas become fairly cheap. Before B3–B4 they each need hacks on top of `ModelStage` render textures.

Highest regression risk (mouse + touch, every drag and drop rechecked). The critique advised pausing B3–B7 before beta; that advice was about **schedule risk**, not about 3D being wrong. See `05_Roadmap.md` for the two possible paths.

---

## 3D risks you must address (and cite) in the report

| Risk | What to do | Source |
|---|---|---|
| More visual detail can increase extraneous cognitive load and hurt learning | Keep the sorting decision the visual focus; Sandbox toggles; Reduce Animations respected | ✅ Plass et al. (2015); 📚 Mayer (2009) or Sweller (1988) |
| Immersion/presence can rise while learning falls | Use 3D for *information* (inspect, visible piles), not decoration | 📚 Makransky, Terkildsen & Mayer (2019); Makransky & Petersen (2021) CAMIL model 🔎 |
| Mobile performance (Galaxy S25, WebGL) | Profile; LOD; limit physics bodies | Your own test data (Ch5), no external source needed |
| Report currently says "2D interface" and justifies it | Rewrite justification as "3D used where it carries learning information" | See `07_Report_Impact.md` |
