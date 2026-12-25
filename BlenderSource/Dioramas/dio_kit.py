"""Recreo diorama kit (D66): helpers Claude uses through the Blender MCP to build the dioramas.

Load it in Blender with:
    import importlib.util, sys
    spec = importlib.util.spec_from_file_location("dio", r"D:/Recreo/Recreo/BlenderSource/Dioramas/dio_kit.py")
    dio = importlib.util.module_from_spec(spec); sys.modules["dio"] = dio; spec.loader.exec_module(dio)

Every object gets a vertex colour (attribute "Col") from a hex value and one of four materials:
DIO_Solid (still things), DIO_Foliage (leaves: wind in Unity), DIO_Glow (lamps, lit windows: bloom), DIO_Sky (unlit).
Moving parts are named Sway_* (lean) or Drift_* (drift). export(name) writes Assets/_Project/Art/Models/Dioramas/
Diorama_<name>.fbx with the still parts joined by material. See BlenderSource/PROMPT_dioramas.md.
"""
import bpy, bmesh, math, random, os
from mathutils import Vector

LOD = 'high'     # detail level: see the note where it is explained (parts with real shape)


def col(hexstr):
    hexstr = hexstr.lstrip('#')
    r, g, b = (int(hexstr[i:i + 2], 16) / 255.0 for i in (0, 2, 4))
    lin = lambda c: c / 12.92 if c <= 0.04045 else ((c + 0.055) / 1.055) ** 2.4
    return (lin(r), lin(g), lin(b), 1.0)


def material(name):
    m = bpy.data.materials.get(name)
    if m:
        return m
    m = bpy.data.materials.new(name)
    m.use_nodes = True
    nt = m.node_tree
    bsdf = next(n for n in nt.nodes if n.type == 'BSDF_PRINCIPLED')
    attr = nt.nodes.new('ShaderNodeVertexColor')
    attr.layer_name = 'Col'
    nt.links.new(attr.outputs['Color'], bsdf.inputs['Base Color'])
    bsdf.inputs['Roughness'].default_value = 0.7
    if name in ('DIO_Glow', 'DIO_Sky'):  # DIO_Grass: grass blades (wind, no ink outline in Unity)
        for key in ('Emission Color', 'Emission'):
            if key in bsdf.inputs:
                nt.links.new(attr.outputs['Color'], bsdf.inputs[key])
                break
        if 'Emission Strength' in bsdf.inputs:
            bsdf.inputs['Emission Strength'].default_value = 3.0 if name == 'DIO_Glow' else 1.0
    return m


def collection(name='Diorama'):
    c = bpy.data.collections.get(name)
    if c is None:
        c = bpy.data.collections.new(name)
        bpy.context.scene.collection.children.link(c)
    return c


def paint(obj, rgba):
    me = obj.data
    if 'Col' not in me.color_attributes:
        me.color_attributes.new('Col', 'BYTE_COLOR', 'CORNER')
    ca = me.color_attributes['Col']
    for d in ca.data:
        d.color = rgba
    me.color_attributes.active_color = ca


def select_only(obj):
    bpy.ops.object.select_all(action='DESELECT')
    obj.select_set(True)
    bpy.context.view_layer.objects.active = obj


def finish(obj, color_hex, mat='DIO_Solid', bevel=0.0, segments=3, smooth=True, angle=40):
    obj.data.materials.clear()
    obj.data.materials.append(material(mat))
    paint(obj, col(color_hex))
    if bevel > 0:
        m = obj.modifiers.new('Bevel', 'BEVEL')
        m.width = bevel
        m.segments = 1 if LOD == 'far' else segments
        m.limit_method = 'ANGLE'
    if smooth:
        select_only(obj)
        bpy.ops.object.shade_smooth_by_angle(angle=math.radians(angle))
    for c in list(obj.users_collection):
        c.objects.unlink(obj)
    collection().objects.link(obj)
    return obj


def box(name, size, loc, color_hex, bevel=0.02, rot=(0, 0, 0), **kw):
    bpy.ops.mesh.primitive_cube_add(size=1, location=loc, rotation=rot)
    o = bpy.context.active_object
    o.name = name
    o.scale = size
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    return finish(o, color_hex, bevel=bevel, **kw)


def cyl(name, r, depth, loc, color_hex, verts=32, bevel=0.01, rot=(0, 0, 0), r2=None, **kw):
    if LOD == 'far':
        verts = min(verts, 12)
    if r2 is None:
        bpy.ops.mesh.primitive_cylinder_add(vertices=verts, radius=r, depth=depth, location=loc, rotation=rot)
    else:
        bpy.ops.mesh.primitive_cone_add(vertices=verts, radius1=r, radius2=r2, depth=depth, location=loc, rotation=rot)
    o = bpy.context.active_object
    o.name = name
    return finish(o, color_hex, bevel=bevel, **kw)


def blob(name, r, loc, color_hex, subdiv=3, noise=0.12, mat='DIO_Foliage', seed=0, scale=(1, 1, 1), **kw):
    bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=subdiv, radius=r, location=loc)
    o = bpy.context.active_object
    o.name = name
    o.scale = scale
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    rnd = random.Random(seed)
    for v in o.data.vertices:
        v.co += v.co.normalized() * (rnd.uniform(-1, 1) * noise * r)
    kw.setdefault('angle', 85)   # soft, rounded clusters rather than faceted low-poly ones (the developer, 8 Nov)
    return finish(o, color_hex, mat=mat, **kw)


def join(objs, name, apply=False):
    """Join objects into one. apply=True first applies each part's own modifiers (bevels, subdivision); without it
    only the first part's modifiers survive, and they then act on every part."""
    bpy.ops.object.select_all(action='DESELECT')
    for o in objs:
        o.select_set(True)
    bpy.context.view_layer.objects.active = objs[0]
    if apply and any(o.modifiers for o in objs):
        bpy.ops.object.convert(target='MESH')
    if len(objs) > 1:
        bpy.ops.object.join()
    o = bpy.context.active_object
    o.name = name
    return o


def set_origin(obj, point):
    select_only(obj)
    bpy.context.scene.cursor.location = point
    bpy.ops.object.origin_set(type='ORIGIN_CURSOR')


def limb(name, a, b, r1, r2, color, verts=10):
    """A tapered cylinder from point a to point b (trunks, branches): its ends really are at a and b."""
    a, b = Vector(a), Vector(b)
    d = b - a
    bpy.ops.mesh.primitive_cone_add(vertices=verts, radius1=r1, radius2=r2, depth=d.length, location=(a + b) / 2)
    o = bpy.context.active_object
    o.name = name
    o.rotation_euler = d.to_track_quat('Z', 'Y').to_euler()
    return finish(o, color, bevel=0)


def tree(name, base, height=6.5, spread=3.2, seed=1, leaf='#4f9a52', leaf2='#3d8445', clusters=11, trunk='#7a5a3f'):
    """A rounded tropical tree: a tapered trunk with a root flare, limbs growing out of the trunk into the canopy, and
    leaf clusters at the limbs' ends and around the crown (Sway_<name>). Every limb starts inside the trunk and ends
    inside a leaf cluster, so nothing floats."""
    rnd = random.Random(seed)
    bx, by, bz = base
    s = height / 6.5
    top = bz + height * 0.8
    parts = [limb(name + '_Trunk', (bx, by, bz), (bx, by, top + 0.3), 0.34 * s, 0.15 * s, trunk, verts=16),
             cyl(name + '_Flare', 0.52 * s, 0.6 * s, (bx, by, bz + 0.3 * s), trunk, verts=16, r2=0.3 * s, bevel=0)]
    ends = []
    n_limbs = 4
    for k in range(n_limbs):
        a = k / n_limbs * math.tau + rnd.uniform(-0.45, 0.45)
        h0 = bz + height * rnd.uniform(0.42, 0.6)
        start = Vector((bx, by, h0))
        reach = spread * rnd.uniform(0.42, 0.58)
        end = Vector((bx + math.cos(a) * reach, by + math.sin(a) * reach * 0.7, top + rnd.uniform(-0.35, 0.5)))
        mid = start.lerp(end, 0.5) + Vector((0, 0, 0.35 * s))   # a slight upward bend: two pieces
        parts.append(limb(name + f'_Limb{k}a', start, mid, 0.15 * s, 0.1 * s, trunk))
        parts.append(limb(name + f'_Limb{k}b', mid, end, 0.1 * s, 0.05 * s, trunk))
        ends.append(end)
    mark_standing(join(parts, name + '_Wood'))
    blobs = []
    for k in range(clusters):
        if k < len(ends):
            loc = ends[k] + Vector((0, 0, 0.2))
            r = rnd.uniform(spread * 0.36, spread * 0.46)
        else:
            a = rnd.uniform(0, math.tau)
            d = rnd.uniform(0.2, spread * 0.5)
            loc = (bx + math.cos(a) * d, by + math.sin(a) * d * 0.7, top + rnd.uniform(-0.1, 1.4))
            r = rnd.uniform(spread * 0.32, spread * 0.5)
        blobs.append(blob(name + f'_Leaf{k}', r, loc, leaf if k % 2 else leaf2, subdiv=3, noise=0.14,
                          seed=seed * 10 + k, scale=(1, 1, 0.8)))
        # small leaf tufts on the cluster's upper half: a bumpy, leafy canopy instead of smooth balls
        for j in range(5):
            a = rnd.uniform(0, math.tau)
            el = rnd.uniform(0.15, 1.1)
            c = Vector(loc)
            off = Vector((math.cos(a) * math.cos(el), math.sin(a) * math.cos(el), math.sin(el) * 0.8)) * r * 0.92
            blobs.append(blob(name + f'_Tuft{k}_{j}', r * rnd.uniform(0.28, 0.38), c + off,
                              leaf2 if (k + j) % 2 else leaf, subdiv=2, noise=0.18, seed=seed * 100 + k * 7 + j))
    canopy = join(blobs, 'Sway_' + name)
    set_origin(canopy, Vector((bx, by, top - 0.6)))
    return canopy


def frond(name, origin, angle, length=2.8, width=0.7, rise=0.6, droop=1.9, color='#4f9a3f', segs=8, thick=0.03):
    """One palm frond: a curved, tapering, folded (V-shaped) leaf with a little thickness, so it reads from below too."""
    me = bpy.data.meshes.new(name)
    bm = bmesh.new()
    ox, oy, oz = origin
    ca, sa = math.cos(angle), math.sin(angle)
    rows = []
    for i in range(segs + 1):
        t = i / segs
        along = length * t
        z = rise * t - droop * t * t
        w = width * (0.15 + 0.85 * math.sin(math.pi * min(1.0, t * 1.15)))
        cx, cy = ox + ca * along, oy + sa * along
        px, py = -sa, ca
        rows.append([bm.verts.new((cx + px * w / 2, cy + py * w / 2, oz + z - 0.06 * w)),
                     bm.verts.new((cx, cy, oz + z + 0.05 * w)),
                     bm.verts.new((cx - px * w / 2, cy - py * w / 2, oz + z - 0.06 * w))])
    for i in range(segs):
        for j in range(2):
            bm.faces.new([rows[i][j], rows[i + 1][j], rows[i + 1][j + 1], rows[i][j + 1]])
    bm.to_mesh(me)
    bm.free()
    o = bpy.data.objects.new(name, me)
    bpy.context.scene.collection.objects.link(o)
    sol = o.modifiers.new('Thick', 'SOLIDIFY')
    sol.thickness = thick
    return finish(o, color, mat='DIO_Foliage', smooth=True, angle=60)


def palm(name, base, height=7.0, seed=1):
    """A coconut palm: a curved trunk of joined rings (each piece runs from one point of the curve to the next, so the
    trunk is continuous), and a crown of curved, folded fronds with coconuts (Sway_<name>)."""
    rnd = random.Random(seed)
    bx, by, bz = base
    lean = rnd.uniform(-0.25, 0.25)
    pts = [Vector((bx + lean * (k / 8) ** 2 * height, by, bz + k / 8 * height)) for k in range(9)]
    segs = []
    for k in range(8):
        t = k / 8
        segs.append(limb(name + f'_Seg{k}', pts[k], pts[k + 1] + (pts[k + 1] - pts[k]) * 0.06, 0.25 - t * 0.06,
                         0.24 - t * 0.06, '#8a6b4a' if k % 2 else '#7b5d3f', verts=14))
        segs.append(limb(name + f'_Ring{k}', pts[k + 1] - (pts[k + 1] - pts[k]) * 0.04, pts[k + 1] + (pts[k + 1] - pts[k]) * 0.03,
                         0.27 - t * 0.06, 0.26 - t * 0.06, '#6e5236', verts=14))
    mark_standing(join(segs, name + '_Trunk'))
    top = pts[-1]
    parts = []
    for k in range(11):
        a = k / 11 * math.tau + rnd.uniform(-0.2, 0.2)
        parts.append(frond(name + f'_Frond{k}', (top.x, top.y, top.z + 0.05), a, length=rnd.uniform(2.5, 3.1),
                           rise=rnd.uniform(0.4, 0.8), droop=rnd.uniform(1.6, 2.2), color='#4f9a3f' if k % 2 else '#3f8a3a'))
    for k in range(3):
        parts.append(blob(name + f'_Nut{k}', 0.17, (top.x + math.cos(k * 2.1) * 0.24, top.y + math.sin(k * 2.1) * 0.24, top.z - 0.25),
                          '#7a8a3a', subdiv=2, noise=0.05, mat='DIO_Solid', seed=k))
    crown = join(parts, 'Sway_' + name)
    set_origin(crown, top - Vector((0, 0, 0.3)))
    return crown


