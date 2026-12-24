"""blender -b --factory-startup -P exr.py -- folder: every .exr there as a .npy of the same name, top row first."""
import sys, bpy, numpy as np
from pathlib import Path
for f in sorted(Path(sys.argv[-1]).resolve().glob('*.exr')):
    im = bpy.data.images.load(str(f)); w, h = im.size
    a = np.empty(w * h * 4, 'f4'); im.pixels.foreach_get(a); bpy.data.images.remove(im)
    np.save(f.with_suffix('.npy'), a.reshape(h, w, 4)[::-1].astype('f2'))
    print('converted', f.name, w, h)
