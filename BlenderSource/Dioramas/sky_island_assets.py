"""Imported and detailed parts of the tutorial's sky island (D86 polish, 3 Dec 2026).

The developer's review of the first build (screenshots, 3 Dec): the water should look semi-realistic, the bridge's
parapet showed gaps, the lantern's glass stopped short of its roof and needed detail, the trees "look horrible" with no
bark texture, the flowers and bushes were too ugly ("Ditch low polygon style") and the stepping-stone path looked bad.
This module replaces those parts with real models from Poly Haven (CC0; the source glTF files are in
BlenderSource/ThirdParty/PolyHaven/<asset>/, their textures copied to Assets/ThirdParty/PolyHaven/Textures for Unity)
and with denser geometry of our own:

- trees: Poly Haven's Island Tree 02 (1.07 million triangles), thinned for a game: a quarter of its leaves kept and
  enlarged, every part decimated (game_tree(), about 60,000 triangles);
- bushes: built from that tree's real leaves, scattered over a dome round a dark core (leaf_bush());
- flowers and ferns: Gazania, Periwinkle, Celandine, Dandelion and Fern 02, decimated by half (flower_patch(), fern());
- the lanterns: Poly Haven's Wooden Lantern 01 with a candle and a flame inside (lantern());
- the pond and waterfall stones and the floating rocks: Rock Moss Set 01 (moss_rock());
- grass: tufts of thin, curved, tapering blades (grass());
- the path: a soft trail of Poly Haven's Rocky Trail picture that fades into the grass at its edges (trail()).

Materials keep stable names (PH_*, SKY_Trail) that SkyIslandTool maps to Recreo/3D/Diorama materials in Unity.
The library copies are named Ref_PH_* (the FBX export skips Ref_) and are removed at the end (cleanup()).
"""
import bpy, bmesh, math, random, os
import numpy as np
from mathutils import Vector, Matrix
from mathutils.bvhtree import BVHTree
import dio

PH_DIR = r"D:/Recreo/Recreo/BlenderSource/ThirdParty/PolyHaven"

# Poly Haven's material name -> the name Unity maps (SkyIslandTool.Materials)
MATS = {
    'island_tree_02': 'PH_TreeBark', 'island_tree_02_leaves': 'PH_TreeLeaves',
    'island_tree_02_branches': 'PH_TreeBranches', 'flower_gazania': 'PH_Gazania', 'periwinkle_plant': 'PH_Periwinkle',
    'celandine_01': 'PH_Celandine', 'dandelion_01': 'PH_Dandelion', 'fern_02': 'PH_Fern',
    'wooden_lantern_01': 'PH_Lantern', 'wooden_lantern_01_glass': 'PH_LanternGlass', 'rock_moss_set_01': 'PH_MossRock',
}
# decimation of each library model once it is imported (1 = as is)
RATIOS = {'flower_gazania': 0.5, 'periwinkle_plant': 0.45, 'celandine_01': 0.5, 'dandelion_01': 0.45, 'fern_02': 0.6,
          'wooden_lantern_01': 0.6, 'rock_moss_set_01': 0.07}

# parts that keep their places relative to each other (the lantern's frame, door and handle)
KEEP_LAYOUT = {'wooden_lantern_01', 'island_tree_02'}   # (the tree: its trunk stands on the origin)

_LIB = {}
_GROUND = {}


def lin(h):
    return dio.col(h)


# ------------------------------------------------------------------------------------------------ library
def _library_collection():
    c = bpy.data.collections.get('PH_Library')
    if c is None:
        c = bpy.data.collections.new('PH_Library')
        bpy.context.scene.collection.children.link(c)
    return c


def _decimated(mesh, ratio, name):
    """A new mesh: `mesh` through a Decimate (collapse) modifier, applied."""
    tmp = bpy.data.objects.new('_dec_tmp', mesh)
    bpy.context.scene.collection.objects.link(tmp)
    mod = tmp.modifiers.new('Decimate', 'DECIMATE')
    mod.decimate_type = 'COLLAPSE'
    mod.ratio = ratio
    mod.use_collapse_triangulate = True
    dg = bpy.context.evaluated_depsgraph_get()
    out = bpy.data.meshes.new_from_object(tmp.evaluated_get(dg), preserve_all_data_layers=True, depsgraph=dg)
    out.name = name
    bpy.data.objects.remove(tmp, do_unlink=True)
    return out


