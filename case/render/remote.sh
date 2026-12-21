#!/bin/bash
# Render on another computer with a faster graphics card, over SSH, and bring the pictures back.
#
#   ./remote.sh <host> [shot ...] [--draft]
#   ./remote.sh <host> necklace-case-C-snap --film [--draft]      the pictures of the film, into generated/film
#
# The host runs Windows with Blender 5.1 in its usual place and is reached by an SSH key. Run
# ../solidcraft/assembly.py (and attachment.py, necklace.py, pendant_case.py, necklace_case.py, magnet_press.py, magnet_jaws.py for their shots) here first:
# this copies the meshes they make, the board and render.py, renders there, and puts the pictures where
# render.py would have put them. A full run, with no shots named, brings back the rebuilt halo-90.blend too.
set -euo pipefail
[ $# -ge 1 ] || { echo "usage: $0 <host> [shot ...] [--draft]" >&2; exit 2; }
host=$1; shift
repo=$(cd "$(dirname "$0")/../.." && pwd)
blender='C:\Program Files\Blender Foundation\Blender 5.1\blender.exe'
work=halo-render                                  # in the remote user's home folder
tmp=$(mktemp -d); trap 'rm -rf "$tmp"' EXIT

cd "$repo"
g=case/solidcraft/generated
files=(case/render/render.py $g/board.glb $g/parts $g/placements.json)
[ -d $g/led-study ] && files+=($g/led-study)
for d in attachment necklace pendant-case necklace-case press magnet-press magnet-jaws; do [ -d $g/$d ] && files+=($g/$d/*.stl); done
for f in info C-field; do [ -f $g/necklace-case/$f.json ] && files+=($g/necklace-case/$f.json); done     # C-field from magnet_field.py
case " $* " in *' --film '*) files+=($g/necklace-case/C-snap.npz) ;; esac
for f in $g/necklace-case/*-lines.bin; do [ -f "$f" ] && files+=("$f"); done     # from gcode_lines.py
tar -czf "$tmp/in.tgz" "${files[@]}"
ssh -o BatchMode=yes "$host" "(if exist $work rmdir /s /q $work) & mkdir $work"
scp -q "$tmp/in.tgz" "$host:$work/in.tgz"
ssh -o BatchMode=yes "$host" "cd $work && tar -xzf in.tgz && mkdir docs\\concepts case\\render\\images 2>nul & \"$blender\" -b --factory-startup -P case/render/render.py -- $*" \
    | grep -E 'rendered|Error|Traceback|line [0-9]' || true
shots=$(printf ' %s' "$@" | sed 's/ --draft//; s/ --film//')
case " $* " in *' --draft '*) extra=$g/draft ;; *) extra=; [ -z "$shots" ] && extra=case/render/halo-90.blend ;; esac
case " $* " in *' --film '*) case " $* " in *' --draft '*) extra=$g/film-draft ;; *) extra=$g/film ;; esac ;; esac
for try in 1 2 3; do    # a file just written can be held for a moment, by a virus scanner for one
    ssh -o BatchMode=yes "$host" "cd $work && tar -czf out.tgz docs/concepts case/render/images $extra" && break
    [ $try = 3 ] && exit 1; sleep 5
done
scp -q "$host:$work/out.tgz" "$tmp/out.tgz"
tar -xzf "$tmp/out.tgz" -C "$repo"
echo "Back from $host: $(tar -tzf "$tmp/out.tgz" | grep -cE '\.(jpg|blend)$') files"
