# 04 — Layout: chia bo, đặt linh kiện, quy tắc đi dây

> Bản nháp trên máy cho mạch bus 880 V (ngưỡng quá áp 950 V; bản đầu tính cho 1100 V). **Phải được kỹ sư điện tử công suất duyệt và đối chiếu tiêu chuẩn trước khi đặt làm mạch.**

## 1. Chia bo

| Bo | Kích thước | Nội dung | Mức hoàn thành |
|---|---|---|---|
| **P1 — công suất + DC-link** | **414 × 400 mm** (bản rack 13/12; trước 460 × 385 rồi 470 × 400), 4 lớp, đồng 105 µm (3 oz), dày 2,4 mm, FR-4 CTI ≥ 600 | 3 mô-đun NPC (bắt vít từ mặt dưới, nằm trên tản nhiệt), 6 tụ film sát chân mô-đun, 24 tụ bus + 24 điện trở cân bằng, cầu chì DC, Hall DC, rơ-le nạp DC K5, rơ-le xả K6, 3 Hall AC, cọc ra cuộn cảm và ra contactor | **Có file KiCad PCB, đã đặt linh kiện, đi mạch lực, DRC 0 lỗi** |
| **P2 — lọc lưới + nạp mềm AC** | **325 × 205 mm**, 2 lớp 70 µm | MOV/GDT, tụ X2/Y2, 3 tụ lọc Cf 20 µF, rơ-le nạp mềm K2, đầu dây ra 3 điện trở nạp và 3 điện trở dập, lấy mẫu áp lưới sang bo S. Bo mắc rẽ nhánh, dòng 100 A không đi qua | **Có PCB, DRC 0 vi phạm** (mục 2b) |
| **G-A, G-B, G-C — driver cổng (3 bo cùng layout)** | **156 × 82 mm**, 4 lớp | 4 kênh driver cách ly + 4 nguồn cách ly, đứng thẳng trên P1, cắm vào hàng 9 chân X8/X9/X10 cạnh mỗi mô-đun | **Có PCB, DRC 0 vi phạm** (mục 2b) |
| **S — đo áp cách ly** | **206 × 104 mm**, 4 lớp | 6 kênh chia áp 2 MΩ (5 điện trở 2512 nối tiếp) + khuếch đại cách ly, 4 nguồn cách ly 5 V; nhận dây cao áp từ P1 (X7), P2 (X17) và cổng DC, trả tín hiệu vi sai về bo C | **Có PCB, DRC 0 vi phạm** (mục 2b) |
| **C — điều khiển** | 220 × 160 mm, 4 lớp | MCU, 10 kênh đo, bảo vệ cứng, logic khoá xung, CAN cách ly, lái 6 cuộn rơ-le/contactor, nguồn phụ; 13 giắc ra các bo khác | **Có PCB, DRC 0 vi phạm** (mục 2b) |
| Gắn khung (không trên bo) | — | K1, K3, K4, cuộn L1/L2, cuộn lọc đồng pha, 5 điện trở nạp/xả vỏ nhôm, quạt, nguồn 24 V | Trong bản bố trí tổng thể |

**Tách schematic theo bo (12/12/2026).** Mỗi linh kiện trong schematic có trường `Bo` (P1, P2, S, G-A, G-B, G-C, C hoặc KHUNG); trang 5 của schematic vẽ toàn bộ giắc nối giữa các bo. Danh sách linh kiện, netlist riêng và bảng chân giắc của từng bo nằm ở `1-schematic/theo-bo/` (sinh bằng `tools/tach_bo.py`). Số linh kiện: P1 90, P2 24, S 56, mỗi bo G 50, C 203, gắn khung 26. Phép kiểm tự động: 101 net đi qua từ hai bo trở lên, bo nào có chân trên net đó cũng có giắc — 0 lỗi.

Thay đổi so với bảng trên: cầu chì lưới 125 A, cuộn lọc đồng pha, điện trở dập Rd nằm trên khung (dòng 100 A không chạy qua bo P2; P2 chỉ mắc rẽ nhánh); phần đo áp chuyển từ "vùng đo áp bus" trên P1 sang bo S riêng. Bo P1 hiện **còn thiếu trên PCB** giắc lấy mẫu áp bus (X7) và ba giắc cho bo driver (X8–X10); các cọc và đầu dây khác đã đổi tên theo schematic (X1–X6), DRC vẫn 0 lỗi.

