#!/usr/bin/env python3
"""Check a finished reel: check.py reel.mp4 diodes.json. Size, length, sound level, and whether the light in the picture keeps to the music."""
import sys, json, subprocess as sp
import numpy as np
f = sys.argv[1]; run = lambda *a: sp.run(a, capture_output=True, text=True)
info = json.loads(run('ffprobe', '-v', 'error', '-count_frames', '-show_streams', '-show_format', '-of', 'json', f).stdout)
v, a = (next(s for s in info['streams'] if s['codec_type'] == k) for k in ('video', 'audio'))
print(v['codec_name'], v['width'], v['height'], v['pix_fmt'], v['r_frame_rate'], 'frames', v['nb_read_frames'], '| sound', a['codec_name'], a['sample_rate'], a['channels'], '| seconds', info['format']['duration'], '| MB', round(int(info['format']['size']) / 1e6, 1))
print([l.strip() for l in run('ffmpeg', '-hide_banner', '-i', f, '-af', 'ebur128=peak=true:framelog=quiet', '-vn', '-f', 'null', '-').stderr.splitlines() if 'I:' in l or 'Peak:' in l])
px = np.frombuffer(sp.run(['ffmpeg', '-v', 'error', '-i', f, '-vf', 'scale=108:192:flags=area', '-pix_fmt', 'rgb24', '-f', 'rawvideo', '-'], capture_output=True).stdout, 'u1').reshape(-1, 192, 108, 3).astype(float)
pcm = np.frombuffer(sp.run(['ffmpeg', '-v', 'error', '-i', f, '-ac', '1', '-ar', '48000', '-f', 's16le', '-'], capture_output=True).stdout, '<i2').astype(float)
low = np.abs(np.fft.rfft(pcm[:len(pcm) // 1600 * 1600].reshape(-1, 1600) * np.hanning(1600), axis=1))[:, 1:5].sum(1); n = min(len(px), len(low))
red = np.clip(px[:n, :, :, 0] - 1.3 * px[:n, :, :, 1], 0, None).mean((1, 2)); led = np.array(json.load(open(sys.argv[2]))).sum(1)[:n]
flat = lambda x: x / np.convolve(np.pad(x, 14, 'edge'), np.ones(29) / 29, 'valid')
m = slice(3, int(n * .85)); r, d, s = flat(red)[m], flat(led)[m], flat(low[:n])[m]; c = lambda a, b: round(float(np.corrcoef(a, b)[0, 1]), 2)
print('red in the picture against the LEDs', c(r, d), '| against the bass, by frames of delay', {k: c(r[k:], s[:len(s) - k]) for k in range(0, 8)})
print('black or frozen frames', int((px.mean((1, 2, 3)) < 4).sum()), int((np.abs(np.diff(px, axis=0)).mean((1, 2, 3)) < .02).sum()))
