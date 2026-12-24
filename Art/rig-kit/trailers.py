"""Trailers and loads. x=0 is the kingpin, forward +x. Names match TrailerType in the game."""
from parts import *
from red import dense
WR=.46;WS=WR/.507
def tw(x,s,yo=1.225):
    """a dual on the smaller trailer rim"""
    a=RG.uniform(0,6);put('Wheel_T',(x,s*yo,WR),(0,s,0),a,WS);put('Wheel_T',(x,s*(yo-.56),WR),(0,-s,0),a,WS);lathe('BDrum',[(.19,0),(.195,.02),(.195,.17),(.18,.19),(.05,.19)],(x,s*(yo-.36),WR),(0,-s,0),m['iron'],32)
def landing(x,zt,z0=.10):
    for s in(-1,1):
        cbox('LG',(x-.07,s*.92-.06,.48),(x+.07,s*.92+.06,zt),m['frame'],.006);cbox('LGi',(x-.05,s*.92-.045,z0+.03),(x+.05,s*.92+.045,.5),m['galv'],.004);cbox('Foot',(x-.15,s*.92-.13,z0),(x+.15,s*.92+.13,z0+.025),m['frame'],.006);tube('LGbr',[(x+.03,s*.86,.62),(x+.85,s*.5,zt-.03)],.022,m['frame'],3);[put('bolt',(x,s*.985,z),(0,s,0)) for z in(zt-.10,zt-.22,.60)]
    tube('LGx',[(x,-.9,.72),(x,.9,.72)],.022,m['frame'],3);cbox('GBox',(x-.09,.985,.80),(x+.09,1.07,1.02),m['frame'],.012);tube('Crank',[(x,1.07,.92),(x,1.14,.92),(x+.02,1.15,.70),(x+.02,1.24,.69)],.012,m['galv'],3,bend=.03)
def kingpin(z):lathe('KP',[(.045,0),(.045,-.03),(.026,-.035),(.026,-.075),(.045,-.08),(.045,-.10),(0,-.10)],(0,0,z),(0,0,1),m['steel'],24)
def glads(x,z):
    cbox('GlP',(x-.004,-.28,z-.10),(x+.006,.28,z+.10),m['stain'],.003);put('gladr',(x+.006,-.18,z),(1,0,0));put('gladb',(x+.006,.18,z),(1,0,0));cyl('Sev',(x,0,z),(x+.07,0,z),.04,m['black'],20);text('EMERGENCY',(x+.0075,-.18,z-.075),.018,m['tred'],(0,1,0),(0,0,1));text('SERVICE',(x+.0075,.18,z-.075),.018,m['hb'],(0,1,0),(0,0,1))
def tailplate(x,z0,z1,w=1.27,n=3,txt=None):
    """rear light board"""
    cbox('RP',(x-.012,-w,z0),(x+.03,w,z1),m['whitep'],.004);z=(z0+z1)/2
    for s in(-1,1):
        for i in range(n):put('stop4',(x-.012,s*(w-.14-.16*i),z),(-1,0,0))
        put('back4',(x-.012,s*(w-.14-.16*n),z),(-1,0,0));put('markr',(x+.01,s*w,z),(0,s,0))
    for i in range(3):put('bulletr',(x-.012,(i-1)*.16,z+.045),(-1,0,0))
    cbox('LPb',(x-.017,-.155,z-.10),(x-.012,.155,z+.0),m['plate'],.002);text('WA 7731-TR',(x-.0175,0,z-.052),.05,m['hb'],(0,-1,0),(0,0,1));tape((x-.012,-w,z0+.03),(x-.012,w,z0+.03),(-1,0,0))
    if txt:pass
def underride(x,z=.48):
    cbox('ICC',(x-.05,-1.1,z),(x+.05,1.1,z+.10),m['whitep'],.006);tape((x-.05,-1.08,z+.05),(x-.05,1.08,z+.05),(-1,0,0));[cbox('ICCp',(x-.03,s*.62-.04,z+.05),(x+.03,s*.62+.04,1.05),m['frame'],.005) for s in(-1,1)]
def deckpart(x0,x1,z,w=1.29):
    """extruded aluminium planks with wood nailers"""
    y=-w+.06;i=0
    while y<w-.07:
        nail=i in(3,8,13);d=.075 if nail else .185
        d=min(d,w-.06-y);cbox('Nail' if nail else 'Plank',(x0,y+.002,z-.035),(x1,y+d-.002,z-(.004 if nail else 0)),m['wood' if nail else 'alud'],.002)
        if not nail:
            for q in(.25,.5,.75):cbox('Rib',(x0+.002,y+d*q-.004,z),(x1-.002,y+d*q+.004,z+.004),m['alud'],0)
        else:row('rivet',(x0+.15,y+d/2,z-.004),(x1-.15,y+d/2,z-.004),.40,(0,0,1),s=1.4)
        y+=d;i+=1
    n=int((x1-x0)/.40)
    for k in range(n+1):cbox('XM',(x0+.03+(x1-x0-.06)*k/n-.03,-w+.08,z-.13),(x0+.03+(x1-x0-.06)*k/n+.03,w-.08,z-.036),m['alu'],.003)
    for s in(-1,1):
        prof=[(w-.075,z+.004),(w,z+.004),(w,z-.14),(w-.012,z-.14),(w-.012,z-.03),(w-.075,z-.03)];ext('SideR',[(s*a,b) for a,b in prof],x0,x1,m['alu'],.002,'x')
        cbox('Rub',(x0,s*(w+.052),z-.115),(x1,s*(w+.064),z-.045),m['alu'],.003)
        k=int((x1-x0)/.61)
        for j in range(k+1):
            xx=x0+.10+(x1-x0-.2)*j/k;cbox('Stake',(xx-.05,s*w,z-.135),(xx+.05,s*(w+.055),z-.012),m['alu'],.003);cbox('StHole',(xx-.032,s*(w+.008),z-.0125),(xx+.032,s*(w+.046),z-.0105),m['gasket'],0);put('rivet',(xx,s*(w+.064),z-.08),(0,s,0),s=1.4)
        for j in range(k):
            xx=x0+.10+(x1-x0-.2)*(j+.5)/k
            if j%3!=1:tape((xx-.24,s*(w+.064),z-.08),(xx+.22,s*(w+.064),z-.08),(0,s,0),.05)
        for xx in(x0+.35,(x0+x1)/2,x1-.35):put('mark',(xx,s*(w-.0),z-.075),(0,s,0),s=.9)
