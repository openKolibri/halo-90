# HALO-90 story reel

15 seconds, 1080 × 1920, 30 frames a second. The portrait is painted stroke by stroke while the camera draws back from the
earring, whose LEDs follow the music. The part names fade as the camera leaves; at the end the Kolibri bird
and the name in a thin Raleway come in, in line in a thin box. There is no tagline.

| Step | File | What it does |
|---|---|---|
| Music | `beat.py` | Eight bars of dark techno at 128 BPM, made from sums and noise. No samples, so there are no rights to clear. |
| Light | `drive.cjs` | Plays the music to the earring's real firmware in the [emulator](../../../firmware/emulator) and notes how bright each of the 90 LEDs is in every frame. |
| Painting | `oils.py` | Works out every stroke: two coats of gesso on cotton, an umber wash, the drawing, then oil from wide flats down to fine rounds, with a fan brush for hair and a palette knife for two lights. |
| Earring | `../scene.py` | Renders the earring with all LEDs lit (cameras `ring` and `near`), at life size on the ear. |
| Film | `reel.py` | Lays the strokes down a piece at a time, lights the relief of paint and cloth, dims each LED to what the firmware did, and moves the camera. |
| Lettering | `thin.py` | The thin HALO-90. Raleway Thin itself was not at hand, so the outlines are carried on from its 600 and 500 weights. |
| Encoding | `finish.sh`, `check.py` | H.264 with AAC sound, then checks of size, length, loudness and whether the light keeps to the beat. |

The microphone level in `drive.cjs`, 0.089, is chosen: about 17 LEDs light between kicks and 42 on them. The red light on
the canvas is worked out from the same 90 levels, but it is stronger than the real LEDs would give, for they face outwards.

    python beat.py work/beat.wav
    node drive.cjs work/beat.wav work/diodes.json .089
    python oils.py ../sitter.jpg work/strokes.pickle
    blender -b --factory-startup -P store/ads/scene.py -- work/passes ring near      # from the repository's top folder, with height.png in work/passes
    blender -b --factory-startup -P ../exr.py -- work/passes
    python reel.py work && python reel.py work --sign
    ./finish.sh work halo90-reel.mp4 && python check.py halo90-reel.mp4 work/diodes.json

Python needs numpy, scipy, Pillow and fontTools. `reel.py` keeps the canvas at 12 px to the millimetre, so it wants a computer with memory to
spare: `--crew 1` uses less of it, and so does `--grain 1.5`, which is fine enough from frame 175 on, or 1.25 from frame 260. `--half --frames 0,100,400` makes quick tests, and `--frames 0-239` films a part, so that two
computers can share the work. The end sign is laid on by `finish.sh`, so another ending does not need a new film.
