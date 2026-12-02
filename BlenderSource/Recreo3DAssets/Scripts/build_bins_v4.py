"""Bins v4 (28 Nov 2026), after the developer's look at the v3 bins: "The bin lid look ugly and the trash is clipping,
can't you replicate this bin lid design?" (two photos of real Malaysian wheelie bins, lids in the body's colour), then
"The dirty smudging (the brown thing) look ugly apply the blender skills and make the litter detailed, increase the
triangle limit."

Run in Blender on recreo_bins_v4.blend (a copy of recreo_bins_v3.blend; v3 and its script are never changed):
    exec(open(r"D:/Recreo/Recreo/BlenderSource/Recreo3DAssets/Scripts/build_bins_v4.py", encoding='utf-8').read())
    build_all()            # lids, grime textures, full-bin rubbish (safe to run again)
    export_all()           # FBX/Bins_v4/Bin_<NAME>[_Dirty|_Full].fbx and Textures/BinGrime_<NAME>.png
It uses build_bins_v3.py's helpers (loaded without running its build) and the town litter (Town/build_town_props.py).

What v4 changes, per bin (NAME = PAPER, PLASTIC_METAL, GLASS, GENERAL):
- The lid, like the photos and in the body's colour: a plate with rounded corners and a chamfered top edge, a deep skirt
  round the front and sides with a step out near its bottom (sweeping up to the hinge at the back), a raised panel on
  top, a finger tab at the front and two carry loops at the back corners. <NAME>_Lid, _LidTop and _LidGrip keep their
  names and their parent <NAME>_LidHinge (the game finds the hinge by name); the loops are <NAME>_V4_LidLoopL/R.
  The v3 lid rims (<NAME>_V3_LidRim*) are removed.
- Dirt: the v3 flat brown shapes (<NAME>_Dirt_*) are removed. The Dirty and Full versions instead carry a baked grime
  texture on the body and lid (BinGrime_<NAME>.png, material Bin_<NAME>_Grime): the blender-texturing skill's layer
  stack (base -> scuffs -> stains -> streaks under the rim -> grime at the base -> dust on top -> breakup noise), each
  layer a physical cause times noise, baked from a procedural material with Cycles (the game's toon shaders read a
  texture, not vertex colours). The clean version keeps the flat body colour.
- Full: a black liner folded over the rim, and detailed rubbish (the town's litter builders: cans with ring-pulls, PET
  bottles, crumpled paper, curled sheets, corrugated board, glass bottles and jars, bin bags with twisted necks, a
  polystyrene food box), their vertex colours turned into flat materials. The lid rests FULL_LID_DEG open and every
  piece is kept under it (a ray-cast stack, then a check against the lid's underside), so nothing passes through.
  Budget: about FULL_TRIS triangles of rubbish per bin.
"""
import bpy, bmesh, math, random, sys, os, importlib.util
from mathutils import Vector, Matrix

ROOT = r"D:/Recreo/Recreo/BlenderSource/Recreo3DAssets/"
UNITY_BINS = r"D:/Recreo/Recreo/Assets/_Project/Art/Models/Bins/"
NAMES = ['PAPER', 'PLASTIC_METAL', 'GLASS', 'GENERAL']
FULL_LID_DEG = 30.0          # the full bin's lid rests this far open on its rubbish (v3: 20, and the rubbish clipped)
FULL_TRIS = 24000            # rubbish triangles per full bin (v3: about 600)
GRIME_RES = 1024


def _defs(path, name):
    """A script's definitions without its build block (everything before its last top-level `if True:`)."""
    src = open(path, encoding='utf-8').read()
    cut = src.rfind('\nif True:')
    ns = {'__name__': name, '__file__': path}
    exec(compile(src[:cut] if cut > 0 else src, path, 'exec'), ns)
    return ns


v3 = _defs(ROOT + "Scripts/build_bins_v3.py", 'bins_v3')
dio = v3['dio']
flat_material, adopt, part = v3['flat_material'], v3['adopt'], v3['part']


# ---------------------------------------------------------------- small helpers
def smoothstep(a, b, x):
    t = max(0.0, min(1.0, (x - a) / (b - a)))
    return t * t * (3 - 2 * t)


def world_verts(obj):
    dg = bpy.context.evaluated_depsgraph_get()
    ev = obj.evaluated_get(dg)
    me = ev.to_mesh()
    out = [obj.matrix_world @ v.co for v in me.vertices]
    ev.to_mesh_clear()
    return out


def frame(name):
    """The bin's measurements in world space: its middle X0, the body's top outline, the hinge."""
    root = bpy.data.objects['Bin_' + name]
    body = part(name, 'Body')
    vs = world_verts(body)
    ztop = max(v.z for v in vs)
    top = [v for v in vs if v.z > ztop - 0.02]
    X0 = (min(v.x for v in vs) + max(v.x for v in vs)) / 2
    hinge = part(name, 'LidHinge').matrix_world.translation.copy()
    return dict(name=name, root=root, X0=X0, hx=max(abs(v.x - X0) for v in top), yf=min(v.y for v in top),
                yb=max(v.y for v in top), ztop=ztop, zbot=min(v.z for v in vs), hinge=hinge)


def rr_pts(cx, cy, hx, hy, r, n=6):
    """A rounded rectangle as points (x, y), counter-clockwise from the front-right corner; 4 (n + 1) points."""
    r = max(0.002, min(r, hx - 0.001, hy - 0.001))
    out = []
    for (ox, oy, a0) in ((hx - r, -hy + r, -90), (hx - r, hy - r, 0), (-hx + r, hy - r, 90), (-hx + r, -hy + r, 180)):
        for k in range(n + 1):
            a = math.radians(a0 + 90 * k / n)
            out.append((cx + ox + math.cos(a) * r, cy + oy + math.sin(a) * r))
    return out


def sweep(cx, cy, hx, hy, r, rings, n=6, adjust=None):
    """A closed solid: rounded rectangles (hx + outset, hy + outset, r + outset) at heights z, for each (outset, z) in
    `rings`, joined in order; the first and the last ring are capped. adjust(k, x, y, z) -> z can move ring k's
    vertices (the lid's skirt sweeping up at the back). Returns a bmesh in world space."""
    bm = bmesh.new()
    loops = []
    for k, (o, z) in enumerate(rings):
        loop = []
        for x, y in rr_pts(cx, cy, hx + o, hy + o, r + o, n):
            zz = adjust(k, x, y, z) if adjust else z
            loop.append(bm.verts.new((x, y, zz)))
        loops.append(loop)
    m = len(loops[0])
    for a, b in zip(loops, loops[1:]):
        for i in range(m):
            j = (i + 1) % m
            bm.faces.new((a[i], a[j], b[j], b[i]))
    bm.faces.new(loops[0])
    bm.faces.new(list(reversed(loops[-1])))
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    return bm