def stepdeck(fw):
    A=m['alu'];F=m['alu'];xf=.90;xs=-2.55;xe=-15.2;zu=1.52;zl=1.03;R0=1.29
    deckpart(xs,xf,zu);deckpart(xe,xs-.02,zl)
    cbox('Bulk',(xf,-1.29,zu-.16),(xf+.03,1.29,zu+.006),A,.004);tape((xf+.03,-1.25,zu-.08),(xf+.03,1.25,zu-.08),(1,0,0));row('mark',(xf+.03,-.2,zu-.035),(xf+.03,.2,zu-.035),.2,(1,0,0));glads(xf+.03,zu-.26)
    cbox('Step',(xs-.03,-1.29,zl-.03),(xs,1.29,zu),A,.004);row('mark',(xs-.03,-1.1,zu-.1),(xs-.03,1.1,zu-.1),1.1,(-1,0,0),s=.8)
    for s in(-1,1):
        ext('Beam',[(xf-.05,zu-.13),(xf-.05,zu-.24),(-1.75,zu-.27),(-2.35,zl-.40),(-3.0,zl-.50),(-9.5,zl-.50),(-10.6,zl-.30),(xe,zl-.30),(xe,zl-.13),(xs-.06,zl-.13),(xs-.06,zu-.13)],s*.48,s*.50,F,.004)
        ext('Flange',[(-2.35,zl-.40),(-3.0,zl-.50),(-9.5,zl-.50),(-10.6,zl-.30),(xe,zl-.30),(xe,zl-.32),(-10.62,zl-.32),(-9.52,zl-.52),(-3.0,zl-.52),(-2.37,zl-.42)],s*.42,s*.56,F,.003)
        for i in range(12):x=-3.4-.52*i;cbox('Web',(x-.006,s*.50,zl-.495),(x+.006,s*.555,zl-.135),F,.001);row('rivet',(x+.03,s*.5005,zl-.47),(x+.03,s*.5005,zl-.16),.08,(0,s,0))
        text('ROCKLAND STEP 48',(-6.3,s*.503,zl-.31),.17,m['dkl'],(-s,0,0),(0,0,1))
        row('winch',(-3.6,s*1.27,zl-.10),(-9.4,s*1.27,zl-.10),1.16,(0,s,0),up=(0,0,1))
        cbox('TBox',(-9.7,s*.62,.44),(-8.5,s*1.18,.86),m['stain'],.012);tube('TBs',[(a,s*1.182,b) for a,b in((-9.65,.49),(-8.55,.49),(-8.55,.81),(-9.65,.81),(-9.65,.49))],.004,m['gasket'],1);[put('latch',(x,s*1.181,.72),(0,s,0),up=(0,0,1),s=.8) for x in(-9.4,-8.8)]
        for x in(-10.9,-14.0):tw(x,s);flap(x-.72,s*.95,.86,.60,.50,None)
        put('mark',(-6.2,s*1.22,zl-.19),(0,s,0))
    for x in(-10.9,-14.0):axle(x,WR,yo=1.2)
    [cyl('AirT',(x,-.4,.62),(x-.8,-.4,.62),.11,m['galv'],24,.03) for x in(-11.8,)];tube('Line',[(xf-.1,.2,zu-.3),(-2.2,.2,zu-.35),(-2.6,.2,zl-.3),(-13.5,.2,zl-.3)],.012,m['hr'],2,bend=.2);tube('Line',[(xf-.1,.26,zu-.3),(-2.2,.26,zu-.35),(-2.6,.26,zl-.3),(-13.5,.26,zl-.3)],.012,m['hb'],2,bend=.2)
    landing(-3.0,zl-.13);kingpin(zu-.24);ext('Couple',[(xf-.05,-.5),(xf-.05,.5),(-1.2,.5),(-1.2,-.5)],zu-.262,zu-.245,m['iron'],0,'z');tailplate(xe-.03,zl-.30,zl-.02);underride(xe+.05,.50)
    return dict(z=zl,x0=xs-.1,x1=xe,front=xf)
