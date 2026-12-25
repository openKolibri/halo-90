"""Model the robot that sits for the second portrait, and render it as the picture the painting copies. Run inside Blender:

    blender -b --factory-startup -P store/ads/robot/head.py -- out.png [--draft] [--save=robot.blend]

It is a design of its own: a chrome skull with camera eyes, a ram that shuts the jaw and an ear mount with a hole for the wire of
the earring. It sits as the first sitter does, turned over its shoulder, and the hole is at the same place, so that the earring's
render fits both. Millimetres of a real head: a to its left, f to the front, u up, from the middle of the head at eye level.
The skull is worked out as distances to rounded bodies, cut and melted into one another; the hardware is plain solids.
"""
import sys, math
from pathlib import Path
import numpy as np, bpy, openvdb
from mathutils import Vector
ARGV = sys.argv[sys.argv.index('--') + 1:]; DRAFT = '--draft' in ARGV
YAW, ROLL = math.radians(34), math.radians(-2)
AT = 996, 1183                                              # the sitter's px where a = f = u = 0
X0, Y0, X1, Y1 = 330, 290, 1790, 2770                       # the painted part
bpy.ops.wm.read_factory_settings(use_empty=True); S = bpy.context.scene

def V(p):
    """From the head to the room, cm: x to our right, y away from us, z up."""
    p = np.asarray(p, float); a, f, u = p[..., 0], p[..., 1], p[..., 2]
    x, w = a * math.cos(YAW) - f * math.sin(YAW), a * math.sin(YAW) + f * math.cos(YAW)
    return np.stack([x * math.cos(ROLL) - u * math.sin(ROLL), -w, x * math.sin(ROLL) + u * math.cos(ROLL)], -1) / 10

def R(x, depth, v): return np.array([x, -depth, v]) / 10     # straight from the picture, mm: right, towards us, up

# ---------------------------------------------------------------- distances
def ell(p, c, r): q = [(p[i] - c[i]) / r[i] for i in range(3)]; k = np.sqrt(q[0] ** 2 + q[1] ** 2 + q[2] ** 2); return (k - 1) * min(r) * (.5 + .5 * np.clip(k, 0, 2))
def rod(p, a, b, r, r2=None):
    a, b = np.array(a, float), np.array(b, float); d = b - a; t = np.clip(sum((p[i] - a[i]) * d[i] for i in range(3)) / (d @ d), 0, 1)
    return np.sqrt(sum((p[i] - a[i] - t * d[i]) ** 2 for i in range(3))) - (r + ((r if r2 is None else r2) - r) * t)
def melt(a, b, k): h = np.clip(.5 + .5 * (b - a) / k, 0, 1); return b + (a - b) * h - k * h * (1 - h)
def cut(a, b, k): return -melt(-a, b, k)
def groove(d, plane, wide, deep): return np.maximum(d, -np.maximum(np.abs(plane) - wide, -(d + deep)))

def grid(lo, hi, step):
    n = [int((h - l) / step) + 1 for l, h in zip(lo, hi)]
    ax = [np.linspace(l, l + (m - 1) * step, m, dtype='f4') for l, m in zip(lo, n)]
    return np.meshgrid(*ax, indexing='ij', sparse=True)

def solid(name, d, lo, step, material, mirror=False, smooth=2):
    """A mesh of where the distance is zero."""
    g = openvdb.FloatGrid(float(4 * step)); g.copyFromArray(np.clip(np.broadcast_to(d, d.shape), -4 * step, 4 * step).astype('f4'))
    p, tri, quad = g.convertToPolygons(isovalue=0., adaptivity=0.) if hasattr(g, 'convertToPolygons') else (*g.convertToQuads(isovalue=0.), None)[:3]
    if quad is None: quad, tri = tri, np.empty((0, 3), int)
    me = bpy.data.meshes.new(name); me.from_pydata(V(p * step + np.array(lo)).tolist(), [], quad.tolist() + tri.tolist())
    return put(name, me, material, smooth)

