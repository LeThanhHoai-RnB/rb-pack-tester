# 25 — Bốn điểm dự phòng thấp của bộ AC→DC: kiểm lại và phương án

Bản nháp 13/12/2026. Anh Hoài giao xử lý ("Giao xử lý", qua phiên A9). Tính tay bằng số liệu datasheet; **chưa có phép đo nào, cần kỹ sư điện tử công suất duyệt.** Chưa sửa schematic hay bo theo các phương án dưới đây; chỉ có ngưỡng quá áp cứng đã được đưa về giá trị đã duyệt (mục 1a).

## Bảng phương án chờ duyệt

| # | Điểm | Hiện trạng sau khi kiểm lại | Phương án | Đề xuất |
|---|---|---|---|---|
| 1 | Ngưỡng quá áp cứng so với contactor 1000 V | Danh định 976,5 V; xấu nhất 961…992 V (thống kê 969…984 V); cộng ~6 V do năng lượng cuộn cảm sau khi khóa xung → tối đa ~998 V | **1-A** giữ 976 V, thêm bước đo ngưỡng thật từng bo khi nghiệm thu (loại bo ngoài 968…985 V) · **1-B** hạ về 964 V (điện trở 1,30 kΩ): 948…979 V, nhưng chồng lên ngưỡng mềm 950 V của firmware · **1-C** giữ 976 V, đổi bộ so sánh quá áp sang loại lệch ≤ 1,5 mV: 965…988 V (mã chưa đối chiếu) · **1-D** đổi contactor loại 1500 V (bỏ 10.000 cái trong kho) | **1-A** |
| 2 | Thời gian xả tụ (yêu cầu 15: < 60 V trong ≤ 5 s) | 1 kΩ: danh định 4,0 s; xấu nhất **5,3 s — không đạt** | **2-A** giữ 1 kΩ, chấp nhận 5,3 s ở góc xấu · **2-B** 820 Ω: 3,3 s / xấu nhất 4,4 s · **2-C** 750 Ω: 3,0 s / xấu nhất 4,0 s · **2-D** 680 Ω: 2,7 s / 3,6 s | **2-C (750 Ω)** |
| 3 | Cầu chì AC aR 125 A, dòng xấu nhất 86,6 A | Ở 55 °C trong khoang cầu chì chỉ còn mang 108 A (tải 80 %); tính thêm hệ số tải chu kỳ 0,8 thì còn 87 A — hết dự phòng | **3-A** giữ 125 A · **3-B** lên 160 A cùng thân (PC30UD69V160TF): 139 A ở 55 °C, 111 A khi tính chu kỳ; I²t cắt 9,2 thay 4,9 kA²s | **3-B (160 A)** |
| 4 | Nhiệt đế tản nhiệt: 77 °C, ngưỡng giảm công suất 80 °C | Biên 3 K; sai số mô hình ±10…13 K nên đế thật có thể 67…90 °C | **4-A** giữ nguyên, đo trên mẫu thử rồi mới quyết · **4-B** ghi vào yêu cầu: lưới < 360 V và môi trường > 40 °C thì công suất tối đa 45 kW · **4-C** quạt áp cao hơn (ồn hơn, tốn thêm ~2 A 24 V) · **4-D** nâng ngưỡng firmware lên 85 / 95 °C (mối nối khi đó ~113 °C, giới hạn thiết kế 125 °C) | **4-A**, và 4-D nếu đo thấy đế > 75 °C |

Hai điểm phụ: **(5) rơ-le nạp K2 đủ**, **(6) nguồn cổng MGJ1 1 W đủ, dùng khoảng 62 %**. Chi tiết ở mục 5 và 6.

## 1. Ngưỡng quá áp cứng

**1a — đã làm (khôi phục giá trị đã duyệt).** Sau khi đổi chia áp sang 5 × 402 kΩ, hệ số đo là 4,592 mV/V. Điện trở ngưỡng đổi 1,10 kΩ → 1,15 kΩ 0,1 %: OV_REF = 2,5 V × 10 / 11,15 = 2,2422 V → **488,3 V mỗi nửa, 976,5 V cả bus**. Schematic ERC 0, bo C DRC 0 / 0.

