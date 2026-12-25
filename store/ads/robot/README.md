# HALO-90 robot reel

The [story reel](../reel/README.md) once more, with a chrome robot as the sitter: the same pose, earring, music, camera and
end sign. [robot-reel.mp4](robot-reel.mp4) is the film, [robot-reel-cover.jpg](robot-reel-cover.jpg) its last picture and
[painting.jpg](painting.jpg) the painting without earring.

It is a parody of film androids. The robot is modelled from scratch in [head.py](head.py), in the manner of the T-800 of the
Terminator films but not a copy of it: the ear mount, the vents and the black collar are its own. Pictures of the T-800
were looked at for the build of the face; none of them, and no name or sound from the films, is in the reel. Whether parody covers an advertisement differs from country to country, so check that before paying to show it.

| Step | File |
|---|---|
| The robot, in millimetres of a real head, with a hole for the earring's wire where the first sitter has one | `head.py` |
| Its place in the first portrait: background, collar, and the light that sinks away from the brow | `sit.py` |
| Every stroke, with the brush following the shine of the metal | `plan.py` |
| Film, end sign and encoding | `../reel/reel.py`, `../reel/finish.sh` |

The eyes are painted, but shine from the last bar on, and beat with the ring: `plan.py` notes where they are in `eyes.json`.

    blender -b --factory-startup -P store/ads/robot/head.py -- robot.png          # from the repository's top folder
    python sit.py robot.png ../sitter.jpg sitter.png                              # the first sitter
    python plan.py sitter.png work/strokes.pickle                                 # work also holds diodes.json, beat.wav and passes/

Then as for the first reel. `head.py --save=robot.blend` keeps the model.

## The second cut: 20 seconds, techno into polyphony

[robot-reel-polyphony.mp4](robot-reel-polyphony.mp4) ([robot-reel-polyphony-cover.jpg](robot-reel-polyphony-cover.jpg) its last picture) has the same painting on a coarser,
bleached canvas, opens on a quarter of the ring seen from the side, and has other music: [robot-score.wav](robot-score.wav), which
[score.py](score.py) computes from nothing in about 15 seconds. No samples, recordings or music generator.

| Seconds | Music | Pace |
|---|---|---|
| 0 to 3.5 | Dark techno: kick, rolling bass, acid line, hats | 160 beats a minute |
| 3.5 to 10 | The dive: one huge spread chord slides down into a single low D while the bass goes down in half steps. The kick fades into the distance, short bows take over the acid line, and a few far voices take up its tune | slowing to about 85 |
| 10 to 14.4 | The whole choir comes in at once, in the manner of Palestrina, with strings and soft brass under it | rubato, every beat broader than the last |
| 14.4 to 20 | The last chord, held for four seconds before it dies away in the church | |

One tune, D E F G A, runs through all of it. The parts are newly written, not taken from one of Palestrina's works. They are in the Dorian
mode on D, keep his rules (no parallel fifths or octaves, dissonance only as a held note that resolves, or a short passing note) and close on
D major. Every singer is a throat's resonances over a voice source with its own vibrato. `--no-voices` leaves the singers out.

LEDs, eyes, brush strokes and camera follow the music: the zoom enlarges by the same factor in every beat, so it slows down with the
pace and almost stands still under the last chord.

**The opening.** While the camera is at a slant, the earring is not a flat picture but the 3D model, filmed anew for every frame with the LEDs as
the firmware sets them. `reel.py --views` writes where the camera is, `scene.py --film` renders the ring from there, and `pack.py` makes
the result small enough to keep. `--shaded` uses Blender's plain shaded view, which takes about a minute in all, for a preview. The full picture
took 8 seconds a frame on an RTX 3070. The film mode has to switch the graphics card on, or the processor renders and needs 25.

**No jumps in the light.** The first dark strokes land beside the ring, in the close-up, so they are spread over a good second and the lamp goes down
before them and up on them. Where the slant ends, the last 3D frame melts into the flat picture of the ring over one second, and
the wire goes behind the ear with it.

**The end card.** The first two lines of [card.txt](card.txt) go into the box under the name, the third below it. The type is IBM Plex Mono, thinned.

    python score.py score.wav                                      # also writes score-beats.json and score-chord.txt
    node ../reel/drive.cjs score.wav work/diodes.json .20          # into work: score.wav as beat.wav, the others as beats.json and chord.txt, and card.txt
    python ../reel/reel.py work --views film.json                  # then blender ... scene.py -- folder --film=film.json, exr.py, and
    python ../reel/pack.py folder work/passes/film                 # the ring for the slanted frames
    PYTHON=python ../reel/close.sh work                            # all 600 frames in six pieces, with a finer canvas the closer the camera is
    VOLUME=-2.7dB ../reel/finish.sh work robot-reel-polyphony.mp4
