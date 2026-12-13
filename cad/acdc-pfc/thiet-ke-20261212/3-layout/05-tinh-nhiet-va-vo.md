# 05 — Tính tản nhiệt sơ bộ và tình trạng vỏ thiết bị

> Tính tay cấp một, dùng thông số bán dẫn **giả định**. Chưa mô phỏng nhiệt, chưa đo. Cần kỹ sư duyệt.

## 1. Trả lời ngắn ba câu hỏi review

| Câu hỏi | Trả lời |
|---|---|
| Tản nhiệt đã hợp lý chưa? | **Chưa khẳng định được.** Tính sơ bộ cho thấy làm được bằng gió cưỡng bức, nhưng biên hẹp: tản nhiệt phải đạt ≤ 0,03 K/W và nhiệt độ mối nối ước ~111 °C ở trường hợp xấu nhất. Chưa chọn tản nhiệt và quạt cụ thể. |
| Layout đã hợp lý chưa? | Bo P1 hợp lý về điện ở mức nháp (đường lực một chiều, mặt phẳng DC xếp chồng, tụ film sát mô-đun, DRC 0 lỗi theo luật cách điện). Từ 12/12/2026 cả 7 bo đã đi mạch và qua DRC (xem `04-layout-va-quy-tac.md` mục 2b). Chưa hoàn chỉnh: footprint là hình giữ chỗ, bề rộng dây chưa tính theo dòng, bo C đặt linh kiện tự động, chưa có lỗ đỡ giàn tụ. |
| Vỏ thiết bị đã thiết kế đúng chưa? | Đã có bản khái niệm ở `../4-vo/06-vo-thiet-bi.md` (680 × 800 × 300 mm, ~102 kg, 3D STEP). Chưa phải bản vẽ chế tạo; cần kỹ sư cơ khí duyệt. Bản bố trí phẳng 800 × 520 mm trong tài liệu 04 được thay bằng bố trí hai tầng này. |

## 2. Tổn hao cần tản

| Nguồn nhiệt | 50 kW, lưới 400 V | 50 kW, lưới thấp 342 V |
|---|---|---|
| 3 mô-đun NPC (lên tản nhiệt) | 1057 W | 1266 W |
| Cuộn cảm 300 µH (đồng + lõi, ước; gồm cả ~30–45 W của ba cuộn 50 µH đã bỏ 13/12/2026) | ~340 W | ~450 W |
| Tụ bus (ESR, ước) | ~150 W | ~200 W |
| Khác (Rd, cân bằng, nguồn phụ) | ~125 W | ~125 W |
| **Tổng trong vỏ** | **~1,7 kW** | **~2,0 kW** |

## 3. Nhiệt độ mối nối (trường hợp xấu: lưới thấp, môi trường 45 °C)

Chia tổn hao theo dòng trung bình/hiệu dụng qua từng van của mô phỏng (bảng 3, `ket-qua/bang-ket-qua.md`):

| Van nóng nhất | Tổn hao ước | Ghi chú |
|---|---|---|
| IGBT trong (chế độ nạp) hoặc IGBT ngoài (chế độ trả lưới) | ~93 W ở 400 V → **~112 W** ở 342 V | dẫn ~22 W + đóng cắt ~71 W |
| Diode ngoài / diode kẹp | ~45 W → ~54 W | dẫn + phục hồi ngược |

Chuỗi nhiệt, với trở nhiệt **giả định** điển hình cho chip 1200 V/150–200 A:

| Bước | Tính | Kết quả |
|---|---|---|
| Tản nhiệt | 45 °C + 1266 W × 0,03 K/W | 83 °C |
| IGBT: vỏ–tản 0,05 K/W + mối nối–vỏ 0,20 K/W | 83 + 112 × 0,25 | **Tj ≈ 111 °C** |
| Diode: 0,08 + 0,35 K/W | 83 + 54 × 0,43 | Tj ≈ 106 °C |
| Giới hạn thiết kế | 125 °C (chip chịu 150 °C) | dư ~14 K |

Nếu tản nhiệt chỉ đạt 0,04 K/W thì Tj ≈ 124 °C, hết biên. Vì vậy 0,03 K/W là yêu cầu cứng, hoặc phải giảm công suất khi lưới thấp và môi trường nóng (đã có NTC trong mô-đun để làm việc này).

## 4. Quạt và luồng gió

- Lưu lượng cần: 2,0 kW / (1,1 kg/m³ × 1005 J/kg·K × 12 K) ≈ 0,15 m³/s ≈ **320 CFM** thực tế qua máy.
- 3 quạt 120 × 38 mm loại áp cao cho khoảng 80–100 CFM mỗi quạt tại điểm làm việc, tổng 240–300 CFM: **thiếu nhẹ**. Đề xuất 4 quạt 120 × 38 mm, hoặc chấp nhận gió ra nóng hơn 15 K. Bản bố trí hiện vẽ 3 quạt; cần sửa khi chốt.
- Thứ tự trong luồng gió (đã chốt lại ở giai đoạn vỏ): quạt → cánh tản nhiệt → cuộn L1 → ra mặt sau; bán dẫn nhận gió mát nhất, cuộn L1 dùng cách điện cấp H. Giàn tụ bus nằm ngoài luồng gió nóng, có khe gió riêng; tụ điện phân mất nửa tuổi thọ mỗi 10 K nên không được nhận gió đã qua tản nhiệt.
- Tản nhiệt gợi ý: nhôm cánh dày, vùng đế ≥ 420 × 120 mm cho 3 mô-đun, cánh cao 60–80 mm, gió ≥ 5 m/s. Cần tra đường cong của nhà sản xuất tản nhiệt để xác nhận 0,03 K/W.

## 5. Vỏ thiết bị — yêu cầu tối thiểu cho người thiết kế cơ khí (chưa thiết kế)

1. Vỏ thép hoặc nhôm nối đất bảo vệ, mọi tấm rời có dây nối đất.
2. Che chắn chống chạm vào phần mang điện khi mở cửa tủ; cửa hoặc nắp có khóa liên động nối vào vòng E-STOP.
3. Khoảng cách qua không khí từ phần 1100 V tới vỏ: lấy theo mức cách điện cơ bản của tài liệu 04, chưa kiểm.
4. Nhãn cảnh báo điện áp cao và thời gian chờ xả tụ (xả chủ động 5 s; nếu mạch xả hỏng thì ~7 phút).
5. Lối gió vào/ra có lưới lọc, không để gió nóng quay vòng.
6. Đỡ cơ khí cho cuộn cảm (ước 15–25 kg mỗi cuộn L1) và giàn tụ; bo P1 không chịu lực của cuộn cảm.
7. Cổng lực AC và DC ở hai phía đối diện; cáp điều khiển vào ở phía riêng.
