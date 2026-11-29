# rb-pack-tester — Trạm test pack pin (CLEAN-ROOM, Red-Blue)

> Khung phần mềm **của riêng Red-Blue** cho trạm test charge/discharge pack pin, rút nguyên lý từ khảo sát A9 nhưng **viết mới hoàn toàn** (không chép code/DBC Sinexcel/VinFast). Bắt đầu từ **module cầu CAN-FD + BMS giả** (bench D1, điện áp thấp, an toàn).

## Cấu trúc (3 tầng — mono-repo clean-room)
```
rb-pack-tester/
├─ firmware-bridge/        # TẦNG 1: firmware MODULE CẦU (STM32G4) — thêm vào project CubeMX
│  ├─ inc/dbc_decode.h · src/dbc_decode.c   # engine giải DBC (LE/BE+sign+scale+range+stale)
│  ├─ inc/spi_proto.h      # giao thức SPI controller↔cầu (+CRC16)
│  ├─ src/bridge_main.c    # strap mode + FDCAN RX glue + đóng gói SPI + IWDG
│  ├─ src/dbc_table_example.c   # BẢNG DBC MẪU (thay bằng pack thật của anh)
│  └─ test/test_dbc.c      # unit-test (gcc)
├─ controller/             # TẦNG 2: app CONTROLLER (Linux SBC) — xem controller/README.md
│  ├─ inc/step_engine.h · src/step_engine.c  # state machine + CỔNG VÀO BƯỚC (bài học E52)
│  ├─ src/spi_bridge.c · inc/bms_model.h · inc/host_proto.h · src/main.c
│  └─ test/test_step.c     # unit-test 3 kịch bản (BMS timeout/happy/EPO)
├─ host/                   # TẦNG 3: app HOST (PC, Python) — xem host/README.md
│  └─ rb_host/{proto,db,host,dashboard}.py   # nạp profile+start, log SQLite, dashboard web
├─ power-module/           # MODULE NGUỒN R&B TỰ LÀM — xem power-module/README.md
│  └─ dcdc-fw/             # firmware DC/DC: control_loop (CC/CV/CP min-select) + comm CAN
└─ tools/
   └─ bms_sim.py           # mô phỏng BMS pack trên CAN-FD (python-can)
```
Luồng: **pack/BMS giả → CAN-FD → [firmware cầu: giải DBC] → SPI → [controller: step engine + an toàn] → TCP → [host: log + dashboard]**.

## Chạy nhanh (chứng minh engine đúng, không cần phần cứng)
```bash
cd firmware-bridge/test
gcc -I../inc ../src/dbc_decode.c ../src/dbc_table_example.c test_dbc.c -lm -o test_dbc
./test_dbc            # kỳ vọng: == PASS ==
```
*(Firmware module đã compile sạch cho Cortex-M4 với -Wall -Wextra.)*

## Bench D1 — mục tiêu & đấu nối (điện áp thấp, AN TOÀN)
```
[PC: bms_sim.py] ──USB-CAN-FD──► FDCAN1 [Module cầu STM32G4] ──SPI slave──► [Controller/PC đọc]
```
1. **Phần cứng tối thiểu:** 1 board STM32G4 (Nucleo-G431/G474 + transceiver CAN-FD, vd MCP2558FD/TJA1443) + 1 USB-CAN-FD adapter (canable/PCAN/ZLG) nối chung bus (120Ω 2 đầu).
2. **Firmware:** tạo project CubeMX cho G4 (xem "Tích hợp CubeMX"), thả `src/*.c` + `inc/*.h` vào, nạp.
3. **Phát BMS giả:** `python tools/bms_sim.py --interface <pcan|socketcan|...> --channel <...>`.
4. **Kiểm:** module cầu giải được 0x100/0x101 → giá trị signal đúng (V/I/SOC/temp) với cờ `received|valid`; ngắt sim → sau timeout cờ `stale`. Đọc khung SPI để xác nhận (hoặc debug UART).

→ Chứng minh được chuỗi **CAN-FD → giải DBC → SPI** ở điện áp thấp **trước khi** đụng công suất/pack thật.

## Tích hợp CubeMX — xem **`cubemx-config.md`** (bảng cấu hình đầy đủ)
Glue nối HAL↔logic **đã viết sẵn** (`src/hal_glue.c` + `inc/hal_glue.h`): callback 3×FDCAN RX →
`bridge_on_canfd_rx` → engine giải DBC; `hal_now_ms/read_strap/iwdg_refresh`; `hal_glue_start()`
(filter+start FDCAN theo strap, arm SPI DMA) + `hal_glue_service()` + re‑arm SPI ở TxCplt.

Tóm tắt CubeMX: **FDCAN1/2/3** FD+BRS 500k/2M (ISO/non‑ISO theo pack); **SPI1 Slave + DMA**;
**USART1/2/3** (nếu D2); **2 GPIO input** nhãn `STRAP0/STRAP1`; **IWDG**. Trong `main.c`:
`#include "hal_glue.h"`, gọi `hal_glue_start();` trước `while(1)`, `hal_glue_service();` trong vòng.
Thả `firmware-bridge/src/*.c` + `inc/` vào project. **Bit‑timing + ví dụ ở `cubemx-config.md`.**

## 2 ranh giới (giữ nguyên)
- **Clean-room:** mọi code/DBC/giao thức ở đây là **mới**, tự thiết kế. Bản dịch ngược A9 chỉ là tài liệu học nội bộ — **không đưa vào repo sản phẩm/Git/khách**.
- **Không nạp vào tủ VinFast vận hành.** Đây là firmware cho phần cứng RIÊNG của anh.

## Bước kế (sau khi bench D1 chạy)
- App **controller (Linux)**: đọc SPI từ nhiều module cầu, state-machine step, điều khiển nguồn/relay, an toàn EPO/alarm, server cho host.
- App **host (PC)**: soạn/chạy step, DB, dashboard.
- Mở rộng **lớp công suất + an toàn đầy đủ** trước khi lên pack HV thật (xem TRAM-TEST-PACK-kien-truc-tham-chieu.md §7 và spec §D).
