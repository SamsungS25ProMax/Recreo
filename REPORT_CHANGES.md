# Recreo Report Overhaul Checklist

> Chapters 1 to 3 were rewritten on 11 to 19 Oct 2026: Chapter 1 v5.4, Chapter 2 v1.6, Chapter 3 v1.3. From now on,
> most game changes go into Chapter 4, except changes to the numbers or features that Chapters 1 to 3 name (the
> feature register in `FYPMemoryLog.md` lists where).
>
> **Now (31 Oct 2026):** the current report file is `FYP_Report_v11_REFINED_v2.pdf` (its Chapter 3 describes the game
> as of v1.3). Sections 0–6 below are the completed overhaul checklist. **The open rows are in §7 (v1.5, U59–U66) and
> §8 (v1.6 and the switch from the IPO model to ARCS, U67–U73)**, and §9 (the v1.7 visual effects, menu look, toon styles, Pixel Cel, Freeze liquid, bin glows and full bins, U74–U83,
> from 3 Nov); §8 U69 lists every page where IPO appears.

> **1 Dec 2026:** the current report file is `FYP Report v14.pdf` (26 Nov). **§10** lists what v14 still lacks (the tutorial, D81, and the walkable town, D76: the flowchart and storyboard need big changes), its **28 placeholder figures**, and the software, assets and design ideas that need a **citation or credit** (two CC BY assets are required credits).

Your supervisor approved a **full overhaul of Chapters 1–3** on 11 October 2026, due **within a week**.
Chapters 1–3 should now describe the **final design** (not the original proposal), so this file lists, chapter
by chapter, everything the rewritten report must say. Tick each row off as you write it.

Decision codes (D1–D66) and mechanic codes (M1–M5) are explained, with reasons and dates, in
`DEVELOPMENT_LOG.md` §A6. Row codes (E…, U…) stay the same across versions of this file, so they can be
cited in notes and messages.

**Status:** ⬜ To do · ✅ Done

---

## 0. What the overhauled report is based on

| Area | Old report (June 2026) | Overhauled report | Decision |
|---|---|---|---|
| Target users | Primary school children aged 7–9 (7–12 in Figure 3.2) | **Adults aged 18 and above**; beta testers mainly university students | D9 |
| What is taught | Organic / inorganic / scheduled waste | The **four common Malaysian recycling bins**: Paper (blue), Plastic & Metal (orange), Glass (brown), General Waste; hazardous waste out of scope | D10, D15 |
| Platforms | Windows desktop application | **Windows, Web and Android**, built from one Unity project. No native Apple app; iPhone, iPad and Mac users play the Web version in a browser | D16 |
| Pace | Self-paced, no time pressure | Per-level **timer** with a time bonus; running out of time never ends a level | D11 |
| Motivation features | Score, levels, stars, instant feedback | Kept, plus **achievements** (D12), **contamination rate**, a **Recycling Guide**, **Challenge mode**, **real-life settings** and harder levels for adults (D18) | D12, D18 |
| Language | English | **Malay by default**, English in Settings | D13 |
| Learning content | Sorting only | Sorting, the guide's explanations, and **one sourced fact** per results screen | D14 |
| Evaluation | Motivation of children, Smileyometer, parental consent | **Motivation only** (supervisor), measured with the **RIMMS** questionnaire (12 items, ARCS, 5-point scale); informed consent | D17 |
| Art | Canva, child-friendly | **AI-generated, clean and flat** for adults; placeholders during development | D19 |
| Prototype | — | **v1.3** (17 Oct 2026) has everything in this table except the final art, music and the Web and Android builds (it has placeholder photos and sound effects). You can take screenshots from it to guide the new wireframes | D23 |
| Core loop (17 Oct) | One item at a time, popups for Correct / Incorrect | Items **appear at random spots, several at once, and disappear** if not sorted in time (they blink first); a missed item shows its bin and counts as not right first time; feedback appears **at the bin** (no popups); item names on hover or tap; a streak message; "3, 2, 1" before each level; sound effects. Challenge works the same, and a miss costs a life | D27–D33 |
| Kept unchanged | — | Retry the same item after a mistake; +10 / +5 / +2 by attempt; stars from first-try accuracy (90 / 70 / 50 %); the guide rule; pause; GDLC; IPO model | D1, D7a, D8 |

## 1. Suggested week plan (deadline about Sunday 18 October)

The final submission (finished game, Chapters 4–6) is around **January 2027**; the overall plan is in
`DEVELOPMENT_LOG.md` §A2.

| Day | Focus |
|---|---|
| Sun 11 (tonight) | ✅ Mechanics confirmed and built (v1.2). ✅ Questionnaire: RIMMS. **Chapter 1** (§3 below: E2, E3, U29–U34, U17, U32) |
| Mon 12 | Finish Chapter 1 if needed. Collect 3–5 new sources on adults: gamification or serious games for adults, adult recycling behaviour in Malaysia, SWCorp's four-bin separation guidance, and the ARCS / RIMMS papers |
| Tue 13 – Wed 14 | Chapter 2 (§4): four-bin system, DGBL for adults, existing apps and Table 2.1 |
| Thu 15 – Fri 16 | Chapter 3 (§5): concept, new flowchart and storyboard, level/scoring design, assets, requirements, testing, release |
| Sat 17 | Check every row in this file, fix E1–E4, consistency pass (ages, bins, platforms), similarity / AI check, send |
| Sun 18 | Buffer |

---

## 2. Errors to fix

These are mistakes in the current text, whatever else changes.

| # | Where | Currently says | Change to | Status |
|---|---|---|---|---|
| E1 | Everywhere in Chapters 1 to 3 (incl. §1.4, §2.2, Table 2.1, §2.5.4, §3.2.1, Figure 3.2, §3.2.4, Table 3.7) | Target users are primary school children aged 7–9 (and 7–12 in Figure 3.2) | Target users are **people aged 18 and above**; beta testers are adults, mainly university students (D9) | ✅ |
| E2 | §1.6 Summary, last sentence | "…the entire delivery of the environmental learning programme will be greatly alter" (sentence cut off, wrong verb form) | Complete the sentence, e.g. "…will be greatly enhanced." | ✅ |
| E3 | §1.1, end of first paragraph | "…a crucial component of the learning process.." | Single full stop | ✅ |
| E4 | Table 3.6, TC07 | Expected result: "The game returns to the menu or closes as expected" | One definite result: "Clicking Quit on the main menu closes the application" (Windows and Android; the Web version has no Quit button) | ✅ |

---

## 3. Chapter 1: Introduction

| # | Where | Change | Source | Status |
|---|---|---|---|---|
| U29 | §1.1 Background | Reframe from schoolchildren and classrooms to adults and households. Keep the knowledge–practice gap and DGBL argument; it applies to adults too (your §2.1.3 already uses household studies such as Juliana et al., 2022) | D9 | ✅ |
| U30 | §1.2 Problem statement | Rewrite the three problems for adults. They currently rely on "students". For example: (1) adults know recycling matters but still sort into the wrong bin, which contaminates recyclables (you already raise contamination); (2) little practical knowledge of the four-bin system and of look-alike items; (3) low motivation to keep recycling. Each needs a source about adults | D9, D10 | ✅ |
| U31 | §1.3 Objectives | Keep three objectives. Suggested wording: "To design game elements for a 2D educational game on recycling"; "To develop a **multi-platform** 2D educational game focusing on recycling"; "To evaluate the effectiveness of the developed game in enhancing **users'** motivation to learn about recycling". "Motivation to learn" is exactly what RIMMS measures (U18), so the objective and the questionnaire match | D16, D17 | ✅ |
| U17 | §1.4 Scope | Adults 18+ (D9); four Malaysian bins, hazardous waste excluded (U19, U20); **Windows, Web and Android**, with Apple devices reached only through the Web version (U32); Malay and English (U24); evaluation of motivation only with 30 adult participants | D9, D10, D13, D15–D17 | ✅ |
| U32 | §1.4 Scope (platforms) | One or two sentences on why native Apple builds are excluded: they need a Mac, Xcode and a paid Apple Developer account. Apple users can still play in a browser | D16 | ✅ |
| U33 | §1.5 Significance | Who benefits now: adult players, households, universities and campaigns such as SWCorp's, the environment. Drop "teachers" and "primary school" | D9 | ✅ |
| U34 | §1.6 Summary | Rewrite to match, and fix E2 | — | ✅ |

## 4. Chapter 2: Literature review

| # | Where | Change | Source | Status |
|---|---|---|---|---|
| U19 | §2.1.2, §2.3.1, §2.3.5, Table 2.1 "Input: Content", Figure 2.3 | Replace organic / inorganic / scheduled with the **four Malaysian recycling bins**, with a citation for the bins and colours (e.g. SWCorp separation-at-source guidance). **Remove every claim that organic / inorganic / scheduled is the Malaysian system.** The waste composition figures (food 30.6 %, plastics 21.9 %, paper 15.3 %) can stay | D10 | ✅ |
| U20 | §2.1.2 / §2.1.3 scope wording | Hazardous items (batteries, e-waste, lamps, paint, pesticide) are **out of scope**: none of the four bins is correct for them. Name it as a limitation and future work | D15 | ✅ |
| U35 | §2.2 Specific area | Replace the "2D suits 7-to-9-year-olds" argument with an adult one: short, low-load sessions that fit everyday devices (phone, browser, PC), learning by doing with immediate feedback. Add adult-focused gamification or serious-game evidence; Li et al. (2023) is a general meta-analysis, and Debrenti (2024) is primary maths, so it may need to go | D9, D16 | ✅ |
| U36 | §2.3 IPO model | Keep it. Worth noting: Garris et al. (2002) built the model from instructional and training games, which suits adults. Update Input to the four bins plus timer, achievements, facts and the new mechanics (M1–M4); say the evaluation measures the affective outcome (motivation) only. Add a short subsection on Keller's **ARCS model** (the basis of RIMMS, U18) and map each game feature to Attention, Relevance, Confidence or Satisfaction (mapping in `DEVELOPMENT_LOG.md` §A6, D18); this justifies every mechanic in motivation terms | D17, D18 | ✅ |
| U37 | §2.4 Existing applications, Table 2.1 | Grow Recycling (preschool) and Garbage Sorting (3+) target young children. Either add or replace one with a waste-sorting app or game aimed at adults (search Google Play), or explain why child-oriented games are still the closest comparison. In Table 2.1: Recreo's audience becomes 18+, content the four bins, and add a **Platform** row (multi-platform is part of Recreo's contribution) | D9, D16 | ✅ |
| U38 | §2.5.4 Testing, §2.5.5 Release | Testing: adults; alpha black-box on each platform. Release: Windows, Web and Android builds | D9, D16 | ✅ |
| U39 | §2.6 Summary | Rewrite to match | — | ✅ |

## 5. Chapter 3: Methodology

### Initiation and concept

| # | Where | Change | Source | Status |
|---|---|---|---|---|
| U40 | §3.2.1 Game concept | Rewrite: adults 18+; four Malaysian bins; drag-and-drop on mouse and touch; three levels (2 → 3 → 4 bins); timer; achievements; Malay / English; facts; contamination rate, Recycling Guide, Challenge mode and real-life settings (D18); two modes chosen from Play: **Kembara** (Journey, the three levels) and **Cabaran** (Challenge) (D24); three platforms | D9–D18, D24 | ✅ |
| U41 | Figure 3.2 Operational framework | Ages (E1); Testing "with adults aged 18+"; Release "Windows, Web and Android builds" | D9, D16 | ✅ |

### Flowchart (Figure 3.3 and its paragraph)

| # | Where | Change | Source | Status |
|---|---|---|---|---|
| U2 | Figure 3.3, "Correct bin?" decision | No → "Salah" at the bin (and the guide after repeated mistakes) → the item returns to its spot and can be tried again. **Since 17 Oct:** items appear at random, several at once; a second branch "Item's time runs out?" → Yes → missed (the item flies into its correct bin) → "All items sorted or missed?" → results | D1, D7, D27, D28 | ✅ |
| U3 | Figure 3.3 | Main menu → Play → **mode choice**: Kembara → the levels, Cabaran → Challenge mode (or close → menu). The menu also offers How to Play, the Recycling Guide, Achievements and Settings, each returning to the menu, and Quit | A6 #2, D12, D13, D18, D24 | ✅ |
| U4 | Figure 3.3 | Results screen: Next Level, **Retry Level** (back to the start of the same level), or Menu. After Level 3: Finish → main menu, or Retry | A6 #3, D2, D34 | ✅ |
| U5 | Figure 3.3 | Pause → Resume or Menu; the level timer runs alongside the sorting loop and never ends a level | A6 #4, D11 | ✅ |
| U6 | §3.2.2 flowchart paragraph | "After a 3-2-1 countdown, items appear at random places, a few at a time, and disappear if not sorted in time. An incorrect match shows an error cue at the bin and the item returns to its place to be tried again; after repeated mistakes, a guide names the correct bin and explains why. A missed item flies into its correct bin. The level ends when every item has been sorted or missed." | D1, D7, D27, D28, D32 | ✅ |