def _white_colours(me, rgba=(1.0, 1.0, 1.0, 1.0)):
    """One 'Col' colour attribute (what the Diorama shader multiplies by), the model's own ones removed."""
    for name in [a.name for a in me.color_attributes]:
        me.color_attributes.remove(me.color_attributes[name])
    me.color_attributes.new('Col', 'BYTE_COLOR', 'CORNER')
    ca = me.color_attributes['Col']   # looked up after adding: an older reference would point at moved memory
    n = len(me.loops)
    ca.data.foreach_set('color', np.tile(np.array(rgba, dtype=np.float32), n))
    me.color_attributes.active_color = ca
    return me


def library(asset):
    """Imports a Poly Haven glTF once and returns {part name: mesh}, every mesh centred as Poly Haven made it (the
    glTF puts the variants side by side with object offsets; the meshes themselves sit on their own origins)."""
    if asset in _LIB:
        return _LIB[asset]
    before = set(bpy.data.objects)
    bpy.ops.import_scene.gltf(filepath=os.path.join(PH_DIR, asset, asset + '.gltf'))
    new = [o for o in bpy.data.objects if o not in before]
    lib = _library_collection()
    res = {}
    for o in new:
        for c in list(o.users_collection):
            c.objects.unlink(o)
        lib.objects.link(o)
        if o.type != 'MESH':
            continue
        key = o.name.replace('_LOD0', '')
        for m in o.data.materials:
            if m and m.name in MATS:
                m.name = MATS[m.name]
        me = o.data
        # the variant's own transform, kept (some parts, like the lantern's door, sit away from the origin); the
        # spacing Poly Haven puts between variants is taken out below, per asset
        mw = o.matrix_world.copy()
        o.parent = None
        me.transform(mw)
        o.matrix_world = Matrix.Identity(4)
        if asset not in KEEP_LAYOUT:
            xs = [v.co.x for v in me.vertices]
            ys = [v.co.y for v in me.vertices]
            me.transform(Matrix.Translation((-(min(xs) + max(xs)) / 2, -(min(ys) + max(ys)) / 2, 0.0)))
        if asset in RATIOS and RATIOS[asset] < 1.0:
            me = _decimated(me, RATIOS[asset], 'PH_' + key)
        else:
            me.name = 'PH_' + key
        _white_colours(me)
        o.name = 'Ref_PH_' + key
        o.data = me
        res[key] = me
    _LIB[asset] = res
    return res


def cleanup():
    """Removes the library objects (their meshes stay where a placed copy uses them)."""
    lib = bpy.data.collections.get('PH_Library')
    if lib is None:
        return
    for o in list(lib.objects):
        me = o.data if o.type == 'MESH' else None
        bpy.data.objects.remove(o, do_unlink=True)
        if me is not None and me.users == 0:
            bpy.data.meshes.remove(me)
    bpy.data.collections.remove(lib)
    for me in [m for m in bpy.data.meshes if m.users == 0]:
        bpy.data.meshes.remove(me)


def place(mesh, name, loc, yaw=0.0, scale=1.0, tilt=(0.0, 0.0)):
    """A copy that shares `mesh`, at loc, turned by yaw (radians) and scaled; linked to the diorama collection."""
    o = bpy.data.objects.new(name, mesh)
    dio.collection().objects.link(o)
    s = scale if isinstance(scale, (tuple, list)) else (scale, scale, scale)
    o.matrix_world = (Matrix.Translation(Vector(loc)) @ Matrix.Rotation(yaw, 4, 'Z') @ Matrix.Rotation(tilt[0], 4, 'X')
                      @ Matrix.Rotation(tilt[1], 4, 'Y') @ Matrix.Diagonal((s[0], s[1], s[2], 1.0)))
    return o


def lowest_z(mesh):
    return min(v.co.z for v in mesh.vertices)


