"""
D100 / F4 Pilot (19 Dec 2026 — Antigravity): 4 brand-new stylized real-life Malaysian waste items in Blender 5.2.5 LTS.
- Item_shampoo_bottle.fbx: ergonomic curved oval pump-dispenser bottle + 360-wrap SYAMPU HERBA UVs.
- Item_drink_can.fbx: authentic 325ml tapered soda can with recessed dish, hollow ring-pull tab & SEGAR 100 wrap.
- Item_soy_sauce_bottle.fbx: classic Malaysian Kicap Manis bottle with curved shoulder, flip-top cap & CAP BINTANG wrap.
- Item_plastic_cutlery.fbx: real sculpted concave plastic spoon + 4-tined curved fork with ribbed handles.
All front faces align to -X (matching Recreo's ItemRestYaw camera view), using existing Unity material slot names.
"""
import math
import os
import bpy
import bmesh
from mathutils import Vector, Matrix

OUT_DIR = r"D:\Recreo\Recreo\Assets\_Project\Art\Models\Items"


def make_mat(name):
    m = bpy.data.materials.new(name)
    m.use_nodes = True
    return m


def export_fbx(filename):
    path = os.path.join(OUT_DIR, filename)
    bpy.ops.export_scene.fbx(
        filepath=path,
        use_selection=False,
        apply_scale_options="FBX_SCALE_ALL",
        axis_forward="-Z",
        axis_up="Y",
        mesh_smooth_type="FACE",
        add_leaf_bones=False,
    )
    print(f"Exported {path}")


def build_lathe_mesh(name, profile, segs=48, rx_scale=1.0, ry_scale=1.0,
                     uv_z_range=None, mat_by_band=None, close_bottom=True, close_top=True):
    """
    profile: list of (z, r) from bottom to top.
    mat_by_band: optional callable(z_mid) -> material_index
    uv_z_range: optional (z0, z1) for cylindrical UVs with U=0.5 facing -X (reading left-to-right from -X).
    """
    bm = bmesh.new()
    uv_layer = bm.loops.layers.uv.new("UVMap")
    rings = []
    for z, r in profile:
        row = []
        for i in range(segs + 1):  # +1 seam duplicate for clean cylindrical UV wrap
            # Camera views from +X (rotated gently toward -Y by ItemRestYaw).
            # Standing at +X looking toward -X: LEFT = +Y (u=0.25), FRONT = +X (u=0.50), RIGHT = -Y (u=0.75), BACK = -X (u=0/1).
            u = i / float(segs)
            # Offset -0.52 rad (~-30 deg) so U=0.5 faces dead-center after PlayFieldConfig.ItemRestYaw rotation!
            ang = math.pi * (2.0 * u - 1.0) - 0.52
            x = r * rx_scale * math.cos(ang)
            y = r * ry_scale * math.sin(ang)
            row.append(bm.verts.new((x, y, z)))
        rings.append((z, row))

    for ri in range(len(rings) - 1):
        z0, r0 = rings[ri]
        z1, r1 = rings[ri + 1]
        z_mid = 0.5 * (z0 + z1)
        m_idx = mat_by_band(z_mid) if mat_by_band else 0
        for i in range(segs):
            # Outward normals as ang decreases -> (r0[i], r1[i], r1[i+1], r0[i+1])
            f = bm.faces.new((r0[i], r1[i], r1[i + 1], r0[i + 1]))
            f.material_index = m_idx
            f.smooth = True
            if uv_z_range is not None:
                uz0, uz1 = uv_z_range
                v0 = max(0.0, min(1.0, (z0 - uz0) / max(1e-5, uz1 - uz0)))
                v1 = max(0.0, min(1.0, (z1 - uz0) / max(1e-5, uz1 - uz0)))
                u0 = i / float(segs)
                u1 = (i + 1) / float(segs)
                uvs = [(u0, v0), (u0, v1), (u1, v1), (u1, v0)]
                for loop, uv in zip(f.loops, uvs):
                    loop[uv_layer].uv = uv

    if close_bottom:
        zb, rb = rings[0]
        cb = bm.verts.new((0.0, 0.0, zb))
        for i in range(segs):
            f = bm.faces.new((rb[i], rb[i + 1], cb))
            f.material_index = mat_by_band(zb) if mat_by_band else 0
            f.smooth = False
    if close_top:
        zt, rt = rings[-1]
        ct = bm.verts.new((0.0, 0.0, zt))
        for i in range(segs):
            f = bm.faces.new((rt[i + 1], rt[i], ct))
            f.material_index = mat_by_band(zt) if mat_by_band else 0
            f.smooth = False

    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    mesh = bpy.data.meshes.new(name + "_Mesh")
    bm.to_mesh(mesh)
    bm.free()
    obj = bpy.data.objects.new(name, mesh)
    bpy.context.collection.objects.link(obj)
    return obj


