# Việc giao DeepSeek — R20: bố cục BYTE của chuỗi Start VF3 (0x0211, 0x0118, 0x0202) dựng từ `test.flow`

> NỘI BỘ Red-Blue — không commit. Lập 03/12/2026 bởi Claude Code.
> Code RB: nhánh `cabinet-host-p0`, commit `d597290`. Không chạy phần cứng, không chạy Haosen. MongoDB chỉ ĐỌC.
> Lượt này CHỈ có một mục tiêu. Không làm việc khác cho tới khi §1 xong. Báo cáo không được nhận nếu §1.1 hoặc §1.3 ghi "CHƯA LÀM".

## 0. Phản hồi R19

**Nhận (Claude đã mở từng dòng và mở lại `D:\test\test.flow`):**
- VF3 đi `StartAction` → `SendCmdAdv` `BTS.cs:199599`. Bảng 13 lệnh: các điều kiện của dòng 2–13 khớp code.
- Nội dung `test.flow`: 6 bước (STEPNAME 1, 17, 1, 33, 1, 255; bước 2 và 4 có `STEPPARAM1 = 52`), `DBCSignals` 8 dòng, `BOOKMARKTABLE` 0, `CUSTOMPARAM` 0, `CONSTPARAMS`/`VALUEPARAMS` = một dấu cách, `GlobelMatrix`/`InitModelParam` rỗng, `GLOBELPARAM` khác rỗng.
- Bố cục 0x0301 (§2.3).

**Sai — dòng 1 của bảng §1.2 và kết luận §1.3:**
R19 ghi 0x0211 "chỉ gửi khi `GlobalMatrix ≠ ""` && `list8.Count > 0`" ⇒ "❌ không gửi". Đọc lại `BTS.cs:199800-199836` theo ngoặc:
```
if (b != 6 && b < 12) { if (!flag2) { … flag2 = true; } }
else if (flag2) { … if (!string.IsNullOrEmpty(info.GlobalMatrix)) { … list.AddRange(list8); } flag2 = false; }
Log.Write(…);                                   ← đã RA NGOÀI khối else-if
SendAdvStepInfoCmd sendAdvStepInfoCmd = new SendAdvStepInfoCmd();
sendAdvStepInfoCmd.stepInfo = advStepInfoStt;
sendAdvStepInfoCmd.cmd = 529;
CmdReturn cmdReturn = dInfo.SendCmd(sendAdvStepInfoCmd, 60000);
```
Điều kiện `GlobalMatrix` chỉ quyết định có nối `list8` vào `list` hay không. **0x0211 luôn được gửi.**
⇒ Chuỗi Start VF3 = `0x0211 → (0x0206 nếu list.Count > 0) → 0x0118 → 0x0202 → 0x0301`.
Bài học: điều kiện "bao quanh" phải xác định bằng cách đếm ngoặc `{ }`, không phải bằng dòng `if` gần nhất phía trên.

**Chưa làm trong R19:** §1.4, §1.5, §2.1, §2.2, §2.5, §3. Lượt này chỉ lấy §2.1/§2.2 (+0x0118, 0x0206); phần còn lại xếp ở §2 bên dưới, làm SAU.

Dữ kiện thêm Claude đọc được từ `test.flow`: bước 2 và bước 4 có `BMSADVANCEDSET = "或|DBC_C1-BMS_SocActual_EST_1|1"` (điều kiện cắt theo SOC của BMS); bước 6 có `BMSADVANCEDSET` = một ký tự U+3000.

## 1. Việc DUY NHẤT của lượt này — byte thật của từng lệnh