def van(fw,reefer=False,name='CASCADE FREIGHT',sub='HARBOR CITY  •  CASCADE FALLS',skirt=True,show=False):
    W=m['stain2'] if show else m['whitep'];A=m['alu'];F=m['frame'];xf=.92;skirt=skirt and not show;reefer=reefer or show;xe=-15.23;z0=1.10;z1=4.09;w=1.295
    o=loft('Shell',[[(x,y,z) for y,z in rr(2*w,2*w,z0+.0,z1,.035,4)] for x in(xf,xe)],W,True,angle=30,bev=.0)
    for s in(-1,1):
        n=26
        for i in range(n+1):
            x=xf-.06+(xe-xf+.18)*i/n
            if show:break
            if reefer:
                if i%2:continue
                row('rivet',(x,s*(w+.0005),z0+.30),(x,s*(w+.0005),z1-.15),.11,(0,s,0))
            else:
                ext('Post',[(x-.045,s*(w)),(x-.03,s*(w+.014)),(x+.03,s*(w+.014)),(x+.045,s*(w))],z0+.24,z1-.13,W,.002,'z');[row('rivet',(x+d,s*(w+.0015),z0+.28),(x+d,s*(w+.0015),z1-.16),.12,(0,s,0)) for d in(-.055,)]
        if show:              # corrugated stainless side, polished corner posts
            k=36;prof=[]
            for j in range(k+1):
                z=z0+.23+(z1-.12-z0-.23)*j/k;prof+=[(s*(w+.002),z),(s*(w+.012),z+.016),(s*(w+.012),z+.040),(s*(w+.002),z+.056)]
            loft('Corr',[[(x,y,z) for y,z in prof] for x in(xf-.17,xe+.10)],m['corr'],False,closed=False,angle=50);cbox('CornerP',(xf-.17,s*(w-.02),z0+.2),(xf+.002,s*(w+.016),z1-.1),m['chrome'],.02,4);[row('rivet',(xf-d,s*(w+.016),z0+.3),(xf-d,s*(w+.016),z1-.2),.06,(0,s,0)) for d in(.155,.13)]
            row('oval',(xf-.3,s*(w+.0225),z0+.14),(xe+.3,s*(w+.0225),z0+.14),1.0,(0,s,0),up=(0,0,1));row('mark',(xf-.3,s*(w+.018),z1-.05),(xe+.3,s*(w+.018),z1-.05),1.0,(0,s,0),s=.8)
        cbox('BRail',(xe,s*(w-.01),z0-.03),(xf,s*(w+.022),z0+.22),A,.004);cbox('TRail',(xe,s*(w-.01),z1-.115),(xf,s*(w+.018),z1+.004),A,.006);row('rivet',(xe+.1,s*(w+.022),z0+.195),(xf-.1,s*(w+.022),z0+.195),.12,(0,s,0));row('rivet',(xe+.1,s*(w+.018),z1-.095),(xf-.1,s*(w+.018),z1-.095),.12,(0,s,0))
        for a,b in((xf-.15,-3.2),(-5.6,-8.8),(-11.5,xe+.15)):tape((a,s*(w+.022),z0+.075),(b,s*(w+.022),z0+.075),(0,s,0))
        for x in(xf-.12,-7.2,xe+.12):put('mark' if x>xe+.2 else 'markr',(x,s*(w+.018),z1-.05),(0,s,0),s=.9);put('mark' if x>xe+.2 else 'markr',(x,s*(w+.022),z0+.14),(0,s,0),s=.9)
        t=.021 if not reefer else .004
        if not show:text(name,(-6.6,s*(w+t),2.86),.98,m['tt1'],(-s,0,0),(0,0,1),bold=.006);show or text(sub,(-6.6,s*(w+t),2.20),.30,m['tt2'],(-s,0,0),(0,0,1))
        cbox('SwL',(-1.0+xe/2-6.6,s*(w+t),1.86),(xf-.5,s*(w+t+.0008),1.93),m['tt2'],0) if False else show or obj('Swoosh',[(xf-.4,s*(w+t),1.70),(xf-.4,s*(w+t),1.92),(-13.6,s*(w+t),1.83),(-13.6,s*(w+t),1.79)],[(0,1,2,3)],m['tt1'],False)
        show or text('53-20417',(xf-.55,s*(w+t),3.80),.14,m['decalk'],(-s,0,0),(0,0,1));text('MAX HT 13\' 6"',(xf-.42,s*(w+.0235),z0+.02),.045,m['decalk'],(-s,0,0),(0,0,1))
        if skirt:
            cbox('Skirt',(-10.4,s*1.24,.42),(-3.7,s*1.252,z0-.03),W,.004);[put('rivet',(-3.75-.33*i,s*1.252,z),(0,s,0),s=1.3) for i in range(20) for z in(.48,1.02)];tape((-4.0,s*1.252,.56),(-10.1,s*1.252,.56),(0,s,0))
        cbox('SRail',(-14.9,s*.50,z0-.17),(-9.8,s*.58,z0-.03),F,.005);[lathe('PinH',[(.022,0),(.022,.002),(0,.002)],(-9.95-.15*i,s*.58,z0-.10),(0,s,0),m['gasket'],12) for i in range(32)]
        for x in(-12.25,-13.52):tw(x,s,1.235)
        flap(-14.22,s*.97,.88,.62,.52,'CASCADE')
    n=48
    for i in range(n+1):x=xf-.1+(xe-xf+.2)*i/n;cbox('XM',(x-.025,-1.26,z0-.10),(x+.025,1.26,z0),F,.002)
    for x in(-12.25,-13.52):axle(x,WR,yo=1.2)
    landing(-2.6,z0-.03);kingpin(z0-.0);cbox('Coup',(-1.0,-.6,z0-.115),(xf-.02,.6,z0-.09),m['iron'],.004)
    # front wall
    [row('rivet',(xf+.0005,y,z0+.15),(xf+.0005,y,z1-.12),.12,(1,0,0)) for y in(-1.24,-.62,0,.62,1.24)];glads(xf+.004,1.42);row('mark',(xf+.004,-.16,z1-.05),(xf+.004,.16,z1-.05),.16,(1,0,0));[put('mark',(xf+.004,s*1.2,z1-.05),(1,0,0)) for s in(-1,1)]
    if show:
        G=m['paint'];K=m['gasket'];C=m['chrome'];secs=[]
        for x,k in((xf,1),(xf+.36,1),(xf+.44,.985),(xf+.47,.96)):secs.append([(x-.10*(abs(y)/1.0)**4*(x>xf),y*k,3.02+(z)*k) for y,z in dense(rr(2.0,2.0,-1.02,1.0,.10,6),.12)])
        loft('Unit',secs,G,True,angle=35);X=xf+.474
        for s in(-1,1):
            q=rpoly([(s*.44,2.80),(s*.93,2.80),(s*.93,3.88),(s*.40,3.88)],.07,5);fx=lambda y,o=0:X+o-.10*abs(y)**4
            obj('UGr',[(fx(y,.004),y,z) for y,z in dense(q,.10)],[tuple(range(len(dense(q,.10))))],m['punchk'],False);boxuv(lib.COL.objects[-1],4)
            tube('UGrR',[(fx(y,.006),y,z) for y,z in dense(q+q[:1],.08,False)],.018,C,3)
            for j in range(1,5):z=2.80+1.08*j/5;tube('UBar',[(fx(y,.012),y,z) for y in(s*.42,s*.55,s*.7,s*.82,s*.93)],.020,C,3);put('oval',(fx(.84,.03),s*.84,z),(1,s*.25,0),up=(0,0,1),s=.62)
        for y0,y1 in((-.97,-.50),(-.50,0),(0,.50),(.50,.97)):tube('USm',[(X+.003-.10*abs(y)**4,y,z) for y,z in((y0,2.06),(y0,2.72))],.005,K,1)
        tube('UBand',[(X+.004-.10*abs(y)**4,y,2.755) for y in[-.98+.098*i for i in range(21)]],.028,C,4)
        for y in(-.25,.25):cbox('UH',(X-.004,y-.14,2.16),(X+.012,y+.14,2.24),K,.012);cbox('UHi',(X+.01,y-.11,2.185),(X+.017,y+.11,2.2),m['black'],.003)
        cbox('UDisp',(X-.03,.62,2.10),(X-.002,.90,2.28),m['black'],.012);cbox('UDl',(X-.004,.66,2.14),(X,.86,2.23),m['redl'],.004)
        cbox('FBand',(xf,-1.27,z0+.0),(xf+.03,1.27,z0+.16),A,.006);row('rivet',(xf+.03,-1.2,z0+.13),(xf+.03,1.2,z0+.13),.06,(1,0,0));[row('rivet',(xf+.0015,y,z0+.2),(xf+.0015,y,1.98),.05,(1,0,0)) for y in(-.9,-.45,.02,.45,.9)]
        for i in range(9):put('oval',(xf+.004,-1.0+.25*i,z1-.055),(1,0,0),up=(0,0,1),s=.9)
        tube('UHose',[(xf+.2,.55,2.02),(xf+.1,.62,1.7),(xf+.02,.75,1.45)],.018,m['ruba'],3);reefer=False
        for s in(-1,1):          # full painted fenders and visor strip on the trailer tandem
            arc=[R(a) for a in range(4,177,6)]
            for x in(-12.25,-13.52):o=loft('TFen',[[(x+.55*math.cos(a)+h*math.cos(a),s*y,WR+.55*math.sin(a)+h*math.sin(a)) for y,h in((.62,0),(1.12,0),(1.21,-.02),(1.26,-.06),(1.265,-.10))] for a in arc],m['paint'],False,closed=False,angle=45);k=o.modifiers.new('s','SOLIDIFY');k.thickness=.005
    if reefer:
        G=m['whitep'];K=m['gasket'];loft('Unit',[[(x,y*k,2.95+z*k2) for y,z in rr(2.0,2.0,-.98,1.05,.10,6)] for x,k,k2 in((xf,1,1),(xf+.42,1,1),(xf+.50,.97,.975),(xf+.52,.93,.95))],G,True,angle=35)
        x=xf+.521
        for a,b,c,d in((-.85,.85,3.25,3.85),(-.85,-.05,2.15,3.10)):
            cbox('GrB',(x-.02,a,c),(x+.002,b,d),K,.01);[cbox('Lv',(x,a+.03,c+.03+.045*i),(x+.014,b-.03,c+.045+.045*i),m['black'],.002) for i in range(int((d-c-.05)/.045))]
        tube('Door',[(x,y,z) for y,z in((.02,2.12),(.86,2.12),(.86,3.12),(.02,3.12),(.02,2.12))],.005,K,1);put('latch',(x,.14,2.65),(1,0,0),up=(0,0,1));text('POLARIS',(x+.003,.44,2.86),.14,m['hb'],(0,1,0),(0,0,1),bold=.002);text('SB-310',(x+.003,.44,2.72),.09,m['decalk'],(0,1,0),(0,0,1));cbox('Disp',(x,.30,2.35),(x+.02,.62,2.52),m['black'],.008);cyl('Exh',(xf+.3,-.75,3.95),(xf+.3,-.75,4.12),.035,m['steel'],16)
        cyl('RTank',(-3.6,-.55,.68),(-4.7,-.55,.68),.24,m['stain'],40,.03)
    # rear doors
    x=xe;cbox('Hdr',(x-.05,-w,z1-.16),(x+.02,w,z1+.004),m['stain'],.006);[cbox('Jamb',(x-.05,s*w,z0-.02),(x+.02,s*(w-.06),z1-.1),m['stain'],.006) for s in(-1,1)];cbox('Sill',(x-.06,-w,z0-.10),(x+.02,w,z0+.04),m['stain'],.006)
    for s in(-1,1):
        cbox('Door',(x-.035,s*.006,z0+.05),(x+.01,s*(w-.065),z1-.17),W,.006);tube('Seal',[(x-.036,s*a,b) for a,b in((.012,z0+.06),(w-.072,z0+.06),(w-.072,z1-.18),(.012,z1-.18),(.012,z0+.06))],.008,m['ruba'],2)
        for y in(.22,.92):
            cyl('Rod',(x-.075,s*y,z0-.02),(x-.075,s*y,z1-.10),.017,m['galv'],14)
            for z in(z0-.02,z1-.12):cbox('Cam',(x-.095,s*y-.045,z-.03),(x-.045,s*y+.045,z+.03),m['galv'],.006)
            for z in(z0+.35,z0+1.0,z0+1.7,z0+2.4):cbox('RodB',(x-.10,s*y-.05,z-.03),(x-.036,s*y+.05,z+.03),m['galv'],.006);[put('rivet',(x-.10,s*y+a,z),(-1,0,0),s=1.3) for a in(-.035,.035)]
            tube('Hand',[(x-.09,s*y,z0+.62),(x-.12,s*(y+.05),z0+.62),(x-.12,s*(y+.38),z0+.60)],.011,m['galv'],3);cbox('HandB',(x-.13,s*(y+.33),z0+.57),(x-.036,s*(y+.38),z0+.64),m['galv'],.004)
        for z in(z0+.22,z0+.80,z0+1.45,z0+2.1,z0+2.65):cbox('Hng',(x-.052,s*(w-.16),z-.045),(x-.034,s*(w+.0),z+.045),m['galv'],.003);cyl('HP',(x-.055,s*(w-.02),z-.05),(x-.055,s*(w-.02),z+.05),.014,m['galv'],10);[put('rivet',(x-.052,s*(w-.07-.04*i),z),(-1,0,0),s=1.3) for i in range(3)]
        for i in range(2):put('stop4',(x-.06,s*(w-.14-.15*i),z0-.035),(-1,0,0),s=.8)
        put('back4',(x-.06,s*(w-.44),z0-.035),(-1,0,0),s=.8);tape((x-.052,s*.55,z1-.05),(x-.052,s*(w-.02),z1-.05),(-1,0,0));text('CASCADE',(x-.0365,s*.60,3.35),.21,m['tt1' if not show else 'paint'],(0,-1,0),(0,0,1),bold=.002)
    row('markr',(x-.05,-.16,z1-.10),(x-.05,.16,z1-.10),.16,(-1,0,0));cbox('LP',(x-.066,-.155,z0-.10),(x-.06,.155,z0+.03),m['plate'],.002);text('WA 5520-TR',(x-.067,0,z0-.035),.05,m['hb'],(0,-1,0),(0,0,1));text('THIS VEHICLE MAKES WIDE RIGHT TURNS',(x-.0365,-.62,2.02),.036,m['tred'],(0,-1,0),(0,0,1));text("HOW'S MY DRIVING?",(x-.0365,.62,2.02),.05,m['decalk'],(0,-1,0),(0,0,1))
    underride(xe+.03,.48);return dict(front=xf)
