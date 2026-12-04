# R16 — Hồ sơ BMS VF3 (BẢN SỬA R17, ghi đè)

> NỘI BỘ Red-Blue. R17 §2 (thay cho bản R16 cũ — bản cũ sai 3 chỗ: RC, chu kỳ, giờ Sys_STS).
> Phương pháp: **giải mã khung** (bit theo DBC Motorola), chu kỳ = (cuối−đầu)/(n−1). Không dùng giờ đọc `EolTestInfoLog` làm giờ sự kiện BMS.
> FACT = đếm/giải mã từ collection; INF = suy luận.

## 1. Cấu trúc dữ liệu (FACT)
Mỗi document collection GUID: `CreateTime`, `CacheId`, `DeviceName`, `IsUds`, `FrameView{IsExtendedFrame, IsRemoteFrame, FrameId, Dlc, FrameData, TimeStamp=0, TimeStampCals="0.000000", IsReceive=true, Dir="Rx", CanDeviceIndex=null, IsCanFD=false, OrderNum=0}`. Chỉ **`Dir="Rx"`**; collection `ChanN_2` rỗng.

## 2. Bảng 28 ID (SỬA: chu kỳ thật + RC 0..14)
Chu kỳ = (khung cuối − khung đầu)/(n−1), làm tròn. Nguồn: 3 phiên PASS `2e39fefb`(13/08 ch1), `97ec2369`(21/05 ch2), `90f1d8a6`(26/08 ch4).

| ID | Tên DBC | Chu kỳ (ms) | DLC | CRC J1850 | RC |
|---|---|---|---|---|---|
| 0x125 | BMS_Discharge_0x125 | 20 | 8 | ✅ | 0..14 |
| 0x126 | BMS_AllowChargeCurr_0x126 | 20 | 8 | ✅ | 0..14 |
| 0x174 | BMS_CurMeas_0x174 | 20 | 8 | ✅ | 0..14 |
| 0x176 | BMS_HVMeas1_0x176 | 50 | 8 | ✅ | 0..14 |
| 0x177 | BMS_HVMeas2_0x177 | 50 | 8 | ✅ | 0..14 |
| 0x205 | BMS_VolMeas1_0x205 | 20 | 8 | ✅ | 0..14 |
| 0x206 | BMS_VolMeas2_0x206 | 20 | 8 | ✅ | 0..14 |
| 0x209 | BMS_PowerCont_0x209 | 20 | 8 | ✅ | 0..14 |
| 0x214 | BMS_Sts_0x214 | 50 | 8 | ✅ | 0..14 |
| 0x215 | BMS_Sts_0x215 | 50 | 8 | ✅ | 0..14 |
| 0x216 | BMS_ChgParamReq_0x216 | 50 | 8 | ✅ | 0..14 |
| 0x218 | BMS_DC_Charge_0x218 | 50 | 8 | ✅ | 0..14 |
| 0x225 | BMS_FaultMgr_0x225 | 100 | 8 | ✅ | 0..14 |
| 0x245 | BMS_CellTemp_0x245 | 20 | 8 | ✅ | 0..14 |
| 0x248 | BMS_VCU_THMReq_0x248 | 100 | 8 | ✅ | 0..14 |
| 0x249 | BMS_CoolntInletOutletTmp_0x249 | 100 | 8 | ✅ | 0..14 |
| 0x305 | BMS_Insulation_0x305 | 100 | 8 | ✅ | 0..14 |
| 0x330 | BMS_HistData_x330 | 100 | 8 | ✅ | 0..14 |
| 0x332 | BMS_PackInfo_0x332 | 100 | 8 | ✅ | 0..14 |
| 0x375 | BMS_Relay_0x375 | 50 | 8 | ✅ | 0..14 |
| 0x455 | BMS_ERROR_0x455 | 100 | 8 | ✅ | 0..14 |
| 0x493 | BMS_WarnMsg_0x493 | 1000 | 8 | ✅ | 0..14 |
| 0x513 | BMS_NM | ~640 | 8 | ❌ | (hằng) |
| 0x5E0 | Test1_BMS_CellVoltage_0x5E0 | 50 | 8 | ❌ | (hằng) |
| 0x5E1 | Test2_BMS_Temp_0x5E1 | 100 | 8 | ❌ | (hằng) |
| 0x5E2 | Test3_BMS_DTC_0x5E2 | 100 | 8 | ❌ | (hằng) |
| 0x5E3 | Test4_HVILvolt_0x5E3 | 100 | 8 | ❌ | (hằng) |
| 0x5E4 | BMS_QMMgr_0x5E4 | 100 | 8 | ✅ | 0..14 |

