# Recreo game update: six item swaps, Blender item pictures, and removing the contamination rate

Date: 24 October 2026
For: Claude Code with Funplay Unity MCP, working in the Recreo Unity project (`D:\Recreo\Recreo`)
Version: content-only change. Don't bump the version for this alone; if it ships together with the v1.4 update (`GAME_UPDATE_2026-10-22.md`), it's part of v1.4.

Read `UNITY_ARCHITECTURE.md`, `GAME_SYSTEMS.md` and `DEVELOPMENT_LOG.md` first. **Before changing anything, reply with a short plan** (assets to delete, create and edit, text keys, tests) and wait for the developer's OK. Work in small steps and check each one in Play Mode. **Don't commit or push**: the developer does that. When done, update the logs as described in section 7.

This update is independent of `GAME_UPDATE_2026-10-19.md` and `GAME_UPDATE_2026-10-22.md`. It can go before or after them.

---

## 1. Why (decision D42)

The supervisor asked for a content check of all 36 items against published sources. Six items either went against a source or had no source, so they are replaced by items a source names. The new items sit in the **same level and the same slot** as the ones they replace.

| # | Old id (remove) | New id | Item (EN) | Item (BM, draft) | Bin | ★ tricky | Source |
|---|---|---|---|---|---|---|---|
| 9 (L2) | `milk_carton` | `plastic_milk_bottle` | Plastic milk bottle | Botol susu plastik | **Plastic & Metal** (was Paper) | ★ | Teh (2020): HDPE "white milk bottles" are recyclable |
| 23 (L3) | `aerosol_can` | `fruit_tray` | Clear plastic fruit tray | Dulang buah plastik | Plastic & Metal | ★ (was not) | Teh (2020): PET "food trays" are recyclable |
| 31 (L3) | `receipt` | `used_paper_towel` | Used paper towel | Tuala kertas terpakai | General Waste | ★ | Teh (2020): paper towels are residual waste; Luo et al. (2019): people wrongly put paper towels in the paper bin |
| 33 (L3) | `broken_mirror` | `dirty_food_container` | Dirty food container | Bekas makanan kotor | General Waste | ★ | Razali et al. (2019): dirty or contaminated waste is residual |
| 34 (L3) | `broken_ceramic_plate` | `disposable_diaper` | Disposable diaper | Lampin pakai buang | General Waste | — (was ★) | Razali et al. (2019): disposable diapers are residual |
| 36 (L3) | `chip_packet` | `plastic_cutlery` | Disposable plastic spoon and fork | Sudu dan garpu plastik | General Waste | ★ | Teh (2020): polystyrene disposable cutlery is not generally recycled |

Result: the tricky count stays **0 / 3 / 7** (10 in total), so `tricky_master` (Sharp Eye) and the report's Table 3.3 don't change. Level 2's bins become Paper 3 items, Plastic & Metal 5, Glass 4 (was 4 / 4 / 4). Level 3 still has 18 items.

New look-alike pairs in Level 3: plastic food container (rinsed) vs **dirty food container** vs styrofoam box; **used paper towel** vs paper bag and magazine; **plastic cutlery** and **fruit tray** vs the other plastics. The old pair "glass bottle vs broken mirror" is gone.

---

## 2. Item data

For each row in section 1:

1. Delete `Assets/_Project/Data/Items/Item_<old id>.asset`.
2. Create `Item_<new id>.asset` (`WasteItemData`): `id` = new id, `category` = the bin, `isTricky` = ★, `icon` = see section 4.
3. Put the new item in the same place the old one was in `Levels/Level_2.asset` or `Levels/Level_3.asset`, and in `Config/WasteItemCatalog.asset` (level order, which is also the Recycling Guide order and the Challenge pool).
4. Search the project for each old id (scripts, tests, scenes, prefabs, string tables) and remove or replace every reference.

---

## 3. Text (both string tables)

Remove `item.<old id>` and `item.<old id>.hint` for the six old items. Add:

