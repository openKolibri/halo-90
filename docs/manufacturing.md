# Manufacturing HALO-90 1v0

What has to be settled before ordering, then how to order, build and check the parts. The facts here were read from the KiCad project, the CAD and the datasheets on 2026-12-16.

**What has been built:** the 0v9 board ordered on 2026-06-21 (commit `206fccd`), on which the firmware was developed. The tracks and part positions are still the same. One via and the lettering have changed since. The case, hoop, cover and tools have not been printed.

## Board fixes made for 1v0

| Problem | Fix |
| --- | --- |
| The copper lettering "sawaiz" was 0.05 mm from SDA and PWR_MIC, under the 0.127 mm rule | Moved to the silkscreen, where it cannot short anything |
| The battery holder's outline was printed across the front and the LEDs | Mirrored and moved to the back |
| One via (PDM_CLK) had a 0.2 mm drill, under the 0.25 mm rule | 0.3 mm, like the others |
| The LED symbol had its two pin names swapped | Pin 1 is now K, as in the datasheet. Pads and nets did not change. |
| The hall sensor's pins 2 and 3 were numbered the other way round from the datasheet and JLCPCB | Renumbered: 2 is GND, 3 is OUT. Pads and nets did not change. |
| U1 was listed as `STM8151G6U6`, BT1 had no part number | `STM8L151G6U6TR` and `BAT-HLD-001` |
| The light sensor had a resistor as its 3D model | [New model](../pcb/components/ALS-PT19/ALS-PT19.step) from the datasheet |

The design rule check (DRC) went from 198 errors to 35, with no unconnected nets. What is left was on the 0v9 board too:

| Count | What | Why it is accepted |
| ---: | --- | --- |
| 20 | Silkscreen clipped by pads | The fab trims it |
| 10 | Courtyard overlaps | Small parts near the centre are packed tightly. The smallest gap between two bodies is 0.3 mm. |
| 3 | Solder mask bridge, J1 over BT1 | J1's alignment holes go through the battery's ground pad. They are unplated. |
| 2 | BT1's +3V pads reach the board edge | Question 3 below |

`pcb/export.sh fab` accepts exactly these kinds and stops on anything else.

## Before ordering

### Decide

| | Question | Today |
| --- | --- | --- |
| 1 | Board revision | Mark the fixed board as 1v0. Today the copper says `0v9`, the back silkscreen `KOLIBRI 2026-06`, the schematic title block `0V8` |
| 2 | Mask colour and finish | KiCad says green and no finish. The renders and earlier boards are black with gold (ENIG). |
| 3 | Battery pads at the board edge | BT1's two +3V pads reach the edge (0 mm). Ask the fab to accept it, or pull the pads in by 0.2 mm or more. |
| 4 | Case tray | Two support pads cut 0.26 mm³ into the battery holder's corners on each earring. Trim the pads, or let the plastic give. |
| 5 | Case for covered earrings | The case fits earrings in the open hoop. With the back cover they do not go in: the tray's recess is 22 mm wide, the cover needs about 27 mm, and the ejector's button needs room at the bottom. |

### Test on the first boards

- **Microphone level with the cell fitted.** The sound hole opens on the back, under the coin cell. The sound has to pass through the thin gap between cell and board. Compare the level with and without a cell.
- **Sleep in the closed case.** The small lid magnet sits 0.3 mm from being centred over the hall sensor. The sensor needs up to 60 gauss to switch; the field there has not been calculated or measured.
- **Current.** The sleep current is an estimate, and the running current of this firmware has not been measured.

## Circuit board

| Parameter | Value |
| --- | --- |
| Size | 24 mm round |
| Layers, thickness | 4, 0.8 mm |
| Copper | 35 µm (1 oz) on all four layers, as set in KiCad. Confirm the inner layers with the fab: 0.5 oz is more common. |
| Track and gap | 0.127 mm (5 mil) |
| Smallest drill | 0.25 mm |
| Material | FR4 |
| Mask, silkscreen, finish | Black, white, ENIG (see question 2) |
| Edge | Routed and smooth: it is worn against skin |
| Electrical test | Yes |

| Front | Inner 1 | Inner 2 | Back |
| --- | --- | --- | --- |
| ![Front copper](layers/L0.png) | ![Inner copper 1](layers/L1.png) | ![Inner copper 2](layers/L2.png) | ![Back copper](layers/L3.png) |

## Ordering from JLCPCB

```bash
pcb/export.sh fab
```

This writes everything to `pcb/fab/`, which git ignores:

| File | Upload as |
| --- | --- |
| `gerbers.zip` | Gerber file: layers, mask, silkscreen, outline and drills |
| `bom-jlc.csv` | BOM, with JLCPCB part numbers |
| `placement-jlc.csv` | CPL (pick and place) file |

