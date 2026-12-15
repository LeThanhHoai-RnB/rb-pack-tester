# 02 — Phân tích lỗi và an toàn cấp hệ thống cho tầng DC→DC

Bản 13/12/2026, phiên `dcdc-he-thong`. Đây là phân tích định tính trên giấy, dựa trên cấu hình đã chốt 13/12/2026 ở mục 3 của `00-yeu-cau-dcdc.md` (mạch hạ áp không cách ly, contactor KB / KP+ / KP−, cầu chì hai cực phía pack). **Chưa có con số dòng ngắn mạch, chưa mô phỏng, chưa có mức an toàn chức năng (SIL / PL) nào được tính.** Mọi ngưỡng là đề xuất. Cần kỹ sư an toàn và kỹ sư điện tử công suất duyệt.

Cột "Chịu trách nhiệm": **PC** = phần cứng mô-đun (`dcdc-phan-cung`), **FW** = firmware mô-đun (`dcdc-firmware`), **CK** = vỏ / dây / đấu nối (`dcdc-co-khi`), **TR** = trạm (bộ điều khiển trạm, thiết bị cấp tủ).

## 1. Nguyên tắc an toàn

1. Ba lớp, độc lập nhau: (a) phần mềm theo ngưỡng của trạm; (b) mạch so sánh cứng khoá xung, không qua vi điều khiển; (c) cầu chì và contactor.
2. Trạng thái an toàn của một kênh: khoá xung, KP+ và KP− mở, tụ ra đã xả.
3. Mất nguồn điều khiển hoặc hở vòng dừng khẩn → contactor tự nhả (cuộn hút mất điện), xung tự khoá.
4. Lỗi chạm đất hoặc lỗi cách điện ở một kênh là lỗi của **cả 4 kênh** (chung mạng nổi).
5. Firmware không được là lớp duy nhất chặn một sự cố có thể gây cháy pack.

## 2. Bảng phân tích lỗi

