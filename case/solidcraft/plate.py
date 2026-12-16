"""Lay the wearable prototypes out on one plate, print/wearables.3mf, for a Prusa CORE One (250 x 220 mm bed).

Each copy is its own named object, so a failed one can be cancelled at the printer without stopping the rest.
"""
import struct, zipfile
from pathlib import Path
PRINT = Path(__file__).resolve().parent / 'print'
BED, GAP = (250, 220), 7
ROWS = [['glueEarring', 'glueEarring', 'gluePendant', 'gluePendantPetal', 'glueNecklace'],
        ['earringHoop', 'earringHoop', 'backCover', 'backCover', 'backCoverPendant'],
        ['ejector'] * 4]

def mesh(path):
    data = path.read_bytes()
    index, faces = {}, []
    for i in range(struct.unpack_from('<I', data, 80)[0]):
        v = struct.unpack_from('<9f', data, 96 + 50 * i)
        face = [index.setdefault(tuple(round(c, 5) for c in v[k:k + 3]), len(index)) for k in (0, 3, 6)]
        if len(set(face)) == 3: faces.append(face)
    return list(index), faces

def lay_out(rows, folder, target, titles={}):
    """Centre rows of <folder>/<name>.stl on the bed and write them to one 3MF."""
    names = {n for row in rows for n in row}
    meshes = {n: mesh(folder / f'{n}.stl') for n in names}
    box = {n: [(min(p[k] for p in v), max(p[k] for p in v)) for k in (0, 1)] for n, (v, _) in meshes.items()}
    size = {n: [b - a for a, b in box[n]] for n in names}
    out, build = [], []
    height = sum(max(size[n][1] for n in row) for row in rows) + GAP * (len(rows) - 1)
    y, number, seen = (BED[1] + height) / 2, 0, {}
    for row in rows:
        x = (BED[0] - sum(size[n][0] for n in row) - GAP * (len(row) - 1)) / 2
        deep = max(size[n][1] for n in row)
        for n in row:
            number += 1; seen[n] = seen.get(n, 0) + 1
            v, f = meshes[n]
            out.append(f'<object id="{number}" name="{titles.get(n, f'{n} {seen[n]}')}" type="model"><mesh><vertices>'
                       + ''.join('<vertex x="%g" y="%g" z="%g"/>' % p for p in v) + '</vertices><triangles>'
                       + ''.join('<triangle v1="%d" v2="%d" v3="%d"/>' % tuple(t) for t in f) + '</triangles></mesh></object>')
            at = x - box[n][0][0], y - deep / 2 - sum(box[n][1]) / 2
            build.append(f'<item objectid="{number}" transform="1 0 0 0 1 0 0 0 1 {at[0]:.3f} {at[1]:.3f} 0"/>')
            x += size[n][0] + GAP
        y -= deep + GAP
    model = ('<?xml version="1.0" encoding="UTF-8"?><model unit="millimeter" xml:lang="en-US" '
             'xmlns="http://schemas.microsoft.com/3dmanufacturing/core/2015/02"><resources>'
             + ''.join(out) + '</resources><build>' + ''.join(build) + '</build></model>')
    with zipfile.ZipFile(target, 'w', zipfile.ZIP_DEFLATED) as z:
        z.writestr('[Content_Types].xml', '<?xml version="1.0" encoding="UTF-8"?><Types xmlns="http://schemas.openxmlformats.org/package/2006/content-types">'
                   '<Default Extension="rels" ContentType="application/vnd.openxmlformats-package.relationships+xml"/>'
                   '<Default Extension="model" ContentType="application/vnd.ms-package.3dmanufacturing-3dmodel+xml"/></Types>')
        z.writestr('_rels/.rels', '<?xml version="1.0" encoding="UTF-8"?><Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">'
                   '<Relationship Target="/3D/3dmodel.model" Id="rel-1" Type="http://schemas.microsoft.com/3dmanufacturing/2013/01/3dmodel"/></Relationships>')
        z.writestr('3D/3dmodel.model', model)
    print(number, 'parts on', target.name)

if __name__ == '__main__': lay_out(ROWS, PRINT, PRINT / 'wearables.3mf')
