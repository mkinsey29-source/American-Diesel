import sys,time;T0=time.time();TAG=sys.argv[sys.argv.index('--')+1];VIEWS=sys.argv[sys.argv.index('--')+2:]
from kit import *;from things import *;from terra import *;import lib,shapely;from plan import *;from terra import _go,_at,PINE
SC_=float(os.environ.get('SC',.5));SP=int(os.environ.get('SP',24));CLOSE=set(VIEWS)-{'region'};REG=not CLOSE
bpy.ops.wm.read_factory_settings(use_empty=True);S=bpy.context.scene;lib.setcol('World');random.seed(4);R_=random.random;U=random.uniform
M=mats();M['signg']=mat('SignG',(.01,.16,.07),0,.5);BR=[(.24,.085,.05),(.33,.15,.09),(.42,.33,.23),(.36,.35,.33),(.55,.53,.49),(.17,.12,.10),(.30,.22,.16)]
# ---------------------------------------------------------------- assets
CARC=[(.55,.56,.57),(.03,.03,.035),(.25,.26,.27),(.35,.02,.02),(.03,.07,.20),(.70,.70,.68),(.12,.13,.11)]
CARS=[asset(f'car{i}',car,M,c,k) for i,(c,k) in enumerate([(CARC[i%7],k) for i,k in enumerate((0,1,2,0,1,2,3,0,1,3,2,0))])]
CC=[(.30,.045,.03),(.03,.10,.24),(.42,.17,.03),(.06,.20,.12),(.50,.50,.48),(.22,.05,.04),(.05,.06,.08),(.10,.26,.34)]
CONT=[asset(f'cont{i}',contmesh,M,c) for i,c in enumerate(CC)]
TRL=[asset('trl0',trailer,M),asset('trl1',trailer,M,(.80,.80,.79),(.33,.02,.02)),asset('trl2',trailer,M,(.78,.79,.8),(.02,.10,.28)),asset('trl3',trailer,M,(.09,.10,.11))]
CHAS=asset('chassis',chassis,M);CRANE=asset('crane',crane,M);RTG=asset('rtg',rtg,M);LAMP=asset('lamp',lamp,M);SIGG=asset('sigg',signal,M,True);SIGR=asset('sigr',signal,M,False)
for s in(SIGG,SIGR):
    for v in s.data.vertices:v.co.x*=-1
EXC=asset('exc',excav,M);LOGP=asset('logp',logs,M,14,12,.27,1,7);HOUSE=[asset(f'house{i}',house,M,c,r,i%2) for i,(c,r) in enumerate((((.50,.48,.43),(.06,.06,.065)),((.22,.27,.30),(.05,.045,.045)),((.42,.33,.22),(.10,.06,.045)),((.60,.60,.58),(.09,.09,.095)),((.20,.23,.16),(.055,.05,.045))))]
CON=[asset(f'con{i}',conifer,M,h,r,w,i,False) for i,(h,r,w) in enumerate(((27,3.9,30),(22,3.4,26),(31,4.1,34)))] if CLOSE else []
CONL=[asset(f'conl{i}',conifer,M,h,r,9,i,True) for i,(h,r) in enumerate(((27,5.2),(22,4.8)))]
LEAF=[asset(f'leaf{i}',leafy,M,11,i,(17000 if 'street' in VIEWS else 5200) if CLOSE else 900) for i in range(3)]
TRK=[truck(None,'TrkRed'),truck((.012,.013,.016),'TrkBlk'),truck((.62,.62,.60),'TrkWht'),truck((.012,.05,.20),'TrkBlu')]
PL={}  # child -> placements
BIG=[(3010,3260,3490,3490),(2260,3510,2740,3740),(3510,3510,3990,3740)];GUARD=[False]
def put(ch,x,y,z=0,a=0,s=1):
    if GUARD[0] and any(p<x<u and q<y<w for p,q,u,w in BIG):return
    if FR[0]:x,y=fx((x,y));a+=FR[0][2]
    PL.setdefault(ch.name,(ch,[]))[1].append((x,y,z,a,s))
def pick(L):return L[random.randrange(len(L))]
def rig(x,y,z,a,t=None,tr=None,bob=False):
    """tractor-trailer with the tractor's front axle at x,y"""
    put(t or pick(TRK[1:]*3+TRK[:1]),x,y,z,a);c,s=math.cos(a),math.sin(a);kx,ky=x-6.6*c,y-6.6*s
    if not bob:put(tr or pick(TRL),kx,ky,z,a)
    return kx,ky
BL={}
def b(k,m=None):
    if k not in BL:BL[k]=B(k,M[m or k])
    return BL[k]
def flush(off,rot=None):
    mw=Matrix.Translation(off) if rot is None else Matrix.Translation((CB[0],CB[1],off[2]))@Matrix.Rotation(R(rot),4,'Z')@Matrix.Translation((-CA[0],-CA[1],0))
    for q in BL.values():
        o=q.make()
        if o:o.matrix_world=mw
    BL.clear()
    for n,(ch,P) in PL.items():scatter(n,P,ch).matrix_world=mw
    PL.clear()
# ---------------------------------------------------------------- city
NOPAD=[False]
def pad(x0,y0,x1,y1,top='side',h=.16):
    if NOPAD[0]:
        if top!='grass':b('p_'+top,top).flat(x0,y0,x1,y1,.172)
        return
    b('side').box((x0+x1)/2,(y0+y1)/2,0,x1-x0,y1-y0,h,(.5,)*3,top=b('p_'+top,top))
def roofbits(x,y,w,l,z,n):
    for _ in range(n):
        s=U(1.6,4);px,py=x+U(-.36,.36)*w,y+U(-.36,.36)*l;b('paint').box(px,py,z,s,s*U(.7,1.5),U(1,2.2),(.30,.31,.31));
        if R_()<.4:b('paint').box(px+s,py,z+.3,s*1.6,.5,.45,(.42,.43,.43))
def bld(x,y,w,l,h,st,c,z=.16,par=True,bits=None):
    b(st).box(x,y,z,w,l,h,c,snap=1.6 if st=='glass' else 4.8 if st=='office' else 3.2,top=b('roof'),tc=pick([(.20,.20,.195),(.33,.33,.32),(.13,.13,.13)]))
    if par:
        q=tuple(k*.85 for k in c)
        for sx,sy,a,d in((0,-1,w+.3,.4),(0,1,w+.3,.4),(-1,0,.4,l+.3),(1,0,.4,l+.3)):b('paint').box(x+sx*(w/2-.05),y+sy*(l/2-.05),z+h-.25,a,d,1.25,q)
    roofbits(x,y,w,l,z+h,int(w*l/160)+1 if bits is None else bits)
def tower(x,y,H_,c=None):
    st=pick(['glass','glass','ribbon','punch']);w=U(28,42);l=U(28,42);c=c or ((.10,.14,.17) if st=='glass' else pick(BR[2:]));z=.16
    for k,f in enumerate((.62,.26,.12) if R_()<.6 else (.9,.1)):
        hh=H_*f;bld(x,y,w,l,hh,st,c,z,bits=5 if k else 3);z+=hh;w*=.80;l*=.80
    b('paint').box(x,y,z,w*.6,l*.6,6,(.2,.21,.22))
    if H_>150:put(MAST,x,y,z+6)
MAST=asset('mast',lambda:cyl('m',(0,0,0),(0,0,28),.35,M['whitep'],8))
def cars_lot(x0,y0,x1,y1,fill=.7):
    y=y0+3
    while y<y1-2:
        x=x0+1.5
        while x<x1-1:
            b('white').rflat(x-1.4,y,.12,5.2,.19,0)
            if R_()<fill:put(pick(CARS),x,y,.17,math.pi/2*(1 if R_()<.7 else -1))
            x+=2.8
        y+=5.6 if int((y-y0)/5.6)%2 else 12
def warehouse(x0,y0,x1,y1,c=None,name=None,occ=.55):
    pad(x0,y0,x1,y1,'grass');b('concrete').flat(x0+9,y0+9,x1-9,y1-9,.18);W=x1-x0;L=y1-y0;w=W-46;d=L*.44;cx=(x0+x1)/2;cy=y1-24-d/2;yb=cy-d/2;c=c or pick([(.52,.52,.50),(.40,.42,.43),(.55,.50,.42),(.30,.34,.37)]);ac=pick([(.03,.12,.30),(.33,.03,.025),(.05,.20,.12),(.45,.18,.02)])
    b('metal').box(cx,cy,.18,w,d,12,c,top=b('roof'),tc=(.50,.50,.49));b('paint').box(cx,cy,10.6,w+.12,d+.12,1.0,ac);b('paint').box(cx,cy,12.1,w+.3,d+.3,.35,(.3,.3,.3));b('roof').flat(cx-w/2+.3,cy-d/2+.3,cx+w/2-.3,cy+d/2-.3,12.47,(.52,.52,.51))
    for i in range(int(w/14)):
        for j in range(3):b('paint').box(cx-w/2+9+i*14,cy+(j-1)*d*.3,12.4,1.4,4,.35,(.62,.68,.72))
    roofbits(cx,cy,w,d,12.4,8);b('office').box(cx-w/2+13,yb+2,.18,24,10,8.4,(.42,.42,.40),snap=4.8,top=b('roof'),tc=(.3,.3,.3))
    n=int((w-34)/4.6)
    for i in range(n):
        x=cx-w/2+31+i*4.6;b('paint').box(x,yb-.25,1.0,3.5,.5,3.6,(.025,.025,.028));b('paint').box(x,yb-.3,1.35,2.55,.5,2.8,(.55,.56,.56));b('yellow').rflat(x-2.3,yb-9,.14,18,.2,0);b('paint').box(x-1.9,yb-.8,.18,.25,.25,1.1,(.7,.4,.02))
        if R_()<occ:
            if R_()<.25:rig(x,yb-15.5-6.6,.18,-math.pi/2)
            else:put(pick(TRL),x,yb-15.5,.18,-math.pi/2)
    for i in range(int((W-60)/4.6)):
        if R_()<.45:put(pick(TRL),x0+30+i*4.6,y0+13+15.4,.18,math.pi/2)
        b('white').rflat(x0+27.7+i*4.6,y0+20,.12,15,.2,0)
    cars_lot(cx-w/2+4,y1-22,cx+w/2-4,y1-10,.6)
    for x in np.arange(x0+5,x1-4,17):put(pick(LEAF),x+U(-3,3),y0+4.5,.1,U(0,6),U(.55,.95));put(pick(LEAF),x+U(-3,3),y1-4.5,.1,U(0,6),U(.55,.95))
    for x in(x0+60,x1-60):b('concrete').flat(x-8,y0-3,x+8,y0+10,.185)
