"""Our own movements for the talk with Amy: the ones Mixamo doesn't have, or that have to touch a thing of ours.
    Amy:    BinIt (picks her can up, two steps, left hand lifts the lid, right hand tips the can in, left hand shuts it), Annoyed (looks at the player)
    Player: SlowClap (a slow, sarcastic clap)
retarget_mixamo.py calls use(globals()) and then the functions here. Every movement is a list of keys: (frame, value). Between two keys
the value moves on a smooth curve that goes through all of them, so a hand doesn't stop where it only passes. The arms and legs are
two-bone IK. Figures face +X, y to their left, metres, 30 frames a second."""
import math
from mathutils import Matrix, Vector, Quaternion

def use(g): globals().update({k: g[k] for k in ('BH', 'BT', 'ORDER', 'PARENT', 'MAP', 'ik', 'turn_to', 'smooth', 'WHO')}); globals()['LISTEN_POSE'] = lambda: g['listen']()[g['LEAD']]

# ---- curves ----
def curve(keys, f, rest=()):
    """The value at frame f. A key's value may be a number or a Vector; the frames in rest are full stops, and so are a turning point, the first and the last key."""
    if f <= keys[0][0]: return keys[0][1]
    if f >= keys[-1][0]: return keys[-1][1]
    i = max(k for k in range(len(keys)) if keys[k][0] <= f); a, b = keys[i], keys[i + 1]; h = b[0] - a[0]; u = (f - a[0]) / h
    def slope(j):
        if j in (0, len(keys) - 1) or keys[j][0] in rest: return a[1] * 0
        (t0, v0), (t1, v1), (t2, v2) = keys[j - 1:j + 2]; s0, s1 = (v1 - v0) * (1 / (t1 - t0)), (v2 - v1) * (1 / (t2 - t1))
        one = lambda p, q: 0.0 if p * q <= 0 else 2 * p * q / (p + q)      # never past a key's value (monotone)
        return one(s0, s1) if not isinstance(s0, Vector) else Vector([one(p, q) for p, q in zip(s0, s1)])
    return a[1] * (2 * u ** 3 - 3 * u * u + 1) + slope(i) * (h * (u ** 3 - 2 * u * u + u)) + b[1] * (3 * u * u - 2 * u ** 3) + slope(i + 1) * (h * (u ** 3 - u * u))
def pulse(f, at, up, down): return smooth((f - at + up) / up) * smooth((at + down - f) / down)
R = lambda axis, deg: Matrix.Rotation(math.radians(deg), 3, axis)

# ---- a figure from its channels ----
def hand_rest(n):
    """A hand at rest: along the hand, towards the thumb, out of the palm."""
    d = (BT['Hand' + n] - BH['Hand' + n]).normalized(); f = Vector((1, 0, 0)); f = (f - d * f.dot(d)).normalized(); p = f.cross(d); return d, f, p if (p.y > 0) == (n == 'R') else -p
def hand_turn(n, d, f):
    """The turn that points the hand along d with the thumb towards f."""
    d = Vector(d).normalized(); f = Vector(f); f = (f - d * f.dot(d)).normalized(); p = f.cross(d) if n == 'R' else d.cross(f); d0, f0, p0 = hand_rest(n)
    if (f0.cross(d0) if n == 'R' else d0.cross(f0)).dot(p0) < 0: p = -p
    return Matrix((d, f, p)).transposed() @ Matrix((d0, f0, p0))
