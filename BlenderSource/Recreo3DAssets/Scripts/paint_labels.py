"""D125, part 2 (23 Dec 2026): real words on the items' labels, where the first ones had blank bars.
python paint_labels.py OUT_DIR      Reads the old textures from the Archive folder where part of the art is kept."""
import math, os, sys
from PIL import Image, ImageChops, ImageDraw, ImageFont
OUT, K = sys.argv[1], 2
ROOT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "../../..")
SRC = ROOT + "/Archive/2026-12-23_used_items_originals/"
FONT = {"a": "Archivo/Archivo-ExtraBold.ttf", "s": "SairaStencilOne/SairaStencilOne-Regular.ttf", "m": "PermanentMarker/PermanentMarker-Regular.ttf"}


class Label:
    def __init__(s, name, size=None, bg=None):
        s.name = name
        if bg:
            s.im = Image.new("RGB", (size[0] * K, size[1] * K), bg)
        else:
            old = Image.open(SRC + name + ".png").convert("RGB")
            s.im = old.resize((old.width * K, old.height * K), Image.LANCZOS)
        s.d, s.w, s.h = ImageDraw.Draw(s.im), s.im.width // K, s.im.height // K

    def box(s, x0, y0, x1, y1, c, r=0, line=None, lw=0):
        s.d.rounded_rectangle([v * K for v in (x0, y0, x1, y1)], r * K, fill=c, outline=line, width=lw * K)

    def dot(s, x, y, r, c, ry=None):
        ry = ry or r
        s.d.ellipse([v * K for v in (x - r, y - ry, x + r, y + ry)], fill=c)

    def poly(s, pts, c):
        s.d.polygon([(x * K, y * K) for x, y in pts], fill=c)

    def text(s, x, y, t, size, c, f="a", wide=None, edge=0, ec=None):
        """Centred; shrinks to fit wide."""
        font = ImageFont.truetype(f"{ROOT}/Assets/ThirdParty/{FONT[f]}", int(size * K))
        if wide and s.d.textlength(t, font=font) > wide * K:
            font = ImageFont.truetype(f"{ROOT}/Assets/ThirdParty/{FONT[f]}", int(size * K * wide * K / s.d.textlength(t, font=font)))
        s.d.text((x * K, y * K), t, font=font, fill=c, anchor="mm", stroke_width=int(edge * K), stroke_fill=ec)

    def wave(s, y, amp, n, c, to=None):
        top = [(x, y + amp * math.sin(x / s.w * math.tau * n)) for x in range(0, s.w + 1, 4)]
        s.poly(top + [(s.w, to or s.h), (0, to or s.h)], c)

    def save(s):
        im = s.im.resize((s.w, s.h), Image.LANCZOS)
        if s.w == 1024 and s.name != "T_MilkBottle_Label":                              # round labels: the word faces the camera at rest
            im = ImageChops.offset(im, 110, 0)
        im.save(f"{OUT}/{s.name}.png")


def turn(cx, cy, pts, deg, k=1):
    a = math.radians(deg)
    return [(cx + k * (x * math.cos(a) - y * math.sin(a)), cy + k * (x * math.sin(a) + y * math.cos(a))) for x, y in pts]


def leaf(l, x, y, r, deg, c):
    l.poly(turn(x, y, [(r * math.cos(t), r * .42 * math.sin(t) * (1 + .25 * math.cos(t))) for t in (math.tau * i / 40 for i in range(40))], deg), c)


def slice_(l, x, y, r):
    l.dot(x, y, r, (255, 250, 230)), l.dot(x, y, r * .93, (240, 130, 10)), l.dot(x, y, r * .82, (255, 244, 214))
    for i in range(8):
        l.poly(turn(x, y, [(0, 0), (.72 * r, -.24 * r), (.76 * r, 0), (.72 * r, .24 * r)], i * 45 + 10), (255, 184, 40))


