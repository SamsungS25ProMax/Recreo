"""The player's figure in the walkable town and on the tutorial's sky island (D121): a geometric low-poly boy in the
passer-by's style (build_passer_by.py), his face and clothes drawn on one texture. An original design. Run twice:
    python build_player.py                      paints Player.png (needs Pillow)
    blender.exe -b --factory-startup --python-exit-code 1 -P build_player.py [-- sheet.png]
The first also paints Player_Faces.png, his nine faces for the talk (MOODS); the material Player_Face shows one of them.
With a sheet path it only draws him to look at. Without, it exports Player.fbx and saves Character_Player.blend.
Black bangs, a green hoodie, brown cargo trousers and no opinion about any of it. He faces +X. Clips: Stand (4 s, arms down), Idle (0.67 s of putting his hands in
his pocket, then a 4 s loop) and Run (one cycle, two steps)."""
import math, os, sys
try: import bpy, bmesh
except ImportError: bpy = None
HERE = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.normpath(os.path.join(HERE, '..', '..', 'Assets', '_Project', 'Art', 'Models', 'Characters', 'Player.fbx'))
PNG = OUT.replace('.fbx', '.png'); FACES = OUT.replace('.fbx', '_Faces.png')
# his faces: four across, each the sheet's face panel made CELL wide and high, a row every CELL[2] (as the passer-by's)
MOODS = ('Cool', 'Talk', 'TalkWide', 'Blink', 'Ask', 'Stern', 'Smile', 'Deadpan', 'Smirk'); CELL = (512, 648, 682)
TAU = math.tau; SIZE = 2048; SHEET = '--' in sys.argv

# ---------------------------------------------------------------- shapes both halves need: rows of (z, x, half depth, half width)
TORSO = [(0.752, 0.0, 0.112, 0.150), (0.790, 0.0, 0.128, 0.170), (0.900, 0.0, 0.122, 0.166), (1.030, -0.002, 0.116, 0.176), (1.085, -0.005, 0.098, 0.176), (1.118, -0.007, 0.078, 0.142), (1.155, -0.008, 0.058, 0.074)]
HIPS = [(0.690, 0.0, 0.104, 0.146), (0.760, 0.0, 0.110, 0.146), (0.800, 0.0, 0.100, 0.130)]
SLEEVE = [(0.0, 0.018), (0.03, 0.052), (0.12, 0.066), (0.26, 0.075), (0.50, 0.071), (0.72, 0.069), (0.86, 0.068), (0.89, 0.045), (0.985, 0.043)]        # share of the arm, radius
LEG = [(0.76, 0.082), (0.60, 0.079), (0.46, 0.071), (0.415, 0.071), (0.37, 0.070), (0.24, 0.072), (0.165, 0.070), (0.150, 0.049), (0.098, 0.047)]   # height, radius: loose cargo trousers, gathered at the ankle
SEG = {'torso': 10, 'hips': 10, 'sleeve': 8, 'arm': 8, 'leg': 8}
def ringpts(rx, ry, n): return [(rx * math.cos(math.pi + TAU * k / n), ry * math.sin(math.pi + TAU * k / n)) for k in range(n + 1)]             # from the back's middle, round the front
def across(rx, ry, n):
    """Metres from the front's middle to each corner of a section, so a drawing keeps its shape."""
    p = ringpts(rx, ry, n); s = [0.0]
    for a, b in zip(p, p[1:]): s.append(s[-1] + math.dist(a, b))
    return [v - s[-1] / 2 for v in s]
ACROSS = {'torso': across(0.122, 0.168, 10), 'hips': across(0.110, 0.146, 10), 'sleeve': across(0.082, 0.082, 8), 'arm': across(0.040, 0.040, 8), 'leg': across(0.068, 0.068, 8)}
# panel: corner in pixels, pixels a metre, then the drawing's own left, right, bottom, top
half = lambda n: (ACROSS[n][0], ACROSS[n][-1])
PANEL = {'torso': (0, 0, 1100, *half('torso'), 0.745, 1.155), 'hips': (0, 470, 1100, *half('hips'), 0.68, 0.81), 'leg': (0, 640, 1100, *half('leg'), 0.09, 0.77),
         'sleeve': (0, 1410, 1100, *half('sleeve'), 0.0, 0.46), 'arm': (600, 1410, 1100, *half('arm'), 0.12, 0.47),
         'lock0': (1100, 0, 100, -1, 1, 0, 4.0), 'lock1': (1320, 0, 100, -1, 1, 0, 4.0), 'lock2': (1540, 0, 100, -1, 1, 0, 4.0),
         'face': (1240, 440, 2300, -0.150, 0.150, 1.165, 1.545), 'shoe': (1240, 1340, 1400, -0.10, 0.18, 0.0, 0.17), 'shoetop': (1650, 1340, 1400, -0.06, 0.06, -0.10, 0.18), 'hand': (1840, 1340, 1500, -0.05, 0.05, 0.0, 0.15)}
SWATCH = {n: (40 + 80 * i, 2000) for i, n in enumerate(('skin', 'skinshade', 'hair', 'hairdark', 'brownlight', 'browndark', 'cream', 'creamdark', 'green', 'greendark', 'brown', 'ink', 'dark'))}
def px(panel, u, v):
    x, y, s, u0, u1, v0, v1 = PANEL[panel]; return x + (u - u0) * s, y + (v1 - v) * s

