"""Terrain, roads and river for the 16x16 km region. x east, y north, metres. Sector (sx,sz) = x sx..sx+1 km, y sz..sz+1 km."""
import numpy as np
from scipy.spatial import cKDTree
from scipy.ndimage import gaussian_filter1d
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
def cityA(x,y,f=500):return rect(x,y,1980,2190,4700,4650,f)
def cityB(x,y,f=600):return rect(x,y,10700,9700,13500,12500,f)
def D(x,y):return (y-.95*x+420)/1.38
def coast(x,y):
    n=(fbm(x,y,1500,4)-.47);yc=2203+n*1500*(1-rect(x,y,1950,1500,4300,2600,500));xc=1350+n*1700
    return np.minimum(y-yc,x-xc)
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
    s=coast(x,y);k=ss(0,420,s);k=np.maximum(k,rect(x,y,1980,2195,4700,4700,60)*(s>0));h=np.where(s>0,(1.2+h*0)*(1-k)+h*k,np.maximum(-30,s*.12-.5));return h
def cr(P,step=10):
    P=np.array(P,float);P=np.vstack([2*P[0]-P[1],P,2*P[-1]-P[-2]]);o=[]
    for i in range(1,len(P)-2):
        a,b,c,d=P[i-1:i+3];n=max(2,int(np.linalg.norm(c-b)/step));t=np.linspace(0,1,n,endpoint=False)[:,None]
        o.append(.5*((2*b)+(-a+c)*t+(2*a-5*b+4*c-d)*t*t+(-a+3*b-3*c+d)*t**3))
    o.append(P[-2:-1]);return np.vstack(o)
K=1000
ROADS=[ # name, half width, kind, points
 ('I5',15.,'hwy',[(16.4,14.6),(14.6,13.4),(12.2,12.75),(11.0,12.5),(10.62,11.7),(10.6,10.4),(10.2,9.3),(9.1,8.2),(8.0,7.2),(7.3,6.35),(6.6,5.75),(5.6,5.0),(4.75,4.45),(4.2,4.05),(4.09,3.6),(4.08,2.9),(4.2,2.45),(4.75,2.28),(5.8,2.42),(7.4,2.85),(9.4,3.1),(11.5,2.9),(13.5,3.2),(16.4,2.9)]),
 ('Timber',4.2,'dirt',[(4.45,4.62),(4.1,4.95),(3.72,5.1),(3.45,5.36),(3.72,5.62),(3.5,5.86),(3.1,5.8),(2.86,6.05),(3.08,6.3),(2.9,6.52),(2.62,6.45),(2.38,6.62),(2.5,6.85),(2.3,7.05)]),
 ('Mill',5.5,'two',[(4.75,4.45),(4.45,4.62),(4.2,4.7),(3.9,4.55),(3.5,4.4),(3.5,4.0)]),
 ('Quarry',5.5,'two',[(6.45,5.62),(6.25,6.1),(6.32,6.6),(6.0,6.9),(5.95,7.2),(5.83,7.42),(5.62,7.38),(5.5,7.5)]),
 ('Town',5.5,'two',[(6.45,5.62),(6.55,5.35),(6.9,5.15),(7.5,5.2),(8.3,5.45),(8.75,5.7),(9.1,6.4),(9.35,7.0),(9.5,7.5),(9.75,8.3),(10.0,9.0),(10.2,9.3)]),
 ('South',5.5,'two',[(6.55,5.35),(6.5,4.6),(6.7,3.7),(6.4,2.9),(5.8,2.35)]),
 ('East',5.5,'two',[(8.75,5.7),(9.8,5.5),(11,6.1),(12.2,7.6),(12.4,9.0),(12.25,10.0)]),
]
RIVER=cr([(15.8*K,16.6*K),(14.5*K,14.2*K),(14.0*K,12.0*K),(13.4*K,9.5*K),(11.6*K,8.9*K),(10.4*K,8.35*K),(9.75*K,7.6*K),(9.9*K,6.8*K),(9.0*K,5.95*K),(8.2*K,4.75*K),(7.2*K,4.3*K),(6.1*K,3.75*K),(5.35*K,3.1*K),(5.0*K,2.3*K),(5.0*K,1.2*K)],20)
_z=raw(*RIVER.T);_z=gaussian_filter1d(_z,20)-5;RZ=np.maximum(np.minimum.accumulate(_z),.02);RZ=gaussian_filter1d(RZ,8);RZ=np.where(coast(*RIVER.T)<300,0.02,RZ)
RW=np.interp(np.arange(len(RIVER)),[0,len(RIVER)*.5,len(RIVER)-1],[22,38,75]);RT=cKDTree(RIVER)
RD={}
for n,w,k,p in ROADS:
    q=cr(np.array(p)*K,8);z=raw(*q.T);z=np.where(coast(*q.T)<150,np.maximum(z,9),z)
    if n=='Timber':z=gaussian_filter1d(z,7,mode='nearest')
    elif n=='Quarry':z=gaussian_filter1d(z,9,mode='nearest')
    else:z=gaussian_filter1d(z,28 if n=='I5' else 16,mode='nearest')
    if n=='I5':z=np.where((q[:,0]<4500)&(q[:,1]<4300),HZ,z);z=gaussian_filter1d(z,12)+9*gaussian_filter1d(((q[:,0]<4400)&(q[:,1]<3990)&(q[:,1]>2300)).astype(float),14)
    g={'dirt':.11,'hwy':.045}.get(k,.075)*8
    for i in range(1,len(z)):z[i]=min(z[i],z[i-1]+g)
    for i in range(len(z)-2,-1,-1):z[i]=min(z[i],z[i+1]+g)
    dr,ir=RT.query(q);br=np.where(dr<RW[ir]+60,RZ[ir]+8.5,-99);z=np.maximum(z,br);z=gaussian_filter1d(z,5,mode='nearest')
    RD[n]=(q,z,w,k)
VIA=lambda q:(q[:,0]<4420)&(q[:,1]<4000)&(q[:,1]>2290)
_A=[];_B=[]
for n,(q,z,w,k) in RD.items():
    m=~VIA(q) if n=='I5' else np.ones(len(q),bool);_A.append(q[m]);_B.append(np.c_[z[m],np.full(m.sum(),w)])
RQ=np.vstack(_A);RI=np.vstack(_B);RK=cKDTree(RQ)
def H(x,y,res=16,roads=True):
    sh=np.shape(x);x=np.ravel(np.asarray(x,float));y=np.ravel(np.asarray(y,float));h=raw(x,y);p=np.c_[x,y];mg=max(3,res*1.5)
    if roads:
        d,i=RK.query(p,distance_upper_bound=320);ok=d<319;j=np.where(ok,i,0);z=RI[j,0];w=RI[j,1]+mg;b=w+14+np.abs(h-z)*1.25;k=np.where(ok,1-ss(0,1,(d-w)/np.maximum(b-w,1)),0);h=h*(1-k)+(z-(.6 if res<3 else .12 if res<6 else .5))*k
    d,i=RT.query(p,distance_upper_bound=400);ok=d<399;j=np.where(ok,i,0);w=RW[j];k=np.where(ok,1-ss(w-4,w+45+res*2,d),0);h=np.where(h>RZ[j]-5,h*(1-k)+(RZ[j]-5)*k,h)
    return h.reshape(sh)
