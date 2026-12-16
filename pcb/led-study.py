"""Work out how many 0201 LEDs fit on the board, and draw the options. A study, not a design: nothing is routed.

    /Applications/KiCad/KiCad.app/Contents/Frameworks/Python.framework/Versions/Current/bin/python3 pcb/led-study.py

Each option is the real board with its LEDs, their tracks and their vias taken off and 0201 LEDs put on.
KiCad then checks the pads against everything that is left. Writes the drawings and led-study.csv to docs/concepts/,
and the boards for Blender to case/solidcraft/generated/.
"""
import csv, json, math, subprocess, sys
from pathlib import Path
import pcbnew

ROOT = Path(__file__).resolve().parent.parent
OUT, WORK = ROOT / 'docs/concepts', ROOT / 'case/solidcraft/generated/led-study'
KICAD = '/Applications/KiCad/KiCad.app/Contents/MacOS/kicad-cli'
MM = 1e6
EDGE = 12.0                                         # board radius
# XL-0201SURC, LCSC C3646923: body and land from JLC's own footprint, LED-SMD_L0.65-W0.35-P0.41
LONG, WIDE, PADL, PADW, PADP = .65, .35, .17, .28, .4085
SPACE = .15                                         # JLC's recommended gap between 0201 parts
TRACK = .127                                        # track and gap used on the board now
SLOT = 1 / (87 * 90)                                # seconds each LED gets now: 90 LEDs, 87 sweeps a second
# name: (title, lines, rings of (count, radius, turn in pitches))
OPTIONS = {
    '132': ('132 in one ring', 12, [(132, 11.2, 0)]),
    '156': ('156 in two rings', 13, [(78, 11.2, 0), (78, 10.2, .5)]),
    '240': ('240 in two rings', 16, [(120, 11.2, 0), (120, 10.35, .5)]),
    'ceiling': ('582, the space limit', 25, [(n, r, 0) for n, r in [(137, 11.25), (127, 10.44), (116, 9.63), (106, 8.82), (96, 8.01)]]),
}

def places(rings):
    """Centre and outward direction of each LED, in mm and degrees, with the first one at the bottom."""
    out = []
    for n, r, turn in rings:
        for i in range(n):
            a = -90 + (i + turn) * 360 / n
            out.append((r * math.cos(math.radians(a)), r * math.sin(math.radians(a)), a))
    return out

def corners(x, y, a, long=LONG, wide=WIDE, shift=0):
    c, s = math.cos(math.radians(a)), math.sin(math.radians(a))
    return [(x + (u + shift) * c - v * s, y + (u + shift) * s + v * c)
            for u, v in [(-long / 2, -wide / 2), (long / 2, -wide / 2), (long / 2, wide / 2), (-long / 2, wide / 2)]]

def gap(p, q):
    """Distance between two convex outlines that do not overlap, or 0."""
    def side(a, b):
        return any(all((y1 - y0) * (x - x0) - (x1 - x0) * (y - y0) > 1e-9 for x, y in b) for (x0, y0), (x1, y1) in zip(a, a[1:] + a[:1]))
    if not (side(p, q) or side(q, p)): return 0
    def near(a, b):
        best = 9
        for x, y in a:
            for (x0, y0), (x1, y1) in zip(b, b[1:] + b[:1]):
                t = max(0, min(1, ((x - x0) * (x1 - x0) + (y - y0) * (y1 - y0)) / ((x1 - x0) ** 2 + (y1 - y0) ** 2)))
                best = min(best, math.hypot(x - x0 - t * (x1 - x0), y - y0 - t * (y1 - y0)))
        return best
    return min(near(p, q), near(q, p))

