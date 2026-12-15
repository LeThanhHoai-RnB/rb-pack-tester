# 06 — Giám sát cách điện cấp trạm (mạng nổi chung 4 kênh)

Bản nháp 13/12/2026, phiên `dcdc-he-thong`. Anh Hoài giao việc này cho phiên hệ thống ngày 13/12/2026 ("giao phiên hệ thống"). Bảng phương án mục 5 đã được anh Hoài duyệt theo đề xuất cùng ngày. **Chưa chọn thiết bị, chưa tính, chưa mô phỏng**. Các ngưỡng số lấy theo trí nhớ về thông lệ, chưa đối chiếu tiêu chuẩn. Đây là chức năng an toàn: cần kỹ sư an toàn điện duyệt.

## 1. Vì sao cần và phạm vi

- Thứ cấp biến áp, 4 mô-đun AC→DC, bus 880 V, 4 kênh DC→DC và tối đa 4 pack là **một mạng nổi duy nhất** (C-05, C-12). Chạm vỏ lần thứ nhất không sinh dòng nên không cầu chì hay mạch quá dòng nào thấy; nhưng cực còn lại lên đủ áp bus so với vỏ, và lần chạm thứ hai là ngắn mạch qua vỏ.
- Hiện **không có lớp nào** phát hiện chạm vỏ lần thứ nhất (F-17 trong `02-fmea-va-an-toan.md`), ngoài phép đo của BMS từng pack — mà BMS chỉ đo khi pack đang nối, và 4 BMS trên cùng một mạng làm sai số của nhau.
- Phạm vi tài liệu: bộ giám sát của trạm, chỗ đấu, ngưỡng, phản ứng, cách phối hợp với BMS. Không gồm: phép đo cách điện bên trong BMS.

## 2. Đặc điểm của mạng cần giám sát

| Hạng mục | Giá trị | Nguồn / mức tin |
|---|---|---|
| Áp lớn nhất giữa một cực và vỏ khi có một điểm chạm | 880 V DC danh định, tới 976 V lúc quá áp | C-02 |
| Dạng điện áp | DC có xung PWM 16 kHz chồng lên (cả phía AC→DC và DC→DC) | Hồ sơ AC→DC |
| Điện dung tổng xuống vỏ | **Chưa biết.** Riêng tụ Y của 4 mô-đun AC→DC khoảng 56 nF (4 × 3 × 4,7 nF); cộng tụ của DC→DC (chưa thiết kế), cáp, và điện dung pack–vỏ của tối đa 4 pack (chưa có số tổng quát) | `TOM-TAT.md` AC→DC mục 5i; phần còn lại chưa có |
| Số nguồn đo khác trên cùng mạng | Tối đa 4 BMS, mỗi cái có mạch đo riêng nối xuống vỏ | AC-02:115 |
| Cấu hình thay đổi khi chạy | Pack vào / ra từng kênh; mô-đun AC→DC vào / ra bus | — |

## 3. Yêu cầu (đề xuất)

| Mã | Yêu cầu | Ghi chú |
|---|---|---|
| G-R1 | Một bộ giám sát cho cả mạng, dùng được cho mạng nổi có bộ biến đổi, áp DC ≥ 1000 V; là **board cách điện của Red-Blue** (anh Hoài, 13/12/2026). IEC 61557-8 dùng làm tham chiếu thiết kế, không phải chứng nhận | O-14, O-15; mục 10 |
| G-R2 | Đấu vào DC+ và DC− của bus chung, qua cầu chì; hai dây nối vỏ riêng để tự phát hiện đứt dây vỏ | Bus chung là điểm duy nhất nối tới mọi phần |
| G-R3 | Hai ngưỡng đặt được: cảnh báo và lỗi | Số ở mục 5 |
| G-R4 | Hai tiếp điểm ra (cảnh báo, lỗi), loại an toàn khi mất nguồn (mất nguồn = báo lỗi); có giá trị đo đưa về trạm | |
| G-R5 | Tự kiểm định kỳ và nút thử tay; trạm ghi lại kết quả | |
| G-R6 | Chịu được điện dung xuống vỏ của cả mạng (số phải xác định trước khi chọn mã) | Điểm hở I1 |
| G-R7 | Không cho khởi động khi bộ giám sát chưa sẵn sàng hoặc giá trị đo dưới ngưỡng cảnh báo | |
| G-R8 | Lỗi cách điện → dừng **cả 4 kênh** (D-12) | Cách dừng: mục 5, G-04 |
| G-R9 | Có quy trình tìm kênh bị lỗi sau khi dừng | Mục 6 |

