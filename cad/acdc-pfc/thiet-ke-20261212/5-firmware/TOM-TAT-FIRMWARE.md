# Tóm tắt firmware bo C – mô-đun AC→DC 3 mức NPC 50 kW

Cập nhật: 12/12/2026. Đây là **bản để kỹ sư xem xét, chưa phải bản nạp chip**.

## 1. Trạng thái hiện tại (đọc trước)

| Hạng mục | Trạng thái |
|---|---|
| Mã thuật toán C (`src/core`, 16 file) | **Đã biên dịch và chạy trên máy tính** (zig cc 0.17.1, `-Wall -Wextra`, 0 cảnh báo). Chạy vòng kín với mô hình mạch lực: khớp bảng mô phỏng (mục 3). |
| Test đơn vị | **55 / 55 đạt**: PWM 4, CAN 6, trình tự 19, bảo vệ 26. Kết quả từng test: `test/ket-qua/test_*.txt`. |
| Mã phần cứng STM32G474 (`src/hal_stm32g474`, 8 file) | Biên dịch được cho Cortex-M4F với header chính thức của ST (arm-none-eabi-gcc 14.2: 15 / 15 file, 0 cảnh báo; mã 17,8 kB, RAM 2,1 kB so với 512 kB / 128 kB của chip). **Chưa chạy trên chip, chưa liên kết thành file nạp**; giá trị ghi vào thanh ghi viết theo trí nhớ về RM0440, chưa đối chiếu CubeMX. |
| CAN | `can/rb_acdc.dbc` (36 bản tin = 9 × 4 mô-đun, 264 tín hiệu), `can/bang-ban-tin.md`. Test xác nhận firmware phát/nhận đúng theo chính bảng sinh ra DBC. |
| Chống tách đảo | Thử trên mô hình với mức mặc định 14 A/Hz, ±30 A (anh Hoài chốt 13/12/2026): cắt sau 114 ms với tải RLC hệ số phẩm chất 1 và 132 ms với hệ số 2,5 (mục 6). Chưa thử nhiều mô-đun song song, chưa thử theo IEC 62116. |

Mọi kết quả là trên **mô hình**, chưa có gì chạy trên phần cứng.

## 2. Cấu trúc

```
5-firmware/
  src/core/            thuật toán C thuần, không phụ thuộc phần cứng (chạy được trên máy tính lẫn chip)
    afe_types.h          hằng số, trạng thái, mã lỗi, bit vào/ra
    afe_params.h/.c      toàn bộ hệ số và ngưỡng, kèm nguồn gốc từng số
    afe_meas.c           đổi ADC → đơn vị, tự hiệu chỉnh offset dòng, NTC
    afe_pll.c            PLL, tần số, thứ tự pha, thành phần nghịch, trị hiệu dụng
    afe_ctrl.c           vòng dòng dq + vòng áp bus + bù tải + cân bằng điểm giữa + điều chế 3 mức + bù dead-time
    afe_prot.c           bảo vệ phần mềm (nhanh 32 kHz + chậm 1 ms), chống tách đảo
    afe_seq.c            máy trạng thái khởi động / dừng / lỗi
    afe_can.c            nhận lệnh, phát 8 bản tin
    afe_pwm.c            đổi hệ số điều chế → giá trị so sánh HRTIM
    afe_app.c            ghép tất cả: afe_app_fast() gọi trong ngắt 32 kHz, afe_app_slow() gọi mỗi 1 ms
  src/board/board_scaling.h      hệ số đổi ADC tính từ trị số linh kiện schematic
  src/hal_stm32g474/   lớp phần cứng: HRTIM 12 kênh, ADC đồng bộ PWM, FDCAN, GPIO, watchdog, main
    board_config.h       MỌI thứ phụ thuộc sơ đồ chân – đánh dấu CHƯA CHỐT
  can/                 gen_dbc.py (một bảng gốc) → rb_acdc.dbc + bang-ban-tin.md
  test/                kiểm chứng trên máy tính (Python gọi đúng mã C qua thư viện động)
```

