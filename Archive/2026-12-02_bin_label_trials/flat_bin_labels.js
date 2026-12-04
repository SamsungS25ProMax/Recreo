// Recreo bin labels v6 (2 Dec 2026): a flat, friendly icon on each bin's label with the bin's name printed under it
// (Malay large, English small, like Malaysia's real bins), the icon's outline in the bin's own (deep) colour. The developer turned down the voxel version (v5): "Don't make it voxel-like. A logo that look good
// ingame, not too commercial and not minecraft-looking ... maybe making the outline follow the bin colour?", then
// "Let's just add text label too, since trashbin have that, underneath the logo."
// Run with the Figma MCP's use_figma in the file "Recreo - Bin labels v4" (lERjqaZc2Sv4TrHQfMFYsl). It makes or replaces
// the components "BinLabel v6 A/<NAME>" (printed straight on the bin's colour: cream shapes, deep outline) and
// "BinLabel v6 B/<NAME>" (a cream decal with a rim in the bin's colour: shapes in the things' own colours, deep outline),
// 640 x 880 (the label panel's shape), in the section "Bin labels v6 (flat, 2 Dec 2026)". The chosen set is exported 1x
// as PNG over Assets/_Project/Art/Models/Bins/BinLabel_<NAME>.png (and BlenderSource/Recreo3DAssets/Textures/).
//
// Each icon is SVG (figma.createNodeFromSvg), drawn on the 640 x 880 canvas, then fitted into a 500 x 420 box in the
// upper part of the label; the names are Archivo ExtraBold / SemiBold, centred as one block round y 682. A Malay name
// too wide for 540 px breaks after its "&" (PLASTIK & / LOGAM) instead of shrinking. Colours are roles (o = outline, and one name per part), filled from the palette of the variant.

const LABELS = ['PAPER', 'PLASTIC_METAL', 'GLASS', 'GENERAL'];
const W = 640, H = 880, FIT_W = 500, FIT_H = 400, CX = 320, CY = 300, TEXT_W = 540, TEXT_MID = 682;
// the names, as in the string tables (category.<stem>): Malay, the game's default language, large; English small
const NAMES = {
  PAPER: ['KERTAS', 'PAPER'], PLASTIC_METAL: ['PLASTIK & LOGAM', 'PLASTIC & METAL'],
  GLASS: ['KACA', 'GLASS'], GENERAL: ['SISA AM', 'GENERAL WASTE'],
};
const CREAM = '#FBF6EA';
// the bin's body colour as it looks in the game (sampled from Art/Bins/Bin_*.png), a deep shade for outlines and a tint
const BIN = {
  PAPER: { body: '#49B1F9', deep: '#1E5FA8', tint: '#D3EAFC' },
  PLASTIC_METAL: { body: '#FE963B', deep: '#A8480A', tint: '#FFE3C8' },
  GLASS: { body: '#CCA886', deep: '#6B4220', tint: '#F2E6D8' },
  GENERAL: { body: '#9CA0A5', deep: '#2F3338', tint: '#E4E6E9' },
};
const NATURAL = {
  PAPER: { back: '#EDE7D8', sheet: '#FFFFFF', lines: '#8FBBEA', boxFront: '#D29A5A', boxTop: '#E6B97E', boxSide: '#B57D43', tape: '#F2DFAA', hole: '#6B4A2A' },
  PLASTIC_METAL: { bottle: '#BFE6F5', band: '#2F62B8', cap: '#2F62B8', shine: '#FFFFFF', can: '#D9483A', canTop: '#DCE0E5', canRim: '#AEB4BC', canBand: '#F4F0E6', pull: '#8E959E' },
  GLASS: { wine: '#3E9A5E', wineLabel: '#F3E8CB', cork: '#C49560', lip: '#2F7A49', jar: '#CDEAE5', lid: '#E2B93E', shine: '#FFFFFF' },
  GENERAL: { bag: '#3A3F47', tie: '#E7C552', shine: '#6E7784', fold: '#262A30', flesh: '#F6E8BE', skin: '#D8483A', stem: '#6B4423', leaf: '#4C9A3C', seed: '#5A3A22' },
};
// variant A: every part cream or the bin's tint, details in the deep colour, accents in the bin's colour
function monoPalette(name) {
  const b = BIN[name], c = CREAM, t = b.tint, d = b.deep, m = b.body;
  return {
    PAPER: { back: t, sheet: c, lines: m, boxFront: c, boxTop: t, boxSide: m, tape: t, hole: d },
    PLASTIC_METAL: { bottle: c, band: m, cap: t, shine: '#FFFFFF', can: c, canTop: t, canRim: m, canBand: m, pull: d },
    GLASS: { wine: c, wineLabel: m, cork: t, lip: t, jar: c, lid: t, shine: '#FFFFFF' },
    GENERAL: { bag: c, tie: m, shine: '#FFFFFF', fold: d, flesh: t, skin: c, stem: d, leaf: m, seed: d },
  }[name];
}

