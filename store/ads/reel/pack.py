#!/usr/bin/env python3
"""pack.py folder out: the .npy pairs of scene.py's --film frames as small .npz files for reel.py (passes/film)."""
import sys, numpy as np
from pathlib import Path
src, out = Path(sys.argv[1]), Path(sys.argv[2]); out.mkdir(parents=True, exist_ok=True)
short = lambda a: (a.astype('f2').view('u2') + 8 & 0xfff0).view('f2')                       # six bits of fineness are plenty for a film
for f in sorted(src.glob('*-lamps.npy')):
    n = f.name[:4]; led = src / f'{n}-leds.npy'
    np.savez_compressed(out / f'{n}.npz', lamps=short(np.load(f)), leds=short(np.load(led)[:, :, :3].astype('f4').mean(2))); f.unlink(); led.unlink(); print('packed', n)
