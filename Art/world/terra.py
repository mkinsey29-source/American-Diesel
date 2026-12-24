"""Terrain, roads and river for the 16x16 km region. x east, y north, metres. Sector (sx,sz) = x sx..sx+1 km, y sz..sz+1 km."""
import numpy as np
from scipy.spatial import cKDTree
from scipy.ndimage import gaussian_filter1d
import shapely
from shapely.geometry import Polygon,LineString
from shapely import affinity
_r=np.random.default_rng(7);_P=_r.random((256,256))
def ss(a,b,x):t=np.clip((x-a)/(b-a),0,1);return t*t*(3-2*t)
def vn(x,y):
    i=np.floor(x).astype(int);j=np.floor(y).astype(int);f=x-i;g=y-j;f=f*f*f*(f*(f*6-15)+10);g=g*g*g*(g*(g*6-15)+10);P=lambda a,b:_P[a&255,b&255]
    return (P(i,j)*(1-f)+P(i+1,j)*f)*(1-g)+(P(i,j+1)*(1-f)+P(i+1,j+1)*f)*g
def fbm(x,y,s,o=5,ridge=False):
    r=0;a=.5;x=x/s;y=y/s
    for k in range(o):
        n=vn(x+k*17.3,y+k*31.7);n=1-np.abs(2*n-1) if ridge else n
        r=r+a*n;a*=.5;x,y=1.9*(x*.8-y*.6),1.9*(x*.6+y*.8)
    return r
RED=(5500,7500);HZ=4.;FZ=75.
def rect(x,y,x0,y0,x1,y1,f):
    d=np.hypot(np.maximum(np.maximum(x0-x,x-x1),0),np.maximum(np.maximum(y0-y,y-y1),0));return 1-ss(0,f,d)
def cityA(x,y,f=500):return _mA(x,y,f)
def cityB(x,y,f=600):return _mB(x,y,f)
def crs(P,step=20,closed=False):
    P=np.array(P,float)*1000;Q=np.vstack([P[-1],P,P[:2]]) if closed else np.vstack([2*P[0]-P[1],P,2*P[-1]-P[-2]]);o=[]
    for i in range(1,len(Q)-2):
        a,b,c,d=Q[i-1:i+3];n=max(2,int(np.linalg.norm(c-b)/step));t=np.linspace(0,1,n,endpoint=False)[:,None];o.append(.5*((2*b)+(-a+c)*t+(2*a-5*b+4*c-d)*t*t+(-a+3*b-3*c+d)*t**3))
    if not closed:o.append(Q[-2:-1])
    return np.vstack(o)
# Harbor City shoreline: angled port quay, boat basin, curved downtown bay, headland, river mouth
QA=(2000.,2225.);QB=(2776.,2025.)
SHORE=np.vstack([crs([(.6,3.3),(1.05,2.95),(1.3,2.62),(1.62,2.5),(1.86,2.33),(2.0,2.225)]),np.array([QA,QB]),np.array([[2835.,2255.]]),crs([(2.90,2.36),(3.05,2.47),(3.3,2.52),(3.55,2.46),(3.75,2.30),(3.88,2.08),(4.05,1.93),(4.28,1.90),(4.45,2.03),(4.62,2.21),(4.85,2.27),(5.3,2.25),(5.9,2.12),(6.6,2.25)])])
LAND=Polygon(np.vstack([SHORE,[[6600,9000],[600,9000]]])).buffer(0);shapely.prepare(LAND);_ST=cKDTree(np.array([p for a,c in zip(SHORE[:-1],SHORE[1:]) for p in np.linspace(a,c,max(2,int(np.linalg.norm(c-a)/8)),endpoint=False)]))
# irregular city footprints
def rough(P,amp,seed):
    q=crs(P,25,True);c=q.mean(0);v=q-c;L=np.linalg.norm(v,axis=1)[:,None];n=(fbm(q[:,0]+seed,q[:,1],420,4)-.47)[:,None];return Polygon(q+v/L*n*amp).buffer(0)
