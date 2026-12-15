# 02 — Thông số chốt và tính toán thiết kế (RB AC/DC 50 kW)

> Bản thiết kế trên máy. Mạch điện áp cao: **phải được kỹ sư điện tử công suất duyệt và thử phần cứng trước khi chế tạo.**

## 1. Thông số chốt

| Hạng mục | Giá trị | Lý do |
|---|---|---|
| Lưới | 3 pha 380/400 V ±10 %, 50 Hz ±5 Hz, 3P + PE (không dùng trung tính) | Lưới nhà máy VN; dải bảo vệ giống các mức cấu hình thấy trong firmware A9 |
| Chiều công suất | Hai chiều: nạp (chỉnh lưu) và trả lưới | Trạm test pack phải xả pack về lưới |
| Công suất mô-đun | 50 kW, ghép song song được | Anh Hoài chốt 12/12/2026 (không theo mức 40 kW của A9) |
| Điện áp bus DC | **1100 V, tách đôi ±550 V** (đổi từ 800 V của HW-01) | Xem mục 2 |
| Cấu trúc | 3 mức NPC kiểu I, mỗi pha 1 mô-đun 1200 V / 150–200 A | Xem mục 2 |
| Tần số đóng cắt | 16 kHz, điều khiển 2 lần mỗi chu kỳ (32 kHz), dead-time 1,5 µs | Cân bằng tổn hao IGBT và kích thước cuộn cảm |
| Mục tiêu chất lượng | PF ≥ 0,99; THD dòng ≤ 5 % ở tải định mức (hướng tới ≤ 3 %); hiệu suất ≥ 97 % | Thông lệ cho bộ AFE công nghiệp |
| Làm mát | Gió cưỡng bức, môi trường tới 45 °C | |
| Điều khiển | MCU STM32G474 (HRTIM 12 kênh), CAN-FD cách ly | Giữ như HW-01 |

## 2. Vì sao bus 1100 V thay cho 800 V

- (Giả định cũ, đã bị thay 13/12/2026: anh Hoài cho biết pack cao nhất dưới 800 V — xem 00-yeu-cau mục 1b và hồ sơ 15 bổ sung (6).) Pack cần test có điện áp tới khoảng 1000 V. Nếu tầng DC/DC phía sau là kiểu hạ áp (đơn giản, hiệu suất cao, hai chiều) thì bus phải **cao hơn** điện áp pack lớn nhất, cộng dự trữ điều khiển. 800 V không đủ; 1100 V cho dự trữ ~10 %.
- A9 cũng chạy bus ~1100 V, khớp với lập luận này.
- Với bus 1100 V, cầu 2 mức cần van 1700 V (đắt, tổn hao đóng cắt lớn). Cầu **3 mức NPC** để mỗi van chỉ chịu nửa bus (550 V) nên dùng được van 1200 V, gợn dòng cuộn cảm giảm một nửa, nhiễu thấp hơn. Kiểu T cần van ngoài ≥ 1700 V nên không chọn.
- Hệ quả phải chấp nhận: 12 van + 6 diode kẹp, phải cân bằng điểm giữa, khoảng cách cách điện lớn (xem tài liệu 04), linh kiện DC phải chịu 1100–1500 V.

Anh Hoài đã chốt giữ bus 1100 V (12/12/2026).

## 3. Tính toán chính

