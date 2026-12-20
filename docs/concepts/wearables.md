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

### Results of the first set

| No. | On a 0v9 board |
| ---: | --- |
| 7 | **Holds, but not tightly, and the board can be turned in it** |
| 1, 2, 3, 4, 5 | Loose, as first reported. To be confirmed. |
| 6, 8 to 13 | Not judged yet |

The photos also show:

- **Daylight at the sides.** It came from the room for the solder tabs, which was 42° long and cut right through. The tabs are behind the board and need far less.
- **A gap at the bottom,** from the stub pocket. This board's stub is gone.
- **Small loop holes.** The 1.3 mm ones look nearer 0.8 mm. This is read from a photo, not measured.
- **The brim still on.** It is slow to remove from parts this thin.

## Second set

Eight holders built on no. 7, printed in December 2026. **15 holds the board and stops it spinning.** 14 also looks promising; the others have not been reported yet. 15 is now the grip for the [necklace ring](necklace.md#the-ring-no-30) and, as 23, for the storage case.

14 and 15 differ only in how far the lips start below the board's front: 0.05 mm on 14, 0.12 mm on 15. So 15 presses the board harder onto its seat. Both are less than one 0.2 mm layer, so printed they come out closer than the numbers suggest.

**To wear:** [wear-15.3mf](../../case/solidcraft/print/wear-15.3mf) has a pair of 23, the earring with 15's grip that fits the storage case, and the necklace ring 30. [wear-15-petg.bgcode](../../case/solidcraft/print/wear-15-petg.bgcode) is it sliced for PETG on the CORE One with the 0.4 mm HF nozzle, using the generic PETG profile (250 °C, bed 85 °C): about 3 minutes, 0.8 g. PETG is a little springier than the PLA the fits were tried in, so check that 15's grip still clicks. A [press](press-tool.md) puts the board into 23 straight and the right way round. The 30 on this plate is for a fine chain; for the chains bought, print [31](necklace.md#no-31-for-the-chains-bought).

![The second set of numbered holders](attachment-test-2.jpg)

| No. | Grip | Room around the board | Lip | Lips press down by |
| ---: | --- | ---: | ---: | ---: |
| 14 | Snap | 0 | 0.25 mm | 0.05 mm |
| 15 | Snap | 0 | 0.25 mm | 0.12 mm |
| 16 | Snap | 0.05 mm too tight | 0.30 mm | 0.12 mm |
| 17 | 15 with a pocket for the top stub | 0 | 0.25 mm | 0.12 mm |
| 18, 19, 20 | Press fit | 0.05, 0.10, 0.15 mm too tight | | |
| 21 | Glue ring | 0.10 mm | | |

What changed on all of them:

- **The board cannot spin.** Two slots in the ledge catch the battery holder's solder tabs. In the CAD they stop it after 4° either way. They are as wide as the solder pads, so that the solder fits too.
- **No gaps in front.** The sides are closed, and so are the stub pockets, except the top one on 17. File the stubs flush for the others.
- **Lips that press.** They start slightly below the board's front edge and slope over it, so they take up the play. They cannot reach much further: the LEDs begin 0.37 mm from the edge.
- **Larger loop hole,** 1.7 mm in the CAD.
- **No brim.**

**One way round:** only 17 does this. Leave the stub on at the top of the board and file the bottom one flush. Upside down, the stub then hits the ring. The other seven still take the board upside down, so point the scalloped edge of the battery holder to the loop. Posts behind the board that meet the battery holder were considered, but its walls start 1.5 mm or more behind the board, so the holder would no longer print flat. A small notch in the edge of the 1v0 board would do it for every board.

In the CAD none of them overlaps the parts, the solder pads or the battery, and the battery slides out, tipped by up to 5°. The ones that are too tight squeeze only the board's edge.

**Print** [attachment-test-2-pla.bgcode](../../case/solidcraft/print/attachment-test-2-pla.bgcode) on a CORE One with the high-flow 0.4 mm nozzle: 5 minutes, 2 g of PLA. Clean the bed first, as there is no brim. For another printer, slice [attachment-test-2.3mf](../../case/solidcraft/print/attachment-test-2.3mf).

**Test** 14, 15, 16, then 18, 19, 20, with the battery out. Line the solder tabs up with the slots and press on the board's edge, never on the LEDs. Stop if it needs real force.

### In the storage case

The rings of the second set fit the pockets of the [storage case](../../readme.md#case), but not with an earwire on. Their loop is 2.2 mm nearer the board than the hoop's eye, so the earwire misses its slot and hits the tray and the lid. Without the earwire they fit: the ring sits on the same ledge as the hoop, 0.2 mm lower.

Nos. 22 to 29 are the same eight grips with the loop moved out to where the hoop has its eye. The case's pocket there is 3.2 mm wide, walled on one side and open to the earwire's slot on the other, so the loop is cut to it: a 1.6 mm hole with 0.8 mm walls, 0.25 mm off centre towards the slot, and a neck that narrows along the walls. They keep 0.15 mm of room or more.

![Two of them in the open tray, with their earwires on](attachment-case.jpg)

| Case version | 22 | 23 | 24 | 25 | 26 | 27 | 28 | 29 |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Same grip as | 14 | 15 | 16 | 17 | 18 | 19 | 20 | 21 |

In the CAD, with the board, battery and leverback in both pockets, the rings touch neither the tray nor the lid. The leverback's far end touches the lid by 0.01 mm³, which is a few hundredths of a millimetre. The tray's support pads cut 0.26 mm³ into each battery holder, as they do with the hoop. The board sits 0.2 mm further from the small magnet in the lid, so check that the earrings still go to sleep in the closed case.

![The eight case versions as they print](attachment-case-plate.jpg)

**Print** [attachment-case-pla.bgcode](../../case/solidcraft/print/attachment-case-pla.bgcode) on the CORE One with the high-flow 0.4 mm nozzle: 6 minutes, 2 g of PLA, no brim. For another printer, slice [attachment-case.3mf](../../case/solidcraft/print/attachment-case.3mf). Once a grip has been chosen, only its case version is needed.

The sizes of all three sets are in `TESTS`, `SECOND` and `CASE` in [attachment.py](../../case/solidcraft/attachment.py). Run it again after a change.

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

None of these fuller holders has been test-fitted yet. The positions of the stubs come from photos of the panel. If a ring is tight or loose, change `glueR` in `glueRing()` in [build.py](../../case/solidcraft/build.py). PLA softens at about 55 °C, so do not leave one in a hot car, and the ejector's arm may crack in PLA after repeated use.

To build the parts and the plate again:

```bash
cd case/solidcraft && python3 build.py glueEarring gluePendant gluePendantPetal glueNecklace backCoverPendant && python3 plate.py
```
