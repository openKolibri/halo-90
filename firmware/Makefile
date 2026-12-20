SOURCEDIR = src
BUILDDIR = build
INCLUDEDIR = include

# Use local SDCC if available, otherwise fall back to system sdcc
LOCAL_SDCC := $(firstword $(wildcard ../tools/sdcc-*/bin/sdcc))
ifneq ($(LOCAL_SDCC),)
LDCC ?= $(LOCAL_SDCC)
else
LDCC ?= sdcc
endif
CFLAGS := -lstm8 -mstm8

FIRMWARE_IMAGE = $(BUILDDIR)/halo-fw.ihx

DEBUG_FW_IMAGE = $(patsubst $(BUILDDIR)/%.ihx,$(BUILDDIR)/%.elf,$(FIRMWARE_IMAGE))
SOURCES = $(wildcard $(SOURCEDIR)/*.c)
OBJECTS = $(patsubst $(SOURCEDIR)/%.c,$(BUILDDIR)/%.rel,$(SOURCES))

.PHONY: all clean flash debug probe verify reset flash-loop

all: $(FIRMWARE_IMAGE)

clean:
	@echo "Cleaning up '$(BUILDDIR)' directory"
	rm -rf $(BUILDDIR)

# Use local stm8flash if available
LOCAL_STM8FLASH := $(firstword $(wildcard ../tools/stm8flash/stm8flash ../tools/stm8flash-master/stm8flash))
LOCAL_LIBUSB_DIR := $(firstword $(wildcard $(HOME)/homebrew/lib /opt/homebrew/lib /usr/local/lib))

flash: $(FIRMWARE_IMAGE)
ifneq (, $(shell command -v STVP_CmdLine.exe;))
	STVP_CmdLine.exe -Device=STM8L15xG4 -FileProg=$(FIRMWARE_IMAGE) -verif -no_loop -no_log
else ifneq ($(LOCAL_STM8FLASH),)
ifneq ($(LOCAL_LIBUSB_DIR),)
	DYLD_LIBRARY_PATH=$(LOCAL_LIBUSB_DIR):$$DYLD_LIBRARY_PATH $(LOCAL_STM8FLASH) -cstlinkv2 -p"stm8l151?4" -w $(FIRMWARE_IMAGE)
else
	$(LOCAL_STM8FLASH) -cstlinkv2 -p"stm8l151?4" -w $(FIRMWARE_IMAGE)
endif
else ifneq (, $(shell command -v stm8flash;))
	stm8flash -cstlinkv2 -p"stm8l151?4" -w $(FIRMWARE_IMAGE)
else
	@echo "STVP_CmdLine or stm8flash not found"
endif

# The same stm8flash as `flash` uses, for the targets below.
ifneq ($(LOCAL_STM8FLASH),)
STM8FLASH = $(if $(LOCAL_LIBUSB_DIR),DYLD_LIBRARY_PATH=$(LOCAL_LIBUSB_DIR):$$DYLD_LIBRARY_PATH )$(LOCAL_STM8FLASH)
else
STM8FLASH = stm8flash
endif
STM8 = -cstlinkv2 -p"stm8l151?4"

# Is a board on the ST-Link? Reads its option bytes and changes nothing. stm8flash exits with 0 even when nothing
# answers, so it is there only if this prints "Bytes received". Reading leaves the chip paused: `reset` restarts it.
probe: | $(BUILDDIR)
	$(STM8FLASH) $(STM8) -s opt -r $(BUILDDIR)/probe.bin

# Reads the board back and compares it with the image. It prints "Bytes verified" if they match.
verify: $(FIRMWARE_IMAGE)
	$(STM8FLASH) $(STM8) -v $(FIRMWARE_IMAGE)

# Restarts the board's program, as `flash` does when it has written it.
reset:
	$(STM8FLASH) $(STM8) -R

# Flashes one board after another until Ctrl-C. See flash-loop.sh.
flash-loop: $(FIRMWARE_IMAGE)
	@./flash-loop.sh

debug: CFLAGS += --debug
debug: $(DEBUG_FW_IMAGE)

$(BUILDDIR):
	@mkdir -p $(BUILDDIR)

$(OBJECTS): $(BUILDDIR)/%.rel : $(SOURCEDIR)/%.c | $(BUILDDIR)
	$(LDCC) $(CFLAGS) -I$(INCLUDEDIR) $(LDFLAGS) -c $< -o $@

$(FIRMWARE_IMAGE): $(OBJECTS) | $(BUILDDIR)
	$(LDCC) $(CFLAGS) --out-fmt-ihx $^ -o $@

$(DEBUG_FW_IMAGE): $(OBJECTS) | $(BUILDDIR)
	$(LDCC) $(CFLAGS) --out-fmt-elf $^ -o $@
