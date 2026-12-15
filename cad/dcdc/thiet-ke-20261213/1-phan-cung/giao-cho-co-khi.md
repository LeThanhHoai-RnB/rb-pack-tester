# Giao cho phiên `dcdc-co-khi` — bản 2 (13/12/2026)

Thay bản 1. **Đã chốt (anh Hoài, 13/12):** phương án B, ±150 A, và mã linh kiện chính ở `03-ho-so-chon-ma.md`. **Mới ở bản 2:** đã có layout 4 bo (DRC 0 lỗi) nên kích thước bo là số thật của file; thêm mục 6 về toạ độ lắp. Chưa có mô hình 3D và chưa kiểm va chạm. Mục ghi "ước" vẫn là ước.

## 1. Khối chính của một kênh

| Khối | Số lượng | Kích thước, khối lượng | Lắp | Độ tin |
|---|---|---|---|---|
| Mô-đun bán dẫn Infineon FF450R12ME7_B11 | 2 | 152 × 62,5 × 17 mm (20,5 mm tới đỉnh chân), 345 g | Đế đồng lên tản nhiệt, vít M5; cực lực vít M6 ở mặt trên; chân điều khiển ép vào bo | Datasheet |
| Cuộn cảm 230 µH / 150 A (đặt riêng) | 2 | **ước** 200 × 150 × 180 mm, 10–14 kg mỗi cuộn | Bắt khung, cần gió | Thấp — chưa thiết kế từ |
| Tụ film TDK B32778G8107 | 10 (6 vào + 4 ra) | 60 × 45 × 57,5 mm mỗi tụ (rộng × cao × dài), 4 chân | Hàn trên bo PD, cần gió mát | Datasheet |
| Bo PD (tụ film + thanh cái) | 1 | **362 × 146 mm**, dày 2,4 mm; tụ cao 45 mm ở mặt trên; ước 2,5 kg cả tụ | Mép trái bắt lên 4 cực DC của hai mô-đun (vít M6), phần còn lại đỡ bằng 10 trụ **nhựa** M3 | File layout |
| Bo driver GD-U, GD-L | 2 | **100 × 74 mm**; linh kiện cao nhất 14,2 mm (nguồn cổng) | Úp ngang trên mô-đun, ép vào 7 chân phụ, 4 vít tự ren | File layout |
| Bo đo áp SD | 1 | **230 × 104 mm**; 5 lỗ M3 | Trụ nhựa; 10 dây cao áp hàn ở cạnh dưới, giắc 2×8 ở cạnh trên | File layout |
| Bo điều khiển | 1 | bo C của AC→DC: 220 × 160 mm | Ngăn điều khiển tách khỏi ngăn lực | Vừa |
| Hall LEM LA 205-S | 2 | như AC→DC | Bắt khung, cáp xuyên lỗ | — |
| Cảm biến đo dòng pack LEM IN 200-S | 1 | **93 × 78,8 × 49,5 mm**, lỗ xuyên Ø 28,2 mm, 295 g; giắc D-Sub 9 ở một cạnh; vỏ kim loại | Trên một cực pack. Bắt đứng 2 vít M5 hoặc nằm 4 vít M4. Vỏ nối đất; cáp xuyên lỗ phải có cách điện đủ áp bus; dây về cách cảm biến ≥ 30 mm | Datasheet (bản vẽ trang 11) |
| Contactor pack TE ECK250B | 2 | ~0,4 kg mỗi cái; kích thước **chưa đọc được** | Bắt khung | Thấp |
| Contactor bus, nạp mềm: TE ECK100B (kho) | 2 | Ø 39,5 × 57,8 mm, cọc M5, 0,18 kg | Bắt khung, cọc không quay xuống | Datasheet (hồ sơ AC→DC) |
| Cầu chì pack Mersen D100QS250-4 | 2 | Dài 129 mm, lỗ bắt cách 106 mm, 0,3 kg; đường kính chưa chắc (31 hoặc 38 mm) | Bắt bu-lông lên thanh cái | Datasheet một phần |
| Rơ-le xả cao áp thường đóng (chưa chọn mã) | 1 | chưa có | Bắt khung, cạnh điện trở xả | — |
| Cầu chì bus 100 A, 1000 V (hai cực) | 2 | chưa chọn mã | | — |
| Điện trở nạp mềm 100 Ω (nhận 71 J mỗi lần) | 1 | chưa chọn mã; cỡ vỏ nhôm 50–100 W | Bắt khung | Thấp |
| Điện trở xả 5,6 kΩ cỡ 300 W vỏ nhôm | 1 | chưa chọn mã | **Bắt lên khung kim loại, có gió:** bình thường chỉ nhận xung 103 J, nhưng khi contactor bus dính sẽ toả liên tục 138–170 W | Thấp |
| Nhánh dập 470 µF + 0,3 Ω (tuỳ chọn, không lắp mặc định) | — | 2 tụ hoá Ø 35 × 50 nối tiếp (ước) | **Không có chỗ trên bo PD**; nếu cần thì đấu vào hai lỗ M6 vào của bo PD | Thấp |
| Nguồn ±15 V cho IN 200-S | 1 | chưa chọn mã; cỡ ray DIN | Ngăn điều khiển | Thấp |
| Cầu chì dây đo 1 A, 10×85 | 10 | đế cầu chì 1 cực gắn ray | Sát điểm lấy mẫu | Thấp |

