# Cases for the necklace and a single earring

Storage cases for the boards as they are now worn: in ring 23, the grip of no. 15 made to fit the earring case. The necklace is ring 23 with a 4 mm jump ring through its loop and the 60 cm curb chain threaded through the jump ring, as in the photos of the first one made. Each case keeps a spare CR2032 under the board, as the [earring case](../../case/) does. None has been printed yet.

There are two ideas for the necklace, A and B, to choose between, and one case for a single earring, E.

| | A, wound | B, pocket | E, single earring |
| --- | --- | --- | --- |
| Holds | The necklace, chain wound round the pendant | The necklace, chain dropped in loose | One earring with its leverback on |
| Size | 45.5 × 45.5 × 15.3 mm | 40 × 48 × 15.3 mm | 38 × 37 × 15.3 mm |
| Tray, black PETG | 23 min, 11.5 g | 19 min, 9.6 g | 18 min, 8.5 g |
| Lid, red PETG | 15 min, 8.4 g | 14 min, 7.8 g | 12 min, 5.8 g |

![A, B and E shut, side by side](necklace-cases-closed.jpg)

## What they share

- **Tray and lid:** the tray prints in black PETG, the lid in translucent red PETG, each on its own plate. They close on a 2.5 mm lip, as the earring case does.
- **Magnets:** two pairs of 5 × 3 mm magnets in opposite corners hold the lid shut. A 2 × 1 mm magnet on a post from the lid sits 0.16 mm above the hall sensor, so the board goes to sleep while the case is shut.
- **One way round:** one corner is cut off, so the lid only fits one way round and the sleep magnet always lands over the sensor. The ring's loop sits in a slot, so the board only fits one way round too.
- **Spare cell:** a CR2032 lies flat in a well under the board, with 0.4 mm of room round it. By the numbers, the board's own battery holder clears it by 0.46 mm.
- **Getting things out:** a finger notch runs down past the ring to the spare cell, to lift the ring and then the cell out. A small notch under the lid's edge at the front takes a fingernail to open it.

![Case A taken apart: the tray, the spare cell, the pendant on its chain, and the lid](necklace-case-A-exploded.jpg)

## A, wound

![Case A open, with the pendant in its island and the chain wound round it](necklace-case-A.jpg)

The pendant sits on an island in the middle, and a channel 5.8 mm wide and 11.2 mm deep runs round it. Clasp the necklace shut, hold the pendant, and wind the doubled chain round it into the channel; the clasp ends up somewhere in the channel. The jump ring goes through a gap in the island's wall at the top. The channel holds about 7 cm³, against about 5 cm³ for the chain wound loosely.

### A's lid as it prints

The lid prints solid: 100 % rectilinear infill, 3 perimeters and 0.2 mm layers, so that the red is even, with no infill grid showing through. In these two renders the lid is not the smooth model. It is built from the G-code itself: every line the printer lays down, 31 layers of them, is a strand of red plastic as wide as the line and as tall as the layer.

The strands have rounded corners and leave 5 µm between neighbours. The grooves between lines scatter light, which is what makes a printed lid hazy and shows its lines. Where lines touch they are fused, so the faces are given less than PETG's own refraction.

![Case A open, with its lid as the G-code lays it down](necklace-case-A-printed.jpg)

![Case A shut: the printed lid from above, with its top layers crossing at 45°](necklace-case-A-printed-closed.jpg)

The lid's top is the face that prints on the bed, so it takes the sheet's finish. The renders show it with the first layer's lines; on a smooth sheet it would be flatter and glossier. `case/render/gcode_lines.py` reads a plain G-code file and writes the lines for `render.py`:

```bash
python3 case/render/gcode_lines.py A-lid.gcode A-lid        # sliced with --binary-gcode=0
case/render/remote.sh <host> necklace-case-A-printed necklace-case-A-printed-closed
```

## B, pocket

![Case B open, with the pendant at the bottom and the chain in the pocket above](necklace-case-B.jpg)

The pendant sits at the bottom and the chain is dropped into a pocket above it, which wraps round the ring's shoulders. It is quicker to pack than A, but the chain may tangle. The pocket holds about 7 cm³ too.

## E, single earring

![The single earring case open, with the earring and its leverback in the tray](earring-case-single.jpg)

One pocket of the earring case, for ring 23 with the gold leverback on. The leverback lies folded flat along the ring's side, upright in a 2.77 mm slot, where the earring case keeps it. The slot runs down to 1 mm under the lever and up into the lid.

## Checked, and still to find out

FreeCAD checks in the CAD, with the board, its battery and the ring in place:

- **Tray and lid:** in all three they don't overlap, and neither touches the ring, the board, its parts, the battery holder or its cell.
- **Ring:** it sits on its ledge.
- **Magnets:** each magnet fits its pocket.
- **Spare cell:** it touches nothing and lies 0.46 mm below the board's battery holder.
- **E's leverback:** it stays clear of the tray and lid.

The chains in the renders are drawn, not simulated. Only a print will show:

- whether 60 cm of curb chain winds into A's channel as neatly as the sum says, and whether B's pocket packs it without tangling
- whether the board sleeps through the red lid, as it does in the earring case
- how the red PETG looks over the board when shut

## Building them

```bash
cd case/solidcraft && python3 necklace_case.py        # or: python3 necklace_case.py A
```

The sizes are at the top of [necklace_case.py](../../case/solidcraft/necklace_case.py). It writes the parts to `generated/necklace-case` and the plates to `print/`:

| | Tray, black PETG | Lid, translucent red PETG |
| --- | --- | --- |
| A | [necklace-case-A-tray-petg.bgcode](../../case/solidcraft/print/necklace-case-A-tray-petg.bgcode) | [necklace-case-A-lid-petg.bgcode](../../case/solidcraft/print/necklace-case-A-lid-petg.bgcode) |
| B | [necklace-case-B-tray-petg.bgcode](../../case/solidcraft/print/necklace-case-B-tray-petg.bgcode) | [necklace-case-B-lid-petg.bgcode](../../case/solidcraft/print/necklace-case-B-lid-petg.bgcode) |
| E | [earring-case-single-tray-petg.bgcode](../../case/solidcraft/print/earring-case-single-tray-petg.bgcode) | [earring-case-single-lid-petg.bgcode](../../case/solidcraft/print/earring-case-single-lid-petg.bgcode) |

They are sliced with the generic PETG profile on the CORE One with the 0.4 mm HF nozzle, without supports or a brim. The trays use 25 % infill and the lids are solid, so the red looks even. Each lid prints upside down, its flat top on the bed.