TOE, HEEL = Vector((.178, 0, -.085)), Vector((-.045, 0, -.085))             # from the ankle: the shoe is stiff, so it tips about its toe when the heel lifts, and about its heel when the toe does
def stand(hips, turn, spine, chest, neck, head, feet, shrug=(0, 0), knees=(0, 0)):
    """The body and legs. turn, spine, chest, neck, head: degrees (forward, to her left, over to her right), each on top of the one below.
    feet: for R and L (x, y of the ankle when flat, how high, degrees out, heel up in degrees)."""
    t = lambda v: R('Z', v[1]) @ R('Y', v[0]) @ R('X', v[2]); D, P = {}, {}; P['Hips'] = Vector(hips); D['Hips'] = t(turn)
    legs = {}
    for n, (x, y, z, out, heel) in zip('RL', feet):
        yaw = R('Z', out); D['Foot' + n] = yaw @ R('Y', heel); legs[n] = Vector((x, y, BH['Foot' + n].z + z)) + yaw @ (TOE if heel > 0 else HEEL) - D['Foot' + n] @ (TOE if heel > 0 else HEEL)
    la, lb = (BH['ShinL'] - BH['ThighL']).length, (BH['FootL'] - BH['ShinL']).length
    far = max((P['Hips'] + D['Hips'] @ (BH['Thigh' + n] - BH['Hips']) - legs[n]).length - la - lb for n in 'RL'); P['Hips'].z -= max(0, far + .003)
    for n, v in (('Spine', spine), ('Chest', chest), ('Neck', neck), ('Head', head)): D[n] = D[PARENT[n]] @ t(v); P[n] = P[PARENT[n]] + D[PARENT[n]] @ (BH[n] - BH[PARENT[n]])
    for n, s, up, kn in zip('RL', (-1, 1), shrug, knees):
        c, u, h, k, a = 'Clav' + n, 'Up' + n, 'Thigh' + n, 'Shin' + n, 'Foot' + n; D[c] = D['Chest'] @ R('X', s * up); P[c] = P['Chest'] + D['Chest'] @ (BH[c] - BH['Chest']); P[u] = P[c] + D[c] @ (BH[u] - BH[c]); D[u] = D[c]
        P[h] = P['Hips'] + D['Hips'] @ (BH[h] - BH['Hips']); fwd = R('Z', math.degrees(math.atan2(D[a][1][0], D[a][0][0]))) @ Vector((1, 0, 0)); D[h] = D[k] = D['Hips']
        knee, end = ik(P[h], legs[n], la, lb, fwd + Vector((0, s * kn, 0))); D[h] = turn_to(D[h], h, knee - P[h]); D[k] = turn_to(D[k], k, end - knee); P[k], P[a] = knee, end
    return D, P
def arm(D, P, n, wrist, turn, elbow):
    """Puts a hand at wrist with that turn; the elbow goes towards elbow (a direction)."""
    u, l, h = 'Up' + n, 'Low' + n, 'Hand' + n; el, end = ik(P[u], wrist, (BH[l] - BH[u]).length, (BH[h] - BH[l]).length, elbow); D[u] = D['Clav' + n]; D[u] = turn_to(D[u], u, el - P[u]); D[l] = turn_to(D[u], l, end - el); P[l], P[h] = el, end; D[h] = turn
    return (end - wrist).length
def hang(n, fwd=0.0, out=.30, bend=.24, inn=.10):
    """A loose arm, as a place for the wrist from the shoulder and a turn, both in the chest's directions."""
    s = 1 if n == 'L' else -1; la, lb = (BH['Low' + n] - BH['Up' + n]).length, (BH['Hand' + n] - BH['Low' + n]).length; a = Vector((fwd - .04, s * out, -1)).normalized(); b = Vector((fwd * 1.5 + bend, s * inn, -1)).normalized()
    return a * la + b * lb, hand_turn(n, (fwd + .30, -s * .06, -1), (1, -s * .35, .2))
def mix(a, b, u): return a.to_quaternion().slerp(b.to_quaternion(), u).to_matrix()
def turns(keys, f):
    """A turn between keys, on the same kind of curve."""
    q = [(t, m.to_quaternion()) for t, m in keys]
    for i in range(1, len(q)):
        if q[i][1].dot(q[i - 1][1]) < 0: q[i] = (q[i][0], -q[i][1])
    v = [curve([(t, x[k]) for t, x in q], f) for k in range(4)]; r = Quaternion(v); r.normalize(); return r.to_matrix()