def tanker(fw):
    S=m['stain2'];F=m['frame'];xf=.75;xe=-12.6;cz=2.22;ry=1.24;rz=.92
    def sec(x,k):return [(x,ry*k*math.cos(a)*(1 if True else 0),cz+.0+rz*k*math.sin(a)) for a in[2*math.pi*i/72 for i in range(72)]]
    loft('Barrel',[sec(xf+.20,.35),sec(xf+.165,.62),sec(xf+.09,.86),sec(xf,.98),sec(xf-.05,1),sec(xe+.05,1),sec(xe,.98),sec(xe-.09,.86),sec(xe-.165,.62),sec(xe-.20,.35)],S,True,angle=40)
    for i in range(9):
        x=xf-.10+(xe-xf+.2)*i/8;loft('Ring',[sec(x+.05,1.001),sec(x+.05,1.018),sec(x-.05,1.018),sec(x-.05,1.001)],m['stain'],False,angle=30)
    for i in range(1,5):
        x=xf-.05+(xe-xf)*i/5+.6;lathe('Man',[(.30,-.05),(.30,.05),(.33,.055),(.33,.09),(.30,.10),(.12,.12),(0,.12)],(x,0,cz+rz),(0,0,1),m['alu'],40);[put('bolt',(x+.315*math.cos(a),.315*math.sin(a),cz+rz+.09),(0,0,1)) for a in[k*math.pi/6 for k in range(12)]];lathe('Vent',[(.05,.1),(.05,.17),(.07,.18),(.07,.20),(0,.215)],(x+.14,.10,cz+rz),(0,0,1),m['stain'],20);tube('ManH',[(x-.2,-.12,cz+rz+.11),(x-.2,-.12,cz+rz+.19),(x-.2,.12,cz+rz+.19),(x-.2,.12,cz+rz+.11)],.010,m['galv'],2)
    for s in(-1,1):
        tube('SpillR',[(xf-.3,s*.62,cz+rz*.88),(xf-.3,s*.62,cz+rz+.13),(xe+.3,s*.62,cz+rz+.13),(xe+.3,s*.62,cz+rz*.88)],.016,m['stain'],4,bend=.08);o=cbox('Walk',(xe+.35,s*.36,cz+rz*.955),(xf-.35,s*.58,cz+rz*.97),m['tread'],.002);boxuv(o,8)
        cbox('Sub',(-1.6,s*.44,1.12),(xf-.1,s*.52,1.42),F,.006);cbox('SubR',(xe-.1,s*.44,.92),(-8.4,s*.52,1.34),F,.006)
        tube('HoseT',[(-2.2,s*1.02,1.12),(-8.2,s*1.02,1.12)],.095,m['stain'],8);lathe('HTc',[(.10,0),(.10,.03),(0,.035)],(-8.2,s*1.02,1.12),(-1,0,0),m['stain'],24);[cbox('HTb',(x-.02,s*.95,1.0),(x+.02,s*1.1,1.5),m['stain'],.004) for x in(-2.8,-5.2,-7.6)]
        tape((xf-.3,s*1.262,cz-.03),(xe+.2,s*1.262,cz-.03),(0,s,0));[put('mark',(x,s*1.255,cz+.10),(0,s,0)) for x in(xf-.1,-6,xe+.5)]
        for x in(-9.3,-10.55):
            tw(x,s,1.225);arc=[R(a) for a in range(12,170,8)];o=loft('TF',[[(x+.52*math.cos(a),s*y,WR+.53*math.sin(a)) for y in(.60,1.235)] for a in arc],m['stain'],False,closed=False);k=o.modifiers.new('s','SOLIDIFY');k.thickness=.005
        flap(-11.25,s*.95,.88,.60,.50);d=Matrix.Rotation(math.pi/4,3,'X')
        for X in(xf-1.0,xe+1.1):
            o=ext('Plac',rpoly([(-.15,-.15),(.15,-.15),(.15,.15),(-.15,.15)],.02,3),0,.004,m['tred'],.001,'z');o.matrix_world=Matrix.Translation((X,s*1.262,cz+.30))@Matrix.Rotation(-s*math.pi/2,4,'X')@Matrix.Rotation(math.pi/4,4,'Z');text('1203',(X,s*1.268,cz+.30),.085,m['decalw'],(-s,0,0),(0,0,1),bold=.001)
        text('HARBOR PETROLEUM',(-5.8,s*1.262,cz+.24),.42,m['tt1'],(-s,0,0),(0,0,1),bold=.003);text('FLAMMABLE',(xe+2.2,s*1.262,cz+.30),.16,m['tred'],(-s,0,0),(0,0,1))
    for y in(-.19,.19):tube('Lad',[(xe-.24,y,.95),(xe-.24,y,cz+rz+.05),(xe+.2,y,cz+rz+.13)],.015,m['stain'],3,bend=.1)
    for i in range(8):cyl('Rung',(xe-.24,-.19,1.05+.27*i),(xe-.24,.19,1.05+.27*i),.012,m['stain'],10)
    for x in(-9.3,-10.55):axle(x,WR,yo=1.2)
    for i in range(4):x=-5.0-.55*i;cyl('Valve',(x,.0,cz-rz+.05),(x,.0,1.02),.06,m['steel'],20);tube('Man_',[(x,0,1.02),(x,.72,.94)],.055,m['steel'],6);lathe('Vc',[(.075,0),(.075,.05),(.05,.06),(0,.06)],(x,.72,.94),(0,1,-.12),m['stain'],24)
    landing(-2.4,1.30);kingpin(1.13);cbox('Coup',(-1.0,-.52,1.01-.0),(xf-.05,.52,1.13),F,.01);glads(xf+.21,1.35);tailplate(xe-.26,1.0,1.22,1.05);underride(xe-.2,.50);return dict(front=xf+.2)