## 2. Tổn hao để tính gió

| Khối | 333 V / 150 A (xấu nhất) | 500 V / 100 A | 800 V / 62,5 A | Độ tin |
|---|---|---|---|---|
| Bán dẫn, IGBT đề xuất (lên tản nhiệt) | 1,33 kW | 0,87 kW | 0,53 kW | Nội suy từ datasheet, ±30 % |
| Cuộn cảm (2 cuộn) | ~0,25 kW | ~0,12 kW | ~0,06 kW | Thô |
| Cầu chì pack (2 cái) | ~35 W | ~15 W | ~6 W | Từ 23 W ở 0,8 định mức |
| Tụ film, thanh cái, contactor | ~60 W | ~30 W | ~15 W | Ước |
| Điều khiển, driver, cảm biến (không kể quạt) | ~40 W | ~40 W | ~40 W | Ước |
| **Tổng** | **~1,7 kW** | **~1,1 kW** | **~0,65 kW** | |

Tản nhiệt cho IGBT: mục tiêu mặt tản nhiệt ≤ 80 °C ở môi trường 45 °C → cần khoảng **0,026 K/W** cho hai mô-đun, cùng cỡ với tản nhiệt 0,023 K/W của AC→DC.

Số ở 100 A (phiên cơ khí hỏi): dùng cột 500 V / 100 A.

## 3. Dòng và cáp

| Đường | Dòng | Ghi chú |
|---|---|---|
| Pack+ và pack−, từ cuộn cảm qua cầu chì, contactor ra cọc | 150 A liên tục | **Cả hai cực đều đi qua cuộn cảm.** Datasheet ECK250B đo với dây 185 mm² cho 300 A; cỡ dây cho 150 A chưa tính |
| DC+ và DC− từ bus chung vào kênh | 61 A liên tục | Điện cảm vòng cáp phải trong **1–5 µH**: hai dây đi sát nhau, dài khoảng 1–5 m (ước). Không nối bằng thanh cái rất ngắn nếu chưa tính lại |
| Mô-đun ↔ tụ film | 150 A đỉnh xung, 74 A rms | Trên bo lực hoặc thanh cái xếp chồng, càng ngắn càng tốt |
| Điểm giữa M | Chỉ trong kênh; **không** nối sang kênh khác hay sang AC→DC | |

## 4. Trả lời câu hỏi của phiên cơ khí

- **Nguồn phụ:** đề xuất lấy 24 V từ nguồn phụ của tủ (như AC→DC), không đặt nguồn riêng trong mô-đun. Một kênh cần khoảng 40 W cộng quạt. Riêng ECK250B hút khởi động 3,6 A (27,7 W) trong lúc đóng.
- **Contactor phía bus hai cực hay một cực:** tôi đang vẽ một cực (dương) + cầu chì; phiên hệ thống quyết.
- **Kích thước cuộn cảm, tụ:** bảng mục 1; cuộn cảm là ước thô.

