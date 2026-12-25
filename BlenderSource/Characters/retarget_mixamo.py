"""Moves the Mixamo clips in ArtSource/Mixamo onto our own figures (the talk with the passer-by, v0.9.6). The figures keep
their skeletons, so the game's Legacy clips (Walk, Throw, Run, Stand...) go on working beside the new ones.
    blender.exe -b --factory-startup --python-exit-code 1 -P retarget_mixamo.py -- girl|player [--only Clip,Clip] [--sheet folder]
With --sheet it only draws and measures. Without, it exports <figure>_Talk.fbx (bones and clips, no mesh).
Both figures face +X, Mixamo's faces -Y. How it works, per frame:
  1. each bone gets the turn its Mixamo bone made from the T-pose, plus the turn from our hanging arm to that T-pose;
  2. the hips move by Mixamo's distance, scaled to our legs, and the feet are held where STANCE says (two-bone IK), so
     no foot slides, not even when one clip fades into the next;
  3. FIX moves a wrist away from what our bigger head and clothes would let it go into (two-bone IK on the arm);
  4. the player keeps one hand in his pocket (POCKET). His Listen clip is made here, in listen(); BinIt, Annoyed and SlowClap in own_moves.py."""
import bmesh, bpy, math, os, pickle, sys
import numpy as np
from mathutils import Matrix, Vector, Quaternion
from mathutils.bvhtree import BVHTree
HERE = os.path.dirname(os.path.abspath(__file__)); ROOT = os.path.normpath(os.path.join(HERE, '..', '..'))
SRC = os.path.join(ROOT, 'ArtSource', 'Mixamo')
ARGS = sys.argv[sys.argv.index('--') + 1:]
WHO = ARGS[0]; opt = lambda k: ARGS[ARGS.index(k) + 1] if k in ARGS else None
CACHE = opt('--cache'); SHEET = opt('--sheet'); ONLY = opt('--only')
FIG = {'girl': ('PasserBy.blend', 'PB_Rig', 'Girl_', 'PasserBy_Talk.fbx'), 'player': ('Character_Player.blend', 'Player_Rig', 'Player_', 'Player_Talk.fbx')}[WHO]
bpy.ops.wm.open_mainfile(filepath=os.path.join(HERE, FIG[0]))
sc = bpy.context.scene; arm = bpy.data.objects[FIG[1]]; body = max((o for o in bpy.data.objects if o.type == 'MESH' and o.parent == arm), key=lambda o: len(o.vertex_groups))
with bpy.context.temp_override(active_object=body, object=body, selected_editable_objects=[o for o in bpy.data.objects if o.type == 'MESH' and o.parent == arm]): bpy.ops.object.join()      # his hair is a mesh of its own
for a in list(bpy.data.actions): bpy.data.actions.remove(a)
B = arm.data.bones; ORDER = [b.name for b in B]; PARENT = {b.name: b.parent.name if b.parent else None for b in B}
BH = {b.name: b.head_local.copy() for b in B}; BT = {b.name: b.tail_local.copy() for b in B}; REST = {b.name: b.matrix_local.copy() for b in B}
MAP = {'Hips': 'Hips', 'Spine': 'Spine1', 'Chest': 'Spine2', 'Neck': 'Neck', 'Head': 'Head'}
for n, m in (('R', 'Right'), ('L', 'Left')):
    MAP.update({'Clav' + n: m + 'Shoulder', 'Up' + n: m + 'Arm', 'Low' + n: m + 'ForeArm', 'Hand' + n: m + 'Hand', 'Thigh' + n: m + 'UpLeg', 'Shin' + n: m + 'Leg', 'Foot' + n: m + 'Foot'})
TURN = Matrix.Rotation(math.radians(90), 3, 'Z')                           # -Y to +X
STANCE = {'R': (Vector((0.0, -0.088, BH['FootR'].z)), -9), 'L': (Vector((0.0, 0.088, BH['FootL'].z)), 9)}      # each ankle, and degrees the toes turn out
FIX = {'girl': {'Think': [('R', 14, 28, 72, 86, (0.035, 0.012, 0.075))]}, 'player': {}}[WHO]      # clip: (hand, starts, full, still full, over, metres)
OURS = {'girl': ('Annoyed', 'BinIt'), 'player': ('Listen', 'SlowClap')}[WHO]      # made here and in own_moves.py, not Mixamo clips
POCKET = {'girl': '', 'player': 'L'}[WHO]                                  # this hand stays in the hoodie's pocket in every clip of the talk
LEAVE_OUT = ('Point', 'PickUp')                                          # Point: he leans back with open hands, which doesn't read as pointing. PickUp: her hand never reaches the ground, so BinIt is our own

