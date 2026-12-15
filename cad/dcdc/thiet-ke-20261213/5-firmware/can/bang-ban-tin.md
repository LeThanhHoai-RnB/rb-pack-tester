# Bảng bản tin CAN của kênh DC→DC (giao thức v1) — ĐỀ XUẤT, chờ anh Hoài duyệt

Tự sinh bởi `gen_dbc.py` — không sửa tay. Mã C tương ứng: `src/core/dcd_can.c`; test đối chiếu: `test/test_can.py`.

- CAN chuẩn 11 bit, 8 byte, Intel (byte thấp trước), 500 kbit/s, **chung đường với mô-đun AC→DC**.
- ID = gốc + m, với m = địa chỉ kênh 1…15 (công tắc DIP; m = 0 không hợp lệ: báo lỗi, không phát). Gốc = gốc của AC→DC + 0x10 nên không trùng AC→DC (gốc + n).
- Kênh **nghe** trực tiếp (không phát) ba bản tin của mọi mô-đun AC→DC: `Status` 0x180 + n (`Ready`, `PAvail`), `MeasDC` 0x280 + n (`Vbus`), `Diag` 0x700 + n (`SlewLimit`, `FfLost`).
- Không dùng ID hay tên tín hiệu của hãng nào khác.

| Bản tin | ID | Chiều | Chu kỳ | Nội dung |
|---|---|---|---|---|
| `RB_DCDC_Cmd` | 0x110 + m | trạm → kênh | 20 ms | Lệnh của trạm. Mất hoặc AliveCounter đứng yên > 200 ms khi đang nối pack → hạ dòng về 0, khoá xung, mở KP, lỗi CAN_TIMEOUT. |
| `RB_DCDC_Status` | 0x190 + m | kênh → trạm | 50 ms | Trạng thái kênh. |
| `RB_DCDC_Meas` | 0x210 + m | kênh → trạm | 20 ms | Số đo chính. PBus là số đối chiếu cho cảm biến dòng DC của AC→DC (D-10). |
| `RB_DCDC_Meas2` | 0x290 + m | kênh → trạm | 100 ms | Số đo phụ. |
| `RB_DCDC_MeasAux` | 0x310 + m | kênh → trạm | 500 ms | Nhiệt độ, quạt. |
| `RB_DCDC_Fault` | 0x390 + m | kênh → trạm | 200 ms | Lỗi và cảnh báo. Gửi ngay khi có thay đổi. |
| `RB_DCDC_Lim` | 0x410 + m | trạm → kênh | 100 ms | Ngưỡng theo pack đang test (trạm đặt từ hồ sơ pack / BMS). Đang nối pack: chỉ nhận giá trị chặt hơn. Mất > 1 s: giữ ngưỡng cuối + cảnh báo. |
| `RB_DCDC_Energy` | 0x490 + m | kênh → trạm | 100 ms | Ah và kWh tích luỹ từ lần xoá gần nhất (bão hoà ở 655,35). |
| `RB_DCDC_Info` | 0x510 + m | kênh → trạm | 1000 ms | Phiên bản và định mức. |
| `RB_DCDC_Diag` | 0x710 + m | kênh → trạm | 100 ms | Chẩn đoán. Gửi ngay khi SlewLimit đổi. |
| `RB_DCDC_ParReq` | 0x590 + m | — | — | Để dành: trạm → kênh: đọc / ghi / lưu tham số (CHƯA làm) |
| `RB_DCDC_ParRsp` | 0x610 + m | — | — | Để dành: kênh → trạm (CHƯA làm) |

## RB_DCDC_Cmd (0x110 + m, 20 ms)

Lệnh của trạm. Mất hoặc AliveCounter đứng yên > 200 ms khi đang nối pack → hạ dòng về 0, khoá xung, mở KP, lỗi CAN_TIMEOUT.

