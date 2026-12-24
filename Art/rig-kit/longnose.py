"""Long-nose highway tractor assembled from interchangeable parts. Option names match TruckBuildConfig in the game."""
from parts import *
import parts,shapely
from shapely.geometry import Polygon,box as SB
from red import sm,dense
CAB_R=-2.55;SF=-2.61
# ---------------- body curves (front axle x=0, metres)
HW=[(.58,.505),(.2,.555),(-.4,.64),(-1.0,.735),(-1.36,.80)]
HZ=[(.58,1.985),(.2,2.035),(-.4,2.09),(-1.0,2.125),(-1.36,2.14)]
def hoodw(x):return sm(HW,x)
def hoodz(x):return sm(HZ,x)
CW=[(1.08,.965),(2.02,.965),(2.4,.925),(2.78,.875),(2.96,.86)]
XF=[(1.08,-1.36),(2.10,-1.36),(2.14,-1.37),(2.72,-1.60),(2.96,-1.68)]
def cabw(z):return sm(CW,z)
def slab(z,ins=0):
    xf=sm(XF,z)-ins;w=cabw(z)-ins;rad=.09;xc=xf-.13;xr=CAB_R
    side=[(xr+(xc-xr)*i/14,w) for i in range(15)];cor=[(xc+rad*math.sin(R(a)),w-rad*(1-math.cos(R(a)))) for a in(15,30,45,60,72)];x0,y0=cor[-1];bow=[(xf-(xf-x0)*(y/y0)**2,y) for y in[y0*(1-i/9) for i in range(1,10)]]
    q=side+cor+bow;return [(x,-y,z) for x,y in q]+[(x,y,z) for x,y in q[-2::-1]]
def wsurf(y,z,off=0):
    xf=sm(XF,z);w=cabw(z);y0=w-.09*(1-math.cos(R(72)));x0=xf-.13+.09*math.sin(R(72));return (xf-(xf-x0)*(y/y0)**2+off,y,z+off*.4)
SLH=1.10
def slw():return SLH
def boolean(o,c):
    k=o.modifiers.new('cut','BOOLEAN');k.operation='DIFFERENCE';k.object=c;k.solver='EXACT'
    try:k.material_mode='TRANSFER'
    except Exception:pass
    c.hide_render=True;c.hide_viewport=False;c.display_type='WIRE';CUT.append(c)
CUT=[]
def flush_cuts(objs):
    bpy.context.view_layer.update()
    for o in objs:
        bpy.ops.object.select_all(action='DESELECT');o.select_set(True);bpy.context.view_layer.objects.active=o;bpy.ops.object.convert(target='MESH')
        for p in o.data.polygons:p.use_smooth=True
        o.data.set_sharp_from_angle(angle=R(32))
    for c in CUT:bpy.data.objects.remove(c)
    CUT.clear()
# ---------------- decals that hug the bodywork
def sideY(x,z,sl):
    if x>-1.40:return hoodw(max(x,-1.36))
    if x>-2.58:return cabw(z)
    return SLH
def regions(sl):
    r=[SB(-1.335,1.02,.565,2.0),SB(CAB_R+.004,1.10,-1.51,2.75)]
    if sl:r.append(SB(SF-sl+.03,1.17,SF-.012,3.2))
    return r
def stripe(poly,mt,sl,off=.0018,cell=.05):
    g=Polygon(poly) if not hasattr(poly,'geoms') and not isinstance(poly,Polygon) else poly
    g=g.buffer(0)
    for s in(-1,1):
        vs=[];fs=[]
        for reg in regions(sl):
            q=g.intersection(reg)
            for p in(q.geoms if hasattr(q,'geoms') else [q]):
                if p.geom_type!='Polygon' or p.area<1e-6:continue
                x0,z0,x1,z1=p.bounds;nx=int((x1-x0)/cell)+1;nz=int((z1-z0)/cell)+1
                for i in range(nx):
                    for j in range(nz):
                        c=p.intersection(SB(x0+i*cell,z0+j*cell,x0+(i+1)*cell,z0+(j+1)*cell))
                        for e in(c.geoms if hasattr(c,'geoms') else [c]):
                            if e.geom_type=='Polygon' and e.area>1e-7:
                                k=len(vs);P=list(e.exterior.coords)[:-1];vs+=[(x,s*(sideY(x,z,sl)+off),z) for x,z in P];fs.append(tuple(range(k,k+len(P))) if s>0 else tuple(range(k+len(P)-1,k-1,-1)))
        if vs:obj('Stripe',vs,fs,mt)
def band(pts,w):return shapely.LineString(pts).buffer(w/2,cap_style='flat',join_style='mitre')
# ---------------- slots
def kw(sp):return sp['ChassisId']=='KenwayW900L'
def arch(sp):return .115 if kw(sp) else .030
def crown(u,k):return 1-abs(u)**(1.55 if k else 2)
def hood(sp):
    AR=arch(sp);NAME='KENWAY' if kw(sp) else 'PETERMAN'
    P=m['paint'];K=m['gasket'];C=m['chrome'];secs=[]
    for i in range(21):
        x=.565+(-1.35-.565)*i/20;w=hoodw(x);z=hoodz(x);pr=[(w,1.02),(w,1.4),(w,z-.13),(w-.006,z-.095),(w-.022,z-.055),(w-.05,z-.024),(w-.09,z-.006)]
        a=pr[-1][0]
        for f in(.85,.7,.55,.4,.28,.17):pr.append((a*f,z-.006+AR*crown(f,kw(sp))))
        pr+=[(.055,z+AR-.002),(.045,z+AR+.006),(0,z+AR+.007)];secs.append([(x,-y,q) for y,q in pr]+[(x,y,q) for y,q in pr[-2::-1]])
    loft('Hood',secs,P,False,angle=30,closed=False);tube('HoodGap',[(-1.348,y,z+.002) for _,y,z in secs[-1]],.006,K,1)
    tube('HoodStrip',[(x,0,hoodz(x)+AR+.008) for x in[.55-.1*i for i in range(19)]],.006,C,3)
    for s in(-1,1):
        if kw(sp):
            w=hoodw(-.25)
            for q,mt,h in(((.17,.030),C,.004),((.162,.024),m['decalk'],.006)):ext('KBadge',rpoly([(-.25-q[0],1.80-q[1]),(-.25+q[0],1.80-q[1]),(-.25+q[0],1.80+q[1]),(-.25-q[0],1.80+q[1])],.01,3),s*(w-.03),s*(w+.012+h),mt,.002)
            text('KENWAY',(-.25,s*(w+.0195),1.80),.050,C,(-s,0,0),(0,0,1),bold=.001)
        tube('HoodSeam',[(x,s*(hoodw(x)+.001),1.30-.0*x) for x in[-.9-.05*i for i in range(9)]],.003,K,1);put('thook',(-1.30,s*(hoodw(-1.3)+.002),1.62),(0,s,0))
        for i in range(6 if sp['LiveryPattern'] in('SolidGloss','TwoToneSkirt') else 0):   # side louvres
            x=-.62-.055*i;w=hoodw(x);obj('Louvre',[(x,s*(w+.001),1.50),(x,s*(w+.001),1.72),(x-.035,s*(w+.012),1.715),(x-.035,s*(w+.012),1.505),(x-.035,s*(w-.001),1.505),(x-.035,s*(w-.001),1.715)],[(0,1,2,3),(3,2,5,4)],P,False)
        if kw(sp):continue
        lathe('Badge',[(.0,0),(1,0),(1,.004),(.92,.006),(0,.006)],(0,0,0),(0,0,1),C,40)
        o=lib.COL.objects[-1];o.matrix_world=Matrix.Translation((-.33,s*(hoodw(-.33)+.001),1.80))@Matrix.Rotation(-s*math.pi/2,4,'X')@Matrix.Diagonal((.085,.040,1,1))
        lathe('BadgeR',[(0,0),(1,0),(1,.0075),(0,.0075)],(0,0,0),(0,0,1),m['tred'],40);o=lib.COL.objects[-1];o.matrix_world=Matrix.Translation((-.33,s*(hoodw(-.33)+.001),1.80))@Matrix.Rotation(-s*math.pi/2,4,'X')@Matrix.Diagonal((.074,.032,1,1))
        text('PETERMAN',(-.33,s*(hoodw(-.33)+.0095),1.80),.026,C,(-s,-.0,0),(0,0,1))
    # ornament (own design): swept wing
    for s in(-1,1):loft('Orn',[[(.50-.13*t,s*(.004+.085*t)+q*.0,hoodz(.5)+.045+.045*t+z) for q,z in((0,0),(0,.012-.008*t))]+[(.47-.15*t,s*(.004+.085*t),hoodz(.5)+.05+.045*t)] for t in(0,.5,1)],C,True,angle=50)
    cyl('OrnB',(.49,0,hoodz(.5)+.03),(.46,0,hoodz(.5)+.075),.011,C,16)
