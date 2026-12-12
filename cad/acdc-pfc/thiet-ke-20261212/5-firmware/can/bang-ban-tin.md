# Bảng bản tin CAN — mô-đun AC/DC Red-Blue (giao thức v1)

Sinh tự động từ `gen_dbc.py` — không sửa tay. Khung chuẩn 11 bit, 8 byte, Intel (byte thấp trước), tốc độ đề xuất 500 kbit/s.
`n` = địa chỉ mô-đun đặt bằng DIP (1…15). Địa chỉ 0 (chưa đặt) không hợp lệ: mô-đun báo lỗi ADDR và không phát bản tin.

## RB_ACDC_Cmd — ID 0x100 + n — trạm → mô-đun, chu kỳ 100 ms

Lenh tu bo dieu khien tram. Mat > 500 ms khi dang chay -> loi CAN_TIMEOUT.

| Tín hiệu | Bit đầu | Độ dài | Dấu | Hệ số | Offset | Đơn vị | Ghi chú |
|---|---|---|---|---|---|---|---|
| Run | 0 | 1 | không | 1 | 0 |  | 1 = chay (khoi dong / giu chay), 0 = dung co xa |
| FaultReset | 1 | 1 | không | 1 | 0 |  | suon len 0->1 xoa loi; chi co tac dung khi Run = 0 |
| Mode | 2 | 2 | không | 1 | 0 |  | chieu cong suat cho phep; 0=BIDIR, 1=RECT_ONLY, 2=REGEN_ONLY |
| AliveCounter | 8 | 4 | không | 1 | 0 |  | phai doi sau moi ban tin |
| VbusSet | 16 | 16 | không | 0.1 | 0 | V | 0 = mac dinh 1100 V; kep trong 1050..1120 V |
| PLimRect | 32 | 16 | không | 0.1 | 0 | kW | gioi han chinh luu; 0xFFFF = dinh muc |
| PLimRegen | 48 | 16 | không | 0.1 | 0 | kW | gioi han tra luoi; 0xFFFF = dinh muc |

## RB_ACDC_Status — ID 0x180 + n — mô-đun → trạm, chu kỳ 50 ms

Trang thai mo-dun.

| Tín hiệu | Bit đầu | Độ dài | Dấu | Hệ số | Offset | Đơn vị | Ghi chú |
|---|---|---|---|---|---|---|---|
| State | 0 | 8 | không | 1 | 0 |  | 0=INIT, 1=STANDBY, 2=PRECHG_AC, 3=CLOSE_K1, 4=BUS_RAMP, 5=PRECHG_DC, 6=CLOSE_DC, 7=RUN, 8=STOPPING, 9=DISCHARGE, 10=FAULT |
| Ready | 8 | 1 | không | 1 | 0 |  | 1 = tang DC/DC duoc phep mang tai |
| PwmOn | 9 | 1 | không | 1 | 0 |  |  |
| GridOk | 10 | 1 | không | 1 | 0 |  |  |
| PllLock | 11 | 1 | không | 1 | 0 |  |  |
| EpoOk | 12 | 1 | không | 1 | 0 |  |  |
| HwTrip | 13 | 1 | không | 1 | 0 |  | chot bao ve cung dang cat |
| Derating | 14 | 1 | không | 1 | 0 |  |  |
| StartInhibit | 15 | 1 | không | 1 | 0 |  | co lenh Run nhung chua du dieu kien / dang cho nguoi dien tro |
| K1Cmd | 16 | 1 | không | 1 | 0 |  |  |
| K2Cmd | 17 | 1 | không | 1 | 0 |  |  |
| K3Cmd | 18 | 1 | không | 1 | 0 |  |  |
| K4Cmd | 19 | 1 | không | 1 | 0 |  |  |
| K5Cmd | 20 | 1 | không | 1 | 0 |  |  |
| K6Cmd | 21 | 1 | không | 1 | 0 |  | 1 = ro-le xa hut = KHONG xa |
| K1Aux | 22 | 1 | không | 1 | 0 |  |  |
| K3Aux | 23 | 1 | không | 1 | 0 |  |  |
| K4Aux | 24 | 1 | không | 1 | 0 |  |  |
| ModeAct | 25 | 2 | không | 1 | 0 |  | 0=BIDIR, 1=RECT_ONLY, 2=REGEN_ONLY |
| CurLimit | 27 | 1 | không | 1 | 0 |  |  |
| WarnAny | 28 | 1 | không | 1 | 0 |  |  |
| LoadSlewWarn | 29 | 1 | không | 1 | 0 |  | tai DC doi nhanh hon 10 MW/s |
| FirstFault | 32 | 8 | không | 1 | 0 |  | xem bảng mã lỗi |
| AliveCounter | 40 | 4 | không | 1 | 0 |  |  |
| Addr | 44 | 4 | không | 1 | 0 |  |  |
| PAvail | 48 | 16 | không | 0.1 | 0 | kW | cong suat kha dung sau giam theo nhiet |

