# Bổ sung R20 — full chuỗi BMSADVANCEDSET + ngưỡng cắt SOC VF3

> NỘI BỘ Red-Blue — không commit. Lập 03/12/2026 bởi Claude Code.
> Nguồn: đọc trực tiếp `D:\test\test.flow` bằng SQLite (bỏ 16 byte header). FACT, không đoán.
> Lý do note: R20 §0/§31 trích tắt BMSADVANCEDSET thành `"或|DBC_C1-BMS_SocActual_EST_1|1"` — bản tắt BỎ MẤT phần ngưỡng cắt SOC. Dùng chuỗi đầy đủ dưới đây.

## Chuỗi BMSADVANCEDSET đầy đủ (bảng STEP, cột `BMSADVANCEDSET`)

| STEPNUM | STEPNAME | STEPPARAM1 | BMSADVANCEDSET (full) |
|---|---|---|---|
| 1 | 1 (Standby) | ' ' | '' (rỗng) |
| 2 | 17 (CC sạc) | 52 | `或\|DBC_C1-BMS_SocActual_EST_1\|135173\|>=\|40\|percent\|下一步\| \|0\|0\|\|1\|\|` |
| 3 | 1 (Standby) | ' ' | '' |
| 4 | 33 (CCD xả) | 52 | `或\|DBC_C1-BMS_SocActual_EST_1\|135173\|<=\|38\|percent\|下一步\| \|0\|0\|\|1\|\|` |
| 5 | 1 (Standby) | ' ' | '' |
| 6 | 255 (End) | ' ' | `U+3000` (1 ký tự ideographic space) |

## Giải nghĩa các trường (phân tách bằng `|`)
`或 | <tên tín hiệu> | <id> | <toán tử> | <ngưỡng> | <đơn vị> | <hành động> | <space> | 0 | 0 | | 1 | |`

| Vị trí | Bước 2 (sạc) | Bước 4 (xả) | Nghĩa |
|---|---|---|---|
| 0 | `或` | `或` | toán tử logic OR (gộp điều kiện) |
| 1 | `DBC_C1-BMS_SocActual_EST_1` | nt | tên tín hiệu BMS (SOC ước lượng) |
| 2 | `135173` | `135173` | id tín hiệu (0x21005) |
| 3 | `>=` | `<=` | toán tử so sánh |
| 4 | **`40`** | **`38`** | **ngưỡng SOC (%)** |
| 5 | `percent` | `percent` | đơn vị |
| 6 | `下一步` | `下一步` | hành động = CHUYỂN BƯỚC KẾ (next step) |
| 7+ | ` \|0\|0\|\|1\|\|` | nt | tham số phụ (số lần/flag) |

## ⇒ FACT cứng cho RB (VF3 CKD, test.flow)
- **Cắt sạc:** `SOC ≥ 40%` → next (bước 2, CC 52 A).
- **Cắt xả:** `SOC ≤ 38%` → next (bước 4, CCD 52 A).
- Tín hiệu điều kiện = `BMS_SocActual_EST` (id 135173 = 0x21005), KHÔNG phải điện áp/thời gian.
- Cutoff theo SOC đi qua trường **BMSADVANCEDSET của bảng STEP** (không phải cột CUTOFF* chuẩn, cũng không phải DBCSignals).

## Đối chiếu code RB
- `SxWrite.cs CutoffTypeCode(CutoffType.Soc) = 0x00040001` (comment "BMS_SocActual_EST 0x215") — hướng ĐÚNG (SOC-cutoff qua kênh BMS/DBC), nhưng:
  - id tín hiệu thật trong test.flow = **135173 (0x21005)**, không phải 0x215. (0x215 có thể là CAN frame ID của message chứa tín hiệu; 135173 là signal id nội bộ Haosen — cần phân biệt khi RB map.)
  - Ngưỡng 40/38 và toán tử >=/<= là dữ liệu bước, RB lấy từ flow JSON của mình — khớp mô hình `Cutoff{Type=Soc, Cmp=Ge/Le, Value=40/38}`.
- Mã hoá wire 0x0202 cho BMSADVANCEDSET (trường nào của StepUnit, cách nhồi chuỗi `或|...`) vẫn CHƯA CHỐT — chờ R20 §1.3 (StepDataToStruct) của DeepSeek.

## Chưa biết / cần DeepSeek làm rõ (giữ nguyên từ R20 §1.3)
- `StepLoader.StepDataToStruct` nhồi chuỗi BMSADVANCEDSET `或|...` vào trường/offset nào của `StepUnit` (0x0202).
- id 135173 ánh xạ sang CAN message/signal cụ thể ở bảng DBCSignals (8 dòng) ra sao.
