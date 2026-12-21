"""The magnetic field of necklace case C as its lid slides shut: field lines for render.py, flat maps and two charts.

    <python with numpy and matplotlib> magnet_field.py             FreeCAD's own Python has both
    <python with numpy and matplotlib> magnet_field.py snap        the lid snapping shut: C-snap.npz, for render.py to film
    <python with numpy and matplotlib> magnet_field.py video       the film from the frames it rendered (needs ffmpeg)

Reads generated/necklace-case/info.json, so run ../solidcraft/necklace_case.py first. Writes C-field.json beside it
(the lines that render.py draws) and necklace-case-C-field-map.png and necklace-case-C-pull.png in docs/concepts.

Each magnet is a uniformly magnetised N35 cylinder, Br = 1.17 T, whose field has an exact formula (Derby and Olbert,
2010). The fields add up. Steel is left out: the two battery cans, the chain, the jump ring and the printer's sheet
would each bend the lines near them. Millimetres and gauss, in the case's own axes: the lid slides out towards -y.
"""
import json, math, os, shutil, subprocess, sys, tempfile
from concurrent.futures import ProcessPoolExecutor
from pathlib import Path
import numpy as np
HERE = Path(__file__).resolve().parent
DATA, DOCS = HERE.parent / 'solidcraft/generated/necklace-case', HERE.parent.parent / 'docs/concepts'
BR = 11700.                                     # gauss, a typical N35
MU0 = 4e-7 * math.pi
C = json.loads((DATA / 'info.json').read_text())['C']
HALL = (C['hall'][0], C['ring_y'] + C['hall'][1], 10.5)         # about the middle of the sensor's package
Y, Z = np.array([0., 1, 0]), np.array([0., 0, 1])

def cel(k, p, c, s):
    """Generalised complete elliptic integral C(k, p, c, s), by Bulirsch's method, for arrays with p > 0."""
    k = np.maximum(np.abs(k), 1e-9)
    p = np.sqrt(np.broadcast_to(p, k.shape).astype(float))
    c = np.broadcast_to(c, k.shape).astype(float); s = np.broadcast_to(s, k.shape) / p
    em, kk, e = np.ones_like(k), k, k
    for _ in range(12):
        f = c; c = c + s / p; g = e / p
        s = 2 * (s + f * g); p = p + g
        g = em; em = kk + em
        if np.all(np.abs(g - kk) <= g * 1e-10): break
        kk = 2 * np.sqrt(e); e = kk * em
    return math.pi / 2 * (s + c * em) / (em * (em + p))

def disc_field(at, centre, axis, r, h):
    """Gauss at the points `at` (n, 3), from one magnet of radius r and thickness h."""
    d = at - centre
    z = d @ axis; side = d - z[:, None] * axis
    rho = np.maximum(np.linalg.norm(side, axis=1), 1e-7)
    rho = np.where(np.abs(rho - r) < 1e-6, r + 1e-6, rho)
    out, along = np.zeros_like(z), np.zeros_like(z)
    gamma = (r - rho) / (r + rho)
    for sign, zz in ((1, z + h / 2), (-1, z - h / 2)):
        root = np.sqrt(zz ** 2 + (rho + r) ** 2)
        k = np.sqrt((zz ** 2 + (r - rho) ** 2) / (zz ** 2 + (r + rho) ** 2))
        out += sign * r / root * cel(k, 1., 1., -1.)
        along += sign * zz / root * r / (r + rho) * cel(k, gamma ** 2, 1., gamma)
    return BR / math.pi * (out[:, None] * side / rho[:, None] + along[:, None] * axis)

def magnets(out):
    """(centre, axis, radius, thickness, which) with the lid `out` mm from shut. All four closing magnets face one way."""
    back = np.array([0, -out, 0])
    found = [(np.array(c), Y, 2.5, 3., 'tray') for c in C['tray_magnets']]
    found += [(np.array(c) + back, Y, 2.5, 3., 'lid') for c in C['lid_magnets']]
    return found + [(np.array([HALL[0], HALL[1], C['sleep'] + .5]) + back, Z, 1., 1., 'sleep')]

