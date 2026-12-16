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
| Kênh | Chọn model, nhập/scan mã pack, chạy và dừng từng kênh |
| Quy trình | Soạn các bước sạc, xả, nghỉ và điều kiện cắt |
| Model pack | Gắn mã PN với quy trình, tiêu chí Đạt/Không đạt, **Spec kiểm**, duyệt model |
| Lịch sử | Danh sách lần chạy, đồ thị, xuất CSV, báo cáo |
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

Mỗi bước có: tên, chế độ (CC sạc/xả dòng không đổi, nghỉ…), dòng đặt, và các điều kiện cắt.

**Bật/tắt từng bước:** mỗi bước có ô đánh dấu ở cột đầu. Bỏ dấu = bước đó **không được nạp xuống tủ** và không chạy. Dùng để bỏ qua bước sạc, bước xả hoặc bước test mà không phải xoá. Lưu ý:
- Nếu bước cuối bị tắt, điều kiện "sang bước kế" của bước cuối còn lại tự đổi thành "dừng".
- Phần mềm từ chối chạy nếu mọi bước đều tắt, hoặc quy trình vừa có bước tắt vừa có bước lặp/nhảy bước.
- Sửa quy trình xong, model dùng quy trình đó phải được Quản trị duyệt lại.

**Điều kiện cắt** — mỗi dòng một điều kiện, theo mẫu:

```
<Loại> <>= hoặc <=> <giá trị> <Hành động>
```

| Loại | Ý nghĩa | Đơn vị |
|---|---|---|
| `Time` | Thời gian của bước | giây |
| `Soc` | SOC do BMS báo | % |
| `Voltage` | Điện áp pack | V |
| `Current` | Dòng điện | A |
| `Capacity` | Dung lượng đã nạp/xả trong bước | Ah |
| `Energy` | Năng lượng trong bước | Wh |
| `Power` | Công suất | kW |
| `Temp` | Nhiệt độ cao nhất | °C |
| `CellVMax` / `CellVMin` | Điện áp cell cao nhất / thấp nhất | V |

Hành động: `Next` (sang bước kế), `Stop` (dừng quy trình), `JumpTo n` (nhảy tới bước n).

Ví dụ:

```
Soc >= 31 Next          sạc tới SOC 31 % thì sang bước kế
Soc <= 31 Next          xả về SOC 31 % thì sang bước kế
Time >= 3000 Stop       quá 3000 giây thì dừng
Temp >= 45 Stop         nhiệt độ từ 45 °C thì dừng
CellVMax >= 3.6 Stop    cell cao nhất từ 3,6 V thì dừng
```

Dưới bảng bước có dòng **Mẫu điều kiện cắt**: bấm vào ô điều kiện của một bước, rồi bấm một mẫu để thêm, sau đó sửa con số. Các số trong mẫu chỉ là ví dụ, không phải giới hạn của pack.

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

**Sửa Spec kiểm** (chỉ Quản trị): bấm nút **Spec kiểm** ở model. Bảng hiện các thông số và hai ô Nhỏ nhất / Lớn nhất:

| Thông số | Dùng ở |
|---|---|
| SOC, điện áp pack, điện áp cell trước khi chạy | Bảng "trước khi chạy" |
| SOC, điện áp pack, điện áp cell sau khi chạy | Bảng "sau khi chạy" |
| Chênh áp cell (mV), chênh nhiệt (°C), nhiệt độ đầu dò | Trước, trong và sau |
| HVIL HS / LS, Pack ERROR Level, nhiệt độ shunt | Trước và sau; ERROR Level và shunt cả trong khi chạy |
| Dòng sạc, dòng xả, điện áp cell khi có dòng, BMS_HV_Sts, trạng thái rơ-le chính | Bảng "trong khi chạy" |

- Để trống cả hai ô = **bỏ** thông số đó khỏi danh sách kiểm. Nhập số = **thêm** vào danh sách kiểm.
- Nhiều model có thể dùng chung một hồ sơ spec; bảng ghi rõ các model bị ảnh hưởng.
- Mỗi lần lưu, phần mềm giữ bản sao hồ sơ cũ (`.bak-ngày-giờ`) và ghi vào nhật ký ai đã đổi thông số nào.
- Cửa sổ SOC, điện áp pack, cách điện và HVIL **trước khi chạy** còn được phần mềm dùng để chặn không cho đóng điện khi pack ngoài giới hạn. Các thông số còn lại dùng để đánh giá trong báo cáo.

## 8. File DBC (trang Cài đặt)

Ô **Đường dẫn file DBC**: ghi đường dẫn tới file DBC trên máy trạm (ví dụ `D:/dbc/ten-file.dbc`) rồi Lưu. Lần chạy kế tiếp dùng file này để giải mã BMS. Để trống = dùng file khai trong hồ sơ của model. Khi VinFast cập nhật DBC (ví dụ thêm nhiệt độ shunt cho pack LC), chỉ cần chép file mới vào máy và sửa ô này.

## 9. Báo cáo và file log

**Tự động:** sau mỗi lần chạy có pack, phần mềm xuất hai file vào thư mục báo cáo:

```
<mã pack>_<năm tháng ngày>_<giờ phút giây>_<PASS hoặc FAIL>.html     báo cáo đầy đủ, in được
<mã pack>_<năm tháng ngày>_<giờ phút giây>_<PASS hoặc FAIL>.csv      bảng log, mở bằng Excel
```

Thư mục mặc định: `D:\rb-console-data\bao-cao-tu-dong`. Đổi ở **Cài đặt → Thư mục xuất báo cáo tự động** (có thể là ổ mạng).

**Bằng tay:** trang **Lịch sử** → chọn lần chạy → *Báo cáo*.

Báo cáo gồm: thông tin lần chạy và kết quả; quy trình áp dụng; diễn biến thực tế; **kiểm tra trước khi chạy**; **kiểm tra trong khi chạy** (giá trị nhỏ nhất – lớn nhất khi tủ ra dòng); **kiểm tra sau khi chạy**; đồ thị; nội trở DCIR; cảnh báo và sự kiện. Mỗi dòng kiểm ghi số đo thật, tiêu chí của spec và đánh giá Đạt/Không đạt. Thông số chưa khai spec hiện "chưa có trong hồ sơ" và không được đánh giá.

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
| Nhiệt độ shunt của pack LC | Chờ file DBC cập nhật từ VinFast; khi có chỉ cần đổi file DBC (mục 8). |
| Kiểm Pack ERROR Level liên tục trong lúc chạy để tự dừng | Hiện mới đánh giá trong báo cáo (trước, trong, sau); chưa tự dừng lần chạy theo ERROR Level. |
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