def concept(name, leds):
    """Write the board with these LEDs to the work folder; return what KiCad's rule check says about them."""
    board = pcbnew.LoadBoard(str(ROOT / 'pcb/halo-90.kicad_pcb'))
    old = [f for f in board.GetFootprints() if f.GetReference().startswith('D')]
    cx = sum(f.GetPosition().x for f in old) / len(old)
    cy = sum(f.GetPosition().y for f in old) / len(old)
    at = lambda x, y: pcbnew.VECTOR2I(round(cx + x * MM), round(cy - y * MM))
    for f in old: board.Delete(f)
    for t in list(board.GetTracks()):
        if t.GetNetname().lstrip('/').startswith('CPX'): board.Delete(t)
    for i, (x, y, a) in enumerate(leds, 1):
        f = pcbnew.FOOTPRINT(board)
        f.SetReference(f'D{i}'); f.SetValue('XL-0201SURC'); f.SetAttributes(pcbnew.FP_SMD)
        f.Reference().SetVisible(False); f.Value().SetVisible(False)
        f.SetPosition(at(x, y))
        for number, s in [('1', -1), ('2', 1)]:
            p = pcbnew.PAD(f)
            p.SetNumber(number); p.SetAttribute(pcbnew.PAD_ATTRIB_SMD); p.SetShape(pcbnew.PAD_SHAPE_RECT)
            p.SetLayerSet(pcbnew.PAD.SMDMask()); p.SetSize(pcbnew.VECTOR2I(round(PADL * MM), round(PADW * MM)))
            p.SetPosition(at(x + s * PADP / 2 * math.cos(math.radians(a)), y + s * PADP / 2 * math.sin(math.radians(a))))
            p.SetOrientationDegrees(a)
            p.SetLocalSolderMaskMargin(round(.03 * MM))
            f.Add(p)
        board.Add(f)
    pcbnew.ZONE_FILLER(board).Fill(board.Zones())
    path = WORK / f'board-{name}.kicad_pcb'
    pcbnew.SaveBoard(str(path), board)
    path.write_text(path.read_text().replace('${KIPRJMOD}', str(ROOT / 'pcb')))     # so that the part models are found
    path.with_suffix('.kicad_pro').write_text((ROOT / 'pcb/halo-90.kicad_pro').read_text())
    report = WORK / f'drc-{name}.json'
    subprocess.run([KICAD, 'pcb', 'drc', '--format', 'json', '--severity-all', '-o', str(report), str(path)], check=True, capture_output=True)
    kinds = {}
    for v in json.loads(report.read_text())['violations']:
        if any(' of D' in i['description'] or 'Footprint D' in i['description'] for i in v['items']): kinds[v['type']] = kinds.get(v['type'], 0) + 1
    detail = ['--include-tracks', '--include-pads', '--include-zones', '--include-silkscreen', '--include-soldermask', '--subst-models', '--cut-vias-in-body']
    subprocess.run([KICAD, 'pcb', 'export', 'glb', str(path), '-f', '-o', str(WORK / f'board-{name}.glb'), *detail], check=True, capture_output=True)
    return kinds

def front_parts():
    """What else is on the front, as (reference, outline): pads and fabrication outline."""
    board = pcbnew.LoadBoard(str(ROOT / 'pcb/halo-90.kicad_pcb'))
    old = [f for f in board.GetFootprints() if f.GetReference().startswith('D')]
    cx = sum(f.GetPosition().x for f in old) / len(old)
    cy = sum(f.GetPosition().y for f in old) / len(old)
    out = []
    for f in board.GetFootprints():
        if f.IsFlipped() or f.GetReference().startswith('D'): continue
        boxes = [p.GetBoundingBox() for p in f.Pads()]
        x0, x1 = min(b.GetLeft() for b in boxes), max(b.GetRight() for b in boxes)
        y0, y1 = min(b.GetTop() for b in boxes), max(b.GetBottom() for b in boxes)
        corner = [((x - cx) / MM, (cy - y) / MM) for x, y in [(x0, y1), (x1, y1), (x1, y0), (x0, y0)]]
        out.append((f.GetReference(), corner))
    return out

# ---------------------------------------------------------------- drawings

INK, SOFT, RED, PAPER, PART, GOLD = '#1c2024', '#5d666f', '#d22f27', '#ffffff', '#e4e7ea', '#c99a2e'
FONT = 'font-family="Helvetica, Arial, sans-serif"'