| Đại lượng | Công thức / giả thiết | Kết quả |
|---|---|---|
| Dòng lưới định mức | 50 kW / (√3 · 400 V · 0,975) | 74 A rms (đỉnh 105 A) |
| Dòng lưới khi lưới thấp 342 V | mô phỏng | 85 A rms (đỉnh 122 A) |
| Dòng DC | 50 kW / 1100 V | 45 A |
| Hệ số điều chế | √2·230 / 550 | ≈ 0,59 (dư nhiều để điều khiển khi lưới +10 %) |
| L1 (phía cầu) | Gợn xấu nhất = (Vdc/2)/(4·L·fsw) = 550/(4·300 µH·16 kHz) | 300 µH → gợn ≤ 29 A đỉnh-đỉnh; **Isat ≥ 200 A** (1,2 × đỉnh quá độ 165 A ở lưới yếu; bản trước ghi 170 A là quá sát) |
| L2 (phía lưới) | chọn L2 ≈ L1/6 | 50 µH — **đã bỏ khỏi schematic 13/12/2026**: điện cảm rò của biến áp cách ly (ước 320–480 µH) thay thế. Cộng hưởng khi đó ước 2,6–2,9 kHz. Đã mô phỏng không có cuộn này với uk 4 %, 6 % và 8 % (13/12): ổn định, THD 0,4–0,7 % ở 50 kW cả hai chiều, PF 0,9997, đỉnh dòng quá độ 161–173 A khi đảo chiều tức thời (ngưỡng cắt 190 A). Nếu biến áp thật có uk < 4 %: thêm cuộn kháng nối tiếp cạnh biến áp |
| Cf | công suất phản kháng 3·2π·50·Cf·230² ≤ 2 % | 20 µF → 1,0 kvar (2 %) |
| Cộng hưởng LCL | 1/(2π√(L1∥L2 · Cf)) | 5,4 kHz (4,1 kHz khi lưới có thêm 50 µH) — nằm giữa 10·50 Hz và fsw/2 Số này là của bộ lọc cũ có cuộn 50 µH; từ 13/12/2026 xem dòng L2 ở trên |
| Rd (dập cộng hưởng) | ≈ 1/(3·2π·fres·Cf) | 0,5 Ω, tổn hao ~12 W (mô phỏng). Trị số này tính với cộng hưởng 5,4 kHz của bộ lọc cũ; với biến áp (2,5–2,9 kHz) công thức cho khoảng 0,93–1,07 Ω — đã mô phỏng so sánh 13/12: cả 0,5 Ω và 1 Ω đều ổn định với uk 4/6/8 %, 1 Ω chỉ làm tổn hao gấp đôi (22 W) → giữ 0,5 Ω; bảng ở cuối 03-ket-qua-mo-phong.md |
| Tụ bus | mỗi nửa 6 chuỗi × (2 tụ 1000 µF/400 V nối tiếp) | 3000 µF mỗi nửa, 1500 µF toàn bus, năng lượng 907 J ở 1100 V |
| Điện áp trên mỗi tụ | 550 V / 2 | 275 V (69 % định mức 400 V) |
| Điện trở cân bằng | 150 kΩ / tụ | 0,5 W mỗi điện trở, tổng 12 W |
| Xả thụ động | 100 kΩ tương đương × 1500 µF | τ = 150 s → dưới 60 V sau ~6,7 phút ở bus 880 V |
| Xả chủ động | K6 + **750 Ω** (duyệt 13/12, hồ sơ 25; trước 1 kΩ) | Bus 880 V: dưới 60 V sau 3,0 s danh định, 4,0 s ở góc xấu nhất; điện trở chịu 581 J danh định, tới 0,9 kJ xấu nhất. K6 nay thường MỞ, đóng chủ động. (Bus 1100 V cũ: 4,4 s, 907 J theo ngspice) |
| Nạp AC | K2 + 3 × 22 Ω | bus 547 V sau 0,5 s; dòng đỉnh 13 A; 112 J mỗi điện trở (ngspice) |
| Nạp DC | K5 + 220 Ω | 95 % sau 1 s; 581 J ở bus 880 V (tính tay; 907 J ở 1100 V theo ngspice) |
| Ngưỡng quá dòng cứng | cửa sổ so sánh trên tín hiệu Hall | ±190 A (1,56 × dòng đỉnh lúc lưới thấp) |
| Ngưỡng quá áp cứng | so sánh từng nửa bus | **488 V mỗi nửa (976 V)** từ 13/12 (bus 880 V). Ngưỡng lấy từ IC điện áp chuẩn 2,5 V 0,1 % qua chia 1,10 k/10 k (2,252 V), không còn phụ thuộc nguồn 3,3 V analog; sai số ước tính của tôi khoảng ±0,5 % (971–981 V), chủ yếu do khuếch đại cách ly. Trước: 620 V |
| Cầu chì AC / DC | aR **160 A** 690 VAC (duyệt 13/12, hồ sơ 25; trước 125 A) / aR 80 A 1500 VDC | ≥ 1,25 × dòng làm việc lớn nhất |
| Tổn hao bán dẫn | mô phỏng, thông số IGBT **giả định** | ~1,06 kW ở 50 kW; ~1,27 kW lúc lưới thấp |
| Tản nhiệt | (85 °C − 45 °C) / 1,27 kW | cần ≤ 0,03 K/W → gió cưỡng bức, 3 quạt 120 mm |

