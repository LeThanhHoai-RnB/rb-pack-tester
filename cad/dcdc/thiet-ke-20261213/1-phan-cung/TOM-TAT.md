# TÓM TẮT — phiên `dcdc-phan-cung` (phần cứng điện tầng DC→DC)

Cập nhật 13/12/2026, sau bước 4. Bản thiết kế trên máy cho mạch điện áp cao; **chưa có gì được chế tạo hay đo. Phải được kỹ sư điện tử công suất duyệt trước khi gia công.** Không commit.

## Quyết định của anh Hoài

| Ngày | Quyết định |
|---|---|
| 13/12/2026 | Cấu hình mạch: **phương án B** (hai bộ hạ áp 440 V xếp chồng, điểm giữa riêng). Dòng pack lớn nhất: **150 A** |
| 13/12/2026 | "Duyệt theo đề xuất" cho 7 câu ở `03-ho-so-chon-ma.md`: mô-đun Infineon FF450R12ME7_B11; contactor pack TE ECK250B; KB + nạp mềm bằng ECK100B kho; cầu chì Mersen D100QS250-4; tụ TDK B32778G8107; cảm biến LEM IN 200-S; được tải datasheet chính hãng của các mã này |

## Đang chờ anh Hoài: nguồn cổng cho driver

Nguồn cổng Murata MGJ1 1 W (đã duyệt ở AC→DC) không đủ cho mô-đun FF450 ở 16 kHz: mỗi van cần khoảng 2,1 W. Chi tiết: `04-schematic-layout-bom.md` mục 5.

| Phương án | Được | Mất | Đề xuất |
|---|---|---|---|
| **A** Murata MGJ3T24150505MC (3 W, +15/−5 V, 120 mA) | Đã đọc datasheet; bo driver đã vẽ theo mã này, DRC sạch | Dư công suất chỉ khoảng 9 %; cách điện tăng cường của hãng chỉ tới 250 Vrms, đường rò 7 mm; chưa tra giá và tồn kho | **A**, kèm điều kiện kỹ sư chấp nhận phần cách điện |
| **B** Tra một họ 6 W có cách điện cao hơn (ví dụ Murata MGJ6) | Dư công suất, có thể đạt cách điện tốt hơn | Chưa đọc được datasheet nào; phải vẽ lại bo driver | |
| **C** Giữ MGJ1, hạ tần số đóng cắt xuống dưới 7 kHz | Không đổi mã | Gợn dòng cuộn cảm tăng hơn gấp đôi, phải tính và mô phỏng lại từ bước 2 | |

## Đã làm

| Việc | Kết quả | File |
|---|---|---|
| Bước 1: so sánh cấu hình | 3 phương án; B được chọn | `01-phuong-an-cau-hinh.md` |
| Bước 2: tính toán thiết kế | Cuộn cảm 2 × 230 µH; tụ vào 300 µF và tụ ra 200 µF mỗi nửa; nạp mềm, xả, cầu chì, contactor, đo lường, bảo vệ, cách điện | `02-thong-so-va-tinh-toan.md` |
| Bước 3: mô phỏng | Xác lập, dốc 10 và 1 MW/s, sự cố, cân bằng điểm giữa, ổn định với cáp bus; kiểm chéo một điểm với ngspice (lệch ≤ 3 %). Đã chạy lại với tụ ra 200 µF, kết luận không đổi | `mo-phong/ket-qua.md` (mục 8) |
| Chọn mã linh kiện chính | Đã duyệt; 4 datasheet đã tải và đối chiếu chân, kích thước | `03-ho-so-chon-ma.md`, `tai-lieu-hang/DANH-MUC.csv` |
| Bước 4: schematic | 4 trang, 194 linh kiện; **ERC 0 vi phạm**; tách bo 0 lỗi giao tiếp | `schematic/`, `04-schematic-layout-bom.md` |
| Bước 4: layout | Bo PD 362 × 146, GD-U và GD-L 100 × 74, SD 230 × 104; **DRC 0 vi phạm, 0 chân chưa nối** trên cả 4 bo; file sản xuất nháp | `layout/`, `layout/gia-cong-nhap/` |
| Bước 4: BOM | 76 dòng, có cột trạng thái chọn mã | `bom/bom-dcdc.csv` |
| Giao cho firmware, cơ khí | Bản 2 | `giao-cho-firmware.md`, `giao-cho-co-khi.md` |

