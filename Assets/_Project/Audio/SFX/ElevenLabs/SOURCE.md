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

## Pass 1 Gameplay, UI, Footstep SFX & Town Ambience (18 Dec 2026, Iteration 88, D99 — Antigravity)

- Generated via ElevenLabs MCP (`text_to_sound_effects`, free plan — non-commercial use with credit to ElevenLabs),
  silence-trimmed and peak-normalized (`ffmpeg`) to `-3` to `-4 dBFS` (SFX) and `-8 dBFS` (ambience).
- **33 SFX files in this folder** (replacing Kenney placeholders in `AudioConfig.asset`, hover left empty, `SFX_SkillWarning.mp3` kept):
  `SFX_Click`, `SFX_TownTap`, `SFX_Footstep` (retaken to soft sneaker-on-pavement tap, wired on `TownPlayerView` at `0.20` volume),
  `SFX_ItemAppear`, `SFX_PickUp`, `SFX_Correct`, `SFX_Error`, `SFX_ItemWarning`, `SFX_Missed`, `SFX_ItemRescued`,
  `SFX_Streak`, `SFX_ComboStart`, `SFX_GoldenAppear`, `SFX_MysteryAppear`, `SFX_SkillToken`, `SFX_SkillHit`
  (ascending pitch per hit via `PitchedSfxSource`), `SFX_SkillMiss`, `SFX_SkillDone`, `SFX_SkillPerfect`,
  `SFX_FreezeCharged`, `SFX_FreezeUsed`, `SFX_BinFull`, `SFX_BinEmptied`, `SFX_BinContaminated`, `SFX_BinCleaned`,
  `SFX_Countdown`, `SFX_CountdownGo`, `SFX_ClockLow`, `SFX_TimeUp`, `SFX_LevelComplete`, `SFX_ChallengeOver`,
  `SFX_StarPop`, `SFX_AchievementUnlocked`.
- **1 Ambience file in `Assets/_Project/Audio/Ambience/`:** `AMB_TownDay.mp3` (5.07 s seamless daytime neighbourhood loop,
  played by `TownAmbienceView` in `MainMenu.unity`).
- **5 Per-Level Background Music tracks in `Assets/_Project/Audio/Music/ElevenLabs/` (Pass 2, 18 Dec 2026, ElevenLabs Starter paid plan, `compose_music` with `composition_plan` on `music_v2`, instrumental only, 60 s each, `ffmpeg loudnorm` `-15 LUFS` + micro edge fades, Streaming + Vorbis 0.7, gradual beat-drop intros):**
  - `MUS_MenuTown.mp3` — 104 BPM Direction A stylish jazzy-funk town groove (warm Rhodes, upright bass, gentle melodica lead, crisp laid-back jazz-hop drums).
  - `MUS_Level1_Campus.mp3` — 116 BPM Direction A (warm Rhodes & clean chords 0:00–0:15, then crisp Persona/Splatoon funk-jazz beat drops at 0:15; also Practice Room & fallback).
  - `MUS_Level2_Kitchen.mp3` — 120 BPM Direction B (playful Wurlitzer/synth motif 0:00–0:15, tight lo-fi indie breakbeat enters at 0:15, bright retro game lead rises at 0:32).
  - `MUS_Level3_GotongRoyong.mp3` — 124 BPM Hybrid A+B (snappy funk-Rhodes riff 0:00–0:13, crisp uplifting funk-breakbeat groove enters at 0:13).
  - `MUS_Challenge.mp3` — 132 BPM Direction B (tense clean synth-arp & bass pulse 0:00–0:13, then energetic Celeste/Splatoon indie breakbeat + synth lead kicks in at 0:13).
- Replaced Kenney SFX and MintoDog music archived in `Archive/2026-12-18_audio_kenney_mintodog/`; discarded earlier v2 `MUS_Gameplay.mp3` archived in `Archive/2026-12-18_audio_v2_gym_discards/`. In-game Credits (`CreditsTool.cs`, `MainMenu.unity`, both string tables) updated to credit ElevenLabs for SFX, ambience, and music.

## Developer Audio Preferences & Reusable Prompt Recipe (18 Dec 2026 — for Recreo & Future Games)

Keep these preferences whenever generating music or SFX for Recreo or any future indie game project by this developer:

- **Soundtrack taste (what clicks):**
  - Catchy, melodic **indie-game grooves** with a crisp rhythmic pulse that build focus and light adrenaline while fitting the game's art theme — distinct track per level/mode rather than reusing one gameplay loop everywhere.
  - **Direction A (Stylish Jazzy-Funk Game Groove — Persona / Splatoon feel):** warm Rhodes / electric piano, groovy upright or funk bass, playful melodica / clean lead, crisp laid-back jazz-hop or funk drums (104–116 BPM).
  - **Direction B (Indie Arcade Breakbeat — Celeste / Balatro feel):** crisp Wurlitzer or retro synth motif, tight lo-fi indie breakbeat, bright rising game lead (120–132 BPM).
  - **Hybrid A+B** works great for mid-to-late escalating levels (e.g., 124 BPM funk-Rhodes riff + uplifting breakbeat).
  - **Gradual build structure:** Start each gameplay track clean/normal for the first ~13–15 s (melody/chords only), then smoothly introduce the beat and bassline without overdoing it.
- **What to avoid (rejected directions):**
  - ❌ Cheesy upbeat ukulele / corporate marimba / "cozy stock" tracks.
  - ❌ Four-on-the-floor disco, house, techno, EDM, or spin-class/gym kicks.
  - ❌ Vocals, singing, or spoken lyrics in background music.
  - ❌ Music leaking across loading screens or menu music continuing into separate 3D tutorial scenes.
