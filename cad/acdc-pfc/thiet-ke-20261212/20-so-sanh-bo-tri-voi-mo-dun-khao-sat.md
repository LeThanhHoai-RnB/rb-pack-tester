# 20 — So sánh cách bố trí bên trong: mô-đun AC→DC đã khảo sát và thiết kế Red-Blue

Bản nháp 13/12/2026, theo yêu cầu của anh Hoài ("giao so sánh").

**Nguyên tắc clean-room:** tài liệu này chỉ ghi **ý tưởng sắp xếp** nhìn thấy trên ảnh khảo sát. Không ghi sơ đồ mạch, kích thước, layout PCB hay mã linh kiện của máy khảo sát; không đưa ảnh vào thư mục này. Ảnh nằm ngoài repo, ở `_board-photos\AC-DC` trong thư mục khảo sát trên máy (117 ảnh).

**Cách làm:** một tác tử phụ xem 43 trên 117 ảnh, phủ mọi cụm thời gian chụp; tôi tự xem lại hai ảnh then chốt (213827 và 222809) và thấy khớp với mô tả. 74 ảnh còn lại chưa xem, phần lớn là chụp liên tiếp cùng góc. Tên ảnh viết tắt bằng giờ-phút-giây, ví dụ 213827 = `IMG_20250718_213827_208.jpg`.

Nhãn độ chắc: **Thấy** = nhìn thấy trực tiếp trên ảnh; **Suy luận** = suy từ vị trí các bộ phận; **Không thấy** = bộ ảnh không cho kết luận.

## 1. Bảng so sánh