class Sheet:
    def __init__(self, w, h): self.w, self.h, self.parts = w, h, [f'<rect width="{w}" height="{h}" fill="{PAPER}"/>']
    def add(self, s): self.parts.append(s)
    def text(self, x, y, s, size=20, colour=INK, anchor='start', bold=False):
        weight = ' font-weight="600"' if bold else ''
        s = str(s).replace('&', '&amp;').replace('<', '&lt;')
        self.add(f'<text x="{x:.1f}" y="{y:.1f}" {FONT} font-size="{size}" fill="{colour}" text-anchor="{anchor}"{weight}>{s}</text>')
    def line(self, a, b, colour=INK, w=1.5, extra=''):
        self.add(f'<line x1="{a[0]:.2f}" y1="{a[1]:.2f}" x2="{b[0]:.2f}" y2="{b[1]:.2f}" stroke="{colour}" stroke-width="{w}" {extra}/>')
    def poly(self, pts, fill, stroke='none', w=1):
        self.add(f'<polygon points="{" ".join(f"{x:.2f},{y:.2f}" for x, y in pts)}" fill="{fill}" stroke="{stroke}" stroke-width="{w}"/>')
    def arrow(self, a, b, label, off=(0, -8), size=20, anchor='middle'):
        """A dimension line with a head at each end."""
        self.line(a, b, INK, 1.6)
        L = math.hypot(b[0] - a[0], b[1] - a[1]); u = ((b[0] - a[0]) / L, (b[1] - a[1]) / L)
        for p, s in [(a, 1), (b, -1)]:
            q = (p[0] + s * u[0] * 11, p[1] + s * u[1] * 11)
            self.poly([p, (q[0] - u[1] * 4, q[1] + u[0] * 4), (q[0] + u[1] * 4, q[1] - u[0] * 4)], INK)
        self.text((a[0] + b[0]) / 2 + off[0], (a[1] + b[1]) / 2 + off[1], label, size, anchor=anchor)
    def save(self, name):
        path = OUT / f'{name}.svg'
        path.write_text(f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 {self.w} {self.h}" width="{self.w}" height="{self.h}">\n' + '\n'.join(self.parts) + '\n</svg>\n')
        subprocess.run(['rsvg-convert', '-o', str(path.with_suffix('.png')), str(path)], check=True)

def draw_board(sheet, cx, cy, k, leds, size, parts):
    P = lambda x, y: (cx + x * k, cy - y * k)
    sheet.add(f'<circle cx="{cx}" cy="{cy}" r="{EDGE * k}" fill="#f6f7f8" stroke="{INK}" stroke-width="2"/>')
    for ref, outline in parts: sheet.poly([P(*p) for p in outline], PART, '#aab2b9', 1)
    for x, y, a in leds: sheet.poly([P(*p) for p in corners(x, y, a, *size)], RED)

def overview(rows, parts):
    s = Sheet(2000, 1500)
    s.text(60, 70, 'How many 0201 LEDs fit on the 24 mm board', 38, bold=True)
    s.text(60, 108, 'Front view, to scale. Red: LED bodies. Grey: the parts already on the front. Concept only: nothing here is routed.', 21, SOFT)
    now = places([(90, 11.0, 0)])
    panels = [('now', 'Now: 90 × 0402', now, (1.0, .5))] + [(k, OPTIONS[k][0], places(OPTIONS[k][2]), (LONG, WIDE)) for k in ['132', '156', '240', 'ceiling']]
    spots = [(350, 400), (1000, 400), (1650, 400), (675, 1050), (1325, 1050)]
    for (key, title, leds, size), (cx, cy) in zip(panels, spots):
        draw_board(s, cx, cy, 19.5, leds, size, parts)
        row = rows[key]
        s.text(cx, cy + 270, title, 26, anchor='middle', bold=True)
        s.text(cx, cy + 300, f'gap {row["gap_mm"]:.2f} mm, {row["lines"]} pins, {row["share_of_light"]}% of the light per LED', 20, SOFT, 'middle')
    s.save('leds-0201-options')

def detail(name, title, rings, rows):
    """The bottom of the board, enlarged, with the sizes that decide the layout."""
    k = 330.
    s = Sheet(2000, 1150)
    s.text(60, 66, title, 34, bold=True)
    s.text(60, 102, 'Bottom of the board, front view. Red outline: LED body, 0.65 × 0.35 mm. Gold: JLC land, two pads 0.17 × 0.28 mm. Sizes in mm.', 21, SOFT)
    cx, top = 900, 11.9
    P = lambda x, y: (cx + x * k, 900 + (-y - top) * k)
    s.add('<clipPath id="c"><rect x="60" y="135" width="1640" height="900"/></clipPath><g clip-path="url(#c)">')
    c = P(0, 0)
    s.add(f'<circle cx="{c[0]}" cy="{c[1]}" r="{EDGE * k}" fill="#f1f3f4" stroke="{INK}" stroke-width="3"/>')
    for x, y, a in places(rings):
        if abs(x) > 3.2 or y > 0: continue
        for shift in (-PADP / 2, PADP / 2): s.poly([P(*p) for p in corners(x, y, a, PADL, PADW, shift)], GOLD)
        s.poly([P(*p) for p in corners(x, y, a)], 'rgba(210,47,39,.12)', RED, 3)
    s.add('</g>')
    n, r, turn = rings[0]
    inner = r - LONG / 2
    step = 2 * math.pi / n
    a0, a1 = -math.pi / 2, -math.pi / 2 + step
    # pitch along the ring centre line, drawn below the edge
    p0, p1 = P(r * math.cos(a0), r * math.sin(a0)), P(r * math.cos(a1), r * math.sin(a1))
    y = 985
    for p in (p0, p1): s.line(p, (p[0], y + 12), SOFT, 1.2, 'stroke-dasharray="6 5"')
    s.arrow((p0[0], y), (p1[0], y), f'{2 * r * math.sin(step / 2):.2f} pitch', ((p1[0] - p0[0]) / 2 + 12, 7), 22, 'start')
    # radii, on the right
    marks = [(EDGE, f'board edge R{EDGE:g}')]
    for _, rr, _ in rings: marks += [(rr + LONG / 2, f'LED outer end R{rr + LONG / 2:.2f}'), (rr, f'LED centres R{rr:g}'), (rr - LONG / 2, f'LED inner end R{rr - LONG / 2:.2f}')]
    for rr, label in marks:
        x = 2.43
        q = P(x, -math.sqrt(rr * rr - x * x))
        s.line(q, (1735, q[1]), SOFT, 1.2)
        s.text(1745, q[1] + 7, label, 19)
    row = rows[name]
    notes = [f'{row["leds"]} LEDs', f'gap between bodies {row["gap_mm"]:.2f} (JLC recommends 0.15)', f'gap between lands {row["land_gap_mm"]:.2f}', f'{row["lines"]} pins']
    s.text(60, 1110, '   ·   '.join(notes), 23, bold=True)
    s.save(f'leds-0201-{name}')

if __name__ == '__main__':
    OUT.mkdir(exist_ok=True); WORK.mkdir(parents=True, exist_ok=True)
    parts = front_parts()
    reach = max(math.hypot(*p) for _, o in parts for p in o)
    rows = {'now': dict(option='now', leds=90, lines=10, rings=1, gap_mm=None, land_gap_mm=None)}
    now = [corners(x, y, a, 1.0, .5) for x, y, a in places([(90, 11.0, 0)])]
    rows['now']['gap_mm'] = min(gap(now[0], q) for q in now[1:])
    lands = [corners(x, y, a, 1.1, .55) for x, y, a in places([(90, 11.0, 0)])]
    # The 0402 land is two pads 0.3 long and 0.55 wide; its inner corners come closest.
    rows['now']['land_gap_mm'] = min(gap(lands[0], q) for q in lands[1:])
    for name, (title, lines, rings) in OPTIONS.items():
        leds = places(rings)
        bodies = [corners(*l) for l in leds]
        pads = [corners(*l, PADP + PADL, PADW) for l in leds]
        close = [(i, j) for i in range(len(leds)) for j in range(i) if math.dist(leds[i][:2], leds[j][:2]) < 1.3]
        body_gap, land_gap = min(gap(bodies[i], bodies[j]) for i, j in close), min(gap(pads[i], pads[j]) for i, j in close)
        part_gap = min(gap(b, o) for b in bodies for _, o in parts)
        edge = EDGE - max(math.hypot(*p) for b in bodies for p in b)
        count = len(leds)
        if body_gap < SPACE - 5e-4: sys.exit(f'{name}: LEDs only {body_gap:.3f} mm apart')
        if lines * (lines - 1) < count: sys.exit(f'{name}: {lines} lines cannot drive {count} LEDs')
        drc = concept(name, leds)
        rows[name] = dict(option=name, leds=count, lines=lines, rings=len(rings), gap_mm=body_gap, land_gap_mm=land_gap, to_parts_mm=part_gap, to_edge_mm=edge, drc=' '.join(f'{k}:{v}' for k, v in sorted(drc.items())) or 'clear')
        (WORK / f'leds-{name}.json').write_text(json.dumps(leds))
    for r in rows.values():
        r['share_of_light'] = round(100 * 90 / r['leds'])
        r['sweeps_per_s'] = round(1 / (SLOT * r['leds']))
        r['slot_us_for_87_sweeps'] = round(1e6 / (87 * r['leds']))
    keys = ['option', 'leds', 'rings', 'lines', 'gap_mm', 'land_gap_mm', 'to_parts_mm', 'to_edge_mm', 'share_of_light', 'sweeps_per_s', 'slot_us_for_87_sweeps', 'drc']
    with (OUT / 'led-study.csv').open('w') as f:
        w = csv.DictWriter(f, keys, lineterminator='\n'); w.writeheader()
        for r in rows.values(): w.writerow({k: (f'{r[k]:.3f}' if isinstance(r.get(k), float) else r.get(k, '')) for k in keys}); print({k: (round(v, 3) if isinstance(v, float) else v) for k, v in r.items()})
    print(f'other front parts reach R{reach:.2f}')
    for r, label in [(11.2, 'one ring at R11.2')]:
        n = 100
        while min(gap(corners(*places([(n + 1, r, 0)])[0]), corners(*places([(n + 1, r, 0)])[1])), 9) >= SPACE: n += 1
        print(label, 'holds', n)
    overview(rows, parts)
    detail('132', 'Option A: 132 LEDs in one ring', OPTIONS['132'][2], rows)
    detail('156', 'Option B: 156 LEDs in two staggered rings', OPTIONS['156'][2], rows)
