# PHÂN TÍCH SÂU — CÁC VẤN ĐỀ CÒN LẠI (BMS CH1)

> NỘI BỘ Red-Blue. Lập 03/12/2026. Phân tích sâu sau khi test 4 bộ BMS trên tủ A1 (CH1).
> Nguồn giải mã: DBC `01-VF3_Power_CAN_Matrix_v4.1.1.1.dbc` (đã verify bit position) + `bms_28_id.csv`.

---

## 0. HIỆU CHỈNH PHƯƠNG PHÁP GIẢI MÃ (quan trọng)

**Lỗi ban đầu**: giải mã Motorola theo kiểu "bit 0 = MSB byte 0, tăng dần" → cho giá trị vô lý
(vd cell voltage = 16390 thay vì 3200, SOH = 8.5%, SOC = 19.7%).

**Đúng (Vector DBC @0)**: `start bit` = **MSB**; trong 1 byte, vị trí 0=LSB…7=MSB; sau bit LSB của byte → sang **byte kế tiếp, vị trí MSB (7)**.

Đã verify với DBC: `BMS_Voltage_Value1 : 15|16@0+`, frame `1B 0C 80 0C 80 0C 80 16` → **3200 mV** ✓ (khớp cell 3.2 V).
⇒ **DBC/signal map `bms_28_id.csv` là ĐÚNG** (không phải lỗi DBC); chỉ cần đúng thuật toán.

---

## 1. KẾT QUẢ GIẢI MÃ 4 BỘ (giá trị tín hiệu)

| Tín hiệu | Bộ 1 (ELE11007071AA) | Bộ 2 (MGreen) | Bộ 3 (VF3) | Bộ 4 (ELE11007071AA CKD) |
|---|---|---|---|---|
| **SOC (0x215)** | **17 %** | **!102.3 %!** | **0 %** | **17 %** |
| **SOH (0x215)** | **100 %** | **!2 %!** | **0 %** | **100 %** |
| **Sys_STS** | **6** | **7** | **7** | **6** |
| HVIL_STS | 1 | 0 | 1 | 1 |
| HVOnOff_STS | 0 | 0 | 0 | 0 |
| IGN_Sts | 0 | 0 | 0 | **1** |
| HWCrash_Sts | 0 | 0 | 0 | 0 |
| ERR_LEV | 4 | 4 | 4 | 4 |
| BatBalance_ERR | 1 | 1 | 1 | 1 |
| SOE | 17 % | 0 % | 0 % | 17 % |
| **Cell V1/V2/V3 (0x5E0)** | **3200 / 3200 / 3200 mV** | **0 / 0 / 0 mV** | **0 / 0 / 0 mV** | **3200 / 3200 / 3200 mV** |
| **FrameNumber (0x5E0)** | 27 | 25 | 25 | 27 |
| **version (0x5E0 byte7)** | 22 | 56 | 52 | 22 |
| AllowDischgCurr (0x125) | 6553.5 A (0xFFFF = không giới hạn) | 6553.5 A | 0 A | 6553.5 A |
| AllowChgCurr (0x126) | 6553.5 A | 6553.5 A | 0 A | 6553.5 A |
| 0x513 NM | `13 00 …` | `13 10 00 20 …` | `13 10 00 20 …` | `13 00 …` |
| 0x218 (DC_Charge) | **có** | **!KHÔNG!** | **có** | **có** |

---

## 1.1 PAYLOAD 0x218 (bắt mới, 03/12/2026 — bộ 4 CKD)

**Raw 0x218**: `71 FC 2E FF FF FF FF FF`
Giải mã (DBC `BMS_DC_Charge_0x218`):
| Tín hiệu | Raw | Giá trị |
|---|---|---|
| Checksum_0x218 | 0x71 = 113 | — |
| Rolling_Counter | 0xFC low nibble = 12 | 12 |
| **BMS_DC_Charge_input** (bit16) | 0 | **0** |
| **BMS_DC_Charge_Req** (bit20) | 0 | **0** |
| **BMS_DC_ChargeRelay_Sts** (bit23,3) | 1 | **1** |

⇒ Ở trạng thái BMS+/KL15, không HV: `DC_Charge_input=0`, `DC_Charge_Req=0`, `Relay_Sts=1` (relay DC-charge đóng?).
**Lưu ý**: bộ MGreen KHÔNG phát 0x218 → không có 3 tín hiệu này.

**Raw 0x214** (Display_SOC): `4F FC C9 97 FF FF FF FF` → `BMS_Display_SOC` = 15.3 % (≈ SOC 17 % — nhất quán).

---

## 2. BẤT THƯỜNG PHÁT HIỆN

### 2.1 🔴 Bộ 2 (MGreen) — SOC = 102.3 % (vượt 100 %)
- Raw = 1023 (0x3FF = 10 bit toàn 1) × 0.1 = **102.3 %**.
- DBC khai báo max = 100 % → **giá trị không hợp lệ**.
- **Đây là lỗi dữ liệu BMS MGreen** (gửi all-ones), có thể do chưa có cell hoặc firmware.
- **Hệ quả**: nếu phần mềm test kiểm tra SOC ≤100 % → sẽ **FAIL oan** bộ MGreen.

### 2.2 🔴 Bộ 2 (MGreen) — SOH = 2 %
- Raw = 4 × 0.5 = 2 % (quá thấp so 100 %).
- Kèm SOC 102.3 % → nghi firmware MGreen trả dữ liệu mặc định sai.