def kcrest(C):
    """enamel crest over the peak of the shell (own design)"""
    sh=lambda k:[(y*k,2.0+(z-2.0)*k) for y,z in((-.050,2.10),(.050,2.10),(.058,2.03),(.032,1.97),(.026,1.845),(0,1.825),(-.026,1.845),(-.032,1.97),(-.058,2.03))]
    ext('KC1',sh(1),.63,.668,C,.004,'x');ext('KC2',sh(.84),.66,.674,m['tred'],.002,'x');[cbox('KC3',(.672,-.018+.009*i-.0015,1.875),(.677,-.018+.009*i+.0015,1.96),C,0) for i in range(5)]
def grille(sp):
    C=m['chrome'];AR=arch(sp)-.03;ZB=.885;A_=lambda y,z,w:(y,z+(AR*crown(y/w,kw(sp)) if z>1.7 else 0))
    def o(x,w,z0,z1,r):
        P=rpoly([(-w,z0),(w,z0),(w,z1),(-w,z1)],[.03,.03,r,r],8);P=P[:-1]+[P[-1]] if not AR else P;i=max(range(len(P)),key=lambda q:(round(P[q][1],4),P[q][0]));Q=[]
        for q,p in enumerate(P):
            Q.append(A_(*p,w));n=P[(q+1)%len(P)]
            if abs(p[1]-n[1])<1e-6 and p[1]>1.7:Q+=[A_(p[0]+(n[0]-p[0])*t/14,p[1],w) for t in range(1,14)]
        return [(x,y,z) for y,z in Q]
    loft('GrilleShell',[o(.545,.512,ZB,1.998,.09),o(.60,.518,ZB-.015,2.005,.09),o(.638,.512,ZB-.01,1.998,.09),o(.650,.500,ZB,1.985,.085),o(.650,.452,ZB+.045,1.915,.05),o(.645,.445,ZB+.05,1.908,.05),o(.605,.445,ZB+.05,1.908,.05)],C,False,angle=28)
    cbox('GrilleBack',(.55,-.45,ZB+.04),(.56,.45,1.91+AR*.7),m['gasket'],0)
    if sp['Grille']=='Bars':
        if kw(sp):
            q=ext('GMesh',[(-.444,ZB+.051),(.444,ZB+.051),(.444,1.80),(-.444,1.80)],.590,.597,m['weave'],0,'x');boxuv(q,3.0)
            top=[(y_,1.905+AR*crown(y_/.45,True)) for y_ in[.444-.0444*i for i in range(21)]];ext('GHead',[(-.444,1.80),(.444,1.80)]+top,.592,.601,C,0,'x');cbox('GSill',(.592,-.444,ZB+.05),(.603,.444,ZB+.11),C,.003)
            for z in(1.0,1.4,1.75):[put('rivet',(.651,s_*.476,z),(1,0,0),s=1.5) for s_ in(-1,1)]
        NB=9 if kw(sp) else 14
        for i in range(NB):
            y=-.42+.84*i/(NB-1) if not kw(sp) else -.372+.093*i;loft('GBar',[[(.606,y-.019,z),(.640,y-.007,z),(.644,y,z),(.640,y+.007,z),(.606,y+.019,z),(.612,y,z)] for z in(ZB+.052,1.906+AR*crown(y/.45,kw(sp)))],C,True,angle=35)
        kw(sp) or cbox('GCross',(.60,-.445,1.47),(.612,.445,1.49),C,.003)
    else:
        g=ext('GrillePunch',[(-.444,ZB+.051),(.444,ZB+.051),(.444,1.907),(-.444,1.907)],.612,.618,m['punch'],0,'x');boxuv(g,3.2)
        for w,h,cy in((.13,.25,0),(.09,.17,-.19),(.09,.17,.19)):tube('GDia',[(.620,cy+a,1.50+b) for a,b in((0,h),(w,0),(0,-h),(-w,0),(0,h))],.0028,C,2)
    zb=1.952+AR;(put('oval',(.652,0,zb),(1,0,0),up=(0,0,1),s=(1.1,.9,1)) if not kw(sp) else kcrest(C));text('AD' if kw(sp) else 'PETERMAN',(.6735 if not kw(sp) else .679,0,zb if not kw(sp) else 2.028),.017 if not kw(sp) else .040,m['decalk'] if not kw(sp) else C,(0,1,0),(0,0,1))
    for s in(-1,1):
        for z in(1.0,1.42,1.85):put('rivet',(.575,s*.518,z),(0,s,0))
FC=[(.80,.82),(.775,.99),(.68,1.17),(.50,1.305),(.24,1.39),(-.04,1.405),(-.32,1.355),(-.58,1.235),(-.80,1.07),(-.98,.90),(-1.12,.78)]
FK=[(.712,.862),(.716,1.0),(.712,1.15),(.688,1.235),(.62,1.275),(.40,1.335),(.18,1.395),(-.06,1.41),(-.32,1.36),(-.58,1.24),(-.80,1.07),(-.98,.90),(-1.12,.78)]
def crsp(P,n=5):
    P=[V((*p,0)) for p in P];Q=[2*P[0]-P[1]]+P+[2*P[-1]-P[-2]];o=[]
    for i in range(1,len(Q)-2):
        a,b,c,d=Q[i-1:i+3];o+=[.5*((2*b)+(c-a)*t+(2*a-5*b+4*c-d)*t*t+(3*b-a-3*c+d)*t**3) for t in[j/n for j in range(n)]]
    return [(p.x,p.y) for p in o+[Q[-2]]]
def fenders(sp):
    P=m['paint'];C=m['chrome'];Q=crsp(FK if kw(sp) else FC if not sp['ExtendedFenders'] else FC[:9]+[(-.90,.88),(-.955,.66),(-.985,.42)],5);N=[]
    for i in range(len(Q)):
        a,b=Q[max(i-1,0)],Q[min(i+1,len(Q)-1)];d=V((b[0]-a[0],b[1]-a[1]));d.normalize();N.append((d.y,-d.x) if False else (-(-d.y),-d.x))
    for s in(-1,1):
        secs=[];lip=[]
        for i,((x,z),(nx,nz)) in enumerate(zip(Q,N)):
            yi=hoodw(max(min(x,.56),-1.3))-.02;pr=[(yi,.03),(yi+.05,.006),(.72,0),(.88,.002),(1.0,-.006),(1.09,-.026),(1.155,-.062),(1.195,-.112),(1.210,-.165),(1.212,-.185),(1.200,-.192),(1.186,-.185)]
            secs.append([(x+nx*h,s*max(y,yi),z+nz*h) for y,h in pr]);lip.append((x-nx*.19,s*1.203,z-nz*.19))
        o=loft('Fender',secs,P,False,angle=40,closed=False);tube('FenderLip',lip,.007,m['ruba'],2)
        k=o.modifiers.new('s','SOLIDIFY');k.thickness=.008;k.offset=-1
        o=obj('Liner',[(x-nx*.075,s*y,z-nz*.075) for (x,z),(nx,nz) in zip(Q,N) for y in(.45,1.12)],[(2*i,2*i+1,2*i+3,2*i+2) for i in range(len(Q)-1)],m['gasket'])
        put('mark',(-.52,s*1.158,1.27),(-.35,s*.75,.5));[put('bolt',(-1.0-.03*i,s*(1.03+.05*i),.90),(-.6,0,.7),s=.6) for i in range(3)]
        # closing panels: fender nose to grille shell, and the valance above the bumper
        xn=Q[0][0];cbox('Valance',(xn-.16,s*.40,.80),(xn-.02,s*1.16,.875),m['frame'],.01);tube('NoseTrim',[(xn+.003,s*(.50+.066*i),Q[0][1]+.010) for i in range(10)],.006,C,2)
        if kw(sp):ext('NoseIn',[(.55,.87),(.70,.87),(.70,1.18),(.55,1.27)],s*.50,s*.535,P,.004)
        # splash panel between fender and cab
        cbox('Splash',(-1.33,s*.60,.78),(-1.10,s*.70,1.36),m['frame'],.006)
