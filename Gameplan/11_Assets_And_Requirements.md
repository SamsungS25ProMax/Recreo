# 11. Assets and everything else needed for the updates (26 Nov 2026)

Checked against the project on 26 Nov 2026: `ASSET_TRACKER.md`, `Packages/manifest.json`, `Assets/ThirdParty/`, `Assets/_Project/Audio/`.

**How to use this list:** each new placeholder gets a `PH_` name and a row in `ASSET_TRACKER.md` (your rule in `CLAUDE.md`). Suggested new ID prefixes: `ENC-` (encounter/town), `FX-` (effects), `AU-` (continue from AU-04), `UI-` (new UI).

Where to get things:
- **🛠 Blender**: build it yourself (with Claude through the Blender MCP), vertex colours, `Recreo/3D/Diorama` shader. Use this for anything Malaysian-specific or that must match the dioramas.
- **⬇ CC0**: download, no credit required (credit anyway in the report). Sources you already use: **Kenney** (SFX). Others: **Quaternius** (low-poly characters/props, CC0), **Poly Pizza** (check each model's licence: some are CC-BY), **ambientCG** (textures, CC0), **OpenGameArt** / **Freesound** (filter by CC0; avoid "NC" licences).
- **⬇ CC-BY**: allowed, but you **must credit** the author, title, licence and link in the game's credits and the report.
- **⚠ Avoid**: anything "Non-Commercial" (NC), "editorial use", ripped game assets, or AI-generated art you can't disclose. Your report already discloses AI use, so keep that up to date (critique §6.1).

---

## A. Before beta (Tier 1 fun features + "Encounter Lite")

### A1. 3D models
| ID | What | Where from | Notes |
|---|---|---|---|
| ENC-01 | **4 dump spots in the menu town** (campus gate, terrace house, community hall, recycling corner), each a **dirty** and a **clean** version | 🛠 Blender, in `Diorama_Menu.blend` as named groups (`Dump_Campus_Dirty` / `_Clean`, …) | Reuse props already in the dioramas (rubbish bags, leaf piles, boxes) and the full-bin models (3D-03). Stay under the town's ~450k triangle limit, or ask to raise it |
| ENC-02 | A small **marker** over each dump (an arrow or "!" sign) | 🛠 Blender, or a world-space UI icon | A locked spot shows a padlock and its star requirement |
| ENC-03 | **"Restored" extras** that appear when a spot is cleaned (flower pots, a cat, birds, a working fountain) | 🛠 Blender (simple), or ⬇ CC0 Quaternius animals | Low-poly, a few hundred triangles each |
| DIO-06 | **`Mess_1..3` prop groups** in Campus, Kitchen, Gotong-royong (for restore/degrade, idea C1) | 🛠 Blender (`build_campus.py` etc.) | From the update prompt; keep each diorama ≤ ~350k triangles |
| 3D-10 | **Contaminated bin** look (×3 recyclable bins) | Reuse `Bin_<NAME>_Dirty` / `_Full` (3D-02, 3D-03) + a "Tercemar" tag | Probably no new model needed |

### A2. VFX (particles)
| ID | What | Where from |
|---|---|---|
| FX-01 | Sparkle at the bin mouth on a first-try sort | Unity Particle System; reuse `PH_Star` / `M_UiSparkle` |
| FX-02 | Contamination "splat" / stain puff on a bin | Particle System + a stain sprite (⬇ Kenney particle pack, CC0) |
| FX-03 | **Clean-up burst** when a town spot is restored (dust → sparkles) | Particle System |
| FX-04 | Smog / dull grading for a degraded diorama | No asset: `DioramaLook` fog, saturation and exposure values |

### A3. Audio (add to `ASSET_TRACKER.md` §5)
| ID | What | Where from |
|---|---|---|
| AU-02 | Distinct **bin full** and **bin emptied** sounds (already open) | ⬇ Kenney CC0 / Freesound CC0 |
| AU-04 | **Bin contaminated** (squelch + low thud) | ⬇ Freesound CC0 |
| AU-05 | **Spot restored** jingle (short, happy) | ⬇ Kenney "Music Jingles" (CC0) |
| AU-06 | **Camera whoosh** for the town → encounter fly-in | ⬇ Kenney CC0 |
| AU-07 | Town ambience (birds, distant traffic, light street noise) | ⬇ Freesound CC0; keep it quiet |
| AU-01, AU-03 | Listen to all 30 SFX and 3 music tracks (still open) | — |
| — | Streak pitch rise | No asset: code (`GameAudio` pitch) |

### A4. UI and fonts
| ID | What | Where from |
|---|---|---|
| UI-01 | **Collection Verdict** line + **mistake review strip** on `UI_ResultsPanel` | Your cardboard kit (D72), no new art |
| UI-02 | Town HUD: star total, "Tap a spot to clean it" hint, locked-spot card ("Need 2★ on Kampus") | Cardboard kit |
| UI-03 | Skill check **Cash Out** button | Cardboard kit |
| UI-04 | **How to Play / one-time tips** pages for contamination, live bin clearing, cash out, the town | Cardboard kit; bin and item pictures already exist |
| 2D-17 | Heart icons for Challenge lives (already open) | 🛠 Figma, or ⬇ Kenney UI (CC0) |
| 2D-31 | **App icon 1024×1024** (needed for the Android/Web beta build) | 🛠 Figma |
| — | Fonts | ✅ Already have **Archivo** and **Saira Stencil One** (OFL licence: credit them) |
| — | String tables | New keys in Malay and English for every new line (your Malay drafts get reviewed) |

### A5. Unity packages
| Package | Status | Needed for |
|---|---|---|
| Cinemachine 3.1.7 | ✅ installed | Camera fly-ins to dumps (reuse D69 camera moves) |
| Input System 1.20 | ✅ installed | Tap on a dump |
| Timeline 1.8 | ✅ installed | Optional: scripted restore celebration |
| UI Particle (`com.coffee.ui-particle`) | ✅ installed | Sparkles over UI |
| **AI Navigation (`com.unity.ai.navigation`)** | ❌ **not installed** | **Not needed for Encounter Lite.** Install only for walking (after beta) |

### A6. Code systems (each a plain C# model + Edit Mode tests + Sandbox values, per `UNITY_ARCHITECTURE.md`)
| System | New / changed |
|---|---|
| `BinContaminationState` + `BinContaminated` event | New (from the update prompt) |
| Live bin clearing toggle (`PauseOnBinEmpty`) | Change to `BinFillController` |
| Push-your-luck in the skill check | Change to the skill check model |
| Collection Verdict + mistake list | Change to the results model/view |
| Diorama degradation/restoration level (0–3) | Change to `DioramaRig` / `DioramaLook` |
| Streak pitch | Change to `GameAudio` |
| **`TownProgress`**: which spots are cleaned, stars per spot, unlocks | New, saved with your existing save data (`GAME_SYSTEMS.md` §13) |
| **`EncounterSpotView`**: tap → camera fly-in → load level → return | New |
| Scene flow: Play → Journey opens the town instead of Level 1 directly | Change to the mode choice and scene loading |
| D73: 30/60 fps setting | Already planned |

### A7. Scenes
- **MainMenu**: add the dump spots, markers, town HUD (Journey would open here, or in a new `Town` scene that copies the menu's town; ask which you prefer).
- **Gameplay**: return to the town after Results instead of going straight to the next level.
- No new scene is strictly required for Encounter Lite.

---

## B. After beta (walkable town + 3D gameplay)

### B1. 3D models and animation
| ID | What | Where from | Notes |
|---|---|---|---|
| ENC-10 | **Player character** (a Malaysian young adult, e.g. a student in a T-shirt and cap; optional tudung variant) | 🛠 Blender (best match with vertex colours), or ⬇ **Quaternius** CC0 characters recoloured | Low-poly, ≤ ~5k triangles; one rig |
| ENC-11 | Animations: idle, walk, pick-up/wave, celebrate | ⬇ Quaternius (CC0, comes with animations), or ⬇ **Mixamo** (free; Adobe's terms allow use in games but not redistributing the raw files: check the current terms and credit it) | Keep to 4–5 clips |
| ENC-12 | **2–4 NPCs** (mak cik, pak cik, kids) who react and give "quests" | Same as ENC-10 | Optional |
| ENC-13 | Town: **walkable floor, invisible walls, finished backs and sides** of anything the follow camera can now see | 🛠 Blender (`Diorama_Menu.blend`) | May push the triangle count; ask before raising the limit |
| 3D-11 | Bins and items as **scene objects** (Stage B B3–B4) | Existing models | Code/scene work rather than new art |
| 3D-12 | Separable parts for **split items** (coffee cup + lid + sleeve, jar + lid) | 🛠 Blender (edit existing item models) | Extend Appendix D |
| 3D-13 | **Grime/stain decals** for inspect & rotate and prep (rinse) | 🛠 Blender (texture paint) or ⬇ ambientCG CC0 | |
| DIO-07+ | New levels (Raya open house, office pantry, pasar malam) | 🛠 Blender | Large: one diorama each |

### B2. Packages and code
| What | Notes |
|---|---|
| **AI Navigation** package | NavMesh bake + `NavMeshAgent` for tap-to-move (fits your "use a package rather than your own script" rule) |
| Cinemachine follow camera (fixed 3/4 angle) | Already installed |
| `PlayerMovement` (tap/click-to-move + WASD), `EncounterTrigger` (walk into the dump) | New |
| Animator Controller for the character | New (`GAME_SYSTEMS.md` §14 lists Animator use) |
| Physics for throw / bins that fill | Built-in physics, already enabled |

### B3. Audio
Footsteps (concrete, grass), NPC "hmm"/"terima kasih" voice blips (record your own, or ⬇ CC0).

---

## C. Not assets, but still required before beta

| Item | Why |
|---|---|
| **Android package ID** (replace `com.DefaultCompany.urp_2d`) | Needed for a real APK (NextUpdate T4) |
| **Web (WebGL) and Android builds**, version bump | The beta needs them (Report Table 3.10) |
| **A mid-range Android test phone** | Your target hardware; your measured phone is a flagship |
| **Commit** Iterations 47–49 (not committed yet) | Safety before big changes (your call, as always) |
| **PlayerPrefs backup** before testing saved-data changes (`TownProgress`) | Your rule in `CLAUDE.md` |
| Credits screen or credits section | CC-BY and OFL items require it |

---

## D. Licences, credits and report sources

**Credits to list (in-game credits and the report):**
- Kenney (CC0), MintoDog music (CC0), Archivo and Saira Stencil One (**SIL Open Font License**: credit and keep the licence file), any Quaternius/ambientCG (CC0, credit anyway), any CC-BY model or sound (**required**: author, title, licence, link), Mixamo if used (Adobe terms).
- Installed GitHub packages: UIEffect, ParticleEffectForUGUI, SoftMaskForUGUI (MIT, mob-sakai), DELTation toon shader (check its licence in the repo), Funplay MCP. Keep their licence files in `Assets/ThirdParty/` or `Packages/`.

**Report changes and sources:**
| Where | What to add | Source |
|---|---|---|
| Table 3.5 Asset List and Table 4.1 Main Assets | New models, VFX, sounds, character | Your own work; licence of each download |
| Table 3.7 Software / Ch4 §4.2.2 | AI Navigation, Mixamo (if used), any new tool | 📚 Unity Manual (AI Navigation), Adobe Mixamo FAQ/terms, with access dates |
| AI-use disclosure | Blender MCP models built with Claude's help | UiTM faculty AI guideline (whatever your faculty issues) |
| Appendix (credits) | Full licence list | Creative Commons licence pages (creativecommons.org/publicdomain/zero/1.0 and /licenses/by/4.0), SIL OFL page |
| Ch2/Ch3 justification for the town, the camera and the controls | See `06_Sources_Needed.md` §4–5 and `10` | Already listed |

---

## E. Downloading 3D assets from Sketchfab (agreed 26 Nov 2026)

### E1. Rules
1. **Low-poly Sketchfab models are allowed.** Filter by licence: use **CC0** or **CC BY**. Avoid CC BY-NC, CC BY-ND, "Editorial" and "Standard/Store" licences unless you've checked they allow use in a game.
2. **Download the original format (usually FBX)**, not the auto-converted GLB/glTF. The original keeps the author's pivots, scale and materials more faithfully, and FBX imports straight into Unity like your own Blender exports.
3. **Folder:** `Assets/ThirdParty/<Name>/` containing:
   - the model (`source/…fbx`) and textures (`textures/…`),
   - **`LICENSE`**: the licence name + link (e.g. CC BY 4.0, https://creativecommons.org/licenses/by/4.0/),
   - **`SOURCE.md`**: title, author, Sketchfab URL, download date, licence, what you changed (e.g. "baked palette into vertex colours, used 6 meshes only"), and where it's used in the game.
4. **Credit every CC BY asset** in the in-game credits and the report appendix, in this format: *"Title" (link) by Author, licensed under CC BY 4.0. Changes: …*
5. **Placing in scenes:** Claude Code with the Funplay Unity MCP can import the FBX and place it in scenes or prefabs, following the editor-first rules in `CLAUDE.md`. Add an `ASSET_TRACKER.md` row for each one.
6. **Look:** convert materials to the `Recreo/3D/Diorama` shader so it matches the dioramas (vertex colours + toon + ink + haze). Check the triangle count against the scene's limit before placing.

### E2. Free Low Poly Forest by purepoly (CC BY 4.0): inspection results
- **Already in the project:** `Assets/ThirdParty/free-low-poly-forest/` with `credits.txt` ("Free Low Poly Forest" (https://skfb.ly/oq6IA) by purepoly, CC BY 4.0), `source/Mining_Pack_Free.fbx`, `textures/PP_Color_Palette.png`.
- **To finish the folder:** add a `LICENSE` and a `SOURCE.md` (rule 3). `credits.txt` can stay.
- **Use only the six `.001` tree and grass meshes.** **Don't place the full FBX**: it's about **1.06 million triangles**, more than double any diorama's budget.
- **Bake the palette texture into vertex colours** (in Blender) so the meshes work with the `Recreo/3D/Diorama` shader, which reads vertex colours.
- **If you keep the palette texture anywhere, set its Filter Mode to Point** (no blurring between palette swatches).
- **Grass: a few dozen instanced clumps only** (GPU instancing on the material), not a carpet, to protect mid-range phone performance.
- Credit it in-game and in the report (Table 3.5 / 4.1 and the credits appendix).
