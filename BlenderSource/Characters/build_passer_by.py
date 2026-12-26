"""The careless passer-by who throws rubbish at the screen in Level 3 (D120): a geometric low-poly girl whose face, seams
and creases are drawn on one texture. An original design in the style of late-1990s console models. Run twice:
    python build_passer_by.py                      paints PasserBy.png (needs Pillow)
    blender.exe -b --factory-startup --python-exit-code 1 -P build_passer_by.py [-- sheet.png]
The first also paints PasserBy_Faces.png, her thirteen faces for the talk (MOODS); the material PB_Face shows one of them.
With a sheet path it only draws poses to look at. Without, it exports PasserBy.fbx and saves PasserBy.blend.
She faces +X and is seen from -Y; her right (near) arm throws."""
import math, os, sys
try: import bpy, bmesh
except ImportError: bpy = None
HERE = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.normpath(os.path.join(HERE, '..', '..', 'Assets', '_Project', 'Art', 'Models', 'Characters', 'PasserBy.fbx'))
PNG = OUT.replace('.fbx', '.png'); FACES = OUT.replace('.fbx', '_Faces.png')
# her faces: four across and three down, each the sheet's face panel made CELL wide and high, a row every CELL[2]
MOODS = ('Smile', 'Talk', 'TalkWide', 'Blink', 'Whatever', 'WhateverTalk', 'Laugh', 'Think', 'Shock', 'Embarrassed', 'Sad', 'Happy', 'Annoyed'); CELL = (512, 648, 682)
TAU = math.tau; SIZE = 2048

# ---------------------------------------------------------------- shapes both halves need: rows of (z, x, half depth, half width)
def P3(z, x, rx, ry): return (z, x, rx, ry)
JACKET = [(0.800, 0.0, 0.112, 0.146), (0.842, 0.0, 0.116, 0.150), (0.856, 0.0, 0.142, 0.186), (0.965, 0.0, 0.134, 0.178), (1.040, -0.003, 0.118, 0.172), (1.088, -0.006, 0.097, 0.168), (1.122, -0.008, 0.077, 0.132), (1.152, -0.008, 0.058, 0.066)]
TEE = [(0.755, 0.0, 0.112, 0.150), (0.83, 0.0, 0.106, 0.142)]
COLLAR = [(1.135, -0.008, 0.062, 0.070), (1.192, -0.004, 0.074, 0.080)]
HIPS = [(0.690, 0.0, 0.106, 0.150), (0.760, 0.0, 0.110, 0.146), (0.795, 0.0, 0.092, 0.122)]
CUFFS = [(0.0, 0, 0.074, 0.072), (0.34, 0, 0.084, 0.082), (0.80, 0, 0.098, 0.094), (0.82, 0, 0.102, 0.098), (1.0, 0, 0.103, 0.099)]          # one leg of the shorts, from the top down
SLEEVE = [(0.0, 0.018), (0.03, 0.061), (0.12, 0.073), (0.28, 0.079), (0.50, 0.080), (0.60, 0.084), (0.84, 0.090), (0.875, 0.056), (1.0, 0.052)]                 # share of the arm, radius
LEG = [(0.76, 0.060), (0.60, 0.058), (0.45, 0.045), (0.40, 0.046), (0.345, 0.047), (0.343, 0.051), (0.27, 0.052), (0.15, 0.038), (0.08, 0.036)]   # height, radius
SEG = {'jacket': 10, 'tee': 10, 'collar': 10, 'hips': 10, 'cuff': 8, 'sleeve': 8, 'leg': 8}
def ringpts(rx, ry, n): return [(rx * math.cos(math.pi + TAU * k / n), ry * math.sin(math.pi + TAU * k / n)) for k in range(n + 1)]             # from the back's middle, round the front
def across(rx, ry, n):
    """Metres from the front's middle to each corner of a section, so a drawing keeps its shape."""
    p = ringpts(rx, ry, n); s = [0.0]
    for a, b in zip(p, p[1:]): s.append(s[-1] + math.dist(a, b))
    return [v - s[-1] / 2 for v in s]
ACROSS = {'jacket': across(0.140, 0.183, 10), 'tee': across(0.112, 0.150, 10), 'collar': across(0.070, 0.076, 10), 'hips': across(0.110, 0.147, 10),
          'cuff': across(0.098, 0.094, 8), 'sleeve': across(0.084, 0.084, 8), 'leg': across(0.052, 0.052, 8)}
HAIRN = 24
# panel: corner in pixels, pixels a metre, then the drawing's own left, right, bottom, top
half = lambda n: (ACROSS[n][0], ACROSS[n][-1])
PANEL = {'jacket': (0, 0, 1100, *half('jacket'), 0.79, 1.16), 'hair': (0, 440, 900, -0.54, 0.54, 1.10, 1.61), 'hips': (0, 920, 1100, *half('hips'), 0.68, 0.845),
         'cuff': (0, 1120, 1100, *half('cuff'), 0.0, 0.20), 'sleeve': (0, 1360, 1100, *half('sleeve'), 0.0, 0.46), 'collar': (620, 1720, 1100, *half('collar'), 1.13, 1.195),
         'tee': (620, 1850, 1100, *half('tee'), 0.75, 0.835), 'face': (1240, 0, 2300, -0.150, 0.150, 1.165, 1.545), 'leg': (1190, 890, 1300, *half('leg'), 0.07, 0.77),
         'shoe': (1650, 890, 1400, -0.10, 0.18, 0.0, 0.17), 'shoetop': (1650, 1140, 1400, -0.06, 0.06, -0.10, 0.18), 'hand': (1650, 1550, 1500, -0.05, 0.05, 0.0, 0.15)}
SWATCH = {n: (40 + 80 * i, 2000) for i, n in enumerate(('skin', 'skinshade', 'hair', 'hairdark', 'coral', 'coraldark', 'cream', 'creamdark', 'teal', 'tealdark', 'indigo', 'ink', 'pad'))}
def px(panel, u, v):
    x, y, s, u0, u1, v0, v1 = PANEL[panel]; return x + (u - u0) * s, y + (v1 - v) * s

INK, SKIN, SKIN2, BLUSH = '#2A1E2E', '#F2C7A0', '#DB9C78', '#E98B73'
HAIR, HAIR2, HAIR3 = '#2F3B5C', '#1F2742', '#5B74A6'
TEAL, TEAL2, CREAM, CREAM2, CORAL, CORAL2, INDIGO, INDIGO2, GOLD = '#23918B', '#176A6B', '#F6ECD9', '#D9C7AC', '#EB6250', '#B9433D', '#4A5686', '#353E66', '#F2B84B'

