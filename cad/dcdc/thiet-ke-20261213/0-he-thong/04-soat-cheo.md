# 04 — Soát chéo giữa bốn phần của tầng DC→DC

Phiên `dcdc-he-thong`. File này ghi nối tiếp theo từng lượt soát; lượt mới thêm ở cuối.

## Lượt 1 — 13/12/2026, khoảng 16:00

Đã đọc: `1-phan-cung/` (`TOM-TAT.md`, `01-phuong-an-cau-hinh.md`, `giao-cho-firmware.md`, `giao-cho-co-khi.md`), `4-co-khi/` (`TOM-TAT.md`, `01-phuong-an-bo-tri.md`), `5-firmware/` (mới có `src/core/dcd_types.h`; chưa có tài liệu, chưa có test). Cả ba phiên viết trước khi `00-yeu-cau-dcdc.md` xuất hiện nên đều dùng giả định riêng. Chưa phiên nào có mô phỏng đóng cắt, schematic hay mô hình 3D để soát; lượt này chỉ soát được giả định và giao diện.

### 1. Chỗ lệch nhau

| # | Hạng mục | Hệ thống (`0-`) | Phần cứng (`1-`) | Firmware (`5-`) | Cơ khí (`4-`) | Cần làm |
|---|---|---|---|---|---|---|
| L1 | Dòng kênh lớn nhất | Đề xuất ±100 A (O-02, đã sửa từ 125 A sau khi đọc phần cứng) | Tính cho 150 A, hỏi anh Hoài 100 hay 150 A | Tham số | 150 A | **Anh Hoài chọn một lần** ở O-02; ba phiên đang hỏi cùng một câu ở ba bảng |
| L2 | Cấu hình mạch lực | Không giả định | Đề xuất B: hai bộ hạ áp xếp chồng, 2 cuộn cảm (hoặc 4) | Hỗ trợ cả 2 mức và 3 mức đối xứng, tới 4 pha | Giả định 2 mức, 3 nhánh xen kẽ, 3 cuộn cảm | Chờ anh Hoài chọn ở `1-phan-cung/01`; cơ khí đổi theo `giao-cho-co-khi.md` |
| L3 | Tổn hao một kênh | Mục tiêu ≥ 98 % ở 50 kW (≤ 1 kW), chưa tính | 1,9–2,0 kW ở điểm xấu nhất của phương án B (333 V / 150 A) — tức khoảng 96 % | — | 1,0 kW | Mục tiêu O-13 và số của phương án B **không khớp** ở vùng áp thấp, dòng lớn. Ở 100 A số sẽ thấp hơn; phần cứng tính lại cho 100 A rồi mới chốt O-13. Cơ khí tính gió theo 2 kW cho tới khi có số mới |
| L4 | Contactor phía bus của từng kênh (KB + nạp mềm) | Đề xuất có (O-11 phương án B) | Không có; chỉ "cọc vào DC+, DC−" | Không có ngõ ra và tiếp điểm phụ cho contactor bus | Không có | Chờ anh Hoài chọn O-11. Nếu có: phần cứng thêm 2 contactor + điện trở; firmware thêm 2 ngõ ra, 1 tiếp điểm phụ, trạng thái nạp bus; cơ khí thêm chỗ |
| L5 | Tiền nạp phía pack | Đề xuất không dùng điện trở (O-10 phương án B: mô-đun tự khớp áp, hoặc pack tự tiền nạp) | 1 contactor tiền nạp + điện trở | Có rơ-le tiền nạp `KPRE` song song K+; trạng thái `PRECHG` ghi "qua điện trở từ pack, hoặc chủ động" | 1 tiền nạp | Chờ anh Hoài chọn O-10. Firmware đã để ngỏ cả hai cách |
| L6 | Ngưỡng quá áp bus cứng trong DC→DC | Khoảng 960 V, ≤ 100 µs (D-02) | 488 V mỗi nửa (976 V tổng) — bằng đúng ngưỡng cứng của AC→DC | Có mã lỗi `BUS_OV`, chưa có số | — | Hai tầng cắt cùng một ngưỡng thì không biết tầng nào cắt trước. Cần mô phỏng chung (F-07) rồi chốt; phần cứng và hệ thống thống nhất một số |
| L7 | Thế của cực âm pack | Đã sửa `01` mục 3.1 thành "tuỳ cấu hình" | Phương án B: pack đối xứng quanh điểm giữa riêng, không chung cực âm | — | Ghi cuộn cảm ở cả hai cực | Nếu chọn B: mạch đo áp pack, cầu chì, contactor phải ở cả hai cực (đã là giả định O-09); bộ giám sát cách điện tính theo điều này |
| L8 | Tần số điều khiển | — | 16 kHz, cập nhật 2 lần mỗi chu kỳ (32 kHz) | `DCD_FCTRL_HZ` = 32 kHz, ghi "= tần số đóng cắt mỗi pha (giả định)" | — | Phần cứng nói đóng cắt 16 kHz, firmware ghi 32 kHz là tần số đóng cắt. Hai phiên thống nhất lại |
| L9 | Tên trạng thái và bản tin CAN | Khung ở `01` mục 2.2, 2.3 | Ghi "CAN-FD như AC→DC" | Trạng thái `CHECK / PRECHG / CLOSE / CONNECTED / RUN / STOPPING / OPENING`; chưa có bảng bản tin | — | Tên trạng thái do firmware quyết, tôi sẽ sửa `01` theo firmware khi có bảng bản tin. Firmware dùng ID gốc + 0x10 + m như `01` mục 2.1 để không trùng AC→DC |
| L10 | Bộ giám sát cách điện | Ngoài phạm vi, chưa ai thiết kế (O-14) | Báo cần tính lại nếu chọn B | — | Đã dành chỗ ở ngăn ra pack Tủ 2 | Có chỗ đặt nhưng **chưa có ai thiết kế thiết bị** |

### 2. Số cũ còn sót

