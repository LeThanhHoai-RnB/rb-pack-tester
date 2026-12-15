# TÓM TẮT — Thiết kế tầng AC→DC cho trạm test pack Red-Blue (bản 12/12/2026)

> **Đây là bản thiết kế trên máy cho mạch điện áp cao (bus 1100 V).** Chưa có gì được chế tạo hay đo thử. Phải được kỹ sư điện tử công suất duyệt và thử phần cứng từng bước trước khi làm mạch.
> Không nạp firmware, không gửi lệnh nào tới tủ thật trong quá trình làm. Không commit vào git.

## Tách schematic theo từng bo (bổ sung 12/12/2026)

Schematic đã được tách theo 7 bo mạch: P1 (công suất + tụ bus), P2 (lọc lưới + nạp mềm AC), S (đo áp cách ly — bo mới), G-A/G-B/G-C (driver cổng), C (điều khiển), cộng nhóm linh kiện gắn khung. Mỗi linh kiện mang trường `Bo`; trang 5 vẽ 38 giắc nối giữa các bo. ERC 0 lỗi, 549 linh kiện; kiểm giao tiếp giữa các bo 0 lỗi. Kết quả theo từng bo ở `1-schematic/theo-bo/`. Đây vẫn là một bộ schematic chung có gắn nhãn bo, chưa phải 7 dự án KiCad riêng; trang 1 còn vẽ lẫn P1, P2 và linh kiện gắn khung. PCB mới có P1 (còn thiếu 4 giắc mới); P2, S, G, C chưa có PCB. Phần mềm điều khiển chưa viết.

## 1. Kết quả chính

Bộ chỉnh lưu tích cực 3 pha, hai chiều, 50 kW, cấu trúc **3 mức NPC**, bus DC **1100 V tách đôi ±550 V**, đóng cắt 16 kHz, lọc: 300 µH / 20 µF / điện cảm rò của biến áp cách ly (cuộn 50 µH đã bỏ 13/12/2026).

| Pha | Đã có | Trạng thái kiểm |
|---|---|---|
| 1. Sơ đồ | Sơ đồ khối; schematic KiCad 5 trang, 587 linh kiện (số tại 13/12/2026) (lực, driver cổng, đo lường + bảo vệ, điều khiển, giắc nối giữa các bo) | KiCad ERC: 0 lỗi; netlist 373 net, không net nào một chân |
| 2. Mô phỏng | Soft start AC/DC và xả tụ (ngspice); vòng kín PLL + dòng + áp ở nạp và trả lưới, bước tải, THD, PF, gợn bus, dòng qua van, tổn hao (mô hình Python tự viết) | PF 0,9998; THD 0,64–0,71 % ở 50 kW; bus 1091–1112 V khi bước tải; hiệu suất ước ~96,6 % khi cộng đủ tổn hao (mục tiêu 97 % chưa chắc đạt). Kiểm chéo Python ↔ ngspice ở cả vòng hở và vòng kín: lệch khoảng 1 % ở xác lập, 1–2 V ở đáp ứng bus |
| 3. Layout | Bản bố trí tổng thể; bo công suất + DC-link (P1) dạng KiCad PCB; quy tắc cách điện và đi dây; BOM theo loại | KiCad DRC trên P1: 0 vi phạm, 0 chỗ chưa nối; 184 chân khớp netlist |

| 4. Vỏ | Bố trí cơ khí mô-đun 680 × 800 × 300 mm, ~102 kg, vỏ thép 1,5 mm, IP20, 4 quạt thổi trước ra sau; bản vẽ 3 hình chiếu và mô hình 3D STEP | Kiểm va chạm 89 khối: 0 cặp chồng lấn. Chỉ là khối hộp bao, chưa có bản vẽ chế tạo; cần kỹ sư cơ khí duyệt |

## 2. Lấy từ ảnh và firmware A9 (chỉ ở mức ý tưởng)

- Kiến trúc 3 mức NPC với bus ~1100 V có điểm giữa (thấy trên sơ đồ in ở vỏ mô-đun và 3 cực của bo tụ).
- Trình tự khởi động nạp AC → đóng tiếp điểm chính → nâng bus → nạp DC → đóng contactor.
- Danh sách bảo vệ và thông số cấu hình (quá/thấp áp lưới, lệch tần, quá dòng bus, quá nhiệt, soft start lỗi).
- Cách chia bo: lực, tụ, driver theo pha, điều khiển.

Chi tiết và phần "chưa biết": `01-khao-sat-A9.md`. Một điểm báo cáo cũ ghi sai (mô-đun "nửa cầu") đã được sửa theo ảnh.

## 3. Thiết kế mới của Red-Blue

Toàn bộ trị số, sơ đồ, thuật toán và layout: lọc LCL và dập cộng hưởng; giàn tụ 6 chuỗi × 2 nối tiếp mỗi nửa; soft start AC 22 Ω, DC 220 Ω, xả 1 kΩ qua rơ-le thường đóng; driver cách ly có DESAT; đo áp cách ly 6 kênh; bảo vệ cứng (quá dòng ±190 A, quá áp 620 V mỗi nửa, khóa van ngoài trước van trong); vòng E-STOP cắt nguồn cuộn contactor; MCU STM32G474; điều khiển có bù tải, bù dead-time, cộng hưởng bậc 6, cân bằng điểm giữa; bo P1 với mặt phẳng DCP/NP/DCN xếp chồng. Không dùng mạch, layout, mã hay mã linh kiện riêng của hãng làm A9.

Thay đổi so với `HW-01-acdc-pfc.md`: bus 800 V → 1100 V và cầu 2 mức SiC → 3 mức NPC, vì tầng DC/DC hạ áp cần bus cao hơn pack 1000 V (lý do ở `02-thong-so-va-tinh-toan.md`). Anh Hoài đã chốt ngày 12/12/2026: **50 kW mỗi mô-đun, bus 1100 V**.

## 4. Chưa kiểm chứng — kỹ sư cần xem

0. **Cách ly với pack: anh Hoài chốt dùng biến áp cách ly 50 Hz phía lưới (12/12/2026)**, 63 kVA mỗi mô-đun, thứ cấp nổi (`02`, mục 4). Đã mô phỏng lại với điện cảm rò uk 4–8 %: bộ điều khiển ban đầu dao động ở chế độ nạp với uk 6 %, đã sửa trong thuật toán và nay ổn định (THD ≤ 0,6 %); đỉnh dòng quá độ xấu nhất 182 A khi tải đổi tức thời; anh Hoài chốt giới hạn dốc công suất 10 MW/s ở tầng DC/DC, khi đó đỉnh còn 127 A (`2-mo-phong/03`, mục 2b). Hiệu suất cả cụm ước còn 94,5–95 %. **Chống tách đảo** khi trả lưới: phần cứng có, firmware chưa viết, chưa mô phỏng.

