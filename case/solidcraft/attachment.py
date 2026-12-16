"""Minimal holders that differ only in how they grip the board, to try on real boards.

    python3 attachment.py          build them all and lay them out on print/attachment-test.3mf
    python3 attachment.py 5 9      build only these; the plate is not written

Every holder is a band two lines (0.9 mm) wide around the 24 mm board with one loop. Printed flat on its back.
A numbered tag hangs on each by a thin neck and snaps off.
"""
import json, math, subprocess, sys, tempfile
from pathlib import Path
sys.dont_write_bytecode = True
import build, plate
from build import cyl, box, poly, turned, cmd, edge

ROOT = Path(__file__).resolve().parent
OUT = ROOT / 'generated/attachment'
R, T = 12.0, 0.8                # the board
BACK, BAND = -0.4, 0.9          # two layers behind the board; two lines round it
SMALL, LARGE = .65, 1.25        # loop hole radius: earwire, or jump ring and cord
WALL, TALL = 1.0, 1.4           # plastic round the loop's hole

# number: what it is, room round the board (mm, radius) and how it grips
TESTS = {
    1:  dict(name='Press fit, 0.00 mm', room=0.0),
    2:  dict(name='Press fit, 0.05 mm', room=.05),
    3:  dict(name='Press fit, 0.10 mm', room=.10),
    4:  dict(name='Press fit, 0.15 mm', room=.15),
    5:  dict(name='Crush ribs', room=.15, ribs=.20),
    6:  dict(name='Snap, light', room=.10, lip=.15),
    7:  dict(name='Snap, firm', room=.10, lip=.25),
    8:  dict(name='Open clip, short', room=.05, lip=.20, reach=128),
    9:  dict(name='Open clip, long', room=.05, lip=.20, reach=145),
    10: dict(name='Glue ring', room=.20, ledge=1.0),
    11: dict(name='Glue cap', room=.10, reach=38, cap=True),
    12: dict(name='Open clip, pendant', room=.05, lip=.20, reach=145, loop=LARGE),
    13: dict(name='Glue cap, pendant', room=.10, reach=38, cap=True, loop=LARGE),
}
SEGMENTS = {'0': 'abcdef', '1': 'bc', '2': 'abged', '3': 'abgcd', '4': 'fgbc', '5': 'afgcd', '6': 'afgedc', '7': 'abc', '8': 'abcdefg', '9': 'abcdfg'}

