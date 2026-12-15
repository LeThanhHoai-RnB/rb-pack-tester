# 01 — Board giám sát cách điện Red-Blue: phương án và nguyên lý đo (bước 1)

Bản trình duyệt 13/12/2026, phiên `dcdc-he-thong`. Anh Hoài giao thiết kế mới ngày 13/12/2026 ("giao thiết kế mới cho board IMD"). Thiết kế mới của Red-Blue, không chép mạch của thiết bị nào. **Mới có nguyên lý và mô phỏng lý tưởng; chưa có schematic, chưa chọn linh kiện, chưa chế tạo, chưa đo.** Đây là chức năng an toàn trên mạng 880 V: phải được kỹ sư an toàn điện và kỹ sư điện tử duyệt.

Yêu cầu đầu vào: `../06-giam-sat-cach-dien.md` mục 10.2 (B-01…B-11) và G-02…G-06 đã chốt.

## 1. Bảng quyết định — **ĐÃ DUYỆT THEO ĐỀ XUẤT 13/12/2026** (anh Hoài: "Theo đề xuất")

| Mã | Việc cần chọn | Phương án A | Phương án B | Phương án C | **Đề xuất** và lý do |
|---|---|---|---|---|---|
| IM-01 | Nguyên lý đo | Cầu điện trở đóng cắt: đóng một điện trở chuẩn xuống vỏ, đo độ lệch điện áp hai cực; dùng chính áp bus | Bơm áp đo đổi dấu ±Vm giữa mạng và vỏ qua hai chuỗi điện trở ghép, đo dòng từng chuỗi | Cả hai | **B.** Đo được cả khi bus **không điện** (G-06 đòi luôn bật) và tách được từng cực khi bus có điện. A không đo được lúc bus chưa lên. Mạch đo nằm phía vỏ, không cần ADC cách ly |
| IM-02 | Biên độ áp đo | ±24 V, lấy thẳng từ nguồn 24 V qua cầu đảo chiều | ±50 V, cần nguồn riêng | — | **A.** Mô phỏng: đủ chính xác (≤ 2 % trong dải ngưỡng). B giảm sai số ở vùng trên 1 MΩ khoảng một nửa, nhưng vùng đó không quyết định cảnh báo |
| IM-03 | Điện trở mỗi chuỗi ghép | 2 MΩ mỗi cực (mạng thấy 1 MΩ xuống vỏ; dòng qua board khi một cực chạm vỏ 0,44 mA) | 1 MΩ mỗi cực (nhanh gấp đôi; 0,9 mA; mạng thấy 500 kΩ) | 5 MΩ mỗi cực (chậm, tín hiệu nhỏ) | **A.** Đạt B-05 (≥ 1 MΩ) và B-06 (≤ 1 mA). Mỗi chuỗi gồm nhiều điện trở nối tiếp để hỏng một con vẫn an toàn |
| IM-04 | Điều khiển và ngõ ra | Vi điều khiển riêng cùng họ với các bo khác, CAN chung đường, 2 rơ-le báo (cảnh báo, lỗi) loại mất điện = báo lỗi | Không vi điều khiển, đưa tín hiệu tương tự về trạm | Dùng lại nguyên bo điều khiển C của AC→DC | **A.** Thuật toán cần tính toán và tự kiểm; rơ-le cho đường cắt cứng không phụ thuộc CAN (G-04) |
| IM-05 | Khi BMS của pack cũng đang đo | Chỉ kéo dài chu kỳ đo và lấy trung bình | Như A, thêm kiểm tra tính nhất quán; kết quả không nhất quán thì báo "không tin cậy", quá thời hạn thì báo lỗi | Bắt buộc BMS tắt phép đo | **B.** Mô phỏng cho thấy đây là điểm yếu nhất (mục 4.3). C phụ thuộc từng loại pack. Thời hạn và cách kiểm sẽ trình lại sau khi mô phỏng thêm |

## 2. Nguyên lý (phương án đề xuất)

```
 DC+ (P) ──[Rc 2 MΩ, nhiều điện trở nối tiếp]──[Rs]──┐
                                                     ├── M ──[cầu đảo chiều ±24 V]── vỏ (PE)
 DC− (N) ──[Rc 2 MΩ, nhiều điện trở nối tiếp]──[Rs]──┘
                 đo ip, in trên Rs và đo Vm; mạch đo, vi điều khiển, CAN đều nằm phía vỏ
 Tự kiểm: rơ-le cao áp đóng điện trở chuẩn từ P (hoặc N) xuống vỏ theo lệnh
```

