#!/usr/bin/env python3
"""Order files for JLCPCB assembly, checked against JLC's own footprints.

  python3 jlc.py            check only
  python3 jlc.py fab/       check, then write fab/bom-jlc.csv and fab/placement-jlc.csv

JLC places a part by the origin and zero angle of the footprint in its own library, which can
differ from KiCad's (the hall sensor is turned by 180 degrees). So the position and angle written
here are not KiCad's: they are the ones that put JLC's pads on our pads. jlc-footprints.json holds
JLC's pad positions. A part that does not fit, or is not in that file, stops the script.
"""
import csv, json, math, re, sys
from pathlib import Path

HERE = Path(__file__).parent
TOLERANCE = 0.16          # mm between pad centres; pad shapes differ a little between libraries
UNFITTED = {'J1', 'TP1', 'TP2'}
HALF, NOTCH = 11.25, 5.889  # battery holder on the board: side pads at +-x, finger notch at +y (towards the eye)


def parts():
    board = (HERE / 'halo-90.kicad_pcb').read_text(encoding='utf-8')
    for m in re.finditer(r'\n\t\(footprint "([^"]+)".*?\n\t\)', board, re.S):
        b = m[0]
        prop = lambda n: (re.search(r'\(property "%s" "([^"]*)"' % re.escape(n), b) or ['', ''])[1]
        x, y, a = ([float(v) for v in re.search(r'\n\t\t\(at ([^)]+)\)', b)[1].split()] + [0])[:3]
        c, s = math.cos(math.radians(a)), math.sin(math.radians(a))
        pads = {}
        for p in re.finditer(r'\(pad "([^"]+)" \S+ \S+\s*\(at ([-\d.]+) ([-\d.]+)', b):
            px, py = float(p[2]), float(p[3])
            pads.setdefault(p[1], []).append((x + px * c + py * s, -(y - px * s + py * c)))
        yield dict(ref=prop('Reference'), value=prop('Value'), lcsc=prop('LCSC Part #'), mpn=prop('MPN'),
                   package=m[1].split(':')[1], back='(layer "B.Cu")' in b[:200], x=x, y=-y, angle=a, pads=pads)


def fit(jlc, ours):
    """Angle and position that best lay JLC's pads on ours, and the largest distance left."""
    keys = sorted(jlc)
    mean = lambda d: [sum(d[k][i] for k in keys) / len(keys) for i in (0, 1)]
    (jx, jy), (ox, oy) = mean(jlc), mean(ours)
    dot = cross = 0
    for k in keys:
        u, v = (jlc[k][0] - jx, jlc[k][1] - jy), (ours[k][0] - ox, ours[k][1] - oy)
        dot += u[0] * v[0] + u[1] * v[1]
        cross += u[0] * v[1] - u[1] * v[0]
    a = math.atan2(cross, dot)
    c, s = math.cos(a), math.sin(a)
    x, y = ox - (jx * c - jy * s), oy - (jx * s + jy * c)
    miss = max(math.hypot(x + jlc[k][0] * c - jlc[k][1] * s - ours[k][0],
                          y + jlc[k][0] * s + jlc[k][1] * c - ours[k][1]) for k in keys)
    return math.degrees(a), x, y, miss


def main():
    library = json.loads((HERE / 'jlc-footprints.json').read_text())
    rows, bad, groups = [], [], {}
    for p in sorted(parts(), key=lambda p: (p['ref'].rstrip('0123456789'), int(re.sub(r'\D', '', p['ref'])))):
        if p['ref'] in UNFITTED:
            continue
        entry = library.get(p['lcsc'])
        if not entry:
            bad.append(f"{p['ref']}: no JLC footprint for part '{p['lcsc']}'")
            continue
        if p['mpn'] != entry['mpn']:
            bad.append(f"{p['ref']}: MPN is {p['mpn']}, JLC sells {p['lcsc']} as {entry['mpn']}")
        x, y, angle = p['x'], p['y'], p['angle']
        if entry['pads']:
            if p['ref'] == 'BT1':
                # On the back JLC mirrors left to right, so work in the view from behind. Both side
                # pads are +, so they may land either way round: the finger notch decides.
                jlc = dict(entry['pads'])
                jlc['notch'] = [0, math.copysign(NOTCH, jlc['notch'][1])]
                ours = min(({'+L': (-k, 0), '+R': (k, 0), 'notch': (0, NOTCH)} for k in (HALF, -HALF)),
                           key=lambda o: fit(jlc, o)[3])
            else:
                jlc = entry['pads']
                ours = {k: [sum(v[i] for v in p['pads'].get(k, [(99, 99)])) / len(p['pads'].get(k, [0]))
                            for i in (0, 1)] for k in jlc}
            turn, x, y, miss = fit(jlc, ours)
            off = turn - angle
            if miss > (.25 if p['ref'] == 'BT1' else TOLERANCE):
                bad.append(f"{p['ref']}: pads are up to {miss:.2f} mm from JLC's")
            groups.setdefault((p['package'], round(off) % 360), []).append((p['ref'], miss))
            angle = turn
        rows.append([p['ref'], f'{x:.4f}mm', f'{y:.4f}mm', 'Bottom' if p['back'] else 'Top', f'{angle % 360:.2f}'.rstrip('0').rstrip('.'), p])
    for (package, off), refs in groups.items():
        print(f"{package:12} {len(refs):3} x  JLC angle = KiCad {off:+4d}  worst pad offset {max(m for _, m in refs):.3f} mm")
    print(f'{len(rows)} parts placed')
    if bad:
        sys.exit('\n'.join(bad))
    if len(sys.argv) > 1:
        out = Path(sys.argv[1])
        out.mkdir(exist_ok=True)
        with open(out / 'placement-jlc.csv', 'w', newline='') as f:
            w = csv.writer(f)
            w.writerow(['Designator', 'Mid X', 'Mid Y', 'Layer', 'Rotation'])
            w.writerows(r[:5] for r in rows)
        lines = {}
        for r in rows:
            p = r[5]
            lines.setdefault((p['lcsc'], p['mpn'], p['package']), []).append(p['ref'])
        with open(out / 'bom-jlc.csv', 'w', newline='') as f:
            w = csv.writer(f)
            w.writerow(['Comment', 'Designator', 'Footprint', 'JLCPCB Part #'])
            w.writerows([mpn, ','.join(refs), package, lcsc] for (lcsc, mpn, package), refs in lines.items())


main()
