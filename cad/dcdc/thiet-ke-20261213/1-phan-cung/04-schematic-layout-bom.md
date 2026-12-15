# 04 — Schematic, layout, BOM tầng DC→DC (bước 4)

Bản 13/12/2026, phiên `dcdc-phan-cung`. Thiết kế trên máy cho mạch điện áp cao: **chưa chế tạo, chưa đo, chưa được kỹ sư điện tử công suất duyệt. Không gửi file ở đây đi gia công.**

"ERC 0 lỗi" và "DRC 0 lỗi" ở dưới chỉ có nghĩa: sơ đồ nối kín và bo mạch thoả các luật khoảng cách do chính tôi đặt. Nó không chứng minh mạch chạy đúng, không chứng minh các luật đó đủ theo tiêu chuẩn.

## 1. Chia bo

| Bo | Vai trò | Kích thước | Lớp | Trạng thái |
|---|---|---|---|---|
| **PD** | Tụ film (6 vào + 4 ra), thanh cái dạng bo mạch, điện trở cân bằng; bắt thẳng lên 4 cực DC của hai mô-đun | 362 × 146 mm, dày 2,4 mm | 4 | Mới; DRC 0 lỗi |
| **GD-U, GD-L** | Driver cổng, mỗi mô-đun một bo, úp ngang trên mô-đun, ép vào 7 chân phụ | 100 × 74 mm | 4 | Mới; hai bo cùng layout; DRC 0 lỗi |
| **SD** | Đo áp cách ly 6 kênh | 230 × 104 mm | 4 | Mới; DRC 0 lỗi |
| **C** | Điều khiển | 220 × 160 mm | — | **Dùng lại nguyên** bo `rb-acdc-c` của AC→DC, không sửa bo mạch |
| KHUNG | Mô-đun, cuộn cảm, contactor, cầu chì, cảm biến dòng, điện trở nạp/xả | — | — | Đấu dây |

Vì sao dùng lại bo C: chân MCU, mạch so sánh quá dòng/quá áp, khoá xung, lái cuộn hút, CAN đều đã có; tầng DC→DC chỉ cần 4 trong 12 kênh PWM và 6 kênh đo áp vừa khít. Cái giá: hai bảo vệ cứng tôi đã hứa ở bước 2 **không có** (mục 6).

## 2. Schematic

Nguồn sinh: `tools/gen_schematic.py` (dùng thư viện `kisch.py` của AC→DC). Dựng lại tất cả: `bash tools/build_all.sh`.

| Trang | Nội dung |
|---|---|
| 1 — Công suất | Cầu chì bus, KB + nạp mềm KBP, xả; hai mô-đun; tụ; cuộn cảm; cầu chì, đo dòng, contactor pack; cầu chì dây đo; cuộn hút |
| 2 — Driver cổng | 4 kênh UCC21750 + nguồn cổng cách ly, DESAT, điện trở cổng |
| 3 — Đo áp cách ly | 6 kênh chia áp 5 × 402 kΩ → AMC1411; 4 miền nguồn cách ly |
| 4 — Giắc nối | Giắc giữa các bo; các giắc của bo C đang dùng |

Kết quả kiểm (chạy 13/12/2026):

- ERC của KiCad 10 (`--severity-all`): **0 vi phạm** (`schematic/erc.rpt`).
- 194 linh kiện, 172 net. Net chỉ một chân: 20, đều là chân cố ý để hở (chân −10 V và Dis của nguồn cổng, PWM 2 và 4, chân giắc thừa của bo C).
- Tách bo (`tools/tach_bo.py`): 70 net đi qua từ hai bo trở lên, **0 lỗi giao tiếp** (net nào rời bo cũng có chân giắc ở cả hai đầu). Danh sách dây giữa các bo: `schematic/theo-bo/giao-tiep-giua-cac-bo.md`.

Điểm khác với bản giao firmware 1:

- Van "tích cực" của nửa dưới là **van dưới** (T2 của mô-đun QL): Vo2 = d(T2) × Vl. Nửa trên là van trên: Vo1 = d(T1) × Vu.
- Điểm giữa M đi sang bo SD bằng **ba dây riêng, mỗi dây một cầu chì** (tham chiếu miền M, đỉnh chuỗi đo Vl, đỉnh chuỗi đo Vo2), để trên bo SD không net nào phải chạy qua miền khác.
- Tụ ra hàn trên bo PD chỉ mang dòng gợn; đường 150 A đi cáp thẳng từ cuộn cảm tới cầu chì.

## 3. Layout

Nguồn sinh: `tools/gen_pcb_gd.py`, `gen_pcb_sd.py`, `gen_pcb_pd.py` (dùng `pcblib.py` của AC→DC). Cao áp đi dây theo vùng (mỗi net chỉ được nằm trong vùng của nó); hạ áp đi bằng Freerouting; KiCad DRC kiểm lại.

