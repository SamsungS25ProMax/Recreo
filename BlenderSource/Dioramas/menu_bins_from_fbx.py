"""The menu town's four recycling bins, rebuilt from the game's bin FBX (bins v4, 28 Nov 2026).

The menu town's four bins are copies of the game's clean bin FBX (Assets/_Project/Art/Models/Bins/Bin_<NAME>.fbx),
joined into one vertex-coloured mesh each (build_menu_details.py, section 4: the menu town has no image textures), so
whenever the bins change they are rebuilt here the same way, and each new bin takes the old one's exact place (its
matrix), so nothing moves. Bins v4: the lid like the developer's photos in the body's colour, and the label designed
in Figma (BinLabel_<NAME>.png next to the FBX), copied into the label's vertex colours as a grid of small squares.
(First written the same day as menu_black_lids.py, for the black lids the developer then turned down.)

Run in Diorama_Menu.blend through the Blender MCP:
    exec(open(r"D:/Recreo/Recreo/BlenderSource/Dioramas/menu_bins_from_fbx.py", encoding="utf-8").read())
then save (compress=True) and export with dio_kit: dio.export('Menu'). Safe to run again.
"""
import bpy, bmesh, sys, importlib.util
from mathutils import Vector as _V


def _load(name, path):
    spec = importlib.util.spec_from_file_location(name, path)
    m = importlib.util.module_from_spec(spec); sys.modules[name] = m; spec.loader.exec_module(m)
    return m


dio = _load('dio', r"D:/Recreo/Recreo/BlenderSource/Dioramas/dio_kit.py")


def _bounds(objs):
    pts = [o.matrix_world @ _V(c) for o in objs for c in o.bound_box]
    return (_V((min(p.x for p in pts), min(p.y for p in pts), min(p.z for p in pts))),
            _V((max(p.x for p in pts), max(p.y for p in pts), max(p.z for p in pts))))


def _srgb(c):
    return tuple(12.92 * v if v <= 0.0031308 else 1.055 * v ** (1 / 2.4) - 0.055 for v in c[:3])


def rebuild(NAME):
    """Rebuilds Bin_<NAME> from Assets/_Project/Art/Models/Bins/Bin_<NAME>.fbx (as build_menu_details.py section 4)
    and puts it exactly where the old one stood."""
    old = bpy.data.objects.get('Bin_' + NAME)
    if old is None:
        return f'no Bin_{NAME}'
    old_matrix, old_colls, old_verts = old.matrix_world.copy(), list(old.users_collection), len(old.data.vertices)
    old_name = old.name
    bpy.data.objects.remove(old, do_unlink=True)
    before = set(bpy.data.objects.keys())
    bpy.ops.import_scene.fbx(filepath=rf"D:/Recreo/Recreo/Assets/_Project/Art/Models/Bins/Bin_{NAME}.fbx")
    bpy.context.view_layer.update()
    parts = [o for o in bpy.data.objects if o.name not in before]
    meshes = []
    for o in parts:
        if o.type != 'MESH':
            continue
        world = o.matrix_world.copy()
        o.parent = None
        o.matrix_world = world
        if o.name.split('.')[0].endswith('_Logo'):
            # the label picture: a grid of small squares over the label, each the average colour of its part of
            # BinLabel_<NAME>.png (the menu town has no image textures)
            img = bpy.data.images.load(rf"D:/Recreo/Recreo/Assets/_Project/Art/Models/Bins/BinLabel_{NAME}.png",
                                       check_existing=True)
            W, H = img.size
            px = list(img.pixels)
            me0 = o.data
            uvl = me0.uv_layers.active
            poly = me0.polygons[0]
            corners = [(world @ me0.vertices[me0.loops[li].vertex_index].co, _V(uvl.data[li].uv)) for li in poly.loop_indices]
            # the plane's corner at uv (0,0), and its edges along u and v
            o00 = min(corners, key=lambda c: c[1].x + c[1].y)[0]
            ou = max(corners, key=lambda c: c[1].x - c[1].y)[0] - o00
            ov = max(corners, key=lambda c: c[1].y - c[1].x)[0] - o00
            nu, nv = 24, 33
            bm = bmesh.new()
            cols = []
            for j in range(nv):
                for i in range(nu):
                    u0, u1, v0, v1 = i / nu, (i + 1) / nu, j / nv, (j + 1) / nv
                    f = bm.faces.new([bm.verts.new(o00 + ou * a + ov * b) for a, b in ((u0, v0), (u1, v0), (u1, v1), (u0, v1))])
                    acc, cnt = [0.0, 0.0, 0.0], 0
                    for yy in range(int(v0 * H), max(int(v0 * H) + 1, int(v1 * H))):
                        for xx in range(int(u0 * W), max(int(u0 * W) + 1, int(u1 * W)), 2):
                            k = (yy * W + xx) * 4
                            acc[0] += px[k]; acc[1] += px[k + 1]; acc[2] += px[k + 2]; cnt += 1
                    cols.append(tuple(a / cnt for a in acc))
            nrm = (world.to_3x3() @ me0.polygons[0].normal).normalized()
            bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
            for f in bm.faces:
                f.normal_update()
                if f.normal.dot(nrm) < 0:
                    f.normal_flip()
            me = bpy.data.meshes.new(f'Bin_{NAME}_LabelPicture')
            bm.to_mesh(me); bm.free()
            lg = bpy.data.objects.new(f'Bin_{NAME}_LabelPicture', me)
            bpy.context.scene.collection.objects.link(lg)
            dio.finish(lg, '#ffffff', bevel=0, smooth=False)
            ca = me.color_attributes['Col']
            for pl, colr in zip(me.polygons, cols):
                lin = tuple(v / 12.92 if v <= 0.04045 else ((v + 0.055) / 1.055) ** 2.4 for v in colr) + (1.0,)
                for li in pl.loop_indices:
                    ca.data[li].color = lin
            meshes.append(lg)
            bpy.data.objects.remove(o, do_unlink=True)
            continue
        base = tuple(next(nd for nd in o.data.materials[0].node_tree.nodes if nd.type == 'BSDF_PRINCIPLED').inputs['Base Color'].default_value)
        o.data.materials.clear()
        o.data.materials.append(dio.material('DIO_Solid'))
        dio.paint(o, base)
        for c2 in list(o.users_collection):
            c2.objects.unlink(o)
        dio.collection().objects.link(o)
        meshes.append(o)
    for o in [o for o in bpy.data.objects if o.name not in before and o.type != 'MESH']:
        bpy.data.objects.remove(o, do_unlink=True)
    b = dio.join(meshes, old_name)
    bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
    lo, hi = _bounds([b])
    dio.set_origin(b, _V(((lo.x + hi.x) / 2, (lo.y + hi.y) / 2, lo.z)))
    b.matrix_world = old_matrix                                       # the old bin's exact place, turn and size
    for c2 in list(b.users_collection):
        c2.objects.unlink(b)
    for c2 in old_colls:
        c2.objects.link(b)
    dio.mark_standing(b)
    return f'{b.name}: {old_verts} -> {len(b.data.vertices)} verts'


print([rebuild(n) for n in ('PAPER', 'PLASTIC_METAL', 'GLASS', 'GENERAL')])
