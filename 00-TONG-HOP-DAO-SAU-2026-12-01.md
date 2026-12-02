# A9 — MỤC LỤC TỔNG KẾT QUẢ ĐÀO SÂU (2026-12-01)

> NỘI BỘ Red-Blue. Bản đồ toàn bộ sản phẩm của đợt khảo sát + đào sâu trạm sạc/xả VinFast "A9" (clone OP1/Sinexcel+Haosen).
> SSH root vào bo điều khiển (192.168.1.20) đã đạt → đọc toàn bộ rootfs + reverse-engineering 4 tầng.

---

## 1. KẾT QUẢ THEN CHỐT (tóm tắt 1 trang)

| # | Câu hỏi | Đáp án đã chốt |
|---|---|---|
| 1 | App điều khiển là gì? | **`battery_detect`** (C++ `aiocharger`, ELF ARM A7, KHÔNG strip) + 15 module `.so` + firmware M4 `CH-D7_CM4.elf`. `periper_manager` là mã cũ chết. |
| 2 | **E52 (工步启动超时) là gì?** | **Timeout 5000 ms** + gate `checkBmsConnect()` (BMS/DBC offline) + relay + brownout — trong `libmodbus.so BtProcess`. Tên "E52"/"168"/"bit 51" nằm ở màn DWIN. |
| 3 | Giao thức Sinexcel? | Khung `EF×8\|LEN\|VER\|SN\|NUM\|IDX\|CMD\|payload\|EE EE` (không checksum). TCP 10001/10004 + UDP 10000. `dcalarm` int64 @ offset 100 realtime 0x1001. |
| 4 | DC/DC M1402F1271? | CAN J1939 (149 tham số SETTING `0x08608011`, alarm 48-bit `0x1020FF80`, heartbeat `0x0850FF11`). DSP = **TI F2837xD**. |
| 5 | AC/DC M114? | RS-485/Modbus RTU (FC 0x01-0x10). Firmware **chưa có** (đang chuẩn bị dump JTAG). |
| 6 | CAN module G4? | Firmware **V10431** (stm32.bin), cầu FDCAN→SPI. |
| 7 | BMS VF3? | **28 ID CAN-FD** (DBC `01-VF3_Power_CAN_Matrix`), Byte0=checksum + Byte1=RC. Charger handshake = GB/T-PT (BmsPt: CFM 0x1034F4E5). |
| 8 | Relay? | PCI-1734 DO: CH1 DO0-3 = C1/R1/BMS+/KL15... + 0x050B DrycontactCmd. |

---

## 2. BỘ BÁO CÁO (thư mục `tai-lieu\`)

| File | Nội dung |
|---|---|
| `00-BAO-CAO-TONG-HOP-A9.md` | Báo cáo khảo sát gốc (master, lập 30/11) |
| `A9-controller-deep-dive-R01.md` | Kiến trúc phần mềm + filesystem + binary |
| `A9-controller-deep-dive-R02.md` | **E52 chốt** + giao thức Sinexcel + firmware |
| `A9-controller-deep-dive-R03.md` | CAN DC/DC + module phụ + disasm C28x |
| `A9-controller-deep-dive-R04.md` | BMS GB/T-PT + relay + 149 tham số |
| `A9-controller-deep-dive-R05.md` | DBC VF3 + lịch sử vận hành + checksum |
| `A9-bms-sim-spec.md` | Đặc tả bộ mô phỏng BMS (test E52) |
| `A9-firmware-module-inventory.md` | Kiểm kê firmware/software từng module |
| `A9-ACDC-DUMP-R01.md` | Phiếu dump firmware AC/DC qua JTAG |
| `A9-UART-SSH-C-R01.md` | Phiếu mở SSH qua UART (đã thực hiện) |

## 3. BỘ CÔNG CỤ & DỮ LIỆU

| Thư mục | Nội dung |
|---|---|
| `controller-full\` | **Toàn bộ chương trình controller** (536 file, 83MB): `opt\BatteryDetect\` + `lib\*.so` + firmware |
| `controller-dump\` + `_analysis\` | Binary chính + strings/symbol đã trích |
| `bms-sim\` | **Script mô phỏng BMS** (xem §4) |
| `dump-acdc\` | **Script + config dump AC/DC** (xem §5) |
| `ssh-key\` | Private key SSH vào controller (nội bộ) |
| `re-*\` / `_dbcanalysis\` | Bằng chứng trung gian 15 nhánh reverse-engineering |

## 4. BMS-SIM (thư mục `bms-sim\`)

| File | Dùng để |
|---|---|
| `bms_sim.py` | Encoder 15 frame BMS VF3 (Motorola BE + CRC8 + rolling counter) |
| `send_canet.py` | **Gửi frame qua ZLG CANET TCP** (`--ip 10.227.234.5 --port 4001`) |
| `bms_load.txt` | `id,cycle_ms,hex` — nạp vào tool CAN |
| `bms_28_id.csv` / `bms_signals.json` | Bảng 28 ID + tín hiệu (từ DBC) |
| `bms_signal_values.txt` | Giá trị tín hiệu đã scale (human-readable) |

**Chạy test E52:** đóng BMS+/KL15 → `send_canet.py` phát 28 ID lên bus H+L → cấp áp ~55V → map DBC (0x0105/0106) → Start (0x0301) → kiểm `0x1004` hết −1.

## 5. DUMP AC/DC (thư mục `dump-acdc\`)

| File | Dùng để |
|---|---|
| `README-HUONG-DAN.md` | Hướng dẫn tải/cài UniFlash + dump |
| `F28379D_XDS100v2.ccxml` / `F28379D_XDS110.ccxml` | Target config cho UniFlash |
| `dump-flash.ps1` | Script dump flash (mode `memory`) |

**Thiết bị:** XDS100V2 (~200k, Shopee/Lazada) + UniFlash (đã cài `C:\ti\uniflash_9.7.2`).

## 6. CÔNG CỤ TRÊN PC

| Công cụ | Đường dẫn |
|---|---|
| Ghidra 12.2 | `D:\Tools\ghidra\ghidra_12.2_PUBLIC` |
| Arm GNU toolchain | `D:\Tools\arm-gnu\arm-none-eabi\bin\` (objdump/nm/readelf) |
| UniFlash 9.7.2 | `C:\ti\uniflash_9.7.2\dslite.bat` (user cài) |
| 7z | `C:\Advantech\XNavi Manager\tools\7z.exe` |

## 7. VIỆC ĐANG CHỜ PHẦN CỨNG

1. **Dump AC/DC M114**: nhãn IC DSP + XDS100V2 + JTAG.
2. **Controller online lại**: đọc `gb.bms`/`pt.bms` (chốt checksum BMS) + `Instructions.ins` (chốt DrycontactID).
3. **Trace CAN-FD thật**: khớp checksum + vị trí rolling counter.

---

*Giữ nội bộ Red-Blue — không đưa code/binary/SN/DBC ra ngoài.*
