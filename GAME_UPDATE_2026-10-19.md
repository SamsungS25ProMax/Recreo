# Recreo game update: match the game to the refined report

Date: 19 October 2026
For: Claude Code with Funplay Unity MCP, working in the Recreo Unity project
Based on: the refined report chapters, **Chapter 1 v5.4, Chapter 2 v1.6 and Chapter 3 v1.3** (19 Oct 2026), compared with v1.3 of the game as described in `GAME_SYSTEMS.md` and `DEVELOPMENT_LOG.md` (18 Oct 2026)

Read `UNITY_ARCHITECTURE.md`, `GAME_SYSTEMS.md` and `DEVELOPMENT_LOG.md` first, and keep to the existing architecture (Data / Model / View / Controller / Installer, event bus, services). Work in small steps and check each one in Play Mode. **Don't commit or push**: the developer does that. When everything is done, update the logs as described in section 6.

The game was built from the old report and from the 11 October plan (`GAME_UPDATE_2026-10-11.md`). Chapters 1 to 3 have since been rewritten, and the refined chapters are now the reference. Where the game and the refined report disagree, change the game, not the report. If something can't be changed, or looks wrong, report it to the developer instead of guessing.

---

## 1. What the comparison found

| # | Where | Game now | Refined report | Action |
|---|---|---|---|---|
| 1 | Level 2 results fact | "Malaysia throws away about 39,000 tonnes of solid waste every day." Source stored: Zainal (2024) | Chapter 2 §2.1.2: "an estimated 38,427 metric tons of solid waste a day, or about 1.17 kilograms per person (MIDA, 2021)". Chapter 3 §3.2.2: the facts come from MIDA (2021), Ng et al. (2023) and Zainal (2024) | **Change the game** (section 2) |
| 2 | Background music | The three music slots in `AudioConfig` (menu, gameplay, Challenge) are empty | Chapter 3 Table 3.5 lists looping music for the menu, the levels and Challenge mode; Table 3.2 Scenes 1, 2 and 3 list "S1: Background music" and Scene 11 "S1: Challenge music" | **Add music**, chosen by the developer (section 3) |
| 3 | Web and Android builds | Only the Windows v1.2 build exists; the Web and Android build modules aren't installed | Chapters 1 to 3 describe three versions (Windows, web, Android). Beta testers play the web version, and Table 3.8 runs TC01 to TC07 and TC30 on each platform | Already planned for 19 Oct to mid Nov. **Not part of this update**, but needed before the alpha platform tests and the beta test |
| 4 | Item warning sound | The item-warning slot is empty on purpose (D35) | Chapter 3 v1.3 no longer lists a warning sound in the storyboard (Scene 3 S3 is now "Item sounds (pick up, missed)"). Table 3.5 only says every event has its own sound slot, which is still true | **No change**. Keep the slot empty |

Everything else matches, including the bins and colours, the 36 items in three levels (6 / 12 / 18), the settings, the time limits (45 / 60 / 80 s), the items on screen at once (2 / 3 / 4), the item lifetimes (10 / 8 / 6 s, blinking for the last 2 s), the points (+10 / +5 / +2), the time bonus, the stars (90 / 70 / 50%), the guide rule, missed items, the contamination rate, the Recycling Guide (36 cards, first-try unlock), the 10 achievements, the Challenge rules (60 s, +10 and +2 s, 3 lives, 2 → 5 items, 9 → 4 s, every 5 sorts), Retry Level, the main menu and mode choice, Malay by default with English, and the Levels 1 and 3 facts. Section 4 lists the English text that Chapter 3 quotes, to confirm.

---

## 2. Change the Level 2 fact (new decision D36)

| | Now | Change to |
|---|---|---|
| Fact (EN) | Malaysia throws away about 39,000 tonnes of solid waste every day. | Malaysia produces an estimated 38,427 tonnes of solid waste a day, about 1.17 kg per person. |
| Fact (BM) | Malaysia membuang kira-kira 39,000 tan sisa pepejal setiap hari. | Malaysia menghasilkan anggaran 38,427 tan sisa pepejal sehari, iaitu kira-kira 1.17 kg bagi setiap orang. |
| Source stored in the Level 2 `LevelData` | Zainal (2024) | MIDA (2021) |

