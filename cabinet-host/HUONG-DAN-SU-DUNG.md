# RB Pack Tester — Hướng dẫn cài đặt và sử dụng

Bản 15/12/2026 · trạm test pack A9 (tủ Sinexcel 4 kênh A9-1 … A9-4)

Tài liệu này dành cho người vận hành và kỹ sư nhà máy. Các giới hạn của pack (spec), file DBC và hồ sơ rest-bus là dữ liệu của khách hàng: **không nằm trong gói cài**, người có quyền nhập trên máy trạm.

---

## 1. Gói cài gồm gì

| Thành phần | Dùng để |
|---|---|
| `app\` | Chương trình (bản trạm thật: có driver nút E-STOP qua COM và thẻ I/O PCI-1734) |
| `cabinet-host\tools\bao_cao_lan_chay.py` | Công cụ lập báo cáo và file log sau mỗi lần chạy |
| `RB-Pack-Tester.cmd` | Chạy trên **trạm thật**, điều khiển tủ A9 |
| `RB-Pack-Tester-MO-PHONG.cmd` | Chạy **mô phỏng** trên máy bất kỳ, không điều khiển phần cứng |
| `du-lieu-mau\` | Quy trình và model mẫu cho bản mô phỏng |
| `HUONG-DAN-SU-DUNG.pdf` | Tài liệu này |

## 2. Cài đặt

1. Máy Windows 10/11 64 bit.
2. Cài **.NET 8 Runtime (x64)** của Microsoft (mục ".NET Runtime" tại trang tải .NET 8).
3. Cài **Python 3.10 trở lên** và đánh dấu "Add python to PATH" (cần cho báo cáo và file log tự động).
4. Giải nén gói vào một thư mục mới, ví dụ `D:\RB-Pack-Tester`. Không giải nén đè lên bản cũ.
5. Riêng trạm thật: máy đã cài driver thẻ Advantech PCI-1734 (DAQNavi) và cổng COM của nút E-STOP; cổng mạng nối tủ đặt `192.168.1.50`, tủ ở `192.168.1.20`.

Dữ liệu của trạm (lịch sử lần chạy, quy trình, model, tài khoản, cài đặt) nằm ở `D:\rb-console-data`, tách khỏi thư mục chương trình. Cập nhật chương trình không làm mất dữ liệu.

## 3. Khởi động

**Trạm thật:** bấm đúp `RB-Pack-Tester.cmd`. Trình duyệt mở `http://localhost:8088`, đăng nhập bằng tài khoản được cấp. Đóng cửa sổ đen = dừng phần mềm trạm.

- Không chạy cùng lúc với phần mềm Haosen (SystemPlatform/BTS) trên một tủ. File chạy tự kiểm và từ chối nếu Haosen đang mở.
- Tủ phải bật nguồn và đã bấm **Start** trên tủ. Nếu cả 4 kênh hiện "Mất kết nối" hoặc `ErrRestart`: tủ chưa Start, hoặc đang giữ lỗi cần xoá trên tủ.
- Phải có người ở nút **E-STOP** trong suốt lần chạy có điện áp cao.

**Mô phỏng:** bấm đúp `RB-Pack-Tester-MO-PHONG.cmd`, trình duyệt mở `http://localhost:8093`, không cần đăng nhập. Pin được mô phỏng, số liệu không phải số đo thật.

**Tự kiểm chương trình:** mở PowerShell trong thư mục `app`, chạy `.\rb-cabinet-host.exe --selftest`. Dòng cuối phải là `== PASS ==`.

## 4. Các trang của giao diện

