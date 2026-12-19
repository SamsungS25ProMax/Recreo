"""Kitchen props for Diorama_Kitchen (Level 2, D66), 8 Nov 2026 (Iteration 27). The developer: the kitchenware
"looks so low-detailed and ugly ... make sure one by one that it look like what it suppose to look". Each function
models one real object at real size (metres) around the world origin, bottom at z = 0, front facing -y (towards the
camera), and returns it joined with its origin on its base, placed at loc and turned by rot (radians about z).
Round things are turned on a lathe (dio.lathe: a profile spun around the z axis), handles and pipes are tubes, boxy
appliances are moulded panels (dio.hull soft=True).
Load after dio_kit:  kp = load('kitchen_props')  (see build_kitchen.py)."""
import bpy, math, random
from mathutils import Vector
import sys
dio = sys.modules['dio']
L, T, H, B, C, ball = dio.lathe, dio.tube, dio.hull, dio.box, dio.cyl, dio.ball
STEEL, CHROME, BLACK, WOOD, DARKWOOD = '#b9c1c7', '#d5dadd', '#2b2d30', '#a8774f', '#7a5236'
up = (math.pi / 2, 0, 0)           # turn a z-axis cylinder to lie along y


def done(parts, name, loc, rot):
    return dio.assemble(parts, name, loc, rot)


# ---------------------------------------------------------------- cookware
def wok(name, loc=(0, 0, 0), rot=0.0, sudip=True):
    """A carbon-steel wok (kuali), 0.38 m across (v2, 10 Nov 2026: the developer asked for more detail): a
    round-bottomed bowl with a rolled rim, a dark seasoned middle and a lighter worn band inside, a steel socket
    riveted to the bowl with a wooden grip, a ferrule and a hanging ring, a riveted loop handle opposite, and a
    sudip (wok turner) resting in it with its handle on the rim."""
    steel, body, seasoned, worn = '#4a4e54', '#26282b', '#131416', '#3b3f44'
    outer = [(0, 0), (0.05, 0.003), (0.09, 0.012), (0.13, 0.03), (0.16, 0.052), (0.18, 0.07), (0.19, 0.086)]

    def inside(r):
        """Height of the bowl's inner surface at radius r."""
        for (r0, z0), (r1, z1) in zip(outer, outer[1:]):
            if r0 <= r <= r1:
                slope = (z1 - z0) / (r1 - r0)
                return z0 + (r - r0) * slope + 0.004 * math.sqrt(1 + slope * slope)
        return outer[-1][1]

    def skin(part, r0, r1, color, n=8):
        """A thin skin lying on the inside of the bowl between two radii (a colour band)."""
        rs = [r0 + (r1 - r0) * k / n for k in range(n + 1)]
        top = [(r, inside(r) + 0.0014) for r in rs]
        bot = [(r, inside(r) + 0.0002) for r in reversed(rs)]
        prof = top + bot + ([] if r0 < 1e-6 else [top[0]])
        return L(name + part, prof, color, segs=56)

    p = [L(name + '_Bowl', dio.shell(outer, 0.004), body, segs=56)]
    p.append(skin('_Seasoned', 0.0, 0.105, seasoned))
    p.append(skin('_Worn', 0.125, 0.168, worn))
    p.append(dio.torus(name + '_Rim', 0.19, 0.0048, (0, 0, 0.087), steel, rot=(0, 0, 0), segs=(56, 8)))
    # the long handle: a socket riveted to the bowl, a ferrule, a wooden grip and a hanging ring
    a, b, c = Vector((0.176, 0, 0.07)), Vector((0.30, 0, 0.122)), Vector((0.48, 0, 0.198))
    p.append(dio.limb(name + '_Socket', a, b, 0.019, 0.015, steel, verts=20))
    plate = ball(name + '_SocketPlate', 0.03, (0.176, 0, 0.066), steel, scale=(0.45, 1.3, 1.0), segs=16)
    plate.rotation_euler = (0, math.radians(-42), 0)
    p.append(plate)
    for sy in (-0.024, 0, 0.024):
        p.append(ball(name + f'_Rivet{sy}', 0.0048, (0.1665, sy, 0.0745 - abs(sy) * 0.12), '#8d949b', segs=10))
    p.append(dio.limb(name + '_Grip', b - (c - b) * 0.04, c, 0.017, 0.02, WOOD, verts=20))
    p.append(dio.limb(name + '_Ferrule', b - (c - b) * 0.05, b + (c - b) * 0.1, 0.0185, 0.0185, '#8d949b', verts=20))
    p.append(ball(name + '_GripEnd', 0.02, tuple(c), WOOD, segs=16))
    p.append(dio.torus(name + '_HangRing', 0.016, 0.0035, tuple(c + (c - b).normalized() * 0.03), '#8d949b',
                       rot=(math.pi / 2, 0, 0), segs=(20, 6)))
    # the small loop handle opposite, on two riveted plates
    p.append(T(name + '_Loop', dio.rounded([(-0.181, -0.045, 0.074), (-0.238, -0.045, 0.088), (-0.238, 0.045, 0.088),
                                            (-0.181, 0.045, 0.074)], 0.025), 0.0075, steel))
    for sy in (-0.045, 0.045):
        lp = ball(name + f'_LoopPlate{sy}', 0.016, (-0.181, sy, 0.072), steel, scale=(0.5, 1.0, 1.2), segs=12)
        lp.rotation_euler = (0, math.radians(42), 0)
        p.append(lp)
        p.append(ball(name + f'_LoopRivet{sy}', 0.004, (-0.1745, sy, 0.0765), '#8d949b', segs=10))
    if sudip:
        # the blade lies on the bowl's slope; the handle runs up over the rim
        blade = B(name + '_SudipBlade', (0.075, 0.09, 0.003), (-0.012, -0.058, inside(0.059) + 0.004), '#b9c1c7', bevel=0.001)
        blade.rotation_euler = (math.radians(-12.5), 0, math.radians(8))
        p.append(blade)
        h0, h1 = Vector((-0.022, -0.098, inside(0.1) + 0.007)), Vector((-0.085, -0.335, 0.203))
        p.append(T(name + '_SudipShaft', [h0, h0.lerp(h1, 0.55)], 0.0055, '#b9c1c7'))
        p.append(dio.limb(name + '_SudipGrip', h0.lerp(h1, 0.5), h1, 0.009, 0.011, DARKWOOD, verts=14))
    return done(p, name, loc, rot)


