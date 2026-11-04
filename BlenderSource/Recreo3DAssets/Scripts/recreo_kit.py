"""recreo_kit.py - helpers for building Recreo waste-item assets in Blender 4.4.

Used by Claude through the Blender MCP so every item is built, lit, rendered,
exported and logged the same way. Load it at the top of each script with:

    import importlib.util
    spec = importlib.util.spec_from_file_location(
        "recreo_kit", r"D:\\Blender Asset\\Recreo\\Scripts\\recreo_kit.py")
    kit = importlib.util.module_from_spec(spec); spec.loader.exec_module(kit)

Typical item script:
    coll, root = kit.begin("office_paper")          # clears and isolates the item
    ... build parts with kit.part(...)
    kit.frame("office_paper")                       # then look through the camera
    kit.finish("office_paper", detail_md, note, textures=[...])
        # render PNG, export FBX, show all, save .blend, update the log
"""
import bpy, bmesh, math, os, re, datetime
import numpy as np
from mathutils import Vector

BASE = r"D:\Blender Asset\Recreo"
SCENE_NAME = "Recreo_Items"
LOG_PATH = os.path.join(BASE, "BLENDER_ASSET_LOG.md")
BLEND_PATH = os.path.join(BASE, "recreo_items.blend")
TEX_DIR = os.path.join(BASE, "Textures")
RENDER_DIR = os.path.join(BASE, "Renders")
FBX_DIR = os.path.join(BASE, "FBX")
VIEW_DIR = Vector((0.35, -1.0, 0.45)).normalized()
GRID = 0.8          # spacing of the item grid in the scene (metres)
COLS = 6            # items per row (level order)

# (number, id, English name, bin) - from DEVELOPMENT_LOG.md section A7 (six items swapped 2026-10-24, D42)
ITEMS = [
    (1, "office_paper", "Office paper", "Paper"),
    (2, "envelope", "Envelope", "Paper"),
    (3, "newspaper", "Newspaper", "Paper"),
    (4, "drink_can", "Drink can", "Plastic & Metal"),
    (5, "plastic_water_bottle", "Plastic water bottle", "Plastic & Metal"),
    (6, "yoghurt_cup", "Yoghurt cup", "Plastic & Metal"),
    (7, "cereal_box", "Cereal box", "Paper"),
    (8, "egg_tray", "Egg tray", "Paper"),
    (9, "plastic_milk_bottle", "Plastic milk bottle", "Plastic & Metal"),
    (10, "cardboard_box", "Cardboard box", "Paper"),
    (11, "sardine_tin", "Sardine tin", "Plastic & Metal"),
    (12, "biscuit_tin", "Biscuit tin", "Plastic & Metal"),
    (13, "detergent_bottle", "Detergent bottle", "Plastic & Metal"),
    (14, "aluminium_tray", "Aluminium food tray (clean)", "Plastic & Metal"),
    (15, "jam_jar", "Jam jar", "Glass"),
    (16, "soy_sauce_bottle", "Soy sauce bottle", "Glass"),
    (17, "coffee_jar", "Coffee jar (glass)", "Glass"),
    (18, "vinegar_bottle", "Vinegar bottle", "Glass"),
    (19, "magazine", "Magazine", "Paper"),
    (20, "paper_bag", "Paper bag", "Paper"),
    (21, "toilet_roll_tube", "Toilet roll tube", "Paper"),
    (22, "plastic_food_container", "Plastic food container (rinsed)", "Plastic & Metal"),
    (23, "fruit_tray", "Clear plastic fruit tray", "Plastic & Metal"),
    (24, "shampoo_bottle", "Shampoo bottle", "Plastic & Metal"),
    (25, "glass_bottle", "Glass bottle", "Glass"),
    (26, "glass_juice_bottle", "Glass juice bottle", "Glass"),
    (27, "banana_peel", "Banana peel", "General Waste"),
    (28, "leftover_rice", "Leftover rice", "General Waste"),
    (29, "used_tissue", "Used tissue", "General Waste"),
    (30, "greasy_pizza_box", "Greasy pizza box", "General Waste"),
    (31, "used_paper_towel", "Used paper towel", "General Waste"),
    (32, "paper_coffee_cup", "Paper coffee cup", "General Waste"),
    (33, "dirty_food_container", "Dirty food container", "General Waste"),
    (34, "disposable_diaper", "Disposable diaper", "General Waste"),
    (35, "styrofoam_box", "Styrofoam food box", "General Waste"),
    (36, "plastic_cutlery", "Disposable plastic spoon and fork", "General Waste"),
]

