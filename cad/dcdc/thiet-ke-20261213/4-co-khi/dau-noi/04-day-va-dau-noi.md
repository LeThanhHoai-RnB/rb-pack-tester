# 04 — Dây và đấu nối tầng DC→DC và cả tủ (việc 4)

Bản 2, 13/12/2026 (sau khi anh Hoài chốt phương án B, ±150 A), cần kỹ sư điện duyệt. Sơ đồ: `so-do-dau-noi-luc.png`. Bảng cáp đầy đủ: `bang-cap.md` / `danh-sach-cap.csv` (sinh bằng `gen_dau_noi.py`).

**Chưa kiểm chéo với schematic**: phiên phần cứng chưa vẽ sơ đồ nguyên lý DC→DC. Tôi vẽ theo phương án B đã chốt (hai cực pack đều qua cuộn cảm) và `1-phan-cung/giao-cho-co-khi.md` bản 1; mã linh kiện ở đó là đề xuất, chưa duyệt. Đã tự kiểm danh sách cáp: 48 cáp trong mô-đun, 60 cáp cấp tủ, không trùng mã, không đầu cực lực nào bỏ trống (`kiem-tra-dau-noi.txt`).

## 1. Đường lực

Bus DC chung 880 V → cọc J1 của mô-đun → cầu chì hai cực (FB+, FB−) → contactor KB (cực dương), song song với nhánh nạp mềm KBP + điện trở → bo lực và hai cuộn cảm → cảm biến dòng → cầu chì hai cực (FP+, FP−) → contactor hai cực (KP+, KP−) → cọc J2 → cọc ra pack XP của tủ → cáp pack.

- Phía bus chỉ có contactor ở cực dương (KB, loại ECK100B, 61 A); cực âm đi qua cầu chì thẳng vào bo lực. **Phiên hệ thống xác nhận 13/12/2026: giữ một cực** (phương án B của O-11 đã duyệt). Hệ quả họ nêu: một cực chỉ cắt dòng, không tách điện kênh khỏi mạng nổi — bảo trì một kênh vẫn phải dừng và xả cả bus; nhãn và quy trình ghi theo đó. Phiên hệ thống sẽ trình anh Hoài riêng việc có cần cực âm để khoanh vùng lỗi cách điện không; cạnh KB trên nóc kênh còn chỗ cho một ECK100B dự phòng.
- Phía pack: contactor loại 250 A cho hai cực (một ECK100B không đủ 150 A). Kích thước loại này chưa có, mô hình giữ chỗ 90 × 70 × 100.
- Phía pack không có điện trở tiền nạp (O-10: mô-đun tự khớp áp trước khi đóng KP).
- Cầu chì và contactor phía pack nằm trong từng mô-đun (quyết định 2, theo đề xuất).

- **Đường đi trong mô-đun (bản 3):** bo PD nằm phía trước tản nhiệt; lỗ vào từ bus ở gần mô-đun, lỗ ra (VO1, VO2) ở đầu trước của bo. Cáp cuộn cảm → bo PD và bo PD → cầu chì pack vì vậy chạy gần hết chiều sâu mô-đun (ước 0,5–0,8 m mỗi đoạn, 50 mm²). Chưa vẽ đường cáp 3D, chưa kiểm chỗ đi. Phiên phần cứng chấp nhận độ dài này về mạch (chưa mô phỏng), hai cực đi sát nhau. Đoạn cực AC mô-đun → cuộn cảm (qua Hall) mang xung 440 V ở 16 kHz: giữ ngắn, xa dây tín hiệu, bo SD và bo C. Cảm biến dòng pack có vỏ kim loại nối đất; dây về đi cách cảm biến ≥ 30 mm.
- **Cáp bus C21x:** phiên phần cứng xác nhận 1,1–1,2 µH dùng được (mô phỏng ổn định); **không làm ngắn hơn mức ứng với 1 µH**.

