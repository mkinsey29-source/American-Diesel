from kit import *
def merge(n,V_,F,m,mi=None):
    me=bpy.data.meshes.new(n);me.from_pydata(V_,[],F)
    for x in m:me.materials.append(x)
    if mi is not None:me.polygons.foreach_set('material_index',mi)
    o=bpy.data.objects.new(n,me);lib.COL.objects.link(o);return o
def conifer(M,h=26,r=3.6,wh=26,seed=0,lod=False):
    q=random.Random(seed);vs=[];fs=[];mi=[]
    def kite(p,d,l,w,up):
        s=d.cross(V((0,0,1))).normalized()*w;i=len(vs);vs.extend([p,p+d*l*.45+s-V((0,0,w*.35)),p+d*l,p+d*l*.45-s-V((0,0,w*.35))]);fs.append((i,i+1,i+2,i+3));mi.append(0)
    for k in range(wh):
        t=k/(wh-1);z=h*(.10+.89*t**.92);L=r*(1-t)**.8*(.35+.65*min(1,t*7))+.25;nb=5 if lod else 9
        for b in range(nb):
            a=2*math.pi*(b/nb)+k*2.4+q.uniform(-.25,.25);l=L*q.uniform(.72,1.12);dr=-.32-.25*(1-t)+q.uniform(-.1,.1);d=V((math.cos(a),math.sin(a),dr+.45*t)).normalized();p=V((0,0,z+q.uniform(-.25,.25)))
            if lod:kite(p,d,l,l*.42,0);continue
            kite(p,d,l,l*.13,0)
            for j in range(1,6):
                u=j/6;pp=p+d*l*u*.92
                for sg in(-1,1):e=V((math.cos(a+sg*.85),math.sin(a+sg*.85),dr-.12)).normalized();kite(pp,e,l*.42*(1.15-u*.8),l*.075,0)
    n=7
    for i in range(n):
        a=2*math.pi*i/n;b=2*math.pi*(i+1)/n;k=len(vs);R0=h*.014+.06;vs.extend([V((math.cos(a)*R0,math.sin(a)*R0,-1)),V((math.cos(b)*R0,math.sin(b)*R0,-1)),V((0,0,h*.97))]);fs.append((k,k+1,k+2));mi.append(1)
    merge('Conifer',vs,fs,[M['needle'],M['bark']],mi)
def leafy(M,h=11,seed=0,n=5200):
    q=random.Random(seed);vs=[];fs=[];mi=[];bl=[(V((q.uniform(-.2,.2)*h,q.uniform(-.2,.2)*h,h*q.uniform(.48,.8))),h*q.uniform(.17,.25)) for _ in range(9)]+[(V((0,0,h*.68)),h*.29)]
    for i in range(n):
        c,r=q.choice(bl);d=V((q.gauss(0,1),q.gauss(0,1),q.gauss(0,1))).normalized();p=c+d*r*q.uniform(.75,1.05);nn=(d+V((q.gauss(0,.5),q.gauss(0,.5),q.gauss(0,.5)))).normalized();u=nn.orthogonal().normalized();w=nn.cross(u);s=h*(.0145 if n>9000 else .026)*q.uniform(.7,1.4);k=len(vs);vs.extend([p-u*s-w*s*.5,p+u*s-w*s*.5,p+u*s*.6+w*s,p-u*s*.6+w*s]);fs.append((k,k+1,k+2,k+3));mi.append(0)
    def limb(a,b,r0,r1):
        d=(b-a).normalized();u=d.orthogonal().normalized();w=d.cross(u);k=len(vs)
        for i in range(6):t=math.pi*i/3;e=u*math.cos(t)+w*math.sin(t);vs.extend([a+e*r0,b+e*r1])
        for i in range(6):j=(i+1)%6;fs.append((k+2*i,k+2*j,k+2*j+1,k+2*i+1));mi.append(1)
    limb(V((0,0,-.5)),V((0,0,h*.5)),h*.02,h*.013)
    for c,r in bl[:6]:limb(V((0,0,h*.33)),c,h*.011,h*.004)
    merge('Leafy',vs,fs,[M['leaf'],M['bark']],mi)