## RB_ACDC_MeasAC — ID 0x200 + n — mô-đun → trạm, chu kỳ 100 ms

So do phia luoi.

| Tín hiệu | Bit đầu | Độ dài | Dấu | Hệ số | Offset | Đơn vị | Ghi chú |
|---|---|---|---|---|---|---|---|
| Vll | 0 | 16 | không | 0.1 | 0 | V | ap day hieu dung trung binh 3 pha |
| Irms | 16 | 16 | không | 0.1 | 0 | A | dong hieu dung trung binh 3 pha |
| Freq | 32 | 16 | không | 0.01 | 0 | Hz |  |
| Pac | 48 | 16 | có | 0.01 | 0 | kW | duong = luoi -> bus (chinh luu) |

## RB_ACDC_MeasDC — ID 0x280 + n — mô-đun → trạm, chu kỳ 50 ms

So do phia DC.

| Tín hiệu | Bit đầu | Độ dài | Dấu | Hệ số | Offset | Đơn vị | Ghi chú |
|---|---|---|---|---|---|---|---|
| Vbus | 0 | 16 | không | 0.1 | 0 | V |  |
| Vnp | 16 | 16 | có | 0.1 | 0 | V | nua tren - nua duoi |
| Vout | 32 | 16 | không | 0.1 | 0 | V | ap cong DC sau K3/K4 |
| Idc | 48 | 16 | có | 0.1 | 0 | A | duong = ra tang DC/DC |

## RB_ACDC_MeasAux — ID 0x300 + n — mô-đun → trạm, chu kỳ 500 ms

Nhiet do, quat, cong suat phan khang.

| Tín hiệu | Bit đầu | Độ dài | Dấu | Hệ số | Offset | Đơn vị | Ghi chú |
|---|---|---|---|---|---|---|---|
| T1 | 0 | 8 | không | 1 | -40 | degC |  |
| T2 | 8 | 8 | không | 1 | -40 | degC |  |
| T3 | 16 | 8 | không | 1 | -40 | degC |  |
| FanDuty | 24 | 8 | không | 1 | 0 | % |  |
| Qac | 32 | 16 | có | 0.01 | 0 | kvar | duong = phat ra luoi |
| Unbal | 48 | 8 | không | 0.5 | 0 | % | thanh phan thu tu nghich / thuan |
| LoadSlewMax | 56 | 8 | không | 1 | 0 | MW/s | doc cong suat tai cho phep (yeu cau 10b) |

## RB_ACDC_Fault — ID 0x380 + n — mô-đun → trạm, chu kỳ 200 ms

Bitmap loi (bit n = ma loi n) va canh bao. Gui ngay khi bitmap doi.

| Tín hiệu | Bit đầu | Độ dài | Dấu | Hệ số | Offset | Đơn vị | Ghi chú |
|---|---|---|---|---|---|---|---|
| FaultBits | 0 | 32 | không | 1 | 0 |  |  |
| WarnBits | 32 | 16 | không | 1 | 0 |  |  |
| FaultCount | 48 | 8 | không | 1 | 0 |  |  |
| StateAtFault | 56 | 8 | không | 1 | 0 |  | 0=INIT, 1=STANDBY, 2=PRECHG_AC, 3=CLOSE_K1, 4=BUS_RAMP, 5=PRECHG_DC, 6=CLOSE_DC, 7=RUN, 8=STOPPING, 9=DISCHARGE, 10=FAULT |

## RB_ACDC_Vph — ID 0x400 + n — mô-đun → trạm, chu kỳ 200 ms

Ap tung pha.