# ------------------------------------------------------------------------------------------------ the ground
def ground_tree():
    """A BVH of the island tops (the grass) for fast height look-ups."""
    if 'bvh' in _GROUND:
        return _GROUND['bvh']
    verts, polys = [], []
    for name in ('IslandA_Top', 'IslandB_Top'):
        o = bpy.data.objects.get(name)
        if o is None:
            continue
        base = len(verts)
        mw = o.matrix_world
        verts += [mw @ v.co for v in o.data.vertices]
        polys += [[base + i for i in p.vertices] for p in o.data.polygons]
    _GROUND['bvh'] = BVHTree.FromPolygons(verts, polys)
    return _GROUND['bvh']


def ground_z(x, y, fallback=0.0):
    """The real height of the grass mesh at (x, y) (its rings are straight between vertices, not the smooth formula)."""
    hit = ground_tree().ray_cast(Vector((x, y, 5.0)), Vector((0, 0, -1)), 10.0)
    return hit[0].z if hit[0] is not None else fallback


def ground_normal(x, y):
    hit = ground_tree().ray_cast(Vector((x, y, 5.0)), Vector((0, 0, -1)), 10.0)
    return hit[1] if hit[1] is not None else Vector((0, 0, 1))


# ------------------------------------------------------------------------------------------------ components
def _components(me, face_mask):
    """For each face in face_mask, the id of the connected piece it belongs to (pieces = leaves). Label propagation
    with numpy over the loops, so a million triangles take seconds, not minutes."""
    n_poly = len(me.polygons)
    totals = np.zeros(n_poly, np.int32)
    me.polygons.foreach_get('loop_total', totals)
    starts = np.zeros(n_poly, np.int32)
    me.polygons.foreach_get('loop_start', starts)
    lv = np.zeros(len(me.loops), np.int32)
    me.loops.foreach_get('vertex_index', lv)
    face_of_loop = np.repeat(np.arange(n_poly), totals)
    keep_loop = face_mask[face_of_loop]
    lv_m, fl_m = lv[keep_loop], face_of_loop[keep_loop]
    labels = np.arange(len(me.vertices), dtype=np.int64)
    big = np.iinfo(np.int64).max
    for _ in range(200):
        fmin = np.full(n_poly, big, np.int64)
        np.minimum.at(fmin, fl_m, labels[lv_m])
        new = labels.copy()
        np.minimum.at(new, lv_m, fmin[fl_m])
        if np.array_equal(new, labels):
            break
        labels = new
    comp = np.full(n_poly, -1, np.int64)
    comp[face_mask] = labels[lv[starts[face_mask]]]
    return comp, lv, starts, totals


# ------------------------------------------------------------------------------------------------ the tree
_TREE = {}


