"""A press that pushes the two 2 x 1 mm magnets into the lid of the 39 x 74 mm storage case.

    /Applications/FreeCAD.app/Contents/Resources/bin/python magnet_press.py            build it, check it, lay it out
                                                                                       on print/magnet-press.3mf
    /Applications/FreeCAD.app/Contents/Resources/bin/python magnet_press.py check      only check it

The lid lies in the base on its outside, open side up. The bridge slides in over it between two dovetail rails and
stops with an M3 screw over each magnet's pocket. Each screw runs in a heat-set insert put in from under the bridge,
so that pressing pushes the insert further in. A 5 x 3 mm magnet under the lid at each place pulls the small magnet
upright into its pocket's mouth and holds it there until the screw comes down. The bridge is cut away to a narrow beam
over each magnet, so that the magnets can be seen, and moved with tweezers, with the bridge in place.

Millimetres, z up, the lid's outside on z = 0. The lid is turned over about y from where it sits on the case.
"""
import json, math, struct, subprocess, sys, tempfile
from pathlib import Path
sys.dont_write_bytecode = True
sys.path.append('/Applications/FreeCAD.app/Contents/Resources/lib')
import FreeCAD, Part
import build, plate
from build import cmd, cyl, box, edge, sketch, line, finish, poly, primitive

ROOT = Path(__file__).resolve().parent
OUT = ROOT / 'generated/magnet-press'
LID = ROOT / 'step/caseTop.step'

LID_TOP, RIM = 16.4, 8.2                    # the lid's outside and its rim, as it sits on the case
SPOTS = [(-.2, -13.8), (.2, 13.8)]          # the small magnets, with the lid turned over
FLUSH = 4.3                                 # the lid's inside face, where the magnet's top ends up
SLACK = .25                                 # round the lid in its nest
X, Y, FLOOR = 30, 41, -6.4                  # the base's half width, half length and underside
LEDGE = 8.8                                 # the bridge slides on this, 0.6 mm over the lid's rim
BRIDGE_Y, WIDE, NARROW, SLOPE = 22, 25, 22, 3       # the bridge's half length, its half widths, the dovetail's height
PLAY = .3                                   # between the dovetail and its rails, sideways
BRIDGE_TOP, RAIL_TOP = 22.4, 14.8
ARCH = 12.8                                 # the underside of the beams, raised to let tweezers in
BEAM, OPEN, BEVEL = 5, 15, 1.2              # half the width of the beam over each magnet, half the openings' width, and the
                                            # bevel under the beam's edges
STOP = 22.1                                 # the rails are closed off here
RAIL_END = 27
INSERT_R, INSERT_DEEP, CLEAR_R = 2.0, 6.4, 1.7      # a common M3 insert, 4.6 mm across and up to 6 mm long
PULL_R, COVER = 2.575, .6                   # the 5 x 3 mm magnet's hole in the base, and the plastic over it
SCREW, HEAD_R, HEAD_H = 20, 2.8, 6.4        # M3 x 20 socket head, pressed to the bottom of the knob
COLLAR = 1.2                                # the knob's depth under the head: it stops the screw 0.4 mm past flush
KNOB_R = 9

def lid():
    """The lid turned over onto its outside."""
    s = Part.Shape(); s.read(str(LID))
    s.rotate(FreeCAD.Vector(), FreeCAD.Vector(0, 1, 0), 180)
    s.translate(FreeCAD.Vector(0, 0, LID_TOP))
    return s

def nest():
    s = lid()
    wire = max((Part.Face(w) for w in s.slice(FreeCAD.Vector(0, 0, 1), 5)), key=lambda f: f.Area).OuterWire
    wire = wire.makeOffset2D(SLACK)
    pts = [p for e in wire.OrderedEdges for p in (e.discretize(2) if e.Curve.TypeId == 'Part::GeomLine' else e.discretize(7))]
    kept = []
    for p in pts:
        if all((p - k).Length > .02 for k in kept): kept.append(p)
    kept.sort(key=lambda p: math.atan2(p.y, p.x))       # the outline is convex; its edges don't all run the same way
    return [[round(p.x, 3), round(p.y, 3)] for p in kept]

def dovetail(name, wide, narrow, y0, y1, z0, op, **kw):
    for i, (w, z) in enumerate(((wide, z0), (narrow, z0 + SLOPE))):
        sketch(f'{name} level {i}', z)
        line([[-w, y0], [w, y0], [w, y1], [-w, y1]], True)
        finish()
    primitive('loft', name, op, sections=[dict(sketch=f'{name} level {i}') for i in (0, 1)], **kw)