# ==============================================================================
# 1. SHAMPOO BOTTLE — Ergonomic curved oval pump-dispenser bottle
# ==============================================================================
def build_shampoo_bottle():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    m_body = make_mat("Shampoo_Body")
    m_cap = make_mat("Shampoo_Cap")
    m_line = make_mat("Shampoo_CapLine")

    # Ergonomic tapered bottle body (broad face along Y facing -X, subtle rounded waist & shoulder)
    profile = [
        (0.000, 0.028),
        (0.004, 0.032),
        (0.014, 0.0345),
        (0.045, 0.0365),
        (0.085, 0.0380),
        (0.125, 0.0372),
        (0.148, 0.0335),
        (0.162, 0.0255),
        (0.170, 0.0155),
        (0.176, 0.0135),
    ]
    body = build_lathe_mesh(
        "Shampoo_Body", profile, segs=48, rx_scale=0.66, ry_scale=1.08,
        uv_z_range=(0.004, 0.168)
    )
    body.data.materials.append(m_body)

    # Ribbed pump collar & neck ring (Shampoo_Cap + Shampoo_CapLine)
    collar_prof = [
        (0.174, 0.0152),
        (0.176, 0.0160),
        (0.186, 0.0160),
        (0.189, 0.0142),
        (0.193, 0.0130),
        (0.194, 0.0068),  # pump shaft step
        (0.206, 0.0068),
    ]
    collar = build_lathe_mesh(
        "Shampoo_Collar", collar_prof, segs=36,
        mat_by_band=lambda z: 1 if 0.174 <= z <= 0.187 else 0
    )
    collar.data.materials.append(m_cap)
    collar.data.materials.append(m_line)

    # Iconic curved pump dispenser head + angled dispensing spout pointing toward (-0.5, +0.86) so it reads cleanly in 3/4 view!
    bm = bmesh.new()
    # Pump head cylinder/dome at top of shaft
    bmesh.ops.create_cone(
        bm, cap_ends=True, cap_tris=False, segments=28,
        radius1=0.0125, radius2=0.0110, depth=0.016,
        matrix=Matrix.Translation((0.0, 0.0, 0.213))
    )
    # Tapered dispensing nozzle arm extending toward -Y (clean right-hand silhouette in front +X view)
    nozzle_pts = [
        ((0.0, -0.006, 0.215), 0.0062, 0.0052),
        ((0.0, -0.018, 0.216), 0.0054, 0.0044),
        ((0.0, -0.032, 0.215), 0.0045, 0.0036),
        ((0.0, -0.043, 0.211), 0.0038, 0.0030),
        ((0.0, -0.048, 0.205), 0.0034, 0.0028),
    ]
    n_segs = 16
    n_rings = []
    for idx, (pos, rx, rz) in enumerate(nozzle_pts):
        p = Vector(pos)
        if idx < len(nozzle_pts) - 1:
            tang = (Vector(nozzle_pts[idx + 1][0]) - p).normalized()
        else:
            tang = (p - Vector(nozzle_pts[idx - 1][0])).normalized()
        side = Vector((1.0, 0.0, 0.0))
        up = side.cross(tang).normalized()
        row = []
        for k in range(n_segs):
            a = 2.0 * math.pi * k / n_segs
            pt = p + side * (rx * math.cos(a)) + up * (rz * math.sin(a))
            row.append(bm.verts.new(pt))
        n_rings.append(row)
    for ri in range(len(n_rings) - 1):
        r0, r1 = n_rings[ri], n_rings[ri + 1]
        for k in range(n_segs):
            nk = (k + 1) % n_segs
            f = bm.faces.new((r0[k], r0[nk], r1[nk], r1[k]))
            f.smooth = True
    # Cap nozzle tip
    tip_c = bm.verts.new(Vector((0.0, -0.049, 0.204)))
    for k in range(n_segs):
        nk = (k + 1) % n_segs
        bm.faces.new((n_rings[-1][k], n_rings[-1][nk], tip_c))

    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    pump_mesh = bpy.data.meshes.new("Shampoo_Cap_Mesh")
    bm.to_mesh(pump_mesh)
    bm.free()
    for p in pump_mesh.polygons:
        p.use_smooth = True
    pump = bpy.data.objects.new("Shampoo_Cap", pump_mesh)
    bpy.context.collection.objects.link(pump)
    pump.data.materials.append(m_cap)

    export_fbx("Item_shampoo_bottle.fbx")


