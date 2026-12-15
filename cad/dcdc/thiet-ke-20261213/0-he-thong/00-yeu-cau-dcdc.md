# 00 — Yêu cầu tầng DC→DC của trạm test pack Red-Blue

Bản 13/12/2026, phiên `dcdc-he-thong` soạn. Đây là thiết kế trên giấy cho mạch điện áp cao; chưa có gì được chế tạo, mô phỏng hay đo. Phải được kỹ sư điện tử công suất duyệt trước khi làm mạch.

Cách đọc:

- **Mục 1 — ĐÃ CHỐT**: quyết định của anh Hoài, có nguồn. Không phiên nào được đổi.
- **Mục 2 — HỆ QUẢ**: yêu cầu suy ra trực tiếp từ mục 1 (do phiên hệ thống lập luận, chưa ai duyệt). Số "tính tay" là của tôi, chưa mô phỏng.
- **Mục 3 — ĐÃ DUYỆT 13/12/2026**: bảng phương án; anh Hoài chốt theo cột "Đề xuất".
- Ký hiệu nguồn: `AC-00:n` = `cad/acdc-pfc/thiet-ke-20261212/00-yeu-cau.md` dòng n; `AC-02:n` = `02-thong-so-va-tinh-toan.md`; `AC-FW:n` = `5-firmware/TOM-TAT-FIRMWARE.md`; `AC-CAN` = `5-firmware/can/bang-ban-tin.md`.
- Quy ước dấu cho mọi tài liệu DC→DC: **dòng và công suất dương = sạc pack (bus → pack)**, âm = xả pack về bus. Cùng chiều với quy ước của AC→DC (`Idc` dương = ra tầng DC/DC).

## 1. Yêu cầu đã chốt

| Mã | Yêu cầu | Nguồn |
|---|---|---|
| C-01 | Nguồn vào là bus DC chung **880 V danh định**, chỉ lấy hai cực DC+ và DC−. Điểm giữa bus của các mô-đun AC→DC không nối chung và không đưa sang DC→DC | AC-00:9; AC-02:116, 128 |
| C-02 | Dải bus khi chạy bình thường (kể cả quá độ tải): **840–920 V**. Quá áp phần mềm của AC→DC 950 V; quá áp cứng 488 V mỗi nửa bus (2 × 488 = 976 V; AC-00:9 ghi 977 V) | AC-00:9, 17 |
| C-03 | 4 mô-đun AC→DC 50 kW hai chiều nối chung bus (tổng 200 kW). Một biến áp 250 kVA, 4 thứ cấp riêng | AC-00:7, 28; `YEU-CAU-ANH-HOAI.md` mục 3 |
| C-04 | Cách ly với lưới bằng biến áp 50 Hz. Tầng DC→DC là loại **hạ áp, không cách ly**, hai chiều | AC-00:27 |
| C-05 | **4 pack nối điện với nhau** qua bus chung; không có cách ly giữa các kênh | AC-00:28 |
| C-06 | Điện áp pack cao nhất **dưới 800 V** | AC-00:8 |
| C-07 | Lệnh công suất của tầng DC→DC đổi không nhanh hơn **10 MW/s** | AC-00:18 |
| C-08 | Khi AC→DC báo mất bù tải (`FfLost` = 1, `SlewLimit` = 1 MW/s trên bản tin Diag 0x700 + địa chỉ): DC→DC tự hạ dốc xuống **1 MW/s**, phản ứng trong khoảng **20 ms**, và lấy `SlewLimit` **nhỏ nhất** trong các mô-đun chung bus | AC-00:19 |
| C-09 | Contactor DC dùng loại có sẵn trong kho: **TE ECK100B**, 1000 V, có tiếp điểm phụ (kho khoảng 10.000 cái) | AC-02:159; `TOM-TAT.md` (AC→DC) 5r |
| C-10 | Dừng khẩn: **gửi Stop rồi mở rơ-le ngay, không chờ dòng về 0** | Anh Hoài quyết 07/12/2026 (qua phiên A9) |
| C-11 | Clean-room: chỉ lấy ý tưởng kiến trúc; không chép mạch, layout, kích thước, mã linh kiện, mã nguồn, DBC của hãng khác. Repo công khai: không ghi tên/giới hạn pack của khách hàng | Phiên A9, 13/12/2026 |
| C-12 | Cả cụm (4 thứ cấp, bus, 4 DC→DC, 4 pack) là **một mạng nổi (IT)**, không điểm nào nối đất | AC-02:92, 114 |