def base():
    box('Base', -X, -Y, FLOOR, 2 * X, 2 * Y, LEDGE - FLOOR, 'new', body_name='Magnet press base')
    edge('Corners', 4, [[x, y, 0] for x in (-X, X) for y in (-Y, Y)], True)
    box('Rails', -X, -BRIDGE_Y, LEDGE - .05, 2 * X, BRIDGE_Y + RAIL_END, RAIL_TOP - LEDGE + .05, 'join')
    dovetail('Dovetail', WIDE + PLAY, NARROW + PLAY, -Y - 1, STOP, LEDGE, 'cut')
    box('Slot', -NARROW - PLAY, -Y - 1, LEDGE + SLOPE - .02, 2 * (NARROW + PLAY), Y + 1 + STOP, RAIL_TOP)
    poly('Nest', nest(), 0, RAIL_TOP + 1)
    for s in (-1, 1): box(f'Finger notch {s}', -9, 31 if s > 0 else -Y - 1, FLOOR - 1, 18, Y - 30, LEDGE - FLOOR + 2)
    for i, (x, y) in enumerate(SPOTS): cyl(f'Pulling magnet {i}', PULL_R, FLOOR - 1, 1 - FLOOR - COVER, x=x, y=y)

def bridge():
    dovetail('Bridge', WIDE, NARROW, -BRIDGE_Y, BRIDGE_Y, LEDGE, 'new', body_name='Magnet press bridge')
    box('Bridge top', -NARROW, -BRIDGE_Y, LEDGE + SLOPE - .02, 2 * NARROW, 2 * BRIDGE_Y, BRIDGE_TOP - LEDGE - SLOPE + .02, 'join')
    far = SPOTS[1][1]
    for name, y0, y1 in (('Window', BEAM - far, far - BEAM), ('Front opening', -BRIDGE_Y - 1, -far - BEAM), ('Back opening', far + BEAM, BRIDGE_Y + 1)):
        box(name, -OPEN, y0, LEDGE - 1, 2 * OPEN, y1 - y0, BRIDGE_TOP - LEDGE + 2)
    box('Arch', -OPEN, -BRIDGE_Y - 1, LEDGE - 1, 2 * OPEN, 2 * BRIDGE_Y + 2, ARCH - LEDGE + 1)
    edge('Bevels', BEVEL, [[0, s * (far + e), ARCH] for s in (-1, 1) for e in (-BEAM, BEAM)])
    for i, (x, y) in enumerate(SPOTS):
        cyl(f'Screw {i}', CLEAR_R, LEDGE - 1, BRIDGE_TOP - LEDGE + 2, x=x, y=y)
        cyl(f'Insert {i}', INSERT_R, ARCH - 1, INSERT_DEEP + 1, x=x, y=y)
        cyl(f'Insert lead {i}', INSERT_R + .4, ARCH - 1, 1.4, x=x, y=y)

def knob():
    """Its own underside on z = 0. The screw goes in from the top and its head is pressed down to the collar."""
    cyl('Knob', KNOB_R, 0, COLLAR + HEAD_H, 'new', body_name='Magnet press knob')
    edge('Rims', .6, [[KNOB_R, 0, z] for z in (0, COLLAR + HEAD_H)])
    cyl('Shank', CLEAR_R, -1, COLLAR + 2)
    cyl('Head', HEAD_R, COLLAR, HEAD_H + 1)
    for i in range(8):
        a = math.radians(45 * i + 22.5)
        cyl(f'Grip {i}', 2.2, -1, COLLAR + HEAD_H + 2, x=round(10.2 * math.cos(a), 4), y=round(10.2 * math.sin(a), 4))

PARTS = dict(base=base, bridge=bridge, knob=knob)

def make(name):
    steps = build.commands(PARTS[name])
    with tempfile.TemporaryDirectory() as tmp:
        script = Path(tmp) / 'script.json'
        script.write_text(json.dumps(dict(commands=steps)))
        r = subprocess.run([build.CLI, 'run', str(script), '--param-check', 'strict', '--quiet', '--quality', 'fine', '--save', str(OUT / f'{name}.sc'),
                            '--out', str(OUT / f'{name}.step'), '--out', str(OUT / f'{name}.stl')], capture_output=True, text=True)
    if r.returncode: raise SystemExit(f'{name}: {r.stderr[-900:]}')

def set_down(name, flip):
    """The part on z = 0, turned over about x if `flip`: the bridge prints on its top, so its arch needs no support."""
    data = bytearray((OUT / f'{name}.stl').read_bytes())
    at = [84 + 50 * i + 12 * k for i in range(struct.unpack_from('<I', data, 80)[0]) for k in range(4)]
    if flip:
        for a in at: x, y, z = struct.unpack_from('<3f', data, a); struct.pack_into('<3f', data, a, x, -y, -z)
    corners = [a + 8 for a in at if (a - 84) % 50]
    low = min(struct.unpack_from('<f', data, a)[0] for a in corners)
    for a in corners: struct.pack_into('<f', data, a, struct.unpack_from('<f', data, a)[0] - low)
    (OUT / f'{name}-print.stl').write_bytes(bytes(data))