def pot(name, loc=(0, 0, 0), rot=0.0, r=0.13, h=0.15, color=STEEL):
    """A stainless cooking pot (periuk) with a domed lid and knob and two black side handles."""
    p = [L(name + '_Body', dio.shell([(0, 0), (r - 0.012, 0), (r - 0.002, 0.006), (r, 0.02), (r, h)], 0.004), color)]
    p.append(dio.torus(name + '_Lip', r + 0.002, 0.004, (0, 0, h), color, rot=(0, 0, 0), segs=(40, 8)))
    p.append(L(name + '_Lid', [(0, h + 0.004), (r + 0.006, h + 0.004), (r + 0.006, h + 0.009), (r * 0.7, h + 0.028),
                               (r * 0.35, h + 0.038), (0, h + 0.04)], color))
    p.append(L(name + '_Knob', [(0, 0), (0.012, 0), (0.012, 0.012), (0.024, 0.016), (0.026, 0.024), (0.018, 0.03), (0, 0.03)],
               BLACK, loc=(0, 0, h + 0.038), segs=20))
    for s in (-1, 1):
        p.append(T(name + f'_Handle{s}', dio.rounded([(-0.045, s * (r - 0.002), h - 0.03), (-0.045, s * (r + 0.04), h - 0.02),
                                                     (0.045, s * (r + 0.04), h - 0.02), (0.045, s * (r - 0.002), h - 0.03)],
                                                    0.02), 0.009, BLACK))
    return done(p, name, loc, rot)


def kettle(name, loc=(0, 0, 0), rot=0.0, color='#e8c35a'):
    """An enamel kettle (cerek): a round belly, a lid with a knob, a tapered spout and a wire handle with a black
    grip arching over the lid."""
    p = [L(name + '_Body', [(0, 0), (0.085, 0), (0.1, 0.008), (0.11, 0.035), (0.11, 0.075), (0.1, 0.11), (0.08, 0.14),
                            (0.055, 0.156), (0.05, 0.16), (0, 0.16)], color)]
    p.append(L(name + '_Lid', [(0, 0.16), (0.056, 0.16), (0.058, 0.165), (0.045, 0.177), (0.02, 0.182), (0, 0.182)],
               color))
    p.append(dio.ball(name + '_Knob', 0.014, (0, 0, 0.19), BLACK, segs=16))
    spout = [Vector((0.095, 0, 0.045)), Vector((0.145, 0, 0.075)), Vector((0.175, 0, 0.115)), Vector((0.195, 0, 0.15))]
    for k in range(3):
        p.append(dio.limb(name + f'_Spout{k}', spout[k], spout[k + 1], 0.024 - k * 0.005, 0.019 - k * 0.005, color,
                          verts=20))
        if k:
            p.append(dio.ball(name + f'_SpoutJ{k}', 0.0192 - (k - 1) * 0.005, tuple(spout[k]), color, segs=16))
    p.append(T(name + '_Wire', [(-0.075, 0, 0.13), (-0.075, 0, 0.21), (-0.03, 0, 0.255), (0.03, 0, 0.255),
                                (0.075, 0, 0.21), (0.075, 0, 0.13)], 0.005, '#8d969c', smooth=True))
    p.append(C(name + '_Grip', 0.012, 0.075, (0, 0, 0.252), BLACK, verts=16, rot=(0, math.pi / 2, 0), bevel=0.004))
    return done(p, name, loc, rot)


def rice_cooker(name, loc=(0, 0, 0), rot=0.0, color='#f4f1ea', accent='#e98f7a'):
    """An electric rice cooker (periuk nasi elektrik): a round white body on little feet, a domed lid with a
    carrying handle, a front control panel with a switch and two lights, and a coloured band."""
    p = [L(name + '_Body', [(0, 0.012), (0.14, 0.012), (0.158, 0.025), (0.165, 0.06), (0.165, 0.185), (0.158, 0.2),
                            (0, 0.2)], color)]
    p.append(L(name + '_Lid', [(0, 0.2), (0.16, 0.2), (0.162, 0.212), (0.14, 0.24), (0.09, 0.262), (0, 0.27)], color))
    p.append(dio.torus(name + '_Band', 0.166, 0.006, (0, 0, 0.182), accent, rot=(0, 0, 0), segs=(48, 8)))
    p.append(L(name + '_Vent', [(0, 0), (0.022, 0), (0.022, 0.012), (0, 0.014)], '#c9ced2', loc=(0.05, 0.03, 0.258), segs=16))
    p.append(T(name + '_Carry', dio.rounded([(-0.1, 0, 0.235), (-0.1, 0, 0.3), (0.1, 0, 0.3), (0.1, 0, 0.235)], 0.05), 0.01,
               '#3a3d42'))
    p.append(H(name + '_Panel', (-0.07, 0.07, 0.02), (-0.07, 0.07, 0.02), 0.06, 0.15, accent, yc=-0.158, bevel=0.012,
               soft=True))
    p.append(H(name + '_Switch', (-0.018, 0.018, 0.015), (-0.018, 0.018, 0.015), 0.07, 0.1, '#3a3d42', yc=-0.18,
               bevel=0.006))
    for k, (x, c) in enumerate(((-0.04, '#ffb347'), (0.04, '#7fd98a'))):
        p.append(dio.ball(name + f'_Light{k}', 0.008, (x, -0.178, 0.125), c, segs=12, mat='DIO_Glow'))
    for k in range(3):
        a = k / 3 * math.tau + 0.5
        p.append(C(name + f'_Foot{k}', 0.018, 0.014, (math.cos(a) * 0.11, math.sin(a) * 0.11, 0.007), '#3a3d42', verts=14,
                   bevel=0))
    return done(p, name, loc, rot)