PARKS={(3625,2375),(3250+62.5,2812.5)}
def dblock(x0,y0,x1,y1):
    cx,cy=(x0+x1)/2,(y0+y1)/2;d=math.hypot(cx-3440,cy-2600);pad(x0,y0,x1,y1);k=5
    for x in np.arange(x0+7,x1-4,13.5):
        for y in(y0+1.4,y1-1.4):
            if d>1e9 or R_()<.8:put(pick(LEAF),x,y,.1,U(0,6),U(.5,.75))
    for y in np.arange(y0+10,y1-6,13.5):
        for x in(x0+1.4,x1-1.4):
            if R_()<.6:put(pick(LEAF),x,y,.1,U(0,6),U(.5,.75))
    if any(abs(cx-a)<70 and abs(cy-c)<70 for a,c in PARKS):
        b('grass').flat(x0+5,y0+5,x1-5,y1-5,.2);b('paint').rflat(cx,cy,3,150,.22,.78,(.4,.38,.34));b('paint').rflat(cx,cy,3,150,.225,-.78,(.4,.38,.34));[put(pick(LEAF),U(x0+8,x1-8),U(y0+8,y1-8),.1,U(0,6),U(.8,1.3)) for _ in range(38)];return
    if d<290:
        h=(250-d*.42)*U(.75,1.15)
        if R_()<.45:bld(cx,cy,x1-x0-2*k,y1-y0-2*k,U(13,20),pick(['ribbon','punch']),pick(BR),bits=10);tower(cx+U(-18,18),cy+U(-18,18),h)
        else:tower(cx-24,cy-22*pick([1,-1]),h);tower(cx+25,cy+20,h*U(.45,.8));bld(cx-26,cy+30*(1 if R_()<.5 else 1),36,30,U(12,30),'punch',pick(BR))
        return
    al=4.5
    for s in(-1,1):
        x=x0+k;yy0,yy1=(y0+k,cy-al) if s<0 else (cy+al,y1-k)
        while x<x1-k-6:
            w=min(U(15,33),x1-k-x)
            if x1-k-x-w<11:w=x1-k-x
            if R_()<.09 and w<30:b('concrete').flat(x+.5,yy0,x+w-.5,yy1,.18);cars_lot(x+1,yy0+1,x+w-1,yy1-1,.8)
            else:
                f=max(2,int(U(2,5)+max(0,(620-d)/95)*R_()*1.6));dp=(yy1-yy0)*U(.82,1);yc=yy0+dp/2 if s<0 else yy1-dp/2
                bld(x+w/2,yc,w-.1,dp,f*3.5+1,pick(['punch','punch','punch','ribbon']),pick(BR))
                b('paint').box(x+U(3,w-3),cy+s*(al-1.2) if dp>.0 else 0,.18,2.4,1.5,1.5,(.04,.14,.08))
            x+=w
def arterial_marks(xs,ys):
    def seg(ax,c,a0,a1,wide):
        L=a1-a0;mid=(a0+a1)/2;r=(lambda o,m,w,l,mt:b(mt).rflat(c+o,m,w,l,.03,0)) if ax=='y' else (lambda o,m,w,l,mt:b(mt).rflat(m,c+o,l,w,.03,0))
        for o in(-.16,.16):r(o,mid,.12,L,'yellow')
        if wide:
            for s in(-1,1):
                r(s*7.4,mid,.13,L,'white')
                for m in np.arange(a0+4,a1-2,12.2):r(s*3.66,m,.13,3.05,'white')
            r(3.7,a1+.6,7.2,.5,'white');r(-3.7,a0-.6,7.2,.5,'white')
            for e in(a0-3.2,a1+3.2):
                for k in np.arange(-8.4,8.5,1.2):r(k,e,.6,2.8,'white')
    for x in xs:
        for a,c in zip(ys[:-1],ys[1:]):seg('y',x,a+16,c-16,True)
    for y in ys:
        for a,c in zip(xs[:-1],xs[1:]):seg('x',y,a+16,c-16,True)
def traffic(xs,ys,gap=42,avoid=()):
    ok=lambda x,y:not any(math.hypot(x-a,y-c)<r for a,c,r in avoid)
    for x in xs:
        for s in(1,-1):
            for ln in(1.83,5.49):
                y=ys[0]+U(5,40)
                while y<ys[-1]-10:
                    if ok(x+s*ln,y):
                        if ln>5 and R_()<.05:rig(x+s*ln,y,0.02,s*math.pi/2);y+=26
                        else:put(pick(CARS),x+s*ln,y,.02,s*math.pi/2)
                    y+=7+random.expovariate(1/gap)
    for y in ys:
        for s in(1,-1):
            for ln in(1.83,5.49):
                x=xs[0]+U(5,40)
                while x<xs[-1]-10:
                    e=min(abs(x-q) for q in xs)
                    if e>18 and ok(x,y-s*ln):put(pick(CARS),x,y-s*ln,.02,0 if s>0 else math.pi)
                    x+=7+random.expovariate(1/gap)
AVOID=[(3498,2440,34),(3250,2450,34)]
def portyard(coastal):
    x0,x1,y1=1990,2790,2662;b('concrete').flat(x0,2200,x1,y1,.1)
    if coastal:
        b('side').box((x0+x1)/2,2199,-16,x1-x0,2,16.35,(.4,)*3)
        for y in(2212,2230):b('paint').rflat((x0+x1)/2,y,x1-x0,.35,.13,0,(.12,.12,.12))
        for x in(2085,2165,2245,2480,2560,2650):put(CRANE,x,2212,.1)
        for sx,hull in((2160,(.018,.045,.10)),(2590,(.20,.03,.025))):
            for i,P in enumerate(ship(M,CC,hull)):
                for p in P:put(CONT[i],sx+p[0],2181.5+p[1],p[2]-4.25)
            for o in list(lib.COL.objects):
                if o.name.split('.')[0] in('hull','boot','sup','win','dk','br','brw','fun','mast'):
                    if 'done' not in o:o['done']=1;_p=fx((sx,2181.5));o.location=(_p[0],_p[1],0);o.rotation_euler=(0,0,FR[0][2] if FR[0] else 0)
        for x in np.arange(x0+12,x1,24):b('paint').box(x,2202,.1,.9,.9,.8,(.5,.3,.02))
    for r in range(8):
        y=2268+r*42
        if y>2560:break
        for k in range(2):
            xa=2060+k*340
            for i in range(20):
                if R_()<.05:continue
                hb=pick([2,3,4,4,5])
                for j in range(6):
                    c=pick(CONT)
                    for t in range(max(0,hb-pick([0,0,1,2]))):put(c if R_()<.45 else pick(CONT),xa+i*12.9,y+(j-2.5)*2.62-3,.1+t*2.6)
            if R_()<.75:put(RTG,xa+random.randrange(18)*12.9,y,.1)
        for o in(12.5,-14.5):b('yellow').rflat(2390,y+o,680,.15,.13,0)
        for _ in range(5):
            x=U(2060,2740);a=pick([0,math.pi]);kx,ky=rig(x,y+20.5,.12,a,tr=CHAS);put(pick(CONT),kx-5.6*math.cos(a),ky,1.5,a)
    for i in range(16):
        x=2030+i*30
        if i<9:put(EXC,x*.6+820,2585+12*(i%2),.1,U(-.3,.3))
    for x in np.arange(2300,2770,5):
        if R_()<.6:put(pick(TRL),x,2590,.12,math.pi/2)
        if R_()<.3:rig(x,2650,.12,math.pi/2,bob=True)
    for i,x in enumerate((2700,2830)):
        pass
    b('metal').box(2085,2635,.1,130,34,11,(.42,.44,.45),top=b('roof'),tc=(.45,.45,.45))
def yard_steel(x0,y0,x1,y1):
    pad(x0,y0,x1,y1,'gravel');b('metal').box(x0+70,y1-40,.16,110,46,13,(.33,.36,.38),top=b('roof'),tc=(.4,.4,.4))
    for i in range(9):
        for j in range(4):
            x,y=x0+25+i*24,y0+20+j*24;c=pick([(.20,.09,.05),(.16,.17,.18),(.28,.13,.07)])
            for k in range(5):
                for t in range(pick([2,3,4])):b('paint').box(x+(R_()-.5),y-4+k*2,.2+t*.55,18,1.2,.45,c)
def yard_hq(x0,y0,x1,y1):
    pad(x0,y0,x1,y1,'grass');b('concrete').flat(x0+8,y0+8,x1-8,y1-8,.18);b('metal').box(x0+75,y1-38,.18,110,38,11,(.10,.11,.12),top=b('roof'),tc=(.3,.3,.3));b('paint').box(x0+75,y1-38,9.4,110.2,38.2,1.0,(.40,.02,.02))
    for i in range(7):b('paint').box(x0+30+i*15,y1-57.1,.2,9,.3,6,(.5,.51,.52))
    bld(x1-50,y1-34,50,28,12,'office',(.42,.42,.41),.18)
    for i in range(16):
        if R_()<.75:rig(x0+32+i*7,y0+46,.18,math.pi/2,bob=R_()<.4)
        b('yellow').rflat(x0+28.5+i*7,y0+34,.15,26,.2,0)
    cars_lot(x1-85,y0+20,x1-20,y0+70,.6)
