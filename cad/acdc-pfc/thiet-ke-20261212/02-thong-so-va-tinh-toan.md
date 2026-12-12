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

- Pack cần test có điện áp tới khoảng 1000 V. Nếu tầng DC/DC phía sau là kiểu hạ áp (đơn giản, hiệu suất cao, hai chiều) thì bus phải **cao hơn** điện áp pack lớn nhất, cộng dự trữ điều khiển. 800 V không đủ; 1100 V cho dự trữ ~10 %.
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
| L2 (phía lưới) | chọn L2 ≈ L1/6 | 50 µH |
| Cf | công suất phản kháng 3·2π·50·Cf·230² ≤ 2 % | 20 µF → 1,0 kvar (2 %) |
| Cộng hưởng LCL | 1/(2π√(L1∥L2 · Cf)) | 5,4 kHz (4,1 kHz khi lưới có thêm 50 µH) — nằm giữa 10·50 Hz và fsw/2 |
| Rd (dập cộng hưởng) | ≈ 1/(3·2π·fres·Cf) | 0,5 Ω, tổn hao ~12 W (mô phỏng) |
| Tụ bus | mỗi nửa 6 chuỗi × (2 tụ 1000 µF/400 V nối tiếp) | 3000 µF mỗi nửa, 1500 µF toàn bus, năng lượng 907 J ở 1100 V |
| Điện áp trên mỗi tụ | 550 V / 2 | 275 V (69 % định mức 400 V) |
| Điện trở cân bằng | 150 kΩ / tụ | 0,5 W mỗi điện trở, tổng 12 W |
| Xả thụ động | 100 kΩ tương đương × 1500 µF | τ = 150 s → dưới 60 V sau ~7 phút |
| Xả chủ động | K6 (thường đóng) + 1 kΩ | dưới 60 V sau 4,4 s (ngspice); điện trở chịu 907 J |
| Nạp AC | K2 + 3 × 22 Ω | bus 547 V sau 0,5 s; dòng đỉnh 13 A; 112 J mỗi điện trở (ngspice) |
| Nạp DC | K5 + 220 Ω | 95 % sau 1 s; 907 J (ngspice) |
| Ngưỡng quá dòng cứng | cửa sổ so sánh trên tín hiệu Hall | ±190 A (1,56 × dòng đỉnh lúc lưới thấp) |
| Ngưỡng quá áp cứng | so sánh từng nửa bus | 620 V mỗi nửa |
| Cầu chì AC / DC | aR 125 A 690 VAC / aR 80 A 1500 VDC | ≥ 1,25 × dòng làm việc lớn nhất |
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

**Chống tách đảo khi trả lưới.** Schematic có sẵn phần cứng cần thiết (đo áp 3 pha, PLL, contactor K1 cắt được cả 3 pha). Phần bảo vệ nằm ở firmware, **chưa viết và chưa mô phỏng**:

- Thụ động: quá/thấp áp (mức 10/20/30 %), quá/thấp tần (1–5 Hz), tốc độ đổi tần, nhảy góc pha → khóa xung ngay, mở K1.
- Chủ động: dịch tần hoặc bơm công suất phản kháng nhỏ để lưới đảo tự trôi ra ngoài ngưỡng.
- Nếu điện lực hoặc nhà máy yêu cầu: thêm rơ-le bảo vệ lưới độc lập bên ngoài. Yêu cầu đấu nối khi phát ngược lên lưới nhà máy chưa được xét.

## 5. Điểm cần kỹ sư xem đầu tiên

1. **Dòng gợn qua tụ bus**: mô phỏng cho 47 A rms mỗi nửa, tức ~7,9 A rms mỗi tụ. Con số này sát hoặc vượt khả năng của tụ điện phân 1000 µF/400 V thông thường. Phải chọn loại chịu gợn cao, hoặc tăng lên 8 chuỗi, hoặc thêm tụ film. Chưa chốt.
2. Thông số tổn hao IGBT là giả định, chưa lấy từ datasheet của mô-đun cụ thể.
3. Thiết kế từ của L1/L2 (lõi, số vòng, nhiệt) chưa làm; mới có điện cảm và dòng bão hòa yêu cầu.
4. Chưa thiết kế lọc EMI theo phép đo; trị số tụ X/Y và cuộn đồng pha là ước lượng ban đầu.
