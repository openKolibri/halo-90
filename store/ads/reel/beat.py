#!/usr/bin/env python3
"""The reel's music: 15 seconds of dark techno, 8 bars at 128 BPM, made from sums and noise. Nothing is sampled.

    beat.py out.wav        needs numpy and scipy
"""
import sys
import numpy as np
from scipy.signal import butter, sosfilt, fftconvolve
SR, BPM = 48000, 128
R, PAD, DRIVE = (float(v) for v in (sys.argv[2:5] or (.30, .9, 1.1)))
BEAT, N = 60 / BPM, 15 * SR
rng = np.random.default_rng(128)
T = lambda s: np.arange(int(s * SR)) / SR
def flt(x, kind, f, order=2): return sosfilt(butter(order, f, kind, fs=SR, output='sos'), x)
def put(out, at, x, gain=1., pan=0.):
    i = int(round(at * SR)); x = x[:max(0, N - i)]
    out[i:i + len(x), 0] += x * gain * np.cos((pan + 1) * np.pi / 4) * 1.414; out[i:i + len(x), 1] += x * gain * np.sin((pan + 1) * np.pi / 4) * 1.414

def kick():
    t = T(.42); f = 47 + 190 * np.exp(-t / .016) + 55 * np.exp(-t / .055)
    x = np.sin(2 * np.pi * np.cumsum(f) / SR) * np.exp(-t / .17) * np.minimum(1, (.42 - t) / .02)
    return np.tanh(2.6 * x + .5 * flt(rng.normal(size=len(t)), 'high', 2500) * np.exp(-t / .004))
def hat(d, f=8200): t = T(d * 5); return flt(rng.normal(size=len(t)), 'high', f, 4) * np.exp(-t / d)
def clap():
    t = T(.35); e = sum(np.exp(-np.clip(t - o, 0, None) / .008) * (t >= o) for o in (0, .011, .023)) + 1.1 * np.exp(-np.clip(t - .03, 0, None) / .09) * (t >= .03)
    return flt(rng.normal(size=len(t)), 'bandpass', (900, 3800)) * e
def metal(f):
    t = T(.5); x = sum(np.sin(2 * np.pi * f * r * t + 2.4 * np.sin(2 * np.pi * f * r * 1.41 * t) * np.exp(-t / .06)) / (i + 1) for i, r in enumerate((1, 1.483, 2.093, 2.756)))
    return x * np.exp(-t / .085)
def stab(f, cut):
    t = T(.5); x = sum(np.sign(np.sin(2 * np.pi * f * r * d * t)) for r in (1, 1.1892, 1.4983) for d in (.996, 1.005)) / 6
    return flt(x, 'low', cut, 4) * np.exp(-t / .13)
def room(x, seconds, low=250, high=5000):
    t = T(seconds); ir = np.stack([flt(flt(rng.normal(size=len(t)), 'high', low), 'low', high) * np.exp(-t / (seconds / 5)) for _ in (0, 1)], 1); ir /= np.sqrt((ir ** 2).sum(0))
    return np.stack([fftconvolve(x[:, c], ir[:, c])[:N] for c in (0, 1)], 1)

kicks, drums, dark = (np.zeros((N, 2)) for _ in range(3))
at = lambda bar, sixteenth: (bar * 16 + sixteenth) * BEAT / 4
K = kick()
for bar in range(8):
    for b in range(4):
        if bar == 5 and b == 3: continue                     # a breath before the last third
        put(kicks, at(bar, 4 * b), K)
    if bar == 5:
        for s in (13, 14, 15): put(kicks, at(bar, s), K[:int(.1 * SR)] * np.linspace(1, 0, int(.1 * SR)), .45)
    if bar == 7:                                             # the last bar: one hit, its echo, and the kick alone, which leads round to the first bar
        for b in range(3): put(drums, at(bar, 4 * b + 2), hat(.05), .20 - .05 * b, .12)
        continue
    if bar >= 1:
        for b in range(4): put(drums, at(bar, 4 * b + 2), hat(.055), .30, .12)
    if bar >= 2:
        for s in range(16): put(drums, at(bar, s), hat(.014, 9500), (.05, .10, .07, .13)[s % 4], (-.4, .4)[s % 2])
        for s in (4, 12): put(drums, at(bar, s), clap(), .20, -.05)
    for s, f in ((3, 311), (6, 233), (11, 311), (14, 466)) if bar >= 1 else ((11, 311),): put(dark, at(bar, s), metal(f), .11, (-.5, .5)[s % 2])
    if bar >= 3:
        for s in (2, 5, 10, 13): put(dark, at(bar, s), stab(55 * 2 ** (1 / 12 * (0 if s < 10 else 1)), 500 + 330 * (bar - 3) + 60 * s), .34)
# the rumble under it: the kick in a big room, low, and out of the kick's way
wet = room(kicks, 1.6, 30, 260); rumble = np.tanh(2.2 * np.stack([flt(wet[:, c], 'low', 105, 4) for c in (0, 1)], 1) / np.abs(wet).max() * 2)
duck = np.ones(N)
for bar in range(8):
    for b in range(4):
        if bar == 5 and b == 3: continue
        i = int(at(bar, 4 * b) * SR); t = np.arange(min(int(BEAT * SR), N - i)) / SR; duck[i:i + len(t)] = np.minimum(1, .06 + (t / .24) ** 1.6)
t = np.arange(N) / SR
drone = sum(np.sin(2 * np.pi * f * t + p) * (.6 + .4 * np.sin(2 * np.pi * r * t + p)) for f, p, r in ((55, 0, .13), (82.6, 1, .19), (58.27, 2, .11), (110.4, 3, .23)))
air = flt(rng.normal(size=N), 'bandpass', (300, 1400)) * (.25 + .75 * (t / 15) ** 2)
rise = flt(rng.normal(size=N), 'high', 3000) * np.where((t > at(5, 0)) & (t < at(6, 0)), ((t - at(5, 0)) / (4 * BEAT)) ** 3, 0)
pad = np.stack([.05 * drone + .035 * air + .10 * rise, .05 * np.roll(drone, 700) + .035 * np.roll(air, 900) + .10 * np.roll(rise, 300)], 1)
hit = np.zeros((N, 2)); put(hit, at(7, 0), metal(116) + stab(27.5, 900)[:int(.5 * SR)], .5); put(hit, at(6, 0), hat(.35, 5000), .22)
send = drums * .35 + dark * 1.0 + hit * 1.4
mix = .92 * kicks + (R * rumble + PAD * pad + .9 * dark) * duck[:, None] + .95 * drums + hit + .30 * room(send, 2.6) * (.4 + .6 * duck[:, None])
mix = np.stack([flt(mix[:, c], 'high', 28) for c in (0, 1)], 1)
mix = np.tanh(DRIVE * mix / np.percentile(np.abs(mix), 99.7)) 
fade = np.ones(N); n = int(.012 * SR); fade[-n:] = np.linspace(1, 0, n); fade[:96] = np.linspace(0, 1, 96)
mix = mix * fade[:, None] * .75 / np.abs(mix).max()
import wave
with wave.open(sys.argv[1], 'wb') as w: w.setnchannels(2); w.setsampwidth(2); w.setframerate(SR); w.writeframes((mix * 32767).astype('<i2').tobytes())
