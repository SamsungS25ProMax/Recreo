# Gameplan: making Recreo more fun for adults (18+)

Created 26 Nov 2026 from a brainstorm thread. **Nothing outside this folder was changed.**

Inputs read:
- `FYP Report v14.pdf` (latest report, v1.8 prototype described in Ch3, Ch4 written)
- `Critique/Recreo Game Design Critique, Improvement & FYP Alignment Brief.pdf` (24 Nov 2026)
- `Critique/Game update prompt.txt` (3-layer wrong-sorting consequence proposal)

Also read: `CLAUDE.md`, `GAME_SYSTEMS.md`, `DEVELOPMENT_LOG.md`, `NextUpdate.md`, `REPORT_CHANGES.md`, `UNITY_ARCHITECTURE.md` (summary of what matters in `01_Where_We_Are.md`).

Context: UiTM CS253 student. The report title has changed, so **Recreo is now a 3D game** (it was strictly 2D before).

New rule from the developer: **3D elements of any kind are now allowed** (this lifts the critique's "lock Stage B at B2" warning as a *design* limit, but not as a *schedule* risk, see `05_Roadmap.md`).

## Files in this folder

**Start with `12_Decisions_Summary.md`** for what's been decided so far.

| File | What it holds |
|---|---|
| `01_Where_We_Are.md` | Short summary of the current game, the critique's verdict, and the constraints we're working under |
| `02_Why_Its_Flat_And_Fun_Pillars.md` | Why adults find it flat, and the five "fun pillars" every new idea is judged against |
| `03_Idea_Bank.md` | Every idea from the brainstorm, grouped, with ARCS link, effort, and a 📚 source flag |
| `04_3D_Opportunities.md` | Ideas that only became possible now that 3D is allowed, plus the 3D risks |
| `05_Roadmap.md` | Recommended order: pre-beta, post-beta, and Chapter 6 future work |
| `06_Sources_Needed.md` | **Master list of every academic/credible source you'll need**, with which idea needs it |
| `07_Report_Impact.md` | Which report chapters, tables and figures each change would make inaccurate |
| `08_Open_Questions.md` | Decisions only you (or your supervisor) can make |
| `09_3D_Environment_Decision.md` | Walkable 3D vs 2.5D, where a player would "walk", shader reuse, Android frame rate |
| `10_Reusable_Mechanics_And_Encounter_System.md` | Proven genre mechanics to reuse, and the walkable town + encounter system (with an "Encounter Lite" step before beta) |
| `11_Assets_And_Requirements.md` | Every asset, package, code system and scene needed, before and after beta, with where to get it and licence/credit notes; Sketchfab rules and the purepoly forest notes (§E) |
| `12_Decisions_Summary.md` | **One-page summary of what's been decided**: direction, encounter system, camera, hardware target, asset sourcing |

## How to read the source flags

- 📚 **SOURCE NEEDED**: the change needs a citation in the report before you can justify it. Suggested sources are in `06_Sources_Needed.md`.
- ✅ **ALREADY CITED**: a source already in the v14 reference list covers it.
- 🔎 **VERIFY**: I'm confident the source exists, but check the exact page/volume/DOI against the original before you cite it. I did not open these papers in this session.

## The one-paragraph pitch

Recreo's name means *to restore*. Lean into that. Make every level a place that **visibly gets cleaner when you sort well and visibly worse when you sort badly**, give adults **real decisions** (inspect the 3D item, rinse it or bin it as General, gamble the skill check or cash out), keep **pressure live** instead of pausing, and wrap it in **Malaysian humour and situations adults actually live in** (Raya open house leftovers, office pantry, condo rubbish chute). The supervisor's "consequence for wrong sorting" becomes the heart of the game instead of a penalty bolted on.
