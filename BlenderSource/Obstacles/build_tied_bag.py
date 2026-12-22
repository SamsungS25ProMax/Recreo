"""The tied rubbish bag of Level 1 (D117), closed and torn open. Run with Blender 5.2.5 in background mode:
blender.exe -b --python-exit-code 1 -P build_tied_bag.py -- preview.png
Writes TiedBag.blend here and Bag_Tied.fbx / Bag_Open.fbx and Bag_Plastic.png (the painted folds) in Art/Models/Obstacles. +Z up, the front faces -Y."""
import math, os, sys
import bpy
import numpy as np
from mathutils import Vector, noise

HERE = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.join(HERE, "..", "..", "Assets", "_Project", "Art", "Models", "Obstacles")
bpy.ops.wm.read_factory_settings(use_empty=True)


def material(name, colour, rough):
    m = bpy.data.materials.new(name)
    m.use_nodes = True
    b = next(n for n in m.node_tree.nodes if n.type == "BSDF_PRINCIPLED")
    rgb = [((int(colour[i:i + 2], 16) / 255 + 0.055) / 1.055) ** 2.4 for i in (0, 2, 4)]
    b.inputs["Base Color"].default_value = (*rgb, 1)
    b.inputs["Roughness"].default_value = rough
    m.diffuse_color = (*rgb, 1)
    return m


PLASTIC, INSIDE, TIE = material("Bag_Plastic", "3E4A5E", 0.25), material("Bag_Inside", "232A38", 0.8), material("Bag_Tie", "D9483B", 0.5)


def smooth(a, b, x):
    t = max(0.0, min(1.0, (x - a) / (b - a)))
    return t * t * (3 - 2 * t)


def curve(points, t):                                   # one smooth line through (t, value) pairs (cubic Hermite)
    n = len(points)
    def slope(i):
        (ta, va), (tb, vb) = points[max(0, i - 1)], points[min(n - 1, i + 1)]
        return (vb - va) / (tb - ta)
    for i in range(n - 1):
        (t0, v0), (t1, v1) = points[i], points[i + 1]
        if t <= t1:
            h, u = t1 - t0, (t - t0) / (t1 - t0)
            return ((2 * u ** 3 - 3 * u * u + 1) * v0 + (u ** 3 - 2 * u * u + u) * h * slope(i)
                    + (3 * u * u - 2 * u ** 3) * v1 + (u ** 3 - u * u) * h * slope(i + 1))
    return points[-1][1]


def mesh(name, verts, faces, mat, thick=0.0):
    me = bpy.data.meshes.new(name)
    me.from_pydata(verts, [], faces)
    me.materials.append(mat)
    me.materials.append(INSIDE)
    me.shade_smooth()
    ob = bpy.data.objects.new(name, me)
    bpy.context.collection.objects.link(ob)
    if thick:
        s = ob.modifiers.new("Thick", "SOLIDIFY")
        s.thickness, s.offset, s.material_offset = thick, -1, 1 if mat is PLASTIC else 0
    return ob


SEG = 144
# Pleats: uneven folds that run from the gathered neck down the bag and fade out over its belly.
FOLDS = [(0.0, 1.0), (0.41, .7), (0.77, 1.1), (1.32, .8), (1.7, 1.0), (2.2, .65), (2.58, 1.1), (3.1, .8), (3.55, 1.0),
         (4.02, .75), (4.4, 1.1), (4.93, .8), (5.3, 1.0), (5.8, .7)]


def pleat(a):                                           # 0 between folds, 1 on a ridge
    best = 0
    for p, h in FOLDS:
        d = abs((a - p + math.pi) % (2 * math.pi) - math.pi)
        best = max(best, h * math.exp(-(d / 0.115) ** 2))
    return best


# What is inside pushes the plastic out: (direction, height, how far, how wide)
LUMPS = [(-1.9, .34, .10, .30), (-1.05, .52, .085, .26), (-2.55, .62, .08, .27), (-0.35, .28, .09, .30), (-1.45, .16, .06, .25),
         (0.6, .5, .08, .3), (1.7, .36, .09, .32), (2.7, .3, .1, .3)]