Dựng lại tất cả từ đầu: `bash tools/build_all.sh` (khoảng 4 phút).

ERC và DRC sạch chỉ nói sơ đồ nối kín và bo thoả các luật khoảng cách do tôi đặt. Không nói mạch chạy đúng.

## Chưa làm

1. Mô phỏng với thông số mô-đun thật (đã hứa ở `03` mục 3). Mô phỏng vẫn dùng van lý tưởng và cuộn cảm không bão hoà.
2. Thiết kế từ cuộn cảm và bản yêu cầu kỹ thuật để đặt hàng (mới có thông số điện ở `02` mục 3).
3. Chọn mã 10 dòng linh kiện phụ (cầu chì bus, rơ-le xả thường đóng, điện trở nạp/xả/cân bằng, nguồn ±15 V, đầu cốt…).
4. Mô hình 3D, kiểm va chạm.
5. Tính nhiệt bo PD.

## Kết quả mô phỏng: cái gì đạt, cái gì không

Đạt: gợn dòng cuộn cảm ≤ 31 A, đỉnh ≤ 163 A; gợn áp pack ≤ 0,8 V và gợn dòng pack ≤ 0,3 A rms (cáp ≥ 5 µH); bám dốc 10 MW/s và 1 MW/s; dòng về 0 trong 0,08–0,34 ms sau khoá xung; cân bằng điểm giữa khi có vòng cân bằng.

Không đạt hoặc có điều kiện:

1. Hai nửa phải lệch pha 180°; ở 0° có 149 A rms chạy về tụ của AC→DC.
2. Cáp bus tới kênh phải trong khoảng 1–5 µH; từ 10 µH mất ổn định nếu firmware không lọc áp nửa bus.
3. Điểm giữa không tự ổn định: không có vòng cân bằng thì lệch 700 V.
4. Pack sát 800 V không đủ dòng khi bus dưới khoảng 850 V.
5. Ngắn mạch cọc ra: bảo vệ quá dòng không tự cắt.
6. Van chập ở pack áp thấp: đỉnh dòng 340–460 A (cuộn cảm thật sẽ bão hoà nên còn cao hơn), một nửa bus lên 710–870 V; phụ thuộc contactor.

## Điểm còn hở

Mới sau bước 4:

1. **Ba bảo vệ cứng không có** vì dùng lại nguyên bo C: khoá chống ngược cực pack, watchdog cứng, quá áp nửa đầu ra. Hiện chỉ còn firmware. Thêm thì cần bo phụ hoặc sửa bo C.
2. **Cách điện bo driver:** hạ áp ↔ cao áp chỉ 7,9 mm, thấp hơn con số tôi tự ghi ở `02` mục 12 (12,6 hoặc 25 mm); bị chặn bởi vỏ linh kiện cách ly. Nguồn cổng (bảng trên) chưa duyệt và là mắt xích yếu nhất.
3. **Lỗ ép chân phụ mô-đun** vẽ theo ước lượng; chưa đọc tài liệu AN2006-05 của Infineon.
4. Ngưỡng cứng thực tế là ±190 A và 488 V mỗi nửa (của bo C), không phải ±200 A và 480 V như bước 2.
5. Lái cổng +15/−5 V trong khi datasheet mô-đun đo ở ±15 V; điện trở cổng 2,2 Ω là giá trị khởi đầu.
6. Bo PD: bề dày đồng, lớp cách điện giữa các lớp và nhiệt chưa tính; bo dài 362 mm cần trụ nhựa hoặc tách đôi.
7. Nguồn ±15 V của bo C không đủ cho IN 200-S; ADC 12 bit không đạt ±0,2 %; ECK250B hút 3,6 A lúc đóng chưa kiểm với mạch lái cuộn của bo C.
8. Mã đặt hàng đầy đủ của ECK250B chưa đối chiếu (datasheet TE lỗi 403).
9. Chân nguồn cổng MGJ3 suy ra từ bảng chân, chưa đối chiếu sơ đồ ứng dụng.

Từ các bước trước, vẫn còn:

10. **Hiệu suất:** khoảng 96,7 % ở 333 V / 150 A; mục tiêu 98 % chỉ đạt từ khoảng 500 V trở lên.
11. **Contactor:** định mức cắt là tải trở; chưa có căn cứ cho việc cắt dòng sự cố qua cuộn cảm.
12. **Cầu chì aR** không bảo đảm cắt trong vùng 200 A–2,4 kA và chỉ có định mức DC khi hằng số thời gian ≤ 1 ms.
13. Mô phỏng dùng van lý tưởng, không trễ điều khiển; chưa mô phỏng 4 kênh chung bus, AC→DC ngừng nhận khi đang xả, nhiễu đồng pha, pack ngược cực, chế độ CV/CP.
14. Tổn hao bán dẫn nội suy tuyến tính từ datasheet, ±30 %.
15. Xả tụ khi mất 24 V: đã đổi sang rơ-le xả thường đóng (Q2-3), chưa chọn mã. Điện trở xả đổi sang 5,6 kΩ cỡ 300 W để chịu liên tục 138–170 W khi KB dính mà bus còn điện; xả xuống 60 V mất khoảng 3,8–4,1 s (tính tay).
16. Độ chính xác đo áp ±0,1 % sát biên; chưa có bảng sai số đầy đủ.
17. Khoảng cách cách điện ghi theo trí nhớ về IEC 60664-1 / 62477-1, chưa đối chiếu bản tiêu chuẩn.
18. Pack sát 800 V: theo Q2-1 sẽ giảm công suất ở pack cao; ngưỡng (ước 770 V) tôi chưa tính.
19. Đo áp có dấu ở phía bộ biến đổi (D-05) chưa có; chỉ phía pack của contactor đo có dấu.
20. **Giám sát cách điện:** khi khoá xung, lỗi cách điện phía pack nằm sau khoảng 1,06 MΩ nhìn từ bus, nên board giám sát đấu ở bus không thấy được (`04` mục 10.2). Schematic không có tụ Y; điện dung ký sinh xuống vỏ chưa tính.
21. **Bỏ cầu chì nhánh ở thanh cái:** chưa kiểm được I²t qua cáp 16 mm² vì thiếu đường cong cầu chì (`04` mục 10.3).
22. **Cáp bus ngắn hơn 1 µH:** vẫn ổn định, nhưng dòng gợn sang tụ AC→DC tăng (0,5 µH: tới 18 A rms mỗi kênh); cần phiên AC→DC xác nhận mức cho phép (`04` mục 10.4).
23. **Tụ vào lệch dung sai:** nạp mềm chia áp theo điện dung; lệch ±10 % ngược chiều thì ở bus 920 V một nửa lên 506 V, vượt ngưỡng 488 V. Cần ghép cặp tụ lúc lắp (≤ 1 %) và mua cấp ±5 % (`04` mục 11, X-2).
24. **Pack tự ngắt lúc sạc:** áp cọc pack có thể lên tới áp bus; đầu nối và cáp pack phải theo 1000 V. Chặn nhanh bằng bộ so sánh trong MCU là đề xuất, firmware chưa đối chiếu (`04` mục 11, X-3).
25. **Khoá liên động đầu nối pack:** bo C không còn chân; đề xuất mắc nối tiếp vào nguồn cuộn hút, chưa vẽ.

Trả lời từng mục soát chéo P-1…P-13 của phiên hệ thống: `04-schematic-layout-bom.md` mục 9. Ba việc kiểm thêm: mục 10. Trả lời X-1…X-6: mục 11.

## Lưu ý cho phiên A9 khi commit

- Thư mục này có `.gitignore` riêng: **không đưa lên repo** PDF datasheet của hãng, bản trích văn bản `ds.txt`, và `tools/freerouting/` (64 MB). AC→DC cũng không theo dõi các file đó.
- `tools/kisch.py`, `pcblib.py`, `tach_bo.py`, `svg2png.py`, `check_netlist.py`, `miniplot.py`, `tai_datasheet.py` là bản sao từ `cad/acdc-pfc/thiet-ke-20261212/tools/`, có sửa đường dẫn và thêm footprint nguồn cổng. Tôi không sửa gì trong `cad/acdc-pfc/`.
- Việc nên báo phiên AC→DC (tôi không kiểm, không sửa): bo S của AC→DC dùng AMC1411 (ngõ vào một cực 0–2 V) cho ba kênh áp lưới xoay chiều. Nên có người xem lại kênh đó xử lý nửa chu kỳ âm thế nào.
