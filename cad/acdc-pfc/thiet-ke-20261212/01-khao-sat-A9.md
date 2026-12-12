# 01 — Khảo sát bo AC/DC của tủ A9: đã thấy / suy luận / chưa biết

Nguồn: ảnh chụp trong `A9-KHAO-SAT-TONG-HOP\_board-photos\AC-DC`, báo cáo `A9-PM-02-acdc.md`, và bảng chuỗi giao diện trong firmware bộ điều khiển (`interface_CAN_EN.txt`, phần DCAC).
Mục đích: **chỉ để hiểu kiến trúc và tính năng**. Thiết kế Red-Blue ở các tài liệu sau là tự tính, tự vẽ; không chép mạch, layout, mã hay mã linh kiện riêng của hãng.

> Lưu ý kiểm chéo: báo cáo do DeepSeek viết ghi mô-đun IGBT là "nửa cầu". Sơ đồ in trên vỏ mô-đun trong ảnh cho thấy 4 IGBT nối tiếp + 2 diode kẹp, tức là **một nhánh NPC 3 mức**. Kết luận trong bảng dưới theo ảnh, không theo báo cáo.

| Khối | Đã thấy trên ảnh / firmware | Suy luận (chưa đo) | Chưa biết |
|---|---|---|---|
| Cấu trúc lực | Mỗi pha 1 mô-đun IGBT 1200 V/200 A; sơ đồ in trên vỏ: 4 IGBT nối tiếp, 2 diode kẹp về một cực giữa, có NTC. 3 mô-đun trên một tản nhiệt, 3 quạt. Bo tụ có 3 cực +BUS / N / −BUS | Chỉnh lưu tích cực 3 pha **3 mức NPC kiểu I**, hai chiều, bus tách đôi có điểm giữa | Tần số đóng cắt, dead-time |
| Lọc lưới | Bo cuộn cảm 14 lõi xuyến; 3 tụ MKP 20 µF/500 VAC; cặp tụ X màu kem ở mỗi pha | Lọc LCL (cuộn phía cầu + tụ + cuộn phía lưới), có cuộn lọc nhiễu đồng pha | Trị số điện cảm, cách chia 14 lõi cho các cuộn |
| Soft start AC | Rơ-le lớn theo cặp ở mỗi pha, rơ-le nhỏ ở mỗi pha. Firmware có trạng thái "AC soft-start relay open/close" | Rơ-le nhỏ + điện trở nạp trước, sau đó rơ-le chính nối tắt | Cách đấu chính xác, trị số điện trở |
| Soft start DC | Rơ-le nhỏ gần cực +BUS/−BUS; 2 điện trở công suất 150 Ω/60 W gắn khung. Firmware có "DC soft start vol", "DC soft start failed", tùy chọn "DC soft-start mode" | Nạp trước giữa bus của mô-đun và thanh cái DC chung qua điện trở; hai điện trở 150 Ω là nạp/xả | Điện trở nào làm việc gì |
| Tụ bus | 24 tụ điện phân 1200 µF/350 V, có điện trở cân bằng | 2 tụ nối tiếp mỗi nửa bus → 4 nối tiếp × 6 song song ≈ 1800 µF toàn bus | Dòng gợn định mức của tụ |
| Điện áp bus | Firmware cho đặt "DC voltage setting", hiển thị "DC-busbar vol", "Minus busbar vol"; thực tế đo ~1100 V | Bus cao vì tầng DC/DC kiểu hạ áp cần bus > điện áp pack (tới 1000 V) | Dải đặt thực tế |
| Đo dòng | 3 cảm biến Hall trên bo lực; firmware hiển thị dòng cuộn cảm A/B/C và "DC-busbar cur" | Có thêm Hall phía DC | Tổng số Hall (báo cáo ghi 6, ảnh chỉ thấy 3) |
| Đo áp | Chuỗi điện trở, chuỗi diode trên bo lực | Phân áp điện trở cho áp lưới và hai nửa bus | Cách cách ly |
| Driver cổng | Mỗi pha 1 bo driver 4 kênh (Q1–Q4), mỗi bo 2 biến áp nhỏ, 4 đường nguồn riêng | Nguồn cách ly riêng cho từng kênh | IC driver, có DESAT hay không |
| Nguồn phụ | Biến áp flyback trên bo lực | Lấy từ bus DC và/hoặc lưới | Sơ đồ, công suất |
| Điều khiển | 2 IC lớn dán nhãn che, thạch anh 20 MHz. Firmware hiển thị "Versions-DSP" và "Versions-CPLD" | DSP + CPLD (CPLD lo khóa xung/bảo vệ nhanh) | Mã IC |
| Truyền thông | Bộ điều khiển trạm đọc/ghi thông số AC/DC qua CAN (theo tên file giao diện) | CAN cách ly | Tốc độ, khung tin |
| Bảo vệ | Cầu chì AC 3 cái (160 A), cầu chì DC 2 cái (200 A/750 V). Firmware: quá áp/thấp áp lưới 10/20/30 %, lệch tần 1–5 Hz, quá dòng bus, quá nhiệt IGBT, soft start lỗi, lưới mất cân bằng | Có bảo vệ cứng bằng CPLD | Ngưỡng, thời gian tác động |
| Cấu hình | Firmware: công suất mô-đun 25/40 kW, tủ 25…160 kW, ghép song song 1–5 mô-đun, chế độ chạy/già hóa, khởi động tay/tự động | Mô-đun 40 kW ghép song song thành tủ | Nhãn máy thật |

## Những gì thiết kế Red-Blue lấy từ khảo sát (ở mức ý tưởng)

1. Kiến trúc 3 mức NPC với bus tách đôi ~1100 V.
2. Chuỗi khởi động: nạp AC qua điện trở → đóng tiếp điểm chính → nâng bus → nạp DC qua điện trở → đóng contactor DC.
3. Danh sách bảo vệ và thông số cấu hình nên có.
4. Chia bo: bo lực, bo tụ, bo driver theo pha, bo điều khiển.

Mọi trị số linh kiện, sơ đồ mạch, thuật toán và bố trí bo trong các tài liệu sau đều do Red-Blue tự tính.