if bpy is None:                                                            # ---------------- the painter
    from PIL import Image, ImageDraw
    A = 2; im = Image.new('RGB', (SIZE * A, SIZE * A), '#808080'); dr = ImageDraw.Draw(im)
    class Pen:
        def __init__(s, n, base):
            s.n = n; s.s = PANEL[n][2]; _, _, _, a, b, c, d = PANEL[n]; s.box = (a, b, c, d); s.poly([(a - .02, c - .01), (b + .02, c - .01), (b + .02, d + .01), (a - .02, d + .01)], base)
        def at(s, pts): return [(x * A, y * A) for x, y in (px(s.n, *p) for p in pts)]
        def poly(s, pts, col): dr.polygon(s.at(pts), fill=col)
        def line(s, pts, w=0.004, col=INK):
            q = s.at(pts); w = max(1, round(w * s.s * A)); dr.line(q, fill=col, width=w, joint='curve')
            for x, y in (q[0], q[-1]): dr.ellipse((x - w / 2, y - w / 2, x + w / 2, y + w / 2), fill=col)
        def dot(s, u, v, ru, rv, col): (x, y), = s.at([(u, v)]); ru *= s.s * A; rv *= s.s * A; dr.ellipse((x - ru, y - rv, x + ru, y + rv), fill=col)
        def both(s, f):
            for k in (-1, 1): f(k)
    for n, c in zip(SWATCH, (SKIN, SKIN2, HAIR, HAIR2, CORAL, CORAL2, CREAM, CREAM2, TEAL, TEAL2, INDIGO, INK, '#3A3244')):
        x, y = SWATCH[n]; dr.rectangle([(x - 38) * A, (y - 38) * A, (x + 38) * A, (y + 38) * A], fill=c)

    # ---- her face, once a mood. The game swaps them (PasserBy_Faces.png); the sheet itself keeps the smile
    WHITE, IRIS, IRIS2, MOUTH, TONGUE = '#FFFFFF', '#2C8C93', '#66C6BE', '#7A2233', '#EE8078'
    LASH = [(.0305, 1.306), (.033, 1.320), (.044, 1.3345), (.060, 1.3405), (.077, 1.3385), (.091, 1.329), (.099, 1.313), (.0925, 1.3115), (.086, 1.3235), (.076, 1.3305), (.060, 1.333), (.046, 1.3285), (.036, 1.317)]
    def face(mood):
        f = Pen('face', SKIN)                                              # a sleepy face that hears nothing but her music
        f.poly([(-.16, 1.55), (.16, 1.55), (.16, 1.40), (.135, 1.345), (.105, 1.372), (.07, 1.338), (.03, 1.365), (-.01, 1.332), (-.05, 1.362), (-.09, 1.335), (-.12, 1.36), (-.16, 1.34)], SKIN2)     # the fringe's shadow
        f.poly([(-.16, 1.55), (.16, 1.55), (.16, 1.41), (-.16, 1.41)], HAIR2)
        def eye(k, lid=0.0, look=(0, 0), small=1.0, tilt=0.0):             # lid: how far it hangs; look: where the iris goes; tilt: the lid's inner end up (+) or down (-)
            X = lambda *p: [(k * a, b) for a, b in p]
            white = X((.032, 1.318), (.045, 1.331), (.078, 1.331), (.093, 1.312), (.086, 1.277), (.066, 1.266), (.043, 1.270), (.034, 1.288)); f.poly(white, WHITE)
            q = f.at([(k * .063 - .06, 1.37), (k * .063 + .06, 1.23)]); spot = tuple(round(v) for c in q for v in c); under = im.crop(spot)
            Y = lambda *p: [(k * (.063 + (a - .063) * small - .005) + look[0], 1.300 + (b - 1.300) * small + look[1]) for a, b in p]      # the irises a little inward: centred in eyes this wide apart, they look past you
            f.poly(Y((.045, 1.330), (.079, 1.330), (.081, 1.290), (.071, 1.270), (.054, 1.270), (.045, 1.290)), IRIS)
            f.poly(Y((.047, 1.303), (.079, 1.303), (.0805, 1.290), (.071, 1.271), (.054, 1.271), (.0455, 1.290)), IRIS2)
            f.poly(Y((.056, 1.318), (.069, 1.318), (.071, 1.300), (.067, 1.286), (.058, 1.286), (.054, 1.300)), INK)
            if small == 1: f.poly([(k * .057 + look[0] + x, z + look[1]) for x, z in ((-.012, 1.317), (-.002, 1.317), (-.002, 1.305), (-.012, 1.305))], WHITE); f.poly([(k * .057 + look[0] + x, z + look[1]) for x, z in ((.006, 1.287), (.012, 1.287), (.012, 1.280), (.006, 1.280))], '#E9FFFB')
            if mood != 'Smile':                                            # an iris that looks aside stays inside the eye
                hole = Image.new('L', under.size, 255); ImageDraw.Draw(hole).polygon([(x - spot[0], y - spot[1]) for x, y in f.at(white)], fill=0); im.paste(under, spot[:2], hole)
            if lid:                                                        # a heavy lid, and the lashes on its edge
                low = lambda a: 1.3335 - lid * .068 + tilt * (.063 - a)
                f.poly(X((.0285, low(.0285)), (.030, 1.325), (.044, 1.338), (.078, 1.338), (.097, 1.318), (.097, low(.097))), SKIN2)
                f.poly(X((.027, low(.027) - .001), (.063, low(.063) + .0065), (.098, low(.098) + .0045), (.1125, low(.112) + .010), (.099, low(.099) - .002), (.063, low(.063) - .001)), INK)
            else:
                f.poly(X(*LASH), INK)                                      # the upper lashes: slim at the nose, fuller outside
                f.poly(X((.0925, 1.3115), (.099, 1.313), (.1135, 1.3265), (.099, 1.3235), (.091, 1.329)), INK); f.poly(X((.091, 1.329), (.1035, 1.3405), (.0865, 1.333)), INK); f.poly(X((.0765, 1.337), (.0855, 1.3475), (.068, 1.3400)), INK)      # three flicks
            f.line(X((.056, 1.2672), (.066, 1.2655), (.0865, 1.2765), (.0915, 1.297)), .0024)      # the lower lashes, on the eye's own edge
            f.poly(X((.0725, 1.2700), (.0800, 1.2738), (.0815, 1.2625)), INK); f.poly(X((.0830, 1.2745), (.0880, 1.2820), (.0940, 1.2715)), INK)
        def shut(k, up):                                                   # closed: an arch when happy (up), a hanging curve in a blink
            q = [(.030 + .066 * t / 8, 1.290 + (1 if up else -1) * .020 * math.sin(math.pi * t / 8) + (-.004 if up else .002)) for t in range(9)]; f.line([(k * a, b) for a, b in q], .0066)
            a, b = q[-1]; f.poly([(k * x, z) for x, z in ((a - .006, b + .004), (a + .012, b + (-.007 if up else .008)), (a - .002, b - .004))], INK); a, b = q[6]; f.poly([(k * x, z) for x, z in ((a - .005, b), (a + .009, b + (.011 if up else -.011)), (a + .005, b))], INK)
        def brows(inner, outer, mid=0.0): f.both(lambda k: f.line([(k * .034, inner), (k * .062, (inner + outer) / 2 + .004 + mid), (k * .094, outer)], .0056, HAIR2))
        def blush(full):
            for k in (-1, 1):
                if full: f.poly([(k * a, b) for a, b in ((.062, 1.238), (.074, 1.248), (.100, 1.248), (.108, 1.238), (.098, 1.227), (.072, 1.227))], '#F0A98C')
                for i in range(3): f.line([(k * (.073 + i * .011), 1.243), (k * (.068 + i * .011), 1.231)], .0028, BLUSH if not full else '#D9604F')
        # every mouth stays above 1.204: the chin turns under at 1.202, where it would show from below
        def opened(w, top, bottom, teeth=0.0, tongue=True, flat=False, cx=0.0):      # an open mouth: flat on top like a grin, or round
            n = 14; low = [(cx + w * math.cos(math.pi * t / n), top - (top - bottom) * math.sin(math.pi * t / n) ** .8) for t in range(n + 1)]; up = [(cx - w, top)] + ([] if flat else [(cx - w * .5, top + (top - bottom) * .28), (cx + w * .5, top + (top - bottom) * .28)])
            f.poly(low + up, MOUTH); h_ = top - bottom
            if tongue: f.poly([(cx + w * .62 * math.cos(math.pi * t / n), bottom + h_ * .06 + h_ * .34 * math.sin(math.pi * t / n)) for t in range(n + 1)], TONGUE)
            if teeth: f.poly([(cx - w * .90, top), (cx + w * .90, top), (cx + w * .80, top - teeth), (cx - w * .80, top - teeth)], WHITE)
            f.line(low + up + [low[0]], .0034)
        both = f.both; smile = lambda: (f.line([(-.017, 1.217), (-.006, 1.214), (.006, 1.215), (.019, 1.221)], .0036), f.line([(-.005, 1.2055), (.007, 1.206)], .0024, SKIN2)); calm = lambda: brows(1.366, 1.362, .003)
        if mood == 'Smile': both(eye); f.both(lambda k: f.line([(k * .034, 1.366), (k * .060, 1.371), (k * .092, 1.362)], .0052, HAIR2)); blush(False); smile()
        if mood == 'Talk': both(eye); calm(); blush(False); opened(.0165, 1.2245, 1.2065, flat=True)
        if mood == 'TalkWide': both(eye); calm(); blush(False); opened(.024, 1.2300, 1.2060, teeth=.006, flat=True)
        if mood == 'Blink': both(lambda k: shut(k, False)); calm(); blush(False); smile()
        if mood == 'Whatever': both(lambda k: eye(k, .46, (.010, .002), tilt=-.05)); blush(False); f.line([(-.019, 1.214), (-.004, 1.2135), (.012, 1.216), (.023, 1.225)], .004); f.line([(.024, 1.230), (.0275, 1.222)], .003)
        if mood == 'WhateverTalk': both(lambda k: eye(k, .46, (.010, .002), tilt=-.05)); blush(False); opened(.016, 1.2230, 1.2065, flat=True, cx=.006); f.line([(.025, 1.230), (.0285, 1.221)], .003)
        if mood == 'Laugh': both(lambda k: shut(k, True)); brows(1.350, 1.342, .004); blush(True); opened(.034, 1.2385, 1.2060, teeth=.0075, flat=True)
        if mood == 'Think': both(lambda k: eye(k, .16, (-.011, .009), tilt=.10 * k)); blush(False); f.line([(-.026, 1.2175), (-.017, 1.2145), (-.007, 1.2175), (.002, 1.2145)], .004)
        if mood == 'Shock': both(lambda k: eye(k, 0, (0, .002), .46)); brows(1.358, 1.350, .006); blush(False); opened(.0140, 1.2250, 1.2065, tongue=False); f.poly([(.118, 1.356), (.1075, 1.327), (.110, 1.318), (.118, 1.314), (.126, 1.318), (.1285, 1.327)], '#BFE6F2'); f.line([(.118, 1.356), (.1075, 1.327), (.110, 1.318), (.118, 1.314), (.126, 1.318), (.1285, 1.327), (.118, 1.356)], .0026)
        if mood == 'Embarrassed': both(lambda k: eye(k, .20, (-.013, -.007), tilt=.16)); blush(True); f.line([(-.020, 1.213), (-.013, 1.2185), (-.006, 1.2125), (.001, 1.2185), (.008, 1.2125), (.015, 1.2185), (.021, 1.214)], .0036)
        if mood == 'Sad': both(lambda k: eye(k, .28, (0, -.008), tilt=.30)); blush(False); f.line([(-.017, 1.2075), (-.007, 1.2155), (.006, 1.2158), (.017, 1.2075)], .004)
        if mood == 'Happy': both(lambda k: shut(k, True)); brows(1.352, 1.344, .004); blush(True); opened(.021, 1.2265, 1.2065, flat=True)
        sulk = lambda: brows(1.3445, 1.3600, .001)                           # the brows pressed down towards the nose, soft at the outside
        if mood == 'Annoyed': both(lambda k: eye(k, .17, (0, .0), tilt=-.17)); sulk(); blush(True); f.line([(-.0125, 1.2090), (-.0065, 1.2150), (.0005, 1.2165), (.0075, 1.2150), (.0135, 1.2090)], .0042)      # a small pout
        f.line([(-.004, 1.252), (.005, 1.246), (-.002, 1.244)], .003, '#B8694F')
    sheet = Image.new('RGB', (SIZE, CELL[2] * -(-len(MOODS) // 4)), SKIN); x, y, k, a, b, c, d = PANEL['face']; w, h = (b - a) * k, (d - c) * k
    for i, mood in enumerate(MOODS):
        face(mood); sheet.paste(im.crop((round(x * A), round(y * A), round((x + w) * A), round((y + h) * A))).resize((CELL[0], CELL[1]), Image.LANCZOS), (i % 4 * CELL[0], i // 4 * CELL[2]))
    face('Smile'); sheet.save(FACES); print('painted', FACES)

    h = Pen('hair', HAIR)                                                  # ---- hair: a jagged shine, strands, one coral streak
    h.poly([(-.56, 1.24), (.56, 1.24), (.56, 1.08), (-.56, 1.08)], HAIR2)
    n = 24; w = 1.08 / n
    for i in range(n):
        u = -.54 + w * i; long = [.0, .035, .012, .05, .02, .042][i % 6]
        h.poly([(u, 1.241), (u + w, 1.241), (u + w * .5, 1.241 + .03 + long * .6)], HAIR2)
        h.poly([(u + w * .06, 1.485 + long * .3), (u + w * .94, 1.485 + long * .3), (u + w * (.75 if i % 2 else .3), 1.485 - .035 - long)], HAIR3)
        if i % 2: h.line([(u, 1.45 - long), (u + .004, 1.33), (u, 1.12)], .0032, INK)
        elif i % 4: h.line([(u, 1.60), (u + .003, 1.53)], .0026, HAIR2)
    h.poly([(.076, 1.61), (.118, 1.61), (.125, 1.10), (.085, 1.10)], CORAL); h.poly([(.079, 1.24), (.123, 1.24), (.123, 1.10), (.085, 1.10)], CORAL2); h.poly([(.079, 1.50), (.119, 1.50), (.10, 1.445)], '#FFA08F')
    h.line([(.078, 1.52), (.081, 1.33), (.085, 1.12)], .003); h.line([(.119, 1.52), (.121, 1.33), (.125, 1.12)], .003)

    j = Pen('jacket', TEAL); a, b = half('jacket')                         # ---- a varsity jacket
    j.poly([(a, .862), (b, .862), (b, .905), (.36, .885), (.27, .925), (.18, .888), (.06, .90), (-.06, .90), (-.18, .888), (-.27, .925), (-.36, .885), (a, .905)], TEAL2)
    j.both(lambda k: j.poly([(k * .19, 1.07), (k * .33, 1.09), (k * .31, .98), (k * .24, .93), (k * .255, 1.0)], TEAL2))              # under the arms
    j.poly([(-.052, 1.17), (.052, 1.17), (.018, 1.055), (-.018, 1.055)], CREAM); j.poly([(-.052, 1.17), (.052, 1.17), (.038, 1.118), (-.038, 1.118)], CREAM2)
    j.line([(-.056, 1.16), (-.018, 1.052), (.018, 1.052), (.056, 1.16)], .0045)
    j.line([(0, 1.052), (0, .79)], .005)
    for i in range(6): z = 1.035 - i * .034; j.dot(.014, z, .0075, .0075, INK); j.dot(.014, z, .0052, .0052, CREAM); j.dot(.0125, z + .0015, .0018, .0018, '#FFFFFF')
    j.poly([(a, .848), (b, .848), (b, .78), (a, .78)], CREAM); j.poly([(a, .834), (b, .834), (b, .824), (a, .824)], CORAL); j.poly([(a, .816), (b, .816), (b, .806), (a, .806)], CORAL)
    u = a
    while u < b: j.line([(u, .846), (u, .79)], .0016, CREAM2); u += .0125
    j.line([(a, .851), (b, .851)], .0045)
    def side(k):
        j.line([(k * .068, .945), (k * .112, .885)], .012, INK); j.line([(k * .068, .945), (k * .112, .885)], .006, CREAM)
        j.line([(k * .155, 1.09), (k * .16, 1.0), (k * .19, .94), (k * .205, .86)], .0032); j.line([(k * .13, .95), (k * .15, .925)], .003); j.line([(k * .15, .90), (k * .172, .893)], .003)
    j.both(side)
    st = lambda cu, cv, r, r2: [(cu + (r if i % 2 == 0 else r2) * math.sin(i * math.pi / 5), cv + (r if i % 2 == 0 else r2) * math.cos(i * math.pi / 5)) for i in range(10)]
    j.poly(st(.092, 1.012, .034, .0165), INK); j.poly(st(.092, 1.012, .0275, .0125), GOLD)
    for off in (a, b):                                                     # the back: a cat with headphones on
        g = lambda *p: [(off + x, z) for x, z in p]
        j.poly(g((-.082, 1.085), (-.06, 1.035), (.06, 1.035), (.082, 1.085), (.092, .975), (.055, .925), (-.055, .925), (-.092, .975)), INK)
        j.poly(g((-.074, 1.068), (-.056, 1.027), (.056, 1.027), (.074, 1.068), (.083, .977), (.051, .933), (-.051, .933), (-.083, .977)), CREAM)
        for k in (-1, 1): j.line(g((k * .046, .99), (k * .034, .996), (k * .022, .99)), .005); j.poly(g((k * .083, 1.0), (k * .104, .995), (k * .104, .955), (k * .083, .95)), CORAL)
        j.line(g((-.012, .968), (0, .961), (.012, .968)), .005)

    s = Pen('sleeve', CREAM); a, b = half('sleeve')                        # ---- v: metres from the shoulder
    L = .46; s.poly([(a, .0), (b, .0), (b, .03), (a, .03)], CREAM2); s.line([(a, .046), (b, .046)], .0045)
    for z in (.20, .222): s.poly([(a, z), (b, z), (b, z + .011), (a, z + .011)], CORAL)
    s.line([(a, .195), (b, .195)], .003); s.line([(a, .238), (b, .238)], .003)
    for u, v, du, dv in ((-.09, .27, .07, .03), (.05, .285, .08, -.025), (-.17, .32, .06, .02), (.12, .13, .07, .025), (-.06, .11, .06, -.02), (.0, .345, .07, .02), (-.2, .16, .05, .02)): s.line([(u, v), (u + du * .5, v + dv * .8), (u + du, v + dv)], .0032); s.poly([(u, v), (u + du * .5, v + dv * .8), (u + du, v + dv), (u + du * .5, v + dv * .8 + .016)], CREAM2)
    s.poly([(a, .372), (b, .372), (b, .402), (a, .402)], CREAM2); s.poly([(a, .402), (b, .402), (b, .47), (a, .47)], TEAL)
    s.poly([(a, .422), (b, .422), (b, .434), (a, .434)], CREAM); u = a
    while u < b: s.line([(u, .404), (u, .46)], .0016, TEAL2); u += .0125
    s.line([(a, .402), (b, .402)], .0045)
    q = Pen('collar', TEAL); a, b = half('collar'); q.poly([(a, 1.155), (b, 1.155), (b, 1.166), (a, 1.166)], CREAM); q.line([(a, 1.192), (b, 1.192)], .004); q.line([(0, 1.13), (0, 1.2)], .02, CREAM2)
    t = Pen('tee', CREAM); a, b = half('tee'); t.poly([(a, .80), (b, .80), (b, .84), (a, .84)], CREAM2); t.line([(a, .7655), (b, .7655)], .0024, CREAM2); t.line([(a, .757), (b, .757)], .004)

    d = Pen('hips', INDIGO); a, b = half('hips')                           # ---- denim shorts
    d.poly([(a, .845), (b, .845), (b, .752), (a, .752)], INDIGO2); d.line([(0, .80), (0, .68)], .004); d.line([(.022, .78), (.018, .725), (0, .708)], .0026, GOLD)
    d.both(lambda k: (d.line([(k * .055, .775), (k * .075, .742), (k * .13, .732)], .004), d.line([(k * .062, .775), (k * .08, .749), (k * .13, .739)], .002, GOLD), d.line([(k * .19, .80), (k * .20, .68)], .0036)))
    c = Pen('cuff', INDIGO); a, b = half('cuff')
    c.poly([(a, .0), (b, .0), (b, .04), (a, .04)], '#6E7DB4'); c.line([(a, .0415), (b, .0415)], .0045); c.line([(a, .003), (b, .003)], .004); c.line([(a, .032), (b, .032)], .002, GOLD)
    for u, v, du, dv in ((-.05, .15, .045, -.02), (-.03, .12, .05, .012), (.08, .10, .05, .02), (.10, .14, .04, -.015), (-.16, .09, .05, .015), (.2, .12, .04, .02), (-.23, .14, .04, -.02)): c.line([(u, v), (u + du, v + dv)], .003); c.poly([(u, v), (u + du, v + dv), (u + du * .6, v + dv * .5 - .014)], INDIGO2)
    c.line([(-.147, .2), (-.147, .042)], .0034); c.line([(.147, .2), (.147, .042)], .0034)

    g = Pen('leg', SKIN); a, b = half('leg')                               # ---- legs: a shadow, the knee, long socks
    g.poly([(a, .77), (b, .77), (b, .585), (.10, .575), (.04, .585), (-.03, .572), (-.1, .585), (a, .575)], SKIN2)
    g.line([(-.022, .445), (-.012, .432), (.012, .43), (.024, .443)], .0032, '#B8694F'); g.line([(-.014, .402), (.004, .397), (.016, .402)], .0026, '#C98262'); g.poly([(-.026, .43), (.026, .43), (.0, .408)], '#E7B089')
    g.poly([(a, .344), (b, .344), (b, .07), (a, .07)], CREAM); g.poly([(a, .15), (b, .15), (b, .07), (a, .07)], CREAM2)
    for z, col in ((.312, CORAL), (.288, TEAL)): g.poly([(a, z), (b, z), (b, z + .013), (a, z + .013)], col)
    u = a
    while u < b: g.line([(u, .284), (u, .262)], .0014, CREAM2); u += .0115
    g.line([(a, .3445), (b, .3445)], .0045); g.line([(-.03, .175), (.0, .165), (.03, .178)], .003, CREAM2); g.line([(-.05, .20), (-.02, .192)], .003, CREAM2)

    for n, base in (('shoe', CREAM), ('shoetop', CREAM)): globals()[n] = Pen(n, base)                                      # ---- chunky trainers
    e = shoe; e.poly([(-.12, .0), (.2, .0), (.2, .036), (-.12, .036)], '#FFFFFF'); e.poly([(-.12, .0), (.2, .0), (.2, .012), (-.12, .012)], CORAL); e.poly([(-.12, .021), (.2, .021), (.2, .0255), (-.12, .0255)], CORAL)
    for i in range(14): e.line([(-.09 + i * .02, .0), (-.088 + i * .02, .010)], .003)
    e.line([(-.12, .037), (.2, .037)], .005); e.poly([(-.12, .04), (-.045, .04), (-.05, .085), (-.12, .095)], TEAL); e.line([(-.045, .04), (-.05, .085), (-.12, .095)], .004)
    e.poly([(-.03, .05), (.03, .052), (.075, .078), (.052, .086), (.018, .068), (-.03, .066)], CORAL); e.line([(-.03, .05), (.03, .052), (.075, .078), (.052, .086), (.018, .068), (-.03, .066), (-.03, .05)], .0036)
    e.poly([(.112, .04), (.2, .04), (.2, .08), (.102, .062)], CREAM2); e.line([(.112, .04), (.102, .064), (.13, .075)], .004)
    e.poly([(-.12, .128), (.05, .128), (.05, .17), (-.12, .17)], TEAL); e.line([(-.12, .127), (.05, .127)], .004)
    e = shoetop; e.poly([(-.026, -.1), (.026, -.1), (.022, .098), (-.022, .098)], TEAL)
    for i in range(5): z = .004 + i * .022; e.line([(-.034, z), (.034, z + .008)], .0085); e.line([(-.034, z), (.034, z + .008)], .0052, '#FFFFFF')
    e.line([(-.024, .098), (.024, .098)], .004); e.line([(-.05, .108), (0, .118), (.05, .108)], .004)
    k = Pen('hand', SKIN); k.poly([(-.06, -.01), (.06, -.01), (.06, .016), (-.06, .016)], SKIN2)
    for u in (-.0145, 0, .0145): k.line([(u, .07), (u, .058)], .0026, '#B8694F')
    im.resize((SIZE, SIZE), Image.LANCZOS).save(PNG); print('painted', PNG); sys.exit()

# ================================================================ Blender
import numpy as np
from mathutils import Vector, Matrix, Quaternion
bpy.ops.wm.read_factory_settings(use_empty=True); sc = bpy.context.scene
MAT = bpy.data.materials.new('PB_Paint'); MAT.use_nodes = True
tex = MAT.node_tree.nodes.new('ShaderNodeTexImage'); tex.image = bpy.data.images.load(PNG); bsdf = next(n for n in MAT.node_tree.nodes if n.type == 'BSDF_PRINCIPLED')
MAT.node_tree.links.new(tex.outputs['Color'], bsdf.inputs['Base Color']); MAT.node_tree.nodes.active = tex; bsdf.inputs['Roughness'].default_value = 0.8
FACE = MAT.copy(); FACE.name = 'PB_Face'
m_ = lambda p, s: Vector((p[0], p[1] * s, p[2]))
SH, EL, WR = (-0.006, 0.142, 1.085), (-0.008, 0.292, 0.905), (0.012, 0.402, 0.745)
HIP, KNEE, ANK = (0.0, 0.074, 0.745), (0.010, 0.084, 0.415), (0.0, 0.090, 0.085)
pieces = []                                                                # (object, one weight list a vertex)
BROW, CROWN = 1.352, 0.66                                                  # the skull, hair and headphones above the brows, pressed down: the eyes sit near the middle of the head
def part(name, verts, faces, uvs, weights, outward=True):
    """faces: corner indices; uvs: per face, per corner, in pixels of the painted sheet; weights: per vertex {bone: share}, or a bone."""
    if weights == 'Head': verts = [Vector((v[0], v[1], min(v[2], BROW + (v[2] - BROW) * CROWN))) for v in verts]
    me = bpy.data.meshes.new(name); me.from_pydata([tuple(v) for v in verts], [], faces); o = bpy.data.objects.new(name, me); sc.collection.objects.link(o); me.materials.append(MAT)
    lay = me.uv_layers.new(name='UVMap')
    for q, uv in zip(me.polygons, uvs):
        for li, (x, y) in zip(q.loop_indices, uv): lay.data[li].uv = (x / SIZE, 1 - y / SIZE)
    if outward: b = bmesh.new(); b.from_mesh(me); bmesh.ops.recalc_face_normals(b, faces=b.faces); b.to_mesh(me); b.free()
    pieces.append((o, [weights] * len(verts) if isinstance(weights, str) else weights)); return o
sw = lambda n, k: [SWATCH[n]] * k
def mirror(f): f(-1, 'R'); f(1, 'L')
def tube(name, rings, us, vs, panel, weights, caps=(None, None), inner=None):
    """rings: lists of n corners, the seam at the back; us: the drawing's place of each corner (n + 1); vs: of each ring."""
    n = len(rings[0]); V = [p for r in rings for p in r]; F, U = [], []
    for i in range(len(rings) - 1):
        for k in range(n):
            k2 = (k + 1) % n; F.append((i * n + k, i * n + k2, (i + 1) * n + k2, (i + 1) * n + k)); U.append([px(panel, us[k], vs[i]), px(panel, us[k + 1], vs[i]), px(panel, us[k + 1], vs[i + 1]), px(panel, us[k], vs[i + 1])])
    for i, c in zip((0, len(rings) - 1), caps):
        if c: F.append(tuple(range(i * n, i * n + n))); U.append(sw(c, n))
    W = [w for w in weights for _ in range(n)] if not isinstance(weights, str) else weights
    o = part(name, V, F, U, W); mid = sum(V, Vector()) / len(V); axis = [sum(q, Vector()) / n for q in rings]
    if inner is not None or None in caps:                                  # an open tube: Blender can't tell its outside, so say which way it faces
        turned = sum((p.center - axis[p.vertices[0] // n]).dot(p.normal) * p.area for p in o.data.polygons if len(p.vertices) == 4 and len(set(v // n for v in p.vertices)) == 2)
        if turned * (-1 if inner else 1) < 0: b = bmesh.new(); b.from_mesh(o.data); bmesh.ops.reverse_faces(b, faces=b.faces); b.to_mesh(o.data); b.free(); print('PB turned', name)
    return o
def level(rows, n): return [[Vector((x + a, b, z)) for a, b in ringpts(rx, ry, n)[:-1]] for z, x, rx, ry in rows]
def trunk(z):                                                              # a turn spreads along the trunk
    w = [float(np.interp(z, (0.80, 0.91, 1.06), k)) for k in np.eye(3)]; return {n: v for n, v in zip(('Hips', 'Spine', 'Chest'), w) if v > 0.001}
tube('Jacket', level(JACKET, 10), ACROSS['jacket'], [r[0] for r in JACKET], 'jacket', [trunk(r[0]) for r in JACKET], ('tealdark', 'cream'))
tube('Tee', level(TEE, 10), ACROSS['tee'], [r[0] for r in TEE], 'tee', [trunk(r[0]) for r in TEE], ('creamdark', None))
col = level(COLLAR, 10); inn = [[p + Vector((-0.008 - p.x, -p.y, 0)) * 0.16 for p in col[1]], [p + Vector((-0.008 - p.x, -p.y, 0)) * 0.12 for p in col[0]]]
tube('Collar', col, ACROSS['collar'], [r[0] for r in COLLAR], 'collar', 'Chest'); tube('CollarIn', [col[1]] + inn, [0.2] * 11, [1.175, 1.175, 1.14], 'collar', 'Chest', inner=True)
def even(o, shade=()):                                                    # her skin beside the face takes the face's even light too, or it stays grey in the shade next to a bright face; shade: the faces painted darker
    o.data.materials.append(FACE); lay = o.data.uv_layers['UVMap']
    for q in o.data.polygons:
        q.material_index = 1; x, y = px('face', 0, 1.390) if q.index in shade else px('face', 0.11, 1.185)
        for li in q.loop_indices: lay.data[li].uv = (x / SIZE, 1 - y / SIZE)
even(tube('Neck', level([(1.12, -0.006, 0.040, 0.042), (1.235, 0.008, 0.038, 0.040)], 6), [0.0] * 7, [0.62, 0.70], 'leg', [{'Chest': 1}, {'Head': 1}]), range(99))
tube('Hip', level(HIPS, 10), ACROSS['hips'], [r[0] for r in HIPS], 'hips', 'Hips', ('indigo', 'indigo'))

HAND = {}                                                                  # where her right hand's joints are
def limbs(s, n):
    sh, el, wr = m_(SH, s), m_(EL, s), m_(WR, s); up, lo = (el - sh), (wr - el); LU, LL = up.length, lo.length; far = LU + LL
    def along(t):                                                          # a point down the arm, and its direction
        d = t * far; blend = min(1, max(0, (d - LU + 0.05) / 0.10)); return (sh + up * (d / LU) if d < LU else el + lo * ((d - LU) / LL)), (up.normalized() * (1 - blend) + lo.normalized() * blend).normalized()
    rings, W = [], []
    for i, (t, r) in enumerate(SLEEVE):
        c, d = along(t); c = c - up.normalized() * (0.015 if i == 0 else 0); side = Vector((1, 0, 0)); side = (side - d * side.dot(d)).normalized(); out = d.cross(side) * s     # out: away from the body
        rings.append([c + side * (r * math.cos(math.pi + TAU * k / 8)) + out * (r * math.sin(math.pi + TAU * k / 8)) for k in range(8)])
        W.append({'Chest': 1} if i == 0 else {'Chest': .5, 'Up' + n: .5} if t < 0.05 else ({'Up' + n: 1} if t < 0.45 else {'Up' + n: 0.55, 'Low' + n: 0.45} if t < 0.55 else {'Low' + n: 1}))
    tube('Sleeve' + n, rings, ACROSS['sleeve'], [0.46 * t for t, _ in SLEEVE], 'sleeve', W, (None, 'tealdark'))
    # the hand: a palm and five straight-edged fingers, the thumb forward
    d = lo.normalized(); f = Vector((1, 0, 0)); f = (f - d * f.dot(d)).normalized(); palm = f.cross(d) * s                    # palm: towards the body
    if palm.y * s > 0: palm = -palm
    on = lambda bone: bone if n == 'R' else 'HandL'                        # her right hand can close: she picks up her rubbish with it
    def stick(name, a, b, wa, wb, ta, tb, across, thick, dark=False, bone=None):
        V = [p + across * (x * w) + thick * (y * t) for p, w, t in ((a, wa, ta), (b, wb, tb)) for x, y in ((-1, -1), (1, -1), (1, 1), (-1, 1))]
        F = [(0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7), (0, 1, 2, 3), (4, 5, 6, 7)]
        U = [[SWATCH['skin' if (V[i] - a).dot(thick) < 0 else 'skinshade'] for i in q] for q in F]; U = [[u[0]] * 4 for u in U]
        U[0] = [px('hand', *p) for p in ((-0.028, 0.02), (0.028, 0.02), (0.028, 0.075), (-0.028, 0.075))] if dark else U[0]
        part(name, V, F, U, bone or 'Hand' + n)
    a = wr - d * 0.012; b = wr + d * 0.062; stick('Palm' + n, a, b, 0.021, 0.030, 0.014, 0.012, f, palm, True)
    for i in range(4):
        o = b + f * (0.0225 - 0.015 * i) - d * 0.004; ln = (0.044, 0.051, 0.047, 0.036)[i]; m = o + (d * 0.86 + palm * 0.28 + f * (0.10 - 0.07 * i)) * ln * 0.55; e = m + (d * 0.72 + palm * 0.62) * ln * 0.55
        stick('Fa' + n, o, m, 0.0070, 0.0066, 0.0085, 0.0078, f, palm, bone=on('FingerR')); stick('Fb' + n, m - (m - o) * 0.06, e, 0.0066, 0.0046, 0.0078, 0.0050, f, palm, bone=on('FingertipR'))
    o = a + d * 0.024 + f * 0.016; m = o + (d * 0.55 + f * 0.75 + palm * 0.15).normalized() * 0.034; e = m + (d * 0.9 + f * 0.30 + palm * 0.2).normalized() * 0.028
    stick('Ta' + n, o, m, 0.0095, 0.0082, 0.0095, 0.0085, d, palm, bone=on('ThumbR')); stick('Tb' + n, m - (m - o) * 0.08, e, 0.0082, 0.0050, 0.0085, 0.0052, f, palm, bone=on('ThumbtipR'))
    if n == 'R': HAND.update(d=d, f=f, palm=palm, finger=b, fingertip=b + (d * 0.86 + palm * 0.28) * 0.0245, thumb=o, thumbtip=m)

    hip, kn, an = m_(HIP, s), m_(KNEE, s), m_(ANK, s); rings, W = [], []
    for z, r in LEG:
        t = (z - an.z) / (kn.z - an.z); c = an.lerp(kn, t) if z < kn.z else kn.lerp(hip, (z - kn.z) / (hip.z - kn.z)); back = -0.012 if 0.2 < z < 0.33 else 0
        rings.append([Vector((c.x + back + r * math.cos(math.pi + TAU * k / 8) * 1.06, c.y + r * math.sin(math.pi + TAU * k / 8), z)) for k in range(8)])
        W.append({'Thigh' + n: 1} if z > 0.44 else {'Shin' + n: 1} if z < 0.41 else {'Thigh' + n: 0.5, 'Shin' + n: 0.5})
    tube('Leg' + n, rings, ACROSS['leg'], [z for z, _ in LEG], 'leg', W)
    top, bottom = 0.755, 0.560; rings = []
    for t, _, rx, ry in CUFFS: z = top + (bottom - top) * t; c = hip.lerp(kn, (hip.z - z) / (hip.z - kn.z)); rings.append([Vector((c.x + a, c.y + s * 0.004 + b, z)) for a, b in ringpts(rx, ry, 8)[:-1]])
    tube('Cuff' + n, rings, ACROSS['cuff'], [0.195 * (1 - t) for t, *_ in CUFFS], 'cuff', [{'Hips': 0.7, 'Thigh' + n: 0.3}] + [{'Thigh' + n: 1}] * 4, (None, 'ink'))

    # the trainer: a flared sole, a wedge-shaped upper and a padded collar
    def plan(k): return [(-0.088, 0.024), (-0.078, 0.040), (-0.03, 0.045), (0.06, 0.053), (0.115, 0.054), (0.155, 0.040), (0.168, 0.018)] if k else [(-0.080, 0.020), (-0.070, 0.036), (-0.03, 0.041), (0.06, 0.048), (0.110, 0.048), (0.146, 0.034), (0.156, 0.015)]
    def shoe_uv(pts, nrm):
        if nrm.z > 0.45: return [px('shoetop', (p.y - an.y), p.x) for p in pts]
        return [px('shoe', p.x, p.z) for p in pts]
    V, F, U = [], [], []
    half_ = [plan(1), plan(1), plan(0)]; Z = [0.0, 0.026, 0.037]
    loops = [[Vector((x, an.y + y, z)) for x, y in pl] + [Vector((x, an.y - y, z)) for x, y in reversed(pl)] for pl, z in zip(half_, Z)]
    tops = [0.098, 0.112, 0.116, 0.088, 0.066, 0.053, 0.047]; pl = [(-0.074, 0.014), (-0.064, 0.026), (-0.03, 0.031), (0.055, 0.030), (0.105, 0.032), (0.136, 0.024), (0.146, 0.010)]
    loops.append([Vector((x, an.y + y, z)) for (x, y), z in zip(pl, tops)] + [Vector((x, an.y - y, z)) for (x, y), z in reversed(list(zip(pl, tops)))])
    N = len(loops[0]); V = [p for l in loops for p in l]
    for i in range(3):
        for k in range(N): F.append((i * N + k, i * N + (k + 1) % N, (i + 1) * N + (k + 1) % N, (i + 1) * N + k))
    for k in range(6): F.append((3 * N + k, 3 * N + k + 1, 3 * N + N - 2 - k, 3 * N + N - 1 - k))
    F.append(tuple(range(N)))
    for q in F:
        p = [V[i] for i in q]; nr = (p[1] - p[0]).cross(p[2] - p[0]).normalized(); mid = sum(p, Vector()) / len(p); nr = -nr if nr.dot(mid - Vector((0.03, an.y, 0.04))) < 0 else nr
        U.append(sw('coraldark', len(q)) if nr.z < -0.9 else shoe_uv(p, nr))
    part('Shoe' + n, V, F, U, 'Foot' + n)
    rings = [[Vector((an.x - 0.004 + dx + rx * math.cos(math.pi + TAU * k / 8), an.y + ry * math.sin(math.pi + TAU * k / 8), z + (0.012 if k == 0 else 0))) for k in range(8)] for z, dx, rx, ry in ((0.098, 0.0, 0.056, 0.036), (0.130, -0.002, 0.052, 0.045), (0.150, -0.004, 0.047, 0.043))]
    tube('Pad' + n, rings, [-0.06] * 9, [0.11, 0.135, 0.16], 'shoe', 'Foot' + n, (None, 'tealdark'))
mirror(limbs)

# the head: flat planes, the face on the front ones
CX = 0.016
HEAD = [(1.181, 0.080, 0.020, 0.020), (1.202, 0.106, 0.077, 0.030), (1.240, 0.118, 0.110, 0.085), (1.300, 0.124, 0.128, 0.120), (1.375, 0.126, 0.136, 0.130), (1.455, 0.112, 0.130, 0.128), (1.525, 0.070, 0.092, 0.095)]          # z, front, half width, back
CUT = [(-1, 0), (-0.88, -0.58), (-0.40, -0.96), (0.18, -1.0), (0.72, -0.80), (0.95, -0.42), (1, 0), (0.95, 0.42), (0.72, 0.80), (0.18, 1.0), (-0.40, 0.96), (-0.88, 0.58)]
rings = [[Vector((CX + (fr if a > 0 else bk) * a, w * b, z)) for a, b in CUT] for z, fr, w, bk in HEAD]
rings[0] = [Vector((CX + 0.074 + 0.018 * a, .034 * b, HEAD[0][0])) for a, b in CUT]      # the chin's tip is small and in front, the underside rises to the neck: a flat plate there showed as a dark patch when she looks up
V = [p for r in rings for p in r]; n = 12; F = [(i * n + k, i * n + (k + 1) % n, (i + 1) * n + (k + 1) % n, (i + 1) * n + k) for i in range(6) for k in range(n)] + [tuple(range(n)), tuple(range(72, 84))]
def front(q): return len(q) == 4 and sum(V[i].x for i in q) / 4 > CX + 0.01 and sum(V[i].z for i in q) / 4 > HEAD[1][0]      # not the chin's underside: a big mouth would go on there
def bare(q): return not front(q) and sum(V[i].z for i in q) / len(q) < 1.36                     # under the chin and the jaw's corners
U = [[px('face', V[i].y, V[i].z) for i in q] if front(q) else [px('face', 0.11, 1.185)] * len(q) if bare(q) else sw('hairdark', len(q)) for q in F]      # plain skin of the face panel, the same in every mood
head = part('Head', V, F, U, 'Head'); head.data.materials.append(FACE)
for q in head.data.polygons: q.material_index = int(front(q.vertices) or bare(q.vertices))      # all her skin takes the face's even light: with the other material these went grey when she looked up, like a beard
nx = CX + 0.1185; V = [Vector((nx, -0.009, 1.243)), Vector((nx, 0.009, 1.243)), Vector((nx + 0.004, 0, 1.285)), Vector((nx + 0.0135, 0, 1.250))]
even(part('Nose', V, [(0, 3, 2), (3, 1, 2), (0, 1, 3), (0, 2, 1)], [sw('skin', 3), sw('skin', 3), sw('skinshade', 3), sw('skin', 3)], 'Head'), (2,))

# hair: a shell of wide locks with a jagged edge, short over the face, long at the cheeks and the nape
def hem(a):                                                                # a: degrees from the front; the edge's height there
    a = abs(a)
    return 1.338 if a < 50 else 1.165 if a < 78 else 1.150 if a < 130 else 1.130
cols = HAIRN; V = []; ROWS = [(1.603, 0.0, 0.0), (1.588, 0.075, 0.080), (1.540, 0.130, 0.136), (1.465, 0.156, 0.166), (1.385, 0.161, 0.174)]
def hair(u):
    pass
grid = []
for k in range(cols):
    ph = math.pi + TAU * k / cols; deg = math.degrees(math.atan2(math.sin(ph), math.cos(ph))); long = k % 2; h = hem(deg) + (0.042 if long else -0.012) * (0.8 if abs(deg) < 50 else 1.0)
    if abs(deg) < 1: h = 1.352
    ridge = 0.007 if not long else -0.006; col_ = []
    for i, (z, rx, ry) in enumerate(ROWS[1:]): r = ridge * i / 4; col_.append(Vector((0.004 + (rx + r) * math.cos(ph), (ry + r) * math.sin(ph), z)))
    flare = 1.07 if abs(deg) > 60 else 1.0; tip = 0.96 if abs(deg) < 60 else (0.98 if abs(deg) < 80 else 1.10)
    zm = 1.385 + (h - 1.385) * 0.58; col_.append(Vector((0.004 + (0.161 * flare + ridge) * math.cos(ph), (0.174 * flare + ridge) * math.sin(ph), zm))); col_.append(Vector((0.004 + (0.161 * tip) * math.cos(ph), (0.174 * tip) * math.sin(ph), h)))
    grid.append(col_)
R_ = len(grid[0]); V = [grid[k][i] for i in range(R_) for k in range(cols)]; inner = [Vector((0.004, 0, p.z)).lerp(p, 0.90) for p in V]; apex = Vector((-0.004, 0, 1.600)); base = len(V); V = V + inner + [apex]
U = []; F = []; us = [-0.54 + 1.08 * k / cols for k in range(cols + 1)]
for i in range(R_ - 1):
    for k in range(cols):
        k2 = (k + 1) % cols; q = (i * cols + k, i * cols + k2, (i + 1) * cols + k2, (i + 1) * cols + k); F.append(q); U.append([px('hair', us[k], V[q[0]].z), px('hair', us[k + 1], V[q[1]].z), px('hair', us[k + 1], V[q[2]].z), px('hair', us[k], V[q[3]].z)])
        F.append(tuple(base + j for j in reversed(q))); U.append(sw('hairdark', 4))
for k in range(cols):
    k2 = (k + 1) % cols; F.append((k2, k, len(V) - 1)); U.append([px('hair', us[k + 1], 1.588), px('hair', us[k], 1.588), px('hair', (us[k] + us[k + 1]) / 2, 1.605)])
    a, b = (R_ - 1) * cols + k, (R_ - 1) * cols + k2; F.append((a, b, base + b, base + a)); U.append(sw('hairdark', 4))
part('Hair', V, F, U, 'Head')
def spike(name, a, m, b, w, col1='hair', col2='hairdark'):                 # a lock standing out: thick at a, bent at m, sharp at b
    d = (m - a).normalized(); s_ = d.cross(Vector((0, 0, 1)) if abs(d.z) < 0.9 else Vector((1, 0, 0))).normalized(); t_ = s_.cross(d)
    V = [a + s_ * w, a - s_ * w, a + t_ * w * 0.7, a - t_ * w * 0.7, m + s_ * w * 0.8, m - s_ * w * 0.8, m + t_ * w * 0.55, m - t_ * w * 0.55, b]
    F = [(0, 2, 6, 4), (2, 1, 5, 6), (1, 3, 7, 5), (3, 0, 4, 7), (4, 6, 8), (6, 5, 8), (5, 7, 8), (7, 4, 8)]; part(name, V, F, [sw(col1 if any(j in (2, 6) for j in q) else col2, len(q)) for q in F], 'Head')
for s in (-1, 1):
    spike('Flick', Vector((-0.07, s * 0.150, 1.235)), Vector((-0.085, s * 0.200, 1.180)), Vector((-0.120, s * 0.262, 1.176)), 0.034)
    spike('Flick', Vector((-0.12, s * 0.085, 1.215)), Vector((-0.170, s * 0.110, 1.160)), Vector((-0.232, s * 0.135, 1.150)), 0.036)
spike('Sprout', Vector((-0.01, 0.012, 1.592)), Vector((0.000, 0.030, 1.652)), Vector((0.072, 0.058, 1.672)), 0.014)

# headphones: a squared band and eight-sided cups
def slab(name, path, w, t, ax, col1, col2):                                # path: (point, outward)
    V, F, U = [], [], []
    for p, o in path: V += [p + ax * w + o * t, p - ax * w + o * t, p - ax * w - o * t, p + ax * w - o * t]
    for i in range(len(path) - 1):
        for k in range(4): F.append((i * 4 + k, i * 4 + (k + 1) % 4, i * 4 + 4 + (k + 1) % 4, i * 4 + 4 + k)); U.append(sw((col1, col2, col2, col2)[k], 4))
    part(name, V, F, U, 'Head')
C = Vector((-0.012, 0, 1.335)); path = []
for i in range(13): a = math.pi * i / 12; o = Vector((0, math.cos(a), math.sin(a))); path.append((C + Vector((0, 0.200 * o.y, 0.288 * o.z)), Vector((0, o.y / 0.2, o.z / 0.288)).normalized()))
slab('Band', path, 0.017, 0.0085, Vector((1, 0, 0)), 'coral', 'coraldark')
def cup(s, n):
    for nm, y0, y1, r0, r1, side_, cap in (('Cushion', 0.160, 0.192, 0.050, 0.056, 'pad', 'pad'), ('Cup', 0.190, 0.222, 0.062, 0.050, 'coral', 'coral'), ('Badge', 0.221, 0.2265, 0.030, 0.027, 'coraldark', 'cream')):
        V = [C + Vector((r * math.cos(TAU * (k + .5) / 8), s * y, -0.012 + r * 1.12 * math.sin(TAU * (k + .5) / 8))) for y, r in ((y0, r0), (y1, r1)) for k in range(8)]
        part(nm, V, [(k, (k + 1) % 8, 8 + (k + 1) % 8, 8 + k) for k in range(8)] + [tuple(range(8)), tuple(range(8, 16))], [sw(side_, 4)] * 8 + [sw(side_, 8), sw(cap, 8)], 'Head')
mirror(cup)

# ---------------------------------------------------------------- bones and weights
arm = bpy.data.objects.new('PB_Rig', bpy.data.armatures.new('PB_Rig')); sc.collection.objects.link(arm)
bpy.ops.object.select_all(action='DESELECT'); arm.select_set(True); bpy.context.view_layer.objects.active = arm; bpy.ops.object.mode_set(mode='EDIT')
PARENT, BH, BT = {}, {}, {}
def bone(n, a, b, parent=None):
    q = arm.data.edit_bones.new(n); q.head, q.tail = a, b; BH[n], BT[n], PARENT[n] = Vector(a), Vector(b), parent
    if parent: q.parent = arm.data.edit_bones[parent]
bone('Hips', (0, 0, 0.76), (0, 0, 0.86)); bone('Spine', (0, 0, 0.86), (0, 0, 0.99), 'Hips'); bone('Chest', (0, 0, 0.99), (0, 0, 1.17), 'Spine')
bone('Neck', (0, 0, 1.17), (0.012, 0, 1.3), 'Chest'); bone('Head', (0.012, 0, 1.3), (0.03, 0, 1.6), 'Neck')
for s, n in ((-1, 'R'), (1, 'L')):
    sh, el, wr = m_(SH, s), m_(EL, s), m_(WR, s); tip = wr + (wr - el).normalized() * 0.12
    bone('Clav' + n, (0, s * 0.03, 1.13), sh, 'Chest'); bone('Up' + n, sh, el, 'Clav' + n); bone('Low' + n, el, wr, 'Up' + n); bone('Hand' + n, wr, tip, 'Low' + n)
    if n == 'R':
        for a, b in (('Finger', 'Fingertip'), ('Thumb', 'Thumbtip')): h, t = HAND[a.lower()], HAND[b.lower()]; bone(a + n, h, t, 'Hand' + n); bone(b + n, t, t + (t - h), a + n)
    hip, kn, an = m_(HIP, s), m_(KNEE, s), m_(ANK, s)
    bone('Thigh' + n, hip, kn, 'Hips'); bone('Shin' + n, kn, an, 'Thigh' + n); bone('Foot' + n, an, an + Vector((0.13, 0, -0.045)), 'Shin' + n)
bpy.ops.object.mode_set(mode='OBJECT')
for o, weights in pieces:
    groups = {}
    for i, w in enumerate(weights):
        for b, v in ({w: 1.0} if isinstance(w, str) else w).items():
            if b not in groups: groups[b] = o.vertex_groups.new(name=b)
            groups[b].add([i], v, 'REPLACE')
# The game's ink outline pushes the model out along its normals, which split at every hard edge and leave gaps. A smooth
# copy just under each part's surface carries the unbroken line.
for o, _ in list(pieces):
    c = o.copy(); c.data = o.data.copy(); c.data.polygons.foreach_set('material_index', [0] * len(c.data.polygons)); sc.collection.objects.link(c); c.data.polygons.foreach_set('use_smooth', [True] * len(c.data.polygons)); n = [v.normal.copy() for v in c.data.vertices]
    for v, k in zip(c.data.vertices, n): v.co -= k * 0.0012
    pieces.append((c, None))
bpy.ops.object.select_all(action='DESELECT')
for o, _ in pieces: o.select_set(True)
bpy.context.view_layer.objects.active = pieces[0][0]; bpy.ops.object.join(); body = bpy.context.object; body.name = body.data.name = 'PasserBy_Mesh'
body.parent = arm; m = body.modifiers.new('Armature', 'ARMATURE'); m.object = arm
loose = sum(1 for v in body.data.vertices if not v.groups); print('PB tris', sum(len(q.vertices) - 2 for q in body.data.polygons), 'unweighted', loose); assert loose == 0
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__))); from trim_hidden import trim; trim([body])

# ---------------------------------------------------------------- the two clips
def R(axis, deg): return Matrix.Rotation(math.radians(deg), 3, axis)
def cyc(table, t):                                                         # smooth through (time, value) pairs, round and round
    p = sorted(table); n = len(p); t %= 1; i = max([k for k in range(n) if p[k][0] <= t], default=-1)
    q = lambda k: (p[k % n][0] + k // n, np.array(p[k % n][1], float)); (t0, a), (t1, b), (t2, c), (t3, d) = (q(i + k) for k in (-1, 0, 1, 2)); u = (t - t1) / (t2 - t1); h = t2 - t1
    m1, m2 = (c - a) / (t2 - t0) * h, (d - b) / (t3 - t1) * h
    return (2 * u ** 3 - 3 * u * u + 1) * b + (u ** 3 - 2 * u * u + u) * m1 + (3 * u * u - 2 * u ** 3) * c + (u ** 3 - u * u) * m2
THIGH = [(0, 24), (0.12, 20), (0.3, 4), (0.5, -13), (0.6, -8), (0.74, 18), (0.87, 29)]       # degrees forward
KNEEB = [(0, 4), (0.12, 15), (0.3, 5), (0.46, 9), (0.6, 40), (0.72, 58), (0.86, 24), (0.95, 4)]
FOOTP = [(0, 16), (0.1, 0), (0.38, 0), (0.52, -22), (0.62, -42), (0.76, -14), (0.9, 12)]       # toes up
def aim(n, d, roll=None):                                                  # turns a bone from its rest direction to d
    return (BT[n] - BH[n]).normalized().rotation_difference(Vector(d).normalized()).to_matrix()
def pose(clip, t):
    D = {}; two = 2 * TAU * t
    D['Hips'] = R('Z', -6 * math.cos(TAU * t)) @ R('X', 2.5 * math.sin(TAU * t)) @ R('Y', 3)
    D['Spine'] = R('Z', 0) @ R('Y', 3); D['Chest'] = R('Z', 8 * math.cos(TAU * t)) @ R('Y', 2 + 1.2 * math.cos(two)); D['Neck'] = R('Y', 6)
    D['Head'] = R('Z', -10) @ R('Y', 6 + 4 * math.cos(two + 0.6)) @ R('X', 3 * math.sin(TAU * t))                 # nods along to the music
    for n, ph in (('R', 0.0), ('L', 0.5)):
        u = t + ph; D['Thigh' + n] = R('Y', -float(cyc(THIGH, u))); D['Shin' + n] = D['Thigh' + n] @ R('Y', float(cyc(KNEEB, u))); D['Foot' + n] = R('Y', -float(cyc(FOOTP, u)))
    sw = -math.cos(TAU * t); a = 26 * sw; e = 24 + 12 * sw                  # the right arm goes with the left leg
    ang = math.radians(a); D['ClavR'] = D['Chest']; D['UpR'] = aim('UpR', (math.sin(ang), -0.3, -math.cos(ang))); f = math.radians(a + e); D['LowR'] = aim('LowR', (math.sin(f), -0.05, -math.cos(f))); D['HandR'] = D['LowR']
    a = -26 * sw; e = 24 - 12 * sw; ang = math.radians(a); D['ClavL'] = D['Chest']; D['UpL'] = aim('UpL', (math.sin(ang), 0.3, -math.cos(ang))); f = math.radians(a + e); D['LowL'] = aim('LowL', (math.sin(f), 0.12, -math.cos(f))); D['HandL'] = D['LowL']
    if clip == 'Throw':
        # chest turn to the player, head turn, upper arm and forearm directions: ready, wind up, let go (0.5), follow through
        K = {'c': [(0, 0), (0.28, -14), (0.42, -34), (0.52, -58), (0.68, -52), (1, 0)], 'h': [(0, -10), (0.25, -42), (0.5, -62), (0.7, -55), (1, -10)], 'l': [(0, 2), (0.28, -7), (0.52, 13), (0.68, 15), (1, 2)],
             'u': [(0, (0.1, -0.2, -1)), (0.15, (-0.45, -0.7, -0.35)), (0.3, (-0.75, -0.6, 0.22)), (0.42, (-0.25, -0.95, 0.4)), (0.52, (0.3, -1, 0.22)), (0.68, (0.55, -0.75, -0.45)), (0.84, (0.35, -0.4, -0.9)), (1, (0.1, -0.2, -1))],
             'f': [(0, (0.3, -0.1, -1)), (0.15, (0.1, -0.45, 0.6)), (0.3, (-0.35, 0.1, 1)), (0.42, (-0.25, -0.35, 1)), (0.52, (0.22, -1, 0.35)), (0.68, (0.6, -0.7, -0.6)), (0.84, (0.5, -0.2, -0.85)), (1, (0.3, -0.1, -1))]}
        def at(key):
            p = K[key]; ts = [q[0] for q in p]; V = np.array([np.atleast_1d(q[1]) for q in p], float); i = min(max(np.searchsorted(ts, t, 'right') - 1, 0), len(p) - 2); h = ts[i + 1] - ts[i]; u = (t - ts[i]) / h
            m = [(V[min(j + 1, len(p) - 1)] - V[max(j - 1, 0)]) / (ts[min(j + 1, len(p) - 1)] - ts[max(j - 1, 0)]) * h * (0 if j in (0, len(p) - 1) else 1) for j in (i, i + 1)]
            return (2 * u ** 3 - 3 * u * u + 1) * V[i] + (u ** 3 - 2 * u * u + u) * m[0] + (3 * u * u - 2 * u ** 3) * V[i + 1] + (u ** 3 - u * u) * m[1]
        D['Hips'] = R('Y', 3); D['Spine'] = R('Z', float(at('c')[0]) * 0.35) @ R('Y', 3); D['Chest'] = R('Z', float(at('c')[0])) @ R('Y', float(at('l')[0]))
        D['ClavR'] = D['ClavL'] = D['Chest']; D['Neck'] = R('Z', float(at('h')[0]) * 0.6) @ R('Y', 4); D['Head'] = R('Z', float(at('h')[0])) @ R('Y', 5)
        D['UpR'] = aim('UpR', at('u')); D['LowR'] = aim('LowR', at('f')); D['HandR'] = D['LowR']
    P = {}
    for n in ORDER: p = PARENT[n]; D.setdefault(n, D.get(p)); P[n] = P[p] + D[p] @ (BH[n] - BH[p]) if p else Vector(BH[n])
    low = min(min((P['Foot' + n] + D['Foot' + n] @ (Vector((x, BH['Foot' + n].y, 0)) - BH['Foot' + n])).z for x in (-0.085, 0.165)) for n in 'RL')
    for n in ORDER: P[n] = P[n] - Vector((0, 0, low))
    return D, P
ORDER = [b.name for b in arm.data.bones]; REST = {b.name: b.matrix_local.copy() for b in arm.data.bones}
FPS = 30; sc.render.fps = FPS; LEN = {'Walk': 30, 'Throw': 27}; arm.animation_data_create(); actions = {}
for b in arm.pose.bones: b.rotation_mode = 'QUATERNION'
for clip, frames in LEN.items():
    act = bpy.data.actions.new(clip); act.use_fake_user = True; arm.animation_data.action = act; last = {}
    for f in range(frames + 1):
        D, P = pose(clip, f / frames if clip == 'Throw' else (f / frames) % 1); W = {}
        for n in ORDER:
            W[n] = Matrix.Translation(P[n]) @ D[n].to_4x4() @ Matrix.Translation(-BH[n]) @ REST[n]; p = PARENT[n]
            loc = (REST[p].inverted() @ REST[n]).inverted() @ (W[p].inverted() @ W[n]) if p else REST[n].inverted() @ W[n]
            q = loc.to_quaternion()
            if n in last and last[n].dot(q) < 0: q.negate()
            last[n] = q; pb = arm.pose.bones[n]; pb.rotation_quaternion = q; pb.keyframe_insert('rotation_quaternion', frame=f)
            if not p: pb.location = loc.translation; pb.keyframe_insert('location', frame=f)
    actions[clip] = act
xs = [pose('Walk', t)[1]['FootR'].x for t in (0.12, 0.38)]; print('PB stride', round((xs[0] - xs[1]) / 0.26, 3))
sc.frame_start, sc.frame_end = 0, LEN['Walk']

if '--' in sys.argv:
    out = sys.argv[-1]; W_, H_ = 300, 420; aim_at = Vector((0, 0, 0.95)); yaw = math.radians(30)
    cam = bpy.data.objects.new('Cam', bpy.data.cameras.new('Cam')); sc.collection.objects.link(cam); sc.camera = cam; cam.data.sensor_fit = 'VERTICAL'; cam.data.angle = math.radians(34)
    cam.location = aim_at + Vector((math.sin(yaw) * 3.1, -math.cos(yaw) * 3.1, 0.12)); cam.rotation_euler = (aim_at - cam.location).to_track_quat('-Z', 'Y').to_euler()
    sc.render.engine = 'BLENDER_WORKBENCH'; sh = sc.display.shading; sh.light = 'STUDIO'; sh.color_type = 'TEXTURE'; sh.show_cavity = False; sh.show_object_outline = True; sc.display.render_aa = '8'; sc.view_settings.view_transform = 'Standard'
    def shot(w, h, path): sc.render.resolution_x, sc.render.resolution_y = w, h; sc.render.filepath = path; bpy.ops.render.render(write_still=True)
    def load(path, w, h): im = bpy.data.images.load(path, check_existing=False); a = np.empty(w * h * 4, np.float32); im.pixels.foreach_get(a); bpy.data.images.remove(im); return a.reshape(h, w, 4)
    sheet = np.zeros((H_ * 2, W_ * 6, 4), np.float32)
    for r, (clip, times) in enumerate((('Walk', [0, 5, 10, 15, 20, 25]), ('Throw', [4, 8, 11, 14, 18, 23]))):
        arm.animation_data.action = actions[clip]
        for i, f in enumerate(times): sc.frame_set(f); shot(W_, H_, out + '.t.png'); sheet[(1 - r) * H_:(2 - r) * H_, i * W_:(i + 1) * W_] = load(out + '.t.png', W_, H_)
    im = bpy.data.images.new('s', W_ * 6, H_ * 2); im.pixels.foreach_set(sheet.ravel()); im.filepath_raw = out; im.file_format = 'PNG'; im.save()
    arm.animation_data.action = actions['Walk']; sc.frame_set(4); shot(760, 1000, out.replace('.png', '_big.png'))
else:
    arm.animation_data.action = actions['Walk']; sc.frame_set(0); bpy.ops.object.select_all(action='DESELECT')
    bpy.ops.export_scene.fbx(filepath=OUT, object_types={'MESH', 'ARMATURE'}, axis_forward='-Z', axis_up='Y', apply_scale_options='FBX_SCALE_ALL', bake_anim=True, bake_anim_use_all_actions=True,
                             bake_anim_use_nla_strips=False, bake_anim_simplify_factor=0, add_leaf_bones=False, path_mode='STRIP')
    bpy.ops.wm.save_as_mainfile(filepath=os.path.join(HERE, 'PasserBy.blend'))
