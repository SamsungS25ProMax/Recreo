# 12. Decisions so far (summary of the 26 Nov 2026 brainstorm)

One page with what's been agreed or leaned towards. Details are in the linked files. Nothing here has been built yet. Decision numbers (from D76) are given when you approve a build, following `DEVELOPMENT_LOG.md` §A6.

## 1. Game direction
- **Recreo is now a 3D game** (the report title changed). 3D elements of any kind are allowed. → `01`, `04`
- **Core theme: *recreō* = restore.** The world gets cleaner when you sort well. → `03` C1
- **Encounter system:** walk (or, before beta, tap) around the menu town, find a dump, enter it to play the existing drag-and-drop level in its diorama, and the spot is restored when you reach the goal. → `10`
  - **Before beta: "Encounter Lite"** (tap a spot, the camera flies there with Cinemachine; no walking).
  - **After beta: walkable town** with a character.
- **Reuse proven genre mechanics** instead of inventing new ones (overworld → encounter, restoration loop, star-gated hub, push-your-luck, rush waves…). → `10` Part 1

## 2. Camera
- **Isometric / top-down follow camera** at a fixed three-quarter angle (the style of top-down action and survival games). **Not first- or third-person.**
- Reasons:
  1. **Tap-to-move on phones**, with no virtual joystick and no camera control (virtual gamepads performed worst in Zaman & MacKenzie, 2013; position control beat velocity control in Teather & MacKenzie, 2014).
  2. **Hides the unfinished backs and sides** of the dioramas, which were built for one camera.
  3. **Performs well:** a fixed angle limits how much of the town is on screen at once.
  4. Keeps the player's effort on sorting, not camera handling (✅ Plass et al., 2015).
- Sources: `06` §5.

## 3. Hardware target
- **Entry-level gaming desktop + mid-range Android and above.** 30 fps is the safe target on mid-range; 60 fps is an option (D73).
- **Justify it as accessibility/inclusion** (reach students and lower-income households).
- **Drop the claim** that "people unmotivated to recycle tend to have less money". The research doesn't support it (Rousta et al., 2020 meta-analysis: income r = 0.02, not significant). Sources and suggested wording: `06` §4.
- Test on a borrowed mid-range phone; your measured phone is a flagship. → `09`

## 4. Asset sourcing
- **Low-poly downloads from Sketchfab are allowed**, alongside Blender-built assets and CC0 sources. → `11` §E
- **Prefer the original FBX** download over the auto-converted GLB/glTF.
- **Save CC-BY credits** for every download (in-game credits + report appendix).
- **Downloads go in `Assets/ThirdParty/<Name>/`** with a `LICENSE` and a `SOURCE.md`.
- **Claude Code with the Funplay Unity MCP can place FBX files into scenes** (editor-first rules still apply: saved scene objects/prefabs, no hand-edited `.unity`/`.prefab` files).
- First download inspected: **Free Low Poly Forest by purepoly (CC BY 4.0)**. → `11` §E2

## 5. Sources rule
- Any feature described as motivating or educational needs a reason with a source; any real-world fact shown in the game needs a source. Master list: `06`.
- Where a source couldn't be opened online it is marked 🔎 (check before citing).

## 6. Still open
See `08_Open_Questions.md`: Path 1 vs Path 2 (when gameplay goes fully 3D), the beta date, restore vs degrade, contamination rules, humour tone, the "when in doubt" option, which 3D ideas come first, new levels, and citing games.