URB=rough([(1.55,2.6),(1.42,3.1),(1.7,3.45),(1.6,3.95),(2.05,4.2),(2.35,4.65),(2.85,4.5),(3.25,4.85),(3.75,4.62),(4.1,4.85),(4.45,4.45),(4.62,3.9),(4.5,3.4),(4.86,3.0),(4.8,2.35),(4.4,1.6),(3.4,1.6),(2.0,1.6)],900,0)
CB=(11750.,11000.);CA=(3100.,3350.);BROT=205.
def toB(g):return affinity.translate(affinity.rotate(g,BROT,origin=CA),CB[0]-CA[0],CB[1]-CA[1])
URBB=toB(rough([(1.75,2.75),(1.5,3.2),(1.8,3.5),(1.7,4.0),(2.15,4.15),(2.5,4.6),(2.95,4.4),(3.35,4.7),(3.8,4.45),(4.15,4.3),(4.3,3.8),(4.2,3.3),(4.4,2.85),(4.0,2.4),(3.4,2.15),(2.7,2.35),(2.2,2.3)],900,5e3))
def _mask(P):
    shapely.prepare(P);t=cKDTree(np.array([P.exterior.interpolate(d).coords[0] for d in np.arange(0,P.exterior.length,15)]))
    def f(x,y,w):
        x=np.asarray(x,float);y=np.asarray(y,float);p=np.c_[x.ravel(),y.ravel()];d,_=t.query(p,distance_upper_bound=max(w,1)+1);d=np.where(np.isinf(d),1e9,d);d=np.where(shapely.contains_xy(P,p[:,0],p[:,1]),0,d);return (1-ss(0,max(w,1),d)).reshape(x.shape)
    return f
_mA=_mask(URB);_mB=_mask(URBB)
def D(x,y):return (y-.95*x+420)/1.38
def coast(x,y):
    x=np.asarray(x,float);y=np.asarray(y,float);n=(fbm(x,y,1500,4)-.47);yc=2203+n*1500;xc=1350+n*1700;o=np.minimum(y-yc,x-xc)
    w=rect(x,y,1150,900,5700,3900,650);p=np.c_[x.ravel(),y.ravel()];d,_=_ST.query(p);d=(d*np.where(shapely.contains_xy(LAND,p[:,0],p[:,1]),1,-1)).reshape(x.shape);return o*(1-w)+d*w
def raw(x,y):
    d=D(x,y);h=8+70*ss(5000,22000,x+y)+fbm(x,y,900,4)*16
    nw=ss(300,5600,d+(fbm(x,y,2500,3)-.45)*1400);ne=ss(29500,36000,x+y)
    wx=x+900*fbm(x+9e3,y,2100,3)-.3*y;wy=y+900*fbm(x,y+9e3,2100,3)+.3*x;m=fbm(wx,wy,2600,8,True);h=h+nw*(80+1150*np.clip(m-.32,0,1)*1.35)+ne*1000*m
    h=h+ss(2200,6500,-d)*330*fbm(x,y,1900,6,True)
    # open pit: benches cut down from the hillside
    r=np.hypot((x-RED[0]),(y-RED[1])*1.15)*(1+.25*(fbm(x,y,260,3)-.45));pit=165+np.clip((r-105)/22,0,None)
    b=np.clip(r-105,0,None);st=b/34;k=np.floor(st);fr=st-k;ter=105+(k+ss(.62,.98,fr))*15.
    h=np.where(r<430,np.minimum(h,ter),h)
    a=cityA(x,y);h=h*(1-a)+HZ*a;a=cityB(x,y);h=h*(1-a)+FZ*a
    s=coast(x,y);k=ss(0,420,s);k=np.maximum(k,cityA(x,y,60)*ss(0,14,s));h=np.where(s>0,(1.2+h*0)*(1-k)+h*k,np.maximum(-30,s*.12-.5));return h