## 5. Còn thiếu

Mô hình 3D; kích thước ngoài của ECK250B và IN 200-S; đường kính cầu chì pack; thiết kế cuộn cảm. Datasheet ECK250B tải không được (lỗi 403).

## 6. Toạ độ lắp (từ file layout; gốc = tâm mô-đun, X dọc mô-đun, Y ngang, mm)

Số của mô-đun đọc từ ảnh bản vẽ trong datasheet Infineon Rev 1.30, **chưa ai đo lại**.

| Chi tiết | Toạ độ |
|---|---|
| Thân mô-đun | 152 × 62,5, cao 17 (20,5 tới đỉnh chân) |
| Lỗ bắt tản nhiệt | (±55; ±25), Ø 5,5 |
| Cực lực M6 | AC: (−68,5; ±11). DC+: (+68,5; +11). DC−: (+68,5; −11) |
| Vít tự ren giữ bo driver | (±47,25; ±28,75) |
| Bo driver | phủ X từ −50 đến +50; Y từ +33,2 đến −40,8 (nhô 9,5 mm ra ngoài thân mô-đun về phía chân 1, 2) |
| Hai mô-đun | Đặt song song, trục dài cùng chiều, **cách tâm 90 mm theo Y** (QU ở Y = 0, QL ở Y = −90). Hai bo driver khi đó cách nhau 16 mm |
| Bo PD | Mép trái ở X = +57,5 (cách mép bo driver 7,5 mm); phủ Y từ +35 đến −111; dài 362 mm theo +X ra ngoài mô-đun |
| Lỗ bắt cực trên bo PD (toạ độ bo, gốc góc trên trái) | (11; 24) QU DC+, (11; 46) QU DC−, (11; 114) QL DC+, (11; 136) QL DC− |
| Lỗ M6 vào từ bus trên bo PD | (27; 10) dương, (27; 136) âm |
| Lỗ M6 ra tụ đầu ra trên bo PD | (353; 20) VO1, (353; 126) VO2 |

Bước 90 mm giữa hai mô-đun là do tôi chọn để hai bo driver không chạm nhau; đổi được, nhưng đổi thì phải sửa bo PD. Nếu bo PD dài 362 mm khó bố trí, có thể tách phần tụ ra (2 cột bên phải) thành bo riêng — báo tôi để vẽ lại.

Cực AC của hai mô-đun (X = −68,5) đi cáp hoặc thanh cái tới hai cuộn cảm; đường này xuyên qua Hall LA 205-S.

## 7. Về bố trí bản 3 của cơ khí (13/12/2026)

- **Cáp cuộn cảm → cọc VO1/VO2 của bo PD, và bo PD → cầu chì pack, mỗi đoạn 0,5–0,8 m:** chấp nhận được về mạch. Hai đoạn này nằm sau cuộn cảm nên điện cảm thêm chỉ cộng vào 230 µH hoặc vào điện cảm cáp pack. Đi hai cực sát nhau. Đây là lập luận theo sơ đồ, chưa mô phỏng.
- **Đoạn cần ngắn là cực AC của mô-đun → cuộn cảm** (qua Hall LA 205-S): mang xung 440 V ở 16 kHz, là nguồn nhiễu chính. Giữ ngắn nhất có thể, xa dây tín hiệu và xa bo SD, bo C.
- **Nhiệt đế 84 °C ở 333 V / 150 A (cơ khí tính, công thức lan toả chưa kiểm):** vượt mục tiêu 80 °C. Mục tiêu 80 °C là do tôi tự đặt để có dự phòng; giới hạn của mô-đun là mối nối ≤ 150 °C, tức tản nhiệt ≤ khoảng 100 °C (chênh mối nối–tản nhiệt 49 K, `02` mục 6). Ở 84 °C mối nối ước khoảng 133 °C: còn trong giới hạn, nhưng dự phòng mỏng vì tổn hao có sai số ±30 % (tổn hao cao hơn 30 % thì cả đế và mối nối đều nóng thêm). Phần cứng không giảm được tổn hao với IGBT đã chọn; lối ra là giảm dòng theo nhiệt (Q2-4 đã duyệt) hoặc tản nhiệt lớn hơn.