def lowboy(fw):
    """tri-axle RGN with outriggers; the deck sits between the gooseneck and the bogie"""
    F=m['tpaint'];A=m['alu'];zd=.60;x0=-3.35;x1=-11.6;yb=1.28
    for s in(-1,1):
        ext('Neck',[(.95,1.28),(.95,1.52),(-.2,1.66),(-2.2,1.66),(-2.95,1.45),(-3.10,zd+.02),(-3.35,zd+.02),(-3.35,.28),(-2.78,.28),(-2.70,1.10),(-2.2,1.30)],s*.46,s*.60,F,.012);cbox('Outb',(x1,s*1.18,.28),(x0,s*yb,zd-.02),F,.008);cbox('Main',(x1,s*.46,.24),(x0,s*.58,zd-.055),F,.008)
        row('put' if False else 'bolt',(-.1,s*.601,1.48),(-2.1,s*.601,1.48),.20,(0,s,0),s=1.3);tape((x0-.1,s*yb,.44),(x1+.1,s*yb,.44),(0,s,0));row('mark',(x0-.4,s*yb,.53),(x1+.4,s*yb,.53),1.85,(0,s,0),s=.9)
        for i in range(9):
            x=x0-.55-.9*i;cbox('Outr',(x-.06,s*yb,zd-.12),(x+.06,s*(yb+.26),zd-.03),F,.006);tube('DRing',[(x+.28+.045*math.cos(a),s*(yb+.012),zd-.12+.055*math.sin(a)) for a in[2*math.pi*k/14 for k in range(15)]],.010,m['galv'],2)
        cyl('Ram',(-2.4,s*.25,.95),(-3.0,s*.25,.5),.075,m['steel'],20);text('TITAN 55',(-1.25,s*.6015,1.565),.13,m['decalw'],(-s,0,0),(0,0,1),bold=.001)
        ext('Rise',[(x1,.26),(x1,zd),(x1-.55,1.06),(-16.3,1.06),(-16.3,.90),(x1-.62,.90),(x1-.25,.26)],s*.42,s*.58,F,.008)
        for i in range(3):
            x=-12.95-1.33*i;tw(x,s,1.27)
        o=cbox('WCov',(-16.35,s*.62,.985),(-12.3,s*1.29,1.0),m['tread'],.004);boxuv(o,6);tape((-12.35,s*1.291,.99),(-16.3,s*1.291,.99),(0,s,0),.03)
        flap(-16.42,s*.95,.90,.60,.50);put('spare',(0,0,0)) if False else None
        # flags and amber beacons
        for x,z in((x0-.1,zd),(-16.3,1.05)):tube('FlagP',[(x,s*1.30,z),(x,s*1.52,z+.36)],.007,m['steel'],2);obj('Flag',[(x-.02*math.sin(q*2)-.02*q,s*(1.52+.0*q)+.018*math.sin(q*1.7+u*3),z+.36-.115*u-.008*q) for q in range(5) for u in range(5)] if False else [(x-.10*q,s*1.52+.028*math.sin(q*1.5+u),z+.36-.10*u-.012*q) for q in range(5) for u in range(5)],[(5*q+u,5*q+u+1,5*q+u+6,5*q+u+5) for q in range(4) for u in range(4)],m['tred'])
        lathe('Beac',[(.06,0),(.06,.03),(.05,.035),(.05,.11),(.035,.13),(0,.132)],(-16.2,s*1.1,1.06),(0,0,1),m['amber'],24)
    n=8;y=-1.17
    for i in range(n):cbox('DB',(x1,y,zd-.045),(x0,y+.285,zd),m['wood'],.005);[row('rivet',(x0-.2,y+a,zd),(x1+.2,y+a,zd),.9,(0,0,1),s=1.8) for a in(.06,.225)];y+=.2925
    cbox('NeckT',(-2.6,-.46,1.61),(.6,.46,1.65),m['tread'],.003);cbox('NkF',(.93,-.6,1.28),(.97,.6,1.52),F,.008);glads(.975,1.42);cbox('Pony',(-2.35,-.36,1.65),(-1.5,.36,2.02),F,.03);[cbox('PonyG',(-2.36,-.28,1.72+.05*i),(-2.348,.28,1.745+.05*i),m['gasket'],0) for i in range(5)]
    cbox('RB',(-16.3,-.6,.88),(-12.2,.6,.98),F,.01)
    for i in range(3):axle(-12.95-1.33*i,WR,yo=1.2)
    kingpin(1.28);cbox('Coup',(-1.0,-.46,1.26),(.9,.46,1.29),m['iron'],.003);tailplate(-16.36,.86,1.08,1.29);cbox('OSb',(-16.42,-.95,.34),(-16.40,.95,.70),m['yel'],.004);text('OVERSIZE LOAD',(-16.4215,0,.52),.235,m['decalk'],(0,-1,0),(0,0,1),bold=.004)
    return dict(z=zd,x0=x0,x1=x1)
