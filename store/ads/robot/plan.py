#!/usr/bin/env python3
"""Work out every stroke of the robot's portrait: plan.py sitter.png work/strokes.pickle [scale]

As ../reel/oils.py does for the first sitter, on the same cotton and with the same brushes. The brush follows the shine of the
metal; the drawing and the last strokes are set by hand, in the sitter's pixels.
"""
import sys, json, time
from pathlib import Path
from collections import Counter
HERE = Path(__file__).resolve().parent; sys.path[:0] = [str(HERE.parent / 'reel'), str(HERE.parent)]
ARGV, sys.argv = sys.argv, sys.argv[:1]
import numpy as np
from PIL import Image
from scipy.ndimage import gaussian_filter as blur, maximum_filter as widest
import oils, paint as P
X0, Y0, X1, Y1 = P.X0, P.Y0, P.X1, P.Y1
at = lambda *points: [(X0 + 2 * x, Y0 + 2 * y) for x, y in points]                          # read off a print at half size
arc = lambda x, y, r, a, b: at(*[(x + r * np.cos(np.radians(w)), y + r * np.sin(np.radians(w))) for w in np.linspace(a, b, 6)])
oils.DRAWN = [at((120, 335), (135, 250), (195, 178), (290, 140), (385, 136)), at((385, 136), (485, 162), (562, 225), (598, 315), (585, 420), (562, 490)), at((78, 370), (135, 345), (230, 382)), at((230, 382), (310, 350), (400, 372)),
 at((95, 408), (135, 402), (172, 440)), at((172, 445), (166, 496), (112, 490), (94, 430)), at((224, 470), (252, 422), (322, 405), (356, 426)), at((356, 430), (338, 482), (272, 506), (224, 488)), arc(145, 453, 28, 0, 330), arc(300, 457, 30, 20, 350),
 at((180, 500), (165, 545), (172, 580)), at((200, 500), (232, 530), (238, 575)), at((146, 612), (230, 606), (320, 625)), at((146, 688), (230, 692), (320, 684)), at((146, 652), (230, 652), (318, 656)), at((84, 480), (100, 530), (150, 560)), at((250, 520), (330, 552), (430, 540)),
 at((122, 690), (128, 750), (200, 776), (310, 758)), at((310, 758), (420, 712), (482, 655), (500, 575)), arc(520, 540, 52, 150, 400), at((466, 608), (488, 641), (545, 610), (584, 560)), at((466, 602), (505, 545), (560, 520)),
 at((322, 750), (332, 835)), at((468, 700), (490, 800)), at((575, 585), (612, 680), (602, 805)), at((272, 880), (292, 840), (400, 806)), at((400, 806), (560, 804), (632, 842)), at((275, 930), (120, 980), (15, 1085))]

def guide(sitter, mask):
    """Where the robot is, which way its surface runs, and how fine each place has to be painted."""
    y = sitter @ np.array([.3, .59, .11]); s = blur(y, 5); gy, gx = np.gradient(s); wide = 13
    xx, yy, xy = blur(gx * gx, wide), blur(gy * gy, wide), blur(gx * gy, wide); two = np.stack([yy - xx, -2 * xy], -1) / (np.hypot(xx - yy, 2 * xy)[:, :, None] + 1e-9)        # along the edges, twice the angle
    sure = np.clip((xx + yy) / 2e-5, 0, 1)[:, :, None] * mask[:, :, None]
    flow = P.field(); n, m = flow.shape[:2]; two, sure = two[::8, ::8][:n, :m], sure[::8, ::8][:n, :m]; flow = flow * (1 - sure) + two * sure
    head = mask > .5; f = blur(y, 2.); gy, gx = np.gradient(f); busy = blur(widest(np.hypot(gx, gy), 9), 7)
    fine = np.where(head, np.interp(busy, (.005, .012, .024, .044, .070), (62, 40, 25, 15, 10)), P.REST).astype('f4')
    v, u = np.mgrid[Y0:Y1, X0:X1]
    for (cx, cy), (rx, ry), size in ((at((145, 453))[0], (62, 62), 10), (at((300, 457))[0], (66, 62), 10), (at((232, 650))[0], (190, 100), 13), (at((525, 580))[0], (150, 150), 14)): fine = np.where(((u - cx) / rx) ** 2 + ((v - cy) / ry) ** 2 < 1, np.minimum(fine, size), fine)
    return flow, head, head, fine