def car(M,col,kind=0):
    p=mat('CarP',col,.25,.32,1);L,W,Hb={0:(4.7,1.85,.98),1:(4.85,1.95,1.12),2:(5.9,2.03,1.18),3:(5.8,2.05,1.35)}[kind];h=L/2
    ext('body',rpoly([(-h,.34),(-h+.05,Hb-.05),(-h*.5,Hb),(h*.42,Hb),(h*.93,Hb-.18),(h,.62),(h-.03,.30)],.09,3),-W/2,W/2,p,.07)
    top={0:[(-.86,Hb),(-.52,1.45),(.12,1.47),(.50,Hb)],1:[(-.93,Hb),(-.86,1.68),(.14,1.72),(.50,Hb)],2:[(-.12,Hb),(-.06,1.86),(.30,1.88),(.55,Hb)],3:[(-.97,Hb),(-.96,2.35),(.46,2.38),(.72,Hb)]}[kind];P=[(a*h,z) for a,z in top]
    s=[[(x,y*(W/2-(.05 if z<Hb+.02 else .2)),z) for x,z in P] for y in(-1,1)];loft('cab',s,M['glassd'],angle=20)
    a,b=P[1],P[2];box('roof',((a[0]+b[0])/2,0,(a[1]+b[1])/2+.01),(b[0]-a[0]+.06,W-.36,.06),p,.025)
    for k,(u,v) in enumerate(((P[0],P[1]),(P[2],P[3]))):
        for y in(-1,1):tube('pil',[(u[0],y*(W/2-(.06 if u[1]<Hb+.02 else .2)),u[1]),(v[0],y*(W/2-(.06 if v[1]<Hb+.02 else .2)),v[1])],.045,p,1)
    if kind in(1,3,0):
        for y in(-1,1):xm=(a[0]+b[0])/2;tube('pilB',[(xm,y*(W/2-.04),Hb),(xm,y*(W/2-.19),a[1]+.02)],.05,p if kind==3 else M['dark'],1)
    if kind==2:box('bed',(-h*.55,0,Hb+.004),(h*.78,W-.3,.02),M['dark'],0)
    if kind==3:box('panel',(-h*.33,0,1.75),(h*1.15,W-.12,1.1),p,.08)
    for x in(-h*.62,h*.64):
        for y in(-1,1):cyl('ty',(x,y*(W/2-.2),.34),(x,y*(W/2+.015),.34),.34,M['tyre'],20,.03);cyl('ri',(x,y*(W/2-.1),.34),(x,y*(W/2+.022),.34),.22,M['rimc'],14)
    for y in(-1,1):box('hl',(h-.09,y*(W/2-.27),.72),(.16,.38,.13),M['head'],.03);box('tl',(-h+.02,y*(W/2-.2),.82),(.07,.3,.15),M['lampr'],.02)
def trailer(M,col=(.78,.79,.8),stripe=None):
    """53 ft van; kingpin at x=0, body runs to -x"""
    p=mat('TrP',col,.1,.38);box('van',(-7.25,0,2.6),(16.15,2.59,2.85),p,.03)
    for i in range(27):
        x=-15.1+i*.6
        for y in(-1,1):box('rib',(x,y*1.297,2.6),(.05,.012,2.7),p,0)
    if stripe:
        q=mat('TrS',stripe,.1,.4)
        for y in(-1,1):box('st',(-7.25,y*1.306,3.2),(10,.006,.75),q,0)
    box('rail',(-7.25,0,1.2),(16.1,2.55,.1),M['steel'],.01)
    for x in(-11.6,-12.85):
        for y in(-1,1):cyl('ty',(x,y*.62,.5),(x,y*1.24,.5),.5,M['tyre'],28,.04);cyl('ri',(x,y*1.0,.5),(x,y*1.246,.5),.28,M['rimc'],20)
        cyl('ax',(x,-1,.5),(x,1,.5),.07,M['dark'],10)
    box('bog',(-12.2,0,.95),(2.6,1.1,.35),M['dark'],.02);box('dor',(-15.34,0,2.6),(.02,2.4,2.65),p,.01)
    for y in(-.62,-.1,.1,.62):cyl('bar',(-15.37,y,1.3),(-15.37,y,3.95),.022,M['steel'],8)
    for y in(-1,1):box('leg',(-2.4,y*.75,.62),(.12,.12,1.1),M['steel'],0);box('sk',(-7.0,y*1.24,.82),(6.4,.03,.75),p,.01);box('tl',(-15.36,y*1.1,1.18),(.04,.3,.1),M['lampr'],0)
    box('icc',(-15.25,0,.56),(.1,2.2,.1),M['steel'],0)