# ---- the bin and the can ----
BIN_AT, BIN_Y, BIN_SIZE = .76, -.02, .92                                   # the bin's middle in front of her last place, and its scale (Bin_PLASTIC_METAL.fbx)
HINGE = Vector((BIN_AT + .36 * BIN_SIZE, 0, 1.005 * BIN_SIZE)); LIP = Vector((-.745 * BIN_SIZE, 0, -.052 * BIN_SIZE))      # the lid's hinge, and from it to where her fingers lift: under the front edge
RADIUS, TALL = .0365, .109; HOLD = Vector((.052, .0145 + RADIUS))          # the drink can; its middle in her hand: along the hand from the wrist, and out of the palm
CAN = Vector((-.15, -.135, RADIUS + .001)); CAN_YAW = 14                       # lying on the ground, its top to her left
GRAB, LET_GO, TOUCH, LEAVE, SHUT = 41, 132, 94, 163, 168                   # her hand closes on the can, opens over the bin; the left hand is on the lid from TOUCH to LEAVE; the lid falls shut
LID = [(TOUCH + 1, 0.0), (106, 24.0), (114, 32.0), (122, 34.0), (146, 33.0), (LEAVE, 6.0)]
def lid(f):
    """How far the lid is open, in degrees."""
    if f <= LEAVE: return curve(LID, f)
    u = (f - LEAVE) / (SHUT - LEAVE); return max(0.0, 6.0 * (1 - u * u)) if u <= 1 else 1.3 * math.sin(math.pi * min(1, (f - SHUT) / 4))
def lip(a): return HINGE + R('Y', a) @ LIP
def can_in_hand(D, P, n='R'):
    """The can's middle and turn when the hand holds it: its top towards the thumb."""
    d, f, p = hand_rest(n); return P['Hand' + n] + D['Hand' + n] @ (d * HOLD.x + p * HOLD.y), D['Hand' + n]
def wrist_for(can, turn, n='R'): d, f, p = hand_rest(n); return can - turn @ (d * HOLD.x + p * HOLD.y)
def fingers(D, P, grip, ready):
    """Her right hand's joints: ready opens the hand, grip closes it round the can."""
    d0, f0, p0 = hand_rest('R'); curl = lambda deg: Matrix.Rotation(math.radians(deg), 3, d0.cross(p0)); soft = 6 * (1 - ready) * (1 - grip)
    D['FingerR'] = D['HandR'] @ curl(-14 * ready * (1 - grip) + 8 * grip + soft); D['FingertipR'] = D['HandR'] @ curl(-22 * ready * (1 - grip) + 21 * grip + 2 * soft)
    for n, shut, wide in (('ThumbR', p0 * .96 - d0 * .28 + f0 * .16, f0 * .95 + p0 * .30 - d0 * .12), ('ThumbtipR', p0 * .97 - d0 * .10 + f0 * .05, f0 * .80 + p0 * .50 - d0 * .05)):
        was = (BT[n] - BH[n]).normalized(); q = Quaternion().slerp(was.rotation_difference(wide.normalized()), ready).slerp(was.rotation_difference(shut.normalized()), grip); D[n] = D['HandR'] @ q.to_matrix()
    p = P['HandR']; P['FingerR'] = p + D['HandR'] @ (BH['FingerR'] - BH['HandR']); P['ThumbR'] = p + D['HandR'] @ (BH['ThumbR'] - BH['HandR'])
    P['FingertipR'] = P['FingerR'] + D['FingerR'] @ (BH['FingertipR'] - BH['FingerR']); P['ThumbtipR'] = P['ThumbR'] + D['ThumbR'] @ (BH['ThumbtipR'] - BH['ThumbR'])

# ---- Amy: BinIt ----
END = 196
def step(f, a, b, x0, x1, y0, y1, high=.075):
    """A foot from (x0, y0) to (x1, y1) between frames a and b: heel first off the ground, heel first down."""
    u = min(1, max(0, (f - a) / (b - a))); m = smooth(u); return x0 + (x1 - x0) * m, y0 + (y1 - y0) * m, high * math.sin(math.pi * u) ** 1.3, (34 * smooth(u / .2) * smooth((.62 - u) / .4) - 15 * smooth((u - .5) / .3) * smooth((1 - u) / .2))
