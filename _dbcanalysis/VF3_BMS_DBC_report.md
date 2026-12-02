# VinFast VF3 — BMS DBC Decode (phục vụ bms-sim / test E52 A9)

Nguồn: `01-VF3_Power_CAN_Matrix_v4.1.1.1.dbc` (VF3_Power, 99 msg) và `19_BA_CAN_Matrix_V11.2.1.dbc` (BA, 56 msg).
Bus: CAN-FD 500K arb / 2M data, non-ISO. Byte order tất cả **Motorola (big-endian)**, hầu hết unsigned (`@0+`).

---

## 1. Toàn bộ BMS broadcast (28 msg) + 2 diag — VF3_Power

| ID (dec) | Hex | Tên message | Cycle | #sig |
|---|---|---|---|---|
| 293 | 0x125 | BMS_Discharge | 20ms | 4 |
| 294 | 0x126 | BMS_AllowChargeCurr | 20ms | 4 |
| 372 | 0x174 | BMS_CurMeas | 20ms | 3 |
| 374 | 0x176 | BMS_HVMeas1 | 50ms | 4 |
| 375 | 0x177 | BMS_HVMeas2 | 50ms | 4 |
| 517 | 0x205 | BMS_VolMeas1 | 20ms | 6 |
| 518 | 0x206 | BMS_VolMeas2 | 20ms | 3 |
| 521 | 0x209 | BMS_PowerCont | 20ms | 6 |
| 532 | 0x214 | BMS_Sts (Display SOC) | 50ms | 3 |
| 533 | 0x215 | BMS_Sts (trạng thái chính) | 50ms | 15 |
| 534 | 0x216 | BMS_ChgParamReq | 50ms | 5 |
| 536 | 0x218 | BMS_DC_Charge | 50ms | 5 |
| 549 | 0x225 | BMS_FaultMgr (64 cờ lỗi) | 100ms | 54 |
| 581 | 0x245 | BMS_CellTemp | 20ms | 8 |
| 584 | 0x248 | BMS_VCU_THMReq (nhiệt) | 100ms | 7 |
| 585 | 0x249 | BMS_CoolntInletOutletTmp | 100ms | 4 |
| 773 | 0x305 | BMS_Insulation | 100ms | 4 |
| 816 | 0x330 | BMS_HistData | 100ms | 3 |
| 818 | 0x332 | BMS_PackInfo (CNom/PackTemp) | 100ms | 4 |
| 885 | 0x375 | BMS_Relay | 50ms | 8 |
| 1109 | 0x455 | BMS_ERROR (DTC) | 100ms | 14 |
| 1171 | 0x493 | BMS_WarnMsg | 1000ms | 17 |
| 1299 | 0x513 | BMS_NM (network mgmt) | 640ms | 8 |
| 1504 | 0x5E0 | Test1_BMS_CellVoltage (raw 3 cell/frame) | 50ms | 5 |
| 1505 | 0x5E1 | Test2_BMS_Temp (raw 7 temp/frame) | 100ms | 8 |
| 1506 | 0x5E2 | Test3_BMS_DTC | 100ms | 4 |
| 1507 | 0x5E3 | Test4_HVILvolt | 100ms | 11 |
| 1508 | 0x5E4 | BMS_QMMgr | 100ms | 14 |
| 1555 | 0x613 | BMS_DiagResp (diagnostic, on-demand) | 0 | 8 |
| 1683 | 0x693 | BMS_DiagReq (diagnostic, on-demand) | 0 | 8 |

> 28 msg broadcast hoạt động + 2 diag (0x613/0x693) = 30 msg tx BMS. 15 ID "đã biết" nằm trong nhóm nhanh/chậm quan trọng nhất.

---

## 2. Chi tiết 15 ID then chốt (startbit|len @m+ , factor, offset, [min|max], unit)

Quy ước byte cho mọi message: **Byte0 = Checksum**, **Byte1[7:4] = Rolling Counter (0–14, 15=invalid)**.