| Trang | Nội dung |
|---|---|
| Tổng quan | Trạng thái 4 kênh, kết nối thiết bị, lần chạy đang diễn ra |
| Kênh | Chọn model, nhập/scan mã pack, chạy và dừng từng kênh; **bảng kiểm trước / trong / sau khi sạc** của lần chạy hiện ngay trên thẻ kênh |
| Quy trình | Soạn các bước sạc, xả, nghỉ và điều kiện cắt |
| Model pack | Gắn mã PN với quy trình, tiêu chí Đạt/Không đạt, **Spec kiểm**, duyệt model |
| Lịch sử | Danh sách lần chạy lọc theo ngày và kết quả, đồ thị, báo cáo, **xuất log tổng hợp** |
| Thiết bị, Nghiệm thu, Trạng thái phần mềm | Kiểm thiết bị ngoại vi, nghiệm thu trạm, phiên bản |
| Cài đặt | Thông tin trạm, file DBC, thư mục báo cáo tự động, WMS |
| Tài khoản | Người dùng và quyền (Xem, Vận hành, Quản trị) |

## 5. Chạy một pack

1. Trang **Kênh** → chọn kênh.
2. Scan hoặc gõ mã pack. Phần mềm **tự chọn model** theo mã PN trong mã pack (khai ở trang Model pack). Có thể chọn model bằng tay.
3. Bấm **Chạy**. Phần mềm thực hiện: cấp nguồn BMS → KL15 → chờ BMS đo cách điện → bật rest-bus → kiểm điều kiện trước sạc (SOC, điện áp pack, cách điện, HVIL) → đóng điện áp cao → chạy các bước của quy trình.
4. Kết thúc, kênh hiện **Đạt** hoặc **Không đạt** kèm lý do. Báo cáo và file log được xuất tự động (mục 9).

Lệnh từ WMS (cổng 8090) chạy đúng trình tự trên, không cần thao tác tay.

**Khi kết thúc hoặc khi lỗi**, phần mềm dừng theo thứ tự: dừng dòng → BMS cắt điện áp cao → **tắt KL15 trước** → **giữ nguồn BMS thêm tối thiểu 12 giây** để BMS lưu SOC → mới cắt nguồn BMS. Thời gian giữ đổi được bằng tham số `--kl15-hold <giây>`.

**Dừng khẩn:** nhấn nút E-STOP. Phần mềm gửi lệnh dừng rồi mở rơ-le ngay.

## 6. Soạn quy trình (trang Quy trình)

Mỗi bước có: tên, chế độ (CC sạc/xả dòng không đổi, nghỉ…), dòng đặt, và một bảng điều kiện.

**Bật/tắt từng bước:** mỗi bước có ô đánh dấu ở cột đầu. Bỏ dấu = bước đó **không được nạp xuống tủ** và không chạy. Dùng để bỏ qua bước sạc, bước xả hoặc bước test mà không phải xoá. Lưu ý:
- Nếu bước cuối bị tắt, điều kiện "sang bước kế" của bước cuối còn lại tự đổi thành "dừng".
- Phần mềm từ chối chạy nếu mọi bước đều tắt, hoặc quy trình vừa có bước tắt vừa có bước lặp/nhảy bước.
- Sửa quy trình xong, model dùng quy trình đó phải được Quản trị duyệt lại.

**Bảng điều kiện của bước.** Mỗi dòng gồm: tín hiệu, cách so sánh, giá trị, thời gian giữ, hành động.

1. Chọn model ở ô **Tín hiệu theo model**. Phần mềm đọc file DBC của model đó và đưa mọi tín hiệu BMS vào danh sách.
2. Ở bước cần sửa, bấm **Thêm điều kiện** hoặc bấm một **Mẫu**.
3. Gõ vài chữ vào ô tín hiệu để tìm, rồi chọn. Bên cạnh hiện nguồn (BMS, Tủ, Tính toán) và đơn vị.
4. Chọn cách so sánh: `≥`, `≤`, `=`, `trong khoảng`, `ngoài khoảng`. Nhập giá trị.
5. **Giữ (giây)**: điều kiện phải đúng liên tục bấy lâu mới tác động. 0 = tác động ngay.
6. Chọn hành động.

Các dòng là "hoặc": chỉ cần một dòng đạt. Muốn hai dòng phải **cùng đúng**, tích ô **Và** ở dòng dưới.