def contmesh(M,col,L=12.19):
    g=G('ContP');u=g.n('TexCoord').outputs['Object'];s=g.n('SeparateXYZ');g.l(u,s.inputs[0]);f=g.m('PINGPONG',s.outputs[0],.14);c=g.mix(g.rng(g.noise(1.1,u,6),.55,.8,0,.6),col,tuple(q*.45+.03 for q in col));pm=g.out(c,.5,g.rng(f,.03,.11),.9,.035)
    box('c',(0,0,1.3),(L,2.44,2.59),pm,0)
    for x in(-1,1):
        for y in(-1,1):box('p',(x*(L/2-.07),y*1.17,1.3),(.18,.14,2.61),mat('Cp',tuple(q*.8 for q in col),0,.5),0)
    for y in(-.55,-.15,.15,.55):cyl('b',(L/2+.02,y,.1),(L/2+.02,y,2.5),.022,M['steel'],6)
def chassis(M):
    for y in(-.45,.45):box('b',(-5.6,y,1.18),(12.6,.16,.32),M['red'],0)
    for x in(-10.2,-11.45):
        for y in(-1,1):cyl('ty',(x,y*.62,.5),(x,y*1.24,.5),.5,M['tyre'],24,.04);cyl('ri',(x,y,.5),(x,y*1.246,.5),.28,M['whitep'],16)
    for x in(.3,-5.6,-11.8):box('x',(x,0,1.25),(.16,2.4,.2),M['red'],0)
    for y in(-1,1):box('leg',(-2.6,y*.7,.6),(.12,.12,1.1),M['red'],0)
def crane(M):
    """ship-to-shore gantry: rails along x, boom reaches to -y"""
    b=M['blue'];w=M['whitep'];B_=lambda c,s,m=b:box('q',c,s,m,.05)
    for x in(-9,9):
        for y in(0,18):B_((x,y,21),(1.3,1.5,42));B_((x,y,1.1),(5.5,1.4,1.2),M['yel'])
        B_((x,9,14),(1,18,1.5));B_((x,9,41.5),(1.2,20,1.7));tube('d',[(x,.3,14.5),(x,17.7,40.5)],.42,b,2)
        tube('m',[(x,2,42),(x*.45,2,66)],.6,b,2);tube('m2',[(x*.45,2,66),(x,18,42)],.4,b,2)
    for y,z in((0,14),(18,14),(0,41.5),(18,41.5)):B_((0,y,z),(18,1.1,1.4))
    for x in(-3.2,3.2):
        B_((x,-8,43.5),(1,76,2.0));tube('s',[(x*1.2,2,66),(x,-42,44.6)],.17,b,1);tube('s',[(x*1.2,2,66),(x,-22,44.6)],.17,b,1);tube('s',[(x*1.2,2,66),(x,29,44.6)],.17,b,1)
    B_((0,2,66),(9,1,1));B_((0,22,47.2),(8,13,5),w);B_((0,-24,42),(7.5,6,1),M['yel']);B_((3.4,-20.5,40),(2,2.6,2.6),w);B_((0,-24,24),(12.2,2.4,.5),M['yel'])
    for x in(-5.5,5.5):
        for y in(-1,1):tube('w',[(x*.5,-24+y,41.6),(x,-24+y,24.2)],.04,M['dark'],0)
def rtg(M):
    y=M['yel']
    for x in(-6,6):
        for a in(-12.5,12.5):box('l',(x,a,10),(1,.9,18),y,.05);box('w',(x,a,.8),(1.6,.8,1.5),M['tyre'],.2)
    for x in(-5,5):box('t',(x,0,19.4),(1.1,26,1.6),y,.05)
    for a in(-12.5,12.5):box('b',(0,a,2),(12,.8,1),y,.05)
    box('tr',(0,3,20.8),(9,4,1.4),M['whitep'],.05);box('cab',(3.6,3,17),(1.8,2,2.2),M['glassd'],.05);box('sp',(0,3,11),(12.2,2.4,.45),M['red'],.02)
    for x in(-4,4):tube('c',[(x,3,19),(x,3,11)],.05,M['dark'],0)