def put(name, me, material, smooth=0):
    me.polygons.foreach_set('use_smooth', np.ones(len(me.polygons), bool)); me.materials.append(material); o = bpy.data.objects.new(name, me); S.collection.objects.link(o)
    if smooth: m = o.modifiers.new('even', 'SMOOTH'); m.factor, m.iterations = .5, smooth
    return o

def turned(name, a, b, profile, material, n=64):
    """A body of revolution from a to b (room, cm): profile is (share of the way, radius in mm)."""
    a, b = Vector(a), Vector(b); z = (b - a); L = z.length; z.normalize(); x = z.orthogonal().normalized(); y = z.cross(x)
    v = [tuple(a + z * L * t + (x * math.cos(2 * math.pi * i / n) + y * math.sin(2 * math.pi * i / n)) * r / 10) for t, r in profile for i in range(n)]
    f = [(k * n + i, k * n + (i + 1) % n, (k + 1) * n + (i + 1) % n, (k + 1) * n + i) for k in range(len(profile) - 1) for i in range(n)]
    v += [tuple(a + z * L * profile[0][0]), tuple(a + z * L * profile[-1][0])]; e = len(v); m = (len(profile) - 1) * n
    f += [(e - 2, (i + 1) % n, i) for i in range(n)] + [(e - 1, m + i, m + (i + 1) % n) for i in range(n)]
    me = bpy.data.meshes.new(name); me.from_pydata(v, [], f); me.validate(); o = put(name, me, material)
    bv = o.modifiers.new('edge', 'BEVEL'); bv.width, bv.segments, bv.limit_method, bv.angle_limit = .06, 2, 'ANGLE', math.radians(40)
    o.modifiers.new('normals', 'WEIGHTED_NORMAL'); return o
def bar(name, a, b, r, material): return turned(name, a, b, [(0, r * .8), (0, r), (1, r), (1, r * .8)], material)
def ring(name, c, axis, R_, r, material):
    bpy.ops.mesh.primitive_torus_add(location=c, major_radius=R_ / 10, minor_radius=r / 10, major_segments=72, minor_segments=20); o = bpy.context.object; o.rotation_mode = 'QUATERNION'
    o.rotation_quaternion = Vector(axis).to_track_quat('Z', 'Y'); o.data.materials.append(material); o.name = name; bpy.ops.object.shade_smooth(); return o
def ball(name, c, r, material):
    bpy.ops.mesh.primitive_uv_sphere_add(location=c, radius=r / 10, segments=64, ring_count=32); o = bpy.context.object; o.data.materials.append(material); o.name = name; bpy.ops.object.shade_smooth(); return o
def cable(name, points, r, material):
    c = bpy.data.curves.new(name, 'CURVE'); c.dimensions, c.bevel_depth, c.bevel_resolution, c.resolution_u = '3D', r / 10, 6, 24; s = c.splines.new('NURBS'); s.points.add(len(points) - 1)
    for q, p in zip(s.points, points): q.co = (*p, 1)
    s.use_endpoint_u, s.order_u = True, 4; c.materials.append(material); o = bpy.data.objects.new(name, c); S.collection.objects.link(o); return o

def metal(name, colour, rough, worn=.10):
    m = bpy.data.materials.new(name); m.use_nodes = True; t, b = m.node_tree, m.node_tree.nodes['Principled BSDF']
    b.inputs['Base Color'].default_value, b.inputs['Metallic'].default_value = (*colour, 1), 1
    n = t.nodes.new('ShaderNodeTexNoise'); n.inputs['Scale'].default_value, n.inputs['Detail'].default_value = .9, 6; k = t.nodes.new('ShaderNodeMapRange')
    k.inputs['To Min'].default_value, k.inputs['To Max'].default_value = max(rough - worn, .04), rough + worn; t.links.new(n.outputs[0], k.inputs['Value']); t.links.new(k.outputs[0], b.inputs['Roughness']); return m
