# 22 — Hồ sơ chọn phương án: bo driver nằm ngang và vị trí giàn tụ

Bản nháp 13/12/2026. Anh Hoài quyết: "sửa ngay trong lần này" (driver nằm ngang, giàn tụ về phía gió mát, thay cho G-1) và "đưa ra giải pháp triệt để để làm ngay trong lần đầu tiên, tránh phải sửa lại". Vì đổi cấu trúc bo, tài liệu này trình phương án **trước khi đi dây lại**. Chưa sửa bo nào. Mọi con số là ước lượng ở mức khái niệm; cần kỹ sư điện tử công suất duyệt.

## 1. Dữ kiện dùng để lập phương án

- Mô-đun công suất là loại **chân hàn xuyên bo**, nằm ở mặt dưới bo P1, ép lên tản nhiệt. Toàn bộ chân cổng nằm **trong phạm vi thân mô-đun** (cách tâm không quá 27 mm). Hiện dây cổng chạy trên P1 từ các chân này ra hàng chân bo driver cách 45–65 mm, tổng dài 45–110 mm.
- Bước mô-đun 122 mm; bo driver hiện dài 156 mm, cắm đứng cao 82 mm, chắn ngang gió và chồng nhau 34 mm.
- Khe cách ly trên bo driver 8 mm là giới hạn của chính IC driver; không nới được.
- **Số tụ đã chốt: 24** (tài liệu 09 mục 8.5: lõi 50–52 °C, tuổi thọ ước 13–15 năm khi có tấm hướng gió). Không cần 32 tụ, nên phần giàn tụ trên P1 không phải đổi vì lý do số lượng.
- Hai máy tham khảo (chỉ ý tưởng bố trí, theo ảnh; xem tài liệu 20 và ghi chú của phiên chính về máy thứ hai): cả hai đều để **thân tụ nhận gió mát, cực tụ và bo mạch ở khoang sạch**. Máy thứ nhất đặt bo driver nằm ngang ngay trên mô-đun. Máy thứ hai dùng một bo driver chung nối cổng bằng dây xoắn dài: hợp với van chậm vài kHz, **không hợp** với 16 kHz của ta.

## 2. Phần A — Cách đặt bo driver

| | D-1 — Bo driver úp ngang ngay trên mô-đun, cắm bo–bo | D-2 — Driver nằm luôn trên bo P1 | D-3 — Bo driver nằm ngang phía trước mô-đun, cắm cạnh |
|---|---|---|---|
| Ý tưởng | Mỗi pha một bo driver nhỏ nằm song song phía trên P1, cách 12–15 mm, ngay trên vùng mô-đun. Nối xuống bằng các cụm chân cắm đặt **sát từng cặp chân cổng** | Bỏ bo driver; 12 kênh driver và nguồn cách ly hàn thẳng lên P1 quanh mô-đun | Bo driver nằm ngang cùng cao độ P1, ở dải phía trước mô-đun, nối bằng hàng chân gập 90° |
| Chiều dài đường cổng | Trên P1 dưới 10 mm + chân cắm 12–15 mm + trên bo driver 10–15 mm | 10–20 mm, không có đầu nối | Trên P1 20–35 mm + đầu nối |
| **Vòng cổng ước** (hiện 50–150 nH) | **15–25 nH** | **8–15 nH** | 25–40 nH |
| Chắn gió tụ | Không (bo nằm song song luồng gió, thấp hơn đỉnh tụ) | Không | Không |
| Chồng nhau | Hết: bo phải ≤ 118 mm theo bề ngang, được phép sâu tới khoảng 110 mm | Hết | Hết |
| Bo P1 | Bỏ hàng chân 156 mm và 8 đường cổng dài mỗi pha; thêm 4 cụm chân cắm nhỏ mỗi pha. Mặt phẳng DC ít bị cắt hơn hiện nay | Thêm khoảng 110 × 70 mm linh kiện nhỏ cho mỗi pha, có rãnh phay cách ly ngay trên bo lực. P1 là bo 4 lớp đồng dày: linh kiện chân nhỏ khó làm hơn | Phải dành dải trước mô-đun, nơi đang có cọc AC và cáp qua cảm biến dòng: chật |
| Sửa chữa | Driver hỏng: rút bo, thay | Driver hỏng: sửa trên bo đắt nhất; van nổ thường kéo theo driver | Rút bo, thay |
| Cách điện | Phía hạ áp của bo driver nằm trên vùng cao áp của P1: cần tấm cách điện giữa hai bo hoặc khe không khí ≥ 8 mm, và chọn chân cắm đủ cao | Rãnh phay trên P1; tín hiệu hạ áp phải đi trên bo lực tới giắc | Dễ nhất |
| Chiều cao tầng lực | Bo driver cao khoảng 30–35 mm trên P1 (hiện 89 mm); tầng lực do tụ quyết định (72 mm). Có thể hạ sàn điều khiển khoảng 25 mm | Như D-1 | Như D-1 |
| Ảnh hưởng 8U | Vẫn 8U; dư khoảng 25 mm chiều cao, **không đủ** để xuống 7U | Vẫn 8U | Vẫn 8U |
| Rủi ro chính | Tụ film sát chân DC của mô-đun cao 20–30 mm có thể vướng bo driver: phải xếp lại vị trí tụ film hoặc khoét bo driver. Chưa kiểm bằng kích thước thật | Một lỗi nhỏ là hỏng cả P1; nhiễu từ mặt phẳng lực lên mạch driver | Vòng cổng vẫn dài nhất trong ba phương án |
| Khối lượng công việc | Làm lại bo G (bo nhỏ, 4 lớp) + sửa P1 vừa phải | Làm lại P1 lớn; bỏ bo G | Làm lại bo G + sửa P1 vùng trước |

