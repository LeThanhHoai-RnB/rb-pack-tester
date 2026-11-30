# Controller SBC Linux (bước D1) — cross-compile với arm-none-linux-gnueabihf
CROSS ?= arm-none-linux-gnueabihf-
CC    = $(CROSS)gcc
CFLAGS = -Wall -Wextra -O2 -I src

SRC = src/main.c src/state.c src/safety.c src/spi.c src/protocol.c src/server.c
BIN = rb-pack-controller

all: $(BIN)

$(BIN): $(SRC) src/*.h
	$(CC) $(CFLAGS) $(SRC) -o $@

clean:
	rm -f $(BIN)

.PHONY: all clean