### Nhóm NHANH (20ms)
| Msg | Signal | start|len | factor | offset | min–max | unit | ghi chú |
|---|---|---|---|---|---|---|---|
| 0x125 Discharge | BMS_AllowDischgCurr | 23\|16 | 0.1 | 0 | 0–1500 | A | 65535=invalid |
| | BMS_AllowDischgCurrPeak | 39\|16 | 0.1 | 0 | 0–1500 | A | |
| 0x126 AllowCharge | BMS_AllowChgCurr | 23\|16 | 0.1 | 0 | 0–1500 | A | giới hạn dòng sạc BMS cho phép |
| | BMS_AllowChgCurrPeak | 39\|16 | 0.1 | 0 | 0–1500 | A | |
| 0x174 CurMeas | **BMS_PackCur_MEAS** | 23\|16 | 0.1 | **−3276.8** | −3276.8–3276.7 | A | DÒNG PACK (signed nhờ offset) |
| 0x205 VolMeas1 | BMS_CellNumMinCellVol | 23\|8 | 1 | 0 | 0–255 | – | |
| | BMS_CellNumMaxCellVol | 31\|8 | 1 | 0 | 0–255 | – | |
| | **BMS_MinCellVol** | 36\|13 | 0.001 | 0 | 0–6 | V | cell thấp nhất |
| | **BMS_MaxCellVol** | 52\|13 | 0.001 | 0 | 0–6 | V | cell cao nhất |
| 0x206 VolMeas2 | BMS_MaxMinDiffCellVol | 20\|13 | 0.001 | 0 | 0–2 | V | chênh lệch max–min |
| 0x209 PowerCont | BMS_MaxDischgPwr_ALW | 23\|12 | 0.1 | 0 | 0–400 | kW | |
| | BMS_MaxChgPwr_ALW | 27\|12 | 0.1 | 0 | 0–400 | kW | |
| | BMS_MaxDischgPwr_Peak | 47\|12 | 0.2 | 0 | 0–800 | kW | |
| | BMS_MaxChgPwr_Peak | 51\|12 | 0.2 | 0 | 0–800 | kW | |
| 0x245 CellTemp | BMS_ProbeNumMaxCellTemp | 21\|6 | 1 | 0 | 0–63 | – | |
| | **BMS_MinCellTemp** | 31\|8 | 1 | −40 | −40–215 | °C | temp thấp nhất |
| | BMS_ProbeNumMinCellTemp | 37\|6 | 1 | 0 | 0–63 | – | |
| | **BMS_PackTemp** | 47\|8 | 1 | −40 | −40–215 | °C | temp pack |
| | **BMS_MaxCellTemp** | 55\|8 | 1 | −40 | −40–215 | °C | temp cao nhất |
| | BMS_MaxMinDiffCellTemp | 63\|8 | 1 | −40 | −40–215 | °C | |

