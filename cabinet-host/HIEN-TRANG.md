# RB Pack Tester — hiện trạng (cập nhật 09/12/2026)

Tài liệu tóm tắt toàn bộ thông tin của phần mềm `rb-cabinet-host` (RB Pack Tester) tại thời điểm 07/12/2026.
Chi tiết kỹ thuật từng phần: `README.md`, `RIG-CHECKLIST.md`, `TEST-REPORT.md`, `DRIVERS.md` cùng thư mục; kiến trúc tổng: `../HAOSEN-REPLACEMENT-ARCH.md`.

> **Không có trong Git (cố ý):** giới hạn pack của khách hàng, mật khẩu, khoá SSH, dữ liệu chạy của trạm, tài liệu trao đổi nội bộ. Xem mục 8.

## 1. Thiết bị

| Hạng mục | Thông tin |
|---|---|
| Tủ sạc | **A9** (Sinexcel), 4 kênh: **A9-1, A9-2, A9-3, A9-4** |
| Địa chỉ tủ | 192.168.1.20 — TCP 10001 (lệnh + LifeSync, một kết nối dùng chung), TCP 10004 (đọc gdb), UDP 10000 (realtime) |
| PC trạm | Ethernet 2 = 192.168.1.50, nối riêng tới tủ |
| CAN tới BMS | CANET 10.227.234.5 (A9-1: cổng 4001, A9-2: 4003) và 10.227.234.6 (A9-3: 4001, A9-4: 4003) — theo cấu hình trong phần mềm, chưa xác nhận trên dây thật của bộ rig |
| I/O | PCI-1734 (32 DO), E-STOP là tiếp điểm khô qua TX–RX của COM5 |
| Tín hiệu crash | nguồn Victor (SCPI, cổng 8010) |

Trong lệnh dòng lệnh, số kênh 1…4 tương ứng A9-1…A9-4 (ví dụ `--rig-charge 1` = A9-1).

## 2. Phần mềm làm được gì

- **Giám sát**: đọc realtime 4 kênh (trạng thái, V, I, T, bước, cảnh báo DC/AC đã giải mã), đọc cửa sổ giới hạn kênh và lịch sử lỗi của tủ.
- **Điều khiển tủ** (đã chạy trên tủ thật, A9-1, không pack, bước nghỉ): nạp quy trình (0x0211, 0x0202), Start (0x0301), Stop (0x0302), Xoá lỗi (0x0310), Tạm dừng / Tiếp tục, Nhảy bước (0x0305). Mọi lệnh ghi đều đi qua khoá E-STOP; riêng Stop (0x0302) vẫn được gửi khi E-STOP đã nhấn, gửi tới tủ rồi phần mềm mở rơ-le ngay, không chờ dòng về 0 (chưa thử trên phần cứng có dòng).
- **Chuỗi có pack** (`--rig-charge … --stage hv | charge`): crash-PWM → BMS+ → KL15 → BMS tự đo cách điện 30 s (chưa có rest-bus) → xét ngưỡng → rest-bus 15 s → rơ-le → yêu cầu HV → so OCV → sạc/xả → dừng có trình tự. Đã chạy với pack thật ngày 07–08/12/2026 (xem mục 6 và các mục 08/12 cuối file). Cảnh báo "DBC offline" của tủ không làm dừng theo mặc định.
- **Chạy có pack từ console** (từ 08/12/2026): nút Start với quy trình có sạc/xả sẽ chạy đúng chuỗi trên ở một tiến trình riêng — cần model đã duyệt, mã sản xuất, và model có tên trong `PackRun` của `settings.json` (tham số riêng của model; quản trị sửa trong file, giao diện không sửa). Kênh được phép: `PackRunChannels` (mặc định "1"). Theo dõi và dừng ở ô "Lần chạy" trên trang Tổng quan; log ở `pack-test-log/console-*.txt`. **Mới kiểm bằng selftest, chưa bấm thật trên tủ.**
- **Số đo mở rộng của BMS** trong lần chạy `hv` / `charge` (có `--his`): áp từng cell, từng đầu dò nhiệt, cell cao/thấp nhất và chênh lệch, cách điện, dòng cho phép, SOH, Ah/Wh đếm theo dòng BMS, nội trở DCIR từ bước dòng (pack và từng cell), cờ lỗi BMS, sự kiện. Ghi vào thư mục lần chạy (`tele.csv`, `temps.csv`, `cells.csv`, `events.csv`, `dcir.jsonl`; thêm `--can-log` thì ghi mọi khung BMS vào `can.csv`). Trang phiếu lần chạy trong Lịch sử vẽ đồ thị U, I, P, SOC, Ah, nhiệt độ từng đầu dò, áp cell, cách điện, lưới từng cell, bảng nội trở, danh sách sự kiện; lần chạy đang diễn ra thì tự cập nhật.
- **Console web 10 trang** (VI/EN, có đăng nhập, 3 vai trò Xem / Vận hành / Quản trị): Tổng quan, Kênh, Quy trình, Model pack, Lịch sử, Thiết bị, Nghiệm thu, Trạng thái phần mềm, Cài đặt, Tài khoản.
- **Model pack**: mỗi model gắn một quy trình, một hoặc nhiều mẫu mã sản xuất (PN), tiêu chí Đạt/Không đạt và phải được quản trị duyệt trước khi chạy. Sửa quy trình sau khi duyệt thì phải duyệt lại.
- **Báo cáo**: theo từng lần chạy và theo mã sản xuất, có đầu trang khách hàng / nhà cung cấp và ô ký.
- **Sao lưu**: nút Sao lưu trong trang Cài đặt tạo file zip (không gồm tài khoản).

## 3. Chạy phần mềm

