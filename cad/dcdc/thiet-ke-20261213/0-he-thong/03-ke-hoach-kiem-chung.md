# 03 — Kế hoạch kiểm chứng tầng DC→DC

Bản 13/12/2026, phiên `dcdc-he-thong`. Đây là **kế hoạch**; chưa phép kiểm nào được chạy. Mã yêu cầu theo `00-yeu-cau-dcdc.md` (C = đã chốt, D = hệ quả, O = chưa chốt, đang dùng giả định tạm), mã lỗi F theo `02-fmea-va-an-toan.md`.

## 1. Bốn mức kiểm

| Mức | Là gì | Làm ở đâu | Điều kiện |
|---|---|---|---|
| M — mô phỏng | Mô hình mạch (ngspice / Python) | Trên máy, ngay bây giờ | Không |
| T — test trên máy tính | Mã firmware biên dịch cho máy tính, chạy với mô hình mạch và bộ phát CAN giả | Trên máy, ngay bây giờ | Không |
| B — test bàn | Bo thật, áp thấp rồi tăng dần, tải điện trở hoặc nguồn giả pack | Phòng thử | Có bo; kỹ sư duyệt quy trình; anh Hoài cho phép |
| P — test với pack | Pack thật, trong tủ | Tại trạm | Qua hết mức B; có giám sát cách điện; anh Hoài cho phép |

Không có mức nào được gửi lệnh tới tủ đang dùng hay nạp firmware vào thiết bị thật khi chưa có lệnh của anh Hoài.

## 2. Ma trận yêu cầu ↔ cách kiểm

