# Việc giao DeepSeek — R25: hoàn thiện chương trình TEST SẠC của RB (chuỗi Start đủ khung + theo dõi lúc chạy)

> NỘI BỘ Red-Blue — không commit. Lập 04/12/2026 bởi Claude Code, theo yêu cầu anh Hoài.
> Code RB: `D:\A9 Charger - Khảo Sát\rb-pack-tester`, nhánh `cabinet-host-p0`, commit `4f53d25`, thư mục `cabinet-host\`.
> Lượt này CHỈ ĐỌC: decompile, `D:\test\test.flow`, MongoDB, code RB. KHÔNG chạy phần cứng, KHÔNG chạy Haosen, KHÔNG phát khung nào lên tủ/BMS/Victor (quy tắc R24 mục B vẫn hiệu lực).
> Không chép mật khẩu / chuỗi kết nối / khoá vào báo cáo. Giới hạn pack VinFast chỉ nằm trong thư mục này, không đưa đi nơi khác.

## 0. Đổi hướng + hiện trạng

Anh Hoài yêu cầu dồn sức vào **chương trình test sạc của RB**. R24 mục A (sửa citation) và mục B (xin phép trước khi phát chủ động) vẫn phải trả lời — viết ngắn ở đầu báo cáo R25. R24 mục C, D (E-STOP → mục 8) **tạm gác**.

**RB đã có (đã kiểm chéo, không làm lại):**
- 0x0202: body Standby 75 B / CC + cắt SOC 117 B, tổng 634 B với `test.flow`; `cutType` = SignalKey động (`SxWrite.DbcSignalKey`, VF3 = 0x21005), `optType` 0x13 / 0x14.
- 0x0301 (86 + 2N), các lệnh kênh 0x0302–0x0310, trình tự cấp nguồn BMS / crash-PWM / rest-bus / dừng êm theo scheme VF3, E-STOP, DO, CANET, Victor.
- Rig: 4 bộ BMS đã lên tiếng trên kênh 1 (27–28 ID).

**RB còn SAI / THIẾU ở đường Start** (`StartOrchestrator.cs:147-153`): đang gửi `0x0201 → 0x0202 → 0x0301`. Haosen với `test.flow` gửi `0x0211 → 0x0202 → 0x0301` (0x0206 và 0x0118 không gửi — R21 §0). Tức RB **thiếu 0x0211** và **thừa 0x0201**.

## 1. Việc 1 — 0x0211 trọn vẹn tới từng byte (chặn mọi việc khác)

Claude đã mở code và chốt phần đóng gói — **dùng lại, không cần đọc lại**:

`packAdv` (`NetConnectHelper.cs:23962-24044`), payload sau `cmd`:
```
stepGuid[40]
u8 số ProtetItem ; mỗi item: ProtetType i32 · u8 số giá trị · N × { Opt u8 · ProtetValue f64 }
                   (riêng ProtetType>>16 == 10 hoặc 11: Opt u8 · u8 · u8 · i16 · f32, số giá trị ghi = 1 — lấy từ sPara tách ';')