```bash
# kiểm tra (không cần tủ)
dotnet build -c Debug -o D:/rb-build-plain
D:/rb-build-plain/rb-cabinet-host.exe --selftest          # phải ra == PASS ==

# bản dùng trên trạm (có PCI-1734 + cổng COM)
dotnet build -c Debug -p:RbDaqnavi=true -p:RbSerial=true -o D:/rb-build-rig

# console nối tủ thật (cổng 8088, có đăng nhập)
D:/rb-build-rig/rb-cabinet-host.exe --console D:/rb-console-data --live 192.168.1.20 --port 8088 --dash-port 8080

# chuỗi có pack — KHÔNG có --go thì chỉ in kế hoạch, không mở thiết bị
D:/rb-build-rig/rb-cabinet-host.exe --rig-charge 1 --stage charge --amps 5 --max-secs 60 --his D:/rb-console-data --barcode <mã quét>

# kiểm offline cách giải mã tín hiệu BMS từ file khung CAN đã ghi (mỗi dòng: ms,idHex,dataHex)
D:/rb-build-plain/rb-cabinet-host.exe --can-replay <file>
# thêm --his <thư mục console>: dựng một lần chạy trong Lịch sử từ file đó để xem đồ thị / cell / nội trở trên console
```

Lưu ý vận hành:
- Trước mọi lệnh `--rig-*` hoặc `--live`: không được có tiến trình Haosen (HSBT / SystemPlatform) đang chạy.
- Nấc `hv` / `charge` chạy được khi console đang mở: console thấy khoá kết nối tủ thì tự nhả kết nối 10001, hiện trạng thái lần chạy trên trang Tổng quan, xong thì nối lại.
- Phải dừng console trước khi build lại bản rig (file dll bị khoá).

## 4. Thư mục dữ liệu của trạm (ngoài Git)