| Hạng mục | Mô-đun khảo sát | Độ chắc (ảnh) | Thiết kế Red-Blue (PA-1) | Nhận xét |
|---|---|---|---|---|
| Cấu trúc tầng | Hai tầng, ngăn bằng một tấm sàn tôn nằm ngang: dưới là quạt lớn, tản nhiệt, cuộn cảm; trên là các bo mạch | Thấy (222809, 224904) | Ba tầng ở nửa trước (kênh gió / lực / điều khiển), hai tầng ở nửa sau | Cùng ý tưởng. Red-Blue cao hơn nhiều |
| Mức kín giữa hai tầng | Tấm sàn có ô khoét cho mô-đun, cửa sổ nhìn xuống cuộn cảm, lỗ cáp có vòng đệm: **không kín** | Thấy (222809) | Nóc kênh thép dán gioăng, dây qua ốc siết cáp kín | Red-Blue chặt hơn |
| Quạt chính | Dãy quạt hướng trục lớn trên vách đứng ở tầng dưới, sau mặt trước, thổi dọc chiều sâu | Thấy 2 quạt (224939); suy luận 3 | 3 quạt 120 ở mặt trước | Giống |
| Chiều gió | — | Không thấy | Trước → sau | |
| Gió lớn có qua bo mạch không | Không: các bo ở tầng trên | Thấy (222809, 211152) | Không | Giống |
| Gió lớn có qua cuộn cảm không | Có: cuộn cảm để trần ngay sau tản nhiệt | Suy luận (224904, 223111) | Có: 3 cuộn cảm trong kênh | **Giống PA-1** |
| Lọc bụi | Mút lọc ở khe gió mặt trước của **tầng bo mạch**; cửa quạt lớn chỉ thấy lưới chắn | Thấy (211152, 222809, 225232) | Tấm lọc G3 cho quạt nhỏ; lưới thô cho quạt lớn | **Cùng ý tưởng** |
| Gió cho tầng bo mạch | Một quạt nhỏ ở vách cuối, phía đối diện khe có lọc | Thấy (222809, 212741) | 2 quạt 80 + 1 quạt 60 ở mặt trước, thổi vào | Khảo sát: khả năng hút ra ở cuối; Red-Blue: thổi vào tạo áp dương. Áp dương chống bụi tốt hơn |
| Tản nhiệt | Một khối nhôm, đế ở trên, cánh chĩa xuống trong hầm gió; mặt đế và mô-đun nhô qua ô khoét lên tầng trên | Thấy (225256, 224904, 222809) | Giống: đế ở trên, cánh trong kênh | Giống |
| Bán dẫn công suất | 3 mô-đun (mỗi pha một) thành một hàng trên đế, cực bắt vít | Thấy (224904, 225103) | 3 mô-đun một hàng, **chân hàn xuyên bo P1** | Khác kiểu vỏ mô-đun: quyết định cách nối tụ |
| **Tụ bus** | **Bo riêng**, dài, tụ đứng xếp so le 3 hàng; một cạnh có 3 cụm tai, mỗi cụm 3 điểm, **bắt vít thẳng lên cực của 3 mô-đun**; tụ màng nhỏ sát các tai | Thấy (213827, 212813) | Tụ hóa và tụ film nằm **ngay trên bo P1**, nối bằng mặt phẳng đồng xếp chồng 4 lớp | Xem mục 3 |
| Vị trí bo tụ | Tầng trên, sát mặt trước, ngay sau khe gió có lọc; phía đối diện bo lực qua hàng mô-đun | Thấy (211152, 213204) | Giàn tụ ở nửa sau bo P1, **sau** hàng mô-đun và ba bo driver | Khảo sát: tụ nhận gió mát đầu tiên. Red-Blue: tụ nhận gió đã qua Hall và driver |
| Giữ tụ | Keo giữa các thân tụ và ở chân | Thấy (213827) | Chưa quy định | Nên học |
| Bo driver | 3 bo riêng, **nằm ngang** trên một máng bắc cầu ngay trên hàng mô-đun; nối xuống chân cổng bằng dây xoắn ngắn qua bo chuyển tiếp nhỏ | Thấy (211152, 223026, 221332) | 3 bo riêng **cắm đứng** lên P1 bằng hàng chân; dây cổng trên P1 dài 45–110 mm | Xem mục 2 |
| Bo lực (rơ-le, cầu chì, cảm biến dòng) | Một bo lớn ở tầng trên; rơ-le hàn bo; cầu chì AC và DC bắt vít vào kẹp hàn trên bo; cảm biến dòng trên bo | Thấy (222414, 212741, 222441) | Tách nhiều bo và khí cụ rời: bo R, cầu chì trên đế, contactor DC và Hall gắn khung, nối bằng cáp | Khảo sát gọn và ít cáp hơn; Red-Blue dễ thay khí cụ và dễ làm mẫu hơn |
| Nối bo lực ↔ cuộn cảm | Trụ đứng bọc cách điện xuyên qua tấm sàn, lỗ có lót cách điện | Thấy (222809, 223111) | Cáp 35 mm² qua ốc siết cáp | Trụ đứng ngắn hơn, nhưng lỗ sàn không kín |
| Cuộn cảm | Lõi xuyến để trần trên một bo riêng sát đáy, có véc-ni và dây rút; không hộp, không đổ keo | Thấy (223111, 223232) | 3 cuộn rời bắt đáy kênh, tẩm chân không | Cùng cách làm mát |
| Bo điều khiển | Chồng lên một góc bo lực trên một khay; nối bằng cáp dẹt | Thấy (211152, 212200); vật liệu khay: không thấy | Tầng riêng trên sàn thép nối đất | Red-Blue che chắn tốt hơn |
| Điện trở công suất | Vỏ nhôm bắt thẳng lên tôn khung để tản nhiệt | Thấy (224643) | Điện trở xếp chồng trên nóc kênh | Nên học: bắt lên nóc kênh thép |
| Phủ bảo vệ bo | Có lớp phủ trong, bóng; keo cố định linh kiện nặng và đầu cắm | Thấy (211213, 222441) | Đã đưa vào yêu cầu (tài liệu 09 mục 6b) | Giống |
| Đánh dấu, nhãn | Vít lực có vạch sơn đã siết; mọi bó dây có ống nhãn hai đầu | Thấy (212813, 221332) | Chưa quy định | Nên học |
| Đầu nối ra ngoài | Mặt sau kiểu cắm mù, mô-đun trượt vào tủ | Thấy (224014); "trượt vào" là suy luận | Cầu đấu vít ở mặt sau, đấu tay | Red-Blue đơn giản hơn; cắm mù để sau |
| Bảo trì | Muốn tới mô-đun công suất hoặc cuộn cảm phải gỡ gần hết tầng trên; cầu chì, driver, bo điều khiển thì dễ | Thấy qua chuỗi ảnh tháo | Thay cầu chì phải tháo sàn sau; mô-đun hàn trên P1 nên thay là thay cả bo | Cả hai đều khó ở phần công suất |
| Nối đất khung, tản nhiệt | — | Không thấy | Tản nhiệt nối khung; có dây bện cho hai sàn | |

## 2. Bo driver: điều rút ra

Máy khảo sát đặt bo driver **nằm ngang, ngay trên mô-đun**, song song với luồng gió của tầng bo mạch. Red-Blue cắm bo driver **đứng**, vuông góc với đường gió của quạt 80, nên ba bo thành một bức tường (đã ghi ở tài liệu 09 mục 8) và còn chồng lên nhau 34 mm.

Điều nên học là **hướng và vị trí**: bo driver nằm ngang phía trên mô-đun, không chắn gió, không chồng nhau. Điều không nên học là nối cổng bằng dây rời: với mô-đun chân hàn của Red-Blue, hàng chân ngắn hoặc đưa driver lên P1 cho vòng cổng nhỏ hơn dây xoắn.

Việc này trùng với phương án G-2 / G-3 đã để lại cho lần sửa bo tới; so sánh này là thêm một lý do để làm.

## 3. Có nên tách tụ ra bo riêng không?

**Không nên, với mô-đun hiện chọn.** Lý do:

