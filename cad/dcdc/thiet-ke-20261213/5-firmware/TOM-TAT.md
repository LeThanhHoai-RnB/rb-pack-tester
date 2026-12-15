# Phiên firmware DC→DC — tóm tắt

Ngày 13/12/2026, bản 2 (sau soát chéo lượt 2). Thư mục: `cad/dcdc/thiet-ke-20261213/5-firmware/`. **Chưa commit, chưa push.** Không sửa file nào ngoài thư mục này.

## Đã làm

1. Firmware C cho một kênh DC→DC ±150 A / 50 kW, mạch hai bộ hạ áp xếp chồng (phương án B đã chốt): lõi không phụ thuộc chip (`src/core/`) + lớp phần cứng STM32G474 (`src/hal_stm32g474/`, chân theo `1-phan-cung/giao-cho-firmware.md` bản 1 và bo C của AC→DC).
2. Bảng CAN đề xuất + DBC 4 kênh (`can/`).
3. Mô hình mạch chạy nguyên mã C trên máy tính (tụ, cuộn cảm, ngưỡng mạch cứng theo bản giao phần cứng; cuộn cảm có bão hoà), trạm giả, AC→DC giả; và kịch bản **ghép với firmware AC→DC thật**.
4. Sửa theo soát chéo lượt 2 (W-1…W-9, Q2-1…Q2-5) — bảng trả lời ở `TOM-TAT-FIRMWARE.md` mục 4.

## Kết quả

- Biên dịch máy tính và Arm: 0 cảnh báo (mã 25,8 kB).
- 46 / 46 test đạt + 2 kịch bản ghép AC→DC thật đạt. Chạy lại: `python test/run_all.py`; kết quả từng file ở `test/ket-qua/`.
- **Tất cả là mô phỏng. Chưa có gì chạy trên chip.**
- Nhánh song song (PAR) **không được chọn**: mã còn trong nguồn, không chỉnh, không chạy test.

## Điểm hở

| # | Điểm hở | Ai xử lý |
|---|---|---|
| 1 | Hai nửa bus lệch 47 V sau nạp mềm nếu tụ lệch ±5 %; ngưỡng 30 V không chịu được, mạch cứng 488 V / nửa chỉ dư ~5 V | phần cứng |
| 2 | Lọc áp bus 1 ms chỉ cho phần chung, và ngưỡng lệch nửa bus 60 V khi không dòng: hệ thống **tạm** chấp nhận, chờ phần cứng chạy lại mô phỏng ổn định | phần cứng |
| 3 | Pack tự ngắt ở 62 A / 760 V (F-27): firmware đã thêm phát hiện, áp ra còn vọt 831 V (trước 861 V); chưa có mạch cứng chặn quá áp đầu ra | phần cứng |
| 4 | Khoá liên động đầu nối không có chân riêng: rút đầu nối lúc đang chạy là contactor cắt có tải, firmware chỉ khoá xung sau đó ~2 ms. Watchdog ngoài không có trên bo (Q3-4) | phần cứng + anh Hoài |
| 5 | Mức giảm dòng khi đế > 75 °C / mất quạt: đang đặt tạm 50 % | phần cứng + cơ khí |
| 6 | Q3-2 (khoá xung quá 5 s thì mở contactor pack) và Q3-3 (150 A liên tục theo nhiệt): chờ anh Hoài quyết, firmware chưa làm | anh Hoài |
| 7 | H2: 4 kênh E-STOP cùng lúc mới chạy với mô hình hành vi của bus | cần mô hình 4 mô-đun AC→DC thật |
| 8 | Ghép song song vào một pack: mới thử logic chia điểm đặt + cảnh báo lệch | hệ thống |
| 9 | Đọc / ghi / lưu tham số qua CAN, hiệu chuẩn: chưa làm | firmware, sau khi duyệt bảng CAN |
| 10 | Lớp phần cứng chưa đối chiếu RM0440, chưa liên kết, chưa đo thời gian ngắt | firmware, khi có bo |

## Chờ anh Hoài duyệt (một bảng)

Cột **A là phương án đang cài và là đề xuất**; chọn khác thì chỉ đổi tham số (trừ dòng 1). Dốc công suất × (số Ready / 4) đã chốt (Q2-5), bỏ khỏi bảng.

| # | Việc cần chốt | A (đề xuất, đang cài) | B | C |
|---|---|---|---|---|
| 1 | Bố trí ID CAN của DC→DC | Chung đường CAN với AC→DC, ID = gốc AC→DC + 0x10 + địa chỉ kênh | Chung đường, dải ID riêng tách hẳn | Đường CAN riêng cho DC→DC |
| 2 | Mất lệnh trạm khi đang chạy | 200 ms → hạ dòng về 0 theo dốc rồi báo lỗi, mở rơ-le ở ~0 A | 100 ms, xử lý như A | 500 ms, xử lý như A |
| 3 | Quá dòng phần mềm ở định mức 150 A (mạch cứng ±200 A) | dòng pack 175 A / cuộn cảm 185 A | 165 A / 180 A (chặt hơn; đỉnh gợn bình thường đã 169 A, dễ cắt nhầm) | 185 A / 195 A (sát mạch cứng) |
| 4 | Quá áp pack so với VMax của trạm | +10 V cắt ngay; +3 V kéo dài 0,5 s thì hạ dốc rồi cắt | +5 V ngay; +2 V / 0,5 s | +20 V ngay; +5 V / 1 s |
| 5 | Áp bus: cắt và bóp dòng | cắt > 955 V và < 780 V (20 ms); bóp dòng xả 925 → 945 V, dòng sạc 830 → 800 V | cắt > 952 V và < 785 V; bóp như A | không bóp dòng, chỉ cắt |
| 6 | Dự trữ của dốc công suất | đặt 0,75 × giới hạn → đo được 7,7–9,0 MW/s | đặt đúng giới hạn → từng đo tới ~12,9 MW/s trong cửa sổ 1 ms | 0,5 × giới hạn (chậm hơn) |
| 7 | CV khi ghép song song nhiều kênh vào một pack | một kênh chủ CV, các kênh theo CC với ISet = dòng kênh chủ, trạm chép mỗi 20 ms | mọi kênh CV có độ dốc (droop) | dây đồng bộ riêng giữa các kênh |
| 8 | Lỗi cấm chạy lại (dính tiếp điểm, dòng không tắt) | chỉ hết khi tắt nguồn điều khiển | hết bằng lệnh riêng có mã của kỹ thuật viên qua CAN (chưa làm) | — |
| 9 | Lệch hai nửa bus khi không có dòng | cho tới 60 V (quá áp từng nửa vẫn cắt riêng) | giữ 30 V như phần cứng nêu (sẽ cắt nhầm lúc chờ nếu tụ lệch 5 %) | chờ phần cứng tăng lực cân bằng rồi mới chốt |

## Câu hỏi chờ trả lời

1. Anh Hoài: 9 dòng ở bảng trên.
2. Phiên phần cứng: điểm hở 1–5.
3. Phiên hệ thống: cửa sổ đo dốc công suất (firmware đang đo 2 ms). Ba chỗ làm khác đề nghị đã được phân xử (`0-he-thong/04-soat-cheo.md` mục 2.9).
