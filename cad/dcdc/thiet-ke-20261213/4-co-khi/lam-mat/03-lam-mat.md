# 03 — Làm mát mô-đun DC→DC ±150 A (việc 3)

Bản 3, 13/12/2026 (±150 A; vị trí mô-đun bán dẫn theo layout thật của phiên phần cứng). Tính bằng `tinh_nhiet.py` (mô hình giải tích, cùng cách tính với AC→DC); kết quả đầy đủ ở `ket-qua-nhiet.txt`. **Chưa mô phỏng dòng khí (CFD), chưa đo.** Đường đặc tính quạt là giả định; tổn hao lấy từ `1-phan-cung/giao-cho-co-khi.md` bản 1 (nội suy từ datasheet, ±30 %, với IGBT đề xuất chưa duyệt).

## 1. Kết luận

- **Đã quyết (anh Hoài, 13/12/2026: "Dùng lại cánh ghép"):** dùng lại tản nhiệt cánh ghép của AC→DC (chi tiết GC-07, đế 380 × 170 × 15, 85 cánh). Cả trạm một loại tản nhiệt, 8 cái.
- **Kết quả mới, xấu hơn bản 2:** layout của phiên phần cứng đặt hai mô-đun bán dẫn sát nhau (cách tâm 90 mm) ở giữa đế, nên nhiệt tập trung vào vùng 152 × 152 mm trên đế 380 × 170. Tính lại có kể trở nhiệt lan tỏa trong đế: **đế dưới mô-đun khoảng 84 °C ở 333 V / 150 A (ngưỡng 80 °C), điểm nóng nhất khoảng 94 °C — không đạt.** Bản 2 ra 78 °C vì giả định nhiệt trải đều như ở AC→DC.
- Công thức lan tỏa tôi ghi **theo trí nhớ, chưa đối chiếu tài liệu, chưa có mô phỏng phần tử hữu hạn**; sai số có thể vài độ theo cả hai chiều.
- Với quyết định cho firmware giảm dòng khi đế > 75 °C: ước dòng liên tục ở 333 V còn khoảng **115–120 A khi phòng 45 °C**; đủ 150 A khi phòng khoảng 35 °C trở xuống. Ở 500 V / 100 A và 800 V / 62,5 A vẫn đạt (71 °C và 61 °C).
- Ngưỡng 80 °C là mục tiêu phiên phần cứng tự đặt để có dự phòng. Giới hạn của mô-đun là mối nối ≤ 150 °C, ứng với tản nhiệt khoảng 100 °C; ở 84 °C họ ước mối nối khoảng 133 °C — còn trong giới hạn nhưng dự phòng mỏng vì tổn hao sai số ±30 % (theo phiên phần cứng trả lời 13/12/2026, `1-phan-cung/giao-cho-co-khi.md` mục 7; số ước của họ, tôi không tính lại).
- **Điện trở xả 5,6 kΩ cỡ 300 W** (thay 2 kΩ; `0-he-thong/04-soat-cheo.md` mục 2.10): có thể tỏa tới 170 W liên tục khi contactor bus dính. Tôi đặt nó bắt dưới nóc kênh gió trước, nằm trong luồng gió của 3 quạt 120: gió nóng thêm chưa tới 1 K, che khoảng 6 % tiết diện kênh (tính tay). Kích thước 70 × 220 × 45 là giả định, chưa có mã; nhiệt độ bề mặt điện trở chưa tính.
- Tách hai mô-đun ra xa (cách tâm 190 mm) theo cùng công thức chỉ giảm khoảng 2 °C, nên không giải quyết được bằng cách dời mô-đun.
- Nhôm đùn tiêu chuẩn không đạt ở 150 A với bất kỳ loại nào đã tính.

## 2. Nhiệt độ đế tản nhiệt dưới mô-đun (môi trường 45 °C, ngưỡng 80 °C)

Trung bình dưới cụm mô-đun / điểm nóng nhất, có kể lan tỏa (mục 2b của `ket-qua-nhiet.txt`).

| Điểm làm việc | Tổn hao bán dẫn | 3 quạt | Hỏng 1 quạt |
|---|---|---|---|
| 800 V / 62,5 A | 0,53 kW | 61 / 65 °C đạt | 62 / 66 °C đạt |
| 500 V / 100 A | 0,87 kW | 71 / 77 °C đạt | 73 / 80 °C đạt sát |
| 333 V / 150 A (xấu nhất) | 1,33 kW | **84 / 94 °C không đạt** | **88 / 98 °C không đạt** |
| 333 V / 150 A, tổn hao +30 % | 1,73 kW | **96 / 109 °C không đạt** | **100 / 114 °C không đạt** |

