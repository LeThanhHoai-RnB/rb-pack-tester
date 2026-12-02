# A9 — BÁO CÁO ĐÀO SÂU BẬC 3 (R03) — CAN DC/DC · module phụ · disasm DSP C28x

> NỘI BỘ Red-Blue. Lập 30/11/2026. Bổ sung cho R01/R02: kết quả 3 nhánh reverse-engineering bổ sung (libcan.so, aux/relay/led/kaf, và disasm toàn bộ dc.hex bằng Ghidra C28x).

---

## 1. GIAO THỨC CAN DC/DC (libcan.so → CM4 → FDCAN) — FACT

**Công thức ID 29-bit J1939:** `ID = (ID-P<<26) | (ID-PF<<16) | (ID-PS<<8) | ID-SA`.
DC/DC **CSA = 0x80**, host/A7 **SA = 0x11**, CAN port 1 @ **1 Mbit/s**, classic 8 byte.

| Hướng | Khung | ID | Ý nghĩa |
|---|---|---|---|
| Nhận | BASIC_DATA | **0x1830FF80** | V/I/status realtime |
| Nhận | **告警量** | **0x1020FF80** | **48-bit alarm (6 byte)** |
| Nhận | 模块/BUS V·I | 0x1831FF80 / 0x1834FF80 | |
| Nhận | 版本 | 0x1812FF80 | firmware version |
| Nhận | 状态量 | 0x1410FF80 / 0x1411FF80 | module/system status |
| Nhận | SETTING_RETURN | 0x18331180 | |
| Gửi | **LIFE FRAME** | **0x0850FF11** | heartbeat 1000 ms |
| Gửi | REMOTE_Data | 0x08508011 | **故障清除 = 0x5555** |
| Gửi | **SETTING_Data** | **0x08608011** | **đặt áp/dòng/mode/step (149 tham số)** |

- **Luồng**: `libcan.so` (`cantomodule::DcdcData` → `CanHandler`) ghi khung 14B `[flag][id 4B][data 8B]` qua **RPMSG** (`/dev/ttyRPMSG0/1`) xuống **CM4** (`CH-D7_CM4.elf`) → FDCAN1/FDCAN2 ra bus.
- **BMS CAN-FD nằm ở `battery_detect`** (`aiocharger::CanHandler` + `BmsGb/BmsPt/BmsFms`, GB/T 27930, ID data-driven `bmsPf[]`) qua socketcan CAN-FD — KHÔNG ở libcan.so.
- **Alarm DC/DC** = 48 bit CAN (0x1020FF80) + 8 bit 流程 → đóng gói `dcAlarm` uint64 trong libmodbus.
- **`tt30`** (libcan_tt30.so) = thiết bị test pin 2 chiều (DCDC+ACDC) riêng, J1939 PDU.

## 2. MODULE PHỤ (aux/rly/rip/led/kaf) — FACT

| .so | Chức năng | Giao tiếp | Điểm chính |
|---|---|---|---|
| `lib_aux.so` | I/O phụ: cell áp/nhiệt, áp suất, hành trình, xi-lanh, contactor, relay, cân | CAN (RPMsg→M4) + Modbus RTU | CAN ID 29-bit `[0x18 board][func][subtype][channel]`; RelayData 20 relay bit-packed |
| `librly.so` | relay | serial `/dev/ttySTM5` + CAN | frame 14B `7E 40 … 00 10` + ch + value(BE) + CRC-16; **C1/R1/BMS+/KL15 ở app chính, không trong .so** |
| `librip.so` | **Ripple** (gợn sóng dòng/nhiệt) | CAN, 8 kênh | setStart/setConfig/CreportCur/CreportTem/heartBeat |
| `libled.so` | LED + còi/voice | `/dev/ttySTM3` | `system("gpioset gpiochip2 6=1/0")`; setAcAlarm/setSystemAlarm/setChannelStatus |
| `libkaf.so` | Kafka producer | TCP | topic mặc định **`mid_data_test`**, broker **`172.16.2.240:9030`**, buffer `kafkaHisdata_*.dat` |

## 3. DISASSEMBLY `dc.hex` (Ghidra + extension C28x) — FACT

**Thiết lập:** cài thành công extension `outlandnish/ghidra-tms320c28x` (target F28377D), language `TMS320C28x:LE:32:default`. Kết quả: **22 152 lệnh, 247 hàm**, entry `_c_int00 = 0x9A678`.

⚠️ **Sửa lỗi**: `dc.bin` cũ bị map sai địa chỉ → đã dựng lại `re_fw_out\dc_le.bin`.

- **Vòng điều khiển**: đọc ADC (ADCA/ADCB @0x0B00) + **lọc EMA** (hệ số 0.05, kẹp [1848,2248]) → **scale tuyến tính** `y = 0.0273·x + 287` (nhánh 2: `0.0037·x+287`) → clamp [−10000,1100000] → duty ePWM. (EMA + scale + kẹp, KHÔNG phải PI kinh điển.) IQ-math Q-format (`IMPYL`/`QMPYL`).
- **ePWM**: TBPRD @0x4063; dead-band ePWM7 @0x4650.
- **CAN parser**: CANA(0x48000)+CANB(0x4A000), mailbox 1–15; lệnh **reboot/bootloader** @0x92fb3 (`LB → 0x80002`); xử lý lệnh mailbox 1–5, 10–13.
- **Alarm**: set bit (`OR #0x4000`) → **force trip ePWM** (TZFRC, TZCTL khoá PWM) + debounce 60; bitmask khớp `history_alarm_status.txt`.
- **Soft-start ramp** @0x922E1 xác nhận (float ~9.9e8→131 hoặc Q-format).

## 4. KẾT LUẬN TỔNG THỂ (sau 8 nhánh reverse-engineering)

Toàn bộ hệ thống A9 giờ đã được lập bản đồ đầy đủ ở cả 4 tầng:

| Tầng | Đã chốt |
|---|---|
| **App (A7 Linux)** | `battery_detect` (aiocharger, Qt/DWIN) + 15 module .so; **E52 = 5s**, gate BMS/DBC+relay+brownout (libmodbus.so BtProcess) |
| **M4 bridge** | `CH-D7_CM4.elf` (OpenAMP/RPMsg): ảo hoá CAN-FD + SPI + UART |
| **Giao thức** | Sinexcel (`EF×8…EE EE`, 10001/10004/UDP10000) + CAN J1939 DC/DC + Modbus RTU AC/DC + CAN-FD BMS (GB/T) |
| **Firmware module** | DC/DC = TI F2837xD (EMA+scale+clamp, PWM, CAN mailbox); G4 = V10431 (bo giám sát); AC/DC = chưa có (đang dump vật lý) |

**Còn mở duy nhất:** firmware **AC/DC M114** (đang chờ ảnh + dump vật lý) và firmware **màn hình DWIN** (người dùng đã bỏ qua).

---

*Hết R03. Bằng chứng: `re-dcdc-can\`, `re-aux-out\`, `re_fw_out\` (c28x_listing.txt, dc_le.bin). Giữ nội bộ, không đưa code/SN/DBC ra ngoài.*
