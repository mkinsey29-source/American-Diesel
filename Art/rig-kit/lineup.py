"""Six trucks, one parts kit."""
from shot import *;import yard as YD
from rigs import shift
start();N=os.environ.get('N','custom,kenway,black,blue,white,day').split(',')
for i,n in enumerate(N):
    LN.build(n);c=lib.COL;bpy.context.view_layer.update();M_=Matrix.Translation((-1.1*abs(i-1.5),4.3*i-10.4,0))@Matrix.Rotation(R(0),4,'Z')
    for o in c.objects:o.matrix_world=M_@o.matrix_world
print('BUILT lineup',tris(),flush=True);S=YD.setup()
render('lineup',{'a':((18.5,1.2,4.6),(-3.0,.75,1.2),30)},sun=S+float(os.environ.get('DS',0)),pc=int(os.environ.get('PC',75)),sp=int(os.environ.get('SP',16)))
