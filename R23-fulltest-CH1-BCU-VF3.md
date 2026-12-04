# R23 — FULL TEST CH1 — BMS BCU_VF3_COMP (28 ID)

> NỘI BỘ Red-Blue. Lập 03/12/2026. Chạy theo yêu cầu "test kết nối + full bài test CH1".
> BMS: **BCU_VF3_COMP** — VinFast P/N **ELE11007107HA-01**, HW **ELE11007098HA-01**, SW **SOW69011026AA-03**, date code **260917**, S/N **260917N02468**, **không cell**.
> An toàn: A2 off, không HV, E-STOP COM5 echo 0x41, chỉ BMS+/KL15.

## KẾT QUẢ: ✅ **28 ID** — ĐỦ BỘ (khác MGreen thiếu 0x218)

### Bảng 28 ID (60 s)
| ID | x | | ID | x | | ID | x |
|---|---|---|---|---|---|---|---|
| 0x125 | 3000 | | 0x214 | 1200 | | 0x375 | 1200 |
| 0x126 | 3000 | | 0x215 | 1200 | | 0x455 | 600 |
| 0x174 | 3000 | | 0x216 | 1200 | | 0x493 | 60 |
| 0x176 | 1200 | | **0x218** | **1200** | | 0x513 | 98 |
| 0x177 | 1200 | | 0x225 | 600 | | 0x5E0 | 1200 |
| 0x205 | 3000 | | 0x245 | 3000 | | 0x5E1 | 600 |
| 0x206 | 3000 | | 0x248 | 600 | | 0x5E2 | 600 |
| 0x209 | 3000 | | 0x249 | 600 | | 0x5E3 | 600 |
| | | | 0x305 | 600 | | 0x5E4 | 600 |
| | | | 0x330 | 600 | | | |
| | | | 0x332 | 600 | | | |

**⇒ 28/28 ID khớp DBC (`bms_28_id.csv`), CÓ 0x218.**

### So sánh 3 BMS đã test
| BMS | P/N | SW | Số ID | 0x218 |
|---|---|---|---|---|
| ELE11007071AA/DJG2307A | ELE11007071AA | — | **28** | ✅ có |
| **BCU_VF3_COMP** | **ELE11007107HA-01** | **SOW69011026AA-03** | **28** | ✅ **có** |
| BCU_MGREEN_COMP | ELE11007097HA-01 | SOW6303004AA-05 | **27** | ❌ **không** |

⇒ **0x218 (BMS_DC_Charge) có trên VF3, KHÔNG có trên MGreen** — khác firmware, không phải lỗi phần mềm.

### Raw frame (BCU_VF3_COMP)
| ID | FrameData |
|---|---|
| 0x215 | `06 19 41 1C 00 00 00 00` |
| 0x5E0 | `19 00 00 00 00 00 00 34` |
| 0x513 | `13 10 00 20 00 00 00 00` |
| 0x125 | `9C F2 00 00 00 00 FF FF` |
| 0x5E4 | `CC EB A2 80 00 00 00 FF` |

## Các mục full test
| # | Hạng mục | Kết quả |
|---|---|---|
| 1 | **Kết nối BMS CH1** (`.5:4001`) | ✅ **28 ID** |
| 2 | Bus phụ `.5:4002` | ✅ 0 ID |
| 3 | E-STOP COM5 | ✅ echo 0x41 (nhả) |
| 4 | Victor A/B | ✅ AFG Victory, params 4.17/9.99/2.5/83/CMOS, output OFF |
| 5 | DO (PCI-1734) | ✅ C1/R1/BMS+/KL15 + đèn/còi; B1-B4 + DO20-31 không dùng |
| 6 | DWST5 COM6 | ⚠ trả lời Modbus slave 1, reg map chưa chốt (reg 0=0) |
| 7 | Tủ A2 | ⛔ off (chưa có nguồn) |

## Kết luận
1. **BCU_VF3_COMP kết nối OK — 28 ID** (đủ bộ như DBC, có 0x218).
2. **Khác biệt duy nhất với MGreen = 0x218** (firmware).
3. Các mục còn lại (E-STOP, Victor, DO) đã OK; DWST5 cần manual; A2 chưa test.
4. **Flash BMS**: vẫn không có file S19, không đọc được (UDS timeout).
