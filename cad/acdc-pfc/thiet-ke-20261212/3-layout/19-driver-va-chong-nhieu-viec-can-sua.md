# 19 — Layout driver và chống nhiễu: hiện trạng, ước lượng và việc cần sửa

Bản nháp 13/12/2026, cho yếu tố 4 và 5 anh Hoài nêu. **Mọi con số điện cảm, điện dung ở đây là ước lượng bằng công thức gần đúng, không phải kết quả trích xuất từ layout hay đo.** Cần kỹ sư điện tử công suất duyệt; nhiều mục chỉ chốt được bằng thử xung kép.

## 1. Hiện trạng đọc từ bộ sinh PCB

| Hạng mục | Hiện có | Nguồn |
|---|---|---|
| Vòng chuyển mạch | Mặt phẳng DC xếp chồng 4 lớp (NP / DCP / DCN / NP); 2 tụ film 2,2 µF sát chân DC của mỗi mô-đun | `tools/gen_pcb.py`, tài liệu 04 |
| Dây cổng trên bo P1 | Rộng 0,5 mm, từ chân mô-đun tới hàng chân bo driver, dài khoảng 45–110 mm; dây cổng và dây phát đi song song cùng lớp, cách tâm 1,1–3,1 mm | `tools/gen_pcb.py` dòng 156–166 |
| Dây trên bo driver G | Đi dây tự động, rộng 0,3 mm | `tools/pcblib.py` |
| Điện trở cổng | Mở 3,3 Ω, tắt 2,2 Ω (giá trị khởi đầu) | schematic |
| Khe cách ly trên bo G | 8 mm, bằng giới hạn của chính IC driver; có rãnh phay | `tools/gen_pcb_g.py` |
| Ba bo G | Dài 156 mm, bước mô-đun 122 mm: chồng nhau 34 mm, hai mặt bo cách 20 mm | hồ sơ 16 mục 5 |

## 2. Ước lượng điện cảm (chưa kiểm chứng)

| Vòng | Thành phần | Ước lượng |
|---|---|---|
| Chuyển mạch nửa bus (DCP–NP hoặc NP–DCN) | Trong mô-đun ~20 nH + tụ film ~15–20 nH + chân và mặt phẳng ~3–5 nH | **khoảng 40–45 nH** |
| Chuyển mạch dài của NPC (qua cả hai nửa) | Hai tụ film nối tiếp, đường trong mô-đun dài hơn | khoảng 60–80 nH |
| Vòng cổng, đoạn trên P1 | Cặp dây song song 0,5 mm: ~0,6 nH/mm khi cách 1,1 mm, ~1,1 nH/mm khi cách 3,1 mm | 25–65 nH (kênh 1, 2) / 50–120 nH (kênh 3, 4) |
| Vòng cổng, đoạn trên bo G và hàng chân | Dây 0,3 mm đi tự động, chưa ghép cặp | thêm khoảng 15–40 nH |
| **Vòng cổng tổng** | | **khoảng 50–150 nH**, mục tiêu nên dưới 30–40 nH |

Hệ quả ước tính:

- Vòng chuyển mạch 45 nH với tốc độ cắt dòng 2–4 kA/µs cho quá áp khoảng 90–180 V trên nửa bus 440 V. Còn trong định mức van nếu van là loại 1200 V như hồ sơ ghi; phải đối chiếu datasheet mô-đun và đo.
- Vòng cổng 100 nH với điện dung cổng cỡ 10 nF (theo trí nhớ cho IGBT 200 A) có trở kháng đặc tính khoảng 3 Ω, ngang với điện trở cổng: **có nguy cơ dao động cổng** và bật nhầm khi dv/dt cao. Đây là điểm yếu rõ nhất của layout driver hiện nay.
- Điện trở dây cổng 0,5 mm dài 100 mm khoảng 0,1 Ω, dây 0,3 mm dài 40 mm khoảng 0,07 Ω: không đáng kể về sụt áp và nhiệt (dòng trung bình cỡ chục mA). Lý do phải nới dây là điện cảm, không phải dòng.
- Hai bo G chồng 34 × 82 mm cách 20 mm: điện dung khoảng 1,2 pF; với dv/dt 15–20 kV/µs cho dòng dịch khoảng 20 mA giữa hai bo. Nhỏ, nhưng phải kiểm vì phía hạ áp của bo này có thể đối diện phía cao áp của bo kia.

