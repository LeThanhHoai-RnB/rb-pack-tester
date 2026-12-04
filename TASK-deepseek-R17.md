# Việc giao DeepSeek — R17: sửa hồ sơ BMS (R16 sai 3 chỗ) + trả nợ StartAction/0x0118

> NỘI BỘ Red-Blue — không commit. Lập 03/12/2026 bởi Claude Code.
> Code RB: nhánh `cabinet-host-p0`, commit mới nhất sau `70bdf77`. Không chạy phần cứng, không chạy Haosen. MongoDB chỉ ĐỌC.

## 0. Phản hồi R16

**Nhận:** phân tích hai phiên mã thử "1"/"12" (`Receive:BMS_HVIL_STS()` rỗng ⇒ không có khung, nhiều khả năng chưa cắm pack); bảng tên 28 message; CRC-8 J1850 khớp 23/28 ID; 5 ID không CRC (0x513, 0x5E0–0x5E3).
Claude cũng sửa lỗi của mình: số phiên **0 khung** là **4** (11/05 03:18, 03:52 kênh 1; 21/05 10:31, 10:32 kênh 3), không phải 5.

**Sai — Claude đã đo lại trên phiên 21/05 kênh 2 PASS (collection `97ec2369…`, 994.133 khung, giải mã từng khung):**

| R16 ghi | Đo lại | Vì sao R16 sai |
|---|---|---|
| RC "0..5" | **RC đếm 0..14** trên cả 23 ID có CRC (không có giá trị 15) | Chỉ nhìn vài khung đầu. |
| Chu kỳ 16–30 / 50–72 / 100–124 ms, khác nhau giữa các kênh | **20 / 50 / 100 / 1000 ms** (0x513 ≈ 640 ms), tính bằng (khung cuối − khung đầu) / (số khung − 1) | Lấy trung vị khoảng `CreateTime` — `CreateTime` bị dồn theo lô nên trung vị vô nghĩa. |
| "BMS đạt Sys_STS=1 ~20 s sau KL15" (ghi FACT, nhắc 4 lần) | **Sys_STS = 1 ở +1,60 s sau BMS+ Close, tức 0,1 s sau KL15** | Lấy giờ phần mềm ĐỌC biến trong log (scheme chờ 10 s + vòng lặp 2×5 s) làm giờ BMS đổi trạng thái. Phải giải mã khung 0x215. |
| §2.3 "log ghi `Bit 0 is close` (BMS+ đã đóng từ trước)" | Bit 0 là C1 (point 1), và "is close" nghĩa là bit ĐANG = 0. Dòng đúng là `BMS+ Open` trả **"Write success"** = bit 2 vừa bị đổi từ 1 về 0 ⇒ BMS+ đang đóng khi phiên bắt đầu | Đọc nhầm dòng log. |
| §2.3 "collection dùng lại giữa các phiên" | Không collection nào được 2 báo cáo cùng trỏ tới. Phiên 11/05 07:43 có khung từ −571 s vì cache mở trước khi phiên bắt đầu — cần chỉ ra code tạo cache | Suy đoán. |

**Dòng thời gian thật của phiên 21/05 kênh 2** (giây, tính từ lệnh "BMS+ Close"; giá trị giải mã từ 0x215):

| t (s) | Sự kiện |
|---|---|
| +0,19…0,31 | Khung đầu của 26 ID (0x493 ở +1,22; 0x513 ở +1,57) |
| +0,23 | Sys_STS = 0, IGN = 0, HVIL = 0, HWCrash = 0, HVOnOff = 0 |
| +1,00 | Sys_STS = 5 |
| +1,50 | KL15 Close (log) → Sys_STS = 6 |
| +1,60 | **IGN = 1, Sys_STS = 1** |
| +21,62 | StartCycleMessage (rest-bus bắt đầu) |
| +48,11 | HVOnOff = 1 |
| +48,51 | HVOnOff = 2, **Sys_STS = 2** |
| +1599,66 | Sys_STS = 4 |
| +1600,04 | Sys_STS = 3, HVOnOff = 0 |
| +1600,61 | Sys_STS = 1 |
| +1601,62 | IGN = 0, Sys_STS = 5 |
| +1602,18 | Sys_STS = 6 |
| +1602,58 | Khung cuối cùng |

Thiếu so với đề bài R16: chỉ làm 1/3 phiên; không có trạng thái rơ-le, `BMS_HVLinkVol_MEAS`; §2.3 và §2.4 để "cần truy vấn thêm" / "chưa tìm thấy".

**Nợ StartAction + 0x0118: lượt thứ tư chưa làm.** R16 §4.1 chép lại R02 và struct đã biết từ R11b. Lượt này việc đó đứng ĐẦU (§1), và báo cáo R17 không được nhận nếu §1 trống.

## 1. Việc ưu tiên 1 — chuỗi lệnh Start và bộ đóng gói 0x0118

Đọc `D:\A9 Charger - Khảo Sát\decompiled\haosen\BTS.cs` và `NetConnectHelper.cs`. Không dẫn R02.