Bản bố trí tổng thể hiện hành: `4-vo/ban-ve-3-hinh-chieu.png` (khung rack 440 × 840 × 355). File `bo-tri-tong-the.png` (khung 800 × 520 mm) là bản đầu, không còn đúng.

> **Lưu ý 13/12:** cột "Nội dung" của bảng trên là của bản đầu. Nay cầu chì DC, cảm biến Hall, contactor K3–K6 gắn trên khung; có thêm bo R (rơ-le AC, 250 × 122). Nội dung từng bo hiện hành: các mục cập nhật cuối tài liệu này, hồ sơ 15 và 16. Việc cần sửa về driver và chống nhiễu: `19-driver-va-chong-nhieu-viec-can-sua.md`.

## 2. Bo P1 — file và cách kiểm

| File | Nội dung |
|---|---|
| `rb-acdc-p1.kicad_pcb` | Bo P1, mở bằng KiCad 10 |
| `rb-acdc-p1.kicad_dru` | 253 luật khoảng cách theo cặp lớp điện áp (sinh tự động) |
| `rb-acdc-p1.kicad_pro` | Gán 55 net vào 22 lớp điện áp |
| `p1-drc.rpt` | Báo cáo DRC của KiCad: **0 vi phạm, 0 chỗ chưa nối** (chạy lại 12/12 sau khi thêm X7–X10) |
| `p1-doi-chieu-net.txt` | Đối chiếu 216 chân trên bo với netlist schematic: **0 chân lệch** |
| `p1-vi-tri.csv` | Tọa độ 83 footprint |
| `p1-render-tren.png`, `p1-lop/*.svg` | Hình nhìn từ trên và 4 lớp đồng |

Sinh lại: `python tools/gen_pcb.py` rồi `kicad-cli pcb drc --refill-zones --save-board` (đứng ở thư mục `thiet-ke-20261212`, dùng Python của KiCad).

*(Đoạn này mô tả bản đầu; hiện trạng footprint xem mục "Cập nhật 13/12/2026 — hoàn thiện phần thiếu" ở cuối.)* **Footprint đều là hình giữ chỗ tự vẽ** (mô-đun 122 × 62 mm, tụ Ø35 chân cách 10 mm, Hall, rơ-le, cầu chì…). Khi chọn mã linh kiện thật phải thay kích thước theo datasheet rồi chạy lại DRC.

**Bổ sung 12/12/2026 trên P1:**

- **X7** — 3 đầu dây cao áp DCP / NP / DCN (cách nhau 20 mm) ở mép trái, đưa áp bus sang bo S. Mỗi đầu nối vào đúng mặt phẳng của nó.
- **X8, X9, X10** — hàng 9 chân cho bo driver G-A, G-B, G-C, đặt cách cột chân G/E của mô-đun 6 mm. Tám chân nối thẳng sang 8 chân G/E phụ của mô-đun bằng dây 0,6 mm dài dưới 20 mm; chân thứ 9 là DCP cho mạch DESAT của van trên cùng. Chân emitter lấy từ chân Kelvin của mô-đun, không lấy từ thanh cái lực.
- Luật khoảng cách giữa emitter van ngoài và nút pha cùng pha (E1–SW, SW–E3) đổi từ 12,5 mm xuống **6,3 mm**: điện áp đặt lên van trong Q2/Q3 bị đi-ốt kẹp ở nửa bus (550 V), không phải cả bus. Bo driver dùng cùng quy ước. **Kỹ sư cần xác nhận điểm này**, vì nó là chỗ duy nhất tôi nới luật so với bản trước.

Chưa có trên P1: giắc NTC của mô-đun, lỗ đỡ giữa giàn tụ, lớp phủ và nhãn cảnh báo.

## 2b. Các bo còn lại — file và cách kiểm (thêm 12/12/2026)