def holder(number, name, room, lip=0, ribs=0, ledge=.6, reach=None, cap=False, loop=SMALL):
    seat = R + room
    out = seat + BAND
    top = T + .6 if lip else T + .4                      # just above the LEDs, or room for the lip
    cyl('Band', out, BACK, top - BACK, 'new', body_name=f'Holder {number}')
    def sector(name, r0, r1, z0, z1, a, w, op='cut'):
        turned(name, [[r0, z0], [r1, z0], [r1, z1], [r0, z1]], a, w, op=op)
    # The band steps out round the battery holder's solder tabs, and round the stub left by the panel.
    for a in (0, 180): sector(f'Tab bow {a}', R - .5, out + .3, BACK, top, a, 48, 'join')
    sector('Stub bow', R - .5, out + .45, BACK, top, 270, 24, 'join')
    # The loop, as close to the board as the upper stub allows, on a neck as wide as the loop.
    d = seat + .45 + .85 + loop
    w = loop + WALL
    poly('Neck', [[-w - 1.1, seat + .4], [-w - .55, out + .1], [-w, d - .1], [w, d - .1], [w + .55, out + .1], [w + 1.1, seat + .4]], BACK, TALL, 'join')
    zt, c = BACK + TALL, .1
    turned('Loop', [[loop - .2, BACK], [loop + WALL - c, BACK], [loop + WALL, BACK + c], [loop + WALL, zt - c], [loop + WALL - c, zt], [loop - .2, zt]], y=d, op='join')
    turned('Loop bore', [[0, BACK - 1], [loop + c, BACK - 1], [loop + c, BACK], [loop, BACK + c], [loop, zt - c], [loop + c, zt], [loop + c, zt + 1], [0, zt + 1]], y=d)
    # Where the board goes. A lip leans over its front edge at 45 degrees and has a lead-in above.
    if lip:
        edge_r = R - lip
        rise = seat - edge_r
        turned('Seat', [[0, 0], [seat, 0], [seat, T], [edge_r, T + rise], [edge_r + .35 - rise + .1, top], [edge_r + .35 - rise + .1, top + 1], [0, top + 1]])
        if not reach:                                    # three short lips between LEDs on a closed band
            for a in (30, 150, 270): sector(f'No lip {a}', 8, seat, T - .1, top + 1, a, 92)
    else:
        cyl('Seat', seat, 0, top + 1)
    if cap: box('Open back', -20, -40, BACK - 1, 40, 49.8, 3)
    else: cyl('Open back', R - ledge, BACK - 1, 3)
    for a in (0, 180): sector(f'Tab room {a}', 8, seat + .3, BACK - 1, top + 1, a, 42)
    for a in (90, 270): sector(f'Stub room {a}', 11.5, seat + .45, 0, top + 1, a, 17)
    for i, a in enumerate((42, 66, 114, 138, 222, 246, 294, 318) if ribs else ()):
        x, y = (seat + .35 - ribs) * math.cos(math.radians(a)), (seat + .35 - ribs) * math.sin(math.radians(a))
        cyl(f'Rib {i}', .35, 0, top - .2, 'join', x=round(x, 4), y=round(y, 4))
    if reach:
        # Open at the bottom, with round ends.
        sector('Opening', 5, 20, BACK - 1, top + 1, 270, 360 - 2 * reach)
        for s in (1, -1):
            a = math.radians(90 + s * reach)
            cyl(f'End {s}', BAND / 2, BACK, top - BACK, 'join', x=round((seat + BAND / 2) * math.cos(a), 4), y=round((seat + BAND / 2) * math.sin(a), 4))
    # The tag: snaps off at its neck.
    a = math.radians(121)
    cx, cy, text = 17.6 * math.cos(a), 17.6 * math.sin(a), str(number)
    wide = 2.9 * len(text) + 1.3
    at = lambda u, v: [round(u * math.cos(a) - v * math.sin(a), 4), round(u * math.sin(a) + v * math.cos(a), 4)]
    poly('Tag neck', [at(seat + .5, -.45), at(17, -.45), at(17, .45), at(seat + .5, .45)], BACK, .4, 'join')
    box('Tag', cx - wide / 2, cy - 2.6, BACK, wide, 5.2, .6, 'join')
    for i, digit in enumerate(text):
        x, y, s, h = cx - wide / 2 + 1.0 + 2.9 * i, cy - 1.9, .6, 3.8
        bars = dict(a=(0, h - s, 2.2, s), d=(0, 0, 2.2, s), g=(0, (h - s) / 2, 2.2, s), f=(0, h / 2, s, h / 2), e=(0, 0, s, h / 2), b=(2.2 - s, h / 2, s, h / 2), c=(2.2 - s, 0, s, h / 2))
        for k in SEGMENTS[digit]:
            u, v, l, t = bars[k]
            box(f'Digit {i}{k}', x + u, y + v, BACK + .5, l, t, .5, 'join')

def make(number):
    steps = build.commands(lambda: holder(number, **TESTS[number]))
    with tempfile.TemporaryDirectory() as tmp:
        script, stl = Path(tmp) / 'script.json', Path(tmp) / 'part.stl'
        script.write_text(json.dumps(dict(commands=steps)))
        r = subprocess.run([build.CLI, 'run', str(script), '--param-check', 'strict', '--quiet', '--quality', 'fine', '--save', str(OUT / f'{number}.sc'),
                            '--out', str(OUT / f'{number}.step'), '--out', str(stl)], capture_output=True, text=True)
        if r.returncode: raise SystemExit(f'{number}: {r.stderr[-900:]}')
        (OUT / f'{number}.stl').write_bytes(build.lay_flat(stl.read_bytes(), TESTS[number]['name'], False))
    bodies = json.loads(subprocess.check_output([build.CLI, 'eval', str(OUT / f'{number}.sc')]))['bodies']
    print(number, TESTS[number]['name'], len(bodies), 'body', round(sum(b['volume_mm3'] for b in bodies), 1), 'mm3', flush=True)

if __name__ == '__main__':
    OUT.mkdir(parents=True, exist_ok=True)
    chosen = [int(a) for a in sys.argv[1:]]
    for n in chosen or TESTS: make(n)
    if not chosen: plate.lay_out([[1, 2, 3, 4, 5], [6, 7, 8, 9, 10], [11, 12, 13]], OUT, ROOT / 'print/attachment-test.3mf', {n: f'{n} {t["name"]}' for n, t in TESTS.items()})
