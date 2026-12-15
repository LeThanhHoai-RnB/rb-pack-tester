# 01 — Phương án bố trí tầng DC→DC và cả tủ (việc 1)

> **TÀI LIỆU LỊCH SỬ — không dùng số trong thân bài.** Đây là bản trình phương án lúc chưa có đầu vào. Thân bài và hình `ban-ve/phuong-an-bo-tri.png` còn ghi ±100 A hoặc 150 A giả định, vỏ 7U, 1,0 kW, 3 cuộn cảm, tiền nạp phía pack: **tất cả đã hết hiệu lực**. Hiện hành: ±150 A, vỏ 8U 440 × 840 × 355, 2 cuộn cảm, không tiền nạp phía pack, contactor bus một cực. Chỉ còn giá trị ở phần so sánh ba phương án đóng gói và quyết định PA-1.

> **Cập nhật 13/12/2026 — đã quyết.** Anh Hoài trả lời "PA-1, theo đề xuất": chọn PA-1; câu 2–4 ghi theo đề xuất (A, A, A).
> **Cập nhật lần 2, 13/12/2026:** anh Hoài chốt **±150 A** ("±150 A, làm lại"). Mô-đun DC→DC nay là 440 × 840 × 355 (8U), ước 87 kg; Tủ 2 đầy 42U. Số hiện hành ở `HO-SO-DUYET-CO-KHI.md` và `TOM-TAT.md`; dòng ghi ±100 A ngay dưới đây đã hết hiệu lực.
> Các giả định tạm ở mục 2 đã được thay bằng số của phiên hệ thống và phần cứng: dòng kênh **±100 A** (không phải 150 A), **2 cuộn cảm**, tổn hao tính ở ba mức (xem `lam-mat/03-lam-mat.md`), vỏ ước **69 kg**.
> ECK100B: hồ sơ AC→DC có ghi 100 A ở 85 °C (câu "chưa có trong hồ sơ" ở dưới là sai); cái còn thiếu là dòng cắt có tải ở 880 V.
> Ngăn bus của Tủ 1 không đặt cầu chì nhánh (lý do ở `dau-noi/04-day-va-dau-noi.md` mục 3). Phần dưới giữ nguyên như lúc trình để tiện đối chiếu.

Bản nháp 13/12/2026, phiên `dcdc-co-khi`. **Chờ anh Hoài chọn** (bảng ở mục 1). Thiết kế mới của Red-Blue; chưa có gì được chế tạo hay đo. Cần kỹ sư cơ khí duyệt và lắp thử trước khi gia công.

Hình: `ban-ve/phuong-an-bo-tri.png` (sinh bằng `mo-hinh/gen_phuong_an.py`).

## 1. Bảng xin quyết định

| # | Việc cần chọn | Phương án | Đề xuất |
|---|---|---|---|
| 1 | Đóng gói tầng DC→DC | **PA-1** mỗi kênh một mô-đun rack 19 inch riêng · PA-2 gộp chung vỏ với mô-đun AC→DC · PA-3 một khối 4 kênh | **PA-1** |
| 2 | Cầu chì, contactor ECK100B, tiền nạp phía pack đặt ở đâu | **A** trong từng mô-đun DC→DC (giống cách làm của AC→DC) · B gom ở ngăn ra pack của tủ | **A** |
| 3 | Biến áp cách ly 250 kVA | **A** khoang riêng đặt sàn, sát Tủ 1 · B đặt xa tủ (phòng điện), kéo cáp | **A** (cáp thứ cấp ngắn, hồ sơ AC→DC đề xuất ≤ 3 m) |
| 4 | Cổng ra pack trên tủ | **A** cọc bu-lông sau nắp có khóa liên động, cáp ra đồ gá là cáp cố định · B giắc cao áp công nghiệp có chốt liên động trên mặt tủ · C cáp liền qua ốc siết, giắc chỉ ở đầu pack | **A** cho mẫu đầu; chi tiết sẽ trình lại ở việc 4 |

Việc 1 là việc chính; 2–4 nếu anh chưa muốn quyết thì tôi làm tiếp theo đề xuất và ghi là giả định.

## 2. Giả định tạm (chưa có đầu vào từ phiên hệ thống và phần cứng)