| Bo | File (trong `3-layout/`) | Footprint / net | Dây / via | Luật cách điện | KiCad DRC |
|---|---|---|---|---|---|
| G-A, G-B, G-C | `rb-acdc-g-a/b/c.kicad_pcb` | 50 / 43 mỗi bo | 395–411 đoạn / 96–100 via | 15 cặp lớp: 14 mm cao áp–hạ áp; 6,3 mm giữa hai đảo kề; 12,5 mm giữa đảo không kề | **0 vi phạm, 0 chỗ chưa nối** |
| S | `rb-acdc-s.kicad_pcb` | 56 / 59 | 220 / 33 | 88 cặp lớp: 14 mm tới hạ áp; 12,5 mm giữa 4 miền G/P/N/O; 6,3 mm pha–pha và nửa bus; 4 mm giữa hai nút kề của chuỗi chia áp | **0 / 0** |
| P2 | `rb-acdc-p2.kicad_pcb` | 27 / 22 | 98 / 1 | Mọi net lưới cách nhau ≥ 6,3 mm, dây 3 mm; cuộn rơ-le 24 V cách mạch lưới ≥ 14 mm | **0 / 0** |
| C | `rb-acdc-c.kicad_pcb` | 203 / 168 | 2035 / 342 | Toàn hạ áp (≤ 24 V): khe hở 0,2 mm, dây 0,25 mm | **0 / 0** |

Mỗi bo có kèm `.kicad_pro` (lớp net), `.kicad_dru` (luật khoảng cách), `-drc.rpt` (báo cáo DRC), `-vi-tri.csv` (toạ độ linh kiện), `-render.png` (hình nhìn từ trên).

**Cập nhật 13/12/2026.** Schematic thêm 17 cầu chì gắn khung (9 cầu chì nhánh, 8 cầu chì dây đo). Không bo nào đổi hình dạng hay linh kiện; chỉ tên net phía sau cầu chì đổi trên P2 (`FVG_*`, `FVC_*`) và S (`S_VG_*`, `S_DCP`, `S_NP`, `S_DCN`, `S_OUT_P`, `S_OUT_N`). Cả 7 bo đã được sinh lại từ netlist mới và chạy lại DRC: 0 vi phạm, 0 chỗ chưa nối; P1 đối chiếu 216 chân, lệch 0.

**Cách làm.** Bộ sinh nằm ở `tools/gen_pcb_g.py`, `gen_pcb_s.py`, `gen_pcb_p2.py`, `gen_pcb_c.py`, dùng chung thư viện `tools/pcblib.py`. Chạy bằng Python của KiCad, đứng ở thư mục `thiet-ke-20261212`.

- Phần cao áp của bo G và S: bộ đi dây tự viết, mỗi net chỉ được đi trong vùng của nó (đảo, hành lang chuỗi điện trở, dải chân tham chiếu). Khoảng cách điện do hình học vùng bảo đảm, rồi KiCad DRC kiểm lại bằng luật theo cặp lớp.
- Phần hạ áp của bo G và S, mạch lưới của P2, toàn bộ bo C: **Freerouting 2.6.0** (tải 12/12/2026 từ trang phát hành chính thức trên GitHub, đã đối chiếu SHA-256; nằm ở `tools/freerouting/`, chạy bằng OpenJDK 25 có sẵn trên máy). Một dải cấm chắn ngang khe cách ly để dây hạ áp không sang được vùng cao áp.
- Bo C mất khoảng 5 phút đi dây; chạy `gen_pcb_c.py --dung-lai` để dùng lại kết quả cũ, `--chi-dat` để chỉ đặt linh kiện.

**Những điểm phải biết trước khi dùng các bo này:**

1. **Footprint là hình giữ chỗ**, chưa theo datasheet. Sơ đồ chân MCU trên bo C là sơ đồ tạm (chỉ một cặp VDD/VSS); khi chốt chân bằng CubeMX phải đặt lại và đi dây lại.
2. **Bề rộng dây chưa tính theo dòng** trên bo G, S, C: mọi dây đều 0,25–0,3 mm, kể cả đường nguồn 24 V, 15 V và đường cổng IGBT (đỉnh vài ampe). Bản thật phải nới các đường này. Bo P2 dùng dây 3 mm cho ≤ 16 A, chưa tính dòng gợn qua tụ Cf.
3. **Đặt linh kiện bo C là xếp hàng tự động theo nhóm chức năng**, chưa tối ưu: tụ lọc nguồn chưa nằm sát chân MCU, thạch anh chưa sát chân dao động, mạch đo chưa được che chắn. Kết quả chứng minh mạch đi được trên 4 lớp ở cỡ 220 × 160 mm, không phải layout để sản xuất.
4. Bo S: 3 đầu dây cao áp đặt rời theo cột từng kênh (không phải giắc tiêu chuẩn); 2 lỗ bắt phía cao áp phải dùng **trụ nhựa**. Schematic bo S chưa có tụ lọc nguồn cho hai phía của khuếch đại cách ly — cần bổ sung ở schematic.
5. Bo G: đứng thẳng, cao 82 mm trên mặt P1 — phải đưa vào mô hình 3D để kiểm va chạm với vỏ. Lớp trong 2 phía hạ áp được Freerouting dùng làm lớp tín hiệu.
6. Rơ-le K2 trên P2 là hình giữ chỗ với cuộn dây đặt lệch sang cạnh (cách tiếp điểm ≥ 14 mm); loại rơ-le thật có thể khác, khi đó phải bố trí lại.
7. Khoảng cách 4 mm / 6,3 mm / 12,5 mm / 14 mm là giá trị thiết kế theo trí nhớ về IEC 62477-1 / 60664-1, chưa tra bảng gốc.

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