- The BM wording is a draft. **The developer reviews it.**
- Don't change the Level 1 fact (31.5% in 2021 against the 40% target for 2025, Ng et al., 2023) or the Level 3 fact (food waste at 30.6%, Zainal, 2024). Both match the report.
- The text sits under the Level 2 fact key in the Malay and English string tables, and the source is stored in `Levels/Level_2.asset` (`GAME_SYSTEMS.md` §4). Challenge mode picks a random fact from `fact.level1..3` for its end-of-run screen, so the new text shows up there too.
- The new text is longer, so check that it fits the results card's fact line in both languages without overflowing or shrinking too much (`GAME_SYSTEMS.md` §5.12).
- Update `ContentTests` if any test checks the fact's text or source.
- Check: finish Level 2 in Malay and in English and look at the results card (Chapter 3 test case TC23), end a Challenge run until the Level 2 fact appears, and run all Edit Mode tests (155 before this update).

---

## 3. Background music (needs the developer's choice)

- Suggest two or three free CC0 loops for each of the three slots (menu, gameplay, Challenge), for example from Kenney's music packs, and let the developer listen and pick. Don't assign a track the developer hasn't heard.
- Follow the steps in `GAME_SYSTEMS.md` §3.5 (which slot plays in which scene, import settings, volume). Keep the music quiet under the sound effects.
- Record each track's file, source, author and licence in `DEVELOPMENT_LOG.md` §A8, the same way as the sound effects.
- Check in Play Mode that each scene plays its own track (`challengeMusic` falls back to `gameplayMusic` if left empty) and that the menu music doesn't restart when moving between menu screens (`PlayMusic` skips a clip that is already playing).

---

## 4. Confirm the English text that Chapter 3 quotes (no change expected)

Chapter 3 describes the screens in English, and the storyboard screenshots will be taken with English selected. Check the English string table for these exact texts. **Don't change the report.** If any text differs, list it for the developer, who will decide whether to change the game or ask Claude to change Chapter 3.

| Where | Text in Chapter 3 |
|---|---|
| Wrong drop, over the bin | Incorrect |
| Missed item, over the bin | Missed! |
| Missed item, in the name bubble | Belongs in: [bin] |
| Countdown | 3, 2, 1, Go! |
| Streak | x2 in a row!, x3 in a row! |
| How to Play caption | Try dragging me! |
| Recycling Guide count | x of 36 cards unlocked |
| Modes | Journey, Challenge |
| Results buttons | Next Level, Retry Level, Menu (Finish after Level 3); Challenge: Play Again, Menu |
| Pause buttons | Resume, Menu |
| Achievements | First Sort, Perfect Level, Speed Sorter, Five in a Row, Sharp Eye, No Hints Needed, Recycling Champion, All Done, Guide Complete, Challenge Champion |

The report's text writes "Plastic and Metal", and the game's label "Plastic & Metal" is fine. No change needed.

---

## 5. Version and test device

- **Keep the version at 1.3.** Chapter 3 says the storyboard wireframes come from screenshots of version 1.3, and v1.3 isn't committed yet, so this update is part of v1.3. Don't change Player Settings → Version.
- Record the Android test device in `DEVELOPMENT_LOG.md` §A1: **Samsung Galaxy S25 (One UI 9, Android 17)**. Chapter 3 Table 3.6 uses the same wording.

---

## 6. Update the logs when done