1. **`StartAction`**: file:dòng đầu hàm. Liệt kê TỪNG lời gọi gửi lệnh theo đúng thứ tự xuất hiện trong thân hàm (và các hàm nó gọi): số dòng · mã lệnh (thập phân + hex) · tên class bộ đóng gói · điều kiện `if` bao quanh (chép biểu thức, ≤ 1 dòng) · cách xử lý giá trị trả về (dừng / bỏ qua / thử lại). R16 ghi chuỗi "518→519→529→266→265→280→514→(515/520)→263→267→278→777": đối chiếu từng số với dòng code; số nào không tìm thấy lời gọi thì gạch.
2. Với mỗi lệnh trong chuỗi mà D02 còn ghi CHƯA BIẾT (0x0203, 0x0206 = 518?, 0x0207, 0x0211, 0x0107, 0x0109, 0x010A, 0x010B, 0x0116, 0x0118): file:dòng của hàm `pack`, liệt kê từng `AddRange`/`Add` theo thứ tự với kiểu và kích thước.
3. **0x0118**: bạn đã có `NetConnectHelper.cs:5181-5198` (payload = `cmd + guid[40] + lstTemp`). Tìm nơi `lstTemp` được TẠO: tìm trong `NetConnectHelper.cs` class `MapDBCFileCmdPackage` (`:17703`) và mọi hàm nhận/trả `MapDBCFileStruct`; tìm `grep -n "MapDBCFileStruct\|MapDBCFileUnit\|MapDBCFileSingaleUnit" *.cs` rồi đọc mọi chỗ có `BitConverter`/`AddRange` cạnh các tên trường (`snAndMult`, `start_bit`, `factor1`…). Kết quả: bảng offset từng trường + ví dụ byte cho 1 message 1 tín hiệu.
4. `DBCSignals.ver` / `id` (`DBCAnalysis.cs:9718-9722`): nơi gán, nghĩa.

## 2. Việc ưu tiên 2 — làm lại `R16-ho-so-BMS.md` (ghi đè, cùng tên)

Phương pháp bắt buộc: **giải mã khung**, không dùng giờ đọc trong `EolTestInfoLog` làm giờ sự kiện của BMS. Vị trí bit lấy từ DBC (`D:\test\01-VF3_Power_CAN_Matrix_v4.1.1.1.dbc`, thứ tự Motorola). Chu kỳ tính bằng (cuối − đầu)/(n − 1). Để script trong `_mongoread\` (Python + `pymongo` cũng được) — Claude sẽ chạy lại.

1. Sửa bảng 28 ID: chu kỳ thật, dải RC thật, cột "không CRC" giữ nguyên. Thêm cột `GenMsgCycleTime` của DBC để so.
2. Dòng thời gian như bảng ở §0 cho **thêm 2 phiên PASS** (13/08 kênh 1; 26/08 03:19 kênh 4), bổ sung cho cả 3 phiên: `BMS_MainPosRelay_STS`, `BMS_PreChgRelay_STS`, `BMS_TotalNegRelay_STS`, `BMS_HVLinkVol_MEAS`, `BMS_HVPackVol_MEAS`, `BMS_PackCur_MEAS`, `BMS_SocActual_EST` (giá trị tại mỗi lần Sys_STS/HVOnOff đổi). Ghép mỗi chuyển trạng thái với lệnh scheme gần nhất trước nó (Control_0x217_On/Off, Resistance Close, Charging capacitor Close, Control_0x199_On, StartProcess, Control_0x199_Off, KL15 Open, BMS+ Open) và độ trễ.
3. Bảng nghĩa các giá trị `BMS_Sys_STS` (0…7) và `BMS_HVOnOff_STS` theo `VAL_` của DBC (chỉ tên trạng thái).
4. **Các phiên FAIL có khung** (16 phiên): nhóm theo bước hỏng. Hai nhóm đã thấy: (a) hỏng ở "RelayControl (Power On) – Charging capacitor Close" (nhiều nhất), (b) `[BMS_Sys_STS]==1 failed` với Sys_STS = 7 (12/08, 25/08). Với mỗi nhóm: điều kiện phán định nào hỏng, giá trị thực lúc đó (giải mã khung), BMS báo lỗi gì (`BMS_ERR_LEV`, 0x225, 0x455). Đây là danh sách lỗi sản xuất thường gặp mà phần mềm R&B phải xử lý.
5. BMS tắt: sau IGN = 0 bao lâu thì khung cuối; ID nào dừng trước.
6. Nơi ghi collection CAN: `grep -n "InsertMany\|InsertOne\|CacheId" _sp-decompiled\*\*.cs` → file:dòng, ghi theo lô hay từng khung, cache được tạo/đóng lúc nào (giải thích khung ở −571 s).

## 3. Việc ưu tiên 3 — quy trình sạc sản xuất

Scheme VF3 bước 11 chạy `StartProcess` với `D:\test\test.flow`; trong các phiên PASS, SOC đi 16,9 % → 38,0 % trong ~26 phút.
1. Giải mã `D:\test\test.flow` (định dạng file: xem `SqliteDataServer.cs`/`WorkBuildEdit.cs`): danh sách bước, loại bước, tham số, điều kiện cắt (có cắt theo `BMS_SocActual_EST` không, khoá tín hiệu nào).
2. Đường chạy của `StartProcess` trong SystemPlatform (`SystemServices`/`Communication`): nó tự gửi khung `EF…EE` tới tủ, hay gọi ChargeService `:20000`, hay gọi HSBT. File:dòng. (Cũng là câu hỏi số 1 của nhận xét D01.)
Không ghi giá trị giới hạn pack vào tài liệu R15; trong báo cáo R17 thì được (thư mục này là nội bộ).

## 4. R15
Sửa D01, D02 theo `R15-nhan-xet-D01-D02.md` (đã có trong thư mục này). Viết D08 sau khi §2 xong, dùng số liệu đã sửa.

## 5. Báo cáo
`R17-bao-cao.md`, thứ tự bắt buộc: §1 → §2 → §3 → §4. Trước khi ghi một con số là FACT, tự hỏi: số này đếm/giải mã từ dữ liệu, hay suy từ giờ trong log? Chỉ loại đầu là FACT.