## Cập nhật 13/12/2026 (sau khi chốt bus 880 V, phương án B)

| Bo | Kích thước | Tình trạng | Ghi chú |
|---|---|---|---|
| S (đo áp) | 206 × 104 | DRC 0 vi phạm, 0 chân hở | Footprint thật |
| G-A/B/C (driver) | **156 × 82** (trước 120 × 82) | DRC 0 vi phạm, 0 chân hở | UCC21750 footprint thật (đường rò 8,1 mm); MGJ1D241505MPC theo datasheet, khoảng cách hai hàng 13,97 mm là suy ra — phải kiểm. Khe cách ly bo = 8 mm (giới hạn của linh kiện), có rãnh phay. Tụ, điện trở, diode vẫn là footprint chung |
| P2 (lọc lưới) | **325 × 205** (trước 325 × 170) | DRC 0 vi phạm, 0 chân hở | Thêm dải 35 mm phía dưới cho 3 cầu chì dây đo + giắc X17. Khoảng cách lưới ≥ 6,3 mm. Dây: 4 mm (dòng chính tụ lọc, nạp), 2 mm (nhánh X2/Y2/chống sét), 1 mm (dây đo sau cầu chì) |
| C (điều khiển) | 220 × 160 | Đang đi dây lại theo schematic 590 linh kiện | — |
| P1 (công suất) | 460 × 385 | **CHƯA cập nhật** — còn bản cũ (mô-đun giữ chỗ, còn Hall, K5/K6) | Vướng: (1) luật 12,5 mm giữa hai mạng chênh cả bus không khớp với khoảng cách chân thật của mô-đun Vincotech (khoảng 10 mm) → kỹ sư phải chốt khoảng cách chức năng; (2) chưa đọc được kích thước bao, lỗ bắt tản nhiệt và chiều nhìn của bảng toạ độ chân; (3) bo driver nay dài 156 mm, phải bố trí lại quanh mô-đun |
| Bo rơ-le AC (mới) | — | **CHƯA vẽ** | Toạ độ lỗ chân G9KA chưa đọc được; mạch hạ áp giữ cuộn chưa thiết kế; chờ chọn mã có/không tiếp điểm phụ |

File sản xuất trong `9-gia-cong/pcb/` là bản cũ, chưa xuất lại.

## Cập nhật 13/12/2026 (2) — sau khi đọc được bản vẽ datasheet (Poppler)

| Bo | Kích thước | Tình trạng | Ghi chú |
|---|---|---|---|
| S (đo áp) | 206 × 104 | DRC 0 vi phạm, 0 chân hở | Dựng lại theo schematic 594 linh kiện |
| G-A/B/C (driver) | 156 × 82 | DRC 0 vi phạm, 0 chân hở | Footprint MGJ1 đã đối chiếu với hình trang 17 (hai hàng cách 13,97 mm: đúng) |
| P2 (lọc lưới) | 325 × 205 | DRC 0 vi phạm, 0 chân hở | — |
| **P1 (công suất)** | **470 × 400** (trước 460 × 385) | **DRC 0 vi phạm, 0 chân hở**, đối chiếu 188 chân với netlist: 0 lệch | Làm lại, xem mục dưới |
| **R (rơ-le AC, mới)** | **250 × 122** | **DRC 0 vi phạm, 0 chân hở** | Xem mục dưới |
| C (điều khiển) | 220 × 160 | Xem dòng cuối tài liệu | — |

File sản xuất (Gerber, khoan, toạ độ) của S, G-A/B/C, P2, P1, R đã xuất lại vào `9-gia-cong/pcb/` bằng `tools/xuat_san_xuat.sh`.

