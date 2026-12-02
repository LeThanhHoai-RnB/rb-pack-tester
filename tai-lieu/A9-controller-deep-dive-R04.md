# A9 — BÁO CÁO ĐÀO SÂU BẬC 4 (R04) — BMS GB/T+PT · relay · tham số DC/DC — BẢN KHÉP

> NỘI BỘ Red-Blue. Lập 30/11/2026. Bổ sung 3 nhánh cuối (BMS, relay, tham số). Đây là bản khép toàn bộ đợt đào sâu 4 tầng.

---

## 1. GIAO THỨC BMS (battery_detect) — FACT

### 1.1 Hai lớp CAN tách biệt (quan trọng)
| Lớp | Bus | ID | Vai trò |
|---|---|---|---|
| **Charger handshake GB/T-PT** | CAN 29-bit J1939 | `0x18PF PSSA` | sạc DC chuẩn (battery_detect) |
| **Pack VF3 BMS** | **CAN-FD 11-bit** (500K/2M non-ISO) | **28 ID** (0x125/126/205/206/209/245/174…) | dữ liệu cell BMS — decode bằng DBC, KHÔNG trong binary |

→ **28 ID BMS KHÔNG nằm trong binary** (nạp data-driven từ `../conf/gb.bms`/`pt.bms`). E52 "không pack" đến từ việc MP157 **không thấy khung BMS/DBC này**, không phải GB/T.

### 1.2 BmsGb (GB/T 27930) — bảng ID + luồng
- Charger `SA=0x56`, BMS `0xF4`. Gửi: CHM `0x1826F456`, CRM `0x1801F456`, CTS `0x1807F456`, CML `0x1808F456`, CRO `0x100AF456`, CCS `0x1812F456`, CST `0x101AF456`, CSD `0x181DF456`, CEM `0x081FF456/0x1820F456/0x1822F456`.
- Nhận (BMS→charger): BCP `0x180656F4`, BRO `0x180956F4`, BCL `0x181056F4`, BCS `0x181156F4`, BST `0x181956F4`.
- **State machine**: `startChargeInit` (gửi CHM, chờ ≤500×10ms≈5s) → `shake_hands_stage` (CRM→BRM→CRM(AA)→BCP) → `config_stage` (CTS→CML→BRO→CRO) → `charging_stage` (BCL/BCS⇄CCS) → `charg_over_stage` (BST→CST→BSD→CSD).

### 1.3 BmsPt = biến thể GB/T (chính cho VF3)
- Charger addr **0xE5** (khác 0x56), BMS vẫn 0xF4 → ID `0x18PFF4E5`. Thay **CHM(0x26)** bằng **CFM `0x1034F4E5`** (PGN 0x34). "PT" khớp DBC `FY2025_CANCMX_D3.1_BMS_PT…`.

### 1.4 BmsFms = orchestrator (KHÔNG phải chuẩn thứ 3)
`BmsFms` mở 2 kênh CAN + 2 CanHandler, tạo **BmsGb + BmsPt**, chọn theo `bmsType` (1=Gb, 2=Pt), quản lý charging record.

### 1.5 Điều kiện vào sạc + timeout
- Start: `sysData[407]==2` + `sysData[316]==0` → gửi CHM, chờ BMS ≤5s → lỗi 3395 "启动超时".
- Config: nhiệt độ (bms vs max), cell voltage (cap 400), **cách điện `sysData[3140]==0xAA`**, nhận BRO → CRO → sạc.
- **BMS timeout = 4999 ms (~5s)** (`sampleThread` so ngưỡng 0x1387) — khớp E52 5s.

### 1.6 Gợi ý bms-sim (test E52)
Phát **28 ID CAN-FD 11-bit** (500K/2M non-ISO, lên **cả 2 bus H+L**, qua CANet 10.227.234.5/.6:4001-4004) với áp pack ~55V hợp lệ + HV_Sts + SOC + cell V/T, decode theo DBC `BMS_PT` + `VF3_Power_CAN_Matrix`; **gap < 5s**.

---

## 2. ÁNH XẠ RELAY — FACT

- **4 relay/kênh**: C1 (contactor HV+), R1 (precharge), BMS+ (cấp nguồn BMS), KL15 (đánh thức).
- **PCI-1734 DO (PC)**: CH1 DO0–3, CH2 DO8–11, CH3 DO16–19, CH4 DO24–27 = **20 relay** (16 + 4 đèn/còi).
- **0x050B DrycontactCmd** = `cmd + chNumber + chMap[] + DrycontactID + Action(0 đóng/1 mở)`; tủ: `setContControl` → `aux::ContData::control` → CAN → board aux.
- **Còn thiếu**: bảng số `DrycontactID ↔ (C1/R1/BMS+/KL15)` nằm trong `Instructions.ins` (không có trên máy; chỉ ở trạm thật / gói PLC).

---

## 3. THAM SỐ DC/DC + DBC + DCAC — FACT

- **149 tham số SETTING DC/DC** (`0x08608011`): index 7=电池电压, 8=充电电压, 9=充电电流, 17=工作模式, 18=设定值, **34=母线启动电压(500V)** (GUI 0-based là 33), 102/103=恒压类工步. Scale ×1000 (V/A/W) / ×10 (℃) / ×100 (Hz, mΩ).
- **[DCDC步骤] 115 mục** có lỗi đánh số (index 30 trùng, thiếu 39 → lệch −1 từ "脉冲下发完成").
- **DBC**: 15 file = 5 profile (MD5), 67 tín hiệu, factor 0.1/0.5/1.0/0.01/0.001.
- **DCAC** (`can_ac.cfg`): 37 tín hiệu + 27 alarm + 7 state + 36 tham số (khung `0x02E04011`).
- **custom.ini**: 64 mode × 4 × 8 step — toàn bộ **factory default** (chưa lập trình).

---

## 4. TỔNG KẾT ĐỢT ĐÀO SÂU (4 tầng, 11 nhánh reverse-engineering)

| Tầng | Đã chốt |
|---|---|
| **E52** | timeout **5s**, gate **BMS/DBC offline + relay + brownout** (`libmodbus.so BtProcess`); tên "工步启动超时"/168 ở màn DWIN |
| **Giao thức** | Sinexcel (`EF×8…EE EE`) + CAN J1939 DC/DC (149 tham số) + Modbus RTU AC/DC + **BMS GB/T-PT** (bảng ID đầy đủ) + CAN-FD 28 ID (DBC) |
| **Relay** | PCI-1734 DO (C1/R1/BMS+/KL15) + 0x050B DrycontactCmd |
| **Firmware** | DC/DC = TI **F2837xD** (EMA+scale+clamp, PWM, CAN mailbox); G4 = V10431; M4 = CH-D7 bridge; AC/DC = đang chờ dump vật lý |

**Việc còn mở duy nhất:** firmware **AC/DC M114** (chờ ảnh + dump XDS110) · nội dung `gb.bms`/`pt.bms` + `Instructions.ins` (trên tủ thật) · firmware màn DWIN (bỏ qua).

---

*Hết R04 — bản khép đợt đào sâu. Bộ báo cáo: R01 (kiến trúc) · R02 (E52+giao thức+firmware) · R03 (CAN DC/DC+module phụ+C28x) · R04 (BMS+relay+tham số). Giữ nội bộ.*
