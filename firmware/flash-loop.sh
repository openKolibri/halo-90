#!/bin/bash
# Flash one board after another, until Ctrl-C.
#
#   make flash-loop
#
# Put a board on the ST-Link. It is flashed and read back, and a sound says whether it passed. Take it off and put
# on the next. As with `make flash`, take the battery out first.
#
# Every read pauses the chip, and stm8flash only restarts it after a write. So after the check, and after each
# look to see whether the board is still on (every 2 s), the loop restarts it: the LEDs come on, but their pattern
# starts again each time until the board is taken off.
set -uo pipefail
cd "$(dirname "$0")"
make -s all || exit 1

answers() { make -s probe 2>&1 | grep -q 'Bytes received'; }
# A clip that is still settling can answer once and then not, so believe two answers in a row.
present() { answers && sleep .3 && answers; }
restart() { make -s reset >/dev/null 2>&1; }
# Still on if either of two looks answers; restart it after a look that reached it.
still_on() { if answers; then restart; return 0; fi; sleep .3; if answers; then restart; return 0; fi; return 1; }
sound() { if command -v afplay >/dev/null; then afplay "/System/Library/Sounds/$1.aiff" & else printf '\a'; fi; }

passed=0 failed=0
trap 'echo; echo "$passed passed, $failed failed"; exit 0' INT
while true; do
    echo "Waiting for a board ..."
    until present; do sleep .5; done
    sleep .5                                    # let the pins settle
    n=$((passed + failed + 1))
    # stm8flash exits with 0 even when it fails, so go by what it prints.
    log=$(make -s flash 2>&1; make -s verify 2>&1)
    restart
    if grep -q 'Bytes written' <<<"$log" && grep -q 'Bytes verified' <<<"$log"; then
        passed=$((passed + 1)); echo "Board $n: flashed and checked"; sound Glass
    else
        failed=$((failed + 1)); echo "Board $n: FAILED"; tail -4 <<<"$log" | sed 's/^/    /'; sound Basso
    fi
    echo "Take it off"
    while still_on; do sleep 2; done
done