def field(at, mags):
    at = np.atleast_2d(np.asarray(at, float))
    return sum(disc_field(at, *m[:4]) for m in mags)

def face(m, sign, rings=24, spokes=48):
    """Points and areas over one flat face of a magnet."""
    c, axis, r, h, _ = m
    rr, a = np.meshgrid((np.arange(rings) + .5) / rings * r, (np.arange(spokes) + .5) / spokes * math.tau)
    u = np.array([1., 0, 0]); v = np.cross(axis, u)
    pts = c + sign * h / 2 * axis + rr.ravel()[:, None] * (np.cos(a).ravel()[:, None] * u + np.sin(a).ravel()[:, None] * v)
    return pts, rr.ravel() * r / rings * math.tau / spokes

def pull(out):
    """Newtons on the lid's magnets from the tray's: positive towards shut. The magnets' faces as charged sheets."""
    m = magnets(out); tray = [x for x in m if x[4] == 'tray']; total = np.zeros(3)
    for x in m:
        if x[4] == 'tray': continue
        for sign in (1, -1):
            pts, area = face(x, sign)
            total += sign * (field(pts, tray) * 1e-4 * area[:, None] * 1e-6).sum(0) * BR * 1e-4 / MU0
    return total

def step(p, mags, way, ds):
    def unit(q):
        b = field(q, mags)
        return way[:, None] * b / np.maximum(np.linalg.norm(b, axis=1), 1e-9)[:, None]
    ds = np.reshape(ds, (-1, 1))
    a = unit(p); b = unit(p + ds * a / 2); c = unit(p + ds * b / 2); d = unit(p + ds * c)
    return p + ds * (a + 2 * b + 2 * c + d) / 6

def trace(seeds, mags, home, ds=.12, limit=1200, weak=2.):
    """Follow each seed both ways until the line comes home, weakens below `weak` gauss or gets too long."""
    halves = []
    for sense in (1., -1.):
        p = seeds.copy(); way = np.full(len(p), sense); path = [p.copy()]; live = np.ones(len(p), bool); stop = np.full(len(p), limit); pace = np.full(len(p), ds)
        for i in range(1, limit + 1):
            q = p.copy(); q[live] = step(p[live], mags, way[live], pace[live]); p = q; path.append(p.copy())
            done = live & (i > 12) & (np.linalg.norm(p - seeds, axis=1) < ds)
            if i % 5 == 0:
                b = np.linalg.norm(field(p, mags), axis=1); done |= live & (b < weak)
                pace = ds * np.clip((200 / np.maximum(b, 1e-3)) ** (1 / 3), 1, 4)       # longer steps where the field is weak and smooth
            stop[done] = i; live &= ~done
            if not live.any(): break
        halves.append((np.array(path), stop))
    lines = []
    for n in range(len(seeds)):
        (f, i), (b, j) = halves
        closed = np.linalg.norm(f[i[n], n] - seeds[n]) < 1.5 * ds and i[n] > 12
        pts = np.vstack([f[:i[n], n], seeds[n]]) if closed else np.vstack([b[j[n]:0:-1, n], f[:i[n] + 1, n]])
        lines.append(pts)
    return lines