| # | Ở đâu | Số cũ | Phải là |
|---|---|---|---|
| S1 | `1-phan-cung/` và `4-co-khi/`: dòng 150 A | Lấy từ `hardware/HW-02-dcdc.md` (đã lỗi thời) | Chờ O-02; giả định tạm hiện là 100 A |
| S2 | `1-phan-cung/TOM-TAT.md` điểm hở 1 và `4-co-khi/TOM-TAT.md` điểm hở 1: "`00-yeu-cau-dcdc.md` chưa có" | — | File đã có từ 15:58 ngày 13/12 |
| S3 | `4-co-khi/TOM-TAT.md` điểm hở 2: "dòng định mức ECK100B không có trong hồ sơ AC→DC" | — | Có: `cad/acdc-pfc/thiet-ke-20261212/1-schematic/bom-day-du.csv` ghi 100 A ở 85 °C. Dòng **cắt** thì đúng là chưa có |
| S4 | `cad/acdc-pfc/thiet-ke-20261212/00-yeu-cau.md` dòng 9 ghi quá áp cứng "977 V"; dòng 19 và các bảng firmware ghi 976 V (2 × 488) | Lệch 1 V do làm tròn | Không ảnh hưởng thiết kế; báo phiên AC→DC thống nhất. Tôi không sửa (thư mục chỉ đọc) |
| S5 | `cad/acdc-pfc/.../5-firmware/can/bang-ban-tin.md` tiêu đề ghi "giao thức v1" trong khi `ProtoVer` đã là 2; ghi chú bản tin Cmd còn "Mat > 500 ms" khớp, nhưng `LoadSlewMax` ở MeasAux và `SlewLimit` ở Diag là hai chỗ cho cùng một số | — | DC→DC chỉ đọc `SlewLimit` của Diag (theo yêu cầu 10c). Báo phiên `acdc-firmware` |

### 3. Yêu cầu chưa ai nhận

| # | Yêu cầu | Tình trạng |
|---|---|---|
| N1 | D-02 / F-07: mô phỏng bus tăng áp khi AC→DC ngừng nhận lúc DC→DC đang xả | Cần mô hình chung AC→DC + DC→DC; chưa phiên nào có |
| N2 | H2: dừng khẩn của DC→DC là bước tải tức thì với AC→DC | Cần phiên `acdc-firmware` chạy kịch bản 50 kW và 200 kW mất tức thì |
| N3 | D-11: dòng ngắn mạch của cả cụm để chọn cầu chì | Phần cứng ghi "bước 2", chưa làm |
| N4 | O-14 / F-17: giám sát cách điện, phối hợp với BMS | Không thuộc phiên nào |
| N5 | D-10: bản tin công suất phía bus làm nguồn đối chiếu cho AC→DC | Firmware DC→DC chưa có bảng bản tin; phía AC→DC chưa có chỗ nhận |
| N6 | F-22: watchdog cứng khoá xung | Chưa thấy trong `giao-cho-firmware.md` mục 5 |
| N7 | F-05: khoá cứng chống đóng contactor khi pack ngược cực (không chỉ firmware) | Phần cứng mới có kênh đo `Vpack` có dấu; chưa có mạch khoá |
| N8 | F-23: chân báo trước ở đầu nối pack | Cơ khí đề xuất cọc bu-lông sau nắp có khoá liên động (tương đương về chức năng nếu nắp nối vào vòng dừng khẩn) — cần ghi rõ ở việc 4 của cơ khí |
| N9 | Điện cảm và điện trở cáp + pack (phần cứng hỏi phiên hệ thống ở `giao-cho-firmware.md` mục 2) | Tôi chưa có số tổng quát đáng tin; không dùng số của pack khách hàng. Đề xuất phần cứng và firmware quét dải rộng (ví dụ 1–50 µH, 20–500 mΩ) — **dải này là ước của tôi**, cần anh Hoài hoặc kỹ sư xác nhận |

### 3b. Cập nhật sau khi anh Hoài duyệt O-01…O-16 theo đề xuất (13/12/2026)

- L1: chốt **±100 A**. Phần cứng và cơ khí bỏ số 150 A; phần cứng không cần hỏi lại câu 2 ở bảng của mình.
- L4: chốt **có** contactor + nạp mềm phía bus cho từng kênh → phần cứng, firmware, cơ khí bổ sung.
- L5: chốt tiền nạp phía pack **không điện trở** (mô-đun tự khớp áp, hoặc pack tự nạp; tụ ra ≤ 1000 µF) → phần cứng và cơ khí bỏ contactor tiền nạp + điện trở phía pack; firmware bỏ nhánh `KPRE` hoặc để tắt.
- L3: O-13 chốt mục tiêu ≥ 98 % ở 50 kW; phần cứng tính lại ở 100 A và báo nếu không đạt.
- L2 (cấu hình mạch) vẫn chờ anh Hoài chọn ở bảng của phần cứng.

### 4. Việc cho lượt soát sau

Khi có: bảng bản tin CAN của firmware DC→DC, `02-thong-so-va-tinh-toan.md` của phần cứng, mô hình 3D của cơ khí → soát theo danh sách mục 3 của `03-ke-hoach-kiem-chung.md`.

## Lượt 1b — 13/12/2026, sau ba câu trả lời của anh Hoài

- Dốc 10 MW/s tính **mỗi kênh** (D-07). Firmware DC→DC: giới hạn dốc đặt theo kênh, không cần chia giữa các kênh khi đủ 4 mô-đun AC→DC.
- Datasheet ECK100B đã đọc (`05-contactor-eck100b.md`). Việc mới cho phần cứng: phối hợp cầu chì để contactor không phải cắt sự cố; vùng 150–300 A; mạch kẹp cuộn hút không dùng diode trực tiếp. Việc mới cho firmware: không chỉ dựa tiếp điểm phụ để phát hiện dính; đếm số lần mở có tải.
- Giám sát cách điện: `06-giam-sat-cach-dien.md`. Câu hỏi mới cho phần cứng (I2): với mạch xếp chồng, khi khoá xung thì pack nối với bus bằng đường nào để bộ giám sát ở bus nhìn thấy lỗi phía pack? Và cho số tụ Y của DC→DC (I1).

## Trả lời phiên cơ khí — 13/12/2026 (qua tin nhắn, anh Hoài bảo gửi)

