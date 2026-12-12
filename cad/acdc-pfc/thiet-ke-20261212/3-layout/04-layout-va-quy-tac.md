# 04 — Layout: chia bo, đặt linh kiện, quy tắc đi dây

> Bản nháp trên máy cho mạch tới 1100 V. **Phải được kỹ sư điện tử công suất duyệt và đối chiếu tiêu chuẩn trước khi đặt làm mạch.**

## 1. Chia bo

| Bo | Kích thước | Nội dung | Mức hoàn thành |
|---|---|---|---|
| **P1 — công suất + DC-link** | 460 × 385 mm, 4 lớp, đồng 105 µm (3 oz), dày 2,4 mm | 3 mô-đun NPC (bắt vít từ mặt dưới, nằm trên tản nhiệt), 6 tụ film sát chân mô-đun, 24 tụ bus + 24 điện trở cân bằng, cầu chì DC, Hall DC, rơ-le nạp DC K5, rơ-le xả K6, 3 Hall AC, cọc ra cuộn cảm và ra contactor | **Có file KiCad PCB, đã đặt linh kiện, đi mạch lực, DRC 0 lỗi** |
| P2 — lọc lưới + soft start AC | ~150 × 240 mm, 2 lớp 70 µm | Cầu chì AC, MOV/GDT, tụ X/Y, K2, giắc ra 3 điện trở nạp, Cf + Rd, lấy mẫu áp lưới | Mới có vị trí trong bản bố trí tổng thể |
| G1–G3 — driver cổng (3 bo giống nhau) | ~120 × 70 mm, 4 lớp | 4 kênh driver cách ly + 4 nguồn cách ly, cắm đứng lên 8 chân G/E của mỗi mô-đun | Mới có vị trí |
| **S — đo áp cách ly (bo mới, thêm 12/12)** | ~150 × 100 mm, 4 lớp (ước) | 6 kênh chia áp 2 MΩ + khuếch đại cách ly, 4 nguồn cách ly 5 V; nhận dây cao áp từ P1, P2 và cổng DC, trả tín hiệu vi sai về bo C qua cáp dẹt | **Chưa có PCB** |
| C — điều khiển | ~160 × 120 mm, 4 lớp | MCU, bảo vệ cứng, đo lường phía thấp áp, CAN-FD, nguồn phụ, điều khiển rơ-le | Mới có vị trí |
| Gắn khung (không trên bo) | — | K1, K3, K4, cuộn L1/L2, cuộn lọc đồng pha, 5 điện trở nạp/xả vỏ nhôm, quạt, nguồn 24 V | Trong bản bố trí tổng thể |

**Tách schematic theo bo (12/12/2026).** Mỗi linh kiện trong schematic có trường `Bo` (P1, P2, S, G-A, G-B, G-C, C hoặc KHUNG); trang 5 của schematic vẽ toàn bộ giắc nối giữa các bo. Danh sách linh kiện, netlist riêng và bảng chân giắc của từng bo nằm ở `1-schematic/theo-bo/` (sinh bằng `tools/tach_bo.py`). Số linh kiện: P1 90, P2 24, S 56, mỗi bo G 50, C 203, gắn khung 26. Phép kiểm tự động: 101 net đi qua từ hai bo trở lên, bo nào có chân trên net đó cũng có giắc — 0 lỗi.

Thay đổi so với bảng trên: cầu chì lưới 125 A, cuộn lọc đồng pha, điện trở dập Rd nằm trên khung (dòng 100 A không chạy qua bo P2; P2 chỉ mắc rẽ nhánh); phần đo áp chuyển từ "vùng đo áp bus" trên P1 sang bo S riêng. Bo P1 hiện **còn thiếu trên PCB** giắc lấy mẫu áp bus (X7) và ba giắc cho bo driver (X8–X10); các cọc và đầu dây khác đã đổi tên theo schematic (X1–X6), DRC vẫn 0 lỗi.

Bản bố trí tổng thể: `bo-tri-tong-the.png` (khung 800 × 520 mm, gió thổi một chiều).

## 2. Bo P1 — file và cách kiểm

| File | Nội dung |
|---|---|
| `rb-acdc-p1.kicad_pcb` | Bo P1, mở bằng KiCad 10 |
| `rb-acdc-p1.kicad_dru` | 253 luật khoảng cách theo cặp lớp điện áp (sinh tự động) |
| `rb-acdc-p1.kicad_pro` | Gán 55 net vào 22 lớp điện áp |
| `p1-drc.rpt` | Báo cáo DRC của KiCad: **0 vi phạm, 0 chỗ chưa nối** |
| `p1-doi-chieu-net.txt` | Đối chiếu 184 chân trên bo với netlist schematic: **0 chân lệch** |
| `p1-vi-tri.csv` | Tọa độ 83 footprint |
| `p1-render-tren.png`, `p1-lop/*.svg` | Hình nhìn từ trên và 4 lớp đồng |

Sinh lại: `python tools/gen_pcb.py` rồi `kicad-cli pcb drc --refill-zones --save-board` (đứng ở thư mục `thiet-ke-20261212`, dùng Python của KiCad).

**Footprint đều là hình giữ chỗ tự vẽ** (mô-đun 122 × 62 mm, tụ Ø35 chân cách 10 mm, Hall, rơ-le, cầu chì…). Khi chọn mã linh kiện thật phải thay kích thước theo datasheet rồi chạy lại DRC.

Chưa có trên P1: chuỗi điện trở đo áp bus + khuếch đại cách ly (đã chừa vùng bên trái), giắc NTC của mô-đun, lỗ đỡ giữa giàn tụ, lớp phủ và nhãn cảnh báo.