def lines_at(out):
    """Lines spread evenly by flux over the middle of each magnet. Those the lid and tray share are drawn once."""
    mags, found = magnets(out), []
    for m in mags:
        c, axis, r, h, which = m
        rings = ((.25, 1), (.55, 6), (.85, 10)) if which != 'sleep' else ((.3, 3), (.8, 7))
        u = np.array([1., 0, 0]); v = np.cross(axis, u)
        seeds = np.array([c + r * k * (math.cos(t) * u + math.sin(t) * v) for k, n in rings for t in [math.tau * (i + .5) / n for i in range(n)]])
        tray = [x for x in mags if x[4] == 'tray']
        for pts in trace(seeds, mags, c):
            if which == 'lid' and any((lambda d: ((np.abs(d @ x[1]) < .15) & (np.linalg.norm(d - np.outer(d @ x[1], x[1]), axis=1) < x[2])).any())(pts - x[0]) for x in tray): continue
            b = np.linalg.norm(field(pts, mags), axis=1)
            keep = slice(None, None, 2)
            found.append(dict(points=np.round(pts[keep], 3).tolist(), gauss=np.round(b[keep], 1).tolist(), magnet=which))
    return out, found

def check():
    """The exact formula against the same magnet as sheets of point charges, and against zero flux through a box."""
    rng = np.random.default_rng(1); m = magnets(0)[0]
    pts = m[0] + rng.uniform(-9, 9, (300, 3)); d = pts - m[0]
    pts = pts[(np.abs(d[:, 1]) > 2.5) | (np.hypot(d[:, 0], d[:, 2]) > 3.5)]
    total = np.zeros_like(pts)
    for sign in (1, -1):
        q, a = face(m, sign, 60, 120)
        for i, p in enumerate(pts):
            e = p - q; total[i] += sign * (a[:, None] * e / np.linalg.norm(e, axis=1)[:, None] ** 3).sum(0) * BR / (4 * math.pi)
    exact = field(pts, [m]); off = np.linalg.norm(exact - total, axis=1) / np.linalg.norm(total, axis=1)
    print(f'exact against point charges: worst {off.max():.2%} at {len(pts)} points')
    p = m[0] + rng.uniform(-1.5, 1.5, (50, 3)) * [1, .9, 1]; h = 1e-3; everything = magnets(3)
    div = sum((field(p + h * e, everything) - field(p - h * e, everything))[:, i] for i, e in enumerate(np.eye(3))) / (2 * h)
    print(f'divergence inside the magnet: {np.abs(div).max():.2g} G/mm of about {np.linalg.norm(field(p, everything), axis=1).mean():.0f} G')

BLUES = ['#ffffff', '#cfe4fb', '#9cc8f6', '#67a9ef', '#338ced', '#1c66ba', '#124684', '#0a2a52']
INK, SECOND, GRID = '#191919', '#666666', '#e7e7e7'
BLUE, ORANGE = '#257de0', '#f47230'
MAPS = (10, 3, 1, 0)                            # lid positions of the flat maps, mm from shut
LINES = (10, 3, 0)                              # and of the lines drawn in 3D

def outlines():
    """The tray, the lid, the chain well and the ring in plan, from necklace_case.py."""
    sys.path.insert(0, str(HERE.parent / 'solidcraft'))
    sys.dont_write_bytecode = True
    import necklace_case as n
    return n.slide_shapes(n.SLIDE), n

def flat_map(out):
    """|B| over the plane through the middle of the closing magnets, and lines in it. They stay in the plane, but for
    the little that the sleep magnet above it adds."""
    z = C['tray_magnets'][0][2]; mags = magnets(out)
    x, y = np.meshgrid(np.linspace(-26, 26, 261), np.linspace(-46, 27, 366))
    b = np.linalg.norm(field(np.column_stack([x.ravel(), y.ravel(), np.full(x.size, z)]), mags), axis=1).reshape(x.shape)
    flat = [m for m in mags if m[4] != 'sleep']
    seeds = np.array([m[0] + [2.5 * k, 0, 0] for m in flat for k in (-.9, -.6, -.3, 0.02, .3, .6, .9)])
    return out, x, y, b, trace(seeds, flat, None, ds=.15, limit=900, weak=1.5)

