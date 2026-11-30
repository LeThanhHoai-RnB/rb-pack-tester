# A9 — Hiểu hệ thống từ CODE (dịch ngược TOÀN BỘ) Haosen + Sinexcel — NỘI BỘ (28/11/2026)

> **NỘI BỘ** — không đưa ra ngoài. Dịch ngược bằng `ilspycmd 8.2` (owner cho toàn quyền cài công cụ ĐỌC/dịch ngược). Output: `D:\A9 Charger - Khảo Sát\decompiled\{haosen,sinexcel}\`. Chỉ đọc, không nạp firmware, không chạm tủ, HSBT Running.

## 0. ĐÃ DỊCH NGƯỢC (không chừa phần nào đọc được)
- **Haosen (.NET) — toàn bộ**: BTS.exe/HSBT.exe (7.5MB C# mỗi file — cùng app, md5 khác do resource), WorkBuildEdit.exe, DBCAnalysis.exe, MESManager.exe; DLL: NetConnectHelper, CommonLib, BAT.Common/DAL/DBUtility/Framework/Model/TD, HisRecordServer, HisDataAnalyze, SqliteDataServer, CommonApi, AsyncSocket, DLPACKInterface, grpcCommon, SystemComBuffer.
- **Sinexcel — DevGdb 3.4.6.3** (`D:\HAOSEN\调试软件...\发布\DevGdb.exe`, có .pdb): DevGdb.cs + protocol DLL SX_NetConnectHelper, SX_CommonLib, SX_CommonApi, SX_LocalResources.
- **Firmware Sinexcel**: V10431 bo giám sát (đã dịch trước; PM dịch song song). **Firmware bo control (STM32MP1) KHÔNG có trên đĩa** → chỉ lấy được qua UART/eMMC.
- Chưa dịch (không thuộc Haosen/Sinexcel): thư viện bên thứ 3 (DevExpress/Mongo/MySql/NPOI…) và **PLC Siemens** (TIA/STEP7/WinCC trong `Desktop\install\` + `PLC program for charging system.zip`) — domain khác, dịch sau nếu cần.

## 1. Giao thức Sinexcel 10004 — BỘ LỆNH ĐẦY ĐỦ (từ DevGdb, có symbol)
Đọc (an toàn): `0x3106` discover; `0x3010‑0x301A` (3011 module DC, 3012, 3013 AC, 3014 cửa sổ kênh, 3015‑3019 **ContinueModule**, 301A); `0x3020/3021` version; `0x3101‑0x3105` log/lịch sử.
Ghi/cấu hình: `0x3001/3002` đặt tham số DC/AC; `0x3030‑0x3033` mã thiết bị/IP server; `0x3201‑3203`, `0x3301‑3305`, `0x3401‑3404/3411`.
**Nạp firmware: `0x3501/0x3502`** — đã định vị trong code (CMDTYPE_0x3501/3502). **CHỈ GHI NHẬN để hiểu — KHÔNG dùng để nạp** (rủi ro brick, trái quy tắc owner + PM).

## 2. Haosen — kiến trúc & luồng Start (code)
- **External docking qua NATS** (HSBT.cs ~23800): HSBT subscribe `dataFileStart.{ip}`, `controll.{ip}.req`, `processInfo.{ip}.req`, `getbyupmachine.{ip}.req`. Một hệ ngoài (WMS/tự động) đẩy lệnh → `UpdateFileStart`/`ControlDevice` → chạy Start với `stepfilepath, channel, startstepid, BarCode`.
- **Chuỗi Start**: `StartCheckRelay` (kiểm relay trước) → nạp DBC xuống kênh (`0x0105 MapDBCFileCmd`/`0x0106 MapDBCToChCmd`) → `FileStartCmd_V2..V8` (0x0301). Log 08‑25 xác nhận: DBC kênh ≠ DBC file quy trình ⇒ ghi đè.
- **BMS**: `0x1004 → UpdataBmsData` — HSBT **NHẬN** BMS realtime **TỪ tủ** (bo control gom BMS→đẩy lên PC). Cờ `IsCheckBmsMaxorMinValue`, `IsExitBmsData/BmsFlag` điều khiển kiểm tra BMS.
- **Alarm**: `工步启动超时 = E52` (BAT.Common bảng mã: {工步启动超时,52}; D0053=DC, M0051=module). HSBT chỉ HIỂN THỊ — **bit sinh ở bo control** (khớp R01.4).
- DBCAnalysis.exe: parse/sinh DBC; model `YNDBCModel/GXDBCModel` (biến thể DBC). flowinfo có cột `DbcType`/BMS.

## 3. PC = bộ mô phỏng pin/BMS — code + config xác nhận (khớp lời owner)
- **BMS CAN‑FD** qua gateway ZLG CANet 10.227.234.5/.6 (ZCANPRO/ZNetCom là tool ZLG). VF3 BMS = CAN‑FD 500K/2M.
- **"Phát xung"** = máy phát hàm Victor 10.227.234.3/.4.
- **"Recharge/đánh thức" + relay** = PCI‑1734 DO. `Instructions.ins` định nghĩa từng lệnh: ví dụ "IDO0.CH1‑C1 Close" (đóng contactor C1 kênh 1), map tới portNumber/pointNumber/area/db. Relay mỗi kênh: C1, R1, **BMS+** (cấp nguồn BMS), **KL15** (đánh thức BMS).
- **Nguồn/điện áp** = 可编程电源 + AO (TcpDevConfig).
- `1232.dev` = danh mục thiết bị (nhiệt‑ẩm kế DWST5 COM6, thiết bị ZCAN…).

## 4. Chốt về E52 (hợp nhất R01.4 + code)
- E52 "工步启动超时" do **bo control** phán khi không đạt điều kiện vào bước trong timeout. Đầu vào BMS/áp **do PC tạo**; nếu PC không bơm được khung BMS CAN‑FD (+ KL15/BMS+ + áp) tới FDCAN bo control ⇒ bo control thấy DBC offline ⇒ E52.
- Hướng xử lý (không firmware): (a) đảm bảo PC phát BMS‑sim đúng 28 ID VF3 + đánh thức + áp (bài B4S/B4H); (b) kiểm cờ `IsCheckBmsMaxorMinValue` / step `BMSADVANCEDSET`; (c) hỏi Sinexcel timeout + điều kiện chính xác của bit 51.
- Vẫn cần rootfs bo control (UART — đang chờ adapter) để thấy biểu thức bit 51 tuyệt đối.

## 5. Có thể đào sâu tiếp (code đã có sẵn local)
- Trace chính xác `UpdateFileStart`→`FileStart` trong HSBT.cs: điều kiện BMS/relay/áp ngay trước 0x0301.
- SX_NetConnectHelper.cs: khung byte từng lệnh 0x30xx (để đọc an toàn thêm qua rnbc nếu cần).
- DBCAnalysis.cs: cách map tín hiệu DBC ↔ kênh (D1/D2).
- PLC program (TIA) nếu muốn hiểu phần tự động hoá trạm.