### 2.3 ⚠ Bộ 3 (VF3) — SOC = 0 %, SOH = 0 %, cell = 0 mV
- **Không có cell** → 0 là hợp lý.
- Nhưng **AllowDischgCurr/AllowChgCurr = 0 A** (bộ 1/2/4 = 6553.5 = không giới hạn).

### 2.4 ⚠ Bộ 1/4 (ELE11007071AA) — SOC 17 %, cell 3200 mV dù KHÔNG có cell
- Cell voltage 3200 mV ×3 dù không cell → đây là **giá trị mặc định/test** của BMS master (hoặc pack giả lập).
- SOC 17 %, SOH 100 %, SOE 17 % → **giá trị default**, không phải thực đo.
- ⇒ **Không thể đánh giá SOC/SOH thật khi không có cell** — cần pack có cell để test.

### 2.5 ⚠ Sys_STS khác: 6 (bộ 1/4) vs 7 (bộ 2/3)
- Cùng ở trạng thái "BMS+/KL15, không cell, không HV" nhưng 2 bộ báo **6**, 2 bộ báo **7**.
- DBC cho phép 0..15; R16 ghi 0..7. Cần xác nhận **nghĩa của 6 và 7**.

### 2.6 ⚠ 0x513 (NM) khác: `13 00 …` vs `13 10 00 20 …`
- Bộ 1/4: `13 00 00 00 00 00 00 00`.
- Bộ 2/3: `13 10 00 20 00 00 00 00`.
- Khác biệt ở byte1 (0x00 vs 0x10) và byte3 (0x00 vs 0x20) — **trạng thái NM khác** (cần DBC 0x513).

### 2.7 ⚠ IGN_Sts = 1 ở bộ 4 (CKD) nhưng 0 ở 3 bộ kia
- Cùng KL15 đóng, nhưng chỉ bộ 4 báo IGN=1.
- Có thể do **thời điểm bắt khung** (khung đầu tiên) hoặc khác firmware.

---

## 3. VẤN ĐỀ CÒN LẠI (danh sách)

| # | Vấn đề | Mức | Ghi chú |
|---|---|---|---|
| 1 | **MGreen SOC 102.3 % / SOH 2 %** | 🔴 Chặn nghiệm thu | firmware BMS trả giá trị sai |
| 2 | **MGreen thiếu 0x218** | 🔴 Chặn | firmware bỏ message |
| 3 | **Chưa có pack có cell** → SOC/SOH/cell đều default | 🔴 Chặn | cần pack thật để test đúng |
| 4 | **0x218 payload chưa bắt** (chỉ biết có/không) | ⚠ | cần capture raw 0x218 |
| 5 | **Sys_STS 6 vs 7** | ⚠ | cần xác nhận nghĩa |
| 6 | **0x513 NM khác** | ⚠ | cần DBC 0x513 |
| 7 | **Firmware BMS không đọc được** (UDS timeout) | ⚠ | cần S19 hoặc JTAG |
| 8 | **Gói VinFast thiếu CANET + instruction CAN** | ⚠ | cài lại sẽ không chạy |
| 9 | **DWST5 register map chưa chốt** | ⚠ | đọc ra 0 |
| 10 | **A2 chưa test** (off) | ⚠ | MỤC 7 |
| 11 | **E-STOP chưa test nhấn/nhả** | ⚠ | MỤC 4 |
| 12 | **Victor SOURce→CH mapping chưa xác nhận** | ⚠ | MỤC 3 |
| 13 | **0x0201 trong chuỗi Start** (RB) | ⚠ | chưa rõ gửi/không |
| 14 | **R23 MỤC 5-8 chưa chạy** (nhiệt, tháp, A2, khác) | ⚠ | |

---

## 4. KHUYẾN NGHỊ

1. **Ưu tiên 1**: gửi VinFast xác nhận **SOC 102.3 % + SOH 2 % + thiếu 0x218** trên MGreen — đây là lỗi dữ liệu.
2. **Ưu tiên 2**: test với **pack có cell** để có SOC/SOH/cell thật (hiện toàn default).
3. **Ưu tiên 3**: bắt **raw 0x218** trên bộ VF3 để biết payload (DC_Charge input/req/relay).
4. **Bổ sung DBC 0x513** (NM) để giải mã trạng thái NM.
5. **Xin VF**: file S19 3 bộ + bản cập nhật gói cài đặt (có CANET/BMS).
6. **Hoàn tất R23 MỤC 4-8** (E-STOP nhấn, DWST5, A2, nhiệt, tháp).

---

## 5. CÂU HỎI CHO VF (bổ sung)

| # | Câu hỏi |
|---|---|
| 1 | SOC 102.3 % trên MGreen — firmware gửi all-ones hay lỗi? |
| 2 | SOH 2 % trên MGreen — do không cell hay lỗi? |
| 3 | Sys_STS 6 và 7 nghĩa là gì? (cùng điều kiện nhưng khác) |
| 4 | 0x513 NM byte1=0x10, byte3=0x20 nghĩa là gì? |
| 5 | BMS master ELE11007071AA báo cell 3200 mV khi không cell — có phải giá trị default? |
| 6 | Có cần test với pack có cell để đánh giá SOC/SOH không? |