def game_tree(keep=0.24, leaf_scale=1.8, leaf_ratio=0.28, branch_ratio=0.07, bark_ratio=0.32, seed=7):
    """Island Tree 02 made light enough for the game: `keep` of its leaves (each enlarged about its own centre so the
    crown stays full), then every part decimated. Returns (mesh, leaf templates for the bushes)."""
    if 'mesh' in _TREE:
        return _TREE['mesh'], _TREE['leaves']
    src = library('island_tree_02')['island_tree_02']
    names = [m.name for m in src.materials]
    i_bark, i_leaf, i_branch = names.index('PH_TreeBark'), names.index('PH_TreeLeaves'), names.index('PH_TreeBranches')
    n_poly = len(src.polygons)
    mat = np.zeros(n_poly, np.int32)
    src.polygons.foreach_get('material_index', mat)
    leaf_mask = mat == i_leaf
    comp, lv, starts, totals = _components(src, leaf_mask)
    ids = np.unique(comp[leaf_mask])
    rng = np.random.default_rng(seed)
    kept_ids = ids[rng.random(len(ids)) < keep]
    kept = np.isin(comp, kept_ids)
    # enlarge each kept leaf about its centre
    co = np.zeros(len(src.vertices) * 3, np.float32)
    src.vertices.foreach_get('co', co)
    co = co.reshape(-1, 3)
    face_of_loop = np.repeat(np.arange(n_poly), totals)
    kl = kept[face_of_loop]
    v_comp = np.full(len(src.vertices), -1, np.int64)
    v_comp[lv[kl]] = comp[face_of_loop[kl]]
    vk = v_comp >= 0
    uniq, inv = np.unique(v_comp[vk], return_inverse=True)
    sums = np.zeros((len(uniq), 3))
    np.add.at(sums, inv, co[vk])
    cnt = np.bincount(inv).astype(np.float64)
    cent = sums / cnt[:, None]
    co[vk] = cent[inv] + (co[vk] - cent[inv]) * leaf_scale
    work = src.copy()
    work.vertices.foreach_set('co', co.ravel())
    # three meshes, one per material: drop the other faces (and the leaves not kept)
    parts = []
    for idx, ratio, label in ((i_bark, bark_ratio, 'Bark'), (i_leaf, leaf_ratio, 'Leaves'), (i_branch, branch_ratio, 'Branches')):
        bm = bmesh.new()
        bm.from_mesh(work)
        bm.faces.ensure_lookup_table()
        drop = [f for f in bm.faces if f.material_index != idx or (idx == i_leaf and not kept[f.index])]
        bmesh.ops.delete(bm, geom=drop, context='FACES')
        me = bpy.data.meshes.new('PH_Tree_' + label)
        bm.to_mesh(me)
        bm.free()
        for m in work.materials:
            me.materials.append(m)
        parts.append(_decimated(me, ratio, 'PH_Tree_' + label + '_dec'))
        bpy.data.meshes.remove(me)
    bpy.data.meshes.remove(work)
    # join the three into one mesh (materials in the original order)
    bm = bmesh.new()
    for me in parts:
        bm.from_mesh(me)
    tree = bpy.data.meshes.new('PH_IslandTree')
    bm.to_mesh(tree)
    bm.free()
    for m in src.materials:
        tree.materials.append(m)
    leaves_mesh = parts[1]
    for me in (parts[0], parts[2]):
        bpy.data.meshes.remove(me)
    for p in tree.polygons:
        p.use_smooth = True
    _shade_tree(tree, i_leaf)
    _TREE['mesh'] = tree
    _TREE['leaves'] = _leaf_templates(leaves_mesh)
    bpy.data.meshes.remove(leaves_mesh)
    return tree, _TREE['leaves']


def _shade_tree(me, i_leaf):
    """Vertex colour: leaves darker deep inside and under the crown (a cheap ambient occlusion), bark plain."""
    _white_colours(me)
    ca = me.color_attributes['Col']
    co = np.zeros(len(me.vertices) * 3, np.float32)
    me.vertices.foreach_get('co', co)
    co = co.reshape(-1, 3)
    mat = np.zeros(len(me.polygons), np.int32)
    me.polygons.foreach_get('material_index', mat)
    totals = np.zeros(len(me.polygons), np.int32)
    me.polygons.foreach_get('loop_total', totals)
    lv = np.zeros(len(me.loops), np.int32)
    me.loops.foreach_get('vertex_index', lv)
    fol = np.repeat(np.arange(len(me.polygons)), totals)
    leafv = co[lv[mat[fol] == i_leaf]]
    centre = leafv.mean(axis=0) if len(leafv) else np.zeros(3)
    rad = np.linalg.norm(leafv - centre, axis=1).max() if len(leafv) else 1.0
    p = co[lv]
    d = np.clip(np.linalg.norm(p - centre, axis=1) / rad, 0, 1)
    up = np.clip((p[:, 2] - centre[2]) / rad + 0.5, 0, 1)
    shade = 0.5 + 0.38 * np.clip((d - 0.25) / 0.75, 0, 1) + 0.12 * up
    is_leaf = mat[fol] == i_leaf
    g = np.where(is_leaf, shade, 1.0)
    cols = np.stack([g, g, g, np.ones_like(g)], axis=1).astype(np.float32)
    ca.data.foreach_set('color', cols.ravel())