| Bo | DRC (`--severity-all`) | Chân chưa nối | Luật khoảng cách dùng |
|---|---|---|---|
| GD-U, GD-L | 0 | 0 | Hạ áp ↔ miền cổng: **7,9 mm** (bị chặn bởi chính linh kiện: khe pad UCC21750 8,1 mm, MGJ3 8,0 mm). Giữa hai miền cổng, và cực C ↔ miền cổng: 6,3 mm |
| SD | 0 | 0 | Hạ áp ↔ cao áp 14 mm; khác miền 12,5 mm; đầu chuỗi 1000 V ↔ tham chiếu 12,5 mm; đầu chuỗi 488 V ↔ tham chiếu 6,3 mm; hai nút cuối chuỗi 4 mm |
| PD | 0 | 0 | ≤ 250 V: 4 mm; ≤ 500 V: 6,3 mm; lớn hơn: 12,5 mm |

Các con số 6,3 / 12,5 / 14 mm lấy theo cách bo S và bo G của AC→DC đã làm; nguồn gốc là trí nhớ về IEC 60664-1 / 62477-1, **chưa đối chiếu bản tiêu chuẩn**.

**Bo GD không đạt con số tôi tự ghi ở `02` mục 12.** Ở đó tôi ghi mạng nổi ↔ mạch điều khiển cần 25 mm (FR-4 thường) hoặc 12,6 mm (vật liệu CTI ≥ 600), "hoặc theo khe của linh kiện cách ly kèm rãnh phay". Bo GD chỉ có 7,9 mm vì vỏ UCC21750 và MGJ3 chỉ rộng chừng đó, và rãnh phay mới có ở hai đoạn khe trống, chưa có dưới thân linh kiện. Bo G của AC→DC cũng ở mức 8 mm. Đây là điểm kỹ sư phải quyết: chấp nhận theo chứng nhận của linh kiện, đổi linh kiện vỏ rộng hơn, hoặc đổi vật liệu bo.

Bài học từ AC→DC đã áp dụng:

- Bo driver nằm ngang ngay trên mô-đun, điện trở cổng cách chân G/E dưới 20 mm.
- Tụ film nằm trên bo riêng, ở phía ngoài mô-đun, không nằm trên luồng gió nóng của tản nhiệt.
- Lớp điều khiển và lớp lực tách bo.
- Footprint theo bản vẽ thật: lỗ chân phụ và cực lực mô-đun (datasheet Infineon Rev 1.30), tụ TDK (datasheet 06/2026), nguồn cổng Murata (datasheet KDC_MGJ3C.E04), UCC21750 / AMC1411 / RHV2 dùng lại footprint AC→DC.

File sản xuất nháp (Gerber, khoan, toạ độ dán): `layout/gia-cong-nhap/<tên bo>/`, 17 file mỗi bo. Ảnh: `layout/*-render.png`, `rb-dcdc-pd-F.png`, `rb-dcdc-pd-In1.png`.

### Cái chưa đúng hoặc chưa kiểm trên layout

1. **Lỗ ép chân phụ (PressFIT)** vẽ lỗ 1,1 mm theo ước lượng. Thông số lỗ thật nằm ở tài liệu AN2006-05 của Infineon, tôi chưa đọc. Sai lỗ là chân ép không giữ.
2. Toạ độ chân phụ và vít tự ren lấy bằng cách đọc ảnh bản vẽ trong datasheet, chưa có ai đo lại.
3. Bo PD: toàn bộ là mặt đồng, không có luật bề dày đồng trong file. Cần đồng ≥ 105 µm mỗi lớp cho dòng 61 A liên tục và 74 A rms gợn — **chưa tính nhiệt**. Giữa các lớp chồng nhau là 488 V qua một lớp prepreg: kỹ sư phải chốt số tấm prepreg.
4. Bo PD dài 362 mm, mang 10 tụ (ước 1,8 kg), bắt vào cực mô-đun: phải có trụ đỡ **bằng nhựa**. Phiên cơ khí có thể yêu cầu tách phần tụ ra thành bo riêng.
5. Trên bo PD, pad chân tụ nối liền mặt đồng (không có cánh tản nhiệt hàn): khó hàn tay.
6. Bo GD: vít tự ren ở góc trên trái cách pad chân 9 (cực C, tới 488 V so với miền cổng) khoảng 3,6 mm. Vít bắt vào nhựa nên nổi điện, nhưng chưa xét theo tiêu chuẩn.
7. Bo GD: đường DESAT của T1 dài khoảng 35 mm từ diode tới IC; chưa đánh giá nhiễu.
8. Chưa có mô hình 3D, chưa kiểm va chạm cơ khí giữa bo GD, bo PD và đầu cốt.
9. Chưa có điểm thử, nhãn cảnh báo điện áp, số sê-ri trên lớp in.