def set_mesh(obj, bm, material, sharp_deg=35):
    """Gives `obj` the world-space bmesh as its mesh (in its own space), one material, smooth with sharp edges."""
    inv = obj.matrix_world.inverted()
    for v in bm.verts:
        v.co = inv @ v.co
    me = bpy.data.meshes.new(obj.name)
    bm.to_mesh(me); bm.free()
    for p in me.polygons:
        p.use_smooth = True
    me.set_sharp_from_angle(angle=math.radians(sharp_deg))
    me.materials.append(material)
    old = obj.data
    obj.data = me
    if old.users == 0:
        bpy.data.meshes.remove(old)
    for m in list(obj.modifiers):
        obj.modifiers.remove(m)
    return obj


def keep_world_parent(obj, parent):
    w = obj.matrix_world.copy()
    obj.parent = parent
    obj.matrix_parent_inverse = parent.matrix_world.inverted()
    obj.matrix_world = w


def remove(objs):
    for o in list(objs):
        bpy.data.objects.remove(o, do_unlink=True)


def apply_modifiers(obj):
    """Makes the modifiers real (the body's solidify and bevel), so the mesh can be unwrapped and baked as it is."""
    if not obj.modifiers:
        return
    if obj.data.users > 1:
        obj.data = obj.data.copy()
    dio.select_only(obj)
    bpy.ops.object.convert(target='MESH')


# ---------------------------------------------------------------- the lid (the developer's photos)
def build_lid(name):
    f = frame(name)
    X0, hx, yf, yb, hinge = f['X0'], f['hx'], f['yf'], f['yb'], f['hinge']
    body_mat = bpy.data.materials['Bin_' + name + '_Body']
    root, hinge_obj = f['root'], part(name, 'LidHinge')
    remove(o for o in bpy.data.objects if o.name.startswith(name + '_V3_LidRim') or o.name.startswith(name + '_V4_Lid'))
    Z0 = hinge.z                                   # the lid's underside, on the body's rim
    ZT = Z0 + 0.026                                # the plate's top
    ZS = Z0 - 0.016                                # the step out near the skirt's bottom
    ZB = Z0 - 0.05                                 # the skirt's bottom edge
    front = yf - 0.03                              # the lid overhangs the body's front ...
    back = hinge.y + 0.004                         # ... and ends at the hinge
    HX, HY, cy = hx + 0.026, (back - front) / 2, (back + front) / 2
    R = 0.03

    def up_at_back(k, x, y, z):
        """Rings below the plate rise towards the hinge, so the skirt clears the hinge when the lid swings open."""
        if k < 2 or k > 5:
            return z
        s = smoothstep(yb - 0.14, yb - 0.02, y)
        target = {2: Z0 + 0.004, 3: Z0 + 0.001, 4: Z0 - 0.005, 5: Z0 - 0.005}[k]
        return z + (target - z) * s if z < target else z

    shell = sweep(X0, cy, HX, HY, R, [(-0.008, ZT), (0.0, ZT - 0.006), (0.0, ZS + 0.003), (0.007, ZS), (0.007, ZB),
                                      (-0.013, ZB), (-0.013, Z0)], n=6, adjust=up_at_back)
    set_mesh(part(name, 'Lid'), shell, body_mat)

    # the raised panel on top, towards the front (it leaves the back strip free for the hinge and the loops)
    p_front, p_back = front + 0.055, back - 0.17
    panel = sweep(X0, (p_front + p_back) / 2, HX - 0.058, (p_back - p_front) / 2, 0.035,
                  [(0.0, ZT - 0.003), (0.0, ZT + 0.003), (-0.012, ZT + 0.019)], n=6)
    set_mesh(part(name, 'LidTop'), panel, body_mat)

    # a finger tab under the front of the skirt
    tab = sweep(X0, front - 0.007 - 0.004, 0.075, 0.016, 0.01, [(0.0, ZB - 0.005), (0.0, ZB + 0.013)], n=4)
    set_mesh(part(name, 'LidGrip'), tab, body_mat)

    # two carry loops at the back corners (the 120 l bins in the first photo)
    for s, tag in ((-1, 'L'), (1, 'R')):
        x = X0 + s * (HX - 0.052)
        y0, y1 = back - 0.165, back - 0.05
        pts = []
        for k in range(11):
            t = k / 10
            a = math.pi * t
            pts.append(Vector((x, y0 + (y1 - y0) * (1 - math.cos(a)) / 2, ZT - 0.005 + 0.036 * math.sin(a))))
        loop = dio.tube(f'{name}_V4_LidLoop{tag}', pts, 0.0105, '#ffffff', smooth=True, sides=12)
        adopt(loop, root, body_mat)
        keep_world_parent(loop, hinge_obj)
    return dict(Z0=Z0, ZT=ZT, front=front, back=back, HX=HX)


# ---------------------------------------------------------------- grime (the blender-texturing layer stack, baked)
GRIME_PARTS = ('Body', 'Lid', 'LidTop', 'LidGrip', 'V4_LidLoopL', 'V4_LidLoopR')


def grime_parts(name):
    return [part(name, p) for p in GRIME_PARTS]


def body_colour(name):
    b = next(n for n in bpy.data.materials['Bin_' + name + '_Body'].node_tree.nodes if n.type == 'BSDF_PRINCIPLED')
    return tuple(b.inputs['Base Color'].default_value[:3]), b.inputs['Roughness'].default_value


