# 02 — Thông số và tính toán thiết kế tầng DC→DC (bước 2)

Bản 13/12/2026, phiên `dcdc-phan-cung`. Thiết kế trên máy cho mạch điện áp cao; chưa có gì được chế tạo hay đo. **Phải được kỹ sư điện tử công suất duyệt trước khi gia công.**

Nguồn số: "tính tay" = `mo-phong/b2_tinh_toan.py`; "mô phỏng" = `mo-phong/ket-qua.md`; "datasheet" = số do tác tử tra cứu đọc ngày 13/12/2026, liệt kê nguồn ở `03-ho-so-chon-ma.md`; "giả định" = chưa có căn cứ, cần kiểm.

## 1. Thông số chốt và giả định

| Hạng mục | Giá trị | Trạng thái |
|---|---|---|
| Cấu hình | Phương án B: hai bộ hạ áp/tăng áp hai chiều xếp chồng, mỗi bộ trên một nửa bus; điểm giữa M riêng của kênh | **Anh Hoài chốt 13/12/2026** ("Chọn B") |
| Dòng pack lớn nhất | ±150 A liên tục | **Anh Hoài chốt 13/12/2026** ("dòng 150 A"). Phiên hệ thống đang ghi giả định 100 A ở O-02 — cần sửa theo |
| Công suất mỗi kênh | 50 kW hai chiều | O-01, anh Hoài duyệt theo đề xuất của phiên hệ thống 13/12/2026 |
| Dải áp pack | 50–800 V | Giả định O-03; "dưới 800 V" đã chốt |
| Bus | 880 V; chạy 840–920 V; không cắt trong 790–950 V; quá áp cứng của AC→DC 976 V | C-01, C-02, D-01 |
| Mỗi nửa bus một nhánh hay hai nhánh xen kẽ | **Một nhánh** (2 cuộn cảm 150 A) | Tôi chọn: ít linh kiện, mô phỏng đạt gợn. Hai nhánh chỉ cần nếu dùng lại mô-đun Vincotech |
| Tần số đóng cắt | 16 kHz, hai nửa lệch pha **180° (bắt buộc)** | Mô phỏng mục 1b: 0° gây cộng hưởng với giàn tụ AC→DC |
| Làm mát | Gió cưỡng bức, 0–45 °C | O-12, D-16 |

Sơ đồ nguyên lý một kênh:

```
bus DC+ ─ FB ─ KB ─┬──────────┬──── S1 ─┬─ LA ─┬─ FP+ ─ KP+ ─ pack+
            (KBP+R)│          Cu        S2     Co1
                   │   M ─────┼─────────┴──────┼── M
                 Rxả+Kxả      Cl        S3     Co2
bus DC− ───────────┴──────────┴──── S4 ─┴─ LB ─┴─ FP− ─ KP− ─ pack−
```

## 2. Điểm làm việc

| Đại lượng | Giá trị | Nguồn |
|---|---|---|
| Độ rộng xung | 0,054 (pack 50 V, bus 920 V) đến 0,952 (800 V, bus 840 V) | Tính tay |
| Xung hẹp nhất | 3,0–3,6 µs ở hai đầu dải (chu kỳ 62,5 µs) | Tính tay. Với dead-time 1,5 µs còn khoảng 1,5–2 µs dẫn thật: sát giới hạn của IGBT |
| Pack 800 V khi bus tụt dưới ~850 V | **Không giữ được 62,5 A** (cần độ rộng xung > 0,97) | Mô phỏng mục 1. Báo phiên hệ thống |
| Điểm nặng nhất về dòng và nhiệt | 333 V / 150 A (50 kW ở dòng lớn nhất) | — |
| Điểm gợn lớn nhất | pack ≈ 440 V (độ rộng xung 0,5) | — |
| Dòng phía bus | 57 A ở 880 V, 61 A ở 840 V (kể tổn hao 3 %) | Tính tay |

## 3. Cuộn cảm LA, LB