def yard_stop(x0,y0,x1,y1):
    pad(x0,y0,x1,y1,'grass');b('asphalt').flat(x0+8,y0+8,x1-8,y1-8,.18);cx=(x0+x1)/2
    for (px,w,l,n) in((cx+30,60,22,8),(cx-60,40,18,5)):
        b('paint').box(px,y0+75,6.2,w,l,1.0,(.60,.60,.60),bottom=True);b('paint').box(px,y0+75,6.35,w+.2,l+.2,.45,(.45,.03,.02))
        for i in range(n):
            x=px-w/2+4+i*(w-8)/(n-1)
            for s in(-1,1):b('paint').box(x,y0+75+s*l*.36,.18,.4,.4,6.1,(.5,.5,.5))
            b('paint').box(x,y0+75,.18,1.0,3,2,(.75,.75,.73))
            if i<n-1 and w>50 and R_()<.7:rig(x+4,y0+82,.18,math.pi/2)
    bld(cx,y1-45,70,28,6,'office',(.45,.40,.33),.18)
    for i in range(20):
        if R_()<.6:rig(x0+30+i*9,y0+42,.18,math.pi/2) if i<8 else None
    b('paint').box(x1-20,y0+18,.18,.7,.7,20,(.5,.5,.5));b('paint').box(x1-20,y0+18,18,9,1,6,(.45,.03,.02))
def yard_tank(x0,y0,x1,y1,mill=False):
    pad(x0,y0,x1,y1,'gravel')
    if mill:
        for i in range(3):b('metal').box(x0+115,y0+40+i*62,.16,190,44,18+6*i,(.20,.17,.15),top=b('roof'),tc=(.25,.22,.2))
        for i in range(4):put(CHIM,x0+40+i*48,y1-10,.1)
        return
    for i in range(4):
        for j in range(int((y1-y0-20)/46)):put(TANK,x0+30+i*44,y0+30+j*46,.1,0,U(.8,1.05))
def _tank():
    lathe('t',[(0,0),(18,0),(18,14),(17.6,14.3),(0,16.2)],(0,0,0),(0,0,1),M['whitep'],40);tube('r',[(18.1*math.cos(t),18.1*math.sin(t),14.6) for t in np.linspace(0,6.283,40)],.07,M['steel'],0);tube('s',[(18.5*math.cos(t),18.5*math.sin(t),1+t*6) for t in np.linspace(0,2.2,16)],.25,M['steel'],0)
TANK=asset('tank',_tank)
def _chim():lathe('c',[(0,0),(4,0),(2.6,62),(2.2,62)],(0,0,0),(0,0,1),M['whitep'],24);lathe('c2',[(2.75,54),(2.66,60)],(0,0,0),(0,0,1),M['red'],24)
CHIM=asset('chim',_chim)
def bigbox(x0,y0,x1,y1):
    pad(x0,y0,x1,y1,'grass');b('asphalt').flat(x0+7,y0+7,x1-7,y1-7,.18);cx=(x0+x1)/2;c=pick([(.50,.44,.35),(.45,.45,.44)]);b('metal').box(cx,y1-52,.18,x1-x0-50,70,10,c,top=b('roof'),tc=(.45,.45,.44));b('office').box(cx,y1-89,.18,50,8,11.5,(.55,.55,.53),snap=4.8,top=b('roof'));b('paint').box(cx,y1-93.2,8,22,.4,2.4,pick([(.02,.1,.4),(.5,.03,.02),(.5,.2,.02)]));roofbits(cx,y1-52,150,70,10.2,14);cars_lot(x0+16,y0+14,x1-16,y1-104,.6)
    for _ in range(26):put(pick(LEAF),pick([U(x0+3,x0+6),U(x1-6,x1-3)]),U(y0,y1),.1,U(0,6),U(.6,.9))
def via():
    GUARD[0]=False
    q,z,w,k=RD['I5'];m=np.where((q[:,0]<4600)&(q[:,1]<4200)&(q[:,1]>2240))[0];d=np.gradient(q,axis=0);d/=np.linalg.norm(d,axis=1)[:,None]
    for i in m[::4]:
        g=z[i]-HZ
        if g>4:
            for s in(-9,9):b('side').box(q[i,0]-d[i,1]*s,q[i,1]+d[i,0]*s,-.4,1.8,1.8,g-1.2,(.5,)*3,math.atan2(d[i,1],d[i,0]))
            b('side').box(q[i,0],q[i,1],g-2.8,2,25,1.4,(.5,)*3,math.atan2(d[i,1],d[i,0]))
def suburb(x0,y0,x1,y1,sx=22,sy=78):
    P=[]
    for y in np.arange(y0,y1,sy):
        b('asphalt').flat(x0,y-4,x1,y+4,-.12);b('yellow').rflat((x0+x1)/2,y,x1-x0,.13,-.10,0)
        for x in np.arange(x0+12,x1-10,sx):
            for s in(-1,1):P.append((x+U(-1,1),y+s*(17+U(0,3)),s))
    for x in np.arange(x0,x1+1,250):b('asphalt').flat(x-4,y0,x+4,y1,-.125)
    off=np.array(OFF[:2]);d,_=RK.query(np.array([p[:2] for p in P])+off)
    for (x,y,s),e in zip(P,d):
        if e<42 or R_()<.06 or min((x-x0)%250,250-(x-x0)%250)<13:continue
        put(pick(HOUSE),x,y,-.25,0 if s>0 else math.pi);b('concrete').rflat(x+s*8.6,y-s*10,5,12,-.13,0)
        if R_()<.5:put(pick(CARS),x+s*8.6,y-s*9,-.12,math.pi/2)
        for _ in range(3):put(pick(LEAF) if R_()<.7 or not CON else pick(CON),x+U(-10,10),y+s*U(8,17),-.4,U(0,6),U(.5,.95))
OFF=(0,0,HZ+.25)
def inrect(p,mn=.3):
    c,a,L,W=obb(p);th=math.atan2(a[1],a[0]);q=p.buffer(.6);best=None
    for sh in((0,0),(.06,0),(-.06,0),(0,.08),(0,-.08)):
        cc=c+a*L*sh[0]+np.array([-a[1],a[0]])*W*sh[1]
        for fl in np.arange(1,mn,-.06):
            for fw in np.arange(1,mn,-.06):
                if best and fl*fw<=best[0]:break
                g=affinity.translate(affinity.rotate(shapely.box(-L*fl/2,-W*fw/2,L*fl/2,W*fw/2),th,origin=(0,0),use_radians=True),*cc)
                if q.contains(g):best=(fl*fw,cc,th,L*fl,W*fw);break
    return best[1:] if best else None
def psplit(p,A,mx,d=0):
    if p.geom_type!='Polygon':return [r for g in parts(p) for r in psplit(g,A,mx,d)]
    if p.is_empty or p.area<20:return []
    c,u,L,W=obb(p)
    if d>8 or (p.area<A and L<mx) or L<16:return [p]
    k=L*U(-.12,.12);v=np.array([-u[1],u[0]]);m=c+u*k;l=LineString([m-v*2000,m+v*2000]).buffer(.05);o=[]
    for q in parts(p.difference(l)):o+=psplit(q,A,mx,d+1)
    return o
def edge(p,inset,step,jit=0):
    for g in parts(p.buffer(-inset)):
        r=g.exterior;d=U(0,step*.5)
        while d<r.length:
            a=np.array(r.interpolate(d).coords[0]);c=np.array(r.interpolate(min(d+1.5,r.length)).coords[0]);t=c-a;n=np.linalg.norm(t)
            if n>.5:yield a,math.atan2(t[1],t[0])
            d+=step+U(-jit,jit)
def padp(p,top):b('side').wall(p,0,.16);b('p_'+top,top).poly(p,.16)
def park(p):
    padp(p,'grass');c,u,L,W=obb(p);v=np.array([-u[1],u[0]])
    for a in(u*L+v*W,u*L-v*W):
        g=LineString([c-a/2,c+a/2]).buffer(1.6).intersection(p.buffer(-1));b('p_side2','concrete').poly(g,.185)
    x0,y0,x1,y1=p.bounds
    for _ in range(int(p.area/170)):
        q=(U(x0,x1),U(y0,y1))
        if p.buffer(-4).contains(Point(q)):put(pick(LEAF),*q,.1,U(0,6),U(.7,1.35))
def fill_urban(p,z):
    c=np.array(p.centroid.coords[0]);d=float(np.hypot((c[0]-CEN[0])*.9,c[1]-CEN[1]));sh=SH.distance(p.centroid)
    if R_()<.045 or (COAST[0] and sh<85 and R_()<.5):return park(p)
    padp(p,'side')
    for a,t in edge(p,1.6,14,3):
        if R_()<.55:put(pick(LEAF),*a,.1,U(0,6),U(.5,.78))
    core=max(0,1-d/520)
    for q in psplit(p.buffer(-4),900+1500*core,38+18*core):
        g=inrect(q)
        if not g or min(g[2:])<8:continue
        cc,th,L,W=g;FR[0]=(cc[0],cc[1],th,0,0);x=R_()
        if z=='mid' and x<.13:b('asphalt').flat(-L/2,-W/2,L/2,W/2,.18);cars_lot(-L/2+1,-W/2+1,L/2-1,W/2-1,.8)
        elif d<430 and L>24 and W>20 and x<.25+.5*core:
            h=(30+215*math.exp(-(d/235)**2))*U(.55,1.2);k=min(44,L);m=min(42,W);bld(0,0,L-.4,W-.4,U(8,18),pick(['ribbon','punch']),pick(BR),bits=4)
            if h>30:tower2(0,0,h,k*.86,m*.86)
        else:
            f=max(1,int(U(1.5,4.4)+core*9*R_()+(2 if d<700 else 0)*R_()));bld(0,0,L-.3,W*U(.82,1)-.3,f*3.5+1.2,pick(['punch','punch','punch','ribbon']),pick(BR))
        FR[0]=None
def tower2(x,y,H_,w,l):
    st=pick(['glass','glass','ribbon','punch']);c=((.10,.14,.17) if st=='glass' else pick(BR[2:]));z=.16;kind=R_()
    for f,s in(((.9,1),(.1,.8)) if kind<.45 else ((.55,1),(.3,.82),(.15,.6)) if kind<.8 else ((.7,1),(.3,.55))):
        bld(x,y,w*s,l*s,H_*f,st,c,z,bits=3);z+=H_*f
    if H_>165 and R_()<.6:put(MAST,x,y,z)
YARDS=[]
def fill_ind(p):
    padp(p,'grass')
    for a,t in edge(p,3.5,19,5):
        if R_()<.6:put(pick(LEAF),*a,.1,U(0,6),U(.55,1))
    g=inrect(p.buffer(-2),.4)
    for q in ([p.buffer(-2)] if g and g[2]*g[3]>.62*p.area else psplit(p.buffer(-3),26000,235)):lot(q)
