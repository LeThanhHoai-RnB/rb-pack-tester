# TÓM TẮT — Thiết kế tầng AC→DC cho trạm test pack Red-Blue (bản 12/12/2026)

> **Đây là bản thiết kế trên máy cho mạch điện áp cao (bus 1100 V).** Chưa có gì được chế tạo hay đo thử. Phải được kỹ sư điện tử công suất duyệt và thử phần cứng từng bước trước khi làm mạch.
> Không nạp firmware, không gửi lệnh nào tới tủ thật trong quá trình làm. Không commit vào git.

## Tách schematic theo từng bo (bổ sung 12/12/2026)

Schematic đã được tách theo 7 bo mạch: P1 (công suất + tụ bus), P2 (lọc lưới + nạp mềm AC), S (đo áp cách ly — bo mới), G-A/G-B/G-C (driver cổng), C (điều khiển), cộng nhóm linh kiện gắn khung. Mỗi linh kiện mang trường `Bo`; trang 5 vẽ 38 giắc nối giữa các bo. ERC 0 lỗi, 549 linh kiện; kiểm giao tiếp giữa các bo 0 lỗi. Kết quả theo từng bo ở `1-schematic/theo-bo/`. Đây vẫn là một bộ schematic chung có gắn nhãn bo, chưa phải 7 dự án KiCad riêng; trang 1 còn vẽ lẫn P1, P2 và linh kiện gắn khung. PCB mới có P1 (còn thiếu 4 giắc mới); P2, S, G, C chưa có PCB. Phần mềm điều khiển chưa viết.

## 1. Kết quả chính

Bộ chỉnh lưu tích cực 3 pha, hai chiều, 50 kW, cấu trúc **3 mức NPC**, bus DC **1100 V tách đôi ±550 V**, đóng cắt 16 kHz, lọc LCL (300 µH / 20 µF / 50 µH).

| Pha | Đã có | Trạng thái kiểm |
|---|---|---|
| 1. Sơ đồ | Sơ đồ khối; schematic KiCad 5 trang, 549 linh kiện (lực, driver cổng, đo lường + bảo vệ, điều khiển, giắc nối giữa các bo) | KiCad ERC: 0 lỗi; netlist 347 net, không net nào một chân |
| 2. Mô phỏng | Soft start AC/DC và xả tụ (ngspice); vòng kín PLL + dòng + áp ở nạp và trả lưới, bước tải, THD, PF, gợn bus, dòng qua van, tổn hao (mô hình Python tự viết) | PF 0,9998; THD 0,64–0,71 % ở 50 kW; bus 1091–1112 V khi bước tải; hiệu suất ước ~96,6 % khi cộng đủ tổn hao (mục tiêu 97 % chưa chắc đạt). Kiểm chéo Python ↔ ngspice ở cả vòng hở và vòng kín: lệch khoảng 1 % ở xác lập, 1–2 V ở đáp ứng bus |
| 3. Layout | Bản bố trí tổng thể; bo công suất + DC-link (P1) dạng KiCad PCB; quy tắc cách điện và đi dây; BOM theo loại | KiCad DRC trên P1: 0 vi phạm, 0 chỗ chưa nối; 184 chân khớp netlist |

| 4. Vỏ | Bố trí cơ khí mô-đun 680 × 800 × 300 mm, ~106 kg, vỏ thép 1,5 mm, IP20, 4 quạt thổi trước ra sau; bản vẽ 3 hình chiếu và mô hình 3D STEP | Kiểm va chạm 67 khối: 0 cặp chồng lấn. Chỉ là khối hộp bao, chưa có bản vẽ chế tạo; cần kỹ sư cơ khí duyệt |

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
| `6-dau-noi/07-dau-noi-va-danh-sach-cap.md`, `so-do-dau-noi-luc.png`, `so-do-dau-noi-tin-hieu.png`, `bang-cap.md`, `bang-dau-day-theo-giac.md` | Đấu nối giữa các bo: 47 cáp, 171 lõi, kiểm chéo với netlist 0 lỗi; 8 điểm kỹ sư cần quyết |
| `bom-theo-loai.csv` | BOM theo loại linh kiện |
| `tools/` | Các bộ sinh: schematic, PCB, hình, chạy ngspice |

Công cụ: KiCad 10.0.8 (kèm ngspice và Python) và FreeCAD 1.1, đều đã có sẵn trên máy; không tải hay cài thêm gì.
