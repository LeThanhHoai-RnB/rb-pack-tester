# 29 — Yêu cầu 15: xả bus khi mất nguồn điều khiển (cần anh Hoài chọn)

Bản nháp 13/12/2026. Chưa ai duyệt. Các con số về linh kiện chưa chọn mã là ước lượng.

## Vấn đề

Yêu cầu 15 ghi: bus về dưới 60 V trong ≤ 5 s **khi dừng hoặc mất nguồn điều khiển**. Vế "khi dừng" đạt (3,0 s danh định, 4,0 s xấu nhất với 750 Ω). Vế "mất nguồn điều khiển" **không đạt**: contactor xả K6 là loại thường mở, mất 24 V thì nó nhả, bus chỉ còn xả qua điện trở cân bằng, khoảng 7 phút mới về dưới 60 V.

K6 được đổi sang thường mở ở hồ sơ 15 vì không tìm được tiếp điểm thường đóng chịu được 1000 V DC mà cắt được dòng xả mỗi lần khởi động.

## Phương án

| | Phương án | Thêm phần cứng | Được | Mất |
|---|---|---|---|---|
| **A** | Giữ nguyên; sửa câu chữ yêu cầu 15 thành "≤ 5 s khi dừng; khi mất nguồn điều khiển: xả thụ động ≤ 10 phút"; thêm đèn báo "bus còn điện" lấy điện từ chính bus, nhãn cảnh báo chờ 10 phút, và khóa nắp bằng vít cần dụng cụ | Đèn báo cao áp (vài điện trở + LED hoặc đèn neon), nhãn | Không đổi mạch lực; làm được ngay | Sau sự cố mất 24 V, người bảo trì phải chờ; an toàn dựa vào quy trình và đèn báo |
| **B** | Thêm tụ dự trữ cho cuộn K6 và mạch tự đóng K6 khi 24 V mất (mạch tương tự độc lập với vi điều khiển) | Tụ khoảng 0,15–0,3 F / 24 V (ước cho cuộn 4 W giữ 6 s, **chưa có số cuộn ECK100B**), diode chặn, mạch phát hiện mất nguồn, khóa liên động "chỉ đóng khi K1, K3, K4 đã nhả" | Đạt đúng yêu cầu 15 như đang viết | Thêm mạch trên bo C (phải đi dây lại), thêm một đường có thể đóng K6 ngoài ý muốn: cần phân tích lỗi |
| **C** | Nhánh xả thường đóng bằng linh kiện bán dẫn thường dẫn (ví dụ MOSFET SiC được kéo cổng bằng chính điện áp bus, vi điều khiển chủ động tắt khi chạy) | Mạch bán dẫn 1200–1700 V + điện trở xả riêng | Xả không cần nguồn phụ, không có tiếp điểm cơ | Thiết kế mới hoàn toàn, tổn hao và độ tin cậy phải chứng minh; lâu nhất |
| **D** | Giảm điện trở cân bằng để xả thụ động nhanh hơn | Không | Đơn giản | Muốn về 60 V trong 60 s cần khoảng 14 kΩ tổng, tốn khoảng 55 W liên tục; 5 s thì không khả thi |

## Đề xuất

**A cho mẫu thử đầu tiên, và ghi B là việc phải quyết trước khi làm loạt.** Lý do: mẫu thử chạy trong phòng thí nghiệm có người hiểu thiết bị, rủi ro còn lại (bus mang điện vài phút sau khi mất 24 V) kiểm soát được bằng đèn báo và quy trình. B đúng yêu cầu hơn nhưng thêm một đường đóng K6 độc lập, cần kỹ sư phân tích lỗi trước khi đưa vào; làm vội dễ tạo rủi ro mới (đóng K6 khi K3/K4 còn dính sẽ xả pack qua điện trở).

Nếu anh chọn A: tôi sửa câu chữ yêu cầu 15, thêm mạch đèn báo vào schematic (trên bo P1 hoặc bo S, sẽ trình vị trí) và thêm nhãn vào tài liệu lắp ráp.

## Quyết định (13/12/2026)

Anh Hoài chọn **A** cho mẫu thử (nguyên văn: "Chọn A"). B vẫn là việc phải quyết trước khi làm loạt.

Đã làm:
- Sửa câu chữ yêu cầu 15 trong `00-yeu-cau.md`.
- **Đèn báo trên bo P1:** chuỗi 6 × 120 kΩ (2512, 1 W) + LED đỏ + zener 5,1 V song song ngược, nối thẳng giữa DCP và DCN tại chân giắc X7, không qua cầu chì, không cần nguồn phụ. Ký hiệu RL1–RL6, DL1, DZ1. Dòng 1,2 mA ở 880 V (0,18 W và 147 V mỗi điện trở), khoảng 80 µA ở 60 V. Bo P1 kiểm luật 0 vi phạm, 0 chân hở; đã xuất lại file sản xuất.
- **Lỗ nhìn Ø12** trên sàn khoang điều khiển (GC-03) ngay trên LED; dời 3 cầu chì dây đo FS4–FS6 ra sau 66 mm để không che. Mô hình 3D 0 va chạm.
- Nhãn cảnh báo: tài liệu 21 mục 9.

Chưa kiểm:
- LED có còn nhìn thấy ở 80 µA hay không: **chưa thử**, phải thử trên mẫu với đúng mã LED. Nếu không đủ sáng thì đổi sang mạch nháy (tụ + linh kiện ngưỡng).
- Đèn tắt không chứng minh an toàn (LED hỏng, điện trở đứt): nhãn yêu cầu đo trước khi chạm.
- Tổn hao thêm 1,1 W liên tục; dòng rò thêm 1,2 mA làm xả thụ động nhanh hơn không đáng kể.