function iconSvg(name, p, o) {
  const S = `stroke="${o}" stroke-width="26" stroke-linejoin="round" stroke-linecap="round"`;
  const N = 'stroke="none"';
  let g = '';
  if (name === 'PAPER') {
    g = `
<rect x="150" y="215" width="220" height="300" rx="16" fill="${p.back}" ${S} transform="rotate(-10 260 365)"/>
<path d="M 244 232 H 398 L 462 296 V 560 Q 462 576 446 576 H 244 Q 228 576 228 560 V 248 Q 228 232 244 232 Z" fill="${p.sheet}" ${S}/>
<path d="M 398 232 V 280 Q 398 296 414 296 H 462 Z" fill="${p.back}" ${S}/>
<path d="M 270 340 H 420 M 270 386 H 420 M 270 432 H 420 M 270 478 H 360" fill="none" stroke="${p.lines}" stroke-width="20" stroke-linecap="round"/>
<path d="M 332 522 L 374 474 H 584 L 542 522 Z" fill="${p.boxTop}" ${S}/>
<path d="M 542 522 L 584 474 V 652 L 542 700 Z" fill="${p.boxSide}" ${S}/>
<rect x="332" y="522" width="210" height="178" rx="6" fill="${p.boxFront}" ${S}/>
<path d="M 424 522 L 466 474 H 500 L 458 522 Z" fill="${p.tape}" ${N}/>
<rect x="424" y="522" width="34" height="62" fill="${p.tape}" ${N}/>
<rect x="404" y="606" width="66" height="24" rx="12" fill="${p.hole}" ${N}/>`;
  } else if (name === 'PLASTIC_METAL') {
    g = `
<g transform="rotate(-8 250 690)">
<path d="M 228 262 C 228 300 175 315 175 360 V 660 Q 175 690 205 690 H 295 Q 325 690 325 660 V 360 C 325 315 272 300 272 262 Z" fill="${p.bottle}" ${S}/>
<rect x="175" y="452" width="150" height="96" fill="${p.band}" ${N}/>
<path d="M 175 452 H 325 M 175 548 H 325" fill="none" ${S}/>
<path d="M 200 392 Q 200 372 214 360" fill="none" stroke="${p.shine}" stroke-width="16" stroke-linecap="round"/>
<path d="M 200 600 V 640" fill="none" stroke="${p.shine}" stroke-width="16" stroke-linecap="round"/>
<rect x="232" y="240" width="36" height="26" fill="${p.bottle}" ${S}/>
<rect x="218" y="188" width="64" height="54" rx="10" fill="${p.cap}" ${S}/>
</g>
<path d="M 352 476 V 676 Q 352 704 436 704 Q 520 704 520 676 V 476 Z" fill="${p.can}" ${S}/>
<path d="M 352 566 Q 436 590 520 566 V 618 Q 436 642 352 618 Z" fill="${p.canBand}" ${N}/>
<path d="M 352 566 Q 436 590 520 566 M 352 618 Q 436 642 520 618" fill="none" stroke="${o}" stroke-width="12" stroke-linecap="round"/>
<ellipse cx="436" cy="476" rx="84" ry="26" fill="${p.canTop}" ${S}/>
<ellipse cx="436" cy="478" rx="58" ry="14" fill="${p.canRim}" ${N}/>
<rect x="420" y="462" width="40" height="16" rx="8" fill="${p.pull}" ${N}/>`;
  } else if (name === 'GLASS') {
    g = `
<path d="M 222 222 V 320 C 222 360 165 370 165 420 V 665 Q 165 695 195 695 H 295 Q 325 695 325 665 V 420 C 325 370 268 360 268 320 V 222 Z" fill="${p.wine}" ${S}/>
<rect x="165" y="480" width="160" height="120" fill="${p.wineLabel}" ${N}/>
<path d="M 165 480 H 325 M 165 600 H 325" fill="none" ${S}/>
<path d="M 192 440 V 455 M 192 630 V 660 M 236 245 V 300" fill="none" stroke="${p.shine}" stroke-width="16" stroke-linecap="round"/>
<rect x="212" y="206" width="66" height="26" rx="8" fill="${p.lip}" ${S}/>
<rect x="226" y="160" width="38" height="48" rx="8" fill="${p.cork}" ${S}/>
<rect x="356" y="478" width="178" height="224" rx="38" fill="${p.jar}" ${S}/>
<path d="M 388 530 V 612" fill="none" stroke="${p.shine}" stroke-width="18" stroke-linecap="round"/>
<rect x="346" y="430" width="198" height="58" rx="14" fill="${p.lid}" ${S}/>
<path d="M 392 446 V 472 M 445 446 V 472 M 498 446 V 472" fill="none" stroke="${o}" stroke-width="10" stroke-linecap="round"/>`;
  } else if (name === 'GENERAL') {
    g = `
<path d="M 254 336 L 266 286 H 300 L 312 336 Z" fill="${p.bag}" ${S}/>
<path d="M 272 280 C 240 240 194 222 172 238 C 194 258 232 276 266 290 Z" fill="${p.bag}" ${S}/>
<path d="M 294 280 C 326 240 372 222 394 238 C 372 258 334 276 300 290 Z" fill="${p.bag}" ${S}/>
<path d="M 236 332 C 156 362 114 470 122 570 C 130 668 200 702 283 702 C 366 702 436 668 444 570 C 452 470 410 362 330 332 Z" fill="${p.bag}" ${S}/>
<path d="M 246 420 C 226 470 224 530 236 600 M 322 400 C 336 450 342 520 332 590" fill="none" stroke="${p.fold}" stroke-width="12" stroke-linecap="round"/>
<path d="M 170 470 C 160 510 160 550 168 580" fill="none" stroke="${p.shine}" stroke-width="18" stroke-linecap="round"/>
<rect x="250" y="270" width="66" height="28" rx="12" fill="${p.tie}" ${S}/>
<path d="M 400 500 C 380 500 380 470 410 465 C 430 462 470 462 490 465 C 520 470 520 500 500 500 C 480 520 474 540 477 580 C 480 620 490 640 505 650 C 525 665 515 702 490 702 H 410 C 385 702 375 665 395 650 C 410 640 420 620 423 580 C 426 540 420 520 400 500 Z" fill="${p.flesh}" ${S}/>
<path d="M 400 500 C 380 500 380 470 410 465 C 430 462 470 462 490 465 C 520 470 520 500 500 500 Z" fill="${p.skin}" ${S}/>
<path d="M 395 650 C 375 665 385 702 410 702 H 490 C 515 702 525 665 505 650 Z" fill="${p.skin}" ${S}/>
<path d="M 440 570 q 8 12 0 24 q -8 -12 0 -24 Z M 462 596 q 8 12 0 24 q -8 -12 0 -24 Z" fill="${p.seed}" ${N}/>
<path d="M 450 462 L 458 420" fill="none" stroke="${p.stem}" stroke-width="16" stroke-linecap="round"/>
<path d="M 458 436 C 480 410 516 414 524 426 C 504 448 476 452 458 436 Z" fill="${p.leaf}" ${S}/>`;
  }
  return `<svg xmlns="http://www.w3.org/2000/svg" width="${W}" height="${H}" viewBox="0 0 ${W} ${H}">${g}</svg>`;
}