1. Contactor phía bus: giữ **một cực** (cực dương) + nạp mềm, cầu chì hai cực — đúng O-11 đã chốt. Hệ quả: không tách điện từng kênh, không tự động khoanh vùng lỗi cách điện tới kênh DC→DC (`06` điểm hở I7, chờ anh Hoài).
2. Cầu chì nhánh ở thanh cái bus chung: **không yêu cầu**, với điều kiện cáp ≤ 1 m, mỗi cực một cáp riêng cách điện kép / đi ống, không tì cạnh kim loại. Đây là đề xuất của phiên hệ thống, chưa có kỹ sư duyệt. **Việc mới cho phần cứng (N10):** kiểm tổng I²t cho đi qua của các cầu chì mô-đun khác so với sức chịu ngắn mạch của cáp 16 mm² (tôi ước 3–5 triệu A²s, tính tay, hệ số theo trí nhớ).
3. Chưa soát: `4-co-khi/HO-SO-DUYET-CO-KHI.md` (phần trả lời 10 câu; cơ khí báo F-23 mới đáp ứng một phần, đèn báo còn điện áp F-24 chưa có vị trí) — để lượt soát sau.
4. Anh Hoài chốt 13/12/2026: contactor phía bus **giữ một cực**. Điểm 1 ở trên không còn chờ.

## Lượt 2 (một phần) — 13/12/2026 chiều

- **Dòng kênh:** `1-phan-cung/TOM-TAT.md` và `4-co-khi/TOM-TAT.md` ghi anh Hoài quyết **±150 A** và **mạch phương án B**. Tôi đã sửa O-02 và các tài liệu `0-he-thong` theo. Chỗ lệch mới: (a) một ECK100B mỗi cực không đủ cho 150 A — chưa ai quyết cách xử lý; (b) hiệu suất phần cứng ước 96,7 % ở 333 V / 150 A, không đạt O-13 (98 %) dưới khoảng 500 V — cần anh Hoài chấp nhận hoặc đổi mục tiêu; (c) cơ khí báo đế tản nhiệt 78 °C ở 150 A (ngưỡng 80 °C), hỏng một quạt là vượt.
- **Cáp bus tới kênh:** cơ khí báo yêu cầu của tôi ("không bó chung") trái với phần cứng ("đi sát nhau, 1–5 µH"). Phân xử: mỗi cực một cáp hai lớp cách điện, đi song song cách 30–40 mm bằng kẹp cáp, dài ≤ 1 m; điện cảm vòng tôi tính tay 1,1–1,2 µH (công thức đường dây đôi, hệ số theo trí nhớ). Đã nhắn cơ khí và nhờ phần cứng tính lại cho 0,5–1 µH.
- Phần cứng đã có thêm `02-thong-so-va-tinh-toan.md`, `03-ho-so-chon-ma.md`, mô phỏng, schematic; cơ khí có `HO-SO-DUYET-CO-KHI.md`. **Chưa soát theo danh sách mục 3 của `03`** — việc của lượt sau.

## Lượt 2 — 13/12/2026, khoảng 16:45–17:00

Cách làm: ba lượt soát độc lập (mỗi lượt một tác nhân chỉ đọc, làm theo danh sách mục 3 của `03-ke-hoach-kiem-chung.md`), sau đó tôi mở file gốc kiểm lại các phát hiện nặng. Ba thư mục **vẫn đang được ghi trong lúc soát** nên có số đã đổi (ví dụ `5-firmware/test/ket-qua/run_with_acdc_STK.txt`: lúc soát ghi không đạt, lúc tôi kiểm lại ghi đạt). Không lượt nào chạy lại mô phỏng hay test; đây là soát trên giấy. Cột "Kiểm lại": **Có** = tôi đã tự mở file gốc và thấy đúng; trống = mới theo báo cáo của tác nhân.

### 2.1 Phần cứng (`1-phan-cung/`)

| Mã | Phát hiện | Chứng cứ | Kiểm lại | Mức |
|---|---|---|---|---|
| P-1 | **Thiếu cầu chì bus cực âm.** O-11 chốt cầu chì hai cực; netlist nối cực âm bus thẳng ra cọc J1, chỉ có F1 ở cực dương. Cơ khí thì vẽ hai cầu chì → hai phiên lệch nhau | `schematic/theo-bo/KHUNG-netlist.txt` net DCN2; `02` bảng cầu chì | Có | Nặng |
| P-2 | **Xả tụ khi mất 24 V: khoảng 81 s**, D-13 đòi ≤ 5 s. Rơ-le xả là loại thường mở. Phần cứng tự ghi không đạt, chờ quyết kiểu rơ-le | `02` mục xả thụ động | Có | Nặng |
| P-3 | **Chưa có khoá cứng chống ngược cực và watchdog cứng** trong schematic, trong khi `02` và `giao-cho-firmware.md` viết như đã có | chú thích trong `schematic/dcdc-4-…kicad_sch` | Có | Nặng |
| P-4 | **Pack 800 V với bus 840 V không giữ được dòng:** 34 A thay vì 62,5 A (độ rộng xung chạm trần). Đủ công suất chỉ khi bus ≥ khoảng 850 V | `mo-phong/ket-qua.md` dòng 29, 37 | Có | Nặng — đụng O-03 và dải bus C-02 |
| P-5 | Ngưỡng quá áp bus cứng trên bo C dùng lại đang là 488 V/nửa (976 V), chưa phải khoảng 960 V của D-02; không có số trễ | theo tác nhân | | Vừa |
| P-6 | Đo áp có dấu chỉ ở phía pack của contactor; phía bộ biến đổi chỉ đo dương (D-05 đòi cả hai phía) | theo tác nhân | | Vừa |
| P-7 | Hiệu suất 96,7 % ở 333 V / 150 A; O-13 (98 %) không đạt dưới khoảng 500 V. Tổn hao 1,7 kW | `TOM-TAT.md` của phần cứng | Có | Cần anh Hoài quyết |
| P-8 | Contactor pack đã đổi sang TE ECK250B (BOM ghi anh Hoài duyệt 13/12) — giải quyết điểm "ECK100B không đủ 150 A"; mã đặt hàng chưa đối chiếu datasheet, chưa có datasheet trong thư mục | `schematic/theo-bo/KHUNG-linh-kien.csv` K3, K4 | Có | Ghi nhận |
| P-9 | ADC 12 bit không đủ cho ±0,2 % (O-05); bảng sai số chưa đầy đủ | theo tác nhân | | Vừa |
| P-10 | Mô phỏng vòng kín chạy với tụ ra 100 µF, thiết kế là 200 µF; một số "tính tay" trong `02` lệch với file kết quả (742 Hz so với 1049 Hz; 103 J so với 87 J) | theo tác nhân | | Vừa |
| P-11 | Số cũ: nhiều chỗ còn ghi O-01/O-03/O-05/O-10/O-11 "chưa chốt", "phiên hệ thống còn ghi 100 A", `TOM-TAT.md` ghi schematic/BOM còn trống | `02` bảng nạp mềm ("chưa chốt") | Có (một chỗ) | Nhẹ |
| P-12 | **`tools/pcblib.py` dòng 10 ghi cứng đường dẫn máy có tên người dùng và tên thư mục khảo sát** — phải bỏ trước khi đẩy lên repo công khai | file đó | Có | Bảo mật |
| P-13 | DRC mới có một bo (còn 16 lỗi khoảng cách lúc soát); luật layout 7,9 mm trong khi `02` ghi 12,6 / 25 mm | theo tác nhân | | Vừa |