### Nhóm CHẬM (50ms)
| Msg | Signal | start|len | factor | offset | min–max | unit | ghi chú |
|---|---|---|---|---|---|---|---|
| 0x176 HVMeas1 | **BMS_HVPackVol_MEAS** | 23\|16 | 0.1 | 0 | 0–800 | V | **ÁP PACK TỔNG** |
| | BMS_HVLinkVol_MEAS | 39\|16 | 0.1 | 0 | 0–800 | V | áp DC-link |
| 0x177 HVMeas2 | BMS_HVBusVol_MEAS | 23\|16 | 0.1 | 0 | 0–800 | V | áp bus HV |
| | BMS_HVFuseVol_MEAS | 39\|16 | 0.1 | 0 | 0–800 | V | áp sau cầu chì |
| 0x214 Sts | BMS_Display_SOC | 21\|10 | 0.1 | 0 | 0–100 | % | SOC hiển thị (1023=invalid) |
| 0x215 Sts (chính) | BMS_BatBalance_ERR | 12\|1 | 1 | 0 | 0/1 | – | 0=Error, 1=normal |
| | BMS_Balance_STS | 13\|1 | 1 | 0 | 0/1 | – | 0=inactive, 1=active |
| | BMS_IGN_Sts | 14\|1 | 1 | 0 | 0/1 | – | 0=OFF, 1=ON |
| | BMS_HWCrash_Sts | 15\|1 | 1 | 0 | 0/1 | – | 0=No crash, 1=Crash |
| | BMS_HVIL_STS | 17\|2 | 1 | 0 | 0–3 | – | 0=Closed,1=Open,2=out of range |
| | BMS_HVOnOff_STS | 19\|2 | 1 | 0 | 0–3 | – | 0=HV Off,1=Precharge,2=HV On,3=Fail |
| | BMS_ERR_LEV | 23\|4 | 1 | 0 | 0–15 | – | 0=No error … 7=locked |
| | **BMS_SocActual_EST** | 25\|10 | 0.1 | 0 | 0–100 | % | **SOC thực** |
| | BMS_Sys_STS | 29\|4 | 1 | 0 | 0–15 | – | xem enum |
| | BMS_ISU_Status | 31\|2 | 1 | 0 | 0–3 | – | cách điện 0=normal |
| | BMS_SOH | 47\|8 | 0.5 | 0 | 0–100 | % | |
| | BMS_SOE | 55\|8 | 0.5 | 0 | 0–100 | % | |
| | **BMS_HV_Sts** | 63\|8 | 1 | 0 | 0–255 | – | **0=HV Off,1=Precharge,2=HV ON,3=DC Charging,4=AC Charging** |
| 0x216 ChgParamReq | BMS_RemainChargeTime | 21\|14 | 1 | 0 | 0–16383 | min | 16383=invalid |
| | BMS_ChgVoltage_REQ | 37\|14 | 0.1 | 0 | 0–800 | V | áp sạc yêu cầu |
| | BMS_ChgCurrent_REQ | 55\|16 | 0.1 | 0 | 0–1500 | A | dòng sạc yêu cầu |
| 0x218 DC_Charge | BMS_DC_Charge_input | 16\|1 | 1 | 0 | 0/1 | – | 0=invalid,1=Valid |
| | BMS_DC_Charge_Req | 20\|1 | 1 | 0 | 0/1 | – | 0=invalid,1=Valid |
| | BMS_DC_ChargeRelay_Sts | 23\|3 | 1 | 0 | 0–4 | – | 0=resv,1=open,2=closed,3=stuck closed,4=stuck open |
| 0x375 Relay | BMS_PreChgRelay_ERR | 12\|1 | 1 | 0 | 0/1 | – | 0=error,1=normal |
| | BMS_TotalNegRelay_ERR | 13\|1 | 1 | 0 | 0/1 | – | |
| | BMS_MainPosRelay_ERR | 14\|1 | 1 | 0 | 0/1 | – | |
| | **BMS_MainPosRelay_STS** | 18\|3 | 1 | 0 | 0–4 | – | **C1 (main+)**: 1=open,2=closed |
| | **BMS_PreChgRelay_STS** | 21\|3 | 1 | 0 | 0–4 | – | **precharge**: 1=open,2=closed |
| | **BMS_TotalNegRelay_STS** | 26\|3 | 1 | 0 | 0–4 | – | **total−**: 1=open,2=closed |
| 0x5E0 CellVoltage (raw) | BMS_Voltage_FrameNumber | 7\|8 | 1 | 0 | 0–255 | – | số frame (index) |
| | BMS_Voltage_Value1 | 15\|16 | 1 | 0 | 0–5000 | mV | raw cell voltage |
| | BMS_Voltage_Value2 | 31\|16 | 1 | 0 | 0–5000 | mV | |
| | BMS_Voltage_Value3 | 47\|16 | 1 | 0 | 0–5000 | mV | |
| | softwore_version | 63\|8 | 1 | 0 | 0/1 | – | 1=valid |