def airpot(name, loc=(0, 0, 0), rot=0.0, color='#7fae9e'):
    """A thermos air pot (termos): a tall body on a turning base, a lid with a pump button, a spout at the front and
    a folding handle on top."""
    p = [L(name + '_Base', [(0, 0), (0.11, 0), (0.112, 0.012), (0.1, 0.022), (0, 0.022)], '#3a3d42')]
    p.append(L(name + '_Body', [(0, 0.022), (0.1, 0.022), (0.104, 0.035), (0.104, 0.29), (0.096, 0.31), (0, 0.31)], color))
    p.append(L(name + '_Lid', [(0, 0.31), (0.097, 0.31), (0.1, 0.33), (0.085, 0.355), (0.04, 0.362), (0, 0.362)],
               '#f4f1ea'))
    p.append(L(name + '_Pump', [(0, 0), (0.032, 0), (0.032, 0.012), (0.026, 0.02), (0, 0.02)], '#e8c35a', loc=(0, 0.02, 0.36),
               segs=20))
    p.append(H(name + '_Spout', (-0.025, 0.025, 0.03), (-0.02, 0.02, 0.025), 0.3, 0.335, '#f4f1ea', yc=-0.105, bevel=0.01,
               soft=True))
    p.append(T(name + '_Handle', dio.rounded([(-0.09, 0.02, 0.34), (-0.09, 0.02, 0.4), (0.09, 0.02, 0.4), (0.09, 0.02, 0.34)],
                                            0.05), 0.009, '#3a3d42'))
    p.append(dio.torus(name + '_Ring', 0.105, 0.005, (0, 0, 0.18), '#f4f1ea', rot=(0, 0, 0), segs=(40, 8)))
    return done(p, name, loc, rot)


# ---------------------------------------------------------------- tableware
def plate(name, loc=(0, 0, 0), rot=0.0, r=0.12, color='#f7f4ec', tilt=None):
    """A china plate with a shallow well, a sloping rim and a foot ring. tilt=(rx, ry, rz) stands it up."""
    o = L(name, dio.shell([(0, 0.004), (0.5 * r, 0.004), (0.55 * r, 0), (0.62 * r, 0), (0.66 * r, 0.006), (0.86 * r, 0.014),
                           (r, 0.02)], 0.0035), color, segs=36)
    o.location = loc
    if tilt:
        o.rotation_euler = tilt
    else:
        o.rotation_euler = (0, 0, rot)
    return o


def bowl(name, loc=(0, 0, 0), rot=0.0, r=0.075, color='#f7f4ec'):
    o = L(name, dio.shell([(0, 0), (0.035, 0), (0.04, 0.003), (0.058, 0.016), (0.07, 0.034), (r, 0.05)], 0.003), color,
          segs=32)
    o.location = loc
    return o


def mug(name, loc=(0, 0, 0), rot=0.0, color='#7fae9e', tea=None):
    """A mug with a loop handle; tea='#b5835a' fills it (teh tarik)."""
    p = [L(name + '_Body', dio.shell([(0, 0), (0.038, 0), (0.042, 0.005), (0.043, 0.095)], 0.004), color, segs=32)]
    p.append(T(name + '_Handle', [(0.04, 0, 0.078), (0.068, 0, 0.074), (0.074, 0, 0.05), (0.066, 0, 0.026), (0.04, 0, 0.022)],
               0.007, color, smooth=True))
    if tea:
        p.append(L(name + '_Tea', [(0, 0.004), (0.0385, 0.004), (0.0385, 0.075), (0, 0.075)], tea, segs=24))
    return done(p, name, loc, rot)


def glass(name, loc=(0, 0, 0), rot=0.0, drink='#c98d5b'):
    """A ribbed drinking glass with a drink in it."""
    p = [L(name + '_Glass', dio.shell([(0, 0), (0.03, 0), (0.033, 0.006), (0.038, 0.12)], 0.0025), '#dbe9ee', segs=24)]
    p.append(L(name + '_Drink', [(0, 0.004), (0.0315, 0.004), (0.035, 0.09), (0, 0.09)], drink, segs=24))
    return done(p, name, loc, rot)


def jar(name, loc=(0, 0, 0), rot=0.0, r=0.05, h=0.14, fill='#d9a35b', lid='#d0543c'):
    """A shouldered storage jar showing its contents (sugar, beans, spices), with a screw lid."""
    p = [L(name + '_Body', [(0, 0), (r - 0.006, 0), (r, 0.006), (r, h * 0.82), (r * 0.86, h * 0.93), (r * 0.8, h * 0.96),
                            (r * 0.8, h), (0, h)], fill, segs=32)]
    p.append(L(name + '_Lid', [(0, h - 0.004), (r * 0.84, h - 0.004), (r * 0.86, h + 0.022), (r * 0.82, h + 0.028),
                               (0, h + 0.028)], lid, segs=32))
    return done(p, name, loc, rot)


def bottle(name, loc=(0, 0, 0), rot=0.0, color='#3b2416', cap='#d0402f', label='#e8c35a', h=0.24, r=0.036):
    """A sauce or oil bottle (kicap, minyak masak) with shoulders, a neck, a cap and a paper label."""
    p = [L(name + '_Body', [(0, 0), (r - 0.004, 0), (r, 0.006), (r, h * 0.6), (r * 0.8, h * 0.72), (r * 0.4, h * 0.83),
                            (r * 0.36, h * 0.95), (0, h * 0.95)], color, segs=28)]
    p.append(L(name + '_Cap', [(0, h * 0.93), (r * 0.42, h * 0.93), (r * 0.42, h), (0, h)], cap, segs=20))
    p.append(L(name + '_Label', [(r + 0.0003, h * 0.18), (r + 0.0018, h * 0.18), (r + 0.0018, h * 0.45),
                                 (r + 0.0003, h * 0.45)], label, segs=28))
    return done(p, name, loc, rot)