def grime_bake_material(name, f):
    """The procedural look that is baked: the body's colour, then one layer per physical cause, each a mask times noise
    (base -> breakup -> stains -> streaks under the rim -> scuffs low down -> grime in the corners -> grime at the base
    -> grime inside -> dust on what faces up). Colours are darker or lighter versions of the body's own colour, so the
    dirt reads as weathered plastic, not as brown paint. Coordinates are the bin root's own space (lid closed)."""
    C, _ = body_colour(name)
    lin = lambda k, add: tuple(c * k + a for c, a in zip(C, add)) + (1.0,)
    G = lin(0.22, (0.030, 0.028, 0.022))          # grime: the body colour, very dark and a little warm
    S = lin(0.50, (0.010, 0.009, 0.007))          # streaks running down from the rim
    T = lin(0.62, (0.020, 0.018, 0.012))          # old stains
    K = lin(0.60, (0.160, 0.160, 0.155))          # scuffs: scratched plastic goes pale
    D = (0.30, 0.285, 0.25, 1.0)                  # dust
    m = bpy.data.materials.get(f'Bin_{name}_GrimeBake') or bpy.data.materials.new(f'Bin_{name}_GrimeBake')
    m.use_nodes = True
    nt = m.node_tree
    nt.nodes.clear()
    L = nt.links.new
    seed = (sum(map(ord, name)) % 97) * 0.37
    x_at = [0]

    def node(typ, **props):
        n = nt.nodes.new(typ)
        n.location = (x_at[0], 0)
        x_at[0] += 180
        for k, v in props.items():
            setattr(n, k, v)
        return n

    def feed(sock, val):
        if isinstance(val, (int, float)):
            sock.default_value = val
        elif isinstance(val, tuple):
            sock.default_value = val
        else:
            L(val, sock)

    def sock(n, ident, out=False):
        return next(s for s in (n.outputs if out else n.inputs) if s.identifier == ident)

    tc = node('ShaderNodeTexCoord')
    tc.object = f['root']
    P = tc.outputs['Object']
    geo = node('ShaderNodeNewGeometry')
    N = geo.outputs['Normal']
    sep = node('ShaderNodeSeparateXYZ'); L(P, sep.inputs[0])
    sepn = node('ShaderNodeSeparateXYZ'); L(N, sepn.inputs[0])
    z, nz = sep.outputs['Z'], sepn.outputs['Z']
    zbot, ztop = f['zbot'], f['ztop']

    def noise(scale, detail=6.0, rough=0.55, stretch=None):
        src = P
        if stretch:
            mp = node('ShaderNodeMapping')
            mp.inputs['Scale'].default_value = stretch
            L(P, mp.inputs['Vector'])
            src = mp.outputs['Vector']
        nn = node('ShaderNodeTexNoise', noise_dimensions='4D')
        L(src, nn.inputs['Vector'])
        nn.inputs['W'].default_value = seed
        nn.inputs['Scale'].default_value = scale
        nn.inputs['Detail'].default_value = detail
        nn.inputs['Roughness'].default_value = rough
        return nn.outputs['Fac']

    def rng(val, a, b, c=0.0, d=1.0, smooth=True):
        mr = node('ShaderNodeMapRange', interpolation_type='SMOOTHSTEP' if smooth else 'LINEAR', clamp=True)
        feed(mr.inputs['Value'], val)
        mr.inputs['From Min'].default_value, mr.inputs['From Max'].default_value = a, b
        mr.inputs['To Min'].default_value, mr.inputs['To Max'].default_value = c, d
        return mr.outputs['Result']

    def mul(*vals):
        out = vals[0]
        for v in vals[1:]:
            mm = node('ShaderNodeMath', operation='MULTIPLY', use_clamp=True)
            feed(mm.inputs[0], out); feed(mm.inputs[1], v)
            out = mm.outputs['Value']
        return out

    def mix(a, b, fac):
        mx = node('ShaderNodeMix', data_type='RGBA', blend_type='MIX', clamp_factor=True)
        feed(sock(mx, 'Factor_Float'), fac); feed(sock(mx, 'A_Color'), a); feed(sock(mx, 'B_Color'), b)
        return sock(mx, 'Result_Color', out=True)

    absz = node('ShaderNodeMath', operation='ABSOLUTE'); L(nz, absz.inputs[0])
    side = rng(absz.outputs['Value'], 0.35, 0.65, 1.0, 0.0)
    up = rng(nz, 0.55, 0.9)
    n_low = noise(3.5, 6.0, 0.6)
    n_mid = noise(12.0, 8.0, 0.6)

    def madd(a, b, c):
        mm = node('ShaderNodeMath', operation='MULTIPLY_ADD')
        feed(mm.inputs[0], a); feed(mm.inputs[1], b); feed(mm.inputs[2], c)
        return mm.outputs['Value']

    col = mix(tuple(c * 0.93 for c in C) + (1.0,), tuple(c * 1.07 for c in C) + (1.0,), n_low)          # breakup
    col = mix(col, T, mul(rng(noise(2.2, 10.0, 0.65), 0.6, 0.72), 0.28))                              # stains
    # streaks: thin dark runs from under the rim, each column its own length (z pushed by a second streak noise)
    run_len = noise(1.6, 2.0, 0.5, stretch=(9.0, 9.0, 0.6))
    streaks = mul(rng(noise(1.0, 3.0, 0.5, stretch=(40.0, 40.0, 1.0)), 0.5, 0.62),
                  rng(madd(run_len, 0.45, z), ztop - 0.35, ztop + 0.12), side, 0.6)
    col = mix(col, S, streaks)                                                                         # streaks
    scuffs = mul(rng(noise(1.0, 2.0, 0.5, stretch=(3.0, 3.0, 70.0)), 0.66, 0.72),
                 rng(z, zbot + 0.15, zbot + 0.6, 1.0, 0.25), rng(n_mid, 0.35, 0.65), side, 0.35)
    col = mix(col, K, scuffs)                                                                          # scuffs
    ao = node('ShaderNodeAmbientOcclusion', samples=16, inside=False, only_local=False)
    ao.inputs['Distance'].default_value = 0.07
    col = mix(col, G, mul(rng(ao.outputs['AO'], 0.35, 0.95, 1.0, 0.0), 0.55))                         # corners
    # grime at the base: an uneven tide line (z pushed by the low noise), darkest at the bottom
    col = mix(col, G, mul(rng(madd(n_low, 0.2, z), zbot + 0.12, zbot + 0.42, 1.0, 0.0), 0.7))         # base
    # splashes: small dark spots thrown up from the ground
    vor = node('ShaderNodeTexVoronoi', voronoi_dimensions='4D', feature='F1')
    L(P, vor.inputs['Vector'])
    vor.inputs['W'].default_value = seed
    vor.inputs['Scale'].default_value = 45.0
    spots = mul(rng(vor.outputs['Distance'], 0.07, 0.15, 1.0, 0.0), rng(z, zbot + 0.12, zbot + 0.45, 1.0, 0.0),
                rng(n_mid, 0.42, 0.58), side, 0.5)
    col = mix(col, G, spots)                                                                           # splashes
    # inside the bin: the walls whose normal points towards the bin's middle
    rel = node('ShaderNodeVectorMath', operation='SUBTRACT'); L(P, rel.inputs[0])
    rel.inputs[1].default_value = (f['X0'] - f['root'].matrix_world.translation.x, (f['yf'] + f['yb']) / 2, 0.0)
    flat = node('ShaderNodeVectorMath', operation='MULTIPLY'); L(rel.outputs['Vector'], flat.inputs[0])
    flat.inputs[1].default_value = (1.0, 1.0, 0.0)
    dot = node('ShaderNodeVectorMath', operation='DOT_PRODUCT'); L(flat.outputs['Vector'], dot.inputs[0]); L(N, dot.inputs[1])
    inside = rng(dot.outputs['Value'], -0.004, 0.004, 1.0, 0.0, smooth=False)
    col = mix(col, lin(0.35, (0.02, 0.018, 0.014)), mul(inside, rng(n_low, 0.2, 0.8, 0.45, 0.8)))     # inside
    col = mix(col, D, mul(up, rng(noise(30.0, 4.0, 0.5), 0.3, 0.7, 0.4, 1.0), 0.14))                # dust: a fine film
    em = node('ShaderNodeEmission'); L(col, em.inputs['Color'])
    out = node('ShaderNodeOutputMaterial'); L(em.outputs['Emission'], out.inputs['Surface'])
    return m


