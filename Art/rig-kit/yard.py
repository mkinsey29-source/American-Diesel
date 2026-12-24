"""Truck yard: cracked asphalt, metal shop building, light poles, power line, fence, trees, dry grass, hills."""
from parts import *;import numpy as np
r_=random.Random(3)
def tree(name,h=9,seed=1):
    rn=random.Random(seed);bark=m['bark'];lf=m[f'leaf{seed%3}'];tips=[]
    def br(p,d,l,r,k):
        q=p;P=[p]
        for i in range(4):d=(d+V((rn.uniform(-.18,.18),rn.uniform(-.18,.18),rn.uniform(-.05,.14)))).normalized();q=q+d*l/4;P.append(q)
        if r>.012:
            vs=[];fs=[];n=6
            for i,c in enumerate(P):
                rr_=r*(1-.45*i/4);u=d.orthogonal().normalized();w=d.cross(u);vs+=[tuple(c+(u*math.cos(2*math.pi*j/n)+w*math.sin(2*math.pi*j/n))*rr_) for j in range(n)]
            fs=[(i*n+j,i*n+(j+1)%n,(i+1)*n+(j+1)%n,(i+1)*n+j) for i in range(4) for j in range(n)];obj('br',vs,fs,bark)
        if k>=2:tips.extend(P[1:])
        if k<4:
            for i in range(rn.choice((3,4)) if k else 6):
                a=rn.uniform(0,6.28);t=rn.uniform(.35,1.05) if k else rn.uniform(.35,1.0);b=P[0].lerp(P[-1],min(t,1));u=d.orthogonal().normalized();w=d.cross(u);sp=rn.uniform(.5,1.0);nd=(d+(u*math.cos(a)+w*math.sin(a))*sp*1.25).normalized();br(b,nd,l*rn.uniform(.48,.72),r*.5,k+1)
    br(V((0,0,0)),V((0,0,1)),h*.48,h*.024,0)
    nr=np.random.default_rng(seed);T=np.array([tuple(t) for t in tips]);T=T[nr.permutation(len(T))[:3000]];N=9;c=np.repeat(T,N,0)+nr.normal(0,.17*h/9,(len(T)*N,3));n=len(c);a=nr.normal(size=(n,3));a/=np.linalg.norm(a,axis=1)[:,None];b=np.cross(a,nr.normal(size=(n,3)));b/=np.linalg.norm(b,axis=1)[:,None];s=nr.uniform(.06,.12,(n,1))*h/9
    v=np.stack([c-a*s,c+b*s*.45,c+a*s,c-b*s*.45],1).reshape(-1,3);me=bpy.data.meshes.new('lv');me.vertices.add(4*n);me.vertices.foreach_set('co',v.astype('f4').ravel());me.loops.add(4*n);me.loops.foreach_set('vertex_index',np.arange(4*n));me.polygons.add(n);me.polygons.foreach_set('loop_start',np.arange(n)*4);me.update();me.materials.append(lf);o=bpy.data.objects.new('lv',me);lib.COL.objects.link(o)
def grass():
    rn=np.random.default_rng(4);n=260;vs=[];fs=[]
    for i in range(n):
        x,y=rn.normal(0,.16,2);a=rn.uniform(0,6.28);h=rn.uniform(.18,.62);l=rn.uniform(.05,.28);w=.006;dx,dy=math.cos(a),math.sin(a);k=len(vs);vs+=[(x-dy*w,y+dx*w,0),(x+dy*w,y-dx*w,0),(x+dx*l*.4+dy*w*.7,y+dy*l*.4-dx*w*.7,h*.6),(x+dx*l*.4-dy*w*.7,y+dy*l*.4+dx*w*.7,h*.6),(x+dx*l,y+dy*l,h)];fs+=[(k,k+1,k+2,k+3),(k+3,k+2,k+4)]
    obj('g',vs,fs,m['dry'],False)