def glow(name, colour, strength):
    m = bpy.data.materials.new(name); m.use_nodes = True; b = m.node_tree.nodes['Principled BSDF']; b.inputs['Base Color'].default_value = (0, 0, 0, 1)
    b.inputs['Emission Color'].default_value, b.inputs['Emission Strength'].default_value = (*colour, 1), strength; return m
chrome, steel, dark = metal('Chrome', (.80, .79, .77), .17), metal('Steel', (.50, .50, .50), .28), metal('Gunmetal', (.085, .085, .09), .38)
hose = metal('Hose', (.30, .29, .28), .34); t = hose.node_tree; n = [t.nodes.new('ShaderNodeTexWave') for _ in (0, 1)]; co = t.nodes.new('ShaderNodeTexCoord'); mx = t.nodes.new('ShaderNodeMath'); bp = t.nodes.new('ShaderNodeBump'); mx.operation = 'MAXIMUM'
for k, w in enumerate(n): w.bands_direction = 'DIAGONAL'; w.inputs['Scale'].default_value = 3.2; mp = t.nodes.new('ShaderNodeMapping'); mp.inputs['Scale'].default_value = (1, 1, (1, -1)[k]); t.links.new(co.outputs['Object'], mp.inputs[0]); t.links.new(mp.outputs[0], w.inputs[0]); t.links.new(w.outputs[1], mx.inputs[k])
bp.inputs['Distance'].default_value = .08; t.links.new(mx.outputs[0], bp.inputs['Height']); t.links.new(bp.outputs[0], t.nodes['Principled BSDF'].inputs['Normal'])
glass = metal('Lens', (.03, .02, .02), .08, .02); red, ember = glow('Eye', (1, .012, .004), 1.5), glow('Pupil', (1, .10, .035), 5); ivory = metal('Ivory', (.62, .52, .36), .32); ivory.node_tree.nodes['Principled BSDF'].inputs['Metallic'].default_value = 0; brass = metal('Brass', (.62, .42, .18), .26)

# ---------------------------------------------------------------- the skull
step = 1.1 if DRAFT else .8; lo = (-88, -112, -122)
def block(p, c, r, k):
    """Between an ellipsoid (k = 2) and a box (k large)."""
    q = [np.abs((p[i] - c[i]) / r[i]) for i in range(3)]; m = (q[0] ** k + q[1] ** k + q[2] ** k) ** (1 / k); return (m - 1) * min(r) * (.5 + .5 * np.clip(m, 0, 2))
def skull(p):
    q = (np.abs(p[0]), p[1], p[2]); a, f, u = q
    d = block(q, (0, -15, 38), (68, 90, 66), 2.35)                                                   # the dome
    mask = block(q, (0, 6, -4), (70, 77, 41), 3.0)                                                   # one plate from the brow over the cheek to the ear
    mask = cut(mask, rod((a, f, u), (62, 88, -58), (78, -30, -44), 17), 5)                              # its lower edge rises to the back
    d = melt(d, mask, 7)
    slant = u - .26 * (a - 30)
    d = melt(d, rod((a, f, slant), (6, 80, 13), (54, 62, 14), 8, 6.5), 7)                                  # the frown
    d = melt(d, block(q, (0, 55, -46), (28.5, 31, 24), 2.5), 5)                                       # upper jaw
    d = melt(d, rod(q, (0, 83, 8), (0, 90, -16), 6, 4.5), 5)                                        # bridge of the nose
    d = cut(d, block((a, f, slant), (32, 88, -5), (22.5, 40, 14.5), 2.6), 3.5)                           # eye sockets
    d = cut(d, block((a - .22 * (u + 32), f, u), (7.5, 98, -33), (6, 24, 14), 2.4), 2.5)                      # nose
    d = cut(d, ell(q, (46, 66, -58), (15, 24, 17)), 4)                                              # room for the mouth's rams
    d = cut(d, block(q, (76, -22, 38), (13, 27, 22), 3.2), 3)                                          # the opening at the temple
    seam = u - (37 - 13 * np.exp(-(a / 27) ** 2) + .10 * (40 - f)); d = np.where(f > 0, groove(d, seam, .9, 2.6), d)            # seams between the plates
    d = np.where(f > 0, groove(d, np.sqrt((a - 34) ** 2 + (f - 20) ** 2) - 17, .7, 2.0), d); d = np.where((u > 60) & (np.abs(p[0]) < 60), groove(d, f + 6, .8, 2.2), d)
    d = cut(d, block((a, f, u + .5 * (f - 70)), (10.5, 72, 62), (4.6, 12, 13), 2.6), 2)                       # two vents in the forehead
    for c, w in (((70, 26, 20), 4.2), ((69, 36, -24), 3.4), ((64, 50, 24), 2.6)): d = cut(d, np.sqrt((f - c[1]) ** 2 + (u - c[2]) ** 2) - w + 60 * (a < 40), .8)
    return d
