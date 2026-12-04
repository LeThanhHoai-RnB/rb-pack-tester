# R06 — CHỐT checksum BMS + mã cắt-SOC (từ dữ liệu thật D:\test)

> Nối tiếp R05. Lập 02/12/2026. Chỉ SPEC. Nguồn: **`D:\test\test.flow`** (SQLite, 16-byte header) + **`D:\test\111_..._.asc`** (trace CAN-FD thật) + `D:\test\*.dbc`.
> ⚠️ Đây là dữ liệu thật của khách — giữ NỘI BỘ, không đưa SN/mã pack ra ngoài.

---

## 1. ✅ CHỐT CHECKSUM BMS — CRC-8/SAE-J1850 (đủ, có xorout)

**Kết quả (FACT, khớp 14/14 frame thật từ `.asc`):**

| Tham số | Giá trị |
|---|---|
| Thuật toán | **CRC-8/SAE-J1850** |
| poly | **0x1D** |
| init | **0xFF** |
| xorout | **0xFF** (có XOR cuối — KHÔNG phải "no-xorout") |
| refin/refout | false (MSB-first) |
| dải byte | **Byte1..Byte7** (bỏ Byte0) |
| self-test `"123456789"` | **0x4B** |

> ⚠️ SỬA ứng viên cũ (R02/R03/R04/R05): "poly 0x1D, init 0xFF, **KHÔNG xorout**" = SAI (khớp 0/14). Đúng là **có xorout 0xFF** (CRC-8/SAE-J1850 chuẩn, check=0x4B).

**Rolling Counter (FACT từ trace):** `Byte1` chạy `0xF0 → 0xF1 → 0xF2 …` ⇒ **RC = Byte1[3:0] (nibble THẤP)**, Byte1[7:4] = bit trạng thái (0x125/0x174/0x205 có Byte1[7:4]=0xF cố định). Khớp sửa R02 (agent-3).

**Frame mẫu kiểm chứng (từ .asc):**
```
0x125: 26 F0 00 00 00 00 FF FF   → CRC8(0x1D,0xFF,xor0xFF) của F0 00 00 00 00 FF FF = 0x26 ✓
0x174: 2E F0 80 00 FF FF FF FF   → CRC8 của F0 80 00 FF FF FF FF = 0x2E ✓
0x215: 53 00 00 00 00 36 36 00   → CRC8 của 00 00 00 00 36 36 00 = 0x53 ✓
```

---

## 2. ✅ CHỐT "CẮT SOC" — BMSADVANCEDSET (không phải Cutoff thường)

**FACT (từ `test.flow` STEP table, bước có STEPPARAM1='52' = dòng 52A):**

```
STEPNAME=17  STEPPARAM1='52'
BMSADVANCEDSET = '或|DBC_C1-BMS_SocActual_EST_1|135173|>=|40|percent|下一步| |0|0||1||'

STEPNAME=33  STEPPARAM1='52'
BMSADVANCEDSET = '或|DBC_C1-BMS_SocActual_EST_1|135173|<=|38|percent|下一步| |0|0||1||'
```

**Định dạng `BMSADVANCEDSET` (phân tách bằng `|`):**

| # | field | ý nghĩa |
|---|---|---|
| 1 | `或` | logic (and/or); điều kiện đầu trống |
| 2 | `DBC_C1-BMS_SocActual_EST_1` | ref tín hiệu: `DBC_<kênh C1>-<tên signal>_<index 1>` |
| 3 | `135173` | index tín hiệu trong CSDL DBC Haosen (0x21005) |
| 4 | `>=` / `<=` | **comparison** |
| 5 | `40` / `38` | **ngưỡng** (SOC %) |
| 6 | `percent` | đơn vị |
| 7 | `下一步` | hành động khi cắt (nhảy bước kế) |
| 8–14 | ` \|0\|0\|\|1\|\|` | jump/relate/params |

**Tín hiệu `BMS_SocActual_EST` (FACT từ `DBCSignals` table):**

| field | giá trị |
|---|---|
| message_id | **0x215 (533) — BMS_Sts** |
| start_bit | **25** · signal_size **10** · byte_order **Motorola** |
| factor | **0.1** · offset 0.0 · unit **percent** |
| sn (signal number) | 5 |

⇒ **Cách điền cho Red-Blue encoder:** điều kiện cắt SOC = `BMSADVANCEDSET = "或|DBC_C1-BMS_SocActual_EST_1|<signal_index>|<>=/<=>|<SOC%>|percent|下一步| |0|0||1||"`. Dùng tên signal + tham số DBC (msg 0x215 start25 len10 factor0.1) để resolve, không cần copy index `135173` của Haosen.

### Mapping BMSADVANCEDSET → wire (INF, cần 1 trace để xác nhận 100%)
Trong wire, "cắt SOC" đi qua **Cell cutoff** (`Cutoff.type = 0x000400xx` — high16=4, low16=sub) ở mảng Cutoff của Step 0x0202 (log firmware `"Cell Cutoff::type=%d, dbc=%d, box=%d, index=%d, fValue"`). Ánh xạ đề xuất:
- `Cutoff.type = 0x00040001` (sub=1, đại diện BMS/DBC signal) — hoặc sub tương ứng
- `Cutoff.number` = **dbc** (kênh DBC, =1 cho C1)
- `Cutoff.valueType` = **box** (box message trong DBC)
- `Cutoff.value[0]` = **index** (index signal trong box)
- `Cutoff.value[1]` = **ngưỡng** (40.0)
- `Cutoff.comparison` = 0 (≥) / 1 (≤)

> Muốn chốt 100% field→dbc/box/index + sub nào=SOC: bắt 1 frame 0x0202 thật khi Start bước có cắt SOC (hoặc objdump hàm log `"Cell Cutoff::..."` trong `advancedCutoffCondition` @0x687c4). Tôi đã có đủ vị trí để làm ngay khi cần.

---

## 3. Phụ: Cutoff.type 70/72/73 (nhánh 78264/781b6/7834c)
Chưa đọc (không gấp). Địa chỉ đã có trong `r05_cutoff_branches.txt` — 1 lệnh objdump là xong. Đây là các cutoff nâng cao hiếm dùng.

---

## TÓM TẮT R06
| Việc | Kết quả |
|---|---|
| **Checksum BMS** | ✅ **CRC-8/SAE-J1850 (0x1D, 0xFF, xorout 0xFF), Byte1..7, check=0x4B** — khớp 14/14 frame thật. RC=Byte1[3:0]. |
| **Cắt SOC** | ✅ **BMSADVANCEDSET** = `或\|DBC_C1-BMS_SocActual_EST_1\|<idx>\|>=/<=\|<SOC%>\|percent\|下一步\|…`; signal = **BMS_SocActual_EST (0x215 start25 len10 ×0.1)**. |
| type 70/72/73 | ⏳ phụ, chưa đọc (không chặn). |

**Lưu ý:** trong `D:\test\` còn có `01-VF3_Power_CAN_Matrix_v4.1.1.1.dbc` + `19_BA_CAN_Matrix_V11.2.1.dbc` (DBC gốc) và trace `.asc` đầy đủ (5.5MB, BMS + đủ ID) — đủ để: xác minh thêm checksum trên mọi ID, map DBC VCU (0x199/0x217), và làm nguồn cho bms-sim. Giữ nội bộ.