# ==============================================================================
# 2. DRINK CAN — Authentic 325ml tapered soda can with sculpted ring-pull tab
# ==============================================================================
def build_drink_can():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    m_alu = make_mat("DrinkCan_Aluminium")
    m_dark = make_mat("DrinkCan_Aluminium_Dark")
    m_paint = make_mat("DrinkCan_Paint")

    profile = [
        (0.003, 0.020),   # bottom dome center rim
        (0.000, 0.0255),  # standing chime ring
        (0.002, 0.0275),
        (0.009, 0.0326),  # bottom taper
        (0.012, 0.0330),  # start of painted body
        (0.058, 0.0330),
        (0.103, 0.0330),  # end of painted body
        (0.109, 0.0308),  # iconic tapered aluminium shoulder
        (0.114, 0.0274),  # neck ring
        (0.1175, 0.0282), # rolled top rim outer
        (0.1185, 0.0272), # rolled top rim crest
        (0.1175, 0.0258), # rolled top rim inner
        (0.1132, 0.0246), # recessed lid dish
    ]
    can = build_lathe_mesh(
        "DrinkCan_Body", profile, segs=48,
        uv_z_range=(0.012, 0.103),
        mat_by_band=lambda z: 1 if 0.012 <= z <= 0.103 else 0
    )
    can.data.materials.append(m_alu)
    can.data.materials.append(m_paint)

    # Dark oval drink opening (recessed slightly inside top dish toward -X front)
    bm = bmesh.new()
    bmesh.ops.create_cone(
        bm, cap_ends=True, cap_tris=False, segments=24,
        radius1=0.0095, radius2=0.0095, depth=0.0014,
        matrix=Matrix.Translation((-0.0115, 0.0, 0.1135)) @ Matrix.Diagonal((1.0, 0.72, 1.0, 1.0))
    )
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    mouth_m = bpy.data.meshes.new("DrinkCan_Mouth_Mesh")
    bm.to_mesh(mouth_m); bm.free()
    mouth = bpy.data.objects.new("DrinkCan_Mouth", mouth_m)
    bpy.context.collection.objects.link(mouth)
    mouth.data.materials.append(m_dark)

    # Center aluminum rivet
    bm = bmesh.new()
    bmesh.ops.create_cone(
        bm, cap_ends=True, cap_tris=False, segments=16,
        radius1=0.0028, radius2=0.0024, depth=0.0022,
        matrix=Matrix.Translation((0.001, 0.0, 0.1143))
    )
    rivet_m = bpy.data.meshes.new("DrinkCan_Rivet_Mesh")
    bm.to_mesh(rivet_m); bm.free()
    rivet = bpy.data.objects.new("DrinkCan_Rivet", rivet_m)
    bpy.context.collection.objects.link(rivet)
    rivet.data.materials.append(m_dark)

    # Sculpted hollow ring-pull tab angled slightly up at 14 degrees so it catches gleaming chrome highlights!
    bm = bmesh.new()
    # Ring loop (extruded elliptical ring) + nose paddle over rivet
    ring_segs = 24
    r_out_x, r_out_y = 0.0092, 0.0068
    r_in_x, r_in_y = 0.0058, 0.0038
    thick = 0.0014
    cx = 0.0085
    bot_out, bot_in, top_out, top_in = [], [], [], []
    for i in range(ring_segs):
        a = 2.0 * math.pi * i / ring_segs
        ca, sa = math.cos(a), math.sin(a)
        bot_out.append(bm.verts.new((cx + r_out_x * ca, r_out_y * sa, 0.0)))
        bot_in.append(bm.verts.new((cx + r_in_x * ca, r_in_y * sa, 0.0)))
        top_out.append(bm.verts.new((cx + r_out_x * ca, r_out_y * sa, thick)))
        top_in.append(bm.verts.new((cx + r_in_x * ca, r_in_y * sa, thick)))
    for i in range(ring_segs):
        ni = (i + 1) % ring_segs
        bm.faces.new((top_out[i], top_out[ni], top_in[ni], top_in[i]))
        bm.faces.new((bot_in[i], bot_in[ni], bot_out[ni], bot_out[i]))
        bm.faces.new((bot_out[i], bot_out[ni], top_out[ni], top_out[i]))
        bm.faces.new((top_in[i], top_in[ni], bot_in[ni], bot_in[i]))
    # Nose bridge plate connecting ring to opening
    bmesh.ops.create_cube(
        bm, size=1.0,
        matrix=Matrix.Translation((-0.0025, 0.0, thick * 0.5)) @ Matrix.Diagonal((0.011, 0.009, thick, 1.0))
    )
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    tab_m = bpy.data.meshes.new("DrinkCan_Tab_Mesh")
    bm.to_mesh(tab_m); bm.free()
    tab = bpy.data.objects.new("DrinkCan_Tab", tab_m)
    tab.location = (0.0, 0.0, 0.1142)
    tab.rotation_euler = (0.0, -math.radians(14.0), 0.0)
    bpy.context.collection.objects.link(tab)
    tab.data.materials.append(m_alu)

    export_fbx("Item_drink_can.fbx")