def tudung_saji(name, loc=(0, 0, 0), rot=0.0, color='#d0402f'):
    """A woven food cover (tudung saji): a wide dome with coloured woven bands and a loop on top."""
    hgt, R = 0.24, 0.3
    outer = [(0, hgt), (0.08, hgt * 0.98), (0.16, hgt * 0.9), (0.22, hgt * 0.76), (0.265, hgt * 0.56), (0.29, hgt * 0.34),
             (0.3, hgt * 0.12), (R, 0.0)]
    p = [L(name + '_Dome', dio.shell(outer, -0.006), color, segs=48)]
    for k, (z, c) in enumerate(((0.035, '#e8c35a'), (0.09, '#2f8a57'), (0.15, '#e8c35a'), (0.2, '#2f62b8'))):
        rr = None
        for (a, za), (b, zb) in zip(outer[::-1], outer[::-1][1:]):
            if za <= z <= zb or zb <= z <= za:
                rr = a + (b - a) * (z - za) / ((zb - za) or 1)
        p.append(dio.torus(name + f'_Band{k}', rr + 0.002, 0.006, (0, 0, z), c, rot=(0, 0, 0), segs=(56, 8)))
    p.append(dio.torus(name + '_Loop', 0.03, 0.008, (0, 0, hgt + 0.025), '#e8c35a', rot=(math.pi / 2, 0, 0), segs=(24, 8)))
    return done(p, name, loc, rot)


# ---------------------------------------------------------------- appliances
def gas_stove(name, loc=(0, 0, 0), rot=0.0):
    """A two-burner table-top gas stove: a steel body, a black glass top, two brass burners with caps, cast pan
    supports and two knobs on the front. 0.72 x 0.42 m."""
    p = [H(name + '_Body', (-0.36, 0.36, 0.21), (-0.36, 0.36, 0.21), 0.012, 0.09, STEEL, bevel=0.015, soft=True)]
    p.append(H(name + '_Top', (-0.355, 0.355, 0.205), (-0.355, 0.355, 0.205), 0.085, 0.098, '#1c1f22', bevel=0.008))
    p.append(H(name + '_Front', (-0.33, 0.33, 0.006), (-0.33, 0.33, 0.006), 0.022, 0.078, '#55595e', yc=-0.209, bevel=0.004))
    for k, x in enumerate((-0.175, 0.175)):
        p.append(L(name + f'_Burner{k}', [(0, 0), (0.075, 0), (0.07, 0.016), (0.05, 0.022), (0, 0.022)], '#b08d57',
                   loc=(x, 0.01, 0.097), segs=36))
        p.append(L(name + f'_Cap{k}', [(0, 0), (0.042, 0), (0.044, 0.008), (0.036, 0.014), (0, 0.016)], '#1c1f22',
                   loc=(x, 0.01, 0.118), segs=32))
        p.append(dio.torus(name + f'_Ring{k}', 0.115, 0.006, (x, 0.01, 0.104), '#1c1f22', rot=(0, 0, 0), segs=(40, 8)))
        for j in range(5):
            a = j / 5 * math.tau + 0.3
            ca, sa = math.cos(a), math.sin(a)
            p.append(T(name + f'_Arm{k}_{j}', [(x + ca * 0.118, 0.01 + sa * 0.118, 0.1), (x + ca * 0.118, 0.01 + sa * 0.118, 0.142),
                                               (x + ca * 0.065, 0.01 + sa * 0.065, 0.148)], 0.0065, '#1c1f22'))
        p.append(L(name + f'_Knob{k}', [(0, 0), (0.026, 0), (0.026, 0.012), (0.02, 0.026), (0, 0.026)], BLACK,
                   loc=(x, -0.212, 0.05), rot=(math.pi / 2, 0, 0), segs=24))
        p.append(B(name + f'_KnobFin{k}', (0.008, 0.02, 0.04), (x, -0.226, 0.05), '#3a3d42', bevel=0.003))
    for x in (-0.32, 0.32):
        for y in (-0.17, 0.17):
            p.append(C(name + f'_Foot{x}{y}', 0.02, 0.014, (x, y, 0.007), BLACK, verts=12, bevel=0))
    return done(p, name, loc, rot)


def gas_tank(name, loc=(0, 0, 0), rot=0.0, color='#d0543c'):
    """A 14 kg LPG cylinder (tong gas): a foot ring, a rounded body with a seam, a guard collar with a carry slot,
    a brass valve and a regulator. 0.62 m tall."""
    p = [L(name + '_Foot', [(0.118, 0), (0.135, 0), (0.135, 0.075), (0.118, 0.075)], color, segs=40)]
    p.append(L(name + '_Body', [(0, 0.05), (0.11, 0.05), (0.145, 0.075), (0.155, 0.11), (0.155, 0.42), (0.145, 0.47),
                                (0.11, 0.515), (0.05, 0.535), (0, 0.54)], color, segs=48))
    p.append(dio.torus(name + '_Seam', 0.156, 0.004, (0, 0, 0.28), '#b8462f', rot=(0, 0, 0), segs=(48, 6)))
    collar = L(name + '_Collar', [(0.082, 0.52), (0.094, 0.52), (0.094, 0.625), (0.082, 0.625)], color, segs=40)
    dio.cut(collar, dio.cutter_box((0.08, 0.3, 0.05), (0, 0, 0.6)))
    p.append(collar)
    p.append(L(name + '_Valve', [(0, 0), (0.025, 0), (0.025, 0.03), (0.016, 0.04), (0.016, 0.07), (0, 0.07)], '#c9a14a',
               loc=(0, 0, 0.535), segs=20))
    p.append(H(name + '_Regulator', (-0.04, 0.04, 0.035), (-0.035, 0.035, 0.03), 0.585, 0.63, '#e3e6e9', bevel=0.012,
               soft=True))
    return done(p, name, loc, rot)


def tap(name, loc=(0, 0, 0), rot=0.0):
    """A chrome kitchen tap: a round base, an upright pipe bending forward into a spout, and a lever."""
    p = [L(name + '_Base', [(0, 0), (0.03, 0), (0.03, 0.012), (0.018, 0.028), (0, 0.028)], CHROME, segs=24)]
    p.append(T(name + '_Spout', [(0, 0, 0.02), (0, 0, 0.22), (0, -0.04, 0.29), (0, -0.12, 0.3), (0, -0.19, 0.24),
                                 (0, -0.2, 0.215)], 0.012, CHROME, smooth=True))
    p.append(T(name + '_Lever', [(0, 0, 0.17), (0.07, 0.01, 0.2)], 0.006, CHROME))
    p.append(dio.ball(name + '_LeverEnd', 0.011, (0.07, 0.01, 0.2), CHROME, segs=12))
    return done(p, name, loc, rot)