def ik(root, goal, la, lb, bend):
    """The middle joint of a two-bone limb that ends on goal and bends towards bend."""
    to = goal - root; d = min(to.length, la + lb - 0.0015); to.normalize(); k = (la * la - lb * lb + d * d) / (2 * d)
    out = bend - to * bend.dot(to); out.normalize(); return root + to * k + out * math.sqrt(max(0, la * la - k * k)), root + to * d
def turn_to(D, n, d): r = D @ (BT[n] - BH[n]).normalized(); return r.rotation_difference(d.normalized()).to_matrix() @ D
def smooth(x): x = min(1, max(0, x)); return x * x * (3 - 2 * x)

sys.path.insert(0, HERE); import own_moves; own_moves.use(globals())

def read(path):
    """Every frame of a Mixamo clip: each bone's turn from the T-pose and its joint, facing +X."""
    have = set(bpy.data.objects); acts = set(bpy.data.actions); bpy.ops.import_scene.fbx(filepath=path)
    new = [o for o in bpy.data.objects if o not in have]; a = next(o for o in new if o.type == 'ARMATURE'); r = a.animation_data.action.frame_range
    M = a.matrix_world; q = lambda m: m.to_quaternion().to_matrix(); b0 = {n: M @ a.data.bones['mixamorig:' + s].matrix_local for n, s in MAP.items()}
    rest = {n: TURN @ m.translation for n, m in b0.items()}; tip = {n: TURN @ (M @ a.data.bones['mixamorig:' + s].tail_local) for n, s in MAP.items()}; out = []
    for f in range(int(r[0]), int(r[1]) + 1):
        sc.frame_set(f); D, P = {}, {}
        for n, s in MAP.items(): m = a.matrix_world @ a.pose.bones['mixamorig:' + s].matrix; D[n] = TURN @ q(m) @ q(b0[n]).inverted() @ TURN.inverted(); P[n] = TURN @ m.translation
        out.append((D, P))
    for o in new: bpy.data.objects.remove(o)
    for x in set(bpy.data.actions) - acts: bpy.data.actions.remove(x)
    return rest, tip, out

