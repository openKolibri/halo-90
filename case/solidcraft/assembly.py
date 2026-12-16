"""Put the parts and the KiCad board together in one SolidCraft design, halo-90-assembly.sc.

    python3 assembly.py            export the board from KiCad, then build the assembly
    python3 assembly.py --keep-board   reuse the last board export
    python3 assembly.py --check    only check the saved assembly for overlapping parts

All parts share one parameter table, so changing boardD there resizes the back cover, hoop,
tools and case together, and the placements below follow. The board itself comes from
KiCad with its tracks, pads, zones, silkscreen and solder mask, and does not resize.
"""
import csv, json, shutil, subprocess, sys
from pathlib import Path
sys.dont_write_bytecode = True
import build

ROOT = Path(__file__).resolve().parent
PCB = ROOT.parents[1] / 'pcb/halo-90.kicad_pcb'
WORK = ROOT / 'generated'            # ignored by git, rebuilt from KiCad
KICAD = shutil.which('kicad-cli') or '/Applications/KiCad/KiCad.app/Contents/MacOS/kicad-cli'
DETAIL = ['--include-tracks', '--include-pads', '--include-zones', '--include-silkscreen',
          '--include-soldermask', '--subst-models', '--cut-vias-in-body']
COLOURS = {'caseTop': '#2f6fd0', 'caseBottom': '#c2185b', 'backCover': '#e8e8ea', 'ejector': '#e8735a', 'earringHoop': '#f2f2f2',
           'alignBase': '#3a3f47', 'alignTop': '#f08a24', 'cell': '#b9bcc2', 'magnet5': '#9fa3a8',
           'magnet2': '#9fa3a8', 'earwire': '#d9b25f', 'lever': '#d9b25f', 'rivet': '#d9b25f'}

# Other holders for the same board. They are not in the assembly, but the renders show them.
WEARABLES = ['glueEarring', 'gluePendant', 'gluePendantPetal', 'glueNecklace', 'backCoverPendant']

def export_board():
    WORK.mkdir(exist_ok=True)
    for kind in ['step', 'glb']:
        subprocess.run([KICAD, 'pcb', 'export', kind, str(PCB), '-f', '-o', str(WORK / f'board.{kind}'), *DETAIL],
                       check=True, capture_output=True)

steps, parameters, made = [], {}, {}

def put(command, **params):
    steps.append(dict(command=command, params=params))

def group(name, at=(0, 0, 0)):
    """An empty component that holds one assembly."""
    put('component.create', name=name, parent='root', activate=False, grounded=False)
    if any(at): put('occurrence.move', occurrence=f'{name}:1', translate=list(at))

def make(name):
    """Build a part in its own component, then park it so the next one is built alone."""
    if name == 'board':
        put('file.insert_step', path=str(WORK / 'board.step'), name='board', parent='root')
        put('occurrence.ground', occurrence='board:1', grounded=False)
    else:
        put('component.create', name=name, parent='root', grounded=False)
        for step in build.commands(build.MODELS[name]):
            p = step['params']
            if step['command'] != 'parameters.add':
                steps.append(step)
            elif parameters.setdefault(p['name'], p['expression']) != p['expression']:
                raise SystemExit(f'{name}: parameter {p["name"]} already has another value')
        put('appearance.assign', components=[name], color=COLOURS[name])
    put('component.activate', component='root')
    put('occurrence.move', occurrence=f'{name}:1', translate=[0, 0, 1000 * (len(made) + 1)])
    made[name] = 0

def place(name, parent, at=None, turns=()):
    """Place a part in an assembly. Parts are shared: every placement shows the same component."""
    made[name] += 1
    occurrence = f'{name}:{made[name]}'
    if made[name] == 1:
        put('occurrence.reparent', occurrence=occurrence, parent=parent)
    else:
        put('occurrence.copy', component=name, parent=parent)
    put('occurrence.move', occurrence=occurrence, to=dict(position=[0, 0, 0]))
    for axis, angle in turns:
        put('occurrence.move', occurrence=occurrence, axis=axis, angle=angle)
    if at: put('occurrence.move', occurrence=occurrence, translate=list(at))

