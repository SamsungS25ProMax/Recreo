# Recreo game update: polish, leaderboard and more engaging play (v1.4)

Date: 22 October 2026
For: Claude Code with Funplay Unity MCP, working in the Recreo Unity project
Version: this update makes the game **v1.4** (Player Settings → Version 1.4, Android version code +1)

Read `UNITY_ARCHITECTURE.md`, `GAME_SYSTEMS.md` and `DEVELOPMENT_LOG.md` first, and keep to the existing architecture (Data / Model / View / Controller / Installer, event bus, services, ScriptableObject configs). **Before writing any code, reply with a short plan** (new scripts, changed scripts, new scenes or prefabs, new PlayerPrefs keys, new text keys) and wait for the developer's OK. Then work in small steps and check each one in Play Mode. **Don't commit or push**: the developer does that. When everything is done, update the logs as described in section 9.

If `GAME_UPDATE_2026-10-19.md` hasn't been applied yet (there's no D36 in `DEVELOPMENT_LOG.md` §A6), do that first. It changes the Level 2 fact and fills the music slots.

---

## 1. Ground rules

- **Players are adults (18+).** Keep the look clean and calm. Animations should feel quick and satisfying, never childish or slow.
- **The report already describes v1.3.** Everything in this update is a Chapter 4 change. Don't change what Chapters 1 to 3 state:
  - Journey rules: 2 / 3 / 4 bins, 6 / 12 / 18 items, 45 / 60 / 80 s, items at once 2 / 3 / 4, lifetimes 10 / 8 / 6 s, points +10 / +5 / +2, the time bonus, stars at 90 / 70 / 50 %, the guide rule, missed items.
  - Challenge base rules: 60 s start, +10 points and +2 s for a first-try sort, 0 points after a mistake, 3 lives, the difficulty steps. Section 5 only *adds* to these.
  - The 10 achievements and their thresholds, including Challenge Champion at 200 points.
  - The mode choice. **Challenge stays open from the start.** Don't lock it behind Journey.
- **Two languages.** Every new piece of text goes into both string tables (Malay default, English). Mark each new Malay string as a draft in the log so the developer can review it.
- **Reset progress** (Settings) must clear every new saved value: leaderboard, nickname, personal bests. Use the existing `IResettableProgress` pattern.
- **Animation tech:** extend the existing `UiTween` coroutines. No Animator, and no new packages such as DOTween. Gameplay animations use game time, so they freeze on pause. Menu, pause-panel and toast animations use unscaled time.
- **Tests:** every new rule lives in a plain C# model with Edit Mode tests, the same way `ChallengeModel` and `LevelModel` do. All 155 existing tests must still pass.
- **Feature freeze:** all of this must be finished, tested and logged before the RIMMS beta test.

---

## 2. UI animation and polish (D37)

Add easing to `UiTween` (ease-out-cubic and ease-out-back at least), then use it everywhere below. Durations of about 0.15 to 0.35 s. Nothing may block input for longer than its animation.

| Where | Animation |
|---|---|
| Scene changes | `SceneLoader` fades a full-screen overlay out and in (about 0.25 s each way, unscaled time). Clicks are blocked while it fades |
| Every pop-up panel (mode choice, pause, results, nickname, reset confirmation) | The dark layer fades in, and the panel scales 0.9 → 1 with ease-out-back while it fades in. Closing plays it in reverse, faster |
| Every button | Add a press effect on top of the existing hover grow: scale to 0.95 on press and spring back on release. Put it in `HoverFeedback` or a sibling component, so all 34+ buttons get it |
| Main menu | The RECREO title floats gently (a few pixels, slow loop). Every few seconds one of the four menu bins does a small wiggle. The Play button pulses softly once every few seconds until it is pressed |
| Countdown | Each "3, 2, 1, Go!" step punches in (scale 1.4 → 1) and fades |
| HUD score | The number counts up to its new value over about 0.3 s instead of jumping |
| HUD lives (Challenge) | The lives text shakes and flashes red when a life is lost |
| Timer | In the last 10 seconds (already red), it also pulses once per second |
| Results card | The total counts up from 0, then the stars pop in one by one (scale 0 → 1.2 → 1) with a small sound each, then the buttons fade in. A tap anywhere skips straight to the end state |
| Achievements, Recycling Guide and leaderboard lists | Rows or cards slide and fade in with a short stagger (about 0.03 s apart) when the screen opens |
| Recycling Guide | Picking a card makes the detail panel cross-fade to the new content |

Optional, if it's cheap: a **Reduce animations** toggle in Settings that makes tweens instant. It helps players who find motion distracting. Saved in PlayerPrefs, not cleared by Reset progress, same as the language.

---

## 3. Personal bests and rank titles (D38)