def move(clip):
    """One clip on our bones: per frame each bone's turn from its rest place, and its joint."""
    rest, tip, frames = read(os.path.join(SRC, FIG[2] + clip + '.fbx'))
    scale = (BH['ThighL'].z - BH['FootL'].z) / (rest['ThighL'].z - rest['FootL'].z)
    to_t = {n: (BT[n] - BH[n]).normalized().rotation_difference((tip[n] - rest[n]).normalized()).to_matrix() if n[:-1] in ('Up', 'Low', 'Hand') else Matrix.Identity(3) for n in MAP}
    first = frames[0][1]; mid0 = (first['FootL'] + first['FootR']) / 2; mid1 = (STANCE['L'][0] + STANCE['R'][0]) / 2; out = []
    # Mixamo's people stand with soft knees, which looks like a crouch on our short legs: lift the hips until ours are nearly straight
    bent = sum((first['Thigh' + n] - first['Foot' + n]).length / ((rest['Thigh' + n] - rest['Shin' + n]).length + (rest['Shin' + n] - rest['Foot' + n]).length) for n in 'RL') / 2; lift = 0.0
    def straight(z):
        h = Vector((mid1.x, mid1.y, BH['Hips'].z + z)) + (first['Hips'] - Vector((mid0.x, mid0.y, rest['Hips'].z))) * scale; S0 = frames[0][0]['Hips']
        return sum((h + S0 @ (BH['Thigh' + n] - BH['Hips']) - STANCE[n][0]).length / ((BH['Shin' + n] - BH['Thigh' + n]).length + (BH['Foot' + n] - BH['Shin' + n]).length) for n in 'RL') / 2
    while straight(lift) < max(bent, 0.993) and lift < 0.08: lift += 0.0005
    print('   legs straight', round(bent, 3), 'lift cm', round(lift * 100, 1))
    yaw0 = {n: math.atan2(*((frames[0][0]['Foot' + n] @ Vector((1, 0, 0))).yx)) for n in 'RL'}
    for i, (S, Q) in enumerate(frames):
        D = {n: S[n] @ to_t[n] for n in MAP}; P = {}
        P['Hips'] = Vector((mid1.x, mid1.y, BH['Hips'].z + lift)) + (Q['Hips'] - Vector((mid0.x, mid0.y, rest['Hips'].z))) * scale
        far = max((P['Hips'] + D['Hips'] @ (BH['Thigh' + n] - BH['Hips']) - STANCE[n][0] - (Q['Foot' + n] - first['Foot' + n]) * scale).length - (BH['Shin' + n] - BH['Thigh' + n]).length - (BH['Foot' + n] - BH['Shin' + n]).length for n in 'RL')
        P['Hips'].z -= max(0, far + 0.002)                                 # never higher than the legs reach, or a foot leaves the ground
        for n in ORDER:
            if PARENT[n] and n in MAP: p = PARENT[n]; P[n] = P[p] + D[p] @ (BH[n] - BH[p])
        for n in 'RL':
            at, yaw = STANCE[n]; t, s, f = 'Thigh' + n, 'Shin' + n, 'Foot' + n; goal = at + (Q[f] - first[f]) * scale; goal.z = max(goal.z, BH[f].z)
            fix = Matrix.Rotation(math.radians(yaw) - yaw0[n], 3, 'Z'); D[f] = fix @ D[f]; fwd = D[f] @ Vector((1, 0, 0)); fwd.z = 0
            knee, end = ik(P[t], goal, (BH[s] - BH[t]).length, (BH[f] - BH[s]).length, fwd.normalized() + Vector((0.2, 0, 0)))
            D[t] = turn_to(D[t], t, knee - P[t]); D[s] = turn_to(D[s], s, end - knee); P[s], P[f] = knee, end
        for n in 'RL':
            shift = sum((Vector(v) * smooth((i - a) / max(1, b - a)) * smooth((e - i) / max(1, e - d)) for hand, a, b, d, e, v in FIX.get(clip, ()) if hand == n), Vector())
            if shift.length > 1e-5: reach(D, P, n, P['Hand' + n] + shift)
        if POCKET: pocket(D, P, POCKET)
        out.append((D, P))
    return out

def reach(D, P, n, goal, elbow=Vector()):
    """Puts a wrist on goal; the elbow keeps its side, or goes towards elbow too."""
    u, l, h = 'Up' + n, 'Low' + n, 'Hand' + n; la, lb = (BH[l] - BH[u]).length, (BH[h] - BH[l]).length
    el, end = ik(P[u], goal, la, lb, P[l] - (P[u] + goal) / 2 + elbow); D[u] = turn_to(D[u], u, el - P[u]); D[l] = turn_to(D[l], l, end - el); P[l], P[h] = el, end

def pocket(D, P, n, u=1.0):
    """Puts a hand in the hoodie's pocket: u from 0 (beside the leg) to 1 (in), round the front of the hoodie, not through it."""
    s = 1 if n == 'L' else -1; C = D['Chest']; at = lambda v: P['Chest'] + C @ (Vector(v) - BH['Chest']); a, l, h = 'Up' + n, 'Low' + n, 'Hand' + n
    goal = at((.040, s * .243, .695)) * (1 - u) ** 2 + at((.240, s * .200, .860)) * 2 * u * (1 - u) + at((.070, s * .096, .868)) * u * u
    el, end = ik(P[a], goal, (BH[l] - BH[a]).length, (BH[h] - BH[l]).length, C @ Vector((-.75, s * (.35 + .65 * u), -.15)))
    aim = lambda b, d: (BT[b] - BH[b]).normalized().rotation_difference(d.normalized()).to_matrix()
    D[a] = aim(a, el - P[a]); D[l] = aim(l, end - el); P[l], P[h] = el, end; low = (end - el).normalized(); turn = max(0, u * 2 - 1); D[h] = aim(h, low * (1 - turn) + C @ Vector((-1.0, -s * .9, -.1)).normalized() * turn)

