# HW-00a — PHÂN TÍCH BOARD HIỆN TẠI A9 (6 THÀNH PHẦN) → ÁNH XẠ THIẾT KẾ LẠI

> NỘI BỘ Red-Blue. Lập 07/12/2026. Gộp từ khảo sát phần cứng (`A9-PHAN-CUNG-HOAN-CHINH.md`) + RE phần mềm (PM-01→06) + inventory firmware.
> Mục đích: **chốt "board A9 hiện tại là gì" → "board R&B sẽ thiết kế lại là gì"** (clean-room, giữ nguyên lý, không chép pinout/DBC hãng).

---

## 1. Bảng ánh xạ 6 thành phần → board hiện tại → board thiết kế lại

| # | Thành phần | Board hiện tại (A9/Sinexcel) | Linh kiện chính hiện tại | Board thiết kế lại (R&B) | Ghi chú |
|---|---|---|---|---|---|
| 1 | **Controller** | Bo control MP157 (MYIR MYC-YA157C = STM32MP157) | SBC A7+M4, 512MB DDR3, 8GB eMMC | **B1 Controller (SBC carrier)** | giữ nguyên lý "SBC Linux + MCU an toàn phụ" |
| 2 | **AC→DC** | Module M114 (Sinexcel) | PFC 2 chiều, RS-485 Modbus, DSP F2837x | **B3 AC/DC PFC** | mua OEM hoặc tự thiết kế; firmware DSP M114 chưa dump |
| 3 | **DC→DC** | Module M1402F1271 (Sinexcel) | DC/DC 2 chiều, CAN J1939, DSP F2837xD | **B4 DC/DC** | firmware đã RE sâu (C28x) |
| 4 | **Module CAN** | Bo G4 (3 module) | STM32G4, V10431, cầu FDCAN→SPI | **B2 Bridge (module CAN/RS485 stack)** | firmware V10431 đã RE đầy đủ |
| 5 | **Module Modbus** | (chỉ là phần mềm `libmodbus.so` trên MP157) | — | (phần mềm, nằm trong B1/B3/B4 comm) | không cần board riêng |
| 6 | **Module đèn báo** | Bo LED M100 + RLY M200 (qua serial 485) | MCU LED + relay, frame 7E40+CRC16 | **B5 Relay/Contactor + B7 Safety/LED** | gộp relay + đèn + còi |

---

## 2. Phân tích chi tiết từng thành phần

### 2.1 Controller (MP157)
- **Hiện tại:** SBC STM32MP157 (Cortex-A7 + M4), app `battery_detect` (C++ aiocharger) + 15 `.so`; M4 = cầu I/O 6 kênh (2 FDCAN + 4 SPI) qua RPMsg; giao tiếp: SPI (BMS), CAN (DC/DC), RS-485 (AC/DC), UART (HMI), TCP/UDP (PC Sinexcel).
- **Thiết kế lại (B1):** carrier mang **SoM Linux Cortex-A** (đại diện MYIR/i.MX8M-Mini/RK3568) + **MCU an toàn phụ STM32G0** (latch E-STOP/watchdog độc lập — A9 KHÔNG có lớp này, đây là cải tiến an toàn). Kết nối: SPI master→B2, CAN/RS485→B3/B4/B5, UART→HMI, 2×Eth, GPIO EPO/interlock/đèn/còi.

### 2.2 AC→DC (M114)
- **Hiện tại:** PFC 2 chiều (lưới↔bus DC ~750–1000V), điều khiển **RS-485/Modbus RTU** (FC 1–6/0F/10), bảng tham số data-driven (`ac_set.ini`: 16 tham số hệ thống + hiệu chuẩn). Firmware DSP F2837x — **chưa dump** (cần JTAG, có thể bị CSM khoá).
- **Thiết kế lại (B3):** PFC 2 chiều STM32G474 + gate driver + HRTIM; giao thức **CAN nội** (chuẩn hoá, không phải Modbus RTU rời) + RS485 dự phòng. Topo + tính toán ở `HW-01-acdc-pfc.md`.