_CUR = {"coll": None, "root": None, "id": None}


# ------------------------------------------------------------------ basics
def info(item_id):
    for n, i, name, b in ITEMS:
        if i == item_id:
            return n, name, b
    raise KeyError(item_id)


def camel(item_id):
    return "".join(p.capitalize() for p in item_id.split("_"))


def scn():
    return bpy.data.scenes[SCENE_NAME]


def hex_lin(h, a=1.0):
    h = h.lstrip('#'); out = []
    for i in (0, 2, 4):
        c = int(h[i:i + 2], 16) / 255
        out.append(c / 12.92 if c <= 0.04045 else ((c + 0.055) / 1.055) ** 2.4)
    return (*out, a)


def hex_rgba(h, a=1.0):
    h = h.lstrip('#')
    return np.array([int(h[i:i + 2], 16) / 255 for i in (0, 2, 4)] + [a], dtype=np.float32)


# ------------------------------------------------------------------ materials
def _bsdf(m):
    m.use_nodes = True
    return m.node_tree.nodes.get("Principled BSDF")


def _unlink(m, socket):
    for l in list(m.node_tree.links):
        if l.to_socket == socket:
            m.node_tree.links.remove(l)


def mat(name, hexc, metal=0.0, rough=0.5, coat=0.0, spec=0.5):
    """Plain colour material (get-or-create, values refreshed)."""
    m = bpy.data.materials.get(name) or bpy.data.materials.new(name)
    b = _bsdf(m)
    for n in list(m.node_tree.nodes):
        if n.type in ('TEX_IMAGE', 'UVMAP', 'LAYER_WEIGHT', 'MAP_RANGE'):
            m.node_tree.nodes.remove(n)
    b.inputs["Base Color"].default_value = hex_lin(hexc)
    b.inputs["Alpha"].default_value = 1.0
    b.inputs["Metallic"].default_value = metal
    b.inputs["Roughness"].default_value = rough
    b.inputs["Coat Weight"].default_value = coat
    b.inputs["Coat Roughness"].default_value = 0.1
    b.inputs["Specular IOR Level"].default_value = spec
    try:
        m.surface_render_method = 'DITHERED'
    except Exception:
        pass
    m.diffuse_color = hex_lin(hexc)
    return m


def img_mat(name, image, metal=0.0, rough=0.5, coat=0.0, spec=0.5, uv="UVMap", alpha_from_image=False):
    """Material whose base colour is an image texture on the given UV map."""
    m = bpy.data.materials.get(name) or bpy.data.materials.new(name)
    b = _bsdf(m); nt = m.node_tree
    for n in list(nt.nodes):
        if n.type in ('TEX_IMAGE', 'UVMAP', 'LAYER_WEIGHT', 'MAP_RANGE'):
            nt.nodes.remove(n)
    tex = nt.nodes.new("ShaderNodeTexImage"); tex.image = image; tex.location = (-400, 200)
    uvn = nt.nodes.new("ShaderNodeUVMap"); uvn.uv_map = uv; uvn.location = (-650, 200)
    nt.links.new(uvn.outputs["UV"], tex.inputs["Vector"])
    nt.links.new(tex.outputs["Color"], b.inputs["Base Color"])
    if alpha_from_image:
        nt.links.new(tex.outputs["Alpha"], b.inputs["Alpha"])
        try:
            m.surface_render_method = 'BLENDED'
        except Exception:
            pass
    else:
        _unlink(m, b.inputs["Alpha"]); b.inputs["Alpha"].default_value = 1.0
        try:
            m.surface_render_method = 'DITHERED'
        except Exception:
            pass
    b.inputs["Metallic"].default_value = metal
    b.inputs["Roughness"].default_value = rough
    b.inputs["Coat Weight"].default_value = coat
    b.inputs["Coat Roughness"].default_value = 0.1
    b.inputs["Specular IOR Level"].default_value = spec
    m.diffuse_color = (0.8, 0.8, 0.8, 1.0)
    return m


