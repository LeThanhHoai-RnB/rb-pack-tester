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
| VbusSet | 16 | 16 | không | 0.1 | 0 | V | 0 = mac dinh 880 V; kep trong 840..895 V |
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
| K6Cmd | 21 | 1 | không | 1 | 0 |  | 1 = ro-le xa hut = DANG XA bus (ro-le thuong mo, tu ProtoVer 2; ProtoVer 1 thi nguoc lai) |
| K1Aux | 22 | 1 | không | 1 | 0 |  | 1 = it nhat mot trong 3 ro-le K1 dang dong (3 tiep diem phu thuong dong noi tiep) |
| K3Aux | 23 | 1 | không | 1 | 0 |  |  |
| K4Aux | 24 | 1 | không | 1 | 0 |  |  |
| ModeAct | 25 | 2 | không | 1 | 0 |  | 0=BIDIR, 1=RECT_ONLY, 2=REGEN_ONLY |
| CurLimit | 27 | 1 | không | 1 | 0 |  |  |
| WarnAny | 28 | 1 | không | 1 | 0 |  |  |
| LoadSlewWarn | 29 | 1 | không | 1 | 0 |  | tai DC doi nhanh hon 10 MW/s |
| PqActive | 30 | 1 | không | 1 | 0 |  | 1 = dang chay ung dung P/Q |
| NvmValid | 31 | 1 | không | 1 | 0 |  | 1 = da nap ban tham so + hieu chuan hop le tu flash |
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

## RB_ACDC_ParReq — ID 0x580 + n — trạm → mô-đun, theo sự kiện

Kenh tham so (theo su kien): doc / ghi / luu. Ghi, luu, ve mac dinh chi duoc khi da UNLOCK (khoa mo 60 s), mo-dun dang STANDBY hoac FAULT va khong co lenh Run.

| Tín hiệu | Bit đầu | Độ dài | Dấu | Hệ số | Offset | Đơn vị | Ghi chú |
|---|---|---|---|---|---|---|---|
| Op | 0 | 8 | không | 1 | 0 |  | 1=READ, 2=WRITE, 3=SAVE, 4=DEFAULTS, 5=UNLOCK, 6=READ_IDX, 7=INFO |
| ParId | 16 | 16 | không | 1 | 0 |  | ma tham so; voi READ_IDX la chi so 0..N-1 |
| Value | 32 | 32 | không | 1 | 0 |  | float IEEE-754 hoac uint32 tuy tham so; voi UNLOCK la khoa 0x52424346 |

## RB_ACDC_ParRsp — ID 0x600 + n — mô-đun → trạm, theo sự kiện

Tra loi kenh tham so. SAVE tra loi sau khi ghi flash xong.

| Tín hiệu | Bit đầu | Độ dài | Dấu | Hệ số | Offset | Đơn vị | Ghi chú |
|---|---|---|---|---|---|---|---|
| Op | 0 | 8 | không | 1 | 0 |  | 1=READ, 2=WRITE, 3=SAVE, 4=DEFAULTS, 5=UNLOCK, 6=READ_IDX, 7=INFO |
| Result | 8 | 4 | không | 1 | 0 |  | 0=OK, 1=E_ID, 2=E_RANGE, 3=E_BUSY, 4=E_LOCKED, 5=E_FAIL, 6=E_OP |
| Type | 12 | 4 | không | 1 | 0 |  | chi voi READ_IDX: 0 = float, 1 = uint32 |
| ParId | 16 | 16 | không | 1 | 0 |  | voi INFO: so tham so trong bang |
| Value | 32 | 32 | không | 1 | 0 |  | gia tri hien hanh; voi INFO: bit0 ban luu hop le, bit1 RAM khac ban luu, bit2 dang mo khoa, bit3 ghi loi, bit8..15 so muc bi bo, bit16..31 so thu tu ban luu |

## RB_ACDC_Diag — ID 0x700 + n — mô-đun → trạm, chu kỳ 100 ms

Canh bao day du 32 bit + doc cong suat tai cho phep. Gui ngay khi bit 16..31 doi.

| Tín hiệu | Bit đầu | Độ dài | Dấu | Hệ số | Offset | Đơn vị | Ghi chú |
|---|---|---|---|---|---|---|---|
| WarnBits32 | 0 | 32 | không | 1 | 0 |  | bit 0..15 trung WarnBits cua ban tin Fault; bit 16 = FF_LOST |
| SlewLimit | 32 | 16 | không | 0.1 | 0 | MW/s | doc cong suat tai tang DC/DC duoc phep: 10 binh thuong, 1 khi mat bu tai (yeu cau 10c) |
| FfLost | 48 | 1 | không | 1 | 0 |  | 1 = bu tai (Hall DC) khong hop le hoac bi tat |

