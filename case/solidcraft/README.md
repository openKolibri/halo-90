# HALO-90 in SolidCraft

The case, tools and earring parts as parametric SolidCraft designs, with the KiCad board placed among them. They were rebuilt from the [Onshape exports](../onshape/) and the [archived leverback earwire](../../pcb/components/leverbackEarwire/), and measured against both. [Renders](../render/) are made from the same assembly.

![Earring in its hoop](../render/images/earring-front-and-back.jpg)

## Files

| File | What it is |
| --- | --- |
| [halo-90-assembly.sc](halo-90-assembly.sc) | All the parts and the board, in four assemblies with one parameter table. Open this one first. |
| [models](models/), [step](step/) | The 14 parts on their own, as SolidCraft designs and STEP files |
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
python3 build.py              # all parts, or name some: build.py cover caseTop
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
| `cover` | Translucent cover over the LEDs |
| `earringHoop` | Open hoop that snaps around the board. The narrow slit up its neck lets it flex. |
| `alignBase`, `alignTop` | Jig that holds hoop, board and battery holder for soldering |
| `magnetJig` | Jig for gluing the case magnets, from [magnetJig.STEP](../magnetJig.STEP) |
| `earwire`, `lever`, `rivet` | Leverback earwire |
| `cell`, `magnet5`, `magnet2`, `arrow` | CR2032 cell, 5 × 3 mm and 2 × 1 mm magnets, direction arrow |

The assembly has four groups: `earring-hoop`, `earring-cover`, `storage-case` and `alignment-tool`. The hoop and the cover are alternatives; an earring wears one of them. `magnetJig` and `arrow` are not placed.

## Shared parameters

Every part that uses one of these gets it under the same name, so one change in the assembly resizes everything that depends on it. The placements are formulas too, and follow.

| Parameter | Nominal | Meaning |
| --- | --- | --- |
| `boardD`, `boardT` | 24, 0.8 mm | Board diameter and thickness |
| `fit` | 0.1 mm | Clearance around the board and between case halves |
| `wall` | 1.2 mm | Cover wall |
| `nozzle`, `layer` | 0.4, 0.2 mm | Printer settings that size thin features |
| `eyeY`, `eyeD` | `boardD/2 + 4`, 1.2 mm | Position and size of the hole for the earwire |
| `seatR`, `hoopR`, `coverR` | from the above | Board seat, outside of the hoop, outside of the cover |
| `largeD`, `largeH`, `smallD`, `smallH` | 5, 3, 2, 1 mm | Magnets and their pockets |

The cover also has `micX`, `micY`, `micL` and `micW`, the microphone's position and size on the board, and `micGap`, the room around it (0.3 mm). They are typed in from KiCad, so update them in `build.py` if the microphone moves.

The board comes from KiCad and does not resize with `boardD`. Change the outline in KiCad and the parameter here together.

In [ranges.csv](ranges.csv), 83 of 90 single changes rebuild as one solid. Known limits:

- **Cover:** `wall` 1.1 mm and up, because the two 0.5 mm edge rounds use up a 1 mm wall. `boardT` 0.6 mm fails at the nominal `cavity`; 0.7 mm works.
- **Alignment base:** `boardD` 23 mm and up. The battery holder is 22.5 mm wide, so a 22 mm board cannot carry it.
- **Earwire and lever:** traced from the archived part, so they change little. `wireScale` 0.95 and 1.1 and `metal` 0.12 mm fail. `wireD` fails at 0.75 mm on the lever, and works from 0.78 to 1 mm.

A variation that builds is not a checked design. Run `assembly.py --check` after changing sizes.

## Verification

`verify.py` measures the distance between the two surfaces in both directions, so it finds missing, extra or moved features that a volume comparison would hide. All 14 parts are single valid solids. The largest surface error is 0.049 mm, in the battery's stamped lettering; on every other part it is under 0.017 mm.

The cover has one intended difference from Onshape, a notch for the microphone. `verify.py` cuts the same notch into the reference before comparing.

This shows that the models match their references. Nothing has been printed or test-fitted from them.

## Changes from the Onshape design

- **Microphone notch in the cover.** The support ring used to cut 0.39 mm³ into a corner of the microphone. It now has a notch there, as deep as the window so that it prints without an overhang. The smallest gap to the microphone is 0.27 mm. The cover therefore fits one way round, with its eye at the top of the board, and allows about 2° of turn.

![Inside of the cover, with the notch](../render/images/cover-inside.jpg)

## Open points in the design

The overlap below comes from [interference.csv](interference.csv).

1. **The case tray hits the battery holder.** Two support pads cut 0.26 mm³ into the holder's corners on each earring. The Onshape case has the same overlap.

Problems with the board itself, such as its markings and mask colour, are listed in [manufacturing](../../docs/manufacturing.md#fix-before-ordering).

Two other overlaps are expected. The battery sits 3.18 mm³ into the holder's springs, which are modelled relaxed. The earwire touches the hoop by 0.002 mm³ where it hangs. The check covers solids only, so it skips the silkscreen and solder mask, which KiCad exports as bare surfaces.

## Component models changed for this

The KiCad 3D models of the microphone (`SPH0641LU4H`) and hall sensor (`HAL2041SO`) were corrected. Their VRML files used the wrong unit and appeared ten times too small. The microphone body was also turned 180° from its pads, and the hall sensor's pin 1 dot was at the wrong corner. Footprints and the board layout are unchanged.