p = grid(lo, (88, 100, 122), step); o = solid('Skull', skull(p), lo, step, chrome); o.data.materials.append(dark)
# the walls of the hollows are of darker metal
q = np.empty(len(o.data.polygons) * 3, 'f4'); o.data.polygons.foreach_get('center', q); q = q.reshape(-1, 3) * 10; x, w, z = q[:, 0], -q[:, 1], q[:, 2]
x, z = x * math.cos(ROLL) + z * math.sin(ROLL), -x * math.sin(ROLL) + z * math.cos(ROLL); a, f, u = np.abs(x * math.cos(YAW) + w * math.sin(YAW)), -x * math.sin(YAW) + w * math.cos(YAW), z
deep = (block((a, f, u - .26 * (a - 30)), (32, 88, -5), (22.5, 40, 14.5), 2.6) < .3) & (f < 74) | (block((a - .22 * (u + 32), f, u), (7.5, 98, -33), (6, 24, 14), 2.4) < .3) & (f < 84) | (block((a, f, u), (76, -22, 38), (13, 27, 22), 3.2) < .3) & (a < 65)
o.data.polygons.foreach_set('material_index', deep.astype('i4'))
def jaw(p):
    q = (np.abs(p[0]), p[1], p[2]); a, f, u = q
    d = rod(q, (63, 2, -30), (57, 14, -74), 10, 11); d = melt(d, rod(q, (57, 14, -74), (30, 62, -91), 11, 11.5), 9)
    d = melt(d, block(q, (0, 58, -96), (31, 29, 15.5), 2.7), 8); d = melt(d, rod(q, (0, 80, -84), (18, 74, -83), 5, 5), 5)
    d = cut(d, block((a, f + .25 * (u + 95), u), (0, 94, -97), (13, 8.5, 9.5), 2.6), 1.5)                         # a shield let into the chin
    for c, w in (((60, 6, -52), (14, 7, 12)), ((52, 34, -84), (16, 9, 5)), ((33, 68, -93), (9, 7, 6))): d = cut(d, block(q, c, w, 2.8), 2)     # lightening holes
    return d
lj = (-82, -20, -120); p = grid(lj, (82, 100, -14), step); solid('Jaw', jaw(p), lj, step, chrome)
def teeth(p, u0, high, shift):
    d = np.full(np.broadcast_shapes(*(x.shape for x in p)), 99., 'f4')
    for k in np.arange(-5, 6) + shift:
        w = k * .255; c = (27.5 * math.sin(w), 45 + 39 * math.cos(w), u0); big = 1.16 if abs(k) < 1 else .96 if abs(k) < 2.2 else 1.04
        n, t = (math.sin(w), math.cos(w)), (math.cos(w), -math.sin(w)); x, y = p[0] - c[0], p[1] - c[1]
        d = np.minimum(d, block((x * t[0] + y * t[1], x * n[0] + y * n[1], p[2] - c[2]), (0, 0, 0), (3.85 * big, 4.2, high * big), 3.6))
    return d