## RB_ACDC_PQCmd — ID 0x680 + n — trạm → mô-đun, chu kỳ 100 ms

Lenh cong suat. QSet co tac dung o ca hai ung dung; PSet chi khi app_mode = PQ. Mat ban tin > pq_timeout_ms: P, Q ve 0.

| Tín hiệu | Bit đầu | Độ dài | Dấu | Hệ số | Offset | Đơn vị | Ghi chú |
|---|---|---|---|---|---|---|---|
| PSet | 0 | 16 | có | 0.01 | 0 | kW | duong = luoi -> bus (sac), am = bus -> luoi (xa) |
| QSet | 16 | 16 | có | 0.01 | 0 | kvar | duong = phat ra luoi |

## Mã lỗi (FirstFault; bit n của FaultBits)

| Mã | Tên | Ý nghĩa |
|---|---|---|
| 1 | EPO | Mat EPO_OK |
| 2 | HW_TRIP | Chot cung cat (qua dong +-190 A / qua ap 488 V nua bus / DESAT / driver) |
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
| 9 | NVM_DEFAULT |
| 10 | NVM_FAIL |
| 11 | PQ_BUS_LIMIT |
| 12 | PQ_CMD_LOST |
| 13 | HW_TRIP_DRV_A |
| 14 | HW_TRIP_DRV_B |
| 15 | HW_TRIP_DRV_C |
| 16 | FF_LOST |

## Bảng tham số chỉnh được qua RB_ACDC_ParReq

Kiểu f = float IEEE-754, u = uint32. Tham số không có trong bảng (ngưỡng bảo vệ cứng, hệ số mạch lực…) chỉ đổi được bằng cách biên dịch lại.
Quy trình ghi: UNLOCK → WRITE từng tham số → SAVE (ghi vào flash) → chờ ParRsp của SAVE.