INK, SKIN, SKIN2 = '#1E1A20', '#E8B68A', '#C68C64'
HAIR, HAIR2, HAIR3 = '#2A2A34', '#15151B', '#565C74'
GREEN, GREEN2, CREAM, CREAM2, BROWN, BROWN2, BROWN3, DARK = '#2F6540', '#20482E', '#F4F0E6', '#D3CCBE', '#80603F', '#5E442C', '#9C7850', '#34313A'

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
    for n, c in zip(SWATCH, (SKIN, SKIN2, HAIR, HAIR2, BROWN3, BROWN2, CREAM, CREAM2, GREEN, GREEN2, BROWN, INK, DARK)):
        x, y = SWATCH[n]; dr.rectangle([(x - 38) * A, (y - 38) * A, (x + 38) * A, (y + 38) * A], fill=c)

    # ---- his face, once a mood. The game swaps them (Player_Faces.png); the sheet itself keeps the cool one
    WHITE, IRIS, IRIS2, LINE, MOUTH, TONGUE = '#FFFFFF', '#2F6B3A', '#5FA64B', '#8F5E43', '#6E2430', '#D97A6C'
    def face(mood):
        f = Pen('face', SKIN)                                              # not impressed: half-closed eyes, flat brows, a flat mouth
        f.poly([(-.16, 1.55), (.16, 1.55), (.16, 1.352), (.12, 1.338), (.085, 1.362), (.045, 1.348), (.012, 1.318), (-.012, 1.322), (-.05, 1.352), (-.085, 1.360), (-.12, 1.336), (-.16, 1.352)], SKIN2)     # the bangs' shadow
        def eye(k, look=(0, 0), lid=0.0, tilt=0.0):                        # lid: how much lower (+) or higher (-) it hangs; tilt: its inner end up (+) or down (-)
            X = lambda *p: [(k * a, b) for a, b in p]; D = lambda *p: [(k * a, b - lid + tilt * (.063 - a)) for a, b in p]
            white = X((.033, 1.305), (.036, 1.3165), (.090, 1.3185), (.093, 1.309), (.087, 1.282), (.072, 1.269), (.047, 1.270), (.036, 1.284)) if lid < 0 else X((.033, 1.305), (.093, 1.309), (.087, 1.282), (.072, 1.269), (.047, 1.270), (.036, 1.284)); f.poly(white, WHITE)
            q = f.at([(k * .063 - .06, 1.37), (k * .063 + .06, 1.23)]); spot = tuple(round(v) for c in q for v in c); under = im.crop(spot)
            Y = lambda *p: [(k * (a - .004) + look[0], b + look[1]) for a, b in p]      # the irises a little inward, or he looks past you
            f.poly(Y((.045, 1.312), (.081, 1.312), (.081, 1.290), (.072, 1.272), (.054, 1.272), (.045, 1.290)), IRIS)
            f.poly(Y((.0455, 1.295), (.0805, 1.295), (.0805, 1.289), (.0715, 1.273), (.0545, 1.273), (.0455, 1.289)), IRIS2)
            f.poly(Y((.055, 1.312), (.071, 1.312), (.072, 1.298), (.068, 1.285), (.058, 1.285), (.054, 1.298)), INK)
            f.poly([(k * .058 + look[0] + x, z + look[1]) for x, z in ((-.012, 1.3065), (-.003, 1.3065), (-.003, 1.297), (-.012, 1.297))], WHITE)
            if mood != 'Cool':                                             # an iris that looks aside stays inside the eye
                hole = Image.new('L', under.size, 255); ImageDraw.Draw(hole).polygon([(x - spot[0], y - spot[1]) for x, y in f.at(white)], fill=0); im.paste(under, spot[:2], hole)
            f.poly(D((.0305, 1.306), (.034, 1.318)) + X((.050, 1.327), (.078, 1.330), (.094, 1.323)) + D((.098, 1.310)), SKIN2)      # the heavy lid
            f.poly(D((.0295, 1.3015), (.031, 1.3095), (.060, 1.3150), (.092, 1.3165), (.103, 1.3130), (.094, 1.3080), (.060, 1.3070)), INK); f.line(X((.040, 1.3225), (.060, 1.3290), (.086, 1.3295)), .0024, LINE)
            f.line(X((.050, 1.2675), (.070, 1.2670), (.082, 1.2755)), .0026, LINE)
        def shut(k, up): f.line([(k * (.032 + .064 * t / 8), 1.288 + (1 if up else -1) * .015 * math.sin(math.pi * t / 8)) for t in range(9)], .0062); f.line([(k * a, b) for a, b in ((.040, 1.3225), (.060, 1.3290), (.086, 1.3295))], .0024, LINE)
        def brow(k, inner=0.0, outer=0.0): f.poly([(k * a, b + inner + (outer - inner) * (a - .025) / .078) for a, b in ((.025, 1.3330), (.025, 1.3425), (.064, 1.3480), (.102, 1.3520), (.104, 1.3470), (.064, 1.3390))], HAIR2)      # flat brows
        # every mouth stays above 1.202: the chin turns under at 1.200, where it would show from below
        def opened(w, top, bottom, teeth=0.0):
            n = 14; low = [(.004 + w * math.cos(math.pi * t / n), top - (top - bottom) * math.sin(math.pi * t / n) ** .8) for t in range(n + 1)]; low.append(low[0])
            f.poly(low, MOUTH); f.poly([(.004 + w * .6 * math.cos(math.pi * t / n), bottom + (top - bottom) * (.07 + .32 * math.sin(math.pi * t / n))) for t in range(n + 1)], TONGUE)
            if teeth: f.poly([(.004 - w * .9, top), (.004 + w * .9, top), (.004 + w * .8, top - teeth), (.004 - w * .8, top - teeth)], WHITE)
            f.line(low, .0036)
        lip = lambda: f.line([(-.007, 1.2045), (.008, 1.2045)], .0026, SKIN2); flat = lambda: (f.line([(-.016, 1.2120), (.006, 1.2125), (.024, 1.2150)], .0040), lip())
        if mood == 'Cool': f.both(lambda k: (eye(k), brow(k))); flat()
        if mood == 'Talk': f.both(lambda k: (eye(k), brow(k))); opened(.015, 1.2195, 1.2045)
        if mood == 'TalkWide': f.both(lambda k: (eye(k, lid=-.004), brow(k, .003, .003))); opened(.021, 1.2255, 1.2045, .0055)
        if mood == 'Blink': f.both(lambda k: (shut(k, False), brow(k, -.002, -.002))); flat()
        if mood == 'Ask': f.both(lambda k: (eye(k, lid=-.0075 if k > 0 else 0), brow(k, *((.012, .010) if k > 0 else (-.004, .001))))); opened(.0135, 1.2195, 1.2045)      # one brow up
        if mood == 'Stern': f.both(lambda k: (eye(k, lid=.004, tilt=-.14), brow(k, -.0125, .004))); f.line([(-.018, 1.2075), (-.006, 1.2125), (.012, 1.2125), (.023, 1.2075)], .0042); lip(); f.line([(-.006, 1.334), (-.004, 1.322)], .0026, LINE); f.line([(.006, 1.334), (.004, 1.322)], .0026, LINE)
        if mood == 'Smile': f.both(lambda k: (shut(k, True), brow(k, .004, .001))); f.line([(-.026, 1.2185), (-.014, 1.2105), (.004, 1.2075), (.022, 1.2115), (.032, 1.2205)], .0042); f.line([(-.030, 1.2205), (-.0235, 1.2165)], .003); f.line([(.036, 1.2225), (.0295, 1.2185)], .003)
        if mood == 'Smirk': f.both(lambda k: (eye(k, look=(.004, .001), lid=.0065 if k > 0 else .0085), brow(k, *((.011, .008) if k > 0 else (-.005, -.004))))); f.line([(-.019, 1.2105), (-.006, 1.2080), (.009, 1.2095), (.020, 1.2150), (.0265, 1.2215)], .0044); lip()      # one brow and one corner of the mouth up
        if mood == 'Deadpan': f.both(lambda k: (eye(k, look=(.013, .001), lid=.0095), brow(k, -.004, -.006))); f.line([(-.016, 1.2110), (.022, 1.2110)], .0042); lip()
        f.line([(-.006, 1.250), (.005, 1.245), (.0, 1.243)], .0032, '#A5694A')
    sheet = Image.new('RGB', (SIZE, CELL[2] * -(-len(MOODS) // 4)), SKIN); x, y, k, a, b, c, d = PANEL['face']; w, h = (b - a) * k, (d - c) * k
    for i, mood in enumerate(MOODS):
        face(mood); sheet.paste(im.crop((round(x * A), round(y * A), round((x + w) * A), round((y + h) * A))).resize((CELL[0], CELL[1]), Image.LANCZOS), (i % 4 * CELL[0], i // 4 * CELL[2]))
    face('Cool'); sheet.save(FACES); print('painted', FACES)

    for i in range(3):                                                     # ---- a lock of hair: u across, v by height on the head (0 the nape, 4 the crown), so the shine makes one band round it
        h = Pen('lock%d' % i, HAIR); h.poly([(.12, 4.1), (1.1, 4.1), (1.1, -.1), (.12, -.1)], '#202028')
        h.poly([(-1.1, .75), (-.55, 1.15), (-.2, .8), (.3, 1.25), (.6, .8), (1.1, 1.1), (1.1, -.1), (-1.1, -.1)], HAIR2)
        t = (2.75, 2.85, 2.65)[i]; h.poly([(-.86, t), (-.4, t + .22), (-.1, t + .02), (.35, t + .26), (.80, t), (.62, t - .42), (.38, t - .16), (.02, t - .62), (-.28, t - .18), (-.55, t - .46)], HAIR3); h.line([(-.45, 4.1), (-.38, t + .32)], .07, HAIR2)
        h.line([(1.0, 4.1), (1.0, -.1)], .11, '#0D0D11')

    j = Pen('torso', GREEN); a, b = half('torso')                          # ---- a plain hoodie
    j.both(lambda k: j.poly([(k * .225, 1.0), (k * .30, 1.0), (k * .29, .95), (k * .25, .88)], GREEN2))
    j.poly([(-.118, .812), (-.080, .925), (.080, .925), (.118, .812)], GREEN2); j.poly([(-.106, .820), (-.074, .918), (.074, .918), (.106, .820)], GREEN)
    j.line([(-.118, .812), (-.080, .925), (.080, .925), (.118, .812)], .0045)
    for k in (-1, 1): j.line([(k * .112, .835), (k * .084, .915)], .009)      # the pocket's openings
    j.poly([(a, .800), (b, .800), (b, .74), (a, .74)], GREEN2); u = a
    while u < b: j.line([(u, .796), (u, .75)], .002, GREEN); u += .014
    j.line([(a, .800), (b, .800)], .0045); j.poly([(-.050, 1.16), (.050, 1.16), (.0, 1.115)], GREEN2); j.line([(-.052, 1.16), (0, 1.112), (.052, 1.16)], .0045)
    for k, z in ((-1, 1.020), (1, 1.032)): j.line([(k * .026, 1.128), (k * .031, z)], .0115); j.line([(k * .026, 1.128), (k * .031, z)], .0068, CREAM)
    for u, v, du, dv in ((-.10, .985, .06, -.02), (.06, .965, .06, .02)): j.poly([(u, v), (u + du * .5, v + dv * .8), (u + du, v + dv), (u + du * .5, v + dv * .8 + .014)], GREEN2)

    s = Pen('sleeve', GREEN); a, b = half('sleeve')                        # ---- v: metres from the shoulder
    s.line([(a, .046), (b, .046)], .004, GREEN2); s.poly([(a, .372), (b, .372), (b, .405), (a, .405)], GREEN2); s.poly([(a, .405), (b, .405), (b, .47), (a, .47)], GREEN2); u = a
    while u < b: s.line([(u, .410), (u, .455)], .002, GREEN); u += .014
    s.line([(a, .405), (b, .405)], .0045)
    for u, v, du, dv in ((-.09, .20, .07, .03), (.05, .215, .08, -.025), (-.17, .25, .06, .02), (.12, .10, .07, .025), (-.06, .09, .06, -.02), (.0, .30, .07, .02)): s.poly([(u, v), (u + du * .5, v + dv * .8), (u + du, v + dv), (u + du * .5, v + dv * .8 + .016)], GREEN2)
    m = Pen('arm', SKIN2)

    d = Pen('hips', BROWN); a, b = half('hips'); d.poly([(a, .82), (b, .82), (b, .745), (a, .745)], BROWN2)     # ---- brown cargo trousers
    d.line([(0, .80), (0, .68)], .004)
    g = Pen('leg', BROWN); a, b = half('leg')
    g.poly([(a, .77), (b, .77), (b, .69), (.08, .67), (-.02, .69), (-.1, .665), (a, .69)], BROWN2); g.line([(-.075, .765), (-.095, .70)], .004); g.line([(.075, .765), (.095, .70)], .004)
    for v in (.455, .385): g.line([(-.06, v), (.06, v)], .0036)            # knee panels
    for u, v, du, dv in ((-.06, .56, .05, -.02), (.02, .59, .05, .015), (-.05, .31, .06, .015), (.0, .27, .05, -.015), (-.06, .21, .05, .012), (.01, .19, .05, -.012), (-.19, .25, .05, .015), (.14, .24, .05, .015), (-.2, .42, .05, .015)): g.poly([(u, v), (u + du, v + dv), (u + du * .6, v + dv * .5 - .016)], BROWN2)
    g.poly([(a, .152), (b, .152), (b, .09), (a, .09)], BROWN2); g.line([(a, .152), (b, .152)], .0045); u = a
    while u < b: g.line([(u, .146), (u, .10)], .002, BROWN); u += .014

    for n, base in (('shoe', CREAM), ('shoetop', CREAM)): globals()[n] = Pen(n, base)                                      # ---- chunky trainers
    e = shoe; e.poly([(-.12, .0), (.2, .0), (.2, .036), (-.12, .036)], '#FFFFFF'); e.poly([(-.12, .0), (.2, .0), (.2, .012), (-.12, .012)], DARK); e.poly([(-.12, .021), (.2, .021), (.2, .0255), (-.12, .0255)], DARK)
    for i in range(14): e.line([(-.09 + i * .02, .0), (-.088 + i * .02, .010)], .003)
    e.line([(-.12, .037), (.2, .037)], .005); e.poly([(-.12, .04), (-.045, .04), (-.05, .085), (-.12, .095)], DARK); e.line([(-.045, .04), (-.05, .085), (-.12, .095)], .004)
    e.poly([(-.03, .05), (.03, .052), (.075, .078), (.052, .086), (.018, .068), (-.03, .066)], DARK); e.line([(-.03, .05), (.03, .052), (.075, .078), (.052, .086), (.018, .068), (-.03, .066), (-.03, .05)], .0036)
    e.poly([(.112, .04), (.2, .04), (.2, .08), (.102, .062)], CREAM2); e.line([(.112, .04), (.102, .064), (.13, .075)], .004)
    e.poly([(-.12, .128), (.05, .128), (.05, .17), (-.12, .17)], DARK); e.line([(-.12, .127), (.05, .127)], .004)
    e = shoetop; e.poly([(-.026, -.1), (.026, -.1), (.022, .098), (-.022, .098)], DARK)
    for i in range(5): z = .004 + i * .022; e.line([(-.034, z), (.034, z + .008)], .0085); e.line([(-.034, z), (.034, z + .008)], .0052, '#FFFFFF')
    e.line([(-.024, .098), (.024, .098)], .004); e.line([(-.05, .108), (0, .118), (.05, .108)], .004)
    k = Pen('hand', SKIN); k.poly([(-.06, -.01), (.06, -.01), (.06, .016), (-.06, .016)], SKIN2)
    for u in (-.0145, 0, .0145): k.line([(u, .07), (u, .058)], .0026, '#9C5A3A')
    im.resize((SIZE, SIZE), Image.LANCZOS).save(PNG); print('painted', PNG); sys.exit()

# ================================================================ Blender
import numpy as np
from mathutils import Vector, Matrix, Quaternion
bpy.ops.wm.read_factory_settings(use_empty=True); sc = bpy.context.scene
MAT = bpy.data.materials.new('Player_Paint'); MAT.use_nodes = True
tex = MAT.node_tree.nodes.new('ShaderNodeTexImage'); tex.image = bpy.data.images.load(PNG); bsdf = next(n for n in MAT.node_tree.nodes if n.type == 'BSDF_PRINCIPLED')
MAT.node_tree.links.new(tex.outputs['Color'], bsdf.inputs['Base Color']); MAT.node_tree.nodes.active = tex; bsdf.inputs['Roughness'].default_value = 0.8
FACE = MAT.copy(); FACE.name = 'Player_Face'
m_ = lambda p, s: Vector((p[0], p[1] * s, p[2]))
SH, EL, WR = (-0.006, 0.150, 1.080), (-0.008, 0.290, 0.900), (0.012, 0.396, 0.735)
HIP, KNEE, ANK = (0.0, 0.078, 0.745), (0.010, 0.086, 0.415), (0.0, 0.092, 0.085)
pieces = []                                                                # (object, one weight list a vertex)
BROW, CROWN = 1.352, 0.66                                                  # the skull above the brows, pressed down: the eyes sit near the middle of the head
def part(name, verts, faces, uvs, weights, outward=True):
    """faces: corner indices; uvs: per face, per corner, in pixels of the painted sheet; weights: per vertex {bone: share}, or a bone."""
    if name == 'Head': verts = [Vector((v[0], v[1], min(v[2], BROW + (v[2] - BROW) * CROWN))) for v in verts]
    me = bpy.data.meshes.new(name); me.from_pydata([tuple(v) for v in verts], [], faces); o = bpy.data.objects.new(name, me); sc.collection.objects.link(o); me.materials.append(MAT)
    lay = me.uv_layers.new(name='UVMap'); me.color_attributes.new('Col', 'BYTE_COLOR', 'CORNER').data.foreach_set('color', [1.0] * 4 * len(me.loops))      # white: the town's shader multiplies by it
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
    o = part(name, V, F, U, W); axis = [sum(q, Vector()) / n for q in rings]
    if inner is not None or None in caps:                                  # an open tube: Blender can't tell its outside, so say which way it faces
        turned = sum((p.center - axis[p.vertices[0] // n]).dot(p.normal) * p.area for p in o.data.polygons if len(p.vertices) == 4 and len(set(v // n for v in p.vertices)) == 2)
        if turned * (-1 if inner else 1) < 0: b = bmesh.new(); b.from_mesh(o.data); bmesh.ops.reverse_faces(b, faces=b.faces); b.to_mesh(o.data); b.free(); print('PLAYER turned', name)
    return o
def level(rows, n): return [[Vector((x + a, b, z)) for a, b in ringpts(rx, ry, n)[:-1]] for z, x, rx, ry in rows]
def trunk(z):                                                              # a turn spreads along the trunk
    w = [float(np.interp(z, (0.78, 0.90, 1.05), k)) for k in np.eye(3)]; return {n: v for n, v in zip(('Hips', 'Spine', 'Chest'), w) if v > 0.001}
tube('Torso', level(TORSO, 10), ACROSS['torso'], [r[0] for r in TORSO], 'torso', [trunk(r[0]) for r in TORSO], ('greendark', 'greendark'))
def even(o, shade=()):                                                    # his skin beside the face takes the face's even light too, or it stays grey in the shade next to a bright face; shade: the faces painted darker
    o.data.materials.append(FACE); lay = o.data.uv_layers['UVMap']
    for q in o.data.polygons:
        q.material_index = 1; x, y = px('face', 0, 1.450) if q.index in shade else px('face', 0.11, 1.185)
        for li in q.loop_indices: lay.data[li].uv = (x / SIZE, 1 - y / SIZE)
even(tube('Neck', level([(1.12, -0.006, 0.042, 0.044), (1.235, 0.008, 0.040, 0.042)], 6), [0.0] * 7, [0.13, 0.15], 'arm', [{'Chest': 1}, {'Head': 1}]), range(99))
tube('Hip', level(HIPS, 10), ACROSS['hips'], [r[0] for r in HIPS], 'hips', 'Hips', ('brown', 'brown'))

# the hood, lying round the neck: thin at the throat, a soft pouch behind
V, F, U = [], [], []; NS, NC = 13, 6
for i in range(NS):
    a = math.radians(28 + (360 - 56) * i / (NS - 1)); back = max(0, -math.cos(a)); r = 0.017 + 0.038 * back ** 1.4; R_ = 0.076 + 0.038 * back; c = Vector((-0.006 + R_ * math.cos(a) * 0.92, (R_ + 0.008) * math.sin(a), 1.143 + 0.008 * back)); o = Vector((math.cos(a), math.sin(a), 0))
    for k in range(NC): t = TAU * k / NC; V.append(c + o * (r * math.cos(t) * 1.15) + Vector((0, 0, r * math.sin(t))))
for i in range(NS - 1):
    for k in range(NC): F.append((i * NC + k, i * NC + (k + 1) % NC, (i + 1) * NC + (k + 1) % NC, (i + 1) * NC + k)); U.append(sw('greendark' if k in (2, 3, 4) else 'green', 4))
F += [tuple(range(NC)), tuple(range((NS - 1) * NC, NS * NC))]; U += [sw('greendark', NC)] * 2
part('Hood', V, F, U, 'Chest')

def limbs(s, n):
    sh, el, wr = m_(SH, s), m_(EL, s), m_(WR, s); up, lo = (el - sh), (wr - el); LU, LL = up.length, lo.length; far = LU + LL
    def along(t):                                                          # a point down the arm, and its direction
        d = t * far; blend = min(1, max(0, (d - LU + 0.05) / 0.10)); return (sh + up * (d / LU) if d < LU else el + lo * ((d - LU) / LL)), (up.normalized() * (1 - blend) + lo.normalized() * blend).normalized()
    def roll(rows, back=0):
        rings, W = [], []
        for i, (t, r) in enumerate(rows):
            c, d = along(t); c = c - up.normalized() * (back if i == 0 else 0); side = Vector((1, 0, 0)); side = (side - d * side.dot(d)).normalized(); out = d.cross(side) * s
            rings.append([c + side * (r * math.cos(math.pi + TAU * k / 8)) + out * (r * math.sin(math.pi + TAU * k / 8)) for k in range(8)])
            W.append({'Chest': 1} if back and i == 0 else {'Chest': .5, 'Up' + n: .5} if t < 0.05 else ({'Up' + n: 1} if t < 0.48 else {'Up' + n: 0.5, 'Low' + n: 0.5} if t < 0.56 else {'Low' + n: 1}))
        return rings, W
    r, W = roll(SLEEVE, 0.015); tube('Sleeve' + n, r, ACROSS['sleeve'], [0.46 * t for t, _ in SLEEVE], 'sleeve', W, (None, 'greendark'))
    # the hand: a palm and five straight-edged fingers, the thumb forward
    d = lo.normalized(); f = Vector((1, 0, 0)); f = (f - d * f.dot(d)).normalized(); palm = f.cross(d) * s                    # palm: towards the body
    if palm.y * s > 0: palm = -palm
    def stick(name, a, b, wa, wb, ta, tb, across, thick, dark=False):
        V = [p + across * (x * w) + thick * (y * t) for p, w, t in ((a, wa, ta), (b, wb, tb)) for x, y in ((-1, -1), (1, -1), (1, 1), (-1, 1))]
        F = [(0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7), (0, 1, 2, 3), (4, 5, 6, 7)]
        U = [[SWATCH['skin' if (V[i] - a).dot(thick) < 0 else 'skinshade'] for i in q] for q in F]; U = [[u[0]] * 4 for u in U]
        U[0] = [px('hand', *p) for p in ((-0.028, 0.02), (0.028, 0.02), (0.028, 0.075), (-0.028, 0.075))] if dark else U[0]
        part(name, V, F, U, 'Hand' + n)
    a = wr - d * 0.012; b = wr + d * 0.062; stick('Palm' + n, a, b, 0.021, 0.030, 0.014, 0.012, f, palm, True)
    for i in range(4):
        o = b + f * (0.0225 - 0.015 * i) - d * 0.004; ln = (0.044, 0.051, 0.047, 0.036)[i]; m = o + (d * 0.86 + palm * 0.28 + f * (0.10 - 0.07 * i)) * ln * 0.55; e = m + (d * 0.72 + palm * 0.62) * ln * 0.55
        stick('Fa' + n, o, m, 0.0070, 0.0066, 0.0085, 0.0078, f, palm); stick('Fb' + n, m - (m - o) * 0.06, e, 0.0066, 0.0046, 0.0078, 0.0050, f, palm)
    o = a + d * 0.024 + f * 0.016; m = o + (d * 0.55 + f * 0.75 + palm * 0.15).normalized() * 0.034; e = m + (d * 0.9 + f * 0.30 + palm * 0.2).normalized() * 0.028
    stick('Ta' + n, o, m, 0.0095, 0.0082, 0.0095, 0.0085, d, palm); stick('Tb' + n, m - (m - o) * 0.08, e, 0.0082, 0.0050, 0.0085, 0.0052, f, palm)

    hip, kn, an = m_(HIP, s), m_(KNEE, s), m_(ANK, s); rings, W = [], []
    for z, r in LEG:
        t = (z - an.z) / (kn.z - an.z); c = an.lerp(kn, t) if z < kn.z else kn.lerp(hip, (z - kn.z) / (hip.z - kn.z)); back = -0.008 if z < 0.33 else 0
        rings.append([Vector((c.x + back + r * math.cos(math.pi + TAU * k / 8) * 1.06, c.y + r * math.sin(math.pi + TAU * k / 8), z)) for k in range(8)])
        W.append({'Thigh' + n: 1} if z > 0.44 else {'Shin' + n: 1} if z < 0.41 else {'Thigh' + n: 0.5, 'Shin' + n: 0.5})
    tube('Leg' + n, rings, ACROSS['leg'], [z for z, _ in LEG], 'leg', W, (None, 'ink'))
    tube('Sock' + n, [[Vector((an.x - 0.004 + 0.040 * math.cos(math.pi + TAU * k / 8), an.y + 0.038 * math.sin(math.pi + TAU * k / 8), z)) for k in range(8)] for z in (0.09, 0.14)], [-0.04] * 9, [0.10, 0.11], 'shoe', 'Foot' + n)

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
        U.append(sw('dark', len(q)) if nr.z < -0.9 else shoe_uv(p, nr))
    part('Shoe' + n, V, F, U, 'Foot' + n)
mirror(limbs)

# the head: flat planes, the face on the front ones
CX = 0.016
HEAD = [(1.176, 0.080, 0.020, 0.020), (1.200, 0.108, 0.066, 0.030), (1.240, 0.119, 0.107, 0.085), (1.300, 0.124, 0.128, 0.120), (1.375, 0.126, 0.136, 0.130), (1.455, 0.112, 0.130, 0.128), (1.525, 0.070, 0.092, 0.095)]          # z, front, half width, back
CUT = [(-1, 0), (-0.88, -0.58), (-0.40, -0.96), (0.18, -1.0), (0.72, -0.80), (0.95, -0.42), (1, 0), (0.95, 0.42), (0.72, 0.80), (0.18, 1.0), (-0.40, 0.96), (-0.88, 0.58)]
rings = [[Vector((CX + (fr if a > 0 else bk) * a, w * b, z)) for a, b in CUT] for z, fr, w, bk in HEAD]
V = [p for r in rings for p in r]; n = 12; F = [(i * n + k, i * n + (k + 1) % n, (i + 1) * n + (k + 1) % n, (i + 1) * n + k) for i in range(6) for k in range(n)] + [tuple(range(n)), tuple(range(72, 84))]
def front(q): return len(q) == 4 and sum(V[i].x for i in q) / 4 > CX + 0.01 and sum(V[i].z for i in q) / 4 > HEAD[1][0]      # not the chin's underside: a big mouth would go on there
def bare(q): return not front(q) and sum(V[i].z for i in q) / len(q) < 1.36                     # under the chin and the jaw's corners
U = [[px('face', V[i].y, V[i].z) for i in q] if front(q) else [px('face', 0.11, 1.185)] * len(q) if bare(q) else sw('hairdark', len(q)) for q in F]      # plain skin of the face panel, the same in every mood
head = part('Head', V, F, U, 'Head'); head.data.materials.append(FACE)
for q in head.data.polygons: q.material_index = int(front(q.vertices) or bare(q.vertices))      # all his skin takes the face's even light: with the other material these went grey, like a beard
nx = CX + 0.1185; V = [Vector((nx, -0.009, 1.243)), Vector((nx, 0.009, 1.243)), Vector((nx + 0.004, 0, 1.285)), Vector((nx + 0.0135, 0, 1.250))]
even(part('Nose', V, [(0, 3, 2), (3, 1, 2), (0, 1, 3), (0, 2, 1)], [sw('skin', 3), sw('skin', 3), sw('skinshade', 3), sw('skin', 3)], 'Head'), (2,))

EAR = [(.017, .018, .007), (.013, .032, .012), (-.001, .040, .018), (-.018, .035, .023), (-.029, .018, .026), (-.029, -.002, .025), (-.020, -.018, .021), (-.010, -.033, .016), (.003, -.034, .011), (.010, -.018, .008), (.013, -.001, .007)]      # his ear from the side: forward, up, and how far it stands out
def ear(s, n):                                                              # one plain shape with a soft edge, no hollow: the developer's choice
    c = Vector((.004, s * .130, 1.292)); K = len(EAR); mid = Vector((-.006, .004)); at = lambda x, z, y: c + Vector((x, s * y, z))
    def ring(k, dy): return [at(*(mid + (Vector((x, z)) - mid) * k), y + dy) for x, z, y in EAR]
    L = [[at(x * .86 - .002, z * .90, -.008) for x, z, _ in EAR], ring(1, -.006), ring(.88, 0)]; V = [p for l in L for p in l]
    F = [(i * K + k, i * K + (k + 1) % K, (i + 1) * K + (k + 1) % K, (i + 1) * K + k) for i in range(2) for k in range(K)] + [tuple(range(K)), tuple(range(2 * K, 3 * K))]
    even(part('Ear', V, F, [sw('skin', len(q)) for q in F], 'Head'))
mirror(ear)

# hair: a close dark cap, then layers of pointed locks that follow the skull. Angles in degrees: az round the head from the
# front (+ = his left), el up from the skull's middle; k: how far out, in skull sizes
HC = Vector((0.010, 0, 1.335)); HR = (0.134, 0.141, 0.146)
def E(az, el, k=1.0): a, e = math.radians(az), math.radians(el); return HC + Vector((HR[0] * math.cos(e) * math.cos(a), HR[1] * math.cos(e) * math.sin(a), HR[2] * math.sin(e))) * k
def line(az): az = abs(az); return float(np.interp(az, (0, 46, 60, 66, 74, 84, 106, 118, 135, 180), (15, 13, 6, -8, 4, 5, 5, -14, -36, -40)))
AZ = [i * 15 - 180 for i in range(24)]; V = [E(a, line(a) + (88 - line(a)) * t, 1.035) for t in (0, .3, .62, 1) for a in AZ]
F = [(i * 24 + k, i * 24 + (k + 1) % 24, (i + 1) * 24 + (k + 1) % 24, (i + 1) * 24 + k) for i in range(3) for k in range(24)] + [tuple(range(72, 96))]; part('Cap', V, F, [sw('hairdark', len(q)) for q in F], 'Head')
CROWN_ = Vector((-0.42, 0.10, 0.90)).normalized(); LK = 0; SOFT = []                   # every lock grows out of the whorl at the back of the crown
def unit(az, el): a, e = math.radians(az), math.radians(el); return Vector((math.cos(e) * math.cos(a), math.cos(e) * math.sin(a), math.sin(e)))
def lock(az, el, start, w, k0, k1, k2, bend=0.0, fat=0.6):
    """To a pointed tip at az, el; start: how far from the whorl it begins (0 to 1); k0, k1, k2: how far out at the root, the
    middle and the tip; bend: sideways bow, + towards his left at the front."""
    global LK; T = (0, .34, .70, 1); tip = unit(az, el); root = CROWN_.slerp(tip, start); mid = root.slerp(tip, .5); mid = (mid + tip.cross(root).normalized() * bend).normalized(); P = []
    for t in T: d = (root * (1 - t) ** 2 + mid * 2 * t * (1 - t) + tip * t * t).normalized(); k = (1 - t) ** 2 * k0 + 2 * t * (1 - t) * (2 * k1 - (k0 + k2) / 2) + t * t * k2; P.append(HC + Vector((HR[0] * d.x, HR[1] * d.y, HR[2] * d.z)) * k)
    V, F, U = [], [], []; pn = 'lock%d' % (LK % 3); LK += 1
    for i in range(3):
        d = (P[i + 1] - P[max(0, i - 1)]).normalized(); o = P[i] - HC; o = (o - d * o.dot(d)).normalized(); c = d.cross(o); q = w * (.72, 1, .80)[i]; V += [P[i] + c * q, P[i] + o * q * fat, P[i] - c * q, P[i] - o * q * .35]
    V.append(P[3]); high = lambda p: min(3.98, max(.02, 4 * (math.degrees(math.asin(max(-1, min(1, (p - HC).normalized().z)))) + 45) / 135)); uv = lambda j: px(pn, (-.97, 0, .97, 0)[j % 4] if j < 12 else 0, high(V[j]))
    for i in range(2):
        for k in range(4): q = (i * 4 + k, i * 4 + (k + 1) % 4, i * 4 + 4 + (k + 1) % 4, i * 4 + 4 + k); F.append(q); U.append([uv(j) for j in q] if k < 2 else sw('hairdark', 4))
    for k in range(4): q = (8 + k, 8 + (k + 1) % 4, 12); F.append(q); U.append([uv(j) for j in q] if k < 2 else sw('hairdark', 3))
    F.append((3, 2, 1, 0)); U.append(sw('hairdark', 4)); SOFT.append(part('Lock', V, F, U, 'Head'))
for az, el in ((180, -50), (148, -46), (212, -46), (122, -30), (238, -30)): lock(az, el, .45, .060, 1.03, 1.10, 1.16)                                  # the nape
for s in (1, -1): lock(s * 68, -20, .50, .026, 1.03, 1.10, 1.08); lock(s * 116, -16, .34, .052, 1.05, 1.20, 1.24); lock(s * 96, -7, .30, .056, 1.05, 1.27, 1.27); lock(s * 80, -4, .34, .044, 1.05, 1.22, 1.24); lock(s * 134, -20, .36, .050, 1.05, 1.15, 1.22)     # a sideburn, then locks lying over the tops of the ears, outside them
for az, el, b, k in ((180, -16, .0, 1.40), (138, -6, .18, 1.42), (222, -6, -.18, 1.42)): lock(az, el, .06, .086, 1.10, 1.26, k, b, .5)                        # the back: three broad locks
for az, el, b, k in ((104, 24, .25, 1.46), (256, 24, -.25, 1.44)): lock(az, el, .0, .080, 1.14, 1.32, k, b, .5)                                            # over the ears
for az, el, w, k, b in ((-60, -16, .050, 1.12, -.10), (58, -16, .050, 1.12, .16), (-34, 7, .060, 1.12, .0), (12, 6, .060, 1.13, .1), (34, 5, .060, 1.13, .2), (-12, 5, .060, 1.13, .1), (-46, -4, .062, 1.17, -.06), (46, -7, .064, 1.18, .22), (-23, 2, .062, 1.20, .08), (24, 1, .064, 1.21, .24), (1, -6, .060, 1.23, .20)): lock(az, el, .10, w, 1.13, 1.33, k, b, .5)      # bangs down over the brows, a little to his left
for az, el, w, k, b in ((60, 42, .072, 1.62, .25), (14, 60, .070, 1.66, .2), (-50, 50, .066, 1.50, -.1), (176, 40, .070, 1.60, .1)): lock(az, el, .0, w, 1.18, 1.36, k, b, .5)      # volume on top, tips lifting off
lock(120, 74, .0, .034, 1.24, 1.52, 1.86, .5, .6)                                                                                                          # one that won't lie down

from mathutils.bvhtree import BVHTree
trees = {k: [(o.name, BVHTree.FromPolygons([v.co for v in o.data.vertices], [tuple(q.vertices) for q in o.data.polygons])) for o, _ in pieces if o.name.startswith(k)] for k in ('Ear', 'Lock', 'Cap')}
hits = [(e, h) for e, t in trees['Ear'] for h, u in trees['Lock'] + trees['Cap'] if t.overlap(u)]; print('PLAYER hair through the ears:', hits); assert SHEET or not hits

# ---------------------------------------------------------------- bones and weights
arm = bpy.data.objects.new('Player_Rig', bpy.data.armatures.new('Player_Rig')); sc.collection.objects.link(arm)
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
    c = o.copy(); c.data = o.data.copy(); sc.collection.objects.link(c); c.data.polygons.foreach_set('material_index', [0] * len(c.data.polygons)); c.data.polygons.foreach_set('use_smooth', [True] * len(c.data.polygons)); n = [v.normal.copy() for v in c.data.vertices]
    for v, k in zip(c.data.vertices, n): v.co -= k * 0.0012
    pieces.append((c, None))
for o in SOFT:                                                             # hair is lit as one round shape, not lock by lock: the drawing shows the locks
    me = o.data; me.normals_split_custom_set([tuple(((me.vertices[l.vertex_index].co - HC).normalized() * .8 + me.polygons[i].normal * .2).normalized()) for i, q in enumerate(me.polygons) for l in (me.loops[j] for j in q.loop_indices)])
def join(name, objs):
    bpy.ops.object.select_all(action='DESELECT')
    for o in objs: o.select_set(True)
    bpy.context.view_layer.objects.active = objs[0]; bpy.ops.object.join(); o = bpy.context.object; o.name = o.data.name = name; o.parent = arm; o.modifiers.new('Armature', 'ARMATURE').object = arm
    loose = sum(1 for v in o.data.vertices if not v.groups); print('PLAYER', name, 'tris', sum(len(q.vertices) - 2 for q in o.data.polygons), 'unweighted', loose); assert loose == 0
is_hair = lambda o: o.name.startswith(('Lock', 'Cap'))                     # its own mesh: in the game it casts no shadow, which broke up into streaks on his cheeks
skin, hair_ = [o for o, _ in pieces if not is_hair(o)], [o for o, _ in pieces if is_hair(o)]; join('Player_Mesh', skin); join('Player_Hair', hair_)
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__))); from trim_hidden import trim; trim([bpy.data.objects['Player_Mesh'], bpy.data.objects['Player_Hair']])

# ---------------------------------------------------------------- the clips: Run, Stand, Idle, and three ways to sit on the town's bench (23 Dec 2026)
def R(axis, deg): return Matrix.Rotation(math.radians(deg), 3, axis)
def cyc(table, t):                                                         # smooth through (time, value) pairs, round and round
    p = sorted(table); n = len(p); t %= 1; i = max([k for k in range(n) if p[k][0] <= t], default=-1)
    q = lambda k: (p[k % n][0] + k // n, np.array(p[k % n][1], float)); (t0, a), (t1, b), (t2, c), (t3, d) = (q(i + k) for k in (-1, 0, 1, 2)); u = (t - t1) / (t2 - t1); h = t2 - t1
    m1, m2 = (c - a) / (t2 - t0) * h, (d - b) / (t3 - t1) * h
    return (2 * u ** 3 - 3 * u * u + 1) * b + (u ** 3 - 2 * u * u + u) * m1 + (3 * u * u - 2 * u ** 3) * c + (u ** 3 - u * u) * m2
THIGH = [(0, 33), (0.10, 20), (0.20, -2), (0.30, -25), (0.42, -22), (0.56, 8), (0.72, 44), (0.86, 48), (0.94, 41)]       # degrees forward; the right foot is down from 0 to 0.3
KNEEB = [(0, 17), (0.10, 31), (0.20, 27), (0.30, 12), (0.42, 58), (0.56, 102), (0.72, 84), (0.86, 38), (0.94, 20)]
FOOTP = [(0, 4), (0.10, 0), (0.20, -4), (0.30, -34), (0.42, -50), (0.56, -34), (0.72, -10), (0.88, 6)]       # toes up
def aim(n, d, roll=None):                                                  # turns a bone from its rest direction to d
    return (BT[n] - BH[n]).normalized().rotation_difference(Vector(d).normalized()).to_matrix()
SEAT = dict(x=-.40, z=.572, sit=.55, reach=(.10, .80), let_go=(.60, 1.0))      # where the hips rest: the town's bench is .478 m high, its middle .40 m behind his feet
def ease(a, b, v): u = min(1, max(0, (v - a) / (b - a))); return u * u * (3 - 2 * u)
def leg(hip, ank, la, lb, out=(1, 0, 0)):                                                 # the knee in front: the directions of the thigh and the shin
    to = ank - hip; d = min(to.length, la + lb - .001); to.normalize(); k = (la * la - lb * lb + d * d) / (2 * d); out = Vector(out); out = (out - to * out.dot(to)).normalized(); kn = to * k + out * math.sqrt(max(0, la * la - k * k)); return kn, to * d - kn
# where the elbow and the wrist go in each seated clip: Sit has its hands in the pocket; SitCool one arm on the armrest and the other along
# the back; SitLean the elbows on the knees. The bench's armrest is .44 m to his right;
# in SitCool he slides SIDE towards it, so that his forearm lies on it with the palm down.
SIDE = -.13
ARMS = {'SitCool': {'R': ((-.47, -.43, .722), (-.20, -.440, .700), (1, 0, -.10)), 'L': ((-.71, .30, .925), (-.70, .68, .905), (.35, .45, -.80))},
        'SitLean': {'R': ((-.17, -.15, .665), (.03, -.035, .60), (.70, .35, -.62)), 'L': ((-.17, .15, .665), (.03, .035, .565), (.70, -.35, -.62))}}
def sit(f, clip):                                                                # frames 0 to 30: he sits down; 30 to 150: hands in the pocket, his feet swing (that part loops)
    D = {}; v = min(1, f / 30); p = max(0, (f - 30) / 120); down = ease(0, SEAT['sit'], v); fwd = math.sin(math.pi * ease(0, .85, v)); back = ease(.45, 1, v); reach = ease(*SEAT['reach'], v); go = ease(*SEAT['let_go'], v); br = math.sin(2 * TAU * p)
    look = float(cyc([(0, 0), (.20, 0), (.32, 24), (.50, 24), (.62, -14), (.78, -14), (.90, 0)], p)) if p > 0 else 0
    a, b_, c, d, e = {'Sit': (9, 12, 15, 7, 3), 'SitCool': (12, 17, 20, 12, 8), 'SitLean': (-16, -36, -50, -30, -12)}[clip]; nod = 3 * math.sin(6 * TAU * p) if clip == 'SitCool' else 0      # leaning back, or forward; SitCool nods to his music
    D['Hips'] = R('Y', 16 * fwd - a * back); D['Spine'] = R('Y', 26 * fwd - b_ * back); D['Chest'] = R('Z', look * .12) @ R('X', 6 * back * (clip == 'SitCool')) @ R('Y', 30 * fwd - c * back - 1.2 * br); D['Neck'] = R('Z', look * .5) @ R('Y', 14 * fwd - d * back); D['Head'] = R('Z', look) @ R('Y', 6 * fwd - e * back + 1.5 * br + nod)
    hips = Vector(BH['Hips']) * (1 - down) + Vector((SEAT['x'], SIDE * (clip == 'SitCool'), SEAT['z'])) * down; hips.z += .02 * math.sin(math.pi * down)
    for n, s in (('R', -1), ('L', 1)):
        hip = hips + D['Hips'] @ (BH['Thigh' + n] - BH['Hips']); la, lb = (BT['Thigh' + n] - BH['Thigh' + n]).length, (BT['Shin' + n] - BH['Shin' + n]).length; swing = math.radians(11 * s * math.sin(3 * TAU * p) * (1 if f > 30 else 0) - 2)
        rest = hip + Vector((la * math.cos(math.radians(6)), 0, -la * math.sin(math.radians(6)))) + Vector((math.sin(swing), 0, -math.cos(swing))) * lb; floor = Vector((BH['Foot' + n].x, hip.y, BH['Foot' + n].z)); 
        if clip != 'Sit': rest, swing = Vector((hip.x + (.33 if clip == 'SitCool' else .28), hip.y + s * .02, floor.z)), 0                   # the foot stays on the ground
        kn, sh_ = leg(hip, floor * (1 - go) + rest * go, la, lb); th = kn
        if clip == 'SitCool' and n == 'L':                                 # this ankle rests on the other knee
            up = ease(.55, 1, v); bob = math.sin(6 * TAU * p + 1); ank = Vector((other.x - .03, other.y - .01, other.z + .115)); mid = (floor + ank) / 2 + Vector((.16, .10, .05)); at = floor * (1 - up) ** 2 + mid * 2 * up * (1 - up) + ank * up * up
            th, sh_ = leg(hip, at, la, lb, (1 - up, up, .35 * up)); D['Thigh' + n], D['Shin' + n] = aim('Thigh' + n, th), aim('Shin' + n, sh_); D['Foot' + n] = R('X', -66 * up) @ R('Y', -6 * bob * up); continue
        other = hip + kn
        out = Vector((0, s * .10, 0)); D['Thigh' + n] = aim('Thigh' + n, th.normalized() + out * go); D['Shin' + n] = aim('Shin' + n, sh_.normalized() + out * .3 * go); D['Foot' + n] = R('Z', s * 10) @ R('Y', (16 - math.degrees(swing) * .6) * go * (clip == 'Sit'))
    return D, hips, reach
def pose(clip, t):
    D = {}; two = 2 * TAU * t; hop = 0; seat = None
    if clip == 'Run':
        tw = math.cos(TAU * (t - .05)); D['Hips'] = R('Z', 9 * tw) @ R('X', 3 * math.sin(TAU * t)) @ R('Y', 8); D['Spine'] = R('Y', 10); D['Chest'] = R('Z', -13 * tw) @ R('Y', 12 + 2 * math.cos(two)); D['Neck'] = R('Y', 6); D['Head'] = R('Z', 2 * tw) @ R('Y', 3 + 2 * math.cos(two + 1))
        for n, ph in (('R', 0.0), ('L', 0.5)): u = t + ph; D['Thigh' + n] = R('Y', -float(cyc(THIGH, u))); D['Shin' + n] = D['Thigh' + n] @ R('Y', float(cyc(KNEEB, u))); D['Foot' + n] = R('Y', -float(cyc(FOOTP, u)))
        for n, s in (('R', -1), ('L', 1)):                                 # each arm goes with the other leg
            w = -tw * -s; a = math.radians(-8 + 40 * w); f = a + math.radians(84 + 12 * w); D['Clav' + n] = D['Chest']; D['Up' + n] = aim('Up' + n, (math.sin(a), s * .30, -math.cos(a))); D['Low' + n] = aim('Low' + n, (math.sin(f), -s * .22, -math.cos(f))); D['Hand' + n] = D['Low' + n]
        u = t % .5; hop = .05 * math.sin(math.pi * (u - .30) / .20) if u > .30 else 0
    if clip.startswith('Sit'): D, seat, reach = sit(t * 150, clip)
    elif clip != 'Run':
        f = t * 140; p = t if clip == 'Stand' else max(0, (f - 20) / 120); reach = 0 if clip == 'Stand' else min(1, f / 20); reach = reach * reach * (3 - 2 * reach); two = 2 * TAU * p; br = math.sin(two); lean = math.sin(TAU * p)
        look = 0 if clip == 'Stand' else float(cyc([(0, 0), (.30, 0), (.42, 20), (.62, 20), (.76, 0), (.90, 0)], p))
        D['Hips'] = R('X', 1.6 * lean); D['Spine'] = R('X', -.8 * lean) @ R('Y', 1); D['Chest'] = R('Z', look * .16) @ R('Y', -1.5 * br); D['Neck'] = R('Z', look * .5); D['Head'] = R('Z', look) @ R('Y', -3 + 1.2 * (math.sin(two - .6) + math.sin(.6))) @ R('X', look * .08)
        for n, s in (('R', -1), ('L', 1)):
            D['Thigh' + n] = R('X', 1.6 * lean + s * 2.5) ; D['Shin' + n] = R('X', 1.6 * lean + s * 1.5) @ R('Y', 2); D['Foot' + n] = R('Z', s * 10)
    if clip != 'Run':
        for n, s in (('R', -1), ('L', 1)):
            D['Clav' + n] = D['Chest']; sh = BH['Up' + n]; side, via, pocket = (Vector(v) for v in ((.040, s * .243, .695), (.240, s * .200, .860), (.070, s * .096, .868))); to = side * (1 - reach) ** 2 + via * 2 * reach * (1 - reach) + pocket * reach * reach - sh      # where the wrist goes: from beside the leg, round the front, into the pocket
            la, lb = (BT['Up' + n] - sh).length, (BT['Low' + n] - BH['Low' + n]).length; d = min(to.length, la + lb - .002); k = (la * la - lb * lb + d * d) / (2 * d); to.normalize()
            out = Vector((-.75, s * (.35 + .65 * reach), -.15)); out = (out - to * out.dot(to)).normalized(); el = to * k + out * math.sqrt(max(0, la * la - k * k)); C = D['Chest']; low = (to * d - el).normalized(); turn = max(0, reach * 2 - 1)
            if clip in ARMS:
                E, W_, h = (Vector(q) for q in ARMS[clip][n]); u = ease(.35, 1, min(1, t * 5)); at = seat + D['Hips'] @ (BH['Spine'] - BH['Hips']) + D['Spine'] @ (BH['Chest'] - BH['Spine']) + C @ (sh - BH['Chest'])
                goal = (E - at).normalized(); fore = (W_ - at - goal * la).normalized(); mids = (Vector((-.3, s * .9, -.35)), Vector((.7, s * .3, .5))) if clip == 'SitCool' else (Vector((.3, s * .5, -.8)), Vector((.9, 0, .2)))
                bend = lambda x, m, y: (x * (1 - u) ** 2 + m * 2 * u * (1 - u) + y * u * u).normalized()
                D['Up' + n], D['Low' + n], D['Hand' + n] = aim('Up' + n, bend(C @ el.normalized(), mids[0], goal)), aim('Low' + n, bend(C @ low, mids[1], fore)), aim('Hand' + n, bend(C @ low, mids[1], h.normalized()))
                if clip == 'SitCool' and n == 'R': D['Low' + n], D['Hand' + n] = (Matrix.Rotation(-math.radians(a) * u, 3, ax) @ q for a, ax, q in ((45, fore, D['Low' + n]), (90, h.normalized(), D['Hand' + n])))      # palm down
                continue
            D['Up' + n] = aim('Up' + n, C @ el); D['Low' + n] = aim('Low' + n, C @ low); D['Hand' + n] = aim('Hand' + n, C @ (low * (1 - turn) + Vector((-1.0, -s * .9, -.1)).normalized() * turn))
    P = {}
    for n in ORDER: p = PARENT[n]; P[n] = P[p] + D[p] @ (BH[n] - BH[p]) if p else Vector(seat or BH[n])
    low = min(min((P['Foot' + n] + D['Foot' + n] @ (Vector((x, BH['Foot' + n].y, 0)) - BH['Foot' + n])).z for x in (-0.085, 0.165)) for n in 'RL')
    if seat is None:
        for n in ORDER: P[n] = P[n] - Vector((0, 0, low - hop))
    return D, P
ORDER = [b.name for b in arm.data.bones]; REST = {b.name: b.matrix_local.copy() for b in arm.data.bones}
SITS = ('Sit', 'SitCool', 'SitLean'); FPS = 30; sc.render.fps = FPS; LEN = {'Run': 20, 'Stand': 120, 'Idle': 140, 'Sit': 150, 'SitCool': 150, 'SitLean': 150}; arm.animation_data_create(); actions = {}
for b in arm.pose.bones: b.rotation_mode = 'QUATERNION'
for clip, frames in LEN.items():
    act = bpy.data.actions.new(clip); act.use_fake_user = True; arm.animation_data.action = act; last = {}
    for f in range(frames + 1):
        D, P = pose(clip, f / frames if clip == 'Idle' or clip in SITS else (f / frames) % 1); W = {}
        for n in ORDER:
            W[n] = Matrix.Translation(P[n]) @ D[n].to_4x4() @ Matrix.Translation(-BH[n]) @ REST[n]; p = PARENT[n]
            loc = (REST[p].inverted() @ REST[n]).inverted() @ (W[p].inverted() @ W[n]) if p else REST[n].inverted() @ W[n]
            q = loc.to_quaternion()
            if n in last and last[n].dot(q) < 0: q.negate()
            last[n] = q; pb = arm.pose.bones[n]; pb.rotation_quaternion = q; pb.keyframe_insert('rotation_quaternion', frame=f)
            if not p: pb.location = loc.translation; pb.keyframe_insert('location', frame=f)
    actions[clip] = act
STRIDE = 2.16                                                              # metres a cycle: a step every 0.34 s at the town's 3.2 m/s (TownPlayerView's footsteps)
xs = [pose('Run', t)[1]['FootR'].x for t in (0.04, 0.26)]; print('PLAYER stride', STRIDE, 'the planted foot slides back at', round((xs[0] - xs[1]) / 0.22, 2))
sc.frame_start, sc.frame_end = 0, LEN['Idle']

if '--' in sys.argv:
    out = sys.argv[-1]; cam = bpy.data.objects.new('Cam', bpy.data.cameras.new('Cam')); sc.collection.objects.link(cam); sc.camera = cam; cam.data.sensor_fit = 'VERTICAL'
    sc.render.engine = 'BLENDER_WORKBENCH'; sh = sc.display.shading; sh.light = 'FLAT' if 'flat' in out else 'STUDIO'; sh.color_type = 'TEXTURE'; sh.show_cavity = False; sh.show_specular_highlight = False; sh.show_object_outline = True; sc.display.render_aa = '8'; sc.view_settings.view_transform = 'Standard'; sc.view_settings.exposure = .55
    wd = bpy.data.worlds.new('W'); sc.world = wd; wd.color = (.55, .53, .49)
    def shot(w, h, yaw, pitch, dist, fov, at):
        a, p = math.radians(yaw), math.radians(pitch); cam.data.angle = math.radians(fov); at = Vector(at); cam.location = at + Vector((math.cos(a) * math.cos(p), math.sin(a) * math.cos(p), math.sin(p))) * dist; cam.rotation_euler = (at - cam.location).to_track_quat('-Z', 'Y').to_euler()
        sc.render.resolution_x, sc.render.resolution_y = w, h; sc.render.filepath = out + '.t.png'; bpy.ops.render.render(write_still=True); im = bpy.data.images.load(out + '.t.png', check_existing=False); px_ = np.empty(w * h * 4, np.float32); im.pixels.foreach_get(px_); bpy.data.images.remove(im); return px_.reshape(h, w, 4)
    def save(rows, path):
        S = np.concatenate([np.concatenate(r, 1) for r in reversed(rows)], 0); im = bpy.data.images.new('s', S.shape[1], S.shape[0]); im.pixels.foreach_set(S.ravel()); im.filepath_raw = path; im.file_format = 'PNG'; im.save()
    arm.animation_data.action = actions['Stand']; sc.frame_set(0); body_ = (0, 0, .84); hd = (0, 0, 1.36)
    save([[shot(351, 600, y, 4, 4.2, 25, body_) for y in (0, 40, 90, 180)], [shot(468, 460, y, p, 2.0, 18, hd) for y, p in ((0, 0), (35, 8), (200, 25))], [shot(468, 460, y, p, 2.0, 18, hd) for y, p in ((90, 5), (-60, 10), (20, 55))]], out)
    arm.animation_data.action = actions['Run']; row = []
    for yaw in (90, 40):
        r = []
        for f in (0, 3, 6, 8, 10, 13, 16, 18): sc.frame_set(f); r.append(shot(240, 420, yaw, 6, 4.4, 25, body_))
        row.append(r)
    arm.animation_data.action = actions['Idle']; r = []
    for f in (0, 4, 7, 10, 13, 16, 20, 80): sc.frame_set(f); r.append(shot(240, 420, 25, 6, 4.4, 25, body_))
    row.append(r); save(row, out.replace('.png', '_run.png'))
else:
    arm.animation_data.action = actions['Stand']; sc.frame_set(0); bpy.ops.object.select_all(action='DESELECT')
    bpy.ops.export_scene.fbx(filepath=OUT, object_types={'MESH', 'ARMATURE'}, axis_forward='-Z', axis_up='Y', apply_scale_options='FBX_SCALE_ALL', bake_anim=True, bake_anim_use_all_actions=True,
                             bake_anim_use_nla_strips=False, bake_anim_simplify_factor=0, add_leaf_bones=False, path_mode='STRIP')
    bpy.ops.wm.save_as_mainfile(filepath=os.path.join(HERE, 'Character_Player.blend'))
