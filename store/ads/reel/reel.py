#!/usr/bin/env python3
"""The 15 second reel: the portrait is painted stroke by stroke while the camera draws back from the earring.

    reel.py work-folder [--half] [--frames 0,60,200-240] [--crew 3] [--grain 2]
    reel.py work-folder --sign         only the end sign, sign.png, which finish.sh fades in

The work folder holds what the steps before made: strokes.pickle (oils.py), diodes.json (drive.cjs), beat.wav (beat.py) and
passes/ (scene.py's ring, near and story cameras, turned into .npy by exr.py). One process paints and films the canvas; the
others light each frame, with every LED as bright as the firmware had it in that thirtieth of a second.
"""
import sys, json, pickle, time
from multiprocessing import Process, Queue
from pathlib import Path
import numpy as np
from PIL import Image, ImageDraw, ImageFont
from scipy.ndimage import gaussian_filter as blur, gaussian_filter1d as blur1, map_coordinates
HERE = Path(__file__).parent; sys.path.insert(0, str(HERE))
W = Path(sys.argv[1]); HALF = '--half' in sys.argv
ONLY = [f for v in sys.argv[sys.argv.index('--frames') + 1].split(',') for f in range(int(v.split('-')[0]), int(v.split('-')[-1]) + 1)] if '--frames' in sys.argv else None
GRAIN = float(sys.argv[sys.argv.index('--grain') + 1]) if '--grain' in sys.argv else 2.                 # canvas pixels to a pixel of the sitter
OW, OH = (540, 960) if HALF else (1080, 1920)
FPS, N, BEAT = 30, 450, 60 / 128
X0, Y0 = 330, 290
RING, HOLE, TURN = np.array([1309.9, 1713.2]), (1309, 1526), np.radians(25)     # the ring's middle, sitter px; 6 px = 1 mm
RED = np.array([1., .024, .012], 'f4')
smooth = lambda a, b, t: (lambda s: s * s * (3 - 2 * s))(np.clip((t - a) / (b - a), 0, 1))

def camera(t):
    """Left, top and width of the picture on the canvas."""
    s = np.clip(t / 13.1, 0, 1); e = .5 - .5 * np.cos(np.pi * s); e = .82 * e + .18 * s * (2 - s)
    w = 430 * (1360 / 430) ** e
    at = np.array([.5, .49]) * (1 - e) + np.array([.6838, .5844]) * e
    return RING[0] - at[0] * w, RING[1] - at[1] * w * 16 / 9, w

# ---------------------------------------------------------------- when each stroke is made
# stage: when it starts beside the earring, and when it ends at the far side of the canvas
STAGES = {'gesso': (-.12, 1.9), 'wash': (.9, 3.4), 'drawing': (1.9, 5.6), 210: (2.7, 6.9), 120: (3.6, 8.1), 68: (4.7, 9.3), 38: (5.9, 10.5), 21: (7.1, 11.5), 12: (8.3, 12.2), 8: (9.3, 12.6), 'last': (10.0, 13.15)}

def schedule(strokes):
    g = np.random.default_rng(7); per = {}
    for i, s in enumerate(strokes): per.setdefault(s['stage'], []).append(i)
    when = np.zeros(len(strokes)); lasts = np.zeros(len(strokes))
    for stage, ids in per.items():
        a, b = STAGES[stage]
        mid = np.array([strokes[i]['path'].mean(0) for i in ids]); d = np.clip(np.hypot(*(mid - RING).T) / 1250, 0, 1)
        t = a + (b - a) * (np.linspace(0, 1, len(ids)) if stage == 'last' else d)
        t = t + (g.normal(0, .10, len(ids)) if stage != 'last' else 0)
        when[ids] = np.clip(t, a, 13.12)
    n = np.floor(when / BEAT); f = when / BEAT - n; when = np.where(when > 0, (n + f ** 1.6) * BEAT, when)          # more strokes land with the kick than before it
    for i, s in enumerate(strokes): long = np.hypot(*np.diff(s['path'], axis=0).T).sum(); lasts[i] = np.clip(.07 + long / 1500, .07, .42)
    return when, lasts