**Sai số xấu nhất** (cộng thẳng, dải nhiệt ±40 K):

| Nguồn sai số | Số liệu | % ngưỡng |
|---|---|---|
| Chia áp 5 × 402 kΩ + 6,2 kΩ | 0,1 %, 25 ppm/K | 0,40 |
| AMC1411 hệ số | ±0,2 % max, ±30 ppm/K max (datasheet) | 0,32 |
| AMC1411 lệch | ±1,5 mV max, 10 µV/K (datasheet) | 0,13 |
| Tầng vi sai 10 k / 15 k | 0,1 % | 0,20 |
| Chuẩn REF3425 + chia 1,15 k / 10 k | 0,05 %, 6 ppm/K; 0,1 % | 0,10 |
| Bộ so sánh MCP6567 | lệch ±10 mV max, điển hình ±3 mV (datasheet) | 0,45 |
| **Tổng** | cộng thẳng **±1,59 %**; căn tổng bình phương ±0,72 % | |

→ ngưỡng thật **961…992 V** (xấu nhất), **969…984 V** (thống kê). Hệ số nhiệt của điện trở tầng vi sai chưa có trong BOM nên chưa tính.

Sau khi khóa xung, năng lượng trong 3 cuộn 300 µH đổ vào tụ: 8 J ở đúng mức cắt quá dòng 190 A → bus tăng thêm khoảng 5,5 V (ở dòng làm việc 122 A đỉnh: khoảng 2 V). Vậy bus tối đa khoảng 998 V nếu mọi sai số cùng chiều.

**ECK100B theo datasheet TE (11/24):** 1000 VDC là điện áp định mức đóng cắt; cắt 100 A / 1000 V được 1000 lần; chịu 1500 A trong 30 ms; thử điện môi 4300 V rms giữa hai tiếp điểm mở. Lúc quá áp cứng tác động contactor không đóng cắt: trình tự là khóa xung trước, mở K3/K4 khi dòng đã về gần 0. Vì thế con số 1000 V không phải giới hạn đánh thủng mà là giới hạn cắt có tải. Hãng không cho số liệu trên 1000 V.

**Vì sao đề xuất 1-A.** 1-B kéo ngưỡng cứng thấp nhất xuống 948 V, dưới ngưỡng mềm 950 V của firmware (ngưỡng mềm tự nó có sai số khoảng ±1,1 %, tức 940…960 V): chốt cứng sẽ nhảy trước ngưỡng mềm ở một phần số bo, phải xóa chốt bằng tay. 1-C chỉ thu hẹp được 4 V mỗi phía và cần chọn mã mới. Bước đo ngưỡng khi nghiệm thu (bơm áp vào từng kênh, ghi điểm nhảy) loại được bo rơi vào đuôi phân bố mà không đổi phần cứng.

## 2. Thời gian xả tụ

Góc xấu nhất thật: tụ B43544 dung sai ±20 % (datasheet, mã "M") → 1800 µF cả bus; điện trở +5 % và +0,5 % do nóng; bus bắt đầu từ 998 V (ngưỡng cứng xấu nhất, không phải 880 V).

| Điện trở | Danh định (1500 µF, 880 V) | Xấu nhất | Công suất đỉnh | Dòng đỉnh | Nếu K3/K4 dính, 880 V liên tục |
|---|---|---|---|---|---|
| 1 kΩ (hiện tại) | 4,0 s | **5,3 s** | 1,0 kW | 1,00 A | 774 W |
| 820 Ω | 3,3 s | 4,4 s | 1,2 kW | 1,22 A | 944 W |
| **750 Ω** | 3,0 s | **4,0 s** | 1,3 kW | 1,33 A | 1033 W |
| 680 Ω | 2,7 s | 3,6 s | 1,5 kW | 1,47 A | 1139 W |

