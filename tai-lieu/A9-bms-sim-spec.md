# A9 — ĐẶC TẢ BMS-SIM (mô phỏng BMS VF3 để test E52) — R01

> NỘI BỘ Red-Blue. Lập 01/12/2026. Tổng hợp từ DBC VF3 + reverse-engineering BMS + cơ chế E52 (đã chốt: E52 = 5s, gate BMS/DBC offline).
> Mục tiêu: bơm khung BMS giả lên bus CAN-FD để MP157 coi "có pack" → vượt gate E52 → chứng minh vào bước không cần pack thật.

---

## 1. MỤC TIÊU & NGUYÊN LÝ

- **E52 đã chốt** (libmodbus.so `BtProcess::checkBmsConnect`): `DbcHandler::getStatus(ch)==1` → BMS offline → Start trả lỗi. Sau **5000 ms** không vào bước → `startTimeOut=true` → E52.
- **bms-sim** = phát khung CAN-FD giống pack VF3 thật → MP157 thấy BMS "online" → gate mở.

## 2. BUS & PHẦN CỨNG

| Thứ | Giá trị |
|---|---|
| Chuẩn | **CAN-FD**, 500K arbitration / **2M data**, **non-ISO** |
| Đường | **8 kênh CAN = 4 channel × 2 bus (H+L)**; phải bơm lên **cả H và L** của kênh test |
| Adapter | **2× ZLG CANET** `10.227.234.5` / `.6`, cổng **4001–4004** |
| Đã kiểm chứng | phát `.5:4003` → hiện `0x1004` kênh 2 |

## 3. 28 ID BMS (DBC VF3) — phát gì

**Nhóm nhanh 20 ms:** `0x125, 0x126, 0x174, 0x205, 0x206, 0x209, 0x245`
**Nhóm chậm 50 ms:** `0x176, 0x177, 0x214, 0x215, 0x216, 0x218, 0x375, 0x5E0`
(còn lại 100/200/640/1000 ms: fault/temp/cách điện/DTC — có thể bỏ giai đoạn đầu)

### Tín hiệu then chốt (message | start·len | factor)
| Chức năng | Signal | Msg | start·len | factor |
|---|---|---|---|---|
| Áp pack | `BMS_HVPackVol_MEAS` | 0x176 | 23·16 | 0.1 |
| Dòng pack | `BMS_PackCur_MEAS` | 0x174 | 23·16 | 0.1 (offset −3276.8) |
| SOC | `BMS_SocActual_EST` | 0x215 | 25·10 | 0.1 |
| **HV_Sts** | `BMS_HV_Sts` | 0x215 | 63·8 | 1 (0=Off,1=Prechg,2=HV ON,3=DC Chg) |
| Sys_STS | `BMS_Sys_STS` | 0x215 | 29·4 | 1 |
| Cell V max/min | `BMS_Max/MinCellVol` | 0x205 | 52/36·13 | 0.001 |
| Cell temp max/min | `BMS_Max/MinCellTemp` | 0x245 | 55/31·8 | 1 (offset −40) |
| Relay C1/precharge | `BMS_MainPos/PreChgRelay_STS` | 0x375 | 18/21·3 | 1 (1=open,2=closed) |
| Yêu cầu áp/dòng sạc | `BMS_ChgVoltage/Current_REQ` | 0x216 | 37·14 / 55·16 | 0.1 |

## 4. GIÁ TRỊ "ONLINE HỢP LỆ" (pack LFP ~345 V, DC charge 50% SOC)

- `0x215`: HV_Sts=**3**, HVOnOff=2, Sys_STS=2, ERR_LEV=0, IGN=1, SocActual raw **500**.
- `0x176`: HVPackVol raw **3450** (345.0 V).
- `0x126`: AllowChgCurr raw **1000** (100 A).
- `0x174`: PackCur raw **32768** (0 A).
- `0x216`: ChgVoltage raw 3900, ChgCurrent raw 1000.
- `0x375`: MainPos=2 (closed), PreChg=1 (open), TotalNeg=2 (closed).
- `0x218`: input/req=1, relay=2.
- `0x205/0x245`: cell V raw 3200–3400, temp raw **65** (25 °C).

## 5. ⚠️ CHECKSUM + ROLLING COUNTER (rủi ro chính)

- Mỗi message: **Byte0 = Checksum 8-bit**, **Byte1[7:4] = Rolling Counter (0–14, 15=invalid)**.
- Thuật toán checksum **chưa chốt** (DBC không có). Ứng viên: **CRC8 SAE J1850** (poly 0x1D, init 0xFF, tính trên Byte1–Byte7).
- **Cách chốt**: (1) đọc `gb.bms`/`pt.bms` trên controller, hoặc (2) bắt 1 trace CAN-FD thật rồi khớp Byte0 với 7 byte còn lại.

## 6. TRÌNH TỰ BƠM (để vượt E52)

1. Đóng **BMS+ + KL15** (relay/Drycontact 0x050B) → đánh thức BMS giả.
2. Phát 28 ID CAN-FD lên **cả 2 bus H+L**, CAN-FD 500K/2M, gap < 5s.
3. Cấp **áp đầu cực ~55V** (đồ gá/nguồn lập trình) — khớp `DBLstepStartVoltage`.
4. Map DBC `0x0105/0x0106` + Start `0x0401→0x0211→0x0202→0x0301`.
5. **Tiêu chí ĐẠT**: `0x1004` thoát −1 + kênh vào bước + **không bit 51**.

## 7. VIỆC CÒN MỞ

1. Thuật toán checksum (mục 5).
2. Nội dung `gb.bms`/`pt.bms` (bảng ID↔signal của charger).
3. Xác nhận VF3 dùng chuẩn **BmsPt** (charger addr 0xE5, CFM 0x1034F4E5) — khớp DBC `BMS_PT`.

---

*Tài liệu này là đặc tả nội bộ, không chép DBC vào sản phẩm. DBC VF3 gốc: `D:\test\01-VF3_Power_CAN_Matrix_v4.1.1.1.dbc`.*
