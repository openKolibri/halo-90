"""Two storage cases for the necklace as it is made: the board in ring 23, a 4 mm jump ring through the ring's loop,
and the 60 cm curb chain threaded through the jump ring, all kept together, with a spare CR2032 under the pendant as
in the earring case.

    python3 necklace_case.py          build A and B into generated/necklace-case, with their print plates
    python3 necklace_case.py A        build one of them

A  Wound: the pendant in the middle and the chain, clasped shut and doubled, wound round it in a channel. 45.5 mm square.
B  Pocket: the pendant at one end and the chain dropped loose into a pocket that wraps round the top of the ring.
E  A single earring: ring 23 with its leverback on and a spare cell below, one pocket of the earring case. The
   leverback lies folded along the ring's side in an upright slot, where the earring case keeps it.

The tray prints in black PETG and the lid in translucent red PETG, each on its own plate. Two pairs of 5 x 3 mm magnets
hold it shut, as in the earring case, and a 2 x 1 mm magnet in the lid sits over the hall sensor, so that the board
sleeps while the case is shut. One corner is cut off, so the lid goes on one way round only and the sleep magnet always
lands over the sensor. Millimetres; the case lies on its back, z up, the ring's loop towards +y.
"""
import json, math, sys
from pathlib import Path
sys.dont_write_bytecode = True
import build, attachment, pendant_case
from build import cyl, box, primitive
from pendant_case import rounded, slab, loft

ROOT = Path(__file__).resolve().parent
OUT = ROOT / 'generated/necklace-case'
SKIN, BEVEL, FIT = 1.6, 1.5, .1         # wall round the lip, the bevel on the outside edges, room between the halves
FLOOR, CELL_ROOM = 1.2, 4.3             # under the spare battery; from the ledge the ring sits on down to below the cell
SPARE_R, SPARE = 10.4, FLOOR + 3.4      # the spare CR2032's well, 0.4 mm round it, and the top of the well
OUTER = attachment.R + attachment.BAND  # ring 23's radius, 12.9
NEST = SPARE + CELL_ROOM                # the ledge under the ring
BOARD_Z = NEST - attachment.BACK        # the board's back
TOP = BOARD_Z + 2.3                     # the tray's top: 0.4 mm over the tallest part on the board
SPLIT, LID_Z = TOP - 2.5, TOP + FIT
CEILING = LID_Z + .8                    # the lid's inside: keeps the chain in its channel or pocket
HEIGHT = LID_Z + 3.6                    # room for the magnets in the lid
HALL = (3.9, 2.2)                       # the hall sensor, from the board's centre
# The lid prints solid, so a magnet cannot press into a hole of its own size, as it can in the tray's 25 % infill.
# Its pockets are 0.3 mm (5 mm magnets) and 0.4 mm (2 mm magnet) wider, with three thin ribs that the magnet
# crushes as it goes in, and a lead-in at the mouth. After the first lids, December 2026.
POCKETS = {5: (2.65, 2.52, 3.0), 2: (1.2, 1.03, 1.0)}   # magnet: pocket radius, radius inside the ribs, depth
# The 2 x 1 mm magnet sits flush with the lid's inside, 1.3 mm over the hall sensor's package. The HAL2041
# switches at 60 gauss or less; a 2 x 1 mm N35 magnet gives about 300 there.
SLEEP = CEILING
LOOP = (.25, 16.05)                     # the centre of ring 23's loop, from attachment.holder with case=True

def smax(a, b, k=2.5):
    h = max(k - abs(a - b), 0) / k
    return max(a, b) + h * h * k / 4

def smin(a, b, k=2.5): return -smax(-a, -b, k)

def ring23(cy, room=.3):
    """Ring 23 seen from the front, centred at (0, cy), grown by `room`: the band, the neck and the loop."""
    def f(p, q):
        q -= cy
        band = math.hypot(p, q) - OUTER - room
        dx, dy = abs(p) - 2.65 - room, max(-q, q - LOOP[1])          # the neck, as a bar up to the loop's centre
        neck = math.hypot(max(dx, 0), max(dy, 0)) + min(max(dx, dy), 0)
        loop = math.hypot(p - LOOP[0], q - LOOP[1]) - 1.6 - room
        return min(band, neck, loop)
    return f

def square(w, l, r, trim, at=(0, 0), corner='top left'):
    """The outline: a rounded rectangle centred at `at`, with one corner cut off."""
    x, y, (cx, cy) = w / 2, l / 2, at
    if corner == 'top left': pts = [(-x, -y), (x, -y), (x, y), (-x + trim, y), (-x, y - trim)]
    else: pts = [(-x + trim, -y), (x, -y), (x, y), (-x, y), (-x, -y + trim)]
    return rounded([(cx + p, cy + q) for p, q in pts], r)