### Enums trạng thái (VAL_)
- **BMS_Sys_STS**: 0=Init/power-on self-check → 1=Self-check passes, can be HV → 2=Successful HV Power Up → 3=Successful Power Down of HV → 4=Power Down process → 5=Successful Power Down → 6=BCU Sleep → 7=Failure, unable to operate → 8=Invalid.
- **BMS_HVOnOff_STS**: 0=HV Off, 1=Precharge, 2=HV On, 3=Fail to HV on.
- **BMS_HV_Sts**: 0=HV Off, 1=Precharge, 2=HV ON, 3=DC Charging, 4=AC Charging.
- **BMS_ERR_LEV**: 0=No error, 1=Warning, 2=Limp Home, 3=Power down w/o FTTI, 4=Delayed power down w/ FTTI, 5=Emergency off, 6=Fault needs shutdown+wakeup, 7=Battery locked.
- **Relay STS (3 bit)**: 0=reserved, 1=open, 2=closed, 3=stuck closed, 4=stuck open.

---

## 3. Nhóm nhanh / chậm (theo DBC `GenMsgCycleTime`)

| Nhóm | Cycle | ID |
|---|---|---|
| **Nhanh** | **20 ms** | 0x125, 0x126, 0x174, 0x205, 0x206, 0x209, 0x245 |
| **Chậm** | **50 ms** | 0x176, 0x177, 0x214, 0x215, 0x216, 0x218, 0x375, 0x5E0 |
| Chậm hơn | 100/200/640/1000 ms | 0x225, 0x248, 0x249, 0x305, 0x330, 0x332, 0x455, 0x493, 0x513, 0x5E1, 0x5E2, 0x5E3, 0x5E4 |

> Ghi chú: DBC ghi 20 ms cho nhóm "nhanh" (bạn nói ~10 ms — có thể firmware thực tế phát 10 ms; dùng 10–20 ms đều ổn, quan trọng là ≤ deadline timeout của trạm).

---

## 4. Khác biệt VF3_Power vs BA

| Hạng mục | VF3_Power (chính) | BA (battery/charge) |
|---|---|---|
| Số message | 99 | 56 |
| 0x218 BMS_DC_Charge | **CÓ** | **KHÔNG** |
| 0x5E0 raw cell voltage | **CÓ** | **KHÔNG** |
| 0x332 BMS_PackInfo | CÓ | KHÔNG |
| 0x125/0x126/0x206 | chỉ checksum+RC | **thêm SECCAN_* (Secure CAN / E2E MAC) ở 63\|8** |
| 0x174 CurMeas | Checksum/RC tên chuẩn | đổi tên CHSKM_/ALV_, **thêm BMS_StartOfMeasument_STS** (15\|1) |
| 0x214 Display_SOC | 50 ms | **100 ms** |
| QMMgr | 0x5E4 | 0x226 (khác ID + thêm CDEM_ErrDisp) |
| Sensor (áp suất/độ ẩm) | KHÔNG | 0x307, 0x309 (tx=Sensor) |
| Đơn vị 0x209 | "KW"/"kw" | "kW" (cosmetic) |
| BMS_ERR_LEV max | 15 | 7 (cosmetic) |

→ File **VF3_Power là file chính** để build bms-sim (đủ 0x218 + 0x5E0). BA là bản rút gọn dùng cho mạng sạc/battery, có thêm lớp E2E SECCAN.

---

## 5. Gợi ý cụ thể cho bms-sim (BMS "online" hợp lệ để test E52 trên trạm A9)

### 5.1 ID bắt buộc phát (DC charging path)
| Ưu tiên | ID | Vai trò với trạm |
|---|---|---|
| Bắt buộc | **0x215** | trạng thái HV + SOC + ERR — trạm dùng để đánh giá BMS hợp lệ |
| Bắt buộc | **0x176 / 0x177** | áp pack/bus/fuse |
| Bắt buộc | **0x126** | dòng sạc BMS cho phép (giới hạn) |
| Bắt buộc | **0x216** | yêu cầu áp/dòng sạc + thời gian còn lại |
| Bắt buộc | **0x218** | DC charge input/req + relay DC charge |
| Bắt buộc | **0x375** | relay C1/precharge/total− |
| Bắt buộc | **0x174** | dòng pack |
| Khuyến nghị | 0x205/0x206/0x245 | cell vol/temp (trạm có thể check plausibility) |
| Khuyến nghị | 0x125, 0x209 | allow discharge + công suất giới hạn |