## 4. Cách ly với lưới và chống tách đảo

**Cách ly.** Cầu NPC **không cách ly**: bus DC nối điện trực tiếp với lưới, điểm giữa NP dao động quanh thế đất theo điện áp đồng pha. Pack không được nối thẳng vào bus này. Hàng rào cách ly có thể nằm ở một trong hai chỗ. **Anh Hoài đã chốt phương án B (biến áp cách ly 50 Hz) ngày 12/12/2026**:

| Phương án | Ưu | Nhược |
|---|---|---|
| A. Tầng DC/DC phía sau là loại cách ly (biến áp cao tần) | Gọn, không có biến áp 50 Hz | DC/DC phức tạp hơn, hai chiều khó hơn |
| B. Biến áp cách ly 50 Hz 3 pha trước mô-đun AC/DC, DC/DC kiểu hạ áp không cách ly | DC/DC đơn giản; lập luận bus 1100 V của tài liệu này dựa trên phương án này | Biến áp 63 kVA nặng (ước 300–400 kg), tốn chỗ, tổn hao thêm khoảng 2 % |

Dù phương án nào, phía pack là mạng nổi (IT) và cần bộ giám sát cách điện. Chưa biết A9 cách ly ở đâu: ảnh bo AC/DC không cho thấy biến áp cách ly.

**Thông số biến áp cần mua (đề xuất, cần kỹ sư và nhà cung cấp xác nhận):**

| Hạng mục | Giá trị | Ghi chú |
|---|---|---|
| Loại | Biến áp cách ly 3 pha, kiểu khô, hai cuộn dây tách rời | Không dùng biến áp tự ngẫu |
| Công suất | **63 kVA cho mỗi mô-đun 50 kW** | Lúc lưới thấp mô-đun kéo 85 A ≈ 50,4 kVA. Nhiều mô-đun có thể dùng chung một biến áp lớn (ví dụ 250 kVA cho 4 mô-đun), hiệu suất cao hơn |
| Điện áp | 400 V / 400 V, 50 Hz | Có thể thêm nấc ±5 % |
| Tổ đấu dây | Sơ cấp tam giác; thứ cấp sao **không nối đất trung tính** (hoặc tam giác) | Thứ cấp phải nổi để phía pack là mạng IT |
| Màn chắn tĩnh điện | Có, giữa hai cuộn dây, nối đất | Chặn nhiễu đồng pha tần số cao của bộ biến đổi |
| Điện áp ngắn mạch | 4–6 % | Tương đương thêm khoảng 320–480 µH mỗi pha phía lưới |
| Cách điện thứ cấp | Chịu được điện áp đồng pha của bộ biến đổi; thử ≥ 3 kV | Nói rõ với nhà cung cấp là tải bộ biến đổi PWM bus 1100 V |
| Dùng hai chiều | Có (công suất chạy cả hai hướng) | |
| Tổn hao | khoảng 1–1,2 kW ở 50 kW (hiệu suất ~97,5–98 %) | Ước theo mức điển hình, phải lấy số của nhà cung cấp |
| Dòng xung kích khi đóng điện | 8–12 lần định mức | Chọn áp-tô-mát đầu nguồn đặc tính phù hợp |

**Hệ quả với thiết kế:**

- Điện cảm rò của biến áp (ước 320–480 µH) cộng vào phía lưới của bộ lọc. **Đã mô phỏng lại với uk 4 %, 6 % và 8 %** (`2-mo-phong/03`, mục 2b). Bộ điều khiển ban đầu bị dao động ~550 Hz ở chế độ nạp với uk 6 %; đã sửa trong thuật toán (lọc tín hiệu bù áp lưới, dùng áp lọc chậm để đổi công suất sang dòng) và sau đó ổn định với cả ba mức, THD ≤ 0,6 % ở 50 kW. Cuộn L2 50 µH có thể bỏ. Cần chạy lại khi có số thật của biến áp.
- Hiệu suất cả cụm (biến áp + AC/DC) ước còn 94,5–95 %.
- Biến áp nằm ngoài vỏ mô-đun 680 × 800 × 300 mm.
- Tầng DC/DC phía sau là loại hạ áp không cách ly; bus 1100 V giữ nguyên.

