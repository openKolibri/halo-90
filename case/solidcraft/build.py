"""Generate editable HALO-90 SolidCraft designs. Run with Python 3 and SolidCraft CLI."""
import json, os, sys, shutil, struct, subprocess, re, math, tempfile
from pathlib import Path
ROOT=Path(__file__).resolve().parent
CLI=shutil.which("solidcraft-cli") or "/Applications/SolidCraft.app/Contents/MacOS/solidcraft-cli"
P={}
def params(**kwargs): P.update(kwargs)
def cmd(command,**kw):
    C.append(dict(command=command,params=kw))
def primitive(kind,name,operation,**kw):
    if operation=='new' and 'body_name' not in kw: kw['body_name']=name
    cmd('solid.'+kind,name=name,operation=operation,**kw)
def cyl(name,r,z,h,op='cut',x=0,y=0,**kw):
    primitive('cylinder',name,op,base=[x,y,z],radius=r,height=h,**kw)
def box(name,x,y,z,l,w,h,op='cut',**kw):
    primitive('box',name,op,corner=[x,y,z],length=l,width=w,height=h,**kw)
def edge(name,size,pts,rounding=False,**kw):
    cmd('solid.fillet' if rounding else 'solid.chamfer',name=name,edges=pts,**({'radius':size} if rounding else {'distance':size}),**kw)
def sketch(name,z,plane='XY'):
    cmd('sketch.create',plane=plane,offset=z,name=name)
def line(pts,closed=False):
    cmd('sketch.line',points=pts,closed=closed,infer=False)
def finish():
    cmd('sketch.solve')
    cmd('sketch.finish')
def extrude(name,h,op,**kw):
    finish()
    primitive('extrude',name,op,distance=h,**kw)
def poly(name,pts,z,h,op='cut',plane='XY',**kw):
    sketch(name+' profile',z,plane)
    line(pts,True)
    extrude(name,h,op,**kw)
def shared():
    params(boardD=24,boardT=.8,fit=.1,wall=1.2,nozzle=.4,layer=.2,eyeY='boardD/2+4 mm',eyeD=1.2,
           seatR='boardD/2+fit',hoopR='seatR+3*nozzle',coverR='seatR+wall',
           largeD=5,largeH=3,smallD=2,smallH=1)
def mag(big):
    r,h,label,fil=(2.5,1.5,'large',.2) if big else (1,.5,'small',.1)
    params(**{label+'Roll':fil})
    cyl('Magnet',label+'D/2','-'+label+'H/2',label+'H','new',body_name=f'Magnet {label}')
    edge('Rolled rims',label+'Roll',[[r,0,z] for z in [h,-h]],True)
def arrow():
    params(head=12,shaft=5,stem=12)
    poly('Arrow',[['-head/2',0],[0,'-head/2'],['head/2',0],['shaft/2',0],['shaft/2','stem'],['-shaft/2','stem'],['-shaft/2',0]],0,'layer','new')
def fixture():
    params(toolX='hoopR',toolY=20,corner=5,toolT=8,toolBevel=.6,toolFit=.2,baseBevel=.4,
        pinX='toolX-corner',pinY='toolY-corner',pressDepth=3,pcbFace='boardT-0.09 mm',
        platen='pcbFace+pressDepth',toolTop='platen+toolT',toolFloor='-3*layer',
        baseTop='toolFloor+1.915 mm',baseZ='baseTop-toolT',threadD=3.1,capD=6.5,capDepth=3,
        guideD=4,pressD=20,boreD=16)
def corners():
    for sx in [-1,1]:
        for sy in [-1,1]:
            yield ('-' if sx<0 else '')+'pinX',('-' if sy<0 else '')+'pinY',sx*8.3,sy*15
def blank(top):
    fixture()
    box('Pressure plate' if top else 'Alignment base','-toolX','-toolY','platen' if top else 'baseZ','2*toolX','2*toolY','toolT','new')
    edge('Corner radii','corner',[[x,y,7 if top else -3] for x in [-13.3,13.3] for y in [-20,20]],True)
    edge('Top perimeter','toolBevel',[[0,20,11.71 if top else 1.315]])
    edge('Lower perimeter','toolBevel' if top else 'baseBevel',[[0,20,3.71 if top else -6.685]])
def alignTop():
    blank(True)
    cyl('Annular ram','pressD/2','pcbFace','pressDepth','join')
    edge('Ram root','toolBevel',[[10,0,3.71]])
    cyl('Inspection port','boreD/2','pcbFace-1 mm','toolT+pressDepth+2 mm')
    edge('Port lead','toolBevel',[[8,0,11.71]])
    picks=[]
    for i,(x,y,X,Y) in enumerate(corners(),1):
        cyl(f'Fastener {i}','threadD/2','platen-1 mm','toolT+2 mm','cut',x,y)
        cyl(f'Counterbore {i}','capD/2','toolTop-capDepth','capDepth+1 mm','cut',x,y)
        picks.extend([[X+r,Y,z] for r,z in [(1.55,3.71),(1.55,8.71),(3.25,11.71)]])
    edge('Fastener leads','toolBevel',picks)
def sign(x,s):
    return f'-({x})' if s<0 else x
def loop(name,points,z,h,op='cut',plane='XY',**kw):
    """The first vertex is followed by line endpoints or (via, end) arcs."""
    sketch(name+' outline',z,plane)
    prev=points[0]
    for v in points[1:]+[points[0]]:
        if isinstance(v,tuple):
            via,b=v
            cmd('sketch.arc.three_point',start=prev,through=via,end=b)
        else:
            b=v
            if prev!=b:line([prev,b])
        prev=b
    extrude(name,h,op,**kw)
def case_parameters():
    params(caseW=39,caseL=74,split=8.2,lip=3,skin=2,caseRad=4,edgeBreak=.4,
        cx='caseW/2',cy='caseL/2',ix='cx-skin',iy='cy-skin',lidZ='split+lip+fit',
        lidCeil='lidZ+4*layer',caseZ='split*2',trim=10,clip='trim+(2-sqrt(2))*skin',
        wellX=2.2,wellY=18,wellR='hoopR+3*fit',waist=8,slotX=14.261879,
        slotHalf='1.6 mm*sqrt(3)/2',sxIn='slotX-slotHalf',sxOut='slotX+slotHalf',
        slotEnd=16.4,slotStart=4.8,peak='slotStart+0.8 mm',
        floorZ=2,cellR=11,cellDepth=3.3,shelf='floorZ+cellDepth',nest='split+lip-1.85 mm',
        catchR='largeD/2+0.025 mm',keeperR='smallD/2+0.05 mm',
        catchX='ix-caseRad',catchY='iy-caseRad',magTaper=.45,magLead=.2,
        finger=10,seatPin=.95,pinLead=.5,heel=.4,eyeStop='hoopR+fit',arcRise='1.6 mm+1.1 mm*(sxIn-waist)/(sxIn+wellX-sqrt(wellR*wellR-2.7 mm*2.7 mm))')
