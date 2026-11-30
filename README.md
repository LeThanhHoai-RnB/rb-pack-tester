# rb-pack-tester — firmware module cầu (clean-room, R&B)

Khung build mẫu cho **module cầu truyền thông** của trạm test pack (STM32G4, bare-metal).
Kiến trúc tham chiếu: `tai-lieu\TRAM-TEST-PACK-kien-truc-tham-chieu.md`.

> Clean-room: code/DBC/giao thức ở đây là **của R&B tự viết** — KHÔNG chép bản dịch
> ngược hay DBC của hãng/khách. Giữ bản dịch ngược chỉ làm tài liệu học nội bộ.

## Cấu trúc
```
rb-pack-tester/
├── CMakeLists.txt                       # build (arm-none-eabi-gcc)
├── cmake/arm-none-eabi-toolchain.cmake  # toolchain file
├── linker/STM32G474VETx.ld              # linker script (512K/128K)
├── startup/startup_stm32g4.s            # vector table + Reset_Handler
├── inc/
│   ├── hw_config.h                      # chân/strap/số kênh (chốt ở đây)
│   ├── dbc_engine.h                     # engine giải DBC tổng quát
│   ├── can_bridge.h                     # RX -> DBC -> SPI -> controller
│   └── safety.h                         # IWDG + CRC32
└── src/
    ├── main.c
    ├── dbc_engine.c                     # logic giải signal (Intel + Motorola đầy đủ/sawtooth)
    ├── can_bridge.c                     # khung luồng (TODO HAL)
    ├── safety.c                         # IWDG feed + CRC32 (TODO HAL IWDG)
    └── db_self_test.c                   # self-test decode (chạy trên target)

generated/
└── dbc_table.h                          # sinh từ example.dbc bằng `dbc_tool.py gen-c`

test/
├── db_test_vectors.h                    # test vector dùng chung (C firmware + host)
└── db_self_test_host.c                  # self-test chạy trên PC (so C vs Python)

controller/                              # app điều khiển SBC Linux (bước D1)
├── Makefile                             # cross-compile arm-none-linux-gnueabihf
├── src/ (main, state, safety, spi, log)
└── README.md

tools/
├── dbc.py          # parser .dbc + encode/decode (khớp dbc_engine.c)
├── dbc_tool.py     # CLI: list / decode / encode / gen-c / gen-py
├── example.dbc     # DBC mẫu clean-room (của R&B)
└── bms_sim.py      # bộ mô phỏng BMS giả (phát khung CAN-FD)
```

## Build
```powershell
# 1. kích hoạt toolchain (nếu chưa)
. C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\tools\env.ps1

# 2. cấu hình + build
cd C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\rb-pack-tester
cmake -B build -G Ninja -DCMAKE_TOOLCHAIN_FILE=cmake/arm-none-eabi-toolchain.cmake
cmake --build build
# -> build/rb-pack-tester.elf / .bin / .hex + .map
```

## Công cụ DBC (tools/) — đọc/ghi khung & sinh bảng signal
```powershell
$py = python   # Python 3
$t  = .\tools

# 1. xem message/signal
$py $t\dbc_tool.py list $t\example.dbc

# 2. giải mã 1 khung thô -> giá trị vật lý
$py $t\dbc_tool.py decode $t\example.dbc 0x101 cb20006400000000
#   pack_voltage = 52 V, pack_current = 10 A

# 3. mã hoá giá trị -> khung thô (gửi xuống bus)
$py $t\dbc_tool.py encode $t\example.dbc 0x101 pack_voltage=52.0,pack_current=10.0

# 4. sinh bảng signal cho firmware (C) hoặc Python — từ file .dbc CỦA ANH
$py $t\dbc_tool.py gen-c  $t\example.dbc > $t\dbc_table.h
$py $t\dbc_tool.py gen-py $t\example.dbc > $t\dbc_table.py

# 5. mô phỏng BMS giả (không cần pack thật)
$py $t\bms_sim.py --dry-run --voltage 52.0 --current 10.0 --soc 80
```

## Self-test (so sánh decode C vs Python)
```powershell
# 1 lệnh chạy TẤT CẢ: gen -> build -> self-test -> python round-trip
.\check.ps1

# chạy riêng self-test trên PC (tcc — compiler C nhỏ, trong ..\tools\tcc)
$tcc = ..\tools\tcc\tcc\tcc.exe
$tcc -I inc -I generated -I test test\db_self_test_host.c src\dbc_engine.c -o build\db_self_test_host.exe
build\db_self_test_host.exe        # -> ALL PASS: 0 failures (decode + encode)

# trên target: gọi rb_db_self_test() ở build debug (inc/db_self_test.h)
```

## Việc cần làm tiếp (điền TODO)
1. **Chốt MCU** (G431/G474) → sửa `LENGTH` trong linker script + số IRQ trong startup.
2. **Chốt chân strap/SPI/FDCAN** → điền `hw_config.h` + init HAL (CubeMX).
3. **Định nghĩa DBC pack của anh** → thay bảng mẫu trong `main.c`.
4. **HAL FDCAN/USART/SPI/IWDG** → điền các TODO trong `can_bridge.c`/`safety.c`/`main.c`.
5. **Mô phỏng BMS giả** (phát CAN-FD) để test không cần pack thật.
