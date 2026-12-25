# Recreo Report Overhaul Checklist

> Chapters 1 to 3 were rewritten on 11 to 19 Oct 2026: Chapter 1 v5.4, Chapter 2 v1.6, Chapter 3 v1.3. From now on,
> most game changes go into Chapter 4, except changes to the numbers or features that Chapters 1 to 3 name (the
> feature register in `FYPMemoryLog.md` lists where).
>
> **Now (31 Oct 2026):** the current report file is `FYP_Report_v11_REFINED_v2.pdf` (its Chapter 3 describes the game
> as of v1.3). Sections 0–6 below are the completed overhaul checklist. **The open rows are in §7 (v1.5, U59–U66) and
> §8 (v1.6 and the switch from the IPO model to ARCS, U67–U73)**, and §9 (the v1.7 visual effects, menu look, toon styles, Pixel Cel, Freeze liquid, bin glows and full bins, U74–U83,
> from 3 Nov); §8 U69 lists every page where IPO appears.

> **23 Dec 2026, read this one:** the newest report file is `FYP Report v16.38.docx` (23 Dec) in the developer's report folder; it covers v0.9.3 (D126, Iteration 109). To bring Chapter 4 up to the final version start at **§10.44**; for Chapters 5 and 6 at **§10.47**. The supervisor's yellow highlights and the examiner's review of Chapters 1 to 4 (18 Dec) are in that folder under `4 Supervisor and guidelines/From Supervisor/`.