| Yêu cầu | Nội dung | M | T | B | P | Tiêu chí đạt | Ai làm |
|---|---|---|---|---|---|---|---|
| C-01, C-02, D-01 | Chạy với bus 840–920 V; không cắt trong 790–950 V | ✔ quét áp bus | ✔ | ✔ | | Ổn định, đủ công suất trong 840–920 V; không lỗi trong 790–950 V | PC, FW |
| D-02, F-07 | Khoá xung cứng khi bus quá áp | ✔ mô hình chung với tụ AC→DC, ngắt AC→DC lúc xả 50 / 200 kW | | ✔ bơm áp vào mạch so sánh, đo trễ | | Bus không vượt 1000 V; trễ ≤ 100 µs | PC |
| D-03, D-04, F-06, F-09 | Bus sụt dưới áp pack | ✔ | ✔ kịch bản mất `Ready`, bus rơi | ✔ | | Khoá xung và mở KP trước khi dòng ngược vượt định mức | FW, PC |
| C-06, O-03 | Dải áp pack 50–800 V | ✔ điểm 50 / 200 / 400 / 600 / 780 / 800 V, bus 840 V | ✔ | ✔ | ✔ | Điều khiển ổn định; ở 800 V với bus 840 V vẫn giữ được dòng | PC, FW |
| O-01, O-02 | 50 kW, ±150 A liên tục, hai chiều | ✔ tổn hao, dòng cuộn cảm | | ✔ chạy nhiệt 2 giờ | ✔ | Nhiệt độ dưới giới hạn linh kiện ở 45 °C | PC, CK |
| C-07, D-07 | Dốc công suất ≤ 10 MW/s | ✔ | ✔ đo dốc `PBus` ở mọi chế độ, kể cả đổi chế độ và dừng thường | ✔ | | Không đoạn nào vượt giới hạn (cửa sổ đo 1 ms) | FW |
| C-08, D-08, D-09, F-14 | Hạ dốc 1 MW/s khi `FfLost` | | ✔ phát Diag giả: 1 trong 4 mô-đun báo `FfLost`; mất Diag | ✔ | | Dốc mới có hiệu lực ≤ 20 ms sau bản tin; lấy giá trị nhỏ nhất; mất Diag 300 ms → 1 MW/s | FW |
| C-07 + AC→DC | Bus giữ trong 840–920 V khi DC→DC đổi tải | ✔ mô hình chung với firmware AC→DC (`run_parallel.py` của phiên AC→DC) | | | ✔ | Như bảng mô phỏng của AC→DC | FW cùng phiên `acdc-firmware` |
| O-04 | CC / CV / CP, chuyển chế độ không giật | ✔ | ✔ | ✔ | ✔ | Vọt lố ≤ 2 % thang đo khi chuyển; giới hạn luôn có hiệu lực | FW |
| O-05 | Độ chính xác | ✔ bảng sai số | | ✔ so với đồng hồ chuẩn sau hiệu chuẩn, ở 3 nhiệt độ | | Áp ±0,1 %, dòng ±0,2 % thang đo | PC, FW |
| O-06 | Gợn dòng / áp | ✔ | | ✔ đo bằng đầu dò dòng | ✔ | Dòng ≤ 1 % thang đo hiệu dụng; áp ≤ 0,5 % | PC |
| O-08 | Đáp ứng bước dòng | ✔ | ✔ | ✔ | | 10 → 90 % trong ≤ 10 ms mà không vượt dốc | FW |
| O-07, F-25 | Ghép song song | ✔ 2 kênh | ✔ | ✔ | ✔ | Lệch dòng ≤ 5 % định mức; CV ổn định | FW, TR |
| D-05, F-05 | Ngược cực | | ✔ | ✔ nguồn giả đấu ngược | | KP không đóng, cả khi firmware bị ép lệnh (kiểm lớp cứng) | PC, FW |
| D-06, O-10 | Hai kiểu tiền nạp | ✔ dòng xung khi đóng | ✔ | ✔ | ✔ | Chênh áp ≤ 5 V lúc đóng; kiểu 1 hết giờ đúng | FW, PC |
| D-11, O-09, F-02…F-04, F-18 | Ngắn mạch, van chập | ✔ dòng sự cố, phối hợp cầu chì | ✔ trình tự | ✔ chỉ thử mạch so sánh và DESAT ở áp thấp | | Cầu chì cắt trước khi vượt I²t của van / dây; contactor không phải cắt quá khả năng | PC |
| D-13 | Xả tụ | ✔ | | ✔ đo thời gian | | < 60 V trong ≤ 5 s, kể cả mất 24 V | PC |
| D-14, F-15 | Hai lớp bảo vệ quá áp / quá dòng | | ✔ | ✔ | | Mỗi lớp tự cắt khi lớp kia bị vô hiệu | PC, FW |
| C-10, D-15, F-16 | Dừng khẩn | ✔ bước tải tức thì lên AC→DC | ✔ | ✔ | ✔ | Xung khoá và cuộn hút mất điện không qua firmware; AC→DC không cắt quá áp (hoặc ghi rõ là có cắt) | PC, FW, TR, phiên AC→DC |
| F-10…F-12 | Contactor dính / không đóng | | ✔ giả tiếp điểm phụ sai | ✔ | | Lỗi chốt, không chạy lại | FW |
| F-13 | Mất CAN trạm | | ✔ | ✔ | | Dừng trong 200 ms + thời gian hạ dốc | FW |
| D-12, O-14, F-17 | Chạm đất lần thứ nhất | | | ✔ điện trở giả chạm vỏ | ✔ | Cả 4 kênh dừng | TR — **chưa có thiết bị** |
| O-12, D-16, F-20 | Làm mát | ✔ tính nhiệt | | ✔ | | Như O-01 | CK, PC |
| O-13 | Hiệu suất | ✔ | | ✔ đo bằng máy phân tích công suất | | ≥ 98 % ở 50 kW | PC |
| O-16, mục 2 của `01` | Giao thức CAN | | ✔ bộ test bản tin, đối chiếu DBC sinh tự động | ✔ | | Không trùng ID với AC→DC; tải đường truyền < 40 % | FW |
| C-11 | Clean-room, không lộ dữ liệu khách hàng | | ✔ quét từ khoá trong thư mục | | | Không có tên / giới hạn pack khách hàng, địa chỉ mạng, mật khẩu | Phiên hệ thống |

## 3. Danh sách soát xét độc lập

Phiên hệ thống dùng danh sách này khi ghi `04-soat-cheo.md`. Mỗi mục trả lời: có / không / chưa làm, kèm tên file.

### 3.1 Phần cứng (`1-phan-cung/`)

