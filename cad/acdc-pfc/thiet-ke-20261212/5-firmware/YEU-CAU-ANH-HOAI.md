# Yêu cầu và quyết định của anh Hoài cho bộ AC→DC (ghi ngày 13/12/2026)

File này ghi lại **lời anh Hoài** về firmware bo AC→DC và các quyết định đã chốt trong ngày 13/12/2026, để phiên A9 đưa lên git và phiên thiết kế phần cứng đối chiếu. Trạng thái firmware chi tiết: `TOM-TAT-FIRMWARE.md`.

## 1. Năm nhóm yêu cầu (nguyên văn)

> Firware bo AC to DC da có các phần bên dưới chưa?
> 1. Kết nối với main controller để nhận thông tin yêu cầu và phản hồi trạng thái.
> 2. Các setup để có thể chạy được trên nhiều ứng dụng khác nhau: PCS, Charger, Power supply for Motor, Inverter for Solar,...
> 3. Hoạt động và đồng bộ với các module khác đang chạy song song hoặc nói tiếp với module DC to DC.
> 4. Hoạt động và đồng bộ với lưới điện, có đáp ứng được các tiêu chuẩn khác nhau của lưới điện không? Việt Nam, EU, US, Canada,...
> 5. others ban tự thêm cho tôi.

Chỉ đạo tiếp theo: "làm cà hai theo tuần tự" (lưu tham số + hiệu chuẩn trước, rồi điều khiển P/Q cho PCS) và "các lưu ý của tôi yêu cầu phải được gửi cho A9 đưa lên GIT và đồng bộ với agent thiết kế phần cứng."

## 2. Trạng thái firmware so với từng yêu cầu (cập nhật cuối ngày 13/12/2026, trên mô hình, chưa chạy trên chip)

| # | Yêu cầu | Đã có | Chưa có |
|---|---|---|---|
| 1 | Kết nối bộ điều khiển chính | CAN 500 kbit/s: lệnh chạy/dừng, xoá lỗi, chiều công suất, áp bus đặt, giới hạn công suất; phản hồi trạng thái, lỗi, số đo, công suất khả dụng; giám sát mất liên lạc; file DBC | Cập nhật firmware qua CAN, đọc nhật ký sự cố, CAN-FD. (Đọc / ghi / lưu tham số qua CAN: **đã có**, mục 12 của TOM-TAT-FIRMWARE.md) |
| 2 | Nhiều ứng dụng | Bộ sạc / trạm test pack (giữ bus DC, hai chiều) | Inverter solar (cần thêm chức năng hỗ trợ lưới), chạy độc lập tạo lưới, nguồn cho motor (firmware khác hẳn). (PCS bám lưới nhận lệnh P/Q và chọn ứng dụng bằng tham số lưu trong chip: **đã có**, mục 13) |
| 3 | Song song / ghép DC/DC | Chia tải tự động 4 mô-đun chung bus DC, vào bus đang mang tải, mất một mô-đun; cờ sẵn sàng và công suất khả dụng cho DC/DC | Đồng bộ sóng mang, cân bằng chia tải qua CAN, DC/DC báo trước công suất, chống tách đảo nhiều mô-đun |
| 4 | Lưới và tiêu chuẩn | Khoá pha, bảo vệ áp / tần số / mất pha / tốc độ đổi tần số, chống tách đảo | Vượt qua sụt áp, tự điều chỉnh Q theo điện áp, giảm công suất theo tần số / điện áp, tự đóng lại, bộ ngưỡng dựng sẵn theo từng nước; chưa thử theo tiêu chuẩn nào. (Lệnh Q từ trạm, và đổi định mức 50/60 Hz, 380–480 V, ngưỡng bảo vệ lưới bằng tham số: **đã có**; 60 Hz chưa chạy vòng kín) |
| 5 | Khác | Giảm công suất theo nhiệt, điều khiển quạt, trình tự nạp mềm / xả, nhật ký lỗi trong RAM | Chạy trên chip (kể cả hàm ghi flash), lưới mất cân bằng, tự kiểm rơ-le, đo tốc độ quạt, giám sát cách điện (thiết bị ngoài) |

## 3. Quyết định đã chốt trong ngày 13/12/2026