| Key | Malay (draft, developer to check) | English |
|---|---|---|
| `item.plastic_milk_bottle` | Botol susu plastik | Plastic milk bottle |
| `item.plastic_milk_bottle.hint` | Ini botol plastik, bukan kotak kertas. Bilas dahulu. | It's a plastic bottle, not a paper carton. Rinse it first. |
| `item.fruit_tray` | Dulang buah plastik | Clear plastic fruit tray |
| `item.fruit_tray.hint` | Dulang makanan plastik jernih boleh dikitar semula. | Clear plastic food trays can be recycled. |
| `item.used_paper_towel` | Tuala kertas terpakai | Used paper towel |
| `item.used_paper_towel.hint` | Kertas yang kotor dan basah tidak boleh dikitar semula. | Dirty, wet paper can't be recycled. |
| `item.dirty_food_container` | Bekas makanan kotor | Dirty food container |
| `item.dirty_food_container.hint` | Sisa makanan di dalamnya menghalang ia dikitar semula. | Food left inside stops it from being recycled. |
| `item.disposable_diaper` | Lampin pakai buang | Disposable diaper |
| `item.disposable_diaper.hint` | Lampin terpakai ialah sisa am. | Used diapers are general waste. |
| `item.plastic_cutlery` | Sudu dan garpu plastik | Disposable plastic spoon and fork |
| `item.plastic_cutlery.hint` | Sudu dan garpu pakai buang biasanya tidak dikitar semula. | Disposable cutlery is usually not recycled. |

**Change the Glass bin's guide sentence** (it mentions items that are no longer in the game):

| | Malay | English |
|---|---|---|
| Now | Botol dan balang kaca boleh dikitar semula. Cermin dan pinggan pecah tidak boleh. | Glass bottles and jars can be recycled. Broken mirrors and plates cannot. |
| New | Botol dan balang kaca yang kosong boleh dikitar semula. | Empty glass bottles and jars can be recycled. |

Check the other three bin sentences and How to Play for any mention of the removed items (mirror, plate, receipt, chip packet, aerosol, milk carton) and remove it.

---

## 4. Item pictures: the Blender renders

All 36 items are now modelled in Blender and rendered as 512 × 512 transparent PNGs in `D:\Blender Asset\Recreo\Renders\Item_<id>.png` (the six new ones are added there on 24 Oct). They replace the Wikimedia placeholder photos.

1. Copy all 36 `Item_<id>.png` files into a new folder `Assets/_Project/Art/Items/` (not `Art/Placeholder/`). Import as Sprite (2D and UI), no mipmaps, max size 512, alpha is transparency.
2. Set every `WasteItemData.icon` to its render.
3. Delete the 36 photos in `Art/Placeholder/Items/` once no item points at them. This also removes the CC BY and CC BY-SA credit requirement for the items (the three CC0 background photos stay until the final backgrounds).
4. Check in Play Mode that the renders look right on the item cards: transparent edges, not too small inside the card (the items fill about 80 % of the render), readable on the three backgrounds and in the Recycling Guide.
5. **Bins:** the four bins are modelled in `D:\Blender Asset\Recreo\recreo_bins_v2.blend` (labels and colours checked) and exported as `D:\Blender Asset\Recreo\FBX\Bins_v2\Bin_PAPER.fbx`, `Bin_PLASTIC_METAL.fbx`, `Bin_GLASS.fbx` and `Bin_GENERAL.fbx`. Using them in the game (rendered bin sprites, or the 3D models with the lid opening on `LidHinge`) is a **separate step**: ask the developer before changing the bins. Don't use the old `recreo_bins.blend` or the old `Bin_GENERAL.fbx` in the main folder.

---

## 5. Remove the contamination rate (decision D44)

The developer decided to remove the contamination rate (M1) from the game: it felt unnecessary, and the supervisor pointed out that wrong drops ÷ all drops measures mistakes in the game, not real contamination. The report (Chapters 1 to 3, 24 Oct) no longer mentions it.