| Tín hiệu | Bit đầu | Số bit | Dấu | Hệ số | Lệch | Đơn vị | Ghi chú |
|---|---|---|---|---|---|---|---|
| Run | 0 | 1 | không | 1 | 0 |  | 1 = nạp mềm tụ vào, đóng KB; 0 = dừng hẳn, mở KB |
| FaultReset | 1 | 1 | không | 1 | 0 |  | sườn lên, chỉ nhận khi Run = 0 |
| Connect | 2 | 1 | không | 1 | 0 |  | 1 = nối pack (đóng KP−, KP+) |
| PrechgMode | 3 | 1 | không | 1 | 0 |  | 0 = mô-đun tự khớp áp rồi đóng; 1 = pack tự tiền nạp (đóng ở 0 V) |
| Mode | 4 | 3 | không | 1 | 0 |  | 0 = nghỉ (khoá xung). Mọi giới hạn I / V / P luôn hiệu lực ở cả 3 chế độ — 0 = IDLE, 1 = CC, 2 = CV, 3 = CP |
| EnergyClr | 7 | 1 | không | 1 | 0 |  | sườn lên: xoá bộ đếm Ah / kWh |
| AliveCounter | 8 | 4 | không | 1 | 0 |  | trạm tăng mỗi khung |
| ISet | 16 | 16 | có | 0.01 | 0 | A | dương = sạc. CC / CV: dòng đích; CP: trần |dòng| (0 = không giới hạn thêm) |
| VSet | 32 | 16 | không | 0.1 | 0 | V | áp đích CV của chiều đang chạy (0 = chỉ dùng cửa sổ Lim) |
| PSet | 48 | 16 | có | 0.01 | 0 | kW | CP: công suất đích có dấu; CC / CV: trần |công suất| (0 = định mức) |

## RB_DCDC_Status (0x190 + m, 50 ms)

Trạng thái kênh.

| Tín hiệu | Bit đầu | Số bit | Dấu | Hệ số | Lệch | Đơn vị | Ghi chú |
|---|---|---|---|---|---|---|---|
| State | 0 | 4 | không | 1 | 0 |  | 0 = INIT, 1 = STANDBY, 2 = PRECHG_BUS, 3 = STANDBY_BUS, 4 = PRECHG_PACK, 5 = CONNECTED, 6 = RUN, 7 = STOPPING, 8 = DISCONNECT, 9 = DISCHARGE, 10 = FAULT |
| AliveCounter | 4 | 4 | không | 1 | 0 |  |  |
| Ready | 8 | 1 | không | 1 | 0 |  | 1 = đang RUN, nhận lệnh dòng |
| PwmOn | 9 | 1 | không | 1 | 0 |  |  |
| EpoOk | 10 | 1 | không | 1 | 0 |  |  |
| HwTrip | 11 | 1 | không | 1 | 0 |  |  |
| Derating | 12 | 1 | không | 1 | 0 |  | đang giảm theo nhiệt hoặc theo áp bus |
| SlewLow | 13 | 1 | không | 1 | 0 |  | 1 = đang dùng dốc thấp hơn 10 MW/s |
| LimValid | 14 | 1 | không | 1 | 0 |  | đã nhận bản tin Lim |
| BusReady | 15 | 1 | không | 1 | 0 |  | bus đủ áp và có mô-đun AC→DC Ready |
| LimCV | 16 | 1 | không | 1 | 0 |  | khâu đang giới hạn: áp |
| LimCP | 17 | 1 | không | 1 | 0 |  | công suất |
| LimI | 18 | 1 | không | 1 | 0 |  | dòng (Lim / định mức / nhiệt / áp bus) |
| LimSlew | 19 | 1 | không | 1 | 0 |  | dốc công suất |
| LimBus | 20 | 1 | không | 1 | 0 |  | dự trữ |
| LimZero | 21 | 1 | không | 1 | 0 |  | đang ép về 0 |
| LimTemp | 22 | 1 | không | 1 | 0 |  | giảm theo nhiệt hoặc mất quạt |
| Lockout | 23 | 1 | không | 1 | 0 |  | 1 = có lỗi cấm chạy lại (dính tiếp điểm / dòng không tắt): FaultReset không xoá, phải tắt nguồn điều khiển sau khi sửa |
| KbCmd | 24 | 1 | không | 1 | 0 |  |  |
| KbpCmd | 25 | 1 | không | 1 | 0 |  |  |
| KpPosCmd | 26 | 1 | không | 1 | 0 |  |  |
| KpNegCmd | 27 | 1 | không | 1 | 0 |  |  |
| KbAux | 28 | 1 | không | 1 | 0 |  |  |
| KpPosAux | 29 | 1 | không | 1 | 0 |  |  |
| KpNegAux | 30 | 1 | không | 1 | 0 |  |  |
| FirstFault | 32 | 8 | không | 1 | 0 |  | mã lỗi đầu tiên — xem bảng mã lỗi |
| Addr | 40 | 4 | không | 1 | 0 |  |  |
| ModeAct | 44 | 3 | không | 1 | 0 |  | 0 = IDLE, 1 = CC, 2 = CV, 3 = CP |
| PAvail | 48 | 16 | không | 0.01 | 0 | kW | công suất khả dụng sau giảm theo nhiệt |