def bin_it():
    out = []; V = Vector
    # hips: where they are, and how they turn (forward, left, over)
    HX = [(0, -.44), (14, -.455), (GRAB - 4, -.485), (GRAB + 4, -.48), (62, -.40), (76, -.17), (90, .015), (112, .055), (132, .06), (152, .035), (172, .012), (END, 0.0)]
    HY = [(0, -.008), (14, .012), (GRAB, .008), (60, .022), (68, .040), (78, -.022), (90, .008), (112, .012), (150, .010), (172, -.010), (END, -.014)]
    HZ = [(0, .752), (8, .757), (GRAB - 4, .388), (GRAB + 4, .388), (62, .725), (68, .742), (75, .728), (82, .748), (89, .735), (112, .748), (152, .745), (172, .742), (END, .746)]
    PITCH = [(0, 1.0), (8, -1.0), (GRAB - 4, 39.0), (GRAB + 3, 39.0), (62, 7.0), (78, 3.0), (92, 5.0), (112, 9.0), (134, 9.0), (156, 6.0), (176, 1.0), (END, 1.0)]
    YAW = [(0, 0.0), (14, 3.0), (GRAB, 8.0), (62, 3.0), (72, 7.0), (84, -6.0), (96, -7.0), (114, -3.0), (130, 5.0), (150, -2.0), (172, 0.0), (END, 0.0)]
    ROLL = [(0, -2.0), (GRAB, 9.0), (62, 1.0), (68, -3.0), (78, 3.0), (90, -1.0), (112, 0.0), (172, 2.0), (END, 2.5)]
    BEND = [(0, 2.0), (8, 0.0), (GRAB - 2, 23.0), (GRAB + 5, 22.0), (64, 4.0), (92, 3.0), (114, 5.0), (134, 6.0), (158, 4.0), (178, 1.0), (END, 1.5)]
    TWIST = [(0, 0.0), (GRAB, 8.0), (64, 0.0), (74, -5.0), (86, 3.0), (96, -7.0), (114, -4.0), (130, 6.0), (150, -4.0), (172, 0.0), (END, 0.0)]
    LOOK = [(0, 4.0), (9, 20.0), (GRAB - 6, -12.0), (GRAB + 6, -10.0), (60, 4.0), (74, 5.0), (88, 11.0), (100, 6.0), (112, 2.0), (124, 9.0), (LET_GO + 5, 13.0), (150, 8.0), (166, 9.0), (182, 2.0), (END, 1.0)]
    SIDE = [(0, 0.0), (10, -10.0), (GRAB, -7.0), (62, -8.0), (76, 0.0), (90, 6.0), (112, 3.0), (126, -7.0), (142, -4.0), (156, 5.0), (178, 0.0), (END, 0.0)]
    TILT = [(0, 0.0), (12, 3.0), (GRAB, -4.0), (66, 2.0), (92, 0.0), (112, 6.0), (130, 8.0), (158, -2.0), (END, 0.0)]
    # the right hand: the can's middle where it holds one, and the hand's turn
    down = hand_turn('R', R('Z', CAN_YAW) @ V((.76, 0, -.65)), R('Z', CAN_YAW) @ V((0, 1, 0)))      # palm back and down over the can, thumb to her left
    side = hand_turn('R', (.80, .22, -.05), (-.10, -.08, 1)); over = hand_turn('R', (.86, .40, .08), (0, .05, 1)); tip = hand_turn('R', (.84, .48, .08), (-.42, .80, -.36))
    up = down @ hand_rest('R')[2]                                          # out of the palm: the hand comes down onto the can against this
    for f in range(END + 1):
        breath = math.sin(f / 30 * 2 * math.pi / 3.2); c = lambda K, late=0: curve(K, f - late)
        rx, ry, rz, rh = step(f, 60, 75, -.62, -.045, -.088, -.088); lx, ly, lz, lh = step(f, 73, 87, -.36, .055, .088, .088)
        rh += 30 * smooth((f - 12) / 22) * smooth((60 - f) / 14) if f < 60 else 0                    # the back heel comes up as she goes down
        D, P = stand((c(HX), c(HY), c(HZ)), (c(PITCH), c(YAW), c(ROLL)), (c(BEND, 1), c(TWIST, 1) * .5, -c(ROLL) * .5), (c(BEND, 2) - .7 * breath, c(TWIST, 2) * .5, -c(ROLL) * .4), (c(LOOK, 1) * .45, c(SIDE, 1) * .4, c(TILT) * .3), (c(LOOK) * .55 + .4 * breath, c(SIDE) * .6, c(TILT) * .7),
                     ((rx, ry, rz, -9, rh), (lx, ly, lz, 9, lh)), shrug=(-6 * pulse(f, GRAB, 16, 16) + .8 * breath, 5 * pulse(f, 116, 18, 34) + .8 * breath), knees=(.10, .16))
        C = D['Chest']; swing = curve([(0, 0.0), (20, -.06), (GRAB, -.16), (60, -.02), (68, .20), (80, -.10), (90, 0.0)], f)
        # right
        o, t0 = hang('R', .02 * breath); loose = P['UpR'] + C @ o; bag = P['UpR'] + C @ V((.20, -.05, -.23)); grab = CAN - down @ V((0, 0, 0))
        at = [(0, wrist_can(loose, C @ t0)), (12, wrist_can(P['UpR'] + C @ V((.10, -.08, -.38)), mix(C @ t0, down, .3))), (GRAB - 14, wrist_can(P['UpR'] + V((.10, -.05, -.385)), down)), (GRAB - 7, CAN - up * .045 + V((-.005, -.01, .02))), (GRAB - 3, CAN), (GRAB + 3, CAN), (51, wrist_can(P['UpR'] + V((.08, -.075, -.36)), mix(down, C @ side, .35))), (66, wrist_can(bag, C @ side)), (92, wrist_can(bag + C @ V((.01, 0, .02)), C @ side)),
              (108, V((.30, -.17, 1.02))), (119, V((.47, -.120, 1.125))), (127, V((.570, -.075, 1.090))), (LET_GO + 5, V((.575, -.070, 1.075))), (146, V((.36, -.17, 1.10))), (162, wrist_can(P['UpR'] + C @ V((.16, -.10, -.34)), C @ mix(t0, side, .5))), (182, wrist_can(loose, C @ t0)), (END, wrist_can(loose, C @ t0))]
        tu = [(0, C @ t0), (12, mix(C @ t0, down, .3)), (GRAB - 8, down), (GRAB + 3, down), (64, C @ side), (94, C @ side), (110, over), (120, over), (LET_GO - 2, tip), (LET_GO + 5, tip), (148, mix(over, C @ t0, .3)), (182, C @ t0), (END, C @ t0)]
        turn = turns(tu, f); el = V((-.35, -.75, -.45)) if f < 100 else V((-.35, -.75, -.45)).lerp(V((-.25, -1.0, -.10)), smooth((f - 100) / 14) * smooth((166 - f) / 18))
        miss = arm(D, P, 'R', wrist_for(curve(at, f, (GRAB - 3, GRAB + 3)), turn), turn, C @ el if f < 60 else el)
        fingers(D, P, smooth((f - GRAB + 3) / 4) * smooth((LET_GO + 4 - f) / 5), smooth((f - 16) / 12) * smooth((LET_GO + 18 - f) / 14))
        # left: loose, then on the lid, then loose again
        o, t1 = hang('L', swing, .30 + .30 * pulse(f, 79, 12, 12) + .16 * pulse(f, 182, 14, 14)); free = P['UpL'] + C @ o; free_t = C @ t1; a = lid(f); hold = hand_turn('L', R('Y', -(38 + a * .55)) @ V((1, -.10, 0)), (0, 1, .10)); d, _, p = hand_rest('L')
        tipat = V((0, .045, 0)); grip = lambda a_: lip(a_) + tipat - hold @ (d * .105 + p * .013)
        near = grip(0) + V((-.07, .03, -.045)); keys = [(76, free), (81, free * .6 + near * .4 + V((-.01, .075, .0))), (87, near), (TOUCH, grip(0)), (LEAVE, grip(a if f < LEAVE else 6)), (LEAVE + 7, grip(3) + V((-.075, .03, -.05))), (LEAVE + 24, free)]
        if f <= 76 or f >= LEAVE + 24: at_l, tl = free, free_t
        elif TOUCH <= f <= LEAVE: at_l, tl = grip(a), hold
        else: at_l = curve(keys, f, (TOUCH, LEAVE)); tl = mix(free_t, hold, smooth((f - 76) / 14) * smooth((LEAVE + 22 - f) / 20))
        off = arm(D, P, 'L', at_l, tl, V((-.45, .85, -.55)) if f > 82 else C @ V((-.5, .7, -.3)).lerp(V((-.45, .85, -.55)), smooth((f - 70) / 12)))
        if max(miss, off) > .004: print('   REACH frame', f, 'right', round(miss * 100, 1), 'left', round(off * 100, 1), 'cm short')
        out.append((D, P))
    return out
