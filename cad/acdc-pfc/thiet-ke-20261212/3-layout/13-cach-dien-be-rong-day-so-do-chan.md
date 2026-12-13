# 13 — Khe cách điện, bề rộng dây, sơ đồ chân vi điều khiển (13/12/2026)

Làm theo quyết định của anh Hoài ngày 13/12: khe cách điện chọn theo linh kiện và khuyến nghị của hãng, đồng thời đối chiếu tiêu chuẩn; bề rộng dây tính ngay cho P1, P2; bo điều khiển chốt chân theo firmware. Cần kỹ sư điện tử công suất soát trước khi dùng.

## 1. Khe cách điện cao áp – hạ áp

**Điện áp phải chịu:** mạng nổi 1100 V; khi một cực chạm đất thì cực kia cách đất 1100 V DC. Mạch điều khiển nối đất, nên hàng rào cao áp–hạ áp chịu 1100 V làm việc, cách điện tăng cường.

**Linh kiện cách ly thân rộng (đọc từ trang hãng / nhà phân phối, chưa đọc hết datasheet):**

| Loại | Ứng viên | Đường rò / khe hở của vỏ | Ghi chú |
|---|---|---|---|
| Driver cổng | Broadcom ACNT-H313 | 15 mm / 14,2 mm | Điện áp cách điện làm việc 2262 V đỉnh; chỉ 2,5 A và không có DESAT — cần tầng đệm hoặc tìm mã khác |
| Khuếch đại cách ly | TI AMC1411 (vỏ DWL) | ≥ 15,7 mm / ≥ 14,7 mm | Dùng cho 6 kênh đo áp |
| Nguồn cách ly driver | Murata MGJ6 dòng 14 mm | 14 mm / 14 mm | Thử 10,2 kV DC; hãng ghi cách điện tăng cường cho hệ 690 VAC — **chưa thấy con số cho 1100 V DC** |

Driver có DESAT của TI (UCC21750) chỉ có vỏ 8 mm → **không đủ**. Chưa tìm được driver vừa thân rộng ~15 mm vừa có DESAT 4 A; đây là điểm mở lớn nhất của bo driver.

**Đối chiếu tiêu chuẩn (IEC 60664-1):** tôi **không tra được bảng gốc trên mạng** (đã thử 5 nguồn, không nguồn nào có hàng 1000–1250 V). Các số sau là **theo trí nhớ, phải tra lại bản tiêu chuẩn**:

| Vật liệu bo (nhóm vật liệu) | Đường rò cơ bản ở 1250 V, ô nhiễm cấp 2 | Tăng cường (× 2) |
|---|---|---|
| CTI ≥ 600 (nhóm I) | 6,3 mm | 12,6 mm |
| CTI 400–600 (nhóm II) | 9 mm | 18 mm |
| CTI 175–400 (nhóm IIIa, FR-4 thường) | 12,5 mm | 25 mm |

Quy tắc "tăng cường = 2 × cơ bản" thì đã đọc được trong tài liệu ứng dụng của TI.

**Kết luận thiết kế:** con số 25 mm trước đây ứng với FR-4 thường. Linh kiện cách ly của các hãng chỉ rộng 14–15,7 mm, nên cách làm theo linh kiện là:

1. Giữ khe 14–14,5 mm đúng bằng thân linh kiện.
2. **Bo phải dùng vật liệu CTI ≥ 600** (nhóm I) và phủ bảo vệ vùng cao áp.
3. **Phay rãnh 3 mm trong khe, dưới thân linh kiện cách ly** — đã thêm vào bo driver (4 rãnh/bo) và bo đo áp (3 rãnh). Rãnh chặn đường rò dưới linh kiện; ở các cầu nối giữa rãnh, đường rò trên mặt bo vẫn là 14–14,5 mm nên điều 2 vẫn bắt buộc.
4. Nhóm vật liệu của chính vỏ linh kiện phải đọc trong datasheet từng mã.

Kiểm sau khi thêm rãnh: ba bo driver và bo đo áp đều DRC 0 vi phạm, 0 chân chưa nối. Bo P1 và P2 giữ quy tắc 14 mm, chưa có rãnh (không có linh kiện bắc qua khe).

