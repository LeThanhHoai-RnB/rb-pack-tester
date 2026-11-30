# A9 — BÁO CÁO ĐÀO SÂU BẬC 2 (reverse-engineering toàn diện) — R02

> NỘI BỘ Red-Blue. Lập 30/11/2026. Tổng hợp kết quả dịch ngược 5 nhánh (Ghidra 12.2 + ARM binutils + Python) trên toàn bộ binary/config đã tải từ controller.
> FACT = chứng minh bằng disassembly/DWARF/hằng số; INF = suy luận. Giữ clean-room: không chép verbatim code vào sản phẩm.

---

## 0. TÓM TẮT THEN CHỐT (mới so với R01)

1. **E52 ĐÃ CHỐT**: "工步启动超时" = **timeout 5000 ms (5 giây)**, sinh trong `modbus::BtProcess::statusMonitoring()` (libmodbus.so), khi **gate Start không qua** vì **BMS/DBC offline (không pack)**.
2. Tên "工步启动超时"/mã "E52"/"168" **nằm trong màn hình DWIN** (không trong binary Linux) — Linux chỉ gửi *index* alarm.
3. **DC/DC DSP = TI TMS320F2837xD** (F28377D/F28379D) — từ đó suy ra **AC/DC M114 khả năng cao cùng họ C2000** → kế hoạch dump XDS110+UniFlash đúng.
4. Giao thức Sinexcel đã chốt: khung `EF×8…EE EE` **không checksum**, `dcalarm` int64 @ offset 100 trong realtime 0x1001.

---

## 1. CƠ CHẾ E52 (bit 51 / 工步启动超时) — ĐÃ CHỐT (FACT)

**Ở `libmodbus.so` (class `modbus::BtProcess`), KHÔNG phải `battery_detect`.**

### 1.1 Gate Start — `BtProcess::start()` @ 0x6d414
```
if (brownout != 0)                       → return -0xc
if (!checkBmsConnect(this))              → return -0xb   ← BMS/DBC OFFLINE
if (presData/presCtrl.disconnect)        → return -0xc
if (rangData/rangCtrl.disconnect)        → return -0xd
if (contData/contCtrl.disconnect)        → return -0xe
if (relayData/relayCtrl.disconnect)      → return -0xf
if (checkStartCmdState(this) != 0)       → return -6
if (multiSettingProtection(this) != 0)   → return -7
```

### 1.2 `checkBmsConnect()` @ 0x43d88
Duyệt các kênh DBC: `DbcHandler::getStatus(ch) == 1` → **BMS offline** → `false`. Không pack ⇒ không khung BMS ⇒ DBC offline ⇒ **Start bị chặn ngay**.

### 1.3 Timeout = 5000 ms — `statusMonitoring()` @ 0x52a8c
Hằng số double trong `.rodata` libmodbus.so:

| Địa chỉ | Giá trị | Ý nghĩa |
|---|---|---|
| 0x52df8 | **5000.0 ms** | **Timeout start bước = E52** |
| 0x52df0 | 30000.0 ms | batch-node start |
| 0x52de8 | 15000.0 ms | monitor khác |
| 0x52de0 | 10000.0 ms | monitor khác |

Khi `start()` bấm giờ `monitorStartMils`; nếu sau 5 giây step chưa vào (processState vẫn "starting") → `startTimeOut = true` → `startFailedRecover()` (→ processState=2 STOP, `eventid=0x34`(52), `dcStopReason=0xc`).

### 1.4 "bit 51" & "168" & tên "工步启动超时"
- **KHÔNG có** `setProcessAlarm(ch,51)` hay `1<<51` trong binary Linux. Alarm bitmap = `BtProcessAlarm::alarm[9][257]`.
- Mã 168 (0xA8) **không** là hằng số trong binary; "工步启动超时" **không** tồn tại trong 535 file đã quét.
- ⇒ **ánh xạ "bit 51 → E52 → 168" + tên nằm trong firmware màn hình DWIN HMI** (bảng alarm trong flash màn hình), không trong Linux. Linux chỉ đọc alarm index rồi ghi `fault = (index & 0xffff) | 0x10000`.