## 4. Trình tự theo pha vận hành

| Pha | Trạng thái mạng | Ai đo | Điều kiện đi tiếp |
|---|---|---|---|
| 1. Trước khi lên bus | Bus không điện, mọi contactor pack mở | Bộ giám sát trạm (đo mạng không điện) | Trên ngưỡng cảnh báo |
| 2. Bus đã lên, chưa nối pack | AC→DC chạy, KP mở | Bộ giám sát trạm | Trên ngưỡng cảnh báo, ổn định |
| 3. Trước khi nối từng pack | Pack còn tách khỏi mạng | BMS của pack tự đo, trạm đọc giá trị qua CAN của pack (nếu pack có báo) | Giá trị BMS đạt ngưỡng của hồ sơ pack |
| 4. Pack đang nối | Pack là một phần của mạng | Bộ giám sát trạm làm chủ; giá trị BMS báo là nguồn đối chiếu | Dưới ngưỡng lỗi ở **bất kỳ** nguồn nào → dừng cả 4 kênh |
| 5. Sau khi dừng | KP mở | Bộ giám sát trạm | Dùng để khoanh vùng lỗi (mục 6) |

Pha 4 là chỗ khó: mạch đo của BMS nối song song với mạch đo của trạm và với nhau. Cách xử lý ở bảng mục 5, dòng G-03.

## 5. Bảng phương án — ĐÃ DUYỆT 13/12/2026 theo cột "Đề xuất"

**Anh Hoài duyệt 13/12/2026 ("Theo đề xuất"): G-01…G-06 chốt theo cột "Đề xuất". Sau đó cùng ngày anh đổi riêng G-01: "sử dụng board cách điện của RB"** — tức không mua thiết bị ngoài; xem mục 10. G-02…G-06 giữ nguyên. Các số (500 kΩ / 100 kΩ, 2 s, 5 s) là giá trị mặc định đặt được; vẫn chưa đối chiếu tiêu chuẩn (I4).

| Mã | Hạng mục | Phương án A | Phương án B | Phương án C | **Đề xuất** và lý do |
|---|---|---|---|---|---|
| G-01 | Nguồn thiết bị | Mua bộ giám sát cách điện công nghiệp có chứng nhận | Tự thiết kế mạch đo (cầu điện trở đóng cắt) trên bo Red-Blue | Không lắp, dựa vào BMS | **A.** Đây là chức năng an toàn; thiết bị có chứng nhận đỡ phần kiểm chứng. B rẻ hơn khi sản xuất nhiều nhưng phải tự chứng minh; để sau. C không phủ được lúc chưa nối pack và 4 BMS nhiễu nhau |
| G-02 | Ngưỡng | Cảnh báo 500 kΩ, lỗi 100 kΩ | Cảnh báo 1 MΩ, lỗi 500 kΩ | Cảnh báo 200 kΩ, lỗi 50 kΩ | **A.** 100 kΩ ứng với khoảng 100 Ω/V ở 976 V, 500 kΩ ứng với khoảng 500 Ω/V — hai mức thông lệ cho hệ pin điện áp cao **theo trí nhớ của tôi, chưa đối chiếu tiêu chuẩn**. Cả hai là tham số đặt được. B dễ báo nhầm khi 4 mạch đo của BMS mắc song song |
| G-03 | Phối hợp với phép đo của BMS khi pack đang nối | Trạm ngắt bộ giám sát của mình khi có pack nối, để BMS đo | Trạm làm chủ; yêu cầu BMS tắt phép đo qua CAN | Trạm làm chủ và đo liên tục; hồ sơ pack khai điện trở tương đương của mạch đo BMS để trạm trừ ra; giá trị BMS báo dùng để đối chiếu; pack nào cho tắt phép đo thì tắt | **C.** A để 4 BMS tự nhiễu nhau và trạm mất lớp của mình. B phụ thuộc từng loại pack có cho tắt hay không. C chạy được với mọi pack, chỉ cần thêm một tham số trong hồ sơ pack (hồ sơ pack nằm ngoài repo) |
| G-04 | Cách dừng khi báo lỗi | Nối thẳng tiếp điểm lỗi vào vòng dừng khẩn (cắt tức thì) | Trạm dừng có trình tự cả 4 kênh (hạ dòng theo dốc, mở KP) trong ≤ 2 s; nếu sau 5 s bộ giám sát còn báo lỗi mà kênh chưa dừng thì rơ-le trễ cắt vòng dừng khẩn | Chỉ cảnh báo, người vận hành quyết | **B.** Chạm vỏ lần thứ nhất chưa nguy hiểm tức thì; dừng có trình tự tránh bước tải tức thì lên AC→DC. Rơ-le trễ bằng dây là lớp dự phòng không phụ thuộc phần mềm trạm. Các số 2 s và 5 s là đề xuất |
| G-05 | Tìm kênh bị lỗi | Thủ công: sau khi dừng, tách từng pack và đọc lại | Tự động: sau khi dừng, trạm đọc giá trị với KP mở (lỗi nằm trong tủ hay ở pack), rồi dựa vào giá trị từng BMS báo | Lắp thêm cảm biến dòng rò cho từng kênh để định vị khi đang chạy | **B.** Không thêm phần cứng. C để sau nếu thực tế hay phải tìm lỗi |
| G-06 | Giám sát khi tủ không chạy | Chỉ khi có nguồn điều khiển | Luôn bật khi tủ có điện 24 V, kể cả bus không điện | — | **B.** Phát hiện lỗi cách điện trước khi lên bus (pha 1) |