Choose **Standard PCBA**: JLCPCB does not offer the accelerometer and the microphone with Economic assembly. Choose assembly on both sides if JLCPCB should also fit the battery holder.

### Part orientation

KiCad and JLCPCB do not always agree on which way round a part is at 0°. Send JLCPCB `placement-jlc.csv`, not KiCad's own placement file. [jlc.py](../pcb/jlc.py) turns each part so that JLCPCB's footprint lands on ours, and stops if the pads do not match or a part number differs.

| Part | JLCPCB's angle compared with KiCad | Largest pad offset |
| --- | --- | ---: |
| **U3 hall sensor** | **turned 180°** | 0.07 mm |
| **BT1 battery holder** | **turned 180°** | 0.20 mm (its pads are wider) |
| LEDs, U1, U2, Q1, Q2 | the same | under 0.03 mm |
| Resistors, capacitors | no direction | |

JLCPCB's pad positions were read from its part pages on 2026-12-16 and are kept in [jlc-footprints.json](../pcb/jlc-footprints.json). Add a part there if you change one.

**Look at JLCPCB's placement preview before paying.** It is the only check of the finished order:

- **U3:** the side with one lead faces the accelerometer (U2); the two leads face the top of the board.
- **BT1:** on the back, with the scalloped edge towards the top of the board. JLCPCB's handling of parts on the back could not be tried without uploading, so check this one first. Both side tabs are +, so a wrong turn would still power the board, but the cell could not slide in.
- **LEDs:** cathode towards the centre, all the way round.
- **U1:** pin 1 at the top right. **U2:** pin 1 at the top left.

## Components

| Ref | Qty | Part | JLCPCB | Manufacturer | Description |
| --- | ---: | --- | --- | --- | --- |
| D1–D90 | 90 | XL-1005SURC | C25503345 | Xinglight | Red LED, 625 nm, 0402 |
| U1 | 1 | STM8L151G6U6TR | C85325 | STMicroelectronics | Microcontroller, UFQFPN28 |
| U2 | 1 | SC7A20HTR | C19274408 | Silan | Accelerometer |
| U3 | 1 | HAL2041SO | C22400320 | Hallwee | Hall switch |
| Q1 | 1 | ALS-PT19-315C/L177/TR8 | C146233 | Everlight | Ambient light sensor |
| Q2 | 1 | SPH0641LU4H-1 | C2879853 | Knowles | Digital (PDM) microphone |
| C1–C3, C5 | 4 | CL05B104KO5NNNC | C1525 | Samsung | 100 nF, 0402 |
| C4 | 1 | CL05A106MQ5NUNC | C15525 | Samsung | 10 µF, 0402 |
| R1–R5 | 5 | 0402WGF1002TCE | C25744 | Uniroyal | 10 kΩ, 0402 |
| BT1 | 1 | BAT-HLD-001 | C7501066 | TE Connectivity (Linx) | CR2032 holder, on the back |

That is 10 different parts and 106 placements: 105 on the front, 1 on the back. J1, TP1 and TP2 are bare pads. They appear in [bom.csv](../pcb/bom.csv) but not in the JLCPCB files.

All ten were in stock at JLCPCB on 2026-12-16. The two to watch are the battery holder (365) and the microcontroller (939).

![Assembly drawing](pcbAssembly/assemblyDraw.png)

The clipped corner or filled end marks pin 1. On the LEDs that is the cathode, which faces the centre.

### Notes for the assembler

- **LED direction.** Cathode (green mark) towards the centre, on all 90. Ask for a photo of the first board before the rest are built.
- **Moisture.** The LEDs are MSL 3–4: keep them sealed, or bake them before soldering. They may go through reflow at most twice.
- **Microphone.** Do not wash, brush or ultrasonically clean the board after reflow, and keep vacuum and compressed air away from the sound hole. Use no-clean flux.
- **Battery holder.** It has to be on the board before the back cover goes on. JLCPCB can fit it, or solder it by hand: free-hand, or in the alignment tool together with a hoop.

## Printed parts

Print from the STEP files in [case/solidcraft/step](../case/solidcraft/step/).

| Part | Per pair | Size (mm) | Notes |
| --- | ---: | --- | --- |
| `backCover` with `ejector`, or `earringHoop` | 2 | 26.6 × 31.5 × 5.9 with 15.9 × 19.3 × 3, or 26.6 × 30.7 × 1.8 | One or the other per earring |
| `caseTop`, `caseBottom` | 1 each | 39 × 74 × 8.2 and 39 × 74 × 11.2 | |
| `alignBase`, `alignTop` | 1 set | 26.6 × 40 × 8 and 26.6 × 40 × 11 | Tool, reusable |
| `magnetJig` | 1 | 27.2 × 28.9 × 27.2 | Tool, reusable |

