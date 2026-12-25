#!/usr/bin/env python3
"""Seat the robot in the first portrait's place: sit.py robot.png first-sitter.png out.png. The background and the black
collar are the first sitter's; the head between them is head.py's render."""
import sys
import numpy as np
from PIL import Image, ImageDraw
from scipy.ndimage import gaussian_filter as blur
X0, Y0, X1, Y1 = 330, 290, 1790, 2770
HEAD = [(860, 380), (1130, 380), (1480, 540), (1690, 830), (1800, 1130), (1890, 1290), (1900, 1560), (1800, 1800), (1640, 1880), (1600, 1960), (1180, 1900), (880, 2080), (840, 1960), (640, 1930), (420, 2060), (300, 1950), (290, 1700), (290, 1300), (320, 950), (420, 620), (600, 430)]
COAT = [(872, 2140), (878, 2040), (915, 1985), (1010, 1935), (1140, 1900), (1300, 1882), (1470, 1893), (1580, 1935), (1600, 2050), (1690, 2110), (1800, 2230), (1800, 2790), (300, 2790), (300, 2640), (400, 2390), (560, 2250), (760, 2170)]
def mask(points, soft):
    im = Image.new('L', (X1 - X0, Y1 - Y0)); ImageDraw.Draw(im).polygon([(x - X0, y - Y0) for x, y in points], fill=255); return blur(np.asarray(im, 'f4') / 255, soft)
def main():
    bot = np.asarray(Image.open(sys.argv[1]).convert('RGBA').resize((X1 - X0, Y1 - Y0), Image.LANCZOS), 'f4') / 255
    old = np.asarray(Image.open(sys.argv[2]).convert('RGB').crop((X0, Y0, X1, Y1)), 'f4') / 255
    away = 1 - mask(HEAD, 6); away = np.where(away > .97, 1, 0) * (old.sum(2) < .9)                      # what is background in the first picture, spread to where the head was
    far = np.dstack([blur(old[:, :, c] * away, 130) for c in range(3)]) / (blur(away.astype('f4'), 130) + 1e-4)[:, :, None]
    keep = blur(away.astype('f4'), 30)[:, :, None]; back = old * keep + far * (1 - keep)
    grey = old.mean(2, keepdims=True); coat = np.minimum(old, .20) * .35 + np.minimum(grey, .2) * np.array([.62, .66, .74]) * .65              # the red light on the first collar goes
    a = bot[:, :, 3:]; yy, xx = np.mgrid[Y0:Y1, X0:X1]
    d = np.hypot(xx - 700, (yy - 1120) * .85); light = 1.12 - .50 * np.clip((d - 230) / 800, 0, 1) ** .9                    # the light sinks away from the brow, as on the first portrait
    light = np.maximum(light, .86 * np.exp(-(((xx - 1370) / 190) ** 2 + ((yy - 1420) / 210) ** 2) ** 2))[:, :, None]
    down = np.clip((yy - 1780) / 330, 0, 1)[:, :, None]; jaw = np.exp(-(((xx - 760) / 330) ** 2 + ((yy - 1735) / 120) ** 2) ** 2)[:, :, None]          # and the jaw comes out of the dark
    head = np.clip(np.clip(bot[:, :, :3], 0, 1) ** (.84 - .16 * jaw) * light * (1 - .45 * down) * (1 + .30 * jaw), 0, 1)
    for ex, ey in ((620, 1196), (930, 1204)):                                              # the lenses are red, not pink
        hot = np.exp(-(np.hypot(xx - ex, yy - ey) / 78) ** 6) * np.clip((head[:, :, 0] - 1.12 * head[:, :, 1]) / .10, 0, 1); head[:, :, 1:] *= 1 - .72 * hot[:, :, None]
    out = back * (1 - a) + head * a; m = mask(COAT, 3)[:, :, None]; out = out * (1 - m) + coat * m
    whole = np.zeros((3840, 2160, 3), 'f4') + .04; whole[Y0:Y1, X0:X1] = out
    Image.fromarray((np.clip(whole, 0, 1) * 255 + .5).astype('u1')).save(sys.argv[3]); where = np.zeros((3840, 2160), 'u1'); where[Y0:Y1, X0:X1] = a[:, :, 0] * (1 - m[:, :, 0]) * 255; Image.fromarray(where).save(sys.argv[3].replace('.png', '-mask.png'))
if __name__ == '__main__': main()