Quy ước: kích thước = payload SAU `cmd` (2 byte). Số nguyên little-endian trừ khi code nói khác. Với mỗi lệnh phải có đủ BỐN thứ:
(a) file:dòng của hàm đóng gói (`pack`/`GetBytes`/`ToBytes`) và của hàm dựng struct;
(b) bảng `offset · trường · kiểu · kích thước · giá trị lấy từ đâu (cột nào của bảng STEP/CHANNEL/DBCSignals, hay hằng số)`;
(c) tổng kích thước, tính bằng cộng cột kích thước — ghi phép cộng ra;
(d) **dump hex đầy đủ payload dựng từ `test.flow`**, có chú thích trường. Viết script Python (`sqlite3` + `struct`, bỏ 16 byte đầu của file) để trong `_r20\`, in ra hex; Claude sẽ chạy lại và so. GUID sinh ngẫu nhiên lúc chạy thì dùng `00…` và ghi rõ.

### 1.1 0x0211 `SendAdvStepInfoCmd`
- Class + `pack` trong `NetConnectHelper.cs` (tìm `class SendAdvStepInfoCmd`), struct `AdvStepInfoStt` (mọi trường, kích thước mảng cố định).
- `StepLoader.StepAdvInfoToStruct(info, dbcflag, 1, version, stepList, ref tripartite)` (tìm trong `SqliteDataServer.cs`, cùng file với `MatrixLimitDataToStruct` ở `:50565`): từng phép gán, cột CHANNEL nào vào trường nào, tham số thứ ba (=1) và `dbcflag` (=true) đổi cái gì, `version` lấy từ đâu (bảng `VERSION` của file hay `SysVersion`).
- `TripartiteEquipmentProCmd`: mã lệnh gì, có được gửi trong đường này không (đếm ngoặc `:199612-199830`), điều kiện.

### 1.2 0x0118 `DBCSignalValueParamCmd` với 8 tín hiệu của `test.flow`
- Bố cục đã biết (`guid[40] + count i16 + N × {iStepId i32, iSignalIndex i32, iDataType u8, iDataValue i32|f64, iSendinterval i32, iSendNumber i32, iSendRange u8}`). Việc cần làm: `StepLoader.DBCSianalDataToStruct(stepList)` — file:dòng, nó lấy phần tử từ CỘT NÀO của `STEP` (không phải từ bảng `DBCSignals`?), bao nhiêu phần tử ra với `test.flow`, giá trị từng trường. In 8 dòng bảng `DBCSignals` (tất cả cột) vào báo cáo.
- Câu hỏi then chốt: bảng `DBCSignals` (định nghĩa tín hiệu: message_id, start_bit, factor…) được gửi xuống tủ bằng lệnh NÀO? 0x0118 chỉ mang chỉ số + giá trị. Tìm nơi dùng `MapDBCFileCmdPackage` (`NetConnectHelper.cs:17703`) và `ResetBindDbcToCANID` (`BTS.cs`, gọi từ `Start` `:17146`): mã lệnh, khi nào gửi (lúc start hay lúc gán DBC cho kênh từ trước), file:dòng. `GLOBELPARAM = "D|B|1|<32 hex>/"` nghĩa từng phần là gì.

### 1.3 0x0202 `SendStepDataCmd`
- Class + `pack` (`NetConnectHelper.cs`), các trường đầu khung: `guid`, `StepCount`, `startStepId`, `StepLen` (`BTS.cs:200062-200070`) — thứ tự và kiểu khi đóng gói.
- Struct `StepUnit`: mọi trường, kích thước. Tổng một bước = ? byte (đối chiếu hai con số 320 và 384 đang treo ở D02 mục 7: con nào là của `StepUnit`, con kia từ đâu).
- `StepLoader.StepDataToStruct(stepList, version, dbcflag)`: bảng ánh xạ cột `STEP` → trường `StepUnit` cho 6 bước của `test.flow` (STEPNAME 1/17/33/255 mã hoá thành gì; `STEPPARAM1 = 52` vào trường nào, đơn vị, hệ số nhân; điều kiện cắt thời gian/điện áp/dòng; `BMSADVANCEDSET` "或|DBC_C1-BMS_SocActual_EST_1|1" được mã hoá vào trường nào, toán tử "或", ngưỡng nằm ở đâu).
- `ApendBmsProtectDataToStruct` — có được gọi trong đường `199599` không (R18 dẫn nó ở `:198784`, thuộc overload KHÁC). Nếu không, ghi "không gọi trong đường này".
- Dump hex: bước 1 (nghỉ) và bước 2 (sạc 52 A) đầy đủ; 4 bước còn lại chỉ cần ghi khác bước 1/2 ở offset nào.

### 1.4 0x0206 `SendMatrixLimitTableCmd` — gửi hay không
`MatrixLimitDataToStruct` (`SqliteDataServer.cs:50565`): với 6 bước của `test.flow` trả về bao nhiêu phần tử (lần theo code với giá trị cột thật, không đoán). Nếu > 0: bố cục + dump hex như các lệnh trên. Nếu = 0: ghi "không gửi" kèm dòng điều kiện.

### 1.5 Bảng tổng kết (đặt ở ĐẦU báo cáo)
| Thứ tự | cmd | Gửi với test.flow? | Kích thước payload (byte) | Dòng `SendCmd` |
Một hàng cho mỗi lệnh thực gửi, đúng thứ tự.

## 2. Chỉ làm sau khi §1 xong

1. 0x0201 (`.cmd = 513`, `BTS.cs:195987`, `NetConnectHelper.cs:5426`): thuộc class/hàm nào, hành động người dùng nào.
2. `SocketConfig`: nơi nạp (file:dòng) + giá trị trong file cấu hình HSBT trên máy này (không chép mật khẩu/khoá nếu gặp).
3. Nợ R18 §1.4, §1.5; hồ sơ BMS (R19 đề bài §3.1); D01/D02/D03.

## 3. Báo cáo

`R20-bao-cao.md`: bảng §1.5 ở đầu, rồi §1.1 → §1.4, rồi §2.
- Mỗi FACT một file:dòng; điều kiện bao quanh xác định bằng đếm ngoặc.
- Kích thước phải là kết quả phép cộng ghi rõ, và khớp độ dài dump hex.
- Trường nào không lần ra nguồn giá trị: ghi CHƯA BIẾT ở đúng hàng đó, không bỏ hàng.
- Mục chưa làm ghi "CHƯA LÀM" ở đầu mục.