**⇒ 23/28 dùng CRC-8/SAE-J1850 (0x1D/0xFF/xorout) trên byte1..7; RC nibble thấp byte1 đếm 0..14 (không có 15). 5 ID không CRC (0x513, 0x5E0–0x5E3).**
(Thay cho R16 §2.1 ghi RC "0..5" và chu kỳ 16–124 ms.)

## 3. Dòng thời gian phiên PASS (FACT — 21/05 ch2, tính từ BMS+ Close)
| t (s) | Sự kiện |
|---|---|
| +0,19…0,31 | Khung đầu của 26 ID (0x493 ở +1,22; 0x513 ở +1,57) |
| +0,23 | Sys_STS=0, IGN=0, HVIL=0, HWCrash=0, HVOnOff=0 |
| +1,00 | Sys_STS=5 |
| +1,50 | KL15 Close (log) → Sys_STS=6 |
| **+1,60** | **IGN=1, Sys_STS=1** |
| +21,62 | StartCycleMessage (rest-bus) |
| +48,11 | HVOnOff=1 |
| +48,51 | HVOnOff=2, **Sys_STS=2** |
| +1599,66 | Sys_STS=4 |
| +1600,04 | Sys_STS=3, HVOnOff=0 |
| +1600,61 | Sys_STS=1 |
| +1601,62 | IGN=0, Sys_STS=5 |
| +1602,18 | Sys_STS=6 |
| +1602,58 | Khung cuối cùng |

**Sửa R16 §2.2**: BMS đạt Sys_STS=1 ở **+1,60 s sau BMS+ Close** (0,1 s sau KL15), **KHÔNG phải ~20 s** (số 20 s là giờ phần mềm ĐỌC biến trong log, không phải giờ BMS đổi).

## 4. 3 phiên PASS — cần bổ sung (CHƯA làm đủ)
Ngoài 21/05 ch2, còn 13/08 ch1 (`2e39fefb`, 1.000.981 khung) và 26/08 ch4 (`90f1d8a6`, 999.964 khung). **Chưa giải mã** dòng thời gian chi tiết + relay/HVLinkVol/HVPackVol/PackCur/Soc cho 2 phiên này (Q1). (Thay cho R16 §2.2 chỉ làm 1 phiên.)

## 5. Bảng nghĩa trạng thái (từ DBC `VAL_`) — CHƯA trích
`BMS_Sys_STS` (0..7) và `BMS_HVOnOff_STS` — cần đọc `VAL_` trong `D:\test\01-VF3_Power_CAN_Matrix_v4.1.1.1.dbc` (Q2).

## 6. Phiên FAIL có khung (16 phiên) — nhóm theo bước hỏng (một phần)
- Nhóm (a) hỏng "RelayControl (Power On) – Charging capacitor Close" — nhiều nhất.
- Nhóm (b) `[BMS_Sys_STS]==1 failed` với **Sys_STS=7** (12/08, 25/08).
- **CHƯA giải mã** giá trị thực + `BMS_ERR_LEV`/0x225/0x455 cho từng phiên (Q3).

## 7. BMS tắt — CHƯA làm
Sau IGN=0 (t=+1601,62) → khung cuối ở +1602,58 (**~0,96 s**). Cần xác định ID nào dừng trước (Q4).

## 8. Nơi ghi collection CAN — CHƯA tìm
Chuỗi đã biết: `ZCAN_Receive`/`ZCAN_ReceiveFD` (`Communication.decompiled.cs:10620/10634`) → `UDSService.CacheFrameOrUDS` + `OnCanFrameReceived`. Hàm ghi Mongo (`InsertOne/InsertMany` trên `CacheId`) **chưa tìm thấy** (Q5).
Hệ quả: "khung ở −571 s" (11/05) nhiều khả năng do **cache mở trước phiên** (INF), chưa chứng minh.

## Chưa biết / cần đo
| # | Câu hỏi | Cách làm |
|---|---|---|
| Q1 | Timeline 2 phiên 13/08 + 26/08 (relay/HVLink/SOC) | chạy script decode 0x215/0x375/0x176/0x177/0x174 |
| Q2 | Nghĩa Sys_STS 0..7, HVOnOff 0..2 | đọc `VAL_` trong VF3 DBC |
| Q3 | 16 phiên FAIL: giá trị thực lúc hỏng | decode + so `EolTestInfoLog` |
| Q4 | ID nào dừng trước khi tắt | truy vấn max(CreateTime) theo ID |
| Q5 | Code ghi collection CAN | grep `InsertOne\|InsertMany\|CacheId` trong `_sp-decompiled` |