DESIGNS = {
    # Wound: the channel runs round the pendant, from just outside the ring to the lip.
    'A': dict(name='Wound', W=45.5, L=45.5, ROUND=7, TRIM=8, RING_Y=0., INNER=14.2, CHANNEL=20.,
              MAGNETS=[(16.85, 16.85), (-16.85, -16.85)], NOTCHES=[(0, -11.)]),
    # Pocket: the ring at the bottom, the chain pocket above and round its shoulders.
    'B': dict(name='Pocket', W=40, L=48, ROUND=6.5, TRIM=8, RING_Y=-8.8, INNER=14.2,
              MAGNETS=[(14.35, 18.35), (-14.35, -18.35)], NOTCHES=[(11.5, -8.8), (-11.5, -8.8)]),
    # One earring. The leverback, as the earring case holds it, from attachment_case in render.py: upright in the
    # plane 0.11 mm beyond the loop's centre, from 0.35 to 15.5 mm along +x and 5.8 mm below the board's back to
    # 4.7 mm above it, its lever 6.1 mm below. The slot is the earring case's: 2.77 mm wide.
    'E': dict(name='Single earring', W=38, L=37, AT=(3, 2.5), CORNER='bottom left', ROUND=6.5, TRIM=7, RING_Y=0., INNER=14.2,
              MAGNETS=[(16.35, -10.35), (-10.35, 15.35)], NOTCHES=[(-7.4, -7.4)], SLOT=(-.5, 17.6, 16.46, 1.39)),
}
WIRE = (-6.1, 4.7)                      # the leverback's lowest and highest points, from the board's back

def shapes(d):
    outline = square(d['W'], d['L'], d['ROUND'], d['TRIM'], d.get('AT', (0, 0)), d.get('CORNER', 'top left'))
    ring = ring23(d['RING_Y'])
    if 'CHANNEL' in d:
        chain = lambda p, q: math.hypot(p, q - d['RING_Y']) - d['CHANNEL']
    else:
        def chain(p, q):
            inside = outline(p, q) + SKIN + 1.0                               # 1 mm of lip outside the pocket
            above = d['RING_Y'] + 6 - q                                       # above the ring's widest part
            ring_wall = d['INNER'] - math.hypot(p, q - d['RING_Y'])           # 1 mm of wall round the ring
            magnet = 2.525 + 1.2 - math.hypot(p - d['MAGNETS'][0][0], q - d['MAGNETS'][0][1])   # 1.2 mm round the top magnet
            return smax(smax(smax(inside, above), ring_wall, 1.5), magnet, 2.)
    return outline, ring, chain

def tray(d):
    outline, ring, chain = shapes(d)
    loft('Tray', outline, [(0, BEVEL), (BEVEL, 0), (SPLIT, 0)], body_name=f'Necklace case {d["key"]} tray')
    slab('Lip', outline, SKIN, SPLIT, TOP, 'join')
    if 'CHANNEL' in d:
        cyl('Channel', d['CHANNEL'], FLOOR, TOP - FLOOR + 1, y=d['RING_Y'])
        cyl('Island', d['INNER'], FLOOR - .1, TOP - FLOOR + .1, 'join', y=d['RING_Y'])      # the pendant's island
    elif 'SLOT' in d:
        u0, u1, v, w = d['SLOT']
        bottom = BOARD_Z + WIRE[0] - 1
        box('Wire slot', u0, v - w, bottom, u1 - u0, 2 * w, TOP - bottom + 1)
    else:
        slab('Chain pocket', chain, 0, FLOOR, TOP + 1)
    slab('Ring pocket', ring, 0, NEST, TOP + 1)
    cyl('Cell pocket', OUTER - .85, SPARE, NEST - SPARE + .1, y=d['RING_Y'])                 # clear of the holder's corners and tabs
    cyl('Spare cell', SPARE_R, FLOOR, SPARE - FLOOR + .1, y=d['RING_Y'])
    # Down to the spare cell, to lift the pendant and then the cell out.
    for i, (x, y) in enumerate(d['NOTCHES']): cyl(f'Finger notch {i}', 3, FLOOR + 1.2, TOP - FLOOR, x=x, y=y)
    for i, (x, y) in enumerate(d['MAGNETS']): cyl(f'Magnet {i}', 2.525, TOP - 3, 4, x=x, y=y)
    ax, ay = d.get('AT', (0, 0))
    box('Thumb notch', ax - 7, ay - d['L'] / 2 - 1, SPLIT - 1.3, 14, 2, 1.4)                        # a fingernail under the lid