def clear_mat(name, hexc, alpha=0.15, edge=0.8, rough=0.04, blend=0.3):
    """See-through plastic or glass: alpha rises towards the silhouette (render only;
    in Unity it needs a transparent material set up by hand)."""
    m = bpy.data.materials.get(name) or bpy.data.materials.new(name)
    b = _bsdf(m); nt = m.node_tree
    for n in list(nt.nodes):
        if n.type in ('TEX_IMAGE', 'UVMAP', 'LAYER_WEIGHT', 'MAP_RANGE'):
            nt.nodes.remove(n)
    b.inputs["Base Color"].default_value = hex_lin(hexc)
    b.inputs["Metallic"].default_value = 0.0
    b.inputs["Roughness"].default_value = rough
    b.inputs["Specular IOR Level"].default_value = 0.9
    b.inputs["Coat Weight"].default_value = 0.4
    b.inputs["Coat Roughness"].default_value = 0.03
    lw = nt.nodes.new("ShaderNodeLayerWeight"); lw.inputs["Blend"].default_value = blend; lw.location = (-500, -200)
    mr = nt.nodes.new("ShaderNodeMapRange"); mr.location = (-300, -200)
    mr.inputs[3].default_value = alpha; mr.inputs[4].default_value = edge
    nt.links.new(lw.outputs["Facing"], mr.inputs[0])
    nt.links.new(mr.outputs[0], b.inputs["Alpha"])
    try:
        m.surface_render_method = 'BLENDED'
    except Exception:
        m.blend_method = 'BLEND'
    m.use_backface_culling = False
    try:
        m.use_transparency_overlap = True
    except Exception:
        pass
    m.diffuse_color = hex_lin(hexc, min(1.0, alpha + 0.25))
    return m


# ------------------------------------------------------------------ textures
def save_image(name, arr):
    """arr: H x W x 4 float sRGB, row 0 = bottom. Saved to Textures/<name>.png."""
    os.makedirs(TEX_DIR, exist_ok=True)
    H, W = arr.shape[:2]
    im = bpy.data.images.get(name)
    if im is not None and (im.size[0] != W or im.size[1] != H):
        bpy.data.images.remove(im); im = None
    if im is None:
        im = bpy.data.images.new(name, W, H, alpha=True)
    im.pixels.foreach_set(np.clip(arr, 0, 1).astype(np.float32).ravel())
    path = os.path.join(TEX_DIR, name + ".png")
    im.filepath_raw = path; im.file_format = 'PNG'
    im.save(); im.reload()
    im.colorspace_settings.name = 'sRGB'
    return im


