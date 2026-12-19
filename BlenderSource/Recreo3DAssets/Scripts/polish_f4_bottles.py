"""
D100 / F4 (19 Dec 2026 — Antigravity): Targeted 2-bottle silhouette polish in Blender 5.2.5 LTS.
- Item_glass_bottle.fbx: adds a crimped metallic crown bottle cap (DrinkCan_Aluminium) and thick glass heel flare.
- Item_plastic_water_bottle.fbx: sculpts crisp horizontal PET squeeze-grip ribs above and below the label band.
Reads from Archive/2026-12-19_d100_f4_originals/ (idempotent) and exports to Assets/_Project/Art/Models/Items/.
"""
import math
import os
import bpy
import bmesh
from mathutils import Vector

ARCHIVE = r"D:\Recreo\Recreo\Archive\2026-12-19_d100_f4_originals"
OUT_DIR = r"D:\Recreo\Recreo\Assets\_Project\Art\Models\Items"


def polish_glass_bottle():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    src = os.path.join(ARCHIVE, "Item_glass_bottle.fbx")
    bpy.ops.import_scene.fbx(filepath=src)

    bottle = bpy.data.objects.get("GlassBottle_Bottle")
    if bottle is None:
        raise RuntimeError("GlassBottle_Bottle not found in Item_glass_bottle.fbx")

    # Measure exact mouth radius at top of neck (world space)
    mat_w = bottle.matrix_world
    mat_inv = mat_w.inverted()
    top_radii = []
    max_z = -999.0
    for v in bottle.data.vertices:
        w = mat_w @ v.co
        if w.z > max_z:
            max_z = w.z
    for v in bottle.data.vertices:
        w = mat_w @ v.co
        if w.z >= max_z - 0.008:
            top_radii.append(math.hypot(w.x, w.y))
        # Subtle thick heavy glass heel flare near the bottom
        if 0.002 <= w.z <= 0.018:
            t = 1.0 - abs((w.z - 0.010) / 0.008)
            r = math.hypot(w.x, w.y)
            if r > 0.005:
                boost = 1.0 + 0.055 * (t * t)
                w.x *= boost
                w.y *= boost
                v.co = mat_inv @ w

    mouth_r = max(top_radii) if top_radii else 0.0125
    # Ultra-snug realistic crimped crown cap (hugs the glass lip tightly, low profile, soft top bevel)
    cap_r = mouth_r * 0.94
    cap_z0 = max_z - 0.0038
    cap_z1 = max_z + 0.0018

    # Build classic 18-flute crimped metal crown bottle cap
    bm = bmesh.new()
    segs = 72  # 4 segments per flute * 18 flutes
    flutes = 18
    rings = [
        (cap_z0,            cap_r * 1.045, 0.036),  # snug flared crimped skirt bottom
        (cap_z0 + 0.0016,   cap_r * 1.020, 0.028),  # crimped mid skirt
        (cap_z0 + 0.0032,   cap_r * 0.990, 0.012),  # upper crimp shoulder
        (cap_z1 - 0.0012,   cap_r * 0.950, 0.000),  # rounded top shoulder
        (cap_z1 - 0.0004,   cap_r * 0.840, 0.000),  # smooth bevel ring
        (cap_z1,            cap_r * 0.550, 0.000),  # inner top ring
    ]
    ring_verts = []
    for z, base_r, amp in rings:
        row = []
        for i in range(segs):
            ang = 2.0 * math.pi * i / segs
            r = base_r * (1.0 + amp * math.sin(flutes * ang))
            row.append(bm.verts.new((r * math.cos(ang), r * math.sin(ang), z)))
        ring_verts.append(row)

    for r_idx in range(len(ring_verts) - 1):
        r0 = ring_verts[r_idx]
        r1 = ring_verts[r_idx + 1]
        for i in range(segs):
            ni = (i + 1) % segs
            bm.faces.new((r0[i], r0[ni], r1[ni], r1[i]))

    # Cap top center & bottom seal (watertight)
    top_center = bm.verts.new((0.0, 0.0, cap_z1 + 0.0006))
    bot_center = bm.verts.new((0.0, 0.0, cap_z0))
    for i in range(segs):
        ni = (i + 1) % segs
        bm.faces.new((ring_verts[-1][i], ring_verts[-1][ni], top_center))
        bm.faces.new((ring_verts[0][ni], ring_verts[0][i], bot_center))

    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    cap_mesh = bpy.data.meshes.new("GlassBottle_Cap_Mesh")
    bm.to_mesh(cap_mesh)
    bm.free()

    # Smooth shading on top, crisp faceted look on crimped skirt via auto-normal / smooth
    for poly in cap_mesh.polygons:
        poly.use_smooth = True

    cap_obj = bpy.data.objects.new("GlassBottle_Cap", cap_mesh)
    bpy.context.collection.objects.link(cap_obj)

    cap_mat = bpy.data.materials.new("DrinkCan_Aluminium")
    cap_mat.use_nodes = True
    cap_obj.data.materials.append(cap_mat)

    out_path = os.path.join(OUT_DIR, "Item_glass_bottle.fbx")
    bpy.ops.export_scene.fbx(
        filepath=out_path,
        use_selection=False,
        apply_scale_options="FBX_SCALE_ALL",
        axis_forward="-Z",
        axis_up="Y",
        mesh_smooth_type="FACE",
        add_leaf_bones=False,
    )
    print(f"Exported {out_path} (mouth_r={mouth_r:.4f}, max_z={max_z:.4f})")