LEAD = 20
def listen(lead=LEAD, loop=180):
    """He listens (frames lead to lead + loop go round and round; before that his hand goes into the pocket): his weight on the
    right leg, the left knee loose, the shoulders the other way, a slouch, the head a little to one side. He breathes, sways and nods a little."""
    R = lambda axis, deg: Matrix.Rotation(math.radians(deg), 3, axis); out = []
    for f in range(lead + loop + 1):
        t = (f - lead) / loop * 2 * math.pi; on = smooth(f / lead); sway = math.sin(t); late = math.sin(t - .7); breath = math.sin(3 * t); D, P = {}, {}
        nod = sum(smooth(1 - abs(f - lead - at) / 9) for at in (62, 80)); side = math.sin(t + 2.2)
        D['Hips'] = R('Z', 4 * on) @ R('X', (-5.5 - 1.3 * sway) * on); D['Spine'] = R('X', (-.5 + .5 * late) * on) @ R('Y', 3 * on); D['Chest'] = R('Z', (-3 + 1.5 * late) * on) @ R('X', (4.0 + .8 * late) * on) @ R('Y', 7 * on - 1.3 * breath)
        D['Neck'] = R('Z', -1 * on) @ R('X', 1 * on) @ R('Y', 9 * on); D['Head'] = R('Z', (-2 + 3 * side) * on) @ R('X', (-6.5 + 2 * side) * on) @ R('Y', -1 * on + .8 * breath + 6.5 * nod)
        P['Hips'] = Vector((-.006 * on, (-.034 - .008 * sway) * on, BH['Hips'].z - .004 - .010 * on))
        for n in ORDER:
            if n[:-1] == 'Clav': D[n] = D['Chest'] @ R('X', (3 if n == 'R' else -3) * on)      # shoulders let go
            if PARENT[n] and n in D: P[n] = P[PARENT[n]] + D[PARENT[n]] @ (BH[n] - BH[PARENT[n]])
        for n in 'RL':
            h, k, a = 'Thigh' + n, 'Shin' + n, 'Foot' + n; at, yaw = STANCE[n]; P[h] = P['Hips'] + D['Hips'] @ (BH[h] - BH['Hips']); D[a] = R('Z', yaw); fwd = D[a] @ Vector((1, 0, 0))
            D[h] = D[k] = Matrix.Identity(3); knee, end = ik(P[h], at, (BH[k] - BH[h]).length, (BH[a] - BH[k]).length, fwd + Vector((.2, 0, 0))); D[h] = turn_to(D[h], h, knee - P[h]); D[k] = turn_to(D[k], k, end - knee); P[k], P[a] = knee, end
            u, l, w = 'Up' + n, 'Low' + n, 'Hand' + n; s = 1 if n == 'L' else -1; P[u] = P['Clav' + n] + D['Clav' + n] @ (BH[u] - BH['Clav' + n])
            if n == POCKET: pocket(D, P, n, on); continue
            aim = lambda b, d: (BT[b] - BH[b]).normalized().rotation_difference(Vector(d).normalized()).to_matrix(); swing = .025 * late      # the other arm hangs loose, the elbow a little bent
            D[u] = aim(u, (-.04 + swing, s * .30, -1)); P[l] = P[u] + D[u] @ (BH[l] - BH[u]); D[l] = aim(l, (.24 + swing * 1.5, s * .10, -1)); P[w] = P[l] + D[l] @ (BH[w] - BH[l]); D[w] = aim(w, (.30 + swing, s * -.06, -1))
        out.append((D, P))
    return out

def bake(clip, frames):
    act = bpy.data.actions.new(clip); act.use_fake_user = True; arm.animation_data_create(); arm.animation_data.action = act; last = {}
    for b in arm.pose.bones: b.rotation_mode = 'QUATERNION'
    for f, (D, P) in enumerate(frames):
        W = {}
        for n in ORDER:
            if n not in D or (n not in MAP and clip != 'BinIt'): p = PARENT[n]; D[n] = D[p]; P[n] = P[p] + D[p] @ (BH[n] - BH[p])      # her finger joints rest with the hand
            W[n] = Matrix.Translation(P[n]) @ D[n].to_4x4() @ Matrix.Translation(-BH[n]) @ REST[n]; p = PARENT[n]
            loc = (REST[p].inverted() @ REST[n]).inverted() @ (W[p].inverted() @ W[n]) if p else REST[n].inverted() @ W[n]; q = loc.to_quaternion()
            if n in last and last[n].dot(q) < 0: q.negate()
            last[n] = q; pb = arm.pose.bones[n]; pb.rotation_quaternion = q; pb.keyframe_insert('rotation_quaternion', frame=f)
            if not p: pb.location = loc.translation; pb.keyframe_insert('location', frame=f)
    return act