def ship(M,C,hull=(.018,.045,.10)):
    """container ship along x, 230 m"""
    h=mat('Hull',hull,0,.5);S=[];rb=mat('Boot',(.28,.03,.02),0,.6)
    def sec(x,z0,z1,w):return [(x,-w/2,z1),(x,-w/2*.98,z0+3),(x,-w/2*.8,z0),(x,w/2*.8,z0),(x,w/2*.98,z0+3),(x,w/2,z1)]
    for x,w,z1 in((-115,24,15),(-108,32,14),(-70,34,13.5),(60,34,13.5),(85,30,14.5),(102,17,17),(113,5,19),(117,.8,19.6)):S.append(sec(x+(2 if x>90 else 0),-3,z1,w))
    loft('hull',S,h,angle=30);loft('boot',[[(p[0]-(1 if p[0]>80 else 0),p[1]*1.004,min(p[2],1.4)) for p in s] for s in S],rb,angle=30)
    W=M['whitep'];box('sup',(-82,0,26),(13,31,27),W,.2)
    for k in range(7):box('win',(-75.4,0,17+k*3),(.2,27,1.1),M['glassd'],0);box('dk',(-82,0,15.6+k*3),(14.2,33,.25),W,0)
    box('br',(-81,0,41.5),(10,38,3.2),W,.2);box('brw',(-75.9,0,41.9),(.3,37,1.5),M['glassd'],0);cyl('fun',(-97,0,14),(-97,0,40),4,h,24);cyl('mast',(-81,0,43),(-81,0,55),.35,W,10)
    P=[[] for _ in C];q=random.Random(5)
    for b in range(11):
        x=-60+b*13.0
        for r in range(12):
            for t in range(q.choice((4,5,5,6)) if b<9 else 3):
                if b>8 and abs(r-5.5)>4.6-(b-8)*1.3:continue
                P[q.randrange(len(C))].append((x,(r-5.5)*2.52,13.8+t*2.62))
    return P
def house(M,c,rc,k=0):
    w=mat('HW',c,0,.85);r=mat('HR',rc,0,.95);box('b',(0,0,1.6),(13,8.5,4.4),w,0);ext('r',[(-5,3.7),(0,6.9),(5,3.7)],-7,7,r,.02,'x');box('g',(8.6,-1,1.3),(5.6,7,3.4),w,0);ext('gr',[(-4.7,2.9),(-1,5.0),(2.9,2.9)],5.7,11.9,r,.02,'x')
    box('gd',(8.6,-4.53,1.1),(4.6,.08,2.3),M['whitep'],0);box('dr',(1,-4.28,1.0),(1.1,.08,2.2),M['red'] if k else M['dark'],0)
    for x in(-4.6,-1.6,4.2):box('wf',(x,-4.27,1.7),(1.9,.08,1.5),M['whitep'],0);box('wn',(x,-4.31,1.7),(1.6,.08,1.25),M['glassd'],0);box('wb',(x,4.28,1.7),(1.6,.08,1.25),M['glassd'],0)
    box('ch',(-4,1.5,6.3),(1,1,2.4),M['bark'],0)
def lamp(M):
    tube('p',[(0,0,0),(0,0,9),(.6,0,9.7),(2.6,0,9.9)],.085,M['steel'],2);box('h',(2.8,0,9.85),(.8,.3,.12),M['steel'],.03);box('l',(2.8,0,9.78),(.6,.22,.03),M['head'],0)
def signal(M,green=True):
    """mast arm reaching +x over the road; faces -y"""
    cyl('p',(0,0,0),(0,0,7),.15,M['steel'],12);tube('a',[(0,0,6.2),(1,0,6.5),(11,0,6.75)],.09,M['steel'],2)
    for x in(4,7.4,10.8):
        box('h',(x,-.12,6.45),(.42,.28,1.25),M['dark'],.04)
        for k,(z) in enumerate((6.85,6.45,6.05)):cyl('l',(x,-.27,z),(x,-.31,z),.15,(M['lampr'] if k==0 and not green else M['lampg'] if k==2 and green else M['tyre']),14)
    box('ph',(.0,-.25,3),(.4,.25,.8),M['dark'],.03);box('sign',(2.1,-.1,6.95),(2.4,.04,.5),M['signg'],0)
