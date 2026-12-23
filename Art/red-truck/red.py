from lib import *
import lib
from truck import maketex,tire
from PIL import Image,ImageDraw
def lerp(T,x):
    T=sorted(T)
    if x<=T[0][0]:return T[0][1]
    for (a,b),(c,d) in zip(T,T[1:]):
        if x<=c:
            return b+(d-b)*(x-a)/(c-a)
    return T[-1][1]
def sm(T,x):
    """monotone-ish smooth interpolation (pchip)"""
    from scipy.interpolate import PchipInterpolator as Q
    k=id(T)
    if k not in _c: s=sorted(T);_c[k]=(Q([p[0] for p in s],[p[1] for p in s]),s[0][0],s[-1][0],T)
    f,a,b,_=_c[k];return float(f(min(max(x,a),b)))
_c={}
def tex2():
    maketex();S=512
    im=Image.new('L',(S,S),70);d=ImageDraw.Draw(im)       # expanded mesh, diamonds
    st=32
    for j in range(-1,S//st*2+2):
        for i in range(-1,S//st+2):
            x=i*st+(st/2 if j%2 else 0);y=j*st/2;d.polygon([(x-12,y),(x,y-6),(x+12,y),(x,y+6)],fill=3)
    im.save(TEX+'/mesh.png')
    im=Image.new('L',(S,S),70);d=ImageDraw.Draw(im);import math as q;r=30     # hex mesh
    for j in range(-1,12):
        for i in range(-1,12):
            x=i*S/8+(S/16 if j%2 else 0);y=j*S/8*.866*1.1547;d.polygon([(x+r*q.cos(q.pi/6+k*q.pi/3)*.92,y+r*q.sin(q.pi/6+k*q.pi/3)*.92) for k in range(6)],fill=4)
    im.save(TEX+'/hex.png')
def M():
    m={}
    m['paint']=mat('CandyRed',(.33,.003,.012),.4,.24,1);m['paint2']=mat('RedTrim',(.25,.002,.009),.3,.3,1)
    m['gblack']=mat('GlossBlack',(.004,.004,.0045),.0,.22,.55);m['black']=mat('SatinBlack',(.013,.013,.014),.2,.42);m['frame']=mat('Frame',(.013,.013,.014),.2,.5)
    m['rubber']=mat('Rubber',(.017,.017,.018),0,.75);m['gasket']=mat('Gasket',(.004,.004,.004),0,.6);m['chrome']=mat('Chrome',(.85,.86,.87),1,.1);m['steel']=mat('Steel',(.28,.28,.29),.9,.4)
    m['glass']=mat('Glass',(.006,.008,.009),0,.03,.6);m['ws']=mat('WindshieldGlass',(.022,.030,.033),0,.03,.8);m['smoke']=mat('SmokedVisor',(.022,.02,.02),.2,.18,1)
    m['lens']=mat('LampGlass',(.02,.022,.025),0,.03,1);m['white']=mat('White',(.7,.7,.7),0,.4);m['drl']=mat('DRL',(1,1,1),0,.3,0,(1,.97,.92),6);m['bulb']=mat('Bulb',(.7,.73,.76),1,.12)
    m['amber']=mat('Amber',(.75,.14,.01),0,.15,1,(1,.2,.01),.35);m['red']=mat('TailRed',(.4,.01,.01),0,.2,1);m['clear']=mat('ClearLamp',(.45,.46,.47),.6,.15,1);m['hose']=mat('Hose',(.01,.05,.045),0,.4)
    import numpy as np
    for k,f,met,r,tint,bump in(('mesh','mesh.png',.6,.4,.30,3),('hex','hex.png',.6,.4,.30,3),('tread','tread.png',.7,.36,.22,2)):
        h=np.asarray(Image.open(TEX+'/'+f).convert('L').resize((512,512))).astype(float)/255
        c=np.clip(h*tint,0,1);c=np.where(c<=.0031308,c*12.92,1.055*c**(1/2.4)-.055);Image.fromarray((np.dstack([c]*3)*255).astype('uint8')).save(TEX+f'/{k}_col.png')
        gx=(np.roll(h,1,1)-np.roll(h,-1,1))*bump;gy=(np.roll(h,-1,0)-np.roll(h,1,0))*bump;n=np.dstack([gx,gy,np.ones_like(h)]);n/=np.linalg.norm(n,axis=2,keepdims=True);Image.fromarray(((n*.5+.5)*255).astype('uint8')).save(TEX+f'/{k}_nrm.png')
        x=mat(k,(1,1,1),met,r);t=x.node_tree;p=t.nodes['Principled BSDF']
        i=t.nodes.new('ShaderNodeTexImage');i.image=bpy.data.images.load(TEX+f'/{k}_col.png');t.links.new(i.outputs[0],p.inputs['Base Color'])
        i=t.nodes.new('ShaderNodeTexImage');i.image=bpy.data.images.load(TEX+f'/{k}_nrm.png');i.image.colorspace_settings.name='Non-Color';u=t.nodes.new('ShaderNodeNormalMap');t.links.new(i.outputs[0],u.inputs[1]);t.links.new(u.outputs[0],p.inputs['Normal']);m[k]=x
    return m
# ================= measured curves (metres, front axle x=0, from the photo solve)
XR=-4.09
HW=[(-.60,.98),(-.83,1.075),(-1.05,1.125),(-1.4,1.16),(-2.3,1.19),(-3.0,1.20),(-4.1,1.20)]          # half width by x
TUM_CAB=[(1.19,0),(2.0,0),(2.35,-.035),(2.75,-.095),(2.90,-.10)]
TUM_SL=[(1.19,0),(2.6,0),(2.9,-.012)]
def halfw(x,z):
    t=max(0,min(1,(-x-1.9)/.6));t=t*t*(3-2*t);return sm(HW,x)+sm(TUM_CAB,z)*(1-t)+sm(TUM_SL,z)*t
XF=[(1.19,-.70),(2.02,-.70),(2.10,-.68),(2.40,-.86),(2.76,-1.06),(2.90,-1.10)]                 # front centre line by z
CROWN=[(-1.02,2.90),(-1.10,2.985),(-1.25,3.11),(-1.5,3.29),(-2.0,3.60),(-2.5,3.84),(-3.0,4.01),(-3.5,4.10),(-3.9,4.13),(-4.40,4.17)]
def slab(z,n=26):
    """horizontal slice, right rear -> front -> left rear"""
    P=[];xf=sm(XF,z);xc=xf-.23;rows=[XR+(xc+.0-XR)*i/n for i in range(n+1)]
    side=[(x,halfw(x,z)) for x in rows]
    w=halfw(xc,z);rad=.10
    # rounded corner then bowed front
    cor=[(xc+rad*math.sin(R(a)),w-rad*(1-math.cos(R(a)))) for a in(15,30,45,60,72)]
    y0=cor[-1][1];x0=cor[-1][0];bow=[]
    for i in range(1,10):
        y=y0*(1-i/9);bow.append((xf-(xf-x0)*(y/y0)**2,y))
    q=side+cor+bow
    return [(x,-y,z) for x,y in q]+[(x,y,z) for x,y in q[-2::-1]]
def roofsec(x,n=26):
    c=sm(CROWN,x);b=2.90;h=c-b;w=halfw(max(x,XR),2.90)
    if x>-1.45: w-=.0
    e=2.6+1.5*max(0,min(1,(-x-1.1)/1.6));P=[];bow=.22*max(0,1-(-x-1.02)/2.2)
    for i in range(2*n+1):
        a=math.pi*i/(2*n);cs=math.cos(a);y=math.copysign(abs(cs)**(2/e),cs)*w;z=b+h*max(0,math.sin(a))**(2/e)
        q_=max(0,min(1,(.74-abs(y))/.10));q_=q_*q_*(3-2*q_);f_=max(0,min(1,(x+2.9)/.8))*max(0,min(1,(-1.12-x)/.15));P.append((x-.17+bow*(1-(y/w)**2),-y,z+.028*q_*f_*(1 if h>.15 else 0)))
    return P
def sidept(x,z,s,off=0):
    if z<=2.90:y=halfw(x,z)
    else:
        xs=x+.17;c=sm(CROWN,xs);h=max(c-2.9,.01);w=halfw(max(xs,XR),2.9);e=2.6+1.5*max(0,min(1,(-xs-1.1)/1.6));t=min(.995,(z-2.9)/h);y=w*(1-t**e)**(1/e)
    return (x,s*(y+off),z)
def spanel(n,poly,s,m,off=.006,inn=.02,sub=True):
    """panel hugging the body side; triangulated with interior grid so it follows curvature"""
    k=len(poly);cx=sum(p[0] for p in poly)/k;cz=sum(p[1] for p in poly)/k;vs=[];fs=[];N=5
    for j in range(N):
        t=1-j/N
        vs+=[sidept(cx+(a-cx)*t,cz+(b-cz)*t,s,off) for a,b in poly]
    vs.append(sidept(cx,cz,s,off))
    for j in range(N-1):
        for i in range(k):q=(i+1)%k;fs.append((j*k+i,j*k+q,(j+1)*k+q,(j+1)*k+i))
    for i in range(k):fs.append(((N-1)*k+i,(N-1)*k+(i+1)%k,N*k))
    b=len(vs);vs+=[sidept(a,c,s,off-inn) for a,c in poly];fs+=[(i,(i+1)%k,b+(i+1)%k,b+i) for i in range(k)]
    return obj(n,vs,fs,m)
def dense(P,d=.08,closed=True):
    o=[];n=len(P)
    for i in range(n if closed else n-1):
        a,b=V(P[i]),V(P[(i+1)%n]);k=max(1,int((b-a).length/d));o+=[tuple(a+(b-a)*j/k) for j in range(k)]
    return o+([] if closed else [P[-1]])
def sseam(n,poly,s,m,r=.005,closed=True,off=.0):
    p=[sidept(a,b,s,off) for a,b in dense(poly,.06,closed)];return tube(n,p+([p[0]] if closed else []),r,m,1)
def wheel(n,x,y,m,s,front):
    B=m['black'];G=m['gblack'];L=lambda nn,p,mm,sg=56:lathe(nn,[(r,s*h) for r,h in p],(x,y,.507),(0,1,0),mm,sg,30)
    d=-.035 if front else -.135
    L(n+'rim',[(.300,-.24),(.262,-.20),(.262,d-.03),(.262,-.045),(.272,-.03),(.300,-.012),(.314,0),(.320,-.008),(.306,-.03)],B)
    N=10 if not front else 10;ro=.262;rh=.031;rc=.205;vs=[];fs=[];w=2*math.pi/N
    def P(r,a,h):vs.append((x+r*math.cos(a),y+s*h,.507+r*math.sin(a)));return len(vs)-1
    for k in range(N):
        ac=w*(k+.5);H=[];O=[];I=[]
        for j in range(16):
            t=2*math.pi*j/16;px=rc+rh*math.cos(t);py=rh*math.sin(t);r=math.hypot(px,py);a=ac+math.atan2(py,px);H.append(P(r,a,d+.012));I.append(P(r,a,d-.02))
            cx,cy=math.cos(t),math.sin(t);q=min(((ro-rc) if cx>0 else rc-.160)/max(abs(cx),1e-6),(w/2*rc)/max(abs(cy),1e-6));O.append(P(rc+q*cx,ac+q*cy/rc,d+(0 if rc+q*cx>.24 else .012)))
        for j in range(16):i2=(j+1)%16;fs+=[(H[j],H[i2],O[i2],O[j]),(H[j],H[i2],I[i2],I[j])]
    obj(n+'disc',vs,fs,B,angle=25);L(n+'back',[(.262,d-.03),(.1,d-.03)],m['gasket'])
    d2=d+(.03 if front else -.01);L(n+'mid',[(.163,d+.012),(.155,d2+.004),(0,d2+.006)],B)
    for k in range(10):
        a=2*math.pi*(k+.5)/10;lathe(n+'nut',[(.018,0),(.018,.022),(.013,.028),(.012,.055),(0,.06)],(x+.142*math.cos(a),y+s*d2,.507+.142*math.sin(a)),(0,s,0),G,8)
    for k in range(20):
        a=2*math.pi*(k+.5)/20;lathe(n+'riv',[(.0075,0),(.007,.006),(0,.009)],(x+.290*math.cos(a),y-s*.012,.507+.290*math.sin(a)),(0,s,0),m['chrome'],8)
    if front:L(n+'hub',[(.098,d2),(.098,d2+.045),(.09,d2+.055),(0,d2+.058)],G,40);L(n+'cap',[(.056,d2+.058),(.052,d2+.064),(.044,d2+.064),(.044,d2+.060)],m['chrome'],32)
    else:L(n+'hub',[(.105,d2),(.098,d2+.05),(.085,d2+.115),(.075,d2+.13),(0,d2+.135)],G,40)
# ================= fender surface
CREST=[(-.85,1.30),(-.62,1.42),(-.40,1.505),(-.1,1.535),(.2,1.49),(.45,1.40),(.62,1.325),(.80,1.27)]
ARCH=[(-.62,1.02),(-.45,1.09),(-.25,1.175),(-.05,1.205),(.12,1.185),(.30,1.10),(.42,1.01),(.50,.945),(.80,.94)]
def hoodw(x):return sm([(.66,.775),(.3,.84),(-.2,.93),(-.60,1.02),(-.83,1.065)],x)
def hoodz(x):return sm([(.70,1.80),(.64,1.825),(.47,1.862),(.0,1.955),(-.4,2.01),(-.83,2.045)],x)
def fsec(t):
    """t 0 front ..1 rear"""
    xs=.80+(-.80-.80)*t;fade=max(0,1-t/.55)**1.3
    zc=sm(CREST,xs);za=sm(ARCH,xs)
    def X(y):u=max(0,(y-.72)/.525);return xs-(.27*u**1.7)*fade
    yi=min(hoodw(xs)-.03,.95)-.05*max(0,1-t*3)
    blend=.05+.08*max(0,min(1,t*2-.6))
    pts=[(yi,zc+blend),(yi+.05,zc+blend*.45),(max(yi+.1,.93),zc+.012),(1.03,zc),(1.10,zc-.018),(1.155,zc-.05),(1.195,zc-.10),(1.222,zc-.165)]
    m_=(zc-.165+za)/2;pts+=[(1.238,m_),(1.245,za+.012),(1.240,za),(1.19,za+.004)]
    pts=[(y,max(z,za)) for y,z in pts]
    return [(X(y),y,z) for y,z in pts]
def build(m):
    P,B,G,K=m['paint'],m['black'],m['gblack'],m['gasket'];C=m['chrome']
    # ---------------- cab + sleeper lower body
    zs=[1.19,1.5,1.8,2.02,2.10,2.2,2.35,2.5,2.62,2.76,2.84,2.90]
    loft('Body',[slab(z) for z in zs],P,False,angle=45,closed=False)
    obj('BackWall',[(XR,y,z) for y,z in((-1.2,1.19),(1.2,1.19),(1.2,2.9),(-1.2,2.9))],[(0,1,2,3)],P)
    obj('Floor',[(x,y,1.19) for x,y in((-.75,-1.0),(-.75,1.0),(XR,1.2),(XR,-1.2))],[(0,1,2,3)],B)
    xs=[-1.02,-1.05,-1.10,-1.17,-1.25,-1.37]+[-1.5-.18*i for i in range(15)]+[-4.10+.17]
    xs=[x for x in xs if x>-3.95]+[-3.92]
    loft('RoofFairing',[roofsec(x) for x in xs],P,False,angle=50,closed=False)
    # rear roof cap / side fairing (flares up at the back edge)
    def cap(x,g):
        q=roofsec(-3.92);w=1.2;return [(x,-1.2,1.19)]+[(x,y*(1+g*.02),z+g*max(0,(z-3.2))*.09) for _,y,z in q]+[(x,1.2,1.19)]
    loft('RearCap',[cap(-4.10,.0),cap(-4.19,.12),cap(-4.29,.4),cap(-4.30,.4)],P,False,angle=50,closed=False)
    q=cap(-4.12,0);obj('RearWall',[(-4.14,y,z) for _,y,z in q],[tuple(range(len(q)))],P)
    # grooves
    for s in(-1,1):
        sseam('SeamRoof',[(-1.22,2.862),(-2.2,2.885),(-4.08,2.872)],s,K,.008,False)
        sseam('SeamRear',[(-4.085,1.2),(-4.085,2.87),(-4.06,3.3),(-4.03,3.8)],s,K,.007,False)
    tube('SeamRoofTop',[(-4.09,y,z) for _,y,z in roofsec(-3.92)],.007,K,1)
    # bottom sill trim under cab
    for s in(-1,1):ext('CabSill',[(-.9,1.13),(-.9,1.195),(-4.27,1.195),(-4.27,1.13)],s*1.10,s*1.175,B,.004)
    # ---------------- windshield (patch of the same surface pushed out)
    def wsurf(u,v,off):
        """u -1..1 across, v 0..1 up"""
        z=2.085+(2.735-2.085)*v;xf=sm(XF,z);w=halfw(xf-.23,z)-.055;y=u*w;c=slab(z);
        y0=halfw(xf-.23,z)-.10*(1-math.cos(R(72)));x0=xf-.23+.10*math.sin(R(72));x=xf-(xf-x0)*(y/y0)**2
        return (x+off,y,z+off*.5)
    def wpatch(n,u0,v0,v1,rad,off,mm):
        poly=rpoly([(-u0,v0),(u0,v0),(u0*.985,v1),(-u0*.985,v1)],rad,6);poly=dense(poly,.09);k=len(poly);cv=(v0+v1)/2;vs=[];fs=[];N=8
        for j in range(N):
            t=1-j/N;vs+=[wsurf(a*t,cv+(b-cv)*t,off) for a,b in poly]
        vs.append(wsurf(0,cv,off))
        for j in range(N-1):
            for i in range(k):q=(i+1)%k;fs.append((j*k+i,j*k+q,(j+1)*k+q,(j+1)*k+i))
        for i in range(k):fs.append(((N-1)*k+i,(N-1)*k+(i+1)%k,N*k))
        obj(n,vs,fs,mm)
    wpatch('WSgasket',.985,-.03,1.02,.10,.006,K);wpatch('WSglass',.945,.02,.98,.09,.012,m['ws'])
    wpatch('WSshade',.93,.80,.975,.07,.015,m['glass'])
    for a,b in(((-.05,-.02),(-.62,.045)),((.62,-.02),(.08,.06))):
        tube('Wiper',[wsurf(a[0]+(b[0]-a[0])*t,a[1]+(b[1]-a[1])*t+.02*math.sin(math.pi*t),.035) for t in(0,.25,.5,.75,1)],.008,B,3)
    # ---------------- visor
    vb=[];vt=[]
    for i in range(25):
        u=-1+2*i/24;y=1.085*u;bow=.24*(1-abs(u)**2.2);yy=y
        vb.append((-1.10+bow,yy,2.745+.035*(1-u*u)));vt.append((-1.235+bow*1.02,yy*.985,2.945+.055*(1-u*u)))
    o=obj('Visor',vb+vt,[(i,i+1,26+i,25+i) for i in range(24)],m['smoke']);z=o.modifiers.new('s','SOLIDIFY');z.thickness=.006
    for s in(-1,1):  # visor side returns
        o=obj('VisorSide',[vb[0 if s<0 else 24],vt[0 if s<0 else 24],(-1.47,s*1.085,2.93),(-1.33,s*1.10,2.80)],[(0,1,2,3)],m['smoke']);z=o.modifiers.new('s','SOLIDIFY');z.thickness=.006
    for y in(-.86,-.245,0,.245,.86):
        u=y/1.085;x=-1.10+.24*(1-abs(u)**2.2)-.048;zz=2.745+.035*(1-u*u)+.072
        box('VisorLt',(x+.012,y,zz),(.03,.12,.032),m['amber'],.012,rot=(0,-60,0),seg=3)
    # ---------------- hood
    secs=[]
    for i in range(17):
        t=i/16;x=.66+(-.84-.66)*t;w=hoodw(x);z=hoodz(x);cz=sm([(.66,1.875),(.3,1.955),(-.1,2.03),(-.5,2.085),(-.84,2.115)],x);r=.05+.02*t
        pr=[(w+.012,1.02),(w+.010,1.35),(w+.004,1.6),(w-.004,z-.10),(w-.016,z-.045),(w-.042,z-.012),(w-.09,z+.004)]
        a=pr[-1][0]
        for f in(.86,.72,.60,.54,.48,.36,.24,.12):
            bump=.016 if f<.5 else (.008 if f<.56 else 0);pr.append((a*f,z+.004+(cz-z-.02)*(1-f**2)+bump))
        pr.append((0,cz));secs.append([(x-.0,-y,zz) for y,zz in pr]+[(x,y,zz) for y,zz in pr[-2::-1]])
    loft('Hood',secs,P,False,angle=28,closed=False)
    # cowl gap line
    tube('CowlGap',[(-.835,y,z+.003) for _,y,z in secs[-1]],.007,K,1)
    # ---------------- fenders
    for s in(-1,1):
        S=[fsec(i/32) for i in range(33)];fl=lambda p:(p[0],s*p[1],p[2])
        o=loft('Fender',[[fl(p) for p in q] for q in S],P,False,angle=38,closed=False)
        top=S[0];k=len(top)-2                      # front wall, tucks back slightly at the bottom
        low=[(p[0]+.0-.015,p[1],.94) for p in top[:k]];mid=[(p[0]+.012,p[1],(p[2]*.55+.94*.45)) for p in top[:k]]
        loft('FenderFace',[[fl(p) for p in top[:k]],[fl(p) for p in mid],[fl(p) for p in low]],P,False,angle=40,closed=False)
        # outer cheek from front wall to arch
        # headlamp: patch on the front wall that wraps the corner
        def lampS(y,z,off):
            u=max(0,(y-.72)/.525);x=.80-.27*u**1.7;n=V((1,.27*1.7*u**.7/.525,0)).normalized();return (x+.012*0+n.x*off+.006,s*(y+n.y*off),z)
        LP=[(.775,1.222),(.775,1.155),(.875,1.040),(1.165,1.045),(1.215,1.12),(1.240,1.20),(1.215,1.228)]
        def lpatch(n,poly,off,mm,N=6):
            poly=dense(poly,.03);k=len(poly);cy=sum(p[0] for p in poly)/k;cz=sum(p[1] for p in poly)/k;vs=[];fs=[]
            for j in range(N):t=1-j/N;vs+=[lampS(cy+(a-cy)*t,cz+(b-cz)*t,off) for a,b in poly]
            vs.append(lampS(cy,cz,off))
            for j in range(N-1):
                for i in range(k):q=(i+1)%k;fs.append((j*k+i,j*k+q,(j+1)*k+q,(j+1)*k+i))
            for i in range(k):fs.append(((N-1)*k+i,(N-1)*k+(i+1)%k,N*k))
            b=len(vs);vs+=[lampS(a,c,-.01) for a,c in poly];fs+=[(i,(i+1)%k,b+(i+1)%k,b+i) for i in range(k)];obj(n,vs,fs,mm)
        big=[(.978+(a-.978)*1.05,1.135+(b-1.135)*1.10) for a,b in LP]
        lpatch('LampRim',rpoly(big,.02,4),.010,K);lpatch('LampGlass',rpoly(LP,.02,4),.014,m['lens'])
        lpatch('LampDRL',[(.80,1.212),(.80,1.199),(1.19,1.199),(1.19,1.212)],.017,m['drl'],3)
        for yy in(.905,1.055):
            p=lampS(yy,1.125,.013);u=(yy-.72)/.525;nn=V((1,s*.27*1.7*u**.7/.525*.55,0))
            lathe('LampRing',[(.047,0),(.047,.008),(.040,.010),(.038,.003)],p,nn,C,28);lathe('LampBulb',[(.034,.003),(.018,.001),(0,.006)],p,nn,m['bulb'],24)
        box('Marker',(-.07,s*1.232,1.335),(.13,.024,.034),m['amber'],.012,seg=3)
        # wheel well + inner liner
        arc=[(.62*math.cos(R(a)),.507+.68*math.sin(R(a))) for a in range(6,184,8)]
        o=obj('Well',[(x,s*y,z) for x,z in arc for y in(.55,1.232)],[(2*i,2*i+1,2*i+3,2*i+2) for i in range(len(arc)-1)],K)
        # skirt behind wheel
        sk=rpoly([(-.585,1.19),(-.53,1.09),(-.655,.89),(-.725,.66),(-.725,.275),(-.90,.275),(-.90,.60),(-.875,.98),(-.77,1.19)],[.01,.02,.06,.08,.0,0,.1,.06,.02],5)
        ext('FenderSkirt',sk,s*1.02,s*1.243,P,.012);tube('SkirtGap',[(-.60,s*1.235,1.20),(-.52,s*1.246,1.085)],.007,K,1)
        ext('CowlSide',[(-.62,1.18),(-.62,1.55),(-.86,1.55),(-.86,1.18)],s*.95,s*1.075,P,.01)
        # ---- intake on the hood side
        hy=lambda x:hoodw(x)
        ext('IntRecess',rpoly([(-.84,1.86),(-.49,1.83),(-.49,1.545),(-.84,1.52)],.02,3),s*.90,s*1.0,K,.0)
        q=rpoly([(-.50,1.83),(-.10,1.79),(-.08,1.75),(-.135,1.615),(-.50,1.555)],.02,3);vs=[(x,s*(hy(x)+.017),z) for x,z in q];o=obj('IntMesh',vs,[tuple(range(len(vs)))],m['hex'],False);boxuv(o,8)
        tube('IntRim',[(x,s*(hy(x)+.016),z) for x,z in dense(q,.04)]+[(q[0][0],s*(hy(q[0][0])+.016),q[0][1])],.009,P,2)
        c=[(-.86,1.865),(-.48,1.835),(-.47,1.70),(-.49,1.55),(-.86,1.525)];ext('IntCover',rpoly(c,.03,4),s*.98,s*1.115,G,.018,seg=4)
        # ---------------- doors, windows
        dw=rpoly([(-1.24,2.03),(-1.235,2.20),(-1.46,2.70),(-2.02,2.725),(-2.065,2.25),(-1.92,2.05)],[.05,.06,.09,.06,.16,.12],7)
        cx,cz=-1.65,2.37;spanel('DWinG',[(cx+(a-cx)*1.045,cz+(b-cz)*1.05) for a,b in dw],s,K,.004);spanel('DWin',dw,s,m['glass'],.009)
        dr=rpoly([(-1.20,1.20),(-1.06,1.42),(-1.03,2.10),(-1.30,2.66),(-1.45,2.82),(-2.27,2.83),(-2.27,1.20)],[.0,.10,.12,.1,.08,.03,0],5);sseam('DoorSeam',dr,s,K,.0055)
        sseam('DoorCrease',[(-1.25,1.50),(-1.7,1.44),(-2.0,1.41)],s,m['paint2'],.006,False)
        x,z=-2.065,1.47;spanel('DHB',rpoly([(x-.05,z-.13),(x+.05,z-.13),(x+.05,z+.13),(x-.05,z+.13)],.025),s,K,.006);box('DH',(x-.01,s*1.21,z),(.03,.03,.20),G,.012,seg=3)
        # ---------------- sleeper glass
        sw=rpoly([(-3.215,1.84),(-3.235,2.755),(-3.93,2.735),(-3.91,1.81)],.08,6);cx,cz=-3.57,2.28
        spanel('SWinG',[(cx+(a-cx)*1.05,cz+(b-cz)*1.035) for a,b in sw],s,K,.004);spanel('SWin',sw,s,m['glass'],.008);sseam('SWsplit',[(-3.23,2.12),(-3.91,2.10)],s,K,.004,False,.009)
        bw=rpoly([(-3.80,3.15),(-3.85,3.29),(-3.75,3.52),(-3.60,3.645),(-3.30,3.64),(-3.21,3.58),(-3.33,3.42),(-3.65,3.20)],.05,4);cx,cz=-3.57,3.43
        spanel('BWinG',[(cx+(a-cx)*1.07,cz+(b-cz)*1.09) for a,b in bw],s,K,.005);spanel('BWin',bw,s,m['glass'],.010)
        sseam('BunkSculpt',rpoly([(-3.95,3.05),(-3.95,3.80),(-3.3,3.86),(-2.62,3.50)],[0,.5,.5,0],10),s,m['paint'],.010,False,-.005)
        spanel('Swoosh',rpoly([(-2.60,2.96),(-2.52,2.96),(-2.36,3.40),(-2.30,3.62),(-2.38,3.64),(-2.52,3.40)],.03,3),s,m['paint2'],.002,.01)
        sseam('Comp',rpoly([(-3.20,1.69),(-3.92,1.675),(-3.94,1.27),(-3.09,1.29)],.08,5),s,K,.0045)
        # ---------------- extenders
        box('Extender',(-4.375,s*1.195,2.55),(.185,.022,2.72),B,.006)
        for zz in(3.55,3.0,2.65,1.45):box('ExtHinge',(-4.30,s*1.13,zz),(.16,.13,.045),B,.008)
        box('ExtLatch',(-4.28,s*1.205,2.80),(.07,.03,.15),B,.01)
        # ---------------- stacks
        sx,sy=-2.375,s*1.29
        lathe('StackGuard',[(.090,1.14),(.098,1.15),(.098,3.05),(.085,3.07),(.073,3.07)],(sx,sy,0),(0,0,1),B,28)
        for i in range(34):
            for a in(-50,-18,18,50):
                zz=1.75+i*.036+(.018 if abs(a)>30 else 0);t=R(a)
                box('GSlot',(sx+.0985*math.sin(t),sy+s*.0985*math.cos(t),zz),(.034,.004,.013),K,0,rot=(0,0,-s*a))
        tube('Pipe',[(sx,sy,3.0),(sx,sy,3.72),(sx-.03,sy,3.86),(sx-.095,sy,4.03)],.073,G,8,bend=.12,seg=5)
        tube('PipeLow',[(sx,sy,1.2),(sx,sy,1.02),(sx+.25,s*.95,1.02)],.07,B,6,bend=.12)
        # ---------------- mirrors
        mx,my=-1.33,s*1.50
        box('Mirror',(mx,my,2.235),(.13,.235,.52),G,.05,seg=5);box('MirrorGl',(mx-.066,my,2.235),(.006,.19,.46),m['glass'],.02)
        tube('MArmTop',[(-1.42,s*1.08,2.63),(-1.36,s*1.25,2.66),(mx,s*1.42,2.62),(mx,my-s*.02,2.48)],.020,B,5,bend=.10)
        tube('MArmLow',[(mx,my-s*.02,1.99),(mx,my-s*.04,1.90),(-1.30,s*1.24,1.80)],.022,B,5,bend=.08);box('MBase',(-1.30,s*1.185,1.80),(.17,.07,.13),B,.03,seg=4)
        tube('Antenna',[(mx+.01,my-s*.04,2.5),(mx-.01,my-s*.04,3.75)],.0055,B,2)
        tube('HMArm',[(.47,s*.86,1.66),(.47,s*.90,1.74),(.44,s*1.06,1.98),(.44,s*1.07,2.06)],.014,B,4,bend=.06);box('HMBase',(.47,s*.825,1.64),(.075,.06,.17),B,.022,seg=4)
        loft('HMirror',[[(.445-dx,s*1.075+y*k,2.085+z*k-.0) for y,z in rr(.215,.215,-.075,.075,.055,6)] for dx,k in((-.10,.35),(-.085,.62),(-.05,.86),(0,1),(.03,1.02),(.035,.98))],B,True,angle=40)
        # ---------------- steps, tank, box, skirt
        X0,X1=-.92,-2.46
        ext('StepBox',[(1.02,.45),(1.14,.62),(1.08,.90),(.60,.90),(.60,.45)],0,0,B,0) if False else None
        for a,b in((X0,-1.62),(-1.65,X1)):
            o=loft('Step',[[(xx,s*y,z) for y,z in((.55,.455),(1.10,.455),(1.13,.60),(1.13,.80),(1.09,.865),(.55,.865))] for xx in(a,b)],m['tread'],True);boxuv(o,8)
        o=box('StepTop',((X0+X1)/2,s*.99,.925),(X1-X0,.32,.028),m['tread'],.006);boxuv(o,8)
        cyl('Tank',(-2.55,s*.865,.715),(-4.27,s*.865,.715),.305,G,48,.045)
        for xx in(-2.80,-3.84):lathe('Strap',[(.306,-.032),(.311,-.028),(.311,.028),(.306,.032)],(xx,s*.865,.715),(1,0,0),m['steel'],48)
        lathe('TankCap',[(.045,0),(.052,.03),(.052,.055),(0,.06)],(-3.05,s*.99,.985),(0,s*.4,1),m['steel'],20)
        o=box('ToolBox',(-4.90,s*.86,.69),(1.14,.60,.50),m['tread'],.01);boxuv(o,8)
        tube('ToolDoor',[(x,s*1.163,z) for x,z in((-4.40,.50),(-4.40,.87),(-5.20,.87),(-5.20,.50),(-4.40,.50))],.005,K,1);box('ToolLatch',(-4.80,s*1.163,.60),(.11,.01,.10),K,.01)
        o=box('RunBoard',(-3.15,s*1.09,.425),(4.55,.27,.018),m['tread'],.003);boxuv(o,8)
        ext('SideSkirt',[(-.72,.275),(-.72,.425),(-5.46,.425),(-5.46,.275)],s*1.20,s*1.245,P,.006);box('SkirtEnd',(-5.40,s*1.10,.35),(.12,.28,.15),P,.006)
        # ---------------- frame, rear fenders
        ext('Rail',[(.6,.74),(.6,1.0),(-7.95,1.0),(-8.30,.93),(-8.30,.74)],s*.38,s*.46,m['frame'],.006)
        rf=rpoly([(-5.49,.33),(-5.49,.62),(-5.64,.93),(-5.95,1.115),(-7.55,1.115),(-7.88,.95),(-8.05,.62),(-8.05,.36)],[0,.15,.25,.3,.3,.25,.15,0],6)
        o=loft('RearFender',[[(x+(-.02 if False else 0),s*y,z-.03*max(0,(y-1.19)/.05)) for y in(.62,.80,1.0,1.19,1.235,1.25)] for x,z in dense(rf,.12,False)],G,False,closed=False);z_=o.modifiers.new('s','SOLIDIFY');z_.thickness=.01
        box('Flap',(-8.18,s*.93,.44),(.014,.62,.62),m['rubber'],.004);tube('FlapBar',[(-8.16,s*.42,.80),(-8.16,s*1.20,.80)],.03,B,5)
        ext('FrameEnd',[(-7.9,1.0),(-8.30,.93),(-8.30,.72),(-8.05,.72)],s*.47,s*.49,B,.004)
        # ---------------- axles, wheels
        tire('TireF',0,s*1.045,{'rubber':m['rubber']},.29,.507);wheel('WF',0,s*1.165,m,s,True);cyl('AxF',(0,s*.2,.45),(0,s*1.0,.507),.05,m['frame'],12)
        for x in(-6.113,-7.433):
            tire('TireR',x,s*1.085,m,.275,.507,tread='lug');tire('TireRi',x,s*.765,m,.275,.507,tread='rib');wheel('WR',x,s*1.205,m,s,False);cyl('AxR',(x,0,.507),(x,s*1.0,.507),.075,m['frame'],16);cyl('Bag',(x-.32,s*.42,.55),(x-.32,s*.42,.78),.12,m['rubber'],20)
        # rear wall windows, emboss, lamps
        y=s*.44;rw=rpoly([(y-.30,2.02),(y+.30,2.02),(y+.30,2.66),(y-.30,2.66)],.07,5);ext('RWinG',rpoly([(y-.33,1.98),(y+.33,1.98),(y+.33,2.70),(y-.33,2.70)],.09,5),-4.146,-4.13,K,0,'x');ext('RWin',rw,-4.15,-4.13,m['glass'],0,'x')
        for pl in([(s*.42,1.92),(s*.95,1.92),(s*.70,1.35),(s*.62,1.35)],[(s*.30,3.0),(s*.62,3.0),(s*.58,3.35),(s*.42,3.45),(s*.30,3.30)]):
            r_=rpoly(pl,.05,4);tube('Emb',[(-4.142,a,b) for a,b in r_]+[(-4.142,*r_[0])],.012,P,3)
        lathe('WorkLt',[(.055,0),(.055,.025),(.045,.03),(0,.03)],(-4.14,s*.42,1.82),(-1,0,0),C,24)
    # ---------------- grille shell
    def fr(x,w,zt,zb,ch,n=5):
        """outline: chamfered top corners"""
        return [(x,y,z) for y,z in rpoly([(-w,zb),(w,zb),(w,zt-ch*1.1),(w-ch,zt),(-(w-ch),zt),(-w,zt-ch*1.1)],[.01,.01,.05,.05,.05,.05],n)]
    loft('GrilleShell',[fr(.60,.785,1.862,1.0,.045),fr(.66,.785,1.862,.98,.045),fr(.775,.715,1.79,.975,.05),fr(.795,.695,1.765,.975,.05),fr(.795,.625,1.70,1.0,.03),fr(.74,.615,1.69,1.01,.03)],G,False,angle=25)
    g=ext('GrilleMesh',[(-.62,.99),(.62,.99),(.62,1.70),(-.62,1.70)],.742,.75,m['mesh'],0,'x');boxuv(g,3.4)
    for y in(-.545,-.42,-.305,-.19,.19,.305,.42,.545):
        o=loft('GBar',[[(.752,y-.022,z),(.792+d,y-.013,z),(.792+d,y+.013,z),(.752,y+.022,z)] for z,d in((1.005,.0),(1.60,.0),(1.675,-.03))],G,True,angle=20)
    for s in(-1,1):loft('GCen',[[(.752,s*.045,z),(.80,s*.052,z),(.80,s*.098,z),(.752,s*.112,z)] for z in(1.0,1.58)],G,True,angle=20)
    box('GCenTop',(.782,0,1.572),(.05,.22,.035),G,.008);box('GLow',(.795,0,.99),(.07,1.25,.035),G,.008)
    # emblem plaque: own design, no maker's logo
    pq=[(-.185,1.815),(.185,1.815),(.215,1.70),(.13,1.565),(-.13,1.565),(-.215,1.70)];loft('Plaque',[[(x+(1.72-z)*.10,y*k,1.69+(z-1.69)*k) for y,z in rpoly(pq,.02,3)] for x,k in((.72,1),(.812,1),(.822,.95))],G,True,angle=25)
    e=[(-.11,1.66),(-.055,1.745),(-.03,1.71),(0,1.765),(.03,1.71),(.055,1.745),(.11,1.66),(.085,1.66),(.052,1.705),(.03,1.672),(0,1.722),(-.03,1.672),(-.052,1.705),(-.085,1.66)]
    ext('Emblem',e,.818,.830,C,.002,'x')
    # ---------------- bumper
    def bs(z,o=0):return [(x-o,y,z) for x,y in((.645,-1.247),(.80,-1.235),(.865,-1.10),(.865,1.10),(.80,1.235),(.645,1.247))]
    F=[[p for p in bs(z)] for z in(.885,.33)];o=loft('Bumper',F,G,False,angle=12,closed=False);z=o.modifiers.new('s','SOLIDIFY');z.thickness=-.012;[setattr(p,'use_smooth',False) for p in o.data.polygons]
    o=loft('BumperTrim',[bs(.33),bs(.262)],P,False,angle=12,closed=False);z=o.modifiers.new('s','SOLIDIFY');z.thickness=-.012
    tube('BumperLip',[(x-.004,y,.886) for x,y,_ in bs(0)],.006,m['steel'],2)
    box('Plate',(.868,0,.665),(.01,.255,.145),K,.02)
    for s in(-1,1):
        box('Tow',(.868,s*.545,.845),(.01,.08,.085),K,.012);box('FogB',(.868,s*.75,.475),(.012,.16,.105),K,.014);box('Fog',(.873,s*.75,.475),(.012,.135,.08),m['clear'],.01)
        for zz in(.865,.64):lathe('BBolt',[(.012,0),(.010,.006),(0,.008)],(.866,s*.625,zz),(1,0,0),C,10)
        box('LampSkirt',(.60,s*.95,.915),(.30,.52,.05),K,.0)
    box('Radiator',(.55,0,1.3),(.15,1.2,.6),K,0);box('Under',(-.1,0,.95),(1.5,.72,.5),m['frame'],.03)
    # ---------------- chassis
    for x in(.4,-1.4,-3.0,-4.6,-5.5,-6.8,-8.1):box('XMem',(x,0,.87),(.12,.80,.2),m['frame'],.01)
    box('Trans',(-1.9,0,.75),(2,.5,.4),m['frame'],.08);cyl('Shaft',(-2.6,0,.66),(-6.1,0,.60),.055,m['steel'],16)
    o=box('DeckPlate',(-4.95,0,1.02),(1.0,.92,.02),m['tread'],.004);boxuv(o,8)
    circ=[(-6.78+.44*math.cos(R(a)),.47*math.sin(R(a))) for a in range(-140,141,10)];tail=[(-7.40,.20),(-7.40,.07),(-6.87,.035),(-6.83,0),(-6.87,-.035),(-7.40,-.07),(-7.40,-.20)]
    o=ext('FifthWheel',circ+tail,0,.045,m['black'],.006,'z')
    for v in o.data.vertices:v.co.z+=1.21+(v.co.x+6.78)*.22
    box('FWb',(-6.78,0,1.09),(.42,.86,.2),m['frame'],.02)
    for x in(-6.113,-7.433):lathe('Diff',[(0,-.24),(.12,-.22),(.20,-.08),(.21,.05),(.15,.2),(0,.25)],(x,0,.507),(1,0,0),m['frame'],24)
    for k in range(3):
        pts=[(-4.18-.62*t,.10+.05*k,2.0-.05*k-.85*math.sin(math.pi*t*.5)**1.3-.25*math.sin(math.pi*t)) for t in[i/20 for i in range(21)]];tube('Hose',pts,.014,m['hose'],3)
    tube('HoseBar',[(-4.17,-.35,2.72),(-4.22,-.35,2.74),(-4.22,.35,2.74),(-4.17,.35,2.72)],.012,C,3)
