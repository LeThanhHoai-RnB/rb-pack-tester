# 01 — Phương án cấu hình mạch tầng DC→DC (bước 1)

Bản trình duyệt 13/12/2026, phiên `dcdc-phan-cung`. **Chờ anh Hoài chọn** (bảng ở mục 1). Thiết kế mới của Red-Blue, chưa có gì được chế tạo hay đo. **Mạch điện áp cao: phải được kỹ sư điện tử công suất duyệt trước khi gia công.**

Số trong tài liệu này là tính tay bằng công thức xác lập lý tưởng (`mo-phong/b1_so_sanh_cau_hinh.py`, kết quả ở `mo-phong/b1_so_sanh_cau_hinh.txt`). Chưa mô phỏng đóng cắt. Thông số bán dẫn của các mô-đun chưa chọn là **giả định**, ghi rõ ở mục 5.

> **Quyết định 13/12/2026 — anh Hoài: "Chọn B, dòng 150 A".** Câu 3 (mô-đun) trình lại kèm mã cụ thể ở `03-ho-so-chon-ma.md`. Phần dưới giữ nguyên như lúc trình.

## 1. Bảng xin quyết định

| # | Việc cần chọn | Phương án | Đề xuất |
|---|---|---|---|
| 1 | Cấu hình mạch | **A** 2 mức, 3 nhánh xen kẽ, van 1700 V · **B** hai bộ hạ áp 440 V xếp chồng, mỗi bộ nằm trên một nửa bus, van 1200 V · **C** 3 mức tụ bay, van 1200 V SiC | **B** |
| 2 | Dòng pack lớn nhất mỗi kênh (số này của phiên hệ thống, nhưng quyết định phần cứng) | **100 A** (vừa một contactor ECK100B, 2 mô-đun Vincotech) · **150 A** (contactor phải mắc đôi hoặc đổi loại; 4 mô-đun Vincotech hoặc đổi mô-đun) | **Chờ `00-yeu-cau-dcdc.md`**; tôi tính tiếp cho 150 A và ghi rõ phần nào đổi nếu là 100 A |
| 3 | Mô-đun bán dẫn cho phương án B (hỏi lại kèm mã cụ thể trước khi chọn mã) | **B1** dùng lại mô-đun NPC Vincotech của AC→DC · **B2** mô-đun nửa cầu 1200 V thông dụng (mã mới) | **B1 nếu dòng kênh ≤ 100 A; B2 nếu 150 A** |

## 2. Giả định tạm

Lúc viết, `0-he-thong/00-yeu-cau-dcdc.md` chưa có. Sẽ đối chiếu lại khi file xuất hiện.

| Giả định | Giá trị tạm | Căn cứ |
|---|---|---|
| Công suất mỗi kênh | 50 kW, hai chiều | Khớp 4 mô-đun AC→DC 50 kW; chưa ai chốt |
| Dòng pack lớn nhất | ±150 A | Khung cũ `hardware/HW-02-dcdc.md`; chưa chốt. Phiên cơ khí cũng đang dùng số này |
| Dải áp pack | 50–800 V | "Dưới 800 V" là anh Hoài chốt; mức dưới 50 V là tôi đặt để tính |
| Bus | 880 V danh định, 840–920 V quá độ, quá áp mềm 950 V, cứng 976 V | `00-yeu-cau.md` của AC→DC |
| Điểm giữa bus | Các mô-đun AC→DC **không** nối chung điểm giữa; tầng DC→DC chỉ lấy DC+ và DC− | Anh Hoài chốt 13/12 (`02`, mục 4 của AC→DC) |

Hai hệ quả áp cho mọi phương án:

- Van 1200 V **không** dùng được cho mạch 2 mức: ngưỡng quá áp cứng 976 V cộng xung vọt khi cắt là hết dự trữ. Mạch 2 mức phải dùng van 1700 V.
- Phương án nào cần điểm giữa thì phải có **giàn tụ chia đôi riêng** trong tầng DC→DC và tự giữ cân bằng, không dựa vào AC→DC.

## 3. Ba phương án

```
A. 2 mức, 3 nhánh xen kẽ             B. Hai bộ hạ áp xếp chồng            C. 3 mức tụ bay
DC+ ─┬───┬───┬──                     DC+ ─┬──────── S1 ─┬─ LA ──── pack+    DC+ ── S1 ─┬─ S2 ─┬─ L ── pack+
     S   S   S   (1700 V)                 Cu        S2 ─┘      ┴ Co1                  │      │
     ├L1 ├L2 ├L3 ──── pack+          M ───┼─────────┴────────── M (điểm giữa      Cfly    │
     S   S   S                            Cl        S3 ─┐      ┬ Co2   riêng)          │      │
DC− ─┴───┴───┴─────── pack−          DC− ─┴──────── S4 ─┴─ LB ──── pack−    DC− ── S4 ─┴─ S3 ─┘──── pack−
```