def lid(d):
    outline, ring, chain = shapes(d)
    loft('Lid', outline, [(SPLIT, 0), (HEIGHT - BEVEL, 0), (HEIGHT, BEVEL)], body_name=f'Necklace case {d["key"]} lid')
    slab('Lip room', outline, SKIN - FIT, SPLIT - 1, LID_Z)
    if 'CHANNEL' in d: cyl('Over the channel', d['CHANNEL'], LID_Z - .1, CEILING - LID_Z + .1, y=d['RING_Y'])
    elif 'SLOT' in d:
        u0, u1, v, w = d['SLOT']
        slab('Over the ring', ring, 0, LID_Z - .1, CEILING)
        box('Wire slot', u0, v - w, LID_Z - .1, u1 - u0, 2 * w, BOARD_Z + WIRE[1] + .6 - LID_Z + .1)
    else:
        slab('Over the pocket', chain, 0, LID_Z - .1, CEILING)
        slab('Over the ring', ring, 0, LID_Z - .1, CEILING)
    for i, (x, y) in enumerate(d['MAGNETS']): pocket(f'Magnet {i}', 5, x, y, LID_Z)
    pocket('Sleep magnet', 2, HALL[0], d['RING_Y'] + HALL[1], CEILING)

def pocket(name, size, x, y, mouth):
    """A pocket for a magnet, opening downwards at `mouth`, with three crush ribs and a lead-in."""
    wide, inner, depth = POCKETS[size]
    cyl(name, wide, mouth - .2, depth + .2, x=x, y=y)
    rib = .3
    for k in range(3):
        a = math.radians(90 + 120 * k)
        cyl(f'{name} rib {k}', rib, mouth + .5, depth - .5, 'join', x=round(x + (inner + rib) * math.cos(a), 4), y=round(y + (inner + rib) * math.sin(a), 4))
    primitive('cone', f'{name} lead-in', 'cut', radius=wide + .35, top_radius=wide, base=[x, y, mouth - .01], height=.36)

def make(key, part):
    d = dict(DESIGNS[key], key=key)
    pendant_case.OUT = OUT
    pendant_case.PARTS = {f'{key}-{part}': lambda: (tray if part == 'tray' else lid)(d)}
    pendant_case.make(f'{key}-{part}')

def flipped(name):
    """The lid turned over, its flat top on the bed, so that it prints without supports."""
    import struct
    data = (OUT / f'{name}.stl').read_bytes()
    count = struct.unpack_from('<I', data, 80)[0]
    out = bytearray(data[:84])
    for i in range(count):
        v = struct.unpack_from('<12f', data, 84 + 50 * i)          # normal and three corners: turn half round y
        out += struct.pack('<12f', *[c for k in range(4) for c in (-v[3 * k], v[3 * k + 1], -v[3 * k + 2] + (HEIGHT if k else 0))])
        out += data[84 + 50 * i + 48: 84 + 50 * i + 50]
    (OUT / f'{name}-print.stl').write_bytes(bytes(out))

if __name__ == '__main__':
    OUT.mkdir(parents=True, exist_ok=True)
    keys = sys.argv[1:] or list(DESIGNS)
    import plate
    for key in keys:
        for part in ('tray', 'lid'): make(key, part)
        flipped(f'{key}-lid')
        stem, what = ('earring-case-single', 'Single earring case') if key == 'E' else (f'necklace-case-{key}', f'Necklace case {key}')
        plate.lay_out([[f'{key}-tray']], OUT, ROOT / f'print/{stem}-tray.3mf', {f'{key}-tray': f'{what} tray'})
        plate.lay_out([[f'{key}-lid-print']], OUT, ROOT / f'print/{stem}-lid.3mf', {f'{key}-lid-print': f'{what} lid'})
    info = {k: dict(ring_y=d['RING_Y'], board_z=BOARD_Z, magnets=d['MAGNETS'], hall=HALL, sleep=SLEEP, lid_z=LID_Z, height=HEIGHT,
                    top=TOP, floor=FLOOR, spare=SPARE, slot=d.get('SLOT'), wire=WIRE, channel=d.get('CHANNEL'), inner=d['INNER'], size=[d['W'], d['L']]) for k, d in DESIGNS.items()}
    (OUT / 'info.json').write_text(json.dumps(info, indent=1))