class Canvas:
    """Tiny numpy painter. Coordinates are in millimetres on the printed surface:
    x left->right (0..phys_w), y bottom->top (0..phys_h). wrap=True for labels that
    go all the way round a cylinder."""

    def __init__(self, W, H, phys_w, phys_h, bg="#ffffff", wrap=False):
        self.W, self.H, self.pw, self.ph, self.wrap = W, H, phys_w, phys_h, wrap
        x = (np.arange(W) + 0.5) / W * phys_w
        y = (np.arange(H) + 0.5) / H * phys_h
        self.X, self.Y = np.meshgrid(x, y)
        self.px = max(phys_w / W, phys_h / H)
        self.a = np.empty((H, W, 4), np.float32); self.a[:] = hex_rgba(bg)

    def paint(self, cov, color, alpha=1.0):
        c = hex_rgba(color) if isinstance(color, str) else np.asarray(color, np.float32)
        k = (np.clip(cov, 0, 1) * alpha)[..., None]
        self.a[..., :3] = self.a[..., :3] * (1 - k) + c[:3] * k

    def _dx(self, cx):
        d = self.X - cx
        if self.wrap:
            d = (d + self.pw / 2) % self.pw - self.pw / 2
        return d

    def _cov(self, sdf):
        return np.clip(0.5 - sdf / self.px, 0, 1)

    def fill(self, color):
        self.a[..., :3] = hex_rgba(color)[:3]

    def circle(self, cx, cy, r, color, alpha=1.0):
        self.paint(self._cov(np.hypot(self._dx(cx), self.Y - cy) - r), color, alpha)

    def ring(self, cx, cy, r, w, color, alpha=1.0):
        self.paint(self._cov(np.abs(np.hypot(self._dx(cx), self.Y - cy) - r) - w / 2), color, alpha)

    def ellipse(self, cx, cy, rx, ry, color, alpha=1.0, angle=0.0):
        dx = self._dx(cx); dy = self.Y - cy
        if angle:
            ca, sa = math.cos(angle), math.sin(angle)
            dx, dy = dx * ca + dy * sa, -dx * sa + dy * ca
        k = np.hypot(dx / rx, dy / ry)
        self.paint(self._cov((k - 1) * min(rx, ry)), color, alpha)

    def rect(self, x0, y0, x1, y1, color, r=0.0, alpha=1.0):
        cx, cy = (x0 + x1) / 2, (y0 + y1) / 2
        hw, hh = abs(x1 - x0) / 2, abs(y1 - y0) / 2
        r = min(r, hw, hh)
        qx = np.abs(self._dx(cx)) - hw + r; qy = np.abs(self.Y - cy) - hh + r
        d = np.hypot(np.maximum(qx, 0), np.maximum(qy, 0)) + np.minimum(np.maximum(qx, qy), 0) - r
        self.paint(self._cov(d), color, alpha)

    def band(self, y0, y1, color, amp=0.0, waves=0.0, phase=0.0, alpha=1.0):
        off = amp * np.sin(2 * math.pi * waves * self.X / self.pw + phase) if amp else 0.0
        y = self.Y - off
        self.paint(self._cov(np.maximum(y0 - y, y - y1)), color, alpha)

    def vband(self, x0, x1, color, alpha=1.0, y0=None, y1=None):
        """Vertical stripe; full height unless y0/y1 are given."""
        d = np.maximum(x0 - self.X, self.X - x1)
        if y0 is not None:
            d = np.maximum(d, np.maximum(y0 - self.Y, self.Y - y1))
        self.paint(self._cov(d), color, alpha)

    def barcode(self, x0, y0, x1, y1, color="#22272e", seed=1):
        """A generic barcode block (stripes limited to the box)."""
        rng = np.random.default_rng(seed); x = x0
        while x < x1:
            w = rng.choice([0.35, 0.35, 0.7, 1.05]) * (x1 - x0) / 30
            if x + w > x1:
                break
            self.vband(x, x + w, color, y0=y0, y1=y1)
            x += w + rng.choice([0.35, 0.7]) * (x1 - x0) / 30

    def poly(self, pts, color, alpha=1.0):
        inside = np.zeros(self.X.shape, bool); n = len(pts)
        for i in range(n):
            x0, y0 = pts[i]; x1, y1 = pts[(i + 1) % n]
            if y0 == y1:
                continue
            cond = ((y0 > self.Y) != (y1 > self.Y)) & (self.X < (x1 - x0) * (self.Y - y0) / (y1 - y0) + x0)
            inside ^= cond
        self.paint(inside.astype(np.float32), color, alpha)

    def line(self, x0, y0, x1, y1, w, color, alpha=1.0):
        px, py = self._dx(x0), self.Y - y0
        dx, dy = x1 - x0, y1 - y0
        L2 = dx * dx + dy * dy or 1e-9
        t = np.clip((px * dx + py * dy) / L2, 0, 1)
        d = np.hypot(px - t * dx, py - t * dy) - w / 2
        self.paint(self._cov(d), color, alpha)

    def lines(self, x0, y0, x1, y1, rows, color, thick=0.5, seed=1, min_len=0.5, alpha=1.0):
        """Rows of rounded bars that read as printed text."""
        rng = np.random.default_rng(seed); step = (y1 - y0) / rows
        for k in range(rows):
            cy = y1 - step * (k + 0.5)
            L = (x1 - x0) * (1.0 if k < rows - 1 and rng.random() < 0.55 else rng.uniform(min_len, 1.0))
            h = step * thick
            self.rect(x0, cy - h / 2, x0 + L, cy + h / 2, color, r=h / 2, alpha=alpha)

    def spots(self, n, rmin, rmax, color, x0=0.0, y0=0.0, x1=None, y1=None, seed=3, alpha=1.0, squash=1.0):
        rng = np.random.default_rng(seed)
        x1 = self.pw if x1 is None else x1; y1 = self.ph if y1 is None else y1
        for _ in range(n):
            r = rng.uniform(rmin, rmax)
            self.ellipse(rng.uniform(x0, x1), rng.uniform(y0, y1), r, r * squash, color,
                         alpha=alpha, angle=rng.uniform(0, math.pi))

    def grain(self, amount=0.025, seed=0):
        rng = np.random.default_rng(seed)
        self.a[..., :3] += rng.normal(0, amount, (self.H, self.W)).astype(np.float32)[..., None]

    def save(self, name):
        return save_image(name, self.a)