- Nút M được ép +Vm rồi −Vm so với vỏ, mỗi nửa chu kỳ `Th`. Đo dòng hai chuỗi `ip`, `in`.
- Suy ra điện áp từng cực so với vỏ: Vp = Vm + ip·Rc, Vn = Vm + in·Rc; áp bus Vb = Vp − Vn (không cần lấy áp bus từ nơi khác).
- Ở xác lập, tổng dòng xuống vỏ bằng 0: Vp·Gp + Vn·Gn = −(ip + in), với Gp, Gn là độ dẫn rò của hai cực. Hai nửa chu kỳ cho hai phương trình → giải ra **điện trở cách điện từng cực**.
- Bus không điện (Vb ≈ 0): hai phương trình trùng nhau, chỉ còn **tổng** (hai cực song song). Vẫn đủ để cấm khởi động.
- Mạng có điện dung xuống vỏ nên sau mỗi lần đổi dấu phải chờ; hằng số thời gian = điện dung × (điện trở cách điện song song với 1 MΩ của board). Khi chưa kịp xác lập, firmware ngoại suy hàm mũ từ ba cửa sổ trung bình.
- Cách ly với mạng 1000 V là **trở kháng bảo vệ** (hai chuỗi 2 MΩ), không phải khe cách ly; vì vậy chuỗi điện trở, khoảng cách trên bo và việc phát hiện một điện trở bị chập là phần an toàn của thiết kế.

## 3. Số tính tay (chưa chọn linh kiện)

| Hạng mục | Giá trị | Ghi chú |
|---|---|---|
| Dòng mỗi chuỗi lúc bình thường (mạng cân, 880 V) | khoảng 0,22 mA | (440 ± 24) V / 2 MΩ |
| Dòng mỗi chuỗi lớn nhất (cực kia chạm vỏ, 976 V) | khoảng 0,5 mA | Thang đo dòng ±0,6 mA |
| Dòng qua người / điểm chạm do board góp | ≤ 0,44 mA ở 880 V | B-06 |
| Công suất mỗi chuỗi, xấu nhất | khoảng 0,5 W | Chia cho ≥ 10 điện trở, mỗi con ≤ 100 V |
| Bước tín hiệu khi đổi dấu | tối đa 48 µA (cách điện tốt) về gần 0 (chạm vỏ) | Cần phân giải cỡ 0,1 µA → ADC 24 bit, lấy trung bình bội số 100 ms để khử 50 và 60 Hz |
| Hằng số thời gian, điện dung mạng 5 µF | 5 s khi cách điện tốt; 0,45 s ở 100 kΩ | Lỗi càng nặng đo càng nhanh |
| Chu kỳ đo | `Th` = 2 s → một kết quả mỗi 4 s; xác nhận 2 lần liên tiếp → 8 s | B-04 đòi ≤ 10 s |

## 4. Mô phỏng

Script `mo-phong/sim_imd.py`, kết quả đầy đủ ở `mo-phong/ket-qua.txt` (Python thuần, chạy 13/12/2026). **Mô hình lý tưởng:** bus coi là nguồn cứng; nhiễu là giả định của tôi (gợn 150 Hz biên độ 20 µA và nhiễu trắng 0,05 µA trên dòng đo), không phải số đo; chưa có sai số ADC, trôi nhiệt, rò của bản thân bo.

### 4.1 Không có BMS, bus 880 V, ±24 V, `Th` = 2 s

| Điện dung mạng | Sai số lớn nhất của điện trở cách điện tổng (các trường hợp ≤ 1 MΩ: 10 k, 50 k, 100 k, 200 k đối xứng, 500 k, 1 M đối xứng) | Tách đúng cực bị lỗi |
|---|---|---|
| 0,1 µF | 0,9 % | Có |
| 1 µF | 0,9 % | Có |
| 5 µF | 1,9 % | Có |
| 5 µF, `Th` = 5 s | 0,5 % | Có |
| 5 µF, ±50 V | 0,9 % | Có |

Bus không điện, 1 µF: tổng đúng trong 0,4 %; không tách được cực (đúng như dự kiến).

Ở 5 µF với cách điện rất tốt (50 MΩ mỗi cực) số báo ra dao động lớn — vô hại vì vẫn là "trên 20 MΩ", nhưng trạm chỉ nên hiển thị tới khoảng 5 MΩ.

### 4.2 Hai chuỗi điện trở ghép lệch nhau

