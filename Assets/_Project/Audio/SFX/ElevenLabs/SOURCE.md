# Sounds made with ElevenLabs (AI-generated)

Sounds in this folder were generated with **ElevenLabs** (https://elevenlabs.io), not recorded or downloaded. Since
12 Dec 2026 new sounds for Recreo are made this way (the developer's rule); each one is added to the report's asset
list and AI tools (`REPORT_CHANGES.md`) and to `ASSET_TRACKER.md` §5.

- Plan: the free plan, through the ElevenLabs MCP connector. Its terms allow **non-commercial use with credit to
  ElevenLabs**; a commercial release would need a paid plan (or other sounds).
- Credit: in the game's credits (`credits.sound.body`, Malay and English; the text is kept in `Editor/CreditsTool.cs`,
  Recreo → Tools → Credits → Build credits): "Skill check warning sound: AI-generated with ElevenLabs (elevenlabs.io)."
- Imported like the Kenney sounds: Load Type Decompress On Load, Compression Vorbis.

## SFX_SkillWarning.mp3

- Used for: the heads-up before each skill check round (D94), `AudioConfig` → Skill Warning, played by `GameAudio` on
  `SkillCheckRoundWarned`.
- Made on 12 Dec 2026 (Iteration 78) with the sound effects model `eleven_text_to_sound_v3`; one take, 17 credits.
- The developer's brief: "a satisfying sound that match my game theme, kinda like dead by daylight vibe".
- Prompt: "Skill check warning cue for a cozy recycling game: one crisp, bright bell ping with a quick rising shimmer, a
  tense heads-up that still feels satisfying and friendly, clean sharp attack, short dry tail, 0.6 seconds"
- File: MP3, stereo, 44.1 kHz, 0.653 s, peak 0.33 (about −10 dBFS), most of the sound in the first 0.4 s (measured in
  Unity with `AudioClip.GetData`).
- Accepted by the developer with the heads-up on 12 Dec 2026 ("Feels right").
