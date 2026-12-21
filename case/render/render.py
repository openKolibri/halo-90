"""Build halo-90.blend from the SolidCraft assembly and the KiCad board, and render it.

Run case/solidcraft/assembly.py first; it writes the meshes and placements this reads.
    blender -b --factory-startup -P render.py                   build the file, render every shot
    blender -b --factory-startup -P render.py -- earring-front  just the named shots
    ... -- --draft                                              small and quick, into generated/
    ... -- --build-only                                         only write halo-90.blend

One Blender unit is 1 cm. Each shot is its own scene in the file and shares its materials
and meshes with the others. Change colours in MATERIALS and cameras in the shot functions.
"""
import json, math, struct, sys
from pathlib import Path
import bmesh, bpy
from mathutils import Matrix, Vector, Euler
from mathutils.bvhtree import BVHTree

HERE = Path(__file__).resolve().parent
DATA = HERE.parent / 'solidcraft/generated'
ARGS = sys.argv[sys.argv.index('--') + 1:] if '--' in sys.argv else []
DRAFT = '--draft' in ARGS
CM = 0.1                                            # millimetres to Blender units
PLACEMENTS = json.loads((DATA / 'placements.json').read_text())

bpy.ops.wm.read_factory_settings(use_empty=True)

# ---------------------------------------------------------------- materials

def principled(name, colour, rough=.5, metal=0., **inputs):
    m = bpy.data.materials.new(name)
    m.use_nodes = True
    b = m.node_tree.nodes['Principled BSDF']
    b.inputs['Base Color'].default_value = (*colour, 1)
    b.inputs['Roughness'].default_value = rough
    b.inputs['Metallic'].default_value = metal
    for key, value in inputs.items():
        b.inputs[key.replace('_', ' ')].default_value = value
    return m

def node(m, kind, **settings):
    n = m.node_tree.nodes.new(kind)
    for k, v in settings.items(): setattr(n, k, v)
    return n

def printed(name, colour, layer=.2, **inputs):
    """FDM plastic: a slight glow inside, and ridges every layer along the part's own Z."""
    m = principled(name, colour, .42, Subsurface_Weight=.15, Subsurface_Scale=.05, Specular_IOR_Level=.45, **inputs)
    t, link = m.node_tree, m.node_tree.links.new
    coords, split = node(m, 'ShaderNodeTexCoord'), node(m, 'ShaderNodeSeparateXYZ')
    phase = node(m, 'ShaderNodeMath', operation='MULTIPLY')
    phase.inputs[1].default_value = 2 * math.pi / (layer * CM)
    wave, bump = node(m, 'ShaderNodeMath', operation='SINE'), node(m, 'ShaderNodeBump')
    bump.inputs['Strength'].default_value = .35
    bump.inputs['Distance'].default_value = .02 * CM
    link(coords.outputs['Object'], split.inputs[0])
    link(split.outputs['Z'], phase.inputs[0])
    link(phase.outputs[0], wave.inputs[0])
    link(wave.outputs[0], bump.inputs['Height'])
    link(bump.outputs[0], t.nodes['Principled BSDF'].inputs['Normal'])
    return m

def see_through(name, colour, finish='frosted', density=6.):
    """Tinted see-through plastic. The tint is in the volume, so thick parts look deeper, as they do in real plastic.

    colour is the light that gets through (0 to 1). finish is 'clear' (polished, moulded), 'frosted' (moulded with
    a satin inside) or 'printed' (hazy, with a ridge at every 0.2 mm layer).
    """
    rough, milk = dict(clear=(.02, 0.), frosted=(.14, .24), printed=(.30, .30))[finish]
    m = printed(name, (1, 1, 1)) if finish == 'printed' else principled(name, (1, 1, 1))
    t, link = m.node_tree, m.node_tree.links.new
    body, out = t.nodes['Principled BSDF'], t.nodes['Material Output']
    for key, value in {'Subsurface Weight': 0, 'Transmission Weight': 1, 'IOR': 1.5, 'Roughness': rough, 'Specular IOR Level': .5}.items():
        body.inputs[key].default_value = value
    haze, mix = node(m, 'ShaderNodeBsdfTranslucent'), node(m, 'ShaderNodeMixShader')
    haze.inputs['Color'].default_value = (*[.35 + .65 * c for c in colour], 1)
    mix.inputs[0].default_value = milk
    link(body.outputs[0], mix.inputs[1])
    link(haze.outputs[0], mix.inputs[2])
    # Lamps shine straight through instead of being bent. That gives tinted shadows without noisy caustics.
    ray, gate, through = node(m, 'ShaderNodeLightPath'), node(m, 'ShaderNodeMixShader'), node(m, 'ShaderNodeBsdfTransparent')
    through.inputs[0].default_value = (*[1 - .6 * milk] * 3, 1)
    link(ray.outputs['Is Shadow Ray'], gate.inputs[0])
    link(mix.outputs[0], gate.inputs[1])
    link(through.outputs[0], gate.inputs[2])
    link(gate.outputs[0], out.inputs['Surface'])
    tint = node(m, 'ShaderNodeVolumeAbsorption')
    tint.inputs['Color'].default_value, tint.inputs['Density'].default_value = (*colour, 1), density
    link(tint.outputs[0], out.inputs['Volume'])
    return m

def soldermask(name, colour):
    """Glossy lacquer. The bevel softens the step where it runs over a track."""
    m = principled(name, colour, .33, Coat_Weight=.35, Coat_Roughness=.12)
    bevel = node(m, 'ShaderNodeBevel', samples=6)
    bevel.inputs['Radius'].default_value = .03 * CM
    m.node_tree.links.new(bevel.outputs[0], m.node_tree.nodes['Principled BSDF'].inputs['Normal'])
    return m

def lit(m, share):
    """Red light, scaled by each LED's "level" property and by the shot's "glow" property."""
    m.node_tree.nodes['Principled BSDF'].inputs['Emission Color'].default_value = (1, .022, .010, 1)
    info, shot = node(m, 'ShaderNodeAttribute', attribute_type='OBJECT', attribute_name='level'), node(m, 'ShaderNodeAttribute', attribute_type='VIEW_LAYER', attribute_name='glow')
    mix = node(m, 'ShaderNodeMath', operation='MULTIPLY')
    link = m.node_tree.links.new
    link(info.outputs['Fac'], mix.inputs[0])
    link(shot.outputs['Fac'], mix.inputs[1])
    scale = node(m, 'ShaderNodeMath', operation='MULTIPLY')
    scale.inputs[1].default_value = share
    link(mix.outputs[0], scale.inputs[0])
    link(scale.outputs[0], m.node_tree.nodes['Principled BSDF'].inputs['Emission Strength'])
    return m

GOLD, STEEL, NICKEL = (1., .72, .34), (.62, .61, .59), (.70, .68, .64)
MATERIALS = dict(
    mask=soldermask('Solder mask, black', (.008, .009, .010)),
    mask_copper=soldermask('Solder mask over copper', (.018, .017, .016)),
    laminate=principled('FR4 edge', (.30, .25, .13), .7),
    finish=principled('Gold pad finish', (1., .70, .30), .28, 1.),
    silk=principled('Silkscreen', (.82, .82, .80), .6),
    case_lid=printed('PLA blue', (.02, .13, .62)),
    case_tray=printed('PLA magenta', (.58, .012, .13)),
    hoop=printed('PLA white', (.78, .77, .74)),
    tool_base=printed('PLA charcoal', (.035, .038, .045)),
    tool_top=printed('PLA orange', (.85, .20, .02)),
    cover=printed('PETG white', (.80, .79, .77)),
    ejector=printed('PETG coral', (.72, .10, .06)),
    resin=principled('Clear resin', (.90, .94, .97), .15, Transmission_Weight=.9, IOR=1.5),
    wire=principled('Gold plate', GOLD, .16, 1.),
    cell=principled('Cell, stainless', STEEL, .27, 1.),
    holder=principled('Holder, tinned steel', NICKEL, .22, 1.),
    magnet=principled('Magnet, nickel', NICKEL, .12, 1.),
    rod=principled('Display rod', (.30, .31, .33), .3, 1.),
    die=lit(principled('LED die', (.5, .02, .02), .4), 4),
    # The epoxy scatters, so a lit LED glows across its whole lens and not just at the die.
    led_lens=lit(principled('LED epoxy', (.95, .93, .88), .22, Transmission_Weight=.8, IOR=1.52), 1),
    led_body=principled('LED body', (.80, .78, .70), .5),
    solder=principled('Tin', (.72, .72, .74), .3, 1.),
    epoxy=principled('Chip epoxy', (.016, .016, .018), .55),
    lid=principled('Microphone lid', (.45, .45, .47), .3, 1.),
    mark=principled('Chip marking', (.6, .6, .6), .6),
    ceramic=principled('Capacitor ceramic', (.36, .22, .12), .5),
    petg_black=printed('PETG black', (.010, .010, .012)),
    gunmetal=principled('Gunmetal chain', (.05, .05, .055), .28, 1.),
    black_oxide=principled('Black oxide screw', (.035, .035, .04), .38, 1.),
)
PART_MATERIAL = dict(glueEarring='hoop', gluePendant='hoop', gluePendantPetal='hoop', glueNecklace='hoop', backCoverPendant='cover', caseTop='case_lid', caseBottom='case_tray', earringHoop='hoop', backCover='cover', ejector='ejector', alignBase='tool_base',
                     alignTop='tool_top', cell='cell', magnet5='magnet', magnet2='magnet', earwire='wire', lever='wire', rivet='wire')

# See-through plastics to try on the case: the light each one lets through, and how strongly it is tinted.
CASE_COLOURS = {
    'Teal': ((.08, .80, .84), 2.8), 'Blueberry': ((.12, .42, .98), 2.8), 'Grape': ((.60, .24, .90), 2.8),
    'Strawberry': ((.98, .20, .40), 2.8), 'Tangerine': ((1., .58, .08), 2.8), 'Lime': ((.74, .96, .10), 2.8),
    'Console green': ((.12, .88, .20), 3.2), 'Smoke': ((.46, .47, .50), 2.8), 'Crystal': ((.95, .98, .99), 1.5),
}

# ---------------------------------------------------------------- meshes

def import_glb(path):
    before = set(bpy.data.objects)
    bpy.ops.import_scene.gltf(filepath=str(path))
    return [o for o in bpy.data.objects if o not in before]

def part_mesh(name):
    """One mesh per part, in the part's own axes and in centimetres."""
    objects = import_glb(DATA / f'parts/{name}.glb')
    (source,) = [o for o in objects if o.type == 'MESH']
    mesh = source.data
    mesh.transform(Matrix.Scale(100, 4) @ source.matrix_world)
    mesh.name = name
    mesh.materials.clear()
    mesh.materials.append(MATERIALS[PART_MATERIAL[name]])
    for o in objects: bpy.data.objects.remove(o)
    return mesh

def round_rim(mesh, radius):
    """KiCad writes the board outline as about 30 straight edges. Split them and put them back on the circle."""
    b = bmesh.new()
    b.from_mesh(mesh)
    for v in b.verts:       # some points sit part way along a straight edge, up to 0.07 mm inside the circle
        if v.co.xy.length > radius - .008: v.co.xy = v.co.xy.normalized() * radius
    on = lambda v: abs(v.co.xy.length - radius) < 1e-5
    edges = [e for e in b.edges if all(map(on, e.verts)) and e.calc_length() < .5 and abs(e.verts[0].co.z - e.verts[1].co.z) < 1e-5]
    made = bmesh.ops.subdivide_edges(b, edges=edges, cuts=15)['geom_inner']
    for v in made:
        if isinstance(v, bmesh.types.BMVert): v.co.xy = v.co.xy.normalized() * radius
    b.to_mesh(mesh)
    b.free()
    if 'custom_normal' in mesh.attributes: mesh.attributes.remove(mesh.attributes['custom_normal'])

def colour_of(material):
    return material.node_tree.nodes['Principled BSDF'].inputs['Base Color'].default_value[:]

def comet(x, y):
    """Light level for an LED: brightest at the lowest one, with a tail trailing round the ring."""
    behind = (math.atan2(y, x) + math.pi / 2 - .12) % (2 * math.pi)
    return math.exp(-behind / .95) + .004