| Đại lượng | Giá trị | Nguồn |
|---|---|---|
| Điện cảm | 230 µH mỗi cuộn (ở dòng 0); còn ≥ 160 µH ở 200 A | Tôi chọn để gợn ≤ 21 % |
| Gợn xấu nhất | 31 A đỉnh–đỉnh (bus 920 V, pack 460 V); 32 A ở bus 950 V | Tính tay; mô phỏng 31 A |
| Dòng đỉnh làm việc | 164–166 A | Tính tay; mô phỏng ≤ 163 A |
| Dòng hiệu dụng | 150 A | — |
| Ngưỡng cắt quá dòng cứng | ±200 A | Đề xuất |
| Dòng bão hòa yêu cầu | ≥ 220 A | 1,1 × ngưỡng cắt |
| Năng lượng từ | 3,2 J ở 166 A; 4,6 J ở 200 A | Tính tay |
| Điện áp trên cuộn | Xung vuông 440 V (488 V lúc quá áp), 16 kHz; cách điện với đất theo 1000 V DC | — |
| Ước kích thước | 30 vòng, lõi 15 cm², dây 38 mm², tích diện tích ~430 cm⁴ | Tính tay, **rất thô**: giả định 1,0 T ở 200 A, 4 A/mm² |
| Ước tổn hao | ~100 W đồng mỗi cuộn ở 150 A; lõi chưa tính | Tính tay, thô |

Đây là linh kiện **đặt riêng**; thiết kế từ (vật liệu lõi, khe, nhiệt) chưa làm. Bản yêu cầu gửi nhà chế tạo sẽ viết ở bước 4 theo mẫu `23-yeu-cau-linh-kien-dat-rieng.md` của AC→DC. Hai cuộn giống hệt nhau; không ghép từ chung lõi.

## 4. Tụ đầu vào riêng (Cu, Cl) và điểm giữa M

| Đại lượng | Giá trị | Nguồn |
|---|---|---|
| Điện dung | 300 µF mỗi nửa = 3 tụ film 100 µF song song | Chọn theo dòng gợn |
| Dòng gợn | tới **74 A rms mỗi nửa** (333 V / 150 A) → 24,7 A mỗi tụ | Mô phỏng. Ứng viên tụ chịu 34,5 A ở 70 °C / 10 kHz (datasheet) → tải 72 % |
| Gợn áp nửa bus | 7,5 V đỉnh–đỉnh (1,7 %) | Mô phỏng |
| Điện áp làm việc | 440 V; 488 V lúc quá áp | — |
| Điện áp khi sự cố | **Một nửa có thể lên 710–870 V** trong vài ms khi van chập ở pack áp thấp | Mô phỏng mục 3. Ứng viên tụ cấp 800 V (700 V ở 85 °C) cho phép 1,5 × định mức trong 30 ms (datasheet) |
| Điện trở cân bằng | 100 kΩ mỗi nửa (chuỗi 3 điện trở), 1,9 W (2,4 W ở 488 V) | Tính tay |
| Điện dung đặt lên bus chung | 150 µF mỗi kênh (hai nửa nối tiếp) | Trả lời điểm hở H1 của phiên hệ thống |

**Điểm giữa không tự ổn định** (mô phỏng mục 4): firmware bắt buộc có vòng cân bằng; phần cứng có bảo vệ cứng quá áp từng nửa và đo áp từng nửa.

## 5. Tương tác với bus và dòng gợn cộng thêm vào tụ của AC→DC

| Điều kiện | Dòng gợn chạy về giàn tụ AC→DC | Nguồn |
|---|---|---|
| Lệch pha 180°, cáp bus 1–5 µH | 1,8–6,6 A rms mỗi kênh | Mô phỏng |
| Lệch pha 180°, cáp 0,3 µH | 26 A rms | Mô phỏng |
| Lệch pha 0°, cáp 1 µH | 149 A rms | Mô phỏng — cấm |