| Độ lệch giữa hai chuỗi | Sai số ở 100 kΩ | ở 50 kΩ | ở 10 kΩ |
|---|---|---|---|
| ±0,1 % | 0,9 % | 1,8 % | 9 % |
| ±1 % | 10 % | 20 % | 99 % |

Kết luận: hai chuỗi phải khớp nhau cỡ **0,1 %** (điện trở chính xác, trôi nhiệt thấp, hoặc hiệu chuẩn lúc xuất xưởng và lưu hệ số). Đây là yêu cầu mới cho việc chọn linh kiện.

### 4.3 Có mạch đo của BMS chạy song song (giả định BMS đóng 1 MΩ luân phiên vào từng cực)

| BMS đổi mỗi | `Th` = 2 s | `Th` = 10 s, không ngoại suy |
|---|---|---|
| 0,5 s | Sai tới 31–34 %, nhưng theo chiều an toàn: phần lớn độ lệch là do 1 MΩ của BMS thật sự mắc song song (500 k thành 333 k) | Như bên trái |
| 1,3 s | **Hỏng: lỗi 100 kΩ bị báo thành "trên 20 MΩ"** | Đúng trong khoảng 7 % ở 100 kΩ, 16 % ở 500 kΩ (lệch về phía thấp) |
| 3,0 s | **Hỏng** (sai hàng trăm lần) | Sai tới 82 % |

Kết luận: khi chu kỳ đo của board gần với chu kỳ đóng cắt của BMS, thuật toán đơn giản **cho kết quả sai theo chiều nguy hiểm** (không báo lỗi thật). Kéo dài chu kỳ chỉ cứu được khi chu kỳ board dài hơn hẳn chu kỳ BMS. Đây là điểm hở lớn nhất; hướng xử lý ở IM-05 (kiểm tra nhất quán, không tin thì báo), chưa mô phỏng. Kiểu đóng cắt của BMS thật tôi không có số; kịch bản trên là giả định.

## 5. Đối chiếu yêu cầu B-01…B-11

| Yêu cầu | Tình trạng theo bước 1 |
|---|---|
| B-01 chịu 1000 V có xung PWM | Theo nguyên lý: được (chuỗi điện trở). Ảnh hưởng xung 16 kHz chưa mô phỏng |
| B-02 đo từng cực, 10 kΩ–5 MΩ, ±15 % trong 50 kΩ–1 MΩ | Mô phỏng lý tưởng đạt khi không có BMS và hai chuỗi khớp 0,1 % |
| B-03 điện dung tới 5 µF | Mô phỏng đạt ở 5 µF |
| B-04 ≤ 10 s | Đạt khi không có BMS (8 s). **Không đạt** khi phải kéo dài chu kỳ vì BMS |
| B-05, B-06 | Đạt theo tính tay (1 MΩ; 0,44 mA) |
| B-07 cách ly | Bằng trở kháng bảo vệ, không phải khe cách ly — cần kỹ sư an toàn chấp nhận cách này |
| B-08…B-11 ngõ ra, tự kiểm, ngắt mạch đo, cầu chì | Có trong sơ đồ khối; chưa thiết kế |

## 6. Điểm hở

1. BMS đo song song (mục 4.3) — chưa có thuật toán chịu được; chưa biết kiểu đo của BMS thật.
2. Chưa mô phỏng: xung PWM 16 kHz và điện áp đồng pha tần số thấp của bộ biến đổi thật; bus đang đổi áp (lúc nâng bus, lúc tải nhảy); pack vào / ra làm điện dung nhảy.
3. Lúc bus không điện không tách được cực (chỉ có tổng).
4. Mạch xếp chồng của DC→DC (nếu được chọn): khi khoá xung, pack có thể không nối điện với bus → board ở bus không thấy lỗi phía pack (`../06` điểm hở I2).
5. Chưa chọn linh kiện nào: điện trở cao áp chính xác, rơ-le cao áp cho tự kiểm và ngắt mạch đo, ADC, cầu đảo chiều.
6. Chưa có phân tích hỏng hóc của chính board (điện trở chuỗi chập / hở, nguồn đo hỏng, ADC kẹt) và cách tự phát hiện.

## 7. Việc làm tiếp sau khi anh chọn

Bước 2: mô phỏng thêm (BMS, điện áp đồng pha, bus đổi áp), phân tích hỏng hóc của board, bảng chọn linh kiện (trình anh trước khi chốt mã). Bước 3: schematic KiCad và firmware đo — tôi sẽ hỏi anh giao cho phiên nào khi tới bước đó.