X, Y, Z = [1, 0, 0], [0, 1, 0], [0, 0, 1]
BOARD = '0.045 mm'      # KiCad's z=0 is the bare laminate; copper and mask hang this far below it
CELL_TURN = [(X, '90 deg')]             # negative side up, against the board's pad
CELL_AT = [0, '-0.55 mm', '-cellH-0.005 mm']       # resting on the holder's end stops
HANG = [(Y, '-90 deg')]                                              # wire square to the board, lever behind

def leverback(parent, at, turns):
    for part in ['earwire', 'lever', 'rivet']: place(part, parent, at, turns)

def design():
    for name in ['board', *COLOURS]: make(name)

    # 1. The earring in its hoop. The wire's ring links through the eye and the earring hangs from it.
    group('earring-hoop')
    place('board', 'earring-hoop', [0, 0, BOARD])
    place('earringHoop', 'earring-hoop')
    place('cell', 'earring-hoop', CELL_AT, CELL_TURN)
    leverback('earring-hoop', [0, 'eyeY+2*lugHole/sqrt(3)-paddleT/2/sqrt(3)+ringID/2-0.05 mm', '(bottom+tabZ)/2'], HANG)

    # 2. The earring in the back cover instead: front open, battery holder closed in.
    group('earring-cover', (60, 0, 0))
    place('board', 'earring-cover', [0, 0, BOARD])
    place('backCover', 'earring-cover')
    place('ejector', 'earring-cover')
    place('cell', 'earring-cover', CELL_AT, CELL_TURN)
    leverback('earring-cover', [0, 'eyeY+sqrt(loopR*loopR-paddleT*paddleT/4)+sqrt(ringID*ringID/4-(loopT/2-0.4 mm)*(loopT/2-0.4 mm))-0.02 mm', 'cupRim-loopT/2'], HANG)

    # 3. The storage case with its magnets and a pair of earrings, placed as in Onshape's earringFDMcase.
    group('storage-case', (0, 90, 0))
    place('caseBottom', 'storage-case')
    place('caseTop', 'storage-case')
    for s, t in [('-', '-'), ('', '')]:
        for z in ['split+lip-largeH/2', 'lidZ-0.05 mm+largeH/2']:
            place('magnet5', 'storage-case', [f'{s}catchX', f'{t}catchY', z])
    for s, t in [('', '-'), ('-', '')]:
        place('magnet2', 'storage-case', [f'{s}0.2 mm', f'{t}(wellY-4.2 mm)', 'lidCeil-0.05 mm+smallH/2'])
        seat = 'nest+0.05 mm+3*layer'
        turn = [(Z, '90 deg' if t else '-90 deg')]
        well = [f'{s}wellX', f'{t}wellY']
        place('board', 'storage-case', well + [f'{seat}+{BOARD}'], turn)
        place('earringHoop', 'storage-case', well + [seat], turn)
        place('cell', 'storage-case', [f'{s}(wellX+0.55 mm)', well[1], seat + CELL_AT[2]], CELL_TURN + turn)
        # The ring links round the side of the eye, so the wire lies along its slot.
        away = '-' if t else ''
        leverback('storage-case', [f'{away}(eyeY-wellX)', f'{t}(wellY-lugHole-sqrt(ringID*ringID-(tabZ-bottom)^2)/2+0.02 mm)', f'{seat}+(bottom+tabZ)/2'],
                  HANG + ([] if t else [(Z, '180 deg')]))

    # 4. The soldering jig: hoop and board in the nest, pressed by the top plate.
    group('alignment-tool', (60, 90, 0))
    for part in ['alignBase', 'earringHoop']: place(part, 'alignment-tool')
    place('alignTop', 'alignment-tool', [0, 0, 'boardT-pcbFace'])      # its ram lands on the finished board
    place('board', 'alignment-tool', [0, 0, BOARD])
    put('component.capture_position')
    return [dict(command='parameters.add', params=dict(name=k, expression=v)) for k, v in parameters.items()] + steps