Lớp core chỉ giao tiếp với phần cứng qua 4 cấu trúc (`afe_fast_in_t`, `afe_fast_out_t`, `afe_slow_in_t`, `afe_slow_out_t`) nên bản chạy trên máy tính và bản trên chip dùng **cùng một mã**.

Câu hỏi cách ly (biến áp 50 Hz hay DC/DC cách ly): firmware không phụ thuộc lựa chọn này. Điện cảm rò biến áp chỉ là tham số của mô hình thử (kịch bản `bien-ap-6`).

## 3. Kết quả chạy thật trên máy này (mô hình)

Cách thử: đúng mã C của firmware (biên dịch thành thư viện) điều khiển mô hình mạch lực chuyển mạch `test/plant.py`. Mô hình này là bản sao phần mạch lực của `2-mo-phong/sim_afe.py`, đã kiểm trùng tuyệt đối với bản gốc (30 720 mẫu, lệch 0,000000; dòng đỉnh 172,928 A ở cả hai). ADC được lượng tử 12 bit, thang đo tính độc lập trong Python từ trị số linh kiện.

Mỗi kịch bản chạy trọn: INIT → nạp mềm AC → đóng K1 → nâng bus → nạp mềm DC → đóng K3 → RUN → tải 50 kW → đảo chiều −50 kW tức thì → 12,5 kW.

### 3.1 Xác lập – firmware / bảng mô phỏng (`bang-ket-qua.md`)

| Kịch bản | Chế độ | Dòng lưới [A] | THD [%] | PF | Dòng L1 đỉnh [A] |
|---|---|---|---|---|---|
| chính (400 V, Lg 50 µH) | chỉnh lưu 50 kW | 72,7 / 72,6 | 0,67 / 0,64 | 0,9997 / 0,9998 | 105 / 105 |
| | trả lưới 50 kW | 71,7 / 71,7 | 0,68 / 0,71 | 0,9998 / 0,9998 | 104 / 104 |
| | chỉnh lưu 12,5 kW | 18,2 / 18,2 | 3,31 / 3,43 | 0,9959 / 0,9961 | 28 / 28 |
| biến áp uk 6 % | chỉnh lưu 50 kW | 73,5 / 73,5 | 0,48 / 0,46 | 0,9997 / 0,9997 | 106 / 107 |
| | trả lưới 50 kW | 71,0 / 71,0 | 0,49 / 0,44 | 0,9998 / 0,9997 | 103 / 103 |
| | chỉnh lưu 12,5 kW | 18,3 / 18,2 | 2,76 / 2,54 | 0,9962 / 0,9966 | 29 / 29 |
| biến áp 6 % + lưới 342 V + méo 5th 3 % / 7th 2 % | chỉnh lưu 50 kW | 86,6 / 86,6 | 1,31 / 1,41 | 0,9988 / 0,9988 | 126 / 126 |
| | trả lưới 50 kW | 82,6 / 82,6 | 0,69 / 0,70 | 0,9992 / 0,9992 | 121 / 121 |
| | chỉnh lưu 12,5 kW | 21,4 / 21,4 | 3,28 / 3,01 | 0,9966 / 0,9968 | 35 / 35 |
| lưới yếu (Lg 300 µH) | chỉnh lưu 50 kW | 72,6 / 72,6 | 0,59 / 0,57 | 0,9997 / 0,9997 | 106 / 106 |
| | trả lưới 50 kW | 71,8 / 71,8 | 0,55 / 0,54 | 0,9998 / 0,9997 | 104 / 104 |
| chính + nhiễu ADC 2 bước | chỉnh lưu 50 kW | 72,6 / 72,6 | 0,51 / 0,64 | 0,9997 / 0,9998 | 106 / 105 |

Bus xác lập 1 100,0 V ở mọi kịch bản; gợn bus 0,3–2,5 V; gợn điểm giữa 1,5–6,5 V; lệch điểm giữa trung bình 0,0 V.

### 3.2 Quá độ (từ lúc có tải tới hết) – firmware / bảng mô phỏng

