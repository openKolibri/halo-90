# HALO-90 renders

[halo-90.blend](halo-90.blend) is a Blender scene of the [SolidCraft assembly](../solidcraft/) and the KiCad board, for seeing design changes in realistic materials and light.

| | |
| --- | --- |
| ![Earring in its hoop, LEDs lit](images/earring-front.jpg) | ![Earring in the back cover, front and back](images/earring-cover.jpg) |
| ![Pressing the ejector, and the cell sliding out](images/cover-battery.jpg) | ![Frame and ejector](images/cover-inside.jpg) |
| ![Front and back](images/earring-front-and-back.jpg) | ![Exploded view](images/earring-exploded.jpg) |
| ![Open storage case](images/case-open.jpg) | ![Alignment tool](images/alignment-tool.jpg) |
| ![Board front](images/board-front.jpg) | ![Board back](images/board-back.jpg) |

## Updating them

```bash
cd case/solidcraft && python3 assembly.py      # fresh board, placements and meshes
/Applications/KiCad/KiCad.app/Contents/Frameworks/Python.framework/Versions/Current/bin/python3 ../../pcb/led-study.py      # concept boards
python3 attachment.py                          # test holders, for attachment-test
cd ../render
blender -b --factory-startup -P render.py -- --draft           # quick look, about a minute
blender -b --factory-startup -P render.py                      # halo-90.blend and images/
```

Add shot names to render only those, for example `-- case-open board-front`. Add `--build-only` to write just the `.blend`. A full run takes about 45 minutes on an Apple M3. It was made with Blender 5.2.1.

`render.py` overwrites `halo-90.blend`, so make lasting changes in the script. Cameras stay put between runs, so committing the images lets you compare a design change in the git history.

The two `leds-0201` shots belong to the [0201 LED study](../../docs/concepts/leds-0201.md) and are saved beside it. So are the four `case-translucent` shots, for the [see-through case](../../docs/concepts/translucent-case.md), and `wearables`, `attachment-test`, `attachment-test-2`, `attachment-case` and `attachment-case-plate`, for the [printed holders](../../docs/concepts/wearables.md), and the `necklace` shots (`necklace-ring-31` in black PETG on the chains bought), for the [necklace](../../docs/concepts/necklace.md), and the three `press-tool` shots, for the [press](../../docs/concepts/press-tool.md). Those need `attachment.py`, `necklace.py` and `pendant_case.py` from [SolidCraft](../solidcraft/) run first.

`magnet_field.py` calculates the field of the magnets in [necklace case C](../../docs/concepts/wear-cases.md#the-field-as-it-shuts), for the `necklace-case-C-field` shots, and draws its maps and charts.

`remote.sh <host> [shot ...] [--draft]` renders on another computer over SSH, a Windows machine with Blender 5.1 and a faster graphics card, and copies the pictures back to the same places. The host is given each time, so no address is kept here.

`gcode_lines.py <file.gcode> <part>` reads the lines a plain G-code file prints, for one of the [case lids](../../docs/concepts/wear-cases.md#as-lid-as-it-prints), so `render.py` can draw the lid as it prints, a strand per line.

## What is in the scene

- Each shot is its own Blender scene. Parts, board and materials are shared between them. One Blender unit is 1 cm.
- **Parts** are SolidCraft's fine meshes, placed where the assembly puts them.
- **Board:** KiCad's copper, pads, vias, silkscreen and component models. KiCad exports the solder mask as a flat sheet floating above the copper, so the script shows mask on the tracks and bare gold where the mask has openings. It also rounds the board edge, which KiCad writes as about 30 straight segments.
- **Materials** are listed in `MATERIALS` in `render.py`: black solder mask, gold-plated earwire, PLA and PETG with 0.2 mm layer lines.
- **LEDs** show one frame of a comet pattern. Set the brightness with a scene's `glow` property; each LED has its own `level`.

Colours, finishes, layer lines and LED brightness are chosen by eye from the project's photos and the readme. They are not measured, so do not judge translucency or brightness from them.