## 3. Bảng việc

### 3.1. Sửa được ngay, không đổi bo

| # | Việc | Ghi chú |
|---|---|---|
| N1 | Tấm chắn cách điện giữa ba bo G (GPO-3 hoặc FR-4 1 mm, cao hơn bo 5 mm) | Xử lý chênh 880 V giữa hai pha ở chỗ chồng nhau |
| N2 | Phủ bảo vệ (conformal coating) bo G, bo S và vùng cao áp bo P2 | Bù cho khe 8 mm; cũng là yêu cầu chống bụi ẩm |
| N3 | Sàn thép tầng điều khiển nối đất nhiều điểm; cáp tín hiệu đi sát sàn, tách cáp lực | Sàn đã có trong bản rack |
| N4 | Lõi ferit kẹp trên bó dây cổng DC và trên cáp CAN | Lọc cổng DC đúng nghĩa là mục S5 |
| N5 | Firmware: đồng bộ sóng mang 4 mô-đun, tùy chọn lệch pha | Việc của phiên firmware; chưa làm |
| N6 | Chỉnh điện trở cổng, tụ DESAT theo kết quả xung kép | Đã ghi trong schematic là giá trị khởi đầu |

### 3.2. Phải sửa bo

| # | Việc | Bo | Mức độ |
|---|---|---|---|
| S1 | Dây cổng và dây phát rộng 1,0–1,5 mm, **đi chồng nhau trên hai lớp kề** (không song song cùng lớp), bỏ mặt phẳng DC dưới vùng dây cổng | P1 | Vừa: sửa bộ sinh, 3 pha giống nhau |
| S2 | Đi tay phía cao áp của bo G: driver → điện trở cổng → hàng chân ngắn nhất, dây 1 mm, có mặt phẳng phát bên dưới; tụ nguồn ±15 V sát chân IC | G | Vừa |
| S3 | Rút bo G xuống ≤ 118 mm để hết chồng nhau (xem mục 4) | G, P1 | Lớn |
| S4 | Bo C: đặt tay tụ lọc sát chân vi điều khiển, vùng đo tương tự có mặt phẳng riêng và vòng chắn, tách khỏi vùng lái cuộn hút | C | Lớn: hiện linh kiện đặt tự động |
| S5 | Lọc cổng DC: cuộn chặn đồng pha + tụ Y ở J2 | khung hoặc bo mới | Vừa; chưa có trong thiết kế |
| S6 | Thêm tụ film giữa DCP và DCN sát mô-đun cho vòng chuyển mạch dài | P1 | Nhỏ, nếu xung kép cho thấy cần |

### 3.3. Chỉ kiểm được bằng đo

| # | Việc |
|---|---|
| D1 | Quá áp lúc cắt, dao động cổng, bật nhầm: thử xung kép (mục 5) |
| D2 | Dòng đồng pha qua tụ ký sinh mô-đun–tản nhiệt (ước khoảng 1 A trong tài liệu 11) |
| D3 | Nhiễu dẫn và nhiễu bức xạ của cáp pha dài 0,8–1,2 m (anh đã chấp nhận cho mẫu đầu) |
| D4 | Nhiễu lên các kênh đo dòng, đo áp khi chạy đủ công suất |
| D5 | Dòng dịch giữa các bo G và qua nguồn cách ly driver |

## 4. Phương án cho ba bo driver chồng nhau — cần anh chọn

