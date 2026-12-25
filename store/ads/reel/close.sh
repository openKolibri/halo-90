#!/bin/bash
# Film the reels with a slanted opening, piece by piece: close.sh work-folder
# The closer the camera, the finer the canvas has to be painted: grain is canvas pixels to a pixel of the sitter, and --window paints only what a piece shows.
W=$1; P=${PYTHON:-python3}; cd "$(dirname "$0")" || exit 1
for piece in "0-29 16" "30-74 13" "75-134 9" "135-210 4.8" "211-336 2.6"; do set -- $piece; $P -u reel.py "$W" --crew 2 --grain "$2" --window --frames "$1" || exit 1; done
$P -u reel.py "$W" --crew 2 --grain 1.1 --frames 337-599