**Đề xuất: D-1.** Đạt gần hết lợi ích về vòng cổng của D-2 (15–25 nH so với 8–15 nH, đều dưới mục tiêu 30–40 nH) mà vẫn giữ driver là bo rời thay được. Với mẫu đầu, khả năng phải thay driver sau một lần van hỏng là có thật. D-2 là hướng hợp cho sản xuất loạt về sau.

Bo G mới theo D-1 (ước): khoảng 115 × 100 mm, 4 lớp, linh kiện hai mặt nếu cần; bốn kênh xếp quanh bốn cụm chân cổng; giắc tín hiệu ở cạnh phía trước; khe cách ly 8 mm có rãnh phay giữ nguyên.

## 3. Phần B — Vị trí giàn tụ

Hiện tại: quạt 80 có lọc ở mặt trước → cảm biến dòng → ba bo driver (chắn ngang) → mô-đun → giàn tụ ở nửa sau P1, có tấm hướng gió.

| | T-1 — Giữ giàn tụ tại chỗ, gió có lọc dẫn thẳng vào hầm tụ | T-2 — Đổi chỗ: giàn tụ ra phía trước, mô-đun và tản nhiệt lùi sau | T-3 — Thân tụ thò xuống kênh gió lớn qua nóc kênh |
|---|---|---|---|
| Ý tưởng | Khi bo driver đã nằm ngang thì không còn gì chắn giữa quạt 80 và hầm tụ. Giữ tấm hướng gió; gió có lọc đi là là trên bo driver rồi vào thẳng hầm tụ | Xoay bố cục P1: tụ ở sát mặt trước ngay sau quạt có lọc; hàng mô-đun lùi về sau tụ | Tụ hàn ở mặt dưới P1, thân chui qua lỗ trên nóc kênh vào luồng gió chính (kiểu máy tham khảo thứ hai) |
| Gió tới tụ nóng hơn môi trường | Khoảng 1–2 K (chỉ đi qua cảm biến dòng và bo driver, tổng khoảng 30 W) | 0 K | 0 K, lưu lượng rất lớn |
| Lõi tụ ước (lưới 342 V, 40 °C) | khoảng 50 °C (hiện ước 52 °C) | khoảng 48 °C | thấp hơn nữa |
| Vòng chuyển mạch | Không đổi (khoảng 40–45 nH) | Phải thiết kế lại mặt phẳng DC; giữ được nếu tụ film vẫn sát mô-đun | Tụ ở mặt dưới: giữ được |
| Tản nhiệt, kênh gió | Không đổi | Tản nhiệt lùi khoảng 150 mm; ba cuộn cảm lùi theo → **vỏ sâu thêm khoảng 150 mm (990 mm)**, hoặc phải xếp cuộn cảm hai hàng (chắn gió kênh) | Phải dời cuộn cảm đầu tiên; 24 lỗ trên nóc kênh phải làm kín; **gió bẩn không lọc** thổi vào thân tụ và có đường lọt lên khoang sạch |
| Bo P1 | Sửa vừa (theo phần A) | **Làm lại gần hết**; cáp pha và cọc AC đổi chỗ | Làm lại gần hết; lắp ráp khó (linh kiện cao hai mặt) |
| Đúng với "tụ nhận gió mát có lọc" | Đúng: tụ là linh kiện phát nhiệt đầu tiên trong luồng gió có lọc | Đúng nhất | Mát nhất nhưng **không** có lọc; trái với lý do chọn PA-1 |
| Rủi ro | Thấp | Cao: đổi nhiệt bán dẫn, đổi vỏ, đổi đấu nối | Cao: độ kín và bụi ẩm lên tụ |

**Đề xuất: T-1.** Lý do:

- Mục tiêu là tụ nhận gió mát có lọc. Thứ cản trở mục tiêu đó là ba bo driver cắm đứng, không phải vị trí giàn tụ. Khi driver đã nằm ngang, tụ nhận gió chỉ nóng hơn môi trường 1–2 K.
- T-2 chỉ mát thêm khoảng 2 K (tuổi thọ tụ ước tăng khoảng 15 %) nhưng phải làm lại gần hết P1, dời tản nhiệt và làm vỏ sâu thêm khoảng 150 mm.
- Tụ đã đạt tiêu chí 10 năm với bố trí hiện nay (ước 13–15 năm).

