# Việc giao DeepSeek — R07 (A9 / rb-pack-tester)

> NỘI BỘ Red-Blue — không commit/đưa lên Git/Drive/email. Nối tiếp R06 (`R06-chot-checksum-SOC-SPEC.md`).
> Lập 2026-12-02. Chỉ SPEC (mã/offset/field-layout). Nguồn: `D:\test\` (test.flow + .asc + .dbc).

## ĐÃ RÁP TỪ R06 (cảm ơn — đừng làm lại)
- ✅ **Checksum BMS = CRC-8/SAE-J1850 CÓ xorout** (0x1D / 0xFF / xorout 0xFF, check 0x4B, Byte1..7 → Byte0).
  RB đã sửa code (loại ứng viên no-xorout 0xB4), selftest đối chiếu **khớp 14/14 frame thật** (0x215→0x53, 0x125→0x26, 0x174→0x2E). FACT, đóng.
- ✅ **Cắt SOC = BMSADVANCEDSET** chuỗi `或|DBC_C1-BMS_SocActual_EST_1|idx|>=/<=|SOC%|percent|下一步|…`; tín hiệu BMS_SocActual_EST (0x215 start25 len10 ×0.1). Ráp ở lớp cấu hình.

## CÒN THIẾU — 1 việc để encoder "cắt SOC" (0x0202) chạy thật 100%
R06 §2 để **mapping BMSADVANCEDSET → wire 0x0202 là INF (đề xuất)**. Cần chốt bằng 1 trong 2:

1. **(Ưu tiên) objdump hàm log** `"Cell Cutoff::type=%d, dbc=%d, box=%d, index=%d, fValue=%.12f"` trong `advancedCutoffCondition` **@0x687c4** (và `cutoffCondition` @0x698f0) → suy ra:
   - **sub nào của `0x000400xx`** = SOC/DBC-signal (vs cell-V/nhiệt).
   - **thứ tự field** trong struct Cutoff khi ghi: `number=dbc? valueType=box? value[0]=index, value[1]=ngưỡng?` — xác nhận đúng offset ghi ra wire.
2. **Hoặc** 1 **capture 0x0202 thật** (TCP 10001) khi Haosen Start bước có cắt SOC → đối chiếu byte.

→ Chốt xong, RB set `CutoffType.Soc` trong `SxWrite.AddStep` thành FACT (hiện đang `0x00040001` tạm).

## Phụ (không gấp)
- **type 70/72/73** (nhánh 78264/781b6/7834c, địa chỉ trong `r05_cutoff_branches.txt`) — 1 lệnh objdump.
- **Map DBC VCU** từ `.asc` (5.5MB): ID **0x199 / 0x217** (VCU→BMS) — layout signal để làm nguồn VCU-sim. DeepSeek nói trace đã đủ.

## BỔ SUNG R07b (từ P1 — đối chiếu kiểm kê Haosen, RB đã code logic, chờ MÃ/LAYOUT)
> RB đã dựng ĐỦ LOGIC các mục dưới (flow engine + selftest), nhưng **mã lệnh/offset wire đang ĐÁNH DẤU "CHƯA CHỐT"** — chờ DeepSeek chốt để đổi thành FACT. Nguồn: enum `WorkStepType.WorkTypes`, `EnglishEnumStepFlag`/`CutofTypeValue`, btstep*.dat, AppLog Start.

### 4. Bảng flow nâng cao (BTS gửi tuần tự lúc Start — AppLog 31/03)
- **0x0206 MatrixLimitTable** — byte-layout payload (số hàng/cột, kiểu ô, thứ tự field).
- **0x0207 SeniorMatrixLimitTable** — byte-layout payload.
- Bảng **hằng/biến/biến tự định nghĩa** (nếu có cmd riêng) + bảng record-condition (ΔV/ΔI/Δt).
→ Cần: 1 capture Start thật của 1 flow có ma trận, HOẶC objdump hàm encode các bảng này.

### 5. Mã STEPNAME còn thiếu (enum WorkStepType) — RB tạm ánh xạ base
- **Pulse, Slope, DCIR, Pack CC-CV, CP-CV sạc/xả, CR sạc, Working-condition, If/Else, Instruction, buồng nhiệt** → số `stepname` trong 0x0202 (btstep*.dat). RB đang để: Pulse/DCIR→1/5, PackCCCV→14, CPCV→2 (ĐOÁN).

### 6. Mã CUTOFF còn thiếu (enum CutofTypeValue) — RB tạm đoán
- **Energy, Power, −ΔV (negative ΔV), DCIR, lệch áp/dòng, dao động áp, nhảy áp, tích luỹ vòng/chu kỳ, cổng xả** → số `CutoffType` trong 0x0202. RB đang để: Energy=5, Power=6, DeltaVNeg=7, Dcir=8 (ĐOÁN) — cần bảng FACT.

### 7. Lệnh điều khiển kênh (RB đã encoder, chờ xác nhận payload)
- **0x0303 Pause · 0x0304 Continue · 0x0305 Jump · 0x0306 Reset工艺 · 0x030D MarkComplete · 0x0310 ClearFault · 0x0401 SetBarcode** — payload thật (RB tạm `[channel][arg]`). Jump cần field bước-đích. 1 capture mỗi lệnh là đủ.
- **Lệnh Parallel/UnParallel** (nếu có cmd tủ riêng) — số cmd + payload.

## CÒN MỞ (rig/tủ/VinFast — HW, KHÔNG phải việc DeepSeek)
Instructions.ins (DrycontactID 0x050B) · 0x1004 với pack thật · dump M114 · **F1 MES/WMS-2 schema (`vinfast2/api`)**.

---
| # | Việc | Ai |
|---|---|---|
| 1 | Wire 0x0202 cắt-SOC: sub + field order (objdump log-func @0x687c4 / 0x698f0, hoặc capture 0x0202) | **DeepSeek** |
| 2 | type 70/72/73 (objdump) | DeepSeek (phụ) |
| 3 | Map VCU 0x199/0x217 từ .asc | DeepSeek (phụ) |
| 4 | **0x0206/0x0207 MatrixLimit layout** (capture Start / objdump) | **DeepSeek** |
| 5 | **Bảng mã STEPNAME đầy đủ** (Pulse/DCIR/Pack/CP-CV/… từ WorkStepType + btstep) | **DeepSeek** |
| 6 | **Bảng mã CUTOFF đầy đủ** (Energy/Power/−ΔV/DCIR/… từ CutofTypeValue) | **DeepSeek** |
| 7 | Payload lệnh kênh 0x0303-0x0310/0x0401 + Parallel (capture mỗi lệnh) | **DeepSeek** |
| — | Instructions.ins / 0x1004 / M114 / WMS-2 schema | rig/tủ/VinFast |