| Hành động | Tác dụng |
|---|---|
| Sang bước kế | Kết thúc bước, chạy bước tiếp theo. Ở bước cuối là hết quy trình |
| Nhảy tới bước | Nhảy tới số bước đã nhập |
| Kết thúc (đạt) | Hết quy trình, dừng bình thường |
| FAIL và dừng | Dừng theo trình tự bình thường, kết quả Không đạt |
| Ghi NG, chạy tiếp | Không dừng, nhưng kết quả cuối là Không đạt |
| Chỉ cảnh báo | Chỉ ghi vào nhật ký, không đổi kết quả |

**Tín hiệu có sẵn cho mọi model:**

| Tên | Ý nghĩa | Đơn vị |
|---|---|---|
| `Time` | Thời gian của bước | giây |
| `Soc` | SOC do BMS báo | % |
| `Voltage`, `Current` | Điện áp, dòng điện (trị số) do BMS báo | V, A |
| `Temp`, `TempMin` | Nhiệt độ cell cao nhất, thấp nhất | °C |
| `CellVMax`, `CellVMin` | Điện áp cell cao nhất, thấp nhất | V |
| `CabVoltage`, `CabCurrent` | Điện áp, dòng điện (trị số) do tủ đo | V, A |
| `Power` | Công suất do tủ đo | W |
| `Capacity`, `Energy` | Dung lượng, năng lượng trong bước | Ah, Wh |
| `CellVDiff` | Chênh áp cell | mV |
| `TempDiff` | Chênh nhiệt độ cell | °C |
| `TempRise` | Độ tăng nhiệt từ đầu bước | °C |
| `CurDiff` | Lệch dòng giữa tủ và BMS | A |

**Cần biết:**

- Bước nào cũng phải có một dòng `Time ≥` (thời gian tối đa, 1 đến 36000 giây). Tủ tự đếm thời gian này, không phụ thuộc máy tính.
- Điều kiện theo tín hiệu do máy tính xét, không xét 5 giây đầu của bước. Không dùng thay cho bảo vệ của tủ và BMS.
- Tín hiệu đang dùng làm điều kiện mà ngừng phát quá khoảng 7 giây thì trạm dừng và ghi "mất tín hiệu". Áp dụng cả cho bước cắt theo SOC. Riêng dòng "Chỉ cảnh báo" thì chỉ ghi nhật ký.
- **Chạy thử (dry-run)** chỉ xét được các tín hiệu có sẵn, không xét tín hiệu riêng trong DBC.
- Các số trong mẫu chỉ là ví dụ, không phải giới hạn của pack.

**Khi bấm Lưu**, phần mềm kiểm trước và từ chối nếu: bước thiếu thời gian tối đa; nhảy tới bước không có; khoảng bị ngược; quá 10 bước; tín hiệu không có trong DBC của model đang dùng quy trình; dòng đặt vượt trần dòng trong hồ sơ model. Quy trình lưu từ trước vẫn dùng được, không phải soạn lại.

**Phần luôn bật, không tắt được trên giao diện:** trình tự đóng và cắt HV, E-STOP, kiểm cách điện và HVIL, giới hạn dòng/áp của tủ và của hồ sơ pack. Khoảng điện áp pack trước khi đóng HV sửa được nhưng không xoá trống được.

### Lựa chọn cho từng bước và từng giai đoạn (ô tích)

Dưới mỗi bước có một hàng lựa chọn; phía trên bảng bước có hàng **Giai đoạn ngoài các bước**. Quy trình cũ không khai gì thì chạy như trước: đo tất cả, không tự dừng.

