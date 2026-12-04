"""The practice room's painted cabinet, repainted in clean flat colours (2 Dec 2026, after the developer's screenshot).

build_practice_room.py imports Poly Haven's "Painted Wooden Cabinet" (CC0) and bakes its colour texture (chipped white
paint over wood) into vertex colours on a fine grid (place_imported(); the dioramas have no image textures). In the game
that bake read as a patchy white: blotches of grey and brown across the doors, drawers and the skirt. This script gives
each part of the cabinet one clean colour instead, and lets the toon shading and ink outlines draw its shape:

- the body, the two drawers and the two doors: an off-white paint, a little warm so it doesn't glare under bloom;
  their hidden faces (inside the drawers and the body: a ray from the face, along its normal, hits the cabinet itself)
  a dark wood, so the gaps between the drawers and doors stay dark;
- the top: one dark wood colour;
- the handles, knob and hinges (the small separate pieces): one dark metal.

The parts are found as the mesh's separate islands (the cabinet is one joined object, 13 islands: body, top, two
drawers, two doors, two pulls, a knob and four hinges). Run in Diorama_Practice.blend through the Blender MCP:
    exec(open(r"D:/Recreo/Recreo/BlenderSource/Dioramas/practice_cabinet_paint.py", encoding="utf-8").read())
then save (compress=True) and export with dio_kit: dio.export('Practice'). Safe to run again; run it again after
build_practice_room.py rebuilds the room.
"""
import bpy, bmesh
from mathutils.bvhtree import BVHTree

PAINT = (222, 215, 199)     # warm off-white paint
INSIDE = (92, 70, 52)       # the raw wood inside the body and the drawers
TOP = (66, 44, 30)          # the dark wood top
METAL = (36, 34, 33)        # handles, knob and hinges


def _lin(c):
    """sRGB 0-255 to the linear 0-1 values Blender stores in a colour attribute."""
    out = []
    for v in c:
        s = v / 255.0
        out.append(s / 12.92 if s <= 0.04045 else ((s + 0.055) / 1.055) ** 2.4)
    return (*out, 1.0)


def repaint(name='Cabinet'):
    obj = bpy.data.objects.get(name)
    if obj is None or obj.type != 'MESH':
        return f'{name}: not found'
    me = obj.data
    attr = me.color_attributes.get('Col')
    if attr is None:
        return f'{name}: no Col colour attribute'

    bm = bmesh.new()
    bm.from_mesh(me)
    bm.faces.ensure_lookup_table()
    tree = BVHTree.FromBMesh(bm)

    # The mesh's islands (connected faces).
    seen, islands = set(), []
    for f in bm.faces:
        if f.index in seen:
            continue
        stack, comp = [f], []
        seen.add(f.index)
        while stack:
            x = stack.pop()
            comp.append(x)
            for e in x.edges:
                for y in e.link_faces:
                    if y.index not in seen:
                        seen.add(y.index)
                        stack.append(y)
        islands.append(comp)

    zmax = max(v.co.z for v in bm.verts)
    counts = {'paint': 0, 'inside': 0, 'top': 0, 'metal': 0}
    colours = {}
    for comp in islands:
        area = sum(f.calc_area() for f in comp)
        zs = [v.co.z for f in comp for v in f.verts]
        if area < 0.05:
            kind = 'metal'                                  # pulls, knob, hinges: small pieces
        elif min(zs) > zmax - 0.08:
            kind = 'top'                                    # the slab at the very top
        else:
            kind = 'body'
        for f in comp:
            if kind == 'body':
                c = f.calc_center_median()
                hit = tree.ray_cast(c + f.normal * 0.003, f.normal, 2.0)
                k = 'inside' if hit[0] is not None else 'paint'
            else:
                k = kind
            colours[f.index] = k
            counts[k] += 1
    bm.free()

    col = {'paint': _lin(PAINT), 'inside': _lin(INSIDE), 'top': _lin(TOP), 'metal': _lin(METAL)}
    for p in me.polygons:
        value = col[colours[p.index]]
        for li in p.loop_indices:
            attr.data[li].color = value
    me.update()
    return f'{name}: {len(islands)} islands, faces ' + ', '.join(f'{k} {v}' for k, v in counts.items())


print(repaint())