def shell(top):
    case_parameters()
    def shape(inner):
        r='caseRad'
        if inner:
            x,y,d,X,Y,D='ix','iy','trim',17.5,35,10
            if top:
                x,y,d,X,Y,D='(ix+fit)','(iy+fit)','(trim+(2-sqrt(2))*fit)',17.6,35.1,10.05858
                r='caseRad+fit'
        else:x,y,d,X,Y,D='cx','cy','clip',19.5,37,11.171573
        name='Register' if inner else 'Shell'
        z,h,op,pick=('split' if top else 0,'split','new',12 if top else 4)
        if inner:
            z,h,op,pick=('split-1 mm','lip+fit+1 mm','cut',10) if top else ('split','lip','join',10)
        pts=[[x,y],['-'+x+'+'+d,y],['-'+x,y+'-'+d],['-'+x,'-'+y],[x+'-'+d,'-'+y],[x,'-'+y+'+'+d]]
        poly(name,pts,z,h,op,**({} if inner else {'body_name':'Case lid' if top else 'Case tray'}))
        edge(name+' rounds',r,[[i*a,i*b,pick] for i in [1,-1] for a,b in [(X,Y),(X,-Y+D),(X-D,-Y)]],True)
    shape(False)
    edge('Outside bevel','skin',[[0,37,16.4 if top else 0]])
    edge('Opening bevel','edgeBreak',[[0,37,8.2]])
    shape(True)
    edge('Register lead','edgeBreak',[[0,35.1,8.2],[0,35.1,11.3]] if top else [[0,35,11.2]])
def wells(top):
    z,h=('lidZ-0.1 mm','lidCeil-lidZ+0.1 mm') if top else ('nest','split+lip-nest+1 mm')
    # The full-diameter hoop sockets are common to both halves.
    for i in [1,-1]:
        cyl(f'Hoop well {i}','wellR',z,h,'cut',sign('wellX',-i),sign('wellY',i))
    box('Connecting channel','-waist','-wellY',z,'2*waist','2*wellY',h)
    for i in [1,-1]:
        def cut(name,pts,base=z,height=h):
            poly(name+str(i),[[sign(x,i),sign(y,i)] for x,y in pts],base,height)
        cut('Slot throat ',[('sxIn','slotEnd-0.2 mm' if top else 'slotEnd-0.1 mm'),('sxOut','slotEnd-0.2 mm' if top else 'slotEnd-0.1 mm'),('sxOut','wellY'),('slotX+slotHalf/3','wellY+1.6 mm'),('sxIn','wellY+1.6 mm'),('waist','wellY+arcRise'),('waist','wellY-arcRise'),('sxIn','slotEnd')])
    for i in [1,-1]:
        cyl(f'Latch socket {i}','catchR','lidZ-0.2 mm' if top else 'split+lip-largeH','largeH+0.2 mm','cut',sign('catchX',i),sign('catchY',i))
    if top:
        for i in [1,-1]:
            cyl(f'Keeper {i}','keeperR','lidCeil-0.2 mm','smallH+0.25 mm','cut',sign('0.2 mm',-i),sign('wellY-4.2 mm',i))
        edge('Socket entry tapers','magLead',[[i*x+r,i*y,z] for i in [-1,1] for x,y,z,r in [(13.5,31,11.3,2.525),(-.2,13.8,12.1,1.05)]],distance2='magTaper',flip=True)
def slots(top):
    for i in [1,-1]:
        name=f'Wire slot {i}'
        end='slotEnd-0.2 mm' if top else 'slotEnd'
        pts=[['sxIn','-slotStart'],['slotX','-peak'],['sxOut','-slotStart'],['sxOut',end],['sxIn',end]]
        poly(name,[[sign(x,i),sign(y,i)] for x,y in pts],'lidZ-0.1 mm' if top else 'floorZ',
             'caseZ-skin-lidZ+0.1 mm' if top else 'split+lip-floorZ+1 mm')
        if top or i==1:
            Z=14.4 if top else 2
            edge(name+' toe','2.6 mm' if top else '6 mm',[[x*i,-5.2*i,Z] for x in [13.569,14.955]])
            edge(name+' back','2.4 mm' if top else '6 mm',[[14.26*i,(16.2 if top else 16.4)*i,Z]])
def lower():
    # Deep cell recesses and support pads.
    for i in [1,-1]:
        cyl(f'Cell well {i}','cellR','floorZ','nest-floorZ+0.1 mm','cut',sign('wellX',-i),sign('wellY',i))
    box('Cell link','-waist','-wellY','floorZ','2*waist','2*wellY','nest-floorZ+0.1 mm')
    for i in [1,-1]:
        def pt(x,y):return [sign(x,i),sign(y,i)]
        loop(f'Finger access {i}',[pt('-wellX','wellY'),pt('wellR/2-wellX','wellY+wellR*sqrt(3)/2'),
            (pt('-wellX','wellY+wellR'),pt('-wellR/2-wellX','wellY+wellR*sqrt(3)/2'))],'shelf','nest-shelf+0.1 mm')
        for j,(x,y) in enumerate([('cellR-wellX','wellY'),('-cellR-wellX','wellY'),('-wellX','wellY+cellR'),('-waist-seatPin','wellY-sqrt(cellR*cellR-(waist+seatPin-wellX)*(waist+seatPin-wellX))')]):
            if j==3:
                box(f'Pad web {i}', '-waist-seatPin' if i==1 else 'waist',
                    f'({y})-seatPin' if i==1 else f'-({y})','floorZ','seatPin','seatPin','cellDepth','join')
                edge(f'Web lead {i}','pinLead',[[-8*i,9*i,5.3]])
            cyl(f'Support {i} {j}','seatPin','floorZ','cellDepth-pinLead','join',*pt(x,y))
            primitive('cone',f'Support lead {i} {j}','join',radius='seatPin',top_radius='seatPin-pinLead',base=pt(x,y)+['shelf-pinLead'],height='pinLead')
def caseTop():
    shell(True)
    slots(True)
    wells(True)
def caseBottom():
    shell(False)
    slots(False)
    wells(False)
    lower()
    for i in [1,-1]:
        pts=[['ix','-finger'],['cx+skin','-finger'],['cx+skin','finger'],['ix','finger']]
        sections=[]
        for j,d in enumerate(['0 mm','skin+0.1 mm']):
            label=f'Grip {i} section {j}'
            sketch(label,f'split-({d})')
            line([[sign(f'ix+({d})',i),f'-finger-skin+({d})'],[sign('cx+skin',i),f'-finger-skin+({d})'],[sign('cx+skin',i),f'finger+skin-({d})'],[sign(f'ix+({d})',i),f'finger+skin-({d})']],True)
            finish()
            sections.append(dict(sketch=label))
        primitive('loft',f'Grip {i}','cut',sections=sections)
        # Clearance for the ear attachment at the end of the earwire slot.
        pts=[['eyeStop','slotEnd'],['sxOut','slotEnd'],['sxOut','wellY'],['slotX+slotHalf/3','wellY+1.6 mm'],['eyeStop','wellY+heel']]
        pts[3]=['sxOut-heel/sqrt(3)','wellY+heel']
        poly(f'Eye relief {i}',[[sign(x,i),sign(y,i)] for x,y in pts],'nest-1 mm','1.1 mm')
        edge(f'Relief radius {i}','heel',[[13.4*i,18.4*i,8.85]],True)
def hexeye(r):
    return [[0,f'eyeY-2*{r}/sqrt(3)'],[r,f'eyeY-{r}/sqrt(3)'],[r,f'eyeY+{r}/sqrt(3)'],[0,f'eyeY+2*{r}/sqrt(3)'],['-'+r,f'eyeY+{r}/sqrt(3)'],['-'+r,f'eyeY-{r}/sqrt(3)']]
