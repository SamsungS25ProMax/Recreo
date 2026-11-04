# Prompt: Recreo bins v3 (logos, polish, dirty and full versions)

Paste everything under "PROMPT" into Claude with Blender connected (Blender MCP:
`claude mcp add blender uvx mcp-for-blender`, then in Blender press N → MCP for Blender → Start server; or the Blender
add-on you used for the items). Open `BlenderSource/Recreo3DAssets/recreo_bins_v2.blend` first and **save a copy as
`recreo_bins_v3.blend`** so v2 stays untouched. Written 4 Nov 2026 for decision D64 (full bins) and the low-res
"Recreo Pixel Cel" look (D61).

After it is done, bring the bins into Unity (Claude in Unity can do this for you):
1. Copy the 12 FBX files (and any new textures) into `Assets/_Project/Art/Models/Bins/` (textures next to them).
2. In `Assets/_Project/Data/Config/CategoryCatalog.asset`, set each bin's **Bin Model** (clean), **Bin Model Dirty**
   and **Bin Model Full**.
3. Run **Recreo → Tools → Rebuild main menu bin rigs** with the MainMenu scene open, and re-render the bin stills.

---

## PROMPT

You are editing the four 3D wheelie bins of **Recreo**, a waste-sorting game about Malaysia's four recycling bins.
The open file is `recreo_bins_v3.blend` (a copy of `recreo_bins_v2.blend`). Work step by step, render a check image
after each bin, and show it to me before moving on.

### The bins as they are (don't break these)
- Four roots: `Bin_PAPER` (blue body, light-blue label panel), `Bin_PLASTIC_METAL` (orange, yellow panel),
  `Bin_GLASS` (brown/tan, green panel), `Bin_GENERAL` (grey, blue-grey panel). About 0.62 × 0.72 × 0.94 m, base at
  z = 0, root at the origin.
- Each bin has 18 mesh parts, a **`<NAME>_LidHinge` empty** the lid is parented to (the game opens the lid by
  rotating it about −110° on X, so the lid must stay its child and the hinge must stay where it is), and a title text
  on the label panel. The game hides the title and shows its own name tag, so the **centre of the label panel must
  stay clear for the name tag**; the logo goes **above** it (upper third of the panel).
- **Keep:** object names and their `<NAME>_` prefixes, the hierarchy, pivots, the size, the body and panel colours,
  matte materials (glossy flat faces render pure white in the game), and the lid closed (`lid_open` = 0).

### 1. A logo on each bin
Model a simple, bold logo on the label panel of each bin, as a separate slightly raised mesh (1–2 mm) named
`<NAME>_Logo`, parented to the label panel, white or very dark so it contrasts with the panel:
- **PAPER:** a stack of two sheets or a folded newspaper.
- **PLASTIC_METAL:** a bottle and a drink can side by side.
- **GLASS:** a bottle and a jar.
- **GENERAL:** a tied rubbish bag.
Add the three-chasing-arrows recycling symbol small above the logo on PAPER, PLASTIC_METAL and GLASS (not on
GENERAL, which isn't recycled). Shapes must be **flat and chunky**: the game shows the bins small and pixelated
(about 120 × 150 screen pixels), so thin lines and small gaps will disappear. No words in the logos.

### 2. Polish (all four bins, same treatment)
- Bevel the hard edges a little (2–4 mm, 2 segments) and use smooth shading with *Auto Smooth* / *Smooth by Angle*
  (about 40°) so flat faces stay flat and rounded parts look smooth.
- Make the wheels and the lid hinge read better: a hub cap on each wheel, a visible hinge bar.
- A slightly darker rim around the lid and a subtle moulded line around the body, as on real Malaysian wheelie bins.
- Keep the polygon count reasonable (under about 6,000 faces per bin) and the materials matte (roughness ≥ 0.6).

### 3. A dirty version of each bin
Duplicate each finished bin into `Bin_<NAME>_Dirty` (same hierarchy and names with `_Dirty` only on the root, so the
game finds `LidHinge` and the title the same way). Make it look used but not disgusting:
- brownish stains and drips running down from under the lid; grime around the base and wheels; a few smudges on the
  label panel. Use a dirt texture or vertex colours mixed into the existing colours;
- the logo stays readable.

### 4. A full version of each bin
Duplicate the dirty bin into `Bin_<NAME>_Full`:
- rubbish overflowing from the top: a few simple items that suit the bin (Paper: crumpled paper and a box corner;
  Plastic & Metal: bottles and cans; Glass: bottles; General: tied bags), and a black bag edge hanging over the rim;
- the **lid lifted a little** (rotate `LidHinge` about −20° on X, so it rests on the rubbish), keeping the lid a
  child of the hinge;
- the overflow must stay inside the lid-open framing: no more than about 15 cm above the closed lid.

### 5. Export
For each bin, export three FBX files to `FBX/Bins_v3/` with the **same settings as v2**: selected objects only, Empty
+ Mesh, FBX Units Scale, **bake space transform OFF**, forward −Z, up Y, modifiers applied, smoothing Face, textures
copied and embedded. Convert the title text to a temporary mesh `<NAME>_Title_Mesh` for the export, as in v2.
Names: `Bin_<NAME>.fbx`, `Bin_<NAME>_Dirty.fbx`, `Bin_<NAME>_Full.fbx` (12 files).

### 6. Checks before you finish
- Render each of the 12 bins from the front, a little from above (the game's view), at 512 × 512 with a transparent
  background, into `Renders/Bins_v3/`, and show me a contact sheet.
- Confirm for each file: the hinge name, the lid parented to it, the root at the origin, the size unchanged,
  the face count, and that the logo reads at 128 px wide.
- Update `BLENDER_ASSET_LOG.md` with a "Bins v3" section (what changed, the files, the face counts).
- Save `recreo_bins_v3.blend`. Don't touch `recreo_bins_v2.blend`.
