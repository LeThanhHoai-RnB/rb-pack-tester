# A9 — KIỂM KÊ PHẦN MỀM & FIRMWARE CÁC MODULE (inventory R01)

> NỘI BỘ. Lập 30/11/2026 sau khi SSH root + tải toàn bộ chương trình về `controller-full\`.
> FACT = đã đọc/xác nhận trên rootfs. Quy ước: "phần mềm" = driver/thư viện chạy trên MP157; "firmware" = ảnh nạp vào MCU/DSP của module.

---

## 1. BẢNG TỔNG HỢP

| # | Module (yêu cầu) | Phần mềm (MP157) | Firmware (module nội) | Đã tải về? |
|---|---|---|---|---|
| 1 | **AC→DC (M114)** | `libdcac.so` (3.8 MB) | DSP firmware — **KHÔNG trên rootfs** (nằm trong module, chỉ Sinexcel có) | Phần mềm ✅ · Firmware ❌ |
| 2 | **DC→DC (M1402F1271)** | `libmodbus.so` (8.1 MB) | **`dc.hex`** (Intel HEX, 89.8 KB, DSP @ 0x080000–0x0C0000) | ✅ cả 2 |
| 3 | **CAN module (G4)** | `libcan.so` + `libext.so` | **`stm32.bin`** = G4 **V10431** (89.9 KB, part A99173046) | ✅ cả 2 |
| 4 | **Modbus module** | `libmodbus.so` (Modbus TCP/RTU) | (chỉ là phần mềm, không firmware riêng) | ✅ |
| 5 | **Others** | các `.so` + `CH-D7_CM4.elf` | CM4 = `CH-D7_CM4.elf`; UI(DWIN) = trong màn hình | ✅ (trừ UI DWIN) |

## 2. VỊ TRÍ FILE ĐÃ TẢI (trong `controller-full\`)

**Firmware:**
| File | Kích thước | Module | Ghi chú |
|---|---|---|---|
| `opt\BatteryDetect\log\dc.hex` | 221 294 B (HEX) / 89.8 KB (bin) | **DC/DC DSP** | flash @ 0x080000; 2878 record Intel HEX |
| `opt\BatteryDetect\log\stm32.bin` | 89 968 B | **G4 (CAN/EXT) V10431** | header `7E 40×4`, SP=0x20020000, Reset=0x0801D9CD, build Apr 12 2024 |
| `lib\firmware\CH-D7_CM4.elf` | 237 028 B | **CM4 (M4)** | firmware lõi M4, nạp qua RPMsg |

**Phần mềm (thư viện module):** `lib\libdcac.so`, `libmodbus.so`, `libcan.so`, `libcan_tt30.so`, `lib_dbc.so`, `lib_aux.so`, `libext.so`, `libnet.so`, `librly.so`, `librip.so`, `libled.so`, `libkaf.so`, `libcmlcom.so` (+ deps `libprotobuf.so.28`, `librdkafka*.so`, `libz.so`).

## 3. ĐỐI CHIẾU VỚI DANH SÁCH 0x3020

| Version 0x3020 | Module | Phần mềm/Firmware |
|---|---|---|
| BG M107 | app chính | `battery_detect` (bin) |
| TCP M347-S | giao thức Sinexcel | `libnet.so` |
| DCDC M1402F1271 | DC/DC | `libmodbus.so` + `dc.hex` |
| DCAC M114 | AC/DC | `libdcac.so` (+ DSP trong module) |
| UI M143B000 | màn hình DWIN | trong display (không trên rootfs) |
| AUX M220 | aux | `lib_aux.so` |
| EXT M109 | module G4 mở rộng | `libext.so` + `stm32.bin` (V10431) |
| NET M129 | mạng | `libnet.so` |
| RLY/RIP M200 | relay | `librly.so` + `librip.so` |
| LED M100 | đèn | `libled.so` |
| DBC M123 | DBC/BMS | `lib_dbc.so` |

## 4. CÒN THIẾU (không lấy được từ rootfs)

1. **Firmware AC/DC M114** — nằm trong DSP của module AC/DC (chỉ đọc được qua RS-485/programmer của Sinexcel). App không giữ bản nạp trên rootfs.
2. **Firmware màn hình DWIN (UI M143B000)** — nằm trong flash của màn hình DGUS, chỉ đọc qua UART (DWIN DGUS tool) hoặc xin Sinexcel.

*(Nếu cần 2 thứ trên: xin trực tiếp Sinexcel, hoặc đọc bằng công cụ lập trình riêng — ngoài phạm vi rootfs SSH.)*

---

*Hết. Giữ nội bộ Red-Blue, không đưa binary/SN/DBC ra ngoài.*
