# R14 — Phản hồi R13 + đào tiếp vì sao BMS im lặng

> NỘI BỘ Red-Blue. Lập 03/12/2026. FACT = file:dòng của code được gọi / đường dẫn + giá trị đọc được. Chưa chắc = INF.
> Đã decompile bằng `ilspycmd`: `Communication.dll`, `SystemServices.dll`, `Entity.dll`, `SystemPlatform.dll` → `_sp-decompiled\`.

## §1.1 DO: PortNumber + PointNumber + IsPointOpen → bit PCI-1734 — **RB ĐÚNG** (FACT)

`Communication.decompiled.cs:7631-7651` (`WriteDo(Command)`):
```
port = (PortNumber − 1) + (PointNumber − 1) / 8      // :7637
bit  = (PointNumber − 1) % 8                          // :7638
```
`InitializePortState` (:7653) đọc byte port hiện tại, kiểm `DirectionMask`/`DoDataMask` (bit phải là output), trả `DoBitInformation((data>>num)&1, port, num, hex, isOpen)`.
`WriteDo(DoBitInformation)` (:7701-7746): nếu `IsOpen == IntToBoolean(BitValue)` → không đổi; ngược lại `BitValue = ~BitValue & 1` rồi **read-modify-write**: `num = portHex; num &= ~(1<<bit); num |= newBit<<bit; instantDo.Write(port, num)`.

⇒ (PortNumber=1, PointNumber=N) → **global bit = N − 1**, port = bit/8. **RB `Pci1734Do.BitOf = (ch−1)·8 + line` là ĐÚNG** (CH1 C1=0…KL15=3, CH2=8..11, CH3=16..19, CH4=24..27).
**`IsPointOpen = true` → bit = 1** (mức cao). RB `SetLine(...,true)`=bit 1 — ĐÚNG.
**Lưu ý**: Haosen read-modify-write cả byte port (giữ bit kênh khác). RB `IDigitalOut.SetBit` phải làm tương tự — nếu RB ghi đè cả byte thì có thể tắt nhầm kênh khác (cần xem `HwDrivers.SetBit`).

**Giả thuyết "RB đóng nhầm relay" = BÁC** (map đúng).

## §1.2 LoopConditions — loop KHI đúng, hết Timeout → chạy tiếp (FACT)

Code: `SystemServices.decompiled.cs:5678-5700` `LoopCondition` → `DynamicCondition(cond) ? 1 : -1`.
`CheckInstructionLoopCondition` (:5927-5947): **case 1 (đúng) → trả mã 2 = LẶP lại instruction**; **case −1 (sai) → break → đi tiếp**.
`DynamicCondition` (:5728-5767): thay biến từ `VariableCache`; **nếu biểu thức còn `[` (biến chưa có giá trị) → return false** (:5735-5737); nếu không, chạy V8 `Evaluate` → bool.

**Log thật** (`MongoDB TestDB.EolTestInfoLog`, 2026-04-06 12:24, kênh 1, barcode 1111):
```
ReadStatus-BMS_HVIL_STS → BMS_HVIL_STS original: 0 → LoopCondition([BMS_HVIL_STS]!=0) → JudgmentCondition([BMS_HVIL_STS]==0) → Receive:BMS_HVIL_STS(0)
ReadStatus-BMS_HVOnOff_STS → original: 0 → LoopCondition([BMS_HVOnOff_STS]!=1) ×3 (cách 5s) → JudgmentCondition([BMS_HVOnOff_STS]==0) → Receive(0)
ReadStatus-BMS_Sys_STS → original: 1
```
⇒ **Loop chạy KHI điều kiện ĐÚNG**; **hết Timeout (15 s = 3×5 s) thì CHẠY TIẾP**, không đánh hỏng.
⇒ **Bước 5 CÓ LoopCondition thật** (bản dump MongoDB `Scheme.Steps[].LoopConditions` rỗng — bản đó là **template**, còn bản chạy là bản đã gắn điều kiện từ `Instruction`).
⇒ **Bước 5 ĐỌC ĐƯỢC giá trị BMS (0/0/1) TRƯỚC bước 6 (rest-bus)** → **BMS đã phát CAN ngay sau BMS+/KL15**, không cần rest-bus để bắt đầu nói.

## §1.3 MountCanDevice — chỉ bind DBC phía PC, KHÔNG gửi gì tới CANET (FACT)

`SystemServices.decompiled.cs:10388-10426` `MountCanDevice`: lấy `device`, nếu `CommnuicationType==ZCAN` và `device is ZLGCanComm` → `CreateDbcMatch(...)` (gắn DBC tín hiệu vào kênh) → trả "OK". **Không có lệnh CAN nào ra dây.**
`CreateDbcMatch` (:10477+): tìm `TestScheme.MountCanDevices` theo `DeviceId==can.DevID && BindChan==sender.Channel`.

**Init CAN thật** nằm ở `ZLGCanComm` (`Communication.decompiled.cs:10541-10567`):
- `ZCAN_CHANNEL_INIT_CONFIG`, **`if (!isNetCan)` mới set `can_type/filter/acc_code/acc_mask/mode`**; với `NetCan=true` (CANET-TCP) → **cấu hình để mặc định**, tức **PC KHÔNG đặt baud**; CANET giữ baud trong thiết bị.
- `Method.ZCAN_InitCAN(...)` (:10567) — **dùng ZCAN API (zlgcan.dll/CANFDNET.dll), không phải VCI** (`CANET_TCP.dll`).
- Có `ZCAN_SetValue(.../initenal_resistance, "1")`, `filter_clear/mode/start/end/ack` — **chỉ khi `isUsbCanfd`** (:10574-10602), không áp cho CANET-TCP.
- RX: `ZCAN_GetReceiveNum` + **`ZCAN_ReceiveFD`** (:10620) và **`ZCAN_Receive`** (:10634) → `UDSService.CacheFrameOrUDS` + `OnCanFrameReceived`.

⇒ **RB dùng TCP thô 13 byte (VCI-style); SystemPlatform dùng ZCAN (`ZCAN_InitCAN`/`ZCAN_Receive`)**. Đây là **khác biệt transport tiềm năng** — nếu `zlgcan.dll` ZCAN-CANETTCP đóng gói khác VCI 13B thì RB sai. **INF** (cần capture/loopback ZCAN).

## §2 Bằng chứng BMS từng nói chuyện TRÊN MÁY NÀY — **CÓ** (FACT)

**MongoDB `TestDB.EolTestInfoLog`** (25 bản ghi), phiên 2026-04-06 19:24Z (12:24 giờ VN), **kênh 1, barcode 1111**:
| Bước | Tín hiệu | Giá trị |
|---|---|---|
| ReadStatus | `BMS_HVIL_STS` | **0** |
| ReadStatus | `BMS_HVOnOff_STS` | **0** |
| ReadStatus | `BMS_Sys_STS` | **1** |

⇒ **BMS ĐÃ trả lời trên máy này** (Sys_STS=1 = sẵn sàng), lúc 2026-04-06 12:24, **kênh 1**. Các phiên 12:29/12:31/12:33 cùng ngày cũng vậy (barcode 11/11/111).
`EolDataReport` (25 bản ghi) cùng ngày: barcode 1111 PASS, 11 FAIL; **Index_CAN** trỏ collection GUID (lịch sử CAN).
`FaultRecord` (11): `No connection could be made ... 127.0.0.1:10001` (tủ 10001 refused).
`LogInfo` (990): nhật ký hệ thống.
`CanDebug\*.log` = **chỉ TX** (`SaveCanLog` chỉ thêm `CacheId` — `SystemServices:10428-10458`), không có RX.

**Kết luận một câu**: **máy này ĐÃ từng nhận khung BMS** — phiên 2026-04-06 12:24, kênh 1 (Sys_STS=1). Vậy BMS im lặng hiện tại là do **môi trường/đường truyền của rig hiện tại**, không phải do code.

## §1.4 Giá trị [BMS_…] lấy từ đâu (FACT một phần)
- RX: `ZCAN_Receive`/`ZCAN_ReceiveFD` (`Communication:10620/10634`) → `UDSService.CacheFrameOrUDS` + `OnCanFrameReceived`.
- Decode: `CreateDbcMatch` (`SystemServices:10477+`) gắn DBC tín hiệu vào kênh; giá trị vào `VariableCache` (dùng bởi `DynamicCondition`).
- **ChanN_2** (`4E_U ChanN_2`) = bus phụ; scheme `AppendCycleMessage_VF3` chỉ gắn `ChanN_1` ⇒ **rest-bus đi bus 1**; bus 2 có thể là bus BMS/VCU thứ hai (chưa chốt — INF).

## §3 Review UI (đọc code) — CHỈ LỖI/THIẾU

### 3.1 Bảng route × vai trò (Console.cs)
| Route | Method | Need | Đổi trạng thái? | Ghi chú |
|---|---|---|---|---|
| `/api/me` | GET | (auth) | không | trả `role:"Admin"` khi `--no-auth` |
| `/api/setup` | POST | (auth) | tạo admin | chỉ khi `Count==0` |
| `/api/login` | POST | (auth) | session | rate-limit 5/60s |
| `/api/logout` | POST | (auth) | xoá session | |
| `/api/channels` | GET | Viewer | không | |
| `/api/sim/start` | POST | **Operator** | **chạy mô phỏng** | Viewer không gọi được ✔ |
| `/api/sim/stop` | POST | **Operator** | dừng | |
| `/api/runs`,`/api/run` | GET | Viewer | không | |
| `/api/devices` | GET | **Viewer** | **MỞ TCP thật tới CANET/Victor/tủ** | ⚠ Viewer dò được thiết bị (TCP connect) — "Nên sửa": thêm tham số `?probe=1` chỉ Operator, hoặc chỉ Operator mới dò |
| `/api/flows`,`/api/flow`,`/api/validate` | GET/POST | GET=Viewer, POST=Operator | lưu/xoá flow | |
| `/api/selftest`,`/api/wizard-*` | POST | Operator | mock | |
| `/api/users*`,`/api/audit` | GET/POST | **Admin** | tạo/xoá user | ✔ |
| `/api/password` | POST | Viewer | đổi pass | ✔ |

**Lỗi/thiếu**:
| # | file:dòng | Tình huống | Kết quả sai | Mức |
|---|---|---|---|---|
| S1 | `Console.cs:121-124` (Need) + `:66` | Viewer (chỉ đọc) gọi `/api/devices` | **mở TCP tới CANET .5/.6:4001/4003 + `*IDN?` Victor** — có thể chiếm kết nối CANET 1-client, đứt test đang chạy | **Nên sửa** |
| S2 | `Console.cs:74-87` `/api/setup` | chưa tạo admin, console lộ ra LAN | kẻ lạ tạo admin | Gợi ý (chỉ nghe localhost) |
| S3 | `Console.cs:92-102` `_fails` | (đã kiểm lại: `_fails = new(StringComparer.OrdinalIgnoreCase)` — U4 R13 SAI, xin lỗi) | — | ✅ |

### 3.2 Tiếng Anh — chuỗi máy chủ sinh mà `tn()` KHÔNG dịch
`ConsoleHtml.cs:121-126` (`NT`) chỉ khớp ~10 mẫu. Các chuỗi sinh ở `Console.cs`/`FlowRunner` **không khớp**:
- `"Kênh đang chạy"` / `"kênh 1..4"` (`Console.cs:79,80`)
- `"mô phỏng"` / `"ĐANG MÔ PHỎNG"` banner, `"kết nối OK"`…
- Note bước `"bước N/M 'X' CC"`, `"SOC đứng khi sạc (Δ=…)"`, `"nhiệt tăng …"` — có trong `NT` nhưng **thiếu** `"hết bước → hoàn tất"`? (có) — còn **`"đọc được, tín hiệu=đóng"`** (có). **Thiếu**: `"chưa bắt đầu"`, `"STOP: dừng chủ động"`, `"STOP xong: Sys_STS=6…"`, `"ABORT: …"` (StartOrchestrator sinh) — **Nên sửa**.
- Lỗi server: `"weak_pass"`, `"last_admin"`, `"self_delete"`, `"setup_done"` có `em()` map — OK.

### 3.3 Số liệu — lỗi số học
| # | file:dòng | Lỗi | Mức |
|---|---|---|---|
| K1 | `Console.cs:102-105` `SimRun` | `Ah += Math.Abs(cur)*dtS/3600` — **Abs nên xả cũng cộng Ah** (nếu muốn "Ah nạp" thì sai dấu) | Gợi ý |
| K2 | `Console.cs:140-141` `RunDetail` | `stride = recs.Count/600`; nếu `recs.Count < 600` → `stride = 0` → `Math.Max(1,0)=1` OK; nhưng **`points` lấy mẫu đầu tiên mỗi stride → bỏ mẫu cuối**, "thời gian bước cuối" có thể thiếu | Gợi ý |
| K3 | `Console.cs:118` | PASS/FAIL dùng `PassFail.Evaluate(... new PackLimits())` — **giới hạn rỗng** → mọi giá trị đều PASS (mô phỏng) | Nên sửa (nếu muốn FAIL thật) |

### 3.4 Đầu vào xấu
- `/api/sim/start` flow name: `r.Flow.Where(IsLetterOrDigit||'-'||'_')` (`Console.cs:82`) → chặn `../`, `<`; OK.
- `/api/run?id=`: `id.Where(IsLetterOrDigit||'-')` (`Console.cs:128`) → chặn `../`; OK.
- `/api/users` name: `NameOk` (`Console.cs:58`) chặn `<`, `../`; OK.
- Barcode: chỉ lưu chuỗi, hiển thị qua `esc()`; OK.
- **Không thấy đường nào tới filesystem không qua sanitize** (FACT).

### 3.5 So Haosen — 5 thứ vận hành cần mà RB thiếu
1. **Màn hình alarm hiện tại + lịch sử alarm** (Haosen: 65-slot DC/AC, `CommonLib.cs:19810`; RB không có).
2. **Bảng tín hiệu DBC (map tín hiệu → biến)** (Haosen: `WorkBuildEdit` DBC page; RB không có UI).
3. **Cấu hình thiết bị (CANET/Victor/PCI-1734)** (Haosen: `TcpDevConfig.ini`/Device page; RB chỉ "kiểm kết nối").
4. **Chạy/Stop phần cứng từ UI** (Haosen có nút Start/Stop; RB cố ý chưa — nhưng nghiệm thu cần).
5. **Lịch sử theo tín hiệu BMS (SOC/Sys_STS/cell)** (Haosen có realtime + history; RB chỉ V/I/T/SOC mô phỏng).

## §4 Nợ R12/R13
- **R12 §1 (StartAction 0x0211/0x010A-0x0109/0x0118/0x0203)**: chưa làm (R14 ưu tiên BMS).
- **DBCSignals.ver/id**: chưa đọc `DBCAnalysis.cs:9718-9722`.
- **Packer byte 0x0118**: chưa tìm được hàm struct→byte[].

## Kết luận §1 (quan trọng nhất)
1. **DO RB ĐÚNG** (port/bit/IsPointOpen) — không phải nguyên nhân.
2. **BMS ĐÃ trả lời** (2026-04-06, kênh 1, Sys_STS=1) — trên máy này (OP1/MongoDB).
3. **Nghi vấn kiến trúc lớn (INF)**: BMS có thể nằm **sau TỦ 192.168.1.20** (tủ đọc BMS rồi báo qua 0x1001/0x1004), còn **CANET 10.227.234.5/.6 là bus VCU**. Nếu đúng, `--rig-bms-connect` nghe CANET sẽ **không bao giờ** thấy BMS → phải đọc 0x1001/0x1004 từ tủ (10001). **Cần kiểm chứng**: capture 4001-4004 khi tủ online có 0x215 không; hoặc đọc 0x1001 khi tủ online.
4. **Transport**: SystemPlatform dùng **ZCAN** (`ZCAN_InitCAN`/`ZCAN_Receive`), RB dùng TCP thô VCI-13B — nếu ZCAN-CANETTCP khác VCI thì RB sai (INF).