`D:\rb-console-data\`
- `settings.json` — khách hàng, nhà cung cấp, nhà máy / dây chuyền / trạm, bắt buộc mã sản xuất, bắt buộc duyệt
- `models.json` — model pack: mẫu mã, quy trình, tiêu chí, người duyệt
- `flows\*.json` — quy trình test
- `his\` — lịch sử lần chạy (mẫu đo, cảnh báo, kết quả, lý do)
- `users.json`, `audit.csv` — tài khoản và nhật ký thao tác
- `backup\` — các bản sao lưu zip

Hồ sơ giới hạn pack: `D:\A9 Charger - Khảo Sát\pack-ho-so-LOCAL\` (bảo mật, chỉ trên máy).
Hồ sơ rest-bus / tên tín hiệu: `C:\RnB\rnbc-r059-hwtest\hwtest\profiles\`.

## 5. Model đã nạp vào console

| Model | Quy trình | Tiêu chí | Duyệt | Ghi chú |
|---|---|---|---|---|
| VF3 CKD | xả → sạc → nghỉ | SOC cuối, nhiệt độ | đã duyệt 07/12 | hồ sơ đã được VinFast xác nhận |
| VF3 LC | xả → sạc → nghỉ | SOC cuối, áp pack, nhiệt độ | đã duyệt 07/12 | hồ sơ mô phỏng |
| VF6 | sạc → nghỉ | chưa có | chưa | hồ sơ mô phỏng, VinFast ghi "tham khảo Phase 1" |
| M-Green | chưa có | chưa có | chưa | hồ sơ thiếu dòng sạc và SOC đích |
| THU-NGHI | 2 bước nghỉ | — | đã duyệt | model thử, không dòng |

Mẫu mã sản xuất (PN) của từng model lấy theo email VinFast ngày 26–27/11/2026, lưu trong `models.json`; khớp theo tiền tố của mã quét.
VF2 chưa có hồ sơ giới hạn nên chưa nạp.

## 6. Đã kiểm chứng

- Selftest: PASS (codec, quy trình, console, model, báo cáo, sao lưu, lịch sử, mẫu mã).
- Tủ thật A9-1, không pack: Start / Stop / Xoá lỗi / Tạm dừng / Tiếp tục / Nhảy bước chạy từ console, tủ xác nhận từng lệnh.
- Giải mã tín hiệu BMS: đối chiếu với một phiên test thật của trạm OP1 (gần 1 triệu khung, pack VF3): 9 tín hiệu (trạng thái HV, trạng thái hệ thống, HVIL, cách điện, áp, dòng, SOC, dòng cho phép sạc, nhiệt cell cao nhất) đọc đúng; dòng dương = sạc.
- Pack thật (mẫu master VF3 CKD) trên A9-1, 07/12/2026, từng nấc do người phụ trách duyệt: nghe thụ động, đánh thức BMS, đóng HV, sạc ngắn, E-STOP thật khi đang có dòng, quy trình thử nhiều bước (sạc → xả → nghỉ), quy trình VF3 CKD đầy đủ (console ghi Đạt), xả trả SOC. Ghi nhận:
  - BMS trả lời 28 ID trên CANET 10.227.234.5 cổng 4001; cổng 4002 không có khung.
  - Tủ báo cảnh báo DC bit 58 (DBC offline) khoảng 1,7 s sau Start vì RB không gửi 0x0105/0x0106; tủ vẫn sạc/xả bình thường. Chạy cần cờ `--allow-dbc-offline`.
  - Realtime của tủ trễ 1–2 s sau Start/Stop; dòng của BMS (CAN) mới là số để đo. Sau lệnh Stop, dòng BMS về dưới 1 A trong 78–94 ms.
  - Khi xả, SOC do BMS báo giảm chậm hơn nhiều so với Ah đếm được; khi sạc thì khớp. Phiên Haosen cũ của OP1 cũng như vậy (xả 6,1 Ah, SOC chỉ giảm 1,8 %), tức là cách BMS tính, không phải do RB. Không dùng riêng SOC của BMS làm điều kiện dừng xả; dùng `--max-ah` để dừng theo Ah đếm được.
  - Cách điện: BMS phát 5535 rồi 3999 kΩ ngay sau khi thức — đó là giá trị mặc định. Ở phiên Haosen, BMS thức 59 s rồi mới đóng HV và giá trị đổi thành số đo (14881 rồi 16577 kΩ) ở giây 13 và 24. RB trước đây đóng HV sau 2–3 s nên phép kiểm cách điện xét trên giá trị mặc định. Đã sửa: chờ 30 s (`--ins-settle`) rồi mới xét.
  - Pack master: hai giá trị cell cuối (113, 114) trùng hệt giá trị 110, 111 ở mọi bản ghi; tổng 112 giá trị đầu khớp áp pack. Dùng `--cells 112` để bỏ hai ô dư.
  - BMS phát áp cell trong khung đánh số (38 khung × 3 giá trị = 114 giá trị) và 14 đầu dò nhiệt (2 khung × 7).
- Tên cảnh báo DC: đối chiếu với bảng của phần mềm gốc (bit 4 pin thấp áp, bit 6 pin chưa nối, bit 17 khởi động thất bại, bit 58 DBC mất kết nối).

## 7. Chưa xong

- Job của RB-WMS (hợp đồng e09) đã ra được tủ thật A9-1 qua console (`--wms-port 8090 --wms-bind <IP> --bin-map bin-19=1`): chỉ model đã duyệt. Quy trình bước nghỉ gửi thẳng xuống tủ; quy trình có sạc/xả đi chuỗi có pack, cùng điều kiện với nút Start của console (từ 08/12/2026, **chưa thử với job WMS thật**). RB-WMS đã gửi 3 job thật ngày 07/12/2026 (vòng đời job đúng hợp đồng); phía WMS đặt thời gian chờ 30 s vì tủ trả lời Start sau khoảng 5 s.
- Số đo mở rộng (cell, đầu dò nhiệt, DCIR): đã chạy với pack thật 07–08/12/2026. Pack master: giá trị 113, 114 lặp lại 110, 111 nên dùng `--cells 112`. Điểm còn mở: SOC từng cell BMS không phát; nội trở theo module cần biết cell nào thuộc module nào.
- Lần chạy có pack dừng được từ console (nút Dừng lần chạy, quyền Vận hành): dừng có trình tự như Ctrl+C. Đã thử với pack thật 08/12/2026 khi đang xả 5 A.
- Nấc `charge` dòng lệnh: mặc định sạc một bước tới SOC đích. Thêm `--flow <file>` thì chạy quy trình nhiều bước (xả → sạc → nghỉ): tủ tự đếm thời gian từng bước, PC xét SOC của BMS rồi gửi 0x0305 nhảy bước. Đường nhiều bước đã chạy với pack thật 07/12/2026.
- Tên bit cảnh báo DC của tủ: nạp từ tệp của trạm `cabinet-alarm-names.json` (ngoài Git). Cột mã trong lịch sử lỗi của tủ (gdb 0x3101) chưa đối chiếu được với bảng tên nào.
- Lệnh Reset quy trình (0x0306) và gán CAN/DBC (0x0106): **bị cấm gửi** ở mọi lối (giao diện, dòng lệnh, WMS) ngay tại cổng ghi.
- Tiêu chí của VF6 và quy trình M-Green: đã rà dữ liệu trên máy 08/12/2026, không đủ (xem mục 08/12 bên dưới); vẫn chờ thông tin từ VinFast.

## 8. Quy tắc bắt buộc

- Clean-room: không chép mã hay DBC của Sinexcel / Haosen / VinFast vào sản phẩm; tên tín hiệu và giới hạn đọc từ file hồ sơ lúc chạy.
- Chỉ gửi lệnh ghi xuống tủ trên bộ rig có E-STOP; không bỏ qua E-STOP; không nạp firmware vào tủ hay BMS đang vận hành.
- Giới hạn pack của khách hàng là bảo mật: chỉ lưu trên máy trạm, không đưa vào Git.
- Mật khẩu, khoá SSH, chuỗi kết nối: không ghi vào tài liệu, báo cáo hay Git.
- MongoDB TestDB của trạm: chỉ đọc.

## 9. Nơi lưu

- Git: `github.com/LeThanhHoai-RnB/rb-pack-tester`, nhánh `cabinet-host-p0` (mã nguồn + tài liệu này).
- Google Drive: thư mục "RB Pack Tester" (bản đóng gói mã nguồn + tài liệu này); thư mục "A9-khao-sat" (gói khảo sát nội bộ chia 8 phần, tài liệu A9-PM-01…06 và HW-00…11).
- Tài liệu thiết kế phần cứng HW-00…HW-11: `../hardware/` trong Git.

## 08/12/2026 — cách điện BMS vẫn là giá trị mặc định

- Nấc 2 (HV, giữ 30 s, `--ins-settle 30`) trên A9-1 với pack master: Pass, dừng có trình tự, 32 DO = 0. Lịch sử `20261208-081926-093`.
- Chờ 30 s **không** làm đổi giá trị cách điện: khung 0x305 của BMS dừng ở giá trị thứ hai sau khi thức (3999 kΩ, bit Mon_Sts = 1) suốt lần chạy. Phiên Haosen OP1: cùng hai giá trị đầu, rồi 14881 kΩ ở 12,8 s và 16577 kΩ ở 23,9 s (Mon_Sts = 0).
- Khác biệt đã thấy (đo, không suy đoán): log phát của Haosen (`D:\SystemPlatform\CanDebug`) cho thấy khung 0x217 có bit 0x40 ở byte 1 chỉ BẬT 15 s đầu rồi TẮT hẳn; RB phát khung này theo hồ sơ với bit đó BẬT suốt. Ý nghĩa bit là SUY LUẬN (khung không có trong DBC), chưa có xác nhận của VinFast.
- Đã thêm tuỳ chọn `--ins-req ID:BYTE:MASK:GIÂY` (mặc định không dùng = phát như hồ sơ) để thử xung giống Haosen; có selftest. **Chưa chạy trên pack** — chờ anh Hoài duyệt.
- Hệ quả hiện tại: bước cách điện của RB đang ĐẠT trên một giá trị mặc định của BMS, chưa phải số đo thật.

## 08/12/2026 — toàn bộ tín hiệu BMS

- Mọi tín hiệu BMS phát (trừ bộ đếm/checksum/ô dự trữ và ô giá trị của khung đánh số) được giải mã theo DBC nạp lúc chạy, ghi `bms.csv` trong thư mục lần chạy (dòng 2 là đơn vị), tải được từ console.
- Trang lần chạy có bảng "Toàn bộ tín hiệu BMS": giá trị mới nhất, min, max, số lần đổi; bấm dòng in đậm để vẽ đồ thị. Kiểm bằng phát lại phiên OP1: 150 tín hiệu, 45 tín hiệu có đổi.
- Chưa chạy trên pack thật với bản này.

## 08/12/2026 — vì sao BMS không đo cách điện trong lần chạy RB

- Thử `--ins-req 217:1:40:15` (bit bật 15 s rồi tắt) trên A9-1: Pass, dừng an toàn, cách điện vẫn 3999 kΩ. Lịch sử `20261208-083031-589`. Giả thuyết "bit = yêu cầu đo" bị loại.
- DBC: `BMS_VCU_Insulation_Mon_Sts` 1 = OFF, 0 = ON ("Feedback for the Insulation Monitoring signal"). Ở cả ba lần chạy RB, bit này về OFF khoảng 1,4 s sau khi BMS thức và giữ OFF -> BMS **không đo**, 3999 kΩ không phải số đo.
- Log từng bước của Haosen (MongoDB, phiên OP1 13/08, chỉ đọc) + khung 0x305 cùng phiên: BMS+ đóng 0,02 s, KL15 1,52 s, chờ 10 s, **chưa phát rest-bus**; BMS tự đo (ON), số thật lúc ~13 s và ~24 s; Haosen đọc cách điện lúc 21,55 s (15916 kΩ); **sau đó** mới phát rest-bus kèm "Control_0x217_On" 15 s; BMS báo Mon_Sts = OFF 5,4 s sau khi rest-bus bắt đầu và giữ OFF suốt phiên.
- Kết luận (đo được): Haosen đọc cách điện TRƯỚC khi phát rest-bus. RB phát rest-bus (có bit 0x40 của 0x217) ngay từ đầu nên BMS tắt đo trước khi kịp đo. SUY LUẬN chưa kiểm: chính bit 0x40 của 0x217 là lệnh tắt đo (có thể là khung khác trong rest-bus).
- Đã thêm dạng `--ins-req ID:BYTE:MASK:TRỄ:GIÂY` (xoá bit trong TRỄ giây đầu rồi mới bật) để kiểm suy luận trên; có selftest. **Chưa chạy trên pack** — chờ duyệt.

- Thử `--ins-req 217:1:40:40:15` (bit 0x217 TẮT 40 s đầu): Pass, dừng an toàn, lịch sử `20261208-083543-397`. BMS vẫn báo tắt đo ~0,2 s sau khi KL15 đóng và rest-bus bắt đầu (hai việc này RB làm cùng lúc) -> **bit 0x40 của 0x217 không phải lệnh tắt đo**. Còn lại: một khung khác trong rest-bus, hoặc việc có rest-bus nói chung.
- Đã thêm `--restbus-after-ins` (+ `--restbus-settle S`, mặc định 15): không phát rest-bus cho tới khi cách điện đạt, rồi phát và chờ S giây mới đi tiếp — đúng thứ tự Haosen. Mặc định TẮT; có selftest. **Chưa chạy trên pack** — chờ duyệt.

- **Đã có số đo cách điện thật.** Chạy `--restbus-after-ins --ins-req 217:1:40:15` trên A9-1 (nấc 2, giữ HV 30 s): Pass, dừng an toàn, 32 DO = 0, lịch sử `20261208-084003-187`. Không có rest-bus thì BMS giữ đo (Mon_Sts = ON) và cập nhật ~3,5 s một lần: 5466 -> 6517 -> … -> 7042 kΩ sau ~30 s; bước cách điện xét trên 7042 kΩ. BMS báo tắt đo 0,1 s sau khi rest-bus bắt đầu; sau 15 s rest-bus, HV đóng bình thường (OCV 360,8 V).
- Việc cần quyết: có lấy `--restbus-after-ins` làm trình tự mặc định hay không (hiện vẫn mặc định TẮT).

- **Quyết định 08/12/2026 (anh Hoài):** rest-bus phát SAU bước cách điện là trình tự mặc định của `--rig-charge`. `--restbus-at-wake` trả về trình tự cũ (chỉ để đối chiếu). `--restbus-after-ins` còn được chấp nhận nhưng không cần nữa. Chưa thử ở nấc sạc/xả.

- Quy trình thử 5 A (sạc → xả 60 s → nghỉ 30 s) với trình tự mặc định mới trên A9-1: Pass, tủ báo Complete, Stop 0x0302 rồi cắt có trình tự, 32 DO = 0; lịch sử `20261208-090929-588`. Cách điện đo thật 7062 kΩ trước khi phát rest-bus; Start ở t = 53,5 s; xả 0,085 Ah / 31 Wh; bước sạc bị bỏ qua ngay vì SOC BMS 28,5 % đã ≥ ngưỡng của quy trình thử (như hôm 07/12). DCIR ở bước 0 → −5 A: pack 320 mΩ, cell 2,40…3,00 mΩ (dòng nhỏ, độ tin cậy thấp).

## 08/12/2026 — nội trở 30 A, nút Dừng, DBC offline, sạc bù

- **Nội trở ở 30 A** (quy trình `dcir-30a`: xả 30 A → nghỉ → sạc 30 A → nghỉ, mỗi bước 30 s; lịch sử `20261208-091726-318`, Pass). R = ΔV/ΔI sau 10 s: lúc đặt dòng 300–306 mΩ (pack), cell 2,40…2,79 mΩ; lúc nhả dòng 233–237 mΩ, cell 1,83…2,10 mΩ. Sạc 0,250 Ah / xả 0,252 Ah.
- **Nút "Dừng lần chạy" trên console** thử trên pack thật khi đang xả 5 A (lịch sử `20261208-092038-976`): RB gửi Stop 0x0302, dòng BMS về dưới 1 A sau 79 ms, giữ HV 532 ms rồi hạ yêu cầu HV, cắt có trình tự, 32 DO = 0; kết quả ghi "Stopped — người vận hành dừng".
- **Quyết định 08/12/2026 (anh Hoài):** cảnh báo DC bit 58 (DBC offline) của tủ không làm RB dừng theo mặc định (RB tự đọc BMS qua CANET); `--stop-on-dbc-offline` để dừng như trước. `--allow-dbc-offline` không còn cần. Mọi cảnh báo khác của tủ vẫn dừng.
- **Cân đối Ah của pack master** (từ log 07–08/12; các lần trước khi có telemetry tính theo dòng × thời gian trong log): sạc ≈ 3,84 Ah, xả ≈ 6,60 Ah -> thiếu ≈ 2,76 Ah so với lúc bắt đầu thử (sai số ước ±0,1 Ah). SOC BMS lúc bắt đầu thử 23,5 %, hiện báo 28,4 % (SOC BMS gần như không giảm khi xả).

## 08/12/2026 — Start có pack từ giao diện, job WMS, tên cảnh báo

- **Sạc bù pack master**: 5 A, dừng đúng khi đếm đủ 2,760 Ah (`--max-ah`, lần đầu chạy thật); dòng BMS về dưới 1 A sau 78 ms; Lịch sử `20261208-092402-308`.
- **Nút Start của giao diện với quy trình có sạc/xả** (model VF3 CKD, quy trình `vf3-ckd`, A9-1, pack master): chạy thật một lần, Lịch sử `20261208-095943-092` = **Đạt**. Cách điện 7049 kΩ; bước xả được bỏ qua vì SOC đầu 29,5 % đã dưới ngưỡng; sạc 52 A trong 262 s, PC gửi 0x0305 khi SOC đạt 31,0 %; nghỉ 300 s; tủ báo Complete. Đếm 3,780 Ah sạc (1450 Wh). DCIR lúc lên 52 A: pack 226,9 mΩ, cell 1,86–2,08 mΩ. Log: `pack-test-log/console-20261208-095943-ch1.txt`.
- Cấu hình để nút này chạy: `settings.json` của trạm, khoá `PackRun` (model → tham số riêng), `PackRunChannels`, `PackRunMaxSecs`. Hiện chỉ khai VF3 CKD, kênh 1.
- **Job RB-WMS có sạc/xả** nay đi cùng đường với nút Start (`PackLaunch`): console tạo sẵn lần chạy trong Lịch sử, tiến trình con ghi tiếp vào đúng mã đó (`--his-id`), WMS theo dõi qua mã này; tiến trình con thoát mà chưa ghi kết quả thì lần chạy thành Không đạt kèm mã thoát. Lệnh dừng của WMS khi đang chạy có pack = yêu cầu dừng có trình tự. Mới qua selftest, **chưa thử với job WMS thật**.
- **Tên cảnh báo DC của tủ**: bảng chữ gốc không đưa vào mã RB; phần mềm nạp `cabinet-alarm-names.json` trong thư mục dữ liệu trạm (56 tên, bit = số mục − 2, quy tắc này đã kiểm bằng đo thật ở bit 58). Chín tên đã kiểm chéo trong mã được giữ nguyên.
- **Lịch sử cảnh báo của tủ (0x3101)**: cột mã B có dạng 0x2NNNN ở cả 39 bản ghi nguồn module đang có (NNNN = 0, 1, 2, 4, 7, 0x11). Giao diện hiện tên theo giả thiết NNNN = số bit cảnh báo DC, kèm dấu "≈". Đây là **suy ra từ cấu trúc mã, chưa kiểm bằng một sự kiện biết trước**. Mã 0x10004 (nguồn hệ thống) chưa có tên.
- **Rà dữ liệu trên máy cho VF6 và M-Green**: VF6 có dòng sạc, SOC đích, ngưỡng cách điện, dung lượng; thiếu cửa sổ OCV/áp, cửa sổ SOC cuối, chênh áp cell, nhiệt, DCIR và không có DBC. M-Green có giới hạn trong hồ sơ rnbc (ghi "quy trình như VF3 CKD") nhưng không có DBC trên máy, không có danh sách bước, không có dòng sạc. Không đủ để duyệt hai model này.

## 08/12/2026 — chuẩn bị nghiệm thu 13:30, lỗi số bước cũ, job cổng WMS

- **Xả trả** 3,78 Ah ở 20 A để đưa pack master về SOC 29,5 %: dừng đúng theo đếm Ah, Lịch sử `20261208-103300-303`.
- **Job qua cổng WMS của console** (job gửi thẳng vào cổng, không phải từ chính RB-WMS), model VF3 CKD: STARTED → COMPLETED / PASS, sạc 3,769 Ah, Lịch sử `20261208-104610-269`. **Chưa thử từ chính RB-WMS.**
- **Quy trình nghiệm thu** `vf3-ckd-nghiem-thu` + model `VF3 CKD NGHIEM THU` (anh Hoài duyệt 08/12; nằm ở thư mục dữ liệu trạm, ngoài Git): xả 52 A xuống SOC 29,5 %, sạc 52 A lên 31 %, nghỉ 300 s; tiêu chí như VF3 CKD. Bắt đầu và kết thúc đều ở 31 % nên chạy lặp lại được.
- **Lỗi thật tìm ra khi chạy thử** (`20261208-105709-460`, Không đạt, chưa có dòng): ngay sau Start, realtime của tủ còn báo trạng thái "Complete 2/2" của lần chạy trước; bộ giám sát bước xét điều kiện cắt của bước 2 và gửi 0x0305 sang bước nghỉ, rồi dừng bảo vệ. **Sửa**: chỉ xét số bước khi kênh đang Charge/Discharge/Shelve (`RigFlowSupervisor.StepUsable`), có selftest. Commit 96386c7.
- **Chạy lại sau khi sửa**: `20261208-110128-796` = **Đạt**. Xả 3,667 Ah (4:10), sạc 3,657 Ah (4:12), nghỉ 300 s; cách điện 7064 kΩ; DCIR pack 207,7 / 193,3 / 172,7 mΩ ở ba lần đổi dòng. Pack kết thúc ở SOC 31,0 %, 32 °C.
- **Báo cáo lần chạy**: `tools/bao_cao_lan_chay.py` đọc dữ liệu Lịch sử + quy trình + hồ sơ model lúc chạy (không có giới hạn nào ghi cứng trong mã) → HTML, in PDF bằng Edge headless; chèn được ảnh giao diện (`--img`). Báo cáo lần chạy 11:01 (7 trang, 4 ảnh) đã gửi anh Thành.
- **Giao diện**: nhãn nút Start; khi lần chạy có pack đang giữ kết nối tủ, trang hiện đúng lý do thay cho chữ đỏ "MẤT KẾT NỐI". Hai thay đổi này **chưa qua lần chạy có pack nào**.
- Kịch bản buổi 13:30: `KICH-BAN-NGHIEM-THU-20261208.md`.

## 08/12/2026 trưa — thử lại toàn bộ giao diện, sửa hiển thị

- Rà 10 trang (tiếng Việt, tiếng Anh, màn 375 px), phân quyền bằng tài khoản Chỉ xem tạm (mọi lệnh ghi trả 403), các đường chặn Start, mô phỏng, self-test giả lập: đạt.
- Chạy có pack từ nút Start, A9-1: `20261208-113452…` bấm **Dừng lần chạy** lúc đang xả 52 A → dòng về dưới 1 A sau 109 ms; `20261208-113629-110` trọn quy trình nghiệm thu = **Đạt** (xả 3,670 Ah, sạc 3,659 Ah). Dòng "lần chạy có pack đang giữ kết nối tủ" hiện đúng trong lúc chạy.
- Sửa hiển thị (đã kiểm trên giao diện): tên ô "Lần chạy có pack"; bỏ lặp "Stopped — Stopped"; câu xác nhận Start nói rõ hai loại quy trình; thẻ kênh rảnh hiện "—" thay cho "0.0 °C" và "1 / 0"; mở thẳng `#his:<mã>` chuyển đúng trang; kết quả `*IDN?` bỏ byte không in được.
- **Khoá nút lệnh trực tiếp trên thẻ kênh khi lần chạy có pack đang giữ tủ** (chỉ ở giao diện, máy chủ chưa chặn): đã viết, **chưa thấy chạy trong một lần chạy thật**.
- Còn nguyên: vài giây đầu sau Start vẫn hiện "MẤT KẾT NỐI"; cột Quy trình của Lịch sử ghi `rig-charge`; lần chạy 07/12 11:34 kẹt "Đang chạy" (không sửa dữ liệu đã ghi); Victor B có lần trả chuỗi rác cho `*IDN?` (11:30), lần sau trả đúng.

