"""The lines a G-code file prints, as paths in the part's own axes, for render.py to draw one strand per line.

    python3 gcode_lines.py <file.gcode> <part>     e.g. A-lid.gcode A-lid

Reads plain (not binary) G-code from PrusaSlicer, with its ;TYPE:, ;WIDTH: and ;HEIGHT: notes and arcs as G2/G3
with I and J. `part` is one of solidcraft/necklace_case.py's lids, printed upside down from <part>-print.stl: the
lines are moved and turned back into the lid's own axes, the way render.py places the lid. Writes
../solidcraft/generated/necklace-case/<part>-lines.bin: for each path, its point count, the height of its centre
line, the layer's height, then x, y and line width for each point, all little-endian (uint32, then float32), in mm.
"""
import json, math, re, struct, sys
from pathlib import Path

HERE = Path(__file__).resolve().parent
CASES = HERE.parent / 'solidcraft/generated/necklace-case'
SKIP = ('Skirt', 'Wipe', 'Custom')                    # not part of the object

def paths(gcode):
    x = y = z = 0.
    kind, width, height, relative = '', .45, .2, False
    out, path = [], None
    def end():
        nonlocal path
        if path and len(path[3]) > 1: out.append(path)
        path = None
    for raw in gcode.read_text().splitlines():
        if raw.startswith(';TYPE:'): end(); kind = raw[6:]; continue
        if raw.startswith(';WIDTH:'): end(); width = float(raw[7:]); continue
        if raw.startswith(';HEIGHT:'): end(); height = float(raw[8:]); continue
        line = raw.split(';')[0].strip()
        if not line: continue
        if line.startswith('M83'): relative = True
        if line.startswith('M82'): relative = False
        if not re.match(r'G[0-3](\s|$)', line): continue
        w = {k: float(v) for k, v in re.findall(r'([XYZEIJF])(-?[\d.]+)', line)}
        nx, ny, nz = w.get('X', x), w.get('Y', y), w.get('Z', z)
        printing = w.get('E', 0) > 0 and relative and not kind.startswith(SKIP) and nz == z and (nx, ny) != (x, y)
        if not printing:
            end()
            x, y, z = nx, ny, nz
            continue
        if path is None or path[0] != z: end(); path = [z, height, kind, [(x, y, width)]]
        if line.startswith(('G2', 'G3')):                     # an arc about (x + I, y + J)
            cx, cy = x + w.get('I', 0), y + w.get('J', 0)
            a0, a1, r = math.atan2(y - cy, x - cx), math.atan2(ny - cy, nx - cx), math.hypot(x - cx, y - cy)
            sweep = a1 - a0
            if line.startswith('G2') and sweep >= 0: sweep -= math.tau
            if line.startswith('G3') and sweep <= 0: sweep += math.tau
            steps = max(2, int(abs(sweep) * r / .3), int(abs(sweep) / math.radians(10)))
            for k in range(1, steps):
                a = a0 + sweep * k / steps
                path[3].append((cx + r * math.cos(a), cy + r * math.sin(a), width))
        path[3].append((nx, ny, width))
        x, y = nx, ny
    end()
    return out

def stl_box(path):
    data = path.read_bytes()
    count = struct.unpack_from('<I', data, 80)[0]
    lo, hi = [1e9] * 3, [-1e9] * 3
    for i in range(count):
        v = struct.unpack_from('<12f', data, 84 + 50 * i)
        for k in range(1, 4):
            for j in range(3):
                lo[j], hi[j] = min(lo[j], v[3 * k + j]), max(hi[j], v[3 * k + j])
    return lo, hi

if __name__ == '__main__':
    gcode, part = Path(sys.argv[1]), sys.argv[2]
    found = paths(gcode)
    lo, hi = stl_box(CASES / f'{part}-print.stl')
    xs, ys = [p[0] for f in found for p in f[3]], [p[1] for f in found for p in f[3]]
    # The outer lines run half a width inside the outline on every side, so the middles of the two boxes agree.
    ox, oy = (min(xs) + max(xs)) / 2 - (lo[0] + hi[0]) / 2, (min(ys) + max(ys)) / 2 - (lo[1] + hi[1]) / 2
    height = json.loads((CASES / 'info.json').read_text())[part.split('-')[0]]['height']
    out = bytearray()
    for z, h, kind, pts in found:
        out += struct.pack('<I2f', len(pts), height - (z - h / 2), h)      # turned back over: the lid's top was on the bed
        for x, y, w in pts: out += struct.pack('<3f', -(x - ox), y - oy, w)
    (CASES / f'{part}-lines.bin').write_bytes(bytes(out))
    print(len(found), 'paths', sum(len(f[3]) for f in found), 'points', 'offset', round(ox, 3), round(oy, 3),
          'layers', len({f[0] for f in found}), 'kinds', sorted({f[2] for f in found}))
