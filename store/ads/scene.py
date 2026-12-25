"""Hang the HALO-90 on the painted ear at life size and render its light. Run inside Blender from the repository's top folder:

    blender -b --factory-startup -P store/ads/scene.py -- <folder with height.png> [--draft] [story|close] [--only=pass]

The painting is a relief of a real head, 6 px of the sitter to the millimetre: the ear is 59 mm tall and the head 237 mm
with its hair. The camera has no perspective, so any point of the relief shows the paint that belongs there. The earring
is the shop's model in its own millimetres, with its wire through the hole in the lobe.
It writes linear passes: the earring alone and earring with painting, in the lamps' light and in that of the LEDs, and the bare
relief. compose.py puts them together with the paint's colours.
"""
import sys, json, math
from pathlib import Path
import numpy as np
ARGV = sys.argv[sys.argv.index('--') + 1:]
ONLY = [a[7:] for a in ARGV if a.startswith('--only=')]
OUT, DRAFT_AD = Path(ARGV[0]).resolve(), '--draft' in ARGV
src = Path('case/render/render.py').resolve()
sys.argv = [sys.argv[0], '--', 'store-macro', '--build-only']
g = {'__file__': str(src), '__name__': 'render'}
exec(compile(src.read_text(), str(src), 'exec'), g)
import bpy
from mathutils import Matrix, Vector
shot, spin, sold_ring, lamp, card, dark_room, light_up, mm = (g[k] for k in ('shot', 'spin', 'sold_ring', 'lamp', 'card', 'dark_room', 'light_up', 'mm'))

PX = 60.                                                    # the sitter's px in one Blender unit, which is 1 cm
HOLE = 1309, 1526                                           # the hole in the lobe, px
X0, Y0, X1, Y1 = 330, 290, 1790, 2770                       # the painted part, px; as in paint.py
TURN = 25                                                   # degrees: how far the ear faces away from us, to the right
EAR = [(1257, 1535), (1262, 1560), (1285, 1574), (1310, 1577), (1345, 1570), (1375, 1550), (1420, 1515), (1465, 1465), (1495, 1390), (1512, 1310), (1505, 1265), (1480, 1235), (1445, 1223), (1405, 1230), (1375, 1250), (1360, 1290), (1350, 1340), (1330, 1380), (1310, 1400), (1300, 1440), (1290, 1470), (1262, 1515)]
FACE = [(420, 500), (1000, 500), (1340, 1240), (1300, 1440), (1257, 1535), (1200, 1620), (1080, 1750), (900, 1850), (640, 1880), (470, 1800), (420, 1300)]
CAMERAS = {'story': ((380, 300), 1360, (2160, 3840)), 'close': ((1060, 1210), 560, (2160, 2700)),
           'ring': ((1170, 1490), 280, (1120, 1400)), 'near': ((1040, 1390), 560, (1120, 1120)), 'macro': ((1210, 1600), 200, (2400, 2640))}     # for the reel      # corner px, width px, size

REEL = 'ring', 'near', 'macro'

def edge_distance(xx, yy, poly):
    """How far inside the outline a point is, px; below 0 outside."""
    p = np.array(poly, float); q = np.roll(p, -1, 0); best = np.full(xx.shape, 1e9); odd = np.zeros(xx.shape, bool)
    for (ax, ay), (bx, by) in zip(p, q):
        dx, dy = bx - ax, by - ay
        t = np.clip(((xx - ax) * dx + (yy - ay) * dy) / (dx * dx + dy * dy), 0, 1)
        best = np.minimum(best, np.hypot(xx - ax - t * dx, yy - ay - t * dy))
        if dy: odd ^= ((ay > yy) != (by > yy)) & (xx < dx * (yy - ay) / dy + ax)
    return np.where(odd, best, -best)