def cr(P,step=10):
    P=np.array(P,float);P=np.vstack([2*P[0]-P[1],P,2*P[-1]-P[-2]]);o=[]
    for i in range(1,len(P)-2):
        a,b,c,d=P[i-1:i+3];n=max(2,int(np.linalg.norm(c-b)/step));t=np.linspace(0,1,n,endpoint=False)[:,None]
        o.append(.5*((2*b)+(-a+c)*t+(2*a-5*b+4*c-d)*t*t+(-a+3*b-3*c+d)*t**3))
    o.append(P[-2:-1]);return np.vstack(o)
ART=[ # main roads, km
 [(1.45,2.95),(1.8,2.78),(2.2,2.74),(2.62,2.60),(2.95,2.62),(3.3,2.70),(3.62,2.66),(3.86,2.45),(4.02,2.2),(4.3,2.13),(4.5,2.3),(4.72,2.62)],
 [(3.27,2.52),(3.33,2.95),(3.24,3.3),(3.36,3.7),(3.3,4.05),(3.5,4.45)],
 [(1.3,3.3),(1.75,3.32),(2.2,3.18),(2.7,3.26),(3.24,3.3),(3.7,3.18),(4.03,3.35),(4.45,3.2),(4.8,3.3)],
 [(2.2,2.74),(2.28,3.0),(2.2,3.18),(2.02,3.55),(2.12,3.95),(2.5,4.25),(2.95,4.2),(3.3,4.05),(3.75,4.12),(4.17,3.95),(4.5,4.15)],
 [(3.86,2.45),(3.55,2.92),(3.24,3.3),(2.86,3.62),(2.62,3.92),(2.5,4.25),(2.3,4.6)],
 [(2.62,2.60),(2.74,2.95),(2.7,3.26),(2.86,3.62),(2.95,4.2),(3.05,4.7)],
 [(1.5,3.75),(2.02,3.55),(2.45,3.55),(2.86,3.62),(3.36,3.7),(3.85,3.62),(4.17,3.75),(4.6,3.72)],
 [(3.7,3.18),(3.78,2.86),(4.1,2.95),(4.5,2.92),(4.8,2.8)],
]
CEN=np.array([3420.,2830.])
def warp(xy):
    xy=np.asarray(xy,float);x,y=xy[:,0],xy[:,1];a=ss(500,1300,np.hypot(x-CEN[0],y-CEN[1]))*ss(2350,2750,y)*95
    return np.c_[x+a*(fbm(x,y,430,2)-.375)*2,y+a*(fbm(x+3e3,y+7e3,430,2)-.375)*2]