- **A.** Ba nửa cầu 1700 V song song, lệch pha 120°, mỗi nhánh một cuộn cảm. Cực âm pack là DC−.
- **B.** Nửa bus trên (DC+ → M) cấp một bộ hạ áp, nửa dưới (M → DC−) cấp bộ thứ hai; pack nối giữa hai đầu ra, tức điện áp pack = tổng hai bộ. Tụ ra tách đôi về M nên mỗi bộ là một mạch hạ áp 440 V độc lập. Pack nằm đối xứng quanh M. Lệch độ rộng xung giữa hai bộ là tay chỉnh cân bằng điểm giữa.
- **C.** Bốn van nối tiếp, tụ bay giữ 440 V. Cuộn cảm thấy bước áp 440 V ở tần số gấp đôi. Cực âm pack là DC−, không cần điểm giữa.

Đã loại, không trình: 2 mức IGBT 1700 V (tổn hao đóng cắt ở 880 V buộc hạ tần số xuống vài kHz, cuộn cảm rất lớn); một nhánh NPC lấy pack so với DC− (rút dòng một chiều khỏi một nửa bus, không cân bằng được).

## 4. So sánh bằng số (50 kW, ±150 A, pack 50–800 V)

| Tiêu chí | A: 2 mức × 3, SiC 1700 V | B: xếp chồng 2 × 440 V, 1200 V | C: tụ bay, SiC 1200 V |
|---|---|---|---|
| Tần số giả định | 20 kHz mỗi nhánh | 16 kHz (như AC→DC) | 32 kHz mỗi van (cuộn cảm thấy 64 kHz) |
| Điện áp mỗi van phải chịu | 880 V (976 V lúc quá áp) | 440 V (488 V) | 440 V (488 V) khi tụ bay cân bằng |
| Cuộn cảm | 3 × 550 µH, đỉnh 60 A | 2 × 230 µH, đỉnh 165 A (hoặc 4 × 460 µH, đỉnh 83 A nếu mỗi nửa 2 nhánh) | 1 × 150 µH, đỉnh 156 A |
| Năng lượng từ (đại diện kích thước cuộn cảm) | 3,0 J | 6,3 J | 1,8 J |
| Gợn dòng cuộn cảm xấu nhất (đỉnh–đỉnh) | 20 A mỗi nhánh; tổng 6,7 A | 30 A mỗi cuộn, trước tụ ra | 11,5 A |
| Gợn dòng vào pack | Nhỏ sau tụ ra; chưa tính | Nhỏ sau tụ ra; chưa tính | Nhỏ sau tụ ra; chưa tính |
| Dòng gợn tụ đầu vào (rms, xấu nhất) | 25 A | 73 A mỗi nửa (38 A nếu mỗi nửa 2 nhánh) | 73 A, cộng tụ bay tới 130 A |
| Tổn hao bán dẫn ở 150 A (**giả định**) | ~450 W | ~1,1–1,3 kW (IGBT) | ~600 W |
| Tổn hao bán dẫn ở 800 V / 62,5 A (**giả định**) | ~160 W | ~410–440 W | ~170 W |
| Điểm giữa bus | Không dùng | Dùng điểm giữa **riêng**; tự cân bằng bằng lệch độ rộng xung, không ảnh hưởng điểm giữa của AC→DC | Không dùng |
| Thế cực âm pack | = DC− (4 pack chung cực âm) | Pack đối xứng quanh M; 4 pack **không** chung cực nào | = DC− |
| Số Hall dòng / kênh PWM | 3 / 6 | 2 / 4 với B2; 2 / 8 hoặc 4 / 16 với B1 | 1 / 4 |
| Độ khó điều khiển | Thấp: 3 vòng dòng giống nhau | Vừa: 2 vòng dòng + 1 vòng cân bằng điểm giữa | Cao: phải giữ áp tụ bay, phải nạp tụ bay trước khi chạy |
| Dùng lại từ AC→DC | Driver UCC21750, Hall, MCU. Mô-đun, nguồn cổng (SiC 1700 V thường cần áp cổng khác +15/−5 V — chưa kiểm), cách điện driver ở 880 V: làm mới | B1: mô-đun, bo driver G, bo đo áp S, bo điều khiển C, Hall, tụ — gần như nguyên. B2: như B1 trừ mô-đun và bo lực | Driver IC, Hall, MCU. Mô-đun và bo lực làm mới; nguồn cổng cần kiểm |
| Rủi ro chính | Mô-đun SiC 1700 V đắt, ít nguồn; dv/dt lớn ở 880 V | Tụ đầu vào chịu gợn lớn; 2 cuộn cảm dòng lớn; nhiều mô-đun nếu B1 ở 150 A | Tụ bay lệch áp làm một van chịu gần cả bus; khởi động và sự cố khó |

