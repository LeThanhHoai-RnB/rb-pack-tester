# rb-cabinet-host — App PC thay HSBT/BTS (Haosen) cho tủ Sinexcel hiện có

> **CLEAN-ROOM Red-Blue.** Giao thức tái hiện từ đặc tả **đã khảo sát** (interoperability), KHÔNG chép code Sinexcel/Haosen. Kiến trúc tổng: `../HAOSEN-REPLACEMENT-ARCH.md`.
> **AN TOÀN:** P0 **CHỈ ĐỌC** — không hiện thực lệnh GHI nào. Lệnh ghi (Start/relay/map DBC) sẽ chỉ bật ở P1+ **trên RIG có E-STOP**, không bao giờ tủ vận hành.

## Trạng thái = **P0 (nền)** — xong & verify
- **Frame codec Sinexcel** (`SxProtocol.cs`): `[0xEF×8][len u16][body][0xEE×2]`, body đọc `[00][sn][01][01][cmdLo][cmdHi][00][00]`. **Verify byte-exact** với khung `0x3020` đọc thật trên tủ A9.
- **Bề mặt lệnh** (enum `SxCmd` từ `A9-controller-feature-map`): 10001 (LifeSync/DeviceInfo…), 10004 DevGdb (0x3011/13/14/3020/3101/3102/3019). Lệnh GHI đánh dấu + **chặn dựng khung** (`SxReadable.IsWrite`).
- **Trạng thái kênh** (`ChannelStatus`) + **giải mã DC alarm** (`DcAlarm`: bit51=E52, bit60=mất nguồn…).
- **Transport** (`SxClient.cs`): `SxTcp` (đọc khung 10001/10004) + `SxLifesync` (nghe UDP 10000) + `SxLifesyncPinger` (nhịp LifeSync).
- **Monitor** (`Program.cs`): đọc version + nghe realtime, in hex + chuỗi ASCII.

## Chạy
```bash
cd cabinet-host
dotnet run -c Release --selftest              # kiểm codec (KHÔNG cần tủ) -> == PASS ==
dotnet run -c Release --monitor 192.168.1.20 --secs 15   # đọc 0x3020 + nghe realtime (CHỈ ĐỌC)
```
> `--monitor` phải chạy trên máy nối được link tủ (Ethernet 2 = 192.168.1.50 ↔ tủ .20). An toàn: chỉ gửi khung ĐỌC + nghe UDP.

## Xác minh
- `dotnet build`: **0 warning/error**. `--selftest`: **PASS** (codec vs khung thật, parse, chặn lệnh-ghi, alarm decode).

## Realtime (`SxRealtime.cs`) — PORT từ `A9-cabinet-probe/parse-rt.ps1` (TÁI DÙNG, không derive lại)
- Khung: `[0xEF×8][len@8][Ver@10][SN@11][Num@12][Idx@13][payload@14..]`. **Gói dài PHÂN MẢNH** (0x1001 ~1992B = 2 mảnh) → **ghép theo SN, Idx 1..Num** (`SxRealtime.Scan`).
- **Dispatch** `0x1001` per-channel · `0x1002` aux · `0x1004` BMS · `0x1005` value.
- **Decode1001** (offset port đúng parse-rt.ps1): ch/status/stepId/stepNum/stepType/stepRt/run/V/I/T/AC/DC alarm/alarmFlag. **BMS không-pack** = cell −1.0.
- **Verify**: `--parse A9-cabinet-probe/estop2-*/udp-raw-*.bin` cho ra **KHỚP** `realtime-*.csv` đã giải mã sẵn (CH1/2/4 Complete 5/5, CH3 ErrRestart 1/0, BMS no-pack).

