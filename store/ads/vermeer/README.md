# Girl with a HALO-90

The [robot's second reel](../robot/README.md) with another sitter: Vermeer's *Girl with a Pearl Earring*, about 1665, repainted from bare
canvas with a glowing HALO-90 where the pearl was. Music, earring, opening and end card are the same.
[vermeer-reel.mp4](vermeer-reel.mp4) is the film, 1080 x 1920, 20 seconds; [vermeer-reel-cover.jpg](vermeer-reel-cover.jpg) its last picture.

The picture it is painted after is in the public domain: [the Mauritshuis's photograph on Wikimedia
Commons](https://commons.wikimedia.org/wiki/File:Meisje_met_de_parel.jpg), 4095 x 4794 px. It is not kept here. A museum does not
stand behind this advertisement, so do not write as if one did.

| Step | File |
|---|---|
| The sitter: brought to life size, 6 px to the millimetre, with her ear lobe where the earring hangs; the pearl taken off, the cracks closed | `sit.py` |
| Every stroke, in Vermeer's way | `plan.py` |
| Film, end card and encoding | `../reel/reel.py`, `../reel/finish.sh` |

At life size the ring, 26 mm across, hangs just where the pearl does and clears her white collar.

**The brushwork.** A pale ground, a thin brown wash and drawing, then paint from wide to narrow. What sets it apart from the other two
portraits is the brushes in `../reel/oils.py`:

- `sable`: soft hair with a melting edge and little paint, for almost everything. Its strokes follow the folds of the turban and the form of the face.
- `badger`: a dry brush that puts nothing down but draws the wet paint into itself, over her skin. Thin soft touches then find the form again.
- `glaze`: a thin dark green over the background, as his was before it aged.
- `dab`: a dot of thick light, on the eyes and lips. These few are set by hand.

The canvas is larger than the first sitter's and the last picture wider, so two variables go before each command:

    export HALO_CANVAS=187,-221,2227,3292 HALO_LAST=1950,.557,.5545
    python sit.py girl.jpg sitter.png
    python plan.py sitter.png work/strokes.pickle .5              # about a minute and a half; 70,000 strokes
    PYTHON=python ../reel/close.sh work                            # the film; then finish.sh as for the robot

Keep work out of the system's temporary folder: a restart empties that. `../work/` is ignored by git.

Work holds the robot reel's beat.wav, beats.json, chord.txt, diodes.json, card.txt and passes/, but no eyes.json.

**The square cut**, [vermeer-square.mp4](vermeer-square.mp4), 1080 x 1080 ([first](square-first.jpg) and [last](square-last.jpg) picture), starts and ends further away, and its dark ground runs on past the picture. [square.json](square.json) holds
its shape, camera, end card and how slowly the broad strokes are drawn. `HALO_FADE` is how far the paint reaches round her before it thins out into bare cloth, which the
camera sees while she is being painted. Set these instead of the two variables above, and film the ring anew, for the camera is another:

    export HALO_CANVAS=-80,-80,2580,2580 HALO_FADE=2800 HALO_FILM=$PWD/square.json

Render the last slanted view once more, 1.3 times as wide, and pack it as `passes/film/last.npz`: it melts into the flat ring over the next
second, and at its own size the picture's edge would cut the earwire.
