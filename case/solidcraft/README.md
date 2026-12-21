# HALO-90 in SolidCraft

The case, tools and earring parts as parametric SolidCraft designs, with the KiCad board placed among them. They were rebuilt from the [Onshape exports](../onshape/) and the [archived leverback earwire](../../pcb/components/leverbackEarwire/), and measured against both. [Renders](../render/) are made from the same assembly.

![Earring in its hoop](../render/images/earring-front-and-back.jpg)

## Files

| File | What it is |
| --- | --- |
| [halo-90-assembly.sc](halo-90-assembly.sc) | All the parts and the board, in four assemblies with one parameter table. Open this one first. |
| [models](models/), [step](step/) | The 21 parts on their own, as SolidCraft designs and STEP files |
| [print](print/) | Covers, hoop and [wearable holders](../../docs/concepts/wearables.md) as STL, lying the way they print, and all of them on one plate |
| [plate.py](plate.py) | Lays out that plate |
| [attachment.py](attachment.py) | Minimal holders to [test how to attach the board](../../docs/concepts/wearables.md#attachment-test): 13, then 8, then the same 8 made to fit the storage case, the necklace ring 30, and `wear`: the plate to wear, with 15's grip |
| [necklace.py](necklace.py) | Four earlier [necklace frame ideas](../../docs/concepts/necklace.md#earlier-ideas) |
| [pendant_case.py](pendant_case.py) | The first [case for one necklace](../../docs/concepts/necklace.md#the-case), for ring 30, set aside |
| [necklace_case.py](necklace_case.py) | [Cases for the necklace as made and a single earring](../../docs/concepts/wear-cases.md), each with a spare cell: A, B, C (with a sliding lid) and E, their trays and lids and print plates |
| [press_tool.py](press_tool.py), [press_outlines.py](press_outlines.py) | A [press](../../docs/concepts/press-tool.md) that puts a board into ring 23; the outlines come from the board and ring through FreeCAD |
| [magnet_press.py](magnet_press.py) | A [press](../../docs/concepts/magnet-press.md) that pushes the small magnets into the storage case's lid |
| [magnet_jaws.py](magnet_jaws.py) | [Tools for a pair of pliers](../../docs/concepts/magnet-jaws.md) that press the 5 × 3 mm magnets into the storage case's corners |
| [build.py](build.py) | Generates the parts |
| [assembly.py](assembly.py) | Exports the board from KiCad, builds the assembly, writes meshes for Blender |
| [verify.py](verify.py), [verification.csv](verification.csv) | Compares each part with its reference STEP |
| [ranges.py](ranges.py), [ranges.csv](ranges.csv) | Changes one parameter at a time and records what still builds |
| [interference.csv](interference.csv) | Overlaps between parts in the assembly |
| [archive-curves.json](archive-curves.json), [cell-markings.json](cell-markings.json) | Curves of the earwire and lettering of the battery, read by build.py |

`generated/` holds the board export and meshes. Git ignores it; `assembly.py` recreates it.

## Rebuilding

Edit the Python scripts, not the `.sc` files, if a change should last: the scripts overwrite them.

```bash
cd case/solidcraft
python3 build.py              # all parts, or name some: build.py backCover caseTop
python3 assembly.py           # after any change to a part or to the board
python3 assembly.py --check   # overlaps, about 2 minutes
python3 ranges.py             # about 5 minutes
/Applications/FreeCAD.app/Contents/Resources/bin/python verify.py    # about 2 minutes
```

After a board change only `assembly.py` is needed. It exports tracks, pads, zones, silkscreen, solder mask and component models straight from `pcb/halo-90.kicad_pcb`. The scripts were run with SolidCraft 0.60.1, KiCad 10.0.6 and FreeCAD 1.1.3 on macOS.

## Parts and assemblies

| Part | Reference |
| --- | --- |
| `caseTop`, `caseBottom` | Storage case lid and tray |
| `backCover`, `ejector` | Slim frame around the board and battery holder, and the springy button that pushes the cell out. New in 1v0, so they have no reference. |
| `glueEarring`, `gluePendant`, `gluePendantPetal`, `glueNecklace`, `backCoverPendant` | [Holders for wearing the 0v9 boards](../../docs/concepts/wearables.md). New, and not in the assembly. |
| `cover` | Full cover over the LEDs. Only a test; not in the assembly. |
| `earringHoop` | Open hoop that snaps around the board. The narrow slit up its neck lets it flex. |
| `alignBase`, `alignTop` | Jig that holds hoop, board and battery holder for soldering |
| `magnetJig` | Jig for gluing the case magnets, from [magnetJig.STEP](../magnetJig.STEP) |
| `earwire`, `lever`, `rivet` | Leverback earwire |
| `cell`, `magnet5`, `magnet2`, `arrow` | CR2032 cell, 5 × 3 mm and 2 × 1 mm magnets, direction arrow |

The assembly has four groups: `earring-hoop`, `earring-cover`, `storage-case` and `alignment-tool`. The hoop and the back cover are alternatives; an earring wears one of them. `magnetJig`, `arrow` and the test `cover` are not placed.

## Shared parameters

Every part that uses one of these gets it under the same name, so one change in the assembly resizes everything that depends on it. The placements are formulas too, and follow.

| Parameter | Nominal | Meaning |
| --- | --- | --- |
| `boardD`, `boardT` | 24, 0.8 mm | Board diameter and thickness |
| `fit` | 0.1 mm | Clearance around the board and between case halves |
| `wall` | 1.2 mm | Wall of the test cover |
| `nozzle`, `layer` | 0.4, 0.2 mm | Printer settings that size thin features |
| `eyeY`, `eyeD` | `boardD/2 + 4`, 1.2 mm | Position and size of the hole for the earwire |
| `seatR`, `hoopR`, `coverR` | from the above | Board seat, outside of the hoop, outside of the test cover |
| `largeD`, `largeH`, `smallD`, `smallH` | 5, 3, 2, 1 mm | Magnets and their pockets |

The back cover has its own: `cupIn` is how far the snap lips reach in, `cupGap` the room around the battery holder, `cellRoom` the radius of the cradle under the cell, `loopR` and `loopT` the radius of the earwire hole and the thickness around it. The holder's size (`holdX`, `holdTop`, `holdCut`) is typed in, so `boardD` can only change by a little here.

The test cover also has `micX`, `micY`, `micL` and `micW`, the microphone's position and size on the board, and `micGap`, the room around it (0.3 mm). They are typed in from KiCad, so update them in `build.py` if the microphone moves.

The board comes from KiCad and does not resize with `boardD`. Change the outline in KiCad and the parameter here together.

In [ranges.csv](ranges.csv), 106 of 113 single changes rebuild as one solid. Known limits:

- **Test cover:** `wall` 1.1 mm and up, because the two 0.5 mm edge rounds use up a 1 mm wall. `boardT` 0.6 mm fails at the nominal `cavity`; 0.7 mm works.
- **Alignment base:** `boardD` 23 mm and up. The battery holder is 22.5 mm wide, so a 22 mm board cannot carry it.
- **Earwire and lever:** traced from the archived part, so they change little. `wireScale` 0.95 and 1.1 and `metal` 0.12 mm fail. `wireD` fails at 0.75 mm on the lever, and works from 0.78 to 1 mm.

A variation that builds is not a checked design. Run `assembly.py --check` after changing sizes.

## Verification

`verify.py` measures the distance between the two surfaces in both directions, so it finds missing, extra or moved features that a volume comparison would hide. The 14 parts with a reference are single valid solids. The largest surface error is 0.049 mm, in the battery's stamped lettering; on every other part it is under 0.017 mm.

The test cover has one intended difference from Onshape, a notch for the microphone. `verify.py` cuts the same notch into the reference before comparing.

This shows that the models match their references. Nothing has been printed or test-fitted from them.

## Back cover

![Pressing the ejector, and the cell sliding out](../render/images/cover-battery.jpg)

Why it looks like this is in [design ideas](../../docs/concepts/back-cover.md).

- **Frame (`backCover`).** Five outlines are lofted from the round front rim to the shape of the battery holder. The neck of the loop is a loft too, and the sides are cut with spline curves. Nothing is deeper than the holder.
- **Front.** Open. The rim stands 0.1 to 0.2 mm above the LEDs. Three short lips hold the board.
- **Battery.** The holder opens towards the eye, so the frame is open behind the front ring there and the cell slides out under it. This was checked in steps of 1 to 2 mm, against the frame, the board and the holder without its springs: it passes with at most 5° of tilt.
- **Ejector (`ejector`).** One flat, springy part. Its catch sits in a window in the frame. The bent arm was checked at 1, 2, 3 and 3.4 mm of travel and touches neither the frame nor the holder.
- **Printing.** No supports. See [print settings](../../docs/manufacturing.md#back-cover).

![Frame and ejector](../render/images/cover-inside.jpg)

## Test cover

The full cover differs from Onshape in one place: its support ring used to cut 0.39 mm³ into a corner of the microphone and now has a notch there.

## Open points in the design

The first overlap comes from [interference.csv](interference.csv).

1. **The case tray hits the battery holder.** Two support pads cut 0.26 mm³ into the holder's corners on each earring. The Onshape case has the same overlap.
2. **The case does not take the back cover.** Its tray has a 22 mm recess for the bare battery holder; the cover is 26.6 mm wide, and the ejector's button sticks out 1.9 mm below it. Each covered earring would overlap the tray by 157 mm³, of which the ejector is 107.

Problems with the board itself, such as its markings and mask colour, are listed in [manufacturing](../../docs/manufacturing.md#before-ordering).

Two other overlaps are expected. The battery sits 3.18 mm³ into the holder's springs, which are modelled relaxed. The earwire touches the hoop by 0.002 mm³ where it hangs. The check covers solids only, so it skips the silkscreen and solder mask, which KiCad exports as bare surfaces.

## Component models changed for this

The light sensor (`ALS-PT19`) has its own model now, drawn from the datasheet; it used to be shown as a resistor. The KiCad 3D models of the microphone (`SPH0641LU4H`) and hall sensor (`HAL2041SO`) were corrected. Their VRML files used the wrong unit and appeared ten times too small. The microphone body was also turned 180° from its pads, and the hall sensor's pin 1 dot was at the wrong corner.

## Sending prints from a Mac

[print-queue.sh](print/print-queue.sh) sets up a print folder. Sliced files put in `~/PrintQueue` are uploaded to a Prusa printer through PrusaLink. They do not start by themselves: clear the bed, then start the file on the printer's screen.

```bash
cd case/solidcraft/print && ./print-queue.sh on <printer address>
```

It asks for the PrusaLink password once and keeps it in the macOS Keychain. Each file then moves to `sent` or `failed` inside the folder, with a notification. To try a failed one again, move it back. `status`, `password` and `off` do what they say. The Mac must be awake and on the printer's network.

[send.sh](print/send.sh) uploads one file and starts it straight away, with the same password.
