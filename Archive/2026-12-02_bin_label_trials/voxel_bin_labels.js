// Recreo bin labels v5 (D88, 2 Dec 2026): a voxel icon on each bin's label, no words.
// Run with the Figma MCP's use_figma in the file "Recreo - Bin labels v4" (lERjqaZc2Sv4TrHQfMFYsl). It makes or replaces
// the components "BinLabel v5/<NAME>" (640 x 880, the label panel's shape, below the v4 components): the panel in the
// label's deep colour and a big isometric voxel icon with a cream outline and a hard drop shadow. Exported 1x as PNG
// over Assets/_Project/Art/Models/Bins/BinLabel_<NAME>.png (and BlenderSource/Recreo3DAssets/Textures/BinLabel_<NAME>.png).
//
// How the voxels are drawn: each icon is a set of unit cubes (x to the lower right, y to the lower left, z up). A cube
// shows its top (lightest), its +y side (base colour) and its +x side (darkest); faces against a neighbour are left out.
// Seen along (1, 1, 1), a cube can only be hidden by cubes with a bigger x + y + z, so the faces are drawn in that order,
// and faces with the same x + y + z and colour share one vector (they never overlap). The outline is every cube's
// hexagon in one cream vector with a thick round stroke, behind the cubes.

const LABELS = ['PAPER', 'PLASTIC_METAL', 'GLASS', 'GENERAL'];
const DEEP = { PAPER: '#1E73C8', PLASTIC_METAL: '#E0700A', GLASS: '#7A4E24', GENERAL: '#3F444A' };
const W = 640, H = 880, FIT_W = 540, FIT_H = 600, CX = 320, CY = 470;
const CREAM = '#FBF6EA';

function rgb(hex) {
  const n = parseInt(hex.slice(1), 16);
  return { r: ((n >> 16) & 255) / 255, g: ((n >> 8) & 255) / 255, b: (n & 255) / 255 };
}
function toHex(c) {
  const h = v => Math.round(Math.max(0, Math.min(1, v)) * 255).toString(16).padStart(2, '0');
  return '#' + h(c.r) + h(c.g) + h(c.b);
}
const lighten = (hex, k) => { const c = rgb(hex); return toHex({ r: c.r + (1 - c.r) * k, g: c.g + (1 - c.g) * k, b: c.b + (1 - c.b) * k }); };
const darken = (hex, k) => { const c = rgb(hex); return toHex({ r: c.r * (1 - k), g: c.g * (1 - k), b: c.b * (1 - k) }); };