def draw_maps(maps):
    import matplotlib; matplotlib.use('Agg')
    import matplotlib.pyplot as plt
    from matplotlib.colors import LinearSegmentedColormap, LogNorm
    from matplotlib.patches import Rectangle
    plt.rcParams.update({'font.family': 'Helvetica Neue', 'font.size': 11, 'text.color': INK, 'axes.edgecolor': GRID})
    (outline, along, ring, chain), n = outlines()
    gx, gy = np.meshgrid(np.linspace(-26, 26, 209), np.linspace(-46, 27, 293))
    grid = lambda f, back=0: np.array([[f(p, q + back) for p, q in zip(a, b)] for a, b in zip(gx, gy)])
    whole, well, nest = grid(outline), grid(chain), grid(ring)
    fig, axes = plt.subplots(1, 4, figsize=(15, 6.3), sharey=True)
    fig.subplots_adjust(left=.015, right=.91, top=.80, bottom=.02, wspace=.04)
    cmap = LinearSegmentedColormap.from_list('field', BLUES)
    for ax, (out, x, y, b, lines) in zip(axes, maps):
        im = ax.pcolormesh(x, y, b, norm=LogNorm(1, 10000), cmap=cmap, shading='gouraud', rasterized=True)
        for l in lines: ax.plot(l[:, 0], l[:, 1], color='#ffffff', lw=2.2, alpha=.55, zorder=2); ax.plot(l[:, 0], l[:, 1], color=INK, lw=.8, zorder=3)
        style = dict(colors=SECOND, linewidths=1.3, zorder=4)
        tray = np.maximum(whole, C['end'] - gy)
        lip = np.maximum(grid(outline, out), gy - C['end'] + out)
        ax.contour(gx, gy, tray, [0], **style); ax.contour(gx, gy, lip, [0], colors='#c42f30', linewidths=1.6, zorder=4)
        ax.contour(gx, gy, well, [0], **style); ax.contour(gx, gy, nest, [0], **style)
        for c, axis, r, h, which in magnets(out):
            if which != 'sleep': ax.add_patch(Rectangle((c[0] - r, c[1] - h / 2), 2 * r, h, fc='#ffffff', ec=INK, lw=1.4, zorder=5)); [ax.text(c[0], c[1] + s * .72, t, ha='center', va='center_baseline', fontsize=6.5, zorder=6) for s, t in ((1, 'N'), (-1, 'S'))]
        ax.text(0, 15.5, 'chain well', ha='center', color=INK, fontsize=10.5, zorder=7, bbox=dict(fc='white', ec='none', alpha=.75, pad=1.5))
        ax.text(0, -8.8, 'board', ha='center', color=INK, fontsize=10.5, zorder=7, bbox=dict(fc='white', ec='none', alpha=.75, pad=1.5))
        ax.set(xlim=(-26, 26), ylim=(-46, 27), aspect='equal', xticks=[], yticks=[])
        ax.set_title('Shut' if out == 0 else f'{out} mm open', fontsize=13, loc='left', pad=22)
        ax.text(0, 1.015, f'pull {pull(out)[1]:.1f} N', transform=ax.transAxes, color=SECOND, fontsize=11)
    fig.text(.015, .95, 'As the lid shuts, the field lines of the facing magnets join across the seam', fontsize=16, weight='bold')
    fig.text(.015, .912, "Case C from above, cut through the middle of the closing magnets. Grey: tray. Red: the lid's lip. Magnets only; steel parts are left out.", color=SECOND, fontsize=11.5)
    bar = fig.colorbar(im, cax=fig.add_axes([.925, .05, .012, .66])); bar.outline.set_visible(False)
    bar.set_ticks([1, 10, 100, 1000, 10000], labels=['1', '10', '100', '1,000', '10,000']); bar.ax.tick_params(length=0, colors=SECOND)
    fig.text(.925, .735, 'Field, gauss', color=SECOND, fontsize=11)
    fig.savefig(DOCS / 'necklace-case-C-field-map.png', dpi=130, facecolor='white'); plt.close(fig)

