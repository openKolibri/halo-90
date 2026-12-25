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
from scipy.interpolate import CubicSpline
from PIL import Image, ImageDraw, ImageFont
from scipy.ndimage import distance_transform_edt, gaussian_filter as blur, gaussian_filter1d as blur1, map_coordinates
HERE = Path(__file__).parent; sys.path.insert(0, str(HERE))
W = Path(sys.argv[1]); HALF = '--half' in sys.argv
ONLY = [f for v in sys.argv[sys.argv.index('--frames') + 1].split(',') for f in range(int(v.split('-')[0]), int(v.split('-')[-1]) + 1)] if '--frames' in sys.argv else None
GRAIN = float(sys.argv[sys.argv.index('--grain') + 1]) if '--grain' in sys.argv else 2.                 # canvas pixels to a pixel of the sitter
# HALO_FILM names a .json for another shape or camera: size, start and last (width of the picture, sitter px, and where in it the ring hangs), mid (where, when all of it is seen), card (its top), ink ('dark' on bare cloth), slow (how much longer the broad strokes take, so that no dark one lands at a blow)
SHOT = json.loads(Path(__import__('os').environ['HALO_FILM']).read_text()) if 'HALO_FILM' in __import__('os').environ else {}
OW, OH = (q // 2 if HALF else q for q in SHOT.get('size', (1080, 1920))); TALL = OH / OW
FPS, BEAT = 30, 60 / 128
X0, Y0 = map(int, __import__('os').environ.get('HALO_CANVAS', '330,290').split(',')[:2])
LAST = tuple(map(float, __import__('os').environ.get('HALO_LAST', '1360,.6838,.5844').split(',')))            # the last picture: its width, and where in it the ring hangs
N = 450 if not (W / 'beat.wav').exists() else round(__import__('wave').open(str(W / 'beat.wav')).getnframes() / 1600); K = float((W / 'chord.txt').read_text()) / 12.7 if (W / 'chord.txt').exists() else N / 450      # as long as the music. What is timed below was timed for a last chord at 12.7 s: the picture is finished soon after it
RING, HOLE, TURN = np.array([1309.9, 1713.2]), (1309, 1526), np.radians(25)     # the ring's middle, sitter px; 6 px = 1 mm
RED, EYE = np.array([1., .024, .012], 'f4'), np.array([1., .05, .02], 'f4')
EYES = json.loads((W / 'eyes.json').read_text()) if (W / 'eyes.json').exists() else []          # eyes that shine: x, y, radius in the sitter's px
smooth = lambda a, b, t: (lambda s: s * s * (3 - 2 * s))(np.clip((t - a) / (b - a), 0, 1))

PACED = (W / 'beats.json').exists()                                             # music that changes its pace brings its beats along
BEATS = np.array(json.loads((W / 'beats.json').read_text())) if PACED else np.arange(0, 16, BEAT)
clock = CubicSpline(BEATS, np.arange(len(BEATS)))                               # beats since the start; its slope is the music's pace

CLOSE = PACED and (W / 'passes' / 'macro').exists()                             # the film that opens on a quarter of the ring; needs scene.py's macro passes
START, FULL = SHOT.get('start', [62.])[0], 430.                                                         # width of the first picture, and the width that shows the whole ring, sitter px
ANGLES = -46, 25, -13                                                           # degrees at the start: to the side, from below, and rolled
GAP = 45.                                                                       # how far the cloth hangs behind the ring while we look from the side

def lean(t):
    """How much of the opening's slant is left: 1 at the start, 0 before the whole ring is in view."""
    return 0. if not CLOSE else float(1 - smooth(np.log(START * 1.25), np.log(FULL * .86), np.log(camera(t)[2])))
def view(t):
    """The camera of the slanted opening: its eye, its right, down and forward, and how far the ring's plane is. It draws back and its view gets flat as the slant goes."""
    x, y, w = camera(t); s = lean(t); far = 2.4 * w / max(s, .012); yaw, pitch, roll = np.radians(np.array(ANGLES) * s)
    a = np.array([[np.cos(roll), -np.sin(roll), 0], [np.sin(roll), np.cos(roll), 0], [0, 0, 1]]); b = np.array([[1, 0, 0], [0, np.cos(pitch), -np.sin(pitch)], [0, np.sin(pitch), np.cos(pitch)]]); c = np.array([[np.cos(yaw), 0, np.sin(yaw)], [0, 1, 0], [-np.sin(yaw), 0, np.cos(yaw)]]); m = c @ b @ a
    return np.array([x + w / 2, y + w * TALL / 2, 0]) - far * m[:, 2], m, far, w
IRIS = 1.2                                                                      # sitter px across: what lies before or behind the ring is a little soft
def ground_of(t, depth=0., n=1):
    """The place on the canvas, sitter px, behind every n-th pixel, looked at from the side; depth: how far that plane lies behind the ring."""
    eye, m, far, w = view(t); s = lean(t)
    u, v = np.meshgrid(((np.arange(0, OW, n) + n / 2) / OW - .5) * w, ((np.arange(0, OH, n) + n / 2) - OH / 2) / OW * w); d = u[:, :, None] * m[:, 0] + v[:, :, None] * m[:, 1] + far * m[:, 2]
    k = (depth * s - eye[2]) / d[:, :, 2]; return (eye[0] + k * d[:, :, 0]).astype('f4'), (eye[1] + k * d[:, :, 1]).astype('f4'), k.astype('f4')

def camera(t):
    """Left, top and width of the picture on the canvas."""
    if PACED: e = float(np.clip(clock(t) / clock(N / FPS), 0, 1))             # the same enlargement in every beat: the zoom's speed is in proportion to the pace
    else: s = np.clip(t / 13.1, 0, 1); e = .5 - .5 * np.cos(np.pi * s); e = .82 * e + .18 * s * (2 - s)
    if SHOT:                                                                    # one even draw-back; the ring wanders from its first place to the last
        (a, *p), (b, *r) = SHOT['start'], SHOT['last']; w = a * (b / a) ** e; u, v = smooth(np.log(a), np.log(FULL), np.log(w)), smooth(np.log(FULL), np.log(b), np.log(w))
        at = (np.array(p) * (1 - u) + np.array(SHOT['mid']) * u) * (1 - v) + np.array(r) * v; return RING[0] - at[0] * w, RING[1] - at[1] * w * TALL, w
    if CLOSE:
        w = START * (1360 / START) ** e; q = np.log(w / START) / np.log(FULL / START)
        if q < 1: q = smooth(0, 1, q); at = np.array([-.13, .065]) * (1 - q) + np.array([.5, .49]) * q; return RING[0] - at[0] * w, RING[1] - at[1] * w * 16 / 9, w
        e = smooth(0, 1, np.log(w / FULL) / np.log(1360 / FULL)); w *= (LAST[0] / 1360) ** e
    else: w = 430 * (1360 / 430) ** e
    at = np.array([.5, .49]) * (1 - e) + np.array(LAST[1:]) * e
    return RING[0] - at[0] * w, RING[1] - at[1] * w * 16 / 9, w

# ---------------------------------------------------------------- when each stroke is made
# stage: when it starts beside the earring, and when it ends at the far side of the canvas
STAGES = {'gesso': (-.12, 1.9), 'wash': (.9, 3.4), 'drawing': (1.9, 5.6), 210: (2.7, 6.9), 120: (3.6, 8.1), 68: (4.7, 9.3), 38: (5.9, 10.5), 21: (7.1, 11.5), 12: (8.3, 12.2), 8: (9.3, 12.6), 'last': (10.0, 13.15)}

if EYES: STAGES |= {12: (8.0, 11.3), 8: (9.0, 11.7), 'last': (11.05, 13.15)}               # the last strokes start with the eyes, after the small brushes have left them

if CLOSE: STAGES |= {'gesso': (1.3, 3.6), 'wash': (2.5, 4.9), 'drawing': (3.2, 6.2), 210: (3.9, 7.5), 120: (4.6, 8.5), 68: (5.4, 9.4)}      # first the bare cloth, for a good second
STAGES |= {'badger': (10.2, 13.3), 'flesh': (10.9, 13.9), 'glaze': (10.6, 13.0)}                 # Vermeer's: skin blended, then touched again; the glaze over the dark

def schedule(strokes):
    g = np.random.default_rng(7); per = {}
    for i, s in enumerate(strokes): per.setdefault(s['stage'], []).append(i)
    when = np.zeros(len(strokes)); lasts = np.zeros(len(strokes))
    for stage, ids in per.items():
        a, b = (q * K for q in STAGES[stage])
        mid = np.array([strokes[i]['path'].mean(0) for i in ids]); d = np.clip(np.hypot(*(mid - RING).T) / 1250, 0, 1)
        t = a + (b - a) * (np.linspace(0, 1, len(ids)) if stage == 'last' else d)
        t = t + (g.normal(0, {'wash': .30, 210: .25}.get(stage, .10) if CLOSE else .10, len(ids)) if stage != 'last' else 0)
        if CLOSE and stage == 210: t = t + K * g.uniform(-.62, .55, len(ids)) * np.exp(-(d / .3) ** 2); a -= .62 * K          # those the close-up shows, over a good second
        when[ids] = np.clip(t, a, 13.12 * K)
    beats = BEATS
    n = np.clip(np.searchsorted(beats, when, 'right') - 1, 0, len(beats) - 2); f = np.clip((when - beats[n]) / (beats[n + 1] - beats[n]), 0, 1); even = np.array([CLOSE and s['stage'] in ('wash', 210) for s in strokes]); when = np.where((when > 0) & ~even, beats[n] + f ** 1.6 * (beats[n + 1] - beats[n]), when)          # more strokes land with the kick than before it; but the dark ones over the white ground come evenly, or the picture's light would jump
    for i, s in enumerate(strokes): long = np.hypot(*np.diff(s['path'], axis=0).T).sum(); lasts[i] = np.clip(.07 + long / 1500, .07, .42) * (SHOT.get('slow', 1) if s['stage'] == 210 else 1)
    return when, lasts

def paint_and_film(jobs):
    import oils
    strokes = pickle.load(open(W / 'strokes.pickle', 'rb')); when, lasts = schedule(strokes)
    window = None
    if '--window' in sys.argv:                                                      # only the piece of canvas that these frames show, for a finer grain
        g = [ground_of(f / FPS, GAP, 60) for f in ONLY]; g += [(np.array([x, x + w]), np.array([y, y + w * TALL]), 0) for x, y, w in (camera(f / FPS)[:3] for f in ONLY)]; window = (min(a.min() for a, *_ in g) - 12, min(b.min() for _, b, _ in g) - 12, max(a.max() for a, *_ in g) + 12, max(b.max() for _, b, _ in g) + 12); print('window', np.round(window), flush=True)
    c = oils.Oils(1. if HALF and not window else GRAIN, window); k = c.k; order = np.argsort(when, kind='stable'); at, live, start = 0, [], time.time()
    for f in range(N):
        now = (f + 1) / FPS; x, y, w = camera(f / FPS); box = (x - 60 - w * lean(f / FPS), y - 60 - w * lean(f / FPS), x + w * (1 + lean(f / FPS)) + 60, y + w * (TALL + lean(f / FPS)) + 60)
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
        if lean(f / FPS) > 0:                                                               # looked at from the side
            XX, YY, _ = ground_of(f / FPS, GAP); vv, uu = (YY - c.corner[1]) * k - .5, (XX - c.corner[0]) * k - .5; a, b, e, g = max(int(uu.min()) - 2, 0), max(int(vv.min()) - 2, 0), int(uu.max()) + 3, int(vv.max()) + 3; win = np.s_[b:g, a:e]; cc = [vv - b, uu - a]
            see = lambda z: map_coordinates(z, cc, order=1, mode='nearest', output='f4')
            jobs.put((f, np.dstack([(np.clip(see(c.paint[win][:, :, q]), 0, 1) * 255 + .5).astype('u1') for q in range(3)]), see(c.height[win] + c.weave[win] * (.08 + .34 * c.bare[win])).astype('f2'), see(1 - c.bare[win]).astype('f2'))); continue
        q = ((x - c.corner[0]) * k, (y - c.corner[1]) * k, (x - c.corner[0] + w) * k, (y - c.corner[1] + w * TALL) * k); a, b, e, g = int(q[0]) - 8, int(q[1]) - 8, int(q[2]) + 9, int(q[3]) + 9
        a, b = max(a, 0), max(b, 0); win = np.s_[b:g, a:e]; inner = (q[0] - a, q[1] - b, q[2] - a, q[3] - b)
        im = Image.fromarray((np.clip(c.paint[win], 0, 1) * 255 + .5).astype('u1')).resize((OW, OH), Image.HAMMING, box=inner)
        h = c.height[win] + c.weave[win] * ((.08 + .34 * c.bare[win]) if CLOSE else (.10 + .55 * c.bare[win]))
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
    def at(self, XX, YY, per):
        """The same for any places XX, YY on the canvas, `per` sitter px to a pixel."""
        i = int(np.clip(np.round(np.log2(max(per * self.k, 1))), 0, len(self.p) - 1)); m = self.p[i]; s = self.k / 2 ** i; cc = [(YY - self.c[1]) * s - .5, (XX - self.c[0]) * s - .5]
        return np.dstack([map_coordinates(m[:, :, q], cc, order=1, mode='constant', cval=self.out) for q in range(m.shape[2])])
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
        self.last, self.end = None, max([f for f in range(N) if lean(f / FPS) > 0], default=-1)
        if (z := W / f'passes/film/{self.end:04d}.npz').exists(): x, y, w = camera(self.end / FPS); self.last = Layer((x, y), w, np.load(z)['lamps'].astype('f4'))
        if (z := W / 'passes/film/last.npz').exists(): m = .15 * w; self.last = Layer((x - m, y - m), w + 2 * m, np.load(z)['lamps'].astype('f4'))          # the same view, 1.3 times as wide, where the picture's edge would cut the wire
        self.fine = None
        if CLOSE:
            load_ = lambda n: np.load(W / f'passes/macro/ad-macro-{n}-earring.npy').astype('f4'); fl, fd = load_('lamps'), load_('leds')[:, :, :3].mean(2) / 30.; k = 12.; corner = 1210, 1600
            yy, xx = np.mgrid[:fd.shape[0], :fd.shape[1]].astype('f4'); x, y = ((xx + .5) / k + corner[0] - RING[0]) / 6, -((yy + .5) / k + corner[1] - RING[1]) / 6; x = (x - 1.2 * np.sin(TURN)) / np.cos(TURN); r = np.hypot(x, y)
            self.fine = dict(body=Layer(corner, 200, fl), leds=Layer(corner, 200, fd), own=fd, which=((np.degrees(np.arctan2(y, x)) + 90) / 4) % 90, isled=np.clip((r - 9.9) / .5, 0, 1) * np.clip((12.3 - r) / .4, 0, 1))
        for layer, corner, k in ((self.own, (1170, 1490), 4.), (self.lit, (1040, 1390), 2.)):
            yy, xx = np.mgrid[:layer.shape[0], :layer.shape[1]]; x, y = ((xx + .5) / k + corner[0] - RING[0]) / 6, -((yy + .5) / k + corner[1] - RING[1]) / 6
            x = (x - 1.2 * np.sin(TURN)) / np.cos(TURN) if k == 4 else x / np.cos(TURN)
            i = ((np.degrees(np.arctan2(y, x)) + 90) / 4) % 90; r = np.hypot(x, y)
            if k == 4: self.which, self.isled = i, np.clip((r - 9.9) / .5, 0, 1) * np.clip((12.3 - r) / .4, 0, 1)
            else: self.where, self.off = i, np.clip(r / 11, 0, 1)
    def drive(self, f):
        if not hasattr(self, 'calm'): self.calm, self.loud = np.percentile(self.d.sum(1), (15, 95))
        """Dim every LED to what the firmware did in this frame."""
        d = self.d[f]; soft = blur1(d, 2., mode='wrap'); wide = blur1(d, 7., mode='wrap'); at = lambda v, i: np.interp(i, np.arange(91), np.r_[v, v[:1]]).astype('f4')
        sharp = d[np.round(self.which).astype(int) % 90].astype('f4')
        self.leds.set(self.own * (self.isled * sharp + (1 - self.isled) * at(soft, self.which)))
        self.now = d
        if self.fine and camera(f / FPS)[2] < 1.6 * FULL: q = self.fine; q['leds'].set(q['own'] * (q['isled'] * d[np.round(q['which']).astype(int) % 90].astype('f4') + (1 - q['isled']) * at(soft, q['which'])))
        self.near.set(self.lit * (self.off * at(wide, self.where) + (1 - self.off) * d.mean())); return float(d.sum())

    def ring(self, XX, YY, per):
        """The earring and its LEDs at places on the ring's plane: from the large render where that has it."""
        out = [self.body.at(XX, YY, per), self.leds.at(XX, YY, per)]
        if self.fine:
            m = (np.clip(np.minimum(XX - 1212, 1408 - XX) / 8, 0, 1) * np.clip(np.minimum(YY - 1602, 1818 - YY) / 8, 0, 1))[:, :, None]; out = [a * (1 - m) + self.fine[n].at(XX, YY, per) * m for a, n in zip(out, ('body', 'leds'))]
        return out

    def spill(self, cam, depth=85., n=12, places=None):
        """Red light on the cloth `depth` px behind the LEDs, from each of the 90 as bright as it is now."""
        x, y, w = cam; gw, gh = OW // n, OH // n; per = w / gw
        xx, yy = np.meshgrid(x + (np.arange(gw) + .5) * per, y + (np.arange(gh) + .5) * per); xx, yy = places or (xx, yy); out = np.zeros((gh, gw))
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
        if key not in made: made[key] = ImageFont.truetype(str(HERE.parent / 'type' / f"IBMPlexMono-{'Regular' if face == 'Light' else face}.ttf"), round(size * self.s))
        return made[key]
    def line(self, *p, a=.85, w=1.9): self.d.line([(x * self.s, y * self.s) for x, y in p], fill=int(255 * a), width=round(w * self.s), joint='curve')
    def dot(self, x, y, r=4): s = self.s; self.d.ellipse([(x - r) * s, (y - r) * s, (x + r) * s, (y + r) * s], fill=255)
    def text(self, x, y, t, size=25, face='Medium', a=1., track=.05):
        f = self.font(size, face); u = x * self.s
        if face == 'Light':                                                              # Regular, with the same thin layer taken off all round every letter
            big = 6; q = ImageFont.truetype(f.path, round(size * self.s * big)); m = Image.new('L', (int((q.getlength(t) + len(t) * track * q.size) + q.size), int(q.size * 1.6))); d, at = ImageDraw.Draw(m), q.size * .25
            for c in t: d.text((at, q.size * 1.2), c, font=q, fill=255, anchor='ls'); at += q.getlength(c) + track * q.size
            m = Image.fromarray((np.clip(distance_transform_edt(np.asarray(m) > 127) - .0165 * q.size, 0, 1) * 255).astype('u1')).resize((m.width // big, m.height // big), Image.BOX)
            v = np.asarray(m, 'f4') * a; self.im.paste(255, (round(u - f.size * .25), round(y * self.s - f.size * 1.2)), Image.fromarray(v.astype('u1'))); return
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
    """The end sign as a picture to lay over the film: bird and name in line in a thin box, on a little shade. The lines of card.txt go under it."""
    ink = Ink(); name = Image.open(HERE / 'halo-90-thin.png'); name = name.crop(name.getchannel('A').getbbox())
    card = (W / 'card.txt').read_text().strip().split('\n') if (W / 'card.txt').exists() else []
    if card:                                                                    # the bird on the right; under the name, in the same box, the shop in thin type
        style = sys.argv[sys.argv.index('--card') + 1] if '--card' in sys.argv else 'box'
        ink = Ink(); name = Image.open(HERE / 'halo-90-thin.png'); name = name.crop(name.getchannel('A').getbbox()); x, y, w, h, side = 200, SHOT.get('card', 1452), 680, 124, 124; mid = x + w - side; low = 50 * (style == 'box'); wide = mid - x - 2 * 40; bird = 80
        long = lambda t, size, track: sum(ink.font(size, 'Light').getlength(c) for c in t) / ink.s + (len(t) - 1) * track * size
        ink.line((x, y), (x + w, y), (x + w, y + h + low), (x, y + h + low), (x, y), (x + w, y), a=.92, w=1.6); ink.line((mid, y), (mid, y + h), a=.92, w=1.6)
        ink.art(name, x + 40, y + (h - wide * name.height / name.width) / 2, wide); ink.art('../kolibri-bird.png', mid + (side - bird) / 2, y + (h - bird * 870 / 900) / 2, bird)
        if style == 'box':
            ink.line((x, y + h), (x + w, y + h), a=.92, w=1.6); t = y + h + 33; ink.text(x + 20, t, card[0], 23, 'Light', 1., .02); ink.text(x + w - 20 - long(card[1], 23, .02), t, card[1], 23, 'Light', 1., .02)
            if len(card) > 2: ink.text(x + (w - long(card[2], 17, .10)) / 2, y + h + low + 34, card[2], 17, 'Light', .85, .10)
        else:
            for q, t in enumerate(card): ink.text(x, y + h + 38 + 31 * q, t, 23 if q < 2 else 18, 'Light', 1. if q < 2 else .85, .02 if q < 2 else .06)
    else:
        ink = Ink(); name = Image.open(HERE / 'halo-90-thin.png'); name = name.crop(name.getchannel('A').getbbox())
        x, y, w, h, bird, pad = 162, 1500, 756, 144, 92, 42; mid = x + 2 * pad + bird; wide = w - (mid - x) - 2 * 46
        ink.line((x, y), (x + w, y), (x + w, y + h), (x, y + h), (x, y), (x + w, y), a=.92, w=1.8); ink.line((mid, y), (mid, y + h), a=.92, w=1.8)
        ink.art('../kolibri-bird.png', x + pad, y + (h - bird * 870 / 900) / 2, bird); ink.art(name, mid + 46, y + (h - wide * name.height / name.width) / 2, wide)
    white = ink.done()[:, :, 0]; yy, xx = np.mgrid[:OH, :OW] * 1080 / OW
    mid = y + h / 2 + 30 * bool(card); shade = .55 * np.exp(-((yy - mid) / (190 if card else 150)) ** 4 - ((xx - 540) / 520) ** 6); a = white + shade * (1 - white)
    dark = SHOT.get('ink') == 'dark'; a = white if dark else a
    rgb = (np.array([26, 23, 20], 'f4') / 255 if dark else WHITE)[None, None] * ((white > 0) if dark else white / np.maximum(a, 1e-4))[:, :, None]
    Image.fromarray((np.dstack([rgb, a]) * 255 + .5).astype('u1'), 'RGBA').save(file)

def light_frames(jobs, made):
    L = Light(); yy, xx = np.mgrid[:OH, :OW].astype('f4'); fall = 1080 / OW
    while (job := jobs.get()) is not None:
        f, paint, h, wet = job; t = f / FPS; cam = camera(t); x, y, w = cam; h, wet = h.astype('f4'), wet.astype('f4')[:, :, None]
        total = L.drive(f); side = lean(t); per = w / OW
        if CLOSE and w < 1.5 * FULL:
            XX, YY, away = ground_of(t, GAP); near, shadow, spill = L.near.at(XX, YY, per), L.shadow.at(XX, YY, per), L.spill(cam, places=ground_of(t, GAP, 12)[:2]); shot = W / f'passes/film/{f:04d}.npz'
            if side > 0 and shot.exists(): z = np.load(shot); body, own = z['lamps'].astype('f4'), z['leds'].astype('f4')[:, :, None] / 30. * (1 - .096 * smooth(L.end - 45, L.end, f))      # the ring itself, filmed by scene.py from where the camera is
            else: assert not side or HALF or '--rough' in sys.argv, f'frame {f} has no film of the ring'; body, own = L.ring(*ground_of(t)[:2], per)
        else: XX, YY = xx * per + x, yy * per + y; body, own, near, shadow, spill = L.body.see(cam), L.leds.see(cam), L.near.see(cam), L.shadow.see(cam), L.spill(cam)
        if L.last and L.end < f < L.end + 30: v = 1 - smooth(L.end, L.end + 30, f); body = body * (1 - v) + L.last.see(cam) * v          # the wire goes behind the ear little by little
        # the slope of the paint: how the lamp, up to the left, and the LEDs catch its ridges
        per = w / OW; gy, gx = np.gradient(blur(h, .45)); gx, gy = gx / per * 1.15, gy / per * 1.15
        far = max(0., (w - 430) / 930); lamp = np.clip(1 + (1.25 - .50 * far) * (gx + gy) * ((1 + .5 * (1 - wet[:, :, 0])) if CLOSE else 1), .30, 1.95)[:, :, None]
        dx, dy = XX - RING[0], YY - RING[1]; r = np.sqrt(dx * dx + dy * dy) + 12
        rake = np.clip(1 + 1.5 * (gx * dx + gy * dy) / r, .2, 2.6)[:, :, None]
        shine = np.exp(-((gx - .36) ** 2 + (gy - .36) ** 2) / (2 * .15 ** 2))[:, :, None]
        dawn = smooth(.6, 5.8, t / K) if PACED else smooth(1.2, 7.5, t); room = (.95 + .20 * dawn if CLOSE else .23 + .92 * dawn); pool = np.exp(-(r / (430 + 2600 * dawn)) ** 2)[:, :, None]          # the lamp opens up with the camera
        ease = np.exp(np.interp(f, (92, 121, 133, 146, 205), np.log((1, .70, 1.15, 1.5, 1)))) if CLOSE else 1             # the lamp goes down before the dark paint comes and up on it, as an eye would adapt
        p = INV[paint]; seen = ease * room * pool * shadow * lamp * ((1 + .95 * (1 - wet)) if CLOSE else 1)                    # bare bleached cloth throws back far more light than paint
        base = p + .05 * np.minimum(p.mean(2, keepdims=True) / .1, 1) + .010
        led = .13 * (1 + .9 * far); alpha = np.clip(body[:, :, 3:], 0, 1)
        col = (led * 30) * RED
        c = p * seen + .045 * shine * wet * room * pool * shadow + (1 - (.50 * (1 - wet) if CLOSE else 0)) * base * rake * (near * col * 1.5 + spill * (.10 + .05 * far) * ((1 - .72 * (1 - wet)) if CLOSE else 1) * np.array([1., .045, .022], 'f4'))
        if side > .02:                                                                       # the cloth lies behind the ring: a little out of focus, more so where it falls away
            soft = IRIS * side * np.abs(1 - 1 / away) * OW / w; two = [np.dstack([blur(c[:, :, q], v) for q in range(3)]) for v in (2. * OW / 1080, 6. * OW / 1080)]; v = (soft / 3.6 / (OW / 1080))[:, :, None]
            c = np.where(v < 2, c + (two[0] - c) * np.clip(v / 2, 0, 1), two[0] + (two[1] - two[0]) * np.clip((v - 2) / 4, 0, 1))
        c = c * (1 - alpha) + 1.6 * (.55 + .45 * room) * body[:, :, :3] + own * col
        s = OW / 4; g = np.asarray(Image.fromarray(own[:, :, 0]).resize((OW // 4, OH // 4), Image.BOX)) * led * 30
        halo = .55 * blur(g, .0035 * s * 430 / max(w, 240) * 2) + .30 * blur(g, .014 * s * 430 / max(w, 240) * 2) + .15 * blur(g, .05 * s * 430 / max(w, 240) * 2)
        c = c + (.5 + .5 * far) * np.asarray(Image.fromarray(halo).resize((OW, OH), Image.BILINEAR))[:, :, None] * RED
        if EYES:                                                                             # they wake when they are painted, and beat with the ring
            beat = smooth(11.15, 11.9, t / K) * (.30 + 1.0 * np.clip((total - L.calm) / (L.loud - L.calm), 0, 1.2))
            for ex, ey, er in EYES: far_ = np.hypot(xx * per + x - ex, yy * per + y - ey) / er; c = c + beat * (.55 * np.exp(-far_ ** 4) + .20 * np.exp(-far_ / 1.1) + .05 * np.exp(-far_ / 3.6))[:, :, None] * EYE
        out = curve(np.maximum(c, 0)); edge = ((xx / OW - .5) ** 2 + (yy / OH - .5) ** 2 * .8)[:, :, None]; out = out * (1 - .55 * edge)
        a = smooth(425, 480, w) * (1 - smooth(600, 780, w)) if CLOSE else 1 - (smooth(1.4, 3.6, t) if PACED else smooth(1.6, 4.3, t))
        if a: ink = labels(cam) * a; out = out * (1 - .72 * a * np.asarray(blur(ink[:, :, 0], 9 / fall))[:, :, None].clip(0, 1)); out = out + (WHITE - out) * ink
        out += np.random.default_rng(f).normal(0, .009, (OH, OW, 1)) * (1 - .6 * out)
        Image.fromarray((np.clip(out, 0, 1) * 255 + .5).astype('u1')).save(W / ('half' if HALF else 'frames') / f'{f:04d}.jpg', quality=97, subsampling=0); made.put(f)

def views(file, samples=48):
    """What Blender needs to film the ring itself in the slanted frames: scene.py -- folder --film=file."""
    d = np.clip(np.array(json.load(open(W / 'diodes.json'))), 0, 1); d = .68 * d + .32 * np.r_[d[:1], d[:-1]]; out = []
    for f in (ONLY or range(N)):
        if lean(f / FPS) <= 0: continue
        eye, m, far, w = view(f / FPS); out.append(dict(frame=int(f), eye=eye.tolist(), axes=m.T.tolist(), far=float(far), wide=float(w), iris=IRIS * lean(f / FPS), leds=d[f].round(4).tolist()))
    Path(file).write_text(json.dumps(dict(size=[OW, OH], samples=samples, frames=out))); print(len(out), 'views')

if __name__ == '__main__' and '--views' in sys.argv: views(sys.argv[sys.argv.index('--views') + 1])
elif __name__ == '__main__' and '--sign' in sys.argv: sign(W / 'sign.png')
elif __name__ == '__main__':
    (W / ('half' if HALF else 'frames')).mkdir(exist_ok=True); crew = int(sys.argv[sys.argv.index('--crew') + 1]) if '--crew' in sys.argv else 3
    jobs, made = Queue(4), Queue(); team = [Process(target=light_frames, args=(jobs, made)) for _ in range(crew)]
    for p in team: p.start()
    paint_and_film(jobs)
    for _ in team: jobs.put(None)
    for p in team: p.join()
    print('frames', made.qsize() if sys.platform != 'darwin' else len(list((W / ('half' if HALF else 'frames')).glob('*.jpg'))))
