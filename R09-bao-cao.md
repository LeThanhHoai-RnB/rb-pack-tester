# R09 — Bắt khung CAN thật + đặc tả byte-exact (KHÔNG cần chạy Haosen)

> NỘI BỘ Red-Blue. Lập 03/12/2026. Nguồn: **`D:\SystemPlatform\CanDebug\Debug_*.log`** (log CAN của chính Haosen, các phiên chạy thật) + `D:\test\*.dbc` + `D:\test\111_..._.asc`.
> Đây là khung THẬT do Haosen phát, không phải suy luận. Không cần mở Haosen (tránh rủi ro phần cứng).

## 1. Đã tìm được gì
- `D:\SystemPlatform\CanDebug\` có **hàng trăm file `Debug_<guid>.log` ~44 MB** — mỗi file 1 phiên test thật.
- Format mỗi dòng: `[HH:MM:SS:mmm]: Id: 0x<ID>, <DLC>, <b0>, <b1>, …, <b7>`.
- Parse file `Debug_450be98d-…log` (2,2 MB, 33.382 khung) → **16 ID, mỗi ID payload CỐ ĐỊNH** (chỉ Byte0=CRC + Byte1[3:0]=RC thay đổi). File thứ 2 (`Debug_0a7a5eb7…`) cho **đúng 16 ID đó** ⇒ bộ khung ổn định giữa các lần chạy.

## 2. Bộ khung "rest-bus" (Haosen phát = giả VCU/XGW) — BYTE-EXACT

| ID | DBC (19_BA / VF3_Power) | Chu kỳ | Byte1 hi-nibble | Byte2..7 (cố định) | CRC-ok |
|---|---|---|---|---|---|
| 0x085 | ACM_CRASH_INFO (XGW) | 20 ms | 0 | `00 00 00 00 00 00` | ✅ |
| 0x10A | BCM_VOLTAGE (XGW) | 100 ms | 0 | `8C A0 00 00 00 00` | ✅ |
| 0x112 | BCM_CLAMP_STAT (XGW) | 100 ms | 0 | `00 00 02 00 00 00` | ✅ |
| 0x165 | VCU_ChargingConnection | 20 ms | 2 | `00 00 00 00 00 00` | ✅ |
| 0x199 | VCU_Sts1 (HvReq) | 50 ms | 0 | `00 00 00 00 00 00` / `04 00 …` khi On | ✅ |
| 0x1A9 | VCU_HMI | 20 ms | — | `FF 0C 1E FC 58 31` (khung cố định) | ❌ (không CRC) |
| 0x20C | IC_ODO (XGW) | 100 ms | 0 | `00 01 02 C0 00 00` | ✅ |
| 0x217 | VCU_BMS_Information (cách điện) | 50 ms | 4 (On) / 0 (Off) | `00 00 00 00 00 00` | ✅ |
| 0x219 | VCU_PTControl | 20 ms | 0 | `00 00 00 00 40 00` | ✅ |
| 0x220 | VCU_BMS_PumpValve_REQ | 100 ms | 0 | `00 00 00 00 00 00` | ✅ |
| 0x2A1 | VCU_STS | 100 ms | 0 | `00 05 A2 60 00 00` | ✅ |
| 0x2AA | VCU_DC_ChgCtrl | 100 ms | 0 | `83 00 00 00 00 00` | ✅ |
| 0x2F5 | VCU_Chgcontrol | 100 ms | 0 | `07 FE 00 1F 00 1F` | ✅ |
| 0x342 | GW_ABS_WheelSpdR (XGW) | 10 ms | 0 | `00 00 0C 1E 00 00` | ✅ |
| 0x3E0 | VCU_HMI_charging | 100 ms | 0 | `00 00 64 00 00 00` | ✅ |
| 0x43F | GW_MHU_Time (XGW) | 1000 ms | — | `00 01 01 00 00 00 00 00` (cố định) | ❌ (không CRC) |

**Khung = `[Byte0=CRC8][Byte1=(status<<4)|RC][Byte2..7 cố định]`.**

## 3. CHỐT CHECKSUM (FACT — 33.382 khung thật)
- **Byte0 = CRC-8/SAE-J1850 (poly 0x1D, init 0xFF, xorout 0xFF) trên Byte1..7** — **khớp 100% trên 14/16 ID** (0x1A9, 0x43F là khung cố định **không** CRC).
- **RC = Byte1[3:0]**, chạy 0..15 **riêng từng ID** (0x085: 0,1,2…; 0x342: 0,1,2…; mỗi ID 1 bộ đếm).
- Xác nhận chéo với `.asc` (khung BMS RX) trước đó — cùng thuật toán.

## 4. Bit điều khiển (FACT)
- **0x199 (VCU_Sts1) — HvReq**: Byte2 bit2 (`0x04`=On, `0x00`=Off); 2 mode × 16 RC.
- **0x217 (VCU_BMS_Information) — cách điện**: Byte1 hi-nibble **4**=On, **0**=Off.
- ⇒ khớp scheme VF3: `Control_0x00000199_On/Off`, `Control_0x00000217_On/Off`.

## 5. Định dạng CANET (FACT một phần)
- MongoDB `Device`: **4E_U ChanN_1/2, ZCAN_DEVICE=17** ⇒ `dll_cfg.ini` type 17 = **CANET_TCP (classic CAN)**.
- Khung classic CANET (ZLG): **`[info(1)][ID BE×4][data×8]` = 13 byte**; info = bit7 FF(ext)/bit6 RTR/bit3-0 DLC.
- `.asc`/`CanDebug` đều `d 8` (8 byte classic) ⇒ **13 byte đúng**.
- ⚠ Chưa có **byte TCP thật** (log = khung logic ID+data, không phải byte TCP). Muốn byte TCP: Wireshark trên 4001–4004 khi có CANET — cần cắm CANET (hiện máy không có).

## 6. RB hiện tại — so với khung thật
| Mục | RB | Kết luận |
|---|---|---|
| CRC8 J1850 xorout | `Crc8.J1850Xor` (poly 0x1D, init 0xFF, xor) | ✅ ĐÚNG |
| RC vị trí | `Byte1 = (Byte1 & 0xF0) \| Rolling` | ✅ đúng vị trí |
| **RC bộ đếm** | **1 biến `Rolling` chung**, `AdvanceRolling()` mỗi `Encode` | ❌ **SAI — phải RC RIÊNG từng ID** (log: mỗi ID có sequence 0..15 riêng) |
| Khung phát | `RegisterAllCyclic` = mọi message cyclic của DBC nạp | ⚠ nếu nạp `VF3_Power` → chỉ ra 28 khung BMS; **rest-bus VCU (0x199/0x217/0x165/…) nằm ở `19_BA`** ⇒ phải nạp đúng DBC (hoặc cả 2) |
| 0x199 HvReq | qua `HvReqSignals` trong profile | cần đặt đúng Byte2 bit2 |
| 0x217 cách điện | chưa phát | cần thêm frame 0x217 Byte1 hi-nibble 4 |

## 7. Còn thiếu (để đóng R09)
1. **Byte TCP thật của CANET** (13 byte) — cần cắm CANET-4E-U + Wireshark 4001-4004. Hiện log chỉ có khung logic.
2. **Xác nhận 0x1A9/0x43F không CRC** — đúng là khung hằng (byte0 là data, không phải checksum).
3. (tuỳ) bắt 1 phiên có gói 0x0202/0x0118 thật để đối chiếu encoder — log CanDebug chỉ có CAN, không có TCP 10001.

## 8. Đề nghị cho RB (từ dữ liệu thật)
- Sửa `BmsSim`: RC **theo từng message** (`Dictionary<uint,byte>`), không dùng 1 `Rolling` chung.
- Rest-bus: phát đúng **16 ID §2** (từ `19_BA` DBC), không chỉ 28 khung BMS (`VF3_Power`).
- 0x199 On → Byte2=0x04; 0x217 On → Byte1 hi-nibble=4.
