# 11 — Phân tích EMI/EMC sơ bộ

Bản nháp 13/12/2026. **Đây là ước lượng bằng mô hình mạch tập trung, không phải kết quả đo.** Mọi thông số ký sinh (điện dung cuộn cảm, điện cảm dây, điện dung mô-đun/biến áp/pack tới đất) là giả định điển hình; phổ nguồn nhiễu là đường bao trên. Giới hạn tiêu chuẩn ghi theo trí nhớ (CISPR 11 lớp A nhóm 1), phải tra lại. EMC chỉ khẳng định được bằng đo. Cần kỹ sư duyệt.

## 1. Kết luận

| Hạng mục | Kết luận |
|---|---|
| Nhiễu dẫn so lệch ra lưới | Dư biên lớn theo mô hình: thấp hơn giới hạn ít nhất ~23 dB trên toàn dải 150 kHz–30 MHz, kể cả khi không có biến áp. Bộ lọc hiện có (300 µH + 20 µF + hai tầng tụ X + cuộn chặn) là đủ, có thể còn thừa. |
| Nhiễu dẫn đồng pha ra lưới | Biến áp cách ly có màn chắn nối đất chặn gần hết. Không phải điểm lo chính. |
| **Dòng đồng pha chạy trong mạng nổi** | **Điểm lo chính.** Ba cuộn 300 µH (tương đương 100 µH với dòng đồng pha) cộng hưởng với tụ Y 3 × 4,7 nF ở khoảng **100–170 kHz**, đúng vùng hài bậc 7–10 của tần số đóng cắt. Mô hình cho dòng tới đất cỡ **~1 A hiệu dụng** (đường bao trên) khi có pack nối vào. Dòng này chạy qua điện dung pack–vỏ, tức đi qua đúng chỗ BMS đo cách điện và đi dây CAN. |
| 4 mô-đun chung bus | Mỗi mô-đun bơm dòng đồng pha qua ba mô-đun còn lại ngay cả khi chưa nối pack (~0,9 A hiệu dụng theo mô hình). |
| Phía DC ra pack | **Chưa có lọc đồng pha nào ở cổng DC** (không tụ Y, không cuộn chặn). Cáp DC ra pack dài sẽ là ăng-ten chính cho nhiễu bức xạ. Việc này thuộc ranh giới với tầng DC/DC, chưa ai thiết kế. |
| Miễn nhiễm | Đã có: CAN cách ly, TVS ở cổng 24 V và cực cổng, chống sét hai tầng. Chưa xét: xung nhanh và phóng tĩnh điện trên dây tín hiệu dài (Hall, NTC, dây driver 750 mm). |

## 2. Linh kiện EMC đang có trong thiết kế

| Vị trí | Linh kiện |
|---|---|
| Phía lưới, bo P2 | Cuộn chặn đồng pha 3 pha ~0,5 mH; tụ X 2,2 µF hai phía cuộn chặn; tụ Y 4,7 nF mỗi pha xuống PE — lúc phân tích nằm ở **phía bộ biến đổi** của cuộn chặn, từ 13/12/2026 đã chuyển sang phía lưới kèm điện trở 68 Ω (mục 5); varistor + ống phóng khí |
| Bộ lọc chính | 300 µH + 20 µF (qua 0,5 Ω) mỗi pha; điện cảm rò biến áp ở phía lưới |
| Bo P1 | Tụ film 2,2 µF sát cực từng mô-đun; mặt phẳng DC xếp chồng |
| Bo C, G | Thu phát CAN cách ly; ferrite tách nguồn tương tự; TVS cực cổng; TVS 33 V cổng 24 V |
| Cổng DC | **Không có gì** |

## 3. Nhiễu so lệch

Nguồn: xung PWM bước 550 V ở 16 kHz, sườn giả định 100 ns. Mức ước tại mạng đo chuẩn 50 Ω:

| Tần số | Không biến áp | Biến áp 320 µH | Giới hạn (> 20 kVA / ≤ 20 kVA) |
|---|---|---|---|
| 160 kHz | 47 dBµV | 27 dBµV | 100 / 79 |
| 1 MHz | 53 | 42 | 86 / 73 |
| 5 MHz | 66 | 66 | 90 / 73 |
| 10 MHz | 68 | 69 | 83 / 73 |
| 30 MHz | 57 | 57 | 73 / 73 |

Trên 2 MHz kết quả do điện dung ký sinh của cuộn 300 µH (giả định 200 pF) và điện cảm dây nhánh tụ quyết định, nên **cách quấn cuộn cảm và độ dài dây nhánh quan trọng hơn giá trị tụ**. Mô hình không tính ghép từ trường giữa cuộn cảm và dây lưới; trong vỏ chật đây thường là đường rò chính.

## 4. Nhiễu đồng pha

Nguồn: điện áp đồng pha của cầu 3 mức, bước 183 V (1/6 bus). Đường đi: nút đóng cắt → ba cuộn 300 µH → tụ Y xuống vỏ → vỏ → điện dung bus/pack tới vỏ → về bus.

| Điện dung pack + DC/DC tới vỏ | Dòng tới đất | Hài lớn nhất | Điện áp bus so với vỏ |
|---|---|---|---|
| 0 (chưa nối pack) | 0,12 A | — | 102 V |
| 20 nF | 0,7 A | 176 kHz | 58 V |
| 100 nF | 1,3 A | 112 kHz | 23 V |
| 400 nF | 1,2 A | 112 kHz | 6 V |

(Trị hiệu dụng, đường bao trên; thực tế thấp hơn nhưng cùng bậc.)

Thử các cách dập trong mô hình (1 mô-đun + pack 100 nF / 4 mô-đun không pack / 4 mô-đun + 400 nF):

| Phương án | Dòng tới đất [A] |
|---|---|
| Hiện tại | 1,28 / 0,88 / 1,14 |
| Thêm 100 Ω nối tiếp mỗi tụ Y | 0,79 / 0,64 / 0,82 |
| **Bỏ tụ Y phía bộ biến đổi** (hoặc chuyển sang phía lưới của cuộn chặn) | **0,26 / 0,22 / 0,27** |
| Thêm cuộn chặn đồng pha 1 mH ở cổng DC mỗi mô-đun | 0,49 / 0,63 / 0,74 |

Nhận xét: tụ Y đặt ở phía bộ biến đổi vốn là cách làm đúng cho bộ biến đổi nối thẳng lưới, để giữ dòng đồng pha không ra lưới. Ở đây đã có biến áp cách ly có màn chắn làm việc đó, nên tụ Y ở vị trí này chủ yếu tạo vòng cộng hưởng với cuộn 300 µH. Tụ Y nhỏ đi còn có lợi cho bộ giám sát cách điện và giảm dòng chạm (xem `02`, mục 4).

Tụ Y lớn hơn làm tình hình **xấu đi** trong mô hình (22 nF mỗi pha: 4,5 A), nên không được tăng tụ Y để "lọc thêm".

## 5. Đề xuất

**E1 đã thực hiện ngày 13/12/2026** (anh Hoài duyệt): ba tụ Y 4,7 nF chuyển sang phía lưới của cuộn chặn, mỗi tụ nối tiếp một điện trở 68 Ω 2 W chịu xung (RY1–RY3). Schematic 569 linh kiện, ERC 0 lỗi; chỉ netlist bo P2 đổi; bo P2 dựng lại: 27 linh kiện, DRC 0 vi phạm, 0 chân chưa nối. Giắc và cáp không đổi. Các đề xuất E2–E7 chưa thực hiện. Hiệu quả thật phải đo; trị số 68 Ω là điểm khởi đầu để chỉnh khi đo.