- Tụ hóa của AC→DC đang ở 7,9 A rms mỗi tụ (47 A rms mỗi nửa), sát định mức. Với cáp 1–5 µH, một kênh DC→DC cộng thêm dưới 7 A rms vào cả giàn (12 tụ mỗi nửa), tức dưới 1 A mỗi tụ.
- **Ràng buộc đi dây:** điện cảm vòng cáp từ bus chung tới mỗi kênh nằm trong **1–5 µH** (khoảng 1–5 m cáp đi đôi sát nhau — ước lượng). Ngắn hơn hoặc dài hơn phải tính lại.
- **Ổn định:** cáp ≥ 10 µH làm mất ổn định nếu không có biện pháp (mô phỏng mục 6). Yêu cầu firmware dùng áp nửa bus đã lọc ~1 ms khi tính độ rộng xung; bo lực để sẵn chỗ cho nhánh dập 470 µF + 0,3 Ω (không lắp mặc định).
- Chưa mô phỏng 4 kênh cùng chạy; chưa mô phỏng chung với mô hình gốc của AC→DC.

## 6. Tụ ra (Co1, Co2)

| Đại lượng | Giá trị | Nguồn |
|---|---|---|
| Điện dung | **200 µF mỗi nửa** = 2 tụ film 100 µF (cùng mã với tụ vào) | Mô phỏng 1c: 100 µF không đạt 1,5 A rms khi cáp chỉ 1 µH; 150 µF đạt 1,04 A; 200 µF đạt 0,70 A |
| Điện dung nhìn từ cọc pack | 100 µF | Dưới giới hạn 1000 µF của O-10 |
| Dòng gợn tụ ra | 9 A rms | Tính tay |
| Cộng hưởng LA–Co1 | 742 Hz với 200 µF (1,05 kHz với 100 µF) | Tính tay. Vòng dòng phải dập; dao động vi sai giữa hai nửa gần như không tự tắt (mô phỏng mục 5) |
| Năng lượng ở 800 V | 32 J | Tính tay |

Mô phỏng ở bước 3 chạy với 100 µF; cần chạy lại vòng kín với 200 µF sau khi chốt mã (cộng hưởng thấp hơn).

## 7. Nạp mềm phía bus và xả tụ

| Hạng mục | Giá trị | Nguồn |
|---|---|---|
| Nạp mềm (KBP + R) | 100 Ω: hằng số thời gian 15 ms, đỉnh 9,8 A, chênh ≤ 20 V sau 57 ms; điện trở nhận 58–71 J mỗi lần | Tính tay. Theo O-11: anh Hoài quyết 13/12/2026 contactor một cực (dương) + nạp mềm, cầu chì hai cực |
| Tiền nạp phía pack | **Không dùng điện trở.** Mô-đun tự nâng áp tụ ra bằng áp pack rồi đóng KP (O-10 phương án B, anh Hoài duyệt theo đề xuất 13/12/2026) | Tụ ra nạp từ bus bằng chính bộ biến đổi. Nếu anh Hoài chọn có điện trở thì thêm 1 contactor + 1 điện trở |
| Xả qua rơ-le thường đóng (sửa 13/12 tối) | **5,6 kΩ**: dưới 60 V sau khoảng 3,8 s (4,1 s nếu tụ +10 %); nhận tới 103 J (tụ vào 71 J + tụ ra 32 J). Chọn để chịu **liên tục** 138 W ở 880 V / 170 W ở 976 V khi contactor bus dính; cỡ 300 W bắt khung. Trước đây 2 kΩ (0,84 s) nhưng phải chịu 387 W liên tục | Tính tay. Tụ ra xả theo tụ vào qua diode của van trên |
| Xả thụ động | Điện trở cân bằng: dưới 60 V sau ~81 s | Tính tay. **Không đạt** 5 s của D-13 nếu mất nguồn điều khiển và rơ-le xả là loại thường mở — cùng điểm hở với AC→DC (K6). Cần anh Hoài hoặc kỹ sư quyết kiểu rơ-le xả |

