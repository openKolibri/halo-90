#!/usr/bin/env python3
"""Work out every stroke of the girl's portrait: plan.py sitter.png work/strokes.pickle [scale]

Vermeer's way of working, as the museum's study of the picture describes it: a pale ground, a first sketch in browns and blacks, the
light and dark laid in, then smooth paint with soft brushes whose edges melt; ultramarine over it on the turban, a thin green
glaze over the dark behind her, and last a few dabs of thick light. The folds, the drawing and the dabs are set by hand, in the px of
a print 1000 wide.
"""
import os, sys, json, time
from pathlib import Path
from collections import Counter
os.environ.setdefault('HALO_CANVAS', '187,-221,2227,3292')
HERE = Path(__file__).resolve().parent; sys.path[:0] = [str(HERE.parent / 'reel'), str(HERE.parent)]
ARGV, sys.argv = sys.argv, sys.argv[:1]
import numpy as np
from PIL import Image
from scipy.ndimage import gaussian_filter as blur, maximum_filter as widest
import oils, paint as P
X0, Y0, X1, Y1 = P.X0, P.Y0, P.X1, P.Y1
at = lambda *points: [(1309 + (x - 623.9) * 3, 1526 + (y - 582.4) * 3) for x, y in points]
oils.UMBER = (.115, .075, .050)
oils.DRAWN = [at(*l) for l in (
 [(332, 345), (350, 295), (392, 238), (470, 210), (522, 207)], [(500, 205), (545, 162), (612, 142), (690, 156), (745, 198), (790, 262)], [(332, 347), (382, 345), (440, 368), (520, 420), (585, 482), (662, 551)], [(736, 270), (738, 380), (720, 500), (665, 552)],
 [(738, 252), (758, 420), (764, 640), (778, 858)], [(792, 268), (822, 420), (868, 590), (922, 740), (945, 862)], [(776, 862), (778, 942), (855, 942), (864, 890), (942, 888)], [(520, 208), (610, 215), (690, 250), (738, 300)],
 [(328, 352), (314, 420), (322, 492), (318, 555), (346, 592), (348, 642), (368, 682), (412, 705), (452, 700)], [(452, 700), (520, 682), (582, 642), (612, 600)], [(366, 470), (352, 530), (355, 566), (386, 578), (412, 566)],
 [(326, 442), (343, 431), (362, 446)], [(420, 462), (450, 449), (482, 470)], [(430, 480), (460, 491), (482, 473)], [(322, 426), (345, 412), (366, 420)], [(410, 426), (460, 420), (512, 446)],
 [(346, 600), (376, 605), (402, 616), (430, 630)], [(350, 626), (376, 650), (410, 649), (429, 632)], [(628, 530), (641, 560), (626, 592), (608, 590)], [(470, 702), (478, 720), (486, 742)],
 [(448, 820), (480, 762), (542, 702), (640, 668), (756, 662)], [(450, 824), (520, 766), (600, 716), (700, 692), (756, 694)], [(446, 826), (415, 900), (402, 970), (340, 1092), (302, 1170)], [(756, 702), (800, 900), (832, 1042), (854, 1170)], [(620, 880), (705, 902), (792, 962)], [(545, 830), (600, 760), (640, 730)])]

def guide(sitter, mask):
    """Which way her surface runs, and how fine each place has to be painted."""
    y = sitter @ np.array([.3, .59, .11]); s = blur(y, 6); gy, gx = np.gradient(s); sure = np.clip((np.hypot(gx, gy) - .0012) / .003, 0, 1)      # small shifts of tone in the skin do not turn the brush: there it goes round the form
    far = blur(y, 28); fy, fx = np.gradient(far); near = lambda a, b, c, d: blur(a * b * sure, 15) + 1.5 * blur(c * d, 60); xx, yy, xy = near(gx, gx, fx, fx), near(gy, gy, fy, fy), near(gx, gy, fx, fy); two = np.stack([yy - xx, -2 * xy], -1) / (np.hypot(xx - yy, 2 * xy)[:, :, None] + 1e-9)
    flow = two[::8, ::8]; figure = mask > .5; busy = blur(widest(np.hypot(*np.gradient(blur(y, 2.))), 9), 7)
    fine = np.where(figure, np.interp(busy, (.002, .006, .014, .028, .05), (44, 30, 20, 12, 8)), np.interp(away(figure), (0, 25, 70, 150), (14, 24, 62, 130))).astype('f4'); v, u = np.mgrid[Y0:Y1, X0:X1]
    for (cx, cy), (rx, ry), size in (((400, 540), (105, 185), 20), ((345, 445), (30, 24), 6), ((452, 468), (44, 28), 6), ((388, 624), (54, 38), 7), ((380, 556), (44, 34), 9), ((620, 565), (40, 45), 12)): (cx, cy), = at((cx, cy)); fine = np.where(((u - cx) / rx / 3) ** 2 + ((v - cy) / ry / 3) ** 2 < 1, np.minimum(fine, size), fine)
    return flow, figure, figure, fine                                                    # no long pulls as in hair: the turban's folds end where their colour does

