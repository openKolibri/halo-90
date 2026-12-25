#!/usr/bin/env python3
"""Paint the portrait for the Instagram ad, stroke by stroke, as a copy of a sitter picture.

    paint.py sitter.png out-folder [--scale 1.5]

The direction of the brush on each part of the head, its width and the order of work are set by hand below, in
the sitter's pixels (6 px = 1 mm on a real head). Every stroke is one colour of paint from a flat bristle brush, taken
from the sitter where the stroke lies. It leaves its height too, so that the earring's LEDs can light the ridges.
Writes paint.png and height.png (16 bit). Needs numpy, scipy and Pillow: FreeCAD's python has them.
"""
import sys, time
from pathlib import Path
import numpy as np
from PIL import Image, ImageDraw
from scipy.ndimage import gaussian_filter as blur, map_coordinates

X0, Y0, X1, Y1 = map(int, __import__('os').environ.get('HALO_CANVAS', '330,290,1790,2770').split(','))                      # the part of the sitter that is painted
SCALE = float(sys.argv[sys.argv.index('--scale') + 1]) if '--scale' in sys.argv else 1.5
rng = np.random.default_rng(90)

# Which way the brush goes: along these lines, and in between a mix of the nearest.
GUIDES = {
 'forehead': [[(500, 1040), (620, 840)], [(640, 1040), (800, 800)], [(830, 1030), (960, 820)], [(1000, 1060), (1090, 900)]],
 'temple':   [[(1110, 1040), (1170, 1230), (1190, 1400)]],
 'cheek':    [[(1000, 1330), (1090, 1430), (1130, 1560)], [(760, 1390), (900, 1500), (1000, 1660)], [(700, 1480), (800, 1640), (860, 1780)], [(460, 1330), (470, 1480)]],
 'eyes':     [[(760, 1190), (880, 1140), (990, 1200)], [(770, 1260), (880, 1280), (980, 1240)], [(480, 1160), (560, 1130), (620, 1170)]],
 'brows':    [[(700, 1090), (840, 1050), (1010, 1110)], [(470, 1050), (580, 1070)]],
 'nose':     [[(650, 1160), (590, 1260), (510, 1350)], [(700, 1200), (690, 1320), (680, 1420)], [(490, 1370), (560, 1430), (680, 1440)]],
 'mouth':    [[(480, 1550), (560, 1530), (710, 1610)], [(490, 1610), (570, 1650), (700, 1625)], [(520, 1460), (530, 1510)]],
 'chin':     [[(480, 1700), (560, 1690), (680, 1730)], [(480, 1790), (600, 1850), (800, 1870)]],
 'jaw':      [[(850, 1850), (1050, 1770), (1200, 1600), (1240, 1500)]],
 'neck':     [[(1230, 1640), (1120, 1760), (960, 1880)], [(1360, 1620), (1290, 1760), (1200, 1880)], [(1450, 1620), (1440, 1760), (1420, 1880)]],
 'ear':      [[(1330, 1290), (1400, 1230), (1480, 1270), (1505, 1360), (1480, 1470), (1410, 1550), (1330, 1575), (1265, 1540)], [(1380, 1300), (1450, 1330), (1440, 1430), (1360, 1490)]],
 'hair':     [[(880, 660), (660, 740), (520, 940), (440, 1160), (390, 1420)], [(880, 690), (1090, 800), (1260, 960), (1400, 1140)],
              [(860, 470), (1160, 530), (1440, 720), (1600, 980), (1660, 1200)], [(900, 580), (1200, 660), (1460, 860), (1590, 1100)],
              [(980, 720), (1110, 920), (1230, 1130), (1290, 1240)], [(700, 480), (560, 640), (440, 860)], [(800, 460), (660, 560), (560, 700)],
              [(1560, 1200), (1580, 1420), (1500, 1640)]],
 'bun':      [[(1660, 1290), (1790, 1350), (1810, 1500), (1720, 1650), (1600, 1690)], [(1640, 1400), (1720, 1440), (1700, 1570)]],
 'collar':   [[(900, 1960), (1180, 1880), (1480, 1910)], [(860, 2060), (1150, 1980), (1500, 2010)]],
 'shoulder': [[(880, 2110), (640, 2250), (480, 2520), (420, 2760)], [(1100, 2100), (900, 2400), (800, 2760)], [(1450, 2080), (1650, 2280), (1790, 2500)], [(1300, 2150), (1330, 2450), (1250, 2760)]],
}
# The narrowest brush for a place, in px: middle, half axes, width. Elsewhere: SKIN, HAIR, REST.
FINE = [((880, 1205), (150, 80), 9), ((560, 1172), (105, 72), 9), ((850, 1090), (180, 45), 16), ((530, 1060), (80, 40), 16), ((560, 1385), (140, 85), 15),
        ((600, 1590), (150, 85), 14), ((1390, 1400), (150, 200), 13), ((1330, 1520), (95, 75), 12), ((600, 1270), (120, 130), 26), ((530, 1500), (60, 40), 22), ((1230, 1560), (70, 60), 22)]