u8 số RecordItem ; mỗi item: RecordType u8 · RecordValue f64
u8 số AdvancedItem; mỗi item: AdvancedType u8 · độ dài i32 · datas[]
```
`StepAdvInfoToStruct` (`SqliteDataServer.cs:50963`): `stepGuid` = UTF-8 của `CHANNEL.GUID`; các ProtetItem thêm theo thứ tự dòng code, mỗi cái chỉ khi cột khác trắng và `double.TryParse` được. Đã thấy tới dòng ~51320: MAXSUMCAP→16, MINSUMCAP→17, CVICONTRARY→18, (ThirdPartyDevices=="1": 33, 34), TOTALDELAYTIME→19, VOLTAGELOWER→2 (Opt 2), VOLTAGEUPPER→1 (Opt 1), CURRENTLOWER→4 (Opt 2), CURRENTUPPER→3 (Opt 1), CHARGECAPACITANCE→5, DISCHARGECAPACITANCE→6, POWERLOWER→8, POWERUPPER→7, …→22, 23, 24, 25, 32, 40, TEMPLOWER→10, rồi `ProtectAction`.

Cột `CHANNEL` của `test.flow` có giá trị: `VOLTAGELOWER=320`, `VOLTAGEUPPER=390`, `CURRENTLOWER=-53`, `CURRENTUPPER=53`, `POWERLOWER=-21000`, `POWERUPPER=21000`, `ALLRECORDCOND="1000/ / "`, `GLOBELPARAM="D|B|1|<32 hex>/"`; `TEMPLOWER/TEMPUPPER/CHARGECAPACITANCE/DISCHARGECAPACITANCE` = một dấu cách.

**Việc của bạn:**
1. Đọc hết hàm từ `:51120` tới `return` (kể cả mọi hàm nó gọi). Lập bảng ĐỦ mọi nhánh, đúng thứ tự thêm vào danh sách:
   `dòng · cột CHANNEL (hay nguồn khác) · ProtetType · số giá trị · Opt từng giá trị · điều kiện bao quanh (đếm ngoặc) · với test.flow: CÓ/KHÔNG + giá trị`.
   Phải có: `ProtectAction` (mã hoá thành gì), TEMPUPPER, các cột AUX*, PLATVOLTS, `*CAPDELTAPROTEC`, `ADVANCEDPARAMETERS`, và mọi cột sau đó.
2. `ApendBmsProtectData` (`SqliteDataServer.cs:52427`): có được gọi trong `StepAdvInfoToStruct` không, với `dbcflag = true` và `GLOBELPARAM` của `test.flow` nó thêm item nào (đây là chỗ sinh `ProtetType>>16 == 10/11` + `sPara`?). Từng phần của `"D|B|1|<32 hex>/"` nghĩa là gì.
3. RecordItem: `ALLRECORDCOND="1000/ / "` và `ALLAUXRECORDCOND` → những `RecordType` nào, giá trị, đơn vị.
4. AdvancedItem: sinh từ cột nào; với `test.flow` có bao nhiêu; `datas` gồm gì.
5. Tham số `type` (=1 ở đường `BTS.cs:199599`), `version` (nguồn: bảng `VERSION` của file hay hằng của chương trình — file:dòng), `changeThrid` (`BTS.cs:199800-199830`, phụ thuộc `bProID` đọc từ tủ): mỗi cái đổi byte nào.
6. `TripartiteEquipmentProCmd` (`NetConnectHelper.cs:9221`): mã lệnh, có `SendCmd` trong đường `199599` không (đếm ngoặc), điều kiện. Với `test.flow`: gửi hay không.
7. **Sản phẩm bắt buộc:** `_r25\build_0211.py` (`sqlite3` + `struct`, bỏ 16 byte đầu file, đọc thẳng `D:\test\test.flow`) in ra payload hex có chú thích từng trường + tổng số byte bằng phép cộng. Lưu kết quả vào `_r25\golden-0211.hex`. Trường phụ thuộc tủ (`bProID`) thì in cả hai biến thể. Báo cáo không được nhận nếu thiếu file này.

## 2. Việc 2 — bảng tín hiệu DBC xuống tủ (thiếu nó thì `cutType = 0x21005` vô nghĩa với tủ)

0x0202 chỉ mang KHOÁ tín hiệu. Định nghĩa tín hiệu (message id, bit đầu, độ dài, hệ số…) phải tới tủ bằng lệnh khác. Điểm vào đã thấy: `ResetBindDbcToCANID` `BTS.cs:17302` (gọi từ `Start` `:17146`) và overload `:17366`; `MapDBCFileCmd` `NetConnectHelper.cs:9153`, bộ đóng gói `:17703`, nơi gửi `:6714`.

1. Lần đường `Start` → `ResetBindDbcToCANID` → lệnh gửi: mã lệnh, điều kiện gửi (so MD5 — trùng thì bỏ qua? MD5 lấy từ đâu, tủ trả về bằng lệnh nào), timeout, xử lý lỗi. Mỗi ý file:dòng.
2. Bố cục byte của lệnh (bảng offset · trường · kiểu · kích thước · nguồn = cột nào của bảng `DBCSignals` trong `test.flow`), kể cả `canaddr`, `ver`, `id` — ba thứ tạo nên SignalKey.
3. `_r25\build_dbc.py` → `_r25\golden-dbc.hex` dựng từ 8 dòng `DBCSignals` của `test.flow`.
4. Trả lời dứt khoát: một tủ CHƯA từng được Haosen gán DBC thì RB phải gửi gì, theo thứ tự nào so với 0x0211.

## 3. Việc 3 — phản hồi của tủ và theo dõi lúc đang sạc

RB cần biết khi nào coi là "đã nhận", "đang chạy", "xong", "lỗi":
1. Khung trả lời của 0x0211 / 0x0202 / 0x0301 / 0x0302: bố cục, trường `retValue`, bảng mã (0 = ?, 26 = ?, vì sao `retValue + 100 == 100` là OK ở `BTS.cs:200278+`), hàm phân tích (file:dòng).
2. Lúc chạy: Haosen lấy từ khung thời gian thực nào các giá trị — bước hiện tại, trạng thái kênh (chạy / tạm dừng / xong / bảo vệ), V, I, dung lượng, năng lượng, thời gian bước, mã bảo vệ. Bảng `trường · offset · kiểu · đơn vị · file:dòng`, rồi so với `cabinet-host\SxRealtime.cs`: trường nào RB đọc sai offset / thiếu.
3. Bảng mã trạng thái kênh và mã bảo vệ / cảnh báo → tên (enum trong decompile, file:dòng). Mã nào ứng với ProtetType nào ở Việc 1.
4. Kết thúc: tủ báo "hết quy trình" bằng gì; HSBT báo lại SystemPlatform thế nào (JSON nào); scheme VF3 sau bước 11 chờ điều kiện gì, tiêu chí PASS/FAIL của bước sạc ghi vào MongoDB ra sao (tên trường; dùng 2 phiên PASS đã biết làm ví dụ).

## 4. Việc 4 — 0x0201 và rà soát code RB

1. 0x0201 (`.cmd = 513`, `BTS.cs:195987`, `NetConnectHelper.cs:5426`): thuộc class / hành động nào của người dùng. Kết luận một câu: RB bỏ 0x0201 khỏi đường Start được không.
2. Đọc `cabinet-host\SxWrite.cs`, `StartOrchestrator.cs`, `SxProtocol.cs`, `SxRealtime.cs` (chỉ đọc — bạn không ghi được ổ D:). Lập bảng lệch so với Haosen: `file:dòng RB · RB làm gì · Haosen làm gì (file:dòng) · mức độ (chặn Start / sai dữ liệu / nhỏ)`. Chỉ ghi chỗ có bằng chứng ở cả hai phía.
3. `_r25\golden-0202.hex` và `_r25\golden-0301.hex` (kênh 1, GUID lấy từ `CHANNEL.GUID`, `hisPath` để rỗng và ghi rõ) dựng bằng script cùng thư mục — Claude sẽ đưa các file golden vào selftest của RB để so từng byte.

Claude là người sửa code RB. Bạn KHÔNG viết bản vá C#; chỉ giao bố cục, script Python dựng byte và file golden. Không chép khối code Haosen vào phần đề xuất cho RB (clean-room) — mô tả bằng bảng.

## 5. Báo cáo `R25-bao-cao.md`

Thứ tự: (đầu) trả lời R24 A + B → bảng tổng kết chuỗi lệnh một lần Start VF3 (thứ tự · cmd · kích thước · file golden) → Việc 1 → 2 → 3 → 4.
- Mỗi FACT một file:dòng mà `sed -n` ra đúng nội dung; dòng phải nằm TRONG hàm đang nói tới.
- Điều kiện bao quanh xác định bằng đếm ngoặc `{ }`.
- Kích thước = phép cộng ghi rõ, khớp độ dài file golden.
- Chưa lần ra: ghi CHƯA BIẾT đúng hàng. Mục chưa làm: ghi "CHƯA LÀM" ở đầu mục, không viết đoạn mô tả thay thế.
- Việc 1 phải xong trọn (kể cả file golden) trước khi sang việc khác.