| Mã | Lỗi | Hậu quả nếu không xử lý | Phát hiện bằng | Phản ứng | Chịu trách nhiệm |
|---|---|---|---|---|---|
| F-01 | Ngắn mạch cọc pack khi KP đang mở | Không có (cọc không điện) | Kiểu 0: `VPack` ≈ 0 nên không cho khớp áp. Kiểu 1: `VPack` không tăng, hết thời gian | Không đóng / mở lại KP, báo lỗi | FW |
| F-02 | Ngắn mạch phía pack khi đang chạy (cáp, đồ gá) | Dòng từ mô-đun tăng theo cuộn cảm; pack tự cấp dòng ngắn mạch qua cáp | Mạch so sánh quá dòng cứng; áp ra sụt đột ngột | Khoá xung ≤ vài µs; mở KP. Dòng do chính pack cấp vào điểm chập do cầu chì và bảo vệ trong pack cắt | PC (mạch so sánh), FW (trình tự), CK (cầu chì phía pack nếu điểm chập ở trong tủ) |
| F-03 | Van nhánh trên chập (bus nối thẳng pack qua cuộn cảm) | Pack bị nạp không kiểm soát từ bus 880 V; nguy cơ cháy pack | Quá dòng cứng; quá áp pack cứng; dòng không về 0 khi đã khoá xung; DESAT của driver | Khoá xung (không còn tác dụng với van chập) → mở KP+ / KP− **có tải**; nếu contactor không cắt nổi thì cầu chì pack và cầu chì kênh phía bus phải cắt; mở KB | PC: cầu chì hai phía, phối hợp cầu chì–contactor, quá áp pack cứng. FW: phát hiện "dòng không tắt". Theo `05-contactor-eck100b.md`: contactor chỉ cắt 300 A được 5 lần ở 500 V và chịu 1500 A trong 30 ms → **cầu chì phải cắt trước**, contactor không phải thiết bị cắt sự cố |
| F-04 | Van nhánh dưới chập | Ngắn mạch pack qua cuộn cảm; nếu nhánh trên dẫn thì ngắn mạch bus | Quá dòng cứng, DESAT | Khoá xung, mở KP và KB; cầu chì | PC, FW |
| F-05 | Pack đấu ngược cực | Đóng KP là ngắn mạch pack qua diode nhánh dưới | Đo `VPack` có dấu trước khi đóng (D-05) | Cấm đóng KP bằng firmware **và** bằng mạch cứng khoá cuộn hút; lỗi `REVERSE` | PC (đo có dấu, khoá cứng), FW |
| F-06 | Mất bus khi đang sạc (AC→DC cắt, mất lưới) | Bus sụt; khi bus < áp pack thì pack đổ ngược lên bus qua diode, giữ bus ở áp pack; AC→DC không xả được | `VBus` < `VPack` + 20 V; không còn `Ready`; mất Status | Khoá xung, mở KP ngay (D-03), rồi mở KB | FW; PC (đo bus nhanh) |
| F-07 | AC→DC ngừng nhận khi đang xả pack | Bus tăng khoảng 38–150 V/ms (tính tay, D-02); vượt 1000 V trong vài ms → hỏng van, tụ, contactor của cả cụm | Mạch so sánh quá áp bus cứng trong mô-đun DC→DC | Khoá xung ≤ 100 µs ở khoảng 960 V; sau đó firmware mở KP | PC (mạch so sánh), FW. **Cần mô phỏng** để chốt ngưỡng và thời gian |
| F-08 | Một kênh DC→DC hỏng trong khi 3 kênh kia đang chạy | Kênh hỏng kéo sập bus hoặc đưa điện vào pack của nó; 3 pack kia nối cùng mạng | Lỗi của kênh (F-03, F-04); cầu chì kênh phía bus | Kênh hỏng: mở KP và KB để tách khỏi bus. Ba kênh kia: chạy tiếp nếu bus còn trong dải và không có lỗi cách điện; ngược lại dừng tất cả | PC (KB + cầu chì phía bus, O-11), FW, TR (quyết định dừng chung) |
| F-09 | Dòng chạy giữa hai pack qua bus chung | Pack áp cao nạp pack áp thấp không kiểm soát | Chỉ xảy ra khi bus < áp pack cao nhất **và** nhánh trên của kênh kia dẫn. Phát hiện như F-06 | Giữ bus luôn cao hơn mọi pack; F-06 mở KP của mọi kênh | FW, TR |
| F-10 | Tiếp điểm KP dính (không mở được) | Pack vẫn nối mô-đun khi tưởng đã tách; người thao tác chạm cọc có điện | Tiếp điểm phụ; so `VOut` với `VPack` sau khi nhả; hai contactor nối tiếp nên dính một cái vẫn tách được một cực | Lỗi chốt `KP_FB`, cấm chạy lại; đèn báo cọc có điện; trạm yêu cầu BMS mở contactor trong | PC (tiếp điểm phụ), FW, TR. Lưu ý: dính một cực thì cực đó của pack vẫn nối với mạng chung của 4 kênh (C-05) |
| F-11 | Tiếp điểm KP không đóng / đóng chập chờn | Hồ quang tại tiếp điểm khi mang dòng | Tiếp điểm phụ; chênh `VOut`–`VPack` khi đang chạy | Khoá xung, lỗi | FW |
| F-12 | KB dính | Kênh không tách được khỏi bus; tụ vào không xả được khi bus còn điện | Tiếp điểm phụ; áp tụ vào không giảm | Lỗi chốt; cấm xả tụ vào khi KB chưa mở (tránh điện trở xả gánh bus) | FW, PC |
| F-13 | Mất CAN từ trạm | Kênh chạy mãi theo lệnh cũ | `AliveCounter` đứng, quá 200 ms | Hạ dòng về 0 theo dốc, mở KP, lỗi `CAN_TIMEOUT` | FW |
| F-14 | Mất bản tin của AC→DC (Status / Diag) | Không biết `FfLost`; đổi tải nhanh có thể làm cả 4 mô-đun AC→DC cắt quá áp | Quá thời gian từng nguồn | Mất Diag > 300 ms: dốc 1 MW/s (D-08). Mất mọi Status > 200 ms: dừng (mục 2.4 của `01-giao-dien.md`) | FW |
| F-15 | Trạm gửi điểm đặt sai (vượt giới hạn pack) | Quá áp / quá dòng pack | `Lim` trong mô-đun; lớp cứng theo định mức mô-đun | Kẹp điểm đặt; nếu số đo vượt `Lim` → khoá xung, mở KP | FW. **Lưu ý:** lớp cứng chỉ theo định mức mô-đun (800 V, 150 A), không theo từng pack. Pack áp thấp chỉ còn lớp phần mềm và BMS của pack |
| F-16 | Dừng khẩn | — | Vòng dây hở | Mục 1.5 của `01-giao-dien.md`: khoá xung + nhả mọi contactor bằng mạch cứng, không chờ dòng | PC (vòng dây), TR (nút, rơ-le an toàn), FW (ghi nhận, không tự chạy lại) |
| F-17 | Chạm đất lần thứ nhất (một cực pack hoặc bus chạm vỏ) | Chưa có dòng sự cố, nhưng cực kia lên tới 880 V so với vỏ; lần chạm thứ hai là ngắn mạch qua vỏ | Bộ giám sát cách điện của trạm (**chưa thiết kế**, O-14); BMS của pack | Dừng cả 4 kênh (D-12) | TR. Không có thiết bị này thì **không có lớp nào phát hiện** |
| F-18 | Chạm đất lần thứ hai ở kênh khác, khác cực | Ngắn mạch qua vỏ, dòng do nhiều pack và 4 giàn tụ cấp | Quá dòng; cầu chì | Cầu chì hai cực của từng kênh (O-09) | PC, CK (nối đẳng thế vỏ pack, đồ gá) |
| F-19 | Cảm biến dòng hoặc áp hỏng / trôi | Điều khiển sai, sạc quá mức | So cảm biến điều khiển với cảm biến đo riêng (O-05 phương án B); so `PBus` với áp × dòng pack; kiểm offset lúc khoá xung | Lệch quá ngưỡng → dừng, lỗi `SENSOR` | PC (hai đường đo độc lập), FW |
| F-20 | Quá nhiệt, quạt hỏng | Hỏng van, cuộn cảm | NTC, tín hiệu tốc độ quạt | Giảm công suất, rồi dừng | PC, FW, CK |
| F-21 | Mất nguồn điều khiển 24 V | Mất điều khiển khi công suất còn | Giám sát nguồn | Contactor tự nhả, driver tự khoá; tụ xả qua điện trở thụ động | PC |
| F-22 | Firmware treo | Xung giữ nguyên trạng thái cuối | Watchdog ngoài; bộ đếm sống tới trạm | Khoá xung bằng mạch cứng khi watchdog hết giờ; trạm thấy mất `AliveCounter` | PC (watchdog cứng), FW |
| F-23 | Người rút đầu nối pack khi đang mang dòng | Hồ quang DC | Khoá liên động đầu nối (tiếp điểm báo trước); `VPack` nhảy | Khoá xung, mở KP | CK (đầu nối có chân báo), PC, FW |
| F-24 | Mở cửa tủ khi còn điện | Điện giật (tụ, pack) | Công tắc cửa nối vào vòng dừng khẩn; đèn báo áp | Như F-16; nhãn thời gian xả | CK, TR |
| F-25 | Hai kênh ghép song song chia dòng lệch | Quá tải một kênh | Mỗi kênh tự giới hạn dòng; trạm so dòng hai kênh | Kẹp ở định mức; cảnh báo lệch | FW, TR |
| F-26 | Kiểu 1: tụ ra quá lớn so với điện trở tiền nạp của pack | Cháy điện trở tiền nạp trong pack | Không phát hiện được từ phía trạm | Giới hạn điện dung bằng thiết kế (O-10) | PC |
| F-27 | Pack tự ngắt (BMS mở contactor) lúc đang sạc | Dòng cuộn cảm dồn vào tụ ra: mô phỏng firmware cho áp ra vọt tới 861 V khi sạc 62 A / 760 V (13/12/2026); quá áp tụ ra, đầu nối, cáp pack | Dòng pack về 0 đột ngột, áp ra tăng nhanh | Khoá xung. **Chưa có mạch cứng chặn quá áp đầu ra** | Phần cứng + firmware — chưa ai nhận |

