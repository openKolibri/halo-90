# Press for the case lid's small magnets

A printed press that pushes the two 2 × 1 mm magnets into the lid of the [39 × 74 mm storage case](../manufacturing.md#building-a-case), which are hard to push in by hand. It has been printed and works well. For the 5 × 3 mm magnets in the corners, see the [plier tools](magnet-jaws.md).

![The press open, with a lid in its nest and the bridge slid out](press-magnets.jpg)

![Cut through the middle: on the left the screw is up, on the right it has pushed the magnet home](press-magnets-section.jpg)

![The press closed on a lid](press-magnets-closed.jpg)

![Both screws up, with tweezers on a magnet under the bridge](press-magnets-reach.jpg)

## How it works

- **Nest.** The lid lies open side up in a pocket cut to its outline, with 0.25 mm all round. Its cut corners set which way it lies. Turned end for end it is the same, so both ways are right.
- **Bridge.** It slides in over the lid between two dovetail rails and stops with a screw over each pocket.
- **Room to see and reach.** Over each magnet the bridge is only a 10 mm beam, arched 8.5 mm above the inside of the lid, with openings on both sides. From the lid's ends each magnet can be watched going in at up to 60° from level. With the screws up, tweezers reach it at up to 50°.
- **Screws.** Two M3 × 20 screws, each in a heat-set insert put in from **under** the bridge. Pressing pushes the insert further into the plastic instead of pulling it out.
- **Pulling magnets.** A 5 × 3 mm case magnet sits in the base under each pocket, 0.6 mm below the lid. It pulls the small magnet upright into its pocket's funnel mouth and holds it there. By the [field model](wear-cases.md) the pull is about 34 mN in the mouth, 150 times the small magnet's weight, and it draws the magnet sideways from up to about 5 mm away.
- **Flush.** The screw's point is wider than the magnet, and the pocket is 1.05 mm deep for a 1 mm magnet, so the magnet ends up level with the inside of the lid. If a screw goes 0.4 mm past that, its knob stops on the bridge.

## Parts

| | |
|---|---|
| Printed | Base, bridge, two knobs |
| Screws | Two M3 × 20 socket head |
| Inserts | Two M3 heat-set, about 4.6 mm across and up to 6 mm long. The holes are 4.0 mm |
| Magnets | Two 5 × 3 mm, the same as the case's |

For another insert, change `INSERT_R` and `INSERT_DEEP` in [magnet_press.py](../../case/solidcraft/magnet_press.py).

## Building it

1. Melt the inserts into the underside of the bridge's two beams, the side with the wide edges, until they are level with it or just below, holding them square: a tilted insert tilts the screw.
2. Push a screw into each knob until its head reaches the bottom of the hole. A hex key still fits in from the top. If it turns in the knob, add a drop of glue.
3. Turn the base over and push a 5 × 3 mm magnet to the bottom of each hole. Either way round works. Fix each with a drop of glue and let it dry.
4. Wind the screws into the bridge from the top.

## Using it

1. Wind both screws up about nine turns from the pressed position, so that their points clear the lid's rim, and slide the bridge out.
2. Put the lid in the nest, open side up.
3. Drop a small magnet near each pocket. The magnet below pulls it into the mouth. Either way round works, because the hall sensor reacts to both poles.
4. Slide the bridge in until it stops. Look in from each end: the magnet should lie flat in its mouth, under the screw. If not, move it with tweezers. Plastic ones are best, because it sticks to steel.
5. Turn one knob until it goes firm, then the other. Stop there: more force only bends the press.
6. Wind both back up, slide the bridge out and lift the lid by its ends.

## Checked in the CAD

The lid lies in the nest without touching it, both ways round. The bridge slides in clear of the lid and the rails, and locks upwards after 0.3 mm. With the screws at flush, nothing touches except the points and the magnets. The view and the tweezers' reach were tested the same way, with a line of sight, and with a 2.4 mm wide point that widens to 7 mm.

## Printing

[magnet-press.3mf](../../case/solidcraft/print/magnet-press.3mf) has all four parts, with no supports. The bridge prints upside down, so its arch needs none. [magnet-press-petg.bgcode](../../case/solidcraft/print/magnet-press-petg.bgcode) is it sliced for PETG on the CORE One with the 0.4 mm HF nozzle, 4 walls and 15 % infill: about 1 hour 30 minutes, 46 g.

## Still to find out

- How much force a small magnet needs, and whether two fingers on the knob give it. If not, use a 2.5 mm hex key in the screw.
- Whether the steel screw lifts a magnet out of the mouth in the last millimetre. If it does, the magnet should stay on the point and still go in, or use a stainless or brass screw.
- Whether the bridge slides freely with 0.3 mm of play.
