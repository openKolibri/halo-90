"""Storage cases for the necklace as it is made: the board in ring 23, a 4 mm jump ring through the ring's loop,
and the 60 cm curb chain threaded through the jump ring, all kept together, with a spare CR2032 under the pendant as
in the earring case.

    python3 necklace_case.py          build them all into generated/necklace-case, with their print plates
    python3 necklace_case.py A        build one of them

A  Wound: the pendant in the middle and the chain, clasped shut and doubled, wound round it in a channel. 45.5 mm square.
B  Pocket: the pendant at one end and the chain dropped loose into a pocket that wraps round the top of the ring.
C  Slide: B's layout with a lid that slides out like a wooden box's, at the pendant's end. In A the chain stuck to the
   closing magnets, so here they are only at that end, and neither they nor the sleep magnet pass over the chain.
E  A single earring: ring 23 with its leverback on and a spare cell below, one pocket of the earring case. The
   leverback lies folded along the ring's side in an upright slot, where the earring case keeps it.

The tray prints in black PETG and the lid in translucent red PETG, each on its own plate. In A, B and E two pairs of 5 x 3 mm magnets
hold it shut, as in the earring case, and a 2 x 1 mm magnet in the lid sits over the hall sensor, so that the board
sleeps while the case is shut. One corner is cut off, so the lid goes on one way round only and the sleep magnet always
lands over the sensor. Millimetres; the case lies on its back, z up, the ring's loop towards +y.
"""
import json, math, sys
from concurrent.futures import ProcessPoolExecutor
from pathlib import Path
sys.dont_write_bytecode = True
import build, attachment, pendant_case
from build import cyl, box, primitive
from pendant_case import rounded, slab, loft
from build import cmd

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
              MAGNETS=[(16.35, -10.35), (-10.35, 15.35)], NOTCHES=[(-7.4, -7.4)], SLOT=(-.5, 17.6, 16.46, 1.39),
              SEALED=True, HEIGHT=LID_Z + 4.2),
}
# E's magnets are dropped in while it prints and sealed in, as in C. They lie flat, 0.4 mm of plastic between each and the
# seam: a round hole 0.3 mm wider than the magnet, and three ribs that grip its rim. The ribs stop short and end in a
# point, so the magnet drops in part way and is then pushed down. Every height is on a 0.2 mm layer line as it prints.
# In the first print the ribs pressed twice as hard, and one magnet stopped short of the bottom.
# The tray's two go in one each way up: the same way up, they leave 17 gauss at the hall sensor in the open tray, not 4.
SEAL, SEALED_ROOM = .4, 3.2             # plastic over the magnet; the hole's depth, 0.2 mm more than the magnet
SEALED = (2.65, 2.475, .4, 1.8, .5)     # the hole's radius, the radius inside the ribs, the ribs' own, their height, their points'
SLEEP_ROOM = (1.3, 1.2)                 # the 2 x 1 mm magnet's hole: radius and depth
SEALED_TRAY = [(round(TOP - SEAL, 3), 'Push both 5x3 magnets right down, one each way up')]
SEALED_LID = [(round(LID_Z + 4.2 - CEILING - SEAL, 3), 'Drop in the 2x1 magnet'),
              (round(4.2 - SEAL, 3), 'Push both 5x3 magnets right down, the face that sticks to the tray up')]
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
    for i, (x, y) in enumerate(d['MAGNETS']):
        if d.get('SEALED'): sealed(f'Magnet {i}', x, y, TOP - SEAL - SEALED_ROOM, 1)
        else: cyl(f'Magnet {i}', 2.525, TOP - 3, 4, x=x, y=y)
    ax, ay = d.get('AT', (0, 0))
    box('Thumb notch', ax - 7, ay - d['L'] / 2 - 1, SPLIT - 1.3, 14, 2, 1.4)                        # a fingernail under the lid

