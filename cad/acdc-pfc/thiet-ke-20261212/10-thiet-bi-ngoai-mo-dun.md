# 10 — Thiết bị ngoài mô-đun: biến áp cách ly, chống sét, nguồn phụ, cầu chì nhánh

Bản nháp 13/12/2026. Tài liệu này gom các thứ phải **mua ngoài** và nằm ngoài (hoặc cạnh) mô-đun AC/DC. Chưa có linh kiện nào được đặt mua; mã nêu ở đây là **ứng viên**, phải đọc datasheet chính hãng trước khi chốt. Cần kỹ sư điện duyệt.

## 1. Sơ đồ một sợi phía đầu vào

```
Lưới nhà máy 400 V ──┬─ Áp-tô-mát chính 100 A ── Chống sét loại 2 (rẽ nhánh, cầu chì theo hãng)
                     │                        └─ Biến áp cách ly 63 kVA ── (mạng nổi) ── J1 của mô-đun
                     └─ Áp-tô-mát 2 cực C6 ── giắc 230 V phụ của mô-đun ── nguồn phụ 24 V 240 W
```

Mọi thứ bên trái biến áp thuộc lưới đã nối đất của nhà máy; mọi thứ bên phải là mạng nổi (xem `02`, mục 4).

## 2. Biến áp cách ly — bảng yêu cầu gửi nhà cung cấp

| Hạng mục | Yêu cầu | Bắt buộc? |
|---|---|---|
| Loại | 3 pha, kiểu khô, hai cuộn dây tách rời (không tự ngẫu), làm mát tự nhiên | Bắt buộc |
| Công suất liên tục | 63 kVA, tải hai chiều (công suất chạy cả hai hướng) | Bắt buộc |
| Điện áp, tần số | 400 V / 400 V, 50 Hz; nấc ±5 % ở sơ cấp | Nấc: nên có |
| Tổ đấu dây | Sơ cấp tam giác; thứ cấp sao, **trung tính không đưa ra hoặc không nối đất** | Bắt buộc |
| **Điện áp ngắn mạch uk** | **4 % đến 6 %**, ghi giá trị đo trên biên bản thử | **Bắt buộc** — thiết kế đã bỏ cuộn 50 µH và dựa vào điện cảm rò này |
| Màn chắn tĩnh điện | Có, giữa sơ cấp và thứ cấp, đưa ra cọc nối đất riêng | Bắt buộc |
| Cách điện thứ cấp với đất và với sơ cấp | Thứ cấp làm việc trên mạng nổi, có thể ở **1100 V DC so với đất** kèm xung PWM 16 kHz; thử chịu áp ≥ 4 kV 50 Hz 60 s (mức này cần kỹ sư xác nhận) | Bắt buộc |
| Tải | Bộ biến đổi PWM, méo dòng < 3 %, có thành phần tần số 16 kHz nhỏ | Thông báo cho nhà cung cấp |
| Cấp cách điện, độ tăng nhiệt | Cấp F hoặc H; môi trường 45 °C | Bắt buộc |
| Tổn hao | Không tải và có tải ở 50 kW; mục tiêu tổng ≤ 1,2 kW | Yêu cầu báo số |
| Dòng xung kích khi đóng điện | Yêu cầu báo số (ước 8–12 lần định mức) | Yêu cầu báo số |
| Cảm biến nhiệt cuộn dây | Tiếp điểm nhiệt hoặc PT100, đưa ra cầu đấu | Nên có |
| Vỏ, kích thước, khối lượng | IP20 trở lên; yêu cầu báo số (ước 700 × 400 × 650 mm, 300–400 kg) | Yêu cầu báo số |

Số liệu cần nhà cung cấp trả lời để tôi chạy lại mô phỏng: uk, điện trở cuộn dây, tổn hao, dòng xung kích, điện dung giữa hai cuộn dây (có màn chắn).

Nếu uk thật nhỏ hơn 4 %: thêm cuộn kháng 3 pha nối tiếp ở thứ cấp, cạnh biến áp, để tổng điện cảm phía lưới đạt ít nhất khoảng 300 µH mỗi pha. Mô phỏng đã chạy ổn với 320, 480 và 640 µH.

**Cấu hình 4 mô-đun (chốt 13/12/2026):** cần 4 cuộn thứ cấp tách rời, mỗi cuộn 63 kVA — bốn biến áp riêng, hoặc một biến áp ~250 kVA bốn thứ cấp. Với loại bốn thứ cấp phải yêu cầu thêm: uk 4–6 % tính **cho từng thứ cấp trên cơ sở 63 kVA**, và cách điện giữa các thứ cấp với nhau như với đất. Áp-tô-mát, chống sét ở các mục dưới đang tính cho một mô-đun; phải tính lại cho cả cụm 200 kW.

## 3. Áp-tô-mát đầu nguồn

- Dòng định mức: mô-đun kéo tối đa 85 A lúc lưới thấp; sơ cấp biến áp 63 kVA định mức 91 A → áp-tô-mát khối **100 A**.
- Phần cắt từ phải chịu được dòng xung kích của biến áp: đặt ≥ 10 lần định mức, hoặc dùng loại chỉnh được. Chốt sau khi có số của nhà cung cấp biến áp.
- Cầu chì bán dẫn 125 A trong mô-đun (F1–F3) bảo vệ van; áp-tô-mát này bảo vệ cáp và biến áp.

## 4. Chống sét

