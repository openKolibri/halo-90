#!/usr/bin/env python3
"""Oil paint on gessoed cotton for the reel. First it works out the painting, then reel.py paints it again on film.

    oils.py sitter.png strokes.pickle        the plan: every pull of the brush, in order, in the sitter's px

The composition, the brush directions and the last strokes are those of ../paint.py. New here are the cloth, the gesso, the
umber wash and drawing under the paint, and a different brush for each stage.
"""
import sys, pickle, time
from pathlib import Path
import numpy as np
from PIL import Image
from scipy.ndimage import gaussian_filter as blur
sys.path.insert(0, str(Path(__file__).parents[1]))
import paint as P
X0, Y0, X1, Y1 = P.X0, P.Y0, P.X1, P.Y1

#            body: how much it fills the weave; hairs: how much its bristles show; lift: how thick it lies
BRUSHES = {'gesso': dict(body=.30, hairs=.55, lift=.42), 'wash': dict(body=.03, hairs=.9, lift=.02), 'liner': dict(body=.05, hairs=.3, lift=.06), 'flat': dict(body=.40, hairs=1., lift=1.),
           'filbert': dict(body=.42, hairs=.9, lift=1.05), 'round': dict(body=.35, hairs=.5, lift=.9), 'fan': dict(body=.22, hairs=1.3, lift=.9), 'knife': dict(body=.75, hairs=.12, lift=1.35),
           'sable': dict(body=.34, hairs=.16, lift=.20), 'glaze': dict(body=.10, hairs=.25, lift=.05), 'dab': dict(body=.6, hairs=.1, lift=1.1), 'badger': dict(body=0, hairs=0, lift=0)}          # soft hair, that melts its edges; a thin clear coat; a dot of thick light; a dry brush that only blends

def cloth(h, w, scale, pitch=6., corner=None):
    """Bleached cotton canvas in plain weave, a thread to the millimetre, plump and close. Returns how high the threads lie, 0 to 1, and how much
    light each place gets: dark between the threads, with the twist of the yarn, its fibres, thick places and stray hairs. What lies
    where depends on the place on the canvas only, so any piece of it can be made at any size."""
    x0, y0 = corner or (X0, Y0); p = pitch * scale; r = np.random.default_rng(12)
    def drift(soft, amount, n=512):                                                          # a slow wander, the same for every scale: a table over the whole canvas
        t = blur(r.normal(size=(n, n)), soft, mode='wrap'); t = (t / t.std() * amount).astype('f4')
        return lambda a, b: sample(t, a, b)
    def sample(t, a, b):
        n = t.shape[0]; ia, ib = np.floor(a), np.floor(b); fa, fb = a - ia, b - ib; ia, ib = ia.astype('i4') % n, ib.astype('i4') % n; ja, jb = (ia + 1) % n, (ib + 1) % n
        fa, fb = fa * fa * (3 - 2 * fa), fb * fb * (3 - 2 * fb); return (t[ia, ib] * (1 - fa) + t[ja, ib] * fa) * (1 - fb) + (t[ia, jb] * (1 - fa) + t[ja, jb] * fa) * fb
    wander = drift(3, .16), drift(3, .16); thick = r.normal(size=(2, 1024)).astype('f4') * .022; slub = [blur(r.normal(size=(1024, 256)), (0, 1.5)).astype('f4') for _ in (0, 1)]
    slub = [q / q.std() * .028 for q in slub]; tone = r.normal(size=(2, 1024)).astype('f4') * .018; fibre = blur(r.normal(size=(1024, 1024)), .6, mode='wrap').astype('f4'); fibre /= fibre.std()
    height, light = np.empty((h, w), 'f4'), np.empty((h, w), 'f4')
    for top in range(0, h, 512):
        yy, xx = np.mgrid[top:min(h, top + 512), 0:w].astype('f4'); X, Y = (xx + .5) / scale + x0, (yy + .5) / scale + y0
        u, v = X / pitch + wander[0](Y / 26, X / 60), Y / pitch + wander[1](X / 26, Y / 60); i, j = np.floor(u).astype('i4'), np.floor(v).astype('i4'); fu, fv = u - i - .5, v - j - .5
        over = np.where((i + j) % 2, 1., -1.).astype('f4'); best = None
        for q, (n, across, along, way) in enumerate(((i, fu, v, over * np.cos(np.pi * fv)), (j, fv, u, -over * np.cos(np.pi * fu)))):
            a = (along * 3) % 256; k = np.floor(a).astype('i4'); f = a - k; fat = .505 + thick[q][n % 1024] + slub[q][n % 1024, k % 256] * (1 - f) + slub[q][n % 1024, (k + 1) % 256] * f
            c = across / fat; body = np.clip(1 - np.abs(c) ** 2.1, 0, 1) ** .5; high = body * (.50 + .50 * way)
            turn = np.arcsin(np.clip(c, -1, 1)) / np.pi; ply = turn * 2.7 + along * .16 + n * .37                                       # four plies laid round each other
            groove = np.abs(ply * 1.5 % 1 - .5) * 2; twist = np.clip(1 - groove * 1.15, 0, 1) ** 2
            hair = .7 * sample(fibre, turn * 60 + along * 7 + n * 17.3, along * 3.1 - turn * 3 + n * 5.1) + .5 * sample(fibre, turn * 97 - along * 3 + n * 7.7, along * 11.3 + n * 3.1)      # single fibres, at the ply's slant, and others across them: cotton is matt
            high = high - 0.075 * twist * body + .012 * hair * body; lit = (.55 + .45 * body ** .8) * (.80 + .20 * way) * (1 - .20 * twist) * (1 + .034 * hair + tone[q][n % 1024])
            if best is None: best, shade = high, lit
            else: m = high > best; best = np.where(m, high, best); shade = np.where(m, lit, shade)
        height[top:top + 512], light[top:top + 512] = np.clip(best, 0, 1.1), shade
    if scale >= 3:                                                                        # fluff that stands off the cloth
        from PIL import ImageDraw
        g = np.random.default_rng(77); im = Image.new('L', (w, h)); d = ImageDraw.Draw(im)
        for _ in range(26000):
            a = g.uniform(0, 6.28); q = np.array([g.uniform(X0, X1), g.uniform(Y0, Y1)]); pts = [q]
            for _ in range(9): a += g.normal(0, .42); q = q + np.array([np.cos(a), np.sin(a)]) * g.uniform(.5, 1.5); pts.append(q)
            pts = (np.array(pts) - (x0, y0)) * scale; lo, hi = pts.min(0), pts.max(0)
            if hi[0] < 0 or hi[1] < 0 or lo[0] > w or lo[1] > h: continue
            d.line([tuple(t) for t in pts], fill=int(g.uniform(110, 235)), width=max(1, round(.09 * scale)), joint='curve')
        m = blur(np.asarray(im, 'f4') / 255, .05 * scale); shadow = np.roll(blur(m, .16 * scale), (round(.35 * scale), round(.35 * scale)), (0, 1)); light *= 1 - .28 * shadow; light += (1.02 - light) * m * .75; height += .16 * m
    if p < 8: height = blur(height, .10 * p)
    return height, light