1. **Dòng gợn tụ bus ~7,9 A rms mỗi tụ**: sát hoặc vượt khả năng tụ 1000 µF/400 V thông thường. Chưa chốt loại tụ/số chuỗi.
2. Thông số tổn hao IGBT là giả định → hiệu suất (~96,6 %) và nhiệt chỉ là ước lượng. Tính nhiệt sơ bộ cho Tj ≈ 111 °C với điều kiện tản nhiệt ≤ 0,03 K/W; 3 quạt có thể thiếu, nên tính 4 (`3-layout/05`).
2b. **Vỏ thiết bị mới ở mức khái niệm** (`4-vo/06-vo-thiet-bi.md`): kích thước linh kiện là ước lượng, chưa có bản vẽ tôn, chưa tính bền, chưa mô phỏng luồng khí; đường cáp từ cuộn L1 lên bo P1 còn dài, có thể phải xoay lại bo.
2c. Cuộn L1 đã nâng yêu cầu bão hòa lên ≥ 200 A (đỉnh quá độ mô phỏng 165 A).
3. Các khoảng cách cách điện (12,5 / 6,3 / 14 mm…) ghi theo trí nhớ về IEC 62477-1 / 60664-1, chưa tra bản tiêu chuẩn.
4. Footprint trên P1 là hình giữ chỗ; chưa chọn mã linh kiện thật.
5. **Cả 7 bo đã có PCB (12/12/2026), KiCad DRC 0 vi phạm, 0 chỗ chưa nối trên từng bo**: P1 (thêm giắc X7–X10), P2, S, G-A/B/C, C. Đây là bản chứng minh đi được mạch và giữ đủ khoảng cách điện, chưa phải bản sản xuất: footprint giữ chỗ, sơ đồ chân MCU tạm, bề rộng dây chưa tính theo dòng, bo C đặt linh kiện tự động. Chi tiết và 7 điểm cần biết ở `3-layout/04-layout-va-quy-tac.md` mục 2b. Tín hiệu và chân giắc bo C không đổi so với `1-schematic/theo-bo/giao-tiep-giua-cac-bo.md`.
5b. **Đấu nối giữa các bo (13/12/2026)**: 53 cáp / 188 lõi + 3 chỗ cắm bo–bo, 127 net liên thông, 0 lỗi so với netlist. Schematic thêm **17 cầu chì gắn khung** (FB1–FB9 cho các nhánh 2,5 mm² rẽ từ mạch 125 A, FS1–FS8 cho dây lấy mẫu cao áp sang bo S); nay có 566 linh kiện, ERC 0 lỗi. Tên net sau cầu chì đổi trên bo P2 và S; **bo C không đổi tín hiệu hay chân giắc**; thêm cầu đấu XT1 12 cực ngoài bo. Còn mở: đoạn dây điện trở nạp AC về K1 chưa có cầu chì; cỡ cầu chì nhánh chưa phối hợp với MOV; chưa biết nguồn phụ 24 V lấy điện từ đâu; giắc quạt J8 chỉ có một đường cho 4 quạt. Xem `6-dau-noi/07-dau-noi-va-danh-sach-cap.md`.
5c. **Mô hình 3D cập nhật (13/12/2026)**: kích thước bo thật, thêm bo S, cầu chì, điện trở dập; 81 khối, 0 chồng lấn, vẫn 680 × 800 × 300 mm, ~109 kg. Bo P2 phải nằm ngang trên giá đỡ. Thanh cái mới ở mức chọn tiết diện (`4-vo/08-thanh-cai.md`): 7 thanh ngắn, phần lưới còn lại giữ cáp mềm; chưa có bản vẽ gia công, chưa có trong mô hình 3D.
5d. **Làm mát, quạt, cách điện (13/12/2026)** — `7-lam-mat/09-lam-mat-quat-cach-dien.md`. Mô hình giải tích (không phải CFD): tản nhiệt cánh dày đặc 98 cánh đạt ~0,023 K/W, mối nối IGBT ~102 °C ở trường hợp xấu nhất; tản nhiệt đùn thường không đủ. Tầng trên (tụ bus, driver) chưa có gió → đề xuất thêm 2 quạt 80 mm. Mạch quạt bo C (MOSFET 3 A, cầu chì chung 5 A) không đủ cho 6 quạt → dùng quạt 4 dây lấy điện thẳng từ nguồn phụ, bo C chỉ điều tốc qua J8.2 (cực máng hở). **Lưu ý cho firmware: mức PWM bị đảo, tốc độ quạt = 1 − độ rộng xung Q19; J8.3 chỉ báo tốc độ quạt số 1; nên thêm cảnh báo lệch nhiệt giữa 3 NTC > 12 K.** Bo C không đổi mạch hay chân giắc. Nguồn phụ nên 240 W thay vì 150 W. Cách điện: khe 14 mm cao áp–hạ áp đủ nếu mỗi cực bus ≤ 630 V so với đất, không đủ nếu hệ nổi; phụ thuộc quyết định vị trí cách ly (chưa chốt).
5e. **Nối đất và vị trí biến áp (13/12/2026)** — anh Hoài xác nhận lại phương án B. `02` mục 4 có thêm sơ đồ nối đất: thứ cấp biến áp + bus + pack là một mạng nổi, điểm giữa bus không nối đất, cần một bộ giám sát cách điện (chưa thiết kế). Hệ quả: khe 14 mm cao áp–hạ áp trên bo G, S, P2 không đủ cho cách điện tăng cường ở 1100 V so với đất → việc cho lần sửa PCB sau. Nguồn phụ 24 V lấy từ phía sơ cấp. Biến áp đặt ngoài vỏ mô-đun. Thông số biến áp vẫn là giả định.
5f. **Năm đề xuất anh Hoài duyệt 13/12/2026 — đã đưa vào thiết kế:** (1) thêm cầu chì FB10–FB12 cho dây về của điện trở nạp AC; (2) đoạn dây trước cầu chì giữ nguyên, cầu chì dây đo sẽ lên bo ở lần sửa PCB sau; (3) chống sét chính đặt ở sơ cấp biến áp (ngoài mô-đun, chưa chọn mã); (4) **bỏ ba cuộn 50 µH phía lưới L1/L3/L5** — bộ lọc nay là điện cảm rò biến áp + 20 µF + 300 µH, điều kiện uk ≥ 4 %; (5) nguồn phụ 240 W lấy 230 V từ sơ cấp biến áp. Số liệu mới: schematic 566 linh kiện, ERC 0 lỗi; **netlist cả 7 bo không đổi, không phải làm lại PCB**; 55 cáp / 191 lõi, 0 lỗi; 3D 89 khối, 0 chồng lấn, ~102 kg (đã thêm nguồn phụ kiểu ray DIN, giá cầu chì lưới, giắc 230 V). **Lưu ý cho firmware: thông số bộ lọc phía lưới đổi (không còn 50 µH); bo C không đổi tín hiệu hay chân.** Các con số 53/54 cáp, 81/83 khối, ~109 kg và "lọc 300 µH / 20 µF / 50 µH" ở các mục trên là của trạng thái trước.
5g. **Thiết bị ngoài mô-đun (13/12/2026)** — `10-thiet-bi-ngoai-mo-dun.md`: bảng yêu cầu biến áp gửi nhà cung cấp (uk 4–6 % là bắt buộc), áp-tô-mát 100 A, chống sét loại 2 ở sơ cấp, nguồn phụ 240 W kiểu ray DIN, kiểm phối hợp cầu chì nhánh varistor (giữ 20 A). Varistor trên bo P2 đổi sang đĩa 20 mm 10 kA cho khớp footprint; bo P2 dựng lại, DRC 0. Mã linh kiện là ứng viên, chưa đọc datasheet chính hãng; số I²t cầu chì là theo trí nhớ.
5h. **Ghép 4 kênh chung bus DC — anh Hoài chốt 13/12/2026:** 4 mô-đun, mỗi mô-đun một thứ cấp biến áp riêng, DC+ và DC− nối chung, 4 pack nối điện với nhau (yêu cầu 18b). Thiết kế mô-đun chưa sửa gì. Hệ quả để kỹ sư xem ở `02` mục 4: một mạng nổi cho cả cụm, giám sát cách điện chung và xung đột với 4 BMS (chưa thiết kế), năng lượng sự cố gấp 4, cầu chì và contactor DC từng kênh. **Cho firmware: đề xuất KHÔNG nối chung điểm giữa bus giữa các mô-đun (chỉ DC+ và DC−), mỗi mô-đun tự cân bằng NP như hiện tại; chỉ cho xả tụ (K6) khi K3 và K4 đã báo mở; mô-đun vào lại bus đang có điện phải nạp tụ qua K5 trước khi đóng K3/K4.** **Anh Hoài đã chốt 13/12/2026: không nối chung điểm giữa bus.** Hai yêu cầu về K6 và K5 vẫn là đề xuất kỹ thuật.
5i. **EMI/EMC sơ bộ (13/12/2026)** — `8-emc/11-emi-emc.md`, mô hình mạch tập trung với ký sinh giả định, chưa đo. Nhiễu so lệch ra lưới dư biên ≥ ~23 dB. Điểm lo chính: vòng đồng pha (ba cuộn 300 µH + tụ Y 3 × 4,7 nF) cộng hưởng 100–170 kHz, dòng tới đất cỡ 1 A qua điện dung pack–vỏ; 4 mô-đun chung bus đẩy dòng đồng pha qua nhau. Cổng DC chưa có lọc đồng pha. Đề xuất chưa thực hiện: chuyển tụ Y sang phía lưới của cuộn chặn + điện trở dập (sửa nhỏ bo P2), lõi chặn đồng pha ở cổng DC, **đồng bộ sóng mang PWM giữa 4 mô-đun (việc firmware; bo C chưa có chân đồng bộ riêng)**.
5j. **Sửa bo P2 theo đề xuất EMC E1 (anh Hoài duyệt 13/12/2026):** ba tụ Y chuyển sang phía lưới của cuộn chặn, thêm điện trở dập 68 Ω nối tiếp (RY1–RY3). Schematic **569 linh kiện, 367 net**, ERC 0 lỗi; chỉ bo P2 đổi (27 linh kiện), dựng lại DRC 0/0; sáu bo còn lại, giắc và cáp không đổi (55 cáp / 191 lõi, 0 lỗi). Hiệu quả chưa đo.
5k. **Bộ file gia công mức nháp (13/12/2026)** — `9-gia-cong/12-ban-ve-gia-cong.md`: Gerber + khoan + tọa độ linh kiện cho 7 bo; 7 bản vẽ chi tiết cơ khí GC-01…GC-07 (PNG/SVG/DXF): thân vỏ, nắp, vách, giá cầu chì, tấm cách điện, thanh cái, tản nhiệt. **Không phát hành cho xưởng**: footprint và kích thước linh kiện còn là giữ chỗ, lỗ bắt linh kiện mua ngoài chưa vẽ, thanh cái chưa có vị trí uốn. Khi vẽ phát hiện và đã sửa 2 xung đột bố trí (cọc PE trùng cửa thoát gió; chân giá cầu chì đè điện trở nạp); 3D 89 khối, 0 chồng lấn.
5l. **Khe cách điện, bề rộng dây, sơ đồ chân (13/12/2026)** — `3-layout/13-cach-dien-be-rong-day-so-do-chan.md`. Khe cao áp–hạ áp giữ 14–14,5 mm theo thân linh kiện cách ly thân rộng, kèm điều kiện bo CTI ≥ 600 và rãnh phay 3 mm (đã thêm vào bo G-A/B/C và S, DRC 0/0); bảng tiêu chuẩn chưa tra được, số ghi theo trí nhớ. P1 cần đồng ≥ 70 µm; dây lưới P2 tăng 3 → 4 mm (DRC 0/0). **Cho phiên firmware:** bảng chân `1-schematic/so-do-chan-mcu.csv` lấy theo `board_config.h`; datasheet ST DS12288 (tải 13/12, `tai-lieu-hang/stm32g474/`) xác nhận sai số kênh ADC5 của VDCN/VOUT/NTC1 (đúng là 14/15/16) và NTC3 ở PE9 chỉ có ADC3 kênh 2 — phiên firmware báo đã sửa; FAN_TACH và UART chưa có chân (đề xuất PB5, PC10/PC11). Tín hiệu và chân bo C không đổi.
5m. **Hệ số lọc bù áp lưới ff_a (13/12/2026)** — firmware đổi mặc định 0,05 → 0,01 (anh Hoài chốt, theo phiên firmware). Kiểm bằng `sim_afe.py` với `ff_a=0.01` ở ba trường hợp biến áp (4 %, 6 %, 6 % lưới thấp méo): ổn định, đỉnh dòng quá độ 145 / 149 / 161 A (với 0,05 là 159 / 164 / 182 A). **Mặc định trong `sim_afe.py` vẫn là 0,05** — các bảng kết quả đã lưu chưa chạy lại với 0,01. Chân VBAT của vi điều khiển đã thêm vào schematic (nối +3V3); bo C dựng lại với số chân LQFP100 thật theo datasheet, DRC 0/0.
5n. **Đối chiếu yêu cầu của anh Hoài (13/12/2026)** — `14-doi-chieu-yeu-cau-firmware.md` trả lời 10 điểm trong `5-firmware/YEU-CAU-ANH-HOAI.md`. **Đổi trên bo C (phiên firmware cần biết):** (1) mạch đo dòng sửa điện trở dời mức thành 11 k nối +3V3A → thang đúng là 1,65 V + 2,5 mV/A cho cả 4 kênh; (2) thêm 6 chân vào: OC_FLT# PD2, OV_FLT# PD3, DRV_FLT_A#/B#/C# PD4/PD5/PD6, FAULT_LATCHED PD7. Còn mở: giám sát nguồn 15/24 V, nguồn phụ giữ được khi lưới sụt, chạy độc lập / nguồn motor (chờ anh Hoài quyết phạm vi), tính nhiệt ở 95 A.
6. Vòng kín đã kiểm chéo bằng ngspice với bộ điều khiển liên tục (khớp ~1 %), nhưng phần rời rạc hóa, dead-time và cân bằng điểm giữa chỉ có trên mô hình tự viết; cả hai đều dùng van lý tưởng; chưa có vọt áp do điện cảm ký sinh, bão hòa cuộn cảm, nhiễu đo.
7. Chưa mô phỏng: ngắn mạch và phối hợp cầu chì, sụt áp/mất pha lưới, chống tách đảo, nhiều mô-đun song song, EMI, nhiệt.
8. Chưa thiết kế từ cho L1/L2, chưa thiết kế nguồn phụ chi tiết, chưa có firmware.
9. Chưa xét yêu cầu đấu nối lưới của điện lực khi trả công suất về lưới.