def lid(d):
    outline, ring, chain = shapes(d)
    high = d.get('HEIGHT', HEIGHT)
    loft('Lid', outline, [(SPLIT, 0), (high - BEVEL, 0), (high, BEVEL)], body_name=f'Necklace case {d["key"]} lid')
    slab('Lip room', outline, SKIN - FIT, SPLIT - 1, LID_Z)
    if 'CHANNEL' in d: cyl('Over the channel', d['CHANNEL'], LID_Z - .1, CEILING - LID_Z + .1, y=d['RING_Y'])
    elif 'SLOT' in d:
        u0, u1, v, w = d['SLOT']
        slab('Over the ring', ring, 0, LID_Z - .1, CEILING)
        box('Wire slot', u0, v - w, LID_Z - .1, u1 - u0, 2 * w, BOARD_Z + WIRE[1] + .6 - LID_Z + .1)
    else:
        slab('Over the pocket', chain, 0, LID_Z - .1, CEILING)
        slab('Over the ring', ring, 0, LID_Z - .1, CEILING)
    if d.get('SEALED'):
        for i, (x, y) in enumerate(d['MAGNETS']): sealed(f'Magnet {i}', x, y, LID_Z + SEAL + SEALED_ROOM, -1)
        cyl('Sleep magnet', SLEEP_ROOM[0], CEILING + SEAL, SLEEP_ROOM[1], x=HALL[0], y=d['RING_Y'] + HALL[1])
        return
    for i, (x, y) in enumerate(d['MAGNETS']): pocket(f'Magnet {i}', 5, x, y, LID_Z)
    pocket('Sleep magnet', 2, HALL[0], d['RING_Y'] + HALL[1], CEILING)

def sealed(name, x, y, floor, up, room=SEALED_ROOM):
    """A closed hole for a 5 x 3 mm magnet lying flat. `floor` is the end it is pushed down to, and `up` is 1 if the part
    prints the way it is drawn, or -1 if it prints upside down."""
    wide, inner, rib, high, point = SEALED
    cyl(name, wide, min(floor, floor + up * room), room, x=x, y=y)
    for k in range(3):
        a = math.radians(90 + 120 * k)
        at = round(x + (inner + rib) * math.cos(a), 4), round(y + (inner + rib) * math.sin(a), 4)
        cyl(f'{name} rib {k}', rib, min(floor - up * .1, floor + up * high), high + .1, 'join', x=at[0], y=at[1])
        ends = (rib, .15) if up > 0 else (.15, rib)
        primitive('cone', f'{name} rib point {k}', 'join', radius=ends[0], top_radius=ends[1], base=[*at, min(floor + up * high, floor + up * (high + point))], height=point)

def pocket(name, size, x, y, mouth):
    """A pocket for a magnet, opening downwards at `mouth`, with three crush ribs and a lead-in."""
    wide, inner, depth = POCKETS[size]
    cyl(name, wide, mouth - .2, depth + .2, x=x, y=y)
    rib = .3
    for k in range(3):
        a = math.radians(90 + 120 * k)
        cyl(f'{name} rib {k}', rib, mouth + .5, depth - .5, 'join', x=round(x + (inner + rib) * math.cos(a), 4), y=round(y + (inner + rib) * math.sin(a), 4))
    primitive('cone', f'{name} lead-in', 'cut', radius=wide + .35, top_radius=wide, base=[x, y, mouth - .01], height=.36)

# C, the sliding lid. It is a plate with 45 degree edges, held down by the tray's walls leaning over it, so both halves
# print without supports. A lip at its end turns down over the tray's end wall, with a magnet each side of the seam.
# The lid's magnets go in while it prints, at two pauses, and are sealed in; the tray's drop into slots under the lid.
SLIDE = dict(name='Slide', W=41, BACK=24., END=-23.6, LIP=5.4, ROUND=6.5, TRIM=8, RING_Y=-8.8, INNER=14.2,
             NOTCHES=[(11.5, -8.8), (-11.5, -8.8)], MAGNET_X=14.5)
LEDGE, UNDER = 11.9, 12.                # what the lid slides on, and the lid's underside
SLIDE_TOP = UNDER + 2.4
FOOT, LIP_Z = 4.2, 4.4                  # the tray's foot runs under the lip
LEAN, SLACK = 1.6, .2                   # how far the walls lean over the lid, and the room at its edges
WALL = 1.7                              # the wall outside the lid, where it is thinnest
SKIN_M = .6                             # plastic on each side of the seam between the closing magnets
SLOT, TRAY_SLOT = (5.4, 3.35), (5.25, 3.1)  # slots for a 5 x 3 mm magnet on its edge
# In the tray, 0.35 mm of room was loose and 0.2 mm still rattled. Now a rib on each side of the slot grips the magnet's
# rim. The ribs stop just above its widest point, so it drops in freely and only the last millimetre has to be pushed.
GRIP = (.4, 4.9, 3.1)                   # the ribs' radius, the gap between them, and their height from the slot's bottom
LIP_MAGNET, TRAY_MAGNET = (5., 10.2), (5.2, 10.4)       # the slots in the lip and in the tray, from bottom to top, both closed
SLEEP_HOLE = (1.3, UNDER + .4, UNDER + 1.6)  # radius, and from the mouth, which two layers close, to the far end
PAUSES = [(round(SLIDE_TOP - SLEEP_HOLE[1], 3), 'Drop in the 2x1 magnet'), (round(SLIDE_TOP - LIP_MAGNET[0], 3), 'Drop in both 5x3 magnets, same way round')]
TRAY_PAUSES = [(TRAY_MAGNET[1], 'Push both 5x3 magnets right down, the way the lid pulls them')]

