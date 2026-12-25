#!/usr/bin/env python3
"""The robot reel's music, all of it computed: 20 s in which dark techno turns, slowly, into sung polyphony.
No samples and no recordings: every instrument and voice is made of sums, tables and noise.

    score.py out.wav [folder for the single groups] [--no-voices]        needs numpy and scipy

One clock runs through it (PACE): 160 beats a minute for the first 3 s, then slower and slower for 11 s, a small push into the top of the
phrase, then rubato: every beat broader than the last, down to the final chord on beat 29 at 14.4 s, which is held for four seconds and dies away.
One melody runs through it too: D E F G A. The techno's acid line has it as accents between its low notes, the strings take the line over,
and then the voices sing it. The kick fades into the distance, the sub goes to the double basses, and the club's room becomes the church.

Under the change lies a dive: thirty-two voices of one huge spread chord slide down, each on its own path, into a single low D, while the bass
goes down in half steps. (The famous cinema sound does it the other way round, from a cluster up to a chord.)

The polyphony is in the manner of Palestrina: tenor, alto and soprano take up the melody in turn over a held bass, move by step and in
contrary motion, and close with a held note that resolves; wordless singers, doubled by strings and soft brass. --no-voices leaves the singers out.
"""
import sys, wave
SINGERS = '--no-voices' not in sys.argv; sys.argv = [a for a in sys.argv if not a.startswith('--')]
import numpy as np
from scipy.interpolate import PchipInterpolator
from scipy.signal import butter, sosfilt, fftconvolve, stft, istft
LONG, WIDE, CHORD = 20, 1.18, 14.4                                                                            # s; and how much broader everything after the first 3 s is than in the 15 s score
SR, N = 48000, LONG * 48000
u = lambda t: t if t <= 3 else 3 + (t - 3) * WIDE
pts = lambda *p: [(u(a) if a < 15 else LONG, b) for a, b in p]
rng = np.random.default_rng(1684); time = np.arange(N) / SR
FINE = np.arange(0, 30, .001)
def beats(x):
    """Beats since the start, for every millisecond; x is the pace at 6.75 s."""
    PACE = PchipInterpolator((0, 3, 6.6, 10.1, 11.7, 13.0, CHORD, 18, 30), (160, 160, x, 82, 86, 64, 42, 25, 25)); return np.r_[0, np.cumsum(PACE(FINE) / 60)[:-1]] * .001
lo, hi = 70., 160.
for _ in range(40): x = (lo + hi) / 2; lo, hi = (lo, x) if np.interp(CHORD, FINE, beats(x)) > 29 else (x, hi)      # so that the last chord falls on a beat
CLOCK = beats(x)
def when(b): return float(np.interp(b, CLOCK, FINE))
away = lambda t, a, b: float(np.cos(np.pi / 2 * np.clip((t - a) / (b - a), 0, 1)))                                # 1 until a, gone at b
hz = lambda m: 440 * 2 ** ((m - 69) / 12)
T = lambda s: np.arange(max(1, int(s * SR))) / SR
def flt(x, kind, f, order=2): return sosfilt(butter(order, f, kind, fs=SR, output='sos'), x, axis=0)
def noise(n): return rng.normal(size=n)
def bus(): return np.zeros((N, 2))
def put(out, at, x, gain=1., pan=0.):
    i = int(round(at * SR)); j = max(0, -i); i = max(0, i); x = x[j:j + max(0, N - i)]; a = (pan + 1) * np.pi / 4
    out[i:i + len(x), 0] += x * gain * np.cos(a) * 1.414; out[i:i + len(x), 1] += x * gain * np.sin(a) * 1.414
def ramp(points): return np.interp(time, *zip(*points))[:, None]
def room(x, seconds, low, high, early=0):
    """A hall: scattered first echoes, then a tail that loses its top first."""
    t = T(seconds); ir = np.zeros((len(t), 2))
    for c in (0, 1):
        n = noise(len(t)); tail = flt(n, 'low', high) * np.exp(-t * 6.9 / seconds) + .5 * flt(n, 'low', high / 4) * np.exp(-t * 4.6 / seconds); ir[:, c] = flt(tail, 'high', low) * np.minimum(1, t / .03)
        for k in range(early): ir[int((.009 + .075 * rng.random()) * SR), c] += rng.choice((-1, 1)) * (.9 - .05 * k) * 2
    ir /= np.sqrt((ir ** 2).sum(0)); return np.stack([fftconvolve(x[:, c], ir[:, c])[:N] for c in (0, 1)], 1)