| Lựa chọn | Áp dụng cho | Tác dụng |
|---|---|---|
| **Đo** (ô tích theo nhóm số liệu) | mọi bước | Nhóm nào tích thì có trong báo cáo và file log của bước đó. Bỏ tích không làm phần mềm ngừng ghi dữ liệu gốc. |
| **Tự dừng khi vượt giới hạn** (ô tích theo mục) | mọi bước | Mục đã tích mà vượt giới hạn của hồ sơ model liên tục 2 giây thì phần mềm dừng lần chạy theo đúng trình tự dừng. Mục không tích chỉ ghi "Không đạt" trong báo cáo. Mục chưa có giới hạn trong hồ sơ thì không xét. |
| **Giới hạn dòng theo mức BMS cho phép** | bước CC, CC-CV | Ngay trước khi nạp bước cho tủ, nếu dòng đặt cao hơn mức BMS cho phép thì hạ xuống mức đó (làm tròn xuống). Chỉ hạ, không tăng; chỉ làm một lần lúc bắt đầu, không bám theo trong lúc chạy. |
| **Chu kỳ ghi (ms)** | mọi bước | Khoảng thời gian giữa hai lần ghi số liệu của bước (500–60000; 0 = mặc định 2000). |
| **Kết thúc sớm khi áp pack trôi dưới … mV/phút** | bước nghỉ | Sau ít nhất 60 giây nghỉ, nếu điện áp pack thay đổi ít hơn ngưỡng trong 60 giây gần nhất thì kết thúc bước nghỉ (sang bước kế hoặc hết quy trình). Điều kiện thời gian của bước vẫn là giới hạn trên. |
| **Đọc trước / Đọc sau** (ô tích theo nhóm) | giai đoạn | Chọn nhóm số liệu BMS đưa vào báo cáo trước và sau khi chạy. |
| **Đóng HV / Tắt nguồn** | giai đoạn | Tích thì báo cáo có bảng thời điểm và trạng thái của giai đoạn đó. |

Các mục tự dừng: áp cell (`cellVRun`), chênh áp cell (`cellVdiff`), nhiệt độ (`tempC`), chênh nhiệt (`tempDiff`), mức lỗi BMS (`errorLevel`), cách điện, lệch dòng tủ–BMS (`curDiff`). Giới hạn khai trong mục `limits` của hồ sơ model (file ngoài kho mã).

## 7. Model pack và Spec kiểm (trang Model pack)

- **Model** gắn một hay nhiều mã PN với một quy trình. Khi scan pack, phần mềm dò PN để chọn model.
- **Tiêu chí Đạt/Không đạt** của model: SOC cuối, điện áp pack cuối, nhiệt độ cao nhất. Để trống = không xét.
- **Duyệt:** Quản trị bấm *Duyệt* sau khi kiểm model. Sửa model, quy trình hoặc spec thì model trở về "chưa duyệt".

Bấm nút **Spec kiểm** ở model (chỉ Quản trị). Trang có ba phần: file DBC của model, bảng kiểm trước / trong / sau, và giới hạn dùng chung.

**Bảng kiểm trước / trong / sau khi sạc**

- Mỗi giai đoạn là một danh sách mục. Bấm **xoá** để bỏ một mục; mục có sẵn đã xoá nằm ở dòng "Đã xóa", bấm để lấy lại.
- **Thêm mục:** ở dòng cuối của giai đoạn, chọn tín hiệu trong DBC của model, đặt tên, nhập nhỏ nhất / lớn nhất / đơn vị rồi bấm *Thêm mục*. Cuối cùng bấm **Lưu**.
- Ô để trống = lấy theo giới hạn dùng chung (số mờ). Nhập số = giới hạn riêng của mục đó. Mục không có giới hạn nào thì chỉ ghi số đo, không đánh giá.
- **Dừng khi NG:** tích thì lần chạy tự dừng khi mục đó ngoài giới hạn (trong khi sạc: liên tục 2 giây).
- **Mục không đạt làm cả lần chạy FAIL:** đang tích thì chỉ cần một mục NG hoặc không có số đo là kết quả chung FAIL. Bỏ tích với model chỉ dùng để thử, sạc bù hay sạc hồi.
- Trong khi sạc, dòng điện chỉ đánh giá ở đoạn ổn định (bỏ 5 giây đầu và 2 giây cuối mỗi đoạn). Quy trình không có bước xả thì mục dòng xả ghi "không áp dụng".
- Xoá một mục ở bảng này **không** bỏ điều kiện chặn đóng điện: cửa sổ SOC, điện áp pack, cách điện, HVIL ở giới hạn dùng chung vẫn chặn như cũ.