def slide_shapes(d):
    end = d['END'] - d['LIP']
    outline = square(d['W'], d['BACK'] - end, d['ROUND'], d['TRIM'], (0, (d['BACK'] + end) / 2))
    along = square(d['W'], d['BACK'] + 45, d['ROUND'], d['TRIM'], (0, (d['BACK'] - 45) / 2))   # its sides run on, to slide
    def chain(p, q):
        return smax(smax(outline(p, q) + WALL + 1.2, d['RING_Y'] + 6 - q), d['INNER'] - math.hypot(p, q - d['RING_Y']), 1.5)
    return outline, along, ring23(d['RING_Y']), chain

def slide_tray(d):
    outline, along, ring, chain = slide_shapes(d)
    end, y = d['END'], d['RING_Y']
    loft('Tray', outline, [(0, BEVEL), (BEVEL, 0), (SLIDE_TOP - 1, 0), (SLIDE_TOP, 1)], body_name='Necklace case C tray')
    box('Room for the lip', -30, end - 20, FOOT, 60, 20, 20)
    box('Finger notch under the lip', -9, end - 20, -1, 18, 20, 10)
    loft('Lid groove', along, [(LEDGE, WALL), (UNDER + .6, WALL), (UNDER + .6 + LEAN, WALL + LEAN), (SLIDE_TOP + .1, WALL + LEAN)], 'cut')
    slab('Chain pocket', chain, 0, FLOOR, LEDGE + 1)
    slab('Ring pocket', ring, 0, NEST, LEDGE + 1)
    cyl('Cell pocket', OUTER - .85, SPARE, NEST - SPARE + .1, y=y)
    cyl('Spare cell', SPARE_R, FLOOR, SPARE - FLOOR + .1, y=y)
    for i, (x, v) in enumerate(d['NOTCHES']): cyl(f'Finger notch {i}', 3, FLOOR + 1.2, LEDGE - FLOOR, x=x, y=v)
    for s in (1, -1): box(f'Magnet slot {s}', s * d['MAGNET_X'] - TRAY_SLOT[0] / 2, end + SKIN_M, TRAY_MAGNET[0], *TRAY_SLOT, TRAY_MAGNET[1] - TRAY_MAGNET[0])
    r, gap, high = GRIP
    for s in (1, -1):
        for t in (1, -1): cyl(f'Magnet rib {s} {t}', r, TRAY_MAGNET[0] - .1, high + .1, 'join', x=s * d['MAGNET_X'] + t * (gap / 2 + r), y=end + SKIN_M + TRAY_SLOT[1] / 2)

def slide_lid(d):
    outline, along, ring, chain = slide_shapes(d)
    end, edge = d['END'], WALL + SLACK
    # The underside's edge is bevelled, to ride over the chain.
    loft('Plate', along, [(UNDER, edge + .4), (UNDER + .4, edge), (UNDER + .6, edge), (UNDER + .6 + LEAN, edge + LEAN), (SLIDE_TOP, edge + LEAN)], body_name='Necklace case C lid')
    box('Plate end', -30, end - 30, 0, 60, 29, 30)
    loft('Lip', outline, [(LIP_Z, .4), (LIP_Z + .4, 0), (SLIDE_TOP - 1, 0), (SLIDE_TOP, 1)], body_name='Lip')
    box('Lip face', -30, end, 0, 60, 60, 30, participants=['Lip'])
    cmd('solid.combine', name='Plate and lip', target='Necklace case C lid', tools=['Lip'], operation='join')
    r, z0, z1 = SLEEP_HOLE
    cyl('Sleep magnet', r, z0, z1 - z0, x=HALL[0], y=d['RING_Y'] + HALL[1])
    for s in (1, -1): box(f'Magnet {s}', s * d['MAGNET_X'] - SLOT[0] / 2, end - SKIN_M - SLOT[1], LIP_MAGNET[0], *SLOT, LIP_MAGNET[1] - LIP_MAGNET[0])