### Bo P1 làm lại (`tools/gen_pcb.py`)

- **Mô-đun thật:** footprint 46 chân Vincotech flow2 theo bảng toạ độ trang 33, đặt quay 180° (hàng DC hướng về giàn tụ, hàng pha hướng về cọc AC). Lỗ Ø12 cho 2 tháp bắt vít tản nhiệt (cách nhau 93 mm), 4 lỗ Ø2,7 cho trụ bắt bo (lưới 82 × 39) kèm vùng cấm đồng bán kính 3,5 mm. Chân TM11/12/14/15 và hai chân nhiệt điện trở để hở.
- **Hướng đặt chân — đã đối chiếu 13/12 (bước 2):** hình "Outline" trang 33 datasheet vẽ mặt có chân, trụ bắt bo và tháp vít (không phải mặt đế), trục X sang phải, Y lên trên, gốc tại chân 23. Mô-đun nằm dưới P1, chân xuyên lên, nên nhìn từ mặt trên P1 chính là hình đó. `gen_pcb.py` đặt chân tại (35,45 − X ; Y − 18,45) với trục y của KiCad hướng xuống: đây là phép quay 180°, không lật gương → đúng. Vẫn nên in footprint tỉ lệ 1:1 và ướm mô-đun thật trước khi đặt bo.
- *(ghi chú cũ)* **Hướng đặt chân là điểm phải kiểm trước tiên:** tôi hiểu bảng toạ độ là hình nhìn từ phía chân (phía PCB) nên không lật gương. Nếu hiểu sai thì toàn bộ footprint bị lật. Phải đối chiếu với file 3D/CAD của hãng.
- **Thanh pha:** Ph1 và Ph2 của mô-đun nối nhau trên bo bằng mặt đồng 4 lớp rồi xuống cọc M6. Hai lớp trong nguyên vẹn (~55 mm), hai lớp ngoài bị dây cổng khoét. Ước IPC-2221: 131 A cho phép so với 85 A cần (1,5 lần) nếu chỉ tính hai lớp trong, đồng 105 µm.
- **Dây cổng:** 4 kênh đi xuống qua khe giữa các nhóm chân pha tới hàng 9 chân của bo driver. Kênh 1–3 trên mặt trên, kênh 4 (thế DCN) trên mặt dưới để cắt chéo kênh 3 ở lớp khác. Dây cổng dài 45–110 mm (pha B dài hơn 20 mm) — dài hơn mong muốn, do bo driver dài 156 mm; cần kỹ sư đánh giá điện cảm vòng cổng.
- **Bo driver:** đứng thẳng, song song cạnh dưới mô-đun. Bo dài 156 mm > bước mô-đun 140 mm nên bo pha B lùi xuống 20 mm so với A và C. Khe giữa hai bo driver kề nhau khoảng 20 mm trừ chiều cao linh kiện.
- **Chân 9 (DCP cho DESAT):** một dây 1 mm trên lớp In1 từ mặt phẳng DCP xuống hàng chân.
- **Bỏ khỏi bo:** cầu chì F4/F5, cảm biến Hall, K5/K6 (đã ra khung). X4, X5, X6 vẫn còn trong netlist bo P1 nhưng không đặt (chỉ là điểm nối dây cũ) — cần xoá khỏi schematic ở lần sửa sau.
- **Cọc DC:** X2.1 = DCP và X2.2 = DCN (M6, cách nhau 45 mm) đi ra cầu chì trên khung; X2.3 = OUT_P là cọc đỡ dây, không nối gì trên bo.

**Khoảng cách cách điện trên P1 — ANH HOÀI ĐÃ DUYỆT 13/12 phương án phíp CTI ≥ 600 (3,2 / 5,0 mm); hai con số chờ kỹ sư đối chiếu bảng gốc IEC 60664-1.** Chân mô-đun chỉ cách nhau 7,7 mm (nhóm chênh nửa bus, 440 V) và 10 mm (chênh cả bus, 880 V); trừ đường kính pad còn 5,3 mm và 7,7 mm. Luật cũ (phíp thường, nhóm vật liệu IIIa: 6,3 mm và 12,5 mm) không thể đạt ở chân mô-đun. Bản này dùng luật cho phíp CTI ≥ 600 (nhóm vật liệu I): 3,2 mm đến 630 V và 5,0 mm đến 1000 V, áp cho cả bo P1, và ghi "PHÍP CTI ≥ 600" lên bo. Các con số này là giá trị thiết kế nhớ theo IEC 60664-1, CHƯA ĐỐI CHIẾU bản tiêu chuẩn. Phương án khác: phíp thường + phay rãnh giữa các nhóm chân + phủ keo (rãnh cắt vào mặt phẳng DC xếp chồng, tăng điện cảm), hoặc đổi mô-đun.