def draw_pull():
    import matplotlib; matplotlib.use('Agg')
    import matplotlib.pyplot as plt
    plt.rcParams.update({'font.family': 'Helvetica Neue', 'font.size': 11, 'text.color': INK})
    o = np.linspace(0, 12, 241); f = np.array([pull(k)[1] for k in o[::2]])
    b = np.array([np.linalg.norm(field(HALL, magnets(k))[0]) for k in o])
    fig, (a, c) = plt.subplots(2, 1, figsize=(9, 8.4), sharex=True)
    fig.subplots_adjust(left=.075, right=.95, top=.87, bottom=.075, hspace=.42)
    for ax in (a, c):
        ax.spines[['top', 'right', 'left']].set_visible(False); ax.spines['bottom'].set_color(GRID)
        ax.grid(axis='y', color=GRID, lw=.8); ax.set_axisbelow(True); ax.tick_params(length=0, colors=SECOND, labelbottom=True)
    a.plot(o[::2], f, color=BLUE, lw=2.2); a.set(ylim=(0, 6), xlim=(0, 12))
    for k in (0, 1, 2, 5):
        v = pull(k)[1]; a.plot(k, v, 'o', ms=8, mfc=BLUE, mec='white', mew=2, clip_on=False, zorder=5)
        a.annotate(f'{v:.1f} N' + (' shut' if k == 0 else f' at {k} mm'), (k, v), (9, 5), textcoords='offset points')
    a.set_title('Pull towards shut, newtons', loc='left', fontsize=12, weight='bold')
    c.axhspan(10, 50, color='#efefef', lw=0); c.plot(o, b, color=BLUE, lw=2.2); c.axhline(60, color=SECOND, lw=1, ls=(0, (4, 3)))
    c.text(11.95, 66, 'any sensor is asleep above 60', ha='right', color=INK); c.text(11.95, 34, 'wakes somewhere in this band, usually at 25', ha='right', color=INK)
    c.set(ylim=(0, 320), xlabel='Lid open, mm'); c.xaxis.label.set_color(SECOND)
    c.set_title('Field at the hall sensor, gauss', loc='left', fontsize=12, weight='bold')
    fig.text(.075, .955, 'The snap acts over the last few millimetres, and the board sleeps there too', fontsize=14.5, weight='bold')
    fig.text(.075, .925, 'Case C, calculated for N35 magnets, without friction or steel parts', color=SECOND)
    fig.savefig(DOCS / 'necklace-case-C-pull.png', dpi=150, facecolor='white'); plt.close(fig)
    over = lambda g: o[np.nonzero(b > g)[0][-1]]
    print('field at the sensor last above 60, 25, 10 G at', [round(over(g), 2) for g in (60, 25, 10)], 'mm; lowest beyond 4 mm', round(b[80:].min(), 1), 'G; wide open', round(np.linalg.norm(field(HALL, magnets(60))[0]), 1), 'G')

# ---------------------------------------------------------------- the snap, as a film

HAND = .03                                      # m/s: how fast a hand pushes the lid
FRICTION, BOUNCE = .3, .3                       # assumed: PETG on PETG, and the speed kept after hitting the stop
MASS = 7.22e-3 + math.pi * 7.5e-6 * (2 * 2.5 ** 2 * 3 + 1)      # kg: the lid as sliced, and its three magnets
FPS, SLOW = 30, (4, 40, 400)                    # how many times slower: the push, the snap, and the snap again
LOOKS = .025                                    # s: the sensor looks every 50 ms, so it notices 25 ms late on average
FILM = 'necklace-case-C-snap'