def paint():
    """The plastic's colour: dark in the valleys between the folds, a light streak along each ridge. u = round the bag, v = up."""
    w, h = 1024, 512
    u, v = np.meshgrid((np.arange(w) + .5) / w * 2 * math.pi, (np.arange(h) + .5) / h)
    step = lambda a, b, x: (lambda t: t * t * (3 - 2 * t))(np.clip((x - a) / (b - a), 0, 1))
    away = lambda x: np.abs((x + math.pi) % (2 * math.pi) - math.pi)
    sway = u + 0.10 * np.sin(v * 5 + 1) * step(.38, .9, v)
    base, dark, light = (np.array([int(c[i:i + 2], 16) / 255 for i in (0, 2, 4)]) for c in ("44526A", "27303F", "71839F"))
    folds, streaks = np.zeros((h, w)), np.zeros((h, w))
    rng = np.random.default_rng(4)
    for f, strength in FOLDS:
        d = away(sway - f)
        start = rng.uniform(.30, .55)                   # each fold begins at its own height and widens to the neck
        grow = step(start, start + .3, v)
        folds = np.maximum(folds, strength * grow * step(.034, .008, np.abs(d - .10 - .015 * np.sin(v * 9 + f)) * (1.6 - .6 * grow)))
        streaks = np.maximum(streaks, strength * grow * step(.030, .008, d))
    for _ in range(26):                                 # short creases where something inside pushes
        a, z, tilt, length = rng.uniform(0, 2 * math.pi), rng.uniform(.12, .62), rng.uniform(-.8, .8), rng.uniform(.05, .13)
        along, across = (v - z) + (away(u - a) * np.sign(np.sin(u - a))) * tilt * .25, (away(u - a) * np.sign(np.sin(u - a))) - (v - z) * tilt * 2
        folds = np.maximum(folds, .8 * step(length, length * .3, np.abs(along)) * step(.030, .008, np.abs(across)))
    rgb = base + (light - base) * (streaks * .8)[..., None]
    rgb = rgb + (dark - rgb) * np.clip(folds, 0, 1)[..., None]
    img = bpy.data.images.new("Bag_Plastic", w, h)
    img.pixels = np.dstack([rgb, np.ones((h, w))]).astype(np.float32).ravel()
    img.filepath_raw, img.file_format = os.path.join(OUT, "Bag_Plastic.png"), "PNG"
    img.save()
    nodes = PLASTIC.node_tree
    tex = nodes.nodes.new("ShaderNodeTexImage")
    tex.image = img
    shader = next(n for n in nodes.nodes if n.type == "BSDF_PRINCIPLED")
    nodes.links.new(tex.outputs["Color"], shader.inputs["Base Color"])