def wrist_can(wrist, turn): d, f, p = hand_rest('R'); return wrist + turn @ (d * HOLD.x + p * HOLD.y)

# ---- Amy: Annoyed ----
def annoyed(lead=62, loop=120):
    """From the last frame of BinIt: she hears the clap and stops, turns her head to him (behind her, to her left), then her shoulders; her hand goes to
    her hip, she sighs and tilts her head. Frames lead to lead + loop go round and round (she breathes, and shakes her head once)."""
    V = Vector; out = []; first = bin_it()[-1]; o, t0 = hang('R'); ol, tl = hang('L')
    for f in range(lead + loop + 1):
        t = max(0, f - lead) / loop * 2 * math.pi; on = lambda a, b: smooth((f - a) / (b - a)); breath = math.sin(2 * t); hold = pulse(f, 3, 3, 9); sigh = pulse(f, 50, 10, 20)
        look, body_, hip, tilt = on(9, 21), on(14, 34), on(20, 40), on(34, 48); no = math.sin(3 * (t - 1.9)) * pulse(f, lead + 58, 20, 22)
        head = 38 * look; neck = 17 * look; chest = 16 * body_; spine = 11 * body_; hips = 13 * body_
        D, P = stand((-.012 * body_, -.014 - .030 * body_, .746 - .004 * body_), (1, hips, 2.5 + 2.5 * body_), (1.5 - 1.5 * body_, spine, -1.2 - 2.0 * body_), (1.5 - 2 * body_ - 3.0 * hold + 5.5 * sigh - .8 * breath, chest, -1.0 - 1.5 * body_), (.5 + 5 * sigh, neck, 1.5 * tilt),
                     (.6 + 5 * tilt - 2 * hold + 6 * sigh + .5 * breath, head + 6 * no, -11 * tilt), ((-.045, -.088, 0, -9, 0), (.055, .088, 0, 9, 0)), shrug=(5 * hold - 4 * sigh + .8 * breath, 5 * hold + 5 * hip - 4 * sigh + .8 * breath), knees=(.10, .16 + .12 * body_))
        C, H = D['Chest'], D['Hips']; arm(D, P, 'R', P['UpR'] + C @ o + V((.01 * breath, 0, 0)), C @ t0, C @ V((-.4, -.7, -.45)))
        free = P['UpL'] + C @ ol; s = V((0, .228, .835)); on_hip = P['Hips'] + H @ (s - BH['Hips']); way = free * (1 - hip) ** 2 + (free * .5 + on_hip * .5 + H @ V((.03, .16, .06))) * 2 * hip * (1 - hip) + on_hip * hip * hip
        arm(D, P, 'L', way, mix(C @ tl, H @ hand_turn('L', (.62, -.42, -.42), (-.25, -.35, .9)), hip), (C @ V((-.45, .8, -.3))).lerp(H @ V((-.55, .95, .1)), hip)); out.append((D, P))
    return out