1. Dùng đúng bus 880 V, chỉ DC+ / DC−, không lấy điểm giữa (C-01)? Còn số 1100 V, 750–1000 V, ±150 A, hay "cách ly" nào sót lại không?
2. Điện áp định mức van, tụ, cầu chì, contactor so với 976 V (ngưỡng cứng của AC→DC) và 1000 V (D-01) — có bảng dự phòng không?
3. Tỉ số hạ áp lớn nhất ở pack 800 V với bus 840 V: làm được không, thời gian tắt tối thiểu bao nhiêu?
4. Mạch so sánh cứng: quá áp bus (D-02), quá áp pack, quá dòng hai chiều (D-14) — có ngưỡng, có thời gian trễ, có đường khoá xung không qua vi điều khiển?
5. Đo áp có dấu hai phía KP, đo được khi KP mở (D-05)? Khoá cứng chống đóng ngược cực?
6. Hai đường đo dòng độc lập (điều khiển và đo lường, O-05, F-19)? Có bảng sai số?
7. Cầu chì: vị trí, cỡ, cơ sở tính (dòng ngắn mạch cả cụm, D-11)? Số nào là tính, số nào là ước?
8. Contactor: mã, dòng mang, dòng cắt, nguồn số (datasheet nào, ai đọc)? ECK100B có đủ cho dòng O-02 không?
9. Tụ ra ≤ giới hạn O-10? Tụ vào bao nhiêu (điểm hở H1)?
10. Xả tụ khi mất 24 V (D-13)? Watchdog cứng (F-22)?
11. Tổn hao và hiệu suất: tính từ datasheet linh kiện cụ thể hay giả định?
12. Mô phỏng: kịch bản nào đã chạy, công cụ gì, file nào; kịch bản nào **chưa** chạy?
13. ERC / DRC: số lỗi, ngày chạy.
14. Clean-room: không có mã linh kiện, giá trị, bố trí chép từ thiết bị khảo sát.

### 3.2 Firmware (`5-firmware/`)

1. Quy ước dấu đúng `00` (dương = sạc pack)?
2. Bộ giới hạn dốc nằm ở đâu trong chuỗi lệnh; có áp cho mọi chế độ, đổi chế độ, dừng thường? Trường hợp nào bỏ qua dốc (chỉ được là dừng khẩn và bảo vệ)?
3. Đọc `SlewLimit` của mọi mô-đun AC→DC, lấy nhỏ nhất, ≤ 20 ms, xử lý mất tin (C-08, D-08)? Có test?
4. ID bản tin theo `01-giao-dien.md` mục 2, không trùng AC→DC? DBC sinh tự động từ một nguồn?
5. Máy trạng thái có đủ bước của mục 1.3, 1.4, 3.2 trong `01`? Điều kiện bus > pack + 20 V (D-03)?
6. Mỗi lỗi F-xx thuộc trách nhiệm FW có mã lỗi và có test?
7. Tham số và ngưỡng: số nào từ yêu cầu, số nào firmware tự chọn (ghi rõ)?
8. Số test, số đạt, ngày chạy; đã chạy trên chip chưa (dự kiến: chưa).
9. Giới hạn pack lấy từ `Lim`, không ghi cứng số của pack nào trong mã.
10. Có đoạn mã nào chép từ nguồn khác ngoài firmware AC→DC của chính Red-Blue không?

### 3.3 Cơ khí, dây, đấu nối (`4-co-khi/`)

1. Tiết diện cáp và thanh cái theo dòng O-02 (phía pack) và khoảng 60 A (phía bus); cơ sở chọn?
2. Khoảng cách cách điện tính theo 880 V so với đất (mạng nổi, một cực chạm đất thì cực kia lên đủ áp bus) — tra tiêu chuẩn hay theo trí nhớ?
3. Vị trí cầu chì, contactor hai cực, điện trở nạp mềm, điện trở xả có trong mô hình 3D?
4. Đầu nối pack: có chân báo trước (F-23)? Định mức áp / dòng, nguồn số?
5. Luồng gió: tổn hao đầu vào (≤ 1 kW mỗi kênh, O-13) có khớp số của phần cứng?
6. Khoá liên động cửa, nhãn thời gian xả, đèn báo cọc có điện (F-24, F-10)?
7. Nối đẳng thế vỏ, điểm nối đất; dây CAN và dây 24 V tách khỏi dây cao áp?
8. Kích thước và khối lượng: số nào đo từ mô hình, số nào ước?
9. Không có ảnh khảo sát, không có kích thước chép từ tủ của hãng khác.
10. Số khối, số chồng lấn trong mô hình 3D, ngày dựng.

