"""The bin labels v4 (28 Nov 2026): the pictograms as SVG, for the Figma file "Recreo - Bin labels v4".

The developer: "use figma to replace this bad looking poster, it look too ugly" (the label on the 3D bins' front).
This script writes the use_figma code that builds the four labels as Figma components (640 x 880, the label panel's
own proportions). Each icon is drawn in a 100 x 100 box in two colours: FG (the shape) and BG (cut-out details, in the
colour of what is behind). Run: python bin_label_svgs.py > figma_build.js
"""
import math, json

CARD = '#FBFAF6'
BINS = {   # name: (deep colour, light tint, header icon, main icon, three item icons)
    'PAPER': ('#1E73C8', '#E3EEF9', 'recycle', 'paper', ('newspaper', 'box', 'envelope')),
    'PLASTIC_METAL': ('#E0700A', '#FCEBDD', 'recycle', 'bottle_can', ('pet', 'can', 'tin')),
    'GLASS': ('#7A4E24', '#F1E8DE', 'recycle', 'bottle_jar', ('wine', 'jar', 'cup')),
    'GENERAL': ('#3F444A', '#E8E9EA', 'wheelie', 'binbag', ('apple', 'fish', 'foodbox')),
}


def P(x, y):
    return f'{x:.2f} {y:.2f}'


def recycle(fg, bg):
    """Three chasing arrows round a circle."""
    cx, cy, r, w = 50, 52, 30, 11
    out = []
    for k in range(3):
        a0 = math.radians(-90 + k * 120 + 14)
        a1 = a0 + math.radians(78)
        p0 = (cx + r * math.cos(a0), cy + r * math.sin(a0))
        p1 = (cx + r * math.cos(a1), cy + r * math.sin(a1))
        out.append(f'<path d="M {P(*p0)} A {r} {r} 0 0 1 {P(*p1)}" stroke="{fg}" stroke-width="{w}" fill="none"/>')
        n = (math.cos(a1), math.sin(a1))
        t = (-math.sin(a1), math.cos(a1))
        tip = (p1[0] + t[0] * 15, p1[1] + t[1] * 15)
        b1 = (p1[0] + n[0] * 12 - t[0] * 1, p1[1] + n[1] * 12 - t[1] * 1)
        b2 = (p1[0] - n[0] * 12 - t[0] * 1, p1[1] - n[1] * 12 - t[1] * 1)
        out.append(f'<path d="M {P(*b1)} L {P(*tip)} L {P(*b2)} Z" fill="{fg}"/>')
    return ''.join(out)


def wheelie(fg, bg):
    return (f'<rect x="20" y="16" width="60" height="10" rx="3" fill="{fg}"/>'
            f'<rect x="44" y="10" width="12" height="6" rx="2" fill="{fg}"/>'
            f'<path d="M 25 30 L 75 30 L 70 84 Q 69.5 88 65.5 88 L 34.5 88 Q 30.5 88 30 84 Z" fill="{fg}"/>'
            + ''.join(f'<rect x="{x}" y="38" width="4" height="40" rx="2" fill="{bg}"/>' for x in (38, 48, 58))
            + f'<circle cx="33" cy="88" r="7" fill="{fg}" stroke="{bg}" stroke-width="3"/>'
            f'<circle cx="67" cy="88" r="7" fill="{fg}" stroke="{bg}" stroke-width="3"/>')


def paper(fg, bg):
    back = [(14, 22), (56, 14), (68, 82), (26, 90)]
    return (f'<path d="M {" L ".join(P(*p) for p in back)} Z" fill="{fg}" opacity="0.55"/>'
            f'<path d="M 30 12 L 66 12 L 80 26 L 80 90 L 30 90 Z" fill="{fg}" stroke="{bg}" stroke-width="4"/>'
            f'<path d="M 66 12 L 66 26 L 80 26 Z" fill="{bg}"/>'
            + ''.join(f'<rect x="38" y="{y}" width="{w}" height="5" rx="2.5" fill="{bg}"/>'
                      for y, w in ((36, 34), (47, 34), (58, 34), (69, 24))))


def newspaper(fg, bg):
    return (f'<rect x="12" y="22" width="76" height="56" rx="4" fill="{fg}"/>'
            f'<rect x="48.5" y="22" width="3" height="56" fill="{bg}"/>'
            f'<rect x="18" y="29" width="25" height="7" rx="2" fill="{bg}"/>'
            + ''.join(f'<rect x="18" y="{y}" width="25" height="3.5" rx="1.5" fill="{bg}"/>' for y in (42, 50, 58, 66))
            + f'<rect x="57" y="29" width="25" height="18" rx="2" fill="{bg}"/>'
            + ''.join(f'<rect x="57" y="{y}" width="25" height="3.5" rx="1.5" fill="{bg}"/>' for y in (54, 62)))


