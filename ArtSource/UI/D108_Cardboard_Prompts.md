# D108: the crumpled cardboard UI, prompts for Nano Banana 3 (16 Dec 2026)

**Agreed with the developer on 16 Dec 2026:**
- The pictures are **neutral grey** and Unity tints them: green, blue, red and kraft as today.
- Small pieces go **several to a sheet**, which Claude cuts with a script. Each big card gets **its own image**.
- **No dashed cut line.**
- **In scope:** buttons, cards and panels, the HUD chips and badges, the title plates, and the light paper pieces
  (as crumpled paper).
- **Not changed:** the chalkboard skill check (pips, needle, key cap, hub, coin), the sliders, the dark tooltips
  (Hold to skip, the item name bubble, the achievement toast), the bins' glow and the Recycling Guide's selected frame,
  and its bin pill.

**One picture per size, never stretched** (the developer's rule, 13 Dec). Two cards share a picture only where their
proportions match within 1.5 %: the picture is then scaled evenly, not stretched. All the square buttons (88 to 112,
the Recycling Guide's tabs, the two Settings tick boxes) share one square. Two kinds of piece grow with their word
today, so they come in fixed widths and the game picks the smallest one that fits: the title plates (four widths) and
the main menu's hover labels (three widths).

## Sheet A, take 1, and why every prompt now comes with a layout guide

The first sheet A (`D108/D108_A_Buttons_take1.jpg`, 16 Dec) looks right:
- It is true grey: chroma about 0.016, with a median brightness of 0.91–0.92.
- The creases sit at the ends and the middle is calm.
- It keys cleanly off the magenta.
- It tints well in all four colours (Claude's preview with the marker words and icons).

But **11 of its 13 buttons came out 8–14 % too tall**. Only the 270 × 150 tile, the square and the 270 × 110 button
were within 5 %. The developer chose a retake over widening each button's middle (16 Dec).

So the prompts no longer rely on words alone for the proportions:
- **Picture 1, the layout guide:** `D108/Layout_<name>.png`, made by `ArtSource/UI/make_d108_layouts.ps1`. Flat grey
  shapes at the exact proportions, on the magenta, where each piece goes.
- **Picture 2, the look:** take 1 of sheet A, so every piece matches the look the developer has already seen. The
  paper sheet (D) uses only the guide.

**Take 2 of sheet A** (`D108/D108_A_Buttons_take2.jpg`, 16 Dec) was drawn over the guide. It has the same look
(picture 2 asked for it) and much closer proportions:
- 6 of 13 buttons are within 3 %.
- The rest are 3.3–5.4 % too tall, and the small 240 × 74 button is 7.5 % too tall.
- The creases still repeat from button to button, although the prompt asked for variety.

The reason: Nano Banana draws each outline and the bottom band about 3 px outside the guide's line (+6 px wide and
+6.5 px tall on average). Since 16 Dec the guides allow for this: each shape is drawn 6 px narrower and 7 px shorter
(`-ShrinkW` / `-ShrinkH` in the script).

**The developer chose take 2 for sheet A (16 Dec).** The creased ends of each button stay exactly as drawn, scaled
evenly, and only the plain middle takes up what is left: 2–5 %, or 7.5 % on the 240 × 74 button. Take 1 stays as
picture 2, the look to copy, for the other 12 pictures.

**Sheet A is in the game (16 Dec, Iteration 82).** `cut_d108_sheet.ps1` cut take 2 into
`Assets/_Project/Art/UI/Cardboard/Cb_Button_<W>x<H>.png` and `Cb_Button_Square.png` (1.5 × the game size), and
Recreo → Tools → UI kit → Crumpled cardboard buttons (D108) put them on every button and tick box. The developer
accepted the look ("Looks good").

**Sheets B–E and Cards 1–8 are in the game (18 Dec, Iteration 83 — Antigravity).** All twelve remaining images were
generated with Nano Banana over the guides above (with take 1 of sheet A as picture 2, except paper sheet D), saved in
`ArtSource/UI/D108/`, and cut with `cut_d108_sheet.ps1` into 32 PNGs in `Assets/_Project/Art/UI/Cardboard/` (all pieces
0.0–4.0 % off, zero skipped). `CrumpledCardboardTool` (now *Crumpled cardboard UI (D108)*) and `CrumpledWidthPicker`
wired them across all 10 prefabs and 4 scenes, and the developer accepted the look on 18 Dec. Note:
`D108_Card_Report.jpg` (`Cb_Card_540x940`) keeps a faint inner border line from its first take (image-gen hit 429 quota
on retry); re-generating that one card and re-running the cutter will replace it cleanly whenever needed.

**When another picture arrives:** save it in `D108/` under its name in the table below, then cut it with the same
script, giving the sizes in row order (top to bottom, left to right, as in its layout guide), for example:

```
powershell -ExecutionPolicy Bypass -File ArtSource/UI/cut_d108_sheet.ps1 -Sheet ArtSource/UI/D108/D108_C_TitlePlates.jpg -Kind Plate -Sizes 1254x132,924x132,863x253,660x132,462x132
```

The script prints each piece's error and skips any piece more than 8 % off (ask for a retake past 7.5 %). A big card
alone is one piece: `-Sizes 1100x940`. The tool then needs a step for that kind (chips, plates, paper and cards sit on
different objects from the buttons): see `GAME_SYSTEMS.md` §10.23.

## How to run them

1. In Google Flow, choose Nano Banana 3 at the highest resolution. Add **picture 1** (the guide) and, where the table
   says so, **picture 2** (`D108/D108_A_Buttons_take1.jpg`). Paste the prompt, and set the frame to the guide's shape
   (in the table).
2. Save the result in `ArtSource/UI/D108/` under the file name in the table, in any format.
3. **Sheet A first** (the retake). Claude measures it and shows the preview again before you spend the other 12.

What Claude does with each one:
- Cuts each piece off the magenta.
- Checks its proportions. If a piece is still more than about 3 % off, Claude asks again rather than stretch it.
- Fits each piece to its exact size and imports it as a sprite.
- Tints it in Unity.

| # | Save as | Picture 1 (guide) | Picture 2 | Frame |
|---|---|---|---|---|
| A | `D108_A_Buttons` | `Layout_A_Buttons.png`: 13 buttons, every rectangle size and the square | take 1 | 16:9 |
| B | `D108_B_ChipsBadges` | `Layout_B_ChipsBadges.png`: the achievement and leaderboard rows; the score, level and timer chips; the Rank up and New best badges; the hover labels in 3 widths | take 1 | 16:9 |
| C | `D108_C_TitlePlates` | `Layout_C_TitlePlates.png`: the title plates in 4 widths and the main menu's tall plate | take 1 | 16:9 |
| D | `D108_D_Paper` | `Layout_D_Paper.png`: the fact panel, the nickname box, the tutorial bubble, the hint banner, the mistakes list | none | 16:9 |
| E | `D108_E_SmallCards` | `Layout_E_SmallCards.png`: How to Play's category card, the Recycling Guide's card, the item card, the tutorial door sign | take 1 | 16:9 |
| 1 | `D108_Card_Results` | `Layout_Card_Results.png` (1100 × 940) | take 1 | 1:1 |
| 2 | `D108_Card_Report` | `Layout_Card_Report.png` (540 × 940) | take 1 | 9:16 |
| 3 | `D108_Card_Nickname` | `Layout_Card_Nickname.png` (1000 × 720) | take 1 | 4:3 |
| 4 | `D108_Card_Wide` | `Layout_Card_Wide.png` (1240 × 740; also the pause menu's settings card, 1000 × 600) | take 1 | 16:9 |
| 5 | `D108_Card_Confirm` | `Layout_Card_Confirm.png` (1000 × 540; also the Recycling Guide's detail popup, 1240 × 680) | take 1 | 16:9 |
| 6 | `D108_Card_Spot` | `Layout_Card_Spot.png` (980 × 560) | take 1 | 16:9 |
| 7 | `D108_Card_Pause` | `Layout_Card_Pause.png` (720 × 800) | take 1 | 1:1 |
| 8 | `D108_Card_Feedback` | `Layout_Card_Feedback.png` (640 × 480) | take 1 | 4:3 |

Sizes are in the game's UI units (the canvas is 1920 × 1080). The guides draw each piece at 1.2–2 times that size.

## Sheet A: buttons (the retake)

```
Picture 1 is a layout guide: 13 flat grey shapes on a magenta background. Redraw it as a finished sprite sheet by turning every grey shape into a blank, gently crumpled cardboard button. Keep each shape's exact outline, width, height and position: do not move, resize, stretch, add or remove any shape. The thin edge outline and the darker band along the bottom edge sit inside each shape's outline, not outside it.
Picture 2 shows the look to copy: soft creases and small wrinkles near the two ends, a calm and flatter middle, slightly uneven hand-cut edges, a thin darker outline and a slightly darker band along the bottom edge, all in light grey. Vary the creases a little from button to button.

Style: stylised 2D game UI art, hand-illustrated, not a photograph; gently crumpled cardboard, not too realistic. Completely greyscale: neutral very light grey, almost white, with soft mid-grey shading in the creases; no colour at all. Flat, even lighting and low contrast, so that text placed on top stays easy to read. No text, no letters, no icons, no dashed lines, no tape, no stains, no holes, no drop shadow. Background: keep the perfectly flat solid magenta (#FF00FF) of picture 1, with nothing else on it.
```

## Sheet B: chips, badges, hover labels and list rows

```
Picture 1 is a layout guide: 10 flat grey shapes on a magenta background. Redraw it as a finished sprite sheet by turning every grey shape into a blank, gently crumpled cardboard piece. Keep each shape's exact outline, width, height and position: do not move, resize, stretch, add or remove any shape. The thin edge outline and the darker band along the bottom edge sit inside each shape's outline, not outside it. The two long thin strips at the top stay long and thin. Smaller and thinner pieces have fewer and smaller creases.
Picture 2 shows the look to copy: soft creases and small wrinkles near the ends, a calm and flatter middle, slightly uneven hand-cut edges, a thin darker outline and a slightly darker band along the bottom edge, all in light grey.

Style: stylised 2D game UI art, hand-illustrated, not a photograph; gently crumpled cardboard, not too realistic. Completely greyscale: neutral very light grey, almost white, with soft mid-grey shading in the creases; no colour at all. Flat, even lighting and low contrast, so that text placed on top stays easy to read. No text, no letters, no icons, no dashed lines, no tape, no stains, no holes, no drop shadow. Background: keep the perfectly flat solid magenta (#FF00FF) of picture 1, with nothing else on it.
```

## Sheet C: title plates

```
Picture 1 is a layout guide: 5 flat grey shapes on a magenta background. Redraw it as a finished sprite sheet by turning every grey shape into a blank, gently crumpled cardboard signboard plate for a game title. Keep each shape's exact outline, width, height and position: do not move, resize, stretch, add or remove any shape. The thin edge outline and the darker band along the bottom edge sit inside each shape's outline, not outside it.
Picture 2 shows the look to copy: soft creases and small wrinkles near the ends, a calm and flatter middle, slightly uneven hand-cut edges, a thin darker outline and a slightly darker band along the bottom edge, all in light grey.

Style: stylised 2D game UI art, hand-illustrated, not a photograph; gently crumpled cardboard, not too realistic. Completely greyscale: neutral very light grey, almost white, with soft mid-grey shading in the creases; no colour at all. Flat, even lighting and low contrast, so that text placed on top stays easy to read. No text, no letters, no icons, no dashed lines, no tape, no stains, no holes, no drop shadow. Background: keep the perfectly flat solid magenta (#FF00FF) of picture 1, with nothing else on it.
```

## Sheet D: paper (picture 1 only)

```
Picture 1 is a layout guide: 5 flat grey shapes on a magenta background. Redraw it as a finished sprite sheet by turning every grey shape into a blank sheet of plain paper that was crumpled and then smoothed flat again. Keep each shape's exact outline, width, height and position: do not move, resize, stretch, add or remove any shape.

Style: stylised 2D game UI art, hand-illustrated, not a photograph; not too realistic. Soft creases and fine wrinkles, slightly rough edges, a thin soft grey outline around the edge, a thin sheet with no visible thickness. No lines, no grid, no folds into shapes. Completely greyscale: neutral very light grey, almost white, with soft light-grey shading in the creases; no colour at all. Flat, even lighting and low contrast, so that text placed on top stays easy to read. No text, no letters, no icons, no dashed lines, no tape, no stains, no holes, no drop shadow. Background: keep the perfectly flat solid magenta (#FF00FF) of picture 1, with nothing else on it.
```

## Sheet E: small cards

```
Picture 1 is a layout guide: 4 flat grey shapes on a magenta background. Redraw it as a finished sprite sheet by turning every grey shape into a blank, gently crumpled cardboard card. Keep each shape's exact outline, width, height and position: do not move, resize, stretch, add or remove any shape. The thin edge outline and the darker band along the bottom edge sit inside each shape's outline, not outside it. Pictures and text will sit on these cards, so the creases stay mostly near the edges and corners and the middle is calmer and flatter.
Picture 2 shows the look to copy: soft creases and small wrinkles, slightly uneven hand-cut edges, a thin darker outline and a slightly darker band along the bottom edge, all in light grey.

Style: stylised 2D game UI art, hand-illustrated, not a photograph; gently crumpled cardboard, not too realistic. Completely greyscale: neutral very light grey, almost white, with soft mid-grey shading in the creases; no colour at all. Flat, even lighting and low contrast, so that text placed on top stays easy to read. No text, no letters, no icons, no dashed lines, no tape, no stains, no holes, no drop shadow. Background: keep the perfectly flat solid magenta (#FF00FF) of picture 1, with nothing else on it.
```

## Cards 1–8: one image each

The prompt is the same for all eight. Only picture 1 changes: use the card's own guide from the table above.

```
Picture 1 is a layout guide: one flat grey shape on a magenta background. Redraw it as a finished picture by turning the grey shape into one blank, gently crumpled cardboard card. Keep the shape's exact outline, width, height and position: do not move, resize or stretch it, and add nothing. The thin edge outline and the darker band along the bottom edge sit inside the shape's outline, not outside it. Text and buttons will sit on this card, so the creases stay mostly near the edges and corners and the middle is calmer and flatter.
Picture 2 shows the look to copy: soft creases and small wrinkles, slightly uneven hand-cut edges, a thin darker outline and a slightly darker band along the bottom edge, all in light grey.

Style: stylised 2D game UI art, hand-illustrated, not a photograph; gently crumpled cardboard, not too realistic. Completely greyscale: neutral very light grey, almost white, with soft mid-grey shading in the creases; no colour at all. Flat, even lighting and low contrast, so that text placed on top stays easy to read. No text, no letters, no icons, no dashed lines, no tape, no stains, no holes, no drop shadow. Background: keep the perfectly flat solid magenta (#FF00FF) of picture 1, with nothing else on it.
```

## Where each size is used (from the scenes and prefabs, 16 Dec 2026)

| Size | Used by |
|---|---|
| 560 × 150 | Main menu: Play (green), How to Play (blue) |
| 520 × 130 | Spot card: Enter (town and sky island) |
| 440 × 110 | Settings: Malay and English (they swap green and kraft) |
| 400 × 110 | Confirm card: Confirm (red), Cancel |
| 370 × 110 | Settings: Progress (kraft), Scores (red) |
| 340 × 120 | Pause card: Resume (green), Restart (blue), Settings, End (red) |
| 320 × 110 | Nickname card: Save (green), Skip |
| 300 × 110 | The pause menu's settings card: Back |
| 300 × 100 | How to Play: Tutorial (green) |
| 270 × 150 | Main menu after Level 3: Journey (green), Challenge |
| 270 × 110 | Results: Menu, Retry (blue), Next (green) |
| 240 × 74 | Tutorial bubble: Next (green) |
| Square | HUD: Pause, Freeze (110); the Back buttons (112); Recycling Guide tabs (100); Quit and the close buttons (88–90); Settings tick boxes (64) |
| 416 × 114, 301 × 114, 182 × 120 | HUD chips: score, level, timer |
| 290 × 100, 230 × 72 | Results badges: Rank up (green), New best (gold) |
| 350 / 250 / 150 × 50 | Main menu hover labels (the game picks the width) |
| 1400 × 70, 1200 × 70 | Achievement row, leaderboard row |
| Plates 1254 / 924 / 660 / 462 × 132, 863 × 253 | Screen and panel titles (the game picks the width); the main menu's plate |
| Paper 980 × 180 | Results: fact panel |
| Paper 640 × 110 | Nickname box |
| Paper 620 × 350 | Tutorial bubble (practice room and sky island) |
| Paper 560 × 260 | Hint banner |
| Paper 480 × 560 | Results: mistakes list |
| 400 × 470 | How to Play: category cards |
| 230 × 272 | Recycling Guide: item card |
| 190 × 190 | Item card (How to Play's example) |
| 250 × 74 | Tutorial: the door's sign |
