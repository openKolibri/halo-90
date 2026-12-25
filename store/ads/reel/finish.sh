#!/bin/sh
# finish.sh work-folder out.mp4 [sign.png]: frames, music and end sign into a film that Instagram takes as it is.
# VOLUME sets the sound's level, -3.8dB if not given.
# The frames are work-folder/frames/0000.jpg and on, or near-lossless clips of them, work-folder/part-0.mkv, part-1.mkv ...
set -e
W="$1"; SIGN="${3:-$W/sign.png}"
if [ -f "$W/part-0.mkv" ]; then
  (cd "$W" && ls part-*.mkv | sed "s/.*/file '&'/" > parts.txt); set -- "$1" "$2" -f concat -safe 0 -i "$W/parts.txt"
else set -- "$1" "$2" -framerate 30 -i "$W/${FRAMES:-frames}/%04d.jpg"; fi
OUT="$2"; shift 2
LONG=$(ffprobe -v error -show_entries format=duration -of csv=p=0 "$W/beat.wav"); if [ -f "$W/chord.txt" ]; then SIGNS=$(echo "$(cat "$W/chord.txt") + .7" | bc -l); else SIGNS=$(echo "$LONG * 12.2 / 15" | bc -l); fi      # as long as the music
ffmpeg -v error -y "$@" -i "$W/beat.wav" -loop 1 -framerate 30 -i "$SIGN" -t "$LONG" \
  -filter_complex "[2:v]format=rgba,fade=t=in:st=$SIGNS:d=1.3:alpha=1[s];[0:v]format=gbrp[f];[f][s]overlay=format=gbrp,scale=out_range=tv:out_color_matrix=bt709,format=yuv420p[v]" -map "[v]" -map 1:a \
  -r 30 -c:v libx264 -preset slow -crf 16 -maxrate 24M -bufsize 48M -profile:v high -level 4.2 -g 30 \
  -colorspace bt709 -color_primaries bt709 -color_trc bt709 -af volume=${VOLUME:--3.8dB} -c:a aac -b:a 256k -ar 48000 -movflags +faststart -map_metadata -1 "$OUT"