const solid = hex => {
  const n = parseInt(hex.slice(1), 16);
  return [{ type: 'SOLID', color: { r: ((n >> 16) & 255) / 255, g: ((n >> 8) & 255) / 255, b: (n & 255) / 255 } }];
};
async function font(style) {
  for (const f of [{ family: 'Archivo', style }, { family: 'Inter', style: style === 'ExtraBold' ? 'Extra Bold' : 'Semi Bold' }]) {
    try { await figma.loadFontAsync(f); return f; } catch (e) { }
  }
  throw new Error('no font for ' + style);
}
const BOLD = await font('ExtraBold'), SEMI = await font('SemiBold');
function nameText(parent, text, fontName, maxSize, fill, stroke) {
  const t = figma.createText();
  parent.appendChild(t);
  t.fontName = fontName; t.characters = text; t.textAutoResize = 'WIDTH_AND_HEIGHT';
  t.textAlignHorizontal = 'CENTER';
  t.letterSpacing = { value: 4, unit: 'PERCENT' };
  t.lineHeight = { value: 100, unit: 'PERCENT' };
  t.fontSize = maxSize;
  if (t.width > TEXT_W && text.includes(' & ')) t.characters = text.replace(' & ', ' &\n');
  if (t.width > TEXT_W) t.fontSize = Math.floor(maxSize * TEXT_W / t.width);
  t.fills = solid(fill);
  if (stroke) { t.strokes = solid(stroke); t.strokeWeight = Math.round(t.fontSize * 0.14); t.strokeAlign = 'OUTSIDE'; t.strokeJoin = 'ROUND'; }
  t.x = Math.round((W - t.width) / 2);
  return t;
}
function placeNames(big, small) {
  const gap = 22, total = big.height + gap + small.height;
  big.y = Math.round(TEXT_MID - total / 2);
  small.y = Math.round(big.y + big.height + gap);
}
const SECTION = 'Bin labels v6 (flat, 2 Dec 2026)';
let sec = figma.currentPage.findOne(n => n.type === 'SECTION' && n.name === SECTION);
if (!sec) { sec = figma.createSection(); sec.name = SECTION; }
sec.x = -40; sec.y = 2100;
sec.resizeWithoutConstraints(4 * 720 + 80 - 80, 2 * 960 + 40);
const made = [];
['A', 'B'].forEach((variant, row) => {
  LABELS.forEach((name, i) => {
    const full = 'BinLabel v6 ' + variant + '/' + name;
    const old = figma.currentPage.findOne(n => n.type === 'COMPONENT' && n.name === full);
    if (old) old.remove();
    const b = BIN[name];
    const comp = figma.createComponent();
    comp.name = full;
    comp.resize(W, H);
    sec.appendChild(comp);
    comp.x = 40 + i * 720; comp.y = 40 + row * 960;
    comp.clipsContent = true;
    comp.exportSettings = [{ format: 'PNG', constraint: { type: 'SCALE', value: 1 } }];
    comp.description = 'Bin label v6 ' + variant + ' (2 Dec 2026): ' + (variant === 'A'
      ? 'printed on the bin\'s colour, cream shapes, outline in the bin\'s deep colour'
      : 'a cream decal with a rim in the bin\'s colour, the things in their own colours, outline in the bin\'s deep colour')
      + '. Built by BlenderSource/Recreo3DAssets/Scripts/flat_bin_labels.js.';
    if (variant === 'A') {
      comp.fills = solid(b.body);
    } else {
      comp.fills = solid(b.body);
      const card = figma.createRectangle();
      card.name = 'Decal';
      comp.appendChild(card);
      card.x = 30; card.y = 30; card.resize(W - 60, H - 60);
      card.cornerRadius = 36;
      card.fills = solid(CREAM);
    }
    const pal = variant === 'A' ? monoPalette(name) : NATURAL[name];
    const icon = figma.createNodeFromSvg(iconSvg(name, pal, b.deep));
    icon.name = 'Icon';
    comp.appendChild(icon);
    icon.fills = [];
    // fit the drawing (not the empty canvas) into the box in the middle
    const kids = icon.children;
    let x0 = 1e9, y0 = 1e9, x1 = -1e9, y1 = -1e9;
    for (const k of kids) {
      const r = k.absoluteRenderBounds || k.absoluteBoundingBox;
      if (!r) continue;
      x0 = Math.min(x0, r.x); y0 = Math.min(y0, r.y); x1 = Math.max(x1, r.x + r.width); y1 = Math.max(y1, r.y + r.height);
    }
    const ix = icon.absoluteTransform[0][2], iy = icon.absoluteTransform[1][2];
    const bx = x0 - ix, by = y0 - iy, bw = x1 - x0, bh = y1 - y0;
    const s = Math.min(FIT_W / bw, FIT_H / bh);
    icon.rescale(s);
    icon.x = CX - (bx + bw / 2) * s;
    icon.y = CY - (by + bh / 2) * s;
    const [ms, en] = NAMES[name];
    const big = nameText(comp, ms, BOLD, 96, variant === 'A' ? CREAM : b.deep, variant === 'A' ? b.deep : null);
    big.name = 'Name (Malay)';
    const small = nameText(comp, en, SEMI, 46, variant === 'A' ? CREAM : b.deep, variant === 'A' ? b.deep : null);
    small.name = 'Name (English)';
    placeNames(big, small);
    if (variant === 'B') small.opacity = 0.72;
    made.push({ id: comp.id, name: full, scale: +s.toFixed(3), ms: big.fontSize, en: small.fontSize, font: BOLD.family });
  });
});
return { section: sec.id, createdNodeIds: [sec.id, ...made.map(m => m.id)], made };