def berry(l, x, y, r):
    pts = [(r * .95 * math.sin(t) * (1 - .14 * (1 - math.cos(t))), -r * math.cos(t) * (1 if math.cos(t) > 0 else 1.25)) for t in (math.tau * i / 60 for i in range(60))]
    l.poly([(x + a, y + b) for a, b in pts], (226, 38, 62))
    for a, b in ((-.45, -.25), (0, -.3), (.45, -.25), (-.25, .15), (.25, .15), (0, .55)):
        l.dot(x + a * r, y + b * r, r * .07, (255, 220, 120), r * .11)
    for i in range(5):
        leaf(l, x + (i - 2) * r * .30, y - r * .92, r * .42, 90 + (i - 2) * -28, (52, 152, 70))


def fish(l, x, y, k):
    body = [(-88 * math.cos(t), 27 * math.sin(t) * (1 - .18 * math.cos(t))) for t in (math.tau * i / 50 for i in range(50))]
    l.poly(turn(x, y, [(70, 0), (112, -30), (102, 0), (112, 30)], 0, k), (150, 172, 196))
    l.poly(turn(x, y, body, 0, k), (222, 234, 244))
    l.poly(turn(x, y, [p for p in body if p[1] < -4] , 0, k), (96, 128, 164))
    l.dot(x - 62 * k, y - 5 * k, 7 * k, (255, 255, 255)), l.dot(x - 62 * k, y - 5 * k, 3.6 * k, (20, 24, 34))
    for q in (-28, -8, 12):
        l.d.arc([v * K for v in (x + (q - 10) * k, y - 14 * k, x + (q + 10) * k, y + 16 * k)], -70, 70, fill=(150, 172, 196), width=int(3 * k * K))


def bean(l, x, y, r, deg, c=(120, 66, 32), line=(66, 34, 16)):
    l.poly(turn(x, y, [(r * math.cos(t), r * .66 * math.sin(t)) for t in (math.tau * i / 30 for i in range(30))], deg), c)
    p = turn(x, y, [(-r * .9, 0), (-r * .3, -r * .14), (r * .3, r * .14), (r * .9, 0)], deg)
    l.d.line([(a * K, b * K) for a, b in p], fill=line, width=int(r * .16 * K))


CREAM = (255, 246, 222)

l = Label("T_CoffeeJar_Label", (1024, 288), (74, 40, 22))
l.box(0, 0, 1024, 16, CREAM), l.box(0, 16, 1024, 26, (222, 168, 62)), l.box(0, 262, 1024, 272, (222, 168, 62)), l.box(0, 272, 1024, 288, CREAM)
for c in (256, 768):
    l.text(c, 104, "KOPI", 128, CREAM)
    l.box(c - 128, 164, c + 128, 214, (222, 168, 62), 10)
    l.text(c, 190, "KAMPUNG", 42, (66, 34, 16))
    for x, y, a in ((-158, 184, 30), (-186, 206, -40), (160, 190, 140), (188, 170, 20)):
        bean(l, c + x, y, 17, a, (150, 88, 44))
    l.text(c, 238, "200 g", 26, CREAM)
l.save()

l = Label("T_JuiceBottle_Label", (1024, 368), (255, 150, 22))
l.box(0, 0, 1024, 30, (238, 108, 8)), l.box(0, 338, 1024, 368, (238, 108, 8)), l.box(0, 30, 1024, 36, (255, 214, 120)), l.box(0, 332, 1024, 338, (255, 214, 120))
for c in (256, 768):
    slice_(l, c + 92, 112, 68), leaf(l, c + 150, 62, 34, -35, (52, 160, 72))
    l.text(c - 78, 112, "JUS", 92, (255, 255, 255), edge=5, ec=(196, 74, 4))
    l.text(c, 224, "OREN", 138, (255, 255, 255), wide=330, edge=7, ec=(196, 74, 4))
    l.text(c, 308, "300 ml", 30, (130, 50, 4))
l.save()