def fridge(name, loc=(0, 0, 0), rot=0.0, color='#e3ebef', w=0.72, d=0.68, h=1.72):
    """A two-door fridge: a moulded cabinet, a freezer door and a fridge door with a gap between, tall handles on
    stand-offs, a dark grille at the foot, magnets and a note on the door."""
    hw, hd = w / 2, d / 2
    p = [H(name + '_Cab', (-hw, hw, hd), (-hw, hw, hd), 0.03, h, color, bevel=0.03, segments=3)]
    for k, (z0, z1) in enumerate(((0.1, 1.17), (1.19, h - 0.02))):
        p.append(H(name + f'_Door{k}', (-hw + 0.005, hw - 0.005, 0.03), (-hw + 0.005, hw - 0.005, 0.03), z0, z1, color,
                   yc=-hd - 0.02, bevel=0.02, segments=3))
        zh0, zh1 = (z1 - 0.45, z1 - 0.08) if k == 0 else (z0 + 0.06, z0 + 0.32)
        hx = hw - 0.07
        p.append(T(name + f'_Handle{k}', [(hx, -hd - 0.035, zh0), (hx, -hd - 0.075, zh0 + 0.02), (hx, -hd - 0.075, zh1 - 0.02),
                                          (hx, -hd - 0.035, zh1)], 0.012, '#c4ccd1', smooth=True))
    p.append(H(name + '_Grille', (-hw + 0.04, hw - 0.04, 0.01), (-hw + 0.04, hw - 0.04, 0.01), 0.03, 0.095, '#55595e',
               yc=-hd + 0.0, bevel=0.005))
    for k in range(6):
        p.append(B(name + f'_Slot{k}', (w - 0.14, 0.012, 0.005), (0, -hd - 0.0125, 0.042 + k * 0.009), '#3a3d42', bevel=0))
    for k, (x, z, c) in enumerate(((-0.18, 1.0, '#e8c35a'), (0.02, 0.86, '#d0543c'), (-0.1, 0.72, '#7fae9e'),
                                   (0.12, 1.42, '#e98f7a'), (-0.2, 1.5, '#2f62b8'))):
        p.append(H(name + f'_Magnet{k}', (x - 0.03, x + 0.03, 0.006), (x - 0.03, x + 0.03, 0.006), z - 0.03, z + 0.03, c,
                   yc=-hd - 0.056, bevel=0.004, soft=True))
    p.append(B(name + '_Note', (0.16, 0.003, 0.21), (-0.05, -hd - 0.0515, 0.86), '#f7f4ec', bevel=0))
    p.append(B(name + '_Note2', (0.12, 0.003, 0.15), (-0.18, -hd - 0.0515, 1.45), '#fff3b0', bevel=0))
    for x in (-hw + 0.06, hw - 0.06):
        p.append(C(name + f'_Foot{x}', 0.025, 0.03, (x, -hd + 0.08, 0.015), BLACK, verts=12, bevel=0))
        p.append(C(name + f'_FootB{x}', 0.025, 0.03, (x, hd - 0.08, 0.015), BLACK, verts=12, bevel=0))
    return done(p, name, loc, rot)


def microwave(name, loc=(0, 0, 0), rot=0.0, color='#f4f1ea'):
    """A microwave oven: a moulded case, a door with a dark window and a handle, a control panel with a dial and
    buttons, little feet. 0.48 x 0.36 x 0.28 m."""
    p = [H(name + '_Case', (-0.24, 0.24, 0.18), (-0.24, 0.24, 0.18), 0.012, 0.28, color, bevel=0.02, soft=True)]
    p.append(H(name + '_Door', (-0.235, 0.11, 0.008), (-0.235, 0.11, 0.008), 0.03, 0.265, color, yc=-0.185, bevel=0.01))
    p.append(H(name + '_Window', (-0.2, 0.06, 0.006), (-0.2, 0.06, 0.006), 0.07, 0.225, '#26323a', yc=-0.19, bevel=0.012))
    p.append(T(name + '_DoorHandle', [(0.085, -0.195, 0.06), (0.095, -0.215, 0.07), (0.095, -0.215, 0.225), (0.085, -0.195, 0.235)],
               0.008, '#c4ccd1', smooth=True))
    p.append(H(name + '_Panel', (0.12, 0.235, 0.006), (0.12, 0.235, 0.006), 0.03, 0.265, '#3a3d42', yc=-0.183, bevel=0.006))
    p.append(H(name + '_Display', (0.14, 0.215, 0.004), (0.14, 0.215, 0.004), 0.215, 0.245, '#7fd98a', yc=-0.19,
               mat='DIO_Glow', bevel=0.002))
    for k in range(3):
        for j in range(2):
            p.append(H(name + f'_Btn{k}{j}', (0.145 + j * 0.04, 0.17 + j * 0.04, 0.004), (0.145 + j * 0.04, 0.17 + j * 0.04, 0.004),
                       0.15 + k * 0.025, 0.165 + k * 0.025, '#c9ced2', yc=-0.19, bevel=0.002))
    p.append(L(name + '_Dial', [(0, 0), (0.025, 0), (0.025, 0.015), (0, 0.018)], '#c9ced2', loc=(0.177, -0.188, 0.08),
               rot=(math.pi / 2, 0, 0), segs=24))
    for x in (-0.2, 0.2):
        for y in (-0.14, 0.14):
            p.append(C(name + f'_Foot{x}{y}', 0.015, 0.012, (x, y, 0.006), BLACK, verts=12, bevel=0))
    return done(p, name, loc, rot)


