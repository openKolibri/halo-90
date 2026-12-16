# Wearing the 0v9 boards

Printed holders that turn the June 2026 boards (marked `0v9`) into earrings and necklaces. The 1v0 board has the same outline and back, so they fit both.

## Attachment test

Thirteen minimal holders that differ only in how they grip the board, to find out on real boards which one holds, and whether glue is needed.

![The thirteen numbered holders](attachment-test.jpg)

| No. | Grip | Room around the board | What to look for |
| ---: | --- | --- | --- |
| 1, 2, 3, 4 | Press fit | 0, 0.05, 0.10, 0.15 mm | The loosest one that still holds when shaken |
| 5 | Eight crush ribs, 0.05 mm too tight | 0.15 mm | Grips even if the print is slightly off |
| 6, 7 | Three snap lips, reaching 0.15 or 0.25 mm over the edge | 0.10 mm | Clicks in, and comes out without cracking |
| 8, 9 | Clip, open at the bottom, with a 0.20 mm lip all along. 9 reaches further round. | 0.05 mm | Springs over the board; the bottom stub can stay |
| 10 | Glue ring with a wider ledge | 0.20 mm | Needs glue |
| 11 | Glue cap, only at the top. The smallest: 0.1 g. | 0.10 mm | Needs glue. Does it hold with so little? |
| 12, 13 | 9 and 11 with a 2.5 mm eye, for a necklace | | |

All of them share the same parts:

- **Band:** 0.9 mm wide, which is two printed lines, and 1.6 to 1.8 mm tall. It stands just above the LEDs. The ledge behind the board is 0.4 mm thick.
- **Loop:** a 1.3 mm hole with 1 × 1.4 mm of plastic round it, as close to the board as the upper stub allows. It sticks out 3.6 to 3.8 mm, against 6.2 mm on the back cover. The lines run round the hole, so the weight pulls along them. By hand calculation it takes about 2 kg in PLA (1.4 kg for the larger eye), while an earring weighs a few grams.
- **Room** at the sides for the battery holder's solder tabs, which reach 0.03 mm past the board's edge, and at the top and bottom for the stubs left by the panel.
- **Tag:** the number snaps off. Trim what is left with a knife.

In the CAD none of them overlaps the board, its parts, the battery or a 0.45 mm stub, except the ribs, which are meant to, and the stubs in no. 1, which it only just touches. The battery slides out past all of them, tipped by up to 5°.

**Print** [attachment-test-pla.bgcode](../../case/solidcraft/print/attachment-test-pla.bgcode) on a CORE One with the high-flow 0.4 mm nozzle: 12 minutes, 3 g of PLA. For another printer or nozzle, slice [attachment-test.3mf](../../case/solidcraft/print/attachment-test.3mf) with 0.2 mm layers, no supports and a 2 mm brim. Remove all of the brim before judging a fit.

**Test** with the battery out. The scalloped edge of the battery holder points to the loop. Try 4 first and work down to 1, so that no board gets stuck in a ring that is too tight. Press on the board's edge, never on the LEDs.

The sizes are in `TESTS` in [attachment.py](../../case/solidcraft/attachment.py). Run it again after a change.

## Fuller holders

Made before the test above, with wider bands and larger loops.

![Six holders with the board in each](wearables.jpg)

| Holder | Wear it with | Holds the board by | File |
| --- | --- | --- | --- |
| Glue-on earring | Leverback or fish hook | Glue | [glueEarring](../../case/solidcraft/print/glueEarring.stl) |
| Glue-on pendant | Cord, or a jump ring and chain, through a 4 mm eye | Glue | [gluePendant](../../case/solidcraft/print/gluePendant.stl) |
| Petal pendant | The same | Glue | [gluePendantPetal](../../case/solidcraft/print/gluePendantPetal.stl) |
| Two-eye necklace | A chain end on each side through 2.2 mm eyes, so it cannot turn round | Glue | [glueNecklace](../../case/solidcraft/print/glueNecklace.stl) |
| Snap-on pendant | Cord or jump ring, 4 mm eye | Three lips | [backCoverPendant](../../case/solidcraft/print/backCoverPendant.stl) with [ejector](../../case/solidcraft/print/ejector.stl) |
| Snap-on earring | Leverback | Three lips | [backCover](../../case/solidcraft/print/backCover.stl) with [ejector](../../case/solidcraft/print/ejector.stl) |
| Snap-on hoop | Leverback | Spring of the hoop | [earringHoop](../../case/solidcraft/print/earringHoop.stl) |

### Printing

[wearables.3mf](../../case/solidcraft/print/wearables.3mf) has all of them on one plate: a pair of each earring, one of each necklace and four ejectors. Each is a separate object, so one that fails can be cancelled at the printer.

[wearables-pla.bgcode](../../case/solidcraft/print/wearables-pla.bgcode) is the same plate, sliced for a Prusa CORE One with the 0.4 mm **high-flow** nozzle and PLA: 18 minutes, 5 g.

| Setting | Value |
| --- | --- |
| Profile | 0.20mm BALANCED, Generic PLA |
| Walls, infill | 3 perimeters, 100 % rectilinear |
| Brim | 2 mm, outside only. Peel or cut it off. |
| Supports | None |

### Putting a board in

1. **Break the board out of its panel.** It leaves a small stub at the top and the bottom. The glue-on rings have a pocket for each, 3.6 mm wide and 0.75 mm deep. For the snap-on ones, file the stubs flush. Sand wet and wear a mask: the dust is glass fibre.
2. **Turn it the right way.** The scalloped edge of the battery holder points to the eye, and between the eyes on the two-eye necklace. That is where the battery comes out.
3. **Try it dry.** The board drops in from the front and rests on the ledge at the bottom.
4. **Glue**, with the battery out. Put a thin line on the ledge and small dots on the wall beside the board's edge. Use a flexible or slow glue such as E6000 or epoxy. Avoid super glue: its fumes leave a white haze and can get into the microphone.
5. **Keep glue away** from the holder's springs, the solder tabs at the sides and the microphone's hole on the back.
6. **Fit the battery** from the top once the glue is hard, + side to the back. To take it out, push its bottom edge up from behind.

For the snap-on cover, push the ejector in before the board. See [building an earring](../manufacturing.md#building-an-earring).

### Checked, and still to find out

| Check | Result |
| --- | --- |
| Overlap with the board, its parts and the battery | None, in all seven |
| Stubs up to 2.6 × 0.45 mm | Clear in the glue-on rings |
| Battery sliding out past a glue-on ring | Clear, tipped by up to 6°. Checked against the ring only, not the holder's springs. |
| Sliced tool paths | Closed walls and eyes, no supports needed |

Nothing has been test-fitted yet. The positions of the stubs come from photos of the panel. If a ring is tight or loose, change `glueR` in `glueRing()` in [build.py](../../case/solidcraft/build.py). PLA softens at about 55 °C, so do not leave one in a hot car, and the ejector's arm may crack in PLA after repeated use.

To build the parts and the plate again:

```bash
cd case/solidcraft && python3 build.py glueEarring gluePendant gluePendantPetal glueNecklace backCoverPendant && python3 plate.py
```
