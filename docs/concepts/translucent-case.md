# See-through case

The storage case in tinted see-through plastic, in the spirit of the iMac G3 and the special-edition Xbox consoles. The shape is today's case; only the material changes.

## Colours

![The case in nine see-through colours](case-translucent-colours.jpg)

All nine have the frosted finish. The light comes from the same place, so they can be compared directly.

| Colour | Reminds of |
| --- | --- |
| Teal, Blueberry, Grape, Strawberry, Tangerine, Lime | The iMac G3 colours |
| Console green | The green see-through Xbox |
| Smoke, Crystal | Smoked and clear special-edition electronics |

## Finishes

![Teal in three finishes: clear, frosted and 3D printed](case-translucent-finishes.jpg)

| Finish | Look | How it could be made |
| --- | --- | --- |
| Clear | Glossy, everything inside is sharp. Closest to the Xbox. | Polished resin print or casting, or moulding |
| Frosted | Softer, with a slight haze over the earrings. Closest to the iMac. | Satin resin print or casting, or moulding |
| 3D printed | Hazy, the earrings show as soft shapes | See-through PETG on the Prusa |

## Closer

| Console green, clear, closed | Teal, frosted, open |
| --- | --- |
| ![Closed case in clear green](case-translucent-green.jpg) | ![Open case in frosted teal](case-translucent-teal.jpg) |

## What to think about

- **The inside becomes part of the look.** Magnets and their glue show, so the glue should dry clear and be applied neatly.
- **No glow when closed.** The magnets in the lid switch the earrings off. They light up only when the lid is off.
- **Walls are uneven.** The tint is deeper where the plastic is thick, mostly around the magnets and the edges.
- **Scratches** show more on the clear finish than on the frosted one.

These are renders. Tint, haze and gloss were chosen by eye, not measured from a real plastic, and a print will differ. Print one half of the case in see-through PETG before choosing a colour.

Colours are listed in `CASE_COLOURS` in [render.py](../../case/render/render.py), and finishes in `see_through()`. To render them again:

```bash
cd case/render && blender -b --factory-startup -P render.py -- case-translucent-colours case-translucent-finishes case-translucent-green case-translucent-teal
```