**Personal best per Journey level.**
- Save the best total score and best star count for each of Levels 1 to 3.
- The results card shows "Best: N" under the total. When the run beats it, a "New best!" badge pops in after the stars.

**Rank title.**
- The rank comes from the sum of the best stars across the three levels (0 to 9).

| Stars | English | Malay (draft) |
|---|---|---|
| 0–2 | Recycling Rookie | Perantis Kitar Semula |
| 3–5 | Smart Sorter | Pengasing Bijak |
| 6–8 | Recycling Expert | Pakar Kitar Semula |
| 9 | Waste Warrior | Wira Sisa |

- When a result raises the rank, the results card shows "Rank up! [title]" after the stars.
- The Achievements screen shows the current rank and star total under "x of 10 unlocked" (for example "Smart Sorter · 4 of 9 stars").
- Keep the thresholds and titles in a ScriptableObject so they can be changed without code.
- Model: `PersonalBestStore` (interface + PlayerPrefs version + in-memory version for tests) and `RankTitle` (stars → title key). Test the boundaries (2/3, 5/6, 8/9) and that a worse result never lowers a best.

---

## 4. Contamination meter on each bin (D39)

The contamination rate is only shown on the results card now. Make it visible during play, bin by bin.

- Each bin gets a small horizontal meter under its name label. It stays hidden until the first drop into that bin.
- Value = wrong drops into this bin ÷ all drops into this bin. Show it as a bar that fills from green to red, with the percentage next to it. A wrong drop is an item that doesn't belong in this bin.
- On a wrong drop, the meter's change animates (0.2 s) at the same moment as the "Incorrect" shake.
- It resets at the start of each level, retry and Challenge run. It works in both modes.
- The results card's overall contamination rate stays exactly as it is.
- Model: extend `Contamination` (or add `BinContamination`) with per-bin counts and tests. Make sure the bin's lower quarter sitting off-screen doesn't hide the meter: place it where it's readable on a 16:9 phone in landscape.

---

## 5. Challenge spice: combo and golden item (D40)

Both of these are Challenge only. Put every number in `ChallengeConfig` so it can be tuned.

**Combo bonus.**
- From 5 first-try sorts in a row, each further first-try sort scores **+15** instead of +10. The +2 s stays the same.
- A wrong drop or a missed item ends the combo.
- While it's active, show "Combo!" next to the streak message, and use the bigger points text ("+15") over the bin.
- The existing streak counter and the Five in a Row achievement don't change.

**Golden item.**
- After the first 5 sorts of a run, each new item has a small chance (start with 1 in 12) of being golden. Never more than one golden item on screen at once.
- It looks like a normal card with a gold frame and a soft glow pulse, plus a short sparkle when it appears.
- A first-try correct sort: **double points** (+20, or +30 during a combo) and **+3 s** instead of +2 s. The points text over the bin is gold.
- A wrong drop or a miss counts the same as any other item (one life). There's no extra penalty.
- It's the same waste item underneath, so the Recycling Guide and achievements treat it normally.
- Use an injectable random source so tests can force a golden item.
- The end-of-run card adds one line: "Golden items: N of M".

**Model and tests:** extend `ChallengeModel`. Test that the combo starts at the 6th first-try sort, that a mistake or a miss ends it, the golden points and time with and without the combo, that there's never more than one golden on screen, and that the base rules from section 1 still hold.

---

## 6. Nickname and Challenge leaderboard (D41)

**The developer's choices (22 Oct):**
- The leaderboard is kept **on the device only**. No server, no accounts, no internet.
- Players **set a nickname after finishing all three Journey levels**.
- It's a **nickname, not a real name**, and it's never linked to the questionnaire. The report says no names are collected in the beta test, so this matters.

**Nickname panel.**
- It opens when the player presses Finish on the Level 3 results card, before going to the main menu.
- Title: "Journey complete!" Text: "Choose a nickname for the Challenge leaderboard. Don't use your real name. It's only saved on this device."
- Rules: 3 to 12 characters, letters, numbers and spaces, trimmed. Save is disabled until it's valid.
- Buttons: Save, Skip.
- **Shared devices:** the beta sessions may run on one laptop. So the panel opens after *every* completed Journey, not only the first one, and it's pre-filled with the saved nickname so a returning player just presses Save. A new player types over it.
- Players who skip can set the nickname later from the leaderboard screen, but only once Journey has been finished at least once on that device.

**Challenge end-of-run card.**
- If a nickname is set and the score makes the top 10, the entry is saved and the card shows "#N on the leaderboard!"
- If Journey hasn't been finished, it shows "Finish all three Journey levels to join the leaderboard." Challenge itself stays fully playable.
- Each nickname keeps only its best score (matched ignoring upper and lower case). Ties go to the older score.