WART=[warp(crs(a,12)) for a in ART]
def _tb(q):return np.array(toB(LineString(q)).coords)
WARTB=[_tb(q) for q in WART]
K=1000
ROADS=[ # name, half width, kind, points
 ('I5',15.,'hwy',[(16.4,14.6),(14.6,13.4),(12.2,12.75),(11.0,12.5),(10.5,11.8),(10.75,11.1),(10.62,10.3),(10.2,9.3),(9.1,8.2),(8.0,7.2),(7.3,6.35),(6.6,5.75),(5.6,5.0),(4.78,4.45),(4.4,4.12),(4.17,3.75),(4.03,3.35),(4.1,2.95),(4.34,2.66),(4.72,2.48),(5.1,2.42),(5.8,2.42),(7.4,2.85),(9.4,3.1),(11.5,2.9),(13.5,3.2),(16.4,2.9)]),
 ('I105',13.,'hwy',[(4.36,4.05),(4.1,4.2),(3.7,4.29),(3.2,4.13),(2.75,3.98),(2.3,3.86),(1.93,3.62),(1.77,3.2),(1.92,2.87),(2.1,2.70)]),
 ('US30',11.,'us',[tuple(WART[2][-1]/1000),(5.1,3.42),(5.5,3.62),(5.95,4.1),(6.5,4.5),(7.3,4.72),(8.0,5.1),(8.75,5.5),(9.8,5.45),(11,6.1),(12.0,7.4),(12.35,8.6),tuple(WARTB[1][-1]/1000)]),
 ('SR9',5.5,'two',[(7.48,6.42),(7.9,7.7),(8.3,8.9),(8.9,9.9),(9.5,10.7),tuple(WARTB[7][-1]/1000)]),
 ('SR14',5.5,'two',[(9.8,5.45),(10.6,4.7),(11.8,4.4),(13.2,4.9),(14.6,4.6),(16.4,5.2)]),
 ('Timber',4.2,'dirt',[(4.45,4.62),(4.1,4.95),(3.72,5.1),(3.45,5.36),(3.72,5.62),(3.5,5.86),(3.1,5.8),(2.86,6.05),(3.08,6.3),(2.9,6.52),(2.62,6.45),(2.38,6.62),(2.5,6.85),(2.3,7.05)]),
 ('Mill',5.5,'two',[(4.75,4.45),(4.45,4.62),(4.2,4.7),(3.85,4.62),(3.5,4.45)]),
 ('Quarry',5.5,'two',[(6.45,5.62),(6.25,6.1),(6.32,6.6),(6.0,6.9),(5.95,7.2),(5.83,7.42),(5.62,7.38),(5.5,7.5)]),
 ('Town',5.5,'two',[(6.45,5.62),(6.55,5.35),(6.9,5.15),(7.5,5.2),(8.3,5.35),(8.75,5.5),(9.1,6.4),(9.35,7.0),(9.5,7.5),(9.75,8.3),(10.0,9.0),(10.2,9.3)]),
 ('South',5.5,'two',[(6.55,5.35),(6.5,4.6),(6.7,3.7),(6.4,2.9),(5.8,2.35)]),
]
RIVER=cr([(15.8*K,16.6*K),(14.5*K,14.2*K),(14.0*K,12.0*K),(13.4*K,9.5*K),(11.6*K,8.9*K),(10.4*K,8.35*K),(9.75*K,7.6*K),(9.9*K,6.8*K),(9.0*K,5.95*K),(8.2*K,4.75*K),(7.2*K,4.3*K),(6.1*K,3.75*K),(5.35*K,3.1*K),(5.0*K,2.3*K),(5.0*K,1.2*K)],20)
_z=raw(*RIVER.T);_z=gaussian_filter1d(_z,20)-5;RZ=np.maximum(np.minimum.accumulate(_z),.02);RZ=gaussian_filter1d(RZ,8);RZ=np.where(coast(*RIVER.T)<300,0.02,RZ)
RW=np.interp(np.arange(len(RIVER)),[0,len(RIVER)*.5,len(RIVER)-1],[22,38,75]);RT=cKDTree(RIVER)
RD={}
for n,w,k,p in ROADS:
    q=cr(np.array(p)*K,8);z=raw(*q.T);z=np.where(coast(*q.T)<150,np.maximum(z,9),z)
    if n=='Timber':z=gaussian_filter1d(z,7,mode='nearest')
    elif n=='Quarry':z=gaussian_filter1d(z,9,mode='nearest')
    else:z=gaussian_filter1d(z,28 if k in('hwy','us') else 16,mode='nearest')
    if k=='hwy':u=np.maximum(cityA(*q.T,200),cityB(*q.T,200));z=gaussian_filter1d(z,12)+8.6*gaussian_filter1d((u>.5).astype(float),12)*(RT.query(q)[0]>30)
    g={'dirt':.11,'hwy':.045}.get(k,.075)*8
    for i in range(1,len(z)):z[i]=min(z[i],z[i-1]+g)
    for i in range(len(z)-2,-1,-1):z[i]=min(z[i],z[i+1]+g)
    dr,ir=RT.query(q);br=np.where(dr<RW[ir]+60,RZ[ir]+8.5,-99);z=np.maximum(z,br);z=gaussian_filter1d(z,5,mode='nearest');q,ix=np.unique(q,axis=0,return_index=True) if False else (q,None)
    RD[n]=[q,z,w,k]