def headlights(sp):
    if sp['HeadlightStyle']=='AeroProjectorLed':return fenderlamps(sp)
    C=m['chrome'];K=m['gasket'];st=sp['HeadlightStyle']
    for s in(-1,1):
        cx,cy,cz=.70,s*.845,1.315
        tube('HLArm',[(.50,s*.50,1.30),(.60,s*.62,1.29),(.64,s*.74,1.29)],.022,C,5,bend=.05)
        if st=='DualRoundClassic':
            loft('HLPod',[[(cx+dx,cy+y*k,cz+z*k) for y,z in rr(.345,.345,-.105,.105,.10,8)] for dx,k in((-.17,.35),(-.15,.62),(-.10,.86),(-.03,.985),(.03,1),(.045,.985),(.045,.93),(.030,.92))],C,True,angle=45)
            for i,dy in enumerate((-.085,.085)):
                c=(cx+.032,cy+dy,cz);lathe('HLB',[(.080,0),(.081,.018),(.074,.024),(.068,.018)],c,(1,0,0),C,36);lathe('HLR',[(.069,.010),(.045,-.012),(.012,-.02),(0,-.02)],c,(1,0,0),m['bulb'],32);lathe('HLG',[(.069,.016),(.05,.025),(0,.031)],c,(1,0,0),m['lensc'],32,60);lathe('HLb',[(.014,-.015),(.012,.004),(0,.008)],c,(1,0,0),m['head'],14)
        else:
            cbox('HLPod',(cx-.13,cy-.185,cz-.085),(cx+.045,cy+.185,cz+.085),C,.022,4)
            for dy in(-.088,.088):
                x=cx+.046;cbox('HLK',(x-.004,cy+dy-.080,cz-.062),(x+.003,cy+dy+.080,cz+.062),K,.008);cbox('HLR',(x,cy+dy-.072,cz-.054),(x+.004,cy+dy+.072,cz+.054),m['bulb'],.004);lathe('HLp',[(.042,.004),(.038,.010),(.025,.013),(0,.014)],(x,cy+dy,cz),(1,0,0),m['lensc'],28);lathe('HLb',[(.017,.012),(0,.017)],(x,cy+dy,cz),(1,0,0),m['head'],16)
                tube('HLf',[(x+.005,cy+dy+a,cz+b) for a,b in((-.074,-.056),(.074,-.056),(.074,.056),(-.074,.056),(-.074,-.056))],.0045,C,2)
        cbox('TurnBr',(cx-.08,cy-.17,cz-.135),(cx+.03,cy+.17,cz-.115),C,.006);cbox('Turn',(cx-.06,cy-.155,cz-.185),(cx+.03,cy+.155,cz-.137),C,.016,4)
        cbox('TurnL',(cx+.024,cy-.142,cz-.177),(cx+.037,cy+.142,cz-.146),m['amber'],.007,3);[cbox('TurnV',(cx+.036,cy-.13+.026*i,cz-.176),(cx+.039,cy-.127+.026*i,cz-.147),C,0) for i in range(11)]
def fenderlamps(sp):
    C=m['chrome'];K=m['gasket']
    for s in(-1,1):      # rectangular pair recessed into the flat fender nose
        cy=s*.815;cz=1.055;x=.722
        cbox('FLgap',(x-.03,cy-.222,cz-.108),(x+.0,cy+.222,cz+.108),K,.012,3)
        loft('FLbez',[[(px,cy+y*k,cz+z*k) for y,z in rr(.412,.412,-.095,.095,.028,6)] for px,k in((x-.02,1),(x+.010,1),(x+.016,.985),(x+.016,.94),(x-.004,.92))],C,True,angle=35);cbox('FLback',(x-.02,cy-.19,cz-.085),(x-.002,cy+.19,cz+.085),C,.004)
        for dy in(-.093,.093):
            y=cy+dy;cbox('HLR',(x-.004,y-.083,cz-.068),(x+.002,y+.083,cz+.068),m['bulb'],.012,3);lathe('HLp',[(.052,.002),(.045,.008),(.03,.011),(0,.012)],(x,y,cz),(1,0,0),m['lensc'],30);lathe('HLb',[(.019,.010),(0,.015)],(x,y,cz),(1,0,0),m['head'],16)
            [cbox('HLflute',(x+.002,y-.078+.0195*i,cz-.064),(x+.0045,y-.0755+.0195*i,cz+.064),m['lensc'],0) for i in range(9)];tube('HLf',[(x+.007,y+a,cz+b) for a,b in rr(.166,.166,-.068,.068,.012,3)+rr(.166,.166,-.068,.068,.012,3)[:1]],.0055,C,2)
        cbox('FTurnB',(-.13,s*1.0,1.375),(-.02,s*1.07,1.40),C,.006);cbox('FTurn',(-.13,s*1.0,1.40),(-.02,s*1.075,1.49),C,.012,3)
        for x_ in(-.131,-.019):cbox('FTurnL',(x_-.005,s*1.006,1.407),(x_+.005,s*1.069,1.483),m['amber'],.006,3)
def bumper(sp):
    C=m['chrome'];K=m['gasket'];st=sp['BumperStyle'];z0,z1={'TexasSquareChromeDrop20Inch':(.27,.835),'TaperedGullwingChrome':(.40,.82),'HeavySteelTowPin':(.42,.86)}[st];mt=m['frame'] if st=='HeavySteelTowPin' else C
    bx=-.085 if kw(sp) else -.045;pl=[(.50,-1.235),(.84,-1.225),(.885,-1.19),(.905,-1.12),(.925,-.6),(.930,0),(.925,.6),(.905,1.12),(.885,1.19),(.84,1.225),(.50,1.235)]
    def edge(y):return z0+(.13*max(0,(abs(y)-.55)/.65) if st=='TaperedGullwingChrome' else 0)
    rows=[]
    for t in(0,.012,.05,.2,.35,.5,.65,.8,.95,.988,1):rows.append([(x+(bx if x>.6 else 0)-(.030 if t in(0,1) else .012 if t in(.012,.988) else .002 if t in(.05,.95) else 0)+(.012*(1-(2*t-1)**2) if x>.6 else 0),y,edge(y)+(z1-edge(y))*t) for x,y in pl])
    o=loft('Bumper',rows,mt,False,angle=30,closed=False);k=o.modifiers.new('s','SOLIDIFY');k.thickness=.009;k.offset=0
    NN=len(lib.COL.objects)
    for s in(-1,1):
        if sp['BumperHoles']:cbox('TowH',(.915,s*.40-.028,z1-.17),(.934,s*.40+.028,z1-.105),K,.008);sp['BumperHoles'] and tube('TowR',[(.934,s*.40+a,z1-.1375+b) for a,b in((-.03,-.034),(.03,-.034),(.03,.034),(-.03,.034),(-.03,-.034))],.004,C,2)
        for y,z in() if not sp['BumperHoles'] else((.33,z1-.06),(.47,z1-.06),(.33,z1-.30),(.47,z1-.30)):put('bolt',(.924,s*y,z),(1,0,0),s=.85)
        put('oval',(.915,s*.80,(z0+z1)/2+.02),(1,s*.05,0),up=(0,0,1));put('mark',(.72,s*1.232,z1-.13),(0,s,0))
        cyl('BArm',(.5,s*.42,.80),(.9,s*.42,.76),.03,m['frame'],12)
    ext('Plate',rpoly([(-.152,-.076),(.152,-.076),(.152,.076),(-.152,.076)],.012,3),.931,.934,m['plate'],.001,'x');o=lib.COL.objects[-1];o.location.z=z0+.19;text('WA  A7 389K',(.9355,0,z0+.185),.052,m['hb'],(0,1,0),(0,0,1));text('APPORTIONED',(.9355,0,z0+.24),.018,m['hb'],(0,1,0),(0,0,1))
    bpy.context.view_layer.update()
    for o in list(lib.COL.objects)[NN:]:o.matrix_world=Matrix.Translation((bx+.012,0,0))@o.matrix_world