### 2.2 Firmware (`5-firmware/`)

| Mã | Phát hiện | Chứng cứ | Kiểm lại | Mức |
|---|---|---|---|---|
| W-1 | **Dòng định mức còn 100 A** (gắn nhãn "đã chốt"); quá dòng pack 125 A, quá dòng tức thời 150 A; tín hiệu dòng cuộn cảm trên CAN 8 bit bão hoà ở 127 A. **Mọi test chạy ±100 A, chưa có test nào ở 150 A** | `src/core/dcd_params.c` dòng 11, 49–51; `can/bang-ban-tin.md` dòng 96 | Có | Nặng |
| W-2 | Cho đóng KP+ khi chênh áp tới 2 × dung sai (theo tác nhân là 10 V); D-06 đòi ≤ 5 V | `dcd_seq.c` dòng 170 | Có (hệ số 2; chưa mở giá trị dung sai) | Vừa |
| W-3 | Bật xả tụ vào cùng nhịp nhả KB, không chờ KB mở (F-12: KB dính thì điện trở xả cháy) | `dcd_seq.c` dòng 258 | Có | Vừa |
| W-4 | Các đường khoá xung tức thì không qua dốc, ngoài dừng khẩn và bảo vệ cứng: mọi lỗi phần mềm (quá nhiệt, quạt, cảm biến…), hết 1 s lúc dừng thường, mất lệnh quá 100 ms | `dcd_seq.c` dòng 218 (hết giờ dừng) | Có (một đường) | Nặng — đụng D-07 và điểm hở H2 |
| W-5 | Dốc đặt lên lệnh dòng, không lên công suất đo; nhánh cấu hình song song (PAR) vượt 10 và 1 MW/s, trượt 5/11 test. Anh Hoài đã chọn cấu hình xếp chồng nên nhánh PAR nên bỏ hoặc ghi rõ không dùng | `test/ket-qua/run_closed_loop_PAR.txt` dòng 32: "6 / 11 dat" | Có | Vừa |
| W-6 | Quy tắc giảm dốc theo số mô-đun sẵn sàng (đề xuất của tôi ở D-07, chưa ai duyệt) đang bật mặc định | theo tác nhân | | Cần anh Hoài quyết |
| W-7 | Dòng đo vượt giới hạn của pack (bản tin Lim) không gây cắt; chỉ có ngưỡng cố định (F-15) | `dcd_prot.c` không dùng `lim_ichg` / `lim_idis` | Có | Vừa |
| W-8 | Chưa có: mã lỗi "dòng không tắt sau khoá xung" (F-03), ngõ vào khoá liên động đầu nối (F-23), cảnh báo lệch khi ghép song song (F-25); lỗi dính tiếp điểm xoá được bằng lệnh xoá lỗi (F-10 đòi cấm chạy lại) | theo tác nhân | | Vừa |
| W-9 | Lệch với bản giao của phần cứng: ngưỡng lệch nửa bus 60 V (phần cứng 30 V); quá áp nửa bus mềm 485 V cao hơn mạch cứng 480 V; chưa lọc áp nửa bus 1 ms | theo tác nhân | | Vừa |
| W-10 | Kết quả test hiện có (toàn bộ là mô phỏng trên máy tính, chưa chạy chip): xếp chồng 19/19, 11/11, 5/5, CAN 5/5; song song 19/19, 6/11, 5/5. Không trùng ID với AC→DC (tôi không tự đối chiếu lại). Một mục ghi "nan" vẫn tính đạt; một mục áp ra đỉnh 790 V khi pack tự ngắt vẫn tính đạt | `test/ket-qua/*.txt` | Có (dòng tổng kết PAR) | Ghi nhận |
| W-11 | Không có file tóm tắt; `build/` có file nhị phân và `.pdb` (có thể chứa đường dẫn máy) — không nên đẩy lên repo | `ls build` | Có | Bảo mật |

Khớp yêu cầu (theo tác nhân): quy ước dấu; thời gian chờ 200 / 300 ms / 1 s; có KB + KBP, không có rơ-le tiền nạp phía pack; dừng khẩn mở mọi contactor ngay; chặn ngược cực bằng phần mềm; giới hạn pack lấy từ bản tin, không ghi cứng.

### 2.3 Cơ khí (`4-co-khi/`)