# ---------------------------------------------------------------- loads
def bigwheel(r,w,hub,n=22):
    """ag tyre: bar lugs, dished rim. +Z outboard"""
    RB=m['rubber'];Y=m['yrim'];h=w/2;ri=r*.60
    lathe('AT',[(ri,-h*.8),(ri+.03,-h*.95),(r*.80,-h),(r*.93,-h*.93),(r*.955,-h*.7),(r*.965,0),(r*.955,h*.7),(r*.93,h*.93),(r*.80,h),(ri+.03,h*.95),(ri,h*.8)],(0,0,0),(0,0,1),RB,80,40)
    vs=[];fs=[]
    for k in range(n):
        for s in(-1,1):
            a0=2*math.pi*(k+(.5 if s>0 else 0))/n;q=len(vs);P=[(0,s*-.02*w,r),(.55,s*h*.62,r*.997),(.80,s*h*.985,r*.965),(.80,s*h*1.0,r*.88)];t=.05
            for a,z,rr_ in P:
                for dr,wd in((0,.62),(-.055*r/.9,1.0)):
                    for sd in(-1,1):ang=a0-a*.32+sd*t*wd/2/r*1.6;vs.append(((rr_+dr)*math.cos(ang),(rr_+dr)*math.sin(ang),z))
            for i in range(3):
                b=q+4*i;fs+=[(b,b+1,b+5,b+4),(b+1,b+3,b+7,b+5),(b+2,b,b+4,b+6)]
            fs+=[(q,q+2,q+3,q+1),(q+12,q+13,q+15,q+14)]
    obj('Lug',vs,fs,RB,False)
    lathe('ARim',[(ri+.012,-h*.8),(ri-.02,-h*.6),(ri-.02,h*.55),(ri+.012,h*.80),(ri+.02,h*.83),(ri-.005,h*.80),(ri-.05,h*.42),(ri*.62,h*.16),(ri*.58,h*.22),(ri*.36,h*.24),(0,h*.24)],(0,0,0),(0,0,1),Y,64,25)
    for k in range(8):a=2*math.pi*k/8;put('nutc',(ri*.47*math.cos(a),ri*.47*math.sin(a),h*.24),s=1.1);cbox('WLug',(ri*.80*math.cos(a)-.04,ri*.80*math.sin(a)-.04,h*.16),(ri*.80*math.cos(a)+.04,ri*.80*math.sin(a)+.04,h*.34),Y,.01)
    lathe('AHub',[(ri*.26,h*.24),(ri*.25,h*.24+hub),(ri*.18,h*.24+hub+.02),(0,h*.24+hub+.02)],(0,0,0),(0,0,1),m['iron'],28)