| Kịch bản | Bus thấp nhất [V] | Bus cao nhất [V] | Dòng L1 đỉnh [A] | Nửa bus lớn nhất [V] |
|---|---|---|---|---|
| chính | 1 091 / 1 091 | 1 114 / 1 112 | 126 / 137 | 558 |
| biến áp 6 % | 1 084 / 1 086 | 1 122 / 1 120 | 150 / 164 | 562 |
| biến áp 6 % + 342 V + méo | 1 080 / 1 084 | 1 124 / 1 122 | 173 / 182 | 563 |
| như trên, tải dốc 10 MW/s | 1 094 / 1 094 | 1 105 / 1 105 | 143 / 127 | 553 |
| lưới yếu | 1 087 / 1 089 | 1 119 / 1 117 | 148 / 158 | 560 |

- Không kịch bản nào chạm bảo vệ: dòng đỉnh xấu nhất 173 A (ngưỡng phần mềm 185 A, cứng 190 A); nửa bus 563 V (ngưỡng 600 / 620 V).
- Nâng bus: 531–581 ms từ lúc bật xung tới Ready, dòng đỉnh 32–34 A, bus vọt cao nhất 1 107 V.
- Dòng đỉnh quá độ của firmware lệch bảng mô phỏng −15 … +16 A do thời điểm đổi tải rơi vào góc pha khác; phần chênh +16 A ở kịch bản dốc 10 MW/s chưa truy nguyên nhân.
- Góc bù trễ 1,5 hay 2,5 chu kỳ: kết quả gần như trùng nhau (THD 0,67 so với 0,66 %; quá độ như nhau) → giữ 1,5.

### 3.3 Test đơn vị (55 / 55 đạt) – vài số chính

- Khởi động: từ lệnh chạy tới RUN 1 310 ms (K1 đóng ở 550 ms, bật xung 781 ms, nạp DC 1 051 ms, K3 1 179 ms). Dừng: 4 454 ms, riêng xả bus 4 320 ms (yêu cầu ≤ 5 s; mô hình xả 1 kΩ × 1 500 µF).
- Từng bước khởi động hỏng đều ra đúng mã lỗi: K2 không đóng 252 ms; nạp AC thiếu áp 3 052 ms; K1/K3/K4 không báo đóng 201 ms; không nâng được bus 2 002 ms; K5 không đóng 5 002 ms; rơ-le xả kẹt 8 000 ms.
- Thời gian cắt đo được: quá dòng 187 A → 1 ms (180 A không cắt); bus 1 210 V → 1 ms; nửa bus 605 V → 1 ms; bus 890 V → 10 ms; lệch điểm giữa 60 V → 100 ms; lưới 458 V / 325 V → 1 010 ms; 530 V / 255 V → 130 ms; biên độ 140 % → 2 ms; quá/thấp tần → trong 10 ms sau khi vượt ngưỡng đủ lâu; quá tải 100 A → 10 010 ms; DC 70 A → 100 ms; quá nhiệt 95 °C → 2 068 ms; NTC hỏng 1 000 ms; quạt dừng 5 000 ms; mất CAN 472 ms; bộ đếm sống đứng yên 572 ms.
- Lưới 342 V và 440 V chạy 2,5 s không cắt nhầm.
- EPO: tác vụ 1 ms nhả mọi cuộn dây, xung tắt trong 2 ngắt kế tiếp (62 µs).
- Watchdog hai chiều: tác vụ 1 ms treo → ngắt tự khoá xung sau 10,0 ms; ngắt dừng → báo sau 5 ms.

### 3.4 Lỗi tìm được nhờ chạy thử (đã sửa)

1. Xoá lỗi chốt cứng không bao giờ thành công: ngắt báo lại HW_TRIP trước khi INIT kịp phát xung xoá chốt. Đã sửa trong `afe_seq.c`.
2. Giới hạn công suất mặc định 50 kW đổi thẳng ra giới hạn dòng AC làm bus tụt còn 1 066 V ở 50 kW chỉnh lưu và không hồi lại (thiếu phần cho tổn hao). Đã thêm hệ số dư 1,15 (`p_lim_margin`).
3. Ngưỡng nhảy góc 12° quá sát: đảo chiều 100 kW qua biến áp làm góc nhảy tới 14°. Đã nâng lên 20°.

## 4. Thuật toán (ngắt 32 kHz)