### Storyboard (Table 3.1)

New scenes need new low-fidelity wireframes. The game already has the screens for Scenes 1–9, so prototype screenshots can guide them.

| # | Where | Change | Source | Status |
|---|---|---|---|---|
| U22 | Table 3.1 | Scene list: 1 Main Menu, 1a Mode choice (pop-up), 2 How to Play, 3 Gameplay, 4 Correct, 5 Incorrect + guide, 6 Results, 7 Pause, 8 Achievements, 9 Settings, 10 Recycling Guide, 11 Challenge mode | D11–D13, D18 | ✅ |
| U7 | Scene 3 Gameplay | Level 1 shows Paper and Plastic & Metal; Level 2 adds Glass; Level 3 shows all four. New elements: timer, time-up message, the level's real-life setting as the background and its name under the level number (M4). The bins sit at the bottom edge with their lower quarter off-screen, each with its name in the middle (the final bin art will show a logo there); no ground strip | D10, D11, D18, D20, D26 | ✅ |
| U8 | Scene 4 Correct | No longer a popup: the points for the attempt (+10, +5 or +2) rise over the bin, which bounces, with a sound. Present Scenes 4 and 5 as feedback states of the gameplay screen | D8, D30 | ✅ |
| U9 | Scene 5 Incorrect | No popup (D30): "Salah" over the bin, which shakes; the item returns to its place. Add **T2: guide message** (correct bin and reason, in a hint banner that stays until the item is sorted) and **A2: correct-bin highlight**. "Try again" first; on the mistake that leaves only the correct bin, "Here's a hint!" and the guide (1st mistake in Level 1, 2nd in Level 2, 3rd in Level 3) | D7, D7a | ✅ |
| U42 | Scene 6 Results | Items score, time bonus, total, **missed items**, stars, the level's fact, and the contamination rate (M1). Buttons: **B1** Next Level, **B3 Retry Level** (new), **B2** Menu | D11, D14, D18, D27, D34 | ✅ |
| U10 | Scene 7 Pause | New scene: Resume, Menu | A6 #4 | ✅ |
| U16 | Scene 2 How to Play | Four bin cards with their teaching sentences; the example item can be dragged for practice | A6 #9, D10 | ✅ |
| U43 | Scenes 8–9 | Achievements (list, locked and unlocked) and Settings (language, Reset progress with confirmation) | D12, D13 | ✅ |
| U44 | New Scenes 10–11 | **Recycling Guide**: title, count ("x of 36 cards unlocked"), a grid of 36 item cards (locked cards show a lock and the name only), a detail panel (bin, the bin's sentence, the item's hint), Back. **Challenge mode**: score, lives, countdown, a rules line, all four bins, the item; end-of-run screen with score, best score, first-try count, contamination rate and a fact; Play Again, Menu | D18, D21, D22 | ✅ |
| U52 | Scene 1 Main Menu | **B1** Main (Play) in the centre; **B2** Cara Bermain (How to Play) under it; icon buttons at the top right: **?** Recycling Guide, **trophy** Achievements, **gear** Settings; **X** Quit at the bottom right (not in the Web version); the version number at the bottom left. **A1:** every button grows slightly when the pointer is over it, and icon buttons show their name | D12, D13, D16, D18, D23–D25 | ✅ |
| U55 | Scene 3 Gameplay (new elements, 17 Oct) | Items appear at random positions, 2 / 3 / 4 at once; each blinks red before it disappears; pointing at (or tapping) an item shows its name in a small bubble; a missed item shows "Belongs in: [bin]" and flies into that bin, which shows "Missed!"; a streak message ("x3 in a row!"); a "3, 2, 1, Go!" countdown | D27, D31, D32 | ✅ |
| U54 | New Scene 1a Mode choice (pop-up over the menu) | Title "Pilih Mod"; two large buttons, **Kembara** ("Three levels: campus, home kitchen and gotong-royong") and **Cabaran** ("Sort as many as you can before time or lives run out"); an X to close | D24 | ✅ |

### Level and scoring design (Table 3.2 and its paragraph)

| # | Where | Change | Source | Status |
|---|---|---|---|---|
| U21 | §3.2.2 paragraph, Table 3.2 | **Timer** (Level 1 = 45 s, Level 2 = 60 s, Level 3 = 80 s; starting values, see U45) with a **time bonus** of +1 point per full second left. Running out of time doesn't end the level and gives no bonus. Stars still come from first-try accuracy only. Bins **2 → 3 → 4**. Remove "self-paced" | D10, D11 | ✅ |
| U11 | Table 3.2 scoring column | "+10 for a correct first try, +5 for a correct second try, +2 for any later try; no points for an incorrect sort, and the item is retried" plus the time bonus | D8 | ✅ |
| U56 | Table 3.2 and §3.2.2 | Add columns **items on screen at once** (2 / 3 / 4) and **item lifetime** (10 / 8 / 6 s). A missed item scores 0, counts as not right first time (so it lowers the stars) and is shown on the results; it is not counted in the contamination rate. Starting values, to adjust after playtesting | D27, D28 | ✅ |
| U12 | §3.2.2 paragraph | Stars come from first-try accuracy (items right first time ÷ items in the level), and the player can always continue to the next level | D8, D2 | ✅ |
| U45 | Table 3.2 | Add a **setting** column (M4): Level 1 university campus, Level 2 home kitchen, Level 3 gotong-royong (community clean-up). Items **6 / 12 / 18** (look-alike items 0 / 3 / 7); time **45 / 60 / 80 s**. Level 1 is a short warm-up. Say these are starting values that may change after playtesting. Item list per level: `DEVELOPMENT_LOG.md` §A7 | D18, D20 | ✅ |
| U46 | §3.2.2 | **Contamination rate** = wrong drops ÷ all drops, shown on the results screen with a short explanation (M1). **Recycling Guide**: a card unlocks the first time its item is sorted right on the first try, in a level or in Challenge mode (M2, D21). **Challenge mode**: all four bins and all 36 items; 60 s to start; +10 points and +2 s for each first-try sort; 3 lives; a wrong drop costs a life and shows the guide, and the item must still be sorted (no points); the run ends when lives or time run out; the best score is saved on the device (M3, D22). **Since 17 Oct:** items appear and disappear as in the levels, a missed item also costs a life, and every 5 sorted items adds one more item on screen (2 → 5) and shortens their lifetime (9 → 4 s) (D29) | D18, D21, D22, D29 | ✅ |
| U23 | §3.2.2 (new table) | **Achievements**: the 8 existing ones, plus "Panduan Lengkap / Guide Complete" (all 36 cards, M2) and "Juara Cabaran / Challenge Champion" (200 points in one run, M3). The list is in `DEVELOPMENT_LOG.md` A6 | D12, D18 | ✅ |
| U24 | §3.2.1 / §3.2.2 | Malay by default, English in Settings; the choice is saved on the device | D13 | ✅ |
| U25 | §3.2.2 / Scene 6 | One short Malaysian recycling fact per level (Ng et al., 2023; Zainal, 2024; both already cited) | D14 | ✅ |
| U58 | §2.1.2 / Scene 6 | The game's Level 2 fact now matches Chapter 2 §2.1.2: "an estimated 38,427 tonnes of solid waste a day, about 1.17 kg per person" (MIDA, 2021), instead of "about 39,000 tonnes" (Zainal, 2024). The report needs no change; this row records that the game was changed to match it (done 2026-10-22) | D36 | ✅ |

### Asset list (Table 3.3)

| # | Where | Change | Source | Status |
|---|---|---|---|---|
| U27 | Table 3.3 | Four bin sprites; 36 item sprites; three setting backgrounds (M4); achievement, lock and pause icons; music (menu, gameplay, Challenge) and sound effects with one replaceable slot per event (click, pick up, correct, wrong, guide, missed, streak, countdown, go, clock low, time up, level complete, Challenge over, new record, achievement, Recycling Guide card); fonts. Art is **AI-generated in a clean, flat style for adults**; bins differ by colour **and** a logo in the middle of each bin | D10, D19, D26 | ✅ |
| U47 | Table 3.3 / §3.2.3 | Say that **placeholder art** was used during development (generated shapes, and free-licensed photos for backgrounds and item pictures with their source and licence recorded), replaced by the final AI art; sound effects from Kenney's free (CC0) packs | D19, D33 | ✅ |

### Production: hardware and software (Tables 3.4, 3.5)

| # | Where | Change | Source | Status |
|---|---|---|---|---|
| U48 | Table 3.4 Hardware | Add an **Android phone** for testing, and note that players can use a PC, an Android phone or tablet, or any device with a modern web browser | D16 | ✅ |
| U26 | Table 3.5 Software | Unity with **Windows, Web and Android build support**; the **AI image tool** you use; Audacity (sound); Git and GitHub (version control and backup); a free web host for the Web version (e.g. itch.io) | D16, D19 | ✅ except the AI image tool, which isn't chosen yet and isn't listed |
| U15 | Table 3.5 and §3.2.2 | Disclose Claude Code with Funplay Unity MCP as a development aid, and the AI image tool for the art. Check the faculty's AI-use policy for the required wording | D19 | Changed: only the Claude storyboard wireframes are disclosed in Chapter 3 (the developer's choice). Decide on disclosing the AI art before Chapter 4. |

### Testing (§3.2.4, Tables 3.6–3.8)

| # | Where | Change | Source | Status |
|---|---|---|---|---|
| U13 | TC03 | Expected: "An error cue is shown at the bin, no points are awarded, and the item returns to its place for another try" | D1, D30 | ✅ |
| U57 | Table 3.6 | Add the 17 Oct checks: items appear at random and at most 2 / 3 / 4 at once; an item blinks before it disappears; a missed item flies into its bin and is counted on the results; the level ends when every item is sorted or missed; the name bubble on hover; the countdown; in Challenge a miss costs a life and the run gets harder every 5 sorts; Retry Level restarts the same level (18 Oct). Wording and results: `DEVELOPMENT_LOG.md` §A10 (Iterations 9–10) | D27–D32, D34 | ✅ |
| U14 | Table 3.6 | Add the 7 October checks: the guide after repeated mistakes, reduced points on retries, pause and resume, Results → Menu, Level 3 Finish | D2, D7, D8 | ✅ |
| U28 | Table 3.6 | Add the 11 October checks: bins per level (2 / 3 / 4), the guide on the 3rd mistake in Level 3, the timer (countdown, pause, bonus, time-up), achievements (unlock once, toast, list), the language switch and memory, Reset progress, the results fact. Ready-made wording and results: `DEVELOPMENT_LOG.md` §A10 | D10–D14 | ✅ |
| U53 | Table 3.6 | Add the v1.2 checks: contamination rate on the results screen; a Recycling Guide card unlocks on a first-try sort and not after a mistake; Challenge mode (+10 and +2 s, a life lost per wrong drop, the end by lives or time, best score); each level's setting. Ready-made wording and results: `DEVELOPMENT_LOG.md` §A10 | D18, D21, D22 | ✅ |
| U49 | Table 3.6 | Add a **platform** dimension: run the core cases on Windows, Web (desktop and mobile browser) and Android, including drag-and-drop with touch | D16 | ✅ |
| U18 | §3.2.4, Table 3.7, Table 3.8 | Replace the Smileyometer and Fun Toolkit (designed for children) with a questionnaire suited to **adults**, measuring **motivation only**; **5-point Likert scale**; **informed consent only**; one Google Form in BM and English; testers play the **Web version** from a link (Android players may use the APK). **Instrument: RIMMS**, the Reduced Instructional Materials Motivation Survey (Loorbach et al., 2015, *British Journal of Educational Technology*, 46(1), 204–218), a 12-item short form of Keller's (2010) IMMS: 3 items each for Attention, Relevance, Confidence and Satisfaction. Points to make: it measures motivation only; it was validated with adults (Dutch seniors aged 60–70; Cronbach's α .82–.90 in Study 2); it has no reverse-worded items; it is scored per dimension or as a total. Keep its own answer labels (1 = Not true … 5 = Very true) or justify switching to Disagree–Agree. Say how the items were reworded for Recreo and translated into BM (ideally checked by back-translation). Draft items: `DEVELOPMENT_LOG.md` §B2. The old Engagement / Endurability / Recycling-motivation items are dropped | D9, D17 | ✅ |

### Release (§3.2.5)

| # | Where | Change | Source | Status |
|---|---|---|---|---|
| U50 | §3.2.5 | Three builds from one project: Windows (.exe), Web (hosted link; also how Apple users play), Android (APK installed directly; Play Store release is future work) | D16 | ✅ |
| U51 | §3.3 Summary | Rewrite to match | — | ✅ |

Removed: **U1** (inorganic wording), replaced by U19.

---

## 6. Notes for Chapter 4 (later)

- Chapter 4 should have a short section on design refinements made during production, built from
  `DEVELOPMENT_LOG.md` §A6. After this overhaul, Chapter 3 already describes most of them, so only later
  changes will need explaining.
