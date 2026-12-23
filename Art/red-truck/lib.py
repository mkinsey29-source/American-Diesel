import bpy,bmesh,math
from mathutils import Vector as V, Matrix
R=math.radians
COL=None
def setcol(n):
    global COL
    COL=bpy.data.collections.new(n); bpy.context.scene.collection.children.link(COL); return COL
def mat(n,c,m=0,r=.5,coat=0,emit=None,es=1,**k):
    x=bpy.data.materials.new(n); x.use_nodes=True; b=x.node_tree.nodes['Principled BSDF']
    b.inputs['Base Color'].default_value=(*c,1);b.inputs['Metallic'].default_value=m;b.inputs['Roughness'].default_value=r
    b.inputs['Coat Weight'].default_value=coat;b.inputs['Coat Roughness'].default_value=.03
    if emit: b.inputs['Emission Color'].default_value=(*emit,1);b.inputs['Emission Strength'].default_value=es
    if 'alpha' in k:b.inputs['Alpha'].default_value=k['alpha']
    if 'trans' in k:b.inputs['Transmission Weight'].default_value=k['trans']
    return x
def obj(n,vs,fs,m,smooth=True,bev=0,seg=3,angle=35):
    me=bpy.data.meshes.new(n); me.from_pydata([tuple(v) for v in vs],[],fs); me.validate(); o=bpy.data.objects.new(n,me); COL.objects.link(o)
    bm=bmesh.new();bm.from_mesh(me);bmesh.ops.remove_doubles(bm,verts=bm.verts,dist=1e-5);bmesh.ops.recalc_face_normals(bm,faces=bm.faces);bm.to_mesh(me);bm.free()
    if m:me.materials.append(m)
    fin(o,smooth,bev,seg,angle); return o
def fin(o,smooth=True,bev=0,seg=3,angle=35):
    if smooth:
        for p in o.data.polygons:p.use_smooth=True
        o.data.set_sharp_from_angle(angle=R(angle))
    if bev:
        b=o.modifiers.new('b','BEVEL');b.width=bev;b.segments=seg;b.limit_method='ANGLE';b.angle_limit=R(30);b.harden_normals=True
def box(n,c,s,m,bev=.01,rot=None,seg=2):
    vs=[V((x*s[0]/2,y*s[1]/2,z*s[2]/2)) for x in(-1,1) for y in(-1,1) for z in(-1,1)]
    if rot:
        q=Matrix.Rotation(R(rot[2]),3,'Z')@Matrix.Rotation(R(rot[1]),3,'Y')@Matrix.Rotation(R(rot[0]),3,'X'); vs=[q@v for v in vs]
    vs=[v+V(c) for v in vs]
    return obj(n,vs,[(0,1,3,2),(4,6,7,5),(0,4,5,1),(2,3,7,6),(0,2,6,4),(1,5,7,3)],m,True,bev,seg)
def ext(n,poly,y0,y1,m,bev=.01,axis='y',seg=3):
    """polygon in (a,b) extruded; axis y: (x,z), axis x: (y,z), axis z:(x,y)"""
    f={'y':lambda a,b,t:(a,t,b),'x':lambda a,b,t:(t,a,b),'z':lambda a,b,t:(a,b,t)}[axis]; k=len(poly)
    vs=[f(a,b,y0) for a,b in poly]+[f(a,b,y1) for a,b in poly]
    return obj(n,vs,[tuple(range(k)),tuple(range(2*k-1,k-1,-1))]+[(i,(i+1)%k,k+(i+1)%k,k+i) for i in range(k)],m,True,bev,seg)
def lathe(n,prof,o,ax,m,seg=48,angle=35):
    """prof [(r,h)] about axis ax at origin o"""
    a=V(ax).normalized();u=a.orthogonal().normalized();w=a.cross(u);vs=[];fs=[];k=len(prof)
    for i in range(seg):
        t=2*math.pi*i/seg;d=u*math.cos(t)+w*math.sin(t); vs+=[V(o)+a*h+d*max(r,1e-4) for r,h in prof]
    for i in range(seg):
        for j in range(k-1): p=i*k+j;q=((i+1)%seg)*k+j; fs.append((p,q,q+1,p+1))
    return obj(n,vs,fs,m,angle=angle)
def cyl(n,a,b,r,m,seg=32,ch=None):
    a=V(a);b=V(b);L=(b-a).length;c=min(r*.12,.012) if ch is None else ch
    return lathe(n,[(0,0),(r-c,0),(r,c),(r,L-c),(r-c,L),(0,L)],a,b-a,m,seg)
def tube(n,pts,r,m,res=6,smooth=False,bend=0,seg=5):
    pts=[V(p) for p in pts]
    if bend:
        q=[pts[0]]
        for i in range(1,len(pts)-1):
            p,a,b=pts[i],pts[i-1],pts[i+1];d1=(a-p);d2=(b-p);e=min(bend,d1.length*.49,d2.length*.49);s=p+d1.normalized()*e;t=p+d2.normalized()*e
            q+=[(s*(1-u)**2+p*2*u*(1-u)+t*u*u) for u in [j/seg for j in range(seg+1)]]
        pts=q+[pts[-1]]
    c=bpy.data.curves.new(n,'CURVE');c.dimensions='3D';c.bevel_depth=r;c.bevel_resolution=res;c.use_fill_caps=True
    s=c.splines.new('POLY');s.points.add(len(pts)-1)
    for i,p in enumerate(pts):s.points[i].co=(*p,1)
    o=bpy.data.objects.new(n,c);COL.objects.link(o);c.materials.append(m)
    for s in c.splines:s.use_smooth=True
    return o