| Tín hiệu | Bit đầu | Độ dài | Dấu | Hệ số | Offset | Đơn vị | Ghi chú |
|---|---|---|---|---|---|---|---|
| Va | 0 | 16 | không | 0.1 | 0 | V |  |
| Vb | 16 | 16 | không | 0.1 | 0 | V |  |
| Vc | 32 | 16 | không | 0.1 | 0 | V |  |
| Rocof | 48 | 16 | có | 0.01 | 0 | Hz/s |  |

## RB_ACDC_Iph — ID 0x480 + n — mô-đun → trạm, chu kỳ 200 ms

Dong tung pha.

| Tín hiệu | Bit đầu | Độ dài | Dấu | Hệ số | Offset | Đơn vị | Ghi chú |
|---|---|---|---|---|---|---|---|
| Ia | 0 | 16 | không | 0.1 | 0 | A |  |
| Ib | 16 | 16 | không | 0.1 | 0 | A |  |
| Ic | 32 | 16 | không | 0.1 | 0 | A |  |
| IpkHold | 48 | 16 | không | 0.1 | 0 | A | dinh dong lon nhat tu lan xoa loi gan nhat |

## RB_ACDC_Info — ID 0x500 + n — mô-đun → trạm, chu kỳ 1000 ms

Phien ban va dinh muc.

| Tín hiệu | Bit đầu | Độ dài | Dấu | Hệ số | Offset | Đơn vị | Ghi chú |
|---|---|---|---|---|---|---|---|
| FwMajor | 0 | 8 | không | 1 | 0 |  |  |
| FwMinor | 8 | 8 | không | 1 | 0 |  |  |
| ProtoVer | 16 | 8 | không | 1 | 0 |  |  |
| AddrEcho | 24 | 8 | không | 1 | 0 |  |  |
| PRated | 32 | 16 | không | 0.1 | 0 | kW |  |
| VbusNom | 48 | 16 | không | 0.1 | 0 | V |  |

## Mã lỗi (FirstFault; bit n của FaultBits)

| Mã | Tên | Ý nghĩa |
|---|---|---|
| 1 | EPO | Mat EPO_OK |
| 2 | HW_TRIP | Chot cung cat (qua dong +-190 A / qua ap 620 V nua bus / DESAT / driver) |
| 3 | SW_OC | Qua dong tuc thoi phan mem |
| 4 | AC_OVERLOAD | Qua tai dong hieu dung |
| 5 | GRID_OV | Qua ap luoi |
| 6 | GRID_UV | Thap ap luoi |
| 7 | GRID_OF | Qua tan |
| 8 | GRID_UF | Thap tan |
| 9 | GRID_UNBAL | Mat can bang pha |
| 10 | PHASE_LOSS | Mat pha |
| 11 | PHASE_SEQ | Nguoc thu tu pha |
| 12 | PLL_UNLOCK | Mat khoa pha |
| 13 | ISLAND | Tach dao (ROCOF / nhay goc pha) |
| 14 | BUS_OV | Qua ap bus |
| 15 | BUS_UV | Thap ap bus |
| 16 | NP_IMBAL | Lech diem giua |
| 17 | OVERTEMP | Qua nhiet |
| 18 | NTC | NTC ho/chap |
| 19 | FAN | Quat hong |
| 20 | K1_FB | Tiep diem phu K1 sai |
| 21 | KDC_FB | Tiep diem phu K3/K4 sai |
| 22 | SS_AC | Nap mem AC loi |
| 23 | BUS_RAMP | Nang bus loi |
| 24 | SS_DC | Nap mem DC loi |
| 25 | DISCHARGE | Xa bus loi |
| 26 | CAN_TIMEOUT | Mat lenh CAN |
| 27 | SELFTEST | Tu kiem / offset ADC loi |
| 28 | ADDR | Dia chi DIP = 0 |
| 29 | TASK_OVERRUN | Tac vu treo |
| 30 | DC_OC | Qua dong DC |
| 31 | GRID_OV_FAST | Qua ap luoi tuc thoi |

## Bit cảnh báo (WarnBits)

| Bit | Tên |
|---|---|
| 0 | TEMP_DERATE |
| 1 | GRID_NOT_OK |
| 2 | START_INHIBIT |
| 3 | LOAD_SLEW |
| 4 | CMD_RANGE |
| 5 | RESTART_WAIT |
| 6 | I_LIMIT |
| 7 | HW_TRIP_GUESS_OC |
| 8 | HW_TRIP_GUESS_OV |