SKIN, HAIR, REST = 62, 34, 110
HEAD = [(860, 430), (1130, 440), (1400, 580), (1590, 830), (1690, 1130), (1830, 1290), (1850, 1500), (1700, 1740), (1540, 1740), (1500, 1910), (1180, 1880), (900, 1960), (860, 1880), (640, 1890), (460, 1810), (420, 1900), (360, 1700), (340, 1300), (400, 950), (500, 660), (650, 490)]
FACE = [(500, 1060), (520, 900), (680, 770), (900, 740), (1050, 820), (1150, 1040), (1240, 1280), (1260, 1560), (1500, 1600), (1470, 1880), (1180, 1860), (900, 1940), (860, 1880), (640, 1885), (470, 1800), (450, 1600), (430, 1300), (470, 1100)]

def neutral(a):
    """The sitter has red light painted on it. The LEDs bring their own, so it goes back to the colour of skin in shade."""
    y = a @ np.array([.25, .62, .13])
    red = np.clip((a[:, :, 0] / (a[:, :, 1] + .02) - 1.62) / .35, 0, 1) * np.clip(a[:, :, 0] / .15, 0, 1)
    yy, xx = np.mgrid[:a.shape[0], :a.shape[1]]
    lips = ((xx + X0 - 600) / 170) ** 2 + ((yy + Y0 - 1590) / 100) ** 2 < 1
    red = blur(np.where(lips, 0, red), 9)[:, :, None]
    return a * (1 - red) + red * np.clip(y[:, :, None] * np.array([1.36, .93, .66]), 0, 1)

def darker(a):
    """More chiaroscuro than the sitter has: light on the brow, nose and cheekbone, and the rest sinks away from it."""
    yy, xx = np.mgrid[Y0:Y1, X0:X1]
    d = np.hypot(xx - 640, (yy - 1080) * .85)
    light = 1.20 - .56 * np.clip((d - 180) / 800, 0, 1) ** .9
    ear = np.exp(-(((xx - 1390) / 190) ** 2 + ((yy - 1400) / 230) ** 2) ** 2)
    light = np.maximum(light, .92 * ear)[:, :, None]
    a = np.clip(a * light, 0, 1) ** 1.10
    grey = a.mean(2, keepdims=True)
    return np.clip(grey + (a - grey) * 1.10, 0, 1)

def inside(points):
    im = Image.new('L', (X1 - X0, Y1 - Y0)); ImageDraw.Draw(im).polygon([(x - X0, y - Y0) for x, y in points], fill=255)
    return np.asarray(im) > 0

def field():
    """The brush's direction as cos and sin of twice the angle, on a grid of 8 px."""
    p, t = [], []
    for lines in GUIDES.values():
        for line in lines:
            q = np.array(line, float)
            for a, b in zip(q, q[1:]):
                n = max(2, int(np.hypot(*(b - a)) / 25)); d = b - a; w = 2 * np.arctan2(d[1], d[0])
                p += [a + d * i / n for i in range(n)]; t += [(np.cos(w), np.sin(w))] * n
    p, t = np.array(p), np.array(t)
    yy, xx = np.mgrid[Y0:Y1:8, X0:X1:8]
    out = np.empty((*yy.shape, 2))
    for i in range(len(yy)):
        w = 1 / ((xx[i][:, None] - p[:, 0]) ** 2 + (yy[i][:, None] - p[:, 1]) ** 2 + 60) ** 2
        out[i] = (w @ t) / w.sum(1)[:, None]
    return out

def brush_noise(n, soft):
    a = blur(rng.normal(size=n), soft, mode='wrap'); a -= a.min(); return a / a.max()