Nếu anh vẫn muốn dời hẳn giàn tụ ra trước (T-2), tôi làm được, nhưng cần anh chấp nhận vỏ sâu khoảng 990 mm hoặc cho tôi tìm cách xếp lại cuộn cảm, và phải tính lại nhiệt bán dẫn.

## 4. Các việc khác gom vào cùng lần sửa P1 (không cần chọn)

| Việc | Ghi chú |
|---|---|
| Lỗ bắt trụ đỡ cho tấm hướng gió và cho giàn tụ (chống rung) | 4–6 lỗ M4, tránh mặt phẳng DC |
| Giắc NTC của ba mô-đun ra bo điều khiển | Hiện đi qua bo driver; đưa ra giắc riêng trên P1 |
| Điện trở cân bằng tụ | Máy tham khảo thứ hai bắt điện trở cân bằng lên kim loại để tản nhiệt. Của ta là điện trở trục 3 W hàn giữa các tụ, tỏa thẳng vào tụ. Đề xuất: dời ra mép bo, ngoài hầm tụ |
| Cầu chì DC và hấp thụ xung phía AC | Đã có tương đương: cầu chì F5, F6 và bộ chống sét trên bo P2. Không đổi |
| Bề rộng dây cổng 1,0–1,5 mm, cổng và phát chồng nhau trên hai lớp kề | Việc S1 trong tài liệu 19 |
| Đường tốc độ cho đủ 6 quạt | Thuộc bo điều khiển, không thuộc P1; cần cho điều kiện giám sát quạt 80 của tụ |

## 5. Việc sẽ làm sau khi anh chọn

1. Sửa bộ sinh schematic (giắc mới), bo G và bo P1; ERC, DRC, đối chiếu netlist.
2. Dựng lại 3D (bỏ tấm chắn G-1, bo driver nằm ngang, hạ sàn điều khiển nếu có lợi), kiểm chồng lấn và khe cách điện.
3. Tính lại nhiệt tụ, danh sách cáp, bản vẽ, BOM.
4. Cập nhật kế hoạch thử xung kép theo vòng cổng mới.

## 6. Câu hỏi cho anh

1. Cách đặt bo driver: D-1 (đề xuất), D-2 hay D-3?
2. Vị trí giàn tụ: T-1 (đề xuất), T-2 hay T-3?

## 7. Quyết định 13/12/2026 và bản đã dựng

Anh Hoài chọn **D-1 và T-1** ("D-1 và T-1"). Đã sửa schematic, bo driver, bo P1, 3D, nhiệt tụ, đấu nối, bản vẽ, BOM. Chi tiết: `3-layout/04-layout-va-quy-tac.md` mục "Bản D-1".

Khác với bảng ở mục 2 (do kích thước linh kiện thật):

- Bo driver là **116 × 99 mm**, không phải 115 × 100. Nguồn cách ly và IC driver không đặt cạnh nhau được trong bề ngang 116 mm, nên nguồn cách ly bắc qua khe **phía trên** đảo, IC driver bắc qua khe **phía dưới**; hai dải hạ áp nối nhau bằng một dải dọc mép trái.
- **Bo driver không còn mang điện áp DCP.** Đôi diode DESAT của kênh 1 chuyển sang bo P1, sát chân DC+ của mô-đun; cực 9 của cụm chân cắm nay là anot của đôi diode đó (mạng DS1A/B/C).
- Rủi ro tụ film vướng bo driver: **không còn**. Cạnh sau của bo driver dừng ở 37 mm sau tâm mô-đun, tụ film bắt đầu từ 39,5 mm; bo không phủ lên tụ film.
- Chân cắm của kênh 1, 2, 3 cách chân cổng 5–9 mm. Kênh 4 phải đi 42 mm trên P1 (chân cổng của nó nằm giữa bo, đảo 4 nằm ở mép phải); đường cổng và đường phát của kênh này chồng khít trên hai lớp kề, rộng 2 mm.
- NTC trong mô-đun: đưa ra giắc riêng XT1–XT3 trên P1 nhưng **để dự phòng, chưa nối về bo điều khiển**. Datasheet mô-đun không ghi cấp cách điện của NTC, nên tôi coi nó như mạch cao áp. Mạch điều khiển vẫn dùng 3 NTC đầu cốt cách điện bắt trên tản nhiệt như cũ. Câu "hiện đi qua bo driver" ở mục 4 là sai: trước đây NTC trong mô-đun không được nối đi đâu.

Ước vòng cổng bản đã dựng (chưa đo): P1 3–5 nH (kênh 4 khoảng 10 nH) + chân cắm khoảng 5 nH + bo driver 10–12 nH = **khoảng 20 nH, kênh 4 khoảng 27 nH** (trước 50–150 nH).