# ---- the player: SlowClap ----
PALM = .0275                                                               # from the middle of his hand to its palm
CLAP = 27                                                                  # frames from one clap to the next: slow on purpose
def slow_clap(lead=24, claps=4):
    """He takes his hand out of the pocket and claps slowly, leaning back, with a small nod at each clap. Frames lead to lead + claps * CLAP go round; the palms meet at lead, lead + CLAP..."""
    V = Vector; out = []; start = LISTEN_POSE()
    for f in range(lead + claps * CLAP + 1):
        on = smooth((f - 2) / (lead - 6)); u = ((f - lead) % CLAP) / CLAP; t = (f - lead) / (claps * CLAP) * 2 * math.pi if f > lead else 0.0
        # apart: 0 when the palms meet. Quick off, a slow opening, a pause, then the hit
        apart = curve([(0, 0.0), (.10, .10), (.42, .92), (.62, 1.0), (.74, .95), (1.0, 0.0)], u, (0, 1.0)) if f >= lead else 1 - smooth((f - lead + 7) / 7) ** 1.5; hit = math.exp(-((u if u < .5 else u - 1) * CLAP / 3.2) ** 2) if f >= lead - 3 else 0
        nod = math.exp(-(((u if u < .7 else u - 1) * CLAP - 2) / 4.0) ** 2) if f >= lead - 8 else 0; sway = math.sin(t)
        D, P = stand((-.006 - .008 * on, -.034 - .006 * sway, BH['Hips'].z - .014 + .010 * on), (-1.5 * on, 4 + 3 * on, -5.5 - 1.0 * sway), (3 - 5 * on, 0, 5), (4 - 6 * on + 1.2 * hit, -7 + 5 * on, 4.5 + .6 * sway), (2 - 3 * on, 2, -3), (-8 + 1 * on + 5.5 * nod, 3 - 2 * on, -7.5 - 1.5 * sway * on),
                     ((0, -.088, 0, -9, 0), (0, .088, 0, 9, 0)), shrug=(3 + 1.5 * apart * on, -3 + 5 * on), knees=(.02, .14))
        C = D['Chest']; at = lambda v: P['Chest'] + C @ (V(v) - BH['Chest'])
        # the left hand waits palm up and a little to the right; the right one comes down onto it
        N = V((-.10, -.86, .50)).normalized(); flat = lambda d: (V(d) - N * N.dot(V(d))).normalized(); dL, dR = flat((.90, 0, .30)), flat((.72, 0, .75))      # both palms lie on one plane when they meet, the fingers crossed a little
        lt = hand_turn('L', dL, N.cross(dL)); rt_shut = hand_turn('R', dR, dR.cross(-N)); rt_open = hand_turn('R', (.84, -.05, .54), (-.45, -.20, .87))
        mid = V((.262, .030, .985)); dl, _, pl = hand_rest('L'); dr, _, pr = hand_rest('R'); palm = PALM
        left = mid + V((0, .045, -.020)) * apart - lt @ (dl * .055 + pl * palm); right_t = mix(rt_shut, rt_open, apart); right = mid + V((.015, -.205, .085)) * apart - right_t @ (dr * .055 + pr * palm)
        for n, w, m, e in (('L', left, lt, V((-.30, .85, -.60))), ('R', right, right_t, V((-.15, -1.0, -.35)))):
            sD, sP = start; go = smooth((f - (2 if n == 'L' else 0)) / (lead - 5)); w0 = sP['Hand' + n]; w1 = at(w); path = w0 * (1 - go) ** 2 + (w0 * .5 + w1 * .5 + V((.09, .07 if n == 'L' else -.07, -.02))) * 2 * go * (1 - go) + w1 * go * go
            arm(D, P, n, path, mix(sD['Hand' + n], C @ m, go), (sP['Low' + n] - (sP['Up' + n] + sP['Hand' + n]) / 2).normalized().lerp(C @ e, go))
        out.append((D, P))
    return out