| Mã | Phát hiện | Chứng cứ | Kiểm lại | Mức |
|---|---|---|---|---|
| M-1 | **Nhiệt chưa chứng minh là đạt:** đế 78 °C ở 333 V / 150 A (ngưỡng 80 °C); hỏng một quạt 82 °C; tổn hao bán dẫn +30 % thì 88 / 93 °C. Biên 2 °C nhỏ hơn sai số mô hình tự khai | `lam-mat/ket-qua-nhiet.txt` dòng 31, 37 | Có | Nặng |
| M-2 | Khe hở và đường rò chưa tra tiêu chuẩn, chưa đo trong mô hình; cơ sở điện áp phải là 976–1000 V so với vỏ (mạng nổi). Một số linh kiện cao áp cách vách vỏ khoảng 10–14 mm | theo tác nhân | | Nặng |
| M-3 | Vòng dừng khẩn: bảng cáp chỉ có rơ-le an toàn → mô-đun; **không có cáp từ công tắc cửa, nắp cọc pack, nút dừng khẩn tới rơ-le** | `dau-noi/bang-cap.md` (chỉ C51x, C52x) | Có | Nặng |
| M-4 | Bộ giám sát cách điện còn ghi "mua loại có chứng nhận"; cáp chờ C700 thiếu hai dây vỏ riêng và cầu chì sát thanh cái | `dau-noi/04-day-va-dau-noi.md` dòng 52 | Có | Vừa — do tôi đổi yêu cầu sau |
| M-5 | Cáp nhánh qua contactor bus 16 mm², tôi từng ghi ≥ 25 mm². **Tôi rút yêu cầu 25 mm²:** số đó suy từ khuyến nghị cho 100 A, nhánh này chỉ khoảng 61 A; 16 mm² chấp nhận được nếu cơ khí tra bảng tải dòng ở nhiệt độ trong tủ | `dau-noi/bang-cap.md` W101–W105 | Có | Đã phân xử |
| M-6 | Tiết diện, lực siết, bán kính uốn ghi "theo trí nhớ", chưa tra tiêu chuẩn; cáp pack 50 mm² cho 150 A hồ sơ tự nhận là sát | theo tác nhân | | Vừa |
| M-7 | Đèn báo có điện ở cọc pack chưa có vị trí; nhãn chờ xả chưa ghi số giây (F-24) | theo tác nhân | | Vừa |
| M-8 | Số cũ: `01-phuong-an-bo-tri.md` còn ±100 A, 7U, 1,0 kW, 3 nhánh xen kẽ, tiền nạp phía pack trong thân bài; hình phương án cũ | theo tác nhân | | Nhẹ |
| M-9 | "0 chồng lấn" có file kết quả, nhưng chỉ là hộp bao; dây và thanh đồng chưa vẽ, phần lớn khối là chỗ giữ | theo tác nhân | | Ghi nhận |

### 2.4 Việc cần anh Hoài quyết (gom) — **ĐÃ DUYỆT THEO ĐỀ XUẤT 13/12/2026** (anh Hoài: "Theo đề xuất")

| Mã | Việc | Phương án | Đề xuất |
|---|---|---|---|
| Q2-1 | Pack sát 800 V không đủ công suất khi bus thấp (P-4) | A: nâng mức thấp nhất của bus lúc chạy lên khoảng 860 V (phải hỏi lại AC→DC) · B: hạ áp pack đủ công suất xuống khoảng 770 V, trên đó giảm công suất · C: sửa mạch để nới trần độ rộng xung | **B** — không đụng AC→DC đã chốt; ghi vào O-03. Số 770 V là ước, phần cứng phải tính |
| Q2-2 | Hiệu suất 96,7 % ở áp thấp / 150 A (P-7) | A: chấp nhận, đổi O-13 thành "≥ 98 % từ 500 V, ≥ 96,5 % toàn dải" · B: đổi sang SiC (chưa có giá, tồn) | **A** cho mẫu đầu |
| Q2-3 | Xả tụ khi mất 24 V (P-2) | A: rơ-le xả loại thường đóng · B: thêm điện trở xả cố định nhỏ hơn (tốn điện liên tục) · C: chấp nhận 81 s, dán nhãn chờ | **A** — cùng điểm hở với AC→DC, nên quyết một lần cho cả hai |
| Q2-4 | Nhiệt sát ngưỡng (M-1) | A: firmware giảm dòng khi đế > 75 °C hoặc mất quạt (cơ khí đề xuất) · B: tản nhiệt lớn hơn, mô-đun cao hơn (Tủ 2 đã đầy) · C: hạ dòng liên tục xuống dưới 150 A | **A**, và ghi rõ 150 A liên tục chỉ bảo đảm sau khi đo trên mẫu |
| Q2-5 | Giảm dốc theo số mô-đun AC→DC sẵn sàng (W-6) | A: giữ (dốc mỗi kênh = 10 MW/s × số sẵn sàng / 4) · B: bỏ, luôn 10 MW/s mỗi kênh | **A** — an toàn hơn cho bus khi thiếu mô-đun |

Các mục còn lại (P-1, P-3, P-5, P-6, W-1…W-4, W-7…W-9, M-2…M-4) là lỗi so với yêu cầu đã chốt: phiên chủ quản sửa, không cần anh quyết.

### 2.5 Phản hồi của cơ khí (13/12/2026, sau lượt 2)

Theo tin nhắn của phiên `dcdc-co-khi` (tôi mới kiểm số dòng cáp mới trong `bang-cap.md` và file kiểm chồng lấn, chưa soát lại nội dung): M-2 đã dịch linh kiện mang điện ra cách vách ≥ 30 mm, **vẫn chưa tra tiêu chuẩn**; M-3 đã thêm cáp vòng dừng khẩn (C530–C536, W219); M-4 đã đổi sang board RB (C700–C704), chờ kích thước board; M-7 có vị trí và cáp đèn, chưa vẽ lỗ, chưa có số giây chờ xả; M-8 đã đánh dấu tài liệu lịch sử. **Còn nguyên:** M-1 (nhiệt), M-6 (số theo trí nhớ), M-9, và bảng cáp chưa đối chiếu netlist khung của phần cứng.

### 2.6 Phản hồi của phần cứng (13/12/2026, sau lượt 2)

Theo tin nhắn của phiên `dcdc-phan-cung` và `1-phan-cung/04-schematic-layout-bom.md` mục 9–10. Tôi chỉ kiểm lại hai mục (ghi ở cuối); phần còn lại là lời của phiên đó.