# ==============================================================================
# 3. SOY SAUCE BOTTLE — Classic Malaysian Kicap Manis glass bottle + flip-top cap
# ==============================================================================
def build_soy_sauce_bottle():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    m_glass = make_mat("Glass_DarkSauce")
    m_cap = make_mat("SoySauce_Cap")
    m_label = make_mat("SoySauce_Label")
    m_label_back = make_mat("SoySauce_LabelBack")
    m_red = make_mat("SoySauce_Red")

    # Iconic Malaysian kicap bottle profile: heavy glass heel, cylindrical waist, classic rounded shoulder, slim neck + embossed neck bead
    bottle_prof = [
        (0.005, 0.024),
        (0.000, 0.028),
        (0.004, 0.0325),
        (0.015, 0.0338),  # thick heavy glass heel
        (0.025, 0.0326),
        (0.085, 0.0324),
        (0.142, 0.0326),
        (0.160, 0.0310),
        (0.176, 0.0255),  # classic sloped kicap shoulder
        (0.192, 0.0180),
        (0.208, 0.0138),
        (0.224, 0.0132),
        (0.230, 0.0148),  # embossed glass neck ring
        (0.235, 0.0132),
        (0.244, 0.0132),
    ]
    bottle = build_lathe_mesh("SoySauce_Bottle", bottle_prof, segs=48)
    bottle.data.materials.append(m_glass)

    # Crisp wrap-around heritage paper label (Z = 0.034..0.138), closed with inward bevels so Ink pass has zero edge spikes
    lbl_prof = [
        (0.034, 0.0318),
        (0.0345, 0.0332),
        (0.086, 0.0331),
        (0.1375, 0.0333),
        (0.138, 0.0318),
    ]
    label = build_lathe_mesh(
        "SoySauce_Label", lbl_prof, segs=48,
        uv_z_range=(0.0345, 0.1375), close_bottom=False, close_top=False
    )
    label.data.materials.append(m_label)
    label.data.materials.append(m_label_back)

    # Red tamper-seal neck sleeve (closed edges to avoid open-shell Ink spikes)
    neck_prof = [
        (0.208, 0.0132),
        (0.209, 0.0144),
        (0.224, 0.0138),
        (0.230, 0.0153),
        (0.235, 0.0140),
        (0.236, 0.0130),
    ]
    neck = build_lathe_mesh("SoySauce_NeckBand", neck_prof, segs=36, close_bottom=False, close_top=False)
    neck.data.materials.append(m_red)

    # Iconic Malaysian Kicap flip-top red cap (ribbed base + beveled domed flip lid + front thumb lift tab + back hinge)
    cap_prof = [
        (0.236, 0.0158),
        (0.240, 0.0162),
        (0.252, 0.0160),
        (0.2535, 0.0146),  # flip-lid seam groove
        (0.2555, 0.0158),
        (0.264, 0.0150),
        (0.268, 0.0120),
        (0.270, 0.0065),
    ]
    cap = build_lathe_mesh("SoySauce_Cap", cap_prof, segs=36)
    cap.data.materials.append(m_cap)

    # Add thumb-lift tab at front (+X) and hinge knuckle at back (-X) onto SoySauce_Cap
    bm = bmesh.new()
    bm.from_mesh(cap.data)
    # Front thumb lip (+X)
    bmesh.ops.create_cube(
        bm, size=1.0,
        matrix=Matrix.Translation((0.0165, 0.0, 0.258)) @ Matrix.Diagonal((0.0055, 0.011, 0.0055, 1.0))
    )
    # Back hinge block (-X)
    bmesh.ops.create_cube(
        bm, size=1.0,
        matrix=Matrix.Translation((-0.0155, 0.0, 0.254)) @ Matrix.Diagonal((0.005, 0.009, 0.012, 1.0))
    )
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bm.to_mesh(cap.data)
    bm.free()

    export_fbx("Item_soy_sauce_bottle.fbx")


