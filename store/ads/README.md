# Instagram pictures: HALO-90 on a painted portrait

Everything in the picture is paint except the earring, and the earring lights the paint. Over it lies a technical sheet:
the name in Raleway, data in IBM Plex Mono, thin lines to the parts and the Kolibri bird. There is no slogan.

| File | Use |
| --- | --- |
| [halo90-feed-4x5.jpg](halo90-feed-4x5.jpg) | The portrait for the feed, 1080 × 1350 |
| [halo90-close-4x5.jpg](halo90-close-4x5.jpg) | The ear and earring close up, 1080 × 1350: a post of its own, or the second picture to swipe to |
| [halo90-story-9x16.jpg](halo90-story-9x16.jpg) | Story, 1080 × 1920, with the name clear of Instagram's own buttons |
| [reel/halo90-reel.mp4](reel/halo90-reel.mp4) | 15 second story reel with music: [how it is made](reel/README.md). Its [last picture](reel/halo90-reel-cover.jpg) serves as the cover |

[painting.jpg](painting.jpg) is the painting without earring or lettering, and [sitter.jpg](sitter.jpg) the picture it copies.

To look round the scene in Blender, make `halo90-portrait.blend` (46 MB, not in git):
`blender -b --factory-startup -P store/ads/scene.py -- <folder with height.png> --build-only --save=store/ads/halo90-portrait.blend`

## Proportions

The scene is built in real millimetres, at 6 px of the sitter to the millimetre.

| | In the scene | Real |
| --- | --- | --- |
| Ear, top to lobe | 59 mm | about 60 mm for a woman |
| Head with hair, chin to crown | 237 mm | about 220 mm and the hair |
| Ring | 25.8 mm | 25.8 mm, the shop's Ring 23 |
| Wire | through the painted hole, 8.5 mm above the lobe's edge | |

## How it is made

1. [paint.py](paint.py) paints the portrait from a sitter picture, in about 18,000 strokes from broad brushes to narrow ones.
   The direction of the brush on each part of the head, its width, the light and the last strokes are set by hand in
   the file. The colours come from the sitter. It keeps the height of the paint too.
2. [scene.py](scene.py) builds a life-size relief of the head in Blender, hangs the shop's model of the earring from the
   lobe, and renders its light in separate layers. The LEDs show a loud moment from the firmware.
3. [exr.py](exr.py) and [compose.py](compose.py) put the layers and the paint together and draw the lines and lettering.
   The figures come from the board file and the ring's model. `kolibri-bird.svg` is the bird from the shop's first logo.
   The typefaces in `type/` are under the SIL Open Font License.

The sitter is a woman who does not exist, made with an image generator. The painting is a copy of that picture. The red light on
her neck is stronger than the LEDs would give, because they face away from it.