### 2.3 DC→DC (M1402F1271)
- **Hiện tại:** DC/DC 2 chiều (CC/CV/CP), **CAN J1939 nội bộ** (149 tham số SETTING, alarm 48-bit, heartbeat), firmware DSP **F2837xD** (đã RE: vòng ADC→EMA→scale→duty→ePWM, parser mailbox, alarm→trip ePWM).
- **Thiết kế lại (B4):** DC/DC 2 chiều STM32G474 + gate driver + HRTIM; giữ nguyên lý "EMA (khâu I) + scale tuyến tính (khâu P) + clamp" từ firmware đã RE; giao thức CAN. Xem `HW-02-dcdc.md`.

### 2.4 Module CAN (G4 V10431)
- **Hiện tại:** 3 module G4 (STM32G4, bare-metal HAL), firmware **V10431**: cầu **3×FDCAN → giải DBC (bit-extract+scale+range-check) → SPI slave** lên MP157; mode-select 2 chân strap (D1 FDCAN/D2 RS485); IWDG + CRC.
- **Thiết kế lại (B2):** base board + **module CAN/RS485 xếp chồng (mezzanine)**, mỗi module 1 G4, **firmware chung chọn D1/D2 bằng strap** (giữ nguyên lý A9). Xem `HW-04-bridge.md`.

### 2.5 Module Modbus
- **Hiện tại:** `libmodbus.so` trên MP157 — Modbus TCP/RTU server + BtProcess (E52). **Không có board riêng** (chỉ là phần mềm).
- **Thiết kế lại:** giao thức Modbus chuẩn hoá thành thư viện phần mềm trong B1 (không cần board). Bảng thanh ghi → config data-driven.

### 2.6 Module đèn báo (LED + relay)
- **Hiện tại:** bo LED (còi/voice qua GPIO, LED qua serial 485 `ttySTM3`) + bo RLY (relay qua `ttySTM5` + CAN, frame `7E40` + CRC16); mapping C1/R1/BMS+/KL15 nằm ở app chính + PCI-1734 DO (PC).
- **Thiết kế lại (B5 + B7):** B5 = driver contactor/relay (C1/R1/BMS+/KL15 + aux feedback), B7 = safety + đèn tháp/còi. Xem `HW-05-relay-io.md` + `HW-07-safety-imd.md`.

---

## 3. Điểm cải tiến so với A9 (giữ nguyên lý, sửa điểm yếu)

| A9 (hiện tại) | R&B (thiết kế lại) |
|---|---|
| M4 làm cầu I/O (RPMsg) — thêm 1 lớp | MCU an toàn phụ (G0) độc lập, latch E-STOP cứng |
| AC/DC qua Modbus RTU rời, mỗi module 1 UART | CAN nội bus chung (hoặc RS485) — chuẩn hoá 1 giao thức |
| Relay/LED qua nhiều serial 485 rời | Gộp 1 board relay-io + 1 board safety (đèn/còi) |
| Không có lớp "chỉ-rig"/E-STOP guard ở tủ | Lớp an toàn 2 đường + guard (bài học HAOSEN-REPLACEMENT) |

---

## 4. Trạng thái dữ liệu (ghi rõ thiếu gì)

- ✅ **Đã có:** sơ đồ khối tủ (HW-00), CAD 5 board tín hiệu (bridge/controller/relay-io/safety-io/sensing), HW-01 AC/DC, RE firmware G4+DC/DC+AC/DC giao thức.
- ⚠️ **Thiếu:** ảnh chụp board A9 thật (chỉ có render 3D board mới); firmware AC/DC M114 (chờ JTAG); firmware màn DWIN.
- 📌 **Việc tiếp theo:** viết `HW-02..HW-10` (thiết kế chi tiết từng board) + BOM/pinout.

*Hết HW-00a. Bằng chứng board hiện tại: `A9-PHAN-CUNG-HOAN-CHINH.md`, `PM-01..06`, `A9-firmware-module-inventory.md`.*