def agwheels():proto('AgR',lambda:bigwheel(.96,.68,.12));proto('AgF',lambda:bigwheel(.70,.55,.08,20))
def tractor(cx,z):
    """farm tractor facing the front of the trailer; cx = rear axle x"""
    X=lambda x:cx+x;Y=m['tbody'];K=m['black'];G=m['frame'];wb=2.95
    for s in(-1,1):puts_=put('AgR',(X(0),s*.93,z+.96),(0,s,0),RG.uniform(0,6));put('AgF',(X(wb),s*.90,z+.70),(0,s,0),RG.uniform(0,6))
    cyl('RAx',(X(0),-.8,z+.96),(X(0),.8,z+.96),.13,G,20);cyl('FAx',(X(wb),-.8,z+.70),(X(wb),.8,z+.70),.10,G,20);cbox('Tr',(X(-.55),-.30,z+.62),(X(1.5),.30,z+1.40),G,.04);cbox('Eng',(X(1.4),-.30,z+.62),(X(3.7),.30,z+1.25),G,.03)
    # bonnet
    S=[]
    for x,w,t,b in((1.35,.40,2.10,1.28),(2.2,.39,2.05,1.26),(3.1,.37,1.96,1.22),(3.7,.34,1.84,1.18),(3.95,.30,1.70,1.16),(4.02,.25,1.58,1.20)):S.append([(X(x),y,z+q) for y,q in rr(2*w,2*w-.10,b,t,.12,6,.03,.03)])
    loft('Bon',S,Y,True,angle=40)
    for s in(-1,1):
        ext('BonV',rpoly([(X(1.6),z+1.38),(X(3.35),z+1.34),(X(3.2),z+1.72),(X(1.6),z+1.82)],.05,4),s*.36,s*.405,K,.004);[cbox('BonL',(X(1.7+.115*i),s*.40,z+1.41),(X(1.76+.115*i),s*.412,z+1.68),m['frame'],.002) for i in range(13)];text('FIELDMASTER 8400',(X(2.55),s*.415,z+1.78),.095,m['decalk'],(-s,0,0),(0,0,1),bold=.001)
        loft('TLamp',[[(X(3.93)+dx,s*.20+y*k,z+1.52+q*k) for y,q in rr(.16,.16,-.055,.055,.03,4)] for dx,k in((0,1),(.075,.95),(.08,.85))],K,True);lathe('TLl',[(.04,0),(.03,.01),(0,.012)],(X(4.01),s*.20,z+1.52),(1,0,0),m['bulb'],20)
        # rear fender
        o=loft('RFen',[[(X(1.07*math.cos(R(a))),s*y,z+.96+1.07*math.sin(R(a))) for y in(.62,.66,1.20,1.24)] for a in range(18,158,8)],K,False,closed=False);k=o.modifiers.new('s','SOLIDIFY');k.thickness=.02
        o=loft('FFen',[[(X(wb+.80*math.cos(R(a))),s*y,z+.70+.80*math.sin(R(a))) for y in(.66,1.14)] for a in range(40,150,10)],K,False,closed=False);k=o.modifiers.new('s','SOLIDIFY');k.thickness=.015;tube('FFb',[(X(wb),s*.45,z+1.1),(X(wb),s*.75,z+1.49)],.02,K,3)
        cbox('RL',(X(-1.03),s*1.06-.09,z+1.42),(X(-.97),s*1.06+.09,z+1.52),m['redl'],.01);cbox('RLa',(X(-1.03),s*.90-.05,z+1.42),(X(-.97),s*.90+.05,z+1.52),m['amber'],.01)
        [o_ for o_ in[boxuv(cbox('Stp',(X(.85),s*.62,z+.62+.27*i),(X(1.25),s*(.92-.05*i),z+.645+.27*i),m['tread'],.003),8) for i in range(4)]];tube('StR',[(X(1.28),s*.60,z+2.1),(X(1.28),s*.92,z+1.5),(X(1.28),s*.92,z+.75)],.014,K,3,bend=.1)
        # cab posts
        for a,b in(((1.38,.62),(1.18,.74)),((.62,.80),(.55,.76)),((-.42,.74),(-.32,.74))):tube('Post',[(X(a[0]),s*a[1],z+1.50),(X(b[0]),s*b[1],z+2.96)],.035,K,4)
        ext('CGl',[(X(1.34),z+1.52),(X(1.17),z+2.92),(X(-.30),z+2.92),(X(-.40),z+1.75),(X(.3),z+1.52)],s*.765,s*.772,m['glass'],0);tube('Mir',[(X(1.2),s*.76,z+2.75),(X(1.32),s*1.18,z+2.72)],.012,K,3);cbox('MirB',(X(1.28),s*1.10,z+2.35),(X(1.34),s*1.30,z+2.72),K,.025)
        for x in(1.36,-.52):cbox('WkL',(X(x)-.03,s*.55-.07,z+3.02),(X(x)+.03,s*.55+.07,z+3.11),K,.012);cbox('WkLl',(X(x)+(.03 if x>0 else -.034),s*.55-.06,z+3.03),(X(x)+(.034 if x>0 else -.03),s*.55+.06,z+3.10),m['clearl'],.004)
        lathe('Beac',[(.055,0),(.055,.03),(.045,.035),(.045,.12),(.03,.14),(0,.142)],(X(-.2),s*.62,z+3.17),(0,0,1),m['amber'],24)
        tube('Link3',[(X(-.55),s*.32,z+.75),(X(-1.35),s*.42,z+.62)],.035,G,3);cyl('Lift',(X(-.6),s*.36,z+1.35),(X(-1.05),s*.38,z+.70),.025,m['galv'],10)
    loft('Roof',[[(X(x),y,z+q) for y,q in rr(2*w,2*w-.1,2.95+i,3.17-i,.08,5,.02,.05)] for x,w,i in((1.40,.72,.06),(1.34,.80,.01),(1.2,.83,0),(-.4,.83,0),(-.50,.80,.01),(-.55,.74,.05))],Y,True,angle=40)
    for a,b,mt in((1.36,1.175,'ws'),(-.42,-.31,'glass')):obj('CGl2',[(X(a),-.70,z+(1.6 if a>0 else 1.75)),(X(a),.70,z+(1.6 if a>0 else 1.75)),(X(b),.72,z+2.93),(X(b),-.72,z+2.93)],[(0,1,2,3)],m[mt],False)
    cbox('CFl',(X(-.4),-.72,z+1.42),(X(1.36),.72,z+1.52),K,.02);cbox('TSe',(X(-.15),-.25,z+1.75),(X(.35),.25,z+1.90),m['seat'],.05,4);cbox('TSb',(X(-.20),-.24,z+1.85),(X(-.06),.24,z+2.55),m['seat'],.05,4);tube('TW',[(X(.95+.08*math.sin(a)),.19*math.cos(a),z+2.08+.17*math.sin(a)) for a in[2*math.pi*i/20 for i in range(21)]],.014,m['dash'],3);cbox('TD',(X(.98),-.2,z+1.5),(X(1.2),.2,z+2.08),m['dash'],.04)
    tube('TEx',[(X(1.55),.46,z+1.6),(X(1.55),.46,z+2.9),(X(1.50),.46,z+3.02)],.045,m['stain'],6);[ring('TExG',.065,.004,.02,(X(1.55),.46,z+1.8+.12*i),(0,0,1),K,24) for i in range(7)]
    [cbox('Wt',(X(4.0),-.36+.09*i,z+.72),(X(4.35),-.29+.09*i,z+1.12),K,.02) for i in range(9)];tube('Hyd',[(X(-.6),.1,z+1.2),(X(-.85),.12,z+1.0),(X(-.8),.12,z+.85)],.014,m['hr'],2);cbox('Hitch',(X(-1.2),-.06,z+.50),(X(-.5),.06,z+.56),G,.008)
    # chains, binders, chocks
    for sx,ax in((-1,-.62),(1,3.75)):
        for s in(-1,1):
            a=(X(ax),s*.30,z+.70);b=(X(ax+sx*1.15),s*1.27,z-.02);chain(a,b,.03);p=V(a)*.45+V(b)*.55;binder(p+V((0,0,.02)),V(b)-V(a))
        for s in(-1,1):
            for q,r in((0,.96),(wb,.70)):
                if q==0:ext('Chock',[(X(q+sx*r*.72),z),(X(q+sx*(r*.72+.28)),z),(X(q+sx*r*.80),z+.18)],s*.80,s*1.05,m['yel'],.006)