| | G-1 — Tấm chắn cách điện | G-2 — Làm lại bo G ngắn ≤ 118 mm | G-3 — Đưa driver lên bo P1 |
|---|---|---|---|
| Thay đổi | Thêm 2 tấm GPO-3; không đổi bo | Bo G mới: linh kiện hai mặt, cao tối đa 95 mm (trần là sàn điều khiển) | Bỏ bo G và hàng chân; 12 kênh driver nằm trên P1 cạnh mô-đun |
| Chồng nhau | Vẫn chồng, có tấm chắn | Hết | Hết |
| Vòng cổng | Không đổi (vẫn phải làm S1, S2) | Ngắn hơn nếu làm cùng S2 | **Ngắn nhất**, dưới 20 nH khả thi |
| Rủi ro | Dòng dịch giữa bo chưa đo | Bo dày đặc hơn, khe 8 mm càng khó giữ | Làm lại P1 (bo đắt nhất); hỏng driver phải sửa trên P1 |
| Công | Ít | Vừa | Lớn |

**Đề xuất: G-1 cho mẫu thử đầu, làm kèm S1 và S2** ở lần sửa bo tới; quyết G-2 sau khi có kết quả xung kép. Lý do: G-1 không chặn tiến độ, còn điểm yếu thật (điện cảm vòng cổng) nằm ở cách đi dây, không ở chỗ chồng nhau.

## 5. Kế hoạch thử xung kép (double-pulse)

Mục đích: đo quá áp cắt, tốc độ dv/dt và di/dt, dao động cổng, kiểm bảo vệ DESAT, chỉnh điện trở cổng. Làm từng pha, trước khi chạy vòng kín.

| Bước | Nội dung |
|---|---|
| Chuẩn bị | Một bo P1 + một bo G + mô-đun trên tản nhiệt; nguồn DC phòng thí nghiệm có giới hạn dòng nạp bus qua điện trở; tải là cuộn cảm lõi không khí 100–300 µH mắc từ đầu ra pha về DCP, NP hoặc DCN tùy van thử. Không nối lưới, không nối pack |
| Dụng cụ | Máy hiện sóng ≥ 200 MHz; que vi sai cao áp ≥ 1,5 kV; que đo dòng Rogowski hoặc shunt đồng trục; que vi sai cho điện áp cổng, kẹp sát chân mô-đun |
| Bốn cấu hình | Van ngoài trên, van trong trên, van trong dưới, van ngoài dưới: mỗi van một lượt, đúng đường chuyển mạch ngắn và dài của NPC |
| Mức thử | Nửa bus 100 → 250 → 440 → 475 V (ngưỡng quá áp); dòng 25 → 70 → 140 → 190 A (ngưỡng cắt); nhiệt độ phòng trước, rồi đế 80 °C |
| Đo | Điện áp van lúc cắt (đỉnh), dv/dt, di/dt, điện áp cổng (dao động, mức âm, bướu Miller), năng lượng bật/tắt, thời gian trễ để kiểm dead-time 1,5 µs |
| Tiêu chí đạt (đề xuất) | Đỉnh điện áp van ≤ 80 % định mức; cổng không vượt ±20 V và không chạm ngưỡng mở khi van đối diện chuyển mạch; không dao động kéo dài quá 3 chu kỳ; DESAT tác động trong thời gian datasheet cho phép khi ngắn mạch thử ở mức thấp |
| Chỉnh | Điện trở cổng mở/tắt, tụ DESAT, thêm tụ film S6 nếu đỉnh điện áp vượt tiêu chí |
| An toàn | Rào chắn, xả tụ có đồng hồ, hai người, E-STOP cắt nguồn DC; không ai chạm khi bus trên 60 V |

Định mức điện áp van và thời gian chịu ngắn mạch phải lấy từ datasheet mô-đun trước khi thử; tôi chưa đối chiếu hai số này.

## 6. Quyết định 13/12/2026

**Anh Hoài chọn G-1** (tấm chắn cách điện, không đổi bo). Đã thêm vào mô hình 3D (khối 49: GPO-3 1 mm, 166 × 90, giữa hàng driver pha B và hai hàng pha A, C; cách mỗi bo 2,5 mm), bản vẽ GC-14 và BOM (sơn phủ bo). Việc S1, S2 (đi lại dây cổng) để lần sửa bo tới; G-2 quyết sau thử xung kép.

