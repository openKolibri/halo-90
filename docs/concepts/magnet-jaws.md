# Plier tools for the case's corner magnets

Printed tools that go on the jaws of a pair of Knipex Cobra 180 pliers (87 01 180) and press the 5 × 3 mm magnets into the corners of the [39 × 74 mm storage case](../manufacturing.md#building-a-case), lid and tray. A magnet in the tool holds the case's magnet on its tip. Modelled, checked against the case's CAD and sliced; not printed yet, and not tried on the pliers.

![The four parts: the cradle, the lid nose with a magnet on its tip, and the tray nose with the loader above it](magnet-jaws.jpg)

![In use on a tray, with a magnet on the nose above its hole. The steel bars stand in for the pliers' jaws](magnet-jaws-tray.jpg)

![Cut along the jaws: on the left a tray's magnet is at its hole, on the right a lid's magnet is home](magnet-jaws-section.jpg)

## The parts

| Part | What it does |
| --- | --- |
| Cradle | Goes on one jaw. The outside of the case's corner stands in it |
| Lid nose, with the short fence | Goes on the other jaw, for lids |
| Tray nose, with the long fence | Goes on the other jaw, for trays |
| Loader | A sleeve that puts a magnet on the middle of either nose |

They need eight 5 × 3 mm magnets, all sealed in while they print: two in the side of each of the three jaw parts and one in each nose.

## How it works

- **Holding on.** Each jaw part is a channel over the jaw's tip, 7.6 mm wide. The two magnets in its side hold it to the steel, so it does not need to fit the jaw closely.
- **Staying square.** The jaw bears on a rounded ridge right over the magnet, so the part can lie flat on the case while the jaws' angle changes, by up to about 12° each way.
- **Lining up.** The fence slides down the outside of the case's corner. When the magnet reaches its hole, the fence is already 2.6 mm down the side. Push the pliers in towards the middle of the case until the fence touches, and the magnet is over the hole.
- **Stopping.** The nose is wider than the hole, so it stops on the plastic with the magnet flush.
- **The right way round.** The two noses hold their magnets opposite ways round, so every lid attracts every tray.

The holding magnet pulls with about 4.7 N by the [field model](wear-cases.md#the-field-as-it-shuts). It pulls sideways towards the middle too, but friction could stop that up to about 0.5 mm off, which is why there is a loader.

## Printing

[magnet-jaws.3mf](../../case/solidcraft/print/magnet-jaws.3mf) has all four parts, without supports. [magnet-jaws-petg.bgcode](../../case/solidcraft/print/magnet-jaws-petg.bgcode) is it sliced for PETG on the CORE One with the 0.4 mm HF nozzle, solid: about 45 minutes, 15 g, and two pauses.

1. **At 6.2 mm:** push a 5 × 3 mm magnet down each of the six slots, on its edge. Any way round.
2. **At 16.6 mm:** push a magnet flat into each of the two noses, right to the bottom. These two set the polarity of every case you make with the tools:
   - **To match cases you already have:** let a magnet snap onto a finished tray's magnet and mark the face that touches it. It goes in the tray nose, the one with the longer fence, **marked face up**. Do the same with a finished lid for the lid nose.
   - **With no finished case:** any way, as long as one is each way up.

These two holes are exactly as deep as the magnet, so that it backs the plastic that does the pressing. Its top should be level with the plastic. If it stands above, push it further before resuming.

## Using it

1. Put the cradle on the lower jaw and a nose on the upper one, each pushed on until the jaw's tip reaches the end of the channel. The cut-off corners point towards the pliers' joint.
2. Slip the loader over the nose and drop a magnet in. It should snap onto the tip. If it floats, turn it over. Lift the loader off.
3. Stand the case's corner in the cradle, open side up, with the jaws reaching in along the diagonal. The magnets go in the two corners that have holes.
4. Close the pliers until the magnet touches its hole, push the pliers in so that the fence touches both sides of the corner, and squeeze until the nose stops.
5. Open the pliers. If the magnet comes out with the nose, its hole is loose: put a drop of glue in, press again, and slide the nose off sideways.

The jaws open to 20.5 mm for a lid and 26.6 mm for a tray, against the pliers' 36 mm.

## Checked in the CAD

- **Case:** neither nose touches the lid or the tray, except at the tip, from 3.2 mm up to home, in both corners. The fence ends 0.4 mm or more above the cradle.
- **Jaw:** a bar 6.35 mm thick lies on the ridge without touching anything else, and rocks 12° each way.
- **Loader:** it goes over both noses, and clears the magnet on the tip.

## Still to find out

- **The jaws' real shape.** Knipex gives the jaw as 1/4 inch thick and 1 1/16 inches long, both rounded. The channel takes up to about 7.5 mm. How far the jaws narrow at the tip, and how the teeth sit on the ridge, only a trial will show.
- **How hard it has to be squeezed,** and whether the ridge, a line of plastic under steel teeth, stands up to many cases.
- **How well the magnet lines up.** The case's print and the tool's each add an error of about 0.1 mm.

The sizes are at the top of [magnet_jaws.py](../../case/solidcraft/magnet_jaws.py): `WALL` and `ROOM` for the jaw's channel, `TIP` for how far it goes in.