## 3. Điểm chưa có lớp bảo vệ hoặc chưa đủ thông tin

| # | Vấn đề | Cần gì |
|---|---|---|
| A1 | F-17: chưa có bộ giám sát cách điện. Đây là lớp duy nhất cho chạm đất lần thứ nhất | Đã có bản yêu cầu và phương án: `06-giam-sat-cach-dien.md` (chờ anh Hoài chọn, chưa chọn thiết bị) |
| A2 | F-03: đã có số contactor (`05-contactor-eck100b.md`, chỉ cho tải thuần trở); chưa tính dòng ngắn mạch của cả cụm; vùng quá tải 150–300 A chưa có thiết bị cắt phù hợp | `dcdc-phan-cung` tính phối hợp cầu chì–contactor |
| A3 | F-07: tốc độ tăng bus là tính tay | Mô phỏng chung AC→DC + DC→DC |
| A4 | F-15: pack áp thấp không có lớp cứng theo pack | Chấp nhận (dựa vào `Lim` + BMS) hay thêm ngưỡng cứng đặt được? Chờ ý kiến kỹ sư an toàn |
| A5 | F-10: KP dính một cực, pack vẫn nối mạng chung | Quy trình thao tác của trạm; đèn báo cọc có điện |
| A6 | Dừng khẩn của DC→DC là bước tải tức thì với AC→DC (điểm hở H2 của `01-giao-dien.md`) | Phiên `acdc-firmware` mô phỏng |