def board_collection(name='KiCad board', path=DATA / 'board.glb'):
    """The KiCad board, with its mask draped over the copper instead of floating above it."""
    board = bpy.data.collections.new(name)
    objects = import_glb(path)
    bpy.context.view_layer.update()
    world = {o: Matrix.Scale(100, 4) @ o.matrix_world for o in objects}
    owner = {}
    for o in objects:
        p = o
        while p.parent and p.parent.parent: p = p.parent
        owner[o] = p.name
    meshes = [o for o in objects if o.type == 'MESH']
    layers = {}
    for o in meshes:
        if not o.parent or not o.parent.parent:     # the board's own layers, told apart by height and place in the file
            layers[int(o.name.split(':')[-1].rstrip(']'))] = o
    keys = ['copper', 'pads', 'vias', 'silk_top', 'silk_bottom', 'mask_top', 'mask_bottom', 'body']
    layer = dict(zip(keys, [layers[k] for k in sorted(layers)]))
    if len(layers) != len(keys): raise SystemExit(f'KiCad wrote {len(layers)} board layers, not {len(keys)}; check the export options')
    trees = {}
    for side in ['mask_top', 'mask_bottom']:
        o = layer[side]
        trees[side] = BVHTree.FromPolygons([world[o] @ v.co for v in o.data.vertices], [p.vertices[:] for p in o.data.polygons])

    def covered(point, up):
        tree = trees['mask_top' if up else 'mask_bottom']
        return tree.ray_cast(Vector((point.x, point.y, 1 if up else -1)), Vector((0, 0, -1 if up else 1)))[0] is not None

    for key, o in layer.items():
        if key.startswith('mask'): continue
        mesh = o.data.copy()
        mesh.transform(world[o])
        mesh.name = f'board {key}'
        mesh.materials.clear()
        if key.startswith('silk'):
            mesh.materials.append(MATERIALS['silk'])
            mesh.transform(Matrix.Translation((0, 0, -.0026 if key == 'silk_top' else .0026)))
        elif key == 'body':
            round_rim(mesh, 12 * CM)
            for m in ['mask', 'laminate']: mesh.materials.append(MATERIALS[m])
            for p in mesh.polygons: p.material_index = 0 if abs(p.normal.z) > .5 else 1
        else:
            for m in ['mask_copper', 'finish']: mesh.materials.append(MATERIALS[m])
            for p in mesh.polygons:
                side = p.center.z > .0355
                p.material_index = 0 if key == 'copper' or covered(p.center, side) else 1
        board.objects.link(bpy.data.objects.new(f'board {key}', mesh))

    cache = {}
    for o in meshes:
        if o in layer.values(): continue
        ref = owner[o]
        if o.data not in cache:
            mesh = cache[o.data] = o.data.copy()
            top = [max((mesh.vertices[v].co.y for p in mesh.polygons if p.material_index == i for v in p.vertices), default=-1)
                   for i in range(len(mesh.materials))]
            if ref.startswith('D'):     # lift the lens 5 um off the body; faces in the same plane render as blotches
                lens = {v for p in mesh.polygons if top[p.material_index] == max(top) for v in p.vertices}
                low = min(mesh.vertices[v].co.y for v in lens)
                for v in lens:
                    if mesh.vertices[v].co.y < low + 1e-6: mesh.vertices[v].co.y += 5e-6
            for i, slot in enumerate(list(mesh.materials)):
                r, g, b, a = colour_of(slot)
                if ref.startswith('D'):
                    key = 'led_lens' if top[i] == max(top) else 'die' if r > .6 and g < .1 else 'led_body' if r > .5 else 'mark'
                elif ref.startswith('BT'): key = 'holder'
                elif ref == 'Q1': key = 'resin' if b > .6 else 'finish' if r - b > .5 else 'led_body' if r > .5 else 'epoxy'
                elif o.name.startswith('housing'): key = 'lid'
                elif 'port_' in o.name: key = 'finish' if 'ring' in o.name else 'epoxy'
                elif max(r, g, b) < .12: key = 'epoxy'
                elif 'pin1' in o.name or min(r, g, b) > .95: key = 'mark' if 'pin1' in o.name else 'solder'
                elif ref.startswith('C') and r - b > .1: key = 'ceramic'
                elif r - b > .2: key = 'finish'
                elif min(r, g, b) > .35: key = 'solder'
                else: key = 'epoxy'
                mesh.materials[i] = MATERIALS[key]
        n = bpy.data.objects.new(f'{ref} {o.name.split(".")[0]}', cache[o.data])
        n.matrix_world = world[o]
        if ref.startswith('D'):
            n['level'] = comet(*world[o].translation[:2])
        board.objects.link(n)
    for o in objects: bpy.data.objects.remove(o)
    return board

def concept_board(option):
    """A board from pcb/led-study.py. It has no tracks to its LEDs. The LEDs are the 0402 model scaled to the 0201 body."""
    board = board_collection(f'Concept board, {option} LEDs', DATA / f'led-study/board-{option}.glb')
    model = [o for o in BOARD.objects if o.name.split()[0] == 'D1']
    home = Matrix.Translation((0, -1.1, 0)) @ Matrix.Rotation(-math.pi / 2, 4, 'Z')      # where D1 sits and which way it points
    for x, y, a in json.loads((DATA / f'led-study/leds-{option}.json').read_text()):
        to = Matrix.Translation((x * CM, y * CM, 0)) @ Matrix.Rotation(math.radians(a), 4, 'Z')
        top = Matrix.Translation((0, 0, .0845))
        size = top @ Matrix.Diagonal((.65, .70, .65, 1)) @ top.inverted()
        for o in model:
            n = bpy.data.objects.new(f'{option} {o.name}', o.data)
            n.matrix_world = to @ size @ home.inverted() @ o.matrix_world
            n['level'] = comet(x, y)
            board.objects.link(n)
    return board

def pressed(mesh, travel):
    """The ejector with its button pushed up by `travel` mm: the arm bends evenly from the clip to the head."""
    bent = mesh.copy()
    bent.name = f'{mesh.name} pressed'
    line = [(11.4, -2.6), (11.37, -4.28), (10.73, -6.15), (9.52, -8.18), (7.69, -9.73), (5.6, -10.87)]
    path = [Vector(a).lerp(Vector(b), i / 12) for a, b in zip(line, line[1:]) for i in range(12)]
    step = travel / sum(c.x for c in path)
    for v in bent.vertices:
        p = Vector((v.co.x, v.co.y)) / CM
        near = min(range(len(path)), key=lambda i: (path[i] - p).length)
        if p.y > path[0].y: continue
        if p.x < line[-1][0]: near = len(path)
        for c in reversed(path[:near]):
            d, turn = p - c, Matrix.Rotation(-step, 2)
            p = c + turn @ d
        v.co.x, v.co.y = p.x * CM, p.y * CM
    return bent

MESHES = {name: part_mesh(name) for name in PART_MATERIAL}
MESHES['ejector pressed'] = pressed(MESHES['ejector'], 3)
BOARD = board_collection()

# ---------------------------------------------------------------- scenes

def add(scene, assembly, root=Matrix(), move={}, turn={}, skip=(), swap={}, board=None):
    """Put an assembly in a scene. `move` shifts parts in the assembly's own axes, in mm, for exploded views.
    `swap` shows another mesh for a part, and `board` another board."""
    seen, made = {}, []
    for p in PLACEMENTS:
        if p['assembly'] != assembly: continue
        name = p['part']
        seen[name] = seen.get(name, 0) + 1
        if name in skip or f'{name}:{seen[name]}' in skip: continue
        m = Matrix(p['matrix'])
        offset = move.get(f'{name}:{seen[name]}', move.get(name, (0, 0, 0)))
        m = Matrix.Translation(offset) @ turn.get(f'{name}:{seen[name]}', turn.get(name, Matrix())) @ m
        m.translation *= CM
        if name == 'board':
            o = bpy.data.objects.new(f'{assembly} board', None)
            o.instance_type, o.instance_collection = 'COLLECTION', board or BOARD
            o.empty_display_size = .2
        else:
            o = bpy.data.objects.new(f'{assembly} {name}', MESHES[swap.get(name, name)])
        o.matrix_world = root @ m
        scene.collection.objects.link(o)
        made.append(o)
    return made

def aim(o, target):
    o.rotation_euler = (Vector(target) - o.location).to_track_quat('-Z', 'Y').to_euler()

def area(scene, name, at, target, size, power, colour=(1, 1, 1)):
    light = bpy.data.lights.new(name, 'AREA')
    light.shape, light.size, light.size_y, light.energy, light.color = 'RECTANGLE', *size, power, colour
    o = bpy.data.objects.new(name, light)
    o.location = at
    aim(o, target)
    scene.collection.objects.link(o)
    return o

def world():
    w = bpy.data.worlds.get('Studio')
    if w: return w
    w = bpy.data.worlds.new('Studio')
    w.use_nodes = True
    path = Path(bpy.utils.resource_path('LOCAL')) / 'datafiles/studiolights/world/studio.exr'
    tex = w.node_tree.nodes.new('ShaderNodeTexEnvironment')
    tex.image = bpy.data.images.load(str(path))
    tex.image.pack()
    back = w.node_tree.nodes['Background']
    back.inputs['Strength'].default_value = .4
    w.node_tree.links.new(tex.outputs[0], back.inputs[0])
    return w

def backdrop(scene, floor, colour, depth=14, vertical=True):
    """A seamless paper sweep: floor at height `floor`, curving up behind the subject."""
    r, pts = 8, [(-60, floor)]
    pts += [(depth - r + r * math.sin(a), floor + r - r * math.cos(a)) for a in [i * math.pi / 48 for i in range(25)]] if vertical else [(60, floor)]
    if vertical: pts.append((depth, floor + 60))
    verts = [(x, y, z) for x in (-80, 80) for y, z in pts]
    n = len(pts)
    mesh = bpy.data.meshes.new('Backdrop')
    mesh.from_pydata(verts, [], [(i, i + 1, n + i + 1, n + i) for i in range(n - 1)])
    for p in mesh.polygons: p.use_smooth = True
    mesh.materials.append(principled(f'Paper {scene.name}', colour, .75))
    o = bpy.data.objects.new('Backdrop', mesh)
    scene.collection.objects.link(o)

def shot(name, at, target, lens=85, size=(2000, 1500), fstop=None, glow=0., exposure=0.):
    scene = bpy.data.scenes.new(name)
    scene.unit_settings.scale_length = .01
    scene.unit_settings.length_unit = 'MILLIMETERS'
    scene.world = world()
    cam = bpy.data.cameras.new(name)
    cam.lens, cam.clip_end = lens, 500
    o = bpy.data.objects.new(f'Camera {name}', cam)
    o.location = at
    aim(o, target)
    if fstop:
        cam.dof.use_dof, cam.dof.aperture_fstop = True, fstop
        cam.dof.focus_distance = (Vector(target) - Vector(at)).length
    scene.collection.objects.link(o)
    scene.camera = o
    scene['glow'] = glow
    scene.render.engine = 'CYCLES'
    scene.cycles.samples = 64 if DRAFT else 256
    scene.cycles.use_denoising = True
    scene.cycles.max_bounces, scene.cycles.transmission_bounces = 14, 12
    scene.cycles.sample_clamp_indirect = 8
    scene.render.resolution_x, scene.render.resolution_y = size
    scene.render.resolution_percentage = 45 if DRAFT else 100
    scene.render.image_settings.file_format = 'JPEG'
    scene.render.image_settings.quality = 92
    scene.render.use_stamp_filename = False              # or the picture carries this computer's path
    scene.view_settings.view_transform = 'AgX'
    scene.view_settings.look = 'AgX - Medium High Contrast'
    scene.view_settings.exposure = exposure
    return scene

def softboxes(scene, target=(0, 0, 0), level=1.):
    t = Vector(target)
    area(scene, 'Key softbox', t + Vector((-9, -11, 12)), t, (9, 9), 2300 * level, (1, .97, .93))
    area(scene, 'Fill card', t + Vector((13, -9, 3)), t, (10, 12), 420 * level, (.90, .95, 1))
    area(scene, 'Rim strip', t + Vector((7, 9, 10)), t, (2.5, 12), 1300 * level)

UPRIGHT = Matrix.Rotation(math.pi / 2, 4, 'X')      # an assembly's Y is up when worn; its LEDs then face -Y

def spin(degrees, at=(0, 0, 0)):
    return Matrix.Translation(at) @ Matrix.Rotation(math.radians(degrees), 4, 'Z') @ UPRIGHT

def rod(scene, height, depth=0):
    """The bar the earrings hang from, through the top of the wire loop."""
    mesh = bpy.data.meshes.get('Rod')
    if not mesh:
        bpy.ops.mesh.primitive_cylinder_add(vertices=96, radius=.07, depth=60)
        mesh = bpy.context.object.data
        mesh.name = 'Rod'
        bpy.data.objects.remove(bpy.context.object)
        mesh.materials.append(MATERIALS['rod'])
        for p in mesh.polygons: p.use_smooth = len(p.vertices) == 4
    o = bpy.data.objects.new('Rod', mesh)
    o.matrix_world = Matrix.Translation((0, depth, height)) @ Matrix.Rotation(math.pi / 2, 4, 'Y')
    scene.collection.objects.link(o)

def earring_front():
    s = shot('earring-front', (-3.4, -15.5, 1.5), (0, 0, .85), 92, (1500, 1900), 8, glow=7)
    add(s, 'earring-hoop', spin(0))
    rod(s, 3.0)
    backdrop(s, -14, (.045, .05, .06), 16)
    softboxes(s, (0, 0, .7), .3)

def earring_pair():
    s = shot('earring-front-and-back', (0, -20, 1.2), (0, 0, .85), 96, (2000, 1500), 11)
    add(s, 'earring-hoop', spin(-18, (-1.75, 0, 0)))
    add(s, 'earring-hoop', spin(205, (1.75, 0, 0)))
    backdrop(s, -14, (.52, .50, .47), 12)
    softboxes(s, (0, 0, .6))

def earring_cover():
    s = shot('earring-cover', (0, -20, 1.2), (0, 0, .85), 96, (2000, 1500), 11, glow=2)
    add(s, 'earring-cover', spin(-20, (-1.75, 0, 0)))
    add(s, 'earring-cover', spin(205, (1.75, 0, 0)))
    backdrop(s, -14, (.30, .33, .37), 12)
    softboxes(s, (0, 0, .6), .8)