## 6. Quy trình khoanh vùng sau khi dừng (theo G-05 phương án B)

1. Cả 4 kênh đã mở KP, AC→DC còn giữ bus: đọc bộ giám sát. Còn lỗi → lỗi nằm trong tủ (bus, AC→DC, DC→DC). Hết lỗi → lỗi ở phía pack hoặc cáp pack.
2. Lỗi trong tủ: lần lượt cho từng mô-đun AC→DC rời bus (K3/K4 cắt cả hai cực), đọc lại sau mỗi bước. **Với kênh DC→DC cách này không dùng được:** KB chỉ cắt cực dương (O-11 đã chốt), cực âm vẫn nối bus nên lỗi cách điện trong kênh vẫn hiện trên mạng. Muốn khoanh vùng tới từng kênh DC→DC thì phải có contactor cả hai cực phía bus, hoặc tháo cáp bằng tay. Anh Hoài chốt 13/12/2026 giữ một cực, tức tháo cáp bằng tay (I7).
3. Lỗi phía pack: so giá trị cách điện từng BMS báo; pack có giá trị thấp nhất là nghi vấn. Không nối lại pack đó.
4. Ghi kết quả vào nhật ký trạm; chỉ chạy lại khi người có trách nhiệm xác nhận.

## 7. Giao diện

| Với | Nội dung |
|---|---|
| Bus DC | Hai dây đo tới DC+ và DC− của thanh cái chung, có cầu chì 1000 V DC đặt sát thanh cái; dây chịu ≥ 1000 V |
| Vỏ | Hai dây nối vỏ riêng, tới hai điểm khác nhau trên thanh nối đất |
| Trạm | Tiếp điểm cảnh báo, tiếp điểm lỗi, tín hiệu thiết bị sẵn sàng, giá trị đo (đường truyền tuỳ thiết bị); lệnh tự kiểm |
| Vòng dừng khẩn | Tiếp điểm lỗi qua rơ-le trễ (G-04) |
| Mô-đun DC→DC và AC→DC | Không nối trực tiếp. Trạm là nơi ra lệnh dừng |
| Vị trí lắp | Ngăn ra pack của Tủ 2 — phiên cơ khí đã dành chỗ (`4-co-khi/01-phuong-an-bo-tri.md` mục 4) |

## 8. Điểm hở

