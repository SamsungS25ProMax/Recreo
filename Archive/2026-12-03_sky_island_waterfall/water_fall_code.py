# The stream and waterfall part of build_sky_island.py water(), as removed on 3 Dec 2026 (it went after the pond's mesh).
# It used outn, edge, side, ph.moss_rock and the masked() helper's pattern; the rock ring above it skipped d.dot(outn) > 0.88.
    # the ring of mossy rocks (Poly Haven's Rock Moss Set 01), leaving a gap where the stream leaves
    rnd = random.Random(9)
    for k in range(15):
        a = k / 15 * math.tau + rnd.uniform(-0.08, 0.08)
        d = Vector((math.cos(a), math.sin(a), 0))
        if d.dot(outn) > 0.88:
            continue
        p = pond_c + d * (POND_R * rnd.uniform(0.98, 1.08))
        parts.append(ph.moss_rock('Pond_Stone%d' % k, (p.x, p.y, ph.ground_z(p.x, p.y)), rnd.uniform(0.26, 0.42),
                                  seed=40 + k, sink=0.35, flat=0.75))
    # the stream from the pond's rim to the edge, then the fall
    start = pond_c + outn * (POND_R * 0.9)
    across = (0.0, 0.2, 0.5, 0.8, 1.0)
    segs = 10
    rows = []
    for i in range(segs + 1):
        q = start.lerp(edge, i / segs)
        rows.append((q, 0.0, 0.5, False))
    fsegs = 28
    for i in range(1, fsegs + 1):
        s = i / fsegs
        q = edge + outn * (0.26 + 1.15 * math.sqrt(s))
        q.z = -0.05 - 15.0 * (s ** 1.35)
        rows.append((q, s, 0.5 + 1.4 * s, True))
    side = Vector((-outn.y, outn.x, 0))
    v, f, masks, uvs = [], [], [], []
    acc = 0.0
    prev = None
    for i, (q, s, w, falling) in enumerate(rows):
        if prev is not None:
            acc += (q - prev).length
        prev = q.copy()
        alpha = 1.0 - max(0.0, (s - 0.62) / 0.38)
        fall = min(1.0, s * 6.0) if falling else 0.0
        for u in across:
            p = q + side * ((u - 0.5) * w)
            if not falling:
                p.z = ph.ground_z(p.x, p.y) + 0.016
            v.append(p)
            bank = max(0.0, (abs(2 * u - 1) - 0.45) / 0.55)
            masks.append((bank, fall, 0.0 if falling else 0.3, alpha))
            uvs.append(((u - 0.5) * w, acc))
        if i:
            b, n = len(across) * (i - 1), len(across) * i
            for j in range(len(across) - 1):
                f.append((b + j, b + j + 1, n + j + 1, n + j))
    ribbon = mesh_obj('Water_Fall', v, f)
    me = ribbon.data
    me.uv_layers.new(name='UVMap')
    me.color_attributes.new('Col', 'BYTE_COLOR', 'CORNER')
    uv = me.uv_layers['UVMap']
    ca = me.color_attributes['Col']
    for poly in me.polygons:
        for li in poly.loop_indices:
            vi = me.loops[li].vertex_index
            uv.data[li].uv = uvs[vi]
            ca.data[li].color = masks[vi]
    me.color_attributes.active_color = ca
    # normals up on the stream and towards the camera side (outwards) on the fall
    if me.polygons[0].normal.z < 0:
        bm = bmesh.new()
        bm.from_mesh(me)
        bmesh.ops.reverse_faces(bm, faces=bm.faces)
        bm.to_mesh(me)
        bm.free()
    ribbon.data.materials.append(tex_material('SKY_Water'))
    for c in list(ribbon.users_collection):
        c.objects.unlink(ribbon)
    dio.collection().objects.link(ribbon)
    parts.append(ribbon)
    # mossy rocks where the stream leaves the edge
    for k, s in enumerate((-1, 1)):
        p = edge + side * s * 0.52 - outn * 0.12
        parts.append(ph.moss_rock('Fall_Stone%d' % k, (p.x, p.y, ph.ground_z(p.x, p.y)), 0.55, seed=70 + k, sink=0.3,
                                  flat=0.8))