- Máy khảo sát tách được vì mô-đun của họ có **cực bắt vít**: bo tụ đè thẳng lên cực mô-đun, chính bo tụ là thanh cái xếp lớp, không có đoạn nối trung gian. Bo riêng ở đó không làm vòng chuyển mạch dài ra.
- Mô-đun Red-Blue chọn là loại **chân hàn xuyên bo**. Chân mô-đun đã nằm trên P1, và P1 đã có mặt phẳng DC xếp chồng với tụ film sát chân. Tách tụ hóa ra bo riêng sẽ phải thêm một mối nối bo–bo (vít hoặc trụ) giữa tụ và mô-đun: thêm điện cảm, thêm mối nối dòng lớn, thêm một bo.
- Lợi ích nhiệt của bo riêng (đặt tụ ở chỗ gió mát) đã đạt được bằng tấm hướng gió: lõi tụ ước 58–71 °C, kết luận đạt (tài liệu 09 mục 8).

Điều nên học từ cách bố trí tụ của họ là **vị trí trong luồng gió**: tụ đứng ngay sau cửa gió có lọc. Ở lần sửa P1 tới có thể xét đưa giàn tụ về phía mặt trước, hoặc đổi chỗ để tụ đứng trước driver trong đường gió. Việc này cần xét cùng lúc với việc đi lại dây cổng (S1, S2) vì cả hai cùng động vào vùng giữa bo.

Tách bo tụ chỉ đáng xét lại nếu sau này đổi sang mô-đun cực vít, hoặc đổi sang tụ màng (khối lớn, cực vít).

## 4. Nên học

1. **Gió bẩn cho nhôm và cuộn cảm, gió có lọc cho bo mạch**: máy khảo sát làm đúng như PA-1. Đây là bằng chứng thực tế ủng hộ quyết định PA-1.
2. **Bo driver nằm ngang trên mô-đun**, không chắn gió (mục 2). Cần sửa bo: để lần sửa tới.
3. **Tụ đứng ở cửa gió mát** (mục 3). Cần sửa bo P1: để lần sửa tới.
4. **Keo cố định** giữa các thân tụ, trên linh kiện nặng và đầu cắm; **vạch sơn** trên vít lực đã siết; **ống nhãn** hai đầu mỗi bó dây. Làm được ngay, không đổi bo: đưa vào yêu cầu lắp ráp.
5. **Điện trở công suất bắt lên tôn khung** để tản nhiệt. Làm được ngay: bắt điện trở nạp và xả lên nóc kênh gió thay vì xếp chồng.
6. **Tấm cách điện lót dưới mọi bo lực** và quanh lỗ xuyên sàn. Red-Blue đã có một phần; nên áp cho cả bo P2 và bo R.
7. **Cầu chì bắt vít trên kẹp**, thay được không cần hàn; Red-Blue đã dùng đế cầu chì rời nên tương đương.

## 5. Không nên học

1. **Tấm sàn nhiều lỗ hở** giữa hầm gió và tầng bo mạch: gió bẩn có đường lọt lên. Giữ nóc kênh kín của Red-Blue.
2. **Cửa sổ hở nhìn xuống cuộn cảm** và trụ xuyên sàn: tiện lắp nhưng phá độ kín.
3. **Dồn rơ-le, cầu chì, cảm biến dòng lên một bo lực lớn**: gọn, hợp sản xuất loạt, nhưng mẫu thử đầu khó sửa và một lỗi là thay cả bo. Giữ cách tách bo của Red-Blue cho mẫu thử; xét gộp khi lên loạt.
4. **Bảo trì phần công suất phải gỡ cả tầng trên**. Red-Blue cũng đang mắc điểm này; nên cải thiện (sàn sau kiểu bản lề), không nên coi là chấp nhận được.
5. **Dây cổng bằng dây rời** qua bo chuyển tiếp: không hợp với mô-đun chân hàn.

## 6. Phần bộ ảnh không cho kết luận

Chiều gió thật và cách điều khiển quạt; số quạt lớn chính xác; mặt trước và nắp khi lắp hoàn chỉnh có lọc ở cửa quạt lớn hay không; mức kín thật giữa hai tầng khi lắp đủ; vật liệu khay bo điều khiển và máng driver; cách nối đất khung và tản nhiệt; mặt dưới các bo; vị trí cảm biến nhiệt.

## 7. Đề xuất

- **Không đổi gì ở mẫu thử đầu** ngoài các việc làm được ngay ở mục 4 (điểm 4, 5, 6): tôi đề xuất đưa vào yêu cầu lắp ráp và bản vẽ.
- **Gom ba việc sửa bo vào một lần sửa P1 và bo driver** sau thử xung kép: driver nằm ngang hoặc lên P1, đi lại dây cổng, đưa tụ về phía gió mát.
- Mọi nhận định ở đây cần kỹ sư điện tử công suất và kỹ sư cơ khí xem lại.
