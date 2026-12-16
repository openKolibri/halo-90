"""Compare the SolidCraft STEP output with the Onshape exports and the archived earwire.

Run with FreeCAD's Python (it brings FreeCAD, VTK and NumPy):
    /Applications/FreeCAD.app/Contents/Resources/bin/python verify.py [part ...]

Both solids are meshed to 0.8 um and the distance from every mesh vertex of each to the
other's surface is measured, so a feature that is missing, extra or moved shows up even
when the volumes agree. The one intended difference, the cover's microphone notch, is cut
into the reference first. With no arguments all parts are checked and verification.csv is
written. Lengths are mm.
"""
import csv, sys
from pathlib import Path
sys.dont_write_bytecode = True
sys.path.append('/Applications/FreeCAD.app/Contents/Resources/lib')
import FreeCAD, Part, MeshPart
import numpy as np, vtk
from vtk.util.numpy_support import numpy_to_vtk, numpy_to_vtkIdTypeArray, vtk_to_numpy

ROOT = Path(__file__).resolve().parent
CASE = ROOT.parent
EARWIRE = CASE.parent / 'pcb/components/leverbackEarwire/leverback_earwire.step'
REFERENCE = {
    'magnet5': CASE / 'onshape/step/5x3-N35.step', 'magnet2': CASE / 'onshape/step/2x1-N35.step',
    'cell': CASE / 'onshape/step/CR-2032-v1.step', 'magnetJig': CASE / 'magnetJig.STEP',
    **{n: CASE / f'onshape/step/{n}.step' for n in ['arrow', 'cover', 'earringHoop']},
    **{n: CASE / f'onshape/parts/{n}.step' for n in ['caseTop', 'caseBottom', 'alignTop', 'alignBase']},
}
ARCHIVE = ['earwire', 'lever', 'rivet']      # solids of leverback_earwire.step, in order

def notched(cover):
    """The Onshape cover with the microphone notch this design adds, so that the rest can still be compared."""
    block = Part.makeBox(4.1, 1.625, 2.8, FreeCAD.Vector(-.05, -6.875, -.2))
    corner = [e for e in block.Edges if all(abs(v.X - 4.05) < 1e-6 and abs(v.Y + 6.875) < 1e-6 for v in e.Vertexes)]
    return cover.cut(block.makeFillet(.5, corner))

def read(name):
    if name in ARCHIVE:
        reference = Part.read(str(EARWIRE)).Solids[ARCHIVE.index(name)]
    else:
        reference = Part.read(str(REFERENCE[name]))
        if name == 'cover': reference = notched(reference)
    return reference, Part.read(str(ROOT / 'step' / f'{name}.step'))

def box(shape):
    b = shape.optimalBoundingBox(False, False)
    return np.array([b.XMin, b.YMin, b.ZMin, b.XMax, b.YMax, b.ZMax])

def surface(shape):
    mesh = MeshPart.meshFromShape(Shape=shape, LinearDeflection=.0008, AngularDeflection=.07, Relative=False)
    points, faces = mesh.Topology
    points = np.array([list(p) for p in points])
    triangles = np.hstack([np.full((len(faces), 1), 3), np.array(faces)]).astype(np.int64)
    data, vp, cells = vtk.vtkPolyData(), vtk.vtkPoints(), vtk.vtkCellArray()
    vp.SetData(numpy_to_vtk(points, deep=1))
    cells.SetCells(len(faces), numpy_to_vtkIdTypeArray(triangles.ravel(), deep=1))
    data.SetPoints(vp)
    data.SetPolys(cells)
    return data

def distances(a, b):
    f = vtk.vtkDistancePolyDataFilter()
    f.SetInputData(0, a)
    f.SetInputData(1, b)
    f.SignedDistanceOff()
    f.ComputeSecondDistanceOff()
    f.Update()
    return vtk_to_numpy(f.GetOutput().GetPointData().GetScalars())

def volume(data):
    # From the mesh: FreeCAD's analytic volume is 1.5% off on the archive's spline sweeps.
    m = vtk.vtkMassProperties()
    m.SetInputData(data)
    return m.GetVolume()

def check(name):
    a, b = read(name)
    solid = b.isValid() and len(b.Solids) == 1
    sa, sb = surface(a), surface(b)
    d = np.concatenate([distances(sa, sb), distances(sb, sa)])
    return [name, solid, round(volume(sa), 4), round(volume(sb), 4), round(100 * (volume(sb) / volume(sa) - 1), 4),
            round(float(abs(box(a) - box(b)).max()), 4), round(float(np.percentile(d, 99)), 4), round(float(d.max()), 4)]

if __name__ == '__main__':
    header = ['part', 'one_valid_solid', 'reference_mm3', 'model_mm3', 'volume_error_percent',
              'bounds_error_mm', 'surface_error_p99_mm', 'surface_error_max_mm']
    rows = [header]
    for name in sys.argv[1:] or sorted([*REFERENCE, *ARCHIVE]):
        rows.append(check(name))
        print(*rows[-1], flush=True)
    if len(sys.argv) == 1:
        with (ROOT / 'verification.csv').open('w') as f:
            csv.writer(f, lineterminator='\n').writerows(rows)
