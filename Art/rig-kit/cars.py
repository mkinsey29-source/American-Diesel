"""Road cars with real openings, interiors, lamps and trim. Every detail is projected onto the body so it always fits."""
from parts import *;from red import sm,dense
from mathutils.bvhtree import BVHTree
import longnose as LN
K_={
 'sedan':dict(L=4.85,wb=2.82,xf=.93,W=.925,r=.335,top=[(.93,.60),(.86,.70),(.62,.79),(-.20,.92),(-.62,.965),(-2.9,1.0),(-3.25,1.03),(-3.80,1.02),(-3.92,.92)],bot=.205,belt=.94,g0=(-.42,-3.42),g1=(-1.30,-2.72),roof=1.445,gw=(.83,.60),doors=(-.62,-1.62,-2.62),bp=-1.62,cp=-2.62),
 'suv':dict(L=4.95,wb=2.9,xf=.93,W=.985,r=.385,top=[(.93,.80),(.86,.94),(.62,1.03),(-.20,1.11),(-.62,1.14),(-2.9,1.17),(-3.6,1.18),(-3.94,1.17),(-4.02,1.05)],bot=.27,belt=1.12,g0=(-.44,-3.93),g1=(-1.15,-3.62),roof=1.80,gw=(.90,.70),doors=(-.60,-1.66,-2.72),bp=-1.66,cp=-2.76),
 'pickup':dict(L=5.9,wb=3.7,xf=.97,W=1.01,r=.405,top=[(.97,.92),(.90,1.07),(.62,1.15),(-.20,1.21),(-.62,1.22),(-3.0,1.26),(-4.0,1.28),(-4.85,1.28),(-4.93,1.22)],bot=.36,belt=1.21,g0=(-.46,-2.98),g1=(-1.10,-2.78),roof=1.92,gw=(.93,.74),doors=(-.62,-1.76,-2.78),bp=-1.76,cp=-2.80)}
def tyrecar(r):
    w=.115;ri=r*.68;lathe('T',[(ri,-w*.8),(ri+.012,-w*.95),(r*.88,-w),(r*.975,-w*.88),(r,-w*.7),(r,-w*.3),(r-.007,-w*.27),(r-.007,-w*.2),(r,-w*.17),(r,w*.17),(r-.007,w*.2),(r-.007,w*.27),(r,w*.3),(r,w*.7),(r*.975,w*.88),(r*.88,w),(ri+.012,w*.95),(ri,w*.8)],(0,0,0),(0,0,1),m['rubber'],72,30)
    A=m['alu'];lathe('R',[(ri,-w*.8),(ri-.018,-w*.5),(ri-.018,w*.55),(ri+.004,w*.82),(ri+.008,w*.86),(ri-.008,w*.86),(ri-.02,w*.7)],(0,0,0),(0,0,1),A,64,30);lathe('Dc',[(r*.42,-.01),(r*.42,.0),(.05,.0),(0,.0)],(0,0,0),(0,0,1),m['steel'],40);cbox('Cal',(r*.26,-.07,-.03),(r*.46,.07,.03),m['iron'],.01)
    for k in range(10):
        a=2*math.pi*k/10+(.10 if k%2 else -.10);c,s=math.cos(a),math.sin(a);loft('Sp',[[(q*c-e*s,q*s+e*c,z) for e,z in((-wd,h-.02),(wd,h-.02),(wd*.7,h),(-wd*.7,h))] for q,wd,h in((.035,.020,w*.62),(ri*.5,.013,w*.66),(ri-.012,.017,w*.78))],A,True,angle=40,bev=.002)
    lathe('Cp',[(.045,w*.45),(.045,w*.66),(.036,w*.70),(0,w*.71)],(0,0,0),(0,0,1),A,28)
    for k in range(5):a=2*math.pi*k/5+.3;lathe('Ln',[(.010,w*.4),(.010,w*.66),(0,w*.67)],(.056*math.cos(a),.056*math.sin(a),0),(0,0,1),m['galv'],6)