> **1 Dec 2026 (older):** the current report file was `FYP Report v14.pdf` (26 Nov). **§10** lists what v14 still lacks (the tutorial, D81, and the walkable town, D76: the flowchart and storyboard need big changes), its **28 placeholder figures**, and the software, assets and design ideas that need a **citation or credit** (two CC BY assets are required credits).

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
| U96 | Chapter 3 **Table 3.2 Low-Fidelity Storyboard** (13 scenes, every wireframe a "[Placeholder: replace with the version 1.8 wireframe]") | Scenes 1–13 | **Add two scenes and change two:** a new **Tutorial (practice room)** scene (G1 the room with its door, T1 the lesson bubble with "3 / 12", B1 Skip, B2 Next, G2 the pointing hand, A1 bins arriving, B3 the door with "Ke Bandar"), a new **Walkable Town** scene (G1 the town, the player figure, four spots with litter, the path, the spot card with Enter, Back, the stars plate, the hint chip); Scene 2 How to Play gains B2 "Play the Tutorial"; Scene 6 Results: Next becomes "Ke Bandar / To Town" when the level came from the town. Then draw the 15 v1.8 wireframes (Figma) to replace the 13 placeholders + 2 new | D76, D81 (`DEVELOPMENT_LOG.md` §A7 has the element codes) | ✅ FYP Report v15 (6 Dec 2026) |
| U97 | Chapter 3 Table 3.3 Level and Scoring Design (or a note under it) | Levels 1–3 and Challenge | Add the tutorial as a practice level: no clock, bins arriving one by one (Paper, Plastic & Metal, Glass, General Waste), points as in a level but **never saved** (no personal best, leaderboard or rank), no stars | D81 | ✅ FYP Report v15 (6 Dec 2026) |
| U98 | Chapter 3 **Table 3.4 Achievements** | 10 achievements | **11:** "Sedia Mengasing / Ready to Sort": finish the tutorial through its door (Skip doesn't earn it) (Malay name is a draft) | D81 | ✅ FYP Report v15 (6 Dec 2026) |
| U99 | Chapter 3 **Table 3.5 Asset List** and Chapter 4 §4.3/4.4 (Figure 4.4 "The Four Dioramas") | four 3D settings | Add the **practice room** (a small Blender room, not a full diorama: the developer's "No need for diorama"), with **two Poly Haven models** (CC0) and the door to the town; the pointing hand (placeholder art). Figure 4.4 could become "The Settings of Recreo" with the room as a fifth picture | D81 | ✅ FYP Report v15 (6 Dec 2026) |
| U100 | Chapter 3 **Table 3.7 Software Requirements** / Chapter 4 §4.2.2 | Unity, Blender 4.4.3, Figma, Cinemachine (Unity packages), Python/Pillow, Visual Studio | Add **PrimeTween 1.5.3** (tweening; the bins arriving), **AI Navigation** (Unity package; the walkable town's NavMesh, D76), and the asset sources **Poly Haven** and **Sketchfab** | D76, D81 | ✅ FYP Report v15 (6 Dec 2026) |
| U101 | Chapter 3 **Table 3.8 Black-box Test Cases** (TC01 "Start Journey: Level 1 loads with the campus background …") | TC01 Start Journey → Level 1 | **TC01 changes:** first Journey → the tutorial opens in the practice room; later → the walkable town. **Add cases:** each lesson's goal (drag, name, wrong bin + guide, rescue, points/Next, skill check token, Freeze, mystery, full bin), a lesson retried and passed after its tries, Skip (to the town; from How to Play back there), pause → Restart / End Game, the door → town + the achievement, practice sorts unlock no Recycling Guide card, Reset progress runs the tutorial again; and the town's cases (D76) | D76, D81 | ✅ FYP Report v15 (6 Dec 2026) |
| U102 | Chapter 3 **Table 3.10 Beta Testing Plan** and the participant tasks ("How to Play, the three Journey levels, and at least one Challenge run") | the tasks | The tasks become: **the tutorial** (it opens on the first Journey), the town and its three levels, at least one Challenge run; How to Play is optional. Mention the tutorial in the session script so testers aren't told to skip it | D77, D81 | ⬜ (before Friday 4 Dec if the plan is printed) |
| U103 | Chapter 4 §4.5.3 **Confidence** (Table 4.6) and Figure 2.4 (features ↔ ARCS ↔ RIMMS) | "How to Play explains the four bins and lets the player try one drag first. Level 1 starts with two bins …" | Add the tutorial: C1 learning requirements (each rule shown with a pointing hand just before it is needed; bins one at a time), C2 success opportunities (small goals; a lesson starts again and is passed after a few tries; the guide on the first mistake), C3 control (Skip, replay from How to Play); S2 the achievement. Text in `DEVELOPMENT_LOG.md` §A9 | D81 | ✅ FYP Report v15 (6 Dec 2026) |
| U104 | Chapter 6 limitations / future work | — | Limitations: pausing during the rescue's slow motion resumes at normal speed; a passed lesson can leave a step undone; the hand is placeholder art. Future work: the developer's audio wishes (footsteps in the town, livelier music, more effects) | D81 | ⬜ (Chapter 6, not in v15) |

| U107 | Chapter 4 §4.4.4 Extras (Figure 4.12) and §4.3 interface design (Figure 4.5) | The Freeze button (any screenshot shows the round blue button) | Since Iteration 60 (1 Dec 2026) the Freeze button is the kit's kraft card with icy liquid rising inside its cut line, and the tutorial points with a cardboard cursor; both designed in Figma beside direction V (frame "Tutorial cursor & Freeze (D81, 1 Dec 2026)": a good small figure of the Freeze button's three states). Take Figure 4.12 after this change | the developer, 1 Dec 2026 | ✅ FYP Report v15 (6 Dec 2026) |
| U108 | Anywhere the report names a game version (Chapter 3 Table 3.2's "[Placeholder: replace with the version 1.8 wireframe]", Chapter 4's iteration narrative and figure captions, Chapter 5's beta description) | v1.x numbers (v1.3, v1.8, …) | **Versions renumbered (D87, 2 Dec 2026):** the beta tested on 4 Dec is **v0.8** (built and frozen that morning, Iteration 70; corrected 4 Dec, this row first said v0.7); the earlier builds read v0.1 = v1.0–v1.1, v0.2 = v1.2–v1.3, v0.3 = v1.4–v1.5, v0.4 = v1.6, v0.5 = v1.7, v0.6 = v1.8, v0.7 = the beta week's work (2–3 Dec), v0.8 = the beta build (see §10.13). Below 1.0 marks a beta; 1.0 would be the finished game. Use the new numbers throughout, and if Chapter 4 keeps a version table, add a column with the old number for the commit history | D87 | ✅ FYP Report v15 (6 Dec 2026) |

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
| U109 | Chapter 3 **Table 3.2 storyboard** / main menu (as amended in Chapter 4 §4.3), the main menu screenshot | Four icon buttons at the top right (Recycling Guide, Achievements, Leaderboard, Settings); no credits | Add the fifth icon, **"i" Credits**, first in the row, and the credits pop-up (title, scrolling list, close) as a small extra scene after the mode choice (a pop-up, not a screen of its own); retake the main menu screenshot. Its purpose in one sentence: the game credits the third-party assets it uses, as the CC BY 4.0 licences of two models require | D82 | ✅ FYP Report v15 (6 Dec 2026) |
| U110 | Appendix or Chapter 4 §4.4 (asset design), wherever the report lists the third-party assets | — | Optionally a screenshot of the credits card, and a line that the same credits are in the game. The names in its "Made by" lines are placeholders in the game until the developer gives them | D82 | ⬜ (optional, no credits screenshot in v15) |

### 10.5 The main menu logo (D83, Iteration 63, 2 Dec 2026)

The main menu's title is now the game's logo: "Recreo" in Permanent Marker on a tilted kraft plate with two strips of
tape and "this side up" arrows (Figma direction U's marker look with V's arrows), shown at 80 % (see `GAME_SYSTEMS.md`
§10.16). Every other title keeps the stencil plate of D72. The same day the Recycling Guide's book icon gained a short
bookmark line.

| # | Where | Currently says | Change | Source | Status |
|---|---|---|---|---|---|
| U111 | Chapter 3 **Table 3.2 storyboard**, main menu, T1 "Game title" (as amended in Chapter 4 §4.3); Figure 4.6 *Main Menu over the 3D Town* (U105i) and any other main menu screenshot | The title as text ("RECREO"; since D72 Saira Stencil on a cardboard plate) | Describe T1 as the **logo**: "Recreo" written in marker on a kraft plate held by two tapes, with "this side up" arrows; retake the main menu screenshots after it (with U109's "i" button) | D83 | ✅ FYP Report v15 (6 Dec 2026) |
| U112 | Wherever the report names the fonts (U106e; Table 3.7 software / asset list if fonts are listed) | Archivo and Saira Stencil One | Add **Permanent Marker** (the logo only): Font Diner. (2010). *Permanent Marker* [Typeface]. Google Fonts. Apache License 2.0 | D83 | ✅ FYP Report v15 (6 Dec 2026) |
| U113 | Figure 4.5 *Interface Design Directions in Figma* (U105h), if its text says one direction was used throughout | Direction V chosen | Add that the main menu logo takes direction U's marker plate with V's arrows (the developer's choice, 2 Dec 2026); the rest of the interface stays V. The book icon's bookmark line needs no text, only the retaken screenshots | D83 | ✅ FYP Report v15 (6 Dec 2026) |

### 10.6 The click ripple in the walkable town (D84, Iteration 64, 2 Dec 2026)

A tap in the walkable town that sends the player walking now shows a small green ripple on the ground where the figure
walks to (a ring that grows and fades while four chevrons close in on it, about 0.4 s; at a spot's stand point when a
spot is tapped) and plays a soft tap sound. With Reduce animations on there is no ripple (the sound stays). Designed in
Figma beside direction V (see `GAME_SYSTEMS.md` §10.17). Not taught in the tutorial or How to Play for now.

| # | Where | Currently says | Change | Source | Status |
|---|---|---|---|---|---|
| U114 | Chapter 3 **Table 3.2 storyboard**, the new Walkable Town scene (U96), and Chapter 4 §4.3 (the walkable town's design) | The town: tap to walk (U95, U96) | Add an element to the Walkable Town scene, e.g. **A1 "Click ripple"**: a green ring with four closing chevrons where a tap sends the player, with a tap sound; none with Reduce animations. In §4.3, one sentence: added on 2 Dec 2026 so that a tap is answered at once, before the figure has turned | D84 | ✅ FYP Report v15 (6 Dec 2026) |
| U115 | Chapter 4 §4.5.3 **Confidence** (Table 4.6) and, if the report lists feedback for each action, Chapter 2's feedback discussion | — | Add the ripple and tap sound to the walkable town's immediate feedback (ARCS Confidence: the player sees and hears that the tap was understood; Reduce animations keeps only the sound) | D84 | ✅ FYP Report v15 (6 Dec 2026) |
| U116 | Wherever the report lists the sound effects or Kenney's packs (U106d) | Kenney's free packs | Name the **Interface Sounds** pack among them if packs are listed (the tap is `drop_002`, CC0); nothing to add if only "Kenney" is named | D84 | ✅ FYP Report v15 (6 Dec 2026) |
| U117 | Figure 4.5 *Interface Design Directions in Figma* (U105h) and U105s (the town screenshot) | — | Optionally show the ripple's two components (Click/Ring, Click/Chevron) on the Figma page, and a town screenshot with a ripple on the street | D84 | ⬜ (optional, not in v15) |

### 10.7 The kraft cursor set (D85, Iteration 65, 2 Dec 2026), and taps behind a litter pile

On Windows the mouse now shows the game's own cursors, drawn in Figma beside direction V (see `GAME_SYSTEMS.md`
§10.18): an ink arrow, a green arrow over anything that responds (buttons, the town's spots, a missed item that can be
rescued), a smaller lighter arrow while the button is held, an open hand over an item that can be picked up and a closed
hand while carrying it. Android has no mouse pointer and is unchanged. In the same session a bug the developer found was
fixed: a tap on the paving behind a spot's litter pile walked the player to the front of the pile (`GAME_SYSTEMS.md`
§10.14, *Iteration 65*).

| # | Where | Currently says | Change | Source | Status |
|---|---|---|---|---|---|
| U118 | Chapter 3 **Table 3.2 storyboard** (an element for all screens) and Chapter 4 §4.3 | — | Add a cross-screen element, e.g. **A15 "Mouse cursors (Windows)"**: the five kraft cursors and when each shows. In §4.3, one or two sentences: added on 2 Dec 2026 so that the pointer shows what a click will do, in the kit's look; Windows only, since phones have no pointer | D85 | ✅ FYP Report v15 (6 Dec 2026) |
| U119 | Chapter 4 §4.5.3 **Confidence** (Table 4.6), and §4.5.1 **Attention** if the menu look is listed there | — | Add the cursors to the immediate feedback (Confidence: the cursor changes before the click, so the player can see what a click will do); one line under Attention (they match the cardboard kit) | D85 | ✅ FYP Report v15 (6 Dec 2026) |
| U120 | Chapter 3 **Table 3.3 asset list** / Chapter 4 §4.4 (asset design), and Figure 4.5 *Interface Design Directions in Figma* (U105h) | — | Add the cursor set (five 48 px cursors, the project's own work in Figma, direction V); optionally show the five components on the Figma page | D85 | ✅ FYP Report v15 (6 Dec 2026) |
| U121 | Chapter 4 §4.6 (or Chapter 5) **alpha testing**, where defects found and fixed are listed | — | Add defect 42 (`DEVELOPMENT_LOG.md` §A10): a tap behind a litter pile walked the player to the pile; fixed with tap areas that follow the pile's shape, its sign and its "!" (Iteration 65); retested in Play | Iteration 65 (a fix, not a decision) | ✅ FYP Report v15 (6 Dec 2026) |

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
| U122 | Chapter 3 storyboard (the gameplay screens' bins) as amended in Chapter 4 §4.3–4.4, wherever U86 (D67) was written, and every gameplay screenshot | Each bin shows its name on a white tag (or, after U86, a logo sticker with the name in the player's language) | Describe **D88**: the bin's icon and English name are printed on the 3D bin's own label, in two looks (Marker Sticker, the default, and Stencil Spray), chosen in the Sandbox. Say why: the UI sticker floated over the bin and could stick out past it; on the model the label moves, shades and gets dirty with the bin. Note the name is English in both languages, like the labels on real bins. Retake the gameplay screenshots | D88 | ✅ FYP Report v15 (6 Dec 2026) |
| U123 | Chapter 4 §4.4 (asset design) and Figure 4.5 *Interface Design Directions in Figma* (U105h), or a figure of its own | — | Add the bin labels as the project's own work in Figma (with Claude's help through the Figma connection, checked by the developer; word it with the other AI-assisted assets): the four Marker and four Stencil labels. A process figure can show the trials the developer turned down (voxel, flat decal) next to the chosen hand-made looks (`Screenshot/bin_labels_v5_voxel.png`, `bin_labels_v6_AB.png`, `bin_labels_v7_trials.png`, `bin_labels_v7.png`) | D88 | ✅ FYP Report v15 (6 Dec 2026) |
| U124 | Chapter 4 §4.5.3 **Confidence** (Table 4.6, learning requirements), and §4.5.1 **Attention** if the look is listed there | The logo sticker (D67, if written) | The bin labels on the bins (D88) under Confidence: the player sees at a glance which bin takes what (icon, name, colour); one line under Attention (a hand-made look, not a corporate one) | D88 | ✅ FYP Report v15 (6 Dec 2026) |
| U125 | Chapter 4 §4.6 (or Chapter 5) **alpha testing**, where defects found and fixed are listed | — | Add defects 43 (the sticker poking past the bin, fixed by D88) and 44 (the practice room's cabinet looking patchy, repainted), both found by the developer from screenshots on 2 Dec 2026 (`DEVELOPMENT_LOG.md` §A10) | Iteration 66 | ✅ FYP Report v15 (6 Dec 2026) |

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
| U126 | Chapter 3 §3.2.1 / Table 3.3 Level and Scoring Design (or Chapter 4 §4.3 design changes), wherever the levels' rules are listed | Levels 2–3: more bins, items and full bins (D64); no contamination (the v1.4 meter was removed, D47) | Add **batch contamination (D89)** to Levels 2–3: 3 wrong sorts on one bin contaminate it (a step of dirt each), drops refused, a hold + one skill check round to clean, the batch's points lost (also for a bin left contaminated at the end); emptying a full bin keeps its points; off in Level 1 and Challenge. Explain the differences from the supervisor's rule (the list above) | D89 | ✅ FYP Report v15 (6 Dec 2026) |
| U127 | Chapter 3 **Table 3.2 Low-Fidelity Storyboard**, Scene 3 Gameplay and Scene 6 Level Complete (as amended in Chapter 4), and every Results screenshot | Scene 6: the card alone (score, bonus, total, best, missed, stars, fact, buttons) | Scene 6 gains **T4 Collection report**, a column beside the card: the verdict ("Semua tong bersih …" / "1 tong tercemar. Barang ke tapak pelupusan: N (−P mata).") and "Kesilapan anda", up to five rows "Item → Bin" then "+N more"; Level 1 shows mistakes only; not in Challenge. Scene 3: a contaminated bin (tint, glow, "Tercemar! Tahan untuk bersihkan", "−N" when cleaned). Retake the Results screenshot of Level 2 or 3 after the developer's test | D89 | ✅ FYP Report v15 (6 Dec 2026) |
| U128 | Chapter 3 Table 3.2 Tutorial scene (U96: "3 / 12"), Chapter 4's tutorial description (U95, U101: "12 lessons"), and Scene 2 How to Play | 12 lessons; How to Play's four steps | **14 lessons**: 12 "A dirty bin" (a wrong item on an already dirty Paper bin contaminates it), 13 "A contaminated bin" (clean it, then sort the item), 14 the door. How to Play's steps gain a fifth: wrong items make a bin dirty; too many and it is contaminated; hold to clean it, but its points are lost. Add TC cases to Table 3.8 (U101): a contaminated bin refuses a drop; cleaning loses the batch; the verdict and mistakes on the Results | D89 | ✅ FYP Report v15 (6 Dec 2026) |
| U129 | Chapter 4 §4.5 ARCS mapping (§4.5.2 **Relevance**, §4.5.3 **Confidence**, §4.5.4 **Satisfaction**; Figure 2.4) | — | Relevance (R1 goal orientation, R3 familiarity): a contaminated batch goes to landfill, as in real recycling; Confidence (C3 personal control): the dirt shows the risk step by step, the report lists each mistake with its right bin; Satisfaction (S3 equity): the loss is the bin's own batch, shown as "−N". Text in `DEVELOPMENT_LOG.md` §A9 | D89 | ✅ FYP Report v15 (6 Dec 2026) |
| U130 | Chapter 4 §4.6 (or Chapter 5) **alpha testing**: unit tests and defects | 398 unit tests (2 Dec) | **409** Edit Mode tests (3 Dec: +10 `BinContaminationTests`, +1 content check); defects 45–49 found and fixed while testing D89 (the tag's wrap, the verdict over the panel, wrapped rows, "All bins clean" over a dirty bin, "0 (−0 points)") (`DEVELOPMENT_LOG.md` §A10) | Iteration 67 | ✅ FYP Report v15 (6 Dec 2026) |
| U131 | Chapter 6 limitations and future work | — | Limitations (log §C2): contamination off in Level 1 and not in Challenge, End Game's unsorted items not listed as mistakes, a subtle glow, placeholder sounds. Future work (log §C3): contamination in Challenge, if the developer decides so | D89 | ⬜ (Chapter 6, not in v15) |
| U132 | Chapter 3 Table 3.5 Asset List (sounds) | — | Two more sound events (bin contaminated, bin cleaned), using placeholder Kenney CC0 sounds already listed (no new source to cite) | D89 | ✅ FYP Report v15 (6 Dec 2026) |

### 10.10 The bin labels' text in the pixel look (a fix of D88, Iteration 68, 3 Dec 2026)

Not a new decision: the developer found the label names too pixelated to read in Play (screenshot, 3 Dec 2026: "the
text is too pixelated"), and the labels are now drawn smoothly while the rest of the bin keeps the pixel look
(`DEVELOPMENT_LOG.md` Iteration 68, defect 50). It touches the report through its screenshots, testing and asset notes.

| # | Where | Currently says | Change | Source | Status |
|---|---|---|---|---|---|
| U133 | Every gameplay or Challenge screenshot that shows the bins (Chapter 4 §4.3.3; see U122) | Screenshots taken before the evening of 3 Dec 2026 show the label names in blocks | Take them (again) after Iteration 68, so the names read; `Screenshot/bin_labels_crisp_level3.png` shows the four bins as they look now | Iteration 68 (fix of D88) | ✅ FYP Report v15 (6 Dec 2026) |
| U134 | Chapter 4 §4.6 (or Chapter 5) **alpha testing**: unit tests and defects (see U125, U130) | 409 Edit Mode tests (U130) | **410** Edit Mode tests (3 Dec: +1 content check, `TheBinLabels_StayReadable_InThePixelLook`); add defect 50 (the label text too pixelated, found by the developer; fixed with mipmaps on the label pictures and the labels drawn smoothly in the pixel look). Optional figure: `Screenshot/bin_labels_crisp_before_after.png` | Iteration 68 | ✅ FYP Report v15 (6 Dec 2026) |
| U135 | Chapter 4 §4.4 (asset design), where the bin labels are described (U123), and §4.5.3 **Confidence** (U124) if the labels' role is written there | — | One sentence: the label pictures are imported with mipmaps and drawn smoothly within the toon style's pixel look, so the bin's name stays readable at its small size on screen (a Sandbox switch, Crisp Bin Labels, brings back the old look) | Iteration 68 | ⬜ (one sentence on mipmaps, not in v15) |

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
| U136 | Chapter 3 beta testing, the paragraph "Every session will follow the same steps" (v14) | "the participant gives informed consent on a Google Form … Right after playing, the participant answers the questionnaire on the same Google Form, in Malay or English" | "… gives informed consent on a Google Form that shows the Participant Information Sheet … Right after playing, the participant answers the questionnaire on a second Google Form, in Malay or English, which asks for consent again because neither form collects names" | the developer, 4 Dec 2026 | ✅ FYP Report v15 (6 Dec 2026) |
| U137 | Chapter 3 Table 3.10 Beta Testing Plan, procedure row (v14) | "… then the questionnaire on one Google Form; the platform used is recorded" | "… then the questionnaire on a second Google Form; the platform used is recorded" (consent is already listed at the start of the row) | the developer, 4 Dec 2026 | ✅ FYP Report v15 (6 Dec 2026) |
| U138 | Appendices, if ERC 1 and ERC 2 are attached | ERC 2 v1.2: consent "at the start of a Google Form", the questionnaire "on the same Google Form"; ERC 1 v3: consent "at the start of the Google Form" | Attach the updated versions (ERC 2: "on this Google Form" / "on a separate Google Form"; ERC 1: "on a Google Form before playing"), matching the forms. ERC 2 BM statement 5: "and" → "dan". **ERC 2 v1.3 made 4 Dec 2026** (`ERC FORMS/MYERCFORM/2. C.F.B.CoE ERC 2 Participant Information Sheet - Recreo v1.3.docx`, these five sentences only) and **ERC 1 v4** (`... - SIGNED - v4.docx`, the one sentence in the ethical considerations: "gives informed consent on a Google Form before playing") | the developer, 4 Dec 2026 | ⬜ (appendices not updated in v15) |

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
| U139 | Chapter 3 §3.2.2 **Figure 3.3 Overall Game Flowchart** and its paragraph (with U95) | U95's flow: first Journey → **Tutorial (practice room)** → the door → walkable town | Put the **sky island** before the practice room: first Journey → *first time on this device?* → **sky island** (lesson 1 "Walk around": tap the ground twice; lesson 2 "Into the tower": tap the door or follow the green path, the card "Practice Tower" → Go inside) → **practice room** (its lessons go on from "3 / 16") → the door → walkable town. **Skip** on the island: from the first Journey it marks the tutorial as seen and opens the town; from How to Play it goes back to How to Play. How to Play → Play the Tutorial also opens the island. With the dioramas switched off, the practice room opens straight away | D86 | ✅ FYP Report v15 (6 Dec 2026) |
| U140 | Chapter 3 **Table 3.2 Low-Fidelity Storyboard** (with U96, U128) | U96's two new scenes (Tutorial in the practice room, Walkable Town); the practice room's count "3 / 14" (U128) | **A third new scene, "Tutorial: Sky Island"**, before the practice room: G1 the two islands, the bridge and the tower at golden hour, the player figure, G2 the pointing cursor tapping the grass, the green path to the door, T1 the lesson bubble ("1 / 16"), B1 the door's card "Practice Tower" with Go inside, B2 Skip. The practice room scene's count becomes **"3 / 16"** | D86 | ✅ FYP Report v15 (6 Dec 2026) |
| U141 | Every place the tutorial's size is given: Chapter 3's tutorial description (U97), Chapter 4's (U95, U101, U128), How to Play's step 6 | "14 lessons" (U128), all in the practice room | **16 lessons**: 2 on the sky island (walk; the door) and 14 in the practice room. How to Play's step 6 now mentions the island's two lessons | D86 | ✅ FYP Report v15 (6 Dec 2026) |
| U142 | Chapter 3 **Table 3.5 Asset List** and Chapter 4 §4.3 / §4.4 (Figure 4.4, with U99) | the four dioramas and the practice room | Add **the sky island** (our own, built in Blender: two islands, a stone arch bridge with lanterns, a stone tower with a red slate roof and a working door, a sign, a bench, three pots with soil and flowers, a slat crate, a pond with its own water shader, a golden-hour sky, a sea of clouds, floating rocks); **8 Poly Haven models** (Island Tree 02, Flower Gazania, Periwinkle Plant, Celandine 01, Dandelion 01, Fern 02, Wooden Lantern 01, Rock Moss Set 01) and **7 Poly Haven textures** (Castle Wall Slates, Aerial Rocks 02, Leafy Grass, Red Slate Roof Tiles 01, Old Planks 02, Stone Pathway, Rocky Trail), all CC0; **the wind ambience** (our own, generated from noise); the **player figure v3** (our own, still a placeholder). Figure 4.4 could show the island as another setting | D86 | ✅ FYP Report v15 (6 Dec 2026) |
| U143 | References / credits (with U106) | — | **Poly Haven** as an asset source (CC0: no credit required, but the report lists its sources, and the game's credits name every author). Authors and pages: `Assets/ThirdParty/PolyHaven/SOURCE.md` (Rob Tuytel, Rico Cilliers, James Ray Cock, Jenelle van Heerden, Amal Kumar, Charlotte Baglioni, Kless Gyzen). If U100 already adds Poly Haven for the practice room, one reference covers both | D86 | ✅ FYP Report v15 (6 Dec 2026) |
| U144 | Chapter 4 §4.2 (asset production) and Table 3.7 Software Requirements if it lists how Blender is used | Blender for the 3D models | One or two sentences: the sky island is built by a **Python script run in Blender's background mode** (no window): it builds the island, checks every mesh, saves it, writes a quality report and exports the FBX. This replaced building it live after Blender crashed twice that way (defect 51). The handheld camera wobble uses **Cinemachine's noise** (Handheld Normal Mild), also on the town's camera | D86 | ✅ FYP Report v15 (6 Dec 2026) |
| U145 | Chapter 4 §4.5 **ARCS** (Tables 4.3–4.7, Figure 2.4; with U103) | the tutorial's Confidence rows (U103) | **Proposal (not yet in `DEVELOPMENT_LOG.md` §A9; check with the developer):** Attention A1 perceptual arousal: the island's view, the wind and the handheld camera; Confidence C1 learning requirements: tap-to-move is taught on its own, before the town needs it; C3 personal control: Skip, and the replay from How to Play. The developer's aim was that the player "feel relaxed" | D86 | ✅ FYP Report v15 (6 Dec 2026) |
| U146 | Chapter 3 **Table 3.8 Black-box Test Cases** (with U101) | the tutorial's and the town's cases (U101) | **Add:** the first Journey opens the sky island; tapping the ground walks there and lesson 1 passes after two walks; tapping the door (or following the green path) opens the card "Practice Tower"; Go inside → the practice room at "3 / 16"; Skip from the first Journey → the town; Skip from How to Play → How to Play; How to Play → Play the Tutorial opens the island; Reduce animations stops the camera's wobble | D86 | ✅ FYP Report v15 (6 Dec 2026) |
| U147 | Chapter 4 §4.6 (or Chapter 5) **alpha testing**: unit tests and defects (with U125, U130, U134) | 410 Edit Mode tests (U134) | **413** Edit Mode tests (+3 on 3–4 Dec: the island from How to Play opens once and counts its lessons; the island from the Journey opens in place; the island's two lessons are saved in the main menu). **Defects 51–58** (`DEVELOPMENT_LOG.md` §A10): Blender crashing in the live session (51), the bridge's gap (52), the lanterns' light (53), squares on the water (54), the invisible trail (55), gaps in the pond's rocks (56), the overlapping pots and the crate (57), the player figure v2 (58) | Iteration 69 | ✅ FYP Report v15 (6 Dec 2026) |
| U148 | Chapter 6 **limitations** (with U104) | — | The island is about 400,000 triangles drawn live, and its cost on Android phones was not measured before the beta; the player figure is still a placeholder (one-piece hair, a crease at the sleeve, no rig: the walk swings its parts). Replace any of these the beta showed to be fixed or worse | D86 | ⬜ (Chapter 6, not in v15) |
| U149 | Screenshots (Chapter 4; with U105, U122) | — | New figures for the island: lesson 1 (walking), lesson 2 with the green path and the door's card, and a view of the whole island. **Take them again from the beta build**: `Screenshot/sky_island_D86_lesson1_walk.png`, `_lesson2_door.png` and `_door_card.png` show the first build, before the polish (pond, trees, flowers, lanterns, pots, crate). Retake any town screenshot that shows the player figure (v3 since 4 Dec) | D86 | ✅ FYP Report v15 (6 Dec 2026) |

### 10.13 The v0.8 beta builds (Iteration 70, 4 Dec 2026) and the beta itself

Just after midnight on the beta day the game was frozen and built as **v0.8** (the developer: "Let's do Beta builds now,
we'll freeze the game build for now. This update version number to v0.8. Make an android and desktop build in
D:\Recreo\Recreo\Builds"). The beta took place the same day (4 Dec 2026). U108 above is corrected to v0.8. Written on
4 Dec 2026 after the beta, at the developer's reminder. Details: `DEVELOPMENT_LOG.md` Iteration 70, `GAME_SYSTEMS.md`
§10.6.

| # | Where | Currently says | Change | Source | Status |
|---|---|---|---|---|---|
| U150 | Chapter 4's **release** section (§3.2.5 Release in Chapter 3 if it names the builds), `DEVELOPMENT_LOG.md` §A1 | "a Windows desktop application and an Android APK" (no details) | The beta builds, **v0.8**: **Android** `Recreo_v0.8.apk`, 115 MB, IL2CPP, ARM64, package `com.recreo.game`, version code 11, signed with Unity's debug key (installs by hand from the file; not for the Play Store, which needs a proper keystore); **Windows** x64, Mono, a 309 MB folder with `Recreo.exe`, sent zipped without the `Recreo_BurstDebugInformation_DoNotShip` folder. Both run offline | Iteration 70 | ✅ FYP Report v15 (6 Dec 2026) |
| U151 | Chapter 3 §3.2.4 Beta Testing ("the same build of Recreo, which is fixed before the beta test begin") and Chapter 5's description of the beta | an unnamed build; no date, participants or platforms | Name the build: **v0.8, frozen on 4 Dec 2026**. Add what happened: the beta took place on **4 Dec 2026** at a CSP650 session hosted by the lecturer, where 2 or 3 classes tested each other's games, and the developer ran the Recreo sessions. **The number of participants, the platforms they played on (Android APK / Windows laptop), valid responses and anything that went wrong: from the developer and the form data only (not given yet; never estimate them).** Also the post-beta checklist in `FYPMemoryLogV2.md` (report folder) | Iteration 70; the beta | ⬜ (v15 names the build (v0.8, 4 Dec 2026) and the two Google Forms; the participant numbers wait for Chapter 5) |
| U152 | Chapter 5 (observations during the beta, `DEVELOPMENT_LOG.md` §B4) and Chapter 6 §6.2 limitations | — | The testers' comments as the developer remembered them on the evening of 4 Dec (nothing was written down during the sessions, so present them as the developer's observations, not as form data, and give no counts): lag on mid-range Android phones (Poco F6) at 30 fps, smooth on a Samsung S25, and a wish for 60 fps; too fast-paced, no warning before the skill check; no loading screen before the levels and the practice room; glass and plastic bottles look alike and metal has no shine; the bin labels too small to read (unreadable on Android); the items need more detail, and the bins of the disposable cutlery (General) and the aluminium tray (Plastic & Metal) were questioned; the sky island's Skip button too eye-catching, pressed without thinking. The fixes made after the beta become a post-beta iteration in Chapter 4 (new rows when they are built). The Android lag is a §6.2 limitation until it is fixed | the beta (4 Dec 2026) | ⬜ (Chapter 5, not in v15) |

### 10.14 Blender 5.2.5 LTS from 6 Dec 2026

The developer moved the project's Blender from 4.4.3 to **5.2.5 LTS** on 6 Dec 2026 ("There's new Blender 5.2, keep in
mind we're going to use this now instead of 4.4"). Every asset made before 6 Dec was made in 4.4.3. `DEVELOPMENT_LOG.md`
§A1.

| # | Where | Currently says | Change | Source | Status |
|---|---|---|---|---|---|
| U153 | Chapter 3 **Table 3.7 Software Requirements** / Chapter 4 §4.2.2 (U63, U100), the citation (U106i) and the credits screen's tools line (no version, no change) | Blender 4.4.3 | **Only if an asset in the final game is made or rebuilt in 5.2:** "Blender 4.4.3 (the assets up to 5 Dec 2026) and Blender 5.2.5 LTS (from 6 Dec 2026)", and add the citation Blender Foundation. (2026). *Blender* (Version 5.2.5 LTS) [Computer software]. If nothing is rebuilt in 5.2, the report stays at 4.4.3 | The developer, 6 Dec 2026 | ✅ FYP Report v15 (6 Dec 2026) |

### 10.15 The first post-beta fix: the tutorial's hold-to-skip (D90, the beta's F7) and the player figure v3.1–v3.2 (Iteration 71, 6 Dec 2026)

The first of the beta fixes, smallest first (the developer, 6 Dec 2026: "We'll fix smaller stuff first before the big
stuff that require alot of work"; the order F7, F5, F2, F3, F6, F4, F1). F7: testers pressed the sky island's Skip
the moment they arrived. Three options were offered; the developer chose a hold ("Yes stay hidden until first lesson
done, do C. Put skip on top left of the screen instead of the tutorial card."). The same day the player figure lost its
round seat (v3.1, defect 59) and got new hair (v3.2) from the developer's reference pictures and briefs. Details:
`DEVELOPMENT_LOG.md` Iteration 71, `GAME_SYSTEMS.md` §5.30 (*Hold to skip*) and §5.32, `ASSET_TRACKER.md` ENC-10.

| # | Where | Currently says | Change | Source | Status |
|---|---|---|---|---|---|
| U154 | Chapter 3 **Table 3.2 Low-Fidelity Storyboard** (with U140, U96) | the sky island's B2 Skip and the practice room's Skip: a kraft button in the lesson bubble | **Skip becomes a small dark chip, "Hold to skip"** (Malay "Tahan untuk langkau"), with a ring that fills while it is held: on the island in the screen's top-left corner, in the practice room at the top left under the score; the lesson bubble is anchored top left on both. A **1 s hold** leaves the tutorial; a tap does nothing. On a first Journey it appears (fading in) once the first lesson is done; from How to Play at once | D90 | ✅ FYP Report v15 (6 Dec 2026) |
| U155 | Chapter 3 **Table 3.8 Black-box Test Cases** (with U146, U101) | "Skip from the first Journey → the town; Skip from How to Play → How to Play" (U146) | **Change the Skip cases:** on a first Journey no Skip shows in lesson 1, and it appears after it; a quick tap on Skip does nothing; letting go before the ring is full empties it; holding it for 1 s leaves the tutorial (first Journey → the town, the tutorial marked seen; How to Play → How to Play); from How to Play Skip shows at once. The same in the practice room | D90 | ✅ FYP Report v15 (6 Dec 2026) |
| U156 | Chapter 5 (the beta's results) and Chapter 4's post-beta iteration (with U152) | F7 as an observation only (U152) | **F7 acted on after the beta** (6 Dec 2026, D90): the three options offered (a quieter button; a question before skipping; a hold) and the developer's choice of the hold, hidden until the first lesson is done, in a top-left corner. The first of the post-beta fixes; this opens Chapter 4's post-beta iteration | D90; Iteration 71 | ⬜ (Chapter 5 part open; v15 §4.4.7 tells the F7 story) |
| U157 | Chapter 4 §4.5 **ARCS** (Tables 4.3–4.7; with U103, U145) | C3 personal control: Skip (U145's proposal) | **C3 personal control:** Skip stays, but as a deliberate choice (a one-second hold), so the player still decides; **C2 success opportunities:** on a first Journey every player completes the first lesson before Skip appears (`DEVELOPMENT_LOG.md` §A9) | D90 | ✅ FYP Report v15 (6 Dec 2026) |
| U158 | Chapter 4 §4.6 (or Chapter 5) **alpha testing** (with U147) | 413 Edit Mode tests; defects 51–58 | **417** Edit Mode tests (+4 on 6 Dec: a hold completes once after holding long enough; a quick tap never skips and an early release drains; Skip is hidden on the first Journey until the first lesson is done; the hold-to-skip is saved in both overlays). **Defect 59**: the player figure v3's seat showed two round balls (fixed in v3.1, a flat seat) | Iteration 71 | ✅ FYP Report v15 (6 Dec 2026) |
| U159 | Screenshots (Chapter 4; with U149) | the island and the practice room with the old kraft Skip; the player figure v3 | **Retake:** the practice room's Skip in Play (`Screenshot/F7_HoldToSkip_PracticeRoom_EditMode.png` is an Edit Mode stand-in with the ring set by hand); the island before and after D90 (lesson 1 without Skip, then the chip in the corner; before: `sky_island_D86_lesson1_walk.png`); **every shot that shows the player figure** (v3.2 since 6 Dec). **New, for the figure:** the seat before and after (`Player_v3_Seat_Before_Back.png`, `_Side.png`, `Player_v3_1_FlatSeat_After_Back.png`, `_Side.png`) and the new hair (`Player_v3_2_SpikyHair_Blender_SixViews.png`, `_Closeups.png`, `_Island_Front.png`, `_Island_FrontThreeQuarter.png`, `_Island_Side.png`, `_Island_BackThreeQuarter.png`) | D90; the figure v3.1–v3.2 | ✅ FYP Report v15 (6 Dec 2026) |
| U160 | U153 (Table 3.7 / §4.2.2 and the citation) | Blender 4.4.3 | **U153's condition is met:** the player figure, which is in the final game, was rebuilt in Blender 5.2.5 on 6 Dec 2026. Write "Blender 4.4.3 (the assets up to 5 Dec 2026) and Blender 5.2.5 LTS (from 6 Dec 2026)" and add the 5.2.5 citation as U153 gives it | Iteration 71 | ✅ FYP Report v15 (6 Dec 2026) |
| U161 | Chapter 3 **Table 3.5 Asset List** and Chapter 4 §4.3 / §4.4 (with U142); Chapter 6 **limitations** (U148); the **AI-use disclosure** (U15, U106j) | "the player figure v3 (our own, still a placeholder)"; U148: "one-piece hair" | **The player figure v3.2:** a flat seat and new hair, chunky, faceted low-poly clumps (three taller peaks at the crown, a fringe to mid-forehead, a temple piece and a sideburn on each side, the ears clear, a zig-zag at the nape), our own, modelled by Claude with a Python script in Blender after **reference pictures and briefs the developer made with Gemini** (references only: nothing generated is in the game); approved by the developer; still a placeholder. U148: "one-piece hair" becomes "stiff hair with no motion of its own". The AI-use disclosure adds Gemini, used by the developer for a reference picture and a written brief for the figure's hair | the figure v3.2 (6 Dec 2026) | ✅ left out on purpose (the developer, 6 Dec 2026: no need to disclose it) |

### 10.16 Version 0.8.1, the builds for the supervisor, and the credits' names (Iteration 72, 6 Dec 2026)

| # | Where | Currently says | Change | Source | Status |
|---|---|---|---|---|---|
| U162 | Chapter 4 (the build history and the release paragraph; with U108, U150) | v0.8, the beta build | Add **v0.8.1 (6 Dec 2026)**: the Windows and Android builds given to the supervisor after the beta, with the first beta fix (the tutorial's hold-to-skip, D90) and the player figure v3.2. Windows `Recreo.exe` (308 MB folder), Android `Recreo_v0.8.1.apk` (114 MB, version code 12) | Iteration 72 | ✅ FYP Report v15 (6 Dec 2026) |
| U163 | Any screenshot of the credits card (U110) | the "Made by" lines as placeholders | The credits now name the developer, the supervisor and the programme and faculty as on the report's title page; take any credits screenshot from v0.8.1 or later | Iteration 72 | ✅ FYP Report v15 (6 Dec 2026) |

### 10.17 FYP Report v15 (6 Dec 2026): Chapters 1-4 brought up to v0.8.1

`FYP Report v15.docx` (beside v14 in the developer's CSP650 report folder, with a preview PDF) applies U95-U163 except the rows left open above. It adds Table 3.2 as a coloured low-fidelity storyboard of 16 scenes drawn in Figma (`Screenshot/Report_v15/Storyboard/`), test cases TC48-TC59, the new §4.4.5 (batch contamination and the collection report), §4.4.7 (the tutorial and the walkable town), and a new **§4.6 Alpha Testing** (the developer as the alpha tester: Table 4.8 black-box results, the 417 automated tests, Table 4.9 selected defects), with the Summary now §4.7. Chapters 5 and 6 are unchanged, waiting for the survey.

| # | Where | Currently says | Change | Source | Status |
|---|---|---|---|---|---|
| U164 | v15 Table 4.8 Black-box Test Results on Version 0.8.1 | `[Pass/Fail]` in yellow for TC01-TC59 on Windows and Android (N/A where Table 3.9 says so) | The developer runs the cases on both v0.8.1 builds and fills in each cell; no full run of TC01-TC59 on v0.8.1 is recorded yet | §4.6 | ✅ all Pass (the developer tested every case on both v0.8.1 builds, 6 Dec 2026); N/A as Table 3.9 |
| U165 | v15 §3.2.4, the paragraph on the supervisor's check of the Malay and English text | future tense ("will be checked") | Past tense if the check took place, with its date | v14 text | ✅ past tense: the supervisor checked and approved the items (the developer, 6 Dec 2026); the pilot is written as planned, not as done |
| U166 | v15 §4.2.3 (the player figure) and the AI-use statements | no Gemini mention (the developer's rule: AI named only for the 3D items and the storyboard) | Add Gemini for the hair reference only if the developer wants it disclosed (see U161) | U161 | ✅ no change: the developer chose not to disclose it (6 Dec 2026) |
| U167 | v15 contents, list of figures and list of tables | static entries with page numbers read from Word on 6 Dec 2026 | Update the numbers by hand (or turn the lists into fields) after any later edit that moves pages | build | ⬜ |

### 10.18 FYP Report v16, v16.1 and v16.2 (6–7 Dec 2026): the v9 voice, direction V only, no automated-tests section

Made in a session on another Claude account and recorded here on 9 Dec from its files (`DEVELOPMENT_LOG.md` Iteration 74). **v16** reworded v15 in the voice of the developer's v9 report and fixed facts against v0.8.1; **v16.1** rewrote Chapters 1–4 closer to that voice with **about 270 grammar slips put in on purpose** (the developer's request: never correct them), turned Figure 4.5 into *Cardboard Box, Stencil Interface Design in Figma* (direction V only, so the rows above that name "Figure 4.5 *Interface Design Directions in Figma*", U113, U117, U120 and U123, now mean this figure), redrew the Scene 6 wireframe without rings or tape (`Screenshot/Report_v16/S06_WalkableTown.png`) and moved the Figure 4.13 paragraph out of the pseudocode box; **v16.2** removed §4.6.2 *Automated Tests*, so *Defects Found and Fixed* is §4.6.2. Settled by the developer: the June 2026 dates stay, no extra AI disclosure, Audacity stays. The full v15 → v16 list is in the report folder's `Memory/v16 changes from v15.md`.

| # | Where | Currently says | Change | Source | Status |
|---|---|---|---|---|---|
| U168 | v16.2 §4.6 Alpha Testing, the end of its opening paragraph | "two other kinds of checks supported the black-box tests, namely the automated tests in Unity and a record of every defect that was found and fixed", while the section on the automated tests was removed in v16.2 | Either drop the automated tests from that sentence or bring back a short mention of them. While the section is out, the rows that give a unit-test count (U130, U134 and later counts such as 417) have no place in the report | v16.2 | ✅ FYP Report v16.3 (14 Dec 2026): the developer chose to drop the automated tests completely (4.6, 4.7, 4.4.7, Ch3 3.2.3); test counts stay out of the report |
| U169 | v16.1–v16.2 contents, list of figures and list of tables (see U167) | page numbers read from Word on 6 Dec for v15 | The LibreOffice preview of v16.1 shows Chapter 4 from Table 4.1 onward and the references and appendices one page later; v16.2's contents already lists "4.6.2 Defects Found and Fixed 97". Export the PDF from Word and check every number | `FYPMemoryLogV2.md`, 6 Dec evening | ⬜ |

### 10.19 The town's name chips instead of the signposts (D91, item 1 of the 9 Dec plan; Iteration 75, 9 Dec 2026)

The first item of the plan agreed on 9 Dec (`NextUpdate.md` 0.0000000). The developer found the town's signposts "the default AI way make level landmark" and chose chips on the screen ("Let's try C first."). Each spot now has a kraft name chip on the town screen; the signposts are gone and the "!" marks only the next spot. Details: `DEVELOPMENT_LOG.md` Iteration 75, `GAME_SYSTEMS.md` §10.14 *Name chips*. The current text is report v16.2: keep its deliberate grammar slips when these rows are written in. The "Currently says" column gives what the game showed before D91; check the report's own wording. **Since D92 (10 Dec) the chips are torn paper with the name only (no badge, no lock) and a locked spot has no chip: see U178, which amends U170–U172 and U175.**

| # | Where | Currently says | Change | Source | Status |
|---|---|---|---|---|---|
| U170 | Chapter 3 **Table 3.2 Low-Fidelity Storyboard**, Scene 6 Walkable Town (the v16.1 wireframe `Screenshot/Report_v16/S06_WalkableTown.png` and the Figma storyboard's S06; with U96) | signs at the spots and a "!" on the open spot | **No signposts.** Each spot has a name chip on the screen above its litter: a level badge (1, 2, 3, C), the place's name, a lock while locked, the stars once done (Challenge: a trophy and the best score); tapping a chip walks the player there; the "!" only over the next spot. Redraw the wireframe | D91 | ⬜ |
| U171 | Chapter 4 §4.4.7 (the tutorial and the walkable town) and any caption on the town's spots | the spots marked by signposts with their names (D78's bigger named signs); a "!" over each open spot; the hint "Tap the street to walk. Tap a rubbish pile to clean it up." | The spots are named by **chips on the town screen** (as U170). The chips follow the spots as the camera moves and hide when a spot leaves the screen; the "!" marks only the next spot, where the green path leads; the hint "Tap the street to walk. Tap a place's name to go there." (Malay "Ketik jalan untuk berjalan. Ketik nama tempat untuk ke sana."). The reason, for the design-change paragraph: the developer judged the signposts a generic look and wants the game polished so that it does not look AI-made | D91 | ⬜ |
| U172 | Chapter 3 **Table 3.8 Black-box Test Cases** and Table 4.8's results (with U155) | no case for the town's names | Add a case: on the town screen each spot shows its chip (badge, name; a lock while locked; stars once finished; Challenge's trophy and best score once played); tapping a chip walks the player to the spot and opens its card; a chip hides while its spot is off screen; the "!" shows only over the next spot | D91 | ⬜ (the developer runs it on a build) |
| U173 | Chapter 4 §4.5 **ARCS** (Tables 4.3–4.7; with U157) | the town's finding aids (the path, the "!", the signs) | **C1 learning requirements:** the name chips show from anywhere in the town where each level is, which are locked and how each went, and a tap takes the player there; a little **S1**: a finished spot's stars stay on show (`DEVELOPMENT_LOG.md` §A9) | D91 | ⬜ |
| U174 | Chapter 4 §4.6 **Alpha Testing**, Table 4.9 *Selected Defects* (with U158, U168) | defects up to 59; 417 automated tests | **Defect 60:** The House's name chip hid behind the STARS plate; fixed by letting each chip move clear of the HUD. **419** Edit Mode tests (+2: what a chip shows; the chips saved and wired). While v16.2 has no automated-tests section (U168), only the defect may need a place | Iteration 75 | ⬜ |
| U175 | Screenshots of the walkable town (Chapter 4's town figures; with U149, U159) | the town with signposts and a "!" over each open spot | **Retake** every town shot after D91, in Malay. New: `Screenshot/D91_TownNameChips_Play.png` (English, 9 Dec 2026: The House 2 stars, Community Yard 3 stars, Recycling Corner trophy 425) | Iteration 75 | ⬜ |

### 10.20 The bin names on paper (D92, the beta's F5, item 2 of the 9 Dec plan) and the Configuration window (D106) (Iteration 76, 10 Dec 2026)

The second item of the plan agreed on 9 Dec (`NextUpdate.md` 0.0000000), from the beta's F5: the testers could not read the bins' labels, on a phone least of all. Each play-field bin now shows its name in the game's language on a torn paper strip under its lid; Settings → Bin names hides it; the town's name chips (D91) became the same paper. A first version on a kraft chip was turned down by the developer ("it look ugly like this and not intuitive, people won't read that"); the paper is their own, made with Nano Banana 3 in Google Flow (an AI image tool). D106, outside the plan: the developer's tuning window is called Configuration, and the walking cameras' handheld wobble is calmer. Details: `DEVELOPMENT_LOG.md` Iteration 76, `GAME_SYSTEMS.md` §5.9 *The bin names on paper*, §9, §10.14 *Name chips*. The current text is report v16.2: keep its deliberate grammar slips when these rows are written in. The "Currently says" column gives what the game showed before; check the report's own wording.

| # | Where | Currently says | Change | Source | Status |
|---|---|---|---|---|---|
| U176 | Chapter 3 **Table 3.2 Low-Fidelity Storyboard**, the gameplay scenes' bins, and Chapter 4 §4.4 where the bin labels are described (with U122, U123) | each bin carries its icon and its English name printed on the label of the 3D model | Keep the printed label, and add: **under each bin's lid, its name in the player's language (Kertas, Plastik & Logam, Kaca, Sisa Am) is hand-written on a torn paper strip**, stuck on at a slight tilt, the same size on all four bins. The reason, for the design-change paragraph: the beta testers found the printed label hard to read, on a phone most of all (F5). A player can hide the strips in Settings (U179) | D92 | ⬜ |
| U177 | Chapter 4 §4.4 **asset design** (the AI art paragraph and the asset list) | — | Two new pictures: `Paper_Strip.png` and `Paper_Strip_Thin.png`, from a picture of crumpled paper the developer made with Nano Banana 3 in Google Flow (an AI image tool), the background removed and, for the bins, a thin cut with the torn edges kept; the names in Permanent Marker (already credited, D83). A first design on a kraft chip was rejected for looking generic | D92 | ⬜ |
| U178 | Wherever U170, U171, U172 and U175 are written (Table 3.2 Scene 6, §4.4.7, Table 3.8, the town screenshots) | a kraft chip with a level badge (1, 2, 3, C), the place's name, a lock while locked | **Amends U170–U172 and U175:** each chip is a torn paper strip with the place's name hand-written; **no level number and no lock**; a chip appears only once its level is open (a locked spot shows no name, only its tape); stars once finished, Challenge's trophy and best score once played. The developer's reason: "Remove the numbering in town UI and the lock symbol. UI only appear once level is available." Redraw Scene 6 with paper chips on the open spots only | D92 | ⬜ |
| U179 | Chapter 3 storyboard **Scene 9 Settings** as amended in Chapter 4, and **Table 3.8 Black-box Test Cases** with Table 4.8's results (with U155) | Settings: language, the sound sliders, Reduce animations, Reset progress, Clear leaderboard | Add the **Bin names** checkbox ("Nama tong") beside Reduce animations, on by default, kept by Reset progress. New test case: untick it, start a level, no name strips under the bins; tick it, the strips are back; Reset progress leaves it as it was | D92 | ⬜ (the developer runs the case on a build) |
| U180 | Chapter 4 §4.5 **ARCS** (Tables 4.3–4.7; with U173) | — | **C1 learning requirements:** each bin's name in the player's own language under its lid, readable on a phone, so the player learns which bin is which. **C3 personal control:** the player can hide the names once they know the bins. The town's chips now show only the places the player can open (`DEVELOPMENT_LOG.md` §A9) | D92 | ⬜ |
| U181 | Chapter 4 §4.6 **Alpha Testing**, Table 4.9 *Selected Defects* (with U174) | defects up to 60; 419 automated tests | **Defect 61:** the first paper name strip covered the bin's lid and the top of its printed label; fixed with a thinner cut of the same paper. **Defect 62:** the two Settings checkboxes looked misaligned (each at the left of its column); fixed by centring each over the button below it. **420** Edit Mode tests (+1: the strips and the Settings switch saved and wired). While v16.2 has no automated-tests section (U168), only the defect may need a place | Iteration 76 | ⬜ |
| U182 | Every gameplay screenshot with bins, the town screenshots, the Settings screenshot (with U175) | bins without paper names; the D91 kraft chips; Settings without Bin names | **Retake** after D92, in Malay. New, in English: `Screenshot/D92_PaperChips_Bins_Play.png` (Challenge's four bins), `D92_PaperChips_Town_Play.png` (the town, Campus Bus Stop's chip only), `D92_Settings_Centred_Play_EN.png` and `_MS.png` (Settings after defect 62; the first, `D92_Settings_BinNames_Play.png`, shows the misaligned rows); before: `D92_BinNameChips_Play.png` (the rejected kraft chips) | Iteration 76 | ⬜ |
| U183 | Anywhere the report names the developer's tuning window (U74, U81 were written as "the Sandbox"), and the sky island's handheld camera (the scene table's "a slight handheld camera movement") | — | **Nothing to change in v16.2:** a search of its text on 10 Dec found no "Sandbox". If U74 or U81 are written in later, call it the **Configuration window**. The handheld movement is still there, now calmer (D106), so "slight" still holds | D106 | ✅ checked 10 Dec 2026 (v16.2) |

### 10.21 Play straight to the town; Journey and Challenge on the main menu once Level 3 is finished (D93, item 3 of the 9 Dec plan; Iteration 77, 10 Dec 2026)

The third item of the plan agreed on 9 Dec (`NextUpdate.md` 0.0000000), the developer's request: "Challenge card need to be removed after clicking "Play" button. It would go straight to town, where challenge mode is accessible." The mode choice is gone: Play opens the walkable town (the tutorial the first time). Play is a green button with only the play triangle, its name in a hover label. Once Level 3 is finished, Journey (green, the triangle) and Challenge (kraft, the trophy) stand side by side in its place; Challenge loads Challenge mode and its Menu returns to the main menu. Before Level 3 is finished Challenge cannot be played at all (the town's Recycling Corner opens at the same moment). Details: `DEVELOPMENT_LOG.md` Iteration 77, `GAME_SYSTEMS.md` §10.19. The current text is report v16.2: keep its deliberate grammar slips when these rows are written in. The "Currently says" column quotes v16.2 (a search of its text on 10 Dec found the mode choice in the game overview, §3.2.2, Scenes 1–2, TC01, TC08 and §4.3.1).

| # | Where | Currently says | Change | Source | Status |
|---|---|---|---|---|---|
| U184 | Chapter 3, the game overview paragraph that starts "Items appear at random places on the screen" | "The Play button offers two modes. Journey opens a small 3D town …" | **Play opens a small 3D town** (the first time, the tutorial). **Challenge** is opened from the town's Recycling Corner and, once Journey's last level is finished, from the main menu, where Journey and Challenge then stand side by side | D93 | ⬜ |
| U185 | Chapter 3 §3.2.2 **Figure 3.3 Overall Game Flowchart** and its paragraph (with U95, U139) | "Pressing Play opens a mode choice, which offers Journey, Challenge, and a close button. On the first Journey on a device, the tutorial opens before anything else. … Thereafter, Journey opens the walkable town" | **Remove the mode choice box and its close branch.** Main menu → Play → (first time? → the tutorial: sky island, practice room) → walkable town. Add from the main menu: "Level 3 finished?" → yes: Journey (→ as Play) or Challenge (→ Challenge run → end card → Menu → main menu). Paragraph: "Pressing Play opens the walkable town. On a device that has not played before, the tutorial opens first … Once Level 3 is finished, the main menu shows Journey and Challenge in place of Play." Redraw `Figure 3.3 Overall Game Flowchart v0.8.1.png` | D93 | ⬜ |
| U186 | Chapter 3 **Table 3.2 Low-Fidelity Storyboard**, Scene 1 Main Menu (description, B1, the wireframe S01) | "A large Play button opens the mode choice, with How to Play under it." B1: Play button | "A large green Play button with a play triangle opens the walkable town (the tutorial the first time); its name shows when the pointer is over it. Once Level 3 is finished, a Journey and a Challenge button stand side by side in its place, each with an icon and a word." Elements: **B1** Play button; add **Journey button** and **Challenge button** (after Level 3). Redraw the wireframe: Play as an icon button; optionally a second small frame with the two buttons | D93 | ⬜ |
| U187 | Chapter 3 **Table 3.2**, **Scene 2 Mode Choice** (pop-up over the main menu) and the Figma storyboard's S02 | "Opens when Play is pressed. Journey opens the walkable town … Each mode has a one-line description, and the X closes the pop-up." T1, B1–B3, A1 | **Remove Scene 2.** Renumbering the scenes after it changes every reference by number (Scene 6 Walkable Town → Scene 5: U170, U178; Scene 9 Settings: U179; Scene 14 Challenge Mode): the developer chooses whether to renumber or to leave a gap with a note | D93 | ⬜ |
| U188 | Chapter 4 **§4.3.1 Main Menu and Menu Screens** and **Figure 4.6** *Main Menu over the 3D Town* | "A large Play button opens the choice between Journey and Challenge, with How to Play being placed below it." | "A large Play button, showing only a play triangle, takes the player straight to the walkable town, with How to Play placed below it. Once Level 3 is finished, Play gives way to two buttons, Journey and Challenge." The reason, for the design-change paragraph: the developer asked for the Challenge card to go, because the town already leads to Challenge; a new player is not asked to choose between modes before knowing either. **Retake Figure 4.6** (Play as an icon); new: `Screenshot/D93_MainMenu_PlayIcon_Play.png` and `D93_MainMenu_JourneyChallenge_Play.png` (English; retake in Malay) | D93 | ⬜ |
| U189 | Chapter 3 **Table 3.8 Black-box Test Cases** TC01 and TC08, with Table 4.8's results (with U155) | TC01: "click Play on the main menu, then Journey". TC08 *Mode choice*: "Click Play, then the X, then Play and Challenge" → "The mode choice opens and closes, and Challenge opens Challenge mode" (Pass) | TC01: "click Play on the main menu". **TC08 becomes *Play, Journey and Challenge*:** on a device where Level 3 is not finished, the main menu shows one Play, which opens the walkable town; after finishing Level 3 it shows Journey and Challenge; Journey opens the town, Challenge opens Challenge mode, and its Menu returns to the main menu. Table 4.8: the old TC08 result no longer applies | D93 | ⬜ (the developer runs TC08 on a build) |
| U190 | Chapter 4 §4.5 **ARCS** (Tables 4.3–4.7; with U173, U180) | R2: a choice of play style, Journey or Challenge (the mode choice) | **R2 motive matching:** the choice of play style comes once the player knows the game: Play leads into Journey, which teaches the bins, and after it Journey and Challenge stand side by side. **C3 personal control:** from then on the player picks how to play. A little **Attention**: one card less to read before playing (`DEVELOPMENT_LOG.md` §A9) | D93 | ⬜ |
| U191 | Chapter 4 §4.6 **Alpha Testing**, Table 4.9 *Selected Defects* (with U181) | defects up to 62; 420 automated tests | **Defect 63:** in the first build of the Journey and Challenge buttons, "CHALLENGE" reached the button's dashed cut line and "JOURNEY" came out larger; fixed by giving both labels the same size range, so both are the same size with a margin. **422** Edit Mode tests (+2: when the menu shows the two buttons; Play, the buttons and no mode card saved and wired). While v16.2 has no automated-tests section (U168), only the defect may need a place | Iteration 77 | ⬜ |
| U192 | Chapter 4's figures that show the main menu or the mode choice (Figure 4.6; any v15 figure of the menus, `Screenshot/Report_v15/`) | the big Main / Play button with its word; the mode choice pop-up | **Retake** after D93, in Malay: the main menu with the icon-only Play, and with Journey and Challenge after Level 3. Drop any figure of the mode choice | Iteration 77 | ⬜ |

### 10.22 The skill check's heads-up and a gentler pace (D94, the beta's F2, item 4 of the 9 Dec plan; Iteration 78, 12 Dec 2026)

The fourth item of the plan agreed on 9 Dec (`NextUpdate.md` 0.0000000), from the beta's F2: the testers found the game too fast-paced, and the skill check started without any warning. The developer: "The whole level feel too fast". Every skill check round now starts with a heads-up (a short warning sound, the green zone blinks once, the needle waits 0.3 s); the needle is a little slower; Levels 1–3 give more time and Challenge starts slower. The warning sound is the project's first **made with an AI tool, ElevenLabs**; the developer asked to be reminded to add it to the report (U196).

| # | Where | Currently says | Change | Source | Status |
|---|---|---|---|---|---|
| U193 | Chapter 3 **Table 3.3 Level and Scoring Design** and the level text in §3.2.1 (with U45, U56) | time limits 45 / 60 / 80 s; each item lasts 10 / 8 / 6 s | **60 / 75 / 95 s**; each item lasts **13 / 11 / 9 s** and new items appear **1.5 s** apart in every level (were 0.8 / 0.7 / 0.6 s, if the gap is given); the item counts (6 / 12 / 18) and the items at once (2 / 3 / 4) are unchanged. For the design-change paragraph (Chapter 4 §4.3): the beta testers found the game too fast (F2), and the developer chose a gentler pace: "The whole level feel too fast" | D94 | ⬜ |
| U194 | Chapter 3, Challenge mode's rules (Table 3.3's Challenge row or §3.2.1; Table 3.2 Scene 14 Challenge Mode) | it starts with 2 items at once, each lasting 9 s (0.7 s apart, if given) | It starts with 2 items at once, each lasting **11 s**, **1.2 s** apart; then, as before, every 5 sorted items add one more on screen (up to 5) and take 0.5 s off (down to 4 s). The developer chose the slower start too ("Yes, a slower start") | D94 | ⬜ |
| U195 | Chapter 3 **Table 3.2**, Scene 13 Skill Check, and Chapter 4 §4.3 where the skill check is described (with U68, U105c, U105o) | five rounds; the needle faster and the zone smaller each round | Add: **each round begins with a heads-up**: a short warning sound, the green zone blinks once, and the needle waits a moment at the top (0.3 s) before it turns; a press during it does nothing. The needle is a little slower (one turn in 2.0 s in the first round to 1.1 s in the last; was 1.6 to 0.8 s), with 0.2 s between rounds. The same heads-up opens the one round that empties a full bin. For the design-change paragraph: the beta testers said the skill check started without warning (F2); after trying a first heads-up of 0.6 s the developer asked for a shorter one ("Shorten the heads-up between round, it took too long") and accepted 0.3 s ("Feels right") | D94 | ⬜ |
| U196 | Chapter 4 §4.4 **asset design** (the sound paragraph and the asset list), §4.2.2 **software list**, and the credits wherever the report lists them | sounds from Kenney (CC0), music from MintoDog (CC0); no AI tool for sound | **Add ElevenLabs** (elevenlabs.io) to the software and AI tools used: the skill check's warning sound (`SFX_SkillWarning`, 0.65 s) was **generated with ElevenLabs' sound effects model** from a text prompt (the prompt is in `DEVELOPMENT_LOG.md` §A8), one take, on the free plan (non-commercial use with credit; the game's credits now name it). The developer's brief: a satisfying sound that fits the game, "kinda like dead by daylight vibe". The other sounds are still Kenney's. **The developer's own reminder: add ElevenLabs to the report** | D94 | ⬜ (the developer) |
| U197 | Chapter 4 §4.5 **ARCS** (Tables 4.3–4.7; with U180, U190) | — | **A1 perceptual arousal:** the warning sound and the blinking zone before each skill check round. **C2 success opportunities:** the needle waits, then turns a little slower; Levels 1–3 give each item more time and a longer clock, and Challenge starts slower, so adults have time to look at an item and pick its bin (`DEVELOPMENT_LOG.md` §A9) | D94 | ⬜ |
| U198 | Chapter 3 **Table 3.8 Black-box Test Cases** with Table 4.8's results (with U155, U189), wherever a case gives a level's time limit or covers the skill check | a level's clock (Level 1 from 0:45, if stated); the skill check case without a heads-up | Level 1's clock starts at **1:00** (Level 2 1:15, Level 3 1:35). In the skill check case, each round starts with the warning sound and a blink while the needle waits, and a press during it does nothing | D94 | ⬜ (the developer runs the cases on a build) |
| U199 | Chapter 4 §4.6 **Alpha Testing** (with U191), and Chapters 5–6 where the beta's comments are discussed (with U152) | 422 automated tests; F2 (too fast, no warning before the skill check) as a comment | **426** Edit Mode tests (+4: the heads-up's rules and the saved values); while v16.2 has no automated-tests section (U168), nothing to write there. Where the beta's comments are discussed, F2 can say it was acted on (D94, 12 Dec 2026). No new defect: the shorter heads-up was the developer's tuning, not a fault | Iteration 78 | ⬜ |
| U200 | Chapter 4's figures of the skill check (Figure 4.12, with U105o) and any gameplay figure that shows a level's clock | the skill check without a heads-up; Level 1's clock from 0:45 | Optional new figure: `Screenshot/D94_SkillCheck_HeadsUp_Play.png` (the needle waiting at the top, the zone mid-blink, Level 1's clock on the new 60 s; English, taken at the first 0.6 s setting). Retake in Malay any figure whose clock time shows | Iteration 78 | ⬜ |

### 10.23 The loading card (D95, the beta's F3, item 5 of the 9 Dec plan) and the main menu's hover labels in Patrick Hand (D107) (Iteration 79, 12 Dec 2026)

The fifth item of the plan agreed on 9 Dec (`NextUpdate.md` 0.0000000), from the beta's F3: from the town into a level, the game started straight after the fade. Moves into a level and back to the town now pass a loading card on the dark fade: the place's name hand-written in Permanent Marker on a torn paper strip, a pencil line that fills under it (at least 2 s), then "Ketik untuk mula / Tap to start"; the level's 3-2-1 starts after the tap. The developer chose tap to start, the moves, the name only and the plain dark screen, then asked for the paper alone, cards for Play into the town and the tutorial, a pencil line instead of the "too generic" bar, and (D107, outside the plan) the main menu's hover labels in a pencil-like font, smaller, with none on Play. Accepted on 12 Dec ("Looks good"). Details: `DEVELOPMENT_LOG.md` Iteration 79.

| # | Where | Currently says | Change | Source | Status |
|---|---|---|---|---|---|
| U201 | Chapter 3 **Figure 3.3** (flowchart) and **Table 3.2** (storyboard), and Chapter 4 §4.3.1 where the scenes are listed | a choice in the town (or the tutorial's door) leads straight to the level | Add a **Loading card** step between them: the place's name on paper, a pencil line, "Tap to start"; the 3-2-1 after the tap. Also before the town (Play), before the tutorial, and back to the town. If Table 3.2 is not changed, describe it as a Chapter 4 design change | D95 | ⬜ |
| U202 | Chapter 4 figures of the scenes (§4.3.1) | — | A new figure of the loading card: `Screenshot/D95_LoadingCard_PaperOnly_Town_Play.png` for now; **retake** once the developer's pencil scribble is in (for the line use `Screenshot/D95_LoadingCard_PencilLine_Grain_Play.png`; the paper-only shots still show the old bar), in Malay | D95 | ⬜ |
| U203 | Chapter 4 where scene changes are described (the fade, §4.3), and wherever Play → the town's camera flight is described (D69) | scene changes fade out and in; the camera flies from the menu to the town | Moves into a level and back to the town hold a loading card on the dark fade until the player taps (at least 2 s); Play → the town now **cuts** behind the card (the town's Back still flies) | D95 | ⬜ |
| U204 | Chapter 4 §4.3.1, the main menu (Figure 4.6 and its text; with U186 if the Play button's hover label is described) | icon buttons show their name on a kraft card in capitals; Play shows "PLAY" on hover | The hover labels are in **Patrick Hand**, in normal case, on cards as wide as their word; **Play has no hover label**. Retake any figure that shows a hover label | D107 | ⬜ |
| U205 | Chapter 4 §4.2.2 software / the fonts in the asset list (§4.4), and the credits if listed | fonts: Archivo, Saira Stencil One, Permanent Marker | Add **Patrick Hand** (Patrick Wagesreiter, Google Fonts, SIL Open Font License 1.1), used in the main menu's hover labels (and, after item 6, D96, in the body text). The game's credits name it (12 Dec) | D107 | ⬜ |
| U206 | Chapter 4 §4.4, the AI tools and AI-generated assets (with U196, ElevenLabs) | — | The two images made by the developer with **Nano Banana 3 in Google Flow** (AI image generation), the only two so far: the loading card's pencil scribble (D95; converted in Unity, its grain kept) and the torn paper behind the bin names and the town's chips (D92, with U177). Name both, with the tool, wherever the report lists AI-generated assets; the software table: U221 | D95, D92 | ⬜ |
| U207 | Chapter 4 §4.5, the ARCS mapping table | — | The loading card under **Confidence (C3, personal control)**: the player starts the level with a tap when ready; a little **Attention (A2)**: the place's name on paper | D95 | ⬜ |
| U208 | Chapter 4 §4.6.2 *Defects Found and Fixed* (with U199) | — | Defect 64: a tap on the loading card did nothing (the fade layer's CanvasGroup was not interactable); fixed in the build tool and guarded by a content check; retested in Play. Automated tests (not in the report since v16.2): 430 | D95 | ⬜ |

### 10.24 Body text in Patrick Hand (D96, item 6 of the 9 Dec plan; Iteration 80, 13 Dec 2026)

The sixth item of the plan agreed on 9 Dec (`NextUpdate.md` 0.0000000): Archivo Medium and Bold, a plain font the developer counts as an AI tell, are gone from the game's text. Every text that was in them (121 texts and the nickname field, on every screen) is now **Patrick Hand**, 15 % bigger with tighter lines, bold text drawn bold; the credits' headings are **Permanent Marker**; the Results' mistake rows read "item: bin" (Patrick Hand has no arrow); the clock, score and Results total have even-width digits. Unchanged: the button labels (Archivo ExtraBold capitals) and the titles (Saira Stencil One on cardboard). The developer chose the size, the drawn bold and the colon (13 Dec) and accepted the look ("Looks good").

| # | Where | Currently says | Change | Source | Status |
|---|---|---|---|---|---|
| U209 | Chapter 4 §4.2.4 (the UI design, direction V) and §4.4 where the interface's fonts are described | titles in Saira Stencil One, the text in Archivo (Medium, Bold), button labels in Archivo ExtraBold | The text is in **Patrick Hand** (a hand-written font; bold text drawn thicker), the credits' headings in **Permanent Marker**; Archivo ExtraBold only on the button labels; titles unchanged. The reason: a plain sans-serif body font looked AI-made (the 9 Dec look check) | D96 | ⬜ |
| U210 | Chapter 4 §4.2.2 software / the fonts in the asset list (§4.4), with U205 | Patrick Hand in the main menu's hover labels (U205) | Patrick Hand is now the game's **text font** everywhere except the button labels and titles (U205 said "after item 6"); Archivo is kept for the button labels only | D96 | ⬜ |
| U211 | Chapter 4 figures with text on screen (§4.3.1 menus, §4.3.2 gameplay and HUD, the Results, the Recycling Guide, Settings, Achievements, the Leaderboard, the credits) | screenshots taken with Archivo text | **Retake** every figure that shows body text, in Malay. Taken on 13 Dec: `Screenshot/D96_HUD_PatrickHand_Play.png`, `D96_Credits_PatrickHand_Play.png`, `D96_Achievements_PatrickHand_Play.png`, `D96_RecyclingGuide_PatrickHand_Play.png` (English), `D96_Settings_Malay_Play.png`, `D96_Leaderboard_Malay_Play.png`, `D96_Achievements_Malay_Play.png` (Malay; the last two before the small layout fix, see U213) | D96 | ⬜ |
| U212 | Chapter 4 where the Results' collection report is described (D89, with §10.9's rows) and any figure of it | each mistake listed as "item → bin" | Each mistake reads **"item: bin"** (the bin's name in its colour), e.g. "Tin sardin: Plastik & Logam" | D96 | ⬜ |
| U213 | Chapter 4 §4.6.2 *Defects Found and Fixed* (with U208) | — | Defect 65: bold text was drawn in Archivo Bold, not Patrick Hand (a fallback font took over bold letters); fixed by removing the fallback, guarded by a content check, retested in Play. Defect 66: after the swap, the HUD's setting name slid under the Level chip and the Achievements and Leaderboard lines under their titles touched their neighbours; three labels moved, one back to its old size; retested in Play. Automated tests (not in the report since v16.2): 431 | D96 | ⬜ |
| U214 | Chapter 3 Table 3.5 / §3.2.2 and Chapter 4 §4.2.2, wherever Claude Code with Funplay Unity MCP is disclosed as a development aid (with U15) | Claude Code with the Funplay Unity MCP | If the report lists the tools used to drive Unity: from 13 Dec 2026 also **Unity's command-line tool (Unity CLI 1.3.0) with the Unity Pipeline package 1.1.0** (Unity Technologies) and its MCP server, used beside Funplay for checks such as recompiling and running the tests. A development tool, not part of the game; leave it out if the report names only Funplay | 13 Dec 2026 (outside the decisions) | ⬜ |

### 10.25 Icon buttons and the hand-drawn icon set (D97, item 7 of the 9 Dec plan; Iteration 81, 13 Dec 2026)

The seventh item of the plan agreed on 9 Dec (`NextUpdate.md` 0.0000000): the buttons on the pause card, its settings, the Results card, Settings and How to Play show a hand-drawn icon beside one short word, one width per card; the main menu's How to Play is the "?" alone with a hover label; the 20 icons were cut from one sheet the developer made with **Nano Banana 3** in Google Flow (the third image made with it). After the first look check, every button word is in **Permanent Marker** as written (not Archivo ExtraBold capitals), and the town chips' stars sit on the paper in dark gold without the ink pill. A look change with no ARCS claim; not a mechanic.

| # | Where | Currently says | Change | Source | Status |
|---|---|---|---|---|---|
| U215 | Chapter 4 §4.2.4 (the UI design, direction V) and §4.3 (the screens: pause, Results, Settings, How to Play, main menu) | buttons with a word only, in capitals | Buttons have a **hand-drawn icon beside one short word**: the pause card (Resume, Restart "Ulang", Settings, End "Tamat"), its settings' Back, the Results row (Menu, Retry "Ulang", Next "Lanjut" / Finish / Town "Bandar"; Challenge: Again "Lagi"), Settings (Reset progress "Kemajuan / Progress", Clear leaderboard "Skor / Scores") and How to Play ("Tutorial"); the buttons of one card share one width; the main menu's How to Play is the "?" alone with its name in a hover label; each word is a light tint of its button's colour (dark kraft on kraft). Not changed: the language buttons, the Yes / Cancel buttons, the boxes, the title plates | D97; Iteration 81 | ⬜ |
| U216 | Chapter 4 §4.2.4 and §4.4 where the fonts are described (with U209) | button labels in Archivo ExtraBold | Button labels in **Permanent Marker**, as written (a capital first letter), like the logo, the bin names and the loading card; Archivo is no longer used for any text; titles stay in Saira Stencil One | D97 (the developer: "can we replace it with a hand-drawn font?"); Iteration 81 | ⬜ |
| U217 | Chapter 4 §4.2.2 / §4.4, the AI tools and the asset list (with U206) | two images made with Nano Banana 3 (the bins' paper, D92; the loading card's pencil stroke, D95) | **Three:** add the icon sheet (20 hand-drawn icons in black marker, made by the developer in Google Flow from a prompt, cut into the game's 20 icons by a script, coloured in the game). A figure of the sheet beside the icons would show the process (figure checklist). **The developer adds it**; the software table: U221 | D97; `ASSET_TRACKER.md` 2D-44 (the prompt) | ⬜ |
| U218 | Chapter 4 where the walkable town's name chips are described or shown (with §10.19–§10.20) | a finished place's stars (and Challenge's trophy and best score) on an ink pill | The stars and the trophy are **dark gold straight on the paper** (an empty star in faint ink), the best score in ink; no ink pill | D97 (the developer: "remove the black ui, it doesn't look nice"); Iteration 81 | ⬜ |
| U219 | Chapter 4 figures with buttons (§4.3.1 menus and Settings, §4.3.2 pause and Results, How to Play, the town chips) | screenshots with the older buttons | **Retake** in Malay (the game's default); English shots taken by Claude on 13 Dec are `Screenshot/D97_*.png` (figure checklist in `DEVELOPMENT_LOG.md`) | D97 | ⬜ |
| U220 | Chapter 4 §4.6.2 *Defects Found and Fixed* (with U213), only if the report lists them | — | Defect 67: after a prefab was saved again, the icons moved behind their words (an object added to a prefab copy has no fixed place); fixed by keeping the icon last and reversing the row's order, guarded by a content check, retested in Play. Edit Mode tests 432 (if a count is given anywhere) | D97; `DEVELOPMENT_LOG.md` §A10 | ⬜ |

### 10.26 Nano Banana 3 in the software table (16 Dec 2026, for D92, D95, D97 and D108)

Recorded at the developer's request on 16 Dec 2026, while preparing D108 (the crumpled cardboard UI): "do we need to add that we used Nano banana for the report software requirement?" The asset rows U177, U206 and U217 name Nano Banana 3 for the asset list, but none names the software table. Chapter 4 stays frozen at v0.8.1 (the developer, 14 Dec 2026), and v0.8.1 has no Nano Banana image (the first is the bins' paper, D92, 10 Dec), so the current draft is still accurate; this row is for the pass that brings the report up to the final game.

| # | Where | Currently says | Change | Source | Status |
|---|---|---|---|---|---|
| U221 | Chapter 3 **Table 3.7 Software Requirements** and Chapter 4 §4.2.2 where it repeats the software list; the references (with U106i). Goes with U206 and U217 (the asset list) and U196 (ElevenLabs, in the same table) | no AI image tool (U26: not chosen at the time, so not listed) | **Only once the report covers a version after v0.8.1:** add **Nano Banana 3** (Google, used in Google Flow) for generating the 2D interface art: the torn paper behind the bin names and the town chips (D92), the loading card's pencil stroke (D95), the 20 hand-drawn icons (D97) and, once built, the crumpled cardboard boxes, cards, chips, plates and paper (D108). Unlike the Gemini hair reference (U166, not disclosed), these pictures are in the game itself. If the faculty wants AI tools referenced: Google. (2026). *Nano Banana 3* [AI image generation model]. Google Flow, with the address used | D92, D95, D97, D108; the developer, 16 Dec 2026 ("Add the row") | ⬜ (the developer) |

### 10.27 The crumpled cardboard buttons (D108 part 1, outside the 9 Dec plan; Iteration 82, 16 Dec 2026)

The developer's call of 13 Dec, built for the buttons on 16 Dec: every button and tick box shows **crumpled cardboard** instead of the drawn box with its dashed cut line, one picture per button size, cut from one sheet the developer made with **Nano Banana 3** in Google Flow over a layout guide (the fourth image made with it), grey and tinted in the game (green, blue, red, kraft as before). The cards, chips, title plates, paper and sliders follow when their pictures are made (further rows then). A look change with no ARCS claim; not a mechanic. Like U221, these rows apply only to a report that covers a version after v0.8.1 (Chapter 4 is frozen at v0.8.1).

| # | Where | Currently says | Change | Source | Status |
|---|---|---|---|---|---|
| U222 | Chapter 4 §4.2.4 (the UI design, direction V) and §4.3 where the buttons are described (with U215) | kraft-cardboard boxes with dashed cut lines, buttons green / blue / red / kraft by meaning | The buttons and tick boxes are **crumpled cardboard**, one picture per size (the same colours by meaning, no dashed cut line); the drawn boxes stay on the cards, chips and title plates until D108 is finished (update this row then) | D108; Iteration 82 | ⬜ |
| U223 | Chapter 4 §4.2.2 / §4.4, the AI tools and the asset list (with U206, U217, U221) | three images made with Nano Banana 3 (the paper, D92; the pencil stroke, D95; the icon sheet, D97) | **Four:** add the button sheet (13 crumpled cardboard buttons in light grey on magenta, made by the developer in Google Flow over a layout guide, with a first take as the look reference; cut by a script into one picture per button size and tinted in the game). A figure of the sheet, its guide and the cut buttons would show the process (figure checklist). **The developer adds it** | D108; `ASSET_TRACKER.md` 2D-45 | ⬜ |
| U224 | Chapter 4 figures with buttons (§4.3.1 menus and Settings, §4.3.2 pause and Results, How to Play, the town's spot card, the HUD) (with U219) | screenshots with the drawn buttons | **Retake** in Malay once D108 is finished (one retake can serve U219 too); English shots taken by Claude on 16 Dec are `Screenshot/D108_Buttons_MainMenu_After.png` and `D108_Buttons_Settings_After.png` (figure checklist in `DEVELOPMENT_LOG.md`) | D108 | ⬜ |

### 10.28 The rest of the crumpled cardboard UI (D108 part 2, outside the 9 Dec plan; Iteration 83, 18 Dec 2026 — Antigravity)

Completed in **Antigravity** on 18 Dec 2026 after pushing checkpoint `5c31f78`: the remaining twelve **Nano Banana** images (sheets B–E and cards 1–8, images 5–16 made with Nano Banana) were generated over the layout guides, cut into 32 grey PNG sprites (`Cb_Chip_*`, `Cb_Plate_*`, `Cb_Paper_*`, `Cb_Card_*`), and wired across all 10 UI prefabs and 4 scenes via the extended `CrumpledCardboardTool` and new `CrumpledWidthPicker` (which picks fixed-width sprites for dynamic title plates, hover tooltips, and the town hint bar without stretching). Out-of-scope pieces (chalkboard skill check, sliders, dark tooltips, bin highlight, selected frame, bin pill) keep their existing look. A look change with no ARCS claim; not a mechanic. Like U221–U224, these rows apply only to a report pass covering post-v0.8.1 work (Chapter 4 is frozen at v0.8.1).

| # | Where | Currently says | Change | Source | Status |
|---|---|---|---|---|---|
| U225 | Chapter 4 §4.2.4 (the UI design, direction V) and §4.3 (supersedes the "drawn boxes stay on cards, chips and plates" caveat in U222) | buttons are crumpled cardboard; cards, chips, title plates and paper still use drawn D72 boxes with dashed cut lines | **All** in-scope UI surfaces — buttons, tick boxes, cards, panels, HUD chips, Results badges, list rows, title plates, main menu logo plate, hover tooltips, town hint bar and paper panels — now use **one-picture-per-size crumpled cardboard / crumpled paper** tinted in Unity (no dashed cut lines); dynamic-width plates, tooltips and the hint bar pick the smallest fixed-width sprite that fits their text (`CrumpledWidthPicker`). Chalkboard skill check, sliders and dark tooltips stay unchanged | D108 part 2; Iteration 83 (Antigravity) | ✅ v16.11 |
| U226 | Chapter 4 §4.2.2 / §4.4, AI tools and asset list (extends U206, U217, U221, U223) | four images made with Nano Banana 3 (paper D92, pencil stroke D95, icon sheet D97, button sheet D108 part 1) | **Sixteen images** in total (add the 12 D108 part 2 images: sheets B–E for chips/badges/rows/tooltips, title plates, crumpled paper and small cards, plus 8 individual big card images, cut into 32 sprites — 45 `Cb_*` sprites in total with sheet A). **The developer adds them to the report** | D108 part 2; `ASSET_TRACKER.md` 2D-46 (Antigravity) | ✅ v16.11 |
| U227 | Chapter 4 §4.3 / §4.4 figures (with U219, U224) | screenshots with drawn D72 cards, chips, plates and paper | **Retake** all affected Chapter 4 figures in Malay now that D108 is complete (one retake pass covers U219, U224 and U227); English Play screenshots captured by Antigravity on 18 Dec are `Screenshot/D108_Part2_MainMenu_Play.png`, `D108_Part2_RecyclingGuide_Play.png`, `D108_Part2_Achievements_Play.png`, `D108_Part2_Town_Play.png`, `D108_Part2_Gameplay_HUD_Play.png`, and `D108_Part2_Results_Play.png` | D108 part 2; Iteration 83 (Antigravity) | ✅ v16.11 |
| U228 | Chapter 4 §4.6.2 Defects Found and Fixed (if updated after v0.8.1) | defects 1–67 | Note defect 68 if post-v0.8.1 defects are added: `MainMenuCanvas/TitlePlate` enlarged 1.5× when swapping to a 1.5× `Cb_Plate_863x253` sprite while `ContentSizeFitter` remained set to `PreferredSize`; fixed by constraining the fitter and locking `863 × 253` | D108 part 2; Iteration 83 (Antigravity) | ✅ v16.11 |

### 10.29 Batch 1 UI scrapbook & visual polish (D109, outside the 9 Dec plan; Iteration 84, 18 Dec 2026 — Antigravity)

Completed in **Antigravity** on 18 Dec 2026: four UI polish improvements on top of D108's crumpled cardboard surfaces — un-stretched Recycling Guide category tabs (`CrumpledWidthPicker` on half-scale `Cb_Plate_*` sprites), dark sepia ink silhouettes of real item sprites on locked Recycling Guide cards and the locked Detail Popup, horizontal-only `CardboardFaceVariant` (`BaseMeshEffect`) breaking up repeated creases on Recycling Guide cards/tabs, Achievement rows, and Leaderboard rows, and cream masking tape pinning `FactPanel` and `MistakesPanel` plus dark ink outlines and hand-stuck tilts on `UI_ResultsPanel` stars (`ScrapbookPolishTool`). No new art assets needed (reuses D108 plates and D83 masking tape colour). A look change with no ARCS claim; not a mechanic. Like §10.27–10.28, these rows apply only to a report pass covering post-v0.8.1 work.

| # | Where | Currently says | Change | Source | Status |
|---|---|---|---|---|---|
| U229 | Chapter 4 §4.2.4 / §4.3.1 (Recycling Guide and Achievements / Leaderboard UI) | locked Recycling Guide cards show a generic `?` icon; repeated cardboard cards and rows use one uniform face; guide tabs use square cardboard | Locked Recycling Guide cards (and the locked Detail Popup) show a dark ink silhouette of the item's own sprite to hint what can be unlocked; Recycling Guide category tabs pick fixed-width crumpled plates without stretching; repeated cardboard cards and list rows vary horizontally (`CardboardFaceVariant`) so adjacent surfaces do not look clone-stamped | D109; Iteration 84 (Antigravity) | ✅ v16.11 |
| U230 | Chapter 4 §4.3.2 (Results & Collection Report UI, with U227) | crumpled paper fact and mistake panels sit plain on the Results card; flat gold stars | Cream masking tape strips pin the *Did you know?* (`FactPanel`) and *Your mistakes* (`MistakesPanel`) notes onto the cardboard matching the Main Menu logo; the three rating stars carry dark ink outlines and playful hand-stuck tilts. Retake Results, Recycling Guide, and Achievements figures in Malay (English Play shots: `Screenshot/D109_Batch1_RecyclingGuide_Play.png`, `D109_Batch1_GuideDetailLocked_Play.png`, `D109_Batch1_Achievements_Play.png`, `D109_Batch1_Results_Play.png`) | D109; Iteration 84 (Antigravity) | ✅ v16.11 |
| U231 | Chapter 4 §4.6.2 Defects Found and Fixed (if updated after v0.8.1, with U228) | defects 1–68 | Note defect 69 if post-v0.8.1 defects are added: vertical UV flips (`flipY`) in `CardboardFaceVariant` inverted the top-lit bottom cardboard bevel onto the top edge of alternate Recycling Guide cards; fixed by restricting variation to horizontal flips (`flipX`) only and locking that rule with a unit test | D109; Iteration 84 (Antigravity) | ✅ v16.11 |

### 10.30 Batch 2 tactile game feel & Freeze button cardboard integration (D110, outside the 9 Dec plan; Iteration 85, 18 Dec 2026 — Antigravity)

Completed in **Antigravity** on 18 Dec 2026: four tactile feedback animations (`TactileMotion`: velocity-based drag tilt, last-2-seconds urgent item shiver/pulse, grounded bin squash-and-stretch with colour-matched sparkle bursts on correct sorts, and a rubber-stamp slam reveal for the Collection Report, all respecting *Reduce animations*) plus upgrading the HUD Freeze button so its icy liquid fill integrates with D108's crumpled cardboard (`LiquidFill.shader` preserves the cardboard's wavy silhouette, dark ink border, creases, and bottom lip, adds a vertical frost gradient, smooth wave crest, and subtle ready sheen, paired with a frost-white outlined snowflake and a tight cardboard-shaped frost rim). No new texture files added. Like §10.27–10.29, these rows apply only to a report pass covering post-v0.8.1 work.

| # | Where | Currently says | Change | Source | Status |
|---|---|---|---|---|---|
| U232 | Chapter 4 §4.3.2 (Gameplay interaction & tactile feedback) | dragged items move upright at uniform scale; bins play a simple uniform bounce on correct sorts; expiring items signal only through the draining outline and warning sound | Dragging an item tilts its body smoothly with horizontal drag velocity while keeping its name label level; items in their final 2 s shiver subtly to draw peripheral attention; correct drops trigger a grounded squash-and-stretch gulp and a colour-matched sparkle burst above the bin; the Collection Report slams onto the Results screen like a rubber stamp. All motion cues are bypassed when *Reduce animations* is enabled | D110; Iteration 85 (Antigravity) | ✅ v16.11 |
| U233 | Chapter 4 §4.3.2 (Freeze power-up HUD button, with U227) | Freeze button uses a straight-edged `Px_FreezeTank` blue fill, dark ink snowflake, and soft rounded glow | Freeze button's icy fill hugs the wavy `Cb_Button_Square` cardboard silhouette while preserving its creases, ink border, and bottom lip through an updated `LiquidFill` shader (vertical frost gradient, smooth wave crest, subtle ready sheen), topped by a frost-white outlined snowflake and a tight cardboard-shaped frost rim. Retake Gameplay/Challenge HUD figures in Malay (English Play shots: `Screenshot/D110_Batch2_Gameplay_Play.png`, `D110_Batch2_ResultsStamp_Play.png`, `D110_Freeze_Ready_Play.png`, `D110_Freeze_Charging_Play.png`) | D110; Iteration 85 (Antigravity) | ✅ v16.11 |
| U234 | Chapter 4 §4.5 (ARCS Attention & Satisfaction, if updated) | visual feedback relies on bin popups/floats and outline colour | Note that tactile drag tilt, urgent shiver cues, grounded bin squash + colour-matched sparkles, and the rubber-stamp report reveal reinforce perceptual arousal (Attention) and immediate positive feedback (Satisfaction) without adding extra HUD clutter | D110; Iteration 85 (Antigravity) | ✅ v16.11 |

### 10.31 Stylised comic-ink 3D environment shading (D111, outside the 9 Dec plan; Iteration 86, 18 Dec 2026 — Antigravity)

Completed in **Antigravity** on 18 Dec 2026: unified the 3D diorama environments with the hand-crafted cardboard UI using an Illustrated Comic / Sketchbook Ink shader (`Diorama.shader`), import-time baked vertex ambient occlusion (`DioramaVertexAoPostprocessor`), a subtle vertical height gradient, and warm/cool URP Volume Split Toning with a light vignette — all at zero extra draw calls and zero extra render passes. Like §10.27–10.30, these rows apply only to a report pass covering post-v0.8.1 work.

| # | Where | Currently says | Change | Source | Status |
|---|---|---|---|---|---|
| U235 | Chapter 4 §4.2.4 / §4.4 (3D environment visual style & shading) | 3D dioramas use flat three-band toon shading with soft real-time shadows and thin uniform grey outlines | Describe the final stylised environment rendering: crisp cool-tinted cutout shadows filled with single-direction diagonal ink hatching, bold surface-tinted ink outlines, sunlit rim highlights, subtle sketchbook paper texture, a vertical height gradient, import-time baked vertex ambient occlusion on diorama geometry, and warm/cool URP Split Toning with a light vignette so the 3D scenes match the illustrated cardboard interface without extra runtime draw calls. Retake Main Menu, Walkable Town, and Level screenshots in Malay (English Play shots: `Screenshot/D111_ComicPlus_MainMenu_Play.png`, `D111_ComicPlus_Town_Play.png`, `D111_ComicPlus_Campus_Play.png`, `D111_Comic_Practice_Fixed_Play.png`) | D111; Iteration 86 (Antigravity) | ✅ v16.11 |
| U236 | Chapter 4 §4.5 (ARCS Attention & Confidence, if updated) | stylised visuals noted only for items, bins, and cardboard UI | Note that cohesive illustrated comic-ink shading across the 3D environments reinforces perceptual arousal (Attention) while keeping sunlit surfaces clean and readable so players can focus on sorting waste items without visual clutter (Confidence) | D111; Iteration 86 (Antigravity) | ✅ v16.11 |

### 10.32 Item names, sorting reasons, Malaysian SWCorp source check, and final UI & leaderboard refinements (D98 & D112; Iteration 87, 18 Dec 2026)

Covers item 8 of the post-beta plan (beta feedback F6) and the accompanying interface and leaderboard refinements. Written for a post-beta report pass describing the finished system.

| # | Where | Currently says | Change | Source | Status |
|---|---|---|---|---|---|
| U237 | Chapter 4 §4.3.2 (Play-field item labels & sorting feedback) | hover/tap shows a small item name label; bin feedback displays only "+10" or "Incorrect" while explanations appear only in the hint banner after repeated mistakes | Hovering, tapping, or dragging an item displays a larger, phone-readable dark-ink name label (held for 2.2 s on tap); dropping a tricky item into its correct bin or making a first wrong drop displays a brief one-line sorting reason directly beneath the bin feedback inside a high-contrast dark pill so players learn why an item belongs in its bin without stopping play | D98 (F6) | ✅ v16.11; replaced by U308 in v16.15 |
| U238 | Chapter 4 §4.2.2 / §4.3.1 (Recycling Guide content & Malaysian sorting accuracy) | Recycling Guide item descriptions state bin rules without citing national policy on look-alike items | Descriptions for the commonly questioned look-alike items (aluminium tray, plastic cutlery, styrofoam box, and paper coffee cup) include concise references to Malaysia's SWCorp / KPKT Separation at Source guidelines under the Solid Waste and Public Cleansing Management Act 2007 (Act 672) | D98 (F6) | ✅ v16.11 |
| U239 | Chapter 4 §4.2.2 / §4.3.2 / §4.4 (Results tally slip, hand-drawn stars & hearts, Town spot card, Challenge rules card & Nano Banana 3 asset count, extending U226) | sixteen Nano Banana 3 images; plain score lines on the Results card, plain text star count on the Town spot card, and Challenge rules printed below the HUD timer | **Nineteen Nano Banana 3 images** in total (adding the taped cream receipt tally slip for the two-column Results score breakdown, the matched comic-ink filled/empty star icons used on Results and the Walkable Town spot card, and the matching comic-ink filled/empty life hearts for Challenge mode). The Town spot card displays the level number alongside three visual stars, a taped paper status note, and a primary green action button; the HUD skill-check multiplier sits on a matching gold cardboard badge beside the score; Challenge mode presents its rules once in a pre-run cardboard pop-up (`OK` to start) rather than printing text below the timer during play | D112; `ASSET_TRACKER.md` 2D-47 | ✅ v16.11 |
| U240 | Chapter 4 §4.3.2 (Challenge leaderboard nickname entry) | nickname prompt opens after finishing Level 3 and once on a player's first Challenge run | Nickname entry is requested exclusively at the end of qualifying Challenge runs (positive score able to enter the local top 10, pre-filled with the last saved nickname), allowing returning players to confirm in one tap while letting different players on a shared device enter separate names without overwriting one another's leaderboard rows | D112 | ✅ v16.11 |

### 10.33 Audio suite, per-level soundtracks, visual score feedback, and credits (D99; Iteration 88, 18 Dec 2026)

Covers item 9 of the post-beta plan. Written for a post-beta report pass describing the finished system in examiner-ready prose.

| # | Where | Currently says | Change | Source | Status |
|---|---|---|---|---|---|
| U241 | Chapter 4 §4.2.2 / §4.4 (Audio assets & AI-generated media table, replacing Kenney SFX and MintoDog loops) | 30 CC0 sound effects by Kenney, 3 CC0 music loops by MintoDog, and 1 ElevenLabs skill-check warning sound | All gameplay, UI, and footstep sound effects (34 clips including the skill-check warning cue), the daytime Walkable Town ambient soundscape, and 5 distinct instrumental background soundtracks — one each for the Main Menu/Town, Level 1 (Campus), Level 2 (Kitchen), Level 3 (Gotong-Royong), and Challenge Mode — are generated with **ElevenLabs** and loudness-normalized for balanced playback alongside gameplay audio. Remove Kenney and MintoDog from the active asset list and credits table | D99; `ASSET_TRACKER.md` AU-09–AU-11 | ✅ v16.11 |
| U242 | Chapter 4 §4.3.2 (Audio playback behaviour & responsive feedback) | one gameplay loop plays continuously across levels and menus | Each gameplay level and Challenge Mode plays its own instrumental track beginning cleanly right after the `3-2-1-GO!` countdown ends; background music fades out during loading screens and the Sky Island tutorial (where wind ambience plays), smoothly low-pass muffles while the Pause menu is open so pause UI cues remain clear, and plays alongside soft footsteps and daytime neighbourhood ambience in the Walkable Town. Consecutive Skill Check hits rise in musical pitch, and correct sorts launch pooled star icons from the bin to the HUD score display | D99 | ✅ v16.11 |
| U243 | Chapter 4 §4.5 (ARCS Attention & Satisfaction, if updated) | audio noted only as basic feedback tones and a shared loop | Note that per-level instrumental music with gradual rhythmic build-up, rising Skill Check hit pitch, and flying score stars reinforce perceptual arousal (Attention) and immediate rewarding feedback (Satisfaction) | D99 | ✅ v16.11 |
| U244 | Chapter 4 §4.2.2 / §4.3.1 (In-game Credits screen) | credits list Kenney, MintoDog, and Archivo alongside Poly Haven and Sketchfab models | The in-game Credits panel attributes ElevenLabs (sound effects, town ambience, and music) and Nano Banana 3 (interface graphics) alongside the remaining 3D model and font attributions, and omits replaced placeholder packs | D99 | ✅ v16.11 |

### 10.34 Material differentiation for glass, clear plastic, and metal items, Malaysian print textures, and gameplay flow refinements (D100; Iteration 89, 19 Dec 2026)

Covers item 10 of the post-beta plan (beta feedback F4) and the accompanying interface and gameplay flow refinements. Written in examiner-ready final-state prose.

| # | Where | Currently says | Change | Source | Status |
|---|---|---|---|---|---|
| U245 | Chapter 4 §4.2.4 / §4.4 (3D waste item shading and material readability) | glass, clear plastic, and metal waste items share uniform cel shading without distinct surface cues | Waste item shaders differentiate the three commonly confused material groups at a glance: glass items render tinted glossy walls with crisp dark silhouette rims and bright reflection highlights, clear plastic containers and bottles render as lighter frosted translucent surfaces with squeeze ribs on PET bottles, and aluminium/tin items display diagonal metallic sheen bands and cool steel shadows; opaque bins and matte waste items keep clean cel shading while background environments use subtle ink hatching restricted to deep cast shadows | D100 (F4) | ✅ v16.11 |
| U246 | Chapter 4 §4.2.2 / §4.4 (Malaysian waste item models and printed textures) | paper items use generic placeholder graphics and bottle silhouettes look uniform | Printed paper items feature readable Malaysian-themed designs (*Warta Hijau* newspaper, *Hijau* eco magazine, and a *Laporan Kitar Semula* office memo), and key household items carry distinct real-world Malaysian silhouettes and labels (ribbed PET water bottle, crowned glass bottle, curved pump-dispenser *Syampu Herba* bottle, 325 ml ring-pull *Segar 100* drink can, flip-top *Cap Bintang* soy sauce bottle, moulded detergent jug handle, and clearly separated disposable fork and spoon) | D100 (F4) | ✅ v16.11 |
| U247 | Chapter 4 §4.3.2 (Walkable Town spot card, gameplay HUD, and Results flow) | town spot cards always prompt players to replay for more stars; the top HUD remains visible behind Results; level replays repeat one fixed fact | Completed Walkable Town spots that already hold all three stars prompt the player to replay for a higher score rather than more stars; the top HUD hides cleanly while the Results panel is displayed; active bin prompts and floating toasts pause out of view while the bin-emptying or bin-cleaning mini-game is open; streak callouts use high-contrast outlined gold lettering; and level replays cycle through recycling facts across levels while displaying mistake entries in a larger readable layout | D100 | ✅ v16.11 |

### 10.35 The painted environment style and the lighter town (D113, D114; Iterations 90–91, 22 Dec 2026)

Chapter 4 describes v0.8.1 and is frozen there. Use these rows only if it is brought up to the final version.

| # | Where | Currently says | Change | Source | Status |
|---|---|---|---|---|---|
| U248 | Chapter 4 §4.2.4 / §4.4 (the look of the 3D environments) | toon shading with ink outlines | The environments use a painted cartoon style: all shade is one blue-violet colour, shadows have a crisp painted edge, and sunlight is warm | D113 | ✅ v16.11 |
| U249 | Chapter 4 §4.4 and the asset list (the town) | shophouses in several colours with signs, striped awnings and red lanterns | The shophouse row has one cream wall colour with green shutters, without signs, awnings or lanterns; the coffee shop's board shows a menu picture drawn for the game | D114 | ✅ v16.11 |
| U250 | Screenshots of the main menu, the town, the sky island and Levels 1–3 | earlier look and camera positions | Retake from the final build; `Screenshot/D114_*.png` show the present look | D113, D114 | ✅ v16.11 |
| U251 | Chapter 4 (optimisation, if described) or Chapter 6 (limitations) | — | The main menu is drawn with about 0.64 million triangles instead of 1.53 million and the walkable town with about 0.79 million instead of 1.69 million, measured in the Unity Editor on a PC. These are triangle counts, not frame rates; for those see U256 and U296 | D114 | ⬜ |

### 10.36 How to Play, minor fixes, graphics quality (D115, D105; Iterations 92–93, 22 Dec 2026)

Chapter 4 describes v0.8.1 and is frozen there. Use these rows only if it is brought up to the final version.

| # | Where | Currently says | Change | Source | Status |
|---|---|---|---|---|---|
| U252 | Chapter 3 Table 3.1 / Chapter 4 (How to Play) | a separate screen with numbered steps and an item to try dragging | How to Play opens over the main menu's town and shows the four bins, two short notes and a button to the tutorial, where the player practises | D115 | ✅ v16.11 |
| U253 | Screenshots of How to Play, Settings, the main menu and Levels 1 and 3 | earlier look | Retake from the final build; `Screenshot/D115_*.png` and `D105_*.png` show the present look | D115, D105 | ✅ v16.11 |
| U254 | Chapter 4 §4.4 (asset list, the environments) | — | The coffee shop has roller-shuttered neighbours and a grumpy orange cat lying on its fridge (D122); the campus has flowering bushes of different heights | D115 | ✅ v16.11 |
| U255 | Chapter 4 (Settings) | language, sound, Reduce animations, Bin names | Settings also has a graphics quality (Low, Medium, High) and a choice of 30 or 60 frames per second; the game picks a starting level for the device | D105 | ✅ v16.11 |
| U256 | Chapter 4 (testing or optimisation) | — | On a laptop's built-in graphics chip (AMD Radeon Graphics) at 1920 × 1080, the main menu ran at 69 frames per second at High, 86 at Medium and 135 at Low; Level 3 averaged 168, 213 and 192. One laptop, a Windows development build. For Android see U296 | D105 | ✅ v16.11 |
| U257 | Chapter 6 (limitations) | — | The frame rate was measured on one laptop and one flagship phone, not on mid-range or cheap phones (updated 22 Dec, U298) | D105 | ⬜ |

### 10.37 The stray cat (D116; Iteration 94, 22 Dec 2026)

Chapter 4 describes v0.8.1 and is frozen there. Use these rows only if it is brought up to the final version.

| # | Where | Currently says | Change | Source | Status |
|---|---|---|---|---|---|
| U258 | Chapter 3 Table 3.2 / Chapter 4 (Level 2) | sorting, full and contaminated bins | In Level 2 a stray cat runs in twice and takes an item. Tapping him returns it; if he escapes, the item counts as missed. Added after the lecturer suggested obstacles during play | D116 | ✅ v16.11 |
| U259 | Chapter 4 (tutorial) and U128, U139, U140 | 16 steps | 17 steps: a lesson on the stray cat comes before the door | D116 | ✅ v16.11 |
| U260 | Chapter 4 (How to Play) and U252 | two short notes | three short notes, the third on the cat | D116 | ✅ v16.11 |
| U261 | Chapter 4 §4.4 (asset list) | — | The cat was modelled and animated (a trot and a gallop) in Blender with Claude's help. His two sounds were generated with ElevenLabs | D116 | ✅ v16.11 |
| U262 | Chapter 4 (Settings) and U255 | the game picks a starting level for the device | A flagship phone starts at High and 60 frames per second, other phones at Medium or Low and 30. The game decides from the memory size and the graphics chip's name | D105, D116 | ✅ v16.11 |
| U263 | Screenshots of Level 2, the tutorial and How to Play | without the cat | Retake from the final build; `Screenshot/D116_*.png` show the present look | D116 | ✅ v16.11 |

### 10.38 The tied bag (D117; Iteration 95, 22 Dec 2026)

As with §10.37: only if Chapter 4 is brought up to the final version.

| # | Where | Currently says | Change | Source | Status |
|---|---|---|---|---|---|
| U264 | Chapter 3 Table 3.2 / Chapter 4 (Level 1) | sorting only | In Level 1 a tied rubbish bag lands with three of the level's six items inside. Three taps open it | D117 | ✅ v16.11 |
| U265 | Chapter 4 (tutorial) and U259 | 17 steps | 18 steps: a lesson on the tied bag comes before the cat's | D117 | ✅ v16.11 |
| U266 | Chapter 4 (How to Play) and U260 | the third note is on the cat | The third note shows the bag and the cat | D117 | ✅ v16.11 |
| U267 | Chapter 4 §4.4 (asset list) | — | The bag was modelled in Blender with Claude's help. Its three sounds were generated with ElevenLabs | D117 | ✅ v16.11 |
| U268 | Screenshots of Level 1, the tutorial and How to Play | without the bag | Retake from the final build; `Screenshot/D117_*.png` show the present look | D117 | ✅ v16.11 |

### 10.39 Longer levels and a gentler Challenge (D118; Iteration 96, 22 Dec 2026)

As with §10.37: only if Chapter 4 is brought up to the final version. The beta testers of 4 Dec played the shorter levels, so Chapter 5 keeps the old numbers.

| # | Where | Currently says | Change | Source | Status |
|---|---|---|---|---|---|
| U269 | Chapter 3 Table 3.2 / Chapter 4 (levels) | the earlier items, times and speeds | 12 / 20 / 28 items; 90 / 120 / 160 s; items at once 1→2, 2→3, 2→4; an item stays 16→13, 14→11, 12→9 s. Each level starts slow and gets faster | D118 | ✅ v16.11 |
| U270 | Chapter 4 (Challenge) | 60 s, items start at 11 s, faster every 5 sorts | 90 s, items start at 13 s, 0.75 s less every 8 sorts | D118 | ✅ v16.11 |
| U271 | Chapter 4 (Level 2) and U258 | the cat comes twice; bins hold 4 | The cat comes three times; bins hold 6 | D118 | ✅ v16.11 |
| U272 | U264 (the tied bag) | three of the level's six items | Three of the level's twelve items | D118 | ✅ v16.11 |

### 10.40 The final rush (D119; Iteration 97, 22 Dec 2026)

| # | Where | Currently says | Change | Source | Status |
|---|---|---|---|---|---|
| U273 | Chapter 3 Table 3.2 / Chapter 4 (Level 3) | no rush | Level 3's last 8 items come fast, up to 5 at once, for double points | D119 | ✅ v16.11 |
| U274 | Chapter 4 (tutorial) and U265 | 18 steps | 19 steps: a lesson on the final rush comes before the door | D119 | ✅ v16.11 |
| U275 | Chapter 4 (How to Play) and U266 | three notes | Four notes; the fourth is the final rush | D119 | ✅ v16.11 |
| U276 | Chapter 4 §4.4 (asset list) | — | The final rush's whistle was generated with ElevenLabs | D119 | ✅ v16.11 |
| U277 | Screenshots of Levels 1 and 3, the tutorial and How to Play | without the rush | Retake from the final build; `Screenshot/D118_*.png` and `D119_*.png` show the present look | D118, D119 | ✅ v16.11 |

### 10.41 The careless passer-by and the obstacle mix (D120; Iteration 98, 22 Dec 2026)

As with §10.37: only if Chapter 4 is brought up to the final version.

| # | Where | Currently says | Change | Source | Status |
|---|---|---|---|---|---|
| U278 | Chapter 3 Table 3.2 / Chapter 4 (Level 3) | no passer-by; the final rush only (U273) | Level 3 has the tied bag, two visits of the cat and two of a careless passer-by who throws an item at the screen, then the final rush | D120 | ✅ v16.11 |
| U279 | Chapter 4 (Challenge) | no obstacles | One of the three obstacles comes at random, at first 15 s apart, later 6 s; a cat that escapes costs a heart | D120 | ✅ v16.11 |
| U280 | Chapter 4 (tutorial) and U274 | 19 steps | 20 steps: a lesson on the passer-by comes before the final rush | D120 | ✅ v16.11 |
| U281 | Chapter 4 (How to Play) and U275 | four notes | Five notes; the fourth is the passer-by | D120 | ✅ v16.11 |
| U282 | Chapter 4 §4.4 (asset list) | — | The passer-by: modelled, painted, rigged and animated for this project in Blender 5.2.5 (2,524 triangles) | D120 | ✅ v16.11 |
| U283 | Chapter 4 §4.4 (asset list) | — | Her three sounds were generated with ElevenLabs | D120 | ✅ v16.11 |
| U284 | Screenshots of Level 3, Challenge, the tutorial and How to Play | without the passer-by | Retake from the final build; `Screenshot/D120_*.png` show the present look | D120 | ✅ v16.11 |

### 10.42 The playable boy (D121; Iteration 99, 22 Dec 2026)

As with §10.37: only if Chapter 4 is brought up to the final version.

| # | Where | Currently says | Change | Source | Status |
|---|---|---|---|---|---|
| U285 | Chapter 4 (the player figure; U142, U161, U166) | the figure v3.2: a backpack, brown faceted hair, separate arms and legs swung in code | A boy with black hair, a plain dark green hoodie and plain brown trousers, rigged with bones, with three animations: jogging, standing, and hands in the pocket after 6.5 s without walking | D121 | ✅ v16.11 |
| U286 | Chapter 4 §4.4 (asset list) and Table 3.5 | the player figure as a placeholder | Modelled, painted, rigged and animated for this project in Blender 5.2.5 (5,132 triangles); no longer a placeholder | D121 | ✅ v16.11 |
| U287 | Chapter 6 limitations (U148) | "the player figure is still a placeholder" | Remove; the hair and clothes have no motion of their own | D121 | ⬜ |
| U288 | Defects (alpha testing) | up to defect 74 | Defect 75: the hair cut through the ears; defect 76: the sleeves stood apart from the shoulders; both fixed | D121 | ✅ left out in v16.12: not a bug (the developer) |
| U289 | Screenshots of the walkable town and the tutorial's sky island | the old figure | Retake from the final build; `Screenshot/D121_*.png` show the present look | D121 | ✅ v16.11 |

### 10.43 The town without the "!" and the cat on the fridge (D122; Iteration 100, 22 Dec 2026)

As with §10.37: only if Chapter 4 is brought up to the final version.

| # | Where | Currently says | Change | Source | Status |
|---|---|---|---|---|---|
| U290 | Chapter 4 §4.4.7 (the walkable town), Chapter 3 Scene 6, and U170, U171, U173 | a "!" marks the next spot | No "!". A dotted path leads to the next place to clean, and each open place has its name on a paper chip | D122 | ✅ v16.11 |
| U291 | Chapter 4 §4.4 (asset list) and U254 | — | The cat on the coffee shop's fridge was modelled and painted for this project in Blender 5.2.5 (9,295 triangles) | D122 | ✅ v16.11 |
| U292 | Chapter 4 (testing) | — | The automated check of the town's tap areas now expects one area for each place, its litter pile; 473 tests in all. Report v16.3 leaves automated tests out: use this only if they come back | D122 | ⬜ |
| U293 | Screenshots of the main menu and the walkable town | with the "!" or the earlier cat | Retake from the final build; `Screenshot/D122_*.png` show the present look | D122 | ✅ v16.11 |

### 10.44 Everything of 22 Dec 2026, by Chapter 4 topic (D105, D113–D123; Iterations 90–103)

A way in for whoever brings Chapter 4 from v0.8.1 to the final version. It adds nothing new: each line points to its rows above.
**Later rows win:** the tutorial has 20 steps (U280), How to Play five notes (U281), and the levels the numbers of U269–U272.

| Chapter 4 topic | What the final game has | Rows |
|---|---|---|
| Levels and difficulty | 12, 20 and 28 items in 90, 120 and 160 s; each level starts slow and gets faster. Challenge lasts 90 s and speeds up every 8 sorts | U269–U272 |
| Obstacles during play (the lecturer's suggestion) | Level 1: a tied rubbish bag. Level 2: a stray cat, three times. Level 3: the bag, the cat, a careless passer-by, then a final rush for double points. Challenge: one of the first three at random | U258, U264, U273, U278, U279 |
| Tutorial and How to Play | One lesson for each obstacle, 20 steps in all; How to Play is a screen over the town with the four bins, five short notes and a button to the tutorial | U252, U259, U260, U265, U266, U274, U275, U280, U281 |
| Characters | The playable boy, the passer-by and the stray cat, each modelled, painted, rigged and animated in Blender for this project; the cat on the fridge is a still model | U261, U282, U285–U287, U291 |
| Environments | The painted cartoon style, a plain row of cream shophouses, the detailed campus and kitchen, a town without the "!" | U248, U249, U254, U290 |
| Settings and performance | Graphics quality (Low, Medium, High) and 30 or 60 frames per second, chosen for the device at the first start. Measured on one laptop and on a Galaxy S25 | U251, U255–U257, U262, U296–U300 |
| Challenge's background | A plain slate blue cutting mat | U294, U295 |
| Black-box tests of the final version | V9-01 to V9-13 (`DEVELOPMENT_LOG.md` §A10); two are not done yet | U301 |
| Sounds made with ElevenLabs | The cat's two, the bag's three, the final rush's whistle, the passer-by's three | U261, U267, U276, U283 |
| Defects found and fixed | 71 to 77 (`DEVELOPMENT_LOG.md` §A10) | U288, U297 |
| Screenshots | Retake all of them from the final build | U250, U253, U263, U268, U277, U284, U289, U293 |

### 10.45 Challenge's background (D123; Iteration 101, 22 Dec 2026)

As with §10.37: only if Chapter 4 is brought up to the final version.

| # | Where | Currently says | Change | Source | Status |
|---|---|---|---|---|---|
| U294 | Chapter 4 (Challenge) and §4.4 (asset list) | a flat cream background | A plain slate blue cutting mat with faint lines, drawn for this project. It has no motion, so that the player can concentrate on the items; blue was chosen because green items were hard to see on green | D123 | ✅ v16.11 |
| U295 | Screenshots of Challenge | the cream background | Retake from the final build; `Screenshot/D123_Challenge_Mat_Play.png` shows the present look | D123 | ✅ v16.11 |

### 10.46 Performance on an Android phone (D105; Iteration 102, 22 Dec 2026)

As with §10.37: only if Chapter 4 is brought up to the final version.

| # | Where | Currently says | Change | Source | Status |
|---|---|---|---|---|---|
| U296 | Chapter 4 (testing or optimisation) | — | On a Samsung Galaxy S25 without a frame limit, the main menu and the town ran at the screen's maximum of about 120 frames per second at every graphics level. At High and 60 frames per second, Level 3 had 2 to 3 late frames in 300 and Level 2 had 1 in 300 (a late frame took longer than 25 ms). One phone, a development build, 5 seconds a measurement | D105 | ✅ v16.11 |
| U297 | Chapter 4 (defects) | up to defect 76 (U288) | Defect 77: Level 3 stuttered on the phone at High (46 of 249 frames late). Changing one setting at a time showed that the redraw of the 3D background caused it. Phones now draw it at 1080 lines, the height of the phone's screen, instead of 1440 | D105 | ✅ v16.11 |
| U298 | Chapter 6 (limitations) and U257 | — | Performance was measured on one laptop and one flagship phone; mid-range and cheap phones were not measured | D105 | ⬜ |
| U299 | Chapter 4 (Settings) and U255 | — | High on a phone draws the level backgrounds at Medium's size; the rest of the picture is at High | D105 | ✅ v16.11 |
| U300 | Chapter 4 (testing or optimisation) and U256 | — | The level backgrounds are drawn no larger than the screen. On a laptop's built-in graphics chip at High and 1920 × 1080, the slowest 5 % of Level 3's frames went from 27.0 to 8.8 milliseconds; on its RTX 2050 graphics card, from 6.9 to 3.5. U256's figures for Level 3 at High are from before this change: use 232 frames per second for the built-in chip | D105 | ✅ v16.11 |

### 10.47 The final version v0.9, and what Chapters 5 and 6 need (22 Dec 2026)

**Which chapter uses what:** `DEVELOPMENT_LOG.md`, the table at the top. In short: Chapter 4 describes the finished game; Chapter 5 only what the testers answered on 4 Dec 2026; Chapter 6 the conclusion, limits and recommendations. Version numbers, dates of builds, decision codes and AI chat tools stay out of the report's text (the report folder's `REPORT_HANDOFF.md`).

| # | Where | Currently says | Change | Source | Status |
|---|---|---|---|---|---|
| U301 | Chapter 4 alpha testing | — | Black-box tests for the obstacles, the level pace, the Graphics settings and both builds: V9-01 to V9-11 passed. V9-12 (sounds) and V9-13 (a full play by hand) must be done before they are reported | §A10 | ⬜ |
| U302 | Chapter 5, introduction and discussion | — | The participants played the version of 4 Dec 2026. Do not write that they tried the obstacles, the longer levels, the new character, the new look or the Graphics settings | §A11, §B4 | ⬜ |
| U303 | Chapter 5, tables | — | Fill from the questionnaire's export only: §B1–§B3 are still empty | §B1–§B3 | ⬜ |
| U304 | Chapter 6 §6.1 (the developer's draft) | "Version 0.8.1", "a tutorial of 16 short lessons" | If Chapter 4 is brought up to the final version: no version number, 20 short lessons, and the obstacles in one sentence. If Chapter 4 stays as it is, keep the draft's numbers | D116–D120 | ⬜ |
| U305 | Chapter 6 §6.2 | — | New limitation: the improvements made after the beta (obstacles, longer levels, the seven fixes from the testers' comments) were not evaluated by players | §C2 | ⬜ |
| U306 | Chapter 6 §6.2.5 Pace of Play | the timers only | Add that some obstacles need a quick tap and cannot be turned off | §C2 | ⬜ |
| U307 | Chapter 6 §6.3 | — | Recommend evaluating the final version, measuring it on mid-range and cheap phones, and an easier setting | §C3 | ⬜ |

**Citations.** The sample report has none in Chapters 4 and 6 and one in Chapter 5. Cite in Chapter 5 where a published method or an earlier study is named. The Chapter 6 draft already cites a few sources from Chapters 1 to 3; it may keep them.

### 10.48 The Recycling Guide's sources corrected (v0.9.1, Iteration 104, 22 Dec 2026)

| # | Where | Currently says | Change | Source | Status |
|---|---|---|---|---|---|
| U308 | 4.3.1, 4.5.2 and storyboard Scene 16 (replaces U238) | the guide's cards carry SWCorp / KPKT Act 672 notes | No SWCorp or KPKT document says how to sort the four items: the cards give a short reason based on Teh (2020) and Zero Waste Malaysia (2023) | Iteration 104 | ✅ v16.15 |
| U309 | Appendix D, Table D.1 | hints that differ from the game for all 36 items | The column holds the text of the game's Recycling Guide cards, word for word, in both languages; rows 14 and 32 also cite Zero Waste Malaysia. If a card's text changes in the game, change it here too | Iteration 104 | ✅ v16.15 |
| U310 | References | — | New entry: Zero Waste Malaysia. (2023). *Trashpedia*. https://trashpedia.zerowastemalaysia.org/ | Iteration 104 | ✅ v16.15 |

### 10.49 A tougher cat and passer-by, and the ending (D124; Iteration 105, 23 Dec 2026)

| # | Where | Currently says | Change | Source | Status |
|---|---|---|---|---|---|
| U311 | 3.2.2, the level rules, storyboard Scene 10, 4.3 (characters) | the cat runs in | He runs in or drops from above | D124 | ✅ v16.18 |
| U312 | 3.2.2, the level rules, storyboard Scene 11, the passer-by's test case | she throws one item | Three items in Level 3 | D124 | ✅ v16.18 |
| U313 | Storyboard Scene 13, 4.3 (Results) | Level 3 ends on the results | A last card says that all levels are complete and leads to Challenge | D124 | ✅ v16.18 |
| U314 | The whole report | wording found in the audit of 22–23 Dec | Citations say only what each paper found, plain storyboard text, authors active, no wording about when consent was given (the developer's decision) | Audit | ✅ v16.18 |
| U315 | Table 4.8 (defects) and a figure | — | Optional: defect 78 (the gliding cat) is a real bug and may be added; `Screenshot/D124_EndingCard_Play.png` can be a figure | §A10 | ⬜ |

### 10.50 Four waste items that look used (D125; Iteration 106, 23 Dec 2026)

| # | Where | Currently says | Change | Source | Status |
|---|---|---|---|---|---|
| U316 | 4.3 (3D items) and any figure that shows the diaper, the used tissue, the toilet roll tube or the drink can (Recycling Guide, Level play) | the old models | Retake the figure; the four are crumpled, open or squeezed, like real waste. `Screenshot/D125_UsedItems_BeforeAfter.png` can be a figure. The other 29 were reshaped the same day (§10.51), so the figures were retaken once | D125 | ✅ v16.19 |
| U317 | The item tables | the item names | Only if the developer renames items: the same names in the tables | The developer's question, 23 Dec | ✅ v16.19 |

### 10.51 The other waste items and the new names (D125 part 2; Iteration 107, 23 Dec 2026)

| # | Where | Currently says | Change | Source | Status |
|---|---|---|---|---|---|
| U318 | Table D.1 | seven old item names | Clean foil tray, Empty toilet roll, Clean food container, Fruit tray, Juice bottle, Used diaper, Plastic spoon and fork (Coffee jar already matched) | D125 | ✅ v16.19 |
| U319 | 4.2.1 | nothing on the used look | Most items look used rather than new, with three examples; food packages carry Malay words | D125 | ✅ v16.19 |
| U320 | 4.4.4, the table of obstacles | the passer-by throws one item | Three items in Level 3 and two in Challenge (missed in v16.18) | D124 | ✅ v16.19 |
| U321 | Figures 4.1, 4.2, 4.8 (a, e), 4.10 (d), 4.11, 4.12, 4.13 (a), 4.15 (a–c), 4.16 (b–d), 4.17, 4.18 (b) | the old items | Retaken; sources in `Screenshot/Report_v16_19/` (4.8 (a) is the same picture as `Fig_4-02a_Paper.png`) | D125 | ✅ v16.19 |
| U322 | Figures 4.8 (b), 4.15 (d), 4.18 (a) | achievements that cannot be unlocked together; a clock that does not fit the score; 1:00 behind the rules card | Retaken from real play; the clock now says 1:30, as the text does | Check of 23 Dec | ✅ v16.19 |
| U323 | Storyboard Scenes 4 and 9 | a door icon on Go inside; a title "Skill check!" | Neither is in the game: both removed | Check of 23 Dec | ✅ v16.19 |
| U324 | Tables 3.5 and 4.1 | the tied bag only in Level 1, three items | Level 1, Level 3 and Challenge, two or three items | D117, D120 | ✅ v16.19 |

### 10.52 The developer's own voice (v0.9.2, Iteration 108, 23 Dec 2026)

Wording only: no fact, number, citation, figure or table value changed. The v0.9.2 builds need no change, since the report names no version numbers. Rules for later text: the topic comes first and the source last ("…, according to Chin and Wahid (2020)"), or the author is the actor; no "it was found by", "seems to be", "crucial" or "even though"; plain words.

| # | Where | Currently says | Change | Source | Status |
|---|---|---|---|---|---|
| U325 | Abstract to 4.5 and Table E.4 (67 sentences, most in Chapters 1 and 2) | Stiff or roundabout sentences, such as "DGBL implies the presence of an interactive component" | Direct ones, such as "It is interactive, which means that the learner gets involved" | The developer's own texts and corrections, 23 Dec | ✅ v16.20 |

### 10.53 The bench, the 12th achievement and the fixes (v0.9.3, D126, Iteration 109, 23 Dec 2026)

A small update: only what v0.9.3 made untrue, and two defects players could meet. The new air conditioners, flowers and litter are not mentioned, since they change nothing the report says. The flickering gate, the silent doors and the cut-off list stay in the project's log only.

| # | Where | Currently says | Change | Source | Status |
|---|---|---|---|---|---|
| U326 | Chapter 3 (scene overview, Pre-production, *Achievements*, summary), and the three tables that list the rewards (8 places) | Eleven achievements | Twelve | D126 | ✅ v16.21 |
| U327 | Table 3.4 | 11 rows | Row 12: Lazy Boy, "The player figure sits on the bench in the town for more than 5 seconds" | D126 | ✅ v16.21 |
| U328 | Figure 4.8 (b) | 11 achievements, the last one cut off | All 12, `Screenshot/D126_achievements_12.png` | D126 | ✅ v16.21 |
| U329 | 4.4.7 | Tapping the street or a name walks the player figure to that spot | One sentence added: "The bench can be tapped as well, and the player figure sits down on it." | D126 | ✅ v16.21 |
| U330 | Table 4.9 | 12 defects | 13: the invisible step at the recycling corner; 14: the tower that could be walked into | Defects 81, 82 | ✅ v16.21 |
| U331 | Table 3.5 (sound effects) | 43 sound effects | 44: the door sound, made with ElevenLabs like the others | D126 | ✅ v16.21 |

### 10.54 Seven passages in the developer's own words (23 Dec 2026)

The developer said these seven passages themself; only the grammar and misheard words were corrected. No fact about the game changed, except the sound count, which v16.21 had left at 43 in two tables. A list of 73 cuts (about 2,400 words) is waiting for their yes: `Cuts planned for v16.22.md` in the report folder.

| # | Where | Currently says | Change | Source | Status |
|---|---|---|---|---|---|
| U332 | 2.3, 2.4.4, 3.1, *Design Rationale*, 4.4.4, 4.5.1, 4.7 | Worded by the earlier drafts | The reasons in the developer's words: why ARCS, the three compared games, why the GDLC, the look, the obstacles, movement and sound, the hardest part | The developer, 23 Dec | ✅ v16.22 |
| U333 | The asset list in Chapter 3 and Table E (credits) | 43 sound effects | 44, as in Table 3.5 | U331 | ✅ v16.22 |
| U334 | Chapters 1 to 4 and Appendix E | Repeats, small numbers and button descriptions | 73 cuts | The developer: "don't be over too detailed" | ✅ v16.24, 60 of the 73 (§10.56) |

### 10.55 Recycle Game replaces Trash Invasion (23 Dec 2026)

The developer asked for a compared game that is less special than Recreo, and chose Recycle Game by Gnorb. Levels 1 and 2 were finished and Level 3 opened in its web version on 23 Dec 2026, by Claude and not by the developer, so the source line does not say "Student screenshot". Seen in play: calm, all items on screen at once, no countdown, a wrong item is thrown back without a reason (accuracy 86% after one wrong drop out of seven), time, accuracy, stars, score and world rank at the end, rank badges. From its page: adults and children, nine languages without Malay, web, Android and iOS.

| # | Where | Currently says | Change | Source | Status |
|---|---|---|---|---|---|
| U335 | 2.4, 2.4.3, 2.4.4, Table 2.3 with its note, the gap in 2.2, 2.6, the contents and the list of figures | Trash Invasion, a fast arcade game | Recycle Game, a calm drag-and-drop game that does not explain a mistake | The developer, 23 Dec | ✅ v16.23 |
| U336 | Figure 2.7 | Trash Invasion's main menu | Recycle Game's main menu, web version | Same | ✅ v16.23 |
| U337 | References | Different Way Games (n.d.) | Gnorb (2026) | Same | ✅ v16.23 |

The 73 cuts were tried on a copy: every reference stays cited, but 13 should not be made (A2, A3, A5, A8, A14, A16, A24, B2, B3, B5, B7, C6 and C8): four no longer match the text, and the others remove survey steps, measured frame rates, limits, the lecturer's suggestion, a test case's steps or the third of "three gaps". The other 60 save about 1,800 words.

### 10.56 Sixty cuts (23 Dec 2026)

The developer said yes to the 60 safe cuts (`Cuts planned for v16.22.md`; the 13 not made are named in §10.55). The text is about 1,800 words shorter and the report went from 129 to 127 pages. No reference, figure, table or test case was lost.

| # | Where | Currently says | Change | Source | Status |
|---|---|---|---|---|---|
| U338 | Chapters 1 to 4 and Table E.3 | Repeats, small numbers, button descriptions | 60 cuts, then small repairs after a check of every changed paragraph (Table 3.8, 4.3.4, 4.3.6, 4.4.5, 2.2) | The developer, 23 Dec | ✅ v16.24 |
| U339 | The contents lists | Page numbers of v16.23 | 84 page numbers moved | U338 | ✅ v16.24 |

### 10.57 The whole text in the developer's own voice (23 Dec 2026)

The developer still found essay wording that is not theirs, dictated the first paragraph of 2.4 and the Abstract, and asked for every paragraph to be written that way. Both passages are theirs with only the grammar and misheard words corrected. The other paragraphs of the Acknowledgement and Chapters 1 to 4 were reworded in the same voice. No fact, number, citation, figure or table changed. Tables, captions, the objectives, the declaration and the appendices keep their wording.

| # | Where | Currently says | Change | Source | Status |
|---|---|---|---|---|---|
| U340 | Abstract, first paragraph of 2.4 | Earlier drafts | The developer's dictated versions | The developer, 23 Dec | ✅ v16.25 |
| U341 | Acknowledgement, Chapters 1 to 4 (about 155 paragraphs) | Furthermore, whereas, in terms of, author names first | Plain words, point first, source last; 39 repairs after a check of every paragraph against the old text | The developer, 23 Dec | ✅ v16.25 |
| U342 | The contents lists | Page numbers of v16.24 | Moved to the new pages (124 pages) | U341 | ✅ v16.25 |
| U343 | Abstract | The developer's version, with some sentences joined and words swapped | Their own words put back; only grammar and misheard words corrected | The developer, 23 Dec | ✅ v16.26 |
| U344 | Acknowledgement, Chapters 1 to 4 (155 paragraphs) | v16.25 wording, still partly the assistant's | Rewritten again from the developer's own messages and dictation; their own sentences kept word for word; repeated habits thinned out; every paragraph fact-checked twice | The developer, 23 Dec | ✅ v16.27 |
| U345 | Everywhere, tables included | "rubbish bag" | "garbage bag" (the game's English text still says "rubbish") | The developer's word choice | ✅ v16.27 |
| U346 | 1.1 (new second paragraph), 1.6, Game Concept (two paragraphs), Level and Scoring Design, Design Rationale | The assistant's wording | The developer's five dictated answers: why people do not sort (Juliana et al., 2022; Ang et al., 2023), why Recreo was made, how the game is described, what grabs attention, why 10, 5 and 2 points | The developer, 23 Dec | ✅ v16.28 |
| U347 | References | None for Dead by Daylight | Behaviour Interactive (2016) added, since the skill check idea is from that game | The developer, 23 Dec | ✅ v16.28 |
| U348 | The contents lists | Page numbers of v16.27 | Moved to the new pages (125 pages) | U346 | ✅ v16.28 |
| U349 | 1.2 Problem Statement (all three problems) | The assistant's wording | Rebuilt from the developer's three spoken answers: people ignore posters and talks are passive learning (Razali et al., 2019), nobody tells people when they sort wrongly and the recyclers have to sort it again (Luo et al., 2019), and why knowing what adults think matters; two paragraphs became one, seven became six | The developer, 23 Dec | ✅ v16.30 |
| U350 | 1.2, second problem (two paragraphs) | v16.30 wording | The developer's own rewrite, with six fixes they approved (tub with stains, not a full bin; the game explains the mistake) | The developer, 23 Dec | ✅ v16.31 |
| U351 | Abstract, 1.1, Level and Scoring Design, Design Rationale, Table 3.8 (TC19) | "would follow", "would implement", "each waste", "the correct bin", "clean, polished, and", "End Game" | "followed", "implements", "each waste item", "which bin", "clean and polished, and", "End" (the button's real label) | Mistakes found in a full read | ✅ v16.31 |
| U352 | 1.5 Project Significance (three paragraphs) | The assistant's wording | The developer's three spoken answers: who the game helps, how teachers and recycling campaigns can use it, and how it helps the environment | The developer, 23 Dec | ✅ v16.32 |
| U353 | 4.2.1 Waste Items | The assistant's opening | The developer's three spoken answers: how the items were chosen, why they look used, and which were the hardest and easiest to make | The developer, 23 Dec | ✅ v16.33 |
| U354 | 4.3.2 Walkable Town (two new paragraphs) | Only how the town works | The developer's three spoken answers: why the town was made, why the spots turn clean, and why the assets are arranged less neatly | The developer, 23 Dec | ✅ v16.34 |
| U355 | 4.4.6 Challenge Mode (two new paragraphs) | Only how the mode works | The developer's three spoken answers: why the mode was added, why it opens after Level 3, and why three lives and 90 seconds | The developer, 23 Dec | ✅ v16.35 |
| U356 | Chapter 6, limitations (6.2.6 in `Chapter6_draft.md`) | Not there | The leaderboard should be global, but it only works on one device because there is no server | The developer, 23 Dec | 🟡 in the draft; Chapter 6 is finished after Chapter 5 |
| U357 | 4.5.3 Confidence (three new paragraphs) | Only the features | The developer's three spoken answers: what confidence means here, why a mistake does not end the game, and what was made easier or harder | The developer, 23 Dec | ✅ v16.36 |
| U358 | 4.4.6 Challenge Mode, "the developer did not want a run to go on indefinitely" | The clock starts at 90 seconds | In the game every first-try sort adds time, so a very good player can go on for a long time. Change the game (less extra time, or a limit) or soften the sentence | Bug check, Iteration 110 | ⬜ the developer decides |
| U359 | 4.6.2 (one new paragraph) | One example only | The developer's own bug reports for Defects 8, 9, 13 and 14, in their words. The five bugs of Iteration 110 stay out: found only by the test player and the code review (the developer, 23 Dec: "Don't include a bug that can only be found if an AI tested it"). The optimisation stays out too. v16.37 had them and is replaced | The developer, 23 Dec | ✅ v16.38 |

### 10.58 The hint card and the mistake pictures (24 Dec 2026, D128)

Found by reading v16.38. The new text must be in the developer's own words: ask, don't write it. The friends' comments are informal, not survey data.

| # | Where | Current text | Change | Source | Status |
|---|---|---|---|---|---|
| U360 | Chapter 3, the sorting mechanic (page 42) and Scene with the wrong drop (page 52) | Tricky items and a first mistake show a short reason above the bin | Above the bin there are only short words; the reason is on the hint card and in the Recycling Guide | D128 | ⬜ |
| U361 | Chapter 3, the guide in the storyboard and the comparison table (pages 42, 44, 54); 4.4 (page 93) | A hint card explains the rule and the bin glows green; in Challenge the guide shows at once | The game stops while the card is read; it shows the item, its right bin and one reason, once per item per level; Challenge only has the green glow | D128 | ⬜ |
| U362 | 4.4, the first mistake (page 91), the item reasons (page 86) and the pseudocode (pages 92 and 93) | "The first mistake shows a short reason above the bin." | Follow U360 and U361 | D128 | ⬜ |
| U363 | Collection Report (pages 57, 97, 98), TC57, and Table 4.6's "short sorting reasons" (pages 102, 124) | The mistakes are listed with their right bins | Each mistake has the item's picture and the bin's picture, and the list scrolls | D128 | ⬜ |
| U364 | Figure 4.17 and every gameplay picture with the hint banner or a sentence above a bin | The old look | `Screenshot/D128_MistakePictures_Play.png`, `D128_HintCard_Play.png` | D128 | ⬜ |

### 10.59 The talk with Amy, part 1 (24 Dec 2026, D129)

The credits, the movements and the collar; the talk itself is in §10.60. The new text must be in the developer's own words: ask, don't write it.

| # | Where | Current text | Change | Source | Status |
|---|---|---|---|---|---|
| U365 | The asset list and the software table (Chapter 4) | No animation source | Add Mixamo by Adobe (mixamo.com): 14 talking movements, free for video games, adapted in Blender. Four more are our own, made in Blender (listening, binning the can, the slow clap, the annoyed look) | D129 | ⬜ |
| U366 | The credits picture and its description | Sections without Animation | Retake: a new section, Animation, names Mixamo by Adobe | D129 | ⬜ |
| U367 | Pictures of the passer-by (model, Level 3, How to Play) and the defects table | The collar is a blurry band | Retake; Defect 90 was seen by the developer, so it may go in the table | D129 | ⬜ |
| U368 | Chapter 4, the walkable town and characters | No talk; the passer-by has no name | Write after the talk is built: Amy, the movements, the faces | D129 | ↪ see §10.60 |

### 10.60 The talk with Amy (24 Dec 2026, D129)

The talk is in the game since Iteration 112. It was built after the beta, so Chapter 5 must not mention it as something the testers saw. The new text must be in the developer's own words: ask, don't write it.

| # | Where | Current text | Change | Source | Status |
|---|---|---|---|---|---|
| U369 | 4.3.2 Walkable Town | The town has the levels, Challenge and a bench | After Level 3 Amy waits there; the player asks why she litters and answers four excuses | D129 | ⬜ |
| U370 | The storyboard (Chapter 3 or its final version) | No talk | New rows: Amy, the talk's lines, the three replies, the bin scene (`DEVELOPMENT_LOG.md` §A7) | D129 | ⬜ |
| U371 | 4.5 ARCS, Attention (and one line each in Relevance, Confidence, Satisfaction) | The obstacles and the town | A question to answer, everyday excuses, a wrong reply that costs nothing, and she bins her own can | D129 | ⬜ |
| U372 | The characters in the asset design | "the careless passer-by", no name | Her name is Amy; 13 painted faces for her and 9 for the player | D129 | ⬜ |
| U373 | The test cases and the number of automated tests | Up to the mistake pictures; 483 or older | Four new cases (V9-33 to V9-36); 496 tests | D129 | ⬜ |
| U374 | New figure in 4.3.2 | None | `Screenshot/D129_Talk/All.jpg`, or two of its pictures (the replies, the bin scene) | D129 | ⬜ |
| U375 | Chapter 6, limitations and future work | Nothing on the talk | Not tested by players; no voices; more talks as future work | D129 | ⬜ |
| U376 | Asset list & AI tools (`[Antigravity]`, 25 Dec 2026) | Slow clap silent (`AudioConfig.clap` empty) | Add ElevenLabs slow-clap sound effect (`SFX_Clap.mp3`, `ASSET_TRACKER.md` AU-17, already covered by ElevenLabs credit in Credits) | D129 | ⬜ |