### Bo R — rơ-le AC K1 (`tools/gen_pcb_r.py`)

- 3 × Omron G9KA-1A1B-E, lỗ chân theo hình trang 5 datasheet (2 rãnh 3,8 × 26 cách 31,7; 2 lỗ cuộn 1,8 × 3,0 cách 31; 2 lỗ tiếp điểm phụ 1,4 × 2,0 cách 10,7). Vị trí ngang của cặp lỗ tiếp điểm phụ là đo trên hình, không có kích thước ghi — phải kiểm bằng file CAD của Omron.
- Dòng chính: cọc M6 → mặt đồng 25 mm × 4 lớp × 105 µm → chân rơ-le. Ước IPC-2221 chịu 223 A so với 85 A cần.
- 3 điện trở giữ cuộn 100 Ω 5 W (mỗi rơ-le một cái), 3 tiếp điểm phụ nối tiếp, giắc 5 chân về bo C (+24V_SAFE, COIL_K1, COIL_K1H, +24V, K1_AUX).
- Cách điện: hai đầu tiếp điểm cùng pha 3,2 mm (bị giới hạn bởi rơ-le: hai rãnh cách nhau 5,7 mm); pha–pha 6,3 mm; lưới–hạ áp 14 mm.
- **Lệch với schematic:** schematic vẫn vẽ K1 là một ký hiệu và điện trở giữ là một ký hiệu "3 ×", thuộc nhóm KHUNG; bo R tự tách thành K1A/B/C, RHA/B/C, 6 cọc M6 và giắc XR1. Cần đưa bo R thành một bo riêng trong schematic ở lần sửa sau. Cọc M6 và giắc XR1 chưa có trong BOM.

### Bo C — kết quả cuối 13/12

Đi dây lại theo schematic 594 linh kiện (214 linh kiện, 173 mạng, 2390 đoạn dây, 379 via): **DRC 0 vi phạm, 0 chân hở.** Freerouting để lại 5 chỗ thiếu 0,02–0,055 mm so với luật 0,2 mm cạnh chân vi điều khiển; `pcblib.neckdown()` đã thu hẹp riêng 10 đoạn dây đó từ 0,3 xuống 0,18 mm và dịch 4 đầu mút 0,05 mm. Vì vậy bề rộng dây nhỏ nhất của bo C là 0,18 mm (khoảng cách nhỏ nhất vẫn 0,2 mm) — nằm trong khả năng thường của xưởng PCB nhưng phải ghi khi đặt hàng. File sản xuất đã xuất lại.

**Tất cả 9 bo (S, G-A, G-B, G-C, P2, P1, R, C) hiện DRC 0 vi phạm, 0 chân hở và khớp schematic 594 linh kiện**, trừ hai chỗ lệch đã nêu (X4/X5/X6 không đặt trên P1; bo R chưa là bo riêng trong schematic).

### Sau khi sửa schematic (13/12, cuối ngày)

Bo R nay là bo riêng trong schematic (K1, R33, X4, X5, X6); trên PCB tách thành K1A/B/C, R33A/B/C, cọc X4-1..3 (lưới vào) và X5-1..3 (ra cuộn cảm), giắc X6. P1 không còn linh kiện nào bị bỏ sót (79 linh kiện, đối chiếu 188 chân: 0 lệch). P1 và R đã dựng lại và xuất lại file; các bo khác không đổi netlist nên giữ nguyên.

### Bo P1 bản hẹp 414 × 400 (13/12, để vừa rack 19 inch)

Bước mô-đun 140 → 122 mm (MODX 85 / 207 / 329), mặt phẳng DC thu về x = 44…400, cọc DC X2 dời về x = 375, cọc AC X1 ở x = 93 / 215 / 337. Một dây DCP lớp trong của pha B phải né hàng chân driver pha A (đi vòng bên phải chân 8 của X8). Kết quả: 72 footprint, 44 mạng, đối chiếu 188 chân lệch 0, **DRC 0 vi phạm, 0 chân hở**; file sản xuất đã xuất lại. Schematic không đổi. Hệ quả cơ khí: ba bo driver chồng nhau 34 mm theo chiều dài (xem hồ sơ 16 mục 5).