- **Phía pack theo định mức 1000 V DC (yêu cầu D-18 của phiên hệ thống, `0-he-thong/04-soat-cheo.md` mục 2.10):** áp cọc pack có thể lên tới áp bus (tối đa 976 V), nên cáp pack, cọc XP, tấm cách điện đỡ cọc, nắp che và đầu nối pack sau này đều chọn theo 1000 V DC, không theo áp pack. Cáp lực trong bảng đã là loại 1,5 kV DC nên đạt. Cọc M10 trên tấm GPO-3 và khoảng cách giữa hai cọc **chưa kiểm** theo 1000 V.
- **Điện trở xả** đổi sang 5,6 kΩ cỡ 300 W (trước 2 kΩ), nay bắt dưới nóc kênh gió trước; hai dây của nó phải xuyên nóc kênh qua ốc siết cáp — ốc này chưa có trong mô hình và chưa có lỗ trên bản vẽ.

## 2. Tiết diện

Chọn sơ bộ **theo trí nhớ về bảng dòng cho phép, chưa tra IEC 60364-5-52 và IEC 61439-1**, chưa tính hệ số nhiệt độ trong tủ và đi chung bó.

| Đoạn | Dòng | Chọn | Ghi chú |
|---|---|---|---|
| Pack trong mô-đun (bo lực, cuộn cảm, cầu chì) | 150 A liên tục | Cáp mềm 50 mm², 1,5 kV DC, 90 °C | Ngắn, có gió |
| Từ mô-đun ra cọc XP và cáp pack ngoài tủ | 150 A | 70 mm² | Dài hơn, đi chung máng; chiều dài ngoài tủ tùy đồ gá |
| Bus một kênh (thanh cái → mô-đun, qua FB và KB) | 61 A | 16 mm² | Hai cáp song song cách tâm 30–40 mm, ≤ 1 m (xem mục 3). Phiên hệ thống chấp nhận 16 mm² với điều kiện tra bảng tải dòng ở nhiệt độ trong tủ — **tôi chưa tra** |
| Thanh cái bus chung | khoảng 240 A ở 200 kW | Đồng 30 × 5 mm | |
| Cầu chì pack → contactor pack → cọc J2 | 150 A | Thanh đồng 25 × 4 mm | Kích thước cọc contactor 250 A chưa có |
| Thứ cấp biến áp → AC→DC | khoảng 80 A | 3 × 35 + PE 16 | Theo hồ sơ AC→DC |
| PE mô-đun → thanh PE tủ | — | 16 mm² | |
| PE tổng | — | 35 mm² tạm | Chưa tính theo cáp nguồn tổng |

**Điểm yếu:** cáp 50 mm² cho 150 A trong khoang khoảng 50 °C là sát theo trí nhớ của tôi; kỹ sư điện cần tra bảng và có thể phải lên 70 mm². Cáp 70 mm² cần bán kính uốn lớn (ước trên 100 mm), chưa kiểm trong mô hình.

**Cầu chì:** phiên phần cứng đề xuất cầu chì pack 250 A (dài 129 mm, lỗ bắt cách 106 mm) và cầu chì bus 100 A chưa chọn mã. Họ cũng ghi loại này chỉ có định mức DC khi hằng số thời gian mạch ≤ 1 ms, trong khi mạch có cuộn cảm — **khả năng cắt chưa được chứng minh**. Mô hình 3D giữ chỗ 40 × 150 × 40 cho mỗi cầu chì, cách nhau 30 mm.

## 3. Cầu chì nhánh ở thanh cái bus

Tôi không đặt cầu chì riêng ở ngăn bus vì mỗi nhánh đã có cầu chì trong mô-đun ở đầu kia (F5/F6 trong AC→DC, FB+/FB− trong DC→DC). Hệ quả: đoạn cáp 16 mm² từ thanh cái tới mô-đun (dưới 1 m) không có cầu chì phía thanh cái; nếu chạm chập ngay trên đoạn này thì chỉ còn cầu chì của các mô-đun khác cắt. 

