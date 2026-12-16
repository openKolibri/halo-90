#!/bin/bash
# Regenerates everything in the docs that comes from the KiCad project.
#   pcb/export.sh docs          BOM, schematic, layer images, assembly drawing
#   pcb/export.sh fab           gerbers and the JLCPCB placement and BOM files, in pcb/fab/ (git-ignored)
#   pcb/export.sh fab --force   the same, even though DRC reports new errors
# Needs KiCad 10, and for docs also librsvg, poppler and imagemagick.
set -euo pipefail
cd "$(dirname "$0")"
K=${KICAD_CLI:-/Applications/KiCad/KiCad.app/Contents/MacOS/kicad-cli}
command -v "$K" >/dev/null || K=kicad-cli
B=halo-90.kicad_pcb
T=$(mktemp -d); trap 'rm -rf "$T"' EXIT

bom() {
  "$K" sch export bom halo-90.kicad_sch -o "$1" --group-by Value,Footprint,MPN \
    --fields 'Reference,${QUANTITY},Value,Footprint,MPN,Manufacturer,LCSC Part #' \
    --labels 'Reference,Quantity,Value,Footprint,MPN,Manufacturer,LCSC Part #' >/dev/null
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
  # The fabrication layer, darkened.
  svg "$T/fab.svg" F.Fab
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
  "$K" pcb drc $B -o "$T/drc.json" --format json --severity-error >/dev/null
  # Known and accepted, see docs/manufacturing.md: parts placed closer than their courtyards,
  # silkscreen clipped by pads, and the battery holder's pads at the board edge and over J1's holes.
  python3 - "$T/drc.json" <<'P' || [ "${2:-}" = --force ] || { echo "Nothing exported. See docs/manufacturing.md."; exit 1; }
import collections, json, sys
d = json.load(open(sys.argv[1]))
known = lambda v: v['type'] in ('courtyards_overlap', 'silk_over_copper') or (
    v['type'] in ('copper_edge_clearance', 'solder_mask_bridge') and any('of BT1' in i['description'] for i in v['items']))
new = [v for v in d['violations'] + d['unconnected_items'] if not known(v)]
print('DRC, accepted:', dict(collections.Counter(v['type'] for v in d['violations'] if known(v))))
for v in new: print('DRC, NEW:', v['type'], '-', ' / '.join(i['description'] for i in v['items']))
sys.exit(bool(new))
P
  rm -rf fab; mkdir fab
  "$K" pcb export gerbers $B -o fab/ --subtract-soldermask \
    --layers F.Cu,In1.Cu,In2.Cu,B.Cu,F.Mask,B.Mask,F.Paste,B.Paste,F.SilkS,B.SilkS,Edge.Cuts >/dev/null
  "$K" pcb export drill $B -o fab/ --excellon-separate-th >/dev/null
  (cd fab && zip -q gerbers.zip *.g* *.drl)
  python3 jlc.py fab
  ls fab
  ;;
*) sed -n '2,6p' "$0"; exit 1 ;;
esac