## 4. Thứ tự đề xuất

1. Mức M và T cho tất cả các dòng có dấu ở hai cột đó — làm được ngay, không cần phép gì.
2. Mô phỏng chung với AC→DC cho ba việc còn hở: quá áp bus khi ngừng nhận (F-07), dừng khẩn là bước tải tức thì (H2), mất bus lúc sạc (F-06).
3. Mức B và P chỉ lập quy trình chi tiết khi đã có bo và anh Hoài cho phép.

## 5. Board giám sát cách điện RB (thêm 13/12/2026)

Yêu cầu: `06-giam-sat-cach-dien.md` mục 10.2 (B-01…B-11); thiết kế: `imd/`. Mức kiểm như mục 1 (M mô phỏng, T kiểm trên máy tính, B bàn thử điện áp thấp, P có điện áp cao — B và P cần anh Hoài cho phép).

| Mã | Kiểm cái gì | Mức | Tiêu chí đạt | Tình trạng |
|---|---|---|---|---|
| IMD-T1 | Độ chính xác theo điện trở cách điện, từng cực và đối xứng, 10 kΩ–5 MΩ, điện dung mạng 0,1 / 1 / 5 µF | M | Sai ≤ 15 % trong 50 kΩ–1 MΩ (B-02, B-03) | Đã chạy mô hình lý tưởng: ≤ 2 % (`imd/mo-phong/ket-qua.txt`) |
| IMD-T2 | Hai chuỗi điện trở ghép lệch nhau | M | Xác định độ khớp cần có | Đã chạy: cần cỡ 0,1 % |
| IMD-T3 | Bus không điện | M | Báo đúng tổng hai cực | Đã chạy mô hình lý tưởng: 0,4 % |
| IMD-T4 | BMS của pack đo song song, nhiều chu kỳ đóng cắt khác nhau | M | Không bao giờ báo tốt hơn thực tế quá 15 %; không tin thì báo "không tin cậy" | **Chưa đạt.** Bản 2 (`imd/02-thuat-toan-va-hong-hoc.md`): còn 1 / 310 trường hợp báo tốt hơn thật; vùng BMS đổi 1,3–5 s phần lớn "không tin cậy" |
| IMD-T5 | Điện áp đồng pha tần số thấp và xung 16 kHz của bộ biến đổi; bus đang nâng áp; tải nhảy | M | Như IMD-T1, không báo nhầm | Chưa làm |
| IMD-T6 | Thời gian từ lúc xuất hiện lỗi 100 kΩ tới lúc rơ-le lỗi nhả | M, B | ≤ 10 s (B-04) | Tính tay 8 s khi không có BMS; chưa mô phỏng trọn chuỗi |
| IMD-T7 | Tự kiểm: đóng điện trở chuẩn vào từng cực, board phải đọc đúng; hở mạch đo, mất nguồn đo, ADC kẹt | T, B | Mọi hỏng hóc đơn đều dẫn tới rơ-le lỗi nhả (B-09) | Chưa có thiết kế để kiểm |
| IMD-T8 | Hỏng một điện trở trong chuỗi ghép (chập, hở) | M, B | Dòng qua board khi chạm một cực vẫn ≤ 1 mA; board phát hiện được (B-06) | Chưa làm |
| IMD-T9 | Mất 24 V, đứt dây CAN, đứt dây tiếp điểm | B | Trạm thấy là lỗi (B-08) | Chưa làm |
| IMD-T10 | Bản tin CAN khớp `imd_kohm` và ngưỡng 500 / 100 kΩ của `controller/src/safety_supervisor.c` | T | Trạm cảnh báo và dừng đúng ngưỡng | Chưa làm |
| IMD-T11 | Đo trên mạng thật với điện trở chuẩn cao áp, có và không có pack | P | Như IMD-T1, IMD-T6 | Chưa làm — cần bo và phép của anh Hoài |
| IMD-T12 | Thử chịu điện áp và khoảng cách cách điện của bo | P | Theo tiêu chuẩn kỹ sư an toàn chọn | Chưa làm |