def lug(r,root):
    return [[f'-({r}+({root}))/sqrt(3)',f'eyeY-({root})']]+hexeye(r)[1:6]+[[f'-({r}+({root}))/sqrt(3)',f'eyeY-({root})']]
def tab(r,root):
    a=hexeye(r)[1:]
    x=f'(2*{r}/3+({root})/sqrt(3))'
    return [[x,f'eyeY-({root})']]+a+[['-'+x,f'eyeY-({root})']]
def earringHoop():
    params(bottom='-3*layer',rim='boardT+2*layer',lugR='3*nozzle',lugHole='eyeD/2',splitGap='fit',
        innerR='boardD/2-1 mm',lipR='seatR-nozzle',tabZ='bottom+5*layer',
        shoulder='eyeY-2.536155 mm',sideHeight=6.50496,sideOuter=6.13212,sideX='sqrt(innerR*innerR-sideHeight*sideHeight)',outerX='sqrt(seatR*seatR-sideOuter*sideOuter)')
    cyl('Hoop','hoopR','bottom','rim-bottom','new')
    edge('Outside ramp','2*nozzle',[[13.3,0,1.2]])
    poly('Hex lug',tab('lugR','4 mm'),'bottom','rim-bottom','join')
    cyl('Lower aperture','innerR','bottom-1 mm','rim-bottom+2 mm')
    cyl('Board seat','seatR',0,'boardT')
    cyl('Retention lip','lipR','boardT','rim-boardT+1 mm')
    edge('Snap lead','1.5*layer',[[11.7,0,1.2]])
    for i in [1,-1]:
        # Side reliefs terminate at the circular board seat.
        x=sign('outerX',i)
        bx=sign('sideX',i)
        loop(f'Break {i}',[[bx,'-sideHeight'],[x,'-sideOuter'],([sign('seatR',i),0],[x,'sideOuter']),[bx,'sideHeight']],'bottom-0.1 mm','-bottom+0.1 mm')
    poly('Lug slope',[['shoulder-0.8 mm','rim'],['shoulder-0.117157288 mm','rim-0.282842712 mm'],['shoulder+0.117157288 mm','tabZ+0.282842712 mm'],['shoulder+0.8 mm','tabZ'],['eyeY+3 mm','tabZ'],['eyeY+3 mm','rim+1 mm'],['shoulder-0.8 mm','rim+1 mm']],'-5 mm','10 mm',plane='YZ')
    poly('Eye aperture',hexeye('lugHole'),'bottom-1 mm','rim-bottom+2 mm')
    box('Flex slit','-splitGap','innerR-1 mm','bottom-1 mm','2*splitGap','eyeY-innerR+1 mm','rim-bottom+2 mm')
def cover_parameters():
    params(cellD=20,cupRim='boardT+3*layer',cupLip='boardT+layer',cupIn=.35,cupSeat='fit',cupBack='-4.45 mm',
        cupGap='2*fit',holdX=10.75,holdTop=4.95,holdCut=15.2,tailT='fit+0.9 mm',cellRoom='cellD/2+0.15 mm',
        cellY='-0.55 mm',loopR='0.7 mm',loopT='1.5 mm',tailFront='-4.5*layer')
def outline(name,z,radius):
    """A closed smooth curve round the axis: radius(degrees) in mm on the nominal 24 mm board, scaled with it."""
    sketch(name,z)
    pts=[]
    for i in range(49):
        a=270+i*7.5
        r=radius(a%360)/13.3
        pts.append([f'{r*math.cos(math.radians(a)):.6f}*hoopR',f'{r*math.sin(math.radians(a)):.6f}*hoopR'])
    pts[-1]=pts[0]
    cmd('sketch.spline.fit_point',points=pts)
    finish()
def turned(name,pts,centre=0,angle=360,x=0,y=0,op='cut'):
    """Turn a section (radius, z) about a vertical axis, centred on a direction in degrees."""
    a=math.radians(centre)
    sketch(name+' section',0,dict(origin=[x,y,0],x_dir=[round(math.cos(a),9),round(math.sin(a),9),0],y_dir=[0,0,1]))
    line(pts,True)
    finish()
    primitive('revolve',name,op,axis='y',**({'angle':'360 deg'} if angle==360 else {'angle':f'{angle} deg','direction':'symmetric'}))
def mm(pts):return [[f'{x} mm',f'{y} mm'] for x,y in pts]
def curve(points):
    cmd('sketch.spline.fit_point',points=[[f'{x} mm' if isinstance(x,(int,float)) else x,f'{y} mm' if isinstance(y,(int,float)) else y] for x,y in points])
