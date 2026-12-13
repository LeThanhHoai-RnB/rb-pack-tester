# 00 — Yêu cầu thiết kế mô-đun AC→DC Red-Blue

> Bản yêu cầu do phiên thiết kế soạn để làm mốc. Những dòng đánh dấu **(anh Hoài chốt)** là quyết định đã có; các dòng còn lại là đề xuất, cần anh Hoài và kỹ sư điện tử công suất xác nhận.

| # | Hạng mục | Yêu cầu | Trạng thái |
|---|---|---|---|
| 1 | Công suất mỗi mô-đun | 50 kW liên tục, hai chiều | **Anh Hoài chốt 12/12/2026** |
| 2 | Điện áp bus DC | 1100 V, tách đôi ±550 V | **Anh Hoài chốt 12/12/2026** |
| 3 | Lưới | 3 pha 380/400 V, 3P + PE | Đề xuất |
| 4 | Dải áp lưới làm việc | −10 % … +10 % (342–440 V) đủ công suất; ngoài dải thì ngắt theo mức đặt 10/20/30 % | Đề xuất |
| 5 | Tần số lưới | 50 Hz; ngắt khi lệch quá mức đặt 1–5 Hz | Đề xuất |
| 6 | Hệ số công suất | ≥ 0,99 từ 25 % tải trở lên | Đề xuất; mô phỏng đạt |
| 7 | Méo dòng (THD) | ≤ 5 % ở tải định mức, ≤ 8 % ở 25 % tải | Đề xuất; mô phỏng đạt |
| 8 | Hiệu suất ở 50 kW | ≥ 97 % cho riêng mô-đun AC/DC | Đề xuất; ước tính ~96,6 %, **chưa đạt chắc chắn**. Tính cả biến áp cách ly thì còn khoảng 94,5–95 % |
| 9 | Gợn áp bus | ≤ 1 % | Đề xuất; mô phỏng đạt |
| 10 | Đáp ứng bước tải 0 ↔ 50 kW và đảo chiều | bus trong 1050–1150 V | Đề xuất; mô phỏng đạt khi có bù tải |
| 10b | Dốc công suất | Lệnh công suất của tầng DC/DC đổi không nhanh hơn **10 MW/s** (đảo chiều 100 kW trong ≥ 10 ms) | **Anh Hoài chốt 12/12/2026**; mô phỏng: đỉnh dòng xấu nhất giảm từ 182 A xuống 127 A |
| 11 | Nhiệt độ môi trường | 0–45 °C đủ công suất, gió cưỡng bức | Đề xuất |
| 12 | Độ cao lắp đặt | ≤ 2000 m | Đề xuất |
| 13 | Ghép song song | 1–4 mô-đun trên bus DC chung (50–200 kW) | Đề xuất; **chưa thiết kế chia dòng và chưa mô phỏng** |
| 14 | Khởi động | Nạp AC qua điện trở, nâng bus có dốc, nạp DC qua điện trở khi bus chung đã có điện | Đã thiết kế |
| 15 | Xả tụ | Dưới 60 V trong ≤ 5 s khi dừng hoặc mất nguồn điều khiển | Đã thiết kế (4,4 s) |
| 16 | Bảo vệ cứng | Quá dòng, quá áp từng nửa bus, DESAT, quá nhiệt, E-STOP cắt nguồn cuộn contactor | Đã thiết kế |
| 17 | Bảo vệ lưới | Quá/thấp áp, quá/thấp tần, mất pha, mất cân bằng, chống tách đảo khi trả lưới | Phần cứng có; firmware chưa viết |
| 18 | Cách ly với pack | **Biến áp cách ly 50 Hz 3 pha phía lưới**; tầng DC/DC phía sau là loại hạ áp không cách ly | **Anh Hoài chốt 12/12/2026** (thông số biến áp: tài liệu 02, mục 4) |
| 18b | Ghép 4 kênh | **4 mô-đun 50 kW, mỗi mô-đun một cuộn thứ cấp biến áp riêng, bus DC 1100 V nối chung; 4 pack nối điện với nhau, không cách ly giữa các pack** | **Anh Hoài chốt 13/12/2026** ("Chấp nhận 4 pack nối điện với nhau"). Hệ quả và các điểm chưa quyết: tài liệu 02, mục 4 |
| 19 | Truyền thông | CAN-FD cách ly tới bộ điều khiển trạm | Đã thiết kế phần cứng |
| 20 | Tiêu chuẩn tham chiếu | IEC 62477-1 (an toàn bộ biến đổi), IEC 60664-1 (cách điện), IEC 61000-6-2/-6-4 (EMC công nghiệp), IEC 61000-3-12 (hài), IEC 60204-1 (dừng khẩn) | Đề xuất; chưa đối chiếu từng điều khoản |
| 21 | Vỏ thiết bị | Vỏ kim loại nối đất, lắp trong tủ; chống chạm, khóa liên động cửa, nhãn cảnh báo thời gian xả | Có bản khái niệm 680 × 800 × 300 mm (`4-vo/06`); chưa có bản vẽ chế tạo |