## 8. Bán dẫn: tổn hao và nhiệt

Số dưới đây nội suy tuyến tính từ điểm đo datasheet (600 V, dòng danh định, 125 °C) về 440 V và dòng làm việc; điện áp bão hòa ở 150 A là giả định vì datasheet chỉ có đồ thị. Sai số có thể ±30 %. File: `mo-phong/b3_ton_hao.py`.

| Ứng viên (mỗi nửa bus 1 mô-đun nửa cầu) | 333 V / 150 A | 500 V / 100 A | 800 V / 62,5 A | Chênh nhiệt mối nối–tản nhiệt xấu nhất |
|---|---|---|---|---|
| IGBT Infineon FF450R12ME7_B11, 16 kHz | 1,33 kW (2,7 %) | 0,87 kW (1,7 %) | 0,53 kW (1,05 %) | IGBT 48 K, diode 49 K |
| IGBT Infineon FF300R12ME7_B11, 16 kHz | 1,28 kW (2,6 %) | 0,82 kW | 0,49 kW | IGBT 56 K, diode 69 K |
| SiC Infineon FF2MR12KM1H, 16 kHz | 0,38 kW (0,8 %) | 0,22 kW | 0,12 kW | ≤ 27 K |
| SiC Infineon FF2MR12KM1H, 32 kHz | 0,59 kW (1,2 %) | 0,35 kW | 0,20 kW | ≤ 43 K |
| SiC Wolfspeed CAB450M12XM3, 16 kHz | 0,45 kW (0,9 %) | 0,26 kW | 0,14 kW | ≤ 28 K |

- Với IGBT ở 16 kHz, **mục tiêu hiệu suất ≥ 98 % (O-13) không đạt ở vùng áp thấp, dòng lớn**: bán dẫn 2,7 % + cuộn cảm ~0,4–0,5 % + còn lại ≈ 96,7 % ở 333 V / 150 A; khoảng 98 % từ 500 V trở lên; khoảng 98,6 % ở 800 V. Với SiC đạt ở mọi điểm.
- Tản nhiệt cho IGBT: mối nối ≤ 150 °C liên tục, chênh 49 K → tản nhiệt ≤ 100 °C; đặt mục tiêu ≤ 80 °C. Cần (80 − 45) / 1,33 kW ≈ **0,026 K/W** cho cả hai mô-đun — cùng cỡ tản nhiệt 0,023 K/W của AC→DC.
- Tổn hao tổng một kênh cho phiên cơ khí: xem `giao-cho-co-khi.md`.

## 9. Phía pack: cầu chì, contactor, sự cố

### 9.1 Dòng sự cố

| Sự cố | Dòng | Ai cắt |
|---|---|---|
| Ngắn mạch cọc pack hoặc cáp (pack tự đổ vào) | 4–16 kA với pack 800 V nội trở 200–50 mΩ (**giả định tổng quát**); hằng số thời gian < 0,1 ms | Cầu chì pack (và bảo vệ trong pack) |
| Như trên, phần do bộ biến đổi cấp | Giữ ở 150 A; bảo vệ quá dòng **không** tự cắt | Firmware (áp ra sụt) |
| Van trên chập, pack dưới 440 V | 200 A sau 35–55 µs, 300–410 A sau vài trăm µs, sau đó bị chặn bởi điện trở mạch; hằng số thời gian vòng sự cố khoảng 4–5 ms (460 µH / ~0,1 Ω) | **Contactor** KP và KB. Cầu chì aR không cắt được vùng này (xem dưới) |
| Van dưới chập hoặc pack ngược cực mà vẫn đóng KP | Pack ngắn mạch qua 2 cuộn cảm: tăng 1,7 A/µs ở 800 V | Contactor trước, cầu chì khi dòng đã lớn |
| Ngắn mạch phía bus | Pack đổ lên bus qua diode van trên, không điều khiển được | Cầu chì pack, cầu chì bus |

### 9.2 Cầu chì