- Năng lượng xung điện trở phải chịu: **896 J** ở góc xấu nhất (581 J danh định), không phụ thuộc giá trị điện trở. Yêu cầu ghi trong BOM "≥ 1 kJ" vẫn đúng.
- 750 Ω để lại 1 s cho thời gian đóng K6 và thời gian firmware chờ tiếp điểm phụ K3/K4 báo mở; 820 Ω chỉ để lại 0,6 s.
- Cầu chì nhánh xả F4 2 A và contactor K6 vẫn dư ở 1,33 A.
- **Chưa xác nhận:** khả năng chịu xung 0,9 kJ của Arcol HS300 (trang hãng chặn tải datasheet). Điện trở 300 W nhận 0,9 kJ trong 4 s là 225 W trung bình, dưới định mức liên tục khi bắt lên nền kim loại, nhưng phần tử dây quấn chịu xung đoạn nhiệt thì phải có số của hãng.
- **Điểm hở có sẵn, không do đổi điện trở:** K6 nay là loại thường mở, đóng chủ động. Mất nguồn điều khiển thì không có xả chủ động, chỉ còn xả thụ động (dưới 60 V sau khoảng 7 phút). Yêu cầu 15 ghi "khi dừng hoặc mất nguồn điều khiển" nên vế sau chưa đạt.

## 3. Cầu chì AC

Số liệu từ datasheet Mersen Protistor cỡ 30 (đã đọc file PDF của hãng): PC30UD69V125TF 125 A, I²t chảy 0,85 kA²s, I²t cắt 4,9 kA²s, 30 W; PC30UD69V160TF 160 A, 1,6 / 9,2 kA²s, 37 W; hằng số nhiệt a = 130. Cùng thân, cùng lỗ bắt.

Hệ số theo nhiệt độ môi trường A1 = √((a − θ)/(a − 30)) và hệ số tải chu kỳ khoảng 0,8 là **công thức trong hướng dẫn áp dụng của Mersen mà tôi ghi theo trí nhớ, chưa mở lại tài liệu gốc**; datasheet chỉ cho a = 130.

| Nhiệt độ quanh cầu chì | 125 A mang được | Tải ở 86,6 A | Có hệ số chu kỳ 0,8 | 160 A mang được | Tải | Có hệ số chu kỳ |
|---|---|---|---|---|---|---|
| 45 °C | 115 A | 75 % | 92 A | 148 A | 59 % | 118 A |
| 55 °C | 108 A | 80 % | **87 A** | 139 A | 62 % | 111 A |
| 65 °C | 101 A | 86 % | **81 A** | 129 A | 67 % | 103 A |

- Trạm test pack nạp–xả theo chu kỳ nên hệ số chu kỳ áp dụng được; với 125 A thì ở 55 °C hết dự phòng, ở 65 °C thiếu.
- Cầu chì 160 A tỏa 10,8 W ở 86,6 A, ít hơn 14,4 W của loại 125 A.
- **Phối hợp I²t với mô-đun:** datasheet Vincotech không cho dòng xung hay I²t của đi-ốt, nên không so được. Cầu chì aR ở đây giới hạn năng lượng sự cố từ lưới (dòng ngắn mạch sau biến áp 63 kVA khoảng 1,5–2,3 kA, cả hai cỡ đều cắt trong vài mili-giây) và bảo vệ dây; nó không cứu được IGBT. Bảo vệ quá tải vẫn là giới hạn dòng của firmware và aptomat phía biến áp.

## 4. Nhiệt đế tản nhiệt

- Mô hình (hồ sơ 09 và 17): lưới 342 V, 50 kW, 45 °C → đế 77 °C, mối nối 105 °C; một quạt hỏng → 80 / 108 °C. Ngưỡng firmware: giảm công suất từ 80 °C.
- Biên tới ngưỡng: 3 K. Độ tăng nhiệt của đế là 32 K; mô hình giải tích sai ±30–40 % → **±10…13 K**, tức đế thật có thể từ 67 đến 90 °C. Biên 3 K nhỏ hơn sai số mô hình, nên trên giấy không kết luận được máy có chạm ngưỡng hay không.
- Mối nối: giới hạn thiết kế 125 °C, mô-đun cho phép 175 °C tối đa. Đế 85 °C tương ứng mối nối khoảng 113 °C, vẫn dưới 125 °C. Vì vậy ngưỡng 80 °C đang thận trọng hơn mức cần.
- Góc 342 V + 45 °C + 50 kW liên tục là hiếm; khi chạm ngưỡng máy tự giảm công suất, không hỏng.
- Tôi không đổi ngưỡng firmware. 4-D nếu được chọn sẽ do phiên firmware làm.