def unwrap_together(objs):
    """One UV layout for all of objs (they share one texture): smart project, equal texel density, packed."""
    for o in bpy.data.objects:
        o.select_set(False)
    for o in objs:
        o.hide_set(False)
        o.select_set(True)
        for uv in list(o.data.uv_layers):
            o.data.uv_layers.remove(uv)
        o.data.uv_layers.new(name='UVMap')
    bpy.context.view_layer.objects.active = objs[0]
    bpy.ops.object.mode_set(mode='EDIT')
    bpy.ops.mesh.select_all(action='SELECT')
    bpy.ops.uv.smart_project(angle_limit=math.radians(60), island_margin=0.004, scale_to_bounds=False)
    bpy.ops.uv.average_islands_scale()
    bpy.ops.uv.pack_islands(rotate=True, margin=0.004)
    bpy.ops.object.mode_set(mode='OBJECT')


def bake_grime(name):
    """Bakes the bin's grime into Textures/BinGrime_<NAME>.png and makes the material Bin_<NAME>_Grime from it
    (white base colour times the picture, the body's roughness). Removes the v3 flat dirt shapes."""
    remove(o for o in bpy.data.objects if o.name.startswith(name + '_Dirt_'))
    f = frame(name)
    f['root']['lid_open'] = 0.0
    bpy.context.view_layer.update()
    objs = grime_parts(name)
    apply_modifiers(objs[0])
    unwrap_together(objs)
    img_name = f'BinGrime_{name}'
    img = bpy.data.images.get(img_name)
    if img is not None:
        bpy.data.images.remove(img)
    img = bpy.data.images.new(img_name, GRIME_RES, GRIME_RES, alpha=False)
    bake = grime_bake_material(name, f)
    tex = bake.node_tree.nodes.new('ShaderNodeTexImage')
    tex.image = img
    bake.node_tree.nodes.active = tex
    saved = []
    for o in objs:
        saved.append((o, list(o.data.materials)))
        o.data.materials.clear()
        o.data.materials.append(bake)
    sc = bpy.context.scene
    old_engine = sc.render.engine
    sc.render.engine = 'CYCLES'
    sc.cycles.samples = 16
    sc.render.bake.margin = 8
    sc.render.bake.use_clear = True
    sc.render.bake.target = 'IMAGE_TEXTURES'
    for o in bpy.data.objects:
        o.select_set(False)
    for o in objs:
        o.select_set(True)
    bpy.context.view_layer.objects.active = objs[0]
    bpy.ops.object.bake(type='EMIT')
    path = ROOT + f"Textures/{img_name}.png"
    img.filepath_raw = path
    img.file_format = 'PNG'
    img.save()
    img.source = 'FILE'
    img.filepath = path
    img.reload()
    body_mat = bpy.data.materials['Bin_' + name + '_Body']          # every grime part is in the body's material
    for o, mats in saved:
        o.data.materials.clear()
        o.data.materials.append(body_mat)
    sc.render.engine = old_engine
    _, rough = body_colour(name)
    g = bpy.data.materials.get(f'Bin_{name}_Grime') or bpy.data.materials.new(f'Bin_{name}_Grime')
    g.use_nodes = True
    bsdf = next(n for n in g.node_tree.nodes if n.type == 'BSDF_PRINCIPLED')
    t = next((n for n in g.node_tree.nodes if n.type == 'TEX_IMAGE'), None) or g.node_tree.nodes.new('ShaderNodeTexImage')
    t.image = img
    bsdf.inputs['Base Color'].default_value = (1.0, 1.0, 1.0, 1.0)
    g.node_tree.links.new(t.outputs['Color'], bsdf.inputs['Base Color'])
    bsdf.inputs['Roughness'].default_value = rough
    g.diffuse_color = tuple(body_colour(name)[0]) + (1.0,)
    return path


# ---------------------------------------------------------------- the label (designed in Figma)
LABEL_DEEP = {'PAPER': '#1E73C8', 'PLASTIC_METAL': '#E0700A', 'GLASS': '#7A4E24', 'GENERAL': '#3F444A'}


def build_label(name):
    """The label on the bin's front, from the Figma file "Recreo - Bin labels v4" (components BinLabel/<NAME>,
    exported to Textures/BinLabel_<NAME>.png, 640 x 880, the panel's own proportions; the pictograms are in
    bin_label_svgs.py). The picture now covers the whole label panel (v3: a square on its upper part), and the panel
    takes the label's deep colour, so its edges match the picture's border."""
    label = part(name, 'Label')
    old = part(name, 'Logo')
    if old is not None:
        bpy.data.objects.remove(old, do_unlink=True)
    lf = v3['Face'](label, (0, -1, 0))
    png = ROOT + f"Textures/BinLabel_{name}.png"
    img = bpy.data.images.load(png, check_existing=True)
    img.reload()
    mat = bpy.data.materials.get(f'Bin_{name}_Logo') or bpy.data.materials.new(f'Bin_{name}_Logo')
    mat.use_nodes = True
    nt = mat.node_tree
    bsdf = next(n for n in nt.nodes if n.type == 'BSDF_PRINCIPLED')
    tex = next((n for n in nt.nodes if n.type == 'TEX_IMAGE'), None) or nt.nodes.new('ShaderNodeTexImage')
    tex.image = img
    bsdf.inputs['Base Color'].default_value = (1.0, 1.0, 1.0, 1.0)
    nt.links.new(tex.outputs['Color'], bsdf.inputs['Base Color'])
    bsdf.inputs['Roughness'].default_value = 0.7
    flat_material(f'Bin_{name}_Label', LABEL_DEEP[name], 0.7)
    me = bpy.data.meshes.new(name + '_Logo')
    bm = bmesh.new()
    corners = ((-1, -1), (1, -1), (1, 1), (-1, 1))
    hw, hh = lf.hw - 0.002, lf.hh - 0.002
    f = bm.faces.new([bm.verts.new(lf.at(sx * hw, sy * hh, 0.0012)) for sx, sy in corners])
    uv = bm.loops.layers.uv.new('UVMap')
    for loop, (sx, sy) in zip(f.loops, corners):
        loop[uv].uv = ((sx + 1) / 2, (sy + 1) / 2)
    f.normal_update()
    if f.normal.dot(lf.n) < 0:
        f.normal_flip()
    bm.to_mesh(me); bm.free()
    logo = bpy.data.objects.new(name + '_Logo', me)
    label.users_collection[0].objects.link(logo)
    me.materials.append(mat)
    logo.parent = label
    logo.matrix_parent_inverse = label.matrix_world.inverted()
    return logo.name, round(lf.hw * 2, 3), round(lf.hh * 2, 3)