def backCover(pendant=False):
    """Frame around the board and battery holder. The front and back are open. The battery slides in from the
    top, and the separate ejector under it pushes it out again. Printed front rim down, with no supports.
    The pendant has a 4 mm eye for a necklace cord or jump ring instead of the small one for an earwire."""
    cover_parameters()
    if pendant: params(loopR='2 mm',eyeY='boardD/2+5 mm')
    # The outside narrows from the round rim to the shape of the battery holder. It swells over the holder's
    # corners, and at the right (as seen from the front), where the ejector clips in.
    bump=lambda a,c,w:math.exp(-(((a-c+180)%360-180)/w)**2)
    back=lambda a:12.0+.75*(bump(a,24,15)+bump(a,156,15))+.6*(bump(a,203,13)+bump(a,337,13))+.8*bump(a,3,15)
    mix=lambda k:lambda a:13.3+(back(a)-13.3)*k
    levels=[('cupRim',lambda a:13.0),('cupRim-0.3 mm',lambda a:13.3),('-2*layer',lambda a:13.3),('-2.4 mm',mix(.45)),('cupBack+0.35 mm',back),('cupBack',lambda a:back(a)-.35)]
    names=[]
    for i,(z,f) in enumerate(levels):
        outline(f'Outline {i}',z,f); names.append(f'Outline {i}')
    primitive('loft','Frame','new',sections=[dict(sketch=n) for n in names[:2]],body_name='Back cover')
    primitive('loft','Rim','join',sections=[dict(sketch=n) for n in names[1:3]])
    primitive('loft','Hug','join',sections=[dict(sketch=n) for n in names[2:5]])
    primitive('loft','Back bevel','join',sections=[dict(sketch=n) for n in names[4:]])
    # The loop for the earwire: a thick ring on a neck that spreads into the rim.
    waist=[]
    for i,(y,w,z) in enumerate([('seatR+0.15 mm',4.9,'3*layer'),('hoopR+0.3 mm',3.0,'2.5*layer'),('eyeY-0.7 mm',2.05,'0.5*layer')]):
        sketch(f'Neck {i}',y,'XZ')         # on XZ, sketch y points to -z
        f,b,c='-cupRim',z,'2*layer'
        line([[f'{-w} mm',f],[f'{w} mm',f],[f'{w} mm',f'{b}-{c}'],[f'{w} mm-{c}',b],[f'-({w} mm-{c})',b],[f'{-w} mm',f'{b}-{c}']],True)
        finish(); waist.append(dict(sketch=f'Neck {i}'))
    primitive('loft','Neck','join',sections=waist)
    params(loopR2='loopR+loopT',loopB='cupRim-loopT')
    turned('Loop',[['loopR-0.2 mm','loopB'],['loopR2-0.4 mm','loopB'],['loopR2','loopB+0.4 mm'],['loopR2','cupRim-0.4 mm'],['loopR2-0.4 mm','cupRim'],['loopR-0.2 mm','cupRim']],y='eyeY',op='join')
    turned('Loop bore',[[0,'-2 mm'],['loopR+0.4 mm+loopB+2 mm','-2 mm'],['loopR+0.4 mm','loopB'],['loopR','loopB+0.4 mm'],['loopR','cupRim-0.4 mm'],['loopR+0.4 mm','cupRim'],['loopR+0.4 mm','cupRim+1 mm'],[0,'cupRim+1 mm']],y='eyeY')
    # The board sits on a 45 degree cone and snaps under three short lips. The cone runs on to the battery.
    turned('Board seat',[[0,'cupSeat-1.45 mm'],['seatR-1.45 mm','cupSeat-1.45 mm'],['seatR','cupSeat'],['seatR','cupLip'],['seatR-cupIn','cupLip'],
        ['seatR-cupIn','cupRim-0.3 mm'],['seatR-cupIn+0.3 mm','cupRim'],['seatR-cupIn+0.3 mm','cupRim+1 mm'],[0,'cupRim+1 mm']])
    for a in (30,150,270):
        turned(f'Open front {a}',[[8,'cupLip-0.1 mm'],['seatR','cupLip-0.1 mm'],['seatR','cupRim+1 mm'],[8,'cupRim+1 mm']],a,96)
    # Behind the board the inside follows the holder's walls, guides the cell above them and cradles it below.
    params(roomX='holdX+cupGap',guide='cellD/2+cupGap',slant='holdCut+cupGap*sqrt(2)',lowX='7.05 mm',lowY='-sqrt(cellRoom*cellRoom-lowX*lowX)+cellY')
    loop('Holder room',[['guide',15],['guide','holdTop+2*cupGap'],['roomX','holdTop+2*cupGap'],['roomX','roomX-slant'],['slant+lowY','lowY'],['lowX','lowY'],
        ([0,'cellY-cellRoom'],['-lowX','lowY']),['-(slant+lowY)','lowY'],['-roomX','roomX-slant'],['-roomX','holdTop+2*cupGap'],['-guide','holdTop+2*cupGap'],['-guide',15]],'cupBack-1 mm','-cupBack+1 mm-3*layer')
    # Room for the holder's solder tabs, sloped so that it prints.
    poly('Tab relief',[['-seatR+0.05 mm','-cupSeat'],['seatR-0.05 mm','-cupSeat'],['seatR-0.05 mm','4.5*layer'],['roomX-0.1 mm','4.5*layer+1.2 mm'],['-roomX+0.1 mm','4.5*layer+1.2 mm'],['-seatR+0.05 mm','4.5*layer']],'-3.1 mm','6.2 mm',plane='XZ')
    # At the top the ledge behind the board is low and slopes both ways, so that the cell slides under it.
    turned('Cell ramp',[[8,'cupSeat-2*layer'],['seatR-2*layer','cupSeat-2*layer'],['seatR','cupSeat-4*layer'],['seatR','cupBack'],[8,'cupBack']],90,118)
    # The sides sweep up into the rim.
    sketch('Shoulders profile','-20 mm','YZ')
    curve([(11.2,'-3*layer'),(9.2,-1.25),(7.75,-2.7),(6.9,'cupBack-0.1 mm')])
    line([['6.9 mm','cupBack-0.1 mm'],['6.9 mm','cupBack-1 mm'],['20 mm','cupBack-1 mm'],['20 mm','-3*layer'],['11.2 mm','-3*layer']])
    extrude('Shoulders','40 mm','cut')
    # Nothing behind the rim where the ejector moves.
    sketch('Right hem profile','5 mm','YZ')
    curve([(-6.5,'-3*layer'),(-4.6,-1.3),(-3.3,-2.7),(-2.6,'cupBack-0.1 mm')])
    line([['-2.6 mm','cupBack-0.1 mm'],['-2.6 mm','cupBack-1 mm'],['-20 mm','cupBack-1 mm'],['-20 mm','-3*layer'],['-6.5 mm','-3*layer']])
    extrude('Right hem','20 mm','cut')
    sketch('Left hem profile','-20 mm','XZ')
    curve([(-4.6,'3*layer'),(-5.0,1.4),(-5.7,2.8),(-6.7,'-cupBack+0.1 mm')])
    line([['-6.7 mm','-cupBack+0.1 mm'],['-6.7 mm','-cupBack+1 mm'],['8 mm','-cupBack+1 mm'],['8 mm','3*layer'],['-4.6 mm','3*layer']])
    extrude('Left hem','11.2 mm','cut')
    # Socket for the ejector: a slot beside the holder, and a window that its button clicks into.
    box('Ejector slot','roomX-0.1 mm','-20 mm','cupBack-1 mm','tailT+0.1 mm','24.3 mm','-cupBack+1 mm-1.5 mm')
    box('Ejector window','roomX',0.1,-3.95,5,2.8,2)
def glueRing(eyes=((90,16,.7),),petals=0):
    """Slim ring that the board is glued into from the front. Printed flat on its back.
    eyes: (direction in degrees, distance from the centre, hole radius) of each loop."""
    params(glueR='boardD/2+2*fit',glueOut='glueR+3.25*nozzle',glueBack='-3*layer',glueRim='boardT+2*layer',
        ledgeR='boardD/2-1 mm',eyeT='1.5 mm',eyeTop='glueBack+eyeT',tabR='glueR+nozzle',stubR='glueR+0.55 mm')
    if petals:
        sketch('Petal outline','glueBack')
        pts=[[f'{(14.6+.8*math.cos(petals*a))*math.cos(a+math.pi/2):.6f} mm',f'{(14.6+.8*math.cos(petals*a))*math.sin(a+math.pi/2):.6f} mm'] for a in (math.tau*i/(8*petals) for i in range(8*petals))]
        cmd('sketch.spline.fit_point',points=pts+pts[:1])
        extrude('Ring','glueRim-glueBack','new',body_name='Glue ring')
    else:
        cyl('Ring','glueOut','glueBack','glueRim-glueBack','new',body_name='Glue ring')
        edge('Soft front','0.4 mm',[[13.5,0,1.2]])
        edge('Soft back','0.2 mm',[[13.5,0,-.6]])
    for i,(a,d,r) in enumerate(eyes):
        # A loop on a neck that spreads into the ring.
        c,n=math.cos(math.radians(a)),math.sin(math.radians(a))
        at=lambda u,v:[f'{u*c-v*n:.6f} mm',f'{u*n+v*c:.6f} mm']
        x,y=at(d,0); w=r+1.5
        poly(f'Neck {i}',[at(12.7,-w-1.2),at(d-.4*w,-.9*w),at(d-.4*w,.9*w),at(12.7,w+1.2)],'glueBack','eyeT','join')
        turned(f'Loop {i}',[[r-.2,'glueBack'],[f'{r} mm+eyeT-0.3 mm','glueBack'],[f'{r} mm+eyeT','glueBack+0.3 mm'],[f'{r} mm+eyeT','eyeTop-0.3 mm'],[f'{r} mm+eyeT-0.3 mm','eyeTop'],[r-.2,'eyeTop']],x=x,y=y,op='join')
        turned(f'Loop bore {i}',[[0,'glueBack-1 mm'],[r+.3,'glueBack-1 mm'],[r+.3,'glueBack'],[r,'glueBack+0.3 mm'],[r,'eyeTop-0.3 mm'],[r+.3,'eyeTop'],[r+.3,'eyeTop+1 mm'],[0,'eyeTop+1 mm']],x=x,y=y)
    cyl('Board seat','glueR',0,'glueRim+1 mm')
    cyl('Open back','ledgeR','glueBack-1 mm','3 mm')
    # The ledge is only at the bottom. Elsewhere the battery holder and the cell need the room.
    ring=lambda name,r,z,a,w:turned(name,[[8,z],[r,z],[r,'glueRim+1 mm'],[8,'glueRim+1 mm']],a,w)
    ring('Open sides','glueR','glueBack-1 mm',90,256)
    # Room for the holder's solder at the sides, and for the stubs left where the board was broken out of its panel.
    for a in (0,180): ring(f'Solder room {a}','tabR','glueBack-1 mm',a,36)
    for a in (90,270): ring(f'Stub room {a}','stubR',0,a,17)
