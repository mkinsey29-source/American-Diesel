"""Street plan: hand-drawn main roads, then blocks split along their own long axis so each district gets its own angle."""
import numpy as np,shapely,random
from shapely.geometry import Polygon,LineString,Point,MultiPolygon
from shapely.ops import unary_union
from shapely import affinity
from terra import *
def wpoly(p):return Polygon(warp(np.array(p.segmentize(18).exterior.coords))).buffer(0)
def parts(g):return [p for p in (g.geoms if hasattr(g,'geoms') else [g]) if p.geom_type=='Polygon' and p.area>1]
def obb(p):
    r=np.array(p.minimum_rotated_rectangle.exterior.coords)[:4];a,b=r[1]-r[0],r[2]-r[1];la,lb=np.linalg.norm(a),np.linalg.norm(b)
    if la<lb:a,b,la,lb=b,-a,lb,la
    return r.mean(0),a/la,la,lb
STR=[]
def split(p,zone,rg,d=0):
    """cut across the long axis, leaving a street, until blocks reach the district's size"""
    c,u,L,W=obb(p);z=zone(c)
    A,mx,gap={'cbd':(11500,135,13),'mid':(11000,135,11.5),'ind':(62000,360,14),'sub':(16500,230,9)}[z]
    if d>9 or (p.area<A*1.25 and L<mx*1.35) or p.area<A*.62 or L<60:return [(p,z)]
    if z=='sub' and W>105:v=np.array([-u[1],u[0]]);cut,al,S=v,u,W   # long thin rows for back-to-back houses
    else:cut,al,S=u,np.array([-u[1],u[0]]),L
    m=c+cut*S*rg.uniform(-.09,.09);an=rg.normal(0,.05 if z in('sub','ind') else .015);al=np.array([al[0]*np.cos(an)-al[1]*np.sin(an),al[0]*np.sin(an)+al[1]*np.cos(an)])
    ln=LineString([m-al*4000,m+al*4000]);STR.append((ln.intersection(p),z,gap));q=parts(p.difference(ln.buffer(gap/2)));o=[]
    for k in q:o+=split(k,zone,rg,d+1) if k.area>900 else []
    return o
def zone(coastal):
    def f(c):
        x,y=c;d=np.hypot((x-CEN[0])*.95,y-CEN[1])+(float(fbm(np.array([x]),np.array([y]),350,3)[0])-.45)*500
        if d<400:return 'cbd'
        if d<820 or abs(x-3300)<170 and y<4000:return 'mid'
        if x<2830+(y-3000)*.12 and y<3640 and x>1700:return 'ind'
        if not coastal and y<2620:return 'ind' if x<2900 else 'mid'
        if 3700<x<4130 and 3300<y<4000:return 'ind'
        return 'sub'
    return f
def frame(p):return affinity.affine_transform
def port_poly():
    a,b=np.array(QA),np.array(QB);u=(b-a)/np.linalg.norm(b-a);n=np.array([-u[1],u[0]]);return Polygon([a-u*6,b+u*2,b+u*2+n*250,b-u*40+n*500,a-u*6+n*470])