names = [g.name for g in body.vertex_groups]; MAIN = [names[max(v.groups, key=lambda g: g.weight).group] for v in body.data.vertices]
MAIN = ['HandR' if n in ('FingerR', 'FingertipR', 'ThumbR', 'ThumbtipR') else n for n in MAIN]
PART = {(k, n): [i for i, g in enumerate(MAIN) if g == k + n] for k in ('Hand', 'Low') for n in 'RL'}
def faces(*bones): return [list(p.vertices) for p in body.data.polygons if all(MAIN[i] in bones for i in p.vertices)]
REST_Z = [v.co.z for v in body.data.vertices]
def closed(ids):
    """A closed shape round these corners. The hair is an open shell, so inside and outside can't be told from it."""
    bm = bmesh.new(); vs = [bm.verts.new(body.data.vertices[i].co) for i in ids]; bm.verts.index_update(); keep = {v: i for v, i in zip(vs, ids)}
    bmesh.ops.convex_hull(bm, input=vs, use_existing_faces=False); mid = sum((v.co for v in vs), Vector()) / len(vs); out = []
    for f in bm.faces: q = [keep[v] for v in f.verts]; out.append(q if f.normal.dot(f.calc_center_median() - mid) > 0 else q[::-1])
    bm.free(); return out
FACES = {'head': closed([i for i, v in enumerate(body.data.vertices) if MAIN[i] == 'Head' and v.co.z > 1.19 and v.co.z < 1.60 and (v.co.z > 1.27 or abs(v.co.y) < 0.11)]), 'clothes': [q for q in faces('Hips', 'Spine', 'Chest') if max(REST_Z[i] for i in q) < 1.13],
         'collar': closed([i for i, v in enumerate(body.data.vertices) if MAIN[i] in ('Chest', 'Neck') and v.co.z > 1.10 and abs(v.co.y) < 0.085]), 'legR': faces('ThighR', 'ShinR'), 'legL': faces('ThighL', 'ShinL')}
print('SHAPES', {k: len(v) for k, v in FACES.items()}, {k: len(v) for k, v in PART.items()})
ARMF = {n: faces('Hand' + n, 'Low' + n) for n in 'RL'}
def touching(f, pad=0.0):
    """On frame f: for each arm, (what it goes into, hand or sleeve, how deep, which way is out). pad keeps that much air."""
    sc.frame_set(f); ev = body.evaluated_get(bpy.context.evaluated_depsgraph_get()); me = ev.to_mesh(); co = [v.co.copy() for v in me.vertices]; ev.to_mesh_clear(); out = {'R': [], 'L': []}
    tree = {k: BVHTree.FromPolygons(co, v) for k, v in FACES.items() if v}
    for n in 'RL':
        o = 'L' if n == 'R' else 'R'
        for k, t in list(tree.items()) + [('other arm', BVHTree.FromPolygons(co, ARMF[o]))]:
            if n == POCKET and k != 'head': continue                       # it is meant to be in there
            for part in ('Hand', 'Low'):
                deep, way = 0, None
                for i in PART[part, n]:
                    at, nr, _, d = t.find_nearest(co[i])
                    if at is None or d > 0.10: continue
                    side = (co[i] - at).dot(nr); dep = d if side < -0.25 * d else -d if side > 0 else 0
                    if dep + pad > deep and dep > -pad: deep, way = dep + pad, nr.copy()
                if way: out[n].append((k, part, deep, way))
    return out
