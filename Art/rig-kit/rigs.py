"""Hook any truck build to any trailer and load."""
from shot import *;import trailers as TR,yard as YD
def shift(col,dx):
    M_=Matrix.Translation((dx,0,0))
    for o in col.objects:o.matrix_world=M_@o.matrix_world
RIGS={'show_reefer':('custom','show'),'stepdeck_tractors':('black','stepdeck'),'lowboy_silo':('blue','lowboy'),'tanker':('kenway','tanker'),'reefer':('white','reefer'),'van':('day','van'),'stepdeck_coils':('day','stepdeck')}
def rig(name):
    t,tr=RIGS[name];TR.tmats(*(['#15366b'] if tr=='lowboy' else []))
    sp={**LN.DEF,**LN.BUILDS[t]};wb=sp['WB'];fx=-wb+.1;fr={'stepdeck':.93,'lowboy':.975,'tanker':.96,'reefer':.924,'van':.924,'show':.95}[tr]
    k=LN.build(t,hooked=fx+fr);lib.setcol('Trailer');T=lib.COL
    if tr=='stepdeck':
        d=TR.stepdeck(0)
        if 'tract' in name:TR.agwheels();[TR.tractor(x,d['z']) for x in(-8.1,-14.0)]
        else:TR.coils(-4.2,d['z'])
    elif tr=='lowboy':d=TR.lowboy(0);TR.silo((d['x0']+d['x1'])/2,d['z'])
    elif tr=='tanker':TR.tanker(0)
    elif tr=='show':TR.van(0,False,show=True)
    else:TR.van(0,tr=='reefer',*(('POLAR LINE','REFRIGERATED  •  COAST TO COAST') if tr=='reefer' else ()))
    bpy.context.view_layer.update();shift(T,k['fw']);return k
VR={'unit':((-3.2,8.4,2.9),(-9.3,.2,2.35),40),'low':((-21.5,7.6,1.9),(-13.5,.3,1.75),34),'hero':((8.8,7.6,1.9),(-4.6,.2,1.75),36),'fq':((11.5,9.5,3.0),(-7.0,0,1.7),36),'side':((-9.5,30,2.6),(-9.6,0,2.0),42),'rq':((-30,8.5,4.4),(-13,0,1.6),45),'load':((-12.5,8.0,3.0),(-15.5,.6,1.7),38),'join':((-8.9,5.6,2.2),(-6.9,.4,1.35),42)}
if __name__=='__main__':
    a=sys.argv[sys.argv.index('--')+1:];t0=time.time();start();rig(a[0]);print('BUILT',a[0],round(time.time()-t0),'s tris',tris(),flush=True);S=YD.setup(a[0]);render(a[0],{k:VR[k] for k in a[1:]},sun=float(os.environ.get('SUN',S)),pc=int(os.environ.get('PC',75)),sp=int(os.environ.get('SP',16)))