l = Label("T_JamJar_Label", (1024, 208), (255, 248, 228))
l.box(0, 0, 1024, 14, (142, 24, 52)), l.box(0, 194, 1024, 208, (142, 24, 52))
for c in (256, 768):
    l.text(c - 52, 66, "JEM", 62, (142, 24, 52))
    l.text(c - 52, 134, "CERI", 84, (142, 24, 52))
    for x, y in ((88, 132), (138, 120)):
        l.d.line([((c + x) * K, (y - 22) * K), ((c + 128) * K, 48 * K)], fill=(70, 120, 50), width=5 * K)
        l.dot(c + x, y, 27, (202, 24, 50)), l.dot(c + x - 9, y - 9, 6, (255, 170, 180))
    leaf(l, c + 148, 46, 26, -20, (62, 150, 66))
l.save()

l = Label("T_Vinegar_Label", (1024, 488), (252, 252, 246))
l.box(0, 0, 1024, 52, (34, 140, 62)), l.box(0, 436, 1024, 488, (34, 140, 62)), l.box(0, 52, 1024, 62, (150, 210, 90)), l.box(0, 426, 1024, 436, (150, 210, 90))
for c in (256, 768):
    l.poly([(c + 40 * math.sin(t) * (1 if math.cos(t) < 0 else (1 - math.cos(t)) ** .6), 142 - 52 * math.cos(t)) for t in (math.tau * i / 60 for i in range(60))], (246, 196, 60))
    leaf(l, c + 62, 120, 34, -35, (62, 160, 70)), leaf(l, c - 62, 120, 34, 215, (62, 160, 70))
    l.text(c, 268, "CUKA", 136, (24, 112, 48))
    l.box(c - 132, 344, c + 132, 400, (246, 196, 60), 12)
    l.text(c, 373, "MAKAN", 46, (24, 82, 38))
l.save()

l = Label("T_SardineTin_Label", (1024, 412), (206, 34, 32))
l.box(0, 0, 1024, 22, (150, 18, 22))
l.wave(272, 14, 2, (255, 246, 222)), l.wave(284, 14, 2, (252, 200, 52)), l.wave(376, 8, 2, (150, 18, 22))
for c in (256, 768):
    l.text(c, 90, "SARDIN", 112, (255, 255, 255), wide=350, edge=6, ec=(120, 10, 16))
    fish(l, c - 40, 190, 1.05), fish(l, c + 30, 232, 1.0)
    l.dot(c + 142, 178, 34, (236, 70, 48)), l.dot(c + 132, 168, 8, (255, 176, 150))
    for a in range(5):
        leaf(l, c + 142 + 9 * math.cos(a * 1.256 - 1.57), 148 + 6 * math.sin(a * 1.256 - 1.57), 15, math.degrees(a * 1.256 - 1.57), (58, 150, 66))
    l.text(c, 332, "SOS TOMATO", 48, (150, 18, 22), wide=320)
l.save()

l = Label("T_MilkBottle_Label")
l.box(620, 0, 930, 222, l.im.getpixel((10, 40)))
l.text(774, 72, "SUSU", 96, (28, 92, 176), wide=226), l.text(774, 146, "SEGAR", 58, (28, 92, 176), wide=200)
l.box(0, 196, 1024, 320, l.im.getpixel((10, 40)))
l.wave(226, 14, 4, (255, 255, 255)), l.wave(240, 14, 4, (28, 92, 176))
l.text(774, 292, "1 LITER", 34, (255, 255, 255))
l.save()

l = Label("T_WaterBottle_Label", (1024, 304), (90, 180, 232))
for y in range(304):
    t = y / 303
    l.d.rectangle((0, y * K, 1024 * K, y * K + K), fill=tuple(int(a + (b - a) * t) for a, b in zip((120, 202, 244), (28, 118, 204))))
for y, c in ((196, (255, 255, 255)), (208, (24, 104, 190))):
    l.wave(y, 12, 3, c)
for c in (256, 768):
    l.text(c, 62, "AIR", 78, (255, 255, 255), edge=5, ec=(16, 84, 166))
    l.text(c, 138, "MINERAL", 92, (255, 255, 255), wide=330, edge=5, ec=(16, 84, 166))
    l.text(c, 262, "600 ml", 44, (255, 255, 255))
l.save()

