# Việc giao DeepSeek — R04 (A9 / rb-pack-tester)

> NỘI BỘ Red-Blue — không commit/đưa lên Git/Drive/email. Nối tiếp R03 (`R03-2-duoi-lenh-GHI-SPEC.md`).
> Lập 2026-12-02. Ràng buộc như trước: chỉ SPEC (offset/mã/thuật toán), không chép source, không SN/khoá.

## ĐÃ RÁP / GHI NHẬN TỪ R03 (cảm ơn — đừng làm lại)
- Đuôi **0x0202 addStep** (StepParam 16+8·n, Cutoff wire 26+8·n, Extended tagged-section) + **0x0105 writeDbcConfig** (dbcClearConfig + DBC content block + trailer) = **cấu trúc byte ĐỦ**.
- Lớp GHI đã có encoder: 0x0301/0x0401/0x0106/0x0201 byte-exact; 0x0211 tagged-section; 0x0202/0x0105 cấu trúc.

## 1. (DeepSeek — PURE DISASM, ưu tiên) Bảng MÃ ngữ nghĩa để ENCODE 0x0202 từ đầu
R03 cho CẤU TRÚC nhưng chưa cho Ý NGHĨA MÃ. Để dựng 1 bước đúng (CC 52A cắt SOC…), cần đọc **bộ PARSE 0x0202 phía nhận** (`battery_detect`/`modbus::addStep` consumer) để lấy:
1. **`stepname` code → chế độ**: giá trị uchar nào = CC / CV / CP / CR / Rest / CCCV / Loop (và code bước khác).
2. **StepParam[1..4] slot → tham số**: slot nào mang dòng, áp, công suất, điện trở; ý nghĩa `type:int` trong StepParam.
3. **Cutoff `type:int` code → đại lượng**: code nào = Voltage / Current / Time / Capacity / SOC / Temp / CellV… và `comparison` nibble (giá trị nào = ≥, ≤); `valueType` code.
4. **`cyclenum` / `recordcondnum` / Record `type`** code nếu đơn giản.
→ Có bảng mã này là **encode 0x0202 hoàn chỉnh, chạy thật được** (hiện mới có khung byte).

## 2. (CẦN TRACE CAN-FD THẬT — rig) Chốt checksum BMS
Như R03 §1.3 trước: bắt 2–3 frame 0x215 payload khác nhau → khớp Byte0 (CRC8 0x1D/0xFF/no-xor=0xB4 → xor0xFF=0x4B → XOR/sum8) + xác nhận RC=Byte1[3:0]. DeepSeek phân tích log nếu có.

## 3. (CẦN TỦ/VINFAST) Còn mở
- `Instructions.ins` trên tủ → DrycontactID↔C1/R1/BMS+/KL15.
- Capture `0x1004` lúc có pack → chốt thứ tự 3 khối + scale per-cell.
- DBC VCU (HvReq/0x305 cách điện), bản tin shunt VF3 LC (chờ FW mới).
- Dump M114 (XDS110) → 0x3013 analog[27] + alarm AC.

---
## Tóm tắt phân công
| # | Việc | Ai |
|---|---|---|
| 1 | Bảng mã stepname/StepParam/Cutoff type (bộ parse 0x0202) | **DeepSeek** (disasm) |
| 2 | Chốt checksum | rig + tool CAN (DeepSeek phân tích log) |
| 3 | Instructions.ins / 0x1004 pack / DBC VCU / dump M114 | tủ / rig / VinFast / HW |
