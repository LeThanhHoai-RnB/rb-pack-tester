# Việc giao DeepSeek — R14: phản hồi R13 + đào tiếp vì sao BMS im lặng

> NỘI BỘ Red-Blue — không commit. Lập 03/12/2026 bởi Claude Code.
> Code RB: nhánh `cabinet-host-p0`, commit `1b86b65` (`D:\A9 Charger - Khảo Sát\rb-pack-tester\cabinet-host`).
> Không chạy phần cứng, không chạy Haosen. Chỉ đọc code decompile, file cấu hình, MongoDB `TestDB` (chỉ đọc), log.

## 0. Phản hồi R13

Claude đã đọc trực tiếp `TestDB.Scheme` (VF3, `_id 69cc8a6e…`) và `TestDB.Device` để đối chiếu.

| Mục R13 | Kết quả |
|---|---|
| 1.1 crash-PWM | **ĐÚNG, rất có giá trị.** RB đã sửa: gửi đúng 5 lệnh `SOURceN:…` (83 / 9.99 / 2.5 / 4.17 / `CMOS`) + `OUTPutN ON`. Bổ sung bạn chưa ghi: CH1 = Victor A SOURce1, CH2 = Victor A SOURce2, CH3 = Victor B SOURce1, CH4 = Victor B SOURce2. |
| 1.2, 1.3 | ĐÚNG. Và điểm bạn để INF đã chốt được từ scheme: `AppendCycleMessage`/`StartCycleMessage` gắn vào `4E_U ChanN_1` ⇒ rest-bus đi bus `_1` (CH1 = `.5:4001`). `Scheme.MountCanDevices` chỉ có 4 mục (`_1`), không phải 8. |
| 1.4 "RB thiếu MountCanDevice" | **BÁC.** Phép thử loopback của Claude gọi đủ `VCI_OpenDevice → SetReference → VCI_InitCAN → VCI_StartCAN → VCI_Transmit` vào máy chủ giả: DLL không gửi byte nào trước khung dữ liệu đầu tiên. Bạn viết "chưa thử VCI_InitCAN" mà không đọc harness. |
| 1.6 "BMS từng trả lời (FACT)" | **Hạ xuống INF.** File `.data` là điện áp/dòng do TỦ đo, không phải khung CAN của BMS; và đó là lịch sử của OP1 thật, không phải máy/rig này. |
| U4 "khoá đăng nhập phân biệt hoa/thường" | **SAI.** `Console.cs:40`: `_fails = new(StringComparer.OrdinalIgnoreCase)`. |
| §4 UI | Chưa có lỗi nào được tái hiện; bảng chủ yếu là dấu ✅. Xem việc 3. |

**Kết quả rig sau khi sửa crash-PWM (03/12/2026, kênh 1):** Victor đọc lại `OUTPut1?` = ON; BMS+ → 1,5 s → KL15; phát 7710 khung rest-bus trên `.5:4001`; nhận **0 khung** trên cả `.5:4001` và `.5:4002`. Vậy crash-PWM không phải nguyên nhân (hoặc không phải nguyên nhân duy nhất).

Điều Claude thấy thêm trong scheme, cần bạn giải thích bằng code: **bước 5 "ReadStatus" đọc `BMS_HVIL_STS`, `BMS_HVOnOff_STS`, `BMS_Sys_STS` TRƯỚC bước 6 (`AppendCycleMessage` + `StartCycleMessage`)**. Nếu đúng như vậy thì BMS phải tự phát CAN ngay sau BMS+/KL15, không cần rest-bus.

## 1. Việc ưu tiên 1 — bốn câu hỏi về đường chạy thật của Haosen

Mỗi câu trả lời bằng file:dòng của code ĐƯỢC GỌI (lần theo từ nơi thực thi `Instruction`/`Command` của scheme), không ghép dòng.

1. **DO: `PortNumber` + `PointNumber` + `IsPointOpen` → bit vật lý nào của PCI-1734?**
   Scheme: CH1 C1 = point 1, R1 = 2, BMS+ = 3, KL15 = 4; CH2 = 9..12; CH3 = 17..20; CH4 = 25..28; tất cả `PortNumber = 1`.
   RB giả định bit = `(kênh−1)·8 + {0,1,2,3}` (tức point − 1), cổng = bit / 8. Tìm hàm ghi DO của Haosen: nó tính cổng/bit từ hai số này thế nào (point đếm từ 0 hay 1, `PortNumber` có được dùng không), `IsPointOpen = true` là ghi mức 1 hay 0. Nếu khác giả định của RB thì RB đang đóng nhầm relay — đây là giả thuyết nặng nhất còn lại ở phía phần mềm.