def loft(n,secs,m,cap=True,bev=0,angle=40,closed=True):
    k=len(secs[0]);vs=[p for s in secs for p in s];fs=[]
    for i in range(len(secs)-1):
        for j in range(k if closed else k-1): fs.append((i*k+j,i*k+(j+1)%k,(i+1)*k+(j+1)%k,(i+1)*k+j))
    if cap: fs+=[tuple(range(k)),tuple(range(len(vs)-1,len(vs)-1-k,-1))]
    return obj(n,vs,fs,m,True,bev,3,angle)
def rr(w0,w1,z0,z1,r,seg=8,crown=0,rb=None):
    """round-rect outline in (y,z): bottom width w0, top width w1; ccw"""
    rb=r if rb is None else rb;P=[]
    for (sx,z,w,a0,rad,sz) in((1,z0,w0,-90,rb,1),(1,z1,w1,0,r,-1),(-1,z1,w1,90,r,-1),(-1,z0,w0,180,rb,1)):
        for i in range(seg+1):
            a=R(a0+90*i/seg);y=sx*(w/2-rad)+rad*math.cos(a);z_=z+sz*rad+rad*math.sin(a); P.append((y,z_))
    if crown: 
        P=[(y,z+(crown*(1-(2*y/w1)**2) if z>z1-r*1.01 else 0)) for y,z in P]
        i=2*(seg+1); t=[]
        a,b=P[i-1],P[i]
        for j in range(1,12):
            y=a[0]+(b[0]-a[0])*j/12; t.append((y,z1+crown*(1-(2*y/w1)**2)))
        P=P[:i]+t+P[i:]
    return P
def rpoly(P,r,seg=5):
    """round every corner of polygon; r scalar or list"""
    o=[];n=len(P)
    for i in range(n):
        p,a,b=V(P[i]),V(P[i-1]),V(P[(i+1)%n]);rr_=r[i] if isinstance(r,(list,tuple)) else r
        if rr_<=0:o.append(tuple(p));continue
        d1=a-p;d2=b-p;e=min(rr_,d1.length*.49,d2.length*.49);s=p+d1.normalized()*e;t=p+d2.normalized()*e
        o+=[tuple(s*(1-u)**2+p*2*u*(1-u)+t*u*u) for u in[j/seg for j in range(seg+1)]]
    return o
def imgmat(n,base,scale=1,r=None,tint=None,normal=1,m=0,rough=True,coord='UV',bright=1,sat=1):
    x=bpy.data.materials.new(n);x.use_nodes=True;t=x.node_tree;b=t.nodes['Principled BSDF'];N=t.nodes.new;L=t.links.new
    tc=N('ShaderNodeTexCoord');mp=N('ShaderNodeMapping');mp.inputs['Scale'].default_value=(scale,)*3 if not isinstance(scale,tuple) else scale;L(tc.outputs[coord],mp.inputs[0])
    def im(k,cs):
        i=N('ShaderNodeTexImage');i.image=bpy.data.images.load(f'{TEX}/{base}_{k}.jpg',check_existing=True);i.image.colorspace_settings.name=cs;L(mp.outputs[0],i.inputs[0]);return i.outputs[0]
    c=im('Diffuse','sRGB'); h=N('ShaderNodeHueSaturation');h.inputs['Value'].default_value=bright;h.inputs['Saturation'].default_value=sat;L(c,h.inputs['Color']);c=h.outputs[0]
    if tint:
        q=N('ShaderNodeMix');q.data_type='RGBA';q.blend_type='MULTIPLY';q.inputs[0].default_value=1;L(c,q.inputs[6]);q.inputs[7].default_value=(*tint,1);c=q.outputs[2]
    L(c,b.inputs['Base Color'])
    if rough:L(im('Rough','Non-Color'),b.inputs['Roughness'])
    nm=N('ShaderNodeNormalMap');nm.inputs[0].default_value=normal;L(im('nor_gl','Non-Color'),nm.inputs[1]);L(nm.outputs[0],b.inputs['Normal']);b.inputs['Metallic'].default_value=m
    return x
import os
TEX=os.path.join(os.path.dirname(os.path.abspath(__file__)),'tex');os.makedirs(TEX,exist_ok=True)
def boxuv(o,s=1):
    me=o.data;u=me.uv_layers.new(name='UVMap') if not me.uv_layers else me.uv_layers[0]
    for p in me.polygons:
        n=p.normal;a=max(range(3),key=lambda i:abs(n[i]))
        for l in p.loop_indices:
            c=me.vertices[me.loops[l].vertex_index].co; u.data[l].uv={0:(c.y,c.z),1:(c.x,c.z),2:(c.x,c.y)}[a]; u.data[l].uv*=s
    return o