**Leaderboard screen.**
- A new scene in Build Settings, opened by a new round icon button on the main menu (a podium or list icon) next to the trophy. Its hover label reads "Leaderboard".
- Shows the title, the subtitle "Challenge · scores on this device", and the top 10 rows: rank (1st to 3rd with gold, silver and bronze), nickname, score, date (dd/mm/yyyy). The current nickname's row is highlighted.
- Empty state: "No scores yet. Finish Journey, choose a nickname, then play Challenge."
- Button: "Change nickname" (only once Journey has been finished), and Back.

**Storage.**
- Store the leaderboard as JSON in one PlayerPrefs key. The nickname and the "Journey finished" flag get their own keys. All are cleared by Reset progress.
- Models: `Leaderboard` (add, rank, top 10, one entry per nickname, ties) and `NicknameRules` (validation). Both get tests, and stores get PlayerPrefs and in-memory versions.

**Input on phones.**
- Use `TMP_InputField`. Test it on the Android APK and in a phone browser (web build).
- If the on-screen keyboard doesn't open in the mobile browser, tell the developer. Don't guess a workaround without asking. A small on-screen letter keyboard in the panel is the likely fallback.

---

## 7. Suggested order

1. The 19 Oct update, if not done yet.
2. `UiTween` easing, scene fade and panel pop-in (section 2). Everything later reuses them.
3. Personal bests and ranks (section 3).
4. Contamination meter (section 4).
5. Combo and golden item (section 5).
6. Nickname and leaderboard (section 6).
7. The rest of the animation list (section 2), then a full polish pass.
8. Builds and checks (section 8), then the logs (section 9).

Stop after each step, give the developer a short summary of what to look at in Play Mode, and wait for their OK before the next step.

---

## 8. Checks

- **Edit Mode:** all old and new tests pass. Report the new total.
- **Play Mode, in Malay and in English:**
  - A full Journey run: count-ups and stars on every results card, a new best, a rank-up, the nickname panel after Level 3 (Save, Skip, pre-filled).
  - A Challenge run: combo start and end, a golden item sorted right and one missed, the end card with a leaderboard place, and a run that's too low for the top 10.
  - The leaderboard screen, including the empty state.
  - Reset progress, then check the leaderboard, nickname, bests and rank are cleared and the language isn't.
  - Pause during every animation, then Resume.
- **Layout:** 16:9 and a taller phone shape (for example 19.5:9) in the Game view. Nothing overlaps, meters and badges are readable.
- **Platforms:** Windows build, web build in a desktop browser and on a phone browser, and the Android APK on the Samsung Galaxy S25 (One UI 9, Android 17). Report each result.

---

## 9. Update the logs when done

### `DEVELOPMENT_LOG.md`
- **A3:** add "Iteration 12: Polish, personal bests, contamination meter, Challenge combo and golden item, leaderboard (2026-10-xx)" with goal, built, tested, issues and next. Update "Current status" (v1.4, tests, builds).
- **A6:** add decisions **D37 to D41** as in sections 2 to 6. Give each one its ARCS link for Chapter 4:
  - D37 animation: Attention
  - D38 personal bests and ranks: Confidence, Satisfaction
  - D39 contamination meter: Relevance
  - D40 combo and golden item: Attention, Satisfaction
  - D41 leaderboard: Satisfaction
- **A6 note:** the nickname is not a real name, is kept on the device, and is never linked to the questionnaire.
- **A7:** the new screen (leaderboard), the nickname panel, the new main menu button, and the new text (both languages).
- **A10:** the new test cases and their results.
- **C3:** mark ideas 4 (animated results), 7 (golden item), 8 (combo bonus) and 3 (contamination meter) as built in v1.4. Update the "Online leaderboards" line: a **local** leaderboard was built instead.

### `GAME_SYSTEMS.md`
- New or changed sections for each feature (purpose, scripts, flow, Inspector references, tests, how to test).
- The saved data table (section 13) with the new keys and whether Reset clears them.
- The scene list (section 1.6), `UiTween` (sections 2 and 14), and the change log (section 17).

### `REPORT_CHANGES.md`
Under "Notes for Chapter 4", add that D37 to D41 are v1.4 changes. List the report places the developer may want to update later:
- Chapter 2 Table 2.2 (ARCS mapping: the new features)
- Chapter 3 Table 3.1 and Scene 11 (Challenge combo and golden item)
- Chapter 3 Scene 1 (the new leaderboard button), Scene 6 (best score, rank) and Scene 3 (bin meters)
- the beta-testing ethics line (nicknames)

After this session, the developer copies the updated `DEVELOPMENT_LOG.md`, `GAME_SYSTEMS.md`, `UNITY_ARCHITECTURE.md` and `REPORT_CHANGES.md` into the CSP650 report folder.