# ------------------------------------------------------------------ geometry
def revolve(profile, segs=48):
    """Spin a list of (radius, z) points round the Z axis."""
    bm = bmesh.new()
    vs = [bm.verts.new((r, 0.0, z)) for r, z in profile]
    es = [bm.edges.new((vs[i], vs[i + 1])) for i in range(len(vs) - 1)]
    bmesh.ops.spin(bm, geom=vs + es, cent=(0, 0, 0), axis=(0, 0, 1),
                   angle=2 * math.pi, steps=segs, use_duplicate=False)
    bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=1e-7)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    return bm


def rbox(sx, sy, sz, bevel=0.0, segs=2, z0=0.0, cx=0.0, cy=0.0):
    """Box sitting on z0, optionally with bevelled edges."""
    bm = bmesh.new(); bmesh.ops.create_cube(bm, size=1.0)
    for v in bm.verts:
        v.co.x = v.co.x * sx + cx; v.co.y = v.co.y * sy + cy; v.co.z = v.co.z * sz + sz / 2 + z0
    if bevel > 0:
        bmesh.ops.bevel(bm, geom=list(bm.edges), offset=bevel, segments=segs, affect='EDGES', profile=0.5)
    return bm


def taper_box(bx, by, tx, ty, h, z0=0.0, open_top=False):
    """Box whose bottom is bx*by and top tx*ty (for trays, cups, cartons)."""
    bm = bmesh.new()
    b = [bm.verts.new((sx * bx / 2, sy * by / 2, z0)) for sx, sy in ((-1, -1), (1, -1), (1, 1), (-1, 1))]
    t = [bm.verts.new((sx * tx / 2, sy * ty / 2, z0 + h)) for sx, sy in ((-1, -1), (1, -1), (1, 1), (-1, 1))]
    bm.faces.new(b[::-1])
    for i in range(4):
        j = (i + 1) % 4; bm.faces.new((b[i], b[j], t[j], t[i]))
    if not open_top:
        bm.faces.new(t)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    return bm


def tube(points, radius, segs=12, cap=True):
    """Sweep a circle along a polyline (handles, rims, straws)."""
    bm = bmesh.new(); P = [Vector(p) for p in points]; rings = []
    rads = radius if isinstance(radius, (list, tuple)) else [radius] * len(P)
    for i, p in enumerate(P):
        t = (P[min(i + 1, len(P) - 1)] - P[max(i - 1, 0)]).normalized()
        a = Vector((0, 0, 1)) if abs(t.z) < 0.9 else Vector((1, 0, 0))
        n = t.cross(a).normalized(); bb = t.cross(n)
        rings.append([bm.verts.new(p + (n * math.cos(2 * math.pi * k / segs) + bb * math.sin(2 * math.pi * k / segs)) * rads[i])
                      for k in range(segs)])
    for i in range(len(rings) - 1):
        for k in range(segs):
            j = (k + 1) % segs
            bm.faces.new((rings[i][k], rings[i][j], rings[i + 1][j], rings[i + 1][k]))
    if cap:
        bm.faces.new(rings[0][::-1]); bm.faces.new(rings[-1])
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    return bm


def grid(nx, ny, sx, sy, fn=None):
    """Subdivided sheet with UVs (u, v in 0..1). fn(u, v, x, y) -> (x, y, z)."""
    bm = bmesh.new(); vs = {}
    for j in range(ny + 1):
        for i in range(nx + 1):
            u, v = i / nx, j / ny; x, y = (u - 0.5) * sx, (v - 0.5) * sy
            vs[(i, j)] = bm.verts.new(fn(u, v, x, y) if fn else (x, y, 0.0))
    uvl = bm.loops.layers.uv.new("UVMap")
    for j in range(ny):
        for i in range(nx):
            f = bm.faces.new((vs[(i, j)], vs[(i + 1, j)], vs[(i + 1, j + 1)], vs[(i, j + 1)]))
            for l, (a, b) in zip(f.loops, ((i, j), (i + 1, j), (i + 1, j + 1), (i, j + 1))):
                l[uvl].uv = (a / nx, b / ny)
    return bm


def polygon_prism(pts, z0, z1):
    """Extrude a 2D outline (list of (x, y), counter-clockwise) between z0 and z1."""
    bm = bmesh.new()
    lo = [bm.verts.new((x, y, z0)) for x, y in pts]
    hi = [bm.verts.new((x, y, z1)) for x, y in pts]
    bm.faces.new(lo[::-1]); bm.faces.new(hi)
    n = len(pts)
    for i in range(n):
        j = (i + 1) % n; bm.faces.new((lo[i], lo[j], hi[j], hi[i]))
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    return bm