## Bản D-1 (13/12/2026) — bo driver úp ngang, sửa bo P1

Anh Hoài chọn D-1 và T-1 (hồ sơ 22). Phần này thay cho mọi đoạn phía trên còn ghi bo driver 156 × 82 cắm đứng, hàng 9 chân, bo pha B lùi 20 mm.

### Bo driver G-A, G-B, G-C

| Mục | Giá trị |
|---|---|
| Kích thước | 116 × 99 mm, 4 lớp, 1,6 mm; bước mô-đun 122 mm nên hai bo kề nhau hở 6 mm |
| Vị trí | Úp ngang ngay trên mô-đun, song song P1, mặt dưới cách mặt P1 11 mm, 4 trụ nhựa M3 |
| Bố cục | Dải hạ áp trên (cấp 24 V cho 4 nguồn cách ly) – khe 8 mm – 4 đảo cao áp 20,5 mm xếp hàng, khe giữa đảo 6,5 mm – khe 8 mm – dải hạ áp dưới (IC driver, giắc X23/25/27). Hai dải hạ áp nối bằng dải dọc mép trái |
| Nối xuống P1 | Cụm chân cắm 9 cực, mỗi cực 2 chân (cực 9 một chân), đặt theo `tools/driver_d1.py` dùng chung cho cả hai bo |
| Điện áp DCP | Không còn trên bo driver (diode DESAT kênh 1 nằm trên P1) |
| Luật cách điện | Không đổi: hạ áp–đảo 8 mm, đảo kề 6,3 mm, đảo không kề 12,5 mm; rãnh phay dưới nguồn cách ly và IC driver |
| Kiểm | Cả ba bo: 49 footprint, 42 mạng, **DRC 0 vi phạm, 0 chân hở** |

### Bo P1

- Bỏ hàng 9 chân dài 156 mm và 8 đường cổng dài 45–110 mm, rộng 0,5 mm của mỗi pha.
- Thêm cụm chân cắm sát chân cổng. Đường cổng trên lớp mặt, đường phát ngay dưới trên lớp trong thứ nhất. Kênh 1–3: dài 5–9 mm, rộng 0,8–1,2 mm. Kênh 4: dài 42 mm, rộng 2 mm, hai lớp chồng khít.
- Đôi diode DESAT kênh 1 (D7, D15, D23): catot vào mặt phẳng DCP sát chân DC+, anot ra cực 9.
- Giắc XT1–XT3 cho NTC trong mô-đun: dự phòng, coi như cao áp, không nối về bo C.
- 24 điện trở cân bằng dời ra dải mép sau bo (y 3–17 mm), ngoài hầm gió giàn tụ. Đường điểm giữa của nửa trên đi lớp dưới, nửa dưới đi lớp trên. Mặt phẳng DC kéo dài tới dải này.
- Thêm 12 lỗ trụ nhựa cho bo driver; 3 lỗ giữa giàn tụ và 2 lỗ cạnh hầm gió; lỗ bắt (230, 8) cũ thay bằng hai lỗ (66, 10) và (372, 10).
- Kiểm: 96 footprint, 53 mạng, đối chiếu 194 chân với schematic lệch 0; **DRC 0 vi phạm, 0 chân hở**.

### Các điểm hở đã xử lý (13/12/2026, lượt 2)

