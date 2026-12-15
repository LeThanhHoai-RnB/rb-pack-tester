# Việc giao DeepSeek — R06 (A9 / rb-pack-tester)

> NỘI BỘ Red-Blue — không commit/đưa lên Git/Drive/email. Nối tiếp R05 (`R05-chot-SOC-cutoff-SPEC.md`).
> Lập 2026-12-02. Chỉ SPEC (mã/offset).

## ĐÃ RÁP TỪ R05 (cảm ơn — đừng làm lại)
Encoder 0x0202 đã XÁC NHẬN FACT: stepname (1=CC nạp, 5=CC xả), StepParam.type=8 (充电电流), comparison (0=≥, 1=≤). Code đã đánh dấu FACT.

## CẬP NHẬT: RB đã parse test.flow (12/02)
Đã chốt: SOC cutoff = **DBC-signal (Cell) cutoff** trên `BMS_SocActual_EST` (msg 0x215, start25|10, factor0.1, percent), cmp ≥40/≤38 (khớp VinFast). Khoá tín hiệu nội bộ `135173=0x21005`. → encoder đã đặt `type=0x00040001`.
**Chỉ còn:** thứ tự wire dbc/box/index + sub chính xác (objdump hàm encode .flow→0x0202, hoặc 1 capture 0x0202 thật của Haosen).

## CÒN THIẾU — chỉ 1 việc để encode "cắt SOC" chạy thật
**Chốt Cell-cutoff cho SOC** (R05 §2/§5): type = `0x00040000 | sub`, với `Cutoff.number=dbc`, `valueType=box`, `value[0]=index`, `value[1]=ngưỡng`. Cần:
1. **sub-type nào (0x00040001..4) = SOC** (áp cell/nhiệt/… vs SOC).
2. **dbc / box / index** chính xác cho tín hiệu **`BMS_SocActual_EST`** (msg 0x215, start25|10).
3. Xác nhận thứ tự field (number=dbc? valueType=box?).

**Cách nhanh nhất (2 lựa chọn):**
- (A) **Đọc file `.flow` thật**: `D:\test\test.flow` (SQLite) — mở bước có "cắt SOC", xem Cutoff đã encode sẵn → suy ra ngay sub + dbc/box/index. *(Tôi cũng tự parse được nếu có quyền đọc file; nhờ DeepSeek nếu tiện.)*
- (B) **objdump** hàm log `"Cell Cutoff::type=%d, dbc=%d, box=%d, index=%d, fValue=%.12f"` trong `BtProcess::cutoffCondition`/`advancedCutoffCondition` @0x698f0 / 0x687c4.

## Phụ (không gấp)
- Ý nghĩa Cutoff.type 70/72/73 (nhánh 78264/781b6/7834c — 1 lệnh objdump).

## CÒN MỞ (rig/tủ/VinFast — như trước)
checksum (trace CAN-FD) · Instructions.ins · 0x1004 pack · DBC VCU · dump M114.

---
| # | Việc | Ai |
|---|---|---|
| 1 | Cell-cutoff SOC: sub + dbc/box/index (từ test.flow hoặc objdump log-func) | **DeepSeek** (hoặc RB parse test.flow) |
| 2 | type 70/72/73 | DeepSeek (phụ) |
| — | checksum / Instructions.ins / 0x1004 / M114 | rig/tủ/HW |