def cyl_uv(me, z0=None, z1=None, name="UVMap"):
    """u = angle round Z / 2pi, v = height between z0 and z1."""
    zs = [v.co.z for v in me.vertices]
    z0 = min(zs) if z0 is None else z0; z1 = max(zs) if z1 is None else z1
    uv = me.uv_layers.get(name) or me.uv_layers.new(name=name)
    for poly in me.polygons:
        us, rs = [], []
        for li in poly.loop_indices:
            co = me.vertices[me.loops[li].vertex_index].co
            th = math.atan2(co.y, co.x)
            if th < 0:
                th += 2 * math.pi
            us.append(th / (2 * math.pi)); rs.append(math.hypot(co.x, co.y))
        valid = [u for u, r in zip(us, rs) if r > 1e-7]
        if valid and max(valid) - min(valid) > 0.5:
            us = [u + 1.0 if (u < 0.5 and r > 1e-7) else u for u, r in zip(us, rs)]
            valid = [u for u, r in zip(us, rs) if r > 1e-7]
        mean_u = sum(valid) / len(valid) if valid else 0.0
        for li, u, r in zip(poly.loop_indices, us, rs):
            z = me.vertices[me.loops[li].vertex_index].co.z
            uv.data[li].uv = ((u if r > 1e-7 else mean_u), (z - z0) / (z1 - z0))
    return uv


def planar_uv(me, axis_u='x', axis_v='z', lo=None, hi=None, flip_u=False, flip_v=False,
              name="UVMap", mat_index=None):
    """Project onto two axes, normalised to lo..hi (defaults: mesh bounds)."""
    ia = {'x': 0, 'y': 1, 'z': 2}; iu, iv = ia[axis_u], ia[axis_v]
    cos = [v.co for v in me.vertices]
    lo = lo or (min(c[iu] for c in cos), min(c[iv] for c in cos))
    hi = hi or (max(c[iu] for c in cos), max(c[iv] for c in cos))
    uv = me.uv_layers.get(name) or me.uv_layers.new(name=name)
    for poly in me.polygons:
        if mat_index is not None and poly.material_index != mat_index:
            continue
        for li in poly.loop_indices:
            c = me.vertices[me.loops[li].vertex_index].co
            u = (c[iu] - lo[0]) / (hi[0] - lo[0]); v = (c[iv] - lo[1]) / (hi[1] - lo[1])
            uv.data[li].uv = (1 - u if flip_u else u, 1 - v if flip_v else v)
    return uv


def set_mat_by(bm, fn):
    """fn(face) -> material index."""
    for f in bm.faces:
        f.material_index = fn(f)


# ------------------------------------------------------------------ item lifecycle
def item_collections():
    return [c for c in scn().collection.children if c.name.startswith("Item_")]


def isolate(item_id):
    cname = "Item_" + camel(item_id)
    for c in item_collections():
        on = (c.name == cname)
        c.hide_render = not on; c.hide_viewport = not on


def show_all():
    for c in item_collections():
        c.hide_render = False; c.hide_viewport = False


def begin(item_id, rebuild=True):
    """Create (or clear) the item's collection and root empty, place it on the grid, isolate it."""
    s = scn(); n, name, b = info(item_id)
    assert bpy.context.window.scene == s, "switch the window to the Recreo_Items scene first"
    cname = "Item_" + camel(item_id)
    coll = bpy.data.collections.get(cname)
    if coll is None:
        coll = bpy.data.collections.new(cname); s.collection.children.link(coll)
    elif rebuild:
        for ob in list(coll.objects):
            data = ob.data
            bpy.data.objects.remove(ob, do_unlink=True)
            if isinstance(data, bpy.types.Mesh) and data.users == 0:
                bpy.data.meshes.remove(data)
    root = bpy.data.objects.get("Item_" + item_id)
    if root is None or root.name not in coll.objects:
        root = bpy.data.objects.new("Item_" + item_id, None)
        root.empty_display_type = 'PLAIN_AXES'; root.empty_display_size = 0.05
        coll.objects.link(root)
    col = (n - 1) % COLS; row = (n - 1) // COLS
    root.location = (col * GRID, row * GRID, 0.0)
    _CUR.update(coll=coll, root=root, id=item_id)
    isolate(item_id)
    return coll, root


def use(item_id):
    return begin(item_id, rebuild=False)