| # | Điểm hở | Cần gì |
|---|---|---|
| I1 | Điện dung tổng xuống vỏ của cả mạng chưa biết; quyết định loại thiết bị và thời gian đo (thường vài giây tới vài chục giây — theo trí nhớ) | Phần cứng DC→DC cho số tụ Y; dải điện dung pack–vỏ tổng quát do anh Hoài hoặc kỹ sư cho |
| I2 | Nếu chọn mạch hai bộ hạ áp xếp chồng (phương án B của phần cứng): khi khoá xung, hai cực pack chỉ nối với bus qua diode đang khoá và các điện trở đo. Bộ giám sát đấu ở bus có thể **không nhìn thấy** lỗi cách điện phía pack lúc đó | Phần cứng phân tích; có thể cần điện trở nối xác định từ điểm giữa pack-side về bus, hoặc đo ở cả phía pack |
| I3 | Dòng chạm khi người chạm một cực (qua điện dung xuống vỏ) chưa tính | Sau khi có I1 |
| I4 | Ngưỡng G-02 chưa đối chiếu tiêu chuẩn | Kỹ sư an toàn; hoặc anh cho phép tôi tra văn bản tiêu chuẩn |
| I5 | Chưa xác định được "board cách điện của RB" là board nào (mục 10.1) | **Đã trả lời 13/12/2026: thiết kế mới.** Hồ sơ ở `imd/` |
| I6 | Bộ điều khiển trạm chưa có phần xử lý cảnh báo / lỗi cách điện | Việc của phần mềm trạm, ngoài thư mục này |
| I7 | Contactor phía bus của DC→DC chỉ một cực nên không tự động khoanh vùng được lỗi cách điện tới từng kênh | **Anh Hoài quyết 13/12/2026: "Giữ một cực".** Tìm kênh DC→DC bị lỗi cách điện bằng cách dừng, xả bus rồi tháo cáp từng kênh |

## 9. Thiết bị mua ngoài — tra sơ bộ 13/12/2026 (KHÔNG DÙNG, giữ để tham khảo)

Anh Hoài đã quyết dùng board của RB (mục 10). Bảng dưới chỉ còn giá trị đối chiếu thông số.

Số liệu dưới đây lấy từ **đoạn trích kết quả tìm kiếm**, tôi chưa đọc datasheet đầy đủ của mã nào. Chỉ để biết thị trường có loại phù hợp; chưa đủ để chọn. Không liên hệ hãng.

