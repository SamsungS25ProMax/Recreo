# AGENTS.md

This file is for AI coding agents (Codex, Cursor, Gemini, Claude and others) working on **Recreo**. Recreo is a Unity
6.3 waste-sorting game, the developer's final-year project. This file only points to the hand-over; the details live in
the files below.

## Read first

1. **`NextUpdate.md`, the "Start here" block at the top.** It covers:
   - what the project is and where things stand;
   - **the next task**;
   - the developer's rules;
   - the documentation checklist;
   - a map of every file;
   - the tools and traps.
2. **`NextUpdate.md` section 0.0000000:** the current work list (the plan agreed on 9 Dec 2026). Section
   0.000000 holds the beta feedback F1–F7 that it refers to.
3. **If you are not Claude Code:** the Start here block's "If you are not Claude Code" section. You reach Unity only
   through Funplay MCP, which the developer connects for your tool. Read its "Lessons learned" too.
4. **`DEVELOPMENT_LOG.md` and `GAME_SYSTEMS.md`:** only the sections the Start here block names. Both are about 7,000+
   lines, so search their headings instead of reading them whole.
5. **`MOCK_PRESENTATION_GUIDE.md`:** open this whenever the developer asks for CSP650 architecture coaching or mock viva Q&A drills.

`CLAUDE.md` holds the full rules. It is not in Git, so it exists only on the developer's computer. The Start here block
repeats what matters from it.

## The rules most often broken

The full list is in the Start here block.

- **Never commit or push until the developer says so.** No AI attribution in commit messages.
- **Ask first:**
  - before building anything that wasn't asked for (offer a list with effort);
  - before installing anything.
- **Never edit `.unity`, `.prefab` or `.asset` files as text.** Use the Unity Editor.
- **Never delete an asset.** Archive it in `Archive/`.
- **Sounds and generated assets are made with ElevenLabs** (since 12 Dec 2026), and each one is added to the report
  (`REPORT_CHANGES.md`), `ASSET_TRACKER.md` and the game's credits; remind the developer to add it to the report.
- **Never write test results, beta data or ✅ for anything that wasn't actually observed.**
- **One feature per session.** Then update the markdown files (the checklist in the Start here block) and stop.
- **The report must have no grammar errors** (the developer, 22 Dec 2026; this replaces the earlier rule to keep about
  270 deliberate slips). FYP Report v16.38 is the newest and is corrected. Keep the developer's wording and voice: topic first, source last, plain and direct
  words (`REPORT_CHANGES.md` §10.52).
- **Report tone:** Describe the final state for a university examiner — no dev-log/version history, no minor UI bug-fix chatter, and no AI-agent names in report prose (keep agent attribution in internal `.md` logs only).

## Tools

- **Unity:** 6000.3.25f1 (6.3) with URP.
- **Blender:** **only 5.2.5 LTS**, at `D:\BLENDER 5.2.5\blender.exe`, since 6 Dec 2026.
  - Never use the old 4.4.3 at `D:\BLENDER\`, not even to open an old file: every `.blend` in the project opens in
    5.2.5.
  - The details are in the Start here block's Tools section.

Keep this file in step with the Start here block when a rule, the reading order or a tool changes.