Cấu trúc và hệ số lấy từ `2-mo-phong/sim_afe.py`:

- PLL khung quay (kp 178, ki 15 791).
- Vòng dòng dq: PI (Kp 1,54; Ki 677) + cộng hưởng bậc 6 (600) + khử ghép (350 µH) + bù áp lưới có lọc.
- Vòng áp bus: PI theo năng lượng, bù tải từ cảm biến Hall DC; giá trị đặt tăng dốc 2 670 V/s khi khởi động.
- Cân bằng điểm giữa bằng thành phần thứ tự không; điều chế 3 mức min–max; bù dead-time 1,5 µs.
- Giới hạn dòng 135 A đỉnh; giới hạn công suất riêng từng chiều (lệnh CAN, chế độ, nhiệt độ).
- Quy ước dấu: dòng pha dương = từ cầu ra lưới; công suất tải DC dương = chỉnh lưu.

Hai điểm khác bản mô phỏng, cần biết:

- **Góc bù trễ**: firmware bù 1,5 chu kỳ điều khiển tính từ góc lúc lấy mẫu (tham số `ang_adv`); bản mô phỏng thực tế bù 2,5. Đã chạy cả hai, kết quả như nhau (mục 3.2).
- **Dốc công suất 10 MW/s (yêu cầu 10b)**: đây là ràng buộc cho tầng DC/DC. Firmware AC→DC **không** tự giới hạn dốc của tín hiệu bù tải (nếu tải nhảy bậc thật mà bù bị giới hạn, bus sẽ vọt xa hơn). Firmware chỉ đo dốc tải, bật cảnh báo `LOAD_SLEW` khi vượt 12 MW/s và công bố giới hạn trên CAN.

## 5. Máy trạng thái

INIT → STANDBY → PRECHG_AC → CLOSE_K1 → BUS_RAMP → PRECHG_DC → CLOSE_DC → RUN → STOPPING → DISCHARGE → STANDBY; mọi lỗi → FAULT.

| Bước | Việc làm | Điều kiện qua | Hết giờ → mã lỗi |
|---|---|---|---|
| INIT | xoá chốt cứng, hiệu chỉnh offset dòng (8 192 mẫu), kiểm địa chỉ | offset trong ±100 bước ADC, chốt cứng nhả | SELFTEST / HW_TRIP / ADDR |
| STANDBY | chờ lệnh Run | lưới tốt liên tục 1 s, nhiệt < 80 °C, đã qua 10 s kể từ lần ngắt lưới trước | không (chỉ cảnh báo) |
| PRECHG_AC | cấp rơ-le xả K6 (ngừng xả), đóng K2 | bus ≥ 90 % đỉnh áp dây đo được, tối thiểu 0,5 s | 3 s → SS_AC; bus < 50 V sau 200 ms → SS_AC |
| CLOSE_K1 | đóng K1, chờ tiếp điểm phụ, giữ chồng 200 ms rồi nhả K2 | tiếp điểm phụ K1 | 200 ms → K1_FB |
| BUS_RAMP | bật xung, nâng bus lên giá trị đặt | sai lệch trong ngưỡng, ổn định | 2 s → BUS_RAMP |
| PRECHG_DC | đóng K4 + K5 (nạp qua 220 Ω) | áp cổng DC cách bus < 20 V | 5 s → SS_DC |
| CLOSE_DC | đóng K3, nhả K5 | tiếp điểm phụ K3, K4 | 200 ms → KDC_FB |
| RUN | Ready = 1, bật chống tách đảo | – | – |
| STOPPING | chờ công suất về gần 0 → nhả K3/K4 → khoá xung → nhả K1 | tiếp điểm phụ đã nhả | KDC_FB / K1_FB |
| DISCHARGE | nhả K6 (xả qua 1 kΩ) | bus < 60 V | 8 s → DISCHARGE |
| FAULT | khoá xung, nhả hết cuộn dây | chỉ xoá khi Run = 0 **và** có sườn lên FaultReset → quay về INIT | – |

Khi khoá xung: van ngoài tắt trước, van trong tắt ở ngắt kế tiếp (đúng thứ tự cho cầu NPC).

## 6. Bảo vệ phần mềm

