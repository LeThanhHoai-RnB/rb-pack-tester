# R04 — Bảng MÃ ngữ nghĩa để ENCODE 0x0202 (stepname / StepParam / Cutoff / Record)

> Nối tiếp R03. Lập 02/12/2026. Chỉ SPEC (mã/thuật toán). Nguồn: objdump `libmodbus.so` — `BtProcessHandler::setStep` @0x763b8, `Method::workModeToStepName` @0x83a5c, `isSpecielStep` @0x50660, `BtProcess::cutoffCondition` @0x698f0.
> Quy ước: **FACT** = đọc trực tiếp từ disasm · **INF** = suy luận từ tên field/log · `Step` = struct wire 0x0202 (xem R03).

---

## 1. stepname (uchar) → chế độ bước — FACT

Nguồn: `workModeToStepName` @0x83a5c (bảng workMode→stepname) + `setStep` @0x763b8 (switch stepname→stepMode, địa chỉ 7648c–76658).

| stepname | chế độ | ghi chú |
|---|---|---|
| 0 | invalid (trống) | `setStep` trả lỗi khi stepname==0 |
| **1** | **CC nạp (恒流充)** | stepMode=2; dòng ≥0 |
| **2** | **CV nạp (恒压充)** | stepMode=1 |
| **3** | **CP nạp (恒功率充)** | stepMode=3 |
| **4** | **CR nạp (恒阻充)** | stepMode=6 |
| 5 | CC xả (恒流放) | stepMode=2; dòng <0 (firmware đảo dấu) |
| 6 | CV xả | stepMode=1 |
| 7 | CP xả | stepMode=3 |
| 8 | CR xả | stepMode=6 |
| 9 | CPCV xả (恒功率恒压放) | stepMode=4 |
| **10** | **REST (搁置)** | stepMode=7 |
| 11 | (workMode 5) | INF |
| 12 | (workMode 0xF0) | INF |
| 13 | DCIR (直流内阻测试) | `isSpecielStep` special |
| **14** | **CCCV (恒流恒压)** | stepMode=8 |
| 16 | slope (斜坡) | stepMode=10 |
| 17 | pulse (脉冲) | stepMode=9 |
| 18 | CPCV nạp | stepMode=4 |
| 21–25 | (0xF1–0xF3 / profile) | 24/25 = 工况模拟 nạp/xả |
| 255 | standby (待机) | workMode 0 |

`isSpecielStep` @0x50660: stepname **7, 8, 9, 10** là "special" (`subs r0,#7; cmp #3; hi→0, ls→1`).

---

## 2. StepParam[1..4] → tham số (INF, dựa trên interface_CAN + deviceSetting)

`StepParam = { number:int, type:int, ratio:double, value:double[number] }` (R03). **`type` là mã tham số DCDC** (index register module DC/DC), `value[]` = danh sách setpoint (ratio = hệ số áp kèm). Bảng `type` (từ `interface_CAN.txt` [DCDC步骤量], đối chiếu `deviceSetting`):

| type | tham số | type | tham số |
|---|---|---|---|
| 0 | 电压上限 | 9 | BUS电压 |
| 1 | 电压下限 | 10 | BUS软启电压 |
| 2 | 电流上限 | 11 | BUS电流 |
| 3 | 电流下限 | 12/13/14 | A/B/C电感电流 |
| 4 | 功率上限 | 33 | 母线启动电压 |
| 5 | 功率下限 | 84/86/87 | 电池电压/BUS电压/BUS电流 (thực đo) |
| 6 | 电池电压 | … | (bảng đủ 115 mục trong `interface_CAN.txt`) |
| 7 | 充电电压 | | |
| 8 | 充电电流 | | |

> ⚠️ Bảng `type` này là **INF** (chưa thấy switch trực tiếp trong setStep vì StepParam được copy vào BtStepItem rồi `deviceSetting(type, value)` đẩy xuống module). Để chắc 100% cho "CC 52A": dùng stepname=1 + StepParam `{type=8(充电电流), value=52}` — cần verify trên rig (đọc lại 0x3014/0x3011 xem dòng setpoint).

---

## 3. Cutoff.type (int) → đại lượng — FACT (codes) + ý nghĩa (FACT/INF)

Nguồn: `setStep` @0x763b8, switch ở **76b32–76bb6** (`cmp r0,#N`), mỗi nhánh set 1 bit `cutoffAllow` + lưu giá trị.

