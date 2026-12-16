#!/bin/bash
# Upload a sliced file to a Prusa printer through PrusaLink.
#
#   ./send.sh <printer address> <file.bgcode>                 upload and start printing: clear the bed first
#   ./send.sh --upload-only <printer address> <file.bgcode>   upload; start it on the printer's screen
#
# The password is read from the macOS Keychain. Store it there once; this asks for it without showing it:
#
#   security add-generic-password -U -s PrusaLink -a maker -w
set -euo pipefail
start='?1'
if [ "${1:-}" = --upload-only ]; then start='?0'; shift; fi
[ $# = 2 ] || { echo "usage: $0 [--upload-only] <printer address> <file.bgcode>" >&2; exit 2; }
printer=$1 file=$2
[ -f "$file" ] || { echo "No such file: $file" >&2; exit 1; }
name=$(basename "$file" | LC_ALL=C tr -c 'A-Za-z0-9._\n-' _)
password=$(security find-generic-password -s PrusaLink -a maker -w 2>/dev/null) || { echo "No PrusaLink password in the Keychain" >&2; exit 1; }
password=${password//\\/\\\\}; password=${password//\"/\\\"}
# The password goes in on standard input, so that it does not show in the process list.
code=$(printf 'user = "maker:%s"\n' "$password" | curl --config - --globoff --digest --silent --output /dev/null --write-out '%{http_code}' \
    --connect-timeout 10 --max-time 900 --upload-file "$file" \
    -H 'Content-Type: application/octet-stream' -H "Print-After-Upload: $start" -H 'Overwrite: ?1' \
    "http://$printer/api/v1/files/usb/$name") || { echo "Could not reach the printer" >&2; exit 1; }
case $code in
    201) [ "$start" = '?1' ] && echo "Sent $name. It starts printing now." || echo "Sent $name. Start it on the printer's screen." ;;
    401) echo "The printer refused the password" >&2; exit 1 ;;
    409) echo "The printer is busy or has this file open" >&2; exit 1 ;;
    *)   echo "The printer answered HTTP $code" >&2; exit 1 ;;
esac
