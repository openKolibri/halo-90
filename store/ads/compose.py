#!/usr/bin/env python3
"""Put the paint, the earring and its light together, set the name and write the Instagram pictures.

    compose.py passes-folder paint.png out-folder [--scale .34]

First run exr.py in Blender to turn the passes into .npy. The paint keeps the colours it was painted in: its light is
the relief with the earring over the bare relief, so only the shadow, the ridges and the LEDs change it.
"""
import io, sys, json
from pathlib import Path
import numpy as np
from fontTools.ttLib import TTFont
from PIL import Image, ImageDraw, ImageFont
P, PAINT, OUT = Path(sys.argv[1]), sys.argv[2], Path(sys.argv[3]); OUT.mkdir(exist_ok=True)
X0, Y0, X1, Y1 = 330, 290, 1790, 2770
CAMERAS = {'story': ((380, 300), 1360, (2160, 3840)), 'close': ((1060, 1210), 560, (2160, 2700))}
TYPE = Path(__file__).with_name('type')
MARK = Path(__file__).with_name('kolibri-bird.png')      # the bird from the first logo, kolibri-bird.svg
RED = np.array([1., .024, .012])

def curve(x): return np.clip(x * (2.51 * x + .03) / (x * (2.43 * x + .59) + .14), 0, 1) ** (1 / 2.2)
T = np.linspace(0, 12, 200001); C = curve(T)
def uncurve(y): return np.interp(np.clip(y, 0, .985), C, T)

def glow(light, w):
    h = light.shape[0]; ph, pw = h + w // 5, w + w // 5
    fy, fx = np.fft.fftfreq(ph)[:, None], np.fft.rfftfreq(pw)[None]
    k = sum(a * np.exp(-2 * (np.pi * s * w) ** 2 * (fx ** 2 + fy ** 2)) for a, s in ((.55, .0022), (.30, .009), (.15, .035)))
    return np.dstack([np.fft.irfft2(np.fft.rfft2(light[:, :, c], s=(ph, pw)) * k, s=(ph, pw))[:h, :w] for c in range(3)])

def develop(name, lamps=1.6, led=.09, wash=15., bloom=.45):
    """`led`: how bright the LEDs are; `wash`: how much of their light the paint takes."""
    load = lambda kind: np.load(P / f'ad-{name}-{kind}.npy')[:, :, :3].astype('f4')
    el, al, bare, ed, ad = (load(k) for k in ('lamps-earring', 'lamps-all', 'lamps-bare', 'leds-earring', 'leds-all'))
    spill = load('glow').mean(2)[:, :, None]; alpha = np.load(P / f'ad-{name}-lamps-earring.npy')[:, :, 3:].astype('f4')
    h, w, _ = el.shape
    (x, y), wide, size = CAMERAS[name]
    paint = Image.open(PAINT); k = paint.width / (X1 - X0)
    box = [(x - X0) * k, (y - Y0) * k, (x - X0 + wide) * k, (y - Y0 + wide * h / w) * k]
    paint = np.asarray(paint.transform((w, h), Image.EXTENT, box, Image.BICUBIC), 'f4') / 255
    paint = uncurve(paint)
    # the lamps on the relief, evened out so that only the earring's shadow and the ridges are left
    seen = np.clip(al - el, 0, None).mean(2) / np.maximum(bare.mean(2), 1e-4)
    seen = np.clip(seen, 0, 1.7)[:, :, None]
    r = 30. * 1
    lit, own = np.clip(ad - ed, 0, None).mean(2)[:, :, None] / r, ed.mean(2)[:, :, None] / r
    colour = lambda a: a * led * 30 * RED
    skin = paint + .06 * np.minimum(paint.mean(2, keepdims=True) / .1, 1) + .012
    x = lamps * el + paint * seen + skin * (colour(lit) + spill * (1 - alpha) * wash * np.array([1., .045, .022])) + colour(own)
    x = x + bloom * glow(colour(own), w)
    out = np.clip(curve(np.maximum(x, 0)), 0, 1)
    out += np.random.default_rng(1).normal(0, .006, (h, w, 1)) * (1 - .6 * out)
    return Image.fromarray((np.clip(out, 0, 1) * 255 + .5).astype('u1'))