def motion():
    """The lid pushed at a steady speed until the magnets pull it away from the hand, then sliding freely, with the
    tray held still. Returns time from that moment (s), mm open, m/s towards shut, and when it first hits the stop."""
    gaps = np.concatenate([np.arange(0, 6, .05), np.arange(6, 30, .25)]); pulls = np.array([pull(g)[1] for g in gaps])
    drag, dt = FRICTION * MASS * 9.81, 2e-6
    x, v, t, free, hit, log = .0225, HAND, 0., None, None, []
    while hit is None or t < hit + .06:
        log.append((t, x * 1e3, v))
        force = np.interp(x * 1e3, gaps, pulls)
        if free is None and force <= drag: x -= v * dt
        else:
            if free is None: free = t
            if x > 0 or v < 0: v += (force - math.copysign(drag, v)) / MASS * dt
            x -= v * dt
            if x <= 0:
                if hit is None: hit = t; print(f'the magnets take over at {np.interp(free, *zip(*[(a, b) for a, b, _ in log[::50]])):.1f} mm; {1e3 * (t - free):.0f} ms later the lid hits the stop at {v:.2f} m/s')
                x, v = 0., -BOUNCE * v if v > .01 else 0.
        t += dt
    log = np.array(log)
    return log[:, 0] - free, log[:, 1], log[:, 2], hit - free, gaps, pulls

def timeline():
    """One row a frame: real time, mm open, m/s, newtons, times slower, LEDs lit, and which of the two cameras."""
    t, x, v, hit, gaps, pulls = motion()
    at = lambda q: (np.interp(q, t, x), np.interp(q, t, v))
    gap = np.linspace(0, 12, 481); seen = np.array([np.linalg.norm(field(HALL, magnets(g))[0]) for g in gap])
    dark = t[np.nonzero(x <= gap[np.nonzero(seen >= 35)[0][-1]])[0][0]] + LOOKS       # a typical sensor switches at 35 G
    rows, step = [], 1 / FPS
    def play(a, b, slow, view):
        for q in np.arange(a, b, step / slow):
            px, pv = at(q); rows.append((q, px, pv, np.interp(px, gaps, pulls), slow, 1. if q < dark or view else 0., view))
    play(t[0], 0, SLOW[0], 0)
    play(0, hit + .045, SLOW[1], 0)
    six = t[np.nonzero(x <= 6)[0][0]]
    play(six, hit + .0045, SLOW[2], 1)
    return np.array(rows), hit

def trace_all(outs):
    """The same seeds as lines_at, for many lid positions at once: the lid's magnets are fixed in the lid, so their
    field at a point is that of the shut lid, `out` mm further in. Nothing is dropped here, so no line pops in or out:
    where a pair's lines have joined, the two halves' lines lie on top of each other."""
    still = [m for m in magnets(0) if m[4] == 'tray']; moving = [m for m in magnets(0) if m[4] != 'tray']
    seeds, lag = [], []
    for o in outs:
        for c, axis, r, h, which in magnets(o):
            u = np.array([1., 0, 0]); v = np.cross(axis, u)
            for k, n in ((.25, 1), (.55, 6), (.85, 10)) if which != 'sleep' else ((.3, 3), (.8, 7)):
                for i in range(n):
                    a = math.tau * (i + .5) / n; seeds.append(c + r * k * (math.cos(a) * u + math.sin(a) * v)); lag.append(o)
    seeds, lag = np.array(seeds), np.array(lag)
    shift = lag[:, None] * Y
    def b_at(p, who): return sum(disc_field(p, *m[:4]) for m in still) + sum(disc_field(p + shift[who], *m[:4]) for m in moving)
    halves, ds = [], .2
    for sense in (1., -1.):
        p = seeds.copy(); live = np.arange(len(p)); pace = np.full(len(p), ds); path, power = [p.copy()], [np.linalg.norm(b_at(p, live), axis=1)]
        last = np.zeros(len(p), int); size = power[0].copy()
        for i in range(1, 700):
            def unit(q, w=live):
                b = b_at(q, w); n = np.linalg.norm(b, axis=1); return sense * b / n[:, None], n
            h = pace[live][:, None]; q = p[live]
            a, n = unit(q); b, _ = unit(q + h * a / 2); c, _ = unit(q + h * b / 2); d, _ = unit(q + h * c)
            size[live] = n; pace[live] = ds * np.clip((200 / n) ** (1 / 3), 1, 4)
            p[live] = q + h * (a + 2 * b + 2 * c + d) / 6
            path.append(p.copy()); last[live] = i
            home = (i > 8) & (np.linalg.norm(p[live] - seeds[live], axis=1) < ds)
            live = live[~(home | (n < 2))]
            if not len(live): break
        halves.append((np.array(path), last))
    (f, i), (b, j) = halves; lines = []
    for n in range(len(seeds)):
        closed = i[n] > 8 and np.linalg.norm(f[i[n], n] - seeds[n]) < 1.5 * ds
        pts = np.vstack([f[:i[n], n], seeds[n]]) if closed else np.vstack([b[j[n]:0:-1, n], f[:i[n] + 1, n]])
        lines.append(np.column_stack([pts, np.linalg.norm(b_at(pts, np.full(len(pts), n)), axis=1)]).astype('f4'))
    each = len(seeds) // len(outs)
    return [lines[k * each:(k + 1) * each] for k in range(len(outs))]