## 08/12/2026 chiều — RB-WMS thật gọi được tủ; khai báo kết nối WMS trên giao diện

- Máy WMS 192.168.137.189 → trạm 192.168.137.200:8090 (card Ethernet 8): thông. Luật tường lửa Windows mới chỉ cho .189 vào .200:8090.
- **Job từ chính RB-WMS, model VF3 CKD, bin-19 → A9-1**: STARTED → Đạt, Lịch sử `20261208-131033-081` (sạc 52 A khoảng 6 s tới SOC 31 %, nghỉ 300 s). Đây là lần đầu có bằng chứng cho luồng RB-WMS → tủ thật với quy trình có sạc.
- Job thử THU-NGHI (chỉ bước nghỉ) lúc 13:06: Start xuống tủ được nhưng kênh vào Bảo vệ ngay, console tự Stop sau 10 s → Không đạt (`20261208-130650-123`). **Chưa rõ nguyên nhân.**
- Trạm mới khai `bin-19` → kênh 1; bin khác bị từ chối REJECTED_BIN_UNKNOWN. Kênh 2–4 chưa có bin, chưa cắm pack, `PackRunChannels` = 1.
- **Giao diện: Cài đặt → Kết nối WMS** (quyền Quản trị): bật/tắt, địa chỉ máy trạm (chọn trong các card mạng đang có), cổng, khoá X-API-Key (không hiện lại giá trị), bin của từng kênh; hiện trạng thái cổng, số lượt gọi, lượt gọi gần nhất, job gần đây. Lưu là mở lại cổng ngay, không cần khởi động lại console; từ chối khi đang có lần chạy. Cấu hình lưu trong `settings.json` (khoá `Wms`) và được ưu tiên hơn tham số dòng lệnh. Trang không đổi tường lửa Windows. **Mới kiểm trên console mô phỏng (lưu, kiểm lỗi nhập); phần mở cổng thật chưa kiểm.**
- **Giao diện: Tổng quan → Kết nối và thiết bị** (bảng, tự làm mới 5 s): tủ sạc (trực tiếp: đang nối / lần chạy đang giữ / mất kết nối), 4 kênh, 4 module DC (theo lần đọc tủ gần nhất, có giờ đọc), BMS khi đang chạy, CANET A/B, Victor A/B, E-STOP, DWST5 (theo lần kiểm gần nhất, có giờ kiểm), RB-WMS (cổng đang nghe, số lượt gọi, lượt gọi gần nhất, bin). Thêm tuỳ chọn **tự kiểm mỗi 30 s khi tủ rảnh** (mặc định TẮT; chỉ thử TCP/cổng COM, không gửi `*IDN?`, không mở thêm kết nối tới tủ; ngưng khi có lần chạy; chuỗi có pack chờ lượt kiểm dở xong mới khởi động). Bảng đã chạy trên console thật 13:32; **vòng tự kiểm chưa bật thử**. Console đang chạy thật đã là bản có thẻ Kết nối WMS (cổng nghe đúng theo tham số khởi động; nút Lưu và áp dụng chưa thử trên tủ thật).

