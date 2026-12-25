"""Checks BinIt with a real can and bin: how far her body goes into them, frame by frame, and pictures of it from the side, the front and above.
Called by retarget_mixamo.py --sheet folder --hand [--frames a,b,...]."""
import math, os
import bpy, numpy as np
from mathutils import Matrix, Vector
import own_moves as M

def can_at(done, f):
    """The can as a matrix: on the ground, in her hand, then falling."""
    lie = Matrix.Translation(M.CAN) @ M.R('Z', M.CAN_YAW).to_4x4() @ Matrix.Rotation(math.radians(-90), 4, 'X'); inv = lambda q: Matrix.Translation(q[1]['HandR']) @ q[0]['HandR'].to_4x4(); keep = inv(done[M.GRAB]).inverted() @ lie
    if f < M.GRAB: return lie
    m = inv(done[min(f, M.LET_GO)]) @ keep; t = max(0, f - M.LET_GO) / 30; m.translation.z = max(.1, m.translation.z - 4.9 * t * t) if t else m.translation.z; return m
def run(g):
    sc, arm, body, done, names, shot, opt, SHEET = (g[k] for k in ('sc', 'arm', 'body', 'done', 'names', 'shot', 'opt', 'SHEET')); c = 'BinIt'; F = done[c]; arm.animation_data.action = bpy.data.actions[c]
    def paint(o, rgb): m = bpy.data.materials.new('P'); m.diffuse_color = (*rgb, 1); o.data.materials.clear(); o.data.materials.append(m)
    bpy.ops.mesh.primitive_cylinder_add(vertices=24, radius=M.RADIUS, depth=M.TALL); can = bpy.context.object; paint(can, (.8, .1, .1))
    have = set(bpy.data.objects); bpy.ops.import_scene.fbx(filepath=os.path.join(g['ROOT'], 'Assets', '_Project', 'Art', 'Models', 'Bins', 'Bin_PLASTIC_METAL.fbx')); new = [o for o in bpy.data.objects if o not in have]
    top = next(o for o in new if o.name.startswith('Bin_')); hinge = next(o for o in new if 'LidHinge' in o.name); top.rotation_mode = hinge.rotation_mode = 'XYZ'; top.matrix_world = Matrix.Translation((M.BIN_AT, M.BIN_Y, 0)) @ Matrix.Rotation(math.radians(-90), 4, 'Z') @ Matrix.Scale(M.BIN_SIZE, 4) @ top.matrix_world; bpy.context.view_layer.update(); shut = hinge.matrix_world.copy()
    for o in new:
        if o.type == 'MESH': paint(o, (.95, .55, .08))
    def place(f): sc.frame_set(f); can.matrix_world = can_at(F, f); hinge.matrix_world = Matrix.Translation(M.HINGE) @ Matrix.Rotation(math.radians(M.lid(f)), 4, 'Y') @ Matrix.Translation(-M.HINGE) @ shut; bpy.context.view_layer.update()
    part = [names[max(v.groups, key=lambda q: q.weight).group] for v in body.data.vertices]; worst = {}; B = M.BIN_SIZE
    for f in range(len(F)):
        place(f); ev = body.evaluated_get(bpy.context.evaluated_depsgraph_get()); me = ev.to_mesh(); co = [v.co.copy() for v in me.vertices]; ev.to_mesh_clear(); T = can.matrix_world.inverted(); a = -math.radians(M.lid(f)); H = M.HINGE
        def note(k, d, n):
            if d > .003: worst.setdefault((k, n), []).append((f, round(d * 1000)))
        best = {}
        for v, n in zip(co, part):
            q = T @ v; best['can', n] = max(best.get(('can', n), 0), min(M.RADIUS - math.hypot(q.x, q.y), M.TALL / 2 - abs(q.z))) if f < M.LET_GO + 8 else 0
            best['ground', n] = max(best.get(('ground', n), 0), -v.z)
            if abs(v.y - M.BIN_Y) < .335 * B:
                best['bin', n] = max(best.get(('bin', n), 0), min(v.x - (M.BIN_AT - .355 * B + .05 * max(0, .92 - v.z)), B - v.z, .03 if v.z > .5 else 9)) if v.x < M.BIN_AT - .30 * B else best.get(('bin', n), 0)
                r = v - H; x, z = r.x * math.cos(a) - r.z * math.sin(a), r.x * math.sin(a) + r.z * math.cos(a); best['lid', n] = max(best.get(('lid', n), 0), min(x + .757 * B, -x, .03 * B - z, z + .05 * B))
        for (k, n), d in best.items(): note(k, d, n)
    for k, v in sorted(worst.items()): d = max(v, key=lambda q: q[1]); print('   IN', *k, 'frames', len(v), v[0][0], 'to', v[-1][0], 'deepest mm', d[1], 'at', d[0])
    at = [int(x) for x in opt('--frames').split(',')] if opt('--frames') else list(range(0, len(F), 12)); rows = []; big = '--big' in g['ARGS']
    for yaw, pitch in ((-90, 6), (-35, 12), (90, 8)) if not big else ((-90, 6), (-30, 30), (180, 25)):
        r = []
        for f in at: place(f); r.append(shot(400, 360, yaw, pitch, 4.6, 24, (.1, 0, .82)) if not big else shot(480, 440, yaw, pitch, 1.1, 24, can.matrix_world.translation))
        for i in range(0, len(r), 9 if not big else 6): w = r[i:i + (9 if not big else 6)]; w += [np.zeros_like(w[0])] * ((9 if not big else 6) - len(w)); rows.append(np.concatenate(w, 1))
    S = np.concatenate(rows[::-1], 0); im = bpy.data.images.new('s', S.shape[1], S.shape[0]); im.pixels.foreach_set(S.ravel()); im.filepath_raw = os.path.join(SHEET, 'bin.png'); im.file_format = 'PNG'; im.save(); print('SHEET', at)