## 3. Cách xếp lớp và vòng chuyển mạch

- Vùng DC-link xếp chồng 4 lớp: **mặt trên = NP, lớp trong 1 = DCP, lớp trong 2 = DCN, mặt dưới = NP**. DCP và DCN nằm sát nhau ở lớp trong nên điện cảm vòng nhỏ; hai mặt ngoài cùng là điểm giữa nên điện áp lộ ra bề mặt chỉ còn 550 V thay vì 1100 V.
- Mỗi mô-đun có 2 tụ film 2,2 µF (DCP–NP và NP–DCN) đặt cách chân DC của mô-đun ~25 mm. Vòng chuyển mạch tần số cao khép qua tụ film, không qua giàn tụ điện phân.
- Đường AC của mỗi pha đi bằng mảng đồng trên cả 4 lớp, rộng 52 mm (≈ 73 A rms liên tục).
- Chân emitter Kelvin (E2, E4) chỉ đi lên bo driver, không nối vào mảng lực trên P1.
- Bo driver cắm ngay trên chân cổng; chiều dài dây cổng dưới 30 mm.

## 4. Khoảng cách cách điện đang dùng (giá trị thiết kế)

Giả thiết: quá áp cấp III, ô nhiễm cấp 2, vật liệu nhóm IIIa (FR-4), độ cao ≤ 2000 m, không tính lớp phủ. Các số dưới lấy theo cách làm của IEC 62477-1 / IEC 60664-1 **theo trí nhớ, chưa tra bản tiêu chuẩn hiện hành** — kỹ sư phải đối chiếu lại.

| Cặp | Chênh áp lớn nhất | Khoảng cách trên mặt ngoài | Lớp trong |
|---|---|---|---|
| DCP ↔ DCN; nút pha ↔ DCP/DCN; pha ↔ pha | 1100 V | **12,5 mm** | 2,0 mm |
| DCP ↔ NP, NP ↔ DCN | 550 V | **6,3 mm** | 2,0 mm |
| Điểm giữa chuỗi tụ ↔ cực kề | 275 V | 3,2 mm | 2,0 mm |
| Hai đầu sơ cấp Hall cùng pha | gần 0 | 3,2 mm | 2,0 mm |
| **Mạch lực ↔ mạch điều khiển (cuộn rơ-le, tín hiệu)** | cách điện tăng cường | **14 mm** | 14 mm |
| Đồng ↔ mép bo | — | 3 mm | 3 mm |

Luật được sinh từ dải điện thế của từng net (so với điểm giữa) nên tự chặt hơn khi hai net có thể lệch xa nhau. Cách tính này thiên về an toàn; ví dụ chân emitter van ngoài và nút pha cùng một pha được coi là 1100 V dù lúc chạy bình thường chỉ 550 V.

Còn phải làm: khe phay giữa các cực 1100 V nếu muốn thu nhỏ bo; kiểm tra khoảng cách qua không khí tới tản nhiệt và vỏ (nối đất); kiểm tra độ dày điện môi giữa lớp DCP và DCN; phủ bảo vệ.

## 5. Quy tắc đi dây và đặt linh kiện

1. Đường lực đi một chiều: lưới → P2 → K1 → L2 → L1 → P1 → contactor DC. Không vòng lại, không đi chéo qua vùng điều khiển.
2. Mạch đo và điều khiển nằm ở vùng riêng, cách mọi đồng mang điện lực ≥ 14 mm; tín hiệu qua hàng rào chỉ bằng linh kiện cách ly có chứng nhận cách điện tăng cường cho ≥ 1100 V làm việc.
3. Cáp Hall và cáp PWM đi máng riêng, vuông góc với thanh cái AC, xoắn đôi từng cặp.
4. Tụ bus không đặt trên tản nhiệt và không sát cuộn cảm; chừa khe gió giữa các hàng tụ.
5. Mỗi kênh driver: tụ nguồn +15/−8 V sát IC, vòng cổng–emitter nhỏ nhất, không có mảng đồng của kênh khác nằm dưới.
6. Mỗi tụ bus có điện trở cân bằng riêng ngay cạnh; điểm giữa mỗi chuỗi là một đảo đồng riêng.
7. Điện trở nạp/xả gắn khung nhôm, nối về bo bằng đầu dây; dây 1100 V dùng loại cách điện ≥ 1,8 kV DC.
8. Mọi cọc bắt vít lực dùng vòng đệm vênh, ghi mô-men siết trên bản vẽ lắp.
9. In trên bo: cảnh báo điện áp cao, thời gian chờ xả, tên cực DCP/NP/DCN.

## 6. Làm mát

Tổn hao bán dẫn ~1,06 kW ở 50 kW, tới ~1,27 kW khi lưới thấp (mô phỏng, thông số giả định). Ba mô-đun chung một tản nhiệt nhôm cánh, cần ≤ 0,03 K/W với gió cưỡng bức từ 3 quạt 120 mm. Cuộn L1 (ước ~170–240 W đồng + lõi) nằm trong cùng luồng gió, phía trước tản nhiệt. NTC trong từng mô-đun đưa về bo điều khiển để giảm công suất và cắt quá nhiệt. Tính sơ bộ và yêu cầu vỏ: `05-tinh-nhiet-va-vo.md` (Tj ước 111 °C; nên dùng 4 quạt thay vì 3).

## 7. BOM

- Theo loại: `../bom-theo-loai.csv` (127 dòng, 511 linh kiện, ghi yêu cầu kỹ thuật thay cho mã hãng).
- Từng linh kiện: `../1-schematic/bom-day-du.csv`.