# ---------------------------------------------------------------- the club
def kick(w=0.):
    """w = 0: the club's kick. Towards 1 it loses its click and its dive and rings longer, on the timpani's D."""
    t = T(.40 + .5 * w); f = (49 + 24.4 * w) + (1 - w) * (230 * np.exp(-t / .014) + 60 * np.exp(-t / .05)); x = np.sin(2 * np.pi * np.cumsum(f) / SR) * np.exp(-t / (.16 + .16 * w))
    x = np.tanh((3.4 - 2.2 * w) * x + (1 - w) * .7 * flt(noise(len(t)), 'high', 2200) * np.exp(-t / .004)); return x * np.minimum(1, (t[-1] - t) / .03)
def hat(d, f=8600): t = T(d * 5); return flt(noise(len(t)), 'high', f, 4) * np.exp(-t / d)
def clap():
    t = T(.3); e = sum(np.exp(-np.clip(t - o, 0, None) / .007) * (t >= o) for o in (0, .010, .021)) + np.exp(-np.clip(t - .028, 0, None) / .07) * (t >= .028); return flt(noise(len(t)), 'bandpass', (1000, 4200)) * e
def acid(m, d, bite):
    """A saw through a closing, singing filter: each harmonic by the filter's height at that moment."""
    t = T(d); f = hz(m); cut = 170 + (300 + 2600 * bite) * np.exp(-t / (.045 + .05 * bite)); x = np.zeros(len(t))
    for h in range(1, int(min(48, 7000 / f))): q = f * h / cut; x += np.sin(2 * np.pi * f * h * t) / h / np.sqrt((1 - q * q) ** 2 + (q / 3.2) ** 2 + .02)
    return np.tanh(1.5 * x) * np.minimum(1, t / .002) * np.minimum(1, (t[-1] - t) / .012)
def clang(f):
    t = T(.5); return sum(np.sin(2 * np.pi * f * r * t + 3 * np.sin(2 * np.pi * f * r * 1.41 * t) * np.exp(-t / .05)) / (i + 1) for i, r in enumerate((1, 1.483, 2.093, 2.756))) * np.exp(-t / .07)

LINE = (38, 38, 50, 38, 40, 38, 41, 38, 38, 43, 38, 38, 45, 38, 41, 40)               # one bar of sixteenths in D minor
kicks, drums, line, sub, metal = (bus() for _ in range(5)); hits = []
for b in range(28):
    t0 = when(b); fade = away(t0, u(3.5), u(10.2))
    if fade > .01: put(kicks, t0, kick(np.clip((t0 - 3) / 8.75, 0, 1)), fade); hits.append(t0)
    here = away(t0, u(3.2), u(8.2))
    if here <= .01: continue
    put(drums, when(b + .5), hat(.05), .42 * here, .1)
    for s in range(4): put(drums, when(b + s / 4), hat(.013, 9800), (.10, .16, .12, .20)[s] * here, (-.45, .45)[s % 2])
    if b % 2: put(drums, t0, clap(), .34 * here, -.04)
    if b % 4 == 3: put(metal, when(b + .75), clang(311), .20 * here, .5)
    if b % 4 in (0, 2): put(metal, when(b + (.75 if b % 4 else 1.5)), clang(233 if b % 4 else 466), .15 * here, -.5)
for i in range(28 * 4):
    b = i / 4; t0 = when(b); d = when(b + .25) - t0; g = away(t0, u(3.4), u(8.8)); low = away(t0, 3.4, 6.2)
    if i % 4 and g > .01: put(line, t0, acid(LINE[i % 16], d * .92, (.45 + .15 * b / 8 + (.35 if i % 16 in (2, 6, 10) else 0)) * g), .34 * g, .12 * np.sin(i))
    if i % 4 and low > .01:                                                                    # the rolling bass between the kicks
        t = T(d); f = hz(26 if i % 16 < 12 else 27); put(sub, t0, np.tanh(2.6 * (np.sin(2 * np.pi * f * t) + .45 * np.sin(4 * np.pi * f * t + .5) + .2 * np.sin(6 * np.pi * f * t))) * np.minimum(1, t / .004) * np.minimum(1, (t[-1] - t) / .015), .50 * low)
duck = np.ones(N)
for h, nxt in zip(hits, hits[1:] + [13.]):
    i, t = int(h * SR), T(nxt - h); depth = np.clip((u(9.5) - h) / 7.5, 0, 1); duck[i:i + len(t)] = np.minimum(duck[i:i + len(t)], 1 - depth * (1 - np.minimum(1, .05 + (t / .16) ** 1.6)))