**Cấu hình mạch lực: anh Hoài đã chọn phương án B ngày 13/12/2026** (ghi trong `1-phan-cung/TOM-TAT.md`): hai bộ hạ áp xếp chồng trên hai nửa bus với điểm giữa **riêng** của DC→DC (vẫn đúng C-01). Hệ quả cấp hệ thống: cực âm pack không còn là DC−; mỗi pack nằm đối xứng quanh điểm giữa của kênh mình. Các yêu cầu ở mục 2 và 3 viết sao cho đúng với cả ba phương án.

Tài liệu cũ `hardware/HW-02-dcdc.md` (cấu hình cách ly PSFB/DAB, bus 750–1000 V, ra 0–1000 V ±150 A) và `hardware/HW-00-overview.md` mục 3 (≤ 150 kW/kênh) **đã lỗi thời** vì C-01, C-04, C-06. Không dùng số trong đó.

## 2. Yêu cầu hệ quả (phiên hệ thống suy ra, chưa ai duyệt)

| Mã | Yêu cầu | Lý do | Mức tin |
|---|---|---|---|
| D-01 | Chạy đủ tính năng với bus 840–920 V. **Không được cắt** khi bus trong 790–950 V (chỉ giảm công suất nếu cần). Mọi linh kiện phía bus chịu được ≥ 1000 V DC liên tục | Mô phỏng AC→DC khi mất bù tải cho bus 790–951 V (AC-FW:531); ngưỡng cứng 976 V | Số lấy từ mô phỏng AC→DC |
| D-02 | Mạch **cứng** (không qua vi điều khiển) khoá xung khi bus vượt khoảng **960 V**, trong ≤ 100 µs | Khi đang xả mà AC→DC ngừng nhận, bus tăng khoảng 38 V/ms ở 200 kW với 4 giàn tụ, tới khoảng 150 V/ms nếu chỉ còn 1 giàn tụ nối bus. Phần mềm 1 ms không kịp | **Tính tay** từ 581 J mỗi mô-đun ở 880 V (AC-02:155) ≈ 1,5 mF; chưa mô phỏng. Ngưỡng 960 V là đề xuất **Sửa 13/12/2026 (X-1, `04-soat-cheo.md` mục 2.9):** ngưỡng cứng lấy 488 V mỗi nửa bus (976 V, như bo điều khiển dùng lại và như AC→DC); việc chặn sớm ở khoảng 957 V do firmware làm trong 1 ms. Đủ nhanh hay không phải chứng minh bằng mô phỏng chung — còn hở. |
| D-03 | Áp bus phải luôn cao hơn áp pack. Khi bus < áp pack + 20 V (đề xuất): khoá xung và mở contactor pack | Mạch hạ áp không cách ly có diode nối pack lên bus; bus sụt thì pack tự đổ vào bus, không điều khiển được | Lập luận mạch; ngưỡng 20 V là đề xuất |
| D-04 | Chỉ đóng contactor pack khi bus đã có điện và AC→DC báo `Ready` | Như D-03 | Lập luận mạch |
| D-05 | Đo áp **có dấu** ở cả hai phía contactor pack. Áp phía pack âm (ngược cực) → cấm đóng | Pack ngược cực mà đóng contactor là ngắn mạch qua diode nhánh dưới, chỉ còn cuộn cảm cản | Lập luận mạch |
| D-06 | Trước khi đóng contactor pack, chênh áp hai phía ≤ **5 V** (đề xuất) | Tránh dòng xung qua tiếp điểm và tụ ra | Đề xuất |
| D-07 | Dốc công suất tính **cho mỗi kênh**: mỗi kênh ≤ `SlewLimit` nhỏ nhất (10 hoặc 1 MW/s) — **anh Hoài chốt 13/12/2026 ("Mỗi kênh")**. Phần tôi thêm, chưa ai duyệt: khi số mô-đun AC→DC `Ready` ít hơn 4 thì mỗi kênh ≤ `SlewLimit` × (số mô-đun Ready) / 4, để tổng dốc trên bus không vượt mức mỗi mô-đun AC→DC đã được mô phỏng | Mô phỏng AC→DC dùng 10 MW/s mỗi mô-đun (AC-FW:610) | Phần "mỗi kênh": đã chốt. Phần giảm theo số mô-đun: đề xuất **Anh Hoài duyệt 13/12/2026 (Q2-5): giữ quy tắc giảm dốc theo số mô-đun AC→DC sẵn sàng.** |
| D-08 | Mất bản tin Diag của một mô-đun AC→DC đang Ready quá 300 ms → coi như `SlewLimit` = 1 MW/s | An toàn khi mất tin | Đề xuất |
| D-09 | DC→DC nghe trực tiếp bản tin Status và Diag của AC→DC trên cùng đường CAN, không chờ trạm chuyển tiếp | C-08 đòi phản ứng 20 ms; máy tính trạm không bảo đảm thời gian | Lập luận |
| D-10 | DC→DC báo công suất phía bus của từng kênh lên CAN (chu kỳ 20 ms) | AC-00:19 nêu cần nguồn đối chiếu thứ hai cho cảm biến Hall DC của AC→DC | Đề xuất |
| D-11 | Mỗi kênh có cầu chì DC phía pack, cỡ theo dòng ngắn mạch của **cả cụm** (4 giàn tụ + các pack khác qua bus) | AC-02:114, 118 (nêu là hướng xử lý, chưa quyết) | Chưa tính dòng ngắn mạch |
| D-12 | Sự cố chạm đất thứ nhất ở bất kỳ kênh nào phải dừng **cả 4 kênh** | AC-02:114 | Chưa có thiết bị giám sát cách điện (xem O-14) |
| D-13 | Tụ phía bus và phía pack của mô-đun xả xuống dưới 60 V trong ≤ 5 s sau khi dừng hoặc mất nguồn điều khiển | Dùng cùng mức với AC-00:24 | Đề xuất **Anh Hoài quyết 13/12/2026 (Q2-3): rơ-le xả loại thường đóng (mất 24 V là xả), áp dụng cả AC→DC.** |
| D-14 | Hai lớp bảo vệ độc lập cho quá áp pack và quá dòng: lớp phần mềm (ngưỡng do trạm đặt) và lớp mạch cứng (ngưỡng cố định theo định mức mô-đun) | Van nhánh trên chập sẽ nối bus 880 V thẳng vào pack qua cuộn cảm | Lập luận mạch |
| D-15 | Vòng dừng khẩn bằng dây: cắt nguồn cuộn hút mọi contactor và khoá xung, không qua phần mềm | C-10; cùng cách với AC→DC (AC-00:25) | Lập luận |
| D-16 | Môi trường 0–45 °C đủ công suất; độ cao ≤ 2000 m | Dùng cùng mức với AC-00:20, 21 (ở AC→DC cũng mới là đề xuất) | Đề xuất |
| D-17 | Tụ vào hai nửa bus: mua cấp dung sai ±5 %, ghép cặp lúc lắp để tổng hai nửa lệch ≤ 1 %; firmware không báo sẵn sàng khi hai nửa bus lệch quá khoảng 15 V | Tụ ±10 % lệch ngược chiều làm một nửa bus lên 506 V ở bus 920 V, vượt ngưỡng cắt 488 V (phần cứng, 13/12/2026) |
| D-18 | Đầu nối pack, cáp pack và mọi phần phía pack của trạm theo định mức 1000 V DC, không theo áp pack | Khi pack tự ngắt hoặc van hỏng, áp cọc pack có thể lên tới áp bus (tối đa 976 V) |