Lúc viết, `0-he-thong/` còn trống và `1-phan-cung/` chưa có. Mọi số dưới đây là **giả định của tôi để ước kích thước**, sẽ thay khi có `00-yeu-cau-dcdc.md` và `giao-cho-co-khi.md`. Trong mô hình chúng đều là tham số.

| Giả định | Giá trị tạm | Căn cứ / mức tin |
|---|---|---|
| Số kênh, công suất mỗi kênh | 4 kênh × 50 kW, hai chiều | Khớp 4 mô-đun AC→DC 50 kW; **chưa ai chốt** công suất một kênh |
| Dòng pack lớn nhất mỗi kênh | 150 A | Lấy từ khung cũ `hardware/HW-02-dcdc.md`; chưa chốt. Số này quyết định cuộn cảm, cáp và số contactor |
| Cấu trúc mạch | Hạ áp không cách ly, 3 nhánh xen kẽ, mỗi nhánh một cuộn cảm; chỉ lấy DC+ và DC− của bus | Suy từ quyết định "không cách ly" và "không nối chung điểm giữa"; phiên phần cứng quyết |
| Tổn hao mỗi kênh ở 50 kW | ~1,0 kW (bán dẫn 550 W, cuộn cảm 350 W, còn lại 100 W) | Giả định hiệu suất 98 %; thấp |
| Kích thước mô-đun DC→DC | 440 × ~700 × 311 mm (7U), ~65 kg | Ước từ mô-đun AC→DC bỏ phần lưới; thấp, có thể còn 6U |
| Dòng định mức ECK100B | chưa có trong hồ sơ | Hồ sơ AC→DC chỉ ghi 1000 V và kích thước. Nếu dòng kênh vượt định mức thì phải mắc song song hoặc đổi loại |
| Biến áp 250 kVA 4 thứ cấp | ~1,2 × 0,8 × 1,5 m, khoảng 1 tấn | Theo trí nhớ về biến áp khô cùng cỡ; **chưa có số nhà chế tạo** |
| Tủ rack | 42U, rộng 800 × sâu 1200 × cao 2000 | Giả định; số liệu rack theo trí nhớ về EIA-310, chưa đối chiếu |

## 3. Ba phương án đóng gói

| | PA-1: mô-đun rack riêng mỗi kênh | PA-2: gộp với AC→DC | PA-3: khối 4 kênh |
|---|---|---|---|
| Số tủ rack | 2 (Tủ 1: 4 AC→DC; Tủ 2: 4 DC→DC + ra pack + điều khiển) | 2 (mỗi tủ 2 kênh) | 2 |
| Khối nặng nhất phải nhấc | 105 kg (AC→DC, đã có) | ~165 kg | ~230 kg |
| Hỏng một kênh | Rút một mô-đun ~65 kg, 3 kênh còn lại chạy tiếp | Rút cả cụm 165 kg, mất cả AC→DC của kênh đó | Dừng cả 4 kênh |
| Ảnh hưởng tới AC→DC đã thiết kế | Không | **Phải làm lại vỏ** (118 khối, 16 bản vẽ, danh sách cáp) | Không |
| Bus DC chung | Thanh cái đứng ở lưng Tủ 1, nối ngang sang Tủ 2 | Vẫn cần thanh cái nối 4 cụm, qua hai tủ | Ngắn nhất |
| Đường gió | Mỗi mô-đun một kênh kín riêng, trước → sau | Hai kênh gió chồng nhau trong một vỏ, khó kín | Một kênh lớn chung; một quạt hỏng ảnh hưởng 4 kênh |
| Mở rộng / giảm số kênh | Thêm bớt mô-đun | Thêm bớt cụm | Không |
| Số chi tiết gia công | Nhiều hơn PA-3 (4 vỏ nhỏ giống nhau) | Ít vỏ nhất nhưng vỏ phức tạp nhất | Ít nhất |

**Đề xuất PA-1.** Lý do: giữ nguyên mô-đun AC→DC đã xong; mô-đun nhẹ nhất khi bảo trì; hỏng một kênh không dừng trạm; áp dụng nguyên vẹn các nguyên tắc đã chốt (rack 19 inch, ba lớp, kênh gió kín). Cái giá: thêm thanh cái/cáp bus giữa hai tủ và nhiều vỏ hơn.