def last_strokes(c):
    g = P.rng = np.random.default_rng(800); white, warm, cold, black = (.97, .94, .88), (.86, .66, .45), (.52, .62, .72), (.022, .020, .020)
    def go(path, width, colour, load=1.2, dry=.4, opacity=.85): c.stroke(oils.curve(path, 12) if len(path) > 2 else path, width, colour, load, dry, opacity)
    # the eyes: red round a hot middle, and what they throw on their sockets
    for (x, y), k in (((145, 453), 1.), ((300, 457), 1.06)):
        X, Y = at((x, y))[0]
        for w in np.linspace(0, 2 * np.pi, 9)[:-1]: e = np.array([np.cos(w), np.sin(w)]); f = np.array([-e[1], e[0]]); go([np.array((X, Y)) + e * 30 * k - f * 15, np.array((X, Y)) + e * 33 * k, np.array((X, Y)) + e * 30 * k + f * 15], 23 * k, np.array((.86, .045, .025)) * g.uniform(.85, 1.1), 1.2, .2, .95)
        go([(X - 9, Y), (X + 9, Y + 1)], 34 * k, (1., .20, .10), 1.4, 0, .95); go([(X - 4, Y - 2), (X + 5, Y - 1)], 17 * k, (1., .74, .58), 1.6, 0, .95)
        go([(X - 52 * k, Y - 48 * k), (X, Y - 66 * k), (X + 50 * k, Y - 52 * k)], 9, (.66, .05, .03), 1.1, .5, .75); go([(X - 40 * k, Y + 58 * k), (X + 8, Y + 68 * k), (X + 52 * k, Y + 44 * k)], 8, (.52, .04, .025), 1.1, .5, .7)
    # the lamp on the dome, the brow, the cheek and the chin
    go(at((248, 262), (275, 252), (300, 258)), 58, white, 1.5, .5, .85); go(at((262, 292), (285, 296)), 50, white, 1.4, .5, .7); go(at((290, 212), (340, 200), (400, 210)), 30, cold, 1.2, .6, .6); go(at((395, 280), (398, 320)), 26, warm, 1.2, .5, .7)
    go(at((235, 392), (290, 376), (350, 366)), 13, white, 1.3, .5, .7); go(at((184, 420), (180, 465), (176, 492)), 11, white, 1.4, .4, .8); go(at((378, 400), (384, 470)), 24, warm, 1.2, .6, .6)
    go(at((186, 726), (225, 716), (262, 722)), 26, white, 1.4, .5, .75)
    # the cold edge at the back
    go(at((478, 400), (500, 440), (485, 470)), 40, (.55, .60, .66), 1.2, .6, .5)
    # ear mount: rim, plate and its bolts
    go(at((482, 512), (518, 496), (552, 508)), 8, white, 1.2, .5, .6); go(at((478, 595), (520, 555), (560, 533)), 12, (.60, .56, .52), 1.2, .5, .6)
    # teeth: a light on each of the front ones
    for x in (161, 176, 191, 212, 238): go(at((x, 618), (x + 1, 634)), 12, (.93, .87, .74), 1.4, .3, .8); go(at((x, 664), (x + 1, 676)), 11, (.84, .76, .62), 1.3, .3, .7)
    # collar and shoulder: black on black, with a cold edge
    for path, w in (([(890, 1990), (1010, 1945), (1150, 1912)], 60), ([(1120, 1912), (1290, 1900), (1480, 1915)], 56), ([(900, 2040), (1100, 1980), (1340, 1965)], 96), ([(1300, 1970), (1450, 1970), (1580, 2010)], 90), ([(960, 2090), (1200, 2035), (1480, 2050)], 110)): go(path, w, black, 1.2, .5, 1.)
    go([(905, 1990), (1010, 1945), (1120, 1914)], 26, (.085, .09, .105), 1.2, .6, .8); go([(880, 2100), (700, 2220), (590, 2380)], 90, (.052, .058, .068), 1.2, .6, .8); go([(1010, 2110), (860, 2300), (760, 2560)], 100, (.036, .036, .042), 1.2, .6, .9)

if __name__ == '__main__':
    scale = float(ARGV[3]) if len(ARGV) > 3 else .75; P.SCALE = scale; start = time.time(); out = Path(ARGV[2])
    cropped = lambda f, mode: np.asarray(Image.open(f).convert(mode).crop((X0, Y0, X1, Y1)), 'f4') / 255
    sitter, mask = cropped(ARGV[1], 'RGB'), cropped(ARGV[1].replace('.png', '-mask.png'), 'L')
    work = P.work; P.work = lambda c, s: work(c, s, guide(sitter, mask)); P.accents = last_strokes
    c = oils.plan(sitter, out, scale); Image.fromarray((np.clip(c.paint, 0, 1) * 255).astype('u1')).save(out.with_suffix('.png'))
    (out.parent / 'eyes.json').write_text(json.dumps([[*at(p)[0], r] for p, r in (((145, 453), 40), ((300, 457), 43))]))
    print(c.count, 'strokes', f'{time.time() - start:.0f} s', Counter(s['tool'] for s in c.log))