# ---------------------------------------------------------------- the full bin: liner and detailed rubbish
TOWN_PROPS = r"D:/Recreo/Recreo/BlenderSource/Town/build_town_props.py"
_town = {}
PALETTE_CELLS, PALETTE_CELL_PX = 16, 8            # BinRubbish_Palette.png: 16 x 16 colours, 8 px each (128 x 128)
CANS = (('#c8453b', '#f1f0ea'), ('#2f62b8', '#d8b23a'), ('#3f9a5c', '#f1f0ea'), ('#d8b23a', '#c8453b'), ('#8a2f5a', None),
        ('#e8e6e0', '#2f62b8'))
PET = (('#bfe1e4', '#2f62b8', '#2f62b8'), ('#cfe6c8', '#3f9a5c', '#f1f0ea'), ('#bfe1e4', '#c8453b', '#c8453b'))
LINER = '#1f2124'
PIECE_TRIS = {'Can': 500, 'Bottle': 700, 'Jar': 420, 'Carrier': 700, 'Bag': 3000, 'Food': 900, 'Box': 2200,
              'Bundle': 600, 'Sheet': 300, 'Paper': 120}      # triangles per piece in a full bin


def town():
    """The walkable town's litter builders (Town/build_town_props.py, without its build block)."""
    if not _town:
        _town.update(_defs(TOWN_PROPS, 'town_props'))
    return _town


def glass_bottle(name, colour, label=None):
    d = town()['dio']
    p = [d.lathe(name + '_Glass', [(0, 0.0), (0.026, 0.0), (0.031, 0.005), (0.0315, 0.14), (0.029, 0.163), (0.016, 0.192),
                                   (0.0125, 0.215), (0.0145, 0.218), (0.0145, 0.226), (0.0, 0.226)], colour, segs=32),
         d.cyl(name + '_Cap', 0.0152, 0.007, (0, 0, 0.2275), '#c9a43a', verts=24, bevel=0.001)]
    if label:
        p.append(d.cyl(name + '_Label', 0.0322, 0.07, (0, 0, 0.075), label, verts=32, bevel=0))
    return d.join(p, name, apply=True)


def glass_jar(name, glass, lid, label):
    d = town()['dio']
    p = [d.lathe(name + '_Glass', [(0, 0.0), (0.036, 0.0), (0.041, 0.006), (0.042, 0.085), (0.036, 0.097), (0.035, 0.106),
                                   (0.0, 0.106)], glass, segs=32),
         d.cyl(name + '_Lid', 0.0375, 0.016, (0, 0, 0.112), lid, verts=32, bevel=0.002),
         d.cyl(name + '_Label', 0.0425, 0.05, (0, 0, 0.045), label, verts=32, bevel=0)]
    return d.join(p, name, apply=True)


class low_poly:
    """While building the rubbish, the kit's round shapes use fewer sides (the pieces are small in a bin seen from the
    play field), so they keep their shape instead of being decimated into shards."""
    def __enter__(self):
        T = town()
        d = T['dio']
        self.T, self.d, self.saved = T, d, {k: getattr(d, k) for k in ('lathe', 'cyl', 'torus', 'blob')}
        self.sub = T['subdivide']
        lathe, cyl, torus, blob = (self.saved[k] for k in ('lathe', 'cyl', 'torus', 'blob'))
        d.lathe = lambda *a, segs=40, **kw: lathe(*a, segs=min(segs, 18), **kw)
        d.cyl = lambda *a, verts=32, **kw: cyl(*a, verts=min(verts, 16), **kw)
        d.torus = lambda *a, segs=(36, 12), **kw: torus(*a, segs=(min(segs[0], 14), min(segs[1], 6)), **kw)
        d.blob = lambda *a, subdiv=3, **kw: blob(*a, subdiv=min(subdiv, 2), **kw)
        T['subdivide'] = lambda o, levels=1: o          # no extra subdivision on bags and knots
        return self

    def __exit__(self, *exc):
        for k, v in self.saved.items():
            setattr(self.d, k, v)
        self.T['subdivide'] = self.sub


def recipe(name, rnd):
    """The rubbish for one bin: (object built at the origin, pose). pose: 'up' (standing), 'lie' (on its side),
    'tumble' (any way up), 'flat' (lying flat, tilted a little), 'bag' (a bin bag, upright or slumped)."""
    T = town()
    menu = T['menu']
    out = []
    n = f'{name}_Full_'
    rc = lambda seq: seq[rnd.randrange(len(seq))]
    if name == 'PAPER':
        for k in range(2):
            b = T['as_obj'](menu.cardboard_box(f'{n}Box{k}', size=(rnd.uniform(0.22, 0.3), rnd.uniform(0.16, 0.22), 0.15),
                                               flaps=(rnd.uniform(150, 230), rnd.uniform(100, 200), 120, 140),
                                               contents=('papers', 'carton')[k], seed=11 + k), f'{n}Box{k}')
            out.append((b, 'tumble_box'))
        out.append((T['as_obj'](menu.flat_bundle(f'{n}Bundle', size=(0.36, 0.26), sheets=4), f'{n}Bundle'), 'flat'))
        for k in range(34):
            out.append((T['paper'](f'{n}Paper{k}', 300 + k, rnd.uniform(0.045, 0.07)), 'tumble'))
        for k in range(16):
            out.append((T['sheet'](f'{n}Sheet{k}', 400 + k, rc(('#f2f0e6', '#f6e7a8', '#e9f0f6', '#f4f1ea', '#dfe8d8'))), 'flat'))
    elif name == 'PLASTIC_METAL':
        out.append((T['carrier_bag'](f'{n}Carrier', '#ece9e2', 7), 'flat'))
        out.append((T['carrier_bag'](f'{n}Carrier2', '#c8453b', 8), 'flat'))
        for k in range(20):
            body, band = CANS[k % len(CANS)]
            out.append((T['can'](f'{n}Can{k}', body, band, k % 3 == 2), 'tumble' if k % 3 == 2 else 'lie'))
        for k in range(14):
            out.append((T['pet_bottle'](f'{n}Bottle{k}', *PET[k % len(PET)]), 'lie'))
    elif name == 'GLASS':
        glass = ('#5a3a1e', '#2f6b3a', '#cfe3df', '#6b4a22', '#3f7a4a')
        labels = ('#f1f0ea', '#d8b23a', '#c8453b', None, '#2f62b8')
        for k in range(24):
            out.append((glass_bottle(f'{n}Bottle{k}', glass[k % 5], labels[(k * 2) % 5]), 'lie'))
        for k in range(10):
            out.append((glass_jar(f'{n}Jar{k}', '#d9e8e4', rc(('#c9a43a', '#c8453b', '#f1f0ea', '#2f8a57')),
                                  rc(('#f6e7a8', '#f1f0ea', '#e8c35a', '#d0402f'))), rc(('up', 'lie', 'lie'))))
    else:
        for k, (size, col) in enumerate(((0.16, '#26282b'), (0.15, '#2f3134'), (0.14, '#2b5a3a'))):
            out.append((T['bin_bag'](f'{n}Bag{k}', (0, 0, 0), 0.0, size, col, 40 + k, (0.4, 0.7, 0.3)[k], False), 'bag'))
        for k in range(2):
            out.append((T['food_box'](f'{n}Food{k}', 5 + k), 'up'))
        out.append((T['carrier_bag'](f'{n}Carrier', '#e6a0b4', 9), 'flat'))
        out.append((T['carrier_bag'](f'{n}Carrier2', '#ece9e2', 10), 'flat'))
        for k in range(10):
            out.append((T['paper'](f'{n}Paper{k}', 500 + k, rnd.uniform(0.045, 0.06)), 'tumble'))
        for k in range(5):
            body, band = CANS[(k + 2) % len(CANS)]
            out.append((T['can'](f'{n}Can{k}', body, band, k == 1), 'lie'))
        for k in range(5):
            out.append((T['sheet'](f'{n}Sheet{k}', 600 + k, '#f2f0e6'), 'flat'))
    return out


