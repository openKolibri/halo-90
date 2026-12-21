"""Tools that go on the jaws of a pair of Knipex Cobra 180 pliers (87 01 180) and press the 5 x 3 mm magnets into the
corners of the 39 x 74 mm storage case.

    /Applications/FreeCAD.app/Contents/Resources/bin/python magnet_jaws.py            build them, check them, lay them out
                                                                                      on print/magnet-jaws.3mf
    /Applications/FreeCAD.app/Contents/Resources/bin/python magnet_jaws.py check      only check them

Four parts. The cradle goes on one jaw, and the corner of a lid or a tray stands in it. The lid nose or the tray nose
goes on the other. A magnet sealed in the nose holds the case's magnet on its tip, and a fence slides down the outside of
the case's corner, so that the magnet meets its hole squarely. The two noses hold their magnets opposite ways round, so
every lid attracts every tray. The loader is a sleeve that slips over either nose: a magnet dropped down it lands in the
middle of the tip, and one that is the wrong way round does not go on.

Each part is a channel that the jaw's tip lies in. Magnets in one wall hold it to the steel, so that the jaw's
thickness does not matter up to 7.5 mm, and the jaw bears on a rounded ridge over the nose, so that the part stays
square to the case while the jaws' angle changes.

Millimetres, as each part prints: the channel's open side on z = 0, the case's magnet on the z axis, +x along the jaw
towards the pliers' joint. The case's corner points along +x too, so the jaws reach in over it on the diagonal.
"""
import json, math, sys
from pathlib import Path
sys.dont_write_bytecode = True
sys.path.append('/Applications/FreeCAD.app/Contents/Resources/lib')
import FreeCAD, Part
import build, pendant_case, plate
from build import box, cyl, sketch, line, finish, poly, primitive
from necklace_case import sealed, GRIP, TRAY_SLOT

ROOT = Path(__file__).resolve().parent
OUT = ROOT / 'generated/magnet-jaws'

SIDE, CORNER_R = 6., 4.                     # the case: from the magnet's middle to its two sides, and its corner's radius
CHAMFER = 2.                                # round its outside faces
LID_DEEP, LID_TALL, TRAY_TALL = 5.1, 8.2, 11.2      # standing on its outside: the lid's holes' mouths and rim, the tray's rim
JAW, JAW_LONG = 6.35, 27.                   # the jaw's thickness and length, from Knipex's inches: 1/4 and 1 1/16
WALL, ROOM = -3.2, 7.6                      # the wall that the jaw sticks to, and the channel's width
TIP, TIP_LOW = -7., -10.                    # the jaw's tip stops here, and the stop slopes away below to let the jaw rock
DEEP, RIDGE_R, RIDGE_SLOPE = 9., 6., 15.    # the ridge's top; its radius, and how steeply it falls away on each side
BODY = [(-11.2, -8.4), (5.2, -8.4), (10, -3.6), (10, 3.6), (5.2, 8.4), (-11.2, 8.4)]
TOP = 13.4                                  # the end of the channel's block
NOSE_R, FACE = 3.85, 17.                    # the lid's corner leaves 4.1 round the hole
SKIN = .4                                   # between the nose's magnet and the case's
GAP = .05                                   # round the case's corner. Only its outside touches, so pulling the tool in against it
                                            # puts the magnet over its hole, and a gap would put it off
FENCE = dict(lid=19.8, tray=26.)            # the fences' ends: 0.3 mm over the cradle's lip when the magnet is home
LIP = 1.8                                   # the cradle's lip, up the case's chamfer
LOADER = dict(r=5.4, bore=2.6, over=3.95, tall=16., deep=3.8, rim=8.)       # its sleeve, the magnet's bore, the room for the nose
SLOT_Z, SLOT_X, SLOT_SKIN = 1., (-3.6, 2.2), .6     # the magnets in the wall, on their edges
SLOT_TALL = 5.2
PAUSES = [(SLOT_Z + SLOT_TALL, 'Push a 5x3 magnet down each of the 6 slots'),
          (round(FACE - SKIN, 3), 'Push a 5x3 magnet into each nose, one each way up')]

def corner(d):
    """The case's outline round one corner, grown by d."""
    pts = [(-30, 6 + d)] + [(2 + (CORNER_R + d) * math.cos(a), 2 + (CORNER_R + d) * math.sin(a)) for a in [math.radians(6 * i) for i in range(15, -1, -1)]] + [(6 + d, -30)]
    return [[round((x + y) / math.sqrt(2), 4), round((y - x) / math.sqrt(2), 4)] for x, y in pts]

