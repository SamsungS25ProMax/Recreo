# Recreo Report Overhaul Checklist

Your supervisor approved a **full overhaul of Chapters 1–3** on 11 October 2026, due **within a week**.
Chapters 1–3 should now describe the **final design** (not the original proposal), so this file lists, chapter
by chapter, everything the rewritten report must say. Tick each row off as you write it.

Decision codes (D1–D23) and mechanic codes (M1–M5) are explained, with reasons and dates, in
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
| Prototype | — | **v1.2** (11 Oct 2026) already has everything in this table except the final art and sound, and the Web and Android builds. You can take screenshots from it to guide the new wireframes | D23 |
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
| E1 | Everywhere in Chapters 1 to 3 (incl. §1.4, §2.2, Table 2.1, §2.5.4, §3.2.1, Figure 3.2, §3.2.4, Table 3.7) | Target users are primary school children aged 7–9 (and 7–12 in Figure 3.2) | Target users are **people aged 18 and above**; beta testers are adults, mainly university students (D9) | ⬜ |
| E2 | §1.6 Summary, last sentence | "…the entire delivery of the environmental learning programme will be greatly alter" (sentence cut off, wrong verb form) | Complete the sentence, e.g. "…will be greatly enhanced." | ⬜ |
| E3 | §1.1, end of first paragraph | "…a crucial component of the learning process.." | Single full stop | ⬜ |
| E4 | Table 3.6, TC07 | Expected result: "The game returns to the menu or closes as expected" | One definite result: "Clicking Quit on the main menu closes the application" (Windows and Android; the Web version has no Quit button) | ⬜ |

---

## 3. Chapter 1: Introduction

| # | Where | Change | Source | Status |
|---|---|---|---|---|
| U29 | §1.1 Background | Reframe from schoolchildren and classrooms to adults and households. Keep the knowledge–practice gap and DGBL argument; it applies to adults too (your §2.1.3 already uses household studies such as Juliana et al., 2022) | D9 | ⬜ |
| U30 | §1.2 Problem statement | Rewrite the three problems for adults. They currently rely on "students". For example: (1) adults know recycling matters but still sort into the wrong bin, which contaminates recyclables (you already raise contamination); (2) little practical knowledge of the four-bin system and of look-alike items; (3) low motivation to keep recycling. Each needs a source about adults | D9, D10 | ⬜ |
| U31 | §1.3 Objectives | Keep three objectives. Suggested wording: "To design game elements for a 2D educational game on recycling"; "To develop a **multi-platform** 2D educational game focusing on recycling"; "To evaluate the effectiveness of the developed game in enhancing **users'** motivation to learn about recycling". "Motivation to learn" is exactly what RIMMS measures (U18), so the objective and the questionnaire match | D16, D17 | ⬜ |
| U17 | §1.4 Scope | Adults 18+ (D9); four Malaysian bins, hazardous waste excluded (U19, U20); **Windows, Web and Android**, with Apple devices reached only through the Web version (U32); Malay and English (U24); evaluation of motivation only with 30 adult participants | D9, D10, D13, D15–D17 | ⬜ |
| U32 | §1.4 Scope (platforms) | One or two sentences on why native Apple builds are excluded: they need a Mac, Xcode and a paid Apple Developer account. Apple users can still play in a browser | D16 | ⬜ |
| U33 | §1.5 Significance | Who benefits now: adult players, households, universities and campaigns such as SWCorp's, the environment. Drop "teachers" and "primary school" | D9 | ⬜ |
| U34 | §1.6 Summary | Rewrite to match, and fix E2 | — | ⬜ |

## 4. Chapter 2: Literature review