def lamp(name, x, y, z0=0.2, height=5.2, arm=1.2, facing=1):
    """A street lamp with a glowing head."""
    parts = [cyl(name + '_Pole', 0.09, height + 0.16, (x, y, z0 + (height + 0.16) / 2), '#4a5560', verts=12, bevel=0),
             box(name + '_Arm', (0.08, arm, 0.08), (x, y + facing * arm / 2, z0 + height + 0.1), '#4a5560', bevel=0),
             box(name + '_Head', (0.45, 0.7, 0.18), (x, y + facing * arm, z0 + height), '#4a5560', bevel=0.04),
             cyl(name + '_Base', 0.2, 0.4, (x, y, z0 + 0.2), '#3a434c', verts=12, bevel=0.03)]
    mark_standing(join(parts, name))
    return box(name + '_Bulb', (0.36, 0.58, 0.05), (x, y + facing * arm, z0 + height - 0.1), '#fff1c4', mat='DIO_Glow', bevel=0)


def mend_lamp(o):
    """A lamp made before 22 Dec 2026: its pole stopped 6 cm below the arm, so the head seemed to float. Adds the
    missing piece and a collar where they meet (once only)."""
    if o.get('mended'):
        return False
    pts = [o.matrix_world @ v.co for v in o.data.vertices]
    low = min(p.z for p in pts)
    foot = [p for p in pts if p.z < low + 0.02]
    x, y = (min(p.x for p in foot) + max(p.x for p in foot)) / 2, (min(p.y for p in foot) + max(p.y for p in foot)) / 2
    top = max(p.z for p in pts)
    name = o.name
    parts = [cyl(name + '_Joint', 0.09, 0.4, (x, y, top - 0.18), '#4a5560', verts=12, bevel=0),
             cyl(name + '_Collar', 0.125, 0.16, (x, y, top - 0.06), '#3a434c', verts=12, bevel=0)]
    for part in parts:
        part.data.transform(o.matrix_world.inverted() @ part.matrix_world)
        part.matrix_world = o.matrix_world.copy()
    done = join([o] + parts, name)
    done['mended'] = True
    return True


def lighten(rules):
    """Fewer triangles where nobody can see the difference: every bevel gets one step instead of three, and the props
    named in rules ({name prefix: share of triangles to keep}) get a Decimate modifier ('Lite', so the full model stays
    in the .blend)."""
    for o in bpy.data.objects:
        if o.type != 'MESH' or o.get('leafy'):
            continue
        for m in o.modifiers:
            if m.type == 'BEVEL':
                m.segments = 1
        keep = next((v for k, v in rules.items() if o.name.startswith(k)), None)
        if keep is not None:
            lite = o.modifiers.get('Lite') or o.modifiers.new('Lite', 'DECIMATE')
            lite.ratio = keep


def in_view(points, margin=1.25):
    """False when all the points lie past one side of DioramaCamera's picture (or behind it), with a margin for the
    camera's gentle sway."""
    cam = bpy.data.objects['DioramaCamera']
    inv = cam.matrix_world.inverted()
    tx = cam.data.sensor_width / 2 / cam.data.lens * margin
    ty = tx * 9 / 16
    ps = [inv @ p for p in points]
    return not (all(p.z > 0 for p in ps) or all(p.x > -p.z * tx for p in ps) or all(p.x < p.z * tx for p in ps)
                or all(p.y > -p.z * ty for p in ps) or all(p.y < p.z * ty for p in ps))


def drop_unseen(obj, floors=('Plaza', 'Paving', 'Grass', 'FloorTiles', 'LawnSkin')):
    """For a level (its camera never moves). Returns True when the export copy can be left out: a small prop outside the
    picture. Of the big tiled floors and the grass it removes only the faces outside. Tall things stay (their shadows
    can fall into the picture)."""
    mw = obj.matrix_world
    zs = [(mw @ Vector(c)).z for c in obj.bound_box]
    if not in_view([mw @ Vector(c) for c in obj.bound_box]):
        return max(zs) < 2.6
    if obj.name.startswith(floors):
        bm = bmesh.new()
        bm.from_mesh(obj.data)
        gone = [f for f in bm.faces if not in_view([mw @ v.co for v in f.verts])]
        bmesh.ops.delete(bm, geom=gone, context='FACES')
        bm.to_mesh(obj.data)
        bm.free()
    return False


def sky(stops, width=320, y_far=140, curve=25, z_min=-20, z_max=130):
    """A curved backdrop far behind the scene with a vertical colour gradient (DIO_Sky, unlit in Unity).
    stops: [(z, '#hex'), ...] from low to high."""
    old = bpy.data.objects.get('SkyBackdrop')
    if old:
        bpy.data.objects.remove(old, do_unlink=True)
    me = bpy.data.meshes.new('SkyBackdrop')
    bm = bmesh.new()
    zs = [z_min + (z_max - z_min) * i / 24 for i in range(25)]
    cols = 17
    grid = []
    for z in zs:
        row = []
        for c in range(cols):
            a = -1.0 + 2.0 * c / (cols - 1)
            row.append(bm.verts.new((a * width / 2, y_far - (1 - a * a) * curve, z)))
        grid.append(row)
    for r in range(len(zs) - 1):
        for c in range(cols - 1):
            bm.faces.new([grid[r][c], grid[r + 1][c], grid[r + 1][c + 1], grid[r][c + 1]])
    bm.to_mesh(me)
    bm.free()
    o = bpy.data.objects.new('SkyBackdrop', me)
    bpy.context.scene.collection.objects.link(o)
    finish(o, '#ffffff', mat='DIO_Sky', smooth=True)

    def colour_at(z):
        for (z0, c0), (z1, c1) in zip(stops, stops[1:]):
            if z <= z1:
                t = max(0.0, min(1.0, (z - z0) / max(0.001, z1 - z0)))
                a, b = col(c0), col(c1)
                return tuple(a[i] + (b[i] - a[i]) * t for i in range(3)) + (1.0,)
        return col(stops[-1][1])
    ca = me.color_attributes['Col']
    for poly in me.polygons:
        for li in poly.loop_indices:
            ca.data[li].color = colour_at(me.vertices[me.loops[li].vertex_index].co.z)
    # faces towards the camera (-Y)
    if me.polygons[0].normal.y > 0:
        select_only(o)
        bpy.ops.object.mode_set(mode='EDIT')
        bpy.ops.mesh.select_all(action='SELECT')
        bpy.ops.mesh.flip_normals()
        bpy.ops.object.mode_set(mode='OBJECT')
    return o


def camera(location, target, lens=27):
    cam_data = bpy.data.cameras.get('DioramaCamera') or bpy.data.cameras.new('DioramaCamera')
    cam_data.lens = lens
    cam_data.sensor_width = 36
    cam_data.clip_start = 0.3
    cam_data.clip_end = 300
    cam = bpy.data.objects.get('DioramaCamera')
    if cam is None:
        cam = bpy.data.objects.new('DioramaCamera', cam_data)
        bpy.context.scene.collection.objects.link(cam)
    cam.location = location
    cam.rotation_euler = (Vector(target) - Vector(location)).to_track_quat('-Z', 'Y').to_euler()
    bpy.context.scene.camera = cam
    return cam


def aim_camera(place, pitch, fov):
    """Move DioramaCamera: it looks straight up the street (+y), pitch degrees downwards, with fov degrees of height
    (Unity's vertical field of view for a 16:9 picture)."""
    cam = bpy.data.objects['DioramaCamera']
    cam.location = place
    cam.rotation_euler = (math.radians(90 - pitch), 0, 0)
    cam.data.lens = cam.data.sensor_width / 2 / (16 / 9) / math.tan(math.radians(fov) / 2)


def preview_light(rotation_deg=(50, -12, -35), energy=3.5, sky_rgb=(0.55, 0.72, 0.9)):
    sun = bpy.data.objects.get('PreviewSun')
    if sun is None:
        sun = bpy.data.objects.new('PreviewSun', bpy.data.lights.new('PreviewSun', 'SUN'))
        bpy.context.scene.collection.objects.link(sun)
    sun.data.energy = energy
    sun.rotation_euler = tuple(math.radians(a) for a in rotation_deg)
    world = bpy.data.worlds[0] if bpy.data.worlds else bpy.data.worlds.new('DioramaSky')
    bpy.context.scene.world = world
    world.use_nodes = True
    bg = next(n for n in world.node_tree.nodes if n.type == 'BACKGROUND')
    bg.inputs['Color'].default_value = (*sky_rgb, 1)
    bg.inputs['Strength'].default_value = 0.8


def grass(name, rects, count, z, seed=1, exclude=(), colors=('#5f9a44', '#6fae4f', '#7fbd5a'), height=(0.12, 0.26)):
    """Grass tufts scattered over rects [(x0, y0, x1, y1)], avoiding the exclude rects: each tuft is five thin blades
    leaning outwards, all in one mesh on DIO_Grass (it sways with the wind in Unity and has no ink outline)."""
    rnd = random.Random(seed)
    me = bpy.data.meshes.new(name)
    bm = bmesh.new()
    face_cols = []
    placed = 0
    tries = 0
    while placed < count and tries < count * 6:
        tries += 1
        x0, y0, x1, y1 = rects[rnd.randrange(len(rects))]
        x, y = rnd.uniform(x0, x1), rnd.uniform(y0, y1)
        if any(ex0 <= x <= ex1 and ey0 <= y <= ey1 for ex0, ey0, ex1, ey1 in exclude):
            continue
        placed += 1
        colr = col(colors[rnd.randrange(len(colors))])
        for b in range(5):
            a = rnd.uniform(0, math.tau)
            h = rnd.uniform(*height)
            lean = rnd.uniform(0.03, 0.09)
            w = 0.03
            px, py = -math.sin(a) * w, math.cos(a) * w
            bx, by = x + math.cos(a) * 0.03, y + math.sin(a) * 0.03
            v1 = bm.verts.new((bx - px, by - py, z))
            v2 = bm.verts.new((bx + px, by + py, z))
            v3 = bm.verts.new((bx + math.cos(a) * lean, by + math.sin(a) * lean, z + h))
            bm.faces.new([v1, v2, v3])
            v4 = bm.verts.new((bx + px, by + py, z))
            v5 = bm.verts.new((bx - px, by - py, z))
            v6 = bm.verts.new((bx + math.cos(a) * lean, by + math.sin(a) * lean, z + h))
            bm.faces.new([v4, v5, v6])   # the back side, so a blade shows from both sides
            face_cols += [colr, colr]
    bm.to_mesh(me)
    bm.free()
    o = bpy.data.objects.new(name, me)
    bpy.context.scene.collection.objects.link(o)
    finish(o, '#6fae4f', mat='DIO_Grass', smooth=False)
    ca = me.color_attributes['Col']
    for poly, c in zip(me.polygons, face_cols):
        for li in poly.loop_indices:
            ca.data[li].color = c
    return o


def lawn_skin(name, size, center, z_top, colors, seed=1, cell=0.8, inset=0.1):
    """A grid laid 4 mm above a lawn's top, its vertex colours blending softly between `colors` (smooth noise), so the
    grass has gentle light and dark patches without separate patch objects (whose ink outlines look like spots)."""
    sx, sy = size[0] - 2 * inset, size[1] - 2 * inset
    nx, ny = max(2, int(sx / cell)), max(2, int(sy / cell))
    me = bpy.data.meshes.new(name)
    bm = bmesh.new()
    rnd = random.Random(seed)
    waves = [(rnd.uniform(0.05, 0.25), rnd.uniform(0.05, 0.25), rnd.uniform(0, math.tau)) for _ in range(5)]
    grid = []
    for j in range(ny + 1):
        row = []
        for i in range(nx + 1):
            x = center[0] - sx / 2 + sx * i / nx
            y = center[1] - sy / 2 + sy * j / ny
            row.append(bm.verts.new((x, y, z_top + 0.004)))
        grid.append(row)
    for j in range(ny):
        for i in range(nx):
            bm.faces.new([grid[j][i], grid[j][i + 1], grid[j + 1][i + 1], grid[j + 1][i]])
    bm.to_mesh(me)
    bm.free()
    o = bpy.data.objects.new(name, me)
    bpy.context.scene.collection.objects.link(o)
    finish(o, colors[0], smooth=True, angle=89)
    cols = [col(c) for c in colors]
    ca = me.color_attributes['Col']
    for poly in me.polygons:
        for li in poly.loop_indices:
            v = me.vertices[me.loops[li].vertex_index].co
            n = sum(math.sin(v.x * a + v.y * b + p) for a, b, p in waves) / len(waves)   # -1..1, smooth
            t = max(0.0, min(0.999, (n + 1) / 2)) * (len(cols) - 1)
            k = int(t)
            f = t - k
            ca.data[li].color = tuple(cols[k][c] + (cols[k + 1][c] - cols[k][c]) * f for c in range(3)) + (1.0,)
    return o


