# Việc giao DeepSeek — R05 (A9 / rb-pack-tester)

> NỘI BỘ Red-Blue — không commit/đưa lên Git/Drive/email. Nối tiếp R04 (`R04-bang-ma-stepname-cutoff-SPEC.md`).
> Lập 2026-12-02. Chỉ SPEC (mã/offset), không chép source.

## ĐÃ RÁP TỪ R04 (cảm ơn — đừng làm lại)
- Encoder **0x0202 addStep** đã dựng: stepname (CC=1/CV=2/CP=3/CR=4/CC-xả=5/REST=10/CCCV=14), Cutoff.type (Time=1/Voltage=2/Current=3/Capacity=4/Cell=10), cmp nibble (≥=0/≤=1), StepParam (type=8 dòng sạc). Cấu trúc byte-exact theo R03.

## CÒN THIẾU (R04 §6 tự nêu — đều trong `libmodbus.so`, chỉ cần 1 lượt objdump thêm)
1. **Mã Cutoff "cắt theo SOC"** — R04 nói SOC KHÔNG phải type 1–10 mà ở **nhóm Cell/BMS (high-16-bit=4, chọn tín hiệu DBC theo dbc/box/index)** hoặc 1 trong **type 11–17 / 53 / 70 / 72 / 73**. Cần đọc tiếp các nhánh `setStep` **@0x77a1e–0x7834c** (địa chỉ R04 đã có) để chốt: type nào = SOC, và cách điền dbc/box/index cho `BMS_SocActual_EST`.
2. **StepParam.type chính xác** — R04 đưa bảng INF (type=8=充电电流…). Xác nhận bằng switch thật trong `setStep`/`deviceSetting(type,value)` hoặc 1 file `.flow`/`btstep00X.dat` trên tủ: với "CC 52A", StepParam dùng type nào, value đơn vị gì.
3. **Comparison nibble chính xác** — R04 INF: 0=≥, 1=≤. Chốt từ nhánh `cutoffCondition` @0x698f0 (log `>= cutoffX` / `<= cutoffX`) hoặc 1 trace.

→ Có 3 cái này là **encode 0x0202 chạy thật được** (cắt theo SOC đúng như VinFast yêu cầu).

## CÒN MỞ (rig/tủ/VinFast — như R04)
- Checksum BMS (trace CAN-FD), `Instructions.ins` (DrycontactID), capture 0x1004 có pack, DBC VCU, dump M114.

---
## Tóm tắt phân công
| # | Việc | Ai |
|---|---|---|
| 1-3 | Mã SOC-cutoff + StepParam.type + cmp nibble (objdump @77a1e–7834c, 698f0) | **DeepSeek** |
| — | checksum / Instructions.ins / 0x1004 pack / M114 | rig / tủ / HW |
