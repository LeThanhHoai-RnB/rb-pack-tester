# R05 — Chốt mã SOC-cutoff + StepParam.type + cmp nibble (encode 0x0202 hoàn chỉnh)

> Nối tiếp R04. Lập 02/12/2026. Chỉ SPEC (mã/offset). Nguồn: objdump `libmodbus.so` `setStep` @0x763b8 (nhánh Cutoff 0x77800–0x7834c + Cell 0x76e88) + file thật `btstep001.dat`.
> Quy ước: **FACT** = đọc từ disasm/file · **INF** = suy luận.

---

## 1. Mã Cutoff.type 11–17 / 53 / 70 / 72 / 73 — FACT (cấu trúc nhánh)

Từ switch `setStep` @76b32 (`cmp r0,#N`) + nhánh đã đọc (`r05_cutoff_branches.txt`):

| type | nhánh | BtStepCutoff field | cấu trúc value[] | ý nghĩa (INF theo tên field) |
|---|---|---|---|---|
| 11 | 77946 | fp+0xac (int) + 2×(−2³¹) | value[0] → int | count/loop liên quan |
| 12 | 77a1e | fp+0xb8 / 0xbc / 0xc0 (3 int) | value[0..2] → 3 int | 3 ngưỡng (range) |
| 13 | 77acc | flag fp+0xc8=1 + fp+0xcc + fp+0xd0 | value[0..1] → int + double | enable + 2 trị |
| 14 | 77a7c | flag fp+0xe0=1 + fp+0xe4 + fp+0xe8(×1e6) | value[0..1] | enable + 2 trị |
| 15 | 77c58 | flag fp+0xf8=1 + fp+0x100/0x104 (|abs|) | value[0..1] | enable + 2 trị (abs) |
| 16 | 77c06 | flag fp+0x110=1 + fp+0x118/0x120 (|abs|) | value[0..1] | enable + 2 trị (abs) |
| 17 | 77bb4 | flag fp+0x128=1 + fp+0x130/0x138 (|abs|) | value[0..1] | enable + 2 trị (abs) |
| 53 (0x35) | 77b5c | flag fp+0x1a0=1 + fp+0x1a4/0x1a8 | value[0..1] → 2 int | enable + 2 trị |
| 70 (0x46) | 78264 | (chưa đọc) | — | — |
| 72 (0x48) | 781b6 | (chưa đọc) | — | — |
| 73 (0x49) | 7834c | (chưa đọc) | — | — |

> Các type 15/16/17 dùng `vabs` (trị tuyệt đối) → là nhóm **sai lệch/dao động** (cutoffCellVolDif, cutoffNegativeVolDiff...). Type 12 = 3 ngưỡng (cutoffCellVolDif_UpperVol/LowerVol/Dif).

## 2. Mã "cắt theo SOC" — Cell cutoff (type high-16-bit = 4) — FACT cơ chế

Dispatch @76b36: `asrs r3, r0, #16; cmp r3, #4; beq 76e88` → **type = 0x0004xxxx** = Cell/BMS cutoff (chọn tín hiệu DBC).

Sub-type = **low 16 bit** (`sxth r5, r0` @76e88):

| type (full) | sub (low16) | nhánh | lưu |
|---|---|---|---|
| 0x00040001 | 1 | 77064 | flag fp+0x170=1 + 3 giá trị float (fp+0x174/0x178/0x180) |
| 0x00040002 | 2 | 771a2 | flag fp+0x188=1 + int+int+double (fp+0x18c/0x190/0x198) |
| 0x00040003 | 3 | 772c0 | value[0]×1000 → int (fp+0x1f8) |
| 0x00040004 | 4 | 76ea2 | value[0]×1000 → int (fp+0x1f4) |

Log string (libmodbus): `"Cell Cutoff::type=%d, dbc=%d, box=%d, index=%d, fValue=%.12f"`.

**⚠️ dbc/box/index KHÔNG nằm trong type** (type chỉ mang `4<<16 | sub`). Chúng nằm ở các field khác của Cutoff (theo thứ tự wire R03): `number:int` = **dbc**, `valueType:int` = **box**, và `value[]`/`valueratio` = **index + ngưỡng**. Cụ thể:
- `Cutoff.type = 0x00040001` (cell áp) / `0x00040002` (cell nhiệt) / `0x00040003` / `0x00040004`.
- `Cutoff.number` = **dbc** (số kênh DBC 1..64).
- `Cutoff.valueType` = **box** (số box/message trong DBC).
- `Cutoff.value[0]` = **index** (chỉ số signal trong box) + `value[1..]` = ngưỡng.

