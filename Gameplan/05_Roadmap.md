# 05. Recommended roadmap

Today is 26 Nov 2026. The beta build is due **early December 2026**, and final submission is around **January 2027**. That leaves roughly one to two weeks before beta. Everything below is a recommendation; nothing is approved until you say so (your rule in `CLAUDE.md`: propose first, build only what you approve). New decision numbers would start at **D76** (D73–D75 are already reserved).

## The big fork: when does gameplay become truly 3D?

| Path | What it means | Upside | Risk |
|---|---|---|---|
| **Path 1 (recommended): "Fun first, 3D gameplay after beta"** | Before beta: the consequence system and fun upgrades on the current `ModelStage` gameplay (2D drag over live 3D models). After beta: Stage B B3–B4, then the 3D-only ideas. | Beta measures a stable, more fun game. Low regression risk on phones. | The beta build doesn't yet show inspect/throw/physical bins. |
| **Path 2: "3D gameplay before beta"** | Do B3–B4 now, then add the fun features on top in 3D. | The beta build matches the new 3D title fully. | Every drag/drop path is rewritten in ~1–2 weeks, plus Web/Android builds still don't exist. High chance the beta slips or ships buggy, which hurts RIMMS Confidence scores. |

Path 1 still lets you call it a 3D game honestly: the world, items and bins are live 3D, and the main menu already draws a live 3D town.

---

## Tier 1: before beta (must-do)

| # | Work | From | Effort | 📚 Source flag |
|---|---|---|---|---|
| 1 | **Batch contamination** (A1) + **collection verdict & mistake review** (C2, §C3 #1) | Critique, update prompt | M | ✅ Venturi 2025, Razali 2019, Luo 2019; 📚 any statistic shown |
| 2 | **Restore-the-diorama framing** (C1): lighting/saturation shift first (Unity only), `Mess` prop groups second | Update prompt, reframed | S (lighting) / M (props) | 📚 Cialdini 1990, Keizer 2008 |
| 3 | **Live bin clearing** (B1) + **push-your-luck skill check** (A5) | Critique | S each | Optional: Csikszentmihalyi 1990, Kahneman & Tversky 1979 |
| 4 | **Juice pass**: streak pitch, wrong thud, drag tilt, bin sparkle (D1, D2, §C3 #5, #15) | Critique | S | 📚 Swink 2009, Hicks 2019 🔎 |
| 5 | **Malaysian voice** in feedback strings + witty achievements (E1, E4) | New | S | Optional |
| 6 | **How to Play + one-time tips** for every mechanic, including the new ones (§C3 #13, your standing rule) | Critique | S/M | none |
| 7 | **D73 (60 fps)** + Web & Android builds + Malay/phone QA | Critique, NextUpdate | M | none (your own test data) |

## Tier 2: before beta if time allows

| # | Work | Effort | 📚 |
|---|---|---|---|
| 8 | Real mystery deduction: material cue on hover (A6) | S | Loewenstein 1994 |
| 9 | "When in doubt" General option at low points (A2) | S | 📚 wishcycling source |
| 10 | Rush-hour wave per level (B2) + level intro card (E6) | S | none |
| 11 | Prep before binning as a simple tap/badge (A3, 2D version) | M | ✅ Teh 2020 |

## Tier 3: after beta (or describe as Chapter 6 Future Work)

| # | Work | Effort | 📚 |
|---|---|---|---|
| 12 | Stage B **B3–B4** (bins and items as 3D scene objects) | XL | Update Plass justification (see `07`) |
| 13 | **3D inspect & rotate** (3D-1) | M after B4 | Loewenstein 1994, Malone 1981 |
| 14 | **Bins that fill physically** (3D-2), **throw/flick** (3D-4) | M each after B3–B4 | Swink 2009 |
| 15 | **Split mixed-material items** (A4), 3D prep gestures (A3) | M | 📚 disposal rules per item |
| 16 | Spaced retry of mistaken items (C3) | S | Roediger & Karpicke 2006, Cepeda 2006 |
| 17 | Daily seeded challenge + share card (B3), mutators (B4) | M | Sailer 2017 |
| 18 | New adult-life levels: Raya open house, office pantry, pasar malam (E2) | L each | 📚 per-item rules, festive waste news |
| 19 | Menu town that heals with progress (F1), Night Shift conveyor mode (3D-6) | L / XL | 📚 MRF source |

## Why this order

- Tier 1 answers your **supervisor's explicit request** first and fixes the four biggest "flat for adults" causes (no stakes, pauses, no feedback feel, no tone) using systems you already have.
- Tier 3's 3D ideas are the most *exciting*, but they all depend on B3–B4. Doing them after beta means the beta tests a stable build, and Chapter 4/6 can still describe them (built after beta, or as Future Work).