def clear(clip, frames, free=lambda f: True):
    """Moves a wrist out of the head, the clothes, a leg or the other hand, a little at a time, evenly over the frames around it."""
    total = {n: [Vector() for _ in frames] for n in 'RL'}
    for turn in range(8):
        push = {n: [Vector() for _ in frames] for n in 'RL'}; worst = 0
        for f in range(len(frames)):
            if not free(f): continue                                       # the hand has a job here
            for n, hits in touching(f, 0.004).items():
                for k, part, deep, way in hits:
                    if part == 'Low' and (k != 'head' and deep < 0.03): continue           # a loose sleeve may rest against the jacket
                    worst = max(worst, deep - 0.004); push[n][f] += way * deep * (1 if part == 'Hand' else 0.7)
        if worst < 0.004: break
        for n in 'RL':
            V = np.array([v[:] for v in push[n]]); K = 7; W = np.zeros_like(V)
            for f in range(len(V)):                                        # the strongest push nearby, faded with distance
                for g in range(max(0, f - K), min(len(V), f + K + 1)):
                    c = V[g] * smooth(1 - abs(f - g) / (K + 1)); W[f] = np.where(np.abs(c) > np.abs(W[f]), c, W[f])
            ker = np.array([1, 2, 3, 2, 1]) / 9.0; X = np.pad(W, ((2, 2), (0, 0)), 'edge'); W = sum(X[i:len(W) + i] * ker[i] for i in range(5))
            for f, v in enumerate(W):
                if np.abs(v).max() > 1e-5: total[n][f] += Vector(v); D, P = frames[f]; reach(D, P, n, P['Hand' + n] + Vector(v))
        bpy.data.actions.remove(bpy.data.actions[clip]); bake(clip, frames)
    return {n: round(max(v.length for v in total[n]) * 100, 1) for n in 'RL'}
def measure(clip, frames, note=''):
    arm.animation_data.action = bpy.data.actions[clip]; hits = {}
    for f in range(len(frames)):
        for n, h in touching(f).items():
            for k, part, deep, _ in h:
                if deep > 0.006: hits.setdefault((n, part, k), []).append((f, round(deep * 100, 1)))
    slide = {n: round(max((q[1]['Foot' + n] - frames[0][1]['Foot' + n]).length for q in frames) * 100, 1) for n in 'RL'}
    jump = {n: round(max((frames[i + 1][1]['Hand' + n] - frames[i][1]['Hand' + n]).length for i in range(len(frames) - 1)) * 100, 1) for n in 'RL'}
    print('CLIP', clip, note, 'frames', len(frames), 'feet move cm', slide, 'fastest hand cm a frame', jump)
    for (n, part, k), v in hits.items():
        if part == 'Hand' or k == 'head' or max(x[1] for x in v) > 3: d = max(v, key=lambda x: x[1]); print('   HIT', part + n, 'in', k, 'frames', len(v), 'from', v[0][0], 'to', v[-1][0], 'deepest', d[1], 'cm at', d[0])

clips = sorted([f[len(FIG[2]):-4] for f in os.listdir(SRC) if f.startswith(FIG[2]) and f.endswith('.fbx')] + list(OURS)); clips = [c for c in clips if c not in LEAVE_OUT or ONLY]; clips = [c for c in clips if not ONLY or c in ONLY.split(',')]
sc.render.fps = 30; done = {}
for c in clips: 
    kept = os.path.join(CACHE, f'{WHO}_{c}.pickle') if CACHE else None
    if kept and os.path.exists(kept) and '--use-cache' in ARGS: done[c] = [({n: Matrix(d) for n, d in D.items()}, {n: Vector(v) for n, v in P.items()}) for D, P in pickle.load(open(kept, 'rb'))]; bake(c, done[c]); continue
    done[c] = {'Listen': listen, 'BinIt': own_moves.bin_it, 'Annoyed': own_moves.annoyed, 'SlowClap': own_moves.slow_clap}[c]() if c in OURS else move(c); bake(c, done[c]); measure(c, done[c], 'before')
    if '--raw' not in ARGS and c not in ('BinIt', 'SlowClap'):              # these two touch things on purpose, so own_moves.py places the hands
        print('   moved cm', clear(c, done[c]))
        measure(c, done[c], 'after')
    if kept: pickle.dump([({n: [list(x) for x in d] for n, d in D.items()}, {n: list(v) for n, v in P.items()}) for D, P in done[c]], open(kept, 'wb'))