def _x(a,b):
    g=LineString(a).intersection(LineString(b));g=list(g.geoms) if hasattr(g,'geoms') else [g];return [np.array(p.coords[0]) for p in g if p.geom_type=='Point']
def _at(q,c):
    i=int(np.argmin(np.hypot(*(q-c).T)));i=min(max(i,1),len(q)-2);u=q[i+1]-q[i-1];return i,u/np.linalg.norm(u)
def _go(q,i,dist):   # walk along a road by a signed distance
    st=1 if dist>0 else -1;d=0
    while 0<i+st<len(q) and d<abs(dist):d+=np.hypot(*(q[i+st]-q[i]));i+=st
    return i
IX=[];_nr=0
def ramp(P,z0,z1,w=4.0,lift=0,rev=False):
    global _nr
    q=crs(np.array(P)/1000,8);t=np.linspace(0,1,len(q));z=z0+(z1-z0)*ss(.08,.92,t)+lift*np.sin(np.pi*t);RD[f'R{_nr}']=[q[::-1].copy(),z[::-1].copy(),w,'ramp'] if rev else [q,z,w,'ramp'];_nr+=1  # stored in driving direction
def interchange(fn,q2,z2,w2,c,kind,S=280.):
    qf,zf,wf,_=RD[fn];i,u=_at(qf,c);j,v=_at(q2,c);T=48+w2 if kind=='diamond' else 190
    nu=np.array([-u[1],u[0]]);v=v if v@nu>0 else -v;sgn=1 if (q2[min(j+3,len(q2)-1)]-q2[max(j-3,0)])@nu>0 else -1
    for a in(-1,1):
        for b in(-1,1):
            i0=_go(qf,i,a*S);j1=_go(q2,j,b*sgn*T);zz=z2 if np.isscalar(z2) else z2[j1]
            if abs(np.hypot(*(qf[i0]-c)))<S*.6 or np.hypot(*(q2[j1]-c))<T*.6:continue
            t=qf[min(i0+1,len(qf)-1)]-qf[max(i0-1,0)];t/=np.linalg.norm(t);n=np.array([-t[1],t[0]])*b;p0=qf[i0]+n*(wf-2.5);p1=q2[j1]
            if kind=='diamond':ramp([p0,p0-t*a*S*.30+n*9,p1+u*a*58,p1+u*a*w2*.5],zf[i0],zz,rev=a*b<0)
            else:
                ramp([p0,p0-t*a*S*.3+n*14,c+(u*a+v*b)*118,p1+u*a*(w2+10)+v*b*-55,p1+u*a*(w2-2)],zf[i0],zz,rev=a*b<0)
                R=52.;O=c+u*a*(R+w2-1)+v*b*(R+wf-1);A=[O+R*(np.cos(h)*(-v*b)+np.sin(h)*(u*a)) for h in np.linspace(0,1.5*np.pi,14)];ia=_go(qf,i,a*(R+w2));jb=_go(q2,j,b*sgn*(R+wf));ramp(A,zf[ia],z2 if np.isscalar(z2) else z2[jb],3.8,rev=a*b>0)
    IX.append((c,kind))
# interstates pass over whatever they cross
for f in('I5','I105'):
    qf,zf,wf,_=RD[f]
    for n in list(RD):
        if RD[n][3] in('hwy','ramp'):continue
        for c in _x(qf,RD[n][0]):
            i,u=_at(qf,c);j,_v=_at(RD[n][0],c);need=RD[n][1][j]+7.2-zf[i]
            if need>0:zf+=need*np.exp(-(np.cumsum(np.r_[0,np.hypot(*np.diff(qf,axis=0).T)])-np.cumsum(np.r_[0,np.hypot(*np.diff(qf,axis=0).T)])[i])**2/(2*150.**2))
