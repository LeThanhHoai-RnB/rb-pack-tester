# Tóm tắt firmware DC→DC

Ngày 13/12/2026, bản 2 (sau soát chéo lượt 2). Bộ điều khiển một kênh DC→DC hai chiều không cách ly (bus 880 V ↔ pack 50–800 V, **±150 A**, 50 kW), mạch hai bộ hạ áp xếp chồng, STM32G474.

## 1. Đã có gì

| Hạng mục | Tình trạng |
|---|---|
| Lõi điều khiển + bảo vệ + máy trạng thái + CAN (`src/core/`) | viết xong, chạy trên mô hình |
| Lớp phần cứng STM32G474 (`src/hal_stm32g474/`) | viết xong, **chỉ biên dịch thử**; chân theo bản giao phần cứng bản 1 + bo C của AC→DC, vài chân còn tạm |
| Biên dịch cho máy tính (`zig cc -Wall -Wextra`) | 0 cảnh báo |
| Biên dịch cho Cortex-M4F (`arm-none-eabi-gcc 14.2 -Wall -Wextra -Wdouble-promotion`) | 0 cảnh báo, mã 25,8 kB |
| Bảng CAN + DBC 4 kênh (`can/`) | sinh tự động từ một bảng; **đề xuất, chờ duyệt** |
| Mô hình mạch + trạm giả + AC→DC giả (`test/host_sim.c`, `test/dcd_host.py`) | tụ vào 300 µF, tụ ra 200 µF mỗi nửa, cuộn cảm 230 µH giảm còn 160 µH ở 200 A, điện trở cân bằng 100 kΩ, mạch cứng 200 A / 488 V / 440 V |
| Chạy lại toàn bộ | `python test/run_all.py` (~1 phút), kết quả ở `test/ket-qua/`, bảng tổng `TONG-HOP.md` |

Nhánh n nhánh song song (PAR) **không được chọn**: mã còn trong nguồn nhưng không chỉnh, không test.

## 2. Kết quả test (mô phỏng)

| Bộ test | Kết quả | Nội dung |
|---|---|---|
| `test_pwm` | 3 / 3 | độ rộng xung → giá trị so sánh HRTIM, hai bộ lệch 180°, giá trị biên |
| `test_can` | 5 / 5 | ID không trùng AC→DC, nội dung + chu kỳ khung, giải mã lệnh, địa chỉ, AliveCounter |
| `test_seq` | 22 / 22 | khởi động / dừng, hai kiểu tiền nạp, **từng bảo vệ** ở ±150 A (bảng ở `02-bao-ve.md`) |
| `run_closed_loop` | 11 / 11 | bảng dưới |
| `run_bus4` | 5 / 5 | 4 kênh chung một bus (bus = mô hình hành vi) |
| `run_with_acdc` (2 kịch bản) | đạt | **ghép với firmware AC→DC thật**, 1 kênh + 1 mô-đun |

Số chính của vòng kín:

| Mục | Kết quả | Yêu cầu |
|---|---|---|
| Sai số dòng xác lập, 24 điểm (100–760 V, ±10 / ±150 A, trần 50 kW) | ≤ 0,04 A | sai số điều khiển; chưa tính sai số cảm biến |
| 150 A ở pack 100 / 200 / 320 V | đạt cả sạc và xả; đỉnh cuộn cảm 160–169 A | mạch cứng 200 A |
| Gợn dòng pack (0,1 Ω + 5 µH), tụ ra 200 µF | 0,41 A hiệu dụng | ≤ 1 % thang đo (O-06) |
| Bước 0 → 150 A ở 320 V | 10–90 %: 5,0 ms, vọt 0,4 % | — |
| Đảo chiều +150 → −150 A ở 320 V | 10,2 ms, vọt 0,5 %, lệch điểm giữa ≤ 6 V | — |
| Dốc công suất lớn nhất (cửa sổ 2 ms) | 7,7–9,0 MW/s | ≤ 10 MW/s (D-07) |
| Nhận `FfLost` → hạ dốc | sau 1 ms; chạy 0,84 MW/s | ≤ 20 ms, 1 MW/s (C-08) |
| Mất bản tin Diag của AC→DC → hạ dốc | sau 251 ms | 300 ms (D-08) |
| 2 / 4 mô-đun Ready | dốc 5,0 MW/s | Q2-5 |
| CV, nội trở pack 0,02 / 0,1 / 0,5 Ω | đúng áp đặt, vượt ≤ 0,2 V | — |
| CP ±30…40 kW | lệch ≤ 0,01 kW | — |
| Áp bus 949 V và 791 V | không cắt, dòng bóp về 0 | D-01 |
| Lệch điểm giữa 30 V | về < 5 V sau 2–8 ms (sạc), tới 20 ms (xả 62 A / 760 V), 34 ms (8 A) | — |
| Cáp 1–50 µH, pack 0,02–0,5 Ω, bước 0 → 120 A | ổn định, vọt ≤ 2,3 % | N9 |
| Pack 760–795 V, bus 845–880 V, đặt 150 A | chạy 65 / 64 / 46 / 0 A, độ rộng xung không chạm trần, không lỗi | Q2-1 |

