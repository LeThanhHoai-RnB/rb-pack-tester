# Tóm tắt — phiên `dcdc-co-khi` (vỏ, làm mát, dây, đấu nối tầng DC→DC)

Cập nhật 13/12/2026, bản 3: ±150 A, bên trong mô-đun bố trí lại theo layout bo thật của phiên phần cứng (`giao-cho-co-khi.md` bản 2). Chưa commit. **Chưa gia công được: cần kỹ sư cơ khí duyệt và lắp thử.**

## Đã quyết (anh Hoài, 13/12/2026)

- "PA-1, theo đề xuất": mỗi kênh một mô-đun DC→DC rack 19 inch riêng; cầu chì và contactor phía pack trong mô-đun; biến áp ở khoang riêng sát Tủ 1; cổng ra pack bằng cọc bu-lông sau nắp có khóa liên động cho mẫu đầu.
- "Dùng lại cánh ghép": tản nhiệt DC→DC dùng lại loại cánh ghép của AC→DC.
- "±150 A, làm lại": dòng mỗi kênh ±150 A; hồ sơ cơ khí làm lại theo `1-phan-cung/giao-cho-co-khi.md` bản 1.

## Kết quả

| Việc | Kết quả | File chính |
|---|---|---|
| 1 Phương án bố trí | 3 phương án, đã chọn PA-1 | `01-phuong-an-bo-tri.md` (số trong đó là của lúc trình, xem ghi chú đầu file) |
| 2 Mô hình 3D | Mô-đun 440 × 840 × 355 (8U, cùng bao ngoài với AC→DC), ước 88 kg: 70 khối, 0 chồng lấn. Tủ 2800 × 1200 × 2000: 57 khối, 0 chồng lấn; Tủ 2 đầy 42U | `mo-hinh/`, `ban-ve/rb-*-3-hinh-chieu.png`, `rb-*-phoi-canh.png` |
| 3 Làm mát | **Không đạt ở 333 V / 150 A:** đế dưới mô-đun khoảng 84 °C (ngưỡng 80 °C) vì hai mô-đun đặt sát nhau; đạt ở 100 A (71 °C) | `lam-mat/03-lam-mat.md` |
| 4 Dây, đấu nối | Sơ đồ lực, 48 + 60 cáp (có vòng dừng khẩn, board giám sát cách điện, đèn báo điện áp); pack 50 mm² trong mô-đun, 70 mm² ra cọc | `dau-noi/04-day-va-dau-noi.md`, `so-do-dau-noi-luc.png`, `bang-cap.md` |
| 5 Bản vẽ gia công | 14 bản nháp PNG + SVG + DXF, danh mục, yêu cầu lắp ráp | `ban-ve/gia-cong/`, `ban-ve/05-ban-ve-gia-cong-va-lap-rap.md` |
| 6 Hồ sơ duyệt | Đã kiểm, chưa kiểm, điểm yếu, trả lời 10 câu của phiên hệ thống | `HO-SO-DUYET-CO-KHI.md` |

Chạy lại: `mo-hinh/gen_step.py vo|tu` bằng Python của FreeCAD; `mo-hinh/gen_banve.py vo|tu`, `lam-mat/tinh_nhiet.py`, `dau-noi/gen_dau_noi.py`, `ban-ve/gen_gia_cong.py` bằng Python của KiCad.

## Chưa kiểm

- Khe hở và đường rò ở 880 V, bán kính uốn cáp, lối vặn vít: chưa kiểm (dây chưa vẽ 3D; phép kiểm chồng lấn chỉ là hộp bao).
- Chưa có CFD; ảnh hưởng của bậc kênh gió và nhiệt độ cuộn cảm chưa tính.
- Điện cảm vòng cáp bus: phiên hệ thống tính tay khoảng 1,1–1,2 µH; phiên phần cứng xác nhận dùng được (mô phỏng ổn định), không làm ngắn hơn mức ứng với 1 µH. Chưa đo.
- Danh sách cáp chưa đối chiếu với netlist khung mà phiên phần cứng vừa có.
- Cáp 16 mm² phía bus chưa tra bảng tải dòng ở nhiệt độ trong tủ.
- Tiết diện cáp, lực siết, kích thước rack: theo trí nhớ, chưa tra tiêu chuẩn.
- Hai hình phối cảnh sinh lại sau khi đổi 8U chưa được xem lại bằng mắt (3 hình chiếu đã xem).

