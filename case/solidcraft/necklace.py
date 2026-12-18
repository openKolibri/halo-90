"""Four necklace cases for one board, each holding the chain in another way. Ideas to choose from.

    python3 necklace.py           build them all into generated/necklace
    python3 necklace.py B D       build only these

All of them close the back, leave the front open and take the board one way round. Nothing needs supports.
Millimetres; the board's back is z = 0, its LEDs face +z and +y is up when worn.
"""
import json, math, subprocess, sys, tempfile
from pathlib import Path
sys.dont_write_bytecode = True
import build
from build import cyl, box, poly, turned, sketch, finish, primitive, line, cmd

ROOT = Path(__file__).resolve().parent
OUT = ROOT / 'generated/necklace'
T, SEAT, BODY = .8, 12.1, 13.2          # board thickness, radius of the room for it, radius of the case
FRONT, FLOOR, BACK = 1.4, -4.6, -5.4    # just above the LEDs; just behind the battery holder; four layers behind that

# ---- outlines: circles melted together, so that nothing meets at a corner

def circle(x, y, r): return lambda p, q: math.hypot(p - x, q - y) - r

def melt(k, *shapes):
    def f(p, q):
        d = shapes[0](p, q)
        for s in shapes[1:]:
            e = s(p, q); h = max(k - abs(d - e), 0) / k
            d = min(d, e) - h * h * k / 4
        return d
    return f

def drop(r, top, tip):
    """The round case and a tip of radius `tip` at y = top, joined by their tangents."""
    b = (r - tip) / top; a = math.sqrt(1 - b * b)
    def f(p, q):
        p = abs(p); k = -b * p + a * q
        if k < 0: return math.hypot(p, q) - r
        if k > a * top: return math.hypot(p, q - top) - tip
        return p * a + q * b - r
    return f

EAR = [(16.9 * math.cos(math.radians(a)), 16.9 * math.sin(math.radians(a))) for a in (50, 130)]
SHAPES = dict(
    A=melt(3.5, circle(0, 0, BODY), circle(0, 14.9, 3.8)),
    B=melt(3.5, circle(0, 0, BODY), circle(0, 14.8, 4.5)),
    C=melt(4.5, circle(0, 0, BODY), circle(*EAR[0], 2.6), circle(*EAR[1], 2.6)),
    D=drop(BODY, 16.6, 3.9))

