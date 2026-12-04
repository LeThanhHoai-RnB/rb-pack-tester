# R23 — Đối chiếu gói VinFast (`Vinfast方案和指令`) với cấu hình BMS thực tế

> NỘI BỘ Red-Blue. Lập 03/12/2026. Trả lời: "thông tin VinFast gửi đã có thông tin kết nối đến BMS này chưa?".

## Đã tìm thấy gói VinFast
`C:\Users\h\Desktop\Vinfast方案和指令\` (VinFast solutions & instructions):
| File | Nội dung |
|---|---|
| `1232.dev` (7,5 KB JSON) | **Danh sách thiết bị** (5 thiết bị) |
| `2025-10-25 165057335_Instructions.ins` (233 KB JSON) | **Danh sách instruction** (70 mục) |
| `CAN-bus-ZCANPRO_Setup.rar` | Tool ZCANPRO (cấu hình/đọc CANET) |
| `HuayunIOT Ethernet Setup Tool V1.0.7.rar` | Tool cấu hình CANET (Huayun) |
| `Xnavi_DAQ20221030.exe` | DAQNavi (PCI-1734) |
| `aspnetcore-3.1/6.0`, `dotnet-hosting-3.1`, `windowsdesktop-6.0`, MongoDB installer | Runtime + DB |

## 1. `1232.dev` — 5 thiết bị (FACT)
| DevName | Class/Type | IP:Port | COM | 
|---|---|---|---|
| DWST5 | 0/0 | 127.0.0.1:3000 | COM6@9600 |
| PCI1734 | 3/3 | — | — |
| VICTOR 2015H-A | 1/1 | 10.227.234.3:8010 | COM7@115200 |
| VICTOR 2015H-B | 1/1 | 10.227.234.4:8010 | — |
| ESTOP | 0/0 | — | COM5@9600 |

**⇒ KHÔNG có CANET (4E_U), KHÔNG có BMS, KHÔNG có Charge ChanN** trong gói VinFast.

## 2. `Instructions.ins` — 70 instruction (FACT)
Chỉ có: `IDO0..IDO27` (DO), `BMS+ Close/Open`, `C1 Close/Open`, `Check ESTOP`… **KHÔNG có** instruction **CAN** (Append_*, Control_0x199/0x217), **KHÔNG có Victor (SOURce)**, **KHÔNG có SOC cutoff**.

## 3. Cấu hình BMS/CAN thực tế ở đâu?
| Thông tin | Nguồn |
|---|---|
| CANET 4E_U ×2, IP .5/.6, cổng 4001-4004, `ZCAN_DEVICE=17` | **MongoDB TestDB `Device`** (17 thiết bị — gồm `4E_U ChanN_1/2` + `Charge ChanN`) |
| Instruction CAN (Append_0x199/0x217/AppendCycleMessage_VF3…) + Victor + SystemMethod | **MongoDB TestDB `Instruction`** (112 bản ghi) |
| Bản đồ tín hiệu 28 ID BMS | `A9-KHAO-SAT-TONG-HOP\bms-sim\bms_28_id.csv` + `bms_signals.json` |
| Firmware BMS (S19) | **KHÔNG có** trong gói VinFast (chỉ installer) |

## ⇒ KẾT LUẬN
1. **Gói VinFast (`1232.dev` + `Instructions.ins`) CHỈ có cấu hình CƠ BẢN** (5 thiết bị: DWST5, PCI1734, Victor A/B, ESTOP + 70 instruction DO/basic). **KHÔNG có thông tin kết nối BMS/CANET**.
2. **Cấu hình BMS/CAN (4E_U, CAN frames, SOC cutoff) nằm trong MongoDB TestDB** (17 Device + 112 Instruction) — được bổ sung sau, không có trong gói VinFast.
3. **Firmware BMS (S19) không có** trong gói — chỉ có installer runtime/tool.
4. Muốn có **firmware BMS** → cần VinFast cung cấp file S19 (SW **SOW6303004AA-05** cho BMS MGreen), hoặc đọc trực tiếp từ board (UDS 0x23/JTAG — chưa làm được).

## Cần anh Hoài
- Gửi **file S19 firmware BMS MGreen (SOW6303004AA-05)** nếu VinFast có.
- Hoặc xác nhận: gói `Vinfast方案和指令` là bản cài đặt cơ bản (đúng như phân tích trên).
