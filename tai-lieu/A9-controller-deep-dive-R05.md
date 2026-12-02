# A9 — BÁO CÁO ĐÀO SÂU BẬC 5 (R05) — DBC VF3 · lịch sử vận hành · checksum BMS

> NỘI BỘ Red-Blue. Lập 30/11/2026. Bổ sung 3 nhánh cuối: DBC VF3 (bms-sim), lịch sử alarm/trạng thái, và trạng thái thuật toán checksum BMS.

---

## 1. DBC VF3 — BẢNG 28 ID + TÍN HIỆU (để build bms-sim) — FACT

Nguồn: `D:\test\01-VF3_Power_CAN_Matrix_v4.1.1.1.dbc` (chính, 99 msg) + `19_BA` (rút gọn). Tất cả signal **Motorola big-endian, unsigned**. Quy ước: **Byte0 = Checksum 8-bit**, **Byte1[7:4] = Rolling Counter (0–14)**.

### Nhóm nhanh 20ms: 0x125 (Discharge), 0x126 (AllowChargeCurr), 0x174 (PackCur), 0x205 (VolMeas1: cell V max/min), 0x206 (VolMeas2: diff), 0x209 (PowerCont), 0x245 (CellTemp).
### Nhóm chậm 50ms: 0x176 (HVPackVol), 0x177 (HVMeas2), 0x214 (Display SOC), 0x215 (Sts chính), 0x216 (ChgParamReq), 0x218 (DC_Charge), 0x375 (Relay), 0x5E0 (raw cell V).

### Tín hiệu then chốt (message | start·len | factor | offset):
| Chức năng | Signal | Msg | start·len | factor |
|---|---|---|---|---|
| **Áp pack** | `BMS_HVPackVol_MEAS` | 0x176 | 23·16 | 0.1 |
| **Dòng pack** | `BMS_PackCur_MEAS` | 0x174 | 23·16 | 0.1 (offset −3276.8) |
| **SOC** | `BMS_SocActual_EST` | 0x215 | 25·10 | 0.1 |
| **HV_Sts** | `BMS_HV_Sts` | 0x215 | 63·8 | 1 (0=Off,1=Prechg,2=HV ON,3=DC Chg) |
| **Sys_STS** | `BMS_Sys_STS` | 0x215 | 29·4 | 1 |
| **Cell V max/min** | `BMS_Max/MinCellVol` | 0x205 | 52/36·13 | 0.001 |
| **Cell temp max/min** | `BMS_Max/MinCellTemp` | 0x245 | 55/31·8 | 1 (offset −40) |
| **Relay C1/precharge** | `BMS_MainPos/PreChgRelay_STS` | 0x375 | 18/21·3 | 1 (1=open,2=closed) |
| **Yêu cầu áp/dòng sạc** | `BMS_ChgVoltage/Current_REQ` | 0x216 | 37·14 / 55·16 | 0.1 |

### Giá trị "online hợp lệ" gợi ý (pack LFP ~345V, DC charge 50% SOC):
- `0x215`: HV_Sts=**3**, HVOnOff=2, Sys_STS=2, ERR_LEV=0, IGN=1, SocActual raw **500**.
- `0x176`: HVPackVol raw **3450** (345.0V) · `0x126`: AllowChgCurr raw 1000 (100A).
- `0x174`: PackCur raw **32768** (0A) · `0x375`: MainPos=2, PreChg=1, TotalNeg=2.
- `0x216`: ChgVoltage raw 3900, ChgCurrent raw 1000 · `0x205/0x245`: cell V 3200–3400, temp raw 65 (25°C).

---

## 2. LỊCH SỬ VẬN HÀNH (928 alarm + 1000 thao tác) — FACT

- **Đính chính**: 告警 = **17** (không phải 15 — "15告警" chỉ là comment giao thức 485).
- **Thống kê/kênh**: 通讯失败 229 > 告警 179 > 通讯正常 164 > 待机 159. Mỗi kênh **~15 lần rớt liên lạc** (~2h/lần, max 18.7h).
- **Chuỗi vận hành 3 pha**: (1) khởi động `告警→待机` lặp 17–21 lần (hình thái lỗi khởi động); (2) sạc `待机→恒压/恒流→待机`; (3) sạc xung `搁置→恒流→搁置` (~5 phút/nhịp).
- **Dấu hiệu E52**: 告警 ngay sau nhịp CC, kèm tự cấu hình `工作模式→设定值→开关机(开机)`.
- **Sự cố toàn hệ thống 2026-05-30 20:15**: 4 kênh đồng loạt 告警 rồi 通讯失败.
- **RTC không ổn định**: 88% bản ghi về năm 2000 (cần kiểm pin RTC/NTP).
- **Chỉ K1/K2 từng được bật** (2 lệnh bật máy trong toàn kỳ); `母线启动电压=500V` ghi 16 lần đều cả 4 kênh.

---

## 3. THUẬT TOÁN CHECKSUM BMS — CHƯA CHỐT (cần 1 trong 2 nguồn)

**Đã xác nhận:** mỗi frame BMS có **Byte0 = Checksum 8-bit** (DBC), nhưng thuật toán **không có trong DBC**; firmware G4 (V10431) có `crc.c` kiểm `TxIDerror/LENerror/CRCerror %04X` (16-bit) — nhưng bản decompile annotate **không ghi rõ polynomial**; disassembly 36k dòng không lộ polynomial rõ ràng (chuỗi tham chiếu base-relative).

**2 cách xác định dứt điểm (khi controller online lại):**
1. Đọc file **`../conf/gb.bms` / `../conf/pt.bms`** trên controller (bảng decode BMS data-driven, khả năng chứa tham số checksum) — SSH `cat /opt/BatteryDetect/conf/gb.bms`.
2. **Bắt trace CAN-FD thật** (CANet 10.227.234.5/.6, port 4001-4004) khi có pack, so Byte0 với 7 byte còn lại để khớp thuật toán (sum-8 / XOR / CRC8 J1850 0x1D).

**Tạm thời cho bms-sim:** thử **CRC8 SAE J1850** (poly 0x1D, init 0xFF, không reflect, tính trên Byte1–Byte7) — ứng viên phổ biến nhất trong automotive; nếu frame bị loại thì đổi sang sum-8/XOR-8.

---

## 4. KHÉP ĐỢT ĐÀO SÂU

**Toàn bộ hệ thống A9 đã lập bản đồ 4 tầng + bộ giao thức + DBC VF3 + lịch sử vận hành.** Các báo cáo: R01 (kiến trúc) · R02 (E52+giao thức+firmware) · R03 (CAN DC/DC+module phụ+C28x) · R04 (BMS+relay+tham số) · **R05 (DBC VF3+vận hành+checksum)**.

**Còn mở (chờ phần cứng/online):**
1. Firmware **AC/DC M114** (chờ ảnh + dump XDS110).
2. Nội dung **gb.bms/pt.bms** + **Instructions.ins** (trên controller/trạm thật).
3. Thuật toán **checksum BMS** (trace thật hoặc gb.bms/pt.bms).
4. Firmware màn DWIN (bỏ qua theo yêu cầu).

*Hết R05. Bằng chứng: `_dbcanalysis\`, `_analysis\`, `re-*\`. Giữ nội bộ, không đưa DBC/code/SN ra ngoài.*