## 5. Rơ-le nạp K2 ở lưới 440 V

Dòng nạp đỉnh = 440 × √2 / √3 / 22 Ω = **16,3 A đỉnh** (11,5 A hiệu dụng lúc đầu, giảm dần trong vài chục mili-giây, không phải 0,5 s liên tục). K2 là contactor Siemens 3RT2018-1BB41: con số 16 A là định mức AC-3 (động cơ); định mức AC-1 là 20–22 A ở 40 °C và dòng chịu ngắn hạn từ 92 A trở lên (datasheet). **Đủ, dự phòng lớn.**

## 6. Nguồn cổng MGJ1 1 W

Datasheet Vincotech: Qg = 1428 nC (0 → 15 V, 200 A). Quy về −5 / +15 V khoảng 1560 nC (cộng 5 V × Cies 26 nF). Ở 16 kHz: công suất cổng 0,50 W, dòng trung bình 25 mA. Cộng dòng tĩnh phía cách ly của UCC21750 (5,9 mA max): **0,62 W trên 1 W, 31 mA trên 50 mA mỗi nhánh — dùng 62 %.** Hai khóa trong của NPC chuyển mạch ít hơn nên còn nhẹ hơn. **Đủ.** Chưa kiểm: độ sụt áp +15 V của MGJ1 khi hai nhánh tải lệch nhau.

## Không dùng

Kết luận "thiếu tụ bus, cần 32 tụ" của DeepSeek không được dùng (theo yêu cầu của phiên A9: tự mâu thuẫn về dòng gợn cho phép).


## Quyết định (13/12/2026)

Anh Hoài duyệt theo đề xuất (nguyên văn: "Duyệt theo đề xuất"): **1-A** giữ chốt cứng 977 V, thêm phép thử nghiệm thu; **2-C** điện trở xả 750 Ω; **3-B** cầu chì lưới 160 A (Mersen PC30UD69V160TF); **4-A** giữ ngưỡng nhiệt, đo trên mẫu. Đã đưa vào schematic (603 linh kiện, ERC 0), BOM, sơ đồ đấu nối và mô hình 3D. Điện trở xả 750 Ω: xả về 60 V trong 3,0 s danh định, 4,0 s ở góc xấu nhất; đỉnh 1,33 A / 1,33 kW; năng lượng xung tới 0,9 kJ — **chờ hãng điện trở xác nhận chịu được**.

**Bổ sung từ phiên firmware (13/12):** khi bus bị nuôi từ ngoài (K3/K4 dính trên bus chung 880 V), mỗi lần thử xả điện trở 750 Ω nhận 516 J trong 0,5 s (1032 W) rồi firmware nhả K6. Firmware cho thử lại sau 10 s và chưa giới hạn số lần, tức trung bình khoảng 52 W nếu lặp mãi. Mức này nằm trong 300 W liên tục của HS300 khi bắt lên giá kim loại (số liệu tra web), nhưng khả năng chịu xung đơn chưa được hãng xác nhận. Điểm cần kỹ sư xem: có giới hạn số lần thử liên tiếp trong firmware hay không.

**Cập nhật 13/12 (theo phiên firmware, anh Hoài duyệt "Làm cả hai" bên đó):** firmware nay giới hạn tối đa 3 lần thử xả liên tiếp khi bus bị nuôi (516 J mỗi lần, khoảng 1,5 kJ tổng), sau đó khoá 10 phút; trung bình dài hạn xấu nhất khoảng 2,6 W trên R31. Thời gian chờ K2 đóng tăng lên 300 ms. Còn mở: đối chiếu 3 lần / 10 phút với datasheet gốc của HS300 (chưa có); trong 10 phút khoá bus chỉ xả qua điện trở cân bằng, đèn báo bus trên P1 vẫn chỉ thị.
