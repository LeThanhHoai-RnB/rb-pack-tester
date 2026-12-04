# R16 — Phản hồi R14 + các phiên BMS im lặng + nợ

> NỘI BỘ Red-Blue. Lập 03/12/2026. Kèm `R16-ho-so-BMS.md` (hồ sơ 28 ID BMS).
> FACT = collection/phiên + giá trị đếm được, hoặc file:dòng code được gọi.

## 0. Phản hồi R14 (nhận các sửa)
- **S1 (`/api/devices` mở TCP)** — **SAI**, nhận. `GET /api/devices` → `Devices(probe:false)`; dò thật là `POST /api/devices/probe` (Operator). Tôi dẫn dòng theo file cũ, xin lỗi.
- **K1/K3** — chủ ý thiết kế mô phỏng, nhận. K2 nhận mức thấp.
- **"BMS sau tủ"** — **BÁC**, nhận: 28 ID nhận trực tiếp trên `4E_U ChanN_1` (FACT, collection GUID).
- **Loopback zlgcan** — nhận: 0 byte trước khung, 13 byte khớp RB, `set_device_tx_echo`=0.
- **`CreateTime` / `EolTestInfoLog`** — đã dùng, xem `R16-ho-so-BMS.md`.

## 1. Dữ kiện mới (FACT, đo từ TestDB)
| Dữ kiện | Giá trị | Nguồn |
|---|---|---|
| Số ID BMS trên ChanN_1 | **28** | 3 collection PASS (2e39fefb/97ec2369/90f1d8a6) |
| CRC-8 J1850 + RC | **23/28 ID** khớp 100% (200 khung/ID) | `R16-ho-so-BMS.md` §2.1 |
| ID KHÔNG CRC/RC | 0x513 (NM), 0x5E0/0x5E1/0x5E2/0x5E3 (Test1-4) | như trên |
| Chu kỳ | nhanh 16–30 ms · trung 50–72 ms · chậm 100–124 ms · thưa 0x493 (1,2 s)/0x513 (0,8 s) | như trên |
| BMS đạt Sys_STS=1 | **~20 s sau KL15, TRƯỚC rest-bus** (phiên 21/05 ch2 PASS) | `EolTestInfoLog` + `97ec2369` |
| **Phiên im lặng** | **5 phiên: barcode "1"/"12" (kênh 1, 11/05) + 3 phiên kênh 3 (21/05)** | xem §3 |
| Collection CAN | **dài, không reset theo phiên** (450be98d: 338.734 khung / 11 phút) | FACT |

## 3. Các phiên BMS im lặng (ưu tiên 2)

### 3.1 Trích log từng phiên (FACT)
| Phiên | Barcode | BMS+ Close | KL15 | Đọc HVIL | Kết quả |
|---|---|---|---|---|---|
| 05-11 03:18 ch1 | **"1"** | 20:18:05.664 | 20:18:07.166 | 20:18:17.169 → **`Receive:BMS_HVIL_STS()` RỖNG** + `[BMS_HVIL_STS]==0 failed` | FAIL |
| 05-11 03:52 ch1 | **"12"** | 20:52:50.969 | 20:52:52.471 | 20:53:02.474 → **`Receive:BMS_HVIL_STS()` RỖNG** + failed | FAIL |
| 05-11 07:43 ch1 | **…K00999 (thật)** | 00:43:34.717 | 00:43:36.218 | 00:43:46.220 → **`BMS_HVIL_STS original: 0`** → `Receive:…(0)` OK | FAIL (bước sau) |
| 05-11 08:04 ch1 | …K00999 | — | — | — | (41443 khung) |
| 05-11 08:15 ch1 | …K00999 | — | — | — | **PASS** |
| 05-11 09:10 ch1 | …K00888 | — | — | — | FAIL |
| 05-12 01:42 ch1 | …K00888 | — | — | — | **PASS** |
| 05-21 10:29 ch3 | …K00085 | — | — | — | `3811711f`=**1242 khung trong 2 s** |
| 05-21 10:31/10:32 ch3 | …K00085 | — | — | — | `c22a1c0d`/`2065cfaa` = **0 khung** |

### 3.2 Nguyên nhân (FACT/INF)
- **Hai phiên "1"/"12" (11/05 sáng)**: `BMS_HVIL_STS` **RỖNG** (không có giá trị) — tức **không có khung BMS nào**. Barcode là **mã thử** ("1","12"), không phải mã pack thật ⇒ **nhiều khả năng chưa cắm pack / BMS**. **INF cao** (khớp "mã thử" + "rỗng").
- **Kênh 3 (21/05)**: phiên đầu `3811711f` có **1242 khung trong 2 s** rồi tắt; 2 phiên sau `c22a1c0d`/`2065cfaa` **0 khung**. Kênh 3 **chưa có phiên PASS nào**. ⇒ Kênh 3 có vấn đề phần cứng/kết nối riêng (INF), không phải logic phần mềm.
- **Phiên 07:43 (pack thật)**: BMS **CÓ** trả lời (`HVIL=0`) — nên phiên này không "im lặng"; nó FAIL ở bước sau. R16 §0 xếp nhầm vào "5 phiên không khung" một phần.