def car(kind='sedan',paint='#8f1620',police=False,at=(0,0),rz=0,plate='WA 4KD 219'):
    c=K_[kind];old=lib.COL;col=bpy.data.collections.new('Car');bpy.context.scene.collection.children.link(col);lib.COL=col;S0=m['paint'];P=m['paint']=mat('Car_'+kind+paint,hexcol(paint),.35,.26,1);C=m['chrome'];K=m['gasket'];tag=f'cw{c["r"]}'
    if tag not in PR:proto(tag,tyrecar,c['r'])
    x1=c['xf']-c['L'];W=c['W'];r=c['r'];zb=c['bot'];wb=c['wb']
    pw=lambda x:W*min(1,(1-.34*max(0,(x-(c['xf']-.55))/.55)**2.6))*(1-.20*max(0,((x1+.5)-x)/.5)**2.4);n=64;secs=[]
    xs=[c['xf']-c['L']*(.5-.5*math.cos(math.pi*i/n)) for i in range(n+1)];tp=lambda x:sm(c['top'],max(min(x,c['xf']),c['top'][-1][0]))
    for x in xs:
        w=pw(x);zt=tp(x);b=zb+.07*max(0,(x-(c['xf']-.3))/.3)**2+.10*max(0,((x1+.45)-x)/.45)**1.5;h=zt-b;pr=[(0,b),(w*.80,b),(w*.93,b+.035),(w*.975,b+h*.14),(w*.99,b+h*.30),(w*.985,b+h*.45),(w*1.0,b+h*.62),(w*1.002,b+h*.76),(w*.992,b+h*.86),(w*.965,b+h*.94),(w*.91,zt-.012),(w*.78,zt),(w*.55,zt+.010),(w*.28,zt+.016),(0,zt+.018)];secs.append([(x,-y,z) for y,z in pr]+[(x,y,z) for y,z in pr[-2:0:-1]])
    body=loft('Body',secs,P,True,angle=50)
    bvh=lambda o:(bpy.context.view_layer.update(),BVHTree.FromObject(o,bpy.context.evaluated_depsgraph_get()))[1]
    B=bvh(body)
    # greenhouse
    (a0,b0),(a1,b1)=c['g0'],c['g1'];w0,w1=c['gw'];gs=[];Z0=c['belt']-.10
    for i in range(15):
        if i<11:t=i/10;z=Z0+(c['roof']-.05-Z0)*t;e=t**1.25;xa=a0+(a1-a0)*t;xb=b0+(b1-b0)*t;w=w0+(w1-w0)*e
        else:
            q=(i-10)/4;z=c['roof']-.05+.05*math.sin(q*math.pi/2);k=.42*(1-math.cos(q*math.pi/2));xa=a1-k*.8;xb=b1+k*.8;w=w1-k*.75
        ring_=[]
        for j in range(72):
            u=2*math.pi*j/72;e_=2/5.5;cx,cy=math.cos(u),math.sin(u);X=abs(cx)**e_*(1 if cx>0 else -1);Y=abs(cy)**e_*(1 if cy>0 else -1);ring_.append(((xa+xb)/2+(xa-xb)/2*X*(1+.03*(1-Y*Y)*(1 if cx>0 else .5)),w*Y,z))
        gs.append(ring_)
    gh=loft('House',gs,P,True,angle=50);H=bvh(gh);inner=loft('Hin',[[((a0+b0)/2*0+(x-(sum(p[0] for p in q)/72))*.93+sum(p[0] for p in q)/72,y*.93,z-.035) for x,y,z in q] for q in gs],m['int'],True);LN.boolean(gh,inner)
    cav=cbox('Cav',(a0-.35,-W*.80,zb+.16),(b0+.35,W*.80,c['belt']+.06),m['int'],.05);LN.boolean(body,cav)
    def proj(T,p,d,off):
        o=V(p)-V(d)*6;h=T.ray_cast(o,V(d))
        if h[0] is None:h=T.find_nearest(V(p))
        nn=h[1] if h[1].dot(V(d))<0 else -h[1];return h[0]+nn*off,nn
    def patch(T,poly,mk,d,mt,off=.004,nm='Pt',st=.06,rim=None,rr_=.005):
        dn=dense(poly,st);cx=sum(a for a,_ in dn)/len(dn);cy=sum(b for _,b in dn)/len(dn);N=5;vs=[];k=len(dn)
        for j in range(N):t=1-j/N;vs+=[tuple(proj(T,mk(cx+(a-cx)*t,cy+(b-cy)*t),d,off)[0]) for a,b in dn]
        vs.append(tuple(proj(T,mk(cx,cy),d,off)[0]));fs=[(j*k+i,j*k+(i+1)%k,(j+1)*k+(i+1)%k,(j+1)*k+i) for j in range(N-1) for i in range(k)]+[((N-1)*k+i,(N-1)*k+(i+1)%k,N*k) for i in range(k)];obj(nm,vs,fs,mt)
        if rim:tube(nm+'R',[proj(T,mk(a,b),d,off)[0] for a,b in dn+dn[:1]],rr_,rim,2)
    def line(T,pts,mk,d,mt,rad=.0035,off=0):tube('Ln',[proj(T,mk(a,b),d,off)[0] for a,b in dense(pts,.05,False)],rad,mt,1)
    SD=lambda s:((lambda a,b:(a,s*.9,b)),(0,-s,0));lf=pw(c['xf']-.24)*.965;lb=pw(x1+.22)*.965;FR=((lambda a,b:(1,max(-lf,min(lf,a)),b)),(-1,0,0));BK=((lambda a,b:(x1-.2,max(-lb,min(lb,a)),b)),(1,0,0))
    zt_=c['roof']-.075;zl=c['belt']+.035;sl=lambda z,a,b:a+(b-a)*(z-Z0)/(c['roof']-.05-Z0)
    for s in(-1,1):
        mk,d=SD(s);fa=lambda z:sl(z,a0,a1)-.13;fb=lambda z:sl(z,b0,b1)+.14
        wins=[[(fa(zl)-.03,zl),(fa(zt_),zt_),(c['bp']+.045,zt_+.012),(c['bp']+.045,zl)],[(c['bp']-.045,zl),(c['bp']-.045,zt_+.012),(max(c['cp']+.03,fb(zt_)),zt_),(max(c['cp']+.0,fb(zl)),zl)]]
        if kind=='suv':wins.append([(c['cp']-.06,zl),(c['cp']-.06,zt_),(fb(zt_)+.02,zt_-.01),(fb(zl)+.02,zl)])
        for q in wins:
            q=rpoly(q,.045,4);cut=ext('Wc',q,s*.35,s*1.3,m['int'],0);LN.boolean(gh,cut);patch(H,q,mk,d,m['glass'],-.012,'Win');line(H,q+q[:1],mk,d,m['ruba'],.009)
        xe=fb(zl) if kind!='pickup' else c['cp'];line(H,[(fa(zl)+.02,zl-.022),(xe-.03,zl-.022)],mk,d,C,.007,.003);line(H,[(fa(zl)+.02,zl),(fa(zt_)+.02,zt_+.02),(xe if kind!='sedan' else fb(zt_)-.06,zt_+.03)],mk,d,C if kind!='pickup' else m['ruba'],.006,.003)
        # arches: cut wells, flared lips, wheels
        for xw in(0,-wb):
            w_=cyl('Well',(xw,s*W*.60,r),(xw,s*(W+.2),r),r+.065,K,48);LN.boolean(body,w_);A_=[(xw+(r+.066)*math.cos(R(a)),r+(r+.066)*math.sin(R(a))) for a in range(-14,196,7)];line(B,[p for p in A_ if p[1]>zb+.02],mk,d,P if kind!='pickup' else m['ruba'],.011);put(tag,(xw,s*(W-.135),r),(0,s,0),RG.uniform(0,6))
        # doors
        dx=c['doors'];zq=zb+.15;zu=c['belt']-.005
        for i in range(2):
            a,b=dx[i],dx[i+1];q=[(a,zu),(a+.02,zq+.10),(a-.03,zq),(b+.02,zq),(b,zu)]
            if i==1 and kind=='sedan':q=[(a,zu),(a,zq),(b+.40,zq),(b+.26,zq+.20),(b+.02,zq+.45),(b,zu)]
            line(B,rpoly(q,.02,2)[1:],mk,d,K,.0042)
            hx=b+.13;p,nn=proj(B,mk(hx+.06,zu-.085),d,.002);cbox('Hd',(p.x-.10,p.y-s*.0,p.z-.013),(p.x+.08,p.y+s*.028,p.z+.013),C if kind=='sedan' else P,.010,3);cbox('Hdk',(p.x-.07,p.y-s*.01,p.z-.030),(p.x+.05,p.y+s*.003,p.z-.012),K,.006)
        line(B,[(c['xf']-.55,zb+.36),(-1.5,zb+.37),(x1+.45,zb+.40)],mk,d,P,.006);line(B,[(.10-r-.12,zb+.05),(-wb+r+.12,zb+.05)],mk,d,m['ruba'],.022)
        # mirrors
        mx=a0-.30;my=W-.02;loft('Mir',[[(mx+dx_,s*(my+.13)+y*k,c['belt']+.09+z*k) for y,z in rr(.21,.21,-.065,.065,.045,5)] for dx_,k in((.09,.45),(.07,.75),(.03,.96),(-.02,1),(-.03,.97))],P,True,angle=50);cbox('MirG',(mx-.034,s*(my+.13)-.09,c['belt']+.035),(mx-.029,s*(my+.13)+.09,c['belt']+.145),m['mirr'],.004);cbox('MirF',(mx-.02,s*(my-.12),c['belt']-.0),(mx+.03,s*(my+.10),c['belt']+.045),m['black'],.012)
        # lamps
        zc=tp(c['xf']-.05);mk,d=FR;fw=pw(c['xf']-.02)
        hl=[(s*fw*1.18,zc-.03),(s*fw*.55,zc-.085),(s*fw*.57,zc-.185),(s*fw*1.20,zc-.165)] if kind!='pickup' else [(s*fw*1.22,zc-.06),(s*fw*.72,zc-.06),(s*fw*.72,zc-.31),(s*fw*1.22,zc-.31)]
        patch(B,rpoly(hl,.02,3),mk,d,K,.002,'HLk',rim=C if kind=='pickup' else K,rr_=.006)
        for f in(.70,.93) if kind!='pickup' else(.92,):
            for dz in((0,) if kind!='pickup' else(-.075,.075)):
                p,nn=proj(B,mk(s*fw*f,sum(q[1] for q in hl)/4+dz),d,.0);lathe('Pj',[(.052,.004),(.048,.014),(.040,.012),(.038,.004)],p,V((1,s*.18,.0)),C,28);lathe('Pl',[(.038,.004),(.03,.016),(0,.024)],p,V((1,s*.18,0)),m['head'] if f<.8 else m['bulb'],24)
        patch(B,rpoly(hl,.02,3),mk,d,m['lensc'],.026,'HLl');p=proj(B,mk(s*fw*.86,zb+.20),d,0)[0];lathe('Fog',[(.055,0),(.055,.012),(.045,.016),(.04,.006),(0,.012)],p,(1,s*.2,0),C,24)
        mk,d=BK;bw=pw(x1+.02);zr=tp(x1+.10)
        tl=[(s*bw*1.18,zr-.05),(s*bw*.62,zr-.07),(s*bw*.66,zr-.20),(s*bw*1.20,zr-.23)] if kind=='sedan' else [(s*bw*1.20,zr-.02),(s*bw*.90,zr-.02),(s*bw*.90,zr-.42),(s*bw*1.20,zr-.42)]
        patch(B,rpoly(tl,.02,3),mk,d,m['redl'],.006,'TL',rim=K,rr_=.005);cen=(sum(q[0] for q in tl)/4,sum(q[1] for q in tl)/4);patch(B,rpoly([(cen[0]+(a-cen[0])*.42,cen[1]+(b-cen[1])*.24-.04) for a,b in tl],.008,2),mk,d,m['clearl'],.010,'TLr');patch(B,rpoly([(cen[0]+(a-cen[0])*.8,cen[1]+(b-cen[1])*.10+.045) for a,b in tl],.004,2),mk,d,m['amber'],.010,'TLa')
        cyl('Exh',(x1+.12,s*W*.55,zb+.04),(x1-.015,s*W*.55,zb+.04),.034,m['chrome'],20)
    # grille, badge, plates, bumpers
    mk,d=FR;zc=tp(c['xf']-.05);gw=fw*(.50 if kind!='pickup' else .68);gz=(zc-.10,zc-.24) if kind=='sedan' else (zc-.06,zc-.32);g=rpoly([(-gw,gz[0]),(gw,gz[0]),(gw*.90,gz[1]),(-gw*.90,gz[1])],.025,4);patch(B,g,mk,d,K,.003,'Gr',rim=C,rr_=.010)
    for i in range(1,5):z=gz[0]+(gz[1]-gz[0])*i/5;line(B,[(-gw*.95,z),(gw*.95,z)],mk,d,C if kind!='sedan' or i==2 else m['black'],.007,.006)
    p=proj(B,mk(0,sum(gz)/2),d,.008)[0];lathe('Bdg',[(.045,0),(.045,.012),(.036,.016),(0,.017)],p,(1,0,0),C,30)
    lg=rpoly([(-fw*.62,zb+.25),(fw*.62,zb+.25),(fw*.70,zb+.11),(-fw*.70,zb+.11)],.03,4);patch(B,lg,mk,d,K,.003,'LGr',rim=m['ruba'],rr_=.006);[line(B,[(-fw*.64,zb+.11+.035*i),(fw*.64,zb+.11+.035*i)],mk,d,m['black'],.005,.005) for i in range(1,4)]
    line(B,[(-fw*1.1,gz[1]-.035),(fw*1.1,gz[1]-.035)],mk,d,K,.003)
    if kind=='pickup':patch(B,rpoly([(-fw*1.2,zb+.33),(fw*1.2,zb+.33),(fw*1.2,zb+.06),(-fw*1.2,zb+.06)],.03,3),mk,d,C,.018,'FBmp',rim=C,rr_=.012)
    def plate_(x,z,dr):
        cbox('PlF',(x-.008,-.165,z-.085),(x+.008,.165,z+.085),C,.004);cbox('Pl',(x+dr*.007-.002,-.155,z-.076),(x+dr*.007+.002,.155,z+.076),m['plate'],.004);text(plate,(x+dr*.0105,0,z-.008),.062,m['hb'],(0,dr,0),(0,0,1));text('EVERGREEN STATE',(x+dr*.0105,0,z+.055),.018,m['tred'],(0,dr,0),(0,0,1))
    p=proj(B,mk(0,zb+(.18 if kind!='pickup' else .22)),d,.024)[0];plate_(p.x,p.z,1)
    mk,d=BK;zr=tp(x1+.10);p=proj(B,mk(0,zr-.22 if kind!='pickup' else zb+.30),d,.012)[0];plate_(p.x,p.z,-1);line(B,[(-bw*1.1,zb+.42),(bw*1.1,zb+.42)],mk,d,K,.004);patch(B,rpoly([(-bw*1.05,zb+.36),(bw*1.05,zb+.36),(bw*1.05,zb+.08),(-bw*1.05,zb+.08)],.04,3),mk,d,C if kind=='pickup' else P,.014,'RBmp',rim=m['ruba'],rr_=.006);[patch(B,rpoly([(s*bw*.98,zb+.17),(s*bw*.76,zb+.17),(s*bw*.76,zb+.13),(s*bw*.98,zb+.13)],.01,2),mk,d,m['redl'],.018,'Rf') for s in(-1,1)]
    p=proj(B,mk(0,zr-.10),d,.006)[0];cbox('TrB',(p.x-.006,-.30,p.z-.012),(p.x+.004,.30,p.z+.012),C,.004)
    # hood + trunk seams
    UP=((lambda a,b:(a,b,5)),(0,0,-1));hx=c['xf']-.13;line(B,[(a0-.02,-W*.80),(hx-.3,-W*.76),(hx,-W*.55),(hx+.02,0),(hx,W*.55),(hx-.3,W*.76),(a0-.02,W*.80)],*UP,K,.0045);[line(B,[(hx-.12,s*W*.34),(a0+.06,s*W*.50)],*UP,P,.006) for s in(-1,1)]
    if kind=='sedan':line(B,[(b0+.02,-W*.72),(x1+.10,-W*.70)],*UP,K,.004);line(B,[(b0+.02,W*.72),(x1+.10,W*.70)],*UP,K,.004)
    if kind=='pickup':
        bed=cbox('Bed',(x1+.10,-W*.80,.72),(c['cp']-.24,W*.80,1.6),m['black'],.03);LN.boolean(body,bed);[cbox('BRl',(x1+.05,s*W*.80-.0,1.285),(c['cp']-.20,s*W*.96,1.305),m['ruba'],.008) for s in(-1,1)];[cbox('BRib',(x1+.12,-W*.78+.115*i,.72),(c['cp']-.26,-W*.78+.115*i+.05,.735),m['black'],.004) for i in range(14)];cbox('TBx',(c['cp']-.75,-W*.86,1.20),(c['cp']-.26,W*.86,1.40),m['tread'],.012);boxuv(lib.COL.objects[-1],8);patch(B,rpoly([(-.55,zr-.09),(.55,zr-.09),(.55,zr-.26),(-.55,zr-.26)],.03,3),*BK,K,.002,'TGe');text('CASCADE',(proj(B,(x1-.2,0,zr-.17),(1,0,0),.004)[0].x-.002,0,zr-.17),.13,C,(0,-1,0),(0,0,1),.004)
    # screens
    for T0_,sgn,A0,A1,wm in((FR,1,a0,a1,1.0),(BK,-1,b0,b1,.94)):
        mk,d=T0_;q=rpoly([(-w0*.86*wm,zl+.01),(w0*.86*wm,zl+.01),(w1*.90*wm,zt_+.015),(-w1*.90*wm,zt_+.015)],.07,5);cut=ext('Wc',q,sgn*3+(A0+A1)/2-(0 if sgn>0 else 0),(A1-sgn*.10),m['int'],0,'x');LN.boolean(gh,cut);patch(H,q,mk,d,m['ws'] if sgn>0 else m['glass'],-.010,'Scr');line(H,q+q[:1],mk,d,m['ruba'],.010)
    for y0,y1 in((.60,.08),(.0,-.52)):
        pp=[proj(H,(1,y0,zl+.0),(-1,0,0),.012)[0],proj(H,(1,(y0+y1)/2,zl+.035),(-1,0,0),.028)[0],proj(H,(1,y1,zl+.05),(-1,0,0),.016)[0]];tube('Wp',pp,.007,m['black'],2)
    # interior
    zs=zb+.30;xs0=c['bp'];cbox('Dsh',(a0-.55,-W*.76,c['belt']-.25),(a0-.12,W*.76,c['belt']+.01),m['dash'],.05,4);wx=a0-.72;wz=c['belt']+.0;tube('StW',[(wx+.06*math.sin(a),.36+.18*math.cos(a),wz+.165*math.sin(a)) for a in[2*math.pi*i/24 for i in range(25)]],.014,m['dash'],3);cbox('Hub',(wx-.02,.30,wz-.04),(wx+.05,.42,wz+.04),m['dash'],.02)
    for xq,ys in((xs0+.10,(-.37,.37)),(c['cp']+.32,(-.42,0,.42))):
        for y in ys:cbox('Bk',(xq-.16,y-.22,zs+.05),(xq-.02,y+.22,c['belt']+.10),m['seat'],.05,4);cbox('Bt',(xq-.08,y-.23,zs-.05),(xq+.42,y+.23,zs+.12),m['seat'],.05,4);cbox('Hr',(xq-.15,y-.12,c['belt']+.13),(xq-.05,y+.12,c['belt']+.29),m['seat'],.04,4)
    o=proj(H,(a1-.10,0,5),(0,0,-1),0)[0];cbox('RvM',(o.x-.02,-.11,o.z-.14),(o.x+.0,.11,o.z-.08),m['black'],.01);tube('Ant',[(b1+.1,0,c['roof']),(b1-.0,0,c['roof']+.12)],.006,m['black'],2)
    if kind=='suv':[tube('Rack',[(a1-.25,s*w1*.86,c['roof']-.04),(a1-.35,s*w1*.86,c['roof']+.05),(b1+.35,s*w1*.86,c['roof']+.05),(b1+.25,s*w1*.86,c['roof']-.04)],.016,m['stain'],4,bend=.05) for s in(-1,1)]
    if police:
        X=(a1+b1)/2+.12;z=c['roof']+.03;cbox('LbB',(X-.14,-.58,z-.01),(X+.14,.58,z+.035),m['black'],.02);n=8
        for i in range(n):y=-.56+1.12*i/n;cbox('Lb',(X-.135,y+.004,z+.035),(X+.135,y+1.12/n-.004,z+.11),m['redl' if i<n/2 else 'polb'],.018,3)
        for s in(-1,1):
            mk,d=SD(s);dq=[(c['doors'][0]-.005,c['belt']-.015),(c['doors'][0]-.005,zb+.16),(c['doors'][2]+.42,zb+.16),(c['doors'][2]+.02,c['belt']-.10),(c['doors'][2]+.02,c['belt']-.015)];patch(B,dq,mk,d,m['whitep'],.0022,'Dw',.05);p=proj(B,mk(-1.45,zb+.50),d,.006)[0];text('POLICE',(-1.62,p.y+s*.002,zb+.505),.24,m['decalk'],(-s,0,0),(0,0,1),bold=.003);text('CASCADE FALLS',(-1.62,p.y+s*.004,zb+.35),.07,m['decalk'],(-s,0,0),(0,0,1))
        tube('Push',[(c['xf']+.02,-.45,zb+.1),(c['xf']+.09,-.45,zb+.45),(c['xf']+.09,.45,zb+.45),(c['xf']+.02,.45,zb+.1)],.022,m['black'],4,bend=.05);p=proj(B,(a0-.02,W*.85,5),(0,0,-1),0)[0];cyl('Spot',(p.x-.05,p.y,p.z+.10),(p.x+.07,p.y,p.z+.10),.055,C,24)
    LN.flush_cuts([body,gh]);m['paint']=S0;lib.COL=old;M_=Matrix.Translation((*at,0))@Matrix.Rotation(rz,4,'Z');bpy.context.view_layer.update()
    for o in col.objects:o.matrix_world=M_@o.matrix_world
    return col
if __name__=='__main__':
    from shot import *;import yard as YD
    start();m['polb']=mat('PoliceBlue',(.01,.05,.6),0,.1,1,(.02,.1,1),.4)
    t0=time.time();car('sedan','#7d1a20',at=(0,0));car('suv','#2d3f52',at=(-.2,3.0));car('pickup','#d8d8d4',at=(.6,-3.2));car('sedan','#0b0b0d',True,at=(-6.8,-.2),plate='EXEMPT 41');print('BUILT cars',round(time.time()-t0),tris(),flush=True);S=YD.setup();render('cars',{'fq':((6.6,8.0,2.0),(-1.9,.4,.75),42),'rq':((-10.6,8.2,2.2),(-3.4,.3,.7),46)},sun=S,pc=75,sp=16)