WHITE = (244, 242, 238)
TURN = np.radians(25)                                       # the earring's, as in scene.py

def face_of(name, size, made={}):
    """A typeface at a size. Raleway's own figures hang below the line; its full-height ones stand level with capitals."""
    if name not in made:
        font = TTFont(TYPE / f'{name}.ttf')
        if name.startswith('Raleway'):
            for table in font['cmap'].tables:
                for code, glyph in table.cmap.items():
                    if chr(code).isdigit() and f'{glyph}.lf' in font.getGlyphOrder(): table.cmap[code] = f'{glyph}.lf'
        made[name] = io.BytesIO(); font.save(made[name])
    return ImageFont.truetype(io.BytesIO(made[name].getvalue()), size)

class Sheet:
    """Lines and lettering over a picture, drawn at three times its size."""
    N = 3
    def __init__(self, im): self.im = im.convert('RGB'); self.over = Image.new('RGBA', (im.width * self.N, im.height * self.N), (*WHITE, 0)); self.d = ImageDraw.Draw(self.over)
    def line(self, *points, a=.8, w=1.6): self.d.line([(x * self.N, y * self.N) for x, y in points], fill=(*WHITE, int(255 * a)), width=round(w * self.N))
    def dot(self, x, y, r=3.4): n = self.N; self.d.ellipse([(x - r) * n, (y - r) * n, (x + r) * n, (y + r) * n], fill=(*WHITE, 255))
    def text(self, x, y, t, size=21, face='IBMPlexMono-Medium', a=1., track=.04, right=False):
        f = face_of(face, size * self.N); step = track * size * self.N
        wide = sum(f.getlength(c) + step for c in t) - step; u = x * self.N - (wide if right else 0)
        if u < 0 or u + wide > self.over.width: raise SystemExit(f'"{t}" runs off the picture')
        for c in t: self.d.text((u, y * self.N), c, font=f, fill=(*WHITE, int(255 * a)), anchor='ls'); u += f.getlength(c) + step
        return wide / self.N
    def mark(self, x, y, wide, right=False):
        m = Image.open(MARK).convert('RGBA').getchannel('A'); n = wide * self.N; m = m.resize((n, round(m.height * n / m.width)), Image.LANCZOS)
        self.over.paste(Image.new('RGBA', m.size, (*WHITE, 255)), (round((x - (wide if right else 0)) * self.N), round(y * self.N)), m)
    def save(self, name):
        o = self.over.resize(self.im.size, Image.LANCZOS); self.im.paste(o.convert('RGB'), (0, 0), o.getchannel('A'))
        self.im.save(OUT / f'{name}.jpg', quality=95, subsampling=0); print('wrote', name, self.im.size)

class Earring:
    """Where a point of the earring, in its own mm, is in the picture."""
    def __init__(self, centre, scale): self.c, self.k = centre, scale
    def __call__(self, x, y, z=1.2): return self.c[0] + (x * np.cos(TURN) + z * np.sin(TURN)) * self.k, self.c[1] - y * self.k

# from pcb/halo-90.kicad_pcb and the ring's own model
DATA = [('LIGHT', '90 LED, 4° APART'), ('SOUND', 'PDM MICROPHONE'), ('MOTION', '3-AXIS'), ('CORE', 'STM8L151, 16 MHZ'), ('CELL', 'CR2032, 3 V'), ('RING', 'Ø 25.8 MM')]