def excav(M):
    y=M['yel'];d=M['dark']
    for s in(-1,1):ext('tr',rpoly([(-2.4,.1),(-2.6,.55),(-2.2,1.05),(2.2,1.05),(2.6,.55),(2.4,.1)],.2,3),s*1.35-.35,s*1.35+.35,d,.03)
    box('bd',(-.7,0,2),(3.9,2.8,1.4),y,.12);box('cab',(1.1,.85,2.55),(1.7,1.05,1.75),M['glassd'],.08);box('cr',(1.1,.85,3.46),(1.8,1.12,.1),y,.03);box('cw',(-2.6,0,2),(.9,2.9,1.5),d,.2)
    ext('boom',[(.8,2.0),(3.4,5.4),(6.5,4.7),(6.5,4.2),(3.7,4.7),(1.4,1.8)],-.55,-.1,y,.04);ext('stick',[(6.1,5.1),(6.8,4.8),(6.5,1.6),(6.1,1.6)],-.5,-.15,y,.03);ext('bkt',rpoly([(5.7,1.7),(6.8,1.8),(6.6,.5),(5.5,.3),(5.0,.9)],.15,3),-1,.3,d,.03);cyl('ram',(1.7,-.33,2.0),(3.3,-.33,4.5),.1,M['steel'],10)
def logs(M,n=7,L=11,r=.27,seed=1,rows=6):
    """log pile, axis x"""
    q=random.Random(seed);z=r
    for k in range(rows):
        for i in range(n-(k%2 if rows<4 else k)):
            y=(i-(n-(k%2 if rows<4 else k)-1)/2)*r*2.06;rr_=r*q.uniform(.82,1.08);l=L*q.uniform(.9,1.03);dx=q.uniform(-.3,.3);cyl('lg',(-l/2+dx,y,z),(l/2+dx,y+q.uniform(-.06,.06),z),rr_,M['bark'],12,.01)
            for s in(-1,1):cyl('le',(s*l/2+dx,y,z),(s*(l/2+.012)+dx,y,z),rr_*.92,M['logend'],12,.001)
        z+=r*1.78
def logtrailer(M):
    box('b',(-5.6,0,1.12),(12.4,.5,.35),M['dark'],.02)
    for x in(-1.2,-4.6,-7.4,-10.6):
        box('bk',(x,0,1.36),(.22,2.5,.18),M['red'],.01)
        for y in(-1,1):box('st',(x,y*1.2,2.5),(.14,.1,2.3),M['red'],.01)
    for x in(-9.8,-11.1):
        for y in(-1,1):cyl('ty',(x,y*.62,.5),(x,y*1.24,.5),.5,M['tyre'],26,.04);cyl('ri',(x,y,.5),(x,y*1.246,.5),.28,M['rimc'],16)
    q=random.Random(3);z=1.72
    for k in range(6):
        n=6-(k%2)
        if k==5:n=3
        for i in range(n):
            r=.21*q.uniform(.85,1.05);y=(i-(n-1)/2)*.43;cyl('lg',(-11.8+q.uniform(-.4,.4),y,z),(.1+q.uniform(-.3,.3),y,z),r,M['bark'],12,.01);cyl('le',(-11.9,y,z),(-12.3,y,z),r*.95,M['logend'],12,.001)
        z+=.37
def truck(paint=None,n='Truck'):
    old=set(bpy.data.objects);bpy.ops.import_scene.gltf(filepath='../red-truck/red_truck.glb');L=[o for o in bpy.data.objects if o not in old];bpy.ops.object.select_all(action='DESELECT')
    for o in L:o.select_set(True)
    bpy.context.view_layer.objects.active=[o for o in L if o.type=='MESH'][0];bpy.ops.object.parent_clear(type='CLEAR_KEEP_TRANSFORM')
    for o in L:
        if o.type!='MESH':bpy.data.objects.remove(o)
    bpy.ops.object.join();o=bpy.context.view_layer.objects.active;bpy.ops.object.transform_apply(location=True,rotation=True,scale=True)
    if paint:
        for s in o.material_slots:
            if s.material.name.startswith(('CandyRed','RedTrim')):s.material=s.material.copy();p=s.material.node_tree.nodes['Principled BSDF'].inputs['Base Color'];[s.material.node_tree.links.remove(l) for l in list(p.links)];p.default_value=(*paint,1)
    import kit
    if kit.LIB is None:kit.LIB=bpy.data.collections.new('LIB');bpy.context.scene.collection.children.link(kit.LIB)
    for c in list(o.users_collection):c.objects.unlink(o)
    kit.LIB.objects.link(o);o.name=n;return o