2. **`LoopConditions` chạy thế nào?** Với `{"Condition": "[BMS_Sys_STS]!=1", "Timeout": 15000, "Frequency": 500}`: lặp TRONG KHI điều kiện đúng hay CHO TỚI KHI đúng? Hết `Timeout` thì bước hỏng, hay chạy tiếp? Khi chưa có khung nào từ BMS thì `[BMS_Sys_STS]` mang giá trị gì (null, 0, chuỗi rỗng) và biểu thức ra đúng hay sai? Kết luận: bước 5 có thật sự đòi BMS đã phát CAN trước khi rest-bus chạy không.
3. **`MountCanDevice` trong nền tảng TEST** (SystemPlatform — không phải `S19BurnService.dll`): với bản ghi `Device` có `ZCAN_DEVICE = 17`, `NetCan = true`, `DvIndex`, `ChIndex`, `RemoteAddress`, `RemotePort`, `AdBaud` toàn 0 — hàm nào được gọi, gọi API nào (VCI_* hay ZCAN_*/zlgcan), với tham số gì. Đặc biệt: có lời gọi nào đặt baud / chế độ / điện trở đầu cuối / bộ lọc cho CANET không. Nếu có nhánh "AdBaud = 0 thì dùng mặc định X" thì X là bao nhiêu.
4. **Giá trị `[BMS_…]` lấy từ đâu:** luồng nhận nào đọc khung (từ `ChanN_1` hay cả `_2`), giải mã bằng DBC nào. Thiết bị `ChanN_2` được mount nhưng scheme không phát gì lên đó — nó dùng để làm gì.

## 2. Việc ưu tiên 2 — bằng chứng BMS từng nói chuyện TRÊN MÁY NÀY

1. `SaveCanLog` (scheme bước 16, gọi cho cả 8 thiết bị): ghi ra đâu, tên file, có chứa khung NHẬN không. Tìm các file đó trên đĩa (`D:\SystemPlatform`, `D:\HAOSEN`, `D:\test`, `C:\`); nếu có, liệt kê ID nhận được (0x215…?), ngày giờ, kênh.
2. MongoDB `TestDB` (chỉ đọc): các collection `EolDataReport`, `ChargeDataReport`, `EolTestInfoLog`, `FaultRecord`, `LogInfo` và các collection tên GUID. Tìm bản ghi có giá trị tín hiệu BMS thật (`BMS_Sys_STS`, `BMS_PackInsuRes`, `BMS_HVLinkVol_MEAS`, mã vạch pack). Báo: collection, số bản ghi, khoảng ngày, kênh, vài giá trị mẫu. Nếu mọi giá trị BMS đều rỗng/0 thì ghi rõ như vậy.
3. Từ hai mục trên kết luận một câu: máy này đã từng nhận được khung CAN của BMS hay chưa, lần cuối khi nào, kênh nào. Không có bằng chứng thì ghi "không có bằng chứng", không suy ra từ điện áp tủ.

## 3. Việc ưu tiên 3 — review UI bằng đọc code (vì sandbox của bạn không chạy được HttpListener)

Không cần bảng ✅. Chỉ báo LỖI hoặc THIẾU, mỗi mục: file:dòng · tình huống cụ thể dẫn tới sai · kết quả sai · mức (Chặn / Nên sửa / Gợi ý). Trước khi ghi một lỗi, đọc lại đúng dòng đó (U4 của R13 sai vì không đọc khai báo biến).

1. **Phân quyền:** lập bảng MỌI route trong `Console.cs` (`Handle`, `AuthRoutes`, `UserRoutes`, `Need`) × vai trò tối thiểu thực tế. Chỉ ra route nào đổi trạng thái (POST, xoá, chạy mô phỏng, dò thiết bị) mà Viewer gọi được, và route nào trả dữ liệu khi chưa đăng nhập.
2. **Tiếng Anh:** liệt kê từng chuỗi tiếng Việt do máy chủ sinh (`Console.cs`, `SimChannel`, ghi chú bước, thông báo lỗi) mà bảng dịch `tn()` trong `ConsoleHtml.cs` KHÔNG khớp được — kèm chuỗi và dòng sinh ra nó.
3. **Số liệu:** đọc code tính KPI và bảng "Theo từng bước" của chi tiết lần chạy; chỉ ra sai số học nếu có (ví dụ Ah tính sai dấu khi xả, thời gian bước cuối, chia cho 0 khi chỉ có 1 mẫu).
4. **Đầu vào xấu:** tên quy trình, tên người dùng, mã vạch, tham số `id` của `/api/run*`, `/api/flow*` — đường nào tới được hệ thống file mà không qua `SafeId`/`NameOk`.
5. **So với Haosen:** tối đa 5 thứ người vận hành cần trong một ca test pack thật mà console RB chưa có, xếp theo mức cần, mỗi thứ dẫn màn hình/class tương ứng của Haosen.

## 4. Vẫn nợ từ R12/R13
- Chuỗi `StartAction` (0x0211, 0x010A/0x0109, 0x0118, 0x0203, điều kiện, giá trị trả về).
- `DBCSignals.ver` / `id` được gán ở đâu; bộ đóng gói byte của `MapDBCFileStruct` (0x0118) kèm ví dụ byte.

## 5. Báo cáo
Ghi `R14-bao-cao.md` cạnh file này. Thứ tự làm: §1.1 → §1.2 → §1.3 → §2 → §1.4 → §3 → §4. Xong mục nào ghi mục đó. FACT = file:dòng của code được gọi trên đúng đường chạy, hoặc đường dẫn file/collection + giá trị đọc được; còn lại ghi INF.