## 4. BOM

`bom/bom-dcdc.csv` — 76 dòng cho một kênh (73 từ schematic, bo C, và 2 dòng ngoài schematic), cột "Trang thai chon ma":

| Trạng thái | Số dòng | Gồm |
|---|---|---|
| Đã duyệt 13/12/2026 (anh Hoài) | 7 | Mô-đun FF450R12ME7_B11 × 2, ECK250B × 2, D100QS250-4 × 2, tụ B32778G8107 × 10, IN 200-S |
| Đã duyệt, lấy từ kho RB | 2 | ECK100B × 2 (KB, nạp mềm) |
| Dùng lại mã đã duyệt ở AC→DC | 8 | UCC21750, LA 205-S, AMC1411, RHV2, giắc… |
| **Đề xuất, chờ anh Hoài duyệt** | 2 | Nguồn cổng Murata MGJ3T24150505MC × 4 (mục 5) |
| Đặt riêng | 1 | Cuộn cảm 230 µH × 2 |
| Chưa chọn mã | 10 | Cầu chì bus 100 A (hai cực), rơ-le xả thường đóng, cầu chì nhánh xả, điện trở nạp mềm, điện trở xả, điện trở cân bằng, nguồn ±15 V cho IN 200-S, đầu cốt M6 (2 dòng), nhánh dập tuỳ chọn |
| Linh kiện thường, chưa chọn mã | 34 | Điện trở, tụ gốm, diode, TVS |
| Không phải linh kiện | 10 | Lỗ ép, lỗ bắt vít, lỗ hàn dây |

Thêm hai dòng ngoài schematic: tản nhiệt + quạt (phiên cơ khí), nhánh dập R-C tuỳ chọn.

Mã đặt hàng đầy đủ của ECK250B chưa đối chiếu: trang datasheet của TE trả lỗi 403 khi tải.

## 5. Nguồn cổng: mã đã duyệt ở AC→DC không đủ

Tính từ datasheet mô-đun: điện tích cổng 7,2 µC ở ±15 V, tức khoảng 6,5 µC cho dải −5…+15 V (tôi tự quy đổi, không phải số datasheet). Ở 16 kHz mỗi van cần khoảng **104 mA, 2,1 W**. Nguồn Murata MGJ1 1 W đã duyệt ở AC→DC không đủ.

Tôi đã vẽ bo GD với Murata MGJ3T24150505MC (đọc datasheet KDC_MGJ3C.E04):

| Thông số | Giá trị | Nhận xét |
|---|---|---|
| Ra | +15 V / −5 V, 120 mA | Tải 104 mA + IC ≈ 109 mA: **dư khoảng 9 %**, mỏng |
| Cách ly | Thử 5,2 kV DC; đường rò và khe hở 7 mm | Hãng ghi: cách điện tăng cường (UL) chỉ tới 250 Vrms; "chịu 3 kV liên tục" ở mức cách điện chức năng |
| Điện dung ghép | 15 pF | Tốt |
| Chân | +15 = chân 10, chung = chân 9, −5 = chân 7 | **Tôi suy ra từ bảng chân**, chưa đối chiếu sơ đồ ứng dụng của hãng |
| Giá, tồn kho | Chưa tra | |

Vì vậy cách ly an toàn giữa mạch điều khiển và mạch lực trên bo GD đang dựa vào UCC21750 và khe bo mạch; nguồn cổng là mắt xích yếu hơn. Cần anh chọn (bảng ở `TOM-TAT.md`).

## 6. Bảo vệ cứng: cái có và cái không có

Bo C dùng lại nguyên nên bảo vệ cứng là của bo C:

| Bảo vệ | Bước 2 đã ghi | Thực tế trên bản này |
|---|---|---|
| Quá dòng cuộn cảm | ±200 A | **±190 A** (ngưỡng có sẵn của bo C, Hall A và B) |
| Quá áp nửa bus | 480 V | **488 V** như bo C. Muốn 480 V: đổi điện trở 1k15 → 1k33 trên bo C |
| Quá áp nửa đầu ra | 440 V | **Không có** mạch so sánh cứng; chỉ đo vào ADC |
| DESAT | Có | Có, 4 kênh |
| Khoá chống ngược cực pack | Mạch cứng cấm cuộn KP | **Không có.** Chỉ còn firmware đọc Vpack có dấu trước khi đóng |
| Watchdog cứng | Có | **Không có.** |
| Dừng khẩn | Cắt nguồn cuộn hút, khoá xung | Có (+24V_SAFE của bo C) |