**Sơ đồ nối đất và vị trí biến áp (bổ sung 13/12/2026, sau khi anh Hoài xác nhận lại phương án B).** Thông số biến áp anh chưa chốt; mọi con số dưới đây là **giả định** để thiết kế tiếp.

| Phần | Kiểu nối đất | Ghi chú |
|---|---|---|
| Lưới nhà máy → sơ cấp biến áp | Theo lưới nhà máy (thường là trung tính nối đất) | Chống sét chính, áp-tô-mát, cầu chì đặt ở phía này |
| Thứ cấp biến áp → bo P2 → cầu NPC → bus 1100 V → DC/DC không cách ly → pack | **Một mạng nổi duy nhất (IT)**, không điểm nào nối đất | Trung tính thứ cấp và điểm giữa bus NP đều để hở. Không nối đất NP: nếu nối, cực âm pack sẽ nằm cố định ở −550 V so với vỏ và BMS của pack sẽ báo lỗi cách điện |
| Vỏ biến áp, màn chắn tĩnh điện, vỏ mô-đun, tản nhiệt | Nối đất bảo vệ (PE) | |
| Mạch điều khiển 24 V, CAN | Nối đất tại một điểm | Cách ly tăng cường với mạng nổi |

Hệ quả:

- Khi một cực chạm đất (sự cố thứ nhất) máy vẫn chạy được, nhưng cực kia lên tới **1100 V so với đất**. Mọi cách điện giữa mạng nổi và đất/mạch điều khiển phải tính theo 1100 V, không phải 550 V. Vì vậy khe 14 mm cao áp–hạ áp trên bo G, S, P2 **không đủ cho cách điện tăng cường** theo số tôi nhớ (cần ~25 mm); xem `7-lam-mat/09`, mục 6.
- Cần **một** bộ giám sát cách điện cho cả mạng nổi (loại dùng được cho mạng có bộ biến đổi, tới 1100 V DC), cắt hoặc cảnh báo khi điện trở cách điện thấp. BMS của pack cũng tự đo cách điện; hai bộ đo cùng lúc sẽ làm sai số của nhau, nên phải quy định bộ nào đo lúc nào. **Chưa thiết kế.**
- Tụ Y trên bo P2 nối mạng nổi với PE: tổng điện dung tới đất phải nhỏ để dòng chạm không nguy hiểm và bộ giám sát cách điện đo được. Chưa tính.
- Nguồn phụ 24 V nên lấy điện từ **phía sơ cấp** (lưới đã nối đất), không lấy từ mạng nổi.
- Bộ chống sét trên bo P2 nằm sau biến áp, chỉ còn vai trò bảo vệ tinh; bộ chống sét chính nên đặt ở sơ cấp.

Vị trí biến áp (giả định 63 kVA kiểu khô: khoảng 700 × 400 × 650 mm, 300–400 kg, tỏa 1–1,2 kW):

- Đặt **ngoài vỏ mô-đun**, ở đáy tủ B hoặc tủ/bệ riêng sát tủ B, trên sàn chịu lực; có lối gió riêng, không thổi gió nóng của biến áp vào cửa hút của mô-đun.
- Cáp thứ cấp → cọc J1 của mô-đun: 3 pha + PE, 35 mm², càng ngắn càng tốt (đề xuất ≤ 3 m), đi máng kim loại nối đất vì đây là dây mang nhiễu đồng pha của bộ biến đổi.
- Cấu hình 4 mô-đun (chốt 13/12/2026): mỗi mô-đun một cuộn thứ cấp riêng — bốn biến áp 63 kVA, hoặc một biến áp ~250 kVA có 4 cuộn thứ cấp tách rời. Các thứ cấp **không** nối chung với nhau ở phía AC; chỗ nối chung là bus DC (xem đoạn "Ghép 4 mô-đun" bên dưới).

**Ghép 4 mô-đun chung bus DC (anh Hoài chốt 13/12/2026).** Cấu hình: 4 mô-đun 50 kW, mỗi mô-đun một cuộn thứ cấp biến áp riêng, cực DC+ và DC− của 4 mô-đun nối chung thành một bus 1100 V; 4 tầng DC/DC không cách ly lấy điện từ bus này, nên **4 pack nối điện với nhau**. Thiết kế mô-đun (schematic, PCB, vỏ) **chưa sửa gì** theo quyết định này; các điểm dưới đây là để kỹ sư xem xét, cách xử lý anh Hoài chưa quyết.