## 5. Bản đồ thư mục

| Đường dẫn | Nội dung |
|---|---|
| `01-khao-sat-A9.md` | Bảng đã thấy / suy luận / chưa biết |
| `00-yeu-cau.md` | Bảng yêu cầu (dải lưới, THD/PF, hiệu suất, môi trường, song song, tiêu chuẩn) |
| `02-thong-so-va-tinh-toan.md` | Thông số chốt, lý do bus 1100 V, tính toán, cách ly, chống tách đảo |
| `1-schematic/so-do-khoi.png` (.svg) | Sơ đồ khối |
| `1-schematic/rb-acdc.kicad_sch` + 4 trang con, `rb-acdc-schematic.pdf`, `png/`, `erc.rpt`, `rb-acdc.net`, `bom-day-du.csv` | Schematic KiCad và kết quả kiểm |
| `2-mo-phong/03-ket-qua-mo-phong.md`, `sim_afe.py`, `post.py`, `ngspice/`, `ket-qua/` | Mô phỏng, hình, bảng số |
| `3-layout/05-tinh-nhiet-va-vo.md` | Tính tản nhiệt sơ bộ, quạt, yêu cầu vỏ |
| `3-layout/04-layout-va-quy-tac.md`, `bo-tri-tong-the.png`, `rb-acdc-p1.kicad_pcb`, `p1-render-tren.png`, `p1-drc.rpt` | Layout, quy tắc, bo P1 |
| `4-vo/06-vo-thiet-bi.md`, `ban-ve-3-hinh-chieu.png`, `rb-acdc-50kw-vo.step` | Vỏ: tài liệu, bản vẽ, mô hình 3D |
| `4-vo/08-thanh-cai.md` | Thanh cái: chọn tiết diện, danh sách 7 thanh, yêu cầu cách điện (sơ bộ) |
| `7-lam-mat/09-lam-mat-quat-cach-dien.md`, `tinh_nhiet.py`, `ket-qua-nhiet.txt` | Làm mát, luật điều khiển quạt, bảng cách điện và vật liệu (sơ bộ) |
| `10-thiet-bi-ngoai-mo-dun.md` | Biến áp cách ly, áp-tô-mát, chống sét, nguồn phụ, cầu chì nhánh — yêu cầu và ứng viên |
| `8-emc/11-emi-emc.md`, `tinh_emc.py`, `ket-qua-emc.txt` | Phân tích EMI/EMC sơ bộ, đề xuất và kế hoạch đo |
| `9-gia-cong/` | Bộ file gia công mức nháp: `pcb/` (Gerber, khoan, tọa độ), `co-khi/` (bản vẽ chi tiết GC-01…07), `12-ban-ve-gia-cong.md` |
| `6-dau-noi/07-dau-noi-va-danh-sach-cap.md`, `so-do-dau-noi-luc.png`, `so-do-dau-noi-tin-hieu.png`, `bang-cap.md`, `bang-dau-day-theo-giac.md` | Đấu nối giữa các bo: 47 cáp, 171 lõi, kiểm chéo với netlist 0 lỗi; 8 điểm kỹ sư cần quyết |
| `bom-theo-loai.csv` | BOM theo loại linh kiện |
| `tools/` | Các bộ sinh: schematic, PCB, hình, chạy ngspice |