def unwrap(ob, rows, first):                            # u round, v up; first = the index of the first ring's first vertex
    uv = ob.data.uv_layers.new(name="UV")
    for p in ob.data.polygons:
        ids = [ob.data.vertices[i].index for i in p.vertices]
        us = [((i - first) % SEG) / SEG if i >= first else None for i in ids]
        seam = any(x is not None and x > .9 for x in us) and any(x is not None and x < .1 for x in us)
        for loop, i, x in zip(p.loop_indices, ids, us):
            x = us[1] if x is None else x + 1 if seam and x < .1 else x
            uv.data[loop].uv = (x, ((i - first) // SEG) / rows if i >= first else 0)


def body(is_open):
    if is_open:                                         # slumped, its mouth spread wide
        radius = [(0, .0), (.10, .50), (.34, .62), (.62, .52), (.84, .40), (1, .47)]
        height = [(0, .0), (.10, .015), (.34, .17), (.62, .42), (.84, .60), (1, .69)]
    else:
        radius = [(0, .0), (.09, .42), (.36, .60), (.66, .47), (.86, .19), (1, .075)]
        height = [(0, .0), (.09, .015), (.36, .30), (.66, .68), (.86, .90), (1, 1.0)]
    rings = 72
    verts, faces = [(0, 0, 0.0)], []
    for i in range(1, rings + 1):
        t = i / rings
        r, z = curve(radius, t), curve(height, t)
        gather = smooth(.38, .9, t) * (0.55 if is_open else 1)
        for k in range(SEG):
            a = 2 * math.pi * k / SEG
            sway = a + 0.10 * math.sin(t * 5 + 1) * gather
            d = r * (1 + gather * 0.26 * (pleat(sway) - 0.4))
            for la, lz, push, wide in LUMPS:
                da = abs((a - la + math.pi) % (2 * math.pi) - math.pi)
                d += push * (0.6 if is_open else 1) * math.exp(-((da * r) ** 2 + (z - lz) ** 2) / wide ** 2 * 2.2)
            n = Vector((math.cos(a) * 1.7, math.sin(a) * 1.7, z * 2.4))
            crease = 1 - abs(noise.noise(n * 2.1 + Vector((7, 1, 3))) * 2)       # sharp little ridges in the plastic
            d += r * 0.05 * (crease - 0.55) * smooth(0.02, .2, t) * (1 - 0.7 * gather)
            zz = z
            if is_open:                                 # a torn, wavy rim that folds outwards
                zz += smooth(.8, 1, t) * (0.055 * math.sin(3 * a + .8) + 0.035 * math.sin(7 * a) - 0.07 * max(0, -math.sin(a)))
            verts.append((d * math.cos(a), d * math.sin(a) * 0.86, max(0.0, zz)))
    for k in range(SEG):
        faces.append((0, 1 + (k + 1) % SEG, 1 + k))
    for i in range(rings - 1):
        for k in range(SEG):
            a, b = 1 + i * SEG + k, 1 + i * SEG + (k + 1) % SEG
            faces.append((a, b, b + SEG, a + SEG))
    ob = mesh("Body", verts, faces, PLASTIC, 0.012 if is_open else 0)
    unwrap(ob, rings - 1, 1)
    return ob


def tuft():                                             # the gathered plastic above the tie, opening like a flower
    rows, verts, faces = 26, [], []
    for i in range(rows + 1):
        t = i / rows
        r = curve([(0, .068), (.18, .062), (.6, .17), (1, .29)], t)
        for k in range(SEG):
            a = 2 * math.pi * k / SEG
            w = smooth(.1, .8, t)
            d = r * (1 + 0.34 * w * math.sin(6 * a + 0.7) + 0.13 * w * math.sin(13 * a + 2) + 0.2 * (1 - w) * (pleat(a) - .4))
            z = 0.985 + 0.30 * t - 0.07 * t * t + 0.055 * w * math.sin(4 * a + 1.2) + 0.02 * w * math.sin(9 * a)
            verts.append((d * math.cos(a) * 1.12, d * math.sin(a) * .8, z))
    for i in range(rows):
        for k in range(SEG):
            a, b = i * SEG + k, i * SEG + (k + 1) % SEG
            faces.append((a, b, b + SEG, a + SEG))
    ob = mesh("Tuft", verts, faces, PLASTIC, 0.012)
    unwrap(ob, rows, 0)
    return ob


def cord(points, radius, name):
    c = bpy.data.curves.new(name, "CURVE")
    c.dimensions, c.bevel_depth, c.bevel_resolution, c.resolution_u = "3D", radius, 5, 14
    s = c.splines.new("NURBS")
    s.points.add(len(points) - 1)
    for p, q in zip(s.points, points):
        p.co = (*q, 1)
    s.use_endpoint_u, s.order_u, c.use_fill_caps = True, 4, True
    c.materials.append(TIE)
    ob = bpy.data.objects.new(name, c)
    bpy.context.collection.objects.link(ob)
    return ob


def tie():                                              # the red string: three turns, a bow and two ends
    turns = [(math.cos(t) * .098, math.sin(t) * .09, .968 + .040 * t / (2 * math.pi)) for t in [i * .3 for i in range(int(3 * 2 * math.pi / .3) + 2)]]
    k = (0, -.115, 1.005)
    parts = [cord(turns, .024, "Turns")]
    for s in (-1, 1):
        parts.append(cord([k, (s * .10, -.17, 1.07), (s * .24, -.19, 1.09), (s * .27, -.19, .99), (s * .14, -.17, .96), k], .021, "Loop"))
        parts.append(cord([k, (s * .05, -.17, .95), (s * .10, -.24, .87), (s * .13, -.36, .79), (s * .18, -.43, .72)], .021, "End"))
    bpy.ops.mesh.primitive_uv_sphere_add(segments=24, ring_count=14, radius=.05, location=k)
    bpy.context.object.scale = (1.1, .8, .95)
    bpy.context.object.data.materials.append(TIE)
    bpy.context.object.data.shade_smooth()
    return parts + [bpy.context.object]


def join(name, objects):
    bpy.ops.object.select_all(action="DESELECT")
    for o in objects:
        o.select_set(True)
        bpy.context.view_layer.objects.active = o
    bpy.ops.object.convert(target="MESH")
    bpy.context.view_layer.objects.active = objects[0]
    if len(objects) > 1:
        bpy.ops.object.join()
    ob = bpy.context.object
    ob.name = ob.data.name = name
    bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
    print("BAG", name, "tris", sum(len(p.vertices) - 2 for p in ob.data.polygons), "size", [round(v, 2) for v in ob.dimensions])
    bpy.ops.export_scene.fbx(filepath=os.path.join(OUT, name + ".fbx"), use_selection=True, object_types={"MESH"},
                             apply_scale_options="FBX_SCALE_ALL", axis_forward="-Z", axis_up="Y", bake_space_transform=True, path_mode="STRIP")
    return ob


paint()
tied = join("Bag_Tied", [body(False), tuft()] + tie())
opened = join("Bag_Open", [body(True)])
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(HERE, "TiedBag.blend"))

if "--" in sys.argv:
    tied.location.x, opened.location.x = -.8, .8
    sc = bpy.context.scene
    cam = bpy.data.objects.new("Cam", bpy.data.cameras.new("Cam"))
    sc.collection.objects.link(cam)
    cam.location, cam.rotation_euler = (0, -6, 2.3), (math.radians(74), 0, 0)
    cam.data.type, cam.data.ortho_scale = "ORTHO", 3.2
    sc.camera = cam
    for rot, e in (((50, 0, -35), 3.5), ((60, 0, 60), 1.2)):
        l = bpy.data.objects.new("Sun", bpy.data.lights.new("Sun", "SUN"))
        l.data.energy, l.rotation_euler = e, [math.radians(v) for v in rot]
        sc.collection.objects.link(l)
    sc.world = bpy.data.worlds.new("W")
    sc.world.use_nodes = True
    next(n for n in sc.world.node_tree.nodes if n.type == "BACKGROUND").inputs[0].default_value = (.6, .66, .72, 1)
    sc.render.engine = "CYCLES"
    sc.cycles.samples = 24
    sc.render.resolution_x, sc.render.resolution_y = 1400, 700
    sc.view_settings.view_transform = "Standard"
    sc.render.filepath = sys.argv[sys.argv.index("--") + 1]
    bpy.ops.render.render(write_still=True)