## RB_DCDC_Meas (0x210 + m, 20 ms)

Số đo chính. PBus là số đối chiếu cho cảm biến dòng DC của AC→DC (D-10).

| Tín hiệu | Bit đầu | Số bit | Dấu | Hệ số | Lệch | Đơn vị | Ghi chú |
|---|---|---|---|---|---|---|---|
| VPack | 0 | 16 | có | 0.1 | 0 | V | áp tại cọc pack (phía pack của KP), có dấu |
| IPack | 16 | 16 | có | 0.01 | 0 | A | dương = sạc |
| VBus | 32 | 16 | không | 0.1 | 0 | V | áp tụ vào (sau KB) |
| PBus | 48 | 16 | có | 0.01 | 0 | kW | công suất lấy từ bus, dương = sạc pack |

## RB_DCDC_Meas2 (0x290 + m, 100 ms)

Số đo phụ.

| Tín hiệu | Bit đầu | Số bit | Dấu | Hệ số | Lệch | Đơn vị | Ghi chú |
|---|---|---|---|---|---|---|---|
| VOut | 0 | 16 | không | 0.1 | 0 | V | áp tụ ra (phía bộ biến đổi của KP) |
| VBusIn | 16 | 16 | không | 0.1 | 0 | V | áp bus trước KB (kênh đo riêng, hoặc số AC→DC báo) |
| IL1 | 32 | 8 | có | 2 | 0 | A | dòng cuộn cảm LA, 2 A / bước (±254 A) |
| IL2 | 40 | 8 | có | 2 | 0 | A | dòng cuộn cảm LB |
| IL3 | 48 | 8 | có | 2 | 0 | A | dự trữ |
| IL4 | 56 | 8 | có | 2 | 0 | A | dự trữ |

## RB_DCDC_MeasAux (0x310 + m, 500 ms)

Nhiệt độ, quạt.

| Tín hiệu | Bit đầu | Số bit | Dấu | Hệ số | Lệch | Đơn vị | Ghi chú |
|---|---|---|---|---|---|---|---|
| T1 | 0 | 8 | không | 1 | -40 | degC |  |
| T2 | 8 | 8 | không | 1 | -40 | degC |  |
| T3 | 16 | 8 | không | 1 | -40 | degC |  |
| TMax | 24 | 8 | không | 1 | -40 | degC |  |
| FanDuty | 32 | 8 | không | 1 | 0 | % |  |
| FanRpm | 40 | 16 | không | 1 | 0 | rpm |  |

## RB_DCDC_Fault (0x390 + m, 200 ms)

Lỗi và cảnh báo. Gửi ngay khi có thay đổi.

