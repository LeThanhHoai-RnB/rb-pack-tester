# Controller — SBC Linux (bước D1)

App điều khiển chạy trên SBC Linux (Cortex-A), bước **D1** (BMS giả + module cầu + controller,
chưa có công suất). Cross-compile bằng `arm-none-linux-gnueabihf`.

## Cấu trúc
```
controller/
├── Makefile        # cross-compile arm-none-linux-gnueabihf
└── src/
    ├── main.c      # vòng lặp chính
    ├── state.c/h   # state machine BOOT/IDLE/READY/RUNNING/FAULT
    ├── safety.c/h  # E-STOP (EPO) + alarm (fail-safe)
    ├── spi.c/h     # SPI master (đọc frame từ module cầu)
    └── log.h       # logging tối giản
```

## Build
```powershell
# kích hoạt toolchain
. C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\tools\env.ps1
cd C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\rb-pack-tester\controller
make
# -> rb-pack-controller (ARM Linux binary)
```

## Vai trò bước D1
- SPI master đọc frame BMS (đã decode bởi module cầu) -> `bms_online`.
- State machine quyết `READY -> RUNNING` khi có BMS + lệnh start.
- E-STOP (EPO) mất -> `FAULT` + fail-safe (mở contactor).

## TODO (HAL Linux)
- `spi.c`: open `/dev/spidev0.0` + `SPI_IOC_*` (cần sysroot Linux đầy đủ).
- `safety.c`: đọc GPIO EPO (qua `/sys/class/gpio/...` hoặc ngõ vào đã map).
- `main.c`: watchdog + `usleep` + server giao thức host (bước sau).
