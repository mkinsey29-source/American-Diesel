import numpy as np,json
from scipy.optimize import least_squares
# near-side obs, 'f' suffix = far side. near side sign: p1,p5 right(-1); p2,p3 left(+1); p4: list (L-img=right(-1), R-img=left(+1))
N={'p1':-1,'p2':1,'p3':1,'p4':-1,'p5':-1}
O={
'bRT':dict(p1=(1755,1172),p5=(2093,1172),p3=(1165,993),p2=(286,942),p4=(681,1010),p4f=(1873,1008)),
'bRB':dict(p1=(1757,1342),p5=(2105,1440),p3=(1168,1298),p2=(286,1075),p4=(673,1300),p4f=(1882,1296)),
'bFT':dict(p1=(1822,1180),p5=(2200,1172),p3=(1012,1003),p4=(718,1010),p4f=(1835,1008),p5f=(2366,1063),p1f=(2068,980),p3f=(405,1028)),
'hubF':dict(p1=(1560,1253),p5=(1785,1340),p2=(393,1027),p3=(1428,1130)),
'hubR1':dict(p1=(517,884),p5=(287,1106),p2=(1632,1118),p3=(2345,1000)),
'hubR2':dict(p1=(408,847),p5=(149,1086),p2=(2077,1153),p3=(2423,987)),
'gndF':dict(p1=(1590,1403),p2=(405,1137),p3=(1370,1352)),
'gndR1':dict(p1=(540,985),p2=(1650,1300),p5=(300,1235)),
'gndR2':dict(p1=(420,935),p2=(2095,1363),p5=(150,1200)),
'stT':dict(p1=(963,43),p1f=(1421,142),p2=(748,136),p3=(1823,98),p3f=(1217,330),p4=(946,122),p4f=(1603,122)),
'stG':dict(p1=(990,370),p2=(743,397),p3=(1840,338),p4=(935,365),p4f=(1617,365),p5=(938,275)),
'stB':dict(p1=(1000,898),p2=(742,893),p3=(1915,880),p5=(940,988)),
'dH':dict(p1=(1069,815),p2=(699,806),p3=(1857,777),p5=(1037,866)),
'sW':dict(p1=(806,570),p2=(985,578),p3=(2023,600),p5=(684,606)),
'bwL':dict(p1=(778,353),p2=(1033,338),p3=(2005,416),p5=(653,347)),
'bwT':dict(p1=(870,222),p2=(925,243),p3=(1900,288),p5=(778,165)),
'sD':dict(p1=(823,765),p2=(980,803),p3=(2050,795),p5=(700,865)),
'exT':dict(p1=(678,172),p2=(1187,98),p3=(2047,300),p5=(535,160)),
'exB':dict(p2=(1170,880),p3=(2160,865),p5=(525,965)),
'seamR':dict(p1=(735,418),p2=(1096,400),p5=(597,443)),
'mBase':dict(p1=(1231,747),p2=(574,722),p3=(1660,647),p5=(1270,715)),
'mB':dict(p1=(1158,682),p2=(510,660),p3=(1722,547),p4=(826,590),p4f=(1728,583),p5=(1175,607)),
'mT':dict(p1=(1157,532),p2=(510,533),p3=(1712,380),p4=(827,437),p4f=(1726,433),p5=(1173,393)),
'hM':dict(p1=(1735,720),p1f=(2009,650),p2=(360,681),p3=(1066,460),p3f=(568,652),p4=(816,490),p4f=(1741,488),p5=(2018,541),p5f=(2247,650)),
'hMB':dict(p1=(1775,862),p2=(386,772),p3=(1014,660),p4=(905,662),p4f=(1654,660),p5=(2066,757)),
'shT':dict(p1=(1845,808),p3=(905,600),p5=(2162,683)),
'hlI':dict(p3=(903,850),p4=(917,853),p4f=(1643,850),p1=(1857,1023),p5=(2200,978)),
'hlB':dict(p3=(950,922),p4=(865,935),p4f=(1690,928),p1=(1790,1113),p5=(2140,1083)),
'hlO':dict(p3=(1145,848),p1=(1732,1055),p5=(2050,1000)),
'fIB':dict(p4=(940,980),p4f=(1617,975),p3=(880,975)),
'mk':dict(p3=(1363,795),p1=(1545,972),p2=(381,843),p5=(1745,932)),
'skF':dict(p1=(1350,1235),p2=(473,1093),p3=(1610,1200),p5=(1462,1368)),
'skR':dict(p1=(575,953),p2=(1427,1194),p3=(2312,1058),p5=(362,1178)),
'coB':dict(p1=(1365,947),p3=(1542,862),p5=(1453,985)),
'coT':dict(p1=(1370,693),p3=(1503,568),p5=(1465,615)),
'wsL':dict(p4=(935,560),p4f=(1625,560),p5=(1448,607),p3=(1500,565),p1=(1355,690)),
'wsU':dict(p4=(965,365),p4f=(1590,365),p5=(1318,352),p3=(1545,385),p1=(1270,480)),
'viB':dict(p4=(943,357),p4f=(1612,357),p1=(1283,460),p1f=(1652,455),p5f=(1747,475),p3f=(1003,520)),
'viT':dict(p4=(950,297),p4f=(1600,295),p1=(1228,390),p5=(1258,258),p3=(1600,310)),
'intk':dict(p1=(1407,806),p3=(1476,680),p5=(1525,760),p2=(487,752)),
'badge0':dict(p4=(1277,617),p3=(653,687)),
'grB':dict(p4=(980,958),p4f=(1580,956),p3=(845,967),p3f=(527,985),p1=(1885,1093),p1f=(2030,992),p5=(2235,1095),p5f=(2333,1045)),
'fog':dict(p4=(898,1238),p4f=(1658,1234),p3=(880,1223),p3f=(473,1187)),
'tow':dict(p4=(1009,1045),p4f=(1547,1044),p3=(808,1042),p3f=(515,1050)),
}