### `DEVELOPMENT_LOG.md`
- **A3:** new entry, "Iteration 11: Match the game to the refined report (2026-10-19)" (goal, built, tested, issues, next), and update "Current status".
- **A6:** add **D36**: the Level 2 fact is now "an estimated 38,427 tonnes of solid waste a day, about 1.17 kg per person" (MIDA, 2021), to match Chapter 2 §2.1.2. It replaces the 11 Oct "about 39,000 tonnes" (Zainal, 2024). In the A6 change table, row 16 ("No facts") changes its sources to "Level 1: Ng et al., 2023; Level 2: MIDA, 2021; Level 3: Zainal, 2024".
- **A7:** update the Level 2 row of the "Results facts" table.
- **A1:** the "Test devices (D16)" row in the hardware table becomes "Samsung Galaxy S25 (One UI 9, Android 17); a phone or tablet browser for the web build".
- **A8:** the music tracks, once chosen.
- **A10:** the results of the checks in sections 2 to 4.
- **A11 (beta plan):** match Chapter 3 Table 3.9. Add a "Sample size" row: 30, from Cochran's formula (95% confidence, p = 0.5, 18% margin of error, which gives 29.64). Participants are recruited by convenience sampling. Procedure: an in-person session run by the developer (decided 19 Oct), with a briefing and informed consent, then play on the web version (on the tester's own phone or laptop, or the developer's laptop; Android users may install the APK), then the questionnaire on the same Google Form. Play covers How to Play, the three Journey levels and at least one Challenge run.
- **B1:** "Analysis tool" becomes Microsoft Excel (frequency, percentage, mean, standard deviation, and Cronbach's alpha for each ARCS part).
- **B2 (RIMMS item wording):** the wording is final (Chapter 3 Table 3.10, checked by the developer on 19 Oct). Replace the "Item wording is a DRAFT" paragraph with that, and drop the back-translation step (decided 19 Oct: no back-translation). Add the Malay wording from the appendix below. In AT3, the report writes "items, levels, and feedback".

### `GAME_SYSTEMS.md`
- Update any place that lists the results facts, and add a change-log row (section 17).

### `REPORT_CHANGES.md`
- At the top, add: "Chapters 1 to 3 were rewritten on 11 to 19 Oct 2026: Chapter 1 v5.4, Chapter 2 v1.6, Chapter 3 v1.3. From now on, most game changes go into Chapter 4, except changes to the numbers or features that Chapters 1 to 3 name (the feature register in `FYPMemoryLog.md` lists where)."
- Mark as ✅: E1 to E4; U17 and U29 to U34 (Chapter 1); U19, U20 and U35 to U39 (Chapter 2); U2 to U14, U16, U18, U21 to U25, U27, U28 and U40 to U57 (Chapter 3).
- U26 (Table 3.5 Software): ✅ except the AI image tool, which isn't chosen yet and isn't listed.
- U15 (AI disclosure): mark it "Changed: only the Claude storyboard wireframes are disclosed in Chapter 3 (the developer's choice). Decide on disclosing the AI art before Chapter 4."
- Add a row for D36 (the Level 2 fact), marked ✅ once done.

After this session, the developer copies the updated `DEVELOPMENT_LOG.md`, `GAME_SYSTEMS.md` and `REPORT_CHANGES.md` into the CSP650 report folder.

---

## Appendix: RIMMS items in Malay (Chapter 3 Table 3.10)

Scale: 1 = Tidak benar, 2 = Sedikit benar, 3 = Sederhana benar, 4 = Kebanyakannya benar, 5 = Sangat benar.

| Code | Bahasa Melayu |
|---|---|
| AT1 | Kualiti teks dan gambar dalam Recreo membantu mengekalkan perhatian saya. |
| AT2 | Cara maklumat disusun pada skrin membantu mengekalkan perhatian saya. |
| AT3 | Kepelbagaian item, tahap dan maklum balas membantu mengekalkan perhatian saya pada permainan ini. |
| RE1 | Jelas kepada saya bagaimana kandungan Recreo berkaitan dengan perkara yang sudah saya ketahui. |
| RE2 | Recreo memberi gambaran bahawa cara mengasingkan sisa dengan betul berbaloi untuk diketahui. |
| RE3 | Kandungan Recreo akan berguna kepada saya. |
| CO1 | Semasa bermain Recreo, saya yakin bahawa saya boleh belajar tong yang betul bagi setiap item. |
| CO2 | Selepas bermain Recreo seketika, saya yakin bahawa saya boleh mengasingkan sisa ke dalam tong yang betul. |
| CO3 | Susunan permainan yang baik membantu saya yakin bahawa saya akan mempelajari kandungannya. |
| SA1 | Saya sangat seronok bermain Recreo sehingga saya ingin tahu lebih lanjut tentang kitar semula. |
| SA2 | Saya benar-benar seronok bermain Recreo. |
| SA3 | Saya gembira bermain permainan yang direka dengan baik seperti ini. |
