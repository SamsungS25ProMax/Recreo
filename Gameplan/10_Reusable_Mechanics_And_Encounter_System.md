# 10. Proven mechanics to reuse, and the walkable "encounter system" (26 Nov 2026)

The developer's idea: *"Player walks a 3D environment, encounters a messy spot or garbage dump, the screen loads into the drag-and-drop gameplay with the diorama. If the player reaches a goal, the 3D environment gets cleaner."*

**Verdict: yes, it works and it makes sense.** It's a well-known game structure, and it answers the problem in `09` ("walking has no job"): here walking has a clear job, which is finding the mess, and cleaning it has a visible reward. It also keeps walking and sorting **separate**, so the player never has to steer and drag at the same time. That removes the biggest phone-control problem from `09`.

It also matches the game's name: *recreō* = restore. The town is what you restore.

---

## Part 1. Proven mechanics to reuse (genre patterns, not copies of any one game)

These patterns appear in many games, so they're safe to reuse. Describe them as genre conventions, and don't copy any specific game's look, names or levels.

| # | Pattern (where it's common) | How Recreo would use it | Already in Recreo? | Effort |
|---|---|---|---|---|
| 1 | **Overworld → encounter → back to overworld** (classic turn-based RPGs) | Walk the town, step into a dump, sort in the diorama, return to a cleaner town | No (this proposal) | L–XL |
| 2 | **Restoration loop**: the world visibly heals as you play (restoration/cleaning games, eco city-builders) | Dumps turn into clean spots, colour and NPCs return, the recycling corner opens | Partly: dioramas exist; `Mess` props planned | M |
| 3 | **Hub with star-gated areas** (3D platformer hubs) | Stars from encounters unlock the next street or area (kitchen house, community hall) | Stars exist (0–3) | M |
| 4 | **Three-star level rating + replay for a better score** (mobile puzzle games) | Already your star system; show stars on each dump in the town | ✅ Yes | S |
| 5 | **Collection log / encyclopedia** (monster-collecting and fishing games) | Your Recycling Guide; add "found in: Campus dump" to each card | ✅ Yes | S |
| 6 | **Streak/combo with escalating feedback** (rhythm and arcade games) | Combo pitch rising, streak banner | Partly (Challenge combo) | S |
| 7 | **Time-management rush** (cooking/restaurant games: orders pile up) | Rush-hour waves; "lorry arrives in 20 s" | No | S |
| 8 | **Push-your-luck** (dice and card games, roguelites) | Skill check: cash out or go again | No | S |
| 9 | **Inspection gameplay** (document-checking games) | Rotate a 3D item to find the grease stain or code | No (needs B4) | M |
| 10 | **NPC quest giver with simple requests** (life-sim and village games) | "Mak Cik Salmah: the drain behind the warung is blocked, can you help?" leads to an encounter | No | M |
| 11 | **Daily challenge with fixed seed** (puzzle and roguelite games) | Same Challenge run for everyone today | No | M |
| 12 | **Run modifiers / mutators** (roguelites) | "Monsoon", "Lights out", "Raya leftovers" | No | M |
| 13 | **Hold-to-complete / QTE** (action games) | Hold-to-clear bin, chalkboard skill check | ✅ Yes | — |
| 14 | **Photo/share card** (many mobile games) | Before/after picture of the restored spot to share | No | S–M |

**Tip for the report:** reusing proven patterns is a design choice you can defend. Cite a design textbook that describes these conventions instead of the games themselves: 📚 Schell (2019) *The Art of Game Design*, 3rd ed., CRC Press; 📚 Fullerton (2019) *Game Design Workshop*, 4th ed., CRC Press. If your faculty allows citing games as works, you may also cite genre examples in Ch2.

---

## Part 2. The encounter system in Recreo

### The loop
1. **Overworld (3D, walkable):** a small Malaysian neighbourhood. **Reuse the main menu town** (`Diorama_Menu`, already ~440k triangles with shops, a recycling corner and four camera shots).
2. **Encounter:** a visible dump (overflowing bin, litter pile, clogged drain) glows when you're near it. Walk into it or tap it.
3. **Transition:** a short camera push into the dump, then a fade, then the matching **level diorama** with the existing drag-and-drop gameplay (Campus, Kitchen, Gotong-royong, Challenge). The sorting code barely changes.
4. **Goal:** reach the star target (for example 2+ stars, or no contaminated bins).
5. **Return:** back in the town, the dump is replaced by a clean spot. A small celebration plays (sparkle, NPC thanks you, birds return), and the next area unlocks.
6. **Fail state:** no punishment. The dump stays, and you can retry it whenever you like (fits your "player can always go on" rule).

### Mapping to your current content
| Town spot | Encounter = existing level | Unlock condition |
|---|---|---|
| University gate / bus stop | Level 1 Campus (2 bins) | Start |
| A terrace house | Level 2 Kitchen (3 bins) | 2★ on Campus |
| Community hall / surau field | Level 3 Gotong-royong (4 bins) | 2★ on Kitchen |
| Recycling corner | Challenge (endless) | Finish Level 3 |
| (later) Pasar malam, Raya open house | New levels from `03` E2 | Post-beta |

### Controls: phone vs PC
| | PC | Phone |
|---|---|---|
| **Walking** | WASD or click-to-move | **Tap-to-move** (recommended; one thumb, no joystick) |
| **Camera** | Fixed 3/4 isometric / top-down follow camera (not first- or third-person) | Same, no camera control needed |
| **Encounter** | Walk into the dump, or click it | Tap the dump |
| **Sorting** | Unchanged (mouse drag) | Unchanged (finger drag) |