def asphalt():
    x=mat('Asphalt',(.09,.09,.09),0,.9);t=x.node_tree;b=t.nodes['Principled BSDF'];N=t.nodes.new;L=t.links.new;g=N('ShaderNodeNewGeometry')
    def noi(s,d=8,st=(1,1,1),dis=0):mp=N('ShaderNodeMapping');mp.inputs['Scale'].default_value=st;L(g.outputs['Position'],mp.inputs[0]);n=N('ShaderNodeTexNoise');n.inputs['Scale'].default_value=s;n.inputs['Detail'].default_value=d;n.inputs['Distortion'].default_value=dis;L(mp.outputs[0],n.inputs['Vector']);return n
    def rmp(v,a,b_,c0,c1):r=N('ShaderNodeValToRGB');r.color_ramp.elements[0].position=a;r.color_ramp.elements[1].position=b_;r.color_ramp.elements[0].color=(*c0,1);r.color_ramp.elements[1].color=(*c1,1);L(v,r.inputs[0]);return r.outputs[0]
    def mul(a,c):q=N('ShaderNodeMix');q.data_type='RGBA';q.blend_type='MULTIPLY';q.inputs[0].default_value=1;L(a,q.inputs[6]);L(c,q.inputs[7]);return q.outputs[2]
    c=rmp(noi(.22,9).outputs[0],.3,.7,(.075,.074,.073),(.165,.16,.152));c=mul(c,rmp(noi(130,2).outputs[0],.32,.68,(.45,.45,.45),(1.5,1.48,1.44)));c=mul(c,rmp(noi(.8,6,(.10,1.3,1)).outputs[0],.35,.6,(.66,.66,.67),(1,1,1)))
    # crack network: warped cell edges, in patches
    w=noi(1.3,6);ad=N('ShaderNodeMix');ad.data_type='RGBA';ad.blend_type='LINEAR_LIGHT';ad.inputs[0].default_value=.55;L(g.outputs['Position'],ad.inputs[6]);L(w.outputs[1],ad.inputs[7]);H=[]
    for sc,wd in((.13,.0011),(1.3,.004)):
        v=N('ShaderNodeTexVoronoi');v.feature='DISTANCE_TO_EDGE';v.inputs['Scale'].default_value=sc;L(ad.outputs[2],v.inputs['Vector']);e=rmp(v.outputs[0],wd*.3,wd*1.6,(.22,.22,.22),(1,1,1))
        if sc>1:q=N('ShaderNodeMix');q.data_type='RGBA';L(rmp(noi(.13,3).outputs[0],.56,.63,(0,0,0),(1,1,1)),q.inputs[0]);q.inputs[6].default_value=(1,1,1,1);L(e,q.inputs[7]);e=q.outputs[2]
        H.append(e);c=mul(c,e)
    L(c,b.inputs['Base Color']);u=N('ShaderNodeBump');u.inputs['Strength'].default_value=.6;u.inputs['Distance'].default_value=.005;L(noi(110,3).outputs[0],u.inputs['Height']);u2=N('ShaderNodeBump');u2.inputs['Distance'].default_value=.02;L(mul(H[0],H[1]),u2.inputs['Height']);L(u.outputs[0],u2.inputs['Normal']);L(u2.outputs[0],b.inputs['Normal']);return x
