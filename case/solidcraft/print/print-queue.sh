#!/bin/bash
# A print folder for macOS: sliced files put in ~/PrintQueue are uploaded to a Prusa printer.
# They are only uploaded. Start each one on the printer's screen, once the bed is clear.
#
#   ./print-queue.sh on <printer address>   switch on; asks for the PrusaLink password if the Keychain has none
#   ./print-queue.sh off                    switch off; keeps the folder and the password
#   ./print-queue.sh password               store a new password
#   ./print-queue.sh status                 is it on, and what has it sent?
#
# Files end up in ~/PrintQueue/sent or ~/PrintQueue/failed. The log is ~/PrintQueue/log.txt.
# The job runs its own copy of these scripts, so changing them here does nothing until it is switched on again.
set -euo pipefail
umask 077
HERE=$(cd "$(dirname "$0")" && pwd)
LABEL=local.prusalink.print-queue
APP="$HOME/Library/Application Support/PrintQueue"
PLIST="$HOME/Library/LaunchAgents/$LABEL.plist"
QUEUE="$HOME/PrintQueue"

password() { echo "PrusaLink password for maker, from the printer's PrusaLink settings:"; security add-generic-password -U -s PrusaLink -a maker -w; }
loaded() { launchctl print "gui/$(id -u)/$LABEL" >/dev/null 2>&1; }
unload() { if loaded; then launchctl bootout "gui/$(id -u)/$LABEL"; fi; }
tell() { osascript -e 'on run a' -e 'display notification (item 2 of a) with title (item 1 of a)' -e 'end run' "$1" "$2" >/dev/null 2>&1 || true; }

on() {
    [ $# = 1 ] || { echo "usage: $0 on <printer address>" >&2; exit 2; }
    [[ $1 =~ ^[A-Za-z0-9.:-]+$ ]] || { echo "Not a printer address: $1" >&2; exit 2; }
    security find-generic-password -s PrusaLink -a maker >/dev/null 2>&1 || password
    mkdir -p "$APP" "$QUEUE/sent" "$QUEUE/failed" "$HOME/Library/LaunchAgents"
    chmod 700 "$APP" "$QUEUE"
    install -m 700 "$HERE/send.sh" "$HERE/print-queue.sh" "$APP/"
    printf '%s\n' "$1" > "$APP/printer"
    unload; rm -f "$PLIST"
    plutil -create xml1 "$PLIST"
    plutil -insert Label -string "$LABEL" "$PLIST"
    plutil -insert ProgramArguments -json '[]' "$PLIST"
    plutil -insert ProgramArguments.0 -string /bin/bash "$PLIST"
    plutil -insert ProgramArguments.1 -string "$APP/print-queue.sh" "$PLIST"
    plutil -insert ProgramArguments.2 -string run "$PLIST"
    plutil -insert WatchPaths -json '[]' "$PLIST"
    plutil -insert WatchPaths.0 -string "$QUEUE" "$PLIST"
    plutil -insert RunAtLoad -bool true "$PLIST"
    for i in 1 2 3 4 5; do launchctl bootstrap "gui/$(id -u)" "$PLIST" 2>/dev/null && break; sleep 1; done
    loaded || { echo "macOS did not accept the job" >&2; exit 1; }
    echo "On. Files put in $QUEUE are uploaded to $1."
}

run() {     # called by the job each time the folder changes
    printer=$(cat "$APP/printer")
    shopt -s nullglob
    while :; do
        found=
        for f in "$QUEUE"/*.bgcode "$QUEUE"/*.gcode; do
            if [ ! -f "$f" ] || [ -L "$f" ]; then continue; fi
            found=1 name=$(basename "$f")
            # Wait until the file has stopped growing.
            a=-1; b=$(stat -f %z "$f"); while [ "$a" != "$b" ]; do sleep 2; a=$b; b=$(stat -f %z "$f" 2>/dev/null || echo 0); done
            if said=$("$APP/send.sh" --upload-only "$printer" "$f" 2>&1); then to=sent; else to=failed; fi
            mv -f "$f" "$QUEUE/$to/$name"
            echo "$(date '+%F %T')  $to  $name  $said" >> "$QUEUE/log.txt"
            if [ $to = sent ]; then tell "Ready on the printer" "$name. Clear the bed, then start it there."; else tell "Not sent: $name" "$said"; fi
        done
        [ "$found" ] || break
    done
}

case ${1:-} in
    on) shift; on "$@" ;;
    off) unload; rm -rf "$PLIST" "$APP"; echo "Off. $QUEUE and the password in the Keychain are still there." ;;
    password) password ;;
    status) if loaded; then echo "On, sending to $(cat "$APP/printer")"; else echo Off; fi; tail -n 5 "$QUEUE/log.txt" 2>/dev/null || true ;;
    run) run ;;
    *) sed -n '2,12s/^# \{0,1\}//p' "$0"; exit 2 ;;
esac