_done=[]
def _far(c,d):return all(np.hypot(*(c-e))>d for e in _done)
_qt=np.vstack([RD['Quarry'][0][::-1],RD['Town'][0][1:]]);_zt=np.r_[RD['Quarry'][1][::-1],RD['Town'][1][1:]]
_c=RD['Town'][0][0];interchange('I5',_qt,_zt,5.5,_c,'clover');_done.append(_c);PINE=_c
for n in('Town','South','Mill','SR9'):
    q2,z2,w2,_=RD[n]
    for c in list(_x(RD['I5'][0],q2))+[q2[0],q2[-1]]:
        if cKDTree(RD['I5'][0]).query(c)[0]<25 and _far(c,700):interchange('I5',q2,z2,w2,c,'diamond');_done.append(c)
for f in('I5','I105'):
    for L,zc in((WART,HZ+.25),(WARTB,FZ+.25)):
        for a in L:
            for c in _x(RD[f][0],a):
                if _far(c,560) and np.hypot(*(c-RD['I105'][0][0]))>420:interchange(f,a,zc,9.8,c,'diamond',230.);_done.append(c)
# I-105 meets I-5: two sweeping connectors and a flyover
_q,_z=RD['I105'][:2];_i,_u=_at(RD['I5'][0],_q[0]);_e=_q[6];_t=(_q[0]-_q[12]);_t/=np.linalg.norm(_t)
for a,sd,l in((1,1,0),(-1,1,0),(1,-1,8)):
    k=_go(RD['I5'][0],_i,a*330);p=RD['I5'][0][k];n=np.array([-_u[1],_u[0]]);n=n if n@(_e-RD['I5'][0][_i])>0 else -n;ramp([_e+n*0,_e+_t*70,(p+_q[0])/2+n*sd*46,p+n*sd*13],_z[6],RD['I5'][1][k],5.2,l)
_q=RD['I105'][0];_done.append(_q[0])
RD['I105'][0]=_q[5:];RD['I105'][1]=RD['I105'][1][5:]
ELEV={}
_A=[];_B=[]
for n,(q,z,w,k) in RD.items():
    g=raw(*q.T);ur=np.maximum(cityA(*q.T,60),cityB(*q.T,60))>.5;near=np.zeros(len(q),bool)
    if k in('hwy','ramp'):
        for n2,(q2,z2,w2,k2) in RD.items():
            if k2 in('two','us','dirt'):d,i2=cKDTree(q2).query(q);near|=(d<w2+30)&(z-z2[i2]>4)
    ELEV[n]=(ur&(z-g>2.4)&(k in('hwy','ramp')))|near;m=~ELEV[n];_A.append(q[m]);_B.append(np.c_[z[m],np.full(m.sum(),w)])
RQ=np.vstack(_A);RI=np.vstack(_B);RK=cKDTree(RQ)
def H(x,y,res=16,roads=True):
    sh=np.shape(x);x=np.ravel(np.asarray(x,float));y=np.ravel(np.asarray(y,float));h=raw(x,y);p=np.c_[x,y];mg=max(3,res*1.5)
    if roads:
        d,i=RK.query(p,distance_upper_bound=320);ok=d<319;j=np.where(ok,i,0);z=RI[j,0];w=RI[j,1]+mg;b=w+14+np.abs(h-z)*1.25;k=np.where(ok,1-ss(0,1,(d-w)/np.maximum(b-w,1)),0);h=h*(1-k)+(z-(.6 if res<3 else .12 if res<6 else .5))*k
    d,i=RT.query(p,distance_upper_bound=400);ok=d<399;j=np.where(ok,i,0);w=RW[j];k=np.where(ok,1-ss(w-4,w+45+res*2,d),0);h=np.where(h>RZ[j]-5,h*(1-k)+(RZ[j]-5)*k,h)
    return h.reshape(sh)