def shop(x,y,L_=34,D=14,H=6.6,rz=0):
    """ribbed steel building with roll-up doors, gutters, lamps and signs; front faces -Y before rotation"""
    old=lib.COL;c=bpy.data.collections.new('Shop');bpy.context.scene.collection.children.link(c);lib.COL=c;W=m['sheet'];T=m['trimg']
    def ribs(x0,x1,z0,z1,yy):
        n=int((x1-x0)/.30);P=[]
        for i in range(n+1):a=x0+(x1-x0)*i/n;P+=[(a,yy),(a+.03,yy-.028),(a+.06,yy-.028),(a+.09,yy)] if i<n else [(a,yy)]
        obj('Rib',[(p,q,z) for z in(z0,z1) for p,q in P],[(i,i+1,len(P)+i+1,len(P)+i) for i in range(len(P)-1)],W,False)
    cbox('Body',(0,.02,0),(L_,D,H),W,0);cbox('Base',(-.02,-.05,0),(L_+.02,.1,.45),m['conc'],.01);doors=[(3+7.2*i,3+7.2*i+4.4) for i in range(4)];xs=[0]+[q for d in doors for q in d]+[L_]
    for i in range(0,len(xs),2):ribs(xs[i],xs[i+1],.45,H,0)
    for i,(a,b) in enumerate(doors):
        ribs(a,b,4.75,H,0);op=2.9 if i==1 else 0;cbox('Dk',(a,.0,0),(b,.03,4.75),m['gasket'],0)
        for k in range(int((4.7-op)/.24)):z=op+.24*k;cbox('Slat',(a,-.035,z+.012),(b,.0,z+.235),m['doorp'],.012)
        cbox('Jm',(a-.13,-.07,0),(a,.05,4.88),T,.006);cbox('Jm',(b,-.07,0),(b+.13,.05,4.88),T,.006);cbox('Hd',(a-.13,-.07,4.75),(b+.13,.05,4.92),T,.006);text(str(i+1),((a+b)/2,-.03,5.35),.65,m['dkl2'],(1,0,0),(0,0,1))
        for q in(a-.45,b+.45):cyl('Bol',(q,-.6,0),(q,-.6,1.05),.085,m['yel'],20,.02)
        cbox('Lmp',(b+1.1,-.32,4.7),(b+1.45,-.03,4.95),m['black'],.02)
    cbox('Gut',(-.1,-.20,H-.02),(L_+.1,.0,H+.14),T,.012);[cyl('Down',(q,-.09,.2),(q,-.09,H),.05,T,12) for q in(.3,L_/2-.6,L_-.3)]
    obj('Roof',[(-.1,-.2,H+.12),(L_+.1,-.2,H+.12),(L_+.1,D/2,H+1.6),(-.1,D/2,H+1.6),(L_+.1,D+.2,H+.12),(-.1,D+.2,H+.12)],[(0,1,2,3),(3,2,4,5)],m['roof'],False)
    for q in range(0,int(L_/.6)):cbox('RS',(q*.6,-.2,H+.12),(q*.6+.03,-.19,H+.16),m['roof'],0)
    cbox('Sign',(12.2,-.12,5.25),(17.6,-.04,6.35),m['whitep'],.02);text('CASCADE TRUCK & CHROME',(14.9,-.125,5.95),.36,m['tred'],(1,0,0),(0,0,1),bold=.004);text('POLISH BAY  •  TIRES  •  WASH',(14.9,-.125,5.52),.22,m['decalk'],(1,0,0),(0,0,1))
    cbox('MDr',(L_-2.4,-.03,0),(L_-1.45,.02,2.1),m['doorg'],.01);cbox('Win',(L_-4.6,-.05,1.1),(L_-3.0,.02,2.2),m['tint'],.01)
    for i in range(5):cyl('Barrel',(L_-6-.62*i,-.55,0),(L_-6-.62*i,-.55,.88),.29,m[('hb','tred','frame','hb','frame')[i]],28,.015)
    for i in range(4):[lathe('OldT',[(.30,0),(.34,.0),(.50,.03),(.505,.22),(.34,.26),(.30,.26)],(1.2,-.75,.27*k),(0,0,1),m['rubber'],40) for k in range(6)] if i==0 else None
    lib.COL=old;M_=Matrix.Translation((x,y,0))@Matrix.Rotation(rz,4,'Z');bpy.context.view_layer.update()
    for o in c.objects:o.matrix_world=M_@o.matrix_world
def lamp(x,y,h=9.5):
    cyl('LpB',(x,y,0),(x,y,.75),.28,m['conc'],28,.02);loft('Lp',[[(x+a*r,y+b*r,z) for a,b in((-1,-1),(1,-1),(1,1),(-1,1))] for z,r in((.75,.075),(h,.05))],m['black'],True,bev=.004);cyl('LpA',(x-.9,y,h-.1),(x+.9,y,h-.1),.03,m['black'],10);[cbox('LpH',(x+s*1.15-.33,y-.2,h-.20),(x+s*1.15+.33,y+.2,h-.02),m['black'],.02) for s in(-1,1)]
def pole(x,y,h=11):
    lathe('Pp',[(.17,0),(.11,h),(0,h)],(x,y,0),(0,0,1),m['polew'],16);cbox('Xa',(x-.06,y-1.2,h-.75),(x+.06,y+1.2,h-.62),m['polew'],.01);[lathe('Ins',[(.02,0),(.05,.04),(.025,.07),(.05,.10),(.02,.15),(0,.15)],(x,y+q,h-.62),(0,0,1),m['whitep'],12) for q in(-1.1,-.5,.5,1.1)]
    cyl('Xfm',(x+.42,y,h-2.6),(x+.42,y,h-1.7),.27,m['galv'],28,.03);[lathe('Bush',[(.03,0),(.05,.06),(.03,.12),(.045,.16),(0,.2)],(x+.42,y+q,h-1.7),(0,0,1),m['whitep'],10) for q in(-.12,.12)]
