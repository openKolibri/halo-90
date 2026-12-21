# Cases for the necklace and a single earring

Storage cases for the boards as they are now worn: in ring 23, the grip of no. 15 made to fit the earring case. The necklace is ring 23 with a 4 mm jump ring through its loop and the 60 cm curb chain threaded through the jump ring, as in the photos of the first one made. Each case keeps a spare CR2032 under the board, as the [earring case](../../case/) does. A has been printed. In use, its closing magnets grab the chain, so [C, slide](#c-slide) replaces it: B's layout, with a lid that slides out and the magnets kept away from the chain. C has been printed and works.

There are three for the necklace, A, B and C, and one for a single earring, E.

| | A, wound | B, pocket | C, slide | E, single earring |
| --- | --- | --- | --- | --- |
| Holds | The necklace, chain wound round the pendant | The necklace, chain dropped in loose | The same as B | One earring with its leverback on |
| Size | 45.5 × 45.5 × 15.3 mm | 40 × 48 × 15.3 mm | 41 × 53 × 14.4 mm | 38 × 37 × 15.9 mm |
| Tray, black PETG | 23 min, 11.5 g | 19 min, 9.6 g | 24 min, 12.1 g, and a pause | 18 min, 8.5 g, and a pause |
| Lid, red PETG | 15 min, 8.3 g | 14 min, 7.7 g | 16 min, 7.2 g, and two pauses | 14 min, 6.8 g, and two pauses |

![A, B and E shut, side by side](necklace-cases-closed.jpg)

## What they share

This is about A, B and E. C keeps the same tray inside, but its lid and magnets are its own. E's magnets are [sealed in as it prints](#es-magnets-go-in-during-the-print), so the numbers for them below are A's and B's.

- **Tray and lid:** the tray prints in black PETG, the lid in translucent red PETG, each on its own plate. They close on a 2.5 mm lip, as the earring case does.
- **Magnets:** two pairs of 5 × 3 mm magnets in opposite corners hold the lid shut. A 2 × 1 mm magnet sits flush with the lid's inside, 1.3 mm above the hall sensor, so the board goes to sleep while the case is shut. The HAL2041 switches at 60 gauss or less, and a 2 × 1 mm N35 magnet gives an estimated 300 gauss there. The lid's pockets have crush ribs; see [the first print](#the-first-print).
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

The lid's top is the face that prints on the bed, so it takes the sheet's finish. The lids are printed on a smooth sheet, so the top comes out flatter and glossier than shown. `render.py` now presses the first layer flat. These two pictures were rendered before that, and before the lid's pockets changed, so they still show the sleep magnet's post. `case/render/gcode_lines.py` reads a plain G-code file and writes the lines for `render.py`:

```bash
python3 case/render/gcode_lines.py A-lid.gcode A-lid        # sliced with --binary-gcode=0
case/render/remote.sh <host> necklace-case-A-printed necklace-case-A-printed-closed
```

## B, pocket

![Case B open, with the pendant at the bottom and the chain in the pocket above](necklace-case-B.jpg)

The pendant sits at the bottom and the chain is dropped into a pocket above it, which wraps round the ring's shoulders. It is quicker to pack than A, but the chain may tangle. The pocket holds about 7 cm³ too.

## C, slide

![Case C with its lid half out, the chain well open and the pendant still under the lid](necklace-case-C.jpg)

B's layout with a lid that slides out like a wooden box's. In A, the 5 × 3 mm closing magnets sit 1.3 mm from the channel and the steel chain sticks to them. Here they are all at the pendant's end:

- **Lid:** a flat plate with 45° edges. The tray's walls lean over it and hold it down, with 0.2 mm of room at each side. It slides out at the pendant's end and comes right off, so no magnet ever passes over the chain.
- **Snap:** the lid's end turns down over the tray's end wall, with a pair of 5 × 3 mm magnets in each corner, face to face across the seam. They pull along the slide. With 0.6 mm of plastic on each side, the sum is about 2.6 N a pair, or 5 N in all.
- **Opening it:** the tray's foot runs under the lip and is cut away in the middle, so a fingertip can hook the lip and pull.
- **Chain:** the field in the chain well is about 6 gauss at the median and 23 at the worst corner. In A's channel, beside a magnet, it is about 850. [The field](#the-field-as-it-shuts) has more.
- **Auto-off:** the 2 × 1 mm magnet is 1.4 mm above the hall sensor and gives about 290 gauss there; the sensor needs 60 at most. It works either way up.

![Case C shut](necklace-case-C-shut.jpg)

### The field as it shuts

The field of all five magnets, calculated with the lid at different places. The lines are brightest where the field is strongest, and the case is faded so that they show.

![Lid 10 mm open: each closing magnet's lines mostly loop back to itself](necklace-case-C-field-10.jpg)

![Lid 3 mm open: lines cross the gap from each lid magnet to the tray magnet it faces](necklace-case-C-field-3.jpg)

![Lid shut: each pair of magnets acts as one longer magnet](necklace-case-C-field-0.jpg)

- **Far apart:** at 10 mm, about three quarters of a lid magnet's field loops back to itself, and the pull is under 0.1 N.
- **Joining:** by 3 mm, about half of it crosses the gap to the facing magnet, and the pull is 1 N.
- **Shut:** about three quarters crosses, so each pair acts as one longer magnet, with a pull of 5.2 N in all.

![The field in plan at 10, 3 and 1 mm open, and shut](necklace-case-C-field-map.png)

![The pull, and the field at the hall sensor, against how far the lid is open](necklace-case-C-pull.png)

- **Auto-off:** the sleep magnet slides away from the sensor with the lid. The board sleeps while the lid is within about 2 to 3 mm of shut, and a typical one wakes at about 4 mm.
- **An unusually sensitive sensor:** in the open tray, the tray's own two magnets leave about 12 gauss at the hall sensor. A typical sensor wakes below 25, but the datasheet allows one that needs less than 10. That board would stay asleep until it is lifted out.
- **Chain:** at the worst corner of the well, the pull on a steel link is about 2 % of its weight. Beside a magnet in A's channel it is about 100 times its weight, which is why the chain sticks there.

#### The snap, in slow motion

![The lid pushed, then pulled shut by its magnets, with their field lines, the pull and the speed](necklace-case-C-snap.gif)

There is a [sharper video](necklace-case-C-snap.mp4) too. A hand pushes the lid at 30 mm/s, shown 4 times slower than life. The magnets take over at about 15 mm, where their pull passes the friction, and the rest is 40 times slower: about 0.11 s until it is shut. The last 6 mm are then shown again, 400 times slower.

- **Acceleration:** the pull grows more than tenfold over the last 5 mm, so nearly all the speed comes at the very end. The 8 g lid hits the stop at about 1.5 m/s.
- **Bounce:** the lid bounces back by about 0.2 mm and settles within 2 ms.
- **LEDs:** the sensor looks every 50 ms, so the board usually goes dark just after the lid is shut, not during the snap.

The motion is calculated from the pull above, the lid's sliced weight and its magnets, with the tray held still. Two numbers are assumed, not measured: friction of 0.3, and a bounce that keeps 0.3 of the speed. With friction from 0.2 to 0.5 the lid still hits at about 1.5 m/s, but the magnets take over anywhere from 17 to 13 mm. A tight or rough slide would change this more.

The field leaves out steel: the battery cans, the chain and the jump ring would each bend the lines near them. The magnets are taken as N35 at full strength. The formula agrees with a separate sum over point charges to 0.01 %. [magnet_field.py](../../case/render/magnet_field.py) calculates it all:

```bash
alias py=/Applications/FreeCAD.app/Contents/Resources/bin/python      # needs numpy and matplotlib, and ffmpeg for the video
py case/render/magnet_field.py
case/render/remote.sh <host> necklace-case-C-field-10 necklace-case-C-field-3 necklace-case-C-field-0

py case/render/magnet_field.py snap                                  # the motion, and the field in each picture
case/render/remote.sh <host> necklace-case-C-snap --film
py case/render/magnet_field.py video
```

### Magnets go in during the print

The 2 × 1 mm magnet could not be pressed into the solid lid, even with the wider pocket and crush ribs. In C the magnets are sealed in instead, in the lid and in the tray.

**Lid.** It prints with its top on the bed, and the printer stops twice:

1. **At 2.0 mm:** drop the 2 × 1 mm magnet into the round hole. Either way up works. The steel sheet pulls it down and holds it.
2. **At 9.4 mm:** drop a 5 × 3 mm magnet into each of the two slots, on its edge. Both must face the same way: take them off one stack and keep the same face towards the outside of the case.

Check that nothing stands above the plastic, then resume at the printer. The next two or three layers close each hole.

**Tray.** The printer stops once, **at 10.4 mm**. Drop a 5 × 3 mm magnet into each of the two slots, on its edge, then push it down. It drops in freely until about 1 mm from the bottom, where two ribs grip it. Push until it touches the bottom, 0.2 mm below the plastic: one that stands proud would catch the nozzle. The layers above close the slots, 1.5 mm thick.

**Which way round.** They can't be turned once they are sealed in, so print the lid first and use it as the guide:

1. Hold a magnet against the inside of the lid's lip, at one corner. If it is pushed away, turn it over.
2. Mark the face that sticks to the lip.
3. Drop it into the tray with that face towards the front of the printer, where the lip will be. Do the same at the other corner.

In the first print the tray's slots were open at the top and 0.35 mm wider than the magnets, which sat loose and had to be glued. In the second, the slots were closed and 0.2 mm wider than the magnets, which went in easily but rattled. Now:

- **Ribs:** one on each side of the slot, 4.9 mm apart, so each presses 0.05 mm into the magnet's rim. They stop 3.1 mm up, just above the magnet's widest point, so only the last millimetre has to be pushed.
- **Slot:** 0.1 mm wider than the magnet is thick, down from 0.2 mm.

The lid is unchanged, so lids already printed fit the new tray.

If the lid's magnets faced opposite ways, the tray's would too, and with the lid off they would leave about 18 gauss along one axis at the hall sensor, against 9 facing the same way. The sensor lets go somewhere between 10 and 50 gauss, so the board might stay asleep in the open tray.

![Case C with its lid off and turned over: all of C's magnets are sealed in, the tray's under the ledge at its near end](necklace-case-C-apart.jpg)

## E, single earring

![The single earring case open, with the earring and its leverback in the tray and the magnets sealed in the lid](earring-case-single.jpg)

![The single earring case shut, seen from above through the red lid](earring-case-single-shut.jpg)

One pocket of the earring case, for ring 23 with the gold leverback on. The leverback lies folded flat along the ring's side, upright in a 2.77 mm slot, where the earring case keeps it. The slot runs down to 1 mm under the lever and up into the lid.

### E's magnets go in during the print

They are sealed in, in the tray and in the lid, as in C. The 5 × 3 mm magnets lie flat, each in a round hole 5.3 mm across with three ribs that press 0.025 mm into its rim. The magnet drops about 1 mm into the hole, then has to be pushed 2 mm to the bottom, where its top is 0.2 mm below the plastic. One that stands proud would catch the nozzle. Two layers then close the hole.

In the first tray the ribs pressed twice as deep. Both magnets went in, but were tight near the bottom, and one stopped short, which left the top rough over it. The tray and the lid now both have the easier ribs.

![The tray and the lid as they stand at the pause for the 5 × 3 mm magnets: one magnet in, the other above its hole](earring-case-single-pause.jpg)

The parts are drawn solid here; in the print, the tray's 25 % infill shows at the pause.

![One corner of the shut case cut away: a magnet in the lid and one in the tray, each under 0.4 mm of plastic](earring-case-single-sealed.jpg)

**Tray.** The printer stops once, **at 11.2 mm**. Push in both 5 × 3 mm magnets, **one each way up**: take two that are stuck together, pull them apart, and turn one over. The same way up, they would leave about 17 gauss at the hall sensor in the open tray, which could keep an unusually sensitive board asleep. One each way up leaves about 4.

**Lid.** Print it after the tray, which is the guide. Hold a magnet over each of the tray's magnets, let it snap on, and mark the face that touches the tray. Keep the two apart, front and back. The lid prints upside down, and the printer stops twice:

1. **At 3.0 mm:** drop the 2 × 1 mm magnet into the small hole. Either way up works.
2. **At 3.8 mm:** push in both 5 × 3 mm magnets, **marked face up**. The one from the tray's front corner goes in the front hole, and the other in the back.

What it changes, by the same sums as [C's field](#the-field-as-it-shuts):

- **Pull:** with 0.4 mm of plastic over each magnet, the lid holds with about 4.9 N, against 13 N with the magnets bare. C's lid holds with 5.2 N.
- **Auto-off:** the sleep magnet is up to 0.6 mm further from the hall sensor and gives about 180 gauss there, against 320. The sensor needs 60 at most.
- **Height:** the lid is 0.6 mm thicker, so that three layers cover the outside of its magnets. Trays and lids from before and after the change fit each other.

## Checked, and still to find out

FreeCAD checks in the CAD, with the board, its battery and the ring in place:

- **Tray and lid:** in all three they don't overlap, and neither touches the ring, the board, its parts, the battery holder or its cell.
- **Ring:** it sits on its ledge.
- **Magnets:** in A and B, the tray's pockets fit a 5 mm magnet, and the lid's are 0.15 mm (5 mm) and 0.2 mm (2 mm) wider in radius. Their ribs stand 0.02–0.03 mm clear of the magnet in the CAD, and grip it once the printed hole comes out slightly small.
- **Spare cell:** it touches nothing and lies 0.46 mm below the board's battery holder.
- **E's leverback:** it stays clear of the tray and lid.
- **C's slide:** the lid touches nothing at seven places from shut to 40 mm out, nor when pushed 0.15 mm to either side or 0.1 mm up. The board's tallest part is 0.8 mm below it, and the jump ring, lying as drawn, 0.7 mm.

The chains in the renders are drawn, not simulated. Only a print will show:

- whether the chain stays clear of C's leading edge when the lid slides shut
- whether the magnets keep their strength: the bed is at 85 °C for PETG, and ordinary N35 magnets are rated to 80 °C
- whether 60 cm of curb chain winds into A's channel as neatly as the sum says, and whether B's pocket packs it without tangling
- whether the board sleeps with the lid shut, as it does in the earring case; not tried yet
- how the red PETG looks over the board when shut

## The first print

Case A was printed in black and translucent red PETG, and it works. The tray's magnets went in, as they do in the earring case, because the 25 % infill gives a little. The lid prints solid, though, and its holes have no give:
- **5 × 3 mm magnets:** nearly impossible to push in.
- **2 × 1 mm sleep magnet:** would not go in at all. It sat in a thin post that hung down to 0.16 mm above the sensor.

The lids are changed since:

- **Wider pockets:** the 5 × 3 mm pockets are 5.3 mm across, against 5.05 before, and the 2 × 1 mm pocket is 2.4 mm, against 2.1.
- **Crush ribs:** three thin ribs in each pocket stand in 0.13–0.17 mm and give way as the magnet goes in. A lead-in at each mouth centres the magnet.
- **No post:** the sleep magnet now sits flush with the lid's inside. It is 1.3 mm further from the sensor, which still leaves about five times the field the sensor needs.

In the second print, the 5 × 3 mm magnets go in with a press. The 2 × 1 mm one still doesn't go in, so C and E have their magnets sealed in during the print. The lids of A and B are not changed yet.

Case C has been printed too, and the sliding lid works. Its tray's magnets were loose in open slots and had to be glued. In the next trays they were sealed in, which prints well, but they rattled. The tray now has [ribs that grip them](#magnets-go-in-during-the-print), and in that print they fit well. E's tray has been printed with its magnets sealed in the same way. Its ribs are [a little easier](#es-magnets-go-in-during-the-print) since; that version, and its lid, have not been printed yet.

If a magnet goes in loose, a drop of superglue holds it. Lift the lid and the tray's magnets pull on the lid's.

## Building them

```bash
cd case/solidcraft && python3 necklace_case.py        # or: python3 necklace_case.py A
```

The sizes are at the top of [necklace_case.py](../../case/solidcraft/necklace_case.py). It writes the parts to `generated/necklace-case` and the plates to `print/`:

| | Tray, black PETG | Lid, translucent red PETG |
| --- | --- | --- |
| A | [necklace-case-A-tray-petg.bgcode](../../case/solidcraft/print/necklace-case-A-tray-petg.bgcode) | [necklace-case-A-lid-petg.bgcode](../../case/solidcraft/print/necklace-case-A-lid-petg.bgcode) |
| B | [necklace-case-B-tray-petg.bgcode](../../case/solidcraft/print/necklace-case-B-tray-petg.bgcode) | [necklace-case-B-lid-petg.bgcode](../../case/solidcraft/print/necklace-case-B-lid-petg.bgcode) |
| C | [necklace-case-C-tray-petg.bgcode](../../case/solidcraft/print/necklace-case-C-tray-petg.bgcode), with one pause | [necklace-case-C-lid-petg.bgcode](../../case/solidcraft/print/necklace-case-C-lid-petg.bgcode), with two pauses |
| E | [earring-case-single-tray-petg.bgcode](../../case/solidcraft/print/earring-case-single-tray-petg.bgcode), with one pause | [earring-case-single-lid-petg.bgcode](../../case/solidcraft/print/earring-case-single-lid-petg.bgcode), with two pauses |

They are sliced with the generic PETG profile on the CORE One with the 0.4 mm HF nozzle, without supports or a brim. The trays use 25 % infill and the lids are solid, so the red looks even. Each lid prints upside down, its flat top on the bed. C's and E's pauses are part of their 3MFs, so they are kept if you slice it again.