| Điểm | Kết quả |
|---|---|
| Đường cổng trên bo driver rộng 0,3 mm | Đã nới lên 0,8 mm ở mọi đoạn còn đủ khoảng cách: 206/351 đoạn (pha A), 177/360 (B), 184/345 (C). Các đoạn còn 0,3 mm là đoạn sát chân IC hoặc chạy kề nhau trên lưới 0,5 mm. DRC 0 vi phạm, 0 chân hở cả ba bo |
| Chiều cao mô-đun | Bản vẽ vỏ của hãng (Flow2-4T13): mặt dưới bo cách tản nhiệt 12 mm — đúng với mô hình. Tháp vít nhô 2,3 mm, đầu chân nhô 2,8 mm trên mặt P1 (bo 2,4 mm); tấm cách điện ở 7 mm, bo driver ở 11 mm |
| Chân TM11, TM12, TM14, TM15 | Datasheet trang 34: bốn điểm đo nội bộ, mang điện áp cao (TM11 = cực phát T11; TM14 = nút kẹp trên; TM12 = cực phát T14; TM15 = nút kẹp dưới). Để hở, không nối. Đã gán cấp điện áp trên P1 để DRC kiểm khoảng cách: 0 vi phạm |
| Ổ cắm bo–bo | Ổ cắm 2,54 mm thân cao 8,5 mm có bán (đã tra). Mỗi pha: 4 ổ 2×2 + 1 ổ đơn. Tổng 11 mm khi ghép với hàng chân thân 2,54 mm là kích thước chuẩn theo trí nhớ, **chưa thấy datasheet ghi**: đo trên linh kiện thật |
| Vết rạch trên mặt phẳng DC do đường điểm giữa tụ | Đánh giá hình học (chưa mô phỏng): các đường chạy dọc theo chiều dòng DC từ tụ về mô-đun nên dòng không phải vòng qua; chỉ nằm trên hai lớp ngoài, hai lớp trong còn nguyên. Ảnh hưởng tới điện cảm vòng chuyển mạch ước là nhỏ |
| Lỗ luồn tua vít siết vít mô-đun | Đã thử thêm 2 lỗ 7 mm trên bo driver: **không đi dây được** (chặn đường +15 V của đảo 1 và đảo 4). Bỏ. Siết lại vít thì rút bo driver (4 đai ốc nhựa) |
| Hạ sàn điều khiển 25 mm | Không làm: vỏ vẫn là 8U. Muốn xuống 7U phải bớt 45 mm, giàn tụ cao 70 mm và hầm gió không cho phép |
| File sản xuất | P1 và ba bo G đã xuất lại sau lần sửa cuối |

### Vẫn chưa kiểm được trên máy

- Chiều cao ghép thật của ổ cắm và hàng chân (11 mm).
- Điện cảm vòng cổng và vòng chuyển mạch: mọi con số là ước lượng, cần đo xung kép.
- Kế hoạch thử xung kép cho bản D-1: tài liệu 19 mục 9.

## Cập nhật 13/12/2026 — hoàn thiện phần thiếu (hiện trạng 8 bo)

| Bo | Kích thước | Kiểm luật | Footprint giữ chỗ | Ghi chú |
|---|---|---|---|---|
| P1 | 414 × 400 | 0 vi phạm, 0 chân hở | Không | Diode DESAT = 2 thân SMA nối tiếp theo datasheet Vishay BYG23T |
| P2 | 325 × 205 | 0 / 0 | Không | Bỏ rơ-le K2, giắc X13, X16; 27 linh kiện |
| S | 206 × 104 | 0 / 0 | Không | Không đổi |
| R | 250 × 122 | 0 / 0 | Không | Không đổi |
| G-A, G-B, G-C | 116 × 99 | 0 / 0 | Không | Diode DESAT như P1 |
| C | 220 × 160 | 0 / 0 (2 đoạn dây thu hẹp còn 0,18 mm) | Không | Công tắc địa chỉ = DIP-8 xuyên lỗ chuẩn |

Chưa đối chiếu bản vẽ hãng: giắc bước 3,0 mm (Molex / Würth), giắc Würth WR-BHD, cọc REDCUBE, SOT-23, SOT-223, thạch anh, tụ Y2, ống phóng khí, điện trở trục PR02 (bước chân trên bo 17,5 mm; theo trí nhớ thân PR02 hợp bước 15 mm — phải kiểm). Vì vậy dòng chữ "footprint giữ chỗ — chưa được kỹ sư duyệt" trên các bo vẫn giữ. File sản xuất trong `9-gia-cong/pcb/` đã xuất lại cho cả 8 bo; ảnh 3D ở `3-layout/rb-acdc-*-3d.png`.

**Sửa 13/12 (đối chiếu datasheet TDK):** 6 tụ film C13–C18 trên P1 đổi footprint từ chân 27,5 mm / thân 32 × 15 sang chân 37,5 mm / thân 42 × 30 (cao 45), tâm dời từ y 228 lên y 216 và hai tụ mỗi pha cách tâm mô-đun ±23 mm. Cách cạnh bo driver 7 mm. Vòng dẫn tụ → chân DC mô-đun dài thêm khoảng 12 mm: điện cảm vòng tăng, **chưa tính lại quá áp khi cắt**. DRC 0/0.
