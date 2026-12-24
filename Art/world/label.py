import json
from PIL import Image,ImageDraw,ImageFont
import glob
im=Image.open('out/final_region.png').convert('RGB').resize((1920,1080),Image.LANCZOS);W,H=im.size;S=2;ov=Image.new('RGBA',(W*S,H*S),(0,0,0,0));d=ImageDraw.Draw(ov);J=json.load(open('out/labels.json'))
P=lambda p:(p[0]*W*S,(1-p[1])*H*S)
f=lambda s:ImageFont.truetype((glob.glob('/usr/share/fonts/**/DejaVuSans-Bold.ttf',recursive=True)+glob.glob('/usr/share/fonts/**/*Bold.ttf',recursive=True))[0],s)
ST={'I5':((255,190,30),8),'I105':((255,190,30),7),'US30':((255,255,255),6),'Timber':((190,140,90),3)}
for n,L in J['roads'].items():
    pts=[P(p) for p in L if p[2]>0];c,wd=ST.get(n,((225,225,215),3));d.line(pts,fill=(15,18,20,190),width=wd+5,joint='curve');d.line(pts,fill=(*c,255),width=wd,joint='curve')
def shield(n,frac,kind,t):
    L=J['roads'][n];x,y=P(L[int(len(L)*frac)]);r=30
    if kind=='i':
        d.polygon([(x-r,y-r),(x+r,y-r),(x+r,y+6),(x,y+r+10),(x-r,y+6)],fill=(255,255,255,255));e=r-4;d.polygon([(x-e,y-e),(x+e,y-e),(x+e,y+5),(x,y+e+7),(x-e,y+5)],fill=(24,66,150,255));d.rectangle((x-e,y-e,x+e,y-e+12),fill=(196,24,36,255));d.text((x,y+3),t,font=f(30 if len(t)<3 else 22),fill=(255,255,255,255),anchor='mm')
    else:
        d.rounded_rectangle((x-r,y-r+4,x+r,y+r-4),10 if kind=='u' else 26,fill=(255,255,255,255),outline=(15,15,15,255),width=4);d.text((x,y),t,font=f(28),fill=(10,10,10,255),anchor='mm')
for s in(('I5',.3,'i','5'),('I5',.72,'i','5'),('I5',.94,'i','5'),('I105',.45,'i','105'),('US30',.42,'u','30'),('US30',.8,'u','30'),('SR9',.5,'s','9'),('SR14',.6,'s','14')):shield(*s)
d.rounded_rectangle((40,H*S-300,560,H*S-40),14,fill=(18,22,26,225))
for i,(t,c,wd) in enumerate((('Interstate',(255,190,30),12),('US highway',(255,255,255),9),('State route',(225,225,215),5),('Logging road',(190,140,90),5))):
    y=H*S-262+i*60;d.line((70,y,170,y),fill=(*c,255),width=wd);d.text((200,y),t,font=f(34),fill=(255,255,255,255),anchor='lm')
OFF={'Harbor City':(-250,70),'Cascade Falls':(-250,-70),'Cascade Sawmill':(-10,-95),'Timber Ridge':(-300,-70),'Redrock Quarry':(-330,-90),'Pinecrest':(250,40),'Weigh station':(-300,-60),'River Valley Farms':(330,60),'Cedar Creek':(300,10)}
for n,p in J['pts'].items():
    x,y=P(p);big=n in('Harbor City','Cascade Falls');ft=f(54 if big else 38);dx,dy=OFF[n];tx,ty=x+dx*S*.8,y+dy*S*.8;b=d.textbbox((tx,ty),n,font=ft,anchor='mm');q=14
    d.line([(x,y),(tx,ty)],fill=(255,255,255,230),width=4);d.ellipse((x-11,y-11,x+11,y+11),fill=(196,18,31,255),outline=(255,255,255,255),width=4);d.rounded_rectangle((b[0]-q,b[1]-q,b[2]+q,b[3]+q),10,fill=(18,22,26,235));d.text((tx,ty),n,font=ft,fill=(255,255,255,255),anchor='mm')
im.paste(ov.resize((W,H),Image.LANCZOS),(0,0),ov.resize((W,H),Image.LANCZOS));im.save('out/final_region_map.png')