Lưu ý: tấm chắn dài 166 mm chỉ phủ đoạn giữa nơi ba bo chồng nhau; kích thước lấy từ mô hình khối, phải kiểm với bo thật.

## 7. Tình trạng 6 việc không đổi bo (13/12/2026)

| # | Việc | Đã làm trên hồ sơ | Còn lại |
|---|---|---|---|
| N1 | Tấm chắn giữa các bo driver | Khối 49 trong 3D, bản vẽ GC-14 | Kiểm kích thước với bo thật |
| N2 | Phủ bảo vệ bo G, S, R, vùng cao áp P2, vùng chân mô-đun P1 | Dòng BOM "Sơn phủ bo"; yêu cầu ở tài liệu 09 mục 6b | Chọn loại sơn (acrylic hoặc silicone, chịu ≥ 1,5 kV/mm), quy trình che giắc; làm khi lắp ráp |
| N3 | Sàn thép nối đất nhiều điểm, tách cáp tín hiệu và cáp lực | 6 dây bện nối đất trong BOM (mỗi sàn 3 điểm); quy tắc đi cáp: tín hiệu sát sàn tầng trên, cáp lực ở tầng khí cụ và trong khe trái | Máng cáp chưa có trong 3D |
| N4 | Lõi ferit trên cổng DC, cáp CAN và bó dây tín hiệu | Lõi chặn đồng pha cổng DC (đã có) + 4 ferit kẹp trong BOM | Chọn mã theo trở kháng ở 1–30 MHz; hiệu quả chỉ biết khi đo |
| N5 | Đồng bộ sóng mang 4 mô-đun | Đã báo phiên firmware | Việc của firmware; cần đường đồng bộ giữa các mô-đun (CAN hoặc dây riêng) — chưa có trong phần cứng |
| N6 | Chỉnh điện trở cổng, tụ DESAT | Kế hoạch thử xung kép ở mục 5 | Chỉ làm được trên mẫu thật |

Không việc nào trong sáu việc này thay đổi bo mạch. N2, N4, N6 chỉ hoàn tất khi có phần cứng.

## 8. Quyết định 13/12/2026 (thay mục 6)

Anh Hoài quyết **sửa ngay** bo driver nằm ngang và dời giàn tụ về phía gió mát, **thay cho G-1** ("sửa ngay trong lần này"). Tấm chắn G-1 (khối 49, GC-14) còn trong mô hình cho tới khi dựng lại theo phương án mới. Phương án trình ở `22-ho-so-phuong-an-driver-nam-ngang-va-gian-tu.md`, chờ anh chọn; chưa đi dây lại.

## 9. Kế hoạch thử xung kép sau khi đổi sang D-1 (13/12/2026)

Bảng ở mục 5 giữ nguyên, thêm các điểm sau:

- **Điểm kẹp que đo cổng:** bo driver che kín chân cổng của mô-đun. Đo điện áp cổng tại cụm chân cắm của từng kênh trên mặt trên bo driver (chân G và chân E cạnh nhau, cách chân mô-đun 5–9 mm; kênh 4 cách 42 mm).
- **Thứ tự kênh:** thử kênh 4 (van ngoài dưới) trước, vì đường cổng của nó dài nhất (ước 27 nH so với khoảng 20 nH của ba kênh còn lại). Nếu kênh 4 đạt thì ba kênh kia có dư.
- **So sánh:** ghi dao động cổng và bướu Miller của kênh 4 so với kênh 1. Nếu kênh 4 kém rõ rệt thì phương án dự phòng là dời đảo 4 vào giữa bo (đổi thứ tự đảo, cần thêm một chân cấp thế pha cho DESAT kênh 3).
- **Điện trở cổng:** vòng cổng nhỏ hơn bản cũ nhiều lần nên giá trị 3,3 Ω / 2,2 Ω có thể cho di/dt cao hơn dự tính; bắt đầu thử ở 4,7 Ω rồi giảm dần.
- **DESAT kênh 1:** đôi diode nay nằm trên P1; kiểm thời gian tác động riêng cho kênh này.