Thêm ba mạch thiếu cần một bo phụ nhỏ hoặc sửa bo C. Tôi chưa làm vì đó là thay đổi kiến trúc nên để anh và kỹ sư quyết.

## 7. Việc phải đổi hoặc kiểm trên bo C (không đổi bo mạch)

1. Điện trở tải kênh Hall DC giữ 10 Ω: IN 200-S có 1000 vòng thứ cấp (datasheet), ra 5 mV/A tại ADC, ±200 A = 1,65 ± 1,0 V. Không phải đổi.
2. Nguồn ±15 V 10 W của bo C không đủ cho IN 200-S (tới 0,32 A): thêm nguồn ±15 V riêng trên khung, chung AGND.
3. ADC 12 bit của MCU không đủ cho mục tiêu ±0,2 %.
4. KB nối vào ngõ COIL_K1H (đóng liên tục); ngõ xung COIL_K1 để trống.
5. ECK250B hút 3,6 A lúc đóng: MOSFET lái cuộn và cầu chì 5 A của bo C chưa kiểm; phải đóng KP+ và KP− lệch nhau.
6. Khi lỗi, bo C tắt PWM kênh 1 ngay và kênh 3 sau khoảng 3 µs (mạch của NPC). Ở nửa dưới, van tích cực tắt trễ 3 µs.

## 8. Việc cho kỹ sư xem đầu tiên

1. Cách điện bo GD (mục 5) và thông số lỗ PressFIT.
2. Lái cổng +15 / −5 V trong khi datasheet mô-đun đo ở ±15 V; điện trở cổng 2,2 Ω là giá trị khởi đầu, datasheet đo ở 0,6 Ω.
3. Ba bảo vệ cứng thiếu (mục 6).
4. Bề dày đồng và nhiệt của bo PD.
5. Thiết kế từ của cuộn cảm (chưa có).

## 9. Trả lời soát chéo lượt 2 của phiên hệ thống (`0-he-thong/04-soat-cheo.md` mục 2.1)

| Mã | Xử lý |
|---|---|
| P-1 thiếu cầu chì bus cực âm | **Đã sửa:** thêm cầu chì aR 100 A ở cực âm (BUSN → DCN2). Contactor KB vẫn một cực như anh Hoài quyết |
| P-2 xả tụ khi mất 24 V | **Đã sửa theo Q2-3 phương án A:** rơ-le xả là loại thường đóng (chưa chọn mã). Mất 24 V thì xả qua điện trở xả. Điện trở xả đã đổi từ 2 kΩ sang 5,6 kΩ cỡ 300 W để chịu được liên tục khi KB dính (mục 11, X-5) |
| P-3 khoá ngược cực, watchdog cứng | **Chưa sửa.** Tài liệu đã ghi đúng là không có (mục 6). Cần bo phụ; chờ quyết |
| P-4 pack 800 V với bus 840 V | Không sửa mạch; theo Q2-1 phương án B (giảm công suất ở pack cao). Ngưỡng 770 V là ước của phiên hệ thống, **tôi chưa tính** |
| P-5 ngưỡng quá áp bus 488 V | Giữ 488 V của bo C; muốn 480 V thì đổi 1k15 → 1k33 trên bo C. Không có trễ |
| P-6 đo áp có dấu ở cả hai phía contactor | **Chưa đạt D-05:** phía bộ biến đổi (Vo1, Vo2) chỉ đo dương. Áp ở đó không âm được khi contactor mở; khi contactor đóng thì bằng Vpack đã đo có dấu |
| P-7 hiệu suất | Theo Q2-2 phương án A |
| P-8 ECK250B | Datasheet TE tải không được (lỗi 403); mã đặt hàng chưa đối chiếu |
| P-9 ADC 12 bit | Chưa sửa; điểm hở |
| P-10 mô phỏng 100 µF | **Đã chạy lại với 200 µF** (`mo-phong/ket-qua.md` mục 8). Kết luận không đổi; đỉnh dòng khi van chập cao hơn 10–13 % |
| P-11 số cũ | Đã sửa các chỗ "chưa chốt" trong `02` và `TOM-TAT.md` |
| P-12 đường dẫn máy trong `pcblib.py` | **Đã bỏ:** dùng biến môi trường `RB_JAVA` |
| P-13 DRC và luật 7,9 mm | Cả 4 bo DRC 0 lỗi. Luật 7,9 mm của bo GD đúng là thấp hơn `02` — xem mục 3 |