def clear_scene():
    """Empties the open file in place (read_homefile would drop the Blender MCP's context)."""
    for o in list(bpy.data.objects):
        bpy.data.objects.remove(o, do_unlink=True)
    for coll in (bpy.data.meshes, bpy.data.materials, bpy.data.cameras, bpy.data.lights):
        for d in list(coll):
            if d.users == 0:
                coll.remove(d)
    for c in list(bpy.data.collections):
        bpy.data.collections.remove(c)
    s = bpy.context.scene
    s.unit_settings.system = 'METRIC'
    s.render.resolution_x, s.render.resolution_y = 1920, 1080


def prism(name, w, length, h, loc, color, mat='DIO_Solid', bevel=0.03):
    """A gable: a triangle (width w, height h) in x-z, run along y for length; loc is the middle of its base."""
    me = bpy.data.meshes.new(name)
    bm = bmesh.new()
    tri = [(-w / 2, 0), (w / 2, 0), (0, h)]
    a = [bm.verts.new((x, -length / 2, z)) for x, z in tri]
    b = [bm.verts.new((x, length / 2, z)) for x, z in tri]
    bm.faces.new(a[::-1]); bm.faces.new(b)
    for i in range(3):
        j = (i + 1) % 3
        bm.faces.new([a[i], a[j], b[j], b[i]])
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bm.to_mesh(me); bm.free()
    o = bpy.data.objects.new(name, me)
    bpy.context.scene.collection.objects.link(o)
    o.location = loc
    return finish(o, color, mat=mat, bevel=bevel, segments=2, smooth=False)


def banana(name, base, height=2.6, seed=1, fruit=None):
    """A banana plant (pokok pisang), 8 Nov 2026 v2: a tapering pseudostem with leaf-sheath rings, wide paddle leaves
    growing out of its crown (they meet the stem, so nothing floats), one young rolled leaf standing up, and (fruit)
    a hanging bunch with its purple heart (jantung pisang). The leaves are Sway_<name>."""
    rnd = random.Random(seed)
    bx, by, bz = base
    if fruit is None:
        fruit = seed % 2 == 1
    top = Vector((bx, by, bz + height))
    stem = [limb(name + '_Stem', (bx, by, bz), tuple(top), 0.17, 0.1, '#8f9b52', verts=20)]
    for k in range(4):
        z = bz + height * (0.25 + 0.17 * k)
        r = 0.17 - (0.07 * (z - bz) / height)
        stem.append(torus(name + f'_Sheath{k}', r + 0.005, 0.012, (bx, by, z), '#7d8a45', rot=(0, 0, 0), segs=(20, 6)))
    leaves = []
    for k in range(8):
        a = k / 8 * math.tau + rnd.uniform(-0.25, 0.25)
        leaves.append(frond(name + f'_Leaf{k}', (bx, by, bz + height - 0.08), a, length=rnd.uniform(1.9, 2.4),
                            width=rnd.uniform(0.62, 0.8), rise=rnd.uniform(0.9, 1.3), droop=rnd.uniform(1.4, 1.9),
                            color='#5aa848' if k % 2 else '#4a9640', segs=10))
    leaves.append(cyl(name + '_Young', 0.05, 0.7, (bx, by, bz + height + 0.3), '#6fbf55', verts=12, r2=0.015, bevel=0,
                      mat='DIO_Foliage'))
    crown = join(leaves, 'Sway_' + name, apply=True)
    set_origin(crown, top)
    if fruit:
        a = rnd.uniform(0, math.tau)
        s0 = top + Vector((math.cos(a) * 0.08, math.sin(a) * 0.08, -0.1))
        s1 = s0 + Vector((math.cos(a) * 0.35, math.sin(a) * 0.35, -0.15))
        s2 = s1 + Vector((math.cos(a) * 0.05, math.sin(a) * 0.05, -0.75))
        parts = [tube(name + '_Stalk', [s0, s1, s2], 0.025, '#7d8a45', smooth=True)]
        for h in range(4):
            c = s1 + (s2 - s1) * (0.15 + 0.17 * h)
            for f in range(7):
                fa = f / 7 * math.tau
                base_pt = c + Vector((math.cos(fa) * 0.03, math.sin(fa) * 0.03, 0))
                tip = c + Vector((math.cos(fa) * 0.13, math.sin(fa) * 0.13, 0.12))
                parts.append(limb(name + f'_Fruit{h}_{f}', tuple(base_pt), tuple(tip), 0.02, 0.012,
                                  '#7fae4a' if h < 3 else '#a9c45a', verts=8))
        parts.append(ball(name + '_Heart', 0.07, tuple(s2 + Vector((0, 0, -0.08))), '#7b3a5a', scale=(1, 1, 1.6), segs=16))
        join(parts, name + '_Bunch', apply=True)
    return crown


def zfight_report(tol=0.001, min_overlap=0.002, limit=60, skip_down=True):
    """Finds faces of different objects that lie in the same plane, face the same way and overlap (they would flicker,
    "z-fight", in Unity). Returns [(object A, object B, overlap area m²)], biggest first."""
    dg = bpy.context.evaluated_depsgraph_get()
    buckets = {}
    for o in bpy.data.objects:
        if o.type != 'MESH' or o.name == 'SkyBackdrop':
            continue
        ev = o.evaluated_get(dg)
        me = ev.to_mesh()
        mw = o.matrix_world
        rot = mw.to_3x3()
        for p in me.polygons:
            if p.area < 1e-5:
                continue
            n = (rot @ p.normal).normalized()
            vs = [mw @ me.vertices[i].co for i in p.vertices]
            d = n.dot(vs[0])
            key = (round(n.x, 2), round(n.y, 2), round(n.z, 2))
            buckets.setdefault(key, {}).setdefault(round(d / tol), []).append((o.name, vs, n))
        ev.to_mesh_clear()
    hits = {}
    for key, planes in buckets.items():
        for b, faces in planes.items():
            near = faces + planes.get(b + 1, [])
            if len({f[0] for f in near}) < 2:
                continue
            n = Vector(key).normalized()
            if skip_down and n.z < -0.9:   # faces looking straight down (skip_down: the camera is above them)
                continue
            axis = min((Vector((1, 0, 0)), Vector((0, 1, 0)), Vector((0, 0, 1))), key=lambda a: abs(n.dot(a)))
            u = n.cross(axis).normalized()
            v = n.cross(u)
            boxes = []
            for name, vs, _ in faces:
                us = [u.dot(p) for p in vs]; ws = [v.dot(p) for p in vs]
                boxes.append((name, min(us), max(us), min(ws), max(ws)))
            others = boxes if b + 1 not in planes else boxes + [
                (name, min(u.dot(p) for p in vs), max(u.dot(p) for p in vs), min(v.dot(p) for p in vs),
                 max(v.dot(p) for p in vs)) for name, vs, _ in planes[b + 1]]
            boxes.sort(key=lambda t: t[1])
            others.sort(key=lambda t: t[1])
            for i, a in enumerate(boxes):
                for c in others:
                    if c[1] > a[2]:
                        break
                    if c[0] == a[0]:
                        continue
                    ou = min(a[2], c[2]) - max(a[1], c[1])
                    ow = min(a[4], c[4]) - max(a[3], c[3])
                    if ou > min_overlap and ow > min_overlap:
                        k = tuple(sorted((a[0], c[0])))
                        hits[k] = hits.get(k, 0) + ou * ow
    return sorted(((a, b, round(s, 4)) for (a, b), s in hits.items()), key=lambda t: -t[2])[:limit]


def new_scene():
    bpy.ops.wm.read_homefile(use_empty=True)
    s = bpy.context.scene
    s.unit_settings.system = 'METRIC'
    s.render.resolution_x, s.render.resolution_y = 1920, 1080


def triangles():
    dg = bpy.context.evaluated_depsgraph_get()
    t = 0
    for o in bpy.data.objects:
        if o.type == 'MESH':
            ev = o.evaluated_get(dg)
            me = ev.to_mesh()
            me.calc_loop_triangles()
            t += len(me.loop_triangles)
            ev.to_mesh_clear()
    return t


def export(name, out_dir=r"D:/Recreo/Recreo/Assets/_Project/Art/Models/Dioramas", seen_only=False, cuts=()):
    """Export Diorama_<name>.fbx: copies with modifiers applied, still parts joined by material, moving parts apart,
    plus the DioramaCamera. The .blend itself is left unchanged. seen_only (levels: a camera that never moves) leaves out
    what the camera can't see; cuts ([(x, name suffix)...], the town) splits the still solid parts along the street, so
    Unity skips the stretches the walking camera isn't looking at."""
    dg = bpy.context.evaluated_depsgraph_get()
    coll = bpy.data.collections.new("ExportTmp")
    bpy.context.scene.collection.children.link(coll)
    copies = []
    # 30 Nov 2026: Tidy_* (the rubbish bits round the town spots: menu_clutter.export_tidy() writes them to their own
    # FBX, Unity hides them with the spot's litter) and Ref_* (reference copies brought in only for clash checks) stay
    # out of the town's model
    for o in [o for o in bpy.data.objects if o.type == "MESH" and not o.name.startswith(("Tidy_", "Ref_"))]:
        me = bpy.data.meshes.new_from_object(o.evaluated_get(dg), preserve_all_data_layers=True, depsgraph=dg)
        c = bpy.data.objects.new(o.name + "__x", me)
        c.matrix_world = o.matrix_world.copy()
        coll.objects.link(c)
        if seen_only and drop_unseen(c):
            bpy.data.objects.remove(c, do_unlink=True)
            continue
        copies.append((o, c))
    groups, moving = {}, []
    for o, c in copies:
        # Sway_ and Drift_ move, Spin_ turns (a fan), Photo_ is a picture panel with UVs: all stay their own objects
        # 1 Dec 2026 (the tutorial's practice room, D81): Hinge_ turns in Unity round its origin (the door), Mark_ is a
        # part Unity measures (the doorway the tutorial's door button covers); both stay their own objects too
        # 3 Dec 2026 (the tutorial's sky island, D86): Bob_ floats up and down in Unity (the floating rocks)
        if o.name.startswith(("Sway_", "Drift_", "Spin_", "Photo_", "Hinge_", "Mark_", "Bob_")):
            moving.append((o, c))
        else:
            key = c.data.materials[0].name if c.data.materials else "DIO_Solid"
            if cuts and key == "DIO_Solid":
                mid = sum((c.matrix_world @ Vector(p)).x for p in c.bound_box) / 8
                key += next((s for x, s in cuts if mid < x), "")
            groups.setdefault(key, []).append(c)
    final = []
    for mat, objs in groups.items():
        final.append(join(objs, "Static_" + mat.replace("DIO_", "")))
    renamed = []
    for o, c in moving:
        base = o.name
        o.name = base + "__orig"
        renamed.append((o, base))
        c.name = base
        final.append(c)
    cam = bpy.data.objects["DioramaCamera"]
    bpy.ops.object.select_all(action="DESELECT")
    for c in final:
        c.select_set(True)
    cam.select_set(True)
    for shot in bpy.data.objects:                 # v1.8 (14 Nov 2026): the menu town's screen shots go with the FBX too
        if shot.type == "CAMERA" and shot.name.startswith("DioramaCamera_"):
            shot.select_set(True)
    bpy.context.view_layer.objects.active = cam
    os.makedirs(out_dir, exist_ok=True)
    path = os.path.join(out_dir, "Diorama_" + name + ".fbx")
    kw = dict(filepath=path, use_selection=True, object_types={"MESH", "CAMERA", "EMPTY"}, apply_unit_scale=True,
              apply_scale_options="FBX_SCALE_UNITS", axis_forward="-Z", axis_up="Y", use_mesh_modifiers=True,
              mesh_smooth_type="FACE", bake_space_transform=False, add_leaf_bones=False, use_custom_props=False,
              # 14 Nov 2026: Blender triangulates every face itself; left to Unity, about 370 bent many-sided faces of
              # the menu town were "self-intersecting" and dropped on import (small holes)
              use_triangles=True)
    try:
        bpy.ops.export_scene.fbx(colors_type="SRGB", **kw)
    except TypeError:
        bpy.ops.export_scene.fbx(**kw)
    for c in list(coll.objects):
        me = c.data
        bpy.data.objects.remove(c, do_unlink=True)
        if me and me.users == 0:
            bpy.data.meshes.remove(me)
    bpy.data.collections.remove(coll)
    for o, base in renamed:
        o.name = base
    return path, os.path.getsize(path), len(final)


# ================================================================ parts with real shape (8 Nov 2026, Iteration 27)
# Detail level: LOD = 'high' for props seen close (the kitchen), 'low' for props seen across a street or plaza
# (the menu and campus vehicles): moulded panels subdivide once instead of twice and wheels use fewer segments, about
# a third of the triangles; at that distance they look the same.
def _soft_level():
    # 'far' (10 Nov 2026): props a long way off (under a porch across a road): no subdivision at all
    return {'high': 2, 'low': 1}.get(LOD, 0)


def _wheel_segs(major, minor):
    if LOD == 'high':
        return (major, minor)
    if LOD == 'low':
        return (max(20, int(major * 0.65)), max(6, int(minor * 0.6)))
    return (max(14, int(major * 0.45)), max(5, int(minor * 0.5)))

# The developer: the old scooters, bicycles and kitchenware "look terrible", clip and don't connect. The props below
# are modelled at real size around the world origin with the ground at z = 0 (x forward), joined with their origin
# on the ground (assemble), then placed with place_on_ground() and checked with clash_report() / float_report().