def setup(kind='yard'):
    m['bark']=mat('Bark',(.09,.07,.055),0,.95);m['polew']=mat('PoleWood',(.12,.085,.06),0,.95)
    for i,c in enumerate(((.075,.105,.026),(.105,.125,.035),(.055,.085,.028))):m[f'leaf{i}']=mat(f'Leaf{i}',c,0,.6)
    m['dry']=mat('DryGrass',(.36,.28,.13),0,.9);m['sheet']=mat('SteelSheet',(.55,.50,.40),0,.5);m['trimg']=mat('Trim',(.13,.10,.075),0,.5);m['doorp']=mat('RollDoor',(.62,.61,.58),0,.45);m['doorg']=mat('ManDoor',(.10,.16,.13),0,.4);m['roof']=mat('RoofSteel',(.30,.30,.29),.5,.45);m['conc']=mat('ConcB',(.32,.31,.29),0,.9);m['dkl2']=mat('DoorNo',(.05,.09,.08),0,.5);m['dirt']=mat('Dirt',(.23,.18,.115),0,1);m['fence']=mat('FenceBoard',(.16,.115,.08),0,.85);m['hill']=mat('Hill',(.30,.235,.15),0,1);ht=m['hill'].node_tree;hn=ht.nodes.new('ShaderNodeTexNoise');hn.inputs['Scale'].default_value=.035;hn.inputs['Detail'].default_value=12;hg=ht.nodes.new('ShaderNodeNewGeometry');hr=ht.nodes.new('ShaderNodeValToRGB');hr.color_ramp.elements[0].position=.42;hr.color_ramp.elements[1].position=.60;hr.color_ramp.elements[0].color=(.085,.095,.045,1);hr.color_ramp.elements[1].color=(.27,.215,.135,1);ht.links.new(hg.outputs['Position'],hn.inputs['Vector']);ht.links.new(hn.outputs[0],hr.inputs[0]);ht.links.new(hr.outputs[0],ht.nodes['Principled BSDF'].inputs['Base Color'])
    lib.setcol('Yard');lib.obj('Pad',[(-70,-34,0),(60,-34,0),(60,60,0),(-70,60,0)],[(0,1,2,3)],asphalt(),False);obj('Land',[(-900,-900,-.05),(900,-900,-.05),(900,900,-.05),(-900,900,-.05)],[(0,1,2,3)],m['dirt'],False)
    shop(8,-15,34,14,6.6,math.pi) ;shop(44,-30.5,34,14,6.0,math.pi);shop(-22,46,34,14,6.2,0);shop(24,40,34,14,6.2,-.15)
    [lamp(x,y) for x,y in((-27,-12),(14,-12.5),(-40,-24),(20,20))]
    for i in range(5):pole(-75+36*i,-36.5)
    for q in(-1.1,-.5,.5,1.1):
        for i in range(4):a=V((-75+36*i,-36.5+q,10.55));b=a+V((36,0,0));tube('Wire',[a.lerp(b,t)-V((0,0,3.2*t*(1-t))) for t in[k/14 for k in range(15)]],.012,m['black'],1)
    # board fence along the back
    proto('fbd',lambda:[cbox('f',(.01+.15*i,0,.05),(.145+.15*i,.02,1.95+.0*i),m['fence'],.004) for i in range(16)]+[cbox('fr',(0,.02,z),(2.4,.06,z+.09),m['fence'],.004) for z in(.4,1.5)]+[cbox('fp',(-.05,.0,0),(.05,.10,2.05),m['fence'],.006)])
    for i in range(16):puts('fbd',(-69+2.4*i,-33,0))
    for i in range(3):proto(f'tree{i}',tree,f't{i}',9,i+1)
    proto('grass',grass)
    for i in range(46):
        x=r_.uniform(-110,90);y=r_.uniform(-75,-37);s=r_.uniform(.75,1.35);puts(f'tree{i%3}',(x,y,-.05),r_.uniform(0,6),(s,s,s*r_.uniform(.85,1.1)))
    for i in range(16):s=r_.uniform(.7,1.2);puts(f'tree{i%3}',(-78-r_.uniform(0,30),r_.uniform(-36,50),-.05),r_.uniform(0,6),(s,s,s))
    for i in range(900):x=r_.uniform(-72,-26);y=-33.5+abs(r_.gauss(0,.35)) if i%3 else -35-r_.uniform(0,5);s=r_.uniform(.6,1.5);puts('grass',(x,y,0),r_.uniform(0,6),(s,s,s))
    for i in range(500):s=r_.uniform(.6,1.4);puts('grass',(-70-abs(r_.gauss(0,1.5)),r_.uniform(-34,60),0),r_.uniform(0,6),(s,s,s))
    # far hills
    H=[];n=90
    for k,(d,h) in enumerate(((420,0),(520,34),(700,70),(860,20))):
        for i in range(n):a=2*math.pi*i/n;H.append((d*math.cos(a),d*math.sin(a),h*(.62+.25*math.sin(a*5+k)+.18*math.sin(a*11+2*k)+.08*math.sin(a*23))-.1))
    obj('Hills',H,[(k*n+i,k*n+(i+1)%n,(k+1)*n+(i+1)%n,(k+1)*n+i) for k in range(3) for i in range(n)],m['hill'])
    return 265