| Ứng viên | Dải áp ghi trong nguồn | Điện dung xuống vỏ cho phép | Chưa biết | Nguồn |
|---|---|---|---|---|
| Bender iso1685 | Mạng nổi tới AC 1000 V / DC 1500 V | 500 µF (có ghi chú 150 µF kèm dấu sao, chưa rõ điều kiện) | Thời gian đo, tiếp điểm ra, đường truyền, kích thước, giá | [datasheet Bender](https://www.bender.de/fileadmin/content/Products/d/e/iso1685_D00272_D_XXEN.pdf) |
| Bender isoPV1685 | Như trên, dòng cho điện mặt trời | Chưa đọc | Như trên; khác gì iso1685 | [trang sản phẩm Bender](https://www.bender.de/en/products/insulation-monitoring) |
| ABB CM-IWN.5 + bộ ghép CM-IVN | Riêng CM-IWN.5: tới 400 V AC / 600 V DC; có bộ ghép CM-IVN để mở rộng dải áp (mức mở rộng chưa đọc) | 1000 µF | Dải áp sau khi ghép có đủ 1000 V DC không; có dùng được với bộ biến đổi PWM không | [datasheet ABB](https://library.e.abb.com/public/1f866379bff6e578c12579c20027f106/2CDC112179D0201.pdf) |

Nhận xét: cả ba đều cho điện dung xuống vỏ lớn hơn rất nhiều so với phần đã biết của mạng (56 nF tụ Y của AC→DC), nên điểm hở I1 nhiều khả năng không loại ứng viên nào — nhưng điện dung càng lớn thì thời gian đo càng dài, số này chưa đọc. Không làm tiếp phần này.

## 10. Board cách điện của Red-Blue (anh Hoài quyết 13/12/2026)

### 10.1 Trong repo hiện có gì

Tôi đã tìm trong repo `rb-pack-tester`; **không thấy thiết kế mạch đo cách điện nào của Red-Blue**. Những thứ liên quan:

| Thứ có trong repo | Là gì | Đo được cách điện không |
|---|---|---|
| `hardware/HW-07-safety-imd.md`, `cad/safety-io/` (bo B7, bản thử) | Bo an toàn: vòng dừng khẩn, cửa, cầu chì, đèn/còi; có **một ngõ vào số `IMD`** qua opto | Không. Chỉ nhận tiếp điểm báo lỗi từ một bộ giám sát bên ngoài; tài liệu ghi thiết bị ngoài "cấp IR155 / ISO685" |
| `hardware/HW-00-overview.md` dòng B13 "IMD card / kênh" | Một dòng trong bảng danh mục bo | Chưa có thiết kế. Ghi "từng kênh riêng" — không còn đúng vì 4 kênh nay chung một mạng (C-05) |
| `controller/src/safety_supervisor.c` | Phần mềm trạm đã có số đo `imd_kohm`, ngưỡng mặc định cảnh báo 500 kΩ, lỗi 100 kΩ, lỗi phải xoá tay | Phần mềm đã sẵn chỗ nhận; trùng ngưỡng G-02 |

Vì vậy tôi **chưa biết anh muốn nói board nào** (câu hỏi ở cuối). Trong lúc chờ, mục 10.2 ghi yêu cầu mà board đó phải đạt — đúng với cả hai trường hợp (board đã có ở dự án khác, hoặc board thiết kế mới).

### 10.2 Yêu cầu đối với board cách điện RB cho trạm này

| Mã | Yêu cầu | Lý do |
|---|---|---|
| B-01 | Đấu vào DC+ và DC− của bus chung; chịu liên tục ≥ 1000 V DC giữa mỗi cực và vỏ, có xung PWM 16 kHz chồng lên | C-02, D-01 |
| B-02 | Đo điện trở cách điện của từng cực xuống vỏ (phát hiện cả lỗi đối xứng và lệch một cực); dải đo ít nhất 10 kΩ – 5 MΩ; sai số ≤ ±15 % trong 50 kΩ – 1 MΩ | Ngưỡng G-02 nằm trong dải này. Mức sai số là đề xuất, cùng cỡ với thiết bị thương mại theo trí nhớ của tôi |
| B-03 | Kết quả không sai quá mức B-02 khi điện dung xuống vỏ của mạng tới giá trị ở điểm hở I1 (tạm đặt 5 µF để thiết kế — **số tôi tự đặt**) | 4 pack + tụ Y |
| B-04 | Thời gian cho một kết quả ≤ 10 s ở điện dung B-03 | G-04 dừng trong 2 s sau khi có kết quả |
| B-05 | Mạch đo của board không làm điện trở cách điện của mạng giảm dưới 1 MΩ (điện trở nối xuống vỏ của bản thân board đủ lớn) | Không tự gây cảnh báo; không làm sai phép đo của BMS quá mức |
| B-06 | Khi một cực chạm vỏ hẳn, dòng qua mạch đo của board ≤ 1 mA | An toàn chạm; đề xuất |
| B-07 | Cách ly tăng cường giữa phía đo (mạng nổi 1000 V) và phía điều khiển / CAN / 24 V | Như các bo khác trong tủ |
| B-08 | Ngõ ra: tiếp điểm cảnh báo, tiếp điểm lỗi (mất nguồn = báo lỗi), giá trị đo từng cực gửi về trạm (đề xuất CAN, chu kỳ 1 s); khớp với `imd_kohm` và ngõ vào `IMD` của bo B7 | G-R4; phần mềm trạm đã có |
| B-09 | Tự kiểm: đóng một điện trở chuẩn xuống vỏ theo lệnh, kết quả phải nằm trong dung sai; phát hiện đứt dây đo và đứt dây vỏ (hai dây vỏ riêng) | G-R5, G-R2 |
| B-10 | Có lệnh tạm dừng phép đo và ngắt mạch đo khỏi mạng (rơ-le), để dùng khi cần cho BMS đo một mình | Dự phòng cho G-03 |
| B-11 | Cầu chì 1000 V DC ở hai dây đo, đặt sát thanh cái | Bảo vệ dây đo |

### 10.3 Hệ quả của việc tự làm thay vì mua thiết bị có chứng nhận

- Chức năng an toàn này do Red-Blue tự chứng minh: phải thử với điện trở giả chạm vỏ ở từng cực, ở nhiều mức điện dung, khi bộ biến đổi đang đóng cắt, và khi có mạch đo của BMS mắc song song. Tôi sẽ thêm các phép thử này vào `03-ke-hoach-kiem-chung.md` khi biết board.
- Rơ-le trễ cắt cứng của G-04 càng quan trọng hơn, vì nó là lớp không phụ thuộc firmware của board.
- Cần kỹ sư an toàn điện duyệt mạch đo và ngưỡng.