## 5. Giải thích và độ tin của số liệu

- Gợn dòng, dòng gợn tụ, năng lượng từ: công thức xác lập lý tưởng, tin được trong khoảng vài phần trăm; trị số cuộn cảm là tôi chọn để gợn khoảng 20–40 % dòng nhánh, chưa tối ưu.
- Tổn hao B1: dùng số mô-đun Vincotech 30-FT12NIA200H7 trong `BOM-TONG.csv` của AC→DC (Vce(sat) 1,78 V ở 200 A; Eon 7,3 + Eoff 8,2 mJ ở 600 V / 200 A; Rth 0,35 K/W). Cách tách điện áp ngưỡng/điện trở và tổn hao phục hồi diode là giả định của tôi.
- Tổn hao A, B2, C: thông số mô-đun **theo trí nhớ về cỡ linh kiện điển hình, chưa tra datasheet** — chỉ dùng để xếp hạng, không dùng để chốt tản nhiệt.
- B1 có hai linh kiện nối tiếp luôn dẫn (bản chất mô-đun NPC) nên tổn hao dẫn cao. Van trong dẫn 100 % thời gian: ở 150 A qua một mô-đun nó tỏa ~234 W, chênh nhiệt mối nối–tản nhiệt ~82 K → **không đạt**; chia hai mô-đun mỗi nửa (75 A) còn ~32 K → đạt. Ở 100 A qua một mô-đun: ~134 W, ~47 K → đạt nếu tản nhiệt ≤ 80 °C. Vì vậy B1 cần 4 mô-đun ở 150 A, 2 mô-đun ở 100 A.
- Contactor ECK100B trong hồ sơ AC→DC ghi 100 A ở 85 °C. Dòng kênh 150 A vượt mức này (câu 2 ở bảng mục 1).

## 6. Đề xuất: phương án B

Lý do:

1. **Dùng van 1200 V và toàn bộ chuỗi linh kiện đã duyệt.** Với B1, một kênh DC→DC là bo lực kiểu P1 rút gọn + bo driver G + bo đo S + bo điều khiển C của AC→DC, đổi firmware. Bo C có 12 kênh PWM, 4 kênh dòng, 6 kênh áp (theo `so-do-chan-mcu.csv` của AC→DC): đủ cho B1 tới 3 mô-đun; 4 mô-đun thì thiếu 4 kênh PWM, phải ghép đôi tín hiệu hoặc sửa bo.
2. **Không đụng quyết định "không nối chung điểm giữa".** Điểm giữa của DC→DC là riêng, tự cân bằng; khi dòng pack bằng 0 thì không có gì kéo lệch ngoài dòng rò (điện trở cân bằng lo).
3. **Điều khiển vừa sức.** Hai mạch hạ áp 440 V độc lập, mô hình đơn giản; vòng cân bằng điểm giữa giống việc phiên firmware AC→DC đã làm.
4. A tốt nhất về tổn hao và gợn nhưng phụ thuộc mô-đun SiC 1700 V (mã mới, đắt, nguồn cổng và cách điện driver phải thiết kế lại). C gọn nhất nhưng khó điều khiển nhất và kiểu hỏng tụ bay nguy hiểm cho van.

Cái giá của B, cần anh biết trước:

- Tổn hao bán dẫn cao hơn A/C khoảng 0,7 kW ở 150 A (hiệu suất bán dẫn ~97,5 % ở điểm xấu nhất 333 V / 150 A, ~99 % ở 800 V).
- Hai cuộn cảm dòng lớn, tổng năng lượng từ gấp đôi A: nặng và đắt hơn.
- Tụ đầu vào của DC→DC phải chịu tới 73 A rms mỗi nửa: cần giàn tụ film riêng, không dựa vào tụ hóa của AC→DC (vốn đã sát giới hạn).
- 4 pack không chung cực âm: mỗi pack nằm đối xứng quanh điểm giữa của kênh mình. Về an toàn không đổi (vẫn là một mạng nổi chung), nhưng mạch đo và bộ giám sát cách điện phải tính theo điều này — báo phiên hệ thống.
- Cả hai cực pack đều có cuộn cảm và đều đóng cắt: cầu chì và contactor phải ở cả hai cực (việc này đằng nào cũng nên làm).

## 7. Việc làm tiếp sau khi anh chọn

Bước 2 (`02-thong-so-va-tinh-toan.md`) cho phương án được chọn, rồi mô phỏng đóng cắt (bước 3). Trước khi chọn mã mô-đun, cuộn cảm, tụ film, cầu chì, tôi trình bảng mã riêng.