Cáp bus tới kênh (phân xử của phiên hệ thống: hai cáp song song cách 30–40 mm, dài ≤ 1 m, khoảng 1,1–1,2 µH): nằm trong khoảng 1–5 µH mà mô phỏng cho là ổn định. Mức 0,5–1 µH phiên hệ thống nhờ tính lại thì tôi mới có một điểm 0,3 µH: 25 A rms chạy về tụ của AC→DC (so với 3,8 A ở 1 µH), tức **không nên ngắn hơn 1 µH**; chưa quét điểm 0,5 µH.

## 10. Trả lời ba việc kiểm của phiên hệ thống (13/12/2026, tối)

### 10.1 Áp pack đủ công suất theo áp bus (Q2-1)

Điều kiện mạch hạ áp: áp tại cọc pack ≤ độ rộng xung lớn nhất × áp bus tại kênh − sụt áp.

- Độ rộng xung lớn nhất 0,97 là **giả định** của tôi (dead-time 2 µs ở 16 kHz); nếu dead-time phải là 3 µs thì còn khoảng 0,95. Chưa chốt, chờ đo xung kép.
- Sụt áp: khoảng 3 V (hai cuộn cảm 5 mΩ và hai van đang dẫn ở 62 A; ước).
- "Áp bus tại kênh" là áp thật lúc có tải, tức đã trừ độ dốc tải của AC→DC (mô phỏng: đặt 840 V thì ở 50 kW còn khoảng 823 V với một mô-đun AC→DC).
- "Áp tại cọc pack" khi sạc = sức điện động pack + dòng × điện trở pack và cáp.

| Áp bus tại kênh lúc có tải | Áp cọc pack cao nhất còn đủ dòng (0,97) | Nếu chỉ đạt 0,95 |
|---|---|---|
| 800 V | 773 V | 757 V |
| 823 V | 795 V | 779 V |
| 840 V | 812 V | 795 V |
| 860 V | 831 V | 814 V |
| 880 V | 851 V | 833 V |

Số 770 V của phiên hệ thống ứng với bus tại kênh khoảng 800 V (ở 0,97) hoặc 814 V (ở 0,95): dùng được làm ngưỡng an toàn cho bus từ 823 V trở lên. Tính tay; chỉ có một điểm mô phỏng đối chiếu (bus 823 V, cọc pack 803 V: không giữ được dòng — khớp với bảng). Khi xả, bus cao hơn nên không bị giới hạn này.

### 10.2 Đường nối pack – bus khi khoá xung, và tụ xuống vỏ (I1, I2)

Khi khoá xung và contactor pack đang đóng, các diode của mô-đun đều phân cực ngược (áp mỗi nửa đầu ra thấp hơn áp nửa bus), nên **không có đường dẫn trực tiếp**. Chỉ còn các điện trở sau (giá trị theo schematic):

| Đoạn | Điện trở | Linh kiện |
|---|---|---|
| Pack+ ↔ điểm giữa M | 2,014 MΩ | chuỗi đo Vo1 trên bo SD |
| Điểm giữa M ↔ pack− | 2,014 MΩ | chuỗi đo Vo2 |
| DC+ ↔ M, và M ↔ DC− | 97 kΩ mỗi đoạn | điện trở cân bằng 102 kΩ song song chuỗi đo 2,016 MΩ |
| DC+ (trước contactor bus) ↔ DC− | 2,012 MΩ | chuỗi đo Vbus |
| Pack+ ↔ pack− (phía pack của contactor, luôn nối) | 2,02 MΩ | chuỗi đo Vpack |

Nhìn từ bus, một điểm chạm vỏ ở phía pack nằm sau khoảng **1,06 MΩ** (hai chuỗi 2,014 MΩ song song, cộng hai đoạn 97 kΩ song song). Hệ quả: **board giám sát đấu ở bus không thấy được lỗi cách điện phía pack khi khoá xung** với ngưỡng 500 kΩ / 100 kΩ — chập hẳn xuống vỏ cũng chỉ hiện ra khoảng 1 MΩ. Khi đang đóng cắt thì pack nối với bus qua van và cuộn cảm (trở kháng một chiều thấp) nên thấy được. Khi contactor pack mở thì phía pack tách hẳn khỏi bus.

Muốn thấy lỗi phía pack lúc khoá xung thì phải thêm điện trở xác định từ mỗi cực đầu ra về điểm giữa (ví dụ 200 kΩ mỗi cực, khoảng 0,8 W ở 400 V), hoặc để board giám sát đo trong lúc kênh đang đóng cắt. Tôi chưa thêm gì vào schematic; phiên hệ thống quyết.

Tụ xuống vỏ của một kênh: **schematic không có tụ Y nào** (cọc PE chỉ nối ở hai đầu nối). Chỉ có điện dung ký sinh — đế mô-đun với tản nhiệt, cuộn cảm với khung, hàng rào của các nguồn cách ly — **chưa tính và chưa có số**. Chưa làm EMC cho DC→DC; nếu sau này thêm tụ Y thì con số này đổi.