def tipped(degrees):
    """The cell tipped about its lower edge, as it passes under the front ring."""
    return Matrix.Translation((0, -10.55, 0)) @ Matrix.Rotation(math.radians(-degrees), 4, 'X') @ Matrix.Translation((0, 10.55, 0))

def cover_battery():
    """Seen from the back: the button pressed, then the cell sliding out."""
    s = shot('cover-battery', (-3.5, -19, 6.5), (0, 0, .35), 92, (2000, 1500), 14)
    wire = ('earwire', 'lever', 'rivet')
    add(s, 'earring-cover', spin(180, (-1.75, 0, 0)), move=dict(cell=(0, 3, 0)), turn=dict(cell=tipped(.5)), skip=wire, swap=dict(ejector='ejector pressed'))
    add(s, 'earring-cover', spin(180, (1.75, 0, 0)), move=dict(cell=(0, 12, -.15)), turn=dict(cell=tipped(5)), skip=wire)
    backdrop(s, -14, (.30, .33, .37), 12)
    softboxes(s, (0, 0, .6), .8)

def cover_inside():
    """The two printed parts from behind, with the ejector drawn back out of its slot."""
    s = shot('cover-inside', (-5.5, -11.5, 12.5), (0, .1, .45), 110, (2000, 1500))
    over = Matrix.Translation((0, 0, .14)) @ Matrix.Rotation(math.radians(15), 4, 'Z') @ Matrix.Rotation(math.pi, 4, 'Y')
    add(s, 'earring-cover', over, move=dict(ejector=(0, 0, -7)), skip=('board', 'cell', 'earwire', 'lever', 'rivet'))
    backdrop(s, 0, (.10, .11, .13), vertical=False)
    softboxes(s, (0, 0, .2), .45)

def leds_concept():
    """156 LEDs in two rings, in the back cover. A concept from pcb/led-study.py."""
    s = shot('leds-0201-concept', (-3.4, -15.5, 1.5), (0, 0, .85), 92, (1500, 1900), 8, glow=9)
    add(s, 'earring-cover', spin(0), board=concept('156'))
    rod(s, 3.0)
    backdrop(s, -14, (.045, .05, .06), 16)
    softboxes(s, (0, 0, .7), .3)

def leds_compare():
    """Today's 90 LEDs beside 132 and 156 of the 0201 size."""
    s = shot('leds-0201-compare', (0, -3.4, 22.5), (0, 0, 0), 96, (2400, 1000), glow=3)
    for x, board in [(-2.75, None), (0, concept('132')), (2.75, concept('156'))]:
        add(s, 'earring-hoop', Matrix.Translation((x, 0, 0)), skip=('earringHoop', 'cell', 'earwire', 'lever', 'rivet'), board=board)
    backdrop(s, -.46, (.30, .31, .33), vertical=False)
    softboxes(s, (0, 0, 0), .4)

def tinted_case(colour, finish):
    """The case's two meshes in a see-through plastic, as a `swap` for add()."""
    swap = {}
    for part in ['caseTop', 'caseBottom']:
        key = swap[part] = f'{part} {colour} {finish}'
        if key not in MESHES:
            name = f'{colour}, {finish}'
            light, density = CASE_COLOURS[colour]
            mesh = MESHES[key] = MESHES[part].copy()
            mesh.name = key
            mesh.materials.clear()
            mesh.materials.append(bpy.data.materials.get(name) or see_through(name, light, finish, density))
    return swap

def see_through_shot(name, *args, **kwargs):
    s = shot(name, *args, exposure=.5, **kwargs)
    # Plain grey surroundings: the studio photo's lamps would be mirrored in the flat lid and hide what is inside.
    s.world = bpy.data.worlds.get('Plain')
    if not s.world:
        s.world = bpy.data.worlds.new('Plain')
        s.world.use_nodes = True
        back = s.world.node_tree.nodes['Background']
        back.inputs[0].default_value, back.inputs[1].default_value = (.62, .65, .68, 1), .42
    s.cycles.max_bounces, s.cycles.transmission_bounces, s.cycles.transparent_max_bounces = 32, 28, 32
    s.cycles.samples = 64 if DRAFT else 400
    return s

def soft_light(scene, target, level, spread=1.):
    """Softboxes that light the plastic but are not mirrored in its flat lid. One low strip is left to catch the bevels.
    `spread` moves them out and enlarges them for a wide scene."""
    t = Vector(target)
    softboxes(scene, target, level)
    for o in scene.objects:
        if o.type != 'LIGHT': continue
        o.location = t + (o.location - t) * spread
        o.data.size, o.data.size_y, o.data.energy = o.data.size * spread, o.data.size_y * spread, o.data.energy * spread ** 2
        o.visible_glossy = o.visible_transmission = False
    area(scene, 'Highlight strip', t + Vector((-9, 22, 4)) * spread, t, (30 * spread, 2 * spread), 260 * level * spread ** 2)
    for o in scene.objects:
        if o.type == 'LIGHT': o.visible_camera = False

def label(scene, text, at, size=.42):
    """Lettering lying on the table."""
    curve = bpy.data.curves.new(f'Label {text}', 'FONT')
    curve.body, curve.size, curve.align_x = text, size, 'CENTER'
    curve.materials.append(bpy.data.materials.get('Lettering') or principled('Lettering', (.05, .055, .06), .7))
    o = bpy.data.objects.new(f'Label {text}', curve)
    o.location = at
    scene.collection.objects.link(o)

LYING = Matrix.Rotation(math.pi / 2, 4, 'Z')        # the case's long side from left to right