The models assume a 0.4 mm nozzle and 0.2 mm layers. Earlier cases were printed in PLA at 20 % gyroid infill and scaled to 100.2 % for shrinkage; take that as a starting point. Print one back cover or hoop first, and check the fit on a real board: the clearance is only 0.1 mm.

### Back cover

Two parts: the frame and the ejector. How they work is described in [design ideas](concepts/back-cover.md).

| On the earring | Changing the cell | The two parts, from behind |
| --- | --- | --- |
| ![Back cover, front and back](../case/render/images/earring-cover.jpg) | ![Ejector pressed, and the cell sliding out](../case/render/images/cover-battery.jpg) | ![Frame and ejector](../case/render/images/cover-inside.jpg) |

Settings for a Prusa CORE One with the 0.4 mm high-flow nozzle:

| Setting | Value |
| --- | --- |
| Files | [backCover.stl](../case/solidcraft/print/backCover.stl) and [ejector.stl](../case/solidcraft/print/ejector.stl), already lying the right way: the frame on its front rim, the ejector flat |
| Material | PETG for both. PLA works for the frame, but the ejector's arm may crack after repeated bending. |
| Profile | 0.20 mm, the standard profile for the high-flow nozzle and the material |
| Supports | None. The only bridge is 2.8 mm, over the window for the ejector's catch. |
| Walls | 3 perimeters, Arachne. The thinnest walls are 0.8 to 0.9 mm, which is two lines. |
| Infill | 100 %. Both parts are nearly all wall. |
| Brim | 2 to 3 mm on the outside of the frame, which is tall for its narrow rim |
| Plastic | About 0.7 g together |

Print several at once, or lower the speed: layers this small need time to cool.

They have not been sliced or printed yet. Adjust these in [build.py](../case/solidcraft/build.py) after the first print: `fit` if the board is tight or loose, `cupIn` if it snaps in too hard or falls out, `cellRoom` if the cell rattles or jams at the bottom.

Also needed per case: four 5 × 3 mm and two 2 × 1 mm N35 magnets, and glue that holds nickel to the plastic. Per pair of earrings: two gold-plated leverback earwires and two CR2032 cells.

## Building an earring

![Exploded view](../case/render/images/earring-exploded.jpg)

1. **Inspect** the board: LED direction, solder bridges around U1 and U2.
2. **Solder the battery holder**, if the assembler has not. Place the holder, the hoop and the board in the alignment tool, screw it shut with four M3 screws, and solder the holder's two tabs to the pads at the board's edge. The tool is made around the hoop and has not been tried yet.
3. **Flash the firmware** through J1 with a TC2030-NL cable and an ST-Link V2, *without a cell fitted*. The connector's 3 V pin is wired straight to the battery, and a CR2032 must not be charged.
4. **Test** as below.
5. **Fit the back cover**, if used instead of the hoop. First push the ejector into its slot from behind, until its catch clicks into the window. It cannot be fitted once the board is in. Then hold the board with the scalloped edge of the battery holder towards the eye. Tuck the bottom edge under the two lower lips, then press the top in until it snaps.
6. **Hang the leverback** in the eye and check that it locks.
7. **Insert the cell** from the top, + side to the back. Swing the earwire forward first. To take the cell out, press the button at the bottom up as far as it goes, then pull the cell out from behind.

![Alignment tool](../case/render/images/alignment-tool.jpg)

### Test

| Check | Expect |
| --- | --- |
| Power on | The comet lights up and hangs at the lowest point |
| Turn the earring slowly | The comet swings round the ring. Every LED lights, none stays on. |
| Play music with bass | A glow grows from the comet |
| Hold a magnet near the hall sensor | All LEDs go off, and come back when it is removed |
| Send `a` over serial (9600 baud) | `MIC alive`, density near 120/240 in silence |
| Current while asleep | A few µA. Estimated at 2–3 µA. |

## Building a case

![Open case](../case/render/images/case-open.jpg)

Two large magnets go in the lid and two in the tray. They must attract when the halves line up, and every set must use the same polarity so that lids and trays can be swapped. The two small ones go in the lid, over the hall sensors. The sensor reacts to either pole, so they can face either way. They are hard to push in by hand; a [printed press](concepts/magnet-press.md) does that. [Tools for a pair of pliers](concepts/magnet-jaws.md), not tried yet, are for the large ones, and set their polarity.

The only gluing jig in the CAD is for the lid of an earlier case. Check it against this case before relying on it, or set each tray magnet against a finished lid.

## Making more

Earlier boards were packed hexagonally, 35 to a [panel](pcbAssembly/hexPackedPanel.png), held by small tabs. That panel is for the 0v5 outline. The 1v0 outline is a plain circle, so the idea still works, but the panel has to be drawn again. Keep tabs away from the battery pads at the left and right edges.