### 10.3 I²t qua cáp 16 mm² khi không có cầu chì nhánh — **chưa kết luận được**

- Sức chịu của cáp đồng 16 mm² theo công thức đoạn nhiệt (k × S)²: 3,4 triệu A²s với k = 115 (cách điện PVC), 5,2 triệu với k = 143 (XLPE). Hệ số k theo trí nhớ về IEC 60364-5-54. Khớp với ước của phiên hệ thống.
- Phần xả tụ: năng lượng tụ trên bus (4 mô-đun AC→DC × 1500 µF và 3 kênh × 150 µF ở 880 V) khoảng 2,5 kJ. Dù toàn bộ đốt trên chính hai dây cáp dài 1 m (2,3 mΩ) thì I²t cũng không quá khoảng 1,1 triệu A²s. Cáp ngắn hơn thì cận này cao lên tỉ lệ nghịch (0,5 m: 2,2 triệu). Tính tay.
- Phần dòng nối tiếp sau đó **không tính được**: lưới cấp qua diode của 4 mô-đun AC→DC, và pack của 3 kênh kia cấp qua diode của mô-đun DC→DC. Nó kéo dài tới khi cầu chì cắt. Datasheet Mersen D100QS chỉ cho dòng cắt nhỏ nhất (cỡ 100 A: 1920 A trong 40 ms, tức khoảng 0,15 triệu A²s ở điểm đó), không có bảng I²t; dưới 1920 A hãng không bảo đảm cắt. Cầu chì F5/F6 của AC→DC mới ghi loại "gBat 80 A", chưa có mã nên không có đường cong.
- Để kết luận cần: mã và đường cong I²t của F5/F6, dòng ngắn mạch lưới qua mô-đun AC→DC, và bảng I²t của D100QS (hỏi hãng). Cho tới lúc đó, **không nên coi việc bỏ cầu chì nhánh là đã được kiểm**.

### 10.4 Cáp bus ngắn 0,3–1,2 µH (mô phỏng, `mo-phong/ket-qua-sim-capngan.txt`)

Một kênh, một mô-đun AC→DC 1500 µF, tụ ra 200 µF, lệch pha 180°, van lý tưởng. Dòng gợn chạy sang tụ của AC→DC (A rms, ở 32 kHz):

| Điện cảm vòng cáp | 333 V / +150 A | 200 V / +150 A | 600 V / +83 A | 333 V / −150 A |
|---|---|---|---|---|
| 0,3 µH | 25,9 | 47,5 | 24,8 | 37,6 |
| 0,5 µH | 9,8 | 17,5 | 9,4 | 14,5 |
| 0,7 µH | 6,5 | 10,8 | 6,0 | 11,9 |
| 1,0 µH | 4,1 | 6,9 | 4,0 | 5,7 |
| 1,2 µH | 3,6 | 5,6 | 3,7 | 4,8 |

- **Không mất ổn định** ở điểm nào trong dải này; gợn áp nửa bus 4–9 V, gợn dòng pack ≤ 0,24 A rms. Lọc áp nửa bus trong firmware không đổi kết quả ở cáp ngắn.
- Cái bị ảnh hưởng là dòng gợn đẩy sang tụ của AC→DC: gần như tỉ lệ nghịch với điện cảm cáp. Điểm xấu nhất là pack áp thấp dòng lớn (200 V / 150 A), xấu hơn điểm 333 V tôi báo trước đây.
- **Cận dưới thật phụ thuộc tụ của AC→DC chịu thêm được bao nhiêu dòng gợn ở 32 kHz — tôi không có số đó.** Với 1,1–1,2 µH: tới 5,6 A rms mỗi kênh. Với 0,7 µH: tới 12 A. Với 0,5 µH: tới 18 A. Bốn kênh cùng chạy thì cộng lại (cùng pha sóng mang thì cộng thẳng); chưa mô phỏng 4 kênh.
- Đề xuất: giữ ≥ 1 µH. Nếu buộc phải ngắn hơn thì phiên AC→DC phải xác nhận dòng gợn cho phép của tụ.

## 11. Trả lời X-1…X-6 của phiên hệ thống (13/12/2026, tối)

### X-1 Trễ mạch quá áp cứng nửa bus (488 V)

Chuỗi tín hiệu: chia áp bo SD → lọc 1 nF tại điện trở lấy mẫu 6,2 kΩ (hằng số thời gian 6,2 µs) → AMC1411 → tầng vi sai bo C có lọc 100 Ω + 10 nF (1 µs) → bộ so sánh (< 100 ns theo yêu cầu ghi trong schematic AC→DC) → cổng khoá xung.