function voxels(name) {
  const V = new Map();
  const key = (x, y, z) => x + ',' + y + ',' + z;
  const set = (x, y, z, c) => V.set(key(x, y, z), { x, y, z, c });
  const del = (x, y, z) => V.delete(key(x, y, z));
  const box = (x0, y0, z0, x1, y1, z1, c) => {
    for (let x = x0; x < x1; x++) for (let y = y0; y < y1; y++) for (let z = z0; z < z1; z++) set(x, y, z, c);
  };
  // a round layer, n x n cells (n odd) round the cell (cx, cy): the left, right and back corners are cut by `cut` cells
  // (1 = the corner cell, 2 = the corner and its two neighbours, ...). The front corner, which faces the viewer, is kept
  // unless `front` > 0, so a tall shape's front edge stays one straight line (cutting it all the way up leaves a notch
  // that splits the shape in two); a bag cuts it only on its bottom and shoulder layers.
  const rnd = (cx, cy, n, z0, z1, c, cut = 1, front = 0) => {
    const h = (n - 1) / 2;
    for (let i = -h; i <= h; i++) for (let j = -h; j <= h; j++) {
      if (cut > 0 && ((i + h) + (h - j) < cut || (h - i) + (j + h) < cut || (i + h) + (j + h) < cut)) continue;
      if ((h - i) + (h - j) < front) continue;
      for (let z = z0; z < z1; z++) set(cx + i, cy + j, z, c);
    }
  };
  const paint = (pred, c) => { for (const v of V.values()) if (pred(v)) v.c = c; };

  if (name === 'PLASTIC_METAL') {
    // a PET bottle (back left) and a drinks can (front right)
    rnd(2, 7, 5, 0, 9, '#8FD0EA');
    paint(v => v.z === 3 || v.z === 5, '#F3F0E7');                                   // the label
    paint(v => v.z === 4, '#2F62B8');
    paint(v => v.x === 1 && v.y === 9 && [1, 2, 6, 7, 8].includes(v.z), '#CDEFF9');  // a shine down the left
    rnd(2, 7, 3, 9, 10, '#8FD0EA', 0);                                               // the shoulder
    rnd(2, 7, 3, 10, 11, '#B5E2F2');                                                 // the neck
    rnd(2, 7, 3, 11, 13, '#2F62B8', 0);                                              // the cap
    rnd(8, 3, 5, 0, 7, '#D9483A');
    paint(v => v.x >= 6 && v.y <= 5 && v.z === 0, '#B9BEC6');                        // the can's bottom rim
    paint(v => v.x >= 6 && v.y <= 5 && v.z === 3, '#F1ECE2');                        // a white band
    paint(v => v.x >= 6 && v.y <= 5 && v.z === 6, '#D7DBE0');                        // the lid
    rnd(8, 3, 5, 7, 8, '#E4E7EB');
    for (let x = 7; x <= 9; x++) for (let y = 2; y <= 4; y++) del(x, y, 7);          // the rim round the recessed lid
    set(8, 3, 7, '#8E959E');                                                         // the ring pull
  } else if (name === 'GLASS') {
    // a wine bottle (back left) and a jar with a gold lid (front right)
    rnd(2, 7, 5, 0, 9, '#2F8A52');
    paint(v => v.z >= 2 && v.z <= 5, '#EFE4C8');                                     // the label
    paint(v => v.x === 1 && v.y === 9 && [1, 6, 7, 8].includes(v.z), '#5CC184');     // a shine down the left
    rnd(2, 7, 5, 9, 10, '#2F8A52', 2);                                               // the shoulder
    rnd(2, 7, 3, 10, 13, '#2F8A52');                                                 // the neck
    set(2, 8, 11, '#5CC184');
    rnd(2, 7, 3, 13, 14, '#B8875A');                                                 // the cork
    rnd(8, 3, 5, 0, 5, '#BFE4DF');
    paint(v => v.x === 7 && v.y === 5 && v.z >= 1 && v.z <= 3, '#EEFBF8');
    rnd(8, 3, 5, 5, 6, '#D6AD3A');                                                   // the lid
    rnd(8, 3, 3, 6, 7, '#E7C552');
  } else if (name === 'PAPER') {
    // a sheet of paper with lines and a dog-eared corner (back left) and a taped cardboard box (front right)
    box(1, 6, 1, 7, 7, 11, '#E3DED0');            // a second sheet behind, peeking out above and to the right
    box(0, 7, 0, 6, 8, 10, '#F7F4EC');            // the front sheet, standing
    for (const z of [7, 5, 3]) for (let x = 1; x <= 4; x++) set(x, 7, z, '#6F9DD6');
    for (let x = 1; x <= 2; x++) set(x, 7, 1, '#6F9DD6');
    del(5, 7, 9);                                 // the dog-eared corner
    box(5, 0, 0, 11, 5, 4, '#C99459');            // the box
    paint(v => v.x >= 5 && v.y === 2 && v.z === 3, '#ECD8A8');   // tape over the top
    for (let z = 1; z <= 3; z++) set(10, 2, z, '#ECD8A8');                  // and down the right side
    set(7, 4, 2, '#6B4A2A'); set(8, 4, 2, '#6B4A2A');                       // a hand hole
  } else if (name === 'GENERAL') {
    // a tied rubbish bag (back left) and an apple core (front right); every cube touches the next by a face
    const BAG = '#2A2F37', SHINE = '#4D5562';
    rnd(3, 5, 5, 0, 1, BAG, 1, 1);                                                   // a round bottom
    rnd(3, 5, 7, 1, 2, BAG, 2, 1);
    rnd(3, 5, 7, 2, 5, BAG, 2);                                                      // the full belly
    rnd(3, 5, 7, 5, 6, BAG, 3, 2);                                                   // round shoulders
    rnd(3, 5, 5, 6, 7, BAG, 1, 1);
    rnd(3, 5, 3, 7, 8, BAG, 0);
    rnd(3, 5, 3, 8, 9, BAG);                                                         // the gathered neck
    rnd(3, 5, 3, 9, 10, '#E7C552');                                                  // the yellow twist tie
    rnd(3, 5, 3, 10, 11, '#343A44', 0);                                              // the flared top
    set(2, 6, 11, '#343A44'); set(4, 4, 11, '#343A44');                              // and its two ears, left and right
    for (const [x, y, z] of [[2, 8, 2], [2, 8, 3], [2, 8, 4], [1, 7, 3], [1, 7, 4], [3, 8, 2]]) set(x, y, z, SHINE);
    rnd(10, 1, 3, 0, 1, '#D8483A', 0);                                               // the core: a red bottom,
    rnd(10, 1, 5, 1, 2, '#D8483A');
    rnd(10, 1, 3, 2, 5, '#F1E3B5');                                                  // a bitten cream middle
    set(10, 2, 3, '#5A3A22'); set(11, 1, 3, '#5A3A22');                              // with two seeds,
    rnd(10, 1, 5, 5, 6, '#D8483A');                                                  // a red top
    rnd(10, 1, 3, 6, 7, '#D8483A', 0);
    set(10, 1, 7, '#6B4423'); set(10, 1, 8, '#6B4423'); set(11, 1, 8, '#4C9A3C');    // and the stem and a leaf
  }
  return V;
}