def case_colours():
    """The closed case in every colour, frosted, with the earrings showing through."""
    s = see_through_shot('case-translucent-colours', (0, -24, 43), (0, -.55, 0), 63, (2400, 1600))
    for i, colour in enumerate(CASE_COLOURS):
        x, y = (i % 3 - 1) * 8.7, (1 - i // 3) * 5.7
        add(s, 'storage-case', Matrix.Translation((x, y, 0)) @ LYING, swap=tinted_case(colour, 'frosted'))
        label(s, colour, (x, y - 2.72, .005))
    backdrop(s, 0, (.80, .80, .79), 30)
    soft_light(s, (0, 0, 0), .9, 2)

def case_finishes():
    """One colour as polished, satin and 3D-printed plastic."""
    s = see_through_shot('case-translucent-finishes', (0, -24, 27), (0, -.5, .3), 49, (2400, 800))
    for x, finish, text in [(-8.4, 'clear', 'Clear'), (0, 'frosted', 'Frosted'), (8.4, 'printed', '3D printed')]:
        add(s, 'storage-case', Matrix.Translation((x, 0, 0)) @ LYING, swap=tinted_case('Teal', finish))
        label(s, text, (x, -2.85, .005))
    backdrop(s, 0, (.80, .80, .79), 26)
    soft_light(s, (0, 0, 0), .8, 1.6)

def case_green():
    """Closed, in clear green: the earrings and magnets show inside."""
    s = see_through_shot('case-translucent-green', (-8, -15, 13.5), (0, 0, .75), 80, (2000, 1500), 16)
    add(s, 'storage-case', Matrix.Rotation(math.radians(62), 4, 'Z'), swap=tinted_case('Console green', 'clear'))
    backdrop(s, 0, (.74, .75, .75), 24)
    soft_light(s, (0, 0, .8), 1.1)
    back = area(s, 'Back light', (2, 14, 7), (0, 0, .8), (12, 5), 1500)
    back.visible_glossy = back.visible_transmission = back.visible_camera = False

def case_teal():
    """Open, in frosted teal. The lid's magnets are away, so the earrings are awake."""
    s = see_through_shot('case-translucent-teal', (-9.5, -15.5, 14.5), (-.1, .1, .5), 72, (2000, 1500), 14, glow=3)
    swap = tinted_case('Teal', 'frosted')
    tray = Matrix.Translation((-2.5, 0, 0)) @ Matrix.Rotation(math.radians(8), 4, 'Z')
    add(s, 'storage-case', tray, skip=('magnet5:2', 'magnet5:4', 'magnet2', 'caseTop'), swap=swap)
    over = Matrix.Translation((2.9, .4, 1.64)) @ Matrix.Rotation(math.radians(-10), 4, 'Z') @ Matrix.Rotation(math.pi, 4, 'Y')
    add(s, 'storage-case', over, skip=('caseBottom', 'magnet5:1', 'magnet5:3', 'board', 'earringHoop', 'cell', 'earwire', 'lever', 'rivet'), swap=swap)
    backdrop(s, 0, (.74, .74, .73), 26)
    soft_light(s, (0, 0, .8), .95)

def wearables():
    """The holders to try out: the same board in each, lying on a table."""
    s = shot('wearables', (0, -9, 28), (0, -.1, 0), 76, (2400, 1700), glow=3)
    holders = [('glueEarring', 'Glue-on earring'), ('gluePendant', 'Glue-on pendant'), ('gluePendantPetal', 'Petal pendant'),
               ('glueNecklace', 'Two-eye necklace'), ('backCoverPendant', 'Snap-on pendant'), ('earringHoop', 'Snap-on hoop')]
    for i, (part, text) in enumerate(holders):
        x, y = (i % 3 - 1) * 3.9, (2.25, -2.3)[i // 3]
        add(s, 'earring-hoop', Matrix.Translation((x, y, .46)), skip=('earwire', 'lever', 'rivet'), swap=dict(earringHoop=part))
        label(s, text, (x, y - 1.95, .005), .28)
    backdrop(s, 0, (.50, .50, .50), 20)
    soft_light(s, (0, 0, .4), 1.0, 1.4)

def attachment(name='attachment-test', rows=(range(1, 6), range(6, 11), range(11, 14)), shift=0):
    """The numbered test holders, laid out as on the printed plate."""
    s = shot(name, (0, -12, 34), (0, -.3, 0), 62, (2400, 1700 if len(rows) > 2 else 1200))
    for i, row in enumerate(rows):
        for k, number in enumerate(row):
            path = DATA / f'attachment/{number}.stl'
            if not path.exists(): continue               # made by solidcraft/attachment.py
            before = set(bpy.data.objects)
            bpy.ops.wm.stl_import(filepath=str(path))
            (o,) = set(bpy.data.objects) - before
            for c in list(o.users_collection): c.objects.unlink(o)
            s.collection.objects.link(o)
            o.data.transform(Matrix.Scale(CM, 4))
            o.data.materials.clear()
            o.data.materials.append(MATERIALS['ejector'])
            o.matrix_world = Matrix.Translation(((k - (len(row) - 1) / 2) * 3.6, 3.75 - shift - 3.95 * i - (.6 if i == 2 and number != 12 else 0), 0))
    backdrop(s, 0, (.42, .42, .42), 26)
    soft_light(s, (0, 0, 0), .9, 1.8)

def attachment_second(): attachment('attachment-test-2', (range(14, 18), range(18, 22)), 2.1)

def attachment_case_plate(): attachment('attachment-case-plate', (range(22, 26), range(26, 30)), 2.1)

def worn_ring(number):
    """A numbered holder as worn: its tag snapped off, in the hoop's axes."""
    name = f'Holder {number}, worn'
    if name in bpy.data.meshes: return bpy.data.meshes[name]
    path = DATA / f'attachment/{number}.stl'
    if not path.exists(): return MESHES['earringHoop']
    before = set(bpy.data.objects)
    bpy.ops.wm.stl_import(filepath=str(path))
    (o,) = set(bpy.data.objects) - before
    if number >= 30:                                 # the necklace ring has no tag
        mesh = o.data
        bpy.data.objects.remove(o)
        return finish_ring(mesh, name)
    bpy.ops.mesh.primitive_cylinder_add(vertices=8, radius=30, depth=10)
    cutter = bpy.context.object
    b = bmesh.new()                                  # the tag's sector, outside the band
    ring = [(r * math.cos(math.radians(a)), r * math.sin(math.radians(a))) for r, a in [(12.95, 104), (30, 104), (30, 127), (30, 150), (12.95, 150), (12.95, 127)]]
    low, high = [b.verts.new((x, y, -5)) for x, y in ring], [b.verts.new((x, y, 5)) for x, y in ring]
    b.faces.new(low[::-1]); b.faces.new(high)
    for i in range(6): b.faces.new((low[i], low[(i + 1) % 6], high[(i + 1) % 6], high[i]))
    b.to_mesh(cutter.data); b.free()
    cut = o.modifiers.new('Tag off', 'BOOLEAN')
    cut.operation, cut.object, cut.solver = 'DIFFERENCE', cutter, 'EXACT'
    bpy.context.view_layer.objects.active = o
    bpy.ops.object.modifier_apply(modifier=cut.name)
    bpy.data.objects.remove(cutter)
    mesh = o.data
    bpy.data.objects.remove(o)
    return finish_ring(mesh, name)

def finish_ring(mesh, name):
    mesh.transform(Matrix.Translation((0, 0, -.4)))       # the STL lies on its back at z = 0
    mesh.set_sharp_from_angle(angle=math.radians(28))
    mesh.transform(Matrix.Scale(CM, 4))
    mesh.name = name
    mesh.materials.clear()
    mesh.materials.append(MATERIALS['hoop'])
    MESHES[name] = mesh
    return mesh

def ring_necklace(scene, root, chain_on=True):
    """Holder 30, the necklace ring, with the board and battery, on a fine cable chain through its top."""
    o = bpy.data.objects.new('Necklace ring', worn_ring(30))
    o.matrix_world = root
    scene.collection.objects.link(o)
    add(scene, 'earring-hoop', root, skip=('earringHoop', 'earwire', 'lever', 'rivet'))
    if chain_on:                                    # pulled up against the tunnel's roof, straight across, then up
        y = 12.9 + 2.1 - .36
        chain(scene, mirrored([(x / 4, y, .7) for x in range(17)] + rising(4.2, y, .7, 12)), root, False)

RAILS = [(x, y) for x in (-18.5, 18.5) for y in (-10, 15)]     # from solidcraft/press_tool.py

def carved(mesh, cutter, name):
    """A copy of a mesh with a bmesh cut out of it."""
    o, c = bpy.data.objects.new(name, mesh.copy()), bpy.data.objects.new('Cutter', bpy.data.meshes.new('Cutter'))
    for x in (o, c): bpy.context.scene.collection.objects.link(x)
    cutter.to_mesh(c.data); cutter.free()
    cut = o.modifiers.new('Cut', 'BOOLEAN')
    cut.operation, cut.object, cut.solver = 'DIFFERENCE', c, 'EXACT'
    bpy.context.view_layer.objects.active = o
    bpy.ops.object.modifier_apply(modifier=cut.name)
    out = o.data
    for x in (o, c): bpy.data.objects.remove(x)
    out.name = name
    return out

def screw():
    """An M3 x 20 socket head screw, its head's underside at z = 0, in mm."""
    mesh = bpy.data.meshes.get('M3 x 20')
    if not mesh:
        def rod(b, r, z0, z1, segments):
            bmesh.ops.create_cone(b, segments=segments, cap_ends=True, radius1=r * CM, radius2=r * CM, depth=(z1 - z0) * CM, matrix=Matrix.Translation((0, 0, (z0 + z1) / 2 * CM)))
        blank, socket, b = bpy.data.meshes.new('M3 head'), bmesh.new(), bmesh.new()
        rod(b, 2.75, -3, 0, 40)
        b.to_mesh(blank); b.free()
        rod(socket, 1.45, -4, -1.4, 6)
        mesh = carved(blank, socket, 'M3 x 20')
        b = bmesh.new()
        b.from_mesh(mesh)
        rod(b, 1.45, 0, 20, 24)
        for f in b.faces: f.smooth, f.material_index = False, 0
        b.to_mesh(mesh); b.free()
        mesh.materials.clear()
        mesh.materials.append(MATERIALS['black_oxide'])
    return mesh

def press_tool(scene, root, plate_up=0., board_up=0., plate=True, board=True):
    """The press for ring 23: base, rails, ring and board, and the plate `plate_up` mm above where it stops."""
    for name, material, lift in (('base', 'tool_base', 0), ('plate', 'tool_top', plate_up)):
        if name == 'plate' and not plate: continue
        o = bpy.data.objects.new(f'Press {name}', necklace_part(name, material, 'press'))
        o.matrix_world = root @ Matrix.Translation((0, 0, lift * CM))
        scene.collection.objects.link(o)
    for x, y in RAILS:                              # heads up under the base: the head's top face at z = -3.4
        o = bpy.data.objects.new('M3 rail', screw())
        o.matrix_world = root @ Matrix.Translation((x * CM, y * CM, -3.4 * CM))
        scene.collection.objects.link(o)
    o = bpy.data.objects.new('Ring 23', worn_ring(23))
    o.matrix_world = root
    scene.collection.objects.link(o)
    if board: add(scene, 'earring-hoop', root @ Matrix.Translation((0, 0, board_up * CM)), skip=('earringHoop', 'earwire', 'lever', 'rivet', 'cell'))

def press_open():
    s = shot('press-tool', (-7.0, -11.5, 5.2), (0, .3, 1.0), 62, (2000, 1500), 12, glow=3)
    press_tool(s, Matrix(), plate_up=16, board_up=5)
    backdrop(s, -.64, (.55, .55, .55), 30)
    softboxes(s, (0, 0, .6), 1.0)

def press_parts():
    """The plate turned over beside the base, to show its ram and the pocket for the parts."""
    s = shot('press-tool-plate', (0, -12.5, 11.5), (0, .4, 0), 50, (2000, 1500), 12, glow=3)
    press_tool(s, Matrix.Translation((-2.6, 0, 0)), plate=False)
    o = bpy.data.objects.new('Press plate, turned over', necklace_part('plate', 'tool_top', 'press'))
    o.matrix_world = Matrix.Translation((2.6, .5, .36)) @ Matrix.Rotation(math.pi, 4, 'Y')
    s.collection.objects.link(o)
    backdrop(s, -.64, (.55, .55, .55), 30)
    softboxes(s, (0, 0, .3), 1.0)

def press_closed():
    s = shot('press-tool-closed', (-6.5, -9.5, 7.5), (0, .2, .5), 70, (2000, 1500), 10, glow=3)
    press_tool(s, Matrix())
    backdrop(s, -.64, (.55, .55, .55), 30)
    softboxes(s, (0, 0, .6), 1.0)

def wide_ring(scene, root, kind):
    """Holder 31, the necklace ring for the chains bought, in black PETG, on one of them."""
    mesh = bpy.data.meshes.get('Ring 31, black') or worn_ring(31).copy()
    mesh.name = 'Ring 31, black'
    mesh.materials.clear()
    mesh.materials.append(MATERIALS['petg_black'])
    o = bpy.data.objects.new('Necklace ring 31', mesh)
    o.matrix_world = root
    scene.collection.objects.link(o)
    add(scene, 'earring-hoop', root, skip=('earringHoop', 'earwire', 'lever', 'rivet'))
    a, b = LINKS[kind][:2]
    y, z = 12.9 + 4.8 - (b + LINKS[kind][2]) - .1, (.95 if kind == 'curb' else 1.5)     # hanging from the tunnel's roof
    chain(scene, mirrored([(x / 4, y, z) for x in range(19)] + rising(4.6, y, z, 12)), root, False, 'gunmetal', kind)

def wide_ring_shot():
    s = shot('necklace-ring-31', (0, -21, 1.6), (0, 0, .75), 90, (2000, 1500), glow=5)
    wide_ring(s, spin(-14, (-1.9, 0, 0)), 'curb')
    wide_ring(s, spin(14, (1.9, 0, 0)), 'link')
    backdrop(s, -14, (.62, .62, .62), 12)
    softboxes(s, (0, 0, .6), 1.1)

def wide_ring_top():
    s = shot('necklace-ring-31-top', (-4.2, -8.6, 5.2), (0, .02, 1.65), 105, (2000, 1500), 6, glow=3)
    wide_ring(s, spin(-28), 'curb')
    backdrop(s, -14, (.62, .62, .62), 12)
    softboxes(s, (0, 0, 1.2), .9)

def ring_necklace_shot():
    s = shot('necklace-ring', (0, -21, 1.6), (0, 0, .7), 90, (2000, 1500), glow=5)
    ring_necklace(s, spin(-14, (-1.9, 0, 0)))
    ring_necklace(s, spin(196, (1.9, 0, 0)))
    backdrop(s, -14, (.50, .50, .50), 12)
    softboxes(s, (0, 0, .6), 1.1)

def ring_necklace_top():
    s = shot('necklace-ring-top', (-4.2, -8.6, 4.6), (0, .02, 1.45), 105, (2000, 1500), 6, glow=3)
    ring_necklace(s, spin(-28))
    backdrop(s, -14, (.50, .50, .50), 12)
    softboxes(s, (0, 0, 1.2), .9)

def pendant_case(open_lid=True):
    """The case for one necklace: ring 30 in the tray, its chain coiled beside it, the lid on its back alongside."""
    s = shot('necklace-case', (-7.5, -12.5, 13.5), (.5, .2, .45), 74, (2000, 1500), 12, glow=2)
    ring_y, board_z = -.86, .59                     # cm, from solidcraft/pendant_case.py
    tray = Matrix.Translation((-2.3, 0, 0)) @ Matrix.Rotation(math.radians(-6), 4, 'Z')
    o = bpy.data.objects.new('Pendant case tray', necklace_part('tray', 'case_tray', 'pendant-case'))
    o.matrix_world = tray
    s.collection.objects.link(o)
    root = tray @ Matrix.Translation((0, ring_y, board_z))
    ring = bpy.data.objects.new('Necklace ring', worn_ring(30))
    ring.matrix_world = root
    s.collection.objects.link(ring)
    add(s, 'earring-hoop', root, skip=('earringHoop', 'earwire', 'lever', 'rivet'))
    # The chain leaves the tunnel at both ends and lies coiled in its pocket above the ring.
    y, z = 12.9 + 2.1 - .36, .7
    coil = lambda side: [(side * (4 + 2.4 * k / 40) , y + 1.2 * k / 40, z) for k in range(41)] + \
        [(side * (3.4 + 3.3 * math.cos(t)) , 21.3 + 4.1 * math.sin(t) - .25 * t, z - 1.2 - .25 * math.sin(t * 3)) for t in [side * 0 + math.radians(a) for a in range(-60, 640, 6)]]
    for side in (1, -1): chain(s, coil(side), root, False)
    for x, y2 in ((1.3, 1.9), (-1.3, -1.9)):
        m = bpy.data.objects.new('Magnet', MESHES['magnet5']); m.matrix_world = tray @ Matrix.Translation((x, y2, .62)); s.collection.objects.link(m)
    if open_lid:
        lid = Matrix.Translation((2.5, .1, 1.14)) @ Matrix.Rotation(math.radians(8), 4, 'Z') @ Matrix.Rotation(math.pi, 4, 'Y')
        o = bpy.data.objects.new('Pendant case lid', necklace_part('lid', 'case_lid', 'pendant-case'))
        o.matrix_world = lid
        s.collection.objects.link(o)
        for x, y2, z2 in ((1.3, 1.9, .93), (-1.3, -1.9, .93)):
            m = bpy.data.objects.new('Magnet', MESHES['magnet5']); m.matrix_world = lid @ Matrix.Translation((x, y2, z2)); s.collection.objects.link(m)
        m = bpy.data.objects.new('Sleep magnet', MESHES['magnet2']); m.matrix_world = lid @ Matrix.Translation((.39, ring_y + .22, .83)); s.collection.objects.link(m)
    backdrop(s, 0, (.55, .52, .47), 26)
    softboxes(s, (0, 0, .8), .85)

# The storage cases for the necklace as made (ring 23, a jump ring, the curb chain) and for one earring, from
# solidcraft/necklace_case.py: black PETG trays, translucent red PETG lids, a spare cell under each pendant.

CASES = {}

def case_info(key):
    if not CASES: CASES.update(json.loads((DATA / 'necklace-case/info.json').read_text()))
    return CASES[key]

def red_lid():
    if 'red_lid' not in MATERIALS: MATERIALS['red_lid'] = see_through('PETG translucent red', (.98, .10, .08), 'printed', 3.2)
    return 'red_lid'

def jump_ring():
    """A 4 mm jump ring of 0.7 mm wire, in its own axes: its centre at the origin, lying flat."""
    mesh = bpy.data.meshes.get('Jump ring')
    if not mesh:
        b = bmesh.new()
        rings = [[b.verts.new(((1.65 + .35 * math.cos(u)) * math.cos(t) * CM, (1.65 + .35 * math.cos(u)) * math.sin(t) * CM, .35 * math.sin(u) * CM))
                  for u in [math.tau * k / 12 for k in range(12)]] for t in [math.tau * i / 48 for i in range(48)]]
        for i in range(48):
            for k in range(12): b.faces.new((rings[i][k], rings[(i + 1) % 48][k], rings[(i + 1) % 48][(k + 1) % 12], rings[i][(k + 1) % 12]))
        for f in b.faces: f.smooth = True
        mesh = bpy.data.meshes.new('Jump ring')
        b.to_mesh(mesh)
        b.free()
        mesh.materials.append(MATERIALS['gunmetal'])
    return mesh

# Upright through the loop's hole and leaning 15 degrees down, away from the ring.
JUMP = Matrix.Translation((.25 * CM, (16.05 + 1.65 * math.cos(math.radians(15))) * CM, (.3 - 1.65 * math.sin(math.radians(15))) * CM)) @ Matrix.Rotation(math.pi / 2, 4, 'Y')

def put(scene, name, mesh, at):
    o = bpy.data.objects.new(name, mesh)
    o.matrix_world = at
    scene.collection.objects.link(o)
    return o

def mm(x, y, z): return Matrix.Translation((x * CM, y * CM, z * CM))

def wound_chain(d):
    """The chain clasped shut and doubled, wound round the pendant: two strands, a little over two and a half turns."""
    ri, ro, z0 = d['inner'] + 1.85, d['channel'] - 1.85, d['floor'] + .55
    paths = []
    for strand in (0, 1):
        pts = [(.25 + (1 if strand else -1) * 1.2, 18.6, d['board_z'] - .1)]
        for k in range(1, 400):
            a = math.radians(90 - 2.6 * k - 7 * strand)                  # side by side, the same way round
            turn = 2.6 * k / 360
            r = ri + (ro - ri) * (.5 + .5 * math.cos(math.pi * (turn + strand)))
            z = max(z0 + 1.15 * turn + .5 * strand, z0) if turn > .15 else d['board_z'] - .1 - (d['board_z'] - z0) * turn / .15
            pts.append((r * math.cos(a), d['ring_y'] + r * math.sin(a), z))
        paths.append(pts)
    return paths

def loose_chain(d):
    """The chain dropped into the pocket above the pendant: two strands in loose overlapping loops."""
    top = d.get('back', d['size'][1] / 2) - 4.6
    bottom = d['ring_y'] + 15.5                                     # clear of the wall round the ring
    cx, cy = 0, (top + bottom) / 2
    paths = []
    for strand in (0, 1):
        s = 1 if strand else -1
        pts = [(.25 + s * 1.2, d['ring_y'] + 18.6, d['board_z'] - .1)]
        for k in range(1, 600):
            t = math.radians(3.3 * k)
            w, h = 10.5 - 2.5 * math.sin(t * .37 + strand), (top - bottom) / 2 - .4 - 1.2 * math.cos(t * .53)
            x, y = cx + s * (w * math.sin(t) + 2.4 * math.sin(t * .21)), cy + h * -math.cos(t) * (1 if k > 10 else k / 10) + 1.4 * math.sin(t * .29)
            z = d['floor'] + .55 + min(5.5, .75 * t / math.tau + .5 * strand) + .3 * math.sin(t * 1.7)
            pts.append((x, y, z))
        paths.append(pts)
    return paths

LEVERBACK = Matrix(((0, 1, 0, 1.704), (0, 0, 1, 16.16), (1, 0, 0, .3), (0, 0, 0, 1)))   # folded along the ring, as the earring case keeps it

def leverback(scene, root):
    for part in ('earwire', 'lever', 'rivet'):
        m = LEVERBACK.copy()
        m.translation *= CM
        put(scene, f'Leverback {part}', MESHES[part], root @ m)

def case_contents(scene, key, tray):
    """The pendant or earring, the jump ring and chain or leverback, the spare cell and the tray's magnets."""
    d = case_info(key)
    root = tray @ mm(0, d['ring_y'], d['board_z'])
    put(scene, 'Ring 23', worn_ring(23).copy(), root).data.materials[0] = MATERIALS['petg_black']
    add(scene, 'earring-hoop', root, skip=('earringHoop', 'earwire', 'lever', 'rivet'))
    put(scene, 'Spare cell', MESHES['cell'], tray @ mm(0, d['ring_y'], d['floor'] + .02) @ Matrix.Rotation(math.pi / 2, 4, 'X'))
    if key == 'E': leverback(scene, root)
    else:
        put(scene, 'Jump ring', jump_ring(), root @ JUMP)
        for path in wound_chain(d) if key == 'A' else loose_chain(d): chain(scene, path, tray, False, 'gunmetal', 'curb')
    for x, y in d['magnets']: put(scene, 'Magnet', MESHES['magnet5'], tray @ mm(x, y, d.get('magnet_z', [d['top'] - 1.5])[0]))
    for at in d.get('tray_magnets', ()): put(scene, 'Magnet', MESHES['magnet5'], tray @ mm(*at) @ ON_EDGE)

ON_EDGE = Matrix.Rotation(math.pi / 2, 4, 'X')                  # case C's closing magnets face along the slide

def printed_lines(name):
    """The lines that the G-code lays down, from gcode_lines.py, each as a strand of plastic: a rectangle with its
    corners cut, as wide as the line and as tall as its layer, less 5 µm all round, so that neighbours do not share
    a face. The grooves at the cut corners are what makes a print hazy and shows its lines."""
    if f'{name} lines' in bpy.data.meshes: return bpy.data.meshes[f'{name} lines']
    import numpy as np
    data, at, verts, faces = (DATA / f'necklace-case/{name}-lines.bin').read_bytes(), 0, [], []
    count = 0
    while at < len(data):
        n, z, h = struct.unpack_from('<I2f', data, at)
        pts = np.frombuffer(data, '<f4', 3 * n, at + 12).reshape(n, 3).astype(float)
        at += 12 + 12 * n
        closed = n > 3 and np.hypot(*(pts[0, :2] - pts[-1, :2])) < 1e-3
        if closed: pts = pts[:-1]; n -= 1
        xy = pts[:, :2]
        ahead = np.roll(xy, -1, 0) - np.roll(xy, 1, 0) if closed else np.gradient(xy, axis=0)
        ahead /= np.maximum(np.linalg.norm(ahead, axis=1), 1e-9)[:, None]
        side = np.stack([-ahead[:, 1], ahead[:, 0]], 1)
        a, b, c = pts[:, 2] / 2 - .005, h / 2 - .005, .07
        # The first layer is pressed flat on the smooth sheet: square on that side. It is the lid's top, so it is
        # uppermost here.
        t = .005 if z > case_info(name.split('-')[0])['height'] - .15 else c
        # Round the section, anticlockwise: across, then up, from the centre of the line.
        profile = [(a, b - t), (a - t, b), (t - a, b), (-a, b - t), (-a, c - b), (c - a, -b), (a - c, -b), (a, c - b)]
        ring = [np.column_stack([xy + side * np.broadcast_to(u, n)[:, None], np.full(n, z) + v]) for u, v in profile]
        ring = np.stack(ring, 1)                                # n, 8, 3
        base = count
        verts.append(ring.reshape(-1, 3))
        count += 8 * n
        for i in range(n if closed else n - 1):
            j = (i + 1) % n
            for k in range(8):
                faces.append((base + 8 * i + k, base + 8 * j + k, base + 8 * j + (k + 1) % 8, base + 8 * i + (k + 1) % 8))
        if not closed:
            faces.append(tuple(base + k for k in range(8))[::-1])
            faces.append(tuple(base + 8 * (n - 1) + k for k in range(8)))
    mesh = bpy.data.meshes.new(f'{name} lines')
    mesh.from_pydata((np.concatenate(verts) * CM).tolist(), [], faces)
    mesh.validate()
    b = bmesh.new()                                             # every strand's faces outwards, for the glass
    b.from_mesh(mesh)
    bmesh.ops.recalc_face_normals(b, faces=b.faces)
    b.to_mesh(mesh)
    b.free()
    if 'printed_red' not in MATERIALS:
        m = see_through('PETG translucent red, printed lines', (.98, .10, .08), 'clear', 8.)
        # The lines are fused where they touch, so their faces turn light far less than air would: 1.25 for 1.57.
        m.node_tree.nodes['Principled BSDF'].inputs['IOR'].default_value = 1.25
        m.node_tree.nodes['Principled BSDF'].inputs['Roughness'].default_value = .08
        MATERIALS['printed_red'] = m
    mesh.materials.append(MATERIALS['printed_red'])
    return mesh

def deep(scene):
    """Room for light to cross 31 layers of lines and come back."""
    scene.cycles.max_bounces = scene.cycles.transmission_bounces = scene.cycles.transparent_max_bounces = 160
    if not DRAFT: scene.cycles.samples = 128                    # each sample costs several times more; the denoiser covers it

def case_lid(scene, key, at, flipped=True, lines=False):
    d = case_info(key)
    folder, name = 'necklace-case', f'{key}-lid'
    lid = at @ (mm(0, 0, d['height']) @ Matrix.Rotation(math.pi, 4, 'Y') if flipped else Matrix())
    put(scene, f'Case {key} lid', printed_lines(name) if lines else necklace_part(name, red_lid(), folder), lid)
    for x, y in d['magnets']: put(scene, 'Magnet', MESHES['magnet5'], lid @ mm(x, y, d.get('magnet_z', [0, d['lid_z'] + 1.5])[1]))
    for c in d.get('lid_magnets', ()): put(scene, 'Magnet', MESHES['magnet5'], lid @ mm(*c) @ ON_EDGE)
    hx, hy = d['hall'][0], d['ring_y'] + d['hall'][1]
    put(scene, 'Sleep magnet', MESHES['magnet2'], lid @ mm(hx, hy, d['sleep'] + .5))

def case_tray(scene, key, at):
    put(scene, f'Case {key} tray', necklace_part(f'{key}-tray', 'petg_black', 'necklace-case'), at)
    case_contents(scene, key, at)

def wear_case_open(key, name, target=(.4, .1, .6), lens=70):
    s = shot(name, (-7.5, -12.5, 13.5), target, lens, (2000, 1500), 12, glow=2)
    w = case_info(key)['size'][0] * CM / 2 + .35
    case_tray(s, key, Matrix.Translation((-w, 0, 0)) @ Matrix.Rotation(math.radians(-6), 4, 'Z'))
    case_lid(s, key, Matrix.Translation((w, .1, 0)) @ Matrix.Rotation(math.radians(8), 4, 'Z'))
    backdrop(s, 0, (.62, .62, .60), 26)
    softboxes(s, (0, 0, .8), .85)

def slide_case(name, out, *camera, glow=2):
    """C with its lid slid out by `out` mm."""
    s = shot(name, *camera, glow=glow)
    turn = Matrix.Rotation(math.radians(-32), 4, 'Z')
    case_tray(s, 'C', turn)
    case_lid(s, 'C', turn @ mm(0, -out, 0), flipped=False)
    backdrop(s, 0, (.62, .62, .60), 26)
    softboxes(s, (0, 0, .8), .95)

def slide_open(): slide_case('necklace-case-C', 27, (-5.5, -14.5, 13.5), (-.6, -1.2, .5), 66, (2000, 1500), 14)

def slide_shut(): slide_case('necklace-case-C-shut', 0, (-5.5, -14.5, 11.5), (0, -.1, .6), 80, (2000, 1500), 14, glow=0)

def slide_apart():
    """C with its lid off and turned over: the magnets sealed in the lid, and the tray's in their slots."""
    s = shot('necklace-case-C-apart', (-5.0, -14.0, 14.5), (.2, 0, .5), 62, (2000, 1500), 14, glow=2)
    case_tray(s, 'C', Matrix.Translation((-2.6, .1, 0)) @ Matrix.Rotation(math.radians(-6), 4, 'Z'))
    case_lid(s, 'C', Matrix.Translation((2.7, .2, 0)) @ Matrix.Rotation(math.radians(8), 4, 'Z'))
    backdrop(s, 0, (.62, .62, .60), 26)
    softboxes(s, (0, 0, .8), .85)

def ghost(name, colour, clear):
    """Plastic faded to a tinted film, so that what is inside shows."""
    if name not in MATERIALS:
        m = principled(name, colour, .35)
        mix, film = node(m, 'ShaderNodeMixShader'), node(m, 'ShaderNodeBsdfTransparent')
        mix.inputs[0].default_value = clear
        link = m.node_tree.links.new
        link(m.node_tree.nodes['Principled BSDF'].outputs[0], mix.inputs[1])
        link(film.outputs[0], mix.inputs[2])
        link(mix.outputs[0], m.node_tree.nodes['Material Output'].inputs['Surface'])
        MATERIALS[name] = m
    return MATERIALS[name]

def field_lines(name, lines):
    """Field lines from magnet_field.py, each an array of points and one of gauss, as glowing threads: the stronger the
    field, the brighter and thicker, from deep blue at 3 gauss to white at 3000."""
    import numpy as np
    verts, faces, level, count, k = [], [], [], 0, 8
    for p, g in lines:
        if len(p) < 4: continue
        shade, fade = np.clip(np.log10(np.maximum(g, 1) / 3) / 3, 0, 1), np.clip((g - 2) / 6, .01, 1)       # thins out to nothing
        ahead = np.gradient(p, axis=0)
        ahead /= np.maximum(np.linalg.norm(ahead, axis=1), 1e-9)[:, None]
        u = np.cross(ahead, (.31, .17, .93))                    # no line runs along this for long
        u /= np.maximum(np.linalg.norm(u, axis=1), 1e-9)[:, None]
        v, thick = np.cross(ahead, u), ((.05 + .065 * shade) * fade)[:, None]
        verts.append(np.stack([p + thick * (math.cos(a) * u + math.sin(a) * v) for a in [math.tau * i / k for i in range(k)]], 1).reshape(-1, 3))
        level.append(np.repeat(shade, k))
        i, j = count + k * np.arange(len(p) - 1)[:, None], np.arange(k)
        faces.append(np.stack([i + j, i + (j + 1) % k, i + k + (j + 1) % k, i + k + j], 2).reshape(-1, 4))
        count += k * len(p)
    mesh, verts, faces = bpy.data.meshes.new(name), np.concatenate(verts) * CM, np.concatenate(faces)
    mesh.vertices.add(len(verts)); mesh.loops.add(faces.size); mesh.polygons.add(len(faces))
    mesh.vertices.foreach_set('co', verts.astype('f4').ravel())
    mesh.loops.foreach_set('vertex_index', faces.astype('i4').ravel())
    mesh.polygons.foreach_set('loop_start', np.arange(0, faces.size, 4, 'i4'))
    mesh.polygons.foreach_set('use_smooth', np.ones(len(faces), bool))
    mesh.update(calc_edges=True)
    mesh.attributes.new('level', 'FLOAT', 'POINT').data.foreach_set('value', np.concatenate(level).astype('f4'))
    if 'field' not in MATERIALS:
        m = MATERIALS['field'] = bpy.data.materials.new('Field line')
        m.use_nodes = True
        read, ramp, glow = node(m, 'ShaderNodeAttribute', attribute_name='level'), node(m, 'ShaderNodeValToRGB'), node(m, 'ShaderNodeEmission')
        ramp.color_ramp.elements[0].color, ramp.color_ramp.elements[1].color = (.004, .05, .30, 1), (.80, .93, 1, 1)
        ramp.color_ramp.elements.new(.5).color = (.03, .28, .95, 1)
        glow.inputs['Strength'].default_value = 2.2
        link = m.node_tree.links.new
        link(read.outputs['Fac'], ramp.inputs[0])
        link(ramp.outputs[0], glow.inputs['Color'])
        link(glow.outputs[0], m.node_tree.nodes['Material Output'].inputs['Surface'])
    mesh.materials.append(MATERIALS['field'])
    return mesh

def field_shot(out):
    """C faded to films, its magnets solid, and their field with the lid `out` mm open."""
    import numpy as np
    s = shot(f'necklace-case-C-field-{out}', *FIELD_CAMERA, (2000, 1500), glow=1)
    turn = faded_case(s, out)
    lines = json.loads((DATA / 'necklace-case/C-field.json').read_text())[str(out)]
    put(s, 'Field', field_lines(f'Field {out}', [(np.array(l['points']), np.array(l['gauss'])) for l in lines]), turn)

FIELD_CAMERA = (-12.5, -9.5, 8.5), (-.35, -1.75, .7), 74

def snap_scene():
    """The film's scene. render_snap moves the lid, swaps the field lines and puts the LEDs out, picture by picture."""
    s = shot('necklace-case-C-snap', *FIELD_CAMERA, (1280, 720), glow=1)
    s.cycles.samples, s.render.use_persistent_data = 48, True
    faded_case(s, 0)

def render_snap(s, folder):
    """Each different picture of the film once. A draft renders one in 40."""
    import numpy as np
    film = np.load(DATA / 'necklace-case/C-snap.npz')
    points, lengths, shown, back = film['points'], film['lengths'], film['shown'], film['back']
    ends = np.concatenate([[0], np.cumsum(lengths.ravel())]); each = lengths.shape[1]
    turn = Matrix.Rotation(math.radians(-14), 4, 'Z')
    lid = [(o, o.matrix_world.copy()) for o in s['lid']]
    field = put(s, 'Field', bpy.data.meshes.new('No field yet'), turn)
    close = shot('necklace-case-C-snap close', (-10.6, -8.6, 6.6), (-1.85, -1.95, .78), 112, (1280, 720)).camera
    s.collection.objects.link(close)
    far = s.camera
    folder.mkdir(parents=True, exist_ok=True)
    for n in range(0, len(shown), 40 if DRAFT else 1):
        out, glow, view = shown[n]
        for o, at in lid: o.matrix_world = turn @ mm(0, -float(out), 0) @ turn.inverted() @ at
        first, old = back[n] * each, field.data
        field.data = field_lines(f'Field {n}', [(points[a:b, :3].astype(float), points[a:b, 3].astype(float)) for a, b in zip(ends[first:first + each], ends[first + 1:first + each + 1])])
        bpy.data.meshes.remove(old)
        s['glow'], s.camera = float(glow), close if view else far
        s.update_tag()
        s.render.filepath = str(folder / f'{n:04d}.jpg')
        bpy.ops.render.render(write_still=True, scene=s.name)
        if n % 40 == 0: print('rendered', s.name, n, 'of', len(shown), flush=True)

def faded_case(s, out):
    """C with its lid `out` mm open, its plastic faded to films over a dark sweep. Returns which way it is turned."""
    s.cycles.transparent_max_bounces = 64
    turn = Matrix.Rotation(math.radians(-14), 4, 'Z')
    case_tray(s, 'C', turn)
    before = set(s.collection.objects)
    case_lid(s, 'C', turn @ mm(0, -out, 0), flipped=False)
    s['lid'] = [o for o in s.collection.objects if o not in before]
    for o in s.collection.objects:
        if o.name.startswith(('Case C tray', 'Case C lid')):
            o.data = o.data.copy()
            o.data.materials[0] = ghost('ghost red', (.80, .04, .03), .88) if 'lid' in o.name else ghost('ghost black', (.10, .11, .13), .80)
    backdrop(s, -3, (.035, .04, .05), 26)
    softboxes(s, (0, 0, .8), .8)
    return turn

def printed_open():
    """A, open, with its lid as the G-code prints it."""
    s = shot('necklace-case-A-printed', (-7.5, -12.5, 13.5), (.4, .1, .6), 70, (2000, 1500), 12, glow=2)
    deep(s)
    w = case_info('A')['size'][0] * CM / 2 + .35
    case_tray(s, 'A', Matrix.Translation((-w, 0, 0)) @ Matrix.Rotation(math.radians(-6), 4, 'Z'))
    case_lid(s, 'A', Matrix.Translation((w, .1, 0)) @ Matrix.Rotation(math.radians(8), 4, 'Z'), lines=True)
    backdrop(s, 0, (.62, .62, .60), 26)
    softboxes(s, (0, 0, .8), .85)

def printed_closed():
    """A, shut, close up: the pendant seen through the printed lid."""
    s = shot('necklace-case-A-printed-closed', (-6.8, -11.0, 10.5), (0, .1, .8), 62, (2000, 1500), 16, glow=0)
    deep(s)
    case_tray(s, 'A', Matrix())
    case_lid(s, 'A', Matrix(), flipped=False, lines=True)
    backdrop(s, 0, (.62, .62, .60), 26)
    softboxes(s, (0, 0, .8), 1.0)

def single_shut():
    """E shut: the earring, and the magnets sealed in the lid, seen through it."""
    s = shot('earring-case-single-shut', (4.2, -11.0, 15.0), (.2, .15, .8), 92, (2000, 1500), 14, glow=0)
    turn = Matrix.Rotation(math.radians(12), 4, 'Z')
    case_tray(s, 'E', turn)
    case_lid(s, 'E', turn, flipped=False)
    backdrop(s, 0, (.62, .62, .60), 26)
    softboxes(s, (0, 0, .8), 1.0)

def without(mesh, name, middle, size, turn=0.):
    """A mesh with a box cut out of it: its middle and size in mm, turned `turn` degrees about z."""
    b = bmesh.new()
    where = mm(*middle) @ Matrix.Rotation(math.radians(turn), 4, 'Z') @ Matrix.Diagonal([v * CM for v in size]).to_4x4()
    bmesh.ops.create_cube(b, size=1, matrix=where)
    return carved(mesh, b, f'{mesh.name}, {name}')

def single_paused():
    """E's tray and lid as they stand on the printer when it stops for the 5 x 3 mm magnets: one in, one on its way."""
    s = shot('earring-case-single-pause', (-7.0, -12.5, 14.5), (-.05, .1, .7), 82, (2000, 1500), 14)
    d, w = case_info('E'), 2.35
    tray = Matrix.Translation((-w, 0, 0)) @ Matrix.Rotation(math.radians(-6), 4, 'Z')
    lid = Matrix.Translation((w, .1, 0)) @ Matrix.Rotation(math.radians(8), 4, 'Z') @ mm(0, 0, d['height']) @ Matrix.Rotation(math.pi, 4, 'Y')
    for part, at, colour, stop, up, z in (('tray', tray, 'petg_black', d['pauses'][0], 1, d['magnet_z'][0]), ('lid', lid, red_lid(), d['pauses'][1], -1, d['magnet_z'][1])):
        whole = necklace_part(f'E-{part}', colour, 'necklace-case')
        put(s, f'Case E {part}, paused', without(whole, 'paused', (0, 0, stop + up * 20), (90, 90, 40)), at)
        for (x, y), high in zip(d['magnets'], (0, 8)): put(s, 'Magnet', MESHES['magnet5'], at @ mm(x, y, z + up * high))
    put(s, 'Sleep magnet', MESHES['magnet2'], lid @ mm(d['hall'][0], d['ring_y'] + d['hall'][1], d['sleep'] + .5))
    backdrop(s, 0, (.62, .62, .60), 26)
    softboxes(s, (0, 0, .8), .85)

def single_sealed():
    """E shut, its front right corner cut off through the middle of the magnets there."""
    s = shot('earring-case-single-sealed', (9.0, -11.6, 4.6), (1.60, -1.0, .86), 170, (2000, 1500), 32, glow=0)
    d = case_info('E')
    x, y = d['magnets'][0]
    out = (x + 20 / math.sqrt(2), y - 20 / math.sqrt(2), 8)         # the box starts at the magnets' middle
    for part, colour in (('tray', 'petg_black'), ('lid', red_lid())):
        put(s, f'Case E {part}, cut', without(necklace_part(f'E-{part}', colour, 'necklace-case'), 'cut', out, (40, 90, 40), -45), Matrix())
    for z in d['magnet_z']: put(s, 'Magnet', MESHES['magnet5'], mm(x, y, z))
    backdrop(s, 0, (.62, .62, .60), 26)
    softboxes(s, (1.6, -1.0, .8), 1.0)

def cases_closed():
    """All three shut, side by side: the pendant and the earring seen through the red lids."""
    s = shot('necklace-cases-closed', (0, -17.5, 17.5), (-.3, .2, .5), 40, (2400, 1400), 14, glow=0)
    for key, x in (('A', -5.0), ('B', 0), ('E', 4.9)):
        at = Matrix.Translation((x, 0, 0))
        case_tray(s, key, at)
        case_lid(s, key, at, flipped=False)
    backdrop(s, 0, (.62, .62, .60), 26)
    softboxes(s, (0, 0, .8), 1.0)

def case_exploded():
    """A taken apart, upwards: the tray, the spare cell, the pendant with its chain, and the lid."""
    s = shot('necklace-case-A-exploded', (-9.5, -13.5, 7.5), (0, 0, 2.0), 62, (1600, 2000), glow=2)
    d = case_info('A')
    tray = Matrix()
    put(s, 'Case A tray', necklace_part('A-tray', 'petg_black', 'necklace-case'), tray)
    for x, y in d['magnets']: put(s, 'Magnet', MESHES['magnet5'], mm(x, y, d['top'] - 1.5))
    put(s, 'Spare cell', MESHES['cell'], mm(0, 0, 14) @ Matrix.Rotation(math.pi / 2, 4, 'X'))
    root = mm(0, 0, d['board_z'] + 22)
    put(s, 'Ring 23', worn_ring(23).copy(), root).data.materials[0] = MATERIALS['petg_black']
    add(s, 'earring-hoop', root, skip=('earringHoop', 'earwire', 'lever', 'rivet'))
    put(s, 'Jump ring', jump_ring(), root @ JUMP)
    for path in wound_chain(d): chain(s, [(x, y, z + 22) for x, y, z in path], tray, False, 'gunmetal', 'curb')
    case_lid(s, 'A', mm(0, 0, 32), flipped=False)
    backdrop(s, 0, (.62, .62, .60), 26)
    softboxes(s, (0, 0, 2.0), 1.1)

def attachment_case():
    """Two of the holders made to fit the storage case, with their earwires on, in the open tray."""
    s = shot('attachment-case', (-6.5, -14, 17), (0, 0, .7), 70, (2000, 1500), 12, glow=2)
    swap = dict(earringHoop=worn_ring(23).name)
    # Lower than the hoop by 0.2 mm, and the earwire follows the loop.
    move = {'earringHoop': (0, 0, -.2), 'board': (0, 0, -.2), 'cell': (0, 0, -.2)}
    for k, sign in ((1, 1), (2, -1)):
        for part in ('earwire', 'lever', 'rivet'): move[f'{part}:{k}'] = (-.16 * sign, .346 * sign, .2)
    add(s, 'storage-case', Matrix.Rotation(math.radians(8), 4, 'Z'), skip=('magnet5:2', 'magnet5:4', 'magnet2', 'caseTop'), swap=swap, move=move)
    backdrop(s, 0, (.55, .52, .47), 26)
    softboxes(s, (0, 0, .8), .85)

# The necklace ideas, in their own axes and mm: x to the right, y up, the LEDs towards +z.

NECKLACE = {}

def necklace_part(name, material='hoop', folder='necklace'):
    """A case made by solidcraft/necklace.py. A plain ring stands in until that has been run."""
    if (folder, name) in NECKLACE: return NECKLACE[folder, name]
    path = DATA / f'{folder}/{name}.stl'
    if not path.exists(): return MESHES['earringHoop']
    before = set(bpy.data.objects)
    bpy.ops.wm.stl_import(filepath=str(path))
    (o,) = set(bpy.data.objects) - before
    mesh = o.data
    bpy.data.objects.remove(o)
    b = bmesh.new()
    b.from_mesh(mesh)
    bmesh.ops.remove_doubles(b, verts=b.verts, dist=1e-4)
    for f in b.faces: f.smooth = True
    b.to_mesh(mesh)
    b.free()
    mesh.set_sharp_from_angle(angle=math.radians(28))
    mesh.transform(Matrix.Scale(CM, 4))
    mesh.name = f'{folder} {name}'
    mesh.materials.clear()
    mesh.materials.append(MATERIALS[material])
    NECKLACE[folder, name] = mesh
    return mesh

def rising(x, y, z, start, length=75, steep=72):
    """The right half of a chain: from (x, y) at `start` degrees, bending up towards `steep`."""
    pts, a = [(x, y, z)], start
    for _ in range(int(length / .25)):
        a += (steep - a) * .03
        x, y = x + .25 * math.cos(math.radians(a)), y + .25 * math.sin(math.radians(a))
        pts.append((x, y, z))
    return pts

def mirrored(half): return [(-x, y, z) for x, y, z in reversed(half)] + half

def chain_path(idea):
    """The lines that the chain follows on each case, where the weight of the case pulls it."""
    if idea == 'A': return [mirrored([(x / 4, 16.5, -2.6) for x in range(18)] + rising(4.4, 16.5, -2.6, 45))]
    if idea == 'D': return [mirrored([(x / 4, 18.0, -2.1) for x in range(17)] + rising(4.2, 18.0, -2.1, 45))]
    if idea == 'B':
        bend = [(5.85 * math.sin(math.radians(a)), 21 - 5.85 * math.cos(math.radians(a)), -3.3) for a in range(0, 57, 2)]
        return [mirrored(bend + rising(*bend[-1], 57))]
    c, d = math.cos(math.radians(50)), math.sin(math.radians(50))
    half = rising(17.05 * c, 17.05 * d, -2.95, 52)
    return [half, [(-x, y, z) for x, y, z in half]]

# Chain links: half length and half width of the wire's centre line, the wire's radius, the pitch, the twist of
# alternate links (degrees), all in mm.
LINKS = {'cable': (1.08, .72, .225, 1.75, 45),          # a fine cable chain: 2.6 x 1.9 mm links
         'curb': (2.0, 1.3, .5, 3.2, 8),                # the curb chain bought: 5 x 3.6 mm links that lie nearly flat
         'link': (1.75, 1.25, .25, 3.0, 90)}            # the link chain bought: 4 x 3 mm links, alternately upright

def chain(scene, path, root, balls, metal='wire', kind='cable'):
    """A 2.4 mm ball chain, or a chain of links (see LINKS), along a line of points in mm."""
    name = 'Ball chain' if balls else f'{kind.title()} chain, {metal}'
    a_, b_, wr, pitch_, twist = LINKS[kind]
    mesh = bpy.data.meshes.get(name)
    if not mesh:
        b = bmesh.new()
        if balls:
            bmesh.ops.create_uvsphere(b, u_segments=32, v_segments=16, radius=1.2 * CM)
            bmesh.ops.create_cone(b, segments=12, radius1=.3 * CM, radius2=.3 * CM, depth=3.3 * CM, matrix=Matrix.Translation((1.65 * CM, 0, 0)) @ Matrix.Rotation(math.pi / 2, 4, 'Y'))
        else:                                                   # an oval link of round wire
            rings = []
            for i in range(40):
                t = math.tau * i / 40
                at, out = Vector((a_ * math.cos(t), b_ * math.sin(t), 0)), Vector((b_ * math.cos(t), a_ * math.sin(t), 0)).normalized()
                rings.append([b.verts.new((at + wr * (math.cos(u) * out + math.sin(u) * Vector((0, 0, 1)))) * CM) for u in [math.tau * k / 12 for k in range(12)]])
            for i in range(40):
                for k in range(12): b.faces.new((rings[i][k], rings[(i + 1) % 40][k], rings[(i + 1) % 40][(k + 1) % 12], rings[i][(k + 1) % 12]))
            bmesh.ops.recalc_face_normals(b, faces=b.faces)
        for f in b.faces: f.smooth = True
        mesh = bpy.data.meshes.new(name)
        b.to_mesh(mesh)
        b.free()
        mesh.materials.append(MATERIALS[metal])
    pitch, pts, since, count = 3.3 if balls else pitch_, [Vector(p) for p in path], 0., 0
    for k in range(len(pts) - 1):
        if k == 0 or since >= pitch:
            since = 0. if k == 0 else since - pitch
            ahead = (pts[min(k + 6, len(pts) - 1)] - pts[k]).normalized()
            turn = Matrix.Rotation(math.atan2(ahead.y, ahead.x), 4, 'Z')
            if not balls: turn = turn @ Matrix.Rotation(math.radians(twist if count % 2 else -twist if twist < 90 else 0), 4, 'X')
            o = bpy.data.objects.new(name, mesh)
            o.matrix_world = root @ Matrix.Translation(pts[k] * CM) @ turn
            scene.collection.objects.link(o)
            count += 1
        since += (pts[k + 1] - pts[k]).length

def necklace(scene, idea, root, swing=0, with_chain=True, board=True):
    """One idea with the board and battery in it. `swing` opens the back of A, in degrees."""
    def put(mesh, at):
        o = bpy.data.objects.new(mesh.name, mesh)
        o.matrix_world = at
        scene.collection.objects.link(o)
    if idea == 'A':
        put(necklace_part('A_frame'), root)
        hinge = Matrix.Translation((0, -12.3 * CM, -4.3 * CM))
        put(necklace_part('A_cap', 'ejector'), root @ hinge @ Matrix.Rotation(math.radians(-swing), 4, 'X') @ hinge.inverted())
    else: put(necklace_part(idea), root)
    if board: add(scene, 'earring-hoop', root, skip=('earringHoop', 'earwire', 'lever', 'rivet'))
    if with_chain:
        for path in chain_path(idea): chain(scene, path, root, idea in 'BC')

def standing_label(scene, text, at, size=.36):
    label(scene, text, at, size)
    o = [o for o in scene.collection.objects if o.name.startswith('Label')][-1]
    o.rotation_euler = (math.pi / 2, 0, 0)

IDEAS = {'A': 'A  Chain lock', 'B': 'B  Drop-in groove', 'C': 'C  Shoulders', 'D': 'D  Teardrop'}

def necklace_ideas():
    s = shot('necklace-ideas', (0, -34, 1.2), (0, 0, .75), 60, (2600, 1300), glow=5)
    for i, (idea, text) in enumerate(IDEAS.items()):
        x = (i - 1.5) * 4.7
        necklace(s, idea, spin(0, (x, 0, 0)))
        standing_label(s, text, (x, -.2, -2.35))
    backdrop(s, -14, (.50, .50, .50), 16)
    softboxes(s, (0, 0, .4), 1.3)

def necklace_backs():
    s = shot('necklace-backs', (0, -34, 6), (0, 0, .75), 60, (2600, 1300))
    for i, (idea, text) in enumerate(IDEAS.items()):
        x = (i - 1.5) * 4.7
        necklace(s, idea, spin(180 - 22, (x, 0, 0)))
        standing_label(s, text, (x, -.6, -2.35))
    backdrop(s, -14, (.50, .50, .50), 16)
    softboxes(s, (0, 0, .4), 1.3)

def necklace_lock():
    """How A opens: the chain is out, and the back swings away from its hook at the bottom."""
    s = shot('necklace-lock', (-9, -19, 4.5), (0, 0, .3), 78, (2000, 1300))
    necklace(s, 'A', spin(180 + 38, (-2.4, 0, 0)), swing=38, with_chain=False)
    necklace(s, 'A', spin(180 + 38, (2.4, 0, 0)))
    backdrop(s, -14, (.50, .50, .50), 16)
    softboxes(s, (0, 0, .4), 1.1)

CONCEPTS = {}

def concept(option):
    if option not in CONCEPTS: CONCEPTS[option] = concept_board(option)
    return CONCEPTS[option]

def exploded():
    s = shot('earring-exploded', (-12.5, -13.5, 6.0), (0, -.1, 1.12), 78, (2000, 1500))
    add(s, 'earring-hoop', spin(0), move=dict(earringHoop=(0, 0, 14), cell=(0, 0, -15), earwire=(0, 9, 14), lever=(0, 9, 14), rivet=(0, 9, 14)))
    backdrop(s, -14, (.50, .50, .50), 16)
    softboxes(s, (0, 0, .4))

def case_open():
    s = shot('case-open', (-9.5, -15.5, 14.5), (-.1, .1, .5), 72, (2000, 1500), 11)
    tray = Matrix.Translation((-2.5, 0, 0)) @ Matrix.Rotation(math.radians(8), 4, 'Z')
    # The lid and its magnets lie on their back beside the tray. The lid-side ones are placed second and fourth.
    lid = ('magnet5:2', 'magnet5:4', 'magnet2', 'caseTop')
    add(s, 'storage-case', tray, skip=lid)
    over = Matrix.Translation((2.9, .4, 1.64)) @ Matrix.Rotation(math.radians(-10), 4, 'Z') @ Matrix.Rotation(math.pi, 4, 'Y')
    add(s, 'storage-case', over, skip=('caseBottom', 'magnet5:1', 'magnet5:3', 'board', 'earringHoop', 'cell', 'earwire', 'lever', 'rivet'))
    backdrop(s, 0, (.55, .52, .47), 26)
    softboxes(s, (0, 0, .8), .85)

def tool():
    s = shot('alignment-tool', (-10.5, -14.5, 9.5), (0, 0, 1.45), 82, (1700, 1700))
    add(s, 'alignment-tool', Matrix.Translation((0, 0, .67)), move=dict(board=(0, 0, 10), earringHoop=(0, 0, 5), alignTop=(0, 0, 20)))
    backdrop(s, 0, (.55, .55, .54), vertical=False)
    softboxes(s, (0, 0, 1.2), .85)

def board_shot(name, flip):
    s = shot(name, (0, -3.2, 13), (0, 0, 0), 150, (1800, 1800))
    add(s, 'earring-hoop', Matrix.Rotation(math.pi if flip else 0, 4, 'Y'), skip=('earringHoop', 'cell', 'earwire', 'lever', 'rivet'))
    backdrop(s, -.46 if not flip else -.21, (.60, .60, .59), vertical=False)
    softboxes(s, (0, 0, 0), .75)
    area(s, 'Overhead card', (0, 5.5, 16), (0, 0, 0), (9, 5), 160)     # what flat metal faces reflect towards the camera

# solidcraft/magnet_press.py: a press for the small magnets in the storage case's lid.
SPOTS, FLUSH = ((-.2, -13.8), (.2, 13.8)), 4.3

def halved(mesh, side=1):
    """The half of a mesh on one side of x = 0, closed over the cut: `side` 1 cuts x > 0 away."""
    name = f'{mesh.name}, cut'
    if name in bpy.data.meshes: return bpy.data.meshes[name]
    b = bmesh.new()
    bmesh.ops.create_cube(b, size=20, matrix=Matrix.Translation((10 * side, 0, 0)))
    return carved(mesh, b, name)

def insert():
    """A heat-set M3 insert, 4.6 x 5.5 mm, its lower end at z = 0."""
    mesh = bpy.data.meshes.get('M3 insert')
    if mesh: return mesh
    b, rings, n = bmesh.new(), [], 48
    for r, z in ((1.45, 0), (2.05, 0), (2.3, .4), (2.3, 2.2), (1.95, 2.4), (1.95, 3.1), (2.3, 3.3), (2.3, 5.1), (2.05, 5.5), (1.45, 5.5)):
        rings.append([b.verts.new((r * CM * math.cos(i * math.tau / n), r * CM * math.sin(i * math.tau / n), z * CM)) for i in range(n)])
    for a, c in zip(rings, rings[1:] + rings[:1]):
        for i in range(n): b.faces.new((a[i], a[(i + 1) % n], c[(i + 1) % n], c[i]))
    bmesh.ops.recalc_face_normals(b, faces=b.faces)
    mesh = bpy.data.meshes.new('M3 insert')
    b.to_mesh(mesh); b.free()
    mesh.materials.append(principled('Brass', (.80, .56, .22), .28, 1.))
    return mesh

def magnet_press(scene, root, slid=0., tips=(FLUSH, FLUSH), magnets=(FLUSH, FLUSH), cut=False):
    """The magnet press with a lid in it. The bridge is `slid` mm out, the screws' points are `tips` mm up and the small
    magnets' tops `magnets` mm up. A screw pressing lifts the bridge against its rails."""
    half = halved if cut else (lambda m, side=1: m)
    folder = 'magnet-press'
    lift = .25 if not slid else 0
    put(scene, 'Magnet press base', half(necklace_part('base', 'tool_base', folder)), root)
    over = root @ mm(0, -slid, lift)
    put(scene, 'Magnet press bridge', half(necklace_part('bridge', 'tool_top', folder)), over)
    green = tinted_case('Console green', 'printed')['caseTop']
    put(scene, 'Case lid', half(MESHES[green], -1), root @ mm(0, 0, 16.4) @ Matrix.Rotation(math.pi, 4, 'Y'))
    for (x, y), tip, top in zip(SPOTS, tips, magnets):
        if cut: x = .03                              # just proud of the cut, so their edges show
        put(scene, 'Magnet under the lid', MESHES['magnet5'], root @ mm(x, y, -2.1))
        put(scene, 'Small magnet', MESHES['magnet2'], root @ mm(x, y, top - .5))
        put(scene, 'Insert', half(insert()), over @ mm(x, y, 13.0))
        up = root @ mm(x, y - slid, tip + 20)
        put(scene, 'M3 x 20', screw(), up @ Matrix.Rotation(math.pi, 4, 'X'))
        put(scene, 'Knob', half(necklace_part('knob', 'tool_base', folder)), up @ mm(0, 0, -1.2))

def magnet_press_open():
    s = see_through_shot('press-magnets', (-3.5, -20, 16.5), (2.0, -.3, .5), 56, (2000, 1500), 14)
    magnet_press(s, Matrix.Rotation(math.radians(74), 4, 'Z'), slid=52, tips=(9.6, 9.6), magnets=(4.55, 4.55))
    backdrop(s, -.64, (.62, .62, .60), 30)
    softboxes(s, (1, 0, .6), 1.0)

def magnet_press_closed():
    s = see_through_shot('press-magnets-closed', (-7.5, -12.5, 9.5), (.2, -.2, .5), 52, (2000, 1500), 14)
    magnet_press(s, Matrix.Rotation(math.radians(74), 4, 'Z'))
    backdrop(s, -.64, (.62, .62, .60), 30)
    softboxes(s, (0, 0, .8), 1.0)

def tweezers(scene, at, heading, slope):
    """A pair of plastic tweezers with their points either side of `at`."""
    a, e = math.radians(heading), math.radians(slope)
    way = Vector((math.cos(a) * math.cos(e), math.sin(a) * math.cos(e), math.sin(e)))
    side = Vector((-math.sin(a), math.cos(a), 0))
    b = bmesh.new()
    for s in (-1, 1):
        arm = way * 90 + side * s * 5
        where = Matrix.Translation((Vector(at) + side * s * 1.35 + arm / 2) * CM) @ arm.to_track_quat('Z', 'X').to_matrix().to_4x4()
        bmesh.ops.create_cone(b, segments=32, cap_ends=True, radius1=.35 * CM, radius2=2.2 * CM, depth=arm.length * CM, matrix=where)
    for f in b.faces: f.smooth = len(f.verts) == 4
    mesh = bpy.data.meshes.new('Tweezers')
    b.to_mesh(mesh); b.free()
    mesh.materials.append(principled('Tweezers, white plastic', (.78, .78, .76), .4))
    put(scene, 'Tweezers', mesh, Matrix())

def magnet_press_reach():
    """Both screws up, seen from the lid's end, with tweezers on the nearer magnet."""
    s = see_through_shot('press-magnets-reach', (-5.2, -12.5, 9.6), (0, -.75, .75), 82, (2000, 1500), 22)
    magnet_press(s, Matrix(), tips=(9.4, 9.4), magnets=(4.55, 4.55))
    tweezers(s, (-.2, -13.8, 4.5), -72, 38)
    backdrop(s, -.64, (.62, .62, .60), 30)
    softboxes(s, (0, 0, .8), 1.0)

# solidcraft/magnet_jaws.py: tools for the jaws of a pair of pliers, which press the 5 x 3 mm magnets into the storage
# case. In the tools' own axes, x is along the jaw and the case's corner points along it.
JAW_FACE, JAW_TOP, JAW_RIDGE = 17., 13.4, 9.

def steel_jaw():
    """A plain steel bar in place of a jaw: 6.35 mm thick, its working edge on z = 0, its tip at x = -6.7."""
    mesh = bpy.data.meshes.get('Steel jaw')
    if mesh: return mesh
    b, outline = bmesh.new(), [(-6.7, 0), (46, 0), (46, -17), (30, -17), (8, -13), (-5.2, -7)]
    face = b.faces.new([b.verts.new((x * CM, -3.2 * CM, z * CM)) for x, z in outline])
    side = bmesh.ops.extrude_face_region(b, geom=[face])
    bmesh.ops.translate(b, verts=[v for v in side['geom'] if isinstance(v, bmesh.types.BMVert)], vec=(0, 6.35 * CM, 0))
    bmesh.ops.recalc_face_normals(b, faces=b.faces)
    bmesh.ops.bevel(b, geom=list(b.edges), offset=.4 * CM, segments=3, affect='EDGES')
    mesh = bpy.data.meshes.new('Steel jaw')
    b.to_mesh(mesh); b.free()
    mesh.materials.append(principled('Chrome vanadium steel', (.42, .43, .45), .32, 1.))
    return mesh

def jaws_on(scene, root, kind, up, cut=0, jaws=True):
    """The cradle, a lid or a tray with its corner in it, and the nose `up` mm above home with a magnet on its tip.
    `cut` 1 or -1 cuts away the half on the -y or +y side."""
    folder = 'magnet-jaws'
    def front(m, over=1):                           # the nose is turned over about x, so its near half is its other one
        return without(m, f'cut {cut * over}', (0, -100 * cut * over, 0), (300, 200, 200)) if cut else m
    mouth = dict(lid=5.1, tray=11.2)[kind]
    green = tinted_case('Console green', 'printed')
    corner = Matrix.Rotation(math.radians(-135 if kind == 'lid' else -45), 4, 'Z') @ mm(13.5 * (1 if kind == 'lid' else -1), -31, 0)
    turned = mm(0, 0, 16.4) @ Matrix.Rotation(math.pi, 4, 'Y') if kind == 'lid' else Matrix()
    case = MESHES[green['caseTop' if kind == 'lid' else 'caseBottom']].copy()
    case.transform(corner @ turned)
    put(scene, 'Storage case', front(case), root)
    low, high = root @ mm(0, 0, -JAW_TOP), root @ mm(0, 0, mouth + up + JAW_FACE) @ Matrix.Rotation(math.pi, 4, 'X')
    for name, colour, at in (('cradle', 'tool_base', low), (f'{kind}-nose', 'tool_top', high)):
        put(scene, f'Magnet jaws {name}', front(necklace_part(name, colour, folder), -1 if at is high else 1), at)
        if jaws: put(scene, 'Jaw', steel_jaw(), at @ mm(0, 0, JAW_RIDGE))
        if not cut:
            for x in (-3.6, 2.2): put(scene, 'Wall magnet', MESHES['magnet5'], at @ mm(x, -5.35, 3.5) @ ON_EDGE)
    put(scene, 'Holding magnet', MESHES['magnet5'], high @ mm(0, 0, JAW_FACE - .4 - 1.5))
    put(scene, 'Case magnet', MESHES['magnet5'], high @ mm(0, 0, JAW_FACE + 1.5))

def magnet_jaws_parts():
    """The four parts, and the loader over the tray nose with a magnet on its way in."""
    s = see_through_shot('magnet-jaws', (-6.5, -15.5, 11.0), (-.35, .1, 2.05), 58, (2000, 1500), 16)
    turn = Matrix.Rotation(math.radians(25), 4, 'Z')
    for name, colour, x, y in (('cradle', 'tool_base', -3.3, -.2), ('lid-nose', 'tool_top', -.6, -.6), ('tray-nose', 'tool_top', 2.1, .3)):
        at = Matrix.Translation((x, y, 0)) @ turn
        put(s, name, necklace_part(name, colour, 'magnet-jaws'), at)
        if name == 'lid-nose': put(s, 'Case magnet', MESHES['magnet5'], at @ mm(0, 0, JAW_FACE + 1.5))
        if name == 'tray-nose':
            put(s, 'loader', necklace_part('loader', 'tool_base', 'magnet-jaws'), at @ mm(0, 0, JAW_TOP + 28) @ Matrix.Rotation(math.pi, 4, 'X'))
            put(s, 'Case magnet', MESHES['magnet5'], at @ mm(0, 0, JAW_TOP + 36))
    backdrop(s, 0, (.62, .62, .60), 30)
    softboxes(s, (0, 0, .9), 1.0)

def magnet_jaws_use():
    s = see_through_shot('magnet-jaws-tray', (-5.5, -15.0, 6.6), (.75, .3, 1.15), 68, (2000, 1500), 16)
    jaws_on(s, Matrix.Rotation(math.radians(28), 4, 'Z'), 'tray', 9.)
    backdrop(s, -3.4, (.62, .62, .60), 30)
    softboxes(s, (0, 0, .8), 1.0)

def magnet_jaws_section():
    """Cut along the jaws: a tray's magnet at its hole on the left, a lid's magnet home on the right."""
    s = see_through_shot('magnet-jaws-section', (0, -20, 3.2), (0, 0, .95), 68, (2400, 1200), 24)
    jaws_on(s, Matrix.Translation((-1.7, 0, 0)), 'tray', 3.05, cut=1, jaws=False)
    jaws_on(s, Matrix.Translation((1.7, 0, 0)) @ Matrix.Rotation(math.pi, 4, 'Z'), 'lid', 0, cut=-1, jaws=False)
    backdrop(s, -1.6, (.62, .62, .60), 30)
    softboxes(s, (0, 0, .8), 1.0)

def magnet_press_section():
    """Cut through the middle: one screw still up, the other with its magnet home."""
    s = see_through_shot('press-magnets-section', (1.2, -20, 6.2), (0, 0, 1.05), 72, (2200, 1200), 20)
    magnet_press(s, Matrix.Rotation(-math.pi / 2, 4, 'Z'), tips=(9.3, FLUSH), magnets=(4.55, FLUSH), cut=True)
    backdrop(s, -.64, (.62, .62, .60), 30)
    softboxes(s, (0, 0, .8), 1.0)

SHOTS = {'necklace-ideas': necklace_ideas, 'necklace-backs': necklace_backs, 'necklace-lock': necklace_lock, 'wearables': wearables, 'attachment-test': attachment, 'attachment-test-2': attachment_second, 'attachment-case': attachment_case, 'necklace-ring': ring_necklace_shot, 'necklace-ring-top': ring_necklace_top, 'necklace-ring-31': wide_ring_shot, 'necklace-ring-31-top': wide_ring_top, 'press-tool': press_open, 'press-tool-plate': press_parts, 'press-tool-closed': press_closed, 'magnet-jaws': magnet_jaws_parts, 'magnet-jaws-tray': magnet_jaws_use, 'magnet-jaws-section': magnet_jaws_section, 'press-magnets': magnet_press_open, 'press-magnets-closed': magnet_press_closed, 'press-magnets-section': magnet_press_section, 'press-magnets-reach': magnet_press_reach, 'necklace-case': pendant_case, 'necklace-case-A': lambda: wear_case_open('A', 'necklace-case-A'), 'necklace-case-B': lambda: wear_case_open('B', 'necklace-case-B'), 'necklace-case-C': slide_open, 'necklace-case-C-shut': slide_shut, **{f'necklace-case-C-field-{o}': lambda o=o: field_shot(o) for o in (10, 3, 0)}, 'necklace-case-C-snap': snap_scene, 'necklace-case-C-apart': slide_apart, 'earring-case-single': lambda: wear_case_open('E', 'earring-case-single', (-.05, -.15, .5), 80), 'earring-case-single-shut': single_shut, 'earring-case-single-pause': single_paused, 'earring-case-single-sealed': single_sealed, 'necklace-cases-closed': cases_closed, 'necklace-case-A-exploded': case_exploded, 'necklace-case-A-printed': printed_open, 'necklace-case-A-printed-closed': printed_closed, 'attachment-case-plate': attachment_case_plate, 'earring-front': earring_front, 'earring-front-and-back': earring_pair, 'earring-cover': earring_cover, 'cover-battery': cover_battery, 'cover-inside': cover_inside,
         'leds-0201-concept': leds_concept, 'leds-0201-compare': leds_compare,
         'case-translucent-colours': case_colours, 'case-translucent-finishes': case_finishes,
         'case-translucent-green': case_green, 'case-translucent-teal': case_teal,
         'earring-exploded': exploded, 'case-open': case_open, 'alignment-tool': tool,
         'board-front': lambda: board_shot('board-front', False), 'board-back': lambda: board_shot('board-back', True)}

first = bpy.context.scene
for make in SHOTS.values(): make()
bpy.context.window.scene = bpy.data.scenes['earring-front']
bpy.data.scenes.remove(first)
bpy.data.orphans_purge(do_recursive=True)
BOARD.use_fake_user = True

prefs = bpy.context.preferences.addons['cycles'].preferences
for kind in ['METAL', 'OPTIX', 'CUDA', 'HIP']:
    try: prefs.compute_device_type = kind
    except TypeError: continue
    prefs.get_devices()
    for d in prefs.devices: d.use = d.type == kind
    for s in bpy.data.scenes: s.cycles.device = 'GPU'
    break

if not DRAFT: bpy.ops.wm.save_as_mainfile(filepath=str(HERE / 'halo-90.blend'), compress=True)
if '--build-only' not in ARGS:
    out = DATA / 'draft' if DRAFT else HERE / 'images'
    for name in [a for a in ARGS if not a.startswith('-')] or SHOTS:
        s = bpy.data.scenes[name]
        if name == 'necklace-case-C-snap':
            if '--film' in ARGS: render_snap(s, DATA / ('film-draft' if DRAFT else 'film'))
            continue
        # Pictures of ideas sit beside the documents about them.
        folder = HERE.parent.parent / 'docs/concepts' if name.startswith(('leds', 'case-translucent', 'wearables', 'attachment', 'necklace', 'press', 'magnet-jaws', 'earring-case-single')) and not DRAFT else out
        s.render.filepath = str(folder / f'{name}.jpg')
        bpy.ops.render.render(write_still=True, scene=name)
        print('rendered', name, flush=True)
