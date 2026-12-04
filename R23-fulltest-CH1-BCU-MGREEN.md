# R23 — Kết quả FULL TEST CH1 với BMS mới (BCU_MGREEN_COMP)

> NỘI BỘ Red-Blue. Lập 03/12/2026. Chạy theo yêu cầu "test kết nối + full bài test CH1".
> BMS: **BCU_MGREEN_COMP** — VinFast P/N **ELE11007097HA-01**, HW **ELE11007098HA-01**, SW **SOW6303004AA-05**, date code 261119, **không cell**.
> An toàn: A2 off, không HV, E-STOP COM5 echo 0x41 (nhả), chỉ BMS+/KL15.

## Tổng hợp kết quả

| # | Hạng mục | Kết quả | Ghi chú |
|---|---|---|---|
| 1 | **Kết nối BMS CH1** (`.5:4001`) | ✅ **27 ID** | **THIẾU 0x218** so với BMS cũ (28 ID) |
| 2 | Bus phụ `.5:4002` | ✅ **0 ID** | đúng |
| 3 | **E-STOP COM5** | ✅ echo `0x41` (nhả, an toàn) | cần test nhấn/nhả |
| 4 | **Victor A/B** | ✅ AFG Victory, params 4.17Hz/9.99V/2.5V/83%/CMOS, output OFF | khớp scheme |
| 5 | **DO (PCI-1734)** | ✅ C1/R1/BMS+/KL15 (DO0-3…) + đèn đỏ/vàng/xanh/còi (DO4-7) | B1-B4 (DO12-15) + DO20-31 **không dùng** |
| 6 | **DWST5 (COM6)** | ⚠ trả lời Modbus slave 1 nhưng **reg 0x0000/1 = 0** | func4: 0x00=3,0x01=175,0x02=197 — **bản đồ thanh ghi CHƯA CHỐT** |
| 7 | **tủ A2** | ⛔ **off** (anh Hoài: chưa có nguồn) | không test |
| 8 | BMS khác model | ⚠ **27 ID thay vì 28** | xem dưới |

## Chi tiết 1 — BMS mới 27 ID (so BMS cũ 28 ID)

**BMS cũ (ELE11007071AA/DJG2307A)**: 28 ID có **0x218**.
**BMS mới (BCU_MGREEN_COMP, SW SOW6303004AA-05)**: **27 ID, KHÔNG có 0x218**.

Bộ ID mới (đếm 60 s):
| ID | x | | ID | x | | ID | x |
|---|---|---|---|---|---|---|---|
| 0x125 | 3000 | | 0x214 | 1200 | | 0x455 | 600 |
| 0x126 | 3000 | | 0x215 | 1200 | | 0x493 | 60 |
| 0x174 | 3000 | | 0x216 | 1200 | | 0x513 | 98 |
| 0x176 | 1200 | | 0x225 | 600 | | 0x5E0 | 1200 |
| 0x177 | 1200 | | 0x245 | 3000 | | 0x5E1 | 600 |
| 0x205 | 3000 | | 0x248 | 600 | | 0x5E2 | 600 |
| 0x206 | 3000 | | 0x249 | 600 | | 0x5E3 | 600 |
| 0x209 | 3000 | | 0x305 | 600 | | 0x5E4 | 600 |
| | | | 0x330 | 600 | | | |
| | | | 0x332 | 600 | | | |
| | | | 0x375 | 1200 | | | |

**⇒ Khác biệt**: BMS mới **không phát 0x218 (BMS_DC_Charge_0x218)** — có thể firmware mới bỏ/không dùng message này. Các ID còn lại giống bộ cũ.

## Raw frame (BMS mới)
| ID | FrameData | Ghi chú |
|---|---|---|
| 0x215 | `5E 19 40 1F FF 04 00 00` | BMS_Sts |
| 0x5E0 | `19 00 00 00 00 00 00 38` | CellVoltage |
| 0x513 | `13 10 00 20 00 00 00 00` | BMS_NM |
| 0x125 | `03 F2 FF FF 80 00 80 00` | BMS_Discharge |
| 0x5E4 | `CC EB A2 80 00 00 00 FF` | BMS_QMMgr |

## Kết luận
1. **Kết nối BMS OK** — 27 ID, khác 28 ID do thiếu 0x218.
2. **E-STOP OK** (echo nhả) — cần test nhấn.
3. **Victor OK** — params khớp scheme.
4. **DO OK** — đã confirm đầy đủ.
5. **DWST5** — bản đồ thanh ghi **CHƯA CHỐT** (reg 0 = 0).
6. **A2** — off, chưa test.

## Cần anh Hoài
| # | Việc | Ghi chú |
|---|---|---|
| 1 | Xác nhận **0x218 không có** trên BMS mới là đúng (firmware bỏ) | hay do kênh/cấu hình |
| 2 | Test **nhấn E-STOP** (echo phải đổi) | — |
| 3 | **DWST5**: gửi manual/register map | để đọc đúng nhiệt-ẩm |
| 4 | **A2**: khi có nguồn → test MỤC 7 | — |