**Giới hạn dùng chung của hồ sơ:** bảng các thông số và hai ô Nhỏ nhất / Lớn nhất:

| Thông số | Dùng ở |
|---|---|
| SOC, điện áp pack, điện áp cell trước khi chạy | Bảng "trước khi chạy" |
| SOC, điện áp pack, điện áp cell sau khi chạy | Bảng "sau khi chạy" |
| Chênh áp cell (mV), chênh nhiệt (°C), nhiệt độ đầu dò | Trước, trong và sau |
| HVIL HS / LS, Pack ERROR Level, nhiệt độ shunt | Trước và sau; ERROR Level và shunt cả trong khi chạy |
| Dòng sạc, dòng xả, điện áp cell khi có dòng, BMS_HV_Sts, trạng thái rơ-le chính | Bảng "trong khi chạy" |

- Để trống cả hai ô = thông số đó không có giới hạn chung.
- Nhiều model có thể dùng chung một hồ sơ spec; bảng ghi rõ các model bị ảnh hưởng.
- Mỗi lần lưu, phần mềm giữ bản sao hồ sơ cũ (`.bak-ngày-giờ`) và ghi vào nhật ký ai đã đổi thông số nào.
- Cửa sổ SOC, điện áp pack, cách điện và HVIL **trước khi chạy** còn được phần mềm dùng để chặn không cho đóng điện khi pack ngoài giới hạn. Các thông số còn lại dùng cho bảng kiểm và báo cáo.

## 8. File DBC

Mỗi model dùng một file DBC riêng: **Model pack → Spec kiểm → File DBC của model**. Trang ghi rõ file đang dùng, khai ở đâu, số tín hiệu BMS và ngày của file. Khi VinFast cập nhật DBC, chép file mới vào máy, chọn file đó rồi bấm *Đổi file*; model phải được duyệt lại. File sai hoặc không đọc được thì phần mềm từ chối.

Thứ tự áp dụng: file khai riêng cho model → file trong cấu hình chạy của model → file chung ở trang **Cài đặt** → file mặc định của phần mềm. File chung ở Cài đặt không còn đè lên model đã có file riêng.

## 9. Báo cáo và file log

**Tự động:** sau mỗi lần chạy có pack, phần mềm xuất hai file vào thư mục báo cáo:

```
<mã pack>_<năm tháng ngày>_<giờ phút giây>_<PASS hoặc FAIL>.html     báo cáo đầy đủ, in được
<mã pack>_<năm tháng ngày>_<giờ phút giây>_<PASS hoặc FAIL>.csv      bảng log, mở bằng Excel
```

Thư mục mặc định: `D:\rb-console-data\bao-cao-tu-dong`. Đổi ở **Cài đặt → Thư mục xuất báo cáo tự động** (có thể là ổ mạng).

**Bằng tay:** trang **Lịch sử** → chọn lần chạy → *Báo cáo*.

**Log tổng hợp:** trang **Lịch sử** → chọn *Từ ngày*, *đến ngày* và kết quả (Tất cả / Đạt / Không đạt) → *Xuất log tổng hợp*. File CSV có 5 cột: `S/N, SOC thực tế, Kênh sạc, Ngày giờ sạc xả, Program Result`. Lần chạy bị dừng giữa chừng tính là FAIL.