def ceiling_fan(name, loc=(0, 0, 0), rot=0.0, drop=0.42):
    """A ceiling fan hanging from loc (the ceiling; built downwards). Two objects (10 Nov 2026), so Unity can turn it:
    the fixed part `name` (canopy and down rod) and the turning part `Spin_<name>` (motor housing, blade irons and
    three tilted blades), whose origin is on the rod's axis. Returns (fixed, turning)."""
    white, metal = '#f4f1ea', '#c9ced2'
    fixed = [L(name + '_Canopy', [(0, 0), (0.07, 0), (0.06, -0.04), (0.02, -0.06), (0, -0.06)], white, segs=32),
             C(name + '_Rod', 0.012, drop, (0, 0, -drop / 2 - 0.04), metal, verts=12, bevel=0),
             L(name + '_RodCollar', [(0, 0), (0.022, 0), (0.022, -0.03), (0, -0.03)], metal, loc=(0, 0, -drop - 0.012), segs=20)]
    z = -drop - 0.04
    p = [L(name + '_Motor', [(0, z + 0.02), (0.06, z + 0.02), (0.13, z - 0.01), (0.14, z - 0.05), (0.12, z - 0.09),
                             (0.05, z - 0.11), (0, z - 0.115)], white, segs=40),
         dio.torus(name + '_MotorBand', 0.139, 0.006, (0, 0, z - 0.05), '#d9c58a', rot=(0, 0, 0), segs=(40, 6)),
         L(name + '_Cap', [(0, z - 0.11), (0.045, z - 0.11), (0.04, z - 0.128), (0, z - 0.134)], '#d9c58a', segs=24)]
    for k in range(3):
        a = k / 3 * math.tau
        ca, sa = math.cos(a), math.sin(a)
        # the blade iron: a flat bracket from the motor out under the blade's root
        iron = H(name + f'_Iron{k}', (0.1, 0.27, 0.022), (0.1, 0.27, 0.03), -0.012, -0.004, metal, bevel=0.003)
        iron.rotation_euler = (math.radians(10), 0, a)
        iron.location = (0, 0, z - 0.062)
        p.append(iron)
        blade = H(name + f'_Blade{k}', (0.19, 0.64, 0.05), (0.19, 0.64, 0.068), -0.004, 0.004, white, bevel=0.004)
        blade.rotation_euler = (math.radians(10), 0, a)
        blade.location = (0, 0, z - 0.062)
        p.append(blade)
        for d in (0.215, 0.25):
            p.append(ball(name + f'_Screw{k}_{d}', 0.005, (ca * d, sa * d, z - 0.058), '#8d949b', segs=8))
    return done(fixed, name, loc, rot), dio.assemble(p, 'Spin_' + name, loc, rot)


def tube_light(name, loc=(0, 0, 0), rot=0.0, length=1.22):
    """A fluorescent tube light on a white batten fitting, mounted under loc (a ceiling at z = 0)."""
    p = [H(name + '_Batten', (-length / 2 - 0.03, length / 2 + 0.03, 0.035), (-length / 2 - 0.03, length / 2 + 0.03, 0.03),
           -0.04, 0, '#ecebe6', bevel=0.01, soft=True)]
    for s in (-1, 1):
        p.append(H(name + f'_Holder{s}', (-0.02, 0.02, 0.022), (-0.02, 0.02, 0.022), -0.075, -0.035, '#ecebe6',
                   bevel=0.006))
        p[-1].location.x = s * (length / 2 + 0.005)
    p.append(C(name + '_Tube', 0.014, length, (0, 0, -0.06), '#fffbea', verts=16, rot=(0, math.pi / 2, 0), bevel=0,
               mat='DIO_Glow'))
    return done(p, name, loc, rot)


def wall_clock(name, loc=(0, 0, 0), rot=0.0, color='#d0543c'):
    """A round wall clock, its back on the wall at loc, facing -y: a moulded frame, a white face, twelve hour marks
    (longer at 12, 3, 6, 9), hour, minute and second hands, a centre cap. Built face-up, then stood on the wall."""
    R = 0.15
    p = [L(name + '_Frame', [(0, 0), (R + 0.012, 0), (R + 0.016, 0.022), (R + 0.006, 0.036), (R - 0.004, 0.034),
                             (R - 0.006, 0.028), (0, 0.028)], color, segs=56)]
    p.append(L(name + '_Face', [(0, 0.028), (R - 0.0065, 0.028), (R - 0.0065, 0.031), (0, 0.031)], '#fbf8f0', segs=56))
    for k in range(12):
        a = k / 12 * math.tau
        big = k % 3 == 0
        mk = B(name + f'_Mark{k}', (0.009 if big else 0.005, 0.03 if big else 0.016, 0.002),
               (math.sin(a) * (R - 0.03), math.cos(a) * (R - 0.03), 0.032), '#2b2d30', bevel=0)
        mk.rotation_euler = (0, 0, -a)
        p.append(mk)
    for nm, ln, w, ang, z, c in (('HandH', 0.07, 0.009, -60, 0.0335, '#2b2d30'), ('HandM', 0.11, 0.006, 60, 0.0355, '#2b2d30'),
                                 ('HandS', 0.12, 0.0025, 160, 0.0375, '#d0402f')):
        a = math.radians(ang)
        hd = B(name + '_' + nm, (w, ln, 0.0015), (math.sin(a) * ln * 0.4, math.cos(a) * ln * 0.4, z), c, bevel=0)
        hd.rotation_euler = (0, 0, -a)
        p.append(hd)
    p.append(L(name + '_Cap', [(0, 0.031), (0.009, 0.031), (0.008, 0.039), (0, 0.04)], '#2b2d30', segs=16))
    o = dio.assemble(p, name, loc)
    o.rotation_euler = (math.pi / 2, 0, rot)
    return o


# ---------------------------------------------------------------- produce and small things
def orange(name, loc, r=0.038):
    p = [dio.ball(name + '_Fruit', r, (0, 0, r), '#f08a3d', segs=20)]
    p.append(C(name + '_Stem', 0.004, 0.008, (0, 0, 2 * r + 0.002), '#5a7a3a', verts=6, bevel=0))
    return done(p, name, loc, 0)


def onion(name, loc, r=0.035, color='#9b4f73'):
    p = [L(name + '_Bulb', [(0, 0), (r * 0.4, 0.002), (r * 0.9, r * 0.5), (r, r * 0.9), (r * 0.75, r * 1.45), (r * 0.25, r * 1.85),
                            (0.003, r * 2.1), (0, r * 2.1)], color, segs=20)]
    return done(p, name, loc, 0)