for n in list(O):
    for k in list(O[n]):
        if k.startswith('p3'): del O[n][k]
    if len(O[n])<2: del O[n]
names=list(O);cams=['p1','p2','p3','p4','p5']
G={'bRT':(.6,1.2,.95),'bRB':(.6,1.2,.25),'bFT':(.9,1.05,.95),'hubF':(0,1.15,.5),'hubR1':(-6,1.1,.51),'hubR2':(-7.3,1.1,.51),'gndF':(0,1.1,0),'gndR1':(-6,1.2,0),'gndR2':(-7.3,1.2,0),'stT':(-3.2,1.2,4),'stG':(-3.2,1.2,3.1),'stB':(-3.2,1.2,1.1)}
def rot(r):
    t=np.linalg.norm(r)+1e-12;k=r/t;K=np.array([[0,-k[2],k[1]],[k[2],0,-k[0]],[-k[1],k[0],0]]);return np.eye(3)+np.sin(t)*K+(1-np.cos(t))*K@K
def look(C,T):
    z=np.array(T)-C;z=z/np.linalg.norm(z);x=np.cross(z,[0,0,1]);x/=np.linalg.norm(x);y=np.cross(z,x);R=np.array([x,y,z])
    from scipy.spatial.transform import Rotation as Q;return Q.from_matrix(R).as_rotvec()
C0={'p1':((7,-6,2.6),(-1.5,0,1.7)),'p2':((-8,7,1.7),(-3,0,1.7)),'p3':((4.5,4.5,1.1),(-1.5,0,1.8)),'p4':((9,0,1.7),(0,0,1.9)),'p5':((2.5,-7,1.9),(-2,0,1.9))}
x0=[]
for c in cams: C=np.array(C0[c][0],float);x0+=[*C,*look(C,C0[c][1]),np.log(1800.),0.]
for n in names: x0+=list(G.get(n,(-1.5,1.0,1.7)))
x0=np.array(x0);nc=8*len(cams)
obs=[(cams.index(k[:2]),names.index(n),N[k[:2]]*(-1 if k.endswith('f') else 1)*(0 if n.endswith('0') else 1),uv) for n in names for k,uv in O[n].items()]
ci=np.array([o[0] for o in obs]);pi_=np.array([o[1] for o in obs]);sg=np.array([o[2] for o in obs]);uv=np.array([o[3] for o in obs],float)
def proj(cam,X):
    R=rot(cam[3:6]);q=(X-cam[:3])@R.T;z=np.maximum(q[:,2],.3);a=q[:,:2]/z[:,None];r2=(a**2).sum(1)
    return a*(1+cam[7]*r2)[:,None]*np.exp(cam[6])+np.array([1288,724.5])
def res(x,full=False):
    cs=x[:nc].reshape(-1,8);P=x[nc:].reshape(-1,3);X=P[pi_].copy();X[:,1]*=sg;e=np.zeros_like(uv)
    for i in range(len(cams)):
        m=ci==i;e[m]=proj(cs[i],X[m])-uv[m]
    if full:return e
    I=names.index;pr=[(P[I('hubF'),0])*3e3,(P[I('hubR1'),0]-P[I('hubR2'),0]-1.32)*1e3,(P[I('hubR1'),2]-.505)*1e3,(P[I('hubR2'),2]-.505)*1e3,(P[I('hubF'),2]-.505)*1e3]+[P[I(g),2]*1e3 for g in('gndF','gndR1','gndR2')]+[(P[I('gndR1'),1]-P[I('gndR2'),1])*1e3,(P[I('hubR1'),1]-P[I('hubR2'),1])*1e3]+[(P[I(n),1]-v)*w for n,v,w in(('hubF',1.19,1500),('gndF',1.19,1500),('gndR1',1.215,2000),('hubR1',1.13,800),('bRT',1.245,2000),('bRB',1.245,2000),('skF',1.24,600),('skR',1.24,600))]+[(P[I('stT'),1]-P[I('stG'),1])*400,(P[I('mT'),0]-P[I('mB'),0])*300,(P[I('mT'),1]-P[I('mB'),1])*300,(P[I('stG'),0]-P[I('stB'),0])*400,(P[I('stT'),0]-P[I('stG'),0]+.06)*300,(P[I('skF'),2]-P[I('skR'),2])*400]
    return np.concatenate([e.ravel(),pr,cs[:,7]*150,(cs[:,6]-np.log(1900))*4])
from scipy.sparse import lil_matrix
r=least_squares(res,x0,loss='soft_l1',f_scale=40,max_nfev=60,x_scale='jac');r=least_squares(res,r.x,loss='soft_l1',f_scale=6,max_nfev=80,x_scale='jac')
e=np.linalg.norm(res(r.x,True),axis=1);print('median px',np.median(e),'mean',e.mean())
cs=r.x[:nc].reshape(-1,8);P=r.x[nc:].reshape(-1,3)
for i,c in enumerate(cams):print(c,cs[i,:3].round(2),'f',np.exp(cs[i,6]).round(),'k',cs[i,7].round(3),'med',np.median(e[ci==i]).round(1))
for i,n in enumerate(names):print(n,P[i].round(3),{list(O[n])[j]:round(float(v)) for j,v in enumerate(e[pi_==i])})
json.dump({'cams':{c:cs[i].tolist() for i,c in enumerate(cams)},'pts':{n:P[i].tolist() for i,n in enumerate(names)}},open('red/ba3.json','w'))