Công cụ: KiCad 10.0.8 (kèm ngspice và Python) và FreeCAD 1.1, đều đã có sẵn trên máy; không tải hay cài thêm gì.

5o. **13/12 — BOM tổng và hồ sơ duyệt schematic (bước 2).** `BOM-TONG.csv` (242 dòng: điện tử, làm mát/nguồn phụ, cơ khí, dây cáp, thiết bị ngoài mô-đun) sinh bằng `tools/gen_bom_tong.py` từ `bom-theo-loai.csv` + `bom/ngoai-schematic.csv` + `bom/chon-ma.csv` (mã ứng viên, nguồn datasheet, chỗ không khớp thiết kế). 57 dòng có mã ứng viên (27 đối chiếu đủ, 30 đối chiếu một phần), 1 dòng chưa tìm được mã (rơ-le nạp DC K5), còn lại là linh kiện thông dụng chưa chọn. Hồ sơ để anh Hoài chọn: `15-ho-so-duyet-schematic.md` (13 mục, mỗi mục có phương án + đề xuất). CHƯA làm lại footprint/layout theo mã mới — chờ anh chọn. Liên quan firmware nếu đề xuất được duyệt: quạt PWM 1–20 kHz và tach 3 xung/vòng (ebm-papst), contactor DC không cắt được dòng đầy ở 1100 V (phải hạ dòng về 0 trước khi mở), nguồn gate −10 V, cảm biến dòng LA 205-S 1:2000 tải 10 Ω (tỉ lệ không đổi). Bo C: sau khi sửa mạch đo dòng (1,65 V + 2,5 mV/A) và thêm 6 đường báo lỗi PD2–PD7, đi dây lại còn 1 vi phạm khe hở, đang chạy lại; file sản xuất bo C trong `9-gia-cong/pcb/` là bản CŨ.

5p. **13/12 — anh Hoài duyệt toàn bộ đề xuất của hồ sơ 15; bước 3 đang làm.** Schematic nay 587 linh kiện, 373 mạng, ERC 0, 0 lỗi giao tiếp. Đã đổi: cảm biến dòng LA 205-S ra khung (cọc AC của P1 = nút pha); cầu chì DC gBat ra khung (P1 ra cọc DCP/DCN); K3/K4 = TE ECP150B (anh có sẵn, cọc M6); cầu chì dây đo AC lên bo P2, phía DC cỡ 10×85 trên ray; thêm MON_24V (PA2), MON_15V (PA3) — **firmware chưa đọc**; nguồn Hall THD 10-2423N 10 W; bo S thêm ổn áp 3,3 V mỗi miền cao áp (VDD1 của AMC1411 nay 3,3 V, không phải 5 V), bo S nay 206×104 mm với footprint thật AMC1411 + RHV2, DRC 0/0. Bo C: footprint thật (LQFP100 theo ST, RPMB, THD10, R1SX, ISO1042), đang đi dây lại. `pcblib.py` nay cho phép pad lệch lưới (giữ vị trí thật, đi dây tới điểm lưới gần nhất trong pad). **Vướng:** nguồn cổng Murata MGJ6D121510WMC đã ngừng sản xuất → bo driver G chưa làm lại, đang tra mã thay. Quạt chọn Sanyo 9GV1224P1J01 (1,5 A, PWM 25 kHz, 2 xung/vòng — khớp firmware hiện tại), nguồn PULS CP20.241 480 W. Chờ anh quyết: K5/K6 dùng ECP150B (phần bổ sung cuối hồ sơ 15).

5q. **13/12 — anh Hoài chọn phương án đóng cắt B** (rơ-le hàn bo phía AC, contactor phía DC), rơ-le xả thường mở và nguồn cổng Murata MGJ1 theo đề xuất. Schematic nay 588 linh kiện, 374 mạng, ERC 0, 0 lỗi giao tiếp: K1 = 3 × Omron G9KA-1A (không có tiếp điểm phụ, cuộn phải hạ áp giữ 45 %); K6 = Omron G9KJ-1A thường mở + cầu chì gPV nhánh xả (đóng chủ động, chỉ nhả khi bus < 40 V); nguồn cổng MGJ1D241505TMC +15/−5 V lấy **+24V_DRV** (24 V qua cầu chì 2 A; bỏ bộ hạ áp 24→15 V; mạng +15V_DRV không còn); chân PA3 đổi tên **MON_DRV** (chia 100k/10k). **K3/K4 chưa chốt mã**: kho chỉ có loại 1000 V DC, bus 1100 V cần loại 1500 V — phương án ở hồ sơ 15, bổ sung (4). Các file PCB hiện có chưa theo schematic mới; bo rơ-le AC chưa vẽ.

5r. **13/12 — anh Hoài chốt bus 880 V** (±440 V; pack cao nhất dưới 800 V; thay cho 1100 V). K3/K4 = TE ECK100BH5AAA 1000 V (kho RB ~10.000 cái). Quá áp phần mềm 950 V, quá áp cứng 488 V/nửa = 977 V (R chia OV_REF 4,64 k/10 k → 2,254 V). Dải quá độ 840–920 V. Dòng DC 57 A ở 50 kW. Mô phỏng 880 V ổn định (THD 0,4–0,5 %, tổn hao 2,17 %, vọt 921 V không giới hạn dốc / 886 V có giới hạn dốc). Schematic 588 linh kiện, ERC 0. PCB (C, G, P1, P2) và file sản xuất chưa theo schematic mới; bo S không đổi netlist.

5s. **13/12 — sau khi chốt 880 V:** K5 = ECK100BH5AAA (cùng mã K3/K4; 3 cái/mô-đun, 4 nếu K6 cũng đổi — K6 chờ anh chọn, hồ sơ 15 bổ sung (7)). Cuộn hút: TVS hai chiều 36 V + MOSFET 100 V thay diode. Mô phỏng nhảy tải ở 880 V: có bù tải 852–895 V; **mất bù tải thì 728–954 V, vượt ngưỡng phần mềm 950 V** (kể cả có giới hạn dốc 10 MW/s: 951 V); dốc 2,5 MW/s hoặc vòng áp 120 Hz thì đạt. Ngưỡng quá áp cứng thật ước 962–992 V do sai số nguồn chuẩn 3,3 V. Đề xuất: bù tải bắt buộc + tự hạ dốc 2,5 MW/s khi mất bù tải + OV_REF từ điện áp chuẩn chính xác (chưa áp dụng). 4 mô-đun chung bus + droop thật: chưa mô phỏng.

5t. **13/12 — anh Hoài đồng ý phương án giữ dự phòng quá áp:** yêu cầu 10c (bù tải bắt buộc; mất bù tải → dốc tự hạ 2,5 MW/s — việc của firmware và tầng DC/DC). Phần cứng: OV_REF nay từ IC chuẩn 2,5 V 0,1 % (mạng VREF_2V5, chia 1,10 k/10 k → 2,252 V = 488 V/nửa). Schematic 590 linh kiện, 375 mạng, ERC 0. K6 còn chờ.

5u. **13/12 — K6 = ECK100BH5AAA** (anh Hoài: "đổi sang ECK100B"). 4 cái ECK100B mỗi mô-đun (K3, K4, K5, K6), đều bắt khung; G9KJ bị loại. Nhánh xả: firmware nhả K6 sau 0,5 s nếu bus không tụt (trong định mức cắt); còn hở lớp bảo vệ độc lập với firmware cho điện trở xả. Schematic 590 linh kiện, ERC 0. Phiên chính đã đẩy git bản trước hai thay đổi này; các sửa đổi sau đó (10c, VREF_2V5, K6) chưa commit.