def cab(sp):
    P=m['paint'];K=m['gasket'];C=m['chrome'];zs=[1.08,1.3,1.6,1.9,2.02,2.08,2.12,2.2,2.35,2.5,2.65,2.74]
    S=[slab(z) for z in zs]+[slab(2.80,.004),slab(2.85,.022),slab(2.89,.055),slab(2.92,.11),slab(2.938,.19),slab(2.95,.34)]
    o=loft('Cab',S,P,True,angle=40);c=loft('Cav',[[(max(x,-2.50),y,z) for x,y,z in slab(z,.075)] for z in(1.16,1.6,2.1,2.2,2.4,2.6,2.74,2.82)],m['int'],True,angle=60);boolean(o,c)
    # windshield (two panes), door glass
    for s in(-1,1):
        w0=rpoly([(s*.030,2.165),(s*.775,2.165),(s*.735,2.675),(s*.030,2.70)],[.035,.05,.06,.035],6);c=ext('WCut',w0,-1.15,-1.95,m['ruba'],0,'x');boolean(o,c)
        dn=dense(w0,.05);cy=sum(p[0] for p in dn)/len(dn);cz=sum(p[1] for p in dn)/len(dn);k=len(dn);vs=[];fs=[]
        for j in range(8):t=1-j/8;vs+=[wsurf(cy+(a-cy)*t,cz+(b-cz)*t,-.004) for a,b in dn]
        vs.append(wsurf(cy,cz,-.004))
        for j in range(7):
            for i in range(k):q=(i+1)%k;fs.append((j*k+i,j*k+q,(j+1)*k+q,(j+1)*k+i))
        fs+=[(7*k+i,7*k+(i+1)%k,8*k) for i in range(k)];obj('WSglass',vs,fs,m['ws']);tube('WSrubber',[wsurf(a,b,.002) for a,b in dn+dn[:1]],.012,m['ruba'],3);tube('WSchrome',[wsurf(cy+(a-cy)*.985,cz+(b-cz)*.985,.011) for a,b in dn+dn[:1]],.0035,C,2)
        tube('Wiper',[wsurf(s*.42,2.12,.03),wsurf(s*.40,2.16,.045),wsurf(s*.16,2.40,.035)],.0055,m['black'],2,bend=.02);tube('Blade',[wsurf(s*.02+s*.05,2.22,.018),wsurf(s*.16,2.40,.022),wsurf(s*.30,2.58,.018)],.006,m['ruba'],2);lathe('WPiv',[(.018,0),(.018,.02),(.01,.028),(0,.028)],wsurf(s*.42,2.12,.0),(1,0,.5),m['black'],16)
        gl=rpoly([(-1.90,2.10),(-2.40,2.10),(-2.40,2.63),(-1.90,2.63)],.05,5);vt=rpoly([(-1.625,2.10),(-1.86,2.10),(-1.86,2.63),(-1.76,2.63)],[.03,.03,.03,.05],5)
        for n,q in(('DoorGlass',gl),('VentGlass',vt)):
            c=ext('DCut',q,s*.7,s*1.2,m['ruba'],0);boolean(o,c);vs=[(x,s*(cabw(z)-.012),z) for x,z in q];obj(n,vs,[tuple(range(len(vs)))],m['glass'],False);tube(n+'R',[(x,s*(cabw(z)+.001),z) for x,z in q+q[:1]],.010,m['ruba'],3)
        cy_=lambda x,z:(x,s*(cabw(z)+.0005),z)
        dr=rpoly([(-1.565,1.14),(-1.565,2.10),(-1.735,2.705),(-2.46,2.705),(-2.46,1.14)],[.03,.10,.09,.06,.03],6);tube('DoorSeam',[cy_(*p) for p in dense(dr+dr[:1],.06,False)],.0048,K,1)
        tube('DripRail',[(x,s*(cabw(2.745)+.004),2.755) for x in(-1.66,-2.0,-2.54)],.008,P,3);put('hinge',(-1.548,s*.968,1.32),(0,s,0));put('hinge',(-1.548,s*.968,1.86),(0,s,0))
        put('latch',(-2.36,s*.967,1.88),(0,s,0),up=(0,0,1));lathe('Lock',[(.010,0),(.010,.004),(0,.005)],(-2.36,s*.966,1.77),(0,s,0),C,14)
        tube('Grab',[(-2.515,s*.97,1.42),(-2.515,s*1.03,1.44),(-2.515,s*1.03,2.22),(-2.515,s*.955,2.24)],.013,m['stain'],5,bend=.03);tube('Grab2',[(-1.46,s*.965,1.52),(-1.46,s*1.02,1.54),(-1.46,s*1.02,1.98),(-1.46,s*.965,2.0)],.012,m['stain'],5,bend=.03)
        # west-coast mirrors
        mx,my=-1.62,s*1.33;loft('Mirror',[[(mx+dx,my+y*k,2.36+z*k2) for y,z in rr(.17,.17,-.225,.225,.035,6)] for dx,k,k2 in((.055,.55,.82),(.045,.80,.93),(.02,.97,.99),(-.02,1,1),(-.03,.985,.99))],C,True,angle=45)
        cbox('MGlass',(mx-.034,my-.074,2.15),(mx-.030,my+.074,2.57),m['mirr'],.004);lathe('Convex',[(.075,0),(.075,.02),(.06,.035),(0,.045)],(mx+.02,my,2.055),(1,0,0),C,28);lathe('ConvG',[(.068,.0),(.04,.010),(0,.014)],(mx+.018,my,2.055),(-1,0,0),m['mirr'],28)
        for z,zz in((2.56,2.60),(2.16,2.12)):tube('MArm',[(-1.60,s*(cabw(zz)),zz),(mx,my-s*.05,zz+.02 if z>2.3 else zz-.02),(mx,my,z)],.0095,(m['paint'] if sp['MirrorPaint'] else m['stain']),4,bend=.05)
        tube('MBrace',[(-1.95,s*(cabw(2.68)),2.68),(mx,my-s*.04,2.625)],.008,m['stain'],3);tube('MBrace2',[(-1.50,s*.95,1.93),(mx,my-s*.04,2.12)],.008,m['stain'],3);put('mark',(mx+.05,my,2.62),(1,0,0),s=.7)
        tube('Antenna',[(mx,my+s*.05,2.62),(mx-.02,my+s*.05,3.65)],.0035,m['black'],2);cyl('AntB',(mx,my+s*.05,2.60),(mx,my+s*.05,2.72),.010,C,12)
        # polished cab skirt with lights
        cbox('CabSkirt',(-2.55,s*.955,.985),(-1.45,s*.975,1.085),m['stain'],.004);tube('SkRib',[(-2.55,s*.977,1.083),(-1.45,s*.977,1.083)],.004,C,2)
        if sp['HasWatermelonCabLights']:row('oval',(-1.60,s*.976,1.035),(-2.42,s*.976,1.035),.205,(0,s,0),up=(0,0,1))
        row('rivet',(-1.47,s*.9755,1.068),(-2.53,s*.9755,1.068),.09,(0,s,0))
        # cowl vent and marker
        for i in range(4):cbox('CowlV',(-1.52,s*.965,1.18+i*.022),(-1.45,s*.970,1.19+i*.022),K,.002)
    cbox('WSpost',(-1.60,-.02,2.13),(-1.36,.02,2.72),m['ruba'],.004) if False else tube('WSpost',[wsurf(0,z,.004) for z in(2.14,2.3,2.5,2.73)],.014,m['stain'],4)
    # interior
    cbox('Dash',(-1.68,-.83,1.85),(-1.46,.83,2.10),m['dash'],.05,4);tube('Wheel',[(-1.86+.0+.10*math.sin(a),.42+.225*math.cos(a),2.03+.205*math.sin(a)) for a in[2*math.pi*i/28 for i in range(29)]],.015,m['dash'],4);cyl('Col',(-1.68,.42,1.95),(-1.86,.42,2.03),.03,m['dash'],12);[tube('Spoke',[(-1.86,.42,2.03),(-1.86+.10*math.sin(a),.42+.22*math.cos(a),2.03+.2*math.sin(a))],.010,C,2) for a in(.2,math.pi-.2,-math.pi/2)]
    for y in(-.42,.42):cbox('SeatB',(-2.42,y-.25,1.62),(-2.26,y+.25,2.32),m['seat'],.06,4);cbox('SeatC',(-2.36,y-.26,1.50),(-1.88,y+.26,1.66),m['seat'],.06,4);cbox('SeatH',(-2.40,y-.15,2.33),(-2.30,y+.15,2.50),m['seat'],.04,4);tube('Arm',[(-2.32,y+.27,1.86),(-1.98,y+.27,1.88)],.025,m['seat'],4)
    for y in(-.62,-.5,-.1,.05,.2,.35,.5,.65):lathe('Gauge',[(.038,0),(.038,.008),(.033,.010),(.032,.004),(0,.004)],(-1.683,y,1.985),(-1,0,0),C,20)
    tube('CBcord',[(-1.70,0,2.68),(-1.72,.02,2.5),(-1.74,.0,2.4)],.004,m['ruba'],2)
    # roof lights, horns
    n=7 if sp['HasWatermelonCabLights'] else 5
    for i in range(n):
        y=-.66+1.32*i/(n-1);xx=wsurf(y,2.86)[0]-.10;put('bullet',(xx,y,2.915-.03*abs(y)**2),(.55,0,.83),s=1.25)
    if sp['Horns']:
        for y,l in((-.30,.62),(.30,.50)):
            lathe('Horn',[(.018,0),(.020,l*.55),(.032,l*.78),(.058,l*.95),(.082,l),(.080,l),(.05,l*.94),(0,l*.8)],(-2.42,y,3.03),(1,0,0),C,28)
            for dx in(.08,l-.12):cbox('HBr',(-2.42+dx-.012,y-.012,2.94),(-2.42+dx+.012,y+.012,3.02),C,.003)
def visor(sp):
    st=sp['VisorStyle']
    if st=='None':return
    h={'StandardFactoryVisor':.17,'BowTieDropVisor':.26,'Monster14InchDropVisor':.34}[st];mt=m['stain'] if sp['VisorFinish']=='chrome' else m['paint'];B=[];T=[]
    for i in range(33):
        u=-1+2*i/32;y=.90*u;x1=wsurf(y*.93,2.80)[0];dz=h-(.07*(1-abs(u))**1.0 if st=='BowTieDropVisor' else 0);T.append((x1+.03,y*.97,2.835+.02*(1-u*u)));B.append((x1+.03+dz*.52,y,2.835-dz*.80))
    mid=[((a[0]+b[0])/2+.02,(a[1]+b[1])/2,(a[2]+b[2])/2+.012) for a,b in zip(T,B)];o=loft('Visor',[T,mid,B],mt,False,angle=40,closed=False);k=o.modifiers.new('s','SOLIDIFY');k.thickness=.005;tube('VEdge',B,.005,m['chrome'],3);tube('VSeam',[mid[16],B[16]],.004,m['gasket'],1)
    for s in(-1,1):
        q=32 if s>0 else 0;o=obj('VSide',[T[q],B[q],(B[q][0]-.16,s*.905,B[q][2]+.05),(T[q][0]-.10,s*.875,T[q][2]-.02)],[(0,1,2,3)],mt);k=o.modifiers.new('s','SOLIDIFY');k.thickness=.005
        for i in(3,10):p=T[q-s*i];put('rivet',(p[0]+.014,p[1],p[2]-.004),(.7,0,.6),s=1.4)