def channel(name, height):
    poly(name, [list(p) for p in BODY], 0, height, 'new', body_name=name)

def jaw_room():
    """The channel, from below, its ceiling a ridge across the jaw. Every layer of it bridges from wall to wall."""
    t = math.radians(RIDGE_SLOPE)
    def z(x): return DEEP + (RIDGE_R - math.sqrt(RIDGE_R ** 2 - x * x) if abs(x) < RIDGE_R * math.sin(t) else
                             RIDGE_R * (1 - math.cos(t)) + (abs(x) - RIDGE_R * math.sin(t)) * math.tan(t))
    xs = [TIP] + [RIDGE_R * math.sin(math.radians(RIDGE_SLOPE * i / 5)) for i in range(-5, 6)] + [11.]
    steps = [[round(x, 4), round(-z(x), 4)] for x in xs]    # on XZ, sketch y points to -z
    sketch('Jaw profile', WALL, 'XZ')
    line([[TIP_LOW, 1], [TIP_LOW, 0]] + steps + [[11., 1]], True)
    finish()
    primitive('extrude', 'Jaw room', 'cut', distance=ROOM)
    r, gap, high = GRIP                                     # the ribs that grip, as in necklace case C's tray
    y = WALL - SLOT_SKIN - TRAY_SLOT[1]
    for i, x in enumerate(SLOT_X):
        box(f'Wall magnet {i}', x - TRAY_SLOT[0] / 2, y, SLOT_Z, *TRAY_SLOT, SLOT_TALL)
        for s in (-1, 1): cyl(f'Wall magnet {i} rib {s}', r, SLOT_Z - .1, high + .1, 'join', x=x + s * (gap / 2 + r), y=y + TRAY_SLOT[1] / 2)

def nose(kind):
    end = FENCE[kind]
    channel(f'Magnet jaws {kind} nose', end)
    poly('Inside the fence', corner(GAP), TOP, end)
    cyl('Nose', NOSE_R, TOP - .1, FACE - TOP + .1, 'join')
    build.edge('Nose edge', .4, [[NOSE_R, 0, FACE]])
    # The magnet fills its hole to the top, so that it backs the skin the case's magnet is pressed with.
    sealed('Holding magnet', 0, 0, FACE - SKIN - 3, 1, 3.)
    jaw_room()

def cradle():
    channel('Magnet jaws cradle', TOP + LIP)
    for i, (z, d) in enumerate(((TOP, GAP - CHAMFER), (TOP + CHAMFER, GAP))):
        sketch(f'Corner level {i}', z)
        line(corner(d), True)
        finish()
    primitive('loft', 'Corner', 'cut', sections=[dict(sketch=f'Corner level {i}') for i in (0, 1)])
    jaw_room()

def loader():
    """As it prints, on its rim: the end that goes over the nose is on top."""
    d = LOADER
    cyl('Loader', d['r'], 0, d['tall'], 'new', body_name='Magnet jaws loader')
    cyl('Rim', d['rim'], 0, 2.4, 'join')
    build.edge('Rim edges', .5, [[d['rim'], 0, z] for z in (0, 2.4)])
    cyl('Bore', d['bore'], -1, d['tall'] + 2)
    cyl('Over the nose', d['over'], d['tall'] - d['deep'], d['deep'] + 1)
    build.edge('Mouth', 1, [[d['bore'], 0, 0]])

PARTS = {'cradle': cradle, 'lid-nose': lambda: nose('lid'), 'tray-nose': lambda: nose('tray'), 'loader': loader}

