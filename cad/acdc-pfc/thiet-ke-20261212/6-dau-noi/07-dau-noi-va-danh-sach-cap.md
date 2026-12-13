# 07 — Đấu nối giữa các bo và danh sách cáp

Bản nháp 13/12/2026. **Chưa được kỹ sư điện tử công suất duyệt; tiết diện dây và cách bảo vệ nhánh rẽ phải tra lại tiêu chuẩn trước khi làm dây thật.**

## 1. Kết quả

- **54 cáp / bó dây, 189 lõi**, cộng 3 chỗ cắm trực tiếp bo–bo (ba bo driver cắm lên P1, không dây). Con số này đã gồm 17 cầu chì thêm ngày 13/12/2026 (mục 5).
- Mọi lõi đã được kiểm chéo với netlist schematic: **127 net đi ra khỏi một bo hoặc có linh kiện gắn khung đều liên thông, 0 lỗi**. Mọi chân của 38 giắc nối giữa các bo đều có lõi cáp.
- Phép kiểm có tác dụng thật: tôi cố ý làm sai 4 kiểu (bỏ một cáp, đảo hai chân Hall, lệch thứ tự chân một giắc 16 cực, đấu thiếu một dây cuộn rơ-le) và cả 4 lần nó đều báo lỗi đúng chỗ.
- 15 đầu cực phải bắt 2 dây (trên FL1, K1, K3, J2 và ba cuộn cảm phía lưới) — liệt kê trong `kiem-tra-dau-noi.txt`. Không đầu cực nào quá 2 dây.

## 2. File

| File | Nội dung |
|---|---|
| `so-do-dau-noi-luc.png` (.svg) | Sơ đồ 1/2: mạch lực, nhánh cao áp, dây lấy mẫu sang bo S |
| `so-do-dau-noi-tin-hieu.png` (.svg) | Sơ đồ 2/2: tín hiệu, điều khiển 24 V, chỗ cắm bo–bo |
| `bang-cap.md` | Bảng cáp theo nhóm, bảng loại dây, bảng từng lõi (đầu A, đầu B, net, màu) |
| `bang-dau-day-theo-giac.md` | Dùng khi lắp: đứng ở một giắc, từng chân đi cáp nào tới đâu |
| `danh-sach-cap.csv`, `danh-sach-loi.csv` | Cùng nội dung, dạng bảng tính |
| `tong-hop-day.csv` | Tổng mét dây từng loại, có cộng 30 % dự phòng |
| `kiem-tra-dau-noi.txt` | Kết quả kiểm chéo với netlist |

Tất cả sinh bằng `tools/gen_dau_noi.py` (chạy bằng Python của KiCad, đứng ở thư mục `thiet-ke-20261212`). Sửa cáp thì sửa trong file đó rồi chạy lại; không sửa tay các bảng.

## 3. Cách chia dây

| Nhóm | Mã cáp | Loại dây | Căn cứ chọn |
|---|---|---|---|
| Lưới 3 pha, từ cầu đấu J1 tới cọc AC của bo P1 | W01–W06 | 35 mm², 0,6/1 kV | Dòng liên tục xấu nhất 85 A rms (lưới 342 V). Có thể thay bằng thanh cái ở bước sau |
| Cổng DC, từ P1 qua K3/K4 ra J2 | W07–W08 | 16 mm², 1,5 kV DC | 50 kW / 1100 V = 45 A |
| Nối đất | W09, W10, W64 | 16 mm² (J1, J2), 4 mm² (còn lại) | Dây PE của mạch 35 mm² lấy 16 mm² |
| Nhánh 400 VAC: bo P2, 3 điện trở nạp, 3 điện trở dập | W11–W19 | 2,5 mm², 0,6/1 kV; đoạn trước cầu chì nhánh dùng dây cách điện kép | Giắc trên P2 định mức 16 A; dòng nạp đỉnh 13 A |
| Nhánh 1100 V DC: điện trở xả, điện trở nạp DC | W20–W22 | 2,5 mm², 1,5 kV DC | Dòng ≤ 5 A; chọn theo điện áp và độ bền cơ |
| Lấy mẫu cao áp sang bo S | W23–W28 | 0,5 mm², silicone ≥ 3 kV, từng sợi rời | Dòng cỡ mA; chọn theo điện áp |
| Đo áp S → C | W30 | 8 đôi xoắn có bọc | Mỗi tín hiệu vi sai một đôi |
| PWM + nguồn driver C → G-A/B/C | W31–W33 | 6 đôi xoắn có bọc | Nối 1–1 |
| 4 cảm biến Hall, 3 NTC | W34–W38 | 3 lõi có bọc; đôi xoắn | |
| Cuộn và tiếp điểm phụ K1…K6 | W40–W50 | 0,75 mm², mỗi cuộn một đôi xoắn | Đi qua cầu đấu XT1 |
| Nguồn phụ, quạt, E-STOP, CAN | W60–W63 | xem bảng | Một đầu là thiết bị chưa có trong schematic |