def _leaf_templates(me, count=240, seed=3):
    """Single leaves cut from the decimated crown: (vertices about the leaf's centre, faces, corner UVs, normal)."""
    mask = np.ones(len(me.polygons), bool)
    comp, lv, starts, totals = _components(me, mask)
    ids = np.unique(comp)
    rng = random.Random(seed)
    chosen = set(rng.sample(list(ids), min(count, len(ids))))
    uv = me.uv_layers.active.data if me.uv_layers else None
    by = {}
    for p in me.polygons:
        c = comp[p.index]
        if c in chosen:
            by.setdefault(c, []).append(p)
    out = []
    for c, polys in by.items():
        vids = sorted({v for p in polys for v in p.vertices})
        if len(vids) < 3:
            continue
        local = {v: i for i, v in enumerate(vids)}
        pts = [me.vertices[v].co.copy() for v in vids]
        cen = sum(pts, Vector()) / len(pts)
        n = sum((p.normal for p in polys), Vector())
        if n.length < 1e-6:
            continue
        faces, uvs = [], []
        for p in polys:
            faces.append([local[v] for v in p.vertices])
            uvs.append([tuple(uv[li].uv) for li in p.loop_indices] if uv else [(0, 0)] * len(p.vertices))
        out.append(([q - cen for q in pts], faces, uvs, n.normalized()))
    return out


# ------------------------------------------------------------------------------------------------ bushes
def leaf_bush(name, x, y, r, seed, height=None, n_leaves=None):
    """A bush of real leaves (from Island Tree 02) on a dome round (x, y), over a dark green core."""
    _, templates = game_tree()
    rnd = random.Random(seed)
    h = height or r * 1.5
    z0 = ground_z(x, y)
    centre = Vector((x, y, z0 + h * 0.42))
    rx, ry, rz = r, r * rnd.uniform(0.85, 1.0), h * 0.55
    n_leaves = n_leaves or int(520 * (r / 0.55) ** 2)
    verts, faces, uvs, cols = [], [], [], []
    for k in range(n_leaves):
        # a point on the dome, more of them near the surface; none below the ground
        while True:
            d = Vector((rnd.gauss(0, 1), rnd.gauss(0, 1), abs(rnd.gauss(0, 1)) * 0.9 - 0.15))
            if d.length > 1e-3:
                d.normalize()
                break
        depth = 0.62 + 0.38 * (rnd.random() ** 0.45)
        p = centre + Vector((d.x * rx, d.y * ry, d.z * rz)) * depth
        p.z = max(p.z, z0 + 0.04)
        out = Vector((d.x / rx, d.y / ry, d.z / rz)).normalized()
        tv, tf, tuv, tn = templates[rnd.randrange(len(templates))]
        q = tn.rotation_difference(out)
        rot = (Matrix.Rotation(rnd.uniform(0, math.tau), 3, out) @ q.to_matrix()
               @ Matrix.Rotation(rnd.uniform(-0.5, 0.5), 3, 'X'))
        s = rnd.uniform(0.85, 1.3)
        base = len(verts)
        verts += [p + rot @ (v * s) for v in tv]
        shade = 0.42 + 0.5 * ((depth - 0.62) / 0.38) * (0.75 + 0.25 * max(0.0, d.z))
        for f, fuv in zip(tf, tuv):
            faces.append([base + i for i in f])
            uvs.append(fuv)
            cols.append(shade)
    me = bpy.data.meshes.new(name)
    me.from_pydata([tuple(v) for v in verts], [], faces)
    me.uv_layers.new(name='UVMap')
    me.color_attributes.new('Col', 'BYTE_COLOR', 'CORNER')
    uvl = me.uv_layers['UVMap']
    ca = me.color_attributes['Col']
    for poly, fuv, sh in zip(me.polygons, uvs, cols):
        for li, u in zip(poly.loop_indices, fuv):
            uvl.data[li].uv = u
            ca.data[li].color = (sh, sh * 1.02, sh * 0.96, 1.0)
    me.color_attributes.active_color = ca
    for poly in me.polygons:
        poly.use_smooth = True
    me.materials.append(bpy.data.materials['PH_TreeLeaves'])
    o = bpy.data.objects.new(name, me)
    dio.collection().objects.link(o)
    core = dio.blob(name + '_Core', 1.0, (x, y, z0 + h * 0.36), '#3b5a2a', subdiv=2, noise=0.1, mat='DIO_Foliage',
                    seed=seed, scale=(rx * 0.78, ry * 0.78, rz * 0.72))
    return [o, core]