| # | Where | Change | Source | Status |
|---|---|---|---|---|
| U19 | §2.1.2, §2.3.1, §2.3.5, Table 2.1 "Input: Content", Figure 2.3 | Replace organic / inorganic / scheduled with the **four Malaysian recycling bins**, with a citation for the bins and colours (e.g. SWCorp separation-at-source guidance). **Remove every claim that organic / inorganic / scheduled is the Malaysian system.** The waste composition figures (food 30.6 %, plastics 21.9 %, paper 15.3 %) can stay | D10 | ⬜ |
| U20 | §2.1.2 / §2.1.3 scope wording | Hazardous items (batteries, e-waste, lamps, paint, pesticide) are **out of scope**: none of the four bins is correct for them. Name it as a limitation and future work | D15 | ⬜ |
| U35 | §2.2 Specific area | Replace the "2D suits 7-to-9-year-olds" argument with an adult one: short, low-load sessions that fit everyday devices (phone, browser, PC), learning by doing with immediate feedback. Add adult-focused gamification or serious-game evidence; Li et al. (2023) is a general meta-analysis, and Debrenti (2024) is primary maths, so it may need to go | D9, D16 | ⬜ |
| U36 | §2.3 IPO model | Keep it. Worth noting: Garris et al. (2002) built the model from instructional and training games, which suits adults. Update Input to the four bins plus timer, achievements, facts and the new mechanics (M1–M4); say the evaluation measures the affective outcome (motivation) only. Add a short subsection on Keller's **ARCS model** (the basis of RIMMS, U18) and map each game feature to Attention, Relevance, Confidence or Satisfaction (mapping in `DEVELOPMENT_LOG.md` §A6, D18); this justifies every mechanic in motivation terms | D17, D18 | ⬜ |
| U37 | §2.4 Existing applications, Table 2.1 | Grow Recycling (preschool) and Garbage Sorting (3+) target young children. Either add or replace one with a waste-sorting app or game aimed at adults (search Google Play), or explain why child-oriented games are still the closest comparison. In Table 2.1: Recreo's audience becomes 18+, content the four bins, and add a **Platform** row (multi-platform is part of Recreo's contribution) | D9, D16 | ⬜ |
| U38 | §2.5.4 Testing, §2.5.5 Release | Testing: adults; alpha black-box on each platform. Release: Windows, Web and Android builds | D9, D16 | ⬜ |
| U39 | §2.6 Summary | Rewrite to match | — | ⬜ |

## 5. Chapter 3: Methodology

### Initiation and concept

| # | Where | Change | Source | Status |
|---|---|---|---|---|
| U40 | §3.2.1 Game concept | Rewrite: adults 18+; four Malaysian bins; drag-and-drop on mouse and touch; three levels (2 → 3 → 4 bins); timer; achievements; Malay / English; facts; contamination rate, Recycling Guide, Challenge mode and real-life settings (D18); three platforms | D9–D18 | ⬜ |
| U41 | Figure 3.2 Operational framework | Ages (E1); Testing "with adults aged 18+"; Release "Windows, Web and Android builds" | D9, D16 | ⬜ |

### Flowchart (Figure 3.3 and its paragraph)

| # | Where | Change | Source | Status |
|---|---|---|---|---|
| U2 | Figure 3.3, "Correct bin?" decision | No → feedback ("Try again" or guide) → back to "Player drags item to a chosen bin" (the same item is retried) | D1, D7 | ⬜ |
| U3 | Figure 3.3 | The main menu offers How to Play, Achievements, Settings, the Recycling Guide and Challenge mode, each returning to the menu | A6 #2, D12, D13, D18 | ⬜ |
| U4 | Figure 3.3 | Results screen: Next Level, or Menu. After Level 3: Finish → main menu | A6 #3, D2 | ⬜ |
| U5 | Figure 3.3 | Pause → Resume or Menu; the level timer runs alongside the sorting loop and never ends a level | A6 #4, D11 | ⬜ |
| U6 | §3.2.2 flowchart paragraph | "…an incorrect match shows an error cue and the player tries the same item again; after repeated mistakes, a guide names the correct bin and explains why." | D1, D7 | ⬜ |

### Storyboard (Table 3.1)

New scenes need new low-fidelity wireframes. The game already has the screens for Scenes 1–9, so prototype screenshots can guide them.