class Canvas:
    def __init__(self, ground):
        self.h, self.w = int((Y1 - Y0) * SCALE), int((X1 - X0) * SCALE)
        self.paint = np.ones((self.h, self.w, 3), 'f4') * np.array(ground, 'f4')
        weave = np.sin(np.arange(self.w) * 2.1 / SCALE)[None] * .04 + np.sin(np.arange(self.h) * 2.1 / SCALE)[:, None] * .04
        self.height = weave.astype('f4'); self.count = 0

    def stroke(self, path, width, colour, load=1., dry=.25, opacity=1.):
        """One pull of a flat brush along `path` (sitter px). `dry`: how much of the end breaks up into bristle marks."""
        q = (np.array(path, float) - (X0, Y0)) * SCALE; r = width * SCALE / 2
        d = np.diff(q, axis=0); l = np.hypot(*d.T); keep = l > .01; d, l, s = d[keep], l[keep], q[:-1][keep]
        if not len(l): return
        x0, y0 = np.maximum(np.floor(q.min(0) - 1.3 * r).astype(int), 0); x1, y1 = np.ceil(q.max(0) + 1.3 * r).astype(int)
        x1, y1 = min(x1, self.w), min(y1, self.h)
        if x1 - x0 < 2 or y1 - y0 < 2: return
        yy, xx = np.mgrid[y0:y1, x0:x1].astype('f4')
        best = np.full(xx.shape, 1e9, 'f4'); u = np.zeros_like(best); v = np.zeros_like(best); at = 0.
        for i, (a, e, n) in enumerate(zip(s, d, l)):
            t = ((xx - a[0]) * e[0] + (yy - a[1]) * e[1]) / n
            c = ((yy - a[1]) * e[0] - (xx - a[0]) * e[1]) / n
            tc = np.clip(t, -1e9 if i == 0 else 0, 1e9 if i == len(l) - 1 else n)
            far = np.hypot(t - tc, c); near = far < best
            best[near] = far[near]; u[near] = at + tc[near]; v[near] = c[near]; at += n
        v = v / r; total = at
        k = 256; iv = np.clip(((v + 1.2) / 2.4 * k).astype(int), 0, k - 1)
        hair = brush_noise(k, max(.8, 26 / max(r / SCALE, 6))); ends = brush_noise(k, 5); broad = brush_noise(k, 22)
        side = brush_noise(512, 14); iu = np.clip(((u / (total + 2 * r) + .25) * 340).astype(int), 0, 511)
        edge = 1 - .13 * side[iu] - np.abs(v)
        start = u + r * (.25 + .5 * ends[iv]); stop = total + r * (.55 * ends[iv] - .1) - u
        a = np.clip(edge * r / 1.3, 0, 1) * np.clip(start / 1.3, 0, 1) * np.clip(stop / 1.3, 0, 1)
        if dry: a *= np.clip(1 - np.clip((u / total - (1 - dry)) / dry, 0, 1) * 1.7 * (1 - hair[iv]) , 0, 1)
        a = (a * opacity).astype('f4')
        tone = 1 + (.17 * (hair[iv] - .5) + .13 * (broad[iv] - .5)) * load
        ridge = np.exp(-np.clip(edge, 0, 1) / .10)
        rise = (width / 60) ** .5 * load * (.45 + .55 * hair[iv] + .5 * ridge + .35 * np.exp(-np.clip(stop, 0, None) / (.35 * r)))
        win = np.s_[y0:y1, x0:x1]
        self.paint[win] = self.paint[win] * (1 - a[:, :, None]) + (np.array(colour, 'f4') * tone[:, :, None]) * a[:, :, None]
        self.height[win] = self.height[win] * (1 - .72 * a) + rise * a
        self.count += 1

def the_sitter(): return darker(neutral(np.asarray(Image.open(sys.argv[1]).convert('RGB').crop((X0, Y0, X1, Y1)), 'f4') / 255))

def main():
    canvas = Canvas((.055, .046, .042)); work(canvas, the_sitter())
    out = Path(sys.argv[2]); out.mkdir(exist_ok=True)
    np.savez(out / 'under.npz', paint=canvas.paint, height=canvas.height)
    finish(canvas, out)