- **Đã sửa:** P-1 (thêm cầu chì bus cực âm), P-2 (rơ-le xả thường đóng, chưa chọn mã), P-10 (mô phỏng lại với 200 µF), P-11, P-12. Họ báo ERC 0, DRC 0 trên 4 bo.
- **Chưa sửa:** P-3 (khoá cứng ngược cực + watchdog cứng — cần bo phụ hoặc sửa bo C), P-5 (ngưỡng 488 V/nửa, chưa có số trễ), P-6 (phía bộ biến đổi chỉ đo dương), P-9 (ADC 12 bit).
- **Điểm hở mới do rơ-le xả thường đóng:** contactor bus dính mà bus còn điện thì điện trở xả 2 kΩ chịu 387 W liên tục, cầu chì 2 A không cắt. Cần bảo vệ nhiệt cho điện trở xả hoặc điện trở chịu được liên tục — việc của phần cứng; firmware phải báo lỗi và yêu cầu trạm hạ bus (F-12).
- **Cáp bus:** 0,3–1,2 µH không mất ổn định (1 kênh, van lý tưởng), nhưng dòng gợn 32 kHz sang tụ AC→DC tăng nhanh khi cáp ngắn: 5,6 A rms ở 1,2 µH; 6,9 A ở 1,0; 10,8 A ở 0,7; 17,5 A ở 0,5. → **Giữ điện cảm vòng ≥ 1 µH**: cáp khoảng 0,9–1 m, cách nhau 30–40 mm như đã phân xử; không làm ngắn hơn. Bốn kênh cùng lúc chưa mô phỏng; mức gợn cho phép của tụ AC→DC chưa ai cho số.
- **Bỏ cầu chì nhánh ở thanh cái: CHƯA kiểm được.** Cáp 16 mm² chịu 3,4–5,2 triệu A²s; phần xả tụ bus cho tối đa 1,1–2,2 triệu; phần dòng từ lưới và từ pack của ba kênh kia không tính được vì thiếu số I²t của cầu chì. Điều kiện tôi đặt ra ở lượt 1b vì vậy chưa được thoả → Q3-1.
- **Giám sát cách điện phía pack lúc khoá xung (điểm hở I2):** pack chỉ nối với bus qua điện trở đo, nhìn từ bus điểm chạm vỏ phía pack nằm sau khoảng 1,06 MΩ → board IMD ở bus **không thấy** lỗi phía pack khi khoá xung mà contactor pack còn đóng. Lúc đang đóng cắt thì thấy; contactor pack mở thì pack tách hẳn. → Q3-2. Schematic không có tụ Y; điện dung ký sinh chưa có số (I1 vẫn hở).
- **Q2-1:** áp pack cao nhất còn đủ dòng ≈ 0,97 × áp bus tại kênh − 3 V (0,97 là giả định). 770 V đúng khi bus tại kênh ≥ khoảng 815 V; bus 800 V chỉ còn 773 V. Dùng 770 V làm ngưỡng đủ công suất; firmware giới hạn theo công thức.

Tôi kiểm lại: netlist khung đã có cầu chì ở cực âm bus hay chưa và `tools/pcblib.py` còn đường dẫn máy hay không — kết quả ở dòng dưới.

Kết quả kiểm lại (tôi tự mở file): netlist khung nay có F2 giữa cọc bus âm và mạch (`BUSN: F2.1 J1.2`) — **P-1 đã sửa**; `tools/pcblib.py` không còn chuỗi đường dẫn người dùng — **P-12 đã sửa**.

### 2.7 Việc cần anh Hoài quyết (Q3)

| Mã | Việc | Phương án A | Phương án B | Phương án C | **Đề xuất** |
|---|---|---|---|---|---|
| Q3-1 | Cáp từ thanh cái bus tới mỗi mô-đun (không kiểm được là cầu chì các mô-đun khác bảo vệ nổi) | Thêm cầu chì nhánh hai cực ở thanh cái cho cả 8 mô-đun (16 cầu chì; cơ khí từng báo Tủ 2 đã đầy) | Không thêm; tăng cáp lên 35 mm² và giữ điều kiện đi cáp (hai lớp cách điện, tách cực, ≤ 1 m) — coi là "đi dây chống ngắn mạch" | Giữ 16 mm², chấp nhận rủi ro cho mẫu đầu, để lỗ chờ | **B** — không thêm linh kiện, sức chịu cáp tăng khoảng 4,8 lần (tỉ lệ bình phương tiết diện, tính tay). Cần kỹ sư xác nhận cách "đi dây chống ngắn mạch" theo tiêu chuẩn tủ điện |
| Q3-2 | Lỗi cách điện phía pack không thấy được khi khoá xung mà contactor pack còn đóng | Thêm điện trở xác định (ví dụ 200 kΩ) từ mỗi cực pack về điểm giữa: board IMD thấy lỗi nhưng chỉ ở mức cảnh báo, và tốn khoảng 1,6 W | Không thêm linh kiện; quy tắc vận hành: khoá xung quá 5 s thì mở contactor pack (pack tự tách, BMS của pack tự giám sát) | Chấp nhận, không làm gì | **B** — đơn giản, không đổi mạch; hệ quả: sau mỗi lần tạm dừng quá 5 s phải khớp áp và đóng lại contactor (thêm chu kỳ đóng cắt cho contactor) |

### 2.8 Số nhiệt đổi sau khi Q2-4 được duyệt (13/12/2026)

Cơ khí tính lại với vị trí mô-đun bán dẫn thật (hai mô-đun sát nhau giữa đế): đế dưới mô-đun khoảng **84 °C** trung bình, 94 °C điểm nóng nhất ở 333 V / 150 A với đủ 3 quạt — **không đạt ngưỡng 80 °C**; trước đó là 78 °C. Nguồn: `4-co-khi/lam-mat/ket-qua-nhiet.txt` mục 2b (tôi đã mở file, khớp). Công thức lan toả nhiệt cơ khí ghi theo trí nhớ, chưa đối chiếu, chưa có mô phỏng phần tử hữu hạn. 500 V / 100 A (71 °C) và 800 V / 62,5 A (61 °C) vẫn đạt.

Hệ quả: Q2-4 được duyệt khi giảm dòng chỉ là dự phòng (hỏng quạt). Nay giảm dòng tác động thường xuyên: dòng liên tục ở 333 V ước còn 115–120 A khi phòng 45 °C, đủ 150 A khi phòng khoảng 35 °C trở xuống (số của cơ khí). **O-02 "±150 A liên tục" vì vậy chưa có cơ sở ở áp thấp.** → Q3-3.

| Mã | Việc | Phương án A | Phương án B | Phương án C | **Đề xuất** |
|---|---|---|---|---|---|
| Q3-3 | 150 A liên tục ở pack áp thấp không đạt nhiệt | Giữ thiết kế; ghi định mức thật: 150 A ngắn hạn, liên tục giảm theo nhiệt độ (ước 115–120 A ở 333 V, phòng 45 °C); firmware giảm dòng như Q2-4 | Phần cứng dời hai mô-đun bán dẫn ra xa nhau trên đế để trải nhiệt (phải làm lại layout bo lực và thanh cái; chưa biết được bao nhiêu độ) | Tản nhiệt lớn hơn hoặc thêm quạt (mô-đun cao hơn; Tủ 2 đã đầy) | **A cho mẫu đầu, kèm yêu cầu phần cứng và cơ khí đánh giá B** trước khi làm bo lực — B là cách rẻ nhất nếu làm trước khi chế tạo. Mọi số nhiệt phải đo lại trên mẫu |

