"""Diorama_Menu: closes the small gaps in the scene's older parts (10 Nov 2026, Iteration 29; the developer: "fix the
menu's older parts that you still haven't touched"). The menu scene was built step by step (no single script), so this
edits the open file in place. Run with Diorama_Menu.blend open, after build_menu_details.py if that is run again:
    exec(open(r"D:/Recreo/Recreo/BlenderSource/Dioramas/fix_menu_gaps.py").read())
Each object is changed once (it gets the custom property 'gapfix'), so the script can be run again safely.

What dio.float_report() listed (81 objects touching nothing) and what is done about each:
- window sills: 2.5 cm in front of the upper wall            -> pushed 2.9 cm back, into the wall;
- window shutters: about 2 cm beside their window frame      -> slid sideways until they overlap the frame by 4 mm;
- shop-front frames (3): 5 cm in front of the ground floor   -> pushed back 5.4 cm;
- lanterns (22): their cords ended 27 cm under the ceiling   -> each cord lengthened up to the ceiling, the lantern's
  origin moved to that point (it sways from there);
- awning rails: a bar hanging 0.5 m under each canopy's raised front edge -> build_menu_details.py now builds the
  bar under that edge (and no canopy where a street tree stands). The rail step below only acts on a rail that
  still hangs free;
- Det_CarL: 2.6 cm above the road                            -> set down on it."""
import bpy, re, sys, importlib.util
from mathutils import Vector

if 'dio' not in sys.modules:
    _spec = importlib.util.spec_from_file_location('dio', r"D:/Recreo/Recreo/BlenderSource/Dioramas/dio_kit.py")
    _m = importlib.util.module_from_spec(_spec); sys.modules['dio'] = _m; _spec.loader.exec_module(_m)
dio = sys.modules['dio']
O = bpy.data.objects
done = {'sill': 0, 'shutter': 0, 'frame': 0, 'lantern': 0, 'rail': 0, 'car': 0}


def once(o):
    if o.get('gapfix'):
        return False
    o['gapfix'] = True
    return True


def span(o):
    pts = [o.matrix_world @ Vector(c) for c in o.bound_box]
    return (Vector((min(p.x for p in pts), min(p.y for p in pts), min(p.z for p in pts))),
            Vector((max(p.x for p in pts), max(p.y for p in pts), max(p.z for p in pts))))


bpy.context.view_layer.update()
for o in list(O):
    m = re.match(r'(Shop-?\d+)_Sill\d+$', o.name)
    if m and once(o):
        o.location.y += 0.029
        done['sill'] += 1
    m = re.match(r'(Shop-?\d+)_Shutter(\d)-?1$', o.name)
    if m and not o.get('gapfix'):
        frame = O.get(f'{m.group(1)}_WinFrame{m.group(2)}')
        if frame is not None:
            (slo, shi), (flo, fhi) = span(o), span(frame)
            if shi.x <= (flo.x + fhi.x) / 2:                    # the shutter on the frame's left
                dx = flo.x - shi.x + 0.004
            else:
                dx = fhi.x - slo.x - 0.004
            if 0.0 < abs(dx) < 0.08 and ((dx > 0) == (shi.x <= (flo.x + fhi.x) / 2)):
                o.location.x += dx
                o['gapfix'] = True
                done['shutter'] += 1
    m = re.match(r'(Shop-?\d+)_ShopFrame$', o.name)
    if m and once(o):
        ground = O.get(m.group(1) + '_Ground')
        if ground is not None:
            gap = span(ground)[0].y - span(o)[1].y              # the ground floor's front face is behind the frame
            if 0.0 < gap < 0.12:
                o.location.y += gap + 0.004
                done['frame'] += 1

bpy.context.view_layer.update()
dg = bpy.context.evaluated_depsgraph_get()
for o in [o for o in O if o.name.startswith('Sway_Lantern')]:
    if o.get('gapfix'):
        continue
    top = o.matrix_world.translation.copy()                     # the lantern's origin is the top of its cord
    # the ray starts 3 cm above the cord: some lanterns have a cap face just above their origin, which a ray from the
    # origin itself hit first (8 of the 22 were skipped that way on the first run)
    hit = bpy.context.scene.ray_cast(dg, top + Vector((0, 0, 0.03)), Vector((0, 0, 1)))
    if not hit[0]:
        continue
    d = hit[1].z - top.z
    if not 0.02 < d < 0.6:
        continue
    o['gapfix'] = True
    name = o.name
    # The lanterns share mesh data. Joining a cord into a shared mesh and moving its origin changed every lantern
    # that used it (their bodies dropped 0.5 m on the first try), so each lantern gets its own copy first.
    if o.data.users > 1:
        o.data = o.data.copy()
    cord = dio.cyl('tmp_cord', 0.012, d + 0.006, (top.x, top.y, top.z + d / 2), '#2b2420', verts=8, bevel=0, smooth=False)
    o = dio.join([o, cord], name)
    dio.set_origin(o, Vector((top.x, top.y, top.z + d)))
    done['lantern'] += 1

bpy.context.view_layer.update()
for o in [o for o in O if re.match(r'Det_AwningRail-?\d+$', o.name)]:
    if not once(o):
        continue
    awning = O.get(o.name.replace('Rail', ''))
    if awning is None:
        continue
    (rlo, rhi), (alo, _ahi) = span(o), span(awning)
    front = [(awning.matrix_world @ v.co).z for v in awning.data.vertices if (awning.matrix_world @ v.co).y < alo.y + 0.05]
    if front and min(front) - rhi.z > 0.02:
        o.location.z += min(front) - rhi.z + 0.006               # the bar's top meets the front edge's underside
        done['rail'] += 1

car = O.get('Det_CarL')
if car is not None and once(car):
    lo, _hi = span(car)
    ground = span(O['Road'])[1].z if O.get('Road') is not None else lo.z      # the road's top (a ray down would hit the car)
    if 0.0 < lo.z - ground < 0.1:
        car.location.z -= lo.z - ground + 0.003
        done['car'] += 1

bpy.context.view_layer.update()
print('gap fixes', done)
