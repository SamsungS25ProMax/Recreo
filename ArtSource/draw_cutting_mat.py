"""Challenge's background: a plain slate blue cutting mat, one seamless tile (D123).
Not green: the green glass bottle, the drink can and the jars disappeared on it.
python ArtSource/draw_cutting_mat.py out.png"""
import random, sys
from PIL import Image, ImageDraw

SIZE, CELL = 640, 64                       # ten small squares, two bold ones
MAT, FINE, BOLD = (58, 70, 92), (65, 78, 101), (75, 88, 112)

random.seed(4)
tile = Image.new("RGB", (SIZE, SIZE), MAT)
px = tile.load()
for y in range(SIZE):                      # a trace of grain, so it reads as a mat and not as a flat fill
    for x in range(SIZE):
        n = random.randint(-2, 2)
        px[x, y] = tuple(c + n for c in MAT)
d = ImageDraw.Draw(tile)
for i in range(0, SIZE, CELL):
    if i % (CELL * 5):
        d.line([(i, 0), (i, SIZE)], fill=FINE, width=2)
        d.line([(0, i), (SIZE, i)], fill=FINE, width=2)
for i in range(0, SIZE, CELL * 5):         # bold lines last, over the fine ones
    d.rectangle([i, 0, i + 2, SIZE], fill=BOLD)
    d.rectangle([0, i, SIZE, i + 2], fill=BOLD)
tile.save(sys.argv[1])
