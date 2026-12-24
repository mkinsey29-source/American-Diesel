import sys,os;from parts import *;import parts,time,longnose as LN
def start():
    import fcntl;lk=open(TEX+'/.lock','w');fcntl.flock(lk,fcntl.LOCK_EX);ptex();start_();[i.pixels[0] for i in bpy.data.images if i.source=='FILE'];lk.close()
def start_():
    bpy.ops.wm.read_factory_settings(use_empty=True);parts.mats();m['lensc']=mat('LampLens',(.9,.92,.95),0,.02,0,alpha=.10);m['mirr']=mat('MirrorGlass',(.6,.62,.64),1,.02)
    T0.maketex();x=red.imgm if hasattr(red,'imgm') else None
    m['punch']=mat('Punched',(1,1,1),.9,.28);t=m['punch'].node_tree;i=t.nodes.new('ShaderNodeTexImage');i.image=bpy.data.images.load(TEX+'/punch.png');t.links.new(i.outputs[0],t.nodes['Principled BSDF'].inputs['Base Color'])
    m['weave']=mat('WeaveMesh',(1,1,1),.9,.25);t=m['weave'].node_tree;i=t.nodes.new('ShaderNodeTexImage');i.image=bpy.data.images.load(TEX+'/weave.png');t.links.new(i.outputs[0],t.nodes['Principled BSDF'].inputs['Base Color'])
    parts.loadfont();parts.P_();parts.P_wheels()
