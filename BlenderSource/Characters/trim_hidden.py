"""Takes out the faces of a character that nobody can ever see: hair roots under other hair, the closed ends inside sleeves.
Used at the end of build_player.py and build_passer_by.py. A face goes only when it is hidden from every side by parts that move
on the same single bone, so no movement can uncover it. What stays keeps its place, its paint and its lighting."""
import bpy, bmesh, math
from mathutils import Vector
from mathutils.bvhtree import BVHTree
RAYS = 220
def trim(objs):
    dirs = []
    for i in range(RAYS):
        z = 1 - 2 * (i + .5) / RAYS; r = math.sqrt(1 - z * z); a = math.pi * (1 + 5 ** .5) * i; dirs.append(Vector((r * math.cos(a), r * math.sin(a), z)))
    sets = {}
    for o in objs:
        name = {g.index: g.name for g in o.vertex_groups}; one = []
        for v in o.data.vertices:
            w = [e for e in v.groups if e.weight > 1e-4]; one.append(name[w[0].group] if len(w) == 1 else None)
        for p in o.data.polygons:
            b = {one[i] for i in p.vertices}
            if len(b) == 1 and None not in b: sets.setdefault(b.pop(), []).append((o, p.index))
    gone = {o: set() for o in objs}
    for faces in sets.values():
        V, F = [], []
        for o, i in faces: F.append(list(range(len(V), len(V) + len(o.data.polygons[i].vertices)))); V += [o.data.vertices[k].co.copy() for k in o.data.polygons[i].vertices]
        tree = BVHTree.FromPolygons(V, F)
        for (o, i), f in zip(faces, F):
            P = [V[k] for k in f]; c = sum(P, Vector()) / len(P); n = o.data.polygons[i].normal; out = [d for d in dirs if d.dot(n) > .02]
            points = [c] + [c * (1 - t) + p * t for p in P for t in (.5, .93)]
            if not any(tree.ray_cast(q + n * .0016 + d * .0002, d)[0] is None for q in points for d in out): gone[o].add(i)      # .0016: past the smooth copy's own surface
    for o in objs:
        me = o.data; tris = sum(len(p.vertices) - 2 for p in me.polygons); normal = [me.corner_normals[l].vector.copy() for p in me.polygons if p.index not in gone[o] for l in p.loop_indices]
        b = bmesh.new(); b.from_mesh(me); b.faces.ensure_lookup_table(); bmesh.ops.delete(b, geom=[b.faces[i] for i in gone[o]], context='FACES'); b.to_mesh(me); b.free()
        me.normals_split_custom_set(normal); print('TRIM', o.name, tris, '->', sum(len(p.vertices) - 2 for p in me.polygons))
