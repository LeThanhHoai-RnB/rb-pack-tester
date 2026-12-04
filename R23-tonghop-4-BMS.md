# R23 — FULL TEST BMS — TỔNG HỢP 4 UNIT ĐÃ TEST (CH1)

> NỘI BỘ Red-Blue. Lập 03/12/2026. Mỗi lần: E-STOP COM5 echo 0x41, A2 off, không cell, BMS+/KL15 via DO2/DO3, nghe `.5:4001` + `.5:4002` 60 s.

## BẢNG TỔNG HỢP 4 BMS
| # | Tên / nhãn | VF P/N | Supplier | SW | HW | Số ID | 0x218 | 0x5E0 byte7 (version) |
|---|---|---|---|---|---|---|---|---|
| 1 | BMS_MASTER_CONTROLLER | **ELE11007071AA** | 0003088 | — | DJG2307A | **28** | ✅ | 0x16 (22) |
| 2 | BCU_MGREEN_COMP | **ELE11007097HA-01** | 0003088 | SOW6303004AA-05 | ELE11007098HA-01 | **27** | ❌ | 0x38 (56) |
| 3 | BCU_VF3_COMP | **ELE11007107HA-01** | 0003088 | SOW69011026AA-03 | ELE11007098HA-01 | **28** | ✅ | 0x34 (52) |
| 4 | BMS_MASTER_CONTROLLER (CKD) | **ELE11007071AA** | 2100086 | F01.22 (Gotion) | SCUx03BP0501 | **28** | ✅ | 0x16 (22) |

## Kết quả từng unit

### Unit 1 — ELE11007071AA (DJG2307A, supplier 0003088)
- **28 ID** (có 0x218).
- Raw 0x215: `02 1C 41 18 AA C8 22 00`; 0x5E0: `1B 0C 80 0C 80 0C 80 16` (ver 0x16=22); 0x513: `13 00 00 00 00 00 00 00`.

### Unit 2 — BCU_MGREEN_COMP (ELE11007097HA-01)
- **27 ID — THIẾU 0x218** (BMS_DC_Charge).
- Raw 0x215: `5E 19 40 1F FF 04 00 00`; 0x5E0: `19 00 00 00 00 00 00 38` (ver 0x38=56); 0x513: `13 10 00 20 00 00 00 00`.

### Unit 3 — BCU_VF3_COMP (ELE11007107HA-01, SW SOW69011026AA-03)
- **28 ID** (có 0x218).
- Raw 0x215: `06 19 41 1C 00 00 00 00`; 0x5E0: `19 00 00 00 00 00 00 34` (ver 0x34=52); 0x513: `13 10 00 20 00 00 00 00`.

### Unit 4 — ELE11007071AA CKD (supplier 2100086, Gotion SW F01.22, date 2026/10/10)
- **28 ID** (có 0x218).
- Raw 0x215: `DC 5C 41 18 AA C8 22 00`; 0x5E0: `1B 0C 80 0C 80 0C 80 16` (ver 0x16=22); 0x513: `13 00 00 00 00 00 00 00`.
- Ghi chú "CKD" (Complete Knock Down) — vẫn hoạt động đủ bộ.

## Kết luận
1. **3/4 unit = 28 ID** (đủ bộ, có 0x218); **MGreen = 27 ID** (thiếu 0x218).
2. **0x5E0 byte7 (softwore_version)** phân biệt:
   - `0x16 (22)` = ELE11007071AA (DJG2307A/Gotion F01.22).
   - `0x34 (52)` = BCU_VF3_COMP (SOW69011026AA-03).
   - `0x38 (56)` = BCU_MGREEN_COMP (SOW6303004AA-05) — thiếu 0x218.
3. **Kết nối BMS: 100% OK** trên cả 4 unit (28 hoặc 27 ID).
4. E-STOP, Victor, DO: đã OK (từ các lần trước).
5. DWST5: reg map chưa chốt. A2: off.

## Ghi chú cho VinFast
- **MGreen (ELE11007097HA-01)** không phát 0x218 — khác firmware, cần VinFast xác nhận có chủ đích không.
- **0x5E0 byte7** là version phần mềm BMS (22/52/56) — dùng để phân loại BMS.