class Oils:
    """The canvas. `stroke` paints at once; `load` and `pull` lay the same stroke down bit by bit."""
    def __init__(self, scale, window=None):
        """window: left, top, right, bottom in the sitter's px, for a close look at a part of the canvas."""
        a, b, c, d = window or (X0, Y0, X1, Y1); self.corner = a, b; self.k = scale; self.h, self.w = int((d - b) * scale), int((c - a) * scale)
        self.weave, shade = cloth(self.h, self.w, scale, corner=self.corner)
        self.paint = (np.array((.985, .978, .955), 'f4') * shade[:, :, None]).astype('f4')                # bleached: nearly white, a breath of warmth
        self.height = np.zeros((self.h, self.w), 'f4'); self.bare = np.ones((self.h, self.w), 'f4')
        self.brush, self.log, self.count = 'flat', [], 0

    def tool(self, width):
        """Which brush this stage of the work takes."""
        b = self.brush
        if isinstance(b, str): return b
        return 'flat' if b > 100 else 'filbert' if b > 15 else 'round'

    def stroke(self, path, width, colour, load=1., dry=.25, opacity=1., tool=None):
        s = dict(path=np.array(path, 'f4'), width=float(width), colour=np.array(colour, 'f4'), load=float(load), dry=float(dry), opacity=float(opacity), tool=tool or self.tool(width), stage=self.brush, seed=len(self.log))
        self.log.append(s); self.count += 1
        a = self.load(s)
        if a: self.pull(a, 1e9)

    def load(self, s):
        """Work out where a stroke will lie and what it leaves, but put nothing down."""
        k, kind, B = self.k, s['tool'], BRUSHES[s['tool']]; g = np.random.default_rng(s['seed'] + 1000)
        q = (s['path'].astype(float) - self.corner) * k; r = max(s['width'] * k / 2, .8)
        d = np.diff(q, axis=0); l = np.hypot(*d.T); keep = l > .01; d, l, p = d[keep], l[keep], q[:-1][keep]
        if not len(l): return None
        x0, y0 = np.maximum(np.floor(q.min(0) - 1.6 * r).astype(int), 0); x1, y1 = np.ceil(q.max(0) + 1.6 * r).astype(int); x1, y1 = min(x1, self.w), min(y1, self.h)
        if x1 - x0 < 2 or y1 - y0 < 2: return None
        # where each pixel is along the stroke and across it: worked out on a coarse grid for a wide brush, for it changes slowly
        n = max(1, int(r / 9)); H, WI = y1 - y0, x1 - x0; gh, gw = max(2, -(-H // n)), max(2, -(-WI // n))
        yy, xx = np.meshgrid(y0 + (np.arange(gh, dtype='f4') + .5) * H / gh - .5, x0 + (np.arange(gw, dtype='f4') + .5) * WI / gw - .5, indexing='ij')
        best = np.full(xx.shape, 1e9, 'f4'); u = np.zeros_like(best); v = np.zeros_like(best); at = 0.
        for i, (a, e, n) in enumerate(zip(p, d, l)):
            t = ((xx - a[0]) * e[0] + (yy - a[1]) * e[1]) / n; c = ((yy - a[1]) * e[0] - (xx - a[0]) * e[1]) / n
            tc = np.clip(t, -1.6 * r if i == 0 else 0, n + 1.6 * r if i == len(l) - 1 else n); far = np.hypot(t - tc, c); near = far < best
            best[near] = far[near]; u[near] = at + tc[near]; v[near] = np.copysign(far, c)[near]; at += n
        if n > 1: u, v = (np.asarray(Image.fromarray(z).resize((WI, H), Image.BICUBIC)) for z in (u, v))
        total = at; v = v / r; m = 256; iv = np.clip(((v + 1.2) / 2.4 * m).astype(int), 0, m - 1)
        def noise(soft, n=m): a = blur(g.normal(size=n), soft, mode='wrap'); a -= a.min(); return (a / a.max()).astype('f4')
        hair, ends, broad = noise(max(.8, 26 / max(r / k, 6))), noise(5 if r / k < 40 else 2.5), noise(22)
        side = noise(14, 512)[np.clip(((u / (total + 2 * r) + .25) * 340).astype(int), 0, 511)]
        half = np.ones_like(u)
        if kind in ('round', 'liner'): half = np.clip(np.minimum(.45 + .55 * (u + r) / (1.8 * r), .12 + .88 * (total + .9 * r - u) / (3.4 * r)), .02, 1)      # a point: thin in, thin out
        edge = half - (.05 if kind == 'knife' else .13) * side - np.abs(v)
        cap = r * (1 - np.sqrt(np.clip(1 - v * v, 0, 1))) * (.95 if kind in ('filbert', 'dab') else 0)
        rag = min(.5, 13 * k / r); start, stop = u + r * (.25 + rag * ends[iv]) - cap, total + r * (1.1 * rag * ends[iv] - .1) - u - cap      # a wide brush starts and stops straighter
        if kind == 'knife': start, stop = u + r * .15, total + r * .12 * side - u
        soft = {'wash': 9 * k, 'sable': max(1.3, .55 * r), 'glaze': max(1.3, .7 * r), 'badger': .8 * r}.get(kind, 1.3); a = np.clip(edge * r / soft, 0, 1) * np.clip(start / soft, 0, 1) * np.clip(stop / soft, 0, 1)
        win = np.s_[y0:y1, x0:x1]; dry = s['dry'] if kind not in ('liner', 'round') else s['dry'] * .6
        if kind == 'gesso': dry = max(dry, .5)
        tooth = (self.weave[win] - .62) * (.15 + .85 * self.bare[win])                      # where the brush runs dry only the tops of the threads take paint
        if dry: a *= np.clip(1 - np.clip((u / total - (1 - dry)) / dry, 0, 1) * (1.7 * (1 - hair[iv]) - 1.5 * tooth), 0, 1)
        if kind == 'fan': a *= np.clip((noise(3.2)[iv] - .36) * 7, 0, 1)
        if kind == 'wash': a *= .72 + .28 * broad[iv] + .5 * (.55 - self.weave[win])             # thin colour gathers between the threads
        a = np.clip(a * s['opacity'], 0, 1).astype('f4')
        tone = 1 + (.17 * (hair[iv] - .5) + .13 * (broad[iv] - .5)) * s['load'] * B['hairs']
        warm = ((noise(9)[iv] - .5) * .05 * B['hairs'])[:, :, None] * np.array((1, .1, -.8), 'f4')                 # two colours not quite mixed on the brush
        colour = np.clip(s['colour'] * tone[:, :, None] * (1 + warm), 0, 1).astype('f4')
        if kind == 'badger':                                                           # what is there already, drawn into itself
            under = self.paint[win]; z = max(1., .20 * r); colour = np.dstack([blur(under[:, :, q], z) for q in range(3)]); self.height[win] *= 1 - .5 * a
        ridge = np.exp(-np.clip(edge, 0, 1) / .10)
        rise = (s['width'] / 60) ** .5 * s['load'] * B['lift'] * ((.45 + .55 * hair[iv]) * min(1, B['hairs'] + .3) + (.5 if kind != 'knife' else .25) * ridge + .35 * np.exp(-np.clip(stop, 0, None) / (.35 * r)))
        if kind == 'knife': rise += .5 * s['load']
        return dict(win=win, a=a, u=u, colour=colour, rise=rise.astype('f4'), body=B['body'], done=None, from_=-1e9, line=(np.r_[0, np.cumsum(l)], np.vstack([p, p[-1:] + d[-1:]]) - (x0, y0), 1.6 * r + 2), lo=-1.3 * r, hi=total + 1.3 * r)

    def pull(self, t, upto):
        """Bring the brush to `upto` px along the stroke."""
        rows, cols = t['win']; part = np.s_[:, :]
        if t['done'] is None: t['done'] = np.zeros_like(t['a']) if upto < t['hi'] else None
        if t['done'] is not None and upto < t['hi']:                                        # only the piece since last time
            at, q, far = t['line']; k = np.clip(np.linspace(t['from_'], min(upto, t['hi']), 9), 0, at[-1]); x, y = np.interp(k, at, q[:, 0]), np.interp(k, at, q[:, 1])
            inside = q[(at >= k[0]) & (at <= k[-1])]; x, y = np.r_[x, inside[:, 0]], np.r_[y, inside[:, 1]]
            a0, a1, b0, b1 = max(int(y.min() - far), 0), min(int(y.max() + far) + 1, t['a'].shape[0]), max(int(x.min() - far), 0), min(int(x.max() + far) + 1, t['a'].shape[1]); part = np.s_[a0:a1, b0:b1]
        t['from_'] = upto; was = 0. if t['done'] is None else t['done'][part].copy(); now = t['a'][part] * (np.clip((upto - t['u'][part]) / 1.5, 0, 1) if upto < t['hi'] else 1.); a = now
        if t['done'] is not None: now = np.maximum(now, was); a = np.clip((now - was) / np.maximum(1 - was, 1e-3), 0, 1); t['done'][part] = now
        if not a.size: return
        win = (slice(rows.start + (part[0].start or 0), rows.start + (part[0].start or 0) + a.shape[0]), slice(cols.start + (part[1].start or 0), cols.start + (part[1].start or 0) + a.shape[1])); b = a[:, :, None]
        self.paint[win] += (t['colour'][part] - self.paint[win]) * b
        if t['body'] > .1:
            rise = t['rise'][part]; under = (self.height[win] - rise * was) / (1 - .72 * was); self.height[win] = under + (rise - .72 * under) * now
        self.bare[win] *= (1 - t['body'] * now) / (1 - t['body'] * was)

UMBER = (.150, .082, .046)
# The drawing under the paint: a liner brush and thin umber, set by hand along the head's edges.
DRAWN = [[(870, 1870), (1060, 1785), (1190, 1640), (1245, 1500)], [(1262, 1515), (1285, 1572), (1345, 1570), (1420, 1515), (1480, 1430)], [(1480, 1430), (1512, 1310), (1480, 1235), (1405, 1230), (1355, 1300)], [(1380, 1300), (1450, 1330), (1440, 1430), (1360, 1490)],
         [(1330, 1600), (1340, 1740), (1420, 1890)], [(1180, 1880), (1330, 1885), (1500, 1915)], [(900, 1960), (1050, 1905), (1180, 1880)], [(1240, 1500), (1210, 1320), (1150, 1100)], [(1150, 1100), (1060, 890), (900, 740)], [(880, 690), (1090, 800), (1260, 960), (1400, 1140)],
         [(780, 1205), (846, 1159), (905, 1155), (978, 1212)], [(790, 1215), (870, 1250), (970, 1218)], [(700, 1090), (840, 1050), (1010, 1110)], [(486, 1165), (560, 1138), (604, 1162)], [(470, 1050), (580, 1070)], [(650, 1160), (590, 1260), (510, 1350)], [(500, 1360), (560, 1430), (680, 1440)],
         [(486, 1581), (610, 1592), (710, 1620)], [(500, 1630), (570, 1660), (690, 1635)], [(450, 1300), (470, 1480), (460, 1600)], [(460, 1700), (520, 1830), (660, 1885), (870, 1870)], [(880, 690), (660, 740), (520, 940)], [(520, 940), (440, 1160), (390, 1420)],
         [(860, 440), (1160, 500), (1440, 690)], [(1440, 690), (1600, 960), (1680, 1220)], [(860, 440), (650, 500), (500, 680), (400, 950)], [(1660, 1290), (1790, 1350), (1810, 1500), (1700, 1660)], [(880, 2110), (640, 2250), (480, 2520)], [(1500, 1950), (1650, 2080), (1790, 2280)]]

def curve(points, step=16):
    q = np.array(points, float); t = np.r_[0, np.cumsum(np.hypot(*np.diff(q, axis=0).T))]; n = np.linspace(0, t[-1], max(3, int(t[-1] / step)))
    return np.stack([np.polyval(np.polyfit(t, q[:, i], min(3, len(q) - 1)), n) for i in (0, 1)], 1)

def ground(c, g):
    """Two coats of gesso with a wide brush, crossing, then a wash of umber."""
    for stage, width, gap, colour, turn, long in (('gesso', 235, 150, (.80, .785, .75), .10, 620), ('gesso', 210, 175, (.86, .845, .81), 1.45, 520), ('wash', 215, 135, (.300, .175, .095), .75, 560)):
        c.brush = stage; spots = [(x, y) for y in np.arange(Y0 - 40, Y1 + 80, gap) for x in np.arange(X0 - 40, X1 + 80, long * .62)]; g.shuffle(spots)
        for x, y in spots:
            a = turn * (g.choice([1, -1]) if stage == 'wash' else 1) + g.normal(0, .13); e = np.array([np.cos(a), np.sin(a)]); bend = g.normal(0, 26); n = np.array([-e[1], e[0]])
            t = np.linspace(-.5, .5, 9); line = np.array([x, y]) + g.normal(0, 28, 2) + t[:, None] * e * long * g.uniform(.8, 1.15) + (4 * t * t)[:, None] * n * bend
            c.stroke(line if g.random() < .6 else line[::-1], width * g.uniform(.85, 1.08), np.array(colour) * g.uniform(.95, 1.04), g.uniform(.8, 1.1), g.uniform(.45, .7), g.uniform(.34, .60) if stage == 'wash' else g.uniform(.82, .97), stage)
    c.brush = 'drawing'
    for line in DRAWN:
        q = curve(line); c.stroke(q, g.uniform(9, 14), UMBER, .8, .5, .86, 'liner')
        if g.random() < .5: c.stroke(q[len(q) // 3:] + g.normal(0, 5, 2), g.uniform(5, 8), UMBER, .7, .6, .7, 'liner')          # looked for twice

def plan(sitter, out, scale):
    g = np.random.default_rng(5); c = Oils(scale); ground(c, g); print('ground', c.count, flush=True)
    P.rng = np.random.default_rng(90); P.work(c, sitter)
    # the last strokes: hair with a fan brush, lights with the knife, the rest with a round
    c.brush = 'last'; put = c.stroke
    def last(path, width, colour, load=1., dry=.25, opacity=1.):
        long = np.hypot(*np.diff(np.array(path, float), axis=0).T).sum()
        put(path, width, colour, load, dry, opacity, 'knife' if width in (58, 50) else 'round' if width <= 16 else 'fan' if long > 260 and width > 22 else 'filbert')
    c.stroke = last; P.accents(c); del c.stroke
    with open(out, 'wb') as f: pickle.dump(c.log, f)
    return c

if __name__ == '__main__':
    scale = float(sys.argv[3]) if len(sys.argv) > 3 else .75; P.SCALE = scale; start = time.time()
    c = plan(P.the_sitter(), sys.argv[2], scale)
    from PIL import Image
    Image.fromarray((np.clip(c.paint, 0, 1) * 255).astype('u1')).save(Path(sys.argv[2]).with_suffix('.png'))
    from collections import Counter
    print(c.count, 'strokes', f'{time.time() - start:.0f} s', Counter(s['tool'] for s in c.log))