def tube(name, pts, r, color, mat='DIO_Solid', smooth=False, sides=12, caps=True):
    """A round tube through the points (frames, handlebars, hoses, rails, handles). smooth=True bends through them."""
    if LOD == 'far':          # far-away props: six-sided tubes
        sides = min(sides, 6)
    cu = bpy.data.curves.new(name, 'CURVE')
    cu.dimensions = '3D'
    cu.bevel_depth = r
    cu.bevel_resolution = max(0, sides // 4 - 1)
    cu.use_fill_caps = caps
    cu.resolution_u = (4 if LOD == 'far' else 10) if smooth else 1
    if smooth:
        sp = cu.splines.new('BEZIER')
        sp.bezier_points.add(len(pts) - 1)
        for bp, p in zip(sp.bezier_points, pts):
            bp.co = p
            bp.handle_left_type = bp.handle_right_type = 'AUTO'
    else:
        sp = cu.splines.new('POLY')
        sp.points.add(len(pts) - 1)
        for pp, p in zip(sp.points, pts):
            pp.co = (p[0], p[1], p[2], 1.0)
    o = bpy.data.objects.new(name, cu)
    bpy.context.scene.collection.objects.link(o)
    select_only(o)
    bpy.ops.object.convert(target='MESH')
    o = bpy.context.active_object
    o.name = name
    return finish(o, color, mat=mat, bevel=0, angle=70)


def rounded(pts, radius, steps=4):
    """A polyline with its corners rounded off (for tubes that bend like real metal)."""
    pts = [Vector(p) for p in pts]
    out = [pts[0]]
    for i in range(1, len(pts) - 1):
        a, b, c = pts[i - 1], pts[i], pts[i + 1]
        d1, d2 = (a - b), (c - b)
        r = min(radius, d1.length / 2, d2.length / 2)
        p1, p2 = b + d1.normalized() * r, b + d2.normalized() * r
        for k in range(steps + 1):
            t = k / steps
            out.append((1 - t) ** 2 * p1 + 2 * (1 - t) * t * b + t ** 2 * p2)
    out.append(pts[-1])
    return [tuple(p) for p in out]


def arc_pts(center, radius, a0, a1, n=12, plane='xz'):
    """Points on a circular arc (degrees), in the x-z plane (or y-z) around center."""
    cx, cy, cz = center
    out = []
    for k in range(n + 1):
        a = math.radians(a0 + (a1 - a0) * k / n)
        if plane == 'xz':
            out.append((cx + math.cos(a) * radius, cy, cz + math.sin(a) * radius))
        else:
            out.append((cx, cy + math.cos(a) * radius, cz + math.sin(a) * radius))
    return out


def lathe(name, profile, color, loc=(0, 0, 0), segs=40, mat='DIO_Solid', rot=(0, 0, 0), angle=50):
    """Turn a profile of (radius, z) points around the z axis, like a potter's wheel (pots, bowls, cups, kettles,
    bottles, jars, gas tanks). A closed loop of points gives a solid with a wall thickness; r = 0 closes the middle."""
    if LOD == 'far':
        segs = max(10, segs // 2)
    me = bpy.data.meshes.new(name)
    bm = bmesh.new()
    rings = []
    for k in range(segs):
        a = k / segs * math.tau
        ring, centre = [], {}
        for i, (r, z) in enumerate(profile):
            if r < 1e-6:
                if i not in centre:
                    centre[i] = None
                ring.append(('c', i, z))
            else:
                ring.append(bm.verts.new((r * math.cos(a), r * math.sin(a), z)))
        rings.append(ring)
    centres = {}
    for ring in rings:
        for j, v in enumerate(ring):
            if isinstance(v, tuple):
                if v[1] not in centres:
                    centres[v[1]] = bm.verts.new((0, 0, v[2]))
                ring[j] = centres[v[1]]
    n = len(profile)
    # a ring (both ends off the axis: a foot ring, a collar, a stool's skirt) closes back to its first point
    ring_loop = profile[0][0] > 1e-6 and profile[-1][0] > 1e-6
    for k in range(segs):
        A, Bn = rings[k], rings[(k + 1) % segs]
        for i in range(n if ring_loop else n - 1):
            i2 = (i + 1) % n
            f = []
            for v in (A[i], Bn[i], Bn[i2], A[i2]):
                if v not in f:
                    f.append(v)
            if len(f) >= 3:
                try:
                    bm.faces.new(f)
                except ValueError:
                    pass
    bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=1e-6)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bm.to_mesh(me); bm.free()
    o = bpy.data.objects.new(name, me)
    bpy.context.scene.collection.objects.link(o)
    o.location = loc
    o.rotation_euler = rot
    return finish(o, color, mat=mat, bevel=0, angle=angle)


def shell(outer, thick, lip=True):
    """A vessel's profile with a wall: the outer curve (radius, z) from the middle of the bottom up to the rim, then
    back down inside at `thick`, with a rounded lip. Feed to lathe()."""
    pts = [Vector(p) for p in outer]
    inner = []
    for i, p in enumerate(pts):
        a = pts[max(i - 1, 0)]
        b = pts[min(i + 1, len(pts) - 1)]
        t = (b - a).normalized()
        n = Vector((-t.y, t.x))           # left of the way up: the inside of the vessel
        q = p + n * thick
        inner.append(Vector((max(q.x, 0.0), q.y)))
    inner[0] = Vector((0.0, pts[0].y + thick))
    rim_o, rim_i = pts[-1], inner[-1]
    mid = (rim_o + rim_i) / 2
    top = [tuple(mid + Vector((0, thick * 0.5)))] if lip else []
    return [tuple(p) for p in pts] + top + [tuple(p) for p in reversed(inner)]


def hull(name, bot, top, z0, z1, color, yc=0.0, bevel=0.04, segments=4, mat='DIO_Solid', cutters=(), smooth=True,
         soft=False):
    """A six-sided block: a bottom rectangle (x0, x1, half width) at z0 and a top one at z1, so it can slant and
    taper (scooter panels, car bodies, cabinets). Optional cutters are cut out first."""
    me = bpy.data.meshes.new(name)
    bm = bmesh.new()
    vs = []
    for (x0, x1, hw), z in ((bot, z0), (top, z1)):
        vs += [bm.verts.new((x0, yc - hw, z)), bm.verts.new((x1, yc - hw, z)), bm.verts.new((x1, yc + hw, z)),
               bm.verts.new((x0, yc + hw, z))]
    bm.faces.new(vs[0:4][::-1]); bm.faces.new(vs[4:8])
    for i in range(4):
        j = (i + 1) % 4
        bm.faces.new([vs[i], vs[j], vs[j + 4], vs[i + 4]])
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bm.to_mesh(me); bm.free()
    o = bpy.data.objects.new(name, me)
    bpy.context.scene.collection.objects.link(o)
    for c in cutters:
        cut(o, c)
    if not soft:
        return finish(o, color, mat=mat, bevel=bevel, segments=segments, smooth=smooth, angle=35)
    # soft: a moulded panel (scooter and car bodies, seats): rounded edges, then subdivided smooth
    finish(o, color, mat=mat, bevel=bevel, segments=2, smooth=False)
    for m in o.modifiers:
        if m.type == 'BEVEL':
            m.limit_method = 'NONE'
    sub = o.modifiers.new('Soft', 'SUBSURF')
    sub.levels = sub.render_levels = _soft_level()
    select_only(o)
    bpy.ops.object.shade_smooth()
    return o


def cut(obj, cutter, keep=False):
    """Boolean: cut the cutter's shape out of obj (then delete the cutter unless keep)."""
    m = obj.modifiers.new('Cut', 'BOOLEAN')
    m.operation = 'DIFFERENCE'
    m.object = cutter
    m.solver = 'EXACT'
    select_only(obj)
    if obj.modifiers[0] is not m:      # cut before any bevel
        bpy.ops.object.modifier_move_to_index(modifier=m.name, index=0)
    bpy.ops.object.modifier_apply(modifier=m.name)
    if not keep:
        bpy.data.objects.remove(cutter, do_unlink=True)


def cutter_box(size, loc, rot=(0, 0, 0)):
    bpy.ops.mesh.primitive_cube_add(size=1, location=loc, rotation=rot)
    o = bpy.context.active_object
    o.scale = size
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    return o


def cutter_cyl(r, depth, loc, rot=(0, 0, 0), verts=32):
    bpy.ops.mesh.primitive_cylinder_add(vertices=verts, radius=r, depth=depth, location=loc, rotation=rot)
    return bpy.context.active_object


def arc_shell(name, center, radius, width, a0, a1, thick, color, segs=16, mat='DIO_Solid'):
    """A curved strip around the y axis through center (mudguards, fenders): from angle a0 to a1 (degrees, 0 = +x,
    90 = up), width along y, thickness outwards."""
    me = bpy.data.meshes.new(name)
    bm = bmesh.new()
    rows = []
    for k in range(segs + 1):
        a = math.radians(a0 + (a1 - a0) * k / segs)
        x, z = center[0] + math.cos(a) * radius, center[2] + math.sin(a) * radius
        rows.append([bm.verts.new((x, center[1] - width / 2, z)), bm.verts.new((x, center[1] + width / 2, z))])
    for k in range(segs):
        bm.faces.new([rows[k][0], rows[k + 1][0], rows[k + 1][1], rows[k][1]])
    bm.to_mesh(me); bm.free()
    o = bpy.data.objects.new(name, me)
    bpy.context.scene.collection.objects.link(o)
    s = o.modifiers.new('Thick', 'SOLIDIFY')
    s.thickness = thick
    s.offset = 0.0
    select_only(o)
    bpy.ops.object.modifier_apply(modifier=s.name)
    return finish(o, color, mat=mat, bevel=0, angle=50)


def torus(name, R, r, loc, color, rot=(math.pi / 2, 0, 0), segs=(36, 12), mat='DIO_Solid'):
    if LOD == 'far':
        segs = (max(10, segs[0] // 2), max(4, segs[1] // 2))
    bpy.ops.mesh.primitive_torus_add(major_radius=R, minor_radius=r, major_segments=segs[0], minor_segments=segs[1],
                                     location=loc, rotation=rot)
    o = bpy.context.active_object
    o.name = name
    return finish(o, color, mat=mat, bevel=0, angle=80)


def ball(name, r, loc, color, scale=(1, 1, 1), segs=24, mat='DIO_Solid'):
    """A smooth UV sphere (fruit, knobs, finials)."""
    if LOD == 'far':
        segs = max(8, segs // 2)
    bpy.ops.mesh.primitive_uv_sphere_add(segments=segs, ring_count=max(4, segs // 2), radius=r, location=loc)
    o = bpy.context.active_object
    o.name = name
    o.scale = scale
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    return finish(o, color, mat=mat, bevel=0, angle=80)


def assemble(parts, name, loc=(0, 0, 0), rot=0.0, lean=0.0, pivot=(0, 0, 0)):
    """Join parts built around the world origin; the origin stays at pivot (on the ground); then place and turn."""
    o = join(parts, name, apply=True)
    set_origin(o, Vector(pivot))
    o.location = Vector(loc) + Vector(pivot)
    o.rotation_euler = (lean, 0, rot)
    return o


def ground_at(x, y, top=3.0, skip_mats=('DIO_Foliage', 'DIO_Grass', 'DIO_Sky')):
    """The height of the first solid, upward-facing surface under (x, y), looking down from z = top."""
    dg = bpy.context.evaluated_depsgraph_get()
    origin = Vector((x, y, top))
    for _ in range(40):
        hit, loc, nrm, _i, ob, _m = bpy.context.scene.ray_cast(dg, origin, Vector((0, 0, -1)))
        if not hit:
            return 0.0, None
        mat = ob.data.materials[0].name if ob.type == 'MESH' and ob.data.materials else ''
        if mat in skip_mats or nrm.z < 0.7:
            origin = loc - Vector((0, 0, 0.0005))
            continue
        return loc.z, ob.name
    return 0.0, None


def place_on_ground(builder, name, x, y, rot=0.0, footprint=((0, 0),), sink=0.004, top=3.0, **kw):
    """Find the ground under each footprint point (local x, y; turned by rot), warn if it isn't level, then build
    the object there with its tyres or feet sunk a few millimetres (no gap, no visible clipping)."""
    hs = []
    for fx, fy in footprint:
        wx = x + fx * math.cos(rot) - fy * math.sin(rot)
        wy = y + fx * math.sin(rot) + fy * math.cos(rot)
        # a small cluster of rays, the highest wins: a single ray can fall through the gap between two paving tiles
        hs.append(max((ground_at(wx + dx, wy + dy, top=top) for dx, dy in ((0, 0), (0.1, 0.1), (-0.1, 0.1),
                                                                            (0.1, -0.1), (-0.1, -0.1))),
                      key=lambda h: h[0]))
    zs = [h for h, _ in hs]
    if max(zs) - min(zs) > 0.02:
        print(f'WARNING {name}: uneven ground under it {[(round(z, 3), n) for z, n in hs]}')
    return mark_standing(builder(name, (x, y, max(zs) - sink), rot=rot, **kw))


def clash_report(names, ignore_prefix=(), ground_tol=0.012):
    """Which objects do these objects pass through? Returns [(name, other, crossing triangle pairs)]. The ground
    each stands on (anything whose top is within ground_tol of its lowest point) is ignored."""
    from mathutils.bvhtree import BVHTree
    dg = bpy.context.evaluated_depsgraph_get()
    cache = {}

    def tree(o):
        if o.name not in cache:
            bm = bmesh.new()
            bm.from_object(o, dg)
            bm.transform(o.matrix_world)
            zmin = min((v.co.z for v in bm.verts), default=0)
            cache[o.name] = (BVHTree.FromBMesh(bm), zmin)
            bm.free()
        return cache[o.name]

    def bbox(o):
        pts = [o.matrix_world @ Vector(c) for c in o.bound_box]
        return [min(p[i] for p in pts) for i in range(3)], [max(p[i] for p in pts) for i in range(3)]

    out = []
    meshes = [o for o in bpy.data.objects if o.type == 'MESH' and o.name != 'SkyBackdrop']
    for n in names:
        a = bpy.data.objects.get(n)
        if a is None:
            continue
        lo, hi = bbox(a)
        ta, zmin = tree(a)
        for b in meshes:
            if b is a or b.name.startswith(ignore_prefix):
                continue
            blo, bhi = bbox(b)
            if any(blo[i] > hi[i] or bhi[i] < lo[i] for i in range(3)):
                continue
            if bhi[2] <= zmin + ground_tol:
                continue
            pairs = ta.overlap(tree(b)[0])
            if pairs:
                out.append((n, b.name, len(pairs)))
    return out


def float_report(names=None, gap=0.012, skip_prefix=('Drift_', 'Cloud', 'Hill', 'Sky')):
    """Objects that touch nothing: none of their vertices comes within `gap` of another object's surface and they
    pass through nothing (they would look stuck in the air). Returns their names."""
    from mathutils.bvhtree import BVHTree
    dg = bpy.context.evaluated_depsgraph_get()
    meshes = [o for o in bpy.data.objects if o.type == 'MESH' and o.name != 'SkyBackdrop']
    data = {}
    for o in meshes:
        bm = bmesh.new()
        bm.from_object(o, dg)
        bm.transform(o.matrix_world)
        vs = [v.co.copy() for v in bm.verts]
        lo = Vector((min(v.x for v in vs), min(v.y for v in vs), min(v.z for v in vs))) if vs else Vector()
        hi = Vector((max(v.x for v in vs), max(v.y for v in vs), max(v.z for v in vs))) if vs else Vector()
        data[o.name] = (BVHTree.FromBMesh(bm), vs, lo, hi)
        bm.free()
    out = []
    objs = [bpy.data.objects[n] for n in names] if names else meshes
    for o in objs:
        if o.name.startswith(skip_prefix) or o.name not in data:
            continue
        ta, vs, lo, hi = data[o.name]
        touching = False
        for b in meshes:
            if b is o:
                continue
            tb, _vb, blo, bhi = data[b.name]
            if any(blo[i] > hi[i] + gap or bhi[i] < lo[i] - gap for i in range(3)):
                continue
            if ta.overlap(tb):
                touching = True
                break
            step = max(1, len(vs) // 400)
            if any(tb.find_nearest(v, gap)[0] is not None for v in vs[::step]):
                touching = True
                break
        if not touching:
            out.append(o.name)
    return out


# ---------------------------------------------------------------- vehicles
def bicycle(name, loc=(0, 0, 0), rot=0.0, color='#c8453b', basket=True, lean=math.radians(4)):
    """A city bicycle (basikal): diamond frame, spoked wheels, mudguards, chain ring and cranks, saddle, front
    basket, and a kickstand it leans on. Wheels 0.36 m in radius, 1.05 m apart; x is forward."""
    R, t = 0.335, 0.024
    ra, fa = Vector((-0.52, 0, R + t)), Vector((0.53, 0, R + t))
    bb = Vector((-0.02, 0, 0.30))
    st, ht, hb = Vector((-0.17, 0, 0.84)), Vector((0.39, 0, 0.88)), Vector((0.43, 0, 0.72))
    p, fr, metal, dark = [], 0.019, '#b9c1c7', '#3a4148'
    p.append(tube(name + '_Top', [st, ht], fr, color))
    p.append(tube(name + '_Down', [bb, hb], fr * 1.15, color))
    p.append(tube(name + '_SeatT', [bb, st + Vector((0.01, 0, 0.03))], fr, color))
    p.append(tube(name + '_HeadT', [hb + Vector((0.01, 0, -0.03)), ht + Vector((-0.005, 0, 0.05))], 0.025, color))
    for s in (-1, 1):
        y = Vector((0, s * 0.055, 0))
        p.append(tube(name + f'_Chain{s}', [bb + y * 0.6, ra + y], 0.011, color))
        p.append(tube(name + f'_Stay{s}', [st + Vector((-0.01, 0, -0.03)) + y * 0.3, ra + y], 0.010, color))
        p.append(tube(name + f'_Fork{s}', [hb + y * 0.5, hb + y + Vector((0.04, 0, -0.12)), fa + y], 0.012, color,
                      smooth=True))
    p.append(ball(name + '_BB', 0.034, tuple(bb), color, segs=16))
    p.append(tube(name + '_Post', [st, st + Vector((-0.035, 0, 0.12))], 0.013, metal))
    sad = st + Vector((-0.04, 0, 0.15))
    p.append(hull(name + '_Saddle', (sad.x - 0.12, sad.x - 0.0, 0.075), (sad.x - 0.12, sad.x - 0.01, 0.085),
                  sad.z - 0.02, sad.z + 0.035, '#2b2b2b', bevel=0.025, soft=True))
    p.append(hull(name + '_SaddleNose', (sad.x - 0.04, sad.x + 0.13, 0.03), (sad.x - 0.04, sad.x + 0.12, 0.035),
                  sad.z - 0.01, sad.z + 0.03, '#2b2b2b', bevel=0.012, soft=True))
    bar_c = ht + Vector((0.05, 0, 0.12))
    p.append(tube(name + '_Stem', [ht, ht + Vector((-0.01, 0, 0.09)), bar_c], 0.014, metal, smooth=True))
    bar = [bar_c + Vector((-0.13, -0.28, 0.01)), bar_c + Vector((-0.03, -0.22, 0)), bar_c + Vector((0, -0.1, 0)),
           bar_c + Vector((0, 0.1, 0)), bar_c + Vector((-0.03, 0.22, 0)), bar_c + Vector((-0.13, 0.28, 0.01))]
    p.append(tube(name + '_Bar', bar, 0.012, metal, smooth=True))
    for s in (-1, 1):
        g = bar_c + Vector((-0.11, s * 0.24, 0.01))
        p.append(tube(name + f'_Grip{s}', [g, g + Vector((-0.025, s * 0.075, 0))], 0.017, '#3a3a3a'))
        p.append(tube(name + f'_Brake{s}', [bar_c + Vector((-0.02, s * 0.17, 0)), bar_c + Vector((-0.08, s * 0.24, -0.03))],
                      0.006, metal))
    for k, a in enumerate((ra, fa)):
        p.append(torus(name + f'_Tyre{k}', R, t, tuple(a), '#262626', segs=_wheel_segs(44, 10)))
        p.append(torus(name + f'_Rim{k}', R - t - 0.004, 0.009, tuple(a), metal, segs=_wheel_segs(44, 6)))
        p.append(cyl(name + f'_Hub{k}', 0.022, 0.1, tuple(a), metal, verts=14, rot=(math.pi / 2, 0, 0), bevel=0))
        for j in range(18):
            ang = j / 18 * math.tau
            side = 0.04 if j % 2 else -0.04
            rim = a + Vector((math.cos(ang) * (R - t - 0.01), 0, math.sin(ang) * (R - t - 0.01)))
            p.append(tube(name + f'_Spoke{k}_{j}', [a + Vector((0, side, 0)), rim], 0.0035, metal, sides=4, caps=False))
        a0, a1 = (25, 175) if k else (5, 155)
        p.append(arc_shell(name + f'_Guard{k}', tuple(a), R + 0.045, 0.06, a0, a1, 0.008, color))
        # mudguard stays from the guard down to the axle
        for s in (-1, 1):
            ang = math.radians(a1 - 25 if k == 0 else a0 + 25)
            gp = a + Vector((math.cos(ang) * (R + 0.04), s * 0.035, math.sin(ang) * (R + 0.04)))
            p.append(tube(name + f'_GuardStay{k}{s}', [gp, a + Vector((0, s * 0.05, 0))], 0.004, metal, sides=4))
    p.append(cyl(name + '_Ring', 0.095, 0.012, tuple(bb + Vector((0, 0.07, 0))), metal, verts=32, rot=(math.pi / 2, 0, 0),
                 bevel=0))
    p.append(cyl(name + '_Cog', 0.04, 0.012, tuple(ra + Vector((0, 0.07, 0))), metal, verts=20, rot=(math.pi / 2, 0, 0),
                 bevel=0))
    for s, ang in ((1, -0.6), (-1, -0.6 + math.pi)):
        e = bb + Vector((math.cos(ang) * 0.16, s * 0.085, math.sin(ang) * 0.16))
        p.append(tube(name + f'_Crank{s}', [bb + Vector((0, s * 0.075, 0)), e], 0.012, metal))
        p.append(box(name + f'_Pedal{s}', (0.1, 0.07, 0.022), tuple(e + Vector((0, s * 0.045, 0))), '#3a3a3a', bevel=0.005))
    p.append(tube(name + '_ChainLoop', [bb + Vector((0, 0.075, 0.095)), ra + Vector((0, 0.075, 0.04)),
                                        ra + Vector((0, 0.075, -0.04)), bb + Vector((0, 0.075, -0.095))], 0.006, '#4a4f55'))
    if basket:
        bc = fa + Vector((0.07, 0, 0.42))
        p.append(hull(name + '_BasketBase', (bc.x - 0.15, bc.x + 0.15, 0.17), (bc.x - 0.15, bc.x + 0.15, 0.17),
                      bc.z - 0.008, bc.z + 0.008, dark, bevel=0.004, segments=1))
        for zz in (0.1, 0.2):
            ring = rounded([(bc.x - 0.16, -0.18, bc.z + zz), (bc.x + 0.17, -0.18, bc.z + zz), (bc.x + 0.17, 0.18, bc.z + zz),
                            (bc.x - 0.16, 0.18, bc.z + zz), (bc.x - 0.16, -0.18, bc.z + zz)], 0.04)
            p.append(tube(name + f'_BasketRim{zz}', ring, 0.006 if zz < 0.2 else 0.008, dark))
        for j in range(7):
            yy = -0.15 + j * 0.05
            for xx, dx in ((bc.x - 0.15, -0.01), (bc.x + 0.15, 0.02)):
                p.append(tube(name + f'_BasketW{j}_{dx}', [(xx, yy, bc.z), (xx + dx, yy, bc.z + 0.2)], 0.004, dark, sides=4))
        for j in range(6):
            xx = bc.x - 0.13 + j * 0.055
            for yy in (-0.17, 0.17):
                p.append(tube(name + f'_BasketS{j}_{yy}', [(xx, yy, bc.z), (xx, yy * 1.06, bc.z + 0.2)], 0.004, dark, sides=4))
        p.append(tube(name + '_BasketStay', [fa + Vector((0.0, 0, 0.0)), (bc.x - 0.05, 0, bc.z - 0.006)], 0.008, dark))
        p.append(tube(name + '_BasketHook', [(bc.x - 0.16, 0, bc.z + 0.19), bar_c + Vector((0.0, 0, -0.01))], 0.008, dark))
    # a kickstand on the left reaching the ground once the bicycle leans onto it
    foot = Vector((-0.3, -0.2, 0.2 * math.tan(lean) + 0.0095))    # the tube's round end rests on the ground
    p.append(tube(name + '_Stand', [bb + Vector((-0.08, -0.04, -0.02)), foot], 0.01, dark))
    return assemble(p, name, loc, rot, lean)


def scooter(name, loc=(0, 0, 0), rot=0.0, color='#2f62b8', lean=math.radians(5)):
    """A step-through scooter (skuter, parked all over Malaysia): rounded body panels, a seat, a leg shield, a
    headlight, mirrors, forks, small wheels with disc brakes, mudguards, an exhaust, a grab rail, a number plate and
    a side stand it leans on. 1.85 m long; x is forward."""
    p, dark, metal, black = [], '#3a3d42', '#b9c1c7', '#232527'
    fa, ra = Vector((0.64, 0, 0.27)), Vector((-0.58, 0, 0.27))
    p.append(hull(name + '_Rear', (-0.84, -0.04, 0.15), (-0.92, 0.04, 0.19), 0.50, 0.71, color, bevel=0.06, soft=True))
    p.append(hull(name + '_Tunnel', (-0.30, 0.06, 0.14), (-0.30, 0.02, 0.14), 0.33, 0.58, color, bevel=0.04, soft=True))
    p.append(hull(name + '_Floor', (-0.12, 0.42, 0.17), (-0.12, 0.42, 0.17), 0.30, 0.37, black, bevel=0.02, soft=True))
    p.append(hull(name + '_Shield', (0.36, 0.55, 0.19), (0.50, 0.64, 0.15), 0.30, 0.99, color, bevel=0.05, soft=True))
    p.append(hull(name + '_ShieldIn', (0.31, 0.40, 0.17), (0.44, 0.52, 0.13), 0.36, 0.95, dark, bevel=0.03, soft=True))
    p.append(hull(name + '_Head', (0.50, 0.74, 0.13), (0.50, 0.70, 0.11), 0.96, 1.11, color, bevel=0.04, soft=True))
    p.append(hull(name + '_Lamp', (0.70, 0.77, 0.07), (0.69, 0.75, 0.065), 0.99, 1.07, '#fff1c4', mat='DIO_Glow',
                  bevel=0.015))
    p.append(hull(name + '_Seat', (-0.80, -0.08, 0.165), (-0.78, -0.12, 0.15), 0.68, 0.81, '#2b2b2b', bevel=0.045, soft=True))
    p.append(hull(name + '_Engine', (-0.62, -0.06, 0.05), (-0.60, -0.10, 0.045), 0.17, 0.46, '#55595e', yc=-0.135,
                  bevel=0.03, soft=True))
    p.append(hull(name + '_Tail', (-0.935, -0.895, 0.09), (-0.945, -0.905, 0.09), 0.60, 0.67, '#e0453a', mat='DIO_Glow',
                  bevel=0.01))
    p.append(hull(name + '_Plate', (-0.93, -0.90, 0.11), (-0.93, -0.90, 0.11), 0.47, 0.57, '#1b1d1f', bevel=0.006))
    p.append(tube(name + '_PlateArm', [(-0.85, 0, 0.52), (-0.915, 0, 0.53)], 0.012, black))
    for k, a in enumerate((ra, fa)):
        p.append(torus(name + f'_Tyre{k}', 0.2, 0.07, tuple(a), '#262626', segs=_wheel_segs(40, 12)))
        p.append(cyl(name + f'_Rim{k}', 0.155, 0.1, tuple(a), metal, verts=32, rot=(math.pi / 2, 0, 0), bevel=0.01))
        p.append(cyl(name + f'_Hub{k}', 0.045, 0.16, tuple(a), '#7c858c', verts=16, rot=(math.pi / 2, 0, 0), bevel=0.005))
        p.append(cyl(name + f'_Disc{k}', 0.11, 0.008, tuple(a + Vector((0, -0.075, 0))), '#9aa3a9', verts=32,
                     rot=(math.pi / 2, 0, 0), bevel=0))
    p.append(arc_shell(name + '_FrontGuard', tuple(fa), 0.3, 0.15, 15, 150, 0.02, color))
    p.append(arc_shell(name + '_RearGuard', tuple(ra), 0.3, 0.14, 100, 178, 0.02, black))
    for s in (-1, 1):
        p.append(tube(name + f'_Fork{s}', [(0.56, s * 0.075, 0.98), (fa.x, s * 0.075, fa.z)], 0.026, metal))
    p.append(tube(name + '_Bar', [(0.60, -0.36, 1.07), (0.62, -0.12, 1.09), (0.62, 0.12, 1.09), (0.60, 0.36, 1.07)],
                  0.014, '#3a3a3a', smooth=True))
    for s in (-1, 1):
        p.append(cyl(name + f'_Grip{s}', 0.022, 0.12, (0.6, s * 0.31, 1.07), black, verts=14, rot=(math.pi / 2, 0, 0),
                     bevel=0.004))
        p.append(tube(name + f'_Lever{s}', [(0.62, s * 0.2, 1.1), (0.66, s * 0.3, 1.1)], 0.007, metal))
        p.append(tube(name + f'_MirrorArm{s}', [(0.6, s * 0.22, 1.1), (0.59, s * 0.27, 1.17), (0.58, s * 0.3, 1.21)],
                      0.007, black, smooth=True))
        p.append(ball(name + f'_Mirror{s}', 0.05, (0.58, s * 0.32, 1.235), black, scale=(0.35, 1.6, 0.9), segs=16))
        p.append(tube(name + f'_Rail{s}', [(-0.38, s * 0.185, 0.68), (-0.40, s * 0.19, 0.76), (-0.80, s * 0.185, 0.78),
                                           (-0.9, s * 0.12, 0.79)], 0.012, '#4a4f55', smooth=True))
        p.append(tube(name + f'_RailPost{s}', [(-0.88, s * 0.13, 0.79), (-0.86, s * 0.13, 0.68)], 0.011, '#4a4f55'))
    p.append(tube(name + '_RailBack', [(-0.9, -0.12, 0.79), (-0.93, 0, 0.79), (-0.9, 0.12, 0.79)], 0.012, '#4a4f55',
                  smooth=True))
    p.append(tube(name + '_Pipe', [(-0.10, 0.04, 0.22), (-0.28, 0.13, 0.21), (-0.42, 0.17, 0.28)], 0.022, '#6b7075',
                  smooth=True))
    p.append(cyl(name + '_Muffler', 0.07, 0.42, (-0.6, 0.17, 0.33), '#55595e', verts=24, rot=(0, math.radians(80), 0),
                 bevel=0.01))
    p.append(cyl(name + '_MufflerTip', 0.03, 0.06, (-0.83, 0.17, 0.37), metal, verts=14, rot=(0, math.radians(80), 0),
                 bevel=0))
    p.append(hull(name + '_HeatShield', (-0.68, -0.48, 0.03), (-0.68, -0.48, 0.03), 0.37, 0.41, metal, yc=0.235,
                  bevel=0.01))
    foot = Vector((-0.12, -0.33, 0.33 * math.tan(lean) + 0.012))   # the stand's tip rests on its foot plate
    p.append(tube(name + '_Stand', [(-0.06, -0.15, 0.2), foot], 0.013, black))
    p.append(box(name + '_StandFoot', (0.06, 0.04, 0.012), tuple(foot + Vector((0, 0, -0.006))), black, bevel=0.003))
    return assemble(p, name, loc, rot, lean)


def car(name, loc=(0, 0, 0), rot=0.0, color='#c8453b'):
    """A small Malaysian hatchback: a rounded body with wheel arches cut out, glass cabin, roof, lights, grille,
    bumpers, mirrors, door lines and handles, alloy wheels, black number plates. 3.75 m long; x is forward."""
    p, glass, black, metal = [], '#6f8fa3', '#232527', '#b9c1c7'
    cutters = [cutter_cyl(0.37, 2.0, (wx, 0, 0.33), rot=(math.pi / 2, 0, 0)) for wx in (1.2, -1.2)]
    p.append(hull(name + '_Body', (-1.82, 1.84, 0.79), (-1.86, 1.80, 0.80), 0.22, 0.88, color, bevel=0.12,
                  cutters=cutters))
    p.append(hull(name + '_Bonnet', (0.4, 1.78, 0.78), (0.55, 1.62, 0.74), 0.86, 0.98, color, bevel=0.08, soft=True))
    p.append(hull(name + '_Cabin', (-1.78, 0.62, 0.77), (-1.62, 0.02, 0.66), 0.86, 1.46, glass, bevel=0.08, soft=True))
    p.append(hull(name + '_Roof', (-1.66, 0.06, 0.69), (-1.6, 0.0, 0.66), 1.42, 1.5, color, bevel=0.035, soft=True))
    for s in (-1, 1):
        p.append(tube(name + f'_PillarA{s}', [(0.6, s * 0.765, 0.88), (0.03, s * 0.66, 1.45)], 0.035, color))
        # the cabin's sides lean in (0.77 at the waist, 0.66 at the roof): the pillars follow them
        p.append(tube(name + f'_PillarB{s}', [(-0.37, s * 0.768, 0.88), (-0.37, s * 0.672, 1.44)], 0.035, color))
        p.append(tube(name + f'_PillarC{s}', [(-1.64, s * 0.768, 0.88), (-1.5, s * 0.672, 1.44)], 0.07, color))
        p.append(hull(name + f'_Mirror{s}', (0.48, 0.62, 0.07), (0.48, 0.6, 0.06), 1.0, 1.1, color, yc=s * 0.86,
                      bevel=0.02, soft=True))
        p.append(hull(name + f'_Lamp{s}', (1.74, 1.85, 0.2), (1.72, 1.82, 0.18), 0.68, 0.8, '#fff1c4', yc=s * 0.52,
                      mat='DIO_Glow', bevel=0.02))
        p.append(hull(name + f'_Tail{s}', (-1.9, -1.8, 0.12), (-1.9, -1.8, 0.12), 0.7, 0.88, '#e0453a', yc=s * 0.64,
                      mat='DIO_Glow', bevel=0.02))
        for dx in (0.15, -0.75):
            p.append(hull(name + f'_Handle{s}{dx}', (dx, dx + 0.14, 0.012), (dx, dx + 0.14, 0.012), 0.76, 0.79, metal,
                          yc=s * 0.805, bevel=0.005))
        p.append(box(name + f'_DoorLine{s}', (0.015, 0.012, 0.5), (-0.35, s * 0.8, 0.6), black, bevel=0))
    p.append(hull(name + '_Grille', (1.83, 1.86, 0.4), (1.81, 1.84, 0.4), 0.5, 0.64, black, bevel=0.02))
    p.append(hull(name + '_BumperF', (1.72, 1.92, 0.78), (1.72, 1.9, 0.78), 0.22, 0.42, '#3a3d42', bevel=0.05, soft=True))
    p.append(hull(name + '_BumperR', (-1.94, -1.75, 0.78), (-1.92, -1.75, 0.78), 0.22, 0.42, '#3a3d42', bevel=0.05, soft=True))
    p.append(box(name + '_PlateF', (0.02, 0.5, 0.11), (1.925, 0, 0.33), black, bevel=0.005))
    p.append(box(name + '_PlateR', (0.02, 0.5, 0.11), (-1.955, 0, 0.6), black, bevel=0.005))
    for k, (wx, wy) in enumerate([(1.2, 0.68), (1.2, -0.68), (-1.2, 0.68), (-1.2, -0.68)]):
        a = (wx, wy, 0.31)
        side = 1 if wy > 0 else -1
        p.append(torus(name + f'_Tyre{k}', 0.22, 0.09, a, '#262626', segs=_wheel_segs(40, 12)))
        p.append(cyl(name + f'_Alloy{k}', 0.17, 0.12, a, metal, verts=32, rot=(math.pi / 2, 0, 0), bevel=0.01))
        for j in range(5):
            ang = j / 5 * math.tau
            p.append(box(name + f'_Spoke{k}_{j}', (0.15, 0.02, 0.035),
                         (wx + math.cos(ang) * 0.08, wy + side * 0.065, 0.31 + math.sin(ang) * 0.08), '#8d969c',
                         bevel=0.004, rot=(0, -ang, 0)))
        p.append(cyl(name + f'_Nut{k}', 0.035, 0.15, a, '#8d969c', verts=12, rot=(math.pi / 2, 0, 0), bevel=0))
    return assemble(p, name, loc, rot)


def plastic_chair(name, loc=(0, 0, 0), rot=0.0, color='#d0402f'):
    """A moulded plastic chair (kerusi plastik, under every khemah): a seat, a backrest leaning back, four splayed legs
    and two armrests. 0.82 m tall; the back is at +y. Rebuilt on 28 Nov 2026 after the developer's screenshot of the
    walkable town ("some asset is not connected and straight up floating"): the first version's legs and arms did not
    meet its seat. Every part now runs into the seat or the backrest, and the legs stand on z = 0."""
    sz = 0.44                                                  # the seat's middle
    p = [box(name + '_Seat', (0.46, 0.44, 0.04), (0, 0, sz), color, bevel=0.015)]
    # the backrest, tilted 10 degrees back about its bottom edge, its bottom sunk into the seat's back edge
    tilt = math.radians(-10)
    p.append(box(name + '_Back', (0.44, 0.035, 0.40), (0, 0.205, sz + 0.19), color, bevel=0.012, rot=(tilt, 0, 0)))
    for sx in (-1, 1):
        for sy in (-1, 1):
            p.append(limb(name + f'_Leg{sx}{sy}', (sx * 0.215, sy * 0.195, 0.0), (sx * 0.19, sy * 0.17, sz), 0.022,
                          0.026, color, verts=12))
        # the armrest: a post up from the seat's front corner, a rail back into the backrest, a ball at the bend
        p.append(limb(name + f'_ArmPost{sx}', (sx * 0.205, -0.16, sz), (sx * 0.205, -0.16, sz + 0.19), 0.018, 0.018,
                      color, verts=10))
        p.append(limb(name + f'_ArmRail{sx}', (sx * 0.205, -0.16, sz + 0.19), (sx * 0.195, 0.2, sz + 0.19), 0.02,
                      0.02, color, verts=10))
        p.append(ball(name + f'_ArmBend{sx}', 0.021, (sx * 0.205, -0.16, sz + 0.19), color, segs=12))
    return assemble(p, name, loc, rot)


def bike_hoop(name, loc, rot=0.0, color='#8a949c'):
    """A steel hoop stand (an upside-down U, 0.7 m long, along x) for parking bicycles; its feet go into the ground."""
    pts = rounded([(-0.35, 0, -0.05), (-0.35, 0, 0.78), (0.35, 0, 0.78), (0.35, 0, -0.05)], 0.18, steps=6)
    o = tube(name, pts, 0.025, color)
    return assemble([o], name, loc, rot)


# ---------------------------------------------------------------- flags (the developer: Melaka, Malaysia, Sabah)
def _flat(name, polys, y, color, back=False):
    """Flat convex pieces (lists of (x, z) points) at depth y, made into one object (emblems on a flag)."""
    me = bpy.data.meshes.new(name)
    bm = bmesh.new()
    for poly in polys:
        pts = []
        for x, z in poly:
            if not pts or (Vector(pts[-1]) - Vector((x, z))).length > 1e-7:
                pts.append((x, z))
        if len(pts) > 2 and (Vector(pts[0]) - Vector(pts[-1])).length < 1e-7:
            pts.pop()
        if len(pts) < 3:
            continue
        vs = [bm.verts.new((x, y, z)) for x, z in pts]
        bm.faces.new(vs if not back else vs[::-1])
    bm.to_mesh(me); bm.free()
    o = bpy.data.objects.new(name, me)
    bpy.context.scene.collection.objects.link(o)
    return finish(o, color, bevel=0, smooth=False)


def _cloth(name, x0, x1, z0, z1, color, t, nx):
    """A strip of the flag's cloth: a thin slab from x0 to x1 (split into columns so it can wave), z0 (bottom) to z1."""
    me = bpy.data.meshes.new(name)
    bm = bmesh.new()
    cols = max(1, nx)
    grid = [[bm.verts.new((x0 + (x1 - x0) * i / cols, 0, z)) for z in (z0, z1)] for i in range(cols + 1)]
    for i in range(cols):
        bm.faces.new([grid[i][0], grid[i + 1][0], grid[i + 1][1], grid[i][1]])
    bm.to_mesh(me); bm.free()
    o = bpy.data.objects.new(name, me)
    bpy.context.scene.collection.objects.link(o)
    s = o.modifiers.new('Thick', 'SOLIDIFY')
    s.thickness = t
    s.offset = 0.0
    select_only(o)
    bpy.ops.object.modifier_apply(modifier=s.name)
    return finish(o, color, bevel=0, smooth=False)


def _crescent(cx, cz, R, r, d, n=32):
    """A crescent opening towards +x (a circle of radius R minus one of radius r shifted d to the right), as quads
    between the outer and the inner arc, horn to horn."""
    xi = (d * d + R * R - r * r) / (2 * d)
    yi = math.sqrt(max(R * R - xi * xi, 1e-9))
    th = math.atan2(yi, xi)
    al = math.atan2(yi, xi - d)
    outer = [(cx + R * math.cos(th + (2 * math.pi - 2 * th) * k / n), cz + R * math.sin(th + (2 * math.pi - 2 * th) * k / n))
             for k in range(n + 1)]
    inner = [(cx + d + r * math.cos(al + (2 * math.pi - 2 * al) * k / n), cz + r * math.sin(al + (2 * math.pi - 2 * al) * k / n))
             for k in range(n + 1)]
    return [[outer[k], outer[k + 1], inner[k + 1], inner[k]] for k in range(n)]


def _star(cx, cz, ro, ri, points, rot=math.pi / 2):
    """A star as triangles fanned from its middle."""
    ring = []
    for k in range(points * 2):
        a = rot + k * math.pi / points
        rr = ro if k % 2 == 0 else ri
        ring.append((cx + rr * math.cos(a), cz + rr * math.sin(a)))
    return [[(cx, cz), ring[k], ring[(k + 1) % len(ring)]] for k in range(len(ring))]


def _skyline(points, base):
    """An outline above a straight base (x increasing), as upright quads (a mountain silhouette)."""
    return [[(points[k][0], base), (points[k + 1][0], base), points[k + 1], points[k]] for k in range(len(points) - 1)]


def flag(name, kind, h=0.9, wave=0.07, waves=1.3):
    """A 1:2 cloth flag hanging from (0, 0, 0): hoist at x = 0, fly to x = 2h, top at z = 0. kind: 'malaysia'
    (Jalur Gemilang: 14 red and white stripes, a blue canton with a yellow crescent and 14-point star), 'melaka'
    (red over white, a blue canton with a yellow crescent and 5-point star), 'sabah' (zircon blue, white and red
    bands with an icicle-blue canton bearing Mount Kinabalu in royal blue). Emblems are on both faces. Returns the
    joined, gently waving flag (name it Sway_ for wind)."""
    L, t, e = 2 * h, 0.012, 0.0025
    parts, emb = [], []
    nx = 24
    if kind == 'malaysia':
        red, white, blue, yellow = '#cc0001', '#f7f6f2', '#0b1a6e', '#ffcc00'
        sh = h / 14
        for i in range(14):
            z1, z0 = -i * sh, -(i + 1) * sh
            x0 = h if i < 8 else 0.0
            parts.append(_cloth(f'{name}_S{i}', x0, L, z0, z1, red if i % 2 == 0 else white, t, nx if x0 == 0 else nx // 2))
        hc = 8 * sh
        parts.append(_cloth(f'{name}_Canton', 0, h, -hc, 0, blue, t, nx // 2))
        cz = -hc / 2
        emb.append((_crescent(h * 0.34, cz, hc * 0.38, hc * 0.38 * 0.86, hc * 0.38 * 0.26), yellow))
        emb.append((_star(h * 0.69, cz, hc * 0.31, hc * 0.115, 14), yellow))
    elif kind == 'melaka':
        red, white, blue, yellow = '#d71920', '#f7f6f2', '#123a8f', '#ffcc00'
        parts.append(_cloth(f'{name}_Red', h, L, -h / 2, 0, red, t, nx // 2))
        parts.append(_cloth(f'{name}_White', 0, L, -h, -h / 2, white, t, nx))
        hc = h / 2
        parts.append(_cloth(f'{name}_Canton', 0, h, -hc, 0, blue, t, nx // 2))
        cz = -hc / 2
        emb.append((_crescent(h * 0.36, cz, hc * 0.36, hc * 0.36 * 0.86, hc * 0.36 * 0.26), yellow))
        emb.append((_star(h * 0.68, cz, hc * 0.27, hc * 0.11, 5), yellow))
    elif kind == 'sabah':
        zircon, icicle, royal, white, red = '#2a6db5', '#a8d4ef', '#1f3c8c', '#f7f6f2', '#d0202e'
        b = h / 3
        parts.append(_cloth(f'{name}_Zircon', h, L, -b, 0, zircon, t, nx // 2))
        parts.append(_cloth(f'{name}_White', h, L, -2 * b, -b, white, t, nx // 2))
        parts.append(_cloth(f'{name}_Red', 0, L, -h, -2 * b, red, t, nx))
        parts.append(_cloth(f'{name}_Canton', 0, h, -2 * b, 0, icicle, t, nx // 2))
        hc = 2 * b
        base = -hc + hc * 0.22
        # Mount Kinabalu: steep flanks and a wide summit plateau broken into jagged peaks
        peaks = [(0.05, 0), (0.15, 0.1), (0.24, 0.24), (0.30, 0.38), (0.34, 0.52), (0.36, 0.66), (0.385, 0.6),
                 (0.40, 0.74), (0.425, 0.64), (0.45, 0.70), (0.47, 0.62), (0.50, 0.82), (0.525, 0.66), (0.55, 0.74),
                 (0.575, 0.63), (0.60, 0.77), (0.625, 0.62), (0.65, 0.68), (0.67, 0.56), (0.71, 0.46), (0.77, 0.32),
                 (0.85, 0.16), (0.95, 0)]
        emb.append((_skyline([(h * u, base + v * hc * 0.85) for u, v in peaks], base), royal))
    for k, (polys, c) in enumerate(emb):
        parts.append(_flat(f'{name}_EmbF{k}', polys, -(t / 2 + e), c))
        parts.append(_flat(f'{name}_EmbB{k}', polys, t / 2 + e, c, back=True))
    o = join(parts, name)
    set_origin(o, Vector((0, 0, 0)))
    for v in o.data.vertices:            # a gentle wave growing towards the fly
        u = v.co.x / L
        v.co.y += wave * math.sin(u * waves * math.tau) * u
        v.co.z -= 0.03 * u * u * h       # and a slight droop
    return o


# ================================================================ checks and parts added on 10 Nov 2026 (Iteration 28)
# The developer's screenshots showed faults the three reports above could not see: palms hanging over the lawn beside
# the deck they were meant to stand on, a walkway floor buried under the lawn, brooms leaning on nothing.

def mark_standing(obj):
    """Marks an object as standing on the ground (a tree's wood, a post, a vehicle): ground_report() checks it."""
    if obj is not None:
        obj['stands'] = True
    return obj


def mark_floor(obj):
    """Marks a slab whose top should be seen (a path, a walkway floor): floor_report() checks it isn't buried."""
    obj['floor'] = True
    return obj


def mark_leaning(obj, top):
    """Marks an object as leaning, with the point near its top where it rests on something: lean_report() checks it."""
    obj['leans'] = tuple(top)
    return obj


def _world_verts(obj, dg):
    bm = bmesh.new()
    bm.from_object(obj, dg)
    bm.transform(obj.matrix_world)
    vs = [v.co.copy() for v in bm.verts]
    bm.free()
    return vs


def _ground_under(point, me, dg, skip_mats=('DIO_Foliage', 'DIO_Grass', 'DIO_Sky')):
    """The first solid upward surface under a point that isn't the object itself."""
    origin = Vector(point)
    for _ in range(40):
        hit, loc, nrm, _i, ob, _m = bpy.context.scene.ray_cast(dg, origin, Vector((0, 0, -1)))
        if not hit:
            return None, None
        mat = ob.data.materials[0].name if ob.type == 'MESH' and ob.data.materials else ''
        if ob is me or mat in skip_mats or nrm.z < 0.5:
            origin = loc - Vector((0, 0, 0.0005))
            continue
        return loc.z, ob.name
    return None, None


def ground_report(up=0.02, down=0.12):
    """Standing objects (mark_standing) whose base isn't on the ground: [(name, gap in metres, what is under it)].
    A positive gap floats above the surface under it; a negative one is sunk deeper than `down`."""
    dg = bpy.context.evaluated_depsgraph_get()
    out = []
    for o in bpy.data.objects:
        if o.type != 'MESH' or not o.get('stands'):
            continue
        vs = _world_verts(o, dg)
        if not vs:
            continue
        zmin = min(v.z for v in vs)
        foot = [v for v in vs if v.z < zmin + 0.04]
        cx = sum(v.x for v in foot) / len(foot)
        cy = sum(v.y for v in foot) / len(foot)
        best = None
        # rays under the base and just beside it (a base that sits exactly on the ground hides it from a ray that
        # starts inside the object), the highest surface found counts
        reach = max(math.hypot(v.x - cx, v.y - cy) for v in foot) * 1.2 + 0.04
        spots = [(0, 0)] + [(math.cos(a) * reach, math.sin(a) * reach) for a in (k * math.tau / 8 for k in range(8))]
        # the base is fine if any surface under or beside it is level with it (a neighbour or a step next to it may
        # be higher or lower); otherwise the nearest surface found says how far off it is
        for dx, dy in spots:
            z, under = _ground_under((cx + dx, cy + dy, zmin + 0.6), o, dg)
            if z is not None and (best is None or abs(zmin - z) < abs(zmin - best[0])):
                best = (z, under)
        if best is None:
            out.append((o.name, None, None))
            continue
        gap = zmin - best[0]
        if gap > up or gap < -down:
            out.append((o.name, round(gap, 3), best[1]))
    return out


def floor_report(hidden=0.4):
    """Floors (mark_floor) whose top is hidden under something else: [(name, fraction hidden, by what)]."""
    dg = bpy.context.evaluated_depsgraph_get()
    out = []
    for o in bpy.data.objects:
        if o.type != 'MESH' or not o.get('floor'):
            continue
        vs = _world_verts(o, dg)
        x0, x1 = min(v.x for v in vs), max(v.x for v in vs)
        y0, y1 = min(v.y for v in vs), max(v.y for v in vs)
        ztop = max(v.z for v in vs)
        covered, total, by = 0, 0, {}
        for i in range(1, 8):
            for j in range(1, 8):
                x, y = x0 + (x1 - x0) * i / 8, y0 + (y1 - y0) * j / 8
                origin = Vector((x, y, ztop + 3.0))
                hit, loc, nrm, _i, ob, _m = bpy.context.scene.ray_cast(dg, origin, Vector((0, 0, -1)))
                # things standing on the floor (posts, people) and roofs over it don't bury it: only a surface that
                # lies within 15 cm above its top does
                while hit and ob is not o and loc.z > ztop + 0.15:
                    hit, loc, nrm, _i, ob, _m = bpy.context.scene.ray_cast(dg, loc - Vector((0, 0, 0.001)), Vector((0, 0, -1)))
                total += 1
                if hit and ob is not o and loc.z >= ztop - 0.0005:
                    mat = ob.data.materials[0].name if ob.data.materials else ''
                    if mat in ('DIO_Grass', 'DIO_Foliage'):
                        continue
                    covered += 1
                    by[ob.name] = by.get(ob.name, 0) + 1
        if total and covered / total > hidden:
            out.append((o.name, round(covered / total, 2), max(by, key=by.get)))
    return out


def lean_report(reach=0.04):
    """Leaning objects (mark_leaning) whose top rests on nothing: [name]."""
    dg = bpy.context.evaluated_depsgraph_get()
    dirs = [Vector(d).normalized() for d in ((1, 0, 0), (-1, 0, 0), (0, 1, 0), (0, -1, 0), (0, 0, 1), (0, 0, -1),
                                             (1, 1, 0), (1, -1, 0), (-1, 1, 0), (-1, -1, 0),
                                             (1, 0, -1), (-1, 0, -1), (0, 1, -1), (0, -1, -1))]
    out = []
    for o in bpy.data.objects:
        if not o.get('leans'):
            continue
        top = Vector(o['leans'])
        touching = False
        for d in dirs:
            origin = top
            for _ in range(4):
                hit, loc, _n, _i, ob, _m = bpy.context.scene.ray_cast(dg, origin, d, distance=reach + 0.06)
                if not hit:
                    break
                if ob is o:
                    origin = loc + d * 0.0005
                    continue
                if (loc - top).length <= reach + 0.06:
                    touching = True
                break
            if touching:
                break
        if not touching:
            out.append(o.name)
    return out


def checks(names=None):
    """Every report at once, printed: run before exporting a diorama."""
    res = {'floating': float_report(), 'ground': ground_report(), 'floors': floor_report(), 'leaning': lean_report(),
           'coplanar': [z for z in zfight_report() if z[2] > 0.003][:12]}
    for k, v in res.items():
        print(k.upper(), v)
    return res


def photo_panel(name, width, height, center, normal):
    """A flat picture panel with UVs (0-1 across and up, as seen from in front), on DIO_Photo: Unity puts an image on
    it (DioramaConfig -> the diorama's look -> Picture) and crops it to the panel's shape. Name it Photo_*."""
    n = Vector(normal).normalized()
    right = Vector((0, 0, 1)).cross(n).normalized()
    upv = Vector((0, 0, 1))
    c = Vector(center)
    me = bpy.data.meshes.new(name)
    bm = bmesh.new()
    corners = [(-1, -1), (1, -1), (1, 1), (-1, 1)]
    vs = [bm.verts.new(c + right * (sx * width / 2) + upv * (sz * height / 2)) for sx, sz in corners]
    f = bm.faces.new(vs)
    uv = bm.loops.layers.uv.new('UVMap')
    for loop, (sx, sz) in zip(f.loops, corners):
        loop[uv].uv = ((sx + 1) / 2, (sz + 1) / 2)
    bm.normal_update()
    if f.normal.dot(n) < 0:
        bmesh.ops.reverse_faces(bm, faces=[f])
    bm.to_mesh(me); bm.free()
    o = bpy.data.objects.new(name, me)
    bpy.context.scene.collection.objects.link(o)
    return finish(o, '#ffffff', mat='DIO_Photo', bevel=0, smooth=False)


def ground_blend(name, inner, margins, z_in, z_out, colors, far_color, seed=1, cell=1.0, inset=0.1):
    """A lawn's skin that doesn't end in a line (10 Nov 2026: the developer saw the grass stop at a hard boundary).
    Inside `inner` (x0, y0, x1, y1) it is lawn_skin's soft patches of `colors`, 4 mm above z_in. Beyond each side it
    runs on for that side's margin (left, right, back, front; 0 = a clean edge, as at a kerb), sinking smoothly to
    z_out and fading to far_color, so the lawn melts into the ground behind it."""
    x0, y0, x1, y1 = inner
    ml, mr, mb, mf = margins
    gx0, gx1, gy0, gy1 = x0 + (inset if ml == 0 else -ml), x1 - (inset if mr == 0 else -mr), \
        y0 + (inset if mf == 0 else -mf), y1 - (inset if mb == 0 else -mb)
    nx, ny = max(2, int((gx1 - gx0) / cell)), max(2, int((gy1 - gy0) / cell))
    rnd = random.Random(seed)
    waves = [(rnd.uniform(0.05, 0.25), rnd.uniform(0.05, 0.25), rnd.uniform(0, math.tau)) for _ in range(5)]
    cols = [col(c) for c in colors]
    far = col(far_color)

    def fade(x, y):
        """0 inside the lawn, rising to 1 at the end of the margin."""
        t = 0.0
        if x < x0 and ml > 0: t = max(t, (x0 - x) / ml)
        if x > x1 and mr > 0: t = max(t, (x - x1) / mr)
        if y < y0 and mf > 0: t = max(t, (y0 - y) / mf)
        if y > y1 and mb > 0: t = max(t, (y - y1) / mb)
        t = min(1.0, t)
        return t * t * (3 - 2 * t)

    me = bpy.data.meshes.new(name)
    bm = bmesh.new()
    grid = []
    for j in range(ny + 1):
        row = []
        for i in range(nx + 1):
            x, y = gx0 + (gx1 - gx0) * i / nx, gy0 + (gy1 - gy0) * j / ny
            row.append(bm.verts.new((x, y, z_in + (z_out - z_in) * fade(x, y) + 0.004)))
        grid.append(row)
    for j in range(ny):
        for i in range(nx):
            bm.faces.new([grid[j][i], grid[j][i + 1], grid[j + 1][i + 1], grid[j + 1][i]])
    bm.to_mesh(me); bm.free()
    o = bpy.data.objects.new(name, me)
    bpy.context.scene.collection.objects.link(o)
    finish(o, colors[0], smooth=True, angle=89)
    ca = me.color_attributes['Col']
    for poly in me.polygons:
        for li in poly.loop_indices:
            v = me.vertices[me.loops[li].vertex_index].co
            n = sum(math.sin(v.x * a + v.y * b + ph) for a, b, ph in waves) / len(waves)
            t = max(0.0, min(0.999, (n + 1) / 2)) * (len(cols) - 1)
            k = int(t)
            f = t - k
            lawn = [cols[k][c] + (cols[k + 1][c] - cols[k][c]) * f for c in range(3)]
            g = fade(v.x, v.y)
            ca.data[li].color = tuple(lawn[c] + (far[c] - lawn[c]) * g for c in range(3)) + (1.0,)
    return o


# ================================================================ cheap detail (22 Dec 2026)
class Batch:
    """Boxes gathered into one mesh, each face with its own colour."""
    def __init__(self):
        self.v, self.f, self.c = [], [], []

    def add(self, pts, faces, color):
        n = len(self.v)
        self.v += pts
        self.f += [[n + i for i in f] for f in faces]
        self.c += [[col(color)] * len(f) for f in faces]

    def box(self, x0, x1, y0, y1, z0, z1, color):
        self.add([(x, y, z) for y in (y0, y1) for x, z in ((x0, z0), (x1, z0), (x1, z1), (x0, z1))],
                 [(0, 1, 2, 3), (7, 6, 5, 4), (0, 4, 5, 1), (1, 5, 6, 2), (2, 6, 7, 3), (3, 7, 4, 0)], color)

    def quad(self, pts, *colors):
        """One flat face, anticlockwise from the front; one colour, or one for each corner (a fade)."""
        n = len(self.v)
        self.v += pts
        self.f.append(list(range(n, n + len(pts))))
        self.c.append([col(c) for c in (colors if len(colors) == len(pts) else colors * len(pts))])

    def face(self, x0, x1, z0, z1, y, low, high=None):
        """An upright rectangle facing the camera (-y), with an optional fade from bottom to top."""
        high = high or low
        self.quad([(x0, y, z0), (x1, y, z0), (x1, y, z1), (x0, y, z1)], low, low, high, high)

    def side(self, pts, x0, x1, color):
        """A shape drawn in y-z, x0 to x1 (the party walls)."""
        k = len(pts)
        self.add([(x0, y, z) for y, z in pts] + [(x1, y, z) for y, z in pts],
                 [tuple(range(k - 1, -1, -1)), tuple(range(k, 2 * k))]
                 + [(i, (i + 1) % k, k + (i + 1) % k, k + i) for i in range(k)], color)

    def make(self, name):
        me = bpy.data.meshes.new(name)
        me.from_pydata(self.v, [], self.f)
        me.materials.append(material('DIO_Solid'))
        ca = me.color_attributes.new('Col', 'BYTE_COLOR', 'CORNER')
        for poly, cs in zip(me.polygons, self.c):
            for li, c in zip(poly.loop_indices, cs):
                ca.data[li].color = c
        me.color_attributes.active_color = ca
        return bpy.data.objects.new(name, me)


def text_mesh(name, words, height, loc, color, font, width=None):
    """Real lettering as a flat mesh facing -y, centred on loc. height: of a capital; width: squeezed to fit if wider."""
    cu = bpy.data.curves.new(name, 'FONT')
    cu.body, cu.font, cu.resolution_u = words, bpy.data.fonts.load(font, check_existing=True), 2
    cu.align_x, cu.align_y = 'CENTER', 'CENTER'
    tmp = bpy.data.objects.new(name, cu)
    bpy.context.scene.collection.objects.link(tmp)
    bpy.context.view_layer.update()
    me = bpy.data.meshes.new_from_object(tmp.evaluated_get(bpy.context.evaluated_depsgraph_get()))
    bpy.data.objects.remove(tmp, do_unlink=True)
    xs, ys = [v.co.x for v in me.vertices], [v.co.y for v in me.vertices]
    k = height / (max(ys) - min(ys))
    kx = min(k, width / (max(xs) - min(xs))) if width else k
    mx, my = (max(xs) + min(xs)) / 2, (max(ys) + min(ys)) / 2
    for v in me.vertices:
        v.co = ((v.co.x - mx) * kx, 0, (v.co.y - my) * k)
    if me.polygons and me.polygons[0].normal.y > 0:
        me.flip_normals()
    o = bpy.data.objects.new(name, me)
    bpy.context.scene.collection.objects.link(o)
    o.location = loc
    return finish(o, color, smooth=False)


def leafy(obj, count, size, seed=1, up=-0.25, lift=0.03, green=False, tint=None):
    """Leaves on a plain crown or shrub: one-sided leaf shapes (2 triangles) laid over its surface, in lighter and darker
    tones of what is under them. Applies the object's modifiers first; the 'leafy' mark keeps lighten() off it.
    green: only on green faces (the shrubs of a planter box, not its box or flowers).
    tint: blossoms in this colour over the leaves already there."""
    if obj.get('leafy') and not tint:
        return
    select_only(obj)
    if obj.modifiers:
        bpy.ops.object.convert(target='MESH')
    rnd = random.Random(seed)
    me = obj.data
    ca = me.color_attributes['Col']
    faces = [p for p in me.polygons if p.normal.z > up]
    if green:
        tone = lambda p: ca.data[p.loop_indices[0]].color
        faces = [p for p in faces if tone(p)[1] > 1.3 * max(tone(p)[0], tone(p)[2])]
    picks = rnd.choices(faces, weights=[p.area for p in faces], k=count)
    vs, fs, cs = [], [], []
    for p in picks:
        pts = [me.vertices[i].co for i in p.vertices[:3]]
        a, c = sorted((rnd.random(), rnd.random()))
        at = pts[0] * a + pts[1] * (c - a) + pts[2] * (1 - c) + p.normal * lift
        n = (p.normal + Vector([rnd.uniform(-0.35, 0.35) for _ in range(3)])).normalized()
        t = n.cross(Vector((rnd.uniform(-1, 1), rnd.uniform(-1, 1), rnd.uniform(-1, 1)))).normalized()
        w = n.cross(t)
        s = size * rnd.uniform(0.7, 1.25)
        i = len(vs)
        vs += [at - t * s * 0.5, at + w * s * 0.24 - t * s * 0.05, at + t * s * 0.5, at - w * s * 0.24 - t * s * 0.05]
        fs.append((i + 3, i + 2, i + 1, i) if (vs[i + 1] - vs[i]).cross(vs[i + 2] - vs[i]).dot(n) < 0 else (i, i + 1, i + 2, i + 3))
        k = rnd.choice((0.72, 1.3, 1.45))
        base = col(tint) if tint else ca.data[p.loop_indices[0]].color
        k = k if not tint else rnd.choice((0.8, 1.0, 1.15))
        cs.append([min(1.0, x * k) for x in base[:3]] + [1.0])
    lm = bpy.data.meshes.new(obj.name + '_leaves')
    lm.from_pydata(vs, [], fs)
    for m in me.materials:
        lm.materials.append(m)
    lc = lm.color_attributes.new('Col', 'BYTE_COLOR', 'CORNER')
    for poly, c in zip(lm.polygons, cs):
        for li in poly.loop_indices:
            lc.data[li].color = c
    lo = bpy.data.objects.new(obj.name + '_leaves', lm)
    bpy.context.scene.collection.objects.link(lo)
    lo.matrix_world = obj.matrix_world.copy()
    join([obj, lo], obj.name)
    obj['leafy'] = True


def round_bush(obj, leaves, size=0.2, seed=1, subdiv=3):
    """A faceted boulder of a shrub becomes a round one with leaves, in the same place, size and colour."""
    if obj.get('leafy'):
        return
    from mathutils import noise
    lo = Vector([min(c[i] for c in obj.bound_box) for i in range(3)])
    hi = Vector([max(c[i] for c in obj.bound_box) for i in range(3)])
    color = tuple(obj.data.color_attributes['Col'].data[0].color)
    bm = bmesh.new()
    bmesh.ops.create_icosphere(bm, subdivisions=subdiv, radius=1.0)
    for v in bm.verts:
        v.co *= 1.0 + 0.16 * noise.noise(v.co * 2.1 + Vector((seed * 3.7, 0, 0)))
        v.co = Vector([(lo[i] + hi[i]) / 2 + v.co[i] * (hi[i] - lo[i]) / 2 for i in range(3)])
    for f in bm.faces:
        f.smooth = True
    mats = list(obj.data.materials)
    obj.modifiers.clear()
    obj.data.clear_geometry()
    bm.to_mesh(obj.data)
    bm.free()
    if not obj.data.materials:
        for m in mats:
            obj.data.materials.append(m)
    paint(obj, color)
    leafy(obj, leaves, size, seed)