### 2.9 Phản hồi của firmware (13/12/2026, sau lượt 2)

Theo tin nhắn của phiên `dcdc-firmware` và `5-firmware/TOM-TAT-FIRMWARE.md`. Tôi tự kiểm: các file kết quả ghi 22/22, 11/11, 5/5, 5/5, 3/3 (tổng 46) và hai kịch bản ghép AC→DC kết luận đạt; `dcd_params.c` nay 150 A, quá dòng pack 175 A, dung sai đóng KP 4 V. Tôi **không** chạy lại test, không đọc lại mã từng mục. Tất cả là mô phỏng trên máy tính.

- **Họ báo đã sửa:** W-1 (150 A, test ở ±150 A), W-2 (≤ 4 V), W-3 (chỉ xả khi KB đã mở; áp không giảm thì ngắt xả và báo dính), W-4 (hạ dốc rồi mới khoá cho lỗi không khẩn cấp; có danh sách), W-5, W-7, W-8 (mã lỗi mới, khoá cấm chạy lại), Q2-1, Q2-4, Q2-5.
- **Ba chỗ làm khác đề nghị — phân xử của hệ thống:**
  1. Chỉ lọc 1 ms phần chung của áp bus, phần lệch hai nửa lấy tức thời: **tạm chấp nhận**; đây là chuyện ổn định vòng điều khiển, phần cứng phải chạy lại mô phỏng của họ với cách này rồi mới coi là xong.
  2. Ngưỡng lệch nửa bus 30 V chỉ khi có dòng, 60 V khi không dòng: **tạm chấp nhận**, vì gốc vấn đề là điểm (b) dưới đây thuộc phần cứng.
  3. Hỏng đo dòng / áp thì khoá xung ngay, chỉ hỏng cảm biến nhiệt mới hạ dốc: **đồng ý** — điều khiển trên số đo sai nguy hiểm hơn một bước tải; ghi vào danh sách ngoại lệ của D-07.
- **Phát hiện mới từ mô phỏng của firmware (chuyển cho phần cứng):**

| Mã | Phát hiện | Nhận xét của hệ thống |
|---|---|---|
| X-1 | Hai phiên dùng hai ngưỡng cứng khác nhau cho quá áp nửa bus: phần cứng giữ **488 V** của bo điều khiển dùng lại, firmware giả định **480 V** (đặt ngưỡng mềm 478 V). Mức "không cắt tới 950 V" (475 V/nửa) chỉ cách 480 V có 5 V | **Chốt một số: 488 V/nửa** (không sửa bo dùng lại; bằng ngưỡng của AC→DC). Firmware nâng ngưỡng mềm nửa bus lên khoảng 484 V; chức năng "chặn trước khi AC→DC cắt" của D-02 do ngưỡng cả bus 957 V / 1 ms của firmware đảm nhiệm. **D-02 sửa theo.** 1 ms có đủ nhanh không phải chứng minh bằng mô phỏng chung (F-07) — vẫn hở |
| X-2 | Tụ vào lệch dung sai ±5 % → hai nửa bus lệch 47 V sau nạp mềm, điện trở cân bằng kéo về mất khoảng 30 s; ở bus 920 V một nửa vượt 480 V | Phần cứng xử lý: điện trở cân bằng nhỏ hơn, chọn tụ ghép cặp, hoặc cho bộ biến đổi tự cân bằng điểm giữa trước khi sẵn sàng. Với 488 V còn dư khoảng 5 V — vẫn quá sát |
| X-3 | Pack tự ngắt lúc đang sạc 62 A / 760 V: áp ra vọt tới 861 V | Thêm vào FMEA là F-27. Cần mạch cứng chặn quá áp đầu ra (lượt 2 đã ghi là chưa có) và kiểm định mức của tụ ra, đầu nối. Chưa ai nhận |
| X-4 | Đỉnh dòng cuộn cảm 169 A ở 150 A, mạch cứng 200 A | Dư 31 A; ghi nhận |
| X-5 | Rơ-le xả thường đóng + contactor bus dính + mất 24 V: điện trở xả gánh bus liên tục | Trùng điểm phần cứng đã nêu (mục 2.6); phần cứng thêm bảo vệ nhiệt |
| X-6 | Bảng chân vi điều khiển chưa có: khoá liên động đầu nối, watchdog ngoài, đường xả tụ ra; cảm biến nhiệt thứ ba | Phần cứng bổ sung vào `giao-cho-firmware.md` |

### 2.10 Phản hồi lần 2 của phần cứng (13/12/2026) và quyết định của hệ thống

Theo tin nhắn của phiên `dcdc-phan-cung` và `1-phan-cung/04-schematic-layout-bom.md` mục 11; tôi chưa kiểm lại số nào trong mục này.