| # | Where | Change | Source | Status |
|---|---|---|---|---|
| U22 | Table 3.1 | Scene list: 1 Main Menu, 2 How to Play, 3 Gameplay, 4 Correct, 5 Incorrect + guide, 6 Results, 7 Pause, 8 Achievements, 9 Settings, 10 Recycling Guide, 11 Challenge mode | D11–D13, D18 | ⬜ |
| U7 | Scene 3 Gameplay | Level 1 shows Paper and Plastic & Metal; Level 2 adds Glass; Level 3 shows all four. New elements: timer, time-up message, the level's real-life setting as the background and its name under the level number (M4) | D10, D11, D18, D20 | ⬜ |
| U8 | Scene 4 Correct | T1 shows the points for the attempt: +10, +5 or +2 | D8 | ⬜ |
| U9 | Scene 5 Incorrect | Add **T2: guide message** (correct bin and reason, in a hint banner that stays until the item is sorted) and **A2: correct-bin highlight**. "Try again" first; on the mistake that leaves only the correct bin, "Here's a hint!" and the guide (1st mistake in Level 1, 2nd in Level 2, 3rd in Level 3) | D7, D7a | ⬜ |
| U42 | Scene 6 Results | Items score, time bonus, total, stars, the level's fact, and the contamination rate (M1) | D11, D14, D18 | ⬜ |
| U10 | Scene 7 Pause | New scene: Resume, Menu | A6 #4 | ⬜ |
| U16 | Scene 2 How to Play | Four bin cards with their teaching sentences; the example item can be dragged for practice | A6 #9, D10 | ⬜ |
| U43 | Scenes 8–9 | Achievements (list, locked and unlocked) and Settings (language, Reset progress with confirmation) | D12, D13 | ⬜ |
| U44 | New Scenes 10–11 | **Recycling Guide**: title, count ("x of 36 cards unlocked"), a grid of 36 item cards (locked cards show a lock and the name only), a detail panel (bin, the bin's sentence, the item's hint), Back. **Challenge mode**: score, lives, countdown, a rules line, all four bins, the item; end-of-run screen with score, best score, first-try count, contamination rate and a fact; Play Again, Menu | D18, D21, D22 | ⬜ |
| U52 | Scene 1 Main Menu | Buttons: Main (Play), Cabaran (Challenge), Cara Bermain (How to Play), Panduan Kitar Semula (Recycling Guide), Pencapaian (Achievements), Tetapan (Settings), and Keluar (Quit, not in the Web version); the version number in a corner | D12, D13, D16, D18, D23 | ⬜ |

### Level and scoring design (Table 3.2 and its paragraph)

| # | Where | Change | Source | Status |
|---|---|---|---|---|
| U21 | §3.2.2 paragraph, Table 3.2 | **Timer** (Level 1 = 45 s, Level 2 = 60 s, Level 3 = 80 s; starting values, see U45) with a **time bonus** of +1 point per full second left. Running out of time doesn't end the level and gives no bonus. Stars still come from first-try accuracy only. Bins **2 → 3 → 4**. Remove "self-paced" | D10, D11 | ⬜ |
| U11 | Table 3.2 scoring column | "+10 for a correct first try, +5 for a correct second try, +2 for any later try; no points for an incorrect sort, and the item is retried" plus the time bonus | D8 | ⬜ |
| U12 | §3.2.2 paragraph | Stars come from first-try accuracy (items right first time ÷ items in the level), and the player can always continue to the next level | D8, D2 | ⬜ |
| U45 | Table 3.2 | Add a **setting** column (M4): Level 1 university campus, Level 2 home kitchen, Level 3 gotong-royong (community clean-up). Items **6 / 12 / 18** (look-alike items 0 / 3 / 7); time **45 / 60 / 80 s**. Level 1 is a short warm-up. Say these are starting values that may change after playtesting. Item list per level: `DEVELOPMENT_LOG.md` §A7 | D18, D20 | ⬜ |
| U46 | §3.2.2 | **Contamination rate** = wrong drops ÷ all drops, shown on the results screen with a short explanation (M1). **Recycling Guide**: a card unlocks the first time its item is sorted right on the first try, in a level or in Challenge mode (M2, D21). **Challenge mode**: all four bins and all 36 items; 60 s to start; +10 points and +2 s for each first-try sort; 3 lives; a wrong drop costs a life and shows the guide, and the item must still be sorted (no points); the run ends when lives or time run out; the best score is saved on the device (M3, D22) | D18, D21, D22 | ⬜ |
| U23 | §3.2.2 (new table) | **Achievements**: the 8 existing ones, plus "Panduan Lengkap / Guide Complete" (all 36 cards, M2) and "Juara Cabaran / Challenge Champion" (200 points in one run, M3). The list is in `DEVELOPMENT_LOG.md` A6 | D12, D18 | ⬜ |
| U24 | §3.2.1 / §3.2.2 | Malay by default, English in Settings; the choice is saved on the device | D13 | ⬜ |
| U25 | §3.2.2 / Scene 6 | One short Malaysian recycling fact per level (Ng et al., 2023; Zainal, 2024; both already cited) | D14 | ⬜ |

### Asset list (Table 3.3)

