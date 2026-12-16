# Slim back cover with an ejector

A frame that follows the battery holder instead of boxing it in, and a springy button at the bottom that pushes the cell out.

![Front and back of the earring in the slim cover](../../case/render/images/earring-cover.jpg)

## What changed

| | First cover | Slim cover |
| --- | --- | --- |
| Look | ![First cover, a closed box](back-cover-first.jpg) | ![Slim cover, from behind](../../case/render/images/cover-battery.jpg) |
| Back | Closed, 1 mm thick | Open. The battery holder is the back. |
| Depth | 7.6 mm | 5.85 mm, level with the holder |
| Plastic (PETG) | 1.3 g | 0.7 g, ejector included |
| Getting the cell out | Toothpick through a slot | Press the button |
| Earwire loop, section each side of the hole | 0.9 mm² | 1.9 mm² |
| Longest bridge when printing | 24 mm | 2.8 mm |

## How it works

![The two printed parts](../../case/render/images/cover-inside.jpg)

- **Frame.** Lofted from the round rim at the front to the outline of the holder at the back. It fills the gap beside the holder's walls, guides the cell above them and cradles its lower left side, with 0.15 to 0.2 mm of play. Three lips hold the board, as before.
- **Ejector.** A separate part that slides into a slot beside the holder from behind. A small catch clicks into a window in the frame, and once the board is in, the holder's wall keeps it there. The arm curls round the holder to a button under the cell.
- **Pressing it.** The button pushes straight on the edge of the cell, 3 mm upwards. The cell then stands clear of the holder at the top and can be pulled out from behind. The arm springs back by itself.
- **Keeping the cell in.** The holder's springs grip it. After 2 to 3 mm of travel the cell also meets the ledge behind the board and has to be tipped slightly to pass, so it cannot simply slide out.
- **Loop.** A 1.5 × 1.5 mm ring around a 1.4 mm hole, on a neck that widens into the rim. It prints flat, so the earring's weight pulls along the layers and not between them. The section still fits inside the leverback's 1.85 mm ring.

## Checked in the CAD

| Check | Result |
| --- | --- |
| Overlap with board, holder, cell | None |
| Arm bent through its travel | Touches neither frame nor holder up to 3.4 mm |
| Strain in the arm at 3 mm | About 1.6 %, at about 0.8 N (PETG) or 1.2 N (PLA). Fine for PETG. PLA may crack after repeated use. |
| Cell sliding out | Clear along the whole path, tipped by at most 5° |
| Printing | Both parts without supports |

The strain and force come from a hand calculation with the arm's measured sections and typical stiffness values. The force is only what bends the arm; the grip of the holder's springs comes on top and is not known.

**To find out with the first print:** whether the button is comfortable to press, whether 3 mm is enough to get hold of the cell, and whether the catch holds.

Print settings are in [manufacturing](../manufacturing.md#back-cover).
