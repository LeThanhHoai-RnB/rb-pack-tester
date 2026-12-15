# 05 — Bản vẽ gia công nháp và yêu cầu lắp ráp (việc 5)

Bản 3, 13/12/2026 (mô-đun ±150 A, vỏ 8U, bố trí theo layout bo thật). **Chưa được kỹ sư cơ khí duyệt, chưa lắp thử: không phát hành cho xưởng.**

## 1. Bản vẽ

14 bản vẽ ở `gia-cong/`, mỗi bản có PNG, SVG và DXF (lớp CAT, GAP, THAM_KHAO). Sinh bằng `gen_gia_cong.py` từ cùng nguồn số với mô hình 3D (`mo-hinh/vo_data.py`, `tu_data.py`), nên kích thước bao khớp mô hình. Danh mục: `gia-cong/danh-muc-chi-tiet.csv`.

| Mã | Chi tiết | Vật liệu | Mức hoàn thiện |
|---|---|---|---|
| GD-01 | Thân vỏ 440 × 840 × 355, trải phẳng | Thép mạ kẽm 1,5 | Có lỗ quạt, cửa gió, cửa cọc; chưa có lỗ bắt cuộn cảm |
| GD-02 | Nắp trên | Thép mạ kẽm 1,2 | Đủ để báo giá |
| GD-03 | Sàn khoang điều khiển | Thép mạ kẽm 1,5 | Chưa có lỗ trụ bo |
| GD-04 | Nóc kênh gió, tấm sau (cao độ 192) | Thép mạ kẽm 2 | Có lỗ ốc siết cáp; chưa có lỗ contactor pack, cầu chì, Hall |
| GD-05 | Tấm cách điện phủ nóc kênh trước, dưới bo PD và khí cụ | FR-4 hoặc PC V-0, 2 mm | Biên dạng; lỗ trụ bo PD chưa chép từ layout |
| GD-06 | Thanh đồng TC1–TC4 | Đồng 25 × 4 mạ thiếc | Chiều dài ước, chưa có vị trí uốn |
| GD-07 | Thanh cái bus đứng (2 loại) | Đồng 30 × 5 mạ thiếc | Vị trí lỗ theo mô hình tủ, chốt khi có tủ thật; có lỗ chờ đế cầu chì nhánh (bước tạm) |
| GD-08 | Tản nhiệt | Nhôm 6063, cánh ghép | Cùng phôi với GC-07 của AC→DC; có 8 lỗ M5 bắt mô-đun theo số phiên phần cứng, chưa ai đo lại |
| GD-09 | Sàn sau đỡ bo đo áp | Thép mạ kẽm 2 | Chưa có lỗ trụ bo |
| GD-10 | Tai rack 8U | Thép 3 | Cùng chiều cao với tai rack AC→DC; vị trí lỗ rack ghi theo trí nhớ về EIA-310 |
| GD-11 | Tấm đỡ 4 cầu chì | GPO-3, 6 mm | Chưa có lỗ đế cầu chì |
| GD-12 | Tấm lót bo đo áp | FR-4 hoặc PC V-0, 1 mm | Chỉ biên dạng |
| GD-13 | Tấm cọc pack XP1–XP4 và nắp che | GPO-3 10 mm; PC 4 mm | Khoảng cách cọc là giá trị thiết kế, chưa đối chiếu tiêu chuẩn |
| GD-14 | Nắp che thanh cái | PC V-0, 3 mm | Chưa có cửa cáp nhánh |

Chưa vẽ: vách dẫn gió hai bên tản nhiệt, các tấm nóc kênh nửa trước và vách bậc đứng, khung tấm lọc, tay nắm, ke góc, khung và vỏ tủ rack (dự kiến mua tủ 19 inch có sẵn), khoang biến áp.

Hình trải phẳng vẽ theo kích thước sau gấp, chưa trừ bù gấp. Lỗ bắt linh kiện mua ngoài chưa có mã (cầu chì, cuộn cảm, điện trở, tụ, bo mạch) không vẽ.

## 2. Yêu cầu lắp ráp

Kế thừa `cad/acdc-pfc/thiet-ke-20261212/21-yeu-cau-lap-rap.md`; dưới đây là phần riêng của DC→DC. Lực siết là giá trị thông dụng **theo trí nhớ, phải đối chiếu tài liệu hãng**.

**Mô-đun DC→DC — thứ tự lắp**
1. Tản nhiệt vào đáy vỏ, hai vách dẫn gió, hai cuộn cảm (mỗi cuộn 10–14 kg), luồn bốn dây cuộn cảm qua ốc siết M32 trên nóc kênh.
2. Đậy các tấm nóc kênh, dán gioăng; thử kín bằng khói hoặc giấy mỏng khi quạt chạy.
3. Bôi keo tản nhiệt, bắt mô-đun bán dẫn theo lực siết và thứ tự của hãng (hai lượt, chéo).
4. Tấm cách điện; hai bo driver ép lên chân mô-đun; bo PD bắt vít M6 lên 4 cực DC của hai mô-đun, phần còn lại đỡ bằng 10 trụ nhựa (không để bo PD treo lực lên cực mô-đun).
5. Nửa trước: contactor bus, nạp mềm, điện trở, rơ-le xả, cảm biến dòng pack, đế cầu chì dây đo. Nửa sau: Hall, tấm đỡ cầu chì, 4 cầu chì, 2 contactor pack; bắt thanh đồng TC1–TC4.
6. Sàn sau và bo đo áp; sàn điều khiển và bo điều khiển; đi dây tín hiệu.
7. Đo trước khi đậy nắp: thông mạch PE mọi tấm kim loại (< 0,1 Ω); cách điện mạch lực với vỏ ở 1000 V DC (chỉ tiêu do kỹ sư điện đặt); không chập giữa hai cực.

**Nguyên tắc**
- Dây đo áp cao (≥ 3 kV, từng sợi rời) đi riêng, không bó chung với dây tín hiệu, không tì lên cạnh kim loại.
- Cáp xung PWM (W111, W113) ngắn nhất có thể, xa bo điều khiển.
- Cọc contactor: không vặn quá lực hãng ghi; dùng long đen vênh; thanh đồng không được tì lực lên cọc.
- Mọi mối nối lực: đánh dấu sơn sau khi siết đủ lực.
- Mô-đun khoảng 87 kg: phải dùng xe nâng tay hoặc bàn nâng, không nhấc tay; đặt lên ray đỡ trước, tai rack chỉ để giữ.
- Dán nhãn mã cáp hai đầu trước khi đấu.

**Tủ**
- Lắp mô-đun từ dưới lên; mô-đun nặng ở dưới.
- Thanh cái bus bắt trên trụ cách điện, đậy nắp che trước khi đấu cáp nhánh.
- Kiểm vòng dừng khẩn bằng tay trước khi cấp điện lực: nhả từng công tắc, đo nguồn cuộn hút mất ở cả 8 mô-đun.
- Lắp thử lần đầu không điện: kiểm lối vặn vít, bán kính uốn cáp, khe hở, rồi mới chốt bản vẽ.