# ------------------------------------------------------------------------------------------------ flowers, ferns
SPECIES = {
    'gazania': ('flower_gazania', ['flower_gazania_%s' % c for c in 'abcdefg']),
    'periwinkle': ('periwinkle_plant', ['periwinkle_plant_0%d' % k for k in (3, 4, 5, 6)]),
    'celandine': ('celandine_01', ['celandine_01_%s' % c for c in 'abde']),
    'dandelion': ('dandelion_01', ['dandelion_01_%s' % c for c in 'cde']),
}


def flower_patch(name, x, y, species, seed, count=None, spread=0.45, scale=2.0):
    """A patch of one kind of flower round (x, y): Poly Haven plants, turned and sized at random."""
    asset, keys = SPECIES[species]
    lib = library(asset)
    rnd = random.Random(seed)
    out = []
    for k in range(count or rnd.randint(4, 7)):
        a, d = rnd.uniform(0, math.tau), spread * math.sqrt(rnd.random())
        fx, fy = x + math.cos(a) * d, y + math.sin(a) * d
        me = lib[rnd.choice(keys)]
        s = scale * rnd.uniform(0.8, 1.2)
        out.append(place(me, '%s_%d' % (name, k), (fx, fy, ground_z(fx, fy) - 0.01 - lowest_z(me) * s),
                         rnd.uniform(0, math.tau), s))
    return out


def fern(name, x, y, seed, scale=1.0):
    lib = library('fern_02')
    rnd = random.Random(seed)
    me = lib[rnd.choice(['fern_02_a', 'fern_02_b', 'fern_02_c', 'fern_02_d'])]
    s = scale * rnd.uniform(0.85, 1.15)
    return place(me, name, (x, y, ground_z(x, y) - 0.02 - lowest_z(me) * s), rnd.uniform(0, math.tau), s)


def potted(name, key_asset, key, loc, size):
    """A plant standing in a pot whose soil top is at loc, sized so its crown is about `size` across."""
    me = library(key_asset)[key]
    xs = [v.co.x for v in me.vertices]
    ys = [v.co.y for v in me.vertices]
    span = max(max(xs) - min(xs), max(ys) - min(ys), 1e-3)
    s = size / span
    x, y, z = loc
    return place(me, name, (x, y, z - lowest_z(me) * s - 0.01), 0.7, s)


# ------------------------------------------------------------------------------------------------ rocks
ROCKS = ['rock_moss_set_01_rock0%d' % k for k in range(1, 7)]


def moss_rock(name, loc, size, seed, sink=0.25, flat=1.0, yaw=None, along=None):
    """One of Rock Moss Set 01's six rocks, scaled so its longest side is `size`, sunk `sink` of its height. `along` (an
    angle, radians) turns the rock so its long side runs that way (the pond's rim, 3 Dec 2026), instead of `yaw`."""
    rnd = random.Random(seed)
    me = library('rock_moss_set_01')[ROCKS[seed % len(ROCKS)]]
    xs = [v.co.x for v in me.vertices]
    ys = [v.co.y for v in me.vertices]
    zs = [v.co.z for v in me.vertices]
    span_x, span_y = max(xs) - min(xs), max(ys) - min(ys)
    span = max(span_x, span_y)
    s = size / span
    hgt = (max(zs) - min(zs)) * s * flat
    x, y, z = loc
    if along is not None:
        # the long side is the model's x or y: turn that one onto `along`, give or take a little
        yaw = along - (0.0 if span_x >= span_y else math.pi / 2) + rnd.uniform(-0.15, 0.15)
    return place(me, name, (x, y, z - min(zs) * s * flat - hgt * sink), rnd.uniform(0, math.tau) if yaw is None else yaw,
                 (s, s, s * flat))