**Phiên hệ thống trả lời 13/12/2026: không yêu cầu cầu chì nhánh, với điều kiện** (là đề xuất của phiên hệ thống, chưa có kỹ sư duyệt):
- đoạn cáp từ thanh cái tới mô-đun ≤ 1 m;
- mỗi cực một cáp riêng, cách điện kép hoặc đi trong ống/máng cách điện; hai cực không bó chung, không tì vào cạnh kim loại;
- đầu cốt có chụp.

Còn hở, thuộc phiên phần cứng: kiểm năng lượng I²t mà cầu chì của các mô-đun khác cho đi qua cộng lại có nhỏ hơn sức chịu ngắn mạch của cáp 16 mm² không (phiên hệ thống ước cáp chịu 3–5 triệu A²s, tính tay). Không đạt thì phải thêm cầu chì nhánh hoặc tăng tiết diện; vì vậy thanh cái bus để sẵn lỗ chờ: GD-07 có 2 lỗ Ø6,6 cách mỗi lỗ nhánh 40 mm (bước tạm, chưa có mã đế cầu chì).

**Cách đi cáp C21x (phân xử của phiên hệ thống 13/12/2026, chờ phiên phần cứng xác nhận dải 0,5–1 µH):** hai cáp đi song song suốt chiều dài, tâm cách tâm 30–40 mm, giữ bằng kẹp cáp cách điện, dài ≤ 1 m (bảng cáp đang để 0,9 m). Mỗi cáp hai lớp cách điện hoặc luồn ống cách điện riêng, không tì cạnh kim loại, đầu cốt có chụp. Phiên hệ thống tính tay điện cảm vòng khoảng 1,1–1,2 µH cho 1 m ở khoảng cách này (hệ số theo trí nhớ, chưa kiểm); đoạn thật ngắn hơn 0,8 m thì phải báo lại. Yêu cầu "không bó chung" trước đó đã được rút.

## 4. Nối đất và mạng nổi

- Mạch lực là mạng nổi (IT): không cực nào nối vỏ. Vỏ mô-đun, tản nhiệt, các sàn, nắp nối về cọc PE M8 mặt sau, từ đó dây 16 mm² về thanh PE của tủ.
- Thanh PE Tủ 2 có 4 cọc M8 để nối đẳng thế vỏ pack và đồ gá.
- **Bộ giám sát cách điện:** theo phiên hệ thống, anh Hoài đã đổi sang board do RB tự thiết kế (`0-he-thong/imd/`), mới ở bước nguyên lý, chưa có kích thước. Tôi giữ chỗ trong ngăn ra pack và thêm cáp C700–C704: DC+ và DC− qua hai cầu chì 1000 V đặt sát thanh cái, hai dây nối vỏ đi riêng tới hai điểm bắt khác nhau, 24 V, CAN, hai cặp tiếp điểm báo về rơ-le an toàn.

## 5. Dây điều khiển

- **Dừng khẩn:** vòng dây cứng 2 kênh. Đầu vào rơ-le an toàn (cáp C530–C536): nút dừng khẩn mặt trước Tủ 1 và Tủ 2, công tắc cửa trước và sau của hai tủ, công tắc cửa khoang biến áp, công tắc nắp che cọc pack, một đầu vào chờ cho bàn thao tác ngoài tủ. Đầu ra: mỗi mô-đun một cáp riêng, hình sao (C51x, C52x). Công tắc nắp mô-đun mắc trong vòng của chính mô-đun đó (W219). Trong mô-đun, tín hiệu này cắt nguồn cuộn hút của KB, KBP, KP+, KP− và khóa xung, không qua phần mềm. Theo quyết định 07/12/2026: gửi Stop rồi mở rơ-le ngay.
- **CAN:** một đường trục 500 kbit/s nối tiếp bộ điều khiển trạm và 8 mô-đun, điện trở 120 Ω ở hai đầu, nhánh rẽ ≤ 0,3 m, đi máng mặt trước tách khỏi cáp lực mặt sau.
- **24 V:** mô-đun DC→DC lấy 24 V từ ngăn điều khiển của tủ (phiên phần cứng đồng ý), mỗi mô-đun một cầu chì riêng. Một kênh cần khoảng 40 W cộng quạt; contactor pack hút 3,6 A lúc đóng — cỡ cầu chì 6 A phải xét lại.
- Rơ-le an toàn, nguồn 24 V, bộ điều khiển trạm: chưa chọn thiết bị, mới để ngăn 4U.