| Vị trí | Dòng làm việc | Cỡ | Ghi chú |
|---|---|---|---|
| Pack, cả hai cực (FP+, FP−) | 150 A | 250 A, 1000 V DC, loại aR | Cỡ = 150 / (0,85 × 0,8) = 221 A; hai hệ số là thông lệ, **chưa tra đường cong của hãng** |
| Bus, cực dương (FB) | 61 A | 100 A, 1000 V DC, aR | 90 A theo cùng cách tính |

Hai giới hạn đọc từ datasheet của ứng viên (Mersen D100QS):

- Định mức cắt DC chỉ đúng khi **hằng số thời gian mạch ≤ 1 ms**. Ngắn mạch tại cọc pack đạt (< 0,1 ms). Sự cố đi qua cuộn cảm 230 µH thì không đạt.
- Là loại aR nên có **dòng cắt nhỏ nhất**: 1510 A (cỡ 200 A), 2430 A (cỡ 250 A). Từ 200 A đến mức đó cầu chì không bảo đảm cắt; vùng này thuộc về mạch điện tử và contactor.
- Tổn hao: khoảng 23 W ở 0,8 dòng định mức mỗi cầu chì.

### 9.3 Contactor

Datasheet ECK100B: mang liên tục **150 A ở 40 °C, 100 A ở 85 °C**; đóng cắt 150 A / 1000 V được 100 lần; 300 A / 500 V được 5 lần; chịu 1500 A trong 30 ms; hai chiều; nhả ≤ 10 ms.

- Một ECK100B mỗi cực **không đủ** cho 150 A liên tục trong tủ 45 °C trở lên, và không có định mức cắt cho sự cố 300–400 A ở gần 880 V.
- Phương án và đề xuất: `03-ho-so-chon-ma.md`, mục contactor. Phía bus (61 A) và nhánh nạp mềm dùng ECK100B có sẵn là đủ về dòng mang.
- Mọi định mức đóng cắt của contactor là cho **tải trở**. Vòng sự cố ở đây có 230–460 µH nối tiếp. Chưa có căn cứ để nói contactor nào cắt được dòng sự cố qua cuộn cảm; cần kỹ sư xem và có thể cần mạch dập hồ quang.
- Khi dừng khẩn bình thường, dòng cuộn cảm về 0 sau 0,08–0,34 ms (mô phỏng), sớm hơn thời gian nhả, nên contactor mở ở dòng gần 0.

### 9.4 Ngược cực và khóa đóng

- Đo áp có dấu ở phía pack của KP (D-05).
- Khóa cứng: mạch so sánh cấm cấp điện cuộn hút KP+ / KP− khi áp phía pack nhỏ hơn −10 V, độc lập với firmware (trả lời điểm N7 của phiên hệ thống).
- Kiểu "pack tự tiền nạp" (đóng KP ở 0 V) không phát hiện được ngược cực trước khi đóng; khi đó dòng bị điện trở tiền nạp của pack giới hạn. Ghi nhận, chưa phân tích thêm.

## 10. Đo lường và độ chính xác

| Đại lượng | Cảm biến | Dùng cho | Sai số ước tính |
|---|---|---|---|
| iLA, iLB | LEM LA 205-S (đã duyệt ở AC→DC), 1:2000 | Vòng dòng, bảo vệ quá dòng cứng ±200 A | ±0,8 % (datasheet) — đủ cho điều khiển, **không đủ** cho mục tiêu đo ±0,2 % |
| Dòng pack (đo lường) | Cảm biến riêng trên một cực pack: ứng viên ở `03` | Số báo về trạm, tích Ah | LEM IN 200-S: cỡ chục ppm; LEM LF 210-S: ±0,27 % của 150 A trước hiệu chuẩn |
| Vu, Vl, Vo1, Vo2, Vpack | Chia áp + khuếch đại cách ly AMC1411 (như bo S của AC→DC) | Điều khiển, bảo vệ, đo | Khuếch đại ±0,2 % và trôi ±30 ppm/K (datasheet, cực đại); điện trở 0,1 % / 25 ppm/K; chuẩn áp 0,05 %. Sau hiệu chuẩn một điểm, trên ±25 K: ước ±0,15 % |
| Áp pack có dấu | Như trên, thêm mức lệch để đo được âm | Phát hiện ngược cực | AMC1411 chỉ nhận 0…2 V nên phải dời mức |

