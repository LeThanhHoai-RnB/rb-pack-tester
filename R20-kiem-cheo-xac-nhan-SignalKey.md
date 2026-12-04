# Kiểm chéo R20-bao-cao.md — XÁC NHẬN + cách tính SignalKey (cutType 0x0202)

> NỘI BỘ Red-Blue — không commit. Lập 03/12/2026 bởi Claude Code.
> Đã verify tới code gốc `D:\A9 Charger - Khảo Sát\decompiled\haosen\*.cs` + dữ liệu thật `D:\test\test.flow` (SQLite).
> Kết luận: **R20-bao-cao.md ĐẠT** — mọi FACT khớp, kể cả kết luận bắt RB sửa `cutType` SOC. Không có FACT sai.

## 1. Các FACT đã kiểm lại — ĐÚNG
| R20 khẳng định | Kiểm trên file thật | |
|---|---|---|
| 0x0211 luôn gửi (sửa R19) | `BTS.cs:199831-836` ngoài khối `else if` | ✅ |
| Chuỗi start = 0x0211 → (0x0206 nếu list>0) → 0x0118 → 0x0202 → 0x0301 | thứ tự dòng SendCmd | ✅ |
| 0x0206 KHÔNG gửi | `OTHERADVANCEDSET` cả 6 bước test.flow = rỗng → `MatrixLimitDataToStruct` ([SqliteDataServer.cs:50565]) trả 0 → `BTS.cs:199846` false | ✅ |
| class/pack/struct 0x0211/0x0118/0x0202 | `NetConnectHelper.cs:9757/9779/23962/9258/9528/9491` | ✅ khớp chính xác |
| `ApendBmsProtectDataToStruct` KHÔNG gọi ở đường 199599 | chỉ ở overload 198774 (`:198784`) | ✅ |
| DBCSignals 8 dòng; ID5=C1-BMS_SocActual_EST msg 0x215 | đọc test.flow | ✅ |

## 2. Khoá tín hiệu (SignalKey) — công thức CHỐT + verify

### Công thức (FACT — `WorkBuildEdit.cs:9646-9648`)
```
uint num4 = canaddr & 0xF;
int  num5 = (ver != 0) ? 1 : 2;
SignalKey = (num4 << 12) + (num5 << 16) + DBCSignals.id;
```
= `(ver==0 ? 2 : 1)<<16  |  (canaddr & 0xF)<<12  |  DBCSignals.id`

### Áp cho VF3 (C1-BMS_SocActual_EST, test.flow)
- ver = 0 → `2<<16 = 0x20000`
- canaddr = 65537 (0x10001) → `&0xF = 1` → `1<<12 = 0x1000`
- DBCSignals.id = 5 → `0x5`
- **SignalKey = 0x20000 + 0x1000 + 0x5 = 0x21005 = 135173**

### Khoá này RA WIRE cutType của 0x0202 (verify đường đi)
`StepDataToStruct` (`SqliteDataServer.cs:50276`) → `StepDataItemToStruct` (`:50293`) →
`SetWorkStepBMSExternParamItemEx` (`:49358`, nhận `STEPNAME`, `BMSADVANCEDSET`):
1. `result = int.Parse(array3[2])` = **135173** (trường id trong chuỗi BMSADVANCEDSET).
2. `(result & 0xF0000) >> 16 = 2 ≠ 3` → nhánh `item.cutType = GetType(result, array3[8])` (`:48167`).
3. **`GetType(135173, 0)` (`:47991`)**: `num=(t>>16)&0xFF=2≠0` → trả `(num3<<16)|(t&0xFFFF)` với `num3=(0<<8)|2=2` → `(2<<16)|0x1005 = 0x21005` = **135173 nguyên vẹn**.
4. Hai mask `changeThridType` (`:48185`, `:48193`) KHÔNG trúng (2≠21, 33≠336) → cutType giữ **0x21005**.
⇒ **cutType (0x0202) của cutoff SOC VF3 = 135173 (0x21005)**.

### optType + jumpTpye (cùng item)
- `optType = (b & 0xF) | (logic << 4)` (`:48200`). So sánh: `>=`→b=3, `<=`→b=4 (`:48127`). Logic `或`→1.
  ⇒ bước 2 (sạc, ≥): **optType = 0x13**; bước 4 (xả, ≤): **optType = 0x14**.
- `jumpTpye`: `下一步`/`Next` → 0 (next step).
- `value = { len, type, radio, values[] }`: bước 2 values=[40.0], bước 4 values=[38.0].

## 3. Hệ quả cho RB (tác động code — chưa sửa, đang ở nhánh review)
- `SxWrite.cs:141` hiện: `CutoffType.Soc => 0x00040001` (comment "high16=4, sub=1") — **SAI mô hình**. `0x00040001` không thể sinh từ scheme thật (phần `<<16` tối đa = 2).
- **Đúng:** cutType của cutoff theo-tín-hiệu-BMS = **SignalKey tính động**, KHÔNG hard-code:
  ```
  cutType = ((canaddr & 0xF) << 12) | ((ver==0 ? 2 : 1) << 16) | dbcSignal.Id
  ```
  Với VF3 test.flow (SocActual_EST): = 135173. **Không hard-code 135173** — các pack/model khác có id/canaddr/ver khác.
- Cặp (optType, value): RB map `Cmp.Ge`→low-nibble 3, `Cmp.Le`→4; logic OR→high-nibble 1; `Value` (40/38) vào `value.values[0]` (double).
- Ngưỡng VF3 FACT: cắt sạc **SOC ≥ 40%**, cắt xả **SOC ≤ 38%** (đã ghi [R20-bo-sung-BMSADVANCEDSET-SOC.md]).

## 4. Nợ R20 tự ghi CHƯA LÀM (hợp lệ, không FACT sai)
Q1 `packAdv` full · Q2 `StepAdvInfoToStruct` body+version · Q3 `TripartiteEquipmentProCmd` · Q4 `DBCSianalDataToStruct` nguồn cột · Q5 `StepDataToStruct`+pack body 0x0202 · §2 (0x0201/SocketConfig/BMS/D01-03).
Nit: §1.2 trỏ builder lstTemp `:188542` (overload khác) — layout 22B giống đường 199599, nên trỏ `~199980-200010` cho đúng đường.

## Chốt
R20-bao-cao.md verify-được tới code gốc. Khuyến nghị sửa RB (`0x00040001` → SignalKey động) là **đúng và có căn cứ**; chỉ cần nhớ **tính động theo DBC**, không nhét hằng 135173.
