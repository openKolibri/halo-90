"""A storage case for one necklace: ring 30 with its board, and the chain coiled beside it.

    python3 pendant_case.py       build the tray and the lid into generated/pendant-case, and lay them out with
                                  ring 30 on print/necklace-case.3mf

In the style of the earring case: two halves that locate on a lip, closed by two pairs of 5 x 3 mm magnets, and a
2 x 1 mm magnet in the lid over the hall sensor, so that the board sleeps while the case is shut. Millimetres; the
case lies on its back, z up, the ring's top towards +y.
"""
import json, math, subprocess, sys, tempfile
from pathlib import Path
sys.dont_write_bytecode = True
import build, attachment
from build import cyl, cmd, sketch, finish, primitive

ROOT = Path(__file__).resolve().parent
OUT = ROOT / 'generated/pendant-case'
W, L, ROUND, TRIM = 39, 50, 4, 8        # outside, corner radius, and the two corners cut off to show which way round
SKIN, BEVEL, FIT = 2, 1.5, .1           # wall round the lip, the bevel on the outside edges, room between the halves
FLOOR, CELL_ROOM = 1.2, 4.3             # under the battery; from the ledge the ring sits on down to below the cell
RING_Y = -8.6                           # where the ring's centre is
OUTER = attachment.R + attachment.BAND  # the ring's radius
NEST = FLOOR + CELL_ROOM                # the ledge under the ring
BOARD_Z = NEST - attachment.BACK        # the board's back
TOP = BOARD_Z + attachment.TUNNEL['top']                            # the tray's top: level with the ring's top
SPLIT, LID_Z = TOP - 2.5, TOP + FIT
CEILING = LID_Z + .8                    # clear of the LEDs and the chain
HEIGHT = LID_Z + 3.6                    # room for the magnets in the lid
MAGNETS = [(13, 19), (-13, -19)]        # 5 x 3 mm, one pair in each corner that is not cut off
HALL = (3.9, 2.2)                       # the hall sensor, from the board's centre
HALL_TOP = BOARD_Z + 1.89               # the top of its package
SLEEP = HALL_TOP + .16                  # the face of the 2 x 1 mm magnet: as close as the old case has it

def polygon(points):
    """Signed distance to a convex polygon given anticlockwise."""
    def f(p, q):
        inside, best = True, 1e9
        for (ax, ay), (bx, by) in zip(points, points[1:] + points[:1]):
            ex, ey = bx - ax, by - ay
            t = max(0, min(1, ((p - ax) * ex + (q - ay) * ey) / (ex * ex + ey * ey)))
            best = min(best, math.hypot(p - ax - t * ex, q - ay - t * ey))
            if ex * (q - ay) - ey * (p - ax) < 0: inside = False
        return -best if inside else best
    return f

def rounded(points, r):
    """The convex polygon with its corners rounded by r, keeping its outside size: each side moves in by r, the
    smaller polygon is found where they meet, and its outline is pushed back out by r."""
    lines = []
    for (ax, ay), (bx, by) in zip(points, points[1:] + points[:1]):
        n = math.hypot(bx - ax, by - ay)
        nx, ny = -(by - ay) / n, (bx - ax) / n                      # inward normal, for an anticlockwise polygon
        lines.append(((ax + r * nx, ay + r * ny), (bx - ax, by - ay)))
    inner = []
    for ((px, py), (dx, dy)), ((qx, qy), (ex, ey)) in zip(lines[-1:] + lines[:-1], lines):
        t = ((qx - px) * ey - (qy - py) * ex) / (dx * ey - dy * ex)
        inner.append((px + t * dx, py + t * dy))
    f = polygon(inner)
    return lambda p, q: f(p, q) - r

def case_shape():
    x, y = W / 2, L / 2
    return rounded([(x - TRIM, -y), (x, -y + TRIM), (x, y), (-x + TRIM, y), (-x, y - TRIM), (-x, -y)], ROUND)

def ring_shape(room=.3):
    f = attachment.crown_outline(OUTER)
    return lambda p, q: f(p, q - RING_Y) - room

def chain_shape():
    f = rounded([(11, RING_Y + 13), (11, 12), (9, 21.5), (-9, 21.5), (-11, 12), (-11, RING_Y + 13)], 3)  # wide where the chain leaves the ring
    return f

def union(*shapes): return lambda p, q: min(s(p, q) for s in shapes)