def snap():
    rows, hit = timeline()
    looks = np.round(rows[:, [1, 5, 6]], 3)                       # what each frame shows; the same picture is drawn once
    shown, which = np.unique(looks, axis=0, return_inverse=True)
    outs, back = np.unique(shown[:, 0], return_inverse=True)
    print(len(rows), 'frames,', len(rows) / FPS, 's;', len(shown), 'pictures,', len(outs), 'lid positions', flush=True)
    with ProcessPoolExecutor(6) as pool: traced = [l for part in pool.map(trace_all, np.array_split(outs, 24)) for l in part]
    np.savez_compressed(DATA / 'C-snap.npz', rows=rows, hit=hit, which=which.ravel(), shown=shown, back=back.ravel(),
                        points=np.vstack([l for t in traced for l in t]), lengths=np.array([[len(l) for l in t] for t in traced]))

DARK, LIGHT, DIM, RULE = '#191919', '#efefef', '#9c9c9c', '#303030'

def strip(job):
    """One film frame: the render, with the speed and the pull against real time drawn under it as it goes."""
    n, folder, target = job
    import matplotlib; matplotlib.use('Agg')
    import matplotlib.pyplot as plt
    from PIL import Image
    film = np.load(DATA / 'C-snap.npz'); rows, hit, shown = film['rows'], float(film['hit']), film['shown']
    t, gap, speed, force, slow, lit, view = rows[n]
    part = rows[(rows[:, 6] == view)]; done = rows[(rows[:, 0] <= t) & (rows[:, 0] >= part[0, 0])]
    done = done[np.argsort(done[:, 0], kind='stable')]            # with the finer steps of the second showing, for the peak
    plt.rcParams.update({'font.family': 'Helvetica Neue', 'text.color': LIGHT})
    fig = plt.figure(figsize=(12.8, 2.4), dpi=100, facecolor=DARK)
    if view: say = f'The last {part[0, 1]:.0f} mm again'
    elif t < 0: say = f'Pushed by hand at {HAND * 1e3:.0f} mm/s'
    elif t < hit: say = 'The magnets take over'
    elif lit: say = f'Shut: it hits the stop at {rows[:, 2].max():.1f} m/s'
    else: say = 'The sensor sees the magnet: LEDs off'
    fig.text(.022, .83, say, fontsize=15); fig.text(.022, .70, f'shown {slow:.0f}\u00d7 slower', fontsize=11.5, color=DIM)
    for k, (name, value) in enumerate((('Lid open', f'{abs(gap):.1f} mm'), ('Pull', f'{force:.1f} N'), ('Speed', f'{abs(speed):.2f} m/s'))):
        fig.text(.022 + .1 * k, .40, name, fontsize=11, color=DIM); fig.text(.022 + .1 * k, .19, value, fontsize=19)
    zero = hit if view else 0
    for k, (title, col, top, colour) in enumerate((('Speed, m/s', 2, 1.6, '#338ced'), ('Pull, newtons', 3, 6, '#e76624'))):
        ax = fig.add_axes([.385 + .315 * k, .235, .27, .56], facecolor=DARK)
        ax.plot(1e3 * (done[:, 0] - zero), np.abs(done[:, col]) if col == 2 else done[:, col], color=colour, lw=2.2, solid_capstyle='round')
        ax.plot(1e3 * (t - zero), abs(rows[n, col]), 'o', ms=8, mfc=colour, mec=DARK, mew=2, clip_on=False, zorder=5)
        ax.set(xlim=(1e3 * (part[0, 0] - zero), 1e3 * (part[-1, 0] - zero)), ylim=(0, top), yticks=[0, .5, 1, 1.5] if col == 2 else [0, 2, 4, 6])
        ax.grid(axis='y', color=RULE, lw=.8); ax.set_axisbelow(True); ax.tick_params(length=0, colors=DIM, labelsize=9.5)
        for side in ax.spines.values(): side.set_visible(False)
        fig.text(.385 + .315 * k, .86, title, fontsize=11.5)
        fig.text(.655 + .315 * k, .86, 'ms before and after it hits' if view else 'ms from when the magnets take over', fontsize=9.5, color=DIM, ha='right')
    fig.canvas.draw(); under = Image.fromarray(np.asarray(fig.canvas.buffer_rgba())[..., :3].copy()); plt.close(fig)
    picture = Image.open(Path(folder) / f"{film['which'][n]:04d}.jpg").resize((1280, 720), Image.LANCZOS)
    whole = Image.new('RGB', (1280, 960)); whole.paste(picture, (0, 0)); whole.paste(under, (0, 720)); whole.save(Path(target) / f'{n:04d}.png', compress_level=1)