def ejector():
    """Springy tail that clips into the back cover, curls under the battery and pushes it up. Printed flat."""
    cover_parameters()
    params(tailX='holdX+cupGap',tailZ='-3.9 mm',tailH='tailFront-tailZ',      # stays in front of the holder's floor
        cradleL='cellY-sqrt(cellRoom*cellRoom-3.4 mm*3.4 mm)',cradleR='cellY-sqrt(cellRoom*cellRoom-3.9 mm*3.9 mm)')
    t='tailX+tailT-0.1 mm'
    sketch('Tail profile','tailZ')
    line([['tailX',-2.5],['tailX',4.1],[t,4.1],[t,-2.5]])
    curve([(t,-2.5),(11.8,-4.35),(11.12,-6.35),(9.85,-8.47),(7.93,-10.12),(5.9,-11.4),(3.9,-13.3),(1.8,-14.8),(0,-15.2),(-1.6,-14.6),(-2.9,-13.0),(-3.5,-11.3),(-3.4,'cradleL')])
    cmd('sketch.arc.three_point',start=['-3.4 mm','cradleL'],through=['0 mm','cellY-cellRoom'],end=['3.9 mm','cradleR'])
    curve([(3.9,'cradleR'),(5.4,-10.35),(7.45,-9.35),(9.2,-7.9),(10.35,-5.95),(10.95,-4.2),('tailX',-2.5)])
    extrude('Ejector','tailH','new')
    edge('Soft edges','0.4 mm',[[0,-15.24,-.9],[0,-15.24,-3.9]])
    # Lower beside the holder's solder tabs.
    poly('Root step',mm([[4.5,-1.6],[-6.4,-1.6],[-7.5,-.5],[4.5,-.5]]),0,'20 mm',plane='YZ')
    # The button that clicks into the cover's window, with 45 degree sides.
    poly('Button',mm([[11,-3.9],[11.8,-3.9],[12.35,-3.35],[12.35,-2.75],[11.8,-2.2],[11,-2.2]]),0,'-2.4 mm','join',plane=dict(origin=[0,0.3,0],x_dir=[1,0,0],y_dir=[0,0,1]))
def cover():
    params(cavity=1.8,supportOD='boardD-4 mm',supportID='boardD-10 mm',insideRound=1,outsideRound=.5,
        crown='boardT+cavity',capZ='crown+wall',eyeRadius='eyeD/2+wall',neck=5.503157247406599,
        big='coverR+neck',little='eyeRadius+neck',yc='(big*big-little*little+eyeY*eyeY)/(2*eyeY)',
        xc='sqrt(big*big-yc*yc)',ax='xc*coverR/big',ay='yc*coverR/big',
        bx='xc*eyeRadius/little',by='eyeY+(yc-eyeY)*eyeRadius/little',
        ux='xc/big*neck+xc/little*neck',uy='yc/big*neck+(yc-eyeY)/little*neck',
        mag='sqrt(ux*ux+uy*uy)',mx='xc-neck*ux/mag',my='yc-neck*uy/mag',
        run='by-ay',bend='(run*run+crown*crown)/(4*crown)',halfRun='run/2',
        midZ='bend-sqrt(bend*bend-run*run/16)')
    loop('Cover',[['ax','ay'],(['mx','my'],['bx','by']),([0,'eyeY+eyeRadius'],['-bx','by']),
        (['-mx','my'],['-ax','ay']),([0,'-coverR'],['ax','ay'])],0,'capZ','new')
    cyl('Board cavity','seatR','-1 mm','crown+1 mm')
    cyl('Support','supportOD/2','boardT','cavity','join')
    cyl('Window recess','supportID/2','boardT-1 mm','cavity+1 mm')
    # One corner of the microphone reaches under the support ring. Body centre and size are from
    # the KiCad board (SPH0641LU4H). The notch is as deep as the window, so it has no overhang.
    params(micX=2,micY=-5.25,micL=3.5,micW=2.65,micGap='fit+0.2 mm',micRound=.5,
        notchX='micX+micL/2+micGap',notchY='micY-micW/2-micGap')
    loop('Microphone notch',[['micX-micL/2-micGap','micY'],['micX-micL/2-micGap','notchY'],['notchX-micRound','notchY'],
        (['notchX-micRound*(1-1/sqrt(2))','notchY+micRound*(1-1/sqrt(2))'],['notchX','notchY+micRound']),
        ['notchX','micY']],'boardT-1 mm','cavity+1 mm')
    edge('Cavity radii','insideRound',[[12.1,0,2.6],[10,0,2.6]],True)
    edge('Lower rim','outsideRound',[[0,-13.3,0]],True)
    loop('Eye underside',[['ay',0],(['ay+run/4','midZ'],['ay+halfRun','crown/2']),
        (['by-run/4','crown-midZ'],['by','crown']),['eyeY+eyeRadius+1 mm','crown'],['eyeY+eyeRadius+1 mm','-wall'],['ay','-wall']],'-coverR-1 mm','2*coverR+2 mm',plane='YZ')
    cyl('Eye bore','eyeD/2',-1,'capZ+2 mm','cut',0,'eyeY')
    edge('Crown and eye','outsideRound',[[0,-13.3,3.8],[.6,16,3.8]],True)
    # Roll a cutter around the bore. Each radial section is the ball's arc, from the bore wall
    # to where the ball touches the sloping underside.
    params(leadR='eyeD/2+outsideRound',leadOffset='bend+outsideRound',ball='outsideRound+0.01 mm')
    for s in [-1,1]:
        sections=[]
        for i in range(13):
            angle=math.pi*(i-6)/12
            x=s*math.cos(angle)
            y=round(math.sin(angle),9)
            label=f'Entry {s} {i}'
            sketch(label,0,dict(origin=[0,'eyeY',0],x_dir=[x,y,0],y_dir=[0,0,1]))
            sections.append(dict(sketch=label))
            reach=f'max(0 mm,by-eyeY-leadR*({y}))'
            rise=f'sqrt(leadOffset*leadOffset-{reach}^2)'
            dz=f'(crown-bend+{rise})'
            turn=f'(90 deg+atan({y}*{reach}/{rise}))'
            def arc(t):return [f'leadR-ball*cos({t})',f'{dz}-ball*sin({t})']
            b=arc(turn)
            a=['leadR-ball',dz]
            cmd('sketch.arc.three_point',start=a,through=arc(turn+'/2'),end=b)
            line([b,[b[0],'crown-wall'],['leadR-ball','crown-wall'],a])
            finish()
        primitive('loft',f'Bore lead {s}','cut',sections=sections)
    # The underside edge runs tangent into the lower rim, where a fillet cannot stop. So it is
    # rounded on a separate form whose neck carries on past the rim, and the waste around that
    # form trims the cover. The form stands proud by a hair, on the same rolling-ball centres,
    # so that the cut crosses the cover's faces instead of grazing them.
    params(hair=.004,tip='eyeY+eyeRadius+hair',waist2='neck-hair',fx='xc*(eyeRadius+hair)/little',
        fy='eyeY+(yc-eyeY)*(eyeRadius+hair)/little',via1='xc-waist2*cos(0.8 rad)',via2='yc-waist2*sin(0.8 rad)',
        steep='atan(halfRun/sqrt(bend*bend-halfRun*halfRun))',share='(bend+hair)/(2*bend)',
        lowR='bend+hair',highR='bend-hair',runOn='yc-neck-1 mm')
    loop('Eye form',[['xc','runOn'],['xc','yc-waist2'],(['via1','via2'],['fx','fy']),([0,'tip'],['-fx','fy']),
        (['-via1','via2'],['-xc','yc-waist2']),['-xc','runOn']],'-1 mm','capZ+1 mm','new')
    loop('Form underside',[['ay','-hair'],(['ay+lowR*sin(steep/2)','bend-lowR*cos(steep/2)'],['ay+share*run','bend+share*(crown-2*bend)']),
        (['by-highR*sin(steep/2)','crown-bend+highR*cos(steep/2)'],['by','crown-hair']),['tip+1 mm','crown-hair'],['tip+1 mm','-2 mm'],['runOn-1 mm','-2 mm'],['runOn-1 mm','-hair']],
        '-coverR-1 mm','2*coverR+2 mm',plane='YZ',targets=['Eye form'])
    def picks(*angles):
        out=[]
        for a in angles:
            y=17.382-5.499157*math.sin(a)
            z=-.004 if y<12.2947 else 2.22394-math.sqrt(2.22794**2-(y-12.2947)**2) if y<14.3177 else .37606+math.sqrt(2.21994**2-(16.3406-y)**2)
            out+=[[s*(7.17121-5.499157*math.cos(a)),y,z] for s in [1,-1]]
        return out
    edge('Upper neck round','outsideRound+hair',picks(.35),True,tangent_chain=False)
    edge('Lower neck round','outsideRound+hair',picks(1.4,.8),True,tangent_chain=False)
    box('Eye trim','-xc','ay-outsideRound/2','-0.5 mm','2*xc','tip+1 mm-ay','crown+2*outsideRound+0.5 mm','new')
    cmd('solid.combine',target='Eye trim',tools=['Eye form'],operation='cut',name='Trim waste')
    cmd('solid.combine',target='Cover',tools=['Eye trim'],operation='cut',name='Underside round')
    # The round nose turns about the eye, from one neck junction to the other.
    sketch('Nose section',0,dict(origin=[0,'eyeY',0],x_dir=[0,1,0],y_dir=[0,0,1]))
    r='(outsideRound+hair)'
    a=['eyeRadius+hair','crown+outsideRound']
    b=['eyeRadius-outsideRound','crown-hair']
    cmd('sketch.arc.three_point',start=a,through=[f'eyeRadius-outsideRound+{r}/sqrt(2)',f'crown+outsideRound-{r}/sqrt(2)'],end=b)
    line([b,[b[0],'crown-outsideRound'],['eyeRadius+outsideRound','crown-outsideRound'],['eyeRadius+outsideRound',a[1]],a])
    finish()
    primitive('revolve','Nose round','cut',axis='y',direction='symmetric',angle='184 deg-2*atan((by-eyeY)/bx)')