def relief():
    step = 3
    xs, ys = np.arange(X0, X1 + 1, step), np.arange(Y0, Y1 + 1, step)
    xx, yy = np.meshgrid(xs.astype(float), ys.astype(float))
    x = (xx - HOLE[0]) / PX
    neck = np.full(xx.shape, 1.15)
    f = np.clip(edge_distance(xx, yy, FACE) / 60 + .5, 0, 1); f = f * f * (3 - 2 * f)
    cheek = np.clip(.55 + .22 * x, -1.2, .6)
    y = neck * (1 - f) + cheek * f
    d = edge_distance(xx, yy, EAR) / PX                       # cm inside the ear's outline
    roll = .30 * (1 - np.sqrt(np.clip(1 - (1 - np.clip(d / .38, 0, 1)) ** 2, 0, 1)))      # its edge is round
    ear = -.20 + math.tan(math.radians(TURN)) * .7 * x + roll
    y = np.where(d > 0, ear, y)
    n, m = xx.shape
    verts = np.stack([x, y, -(yy - HOLE[1]) / PX], -1).reshape(-1, 3)
    i = (np.arange(n - 1)[:, None] * m + np.arange(m - 1)).ravel()
    faces = np.stack([i, i + m, i + m + 1, i + 1], 1)
    me = bpy.data.meshes.new('Painted head')
    me.from_pydata(verts.tolist(), [], faces.tolist())
    uv = me.uv_layers.new(name='paint'); v = np.empty(len(me.loops), 'i4'); me.loops.foreach_get('vertex_index', v)
    U = np.stack([(xx - X0) / (X1 - X0), 1 - (yy - Y0) / (Y1 - Y0)], -1).reshape(-1, 2)
    uv.data.foreach_set('uv', U[v].astype('f4').ravel())
    me.polygons.foreach_set('use_smooth', np.ones(len(me.polygons), bool))
    return me

def white():
    m = bpy.data.materials.new('White paint'); m.use_nodes = True
    t, b = m.node_tree, m.node_tree.nodes['Principled BSDF']
    b.inputs['Base Color'].default_value, b.inputs['Roughness'].default_value, b.inputs['Specular IOR Level'].default_value = (.8, .8, .8, 1), .42, .35
    im = t.nodes.new('ShaderNodeTexImage'); im.image = bpy.data.images.load(str(OUT / 'height.png')); im.image.colorspace_settings.name = 'Non-Color'; im.interpolation = 'Cubic'; im.extension = 'EXTEND'
    bump = t.nodes.new('ShaderNodeBump'); bump.name = 'Ridges'; bump.inputs['Distance'].default_value = .10; bump.inputs['Strength'].default_value = 1
    t.links.new(im.outputs[0], bump.inputs['Height']); t.links.new(bump.outputs[0], b.inputs['Normal'])
    return m

def build(name, head):
    (x, y), wide, size = CAMERAS[name]
    s = shot(f'ad-{name}', (0, -40, 0), (0, 0, 0), 85, size)
    high = wide * size[1] / size[0]
    cam = s.camera; cam.data.type, cam.data.ortho_scale = 'ORTHO', max(wide, high) / PX
    cam.location = ((x + wide / 2 - HOLE[0]) / PX, -40, -(y + high / 2 - HOLE[1]) / PX); cam.rotation_euler = (math.pi / 2, 0, 0)
    s.collection.objects.link(head)
    root = spin(TURN) @ mm(-.25, -31.2, .9)                  # the top of the wire goes through the hole
    sold_ring(s, root, 'leverback')
    dark_room(s, .05)
    lamp(s, 'Key', (-13, -20, 13), (0, 0, -2), (3.0, 3.0), 1500, (.93, .965, 1))
    lamp(s, 'Edge', (9, -1.5, 3), (0, 0, -3), (.8, 7), 160, (.88, .94, 1), True)
    card(s, root, (0, -40, -3.1), (5, 7), 90, 11, (-3, 3))
    if name in REEL: light_up(s, 'all', levels={'all': [1.] * 90})      # reel.py dims each LED as the firmware does
    else: light_up(s, 'loud')
    s.render.film_transparent = True
    s.render.image_settings.file_format = 'OPEN_EXR'; s.render.image_settings.color_mode = 'RGBA'
    s.cycles.samples = 48 if DRAFT_AD else 224
    s.render.resolution_percentage = 34 if DRAFT_AD else 100
    s.cycles.device = 'GPU'
    return s, root

def passes(s, head, material):
    dark = bpy.data.worlds.new('No light'); dark.use_nodes = True; dark.node_tree.nodes['Background'].inputs['Strength'].default_value = 0
    lamps, room = [o for o in s.objects if o.type == 'LIGHT'], s.world
    rest = [o for o in s.objects if o.type not in ('LIGHT', 'CAMERA') and o != head]
    s.render.image_settings.file_format, s.render.image_settings.color_depth = 'OPEN_EXR', '16'
    # Light that the LEDs give away to the side hardly reaches a neck behind the ring. This stands in for it, where the ring is.
    bulb = bpy.data.lights.new('Spill', 'POINT'); bulb.energy, bulb.shadow_soft_size = 40, .9
    spill = bpy.data.objects.new('Spill', bulb); spill.location = (.1, -.75, -3.3); s.collection.objects.link(spill)
    ridges = material.node_tree.nodes['Ridges'].inputs['Strength']
    for kind in ('lamps-earring', 'lamps-all', 'lamps-bare', 'leds-earring', 'leds-all', 'glow'):
        if ONLY and kind not in ONLY or s.name in ('ad-ring', 'ad-macro') and not kind.endswith('earring') or s.name == 'ad-near' and kind == 'glow': continue
        led = not kind.startswith('lamps')
        s['glow'], s['led'], s.world = (g['LED_REFERENCE'] if led else 0., [1., 1., 1.], dark if led else room)
        for o in lamps: o.hide_render = led
        head.is_holdout = kind.endswith('earring')
        for o in rest: o.hide_render = kind.endswith('bare') or kind == 'glow'
        spill.hide_render = kind != 'glow'
        ridges.default_value = 0 if kind.endswith('bare') or s.name[3:] in REEL else 1
        s.render.filepath = str(OUT / f'{s.name}-{kind}.exr')
        bpy.ops.render.render(write_still=True, scene=s.name)
        print('rendered', s.name, kind, flush=True)
    for o in rest: o.hide_render = False

