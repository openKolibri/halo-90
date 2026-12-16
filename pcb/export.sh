#!/bin/bash
# Regenerates everything in the docs that comes from the KiCad project.
#   pcb/export.sh docs          BOM, schematic, layer images, assembly drawing
#   pcb/export.sh fab           gerbers, drill, placement and BOM in pcb/fab/ (git-ignored)
#   pcb/export.sh fab --force   the same, even though DRC reports errors
# Needs KiCad 10, and for docs also librsvg, poppler and imagemagick.
set -euo pipefail
cd "$(dirname "$0")"
K=${KICAD_CLI:-/Applications/KiCad/KiCad.app/Contents/MacOS/kicad-cli}
command -v "$K" >/dev/null || K=kicad-cli
B=halo-90.kicad_pcb
T=$(mktemp -d); trap 'rm -rf "$T"' EXIT

bom() {
  "$K" sch export bom halo-90.kicad_sch -o "$1" --group-by Value,Footprint,MPN \
    --fields 'Reference,${QUANTITY},Value,Footprint,MPN,Manufacturer' \
    --labels 'Reference,Quantity,Value,Footprint,MPN,Manufacturer' >/dev/null
}

svg() {  # output, layers
  "$K" pcb export svg $B -o "$1" -l "$2",Edge.Cuts --mode-single --page-size-mode 2 \
    --exclude-drawing-sheet --drill-shape-opt 2 >/dev/null
}

case "${1:-}" in
docs)
  bom bom.csv
  i=0
  for l in F.Cu In1.Cu In2.Cu B.Cu; do
    svg "$T/L$i.svg" $l
    rsvg-convert -f pdf "$T/L$i.svg" -o ../docs/layers/L$i.pdf
    rsvg-convert -w 1200 -b white "$T/L$i.svg" -o "$T/L$i.png"
    magick "$T/L$i.png" -colors 32 ../docs/layers/L$i.png
    i=$((i + 1))
  done
  # The fabrication layer, darkened. BT1 is drawn on the front by mistake, so leave it out.
  python3 - $B "$T/board.kicad_pcb" <<'P'
import re, sys
t = open(sys.argv[1]).read()
for m in re.finditer(r'\n\t\(footprint ".*?\n\t\)', t, re.S):
    if '"Reference" "BT1"' in m[0]:
        t = t.replace(m[0], m[0].replace('"F.Fab"', '"B.Fab"'))
open(sys.argv[2], 'w').write(t)
P
  B="$T/board.kicad_pcb" svg "$T/fab.svg" F.Fab
  sed -i.bak 's/#AFAFAF/#3A3A3A/g' "$T/fab.svg"
  rsvg-convert -w 1800 -b white "$T/fab.svg" -o "$T/fab.png"
  magick "$T/fab.png" -colors 16 ../docs/pcbAssembly/assemblyDraw.png
  # The sheet is set to A4 but the drawing runs past it, so plot it on A3.
  cp default.kicad_wks halo-90.kicad_pro "$T/"
  sed 's/(paper "A4")/(paper "A3")/' halo-90.kicad_sch > "$T/halo-90.kicad_sch"
  "$K" sch export pdf "$T/halo-90.kicad_sch" -o ../docs/design/hardware/schematic.pdf >/dev/null
  pdftoppm -r 220 -png -singlefile -x 0 -y 0 -W 2950 -H 1560 ../docs/design/hardware/schematic.pdf "$T/sch"
  magick "$T/sch.png" -colors 64 ../docs/design/hardware/schematic.png
  ;;
fab)
  if ! "$K" pcb drc $B -o "$T/drc.rpt" --severity-error --exit-code-violations >/dev/null; then
    grep '^\[' "$T/drc.rpt" | sort | uniq -c
    [ "${2:-}" = --force ] || { echo "DRC has errors; nothing exported. See docs/manufacturing.md."; exit 1; }
  fi
  rm -rf fab; mkdir fab
  "$K" pcb export gerbers $B -o fab/ --subtract-soldermask \
    --layers F.Cu,In1.Cu,In2.Cu,B.Cu,F.Mask,B.Mask,F.Paste,B.Paste,F.SilkS,B.SilkS,Edge.Cuts >/dev/null
  "$K" pcb export drill $B -o fab/ --excellon-separate-th >/dev/null
  "$K" pcb export pos $B -o fab/placement.csv --format csv --units mm --side both >/dev/null
  bom fab/bom.csv
  ls fab
  ;;
*) sed -n '2,6p' "$0"; exit 1 ;;
esac