### 3.3 Trong 30 phút trước/sau (FACT một phần)
- `SysLog-utf8.log`: 11/05 có `DBC离线`, `电池欠压`, `DC故障`; 06/04 có `系统掉电`/`电网欠压` + `设备通讯故障`.
- `FaultRecord` (11): `No connection ... 127.0.0.1:10001` — tủ 10001 refused (tủ dịch vụ tắt) ⇒ **có lúc phần mềm mất kết nối tủ**.
- **Kết luận**: hai phiên "1"/"12" gắn với **mã thử + thiếu pack**, không đủ bằng chứng khác.

## 4.1 Nợ — chuỗi StartAction + 0x0118 (FACT một phần)
### StartAction (thứ tự lệnh khi bấm Start)
`BTS.cs:188061-189298` (R02 đã trích): **518→519→529→266→265→280→514→(515/520)→263→267→278→777(0x309)**; pre-actions 0x105/0x106 (DBC), 0x401 (barcode), 0x050B (relay).
- `StartAction` phát `startCmd.cmd = 769 (0x0301)` (start mới) — `BTS.cs:198983`.
- `FileStartAction` phát 777 (0x0309) + đọc `HisStepDataReadFromFile` — **chạy tiếp từ file** (`BTS.cs:187565,188161`).
- **Chưa trọn**: ý nghĩa từng lệnh 0x0211/0x010A/0x0109/0x0118/0x0203 trong chuỗi (R12 nợ) — cần đọc `BTS.cs` quanh 188061-189298 kỹ hơn.

### 0x0118 (SetDBCSignalInf) — layout (FACT field, CHƯA BIẾT packer byte)
`NetConnectHelper.cs:5181-5198`: payload = **`cmd(s16) + guid[40] + lstTemp(byte[])`**.
`lstTemp` = serialize `MapDBCFileStruct` (`BTS.cs:36385-36467`):
```
MapDBCFileStruct { short borate; byte canaddr; short bonum; MapDBCFileUnit[] units; MapDBCMapCheck[] md5; }
MapDBCFileUnit   { int msgid; short msgLen; short sgnum; MapDBCFileSingaleUnit[] signals; }
MapDBCFileSingaleUnit { ushort snAndMult; int Multiplexer; short start_bit; byte sg_size;
                        byte orderAndvtype; double factor, offset, factor1, offset1;
                        byte unitType; double maximum, minimum; byte boxid; short pos; }
```
**CHƯA BIẾT**: thứ tự/kích thước byte khi serialize (có `Marshal`/`BitConverter` hay không), padding, và ví dụ byte 1 message 1 tín hiệu. Cần: tìm hàm `MapDBCFileStruct.ToBytes()` trong `Communication.dll`/`Entity.dll` hoặc capture 0x0118.

## 4.3 R15 — D08 (CAN và BMS) — **đã có đủ dữ liệu, sẽ viết tiếp**
Các dữ kiện cần cho D08 nay đã có:
- Thiết bị CANET: 2× `4E_U` (ZLG, type 17), 10.227.234.5/.6, TCP 4001-4004 (MongoDB `Device`).
- API thật: **ZCAN** (`ZCAN_OpenDevice(17)` → `SetValue work_mode/ip/work_port` → `ZCAN_InitCAN` (config 0) → `ZCAN_StartCAN` → `ZCAN_Transmit`/`ZCAN_Receive`) — `Communication.decompiled.cs:10541-10634`; loopback xác nhận **13 byte/khung**, `set_device_tx_echo`=0.
- Khung TX 16 ID (R09), khung RX 28 ID + CRC/RC (R16-ho-so-BMS §2.1).
- MountCanDevice = bind DBC (`SystemServices:10388-10426`).

## 4.2 Tiếng Anh console RB — đường đi tới trình duyệt
- Chuỗi server sinh trong `Console.cs` (note mô phỏng, lỗi `Err(...)`) → trả JSON qua `Handle` → `ConsoleHtml.cs` hiển thị bằng `esc()`/`tn()`. `tn()` (`ConsoleHtml.cs:121-126`) chỉ dịch mẫu khớp regex.
- **Chuỗi có tới trình duyệt** (qua `SimChannel.Note`/`RunRecord`): `"chưa bắt đầu"`, `"STOP: …"`, `"ABORT: …"` (StartOrchestrator sinh, không qua `tn` nếu hiển thị ở chỗ không gọi `tn`). **Cần xác nhận** route hiển thị (`/api/channels` → trường `note` → `esc(tn(c.Note))` ở `pChan`/`pOver`) — nếu `tn` được gọi thì đã dịch; nếu chỉ `esc` thì chưa.
- **Chuỗi lỗi** (`weak_pass`, `last_admin`…) có `em()` map — OK.

## 6. Kết luận
- **BMS im lặng** ở rig hiện tại giống **hai phiên "1"/"12" (mã thử, không pack)** — không phải lỗi logic.
- **BMS thật** trả lời **~0,2–0,4 s sau BMS+ Close** (R16 §0) và đạt **Sys_STS=1 ~20 s sau KL15, trước rest-bus** (FACT 21/05).
- **28 ID, 23 dùng CRC8 J1850 + RC; 5 không CRC** — cần đối chiếu profile RB.
- **Nợ**: StartAction chain đầy đủ + packer byte 0x0118.