| # | Where | Change | Source | Status |
|---|---|---|---|---|
| U27 | Table 3.3 | Four bin sprites; 36 item sprites; three setting backgrounds (M4); achievement, lock and pause icons; music and four sound effects; fonts. Art is **AI-generated in a clean, flat style for adults**; bins differ by colour **and** label | D10, D19 | ⬜ |
| U47 | Table 3.3 / §3.2.3 | Say that **placeholder art** was used during development (generated shapes, and free-licensed photos for backgrounds with their source and licence recorded), replaced by the final AI art | D19 | ⬜ |

### Production: hardware and software (Tables 3.4, 3.5)

| # | Where | Change | Source | Status |
|---|---|---|---|---|
| U48 | Table 3.4 Hardware | Add an **Android phone** for testing, and note that players can use a PC, an Android phone or tablet, or any device with a modern web browser | D16 | ⬜ |
| U26 | Table 3.5 Software | Unity with **Windows, Web and Android build support**; the **AI image tool** you use; Audacity (sound); Git and GitHub (version control and backup); a free web host for the Web version (e.g. itch.io) | D16, D19 | ⬜ |
| U15 | Table 3.5 and §3.2.2 | Disclose Claude Code with Funplay Unity MCP as a development aid, and the AI image tool for the art. Check the faculty's AI-use policy for the required wording | D19 | ⬜ |

### Testing (§3.2.4, Tables 3.6–3.8)

| # | Where | Change | Source | Status |
|---|---|---|---|---|
| U13 | TC03 | Expected: "An error cue is shown, no points are awarded, and the same item stays for another try" | D1 | ⬜ |
| U14 | Table 3.6 | Add the 7 October checks: the guide after repeated mistakes, reduced points on retries, pause and resume, Results → Menu, Level 3 Finish | D2, D7, D8 | ⬜ |
| U28 | Table 3.6 | Add the 11 October checks: bins per level (2 / 3 / 4), the guide on the 3rd mistake in Level 3, the timer (countdown, pause, bonus, time-up), achievements (unlock once, toast, list), the language switch and memory, Reset progress, the results fact. Ready-made wording and results: `DEVELOPMENT_LOG.md` §A10 | D10–D14 | ⬜ |
| U53 | Table 3.6 | Add the v1.2 checks: contamination rate on the results screen; a Recycling Guide card unlocks on a first-try sort and not after a mistake; Challenge mode (+10 and +2 s, a life lost per wrong drop, the end by lives or time, best score); each level's setting. Ready-made wording and results: `DEVELOPMENT_LOG.md` §A10 | D18, D21, D22 | ⬜ |
| U49 | Table 3.6 | Add a **platform** dimension: run the core cases on Windows, Web (desktop and mobile browser) and Android, including drag-and-drop with touch | D16 | ⬜ |
| U18 | §3.2.4, Table 3.7, Table 3.8 | Replace the Smileyometer and Fun Toolkit (designed for children) with a questionnaire suited to **adults**, measuring **motivation only**; **5-point Likert scale**; **informed consent only**; one Google Form in BM and English; testers play the **Web version** from a link (Android players may use the APK). **Instrument: RIMMS**, the Reduced Instructional Materials Motivation Survey (Loorbach et al., 2015, *British Journal of Educational Technology*, 46(1), 204–218), a 12-item short form of Keller's (2010) IMMS: 3 items each for Attention, Relevance, Confidence and Satisfaction. Points to make: it measures motivation only; it was validated with adults (Dutch seniors aged 60–70; Cronbach's α .82–.90 in Study 2); it has no reverse-worded items; it is scored per dimension or as a total. Keep its own answer labels (1 = Not true … 5 = Very true) or justify switching to Disagree–Agree. Say how the items were reworded for Recreo and translated into BM (ideally checked by back-translation). Draft items: `DEVELOPMENT_LOG.md` §B2. The old Engagement / Endurability / Recycling-motivation items are dropped | D9, D17 | ⬜ |

### Release (§3.2.5)

| # | Where | Change | Source | Status |
|---|---|---|---|---|
| U50 | §3.2.5 | Three builds from one project: Windows (.exe), Web (hosted link; also how Apple users play), Android (APK installed directly; Play Store release is future work) | D16 | ⬜ |
| U51 | §3.3 Summary | Rewrite to match | — | ⬜ |

Removed: **U1** (inorganic wording), replaced by U19.

---

## 6. Notes for Chapter 4 (later)

- Chapter 4 should have a short section on design refinements made during production, built from
  `DEVELOPMENT_LOG.md` §A6. After this overhaul, Chapter 3 already describes most of them, so only later
  changes will need explaining.
- Draw the final flowchart (§4.3.2 in the sample's structure) from the implemented game.