5v. **13/12 — số liệu firmware ở 880 V:** droop 2 % (17,6 V ở 50 kW); 4 mô-đun chung bus không giới hạn dốc 828–938 V, có 10 MW/s 847–899 V; không droop thì ngắt 964 V. Bù tải lấy từ Hall DC của chính mô-đun (không phải từ tầng DC/DC); mất bù tải → FfLost + SlewLimit 2,5 MW/s trên CAN, tầng DC/DC phải tuân theo (đã sửa yêu cầu 10c). Ngưỡng cứng thống nhất 488 V/nửa. Hở: nửa bus 472 V cách ngưỡng phần mềm 475 V chỉ 3 V; hai mô hình chưa đối chiếu. Chi tiết: cuối 03-ket-qua-mo-phong.md.

5w. **13/12 — layout:** G-A/B/C dựng lại với footprint thật (156 × 82, DRC 0/0, khe cách ly 8 mm theo giới hạn UCC21750); P2 dựng lại (325 × 205, DRC 0/0); S giữ nguyên (0/0); C đang đi dây lại. P1 và bo rơ-le AC CHƯA làm — lý do ở cuối 3-layout/04-layout-va-quy-tac.md. Mã nguồn cổng đúng là MGJ1D241505MPC (đường rò 9 mm). Chờ anh Hoài: dốc dự phòng 10c xuống 1 MW/s; K1 đổi sang G9KA-1A1B-E (hồ sơ 15 bổ sung 8).

5x. **13/12 — anh Hoài "Đồng ý cả hai":** (1) yêu cầu 10c: dốc dự phòng khi mất bù tải = 1 MW/s; (2) K1 = 3 × G9KA-1A1B-E, K1_AUX = 3 tiếp điểm phụ thường đóng nối tiếp (cao = cả ba mở), mạch hút–giữ cuộn bằng phần cứng trên bo C (thêm mạng COIL_K1H, giắc cuộn 9 chân, 3 điện trở 100 Ω 5 W ở rơ-le); chờ ≥ 5 s giữa hai lần đóng K1. Schematic 594 linh kiện, 377 mạng, ERC 0. Các bo S, G, P2, C đang dựng lại theo netlist này.

5y. **13/12 — P1 làm lại + bo rơ-le AC (bo R) + Poppler.** Đã cài Poppler 26.09.0 (tools/poppler, anh Hoài duyệt) để đọc hình trong datasheet. P1 nay 470 × 400 mm với footprint thật 46 chân của mô-đun Vincotech, DRC 0/0; bo R 250 × 122 mm cho 3 × G9KA-1A1B-E, DRC 0/0. Chi tiết và các giả định ở cuối `3-layout/04-layout-va-quy-tac.md`. Chờ duyệt: P1 dùng phíp CTI ≥ 600 (luật 3,2 / 5,0 mm) vì chân mô-đun quá gần cho phíp thường. Việc schematic còn nợ: xoá X4/X5/X6 khỏi P1, đưa bo R thành bo riêng. Bo C đi dây lại xong, DRC 0/0 (bề rộng dây nhỏ nhất 0,18 mm ở 10 đoạn). Cả 9 bo DRC 0/0, file sản xuất đã xuất lại. Đấu nối, 3D và bản vẽ gia công CHƯA cập nhật theo P1/R/G mới (gen_dau_noi.py hiện báo lỗi vì vị trí bo trong vo_data.py là bản cũ).

5z. **13/12 — anh Hoài duyệt P1 dùng phíp CTI ≥ 600 (3,2 / 5,0 mm).** Ghi ở hồ sơ 15 mục (10) và `9-gia-cong/12-ban-ve-gia-cong.md` mục 2 (kèm 4 câu hỏi gửi xưởng: tồn kho, Tg, đồng 105 µm, chứng từ CTI). Hai con số khoảng cách chờ kỹ sư đối chiếu tiêu chuẩn. Schematic: bo R thành bo riêng, bỏ 3 điểm nối cũ của P1; ERC 0; P1 + R dựng lại DRC 0/0.

5aa. **13/12 — cơ khí và đấu nối đã theo 9 bo mới.** `4-vo/` (91 khối, 0 chồng lấn, 101 kg), `6-dau-noi/` (52 cáp, 0 lỗi với schematic), `9-gia-cong/co-khi/` (9 bản vẽ nháp). Hồ sơ trình anh Hoài chọn phương án: `16-ho-so-duyet-co-khi.md` (4 điểm: đường cáp pha, vị trí Hall AC, hướng bo R, cầu chì DC). Kích thước ECK100B đọc từ datasheet (ghi ở `tai-lieu-hang/so-lieu-footprint.md`). Chưa chạy lại tính nhiệt theo bố trí mới.

5ab. **13/12 — anh Hoài duyệt 4 điểm cơ khí theo đề xuất** (hồ sơ 16 mục 4).

5ac. **13/12 — đổi sang khung rack 19 inch (anh Hoài: "làm C đi").** Vỏ 440 × 840 × 355 (8U), P1 thu còn 414 × 400 (DRC 0/0, đã xuất lại), tản nhiệt 380 mm + 3 quạt (Tj ước 107 °C, trước 102), khoang điều khiển lên tầng trên, 1 cuộn cảm ra khoang sau. 87 khối 0 chồng lấn, 99 kg; đấu nối 0 lỗi; 11 bản vẽ gia công nháp. Chi tiết và 9 điểm yếu cần kỹ sư xem: `16-ho-so-duyet-co-khi.md` mục 5.

5ad. **13/12 — hoàn thiện bản rack.** BOM làm mát sửa về 3 quạt, tản nhiệt 380 mm; thêm ray đỡ rack, trụ cách điện. Thêm tấm đỡ cầu chì DC (GC-12), kẹp cáp pha (GC-13); thanh cái chỉ còn TC4/TC5, còn lại dùng cáp. 3D 91 khối 0 chồng lấn; 13 bản vẽ gia công nháp. Tài liệu `4-vo/06` và `7-lam-mat/09` viết lại theo bản rack. Phát hiện: đế tản nhiệt 79 °C chỉ cách ngưỡng giảm công suất 1 °C; cánh cao hơn không giúp, đề xuất đế dài 170 mm (76 °C) — chưa áp dụng.

5ae. **13/12 — ngưỡng phát hiện mất bù tải = 50 ms (anh Hoài quyết).** Yêu cầu 10c và hồ sơ 15 mục (12) đã sửa. Hai ràng buộc cho tầng DC/DC (phản ứng ~20 ms, lấy SlewLimit nhỏ nhất) ghi là đề xuất chờ duyệt; Hall DC kẹt giá trị là rủi ro còn lại.

5af. **13/12 — anh Hoài duyệt:** (1) đế tản nhiệt dài 170 mm — đã áp dụng: đế 76 °C / mối nối 104 °C ở góc xấu nhất, hỏng 1 quạt 80 / 108 °C; 3D 0 chồng lấn, ~101 kg; GC-07 và BOM đã sửa. (2) hai ràng buộc cho tầng DC/DC ở yêu cầu 10c (phản ứng ~20 ms, SlewLimit nhỏ nhất) — đã duyệt.

5ag. **13/12 — đánh giá tản nhiệt nhôm đùn (phương án B), theo yêu cầu anh Hoài.** Kết luận: B không dùng được trong khung rack 8U hiện tại — đế 86–109 °C so với 76 °C của A (ngưỡng giảm công suất 80 °C). Thiết kế vẫn là A. Chi tiết và bảng so: `7-lam-mat/17-danh-gia-tan-nhiet-nhom-dun.md`. Chờ anh chọn.

5ah. **13/12 — anh Hoài giao sửa bố trí theo 6 yếu tố (đường gió chỉ chạm nhôm, quạt nhỏ cho bo mạch, tách lớp, layout driver, nhiễu, khác).** Chưa đổi thiết kế. (A) `18-ho-so-phuong-an-duong-gio-tach-lop.md`: 3 phương án, đề xuất PA-1 (kênh gió kín, cuộn cảm trong kênh, khoang điện tử áp dương có lọc) — **chờ anh chọn**. (B) `3-layout/19-driver-va-chong-nhieu-viec-can-sua.md`: ước vòng chuyển mạch ~40–45 nH, vòng cổng ~50–150 nH (điểm yếu), bảng việc, kế hoạch thử xung kép, 3 phương án cho bo G chồng nhau (đề xuất G-1 tấm chắn) — **chờ anh chọn**. (C) `7-lam-mat/09` mục 6b bụi/ẩm/bảo trì; đầu `3-layout/04` sửa số cũ.