| # | Hệ quả | Vì sao | Hướng xử lý đề xuất (chưa quyết) |
|---|---|---|---|
| 1 | Cả cụm (4 thứ cấp, bus, 4 pack) là **một mạng nổi**. Một pack chạm vỏ làm cả 4 kênh mất dự phòng cách điện. Hai điểm chạm ở hai pack khác cực là **ngắn mạch qua vỏ**, dòng do cả 4 pack và 4 mô-đun cấp | Không còn hàng rào cách ly nào giữa các kênh | Sự cố chạm đất thứ nhất phải dừng cả 4 kênh, không chỉ kênh bị lỗi. Mỗi kênh cần cầu chì DC và contactor hai cực ở phía pack, chọn theo dòng ngắn mạch của cả cụm. Vỏ các pack và đồ gá phải nối đẳng thế chắc chắn |
| 2 | 4 BMS cùng đo cách điện trên một mạng, cộng với bộ giám sát của trạm | Mỗi bộ đo bơm tín hiệu riêng và nối điện trở đo xuống vỏ; chúng làm sai số của nhau và làm điện trở cách điện đo được thấp đi | Một bộ giám sát cách điện chung của trạm làm chủ. Cần biết BMS từng loại pack có cho tắt hoặc hoãn phép đo cách điện không (qua CAN); nếu không, phải tính ngưỡng theo trường hợp 4 mạch đo nối song song. **Chưa có thông tin, chưa thiết kế** |
| 3 | Điểm giữa bus (NP) giữa 4 mô-đun: nối chung hay để riêng | Xem lý do bên dưới | **Để riêng — anh Hoài chốt 13/12/2026** |
| 4 | Một mô-đun dừng trong khi các mô-đun khác còn chạy | Bus chung vẫn có 1100 V | Mô-đun dừng phải mở K3/K4 trước; **chỉ được xả tụ (K6) khi tiếp điểm phụ K3 và K4 báo đã mở**, nếu không điện trở xả sẽ gánh cả bus và các pack. Mô-đun vào lại phải nạp tụ của mình lên bằng áp bus qua mạch nạp DC (K5, 220 Ω) rồi mới đóng K3/K4. Phần cứng đã có đủ (K5, K6, tiếp điểm phụ, đo áp cổng DC); đây là yêu cầu cho firmware |
| 5 | Năng lượng sự cố trên bus tăng 4 lần | 4 giàn tụ song song cùng xả vào điểm ngắn mạch | Kiểm lại cầu chì DC của từng mô-đun và thanh cái bus chung theo dòng xả của cả 4 giàn tụ. Chưa tính |
| 6 | Tổng điện dung tới đất tăng 4 lần | Tụ Y trên 4 bo P2 và điện dung ký sinh của 4 pack cộng lại | Ảnh hưởng dòng chạm và thời gian đo của bộ giám sát cách điện. Chưa tính |
| 7 | Chia tải giữa 4 mô-đun | 4 bộ điều áp cùng giữ một bus | Phiên firmware đang làm chia tải kiểu droop; không cần đổi phần cứng |

**Đề xuất cho điểm 3 — không nối chung điểm giữa bus; chỉ nối DC+ và DC−.** Lý do:

- Mỗi mô-đun có thứ cấp biến áp riêng và nổi, nên khi chỉ nối hai cực thì không có đường khép kín cho dòng chạy vòng giữa các mô-đun. Mỗi mô-đun tự cân bằng điểm giữa của mình như thiết kế hiện tại, không phải sửa gì.
- Nếu nối chung điểm giữa, 4 vòng cân bằng (đều có khâu tích phân) cùng điều khiển một điểm. Sai lệch nhỏ giữa các mạch đo sẽ làm các khâu tích phân kéo ngược nhau, sinh dòng chạy vòng qua dây điểm giữa. Khi đó phải đổi thuật toán (một mô-đun làm chủ, ba mô-đun còn lại chỉ dùng khâu tỉ lệ).
- Sự cố lệch nửa bus ở một mô-đun không lan sang mô-đun khác.