def sleeper(sp):
    st=sp['CabStyle'];L={'VocationalDayCab':0,'FlatTopSleeper':1.60,'MidRoofSleeper':1.83,'HighRoofAeroSleeper':1.98}[st]
    P=m['paint'];K=m['gasket'];C=m['chrome']
    if not L:
        cbox('RearGlassR',(CAB_R-.006,-.52,2.12),(CAB_R,.52,2.58),m['ruba'],.0);cbox('RearGlass',(CAB_R-.010,-.49,2.15),(CAB_R-.004,.49,2.55),m['tint'],.002);return 0
    H={'FlatTopSleeper':2.98,'MidRoofSleeper':3.36,'HighRoofAeroSleeper':3.86}[st];X0=SF;X1=SF-L;TW=sp['SleeperSkylights']
    if TW:H=3.56
    def top(x):
        if TW:t=max(0,min(1,(X0-x)/.66));return 2.985+(H-2.985)*(1-(1-t)**2.1)
        t=max(0,min(1,(X0-x)/(.15+(H-2.98)*1.25+1e-6)));t=t*t*(3-2*t);return 2.985+(H-2.985)*t
    xs=[X0+.0,X0-.012,X0-.04]+[X0-.04-(L-.10)*i/44 for i in range(1,45)]+[X1+.025,X1+.008,X1];ins=lambda x:.05*max(0,1-(X0-x)/.045)**2+.04*max(0,1-(x-X1)/.045)**2
    body=loft('Sleeper',[[(x,y,z) for y,z in rr(2*(SLH-ins(x)),2*(SLH-.012-ins(x)),1.14+ins(x),top(x)-ins(x),.15,10,.03,.03)] for x in xs],P,True,angle=38)
    cbox('Boot',(CAB_R-.07,-.86,1.15),(CAB_R+.005,.86,2.86),m['ruba'],.02)
    def sP(x,z,s,o=.0005):return (x,s*(SLH+o),z)
    for s in(-1,1):
        q=rpoly([(X0-.52,1.30),(X0-1.10,1.30),(X0-1.10,1.98),(X0-.52,1.98)],.05,5);tube('LugSeam',[sP(*p,s) for p in q+q[:1]],.0045,K,1);put('latch',(X0-.60,s*(SLH+.001),1.66),(0,s,0),up=(0,0,1));[put('hinge',(X0-1.10,s*(SLH+.001),z),(0,s,0)) for z in(1.42,1.86)]
        # access door & slim windows with bright trim
        q=rpoly([(X0-.52,2.08),(X0-1.12,2.08),(X0-1.12,2.90),(X0-.52,2.90)],.06,5);tube('AccSeam',[sP(*p,s) for p in q+q[:1]],.004,K,1)
        for w in(rpoly([(X0-.62,2.30),(X0-1.02,2.30),(X0-1.02,2.68),(X0-.62,2.68)],.06,6),):
            ext('SlRim',rpoly([(X0-.595,2.275),(X0-1.045,2.275),(X0-1.045,2.705),(X0-.595,2.705)],.07,6),s*(SLH-.02),s*(SLH+.006),C,.003);ext('SlGl',w,s*(SLH-.02),s*(SLH+.009),m['tint'],.002)
        cbox('SlVent',(X1+.16,s*SLH,2.42),(X1+.28,s*(SLH+.012),2.58),C,.012,4);[cbox('SlVs',(X1+.175,s*(SLH+.011),2.44+.022*i),(X1+.265,s*(SLH+.0135),2.45+.022*i),K,0) for i in range(6)]
        row('rivetp',sP(X1+.045,1.2,s),sP(X1+.045,min(H,3.3)-.22,s),.075,(0,s,0));row('rivetp',sP(X0-.055,1.2,s),sP(X0-.055,2.80,s),.075,(0,s,0))
        cbox('SlSkirt',(X1,s*(SLH-.012),.985),(X0+.02,s*(SLH+.004),1.150),m['stain'],.004);row('rivet',sP(X1+.04,1.13,s,.005),sP(X0-.02,1.13,s,.005),.09,(0,s,0))
        if sp['HasWatermelonCabLights']:row('oval',sP(X0-.14,1.06,s,.005),sP(X1+.14,1.06,s,.005),.26,(0,s,0),up=(0,0,1))
        put('mark',(X1+.09,s*(SLH-.01),min(H,3.4)-.21),(0,s,.15));put('work',(X1-.02,s*.72,2.72),(-1,0,-.25),up=(0,0,1))
        tube('BackGrab',[(X1,s*.92,1.5),(X1-.06,s*.92,1.52),(X1-.06,s*.92,2.28),(X1,s*.92,2.3)],.013,m['stain'],4,bend=.03)
    # rear wall: polished quilted panel, window, light plate
    cbox('BackPanel',(X1-.006,-.98,1.22),(X1+.01,.98,2.02),P if sp['SkirtLights'] else m['stain'],.003)
    for i in range(0 if sp['SkirtLights'] else 9):
        for d in(1,-1):
            a=(-.98+i*.245,1.22);b=(a[0]+d*.8,2.02);l=shapely.LineString([a,b]).intersection(SB(-.98,1.22,.98,2.02))
            if l.geom_type=='LineString' and l.length>.05:c=list(l.coords);tube('Quilt',[(X1-.0065,y,z) for y,z in c],.0022,C,1)
    row('rivet',(X1-.006,-.965,2.005),(X1-.006,.965,2.005),.08,(-1,0,0));row('rivet',(X1-.006,-.965,1.235),(X1-.006,.965,1.235),.08,(-1,0,0))
    if sp['SkirtLights']:
        for i in range(12):put('melon',(X1-.006,-.98+1.96*i/11,2.075),(-1,0,0))
        lp=[(X1+.10,y,z) for y,z in rr(2*SLH,2*SLH-.02,1.4,H,.15,10)];up=[p for p in lp if p[2]>2.3];up.sort(key=lambda p:math.atan2(p[1],p[2]-2.3));o=loft('Lip',[[(X1+.12,y,z) for _,y,z in up],[(X1-.02,y*1.004,(z-2.3)*1.012+2.3) for _,y,z in up],[(X1-.16,y*1.018,(z-2.3)*1.05+2.3) for _,y,z in up]],P,False,angle=40,closed=False);k=o.modifiers.new('s','SOLIDIFY');k.thickness=.012
    ext('BWr',rpoly([(-.36,2.14),(.36,2.14),(.36,2.56),(-.36,2.56)],.07,5),X1-.010,X1+.01,m['ruba'],.002,'x');ext('BWg',rpoly([(-.33,2.17),(.33,2.17),(.33,2.53),(-.33,2.53)],.05,5),X1-.013,X1+.01,m['tint'],.001,'x')
    if sp['SleeperSkylights']:
        from mathutils.bvhtree import BVHTree;bpy.context.view_layer.update();BV=BVHTree.FromObject(body,bpy.context.evaluated_depsgraph_get());dr=V((-.75,0,-.66)).normalized()
        def onto(a,b,o):p=V((X0-a,b,top(X0-a)+.03));h=BV.ray_cast(p-dr*.8,dr);return tuple(h[0]+h[1]*o) if h[0] else tuple(p)
        for s in(-1,1):
            for k_,o_,mt in((1.05,.004,C),(1.0,.010,m['tint'])):
                P2=dense(rpoly([(.035,.055),(.035,.935),(.10,.945),(.315,.875),(.315,.055)],[.05,.03,.05,.06,.05],6),.05);cx_=sum(a for a,b in P2)/len(P2);cy_=sum(b for a,b in P2)/len(P2);f_=lambda a,b:onto(a,s*b,o_);rg=[[f_(cx_+(a-cx_)*k_*t,cy_+(b-cy_)*k_*t) for a,b in P2] for t in(1,.75,.5,.25)];n_=len(P2);vs=[v for q in rg for v in q]+[f_(cx_,cy_)];obj('SkyF',vs,[(j*n_+i,j*n_+(i+1)%n_,(j+1)*n_+(i+1)%n_,(j+1)*n_+i) for j in range(3) for i in range(n_)]+[(3*n_+i,3*n_+(i+1)%n_,4*n_) for i in range(n_)],mt)
        for s in(-1,1):
            q=rpoly([(X0-.52,3.02),(X0-.78,H-.23),(X0-1.55,H-.23),(X0-1.60,3.02)],[.05,.09,.07,.07],6)
            ext('SkyR',[(X0-1.1+(a-X0+1.1)*1.05,(2.98+H-.22)/2+(b-(2.98+H-.22)/2)*1.14) for a,b in q],s*(SLH-.04),s*(SLH+.004),m['ruba'],.002);ext('SkyG',q,s*(SLH-.04),s*(SLH+.007),m['tint'],.002)
    if st=='HighRoofAeroSleeper' or st=='MidRoofSleeper':
        for y in() if TW else(-.5,.5):put('mark',(X0-.18,y,top(X0-.18)+.03),(.5,0,.85),s=1.1)
    return L