## 3. Bảng phương án — ĐÃ DUYỆT 13/12/2026 theo cột "Đề xuất"

**Anh Hoài duyệt 13/12/2026 ("Theo đề xuất"): cả 16 mục O-01…O-16 chốt theo cột "Đề xuất".** Từ đây cột đó là yêu cầu, không còn là giả định tạm. Các con số mục tiêu (hiệu suất, gợn, độ chính xác) vẫn chưa được tính hay mô phỏng; nếu thiết kế không đạt thì phải trình lại anh. Câu hỏi Q1–Q3 ở mục 4 và việc giao thiết kế giám sát cách điện (O-14) chưa được trả lời.

Các con số hiệu suất, gợn, độ chính xác là mức mục tiêu theo kinh nghiệm chung, **chưa tính, chưa mô phỏng**.

| Mã | Hạng mục | Phương án A | Phương án B | Phương án C | **Đề xuất — ĐÃ CHỐT 13/12/2026** và lý do |
|---|---|---|---|---|---|
| O-01 | Số kênh và công suất mỗi kênh | 4 kênh × 50 kW, mỗi kênh ứng với một mô-đun AC→DC | 4 kênh × 100 kW phần cứng, tổng vẫn giới hạn 200 kW | 2 kênh × 100 kW | **A.** Khớp 4 × 50 kW phía AC→DC và 4 kênh của tủ hiện tại; mạch nhỏ nhất. Cần hơn 50 kW cho một pack thì ghép song song (O-07). B tốn gấp đôi phần công suất mà hiếm khi dùng hết |
| O-02 | Dòng tối đa mỗi kênh (liên tục, hai chiều) | ±100 A (đủ 50 kW từ 500 V trở lên) | ±125 A (đủ 50 kW từ 400 V) | ±150 A (đủ 50 kW từ 333 V; bằng số ở tài liệu cũ) | **ĐỔI THÀNH C (±150 A) — anh Hoài quyết 13/12/2026**, ghi trong `1-phan-cung/TOM-TAT.md` ("Dòng pack lớn nhất: 150 A") và `4-co-khi/TOM-TAT.md` ("±150 A, làm lại"); thay cho ±100 A của lượt duyệt "Theo đề xuất" tại phiên này. **Anh xác nhận lại tại phiên này 13/12/2026: "Đúng, 150 A".** Hệ quả phải xử lý: (1) một ECK100B mỗi cực không đủ — datasheet cho 150 A chỉ ở 40 °C, 100 A ở 85 °C (`05-contactor-eck100b.md`); (2) phần cứng ước hiệu suất khoảng 96,7 % ở 333 V / 150 A, không đạt O-13 dưới khoảng 500 V; (3) ghép song song hai kênh được 300 A **Lưu ý 13/12/2026:** tính nhiệt mới của cơ khí (84 °C ở 333 V / 150 A) cho thấy 150 A **liên tục** ở áp thấp chưa đạt; chờ anh Hoài quyết Q3-3 (`04-soat-cheo.md` mục 2.8). |
| O-03 | Dải điện áp pack | 200–800 V | 50–800 V, đủ công suất và đủ độ chính xác trong 200–800 V | 20–800 V | **B.** Mạch hạ áp chạy được xuống thấp không tốn thêm phần cứng; dưới 200 V chỉ cam kết chạy, không cam kết độ chính xác. Trên: C-06 đã chốt dưới 800 V. Ở sát 800 V tỉ số hạ áp tới 0,95 khi bus sụt về 840 V — phiên phần cứng phải xác nhận làm được **Bổ sung 13/12/2026 (Q2-1): đủ 50 kW tới khoảng 770 V (số ước, phần cứng tính lại); từ đó tới 800 V giảm công suất khi bus thấp.** |
| O-04 | Chế độ điều khiển | Chỉ dòng (CC); áp và công suất do trạm tính | CC, CV, CP trong mô-đun; giới hạn áp / dòng / công suất luôn có hiệu lực cùng lúc; chuyển chế độ không giật | Như B, thêm CR (điện trở giả) và chạy biên dạng xung trong mô-đun | **B.** Đủ cho quy trình sạc/xả pack; giới hạn nằm trong mô-đun nên không phụ thuộc độ trễ của trạm. Biên dạng theo thời gian do trạm gửi điểm đặt mỗi 20 ms |
| O-05 | Độ chính xác đo và điều khiển (sau hiệu chuẩn) | Áp ±0,5 %, dòng ±0,5 % thang đo; dùng luôn cảm biến điều khiển | Áp ±0,1 %, dòng ±0,2 % thang đo; có cảm biến đo riêng và quy trình hiệu chuẩn | Áp ±0,05 %, dòng ±0,05 % (cấp phòng thí nghiệm) | **B.** Mức thường gặp ở thiết bị test pack cuối chuyền; C đòi cảm biến và hiệu chuẩn đắt hơn nhiều. Phiên phần cứng phải lập bảng sai số để xác nhận đạt được |
| O-06 | Gợn dòng / gợn áp phía pack | Dòng ≤ 2 % thang đo (hiệu dụng) | Dòng ≤ 1 % thang đo (hiệu dụng); áp ≤ 0,5 % thang đo đỉnh–đỉnh | Dòng ≤ 0,5 % | **B.** Số mục tiêu, chưa tính. Phiên phần cứng tính cuộn cảm, số pha xen kẽ và tụ ra rồi báo lại đạt hay không |
| O-07 | Ghép song song kênh vào một pack | Không cho | Cho ghép 2 hoặc 4 kênh bằng lệnh của trạm (mỗi kênh vẫn tự điều khiển dòng, trạm chia điểm đặt); thiết kế sẵn, bật sau | Ghép có dây đồng bộ riêng giữa các mô-đun | **B.** Lên được 100 / 200 kW cho một pack mà không đổi phần cứng mô-đun; chỉ cần cáp gộp ở cọc ra và kiểm chia dòng. Ở chế độ CV phải có một kênh làm chủ — phiên firmware đề xuất cách làm |
| O-08 | Thời gian đáp ứng dòng (10 → 90 % của bước đặt) | ≤ 50 ms | ≤ 10 ms, nhưng không nhanh hơn dốc C-07 (0 → 50 kW mất ít nhất 5 ms) | ≤ 5 ms (sát đúng giới hạn 10 MW/s, không còn dư) | **B.** Nhanh nhất mà vẫn có dư so với giới hạn dốc đã chốt. Khi `FfLost`: 0 → 50 kW mất ít nhất 50 ms |
| O-09 | Bảo vệ ngắn mạch và ngược cực phía pack | Cầu chì một cực + contactor một cực; ngược cực chặn bằng phần mềm | Cầu chì **hai cực** + contactor **hai cực**; đo áp có dấu hai phía contactor; cấm đóng khi ngược cực bằng cả phần mềm và mạch cứng; quá áp / quá dòng có mạch cứng riêng | Như B, thêm diode hoặc cầu dao bán dẫn nối tiếp | **B.** Mạng nổi chung 4 pack: sự cố chạm vỏ ở hai kênh khác nhau có thể đi qua cực nào cũng được, nên cắt cả hai cực. C thêm tổn hao và không cho dòng hai chiều nếu là diode |
| O-10 | Tiền nạp phía pack | Điện trở + rơ-le tiền nạp riêng | Mô-đun tự nâng áp tụ ra bằng áp pack rồi mới đóng (không cần điện trở); đồng thời cho phép kiểu "pack tự tiền nạp" (trạm đóng trước ở 0 V, BMS nạp tụ ra của trạm) | Cả A và B | **B.** Bớt linh kiện; hai kiểu trình tự phủ cả pack có áp sẵn ở cọc và pack mở contactor trong. Kéo theo giới hạn điện dung tụ ra (đề xuất ≤ 1000 µF nhìn từ cọc pack — số theo kinh nghiệm chung, cần anh xác nhận) |
| O-11 | Cách nối kênh vào bus chung | Nối cứng, chỉ có cầu chì | Cầu chì + contactor ECK100B + nhánh nạp mềm riêng cho từng kênh | Như B, contactor cả hai cực | **B.** Tách được kênh hỏng mà ba kênh kia vẫn chạy; không phụ thuộc mạch nạp DC của AC→DC (điện trở 220 Ω) phải nạp thêm tụ của 4 kênh; contactor có sẵn trong kho. Dòng phía bus ở 50 kW khoảng 60 A. **Anh Hoài xác nhận lại 13/12/2026 ("Giữ một cực"):** contactor chỉ ở cực dương, cầu chì hai cực; chấp nhận không tách điện từng kênh và tìm lỗi cách điện theo kênh bằng tay |
| O-12 | Làm mát | Gió cưỡng bức, cùng kiểu quạt và tản nhiệt với AC→DC | Nước | Tự nhiên | **A.** Cùng kiểu với mô-đun AC→DC, dùng chung luồng gió tủ; môi trường 0–45 °C |
| O-13 | Mục tiêu hiệu suất ở 50 kW (riêng tầng DC→DC) | ≥ 97 % | ≥ 98 % | ≥ 99 % | **B.** Mức thường đạt của mạch hạ áp không cách ly; số chưa tính. Tổn hao ≤ 1 kW mỗi kênh là số đầu vào cho tính nhiệt. Phiên phần cứng báo số tính được **Đổi 13/12/2026 (Q2-2): ≥ 98 % từ 500 V trở lên, ≥ 96,5 % toàn dải (IGBT, mẫu đầu).** Hệ quả: tổn hao tới khoảng 1,7 kW mỗi kênh. Thêm (Q2-4): firmware giảm dòng khi đế tản nhiệt > 75 °C hoặc mất quạt; 150 A liên tục chỉ bảo đảm sau khi đo trên mẫu. |
| O-14 | Giám sát cách điện của mạng nổi | Chỉ dựa vào BMS của pack | Một bộ giám sát cách điện chung của trạm làm chủ, dừng cả 4 kênh khi báo lỗi; quy định lúc nào BMS được đo | Mỗi kênh một bộ | **B.** C không dùng được vì 4 kênh chung một mạng (C-05). Thiết bị cấp trạm, nằm ngoài mô-đun DC→DC. **Anh Hoài giao phiên hệ thống thiết kế (13/12/2026)**: xem `06-giam-sat-cach-dien.md` |
| O-15 | Tiêu chuẩn tham chiếu | Như AC→DC: IEC 62477-1, 60664-1, 61000-6-2 / -6-4, 60204-1 | Như A, thêm IEC 61557-8 (giám sát cách điện mạng IT) và IEC 61010-1 (thiết bị đo, thử) | Như B, thêm bộ UL cho thị trường Mỹ / Canada | **B.** Dùng để tham chiếu khi thiết kế; chưa đối chiếu từng điều khoản và chưa đặt mục tiêu chứng nhận |
| O-16 | Đường truyền tới bộ điều khiển trạm | CAN 500 kbit/s, chung đường với AC→DC, cùng kiểu bản tin | CAN riêng cho DC→DC | Ethernet | **A.** DC→DC bắt buộc nghe Diag của AC→DC (D-09); một đường CAN là đủ. Tải đường truyền tôi ước khoảng 26 % (tính tay, xem `01-giao-dien.md`) |