def lot(p):
    g=inrect(p,.35)
    if g and g[3]>104 and g[2]>118 and g[2]*g[3]>.4*p.area:
        cc,th,L,W=g
        if R_()<.5:th+=math.pi
        L=min(L,470);W=min(W,235);FR[0]=(cc[0],cc[1],th,0,0);NOPAD[0]=True;A=(-L/2,-W/2,L/2,W/2)
        if L>188 and W>148 and YARDS:YARDS.pop(0)(*A)
        else:warehouse(*A)
        NOPAD[0]=False;FR[0]=None;return
    b('concrete' if R_()<.6 else 'asphalt').poly(p.buffer(-4),.175)
    for q in psplit(p.buffer(-7),3400,72):
        h=inrect(q)
        if h and min(h[2:])>12:cc,th,L,W=h;FR[0]=(cc[0],cc[1],th,0,0);b('metal').box(0,W*.13,.17,L*.86,W*.6,U(5.5,11),pick([(.5,.5,.48),(.32,.36,.40),(.42,.30,.22),(.25,.30,.27)]),top=b('roof'),tc=pick([(.45,.45,.44),(.25,.25,.25),(.35,.2,.15)]));cars_lot(-L*.42,-W*.46,L*.42,-W*.22,.5);FR[0]=None
def fill_sub(p):
    padp(p,'grass');h=0
    for a,t in edge(p,15,U(21,25),1.5):
        c,s=math.cos(t),math.sin(t)          # polygon runs counter-clockwise: outside is to the right
        o=(s,-c) if p.exterior.is_ccw else (-s,c)
        ha=math.atan2(o[1],o[0])+math.pi/2
        if R_()<.07:continue
        put(pick(HOUSE),*a,.12,ha);x=a+np.array([math.cos(ha),math.sin(ha)])*8.6+np.array(o)*9.5;b('concrete').rflat(x[0],x[1],5,11,.18,ha)
        if R_()<.55:put(pick(CARS),*x,.18,ha+math.pi/2*(1 if R_()<.5 else -1))
        for sg in(-1,1):
            if R_()<.75:y=a+np.array([math.cos(ha),math.sin(ha)])*sg*11-np.array(o)*U(3,13);put(pick(LEAF) if R_()<.75 or not CON else pick(CON),*y,.0,U(0,6),U(.6,1.1))
    for g in parts(p.buffer(-34)):
        for _ in range(int(g.area/420)):x0,y0,x1,y1=g.bounds;q=(U(x0,x1),U(y0,y1));put(pick(LEAF),*q,.0,U(0,6),U(.7,1.2))
COAST=[True]
def along(q):
    d=np.gradient(q,axis=0);d/=np.linalg.norm(d,axis=1)[:,None];return d,np.c_[-d[:,1],d[:,0]]
def rib(q,o0,o1,z,m,mask=None):
    d,n=along(q);a=q+n*o0;c=q+n*o1
    for i in range(len(q)-1):
        if mask is None or (mask[i] and mask[i+1]):b(m).quad((*a[i],z),(*a[i+1],z),(*c[i+1],z),(*c[i],z))