### 1.5 Kết luận biểu thức E52
```
E52 = Nhận Start
      AND (brownout OR checkBmsConnect()==false OR relay/pres/rang/cont disconnect OR startCmdState≠0)
      AND step không vào trong 5000 ms
      ⇒ statusMonitoring() set startTimeOut=true → startFailedRecover() → STOP
```
`bmsTimeout`/`peripheralTimeout` **không phải** nguồn E52 (chỉ là timeout CAN BMS / ngoại vi riêng).

---

## 2. GIAO THỨC SINEXCEL (libnet.so + libcmlcom.so) — FACT

### 2.1 Khung (`net::NetFrame`)
```
EF×8 | LEN(u16 LE) | VER | SN | NUM | IDX | CMD(u16 LE) | payload | EE EE
LEN = payloadLen + 8; frameLength = LEN + 10; max 1400 B (CMD+payload); KHÔNG checksum (EE×2 = terminator)
Phân mảnh: NUM/IDX, CMD chỉ ở pack 1.
```

### 2.2 Bảng lệnh
- **TCP 10001** (`NetControl::onRead`): `0x08xx` đọc (0x0801 ReadDeviceInfo…0x080F) · `0x03xx` điều khiển (0x0301 **Start**, 0x0302 Stop, 0x030D Stop) · `0x01xx` cấu hình (**0x0105 writeDbcConfig, 0x0106 bindCanToChannel**) · `0x0201/0x0211/0x0202` step · `0x0401` barcode · **0x050B setContControl (relay/drycontact)** · `0x1001` realtime.
- **TCP 10004** (`NetDebug::onRead`): `0x3011 DC`, `0x3013 AC`, `0x3014 cửa sổ`, `0x3020 version`, `0x3101/0x3102 history`, `0x3501/02 file transfer`.
- **UDP 10000**: realtime 0x1001/0x1002/0x1004/0x1005.

### 2.3 Realtime 0x1001 = `CMD(u16) + channelNum(u16) + Σ[channelId(u16) + MainRtData(495 B)]`
`MainRtData` (offset): `status`@0 · `stepnum`@36 · `voltage`@44 · `acalarm`(int64)@92 · **`dcalarm`(int64)@100** · `soc`@244 · `cycle[30]`@255.

### 2.4 Cơ chế bit: `SysDataHandle::getSysDataBitValue(idx,bit,len) = (data >> (bit&0x1f)) & ((1<<len)-1)`, map từ config `[ALARM_NUM]/[ALARM_DATA]`.

---

## 3. GIAO THỨC MODULE (libdcac/libmodbus/lib_dbc/libext) — FACT

| Module | Giao tiếp | Chi tiết |
|---|---|---|
| **AC/DC M114** (`libdcac.so`) | **Modbus RTU (RS-485)** | FC 0x01–0x06/0x0F/0x10; đọc fault FC 0x04 reg 0xca; bảng thanh ghi data-driven từ `dcac_param_%d.ini`; DIP addr 1..4 |
| **DC/DC M1402F1271** | **CAN nội bộ** (`cantomodule::DcdcData` trong **libcan.so**) | libmodbus chỉ là frame custom `[func][id][data][CRC16]` + `BtInterface`/`BtProcess` (E52, brownout, DBC-ready) |
| **DBC/BMS** (`lib_dbc.so`) | **RPMSG + UART tới M4** | `getBmsSummery` = 64 kênh × 1024 double; `dbcConfigOk/getDbcBaudrate/getDbcGuid`; parse .dbc (`bo_ id, dlc, number`) |
| **EXT G4** (`libext.so`) | **TCP client** | header 32-bit (magic `0x407e`), CRC16, float32 big-endian |

---