## Dashboard "phần xem" (`Dashboard.cs`) — hoàn tất
> Thay màn giám sát HSBT. Web `--dashboard` (demo/thật), CHỈ ĐỌC. Cột: **Kênh · Trạng thái · V · A · T°C · Bước · Cảnh báo · Giới hạn**.
- Live từ `0x1001` (status/V/I/**T**/**step** id/num/type+runtime) + **cảnh báo DC đã decode** (E52…) qua `DcAlarm.Decode` + **cửa sổ giới hạn** đọc 1 lần từ `0x3014` (SxGdb). Nhịp realtime + version + cờ BMS no-pack.
- **D2 sparkline xu hướng V** mỗi kênh (SVG inline từ history 60 điểm).
- Dùng **chỉ dữ liệu đã giải mã sẵn** (không khảo sát lại, không bịa — bỏ SOC vì chưa có nguồn khi không pack).
- Chạy: `--dashboard --demo` (xem UI không cần tủ) · `--dashboard --monitor <ip>` (tủ, CHỈ ĐỌC). Verify UI qua demo + browser.
- Dùng: `dotnet run --parse <udp-raw.bin>` (offline, verify) · `--monitor <ip>` · `--dashboard --monitor <ip>`.

## DevGdb 0x3014 (`SxGdb.cs`) — cửa sổ kênh, TÁI DÙNG gdb-info.json (không re-derive)
- Record 1202B: `[Id u16]` rồi **mảng double @ offset 2+k·8**. Values[0..5] = Vcao/Vthap/I+/I-/P+/P-.
- **Verify** (selftest #7): CH1 bóc ra `[390,320,53,−53,21000,−21000]` **khớp** `A9-cabinet-probe/A1-100802/gdb-info-*.json`.
- Monitor đọc 0x3014 sau version và in giới hạn mỗi kênh.

## DevGdb 0x3011/3013 module (`SxGdb` + `--gdbmod`) — byte-map từ DWARF (SPEC-offset DeepSeek)
- **0x3011 DC** (`DcModuleInfo` 224B): Module@0 · CommStatus@2 · WorkState@6 · versionVol@8 · versionCur@16 · CPLD@24 · DSP@32 · **TempC@40** · **BusVolt@48** · **Current@64** · BatteryVolt@72 · **Alarm@144 (i64, 48-bit)** · PortVolt@152.
  - **SỬA gdb-info.json**: @8/@16 tên DWARF = `versionVol/versionCur` (KHÔNG phải VRating/IRating); định mức 1000V/150A đến từ `conf-dcdc/*.ini`, không từ record này.
  - **Verify `--gdbmod` trên capture thật**: 4 DC module T=40°C, Vbus~1094, I=0, CPLD=1018, DSP=471, alarm=0 — khớp gdb-info.json. `ModuleAlarm.DecodeDc` (bit6=pin chưa nối, bit19=E-STOP, bit26=đảo cực…).
- **0x3013 AC** (`AcModuleInfo`): Module@0 · CommStatus@2 · **analog[]@6** (gdb-info thấy ~41 value > 27 trong spec). Vdc=analog[4], Idc=analog[5] (thật ~1100V). **Alarm offset CHƯA CHỐT** (record >27 analog) → chưa bóc.
- Selftest #18 verify DC field + alarm bit. Monitor đọc 0x3011/3013 sau 0x3014.

## DevGdb 0x3101/3102 lịch sử (`SxGdb` + `--gdbhist`) — đáp TEXT, XÁC MINH file thật
- Header 12B: `cmd2 + ret4 + textLen4(LE) + pad2`, rồi TEXT. Đáp rất lớn (70–92KB) ⇒ **phân mảnh TCP** (như 0x1001): đọc LIVE cần ghép mảnh (xem "Còn lại").
- **0x3101 lịch sử chạy**: `[NEXT]/[SIZE]/[RECORD]`, record `idx/codeA/codeB/codeC/start/end/flag` (end=`---`/trống = đang mở). Verify: file thật **next=877, 876 bản ghi**.
- **0x3102 nhật ký đổi tham số**: `[NEXT]/[SIZE]` + dòng tiêu đề cột, record `index/OperateTime/OpearateType/OperateName/ModuleNum/RawValue/ModifiedValue` (tên gốc tủ). **OperateName = GB2312** (giữ raw; render tiếng Trung cần CodePages — tuỳ chọn). Verify: file thật **1000 bản ghi**.
- Verify offline: `--gdbhist <gdb-hex.txt>` (chỉ đọc capture khảo sát). Selftest #16 dùng dữ liệu tổng hợp.
- **Đọc LIVE** (`SxTcp.ReadLargeGdb`): đáp lớn >64KB **phân mảnh TCP** → đọc tới idle rồi **ghép mảnh bằng `SxRealtime.Scan`** (SN/Idx) → decode. Monitor in `0x3101/3102 LIVE: next/size/records`. Selftest #24 verify ghép 2 mảnh → DecodeHistory.
- **F3 render OperateName** (`Gb2312.Decode`): oplog thực là **UTF-8** (không phải GB2312) → decode **in-box, không cần gói** (vd `充电容量增量电压变化`). Console UTF-8. Cờ `-p:RbCodepages=true` chỉ thêm fallback GBK.
- **D1 backend SQLite** (`SqliteHisStore`, cắm `IHisStore`): bật `-p:RbSqlite=true` (gói Microsoft.Data.Sqlite). Default = FileHisStore zero-dep.

## P1 (nền) — Device I/O + E-STOP guard (lệnh-GHI, FAIL-SAFE) — xong lớp logic
> **CHƯA chạy tủ thật.** Chỉ validate MOCK offline. Lệnh-ghi tới tủ chỉ bật trên **RIG có E-STOP nối dây**, KHÔNG tủ vận hành.
- **SafetyGuard** (`SafetyGuard.cs`): cổng cho mọi lệnh-ghi. FAIL-SAFE 3 điều kiện (ARM chủ động + E-STOP còn + interlock ok). Mất E-STOP giữa chừng = **TRIP chốt** (phải Reset). Lỗi đọc E-STOP = coi như mất. Trên clone (không COM5) chặn hết — đúng thiết kế.
- **Device I/O interface + mock** (`DeviceIo.cs`): `IDigitalOut` (PCI-1734 32 DO) · `ICanPort` (CANET) · `IEstopSource` (COM5) → test logic **không cần HW**. Driver thật hiện thực interface ở lớp riêng (Advantech PC).
- **Pci1734Do** (`Pci1734Do.cs`): map DO theo khảo sát (ch base=(ch-1)*8: C1/R1/BMS+/KL15; đèn DO4-7). `WakeBms`/`DropChannel`/`SetSignal` — **mọi set qua guard**.
- **CanetPump** (`CanetPump.cs`): bơm ID BMS theo nhịp (đồng hồ ảo → test offline) để đánh thức pack. **CLEAN-ROOM: không nhúng DBC khách** — payload nạp từ ngoài lúc chạy. Qua guard.
- **Verify** (selftest #8-10): guard fail-safe/trip-latch · map DO (ch3 C1=16, ch4 KL15=27) + gating · nhịp bơm. Xem luồng: `dotnet run --p1demo`.

## P1 driver THẬT (`HwDrivers.cs` · `Pci1734Daq.cs` · `SerialDrivers.cs`) — khung xong, chờ RIG
> Hiện thực interface P1 lên HW thật. **CHƯA validate** (cần rig có E-STOP). Chi tiết + checklist bring-up + điểm **ĐỐI CHIẾU RIG**: **`DRIVERS.md`**.
- `CanetTcp` (:4001-4004, ZLG CANET-2E-U **14B TCP**, ID 29-bit LE + channel — chốt qua RE) · `VictorScpi` (TCP :8010) — build mặc định (in-box).
- **BMS frame-guard** (`BmsSim`/`Crc8`): **Byte1[3:0]=rolling counter (nibble THẤP — theo DBC gốc, RE DeepSeek R02)**, Byte0=**CRC8 J1850 (ứng viên)**. Selftest #17 vector `93 05 0D 7A 0D 7A 00 00`. **Tủ A9 KHÔNG kiểm Byte0** (E52 = timeout nhịp, không do checksum) — checksum chỉ cần cho pack thật; chốt bằng 1 trace CAN-FD.
- `SerialEstop` COM5 (poll 50ms, fail-safe) · `Dwst5Modbus` COM6 (interlock) — cờ `-p:RbSerial=true`.
- `Pci1734Daq` (DAQNavi, mở→32 DO=0) — cờ `-p:RbDaqnavi=true` + `Automation.BDaq.dll`.
- **Codec thuần verify offline** (selftest #11-12): Modbus CRC (vector chuẩn 0x4B37) + ZLG encode. Clone build mặc định vẫn PASS.

## P2 DBC engine (`Dbc.cs` · `BmsSim.cs`) — xong lớp engine
> Nạp **DBC KHÁCH lúc chạy** (file ngoài) → pack signal → bơm qua CanetPump. **CLEAN-ROOM: KHÔNG nhúng DBC khách** vào source.
- **Parser DBC chuẩn** (`Dbc.Parse`): BO_/SG_/GenMsgCycleTime; ID 11/29-bit; factor/offset/min/max/unit/signed.
- **SignalCodec**: pack/unpack **Intel (@1 LSB-first)** + **Motorola (@0 sawtooth, startBit=MSB)** + signed sign-extend. Verify vector tự tính (selftest #13-14).
- **BmsSim**: `Set(msg,sig,phys)` + `Register`/`RegisterAllCyclic` → payload sinh **lúc phát** (giá trị mới nhất), mặc định an toàn (HV off, I=0). Qua guard. **Orchestrator `Advance` gọi `pump.Tick` (A1)** suốt BmsWaking→Started → khung BMS thật sự phát qua CANET (trước chỉ `Reset`, 0 khung).
- **Orchestrator A3/A4** (`StartConfig.Steps/Limits/HvReqSignals`): tới `OcvChecked` **NẠP RECIPE** `SetStepInfo 0x0201` + `AddStep 0x0202` **TRƯỚC** `FileStart 0x0301` (trước đây FileStart file rỗng bước); `HvRequested` **set tín hiệu VCU HvReq** (tên từ pack-profile) vào khung CAN đang bơm qua `BmsSim.Set` (trước là no-op). Cả hai dep optional (null = giữ hành vi cũ).
- **LiveFeedback B4** (`ICabinetFeedback` thật, thay `MockFeedback`): `UpdateRealtime(buf,ch)` bóc **0x1004** (có cell → `BmsOnline`) + **0x1001** (áp kênh → `PackVolt`); `UpdateFromBms(dbc,frames,map)` giải mã **HVIL/Sys/HV** từ khung BMS đọc về CANET qua DBC (`BmsFeedbackMap` — tên tín hiệu từ pack-profile, clean-room). Trước B4 các field này là setter trơ, không ai nạp. Vòng rig: đọc realtime tủ + `CanetTcp.ReadFrames` → Update → `orchestrator.Advance`.
- **SxTcpWriter** (A2): `ISxWriter` THẬT qua TCP 10001 (`Connect`/`Send`/`ReadReturn`) cho orchestrator/WMS chạy RIG — thay `MockWriter`. Mọi phát bọc `GuardedWriter`. CHỈ chạy trên RIG có E-STOP.
- **VictorCrashSignal** (`ICrashSignal`, sửa H19): Victor AFG phát **crash-PWM 4,17Hz/12V/~85% duty** (=No Crash) qua SCPI; mất tín hiệu → BMS cắt HV. `On()` ĐỌC LẠI `OUTP?` (poll settle ~1-2s — thực đo Victor 2015H) xác nhận đang phát, không "bật rồi thôi" như Haosen. Orchestrator gate pha HV theo crash-PWM: PrechargeC1 bắt buộc `On()` xác nhận mới cấp HV; HvOn kiểm `IsOn` liên tục, mất → Abort; Abort/Stop → `Off()`. CLI `--victor-crash <ip>` test trên rig (đã xác nhận OUTP?=ON trên Victor SN 102139615).
- **Verify**: selftest #13-15 (bit-order, factor/offset, parse, bơm). Parser chạy **DBC khách thật: 99 msg / 848 sig**. Xem: `--p2demo` · liệt kê DBC khách: `--dbc <file>` (chỉ đọc).

## P2 lớp GHI — chuỗi Start (`SxWrite.cs` · `StartOrchestrator.cs`) — xong FSM, chờ rig
> **NGUY HIỂM — lệnh năng lượng/Start tới tủ.** Mọi phát qua `GuardedWriter`+SafetyGuard. **CHỈ chạy trên RIG có E-STOP.** Hiện validate MOCK offline.
- **SxWrite** (encoder): `BuildWrite` khung GHI `[EF×8][len][00 sn 01 01][cmd][payload][EE×2]`. Encoder **byte-exact**: `FileStart` 0x0301, `BindCanToChannel` 0x0106, `SetStepInfo` 0x0201 (384B), **`AddStep` 0x0202** (encode bước từ flow — GIAO THỨC HAOSEN byte-exact: header `guid+StepCount+startStepId+StepLen`, mỗi step `stepId+bodyLen+body`, body = stepName(1)+4×param{len+type+radio+val}+cutoffs+cyc+rec+adv. stepName WorkTypes: CC+=1/CC-=5/CV+=2/CCCV+=4/Rest=11/Pulse=10/CR+=18/DCIR=17; cutType CutTypes: Time=1/V=2/I=3/Cap=4/ENG=5/Tmp=6/ΔV=10/cellVmax=18/cellVmin=19; cmp ≥=0/≤=1; jumpTpye Next=0/Stop=1/Goto=3; Power/DCIR cắt PC-side). `Drycontact` 0x050B header.
  - **CHỜ R05** (đã giao DeepSeek): mã Cutoff **SOC** (nhóm Cell high16=4), **StepParam.type** chính xác, **comparison nibble** — hiện INF, cần 1 lượt objdump thêm.
- **StartOrchestrator** (FSM): mở relay → map DBC(0x0106) → BMS+ → chờ 1,5s → KL15 → bơm BMS → chờ BMS online + HVIL/Sys_STS → cách điện → C1 → HvReq → chờ HV ON → **so OCV [356–380V]** → `FileStart(0x0301)`. **E-STOP trip bất kỳ lúc nào → ABORT: tắt DO trực tiếp** (bypass guard, OFF luôn an toàn) + dừng bơm.
- **Verify** (selftest #19): FileStart byte-exact; GuardedWriter chặn khi chưa ARM; orchestrator tới Running (phát FileStart+map DBC, bật BMS+/KL15); E-STOP giữa chừng → ABORT tắt DO.

## Pack nâng cao (`PackRouter.cs` · `DynamicPack.cs`) — B1/B4/B5
- **B1 auto-detect**: `PackRouter` PN(BarCode)→model+hồ sơ theo bảng `pn-map.json` (LOCAL); **từ chối** PN cũ/lạ (vd BAT69011000AA).
- **B4 PASS/FAIL theo model**: `PassFail.Evaluate` so SOC sau/cell/nhiệt/cách điện/alarm với giới hạn model → PASS/FAIL + lý do.
- **B5 emulator pack ĐỘNG**: `DynamicPack` coulomb (dòng→SOC→áp), nạp vào BmsSim → test không cần pack thật, SOC phản ứng dòng. Verify selftest #30-32.

## Hồ sơ pack đa-model (`PackProfile.cs` · `--bms-profile`) — nạp runtime, clean-room
- **Schema JSON** 1 model: `model`, `frameGuard`, **`limits`** (structure/dbc/status + OCV trước-sau/SOC/cellV/tempC/packV/HVIL + chargeCurrentA/cvVolt/socTargetPct/maxSeconds), `pump[]` (ID bơm), `signals[]` (giá trị online).
- `Apply(dbc,sim)`: đặt tín hiệu + đăng ký ID bơm; `ApplyLimits(StartConfig)`: nạp cửa sổ OCV vào orchestrator. `--bms-profile <json> [--dbc <f>]` in hồ sơ + áp.
- **CLEAN-ROOM**: engine + `profiles/example.json` (mẫu tổng hợp) trong repo; **hồ sơ model THẬT (giới hạn VinFast) để NGOÀI repo, KHÔNG commit** (bảo mật) — nạp lúc chạy.
- `status:"pending"` cảnh báo giá trị chưa VinFast xác nhận → không chạy thật khi chưa chốt. Selftest #20.

## P3 Flow engine (`Flow.cs` · `--flow`) — executive mỗi kênh
- **Mô hình recipe** (`TestFlow`/`TestStep`): bước **CC/CV/CP/CR/CCCV/Rest/Loop** + setpoint (dòng/áp/công suất) + danh sách **cutoff**.
- **Cutoff**: Time/Voltage/Current/Capacity/SOC/Temp/CellVMax-Min, so ≥/≤, hành động **Next/Stop/JumpTo**.
- **FlowRunner** (FSM 1 kênh): `Tick(StepMeas, nowMs)` đánh giá cutoff theo đo realtime → chuyển/nhảy/**lặp** (Loop N chu kỳ); `Setpoint()` = giá trị tủ cần áp. **Trần an toàn C2** (`maxStepSeconds`/`maxTotalSeconds`): bước thiếu cutoff / cutoff không đạt vượt ngưỡng → `Error` (không sạc vô hạn); nạp từ `PackLimits.MaxSeconds`. Dùng cho dry-run PC hoặc theo dõi tiến trình khi tủ chạy (map StepId 0x1001).
- **Verify** (selftest #21): CC→Rest→CC + Loop ×1 = 2 chu kỳ chạy tới Complete; cutoff Stop/JumpTo. Dry-run: `--flow flows/example.json`.
- **Nạp bước xuống tủ** (0x0202 TransportStepData) = lớp GHI riêng — **chờ DeepSeek R03** (đuôi disasm 0x0202).

## License phần mềm (`License.cs`) — ký số RSA + feature gating (C1-C3)
- **RSA-2048**: RB ký bằng khoá riêng, app kiểm bằng khoá công (nhúng). Node-lock **MachineId** (hash tên máy+MAC) + **hạn dùng** + **gói tính năng**.
- Từ chối: chữ ký sai (license giả/sửa), hết hạn, sai máy. `License.HasFeature` gate theo gói.
- CLI: `--license-genkey [dir]` (rb-private/public.pem) · `--license-sign <licensee> <days> <features> <priv.pem> [out] [--machine ID]` · `--license-check <lic.json> <pub.pem>`. Verify selftest #28.

## Audit log (`Auth.cs AuditLog`) — truy vết ai làm gì (E1)
- Ghi CSV `time,user,action,detail` (gắn Auth). `Record()` / `Tail()`. Verify selftest #29.

## Vận hành nâng cao (`Ops.cs` · `Recipe.cs`) — E2/E3/E4
- **E2 interlock + watchdog** (`InterlockMatrix` `Watchdog`): bảng liên động cấu hình + giám sát treo, **gắn vào SafetyGuard** (chặn lệnh-ghi khi hỏng).
- **E3 multi-channel scheduler** (`ChannelScheduler`): điều phối N kênh chạy song song + hàng đợi, dispatch vào kênh rảnh.
- **E4 recipe versioning + duyệt** (`RecipeStore`): mỗi save = version mới (draft), `Approve`, chạy thật chỉ dùng **bản đã duyệt**. Verify selftest #38-40.

## Auth / phân quyền (`Auth.cs`) — đăng nhập vận hành/quản trị
- Mật khẩu **PBKDF2-SHA256 (100k vòng, salt 16B)** — in-box, **KHÔNG lưu/in plaintext**; store `users.json` chỉ salt+hash.
- Vai trò **Viewer < Operator < Admin**; `AuthService` login→token (hết hạn), `Validate`, `Require(role)`.
- Wire WmsApi (tùy chọn `--users <file>`): `POST /api/login {user,pass}`→token; `/run/start|stop` cần **Operator** (header `X-Token`), thiếu→403.
- Tạo user: `--auth-hash <name> <viewer|operator|admin> <pass> [users.json]` (ghi hash, không lưu mật khẩu). Verify selftest #27.

## Flow editor UI (`FlowEditor.cs` · `--flow-editor`) — thay WorkBuildEdit Haosen
- Trang web soạn quy trình: thêm/sửa/kéo bước (CC/CV/CP/CR/Rest/Loop) + setpoint + cutoff (mini-syntax `type ≥/≤ value action`), **song ngữ EN/VI**, JSON preview.
- Backend (in-box): `GET /api/flows` · `GET/POST /api/flow?name=` (nạp/lưu) · `POST /api/validate` (**dry-run** FlowRunner). Lưu ra `<dir>/<name>.json` dùng được với `--flow`.
- Chạy: `--flow-editor [dir] [--port N]`. Verify selftest #26 (validate/save/load/serve) + render thực tế.

## Báo cáo/phân tích + SDK (`Reporting.cs` · `sdk/rb_wms.py`) — A5/B3/D5/B2/F2
- **A5 phiếu nghiệm thu** (`Report.Acceptance`): Markdown PASS/FAIL cho 1 run.
- **B3 DBC diff** (`DbcDiff.Compare`): thêm/mất/đổi message giữa 2 DBC (thêm model nhanh).
- **D5 phát hiện bất thường** (`Anomaly.Check`): SOC đứng khi sạc, nhiệt tăng nhanh, áp tụt → nghi lỗi.
- **B2 checksum variants** (`Crc8`): J1850/J1850-xorout/AUTOSAR/sum8 để thử chốt model khác (BA/PT).
- **F2 Python SDK** (`sdk/rb_wms.py`): client urllib cho REST WMS (AGV/PLC). Verify selftest #41-44.
- *(A2 commissioning wizard, D2 charts dashboard, F1 MES-schema VinFast, F3 render GB2312 (CodePages) — follow-up/cần ngoài.)*

## Tích hợp ngoài: REST API cho WMS/MES (`WmsApi.cs` · `--wms`) — thay NATS docking Haosen
- **In-box** (HttpListener + System.Text.Json, không NuGet), **API-key** (`X-API-Key`), `Handle()` thuần → test offline.
- Endpoint: `GET /api/status` · `GET /api/runs` · `GET /api/run/{id}` · **`POST /api/run/start`** `{model,flow,channel,barCode}` · `POST /api/run/stop` `{channel}`.
- **AN TOÀN**: `/run/start` chỉ ĐẶT yêu cầu; thực thi năng lượng đi qua executor (orchestrator + SafetyGuard) → không rig/E-STOP thì guard chặn. API không tự phát lệnh tủ.
- Chạy: `--wms [dir] [--port N] [--key K]`. Verify selftest #25 (routing + 401/400/404) + live (401/200/start/runs).

## Commissioning wizard (`Wizard.cs` · `--wizard`) — A2
- Trang web nghiệm thu trạm tương tác (6 bước: self-test → E-STOP → relay → bơm BMS → chuỗi Start → 5 điểm đối chiếu), checkbox + ghi chú, **nút chạy self-test** (gọi `RigSelfTest`), lưu/nạp tiến độ. Song ngữ EN/VI. Verify selftest #46 + render.

## T&C — Test & Commissioning (`Tandc.cs`) — A1/A3/A4
- **A1 self-test rig** (`RigSelfTest` · `--rig-selftest`): kiểm nhanh E-STOP/DO/CANET/guard (không xâm lấn) trước khi chạy.
- **A3 calibration** (`CalibrationSet`): hiệu chuẩn cảm biến `raw·gain+offset` theo khoá (vd `ch1.V`), lưu/nạp JSON.
- **A4 trace capture/replay** (`TraceStore`): ghi `tMs,hex` + phát lại (gỡ lỗi/chốt checksum). Verify selftest #33-35.

## Demo chạy test ĐẦY ĐỦ (`--run-demo`) — ghép chuỗi executive
- **`--run-demo [dir] [--dashboard]`**: nối **orchestrator** (thức BMS → FileStart) → **FlowRunner** (CC sạc→Rest→xả) → **HisData** (ghi mẫu/CSV) → **dashboard** (xem live), tất cả MOCK (không tủ).
- Verify: orchestrator tới FileStart (BMS+ ON), flow Charge→Rest→Discharge **Pass**, ~39 mẫu ghi, ABORT tắt DO; `--dashboard` hiện kênh live (Demo=False, trạng thái+SOC theo bước).

## Phân tích & cảnh báo (`Data.cs`) — D3/D4
- **D3 thống kê/yield** (`HisAnalyze.Compute`): tổng run, PASS rate, FAIL/ABORT, thời gian TB — in trong `--his`.
- **D4 cảnh báo chủ động** (`AlertManager`): raise→sink (Console/File/**Webhook** Slack/email-gateway), lọc theo mức Info/Warn/Critical. Verify selftest #36-37.
- *(D1 backend SQLite/MySQL: cắm qua `IHisStore` sau cờ build; hiện FileHisStore. D2 biểu đồ: dashboard.)*

## P3 Dữ liệu/lịch sử (`HisData.cs` · `--his`) — thay HisData/HisRecordServer Haosen
- **Model**: `RunRecord` (id/model/flow/channel/barcode/start-end/result) · `SampleRecord` (time/step/V/I/T/SOC/cap) · `AlarmRecord`.
- **`IHisStore`** (lớp DB **thay được** → sau cắm SQLite/MySQL) + **`FileHisStore`** zero-dependency: `<root>/<runId>/{run.json, samples.csv, alarms.csv}`. **Export CSV sẵn** (samples.csv).
- CLI: `--his-demo [dir]` ghi 1 run mô phỏng (flow → sample), `--his [dir]` liệt kê run. Verify selftest #23 (ghi+đọc+CSV).

## Còn lại
- **Validate driver trên RIG**: chỉnh 5 điểm ĐỐI CHIẾU trong `DRIVERS.md`, nghiệm thu đánh thức BMS (`0x1004` thoát −1).
- **Hoàn chỉnh lớp GHI**: framing `0x0105/0x0401/0x0211/0x0202` (chờ decomp DeepSeek) + lệnh Stop/Pause/Jump; HvReq VCU qua CANET; đo cách điện/0x217.
- **Hồ sơ model**: điền pump 28-ID + giá trị online cho VF3; chốt giới hạn khi VinFast xác nhận; thêm VF6/M-Green/VF2 khi có spec.
- **P2 chuỗi Start** (0x0401/0211/0202/0301 + map DBC 0x0105/0106): **chờ DeepSeek** map payload → ráp vào lớp GHI SinexcelClient.
- **DBC engine**: chọn tập ID BMS VF3 cần bơm (từ DBC khách) + giá trị đánh thức đúng — chốt trên rig khi thử thật.
- **P2** (RIG có E-STOP): DBC engine + chuỗi Start (0x0401/0211/0202/0301 — **chờ DeepSeek map payload**) + 1 kênh CC/CV tới cutoff.
- DevGdb: `0x3011` DC **xong+verify**; `0x3013` AC analog xong, **alarm offset chờ chốt**. `0x1004` per-cell: có **spec struct** (`BmsCellData_tag` 8B {enable/caseNumber/caseIndex/value f32}, V/T tách khối) — chờ capture có pack để verify wire framing (bare concat vs keyed list).
- ~~Đọc 0x3101/3102 LIVE~~ **XONG** (`ReadLargeGdb` ghép mảnh TCP + wire monitor; selftest #24). Còn: render GB2312 OperateName = tuỳ chọn (CodePages); chạy socket thật cần tủ.
- Mã `codeA/codeB` (0x3101) + `OpType` (0x3102): bảng ý nghĩa mã theo controller — **chờ DeepSeek/bảng mã** (cấu trúc đã đủ).
- **Dashboard** nối realtime đã-giải-mã (hiện mới hiện kind + no-pack) → hoàn tất "phần xem".
- **P1** (RIG có E-STOP): Pci1734Do (DAQNavi) + CANET bơm BMS + Victor + E-STOP guard.