def part(name, bm, mats, smooth=True, sharp=35, loc=(0, 0, 0), rot=(0, 0, 0), scale=(1, 1, 1)):
    """Turn a bmesh into an object parented to the current item's root (local coordinates)."""
    me = bpy.data.meshes.new(name)
    bm.normal_update(); bm.to_mesh(me); bm.free()
    for m in mats:
        me.materials.append(m)
    for p in me.polygons:
        p.use_smooth = smooth
    if smooth and sharp:
        me.set_sharp_from_angle(angle=math.radians(sharp))
    ob = bpy.data.objects.new(name, me)
    _CUR["coll"].objects.link(ob); ob.parent = _CUR["root"]
    ob.location = loc; ob.rotation_euler = rot; ob.scale = scale
    return ob


def mod_bevel(ob, w, segs=2, angle=30):
    m = ob.modifiers.new("Bevel", 'BEVEL'); m.width = w; m.segments = segs
    m.limit_method = 'ANGLE'; m.angle_limit = math.radians(angle); return m


def mod_solidify(ob, t, offset=0.0):
    m = ob.modifiers.new("Solidify", 'SOLIDIFY'); m.thickness = t; m.offset = offset
    m.use_even_offset = True; return m


def mod_subsurf(ob, levels=1):
    m = ob.modifiers.new("Subdivision", 'SUBSURF'); m.levels = levels; m.render_levels = levels; return m


# ------------------------------------------------------------------ framing, render, export
def bbox_world(coll):
    dg = bpy.context.evaluated_depsgraph_get(); pts = []
    for ob in coll.all_objects:
        if ob.type != 'MESH':
            continue
        ev = ob.evaluated_get(dg)
        pts += [ev.matrix_world @ Vector(c) for c in ev.bound_box]
    lo = Vector((min(p.x for p in pts), min(p.y for p in pts), min(p.z for p in pts)))
    hi = Vector((max(p.x for p in pts), max(p.y for p in pts), max(p.z for p in pts)))
    return lo, hi, pts


def frame(item_id, fill=0.8):
    """Aim the shared orthographic camera and the three area lights at the item."""
    s = scn(); coll = bpy.data.collections["Item_" + camel(item_id)]
    bpy.context.view_layer.update()
    lo, hi, pts = bbox_world(coll); c = (lo + hi) / 2; diag = (hi - lo).length
    cam = bpy.data.objects["Item_Camera"]
    dist = max(1.0, diag * 4)
    cam.location = c + VIEW_DIR * dist
    cam.rotation_euler = (-VIEW_DIR).to_track_quat('-Z', 'Y').to_euler()
    R = cam.rotation_euler.to_matrix(); right, up = R.col[0], R.col[1]
    xs = [(p - c).dot(right) for p in pts]; ys = [(p - c).dot(up) for p in pts]
    cam.location += right * ((max(xs) + min(xs)) / 2) + up * ((max(ys) + min(ys)) / 2)
    cam.data.ortho_scale = max(max(xs) - min(xs), max(ys) - min(ys)) / fill
    cam.data.clip_start = 0.01; cam.data.clip_end = dist * 3
    s.camera = cam
    L = max(0.6, diag * 2.5); k = (L / 0.6) ** 2
    s.world.node_tree.nodes["Background"].inputs["Strength"].default_value = 0.45
    s.view_settings.exposure = 0.0
    for nm, e, size, d in (("Key_Light", 6.3, 0.35, (-0.8, -1, 1)),
                           ("Fill_Light", 2.5, 0.45, (1, -0.8, 0.3)),
                           ("Rim_Light", 6.0, 0.25, (0.6, 1, 0.8))):
        lo_ = bpy.data.objects[nm]
        lo_.location = c + Vector(d).normalized() * L
        lo_.rotation_euler = (c - lo_.location).to_track_quat('-Z', 'Y').to_euler()
        lo_.data.energy = e * k; lo_.data.size = size * L / 0.6
    return round(cam.data.ortho_scale, 4)


def stats(item_id):
    coll = bpy.data.collections["Item_" + camel(item_id)]
    lo, hi, _ = bbox_world(coll); d = hi - lo
    dg = bpy.context.evaluated_depsgraph_get(); faces = 0
    for ob in coll.all_objects:
        if ob.type == 'MESH':
            faces += len(ob.evaluated_get(dg).data.polygons)
    return (round(d.x * 1000), round(d.y * 1000), round(d.z * 1000)), faces