lt = (-38, 38, -92); p = grid(lt, (38, 94, -48), .6); solid('Teeth', np.minimum(teeth(p, -62.5, 7.6, .5), teeth(p, -76.0, 7.0, .5)), lt, .6, ivory, smooth=1)
bone = [(math.sin(w) * 27, 46 + 33 * math.cos(w)) for w in np.linspace(-1.5, 1.5, 9)]
for u in (-56, -82.5): cable('Gum', [V((a, f, u)) for a, f in bone], 3.6, steel)
bpy.ops.mesh.primitive_uv_sphere_add(radius=1, segments=48, ring_count=24); o = bpy.context.object; o.data.materials.append(dark); o.name = 'Inside'      # nothing shows through the holes
for v in o.data.vertices: v.co = V(np.array(v.co) * (40, 44, 52) + (0, 16, -26))

# ---------------------------------------------------------------- eyes, ram, ear mount
for s in (1, -1):
    c, e = np.array((31. * s, 60, -4)), np.array((.10, 1, .0)) / math.hypot(.10, 1)                      # it looks at us, past its own shoulder
    turned('Eye housing', V(c - e * 14), V(c + e * 7), [(0, 13), (.6, 13), (.75, 11.5), (1, 10.8), (1, 8.8), (.9, 8.4)], steel); turned('Eye', V(c), V(c + e * 9), [(0, 8.4), (.7, 8.4), (.92, 7.2), (1, 4.5)], red); turned('Pupil', V(c + e * 8), V(c + e * 9.6), [(0, 3.4), (1, 2.6)], ember)
    for w in (.6, 2.4, 3.9, 5.6): q = c + (14.5 * math.cos(w), 4, 9.5 * math.sin(w)); turned('Eye bolt', V(q - e * 8), V(q), [(0, 2), (.9, 2), (1, 1.2)], steel, 20)
    top, foot = np.array((37. * s, 74, -44)), np.array((33. * s, 74, -86))                                         # the little ram at the corner of the mouth
    turned('Mouth ram', V(top), V(foot), [(0, 3.4), (.55, 3.4), (.57, 1.7), (1, 1.7)], steel, 32); ball('Mouth pin', V(top), 4.4, chrome); ball('Mouth pin', V(foot), 3.8, chrome); bar('Mouth stay', V((46 * s, 60, -42)), V((39 * s, 70, -70)), 1.8, chrome)
    for k in range(3): turned('Temple works', V((60 * s, -40 + 17 * k, 30 + 6 * (k % 2))), V((70 * s, -40 + 17 * k, 30 + 6 * (k % 2))), [(0, 8), (.7, 8), (1, 6), (1, 2.5), (.7, 2.2)], (steel, brass, steel)[k], 40)
    bar('Temple rod', V((67 * s, -46, 50)), V((67 * s, 4, 46)), 2.6, chrome)
    a, b = np.array((61. * s, 38, -36)), np.array((55. * s, 36, -80))                                         # the ram beside the jaw
    turned('Ram', V(a), V(b), [(0, 5.2), (.05, 5.8), (.52, 5.8), (.55, 5), (.55, 3), (.9, 3)], steel); turned('Ram rod', V(a + (b - a) * .5), V(b), [(0, 2.9), (1, 2.9)], chrome)
    for q, r in ((a, 5.5), (b, 5)): turned('Pin', V(q - np.array((5 * s, 0, 0))), V(q + np.array((7 * s, 0, 0))), [(0, r), (.8, r), (1, r - 1), (1, r * .5), (.86, r * .45)], brass if r == 5.5 else steel)
