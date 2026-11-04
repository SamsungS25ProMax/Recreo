
"""Helpers added 2026-10-24 for the six replacement items (D42)."""
import bmesh, math
from mathutils import Vector

def rr_ring(hx, hy, r, n=12):
    """Rounded-rectangle outline (counter-clockwise), n points per corner."""
    r = min(r, hx, hy); pts = []
    for cx, cy, a0 in ((hx - r, -hy + r, -90), (hx - r, hy - r, 0), (-hx + r, hy - r, 90), (-hx + r, -hy + r, 180)):
        for k in range(n):
            a = math.radians(a0 + 90 * k / (n - 1))
            pts.append((cx + r * math.cos(a), cy + r * math.sin(a)))
    return pts

def loft(sections, n=12, cap_bottom=True, cap_top=True, shift=None):
    """sections: list of (z, hx, hy, r) or (z, hx, hy, r, ox, oy). Bridges rounded-rect rings."""
    bm = bmesh.new(); rings = []
    for s in sections:
        z, hx, hy, r = s[:4]; ox, oy = (s[4], s[5]) if len(s) > 4 else (0.0, 0.0)
        rings.append([bm.verts.new((x + ox, y + oy, z)) for x, y in rr_ring(hx, hy, r, n)])
    m = len(rings[0])
    for a, b in zip(rings, rings[1:]):
        for i in range(m):
            j = (i + 1) % m; bm.faces.new((a[i], a[j], b[j], b[i]))
    if cap_bottom: bm.faces.new(rings[0][::-1])
    if cap_top: bm.faces.new(rings[-1])
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    return bm

def noise_displace(bm, amp, scale, seed=0, axis_scale=(1, 1, 1)):
    from mathutils import noise
    off = Vector((seed * 3.1, seed * 7.7, seed * 1.3))
    for v in bm.verts:
        p = Vector((v.co.x * axis_scale[0], v.co.y * axis_scale[1], v.co.z * axis_scale[2])) * scale + off
        v.co += v.normal * amp * noise.noise(p)