- **SFX & mixing taste:**
  - Crisp, tactile, **clicky** UI buttons (not soft/mushy pops).
  - Satisfying grab and drop/sort cues; **rising melodic pitch escalation** on consecutive hits/combos (Valorant-style Do–Re–Mi–Fa–Sol ramp on a dedicated pitched `AudioSource`).
  - Soft, low-volume footsteps (`~0.20` scale, sneaker-on-pavement tap, never loud clomps) + subtle daytime environment ambience behind town music.
  - **Pause low-pass muffle** (`22 kHz → 650 Hz` logarithmic sweep + `0.72×` volume on a dedicated child `MusicSource` so Pause UI clicks stay crisp), and gameplay music starting cleanly right after the `3-2-1-GO!` countdown ends.
- **Proven ElevenLabs `music_v2` technical recipe:**
  1. Call `create_composition_plan` first (0 credits) with 2–3 timed sections (clean intro → beat drop → bright lift) and explicit `negative_styles`: `["four-on-the-floor disco kick", "EDM", "house", "techno", "gym music", "ukulele", "corporate stock music", "vocals", "singing", "speech"]`.
  2. Call `compose_music` passing `composition_plan` — **do NOT pass `force_instrumental: true` together with `composition_plan`** (the API rejects that combination with HTTP 422); instead enforce instrumental-only via `[Instrumental ...]` section text + `"instrumental only"` in `positive_styles` + vocal exclusions in `negative_styles`.
  3. Normalize all tracks with `ffmpeg loudnorm` to `-15 LUFS` with short edge fades (`0.05 s`), audition every file before wiring, and import in Unity as `Streaming` + `Vorbis` quality `0.7` (`loadInBackground = true`).

## The stray cat (D116, 22 Dec 2026)

ElevenLabs text to sound (`eleven_text_to_sound_v3`), 8 credits each.

- `SFX_CatAppear.mp3` (0.80 s): "One short cheeky cat meow, a cartoon stray cat arriving to steal something, playful and mischievous, close and dry, no background noise, 0.8 seconds"
- `SFX_CatStopped.mp3` (0.68 s): "A startled cartoon cat: one very short surprised squeaky mrrow, then a light quick pop as he drops what he carried, funny and friendly, not in pain, dry, no background noise, 0.7 seconds"

## The tied bag (D117, 22 Dec 2026)

ElevenLabs text to sound (`eleven_text_to_sound_v3`), 8 credits each; silence trimmed and levels evened with ffmpeg.

- `SFX_BagLanded.mp3` (0.42 s): "A full plastic rubbish bag dropped on the ground: one soft heavy thump with a short plastic crinkle and a muffled clink inside, cartoon game sound, close and dry, no background noise, 0.6 seconds"
- `SFX_BagTapped.mp3` (0.27 s): "One very short crisp tug on a tied plastic bag, a quick crinkly rustle, tactile game interface sound, close and dry, no background noise, 0.5 seconds"
- `SFX_BagOpened.mp3` (0.80 s): "A tied plastic bag pops open: a light satisfying pop, then a quick plastic rustle and a few small light objects tumbling out, playful cartoon game sound, close and dry, no background noise, 1 second"

## The final rush (D119, 22 Dec 2026)

ElevenLabs text to sound (`eleven_text_to_sound_v3`), 4 takes at 8 credits each, the first one used; trimmed and lowered 4 dB with ffmpeg. The xylophone in the prompt did not come out.

- `SFX_FinalRush.mp3` (0.74 s): "Final rush signal in a playful cartoon game: two quick bright referee whistle chirps followed at once by a short rising wooden xylophone run, energetic and friendly, not harsh, close and dry, no voices, no background noise, 1.2 seconds"

## The careless passer-by (D120, 22 Dec 2026)

ElevenLabs text to sound (`eleven_text_to_sound_v3`), 8 credits a take; trimmed, faded and levelled with ffmpeg.

- `SFX_PasserBy.mp3` (1.35 s): "A careless person strolling past very close, humming two or three happy off-key notes to the music in their headphones, light flip-flop footsteps, playful cartoon game sound, close and dry, no words, no background noise, 1.5 seconds"
- `SFX_ItemThrown.mp3` (0.32 s): "A young woman tosses something away without looking: one short casual "hup" breath together with a quick light cartoon whoosh, playful game sound, close and dry, no words, no background noise, 0.6 seconds" (4 takes, the first used)
- `SFX_HitScreen.mp3` (0.46 s): "A piece of rubbish hits a glass window right in front of you: one short hollow plastic thunk against glass with a tiny squeak as it slides, funny cartoon game sound, glass does not break, close and dry, no background noise, 0.6 seconds"

## The tutorial's door (D126, 23 Dec 2026)

ElevenLabs text to sound (`eleven_text_to_sound_v3`), 2 takes at 8 credits each, the first one used; silence trimmed, compressed and levelled with ffmpeg (peak −4.5 dB).

- `SFX_DoorOpened.mp3` (0.78 s): "An old wooden door opens: a small iron latch clicks, then a short soft friendly wooden creak as it swings open, cartoon game sound, close and dry, no slam, no voices, no background noise, 1 second"

## The slow clap (D129, 25 Dec 2026 — [Antigravity])

ElevenLabs text to sound (`text_to_sound_effects`), 2 takes (first take came out near-silent at −52.7 dB and was discarded; second take used); silence trimmed and levelled to peak −4.0 dB with ffmpeg, imported `DecompressOnLoad` + `Vorbis` matching `SFX_Click.mp3`, wired into `AudioConfig.asset` → `clap`.

- `SFX_Clap.mp3` (0.18 s in Unity / 0.12 s trimmed body): "One single loud crisp human hand clap, palms slapping together once, close microphone, dry studio recording, sharp attack, short decay, no crowd, no applause, no reverb, no echo, no voices"