ear = np.array((74., -6, -34))
turned('Ear', V(ear - (8, 0, 0)), V(ear + (8, 0, 0)), [(0, 25), (.62, 25), (.72, 24), (.72, 20.5), (.62, 20), (.62, 15.5), (.82, 15), (.95, 13), (.95, 8), (.80, 7), (.80, 3.4), (1.0, 3), (1.0, 0.1)], chrome, 96)
for k in range(8): w = k * math.pi / 4 + .2; q = ear + (3.0, 17.9 * math.sin(w), 17.9 * math.cos(w)); turned('Ear bolt', V(q - (3, 0, 0)), V(q + (.8, 0, 0)), [(0, 1.7), (1, 1.6)], brass, 20)
# the plate that takes the earring: its hole is where the first sitter's lobe has one
hole = np.array([(1309 - AT[0]) / 6, 0, -(1526 - AT[1]) / 6]); near = 62.
lp = (hole[0] - 22, near - 8, hole[2] - 16); q = np.meshgrid(*[np.arange(l, l + n, .4, dtype='f4') for l, n in zip(lp, (60, 18, 48))], indexing='ij', sparse=True)
post = V(ear); turned('Post', R(hole[0] + 21, 40, hole[2] + 20), R(hole[0] + 21, near + 3, hole[2] + 20), [(0, 5.5), (.9, 5.5), (1, 4), (1, 1.6), (.93, 1.4)], steel, 40)
at = (q[0] - hole[0], q[1] - near, q[2] - hole[2]); arm = rod((at[0], at[1] * 0, at[2]), (0, 0, 0), (22, 0, 21), 9.2, 10.5); plate = np.maximum(arm, np.abs(at[1]) - 1.5)
plate = -melt(-plate, np.sqrt(at[0] ** 2 + at[2] ** 2) - 1.7, .5); plate = groove(plate, np.abs(np.sqrt(at[0] ** 2 + at[2] ** 2) - 4.6), .5, .8)
g_ = openvdb.FloatGrid(1.6); g_.copyFromArray(np.clip(plate, -1.6, 1.6).astype('f4')); v, quad = g_.convertToQuads(isovalue=0.); v = v * .4 + np.array(lp)
me = bpy.data.meshes.new('Lobe'); me.from_pydata(np.stack([v[:, 0], -v[:, 1], v[:, 2]], 1).__truediv__(10).tolist(), [], quad.tolist()); put('Lobe', me, chrome, 2)

# ---------------------------------------------------------------- the neck, down into the collar
for i in range(8):
    t = i / 7; c = np.array((22 + 14 * t, -22 - 2 * t, -72 - 88 * t)); turned('Vertebra', R(*(c + (0, 0, 5))), R(*(c - (0, 0, 5))), [(0, 15), (.15, 20 + 2 * t), (.75, 20 + 2 * t), (.95, 14)], steel)
    turned('Disc', R(*(c - (0, 0, 4))), R(*(c - (0, 0, 9))), [(0, 12), (1, 12)], dark)
for top, foot, r in (((-4, 26, -92), (2, 22, -168), 6.5), ((44, 24, -74), (58, 20, -168), 7.5), ((66, -4, -62), (80, -4, -168), 6)):
    top, foot = np.array(top, float), np.array(foot, float); mid = top + (foot - top) * .46
    turned('Neck ram', R(*mid), R(*foot), [(0, r * .8), (.02, r), (.10, r), (.12, r * .86), (1, r * .86)], steel); turned('Neck rod', R(*top), R(*mid), [(0, r * .5), (1, r * .5)], chrome); ball('Joint', R(*top), r * .95, brass)
for a, b, c, r, m in (((60, 30, -8), (92, 22, -60), (66, 10, -168), 4.2, hose), ((70, 0, -20), (100, 4, -76), (76, -4, -168), 3.6, hose), ((12, 30, -84), (18, 38, -120), (22, 26, -168), 2.6, dark), ((22, 30, -80), (34, 36, -116), (32, 26, -168), 2.2, brass), ((56, 10, -68), (72, 18, -112), (68, 14, -168), 2.8, dark), ((30, 26, -78), (24, 40, -124), (42, 28, -168), 2.0, dark)):
    cable('Cable', [R(*a), R(*(np.array(a) * .6 + np.array(b) * .4)), R(*b), R(*(np.array(c) * .6 + np.array(b) * .4)), R(*c)], r, m)

