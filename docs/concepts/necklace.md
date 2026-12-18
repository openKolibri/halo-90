# Necklace case for one board

Four ideas for a case that holds a single board, covers the battery and carries a chain. They are modelled and drawn to choose from. None has been printed.

![The four cases from the front, on their chains](necklace-ideas.jpg)

![The same from behind](necklace-backs.jpg)

| | A. Chain lock | B. Drop-in groove | C. Shoulders | D. Teardrop |
| --- | --- | --- | --- | --- |
| **Chain** | Goes through a 3 mm hole from side to side | Pressed into a groove from behind | Each end hooks into a shoulder | Goes through a 4.6 mm tunnel |
| **Chain type** | Any, if one end passes 3 mm | 2.4 mm ball chain, or 2.4 mm cord | 2.4 mm ball chain, cut to length | Most finished chains, if the end passes 4.6 mm |
| **Putting it on the chain** | Thread it | No threading | No threading, no clasp | Thread it |
| **Stays facing forward** | Fairly: hangs from one wide point | Fairly | Best: hangs from two points | Fairly |
| **Printed parts** | 2 | 1 | 1 | 1 |
| **Holds the board by** | The closed back | Snap lips | Snap lips | Snap lips |
| **Changing the battery** | Pull out the chain, open the back | Push the board out through the hole | The same | The same |
| **Size, without chain** | 26 × 32 mm | 26 × 33 mm | 27 × 29 mm | 26 × 34 mm |
| **PLA, time alone** | 1.5 g, 7 min | 1.6 g, 7 min | 1.6 g, 7 min | 1.7 g, 7 min |

All are 6.8 mm thick. The battery holder and cell take 4.4 mm of that, and its corners set the width.

## Which one

**A is the suggestion.** The board is held by a closed back instead of by springy lips, so it does not depend on how the [snap tests](wearables.md#second-set) turn out. The chain is the lock: it runs through the frame and the back, and while it is in, the back cannot open. That also makes the battery harder to get at by accident.

![A opened with the chain out, and closed](necklace-lock.jpg)

**C is the one to print beside it.** It hangs straightest and needs no clasp: a ball chain is cut to length and its end beads slide into the shoulders. From the front they look a little like ears, which is a matter of taste.

B is the quickest to swap between chains. D is the plainest from the front, and the easiest with a chain that is already finished.

## What they share

- **Front open,** with the rim just above the LEDs.
- **One way round.** A post behind the top of the board fits beside the cell, which sits 1.1 mm low. Upside down, the cell hits the post. This works only with the battery in.
- **No spinning.** Two more posts stop the battery holder after about 5° either way.
- **Back closed,** apart from holes for sound: three small ones on A, and a 7 mm one on the others that is also for pushing the board out. The microphone listens through the back of the board, behind the cell.
- **No supports.** A's frame prints front down and gets a smooth face. The rest print back down. A and C together take 11 minutes, all four 20 minutes, with the same settings as the [test holders](wearables.md#second-set).

The stubs left by the panel must be filed flush.

## Checked, and still to find out

In the CAD none of the cases touches the board, its parts, the solder pads, the battery holder or the cell, except the lips that grip the board's edge. A's back was swung open in ten steps to 40° and touches nothing, if it is eased out by up to 0.7 mm on the way. On the others the board tips out at the bottom. Apart from the lips, which bend, it rubs by less than 0.03 mm³.

Still open until they are printed:

- The stiffness of the three snap tongues on B, C and D. They bend across the printed layers, the weaker direction. By hand calculation they stretch about 1 % at 0.2 mm, which PLA should take.
- How tightly A's back presses on the battery holder. It has 0.06 mm of room, and the solder under the holder can raise it by more.
- Whether the ball chain stays in B's groove. Its mouth is 0.24 mm narrower than the beads. A chain thinner than 2.2 mm is not held.
- Microphone and light sensor inside a case.

## Building them

```bash
cd case/solidcraft && python3 necklace.py
```

The sizes are at the top of [necklace.py](../../case/solidcraft/necklace.py). The parts are written to `generated/necklace`, which Git ignores until one is chosen.
