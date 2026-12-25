"""D125 (23 Dec 2026): the painted textures of the used diaper and toilet roll tube. python paint_used_items.py OUT_DIR"""
import math, os, random, sys
from PIL import Image, ImageDraw, ImageFilter, ImageFont
OUT, K = sys.argv[1], 3


def canvas(w, h, c):
    im = Image.new("RGB", (w * K, h * K), c)
    return im, ImageDraw.Draw(im)


def save(im, name):
    im.resize((im.width // K, im.height // K), Image.LANCZOS).save(f"{OUT}/{name}.png")


def star(d, x, y, r, a, c):
    d.polygon([(x + (r if i % 2 == 0 else r * .52) * math.sin(a + i * math.pi / 5),
                y - (r if i % 2 == 0 else r * .52) * math.cos(a + i * math.pi / 5)) for i in range(10)], fill=c)


rnd = random.Random(7)
W, H = 768 * K, 512 * K                                  # diaper: v 0 to .93 the outside, above it the plain lining
im, d = canvas(768, 512, (240, 243, 243))
V = lambda v: H * (1 - v)
for i in range(16):                                      # big soft stars and dots, staggered
    for row, v in enumerate((.16, .34, .52, .69)):
        x = (i + .5 * (row % 2) + .25) * W / 16 + rnd.uniform(-8, 8) * K
        y = V(v) + rnd.uniform(-7, 7) * K
        if (i + row) % 2 == 0:
            star(d, x, y, 19 * K, rnd.uniform(-.5, .5), (247, 196, 66))
        else:
            r = rnd.uniform(5, 8) * K
            d.ellipse((x - r, y - r, x + r, y + r), fill=(140, 196, 232))
wave = [(x, V(.80) + 5 * K * math.sin(x / W * math.tau * 12)) for x in range(0, W + 1, 4)]
d.polygon(wave + [(W, V(.935)), (0, V(.935))], fill=(142, 197, 233))
for k in (.845, .885):                                   # the gathered elastic
    d.line([(x, V(k) + 1.5 * K * math.sin(x / W * math.tau * 30)) for x in range(0, W + 1, 4)], fill=(108, 170, 214), width=3 * K)
for i in range(30):                                      # wrinkles: short tapering strokes, more of them near the waist
    x, v = rnd.uniform(0, W), .80 - .62 * rnd.random() ** 1.4
    n, a, bend = rnd.uniform(22, 62) * K, rnd.choice((-1, 1)) * rnd.uniform(.9, 1.5), rnd.uniform(-.5, .5)
    for j in range(24):
        u = j / 23
        r = (.4 + 2.1 * math.sin(math.pi * u)) * K
        px, py = x + n * u * math.cos(a + bend * u), V(v) + n * u * math.sin(a + bend * u)
        d.ellipse((px - r, py - r, px + r, py + r), fill=(176, 192, 214))
d.rectangle((0, 0, W, V(.935)), fill=(246, 247, 244))
d.rectangle((0, V(.970), W, V(.948)), fill=(214, 228, 238))   # the cuffs' and the lining's shaded fold
save(im, "T_Diaper_Print")

W, H = 512 * K, 512 * K                                  # tube: v .30 to 1 the board, .24 to .30 its cut edge, below it the paper scrap
im, d = canvas(512, 512, (178, 128, 80))
V = lambda v: H * (1 - v)
top, low = V(1), V(.30)
for i in range(260):                                     # brushed board fibres along the spiral
    x, y = rnd.uniform(-.3, 1) * W, rnd.uniform(top, low)
    n = rnd.uniform(20, 70) * K
    c = rnd.choice([(168, 118, 72), (188, 139, 90), (172, 122, 75)])
    d.line((x, y, x + n, y - n * .62), fill=c, width=rnd.randint(2, 5) * K)
for i in range(-3, 4):                                   # the spiral seam: a dark line with a light lip
    x0 = i * W / 2
    d.line((x0, low, x0 + W, low - W * .70), fill=(122, 82, 48), width=5 * K)
    d.line((x0, low + 6 * K, x0 + W, low - W * .70 + 6 * K), fill=(206, 160, 110), width=4 * K)
for i in range(15):                                      # glued paper left where the roll began
    x, y = W * (.30 + .028 * i) + rnd.uniform(-5, 5) * K, V(.72) + rnd.uniform(-10, 10) * K
    r = rnd.uniform(5, 13) * K
    d.polygon([(x + r * rnd.uniform(.6, 1.1) * math.cos(a), y + r * rnd.uniform(.5, .9) * math.sin(a)) for a in (0, 1, 2.1, 3.1, 4.2, 5.3)],
              fill=(240, 238, 230))
d.rectangle((0, V(.30), W, V(.24)), fill=(214, 172, 124))
d.rectangle((0, V(.24), W, H), fill=(244, 243, 238))
for x in range(12, 512, 26):                             # the scrap's perforation-like quilting
    for y in (.06, .12, .18):
        d.ellipse(((x - 3) * K, V(y) - 3 * K, (x + 3) * K, V(y) + 3 * K), fill=(222, 224, 226))
save(im, "T_ToiletRoll_Outer")

W, H = 320, 256                                          # egg tray: 5 by 4 cups of 64 pixels, dark inside, pale posts where four meet
im = Image.new("RGB", (W, H))
for y in range(H):
    for x in range(W):
        r = math.hypot(x % 64 - 31.5, y % 64 - 31.5) / 30
        i, j = (x + 32) % 64 - 32, (y + 32) % 64 - 32
        k = .36 + .56 * min(1, r) ** 3.2 + .24 * math.exp(-(i * i + j * j) / 120) + rnd.uniform(-.03, .03)
        im.putpixel((x, y), tuple(min(255, int(c * k)) for c in (198, 190, 174)))
im.filter(ImageFilter.GaussianBlur(.8)).resize((640, 512), Image.LANCZOS).save(f"{OUT}/T_EggTray_Pulp.png")

FONT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "../../../Assets/ThirdParty/Archivo/Archivo-ExtraBold.ttf")
im, d = canvas(384, 256, (252, 246, 228))                # its paper slip: an egg and the word TELUR
W, H = 384 * K, 256 * K
d.rectangle((0, 0, W, 84 * K), fill=(206, 44, 38))
d.text((W / 2, 43 * K), "TELUR", font=ImageFont.truetype(FONT, 74 * K), fill=(255, 250, 232), anchor="mm")
egg = [(98 * K + 47 * K * math.sin(t) * (1 - .13 * math.cos(t)), 172 * K - 63 * K * math.cos(t)) for t in (math.tau * i / 90 for i in range(90))]
d.polygon(egg, fill=(214, 150, 98), outline=(120, 70, 40), width=5 * K)
d.ellipse((74 * K, 126 * K, 94 * K, 158 * K), fill=(240, 196, 154))
d.text((264 * K, 140 * K), "GRED A", font=ImageFont.truetype(FONT, 44 * K), fill=(60, 40, 30), anchor="mm")
d.text((264 * K, 198 * K), "20 BIJI", font=ImageFont.truetype(FONT, 44 * K), fill=(206, 44, 38), anchor="mm")
save(im, "T_EggTray_Slip")
