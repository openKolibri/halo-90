"""Change one parameter at a time in the saved parts and report which still build, in ranges.csv.

    python3 ranges.py [part ...]

A part passes when SolidCraft rebuilds it without an error as a single solid. That says the
model still works, not that the resized part is a good design.
"""
import concurrent.futures, csv, json, subprocess, sys
from pathlib import Path
sys.dont_write_bytecode = True
import build

ROOT = Path(__file__).resolve().parent
TRIALS = {
    'backCover': dict(boardD=[23.6, 24.4], boardT=[.6, 1, 1.6], fit=[.05, .15], layer=[.15, .25], cupIn=[.25, .45], loopR=[.6, .8], loopT=[1.3, 1.6], cellRoom=[10.1, 10.25]),
    'ejector': dict(fit=[.05, .15], layer=[.15, .25], cellRoom=[10.1, 10.25]),
    'cover': dict(boardD=[20, 22, 26, 28], wall=[1, 1.1, 1.5, 2], eyeD=[1, 1.5], boardT=[.6, .7, 1, 1.6], fit=[.05, .2], cavity=[1.5, 2.2], micGap=[.1, .5]),
    'earringHoop': dict(boardD=[20, 22, 26, 28], layer=[.1, .3], nozzle=[.3, .5], eyeD=[1, 1.5], boardT=[.6, 1], fit=[.05, .2]),
    'caseTop': dict(boardD=[22, 26], caseL=[70, 80], caseW=[42], largeD=[4, 6], skin=[2.4], fit=[.2]),
    'caseBottom': dict(boardD=[22, 26], caseL=[70, 80], caseW=[42], largeD=[4, 6], skin=[2.4], fit=[.2]),
    'alignBase': dict(boardD=[22, 23, 26], toolT=[10], toolFit=[.3], fit=[.2], nozzle=[.5], eyeD=[1.5]),
    'alignTop': dict(boardD=[22, 26], toolT=[10], fit=[.2], boardT=[1]),
    'earwire': dict(wireD=[.7, .9], ringID=[2], wireScale=[.95, 1.05, 1.1]),
    'lever': dict(wireD=[.75, .78, .9, 1], metal=[.12, .15, .2], wireScale=[.95, 1.05]),
    'rivet': dict(wireD=[.7, .9], metal=[.2]),
    'magnetJig': dict(largeD=[4, 6]), 'magnet5': dict(largeD=[6]), 'magnet2': dict(smallD=[3]),
    'cell': dict(cellD=[16], cellH=[2.5]), 'arrow': dict(layer=[.3]),
}

def trial(job):
    part, parameter, value = job
    run = subprocess.run([build.CLI, 'eval', str(ROOT / f'models/{part}.sc'), '--param', f'{parameter}={value}'],
                         capture_output=True, text=True)
    bodies = json.loads(run.stdout)['bodies'] if run.returncode == 0 else []
    result = 'ok' if len(bodies) == 1 else f'{len(bodies)} solids' if bodies else 'does not build'
    return [part, parameter, value, result, round(sum(b['volume_mm3'] for b in bodies), 2) if bodies else '']

names = sys.argv[1:] or list(TRIALS)
jobs = [(n, k, v) for n in names for k, values in TRIALS[n].items() for v in values]
with concurrent.futures.ThreadPoolExecutor(4) as pool:
    rows = list(pool.map(trial, jobs))
for row in rows:
    if row[3] != 'ok': print(*row)
print(sum(r[3] == 'ok' for r in rows), 'of', len(rows), 'passed')
if not sys.argv[1:]:
    with open(ROOT / 'ranges.csv', 'w', newline='') as f:
        csv.writer(f, lineterminator='\n').writerows([['part', 'parameter', 'value', 'result', 'volume_mm3'], *rows])