## 4. FIRMWARE DSP/M4 — FACT

### 4.1 `dc.hex` = **TI TMS320F2837xD** (F28377D/F28379D, C28x + FPU)
- Intel HEX đánh địa chỉ theo **word 16-bit, big-endian**; flash base word 0x080000; codestart `LB 0x09A678` (Boot-to-Flash).
- 45 954 word (~89.8 KB), 5 đoạn: codestart + bảng dữ liệu @0x084000 + mã chính @0x090010–0x09A84A.
- Chức năng: **vòng điều khiển DC/DC số** (ADC→PI→ePWM), dùng **IQ fixed-point** (0x4000=0.5, 0x7FFF≈1.0…); bảng ramp/sine (soft-start); **không có chuỗi ASCII**; CAN chưa xác nhận.

### 4.2 `CH-D7_CM4.elf` = **STM32MP157 Cortex-M4** (coprocessor bridge)
- Dự án STM32CubeIDE "CH-D7" (user GeYan), GCC 10.3.1.
- **Cầu I/O qua OpenAMP/RPMsg** (kênh `rpmsg-tty-channel`, `/dev/ttyRPMSG0-5`): ảo hoá **CAN-FD (FDCAN1/2) + SPI (SPI1-5) + UART** cho A7.

---

## 5. CẤU HÌNH & DỮ LIỆU — FACT (tóm tắt từ re-config)

- **Bước test** `btstep*.dat` (2120 B/record, magic `VU\xAB\xAA`): profile 5 bước mặc định **CC 30A → CV 52V → xung 300A → đảo áp −52V → CC 30A**; CH1/2/4 giống, **CH3 trống**.
- **Alarm tables** (interface_CAN/485.txt, UTF-8): DCDC告警 **48** · 流程告警 **8** (EPO故障=3, 系统掉电=4, 干接点断开=5) · DCDC步骤 **115** (mã 33=母线启动电压=500V) · DCAC告警 27(CAN)/30(485).
- **DBC 2 lớp**: `DbcMap.xls` (16 kênh CAN→GUID) + `dbc_can_bind.dat` (slot→index 1,3,14,25) + `dbc_*.cfg` (GUID+tín hiệu) + `can_dsp_*.cfg` (J1939 map).
- **Tham số**: `param_N.ini` (400 thanh ghi) · `custom.ini` (64 mode×4×8 bước) · `btprotection*.dat` (ngưỡng bảo vệ float) · `ChannelCfg.ini` (4 block kênh).

---

## 6. KẾT LUẬN & VIỆC CÒN MỞ

**Đã chốt dứt điểm:**
1. **E52 = 5 giây**, gate = **BMS/DBC offline + relay + brownout**; cơ chế ở `libmodbus.so BtProcess`.
2. Tên E52/168/bit-51 nằm ở **màn hình DWIN** (không đọc được từ rootfs).
3. Toàn bộ giao thức Sinexcel + module + firmware DSP/M4 đã được lập bản đồ.

**Còn mở (thứ tự ưu tiên):**
1. **Firmware màn hình DWIN** (để có tên "工步启动超时" + bảng bit→168) — đọc qua UART DWIN DGUS tool hoặc xin Sinexcel.
2. **Firmware AC/DC M114** — dump vật lý (XDS110 + UniFlash, target F2837xD) như phiếu A9-ACDC-DUMP-R01.
3. **Disassembly đầy đủ `dc.hex`** (cần cài extension Ghidra C28x — repo `outlandnish/ghidra-tms320c28x`) để chốt vòng PI + parser lệnh CAN.
4. Đọc các file config runtime (bmsTimeout/peripheralTimeout thực tế) qua SSH.

---

*Hết R02. Bằng chứng thô: `controller-dump\_analysis\`, `re-modules-out\`, `re_fw_out\`, `_analysis\`, `scratchpad-re-protocol\` (local). Giữ nội bộ, không đưa code/SN/DBC ra ngoài.*