def alignBase():
    blank(False)
    params(nestR='hoopR+3*toolFit',lugRoom='3*nozzle+3*toolFit',toolWeb=2,
        pocketFloor='baseZ+toolWeb',jaw='toolFloor-2 mm',pad='eyeD/2',
        holderWidth=22.5446,holderX='holderWidth/2',holderRise=5.15518,
        holderToe=8.19142,holderChamfer=3.33234,holderBend=6.49830,
        chord='sqrt(seatR*seatR-holderX*holderX)',scallop=1,slotY=2)
    picks=[]
    for i,(x,y,X,Y) in enumerate(corners(),1):
        cyl(f'Guide {i}','guideD/2','baseZ-1 mm','toolT+2 mm','cut',x,y)
        picks.extend([[X+2,Y,z] for z in [-6.685,1.315]])
    edge('Guide leads','baseBevel',picks)
    cyl('Hoop nest','nestR','toolFloor','toolT')
    socket=tab('lugRoom','4 mm')
    params(shoulderY='eyeY-3*nozzle/sqrt(3)+3*toolFit*(2-sqrt(3))',footX='lugRoom+(shoulderY-eyeY+4 mm)/sqrt(3)')
    socket[0][0]='footX'
    socket[-1][0]='-footX'
    socket[1][1]=socket[-2][1]='shoulderY'
    poly('Eye socket',socket,'toolFloor','toolT')
    edge('Nest leads','baseBevel',[[0,-13.9,1.315],[8,11.367,1.315],[-8,11.367,1.315]]+
         [[i*x,y,1.315] for x,y in [(2.3,14.602),(1.8,16),(0.9,17.558)] for i in [1,-1]])
    loop('Holder nest',[['-holderX','holderRise'],['-7.86792 mm+toolFit-0.2 mm','holderRise+2.58256 mm'],
         (['-7.06308 mm+toolFit-0.2 mm','holderBend+1.55648 mm'],['-6.21083 mm+toolFit-0.2 mm','holderBend+1.40825 mm']),
         ([0,'holderBend'],['6.21083 mm-toolFit+0.2 mm','holderBend+1.40825 mm']),
         (['7.06308 mm-toolFit+0.2 mm','holderBend+1.55648 mm'],['7.86792 mm-toolFit+0.2 mm','holderRise+2.58256 mm']),
         ['holderX','holderRise'],
         ['holderX','-holderToe+holderChamfer'],['holderX-holderChamfer','-holderToe'],
         ['-holderX+holderChamfer','-holderToe'],['-holderX','-holderToe+holderChamfer']],
         'pocketFloor','toolFloor-pocketFloor+0.1 mm')
    edge('Holder bevel','baseBevel',[[0,-8.1914,-.6],[0,6.4983,-.6]]+
         [[i*x,y,-.6] for x,y in [(11.2723,0),(9.57,6.446),(7.06308,8.05478),(9.606,-6.525)] for i in [-1,1]],tangent_chain=False)
    for s in [-1,1]:
        x=sign('holderX',s)
        loop(f'Board arc {s}',[[x,'-chord'],([sign('seatR',s),0],[x,'chord'])],'pocketFloor','toolFloor-pocketFloor+0.2 mm')
    params(diag='scallop/sqrt(2)',mid='toolFloor-scallop',low='toolFloor-2*scallop',outerY='slotY+3*scallop')
    loop('Side access',[['-outerY-scallop','baseTop+1 mm'],['-outerY-scallop','toolFloor+scallop'],
        (['-outerY-diag','toolFloor+scallop-diag'],['-outerY','toolFloor']),
        ['-slotY-2*scallop','toolFloor'],(['-slotY-2*scallop+diag','mid+diag'],['-slotY-scallop','mid']),
        (['-slotY-diag','mid-diag'],['-slotY','low']),['slotY','low'],
        (['slotY+diag','mid-diag'],['slotY+scallop','mid']),
        (['slotY+2*scallop-diag','mid+diag'],['slotY+2*scallop','toolFloor']),
        ['outerY','toolFloor'],(['outerY+diag','toolFloor+scallop-diag'],['outerY+scallop','toolFloor+scallop']),
        ['outerY+scallop','baseTop+1 mm']],'-toolX-1 mm','2*toolX+2 mm',plane='YZ')
    poly('Eye locator',hexeye('pad'),'toolFloor','pad-0.0001 mm','join',taper='-45 deg')