def paint_and_film(jobs):
    import oils
    strokes = pickle.load(open(W / 'strokes.pickle', 'rb')); when, lasts = schedule(strokes)
    c = oils.Oils(1. if HALF else GRAIN); k = c.k; order = np.argsort(when, kind='stable'); at, live, start = 0, [], time.time()
    for f in range(N):
        now = (f + 1) / FPS; x, y, w = camera(f / FPS); box = (x - 60, y - 60, x + w + 60, y + w * 16 / 9 + 60)
        while at < len(order) and when[order[at]] <= now:
            i = order[at]; s = strokes[i]; at += 1; lo, hi = s['path'].min(0) - s['width'], s['path'].max(0) + s['width']
            t = c.load(s)
            if t is None: continue
            if hi[0] < box[0] or hi[1] < box[1] or lo[0] > box[2] or lo[1] > box[3] or when[i] + lasts[i] <= now: c.pull(t, 1e9)          # out of sight, or done by now
            else: live.append((t, when[i], lasts[i]))
        rest = []
        for t, a, d in live:
            s = np.clip((now - a) / d, 0, 1); s = s * (1.6 - .6 * s)
            c.pull(t, 1e9 if s >= 1 else t['lo'] + (t['hi'] - t['lo']) * s)
            if s < 1: rest.append((t, a, d))
        live = rest
        if ONLY is not None and f > max(ONLY): break
        if ONLY is not None and f not in ONLY: continue
        q = ((x - X0) * k, (y - Y0) * k, (x - X0 + w) * k, (y - Y0 + w * 16 / 9) * k); a, b, e, g = int(q[0]) - 8, int(q[1]) - 8, int(q[2]) + 9, int(q[3]) + 9
        a, b = max(a, 0), max(b, 0); win = np.s_[b:g, a:e]; inner = (q[0] - a, q[1] - b, q[2] - a, q[3] - b)
        im = Image.fromarray((np.clip(c.paint[win], 0, 1) * 255 + .5).astype('u1')).resize((OW, OH), Image.HAMMING, box=inner)
        h = c.height[win] + c.weave[win] * (.10 + .55 * c.bare[win])
        h = np.asarray(Image.fromarray(h).resize((OW, OH), Image.HAMMING, box=inner)); wet = np.asarray(Image.fromarray(1 - c.bare[win]).resize((OW, OH), Image.HAMMING, box=inner))
        jobs.put((f, np.asarray(im), h.astype('f2'), wet.astype('f2')))
        if f % 45 == 0: print(f'frame {f}, {at} of {len(order)} strokes, {time.time() - start:.0f} s', flush=True)
    if ONLY is None and not HALF: Image.fromarray((np.clip(c.paint, 0, 1) * 255 + .5).astype('u1')).save(W / 'canvas.png')