**Ước khoảng 10 µs**, tính từ các hằng số RC; trễ của AMC1411 tôi lấy cỡ 2–3 µs theo trí nhớ, **chưa đọc datasheet** (thư mục datasheet của AC→DC không có file của nó). Nhỏ hơn nhiều so với 100 µs của D-02. Trong 10 µs nửa bus tăng thêm nhiều nhất khoảng 5 V (150 A vào 300 µF). Chưa mô phỏng, chưa đo.

### X-2 Tụ vào lệch dung sai làm lệch hai nửa bus sau nạp mềm

Đúng, và xấu hơn con số firmware thử: mã tụ B32778G8107 có hai cấp dung sai, J = ±5 % và K = ±10 % (datasheet). Nạp mềm (15 ms) nhanh hơn nhiều so với điện trở cân bằng (hằng số thời gian 102 kΩ × 300 µF ≈ 31 s), nên áp chia theo điện dung:

| Lệch điện dung giữa hai nửa | Lệch áp ở bus 880 V | Nửa cao ở bus 920 V |
|---|---|---|
| ±5 % mỗi nửa, ngược chiều | 44 V | 483 V |
| ±10 % mỗi nửa, ngược chiều | 88 V | **506 V — vượt 488 V, khoá ngay khi nạp** |
| Ghép cặp tới ±1 % | 9 V | 465 V |

Mỗi nửa là 3 tụ song song nên lệch thực tế thường nhỏ hơn trường hợp xấu nhất, nhưng không được bảo đảm.

Biện pháp, theo thứ tự tôi đề xuất:
1. **Ghép cặp lúc lắp:** đo 6 tụ, chia sao cho tổng hai nửa lệch nhau ≤ 1 %, và đặt mua cấp J (±5 %). Không đổi mạch. Đã ghi vào BOM là yêu cầu lắp ráp cần thêm.
2. **Firmware không báo sẵn sàng khi hai nửa còn lệch quá khoảng 15 V** (ở bus 920 V thì còn cách 488 V khoảng 20 V). Với tụ đã ghép cặp thì đạt ngay; không ghép cặp thì phải chờ tới khoảng một phút.
3. Không đề xuất hạ điện trở cân bằng: muốn kéo về trong 5 s thì cần khoảng 15 kΩ mỗi nửa, toả 13 W liên tục mỗi nửa.

Tự cân bằng bằng bộ biến đổi lúc chưa có tải chỉ làm được bằng cách nạp hai tụ ra lệch nhau, trái với bước nâng áp tụ ra bằng áp pack trước khi đóng contactor; tôi không đề xuất.

### X-3 Pack tự ngắt lúc đang sạc

- **Áp ra bị chặn tự nhiên ở áp bus:** mỗi nửa đầu ra nối về nửa bus của nó qua cuộn cảm và diode của van trên, nên áp cọc pack không vượt được áp bus (cộng phần bus dâng do năng lượng trả về). 861 V mà firmware thấy khớp với điều đó. Giới hạn tuyệt đối là ngưỡng quá áp bus 976 V.
- Định mức: tụ ra hai nửa nối tiếp, mỗi tụ cấp 800 V, mỗi nửa không quá 488 V — đủ. Contactor pack, cầu chì pack và chuỗi đo đều theo 1000 V. Kênh đo Vo1, Vo2 bão hoà ở khoảng 550 V mỗi nửa, đủ. **Đầu nối pack và cáp pack phải theo 1000 V, không theo áp pack** — việc của cơ khí và hệ thống.
- Phần năng lượng cuộn cảm sau khi khoá xung chỉ nâng áp ra thêm khoảng 11 V (0,9 J vào 100 µF ở 760 V). Phần còn lại của cú vọt là do vòng điều khiển còn đẩy dòng: 62 A vào 100 µF là 0,62 V mỗi µs, tức 100 V sau 160 µs. Muốn giữ dưới 50 V thì phải khoá xung trong khoảng 80 µs.
- **Mạch cứng chặn quá áp đầu ra:** bo C không có và ngưỡng phải đổi theo từng pack, nên mạch so sánh ngưỡng cố định không dùng được. Đề xuất không cần sửa bo: hai kênh Vo1, Vo2 đang vào chân PA1 và PA7 của MCU, là ngõ vào của hai bộ so sánh tương tự trong chip (COMP1, COMP2), ngưỡng lấy từ DAC trong chip và ngõ ra nối thẳng vào khối khoá xung của HRTIM, không qua phần mềm. **Việc gán chân và nối nội bộ này tôi ghi theo trí nhớ về tài liệu STM32G474; phiên firmware phải đối chiếu.** Nó nhanh như mạch cứng nhưng vẫn nằm trong MCU, nên không thay được một mạch độc lập nếu MCU treo.