def box(fg, bg):
    return (f'<path d="M 22 44 L 8 30 L 30 24 L 42 44 Z" fill="{fg}"/>'
            f'<path d="M 78 44 L 92 30 L 70 24 L 58 44 Z" fill="{fg}"/>'
            f'<rect x="20" y="44" width="60" height="44" rx="3" fill="{fg}"/>'
            f'<rect x="20" y="49" width="60" height="3" fill="{bg}"/>'
            f'<rect x="46" y="52" width="8" height="16" fill="{bg}" opacity="0.6"/>')


def envelope(fg, bg):
    return (f'<rect x="14" y="26" width="72" height="48" rx="5" fill="{fg}"/>'
            f'<path d="M 17 30 L 50 54 L 83 30" stroke="{bg}" stroke-width="4" fill="none" stroke-linejoin="round"/>'
            f'<path d="M 17 71 L 40 50 M 83 71 L 60 50" stroke="{bg}" stroke-width="3" fill="none"/>')


def pet(fg, bg, x=0.0, s=1.0):
    def t(px, py):
        return P(x + 50 + (px - 50) * s, 50 + (py - 50) * s)
    return (f'<rect x="{x + 50 - 7 * s}" y="{50 - 42 * s}" width="{14 * s}" height="{9 * s}" rx="2" fill="{fg}"/>'
            f'<rect x="{x + 50 - 10 * s}" y="{50 - 31.5 * s}" width="{20 * s}" height="{3 * s}" rx="1.5" fill="{fg}"/>'
            f'<path d="M {t(44, 21)} L {t(56, 21)} L {t(58, 28)} Q {t(70, 34)} {t(70, 46)} L {t(70, 86)} '
            f'Q {t(70, 92)} {t(64, 92)} L {t(36, 92)} Q {t(30, 92)} {t(30, 86)} L {t(30, 46)} Q {t(30, 34)} {t(42, 28)} Z" '
            f'fill="{fg}"/>'
            f'<rect x="{x + 50 - 20 * s}" y="{50 + 6 * s}" width="{40 * s}" height="{12 * s}" fill="{bg}"/>'
            f'<rect x="{x + 50 - 20 * s}" y="{50 + 26 * s}" width="{40 * s}" height="{3 * s}" fill="{bg}"/>')


def can(fg, bg, x=0.0, s=1.0):
    def t(px, py):
        return P(x + 50 + (px - 50) * s, 50 + (py - 50) * s)
    return (f'<path d="M {t(33, 16)} L {t(67, 16)} Q {t(70, 16)} {t(70, 20)} L {t(70, 86)} Q {t(70, 90)} {t(66, 90)} '
            f'L {t(34, 90)} Q {t(30, 90)} {t(30, 86)} L {t(30, 20)} Q {t(30, 16)} {t(33, 16)} Z" fill="{fg}"/>'
            f'<rect x="{x + 50 - 20 * s}" y="{50 - 27 * s}" width="{40 * s}" height="{3 * s}" fill="{bg}"/>'
            f'<rect x="{x + 50 - 20 * s}" y="{50 + 30 * s}" width="{40 * s}" height="{3 * s}" fill="{bg}"/>'
            f'<path d="M {t(30, 52)} Q {t(50, 40)} {t(70, 50)} L {t(70, 58)} Q {t(50, 48)} {t(30, 60)} Z" fill="{bg}"/>')


def tin(fg, bg):
    return (f'<rect x="20" y="30" width="60" height="56" rx="5" fill="{fg}"/>'
            f'<rect x="17" y="26" width="66" height="8" rx="3" fill="{fg}"/>'
            f'<rect x="17" y="82" width="66" height="6" rx="3" fill="{fg}"/>'
            + ''.join(f'<rect x="20" y="{y}" width="60" height="3" fill="{bg}"/>' for y in (40, 72))
            + f'<rect x="28" y="48" width="44" height="18" rx="3" fill="{bg}"/>')


def bottle_can(fg, bg):
    return pet(fg, bg, x=-17, s=0.92) + can(fg, bg, x=20, s=0.72)


def wine(fg, bg, x=0.0, s=1.0):
    def t(px, py):
        return P(x + 50 + (px - 50) * s, 50 + (py - 50) * s)
    return (f'<rect x="{x + 50 - 6 * s}" y="{50 - 44 * s}" width="{12 * s}" height="{9 * s}" rx="1.5" fill="{fg}"/>'
            f'<path d="M {t(45, 16)} L {t(55, 16)} L {t(55, 34)} Q {t(55, 42)} {t(63, 46)} Q {t(68, 49)} {t(68, 57)} '
            f'L {t(68, 88)} Q {t(68, 92)} {t(64, 92)} L {t(36, 92)} Q {t(32, 92)} {t(32, 88)} L {t(32, 57)} '
            f'Q {t(32, 49)} {t(37, 46)} Q {t(45, 42)} {t(45, 34)} Z" fill="{fg}"/>'
            f'<rect x="{x + 50 - 14 * s}" y="{50 + 12 * s}" width="{28 * s}" height="{18 * s}" rx="2" fill="{bg}"/>'
            f'<rect x="{x + 50 - 13 * s}" y="{50 + 2 * s}" width="{3.5 * s}" height="{7 * s}" rx="1.5" fill="{bg}" opacity="0.7"/>')