Bổ sung cho bảo vệ cứng (bộ so sánh ±190 A, 620 V/nửa bus, DESAT, vòng EPO), **không thay thế**. Số có nhãn *đề xuất* là do phiên firmware chọn, lý do ghi trong `afe_params.c`; số còn lại lấy từ `00-yeu-cau.md` / `02-thong-so-va-tinh-toan.md`.

| Bảo vệ | Ngưỡng | Thời gian | Nguồn |
|---|---|---|---|
| Quá dòng tức thời | 185 A đỉnh | 2 mẫu (62 µs) | đề xuất: ngay dưới ngưỡng cứng 190 A, trên đỉnh quá độ xấu nhất 182 A |
| Quá tải AC | 110 % × 85 A hiệu dụng | 10 s | đề xuất |
| Quá dòng DC | 65 A | 100 ms | đề xuất: 1,3 × định mức, dưới cầu chì 80 A |
| Quá áp bus | 600 V/nửa hoặc 1 200 V tổng | 3 mẫu | đề xuất: dưới ngưỡng cứng 620 V |
| Thấp áp bus khi chạy | 900 V | 10 ms | đề xuất |
| Lệch điểm giữa | 50 V | 100 ms | đề xuất |
| Quá / thấp áp lưới cấp 1 | +10 % của 400 V / −10 % của 380 V, thêm 2 % sai số đo (335 V … 449 V dây) | 1 s | yêu cầu #4 (dải làm việc 342–440 V) |
| Quá / thấp áp lưới cấp 2 | ±30 % | 100 ms | yêu cầu #4 |
| Quá áp lưới tức thời | 135 % biên độ | 2 ms | đề xuất |
| Quá / thấp tần | ±2 Hz | 200 ms | yêu cầu #5 (mức đặt 1–5 Hz) |
| Mất cân bằng áp | 10 % | 1 s | đề xuất |
| Mất pha | 1 pha < 50 % | 60 ms | đề xuất |
| Ngược thứ tự pha, PLL mất khoá | – | 100 ms | đề xuất |
| Quá nhiệt | cảnh báo 80 °C (giảm dần còn 50 % công suất), cắt 90 °C | 2 s | đề xuất |
| Hỏng NTC, quạt dừng | – | 1 s / 5 s | đề xuất |
| Tiếp điểm phụ K1, K3, K4 lệch lệnh | – | 200 ms | đề xuất |
| EPO | ngay | 1 ms | – |
| Mất lệnh CAN (hoặc bộ đếm sống đứng yên) | – | 500 ms | đề xuất |
| Watchdog | IWDG 10 ms + kiểm chéo ngắt ↔ tác vụ 1 ms | 10 ms / 5 ms | – |

**Chống tách đảo (khi trả lưới)** – phương pháp:

- Thụ động: quá/thấp áp, quá/thấp tần, tốc độ đổi tần 5 Hz/s giữ 100 ms, nhảy góc pha 20° giữ 2 ms.
- Chủ động: hồi tiếp dương dòng phản kháng theo lệch tần, 14 A/Hz, kẹp ±30 A (mặc định từ 13/12/2026; trước đó 6 A/Hz, ±15 A).

Kết quả thử trên mô hình (đang trả lưới, tải RLC cộng hưởng 50 Hz cân bằng công suất, cắt lưới; `test/ket-qua/tach-dao-*.md`):

| Trường hợp | Chủ động 14 A/Hz | Tắt chủ động | Đảo dấu |
|---|---|---|---|
| 50 kW, hệ số phẩm chất 1 | cắt sau **114 ms** | không cắt trong 2,1 s (tần số đứng ở 49,54 Hz) | không cắt |
| 50 kW, hệ số 1, tải lệch +5 % | cắt sau 115 ms | – | – |
| 12,5 kW, hệ số 1 | cắt sau 13 ms | cắt sau 108 ms | không cắt trong 2,1 s |
| 50 kW, hệ số phẩm chất 2,5 | cắt sau **132 ms** | không cắt trong 2,1 s | không cắt |
| 50 kW, hệ số 2,5, tải lệch +5 % | cắt sau 134 ms | – | – |