**Cầu đấu XT1 (12 cực, trong khoang điều khiển).** Giắc X37 của bo C chỉ có 2 chân +24V_SAFE cho 6 cuộn, nên tôi cho cả X37 và X38 về XT1, bắc cầu thành thanh +24V_SAFE, rồi mỗi cuộn đi một đôi dây riêng từ XT1. Cách này không đổi gì trên bo C.

**Đi dây.** Ba nhóm phải đi ba đường riêng: dây lực và nhánh cao áp sát đáy vỏ; dây lấy mẫu cao áp đi tách từng sợi, không bó chung với gì khác; cáp tín hiệu đi trên cao, sát vách ngăn. Cáp W06 (cuộn 300 µH → P1) mang điện áp xung PWM nên là nguồn nhiễu chính, cần giữ ngắn và xa cáp tín hiệu.

## 4. Điểm lưu ý — kỹ sư cần quyết

1. **Còn một đoạn nhánh chưa có bảo vệ: W16, từ điện trở nạp AC về phía tải của K1.** Phía lưới của nhánh nạp đã có cầu chì FB2/5/8, nhưng đầu kia nối thẳng vào đường lực sau K1. Tôi chưa thêm cầu chì ở đầu này (sẽ là 3 cầu chì nữa); thay vào đó đặt điện trở nạp sát K1 và dùng dây cách điện kép. Kỹ sư quyết có cần thêm không.
2. **Các đoạn dây trước cầu chì (W11, W13, W17, W23, W27) vẫn không có bảo vệ**, dài ước 300–550 mm theo mô hình khối. Phải giữ ngắn nhất có thể, cách điện kép, đi tách khỏi vỏ. Cách triệt để hơn là đưa cầu chì dây đo lên thẳng bo P1 và P2 ở lần sửa PCB sau.
3. **Cỡ cầu chì nhánh là chọn sơ bộ** (20 A cho hai nhánh vào P2, 25 A cho nhánh tụ lọc Cf). Chưa phối hợp với dòng xung của MOV 40 kA trên P2 (cầu chì 20 A có thể đứt khi sét đánh), và chưa tính dòng gợn thật qua Cf.
4. **Chưa biết nguồn phụ 24 V lấy điện từ đâu.** Nguồn phụ chưa được thiết kế chi tiết. Nó phải có điện trước khi K1 đóng, nên không thể lấy sau K1. Cáp cấp AC cho nguồn phụ vì thế chưa có trong danh sách.
5. **Quạt (đã xử lý ở tài liệu `7-lam-mat/09`):** dùng quạt 4 dây lấy 24 V thẳng từ nguồn phụ qua cầu chì 8 A (cáp W65); bo C chỉ điều tốc qua J8.2 và nhận báo tốc độ quạt số 1 qua J8.3 (cáp W61); J8.1 để trống. Năm quạt còn lại chưa được giám sát trực tiếp.
6. **Cáp PWM tới bo G-A dài khoảng 750 mm** (bo C nằm bên kia vách ngăn). Chạy được với cáp xoắn đôi có bọc, nhưng nên xét dời bo C hoặc đổi thứ tự pha để rút ngắn.
7. **Tiết diện dây là chọn sơ bộ.** Tôi lấy 35 mm² cho 85 A với giả định trong vỏ 60 °C và dây 90 °C, theo trí nhớ về bảng dòng cho phép, chưa tra IEC 60364-5-52 / IEC 61439-1.
8. **Chiều dài là ước lượng ±30 %** từ mô hình khối 3D (đã cập nhật 13/12/2026, có đủ cầu chì, điện trở dập và bo S).
9. Cầu chì ở dây tham chiếu của bo S (NP, DCN, OUT_N): nếu đứt thì đảo đo tương ứng trôi nổi và số đo sai. Firmware nên có kiểm tra hợp lý giữa các kênh áp; tín hiệu về bo C không đổi tên.
10. Cáp từ biến áp cách ly 50 Hz tới J1 và cáp từ J2 sang tầng DC/DC nằm ngoài mô-đun, không thuộc danh sách này. Ba đoạn W01, W07, W08 có thể thay bằng thanh cái — xem `4-vo/08-thanh-cai.md`.

## 5. Cầu chì thêm ngày 13/12/2026

Lần lập danh sách cáp đầu tiên cho thấy hai chỗ hở: dây 2,5 mm² rẽ từ mạch 125 A không có bảo vệ riêng, và dây lấy mẫu cao áp sang bo S không có gì hạn dòng. Schematic đã được sửa:

| Cầu chì | Số lượng | Vị trí trong mạch | Cỡ |
|---|---|---|---|
| FB1, FB4, FB7 | 3 | Đầu vào FL1 → bo P2 X11 (MOV, tụ X phía lưới, lấy mẫu áp lưới) | gG 20 A, 690 V AC, 10 × 38 |
| FB2, FB5, FB8 | 3 | Trước K1 → bo P2 X12 (rơ-le nạp K2, tụ X, tụ Y) | gG 20 A, 690 V AC, 10 × 38 |
| FB3, FB6, FB9 | 3 | Điểm giữa hai cuộn cảm → điện trở dập → tụ lọc Cf | gG 25 A, 690 V AC, 10 × 38 |
| FS1–FS3 | 3 | Bo P2 X17 → bo S (áp lưới) | 1 A, 690 V AC, 10 × 38 |
| FS4–FS6 | 3 | Bo P1 X7 → bo S (DCP, NP, DCN) | gPV 1 A, 1500 V DC, 10 × 38 |
| FS7, FS8 | 2 | Cầu đấu J2 → bo S (OUT_P, OUT_N) | gPV 1 A, 1500 V DC, 10 × 38 |

Cả 17 cầu chì gắn trên khung, không nằm trên bo nào, nên **hình dạng PCB của P1, P2, S không đổi**. Chỉ tên net trên P2 và S đổi (thêm tiền tố F hoặc S_ cho phần sau cầu chì); P2 và S đã được sinh lại và qua DRC 0 vi phạm. Bo C và ba bo driver không đổi gì.

## 6. Cập nhật 13/12/2026 (lần 2) — theo năm đề xuất anh Hoài duyệt

Số liệu hiện tại: **55 cáp, 191 lõi**, 0 lỗi so với netlist (thay cho các con số ở mục 1). Schematic: 566 linh kiện, ERC 0 lỗi; netlist và linh kiện của cả 7 bo mạch không đổi, nên không phải làm lại PCB.

| Việc | Đã làm |
|---|---|
| 1. Dây về của điện trở nạp AC | Thêm 3 cầu chì FB10–FB12 (20 A, đế 3 cực bắt sát K1). Cáp W16 nay đi từ điện trở tới cầu chì; đoạn W16A từ K1 tới cầu chì ước 400 mm, cách điện kép. Điểm lưu ý 1 ở mục 4 đã được xử lý |
| 2. Đoạn dây trước cầu chì | Giữ nguyên cho mẫu đầu (ngắn, cách điện kép, đi riêng). **Việc cho lần sửa PCB sau:** đưa cầu chì dây đo lên bo P1 và P2, cùng lúc nới khe cách điện cao áp–hạ áp |
| 3. Chống sét | Bộ chống sét chính loại lắp ray đặt ở **sơ cấp biến áp**, cầu chì dự phòng theo hãng — nằm ngoài mô-đun, chưa chọn mã. Varistor trên bo P2 giữ làm bảo vệ tinh; cỡ cầu chì FB1/4/7 phải lấy theo datasheet varistor khi chọn mã |
| 4. Cuộn 50 µH phía lưới | **Đã bỏ** (L1, L3, L5 và cáp W05). K1 nối thẳng sang cuộn 300 µH. Nhánh tụ lọc trích ở đầu vào cuộn 300 µH. Điều kiện: biến áp có điện áp ngắn mạch ≥ 4 % |
| 5. Nguồn phụ | 240 W, lấy 230 V từ phía sơ cấp biến áp qua giắc riêng ở mặt sau (cáp W66), áp-tô-mát 6 A ở tủ đầu vào |

## 7. Cập nhật 13/12/2026 (lần 3) — theo bo R và linh kiện chuyển ra khung

Các bảng và sơ đồ trong thư mục này đã sinh lại; chữ ở mục 1–6 còn nhắc K1 contactor và Hall trên P1 là của bản cũ. Hiện hành: 52 cáp + 3 chỗ cắm, 199 lõi, 130 mạng kiểm với schematic, 0 lỗi, 20 lưu ý (2 chân để trống có chủ ý, còn lại là đầu cực có 2 dây).

- Lưới: FL1 → cọc X4 bo R → (rơ-le K1) → cọc X5 → cuộn 300 µH → cáp luồn qua Hall U1–U3 → cọc X1 của P1 (W03, W04, W06).
- DC: X2 của P1 → cầu chì F5/F6 → (F5 luồn qua Hall U4) → K3/K4 → J2 (W07, W08). Nhánh nạp K5 + R32 và nhánh xả R31 + K6 + F4 đấu trên khung (W20, W21).
- Bo R ↔ cầu đấu XT1: một cáp 5 lõi (W42): cuộn hút, cuộn giữ, +24 V, tiếp điểm phụ.
- Contactor ECK100B có sẵn dây cuộn và dây tiếp điểm phụ dài 300 mm, không có giắc: nối dài về XT1.
- Dây áp lưới P2 X17 → S X18 đi thẳng (cầu chì FS1–3 đã nằm trên P2).