# ---------------------------------------------------------------- light
class Layer:
    """A picture of the scene at a fixed place on the canvas, looked up at any size without flicker."""
    def __init__(self, corner, wide, a, outside=0.):
        self.c, self.k, self.out = corner, a.shape[1] / wide, outside; self.set(a)
    def set(self, a):
        self.p = [a.astype('f4') if a.ndim == 3 else a[:, :, None].astype('f4')]
        while min(self.p[-1].shape[:2]) > 60 and len(self.p) < 5:
            b = self.p[-1]; b = b[:b.shape[0] // 2 * 2, :b.shape[1] // 2 * 2]; self.p.append((b[::2, ::2] + b[1::2, ::2] + b[::2, 1::2] + b[1::2, 1::2]) / 4)
    def see(self, cam):
        x, y, w = cam; per = w / OW * self.k; level = np.clip(np.log2(max(per, 1)), 0, len(self.p) - 1); i = int(level); f = level - i; out = 0
        # only the part of the picture where this layer is
        u0, v0 = (self.c[0] - x) / w * OW, (self.c[1] - y) / w * OW; u1, v1 = u0 + self.p[0].shape[1] / per, v0 + self.p[0].shape[0] / per
        a, b, e, g = max(int(u0), 0), max(int(v0), 0), min(int(u1) + 1, OW), min(int(v1) + 1, OH)
        n = self.p[0].shape[2]; full = np.full((OH, OW, n), self.out, 'f4')
        if e <= a or g <= b: return full
        for j, share in ((i, 1 - f), (min(i + 1, len(self.p) - 1), f)):
            if share < 1e-3: continue
            m = self.p[j]; s = per / 2 ** j; vv = (np.arange(b, g) + .5 - v0) * s - .5; uu = (np.arange(a, e) + .5 - u0) * s - .5
            cc = np.meshgrid(vv, uu, indexing='ij'); out = out + share * np.dstack([map_coordinates(m[:, :, q], cc, order=1, mode='constant', cval=self.out) for q in range(n)])
        full[b:g, a:e] = out; return full

def curve(x): return np.clip(x * (2.51 * x + .03) / (x * (2.43 * x + .59) + .14), 0, 1) ** (1 / 2.2)
T = np.linspace(0, 12, 60001); C = curve(T)
def uncurve(y): return np.interp(np.clip(y, 0, .985), C, T).astype('f4')
INV = uncurve(np.arange(256) / 255.)

class Light:
    def __init__(self):
        load = lambda n: np.load(W / f'passes/ad-{n}.npy').astype('f4')
        el, ed = load('ring-lamps-earring'), load('ring-leds-earring')
        self.body = Layer((1170, 1490), 280, el); self.own = ed[:, :, :3].mean(2) / 30.; self.leds = Layer((1170, 1490), 280, self.own); self.alpha = el[:, :, 3]
        near = lambda k: load(f'near-{k}')
        al, ne, bare, ad, nd = near('lamps-all'), near('lamps-earring'), near('lamps-bare'), near('leds-all'), near('leds-earring')
        cover = ne[:, :, 3]; hole = np.clip(1 - cover, 0, 1); raw = np.clip(al[:, :, :3] - ne[:, :, :3], 0, None).mean(2) / np.maximum(bare[:, :, :3].mean(2), 1e-4)
        # the wall behind the earring cannot be seen: carry the shadow on under its edge, so nothing shows round it
        fill = lambda a: np.where(hole > .97, a, blur(np.where(hole > .97, a, 0), 5) / np.maximum(blur((hole > .97).astype('f4'), 5), 1e-3))
        h, w = cover.shape; yy, xx = np.mgrid[:h, :w]; rim = np.clip(np.minimum(np.minimum(xx, w - 1 - xx), np.minimum(yy, h - 1 - yy)) / 130, 0, 1); rim = rim * rim * (3 - 2 * rim)
        self.shadow = Layer((1040, 1390), 560, 1 - rim * (1 - np.clip(blur(fill(raw), .8), 0, 1.25)), 1.)
        self.lit = rim * blur(fill(np.clip(ad[:, :, :3] - nd[:, :, :3], 0, None).mean(2)), .8) / 30.; self.near = Layer((1040, 1390), 560, self.lit)
        a = np.radians(-90 + 4 * np.arange(90)); self.at = RING + 66 * np.stack([np.cos(a) * np.cos(TURN), -np.sin(a)], 1)       # where the LEDs are, sitter px
        d = np.array(json.load(open(W / 'diodes.json'))); d = np.clip(d, 0, 1)
        self.d = .68 * d + .32 * np.r_[d[:1], d[:-1]]                                    # the eye, and a camera's shutter, hold on a little
        for layer, corner, k in ((self.own, (1170, 1490), 4.), (self.lit, (1040, 1390), 2.)):
            yy, xx = np.mgrid[:layer.shape[0], :layer.shape[1]]; x, y = ((xx + .5) / k + corner[0] - RING[0]) / 6, -((yy + .5) / k + corner[1] - RING[1]) / 6
            x = (x - 1.2 * np.sin(TURN)) / np.cos(TURN) if k == 4 else x / np.cos(TURN)
            i = ((np.degrees(np.arctan2(y, x)) + 90) / 4) % 90; r = np.hypot(x, y)
            if k == 4: self.which, self.isled = i, np.clip((r - 9.9) / .5, 0, 1) * np.clip((12.3 - r) / .4, 0, 1)
            else: self.where, self.off = i, np.clip(r / 11, 0, 1)
    def drive(self, f):
        """Dim every LED to what the firmware did in this frame."""
        d = self.d[f]; soft = blur1(d, 2., mode='wrap'); wide = blur1(d, 7., mode='wrap'); at = lambda v, i: np.interp(i, np.arange(91), np.r_[v, v[:1]]).astype('f4')
        sharp = d[np.round(self.which).astype(int) % 90].astype('f4')
        self.leds.set(self.own * (self.isled * sharp + (1 - self.isled) * at(soft, self.which)))
        self.now = d
        self.near.set(self.lit * (self.off * at(wide, self.where) + (1 - self.off) * d.mean())); return float(d.sum())

    def spill(self, cam, depth=85., n=12):
        """Red light on the cloth `depth` px behind the LEDs, from each of the 90 as bright as it is now."""
        x, y, w = cam; gw, gh = OW // n, OH // n; per = w / gw
        xx, yy = np.meshgrid(x + (np.arange(gw) + .5) * per, y + (np.arange(gh) + .5) * per); out = np.zeros((gh, gw))
        for (a, b), l in zip(self.at, self.now):
            if l > .01: out += l * depth ** 3 / ((xx - a) ** 2 + (yy - b) ** 2 + depth ** 2) ** 1.5
        return np.asarray(Image.fromarray(out.astype('f4')).resize((OW, OH), Image.BICUBIC))[:, :, None]

# ---------------------------------------------------------------- lettering
WHITE = np.array([244, 242, 238], 'f4') / 255
class Ink:
    N = 3 if not HALF else 2
    def __init__(self): self.s = OW / 1080 * self.N; self.im = Image.new('L', (OW * self.N, OH * self.N)); self.d = ImageDraw.Draw(self.im)
    def font(self, size, face, made={}):
        key = size, face
        if key not in made: made[key] = ImageFont.truetype(str(HERE.parent / 'type' / f'IBMPlexMono-{face}.ttf'), round(size * self.s))
        return made[key]
    def line(self, *p, a=.85, w=1.9): self.d.line([(x * self.s, y * self.s) for x, y in p], fill=int(255 * a), width=round(w * self.s), joint='curve')
    def dot(self, x, y, r=4): s = self.s; self.d.ellipse([(x - r) * s, (y - r) * s, (x + r) * s, (y + r) * s], fill=255)
    def text(self, x, y, t, size=25, face='Medium', a=1., track=.05):
        f = self.font(size, face); u = x * self.s
        for c in t: self.d.text((u, y * self.s), c, font=f, fill=int(255 * a), anchor='ls'); u += f.getlength(c) + track * size * self.s
        assert u < self.im.width + track * size * self.s, t
    def art(self, file, x, y, wide):
        m = (Image.open(HERE / file) if isinstance(file, str) else file).convert('RGBA').getchannel('A'); n = round(wide * self.s); m = m.resize((n, round(m.height * n / m.width)), Image.LANCZOS)
        self.im.paste(255, (round(x * self.s), round(y * self.s)), m)
    def done(self): return np.asarray(self.im.resize((OW, OH), Image.LANCZOS), 'f4')[:, :, None] / 255

def labels(cam):
    """The parts' names on lines that hold on to the parts while the camera moves."""
    x, y, w = cam; k = 1080 / w; ring = (RING - (x, y)) * k; mm = 6 * k; z = 430 / w; ink = Ink()
    part = lambda a, b, c=1.4: (ring[0] + (a * np.cos(TURN) + c * np.sin(TURN)) * mm, ring[1] - b * mm)
    away = lambda a, b: (ring[0] + (a - 540) * z, ring[1] + (b - 941) * z)
    arc = np.radians(200)
    for at, elbow, end, side, name, note in (((-2.3, 2.3), (318, 812), (64, 812), 0, 'STM8L151', '16 MHZ'), ((11 * np.cos(arc), 11 * np.sin(arc)), (296, 1086), (64, 1086), 0, '90 LED', 'ONE EVERY 4°'),
                                       ((5.9, 1.3), (768, 790), (1016, 790), 1, 'LIGHT SENSOR', 'ALS-PT19'), ((2.6, -1.8), (784, 948), (1016, 948), 1, 'ACCELEROMETER', 'SC7A20, 3-AXIS'), ((2, -5.25), (768, 1106), (1016, 1106), 1, 'MICROPHONE', 'SPH0641, PDM')):
        p, e, g = part(*at), away(*elbow), away(*end); ink.dot(*p); ink.line(p, e, g); left = min(e[0], g[0])
        ink.text(left + (8 if side else 0), e[1] - 13, name); ink.text(left + (8 if side else 0), e[1] + 31, note, 21, 'Regular', .8)
    return ink.done()

def sign(file):
    """The end sign as a picture to lay over the film: bird and name in line in a thin box, on a little shade."""
    ink = Ink(); name = Image.open(HERE / 'halo-90-thin.png'); name = name.crop(name.getchannel('A').getbbox())
    x, y, w, h, bird, pad = 162, 1500, 756, 144, 92, 42; mid = x + 2 * pad + bird; wide = w - (mid - x) - 2 * 46
    ink.line((x, y), (x + w, y), (x + w, y + h), (x, y + h), (x, y), (x + w, y), a=.92, w=1.8); ink.line((mid, y), (mid, y + h), a=.92, w=1.8)
    ink.art('../kolibri-bird.png', x + pad, y + (h - bird * 870 / 900) / 2, bird); ink.art(name, mid + 46, y + (h - wide * name.height / name.width) / 2, wide)
    white = ink.done()[:, :, 0]; yy, xx = np.mgrid[:OH, :OW] * 1080 / OW
    shade = .55 * np.exp(-((yy - y - h / 2) / 150) ** 4 - ((xx - 540) / 520) ** 6); a = white + shade * (1 - white)
    rgb = WHITE[None, None] * (white / np.maximum(a, 1e-4))[:, :, None]
    Image.fromarray((np.dstack([rgb, a]) * 255 + .5).astype('u1'), 'RGBA').save(file)

def light_frames(jobs, made):
    L = Light(); yy, xx = np.mgrid[:OH, :OW].astype('f4'); fall = 1080 / OW
    while (job := jobs.get()) is not None:
        f, paint, h, wet = job; t = f / FPS; cam = camera(t); x, y, w = cam; h, wet = h.astype('f4'), wet.astype('f4')[:, :, None]
        total = L.drive(f); body, own, near, shadow, spill = L.body.see(cam), L.leds.see(cam), L.near.see(cam), L.shadow.see(cam), L.spill(cam)
        # the slope of the paint: how the lamp, up to the left, and the LEDs catch its ridges
        per = w / OW; gy, gx = np.gradient(blur(h, .45)); gx, gy = gx / per * 1.15, gy / per * 1.15
        far = (w - 430) / 930; lamp = np.clip(1 + (1.25 - .50 * far) * (gx + gy), .30, 1.95)[:, :, None]
        dx, dy = xx * per + x - RING[0], yy * per + y - RING[1]; r = np.sqrt(dx * dx + dy * dy) + 12
        rake = np.clip(1 + 1.5 * (gx * dx + gy * dy) / r, .2, 2.6)[:, :, None]
        shine = np.exp(-((gx - .36) ** 2 + (gy - .36) ** 2) / (2 * .15 ** 2))[:, :, None]
        dawn = smooth(1.2, 7.5, t); room = .23 + .92 * dawn; pool = np.exp(-(r / (430 + 2600 * dawn)) ** 2)[:, :, None]          # the lamp opens up with the camera
        p = INV[paint]; seen = room * pool * shadow * lamp
        base = p + .05 * np.minimum(p.mean(2, keepdims=True) / .1, 1) + .010
        led = .13 * (1 + .9 * far); alpha = np.clip(body[:, :, 3:], 0, 1)
        col = (led * 30) * RED
        c = p * seen + .045 * shine * wet * room * pool * shadow + base * rake * (near * col * 1.5 + spill * (.10 + .05 * far) * np.array([1., .045, .022], 'f4'))
        c = c * (1 - alpha) + 1.6 * (.55 + .45 * room) * body[:, :, :3] + own * col
        s = OW / 4; g = np.asarray(Image.fromarray(own[:, :, 0]).resize((OW // 4, OH // 4), Image.BOX)) * led * 30
        halo = .55 * blur(g, .0035 * s * 430 / w * 2) + .30 * blur(g, .014 * s * 430 / w * 2) + .15 * blur(g, .05 * s * 430 / w * 2)
        c = c + (.5 + .5 * far) * np.asarray(Image.fromarray(halo).resize((OW, OH), Image.BILINEAR))[:, :, None] * RED
        out = curve(np.maximum(c, 0)); edge = ((xx / OW - .5) ** 2 + (yy / OH - .5) ** 2 * .8)[:, :, None]; out = out * (1 - .55 * edge)
        a = 1 - smooth(1.6, 4.3, t)
        if a: ink = labels(cam) * a; out = out * (1 - .72 * a * np.asarray(blur(ink[:, :, 0], 9 / fall))[:, :, None].clip(0, 1)); out = out + (WHITE - out) * ink
        out += np.random.default_rng(f).normal(0, .009, (OH, OW, 1)) * (1 - .6 * out)
        Image.fromarray((np.clip(out, 0, 1) * 255 + .5).astype('u1')).save(W / ('half' if HALF else 'frames') / f'{f:04d}.jpg', quality=97, subsampling=0); made.put(f)

if __name__ == '__main__' and '--sign' in sys.argv: sign(W / 'sign.png')
elif __name__ == '__main__':
    (W / ('half' if HALF else 'frames')).mkdir(exist_ok=True); crew = int(sys.argv[sys.argv.index('--crew') + 1]) if '--crew' in sys.argv else 3
    jobs, made = Queue(4), Queue(); team = [Process(target=light_frames, args=(jobs, made)) for _ in range(crew)]
    for p in team: p.start()
    paint_and_film(jobs)
    for _ in team: jobs.put(None)
    for p in team: p.join()
    print('frames', made.qsize() if sys.platform != 'darwin' else len(list((W / ('half' if HALF else 'frames')).glob('*.jpg'))))
