import sys,os;sys.path.insert(0,os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','red-truck'));os.chdir(os.path.dirname(os.path.abspath(__file__)))
import numpy as np,random
from lib import *
import lib
FR=[None]
def fx(p):
    f=FR[0]
    if not f:return p
    x,y=p[0]-f[3],p[1]-f[4];c,s=math.cos(f[2]),math.sin(f[2]);return (f[0]+x*c-y*s,f[1]+x*s+y*c,*p[2:])
class B:
    """mesh batcher: thousands of boxes/quads in one object, metre UVs, per-face colour"""
    def __init__(s,n,m):s.n=n;s.m=m;s.V=[];s.Q=[];s.U=[];s.C=[]
    def quad(s,a,b,c,d,col=(1,1,1),uv=None,seed=0):
        if uv is None:
            w=math.dist(a,b);h=math.dist(b,c);uv=((0,0),(w,0),(w,h),(0,h))
        i=len(s.V);s.V+=[fx(a),fx(b),fx(c),fx(d)];s.Q.append((i,i+1,i+2,i+3));s.U+=uv;s.C.append((*col,seed))
    def flat(s,x0,y0,x1,y1,z,col=(1,1,1)):s.quad((x0,y0,z),(x1,y0,z),(x1,y1,z),(x0,y1,z),col,((x0,y0),(x1,y0),(x1,y1),(x0,y1)))
    def rflat(s,x,y,w,l,z,a,col=(1,1,1)):
        c,n=math.cos(a),math.sin(a);P=[(x+u*c-v*n,y+u*n+v*c,z) for u,v in((-w/2,-l/2),(w/2,-l/2),(w/2,l/2),(-w/2,l/2))];s.quad(*P,col)
    def box(s,x,y,z,w,l,h,col=(1,1,1),rot=0,snap=0,top=None,tc=None,seed=None,bottom=False):
        c,n=math.cos(rot),math.sin(rot);sd=random.random() if seed is None else seed
        P=[(x+u*c-v*n,y+u*n+v*c) for u,v in((-w/2,-l/2),(w/2,-l/2),(w/2,l/2),(-w/2,l/2))]
        for i in range(4):
            a,b=P[i],P[(i+1)%4];L=math.dist(a,b);k=max(1,round(L/snap))*snap if snap else L
            s.quad((*a,z),(*b,z),(*b,z+h),(*a,z+h),col,((0,0),(k,0),(k,h),(0,h)),sd)
        t=top or s;t.quad(*[(*p,z+h) for p in P],tc or col,tuple(P),sd)
        if bottom:t.quad(*[(*p,z) for p in P[::-1]],tc or col,tuple(P),sd)
    def poly(s,p,z,col=(1,1,1)):
        import shapely
        for g in (p.geoms if hasattr(p,'geoms') else [p]):
            if g.geom_type!='Polygon' or g.area<.5:continue
            for t in shapely.constrained_delaunay_triangles(g).geoms:
                a,b,c=[(float(x),float(y)) for x,y in t.exterior.coords[:3]]
                if (b[0]-a[0])*(c[1]-a[1])-(b[1]-a[1])*(c[0]-a[0])<0:b,c=c,b
                d=((c[0]+a[0])/2,(c[1]+a[1])/2);s.quad((*a,z),(*b,z),(*c,z),(*d,z),col,(a,b,c,d))
    def wall(s,p,z0,z1,col=(.5,.5,.5)):
        for g in (p.geoms if hasattr(p,'geoms') else [p]):
            if g.geom_type!='Polygon':continue
            for r in [g.exterior,*g.interiors]:
                C=list(r.coords)
                for a,b in zip(C[:-1],C[1:]):s.quad((*a[:2],z0),(*b[:2],z0),(*b[:2],z1),(*a[:2],z1),col)
    def make(s):
        if not s.Q:return
        me=bpy.data.meshes.new(s.n);nq=len(s.Q);me.vertices.add(len(s.V));me.vertices.foreach_set('co',np.array(s.V,'f').ravel());me.loops.add(nq*4);me.loops.foreach_set('vertex_index',np.array(s.Q,'i').ravel());me.polygons.add(nq);me.polygons.foreach_set('loop_start',np.arange(0,nq*4,4,'i'))
        u=me.uv_layers.new(name='UVMap');u.data.foreach_set('uv',np.array(s.U,'f').ravel());a=me.color_attributes.new('Col','FLOAT_COLOR','CORNER');a.data.foreach_set('color',np.repeat(np.array(s.C,'f'),4,0).ravel())
        me.update();me.validate();me.materials.append(s.m);o=bpy.data.objects.new(s.n,me);lib.COL.objects.link(o);return o
def grid(n,X,Y,Z,m,col=None,smooth=True,keep=None):
    a,b=X.shape;vs=np.stack([X,Y,Z],-1).reshape(-1,3).astype('f');i=np.arange(a*b).reshape(a,b);q=np.stack([i[:-1,:-1],i[:-1,1:],i[1:,1:],i[1:,:-1]],-1).reshape(-1,4)
    if keep is not None:q=q[keep.ravel()]
    me=bpy.data.meshes.new(n);me.vertices.add(len(vs));me.vertices.foreach_set('co',vs.ravel());me.loops.add(len(q)*4);me.loops.foreach_set('vertex_index',q.astype('i').ravel());me.polygons.add(len(q));me.polygons.foreach_set('loop_start',np.arange(0,len(q)*4,4,'i'));me.update()
    if col is not None:c=me.color_attributes.new('Col','FLOAT_COLOR','POINT');c.data.foreach_set('color',np.concatenate([col.reshape(-1,3),np.ones((a*b,1))],1).astype('f').ravel())
    me.polygons.foreach_set('use_smooth',np.full(len(q),smooth));me.materials.append(m);o=bpy.data.objects.new(n,me);lib.COL.objects.link(o);return o
def scatter(n,P,child):
    """P rows: x,y,z,yaw,scale. One small quad per copy; the child mesh is instanced on each."""
    P=np.asarray(P,float).reshape(-1,5)
    if not len(P):return
    c=np.cos(P[:,3]);s=np.sin(P[:,3]);h=P[:,4]/2;v=np.zeros((len(P),4,3))
    for i,(a,b) in enumerate(((-1,-1),(1,-1),(1,1),(-1,1))):v[:,i,0]=P[:,0]+h*(a*c-b*s);v[:,i,1]=P[:,1]+h*(a*s+b*c);v[:,i,2]=P[:,2]
    me=bpy.data.meshes.new(n);k=len(P)*4;me.vertices.add(k);me.vertices.foreach_set('co',v.astype('f').ravel());me.loops.add(k);me.loops.foreach_set('vertex_index',np.arange(k,dtype='i'));me.polygons.add(len(P));me.polygons.foreach_set('loop_start',np.arange(0,k,4,'i'));me.update()
    o=bpy.data.objects.new('I_'+n,me);bpy.context.scene.collection.objects.link(o);o.instance_type='FACES';o.use_instance_faces_scale=True;o.instance_faces_scale=1;o.show_instancer_for_render=False
    ch=child.copy();bpy.context.scene.collection.objects.link(ch);ch.parent=o;return o
LIB=None
def asset(n,f,*a):
    """run a builder, join everything it made into one hidden mesh"""
    global LIB
    if LIB is None:LIB=bpy.data.collections.new('LIB');bpy.context.scene.collection.children.link(LIB)
    old=lib.COL;c=lib.setcol('tmp_'+n);f(*a);L=list(c.objects);bpy.ops.object.select_all(action='DESELECT')
    for o in L:o.select_set(True)
    bpy.context.view_layer.objects.active=L[0]
    if any(o.type!='MESH' or o.modifiers for o in L):bpy.ops.object.convert(target='MESH')
    if len(L)>1:bpy.ops.object.join()
    o=bpy.context.view_layer.objects.active;o.name=n;c.objects.unlink(o);LIB.objects.link(o);o.hide_render=False;lib.COL=old;return o
def hide_lib():
    if LIB:LIB.hide_render=True
# ---------- materials
class G:
    def __init__(s,n):s.x=bpy.data.materials.new(n);s.x.use_nodes=True;s.t=s.x.node_tree;s.b=s.t.nodes['Principled BSDF']
    def n(s,k,**p):
        q=s.t.nodes.new('ShaderNode'+k)
        for a,v in p.items():setattr(q,a,v)
        return q
    def l(s,a,b):s.t.links.new(a,b)
    def put(s,v,i):
        if hasattr(v,'links'):s.l(v,i)
        else:i.default_value=v
    def m(s,op,*a):
        q=s.n('Math',operation=op)
        for i,v in enumerate(a):s.put(v,q.inputs[i])
        return q.outputs[0]
    def band(s,x,a,b):return s.m('MULTIPLY',s.m('GREATER_THAN',x,a),s.m('LESS_THAN',x,b))
    def mix(s,f,a,b,mode='MIX'):
        q=s.n('Mix',data_type='RGBA',blend_type=mode);s.put(f,q.inputs[0])
        for v,i in((a,6),(b,7)):s.put(v if hasattr(v,'links') else (*v,1),q.inputs[i])
        return q.outputs[2]
    def noise(s,sc,v=None,d=4,r=.55,o=0):
        q=s.n('TexNoise');q.inputs['Scale'].default_value=sc;q.inputs['Detail'].default_value=d;q.inputs['Roughness'].default_value=r
        if v:s.l(v,q.inputs['Vector'])
        return q.outputs[o]
    def white(s,*a):
        c=s.n('CombineXYZ')
        for i,v in enumerate(a):s.put(v,c.inputs[i])
        w=s.n('TexWhiteNoise');s.l(c.outputs[0],w.inputs[0]);return w
    def rng(s,v,a,b,c=0,d=1):
        q=s.n('MapRange')
        for i,k in enumerate((v,a,b,c,d)):s.put(k,q.inputs[i])
        return q.outputs[0]
    def out(s,c=None,r=None,h=None,hs=.3,hd=.05,m=0):
        if c is not None:s.put(c if hasattr(c,'links') else (*c,1),s.b.inputs['Base Color'])
        if r is not None:s.put(r,s.b.inputs['Roughness'])
        if h is not None:
            q=s.n('Bump');q.inputs['Strength'].default_value=hs;q.inputs['Distance'].default_value=hd;s.l(h,q.inputs['Height']);s.l(q.outputs[0],s.b.inputs['Normal'])
        s.put(m,s.b.inputs['Metallic']);return s.x
def facade(n,w,h,a,b0,b1,glass,shop=True,rough=.8):
    g=G(n);u=g.n('UVMap');sp=g.n('SeparateXYZ');g.l(u.outputs[0],sp.inputs[0]);U,Vv=sp.outputs[0],sp.outputs[1];c=g.n('Attribute',attribute_name='Col');pos=g.n('NewGeometry').outputs['Position']
    x=g.m('DIVIDE',U,w);y=g.m('DIVIDE',Vv,h);fu=g.m('FRACT',x);fv=g.m('FRACT',y);win=g.m('MULTIPLY',g.band(fu,a,1-a),g.band(fv,b0,b1))
    mull=g.band(g.m('ABSOLUTE',g.m('SUBTRACT',fu,.5)),-1,.012);win=g.m('MULTIPLY',win,g.m('SUBTRACT',1,mull))
    wn=g.white(g.m('FLOOR',x),g.m('FLOOR',y),c.outputs['Alpha']);wc=g.mix(g.rng(wn.outputs[0],.55,1),glass,tuple(min(1,q*3+.03) for q in glass));wc=g.mix(g.m('GREATER_THAN',wn.outputs[0],.9),wc,(.32,.29,.24))
    dirt=g.noise(.35,pos);wall=g.mix(1,c.outputs[0],g.mix(dirt,(.62,.62,.62),(1.1,1.1,1.1)),'MULTIPLY');wall=g.mix(g.m('MULTIPLY',g.m('LESS_THAN',fv,.06),.45),wall,(.05,.05,.05))
    col=g.mix(win,wall,wc)
    if shop:
        gr=g.m('LESS_THAN',Vv,4.3);sx=g.m('DIVIDE',U,3.2*4);sf=g.m('FRACT',sx);sw=g.white(g.m('FLOOR',sx),7.7,c.outputs['Alpha'])
        sg=g.m('MULTIPLY',g.band(sf,.05,.95),g.band(Vv,.45,3.1));mu=g.m('FRACT',g.m('DIVIDE',U,1.6));sg=g.m('MULTIPLY',sg,g.band(mu,.03,.97))
        hs=g.n('HueSaturation');g.l(sw.outputs[1],hs.inputs['Color']);hs.inputs['Saturation'].default_value=.85;hs.inputs['Value'].default_value=.22
        shopc=g.mix(g.m('MULTIPLY',g.band(Vv,3.25,4.05),g.band(sf,.06,.94)),g.mix(.55,wall,(.05,.05,.05)),hs.outputs[0]);inn=g.mix(g.m('GREATER_THAN',g.white(g.m('FLOOR',g.m('DIVIDE',U,1.6)),3.3,c.outputs['Alpha']).outputs[0],.72),(.014,.018,.021),(.10,.075,.045));shopc=g.mix(sg,shopc,inn);col=g.mix(gr,col,shopc);win=g.m('ADD',g.m('MULTIPLY',win,g.m('SUBTRACT',1,gr)),g.m('MULTIPLY',gr,sg))
    return g.out(col,g.rng(win,0,1,rough,.07),g.m('SUBTRACT',1,win),.8,.12)
def mats():
    m={};pos=lambda g:g.n('NewGeometry').outputs['Position'];att=lambda g:g.n('Attribute',attribute_name='Col').outputs[0]
    m['punch']=facade('Punch',3.2,3.5,.2,.28,.8,(.012,.016,.02));m['ribbon']=facade('Ribbon',3.2,3.7,.015,.33,.86,(.012,.022,.03));m['glass']=facade('Glass',1.6,3.8,.025,.13,.985,(.014,.032,.046),True,.35);m['office']=facade('Office',4.8,4.2,.02,.35,.8,(.015,.025,.03),False)
    g=G('Metal');u=g.n('UVMap').outputs[0];s=g.n('SeparateXYZ');g.l(u,s.inputs[0]);f=g.m('FRACT',g.m('DIVIDE',s.outputs[0],.9));c=g.mix(1,att(g),g.mix(g.noise(.25,pos(g)),(.7,.7,.68),(1.08,1.08,1.08)),'MULTIPLY');c=g.mix(g.m('LESS_THAN',s.outputs[1],1.1),c,(.18,.18,.175));m['metal']=g.out(c,.5,g.m('PINGPONG',f,.5),.6,.08,.15)
    g=G('Roof');c=g.mix(1,att(g),g.mix(g.noise(.12,pos(g),6),(.45,.45,.45),(1.15,1.15,1.15)),'MULTIPLY');m['roof']=g.out(c,.9)
    g=G('Paint');m['paint']=g.out(att(g),.55)
    g=G('Asphalt');p=pos(g);a=g.noise(.05,p,5);b=g.noise(9,p,2);k=g.n('TexVoronoi',feature='DISTANCE_TO_EDGE');k.inputs['Scale'].default_value=.17;wv=g.n('VectorMath',operation='ADD');g.l(p,wv.inputs[0]);q=g.n('VectorMath',operation='SCALE');g.l(g.noise(.6,p,4,.6,1),q.inputs[0]);q.inputs['Scale'].default_value=2.4;g.l(q.outputs[0],wv.inputs[1]);g.l(wv.outputs[0],k.inputs['Vector'])
    c=g.mix(g.rng(a,.32,.68),(.034,.035,.037),(.082,.081,.079));c=g.mix(g.rng(b,.3,.8,0,.35),c,(.13,.13,.125));c=g.mix(g.m('MULTIPLY',g.rng(k.outputs[0],0,.006,1,0),g.rng(g.noise(.03,p,2),.45,.6)),c,(.012,.012,.012));m['asphalt']=g.out(c,g.rng(a,.3,.7,.72,.92),b,.25,.02)
    g=G('Concrete');p=pos(g);sp=g.n('SeparateXYZ');g.l(p,sp.inputs[0]);j=g.m('MINIMUM',*[g.m('PINGPONG',sp.outputs[i],2.5) for i in(0,1)]);a=g.noise(.12,p,6);c=g.mix(g.rng(a,.3,.7),(.15,.147,.14),(.27,.262,.25));c=g.mix(g.rng(g.noise(.7,p,4),.58,.72,0,.5),c,(.08,.078,.075));c=g.mix(g.m('LESS_THAN',j,.025),c,(.07,.07,.068));m['concrete']=g.out(c,.88,g.noise(12,p,2),.15,.01)
    g=G('Side');p=pos(g);c=g.mix(g.noise(.4,p,5),(.24,.235,.225),(.42,.41,.39));sp=g.n('SeparateXYZ');g.l(p,sp.inputs[0]);j=g.m('MINIMUM',*[g.m('PINGPONG',sp.outputs[i],.75) for i in(0,1)]);c=g.mix(g.m('LESS_THAN',j,.012),c,(.10,.10,.10));m['side']=g.out(c,.9)
    g=G('Gravel');p=pos(g);c=g.mix(g.rng(g.noise(.06,p,6),.3,.7),(.19,.165,.135),(.34,.31,.27));m['gravel']=g.out(g.mix(g.noise(6,p,3),c,(.12,.11,.10)),.95,g.noise(5,p,4),.6,.05)
    g=G('Grass');p=pos(g);c=g.mix(g.rng(g.noise(.05,p,5),.35,.65),(.045,.075,.018),(.095,.115,.032));m['grass']=g.out(g.mix(g.rng(g.noise(3.5,p,4),.3,.8,0,.6),c,(.13,.13,.05)),.95,g.noise(7,p,4),.9,.1)
    g=G('Terrain');p=pos(g);c=g.mix(1,att(g),g.mix(g.noise(.02,p,9,.65),(.55,.55,.55),(1.4,1.4,1.4)),'MULTIPLY');c=g.mix(1,c,g.mix(g.noise(1.2,p,5,.65),(.7,.7,.7),(1.3,1.3,1.3)),'MULTIPLY');m['terrain']=g.out(c,.95,g.noise(.5,p,8,.7),.8,.5)
    g=G('Mud');p=pos(g);wt=g.rng(g.noise(.35,p,5),.42,.60);c=g.mix(g.noise(.8,p,7,.65),(.07,.043,.026),(.21,.145,.095));c=g.mix(g.m('MULTIPLY',wt,.6),c,(.04,.027,.018));m['mud']=g.out(c,g.rng(wt,0,1,.95,.35),g.noise(1.6,p,9,.65),1,.22)
    g=G('Water');p=pos(g);h=g.m('ADD',g.noise(.12,p,8,.62),g.m('MULTIPLY',g.noise(.9,p,4),.18));c=g.mix(g.rng(g.noise(.0012,p,4),.35,.65),(.006,.026,.032),(.014,.050,.052));m['water']=g.out(c,.11,h,.35,.9)
    m['white']=mat('LineW',(.68,.68,.66),0,.7);m['yellow']=mat('LineY',(.62,.38,.03),0,.7);m['steel']=mat('Steel',(.33,.34,.35),.6,.45);m['dark']=mat('Dark',(.02,.021,.023),0,.5);m['glassd']=mat('CarGlass',(.008,.01,.012),0,.04,.5);m['tyre']=mat('Tyre',(.013,.013,.014),0,.85);m['rimc']=mat('Rim',(.45,.46,.47),.9,.3)
    m['orange']=mat('Orange',(.75,.16,.015),0,.5);m['yel']=mat('CatYellow',(.72,.40,.02),0,.45);m['blue']=mat('CraneBlue',(.03,.13,.32),0,.45);m['red']=mat('RedP',(.42,.025,.02),0,.45);m['whitep']=mat('WhiteP',(.75,.76,.76),0,.4);m['lampr']=mat('LampR',(.5,.01,.01),0,.2,emit=(1,.03,.01),es=1.5);m['lampg']=mat('LampG',(.01,.4,.1),0,.2,emit=(.05,1,.3),es=5);m['head']=mat('HeadL',(.8,.8,.75),0,.15)
    def foliage(n,a,b,tr=.25):
        g=G(n);r=g.n('ObjectInfo').outputs['Random'];p=g.n('TexCoord').outputs['Object'];c=g.mix(r,a,b);c=g.mix(g.rng(g.noise(1.3,p,3),.3,.75),c,tuple(q*1.9 for q in b));g.b.inputs['Specular IOR Level'].default_value=.2;return g.out(c,.8)
    m['needle']=foliage('Needle',(.012,.032,.014),(.022,.048,.020));m['leaf']=foliage('Leaf',(.035,.062,.012),(.075,.095,.022))
    m['bark']=mat('Bark',(.075,.05,.035),0,.95);m['logend']=mat('LogEnd',(.42,.27,.14),0,.85);g=G('Rock');p=pos(g);m['rock']=g.out(g.mix(g.noise(.3,p,8),(.13,.075,.05),(.34,.20,.13)),.95,g.noise(1.2,p,8,.7),1,.4)
    return m