| Mã | Phần cứng trả lời | Hệ thống |
|---|---|---|
| X-1 | Trễ mạch cứng quá áp nửa bus ước khoảng 10 µs (một thành phần lấy theo trí nhớ, chưa đọc datasheet, chưa mô phỏng) | Đạt mức ≤ 100 µs của D-02 nếu số ước đúng; phải đo trên bo |
| X-2 | Xấu hơn: tụ có cấp ±10 %; lệch ngược chiều thì ở bus 920 V một nửa lên 506 V, vượt 488 V ngay lúc nạp mềm. Đề xuất: mua cấp ±5 %, ghép cặp lúc lắp (lệch ≤ 1 %), firmware không báo sẵn sàng khi hai nửa lệch quá khoảng 15 V | **Nhận làm yêu cầu D-17** (cả ba biện pháp). Ghép cặp là việc của khâu lắp ráp → phải có trong hướng dẫn lắp và phép kiểm xuất xưởng |
| X-3 | Áp cọc pack tự bị chặn ở áp bus (tối đa 976 V); linh kiện trong mô-đun đều đủ. Muốn hạn chế vọt thì phải khoá trong khoảng 80 µs: dùng bộ so sánh bên trong vi điều khiển, ngưỡng đặt theo pack (ghi theo trí nhớ, firmware đối chiếu; không độc lập với vi điều khiển) | **Yêu cầu D-18:** đầu nối pack, cáp pack và mọi thứ phía pack của trạm phải theo định mức 1000 V, không theo áp pack. Áp vọt lên phía pack khi pack tự ngắt là chuyện của chính pack (contactor của nó đã mở) nhưng **phải hỏi lại khi có hồ sơ pack**: đầu nối phía pack chịu được bao nhiêu. F-27 giữ mở |
| X-5 | Đổi điện trở xả 2 kΩ → 5,6 kΩ / 300 W: chịu được liên tục khi contactor bus dính; thời gian xả từ 0,84 s lên khoảng 4 s (tính tay) | Đạt D-13 (≤ 5 s) nhưng dư ít: 4,1 s khi tụ +10 %. Nhãn chờ xả và thời gian chờ của firmware phải đổi |
| X-6 | Khoá liên động đầu nối: mắc nối tiếp vào nguồn cuộn hút, chưa vẽ. **Watchdog ngoài: không có.** Đường xả tụ ra: không cần | Watchdog cứng và khoá cứng ngược cực (P-3) vẫn thiếu → Q3-4 |
| Lọc phần chung | 48 điểm mô phỏng đều ổn định; không tái hiện được dao động điểm giữa mà firmware thấy (hai mô hình khác nhau) | Giữ cách của firmware. Hai mô hình chưa khớp nhau ở điểm này — ghi là chưa kiểm chéo được |
| Dời hai mô-đun bán dẫn | Không đề xuất: cách 190 mm chỉ lợi khoảng 2 °C, bo lực dài thêm 100 mm. Ở đế 84 °C mối nối ước 133 °C (giới hạn 150 °C), dự phòng mỏng | **Rút phần "đánh giá phương án B" khỏi đề xuất Q3-3**; đề xuất còn lại là A |

Bảng Q3 cập nhật:

| Mã | Việc | Phương án | **Đề xuất** |
|---|---|---|---|
| Q3-3 (sửa) | 150 A liên tục ở pack áp thấp không đạt nhiệt | A: giữ thiết kế, định mức thật là 150 A ngắn hạn, liên tục giảm theo nhiệt (ước 115–120 A ở 333 V, phòng 45 °C) · C: tản nhiệt lớn hơn hoặc thêm quạt (Tủ 2 đã đầy) · D: hạ định mức liên tục xuống 120 A | **A.** Phương án dời mô-đun đã bị loại (lợi 2 °C) |
| Q3-4 (mới) | Chưa có watchdog cứng và khoá cứng chống ngược cực (bo điều khiển dùng lại không còn chỗ) | A: thêm một bo phụ nhỏ cho hai chức năng này (và nhận luôn tiếp điểm báo trước của khoá liên động đầu nối — mục 2.12) · B: sửa bo điều khiển (mất tính dùng chung với AC→DC) · C: mẫu đầu chỉ dùng watchdog trong chip và khoá ngược cực bằng phần mềm | **A** — hai chức năng này là lớp bảo vệ độc lập với phần mềm; C để lại đúng loại lỗi mà chúng phải chặn |

### 2.11 Firmware làm theo phân xử mục 2.9 (13/12/2026)

Theo tin nhắn của phiên `dcdc-firmware` (tôi chỉ kiểm giá trị ngưỡng trong `dcd_params.c`): ngưỡng mềm nửa bus 484 V; thêm phát hiện pack tự ngắt (F-27) — mô phỏng của họ: áp ra vọt 831 V thay vì 861 V ở 62 A / 760 V, 509 V thay vì 563 V ở 150 A / 320 V. Phần vọt còn lại là năng lượng cuộn cảm; **F-27 vẫn mở** (chưa có lớp chặn cứng, chưa thử hai kênh ghép song song). Họ báo 46/46 test và hai kịch bản ghép AC→DC vẫn đạt; tôi không chạy lại.

### 2.12 Firmware làm bốn thay đổi của mục 2.10 (13/12/2026)

Theo tin nhắn của phiên `dcdc-firmware`; tôi chưa kiểm lại. Họ báo 46/46 test và hai kịch bản ghép AC→DC vẫn đạt, toàn mô phỏng.

- **Xả tụ:** chờ 5,5 s rồi mới báo lỗi. Mô hình của firmware chỉ có tụ vào nên **thời gian xả thật 3,8–4,1 s chưa ai kiểm bằng mô phỏng** (mới là tính tay của phần cứng).
- **D-17:** hai nửa bus lệch > 15 V thì không nối pack (cảnh báo, không lỗi). Mô phỏng của họ: tụ ±5 % không ghép cặp lệch 40 V, phải chờ 33 s; ghép cặp ±1 % lệch 11 V, nối ngay → việc ghép cặp lúc lắp là bắt buộc để trạm khởi động nhanh.
- **F-27 — bộ so sánh trong chip:** đã đối chiếu tài liệu chip, làm được nhưng phải đi đường tín hiệu khác với ghi nhớ của phần cứng. **Không giảm được cú vọt như kỳ vọng:** 150 A / 320 V vẫn vọt tới 496 V, 62 A / 760 V vẫn 831 V; năng lượng cuộn cảm quyết định. Giá trị của nó là một lớp chặn không phụ thuộc ngắt phần mềm. Chưa kiểm: dùng chung một chân cho đo và so sánh. → F-27 vẫn mở; cú vọt phải được chấp nhận bằng định mức (D-18) chứ không triệt được bằng điều khiển.
- **F-23 — khoá liên động đầu nối qua nguồn cuộn hút:** rút đầu nối lúc đang chạy thì contactor pack **cắt có tải** (firmware chỉ biết sau khi contactor đã nhả, khoảng 12 ms). Muốn khoá xung trước khi contactor nhả cần một tiếp điểm báo trước đưa vào vi điều khiển — bo điều khiển hết chân → **gộp vào bo phụ của Q3-4** nếu anh Hoài chọn phương án A. Cắt có tải ở 150 A nằm trong khả năng của contactor 250 A theo tên gọi, nhưng **chưa ai đối chiếu datasheet loại này** (P-8).