# ------------------------------------------------------------------------------------------------ grass
def grass(name, isl, outline, count, seed, avoid, blades=(9, 14)):
    """Tufts of thin grass blades: each blade tapers to a point and curves over, darker at the root. One-sided (the
    Unity material draws both sides), about 5 triangles a blade."""
    rnd = random.Random(seed)
    cx, cy = isl['c']
    base_cols = [lin(h) for h in ('#55702f', '#4d6a2c', '#5f7a33')]
    tip_cols = [lin(h) for h in ('#b9cf6c', '#a9c862', '#cfd77c', '#c2c56d')]
    v, f, cols = [], [], []
    placed = tries = 0
    while placed < count and tries < count * 30:
        tries += 1
        a = rnd.uniform(0, math.tau)
        d = math.sqrt(rnd.random()) * 0.94
        ox, oy = outline(isl, a)
        x, y = cx + (ox - cx) * d, cy + (oy - cy) * d
        if any(math.hypot(x - ax, y - ay) < ar for (ax, ay, ar) in avoid):
            continue
        z = ground_z(x, y)
        tip = tip_cols[rnd.randrange(len(tip_cols))]
        root = base_cols[rnd.randrange(len(base_cols))]
        tall = rnd.uniform(0.75, 1.25)
        for b in range(rnd.randint(*blades)):
            ang = rnd.uniform(0, math.tau)
            r0 = rnd.uniform(0.0, 0.07)
            bx, by = x + math.cos(ang) * r0, y + math.sin(ang) * r0
            h = rnd.uniform(0.12, 0.3) * tall
            w = rnd.uniform(0.008, 0.014)
            lean = rnd.uniform(0.25, 0.9)                          # how far it curves over, relative to its height
            lean_dir = Vector((math.cos(ang + rnd.uniform(-0.6, 0.6)), math.sin(ang + rnd.uniform(-0.6, 0.6)), 0))
            face_dir = Vector((-lean_dir.y, lean_dir.x, 0))       # the blade's width is across its lean
            segs = 3
            i0 = len(v)
            for s in range(segs + 1):
                t = s / segs
                c = Vector((bx, by, z - 0.01)) + Vector((0, 0, h * t)) + lean_dir * (lean * h * t * t)
                half = w * (1 - t) ** 0.8
                if s < segs:
                    v += [c - face_dir * half, c + face_dir * half]
                    col = [root[i] + (tip[i] - root[i]) * t for i in range(3)] + [1.0]
                    cols += [col, col]
                else:
                    v.append(c)
                    cols.append(list(tip[:3]) + [1.0])
            for s in range(segs - 1):
                q = i0 + 2 * s
                f.append((q, q + 1, q + 3, q + 2))
            q = i0 + 2 * (segs - 1)
            f.append((q, q + 1, q + 2))
        placed += 1
    me = bpy.data.meshes.new(name)
    me.from_pydata([tuple(p) for p in v], [], f)
    me.color_attributes.new('Col', 'BYTE_COLOR', 'CORNER')
    ca = me.color_attributes['Col']
    for poly in me.polygons:
        for li in poly.loop_indices:
            ca.data[li].color = cols[me.loops[li].vertex_index]
    me.color_attributes.active_color = ca
    me.materials.append(dio.material('DIO_Grass'))
    o = bpy.data.objects.new(name, me)
    dio.collection().objects.link(o)
    return o


# ------------------------------------------------------------------------------------------------ the trail
def _catmull(pts, n):
    out = []
    P = [pts[0]] + list(pts) + [pts[-1]]
    for i in range(1, len(P) - 2):
        p0, p1, p2, p3 = P[i - 1], P[i], P[i + 1], P[i + 2]
        for k in range(n):
            t = k / n
            out.append(0.5 * ((2 * p1) + (-p0 + p2) * t + (2 * p0 - 5 * p1 + 4 * p2 - p3) * t * t
                              + (-p0 + 3 * p1 - 3 * p2 + p3) * t * t * t))
    out.append(pts[-1])
    return out