l = Label("T_YoghurtCup_Label", (1024, 362), (255, 255, 255))
l.wave(206, 15, 2, (252, 186, 212)), l.wave(218, 15, 2, (240, 92, 146))
for c in (256, 768):
    l.text(c, 82, "YOGURT", 100, (212, 40, 104), wide=330)
    berry(l, c, 190, 50)
    l.text(c, 304, "STRAWBERI", 48, (255, 255, 255), wide=300)
l.save()

l = Label("T_YoghurtCup_Lid", (512, 512), (255, 255, 255))
l.dot(256, 256, 254, (240, 92, 146)), l.dot(256, 256, 192, (255, 255, 255)), l.dot(256, 256, 170, (255, 226, 236))
berry(l, 256, 200, 74), l.text(256, 342, "YOGURT", 70, (212, 40, 104), wide=270)
l.save()

l = Label("T_Detergent_Label")
l.box(42, 26, 358, 100, (232, 50, 140), 24), l.text(200, 64, "SABUN", 66, (255, 255, 255))
l.box(40, 304, 360, 360, (255, 255, 255)), l.text(200, 328, "CUCI BAJU", 46, (18, 74, 128), wide=300)
l.text(200, 426, "2 LITER", 44, (255, 255, 255))
l.save()

l = Label("T_CerealBox_Front")
l.box(36, 30, 420, 134, (214, 38, 34), 26, (255, 246, 222), 5), l.text(228, 83, "BIJIRIN", 86, (255, 255, 255), wide=340)
l.box(110, 146, 346, 192, (255, 246, 222), 22), l.text(228, 170, "RANGUP", 36, (170, 52, 10))
l.box(28, 600, 172, 652, (255, 255, 255), 12), l.text(100, 627, "500 g", 38, (214, 38, 34))
l.save()

l = Label("T_CerealBox_Side")
l.text(78, 98, "BIJIRIN", 34, (255, 255, 255), wide=112)
l.save()

l = Label("T_BiscuitTin_Front")
l.box(136, 62, 488, 142, (198, 34, 38), 20, (226, 172, 48), 6), l.text(312, 103, "BISKUT", 62, (255, 246, 222))
l.save()

l = Label("T_BiscuitTin_Lid")
l.text(256, 84, "BISKUT", 62, (244, 196, 74)), l.text(256, 434, "MENTEGA", 50, (244, 196, 74))
l.save()

l = Label("T_CardboardBox_Label")
l.box(20, 24, 240, 74, (52, 60, 76)), l.text(130, 50, "KEPADA", 36, (255, 255, 255))
l.box(20, 196, 240, 258, (255, 236, 200)), l.text(130, 228, "RAPUH", 44, (206, 44, 38))
l.save()

l = Label("T_FruitTray_Sticker", (256, 160), (255, 248, 228))
l.box(0, 100, 256, 160, (232, 88, 34))
l.dot(52, 54, 36, (255, 150, 24)), l.dot(42, 44, 8, (255, 214, 140)), leaf(l, 66, 16, 20, -35, (62, 150, 66))
l.text(168, 54, "LIMAU", 48, (170, 58, 14), wide=146), l.text(128, 131, "RM 5.90", 44, (255, 255, 255))
l.save()

l = Label("T_PizzaBox_Lid")
l.box(120, 440, 480, 526, (206, 36, 32), 22), l.text(300, 484, "PIZZA", 76, (255, 246, 222))
l.box(170, 528, 430, 566, l.im.getpixel((60, 1130))), l.text(300, 552, "PANAS DAN SEGAR", 28, (206, 36, 32), wide=260)
l.save()

l = Label("T_PaperBag_Front")
c = l.im.getpixel((120, 1000))
l.box(170, 370, 310, 400, c), l.text(240, 408, "TERIMA KASIH", 52, (255, 246, 222), "m", 330)
l.save()

l = Label("T_CoffeeCup_Sleeve")
for c in (256, 768):
    l.text(c, 98, "KOPI", 104, (86, 46, 22), "s"), bean(l, c - 150, 98, 26, 30, (104, 58, 28), (176, 120, 72)), bean(l, c + 150, 98, 26, -30, (104, 58, 28), (176, 120, 72))
l.save()
