# 14 — Đối chiếu phần cứng với yêu cầu của anh Hoài (13/12/2026)

Trả lời mục 4 của `5-firmware/YEU-CAU-ANH-HOAI.md` (10 điểm do phiên firmware nêu). Mỗi điểm ghi: phần cứng hiện có gì, đủ hay chưa, và việc còn mở. Các con số "theo trí nhớ" chưa đọc datasheet. Cần kỹ sư điện tử công suất soát.

| # | Điểm | Phần cứng hiện tại | Kết luận |
|---|---|---|---|
| 1 | Biến áp lõi chung 250 kVA, 4 thứ cấp | Tài liệu `10-thiet-bi-ngoai-mo-dun.md` trước ghi uk 4–6 %. Theo phiên firmware: uk sơ–thứ 4 % trên 63 kVA, giữa hai thứ cấp ≥ 1,5 lần, điện kháng rò phía sơ cấp ≤ 25 % | **Cập nhật yêu cầu đặt biến áp** theo số của firmware (đã ghi vào tài liệu 10). Chưa có nhà chế tạo xác nhận làm được |
| 2 | Bus quá độ 1058–1142 V | Bảo vệ cứng cắt ở 620 V mỗi nửa (1240 V); tụ bus 800 V mỗi nửa; van 1200 V | **Đủ** cho mô-đun AC→DC. Là ràng buộc cho tầng DC/DC (chưa thiết kế) |
| 3 | Đo áp bus lệch ≤ 0,3 % giữa các mô-đun | Chuỗi điện trở 0,1 % 25 ppm/K (trôi 40 K ≈ 0,1 %) + khuếch đại cách ly | **Cần hiệu chuẩn xuất xưởng**; sai số khuếch đại cách ly chưa đọc datasheet. Điểm đo chuẩn: xem mục f bên dưới |
| 4 | Cảm biến áp cổng DC đo được bus chung khi K3/K4 mở | Dây đo lấy ở phía cổng ra J2 (sau K3/K4), qua cầu chì FS7/FS8 | **Đạt** |
| 5 | `ff_a` 0,01 | Đã chạy `sim_afe.py` ở 3 trường hợp biến áp: ổn định, đỉnh dòng 145 / 149 / 161 A | **Đạt trên mô phỏng**; mặc định trong file mô phỏng vẫn 0,05 |
| 6a | Mang cả P và Q, đỉnh 135 A (≈ 95 A hiệu dụng) | Cuộn cảm 100 A; contactor K1 115 A; cầu chì 125 A; cáp 35 mm² | **Sát**: cuộn cảm còn 5 %, cầu chì 125 A ở 45 °C phải giảm định mức (hệ số chưa tra). Nhiệt mới tính ở 85 A — **chưa tính lại ở 95 A** |
| 6b | Lưới 60 Hz / 480 V | Mô-đun luôn nối thứ cấp 400 V của biến áp cách ly, nên điện áp lưới từng nước chỉ đổi **cuộn sơ cấp biến áp**. 60 Hz: dòng qua tụ lọc tăng 20 % | **Mô-đun không phải đổi**; biến áp đặt theo từng thị trường. Chống sét và áp-tô-mát phía sơ cấp chọn theo lưới. Chưa mô phỏng ở 60 Hz |
| 6c | Chạy độc lập tạo lưới / nguồn cho motor | Ba dây, không có trung tính; bộ lọc là loại nối lưới; nguồn phụ lấy từ lưới nên không tự khởi động khi mất lưới | **Chưa hỗ trợ.** Tạo lưới 3 dây qua biến áp có thể làm được nếu thêm nguồn phụ lấy từ bus DC. Nguồn cho motor biến tần cần bộ lọc khác — nên là sản phẩm riêng. **Cần anh Hoài quyết có đưa vào phạm vi không** |
| 7 | Nguồn phụ khi lưới sụt | Nguồn 24 V 240 W lấy 230 V phía sơ cấp biến áp; ±15 V, 15 V driver, cuộn hút contactor đều từ 24 V này. Thời gian giữ của nguồn cỡ 20 ms (theo trí nhớ) | **Không đủ** cho vượt sụt áp vài trăm ms. Đề xuất: thêm mô-đun đệm 24 V (tụ) trên ray DIN, hoặc nguồn phụ thứ hai lấy từ bus DC. Chưa chọn mã |
| 8 | Lưu tham số trong flash của chip | Không cần linh kiện | **Đạt** |
| 9 | Bốn lỗi phần cứng firmware báo | Xem bảng dưới | 2 đã sửa, 2 còn mở |
| 10 | Chân đã thống nhất | Khớp `1-schematic/so-do-chan-mcu.csv` | **Đạt** |

## Điểm 9 — bốn lỗi phần cứng

| Lỗi | Xử lý |
|---|---|
| Mạch đo dòng cho 0,864 V + 2,381 mV/A, lệch với ngưỡng bộ so sánh (giả định 1,65 V + 2,5 mV/A) → bảo vệ quá dòng luôn tác động | **Đã sửa 13/12.** Nguyên nhân: điện trở dời mức 10 k nối lên 1,65 V. Nay là 11 k nối lên 3,3 V tương tự, bằng tổng 1 k + 10 k phía cảm biến → 1,65 V + 2,5 mV/A, khớp ngưỡng ±190 A. Áp dụng cho cả 4 kênh dòng |
| Các đường báo lỗi không về vi điều khiển | **Đã sửa 13/12.** Nối thêm 6 đường về chân vào: quá dòng PD2, quá áp PD3, lỗi driver pha A/B/C PD4/PD5/PD6, trạng thái chốt PD7. Firmware cần thêm phần đọc |
| Nguồn 15 V / 24 V không giám sát | **Chưa sửa.** Đề xuất hai cầu chia về hai kênh ADC còn trống (PA2, PA3) |
| Hệ số khuếch đại bộ cách ly đo áp chưa ghi | **Chưa chốt** vì chưa chọn mã. Ứng viên TI AMC1411 có hệ số 1 (theo trí nhớ) — khớp giả định của firmware |

## Mục e, f của phiên firmware

- **e) Dải bus 1058–1142 V:** trong giới hạn phần cứng (xem điểm 2).
- **f) Điểm đo chuẩn để hiệu chuẩn áp bus:** dùng cầu đấu ra DC J2 với K3/K4 đóng và không tải, đo bằng đồng hồ chuẩn có que cao áp, tại hai mức (khoảng 600 V và 1100 V) để tách sai số điểm 0 và hệ số. Bốn mô-đun chung bus nên hiệu chuẩn cùng lúc trên cùng một điện áp. Bo đo áp chưa có điểm đo riêng cho DC+ / điểm giữa / DC−; nên thêm ở lần sửa bo sau.