Trở nhiệt: cánh 0,021 K/W + lan tỏa 0,008 K/W = 0,029 K/W (phiên phần cứng cần khoảng 0,026 K/W). Nhiệt độ mối nối chưa tính: chưa có trở nhiệt của mô-đun bán dẫn.

## 3. Phương án xử lý chỗ sát ngưỡng

**Đã quyết — phương án A** (theo phiên hệ thống báo, anh Hoài duyệt "Theo đề xuất" 13/12/2026, `0-he-thong/04-soat-cheo.md` mục 2.4, Q2-4): giữ tản nhiệt hiện tại; firmware giảm dòng khi đế > 75 °C hoặc mất một quạt; 150 A liên tục chỉ bảo đảm sau khi đo trên mẫu. Tổn hao thiết kế giữ 1,7 kW mỗi kênh (Q2-2).

**Lưu ý:** quyết định này được đưa ra khi con số là 78 °C. Với kết quả mới (khoảng 84 °C), giảm dòng không còn là biện pháp dự phòng mà sẽ tác động thường xuyên ở áp pack thấp khi phòng nóng. Anh Hoài cần biết điều này để xét lại B hoặc C nếu cần đủ 150 A liên tục ở 45 °C.

| Phương án | Được gì | Mất gì |
|---|---|---|
| **A — giữ tản nhiệt, firmware giảm dòng khi đế > 75 °C hoặc mất một quạt (đã chọn)** | Không đổi cơ khí, giữ một loại tản nhiệt | Hỏng quạt hoặc phòng nóng thì kênh không đủ 150 A |
| B — tản nhiệt dài hơn (250 mm thay vì 170 mm), cùng kiểu cánh | Thêm biên nhiệt | Thành chi tiết riêng, không còn chung với AC→DC; vỏ còn chỗ |
| C — bán dẫn SiC | Tổn hao còn 0,38–0,45 kW, đế khoảng 55 °C | Giá linh kiện; do phiên phần cứng và anh Hoài quyết |

## 4. Đường gió

Giữ nguyên tắc của AC→DC: gió lớn chỉ đi trong kênh kín ở tầng dưới, không thổi qua bo mạch.

| Đường gió | Quạt | Lọc | Làm mát cái gì | Lưu lượng tính được |
|---|---|---|---|---|
| Kênh kín tầng dưới | 3 quạt 120 × 38, 24 V, mặt trước | Lưới lọc thô rửa được | Ống rỗng 340 mm, cánh tản nhiệt, rồi 2 cuộn cảm đặt cạnh nhau, ra cửa sau | 0,18 m³/s (3 quạt), 0,14 m³/s (2 quạt) |
| Khoang điện tử tầng giữa | 2 quạt 80 mm | Tấm lọc G3 | Tụ film, bo lực, bo driver, cầu chì, contactor, điện trở | giả định 0,03 m³/s → khí nóng thêm 4 K ở 135 W |
| Khoang điều khiển tầng trên | 1 quạt 60 mm | Tấm lọc G3 | Bo điều khiển | chưa tính (tổn hao nhỏ) |

- Kênh gió cao 120 mm ở nửa trước (quạt, tản nhiệt), **nâng bậc lên 187 mm ở nửa sau** để chứa cuộn cảm cao 180 mm. Ảnh hưởng của bậc tới dòng khí chưa tính.
- Hai cuộn cảm đặt cạnh nhau che khoảng 67 % tiết diện kênh sau (tính theo hộp bao; cuộn cảm thật có khe). Cuộn cảm nhận gió khoảng 52 °C, mỗi cuộn tỏa khoảng 125 W. **Nhiệt độ dây quấn chưa tính** vì chưa có thiết kế cuộn cảm; kích thước cuộn cảm cũng mới là ước của phiên phần cứng.
- Chưa có mã quạt. Khi chọn quạt thật phải thay đường đặc tính và chạy lại.
- Cả Tủ 2 (4 mô-đun DC→DC ở 150 A) tỏa khoảng 6,9 kW. Phòng đặt trạm phải có thông gió hoặc điều hòa tương ứng — chưa tính.

## 5. Chưa kiểm

1. Chưa có CFD, chưa đo; sai số mô hình giải tích ước ±20 % trở nhiệt.
2. Điện trở nạp mềm (71 J mỗi lần) và điện trở xả (103 J) nằm trong khoang điện tử: nhiệt xung nhỏ, chưa tính chi tiết.
3. Lỗ thoát khí mặt sau có thể bị cáp và thanh cái tủ che một phần — chưa xét.
4. Gió nóng của mô-đun dưới có quẩn lên mô-đun trên trong tủ hay không: chưa xét.
