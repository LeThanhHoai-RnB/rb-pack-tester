# HW-03 — CONTROLLER SBC CARRIER (B1) — Thiết kế (clean-room)

> NỘI BỘ Red-Blue. Khung thiết kế board **B1 Controller** (não tủ). Kế thừa nguyên lý MP157 (SBC Linux + cầu I/O) — viết mới. Pinout chỉ là **đại diện** (chốt bằng CubeMX/datasheet SoM).

## 1. Vai trò
- Chạy `controller/` (step engine + safety supervisor + host server).
- SPI **master** đọc bridge (B2), CAN/RS485 điều khiển nguồn (B3/B4/B5), UART→HMI, 2×Eth→Host PC, GPIO an toàn.

## 2. Linh kiện chính (BOM khung)
| Ref | Linh kiện | Chức năng |
|---|---|---|
| U1 | **SoM Linux Cortex-A** (MYIR/i.MX8M-Mini/RK3568) | não chính |
| U2 | **STM32G0** (an toàn phụ) | latch E-STOP + watchdog độc lập |
| U3 | CAN transceiver (TJA1443-class) | CAN nội → B3/B4 |
| U4 | RS485 transceiver (MAX3485-class) | RS485 dự phòng |
| U5 | 3V3 regulator (SOT-223) | 5V→3V3 |
| J1 | SPI→bridge (1x08: SCK/MISO/MOSI/CS/STRAP0/1/+3V3/GND) | khớp J1 bridge |
| J2/J3 | CAN / RS485 conn (1x03) | H/L/GND, A/B/GND |
| J4 | UART HMI (1x04 TX/RX/5V/GND) | màn DGUS-class |
| J5/J6 | RJ45 ×2 | 2× Ethernet |
| J7 | USB | console/nạp |
| J8 | GPIO safety (2x08) | EPO/interlock/đèn/relay |
| J9 | Analog-in (1x06) | từ sensing B6 |
| J10 | Mezzanine (2x10) | stack chuẩn |
| J11 | PWR 5V-in (1x02) | 5V/GND |

## 3. Tính năng an toàn (cải tiến so với A9)
- **MCU an toàn phụ G0**: nhận EPO cứng, nhả watchdog cho SBC, **cắt cứng độc lập CPU chính** (A9 KHÔNG có — đây là điểm yếu đã học).
- EPO-in, interlock cửa, fuse fault, IMD fault → G0 → cắt + báo SBC.

## 4. Nguồn & kết nối
- 5V in (từ B10 PSU) → 3V3 (LDO) cho MCU/logic. SoM nguồn riêng theo datasheet.
- Ma trận giao diện: SPI→B2 · CAN/RS485→B3/B4/B5 · GPIO→B5/B7 · UART→B9 · Eth→Host.

## 5. Firmware
- `controller/` (step_engine, spi_bridge, bms_model, host_proto, safety). Giao thức SPI `spi_proto.h` (CRC16).

*Hết HW-03. CAD PoC đã sinh: `cad/controller/` (gerber + STEP + 3D).*