**4 kênh chung bus** (mô hình hành vi của bus): 4 kênh cùng lên 150 A (kẹp 50 kW, tổng ~177 kW) và cùng đảo chiều: bus 864–895 V; 2 sạc + 2 xả: bus 878–881 V; một kênh khoá xung tức thì: 3 kênh còn lại vẫn chạy.

**Ghép với firmware AC→DC thật** (1 mô-đun 50 kW, pack 480 V): nạp mềm → nối pack → +50 kW → −50 kW → +50 kW → khoá xung tức thì. Áp bus suốt quá trình 856–898 V; AC→DC vẫn RUN, không lỗi ở cả hai chiều (`test/ket-qua/run_with_acdc_STK*.txt`).

## 3. Tham số chính (`src/core/dcd_params.c`, 155 tham số)

| Nhóm | Giá trị |
|---|---|
| Định mức | 150 A, 50 kW, dòng mỗi cuộn cảm ≤ 162 A, độ rộng xung 0,055–0,95 |
| Vòng dòng (đã nối pack / KP mở) | kp 0,8 / 1,7 V/A; ki 1000 / 2100 V/(A·s) |
| Khâu áp (CV) | kp 1,0 A/V; ki 1000 A/(V·s); áp pack lọc 0,3 ms trước khâu này |
| Dốc công suất | 10 MW/s × Ready/4; 1 MW/s khi FfLost; hệ số dự trữ 0,75 |
| Cân bằng điểm giữa | k_np 1,5; k_os 0,40 A/V; lọc áp bus chung 1 ms, phần lệch hai nửa lấy tức thời |
| Bóp theo áp bus | sạc 830 → 800 V; xả 925 → 945 V; dự trữ áp 35 → 5 V |
| Bảo vệ | xem `02-bao-ve.md` |

## 4. Trả lời soát chéo lượt 2

| Mục | Đã làm | Kiểm bằng |
|---|---|---|
| W-1 | Định mức 150 A; quá dòng 175 / 185 A; IL1…IL4 trên CAN đổi sang 2 A / bước (±254 A) | 24 điểm xác lập, E-STOP / ngắn mạch / lỗi ở ±150 A |
| W-2 | Sau khi khoá xung đo lại; chênh > 4 V thì khớp lại, không đóng KP+ | đóng lúc chênh 0,1 V |
| W-3 | Chỉ xả tụ vào khi KB + KBP đã có lệnh mở 20 ms và tiếp điểm phụ báo mở; áp không giảm sau 100 ms → ngắt xả + WELD | 0 ms chồng lấn; KB dính: điện trở xả gánh bus 99 ms |
| W-4 | Lỗi không khẩn cấp hạ dòng theo dốc rồi mới khoá; danh sách hai nhóm ở `02-bao-ve.md` mục 2 | dòng lúc khoá ≤ 0,8 A, dốc ≤ 7,7 MW/s |
| W-5 | PAR ghi rõ không dùng; bỏ khỏi `run_all.py` | — |
| W-7 | Dòng đo vượt Lim + 5 A + 5 % trong 20 ms → OUT_OC | 21 ms |
| W-8 | Thêm I_NOT_OFF (F-03), INTERLOCK (F-23), cảnh báo SHARE_MISMATCH (F-25); lỗi dính tiếp điểm cấm chạy lại (F-10) | 3 test mới + test Lockout |
| W-9 | Lệch nửa bus 30 V / 20 ms khi có dòng; quá áp nửa bus mềm 484 V (cứng 488 V, hệ thống chốt); lọc áp bus 1 ms | xem ghi chú dưới |
| Q2-1 | Bóp dòng sạc theo dự trữ áp, độ rộng xung không chạm trần | 4 điểm pack cao |
| Q2-3 | Ngõ ra xả tụ vào đảo chiều ở lớp phần cứng (rơ-le thường đóng); STANDBY cũng cho xả | — |
| Q2-4 | Đế > 75 °C: giảm dòng theo dốc; mất quạt: cảnh báo + giảm còn 50 % (số tạm) | 150 → 75 A, không lỗi |
| Q2-5 | Giữ dốc × Ready / 4 | 2 / 4 Ready: 5,0 MW/s |
| D-17 | Hai nửa bus lệch > 15 V thì không nối pack (cảnh báo START_INHIBIT) | tụ lệch ±5 %: lệch 40 V, tự nối sau 33 s |
| X-5 | Điện trở xả 5,6 kΩ: thời gian chờ xả 5,5 s; phép thử dính KB giữ 100 ms / 3 % | mô hình chỉ có tụ vào: 2,2 s |
| X-3 / F-27 | Bộ so sánh trong chip trên Vo1 (PA1 → COMP1) và Vo2 (PA7 → COMP2), ngưỡng từ DAC3 theo VMax của trạm, khoá xung qua lỗi HRTIM FLT4 / FLT6 (`hal_comp.c`). Đối chiếu DS12288 Rev 6 + header của ST: chân, mã chọn ngõ vào, bảng nguồn lỗi đều khớp. **COMP2 không vào thẳng FLT1 được** (FLT1 đang là chân PA12 của chốt cứng) nên đi qua sự kiện ngoài EEV6 → FLT6. Chưa kiểm: dùng chung một chân cho ADC và bộ so sánh (tài liệu ST không nói rõ; diễn đàn ST báo chạy được, có cảnh báo nhiễu lúc ADC lấy mẫu); bảng RM0440 mới đọc qua bản sao của bên thứ ba | chỉ biên dịch; mô hình: 509 → 496 V, ở 760 V không đổi |
| X-6 | Khoá liên động qua tiếp điểm phụ: contactor pack nhả ngoài lệnh → INTERLOCK sau 2 ms | rút đầu nối ở ±150 A |