def aircleaners(sp):
    st=sp['AirCleanerStyle']
    if st=='InternalUnderHood':return
    C=m['chrome'];P=m['paint'] if sp['AirCleanerPaint'] else m['stain']
    for s in(-1,1):
        x,y=-1.17,s*.985;L=lambda n,p,mt,sg=48:lathe(n,p,(x,y,0),(0,0,1),mt,sg,30)
        L('ACbody',[(.12,1.30),(.158,1.325),(.165,1.35),(.165,1.905),(.160,1.915)],P);L('ACbot',[(0,1.245),(.05,1.25),(.055,1.29),(.12,1.302)],C)
        for z in(1.37,1.56,1.60,1.80,1.88):L('ACband',[(.166,z),(.1695,z+.003),(.1695,z+.019),(.166,z+.022)],C)
        g=L('ACscr',[(.160,1.915),(.160,2.005)],m['punch']);me=g.data;u=me.uv_layers.new(name='UVMap')
        for l in me.loops:v=me.vertices[l.vertex_index].co;u.data[l.index].uv=(math.atan2(v.y-y,v.x-x)*.5,v.z*3.2)
        for i in range(28):a=2*math.pi*i/28;tube('ACrib',[(x+.163*math.cos(a),y+.163*math.sin(a),1.917),(x+.163*math.cos(a),y+.163*math.sin(a),2.003)],.0032,C,1)
        L('AClid',[(.176,2.000),(.178,2.012),(.172,2.028),(.155,2.034),(.150,2.046),(.10,2.056),(0,2.060)],C);lathe('ACnut',[(.018,0),(.018,.018),(.008,.026),(0,.026)],(x,y,2.058),(0,0,1),C,6)
        for z in(1.42,1.84):cbox('ACbr',(x-.03,s*.76,z),(x+.03,s*.84,z+.035),C,.006)
        tube('ACduct',[(x,s*.95,1.94),(x+.0,s*.74,1.94)],.07,C,6)
        if st=='DualChromeVortoxWithLedBars':
            cbox('ACbar',(x+.150,y+s*.03,1.36),(x+.180,y+s*.095,1.90),m['stain'],.006)
            for i in range(6):put('melon' if sp['SkirtLights'] else 'bullet',(x+.180,y+s*.063,1.41+.089*i),(1,s*.12,0),s=.85 if not sp['SkirtLights'] else .82)