def video():
    """necklace-case-C-snap.mp4 in docs/concepts, a second's hold at each shut, and a small animated picture of it."""
    folder = DATA.parent / 'film'; film = np.load(DATA / 'C-snap.npz'); total = len(film['rows'])
    missing = [k for k in range(len(film['shown'])) if not (folder / f'{k:04d}.jpg').exists()]
    if missing: raise SystemExit(f'{len(missing)} pictures missing from {folder}: run remote.sh with --film first')
    with tempfile.TemporaryDirectory() as tmp:
        with ProcessPoolExecutor(6) as pool: list(pool.map(strip, [(n, str(folder), tmp) for n in range(total)], chunksize=12))
        for k in range(int(1.3 * FPS)): shutil.copy(f'{tmp}/{total - 1:04d}.png', f'{tmp}/{total + k:04d}.png')
        run = lambda *a: subprocess.run(['ffmpeg', '-y', '-loglevel', 'error', '-framerate', str(FPS), '-i', f'{tmp}/%04d.png', *a], check=True)
        run('-c:v', 'libx264', '-preset', 'slow', '-crf', '19', '-pix_fmt', 'yuv420p', '-movflags', '+faststart', str(DOCS / f'{FILM}.mp4'))
        run('-vf', 'fps=12,scale=600:-1:flags=lanczos,split[a][b];[a]palettegen=max_colors=64:stats_mode=diff[p];[b][p]paletteuse=dither=bayer:bayer_scale=4:diff_mode=rectangle', str(DOCS / f'{FILM}.gif'))

if __name__ == '__main__':
    if 'snap' in sys.argv: snap(); sys.exit()
    if 'video' in sys.argv: video(); sys.exit()
    check()
    with ProcessPoolExecutor(7) as pool:
        plots, lines, maps = pool.submit(draw_pull), pool.map(lines_at, LINES), pool.map(flat_map, MAPS)
        (DATA / 'C-field.json').write_text(json.dumps({str(o): l for o, l in lines}))
        draw_maps(list(maps)); plots.result()