def check():
    V = FreeCAD.Vector
    def part(n):
        s = Part.Shape(); s.read(str(OUT / f'{n}.step'))
        b = s.BoundBox
        print(f'{n}: {len(s.Solids)} solid, valid {s.isValid()}, {b.XLength:.1f} x {b.YLength:.1f} x {b.ZLength:.1f} mm, {s.Volume / 1000:.1f} cm3')
        return s
    def moved(s, x=0, y=0, z=0):
        s = s.copy(); s.translate(V(x, y, z)); return s
    def overlap(a, b): return round(a.common(b).Volume, 3)
    b, r, k = part('base'), part('bridge'), part('knob')
    l = lid()
    print('lid in its nest', overlap(l, b), 'turned end for end', overlap(l.rotated(V(), V(0, 0, 1), 180), b), 'lifted 5', overlap(moved(l, z=5), b))
    upside = l.rotated(V(0, 0, RIM / 2), V(0, 1, 0), 180)
    print('lid put in the wrong way up overlaps the base by', overlap(upside, b))
    print('bridge: in place', overlap(r, b), 'over the lid', overlap(r, l), '; sliding in', [overlap(moved(r, y=-d), b) for d in (5, 20, 45)],
          '; lifted by the screws 0.25 and 0.5 mm', [overlap(moved(r, z=d), b) for d in (.25, .5)], '; pushed 0.3 mm too far', overlap(moved(r, y=.3), b))
    def screw(x, y, tip):          # an M3 x 20, its point chamfered to 2.4 mm as they are
        return Part.makeCone(1.2, 1.5, .3, V(x, y, tip)).fuse([Part.makeCylinder(1.5, SCREW - .3, V(x, y, tip + .3)), Part.makeCylinder(2.75, 3, V(x, y, tip + SCREW))])
    for x, y in SPOTS:
        magnet = Part.makeCylinder(1, 1, V(x, y, FLUSH - 1.05))
        print('at', (x, y), ': magnet home', overlap(magnet, l), '; screw at flush: lid', overlap(screw(x, y, FLUSH), l), 'magnet', overlap(screw(x, y, FLUSH), magnet),
              'bridge above the insert', overlap(screw(x, y, FLUSH), r.common(Part.makeBox(9, 9, 9, V(x - 4.5, y - 4.5, ARCH + INSERT_DEEP)))),
              'knob', overlap(screw(x, y, FLUSH), moved(k, x, y, FLUSH + SCREW - COLLAR)))
        big = Part.makeCylinder(2.5, 3, V(x, y, -COVER - 3))
        print('   5 x 3 magnet under it', overlap(big, b))
    # Tweezers: a pair 2.4 mm across at its points and 7 mm across 40 mm up, held at each slope and heading.
    x, y = SPOTS[1]
    for turns, state in ((0, 'pressed'), (10, 'screws up')):
        up = FLUSH + turns * .5
        around = [('lid', l), ('base', b), ('bridge', r)] + [('knob', moved(k, *at, up + SCREW - COLLAR)) for at in SPOTS] + [('screw', screw(*at, up)) for at in SPOTS]
        if turns == 0: around = around[:-1]                    # a pressed screw covers its own magnet; look past it
        for heading in (90, 60, 30, 0, -30, -60, -90):
            clear = []
            for slope in range(20, 80, 5):
                a, e = math.radians(heading), math.radians(slope)
                way = V(math.cos(a) * math.cos(e), math.sin(a) * math.cos(e), math.sin(e))
                points = V(x, y, FLUSH + .3) + way * 1.6
                pair = Part.makeCylinder(.3, 40, points, way) if turns == 0 else Part.makeCone(1.2, 3.5, 40, points, way)
                if all(pair.common(s).Volume < .02 for _, s in around): clear.append(slope)
            print(f'{state}, from {heading:4} degrees (90 is the end of the lid):', ('a line of sight' if turns == 0 else 'tweezers fit'), 'at slopes', clear)
    print(f'knob to bridge at flush: {FLUSH + SCREW - COLLAR - BRIDGE_TOP - PLAY:.2f} mm, with the bridge lifted against its rails')
    print(f'to slide the bridge, the points have to clear the lid\'s rim: {(RIM - FLUSH) / .5:.0f} turns and a little')

if __name__ == '__main__':
    OUT.mkdir(parents=True, exist_ok=True)
    if 'check' not in sys.argv:
        for n in PARTS: make(n); set_down(n, n == 'bridge')
        plate.lay_out([['base-print', 'bridge-print'], ['knob-print'] * 2], OUT, ROOT / 'print/magnet-press.3mf',
                      {'base-print': 'Magnet press base', 'bridge-print': 'Magnet press bridge', 'knob-print': 'Magnet press knob'})
    check()