# ==============================================================================
# 4. PLASTIC CUTLERY — Real sculpted concave disposable spoon + 4-tined fork
# ==============================================================================
def build_sculpted_spoon(name, mat):
    bm = bmesh.new()
    # Sleek, graceful disposable plastic spoon (0.168 m along Z, facing -X)
    nu = 36
    nv = 14
    thick = 0.0020
    front_grid = []
    back_grid = []

    for iu in range(nu + 1):
        u = iu / float(nu)
        z = -0.084 + u * 0.168
        if u < 0.64:
            t = u / 0.64
            tail_round = math.sin(min(1.0, u / 0.065) * math.pi * 0.5)
            half_w = (0.0058 - 0.0024 * (t ** 1.15)) * tail_round
            x_center = 0.0020 * math.sin(t * math.pi)
            cup_depth = 0.0
            rib_h = 0.0010 * math.sin(t * math.pi)
        else:
            bt = (u - 0.64) / 0.36
            half_w = 0.0034 * (1.0 - bt) + 0.0168 * (math.sin(bt * math.pi) ** 0.78)
            if bt > 0.96:
                half_w *= max(0.10, (1.0 - bt) / 0.04)
            x_center = -0.0024 * math.sin(bt * math.pi)
            cup_depth = 0.0072 * math.sin(bt * math.pi)
            rib_h = 0.0

        f_row = []
        b_row = []
        for iv in range(nv + 1):
            v = -1.0 + 2.0 * (iv / float(nv))
            y = v * half_w
            bowl_curve = cup_depth * (1.0 - v * v)
            rib_bump = rib_h * math.exp(-((v * 2.6) ** 2))
            x_front = x_center + bowl_curve - rib_bump
            x_back = x_front + thick * (0.75 + 0.25 * (1.0 - v * v))
            f_row.append(bm.verts.new((x_front, y, z)))
            b_row.append(bm.verts.new((x_back, y, z)))
        front_grid.append(f_row)
        back_grid.append(b_row)

    for iu in range(nu):
        for iv in range(nv):
            f1 = bm.faces.new((front_grid[iu][iv], front_grid[iu + 1][iv], front_grid[iu + 1][iv + 1], front_grid[iu][iv + 1]))
            f2 = bm.faces.new((back_grid[iu][iv + 1], back_grid[iu + 1][iv + 1], back_grid[iu + 1][iv], back_grid[iu][iv]))
            f1.smooth = True; f2.smooth = True
        s1 = bm.faces.new((back_grid[iu][0], front_grid[iu][0], front_grid[iu + 1][0], back_grid[iu + 1][0]))
        s2 = bm.faces.new((front_grid[iu][nv], back_grid[iu][nv], back_grid[iu + 1][nv], front_grid[iu + 1][nv]))
        s1.smooth = True; s2.smooth = True
    for iv in range(nv):
        bm.faces.new((back_grid[0][iv], front_grid[0][iv], front_grid[0][iv + 1], back_grid[0][iv + 1]))
        bm.faces.new((front_grid[nu][iv], back_grid[nu][iv], back_grid[nu][iv + 1], front_grid[nu][iv + 1]))

    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    mesh = bpy.data.meshes.new(name + "_Mesh")
    bm.to_mesh(mesh); bm.free()
    obj = bpy.data.objects.new(name, mesh)
    bpy.context.collection.objects.link(obj)
    obj.data.materials.append(mat)
    return obj