def hardware():
    params(wireD=.8,wireScale=1,ringID=1.85,ringOD=2.7,paddleT=.6,rivetD=.55,rivetHead=.8,
        rivetRise=.12,metal=.15,wirePlay=.1,gap='wireD+wirePlay',foldR='gap/2+metal',
        pivotX='-3.327392668*wireScale',pivotY='2.938325719*wireScale')
    return json.loads((ROOT/'archive-curves.json').read_text())
def scale(p,k='wireScale'):
    return [f'{v}*{k}' for v in p]
def spline(points):
    cmd('sketch.spline.fit_point',points=[scale(p) for p in points])
def rivet():
    hardware()
    params(domeR='(rivetHead*rivetHead/4+rivetRise*rivetRise)/(2*rivetRise)',crownMid='sqrt(domeR*domeR-rivetHead*rivetHead/16)-domeR+rivetRise')
    pl=dict(origin=['pivotX','pivotY',0],x_dir=[1,0,0],y_dir=[0,0,1])
    sketch('Rivet section',0,pl)
    line([['rivetHead/2','-foldR'],['rivetD/2','-foldR'],['rivetD/2','foldR'],['rivetHead/2','foldR']])
    for s in [1,-1]:
        cmd('sketch.arc.three_point',start=['rivetHead/2',sign('foldR',s)],through=['rivetHead/4',sign('foldR+crownMid',s)],end=[0,sign('foldR+rivetRise',s)])
    line([[0,'-foldR-rivetRise'],[0,'foldR+rivetRise']])
    finish()
    primitive('revolve','Pivot rivet','new',axis='y')
def pivot():
    cyl('Pivot bore','rivetD/2','-foldR-1 mm','2*foldR+2 mm','cut','pivotX','pivotY')
def earwire():
    data=hardware()
    path=data['hook']
    sketch('Wire path',0)
    spline(path)
    finish()
    primitive('pipe','Round wire','new',path_sketch='Wire path',path=['s1'],diameter='wireD')
    for n,p in [('Root',path[0]),('Tip',path[-1])]:
        primitive('sphere',n,'join',radius='wireD/2',center=scale(p)+[0])
    pad=data['paddle']
    def point(p):
        for d,k in [(1.35,'ringOD'),(.925,'ringID')]:
            if abs(math.hypot(*p)-d)<1e-6:return scale([x/(2*d) for x in p],k)
        return scale(p)
    pts=[point(pad[0][0])]
    for i,(_,m,b) in enumerate(pad):
        if i in (17,18,30,31):continue
        pts.append(point(b) if i in (0,4,7,10,12,14,16,19,21,23,25) else (point(m),point(b)))
    loop('Split eye and paddle',pts,'-paddleT/2','paddleT','join')
    pivot()
def lever():
    data=hardware()
    outer=data['fold']
    sketch('Fold path',0)
    spline(outer)
    finish()
    normal=[-0.77055,-0.63738,0]
    sketch('Fold wall',0,dict(origin=scale(outer[0])+[0],x_dir=normal,y_dir=[0,0,1]))
    for r in ['foldR','gap/2']:
        cmd('sketch.arc.three_point',start=[0,'-'+r],end=[0,r],through=[r,0])
    for s in [1,-1]:line([[0,sign('foldR',s)],[0,sign('gap/2',s)]])
    finish()
    primitive('sweep','Folded spine','new',sketch='Fold wall',path_sketch='Fold path',path=['s1'])
    for k,z in [('Upper','gap/2'),('Lower','-foldR')]:
        sketch(k+' wall',z)
        for pts in [data['clevis'],outer,data['inside']]:spline(pts)
        for p,q in [(data['clevis'],outer),(outer,data['inside']),(data['inside'],data['clevis'])]:
            line([scale(p[-1]),scale(q[0])])
        extrude(k+' cheek','metal','join')
    pivot()
def magnetJig():
    # Earlier 1v0 fixture. XZ sketch y maps to world -Z.
    params(block=14,off=2.6,baseH=3,gripH=25,cap='baseH+gripH',toe='off-block/2',
        far='off+block/2',roundR=1,clipped=2.0627417,magPlay=.15,pocket='largeD/2+magPlay',
        bevel=.5,stopH=.9,keyR=6.025,keyHalf=3,keyLength=2.4,keyMid=4.98510280736516,
        keyInset='keyLength/sqrt(2)',keyX='keyMid-keyHalf/sqrt(2)',keyY='keyMid+keyHalf/sqrt(2)',
        gripDepth=1,gripOuter=7.5,gripInner=1.5,blend=10,
        runout='gripOuter-gripInner',slope='atan(gripDepth/runout)',offsetR='blend*tan(slope/2)',
        mouth='gripOuter+offsetR',flat='gripInner-offsetR',halfGrip='gripH/2+baseH')
    poly('Handle',[['off-block','off'],['off','off-block'],['off+block','off'],['off','off+block']],'baseH','gripH','new',plane='XZ')
    edge('Handle corners','roundR',[[2.6+i*14,15,-2.6+j*14] for i,j in [(0,1),(0,-1),(1,0),(-1,0)]],True)
    edge('Cap chamfer','roundR-0.0005 mm',[[9.6,28,4.4]])
    poly('Guide shoe',[['toe','toe+clipped'],['toe+clipped','toe'],['far','toe'],['far','far'],['toe','far']],0,'baseH','join',plane='XZ')
    cyl('Glue well','pocket',0,'baseH+1 mm','cut',0,-1,axis='Y')
    edge('Pocket lead','bevel',[[2.65,0,0]])
    loop('Registration key',[['keyX','keyY'],['keyY','keyX'],['keyY-keyInset','keyX-keyInset'],
        (['keyMid-keyInset+(keyR-sqrt(keyR*keyR-keyHalf*keyHalf))/sqrt(2)','keyMid-keyInset+(keyR-sqrt(keyR*keyR-keyHalf*keyHalf))/sqrt(2)'],['keyX-keyInset','keyY-keyInset'])],'-stopH','stopH','join',plane='XZ')
    for s in [-1,1]:
        plane=dict(origin=[('far' if s>0 else 'toe'),'halfGrip',('-toe' if s>0 else '-far')],x_dir=[0,1,0],y_dir=[s,0,s])
        sketch(f'Thumb profile {s}',0,plane)
        line([[0,'-gripDepth'],['flat','-gripDepth']])
        cmd('sketch.arc.three_point',start=['flat','-gripDepth'],through=['flat+blend*sin(slope/2)','-gripDepth+blend*(1-cos(slope/2))'],end=['flat+blend*sin(slope)','-gripDepth+blend*(1-cos(slope))'])
        line([['flat+blend*sin(slope)','-gripDepth+blend*(1-cos(slope))'],['mouth-blend*sin(slope)','-blend*(1-cos(slope))']])
        cmd('sketch.arc.three_point',start=['mouth-blend*sin(slope)','-blend*(1-cos(slope))'],through=['mouth-blend*sin(slope/2)','-blend*(1-cos(slope/2))'],end=['mouth',0])
        line([['mouth',0],['mouth','gripDepth'],[0,'gripDepth'],[0,'-gripDepth']])
        finish()
        primitive('revolve',f'Thumb recess {s}','cut',axis='y')