## 09/12/2026 — chạy song song hai kênh A9-1 + A9-2 trong một tiến trình

- **Kết quả trên tủ thật** (console, một tiến trình, có người trực E-STOP): A9-1 (model VF3 CKD NGHIEM THU) và A9-2 (model M-Green) chạy song song trọn quy trình xả 52 A → sạc 52 A → nghỉ 300 s, cả hai **Đạt**. Lịch sử `20261209-183221-866` (A9-1) và `20261209-183221-879` (A9-2). Dòng BMS đo 51,9–52,2 A so với tủ 52,0 A; số đo của tủ không mất lần nào trong 14 phút.
- Các bước thử trước đó cùng buổi, đều ổn: hai kênh đóng HV nghỉ 20 s dòng 0; A9-1 sạc 5 A rồi bật A9-2 sạc 5 A, dừng lần lượt; A9-2 xả 10 A rồi bật A9-1 xả 50 A, dừng lần lượt. Bật/dừng kênh này khi kênh kia đang có dòng không ảnh hưởng nhau.
- **Lỗi đã sửa** (commit `fd24b70`, `664b76f`, `efdd8dc`, `2bb084f`):
  - CANET 10.227.234.5: PC đóng kết nối TCP cổng 4001 thì CANET tự đóng luôn cổng 4003 (thực đo, < 0,2 s). Kênh xong trước làm kênh còn chạy mất CAN. Nay kết nối CANET giữ chung trong `RigShared.BusFor`, chỉ đóng khi kênh cuối xong. **Không nối/đóng CANET bằng công cụ khác khi đang có lần chạy thật.** Chưa thử chiều ngược (4003 → 4001) và CANET .6.
  - Victor dùng chung hai kênh: khoá từng lượt hỏi/đáp, bỏ byte trả lời muộn trước khi hỏi.
  - Số đo realtime của tủ khi chạy trong console: bộ giải mã đọc lại bộ đệm cũ nên số đo cũ trông như mới; nay lấy-rồi-xoá (`Dashboard.TakeCap`), mất số đo thì phát hiện được.
  - E-STOP nhấn giữa lúc kiểm khoá và lúc phát khung, hoặc lỗi phần mềm giữa chừng: trước đây rơ-le mở mà chưa gửi Stop; nay luôn gửi Stop (0x0302) trước.
  - Cổng 10004 của tủ chỉ trả lời một bên hỏi tại một thời điểm: nay các kênh hỏi lần lượt, thử lại 3 lần.