def city(coastal):
    COAST[0]=coastal;inv=None if coastal else (lambda g:affinity.rotate(affinity.translate(g,CA[0]-CB[0],CA[1]-CB[1]),-BROT,origin=CA));urb=URB if coastal else inv(URBB)
    BK,ar,st,pav=plan(coastal,urb,inv);YARDS[:]=[lambda *a:yard_tank(*a,not coastal),yard_hq,yard_steel,yard_stop,warehouse,bigbox]
    if coastal:pp=port_poly();pav=unary_union([pav,pp.buffer(14).intersection(LAND.buffer(-3))])
    b('asphalt').poly(pav,0);BK.sort(key=lambda t:t[0].centroid.x)
    for p,z in BK:{'cbd':fill_urban,'mid':fill_urban}.get(z,lambda p,z:None)(p,z) if z in('cbd','mid') else fill_ind(p) if z=='ind' else fill_sub(p)
    if coastal:
        FR[0]=(QA[0],QA[1],math.atan2(QB[1]-QA[1],QB[0]-QA[0]),1990,2199);portyard(True);FR[0]=None
        pr=LAND.buffer(13).difference(LAND.buffer(-15)).intersection(shapely.box(2790,1880,4000,2600)).difference(port_poly().buffer(12));padp(pr,'side')
        b('side').wall(pr,-9,.17,(.42,)*3)
        ln=LineString([p for p in SHORE if 2850<p[0]<3980]);q=np.array(ln.segmentize(12).coords);d,n=along(q)
        rib(q,4,9,.19,'grass')
        for i in range(len(q)):put(pick(LEAF),*(q[i]+n[i]*6.5),.1,U(0,6),U(.6,.85))
        for x in(3080,3190,3300,3420,3530):      # marina
            i=int(np.argmin(abs(SHORE[:,0]-x)));y=SHORE[i,1];b('paint').box(x,y-73,-3.6,3.2,126,.6,(.34,.27,.19))
            for k in range(9):
                b('paint').box(x,y-29-k*12,-3.6,24,1.2,.55,(.34,.27,.19))
                for s in(-1,1):
                    if R_()<.75:put(BOAT,x+s*8.5,y-24-k*12,-4.25,0 if s>0 else math.pi,U(.7,1.15))
    # main roads: two are tree-lined boulevards, the rest carry a centre line
    cr_=[LineString(a) for a in ar];nodes=[]
    for i in range(len(ar)):
        for j in range(i):
            g=cr_[i].intersection(cr_[j]);nodes+=[np.array(p.coords[0]) for p in (g.geoms if hasattr(g,'geoms') else [g]) if p.geom_type=='Point']
    nd=np.array(nodes);uq=[]
    for c in nd:
        if all(np.hypot(*(c-e))>30 for e in uq):uq.append(c)
    b0=[LineString(warp(crs(ART[k],12))) for k in(0,4)]
    for q in ar:
        d,n=along(q);far=np.array([min(np.hypot(*(p-c)) for c in uq) for p in q]);m=far>19;bou=any(l.distance(Point(q[len(q)//2]))<3 for l in b0)
        if bou:rib(q,-1.5,1.5,.17,'grass',m);[rib(q,o-.12,o+.12,.18,'side',m) for o in(-1.5,1.5)];[put(pick(LEAF),*q[i],.1,U(0,6),U(.6,.85)) for i in range(len(q)) if m[i] and R_()<.8]
        else:[rib(q,o-.06,o+.06,.03,'yellow',m) for o in(-.2,.2)]
        for o in(-9.2,9.2):rib(q,o-.07,o+.07,.03,'white',m)
        s=np.r_[0,np.cumsum(np.hypot(*np.diff(q,axis=0).T))]
        def at(t):i=min(np.searchsorted(s,t),len(q)-1);j=max(i-1,0);f=(t-s[j])/max(s[i]-s[j],1e-6);return q[j]+(q[i]-q[j])*f,d[i],n[i],far[i]
        for t in np.arange(4,s[-1]-4,12.2):
            p,dd,nn,f=at(t)
            if f>21:
                for o in(-5.4,5.4):x=p+nn*o;b('white').rflat(x[0],x[1],3.05,.13,.03,math.atan2(dd[1],dd[0]))
        for t in np.arange(15,s[-1]-10,42):
            p,dd,nn,f=at(t);a=math.atan2(nn[1],nn[0])
            if f>16:put(LAMP,*(p-nn*13.3),.1,a);put(LAMP,*(p+nn*13.3),.1,a+math.pi)
        for sg in(1,-1):
            for ln in(3.5,7.3):
                t=U(5,40)
                while t<s[-1]-8:
                    p,dd,nn,f=at(t);a=math.atan2(dd[1],dd[0])+(0 if sg>0 else math.pi)
                    if f>15 and not any(math.hypot(*(p-nn*sg*ln-np.array(A[:2])))<A[2] for A in AVOID[-1:]):
                        if ln>5 and R_()<.07:rig(*(p-nn*sg*ln),.02,a);t+=24
                        else:put(pick(CARS),*(p-nn*sg*ln),.02,a)
                    t+=8+random.expovariate(1/34)
        for c in uq:                             # signals and crosswalks where main roads meet
            i=int(np.argmin(np.hypot(*(q-c).T)))
            if np.hypot(*(q[i]-c))>8:continue
            for sg in(1,-1):
                j=min(max(i+sg*2,0),len(q)-1)
                if j==i:continue
                t=(q[j]-c)/np.linalg.norm(q[j]-c);nn=np.array([-t[1],t[0]]);p=c+t*14;a=math.atan2(t[1],t[0])
                for k in np.arange(-8.2,8.3,1.2):x=p+nn*k;b('white').rflat(x[0],x[1],2.8,.6,.035,a)
                x=c-t*13+nn*-13.3;x=c+t*12.5+nn*13.3;put(SIGG if abs(t[1])>.6 else SIGR,x[0],x[1],.1,a-math.pi/2+math.pi)
    for q,z,g in st:
        d,n=along(q);L=np.hypot(*np.diff(q,axis=0).T).sum()
        if z!='sub':[rib(q,o-.05,o+.05,.03,'yellow') for o in((-.13,.13) if z=='ind' else (0,))]
        for i in range(len(q)):
            a=math.atan2(d[i,1],d[i,0])
            for sg in(1,-1):
                if z in('cbd','mid') and R_()<.62:put(pick(CARS),*(q[i]-n[i]*sg*(g/2-1.5)),.02,a+(0 if sg>0 else math.pi))
                if R_()<(.12 if z!='sub' else .04):put(pick(CARS),*(q[i]-n[i]*sg*1.75),.02,a+(0 if sg>0 else math.pi))
        if z=='ind' and R_()<.7:i=len(q)//2;rig(*(q[i]-n[i]*2),.02,math.atan2(d[i,1],d[i,0]))
    PAVS.append(pav if coastal else toB(pav))
PAVS=[]
def _boat():
    loft('h',[[(x,-w,1.1),(x,-w*.75,0),(x,w*.75,0),(x,w,1.1)] for x,w in((-5,1.5),(0,1.7),(3.5,1.2),(5.6,.1))],M['whitep']);box('c',(-.6,0,1.6),(4.4,2.0,1.1),M['glassd'],.15);box('t',(-.8,0,2.25),(4.6,2.2,.12),M['whitep'],.04)
BOAT=asset('boat',_boat)
def text(t,p,s,rot):
    c=bpy.data.curves.new('tx','FONT');c.body=t;c.size=s;c.align_x='CENTER';c.align_y='CENTER';o=bpy.data.objects.new('tx',c);lib.COL.objects.link(o);o.location=p;o.rotation_euler=rot;c.materials.append(M['whitep'])
def panel(cx,z,w,h,L):
    """green sign facing -x (towards traffic heading +x), centred across y"""
    box('pb',(0,cx,z),(.10,w+.24,h+.24),M['whitep'],.04);box('pg',(-.04,cx,z),(.10,w,h),M['signg'],.04)
    for i,(t,s) in enumerate(L):text(t,(-.10,cx,z+h/2-(i+.55)*h/len(L)),s,(R(90),0,R(-90)))
def gantry(P):
    """right shoulder at y=-16; arm over the lanes"""
    cyl('p',(.4,-16.6,0),(.4,-16.6,7.6),.24,M['steel'],16);y1=P[-1][0]+P[-1][2]/2
    for z in(6.2,7.4):cyl('a',(.35,-16.6,z),(.35,y1,z),.10,M['steel'],10)
    for y in np.arange(-15,y1,1.4):tube('x',[(.35,y,6.2),(.35,y+.7,7.4)],.05,M['steel'],0)
    for cx,z,w,h,L in P:panel(cx,z,w,h,L)
def gore(t):
    for y in(-.7,.7):cyl('p',(.1,y,0),(.1,y,1.7),.06,M['steel'],8)
    panel(0,2.5,2.3,1.6,t)
GC={}
def sign(head,to,n,name):
    k=(head,to,n,name)
    if k not in GC:GC[k]=asset('g%d'%len(GC),gantry,[(-13.6,7.1,5.8,3.5,[(f'EXIT {n}',.7),(name,.86),('RIGHT LANE',.55)]),(-6.4,7.1,7.4,3.5,[(f'{head}  5',.86),(to,.92)])])
    return GC[k]
NAMES=['Harbor Blvd','City Center','Alder St','Mill Rd','Marine Dr','Fir St']
GORE=asset('gore',gore,[('EXIT',.62),('ONLY',.62)])
# ---------------------------------------------------------------- terrain, roads, countryside
FC=np.array([(.30,.215,.075),(.115,.15,.035),(.07,.105,.025),(.17,.115,.07),(.20,.21,.06),(.36,.28,.12),(.10,.135,.03)])
def fields(x,y):
    a=.32;u=(x*math.cos(a)+y*math.sin(a));v=(-x*math.sin(a)+y*math.cos(a));i=np.floor(u/330);j=np.floor((v+90*np.mod(i,2))/210);fu=u/330-i;fv=(v+90*np.mod(i,2))/210-j
    r=np.mod(np.sin(i*127.1+j*311.7)*43758.5,1);e=np.minimum(np.minimum(fu,1-fu)*330,np.minimum(fv,1-fv)*210);return FC[(r*len(FC)).astype(int)],e,r
def farm(x,y,h):
    d=D(x,y)+(fbm(x+5e3,y,2300,4)-.47)*3400;return ss(750,450,d)*ss(-3300,-2700,d)*(h>1.5)*(1-ss(0,.03,np.maximum(cityA(x,y,260),cityB(x,y,260))))*(fbm(x,y,1300,3)<.60)
CUT=[(2425,6925,165),(2900,6380,150),(3350,6050,170)]
def cut(x,y):return np.max([1-ss(r*.85,r,np.hypot(x-a,y-c)+60*(fbm(x,y,150,3)-.45)) for a,c,r in CUT],0)
def forest(x,y,h):
    d=D(x,y)+(fbm(x+5e3,y,2300,4)-.47)*3400;n=fbm(x,y,700,4);f=np.maximum(ss(200,700,d),ss(-2300,-2900,d))*(n>.27)+(1-farm(x,y,h))*(n>.52)*.8+(x+y>26500)*.8
    f=f*(h>2.5)*(h<860+200*n)*(1-ss(0,.02,np.maximum(cityA(x,y,60),cityB(x,y,60))))*(1-cut(x,y))*(np.hypot(x-RED[0],(y-RED[1])*1.15)>470)
    return np.clip(f,0,1)
def tcol(x,y,h,sl):
    n=fbm(x,y,240,4)[...,None];g=np.array([.075,.095,.028])*(1-n)+np.array([.13,.125,.045])*n;f=forest(x,y,h)[...,None];c=g*(1-f)+np.array([.028,.036,.016])*f
    fc,e,r=fields(x,y);fm=(farm(x,y,h)*ss(2,9,e))[...,None];c=c*(1-fm)+fc*fm
    k=cut(x,y)[...,None];c=c*(1-k)+(np.array([.075,.046,.027])*(1-n)+np.array([.050,.058,.018])*n)*k
    rk=np.maximum(ss(.62,1.0,sl),ss(780,1000,h))[...,None];c=c*(1-rk)+np.array([.19,.175,.155])*rk
    q=(1-ss(400,470,np.hypot(x-RED[0],(y-RED[1])*1.15)))[...,None];band=.75+.5*np.mod(h/15,1)[...,None];c=c*(1-q)+np.array([.36,.17,.095])*band*q
    sn=(ss(900,1120,h+90*(fbm(x,y,200,3)-.5))*ss(1.35,.75,sl))[...,None];c=c*(1-sn)+np.array([.80,.83,.87])*sn
    b_=(ss(4.5,1.8,h))[...,None]*(1-ss(0,.5,cityA(x,y))[...,None]);return c*(1-b_)+np.array([.30,.26,.19])*b_
def patch(n,x0,y0,x1,y1,s,hole=None,dz=0):
    X,Y=np.meshgrid(np.arange(x0,x1+s*.5,s,float),np.arange(y0,y1+s*.5,s,float));h=H(X,Y,s);gy,gx=np.gradient(h,s);c=tcol(X,Y,h,np.hypot(gx,gy));keep=None
    if hole:
        mx,my=(X[:-1,:-1]+s/2),(Y[:-1,:-1]+s/2);keep=~((mx>hole[0])&(my>hole[1])&(mx<hole[2])&(my<hole[3]))
    return grid(n,X,Y,h+dz,M['terrain'],c,keep=keep)
def ribbon(q,z,off0,off1,dz,m,uv=True):
    d=np.gradient(q,axis=0);d/=np.linalg.norm(d,axis=1)[:,None];nrm=np.c_[-d[:,1],d[:,0]];a=q+nrm*off0;c=q+nrm*off1
    return grid('rib',np.stack([a[:,0],c[:,0]],1),np.stack([a[:,1],c[:,1]],1),np.stack([z,z],1)+dz,M[m])
def roads():
    W2=lambda n:'gravel' if n=='Quarry' else 'mud'
    for n,(q,z,w,k) in RD.items():
        if k=='dirt' or n=='Quarry':
            if n=='Quarry' or REG or 'ridge' not in VIEWS:ribbon(q,z,-w,w,.25,W2(n))
            continue
        d,nn=along(q);g=H(*q.T,4,roads=False);el=ELEV[n];ls=();L=np.r_[0,np.cumsum(np.hypot(*np.diff(q,axis=0).T))]
        ribbon(q,z,-w,w,.15 if k=='ramp' else .18,'asphalt');line=lambda o,m,s=.09:ribbon(q,z,o-s,o+s,.24,m)
        if k=='hwy':
            [line(o,'white') for o in(-w+1.2,w-1.2)];[line(o,'yellow') for o in(-1.3,1.3)];ls=(5.0,-5.0,8.66,-8.66)
            for i in range(len(q)-1):
                a,c=q[i],q[i+1]
                for s in(-1,1):b('side').quad((*(a+nn[i]*s*.32),z[i]+.18),(*(c+nn[i+1]*s*.32),z[i+1]+.18),(*(c+nn[i+1]*s*.1),z[i+1]+1.15),(*(a+nn[i]*s*.1),z[i]+1.15),(.5,)*3)
        elif k=='us':ribbon(q,z,-2.2,2.2,.27,'grass');[line(o,'white') for o in(-w+1.1,w-1.1)];[line(o,'yellow') for o in(-2.6,2.6)];ls=(6.2,-6.2)
        elif k=='ramp':line(-w+.6,'white');line(w-.6,'yellow')
        else:[line(o,'white') for o in(-3.8,3.8)];[line(o,'yellow',.06) for o in(-.16,.16)]
        for o in ls:
            for i in range(0,len(q)-1,2):
                a=q[i]+nn[i]*o;c=a+d[i]*3.2;s=nn[i]*.08;zz=z[i]+.25;z2=zz+(z[i+1]-z[i])*.4;b('white').quad((*(a+s),zz),(*(c+s),z2),(*(c-s),z2),(*(a-s),zz))
        br=(z-g>2.6)&(el|(RT.query(q)[0]<130)|(z-g>5)&(k!='ramp'))
        for i in range(len(q)-1):
            if br[i]:
                for s in(-1,1):
                    a=q[i]+nn[i]*w*s;c=q[i+1]+nn[i+1]*w*s;a2=q[i]+nn[i]*(w-.4)*s;c2=q[i+1]+nn[i+1]*(w-.4)*s
                    b('side').quad((*a,z[i]-1.7),(*c,z[i+1]-1.7),(*c,z[i+1]+1.1),(*a,z[i]+1.1),(.5,)*3);b('side').quad((*a2,z[i]),(*c2,z[i+1]),(*c2,z[i+1]+1.1),(*a2,z[i]+1.1),(.5,)*3);b('side').quad((*a,z[i]+1.1),(*c,z[i+1]+1.1),(*c2,z[i+1]+1.1),(*a2,z[i]+1.1),(.5,)*3)
                b('side').quad(*[(*p,h) for p,h in((q[i]-nn[i]*w,z[i]-1.7),(q[i]+nn[i]*w,z[i]-1.7),(q[i+1]+nn[i+1]*w,z[i+1]-1.7),(q[i+1]-nn[i+1]*w,z[i+1]-1.7))],(.5,)*3)
                clear=min([cKDTree(RD[m][0]).query(q[i])[0]-RD[m][2] for m in RD if RD[m][3] in('two','us')]+[99]) if i%5==0 else 0
                if i%5==0 and z[i]-g[i]>4 and clear>4:
                    a=math.atan2(d[i,1],d[i,0]);b('side').box(q[i,0],q[i,1],z[i]-2.9,2,w*1.7,1.4,(.5,)*3,a)
                    for s in((-.55,.55) if w>8 else (0,)):x=q[i]+nn[i]*w*s;b('side').box(x[0],x[1],g[i]-6,1.8,1.8,z[i]-g[i]+3.4,(.5,)*3,a)
            elif k in('hwy','ramp','us') and (z[i]-g[i]>1.6 or k=='ramp'):          # guardrail
                for s in((-1,1) if k!='ramp' else (-1,)):
                    a=q[i]+nn[i]*(w+.3)*s;c=q[i+1]+nn[i+1]*(w+.3)*s;b('rail','steel').quad((*a,z[i]+.45),(*c,z[i+1]+.45),(*c,z[i+1]+.8),(*a,z[i]+.8));b('rail','steel').box(a[0],a[1],z[i]-.3,.12,.12,1.0)
        if k=='hwy':
            for i in range(4,len(q)-4,7):
                if el[i]:
                    for s in(-1,1):p=q[i]+nn[i]*(w-.2)*s;put(LAMP,*p,z[i]+.8,math.atan2(-nn[i,1]*s,-nn[i,0]*s))
        i=0
        while i<len(q):
            s=pick([1,-1]) if k!='ramp' else 1;o=s*pick({'hwy':[3.2,6.8,10.5],'us':[4.4,8.0],'ramp':[0]}.get(k,[1.95]));p=q[i]-nn[i]*o;a=math.atan2(d[i,1],d[i,0])+(0 if s>0 else math.pi)
            if not any(math.hypot(p[0]-A,p[1]-C)<r_ for A,C,r_ in AVOID):
                if R_()<({'hwy':.28,'us':.2,'ramp':.1}.get(k,.12)) and 4<i<len(q)-4:rig(p[0],p[1],z[i]+.2,a)
                else:put(pick(CARS),p[0],p[1],z[i]+.2,a)
            i+=random.randrange(2,8) if k=='hwy' else random.randrange(6,30) if k in('us','ramp') else random.randrange(12,60)
    qf,zf,wf,_=RD['I5'];dq,nq=along(qf)                                        # overhead signs before each interchange
    sq=np.r_[0,np.cumsum(np.hypot(*np.diff(qf,axis=0).T))];iA=int(np.argmin(np.hypot(*(qf-CEN).T)));iB=int(np.argmin(np.hypot(*(qf-np.array(CB)).T)));m=0
    for c,kd in IX:
        i=int(np.argmin(np.hypot(*(qf-c).T)))
        if np.hypot(*(qf[i]-c))>40:continue
        nm=min((np.hypot(*(np.array(p)-c)),t) for p,t in((PINE,'Pinecrest'),((10200,9300),'Cedar Creek'),((7480,6420),'Weigh Station'),((5909,2443),'South Valley')));nm=nm[1] if nm[0]<250 else NAMES[m%6];m+=1
        for a in(1,-1):                      # a=+1: sign read by traffic running back along the curve (north)
            j=_go(qf,i,a*325);to=('Cascade Falls' if i>iB else 'North Pass') if a>0 else ('Harbor City' if i<iA else 'River Bridge')
            put(sign('NORTH' if a>0 else 'SOUTH',to,1+int((sq[-1]-sq[i])/1609),nm),*qf[j],zf[j]+.2,math.atan2(dq[j,1],dq[j,0])+(math.pi if a>0 else 0))
def gz(x,y):return float(H(np.array([x]),np.array([y]),4)[0])
def plot(cx,cy,w,l,m,a=0):
    z=gz(cx,cy)+.35;b(m).rflat(cx,cy,w,l,z,a);b('side').box(cx,cy,z-6,w,l,5.98,(.4,.38,.34),a);return z
def barn(x,y,a):
    z=gz(x,y);c=pick([(.30,.035,.025),(.52,.52,.5),(.30,.035,.025)]);b('metal').box(x,y,z-1,16,28,7,c,a);cs,sn=math.cos(a),math.sin(a);f=lambda u,v,w:(x+u*cs-v*sn,y+u*sn+v*cs,z+w)
    for s in(-1,1):b('roof').quad(f(s*9,-15,5.6),f(s*9,15,5.6),f(0,15,10.5),f(0,-15,10.5),(.30,.31,.32))
    for v in(-14,14):b('paint').quad(f(-8,v,6),f(8,v,6),f(0,v,10.4),f(0,v,10.4),c)
    for i in range(random.randrange(1,5)):put(SILO,x+cs*(16+i*8),y+sn*(16+i*8),z-.3,0,U(.8,1.2))
SILO=asset('silo',lambda:lathe('s',[(0,0),(3.4,0),(3.4,13),(.5,15.6),(0,15.6)],(0,0,0),(0,0,1),mat('Galv',(.55,.57,.58),.7,.38),28))
def _wt():
    for i in range(6):a=i*math.pi/3;tube('l',[(6*math.cos(a),6*math.sin(a),0),(5*math.cos(a),5*math.sin(a),28)],.3,M['whitep'],1)
    lathe('t',[(0,26),(4,27),(6.5,30),(6.5,36),(3.5,39.5),(0,40.5)],(0,0,0),(0,0,1),M['whitep'],32);cyl('p',(0,0,0),(0,0,27),.7,M['whitep'],12)
WT=asset('wt',_wt)
def rural():
    # sawmill
    z=plot(4560,4790,300,210,'gravel',.6)
    for i,(u,v,w,l,h) in enumerate(((-60,30,90,36,14),(40,55,60,28,10),(70,-10,40,60,9))):
        x=4560+u*math.cos(.6)-v*math.sin(.6);y=4790+u*math.sin(.6)+v*math.cos(.6);b('metal').box(x,y,z,w,l,h,(.24,.28,.25),.6,top=b('roof'),tc=(.36,.37,.36))
    for i in range(16):
        u=-120+(i%8)*18;v=-85+(i//8)*20;put(LOGP,4560+u*math.cos(.6)-v*math.sin(.6),4790+u*math.sin(.6)+v*math.cos(.6),z,.6+math.pi/2)
    put(CHIM,4600,4850,z,0,.6)
    # Pinecrest
    q,zz,w,k=RD['Town'];
    for i in range(6,95,2):
        d=q[i+1]-q[i];d/=np.linalg.norm(d);nn=np.array([-d[1],d[0]]);a=math.atan2(d[1],d[0])
        for s in(-1,1):
            p=q[i]+nn*s*(27+U(0,4));zg=gz(*p)
            if RT.query(p)[0]<130 or R_()<.12 or RK.query(p)[0]<20:continue
            if 12<i<52:h=U(4.5,8);b('punch').box(p[0],p[1],zg-1.5,15.5,20,h+1.5,pick(BR),a,snap=3.2,top=b('roof'),tc=(.25,.25,.25));[put(pick(CARS),*(q[i]+nn*s*(11)+d*U(-6,6)),zg+.1,a+math.pi/2) for _ in range(1)]
            else:put(pick(HOUSE),p[0],p[1],zg,a+(0 if s>0 else math.pi))
            for r in(60,95):
                p2=q[i]+nn*s*r+d*U(-3,3)
                if i%4==0 and RK.query(p2)[0]>35:put(pick(HOUSE),p2[0],p2[1],gz(*p2),a+(0 if s>0 else math.pi));put(pick(LEAF),p2[0]+12,p2[1]+9,gz(*p2)-.2,U(0,6),U(.7,1.2))
    put(WT,6720,5330,gz(6720,5330))
    for cx,cy,a in((6300,5560,.75),(7480,6440,.85),(9420,7560,1.2)):
        z=plot(cx,cy,150,110,'asphalt',a);c,s=math.cos(a),math.sin(a);b('paint').box(cx,cy,z+6,46,20,1,(.6,.6,.6),a,bottom=True);b('paint').box(cx,cy,z+6.2,46.2,20.2,.4,(.45,.03,.02),a);b('office').box(cx-s*38,cy+c*38,z,40,18,6,(.45,.4,.33),a,snap=4.8,top=b('roof'))
        for u in(-18,-6,6,18):
            for v in(-7,7):b('paint').box(cx+u*c-v*s,cy+u*s+v*c,z,.5,.5,6.1,(.5,.5,.5),a)
        for i in range(9):rig(cx+(-50+i*6)*c+38*s,cy+(-50+i*6)*s-38*c,z,a+math.pi/2)
    # farms
    for _ in range(90):
        x,y=U(5200,13500),U(3300,9600)
        if farm(np.array([x]),np.array([y]),np.array([20.]))[0]>.9 and RK.query((x,y))[0]>60 and RT.query((x,y))[0]>160:
            a=.32+pick([0,math.pi/2]);barn(x,y,a);put(pick(HOUSE),x+34,y+20,gz(x+34,y+20),a);[put(pick(LEAF),x+U(-50,60),y+U(-50,60),gz(x,y)-.4,U(0,6),U(.8,1.5)) for _ in range(7)]
    # quarry
    zf=105.3
    for i in range(7):x,y=RED[0]+U(-80,80),RED[1]+U(-70,60);put(EXC,x,y,zf,U(0,6),1.4)
    b('metal').box(RED[0]-40,RED[1]+45,zf-1,34,16,17,(.45,.3,.05),.4,top=b('roof'))
    for i in range(4):put(PILE,RED[0]+50-i*34,RED[1]-62,zf-.3,0,U(.8,1.3))
    zt=gz(2300,7050);[put(LOGP,2300+U(-55,45),7050+U(-50,40),zt,U(0,6)) for _ in range(5)]
PILE=asset('pile',lambda:lathe('p',[(13,0),(9,3.2),(4,7.2),(.8,9.2),(0,9.3)],(0,0,0),(0,0,1),M['rock'],26))
def trees(focus=None,fr=0):
    rg=np.random.default_rng(3)
    def field(x0,y0,x1,y1,s,kids,sc,th=.35,excl=None,mr=9):
        X,Y=np.meshgrid(np.arange(x0,x1,s),np.arange(y0,y1,s));x=(X+rg.uniform(-.48,.48,X.shape)*s).ravel();y=(Y+rg.uniform(-.48,.48,X.shape)*s).ravel()
        if excl:m=np.hypot(x-excl[0],y-excl[1])>excl[2];x,y=x[m],y[m]
        h=H(x,y,16);f=forest(x,y,h);m=(f>th)&(rg.random(len(x))<f*1.1);x,y,h=x[m],y[m],h[m];d,i=RK.query(np.c_[x,y]);m=d>RI[i,1]+mr;m&=RT.query(np.c_[x,y])[0]>95;x,y,h=x[m],y[m],h[m]
        k=rg.integers(0,len(kids),len(x));sz=rg.uniform(.65,1.15,len(x))*sc*(1-.35*ss(600,950,h));print('trees',len(x))
        for j,c in enumerate(kids):q=k==j;scatter('tr',np.c_[x[q],y[q],h[q]-.8,rg.uniform(0,6.28,q.sum()),sz[q]],c)
    field(0,0,16000,16000,21,CONL,1.15,excl=(*focus,fr) if focus else None)
    if focus:field(focus[0]-fr,focus[1]-fr,focus[0]+fr,focus[1]+fr,6.2,CON,1,mr=2.5)
    # hedgerows and farm trees
    x,y=rg.uniform(4600,15900,60000),rg.uniform(200,13500,60000);h=H(x,y);_,e,r=fields(x,y);m=(farm(x,y,h)>.5)&(e<5)&(np.mod(r*7,1)<.6);m&=RK.query(np.c_[x,y])[0]>24;m&=RT.query(np.c_[x,y])[0]>95;x,y,h=x[m],y[m],h[m]
    for j,c in enumerate(LEAF):q=np.arange(len(x))%3==j;scatter('hg',np.c_[x[q],y[q],h[q]-.4,rg.uniform(0,6,q.sum()),rg.uniform(.7,1.5,q.sum())],c)
def green(foc):
    rg=np.random.default_rng(8)
    for x0,y0,x1,y1 in((1300,2200,5200,5200),(10100,9100,14000,13000))[:len(PAVS)]:
        x,y=rg.uniform(x0,x1,15000),rg.uniform(y0,y1,15000);ca=np.maximum(cityA(x,y,1),cityB(x,y,1));ins=shapely.contains_xy(PAVS[0 if x0<5e3 else 1].buffer(4),x,y);h=H(x,y);m=~ins&(h>2.2)&(fbm(x,y,170,3)>.41)&(RT.query(np.c_[x,y])[0]>100);d,i=RK.query(np.c_[x,y]);m&=d>RI[i,1]+8;x,y,h=x[m],y[m],h[m]
        for j,c in enumerate(LEAF):q=np.arange(len(x))%3==j;scatter('gr',np.c_[x[q],y[q],h[q]-.4,rg.uniform(0,6,q.sum()),rg.uniform(.7,1.5,q.sum())],c)
def riverw():
    d=np.gradient(RIVER,axis=0);d/=np.linalg.norm(d,axis=1)[:,None];nn=np.c_[-d[:,1],d[:,0]];w=(RW+30)[:,None];a=RIVER+nn*w;c=RIVER-nn*w;z=RZ-1.4;z=np.where(coast(*RIVER.T)<200,-.05,z);grid('river',np.stack([a[:,0],c[:,0]],1),np.stack([a[:,1],c[:,1]],1),np.stack([z,z],1),M['water'])
# ---------------------------------------------------------------- views
_sq=warp(crs(ART[4],12));_si=int(np.argmin(np.hypot(*(_sq-np.array([3560.,2900.])).T)));_sd=_sq[_si]-_sq[_si-1];_sd/=np.linalg.norm(_sd);_sn=np.array([-_sd[1],_sd[0]])
_sc=_sq[_si]-_sn*8.6;_st=_sq[min(_si+4,len(_sq)-1)]-_sn*1.5;STV=((*_sc,6.75),(*_st,11.5),23,22000,None);_sh=_sq[_si+4]-_sn*3.6+_sd*5;STH=(*_sh,math.atan2(_sd[1],_sd[0]))
V_={ # cam, target, lens, haze distance, focus
 'region':((-1700,-6900,8300),(7350,6300,-300),35,330000,None),
 'city':((1650,1000,520),(3260,3010,0),29,60000,None),
 'inter':((4830,3560,330),(4230,4130,0),30,50000,None),
 'down':((4080,1560,230),(3330,2900,40),32,40000,None),
 'top':((3150,3049,3650),(3150,3050,0),33,400000,None),
 'exit':(None,None,28,30000,tuple(RD['I5'][0][_go(RD['I5'][0],int(np.argmin(np.hypot(*(RD['I5'][0]-PINE).T))),-330)])),
 'street':STV,
 'ridge':(None,None,30,30000,(2420,6930)),
 'quarry':((5330,7330,206),(5525,7520,106),27,40000,(5500,7600)),
}
def build():
    global OFF
    near=[v for v in VIEWS if v in('ridge','quarry','exit')];foc=V_[near[0]][4] if near else None
    if near:
        fx,fy=foc;R2=560;patch('near',fx-R2,fy-R2,fx+R2,fy+R2,2.0);a=round((fx-R2)/16)*16+16;c=round((fy-R2)/16)*16+16;patch('mid',0,0,16000,16000,16,(a,c,a+2*R2-32,c+2*R2-32),-.4)
    else:patch('mid',0,0,16000,16000,16)
    patch('far',-16000,-9000,34000,38000,125,(0,0,16000,16000),-6);X,Y=np.meshgrid(np.linspace(-60000,70000,3),np.linspace(-60000,70000,3));grid('sea',X,Y,X*0,M['water']);riverw();print('terrain',int(time.time()-T0))
    if near==['exit']:specials('exit')
    roads();rural()
    if near and near!=['exit']:specials(near[0])
    flush((0,0,0));OFF=(0,0,HZ+.25)
    if 'street' in VIEWS:AVOID.append((STH[0]-3,STH[1],26))
    city(True)
    if 'street' in VIEWS:rig(STH[0],STH[1],.02,STH[2],TRK[0])
    flush(OFF)
    if not near:OFF=(8750,7650,FZ+.25);city(False);flush((0,0,FZ+.25),BROT)
    print('cities',int(time.time()-T0));trees(foc,520 if foc else 0);green(foc);hide_lib();print('built',int(time.time()-T0),'s',flush=True)
def specials(v):
    if v=='exit':
        q,z,w,k=RD['I5'];d,nn=along(q);i0=int(np.argmin(np.hypot(*(q-PINE).T)));at=lambda m:_go(q,i0,-m)
        j=at(352);e=_go(q,j,-14);a=math.atan2(d[j,1],d[j,0]);h=q[j]-nn[j]*6.8;t=q[e]-nn[e]*6.8;AVOID.append((*h,46));kp=h-d[j]*6.6
        put(TRK[0],*h,z[j]+.2,a);put(TRL[2],*kp,(z[j]+z[e])/2+.2,math.atan2(h[1]-t[1],h[0]-t[0]))
        c=at(398);p=q[c]-nn[c]*12.6;t=at(270);V_[v]=((p[0],p[1],z[c]+8.4),(*(q[t]-nn[t]*8.5),z[t]+5.0),25,30000,V_[v][4])
        g=at(196);x=q[g]-nn[g]*18;put(GORE,*x,z[g],math.atan2(d[g,1],d[g,0]))
        rt=np.random.default_rng(4)
        for _ in range(240):
            m=at(rt.uniform(-150,350));o=rt.choice([-1,1])*rt.uniform(26,150);x=q[m]+nn[m]*o;D_,I_=RK.query(x)
            if D_>RI[I_,1]+7:put(pick(LEAF) if rt.random()<.6 else pick(CON),*x,gz(*x)-.2,rt.uniform(0,6),rt.uniform(.6,1.25))
        rg=np.random.default_rng(5);P=q[c]+rg.normal(0,1,(9000,2))*55+d[c]*75-nn[c]*25;h=H(P[:,0],P[:,1],2);dd,ii=RK.query(P);m=dd>RI[ii,1]+.7
        for x,y,hh in zip(P[m,0],P[m,1],h[m]):put(TUFT,x,y,hh-.03,rg.uniform(0,6),rg.uniform(.5,1.3))
        return

    if v=='ridge':
        q,z,w,k=RD['Timber'];d=np.gradient(q,axis=0);d/=np.linalg.norm(d,axis=1)[:,None];nn=np.c_[-d[:,1],d[:,0]];o=np.linspace(-6.4,6.4,65);cl=np.arange(0,len(q)-1,.03);qq=np.c_[np.interp(cl,np.arange(len(q)),q[:,0]),np.interp(cl,np.arange(len(q)),q[:,1])];zz=np.interp(cl,np.arange(len(q)),z);n2=np.c_[np.interp(cl,np.arange(len(q)),nn[:,0]),np.interp(cl,np.arange(len(q)),nn[:,1])];m=np.hypot(qq[:,0]-2420,qq[:,1]-6930)<560;qq,zz,n2=qq[m],zz[m],n2[m]
        X=qq[:,0:1]+n2[:,0:1]*o;Y=qq[:,1:]+n2[:,1:]*o;rut=sum(-.17*np.exp(-((np.abs(o)-c)/.33)**2) for c in(.95,3.0));Z=zz[:,None]+.16+rut*(.6+.8*fbm(X,Y,6,3))+.22*(fbm(X,Y,1.6,4)-.45)-.9*ss(4.6,6.3,np.abs(o));grid('mudroad',X,Y,Z,M['mud'])
        i=int(np.argmin(np.hypot(q[:,0]-2432,q[:,1]-6965)));a=math.atan2(d[i,1],d[i,0])+math.pi;put(TRK[0],q[i,0],q[i,1],z[i]+.05,a);c,s=math.cos(a),math.sin(a);put(LOGT,q[i,0]-6.6*c,q[i,1]-6.6*s,z[i]+.05,a)
        f=np.array([c,s]);side=np.array([-s,c]);p=q[i]+f*14.5+side*8;V_[v]=((p[0],p[1],gz(*p)+3.0),(*(q[i]-f*6+side*-1),z[i]+4.2),25,26000,(2420,6930))
        rg=np.random.default_rng(2);P=[]
        ns=0
        for _ in range(9000):
            x,y=2425+rg.uniform(-190,190),6925+rg.uniform(-190,190)
            if cut(np.array([x]),np.array([y]))[0]>.3 and RK.query((x,y))[0]>7.5 and math.hypot(x-p[0],y-p[1])>9:
                ns+=1;zg=gz(x,y);u=rg.random();put(*((STUMP,x,y,zg-.12,rg.uniform(0,6),rg.uniform(.6,1.15)) if u<.22 else (SLASH,x,y,zg-.22,rg.uniform(0,6),rg.uniform(.6,1.5)) if u<.5 else (FERN,x,y,zg-.05,rg.uniform(0,6),rg.uniform(.5,1.3)) if u<.88 else (CON[ns%3],x,y,zg-.1,rg.uniform(0,6),rg.uniform(.05,.17))))
        print('trees stumps etc',ns)
        for _ in range(2600):
            j=rg.integers(max(0,i-60),min(len(q),i+60));sg=rg.choice([-1,1]);x,y=q[j]+nn[j]*sg*rg.uniform(5.2,14);put(FERN if rg.random()<.8 else ROCK,x,y,gz(x,y)-.05,rg.uniform(0,6),rg.uniform(.35,.95))
    if v=='quarry':
        q,z,w,k=RD['Quarry'];zf=105.35
        for x,y,a in((5478,7462,.5),(5560,7560,2.3)):put(EXC,x,y,zf,a,1.4)
        for x,y,a,t in((5455,7440,.75,0),(5500,7432,2.6,2)):rig(x,y,zf,a,TRK[t],DUMP)
def _dump():
    s=M['whitep'];ext('b',[(-1.2,1.5),(-1.2,3.5),(-11.5,3.5),(-12.2,1.3)],-1.25,1.25,mat('Alu',(.5,.51,.52),.85,.35),.05)
    for i in range(11):
        for y in(-1,1):box('r',(-2-i*.92,y*1.28,2.5),(.1,.08,1.9),s,0)
    lathe('ld',[(0,3.9),(1,3.8),(1.25,3.45)],(-6.5,0,0),(0,0,1),M['rock'],20);box('f',(-6,0,1.2),(11.5,.9,.25),M['dark'],0)
    for x in(-9.6,-10.9):
        for y in(-1,1):cyl('ty',(x,y*.62,.5),(x,y*1.24,.5),.5,M['tyre'],24,.04)
DUMP=asset('dump',_dump);LOGT=asset('logt',logtrailer,M);STUMP=asset('stump',lambda:(cyl('s',(0,0,-.4),(.03,.02,.75),.42,M['bark'],14,.02),cyl('e',(.03,.02,.75),(.03,.02,.765),.39,M['logend'],14,.001)))
def _slash():
    q=random.Random(6)
    for i in range(9):
        a=q.uniform(0,6.28);x,y=q.uniform(-1.5,1.5),q.uniform(-1.5,1.5);l=q.uniform(.8,3);cyl('s',(x,y,q.uniform(.02,.2)),(x+l*math.cos(a),y+l*math.sin(a),q.uniform(.05,.5)),q.uniform(.03,.11),M['bark'],7,.005)
SLASH=asset('slash',_slash)
def _fern():
    q=random.Random(2);vs=[];fs=[]
    for i in range(150):
        a=q.uniform(0,6.28);r=q.uniform(.35,.95);h=q.uniform(.15,.8);d=V((math.cos(a),math.sin(a),0));p=V((-d.y,d.x,0))*.04;k=len(vs);vs.extend([V((0,0,0)),d*r*.5+p+V((0,0,h)),d*r+V((0,0,h*.55)),d*r*.5-p+V((0,0,h))]);fs.append((k,k+1,k+2,k+3))
    merge('fern',vs,fs,[M['leaf']])
FERN=asset('fern',_fern)
def _tuft():
    q=random.Random(9);vs=[];fs=[]
    for i in range(34):a=q.uniform(0,6.28);r=q.uniform(.02,.3);h=q.uniform(.12,.38);x,y=r*math.cos(a),r*math.sin(a);k=len(vs);t=q.uniform(-.08,.08);vs.extend([V((x-.012,y,0)),V((x+.012,y,0)),V((x+t,y+t,h))]);fs.append((k,k+1,k+2))
    merge('tuft',vs,fs,[M['straw']])
g_=G('Straw');M['straw']=g_.out(g_.mix(g_.n('ObjectInfo').outputs['Random'],(.12,.13,.035),(.26,.22,.09)),.9)
TUFT=asset('tuft',_tuft)
def _rs():
    cyl('p',(.1,0,0),(.1,0,1.8),.05,M['steel'],8);box('b',(0,0,2.3),(.05,1.0,1.0),M['yel'],.05,(45,0,0));text('35',(-.06,0,2.32),.62,(R(90),0,R(-90)))
    bpy.context.view_layer.update();o=[x for x in lib.COL.objects if x.name.startswith('tx')][-1];o.data.materials.clear();o.data.materials.append(M['dark'])
RSIGN=asset('rsign',_rs)
def _rock():
    bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=3,radius=.4);o=bpy.context.object
    for c in list(o.users_collection):c.objects.unlink(o)
    lib.COL.objects.link(o)
    for v in o.data.vertices:v.co*=.6+.8*fbm(np.array([v.co.x+9+v.co.z*2]),np.array([v.co.y+9]),.5,3)[0];v.co.z*=.65
    o.data.materials.append(M['rock'])
ROCK=asset('rock',_rock)
def labels(v,cam):
    import json;from bpy_extras.object_utils import world_to_camera_view as w2c
    bpy.context.view_layer.update();pr=lambda x,y,z:[round(k,5) for k in w2c(S,cam,V((x,y,z)))];J={'roads':{n:[pr(*q[i],z[i]) for i in range(0,len(q),6)] for n,(q,z,w,k) in RD.items() if k!='ramp'}}
    J['pts']={k:pr(x,y,gz(x,y)) for k,(x,y) in {'Harbor City':(3150,3000),'Cascade Falls':(11800,11000),'Cascade Sawmill':(4560,4790),'Timber Ridge':(2650,6550),'Redrock Quarry':(5500,7550),'Pinecrest':(6600,5350),'Weigh station':(7480,6440),'River Valley Farms':(8500,5500),'Cedar Creek':(9450,7550)}.items()};json.dump(J,open('out/labels.json','w'))
SUNV={'street':228,'ridge':35,'exit':110}
def rend(v):
    c,t,lens,hz,_=V_[v];cam=bpy.data.cameras.new(v);cam.lens=lens;cam.clip_end=1e5;cam.clip_start=.3;o=bpy.data.objects.new(v,cam);S.collection.objects.link(o);o.location=c;o.rotation_euler=(V(t)-V(c)).to_track_quat('-Z','Y').to_euler();S.camera=o
    S.render.engine='CYCLES';cy=S.cycles;cy.device='CPU';cy.samples=SP;cy.use_denoising=True;cy.max_bounces=5;cy.diffuse_bounces=2;cy.glossy_bounces=3;cy.sample_clamp_indirect=4;cy.use_adaptive_sampling=True;cy.adaptive_threshold=.03;S.render.threads_mode='FIXED';S.render.threads=int(os.environ.get('TH',4));S.render.resolution_x=1920;S.render.resolution_y=1080;S.render.resolution_percentage=int(SC_*100);S.render.use_persistent_data=True;(labels(v,o) if v=='region' else None)
    if not S.world:
        w=S.world=bpy.data.worlds.new('w');w.use_nodes=True;n=w.node_tree;e=n.nodes.new('ShaderNodeTexEnvironment');e.image=bpy.data.images.load(os.path.abspath('tex/kloofendal_48d_partly_cloudy_puresky.hdr'));tc=n.nodes.new('ShaderNodeTexCoord');mp=n.nodes.new('ShaderNodeMapping');mp.inputs['Rotation'].default_value=(0,0,R(SUNV.get(VIEWS[0],150)));n.links.new(tc.outputs['Generated'],mp.inputs[0]);n.links.new(mp.outputs[0],e.inputs[0]);n.links.new(e.outputs[0],n.nodes['Background'].inputs[0])
    vs=S.view_settings;S.display_settings.display_device='sRGB';im=S.render.image_settings;im.file_format='OPEN_EXR';im.color_depth='32';f=os.path.abspath(f'out/{TAG}_{v}');S.render.filepath=f+'_c.exr';t0=time.time();bpy.ops.render.render(write_still=True)
    # distance pass, then haze in linear light
    dm=bpy.data.materials.get('DIST')
    if not dm:
        dm=bpy.data.materials.new('DIST');dm.use_nodes=True;n=dm.node_tree;n.nodes.clear();a=n.nodes.new('ShaderNodeCameraData');e=n.nodes.new('ShaderNodeEmission');u=n.nodes.new('ShaderNodeOutputMaterial');n.links.new(a.outputs['View Distance'],e.inputs['Strength']);n.links.new(e.outputs[0],u.inputs[0])
    bg=S.world.node_tree.nodes['Background'].inputs[1];bg.default_value=0;S.view_layers[0].material_override=dm;cy.samples=4;cy.use_denoising=False;cy.use_adaptive_sampling=False;cy.sample_clamp_indirect=0;S.render.filepath=f+'_d.exr';bpy.ops.render.render(write_still=True);S.view_layers[0].material_override=None;bg.default_value=1
    A=bpy.data.images.load(f+'_c.exr',check_existing=False);Bm=bpy.data.images.load(f+'_d.exr',check_existing=False);w,h=A.size;p=np.array(A.pixels[:],'f').reshape(h,w,4);d=np.array(Bm.pixels[:],'f').reshape(h,w,4)[...,0];sky=d<.01
    fg=np.array([.50,.62,.80])*1.0;k=(1-np.exp(-d/hz))[...,None];p[...,:3]=np.where(sky[...,None],p[...,:3],p[...,:3]*(1-k)+fg*k);A.pixels.foreach_set(p.astype('f').ravel());A.update()
    vs.view_transform='AgX';vs.look='AgX - Medium High Contrast';vs.exposure={'region':.35,'city':.3,'ridge':.1,'street':.75,'port':-.05}.get(v,.05);im.file_format='PNG';im.color_depth='8';A.save_render(f+'.png',scene=S);print('DONE',v,int(time.time()-t0),'s',flush=True)
os.makedirs('out',exist_ok=True);build()
for v in VIEWS:rend(v)