def check():
    V = FreeCAD.Vector
    sys.path.append(str(ROOT))
    def read(path):
        s = Part.Shape(); s.read(str(path)); return s
    def overlap(a, b): return round(a.common(b).Volume, 3)
    tools = {n: read(OUT / f'{n}.step') for n in PARTS}
    for n, s in tools.items():
        b = s.BoundBox
        print(f'{n}: {len(s.Solids)} solid, valid {s.isValid()}, {b.XLength:.1f} x {b.YLength:.1f} x {b.ZLength:.1f} mm, {s.Volume / 1000:.2f} cm3')
        if n == 'loader': continue
        for x in SLOT_X:
            m = Part.makeCylinder(2.5, 3, V(x, WALL - SLOT_SKIN - 3.05, SLOT_Z + 2.5), V(0, 1, 0))
            print('   wall magnet: ribs bite', overlap(m, s), 'mm3')
        jaw = Part.makeBox(JAW_LONG, JAW, 16, V(TIP + .3, WALL, DEEP - 16))
        room = Part.makeBox(7, ROOM - .02, 5, V(-3.5, WALL + .01, 2)); print('   channel clear', overlap(room, s) == 0, '; wall skin', round(Part.makeCylinder(2.5, 3, V(SLOT_X[0], WALL - SLOT_SKIN - 3, SLOT_Z + 2.5), V(0, 1, 0)).distToShape(jaw)[0], 2))
        print('   jaw, square on the ridge:', overlap(jaw, s), '; rocked', {a: overlap(jaw.rotated(V(0, 0, DEEP), V(0, 1, 0), a), s) for a in (-12, -6, 6, 12)})
    lid = read(ROOT / 'step/caseTop.step'); lid.rotate(V(), V(0, 1, 0), 180); lid.translate(V(0, 0, 16.4))
    tray = read(ROOT / 'step/caseBottom.step')
    def over(s, z, at, turn, up):       # a nose, tip down, its face at height z, or the cradle, tip up, its floor at z
        s = s.copy()
        if not up: s.rotate(V(), V(1, 0, 0), 180); s.translate(V(0, 0, z + FACE))
        else: s.translate(V(0, 0, z - TOP))
        s.rotate(V(), V(0, 0, 1), turn); s.translate(V(*at, 0)); return s
    for name, part, mouth, spots in (('lid-nose', lid, LID_DEEP, (((-13.5, 31), 135), ((13.5, -31), -45))),
                                     ('tray-nose', tray, TRAY_TALL, (((13.5, 31), 45), ((-13.5, -31), -135)))):
        for at, turn in spots:
            under = over(tools['cradle'], 0, at, turn, True)
            row = {}
            for up in (0, .5, 1, 2, 3, 3.2):
                n = over(tools[name], mouth + up, at, turn, False)
                row[up] = overlap(n, part), overlap(n, under)
            magnet = Part.makeCylinder(2.5, 3, V(*at, mouth - 3))
            print(f'{name} at {at}: overlap with the case and the cradle, by height over home', row, '; case in the cradle', overlap(part, under),
                  '; magnet home', overlap(magnet, part), '; gap nose to cradle', round(over(tools[name], mouth, at, turn, False).distToShape(under)[0], 2))
            n = over(tools[name], mouth + 3, at, turn, False)
            slack = []
            for a in range(0, 360, 45):
                d = 0
                while d < 1.5:
                    m = n.copy(); m.translate(V(d * math.cos(math.radians(a + turn)), d * math.sin(math.radians(a + turn)), 0))
                    if m.common(part).Volume > 1e-3: break
                    d += .05
                slack.append(round(d, 2))
            print('   with the magnet at its hole, room to move towards 0, 45 ... 315 degrees from the corner:', slack)
    sleeve = tools['loader'].copy(); sleeve.rotate(V(), V(1, 0, 0), 180); sleeve.translate(V(0, 0, TOP + LOADER['tall'] + .1))
    for name in ('lid-nose', 'tray-nose'):
        print(f'loader on the {name}:', overlap(sleeve, tools[name]), '; its rim over the fence by', round(TOP + LOADER['tall'] + .1 - 2.4 - tools[name].BoundBox.ZMax, 2),
              '; a magnet on the tip', overlap(Part.makeCylinder(2.5, 3, V(0, 0, FACE)), sleeve), '; the nose goes in', round(TOP + .1 + LOADER['deep'] - FACE, 2), 'mm short of its end')
    for name, mouth in (('lid', LID_DEEP), ('tray', TRAY_TALL)):
        print(f'{name}: the jaws open to {(FACE - DEEP) + 3 + mouth + (TOP - DEEP):.1f} mm with a magnet on its hole, {(FACE - DEEP) + mouth + (TOP - DEEP):.1f} when it is home')

if __name__ == '__main__':
    OUT.mkdir(parents=True, exist_ok=True)
    if 'check' not in sys.argv:
        pendant_case.OUT, pendant_case.PARTS = OUT, PARTS
        for n in PARTS: pendant_case.make(n)
        plate.lay_out([['cradle', 'loader'], ['lid-nose', 'tray-nose']], OUT, ROOT / 'print/magnet-jaws.3mf',
                      {'cradle': 'Magnet jaws cradle', 'lid-nose': 'Magnet jaws lid nose', 'tray-nose': 'Magnet jaws tray nose', 'loader': 'Magnet jaws loader'}, PAUSES)
    check()
