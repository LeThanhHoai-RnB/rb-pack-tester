# 08 — Thanh cái (bản sơ bộ)

Bản nháp 13/12/2026. **Chỉ là chọn tiết diện và chọn chỗ dùng thanh cái; chưa có bản vẽ gia công.** Kích thước contactor, cầu chì, cầu đấu trong mô hình 3D đều là khối giữ chỗ, nên vẽ chi tiết thanh cái lúc này sẽ sai. Bản vẽ gia công chỉ làm được sau khi chốt mã linh kiện thật. Cần kỹ sư điện và kỹ sư cơ khí duyệt.

## 1. Kết luận

- Dùng thanh cái ở **7 đoạn ngắn, thẳng, bắt bu-lông hai đầu**: 3 thanh từ cầu đấu lưới J1 xuống cầu chì F1–F3, và 4 thanh phía DC (P1 → K3/K4 → J2).
- **Các đoạn lưới còn lại giữ cáp mềm 35 mm²** (W02–W06). Lý do: chúng nối giữa các khối nằm ở cao độ và hướng khác nhau (cuộn 300 µH nằm dưới bo P1, cọc AC của P1 nằm phía trước ở tầng trên), thanh cứng sẽ phải uốn nhiều lần theo hai mặt phẳng. Ở 85 A, cáp mềm làm được và dễ lắp hơn.
- Thanh cái **chưa được đưa vào mô hình 3D**.

## 2. Chọn tiết diện

| Mạch | Dòng liên tục | Thanh chọn | Mật độ dòng | Tổn hao ước tính |
|---|---|---|---|---|
| Lưới (J1 → F1–F3) | 85 A rms (lưới 342 V) | Đồng 20 × 3 mm (60 mm²) | 1,4 A/mm² | ~2,6 W/m mỗi thanh |
| DC (P1 → K3/K4) | 45 A | Đồng 20 × 3 mm | 0,75 A/mm² | ~0,7 W/m |
| DC (K3/K4 → J2, đầu bắt M8) | 45 A | Đồng 25 × 3 mm (để đủ mép quanh lỗ M8) | 0,6 A/mm² | ~0,6 W/m |

Thanh 20 × 3 mm trần chịu được khoảng 200 A trong không khí tĩnh (theo trí nhớ về bảng DIN 43671, chưa tra lại), nên ở 85 A còn dư hơn hai lần kể cả khi trong vỏ nóng 60 °C. Tiết diện ở đây được chọn theo độ cứng cơ khí và kích thước lỗ bu-lông chứ không phải theo dòng.

Chưa tính: lực điện động và độ bền nhiệt khi ngắn mạch (dòng ngắn mạch phụ thuộc biến áp 63 kVA và được cầu chì aR 125 A giới hạn).

## 3. Danh sách thanh

| Mã | Từ → tới | Thay cho cáp | Tiết diện | Dài ước lượng | Ghi chú |
|---|---|---|---|---|---|
| TC1–TC3 | J1 (L1, L2, L3) → F1, F2, F3 | W01 | 20 × 3 | ~150 mm mỗi thanh | J1 nằm ngay trên giá cầu chì; thanh đứng, một lần uốn |
| TC4 | P1 X2 (DC+) → K3 | W07 lõi 1 | 20 × 3 | ~400 mm | Đi cặp sát TC5 để giảm điện cảm vòng |
| TC5 | P1 X2 (DC−) → K4 | W07 lõi 2 | 20 × 3 | ~450 mm | |
| TC6 | K3 → J2 (DC+) | W08 lõi 1 | 25 × 3 | ~350 mm | Đầu J2 bắt M8; cùng cực này còn bắt dây W22 và dây đo W27 |
| TC7 | K4 → J2 (DC−) | W08 lõi 2 | 25 × 3 | ~300 mm | |

Tổng khoảng 1,95 m đồng thanh, nặng chừng 1,1 kg.

## 4. Yêu cầu cách điện và lắp

- TC4–TC7 mang **1100 V DC**: bọc ống co nhiệt loại định mức ≥ 2 kV suốt chiều dài, chỉ để trần hai đầu bắt bu-lông; đỡ bằng sứ/trụ cách điện định mức ≥ 1,5 kV; phần trần cách vỏ và cách nhau ≥ 20 mm (giá trị thiết kế đang dùng cho vỏ, chưa tra tiêu chuẩn).
- TC1–TC3 mang 400 V AC: bọc co nhiệt, phần trần cách nhau và cách vỏ ≥ 14 mm.
- Mặt tiếp xúc mạ thiếc; bu-lông thép cấp 8.8 có vòng đệm vênh hoặc đệm đĩa; mô-men siết lấy theo hãng contactor và cầu chì.
- Lỗ: 6,6 mm cho M6, 9 mm cho M8; tâm lỗ cách mép đầu thanh ≥ 10 mm.
- Thanh DC gắn lên cọc hàn trên bo P1 không được truyền lực uốn vào bo: phải có trụ đỡ riêng cách cọc ≤ 60 mm, hoặc dùng đoạn nối mềm (đồng lá) ở đầu phía P1.

## 5. Cập nhật 13/12/2026 (lần 3)

Tuyến DC đổi theo bố trí mới: TC4/TC5 = P1 X2 → cầu chì F5/F6; TC6/TC7 = K3/K4 (cọc M5, thanh rộng 15 mm vì hai cọc contactor cách nhau 17,8 mm) → J2. Chiều dài vẫn là ước lượng, chưa có vị trí uốn. Danh sách cáp hiện dùng dây mềm cho mọi tuyến; tuyến nào dùng thanh cái cần kỹ sư chốt (xem `16-ho-so-duyet-co-khi.md` mục 3).