def trace(shape, inset, count=120):
    """Evenly spaced points along the outline, moved in by `inset`, anticlockwise from the bottom."""
    def settle(p, q):
        for _ in range(8):
            d, e = shape(p, q) + inset, 1e-5
            gx, gy = (shape(p + e, q) + inset - d) / e, (shape(p, q + e) + inset - d) / e
            g = gx * gx + gy * gy
            p, q = p - d * gx / g, q - d * gy / g
        return p, q, gx / math.sqrt(g), gy / math.sqrt(g)
    walk, step = [settle(0, -BODY)], .02
    while len(walk) < 100 or math.hypot(walk[-1][0] - walk[0][0], walk[-1][1] - walk[0][1]) > step * .75:
        p, q, gx, gy = walk[-1]
        walk.append(settle(p - gy * step, q + gx * step))
    half = [walk[round(k * len(walk) / count) % len(walk)] for k in range(count // 2 + 1)]
    half = [(p, q) for p, q, *_ in half]
    half[0], half[-1] = (0, half[0][1]), (0, half[-1][1])
    return half + [(-p, q) for p, q in half[-2:0:-1]]      # exactly symmetric

def body(name, shape, levels):
    """Loft the outline through (z, inset) levels."""
    for i, (z, inset) in enumerate(levels):
        sketch(f'Outline {i}', z)
        pts = [[round(p, 5), round(q, 5)] for p, q in trace(shape, inset)]
        cmd('sketch.spline.fit_point', points=pts + pts[:1])
        finish()
    for i in range(len(levels) - 1):
        primitive('loft', f'Body {i}', 'join' if i else 'new', sections=[dict(sketch=f'Outline {i}'), dict(sketch=f'Outline {i + 1}')], **({} if i else dict(body_name=name)))

def ring(name, r0, r1, z0, z1, a, w, op='cut', **at):
    turned(name, [[r0, z0], [r1, z0], [r1, z1], [r0, z1]], a, w, op=op, **at)

def across(name, y, z, pts):
    """Turn a section (x, radius) about a line across the case, for the chain."""
    sketch(name + ' section', 0, dict(origin=[0, y, z], x_dir=[1, 0, 0], y_dir=[0, 1, 0]))
    line(pts, True); finish()
    primitive('revolve', name, 'cut', axis='x', angle='360 deg')

def posts(base, floor, top, low):
    """They stand in the gaps the battery holder leaves. The cell stands out 10.55 mm below the middle and only
    9.45 mm above it, so the post at the top lets the board in one way round. The lower two stop it turning; they
    lean back, so that the holder clears them as the board tips out."""
    ring('Top post', 9.75, base, floor - .2, top, 90, 40, 'join')
    face = lambda z: round(11.1 + .4 * min(max((z + 4.4) / 3.2, 0), 1), 3)
    for a in (230.5, 309.5):
        turned(f'Post {a}', [[11.1, floor - .2], [base, floor - .2], [base, low], [face(low), low], [face(min(low, -1.2)), min(low, -1.2) - .01], [11.1, -4.4]], a, 33, op='join')

# ---- one part: the board tucks under a fixed lip at the top, and three springy tongues click over its edge

def cup(name, shape):
    body(name, shape, [(BACK, 1.1), (BACK + .5, .45), (BACK + 1.2, 0), (FRONT - .4, 0), (FRONT, .35)])
    cyl('Room', SEAT, FLOOR, FRONT - FLOOR + 1)
    posts(SEAT + .3, FLOOR, 0, 0)
    hook = lambda r, z: [[SEAT + .25, z], [SEAT, z], [r, z + SEAT - r], [r, 1.15], [SEAT, FRONT], [SEAT + .25, FRONT]]
    turned('Fixed lip', hook(11.7, .75)[:3] + [[11.7, FRONT], [SEAT + .25, FRONT]], 90, 36, op='join')
    for a in (0, 180, 270):
        turned(f'Snap lip {a}', hook(11.8, .65), a, 24, op='join')
        for s in (-16, 16): ring(f'Slit {a + s}', SEAT - .3, BODY + 1, FLOOR + .3, FRONT + 1, a + s, 2.8)
    cyl('Push hole', 3.5, BACK - 1, 3, y=-3.5)           # a finger here tips the board out; sound comes in

def A_frame():
    """Printed front down. The board goes in from behind, so the front lip is a closed ring."""
    shape = SHAPES['A']
    body('Frame', shape, [(FRONT, .4), (FRONT - .4, 0), (BACK + .5, 0), (BACK, .5)])
    cyl('Room', SEAT, BACK - 1, T - BACK + 1)
    turned('Window', [[0, T - .1], [11.75, T - .1], [11.75, FRONT - .2], [11.95, FRONT], [11.95, FRONT + 1], [0, FRONT + 1]])
    box('Room for the tongue', -1.95, 11.5, BACK - 1, 3.9, 10, BACK * -1 + 1 - .5)
    ring('Catch', SEAT - .3, BODY + 1, -4.5, -2.8, 270, 27)
    chain_hole()

def A_cap():
    """Printed outside down. Hooks in at the bottom; its tongue goes between the sides of the frame's crown.
    It rests against the battery holder, which holds the board to the front lip."""
    shape, back = SHAPES['A'], BACK + .1
    cyl('Cap', SEAT - .2, back, .8, 'new', body_name='Cap')
    posts(SEAT - .2, back + .8, -1.7, -3.1)              # low enough to swing out past the cell and the frame
    ring('Hook post', 11.2, SEAT - .2, back + .6, -3.1, 270, 20, 'join')
    # Close to the back, so that the cap swings about its own edge.
    turned('Hook', [[11.5, -4.7], [11.75, -4.6], [12.75, -3.6], [12.75, -3.1], [11.5, -3.1]], 270, 20, op='join')
    xs = [-1.7 + .34 * i for i in range(11)]
    top = [[round(x, 4), round(next(19.5 - .01 * i for i in range(900) if shape(x, 19.5 - .01 * i) < -.15), 4)] for x in xs]
    poly('Tongue', [[1.7, 10.5], [-1.7, 10.5]] + top, back, 4.5, 'join')
    for i, (x, y) in enumerate([(0, -6.5), (-3, -6.2), (3, -6.2)]): cyl(f'Sound hole {i}', .6, BACK - 1, 3, x=x, y=y)
    chain_hole()

def chain_hole():
    r, w = 1.5, 5
    across('Chain hole', 15.6, -2.6, [[-9, 0], [-9, r + 5], [-w + 1, r], [w - 1, r], [9, r + 5], [9, 0]])

def B():
    """The chain is laid into a smile-shaped groove from behind; a narrower mouth keeps it in."""
    cup('Case', SHAPES['B'])
    for name, half, z0, z1 in (('Mouth', 1.08, BACK - 1, BACK + .8), ('Groove', 1.42, BACK + .75, -1.9)):
        ring(name, 6 - half, 6 + half, z0, z1, 270, 150, y=21)

def C():
    """Each end of a ball chain goes in from behind and slides up into a shoulder."""
    cup('Case', SHAPES['C'])
    for k, a in enumerate((50, 130)):
        c, s = math.cos(math.radians(a)), math.sin(math.radians(a))
        at = lambda u, v: [round(u * c - v * s, 4), round(u * s + v * c, 4)]
        (x0, y0), (x1, y1) = at(14.75, 0), at(16.9, 0)
        cyl(f'Way in {k}', 1.45, BACK - 1, 5, x=x0, y=y0)
        cyl(f'Bead seat {k}', 1.45, BACK + .9, 3.1, x=x1, y=y1)
        poly(f'Bead way {k}', [at(14.75, -1.45), at(16.9, -1.45), at(16.9, 1.45), at(14.75, 1.45)], BACK + .9, 3.1)
        poly(f'Slot {k}', [at(14.75, -.65), at(21, -.65), at(21, .65), at(14.75, .65)], BACK - 1, 3.9)

def D():
    """A drop with a tunnel through its tip, wide enough for the end of a finished chain."""
    cup('Case', SHAPES['D'])
    y0, y1, z0, z1, c = 14.3, 18.9, -4.4, .2, 1.1
    sketch('Tunnel section', -12, 'YZ')
    line([[y0 + c, z0], [y1 - c, z0], [y1, z0 + c], [y1, z1 - c], [y1 - c, z1], [y0 + c, z1], [y0, z1 - c], [y0, z0 + c]], True)
    finish()
    primitive('extrude', 'Tunnel', 'cut', distance=24)

PARTS = dict(A_frame=A_frame, A_cap=A_cap, B=B, C=C, D=D)

def make(name):
    steps = build.commands(PARTS[name])
    with tempfile.TemporaryDirectory() as tmp:
        script = Path(tmp) / 'script.json'
        script.write_text(json.dumps(dict(commands=steps)))
        r = subprocess.run([build.CLI, 'run', str(script), '--param-check', 'strict', '--quiet', '--quality', 'fine', '--save', str(OUT / f'{name}.sc'),
                            '--out', str(OUT / f'{name}.step'), '--out', str(OUT / f'{name}.stl')], capture_output=True, text=True)
        if r.returncode: raise SystemExit(f'{name}: {r.stderr[-900:]}')
    bodies = json.loads(subprocess.check_output([build.CLI, 'eval', str(OUT / f'{name}.sc')]))['bodies']
    print(name, len(bodies), 'body', round(sum(b['volume_mm3'] for b in bodies), 1), 'mm3', flush=True)

if __name__ == '__main__':
    OUT.mkdir(parents=True, exist_ok=True)
    for n in PARTS:
        if not sys.argv[1:] or n[0] in sys.argv[1:] or n in sys.argv[1:]: make(n)