- Dấu hồi tiếp hiện tại là đúng (đảo dấu làm đảo ổn định hơn).
- Chỉ bảo vệ thụ động thì **không đủ** ở trường hợp tải cân bằng.
- Mức cũ 6 A/Hz, ±15 A chỉ cắt được tải hệ số phẩm chất 1 (120 ms) và **bỏ sót** tải hệ số 2,5; vì vậy mặc định đã nâng lên 14 A/Hz, ±30 A. Với mức mới, cả 9 kịch bản vòng kín chạy lại đều không cắt nhầm (dòng phản kháng chống đảo lúc đảo chiều tải lên tới 19,6 A).
- Cái giá: lưới lệch 0,2 Hz → khoảng 2,8 A phản kháng; lệch 0,5 Hz → 7 A, PF ở 12,5 kW còn khoảng 0,93 (tính tay, chưa mô phỏng lưới lệch tần).
- Chưa kiểm: nhiều mô-đun song song trên lưới yếu, và thử theo IEC 62116.
- Độ dư chống cắt nhầm khi đảo chiều tải 100 kW tức thì qua biến áp 6 %: tốc độ đổi tần đo được tới 14 Hz/s (ngưỡng 5 Hz/s nhưng phải giữ 100 ms – không cắt), góc nhảy tới 14° (ngưỡng 20°). Với dốc tải 10 MW/s: 12 Hz/s và 4°. Hai ngưỡng này phải chỉnh lại bằng đo thực tế.
- Mất 1 pha khi đang chạy: cắt sau 7 ms nhưng mã báo là ISLAND (bảo vệ nhảy góc tác động trước bộ đếm mất pha 60 ms).
- Chưa thử theo IEC 62116; chưa xét nhiều mô-đun song song.

## 7. CAN

CAN chuẩn 11 bit, 8 byte, Intel, 500 kbit/s. `n` = địa chỉ DIP 1…15 (0 = không hợp lệ: báo lỗi ADDR và không phát).

| Bản tin | ID | Chu kỳ | Nội dung |
|---|---|---|---|
| Cmd (trạm → mô-đun) | 0x100+n | 100 ms | Run, FaultReset, Mode, AliveCounter, VbusSet, PLimRect, PLimRegen |
| Status | 0x180+n | 50 ms | trạng thái, Ready, cảnh báo, giới hạn hiện tại |
| MeasAC | 0x200+n | 100 ms | áp, dòng, tần số, P, Q |
| MeasDC | 0x280+n | 50 ms | áp bus, hai nửa bus, dòng DC, áp cổng DC |
| MeasAux | 0x300+n | 500 ms | nhiệt độ, quạt |
| Fault | 0x380+n | 200 ms + khi đổi | bit lỗi, lỗi đầu tiên, trạng thái lúc lỗi |
| Vph / Iph | 0x400+n / 0x480+n | 200 ms | từng pha |
| Info | 0x500+n | 1 s | phiên bản, định mức, giới hạn dốc tải |

Chi tiết từng tín hiệu: `can/bang-ban-tin.md`. Sửa giao thức: chỉ sửa bảng trong `can/gen_dbc.py` rồi chạy lại.

## 8. Giả định sơ đồ chân và những gì chỉ mới viết

Tất cả nằm trong `src/hal_stm32g474/board_config.h`, **chưa chốt**:

- HRTIM: Timer A/C/E = cặp S1/S3, Timer B/D/F = cặp S2/S4 của pha A/B/C; chân PA8–PA11, PB12–PB15, PC6–PC9; lỗi cứng vào FLT1 (PA12), mức thấp = đã cắt.
- ADC: 5 bộ lấy mẫu đồng thời, kích bởi HRTIM ở đầu và giữa chu kỳ sóng mang; số kênh là giữ chỗ.
- GPIO: K1…K6 ở PD8…PD13; FLT_RST#, DRV_RST# ở PD14, PD15; EPO và tiếp điểm phụ ở PE2…PE5; DIP ở PC0…PC3; FDCAN1 ở PD0/PD1.
- Chưa viết: file khởi động, linker script, `system_stm32g4xx.c`, đo tốc độ quạt (để CubeMX sinh).
- Giới hạn công suất qua CAN được hiểu là công suất phía DC; giới hạn dòng AC = 1,15 × mức đó. Tầng DC/DC phải tự giữ tải trong `PAvail` – bo AC→DC không thể ép tải.