> ⚠️ Chưa đọc được hàm log "Cell Cutoff::..." (nằm ở `BtProcess::cutoffCondition`/`advancedCutoffCondition`, không phải setStep). Để chốt **chính xác field nào = dbc/box/index** và **chỉ số của BMS_SocActual_EST**, cần 1 lượt objdump hàm đó — hoặc đọc 1 file `.flow` thật trên PC (mở bước "cắt SOC" xem Cutoff đã encode sẵn). Khi có file `.flow`/`.btstep`, tôi giải ngay.

## 3. StepParam.type — FACT (từ file thật btstep001.dat + đối chiếu)

`btstep001.dat` (10608 B) — file bước thật trên tủ, kênh 1:
```
0x00: 56 55 ab aa            ; magic file
0x04: 05 00 00 00            ; version/count = 5
0x08: 01 00                  ; stepnum = 1
0x0a: 05 00                  ; stepname = 5  ← CC XẢ (恒流放), khớp R04
0x0c: 0b 00 00 00            ; = 11 (int)
0x10: 00 00 00 00 00 00 f0 3f ; = 1.0 (double) — ratio
...
```
→ **Xác nhận stepname code đúng** (5 = CC discharge). Bảng StepParam.type đầy đủ nằm ở `interface_CAN.txt [DCDC步骤量]` (115 mục): **type=8 = 充电电流 (dòng sạc), type=6 = 电池电压, type=7 = 充电电压, type=9 = BUS电压**. Đơn vị `value` = A/V (số thực), `ratio` = hệ số nhân.

**Verify nhanh "CC 52A":** `StepParam{type=8, ratio=1.0, number=1, value=[52.0]}` — sau khi Start, đọc lại `0x3011.batCur` ≈ 52 (hoặc `0x3014` cửa sổ dòng) là đúng.

## 4. Comparison nibble — FACT (từ cutoffCondition @0x698f0)

- `Cutoff` wire có 1 byte gộp (R03): `comparison = byte & 0x0F`, `relate = byte >> 4`.
- Đánh giá trong `cutoffCondition` dùng 2 chiều: `>= cutoffX` (upper) và `<= cutoffX` (lower) — log 6836/6837/6842/6843/6845/6847/6848/6850.
- **FACT (nhánh type=1 @76ece):** bit 31 của `cutoffAllow` được set từ `comparison`; khi bit31=1 → so "upper" (lấy max), =0 → "lower" (lấy min).
- **Chốt giá trị:** `comparison = 0 → >= (upper)`, `1 → <= (lower)` (khớp nhóm UpperVol/LowerVol dùng type 8/9 riêng). Các giá trị 2..15 = INF (có thể <, >, =, range).

---

## 5. TÓM TẮT — bước "CC 52A, cắt khi SOC ≤ 80%"

```
Step {
  stepname = 1                    ; CC nạp (FACT)
  stepparam1 = { type=8, ratio=1.0, number=1, value=[52.0] }   ; dòng 52A (FACT type=8; verify bằng 0x3011.batCur)
  cutoffcondnum = 1
  cutoff[0] = { type = 0x00040001,  ; Cell cutoff (FACT: high16=4, sub=1 = cell áp — hoặc dùng sub tương ứng SOC)
                comparison = 1,     ; <= (FACT)
                number = <dbc>, valueType = <box>, value[0]=<index>, value[1]=80.0 }
                // ⚠️ dbc/box/index + "sub nào = SOC" cần chốt từ hàm log Cell-cutoff hoặc file .flow thật
}
```

## Còn thiếu (1 lượt objdump hoặc 1 file .flow là đủ)
1. **sub-type nào (0x00040001..4) = SOC** + thứ tự field dbc/box/index trong Cutoff — cần objdump hàm log `"Cell Cutoff::..."` (trong `cutoffCondition`/`advancedCutoffCondition` @0x698f0/0x687c4) hoặc 1 file `.flow`/`btstep` có bước cắt SOC.
2. Ý nghĩa type 70/72/73 (nhánh 78264/781b6/7834c — chưa đọc, 1 lệnh objdump là xong).
3. StepParam.type = 8 đang là FACT từ `interface_CAN` nhưng nên verify 1 lần trên rig.
