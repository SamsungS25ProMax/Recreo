"""The two small pieces drawn for the talk with Amy (D129, 24 Dec 2026): a strip of masking tape for the name and a
speech bubble for her chip in the town. Both are grey, so the game tints them. Run: python ArtSource/UI/make_talk_pieces.py"""
from PIL import Image, ImageDraw, ImageChops
UI = 'Assets/_Project/Art/UI/'
A = 4

def tape(w=260, h=74):
    im = Image.new('L', (w * A, h * A), 0); d = ImageDraw.Draw(im); n, z = 7, 9 * A
    pts = [((i % 2) * z, i / n * h * A) for i in range(n + 1)]
    pts += [(w * A - (i % 2) * z, (n - i) / n * h * A) for i in range(n + 1)]
    d.polygon(pts, fill=238); alpha = im.resize((w, h), Image.LANCZOS)
    grain = Image.open(UI + 'Paper_Strip_Thin.png').convert('L').crop((40, 20, 470, 100)).resize((w, h)).point(lambda v: min(255, int(v * .35 + 168)))
    out = Image.merge('RGBA', (grain, grain, grain, alpha)); out.save(UI + 'Px_Tape.png')

def bubble(s=128):
    im = Image.new('L', (s * A, s * A), 0); d = ImageDraw.Draw(im); k = s * A / 128
    d.rounded_rectangle([12 * k, 20 * k, 116 * k, 90 * k], 30 * k, fill=255)
    d.polygon([(34 * k, 84 * k), (30 * k, 114 * k), (64 * k, 88 * k)], fill=255)
    for x in (40, 64, 88): d.ellipse([(x - 8) * k, 47 * k, (x + 8) * k, 63 * k], fill=0)
    a = im.rotate(-3, Image.BICUBIC).resize((s, s), Image.LANCZOS); w = Image.new('L', (s, s), 255)
    Image.merge('RGBA', (w, w, w, a)).save(UI + 'Px_IconTalk.png')

tape(); bubble()
