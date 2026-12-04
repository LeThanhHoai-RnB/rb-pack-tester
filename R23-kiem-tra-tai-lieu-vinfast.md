# R23 — Kiểm tra tài liệu VinFast / email về BMS BCU_MGREEN_COMP

> NỘI BỘ Red-Blue. Lập 03/12/2026. Mục đích: đối chiếu thông tin VinFast (email) đã có thông tin kết nối BMS này chưa.

## Kết quả tìm (03/12/2026)

### 1. Không thấy email/tài liệu VinFast CU THỂ cho BMS này
Đã quét: `C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP`, `C:\Users\h\Desktop`, `C:\Users\h\Downloads`, `C:\Users\h\Documents` (sâu 2 cấp) cho các từ khoá:
- `BCU_MGREEN`, `ELE11007097`, `SOW6303004`, `261119D01565`, `0003088`, `BMS_Master`, `BMS_Master_Controller`.
- **Kết quả**: chỉ thấy trong chính báo cáo R23 (do tôi tạo) và trùng ngẫu nhiên trong disasm firmware. **KHÔNG có email/tài liệu VinFast** cho BMS BCU_MGREEN_COMP.

### 2. Các file "VinFast" tìm thấy — KHÁC dự án
| File | Nội dung | Liên quan BMS? |
|---|---|---|
| `C:\Users\h\Documents\deepseek-harness\default-workspace\EMAIL-DRAFT.txt` | Email bàn giao **PLC 立库堆垛机输送线二期** (Stacker/PLC Phase II) | ❌ KHÁC |
| `...\Handover_MANIFEST.json` | Manifest bàn giao **Stacker** (crane, phaseII-electrical, topology) | ❌ KHÁC |
| `...\Stacker_Site_Gaps_Rev01.json`, `Stacker_IO_Register_Rev01.json` | Tài liệu **Stacker** | ❌ KHÁC |
| `C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\bms-sim\bms_28_id.csv` | **Bản đồ tín hiệu 28 ID BMS** (từ DBC) | ✅ CÓ (tín hiệu) |
| `...\bms-sim\bms_signals.json` (76 KB) | Bản đồ tín hiệu đầy đủ 28 ID | ✅ CÓ (tín hiệu) |

### 3. Bản đồ tín hiệu BMS có sẵn (`bms_28_id.csv`)
Có đủ **28 ID** + tín hiệu + startbit/len/factor/unit, ví dụ:
- **0x215 BMS_Sts**: `BMS_Sys_STS` (bit29,4), `BMS_HVOnOff_STS` (bit19,2), `BMS_HVIL_STS` (bit17,2), `BMS_IGN_Sts` (bit14,1), `BMS_HWCrash_Sts` (bit15,1), `BMS_SocActual_EST` (bit25,10,×0.1), `BMS_ERR_LEV` (bit23,4), `BMS_SOH` (bit47,8,×0.5), `BMS_HV_Sts` (bit63,8), `BMS_ISU_Status`, `BMS_SOE`.
- **0x218 BMS_DC_Charge**: `BMS_DC_Charge_input` (bit16,1), `BMS_DC_Charge_Req` (bit20,1), `BMS_DC_ChargeRelay_Sts` (bit23,3).
- **0x5E0 Test1_BMS_CellVoltage**: `BMS_Voltage_FrameNumber`, `BMS_Voltage_Value1-3`, `softwore_version` (bit63,8).

## ⇒ Kết luận
1. **KHÔNG có email VinFast riêng cho BMS BCU_MGREEN_COMP** (ELE11007097HA-01) trong máy này — nếu có, cần anh Hoài gửi lại (file/ảnh/email).
2. **Thông tin tín hiệu BMS** đã có trong `bms-sim\bms_28_id.csv` + `bms_signals.json` (28 ID, từ DBC) — đủ để giải mã/đối chiếu.
3. **Phát hiện lệch**: DBC/`bms_28_id.csv` có **0x218 (BMS_DC_Charge)**, nhưng **BMS MGreen thực tế KHÔNG phát 0x218** (27 ID). Cần VinFast xác nhận: firmware MGreen bỏ 0x218 hay do cấu hình pack.
4. Các file VinFast khác (EMAIL-DRAFT, Stacker_*) là **dự án Stacker/PLC**, không liên quan BMS.