def trace(shape, inset=0., count=180):
    """Evenly spaced points round an outline, moved in by `inset`."""
    def settle(p, q):
        for _ in range(12):
            d, e = shape(p, q) + inset, 1e-5
            gx, gy = (shape(p + e, q) + inset - d) / e, (shape(p, q + e) + inset - d) / e
            g = gx * gx + gy * gy or 1
            p, q = p - d * gx / g, q - d * gy / g
        return p, q, gx / math.sqrt(g), gy / math.sqrt(g)
    walk, step = [settle(0, -L)], .03
    while len(walk) < 100 or math.hypot(walk[-1][0] - walk[0][0], walk[-1][1] - walk[0][1]) > step * .75:
        p, q, gx, gy = walk[-1]
        walk.append(settle(p - gy * step, q + gx * step))
        if len(walk) > 40000: raise SystemExit('outline did not close')
    return [[round(walk[round(k * len(walk) / count) % len(walk)][i], 4) for i in (0, 1)] for k in range(count)]

def slab(name, shape, inset, z0, z1, op='cut', **kw):
    sketch(f'{name} outline', z0)
    pts = trace(shape, inset)
    cmd('sketch.spline.fit_point', points=pts + pts[:1])
    finish()
    primitive('extrude', name, op, distance=round(z1 - z0, 4), **kw)

def loft(name, shape, levels, op='new', **kw):
    for i, (z, inset) in enumerate(levels):
        sketch(f'{name} level {i}', z)
        pts = trace(shape, inset)
        cmd('sketch.spline.fit_point', points=pts + pts[:1])
        finish()
    for i in range(len(levels) - 1):
        primitive('loft', f'{name} {i}', op if i == 0 or op == 'cut' else 'join', sections=[dict(sketch=f'{name} level {i}'), dict(sketch=f'{name} level {i + 1}')], **(kw if i == 0 else dict(participants=[kw['body_name']]) if 'body_name' in kw else {}))

def tray():
    loft('Tray', case_shape(), [(0, BEVEL), (BEVEL, 0), (SPLIT, 0)], body_name='Pendant case tray')
    slab('Lip', case_shape(), SKIN, SPLIT, TOP, 'join')
    slab('Ring pocket', ring_shape(), 0, NEST, TOP + 1)
    cyl('Cell pocket', OUTER - .85, FLOOR, NEST - FLOOR + .1, y=RING_Y)      # clear of the holder's corners and tabs
    cyl('Finger notch', 4, NEST - 2, TOP - NEST + 3, y=RING_Y - OUTER + .4)
    slab('Chain pocket', union(chain_shape(), ring_shape(-1.5)), 0, TOP - 3.5, TOP + 1)
    for i, (x, y) in enumerate(MAGNETS): cyl(f'Magnet {i}', 2.525, TOP - 3, 4, x=x, y=y)

def lid():
    loft('Lid', case_shape(), [(SPLIT, 0), (HEIGHT - BEVEL, 0), (HEIGHT, BEVEL)], body_name='Pendant case lid')
    slab('Lip room', case_shape(), SKIN - FIT, SPLIT - 1, LID_Z)
    slab('Clear of the ring and chain', union(ring_shape(), chain_shape()), 0, LID_Z - .1, CEILING)
    for i, (x, y) in enumerate(MAGNETS): cyl(f'Magnet {i}', 2.525, LID_Z - .2, 3.2, x=x, y=y)
    x, y = HALL[0], RING_Y + HALL[1]
    cyl('Sleep magnet boss', 1.6, SLEEP, CEILING - SLEEP + .1, 'join', x=x, y=y)     # hangs down to just above the sensor
    cyl('Sleep magnet', 1.05, SLEEP - .1, 1.35, x=x, y=y)

PARTS = dict(tray=tray, lid=lid)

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

def flipped_lid():
    """The lid turned over, its flat top on the bed, so that it prints without supports."""
    import struct
    data = (OUT / 'lid.stl').read_bytes()
    count = struct.unpack_from('<I', data, 80)[0]
    out = bytearray(data[:84])
    for i in range(count):
        v = struct.unpack_from('<12f', data, 84 + 50 * i)          # normal and three corners: turn half round y
        out += struct.pack('<12f', *[c for k in range(4) for c in (-v[3 * k], v[3 * k + 1], -v[3 * k + 2] + (HEIGHT if k else 0))])
        out += data[84 + 50 * i + 48: 84 + 50 * i + 50]
    (OUT / 'lid-print.stl').write_bytes(bytes(out))
    (OUT / '30.stl').write_bytes((ROOT / 'generated/attachment/30.stl').read_bytes())

if __name__ == '__main__':
    OUT.mkdir(parents=True, exist_ok=True)
    for n in sys.argv[1:] or PARTS: make(n)
    import plate
    flipped_lid()
    plate.lay_out([['tray', 'lid-print', '30']], OUT, ROOT / 'print/necklace-case.3mf',
                  {'tray': 'Necklace case tray', 'lid-print': 'Necklace case lid', '30': 'Necklace ring 30'})