## Điểm còn hở

1. **Nhiệt không đạt ở 150 A** (khoảng 84 °C, công thức lan tỏa theo trí nhớ, chưa kiểm). Quyết định giữ tản nhiệt + firmware giảm dòng được đưa ra khi con số là 78 °C; với số mới, dòng liên tục ở 333 V ước còn 115–120 A khi phòng 45 °C. Cần anh Hoài xét lại.
2. Tủ 2 đầy 42U, không còn chỗ dự phòng.
3. Kích thước ECK250B, cầu chì bus, điện trở, rơ-le xả thường đóng, nguồn ±15 V chưa có; cuộn cảm là ước thô (chưa thiết kế từ).
4. Phía pack theo 1000 V DC (D-18): cáp đạt, cọc pack và tấm đỡ chưa kiểm. Điện trở xả 300 W nay nằm trong kênh gió, kích thước giả định, ốc siết cáp cho dây của nó chưa vẽ. Kích thước bo PD, driver, SD nay là số thật từ layout; toạ độ lỗ bắt mô-đun trên tản nhiệt chưa ai đo lại.
5. Khả năng cắt của cầu chì và contactor ở mạch có cuộn cảm chưa có căn cứ (phiên phần cứng nêu).
6. Cáp 50 mm² cho 150 A là sát.
7. Đèn báo còn điện áp (F-24) đã có vị trí và cáp, chưa vẽ lỗ lắp; nhãn chờ xả đang ghi "chờ 2 phút" nhưng điện trở xả đã đổi sang 5,6 kΩ (xả khoảng 4 s) nên số trên nhãn phải do phiên hệ thống tính lại; chân liên động giắc pack (F-23) chỉ đáp ứng một phần. Lỗ chờ đế cầu chì trên thanh cái bus đã vẽ ở GD-07 với bước tạm 40 mm.
8. Phiên hệ thống báo đã sửa O-02 thành ±150 A; firmware còn chạy ±100 A (theo soát chéo của họ, ngoài phạm vi cơ khí).
9. Linh kiện mang điện đã dịch cách vách bên ≥ 30 mm, nhưng khe hở và đường rò cho 976–1000 V so với vỏ vẫn chưa tra tiêu chuẩn.
10. Board giám sát cách điện do RB tự thiết kế chưa có kích thước; mới giữ chỗ và cáp.

## Cần người khác trả lời

| Hỏi ai | Câu hỏi | Tình trạng |
|---|---|---|
| Phiên hệ thống | Contactor bus: giữ một cực (đã trả lời). Cầu chì nhánh ở thanh cái: không yêu cầu, có điều kiện (đã trả lời) | Xong; ghi ở `dau-noi/04-day-va-dau-noi.md` mục 1 và 3 |
| Phiên phần cứng | Kiểm I²t của cầu chì so với cáp 16 mm² (điều kiện để bỏ cầu chì nhánh) | Chưa làm |
| Phiên phần cứng | Kích thước ECK250B, IN 200-S, cầu chì bus, điện trở, rơ-le xả; cuộn cảm sau khi thiết kế từ | Bản 2 đã có kích thước bo; các mục này họ cũng chưa có |
| Anh Hoài | Nhiệt không đạt ở 150 A: chấp nhận giảm dòng thường xuyên ở áp thấp khi phòng nóng, hay tản nhiệt lớn hơn, hay SiC | Mới phát sinh ở bản 3 |
