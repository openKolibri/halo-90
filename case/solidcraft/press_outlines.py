"""Outlines for press_tool.py, measured from the board and ring 23. Run with FreeCAD's Python:

    /Applications/FreeCAD.app/Contents/Resources/bin/python press_outlines.py

It writes generated/press/outlines.json: points in mm, board centre at the origin, seen from the front.
  parts   the tall parts on the board's front, as one hull, 0.4 mm larger all round
  holder  the battery holder on the back, 0.3 mm larger
  ring    ring 23 seen from the front, 0.2 mm larger
"""
import json, math, sys
from pathlib import Path
sys.path.append('/Applications/FreeCAD.app/Contents/Resources/lib')
import FreeCAD, Part
from FreeCAD import Vector as V

HERE = Path(__file__).resolve().parent
GEN = HERE / 'generated'

def read(path):
    s = Part.Shape(); s.read(str(path)); return s

def hull(points):
    pts = sorted(set((round(x, 4), round(y, 4)) for x, y in points))
    cross = lambda o, a, b: (a[0] - o[0]) * (b[1] - o[1]) - (a[1] - o[1]) * (b[0] - o[0])
    lower, upper = [], []
    for p in pts:
        while len(lower) >= 2 and cross(lower[-2], lower[-1], p) <= 0: lower.pop()
        lower.append(p)
    for p in reversed(pts):
        while len(upper) >= 2 and cross(upper[-2], upper[-1], p) <= 0: upper.pop()
        upper.append(p)
    return lower[:-1] + upper[:-1]

def grown(points, by, step=.4):
    """The hull grown by `by`, as points about `step` apart."""
    face = Part.Face(Part.makePolygon([V(x, y, 0) for x, y in points + points[:1]]))
    wire = face.makeOffset2D(by, join=0).OuterWire
    out = [(round(p.x, 4), round(p.y, 4)) for p in wire.discretize(Distance=step)]
    return [list(p) for i, p in enumerate(out) if i == 0 or math.dist(p, out[i - 1]) > 1e-3][:-1]

board = read(GEN / 'board.step')
board.translate(V(0, 0, .045))
tall = [s for s in board.Solids if s.BoundBox.ZMin > .7 and s.BoundBox.ZMax > .86 and s.Volume > .0005
        and math.hypot(s.BoundBox.Center.x, s.BoundBox.Center.y) < 9]
holder = board.Solids[794]
ring = read(GEN / 'attachment/23.step')
xy = lambda shapes: [(p.x, p.y) for s in shapes for e in s.Edges for p in e.discretize(Distance=.25)]   # along curves too
out = dict(parts=grown(hull(xy(tall)), .4), holder=grown(hull(xy([holder])), .3), ring=grown(hull(xy([ring])), .2),
           parts_top=round(max(s.BoundBox.ZMax for s in tall), 3), leds=[9.59, 11.63, 1.24])
(GEN / 'press').mkdir(exist_ok=True)
(GEN / 'press/outlines.json').write_text(json.dumps(out))
print({k: (len(v) if isinstance(v, list) and v and isinstance(v[0], list) else v) for k, v in out.items()})
