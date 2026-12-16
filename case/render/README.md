# HALO-90 renders

[halo-90.blend](halo-90.blend) is a Blender scene of the [SolidCraft assembly](../solidcraft/) and the KiCad board, for seeing design changes in realistic materials and light.

| | |
| --- | --- |
| ![Earring in its hoop, LEDs lit](images/earring-front.jpg) | ![Earring with the cover, LEDs lit](images/earring-cover.jpg) |
| ![Inside of the cover, with the microphone notch](images/cover-inside.jpg) | |
| ![Front and back](images/earring-front-and-back.jpg) | ![Exploded view](images/earring-exploded.jpg) |
| ![Open storage case](images/case-open.jpg) | ![Alignment tool](images/alignment-tool.jpg) |
| ![Board front](images/board-front.jpg) | ![Board back](images/board-back.jpg) |

## Updating them

```bash
cd case/solidcraft && python3 assembly.py      # fresh board, placements and meshes
cd ../render
blender -b --factory-startup -P render.py -- --draft           # quick look, about a minute
blender -b --factory-startup -P render.py                      # halo-90.blend and images/
```

Add shot names to render only those, for example `-- case-open board-front`. Add `--build-only` to write just the `.blend`. A full run takes about 15 minutes on an Apple M3. It was made with Blender 5.2.1.

`render.py` overwrites `halo-90.blend`, so make lasting changes in the script. Cameras stay put between runs, so committing the images lets you compare a design change in the git history.

## What is in the scene

- Each shot is its own Blender scene. Parts, board and materials are shared between them. One Blender unit is 1 cm.
- **Parts** are SolidCraft's fine meshes, placed where the assembly puts them.
- **Board:** KiCad's copper, pads, vias, silkscreen and component models. KiCad exports the solder mask as a flat sheet floating above the copper, so the script shows mask on the tracks and bare gold where the mask has openings. It also rounds the board edge, which KiCad writes as about 30 straight segments.
- **Materials** are listed in `MATERIALS` in `render.py`: black solder mask, gold-plated earwire, PLA with 0.2 mm layer lines, frosted resin cover.
- **LEDs** show one frame of a comet pattern. Set the brightness with a scene's `glow` property; each LED has its own `level`.

The ambient light sensor is shown as a resistor, because that is the 3D model KiCad has for it.

Colours, finishes, layer lines and LED brightness are chosen by eye from the project's photos and the readme. They are not measured, so do not judge translucency or brightness from them.
