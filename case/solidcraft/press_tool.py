"""A press that puts a board into ring 23 straight, the right way round and with an even push.

    /Applications/FreeCAD.app/Contents/Resources/bin/python press_outlines.py     once, to measure the board and ring
    python3 press_tool.py                                                        build the base and the plate, and
                                                                                 lay them out on print/press-tool.3mf

The base holds ring 23 on its back, with a well for the battery holder below it. Four M3 x 20 socket head screws go
up through the base from underneath, cutting their own thread in it, and stand as rails. The plate slides down them.
Under the plate a round ram pushes on the bare board between the parts in the middle and the ring of LEDs, with a
pocket for the parts. The pocket fits the parts only the right way round: a board turned more than a few degrees,
or upside down, stops on a part before it reaches the lips. Pads round the rails stop the plate when the board is
on its seat, so it cannot be pushed further.

Millimetres, z up, the board's back at z = 0 and its centre at the origin, as it ends up in the ring.
"""
import json, math, subprocess, sys, tempfile
from pathlib import Path
sys.dont_write_bytecode = True
import build, plate
from build import cyl, poly

ROOT = Path(__file__).resolve().parent
OUT = ROOT / 'generated/press'
SHAPES = json.loads((OUT / 'outlines.json').read_text())

BACK = -.4                          # the ring's back
FRONT = .8                          # the board's front
RAM = FRONT                         # the ram stops where the board's front is when it is seated. Printed upside
                                    # down, the ram stands 1.2 mm, six layers, off the plate's stop face
RING_TOP = 1.4                      # the ring's lips and loop
BASE_BOTTOM, BASE_TOP = -6.4, .6    # the ring sits 1 mm down in the base
WELL = -4.9                         # under the battery holder, which reaches -4.44
PLATE_BOTTOM, PLATE_TOP = 2.0, 10.0 # the plate clears the ring's top by 0.6 mm when it is down
RAM_R = 9.3                         # inside the LEDs, which start at 9.59
POCKET_TOP = 2.6                    # the pocket for the parts: they reach 1.91
RAILS = [(x, y) for x in (-18.5, 18.5) for y in (-10, 15)]
TAP_R, CLEAR_R = 1.4, 1.75          # M3: tapped in the base, sliding in the plate
HEAD_R, HEAD_H = 3.1, 3.2           # the socket heads, under the base
PAD_R = 3.4                         # stops round the rails
X0, X1, Y0, Y1, CORNER = -23, 23, -16, 21, 4

def rounded_rect(x0, y0, x1, y1, r, n=8):
    pts = []
    for cx, cy, a0 in ((x1 - r, y0 + r, -90), (x1 - r, y1 - r, 0), (x0 + r, y1 - r, 90), (x0 + r, y0 + r, 180)):
        pts += [[round(cx + r * math.cos(math.radians(a0 + 90 * i / n)), 4), round(cy + r * math.sin(math.radians(a0 + 90 * i / n)), 4)] for i in range(n + 1)]
    return pts

def base():
    poly('Base', rounded_rect(X0, Y0, X1, Y1, CORNER), BASE_BOTTOM, BASE_TOP - BASE_BOTTOM, 'new', body_name='Press base')
    poly('Ring pocket', SHAPES['ring'], BACK, BASE_TOP - BACK + .1)
    poly('Holder well', SHAPES['holder'], WELL, BACK - WELL + .1)
    for s in (-1, 1): cyl(f'Finger notch {s}', 3, BACK - .8, BASE_TOP - BACK + 1, x=s * 13.8, y=-2)
    for i, (x, y) in enumerate(RAILS):
        cyl(f'Stop {i}', PAD_R, BASE_TOP - .05, PLATE_BOTTOM - BASE_TOP + .05, 'join', x=x, y=y)
        cyl(f'Rail {i}', TAP_R, BASE_BOTTOM - .1, PLATE_BOTTOM - BASE_BOTTOM + .2, x=x, y=y)
        cyl(f'Head {i}', HEAD_R, BASE_BOTTOM - .1, HEAD_H + .1, x=x, y=y)

def press():
    poly('Plate', rounded_rect(X0, Y0, X1, Y1, CORNER), PLATE_BOTTOM, PLATE_TOP - PLATE_BOTTOM, 'new', body_name='Press plate')
    cyl('Ram', RAM_R, RAM, PLATE_BOTTOM - RAM + .05, 'join')
    poly('Parts pocket', SHAPES['parts'], RAM - .1, POCKET_TOP - RAM + .1)
    for i, (x, y) in enumerate(RAILS): cyl(f'Rail {i}', CLEAR_R, PLATE_BOTTOM - 1, PLATE_TOP - PLATE_BOTTOM + 2, x=x, y=y)

PARTS = dict(base=base, plate=press)

def make(name):
    steps = build.commands(PARTS[name])
    with tempfile.TemporaryDirectory() as tmp:
        script = Path(tmp) / 'script.json'
        script.write_text(json.dumps(dict(commands=steps)))
        r = subprocess.run([build.CLI, 'run', str(script), '--param-check', 'strict', '--quiet', '--quality', 'fine', '--save', str(OUT / f'{name}.sc'),
                            '--out', str(OUT / f'{name}.step'), '--out', str(OUT / f'{name}.stl')], capture_output=True, text=True)
        if r.returncode: raise SystemExit(f'{name}: {r.stderr[-900:]}')
    bodies = json.loads(subprocess.check_output([build.CLI, 'eval', str(OUT / f'{name}.sc')]))['bodies']
    print(name, len(bodies), 'body', round(sum(b['volume_mm3'] for b in bodies), 1), 'mm3', [b.get('bbox') for b in bodies], flush=True)

def printable(name, flip):
    """The part set down on z = 0 as it prints: the base on its bottom, the plate turned over onto its top."""
    import struct
    data = (OUT / f'{name}.stl').read_bytes()
    count = struct.unpack_from('<I', data, 80)[0]
    corners = [struct.unpack_from('<12f', data, 84 + 50 * i) for i in range(count)]
    zs = [c[3 * k + 2] * (-1 if flip else 1) for c in corners for k in (1, 2, 3)]
    low = min(zs)
    out = bytearray(data[:84])
    for i, c in enumerate(corners):    # flipping is half a turn about y: x and z change sign
        out += struct.pack('<12f', *[v for k in range(4) for v in ((-c[3 * k], c[3 * k + 1], -c[3 * k + 2] - (low if k else 0)) if flip
                                                              else (c[3 * k], c[3 * k + 1], c[3 * k + 2] - (low if k else 0)))])
        out += data[84 + 50 * i + 48: 84 + 50 * i + 50]
    (OUT / f'{name}-print.stl').write_bytes(bytes(out))

if __name__ == '__main__':
    for n in sys.argv[1:] or PARTS: make(n)
    printable('base', False)
    printable('plate', True)
    plate.lay_out([['base-print', 'plate-print']], OUT, ROOT / 'print/press-tool.3mf', {'base-print': 'Press base', 'plate-print': 'Press plate'})
