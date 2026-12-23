import json
from PIL import Image,ImageDraw,ImageFont
import glob
im=Image.open('out/final_region.png').convert('RGB').resize((1920,1080),Image.LANCZOS);W,H=im.size;S=2;ov=Image.new('RGBA',(W*S,H*S),(0,0,0,0));d=ImageDraw.Draw(ov);J=json.load(open('out/labels.json'))
P=lambda p:(p[0]*W*S,(1-p[1])*H*S)
for n,L in J['roads'].items():
    pts=[P(p) for p in L if p[2]>0];hw=n=='I5'
    d.line(pts,fill=(20,20,20,170),width=11 if hw else 7,joint='curve');d.line(pts,fill=(255,196,40,255) if hw else (255,255,255,235),width=6 if hw else 3,joint='curve')
f=lambda s:ImageFont.truetype((glob.glob('/usr/share/fonts/**/DejaVuSans-Bold.ttf',recursive=True)+glob.glob('/usr/share/fonts/**/*Bold.ttf',recursive=True))[0],s)
OFF={'Harbor City':(-250,70),'Cascade Falls':(-250,-70),'Cascade Sawmill':(-330,-60),'Timber Ridge':(-300,-70),'Redrock Quarry':(-330,-90),'Pinecrest':(250,40),'Weigh station':(-300,-60),'River Valley Farms':(330,60),'Cedar Creek':(300,10)}
for n,p in J['pts'].items():
    x,y=P(p);big=n in('Harbor City','Cascade Falls');ft=f(54 if big else 38);dx,dy=OFF[n];tx,ty=x+dx*S*.8,y+dy*S*.8;b=d.textbbox((tx,ty),n,font=ft,anchor='mm');q=14
    d.line([(x,y),(tx,ty)],fill=(255,255,255,230),width=4);d.ellipse((x-11,y-11,x+11,y+11),fill=(196,18,31,255),outline=(255,255,255,255),width=4);d.rounded_rectangle((b[0]-q,b[1]-q,b[2]+q,b[3]+q),10,fill=(18,22,26,235));d.text((tx,ty),n,font=ft,fill=(255,255,255,255),anchor='mm')
im.paste(ov.resize((W,H),Image.LANCZOS),(0,0),ov.resize((W,H),Image.LANCZOS));im.save('out/final_region_map.png')