## 4. Bố trí cả tủ theo PA-1

Từ trái sang phải, nhìn từ mặt trước: **khoang biến áp → Tủ 1 (AC→DC) → Tủ 2 (DC→DC)**.

| Vị trí | Nội dung | Ghi chú |
|---|---|---|
| Khoang biến áp (đặt sàn) | Biến áp 250 kVA 4 thứ cấp; áp-tô-mát chính, chống sét, áp-tô-mát nguồn phụ | Lưới đã nối đất chỉ nằm trong khoang này |
| Tủ 1, dưới lên | 4 mô-đun AC→DC (32U) trên ray chịu ≥ 150 kg; trên cùng: ngăn thanh cái bus DC chung + cầu chì nhánh (4U) | Vật nặng ở thấp. Cáp thứ cấp biến áp vào J1 từng mô-đun ở mặt sau, đi máng kim loại |
| Lưng Tủ 1 và Tủ 2 | Hai thanh cái đứng DC+, DC− (880 V, tổng ~230 A ở 200 kW) có nắp che cách điện; nhánh rẽ tới J2 từng AC→DC và cọc bus từng DC→DC | Tiết diện tính ở việc 4. Chỉ nối DC+ và DC−, không nối điểm giữa |
| Tủ 2, dưới lên | Ngăn ra pack (6U): cọc pack 1–4, bộ giám sát cách điện; 4 mô-đun DC→DC (28U); ngăn điều khiển (4U): bộ điều khiển trạm, nguồn 24 V, rơ-le E-STOP | Cọc pack ở thấp để cáp pack đi xuống máng sàn. Ngăn điều khiển ở trên cao, xa dây lực |
| Mặt trước hai tủ | CAN, 24 V, E-STOP, đèn; nút E-STOP trên cửa Tủ 2 | Dây điều khiển đi máng mặt trước, dây lực đi mặt sau — tách hẳn |

**Đường gió.** Mỗi mô-đun tự hút gió ở mặt trước qua lưới lọc, thổi qua kênh tản nhiệt kín và xả ở mặt sau. Cửa trước tủ là cửa lưới, cửa sau là cửa lưới hoặc để hở vào lối gió nóng. Biến áp làm mát tự nhiên, gió nóng thoát lên trên, không được chảy vào mặt trước hai tủ.

| Khối | Nhiệt tỏa ở 200 kW | Lưu lượng gió | Nguồn số |
|---|---|---|---|
| Tủ 1 (4 AC→DC) | ~8,2 kW | ~0,85 m³/s | Hồ sơ AC→DC (mô hình giải tích) |
| Tủ 2 (4 DC→DC) | ~4 kW | ~0,4 m³/s | Giả định mục 2 |
| Biến áp | ~4–5 kW | tự nhiên | Ước, chưa có số nhà chế tạo |
| **Tổng tỏa vào phòng** | **~17 kW** | | Phòng đặt trạm phải có thông gió/điều hòa tương ứng |

**Khối lượng (ước).** Tủ 1 khoảng 570 kg; Tủ 2 khoảng 430 kg; biến áp khoảng 1 tấn. Sàn và chân tủ phải chịu được; hai tủ bắt xuống sàn và bắt vào nhau.

**Lối bảo trì.** Rút mô-đun ra phía trước trên ray, dùng xe nâng bàn (mô-đun 65–105 kg, không nhấc tay). Trước tủ cần trống ≥ 1,2 m, sau tủ ≥ 0,8 m để tháo cáp lực trước khi rút. Lưới lọc thay từ mặt trước, không cần dừng máy lâu.

## 5. Điểm chưa biết ảnh hưởng tới bố trí

1. Công suất và dòng lớn nhất của một kênh (một kênh có được lấy quá 50 kW từ bus chung không) — quyết định cáp, thanh cái, số contactor.
2. Kích thước bo và tổn hao thật của DC→DC — mô-đun 7U là ước lượng.
3. Dòng định mức ECK100B và có cần mắc song song không.
4. Số thật của biến áp (kích thước, khối lượng, tổn hao).
5. Mặt bằng phòng đặt trạm và hướng cáp pack đi ra đồ gá.
6. Kích thước tủ rack thật (sâu 1000 hay 1200), tải cho phép của ray.