def silo(cx,z,L=8.0,rad=1.72):
    B=m['silo'];O=m['org'];cz=z+rad+.22;x0=cx+L/2;x1=cx-L/2
    p=[(0,-.42),(rad*.35,-.40),(rad*.68,-.30),(rad*.90,-.14),(rad*.985,-.03),(rad,.03)]+[(rad,L-.03)]+[(rad*.985,L+.03),(rad*.90,L+.14),(rad*.68,L+.30),(rad*.35,L+.40),(0,L+.42)];lathe('Silo',p,(x0,0,cz),(-1,0,0),B,128,50)
    for i in range(7):x=x0-.02-(L-.04)*i/6;ring('SR',rad+.022,.03,.05,(x+.025,0,cz),(-1,0,0),B,128)
    for x in(x0-L*.22,x0-L*.30,x0-L*.70,x0-L*.78):lathe('Strap',[(rad+.023,-.05),(rad+.027,-.05),(rad+.027,.05),(rad+.023,.05)],(x,0,cz),(1,0,0),m['strap'],128)
    for y in(-1,1):
        for x in(x0-L*.22,x0-L*.30,x0-L*.70,x0-L*.78):cbox('StDn',(x-.05,y*(rad*.94),z-.05),(x+.05,y*(rad*.94)+.008*y,cz-rad*.25),m['strap'],0)
        for x in(x0-L*.14,x0-L*.5,x0-L*.86):ext('Cradle',[(y*.35,z),(y*1.30,z),(y*1.30,z+.62)]+[(y*rad*1.015*math.sin(a),cz-rad*1.015*math.cos(a)) for a in(.85,.70,.55,.40,.25)],x-.12,x+.12,m['wood'],.008,'x')
        t='GIANT TANK CO.';text(t,(cx,y*(rad+.034)*math.cos(.24),cz+(rad+.034)*math.sin(.24)),.37,m['decalw'],(-y,0,0),(0,-y*math.sin(.24),math.cos(.24)),bold=.004)
    # manway, pipes and lifting lugs
    xe=x1-.40;lathe('MW',[(.34,0),(.34,.16),(.42,.165),(.42,.21),(.38,.235),(0,.25)],(xe+.06,0,cz+.1),(-1,0,0),B,48);[put('bolt',(xe-.12,.39*math.cos(a),cz+.1+.39*math.sin(a)),(-1,0,0),s=1.5) for a in[2*math.pi*k/16 for k in range(16)]]
    for y in(-.34,.34):tube('MWh',[(xe-.10,y*1.5,cz-.42),(xe-.30,y*1.5,cz-.42),(xe-.30,y*1.5,cz+.62),(xe-.10,y*1.5,cz+.62)],.022,m['galv'],4,bend=.05)
    tube('Pipe1',[(x0-.4,-rad*.62,cz+rad*.86),(x1+.3,-rad*.62,cz+rad*.86),(x1-.35,-rad*.62,cz+rad*.62),(x1-.42,-.55,cz+.62)],.085,m['steel'],8,bend=.25);[cbox('Pc',(x-.03,-rad*.70,cz+rad*.72),(x+.03,-rad*.55,cz+rad*.86),m['galv'],.004) for x in(x0-1.4,cx,x1+1.4)]
    for x in(x0-.9,x1+.9):
        for y in(-.4,.4):ext('Lug',rpoly([(x-.10,cz+rad*.96),(x+.10,cz+rad*.96),(x+.07,cz+rad+.17),(x-.07,cz+rad+.17)],.04,4),y-.015,y+.015,B,.004);ring('LugH',.05,.018,.036,(x,y-.018,cz+rad+.10),(0,1,0),m['galv'],20)
    for x in(x0+.02,x1-.02):
        for a in range(0,360,30):put('mark',(x,(rad-.12)*math.cos(R(a)),cz+(rad-.12)*math.sin(R(a))),(1 if x>cx else -1,0,0),s=.7) if a in(0,180,30,150) else None
def coils(x0,z):
    """steel coils on racks"""
    for i in range(4):
        x=x0-2.1*i;p=[(.28,-.6)]+[(.30+.022*k,-.6-.004*(k%2)) for k in range(19)]+[(.73,-.58),(.73,.58)]+[(.70-.022*k,.6+.004*(k%2)) for k in range(19)]+[(.28,.6),(.28,-.6)];lathe('Coil',p,(x,0,z+.78),(1,0,0),m['galv'],72,20)
        for s in(-1,1):cbox('Rk',(x-.65,s*.42-.06,z),(x+.65,s*.42+.06,z+.10),m['wood'],.006);chain((x-.1*s,s*.28,z+1.40),(x-.1*s,s*1.27,z-.02),-.10)
        for q in(-.42,.42):lathe('Bd',[(.7335,-.018),(.7355,-.018),(.7355,.018),(.7335,.018)],(x+q,0,z+.78),(1,0,0),m['stain'],72)
def tmats(paint='#24262a',a='#1b4f9c',b='#c8541c'):
    m['tt1']=recol('tt1','Livery1',a,p=(0,.35,.2));m['tt2']=recol('tt2','Livery2',b,p=(0,.35,.2));recol('tpaint','TrailerPaint',paint,p=(.1,.35,.5));recol('silo','SiloBlue','#0f6cb4',p=(.1,.30,.6));m['yrim']=mat('RimYellow',(.72,.36,.012),0,.4,.4);m['tbody']=mat('TractorYellow',(.80,.40,.012),0,.28,.8);m['dkl']=mat('AluDecal',(.05,.09,.2),0,.45);m['corr']=mat('Corrugated',(.66,.67,.68),1,.20);m['punchk']=mat('UnitMesh',(.012,.012,.012),.3,.5);m['stain2']=mat('Polished',(.72,.72,.71),1,.10)
