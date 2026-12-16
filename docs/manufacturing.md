# Manufacturing HALO-90 1v0

What has to be settled before ordering, then how to order, build and check the parts. The facts here were read from the KiCad project, the CAD and the datasheets on 2026-12-16.

**What has been built:** the tracks, vias, part positions and copper text are identical to the 0v9 board ordered on 2026-06-21 (commit `206fccd`), and the firmware was developed on that board. The silkscreen has changed since. The case, hoop, cover and tools have not been printed.

## Fix before ordering

`pcb/export.sh fab` refuses to export while KiCad's design rule check (DRC) reports errors. It reports 198 today, and no unconnected nets. Most come from one footprint mistake.

### Blockers

| | Problem | Where | Fix |
| --- | --- | --- | --- |
| 1 | **Copper text too close to tracks.** The "sawaiz" lettering is 0.05 mm from SDA and from PWR_MIC, and closer than the 0.127 mm rule to a ground track and to C5. A short there would disable the accelerometer or microphone. The 0v9 order had the same spacing, so some boards come out fine, but it is a risk to yield. | Front, around x -0.8, y 2.9 in KiCad | Move the text, make it smaller, or put it on the silkscreen |
| 2 | **Battery holder outline on the wrong side.** BT1 sits on the back, but its outline is drawn on the front layers. It came in with the footprint update of 2026-08-27, after the 0v9 order. It would be printed across the face and the LEDs, and it causes 156 of the 198 errors. | BT1 footprint | Move its `F.SilkS`, `F.Fab` and `F.CrtYd` items to the back. Tried on a copy: 198 errors became 42. |
| 3 | **One via is too small.** 0.2 mm drill, where the board rule is 0.25 mm. | PDM_CLK, x 4.4, y 4.8 in KiCad | Use the 0.3 mm drill of the other vias |
| 4 | **LED pin names are swapped in the symbol.** The datasheet says pin 1 is the cathode; the symbol calls pin 1 "A". The copper, silkscreen mark and firmware are right. | `XL-1005SURC.kicad_sym` | Swap the two pin names only. Do not swap pads or nets. |
| 5 | **Two BOM fields.** U1 is listed as `STM8151G6U6`; the part is `STM8L151G6U6`. BT1 has no part number. | Schematic | Correct U1's MPN; give BT1 `BAT-HLD-001`, Linx Technologies |

The renders show problem 2 as white lines across the LEDs:

![Front of the board, with the battery outline printed across it](../case/render/images/board-front.jpg)

### Decide

| | Question | Today |
| --- | --- | --- |
| 6 | Board revision | Mark the fixed board as 1v0. Today the copper says `0v9`, the back silkscreen `KOLIBRI 2026-06`, the schematic title block `0V8` |
| 7 | Mask colour and finish | KiCad says green and no finish. The renders and earlier boards are black with gold (ENIG). |
| 8 | Battery pads at the board edge | BT1's two +3V pads reach the edge (0 mm). Ask the fab to accept it, or pull the pads in by 0.2 mm or more. |
| 9 | Battery contact under the connector | J1's three alignment holes go through the battery's ground pad, which gives 3 solder mask errors. The holes are unplated, so this is probably acceptable. |
| 10 | Case tray | Two support pads cut 0.26 mm³ into the battery holder's corners on each earring. Trim the pads, or let the plastic give. |

After fix 2, 10 courtyard overlaps and 20 silkscreen warnings between small parts remain. The smallest gap between two component bodies near the centre is 0.3 mm, so ask the assembler about it, then waive these in KiCad.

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
| Smallest drill | 0.25 mm after fix 3 |
| Material | FR4 |
| Mask, silkscreen, finish | Black, white, ENIG (see 7) |
| Edge | Routed and smooth: it is worn against skin |
| Electrical test | Yes |

| Front | Inner 1 | Inner 2 | Back |
| --- | --- | --- | --- |
| ![Front copper](layers/L0.png) | ![Inner copper 1](layers/L1.png) | ![Inner copper 2](layers/L2.png) | ![Back copper](layers/L3.png) |

After the fixes, create the order files:

```bash
pcb/export.sh fab
```

This writes gerbers, drill files, placement and BOM to `pcb/fab/`, which git ignores. Look at them in a gerber viewer before ordering. To get a quote before the fixes are in, add `--force`.

## Components