duck = duck[:, None]
rumble = flt(room(kicks * ramp(pts((0, 1), (3, 1), (8.5, 0), (15, 0))), 1.1, 30, 300), 'low', 120, 4); rumble = np.tanh(3 * rumble / np.abs(rumble).max())
air = np.stack([flt(noise(N), 'bandpass', (400, 2600)) for _ in (0, 1)], 1) * ramp(pts((0, .5), (3, 1), (8, .25), (11, 0), (15, 0)))
grit = flt(np.tanh(3.2 * line + 1.2 * sub), 'bandpass', (260, 3800)); knock = flt(np.tanh(2.5 * kicks), 'bandpass', (180, 2600))       # what a telephone's speaker can still play of the bass
club = .74 * kicks + .42 * knock + duck * (.26 * rumble + .52 * sub + 1.25 * line + .95 * grit + .05 * air) + 1.9 * drums + 1.8 * metal
def close(x, points):
    """A low pass whose edge moves with time."""
    f, t, z = stft(x.T, SR, nperseg=2048); edge = np.exp(np.interp(t, *zip(*[(a, np.log(b)) for a, b in points]))); return istft(z / np.sqrt(1 + (f[:, None] / edge[None]) ** 6), SR, nperseg=2048)[1].T[:N]
club = close(club, pts((0, 20000), (3.1, 20000), (5.5, 9000), (8, 2200), (10.5, 260), (15, 200)))