def trail(name, control, width=1.05, seed=1, lift=0.022, step=0.22):
    """A worn trail of Poly Haven's Rocky Trail picture laid on the grass: a strip that follows the ground, opaque in
    the middle and fading out over its edges (vertex alpha, SKY_Trail is see-through in Unity), with ragged edges."""
    rnd = random.Random(seed)
    ctrl = [Vector((x, y, 0)) for x, y in control]
    length = sum((ctrl[i + 1] - ctrl[i]).length for i in range(len(ctrl) - 1))
    pts = _catmull(ctrl, max(2, int(length / step / (len(ctrl) - 1))))
    across = [-1.0, -0.72, -0.42, 0.0, 0.42, 0.72, 1.0]
    v, f, alpha = [], [], []
    phase = [rnd.uniform(0, math.tau) for _ in range(4)]
    s_acc = 0.0
    for i, p in enumerate(pts):
        if i:
            s_acc += (p - pts[i - 1]).length
        t = (pts[min(i + 1, len(pts) - 1)] - pts[max(i - 1, 0)])
        t.z = 0
        t.normalize()
        side = Vector((-t.y, t.x, 0))
        # the width breathes along the trail, each edge on its own
        wl = width * 0.5 * (1 + 0.16 * math.sin(s_acc * 2.1 + phase[0]) + 0.08 * math.sin(s_acc * 5.3 + phase[1]))
        wr = width * 0.5 * (1 + 0.16 * math.sin(s_acc * 1.7 + phase[2]) + 0.08 * math.sin(s_acc * 4.7 + phase[3]))
        # the two ends fade out over 0.7 m
        ends = min(1.0, s_acc / 0.7, max(0.0, length - s_acc) / 0.7)
        for a in across:
            q = p + side * (a * (wr if a > 0 else wl))
            q.z = ground_z(q.x, q.y) + lift
            v.append(q)
            edge = abs(a)
            al = 1.0 if edge < 0.45 else (0.55 if edge < 0.8 else 0.0)
            alpha.append(al * ends)
        if i:
            b = (i - 1) * len(across)
            for j in range(len(across) - 1):
                # wound so the faces point up (3 Dec 2026: the first order pointed them down; Blender drew them, Unity
                # culled them and the trail could not be seen in the game)
                f.append((b + j, b + len(across) + j, b + len(across) + j + 1, b + j + 1))
    me = bpy.data.meshes.new(name)
    me.from_pydata([tuple(q) for q in v], [], f)
    me.uv_layers.new(name='UVMap')
    me.color_attributes.new('Col', 'BYTE_COLOR', 'CORNER')
    uv = me.uv_layers['UVMap']
    ca = me.color_attributes['Col']
    tone = lin('#fbf3ea')
    for poly in me.polygons:
        for li in poly.loop_indices:
            vi = me.loops[li].vertex_index
            q = v[vi]
            uv.data[li].uv = (q.x / 1.6, q.y / 1.6)
            ca.data[li].color = (tone[0], tone[1], tone[2], alpha[vi])
    me.color_attributes.active_color = ca
    for poly in me.polygons:
        poly.use_smooth = True
    o = bpy.data.objects.new(name, me)
    dio.collection().objects.link(o)
    return o


# ------------------------------------------------------------------------------------------------ lanterns
def lantern(base, idx, facing):
    """Poly Haven's Wooden Lantern 01 (frame, door, handle), 1.3 times its real size, on a post cap at `base`, its
    door turned to `facing` (radians, the way the door looks); a candle and a flame glow inside."""
    lib = library('wooden_lantern_01')
    s = 1.3
    x, y, z = base
    z0 = min(lowest_z(lib[k]) for k in lib)
    yaw = facing + math.pi / 2   # the door faces -Y in the model
    out = []
    for key, me in lib.items():
        out.append(place(me, 'Lantern%d_%s' % (idx, key.replace('wooden_lantern_01', 'Body').strip('_')),
                         (x, y, z - z0 * s), yaw, s))
    out.append(dio.cyl('Lantern%d_Candle' % idx, 0.032, 0.11, (x, y, z + 0.05 * s + 0.055), '#f4ead6', verts=12, bevel=0.004))
    out.append(dio.blob('Lantern%d_Flame' % idx, 0.022, (x, y, z + 0.05 * s + 0.135), '#ffd27a', subdiv=2, noise=0.0,
                        mat='DIO_Glow', seed=idx, scale=(1, 1, 1.9)))
    return out