def build_sculpted_fork(name, mat):
    """Sleek 3-tine stylized fork with generous open air gaps so ToonCelInk's 4px outline never clogs between tines."""
    bm = bmesh.new()
    # Part A: Slim tapered handle + graceful rounded fork shoulder (Z = -0.084 .. +0.036)
    nu = 28
    nv = 12
    thick = 0.0020
    front_grid, back_grid = [], []
    for iu in range(nu + 1):
        u = iu / float(nu)
        z = -0.084 + u * 0.120
        if u < 0.72:
            t = u / 0.72
            tail_r = math.sin(min(1.0, u / 0.065) * math.pi * 0.5)
            half_w = (0.0056 - 0.0022 * (t ** 1.15)) * tail_r
            x_c = 0.0018 * math.sin(t * math.pi)
            cup = 0.0
            rib = 0.0010 * math.sin(t * math.pi)
        else:
            bt = (u - 0.72) / 0.28
            # Smooth bell-curve flare from slim neck (3.4mm) to graceful 14.5mm half-width cradle
            flare = math.sin(bt * math.pi * 0.5) ** 0.85
            half_w = 0.0034 + 0.0112 * flare
            x_c = 0.0036 * (bt ** 1.4)
            cup = 0.0028 * bt
            rib = 0.0

        f_row, b_row = [], []
        for iv in range(nv + 1):
            v = -1.0 + 2.0 * (iv / float(nv))
            y = v * half_w
            xf = x_c + cup * (1.0 - v * v) - rib * math.exp(-((v * 2.6) ** 2))
            xb = xf + thick
            f_row.append(bm.verts.new((xf, y, z)))
            b_row.append(bm.verts.new((xb, y, z)))
        front_grid.append(f_row)
        back_grid.append(b_row)

    for iu in range(nu):
        for iv in range(nv):
            f1 = bm.faces.new((front_grid[iu][iv], front_grid[iu + 1][iv], front_grid[iu + 1][iv + 1], front_grid[iu][iv + 1]))
            f2 = bm.faces.new((back_grid[iu][iv + 1], back_grid[iu + 1][iv + 1], back_grid[iu + 1][iv], back_grid[iu][iv]))
            f1.smooth = True; f2.smooth = True
        bm.faces.new((back_grid[iu][0], front_grid[iu][0], front_grid[iu + 1][0], back_grid[iu + 1][0])).smooth = True
        bm.faces.new((front_grid[iu][nv], back_grid[iu][nv], back_grid[iu + 1][nv], front_grid[iu + 1][nv])).smooth = True
    for iv in range(nv):
        bm.faces.new((back_grid[0][iv], front_grid[0][iv], front_grid[0][iv + 1], back_grid[0][iv + 1]))
        bm.faces.new((front_grid[nu][iv], back_grid[nu][iv], back_grid[nu][iv + 1], front_grid[nu][iv + 1]))

    # Part B: 3 crisp slender tapered tines with wide 8.5mm air gaps (zero ink-outline clogging at gameplay scale!)
    tine_ys = [-0.0118, 0.0, 0.0118]
    nt = 10
    for ty in tine_ys:
        t_rings = []
        v_norm = ty / 0.0146
        for it in range(nt + 1):
            s = it / float(nt)
            z = 0.034 + s * 0.049
            x_base = 0.0036 + 0.0028 * (1.0 - v_norm * v_norm) - 0.0078 * (s ** 1.6)
            # Slender tapering width: 2.0mm base -> 0.55mm rounded tip
            tw = 0.0020 * (1.0 - 0.72 * (s ** 1.25))
            th = 0.0018 * (1.0 - 0.52 * s)
            pts = [
                (x_base,           ty - tw, z),
                (x_base - th*0.18, ty,      z),
                (x_base,           ty + tw, z),
                (x_base + th,      ty + tw, z),
                (x_base + th*1.12, ty,      z),
                (x_base + th,      ty - tw, z),
            ]
            t_rings.append([bm.verts.new(p) for p in pts])
        for it in range(nt):
            r0, r1 = t_rings[it], t_rings[it + 1]
            for k in range(6):
                nk = (k + 1) % 6
                f = bm.faces.new((r0[k], r1[k], r1[nk], r0[nk]))
                f.smooth = True
        bm.faces.new(list(reversed(t_rings[0])))
        bm.faces.new(t_rings[-1])

    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    mesh = bpy.data.meshes.new(name + "_Mesh")
    bm.to_mesh(mesh); bm.free()
    obj = bpy.data.objects.new(name, mesh)
    bpy.context.collection.objects.link(obj)
    obj.data.materials.append(mat)
    return obj


def build_plastic_cutlery():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    m_ps = make_mat("Cutlery_PS")
    spoon = build_sculpted_spoon("Spoon_Body", m_ps)
    fork = build_sculpted_fork("Fork_Body", m_ps)

    # Face camera cleanly: turn both slightly toward -Y (-30 deg around Z) so both the full oval spoon bowl and all 3 fork tines face the camera squarely!
    spoon.rotation_euler = (math.radians(24.0), math.radians(-4.0), math.pi - math.radians(32.0))
    spoon.location = (0.006, 0.014, 0.0)

    fork.rotation_euler = (math.radians(-24.0), math.radians(4.0), math.pi - math.radians(22.0))
    fork.location = (-0.006, -0.014, 0.0)

    export_fbx("Item_plastic_cutlery.fbx")


if __name__ == "__main__":
    build_shampoo_bottle()
    build_drink_can()
    build_soy_sauce_bottle()
    build_plastic_cutlery()