def chilli(name, loc, rot=0.0, color='#d0402f'):
    pts = [Vector((0, 0, 0.008)), Vector((0.03, 0.004, 0.009)), Vector((0.06, 0.01, 0.007)), Vector((0.08, 0.02, 0.004))]
    p = []
    for k in range(3):
        p.append(dio.limb(name + f'_P{k}', pts[k], pts[k + 1], 0.008 - k * 0.0022, 0.0058 - k * 0.0022, color, verts=10))
    p.append(dio.limb(name + '_Stem', pts[0], pts[0] + Vector((-0.015, -0.002, 0.004)), 0.003, 0.002, '#4f7a2f', verts=6))
    return done(p, name, loc, rot)


def banana_bunch(name, loc, rot=0.0):
    p = [C(name + '_Crown', 0.012, 0.03, (0, 0, 0.03), '#6b5a2f', verts=10, bevel=0, rot=(0, math.radians(60), 0))]
    for k in range(4):
        a = (k - 1.5) * 0.5
        pts = [(0, 0, 0.03), (0.06, math.sin(a) * 0.06, 0.022 + abs(a) * 0.01), (0.13, math.sin(a) * 0.11, 0.028),
               (0.17, math.sin(a) * 0.13, 0.055)]
        p.append(T(name + f'_B{k}', pts, 0.016, '#f2d24c', smooth=True, sides=12))
        p.append(dio.ball(name + f'_Tip{k}', 0.008, pts[-1], '#5a4a2a', segs=10))
    return done(p, name, loc, rot)


def ladle(name, loc, rot=0.0, color=STEEL):
    """A ladle (senduk) hanging from a hook: a long handle with a hole loop at the top and a round bowl below."""
    p = [T(name + '_Handle', [(0, 0, -0.012), (0, 0, -0.287)], 0.0055, color)]
    p.append(dio.torus(name + '_Hole', 0.011, 0.004, (0, 0, -0.005), color, rot=(math.pi / 2, 0, 0), segs=(16, 6)))
    # the bowl hangs below with its opening turned to the front, its rim meeting the end of the handle
    p.append(L(name + '_Bowl', dio.shell([(0, 0), (0.025, 0.003), (0.042, 0.018), (0.046, 0.034)], 0.0025), color,
               loc=(0, 0.016, -0.34), rot=(math.radians(70), 0, 0), segs=24))
    return done(p, name, loc, rot)


def spatula(name, loc, rot=0.0, color=WOOD):
    """A wok turner (sudip) hanging from a hook: a handle with a loop and a flat, slightly bent blade."""
    p = [T(name + '_Handle', [(0, 0, -0.012), (0, 0, -0.26)], 0.006, color)]
    p.append(dio.torus(name + '_Hole', 0.011, 0.004, (0, 0, -0.005), color, rot=(math.pi / 2, 0, 0), segs=(16, 6)))
    p.append(H(name + '_Blade', (-0.045, 0.045, 0.004), (-0.035, 0.035, 0.004), -0.36, -0.26, '#b9c1c7', bevel=0.003))
    return done(p, name, loc, rot)


def chopping_board(name, loc, rot=0.0):
    """A round tamarind-wood chopping board (landas), a slice of a log with its bark, and a cleaver on it."""
    p = [L(name + '_Wood', [(0, 0), (0.165, 0), (0.17, 0.008), (0.17, 0.042), (0.165, 0.05), (0, 0.05)], '#c99a66', segs=48)]
    p.append(L(name + '_Bark', [(0.168, 0.004), (0.178, 0.006), (0.178, 0.044), (0.168, 0.046)], '#6b4b34', segs=48))
    for k, rr in enumerate((0.05, 0.1, 0.14)):
        p.append(dio.torus(name + f'_Grain{k}', rr, 0.0018, (0, 0, 0.05), '#b0834f', rot=(0, 0, 0), segs=(48, 4)))
    p.append(H(name + '_Cleaver', (-0.03, 0.12, 0.045), (-0.03, 0.12, 0.045), 0.05, 0.0535, '#c9ced2', yc=-0.02, bevel=0.002))
    p.append(T(name + '_KnifeHandle', [(-0.03, -0.035, 0.062), (-0.15, -0.045, 0.064)], 0.012, '#3a2a1f'))
    return done(p, name, loc, rot)


def bucket(name, loc=(0, 0, 0), rot=0.0, color='#2f62b8'):
    """A plastic pail (baldi): a tapered body with a rolled rim and a wire handle on two lugs."""
    p = [L(name + '_Body', dio.shell([(0, 0), (0.11, 0), (0.115, 0.01), (0.145, 0.27)], 0.004), color, segs=40)]
    p.append(dio.torus(name + '_Rim', 0.147, 0.007, (0, 0, 0.27), color, rot=(0, 0, 0), segs=(40, 8)))
    for s in (-1, 1):
        p.append(H(name + f'_Lug{s}', (s * 0.142 - 0.012, s * 0.142 + 0.012, 0.015), (s * 0.145 - 0.012, s * 0.145 + 0.012, 0.015),
                   0.2, 0.245, color, bevel=0.006))
    p.append(T(name + '_Handle', [(-0.15, 0, 0.23), (-0.12, 0, 0.32), (0, 0, 0.36), (0.12, 0, 0.32), (0.15, 0, 0.23)], 0.004,
               '#c9ced2', smooth=True))
    return done(p, name, loc, rot)