- **Bộ chính:** loại 2 theo IEC 61643-11, lắp ray, đặt ở **sơ cấp biến áp**, kiểu đấu theo hệ nối đất của lưới nhà máy (chưa biết lưới là 3 pha 4 dây hay 5 dây — phải kiểm tại chỗ). Yêu cầu: dòng xả danh định 20 kA, tối đa 40 kA (8/20 µs), điện áp làm việc liên tục ≥ 320 V pha–đất, có tiếp điểm báo hỏng, cầu chì dự phòng đúng theo hãng.
- Ứng viên tìm được: Phoenix Contact VAL-SEC-T2-3S-350/40-FM (mã 2909635) — loại 2, 3 pha có N và PE riêng, có tiếp điểm báo hỏng. **Tôi chưa đọc được trị số cầu chì dự phòng và mức bảo vệ của nó**, phải mở datasheet chính hãng.
- Tiếp điểm báo hỏng chưa có đầu vào trên bo C; có thể nối tiếp vào vòng cảnh báo của tủ.
- **Bảo vệ tinh trên bo P2:** đã đổi từ varistor "40 kA" sang **đĩa 20 mm, 510 VAC, 10 kA**. Footprint trên PCB vốn là loại đĩa 20 mm nên trước đây schematic và PCB không khớp; nay khớp. Bo P2 đã dựng lại: DRC 0 vi phạm.

## 5. Cầu chì nhánh varistor FB1/FB4/FB7 — kiểm phối hợp

Xung 8/20 µs có năng lượng nung chảy khoảng I²t ≈ 14 × 10⁻⁶ × (dòng đỉnh)². Cầu chì không đứt nếu I²t của xung nhỏ hơn I²t tiền hồ quang của cầu chì.

| Cầu chì gG 10×38 | I²t tiền hồ quang tối thiểu (**theo trí nhớ về bảng IEC 60269, chưa tra**) | Xung 8/20 µs lớn nhất không làm đứt |
|---|---|---|
| 20 A | ~500 A²s | ~6 kA |
| 25 A | ~1000 A²s | ~8,5 kA |
| 32 A | ~1800 A²s | ~11 kA |

Kết luận: giữ **20 A**. Varistor đĩa 20 mm chịu xung lặp lại cỡ vài kA, tức cùng tầm với 6 kA của cầu chì; xung lớn hơn đã bị bộ chính ở sơ cấp và biến áp chặn. Cầu chì 20 A cũng bảo vệ đúng dây 2,5 mm². Tôi đã tìm trên mạng nhưng không lấy được số I²t từ datasheet (trang Mersen để trống cột này), nên bảng trên phải được kỹ sư kiểm lại bằng datasheet của đúng mã cầu chì.

Hệ quả cần biết: xung trên ~6 kA tới được P2 sẽ làm đứt cầu chì, khi đó P2 mất bảo vệ tinh và bo S mất tín hiệu áp lưới pha đó — firmware sẽ thấy mất pha và không cho chạy, nên hỏng hóc không bị che.

## 6. Nguồn phụ 24 V

- Yêu cầu: 24 V, ≥ 240 W, đầu vào 230 V một pha, lắp ray DIN, cách ly tăng cường vào–ra.
- Ứng viên: Mean Well NDR-240-24 — 24 V 10 A, đầu vào 90–264 VAC, 63 × 125,2 × 113,5 mm, khoảng 1 kg. Số liệu lấy từ bản datasheet do nhà phân phối đăng lại; một nhà phân phối ghi mã này đã ngừng bán, nên phải kiểm trên trang hãng trước khi đặt.
- Mô hình 3D đã đổi khối nguồn sang kích thước này (ray bắt đáy khoang điều khiển): vẫn 0 chồng lấn.
- Cấp điện: áp-tô-mát 2 cực C6 ở tủ đầu vào → giắc 230 V phụ ở mặt sau mô-đun → nguồn (cáp W66). Dây 230 V này đi dọc vách phải qua khoang DC: phải đi trong ống hoặc máng riêng, tách khỏi dây 1100 V.

## 7. Còn mở

1. Hệ nối đất của lưới nhà máy tại chỗ lắp (quyết định kiểu chống sét).
2. Số thật của biến áp; sau đó chạy lại mô phỏng và chốt áp-tô-mát.
3. Datasheet chính hãng của bộ chống sét, cầu chì 10×38 và nguồn phụ.
4. Bộ giám sát cách điện cho mạng nổi — chưa thiết kế.

Nguồn đã tra: [datasheet NDR-240 (bản do Arrow đăng)](https://static6.arrow.com/aropdfconversion/b798e4d6cda5e38bd63d82629636cbf6a8bac4fc/ndr240spec.pdf), [catalog Mean Well trang 29](https://www.meanwell.com/catalog/product/files/basic-html/page29.html), [Phoenix Contact 2909635](https://www.phoenixcontact.com/product/2909635), [Mersen cầu chì gG 10×38](https://us.mersen.com/en/products/ferrule-fuse-links-10x38-gg-400-690vac).

## Bổ sung 13/12/2026 — biến áp một lõi bốn thứ cấp

Theo phiên firmware, anh Hoài đã chốt **một biến áp 250 kVA, 4 cuộn thứ cấp riêng, mỗi cuộn 63 kVA** (chấp nhận hỏng biến áp thì dừng cả 4 kênh). Yêu cầu thêm khi đặt hàng, lấy từ kết quả mô phỏng của firmware: điện áp ngắn mạch sơ cấp–thứ cấp 4 % tính trên 63 kVA; giữa hai thứ cấp bất kỳ ≥ 1,5 lần giá trị đó (điện kháng rò phía sơ cấp không quá 25 % tổng). Dòng này thay cho mức "uk 4–6 %" ở bảng trên. Cuộn sơ cấp đặt theo lưới từng thị trường (400 V 50 Hz, 480 V 60 Hz…); thứ cấp luôn 400 V. Chưa có nhà chế tạo xác nhận.