- Draw the final flowchart (§4.3.2 in the sample's structure) from the implemented game.
- **v1.4 (`GAME_UPDATE_2026-10-22.md`, Iteration 12, in progress): D37–D41 are Chapter 4 changes, and so are the
  developer's own additions D42–D44.** Chapters 1–3 stay as they are. Built so far:
  - D37 (UI animation; ARCS Attention), complete: easing, the scene fade, pop-up panels, button press, menu idle
    motion, countdown punch, score count-up, lives and clock feedback, the animated results card (tap to skip),
    list stagger, the Recycling Guide fade, and a Reduce animations setting (the developer's choice); new sounds for
    the results reveal (star, new best, rank up).
  - D38 (personal bests and rank titles; Confidence, Satisfaction): best per level, "New best!" and "Rank up!" badges,
    the rank on the Achievements screen.
  - D39 (contamination meter on each bin; Relevance): each bin shows its own rate during play, above its name tag.
    ❌ Removed again in v1.5 with the contamination rate (D47, §7 below).
  - D40 (Challenge combo and golden item; Attention, Satisfaction): +15 from the 6th first-try sort in a row; rare golden
    items worth double points and +3 s; "Golden items: N of M" on the end card. Challenge Champion stays at 200 points.
  - D41 (nickname and device-only Challenge leaderboard; Satisfaction, Attention): after finishing all three Journey
    levels the player can choose a nickname; Challenge scores then go on a top-10 leaderboard kept only on the device
    (no accounts, no network, no personal data); the end card shows the place or how to join; a new Leaderboard screen
    and main-menu icon. Reset progress keeps the leaderboard (a separate Clear leaderboard button empties it), the
    developer's choice for shared beta laptops. Chapter 6's "online leaderboards" stays future work, but Chapter 4
    should say a device-only leaderboard was built instead.
  - D42 pause menu Restart and Settings; D43 results buttons in the order Menu, Retry Level, Next Level; D44 Music and
    Sound-effects volume sliders.
  Places these touch, for later: Chapter 3 Scene 11 and §3.2.2 (Challenge combo, golden item and the end card's
  leaderboard line), Scene 1 Main Menu (the Leaderboard icon), Scene 3 (bin meters), Scene 6 (button order, best
  score, badges; Finish after Level 3 now opens the nickname pop-up), Scene 7 Pause (Restart, Settings card), Scene 8
  Achievements (rank), Scene 9 Settings (sound sliders, Reduce animations, Clear leaderboard, what Reset clears); new screens for the
  Leaderboard and the nickname pop-up; the flowchart (Fig 3.3: Level 3 → nickname → menu; menu → Leaderboard);
  Chapter 2 Table 2.2 (ARCS mapping); the saved-data and privacy wording (a nickname, kept on the device).
  The full list is added when v1.4 is finished.

---

## 7. v1.5 (29 Oct 2026): the 10-24 update, 3D items and bins, shorter golden items

`GAME_UPDATE_2026-10-24.md` (its decisions D42–D44 became **D45–D47** here, because D42–D44 were taken) and the
developer's 3D models (**D46**, **D48**). Built in Iteration 13 (`DEVELOPMENT_LOG.md` §A3). After the overhaul, most
game changes belong in Chapter 4; the rows marked "Chapter 1–3" change text those chapters already contain.

| # | Where | Currently says | Change | Source | Status |
|---|---|---|---|---|---|
| U59 | Chapter 1 §1.2; Chapter 3 level and scoring design (§3.2.2, look-alike items) and asset list (Table 3.3) | The broken mirror as a look-alike example (glass bottle vs broken mirror) | The broken mirror is gone from the game. Use the **rinsed vs dirty food container** instead (a rinsed plastic container goes in Plastic & Metal; a dirty one in General Waste). Chapter 3's game concept: its example items still exist | D45 | ⬜ |
| U60 | Chapters 1–3 (and rows U40, U42, U44, U46, U53, U56 and §0 above, which describe the earlier version) | The contamination rate (M1) on the results screen and the Challenge end screen | Removed from the game (D47) and, according to the update, already from Chapters 1–3 (Chapter 1 v5.7, Chapter 2 v1.7, Chapter 3 v1.7, 24 Oct). Check no mention is left (problem statement, objectives, IPO input, Table 3.6). Chapter 4: the bin meter (D39) was built in v1.4 and removed in v1.5 | D47 | ✅ in the report per the update; ⬜ check |
| U61 | Anywhere the report lists the items (Chapter 3 tables or appendix, if any) | Milk carton (Paper), empty aerosol can, receipt, broken mirror, broken ceramic plate, chip packet | Plastic milk bottle (**Plastic & Metal**), clear plastic fruit tray, used paper towel, dirty food container, disposable diaper, disposable plastic spoon and fork. Same levels; tricky items still 0 / 3 / 7 (the fruit tray is now tricky, the diaper isn't); Level 2's bins hold Paper 3, Plastic & Metal 5, Glass 4. Sources: Teh (2020), Luo et al. (2019), Razali et al. (2019). The Glass bin's sentence is now "Empty glass bottles and jars can be recycled." | D45 | ⬜ |
| U62 | Chapter 3 asset list (Table 3.3), asset design (§3.2.3), and §0 "Art" above | Art is AI-generated in a clean, flat style (D19), with placeholders during development | The **36 items and 4 bins are the developer's own 3D models, made in Blender 4.4.3**: shown live in 3D in play, and as renders for the item pictures (Recycling Guide, How to Play) and stills of the bins (main menu, How to Play). Any AI-generated art is now only for the remaining 2D assets (backgrounds, buttons, icons). The placeholder item photos (and their credit requirement) are gone | D46 | ⬜ |
| U63 | Chapter 3 Table 3.5 Software (and Chapter 4 §4.2.2) | No 3D tool | Add **Blender 4.4.3** (3D modelling, texturing and rendering of the items and bins) | D46 | ⬜ |
| U64 | Chapter 3 storyboard (Table 3.1): Scene 3 Gameplay, Scene 11 Challenge; Scene 1 Main Menu and Scene 2 How to Play | Items as pictures that blink red before they disappear (U55); flat bin sprites | Each item is a **3D model that turns slowly**; a **white outline** around it works as its timer: it drains clockwise from 12 o'clock and turns yellow, orange and red before the item disappears (no card, no blink). A bin's **lid opens** while an item is dragged over it and closes when it leaves. The bins are 3D, with the bin's name on a tag. Scenes 1 and 2 show still pictures of the 3D bins. If Chapter 3 keeps the earlier design, describe this in Chapter 4 instead (the developer's choice) | D48 | ⬜ |
| U65 | Chapter 3 Table 3.6 (the 17 Oct checks, U57) | "An item blinks before it disappears" | "An item's timer outline drains and changes colour before it disappears"; add "a bin's lid opens while an item is dragged over it". Results: `DEVELOPMENT_LOG.md` §A10 (v1.5 checks) | D48 | ⬜ |
| U66 | Chapter 4 (design refinements, §4.3) | — | v1.5 changes to explain: the six item swaps after the supervisor's content check (D45); the Blender 3D art (D46); the contamination rate and the bin meters removed (D47); the live 3D presentation with the timer outline and the lids (D48, ARCS Attention); a **golden item now lasts 60 % of a normal item's time**, so its outline drains faster, because it is rare (D40 changed, the developer's request). Figures: a spinning item with its outline at a few moments; a bin with its lid open | D40, D45–D48 | ⬜ (Chapter 4) |

---

## 8. v1.6 (31 Oct 2026): End Game, the nickname on the end card, four play-field extras, ARCS as the framework

The current report file is `FYP_Report_v11_REFINED_v2.pdf`. Its Chapter 3 describes the game as of **v1.3** (items
blink red for their last 2 s; the items and bins as 2D sprites rendered from Blender; pause offers resume or menu), so
v1.4, v1.5 and v1.6 are explained in **Chapter 4** as design changes (`DEVELOPMENT_LOG.md` §A6). U64 and U65 above
(the blink and the 2D sprites) still apply, as Chapter 4 changes unless Chapter 3 is updated. Built in Iteration 15
(`DEVELOPMENT_LOG.md` §A3).

| # | Where | Currently says | Change | Source | Status |
|---|---|---|---|---|---|
| U67 | Chapter 3 storyboard Scene 7 Pause (Table 3.1) and the flowchart (Fig 3.3) | Pause offers resume or going back to the menu | The pause card has Resume, Restart, Settings and **End Game** ("Tamatkan Permainan"). End Game in a level shows that level's results ("Level Ended": items not yet sorted count as missed, no time bonus, not a finish: no personal best, no finish achievements); in Challenge it ends the run as if time ran out. From the end card the player picks Menu, Retry or Next. If Chapter 3 keeps the v1.3 design, explain this in Chapter 4 instead (the developer's choice) | D42, D49 | ⬜ |
| U68 | Chapter 4 (design refinements, §4.3) | — | v1.6 changes to explain, each with its ARCS subcategory (log §A9): **End Game** (D49; Confidence, personal control); **Change nickname removed, the nickname asked on the Challenge end card** (D50); a **skill check quick-time event** after Dead by Daylight's skill checks (D56; Attention, Satisfaction: a token on the field pauses the game for 5 rounds, each harder, and the hits give a points multiplier; it replaced a first version on the bins, D51, that left players no time and was hidden by the dragged item, a design change worth explaining); **Mystery item** (D52; Attention, inquiry arousal); **Freeze** power-up with its meter (D53, D57; Confidence, personal control); **Rescue a missed item** (D54; Confidence). Figures: the skill check token and overlay with its result, a silhouetted item, the Freeze button with its meter and icy outlines, a rescue note. If the Leaderboard screen is drawn anywhere, it no longer has Change nickname | D49–D54, D56, D57 | ⬜ (Chapter 4) |
| U69 | Chapters 1–3, everywhere the **IPO model** appears: pages 24–30, 34–35, 37, 38, 41–42, 44 and 72 of v11, and Table 2.3 / Figure 2.3 (read on 31 Oct; page numbers move as the report is edited). §0 above also lists "IPO model" under "Kept unchanged" | The IPO model (input, process, outcome) as the game's framework | **The developer removes it** (D55). ARCS (§2.3.5, Table 2.2, Figure 2.5) is the framework; where a passage used IPO to justify a feature, point to the ARCS part instead (log §A9 has the mapping). Check the objectives, the conceptual framework figure and any table that cites IPO | D55 | ⬜ (the developer) |
| U70 | Chapter 4 §4.5 | (planned as "Implementation of the IPO model") | **"Implementation of the ARCS model"**: one screenshot and paragraph per subcategory or feature group, from `DEVELOPMENT_LOG.md` §A9 (Attention, Relevance, Confidence, Satisfaction, three subcategories each, Keller 2010), linked to the RIMMS items (Table 3.11 in v11) | D55 | ⬜ (Chapter 4) |
| U71 | Chapter 3 §3.2.2 and the AI-use disclosure | The item models were generated with Claude's help through a Blender add-on; the bins were modelled by the developer (p. 52) | **No change needed**: the report is right. The log said the developer made every model and was corrected (D46, 31 Oct). Check that the AI-use disclosure covers the item models and Claude Code (scripting and testing) | D46 | ✅ (report); ⬜ check the disclosure |
| U72 | Chapter 3 Table 3.6 / Chapter 4 alpha testing | The test cases for v1.3 | Add the v1.6 checks if Chapter 4 lists them: End Game in a level and in Challenge; a skill check (the token pauses the game; hits and misses; the multiplier and Challenge's seconds); a mystery item revealed and its bonus; Freeze held the items' time and its meter fills; a rescue tap and its half points; the per-level token count. Results: `DEVELOPMENT_LOG.md` §A10 (v1.6 checks) | D49–D54 | ⬜ (Chapter 4) |
| U73 | Chapter 6 limitations and future work | — | New limitations (log §C2): the skill check's hard last rounds and Space only with a keyboard, the short rescue window, the F key only with a keyboard, the extras not yet explained in How to Play. Future work (§C3): the bonus-clock skill check and bin shuffle (not chosen), introducing the extras in How to Play | D52–D54, D56 | ⬜ (Chapter 6) |

---

## 9. The v1.7 work and after (from 3 Nov 2026): visual effects, the menu look, toon styles, full bins, 3D dioramas

Built in Iterations 18–24 (`DEVELOPMENT_LOG.md` §A3), after v1.6 was committed and pushed. Iterations 18–22 (D58–D65)
were committed and pushed as "Recreo v1.7" on 4 Nov 2026; Iterations 23–24 (the editor-first fixes and the first 3D
diorama, D66) are not committed yet. The developer may still drop some effects, so these rows describe the current
state.

| # | Where | Currently says | Change | Source | Status |
|---|---|---|---|---|---|
| U74 | Chapter 4 (design refinements, §4.3, and asset design, §4.4) | — | Explain **D58**: toon shading, studio lighting (a back light and a studio reflection), sharper pictures and soft shadows on the 3D items and bins, each switchable in the Sandbox; why the effects work on the models and not as full-screen post-processing (the models are drawn into render textures and the UI after post-processing); why screen-wide effects and particles waited for the final 2D art. ARCS: Attention, perceptual arousal (log §A9). Figures: the same moment with the effects off and on; a bin's lid before and after the back light was lowered. Only the effects the developer keeps belong in the report | D58 | ⬜ (Chapter 4) |
| U75 | Chapter 4 §4.2.2 software / the AI-use disclosure | — | The toon, soft-shadow, UI-shadow and backdrop shaders were written with Claude Code (as were the scripts); check the disclosure wording covers shaders | D58, D59 | ⬜ (Chapter 4) |
| U76 | Chapter 4 (design refinements, §4.3) and the storyboard screenshots | — | Explain **D59**, the menu look: soft shadows under buttons, cards, rows and titles; a vignette and gradient over the background; live 3D bins on the main menu; post-processing (colour adjustments, bloom) on the menu screens, each switchable; why the menus' canvases are drawn by their camera (post-processing can't reach an overlay canvas); that the effects follow whatever art is there, so the final art can replace the placeholders. ARCS: Attention, perceptual arousal (log §A9). Figures: the main menu with the effects off and on. Only the effects the developer keeps belong in the report | D59 | ⬜ (Chapter 4) |
| U77 | Chapter 4 (design refinements §4.3, asset design §4.4, software §4.2.2) and the asset/credits table | — | Explain **D60** if a style other than Recreo Toon is kept: the toon style choice (Recreo Toon, Recreo Cel + Ink, Unity Toon Shader, NiloCat Toon Lit, DELTation Toon), and credit any third-party shader that stays in the game (Unity Toon Shader: Unity Technologies, Unity Companion License; NiloCat: ColinLeung-NiloCat, MIT; DELTation: Vladislav Kantaev, MIT; sources in `Assets/ThirdParty/*/SOURCE.md`). Mention the Edit Mode refactor only if useful (permanent rigs and saved assets: better Unity practice). Figures: one item and bin in the kept style next to the v1.6 look | D60 | ⬜ (Chapter 4; after the developer picks) |
| U78 | Chapter 4 (design refinements §4.3, asset design §4.4) and the gameplay screenshots | — | Explain **D61** if kept: the Recreo Pixel Cel style (three tones, a limited palette, an ink outline, the 3D models drawn in coarse pixels on purpose) as the game's look, with matching ink outlines on the UI; and **D62** and **D63**: the Freeze button that fills with liquid and glows when ready (replacing the ring of D57), and the red glow on a wrong bin and green glow on the guide's hint (replacing the yellow highlight). Figures: one item and bin before and after; the Freeze button charging and ready; a wrong drop | D61, D62, D63 | ⬜ (Chapter 4; after the developer decides) |
| U79 | Chapter 3 flowchart (Fig 3.3) as amended in Chapter 4, the storyboard trace, the game rules text and the alpha test cases | Bins take any number of items | Describe **D64, full bins**, as a Chapter 4 design change: in Levels 2–3 and Challenge a bin fills after 4 / 6 / 8 sorted items (D65; missed items don't count) and refuses drops until the player holds it and passes one skill check round (a refused drop costs nothing); the flowchart gains a "bin full?" check before judging a drop and a "hold → skill check → emptied?" loop. Add its test cases (filling, refusal, hold, hit, miss, Level 1 none, misses don't fill, empty again at the next level). ARCS: variability (A3) and personal control (C3), `DEVELOPMENT_LOG.md` §A9. Since 10 Nov 2026 the bin shows a dirty model from half full and a full model with its lid ajar when full (bins v3, U84), instead of a brown tint | D64, D65 | ⬜ (Chapter 4) |
| U80 | Chapter 4 §4.2.2 software and the asset/credits table | — | Credit the packages kept in the game: **UIEffect** and **ParticleEffectForUGUI** (mob-sakai, MIT; the Freeze shine and the sparkles), **SoftMaskForUGUI** (mob-sakai, MIT) if it is used; **Unity Recorder** (Unity) if it is used for the report's gameplay videos. The new shaders (Pixel Cel, pixel sample, liquid fill) were written with Claude Code, like the others (U75) | D61, D62, D64 | ⬜ (Chapter 4) |
| U81 | Chapter 4 (design refinements §4.3; the tuning tools in §4.2 if the Sandbox is described) and Chapter 5's alpha-test defects | — | Explain **D65**, the changes after the developer's own test of v1.7: Pixel Cel drawn in smaller pixels (Pixel Size 2), the pixel look kept the same with Sharper pictures, full bins emptied between levels, only sorted items filling bins, the capacities set from each level's items per bin (4 / 6 / 8), and per-style shader settings in the Sandbox. The four defects (`DEVELOPMENT_LOG.md` §A10, rows 23–26) can be quoted as examples of iterative testing | D65 | ⬜ (Chapter 4–5) |
| U82 | Chapter 4 §4.2 (development method and tools), if the report describes how the game was built in Unity | — | Optional: say that fixed content (screens, HUD, panels, the 3D bin set-ups, materials, render textures) is built and saved in the Unity Editor, visible without running the game, and that only dynamic content (randomly spawned items, list rows from data) is created while the game runs; tuning values live in assets edited in one Sandbox window. Source: the developer's editor-first rule (`CLAUDE.md`, 8 Nov 2026) and Iteration 23 | — (development practice, not a design change) | ⬜ (Chapter 4, optional) |
| U83 | Chapter 3 asset design (backgrounds, Table 3.3/3.5) as amended in Chapter 4 §4.3–4.4, and the main menu and gameplay screenshots | 2D backgrounds (Canva / AI art) | Describe **D66**: the menu and level backgrounds are 3D dioramas (small, detailed miniature scenes) made in Blender, built with Claude's help through a Blender connection and reviewed by the developer (disclose this with the other AI-assisted assets, D19/D46), drawn live a few times a second with toon shading, bloom and a tilt-shift blur, with the same look on Web and Android as on a PC since 14 Nov 2026 (the developer's choice) and a lighter setting kept as a switch in case a phone lags. Figures: the main menu and each level with its diorama (campus, with the flags of Melaka, Malaysia and Sabah; a kitchen; gotong-royong in a taman), each with its own distance fog. The props are modelled from real parts and checked one by one (Iteration 27). Since Iteration 28 (10 Nov) the kitchen's ceiling fan turns and its picture frame can show any image the developer drops in; the faults the developer circled in seven screenshots that day, and the three automatic checks added to catch them (standing, floors, leaning), can be quoted as a round of review (`DEVELOPMENT_LOG.md` §A10, defect 31). Take the figures after the developer's test of Iteration 28. ARCS: Attention, perceptual arousal (§A9) | D66 | ⬜ (Chapter 4; all four built 8 Nov, reworked 10 Nov; the developer's review pending) |
| U84 | Chapter 3 asset design (the bins, Table 3.3/3.5) as amended in Chapter 4 §4.4, the storyboard screenshots with bins, and the AI-use disclosure | The bins are the developer's own 3D models (v2), each with its name on a tag | Describe **bins v3** (10 Nov 2026): each bin carries a picture logo above its name tag (two sheets; a ribbed water bottle and a drink can; a long-necked bottle and a jar with shine streaks; a tied rubbish bag and an apple core; the recycling arrows on the three recyclable bins; redrawn once the same day so the logos can be told apart, `DEVELOPMENT_LOG.md` §A10 defect 32), small added parts (label frame, hub caps, hinge bar), and a dirty and a full version used by full bins (D64). **Disclosure:** the body of each bin is the developer's model; the logo, the added parts and the dirty and full versions were added with Claude's help through the Blender connection and checked by the developer (word it with D46 and D66). Retake any screenshot that shows a bin (main menu, How to Play cards, gameplay) after the developer's test | D26, D46, D64 (bins v3, Iteration 28) | ⬜ (Chapter 4; built 10 Nov, the developer's review pending) |
| U85 | Chapter 4 alpha testing (or Chapter 5, with the other defects) | — | Optional example of a defect found by the developer and fixed at its cause: a black triangle on thin items (sardine tin, coffee jar) came from the ink outline of the toon shaders, not from the models; fixed in the two shaders with one value (Ink Depth Push) instead of changing 28 models (`DEVELOPMENT_LOG.md` §A10, defect 30). The ink shaders were written with Claude Code (U75) | — (a fix, Iteration 28) | ⬜ (Chapter 4–5, optional; the developer's retest pending) |
| U86 | Chapter 3 storyboard (the gameplay screens: bins with a name on a tag) as amended in Chapter 4 §4.3–4.4, every gameplay screenshot, and the software list (§4.2.2) | Each bin shows its name on a white tag | Describe **D67** (13 Nov 2026): in play each bin carries a logo sticker on its front, a white rounded card with the bin's pictogram in its colour and its name on a coloured band (in the player's language), replacing the separate name tag. It came from the developer's own testing: the tag covered the first logo, the first sticker looked wrong in play, and the final one follows two reference pictures (`DEVELOPMENT_LOG.md` §A10, defects 34–35). **Add Figma to the software used** (the stickers were designed there, with Claude's help through the Figma connection: word it with the other AI-assisted assets). A figure can be exported from the Figma file (the stickers with their English and Malay names). ARCS: Confidence, learning requirements (§A9). Retake the gameplay screenshots after the developer's test. **Superseded by D88 (2 Dec 2026): see U122** | D67 | ⬜ (Chapter 4; built 13 Nov; replaced by D88, write D88 instead) |
| U87 | Chapter 3 asset design and storyboard (UI: buttons, panels, icons, fonts; the skill check overlay; Challenge's lives) as amended in Chapter 4 §4.3–4.4, every screenshot, the software list and the credits | Placeholder UI shapes, LiberationSans, lives as "Nyawa: 3", the skill check overlay with its title | Describe **D68** (14 Nov 2026): the pixel UI kit chosen by the developer from eleven mockup directions made in Figma (figure: the Figma page), drawn as pixel art by a Python script (figure: the sprite sheet); the fonts Pixelify Sans and Press Start 2P (credit both, SIL Open Font Licence 1.1); every title on a recycled-cardboard plate; the skill check as a compact chalkboard card with the multiplier in its ring; three hearts for Challenge's lives. Add Figma and Python (Pillow) to the software list. ARCS: Attention, perceptual arousal; Confidence, learning requirements (§A9). Retake every screenshot after the developer's test | D68 | ⬜ (Chapter 4; superseded by U93 for the look and the fonts, D72; the hearts and the chalkboard skill check still apply) |
| U88 | Chapter 3 storyboard and flowchart (screen changes; the Recycling Guide, Achievements, Leaderboard and Settings screens' backgrounds) as amended in Chapter 4 §4.3, the ARCS mapping (§4.5), every screenshot of those four screens, the software list | Flat backgrounds; every screen change fades to black | Describe **D69** (14 Nov 2026): the four screens show the main menu's 3D town from their own spots, and the camera flies there and back with Cinemachine (no fade to black; How to Play, Journey and Challenge keep the fade); the town behind their text is blurred and washed light. Figure: a frame from a move. Add Cinemachine (Unity package) to the software list. ARCS: Attention, perceptual arousal (§A9). Retake the four screens' screenshots after the developer's test | D69 | ⬜ (Chapter 4; built 14 Nov, the developer's review pending) |
| U89 | Chapter 3 storyboard and flowchart (the screens and how they connect), Chapter 4's description of the game's structure (scenes and screens), any figure or table listing the scenes | Eight scenes, one per screen | Describe **D70** (14 Nov 2026): the main menu, Recycling Guide, Achievements, Leaderboard and Settings are five screens of one menu scene over one 3D town, so moving between them loads nothing; How to Play, the levels and Challenge are separate scenes (four scenes in all). Explain why (the developer's test found a pause when a screen opened; measured, it came from switching scenes) | D70 | ⬜ (Chapter 4) |
| U90 | Chapter 3 (as amended in Chapter 4): §3.2.2 art ("Recreo remains a 2D game; however, the 36 waste items and the four bins were modelled in 3D ... rendered into 2D images"), §3.2.3 hardware ("As a 2D game, Recreo is light on hardware"), §3.2.3 software ("the Unity game engine, which supports 2D games"; Table 3.7: "Building and assembling the 2D game"), §3.3 Summary ("The game concept is a 2D game made in Unity"). Found in `FYP_Report_v11_REFINED_v2.pdf` on 21 Nov 2026 | Recreo is a 2D game | Once stage B changes the look (phase B2 onwards), describe Recreo as a drag-and-drop game with a 3D world and a 2D interface on top; the hardware sentence needs the frame time measured on Web and Android (B1). Phase B0 alone doesn't make these sentences wrong: the game still looks 2D with 3D pictures in it | D71 | ⬜ (due now: B2, 21 Nov 2026, shows the main menu's live 3D town; the developer checks the PDF) |
| U91 | Chapter 4 (design refinements §4.3, software §4.2.2, the performance part of testing) | — | Explain **D71** (21 Nov 2026): the move from URP's 2D Renderer to the Universal Renderer, why (the developer's wish to stop being "stuck in 2d pipeline"; the 3D was filmed into pictures because the 2D Renderer can't light 3D models), the phases B0–B7 and what each changed, the frame time measured in B1, and the supervisor's agreement. Software list: URP with the Universal Renderer (instead of the 2D Renderer). Retake every screenshot that changes from B2 onwards | D71 | ⬜ (Chapter 4; B0–B2 built 21 Nov: the main menu draws its town live with the menu on top, Depth of Field for the blur; retake the menu screenshots) |
| U92 | Chapter 3 §3.2.3, Table 3.7 Software Requirements (as amended in Chapter 4 §4.2.2) | "Canva — Preparing and editing the 2D graphic assets" | Replace Canva with **Figma**: designing the UI mockups (the v1.8 UI directions, Iterations 34–35) and the 2D UI assets (the bin logo stickers, D67), exported to the game. The developer's request (23 Nov 2026): "we have to switch Canva to Figma in my report later" | the developer, 23 Nov 2026 (D67, D68) | ⬜ (the developer edits the report) |
| U93 | Chapter 3 asset design and storyboard (UI) as amended in Chapter 4 §4.3–4.4, every screenshot of a screen, the software list and the credits | The pixel UI kit of D68 (U87): Pixelify Sans and Press Start 2P, pixel boxes and icons | Describe **D72** (23 Nov 2026) instead: the developer asked for a mature look for adults and an intuitive one like the v1.8 cardboard mockup; twelve Figma directions L–V were made (figure: the Figma page, https://www.figma.com/design/DbXwJNShXhvWpHKIFiGp2E?node-id=25-2882); the developer picked **V "Kotak Stensil"**: recycled cardboard like a shipping box, buttons coloured by meaning (green go, blue again, red stop, kraft the rest), stencil titles on cardboard plates, kraft chips under the HUD; drawn by a Python script (figure: the sprite sheet). Fonts: **Archivo** and **Saira Stencil One**, both by Omnibus-Type, SIL Open Font Licence 1.1 (credit both; Pixelify Sans and Press Start 2P are no longer used). The chalkboard skill check of D68 stays. The Recycling Guide (storyboard): one bin per tab, locked cards shown as "?", the details in a pop-up card that also gives each item a short description and the developer's note; no count line; Back buttons as arrow icons. ARCS: Relevance, familiarity; Attention (§A9). Retake every UI screenshot after the developer's test | D72 | ⬜ (Chapter 4; built 23 Nov, the developer's review pending) |
| U94 | Chapter 4 (design refinements §4.3: the walkable town; asset design and the credits appendix; the menu screenshots) | — (the walkable town, D76, is not in the report yet) | Describe **D78** (28 Nov 2026): the walking camera, the finding aids (rings, path, tape), the border fog, the longer street and hedge, the menu town's four bins grouped as one recycling station (ARCS Attention, Relevance). **Credit** the first CC BY asset in the credits appendix and asset table: "Free Low Poly Forest" (https://skfb.ly/oq6IA) by purepoly, licensed under CC BY 4.0 (http://creativecommons.org/licenses/by/4.0/). Changes: six meshes used, palette baked into vertex colours. Retake the main menu screenshot (bins moved, scooters removed) | D78 |

---

## 10. FYP Report v14 (26 Nov 2026) and after: the tutorial (D81), the walkable town (D76–D80), placeholders, citations

Checked against `FYP Report v14.pdf` on 1 Dec 2026 (text extracted and searched; figures not opened one by one). v14
describes the game **before the walkable town and the tutorial**: Journey still goes straight to Level 1, Results'
Next goes to the next level, and there is no tutorial, no practice room and no 11th achievement. Rows U95–U106 below.

### 10.1 The tutorial level (D81, Iteration 59, 1 Dec 2026) and the walkable town (D76) in Chapter 3 / 4

| # | Where | Currently says | Change | Source | Status |
|---|---|---|---|---|---|
| U95 | Chapter 3 §3.2.2 **Figure 3.3 Overall Game Flowchart** and its paragraph ("Pressing Play opens a mode choice … In Journey, each level first loads its setting …") | Play → mode choice → Journey → Level 1 → Results → Next Level / Finish → menu | **Big change: redraw the flowchart.** Journey → *first time on this device?* → **Tutorial** (practice room: 12 lessons; Skip / End Game → town) → **the door** → **Walkable town** (tap to walk; four spots: Campus bus stop → Level 1, the house → Level 2, community yard → Level 3, recycling corner → Challenge, each locked until the one before is finished) → spot card → Enter → Level N → Results → **"Ke Bandar / To Town"** (back to the town; the spot turns clean with ≥ 1 star) or Retry; the nickname after a real Level 3 finish. How to Play → **Play the Tutorial** → tutorial (Skip returns to How to Play). Not yet seen: the town (D76) is also missing, so redraw both at once. Keep the sorting loop (Fig 3.4) as it is | D76, D81 | ⬜ (Chapter 3 or the Chapter 4 amendments: ask the supervisor which) |
| U96 | Chapter 3 **Table 3.2 Low-Fidelity Storyboard** (13 scenes, every wireframe a "[Placeholder: replace with the version 1.8 wireframe]") | Scenes 1–13 | **Add two scenes and change two:** a new **Tutorial (practice room)** scene (G1 the room with its door, T1 the lesson bubble with "3 / 12", B1 Skip, B2 Next, G2 the pointing hand, A1 bins arriving, B3 the door with "Ke Bandar"), a new **Walkable Town** scene (G1 the town, the player figure, four spots with litter, the path, the spot card with Enter, Back, the stars plate, the hint chip); Scene 2 How to Play gains B2 "Play the Tutorial"; Scene 6 Results: Next becomes "Ke Bandar / To Town" when the level came from the town. Then draw the 15 v1.8 wireframes (Figma) to replace the 13 placeholders + 2 new | D76, D81 (`DEVELOPMENT_LOG.md` §A7 has the element codes) | ⬜ |
| U97 | Chapter 3 Table 3.3 Level and Scoring Design (or a note under it) | Levels 1–3 and Challenge | Add the tutorial as a practice level: no clock, bins arriving one by one (Paper, Plastic & Metal, Glass, General Waste), points as in a level but **never saved** (no personal best, leaderboard or rank), no stars | D81 | ⬜ |
| U98 | Chapter 3 **Table 3.4 Achievements** | 10 achievements | **11:** "Sedia Mengasing / Ready to Sort": finish the tutorial through its door (Skip doesn't earn it) (Malay name is a draft) | D81 | ⬜ |
| U99 | Chapter 3 **Table 3.5 Asset List** and Chapter 4 §4.3/4.4 (Figure 4.4 "The Four Dioramas") | four 3D settings | Add the **practice room** (a small Blender room, not a full diorama: the developer's "No need for diorama"), with **two Poly Haven models** (CC0) and the door to the town; the pointing hand (placeholder art). Figure 4.4 could become "The Settings of Recreo" with the room as a fifth picture | D81 | ⬜ |
| U100 | Chapter 3 **Table 3.7 Software Requirements** / Chapter 4 §4.2.2 | Unity, Blender 4.4.3, Figma, Cinemachine (Unity packages), Python/Pillow, Visual Studio | Add **PrimeTween 1.5.3** (tweening; the bins arriving), **AI Navigation** (Unity package; the walkable town's NavMesh, D76), and the asset sources **Poly Haven** and **Sketchfab** | D76, D81 | ⬜ |
| U101 | Chapter 3 **Table 3.8 Black-box Test Cases** (TC01 "Start Journey: Level 1 loads with the campus background …") | TC01 Start Journey → Level 1 | **TC01 changes:** first Journey → the tutorial opens in the practice room; later → the walkable town. **Add cases:** each lesson's goal (drag, name, wrong bin + guide, rescue, points/Next, skill check token, Freeze, mystery, full bin), a lesson retried and passed after its tries, Skip (to the town; from How to Play back there), pause → Restart / End Game, the door → town + the achievement, practice sorts unlock no Recycling Guide card, Reset progress runs the tutorial again; and the town's cases (D76) | D76, D81 | ⬜ |
| U102 | Chapter 3 **Table 3.10 Beta Testing Plan** and the participant tasks ("How to Play, the three Journey levels, and at least one Challenge run") | the tasks | The tasks become: **the tutorial** (it opens on the first Journey), the town and its three levels, at least one Challenge run; How to Play is optional. Mention the tutorial in the session script so testers aren't told to skip it | D77, D81 | ⬜ (before Friday 4 Dec if the plan is printed) |
| U103 | Chapter 4 §4.5.3 **Confidence** (Table 4.6) and Figure 2.4 (features ↔ ARCS ↔ RIMMS) | "How to Play explains the four bins and lets the player try one drag first. Level 1 starts with two bins …" | Add the tutorial: C1 learning requirements (each rule shown with a pointing hand just before it is needed; bins one at a time), C2 success opportunities (small goals; a lesson starts again and is passed after a few tries; the guide on the first mistake), C3 control (Skip, replay from How to Play); S2 the achievement. Text in `DEVELOPMENT_LOG.md` §A9 | D81 | ⬜ |
| U104 | Chapter 6 limitations / future work | — | Limitations: pausing during the rescue's slow motion resumes at normal speed; a passed lesson can leave a step undone; the hand is placeholder art. Future work: the developer's audio wishes (footsteps in the town, livelier music, more effects) | D81 | ⬜ |

| U107 | Chapter 4 §4.4.4 Extras (Figure 4.12) and §4.3 interface design (Figure 4.5) | The Freeze button (any screenshot shows the round blue button) | Since Iteration 60 (1 Dec 2026) the Freeze button is the kit's kraft card with icy liquid rising inside its cut line, and the tutorial points with a cardboard cursor; both designed in Figma beside direction V (frame "Tutorial cursor & Freeze (D81, 1 Dec 2026)": a good small figure of the Freeze button's three states). Take Figure 4.12 after this change | the developer, 1 Dec 2026 | ⬜ |
| U108 | Anywhere the report names a game version (Chapter 3 Table 3.2's "[Placeholder: replace with the version 1.8 wireframe]", Chapter 4's iteration narrative and figure captions, Chapter 5's beta description) | v1.x numbers (v1.3, v1.8, …) | **Versions renumbered (D87, 2 Dec 2026):** the beta tested on 4 Dec is **v0.8** (built and frozen that morning, Iteration 70; corrected 4 Dec, this row first said v0.7); the earlier builds read v0.1 = v1.0–v1.1, v0.2 = v1.2–v1.3, v0.3 = v1.4–v1.5, v0.4 = v1.6, v0.5 = v1.7, v0.6 = v1.8, v0.7 = the beta week's work (2–3 Dec), v0.8 = the beta build (see §10.13). Below 1.0 marks a beta; 1.0 would be the finished game. Use the new numbers throughout, and if Chapter 4 keeps a version table, add a column with the old number for the commit history | D87 | ⬜ |

### 10.2 Placeholders in v14 to replace (take after the developer's test; retake anything showing the town, bins or UI)

The developer: "FYP Report v14.pdf have a placeholder figure that need updating, take note so I don't forget". v14 has
**28 placeholders** (11 in the storyboard, 17 in Chapter 4), all listed here so none is forgotten:

| # | Where in v14 | Placeholder text | What to put there |
|---|---|---|---|
| U105a | Table 3.2 Storyboard, Scenes 1, 3, 5, 6, 7, 8, 9, 10 and 11 (9 wireframes) | "[Placeholder: replace with the version 1.8 wireframe]" | v1.8 wireframes (Figma), one per scene; plus the two new scenes (U96) |
| U105b | Table 3.2, Scene 12 Leaderboard | "[Placeholder: version 1.8 wireframe of the Leaderboard screen]" | v1.8 wireframe |
| U105c | Table 3.2, Scene 13 Skill Check | "[Placeholder: version 1.8 wireframe of the skill check]" | v1.8 wireframe (the chalkboard card) |
| U105d | Figure 4.1 Waste Item Models in Blender | "screenshot of a few waste items in Blender, such as the PET bottle, the drink …" | Blender screenshot |
| U105e | Figure 4.2 The 36 Waste Items in the Recycling Guide | "screenshot of the 36 waste items in the Recycling Guide" | game screenshot (one bin tab per picture, or a collage) |
| U105f | Figure 4.3 Bin Models with Clean, Dirty and Full Versions | "screenshot of the four bins in Blender, with their clean, dirty and full …" | Blender screenshot of bins v4 |
| U105g | Figure 4.4 The Four Dioramas of Recreo | "screenshots of the four dioramas: campus, kitchen, gotong-royong and the …" | four in-game pictures; add the practice room (U99) |
| U105h | Figure 4.5 Interface Design Directions in Figma | "screenshot of the Figma page with the interface directions and the chosen …" | the Figma page (directions L–V, V chosen) |
| U105i | Figure 4.6 Main Menu over the 3D Town | "screenshot of the main menu over the 3D town" | game screenshot |
| U105j | Figure 4.7 Recycling Guide, Achievements, Leaderboard and Settings Screens | "screenshots of the Recycling Guide, Achievements, Leaderboard and Settings …" | four screenshots (Achievements now shows 11) |
| U105k | Figure 4.8 Level 1 Play Field and HUD | "screenshot of the Level 1 play field with the HUD labelled" | labelled screenshot |
| U105l | Figure 4.9 Level 2 and Level 3 Settings | "screenshots of Level 2 (kitchen) and Level 3 (gotong-royong)" | two screenshots |
| U105m | Figure 4.10 Pause Menu and Results Panel | "screenshots of the pause menu and the results panel" | two screenshots (Results with "Ke Bandar") |
| U105n | Figure 4.11 C# Code of the Game Loop | "screenshot of the game loop code in Visual Studio, such as …" | code screenshot (`LevelModel.Sort` or `TutorialController.CheckItemsGone`) |
| U105o | Figure 4.12 Skill Check, Mystery Item and Freeze | "screenshots of the skill check, a mystery item and the Freeze in use" | three screenshots (the tutorial's lessons 8–10 make them easy to take) |
| U105p | Figure 4.13 Challenge Mode | "screenshot of Challenge mode with the hearts, a golden item and the combo" | screenshot |
| U105q | Figure 4.14 Mystery Item Before and After Reveal | "screenshot of a mystery item as a silhouette next to a revealed item" | two crops |
| U105r | Figure 4.15 Kitchen Level with Everyday Items | "screenshot of the kitchen level with everyday items and the Malaysian bins" | screenshot |
| U105r2 | Figure 4.16 Guide Banner and Highlighted Bin | "screenshot of the guide banner with the correct bin lit up" | screenshot (the tutorial's lesson 4 shows exactly this) |
| U105r3 | Figure 4.17 Results Panel and Achievement Pop-up | "screenshot of the results panel with stars and a \"New best!\" badge, and an …" | screenshot (a toast: the tutorial's door gives "Sedia Mengasing") |
| U105s | (new) the tutorial and the town | — | screenshots of the practice room with the bubble and hand, the open door, and the walkable town |

### 10.3 Things in v14 that need a citation or a credit

The developer: "notify me if there's features that might needed citation inside the latest report". v14's reference
list holds only academic and news sources; **none of the software, packages, fonts, sounds or 3D assets it names is in
it.** APA 7 cites software and assets like other works (author, year, title, version, [Computer software] / [3D model],
URL). Rows marked **required** are licence obligations, not just good practice.

| # | What v14 mentions (or the game now uses) | Status in v14 | Suggested reference / credit |
|---|---|---|---|
| U106a | **"Free Low Poly Forest" by purepoly** (trees and grass in the walkable town) | not in v14 | **Required (CC BY 4.0):** credit in the game and the report: purepoly. (n.d.). *Free Low Poly Forest* [3D model]. Sketchfab. https://skfb.ly/oq6IA. Licensed under CC BY 4.0 (`Assets/ThirdParty/free-low-poly-forest/SOURCE.md`) |
| U106b | **"Old red bicycle" by patrakeevasveta** (the menu town's bicycle) | not in v14 | **Required (CC BY 4.0):** patrakeevasveta. (n.d.). *Old red bicycle* [3D model]. Sketchfab. CC BY 4.0 (`Assets/ThirdParty/old-red-bicycle/SOURCE.md`) |
| U106c | **Poly Haven** cabinet and shelves (practice room) | not in v14 | CC0 (no credit required); good practice: Sannikov, K. (n.d.). *Painted wooden cabinet* [3D model]; *Painted wooden shelves* [3D model]. Poly Haven. https://polyhaven.com/a/painted_wooden_cabinet ; https://polyhaven.com/a/painted_wooden_shelves |
| U106d | **Kenney** sound effects; **MintoDog** music (v14 §3 asset list: "from Kenney's free packs and the music from MintoDog, both … CC0") | named, not referenced | CC0; add references: Kenney. (n.d.). *Interface Sounds*, *Digital Audio*, *Music Jingles* … [Sound effects]. https://kenney.nl/assets ; MintoDog. (n.d.). *For Puzzle Game* [Music]. OpenGameArt. (URLs in `DEVELOPMENT_LOG.md` §A8) |
| U106e | **Archivo** and **Saira Stencil One** fonts | named, not referenced | SIL Open Font Licence 1.1 (credit the authors): Omnibus-Type. (n.d.). *Archivo* [Typeface]; *Saira Stencil One* [Typeface]. Google Fonts |
| U106f | **Unity 6.3**, **URP**, **Cinemachine 3.1.7**, **AI Navigation 2.0.17** (Unity Technologies) | named in Table 3.7, not referenced | Unity Technologies. (2025). *Unity* (Version 6.3) [Computer software]; *Cinemachine* (Version 3.1.7) [Computer software]; *AI Navigation* (Version 2.0.17) [Computer software]. https://unity.com |
| U106g | **PrimeTween 1.5.3** (new) | not in v14 | Kuzyk, K. (2025). *PrimeTween* (Version 1.5.3) [Computer software]. https://github.com/KyryloKuzyk/PrimeTween |
| U106h | **UIEffect**, **ParticleEffectForUGUI** (mob-sakai, MIT) | not in v14 | mob-sakai. (n.d.). *UIEffect* [Computer software]; *ParticleEffectForUGUI* [Computer software]. GitHub (MIT; U80) |
| U106i | **Blender 4.4.3**, **Figma**, **Python / Pillow**, **Visual Studio** | named, not referenced | Blender Foundation. (2025). *Blender* (Version 4.4.3) [Computer software]; Figma, Inc. (2026). *Figma* [Computer software]; Python Software Foundation; Clark, A., et al. *Pillow* [Computer software] |
| U106j | **AI assistance** (Claude Code built scripts, shaders, Blender scenes and props, Figma pieces; v14 names Claude once) | one mention | An AI-use disclosure per UiTM's rules (what was AI-assisted, how it was checked), and if the faculty wants a citation: Anthropic. (2026). *Claude Code* [Large language model tool]. https://claude.com/claude-code |
| U106k | **The tutorial's design** (new, D81): teaching each mechanic just before it is needed, in context, with retries | not in v14 | Keller (2010) already covers Confidence (learning requirements, success opportunities). For the tutorial itself, a games study such as Andersen, E., O'Rourke, E., Liu, Y.-E., Snider, R., Lowdermilk, J., Truong, D., Cooper, S., & Popović, Z. (2012). The impact of tutorials on games of varying complexity. *Proceedings of the SIGCHI Conference on Human Factors in Computing Systems*, 59–68. https://doi.org/10.1145/2207676.2207687 (**check the details in Google Scholar before citing**); Plass et al. (2015), already in the list, for scaffolding |
| U106l | **The walkable town, the camera view and tap-to-move** (D76) | not in v14 | See `Gameplan/06_Sources_Needed.md` §5 (camera perspective; tap-to-move vs joystick) and §2 "3D justification" |

### 10.4 The in-game credits (D82, Iteration 62, 2 Dec 2026)

The game now has credits: an "i" button in the main menu's icon row opens a scrolling credits card (see
`GAME_SYSTEMS.md` §10.15). That satisfies the "credit in the game" half of U106a and U106b; the report still needs the
references in U106a–i.

| # | Where | Currently says | Change | Source | Status |
|---|---|---|---|---|---|
| U109 | Chapter 3 **Table 3.2 storyboard** / main menu (as amended in Chapter 4 §4.3), the main menu screenshot | Four icon buttons at the top right (Recycling Guide, Achievements, Leaderboard, Settings); no credits | Add the fifth icon, **"i" Credits**, first in the row, and the credits pop-up (title, scrolling list, close) as a small extra scene after the mode choice (a pop-up, not a screen of its own); retake the main menu screenshot. Its purpose in one sentence: the game credits the third-party assets it uses, as the CC BY 4.0 licences of two models require | D82 | ⬜ |
| U110 | Appendix or Chapter 4 §4.4 (asset design), wherever the report lists the third-party assets | — | Optionally a screenshot of the credits card, and a line that the same credits are in the game. The names in its "Made by" lines are placeholders in the game until the developer gives them | D82 | ⬜ |

### 10.5 The main menu logo (D83, Iteration 63, 2 Dec 2026)

The main menu's title is now the game's logo: "Recreo" in Permanent Marker on a tilted kraft plate with two strips of
tape and "this side up" arrows (Figma direction U's marker look with V's arrows), shown at 80 % (see `GAME_SYSTEMS.md`
§10.16). Every other title keeps the stencil plate of D72. The same day the Recycling Guide's book icon gained a short
bookmark line.

| # | Where | Currently says | Change | Source | Status |
|---|---|---|---|---|---|
| U111 | Chapter 3 **Table 3.2 storyboard**, main menu, T1 "Game title" (as amended in Chapter 4 §4.3); Figure 4.6 *Main Menu over the 3D Town* (U105i) and any other main menu screenshot | The title as text ("RECREO"; since D72 Saira Stencil on a cardboard plate) | Describe T1 as the **logo**: "Recreo" written in marker on a kraft plate held by two tapes, with "this side up" arrows; retake the main menu screenshots after it (with U109's "i" button) | D83 | ⬜ |
| U112 | Wherever the report names the fonts (U106e; Table 3.7 software / asset list if fonts are listed) | Archivo and Saira Stencil One | Add **Permanent Marker** (the logo only): Font Diner. (2010). *Permanent Marker* [Typeface]. Google Fonts. Apache License 2.0 | D83 | ⬜ |
| U113 | Figure 4.5 *Interface Design Directions in Figma* (U105h), if its text says one direction was used throughout | Direction V chosen | Add that the main menu logo takes direction U's marker plate with V's arrows (the developer's choice, 2 Dec 2026); the rest of the interface stays V. The book icon's bookmark line needs no text, only the retaken screenshots | D83 | ⬜ |

### 10.6 The click ripple in the walkable town (D84, Iteration 64, 2 Dec 2026)

A tap in the walkable town that sends the player walking now shows a small green ripple on the ground where the figure
walks to (a ring that grows and fades while four chevrons close in on it, about 0.4 s; at a spot's stand point when a
spot is tapped) and plays a soft tap sound. With Reduce animations on there is no ripple (the sound stays). Designed in
Figma beside direction V (see `GAME_SYSTEMS.md` §10.17). Not taught in the tutorial or How to Play for now.

| # | Where | Currently says | Change | Source | Status |
|---|---|---|---|---|---|
| U114 | Chapter 3 **Table 3.2 storyboard**, the new Walkable Town scene (U96), and Chapter 4 §4.3 (the walkable town's design) | The town: tap to walk (U95, U96) | Add an element to the Walkable Town scene, e.g. **A1 "Click ripple"**: a green ring with four closing chevrons where a tap sends the player, with a tap sound; none with Reduce animations. In §4.3, one sentence: added on 2 Dec 2026 so that a tap is answered at once, before the figure has turned | D84 | ⬜ |
| U115 | Chapter 4 §4.5.3 **Confidence** (Table 4.6) and, if the report lists feedback for each action, Chapter 2's feedback discussion | — | Add the ripple and tap sound to the walkable town's immediate feedback (ARCS Confidence: the player sees and hears that the tap was understood; Reduce animations keeps only the sound) | D84 | ⬜ |
| U116 | Wherever the report lists the sound effects or Kenney's packs (U106d) | Kenney's free packs | Name the **Interface Sounds** pack among them if packs are listed (the tap is `drop_002`, CC0); nothing to add if only "Kenney" is named | D84 | ⬜ |
| U117 | Figure 4.5 *Interface Design Directions in Figma* (U105h) and U105s (the town screenshot) | — | Optionally show the ripple's two components (Click/Ring, Click/Chevron) on the Figma page, and a town screenshot with a ripple on the street | D84 | ⬜ |

### 10.7 The kraft cursor set (D85, Iteration 65, 2 Dec 2026), and taps behind a litter pile

On Windows the mouse now shows the game's own cursors, drawn in Figma beside direction V (see `GAME_SYSTEMS.md`
§10.18): an ink arrow, a green arrow over anything that responds (buttons, the town's spots, a missed item that can be
rescued), a smaller lighter arrow while the button is held, an open hand over an item that can be picked up and a closed
hand while carrying it. Android has no mouse pointer and is unchanged. In the same session a bug the developer found was
fixed: a tap on the paving behind a spot's litter pile walked the player to the front of the pile (`GAME_SYSTEMS.md`
§10.14, *Iteration 65*).

| # | Where | Currently says | Change | Source | Status |
|---|---|---|---|---|---|
| U118 | Chapter 3 **Table 3.2 storyboard** (an element for all screens) and Chapter 4 §4.3 | — | Add a cross-screen element, e.g. **A15 "Mouse cursors (Windows)"**: the five kraft cursors and when each shows. In §4.3, one or two sentences: added on 2 Dec 2026 so that the pointer shows what a click will do, in the kit's look; Windows only, since phones have no pointer | D85 | ⬜ |
| U119 | Chapter 4 §4.5.3 **Confidence** (Table 4.6), and §4.5.1 **Attention** if the menu look is listed there | — | Add the cursors to the immediate feedback (Confidence: the cursor changes before the click, so the player can see what a click will do); one line under Attention (they match the cardboard kit) | D85 | ⬜ |
| U120 | Chapter 3 **Table 3.3 asset list** / Chapter 4 §4.4 (asset design), and Figure 4.5 *Interface Design Directions in Figma* (U105h) | — | Add the cursor set (five 48 px cursors, the project's own work in Figma, direction V); optionally show the five components on the Figma page | D85 | ⬜ |
| U121 | Chapter 4 §4.6 (or Chapter 5) **alpha testing**, where defects found and fixed are listed | — | Add defect 42 (`DEVELOPMENT_LOG.md` §A10): a tap behind a litter pile walked the player to the pile; fixed with tap areas that follow the pile's shape, its sign and its "!" (Iteration 65); retested in Play | Iteration 65 (a fix, not a decision) | ⬜ |

### 10.8 The bin labels on the 3D bins, in two looks (D88, Iteration 66, 2 Dec 2026), and the practice room's cabinet

The floating logo sticker of D67 and the bins' name tag are gone. Each bin's picture (a flat icon of what goes in,
outlined in the bin's deep colour) and its English name are printed on the label of the 3D bin itself, so the label
tilts, shades and gets dirty with the bin and can't stick out past it (the developer's screenshot showed the Paper
bin's sticker doing that). There are two looks, both drawn in Figma: **Marker Sticker** (the default: a paper sticker
tinted toward the bin's colour, taped on, the icon drawn by hand, the name in Permanent Marker) and **Stencil Spray**
(the bin's deep colour sprayed on, the name in Saira Stencil One), swapped in the Sandbox. The name is English in both
languages, as on real Malaysian bins. A voxel look and a flat decal were tried and turned down first. In the same
session the practice room's cabinet (Poly Haven, CC0) was repainted in flat colours, because its baked photo texture
looked patchy (`DEVELOPMENT_LOG.md` §A10, defects 43–44).

| # | Where | Currently says | Change | Source | Status |
|---|---|---|---|---|---|
| U122 | Chapter 3 storyboard (the gameplay screens' bins) as amended in Chapter 4 §4.3–4.4, wherever U86 (D67) was written, and every gameplay screenshot | Each bin shows its name on a white tag (or, after U86, a logo sticker with the name in the player's language) | Describe **D88**: the bin's icon and English name are printed on the 3D bin's own label, in two looks (Marker Sticker, the default, and Stencil Spray), chosen in the Sandbox. Say why: the UI sticker floated over the bin and could stick out past it; on the model the label moves, shades and gets dirty with the bin. Note the name is English in both languages, like the labels on real bins. Retake the gameplay screenshots | D88 | ⬜ |
| U123 | Chapter 4 §4.4 (asset design) and Figure 4.5 *Interface Design Directions in Figma* (U105h), or a figure of its own | — | Add the bin labels as the project's own work in Figma (with Claude's help through the Figma connection, checked by the developer; word it with the other AI-assisted assets): the four Marker and four Stencil labels. A process figure can show the trials the developer turned down (voxel, flat decal) next to the chosen hand-made looks (`Screenshot/bin_labels_v5_voxel.png`, `bin_labels_v6_AB.png`, `bin_labels_v7_trials.png`, `bin_labels_v7.png`) | D88 | ⬜ |
| U124 | Chapter 4 §4.5.3 **Confidence** (Table 4.6, learning requirements), and §4.5.1 **Attention** if the look is listed there | The logo sticker (D67, if written) | The bin labels on the bins (D88) under Confidence: the player sees at a glance which bin takes what (icon, name, colour); one line under Attention (a hand-made look, not a corporate one) | D88 | ⬜ |
| U125 | Chapter 4 §4.6 (or Chapter 5) **alpha testing**, where defects found and fixed are listed | — | Add defects 43 (the sticker poking past the bin, fixed by D88) and 44 (the practice room's cabinet looking patchy, repainted), both found by the developer from screenshots on 2 Dec 2026 (`DEVELOPMENT_LOG.md` §A10) | Iteration 66 | ⬜ |

### 10.9 Batch contamination and the Results' collection report (D89, Iteration 67, 3 Dec 2026)

In Levels 2 and 3 every wrong item dropped on a bin makes that bin a step dirtier (a grime tint on the 3D bin); the
**third** wrong item on the same bin contaminates it: it glows a murky colour, reads "Tercemar! Tahan untuk
bersihkan" and refuses every drop. The player holds it and passes **one skill check round** to clean it; cleaning
also empties it, and its **batch** (the items sorted into it since it was last emptied) goes to landfill, so their
points come off the score ("−N"). Emptying a full bin keeps its points but not its dirt; a bin still contaminated when
the level ends loses its batch too. Off in Level 1 and not in Challenge. The Results card gains a column, "Laporan
Kutipan / Collection Report": a verdict on the bins and the player's mistakes, each with its right bin. Two new
tutorial lessons (the tutorial now has 14) and a fifth How to Play line. This is **not** the v1.4 contamination meter
(D39), which was removed in v1.5 (D47, U66).

**Where the developer's rule differs from the supervisor's** (the supervisor's batch contamination, as noted in D77:
"2 wrong drops, or 1 dirty item, contaminate a bin; off in Level 1"; the developer's rules of 3 Dec 2026):
- **No "1 dirty item" rule.** Items have no "dirty" flag: a dirty item put in a recycling bin is a wrong sort anyway,
  so it counts as one of the wrong sorts. One item never contaminates a bin by itself.
- **3 wrong sorts, not 2**, and **gradual**: each wrong sort makes the bin visibly dirtier first (the developer: "Item
  that sorted wrongly can increasingly contaminate the bin, show this by making the bin dirtier every wrong sort until
  up to a point."). The number is a setting per level (`LevelData` → Contaminate After), so 2 is one change away if the
  supervisor wants it.
- **A cost the supervisor's note did not have:** cleaning takes the bin's batch of points away ("lose the batch"),
  and a contaminated bin refuses drops until it is cleaned.
- **Same as the supervisor's:** off in Level 1; a Results verdict and a mistakes list. **Not in Challenge** for now (the
  developer: "We will decide later").
- **To do (the developer):** tell the supervisor about these differences before the beta, or before Chapter 4 is
  written, and note their answer here.

| # | Where | Currently says | Change | Source | Status |
|---|---|---|---|---|---|
| U126 | Chapter 3 §3.2.1 / Table 3.3 Level and Scoring Design (or Chapter 4 §4.3 design changes), wherever the levels' rules are listed | Levels 2–3: more bins, items and full bins (D64); no contamination (the v1.4 meter was removed, D47) | Add **batch contamination (D89)** to Levels 2–3: 3 wrong sorts on one bin contaminate it (a step of dirt each), drops refused, a hold + one skill check round to clean, the batch's points lost (also for a bin left contaminated at the end); emptying a full bin keeps its points; off in Level 1 and Challenge. Explain the differences from the supervisor's rule (the list above) | D89 | ⬜ |
| U127 | Chapter 3 **Table 3.2 Low-Fidelity Storyboard**, Scene 3 Gameplay and Scene 6 Level Complete (as amended in Chapter 4), and every Results screenshot | Scene 6: the card alone (score, bonus, total, best, missed, stars, fact, buttons) | Scene 6 gains **T4 Collection report**, a column beside the card: the verdict ("Semua tong bersih …" / "1 tong tercemar. Barang ke tapak pelupusan: N (−P mata).") and "Kesilapan anda", up to five rows "Item → Bin" then "+N more"; Level 1 shows mistakes only; not in Challenge. Scene 3: a contaminated bin (tint, glow, "Tercemar! Tahan untuk bersihkan", "−N" when cleaned). Retake the Results screenshot of Level 2 or 3 after the developer's test | D89 | ⬜ |
| U128 | Chapter 3 Table 3.2 Tutorial scene (U96: "3 / 12"), Chapter 4's tutorial description (U95, U101: "12 lessons"), and Scene 2 How to Play | 12 lessons; How to Play's four steps | **14 lessons**: 12 "A dirty bin" (a wrong item on an already dirty Paper bin contaminates it), 13 "A contaminated bin" (clean it, then sort the item), 14 the door. How to Play's steps gain a fifth: wrong items make a bin dirty; too many and it is contaminated; hold to clean it, but its points are lost. Add TC cases to Table 3.8 (U101): a contaminated bin refuses a drop; cleaning loses the batch; the verdict and mistakes on the Results | D89 | ⬜ |
| U129 | Chapter 4 §4.5 ARCS mapping (§4.5.2 **Relevance**, §4.5.3 **Confidence**, §4.5.4 **Satisfaction**; Figure 2.4) | — | Relevance (R1 goal orientation, R3 familiarity): a contaminated batch goes to landfill, as in real recycling; Confidence (C3 personal control): the dirt shows the risk step by step, the report lists each mistake with its right bin; Satisfaction (S3 equity): the loss is the bin's own batch, shown as "−N". Text in `DEVELOPMENT_LOG.md` §A9 | D89 | ⬜ |
| U130 | Chapter 4 §4.6 (or Chapter 5) **alpha testing**: unit tests and defects | 398 unit tests (2 Dec) | **409** Edit Mode tests (3 Dec: +10 `BinContaminationTests`, +1 content check); defects 45–49 found and fixed while testing D89 (the tag's wrap, the verdict over the panel, wrapped rows, "All bins clean" over a dirty bin, "0 (−0 points)") (`DEVELOPMENT_LOG.md` §A10) | Iteration 67 | ⬜ |
| U131 | Chapter 6 limitations and future work | — | Limitations (log §C2): contamination off in Level 1 and not in Challenge, End Game's unsorted items not listed as mistakes, a subtle glow, placeholder sounds. Future work (log §C3): contamination in Challenge, if the developer decides so | D89 | ⬜ |
| U132 | Chapter 3 Table 3.5 Asset List (sounds) | — | Two more sound events (bin contaminated, bin cleaned), using placeholder Kenney CC0 sounds already listed (no new source to cite) | D89 | ⬜ |

### 10.10 The bin labels' text in the pixel look (a fix of D88, Iteration 68, 3 Dec 2026)

Not a new decision: the developer found the label names too pixelated to read in Play (screenshot, 3 Dec 2026: "the
text is too pixelated"), and the labels are now drawn smoothly while the rest of the bin keeps the pixel look
(`DEVELOPMENT_LOG.md` Iteration 68, defect 50). It touches the report through its screenshots, testing and asset notes.

| # | Where | Currently says | Change | Source | Status |
|---|---|---|---|---|---|
| U133 | Every gameplay or Challenge screenshot that shows the bins (Chapter 4 §4.3.3; see U122) | Screenshots taken before the evening of 3 Dec 2026 show the label names in blocks | Take them (again) after Iteration 68, so the names read; `Screenshot/bin_labels_crisp_level3.png` shows the four bins as they look now | Iteration 68 (fix of D88) | ⬜ |
| U134 | Chapter 4 §4.6 (or Chapter 5) **alpha testing**: unit tests and defects (see U125, U130) | 409 Edit Mode tests (U130) | **410** Edit Mode tests (3 Dec: +1 content check, `TheBinLabels_StayReadable_InThePixelLook`); add defect 50 (the label text too pixelated, found by the developer; fixed with mipmaps on the label pictures and the labels drawn smoothly in the pixel look). Optional figure: `Screenshot/bin_labels_crisp_before_after.png` | Iteration 68 | ⬜ |
| U135 | Chapter 4 §4.4 (asset design), where the bin labels are described (U123), and §4.5.3 **Confidence** (U124) if the labels' role is written there | — | One sentence: the label pictures are imported with mipmaps and drawn smoothly within the toon style's pixel look, so the bin's name stays readable at its small size on screen (a Sandbox switch, Crisp Bin Labels, brings back the old look) | Iteration 68 | ⬜ |

### 10.11 Consent and the questionnaire on two Google Forms (4 Dec 2026)

The developer asked for two Google Forms instead of one (4 Dec 2026: "My task is to create 2 google form. An ERC 2 form
and the RIMMS Questionnaire, each have respective google form"). Form 1, filled in before playing, shows the full
Participant Information Sheet (ERC 2 v1.2, BM or English) and the six online consent statements. Form 2, answered after
playing, is the RIMMS questionnaire v2.1 with its own Section A consent, because neither form collects names, so the two
cannot be linked. Built by `ERC FORMS/MYERCFORM/ERC 2 Google Form Script.gs` and `RIMMS Google Form Script v2.2.gs`.
In form 2, Sections B and C are now optional, since ERC 2 promises participants may "skip any question you do not wish
to answer" (the v2.1 script made them required); the report's rule of analysing only complete responses already fits.
Outside the report, ERC 2 v1.2 (Research Procedure points 3 and 6, both languages) and ERC 1 v3 ("at the start of the
Google Form") also say one form; the form's text has the new wording.

| # | Where | Currently says | Change | Source | Status |
|---|---|---|---|---|---|
| U136 | Chapter 3 beta testing, the paragraph "Every session will follow the same steps" (v14) | "the participant gives informed consent on a Google Form … Right after playing, the participant answers the questionnaire on the same Google Form, in Malay or English" | "… gives informed consent on a Google Form that shows the Participant Information Sheet … Right after playing, the participant answers the questionnaire on a second Google Form, in Malay or English, which asks for consent again because neither form collects names" | the developer, 4 Dec 2026 | ⬜ |
| U137 | Chapter 3 Table 3.10 Beta Testing Plan, procedure row (v14) | "… then the questionnaire on one Google Form; the platform used is recorded" | "… then the questionnaire on a second Google Form; the platform used is recorded" (consent is already listed at the start of the row) | the developer, 4 Dec 2026 | ⬜ |
| U138 | Appendices, if ERC 1 and ERC 2 are attached | ERC 2 v1.2: consent "at the start of a Google Form", the questionnaire "on the same Google Form"; ERC 1 v3: consent "at the start of the Google Form" | Attach the updated versions (ERC 2: "on this Google Form" / "on a separate Google Form"; ERC 1: "on a Google Form before playing"), matching the forms. ERC 2 BM statement 5: "and" → "dan". **ERC 2 v1.3 made 4 Dec 2026** (`ERC FORMS/MYERCFORM/2. C.F.B.CoE ERC 2 Participant Information Sheet - Recreo v1.3.docx`, these five sentences only) and **ERC 1 v4** (`... - SIGNED - v4.docx`, the one sentence in the ethical considerations: "gives informed consent on a Google Form before playing") | the developer, 4 Dec 2026 | ⬜ |

### 10.12 The tutorial's sky island and the player figure v3 (D86, Iteration 69, 3–4 Dec 2026)

The tutorial now starts outside, on a sky island (the developer, 3 Dec 2026: "Let's make a fantasy looking corridor,
player walk on a stone bridge, a sky island. So player feel relaxed. Textured and asset can be imported."). The first
Journey, or How to Play → Play the Tutorial, opens two floating islands joined by a stone bridge, with a stone tower
whose door leads into the practice room. Two lessons there teach tap-to-move and a place's card, and the practice
room's count goes on from them. These rows extend §10.1 (U95–U104) and U128; written on 4 Dec 2026 after the beta, at
the developer's reminder. Details: `DEVELOPMENT_LOG.md` Iteration 69, `GAME_SYSTEMS.md` §5.32, `ASSET_TRACKER.md`
DIO-08 to DIO-11, AU-07, ENC-10.

| # | Where | Currently says | Change | Source | Status |
|---|---|---|---|---|---|
| U139 | Chapter 3 §3.2.2 **Figure 3.3 Overall Game Flowchart** and its paragraph (with U95) | U95's flow: first Journey → **Tutorial (practice room)** → the door → walkable town | Put the **sky island** before the practice room: first Journey → *first time on this device?* → **sky island** (lesson 1 "Walk around": tap the ground twice; lesson 2 "Into the tower": tap the door or follow the green path, the card "Practice Tower" → Go inside) → **practice room** (its lessons go on from "3 / 16") → the door → walkable town. **Skip** on the island: from the first Journey it marks the tutorial as seen and opens the town; from How to Play it goes back to How to Play. How to Play → Play the Tutorial also opens the island. With the dioramas switched off, the practice room opens straight away | D86 | ⬜ |
| U140 | Chapter 3 **Table 3.2 Low-Fidelity Storyboard** (with U96, U128) | U96's two new scenes (Tutorial in the practice room, Walkable Town); the practice room's count "3 / 14" (U128) | **A third new scene, "Tutorial: Sky Island"**, before the practice room: G1 the two islands, the bridge and the tower at golden hour, the player figure, G2 the pointing cursor tapping the grass, the green path to the door, T1 the lesson bubble ("1 / 16"), B1 the door's card "Practice Tower" with Go inside, B2 Skip. The practice room scene's count becomes **"3 / 16"** | D86 | ⬜ |
| U141 | Every place the tutorial's size is given: Chapter 3's tutorial description (U97), Chapter 4's (U95, U101, U128), How to Play's step 6 | "14 lessons" (U128), all in the practice room | **16 lessons**: 2 on the sky island (walk; the door) and 14 in the practice room. How to Play's step 6 now mentions the island's two lessons | D86 | ⬜ |
| U142 | Chapter 3 **Table 3.5 Asset List** and Chapter 4 §4.3 / §4.4 (Figure 4.4, with U99) | the four dioramas and the practice room | Add **the sky island** (our own, built in Blender: two islands, a stone arch bridge with lanterns, a stone tower with a red slate roof and a working door, a sign, a bench, three pots with soil and flowers, a slat crate, a pond with its own water shader, a golden-hour sky, a sea of clouds, floating rocks); **8 Poly Haven models** (Island Tree 02, Flower Gazania, Periwinkle Plant, Celandine 01, Dandelion 01, Fern 02, Wooden Lantern 01, Rock Moss Set 01) and **7 Poly Haven textures** (Castle Wall Slates, Aerial Rocks 02, Leafy Grass, Red Slate Roof Tiles 01, Old Planks 02, Stone Pathway, Rocky Trail), all CC0; **the wind ambience** (our own, generated from noise); the **player figure v3** (our own, still a placeholder). Figure 4.4 could show the island as another setting | D86 | ⬜ |
| U143 | References / credits (with U106) | — | **Poly Haven** as an asset source (CC0: no credit required, but the report lists its sources, and the game's credits name every author). Authors and pages: `Assets/ThirdParty/PolyHaven/SOURCE.md` (Rob Tuytel, Rico Cilliers, James Ray Cock, Jenelle van Heerden, Amal Kumar, Charlotte Baglioni, Kless Gyzen). If U100 already adds Poly Haven for the practice room, one reference covers both | D86 | ⬜ |
| U144 | Chapter 4 §4.2 (asset production) and Table 3.7 Software Requirements if it lists how Blender is used | Blender for the 3D models | One or two sentences: the sky island is built by a **Python script run in Blender's background mode** (no window): it builds the island, checks every mesh, saves it, writes a quality report and exports the FBX. This replaced building it live after Blender crashed twice that way (defect 51). The handheld camera wobble uses **Cinemachine's noise** (Handheld Normal Mild), also on the town's camera | D86 | ⬜ |
| U145 | Chapter 4 §4.5 **ARCS** (Tables 4.3–4.7, Figure 2.4; with U103) | the tutorial's Confidence rows (U103) | **Proposal (not yet in `DEVELOPMENT_LOG.md` §A9; check with the developer):** Attention A1 perceptual arousal: the island's view, the wind and the handheld camera; Confidence C1 learning requirements: tap-to-move is taught on its own, before the town needs it; C3 personal control: Skip, and the replay from How to Play. The developer's aim was that the player "feel relaxed" | D86 | ⬜ |
| U146 | Chapter 3 **Table 3.8 Black-box Test Cases** (with U101) | the tutorial's and the town's cases (U101) | **Add:** the first Journey opens the sky island; tapping the ground walks there and lesson 1 passes after two walks; tapping the door (or following the green path) opens the card "Practice Tower"; Go inside → the practice room at "3 / 16"; Skip from the first Journey → the town; Skip from How to Play → How to Play; How to Play → Play the Tutorial opens the island; Reduce animations stops the camera's wobble | D86 | ⬜ |
| U147 | Chapter 4 §4.6 (or Chapter 5) **alpha testing**: unit tests and defects (with U125, U130, U134) | 410 Edit Mode tests (U134) | **413** Edit Mode tests (+3 on 3–4 Dec: the island from How to Play opens once and counts its lessons; the island from the Journey opens in place; the island's two lessons are saved in the main menu). **Defects 51–58** (`DEVELOPMENT_LOG.md` §A10): Blender crashing in the live session (51), the bridge's gap (52), the lanterns' light (53), squares on the water (54), the invisible trail (55), gaps in the pond's rocks (56), the overlapping pots and the crate (57), the player figure v2 (58) | Iteration 69 | ⬜ |
| U148 | Chapter 6 **limitations** (with U104) | — | The island is about 400,000 triangles drawn live, and its cost on Android phones was not measured before the beta; the player figure is still a placeholder (one-piece hair, a crease at the sleeve, no rig: the walk swings its parts). Replace any of these the beta showed to be fixed or worse | D86 | ⬜ |
| U149 | Screenshots (Chapter 4; with U105, U122) | — | New figures for the island: lesson 1 (walking), lesson 2 with the green path and the door's card, and a view of the whole island. **Take them again from the beta build**: `Screenshot/sky_island_D86_lesson1_walk.png`, `_lesson2_door.png` and `_door_card.png` show the first build, before the polish (pond, trees, flowers, lanterns, pots, crate). Retake any town screenshot that shows the player figure (v3 since 4 Dec) | D86 | ⬜ |

### 10.13 The v0.8 beta builds (Iteration 70, 4 Dec 2026) and the beta itself

Just after midnight on the beta day the game was frozen and built as **v0.8** (the developer: "Let's do Beta builds now,
we'll freeze the game build for now. This update version number to v0.8. Make an android and desktop build in
D:\Recreo\Recreo\Builds"). The beta took place the same day (4 Dec 2026). U108 above is corrected to v0.8. Written on
4 Dec 2026 after the beta, at the developer's reminder. Details: `DEVELOPMENT_LOG.md` Iteration 70, `GAME_SYSTEMS.md`
§10.6.

| # | Where | Currently says | Change | Source | Status |
|---|---|---|---|---|---|
| U150 | Chapter 4's **release** section (§3.2.5 Release in Chapter 3 if it names the builds), `DEVELOPMENT_LOG.md` §A1 | "a Windows desktop application and an Android APK" (no details) | The beta builds, **v0.8**: **Android** `Recreo_v0.8.apk`, 115 MB, IL2CPP, ARM64, package `com.recreo.game`, version code 11, signed with Unity's debug key (installs by hand from the file; not for the Play Store, which needs a proper keystore); **Windows** x64, Mono, a 309 MB folder with `Recreo.exe`, sent zipped without the `Recreo_BurstDebugInformation_DoNotShip` folder. Both run offline | Iteration 70 | ⬜ |
| U151 | Chapter 3 §3.2.4 Beta Testing ("the same build of Recreo, which is fixed before the beta test begin") and Chapter 5's description of the beta | an unnamed build; no date, participants or platforms | Name the build: **v0.8, frozen on 4 Dec 2026**. Add what happened: the beta took place on **4 Dec 2026** at a CSP650 session hosted by the lecturer, where 2 or 3 classes tested each other's games, and the developer ran the Recreo sessions. **The number of participants, the platforms they played on (Android APK / Windows laptop), valid responses and anything that went wrong: from the developer and the form data only (not given yet; never estimate them).** Also the post-beta checklist in `FYPMemoryLogV2.md` (report folder) | Iteration 70; the beta | ⬜ |
| U152 | Chapter 5 (observations during the beta, `DEVELOPMENT_LOG.md` §B4) and Chapter 6 §6.2 limitations | — | The testers' comments as the developer remembered them on the evening of 4 Dec (nothing was written down during the sessions, so present them as the developer's observations, not as form data, and give no counts): lag on mid-range Android phones (Poco F6) at 30 fps, smooth on a Samsung S25, and a wish for 60 fps; too fast-paced, no warning before the skill check; no loading screen before the levels and the practice room; glass and plastic bottles look alike and metal has no shine; the bin labels too small to read (unreadable on Android); the items need more detail, and the bins of the disposable cutlery (General) and the aluminium tray (Plastic & Metal) were questioned; the sky island's Skip button too eye-catching, pressed without thinking. The fixes made after the beta become a post-beta iteration in Chapter 4 (new rows when they are built). The Android lag is a §6.2 limitation until it is fixed | the beta (4 Dec 2026) | ⬜ |

### 10.14 Blender 5.2.5 LTS from 6 Dec 2026

The developer moved the project's Blender from 4.4.3 to **5.2.5 LTS** on 6 Dec 2026 ("There's new Blender 5.2, keep in
mind we're going to use this now instead of 4.4"). Every asset made before 6 Dec was made in 4.4.3. `DEVELOPMENT_LOG.md`
§A1.

| # | Where | Currently says | Change | Source | Status |
|---|---|---|---|---|---|
| U153 | Chapter 3 **Table 3.7 Software Requirements** / Chapter 4 §4.2.2 (U63, U100), the citation (U106i) and the credits screen's tools line (no version, no change) | Blender 4.4.3 | **Only if an asset in the final game is made or rebuilt in 5.2:** "Blender 4.4.3 (the assets up to 5 Dec 2026) and Blender 5.2.5 LTS (from 6 Dec 2026)", and add the citation Blender Foundation. (2026). *Blender* (Version 5.2.5 LTS) [Computer software]. If nothing is rebuilt in 5.2, the report stays at 4.4.3 | The developer, 6 Dec 2026 | ⬜ |