def plan(coastal,urb,inv=None):
    """returns blocks [(polygon,zone)], main road centrelines, paved polygon - all in Harbor City coordinates"""
    rg=np.random.default_rng(11 if coastal else 23);art=[crs(a,12) for a in ART]
    land=urb.intersection(LAND.buffer(-16)) if coastal else urb
    U0=land
    if coastal:U0=U0.difference(port_poly().buffer(10))
    lines=unary_union([LineString(a).buffer(12.5) for a in art]);STR.clear();cells=parts(U0.difference(lines));Z=zone(coastal);bl=[]
    for c in cells:bl+=split(c,Z,rg)
    keepout=[]
    for n,(q,z,w,k) in RD.items():
        g=LineString(q).buffer(w+{'hwy':12,'ramp':7}.get(k,9),cap_style='flat');keepout.append(g if inv is None else inv(g))
    rv=LineString(RIVER).buffer(120);keepout.append(rv if inv is None else inv(rv));ko=unary_union(keepout);out=[]
    pl=port_poly().buffer(10) if coastal else None;ll=LAND.buffer(-16)
    for p,z in bl:
        q=wpoly(p).difference(ko)
        if coastal:q=q.intersection(ll).difference(pl)
        for k in parts(q):
            k=k.buffer(-3).buffer(3)      # rounded corners
            for k in parts(k):
                e=U0.exterior.distance(k.centroid) if hasattr(U0,'exterior') else 999;sh=SH.distance(k.centroid) if coastal else 9e9;n=float(fbm(np.array([k.centroid.x]),np.array([k.centroid.y]),260,3)[0])
                if z=='sub' and sh>260 and e<330 and rg.random()<(1-e/330)*.75+(n<.4)*.35:continue   # frayed edge
                if k.area>1200:out.append((k,z))
    ar=[]
    for a in art:
        a=warp(a);l=LineString(a).intersection(unary_union([b.buffer(60) for b,_ in out]))
        for g in(l.geoms if hasattr(l,'geoms') else [l]):
            if g.geom_type=='LineString' and g.length>60:ar.append(np.array(g.segmentize(12).coords))
    pav=unary_union([b.buffer(7,join_style='mitre') for b,_ in out]+[LineString(a).buffer(10.2,cap_style='flat') for a in ar])
    if coastal:pav=pav.intersection(LAND.buffer(-3))
    BU=unary_union([b.buffer(.5) for b,_ in out]);near=unary_union([b.buffer(12) for b,_ in out]);st=[]
    for l,z,g in STR:
        for h in(l.geoms if hasattr(l,'geoms') else [l]):
            if h.length<30:continue
            h=LineString(warp(np.array(h.segmentize(14).coords))).difference(BU).difference(ko).intersection(near)
            for e in(h.geoms if hasattr(h,'geoms') else [h]):
                if e.geom_type=='LineString' and e.length>35:st.append((np.array(e.segmentize(14).coords),z,g))
    return out,ar,st,pav.buffer(3).buffer(-3)
SH=LineString(SHORE)
if __name__=='__main__':
    import time;t=time.time();from PIL import Image,ImageDraw
    o=Image.new('RGB',(2000,1000))
    for i,(co,u,inv) in enumerate(((True,URB,None),(False,affinity.rotate(affinity.translate(URBB,CA[0]-CB[0],CA[1]-CB[1]),-BROT,origin=CA),lambda g:affinity.rotate(affinity.translate(g,CA[0]-CB[0],CA[1]-CB[1]),-BROT,origin=CA)))):
        b,a,st,pv=plan(co,u,inv);im=Image.new('RGB',(1000,1000),(120,140,80));d=ImageDraw.Draw(im);P=lambda q:[((x-1200)/3.8,1000-(y-1400)/3.8) for x,y in np.array(q)[:,:2]]
        if co:d.rectangle((0,0,1000,1000),fill=(40,80,110));[d.polygon(P(g.exterior.coords),fill=(120,140,80)) for g in parts(LAND)]
        for g in parts(pv):d.polygon(P(g.exterior.coords),fill=(60,60,60))
        for g,z in b:d.polygon(P(g.exterior.coords),fill={'cbd':(230,90,70),'mid':(230,170,90),'ind':(170,170,190),'sub':(130,190,120)}[z])
        if co:d.polygon(P(port_poly().exterior.coords),fill=(200,200,210))
        for n,(q,z,w,k) in RD.items():
            g=LineString(q);g=inv(g) if inv else g;d.line(P(g.coords),fill={'hwy':(255,210,0),'ramp':(255,120,0),'us':(255,255,255)}.get(k,(230,230,230)),width={'hwy':7,'us':5}.get(k,2))
        o.paste(im,(i*1000,0));print(len(b),{z:sum(1 for _,y in b if y==z) for z in('cbd','mid','ind','sub')},round(time.time()-t,1))
    o.save('out/plan.png')