Báo cáo gồm: thông tin lần chạy và kết quả; quy trình áp dụng; diễn biến thực tế; **kiểm tra trước khi chạy**; **kiểm tra trong khi chạy** (giá trị nhỏ nhất – lớn nhất khi tủ ra dòng); **kiểm tra sau khi chạy**; đồ thị; nội trở DCIR; cảnh báo và sự kiện. Mỗi dòng kiểm ghi số đo thật, tiêu chí của spec và đánh giá Đạt/Không đạt. Thông số chưa khai spec hiện "chưa có trong hồ sơ" và không được đánh giá. Ba bảng này là đúng bảng phần mềm đã chấm lúc chạy và quyết định kết quả PASS/FAIL (các lần chạy trước bản 16/12/2026 vẫn lập báo cáo theo cách cũ).

Mục **Số liệu theo từng chu trình** của báo cáo có một bảng cho mỗi giai đoạn và mỗi bước (Đọc trước, Đóng HV, từng bước sạc / xả / nghỉ, Đọc sau, Tắt nguồn), chỉ gồm các nhóm đã tích trong quy trình. Số liệu mới gồm: lệch dòng tủ–BMS, độ tăng nhiệt, độ hồi áp lúc nghỉ, thời gian đóng HV, thời gian giữ nguồn BMS sau khi tắt KL15. Tín hiệu mà BMS không phát thì ghi "không có tín hiệu".

Kèm theo còn có file `<tên báo cáo>_VF.csv` theo mẫu bảng của VinFast: `TestCaseNo, TestCaseName, TestCaseResult, TestItemNo, TestItemName, MeasuredValue, MinRange, MaxRange, UnitType, Result`.

File CSV có cùng các dòng kiểm đó theo ba giai đoạn, kèm mã pack, model, kênh, giờ bắt đầu/kết thúc và kết quả.

Dữ liệu gốc của từng lần chạy (số đo 5 giây/lần, mọi tín hiệu BMS, khung CAN thô, sự kiện) nằm ở `D:\rb-console-data\his\<mã lần chạy>\`.

## 10. Đồ thị

Trên đồ thị của kênh và của lần chạy, bấm vào tên một đường trong chú giải để **ẩn/hiện** đường đó (điện áp, dòng, SOC, nhiệt độ…).

## 11. Những điểm chưa có trong bản này

| Nội dung | Tình trạng |
|---|---|
| Đọc mã pack từ BMS để so với mã scan | Chưa dùng được: các file DBC hiện có không có tín hiệu mã pack. Cần VinFast cho biết tín hiệu hoặc lệnh chẩn đoán để đọc. Ô "Tín hiệu mã pack" ở Cài đặt để trống. |
| Điện áp HVIL HS / LS | Phần mềm đọc và đánh giá khi BMS phát khung chứa hai tín hiệu này; có lần chạy BMS không phát, khi đó báo cáo để trống. |
| Nhiệt độ shunt của pack LC | Chờ file DBC cập nhật từ VinFast; khi có chỉ cần đổi file DBC của model (mục 8). |
| File log dạng .xlsx giống hệt trạm Phase I | Hiện xuất .csv (Excel mở được) và .html. |

## 12. Xử lý sự cố thường gặp

| Hiện tượng | Kiểm tra |
|---|---|
| 4 kênh "Mất kết nối", cảnh báo lỗi truyền thông | Tủ đã bật nhưng chưa bấm Start, hoặc E-STOP của tủ đang nhấn |
| Kênh `ErrRestart` hoặc `Protect` | Bấm Stop kênh đó trên giao diện rồi Start lại; nếu còn, xoá lỗi trên tủ |
| Không đóng được điện, lý do "ngoài cửa sổ OCV/SOC" | Pack ngoài giới hạn trước sạc của spec; dùng model sạc hồi đã được duyệt, không tự nới giới hạn |
| BMS không lên tiếng | Kiểm dây CAN, cổng CANET, tốc độ baud, nguồn 12 V BMS |
| Không có file báo cáo tự động | Máy chưa cài Python hoặc model chưa gắn hồ sơ spec; xem trang Tài khoản → Nhật ký, dòng `report-auto` |
| Model "chưa duyệt" không chạy được | Quản trị vào Model pack bấm Duyệt |

Góp ý và báo lỗi: gửi anh Hoài (Red-Blue).