| Mã | Tên | Kiểu | Nhỏ nhất | Lớn nhất | Đơn vị | Ý nghĩa |
|---|---|---|---|---|---|---|
| 0x0100 | vll_nom | f | 380 | 480 | V | Ap day dinh muc cua luoi |
| 0x0101 | vll_nom_lo | f | 342 | 480 | V | Ap day dinh muc thap (dung cho nguong thap ap) |
| 0x0102 | f_nom | f | 50 | 60 | Hz | Tan so dinh muc |
| 0x0103 | p_rated | f | 5000 | 50000 | W | Cong suat dinh muc cua mo-dun |
| 0x0104 | vdc_ref_nom | f | 840 | 900 | V | Ap bus dat mac dinh |
| 0x0105 | vdc_set_min | f | 800 | 880 | V | Can duoi cua lenh dat ap bus |
| 0x0106 | vdc_set_max | f | 880 | 920 | V | Can tren cua lenh dat ap bus |
| 0x0110 | app_mode | u | 0 | 1 |  | Ung dung: 0 = giu ap bus (bo sac / test pack), 1 = P/Q (PCS) |
| 0x0111 | q_max | f | 0 | 50000 | var | Gioi han lenh cong suat phan khang |
| 0x0112 | pq_ramp | f | 10000 | 5e+06 | W/s | Doc cua lenh P, Q |
| 0x0113 | q_prio | u | 0 | 1 |  | 1 = uu tien Q khi cham gioi han dong |
| 0x0114 | pq_vbus_lo | f | 760 | 870 | V | P/Q: can duoi cua so ap bus |
| 0x0115 | pq_vbus_hi | f | 890 | 940 | V | P/Q: can tren cua so ap bus |
| 0x0116 | pq_vbus_band | f | 5 | 60 | V | P/Q: be rong vung bop lenh P |
| 0x0117 | pq_timeout_ms | u | 100 | 10000 | ms | Mat PQCmd qua thoi gian nay -> P, Q ve 0 |
| 0x0200 | kp_i | f | 0.3 | 4 | V/A | Vong dong: he so ti le |
| 0x0201 | ki_i | f | 50 | 3000 | V/(A.s) | Vong dong: he so tich phan |
| 0x0202 | kr6 | f | 0 | 2000 |  | Bo cong huong bac 6 |
| 0x0203 | wv | f | 100 | 800 | rad/s | Bang thong vong ap bus |
| 0x0204 | ff_load | f | 0 | 1 |  | He so bu tai |
| 0x0205 | droop_v | f | 0 | 35 | V | Do sut ap bus o cong suat dinh muc (chia tai); 0 = tat |
| 0x0206 | droop_tau | f | 0.0002 | 0.02 | s | Loc cong suat dung cho droop |
| 0x0207 | ff_tau | f | 0 | 0.02 | s | Loc khau bu tai |
| 0x0208 | i_max | f | 20 | 135 | A | Gioi han dong dinh |
| 0x0209 | ff_a | f | 0.002 | 0.2 |  | He so loc tin hieu bu ap luoi |
| 0x020A | vref_ramp | f | 200 | 5000 | V/s | Doc nang bus |
| 0x020B | ai_k | f | 0 | 30 | A/Hz | Chong tach dao chu dong; 0 = tat |
| 0x020C | ai_i_max | f | 0 | 40 | A | Gioi han dong chong tach dao |
| 0x0300 | grid_v_pct | f | 5 | 30 | % | Nguong qua / thap ap luoi cap 1 |
| 0x0301 | grid_v_ms | u | 100 | 60000 | ms | Thoi gian tre cap 1 |
| 0x0302 | grid_v_pct_fast | f | 15 | 50 | % | Nguong qua / thap ap luoi cap 2 |
| 0x0303 | grid_v_fast_ms | u | 20 | 5000 | ms | Thoi gian tre cap 2 |
| 0x0304 | grid_f_hz | f | 0.2 | 5 | Hz | Nguong lech tan so |
| 0x0305 | grid_f_ms | u | 60 | 60000 | ms | Thoi gian tre lech tan so |
| 0x0306 | unbal_pct | f | 2 | 20 | % | Nguong mat can bang ap |
| 0x0307 | unbal_ms | u | 100 | 60000 | ms | Thoi gian tre mat can bang |
| 0x0308 | rocof_hz_s | f | 0.5 | 20 | Hz/s | Nguong toc do doi tan so |
| 0x0309 | rocof_ms | u | 40 | 2000 | ms | Cua so do toc do doi tan so |
| 0x030A | island_jump_deg | f | 6 | 45 | do | Nguong nhay goc pha |
| 0x030B | grid_ok_ms | u | 500 | 600000 | ms | Luoi phai dat lien tuc bao lau truoc khi cho khoi dong |
| 0x0400 | t_warn | f | 50 | 85 | degC | Nhiet do bat dau giam cong suat |
| 0x0401 | t_trip | f | 60 | 95 | degC | Nhiet do cat |
| 0x0402 | fan_t_min | f | 20 | 60 | degC | Quat bat dau tang toc |
| 0x0403 | fan_t_max | f | 40 | 85 | degC | Quat chay toi da |
| 0x0404 | fan_rpm_min | f | 0 | 5000 | rpm | Toc do quat toi thieu (duoi muc nay bao hong quat) |
| 0x0405 | can_timeout_ms | u | 200 | 5000 | ms | Mat lenh Cmd qua thoi gian nay -> loi |
| 0x0406 | dc_precharge_en | u | 0 | 1 |  | 1 = nap mem phia DC qua K5 |
| 0x0407 | restart_lock_ms | u | 5000 | 600000 | ms | Thoi gian cho giua hai lan khoi dong |
| 0x0408 | discharge_try_max | u | 1 | 10 | lan | So lan thu xa lien tiep khi bus khong tut, het thi khoa du co xoa loi |
| 0x0409 | discharge_cool_ms | u | 60000 | 3.6e+06 | ms | Thoi gian nguoi cua dien tro xa: sau lan thu hong cuoi bang nay thi cho thu lai |
| 0x1000 | cal[0] | f | 0.9 | 1.1 |  | Hieu chuan kenh dong pha A (1.0 = danh nghia) |
| 0x1001 | cal[1] | f | 0.9 | 1.1 |  | Hieu chuan kenh dong pha B (1.0 = danh nghia) |
| 0x1002 | cal[2] | f | 0.9 | 1.1 |  | Hieu chuan kenh dong pha C (1.0 = danh nghia) |
| 0x1003 | cal[3] | f | 0.9 | 1.1 |  | Hieu chuan kenh ap luoi A (1.0 = danh nghia) |
| 0x1004 | cal[4] | f | 0.9 | 1.1 |  | Hieu chuan kenh ap luoi B (1.0 = danh nghia) |
| 0x1005 | cal[5] | f | 0.9 | 1.1 |  | Hieu chuan kenh ap luoi C (1.0 = danh nghia) |
| 0x1006 | cal[6] | f | 0.9 | 1.1 |  | Hieu chuan kenh ap nua bus tren (1.0 = danh nghia) |
| 0x1007 | cal[7] | f | 0.9 | 1.1 |  | Hieu chuan kenh ap nua bus duoi (1.0 = danh nghia) |
| 0x1008 | cal[8] | f | 0.9 | 1.1 |  | Hieu chuan kenh dong DC (1.0 = danh nghia) |
| 0x1009 | cal[9] | f | 0.9 | 1.1 |  | Hieu chuan kenh ap cong DC (1.0 = danh nghia) |