- **Tủ từ chối Start khi kênh đang Protect** (ret 786437 = mã 5, phụ 12): lệnh Xoá lỗi (0x0310) trả về 0 nhưng kênh không rời Protect; phải gửi Stop (0x0302) để kênh về "Stop" rồi mới Start được.
- **Bộ mô phỏng 2 kênh**: `rb-cabinet-host.exe --sim-charge2 --scenario ok|canloss|rtloss|estop|all [--sim-flow <flow.json>] --profile2 … --dbc2 … --limits2 …` (bản build rig). Tủ, BMS, CANET, Victor, card DO, E-STOP đều giả trên 127.0.0.1, không chạm phần cứng. Kiểm: hai luồng kết thúc, mọi rơ-le mở, mỗi kênh một lệnh Start, không có 0x0306/0x0106, Stop đi trước khi mở KL15/BMS+.
- Console: `POST /api/live/op` nhận thêm `WithPack` — quy trình toàn bước nghỉ vẫn chạy chuỗi có pack (đóng HV, dòng 0).
- `PackRunChannels` trên trạm hiện là `1,2`.
- **Còn mở**: A9-3 và A9-4 chưa chạy với phần mềm RB (CANET .6 và Victor thứ hai mới chỉ ping được); tiêu chí Đạt/Không đạt của M-Green đang sao từ VF3 CKD nghiệm thu, chưa phải tiêu chí VinFast cấp; BMS M-Green không báo trạng thái ngủ trong hạn chờ khi dừng (phần mềm cắt BMS+ theo hạn); một lần xả 52 A riêng A9-2 buổi chiều bị dừng bảo vệ do tủ ngừng gửi số đo khoảng 10 s, không lặp lại, chưa rõ nguyên nhân; trên trạm còn 6 model thử tạm (tên có "THU") dùng cho các bước thử ở trên, kết quả Đạt/Không đạt của chúng không có ý nghĩa nghiệm thu.