| Cutoff.type | cutoffAllow bit | đại lượng | lưu dạng | bằng chứng |
|---|---|---|---|---|
| **1** | bit0 (0x1) | **Time (thời gian)** | long long (ms) | `76ece doubleToLL` → fp+0x58 |
| **2** | bit1 (0x2) | **Voltage (điện áp)** | double ×1e6 (µV) | `76e62 vmul d8(1e6)` → fp+0x60 |
| **3** | bit2 (0x4) | **Current (dòng)** | double ×1e6 (µA) | `76f02 vmul d8` → fp+0x68 |
| **4** | bit3 (0x8) | **Capacity (dung lượng)** | long long (µAh) | `76f9a doubleToLL` → fp+0x70 |
| **5** | bit4 (0x10) | **Energy/Power (năng lượng)** | long long (µWh) | `76fc8 doubleToLL` → fp+0x1e8 |
| 6 | — | (không set cutoff) | — | `76b5e → 76bba` bỏ qua |
| **7** | bit5 (0x20) | **NetCapacity (dung lượng tịnh)** | long long | `77352 doubleToLL` → fp+0x80 |
| **8** | bit6 (0x40) | **UpperVol (áp trên)** | double ×1e6 | `77162 vmul d8` → fp+0x1d8 |
| **9** | bit7 (0x80) | **LowerVol (áp dưới)** | double ×1e6 | `77398 vmul d8` → fp+0x1d0 |
| **10** | bit8 (0x100) | **CellVoltage (áp cell)** | double ×1e6 | `7753c vmul d8` → fp+0x1e0 |
| 11 | bit9 | (CellVolDiff?) | — | `77946` (ngoài dải dump) |
| 12 | bit10 | (CellTemp?) | — | `77a1e` |
| 13 | bit11 | (…) | — | `77acc` |
| 14 | bit12 | (…) | — | `77a7c` |
| 15 | bit13 | (…) | — | `77c58` |
| 16 | bit14 | (…) | — | `77c06` |
| 17 | bit15 | (…) | — | `77bb4` |
| 53 (0x35) | — | (…) | — | `77b5c` |
| 70 (0x46) | — | (…) | — | `78264` |
| 72 (0x48) | — | (…) | — | `781b6` |
| 73 (0x49) | — | (…) | — | `7834c` |
| **(type>>16)==4** | — | **Cell cutoff (DBC)** | float | `76b36 asr #16; cmp #4 → 76e88`; log "Cell Cutoff::type=%d, dbc=%d, box=%d, index=%d, fValue" |

> ⚠️ **"cắt SOC" không phải Cutoff.type 1–10.** SOC nằm ở **nhóm Cell/BMS cutoff** (type có high-16-bit=4, chọn tín hiệu DBC theo `dbc/box/index`) hoặc 1 trong type 11–17/70/72/73. Để chốt: đọc tiếp các nhánh `77a1e–7834c` (tôi đã có địa chỉ, cần 1 lượt objdump thêm) — hoặc mở 1 file `.flow`/`btstep00X.dat` có sẵn trên tủ để xem code thực tế dùng cho "cắt SOC".

---

## 4. Comparison nibble (bit0-3 của byte comparison/relate) — INF

`Cutoff` wire có 1 byte gộp: `comparison = byte & 0x0F`, `relate = byte >> 4` (R03). Ý nghĩa:
- So sánh **≥ / ≤** theo nhánh `cutoffCondition` (log `>= cutoffX` / `<= cutoffX`).
- **INF:** `comparison = 0 → >= (upper)`, `1 → <= (lower)` (khớp nhóm UpperVol/LowerVol). Cần 1 trace hoặc đọc nhánh 77xxx để chốt giá trị chính xác.

---

## 5. Record type (char) — FACT

`Record = { type:char, value:double }` (R03). Switch trong `setStep` @76592 (`ldrsb r0,[r6]`):

| Record.type | ý nghĩa (INF) | bằng chứng |
|---|---|---|
| 1 | ghi log định kỳ (điều kiện ghi) | `76596` |
| 2 | (…) | `770e6` |
| 3 | (…) | `7722c` |
| 17 (0x11) | (…) | `772ee` |
| 18 (0x12) | (…) | `773c8` |
| 19 (0x13) | (…) | `7750e` |

`cyclenum` (uint @9145) = số vòng lặp (loop); `recordcondnum` = số record điều kiện ghi.

---

## 6. TÓM TẮT — encode 1 bước "CC 52A, cắt theo áp/soc"

```
Step {
  stepname = 1                  ; CC nạp
  stepparam1 = { type = 8 (充电电流), ratio = 1.0, number = 1, value[0] = 52.0 }   ; dòng 52A (INF: type=8)
  cutoffcondnum = 2
  cutoff[0] = { type = 2 (Voltage), comparison = 0 (>=), value = 390.0 }           ; cắt khi áp ≥ 390V
  cutoff[1] = { type = <SOC/Cell>, comparison = 1 (<=), value = <SOC%> }            ; cắt SOC — cần chốt type
}
```
**Chốt còn thiếu (mời đọc thêm hoặc trace):** (a) ý nghĩa Cutoff.type 11–17/53/70/72/73 + nhóm Cell (high-16=4); (b) StepParam.type→tham số chính xác; (c) comparison nibble chính xác. Cả 3 đều nằm trong `libmodbus.so` (địa chỉ đã có), chỉ cần 1 lượt objdump thêm các nhánh 77a1e–7834c là đủ.