## 6. Đánh số dây và nhãn

| Dải mã | Dùng cho |
|---|---|
| W101–W151 | Cáp lực và đo áp trong mô-đun DC→DC |
| W201–W218 | Cáp tín hiệu trong mô-đun |
| TC1–TC4 | Thanh đồng trong mô-đun |
| C1xn | Biến áp → AC→DC kênh n |
| C2xn | Bus DC (C20n phía AC→DC, C21n phía DC→DC) |
| C3xn | Mô-đun DC→DC → cọc pack kênh n |
| C4xx | PE |
| C5xn | 24 V và dừng khẩn |
| C6xx / C70x / C710 | CAN / giám sát cách điện / đèn báo còn điện áp ở cọc pack |
| TCB1–TCB6 | Thanh cái bus chung |

Mỗi cáp hai nhãn ống co nhiệt in mã ở hai đầu. Cáp lực: đỏ cho cực dương, đen cho cực âm, vàng-xanh cho PE. Cọc pack khắc XPn+ / XPn− trên tấm cách điện. Nắp che thanh cái và nắp cọc pack dán nhãn cảnh báo điện áp và thời gian chờ xả; nhãn đang ghi **"chờ 2 phút"** (điện trở xả đã đổi sang 5,6 kΩ nên số này phải tính lại) — đề xuất của phiên hệ thống, chờ kỹ sư an toàn duyệt. Lý do: rơ-le xả đã đổi sang loại thường đóng nên bình thường tụ xả trong khoảng 1 s kể cả khi mất 24 V (Q2-3), nhưng nhãn ghi theo trường hợp rơ-le xả hỏng, khoảng 81 s theo phiên phần cứng.

**Đèn báo còn điện áp (F-24):** một đèn ở mặt trước mỗi mô-đun, lấy thẳng từ tụ vào (W220); một đèn cho mỗi cặp cọc pack trên mặt trước ngăn ra pack (C710). Đèn sáng trực tiếp từ điện áp, không qua vi điều khiển. Loại đèn và mạch hạn dòng chưa chọn; lỗ lắp đèn chưa vẽ.

## 7. Cổng ra pack

| Phương án | Ưu | Nhược |
|---|---|---|
| **A — cọc bu-lông M10 sau nắp có khóa liên động (đang dùng cho mẫu đầu)** | Rẻ, không phụ thuộc mã giắc, chịu dòng dư | Đấu chậm, phải dùng dụng cụ; an toàn dựa vào nắp và công tắc |
| B — giắc cao áp có chốt liên động | Cắm nhanh, có chân báo đã cắm | Phải chọn mã, giá cao, phải khớp giắc phía pack |
| C — cáp liền từ tủ, giắc chỉ ở đầu pack | Ít mối nối | Hỏng cáp phải mở tủ |

Với phương án A, yêu cầu F-23 (chân liên động của giắc pack) chỉ được đáp ứng một phần: công tắc nắp che báo "nắp đã đóng", không báo "cáp đã bắt chặt ở phía pack". Giắc phía pack là của đồ gá, ngoài phạm vi phiên này.

## 8. Chưa làm, chưa kiểm

1. Chưa có schematic để kiểm chéo; số chân giắc tín hiệu là dự kiến.
2. Bán kính uốn cáp 50 và 70 mm² chưa kiểm trong mô hình — dây chưa vẽ 3D.
3. Chiều dài cáp là ước ±30 %; phải đo khi lắp thử.
4. Khe hở và đường rò ở 880 V giữa các cọc, cầu chì, thanh đồng: chưa tra tiêu chuẩn.
5. Sụt áp và nhiệt trên cáp chưa tính.