| # | Đề xuất | Ảnh hưởng |
|---|---|---|
| E1 | Chuyển 3 tụ Y trên bo P2 từ phía bộ biến đổi sang **phía lưới** của cuộn chặn, và thêm chỗ hàn điện trở 47–100 Ω nối tiếp từng tụ | Sửa nhỏ bo P2 (3 tụ đổi net, thêm 3 điện trở). Hiệu quả nhất trong mô hình |
| E2 | Dành chỗ ở cổng DC của mỗi mô-đun cho một cuộn chặn đồng pha (lõi vòng nanocrystalline luồn cả DC+ và DC−) | Cơ khí: một lõi vòng quanh cáp W08; không đụng PCB. Cần cho cấu hình 4 mô-đun |
| E3 | Đồng bộ sóng mang PWM giữa 4 mô-đun (cùng pha), để điện áp đồng pha của các mô-đun giống nhau và không đẩy dòng qua nhau | Việc của firmware và cần một đường đồng bộ giữa các bo C; phần cứng bo C hiện **không có** chân đồng bộ riêng — có thể dùng CAN hoặc phải thêm ở bản bo sau |
| E4 | Lọc ở cổng ra pack (tụ Y nhỏ + cuộn chặn) | Thuộc tầng DC/DC, chưa thiết kế; phải tính cùng bộ giám sát cách điện |
| E5 | Cáp: cáp thứ cấp biến áp và cáp DC đi trong máng kim loại nối đất hai đầu; cáp W06 (cuộn cảm → P1, mang xung PWM) ngắn và sát đáy vỏ; dây driver và Hall dùng cáp có bọc, bọc nối vỏ tại bo C | Đã ghi một phần trong tài liệu 07 |
| E6 | Vỏ: các tấm tiếp xúc kim loại–kim loại (không sơn ở mép ghép), lưới kim loại ở cửa gió, nối đất nắp bằng dây bện ngắn | Việc cho bản vẽ gia công |
| E7 | Chừa chỗ mạch dập RC song song van trên bo P1 (không lắp sẵn) | Chỉ cần khi đo thấy dao động ở vài chục MHz |

## 6. Kế hoạch đo trước khi đem đi thử chứng nhận

| Phép đo | Dụng cụ | Tiêu chí sơ bộ |
|---|---|---|
| Dòng đồng pha trên cáp thứ cấp biến áp, cáp DC, dây PE | Kìm dòng cao tần + máy hiện sóng hoặc máy phân tích phổ | Tìm đỉnh quanh 100–170 kHz; so trước/sau E1, E2 |
| Điện áp bus so với vỏ | Đầu đo vi sai cao áp | Không có dao động kéo dài sau mỗi lần đóng cắt |
| Nhiễu dẫn ra lưới ở sơ cấp biến áp | Mạng đo chuẩn 50 Ω + máy thu, 150 kHz–30 MHz | Dưới giới hạn ≥ 6 dB |
| Sườn điện áp và quá áp trên van | Đầu đo vi sai, băng thông ≥ 100 MHz | Đỉnh < 80 % định mức van |
| Lỗi CAN và sai số đo khi chạy đủ tải | Bộ ghi CAN, so đo áp/dòng với thiết bị chuẩn | Không có khung lỗi; sai số không đổi theo tải |
| Miễn nhiễm: xung nhanh, sét lan truyền, phóng tĩnh điện | Phòng thử | Theo IEC 61000-6-2 (mức phải tra) |

## 7. Giới hạn của phân tích này

1. Không mô phỏng trường, không tính nhiễu bức xạ.
2. Điện dung pack tới vỏ, điện dung biến áp, điện dung mô-đun tới tản nhiệt đều là giả định; kết quả đồng pha đổi mạnh theo các số này.
3. Phổ nguồn là đường bao trên của sóng vuông, không phải phổ PWM thật.
4. Giới hạn CISPR 11 ghi theo trí nhớ; chưa xác định thiết bị thuộc nhóm/lớp nào và có phải đo ở sơ cấp biến áp hay không.

File: `tinh_emc.py` (mô hình), `ket-qua-emc.txt` (kết quả in ra).
