#!/usr/bin/env python3
"""HALO-90 in a thin Raleway: thin.py Raleway-500.ttf Raleway-600.ttf out.svg

Only the middle and heavy weights were at hand. Raleway's weights share their points, so the line from 600 to 500 is carried on
to where the stem of the L is 24 units wide, about that of Raleway Thin.
"""
import sys
from fontTools.ttLib import TTFont
from fontTools.pens.svgPathPen import SVGPathPen
from fontTools.pens.transformPen import TransformPen
a, b = TTFont(sys.argv[1]), TTFont(sys.argv[2])
stem = lambda f: max(x for x, y in f['glyf']['L'].coordinates if y == 710) - min(x for x, y in f['glyf']['L'].coordinates if y == 710)
k = (stem(a) - 24) / (stem(b) - stem(a)); names = ['H', 'A', 'L', 'O', 'hyphen', 'nine.lf', 'zero.lf']; glyphs = a.getGlyphSet(); x, paths = 0, []
for n in names:
    ga, gb = a['glyf'][n], b['glyf'][n]
    for i in range(len(ga.coordinates)): ga.coordinates[i] = tuple(round(p + (p - q) * k) for p, q in zip(ga.coordinates[i], gb.coordinates[i]))
    if n == 'A':                                            # the two legs meet: no crossing at the tip
        ga.coordinates[0], ga.coordinates[1] = (331, 710), (355, 710)
    wide = a['hmtx'][n][0] + (a['hmtx'][n][0] - b['hmtx'][n][0]) * k; pen = SVGPathPen(glyphs); ga.draw(TransformPen(pen, (1, 0, 0, -1, x, 760)), a['glyf']); paths.append(pen.getCommands()); x += wide + 150
open(sys.argv[3], 'w').write(f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 {x - 150:.0f} 800"><path fill="#fff" d="{" ".join(paths)}"/></svg>\n')
print('stems', stem(b), stem(a), 'to 24, step', round(k, 2))