| Quyết định | Nội dung |
|---|---|
| Cách ly | Biến áp 50 Hz ở đầu vào lưới |
| Số kênh | 4 kênh AC→DC, **đầu ra DC nối chung một bus**; chấp nhận 4 pack nối điện với nhau |
| Biến áp | **Một máy 250 kVA, 4 cuộn thứ cấp riêng, mỗi cuộn 63 kVA**; chấp nhận hỏng biến áp thì dừng cả 4 kênh và là hàng đặt riêng |
| Chia tải | Thêm chia tải vào firmware (droop 22 V ở 50 kW) |
| Chống tách đảo | 14 A/Hz, giới hạn ±30 A |
| Bộ lọc bù áp lưới | `ff_a` 0,05 → 0,01 (để chịu được biến áp lõi chung) |
| Thứ tự làm tiếp | Lưu tham số + hiệu chuẩn, sau đó điều khiển P/Q cho PCS |

## 4. Việc phiên thiết kế phần cứng cần đối chiếu

Đây là hệ quả phần cứng của các yêu cầu trên, do phiên firmware nêu; phiên thiết kế quyết định cách làm.

1. **Biến áp lõi chung:** điện áp ngắn mạch sơ cấp–thứ cấp 4 % trên 63 kVA; giữa hai thứ cấp bất kỳ ≥ 1,5 lần giá trị đó (ứng với không quá 25 % điện kháng rò ở sơ cấp). Từ 50 % trở lên firmware hết độ dư ở lưới 342 V (mục 11.2 của `TOM-TAT-FIRMWARE.md`).
2. **Dải áp bus DC:** quá độ 1 058–1 142 V với 4 mô-đun và biến áp lõi chung; tầng DC/DC phải chạy được trong dải này.
3. **Đo áp bus:** sai lệch giữa các mô-đun ≤ 0,3 % sau hiệu chuẩn. Cần điểm đo chuẩn và quy trình hiệu chuẩn khi xuất xưởng; linh kiện mạch đo nên chọn loại trôi nhiệt thấp.
4. **Cảm biến áp cổng DC** phải đo được bus chung khi K3/K4 còn mở.
5. **`ff_a` 0,01:** kiểm lại trong `sim_afe.py`.
6. **Nhiều ứng dụng (yêu cầu 2):**
   - PCS / solar cần phát công suất phản kháng: kiểm dòng định mức của cuộn cảm, cầu chì, contactor khi mang cả P và Q (firmware giới hạn dòng đỉnh 135 A).
   - Lưới 60 Hz / 480 V (Mỹ, Canada): kiểm điện áp chịu đựng và tỉ số của mạch đo áp lưới, tụ lọc, biến áp.
   - Chạy độc lập tạo lưới và nguồn cho motor: cần phiên thiết kế cho biết phần cứng có định hỗ trợ không (bộ lọc đầu ra, dây trung tính, nguồn phụ khi không có lưới).
7. **Tiêu chuẩn lưới (yêu cầu 4):** vượt qua sụt áp đòi nguồn phụ 15 V / 24 V và cuộn hút contactor giữ được khi lưới sụt sâu trong vài trăm ms; cần biết nguồn phụ lấy từ đâu.
8. **Lưu tham số:** dùng flash trong của STM32G474, không cần thêm linh kiện. Nếu muốn nhật ký sự cố dài hạn thì cần thêm bộ nhớ ngoài (chưa yêu cầu).
9. **Lỗi phần cứng đã báo trước đó, chưa xử lý:** thang đo dòng không khớp ngưỡng so sánh quá dòng, đường báo lỗi chưa nối về chip, nguồn 15 / 24 V chưa giám sát, hệ số khuếch đại bộ cách ly chưa ghi. **Cập nhật cuối ngày 13/12/2026:** phiên thiết kế đã sửa thang đo dòng và nối 6 đường báo lỗi về chip (PD2–PD7), firmware đã đọc; còn lại giám sát nguồn 15 / 24 V.
10. **Chân đã thống nhất:** VDCN PE10 (ADC5 kênh 14), VOUT PE11 (kênh 15), NTC1 PE12 (kênh 16), NTC2 PE8 (kênh 6), NTC3 PE9 (ADC3 kênh 2), đo tốc độ quạt PB5, cổng gỡ lỗi PC10 / PC11.