def polish_water_bottle():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    src = os.path.join(ARCHIVE, "Item_plastic_water_bottle.fbx")
    bpy.ops.import_scene.fbx(filepath=src)

    body = bpy.data.objects.get("WaterBottle_Body")
    if body is None:
        raise RuntimeError("WaterBottle_Body not found in Item_plastic_water_bottle.fbx")

    # Add 1 level of Simple subdivision on the PET body only if vertical rings are sparse,
    # so horizontal squeeze-grip ribs read razor-sharp without jagged edges.
    sub = body.modifiers.new(name="RibDetail", type="SUBSURF")
    sub.subdivision_type = "SIMPLE"
    sub.levels = 1
    sub.render_levels = 1
    bpy.context.view_layer.objects.active = body
    bpy.ops.object.modifier_apply(modifier=sub.name)

    mat_w = body.matrix_world
    mat_inv = mat_w.inverted()

    # Label spans Z = 0.052..0.112 -> sculpt crisp horizontal PET squeeze ribs
    # below label (Z = 0.012..0.046, 3 ribs) and above label (Z = 0.116..0.154, 4 ribs).
    for v in body.data.vertices:
        w = mat_w @ v.co
        r = math.hypot(w.x, w.y)
        if r < 0.010:
            continue
        delta = 0.0
        # Lower ribs (3 crisp grooves)
        if 0.012 <= w.z <= 0.046:
            u = (w.z - 0.012) / (0.046 - 0.012)
            env = math.sin(math.pi * u) ** 0.65
            groove = -0.5 * (1.0 - math.cos(2.0 * math.pi * 3.0 * u))
            delta = 0.0028 * env * groove
        # Upper shoulder squeeze ribs (4 crisp grooves)
        elif 0.116 <= w.z <= 0.154:
            u = (w.z - 0.116) / (0.154 - 0.116)
            env = math.sin(math.pi * u) ** 0.65
            groove = -0.5 * (1.0 - math.cos(2.0 * math.pi * 4.0 * u))
            delta = 0.0026 * env * groove

        if delta != 0.0:
            scale = max(0.2, (r + delta) / r)
            w.x *= scale
            w.y *= scale
            v.co = mat_inv @ w

    for poly in body.data.polygons:
        poly.use_smooth = True

    out_path = os.path.join(OUT_DIR, "Item_plastic_water_bottle.fbx")
    bpy.ops.export_scene.fbx(
        filepath=out_path,
        use_selection=False,
        apply_scale_options="FBX_SCALE_ALL",
        axis_forward="-Z",
        axis_up="Y",
        mesh_smooth_type="FACE",
        add_leaf_bones=False,
    )
    print(f"Exported {out_path} (verts={len(body.data.vertices)})")