def away(figure):
    from scipy.ndimage import distance_transform_edt; return distance_transform_edt(~figure[::4, ::4]).repeat(4, 0).repeat(4, 1)[:figure.shape[0], :figure.shape[1]] * 4

def blend(c, sitter, flow):
    """Her skin: gone over with a dry soft brush while the paint is wet, but not over her eyes, nose and lips."""
    g = np.random.default_rng(17); c.brush = 'badger'; face = at((330, 352), (380, 347), (440, 372), (515, 422), (580, 485), (618, 540), (612, 600), (575, 640), (515, 678), (452, 696), (410, 698), (370, 675), (352, 640), (348, 590), (324, 550), (326, 490), (322, 425)); neck = at((478, 705), (520, 688), (590, 645), (612, 615), (618, 655), (560, 685), (490, 730))
    from PIL import ImageDraw
    im = Image.new('L', (X1 - X0, Y1 - Y0)); [ImageDraw.Draw(im).polygon([(x - X0, y - Y0) for x, y in q], fill=255) for q in (face, neck)]; skin = np.asarray(im) > 0; v, u = np.mgrid[Y0:Y1, X0:X1]
    for (cx, cy), rx, ry in (((345, 445), 30, 20), ((452, 468), 42, 26), ((388, 624), 52, 30), ((378, 560), 34, 26), ((343, 415), 26, 8), ((460, 428), 55, 10)): (cx, cy), = at((cx, cy)); skin &= np.hypot((u - cx) / rx / 3, (v - cy) / ry / 3) > 1
    for width, step, over in ((40, 17, .55), (15, 9, .34)):                                       # and then thin soft touches that find the form again
        c.brush = 'badger' if width == 40 else 'flesh'; fresh = np.dstack([blur(sitter[:, :, q], 3.5) for q in range(3)])
        spots = [(x, y) for y in range(0, Y1 - Y0, step) for x in range(0, X1 - X0, step) if skin[y, x]]; g.shuffle(spots)
        for x, y in spots:
            two = flow[y // 8, x // 8]; a = np.arctan2(two[1], two[0]) / 2 + g.normal(0, .3); q = np.array([x, y]) + g.normal(0, 5, 2) + np.linspace(-.8, .8, 5) [:, None] * (1 if width == 40 else 1.5) * np.array([np.cos(a), np.sin(a)]) * width; i = q.astype(int)
            if width == 15 and np.ptp(fresh[i[:, 1].clip(0, skin.shape[0] - 1), i[:, 0].clip(0, skin.shape[1] - 1)].sum(1)) > .16: q = np.array([x, y]) + (q - (x, y)) * .35          # short where the tone turns
            if skin[i[:, 1].clip(0, skin.shape[0] - 1), i[:, 0].clip(0, skin.shape[1] - 1)].all(): c.stroke(q + (X0, Y0), width * g.uniform(.85, 1.15), (0, 0, 0) if width == 40 else fresh[y, x] * (1 + g.normal(0, .012)), 0 if width == 40 else .35, 0, over, 'badger' if width == 40 else 'sable')

def last_strokes(c):
    """The dabs of light: thick, few, and each one where he put it."""
    def dab(points, width, colour, load=1.3, opacity=.95, tool='dab'): q = at(*points); c.stroke(oils.curve(q, 8) if len(q) > 2 else q, width, colour, load, .1, opacity, tool)
    white, cream, pink = (.98, .97, .94), (.97, .90, .68), (.95, .74, .70)
    dab([(343.5, 437), (344.5, 438)], 9, white); dab([(455.5, 457), (457.5, 458)], 11, white)                          # the eyes
    dab([(424, 629), (426, 630)], 9, white); dab([(384, 632), (394, 635)], 9, pink, 1., .75); dab([(366, 624), (371, 627)], 7, pink, 1., .7)      # the wet corner of her mouth, and the lower lip
    for q, w in (([(478, 782), (530, 742), (580, 716)], 30), ([(560, 716), (612, 694), (650, 684)], 24)): dab(q, w, white, 1.2, .55, 'filbert')          # the collar

def glaze(c, sitter, mask):
    """Weld and indigo in oil: a thin dark green over all that is not her."""
    g = np.random.default_rng(31); c.brush = 'glaze'; h, w = mask.shape; free = blur((mask < .5).astype('f4'), 4)
    for x, y in [(x, y) for y in np.arange(Y0, Y1, 95) for x in np.arange(X0, X1, 120)]:
        a = g.uniform(-.5, .5) + np.pi / 2 * (g.random() < .5); e = np.array([np.cos(a), np.sin(a)]); q = np.array([x, y]) + g.normal(0, 20, 2) + np.linspace(-1, 1, 7)[:, None] * e * 120
        i = np.clip((q - (X0, Y0)).astype(int), 0, (w - 1, h - 1)); n = np.stack([-e[1], e[0]]); side = [np.clip((q + k * n - (X0, Y0)).astype(int), 0, (w - 1, h - 1)) for k in (-55, 55)]
        if min(free[j[:, 1], j[:, 0]].min() for j in (i, *side)) > .9: c.stroke(q, 130, np.array((.020, .030, .026)) * g.uniform(.8, 1.25), .5, .3, .45, 'glaze')

# how far out each stage goes: the ground furthest, the fine brushes only where she is
# (where it stops, 0 to 1 from the bare cloth to her, and over how much of that way it gets there)
REACH = {'gesso': (.03, .3), 'wash': (.06, .45), 'drawing': (.66, .1), 210: (.16, .56), 120: (.30, .46), 68: (.42, .36), 38: (.56, .22), 21: (.64, .16), 12: (.70, .12), 8: (.72, .10), 'glaze': (.50, .3)}
def vignette(c, mask):
    """HALO_FADE=780: a study on a canvas without end; the number is how far the paint reaches round her, sitter px. The strokes get fewer, drier and thinner away from her and stop in the bare cloth."""
    h, w = mask.shape; g = np.random.default_rng(23); v, u = np.mgrid[Y0:Y1:4, X0:X1:4][:, :(h + 3) // 4, :(w + 3) // 4].astype('f4')
    from scipy.ndimage import distance_transform_edt
    wide = float(os.environ['HALO_FADE']); her = (mask[::4, ::4] > .5) & (v < 1220 + wide) & (u > 250) & (u < 2250); far = distance_transform_edt(~her) * 4
    drift = blur(g.normal(size=her.shape), 42); drift /= drift.std(); fine = blur(g.normal(size=her.shape), 14); fine /= fine.std()
    m = 1.04 - far / wide + .075 * drift + .03 * fine; low_ = (v - 1020 - wide - .10 * (u - 1250)) / 800; m = np.minimum(m, 1.02 - low_ + .06 * drift).clip(0, 1); put = c.stroke
    def stroke(path, width, colour, load=1., dry=.25, opacity=1., tool=None):
        q = np.array(path, float); i = ((q - (X0, Y0)) / 4).astype(int); here = m[i[:, 1].clip(0, m.shape[0] - 1), i[:, 0].clip(0, m.shape[1] - 1)]; need = REACH.get(c.brush)
        if need is None: return put(path, width, colour, load, dry, opacity, tool)
        middle = here[len(here) // 2]; x = (min(middle, .5 * (middle + here.min())) - need[0]) / need[1]
        if x < 1:
            if x <= 0 or g.random() > .30 + .85 * x: return                                    # fewer
            thin = x * x * (3 - 2 * x); dry = max(dry, .95 - .65 * x)                          # drier, thinner, and warmer where the ground shows through
            if c.brush not in ('gesso', 'wash'): opacity *= .10 + .90 * thin; colour = np.array(colour, float) * (.35 + .65 * thin) + np.array((.33, .235, .155)) * .65 * (1 - thin)
            else: opacity *= .35 + .65 * thin
            load *= .4 + .6 * x; width *= g.uniform(.55, 1.05) if c.brush != 'gesso' else 1
            if here[-1] > here[0]: q = q[::-1]                                                 # the brush runs dry on its way out
        put(q, width, colour, load, dry, opacity, tool)
    c.stroke = stroke; return m

if __name__ == '__main__':
    scale = float(ARGV[3]) if len(ARGV) > 3 else .75; P.SCALE = scale; start = time.time(); out = Path(ARGV[2]); sitter = np.asarray(Image.open(ARGV[1]).convert('RGB'), 'f4') / 255
    lit = np.clip((sitter.max(2) - .10) / .04, 0, 1); mask = blur(widest(blur(lit, 5) > .35, 25).astype('f4'), 6); mask = np.where(-widest(-(mask > .5).astype('f4'), 25) > .5, 1., 0)
    c = oils.Oils(scale); g = np.random.default_rng(5)
    if os.environ.get('HALO_FADE'): vignette(c, mask)
    oils.ground(c, g); print('ground', c.count, flush=True)
    c.tool = lambda width, t=c.tool: t(width) if isinstance(c.brush, str) else 'flat' if c.brush > 100 else 'sable'
    put = c.stroke; c.stroke = lambda path, width, colour, load=1., dry=.25, opacity=1., tool=None: put(path, width * (1.22 if not isinstance(c.brush, str) and c.brush < 100 else 1), colour, load * .55, dry * .5, opacity, tool)      # little paint, and wider for the melting edge
    P.rng = np.random.default_rng(90); guided = guide(sitter, mask); P.work(c, sitter, guided); c.stroke = put; blend(c, sitter, guided[0]); glaze(c, sitter, mask); c.brush = 'last'; last_strokes(c)
    import pickle; pickle.dump(c.log, open(out, 'wb')); Image.fromarray((np.clip(c.paint, 0, 1) * 255).astype('u1')).save(out.with_suffix('.png')); Image.fromarray((mask * 255).astype('u1')).save(out.with_name('mask.png'))
    np.save(out.with_name('height.npy'), c.height.astype('f2')); print(c.count, 'strokes', f'{time.time() - start:.0f} s', Counter(s['tool'] for s in c.log))
