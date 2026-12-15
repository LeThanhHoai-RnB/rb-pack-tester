# 00 — Yêu cầu thiết kế mô-đun AC→DC Red-Blue

> Bản yêu cầu do phiên thiết kế soạn để làm mốc. Những dòng đánh dấu **(anh Hoài chốt)** là quyết định đã có; các dòng còn lại là đề xuất, cần anh Hoài và kỹ sư điện tử công suất xác nhận.

| # | Hạng mục | Yêu cầu | Trạng thái |
|---|---|---|---|
| 1 | Công suất mỗi mô-đun | 50 kW liên tục, hai chiều | **Anh Hoài chốt 12/12/2026** |
| 1b | Điện áp pack cao nhất cần sạc | **Dưới 800 V** | **Anh Hoài, 13/12/2026** ("Dưới 800 V"). Thay cho giả định cũ "pack tới khoảng 1000 V" trong tài liệu 02 |
| 2 | Điện áp bus DC | **880 V, tách đôi ±440 V**; quá áp phần mềm 950 V, quá áp cứng 488 V mỗi nửa (977 V) | **Anh Hoài chốt 13/12/2026** ("Bus 880 V"), thay cho 1100 V chốt ngày 12/12. Lý do: pack cao nhất dưới 800 V (mục 1b) và dùng contactor TE ECK100B 1000 V có sẵn trong kho. Phương án: hồ sơ 15, bổ sung (6) |
| 3 | Lưới | 3 pha 380/400 V, 3P + PE | Đề xuất |
| 4 | Dải áp lưới làm việc | −10 % … +10 % (342–440 V) đủ công suất; ngoài dải thì ngắt theo mức đặt 10/20/30 % | Đề xuất |
| 5 | Tần số lưới | 50 Hz; ngắt khi lệch quá mức đặt 1–5 Hz | Đề xuất |
| 6 | Hệ số công suất | ≥ 0,99 từ 25 % tải trở lên | Đề xuất; mô phỏng đạt |
| 7 | Méo dòng (THD) | ≤ 5 % ở tải định mức, ≤ 8 % ở 25 % tải | Đề xuất; mô phỏng đạt |
| 8 | Hiệu suất ở 50 kW | ≥ 97 % cho riêng mô-đun AC/DC | Đề xuất; ước tính ~96,6 %, **chưa đạt chắc chắn**. Tính cả biến áp cách ly thì còn khoảng 94,5–95 % |
| 9 | Gợn áp bus | ≤ 1 % | Đề xuất; mô phỏng đạt |
| 10 | Đáp ứng bước tải 0 ↔ 50 kW và đảo chiều | bus trong 840–920 V (trước 13/12: 1050–1150 V ở bus 1100 V) | Đề xuất; mô phỏng đạt khi có bù tải |
| 10b | Dốc công suất | Lệnh công suất của tầng DC/DC đổi không nhanh hơn **10 MW/s** (đảo chiều 100 kW trong ≥ 10 ms) | **Anh Hoài chốt 12/12/2026**; mô phỏng: đỉnh dòng xấu nhất giảm từ 182 A xuống 127 A |
| 10c | Bù tải (feed-forward công suất) | Bù tải là **bắt buộc**. Nguồn tín hiệu (theo firmware, 13/12): cảm biến Hall DC của chính mô-đun (Idc × Vbus), không phải bản tin từ tầng DC/DC. Mất bù tải = Hall DC hỏng/lệch (lệch > 10 kW so với công suất lưới trong **50 ms** — anh Hoài quyết 13/12: "đổi sang 50 ms"; trước là 300 ms) → firmware báo FfLost và SlewLimit = **1 MW/s** trên CAN (anh Hoài đồng ý 13/12; trước ghi 2,5 MW/s — cả hai mô hình cho thấy 2,5 MW/s vẫn ngắt quá áp khi có droop) (0x700 + địa chỉ); **tầng DC/DC phải đọc SlewLimit và tự hạ dốc xuống 1 MW/s**, bộ AC→DC không tự giới hạn được dốc tải. **Ràng buộc cho tầng DC/DC — anh Hoài duyệt 13/12 ("duyệt"):** (1) phản ứng với FfLost trong khoảng 20 ms; (2) lấy SlewLimit nhỏ nhất trong các mô-đun chung bus. **Rủi ro còn lại:** Hall DC kẹt giá trị cuối không phát hiện được bằng cách này (mô phỏng: cả 4 mô-đun cắt quá áp); cần nguồn đối chiếu thứ hai, ví dụ công suất tầng DC/DC báo qua CAN — chưa thiết kế | **Anh Hoài chốt 13/12/2026** ("Đồng ý" với phương án 1). Mô phỏng ở bus 880 V: có bù tải 852–895 V; mất bù tải + 10 MW/s vọt 951 V (vượt ngưỡng 950 V); mất bù tải + 2,5 MW/s: 826–927 V |
| 11 | Nhiệt độ môi trường | 0–45 °C đủ công suất, gió cưỡng bức | Đề xuất |
| 12 | Độ cao lắp đặt | ≤ 2000 m | Đề xuất |
| 13 | Ghép song song | 1–4 mô-đun trên bus DC chung (50–200 kW) | Đề xuất; **chưa thiết kế chia dòng và chưa mô phỏng** |
| 14 | Khởi động | Nạp AC qua điện trở, nâng bus có dốc, nạp DC qua điện trở khi bus chung đã có điện | Đã thiết kế |
| 15 | Xả tụ | Dưới 60 V trong ≤ 5 s khi dừng (xả chủ động). Khi mất nguồn điều khiển: xả thụ động ≤ 10 phút, có đèn báo "bus còn điện" lấy điện từ chính bus và nhãn cảnh báo. *(Sửa 13/12/2026, anh Hoài chọn phương án A của hồ sơ 29 cho mẫu thử; trước ghi ≤ 5 s cho cả hai trường hợp. Phương án B — tự xả khi mất nguồn — phải quyết trước khi làm loạt.)* | Xả chủ động: đã thiết kế (3,0 s; 4,0 s xấu nhất). Xả thụ động: khoảng 7 phút (tính tay). Đèn báo: đã có trên bo P1, **chưa thử độ sáng ở 60 V** |
| 16 | Bảo vệ cứng | Quá dòng, quá áp từng nửa bus, DESAT, quá nhiệt, E-STOP cắt nguồn cuộn contactor | Đã thiết kế |
| 17 | Bảo vệ lưới | Quá/thấp áp, quá/thấp tần, mất pha, mất cân bằng, chống tách đảo khi trả lưới | Phần cứng có; firmware chưa viết |
| 18 | Cách ly với pack | **Biến áp cách ly 50 Hz 3 pha phía lưới**; tầng DC/DC phía sau là loại hạ áp không cách ly | **Anh Hoài chốt 12/12/2026** (thông số biến áp: tài liệu 02, mục 4) |
| 18b | Ghép 4 kênh | **4 mô-đun 50 kW, mỗi mô-đun một cuộn thứ cấp biến áp riêng, bus DC nối chung (880 V từ 13/12; lúc chốt là 1100 V); 4 pack nối điện với nhau, không cách ly giữa các pack** | **Anh Hoài chốt 13/12/2026** ("Chấp nhận 4 pack nối điện với nhau"). Hệ quả và các điểm chưa quyết: tài liệu 02, mục 4 |
| 19 | Truyền thông | CAN-FD cách ly tới bộ điều khiển trạm | Đã thiết kế phần cứng |
| 20 | Tiêu chuẩn tham chiếu | IEC 62477-1 (an toàn bộ biến đổi), IEC 60664-1 (cách điện), IEC 61000-6-2/-6-4 (EMC công nghiệp), IEC 61000-3-12 (hài), IEC 60204-1 (dừng khẩn) | Đề xuất; chưa đối chiếu từng điều khoản |
| 21 | Vỏ thiết bị | Vỏ kim loại nối đất, lắp trong tủ; chống chạm, khóa liên động cửa, nhãn cảnh báo thời gian xả | Có bản khái niệm 680 × 800 × 300 mm (`4-vo/06`); chưa có bản vẽ chế tạo |