def work(canvas, sitter, guide=None):
    """All the strokes up to the last ones, big brushes first, each where the canvas is still wrong. Another sitter brings a guide
    of its own: the brush's direction, where head and face are, and the narrowest brush for each place."""
    flow, head, face = guide[:3] if guide else (field(), inside(HEAD), inside(FACE))
    h, w = head.shape
    yy, xx = np.mgrid[:h, :w]
    fine = np.where(face, SKIN, np.where(head, HAIR, REST)).astype('f4')
    for (cx, cy), (rx, ry), size in FINE:
        fine = np.where(((xx + X0 - cx) / rx) ** 2 + ((yy + Y0 - cy) / ry) ** 2 < 1, np.minimum(fine, size), fine)
    if guide: fine = guide[3]
    def angle(x, y):
        c, s = flow[min(int((y - Y0) / 8), flow.shape[0] - 1), min(int((x - X0) / 8), flow.shape[1] - 1)]
        return np.arctan2(s, c) / 2
    start = time.time()
    for size, reach, tolerance, gate in ((210, 3.2, .30, 0), (120, 3.4, .16, .030), (68, 3.6, .11, .036), (38, 4.0, .085, .040), (21, 4.5, .075, .042), (12, 5., .07, .042), (8, 5., .07, .045)):
        canvas.brush = size
        soft = np.dstack([blur(sitter[:, :, c], size * .22) for c in range(3)])
        # what is on the canvas so far, at the sitter's size
        small = np.asarray(Image.fromarray((np.clip(canvas.paint, 0, 1) * 255).astype('u1')).resize((w, h), Image.BOX), 'f4') / 255
        wrong = blur(np.abs(small - soft).sum(2), size * .25)
        step = size * (.42 if size > 60 else .5)
        spots = [(x, y) for y in np.arange(0, h, step) for x in np.arange(0, w, step)]
        rng.shuffle(spots); n0 = canvas.count
        for x, y in spots:
            x, y = np.clip(x + rng.normal(0, step * .35), 1, w - 2), np.clip(y + rng.normal(0, step * .35), 1, h - 2)
            ix, iy = int(x), int(y)
            if fine[iy, ix] > size * 1.25 or wrong[iy, ix] < gate * (1 if head[iy, ix] else 1.5): continue
            colour = soft[iy, ix]; rest = not head[iy, ix]
            a0 = angle(x + X0, y + Y0) if not rest or y + Y0 > 2050 else rng.choice([.9, -.75, 1.35, .25]) + rng.normal(0, .15)
            a0 += rng.normal(0, .10)
            path = [np.array([x, y])]
            for sign in (1, -1):
                p, a = np.array([x, y]), a0 + (0 if sign == 1 else np.pi)
                hairy = head[iy, ix] and not face[iy, ix]          # hair: long pulls
                for i in range(int(reach * (3.4 if hairy else 2))):
                    p = p + size * .25 * np.array([np.cos(a), np.sin(a)])
                    if not (0 <= p[0] < w and 0 <= p[1] < h) or np.abs(soft[int(p[1]), int(p[0])] - colour).sum() > tolerance * (1.6 if rest else 1.9 if hairy else 1): break
                    if not rest:
                        b = angle(p[0] + X0, p[1] + Y0); a += ((b - a + np.pi / 2) % np.pi - np.pi / 2) * .6
                    path = path + [p] if sign == 1 else [p] + path
            if len(path) < 2: path = [np.array([x, y]) - .3 * size * np.array([np.cos(a0), np.sin(a0)]), np.array([x, y]) + .3 * size * np.array([np.cos(a0), np.sin(a0)])]
            if rng.random() < .5: path = path[::-1]
            mixed = colour * (1 + rng.normal(0, .035)) + rng.normal(0, .006, 3)
            canvas.stroke(np.array(path) + (X0, Y0), size * rng.uniform(.85, 1.1), mixed, load=rng.uniform(.75, 1.15), dry=rng.choice([0, .2, .4]))
        print(f'brush {size}: {canvas.count - n0} strokes, {time.time() - start:.0f} s', flush=True)

def finish(canvas, out):
    accents(canvas)
    Image.fromarray((np.clip(canvas.paint, 0, 1) * 255 + .5).astype('u1')).save(out / 'paint.png')
    top = np.clip(canvas.height / 3.2, 0, 1)
    Image.fromarray((top * 65535).astype('u2')).save(out / 'height.png')
    print(canvas.count, 'strokes, height', round(float(canvas.height.max()), 2))