5ai. **13/12 — anh Hoài chọn PA-1 và G-1; đã dựng lại.** Vỏ giữ 440 × 840 × 355 (8U). Tầng dưới là kênh gió kín (lưới lọc → 3 quạt 120 → tản nhiệt → 3 cuộn cảm thẳng hàng → cửa sau); khí cụ phía sau lên trên nóc kênh; khoang điện tử có 2 quạt 80 × 38 + 1 quạt 60 qua tấm lọc G3; tấm chắn GPO-3 giữa các bo driver. 3D 108 khối, 0 chồng lấn, ~105 kg. Nhiệt: 0,180 m³/s, đế 77 °C, Tj 105 °C (một quạt hỏng 80 / 108). Đấu nối 0 lỗi. 14 bản vẽ gia công, BOM 264 dòng. Chi tiết và 8 điểm yếu: hồ sơ 18 mục 7. **Cho phiên firmware:** nay có 6 quạt (M1–M3 120 mm, M5–M6 80 mm, M7 60 mm); bo C vẫn chỉ 1 đường PWM và 1 đường tốc độ — chưa đổi chân nào.

5aj. **13/12 — tụ bus và 6 việc không đổi bo.** Ước nhiệt tụ bus (`7-lam-mat/09` mục 8): đạt nếu tổn hao ~3 W mỗi tụ (lõi ≤ 82 °C), **không đạt** nếu 6–8 W (lõi 102–118 °C); cần ESR ở 16 kHz từ datasheet; đề xuất thêm tấm hướng gió qua giàn tụ (chưa vào 3D). Bảng tình trạng N1–N6 ở `3-layout/19` mục 7; BOM thêm ferit kẹp và dây bện nối đất. **Cho phiên firmware:** N5 — đồng bộ sóng mang 4 mô-đun là việc đề xuất, phần cứng chưa có đường đồng bộ riêng (chỉ có CAN).

5ak. **13/12 — anh Hoài quyết thêm tấm hướng gió giàn tụ; đã làm.** Khối 52 trong 3D (114 khối, 0 chồng lấn), bản vẽ GC-15 (15 bản), BOM 268 dòng. Phát hiện: ba bo driver cắm đứng chắn ngang gió quạt 80, gió trượt trên đỉnh tụ — tấm hướng gió ép gió qua giàn tụ. Tính lại bằng ESR datasheet (24 mΩ ở 300 Hz, 60 °C): tổn hao 1,5–3,6 W mỗi tụ, lõi 58–71 °C (xấu nhất hợp lý 83 °C) → **đạt**; con số 150–200 W cả giàn trước đây dùng ESR nguội, quá cao. Chi tiết `7-lam-mat/09` mục 8.

5al. **13/12 — so sánh bố trí với mô-đun AC→DC đã khảo sát** (`20-so-sanh-bo-tri-voi-mo-dun-khao-sat.md`, chỉ ý tưởng sắp xếp, không ảnh, không mã, không kích thước). Kết quả chính: máy khảo sát cũng cho gió lớn qua nhôm và cuộn cảm, gió có lọc cho tầng bo mạch (ủng hộ PA-1); bo driver của họ nằm ngang trên mô-đun; tụ ở bo riêng bắt vít thẳng lên cực mô-đun, đứng ngay cửa gió có lọc. **Tách tụ ra bo riêng: không nên** với mô-đun chân hàn hiện chọn. Đề xuất gom 3 việc sửa bo (driver nằm ngang, dây cổng, tụ về phía gió mát) vào một lần sửa sau thử xung kép.

5am. **13/12 — chốt tụ bus bằng datasheet thật + mô phỏng 880 V.** Datasheet (trang 12, 16): ESR 65 mΩ (100 Hz, 20 °C), 20 mΩ (300 Hz, 60 °C), khoảng 12 mΩ ở 16 kHz / 60 °C; không có hệ số dòng gợn theo tần số hay công thức tuổi thọ (hãng dùng công cụ AlCap, chưa dùng). Mô phỏng 880 V: 46,7 A (400 V) / 56,2 A (342 V) mỗi nửa bus → 7,8 / 9,4 A mỗi tụ, gần như toàn bộ là thành phần đóng cắt. Tổn hao 1,0–1,4 W mỗi tụ, lõi 50–52 °C, tuổi thọ ước 13–15 năm → **24 tụ đạt** (biên khoảng 1,3 lần); điều kiện: giám sát hai quạt 80, kiểm lại bằng AlCap hoặc đo. Chi tiết `7-lam-mat/09` mục 8.5.

5an. **13/12 — anh Hoài quyết sửa ngay driver nằm ngang + giàn tụ về gió mát (thay G-1), và đưa ba việc làm ngay vào hồ sơ.** (a) Ba việc đã làm: `21-yeu-cau-lap-rap.md` (keo, vạch sơn, nhãn dây); điện trở dập Rd bắt thẳng lên nóc kênh, điện trở nạp ở tầng trên; tấm lót dưới bo P2, S (khối 53, GC-16). 3D 116 khối, 0 chồng lấn; đấu nối 0 lỗi; 16 bản vẽ; BOM 274 dòng. (b) Phương án bo: `22-ho-so-phuong-an-driver-nam-ngang-va-gian-tu.md` — driver D-1/D-2/D-3 (đề xuất D-1: bo úp ngang trên mô-đun, vòng cổng ước 15–25 nH), giàn tụ T-1/T-2/T-3 (đề xuất T-1: giữ tại chỗ, gió có lọc vào thẳng hầm tụ); số tụ chốt 24. **Chờ anh chọn; chưa sửa bo.**

5ao. **13/12 — anh Hoài chọn D-1 và T-1; đã dựng.** (a) Schematic: đôi diode DESAT kênh 1 (D7, D15, D23) chuyển sang bo P1; cực 9 của giắc driver X8–X10 / X22, X24, X26 nay là mạng **DS1A/B/C** (trước là DCP); ERC 0, 594 linh kiện, 377 mạng, 0 lỗi giao tiếp. Không đổi tín hiệu nào về bo C, **firmware không bị ảnh hưởng**. (b) Bo G-A/B/C: 116 × 99, úp ngang trên mô-đun, cách P1 11 mm, DRC 0/0 cả ba. (c) Bo P1: cụm chân cắm sát chân cổng, đường cổng–phát chồng lớp, điện trở cân bằng ra ngoài hầm tụ, giắc NTC dự phòng XT1–3, lỗ đỡ; DRC 0/0, đối chiếu 194 chân lệch 0. (d) 3D 118 khối, 0 chồng lấn; nhiệt tụ: lõi 49–51 °C, 14,5–17 năm; đấu nối 0 lỗi; 16 bản vẽ (GC-14 = tấm cách điện dưới bo driver); BOM 277 dòng; file sản xuất P1 và G đã xuất lại. (e) Hình học dùng chung: `tools/driver_d1.py`. **Còn hở:** đường cổng trên bo driver còn 0,3 mm; chiều cao ổ cắm và tháp vít chưa đối chiếu datasheet; chân TM của mô-đun chưa rõ chức năng; sàn điều khiển chưa hạ. Chi tiết: `3-layout/04` mục "Bản D-1", hồ sơ 22 mục 7.

5ap. **13/12 — xử lý các điểm hở sau D-1.** Bo G: đường phía cao áp nới lên 0,8 mm ở khoảng 55 % số đoạn, DRC 0/0 cả ba; thử lỗ siết vít: không khả thi, bỏ. P1: chân TM của mô-đun đã gán cấp điện áp (datasheet trang 34), DRC 0/0. Chiều cao mô-đun 12 mm khớp bản vẽ vỏ của hãng. Sàn điều khiển không hạ (không đổi được cỡ U). File sản xuất P1 và G xuất lại. Thêm `23-yeu-cau-linh-kien-dat-rieng.md` (cuộn cảm 300 µH, tản nhiệt). `tools/pcblib.py` có hàm `widen`. Chi tiết: `3-layout/04` cuối mục "Bản D-1".