| Tín hiệu | Bit đầu | Số bit | Dấu | Hệ số | Lệch | Đơn vị | Ghi chú |
|---|---|---|---|---|---|---|---|
| FaultBits | 0 | 32 | không | 1 | 0 |  | bit n = mã lỗi n; gồm cả lỗi không khẩn cấp đang hạ dòng theo dốc (chưa khoá xung) |
| WarnBits | 32 | 16 | không | 1 | 0 |  | bit n = cảnh báo n |
| FaultCount | 48 | 8 | không | 1 | 0 |  |  |
| StateAtFault | 56 | 8 | không | 1 | 0 |  | 0 = INIT, 1 = STANDBY, 2 = PRECHG_BUS, 3 = STANDBY_BUS, 4 = PRECHG_PACK, 5 = CONNECTED, 6 = RUN, 7 = STOPPING, 8 = DISCONNECT, 9 = DISCHARGE, 10 = FAULT |

## RB_DCDC_Lim (0x410 + m, 100 ms)

Ngưỡng theo pack đang test (trạm đặt từ hồ sơ pack / BMS). Đang nối pack: chỉ nhận giá trị chặt hơn. Mất > 1 s: giữ ngưỡng cuối + cảnh báo.

| Tín hiệu | Bit đầu | Số bit | Dấu | Hệ số | Lệch | Đơn vị | Ghi chú |
|---|---|---|---|---|---|---|---|
| VMax | 0 | 16 | không | 0.1 | 0 | V |  |
| VMin | 16 | 16 | không | 0.1 | 0 | V |  |
| IChgMax | 32 | 16 | không | 0.1 | 0 | A |  |
| IDisMax | 48 | 16 | không | 0.1 | 0 | A |  |

## RB_DCDC_Energy (0x490 + m, 100 ms)

Ah và kWh tích luỹ từ lần xoá gần nhất (bão hoà ở 655,35).

| Tín hiệu | Bit đầu | Số bit | Dấu | Hệ số | Lệch | Đơn vị | Ghi chú |
|---|---|---|---|---|---|---|---|
| AhChg | 0 | 16 | không | 0.01 | 0 | Ah |  |
| AhDis | 16 | 16 | không | 0.01 | 0 | Ah |  |
| KWhChg | 32 | 16 | không | 0.01 | 0 | kWh |  |
| KWhDis | 48 | 16 | không | 0.01 | 0 | kWh |  |

## RB_DCDC_Info (0x510 + m, 1000 ms)

Phiên bản và định mức.

| Tín hiệu | Bit đầu | Số bit | Dấu | Hệ số | Lệch | Đơn vị | Ghi chú |
|---|---|---|---|---|---|---|---|
| FwMajor | 0 | 8 | không | 1 | 0 |  |  |
| FwMinor | 8 | 8 | không | 1 | 0 |  |  |
| ProtoVer | 16 | 8 | không | 1 | 0 |  |  |
| NPh | 24 | 4 | không | 1 | 0 |  | số cuộn cảm |
| Topo | 28 | 4 | không | 1 | 0 |  | 0 = PAR, 1 = STK |
| IRated | 32 | 16 | không | 0.1 | 0 | A |  |
| PRated | 48 | 8 | không | 1 | 0 | kW |  |
| VPackMax | 56 | 8 | không | 10 | 0 | V |  |

## RB_DCDC_Diag (0x710 + m, 100 ms)

Chẩn đoán. Gửi ngay khi SlewLimit đổi.