# ---------------------------------------------------------------- the dive: a cinema's great chord, run backwards
START, GONE = 3.5, when(17.5)
def path(points, soft):
    """A line through the points with its corners rounded over `soft` seconds."""
    t = np.arange(0, LONG + .002, .002); n = max(3, int(soft * 500) | 1); k = np.hanning(n); return np.interp(time, t, np.convolve(np.pad(np.interp(t, *zip(*points)), n // 2, 'edge'), k / k.sum(), 'valid'))
IN = np.s_[int(3.3 * SR):int((GONE + 3.8) * SR)]                                             # only here is there anything to hear of it
def saw(f, bright):
    """A saw of the changing pitch f whose top follows `bright` (Hz)."""
    f, top = f[IN].astype('f4'), bright[IN].astype('f4'); z = np.exp(1j * 2 * np.pi * np.cumsum(f.astype('f8')) / SR).astype('c8'); q, x = z.copy(), np.zeros(len(f), 'f4')
    for h in range(1, 25): x += q.imag / h / np.sqrt(1 + (f * h / top) ** 4); q *= z
    return x
bright = np.exp(path([(0, np.log(300)), (START, np.log(300)), (4.9, np.log(5200)), (6.2, np.log(3000)), (GONE, np.log(420)), (GONE + 3, np.log(160)), (LONG, np.log(150))], .3))
dive = bus(); wide = (26, 33, 38, 38, 45, 50, 50, 57, 62, 62, 65, 69, 74, 77, 81, 86); goal = (26, 26, 38, 26, 33, 38, 26, 38, 26, 38, 33, 38, 26, 38, 33, 38)
for i in range(32):
    a, b = wide[i % 16], goal[i % 16]; go, end = 4.7 + rng.uniform(-.25, .5), GONE - rng.uniform(0, .7); w = path([(0, 0), (go, 0), ((go + end) / 2, 1), (end, 0), (LONG, 0)], .4)
    m = a + (b - a) * np.clip(path([(0, 0), (go, 0), (go + (end - go) * rng.uniform(.35, .65), rng.uniform(.3, .6)), (end, 1), (LONG, 1)], .5), 0, 1) + w * (1.6 * np.sin(2 * np.pi * rng.uniform(.4, 1.) * time + rng.uniform(0, 6)) + rng.normal(0, .8)) + rng.normal(0, .06)
    x = saw(440 * 2 ** ((m - 69) / 12), bright) * (1. if a < 50 else .62); q = (rng.uniform(-.9, .9) + 1) * np.pi / 4; dive[IN] += np.stack([x * np.cos(q), x * np.sin(q)], 1)
steps = [(when(b), m) for b, m in ((11, 38), (12, 37), (13, 36), (14, 35), (15, 34), (16, 33), (17, 26))]; m = np.full(N, 38.)      # and under it the bass goes down in half steps
for t0, v in steps: m[int(t0 * SR):] = v
m = fftconvolve(np.pad(m, 2400, 'edge'), np.hanning(4801) / np.hanning(4801).sum(), 'valid'); f = 440 * 2 ** ((m - 69) / 12); ph = 2 * np.pi * np.cumsum(f) / SR; floor = np.tanh(1.8 * (np.sin(ph) + .55 * np.sin(2 * ph) + .3 * np.sin(3 * ph) + .15 * np.sin(4 * ph)))
swell_ = path([(0, 0), (START, 0), (4.7, .75), (6.2, 1), (GONE, .72), (GONE + 1.6, .25), (GONE + 3.6, 0), (LONG, 0)], .4)[:, None]
dive = dive / np.sqrt((dive[int(5 * SR):int(6 * SR)] ** 2).mean()); dive = (.80 * dive + .62 * floor[:, None]) * swell_ * (.45 + .55 * duck); dive = dive + .30 * room(dive, 3.2, 60, 3500, 8)

# ---------------------------------------------------------------- the orchestra
# how strong a harmonic is: its fall per octave when soft and when loud, and the ringing places of each body (Hz, width in octaves, gain)
BODY = {'violin': (1.75, 1.05, ((290, .25, 1.2), (470, .3, 1.3), (1100, .5, .8), (2700, .6, 2.2))), 'viola': (1.8, 1.1, ((230, .3, 1.3), (380, .3, 1.2), (900, .5, .9), (2100, .6, 1.6))),
        'cello': (1.7, 1.05, ((110, .3, 1.), (200, .35, 1.5), (420, .5, 1.1), (1600, .7, 1.3))), 'bass': (1.6, 1.1, ((65, .4, 1.3), (120, .5, 1.4), (500, .8, .8))),
        'horn': (2.6, 1.25, ((340, .7, 2.6), (750, .5, 1.))), 'trumpet': (1.7, .55, ((1200, .8, 2.6), (2400, .6, 1.4))), 'trombone': (2.1, .75, ((520, .8, 2.4), (1500, .7, 1.2))), 'tuba': (2.4, 1.3, ((230, .8, 2.),)),
        'flute': (2.6, 1.9, ((800, .9, 1.2),)), 'oboe': (1.0, .7, ((1000, .4, 3.), (2900, .4, 1.6))), 'clarinet': (1.6, 1.1, ((1500, .7, 1.2),)), 'bassoon': (1.4, .95, ((440, .4, 3.), (1150, .4, 1.2)))}
# singers on a round, open vowel, between "oh" and "ah"
BODY |= {'soprano': (2.0, 1.35, ((640, .50, 1.7), (1020, .32, .9), (2900, .25, 1.5), (3800, .2, .6))), 'alto': (2.0, 1.35, ((560, .50, 1.7), (960, .32, .9), (2750, .25, 1.4), (3500, .2, .6))),
         'tenor': (1.8, 1.2, ((500, .50, 1.6), (900, .32, .9), (2650, .22, 1.7), (3100, .2, .9))), 'deep': (1.7, 1.15, ((430, .55, 1.5), (820, .32, .8), (2300, .25, 1.3), (2900, .2, .7)))}
CHOIR = ('soprano', 'alto', 'tenor', 'deep')
STRINGS = ('violin', 'viola', 'cello', 'bass')
def table(kind, f, loud):
    h = np.arange(1, max(2, int(min(60, 13000 / f)))); soft, hard, peaks = BODY[kind]; a = h ** -(soft + (hard - soft) * loud); a = a * ((.42 if kind in CHOIR else .35) + sum(g * np.exp(-(np.log2(f * h / c) / w) ** 2) for c, w, g in peaks))
    if kind == 'clarinet': a[1::2] *= .18
    p = rng.uniform(0, 2 * np.pi, len(h)) if kind in STRINGS else .3 * h; x = (a[:, None] * np.sin(2 * np.pi * h[:, None] * np.arange(4096) / 4096 + p[:, None])).sum(0); return x / np.sqrt((x ** 2).mean())
def play(kind, m, d, start=.5, end=.5, players=1, attack=.08, release=.12, trem=0., vib=1.):
    """One note by a whole desk: every player a little early or late, a little sharp or flat, each with a vibrato of their own."""
    size = int((d + release + .08) * SR); t = np.arange(size) / SR; out = np.zeros(size); bow = kind in STRINGS; f = hz(m)
    for _ in range(players):
        lag = abs(rng.normal(0, .014)) if players > 1 else 0.; tt = t - lag; on = np.clip(tt / attack, 0, 1); e = np.where(tt < 0, 0, np.sin(np.pi / 2 * on) ** 1.5) * np.clip((d + release - tt) / release, 0, 1) ** 1.6
        loud = np.clip(start + (end - start) * np.clip(tt / d, 0, 1), 0, 1); wave_ = 5.4 + rng.normal(0, .35); deep = vib * (.0050 if bow else .0042 if kind in CHOIR else .0022 if kind in ('flute', 'oboe', 'trumpet') else .0008)
        drift = np.interp(t, np.linspace(0, t[-1], 6), rng.normal(0, .0011, 6)); pitch = f * (1 + rng.normal(0, .0021 if players > 1 else .0006) + drift + deep * np.clip((tt - .12) / .3, 0, 1) * np.sin(2 * np.pi * wave_ * tt + rng.uniform(0, 6.3)))
        if not bow and kind not in CHOIR: pitch = pitch * (1 - .012 * np.exp(-np.clip(tt, 0, None) / .025))
        ph = (np.cumsum(pitch) / SR + rng.random()) % 1 * 4096; i = ph.astype(int) % 4096; k = ph - np.floor(ph); a, b = table(kind, f, 0.), table(kind, f, 1.); look = lambda w: w[i] * (1 - k) + w[(i + 1) % 4096] * k
        bright = np.clip(loud * (.35 + .65 * on), 0, 1); x = look(a) * (1 - bright) + look(b) * bright
        if bow: x = x + (.10 + .35 * np.exp(-np.clip(tt, 0, None) / .02)) * flt(noise(size), 'bandpass', (max(300, 1.5 * f), min(9000, 14 * f + 1500)))
        if kind in CHOIR: x = x + .035 * flt(noise(size), 'bandpass', (1200, 7000))
        if kind == 'flute': x = x + .10 * flt(noise(size), 'bandpass', (f * .9, 6000))
        if trem: x = x * (1 - trem * (.5 + .5 * np.cos(2 * np.pi * (12.5 + rng.normal(0, .8)) * tt + rng.uniform(0, 6.3))))
        out += x * e * (.25 + .75 * loud ** 1.4)
    return out / np.sqrt(players)
def timpani(m, d=1.6, hard=.6):
    t = T(d); f = hz(m); x = sum(g * np.sin(2 * np.pi * f * r * t * (1 + .006 * np.exp(-t / .05))) * np.exp(-t / q) for r, g, q in ((1, 1., .75), (1.504, .55, .55), (1.99, .32, .40), (2.44, .20, .28), (2.9, .13, .2), (.85, .25, .09)))
    return (x + hard * .8 * flt(noise(len(t)), 'low', 900) * np.exp(-t / .012)) * np.minimum(1, t / .0015) * np.minimum(1, (d - t) / .05)
def harp(m, d=1.4):
    t = T(d); f = hz(m); return sum(np.sin(2 * np.pi * f * h * (1 + .0002 * h * h) * t) * h ** -1.35 * np.sin(np.pi * h * .31) * np.exp(-t * (1.6 + .55 * h) * (f / 300) ** .3) for h in range(1, int(min(16, 9000 / f)))) * np.minimum(1, t / .001) * np.minimum(1, (d - t) / .05)
def cymbal(d, swell=0.):
    t = T(d); ring = sum(np.sin(2 * np.pi * f * t + p) for f, p in zip(rng.uniform(2300, 9500, 46), rng.uniform(0, 6.3, 46))) / 7; x = .55 * flt(noise(len(t)), 'high', 3200) + .5 * ring + .3 * flt(noise(len(t)), 'bandpass', (500, 2500)) * np.exp(-t / .15)
    return x * ((t / d) ** 3.2 if swell else np.exp(-t / .55) + .4 * np.exp(-t / .05))

# The resonances of a throat (Hz, dB) for a dark "oh" and an open "ah", by voice; every singer's own throat is a little longer or shorter
THROAT = {'soprano': (((450, 0), (800, -9), (2830, -20), (3800, -22), (4950, -40)), ((800, 0), (1150, -5), (2900, -22), (3900, -20), (4950, -40))), 'alto': (((450, 0), (800, -8), (2830, -18), (3500, -26), (4950, -45)), ((800, 0), (1150, -4), (2800, -18), (3500, -30), (4950, -50))),
          'tenor': (((400, 0), (800, -9), (2600, -13), (2800, -13), (3000, -26)), ((650, 0), (1080, -5), (2650, -9), (2900, -10), (3250, -22))), 'deep': (((400, 0), (750, -10), (2400, -20), (2600, -20), (2900, -36)), ((600, 0), (1040, -6), (2250, -11), (2450, -11), (2750, -22)))}
WIDTH = 95, 110, 170, 190, 240
from scipy.signal import lfilter
def chorus(part, m, d, start, end, singers, attack=.14, release=.24):
    """One note sung by many. The vibrato carries the harmonics across the resonances, which is what makes a voice of it. From "oh" when soft to "ah" when loud."""
    size = int((d + release + .1) * SR); t = np.arange(size) / SR; out = np.zeros((size, 2)); f0 = hz(m); h = np.arange(1, max(3, int(min(70, 9000 / f0)))); src = {k: (h[:, None] ** -k * np.sin(2 * np.pi * h[:, None] * np.arange(4096) / 4096)).sum(0) for k in (1.05, 1.6)}
    for _ in range(singers):
        tt = t - abs(rng.normal(0, .028)); e = np.where(tt < 0, 0, np.sin(np.pi / 2 * np.clip(tt / (attack * rng.uniform(.8, 1.5)), 0, 1)) ** 1.4) * np.clip((d + release - tt) / release, 0, 1) ** 1.5; loud = np.clip(start + (end - start) * np.clip(tt / d, 0, 1), 0, 1)
        slow_ = np.interp(t, np.linspace(0, t[-1], max(4, int(d * 7))), rng.normal(0, .0022, max(4, int(d * 7)))); shake = np.interp(t, np.arange(0, t[-1] + .01, .006), rng.normal(0, .0011, len(np.arange(0, t[-1] + .01, .006))))
        f = f0 * (1 + rng.normal(0, .0042) + slow_ + shake + rng.uniform(.004, .010) * np.clip((tt - .15) / .5, 0, 1) * np.sin(2 * np.pi * np.cumsum(rng.uniform(4.9, 6.1) * (1 + 6 * slow_)) / SR + rng.uniform(0, 6.3)) - .018 * np.exp(-np.clip(tt, 0, None) / .05))
        ph = (np.cumsum(f) / SR + rng.random()) % 1 * 4096; i = ph.astype(int) % 4096; g = src[1.6][i] * (1 - loud) + src[1.05][i] * loud + .05 * noise(size); size_ = rng.normal(1, .045); y = np.zeros(size)
        for vowel, share in zip(THROAT[part], (1 - loud ** 1.2, loud ** 1.2)):
            z = np.zeros(size)
            for (c, db), w in zip(vowel, WIDTH): r_ = np.exp(-np.pi * w / SR); th = 2 * np.pi * max(c * size_, f0 * (1.02 if c < 1000 and c == vowel[0][0] else 0)) / SR; z += 10 ** (db / 20) * lfilter([(1 - r_ * r_) * np.sin(th)], [1, -2 * r_ * np.cos(th), r_ * r_], g)
            y += share * z
        a = (rng.uniform(-1, 1) * .8 + 1) * np.pi / 4; y = y * e * (.22 + .78 * loud ** 1.3); out += np.stack([y * np.cos(a), y * np.sin(a)], 1)
    return out / np.sqrt(singers)

SEAT = {'violin': (-.55, .000), 'second': (-.28, .004), 'viola': (.22, .006), 'cello': (.45, .005), 'bass': (.60, .009), 'flute': (-.10, .012), 'oboe': (.06, .012), 'clarinet': (-.16, .014), 'bassoon': (.12, .014), 'horn': (-.40, .018), 'trumpet': (.24, .020), 'trombone': (.38, .021), 'tuba': (.46, .022), 'drum': (0., .018), 'harp': (-.62, .008), 'soprano': (-.42, .012), 'alto': (-.12, .012), 'tenor': (.20, .012), 'deep': (.42, .012)}
near, far, choir = bus(), bus(), bus()
def score(seat, notes, gain, kind=None, **how):
    """notes: (beat, length in beats, pitch or pitches, loudness at the start, and at the end)"""
    kind = kind or seat; pan, late = SEAT[seat]
    for b, l, ms, a, z in notes:
        t0, d = when(b), when(b + l) - when(b)
        for m in np.atleast_1d(ms): x = play(kind, m, d, a, z, **how); put(near, t0 + late, x, gain, pan); put(far, t0 + late, x, gain, pan * .6)
def strike(seat, t0, x, gain): put(near, t0 + SEAT[seat][1], x, gain, SEAT[seat][0]); put(far, t0 + SEAT[seat][1], x, gain, 0)

# In the manner of Palestrina. (from beat, to beat, pitch); D dorian, with the flat B and the sharp C that singers of the time added
VOICES = {
    'soprano': [(22, 23.5, 74), (23.5, 24, 76), (24, 25, 77), (25, 25.5, 79), (25.5, 26, 77), (26, 26.5, 76), (26.5, 28, 74), (28, 29, 73)],
    'alto': [(19, 20.5, 62), (20.5, 21, 64), (21, 22, 65), (22, 22.5, 67), (22.5, 23.5, 69), (23.5, 24, 72), (24, 25, 69), (25, 25.5, 70), (25.5, 26, 72), (26, 26.5, 67), (26.5, 27, 62), (27, 27.5, 67), (27.5, 29, 64)],
    'tenor': [(17, 18.5, 50), (18.5, 19, 52), (19, 20, 53), (20, 20.5, 55), (20.5, 21, 52), (21, 22, 57), (22, 22.5, 58), (22.5, 23, 57), (23, 23.5, 53), (23.5, 24, 52), (24, 24.5, 50), (24.5, 25, 53), (25, 25.5, 50), (25.5, 26, 53), (26, 26.5, 55), (26.5, 27.5, 58), (27.5, 29, 57)],
    'deep': [(16.5, 20, 38), (20, 20.5, 43), (20.5, 21, 48), (21, 22, 50), (22, 22.5, 43), (22.5, 23, 41), (23, 23.5, 38), (23.5, 24, 45), (24, 25, 50), (25, 25.5, 43), (25.5, 26, 45), (26, 26.5, 48), (26.5, 27, 46), (27, 27.5, 43), (27.5, 29, 45)]}
LAST = {'soprano': 74, 'alto': 66, 'tenor': 57, 'deep': 38}                                    # the final chord, D major
swell = lambda b: float(np.interp(b, (16.5, 19, 22, 24, 25.2, 27.5, 28.5, 29), (.22, .36, .55, .78, .97, .82, .90, .86)))
HOLD = (18.35 - when(29)) / (when(30) - when(29))                                             # the last chord: held for four seconds, then it dies away in the hall
FADE = 1.1
def sing(voice, seat, gain, shift=0, kind=None, **how):
    score(seat, [(a, z - a, m + shift, swell(a), swell(z)) for a, z, m in VOICES[voice]], gain, kind, **how)
    score(seat, [(29, HOLD, LAST[voice] + shift, 1., .85)], gain * 1.08, kind, **{**how, 'attack': how['attack'] * 1.5, 'release': FADE})
slow = dict(attack=.16, release=.20)
def lay(b, l, part, m, a, z, gain, singers, **how):
    x = chorus(part, m, when(b + l) - when(b), a, z, singers, **how); k = int(when(b) * SR); x = x[:N - k]; p = (SEAT[part][0] + 1) * np.pi / 4; choir[k:k + len(x)] += x * gain * np.array([np.cos(p), np.sin(p)]) * 1.414
ALL = 24                                                                                      # up to here a few voices far away; from here the whole choir at once
if SINGERS:
    for part, g in (('soprano', .95), ('alto', .92), ('tenor', 1.), ('deep', 1.05)):
        for a, z, m in VOICES[part]:
            whole = a >= ALL; lay(a, z - a, part, m, swell(a), swell(z), g * (1.25 if whole else .62), 14 if whole else 6)
            if whole and part in ('soprano', 'deep'): lay(a, z - a, 'tenor' if part == 'soprano' else 'deep', m - 12, swell(a), swell(z), .55, 6)      # the men take the tune an octave lower too
    for part, m, g in (('soprano', 74, 1.), ('soprano', 78, .55), ('alto', 69, .85), ('alto', 66, .9), ('tenor', 62, .95), ('tenor', 57, .95), ('deep', 50, .95), ('deep', 45, .8), ('deep', 38, 1.2), ('deep', 26, .8)): lay(29, HOLD, part, m, .96, .80, g * 1.15, 12, attack=.24, release=FADE)
sing('soprano', 'violin', .060, players=7, **slow); sing('alto', 'second', .050, 0, 'violin', players=6, **slow); sing('alto', 'viola', .035, players=4, **slow); sing('tenor', 'cello', .065, players=5, **slow); sing('deep', 'bass', .12, players=4, **slow)
score('bass', [(14.5, 5.5, 26, .22, .5), (20, .5, 31, .5, .5), (20.5, .5, 36, .5, .5), (21, 1, 38, .5, .55), (22, .5, 31, .55, .6), (22.5, .5, 29, .6, .6), (23, .5, 26, .6, .6), (23.5, .5, 33, .7, .7), (24, 1, 38, .7, .8), (25, .5, 31, .85, .8), (25.5, .5, 33, .8, .8), (26, .5, 36, .8, .7), (26.5, .5, 34, .7, .7), (27, .5, 31, .7, .7), (27.5, 1.5, 33, .7, .8)], .17, players=4, **slow); score('bass', [(29, HOLD, 26, 1., .85)], .23, players=4, attack=.2, release=FADE)
sing('deep', 'trombone', .042, attack=.10, release=.16); sing('tenor', 'trombone', .036, attack=.10, release=.16); sing('alto', 'horn', .040, attack=.10, release=.16)
sing('soprano', 'oboe', .016, attack=.08, release=.14); sing('soprano', 'flute', .020, 12, attack=.10, release=.16); sing('deep', 'bassoon', .030, 12, attack=.08, release=.14); score('horn', [(28, 1, 57, .6, .6)], .04, attack=.10); score('horn', [(29, HOLD, 57, .8, .7)], .05, attack=.15, release=FADE)
for i in range(32, 28 * 4):                                                                  # the acid line's sixteenths on short bows, thinning out as the voices come in
    b = i / 4; t0 = when(b); g = np.clip((t0 - 3.8) / 3, 0, 1) * away(t0, u(7), u(10)); l = .17
    if g > .01 and (t0 < 8.8 or i % 2 == 0): score('cello', [(b, l, LINE[i % 16] + 12, .5, .4)], .085 * g, players=4, attack=.012, release=.09, vib=0); score('viola', [(b, l, LINE[i % 16] + 24, .5, .4)], .070 * g, players=4, attack=.012, release=.09, vib=0)

near, far = near * .55, far * .55                                                              # the instruments only carry the singers
hall = room(far, 4.6, 110, 5200, 18); hall = .85 * hall + .45 * hall[:, ::-1]; orchestra = (.62 * near + .85 * hall) * ramp(pts((0, 1.7), (7.5, 1.7), (10, 1.3), (12, 1), (15, 1)))
choir_hall = room(choir, 5.2, 120, 6000, 14); voices = .60 * choir + .95 * choir_hall
send = ramp(pts((0, .05), (2.8, .08), (5, .35), (8, .65), (10.5, .4), (12.5, 0), (15, 0))); club_hall = room(club * send, 4.2, 120, 5000, 10)                   # the club's walls move away
club = club * ramp(pts((0, 1), (3, 1), (10, .8), (15, .8))) + club_hall

# ---------------------------------------------------------------- the two together
level = lambda x, a, b: np.sqrt((x[int(a * SR):int(b * SR)] ** 2).mean())
club = np.tanh(1.25 * club / np.percentile(np.abs(club[:3 * SR]), 99.5)) * .74; a, b = when(24), when(28.5); orchestra = orchestra * (.075 if SINGERS else .165) / level(orchestra, a, b)
if SINGERS: orchestra = orchestra + voices * .185 / level(voices, a, b)
dive = dive * .20 / level(dive, 5.2, 6.4); t = T(3.2); boom = np.sin(2 * np.pi * np.cumsum(36.7 + 40 * np.exp(-t / .09)) / SR) * np.exp(-t / .75) * np.minimum(1, t / .01); hit = bus(); put(hit, when(24), boom, .30)      # and one deep stroke as the whole choir comes in
mix = flt(club + orchestra + dive + hit, 'high', 25); x = np.abs(mix).max(1)
need = np.minimum(1, 0.76 / np.maximum(1e-6, np.array([v.max() for v in np.array_split(x, N // 240)]))); hold = np.array([need[max(0, i - 2):i + 3].min() for i in range(len(need))]); g = np.empty(len(hold)); s = 1.
for i, v in enumerate(hold): s = min(v, s + (1 - s) * .035); g[i] = s                          # turn down 10 ms ahead of a peak, come back slowly
mix = np.clip(mix * np.interp(np.arange(N), np.arange(len(g)) * 240 + 120, np.convolve(np.pad(g, 1, 'edge'), (.25, .5, .25), 'valid'))[:, None], -.84, .84)
mix *= np.minimum(1, np.arange(N) / 96)[:, None] * ramp([(0, 1), (19.2, 1), (19.7, .5), (19.92, .12), (20, 0)])
def save(f, x):
    with wave.open(f, 'wb') as w: w.setnchannels(2); w.setsampwidth(2); w.setframerate(SR); w.writeframes((np.clip(x, -1, 1) * 32767).astype('<i2').tobytes())
save(sys.argv[1], mix); open(sys.argv[1].rsplit('.', 1)[0] + '-beats.json', 'w').write(str([round(when(b), 4) for b in range(36)])); open(sys.argv[1].rsplit('.', 1)[0] + '-chord.txt', 'w').write(str(CHORD))      # for the film: the brush keeps time too
if len(sys.argv) > 2: save(sys.argv[2] + '/club.wav', club * .8); save(sys.argv[2] + '/orchestra.wav', orchestra * .8); save(sys.argv[2] + '/dive.wav', (dive + hit) * .8); save(sys.argv[2] + '/choir.wav', voices * .8)