- Mục tiêu O-05 (áp ±0,1 %, dòng ±0,2 %): **dòng đạt được** với cảm biến riêng loại fluxgate; **áp sát biên**, cần hiệu chuẩn hai điểm và có thể cần bù nhiệt. Bảng trên là ước lượng của tôi, chưa phải bảng sai số đầy đủ; cần người làm đo lường xem.
- Vpack tổng = Vo1 + Vo2 đo bằng hai kênh thì cộng sai số; nên có một kênh đo thẳng giữa hai cọc pack.

## 11. Bảo vệ cứng (không qua vi điều khiển)

| Bảo vệ | Ngưỡng | Ghi chú |
|---|---|---|
| Quá dòng cuộn cảm | ±200 A, trễ ≤ 5 µs | Từ tín hiệu Hall, như AC→DC |
| Quá áp từng nửa bus | 480 V mỗi nửa (960 V tổng) | D-02 của phiên hệ thống đề xuất 960 V để DC→DC cắt **trước** ngưỡng 976 V của AC→DC. Điểm lệch L6: tôi theo 960 V |
| Quá áp từng nửa đầu ra | 440 V mỗi nửa (đề xuất) | Lớp cứng của D-14. Ngưỡng theo pack do trạm đặt là lớp phần mềm |
| DESAT | Theo driver | Ứng viên IGBT chịu ngắn mạch 8 µs ở 150 °C (datasheet); SiC 62 mm không công bố |
| Ngược cực | Vpack < −10 V → cấm đóng KP | Mục 9.4 |
| Dừng khẩn | Cắt nguồn cuộn hút mọi contactor + khóa xung | D-15 |
| Watchdog cứng | Khóa xung khi vi điều khiển treo | Điểm N6; sẽ thêm vào schematic |

## 12. Khoảng cách cách điện

Dùng cùng bộ số với AC→DC (`3-layout/13-cach-dien-be-rong-day-so-do-chan.md`), **ghi theo trí nhớ về IEC 60664-1, chưa tra bản tiêu chuẩn**:

| Giữa | Điện áp làm việc | Đường rò (FR-4 thường / CTI ≥ 600) |
|---|---|---|
| DC+ ↔ DC−, pack+ ↔ pack− | tới 976 V | 12,5 mm / 6,3 mm (cơ bản) |
| Mỗi cực ↔ M | 488 V bình thường; tới ~870 V khi sự cố | thiết kế theo 1000 V như trên |
| Mạng nổi ↔ mạch điều khiển, đất | 1000 V (khi một cực chạm đất, cực kia ở cả bus) | 25 mm / 12,6 mm (tăng cường), hoặc theo khe của linh kiện cách ly đã chọn kèm rãnh phay |

Bus 880 V thấp hơn 1100 V của bản AC→DC đầu nên các bo G, S đã thiết kế cho 1100 V dùng lại được về cách điện.

## 13. Điểm cần kỹ sư xem đầu tiên

1. Khả năng cắt dòng sự cố có cuộn cảm của contactor, và vùng 200 A–2,4 kA mà cầu chì aR không phủ (mục 9).
2. Một nửa bus lên tới 710–870 V khi van chập: tụ, mạch đo, driver của nửa đó.
3. Xung hẹp nhất 3 µs ở hai đầu dải áp với IGBT.
4. Ổn định điểm giữa và ổn định với cáp bus dài: mới kiểm bằng mô hình lý tưởng.
5. Thiết kế từ của cuộn cảm chưa làm.
6. Bảng sai số đo áp.