Ba chỗ làm **khác** đề nghị — phiên hệ thống đã phân xử (mục 2.9 của `0-he-thong/04-soat-cheo.md`): hai chỗ đầu tạm chấp nhận, chờ phần cứng chạy lại mô phỏng ổn định; chỗ thứ ba đồng ý, ghi là ngoại lệ của D-07:
- **W-9, lọc 1 ms:** chỉ lọc phần **chung** (tổng hai nửa bus). Lọc cả phần lệch giữa hai nửa thì vòng cân bằng điểm giữa dao động khi xả ở pack ~750 V (thấy trong mô phỏng 4 kênh: lệch tới 70 V rồi mạch cứng cắt).
- **W-9, ngưỡng 30 V:** chỉ áp khi đang có dòng. Khi không có dòng dùng 60 V, vì tụ vào lệch dung sai ±5 % đã cho lệch 47 V sau nạp mềm (xem `02-bao-ve.md` mục 7).
- **W-4, cảm biến:** chỉ hỏng cảm biến nhiệt mới hạ dốc; hỏng đo dòng / áp vẫn khoá ngay.

## 5. Đề nghị gửi phiên phần cứng

Bảng đầy đủ ở `02-bao-ve.md` mục 7. Tóm tắt: (1) pack tự ngắt ở 760 V (F-27) → firmware đã thêm phát hiện, áp ra còn 831 V (trước 861 V), vẫn cần mạch cứng; (2) hai nửa bus lệch 47 V khi tụ lệch 5 %, điện trở cân bằng 100 kΩ quá yếu; (3) D-01 cách ngưỡng mềm nửa bus 9 V (mạch cứng chốt 488 V); (4) đỉnh gợn 169 A so với mạch cứng 200 A; (5) rơ-le xả thường đóng + KB dính + mất 24 V; (6) chưa có đường xả tụ ra, chân khoá liên động, chân watchdog ngoài; NTC thứ ba chỉ nối được vào ADC3.

## 6. Rủi ro còn lại và việc chưa làm

**Chưa chạy trên chip — toàn bộ.** Cụ thể:
- Lớp phần cứng mới chỉ biên dịch; từng bit thanh ghi phải đối chiếu RM0440; thiếu file khởi động, linker script; chưa liên kết thành file nạp.
- Thời gian chạy ngắt 32 kHz trên chip chưa đo (ngân sách 31 µs).
- Hệ số đo, offset, hiệu chuẩn: giả định; chưa có quy trình hiệu chuẩn và chưa lưu vào flash.
- `ParReq` / `ParRsp` (đọc / ghi tham số qua CAN) và lưu tham số: **chưa làm**.
- Q3-2 (khoá xung quá 5 s thì mở contactor pack) và Q3-3 (định mức 150 A liên tục theo nhiệt): chờ anh Hoài quyết, **chưa làm**.
- Cờ cấm chạy lại (`Lockout`) hiện mất khi tắt nguồn điều khiển; chưa lưu vào flash.

**Giới hạn của mô phỏng:**
- Cuộn cảm bão hoà tuyến tính theo dòng (230 → 160 µH); không có tổn hao, ký sinh, nhiễu đóng cắt; pack là nguồn áp + R + L.
- 4 kênh cùng E-STOP ở ~170 kW chỉ chạy với mô hình hành vi của bus — **chưa đủ để kết luận** (H2).
- Ghép song song vào một pack: mới thử logic (hai pack riêng trong mô hình).
- Độ lợi cân bằng điểm giữa, bù thời gian chết, hệ số dự trữ dốc 0,75 chỉnh theo mô hình; phải chỉnh lại trên mạch thật.
- Ca sát biên nhất: xả 60 A ở pack 780 V, điểm giữa còn gợn ~12 V (các điểm khác ≤ 7 V).