Two decisions make this phone-friendly:
- **Tap-to-move with Unity's NavMesh** (the free *AI Navigation* package). That fits your rule of using a package rather than your own script.
- **A fixed-angle follow camera** (Cinemachine, which you already use). The player never controls the camera, so it can't see the unfinished backs of buildings.

**Camera decision (26 Nov 2026):** isometric / top-down follow camera, chosen because it (1) allows tap-to-move on phones, (2) hides the unfinished backs of the dioramas, and (3) performs well, since a fixed angle limits what's on screen. Sources: `06_Sources_Needed.md` §5.

### Mid-range Android performance
- The town drawn every frame was already measured: ~4.6 ms CPU and ~4.7 ms GPU on your (flagship) phone, held at 30 fps by the frame cap (Iteration 45). A mid-range GPU could be several times slower (my estimate).
- Walking adds a skinned character, NavMesh, and a camera that sees more of the town. Keep it at 30 fps on mid-range by: keeping the town ≤ 450k triangles (or lower, e.g. 300k, for the walkable version); LODs on far props; one low-poly character with a simple Animator; shadows and bloom off in the Web/Android preset.
- **Unload the town when you enter an encounter** (load the Gameplay scene, not additively), so the phone never draws both at once. The transition fade hides the load. Measure load time on a mid-range phone: aim for under ~3 s.

### Scope and risk before beta (early December 2026)
| Piece | Effort |
|---|---|
| Character model (Blender, vertex colours, Diorama shader) + walk animation | M |
| NavMesh, tap/click-to-move, follow camera | M |
| Town: walkable floor, colliders, invisible walls, finishing what the new camera sees | M–L |
| Dumps as encounter triggers + save which ones are cleaned | S–M |
| Clean/dirty versions of each spot + celebration | M |
| Scene flow: town → level → town (replaces the mode-choice menu for Journey) | M |
| How to Play / tutorial update (your standing rule) | S |
| Phone and Web testing | M |
| **Total** | **≈ 2–4 weeks** for one developer with Claude Code. **Too much for an early-December beta** if you also do Tier 1 in `05`. |

### Recommendation: build it in two steps

**Step 1. "Encounter Lite": before beta is realistic (≈ 3–5 days).**
No walking yet. The main menu town shows the dumps as tappable spots. Tapping one **flies the camera there** (your existing Cinemachine camera moves, D69) and loads the level. Cleaning it swaps the spot to its clean version, and the town brightens. This gives you about 80% of the feel (exploring the town, encounters, a restored world) for about 20% of the work, and it doesn't touch the drag-and-drop code.

**Step 2. "Walkable town": after beta (or as Chapter 6 Future Work).**
Add the character, tap-to-move and the follow camera on top of Step 1. Every encounter, clean/dirty spot and save flag from Step 1 is reused unchanged.

This keeps the beta stable while still letting the report say the design is a 3D world you restore.

### Things to watch
- **Walking time is not learning time.** Keep the town small (10–20 s of walking between spots) so most of a session is still sorting. That matters for your cognitive-load argument and for beta sessions that need to be similar in length.
- **Beta consistency:** your log says everyone should start at Level 1 (§C3, "level select deferred to keep beta sessions identical"). Star-gating keeps that true: the first encounter is always Campus.
- **The "mess makes mess" risk** (Cialdini et al., 1990; Keizer et al., 2008): the town shows the mess *as a problem you fix*, so the restoration framing protects you here.

---

## Sources to flag for the report

| Claim | Source |
|---|---|
| Reusing established genre conventions | 📚 Schell, J. (2019). *The art of game design: A book of lenses* (3rd ed.). CRC Press. · Fullerton, T. (2019). *Game design workshop* (4th ed.). CRC Press. |
| Visible progress motivates players to continue (restored town, unlocked areas) | 📚 Kivetz, R., Urminsky, O., & Zheng, Y. (2006). The goal-gradient hypothesis resurrected. *Journal of Marketing Research, 43*(1), 39–58. 🔎 · Nunes, J. C., & Drèze, X. (2006). The endowed progress effect. *Journal of Consumer Research, 32*(4), 504–512. 🔎 |
| Exploration / autonomy as a motivator | 📚 Ryan, Rigby & Przybylski (2006) (see `06`); ✅ Keller (2010) Attention (perceptual and inquiry arousal) |
| Restore framing instead of showing mess as normal | 📚 Cialdini et al. (1990); Keizer et al. (2008) (see `06`) |
| Navigation competes with the learning task (why the town is kept small) | ✅ Plass et al. (2015); 📚 Darken & Sibert (1996) (see `09`) |
| Local, familiar setting raises relevance | ✅ Keller (2010) Relevance; ✅ your existing setting sources |
| NavMesh / Cinemachine as tools | 📚 Unity Manual pages (AI Navigation package, Cinemachine), with access dates, in Ch4 software list |

## Report impact (if built)
- **Fig 3.3 overall flowchart:** Main menu → Play → **Town** → Encounter → Results → Town (instead of the mode choice → Level 1 → 2 → 3).
- **Storyboard Table 3.2:** a new Town scene (and a transition).
- **Table 2.2 ARCS:** Attention (exploration, encounters), Relevance (a Malaysian neighbourhood), Satisfaction (a restored town).
- **Table 3.3:** add the unlock conditions.
- **Table 3.8 black-box tests:** walking, tap-to-move, encounter trigger, return and save of cleaned spots.
- **Ch1 §1.4 scope:** describe the town.