if SHEET:
    os.makedirs(SHEET, exist_ok=True); cam = bpy.data.objects.new('Cam', bpy.data.cameras.new('Cam')); sc.collection.objects.link(cam); sc.camera = cam; cam.data.sensor_fit = 'VERTICAL'
    sc.render.engine = 'BLENDER_WORKBENCH'; sh = sc.display.shading; sh.light = 'STUDIO'; sh.color_type = 'TEXTURE'; sh.show_cavity = False; sh.show_specular_highlight = False; sh.show_object_outline = True; sc.display.render_aa = '8'; sc.view_settings.view_transform = 'Standard'
    wd = bpy.data.worlds.new('W'); sc.world = wd; wd.color = (.55, .53, .49); arm.hide_render = True
    def shot(w, h, yaw, pitch, dist, fov, at):
        a, p = math.radians(yaw), math.radians(pitch); cam.data.angle = math.radians(fov); at = Vector(at); cam.location = at + Vector((math.cos(a) * math.cos(p), math.sin(a) * math.cos(p), math.sin(p))) * dist; cam.rotation_euler = (at - cam.location).to_track_quat('-Z', 'Y').to_euler()
        t = os.path.join(SHEET, f'_t{os.getpid()}.png'); sc.render.resolution_x, sc.render.resolution_y, sc.render.resolution_percentage = w, h, 100; sc.render.filepath = t; bpy.ops.render.render(write_still=True); im = bpy.data.images.load(t, check_existing=False); q = np.empty(w * h * 4, np.float32); im.pixels.foreach_get(q); bpy.data.images.remove(im); return q.reshape(h, w, 4)
    if clips == ['SlowClap']:                                              # how the palms meet: along the line between them, each hand's furthest corner. The gap must not be below 0
        for f in range(18, 52):
            sc.frame_set(f); ev = body.evaluated_get(bpy.context.evaluated_depsgraph_get()); me = ev.to_mesh(); co = [v.co.copy() for v in me.vertices]; ev.to_mesh_clear(); D = done['SlowClap'][f][0]; N = -(D['HandR'] @ own_moves.hand_rest('R')[2])
            L, R_ = [[v for v, m in zip(co, MAIN) if m == 'Hand' + s] for s in 'LR']; gap = min(v.dot(N) for v in R_) - max(v.dot(N) for v in L); near = min((a - b).length for a in L for b in R_)
            if gap < .03: print('CLAP', f, 'gap mm', round(gap * 1000), 'nearest corners mm', round(near * 1000))
    if '--hand' in ARGS: import check_bin; check_bin.run(globals()); clips = []
    for c in clips:
        arm.animation_data.action = bpy.data.actions[c]; n = len(done[c]); at = [int(x) for x in opt('--frames').split(',')] if opt('--frames') else [round(k * (n - 1) / 8) for k in range(8)]; rows = []
        for yaw, pitch in ((0, 4), (-55, 6), (180, 6)) if '--close' not in ARGS and '--near' not in ARGS else ((0, 4), (60, 6), (-60, 6), (180, 10)) if '--near' not in ARGS else ((0, 10), (70, 10), (-70, 10), (0, 80)):
            r = []
            for f in at: sc.frame_set(f); r.append(shot(300, 300, yaw, pitch, .9, 24, (done[c][f][1]['HandR'] + done[c][f][1]['HandL']) / 2 + Vector((.05, 0, 0))) if '--near' in ARGS else shot(230, 400, yaw, pitch, 4.4, 25, (0, 0, .84)) if '--close' not in ARGS else shot(300, 300, yaw, pitch, 2.6, 22, (0, 0, 1.2)))
            rows.append(np.concatenate(r, 1))
        S = np.concatenate(rows[::-1], 0); im = bpy.data.images.new('s', S.shape[1], S.shape[0]); im.pixels.foreach_set(S.ravel()); im.filepath_raw = os.path.join(SHEET, f'{WHO}_{c}.png'); im.file_format = 'PNG'; im.save(); print('SHEET', c, at)
else:
    arm.animation_data.action = bpy.data.actions[clips[0]]; sc.frame_set(0); bpy.ops.object.select_all(action='DESELECT'); out = os.path.join(ROOT, 'Assets', 'ThirdParty', 'Mixamo'); os.makedirs(out, exist_ok=True)
    bpy.ops.export_scene.fbx(filepath=os.path.join(out, FIG[3]), object_types={'ARMATURE'}, axis_forward='-Z', axis_up='Y', apply_scale_options='FBX_SCALE_ALL', bake_anim=True, bake_anim_use_all_actions=True,
                             bake_anim_use_nla_strips=False, bake_anim_simplify_factor=0.2, add_leaf_bones=False, path_mode='STRIP')
    print('EXPORTED', FIG[3], {c: len(done[c]) for c in clips})