1. **Results screen:** remove the contamination line and its note from `ResultsView` / `UI_ResultsPanel.prefab`. The card keeps the items score, the time bonus, the total, "Missed", the stars and the fact. Close the gap it leaves so the card still looks balanced.
2. **Challenge end-of-run screen:** remove the contamination line. It keeps the score, the best score (and the new-record message), the first-try count, the missed items and the fact.
3. **Code:** delete the `Contamination` model (wrong ÷ all drops) and anything that only feeds it. Keep counting wrong drops only if another feature still needs them (check first; achievements and stars use first-try accuracy, not wrong drops). Remove its fields from `LevelResult` / `ResultsDisplay` if nothing else reads them.
4. **Text:** remove the contamination keys and the note from both string tables (Malay and English).
5. **Tests:** delete the contamination tests; all others must still pass.
6. **Bin contamination meter (D39, from `GAME_UPDATE_2026-10-22.md` section 4):** it is **already in the game**. **Remove it too** (developer's decision, 24 Oct): delete the meter from each bin on the gameplay and Challenge screens, its script and any prefab or UI parts it added, its text keys in both string tables, and its tests. The bins should look and behave as they did before the meter was added. Check Journey and Challenge in Play Mode afterwards.

---

## 6. Tests

- `ContentTests`: update the expected item ids and tricky items (still 10). Every item still in exactly one level, every item has text and a picture, catalog in level order.
- Any test that names an old id: change it to the new one.
- All remaining tests must still pass. Play Level 2 and Level 3 once each, and one Challenge run, and open the Recycling Guide. Check that the results card and the Challenge end screen have no contamination line and no empty gap.

---

## 7. Update the logs when done

**`DEVELOPMENT_LOG.md`:**
- §A6: add **D42** (24 Oct 2026): "Six items replaced after the supervisor's content check, each named in a source: milk carton → plastic milk bottle (now Plastic & Metal), aerosol can → clear plastic fruit tray, receipt → used paper towel, broken mirror → dirty food container, broken ceramic plate → disposable diaper, chip packet → disposable plastic spoon and fork. Tricky items stay 0 / 3 / 7. Sources: Teh (2020), Luo et al. (2019), Razali et al. (2019). Glass guide sentence updated."
- §A6: add **D43** (24 Oct 2026): "Item pictures are 3D models made in Blender 4.4.3 and rendered as 2D sprites. Replaces the AI-generated images planned in D19 for the 36 items (backgrounds, buttons and icons are still 2D). Placeholder item photos removed." Mark D19 as changed by D43 for the items.
- §A7 waste item list: replace the six rows, remove the ⚠ marks that no longer apply, update the Glass sentence and the look-alike pairs.
- §A8: the item-sprite row → Tool: Blender 4.4.3, Final, done; remove the placeholder item photo table (keep a note that it existed until 24 Oct); add Blender to §A1 software.
- §A6: add **D44** (24 Oct 2026): "Contamination rate (M1) removed from the results screen and the Challenge end screen, after the supervisor's review and the developer's decision. It measured mistakes in the game, not real contamination." Mark M1 as removed. Mark D39 (bin contamination meter) as removed too.
- §A3 iteration log: one line for this update.

**`GAME_SYSTEMS.md`:** §5.11 (pictures are the Blender renders in `Art/Items/`), the item list wherever it appears, the Glass sentence, and remove §5.9 (contamination rate) and every other mention of it.

**`REPORT_CHANGES.md`:** add one row: "Chapter 1 1.2, Chapter 3 Level and Scoring Design and Asset List: the broken mirror example is gone; use the rinsed vs dirty food container instead. Chapter 3 Game Concept: the example items still exist." And a second row: "Contamination rate removed from the game (D44) and from Chapters 1 to 3 (Ch1 v5.7, Ch2 v1.7, Ch3 v1.7, 24 Oct)."

Then tell the developer to copy the updated `DEVELOPMENT_LOG.md`, `GAME_SYSTEMS.md` and `REPORT_CHANGES.md` into `C:\Users\amiru\Desktop\CSP650 Chapter 1, 2 and 3 fix`.