def accents(c):
    """The last strokes, each set by hand: the ones that make it look at you."""
    global rng
    rng = np.random.default_rng(24)                         # the same top strokes at every scale
    cream, straw, ochre, umber, black = (.86, .74, .55), (.70, .54, .34), (.50, .345, .19), (.17, .115, .075), (.035, .028, .026)
    def go(path, width, colour, load=1.1, dry=.3, opacity=1.):
        # a smooth curve through the points
        q = np.array(path, float); t = np.r_[0, np.cumsum(np.hypot(*np.diff(q, axis=0).T))]; k = np.linspace(0, t[-1], max(3, int(t[-1] / 14)))
        if len(q) > 2:
            f = np.array([np.polyfit(t, q[:, i], min(3, len(q) - 1)) for i in (0, 1)]); q = np.stack([np.polyval(f[i], k) for i in (0, 1)], 1)
        c.stroke(q, width, colour, load, dry, opacity)
    def lock(path, width, colour, pulls=6, opacity=.85):
        """A lock of hair: overlapping pulls along the path, no two of them alike."""
        q = np.array(path, float); t = np.linspace(0, 1, len(q)); f = [np.polyfit(t, q[:, i], min(3, len(q) - 1)) for i in (0, 1)]
        for i in range(pulls):
            a = rng.uniform(-.03, .72); k = np.linspace(a, min(a + rng.uniform(.25, .5), 1.05), 12)
            line = np.stack([np.polyval(g, k) for g in f], 1); n = np.gradient(line, axis=0); n = np.stack([-n[:, 1], n[:, 0]], 1) / np.hypot(*n.T)[:, None]
            line = line + n * (rng.normal(0, .42) * width + np.linspace(0, rng.normal(0, .22) * width, 12)[:, None])
            c.stroke(line, width * rng.uniform(.28, .62), np.array(colour) * rng.uniform(.78, 1.14) + rng.normal(0, .012, 3), rng.uniform(.9, 1.4), rng.choice([.4, .6, .8]), opacity)
    # hair, dark locks first, then the lights near the parting
    lock([(1000, 520), (1300, 620), (1500, 850), (1590, 1130)], 90, (.22, .15, .085), 9); lock([(900, 640), (1130, 740), (1330, 920), (1450, 1130)], 80, umber, 7)
    lock([(960, 470), (1200, 520), (1440, 700), (1570, 930)], 80, (.40, .28, .16), 9); lock([(870, 700), (690, 740), (540, 900), (460, 1090)], 56, ochre, 8)
    lock([(940, 600), (1190, 690), (1400, 870), (1520, 1080)], 76, (.47, .335, .19), 9); lock([(840, 560), (640, 640), (510, 800), (440, 980)], 66, (.46, .33, .19), 8)
    lock([(920, 640), (1080, 760), (1200, 940), (1290, 1150)], 60, (.55, .405, .24), 9); lock([(960, 690), (1080, 850), (1170, 1030), (1240, 1200)], 38, (.40, .28, .165), 6)
    lock([(900, 560), (1130, 600), (1330, 740), (1440, 900)], 54, (.63, .475, .29), 7); lock([(850, 650), (700, 690), (570, 800), (490, 950)], 46, straw, 8)
    lock([(830, 500), (690, 560), (570, 670)], 50, (.58, .43, .265), 6); lock([(880, 610), (1040, 650), (1190, 760), (1290, 890)], 44, (.78, .63, .43), 6); lock([(840, 610), (690, 640), (570, 730)], 38, cream, 5)
    lock([(900, 690), (1000, 790), (1080, 930)], 30, (.76, .61, .42), 4); lock([(450, 1010), (415, 1200), (395, 1400), (420, 1560)], 26, ochre, 5)
    lock([(1640, 1300), (1740, 1340), (1770, 1470), (1690, 1600)], 66, (.33, .23, .135), 8); lock([(1650, 1350), (1720, 1390), (1720, 1490), (1650, 1570)], 44, (.43, .305, .175), 5)
    for path in ([(1230, 1190), (1262, 1300), (1250, 1400)], [(470, 900), (400, 1080), (372, 1260)]): go(path, 8, (.40, .285, .17), .7, .7, .8)      # strays
    # the lights: brow, bridge and tip of the nose, cheekbone, chin
    go([(560, 960), (610, 860), (690, 800)], 58, (.90, .77, .64), 1.3, .5, .6); go([(700, 950), (745, 870), (810, 810)], 50, (.78, .61, .48), 1.2, .5, .5)
    go([(632, 1195), (603, 1255), (556, 1322)], 13, (.90, .77, .66), 1.4, .5, .75); go([(506, 1344), (520, 1360)], 13, (.96, .87, .79), 1.4, 0, .85)
    # shadow: the plane under the cheekbone, the edge of the jaw
    go([(1170, 1370), (1080, 1530), (950, 1680)], 84, (.33, .20, .13), 1.1, .6, .55); go([(1215, 1590), (1080, 1740), (900, 1830)], 54, (.20, .12, .08), 1.1, .5, .8)
    # eyes: the lash line in short pulls that thin out, iris darker above, light
    for path, w in (([(778, 1206), (806, 1176), (846, 1159)], 6), ([(836, 1161), (870, 1153), (905, 1155)], 9), ([(895, 1153), (925, 1164), (950, 1182)], 10), ([(942, 1177), (962, 1194), (978, 1212)], 6), ([(490, 1158), (530, 1141), (562, 1139)], 7), ([(555, 1138), (585, 1146), (604, 1162)], 7)): go(path, w, (.10, .062, .048), .8, .5, .62)
    for (x, y), k in (((886, 1205), 1.), ((569, 1177), .84)):
        for w in np.linspace(.3, np.pi - .3, 5):                                        # below, where the light goes through the iris
            e = np.array([np.cos(w) * .9, np.sin(w)]); go([(x, y) + e * 14 * k, (x, y) + e * 27 * k], 11 * k, np.array((.27, .385, .28)) * rng.uniform(.85, 1.15), .6, .2, .8)
        go([(x - 24 * k, y - 16 * k), (x, y - 25 * k), (x + 24 * k, y - 16 * k)], 13 * k, (.06, .085, .07), .5, .2, .8)
        go([(x - 4 * k, y), (x + 4 * k, y)], 22 * k, (.014, .014, .014), .4, 0, .95); go([(x - 16 * k, y - 15 * k), (x - 10 * k, y - 14 * k)], 9 * k, (.95, .97, .97), 1.4, 0, .95)
    # mouth and nostril
    go([(486, 1581), (540, 1580), (610, 1592), (700, 1620)], 7, (.12, .042, .038), .7, .4, .85); go([(515, 1610), (552, 1616)], 9, (.86, .66, .60), 1.3, .5, .7); go([(568, 1424), (588, 1418), (608, 1426)], 11, (.07, .042, .034), .5, .5, .42); go([(870, 1296), (925, 1304), (970, 1296)], 24, (.56, .385, .285), 1., .4, .8)
    # ear: light on the rim and the lobe, broken
    go([(1370, 1246), (1415, 1236), (1455, 1252)], 15, (.62, .43, .355), 1.2, .5, .7); go([(1492, 1320), (1498, 1380), (1484, 1435)], 13, (.50, .33, .27), 1.1, .6, .7); go([(1438, 1350), (1426, 1410), (1392, 1455)], 10, (.62, .43, .36), 1.1, .6, .7)
    go([(1283, 1500), (1330, 1492)], 24, (.56, .38, .31), 1.1, .5, .7); go([(1276, 1540), (1310, 1560), (1360, 1556)], 20, (.50, .33, .265), 1.1, .5, .75)
    # collar and shoulder: black on black, with a cold edge
    for path, w in (([(890, 1960), (1010, 1905), (1150, 1880)], 74), ([(1120, 1884), (1290, 1872), (1500, 1905)], 70), ([(900, 2020), (1100, 1950), (1340, 1945)], 96), ([(1300, 1950), (1450, 1950), (1580, 2010)], 90), ([(960, 2080), (1200, 2020), (1480, 2040)], 110)): go(path, w, black, 1.2, .5)
    go([(915, 1955), (1010, 1912), (1110, 1892)], 26, (.085, .09, .105), 1.2, .6, .8); go([(880, 2090), (700, 2210), (590, 2380)], 90, (.052, .058, .068), 1.2, .6, .8); go([(1010, 2110), (860, 2300), (760, 2560)], 100, (.036, .036, .042), 1.2, .6, .9)

if __name__ == '__main__':
    if '--top' in sys.argv:                                 # only the last strokes, over an underpainting made before
        c, out = Canvas((0, 0, 0)), Path(sys.argv[2]); d = np.load(out / 'under.npz'); c.paint, c.height = d['paint'], d['height']; finish(c, out)
    else: main()