function build(V) {
  const has = (x, y, z) => V.has(x + ',' + y + ',' + z);
  const P = (x, y, z) => [(x - y), (x + y) / 2 - z];
  const faces = [];
  const hexes = [];
  for (const v of V.values()) {
    const { x, y, z, c } = v;
    const d = x + y + z;
    if (!has(x, y, z + 1)) faces.push({ d, c: lighten(c, 0.22), pts: [P(x, y, z + 1), P(x + 1, y, z + 1), P(x + 1, y + 1, z + 1), P(x, y + 1, z + 1)] });
    if (!has(x, y + 1, z)) faces.push({ d, c, pts: [P(x, y + 1, z), P(x + 1, y + 1, z), P(x + 1, y + 1, z + 1), P(x, y + 1, z + 1)] });
    if (!has(x + 1, y, z)) faces.push({ d, c: darken(c, 0.26), pts: [P(x + 1, y, z), P(x + 1, y + 1, z), P(x + 1, y + 1, z + 1), P(x + 1, y, z + 1)] });
    hexes.push([P(x, y, z + 1), P(x + 1, y, z + 1), P(x + 1, y, z), P(x + 1, y + 1, z), P(x, y + 1, z), P(x, y + 1, z + 1)]);
  }
  let minX = 1e9, maxX = -1e9, minY = 1e9, maxY = -1e9;
  for (const h of hexes) for (const [px, py] of h) { minX = Math.min(minX, px); maxX = Math.max(maxX, px); minY = Math.min(minY, py); maxY = Math.max(maxY, py); }
  const pad = 1.2;
  const s = Math.min(FIT_W / (maxX - minX + pad), FIT_H / (maxY - minY + pad));
  const ox = CX - (minX + maxX) / 2 * s, oy = CY - (minY + maxY) / 2 * s;
  const T = ([px, py]) => [+(px * s + ox).toFixed(2), +(py * s + oy).toFixed(2)];
  const path = pts => 'M ' + pts.map(p => T(p).join(' ')).join(' L ') + ' Z';
  const groups = new Map();
  for (const f of faces) {
    const k = String(f.d).padStart(4, '0') + f.c;
    if (!groups.has(k)) groups.set(k, { d: f.d, c: f.c, data: [] });
    groups.get(k).data.push(path(f.pts));
  }
  const ordered = [...groups.values()].sort((a, b) => a.d - b.d);
  return { s, outline: hexes.map(path).join(' '), groups: ordered, count: V.size };
}

const solid = hex => [{ type: 'SOLID', color: rgb(hex) }];
const made = [];
for (let i = 0; i < LABELS.length; i++) {
  const name = LABELS[i];
  const old = figma.currentPage.findOne(n => n.type === 'COMPONENT' && n.name === 'BinLabel v5/' + name);
  if (old) old.remove();
  const comp = figma.createComponent();
  comp.name = 'BinLabel v5/' + name;
  comp.resize(W, H);
  comp.x = i * 720; comp.y = 1000;
  comp.fills = solid(DEEP[name]);
  comp.clipsContent = true;
  comp.description = 'Bin label v5 (2 Dec 2026): a voxel icon on the deep colour, no words. Built by BlenderSource/Recreo3DAssets/Scripts/voxel_bin_labels.js; export 1x PNG over BinLabel_' + name + '.png.';
  comp.exportSettings = [{ format: 'PNG', constraint: { type: 'SCALE', value: 1 } }];
  const b = build(voxels(name));
  const outline = figma.createVector();
  outline.name = 'Outline';
  comp.appendChild(outline);
  outline.vectorPaths = [{ windingRule: 'NONZERO', data: b.outline }];
  outline.fills = solid(CREAM);
  outline.strokes = solid(CREAM);
  outline.strokeWeight = Math.round(b.s * 0.6);
  outline.strokeJoin = 'ROUND';
  outline.strokeAlign = 'CENTER';
  outline.effects = [{ type: 'DROP_SHADOW', color: { r: 0, g: 0, b: 0, a: 0.28 }, offset: { x: 0, y: Math.round(b.s * 0.35) }, radius: 0, spread: 0, visible: true, blendMode: 'NORMAL' }];
  const cubes = figma.createFrame();
  cubes.name = 'Voxels';
  cubes.resize(W, H);
  cubes.fills = [];
  cubes.clipsContent = false;
  comp.appendChild(cubes);
  cubes.x = 0; cubes.y = 0;
  for (const g of b.groups) {
    const v = figma.createVector();
    v.name = 'd' + g.d + ' ' + g.c;
    cubes.appendChild(v);
    v.vectorPaths = [{ windingRule: 'NONZERO', data: g.data.join(' ') }];
    v.fills = solid(g.c);
    v.strokes = solid(g.c);
    v.strokeWeight = 1;
    v.strokeAlign = 'CENTER';
    v.strokeJoin = 'MITER';
  }
  made.push({ id: comp.id, name: comp.name, voxels: b.count, vectors: b.groups.length, unit: +b.s.toFixed(1), outline: { x: Math.round(outline.x), y: Math.round(outline.y), w: Math.round(outline.width), h: Math.round(outline.height) } });
}
return { createdNodeIds: made.map(m => m.id), made };