## 4. Câu hỏi chờ anh Hoài (ngoài bảng mục 3)

| # | Câu hỏi | Vì sao cần |
|---|---|---|
| Q1 | ~~10 MW/s mỗi kênh hay tổng?~~ **Đã trả lời 13/12/2026: mỗi kênh** | Xem D-07 |
| Q2 | Kho có bao nhiêu TE ECP150B (hoặc contactor ≥ 150 A, ≥ 1000 V)? | Chỉ cần trả lời nếu anh chọn O-02 phương án B hoặc C |
| Q3 | ~~Mở datasheet TE ECK100B?~~ **Đã cho phép 13/12/2026; kết quả ở `05-contactor-eck100b.md`** | Hồ sơ AC→DC mới ghi 100 A ở 85 °C và kích thước; dòng cắt ở 880 V chưa ai ghi lại, mà dừng khẩn "mở rơ-le ngay" và trường hợp van chập đều cần số này |

## 5. Ngoài phạm vi tầng DC→DC (ghi để không ai tưởng đã có)

- Bộ giám sát cách điện của trạm, cách phối hợp với phép đo cách điện của BMS (O-14).
- Bộ điều khiển trạm thật (bo nào, phần mềm nào phát lệnh CAN) — `01-giao-dien.md` chỉ định nghĩa bản tin.
- Cấp nguồn và giao tiếp CAN với BMS của pack (đã có trong phần mềm trạm hiện tại).
- Đồ gá, cáp và đầu nối tới pack phía ngoài tủ.