| Ref | Qty | Part | Manufacturer | Description |
| --- | ---: | --- | --- | --- |
| D1–D90 | 90 | XL-1005SURC | Xinglight | Red LED, 625 nm, 0402 |
| U1 | 1 | STM8L151G6U6 | STMicroelectronics | Microcontroller, UFQFPN28 |
| U2 | 1 | SC7A20HTR | Silan | Accelerometer |
| U3 | 1 | HAL2041SO | Hallwee | Hall switch |
| Q1 | 1 | ALS-PT19-315C/L177/TR8 | Everlight | Ambient light sensor |
| Q2 | 1 | SPH0641LU4H-1 | Knowles | Digital (PDM) microphone |
| C1–C3, C5 | 4 | CL05B104KO5NNNC | Samsung | 100 nF, 0402 |
| C4 | 1 | CL05A106MQ5NUNC | Samsung | 10 µF, 0402 |
| R1–R5 | 5 | 0402WGF1002TCE | Uniroyal | 10 kΩ, 0402 |
| BT1 | 1 | BAT-HLD-001 | Linx Technologies | CR2032 holder, on the back |

That is 10 different parts and 106 placements: 105 on the front, 1 on the back. J1, TP1 and TP2 also appear in [bom.csv](../pcb/bom.csv) and the placement file. They are bare pads, so **mark them do-not-fit**.

![Assembly drawing](pcbAssembly/assemblyDraw.png)

The clipped corner or filled end marks pin 1. On the LEDs that is the cathode, which faces the centre.

### Notes for the assembler

- **LED direction.** Cathode (green mark) towards the centre, on all 90. Ask for a photo of the first board before the rest are built. KiCad and the assembler may count rotation from different starting angles.
- **Moisture.** The LEDs are MSL 3–4: keep them sealed, or bake them before soldering. They may go through reflow at most twice.
- **Microphone.** Do not wash, brush or ultrasonically clean the board after reflow, and keep vacuum and compressed air away from the sound hole. Use no-clean flux.
- **Battery holder.** Fit it after reflow, by hand, in the alignment tool.

## Printed parts

Print from the STEP files in [case/solidcraft/step](../case/solidcraft/step/).

| Part | Per pair | Size (mm) | Notes |
| --- | ---: | --- | --- |
| `earringHoop` or `cover` | 2 | 26.6 × 30.7 × 1.8 or 26.6 × 31.1 × 3.8 | One or the other per earring. Print the cover in translucent material. |
| `caseTop`, `caseBottom` | 1 each | 39 × 74 × 8.2 and 39 × 74 × 11.2 | |
| `alignBase`, `alignTop` | 1 set | 26.6 × 40 × 8 and 26.6 × 40 × 11 | Tool, reusable |
| `magnetJig` | 1 | 27.2 × 28.9 × 27.2 | Tool, reusable |

The models assume a 0.4 mm nozzle and 0.2 mm layers. Earlier cases were printed in PLA at 20 % gyroid infill and scaled to 100.2 % for shrinkage; take that as a starting point. Print one hoop and one cover first, and check the fit on a real board: the clearance is only 0.1 mm.

Also needed per case: four 5 × 3 mm and two 2 × 1 mm N35 magnets, and glue that holds nickel to the plastic. Per pair of earrings: two gold-plated leverback earwires and two CR2032 cells.

## Building an earring

![Exploded view](../case/render/images/earring-exploded.jpg)

1. **Inspect** the board: LED direction, solder bridges around U1 and U2.
2. **Solder the battery holder.** Place the holder, the hoop and the board in the alignment tool, screw it shut with four M3 screws, and solder the holder's two tabs to the pads at the board's edge. The tool is made around the hoop and has not been tried yet, also not for an earring with the cover.
3. **Flash the firmware** through J1 with a TC2030-NL cable and an ST-Link V2, *without a cell fitted*. The connector's 3 V pin is wired straight to the battery, and a CR2032 must not be charged.
4. **Test** as below.
5. **Fit the cover**, if used instead of the hoop. It goes on one way only: the notch over the microphone, the eye at the top.
6. **Hang the leverback** in the eye and check that it locks.

| Alignment tool | Notch inside the cover |
| --- | --- |
| ![Alignment tool](../case/render/images/alignment-tool.jpg) | ![Cover notch](../case/render/images/cover-inside.jpg) |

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

Two large magnets go in the lid and two in the tray. They must attract when the halves line up, and every set must use the same polarity so that lids and trays can be swapped. The two small ones go in the lid, over the hall sensors. The sensor reacts to either pole, so they can face either way.

The only gluing jig in the CAD is for the lid of an earlier case. Check it against this case before relying on it, or set each tray magnet against a finished lid.

## Making more

Earlier boards were packed hexagonally, 35 to a [panel](pcbAssembly/hexPackedPanel.png), held by small tabs. That panel is for the 0v5 outline. The 1v0 outline is a plain circle, so the idea still works, but the panel has to be drawn again. Keep tabs away from the battery pads at the left and right edges.
