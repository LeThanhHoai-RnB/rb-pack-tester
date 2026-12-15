# Việc giao DeepSeek — R08 (A9 / rb-pack-tester)

> NỘI BỘ Red-Blue — không commit/đưa lên Git/Drive/email. Lập 2026-12-02. Nối tiếp R07.

## Mục tiêu
Đào sâu phần mềm **Haosen + Sinexcel** (đã decompile), so với phần mềm **RB** (`rb-pack-tester/cabinet-host`, nhánh `cabinet-host-p0`). Chỗ nào RB **thiếu hoặc sai** thì **viết bổ sung** và **báo lại cho Claude Code** (người tích hợp).

## Nguồn
- Haosen: `D:\A9 Charger - Khảo Sát\decompiled\haosen\` (BTS.cs, HSBT.cs, NetConnectHelper.cs, SqliteDataServer.cs, WorkBuildEdit.cs, CommonLib.cs…)
- Sinexcel: `D:\A9 Charger - Khảo Sát\decompiled\sinexcel\` (SX_NetConnectHelper.cs, SX_CommonLib.cs, SX_LocalResources.cs)
- Cấu hình thật: `D:\SystemPlatform\`, `D:\HAOSEN\HSBT\HSBT\config\`, `D:\test\` (test.flow, .asc, .dbc)
- RB: `cabinet-host/*.cs` + `README.md` (đọc README trước để biết RB đã có gì)
- Lưu ý: file decompile là GBK — đọc chuỗi tiếng Trung phải decode GBK.

## Điều RB ĐÃ chốt trong phiên 02/12 (đừng làm lại, nhưng hãy kiểm chéo)
- Tủ nói giao thức **Haosen** (`NetConnectHelper.StructToBytes`, param = len+type+radio+value), không phải bản Sinexcel SX_.
- `0x0202`: header `guid[40]+StepCount+startStepId+StepLen`; mỗi step `stepId+bodyLen+body`; **4 param** (SqliteDataServer `new StepValueUnit[4]`); stepName theo `WorkTypes`; cutType theo `CutTypes`; nhánh bProID < 12.
- CAN: trạm dùng **CANET-4E-U khung 13 byte** `[info][ID BE×4][data×8]`, 500k; 4001/4003 điều khiển, 4002/4004 chỉ nghe. RB vừa đổi từ 14 byte sang 13 byte — **chưa có khung thật để kiểm chứng**.

## Việc cần làm (xếp theo ưu tiên)

### P0 — chặn việc kết nối BMS / chạy thật
1. **Haosen đánh thức và nói chuyện với BMS thế nào** — từ khi cắm pack tới khi đọc được BMS: thứ tự relay (BMS+/KL15/C1/R1), các khung CAN host phát (ID, chu kỳ, payload, CRC/counter), điều kiện coi BMS "online", timeout. Chỉ rõ file:dòng. Đặc biệt: có chỗ nào trong code/cấu hình cho thấy BMS **cần hay không cần cell/điện áp pack** để phát CAN không — CHỈ nêu khi có bằng chứng, không suy đoán.
2. **Định dạng khung CANET thật** mà Haosen/SystemPlatform dùng (13 hay 14 byte, thứ tự byte ID, cách đọc khung nhận về, cấu hình bitrate/working-mode gửi lúc init). Chỉ file:dòng hoặc DLL/hàm.
3. **Giá trị `type` của StepValueUnit** cho CV/CP/CCCV (RB đang đoán CV=7, CP=4; type lẻ thì value ghi int64) + ý nghĩa từng slot param theo WorkType (CCCV dùng slot nào cho áp CV).
4. **Cutoff theo tín hiệu BMS (SOC…)**: cách nhúng vào `cutType` (RB tạm `0x00040001`) — còn treo từ R07.
5. **bProID** của tủ VF3 thật là bao nhiêu (≥12 thì layout cut-unit khác).

### P1 — hoàn thiện
6. Payload thật của `0x0302` Stop, `0x0303..0x0310`, `0x0401` SetBarcode, `0x050B` Drycontact (RB đang "CHƯA CHỐT").
7. `0x0201` bản Adv (cmd 529): bảng bảo vệ toàn cục + điều kiện ghi.
8. Lệnh đọc `0x3010/12/15-19`; bảng 65 bit alarm DC + AC + 485 (nhãn EN).
9. Trình tự Start đầy đủ của BTS (519 → 529 → 266 → 265 → 280 → 514 → Start) so với `StartOrchestrator.cs` của RB: thiếu bước nào.
10. Bất cứ tính năng lớn nào Haosen có mà RB chưa có, cần cho trạm VF3.

## BỔ SUNG R08b — Mở phần mềm Haosen và Sinexcel lên CHẠY để so với RB
Ngoài đọc code decompile, hãy chạy phần mềm thật và so hành vi với RB.

**Chạy gì**
- Haosen: `D:\SystemPlatform\SystemPlatform.exe` (HSBT_Service) và HSBT/BTS trong `D:\HAOSEN\HSBT\`.
- Sinexcel: công cụ/phần mềm tủ đi kèm (nếu có trên máy; ghi rõ đường dẫn và phiên bản tìm được).
- RB: `rb-cabinet-host` (`--selftest`, `--dashboard`, `--flow-editor`, `--wms`, `--monitor`, các lệnh `--rig-*`).

**So sánh những gì**
1. Từng màn hình/chức năng: Haosen/Sinexcel có gì, RB có tương đương chưa (bảng đối chiếu, kèm ảnh chụp màn hình).
2. Trình tự khởi động và kết nối thiết bị: phần mềm gốc mở cổng nào, theo thứ tự nào, gửi gì (PCI-1734, COM5, CANET 10.227.234.5/.6, Victor .3/.4:8010, tủ 192.168.1.20).
3. **Bắt gói thật** (Wireshark/log của chính phần mềm) trên TCP 4001–4004 và TCP 10001/10004, UDP 10000 khi phần mềm gốc chạy: dùng để đối chiếu byte với encoder RB. Cần nhất:
   - khung CANET thật (13 hay 14 byte, thứ tự byte ID) — RB vừa đổi sang 13 byte, chưa có khung thật kiểm chứng;
   - các khung rest-bus Haosen phát khi đánh thức BMS (ID, chu kỳ, payload);
   - `0x0202`/`0x0201`/`0x0301` nếu thấy.
4. Cấu hình scheme VF3 trong MongoDB TestDB (chỉ đọc) so với `StartOrchestrator.cs` của RB.

**PHẢI CHẠY LÊN ĐƯỢC — anh Hoài yêu cầu: tìm mọi cách, không giới hạn về phía phần mềm**
Mục tiêu là phần mềm Haosen và Sinexcel mở lên và dùng được trên máy này. Được phép làm mọi việc cần thiết ở phía PC:
- Chạy quyền Administrator; cài/sửa runtime và thư viện thiếu (.NET, VC++ redist, driver DAQNavi, driver ZLG…); khởi động/sửa service (HSBT_Service, MongoDB…); sửa file cấu hình, đường dẫn, ổ đĩa, registry của chính phần mềm đó.
- Đổi IP/card mạng, tắt tiến trình đang giữ cổng, chạy trên bản sao thư mục cài đặt, dựng máy ảo hoặc bộ giả lập thiết bị (tủ, CANET, card DO) nếu phần cứng thật không sẵn.
- Nếu vướng ngày/hạn dùng: dùng cách trạm đã dùng (RunAsDate — xem `26-kiem-ke-haosen-so-sanh-rnbc.md`, `03-loi-haosen-va-cai-tien.md` H3).
- Thử nhiều phiên bản/bản cài khác nhau có trên máy và trên OP1; đọc log lỗi, debug tới khi lên.
- Ghi lại TỪNG bước đã làm để tái lập được, và sao lưu file gốc trước khi sửa.
Không được dừng ở "không chạy được" khi chưa thử hết các hướng trên; nếu vẫn kẹt, báo chính xác kẹt ở đâu, lỗi gì, đã thử gì.

**An toàn điện — giữ nguyên (không phải giới hạn việc chạy phần mềm)**
- Phần mềm Haosen khi chạy sẽ **giữ PCI-1734, COM5, CANET, UDP 10000** và có thể tự đóng relay theo scheme. Trước khi mở trên phần cứng thật: báo anh Hoài, có người tại trạm, E-STOP sẵn sàng; không có pack có cell trên kênh.
- KHÔNG bấm Start sạc/xả lên pack có cell, KHÔNG nạp firmware tủ/BMS, KHÔNG tự bật tủ AC→DC. Ba việc này cần anh Hoài đồng ý từng lần.
- KHÔNG chạy Haosen và RB cùng lúc ở chế độ phần cứng. Xong việc **tắt hẳn** SystemPlatform/HSBT và ghi lại là đã tắt.
- Ảnh chụp/gói bắt được là dữ liệu nội bộ: để cạnh file này, KHÔNG commit, không chép DBC/SN/giới hạn pack VinFast vào repo.

**Kết quả thêm vào `R08-bao-cao.md`**: bảng đối chiếu chức năng, danh sách cổng/trình tự kết nối, file pcap + trích các khung quan trọng (hex), và những chỗ byte thật KHÁC encoder RB.

## BÀN GIAO TỪ CLAUDE CODE (02/12, 22:25) — phần chạy Haosen giờ do DeepSeek làm một mình
Claude Code đã DỪNG đụng vào Haosen để tránh giẫm nhau. Trạng thái lúc bàn giao: không còn tiến trình SystemPlatform/HSBT nào; 32 DO đã ghi 0; không còn bắt gói.

**Đã xác định (đừng làm lại):**
- `D:\SystemPlatform\SystemPlatform.exe` chạy lên được theo ngày thật, nghe `https://localhost:10001`, nối MongoDB 27017. Trang gốc 404; là API, không phải giao diện.
- Khởi động bài test: `POST /Api/EolRemoteStart` body `{channel, barcode, pn, beginTest, rackNumber, packNumber}`. Đã gọi với `channel=1, pn=BAT69011010AA` → trả `{"code":0,"isSuccess":true,"msg":"Successfully","data":"OK"}`.
- Sau lệnh đó: SystemPlatform GIỮ card PCI-1734 nhưng KHÔNG gửi gói nào tới CANET 10.227.234.5/.6 (bắt gói bằng `pktmon`, đã kiểm bộ bắt gói hoạt động), không tạo file mới trong `CanDebug`. Bài test không chạy tới bước mount CAN.
- Giao diện vận hành là `D:\Client\HSBT.exe` (x64, .NET). Mở lên báo **"Certificate has expired."**
- Lỗi hết hạn đến từ **service**, không phải client: client lùi ngày + service tắt → hết lỗi, chỉ còn "không nối được 127.0.0.1:10001"; client lùi ngày + service ngày thật → lỗi quay lại.
- Chứng chỉ HTTPS của service (`SystemPlatform.pfx`, CN=localhost) còn hạn tới 2036 → KHÔNG phải nó. Thứ hết hạn là license riêng.
- **SystemPlatform chạy qua RunAsDate (01/05/2026) thì crash sau ~5 s** (0xe0434352, KERNELBASE; Event Log không có thông điệp .NET). Chưa biết nguyên nhân — đây là điểm kẹt.
- RunAsDate x64 1.41 có sẵn ở `C:\Users\h\Downloads\runasdate-x64.zip` (chữ ký hợp lệ). Cú pháp: `RunAsDate.exe /movetime /startin "<dir>" dd\mm\yyyy hh:mm:ss "<exe>"`.
- WMS-2 `172.31.253.114` KHÔNG tới được từ máy này → kết quả test không bị đẩy lên hệ thống thật.
- `D:\SystemPlatform\CanDebug\*.log` là log CAN của Haosen nhưng chỉ ghi khung PHÁT. Xác nhận rest-bus (ID/payload/CRC/counter) trùng với `--rig-bms-connect` của RB.
- `D:\commission\ZNetCom3.75_Setup.exe`: bộ cài công cụ cấu hình CANET của ZLG (chưa cài).

**Việc DeepSeek cần làm tiếp ở phần này:**
1. Tìm vì sao SystemPlatform crash khi lùi ngày (bắt stdout/stderr, dump, hoặc thử ngày khác/không `/movetime`) và cơ chế license của service (hết hạn ngày nào, kiểm ở đâu).
2. Khi service + client lên được: mở kênh 1, xem trạng thái/lỗi bài test, và **bắt gói tới CANET** lúc Haosen đánh thức BMS — cần khung thật để chốt định dạng 13 byte và xem BMS có trả lời không.
3. Xem trong MongoDB TestDB (chỉ đọc) bài test `RB-TEST-BMS-CONNECT-0212` dừng ở bước nào.

**Kết quả RB đã có để so:** `--rig-bms-connect 1` (crash-PWM → BMS+ → 1,5 s → KL15 → rest-bus 16 khung → nghe bus 1 + bus 2, 30 s) phát 7710 khung, nhận 0 khung. 12 V đã đo có tại đầu nối BMS kênh 1; pack không có cell; tủ AC→DC tắt.

## Quy tắc khi viết bổ sung
- **Clean-room**: KHÔNG chép code decompile, KHÔNG nhúng DBC/giới hạn pack VinFast vào repo. Viết lại theo đặc tả (offset/field/giá trị).
- **KHÔNG nạp firmware, KHÔNG gửi lệnh ghi tới tủ thật.** Chỉ đọc + viết code.
- Viết vào `cabinet-host/` trên một nhánh riêng tách từ `cabinet-host-p0` (ví dụ `deepseek-r08`), KHÔNG push thẳng `cabinet-host-p0`.
- Mỗi thay đổi wire-format phải có selftest (thêm `CHK` trong `Program.cs`) và build 0 lỗi: `dotnet build -c Release` + `dotnet run -c Release -- --selftest`.
- Phân biệt rõ **FACT** (có file:dòng) với **INFERENCE**; chỗ chưa chắc ghi `ĐỐI CHIẾU RIG`.

## Báo lại cho Claude Code
Ghi `R08-bao-cao.md` cạnh file này (không commit), gồm:
1. Bảng: mục — RB thiếu/sai gì — bằng chứng (file:dòng) — đã viết bổ sung ở file nào — FACT/INF.
2. Danh sách commit trên nhánh `deepseek-r08`.
3. Những điểm phát hiện RB **đang sai** (ưu tiên nêu trước).
4. Việc chưa làm được và cần gì thêm (capture, pack, tool).
