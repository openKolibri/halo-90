# Press for putting a board into ring 23

A two-part printed press that puts a board into the [earring ring 23](wearables.md#in-the-storage-case) centred, the right way round and with an even push. Modelled, checked and sliced; not printed yet.

![The press open: base with ring 23, the board above it, and the plate up off its rails](press-tool.jpg)

![The plate turned over beside the base, showing its ram and the pocket for the parts](press-tool-plate.jpg)

![The press closed](press-tool-closed.jpg)

## How it works

- **Base.** Ring 23 lies on its back in a pocket the shape of its outline, with a well underneath for the battery holder. Two notches at the sides let a finger lift the ring out.
- **Rails.** Four M3 × 20 socket head screws go up through the base from underneath, heads in counterbores, and cut their own thread in 2.8 mm holes. About 16.6 mm of each stands up as a rail.
- **Plate.** It slides down the rails in 3.5 mm holes. Under it, a round ram, 18.6 mm across, pushes on the bare board between the parts in the middle and the ring of LEDs, which it never touches. A pocket in the ram takes the parts.
- **Stop.** Pads round the rails stop the plate when the ram reaches the board's front with the board on its seat, so a hard push cannot go further.
- **Only the right way round.** The pocket fits the parts in one position only. In the CAD the plate closes with the board turned up to 4°, which the ring's slots for the solder tabs also allow. Turned 6° it just touches; turned 10°, 90°, 180° or upside down, it stops on a part about 1 mm short of the seat, before the board can pass the lips.

## Using it

1. Put ring 23 in the base, loop towards the narrow end of the pocket.
2. Take the battery out. Lay the board on the ring with the battery holder's solder tabs over the ring's slots, scalloped edge of the holder towards the loop.
3. Put the plate on the rails and press its middle with a thumb or palm until it stops on the pads.
4. If it stops early, lift the plate and turn the board; it is the wrong way round.

## Checked in the CAD

With the plate down, neither half touches the board, its parts, the battery holder or the ring, and the plate rests on its pads. The ram stands 1.2 mm, six layers, off the plate's stop face, because the plate prints upside down and its two faces then come out a whole number of layers apart.

## Printing

[press-tool.3mf](../../case/solidcraft/print/press-tool.3mf) has the base on its bottom and the plate on its top, with no supports. [press-tool-petg.bgcode](../../case/solidcraft/print/press-tool-petg.bgcode) is it sliced for PETG on the CORE One with the 0.4 mm HF nozzle, 25 % infill: about 39 minutes, 17 g.

## Still to find out

- Whether the ram's even push snaps the lips over as well as a thumb on the edge does, or whether the board needs the last bit by hand.
- Whether the screws cut a firm thread in 2.8 mm printed holes, or the holes need opening up.
- How loose the ring sits in its pocket: the pocket follows the ring's outer outline with 0.2 mm all round.
