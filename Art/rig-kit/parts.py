"""Small-parts library: every truck, trailer and load is dressed from these pieces."""
import sys,os;sys.path.insert(0,os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','red-truck'))
from lib import *;import lib,random
import truck as T0,red
from mathutils import Quaternion
RG=random.Random(7)
m={}
def dusty(k,col,top,amt):
    """road dust: strongest near the ground, broken up by noise"""
    x=m[k];t=x.node_tree;b=t.nodes['Principled BSDF'];N=t.nodes.new;L=t.links.new
    g=N('ShaderNodeNewGeometry');s=N('ShaderNodeSeparateXYZ');L(g.outputs['Position'],s.inputs[0]);r=N('ShaderNodeMapRange');r.inputs[1].default_value=.05;r.inputs[2].default_value=top;r.inputs[3].default_value=1;r.inputs[4].default_value=0;L(s.outputs[2],r.inputs[0])
    n=N('ShaderNodeTexNoise');n.inputs['Scale'].default_value=5;n.inputs['Detail'].default_value=9;L(g.outputs['Position'],n.inputs['Vector']);q=N('ShaderNodeMath');q.operation='MULTIPLY';L(r.outputs[0],q.inputs[0]);L(n.outputs[0],q.inputs[1]);a=N('ShaderNodeMath');a.operation='MULTIPLY';a.inputs[1].default_value=amt*2;a.use_clamp=True;L(q.outputs[0],a.inputs[0])
    mx=N('ShaderNodeMix');mx.data_type='RGBA';L(a.outputs[0],mx.inputs[0]);src=b.inputs['Base Color']
    if src.links:L(src.links[0].from_socket,mx.inputs[6])
    else:mx.inputs[6].default_value=src.default_value
    mx.inputs[7].default_value=(*col,1);L(mx.outputs[2],src)
    mr=N('ShaderNodeMix');L(a.outputs[0],mr.inputs[0]);mr.inputs[2].default_value=b.inputs['Roughness'].default_value;mr.inputs[3].default_value=.85;L(mr.outputs[0],b.inputs['Roughness'])
def bumpy(k,scale,st,d=.002,stretch=None,rough=None):
    x=m[k];t=x.node_tree;b=t.nodes['Principled BSDF'];n=t.nodes.new('ShaderNodeTexNoise');n.inputs['Scale'].default_value=scale;n.inputs['Detail'].default_value=6;g=t.nodes.new('ShaderNodeTexCoord');mp=t.nodes.new('ShaderNodeMapping');mp.inputs['Scale'].default_value=stretch or (1,1,1);t.links.new(g.outputs['Object'],mp.inputs[0]);t.links.new(mp.outputs[0],n.inputs['Vector'])
    if d:u=t.nodes.new('ShaderNodeBump');u.inputs['Strength'].default_value=st;u.inputs['Distance'].default_value=d;t.links.new(n.outputs[0],u.inputs['Height']);t.links.new(u.outputs[0],b.inputs['Normal'])
    if rough:r=t.nodes.new('ShaderNodeMapRange');r.inputs[1].default_value=.3;r.inputs[2].default_value=.7;r.inputs[3].default_value=rough[0];r.inputs[4].default_value=rough[1];t.links.new(n.outputs[0],r.inputs[0]);t.links.new(r.outputs[0],b.inputs['Roughness'])
def wood(k):
    x=m[k];t=x.node_tree;b=t.nodes['Principled BSDF'];g=t.nodes.new('ShaderNodeTexCoord');mp=t.nodes.new('ShaderNodeMapping');mp.inputs['Scale'].default_value=(1.2,22,22);n=t.nodes.new('ShaderNodeTexNoise');n.inputs['Scale'].default_value=2;n.inputs['Detail'].default_value=8;r=t.nodes.new('ShaderNodeValToRGB');r.color_ramp.elements[0].color=(.07,.045,.028,1);r.color_ramp.elements[1].color=(.36,.25,.15,1);r.color_ramp.elements[0].position=.3;r.color_ramp.elements[1].position=.7
    t.links.new(g.outputs['Object'],mp.inputs[0]);t.links.new(mp.outputs[0],n.inputs['Vector']);t.links.new(n.outputs[0],r.inputs[0]);t.links.new(r.outputs[0],b.inputs['Base Color'])
def mats():
    red.tex2();m.update(red.M());A=mat
    m['paint']=A('Paint',(.012,.012,.014),.25,.28,1);m['acc']=A('Accent',(.62,.10,.012),.0,.3,.8);m['acc2']=A('Accent2',(.75,.75,.74),0,.3,.8)
    m['chrome']=A('Chrome',(.80,.81,.82),1,.07);m['alu']=A('Aluminium',(.62,.63,.64),1,.24);m['alud']=A('AluDeck',(.50,.51,.52),1,.42);m['galv']=A('Galvanised',(.36,.37,.38),.85,.5);m['stain']=A('Stainless',(.66,.66,.65),1,.17)
    m['frame']=A('FramePaint',(.018,.018,.019),.1,.48);m['iron']=A('CastIron',(.035,.034,.033),.6,.6);m['rust']=A('Rust',(.17,.065,.028),.2,.85);m['wood']=A('DeckWood',(.25,.17,.1),0,.8);wood('wood')
    m['rubber']=A('Rubber',(.016,.016,.0165),0,.78);m['ruba']=A('RubberTrim',(.01,.01,.01),0,.55)
    m['glass']=A('Glass',(.02,.027,.028),0,.03,0,alpha=.62);m['ws']=A('WindshieldGlass',(.03,.045,.045),0,.02,0,alpha=.42);m['tint']=A('SleeperGlass',(.006,.007,.008),0,.03)
    m['int']=A('Interior',(.045,.042,.04),0,.8);m['seat']=A('Seat',(.07,.045,.03),0,.55);m['dash']=A('Dash',(.02,.02,.021),0,.6)
    m['amber']=A('Amber',(.85,.20,.01),0,.12,1,(1,.25,.01),.5);m['redl']=A('RedLens',(.55,.008,.006),0,.12,1,(1,.02,.01),.25);m['melon']=A('Watermelon',(.80,.30,.26),0,.12,1,(1,.15,.08),.25);m['clearl']=A('ClearLens',(.6,.62,.64),.3,.08,1);m['bulb']=A('Bulb',(.9,.92,.95),1,.08);m['head']=A('HeadlampGlow',(1,1,1),0,.3,0,(1,.95,.85),1.6)
    m['tred']=A('TapeRed',(.50,.012,.012),0,.35,.3);m['twht']=A('TapeWhite',(.78,.78,.76),0,.35,.3);m['yel']=A('SafetyYellow',(.80,.42,.01),0,.4,.4);m['org']=A('Orange',(.85,.16,.01),0,.45)
    m['hr']=A('AirRed',(.45,.012,.01),0,.35);m['hb']=A('AirBlue',(.01,.05,.35),0,.35);m['hg']=A('ElecGreen',(.012,.22,.05),0,.35);m['whitep']=A('WhitePaint',(.78,.78,.77),0,.32,.6);m['decalk']=A('DecalBlack',(.008,.008,.008),0,.4);m['decalw']=A('DecalWhite',(.85,.85,.84),0,.4)
    m['strap']=A('Strap',(.75,.36,.01),0,.8);m['plate']=A('LicensePlate',(.65,.68,.70),0,.4)
    bumpy('rubber',60,.25,.002);bumpy('iron',40,.5,.003);bumpy('alud',18,.12,.001,(1,30,30),(.32,.55));bumpy('stain',10,0,0,(1,40,1),(.12,.24));bumpy('galv',14,.1,.001,None,(.4,.62));bumpy('rust',14,.5,.006);bumpy('seat',30,.2,.002)
    D=(.20,.16,.12)
    for k,t,a in(('rubber',.9,.30),('frame',1.05,.5),('iron',1.0,.55),('ruba',.8,.3),('galv',1.0,.35),('gasket',.8,.4),('steel',.9,.3)):dusty(k,D,t,a)
    return m
def hexcol(h):return tuple((c/12.92 if c<=.04045 else ((c+.055)/1.055)**2.4) for c in (int(h.lstrip('#')[i:i+2],16)/255 for i in(0,2,4)))
def recol(k,n,c,**kw):x=mat(n,hexcol(c) if isinstance(c,str) else c,*kw.get('p',(.15,.26,1)));m[k]=x;return x
# ---------------------------------------------------------------- prototypes: built once, placed many times
PR={}
def join(name,objs):
    bpy.context.view_layer.update();bpy.ops.object.select_all(action='DESELECT')
    for o in objs:o.select_set(True)
    bpy.context.view_layer.objects.active=objs[0];bpy.ops.object.convert(target='MESH')
    if len(objs)>1:bpy.ops.object.join()
    o=bpy.context.view_layer.objects.active;o.name=name;return o
def proto(name,fn,*a):
    if name in PR:return PR[name]
    old=lib.COL;c=bpy.data.collections.new('P_'+name);bpy.context.scene.collection.children.link(c);lib.COL=c;fn(*a);o=join('proto_'+name,list(c.objects));PR[name]=o.data;bpy.data.objects.remove(o);bpy.data.collections.remove(c);lib.COL=old;return PR[name]
def put(name,loc,d=(0,0,1),roll=0,s=1,up=None):
    """place a prototype whose outward direction is local +Z"""
    o=bpy.data.objects.new(name,PR[name]);lib.COL.objects.link(o);d=V(d).normalized()
    if up is not None:
        u=V(up);xa=u.cross(d).normalized();ya=d.cross(xa);q=Matrix((xa,ya,d)).transposed().to_quaternion()
    else:q=V((0,0,1)).rotation_difference(d)
    o.matrix_world=Matrix.Translation(loc)@q.to_matrix().to_4x4()@Matrix.Rotation(roll,4,'Z')@Matrix.Diagonal((*((s,)*3 if not isinstance(s,tuple) else s),1));return o
def puts(name,loc,rz=0,s=(1,1,1)):
    o=bpy.data.objects.new(name,PR[name]);lib.COL.objects.link(o);o.matrix_world=Matrix.Translation(loc)@Matrix.Rotation(rz,4,'Z')@Matrix.Diagonal((*s,1));return o
def row(name,a,b,step,d,ends=True,**k):
    a,b=V(a),V(b);n=max(1,round((b-a).length/step))
    for i in range(n+1):
        if ends or 0<i<n:put(name,a+(b-a)*i/n,d,**k)
def text(t,loc,size,mt,x,up,ext_=.0008,align='CENTER',bold=0,font=None):
    """flat lettering; x = reading direction, up = letter up"""
    c=bpy.data.curves.new('txt','FONT');c.body=t;c.size=size;c.align_x=align;c.align_y='CENTER';c.extrude=ext_;c.offset=bold;c.resolution_u=3
    if FONT:c.font=FONT
    o=bpy.data.objects.new('txt',c);lib.COL.objects.link(o);x=V(x).normalized();u=V(up).normalized();o.matrix_world=Matrix.Translation(loc)@Matrix((x,u,x.cross(u))).transposed().to_4x4();c.materials.append(mt);return o
FONT=None
def loadfont():
    global FONT;import glob
    f=[p for p in glob.glob('/usr/share/fonts/**/*.ttf',recursive=True) if 'Bold' in p and 'Sans' in p and 'Mono' not in p and 'Oblique' not in p and 'Italic' not in p]
    if f:FONT=bpy.data.fonts.load(sorted(f)[0])
def cbox(n,a,b,mt,bev=.004,seg=2):
    a,b=V(a),V(b);return box(n,(a+b)/2,tuple(abs(q) for q in(b-a)),mt,bev,seg=seg)
def ring(n,r,w,h,loc,ax,mt,seg=32):return lathe(n,[(r-w,0),(r-w,h),(r,h),(r,0)],loc,ax,mt,seg)
# ---------------------------------------------------------------- the small parts
def P_():
    C,G=m['chrome'],m['ruba']
    def bolt():lathe('b',[(.016,0),(.016,.003),(.0125,.0035)],(0,0,0),(0,0,1),m['galv'],16);lathe('b',[(.0115,.003),(.0115,.011),(.009,.013),(0,.013)],(0,0,0),(0,0,1),m['galv'],6,20)
    proto('bolt',bolt)
    proto('rivet',lambda:lathe('r',[(.0065,0),(.006,.002),(.003,.0035),(0,.0038)],(0,0,0),(0,0,1),m['alu'],8,60))
    proto('rivetp',lambda:lathe('r',[(.0065,0),(.006,.002),(.003,.0035),(0,.0038)],(0,0,0),(0,0,1),m['paint'],8,60))
    def bullet(l):
        lathe('b',[(.031,0),(.031,.010),(.027,.014),(.0245,.014)],(0,0,0),(0,0,1),C,24);lathe('l',[(.0245,.012),(.024,.024),(.019,.037),(.010,.044),(0,.046)],(0,0,0),(0,0,1),l,24,70)
    proto('bullet',bullet,m['amber']);proto('bulletr',bullet,m['redl'])
    def flat(l,r=.026,hood=False):
        lathe('g',[(r+.011,0),(r+.011,.006),(r+.005,.010),(r,.009)],(0,0,0),(0,0,1),G,24)
        lathe('l',[(r,.004),(r-.001,.011),(r*.7,.016),(0,.018)],(0,0,0),(0,0,1),l,24,70)
        for i in range(6):a=i*math.pi/3;lathe('d',[(.0045,0),(.003,.004),(0,.005)],(r*.55*math.cos(a),r*.55*math.sin(a),.0155),(0,0,1),m['bulb'],8)
    proto('mark',flat,m['amber']);proto('markr',flat,m['redl'])
    def oval(l):
        for w,h,z0,z1,mt in((.105,.048,0,.012,C),(.092,.036,.008,.018,l)):ext('o',rpoly([(-w/2,-h/2),(w/2,-h/2),(w/2,h/2),(-w/2,h/2)],h*.49,6),z0,z1,mt,.003,'z')
        for i in range(5):lathe('d',[(.004,0),(0,.003)],((i-2)*.016,0,.018),(0,0,1),m['bulb'],8)
    proto('oval',oval,m['amber']);proto('ovalr',oval,m['redl'])
    def stop4():
        lathe('g',[(.068,0),(.068,.008),(.060,.014),(.052,.012)],(0,0,0),(0,0,1),G,36);lathe('l',[(.052,.006),(.051,.016),(.047,.020),(.0,.023)],(0,0,0),(0,0,1),m['redl'],36,60)
        for r,n in((.036,12),(.018,6),(0,1)):
            for i in range(n):a=2*math.pi*i/n;lathe('d',[(.0055,0),(.004,.0035),(0,.0045)],(r*math.cos(a),r*math.sin(a),.0205),(0,0,1),m['bulb'],8)
    proto('stop4',stop4)
    def back4():lathe('g',[(.068,0),(.068,.008),(.060,.014),(.052,.012)],(0,0,0),(0,0,1),G,36);lathe('l',[(.052,.006),(.051,.016),(.047,.020),(.0,.023)],(0,0,0),(0,0,1),m['clearl'],36,60)
    proto('back4',back4)
    def work():
        cbox('w',(-.055,-.055,.02),(.055,.055,.075),m['black'],.01);cbox('l',(-.045,-.045,.072),(.045,.045,.079),m['clearl'],.004)
        for i in(-1,1):
            for j in(-1,1):lathe('d',[(.016,0),(.006,-.004),(.004,.002),(0,.003)],(i*.021,j*.021,.080),(0,0,1),m['bulb'],14)
        for k in range(5):cbox('f',(-.05,-.05+k*.022,.0),(.05,-.044+k*.022,.022),m['black'],0)
        tube('u',[(-.066,0,.045),(-.066,-.075,.045),(.066,-.075,.045),(.066,0,.045)],.005,m['steel'],3)
    proto('work',work)
    def latch():      # recessed paddle latch
        ext('p',rpoly([(-.055,-.075),(.055,-.075),(.055,.075),(-.055,.075)],.016,4),0,.004,C,.002,'z');ext('d',rpoly([(-.040,-.060),(.040,-.060),(.040,.060),(-.040,.060)],.012,4),.003,.0048,m['gasket'],0,'z');ext('h',rpoly([(-.034,-.05),(.034,-.05),(.034,.035),(-.034,.035)],.01,4),.004,.014,C,.004,'z');lathe('k',[(.009,0),(.009,.004),(0,.004)],(0,.047,.0045),(0,0,1),C,14)
    proto('latch',latch)
    def hinge():cbox('a',(-.03,-.045,0),(.03,.045,.006),m['stain'],.002);cyl('p',(0,-.05,.008),(0,.05,.008),.008,m['stain'],12);[lathe('s',[(.005,0),(.004,.003),(0,.003)],(x,y,.006),(0,0,1),C,8) for x in(-.02,.02) for y in(-.03,.03)]
    proto('hinge',hinge)
    def thook():      # rubber hood latch
        tube('t',[(0,-.05,.012),(0,.05,.012)],.008,G,3);cbox('a',(-.018,.045,0),(.018,.07,.022),m['steel'],.003);cbox('b',(-.018,-.07,0),(.018,-.045,.016),m['steel'],.003)
    proto('thook',thook)
    def winch():      # strap winch under the deck rail; +Z = outward, +Y = up
        for x in(-.075,.075):cbox('s',(x-.005,-.13,-.10),(x+.005,.0,.02),m['frame'],.002)
        cyl('d',(-.07,-.075,-.04),(.07,-.075,-.04),.026,m['galv'],16);cyl('e',(.08,-.075,-.04),(.125,-.075,-.04),.034,m['galv'],16)
        cyl('r',(-.094,-.075,-.04),(-.081,-.075,-.04),.045,m['galv'],14);cyl('st',(-.055,-.075,-.04),(.055,-.075,-.04),.038,m['strap'],18)
    proto('winch',winch)
    def link():
        a=.030;r=.017;P=[(r*math.cos(t),(a if math.sin(t)>=0 else -a)*.5+r*math.sin(t),0) for t in[2*math.pi*i/16 for i in range(17)]];tube('l',P,.0062,m['galv'],2)
    proto('link',link)
    def nut():lathe('n',[(.021,0),(.021,.018),(.017,.022),(.016,.050),(.010,.058),(0,.060)],(0,0,0),(0,0,1),C,6,25)
    proto('nutc',nut)
    def spike():lathe('n',[(.020,0),(.020,.02),(.013,.045),(.003,.085),(0,.086)],(0,0,0),(0,0,1),C,12,50)
    proto('nuts',spike)
    proto('nutt',lambda:lathe('n',[(.0235,0),(.0235,.012),(.0205,.016),(.0205,.135),(.0185,.139),(0,.139)],(0,0,0),(0,0,1),C,28,40))
    def melon():
        lathe('b',[(.050,0),(.050,.008),(.045,.013),(.040,.010)],(0,0,0),(0,0,1),C,32);lathe('l',[(.040,.006),(.038,.014),(.028,.021),(0,.025)],(0,0,0),(0,0,1),m['melon'],28,60)
        for r_,n in((.027,8),(.012,4)):
            for i in range(n):a=2*math.pi*i/n;lathe('d',[(.0055,0),(0,.004)],(r_*math.cos(a),r_*math.sin(a),.020),(0,0,1),m['bulb'],8)
    proto('melon',melon)
    def glad(c):cyl('g',(0,0,0),(0,0,.03),.02,m['steel'],14);lathe('h',[(.03,.03),(.034,.04),(.034,.055),(.02,.065),(0,.066)],(0,0,0),(0,0,1),c,20);cbox('t',(-.012,.0,.045),(.012,.075,.062),c,.005)
    proto('gladr',glad,m['hr']);proto('gladb',glad,m['hb'])
    proto('zerk',lambda:lathe('z',[(.006,0),(.006,.006),(.003,.008),(.0045,.012),(0,.014)],(0,0,0),(0,0,1),m['yel'],8))
def chain(a,b,sag=0,step=.047):
    a,b=V(a),V(b);n=max(2,int((b-a).length/step));pt=lambda t:a+(b-a)*t-V((0,0,sag*4*t*(1-t)))
    for i in range(n):
        p,q=pt(i/n),pt((i+1)/n);d=(q-p).normalized();o=bpy.data.objects.new('link',PR['link']);lib.COL.objects.link(o);qz=V((0,1,0)).rotation_difference(d);o.matrix_world=Matrix.Translation((p+q)/2)@qz.to_matrix().to_4x4()@Matrix.Rotation(math.pi/2*(i%2)+.2,4,'Y')
def binder(p,d):
    """ratchet load binder"""
    p,d=V(p),V(d).normalized();n=d.orthogonal().normalized();cyl('bd',p-d*.13,p+d*.13,.022,m['yel'],14)
    for s in(-1,1):cyl('bs',p+d*s*.12,p+d*s*.24,.012,m['galv'],10);tube('bh',[p+d*s*.24,p+d*s*.27+n*.02,p+d*s*.30,p+d*s*.29-n*.02],.009,m['galv'],2)
    cyl('br',p-d*.025,p+d*.025,.036,m['iron'],16);u=(V((0,0,1))-d*d.z).normalized();cyl('hn',p,p+u*.05+d*.30,.012,m['yel'],10);cyl('hg',p+u*.04+d*.22,p+u*.055+d*.34,.016,m['ruba'],10)
def tape(a,b,n,h=.05,up=(0,0,1),off=.002):
    """DOT conspicuity tape: 11 in red, 7 in white"""
    a,b,n,up=V(a),V(b),V(n).normalized(),V(up);L=(b-a).length;d=(b-a)/L;p=0;k=0
    while p<L-.02:
        w=min((.279,.178)[k%2],L-p);q=[a+d*p+n*off-up*h/2,a+d*(p+w-.002)+n*off-up*h/2,a+d*(p+w-.002)+n*off+up*h/2,a+d*p+n*off+up*h/2];obj('Tape',q,[(0,1,2,3)],m['tred' if k%2==0 else 'twht'],False);p+=w;k+=1
def coil(a,b,r,turns,mt,sag=.25,rad=.0085):
    """coiled air line hanging between two points"""
    a,b=V(a),V(b);P=[];n=turns*12;d0=(b-a).normalized();u=d0.cross(V((0,0,1))).normalized()
    for i in range(n+1):
        t=i/n;c=a+(b-a)*t-V((0,0,sag*4*t*(1-t)));w=min(1,t*9,(1-t)*9);d=((b-a)-V((0,0,sag*4*(1-2*t)))).normalized();v=u.cross(d);an=2*math.pi*turns*t;P.append(c+(u*math.cos(an)+v*math.sin(an))*r*w)
    tube('Coil',P,rad,mt,2)
def flap(x,y,z1,w,h,txt=None,face=-1):
    """mud flap with bracket, bolts, weight and lettering"""
    cbox('Flap',(x-.006,y-w/2,z1-h),(x+.006,y+w/2,z1),m['ruba'],.003);cbox('FlapBr',(x-.012,y-w/2,z1-.035),(x+.012,y+w/2,z1+.005),m['stain'],.003);cbox('FlapW',(x-.011,y-w/2+.01,z1-h+.0),(x+.011,y+w/2-.01,z1-h+.07),m['stain'],.004)
    for i in range(4):put('bolt',(x+face*.012,y-w/2+w*(i+.5)/4,z1-.016),(face,0,0),s=.8)
    if txt:text(txt,(x+face*.0075,y,z1-h*.45),.075,m['decalw'],(0,face,0),(0,0,1))
# ---------------------------------------------------------------- wheels
def wheel_front(style='alu',sp=False):
    H=m['alu'] if style=='alu' else m['black'];C=m['chrome'];L=lambda n,p,mm,sg=64,an=30:lathe(n,p,(0,0,0),(0,0,1),mm,sg,an);d=-.03
    L('rim',[(.300,-.24),(.262,-.20),(.262,d-.03),(.262,-.045),(.272,-.03),(.300,-.012),(.314,0),(.322,-.006),(.308,-.03)],H);_disc(H,d,.012);L('mid',[(.163,d+.012),(.155,d+.035),(0,d+.037)],H);_nuts(d+.030,.142,sp)
    if sp=='tube':L('hubp',[(.112,d+.03),(.112,d+.046),(.0,d+.05)],m['paint'],44);[put('bolt',(.093*math.cos(a),.093*math.sin(a),d+.046),s=.7) for a in[k*math.pi/3 for k in range(6)]];L('hubc',[(.060,d+.045),(.060,d+.085),(.052,d+.098),(0,d+.100)],C,36,40);L('hubr',[(.028,d+.099),(.026,d+.104),(0,d+.105)],m['paint'],24);_tyre('steer');return
    L('hub',[(.100,d+.030),(.100,d+.062),(.093,d+.074),(.086,d+.076)],C,40);L('cap',[(.086,d+.070),(.083,d+.088),(.060,d+.104),(.03,d+.112),(0,d+.114)],C,40,50);L('oil',[(.030,d+.111),(.026,d+.119),(0,d+.120)],m['redl'],20)
    _tyre('steer')
def _disc(H,d,rise):
    N=10;ro=.262;rh=.0325;rc=.206;vs=[];fs=[];w=2*math.pi/N
    def P(r,a,h):vs.append((r*math.cos(a),r*math.sin(a),h));return len(vs)-1
    for k in range(N):
        ac=w*(k+.5);A=[];O=[];I=[];BV=[]
        an=math.atan2(w/2*rc,ro-rc);am=math.pi-math.atan2(w/2*rc,rc-.160);TT=sorted([2*math.pi*j/20 for j in range(20)]+[an,am,2*math.pi-am,2*math.pi-an]);nT=len(TT)
        for t in TT:
            q=[]
            for rr_,hh in((rh,d+rise-.004),(rh+.005,d+rise)):px=rc+rr_*math.cos(t);py=rr_*math.sin(t);q.append(P(math.hypot(px,py),ac+math.atan2(py,px),hh))
            A.append(q[0]);BV.append(q[1]);px=rc+rh*math.cos(t);py=rh*math.sin(t);I.append(P(math.hypot(px,py),ac+math.atan2(py,px),d-.022))
            cx,cy=math.cos(t),math.sin(t);q=min(((ro-rc) if cx>0 else rc-.160)/max(abs(cx),1e-6),(w/2*rc)/max(abs(cy),1e-6));O.append(P(rc+q*cx,ac+q*cy/rc,d+(0 if rc+q*cx>.24 else rise)))
        for j in range(nT):i=(j+1)%nT;fs+=[(BV[j],BV[i],O[i],O[j]),(A[j],A[i],BV[i],BV[j]),(A[j],A[i],I[i],I[j])]
    obj('disc',vs,fs,H,angle=25);lathe('drum',[(.262,d-.04),(.21,d-.04),(.20,d-.028),(.1,d-.028)],(0,0,0),(0,0,1),m['iron'],40)
def _nuts(z,r,sp):
    for k in range(10):a=2*math.pi*k/10;put({'hex':'nutc','spike':'nuts','tube':'nutt'}[sp or 'hex'],(r*math.cos(a),r*math.sin(a),z))
def _tyre(kind):
    """axis +Z = outboard; centre plane sits inboard of the rim face"""
    w=.285 if kind=='steer' else .275;c=-.115 if kind=='steer' else -.125;h=w/2;r=.507;ri=.297;RB=m['rubber']
    sw=lambda s:[(ri,s*h*.76),(ri+.012,s*h*.86),(ri+.022,s*h*.90),(ri+.030,s*h*.885),(ri+.055,s*h*.96),(ri+.075,s*h),(ri+.079,s*(h+.0025)),(ri+.085,s*(h+.0025)),(ri+.089,s*h),(r-.098,s*h*.995),(r-.094,s*(h*.995+.003)),(r-.080,s*(h*.985+.003)),(r-.076,s*h*.98),(r-.035,s*h*.94),(r-.012,s*h*.86)]
    G=[-.58,-.2,.2,.58] if kind=='steer' else [-.36,0,.36];g=.05;tr=[]
    for q in G:tr+=[(r,(q-g)*h),(r-.013,(q-g*.6)*h),(r-.013,(q+g*.6)*h),(r,(q+g)*h)]
    p=sw(-1)+tr+sw(1)[::-1];lathe('Tyre',[(a,b+c) for a,b in p],(0,0,0),(0,0,1),RB,96,26)
    vs=[];fs=[]                        # tread blocks / sipes
    n=72 if kind!='steer' else 120;R1=r+.0015
    def blk(a0,a1,z0,z1,r0,r1):
        k=len(vs)
        for R_ in(r0,r1):
            for a,z in((a0,z0),(a1,z0),(a1,z1),(a0,z1)):vs.append((R_*math.cos(a),R_*math.sin(a),z+c))
        fs.extend([(k+4,k+5,k+6,k+7),(k,k+1,k+5,k+4),(k+1,k+2,k+6,k+5),(k+2,k+3,k+7,k+6),(k+3,k,k+4,k+7)])
    for i in range(n):
        a=2*math.pi*i/n;s=2*math.pi/n
        if kind=='steer':
            for z0,z1 in((-.92,-.64),(-.52,-.26),(-.13,.13),(.26,.52),(.64,.92)):blk(a,a+s*.84,z0*h,z1*h,r-.006,R1)
        else:
            for z0,z1,o in((-.96,-.42,0),(-.30,-.06,.5),(.06,.30,.2),(.42,.96,.6)):blk(a+s*o,a+s*(o+.74),z0*h,z1*h,r-.018,R1)
    obj('Tread',vs,fs,RB,False)
    # raised sidewall lettering
    def curve(t,rad,size,a0,sp):
        for i,ch in enumerate(t):
            if ch==' ':continue
            a=a0-i*sp;o=text(ch,(rad*math.cos(a),rad*math.sin(a),h+c-.0005),size,RB,(math.sin(a),-math.cos(a),0),(math.cos(a),math.sin(a),0),.0022)
    curve('ROADHAUL',.405,.040,math.pi/2+.36,.103);curve('ROADHAUL',.405,.040,-math.pi/2+.36,.103);curve('11R24.5  LR-H',.402,.020,.33,.055);curve('ALL STEEL RADIAL',.402,.018,math.pi+.36,.048)
    tube('Valve',[(.235,.0,-.03),(.25,.0,.01)],.006,m['steel'],2)
def wheel_dual(style='alu',sp=False,hubc=True):
    H=m['alu'] if style=='alu' else m['black'];C=m['chrome'];L=lambda n,p,mm,sg=64,an=30,z=0:lathe(n,p,(0,0,z),(0,0,1),mm,sg,an);d=-.135
    L('rim',[(.300,-.24),(.266,-.20),(.266,-.045),(.274,-.03),(.300,-.012),(.314,0),(.322,-.006),(.308,-.03)],H);_disc(H,d,.010);L('mid',[(.163,d+.010),(.160,d+.012),(0,d+.013)],H);_nuts(d+.010,.142,sp)
    if hubc:L('hub',[(.108,d),(.104,d+.055),(.095,d+.09),(.088,d+.12),(.070,d+.137),(.03,d+.146),(0,d+.147)],C,44,40)
    else:L('hub',[(.105,d),(.098,d+.06),(.082,d+.11),(.076,d+.13),(0,d+.134)],m['iron'],36);[put('bolt',(.058*math.cos(a),.058*math.sin(a),d+.132)) for a in[k*math.pi/4 for k in range(8)]]
    _tyre('drive')
def P_wheels(style='alu',sp=False,lug='hex'):
    sp=lug
    for k in('Wheel_F','Wheel_D','Wheel_T'):PR.pop(k,None)
    proto('Wheel_F',wheel_front,style,sp);proto('Wheel_D',wheel_dual,style,sp,True);proto('Wheel_T',wheel_dual,style,'hex',False)
def duals(x,s,z=.507,kind='Wheel_D',yo=1.215):
    a=RG.uniform(0,6);put(kind,(x,s*yo,z),(0,s,0),a);o=put(kind,(x,s*(yo-.60),z),(0,-s,0),a);lathe('BDrum',[(.21,0),(.215,.02),(.215,.17),(.20,.19),(.06,.19)],(x,s*(yo-.40),z),(0,-s,0),m['iron'],32)
def axle(x,z=.507,drive=False,yo=1.215):
    cyl('Axle',(x,-(yo-.45),z),(x,yo-.45,z),.066 if not drive else .08,m['iron'],20)
    if drive:lathe('Diff',[(0,-.27),(.11,-.25),(.19,-.12),(.215,.0),(.20,.09),(.13,.17),(.06,.2),(.05,.28)],(x,.03,z),(1,0,0),m['iron'],32);[put('bolt',(x-.115,.03+.175*math.cos(a),z+.175*math.sin(a)),(-1,0,0)) for a in[k*math.pi/6 for k in range(12)]]
    for s in(-1,1):
        cyl('Chamber',(x-.23,s*.40,z+.03),(x-.05,s*.40,z+.03),.085,m['frame'],20);ring('ChBand',.091,.01,.016,(x-.14,s*.40,z+.03),(1,0,0),m['galv'],20);cyl('Bag',(x-.38,s*.42,z+.02),(x-.38,s*.42,z+.34),.125,m['ruba'],24);ring('BagR',.132,.012,.03,(x-.38,s*.42,z+.16),(0,0,1),m['ruba'],24)
        cbox('Trail',(x-.52,s*.38,z-.09),(x+.55,s*.46,z-.01),m['frame'],.008);cyl('Shock',(x+.12,s*.50,z-.02),(x+.28,s*.50,z+.42),.032,m['frame'],14);tube('BrkHose',[(x-.23,s*.42,z+.05),(x-.34,s*.36,z+.18),(x-.2,s*.2,z+.36)],.009,m['ruba'],2,bend=.1)