5aq. **13/12 — bước 1 (chọn mã) đã có hồ sơ trình duyệt:** `24-ho-so-chon-ma-buoc-1.md` — khoảng 60 chức năng, mỗi dòng 2–3 ứng viên và đề xuất; 10 điểm thiết kế phải sửa do việc tra mã làm lộ ra (mục A: trụ 11 mm không có, MOSFET cuộn hút cần lái 5 V, 400 kΩ → 402 kΩ, lỗ NTC M3, cổng DC dùng Han S 200…). Số liệu từ tra web, chưa mở datasheet gốc. **Chờ anh Hoài duyệt** rồi mới sang bước 2 (tải datasheet, sửa footprint, đi dây lại). A2 có thể đụng firmware nếu đổi cực tính tín hiệu lái cuộn hút — sẽ báo phiên firmware khi sửa.

5ar. **13/12 — anh Hoài duyệt bảng chọn mã bước 1 theo đề xuất** ("Duyệt theo đề xuất"), gồm cả 10 điểm sửa ở mục A của hồ sơ 24. Bắt đầu bước 2: tải datasheet chính hãng của các mã được duyệt, đối chiếu, sửa footprint và schematic.

5as. **13/12 — bước 2 (đối chiếu datasheet, sửa footprint, đi dây lại), phần đã xong:**
- 26 datasheet chính hãng trong `tai-lieu-hang/` (+ `DANH-MUC.csv`); số liệu ở `tai-lieu-hang/so-lieu-footprint.md`. Mười trang hãng chặn tải tự động — số liệu các mã đó là đọc trên web.
- **Schematic (605 linh kiện, 389 mạng, ERC 0, 0 lỗi giao tiếp):** thêm SN74AHCT541 (5 V) đệm K1_CMD…K6_CMD và FAN_PWM tới cực cổng MOSFET (cực tính không đổi, ngõ vào kéo xuống 100 k); cổng AND 8 ngõ → SN74LV21A + SN74LVC2G08; **PWM_EN_OUTER = Q# AND ALL_OK** (chốt 74LVC1G74: đặt và xóa cùng thấp thì Q = Q# = 1); chuẩn 1,65 V = REF2033 cấp từ +5V (thêm mạng VREF_3V3X có tụ 1 µF); chia áp 5 × 402 kΩ = 2,01 MΩ (**hệ số đo áp −0,5 %, đã báo phiên firmware**; ngưỡng quá áp cứng dịch 977 → ~982 V, chưa chỉnh); giắc cáp dẹt C ↔ G thành 2×7 (chân 13 = +24V_DRV, 14 = GND).
- **Footprint thật** thay footprint tạm cho: op-amp, bộ so sánh, chốt, cổng logic, chuẩn áp, LDO, MOSFET, thạch anh, giắc cáp dẹt, giắc dây–bo WR-MPC3, giắc cao áp MKDS 5 HV 9,52, cọc ép REDCUBE M6/M5/M4. Còn footprint tạm: DIP 4, một số mã cũ (`*_CU`).
- **DRC 0 vi phạm, 0 chân hở:** P1, P2, S, R, G-A, G-B, G-C. **Bo C: đang đi dây lại** (xem mục kế).
- Khác với đề xuất đã duyệt (lý do ở hồ sơ 24 mục G): PR02 thay PR03; điện trở chia áp giữ thân 2512 (mã chưa đối chiếu); đầu dây 400 VAC dùng MKDS 5 HV 9,52; giắc dẹt 14 cực; giữ RPMB5.0-3.0 và NTCALUG91A đã duyệt trước.
- Đấu nối: 52 cáp + 3 chỗ cắm, 205 lõi, 0 LỖI. BOM-TONG 279 dòng. `bom/chon-ma.csv` thêm 30 dòng mã.
- **Chưa làm của bước 2:** khối 3D và bản vẽ gia công theo kích thước mới (cọc ép cao 10,5, nguồn SDR-480, quạt, đầu nối Han S 200, điện trở nạp HS300, đế cầu chì); trụ 10 mm + đệm (A1); "chiều đặt chân mô-đun"; sơ đồ chân MCU cuối.

5at. **13/12 — bo C sau bước 2:** 225 footprint, 185 mạng, 2647 đoạn dây, 445 via; **DRC 0 vi phạm, 0 chân hở** (2 đoạn dây thu xuống 0,18 mm; đế tản nhiệt của LD39100 vẽ rộng 1,5 mm thay 1,6 mm để giữ khe 0,2 mm). File sản xuất đã xuất lại. Cả 7 bo nay 0 / 0. Còn footprint tạm trên bo C: DIP 4; footprint chưa có datasheet: SOT-223, SOT-23F, opto, thạch anh (pad), giắc SWD.

5au. **13/12 — bước 2, phần còn lại (anh Hoài: "Có, làm tiếp"):**
- **Ngưỡng quá áp cứng về lại 977 V:** điện trở ngưỡng 1,10 k → **1,15 k 0,1 %** (OV_REF 2,242 V; ADC_VDC = 4,592 mV/V với chuỗi 5 × 402 k). ERC 0; bo C dựng lại từ kết quả đi dây cũ, DRC 0 / 0, file sản xuất xuất lại.
- **3D (118 khối, 0 chồng lấn, 105,8 kg):** nguồn SDR-480-24 85,5 × 125,2 × 128,5 đặt nằm; quạt 80 × 25; điện trở nạp/xả Arcol HS300 73 × 150 × 42 dời về x = 362; đế cầu chì xả Eaton CHPV15L85 22 × 129 × 69 dời về (258, 702) đặt dọc. Cổng DC (Han S 200): chưa có bản vẽ lỗ khoét, giữ khối cũ. Cọc ép REDCUBE cao 10,5 trên P1 chưa dựng thành khối.
- **Trụ bo driver:** ổ cắm 8,5 + nhựa chân cắm 2,54 = 11,04 mm → giữ khoảng cách 11 mm, dùng trụ M3 × 10 + đệm nhựa 1 mm (BOM đã sửa).
- **Lọc quạt 120:** Qualtek 09450 rộng 125,2 > bước quạt 120 → dùng một khung lọc chung gia công 360 × 120 + bông G3 (BOM đã sửa; **chưa có bản vẽ khung**). Quạt 80 / 60 dùng Qualtek 09325 / 09250.
- **Chiều đặt chân mô-đun: đã đối chiếu** với hình Outline trang 33 (nhìn từ phía chân; generator quay 180°, không lật gương) — xem 04 mục "Hướng đặt chân".
- **Chân MCU:** 12 kênh HRTIM, HRTIM_FLT, 13 kênh ADC, quạt, UART, CAN trên bo C khớp `5-firmware/src/hal_stm32g474/board_config.h` (chỉ đọc). Các chân GPIO rơ-le / tiếp điểm phụ / LED chưa so từng chân.
- Bản vẽ gia công (16), đấu nối (0 lỗi), BOM (279 dòng) đã sinh lại.

5av. **13/12 — bốn điểm dự phòng thấp (anh Hoài: "Giao xử lý"):** hồ sơ `25-ho-so-bon-diem-du-phong-thap.md`, bảng phương án **chờ anh Hoài duyệt**. Ngưỡng quá áp cứng danh định 976,5 V, thật 961…992 V. Đề xuất: giữ 976 V + đo khi nghiệm thu; điện trở xả 1 kΩ → 750 Ω (1 kΩ xấu nhất 5,3 s, không đạt 5 s); cầu chì AC 125 → 160 A cùng thân; nhiệt đế giữ nguyên chờ đo. K2 và MGJ1 đủ. Chưa sửa schematic theo các phương án này.

