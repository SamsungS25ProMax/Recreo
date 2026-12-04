// Recreo bin labels v7 (2 Dec 2026): two hand-made looks for the label on each 3D bin's front, swapped in the Sandbox
// (PlayFieldConfig → Bin label style). Both show a flat icon of what goes in, its outline in the bin's own deep colour,
// and the bin's English name under it (the developer: English only; the picture cannot follow the language setting).
//  - Marker sticker (the default, BinLabel_<NAME>.png): a paper sticker tinted a little toward the bin's colour, stuck
//    on slightly crooked with two bits of tape, the icon drawn by hand (wobbly lines, colours filled in a little off the
//    lines) and the name in Permanent Marker (the main menu logo's font, D83).
//  - Stencil spray (BinLabel_<NAME>_Stencil.png): sprayed through a stencil straight onto the bin, the bin's deep colour
//    only, rough edges and a soft overspray, the name in Saira Stencil One (the UI kit's title font, D72).
// The developer turned down a voxel look (v5: "Don't make it voxel-like ... not minecraft-looking") and a clean flat
// decal (v6: "I don't want a corporate looking logo"), then chose from three hand-made trials: "I want marker sticker but
// the paper should match the bin colour slightly. Just add both stencil spray and marker sticker, make it so that I can
// swap it in sandbox setting".
//
// Run with the Figma MCP's use_figma in the file "Recreo - Bin labels v4" (lERjqaZc2Sv4TrHQfMFYsl). It makes or replaces
// the components "BinLabel v7 Marker/<NAME>" and "BinLabel v7 Stencil/<NAME>" (640 x 880, the label panel's shape) in
// the section "Bin labels v7 (in the game)". Export each 1x as PNG: Marker over
// Assets/_Project/Art/Models/Bins/BinLabel_<NAME>.png (and BlenderSource/Recreo3DAssets/Textures/BinLabel_<NAME>.png,
// which the bins' FBX and the menu town's bins read), Stencil to Assets/_Project/Art/Models/Bins/BinLabel_<NAME>_Stencil.png.
//
// Each icon is SVG (figma.createNodeFromSvg) drawn on the 640 x 880 canvas, then fitted into a box in the upper part.
// A name too wide breaks into two lines (after its "&", else at its space) before it shrinks.

const LABELS = ['PAPER', 'PLASTIC_METAL', 'GLASS', 'GENERAL'];
const W = 640, H = 880, CX = 320, CY = 300, TEXT_MID = 688;
const NAMES = { PAPER: 'PAPER', PLASTIC_METAL: 'PLASTIC & METAL', GLASS: 'GLASS', GENERAL: 'GENERAL WASTE' };
// the bin's body colour as it looks in the game (sampled from Art/Bins/Bin_*.png) and a deep shade for the ink
const BIN = {
  PAPER: { body: '#49B1F9', deep: '#1E5FA8' },
  PLASTIC_METAL: { body: '#FE963B', deep: '#A8480A' },
  GLASS: { body: '#CCA886', deep: '#6B4220' },
  GENERAL: { body: '#9CA0A5', deep: '#2F3338' },
};
const STICKER_PAPER = '#FFFDF7', PAPER_TINT = 0.2;   // how far the sticker's paper leans toward the bin's colour
const TAPE = '#EADFC2';
const NATURAL = {
  PAPER: { back: '#EDE7D8', sheet: '#FFFFFF', lines: '#8FBBEA', boxFront: '#D29A5A', boxTop: '#E6B97E', boxSide: '#B57D43', tape: '#F2DFAA', hole: '#6B4A2A' },
  PLASTIC_METAL: { bottle: '#BFE6F5', band: '#2F62B8', cap: '#2F62B8', shine: '#FFFFFF', can: '#D9483A', canTop: '#DCE0E5', canRim: '#AEB4BC', canBand: '#F4F0E6', pull: '#8E959E' },
  GLASS: { wine: '#3E9A5E', wineLabel: '#F3E8CB', cork: '#C49560', lip: '#2F7A49', jar: '#CDEAE5', lid: '#E2B93E', shine: '#FFFFFF' },
  GENERAL: { bag: '#3A3F47', tie: '#E7C552', shine: '#6E7784', fold: '#262A30', flesh: '#F6E8BE', skin: '#D8483A', stem: '#6B4423', leaf: '#4C9A3C', seed: '#5A3A22' },
};
// the stencil: every part the ground colour, the details in the paint
const INK_PARTS = ['lines', 'hole', 'band', 'canRim', 'pull', 'fold', 'seed', 'stem'];
const stencilPal = (name, ground, ink) => Object.fromEntries(Object.keys(NATURAL[name]).map(k => [k, INK_PARTS.includes(k) ? ink : ground]));

