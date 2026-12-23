import sys;sys.path.insert(0,'.')
from lib import *;import lib,red,os
bpy.ops.wm.read_factory_settings(use_empty=True);red.tex2();lib.setcol('RedTruck');m=red.M();red.build(m)
A=list(lib.COL.objects);bpy.ops.object.select_all(action='DESELECT')
for o in A:o.select_set(True)
bpy.context.view_layer.objects.active=A[0];bpy.ops.object.convert(target='MESH')
G={}
for o in list(lib.COL.objects):
    n=o.name.split('.')[0];k='Body'
    if n.startswith('Tire') or n.startswith(('WF','WR')):
        c=sum((V(v.co) for v in o.data.vertices),V())/len(o.data.vertices);ax=min((0,-6.113,-7.433),key=lambda q:abs(q-c.x));k=f"Wheel_{ {0:'Front',-6.113:'Drive1',-7.433:'Drive2'}[ax]}_{'L' if c.y>0 else 'R'}";o['p']=(ax,(1.045 if ax==0 else .92)*(1 if c.y>0 else -1),.507)
    elif n in('WSglass','DWin','SWin','BWin','RWin','WSshade'):k='Glass'
    G.setdefault(k,[]).append(o)
for k,L in G.items():
    p=tuple(L[0]['p']) if k.startswith('W') else (0,0,0)
    for o in L:
        if not o.data.uv_layers:o.data.uv_layers.new(name='UVMap')
        else:o.data.uv_layers[0].name='UVMap'
    bpy.ops.object.select_all(action='DESELECT')
    for o in L:o.select_set(True)
    bpy.context.view_layer.objects.active=L[0];bpy.ops.object.join();o=bpy.context.view_layer.objects.active;o.name=k;bpy.context.scene.cursor.location=p;bpy.ops.object.origin_set(type='ORIGIN_CURSOR')
    print('PART',k,sum(len(f.vertices)-2 for f in o.data.polygons),'tris',len(o.data.materials),'mats')
bpy.ops.object.select_all(action='SELECT');bpy.ops.export_scene.gltf(filepath=os.path.abspath('red_truck.glb'),export_format='GLB',use_selection=True,export_yup=True)