def tris_of(o):
    return sum(len(p.vertices) - 2 for p in o.data.polygons)


def bake_object(o):
    """Turns the object's transform and modifiers into its mesh, leaving the object at the origin, unrotated."""
    dio.select_only(o)
    if o.modifiers:
        bpy.ops.object.convert(target='MESH')
    o.data = o.data.copy() if o.data.users > 1 else o.data
    o.data.transform(o.matrix_world)
    o.matrix_world = Matrix.Identity(4)


def face_colours(o):
    """One colour (sRGB, 0..1) per face: the average of its corners' or points' colour, or white."""
    me = o.data
    ca = me.color_attributes.get('Col') or (me.color_attributes[0] if len(me.color_attributes) else None)
    out = []
    if ca is None:
        return [(1.0, 1.0, 1.0)] * len(me.polygons)
    for p in me.polygons:
        idx = p.loop_indices if ca.domain == 'CORNER' else p.vertices
        cs = [ca.data[i].color for i in idx]
        lin = [sum(c[j] for c in cs) / len(cs) for j in range(3)]
        out.append(tuple(12.92 * v if v <= 0.0031308 else 1.055 * v ** (1 / 2.4) - 0.055 for v in lin))
    return out


def rim_outline(f, r, step=0.02):
    """Points round the body's top outline (a rounded rectangle, corner radius r), counter-clockwise from the front's
    left end, each with its outward normal (2D): an offset outline is p + n * offset."""
    X0, yc = f['X0'], (f['yf'] + f['yb']) / 2
    hx, hy = f['hx'], (f['yb'] - f['yf']) / 2
    corners = [((hx - r, -hy + r), -90), ((hx - r, hy - r), 0), ((-hx + r, hy - r), 90), ((-hx + r, -hy + r), 180)]
    pts = []
    for k, ((ccx, ccy), a0) in enumerate(corners):
        (pcx, pcy), pa = corners[k - 1]
        pe = math.radians(pa + 90)
        p_from = Vector((pcx + r * math.cos(pe), pcy + r * math.sin(pe)))
        p_to = Vector((ccx + r * math.cos(math.radians(a0)), ccy + r * math.sin(math.radians(a0))))
        nrm = Vector((math.cos(pe), math.sin(pe)))
        m = max(1, int((p_to - p_from).length / step))
        pts += [(p_from.lerp(p_to, i / m), nrm) for i in range(m)]
        for i in range(6):
            a = math.radians(a0 + 90 * i / 6)
            pts.append((Vector((ccx + r * math.cos(a), ccy + r * math.sin(a))), Vector((math.cos(a), math.sin(a)))))
    return [(Vector((X0 + p.x, yc + p.y)), n) for p, n in pts]


def rim_radius(f):
    """The body top's corner radius, from its outermost diagonal point."""
    vs = [v for v in world_verts(part(f['name'], 'Body')) if v.z > f['ztop'] - 0.004]
    yc, hy = (f['yf'] + f['yb']) / 2, (f['yb'] - f['yf']) / 2
    d = max(abs(v.x - f['X0']) + abs(v.y - yc) for v in vs)
    return max(0.01, min(0.12, (f['hx'] + hy - d) / (2 - math.sqrt(2))))


def liner(name, f, rnd):
    """A black bin liner over the bin's front rim and the front of its sides: a ribbon folded over the rim, its outer
    edge hanging in soft folds. Built on the rim's own outline (corners included), so it hugs the bin without
    crossing into it, and it stops short of the back, where the lid's sides come down."""
    ztop = f['ztop']
    stop = f['yb'] - 0.22
    ring = rim_outline(f, rim_radius(f))
    n = len(ring)
    start = next(i for i in range(n) if ring[i][0].y < stop <= ring[i - 1][0].y)
    run = []
    for k in range(n):
        p, nr = ring[(start + k) % n]
        if p.y >= stop:
            break
        run.append((p, nr))
    bm = bmesh.new()
    rows = []
    s_along, ph1, ph2 = 0.0, rnd.uniform(0, 6.3), rnd.uniform(0, 6.3)
    for i, (p, nr) in enumerate(run):
        if i:
            s_along += (p - run[i - 1][0]).length
        # soft folds: one long wave and a short one along the rim (no zigzag between neighbouring points)
        hang = 0.06 + 0.025 * math.sin(s_along / 0.11 + ph1) + 0.008 * math.sin(s_along / 0.037 + ph2)
        # (offset from the outer rim along the normal, height): down the inside, over the rim, down the outside
        sec = [(-0.04, ztop - 0.09), (-0.03, ztop + 0.005), (0.004, ztop + 0.012), (0.011, ztop - 0.012),
               (0.015, ztop - hang)]
        rows.append([bm.verts.new((p.x + nr.x * o, p.y + nr.y * o, z + rnd.uniform(-0.0015, 0.0015))) for o, z in sec])
    for a, b in zip(rows, rows[1:]):
        for j in range(len(a) - 1):
            bm.faces.new((a[j], a[j + 1], b[j + 1], b[j]))
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    me = bpy.data.meshes.new(name)
    bm.to_mesh(me); bm.free()
    o = bpy.data.objects.new(name, me)
    bpy.context.scene.collection.objects.link(o)
    sol = o.modifiers.new('Thick', 'SOLIDIFY')
    sol.thickness, sol.offset = 0.003, 0.0
    dio.select_only(o)
    bpy.ops.object.modifier_apply(modifier=sol.name)
    return town()['dio'].finish(o, LINER, bevel=0, angle=60)