def render(item_id):
    isolate(item_id); o = frame(item_id); s = scn()
    os.makedirs(RENDER_DIR, exist_ok=True)
    path = os.path.join(RENDER_DIR, "Item_%s.png" % item_id)
    s.render.filepath = path
    bpy.ops.render.render(write_still=True, scene=s.name)
    return path, o


def export_fbx(item_id):
    coll = bpy.data.collections["Item_" + camel(item_id)]
    root = bpy.data.objects["Item_" + item_id]
    old = root.location.copy(); root.location = (0, 0, 0)
    bpy.context.view_layer.update()
    for ob in scn().objects:
        try:
            ob.select_set(False)
        except RuntimeError:
            pass
    for ob in coll.all_objects:
        ob.select_set(True)
    bpy.context.view_layer.objects.active = root
    os.makedirs(FBX_DIR, exist_ok=True)
    path = os.path.join(FBX_DIR, "Item_%s.fbx" % item_id)
    bpy.ops.export_scene.fbx(
        filepath=path, use_selection=True, object_types={'EMPTY', 'MESH'},
        apply_unit_scale=True, apply_scale_options='FBX_SCALE_UNITS', bake_space_transform=True,
        axis_forward='-Z', axis_up='Y', use_mesh_modifiers=True, mesh_smooth_type='FACE',
        path_mode='COPY', embed_textures=True, add_leaf_bones=False)
    for ob in coll.all_objects:
        ob.select_set(False)
    root.location = old
    return path


def save_blend():
    bpy.data.libraries.write(BLEND_PATH, {scn()}, path_remap='RELATIVE_ALL', fake_user=True, compress=True)
    return BLEND_PATH


def update_log(item_id, detail_md, note, textures=()):
    """Mark the item done in the tracker, write/replace its detail block, add a session line."""
    n, name, b = info(item_id)
    with open(LOG_PATH, encoding='utf-8') as f:
        t = f.read()
    files = ["`Renders/Item_%s.png`" % item_id, "`FBX/Item_%s.fbx`" % item_id] + \
            ["`Textures/%s.png`" % x for x in textures]
    row = "| %d | `%s` | %s | %s | ✅ | %s | %s |" % (n, item_id, name, b, ", ".join(files), note)
    t, cnt = re.subn(r"^\| %d \| `%s` \|.*$" % (n, re.escape(item_id)), lambda m: row, t, flags=re.M)
    if cnt == 0:
        raise RuntimeError("tracker row not found for " + item_id)
    start, end = "<!-- ITEM:%s -->" % item_id, "<!-- /ITEM:%s -->" % item_id
    block = "%s\n%s\n%s" % (start, detail_md.strip(), end)
    if start in t:
        t = re.sub(re.escape(start) + r".*?" + re.escape(end), lambda m: block, t, flags=re.S)
    else:
        t = t.replace("<!-- ITEM-DETAILS:END -->", block + "\n\n<!-- ITEM-DETAILS:END -->")
    now = datetime.datetime.now().strftime("%Y-%m-%d %H:%M")
    t = t.replace("<!-- SESSION-LOG:END -->", "- %s: ✅ #%d %s. %s\n<!-- SESSION-LOG:END -->" % (now, n, name, note))
    done = len(re.findall(r"^\| \d+ \| `[a-z_]+` \|[^|\n]*\|[^|\n]*\| ✅ \|", t, flags=re.M))
    t = re.sub(r"\*\*Items done:\*\* \d+ / 36", "**Items done:** %d / 36" % done, t)
    t = re.sub(r"\*\*Last updated:\*\* [^\n]*", "**Last updated:** %s" % now, t)
    tmp = LOG_PATH + ".tmp"
    with open(tmp, 'w', encoding='utf-8', newline='\n') as f:
        f.write(t)
    os.replace(tmp, LOG_PATH)
    return done


def finish(item_id, detail_md, note, textures=()):
    """Render, export, save and log one finished item."""
    png, o = render(item_id)
    fbx = export_fbx(item_id)
    (w, d, h), faces = stats(item_id)
    detail = detail_md.strip() + "\n- **Bounding box:** %d × %d × %d mm · **Faces (with modifiers):** %d · **Camera ortho scale:** %s" % (w, d, h, faces, o)
    show_all()
    save_blend()
    done = update_log(item_id, detail, note, textures)
    return {"png": png, "fbx": fbx, "ortho": o, "size_mm": (w, d, h), "faces": faces, "done": done}