def jar(fg, bg, x=0.0, s=1.0):
    def t(px, py):
        return P(x + 50 + (px - 50) * s, 50 + (py - 50) * s)
    return (f'<rect x="{x + 50 - 22 * s}" y="{50 - 32 * s}" width="{44 * s}" height="{12 * s}" rx="3" fill="{fg}"/>'
            f'<path d="M {t(30, 34)} L {t(70, 34)} Q {t(74, 34)} {t(74, 39)} L {t(74, 86)} Q {t(74, 92)} {t(68, 92)} '
            f'L {t(32, 92)} Q {t(26, 92)} {t(26, 86)} L {t(26, 39)} Q {t(26, 34)} {t(30, 34)} Z" fill="{fg}"/>'
            f'<rect x="{x + 50 - 19 * s}" y="{50 + 2 * s}" width="{38 * s}" height="{22 * s}" rx="3" fill="{bg}"/>'
            f'<rect x="{x + 50 - 22 * s}" y="{50 - 23 * s}" width="{44 * s}" height="{3 * s}" fill="{bg}"/>')


def bottle_jar(fg, bg):
    return wine(fg, bg, x=-16, s=0.95) + jar(fg, bg, x=21, s=0.62)


def cup(fg, bg):
    return (f'<path d="M 26 16 L 74 16 L 67 87 Q 66.5 92 61.5 92 L 38.5 92 Q 33.5 92 33 87 Z" fill="{fg}"/>'
            f'<path d="M 30.5 40 L 69.5 40 L 69 44 L 31 44 Z" fill="{bg}"/>'
            f'<path d="M 36 50 L 39 82" stroke="{bg}" stroke-width="4" stroke-linecap="round" opacity="0.8"/>')


def binbag(fg, bg):
    return (f'<path d="M 46 26 C 36 10 22 12 27 22 C 31 29 41 29 46 26 Z" fill="{fg}"/>'
            f'<path d="M 54 26 C 64 10 78 12 73 22 C 69 29 59 29 54 26 Z" fill="{fg}"/>'
            f'<ellipse cx="50" cy="28" rx="8" ry="6" fill="{fg}"/>'
            f'<path d="M 44 33 L 56 33 C 84 40 92 62 86 80 Q 82 92 68 92 L 32 92 Q 18 92 14 80 C 8 62 16 40 44 33 Z" '
            f'fill="{fg}"/>'
            f'<path d="M 44 40 Q 34 58 38 84" stroke="{bg}" stroke-width="3.5" fill="none" stroke-linecap="round"/>'
            f'<path d="M 57 40 Q 68 60 63 84" stroke="{bg}" stroke-width="3.5" fill="none" stroke-linecap="round"/>')


def apple(fg, bg):
    return (f'<rect x="48" y="6" width="4" height="12" rx="2" fill="{fg}"/>'
            f'<path d="M 52 12 Q 62 4 70 10 Q 62 18 52 14 Z" fill="{fg}"/>'
            f'<path d="M 28 22 Q 50 12 72 22 Q 68 36 57 38 L 43 38 Q 32 36 28 22 Z" fill="{fg}"/>'
            f'<path d="M 43 38 Q 36 51 43 64 L 57 64 Q 64 51 57 38 Z" fill="{fg}"/>'
            f'<path d="M 43 64 Q 30 67 28 82 Q 50 94 72 82 Q 70 67 57 64 Z" fill="{fg}"/>'
            f'<ellipse cx="50" cy="46" rx="2.6" ry="4" fill="{bg}"/><ellipse cx="50" cy="56" rx="2.6" ry="4" fill="{bg}"/>')


def fish(fg, bg):
    ribs = ''.join(f'<path d="M {x} {50 - h} L {x} {50 + h}" stroke="{fg}" stroke-width="4.5" stroke-linecap="round"/>'
                   for x, h in ((40, 14), (50, 16), (60, 14), (70, 10)))
    return (f'<path d="M 8 50 Q 16 32 32 34 Q 36 50 32 66 Q 16 68 8 50 Z" fill="{fg}"/>'
            f'<circle cx="20" cy="47" r="3" fill="{bg}"/>'
            f'<rect x="30" y="47.5" width="50" height="5" rx="2.5" fill="{fg}"/>' + ribs +
            f'<path d="M 78 50 L 94 36 Q 90 50 94 64 Z" fill="{fg}"/>')