## Đợt 1 yêu cầu VinFast (16/12/2026) — mới thử trên mô phỏng, CHƯA cài vào trạm

- `SpecCheck.cs`, `ConsoleSpec.cs`: bảng kiểm trước / trong / sau khi sạc (mục có sẵn + mục tự thêm từ DBC), chấm ngay lúc chạy, ghi `his/<id>/checks.json`; mục NG hoặc không có số đo làm kết quả chung FAIL khi model bật "xét bảng kiểm".
- Quy trình: `Tên nhỏ..lớn Fail` (`TestStep.Ranges`); DBC riêng từng model; xuất log tổng hợp theo ngày và kết quả; báo cáo lấy bảng từ `checks.json`.
- `--spec-replay <thư mục lần chạy> --profile … --dbc … --spec …`: chấm thử lại một lần chạy đã lưu, chỉ đọc.
- `--sim-charge2` thêm tình huống `range`. Mô phỏng phát hiện và đã sửa: hai kênh bắt đầu cùng mili giây bị trùng mã lần chạy.
- **Còn mở**: BMS M-Green / VF3 LC phát HVIL HS/LS = 0 V kèm cờ `_Inv` = 1 nên mục HVIL luôn NG; chờ VinFast xác nhận. Bảng kiểm chưa thử trên tủ thật.