5aw. **13/12 — "hoàn thiện toàn bộ các phần đang thiếu" (lượt 1).** Chưa commit. Chưa ai duyệt.
- **BOM:** `BOM-TONG.csv` 279 dòng, 0 dòng "CHUA CHON" (trước 147). 85 dòng là mã thông dụng chưa đối chiếu datasheet; 21 dòng chờ duyệt ở hồ sơ `26-ho-so-phuong-an-hoan-thien-BOM.md` (8 mục: rơ-le K2, họ giắc 3,0 mm, cáp dẹt, dây đo cao áp, điện trở tải Hall, tụ 22 µF, công tắc DIP, ray rack).
- **BOM từng bo:** `bom/BOM-bo-<P1|P2|S|C|R|G-A|G-B|G-C>.csv`, `bom/BOM-bo-day.csv`, `bom/BOM-co-khi-lap-rap.csv` (kèm `bom/oc-vit-lap-rap.csv`: ốc vít và mô-men, có cột nguồn). Kiểm khớp với file vị trí linh kiện: cả 8 bo khớp (`bom/kiem-khop-vi-tri.txt`). Sinh bằng `tools/gen_bom_bo.py`.
- **Footprint:** diode DESAT nay là 2 thân SMA nối tiếp theo datasheet Vishay BYG23T (P1 và ba bo driver); công tắc địa chỉ là DIP-8 xuyên lỗ chuẩn (bo C). Còn 1 footprint giữ chỗ: rơ-le K2 trên P2, chờ hồ sơ 26 mục 1. Dòng chữ "footprint giữ chỗ" trên các bo vẫn giữ vì còn footprint vẽ theo kích thước thông dụng chưa có bản vẽ hãng (giắc Würth, SOT-23, thạch anh…).
- **Bản vẽ:** GC-06 thanh cái có vị trí và bán kính uốn; thêm GC-17 khung lọc bụi (17 bản vẽ). Chưa vẽ được cổng DC (chưa có bản vẽ Harting). Thứ tự lắp tổng ở tài liệu 21 mục 8. Ảnh 3D từng bo: `3-layout/rb-acdc-*-3d.png` (không có thân linh kiện vì footprint tự vẽ không kèm mô hình 3D).
- **Hàng đặt riêng:** tài liệu 23 thêm biến áp và bảng thông tin xin báo giá. Chưa liên hệ nhà chế tạo.
- **Cách điện P1:** `27-bang-khoang-cach-cach-dien-P1.md`; chưa có bản gốc tiêu chuẩn nên không kết luận đạt.
- **Bộ hồ sơ duyệt:** `28-bo-ho-so-cho-ky-su-duyet.md` (danh mục kiểm điện và cơ khí, điểm mở, ô chữ ký).
- **Phát hiện:** yêu cầu 15 (mất nguồn điều khiển thì bus tự xả) chưa đạt vì K6 là tiếp điểm thường mở; BOM ghi K2 là contactor ray DIN nhưng bo P2 vẽ rơ-le hàn bo.

5ax. **13/12 — anh Hoài duyệt hồ sơ 25 và 26 theo đề xuất ("Duyệt theo đề xuất").** Chưa commit.
- Hồ sơ 25: giữ chốt cứng 977 V; **điện trở xả R31 = 750 Ω** (trước 1 kΩ); **cầu chì lưới F1–F3 = 160 A** Mersen PC30UD69V160TF (trước 125 A); giữ ngưỡng nhiệt, đo trên mẫu.
- Hồ sơ 26: **K2 = contactor Siemens 3RT2018-1BB41 trên ray DIN**, không còn trên bo P2 (bo P2 bỏ X13, X16; 27 linh kiện; DRC 0/0; hết footprint giữ chỗ). Giắc 3,0 mm = Molex Micro-Fit (chưa có bản vẽ hãng). Cáp dẹt xoắn đôi; dây đo cao áp H1Z2Z2-K 1,5 mm²; tải Hall TNPW1210; tụ 22 µF X5R 1206; công tắc DIP-8 xuyên lỗ. Ray rack còn mở.
- Schematic 603 linh kiện, 389 mạng, ERC 0, 0 lỗi giao tiếp. Đấu nối 53 cáp, 0 lỗi. Mô hình 3D 120 khối, 0 va chạm. BOM tổng 278 dòng.
- **Cho firmware:** không đổi chân, không đổi hệ số đo. Xả bus nhanh hơn: về 60 V trong 3,0 s danh định (4,0 s xấu nhất), trước là 4,0 / 5,3 s. Tín hiệu COIL_K2 giữ nguyên trên X37.4 của bo C.

5ay. **13/12 — làm tiếp các điểm hở.** Chưa commit.
- **Bo C** đi dây lại xong với DIP-8: DRC 0/0, đã xuất file sản xuất. Cả 8 bo nay DRC 0/0, không còn footprint giữ chỗ, BOM khớp file vị trí.
- **Sửa cơ khí:** thêm khối 3D 6 cọc bắt cáp trên P1 thì lộ ra giá đỡ Hall AC (thép nối đất) chỉ cách đỉnh cọc AC khoảng 2 mm → nâng giá và 3 cảm biến Hall lên 18 mm. Mô hình 126 khối, 0 va chạm. Chiều cao cọc là ước lượng.
- **K2:** đóng 30–100 ms, nhả 7–13 ms (datasheet). Danh sách cáp: dây đo cao áp H1Z2Z2-K 1,5 mm², cáp tín hiệu dẹt xoắn đôi.
- **Yêu cầu 15** (xả khi mất nguồn điều khiển) chưa đạt: 4 phương án ở `29-ho-so-phuong-an-xa-khi-mat-nguon.md`, đề xuất A cho mẫu thử, chờ anh Hoài chọn.
- **Không lấy được:** bản vẽ Molex Micro-Fit và Harting Han S 200 (trang hãng từ chối tải tự động).

5az. **13/12 — anh Hoài chọn phương án A của hồ sơ 29 ("Chọn A").** Chưa commit.
- Yêu cầu 15 sửa thành: ≤ 5 s khi dừng; mất nguồn điều khiển thì xả thụ động ≤ 10 phút, có đèn báo và nhãn. B (tự xả khi mất nguồn) phải quyết trước khi làm loạt.
- **Đèn báo "bus còn điện" trên bo P1:** RL1–RL6 (120 kΩ 2512), DL1 (LED đỏ), DZ1 (zener 5,1 V), nối thẳng DCP–DCN. Mạng mới IND_P1, IND_P2, IND_A, IND_K, IND_N1, IND_N2 chỉ nằm trên P1. Schematic 611 linh kiện, 395 mạng, ERC 0. P1: 104 footprint, DRC 0/0, đã xuất file.
- Cơ khí: lỗ nhìn Ø12 trên sàn điều khiển (GC-03); dời FS4–FS6; 3D 126 khối, 0 va chạm. Nhãn: tài liệu 21 mục 9. BOM tổng 281 dòng.
- **Chưa thử:** độ sáng LED ở 80 µA (bus 60 V).
- **Cho firmware:** không đổi gì (không chân mới, không tín hiệu mới).

5ba. **13/12 — rà tiếp điểm hở ("làm tiếp các điểm còn hở đi").** Chưa commit.
- **Lỗi footprint tìm thấy và đã sửa:** tụ film DC-link 2,2 µF 1000 V (TDK B32656) có chân 37,5 mm, thân 30 × 45 × 42 theo datasheet gốc; footprint P1 đang vẽ 27,5 mm / thân 32 × 15. Đã đổi footprint, dời vị trí, thêm 6 khối tụ vào 3D (132 khối, 0 va chạm), P1 DRC 0/0, xuất lại file. Mã đổi kiểu chân S → A (B32656A0225K, 16 A rms, 4,4 mΩ). Chưa tính lại quá áp khi cắt với vòng dẫn dài hơn 12 mm.
- PR02 khớp footprint 17,5 mm (thân tối đa 12 mm). FTSH: catalog không có land pattern.
- Datasheet tải thêm: TDK B3265x, Samtec FTSH, TI ISO1042, RECOM RHV2. **Từ chối tải tự động (không vòng qua):** Littelfuse, Nexperia, Toshiba, Ohmite/Arcol, Lite-On, Panasonic, Murata; TDK A81 và B3292x sai địa chỉ.
- Lỗ bắt linh kiện mua ngoài: không vẽ vì thiếu bản vẽ hãng; bảng hiện trạng ở tài liệu 12 mục 10.
- **Cho firmware:** không đổi gì.
