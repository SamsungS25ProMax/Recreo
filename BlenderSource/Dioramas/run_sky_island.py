"""Build the tutorial's sky island (D86) without the live Blender session, in Blender's background mode.

    D:/BLENDER/blender.exe -b --factory-startup --python-exit-code 1 -P run_sky_island.py -- [--no-export] [--shots DIR]

Written 3 Dec 2026 after the live (MCP) build crashed Blender twice: once in its autosave (the waterfall's UV layer was
written through a stale reference, fixed in build_sky_island.water) and once inside an operator while the MCP add-on
held the context. Steps: an empty file, the build, a check of every mesh's attribute lengths (the save crash), the save
to Diorama_SkyIsland.blend, the asset QA report, the FBX export (dio.export) and, with --shots, three preview renders.
"""
import bpy, sys, os, json, importlib.util

HERE = r"D:/Recreo/Recreo/BlenderSource/Dioramas"
BLEND = os.path.join(HERE, "Diorama_SkyIsland.blend")
QA_DIR = r"D:/Recreo/Recreo/.claude/skills/blender-asset-qa/scripts"

argv = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
export = "--no-export" not in argv
shots = argv[argv.index("--shots") + 1] if "--shots" in argv else None


def load(name, path):
    spec = importlib.util.spec_from_file_location(name, path)
    m = importlib.util.module_from_spec(spec)
    sys.modules[name] = m
    spec.loader.exec_module(m)
    return m


def attribute_problems():
    bad = []
    for me in bpy.data.meshes:
        sizes = {'POINT': len(me.vertices), 'EDGE': len(me.edges), 'FACE': len(me.polygons), 'CORNER': len(me.loops)}
        for a in me.attributes:
            n = sizes.get(a.domain)
            if n is not None and len(a.data) != n:
                bad.append((me.name, a.name, a.domain, len(a.data), n))
        for uv in me.uv_layers:
            if len(uv.data) != len(me.loops):
                bad.append((me.name, 'uv:' + uv.name, len(uv.data), len(me.loops)))
    return bad


def shot(name, eye, target, lens=30):
    from mathutils import Vector
    cd = bpy.data.cameras.new(name)
    cam = bpy.data.objects.new(name, cd)
    bpy.context.scene.collection.objects.link(cam)
    cd.lens = lens
    cam.location = eye
    cam.rotation_euler = (Vector(target) - Vector(eye)).to_track_quat('-Z', 'Y').to_euler()
    return cam


def main():
    bpy.ops.wm.read_homefile(use_empty=True)
    s = bpy.context.scene
    s.unit_settings.system = 'METRIC'
    s.render.resolution_x, s.render.resolution_y = 1920, 1080
    dio = load("dio", os.path.join(HERE, "dio_kit.py"))
    dio.LOD = 'low'
    load("sky_island_assets", os.path.join(HERE, "sky_island_assets.py"))   # 3 Dec 2026: the imported parts
    sky = load("sky", os.path.join(HERE, "build_sky_island.py"))
    tris = sky.build()
    bad = attribute_problems()
    report = dict(tris=tris, objects=len(bpy.data.objects), meshes=len(bpy.data.meshes), attribute_problems=bad)
    if bad:
        print("@@JSON@@" + json.dumps(report))
        raise SystemExit("mesh attributes out of step: not saving")
    bpy.ops.wm.save_as_mainfile(filepath=BLEND)
    report['blend'] = (BLEND, os.path.getsize(BLEND))
    sys.path.insert(0, QA_DIR)
    import qa_check
    # the imported models (trees, bushes of leaves, flowers, ferns, lanterns, rocks) and the grass are made of many
    # separate pieces on purpose (leaves, blades, the lantern's door): left out of the detached-part check
    imported = ('Mark_', 'Sky', 'Cloud', 'Drift_', 'Tree', 'Bush', 'Fern', 'Flowers', 'PotPlant', 'Grass', 'Lantern',
                'Pond_Stone', 'Pond_Pebble', 'Bob_')
    names = [o.name for o in bpy.data.objects if o.type == 'MESH' and not o.name.startswith(imported)]
    qa = qa_check.run(objects=names, profile="game", uv=False)
    report['qa_errors'] = [e for e in qa.get('errors', []) if 'floating/detached part in Bob_' not in e]
    report['qa_warnings'] = [w for w in qa.get('warnings', []) if 'hidden back-to-back' not in w and 'n-gons' not in w]
    if export:
        report['fbx'] = dio.export('SkyIsland')
    if shots:
        os.makedirs(shots, exist_ok=True)
        for o in bpy.data.objects:
            if o.name.startswith('Mark_'):
                o.hide_render = True
        try:
            s.render.engine = 'BLENDER_EEVEE_NEXT'
        except TypeError:
            s.render.engine = 'BLENDER_EEVEE'
        try:
            s.eevee.taa_render_samples = 16
        except AttributeError:
            pass
        s.render.resolution_x, s.render.resolution_y = 1280, 720
        s.view_settings.view_transform = 'Standard'
        cams = [bpy.data.objects['DioramaCamera'],
                shot('_LookStart', (-12.6, -9.0, 8.5), (-9.5, 0.3, 0.6)),
                shot('_LookDoor', (8.8, -7.0, 7.0), (12.6, 0.8, 1.2)),
                shot('_LookBridge', (-4.0, -6.5, 4.2), (2.0, 0.0, 0.8), lens=26),
                # 3 Dec 2026 polish: close-ups of each part the developer asked to fix
                shot('_LookPond', (-11.2, -5.6, 2.1), (-12.9, -2.4, 0.1), lens=35),
                shot('_LookLantern', (0.9, -2.5, 2.05), (0.0, -1.05, 1.8), lens=55),
                shot('_LookParapet', (-3.4, -3.1, 1.25), (-1.6, -1.05, 0.85), lens=35),
                shot('_LookParapetDeck', (-3.2, 0.25, 1.35), (-1.2, 1.05, 0.9), lens=35),
                shot('_LookTree', (-11.6, -4.8, 3.2), (-14.2, 2.4, 2.0), lens=30),
                shot('_LookFlowers', (10.4, -3.2, 2.3), (12.2, 1.2, 0.3), lens=35),
                shot('_LookTrail', (-10.0, -3.6, 2.4), (-10.0, 0.0, 0.1), lens=35)]
        # the pots and the crate by the door (3 Dec 2026), from the door's outward side
        c, n, t = sky._door_frame()
        pots = c + t * 1.53 + n * 0.62
        crate = c + t * 2.15 + n * 1.05
        cams += [shot('_LookPots', tuple(pots + n * 1.5 + t * 0.4) [:2] + (1.15,), tuple(pots)[:2] + (0.3,), lens=40),
                 shot('_LookCrate', tuple(crate + n * 1.1 - t * 0.5)[:2] + (0.95,), tuple(crate)[:2] + (0.2,), lens=40)]
        out = []
        for cam in cams:
            s.camera = cam
            s.render.filepath = os.path.join(shots, 'sky_' + cam.name.strip('_') + '.png')
            bpy.ops.render.render(write_still=True)
            out.append(s.render.filepath)
        report['shots'] = out
    print("@@JSON@@" + json.dumps(report, default=str))


main()
