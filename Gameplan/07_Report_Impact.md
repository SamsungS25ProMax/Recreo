# 07. What these changes would make inaccurate in the report

Based on `FYP Report v14.pdf`. When a change is approved and built, each row becomes a new `REPORT_CHANGES.md` entry (U-number, where, current text, change, source decision), following your existing process. Nothing here has been changed in the report.

## Because the game is now 3D (applies whatever we build)

| Where in v14 | Current text (short) | What to change | Source needed |
|---|---|---|---|
| Ch2 §2.2 (p. 12) | "A 2D layout keeps things simple. The player's attention stays on the sorting itself." (Plass et al., 2015) | Rewrite as: 3D is used where it carries the learning information (item condition, bin contents, consequence in the world), while extraneous detail is kept low | 📚 Mayer (2009); Makransky & Petersen (2021); keep ✅ Plass (2015) |
| Ch3 §3.2.1 Game Concept (p. 30) | "sorts waste on a flat play field with a 2D interface, while … drawn as 3D models" | Match whatever B3–B4 delivers (e.g. "a 3D scene with a 2D interface on top") | — |
| Ch4 §4.3 (p. ~72) | "Recreo is played on a flat 2D interface laid over live 3D scenes" | Same | — |
| Ch4 summary (p. ~80) | "2D interface and 3D items, bins, and settings" | Same | — |
| Ch1 §1.4 / Ch3 hardware (p. ~58) | "stays light enough for a phone" | Back with measured frame time on Android and Web after the 3D change | Your own test data |
| `REPORT_CHANGES.md` U90, U91 | Already track the "2D game" wording and D71 | Close them with the new wording | — |

## Per idea

| Idea | Chapters / tables affected |
|---|---|
| A1 Batch contamination | Ch1 §1.4 scope (game features list), Table 2.2 (ARCS: Relevance), Table 3.1 (C3 wrong drop row), Fig 3.4 sorting loop, Table 3.3 scoring paragraph, Table 3.8 black-box tests, Ch4 §4.4.3/§4.4.4, §4.5.2 Relevance. Explain clearly why it differs from the removed D39/D47 contamination meter |
| C1 Restore / mess diorama | Table 2.2 (Attention, Relevance), storyboard Table 3.2 gameplay scene, Ch4 §4.2.3 Dioramas, §4.3.4 Visual Style |
| C2 Verdict + mistake review | Fig 3.3 results description, storyboard results scene, Ch4 §4.3.3 Panels and Feedback, §4.5.3 Confidence |
| B1 Live bin clearing | Ch3 full-bin paragraph ("must hold the bin and pass one skill check round"), Fig 3.4, Table 3.3 |
| A5 Push-your-luck | Ch3 skill check paragraph and storyboard skill-check scene, Table 3.3 multiplier sentence |
| A6 Mystery deduction | Ch3 sorting loop ("silhouettes until the player points at them"), Fig 4.14 |
| A2 General as safe option | Table 3.3 points (adds a new point value), Table 3.1 |
| A3 Prep before binning | Ch3 game concept, Table 3.3, Appendix D (mark which items need prep), Table 2.2; remove from Ch6 Future Work (it was deferred as M5, D18) |
| A4 Split items | Appendix D (new rows and sources), Table 3.5 asset list |
| D juice pass | Ch4 §4.3.4 Visual Style, Lighting and Sound; Table 2.2 Satisfaction |
| E1 Malaysian voice | Ch4 localisation text; string table counts in `DEVELOPMENT_LOG.md` |
| E2 New levels | Ch1 scope (three levels), Table 3.3, storyboard, Appendix D, Ch4 §4.2.3 |
| Anything new in How to Play / Tutorial | Storyboard How to Play scene, Ch4 §4.3.1 |
| Anything built after beta | Say so in Ch4 and keep it out of the RIMMS results discussion in Ch5, or put it in Ch6 Future Work |

## Keep the evaluation honest

RIMMS measures motivation once after play. Ideas like spaced retry (C3) or mistake review can be justified with learning research, but the report should still say you **do not** measure learning gains (your Ch1 §1.4 and Ch2 §2.3.2 already say this; keep it consistent).