def ptex():
    weave()
    from PIL import Image,ImageDraw
    S=1024;im=Image.new('RGB',(S,S),(150,152,155));d=ImageDraw.Draw(im);st=32
    for j in range(-1,S//st*2+2):
        for i in range(-1,S//st+1):x=i*st+(st//2 if j%2 else 0);y=j*st/2*1.0;d.ellipse((x-6,y-6,x+6,y+6),fill=(4,4,4))
    im.save(TEX+'/punch.png')
def weave():
    from PIL import Image,ImageDraw
    im=Image.new('RGB',(1024,1024),(10,10,10));d=ImageDraw.Draw(im)
    for j in range(32):
        for i in range(24):x=i*42.67+(21 if j%2 else 0);y=j*32;d.rounded_rectangle((x+3,y+5,x+38,y+21),6,fill=(200,200,198));d.rectangle((x+3,y+8,x+38,y+11),fill=(245,245,245))
    im.save(TEX+'/weave.png')
def ground():
    lib.setcol('Ground');x=mat('Concrete',(.36,.345,.32),0,.85);t=x.node_tree;b=t.nodes['Principled BSDF'];N=t.nodes.new;L=t.links.new
    g=N('ShaderNodeNewGeometry')
    def noi(s,d=8,st=(1,1,1)):
        mp=N('ShaderNodeMapping');mp.inputs['Scale'].default_value=st;L(g.outputs['Position'],mp.inputs[0]);n=N('ShaderNodeTexNoise');n.inputs['Scale'].default_value=s;n.inputs['Detail'].default_value=d;L(mp.outputs[0],n.inputs['Vector']);return n.outputs[0]
    def rmp(v,a,b_,c0,c1):r=N('ShaderNodeValToRGB');r.color_ramp.elements[0].position=a;r.color_ramp.elements[1].position=b_;r.color_ramp.elements[0].color=(*c0,1);r.color_ramp.elements[1].color=(*c1,1);L(v,r.inputs[0]);return r.outputs[0]
    def mul(a,c):q=N('ShaderNodeMix');q.data_type='RGBA';q.blend_type='MULTIPLY';q.inputs[0].default_value=1;L(a,q.inputs[6]);L(c,q.inputs[7]);return q.outputs[2]
    c=mul(rmp(noi(.35),.3,.72,(.27,.255,.235),(.41,.395,.37)),rmp(noi(38,3),.35,.6,(.80,.80,.80),(1.06,1.06,1.06)));c=mul(c,rmp(noi(.9,10,(.12,1.6,1)),.36,.62,(.62,.61,.60),(1,1,1)))
    br=N('ShaderNodeTexBrick');br.inputs['Scale'].default_value=1;br.inputs['Brick Width'].default_value=4.6;br.inputs['Row Height'].default_value=3.7;br.inputs['Mortar Size'].default_value=.012;br.offset=0;L(g.outputs['Position'],br.inputs['Vector']);br.inputs['Color1'].default_value=(1,1,1,1);br.inputs['Color2'].default_value=(.93,.93,.92,1);br.inputs['Mortar'].default_value=(.16,.15,.14,1);c=mul(c,br.outputs[0]);L(c,b.inputs['Base Color'])
    u=N('ShaderNodeBump');u.inputs['Strength'].default_value=.35;u.inputs['Distance'].default_value=.006;L(noi(55,4,(1,6,1)),u.inputs['Height']);L(u.outputs[0],b.inputs['Normal']);box('Pad',(0,0,-.05),(400,400,.1),x,0)
def render(tag,views,sun=0,sp=24,res=(1280,720),pc=100,exp=0,hdr='kloofendal_48d_partly_cloudy_puresky.hdr'):
    s=bpy.context.scene;s.render.engine='CYCLES';c=s.cycles;c.samples=sp;c.use_denoising=True;c.max_bounces=6;c.use_adaptive_sampling=True;c.adaptive_threshold=.03;c.sample_clamp_indirect=4;s.render.resolution_x,s.render.resolution_y=res;s.render.resolution_percentage=pc;s.view_settings.view_transform='AgX';s.view_settings.look='AgX - Medium High Contrast';s.view_settings.exposure=exp;s.render.use_persistent_data=True;s.render.threads_mode='FIXED';s.render.threads=int(os.environ.get('TH',4))
    w=bpy.data.worlds.new('w');s.world=w;w.use_nodes=True;n=w.node_tree;e=n.nodes.new('ShaderNodeTexEnvironment');e.image=bpy.data.images.load(TEX+'/'+hdr);tc=n.nodes.new('ShaderNodeTexCoord');mp=n.nodes.new('ShaderNodeMapping');mp.inputs['Rotation'].default_value=(0,0,R(sun));n.links.new(tc.outputs['Generated'],mp.inputs[0]);n.links.new(mp.outputs[0],e.inputs[0]);n.links.new(e.outputs[0],n.nodes['Background'].inputs[0])
    for v,(p,t,f) in views.items():
        q=bpy.data.cameras.new('c');q.lens=f;o=bpy.data.objects.new('c',q);s.collection.objects.link(o);o.location=p;o.rotation_euler=(V(t)-V(p)).to_track_quat('-Z','Y').to_euler();s.camera=o;s.render.filepath=os.path.abspath(f'out/{tag}_{v}.png');t0=time.time();bpy.ops.render.render(write_still=True);print('DONE',tag,v,round(time.time()-t0),flush=True)
def tris():
    dg=bpy.context.evaluated_depsgraph_get();n=0
    for o in bpy.context.scene.objects:
        if o.type in('MESH','CURVE','FONT') and o.name!='Pad':
            me=o.evaluated_get(dg).to_mesh();n+=sum(len(p.vertices)-2 for p in me.polygons)
    return n
os.makedirs('out',exist_ok=True)
VT={'fq':((7.6,6.6,2.3),(-1.9,0,1.72),44),'lug':((1.3,3.0,.85),(-.1,1.1,.62),50),'back':((-8.6,5.6,2.5),(-4.6,.5,1.75),42),'side':((-2.6,15.5,1.8),(-2.9,0,1.75),50),'front':((11,.9,1.5),(0,0,1.85),70),'nose':((3.5,2.9,1.75),(-.1,.45,1.5),45),'rear':((-11.5,5.0,2.7),(-5.0,0,1.3),45),'top':((5.0,5.5,6.0),(-2,0,1.5),40),'close':((-7.9,3.1,1.35),(-6.2,1.0,.75),45),'step':((-2.1,3.4,1.0),(-2.2,1.0,.85),45),'crown':((4.2,2.6,4.1),(-2.6,0,3.0),58),'mid':((-1.0,4.6,1.7),(-2.2,1.0,1.5),42)}
if __name__=='__main__':
    a=sys.argv[sys.argv.index('--')+1:];t0=time.time();start();LN.build(a[0]);print('BUILT',a[0],round(time.time()-t0),'s tris',tris(),flush=True);import yard as YD;S=YD.setup('yard');render(a[0],{k:VT[k] for k in a[1:]},sun=float(os.environ.get('SUN',S)),pc=int(os.environ.get('PC',75)),sp=int(os.environ.get('SP',16)))
