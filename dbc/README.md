# DBC pack mẫu — rb_pack.dbc (CLEAN-ROOM, Red-Blue)

> Định nghĩa BMS pattern đầy đủ cho máy test. **Clean‑room — DBC của R&B tự định nghĩa**, không chép của VinFast/bên khác. Thay bằng DBC thật của pack anh khi làm sản phẩm.

## File
- **`rb_pack.dbc`** — chuẩn **Vector DBC** (import CANalyzer/PCAN/Kvaser/BusMaster; chia sẻ với NCC BMS; sinh code). 6 message, ~34 signal.
- **`../firmware-bridge/src/dbc_pack_sample.c`** — bảng C KHỚP `.dbc` cho engine giải mã (`dbc_decode`).
- **`../firmware-bridge/inc/pack_sig.h`** — chỉ số signal phẳng (controller dùng để diễn giải).
- Test: `../firmware-bridge/test/test_dbc_pack.c` + **cross‑check dotnet 13/13 PASS** (gồm bitfield).

## Danh mục message (ID 29‑bit ext)
| ID | Tên | Nội dung chính |
|---|---|---|
| 0x100 | BMS_PackState | PackVoltage, PackCurrent(±, dương=sạc), SOC, SOH |
| 0x101 | **BMS_Limits** | **CCL/DCL** (giới hạn dòng sạc/xả), Vmax sạc, Vmin xả |
| 0x102 | BMS_Cells | Max/Min cell V (+ index), CellCount |
| 0x103 | BMS_Temps | Max/Min/Avg temp (+ index), số cảm biến |
| 0x104 | **BMS_Status** | HV_Status, contactor ±, precharge, balancing, Charge/DischargeAllowed, FaultFlags, **IsolationResistance**, **Heartbeat**, LifeCounter |
| 0x105 | BMS_Energy | Remaining/Full Ah, Remaining kWh, CycleCount |

## Quy ước mã hoá (khớp engine)
- Little‑endian (Intel) trừ khi ghi khác; `@1+`=LE unsigned, `@1-`=LE signed, `@0+`=big‑endian.
- phys = raw × factor + offset; kiểm khoảng [min|max] → cờ `VALID`.
- Bitfield (HV_Status 2‑bit, các cờ 1‑bit) trích theo vị trí bit — đã test.

## Dùng bảng đầy đủ (thay bảng tối thiểu)
Hiện firmware build với `dbc_table_example.c` (tối thiểu, để demo nhanh). Để dùng pack đầy đủ:
1. **Firmware cầu:** build `dbc_pack_sample.c` **thay** `dbc_table_example.c`.
2. **Controller:** cập nhật `bms_model.h` SIG_* và `spi_bridge.c` theo `pack_sig.h` (ví dụ `PS_PACK_V→pack_v`, `PS_HEARTBEAT→heartbeat`, `PS_HV_STATUS→hv_status`, và có thể dùng **PS_CCL/PS_DCL** để step engine kẹp dòng theo giới hạn BMS, **PS_ISO_KOHM** đưa vào safety supervisor).
3. **BMS sim:** `tools/bms_sim.py` đang khớp bảng tối thiểu — mở rộng để phát đủ 0x100–0x105 theo `rb_pack.dbc` khi test bảng đầy đủ.
4. **Sinh lại bảng C từ .dbc:** có thể viết script (cantools/python) đọc `.dbc` → sinh `dbc_signal_t[]` tự động (khuyến nghị khi DBC lớn/hay đổi).

## Gợi ý tích hợp nâng cao
- **CCL/DCL → step engine:** kẹp `i_set` theo `min(i_set, CCL)` khi sạc / `DCL` khi xả (an toàn + đúng chuẩn BMS).
- **IsolationResistance → safety supervisor:** thay chân IMD GPIO bằng giá trị kΩ thật từ BMS (nếu BMS báo).
- **ChargeAllowed/DischargeAllowed → cổng vào bước:** thêm điều kiện `bms_ready_for_step` (BMS cho phép mới vào bước).
