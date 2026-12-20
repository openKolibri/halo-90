# HALO-90 firmware

One source file, [src/halo.c](src/halo.c), for the STM8L151G6U6 on the 1v0 board. What it does is in the [main readme](../readme.md#firmware); pin changes and serial tuning are in [making changes](../docs/making-changes.md#the-firmware).

## Setup

You need `make`, [SDCC](http://sdcc.sourceforge.net/) and [stm8flash](https://github.com/vdudouyt/stm8flash).

| System | Packages |
| --- | --- |
| macOS | `brew install sdcc pkg-config libusb` |
| Ubuntu, WSL | `sudo apt install make sdcc pkg-config libusb-1.0-0-dev` |

Build stm8flash from source:

```bash
git clone https://github.com/vdudouyt/stm8flash.git && make -C stm8flash && sudo make -C stm8flash install
```

## Build and flash

Take the battery out of the earring before connecting the ST-Link V2.

```bash
make
```

```bash
make flash
```

The result is `build/halo-fw.ihx`. Copies of SDCC or stm8flash in `../tools/` are used first if present. On Windows, `make flash` uses `STVP_CmdLine.exe` if it is in the path.

To flash a batch, one board after another:

```bash
make flash-loop
```

Put a board on the ST-Link. It is flashed and read back, and a sound says whether it passed: Glass for a pass, Basso for a failure, with stm8flash's last lines printed. Take it off and put on the next one. Ctrl-C stops it and prints how many passed. stm8flash exits with 0 even when it fails, so the loop goes by what it prints. Every read pauses the chip, and stm8flash restarts it only after a write, so the loop restarts the board itself after its check and after each look, every 2 s, to see whether the board is still on. Its LEDs come on, but their pattern starts over each time until it is taken off.

`make probe` asks whether a board is on the ST-Link (it prints "Bytes received" if one is), `make verify` compares a board with the image, and `make reset` restarts its program. None of them changes what is on the board. After `probe` or `verify` the chip stays paused until `reset` or a power cycle.
