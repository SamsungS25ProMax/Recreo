import bpy,re,glob,os,math,sys
from mathutils import Vector
P=r"D:\Recreo\Recreo\Assets\_Project\Art\Models"
guid={}
for m in glob.glob(P+r"\Items\Textures\*.png.meta"): guid[re.search(r"guid: (\w+)",open(m).read())[1]]=m[:-5]
ids="plastic_water_bottle drink_can sardine_tin jam_jar glass_juice_bottle newspaper cardboard_box cereal_box banana_peel greasy_pizza_box paper_coffee_cup egg_tray".split()
bpy.ops.wm.read_factory_settings(use_empty=True); sc=bpy.context.scene
def setup(m,name):
    f=P+r"\Materials\%s.mat"%name; t=open(f,encoding='utf-8').read() if os.path.exists(f) else ""
    c=re.search(r"_BaseColor: \{r: ([\d.e-]+), g: ([\d.e-]+), b: ([\d.e-]+), a: ([\d.e-]+)",t); c=[float(x) for x in c.groups()] if c else [.8]*3+[1]
    g=re.search(r"_BaseMap:\s*\n\s*m_Texture: \{fileID: \d+(?:, guid: (\w+))?",t); g=g and g[1]
    m.use_backface_culling=True; m.use_nodes=True; nt=m.node_tree; b=next(n for n in nt.nodes if n.type=="BSDF_PRINCIPLED")
    for l in list(nt.links):
        if l.to_node==b: nt.links.remove(l)
    lin=[(x/12.92 if x<.04045 else ((x+.055)/1.055)**2.4) for x in c[:3]]
    b.inputs["Base Color"].default_value=(*lin,1); b.inputs["Roughness"].default_value=.45
    met=re.search(r"- _Metallic: ([\d.]+)",t); b.inputs["Metallic"].default_value=.0
    if g in guid:
        n=nt.nodes.new("ShaderNodeTexImage"); n.image=bpy.data.images.load(guid[g],check_existing=True); nt.links.new(n.outputs[0],b.inputs["Base Color"])
    if "Glass" in name or "PET" in name or "Container_PP" in name:
        b.inputs["Alpha"].default_value=.45; m.surface_render_method="BLENDED" if hasattr(m,"surface_render_method") else None
right=Vector((math.cos(math.radians(39)),math.sin(math.radians(39)),0)); el=math.radians(24); az=math.radians(-51)
view=Vector((math.cos(az)*math.cos(el),math.sin(az)*math.cos(el),math.sin(el))); up=view.cross(right).normalized(); up=up if up.z>0 else -up
for k,i in enumerate(ids):
    old=set(bpy.data.objects); bpy.ops.import_scene.fbx(filepath=P+r"\Items\Item_%s.fbx"%i); new=[o for o in bpy.data.objects if o not in old]; bpy.context.view_layer.update()
    pts=[o.matrix_world@v.co for o in new if o.type=="MESH" for v in o.data.vertices]
    a=[p.dot(right) for p in pts]; b=[p.dot(up) for p in pts]; s=min(1.32/(max(a)-min(a)),1.22/(max(b)-min(b)))
    c=sum((Vector((min(p[q] for p in pts)+max(p[q] for p in pts))) if False else Vector((0,0,0)) for q in range(0)),Vector())
    mid=right*(max(a)+min(a))/2+up*(max(b)+min(b))/2
    to=right*((k%6)-2.5)*1.5+up*(.75-(k//6)*1.5)
    e=bpy.data.objects.new("P",None); sc.collection.objects.link(e)
    for o in new:
        if not o.parent: o.parent=e
    e.scale=(s,)*3; e.location=to-mid*s
    for o in new:
        if o.type=="MESH":
            for sl in o.material_slots:
                n=sl.material.name.split(".")[0]; m=bpy.data.materials.get("F_"+n) or bpy.data.materials.new("F_"+n)
                if not m.get("done"): setup(m,n); m["done"]=1
                sl.material=m
w=bpy.data.worlds.new("W"); sc.world=w; w.use_nodes=True; bg=next(n for n in w.node_tree.nodes if n.type=="BACKGROUND"); bg.inputs[0].default_value=(.52,.53,.55,1); bg.inputs[1].default_value=1
for d,en in ((Vector((-.4,-1,1.3)),2.2),(Vector((1,-.5,.6)),.7)):
    l=bpy.data.lights.new("S","SUN"); l.energy=en; l.angle=.3; o=bpy.data.objects.new("S",l); o.rotation_euler=d.to_track_quat("Z","Y").to_euler(); sc.collection.objects.link(o)
cam=bpy.data.cameras.new("C"); cam.type="ORTHO"; cam.ortho_scale=9.0; co=bpy.data.objects.new("C",cam); sc.collection.objects.link(co); co.location=view*20; co.rotation_euler=view.to_track_quat("Z","Y").to_euler(); sc.camera=co; cam.clip_end=60
sc.render.engine="BLENDER_EEVEE"; sc.eevee.taa_render_samples=32; sc.render.resolution_x=1760; sc.render.resolution_y=600; sc.view_settings.view_transform="Standard"; sc.render.image_settings.file_format="JPEG"; sc.render.image_settings.quality=93; sc.render.filepath=sys.argv[-1]; bpy.ops.render.render(write_still=True)