| Tín hiệu | Bit đầu | Số bit | Dấu | Hệ số | Lệch | Đơn vị | Ghi chú |
|---|---|---|---|---|---|---|---|
| SlewLimit | 0 | 16 | không | 0.01 | 0 | MW/s | dốc công suất kênh đang áp dụng |
| NReady | 16 | 4 | không | 1 | 0 |  | số mô-đun AC→DC kênh này đang thấy Ready |
| FfLostAny | 20 | 1 | không | 1 | 0 |  |  |
| DiagLostAny | 21 | 1 | không | 1 | 0 |  |  |
| OpenLoadedCnt | 24 | 8 | không | 1 | 0 |  | số lần mở KP khi dòng chưa về 0 |
| VMidBus | 32 | 8 | có | 1 | 0 | V | nửa bus trên − nửa dưới |
| VMidOut | 40 | 8 | có | 1 | 0 | V | nửa tụ ra trên − dưới |
| IPeakHold | 48 | 8 | không | 1 | 0 | A | đỉnh dòng cuộn cảm từ lần xoá lỗi gần nhất |
| SeqPhase | 56 | 8 | không | 1 | 0 |  |  |

## Mã lỗi (FaultBits bit n, FirstFault = n)

| n | Tên | Ý nghĩa |
|---|---|---|
| 1 | EPO | Mất EPO_OK (dừng khẩn): khoá xung rồi mở rơ-le ngay |
| 2 | HW_TRIP | Chốt cứng cắt (quá dòng / quá áp / driver) |
| 3 | SW_OC | Quá dòng cuộn cảm tức thời (phần mềm) |
| 4 | OUT_OC | Quá dòng ra pack |
| 5 | PACK_SHORT | Ngắn mạch phía pack (áp ra sụp) |
| 6 | PACK_OV | Quá áp pack |
| 7 | PACK_UV | Thấp áp pack |
| 8 | REVERSE | Pack ngược cực |
| 9 | BUS_OV | Quá áp bus |
| 10 | BUS_UV | Thấp áp bus / bus không còn cao hơn pack |
| 11 | NP_IMBAL | Lệch điểm giữa (hai nửa bus hoặc hai nửa tụ ra) |
| 12 | OVERTEMP | Quá nhiệt |
| 13 | NTC | NTC hở/chập |
| 14 | INTERLOCK | Khoá liên động đầu nối pack hở khi đang nối |
| 15 | KPOS_FB | Tiếp điểm phụ KP+ sai |
| 16 | KNEG_FB | Tiếp điểm phụ KP− sai |
| 17 | PRECHG | Tiền nạp phía pack lỗi |
| 18 | PACK_WINDOW | Áp pack ngoài cửa sổ Lim trước khi đóng |
| 19 | CAN_TIMEOUT | Mất lệnh CAN |
| 20 | SENSOR_I | Cảm biến dòng không khớp nhau |
| 21 | SENSOR_V | Cảm biến áp không khớp |
| 22 | PH_IMBAL | Lệch dòng giữa các nhánh |
| 23 | SELFTEST | Tự kiểm / offset ADC lỗi, hoặc địa chỉ DIP = 0 |
| 24 | I_NOT_OFF | Đã khoá xung mà dòng không tắt (nghi van chập): mở contactor ngay, cấm chạy lại |
| 25 | TASK_OVERRUN | Tác vụ treo |
| 26 | WELD | Nghi dính tiếp điểm (kiểm bằng điện áp) |
| 27 | OVERLOAD | Quá tải kéo dài |
| 28 | DISCHARGE | Xả tụ lỗi |
| 29 | BUS_NOT_READY | Không còn mô-đun AC→DC nào Ready khi đang nối pack |
| 30 | KB_FB | Tiếp điểm phụ KB sai |
| 31 | PRECHG_BUS | Nạp mềm tụ vào lỗi |

## Cảnh báo (WarnBits bit n)

0 = TEMP_DERATE, 1 = BUS_NOT_READY, 2 = START_INHIBIT, 3 = NO_LIMITS, 4 = CMD_RANGE, 5 = RESTART_WAIT, 6 = FAN_FAIL, 7 = FF_LOST_SEEN, 8 = ACDC_LOST, 9 = BUS_DERATE, 10 = OPEN_LOADED, 11 = SENSOR_BUS, 12 = SHARE_MISMATCH, 13 = HW_OC, 14 = HW_OV, 15 = HW_DRV