Phát hiện ở phần cứng khi đọc schematic (báo cho phiên thiết kế, firmware không sửa được):

1. **Mạch đo dòng lệch với bộ so sánh quá dòng.** Theo netlist, tầng đo cho 0,864 V + 2,381 mV/A; ngưỡng bộ so sánh 2,124 V / 1,176 V lại giả định 1,65 V + 2,5 mV/A. Với trị số hiện tại, ở 0 A điện áp đã nằm dưới ngưỡng dưới → chốt quá dòng **luôn tác động**. Firmware đang dùng thang theo ý định thiết kế (1,65 V + 2,5 mV/A).
2. Các đường OC_FLT#, OV_FLT#, DRV_FLT#, FAULT_LATCHED không về MCU → firmware chỉ biết "chốt cứng đã cắt" và phải đoán nguyên nhân.
3. Nguồn 15 V / 24 V không được giám sát.
4. Hệ số khuếch đại của khuếch đại cách ly đo áp chưa rõ (đang giả định 1).

## 9. Cách chạy lại

Đã cài trên máy này (12/12/2026, anh Hoài cho phép): gói Python `ziglang` 0.17.1 trong Python của KiCad; Arm GNU Toolchain 14.2.rel1 giải nén tại `C:\Users\h\tools\arm-gnu` (không sửa PATH); header CMSIS của ST/ARM trong `5-firmware/build/cmsis`.

Dùng `%LOCALAPPDATA%\Programs\KiCad\10.0\bin\python.exe`, đứng trong `5-firmware/test`:

```
python build_host.py            biên dịch core → build/afe_host.dll
python test_pwm_map.py          4 test ánh xạ PWM
python test_can.py              6 test CAN + DBC
python test_seq.py              19 test trình tự
python test_prot.py             26 test bảo vệ
python run_closed_loop.py       9 kịch bản vòng kín (~10 s mỗi cái) → test/ket-qua/vong-kin-*.md
python run_island.py 50 1       thử tách đảo (P kW, hệ số phẩm chất) → test/ket-qua/tach-dao-*.md
python build_arm.py             biên dịch thử cho Cortex-M4F (không liên kết, không nạp)
```

Lưu ý: trình biên dịch Arm không mở được đường dẫn có dấu tiếng Việt (`Khảo Sát`), nên script tự chuyển vào `5-firmware` và dùng đường dẫn tương đối.

## 10. Việc phải làm khi bring-up

1. Xem xét mã và các ngưỡng *đề xuất*; kiểm lại mức chống tách đảo 14 A/Hz, ±30 A theo tiêu chuẩn đấu nối và khi chạy nhiều mô-đun song song.
2. Chốt sơ đồ chân bằng CubeMX; sửa `board_config.h`; đối chiếu từng thanh ghi HRTIM/ADC/FDCAN với RM0440.
3. Sửa mạch đo dòng hoặc ngưỡng bộ so sánh (phát hiện 1) trước khi vẽ PCB bo C.
4. Trên bo, chưa cấp điện lực: đo 12 kênh PWM bằng máy hiện sóng – dead-time 1,5 µs, thứ tự tắt van ngoài trước, mức an toàn khi reset, phản ứng khi kéo FLT1.
5. Hiệu chuẩn thang ADC từng kênh bằng nguồn chuẩn; kiểm cực tính Hall và thứ tự pha.
6. Kiểm từng contactor và tiếp điểm phụ, EPO, xả bus (< 5 s) ở điện áp thấp.
7. Chạy điện áp thấp (biến áp tự ngẫu + bus 100–200 V, tải trở): PLL, vòng dòng, cân bằng điểm giữa.
8. Tăng dần tới định mức; đo THD, PF, quá độ; so với `bang-ket-qua.md`.
9. Thử bảo vệ có chủ đích từng cái; thử tách đảo với tải RLC thật theo IEC 62116 nếu sẽ trả lưới.