function iconSvg(name, p, o, sw) {
  const S = `stroke="${o}" stroke-width="${sw}" stroke-linejoin="round" stroke-linecap="round"`;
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

const rgb = hex => { const n = parseInt(hex.slice(1), 16); return { r: ((n >> 16) & 255) / 255, g: ((n >> 8) & 255) / 255, b: (n & 255) / 255 }; };
const mix = (a, b, k) => { const x = rgb(a), y = rgb(b); const h = v => Math.round(v * 255).toString(16).padStart(2, '0'); return '#' + h(x.r + (y.r - x.r) * k) + h(x.g + (y.g - x.g) * k) + h(x.b + (y.b - x.b) * k); };
const solid = (hex, a = 1) => [{ type: 'SOLID', color: rgb(hex), opacity: a }];
const tex = (size, radius) => ({ type: 'TEXTURE', noiseSize: size, radius, clipToShape: false, visible: true });
let seed = 7;
const rand = () => { seed = (seed * 16807) % 2147483647; return seed / 2147483647 * 2 - 1; };
// every shape under a node, groups opened up
function leaves(node, out = []) {
  for (const k of [...node.children]) { if (k.type === 'GROUP' || k.type === 'FRAME') leaves(k, out); else out.push(k); }
  return out;
}
// the nearest parent with its own coordinates (a group's children use its parent's)
const frameOf = n => { let p = n.parent; while (p.type === 'GROUP' || p.type === 'BOOLEAN_OPERATION') p = p.parent; return p; };
// hand-drawn lines: flatten each shape and nudge its points
async function wobble(icon, amp) {
  for (const k of leaves(icon)) {
    const v = k.type === 'VECTOR' ? k : figma.flatten([k], k.parent);
    const net = v.vectorNetwork;
    await v.setVectorNetworkAsync({ ...net, vertices: net.vertices.map(p => ({ ...p, x: p.x + rand() * amp, y: p.y + rand() * amp })) });
  }
}
// coloured in by hand: each fill slides a little off its outline (dx, dy on the page)
function misregister(icon, dx, dy) {
  for (const k of leaves(icon)) {
    if (!k.fills || !k.fills.length || !k.strokes || !k.strokes.length) continue;
    const c = k.clone();
    k.parent.insertChild(k.parent.children.indexOf(k), c);
    c.strokes = [];
    const p = frameOf(c).absoluteTransform, m = k.absoluteTransform;
    const ax = m[0][2] + dx, ay = m[1][2] + dy;
    const det = p[0][0] * p[1][1] - p[0][1] * p[1][0];
    const lx = ((ax - p[0][2]) * p[1][1] - (ay - p[1][2]) * p[0][1]) / det;
    const ly = ((ay - p[1][2]) * p[0][0] - (ax - p[0][2]) * p[1][0]) / det;
    const r = k.relativeTransform;
    c.relativeTransform = [[r[0][0], r[0][1], lx], [r[1][0], r[1][1], ly]];
    k.fills = [];
  }
}
// fit the drawing (not the empty canvas) into a box
function fit(icon, box) {
  let x0 = 1e9, y0 = 1e9, x1 = -1e9, y1 = -1e9;
  for (const k of icon.children) { const r = k.absoluteRenderBounds || k.absoluteBoundingBox; if (!r) continue; x0 = Math.min(x0, r.x); y0 = Math.min(y0, r.y); x1 = Math.max(x1, r.x + r.width); y1 = Math.max(y1, r.y + r.height); }
  const ix = icon.absoluteTransform[0][2], iy = icon.absoluteTransform[1][2];
  const bx = x0 - ix, by = y0 - iy, bw = x1 - x0, bh = y1 - y0;
  const s = Math.min(box.w / bw, box.h / bh);
  icon.rescale(s); icon.x = box.cx - (bx + bw / 2) * s; icon.y = box.cy - (by + bh / 2) * s;
}
function nameText(parent, text, font, maxSize, fill, tracking, maxW) {
  const t = figma.createText();
  parent.appendChild(t);
  t.fontName = font; t.characters = text; t.textAutoResize = 'WIDTH_AND_HEIGHT'; t.textAlignHorizontal = 'CENTER';
  t.letterSpacing = { value: tracking, unit: 'PERCENT' }; t.lineHeight = { value: 96, unit: 'PERCENT' }; t.fontSize = maxSize;
  if (t.width > maxW && text.includes(' & ')) t.characters = text.replace(' & ', ' &\n');
  else if (t.width > maxW && text.includes(' ')) t.characters = text.replace(' ', '\n');
  if (t.width > maxW) t.fontSize = Math.floor(maxSize * maxW / t.width);
  t.fills = solid(fill);
  t.x = Math.round((W - t.width) / 2); t.y = Math.round(TEXT_MID - t.height / 2);
  t.name = 'Name';
  return t;
}

const STENCIL = { family: 'Saira Stencil One', style: 'Regular' }, MARKER = { family: 'Permanent Marker', style: 'Regular' };
await figma.loadFontAsync(STENCIL); await figma.loadFontAsync(MARKER);
const SECTION = 'Bin labels v7 (in the game)';
let sec = figma.currentPage.findOne(n => n.type === 'SECTION' && n.name === SECTION);
if (sec) sec.remove();
sec = figma.createSection(); sec.name = SECTION; sec.x = -40; sec.y = 5400; sec.resizeWithoutConstraints(4 * 720, 2 * 960 + 40);
const made = [];
const LOOKS = ['Marker', 'Stencil'];
for (let li = 0; li < LOOKS.length; li++) {
  for (let bi = 0; bi < LABELS.length; bi++) {
    const name = LABELS[bi], b = BIN[name], look = LOOKS[li];
    const comp = figma.createComponent();
    comp.name = 'BinLabel v7 ' + look + '/' + name; comp.resize(W, H); sec.appendChild(comp);
    comp.x = 40 + bi * 720; comp.y = 40 + li * 960; comp.clipsContent = true;
    comp.exportSettings = [{ format: 'PNG', constraint: { type: 'SCALE', value: 1 } }];
    comp.fills = solid(b.body);
    comp.description = (look === 'Marker'
      ? 'Bin label v7, Marker sticker (the default): export 1x PNG over BinLabel_' + name + '.png.'
      : 'Bin label v7, Stencil spray: export 1x PNG as BinLabel_' + name + '_Stencil.png.')
      + ' Built by BlenderSource/Recreo3DAssets/Scripts/bin_labels_v7.js.';
    let icon, text;
    if (look === 'Stencil') {
      icon = figma.createNodeFromSvg(iconSvg(name, stencilPal(name, b.body, b.deep), b.deep, 30));
      comp.appendChild(icon); icon.fills = []; icon.name = 'Icon';
      fit(icon, { w: 480, h: 390, cx: CX, cy: CY });
      text = nameText(comp, NAMES[name], STENCIL, 118, b.deep, 2, 540);
      for (const n of [icon, text]) n.effects = [tex(5, 3.5)];
      const spray = figma.group([icon.clone(), text.clone()], comp);
      spray.name = 'Overspray';
      comp.insertChild(0, spray); spray.opacity = 0.22; spray.effects = [{ type: 'LAYER_BLUR', radius: 14, visible: true }];
    } else {
      const paper = figma.createRectangle(); comp.appendChild(paper); paper.name = 'Sticker';
      paper.resize(W - 84, H - 96); paper.x = 42; paper.y = 50; paper.cornerRadius = 10;
      paper.fills = solid(mix(STICKER_PAPER, b.body, PAPER_TINT));
      paper.effects = [tex(7, 5), { type: 'DROP_SHADOW', color: { r: 0, g: 0, b: 0, a: 0.18 }, offset: { x: 0, y: 6 }, radius: 6, spread: 0, visible: true, blendMode: 'NORMAL' }];
      paper.rotation = -2.5;
      icon = figma.createNodeFromSvg(iconSvg(name, NATURAL[name], b.deep, 22));
      comp.appendChild(icon); icon.fills = []; icon.name = 'Icon';
      await wobble(icon, 5);
      misregister(icon, 9, 7);
      fit(icon, { w: 460, h: 380, cx: CX, cy: CY + 6 });
      icon.rotation = -2.5;
      text = nameText(comp, NAMES[name], MARKER, 92, b.deep, 0, 500);
      text.rotation = -2.5;
      for (const [x, y, r] of [[70, 34, -32], [494, 30, 28]]) {
        const tp = figma.createRectangle(); comp.appendChild(tp); tp.name = 'Tape';
        tp.resize(130, 44); tp.x = x; tp.y = y; tp.rotation = r; tp.fills = solid(TAPE, 0.85); tp.effects = [tex(4, 3)];
      }
    }
    made.push({ id: comp.id, name: comp.name, text: text.characters.replace('\n', '|'), size: text.fontSize });
  }
}
return { section: sec.id, createdNodeIds: [sec.id, ...made.map(m => m.id)], made };