def cell():
    params(cellD=20,cellH=3.2,cellRoll=.75,seal=.2,bossRoll=.3,terminal='cellD/2-1.15 mm',
        shoulderH='cellH-0.34 mm',stamp=.1,markSize=1)
    sketch('Battery section',0)
    a=['cellD/2','shoulderH-cellRoll']
    line([[0,0],['cellD/2',0],a])
    b=['cellD/2-cellRoll','shoulderH']
    cmd('sketch.arc.three_point',start=a,through=['cellD/2-cellRoll*(1-1/sqrt(2))','shoulderH-cellRoll*(1-1/sqrt(2))'],end=b)
    a=['terminal+seal','shoulderH']
    line([b,a])
    b=['terminal','shoulderH-seal']
    cmd('sketch.arc.three_point',start=a,through=['terminal+seal*(1-1/sqrt(2))','shoulderH-seal*(1-1/sqrt(2))'],end=b)
    a=['terminal','cellH-bossRoll']
    line([b,a])
    b=['terminal-bossRoll','cellH']
    cmd('sketch.arc.three_point',start=a,through=['terminal-bossRoll*(1-1/sqrt(2))','cellH-bossRoll*(1-1/sqrt(2))'],end=b)
    line([b,[0,'cellH'],[0,0]])
    finish()
    primitive('revolve','CR2032','new',axis='y')
    letters=json.loads((ROOT/'cell-markings.json').read_text())
    for i,c in enumerate('CR-2032+'):
        sketch(f'Legend {i+1}',0,'XZ')
        def pt(p):
            # The outline stored for "2" is the last digit; the first one sits 7.8871 mm before it.
            x,y=scale(p,'markSize')
            return [x+('-7.8871*markSize' if i==3 else ''),y]
        for contour in letters[c]:
            start=pt(contour[-1][-1])
            for seq in contour:
                end=pt(seq[-1])
                if len(seq)==1:line([start,end])
                else:cmd('sketch.arc.three_point',start=start,through=pt(seq[0]),end=end)
                start=end
        extrude(f'Stamp {i+1}','stamp','join',direction='negative')
MODELS={'cell':cell,'magnetJig':magnetJig,'earwire':earwire,'rivet':rivet,'lever':lever,'alignBase':alignBase,'cover':cover,'backCover':backCover,'ejector':ejector,'backCoverPendant':lambda:backCover(True),
    'glueEarring':glueRing,'gluePendant':lambda:glueRing([(90,17,2)]),'gluePendantPetal':lambda:glueRing([(90,18.2,2)],12),
    'glueNecklace':lambda:glueRing([(48,15.8,1.1),(132,15.8,1.1)]),
    'earringHoop':earringHoop,'caseTop':caseTop,'caseBottom':caseBottom,'arrow':arrow,'magnet5':lambda:mag(True),'magnet2':lambda:mag(False),'alignTop':alignTop}
def commands(fn):
    global C
    C=[];P.clear();shared();fn()
    used=set()
    for data in [json.dumps(C)]:
        used.update(re.findall(r'\b[A-Za-z_]\w*',data))
    for k,v in reversed(list(P.items())):
        if k in used:used.update(re.findall(r'\b[A-Za-z_]\w*',str(v)))
    return [dict(command='parameters.add',params=dict(name=k,expression=v if isinstance(v,str) else f'{v} mm')) for k,v in P.items() if k in used]+C
# Title, and whether the part is turned over to print: the cover stands on its front rim, the ejector on its back.
PRINTS=dict(backCover=('back cover, front rim down',True),ejector=('battery ejector, back down',False),
    backCoverPendant=('snap-on pendant, front rim down',True),earringHoop=('earring hoop, back down',False),glueEarring=('glue-on earring ring, back down',False),
    gluePendant=('glue-on pendant, back down',False),gluePendantPetal=('glue-on petal pendant, back down',False),glueNecklace=('glue-on necklace ring, back down',False))
def lay_flat(stl,title,turn):
    """Set a binary STL down on z=0, the way it prints, after half a turn about X if asked."""
    count=struct.unpack_from('<I',stl,80)[0]
    if len(stl)!=84+50*count: raise SystemExit('SolidCraft did not write a binary STL')
    faces=[struct.unpack_from('<12fH',stl,84+50*i) for i in range(count)]
    sign=-1 if turn else 1
    low=min(sign*f[k] for f in faces for k in (5,8,11))
    out=[]
    for f in faces:
        v=[sign*c if k%3 else c for k,c in enumerate(f[:12])]
        for k in (5,8,11): v[k]-=low
        out.append(struct.pack('<12fH',*v,f[12]))
    return f'HALO-90 {title}, mm'.encode().ljust(80)+stl[80:84]+b''.join(out)
def build(name):
    steps=commands(MODELS[name])
    if os.getenv('STOP'):steps=steps[:int(os.environ['STOP'])]
    with tempfile.TemporaryDirectory() as tmp:
        base=Path(tmp)/name
        script=base.with_suffix('.json')
        script.write_text(json.dumps({'commands':steps}))
        result=subprocess.run([CLI,'run',str(script),'--results','--param-check','strict','--save',str(base)+'.sc','--out',str(base)+'.step'],capture_output=True,text=True)
        if result.returncode:
            print(name,result.stderr[-700:],result.stdout[-480:])
            return False
        obj=json.loads(result.stdout)
        if os.getenv('DEBUG'):print(str(obj)[-1600:])
        for r,s in zip(obj,steps):
            if s['command']=='sketch.solve' and r.get('dof')!=0:print('Solver',str(r)[:300])
        obj=json.loads(subprocess.check_output([CLI,'eval',str(base)+'.sc']))
        print(name,[(b.get('name'),b.get('volume_mm3'),b.get('faces')) for b in obj.get('bodies',[])],flush=True)
        for folder,ext in [('models','.sc'),('step','.step')]:
            (ROOT/folder).mkdir(exist_ok=True)
            shutil.copyfile(str(base)+ext,ROOT/folder/(name+ext))
        if name in PRINTS:
            # A mesh lying the way it prints.
            mesh=Path(tmp)/'mesh.json'
            mesh.write_text(json.dumps({'commands':[dict(command='file.export',params=dict(path=str(base)+'.stl',quality='fine'))]}))
            subprocess.run([CLI,'run',str(mesh),'--in',str(base)+'.sc','--quiet'],check=True,capture_output=True)
            (ROOT/'print').mkdir(exist_ok=True)
            (ROOT/f'print/{name}.stl').write_bytes(lay_flat(Path(str(base)+'.stl').read_bytes(),*PRINTS[name]))
        return True
if __name__=='__main__':
    ok=[build(n) for n in sys.argv[1:] or MODELS]
    sys.exit(0 if all(ok) else 1)