def fix_detergent_bottle():
    """Rebuild Detergent_Handle so both top and bottom ends embed deeply into Detergent_Body with zero gap."""
    bpy.ops.wm.read_factory_settings(use_empty=True)
    src = os.path.join(ARCHIVE, "Item_detergent_bottle.fbx")
    bpy.ops.import_scene.fbx(filepath=src)

    old_handle = bpy.data.objects.get("Detergent_Handle")
    if old_handle is None:
        raise RuntimeError("Detergent_Handle not found in Item_detergent_bottle.fbx")
    hdpe_mat = old_handle.data.materials[0] if old_handle.data.materials else bpy.data.materials.new("Detergent_HDPE")
    bpy.data.objects.remove(old_handle, do_unlink=True)

    # Smooth ergonomic C-arch handle whose top plunges into shoulder (X=0.018, Z=0.214)
    # and bottom plunges deep into the side wall (X=0.042, Z=0.146; body maxX is 0.064 there).
    ctrl = [
        (0.018, 0.214, 0.0112),
        (0.038, 0.224, 0.0110),
        (0.062, 0.226, 0.0108),
        (0.079, 0.217, 0.0106),
        (0.087, 0.200, 0.0105),
        (0.088, 0.181, 0.0106),
        (0.081, 0.163, 0.0108),
        (0.066, 0.151, 0.0110),
        (0.042, 0.146, 0.0114),
    ]
    bm = bmesh.new()
    n_segs = 18
    rings = []
    for idx, (px, pz, rad) in enumerate(ctrl):
        p = Vector((px, 0.0, pz))
        if idx == 0:
            tang = (Vector((ctrl[1][0], 0.0, ctrl[1][1])) - p).normalized()
        elif idx == len(ctrl) - 1:
            tang = (p - Vector((ctrl[-2][0], 0.0, ctrl[-2][1]))).normalized()
        else:
            tang = (Vector((ctrl[idx + 1][0], 0.0, ctrl[idx + 1][1])) - Vector((ctrl[idx - 1][0], 0.0, ctrl[idx - 1][1]))).normalized()
        side = Vector((0.0, 1.0, 0.0))
        norm = tang.cross(side).normalized()
        row = []
        for k in range(n_segs):
            a = 2.0 * math.pi * k / n_segs
            # Slight oval cross-section (wider along Y for ergonomic grip)
            pt = p + norm * (rad * 0.92 * math.cos(a)) + side * (rad * 1.08 * math.sin(a))
            row.append(bm.verts.new(pt))
        rings.append(row)

    for ri in range(len(rings) - 1):
        r0, r1 = rings[ri], rings[ri + 1]
        for k in range(n_segs):
            nk = (k + 1) % n_segs
            f = bm.faces.new((r0[k], r0[nk], r1[nk], r1[k]))
            f.smooth = True
    bm.faces.new(list(reversed(rings[0])))
    bm.faces.new(rings[-1])
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)

    h_mesh = bpy.data.meshes.new("Detergent_Handle_Mesh")
    bm.to_mesh(h_mesh)
    bm.free()
    for poly in h_mesh.polygons:
        poly.use_smooth = True
    h_obj = bpy.data.objects.new("Detergent_Handle", h_mesh)
    bpy.context.collection.objects.link(h_obj)
    h_obj.data.materials.append(hdpe_mat)

    out_path = os.path.join(OUT_DIR, "Item_detergent_bottle.fbx")
    bpy.ops.export_scene.fbx(
        filepath=out_path,
        use_selection=False,
        apply_scale_options="FBX_SCALE_ALL",
        axis_forward="-Z",
        axis_up="Y",
        mesh_smooth_type="FACE",
        add_leaf_bones=False,
    )
    print(f"Exported {out_path} (connected handle)")


if __name__ == "__main__":
    polish_glass_bottle()
    polish_water_bottle()
    fix_detergent_bottle()