Điều kiện đi kèm: tầng DC/DC phía sau chỉ lấy DC+ và DC−. Nếu sau này DC/DC là loại 3 mức cần điểm giữa thì phải xét lại: hoặc DC/DC có tụ chia riêng, hoặc nối chung điểm giữa và đổi thuật toán như trên. **Anh Hoài đã chốt theo đề xuất này ngày 13/12/2026** ("Chốt theo đề xuất"): không nối chung điểm giữa, chỉ nối DC+ và DC−.

**Chống tách đảo khi trả lưới.** Schematic có sẵn phần cứng cần thiết (đo áp 3 pha, PLL, contactor K1 cắt được cả 3 pha). Phần bảo vệ nằm ở firmware, **chưa viết và chưa mô phỏng**:

- Thụ động: quá/thấp áp (mức 10/20/30 %), quá/thấp tần (1–5 Hz), tốc độ đổi tần, nhảy góc pha → khóa xung ngay, mở K1.
- Chủ động: dịch tần hoặc bơm công suất phản kháng nhỏ để lưới đảo tự trôi ra ngoài ngưỡng.
- Nếu điện lực hoặc nhà máy yêu cầu: thêm rơ-le bảo vệ lưới độc lập bên ngoài. Yêu cầu đấu nối khi phát ngược lên lưới nhà máy chưa được xét.

## 5. Điểm cần kỹ sư xem đầu tiên

1. **Dòng gợn qua tụ bus**: mô phỏng cho 47 A rms mỗi nửa, tức ~7,9 A rms mỗi tụ. Con số này sát hoặc vượt khả năng của tụ điện phân 1000 µF/400 V thông thường. Phải chọn loại chịu gợn cao, hoặc tăng lên 8 chuỗi, hoặc thêm tụ film. Chưa chốt.
2. Thông số tổn hao IGBT là giả định, chưa lấy từ datasheet của mô-đun cụ thể.
3. Thiết kế từ của L1/L2 (lõi, số vòng, nhiệt) chưa làm; mới có điện cảm và dòng bão hòa yêu cầu.
4. Chưa thiết kế lọc EMI theo phép đo; trị số tụ X/Y và cuộn đồng pha là ước lượng ban đầu.

## Bổ sung 13/12/2026: đổi bus từ 1100 V xuống 880 V

Anh Hoài chốt "Bus 880 V" ngày 13/12 (pack cao nhất dưới 800 V; contactor DC TE ECK100B 1000 V có sẵn). Các mục ở trên còn ghi theo 1100 V thì đọc lại theo bảng này; số "tính tay" là của tôi, chưa qua ngspice.

| Hạng mục | Bus 1100 V (cũ) | Bus 880 V (mới) | Nguồn số |
|---|---|---|---|
| Dải quá độ cho phép | 1050–1150 V | 840–920 V | Yêu cầu 10 |
| Quá áp phần mềm / cứng | 1180 / 1240 V | 950 / 977 V | Điện trở chia 4,64 k / 10 k |
| Dòng DC ở 50 kW | 45 A | 57 A | Tính tay |
| Dòng pha lưới | 72 A (84 A lúc lưới 342 V) | không đổi | — |
| Tỉ số điều chế ở lưới 400 V / 440 V | 0,59 / 0,65 | 0,74 / 0,82 | Tính tay |
| Điện áp mỗi tụ hoá (2 nối tiếp mỗi nửa) | 275 V | 220 V trên tụ 400 V | Tính tay |
| Năng lượng tụ bus | 908 J | 581 J | Tính tay |
| Công suất mỗi điện trở cân bằng 150 k | 0,50 W | 0,32 W | Tính tay |
| Cầu chì DC 80 A | tải 56 % | tải 71 % — chưa đối chiếu đường cong giảm tải theo nhiệt độ của hãng | Tính tay |
| Pack cao nhất sạc được (DC/DC hạ áp, tỉ số 0,95 giả định) | ~997 V | ~798 V | Tính tay |
| Contactor K3/K4 | cần loại 1500 V | TE ECK100BH5AAA 1000 V, dự phòng 23 V so với ngưỡng quá áp cứng | Datasheet TE 11/24 |

Kết quả mô phỏng vòng kín ở 880 V: xem cuối `2-mo-phong/03-ket-qua-mo-phong.md`.