def stacks(sp):
    C=m['chrome'];st=sp['ExhaustStyle'];sl=sp['CabStyle']!='VocationalDayCab';r=.1015
    if st=='UnderFrameWeedBurner':
        for s in(-1,1):tube('WB',[(-4.8,s*.62,.60),(-5.2,s*.9,.58),(-5.35,s*1.16,.55)],.075,C,8,bend=.12)
        return
    for s in(-1,1):
        x,y=-2.585,s*1.215;zt=sp['StackTop']
        if not sp['LowStack']:tube('StLow',[(x+.75,s*.55,.80),(x+.35,s*.80,.80),(x,y,.86),(x,y,1.12)],.075,m['steel'],7,bend=.14)
        if 'Shielded' in st or st=='BullhaulerDualStacks8Inch':
            lathe('Muff',[(.08,1.02),(.125,1.05),(.125,2.28),(.10,2.32)],(x,y,0),(0,0,1),C,40)
            for i in range(26):
                for a in(-55,-33,-11,11,33,55):t=R(a);cbox_=box('Slot',(x+.1255*math.sin(t),y+s*.1255*math.cos(t),1.30+i*.036+(.018 if (a//22)%2 else 0)),(.020,.003,.010),m['gasket'],0,rot=(0,0,-s*a))
        else:
            if not sp['LowStack']:lathe('StElb',[(r+.004,1.02),(r+.004,1.10),(r,1.11)],(x,y,0),(0,0,1),C,40)
        pts=[(x,y,1.06),(x,y,zt-.35)]
        if st in('TallMiterDualStacks8Inch','FlatTopStraightDualStacks'):
            pts=[(x,y,1.06),(x,y,zt)]
            if sp['LowStack']:pts=[(x+.42,s*.98,.545),(x+.02,y-s*.02,.545),(x,y,.80),(x,y,zt)]
            o=tube('Stack',pts,r,C,14,bend=.2);tube('StIn',[(x,y,zt-.02),(x,y,zt+.0012)],r*.94,m['gasket'],12)
            if st.startswith('Tall'):
                o=join('Stack',[o]);[setattr(v.co,'z',zt+ (v.co.x-x)*1.0) for v in o.data.vertices if v.co.z>zt-.01];o=lib.COL.objects[-1]
        else:
            tube('Stack',[(x,y,2.2),(x,y,zt-.30),(x-.05,y,zt-.10),(x-.22,y+s*.0,zt+.04)],r,C,12,bend=.18);
        for z in(1.62,2.42):ring('StCl',r+.012 if 'Shield' not in st else .132,.014,.035,(x,y,z),(0,0,1),C,36);cbox('StBr',(x-.02,s*1.0,z+.003),(x+.02,y-s*.09,z+.030),m['stain'],.003)
def lower(sp,L):
    """steps, tanks, boxes, frame, drive end"""
    C=m['chrome'];S=m['stain'];F=m['paint'] if sp['FramePaint'] else m['frame'];xe=-(sp['WB']);wrap=sp['HalfFender']=='wrap';ax=[xe+.66,xe-.66] if sp['AxleConfig']=='Tandem6x4' else [xe+1.32,xe,xe-1.32];end=ax[-1]-1.02
    fwx=(ax[0]+ax[-1])/2+.1
    for s in(-1,1):
        ext('Rail',[(.50,.76),(.50,1.02),(end+.0,1.02),(end-.0,.76)],s*.36,s*.43,F,.006)
        ext('RailIn',[(.48,.785),(.48,.995),(end+.02,.995),(end+.02,.785)],s*.345,s*.365,m['gasket'],0)
        x=-4.6
        while x>end+.1:
            for z in(.82,.89,.96):
                if RG.random()<.7:put('bolt',(x,s*.431,z),(0,s,0),s=.8)
            x-=.115
        # step / battery box with diamond plate and name plate
        x0,x1=-1.47,-2.47
        ext('StepBox',[(.62,.44),(1.09,.44),(1.09,.60),(1.02,.625),(1.02,.93),(.62,.93)] if s>0 else [(-a,b) for a,b in((.62,.44),(1.09,.44),(1.09,.60),(1.02,.625),(1.02,.93),(.62,.93))],x1,x0,S,.008,'x')
        for z,y0,y1 in((.605,1.0,1.10),(.935,.64,1.03)):o=cbox('Tread',(x1+.03,s*y0,z),(x0-.03,s*y1,z+.012),m['tread'],.002);boxuv(o,8)
        ext('NameP',rpoly([(x1+.12,.665),(x0-.12,.665),(x0-.12,.895),(x1+.12,.895)],.03,5),s*1.018,s*1.026,m['alu'],.003);text('AMERICAN',(( x0+x1)/2,s*1.0275,.825),.095,m['decalk'],(-s,0,0),(0,0,1),bold=.002);text('DIESEL',((x0+x1)/2,s*1.0275,.728),.095,m['decalk'],(-s,0,0),(0,0,1),bold=.002)
        for a in(x0-.05,x1+.05):[put('bolt',(a,s*1.02,z),(0,s,0),s=.7) for z in(.68,.88)]
        # fuel tank
        t0=-2.74;t1=t0-(1.70 if L else 1.25);tr=.315;tz=.705;ty=.80;lathe('Tank',[(0,-.012),(.10,-.010),(tr-.05,.0),(tr-.012,.012),(tr,.045),(tr,t0-t1-.045),(tr-.012,t0-t1-.012),(tr-.05,t0-t1),(0,t0-t1+.012)],(t0,s*ty,tz),(-1,0,0),S if sp['TankFinish']=='chrome' else m['paint'],72,40)
        if sp['TankFinish']=='bands':
            for q in(.22,.70):
                for d_ in(-.055,0,.055):xx=t0+(t1-t0)*q+d_;lathe('TBand',[(tr+.001,-.017),(tr+.006,-.014),(tr+.006,.014),(tr+.001,.017)],(xx,s*ty,tz),(1,0,0),C,72)
            for xx,dd in((t0,1),(t1,-1)):lathe('TCap',[(tr+.004,-.06),(tr+.006,-.055),(tr+.006,.0),(tr-.01,.028),(tr-.06,.045),(.15,.055),(0,.058)],(xx,s*ty,tz),(dd,0,0),C,72,50)
        for q in () if sp['TankFinish']=='bands' else((.22,.5,.78) if L else(.28,.72)):
            xx=t0+(t1-t0)*q;lathe('Strap',[(tr+.001,-.030),(tr+.007,-.026),(tr+.007,.026),(tr+.001,.030)],(xx,s*ty,tz),(1,0,0),C,72);cbox('StrapT',(xx-.025,s*.45,tz+tr-.06),(xx+.025,s*.56,tz+tr-.02),F,.004)
        lathe('Fcap',[(.052,0),(.052,.02),(.060,.024),(.060,.048),(.05,.055),(0,.056)],(t0-.36,s*(ty+.13),tz+tr-.028),(0,s*.42,1),C,20);chain((t0-.36,s*(ty+.16),tz+tr+.02),(t0-.50,s*(ty+.12),tz+tr-.01),.01);text('DIESEL FUEL ONLY',(t0-.36,s*(ty+tr*.75),tz+tr*.66+.004),.022,m['decalk'],(-s,0,0),(0,-s*.66,.75))
        for xx in() if wrap else(t0-.10,t1+.16):o=cbox('TStep',(xx-.12,s*(ty+tr-.02),tz-.26),(xx+.12,s*(ty+tr+.035),tz-.235),m['tread'],.003);boxuv(o,8)
        tube('TLine',[(t0-.9,s*.52,tz-.2),(t0-.6,s*.40,.72),(t0+.8,s*.38,.72)],.010,m['ruba'],2,bend=.1)
        # frame-side air tanks / tool box
        if t1-ax[0]>1.55 and not wrap:
            a=t1-.12;b=max(ax[0]+.80,a-.95)
            if s>0:o=cbox('ToolBox',(b,.47,.50),(a,1.05,1.0),m['stain'],.012);tube('TBseam',[(x_,1.052,z_) for x_,z_ in((a-.04,.55),(b+.04,.55),(b+.04,.93),(a-.04,.93),(a-.04,.55))],.004,m['gasket'],1);[put('latch',(x_,1.052,.86),(0,1,0),up=(0,0,1),s=.8) for x_ in(a-.18,b+.18)]
            else:
                for q in(.62,.90):cyl('AirTk',(a,-.66,q),(b,-.66,q),.115,m['stain'],32,.03);[ring('ATs',.119,.006,.03,(xx,-.66,q),(1,0,0),F,32) for xx in(a-.18,b+.18)]
        # fenders over the drives
        fs=sp['HalfFender'];R0=.60
        for i,xa in enumerate(ax):
            arc=(range(38,143,7) if fs=='full' else range(92,150,6)) if (i==0 or fs=='full') else []
            if fs=='quarter':arc=list(range(100,16,-6)) if i==0 else(list(range(80,164,6)) if i==len(ax)-1 else[])
            arc=list(arc)
            if wrap:
                # painted shells that wrap down to the skirt
                R1=.59;zz=lambda q:.507+R1*q;A_=[(-R1*1.0 if False else R1*math.cos(R(a)),R1*math.sin(R(a))) for a in range(0,181,7)]
                fr_=i==0;P1=([(R1+.02,-.25),(R1+.01,-.10)] if fr_ else [(R1*math.cos(R(18)),R1*math.sin(R(18)))]);P2=[(-R1-.01,-.10),(-R1-.02,-.22)] if i==len(ax)-1 else []
                pts=P1+[p for p in A_ if (fr_ or p[0]<=.662+.0) and p[1]>.0]+P2;pts=[(x_,z_) for x_,z_ in pts if fr_ or x_<=.60]
                nm=[];
                for q in range(len(pts)):
                    a_,b_=pts[max(q-1,0)],pts[min(q+1,len(pts)-1)];d_=V((b_[0]-a_[0],b_[1]-a_[1],0)).normalized();nm.append((d_.y,-d_.x))
                o=loft('WrapF',[[(xa+px+nx*h,s*y,.507+pz+nz*h) for y,h in((.46,-.02),(.47,0),(.60,.02),(1.00,.02),(1.12,.008),(1.19,-.022),(1.232,-.065),(1.245,-.11),(1.235,-.125),(1.222,-.12))] for (px,pz),(nx,nz) in zip(pts,nm)],m['paint'],False,angle=45,closed=False);k=o.modifiers.new('s','SOLIDIFY');k.thickness=.006;arc=[]
            if arc:
                P_=[(xa+R0*math.cos(R(a)),.507+R0*math.sin(R(a)),math.cos(R(a)),math.sin(R(a))) for a in arc];o=loft('HalfF',[[(x-nx*h,s*y,z-nz*h) for y,h in((.60,.045),(.612,.01),(.63,0),(1.19,0),(1.208,.01),(1.22,.045))] for x,z,nx,nz in P_],S if sp['TankFinish']=='chrome' else m['paint'],False,angle=35,closed=False);k=o.modifiers.new('s','SOLIDIFY');k.thickness=.004
                q=P_[len(P_)//2];cyl('HFpost',(xa,s*.43,.98),(q[0],s*.80,q[1]-.02),.020,S,12);row('rivet',(q[0]+q[2]*.0015,s*.66,q[1]+q[3]*.0015),(q[0]+q[2]*.0015,s*1.16,q[1]+q[3]*.0015),.10,(q[2],0,q[3]))
                for e in(P_[0],P_[-1]):tube('HFlip',[(e[0],s*.62,e[1]),(e[0],s*1.20,e[1])],.006,C,2)
            duals(xa,s)
        put('Wheel_F',(0,s*1.165,.507),(0,s,0),.3)
        cyl('Hub',(0,s*.86,.507),(0,s*1.03,.507),.14,m['iron'],24);tube('Leaf',[(.62,s*.41,.74),(.3,s*.41,.60),(0,s*.41,.56),(-.4,s*.41,.62),(-.75,s*.41,.76)],.035,F,2)
        if sp['SkirtLights']:
            a=t1-.02;b=ax[0]+.62
            ext('FSkirt',[(a,.42),(a,.70),(a-.10,.80),(b+.24,.80),(b+.10,.70),(b,.52),(b,.27),(a,.30)] if a-b>.45 else [(a,.42),(a,.78),(b,.78),(b,.27),(a,.30)],s*1.0,s*1.02,m['paint'],.006)
            cbox('FSk2',(b,s*.43,.80),(a,s*1.02,.815),m['paint'],.004);n_=max(2,int((a-b)/.17));[put('melon',(b+.10+(a-b-.2)*i/(n_-1),s*1.02,.385),(0,s,0)) for i in range(n_)]
        # tail: light bar, flap
        if not wrap:flap(end+.10,s*.92,.80,.60,.52,'AMERICAN DIESEL' if False else None)
        cbox('FlapArm',(end+.06,s*.43,.80),(end+.13,s*1.22,.85),S,.006)
        for y in(.60,.74):put('stop4',(end+.055,s*y,.905),(-1,0,0))
        put('back4',(end+.055,s*.88,.905),(-1,0,0));cbox('LBar',(end+.056,s*.50,.835),(end+.07,s*.98,.975),S,.004);[put('markr',(end+.058,s*(1.06+.06*i),.905),(-1,0,0),s=.8) for i in range(3)]
    for x in(.42,-.75,-1.6,-2.7,-3.6,-4.5,xe+1.3,xe,end+.15):cbox('XMem',(x-.05,-.36,.80),(x+.05,.36,.98),F,.006)
    cbox('Engine',(-1.25,-.32,.78),(.35,.32,1.9),m['iron'],.06);cbox('Pan',(-1.15,-.22,.52),(.15,.22,.80),m['iron'],.06);cbox('Trans',(-2.3,-.25,.52),(-1.25,.25,1.0),m['iron'],.08)
    cyl('Shaft',(-2.3,0,.72),(ax[0]+.2,0,.58),.05,m['steel'],20)
    for i in range(len(ax)-1):cyl('Shaft2',(ax[i]-.2,.03,.60),(ax[i+1]+.2,.03,.56),.045,m['steel'],20)
    cyl('AxF',(0,-.9,.46),(0,.9,.46),.055,m['iron'],14);tube('Tie',[(-.22,-.85,.44),(-.22,.85,.44)],.02,m['iron'],3)
    for x in ax:axle(x,drive=True)
    # deck plate, pogo, air lines, glad hands
    xs=SF-L if L else CAB_R;d0=xs-.12;d1=min(d0-.6,ax[0]+.62);o=cbox('DeckPl',(d1,-.52,1.022),(d0,.52,1.036),(m['paint'] if sp['FramePaint'] else m['tread']),.002);boxuv(o,6)
    # fifth wheel
    circ=[(fwx+.45*math.cos(R(a)),.47*math.sin(R(a))) for a in range(-142,143,8)];tail=[(fwx-.62,.21),(fwx-.62,.075),(fwx-.12,.035),(fwx-.08,0),(fwx-.12,-.035),(fwx-.62,-.075),(fwx-.62,-.21)];o=ext('Fifth',circ+tail,0,.05,m['iron'],.008,'z');tl=0 if sp.get('hooked') else .20
    for v in o.data.vertices:v.co.z+=1.205+(v.co.x-fwx)*tl
    for s in(-1,1):cbox('FWbr',(fwx-.15,s*.33,1.03),(fwx+.15,s*.42,1.20),F,.01);[put('bolt',(fwx+a,s*.421,1.10),(0,s,0)) for a in(-.08,.08)];tube('Slide',[(fwx-.55,s*.38,1.035),(fwx+.55,s*.38,1.035)],.018,F,3)
    tube('FWpull',[(fwx-.1,.30,1.18),(fwx-.1,.62,1.12),(fwx-.1,.66,1.12)],.010,m['galv'],2);[put('zerk',(fwx+a,.0,1.258)) for a in(.2,.3)]
    return dict(ax=ax,end=end,fw=fwx,back=xs)
def liveries(sp,L):
    st=sp['LiveryPattern'];A,B=m['acc'],m['acc2'];X1=SF-L if L else CAB_R
    if st=='Twin':       # twin pinstripes that step up at the sleeper
        for dz,w in((0,.052),(.085,.030)):stripe(Polygon([(.50,1.50+dz),(.30,1.50+dz+w),(-2.05,1.62+dz+w),(-2.60,1.62+dz+w),(-2.85,1.72+dz+w),(X1,1.72+dz+w),(X1,1.72+dz),(-2.85,1.72+dz),(-2.60,1.62+dz),(-2.05,1.62+dz),(.30,1.50+dz)]),A,L)
    if st=='RetroMultiStripe':
        def path(o):return [(.60,1.60+o),(-3.75+o*0,1.60+o)] if not L else [(.60,1.64+o),(X1+.42-o,1.64+o),(X1+.42-o,2.62+o*.4),(X1+.14-o,3.3)]
        for o,w,k in((.105,.095,'acc'),(0,.075,'acc2'),(-.105,.095,'acc')):stripe(band(path(o),w),m[k],L)
        for o in(.158,.052,-.052,-.158):stripe(band(path(o),.008),m['acc2'],L,.0022)
        stripe(Polygon([(.10,1.45),(.32,1.45),(.12,1.86),(-.10,1.86)]),m['acc'],L,.0026)
        stripe(band([(.32,1.45),(.12,1.86)],.010),m['acc2'],L,.0030);stripe(band([(.10,1.45),(-.10,1.86)],.010),m['acc2'],L,.0030)
    if st=='Pinstripe':
        for o in(0,.05,.10):stripe(band(crsp([(.45,1.52+o),(.1,1.60+o),(-.5,1.63+o),(-1.4,1.74+o),(-2.6,1.70+o),(-3.3,1.72+o),(X1+.35-o,1.78+o),(X1+.22-o,2.3)],6),.012),A,L)
    if st=='StarsStripes':
        p=[(.60,1.62),(-2.95,1.62),(-3.45,2.38),(X1-.05,2.38)]
        stripe(band(p,.27),m['acc'],L);stripe(band(p,.17),m['acc2'],L,.0022);import math as M_
        l=shapely.LineString(p);d=.12
        while d<l.length:
            c=l.interpolate(d);r_=.050 if int(d*8)%2 else .034;y=.022*(1 if int(d*8)%2 else -1);stripe(Polygon([(c.x+(r_ if i%2==0 else r_*.42)*M_.cos(M_.pi/2+i*M_.pi/5),c.y+y+(r_ if i%2==0 else r_*.42)*M_.sin(M_.pi/2+i*M_.pi/5)) for i in range(10)]),m['decalw'],L,.0026,.2);d+=.115
        for o in(.142,-.142):stripe(band([(a,b+o) for a,b in p],.008),m['chrome'],L,.0022)
    if st=='TwoToneSkirt':stripe(Polygon([(.6,1.0),(.6,1.42),(-1.4,1.52),(X1,1.52),(X1,1.0)]),A,L);stripe(band([(.6,1.43),(-1.4,1.53),(X1,1.53)],.014),B,L,.0022)
    if st!='SolidGloss':pass
    # legal lettering on the door
    for s in(-1,1):
        y=s*(.9668)
        text('AMERICAN DIESEL',(-1.99,y,1.415),.060,m['dl'],(-s,0,0),(0,0,1),bold=.001);text('HARBOR CITY, WA',(-1.99,y,1.352),.030,m['dl'],(-s,0,0),(0,0,1));text('USDOT 0389001   MC 001389',(-1.99,y,1.306),.022,m['dl'],(-s,0,0),(0,0,1));text('GVW 80,000',(-1.99,y,1.272),.018,m['dl'],(-s,0,0),(0,0,1))
DEF=dict(ExtendedFenders=False,LowStack=False,SkirtLights=False,FramePaint=False,LugStyle='hex',MirrorPaint=False,BumperHoles=True,ChassisId='Peterman389',SleeperSkylights=False,CabStyle='MidRoofSleeper',WB=6.75,AxleConfig='Tandem6x4',BumperStyle='TexasSquareChromeDrop20Inch',Grille='Punch',HeadlightStyle='SquareHalogen389Style',VisorStyle='BowTieDropVisor',VisorFinish='chrome',AirCleanerStyle='DualChromeVortoxWithLedBars',AirCleanerPaint=True,ExhaustStyle='FlatTopStraightDualStacks',StackTop=3.95,LiveryPattern='Twin',HasWatermelonCabLights=True,HalfFender='quarter',TankFinish='chrome',Horns=False,Paint='#0d0d10',Accent='#e0561c',Accent2='#e8e8e6',Letter='#d8d8d4',SpikeNuts=False)
BUILDS={
 'custom':dict(Paint='#c40812',Accent='#c40812',Accent2='#c40812',Letter='#e8e8e6',LiveryPattern='SolidGloss',Grille='Bars',CabStyle='HighRoofAeroSleeper',HeadlightStyle='SquareHalogen389Style',VisorStyle='Monster14InchDropVisor',VisorFinish='paint',AirCleanerPaint=False,ExhaustStyle='FlatTopStraightDualStacks',StackTop=4.35,LowStack=True,HalfFender='wrap',TankFinish='bands',ExtendedFenders=True,SkirtLights=True,FramePaint=True,LugStyle='tube',MirrorPaint=True,BumperHoles=False,WB=7.35),
 'kenway':dict(ChassisId='KenwayW900L',Paint='#ffb300',Accent='#2a2a2c',Accent2='#2a2a2c',Letter='#1a1a1c',LiveryPattern='Pinstripe',CabStyle='MidRoofSleeper',SleeperSkylights=True,Grille='Bars',HeadlightStyle='AeroProjectorLed',VisorStyle='BowTieDropVisor',ExhaustStyle='CurvedWestCoastStacks',StackTop=4.0,AirCleanerStyle='DualExternalChromeVortox',AirCleanerPaint=False,HalfFender='full',TankFinish='chrome'),
 'black':{},
 'blue':dict(Paint='#1f7fd0',Accent='#0c0c0e',Accent2='#eceae6',LiveryPattern='RetroMultiStripe',CabStyle='FlatTopSleeper',Grille='Bars',HeadlightStyle='DualRoundClassic',VisorStyle='None',ExhaustStyle='BullhaulerDualStacks8Inch',StackTop=3.75,AxleConfig='TriDrive8x6Heavy',WB=7.2,HalfFender='quarter',AirCleanerPaint=True),
 'white':dict(Paint='#e9e9e6',Accent='#a01722',Accent2='#23407c',Letter='#23407c',LiveryPattern='StarsStripes',CabStyle='HighRoofAeroSleeper',BumperStyle='TaperedGullwingChrome',HeadlightStyle='DualRoundClassic',VisorStyle='Monster14InchDropVisor',ExhaustStyle='ShieldedDualWorkStacks',AirCleanerStyle='DualExternalChromeVortox',AirCleanerPaint=False,HalfFender='full',Horns=True),
 'day':dict(Paint='#7d1a1c',Accent='#d8cfb8',Accent2='#caa24a',LiveryPattern='TwoToneSkirt',CabStyle='VocationalDayCab',WB=5.0,Grille='Bars',VisorStyle='StandardFactoryVisor',BumperStyle='HeavySteelTowPin',AirCleanerStyle='DualExternalChromeVortox',HasWatermelonCabLights=False,Horns=True,HalfFender='quarter',TankFinish='paint'),
}
def build(name,**kw):
    sp={**DEF,**BUILDS[name],**kw};recol('paint','Paint_'+name,sp['Paint'],p=(.25,.24,1));recol('acc','Acc_'+name,sp['Accent'],p=(0,.28,.9));recol('acc2','Acc2_'+name,sp['Accent2'],p=(0,.28,.9));recol('dl','Let_'+name,sp['Letter'],p=(0,.4,0));PR.pop('rivetp',None);proto('rivetp',lambda:lathe('r',[(.0065,0),(.006,.002),(.003,.0035),(0,.0038)],(0,0,0),(0,0,1),m['paint'],8,60))
    parts.P_wheels(lug=sp['LugStyle']);lib.setcol('Truck_'+name);hood(sp);grille(sp);fenders(sp);headlights(sp);bumper(sp);cab(sp);visor(sp);L=sleeper(sp);aircleaners(sp);stacks(sp);k=lower(sp,L);liveries(sp,L);flush_cuts([o for o in lib.COL.objects if any(q.type=='BOOLEAN' for q in o.modifiers)])
    # air and electric lines
    xb=k['back'];tx=k['ax'][0]+1.25-.4
    for y,c,p in((-.16,'hr','gladr'),(0,'hg',None),(.16,'hb','gladb')):
        put('gladr' if p=='gladr' else 'gladb',(xb-.01,y,1.72),(-1,0,0)) if p else cyl('Ele',(xb,y,1.72),(xb-.06,y,1.72),.035,m['black'],18)
        a=(xb-.06,y,1.72)
        if sp.get('hooked'):coil(a,(sp['hooked'],y*1.4,1.55),.045,30,m[c],.28)
        else:coil(a,(xb-.45,y*1.2,1.10),.045,24,m[c],.12);
    k['spec']=sp;return k