def make(key, part):
    if key == 'C': d, parts = SLIDE, (slide_tray, slide_lid)
    else: d, parts = dict(DESIGNS[key], key=key), (tray, lid)
    pendant_case.OUT = OUT
    pendant_case.PARTS = {f'{key}-{part}': lambda: parts[part == 'lid'](d)}
    pendant_case.make(f'{key}-{part}')

def flipped(name, height=HEIGHT):
    """The lid turned over, its flat top on the bed, so that it prints without supports."""
    import struct
    data = (OUT / f'{name}.stl').read_bytes()
    count = struct.unpack_from('<I', data, 80)[0]
    out = bytearray(data[:84])
    for i in range(count):
        v = struct.unpack_from('<12f', data, 84 + 50 * i)          # normal and three corners: turn half round y
        out += struct.pack('<12f', *[c for k in range(4) for c in (-v[3 * k], v[3 * k + 1], -v[3 * k + 2] + (height if k else 0))])
        out += data[84 + 50 * i + 48: 84 + 50 * i + 50]
    (OUT / f'{name}-print.stl').write_bytes(bytes(out))

if __name__ == '__main__':
    OUT.mkdir(parents=True, exist_ok=True)
    keys = sys.argv[1:] or [*DESIGNS, 'C']
    import plate
    with ProcessPoolExecutor(4) as pool: list(pool.map(make, [k for k in keys for _ in 'tl'], ['tray', 'lid'] * len(keys)))
    for key in keys:
        flipped(f'{key}-lid', SLIDE_TOP if key == 'C' else DESIGNS[key].get('HEIGHT', HEIGHT))
        stem, what = ('earring-case-single', 'Single earring case') if key == 'E' else (f'necklace-case-{key}', f'Necklace case {key}')
        plate.lay_out([[f'{key}-tray']], OUT, ROOT / f'print/{stem}-tray.3mf', {f'{key}-tray': f'{what} tray'}, {'C': TRAY_PAUSES, 'E': SEALED_TRAY}.get(key, ()))
        if key == 'C': plate.lay_out([['C-tray'] * 2] * 2, OUT, ROOT / f'print/{stem}-tray-x4.3mf', pauses=TRAY_PAUSES)
        plate.lay_out([[f'{key}-lid-print']], OUT, ROOT / f'print/{stem}-lid.3mf', {f'{key}-lid-print': f'{what} lid'}, {'C': PAUSES, 'E': SEALED_LID}.get(key, ()))
    info = {k: dict(ring_y=d['RING_Y'], board_z=BOARD_Z, magnets=d['MAGNETS'], hall=HALL, sleep=SLEEP, lid_z=LID_Z, height=d.get('HEIGHT', HEIGHT),
                    top=TOP, floor=FLOOR, spare=SPARE, slot=d.get('SLOT'), wire=WIRE, channel=d.get('CHANNEL'), inner=d['INNER'], size=[d['W'], d['L']]) for k, d in DESIGNS.items()}
    # The middles of E's sealed magnets, each pushed down as it printed; `sleep` is the 2 x 1 mm one's lower face.
    info['E'].update(magnet_z=[TOP - SEAL - SEALED_ROOM + 1.5, LID_Z + SEAL + SEALED_ROOM - 1.5], sleep=CEILING + SEAL + SLEEP_ROOM[1] - 1,
                     pauses=[TOP - SEAL, LID_Z + SEAL])
    d = SLIDE
    end, x = d['END'], d['MAGNET_X']
    info['C'] = dict(ring_y=d['RING_Y'], board_z=BOARD_Z, hall=HALL, sleep=SLEEP_HOLE[2] - 1, lid_z=UNDER, height=SLIDE_TOP, top=LEDGE,
                     floor=FLOOR, spare=SPARE, inner=d['INNER'], size=[d['W'], d['BACK'] - end + d['LIP']], back=d['BACK'], end=end, lip=d['LIP'], magnets=[],
                     tray_magnets=[(s * x, end + SKIN_M + 1.5, TRAY_MAGNET[0] + 2.5) for s in (1, -1)],      # both pulled up to the seam
                     lid_magnets=[(s * x, end - SKIN_M - 1.5, LIP_MAGNET[1] - 2.5) for s in (1, -1)])
    (OUT / 'info.json').write_text(json.dumps(info, indent=1))