## Cấu hình linh hoạt, đợt 1 (17/12/2026) — đã cài vào trạm 17/12, xem mục cuối

- `StepRules.cs`: danh sách tín hiệu chung (BMS theo DBC, tủ, tính toán), điều kiện của bước `TestStep.Rules` (so sánh, ghép VÀ, thời gian giữ, 6 hành động), phát hiện tín hiệu ngừng phát. PC xét, không gửi xuống tủ; gói lệnh gửi tủ (`SxWrite.cs`) không đổi.
- `ConsoleFlow.cs`: `GET /api/flow/signals`, kiểm quy trình trước khi lưu và chạy thử. Trang Quy trình dùng bảng điều kiện thay ô gõ chữ.
- Khoá an toàn: không cho xoá `ocvBefore`; hồ sơ có `insulationMinKohm` ≤ 0 thì không chạy; bước thiếu thời gian tối đa hoặc cắt theo `Dcir` thì không chạy.
- Điều kiện cắt cũ theo công suất trước đây không được xét khi chạy thật; nay PC xét. Các loại áp / dòng / nhiệt / cell đã giao cho tủ thì PC xét dự phòng sau 4 s.
- Thay đổi với quy trình cũ: bước cắt theo SOC mà SOC ngừng phát quá khoảng 7 s thì dừng. Soát 62 lần chạy thật có ghi CAN: chỉ một lần (10/12, vốn Fail) bị ảnh hưởng.
- `--sim-charge2` thêm tình huống `rule`, `rulelost`; mô phỏng không còn bị chặn khi phần mềm gốc đang chạy (mọi thiết bị đều giả), chạy thật vẫn chặn.
- **Còn mở**: chế độ khác CC và nghỉ chưa thử trên tủ thật; chờ Hiếu R&B xác nhận giải pháp trước khi làm đợt 2–4.

## 17/12/2026 — bộ thử tải và chạy điều kiện theo tín hiệu trên tủ thật

- **Bộ thử tải** `rb-cabinet-host.exe --stress [N] [--seed S]` (mặc định 10.000 ca, khoảng 5 giây, không cần tủ): 5 nhóm — điều kiện theo tín hiệu so với cách tính độc lập, chu trình sạc/xả/nghỉ ảo có chèn lỗi, kiểm quy trình trước khi lưu, ngoài khoảng, gói 0x0202 không đổi. Đã chạy 10 bộ × 10.000 ca, đạt hết. Chỉ thử phần xét điều kiện và chuyển bước trên PC, không thay cho thử trên tủ.
- **Tủ thật, A9-1, pack M-Green** (chạy bằng dòng lệnh, có người ở E-STOP), 3 vòng đều đúng:
  1. Đóng HV, hai bước nghỉ, 0 A: điều kiện SOC giữ 5 s → 0x0305 → tủ sang bước 2.
  2. Xả 5 A → nghỉ → sạc 5 A: hai điều kiện "Và" (dòng BMS và dòng tủ) chuyển bước; dung lượng 0,03 Ah dừng. Dòng BMS về 0 sau 79 ms từ lúc gửi Stop.
  3. Quy trình nghiệm thu 52 A (xả → sạc → nghỉ 300 s): Pass, không cảnh báo.
- Mục HVIL HS/LS của bảng kiểm báo ngoài giới hạn trên M-Green (chờ VinFast xác nhận) nên tạm tắt trong hồ sơ của trạm; phần dừng khi HVIL hở lúc đang chạy giữ nguyên.
- Đổi bảng kiểm làm mất duyệt của mọi model dùng chung hồ sơ: phải duyệt lại trước khi chạy.
- **Chưa thử trên tủ thật:** Start có pack từ giao diện của bản này, hai kênh cùng lúc với bản này, nhấn E-STOP khi đang có dòng.