def stool(name, loc=(0, 0, 0), rot=0.0, color='#d0402f'):
    """A red plastic stool (kerusi plastik): a round seat with a rolled lip and a hand hole, a short apron, four
    splayed legs and a brace ring between them. 0.45 m tall."""
    p = [L(name + '_Seat', [(0, 0.422), (0.152, 0.422), (0.162, 0.433), (0.165, 0.445), (0.158, 0.452), (0, 0.452)], color,
           segs=48)]
    p.append(L(name + '_Apron', [(0.132, 0.36), (0.146, 0.36), (0.157, 0.432), (0.142, 0.432)], color, segs=48))
    for k in range(4):
        a = k / 4 * math.tau + math.pi / 4
        # Embed leg tops solidly inside the seat underside (z=0.435) and tucked neatly inside the apron (r=0.114 + 0.029 = 0.143 <= 0.155)
        top = Vector((math.cos(a) * 0.114, math.sin(a) * 0.114, 0.435))
        foot = Vector((math.cos(a) * 0.188, math.sin(a) * 0.188, 0.0))
        p.append(dio.limb(name + f'_Leg{k}', foot, top, 0.025, 0.029, color, verts=16))
        p.append(L(name + f'_Foot{k}', [(0, 0), (0.027, 0), (0.027, 0.012), (0, 0.012)], '#a8302a', loc=tuple(foot), segs=14))
    # Brace ring radius matched to leg centerline at z=0.13: 0.188 + (0.114 - 0.188)*(0.13/0.435) = 0.166
    p.append(dio.torus(name + '_Brace', 0.165, 0.011, (0, 0, 0.13), color, rot=(0, 0, 0), segs=(48, 10)))
    hole = dio.cutter_cyl(0.03, 0.2, (0, 0, 0.44), verts=24)
    dio.cut(p[0], hole)
    return done(p, name, loc, rot)


def rice_sack(name, loc=(0, 0, 0), rot=0.0):
    """A 10 kg sack of rice (beras): a plump woven bag tied at the top, with a printed band."""
    p = [H(name + '_Bag', (-0.19, 0.19, 0.11), (-0.17, 0.17, 0.09), 0.0, 0.4, '#f1ead8', bevel=0.08, soft=True)]
    p.append(H(name + '_Neck', (-0.06, 0.06, 0.04), (-0.08, 0.08, 0.035), 0.38, 0.47, '#f1ead8', bevel=0.02, soft=True))
    p.append(dio.torus(name + '_Tie', 0.045, 0.008, (0, 0, 0.42), '#d0402f', rot=(0, 0, 0), segs=(24, 6)))
    return done(p, name, loc, rot)


def dish_rack(name, loc=(0, 0, 0), rot=0.0, color='#9fd3c7'):
    """A dish drainer (rak pinggan): a drip tray, a wire frame with combs holding five plates upright, two mugs."""
    p = [H(name + '_Tray', (-0.24, 0.24, 0.15), (-0.25, 0.25, 0.16), 0.0, 0.025, color, bevel=0.012, soft=True)]
    wire = '#e3e6e9'
    for yy in (-0.11, 0.11):
        p.append(T(name + f'_Rail{yy}', [(-0.22, yy, 0.03), (0.22, yy, 0.03)], 0.004, wire))
        p.append(T(name + f'_Top{yy}', [(-0.22, yy, 0.16), (0.02, yy, 0.16)], 0.004, wire))
        for k in range(7):
            x = -0.2 + k * 0.04
            p.append(T(name + f'_Tine{yy}_{k}', [(x, yy, 0.03), (x, yy, 0.16)], 0.003, wire, sides=8))
    for x in (-0.22, 0.22):
        p.append(T(name + f'_End{x}', [(x, -0.11, 0.03), (x, 0.11, 0.03)], 0.004, wire))
    for k in range(5):
        x = -0.18 + k * 0.04
        p.append(plate(name + f'_Plate{k}', (x, 0, 0.033 + 0.1), r=0.1, color=['#f7f4ec', '#bfe0d8'][k % 2],
                       tilt=(0, math.pi / 2, 0)))
        p[-1].location.x -= 0.004
    p.append(mug(name + '_Mug0', (0.1, -0.05, 0.03), color='#e98f7a'))
    p.append(mug(name + '_Mug1', (0.17, 0.06, 0.03), rot=1.2, color='#e8c35a'))
    return done(p, name, loc, rot)


def pot_plant(name, loc=(0, 0, 0), rot=0.0, kind='pandan', pot='#c06a45', size=1.0, seed=1):
    """A potted plant: a clay pot with a rim and soil, and either pandan (long strap leaves arching out of the
    middle) or a leafy herb (small oval leaves on short stems). Returns (pot, leaves); the leaves are Sway_<name>."""
    rnd = random.Random(seed)
    k = size
    p = [L(name + '_Pot', [(0, 0), (0.045 * k, 0), (0.06 * k, 0.1 * k), (0.066 * k, 0.1 * k), (0.066 * k, 0.118 * k),
                           (0.056 * k, 0.118 * k), (0.054 * k, 0.11 * k), (0, 0.11 * k)], pot, segs=28)]
    p.append(L(name + '_Soil', [(0, 0.104 * k), (0.054 * k, 0.104 * k), (0.054 * k, 0.108 * k), (0, 0.112 * k)], '#5a4030',
               segs=24))
    pot_o = done(p, name, loc, rot)
    leaves = []
    top = (loc[0], loc[1], loc[2] + 0.105 * k)
    if kind == 'pandan':
        for j in range(11):
            a = j / 11 * math.tau + rnd.uniform(-0.2, 0.2)
            leaves.append(dio.frond(name + f'_L{j}', (top[0] + math.cos(a) * 0.01 * k, top[1] + math.sin(a) * 0.01 * k, top[2]),
                                    a, length=rnd.uniform(0.22, 0.32) * k, width=0.035 * k, rise=rnd.uniform(0.2, 0.3) * k,
                                    droop=rnd.uniform(0.1, 0.18) * k, color='#3f8a3a' if j % 2 else '#4f9a42', segs=8,
                                    thick=0.004 * k))
    else:
        for j in range(7):
            a = j / 7 * math.tau + rnd.uniform(-0.3, 0.3)
            h = rnd.uniform(0.06, 0.13) * k
            tip = (top[0] + math.cos(a) * 0.04 * k, top[1] + math.sin(a) * 0.04 * k, top[2] + h)
            leaves.append(dio.limb(name + f'_S{j}', top, tip, 0.004 * k, 0.003 * k, '#4f7a2f', verts=6))
            for q in range(3):
                b = a + (q - 1) * 0.9
                leaves.append(dio.frond(name + f'_L{j}_{q}', tip, b, length=0.07 * k, width=0.045 * k, rise=0.03 * k,
                                        droop=0.04 * k, color=['#4f9a52', '#5aa848', '#3f8a3a'][q], segs=5,
                                        thick=0.004 * k))
    crown = dio.join(leaves, 'Sway_' + name, apply=True)
    dio.set_origin(crown, Vector(top))
    return pot_o, crown