# ---------------------------------------------------------------- light and camera: one warm lamp up to the left, as on the first sitter
def lamp(name, at, to, size, watts, colour):
    l = bpy.data.lights.new(name, 'AREA'); l.shape, l.size, l.size_y, l.energy, l.color = 'RECTANGLE', *size, watts, colour; o = bpy.data.objects.new(name, l); o.location = at; o.rotation_euler = (Vector(to) - Vector(at)).to_track_quat('-Z', 'Y').to_euler(); S.collection.objects.link(o)
lamp('Key', (-24, -34, 26), (-2, 0, 0), (26, 26), 52000, (1, .87, .72)); lamp('Edge', (30, 8, 14), (4, 0, 0), (7, 36), 5600, (.60, .75, 1)); lamp('Low', (-16, -40, -30), (0, 0, -6), (30, 7), 2300, (1, .52, .28))
lamp('Side', (34, -34, -2), (6, 0, -2), (4, 44), 1900, (1, .66, .42)); lamp('Top', (4, -8, 44), (2, 0, 0), (30, 8), 1300, (.75, .85, 1))
w = bpy.data.worlds.new('Room'); S.world = w; w.use_nodes = True; t = w.node_tree; bg = t.nodes['Background']; co = t.nodes.new('ShaderNodeTexCoord'); sep = t.nodes.new('ShaderNodeSeparateXYZ'); mr = t.nodes.new('ShaderNodeMapRange'); cr = t.nodes.new('ShaderNodeValToRGB')
mr.inputs['From Min'].default_value = -1; t.links.new(co.outputs['Generated'], sep.inputs[0]); t.links.new(sep.outputs[2], mr.inputs['Value']); t.links.new(mr.outputs[0], cr.inputs[0]); t.links.new(cr.outputs[0], bg.inputs[0])
cr.color_ramp.elements[0].color, cr.color_ramp.elements[1].color = (.020, .012, .008, 1), (.030, .040, .055, 1); e = cr.color_ramp.elements.new(.5); e.color = (.010, .008, .007, 1); bg.inputs[1].default_value = 1.8
cam = bpy.data.objects.new('Camera', bpy.data.cameras.new('Camera')); S.collection.objects.link(cam); S.camera = cam; cam.data.type = 'ORTHO'; cam.data.ortho_scale = max(X1 - X0, Y1 - Y0) / 60; cam.data.clip_end = 500
cam.location = (((X0 + X1) / 2 - AT[0]) / 60, -120, -((Y0 + Y1) / 2 - AT[1]) / 60); cam.rotation_euler = (math.pi / 2, 0, 0)
r = S.render; r.engine = 'CYCLES'; r.resolution_x, r.resolution_y, r.resolution_percentage = X1 - X0, Y1 - Y0, 50 if DRAFT else 100; r.film_transparent = True; r.image_settings.file_format, r.image_settings.color_mode, r.image_settings.color_depth = 'PNG', 'RGBA', '16'
S.cycles.samples = 40 if DRAFT else 160; S.cycles.use_denoising = True; S.view_settings.view_transform = 'AgX'; S.view_settings.look = 'AgX - Medium High Contrast'; S.view_settings.exposure = .1
pr = bpy.context.preferences.addons['cycles'].preferences
for kind in ('OPTIX', 'METAL'):
    try: pr.compute_device_type = kind; pr.get_devices(); S.cycles.device = 'GPU'; [setattr(d, 'use', d.type == kind) for d in pr.devices]; break
    except TypeError: pass
for a in ARGV:
    if a.startswith('--save='): bpy.ops.wm.save_as_mainfile(filepath=str(Path(a[7:]).resolve()), compress=True)
r.filepath = str(Path(ARGV[0]).resolve()); bpy.ops.render.render(write_still=True); print('rendered', len(S.objects), 'objects')