def export_scene():
    """Write what Blender needs: each part's mesh once, and where every placement goes."""
    meshes = WORK / 'parts'
    meshes.mkdir(exist_ok=True)
    for name in [*COLOURS, *WEARABLES]:
        (WORK / 'mesh.json').write_text(json.dumps(dict(commands=[dict(command='file.export', params=dict(
            path=str(meshes / f'{name}.glb'), quality='fine'))])))
        subprocess.run([build.CLI, 'run', str(WORK / 'mesh.json'), '--in', str(ROOT / f'models/{name}.sc'), '--quiet'],
                       check=True, capture_output=True)
    (WORK / 'list.json').write_text(json.dumps(dict(commands=[dict(command='component.list', params=dict(compact=True))])))
    subprocess.run([build.CLI, 'run', str(WORK / 'list.json'), '--in', str(ROOT / 'halo-90-assembly.sc'), '--results',
                    '--quiet', '--json-out', str(WORK / 'list.out.json')], check=True, capture_output=True)
    listing = json.loads((WORK / 'list.out.json').read_text())
    listing = (listing if isinstance(listing, list) else listing['results'])[0]['components']
    where = {o['id']: (c['name'], o) for c in listing for o in c['occurrences']}
    groups = ['earring-hoop', 'earring-cover', 'storage-case', 'alignment-tool']
    scene = []
    for c in listing:
        if c['name'] in groups:
            for child in c['children']:
                name, o = where[child]
                # SolidCraft lists a transform by columns; keep rows here.
                t = o.get('transform') or [[float(i == j) for j in range(4)] for i in range(4)]
                scene.append(dict(assembly=c['name'], part=name, matrix=[[t[j][i] for j in range(4)] for i in range(4)]))
    (WORK / 'placements.json').write_text(json.dumps(scene, indent=1) + '\n')
    print(len(scene), 'placements written for Blender')

def check():
    """List every overlap between a mechanical part and anything else, in interference.csv."""
    saved = str(ROOT / 'halo-90-assembly.sc')
    ours = ('CR2032', 'Magnet', 'Alignment base', 'Back cover', 'Ejector', 'Hoop', 'Case', 'Pressure plate', 'Pivot rivet', 'Round wire', 'Folded spine')
    names = [b['name'] for b in json.loads(subprocess.check_output([build.CLI, 'eval', saved]))['bodies']]
    parts = [n for n in names if n.startswith(ours)]
    others = [n for n in names if n not in parts]
    commands = [dict(command='inspect.interference', params=p) for p in [dict(bodies=parts, budget_s=500), dict(bodies=parts, against=others, budget_s=500)]]
    (WORK / 'check.json').write_text(json.dumps(dict(commands=commands)))
    subprocess.run([build.CLI, 'run', str(WORK / 'check.json'), '--in', saved, '--results', '--quiet',
                    '--json-out', str(WORK / 'check.out.json')], check=True, capture_output=True)
    results = json.loads((WORK / 'check.out.json').read_text())
    rows = {}
    for r in results if isinstance(results, list) else results['results']:
        if r['count'] and r.get('truncated'): print('warning: the check was cut short')
        if r['unchecked']: print(len(r['unchecked']), 'pairs could not be checked, first:', r['unchecked'][0])
        for p in r['interferences']:
            a, b = ([q.rsplit(':', 1)[0] for q in p[k]['path']] for k in ['a_part', 'b_part'])
            key = (a[0], a[1], b[1] + ('/' + b[2] if len(b) > 2 else ''))
            count, total = rows.get(key, (0, 0))
            rows[key] = count + 1, total + p.get('volume_mm3', p.get('volume', 0))
    with (ROOT / 'interference.csv').open('w') as f:
        out = csv.writer(f, lineterminator='\n')
        out.writerow(['assembly', 'part', 'against', 'overlaps', 'volume_mm3'])
        for key, (count, total) in sorted(rows.items(), key=lambda r: -r[1][1]):
            if total > 1e-4: out.writerow([*key, count, round(total, 4)]); print(*key, count, round(total, 4))

if __name__ == '__main__':
    if '--check' in sys.argv: sys.exit(check())
    if '--keep-board' not in sys.argv: export_board()
    script = WORK / 'assembly.json'
    script.write_text(json.dumps(dict(commands=design())))
    r = subprocess.run([build.CLI, 'run', str(script), '--param-check', 'strict', '--quiet',
                        '--save', str(ROOT / 'halo-90-assembly.sc')], capture_output=True, text=True)
    if r.returncode: raise SystemExit(r.stderr[-1500:])
    print('halo-90-assembly.sc:', len(parameters), 'parameters,', sum(made.values()), 'placements')
    export_scene()