### X-5 Rơ-le xả thường đóng và contactor bus dính

Đã đổi điện trở xả từ 2 kΩ sang **5,6 kΩ, cỡ 300 W, bắt khung** (chưa chọn mã):
- Xả 250 µF của kênh (tụ vào và tụ ra, tụ ra xả theo qua diode) từ 880 V xuống 60 V trong khoảng 3,8 s; 4,1 s nếu tụ lớn hơn 10 %. Đạt 5 s của D-13. Tính tay.
- Khi contactor bus dính và mất 24 V: toả liên tục 138 W ở 880 V, 170 W ở 976 V. Điện trở chọn để chịu mức đó nên không cần bảo vệ nhiệt, nhưng nó nóng — cơ khí phải bắt lên khung kim loại có gió.
- Nếu rơ-le xả không mở được lúc nạp mềm: bus vẫn lên 98 %, điện trở nạp mềm chịu thêm 2,4 W liên tục. Chấp nhận được.

### X-6 Chân chưa có trên bo C

| Tín hiệu firmware cần | Trên bo C dùng lại |
|---|---|
| Khoá liên động đầu nối pack | **Không có chân riêng.** Ba ngõ vào tiếp điểm phụ (PE3–PE5) đã dùng hết. Đề xuất mắc tiếp điểm khoá liên động nối tiếp vào mạch cấp +24V_SAFE cho cuộn hút: rút đầu nối là contactor nhả bằng phần cứng; firmware thấy qua tiếp điểm phụ. Chưa vẽ |
| Watchdog ngoài | **Không có** (điểm hở đã ghi) |
| Đường xả tụ ra | **Không có chân và không cần:** tụ ra xả theo tụ vào qua diode của mô-đun khi rơ-le xả đóng. Nếu contactor bus còn đóng và bus còn điện thì tụ ra giữ áp — đúng như mong đợi |
| Cảm biến nhiệt thứ ba | **Có:** bo C có ba ngõ NTC (PE12, PE8, PE9). Schematic gán tản nhiệt, cuộn cảm LA, cuộn cảm LB |

### Dời hai mô-đun ra xa nhau (nhiệt đế 84 °C)

Cơ khí tính cách tâm 190 mm chỉ giảm khoảng 2 °C. Về phía bo mạch: bo PD sinh từ script nên đổi bước được, nhưng bo dài thêm 100 mm theo chiều đó và phải chạy lại DRC; mạch vòng chuyển mạch của từng nửa không đổi. Tôi không đề xuất dời vì lợi 2 °C không đáng. Mối nối ở đế 84 °C ước 133 °C, dưới giới hạn 150 °C (`giao-cho-co-khi.md` mục 7). Chưa đổi layout.

### Ổn định với cáp bus dài khi firmware chỉ lọc phần chung của áp bus (`mo-phong/ket-qua-sim-locchung.txt`)

Chạy 48 điểm: pack 333 V và 750 V, sạc và xả, cáp bus 1 / 5 / 10 / 20 µH, ba cách (không lọc, lọc từng nửa 1 ms, lọc phần chung 1 ms còn phần lệch lấy tức thời). Tụ ra 200 µF, van lý tưởng, vòng cân bằng của mô hình tôi (không phải của firmware).

| Trường hợp | Không lọc | Lọc từng nửa | Lọc phần chung (cách của firmware) |
|---|---|---|---|
| Sạc 333 V / 150 A, cáp 10 và 20 µH | **mất ổn định** | ổn định; 0,5 / 2,0 A rms sang tụ AC→DC | ổn định; 0,5 / 4,3 A rms |
| Sạc 750 V / 67 A, cáp 20 µH | **mất ổn định** (198 A rms) | ổn định; 0,3 A | ổn định; 0,4 A |
| Sạc, cáp 1–5 µH | ổn định | ổn định | ổn định |
| Xả, mọi cáp | ổn định | ổn định | ổn định |
| Lệch hai nửa bus lớn nhất | — | 7,4 V | 7,4 V |

- **Cách lọc của firmware (chỉ phần chung) chữa được mất ổn định ở mọi điểm tôi thử**, kém cách lọc từng nửa không đáng kể (cáp 20 µH: 4,3 so với 2,0 A rms).
- Mô hình của tôi **không tái hiện** được dao động điểm giữa mà firmware thấy khi lọc cả phần lệch lúc xả ở pack khoảng 750 V: ở đây lệch hai nửa chỉ 4 V với cả hai cách. Vòng cân bằng của tôi khác của firmware, nên điểm này tôi không xác nhận cũng không bác được.
- Mất ổn định chỉ xuất hiện lúc sạc (kênh hút công suất không đổi từ bus); lúc xả không thấy.