def film(plan):
    """The reel's slanted opening: the earring itself in front of a real camera, a new view and new LEDs in every frame. plan: from reel.py --views."""
    s, root = build('macro', head); head.hide_render = True; cam = s.camera; d = cam.data; d.type, d.sensor_fit, d.sensor_width = 'PERSP', 'HORIZONTAL', 36; d.clip_start, d.clip_end = .01, 1e5
    s.render.resolution_x, s.render.resolution_y = plan['size']; s.cycles.samples = plan['samples']; s.render.use_persistent_data = True; s.render.resolution_percentage = 100
    s.render.image_settings.color_depth, s.render.image_settings.exr_codec = '16', 'DWAA'
    use = bpy.context.preferences.addons['cycles'].preferences                             # the graphics card draws and takes out the noise: the processor would need many times as long
    for kind in ('OPTIX', 'METAL'):
        try: use.compute_device_type = kind
        except TypeError: continue
        use.get_devices(); s.cycles.device = 'GPU'; s.cycles.denoising_use_gpu = True; [setattr(q, 'use', q.type == kind) for q in use.devices]; print('rendered on', kind, [q.name for q in use.devices if q.use], flush=True); break
    dark = bpy.data.worlds.new('No light'); dark.use_nodes = True; dark.node_tree.nodes['Background'].inputs['Strength'].default_value = 0
    lamps, room, back = [o for o in s.objects if o.type == 'LIGHT'], s.world, (root @ Vector((0, 0, 0))).y
    leds = {int(o.name.split()[0][1:]) - 1: o for c in s.objects if c.instance_collection for o in c.instance_collection.objects if 'level' in o}; print('rendered LEDs', len(leds), flush=True)
    if '--shaded' in ARGV:                                                                 # a quick look: Blender's plain shaded view in place of Cycles
        s.render.engine = 'BLENDER_WORKBENCH'; look = s.display.shading; look.light, look.color_type, look.show_cavity, look.cavity_type, look.show_shadows = 'STUDIO', 'MATERIAL', True, 'BOTH', True; s.display.render_aa = '8'
        def own(m):
            b = m.node_tree.nodes.get('Principled BSDF') if m and m.use_nodes else None
            if b: m.diffuse_color = (*[max(.012, q) for q in b.inputs['Base Color'].default_value[:3]], 1); m.metallic, m.roughness = b.inputs['Metallic'].default_value, b.inputs['Roughness'].default_value
        for m in bpy.data.materials: own(m)
        lamp_ = {}
        for i, o in leds.items():
            lamp_[i] = []
            for q in o.material_slots: m = q.material.copy(); q.link = 'OBJECT'; q.material = m; lamp_[i].append((m, tuple(m.diffuse_color)))
        rest_ = [(m, tuple(m.diffuse_color)) for m in bpy.data.materials if not any(m == k for v in lamp_.values() for k, _ in v)]
    turn = lambda v: Vector((v[0], v[2], -v[1]))                                           # the reel's right, down, away in Blender's axes
    for v in plan['frames']:
        right, down, fore = (turn(q) for q in v['axes']); e = v['eye']
        cam.matrix_world = Matrix((( *right, 0), (*-down, 0), (*-fore, 0), (0, 0, 0, 1))).transposed()
        cam.location = ((e[0] - HOLE[0]) / PX, e[2] / PX + back, -(e[1] - HOLE[1]) / PX); d.lens = 36 * v['far'] / v['wide']; d.clip_start, d.clip_end = max(.01, v['far'] / PX - 6), v['far'] / PX + 12        # close round the ring, or its depths blur together from far away
        d.dof.use_dof = v['iris'] > 0; d.dof.focus_distance = v['far'] / PX; d.dof.aperture_fstop = d.lens / 10 / max(v['iris'] / PX, 1e-6)
        for i, o in leds.items(): o['level'] = float(v['leds'][i]); o.update_tag()
        for kind in ('lamps', 'leds'):
            led = kind == 'leds'; s['glow'], s['led'], s.world = (g['LED_REFERENCE'] if led else 0., [1., 1., 1.], dark if led else room)
            for o in lamps: o.hide_render = led
            if '--shaded' in ARGV:
                look.light, look.show_cavity, look.show_shadows = ('FLAT', False, False) if led else ('STUDIO', True, True)
                for m, c in rest_: m.diffuse_color = (0, 0, 0, 1) if led else c
                for i, q in lamp_.items():
                    for m, c in q: m.diffuse_color = (*[v['leds'][i]] * 3, 1) if led else c
            s.render.filepath = str(OUT / f"{v['frame']:04d}-{kind}.exr"); bpy.ops.render.render(write_still=True, scene=s.name)
        print('rendered', v['frame'], flush=True)