### 5.2 Giá trị "online" gợi ý (VD pack LFP VF3 ~ 30 kWh, ~340–350 V)
- **0x215**: HV_Sts=**3 (DC Charging)** khi đang sạc (hoặc 2=HV ON khi standby); HVOnOff=**2**; Sys_STS=**2** (HV Power Up OK) hoặc 1; ERR_LEV=**0**; HVIL=**0** (closed); IGN=**1**; HWCrash=**0**; BatBalance_ERR=**1**; SocActual_EST theo SOC mong muốn (VD 50.0% → raw **500**); SOH raw 196 (=98%); SOE raw 100 (=50%); RC tăng 0–14.
- **0x176**: HVPackVol_MEAS ≈ áp pack thật (VD 345.0 V → raw **3450**), HVLinkVol tương tự.
- **0x126**: BMS_AllowChgCurr = dòng sạc cho phép (VD 100 A → raw **1000**), Peak lớn hơn.
- **0x216**: ChgVoltage_REQ ≈ áp sạc mục tiêu (VD 390 V → raw 3900); ChgCurrent_REQ ≈ dòng yêu cầu (VD 100 A → raw 1000); RemainChargeTime hợp lý.
- **0x174**: PackCur_MEAS = dòng thực đo (0 A → raw **32768**; +10 A → raw 32868). Công thức: `raw = (I + 3276.8)/0.1`.
- **0x375**: MainPosRelay_STS=**2** (closed), PreChgRelay_STS=**1** (open, sau precharge), TotalNegRelay_STS=**2** (closed); các *_ERR=**1** (normal).
- **0x218**: DC_Charge_input=**1**, DC_Charge_Req=**1**, DC_ChargeRelay_Sts=**2** (closed).
- **0x205/0x245**: MaxCellVol/MinCellVol ≈ 3.2–3.4 V (raw 3200–3400); Max/MinCellTemp ≈ 25 °C (raw **65** = 25+40).

### 5.3 Checksum & Rolling Counter (RỦI RO CHÍNH)
- Mọi message có **Checksum ở Byte0 (8 bit)** + **Rolling Counter ở Byte1[7:4] (0–14, 15=invalid)**.
- **Thuật toán checksum KHÔNG nằm trong DBC** (do firmware cài đặt). Trước khi trạm "tin" BMS, cần reverse-engineer từ binary (thường là XOR các byte 1–7, hoặc sum-8-bit, hoặc CRC8). Nếu sai → trạm có thể coi message invalid (và chính là nguồn gây E52 khi BMS thật lỗi).
- Đề xuất: dò trong `controller-dump/_analysis` chuỗi liên quan "checksum/crc" hoặc bắt log CAN thật để khớp byte0 với nội dung 7 byte còn lại.

### 5.4 Byte-layout mẫu (Motorola/big-endian) — đã verify start bit
- **0x215** (8 byte): `B0=Checksum; B1=(RC<<4)|(BatBalance_ERR<<3)|(Balance_STS<<2)|(IGN<<1)|HWCrash; B2=(ERR_LEV<<4)|(HVOnOff<<2)|HVIL; B3=(ISU<<6)|(Sys_STS<<2)|(SocActual>>8); B4=SocActual&0xFF; B5=SOH; B6=SOE; B7=HV_Sts`.
  - VD "DC charging 50%": `B1=0x0A` (RC0, BatBalErr1, IGN1), `B2=0x08` (HVOnOff=2), `B3=0x09` (Sys_STS=2, SOC hi=1), `B4=0xF4` (SOC lo=244 → raw 500), `B5=0xC4`(SOH98), `B6=0x64`(SOE50), `B7=0x03`(HV_Sts=DC Charging). (Byte0 = checksum theo thuật toán firmware.)
- **0x176**: `B0=Checksum; B1=RC<<4; B2:B3=HVPackVol (big-endian); B4:B5=HVLinkVol; B6:B7=0`.
- **0x174**: `B0=Checksum; B1=RC<<4; B2:B3=PackCur (big-endian); B4:B7=0`.
