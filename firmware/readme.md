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