## 2. Bề rộng dây P1, P2

Tính bằng `tools/tinh_be_rong_day.py` (công thức IPC-2221, tăng nhiệt 20 K); bảng đầy đủ ở `be-rong-day.txt`.

| Đường dòng | Cần | Đồng 35 µm | Đồng 70 µm |
|---|---|---|---|
| P1 vùng đồng pha, 4 lớp | 85 A | 151–171 A | 250–282 A |
| P1 mặt phẳng DC+ / DC− (1 lớp trong) | 66 A | 76 A — sát | 125 A |
| P1 nhánh ra DC 10 mm, 4 lớp | 50 A | 52 A — sát | 85 A |
| P1 chân tụ bus 5 mm | 7,9 A | 21 A | 34 A |
| P2 dây lưới tới tụ lọc | 10 A (giả định) | thiếu | 3 mm: 12 A — sát; **4 mm: 15 A** |

Kết luận: **P1 cần đồng ≥ 70 µm trên cả 4 lớp** (đề xuất lớp ngoài 105 µm). **P2: đã tăng dây lưới từ 3 lên 4 mm**, dựng lại, DRC 0 vi phạm (5 mm thì vi phạm khe hở 6,3 mm). Dòng 10 A qua tụ lọc là cận trên giả định, chưa mô phỏng riêng. IPC-2221 không tính nhiệt từ linh kiện bên cạnh.

## 3. Sơ đồ chân vi điều khiển (bo C) — đã đối chiếu datasheet

Nguồn: datasheet ST DS12288 Rev 6 (tải 13/12 từ st.com, lưu ở `tai-lieu-hang/stm32g474/`), và `5-firmware/src/hal_stm32g474/board_config.h` (chỉ đọc). Bảng tín hiệu ↔ chân: `1-schematic/so-do-chan-mcu.csv`; bảng 100 chân của vỏ: `1-schematic/stm32g474-lqfp100-chan.csv`.

- **Khớp datasheet:** 12 chân PWM, chân lỗi PWM (PA12), 9 kênh đo dòng/áp trên ADC1–ADC4, NTC2, 6 lệnh rơ-le, CAN, địa chỉ, LED, tiếp điểm phụ, PWM quạt (PB4).
- **Firmware sai, đã xác nhận bằng datasheet (không cần đổi phần cứng):**

| Tín hiệu | Chân | Firmware ghi | Datasheet |
|---|---|---|---|
| Áp DC− (VDCN) | PE10 | ADC5 kênh 8 | ADC3/4/5 **kênh 14** |
| Áp ra (VOUT) | PE11 | ADC5 kênh 9 | ADC3/4/5 **kênh 15** |
| Nhiệt 1 | PE12 | ADC5 kênh 10 | ADC3/4/5 **kênh 16** |
| Nhiệt 3 | PE9 | ADC5 kênh 7 | chỉ có **ADC3 kênh 2**, không có trên ADC5 |

  Các số kênh 7–10 mà firmware ghi thực ra thuộc chân PD10–PD13, là chân lệnh rơ-le K3–K6: nếu chạy nguyên như vậy, ADC sẽ đọc nhầm chân rơ-le thay cho điện áp bus.
- **Firmware chưa gán chân:** tốc độ quạt → đề xuất PB5 (có TIM3_CH2); cổng gỡ lỗi → đề xuất PC10/PC11 (USART3).
- **Chân VBAT (chân 6):** trước thiếu trong schematic; đã thêm và nối +3,3 V (13/12), ERC 0 lỗi.
- **PCB bo C:** footprint vi điều khiển nay dùng đúng số chân LQFP100 theo datasheet (trước là thứ tự tạm). Hình dạng pad vẫn là gần đúng (hàng pad cách tâm 8,0 mm thay vì theo hình khuyến nghị của hãng) — phải thay bằng footprint chuẩn trước khi đặt bo.
- **Kết quả dựng lại bo C với số chân thật và chân VBAT:** 203 linh kiện, 168 net, 2189 đoạn dây, 357 via; **DRC 0 vi phạm, 0 chân chưa nối** (lần dựng trước còn 2 vi phạm khe hở, lần này hết).