def foodbox(fg, bg):
    return (f'<path d="M 14 46 Q 14 34 26 34 L 74 34 Q 86 34 86 46 L 86 50 L 14 50 Z" fill="{fg}"/>'
            f'<path d="M 16 55 L 84 55 L 79 78 Q 78 82 74 82 L 26 82 Q 22 82 21 78 Z" fill="{fg}"/>'
            f'<rect x="44" y="44" width="12" height="9" rx="2" fill="{fg}"/>'
            f'<path d="M 30 26 Q 26 20 30 14 M 42 26 Q 38 20 42 14" stroke="{fg}" stroke-width="3" fill="none" '
            f'stroke-linecap="round" opacity="0.6"/>')


ICONS = dict(recycle=recycle, wheelie=wheelie, paper=paper, newspaper=newspaper, box=box, envelope=envelope,
             pet=pet, can=can, tin=tin, bottle_can=bottle_can, wine=wine, jar=jar, cup=cup, bottle_jar=bottle_jar,
             binbag=binbag, apple=apple, fish=fish, foodbox=foodbox)


def svg(icon, fg, bg, size):
    return (f'<svg width="{size}" height="{size}" viewBox="0 0 100 100" fill="none" xmlns="http://www.w3.org/2000/svg">'
            f'{ICONS[icon](fg, bg)}</svg>')


def figma_js():
    """The use_figma code: four components BinLabel/<NAME>, 640 x 880, in a row on the first page."""
    data = {}
    for name, (deep, tint, head, main, items) in BINS.items():
        data[name] = dict(deep=deep, tint=tint, head=svg(head, '#FFFFFF', deep, 150), main=svg(main, deep, CARD, 340),
                          items=[svg(i, deep, tint, 92) for i in items])
    return """const D = %s;
const hex = h => ({r: parseInt(h.slice(1,3),16)/255, g: parseInt(h.slice(3,5),16)/255, b: parseInt(h.slice(5,7),16)/255});
const card = hex('%s');
const page = figma.currentPage;
for (const n of page.children.filter(n => n.name.startsWith('BinLabel/'))) n.remove();
const ids = [];
let x = 0;
for (const [name, d] of Object.entries(D)) {
  const c = figma.createComponent();
  c.name = 'BinLabel/' + name;
  c.resize(640, 880);
  c.x = x; c.y = 0; x += 720;
  c.cornerRadius = 36;
  c.fills = [{type: 'SOLID', color: hex(d.deep)}];
  c.clipsContent = true;
  // the white card inside a deep-colour edge
  const inner = figma.createFrame();
  inner.name = 'Card'; inner.resize(604, 844); inner.x = 18; inner.y = 18; inner.cornerRadius = 24;
  inner.fills = [{type: 'SOLID', color: card}];
  c.appendChild(inner);
  // header band with the white symbol
  const band = figma.createRectangle();
  band.name = 'Band'; band.resize(604, 214); band.x = 0; band.y = 0;
  band.topLeftRadius = 24; band.topRightRadius = 24;
  band.fills = [{type: 'SOLID', color: hex(d.deep)}];
  inner.appendChild(band);
  const head = figma.createNodeFromSvg(d.head); head.name = 'Symbol';
  head.x = (604 - 150) / 2; head.y = 30; inner.appendChild(head);
  // the big pictogram
  const main = figma.createNodeFromSvg(d.main); main.name = 'Pictogram';
  main.x = (604 - 340) / 2; main.y = 250; inner.appendChild(main);
  // divider
  const rule = figma.createRectangle();
  rule.name = 'Rule'; rule.resize(500, 4); rule.x = 52; rule.y = 618; rule.cornerRadius = 2;
  rule.fills = [{type: 'SOLID', color: hex(d.deep), opacity: 0.25}];
  inner.appendChild(rule);
  // three chips: what goes in
  const row = figma.createAutoLayout('HORIZONTAL', {name: 'Items', itemSpacing: 36});
  row.fills = [];
  for (let k = 0; k < 3; k++) {
    const chip = figma.createFrame();
    chip.name = 'Item' + k; chip.resize(150, 150); chip.cornerRadius = 75;
    chip.fills = [{type: 'SOLID', color: hex(d.tint)}];
    const ic = figma.createNodeFromSvg(d.items[k]); ic.name = 'Icon';
    ic.x = 29; ic.y = 29; chip.appendChild(ic);
    row.appendChild(chip);
  }
  inner.appendChild(row);
  row.x = (604 - (150 * 3 + 72)) / 2; row.y = 660;
  ids.push(c.id);
}
return {componentIds: ids};
""" % (json.dumps(data), CARD)


if __name__ == '__main__':
    print(figma_js())
