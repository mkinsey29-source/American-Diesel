from lib import *
from PIL import Image,ImageDraw
def maketex():
    # perforated grille with raised diamond outline
    S=1024;im=Image.new('L',(S,S),215);d=ImageDraw.Draw(im);st=16
    for j in range(S//st+1):
        for i in range(S//st+1):
            x=i*st+(st//2 if j%2 else 0);y=j*st;d.ellipse((x-5,y-5,x+5,y+5),fill=12)
    im.save(TEX+'/grille.png')
    # tread plate
    im=Image.new('L',(256,256),90);d=ImageDraw.Draw(im)
    for j in range(4):
        for i in range(4):
            x,y=i*64+32,j*64+32
            d.line((x-20,y-20,x+20,y+20) if (i+j)%2 else (x-20,y+20,x+20,y-20),fill=220,width=9)
    im.save(TEX+'/tread.png')
def tire(n,x,y,m,w=.285,r=.515,side=1,tread='rib',steer=0):
    """y = centre of tyre"""
    h=w/2;o=[]
    ri=.295
    prof=[(ri,-h*.78),(ri+.02,-h*.92),(ri+.075,-h),(r-.085,-h*.99),(r-.035,-h*.93),(r-.012,-h*.84)]
    if tread=='rib':
        for c in(-.55,-.19,.19,.55): prof+=[(r,(c-.05)*h),(r-.014,(c-.035)*h),(r-.014,(c+.035)*h),(r,(c+.05)*h)]
    else:
        for c in(-.38,0,.38): prof+=[(r,(c-.06)*h),(r-.018,(c-.045)*h),(r-.018,(c+.045)*h),(r,(c+.06)*h)]
    prof+=[(r-.012,h*.84),(r-.035,h*.93),(r-.085,h*.99),(ri+.075,h),(ri+.02,h*.92),(ri,h*.78)]
    o.append(lathe(n,prof,(x,y,.51),(0,1,0),m['rubber'],72,28))
    if tread!='rib':
        vs=[];fs=[]
        for i in range(60):
            for s in(-1,1):
                a=2*math.pi*(i+(.5 if s>0 else 0))/60;c=[]
                for da,yy,rr_ in((-.03,.45,.001),(.03,.45,.001),(.03,.9,-.02),(-.03,.9,-.02),(-.03,.45,-.02),(.03,.45,-.02),(.03,.9,-.05),(-.03,.9,-.05)):
                    q=r+.004+rr_;aa=a+da;vs.append((x+q*math.cos(aa),y+s*h*yy,.51+q*math.sin(aa)));c.append(len(vs)-1)
                fs+=[(c[0],c[1],c[2],c[3]),(c[0],c[1],c[5],c[4]),(c[2],c[3],c[7],c[6]),(c[1],c[2],c[6],c[5]),(c[0],c[3],c[7],c[4])]
        o.append(obj(n+'lug',vs,fs,m['rubber'],False))
    return o
