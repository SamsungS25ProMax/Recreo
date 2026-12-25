import bpy, sys, math, mathutils
argv=sys.argv[sys.argv.index('--')+1:]
mode, out = argv[0], argv[1]
A='D:/Recreo/Recreo/Assets/_Project/Art/Models/'
bpy.ops.wm.read_factory_settings(use_empty=True)
sc=bpy.context.scene
def imp(path):
    before=set(bpy.data.objects); bpy.ops.import_scene.fbx(filepath=path)
    new=[o for o in bpy.data.objects if o not in before]
    roots=[o for o in new if o.parent not in new]
    g=bpy.data.objects.new('G',None); sc.collection.objects.link(g)
    for r in roots: r.parent=g
    return g,new
def bbox(objs):
    pts=[o.matrix_world@mathutils.Vector(c) for o in objs if o.type=='MESH' for c in o.bound_box]
    mn=mathutils.Vector([min(p[i] for p in pts) for i in range(3)]); mx=mathutils.Vector([max(p[i] for p in pts) for i in range(3)]); return mn,mx
groups=[]
if mode=='bins':
    names=['PAPER','PLASTIC_METAL','GLASS','GENERAL']
    for r,suf in enumerate(['','_Dirty','_Full']):
        for c,n in enumerate(names):
            g,new=imp(A+'Bins/Bin_%s%s.fbx'%(n,suf)); groups.append((g,new,c,r))
else:
    names=['Item_plastic_water_bottle','Item_drink_can','Item_greasy_pizza_box','Item_glass_bottle','Item_newspaper','Item_banana_peel','Item_jam_jar','Item_cardboard_box']
    for i,n in enumerate(names):
        g,new=imp(A+'Items/%s.fbx'%n); groups.append((g,new,i%4,i//4))
bpy.context.view_layer.update()
# normalise each to a cell
cell=1.0
for g,new,c,r in groups:
    mn,mx=bbox(new); size=(mx-mn).x*1.25 if mode=='bins' else max(mx-mn); s=(0.8 if mode=='items' else 0.85)/size if size>0 else 1
    g.scale=(s,s,s); bpy.context.view_layer.update(); mn,mx=bbox(new)
    ctr=(mn+mx)/2; g.location.x+= c*cell-ctr.x; g.location.y+= -ctr.y; g.location.z+= -r*(1.6 if mode=='bins' else 1.05)-mn.z
bpy.context.view_layer.update()
allm=[o for g,new,c,r in groups for o in new]; mn,mx=bbox(allm); ctr=(mn+mx)/2
# backdrop, lights, camera
bpy.ops.mesh.primitive_plane_add(size=60,location=(ctr.x,3,ctr.z)); bg=bpy.context.object; bg.rotation_euler=(math.radians(90),0,0)
m=bpy.data.materials.new('BG'); m.use_nodes=True; nb=next(n for n in m.node_tree.nodes if n.type=='BSDF_PRINCIPLED'); nb.inputs['Base Color'].default_value=(0.42,0.47,0.5,1); nb.inputs['Roughness'].default_value=1; bg.data.materials.append(m)
w=bpy.data.worlds.new('W'); sc.world=w; w.use_nodes=True; bgn=next(n for n in w.node_tree.nodes if n.type=='BACKGROUND'); bgn.inputs[0].default_value=(0.9,0.9,0.9,1); bgn.inputs[1].default_value=0.5
for loc,e,sz in [((ctr.x-3,-5,ctr.z+5),900,6),((ctr.x+5,-4,ctr.z+2),350,6),((ctr.x,2,ctr.z+6),300,4)]:
    ld=bpy.data.lights.new('L','AREA'); ld.energy=e; ld.size=sz; lo=bpy.data.objects.new('L',ld); sc.collection.objects.link(lo); lo.location=loc
    d=mathutils.Vector((ctr.x,0,ctr.z))-lo.location; lo.rotation_euler=d.to_track_quat('-Z','Y').to_euler()
cd=bpy.data.cameras.new('C'); cd.type='ORTHO'; co=bpy.data.objects.new('C',cd); sc.collection.objects.link(co); sc.camera=co
co.location=(ctr.x,-10,ctr.z+1.0); d=mathutils.Vector((ctr.x,0,ctr.z))-co.location; co.rotation_euler=d.to_track_quat('-Z','Y').to_euler()
ex=mx-mn; M=0.8
sc.render.resolution_x=1920; sc.render.resolution_y=int(1920*(ex.z+M)/(ex.x+M))
cd.ortho_scale=max(ex.x,ex.z)+M
try: sc.render.engine='BLENDER_EEVEE'
except TypeError as e: print(e)
sc.view_settings.view_transform='Standard'; sc.render.film_transparent=False
sc.render.filepath=out; bpy.ops.render.render(write_still=True); print('RENDERED',out,sc.render.resolution_y)