def heap(name, f, rnd, colour):
    """The rubbish's lumpy top surface inside the liner, a little below the rim (what the pieces lie on)."""
    X0, yc = f['X0'], (f['yf'] + f['yb']) / 2
    hx, hy = f['hx'] - 0.04, (f['yb'] - f['yf']) / 2 - 0.035
    bpy.ops.mesh.primitive_grid_add(x_subdivisions=18, y_subdivisions=22, size=1, location=(0, 0, 0))
    o = bpy.context.active_object
    o.name = name
    seed = rnd.uniform(0, 100)
    for v in o.data.vertices:
        u, w = v.co.x, v.co.y                                      # -0.5 .. 0.5 across, front .. back
        v.co.x, v.co.y = X0 + u * 2 * hx, yc + w * 2 * hy
        bump = 0.015 * math.sin(u * 9 + seed) * math.cos(w * 7 + seed * 0.7) + rnd.uniform(-0.005, 0.005)
        v.co.z = f['ztop'] - 0.035 + bump                          # level: the pieces spread over all of it
    return town()['dio'].finish(o, colour, bevel=0, angle=70)


def build_full(name):
    """The full bin's liner, heap and rubbish (objects <NAME>_Full_*), all under the lid at FULL_LID_DEG.
    Each piece is dropped onto what is already there (rays down from its lowest points), pushed in from the walls and
    down under the lid's underside; a piece that would have to sink too far is tried elsewhere or left out."""
    from mathutils.bvhtree import BVHTree
    remove(o for o in bpy.data.objects if o.name.startswith(name + '_Full_'))
    f = frame(name)
    f['root']['lid_open'] = 0.0
    bpy.context.view_layer.update()
    rnd = random.Random(sum(map(ord, name)) * 7)
    X0, hinge = f['X0'], f['hinge']
    tan = math.tan(math.radians(FULL_LID_DEG))
    ceiling = lambda y: hinge.z + (hinge.y - y) * tan - 0.014
    ins_x, ins_y0, ins_y1 = f['hx'] - 0.035, f['yf'] + 0.035, f['yb'] - 0.035      # inside the walls, below the rim
    top_x, top_y0, top_y1 = f['hx'] - 0.012, f['yf'] + 0.012, f['yb'] - 0.012      # above the rim (the rim's inner edge)
    base = heap(f'{name}_Full_Heap', f, rnd, {'PAPER': '#cbbf9f', 'GLASS': '#2a2c2e'}.get(name, LINER))
    pieces = [liner(f'{name}_Full_Liner', f, rnd), base]
    with low_poly():
        items = recipe(name, rnd)
    for o, _ in items:
        bake_object(o)
    # each piece decimated to its own target (round hard pieces never below 30 %, so they keep their shape;
    # soft pieces, bags and paper, can lose much more without looking worse)
    for o, _ in items:
        t = tris_of(o)
        kind = next((k for k in PIECE_TRIS if k in o.name), None)
        if kind is None or t <= PIECE_TRIS[kind] * 1.1:
            continue
        floor = 0.3 if kind in ('Can', 'Bottle', 'Jar') else 0.0
        dec = o.modifiers.new('Dec', 'DECIMATE')
        dec.ratio = max(PIECE_TRIS[kind] / t, floor)
        dio.select_only(o)
        bpy.ops.object.modifier_apply(modifier=dec.name)
    sv, sp = [], []                                   # the surface so far (heap and placed pieces), world space

    def add_surface(o):
        k = len(sv)
        sv.extend(v.co.copy() for v in o.data.vertices)
        sp.extend([k + i for i in p.vertices] for p in o.data.polygons)

    def pose_matrix(pose):
        yaw = Matrix.Rotation(rnd.uniform(0, math.tau), 4, 'Z')
        tilt = {'lie': 90 + rnd.uniform(-12, 12), 'tumble': rnd.uniform(0, 160), 'tumble_box': rnd.uniform(5, 35),
                'flat': rnd.uniform(-14, 14), 'bag': rnd.uniform(0, 22)}.get(pose, rnd.uniform(-8, 8))
        return yaw @ Matrix.Rotation(math.radians(tilt), 4, 'X')

    add_surface(base)
    placed, dropped = [], []
    why = {'size': 0, 'miss': 0, 'wall': 0, 'lid': 0}
    rnd.shuffle(items)
    items.sort(key=lambda it: 0 if it[1] in ('bag', 'tumble_box') else 1)          # big pieces first
    for o, pose in items:
        me = o.data
        src = [v.co.copy() for v in me.vertices]
        c0 = sum(src, Vector()) / len(src)
        bvh = BVHTree.FromPolygons(sv, sp)
        best = None
        for attempt in range(24):
            if attempt % 3 == 0:                        # a new way up every third try (one rotation per piece)
                R = pose_matrix(pose)
                pts = [R @ (v - c0) for v in src]
            ex = max(abs(p.x) for p in pts)
            ey = max(abs(p.y) for p in pts)
            if ex > top_x or ey > (top_y1 - top_y0) / 2:
                why['size'] += 1
                continue
            x = X0 + rnd.uniform(-(top_x - ex), top_x - ex)
            y = rnd.uniform(top_y0 + ey, top_y1 - ey)
            world = [Vector((x + p.x, y + p.y, f['ztop'] + 0.6 + p.z)) for p in pts]
            # drop: the smallest gap between each low point and the surface under it
            low = sorted(world, key=lambda p: p.z)[:max(24, len(world) // 5)]
            gap = None
            for p in low:
                hit = bvh.ray_cast(p, Vector((0, 0, -1)), 3.0)
                if hit[0] is not None:
                    g = p.z - hit[0].z
                    gap = g if gap is None else min(gap, g)
            if gap is None:
                why['miss'] += 1
                continue
            sink = 0.02 if pose == 'bag' else 0.006
            world = [p - Vector((0, 0, gap + sink)) for p in world]
            # walls: below the rim a piece stays inside the inner walls
            over = 0.0
            for p in world:
                if p.z < f['ztop']:
                    over = max(over, abs(p.x - X0) - ins_x, ins_y0 - p.y, p.y - ins_y1)
            if over > 0.004:
                why['wall'] += 1
                continue
            # the lid: every point under its underside
            push = max(p.z - ceiling(p.y) for p in world)
            height = max(p.z for p in world) - min(p.z for p in world)
            if push > 0:
                if push > 0.45 * height:
                    why['lid'] += 1
                    continue
                world = [p - Vector((0, 0, push)) for p in world]
            # of the good spots, the lowest: pieces settle into the hollows, so the heap fills evenly
            zc = sum(p.z for p in world) / len(world)
            if best is None or zc < best[0]:
                best = (zc, world)
            if attempt >= 8 and best is not None:
                break
        if best is None:
            dropped.append(o.name)
            bpy.data.objects.remove(o, do_unlink=True)
            continue
        for v, p in zip(me.vertices, best[1]):
            v.co = p
        me.update()
        add_surface(o)
        placed.append(o)
    # one object for the rubbish (liner and heap included), with each face's colour kept for the palette
    allp = pieces + placed
    for o in allp:                                    # the colour goes with each face through the join
        cols = face_colours(o)
        fa = o.data.attributes.get('fcol') or o.data.attributes.new('fcol', 'FLOAT_COLOR', 'FACE')
        for p, c in zip(o.data.polygons, cols):
            fa.data[p.index].color = (c[0], c[1], c[2], 1.0)
    rub = dio.join(allp, f'{name}_Full_Rubbish')
    for o in bpy.data.objects:
        o.select_set(False)
    keep_world_parent(rub, f['root'])
    for c in list(rub.users_collection):
        c.objects.unlink(rub)
    for c in f['root'].users_collection:
        c.objects.link(rub)
    return dict(name=rub.name, tris=tris_of(rub), placed=len(placed), dropped=dropped, why=why)


def palette_rubbish():
    """All four bins' rubbish share one small picture of colours (BinRubbish_Palette.png): each face's UVs point at
    the middle of its colour's square, and the material Bin_Rubbish is white times that picture (the game's toon
    shaders read a picture, not vertex colours). One material per full bin instead of one per colour."""
    rubs = [bpy.data.objects[f'{n}_Full_Rubbish'] for n in NAMES if bpy.data.objects.get(f'{n}_Full_Rubbish')]
    allc = []
    for r in rubs:
        fa = r.data.attributes['fcol']
        allc += [tuple(d.color[:3]) for d in fa.data]
    cap = PALETTE_CELLS * PALETTE_CELLS
    thr = 0.012
    while True:
        pal = []
        for c in allc:
            if not any(sum((a - b) ** 2 for a, b in zip(c, q)) < thr * thr for q in pal):
                pal.append(c)
                if len(pal) > cap:
                    break
        if len(pal) <= cap:
            break
        thr *= 1.3
    px = PALETTE_CELLS * PALETTE_CELL_PX
    img = bpy.data.images.get('BinRubbish_Palette')
    if img is not None:
        bpy.data.images.remove(img)
    img = bpy.data.images.new('BinRubbish_Palette', px, px, alpha=False)
    buf = [0.0] * (px * px * 4)
    for k, c in enumerate(pal):
        cx, cy = k % PALETTE_CELLS, k // PALETTE_CELLS
        for yy in range(cy * PALETTE_CELL_PX, (cy + 1) * PALETTE_CELL_PX):
            for xx in range(cx * PALETTE_CELL_PX, (cx + 1) * PALETTE_CELL_PX):
                i = (yy * px + xx) * 4
                buf[i:i + 4] = [c[0], c[1], c[2], 1.0]
    img.pixels = buf
    path = ROOT + "Textures/BinRubbish_Palette.png"
    img.filepath_raw = path
    img.file_format = 'PNG'
    img.save()
    img.source = 'FILE'
    img.filepath = path
    img.reload()
    mat = bpy.data.materials.get('Bin_Rubbish') or bpy.data.materials.new('Bin_Rubbish')
    mat.use_nodes = True
    nt = mat.node_tree
    bsdf = next(n for n in nt.nodes if n.type == 'BSDF_PRINCIPLED')
    tex = next((n for n in nt.nodes if n.type == 'TEX_IMAGE'), None) or nt.nodes.new('ShaderNodeTexImage')
    tex.image = img
    tex.interpolation = 'Closest'
    bsdf.inputs['Base Color'].default_value = (1.0, 1.0, 1.0, 1.0)
    nt.links.new(tex.outputs['Color'], bsdf.inputs['Base Color'])
    bsdf.inputs['Roughness'].default_value = 0.6
    for r in rubs:
        me = r.data
        for uv in list(me.uv_layers):
            me.uv_layers.remove(uv)
        uvl = me.uv_layers.new(name='UVMap')
        fa = me.attributes['fcol']
        for p in me.polygons:
            c = tuple(fa.data[p.index].color[:3])
            k = min(range(len(pal)), key=lambda j: sum((a - b) ** 2 for a, b in zip(c, pal[j])))
            u = ((k % PALETTE_CELLS) + 0.5) / PALETTE_CELLS
            v = ((k // PALETTE_CELLS) + 0.5) / PALETTE_CELLS
            for li in p.loop_indices:
                uvl.data[li].uv = (u, v)
        for ca in list(me.color_attributes):
            me.color_attributes.remove(ca)
        me.attributes.remove(me.attributes['fcol'])
        me.materials.clear()
        me.materials.append(mat)
    return len(pal), path


# ---------------------------------------------------------------- export (as v3, plus the grime material swap)
def descendants(root):
    out = []
    for c in root.children:
        out.append(c)
        out += descendants(c)
    return out


def export_bin(name, variant=''):
    """variant: '' (clean), 'Dirty' or 'Full'."""
    root = bpy.data.objects['Bin_' + name]
    keep = []
    for o in descendants(root):
        if o.type not in ('MESH', 'EMPTY'):
            continue                                                  # the title text is not exported
        if ('_Dirt_' in o.name or '_V3_LidRim' in o.name):
            continue                                                  # v3 leftovers, never exported in v4
        if '_Full_' in o.name and variant != 'Full':
            continue
        keep.append(o)
    swapped = []
    grime = bpy.data.materials.get(f'Bin_{name}_Grime')
    if variant and grime is not None:
        for o in grime_parts(name):
            swapped.append((o, [m for m in o.data.materials]))
            for i in range(len(o.data.materials)):
                o.data.materials[i] = grime
    root['lid_open'] = FULL_LID_DEG / 110.0 if variant == 'Full' else 0.0
    root.update_tag()
    old_name, old_loc = root.name, root.location.copy()
    root.name = f'Bin_{name}' + (f'_{variant}' if variant else '')
    root.location = (0, 0, 0)
    bpy.context.view_layer.update()
    for o in bpy.data.objects:
        o.hide_set(False)
        o.select_set(False)
    for o in keep + [root]:
        o.select_set(True)
    bpy.context.view_layer.objects.active = root
    out_dir = ROOT + "FBX/Bins_v4/"
    os.makedirs(out_dir, exist_ok=True)
    path = out_dir + root.name + ".fbx"
    bpy.ops.export_scene.fbx(filepath=path, use_selection=True, object_types={'EMPTY', 'MESH'}, apply_unit_scale=True,
                             apply_scale_options='FBX_SCALE_UNITS', bake_space_transform=False, axis_forward='-Z', axis_up='Y',
                             use_mesh_modifiers=True, mesh_smooth_type='FACE', path_mode='STRIP', embed_textures=False,
                             add_leaf_bones=False, use_custom_props=False)
    dg = bpy.context.evaluated_depsgraph_get()
    tris = sum(sum(len(p.vertices) - 2 for p in o.evaluated_get(dg).data.polygons) for o in keep if o.type == 'MESH')
    root.name, root.location = old_name, old_loc
    root['lid_open'] = 0.0
    root.update_tag()
    for o, mats in swapped:
        for i, m in enumerate(mats):
            o.data.materials[i] = m
    bpy.context.view_layer.update()
    return path, len(keep), tris


def export_all():
    return [export_bin(n, v) for n in NAMES for v in ('', 'Dirty', 'Full')]