def block(s, y, left=56, right=1024):
    """The name, a rule and the data, from `y` down: 150 px."""
    s.text(left - 2, y, 'HALO-90', 58, 'Raleway-800', track=.01); s.mark(right, y - 84, 92, True)
    s.line((left, y + 26), (right, y + 26))
    for i, (k, v) in enumerate(DATA):
        x, row = left + (i % 3) * 336, y + 62 + (i // 3) * 36
        s.text(x, row, k, 19, 'IBMPlexMono-Regular', .62); s.text(x + 88, row, v, 19)

def corners(s, top, bottom, m=30, n=22):
    for x, i in ((m, 1), (s.im.width - m, -1)):
        for y, j in ((top, 1), (bottom, -1)): s.line((x + i * n, y), (x, y), (x, y + j * n), a=.7)

def diameter(s, e, x, label):
    """A dimension line beside the ring, from its top to its bottom edge."""
    a, b = e(0, 12.9)[1], e(0, -12.9)[1]
    for y in (a, b): s.line((e(4, 0)[0], y), (x + 8, y), a=.45, w=1.2); s.line((x - 6, y + 6), (x + 6, y - 6))
    s.line((x, a), (x, b)); s.text(x + 18, (a + b) / 2 + 7, label)

def leader(s, at, elbow, end, title, note):
    s.dot(*at); s.line(at, elbow, end); left = end[0] < elbow[0]
    s.text(end[0], end[1] - 10, title, 21, right=False); s.text(end[0], end[1] + 26, note, 18, 'IBMPlexMono-Regular', .72)

def finish(im, size): return Sheet(im.resize(size, Image.LANCZOS))

if __name__ == '__main__':
    m = json.loads((P / 'measure.json').read_text())
    story, close = develop('story'), develop('close')
    k = story.width / 1360; off = 185
    feed = story.crop((0, round(off * k), story.width, round(off * k) + round(1700 * k)))
    f = 1080 / 2160                                         # measure.json is in px of the full render
    centre = [v * f for v in m['story']['ring']['centre']]

    s = finish(feed, (1080, 1350)); e = Earring((centre[0], centre[1] - off * 1080 / 1360), m['story']['px_per_mm'] * f)
    corners(s, 30, 1320); diameter(s, e, 836, 'Ø 25.8 MM'); block(s, 1196); s.save('halo90-feed-4x5')

    s = finish(story, (1080, 1920)); e = Earring(centre, m['story']['px_per_mm'] * f)
    diameter(s, e, 836, 'Ø 25.8 MM'); block(s, 1420); s.save('halo90-story-9x16')

    # up a little, for air under the ring; the collar's last rows are mirrored below
    a = np.asarray(close); up = round(.026 * len(a)); close = Image.fromarray(np.concatenate([a[up:], a[:-up - 1:-1]]))
    centre = [v * f for v in m['close']['ring']['centre']]; centre[1] -= .026 * 1350
    s = finish(close, (1080, 1350)); e = Earring(centre, m['close']['px_per_mm'] * f)
    corners(s, 30, 1320)
    leader(s, e(-2.3, 2.3), (300, 800), (56, 800), 'STM8L151', '16 MHZ')
    leader(s, e(11.4 * np.cos(np.radians(200)), 11.4 * np.sin(np.radians(200))), (276, 1010), (56, 1010), '90 LED', 'ONE EVERY 4°')
    leader(s, e(5.9, 1.3, 1.6), (700, 850), (1000, 850), '', ''); leader(s, e(2.6, -1.8, 1.6), (712, 950), (1000, 950), '', ''); leader(s, e(2, -5.25, 1.8), (700, 1050), (1000, 1050), '', '')
    for y, t, n in ((850, 'LIGHT SENSOR', 'ALS-PT19'), (950, 'ACCELEROMETER', 'SC7A20, 3-AXIS'), (1050, 'MICROPHONE', 'SPH0641, PDM')): s.text(724, y - 10, t); s.text(724, y + 26, n, 18, 'IBMPlexMono-Regular', .72)
    block(s, 1196); s.save('halo90-close-4x5')
