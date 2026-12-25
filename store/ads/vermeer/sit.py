#!/usr/bin/env python3
"""Make the third sitter: sit.py girl.jpg out.png

Vermeer's Girl with a Pearl Earring, about 1665 (Mauritshuis, The Hague; public domain), brought to life size on the reel's
canvas, 6 px to the millimetre, with the lobe of her ear where the earring hangs. The pearl is taken off and the cracks of 350
years are closed, for the painting to be made anew.
"""
import os, sys
import numpy as np
from PIL import Image
from scipy.ndimage import gaussian_filter as blur, median_filter, minimum_filter as low, maximum_filter as high
X0, Y0, X1, Y1 = map(int, os.environ.get('HALO_CANVAS', '187,-221,2227,3292').split(',')); HOLE = 1309, 1526; LOBE = 623.9, 582.4; BIG = 3.          # the lobe on a print 1000 px wide; canvas px to a px of the print
def main():
    im = Image.open(sys.argv[1]).convert('RGB'); k = im.width / 1000; box = [(LOBE[0] + (X0 - HOLE[0]) / BIG) * k, (LOBE[1] + (Y0 - HOLE[1]) / BIG) * k, (LOBE[0] + (X1 - HOLE[0]) / BIG) * k, (LOBE[1] + (Y1 - HOLE[1]) / BIG) * k]
    print('from the picture', [round(b) for b in box], 'of', im.size); u = im.width / 3000
    l, t, r, b = max(int(np.ceil(-box[0] / u)), 0), max(int(np.ceil(-box[1] / u)), 0), max(int(np.ceil((box[2] - im.width) / u)), 0), max(int(np.ceil((box[3] - im.height) / u)), 0)          # a canvas larger than the picture: carry its edge on
    a = np.asarray(im.resize((X1 - X0 - l - r, Y1 - Y0 - t - b), Image.LANCZOS, box=(max(box[0] + l * u, 0), max(box[1] + t * u, 0), min(box[2] - r * u, im.width), min(box[3] - b * u, im.height))), 'f4') / 255; a = np.pad(a, ((t, b), (l, r), (0, 0)), 'edge')
    # cracks: thin lines darker or lighter than what is on both sides
    y = a.mean(2); closed = low(high(blur(y, .6), 11), 11); opened = high(low(blur(y, .6), 11), 11); thin = np.clip((np.maximum(closed - y, y - opened) - .012) / .03, 0, 1)
    eyes = np.zeros_like(y); vv, uu = np.mgrid[Y0:Y1, X0:X1]; at = lambda x, y_: (HOLE[0] + (x - LOBE[0]) * BIG, HOLE[1] + (y_ - LOBE[1]) * BIG)
    for (cx, cy), rx, ry in ((at(345, 445), 75, 60), (at(455, 465), 120, 75), (at(390, 622), 150, 95)): eyes = np.maximum(eyes, np.clip(1.6 - np.hypot((uu - cx) / rx, (vv - cy) / ry), 0, 1))
    smooth = np.dstack([median_filter(a[:, :, c], 11) for c in range(3)]); m = (blur(thin, 1.2) * (1 - eyes))[:, :, None].clip(0, 1); a = a * (1 - m) + smooth * m
    # the pearl: her neck and the dark behind it meet along a soft line from the lobe down to the collar
    cx, cy = at(628, 648); gone = np.clip((1.08 - np.hypot((uu - cx) / 78, (vv - cy) / 98)) / .10, 0, 1) * np.clip((1812 - vv) / 8, 0, 1); g = np.random.default_rng(4)
    for r in range(int(cy - Y0 - 112), int(cy - Y0 + 112)):
        l, m = int(cx - X0 - 78 * 1.12), int(cx - X0 + 78 * 1.12); left, right = (np.median(a[r - 9:r + 10, q].reshape(-1, 3), 0) for q in (slice(l - 34, l), slice(m, m + 34)))
        x = uu[r] - np.interp(r + Y0, (1592, 1700, 1794), (1324, 1338, 1369)); t = (1 / (1 + np.exp(-x / 7)))[:, None]; shade = 1 - .30 * np.exp(-(np.minimum(x, 0) / 40) ** 2)[:, None]
        a[r] += ((left * shade * (1 - t) + right * t) * (1 + g.normal(0, .02, (len(x), 1))) - a[r]) * gone[r][:, None]
    Image.fromarray((np.clip(a, 0, 1) * 255 + .5).astype('u1')).save(sys.argv[2])
if __name__ == '__main__': main()