material = white()
mesh = relief(); mesh.materials.append(material)
head = bpy.data.objects.new('Painted head', mesh)
for a in ARGV:
    if a.startswith('--film='): film(json.loads(Path(a[7:]).read_text())); sys.exit()
prefs = bpy.context.preferences.addons['cycles'].preferences
from bpy_extras.object_utils import world_to_camera_view
measure = {}
for name in CAMERAS:
    s, root = build(name, head)
    bpy.context.window.scene = s; bpy.context.view_layer.update()
    def px(x, y, z):
        v = world_to_camera_view(s, s.camera, root @ Vector((x * .1, y * .1, z * .1))); return [round(v.x * s.render.resolution_x, 1), round((1 - v.y) * s.render.resolution_y, 1)]
    (cx, cy), wide, size = CAMERAS[name]
    measure[name] = dict(px_per_mm=round(size[0] / wide * PX / 10, 3), ring={k: px(*v) for k, v in dict(left=(-12.9, 0, 0), right=(12.9, 0, 0), top=(0, 12.9, 0), bottom=(0, -12.9, 0), centre=(0, 0, 0), wire=(.25, 31.2, 0)).items()},
                         ear=dict(top=[(1445 - cx) * size[0] / wide, (1223 - cy) * size[0] / wide], bottom=[(1310 - cx) * size[0] / wide, (1577 - cy) * size[0] / wide], hole=[(HOLE[0] - cx) * size[0] / wide, (HOLE[1] - cy) * size[0] / wide]))
(OUT / 'measure.json').write_text(json.dumps(measure, indent=1)); print('rendered measure', json.dumps(measure), flush=True)
def keep(file):
    """Save the scene as a .blend to look at: the painting on its relief, the earring on the ear, the lamps and cameras."""
    t = material.node_tree; im = t.nodes.new('ShaderNodeTexImage'); im.image = bpy.data.images.load(str(Path('store/ads/painting.jpg').resolve())); im.extension = 'EXTEND'
    t.links.new(im.outputs[0], t.nodes['Principled BSDF'].inputs['Base Color'])
    s = bpy.data.scenes['ad-story']; bpy.context.window.scene = s
    s['glow'], s['led'] = g['LED_REFERENCE'] * .12, [1., .024, .012]
    for other in list(bpy.data.scenes):
        if other != s: bpy.data.scenes.remove(other)
    s.name = 'HALO-90 painted portrait'; s.render.filepath = '//'; s.render.film_transparent = False
    s.render.image_settings.file_format = 'PNG'
    bpy.data.orphans_purge(do_recursive=True); bpy.ops.file.pack_all()
    for i in bpy.data.images: i.filepath = i.filepath_raw = '//' + Path(i.filepath.replace('\\', '/')).name
    for screen in bpy.data.screens:
        for area in screen.areas:
            if area.type == 'VIEW_3D': area.spaces[0].shading.type = 'MATERIAL'; area.spaces[0].region_3d.view_perspective = 'CAMERA'; area.spaces[0].clip_end = 1000
    bpy.ops.wm.save_as_mainfile(filepath=str(Path(file).resolve()), compress=True); print('rendered', file, len(s.objects), 'objects', flush=True)

for a in ARGV:
    if a.startswith('--save='): keep(a[7:])
if '--build-only' not in ARGV:
    for name in CAMERAS:
        if name in REEL and name not in ARGV: continue
        if any(a in CAMERAS for a in ARGV) and name not in ARGV: continue
        passes(bpy.data.scenes[f'ad-{name}'], head, material)
