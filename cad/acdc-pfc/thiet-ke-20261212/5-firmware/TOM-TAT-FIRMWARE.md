# Tóm tắt firmware bo C – mô-đun AC→DC 3 mức NPC 50 kW

Cập nhật: 12/12/2026. Đây là **bản để kỹ sư xem xét, chưa phải bản nạp chip**.

## 1. Trạng thái hiện tại (đọc trước)

| Hạng mục | Trạng thái |
|---|---|
| Mã thuật toán C (`src/core`, 16 file) | **Đã biên dịch và chạy trên máy tính** (zig cc 0.17.1, `-Wall -Wextra`, 0 cảnh báo). Chạy vòng kín với mô hình mạch lực: khớp bảng mô phỏng (mục 3). |
| Test đơn vị | **108 / 108 đạt**: PWM 4, CAN 6, trình tự 31, bảo vệ 28, lưu tham số 11, lệnh P/Q 8, ước lượng Hall DC 10 + 9 (dung sai tụ). Kết quả từng test: `test/ket-qua/test_*.txt`. |
| Lưu tham số + hiệu chuẩn | 58 tham số có mã, đọc / ghi qua CAN, lưu vào flash trong của chip (hai ô A/B, CRC). Phần lõi đã test trên máy tính; **hàm ghi flash thật chưa chạy trên chip** (mục 12). |
| Ứng dụng P/Q (PCS) | Chọn bằng tham số `app_mode`. Nhận lệnh P, Q qua CAN; đã chạy vòng kín với mạch lực 6 kịch bản, không lỗi (mục 13). Lệnh Q dùng được cả ở ứng dụng giữ bus. |
| Mã phần cứng STM32G474 (`src/hal_stm32g474`, 8 file) | Biên dịch được cho Cortex-M4F với header chính thức của ST (arm-none-eabi-gcc 14.2: 17 / 17 file, 0 cảnh báo; mã 23,7 kB, RAM 3,3 kB so với 512 kB / 128 kB của chip). **Chưa chạy trên chip, chưa liên kết thành file nạp**; giá trị ghi vào thanh ghi viết theo trí nhớ về RM0440, chưa đối chiếu CubeMX. |
| CAN | `can/rb_acdc.dbc` (36 bản tin = 9 × 4 mô-đun, 264 tín hiệu), `can/bang-ban-tin.md`. Test xác nhận firmware phát/nhận đúng theo chính bảng sinh ra DBC. |
| 4 mô-đun chung bus DC | Đã thêm chia tải (droop 22 V, lọc bù tải 1 ms) và thử 9 kịch bản 4 mô-đun trên mô hình: ổn định, lệch chia tải ~7 kW với sai số đo áp bus 0,3 % (mục 11.1). Các kịch bản một mô-đun ở mục 3 chạy với droop tắt để so với bảng mô phỏng. |
| Chống tách đảo | Thử trên mô hình với mức mặc định 14 A/Hz, ±30 A (anh Hoài chốt 13/12/2026): cắt sau 115 ms với tải RLC hệ số phẩm chất 1 và 132 ms với hệ số 2,5 (mục 6). Chưa thử nhiều mô-đun song song, chưa thử theo IEC 62116. |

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
    afe_can.c            nhận lệnh (Cmd, PQCmd, ParReq), phát 8 bản tin chu kỳ + trả lời kênh tham số
    afe_nvm.h/.c         bảng tham số có mã, hiệu chuẩn, đóng gói bản lưu, chọn ô A/B (mục 12)
    afe_pwm.c            đổi hệ số điều chế → giá trị so sánh HRTIM
    afe_app.c            ghép tất cả: afe_app_fast() gọi trong ngắt 32 kHz, afe_app_slow() gọi mỗi 1 ms
  src/board/board_scaling.h      hệ số đổi ADC tính từ trị số linh kiện schematic
  src/hal_stm32g474/   lớp phần cứng: HRTIM 12 kênh, ADC đồng bộ PWM, FDCAN, GPIO, watchdog, main
    board_config.h       MỌI thứ phụ thuộc sơ đồ chân – đánh dấu CHƯA CHỐT
    hal_flash.c          ghi / đọc 2 ô lưu trong flash của chip – chưa chạy trên chip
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
| chính (400 V, Lg 50 µH = điện cảm phía lưới, không phải cuộn L2 của bộ lọc) | chỉnh lưu 50 kW | 72,7 / 72,6 | 0,67 / 0,64 | 0,9997 / 0,9998 | 105 / 105 |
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
- ADC: 5 bộ lấy mẫu đồng thời, kích bởi HRTIM ở đầu và giữa chu kỳ sóng mang. Số kênh đã đối chiếu ngày 13/12/2026 với bảng chân của phiên thiết kế (`1-schematic/so-do-chan-mcu.csv`, theo datasheet ST DS12288 Rev 6): sửa VDCN PE10 → kênh 14, VOUT PE11 → kênh 15, NTC1 PE12 → kênh 16 (trước ghi 8 / 9 / 10, là các chân PD11–PD13 của lệnh rơ-le); NTC3 PE9 chuyển sang ADC3 kênh 2 vì chân này không có trên ADC5. Mã nguồn kích (`JEXTSEL`) vẫn là giữ chỗ. Chưa kiểm bằng CubeMX hay trên chip.
- Chân mới nhận từ phiên thiết kế (đã đặt trên PCB bo C): FAN_TACH = PB5, UART gỡ lỗi = PC10 / PC11 (USART3). Firmware chưa viết phần đo tốc độ quạt và chưa dùng UART.
- GPIO: K1…K6 ở PD8…PD13; FLT_RST#, DRV_RST# ở PD14, PD15; EPO và tiếp điểm phụ ở PE2…PE5; DIP ở PC0…PC3; FDCAN1 ở PD0/PD1.
- Chưa viết: file khởi động, linker script, `system_stm32g4xx.c`, đo tốc độ quạt (để CubeMX sinh).
- Giới hạn công suất qua CAN được hiểu là công suất phía DC; giới hạn dòng AC = 1,15 × mức đó. Tầng DC/DC phải tự giữ tải trong `PAvail` – bo AC→DC không thể ép tải.

Phát hiện ở phần cứng khi đọc schematic (báo cho phiên thiết kế, firmware không sửa được):

1. **Mạch đo dòng lệch với bộ so sánh quá dòng.** Theo netlist, tầng đo cho 0,864 V + 2,381 mV/A; ngưỡng bộ so sánh 2,124 V / 1,176 V lại giả định 1,65 V + 2,5 mV/A. Với trị số hiện tại, ở 0 A điện áp đã nằm dưới ngưỡng dưới → chốt quá dòng **luôn tác động**. Firmware đang dùng thang theo ý định thiết kế (1,65 V + 2,5 mV/A). **→ Phiên thiết kế đã sửa 13/12/2026** (điện trở dịch mức 11 k nối +3V3A): nay là 1,65 V + 2,5 mV/A, đúng với hệ số firmware đang dùng nên mã không đổi; chưa đo trên bo.
2. Các đường OC_FLT#, OV_FLT#, DRV_FLT#, FAULT_LATCHED không về MCU → firmware chỉ biết "chốt cứng đã cắt" và phải đoán nguyên nhân. **→ Đã nối 13/12/2026** về PD2–PD7. Firmware đọc 6 chân này mỗi 1 ms; khi chốt cứng cắt thì ghi nguyên nhân vào cảnh báo (bit 7 quá dòng, bit 8 quá áp nửa bus, bit 13/14/15 driver pha A/B/C), giữ tới khi xoá lỗi. Chỉ để chẩn đoán, không tự dừng máy. Xung báo lỗi ngắn hơn 1 ms có thể lọt, khi đó vẫn còn phần suy đoán cũ. Chưa kiểm cực tính và điện trở kéo trên bo.
3. Nguồn 15 V / 24 V không được giám sát. Phiên thiết kế dự kiến đưa về PA2/PA3 ở lần sửa layout sau; firmware chưa đọc.
4. Hệ số khuếch đại của khuếch đại cách ly đo áp chưa rõ (đang giả định 1).

## 9. Cách chạy lại

Đã cài trên máy này (12/12/2026, anh Hoài cho phép): gói Python `ziglang` 0.17.1 trong Python của KiCad; Arm GNU Toolchain 14.2.rel1 giải nén tại `C:\Users\h\tools\arm-gnu` (không sửa PATH); header CMSIS của ST/ARM trong `5-firmware/build/cmsis`.

Dùng `%LOCALAPPDATA%\Programs\KiCad\10.0\bin\python.exe`, đứng trong `5-firmware/test`:

```
python build_host.py            biên dịch core → build/afe_host.dll
python test_pwm_map.py          4 test ánh xạ PWM
python test_can.py              6 test CAN + DBC
python test_seq.py              26 test trình tự
python test_prot.py             27 test bảo vệ
python test_nvm.py              11 test lưu tham số + hiệu chuẩn
python test_pq.py               8 test lệnh P/Q (không có mạch lực)
python run_pq.py                ứng dụng P/Q vòng kín với mạch lực (6 kịch bản, mỗi cái ~1 phút) → test/ket-qua/pq-*.md
python run_closed_loop.py       9 kịch bản vòng kín (~10 s mỗi cái) → test/ket-qua/vong-kin-*.md
python run_parallel.py           4 mô-đun chung bus DC (9 kịch bản, mỗi cái ~1 phút) → test/ket-qua/song-song-*.md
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

## 11. Ảnh hưởng của quyết định cách ly bằng biến áp 50 Hz ở đầu vào lưới

Anh Hoài chốt ngày 13/12/2026 (phiên chính): cách ly với pack bằng biến áp cách ly 50 Hz phía lưới, không dùng DC/DC cách ly. Thông số biến áp chưa chốt. **Chưa đổi tham số mặc định nào trong firmware vì quyết định này**; mục này chỉ ghi những gì đã phủ và chưa phủ.

**Đã phủ bằng test hiện có:**

- Điện kháng rò cộng vào phía lưới: các kịch bản `bien-ap-6*` mô hình biến áp bằng 480 µH + 0,04 Ω nối tiếp (theo tôi tính, ứng với uk 6 % ở cỡ 63 kVA / 400 V). Vòng dòng và PLL ổn định, THD 0,48 % ở 50 kW, không lỗi.
- Trường hợp xấu nhất có biến áp (lưới 342 V, méo 5th 3 % / 7th 2 %, đảo chiều 100 kW tức thì): dòng đỉnh 173 A (ngưỡng phần mềm 185 A, cứng 190 A – dư 12 A), bus 1 080–1 124 V, góc nhảy 14° (ngưỡng 20°), tốc độ đổi tần 14 Hz/s (không giữ đủ 100 ms nên không cắt).

**Chưa phủ – phải làm khi có thông số biến áp:**

1. Chạy lại `run_closed_loop.py` với điện kháng rò và điện trở thật (sửa `TR6`). Nếu uk lớn hơn 6 % hoặc biến áp nhỏ hơn 63 kVA thì độ dư dòng đỉnh 12 A và độ dư góc nhảy 6° sẽ giảm; có thể phải dùng dốc tải 10 MW/s (khi đó đỉnh 143 A, góc nhảy 4°).
2. Thử tách đảo có biến áp: `run_island.py` hiện chạy không có biến áp. Điện kháng rò nằm giữa mô-đun và tải, nhánh từ hoá nằm song song với tải, nên điểm cân bằng và thời gian cắt sẽ khác. Mức 14 A/Hz, ±30 A chưa được kiểm trong cấu hình này.
3. Thành phần một chiều trong dòng AC: mô hình chỉ có điện kháng rò tuyến tính, không có nhánh từ hoá và bão hoà. Vòng dòng hiện không có khâu khử thành phần một chiều; sai lệch điểm không của cảm biến dòng sẽ thành dòng một chiều chạy qua cuộn dây biến áp và có thể làm bão hoà lõi. Cần quyết: thêm khâu khử trong firmware hay đặt yêu cầu cho biến áp và mạch đo.
4. Dòng xung kích từ hoá khi đóng điện biến áp: nếu biến áp nằm sau contactor của mô-đun thì trình tự nạp mềm và các thời gian chờ phải xét lại; nếu biến áp luôn có điện phía trước thì không ảnh hưởng. Phụ thuộc sơ đồ phiên thiết kế chốt.
5. Tỉ số biến áp và tổ đấu dây: firmware giả định điện áp tại điểm đo là 400 V dây, 50 Hz. Nếu thứ cấp khác 400 V phải đổi điện áp danh định và các ngưỡng lưới.
6. Nhiều mô-đun chung một biến áp: điện kháng rò chung làm các vòng dòng và các khâu chống tách đảo tương tác với nhau; chưa mô phỏng.

### 11.1 Bốn mô-đun chung bus DC (anh Hoài chốt 13/12/2026)

Cấu hình: 4 mô-đun AC→DC, mỗi mô-đun một thứ cấp biến áp riêng, **đầu ra DC nối chung thành một bus**; 4 pack nối điện với nhau (anh Hoài chấp nhận). Firmware đã thêm chia tải và đã thử bằng `test/run_parallel.py`: 4 bản firmware điều khiển 4 mạch lực chuyển mạch, nối DC qua điện trở (hiệu dụng 31 mΩ), mỗi mô-đun một biến áp 480 µH + 40 mΩ, sai số đo áp bus mỗi mô-đun khác nhau. Mô hình **không** có tụ ngõ vào của tầng DC/DC, điện cảm dây nối DC, và chưa nối chung điểm giữa bus.

**Đã thêm vào firmware (mặc định bật):**

| Tham số | Giá trị | Tác dụng |
|---|---|---|
| `droop_v` | 22 V ở 50 kW (2 %) | Tải chỉnh lưu hạ giá trị đặt áp bus, tải trả lưới nâng lên → các mô-đun tự chia tải, không cần truyền thông. Bus chung: 1 078 V khi chỉnh lưu đủ tải, 1 122 V khi trả lưới đủ tải |
| `droop_tau` | 1 ms | Lọc công suất dùng cho droop (5 ms: 4 mô-đun không ổn định) |
| `ff_tau` | 1 ms | Lọc khâu bù tải. Không lọc thì 4 mô-đun **dao động ~330 Hz, đẩy ±25 kW cho nhau** rồi cắt quá áp / quá dòng: dòng DC của mỗi mô-đun gồm cả dòng trao đổi giữa các mô-đun nên bù tải trực tiếp thành hồi tiếp dương |
| Trình tự vào bus | – | Mô-đun vào sau khi bus chung đang mang tải tự đưa bus của mình về đúng áp bus chung trước khi đóng K3 (nếu không, chênh áp do droop có thể vượt ngưỡng 20 V và báo lỗi nạp mềm DC) |

Một mô-đun chạy riêng: đặt `droop_v = 0`, `ff_tau = 0` (các kịch bản so với bảng mô phỏng ở mục 3 chạy như vậy, và với `ff_a = 0,05` như `sim_afe.py`).

**Kết quả 4 mô-đun** (tải 0 → +200 kW → −200 kW tức thì → +50 kW; sai số đo áp bus +0,3 / −0,3 / +0,1 / 0 %; `test/ket-qua/song-song-*.md`):

| Kịch bản | Kết quả | Bus chung [V] | Công suất từng mô-đun ở 200 kW [kW] | Lệch lớn nhất so với trung bình |
|---|---|---|---|---|
| droop 22 V (mặc định), tải nhảy bước | 4 mô-đun RUN, không lỗi, THD 0,3–0,7 %, dòng đỉnh 143 A | 1 065 – 1 136 | 43,9 / 57,2 / 48,4 / 50,7 | 7,1 kW (trả lưới 7,8 kW) |
| như trên, tải dốc 40 MW/s | không lỗi | 1 072 – 1 123 | như trên | 7,1 kW |
| như trên, lưới 342 V có méo | không lỗi, dòng đỉnh 169 A | 1 063 – 1 136 | 44,7 / 54,9 / 49,2 / 51,5 | 5,4 kW |
| droop 22 V, sai số đo ±1 % (chưa hiệu chuẩn) | không lỗi nhưng chia tải kém; ở 50 kW một mô-đun trả lưới 7,6 kW trong khi mô-đun khác chỉnh lưu 38,9 kW | 1 063 – 1 133 | 36,9 / 57,2 / 48,9 / 57,2 | 13,1 kW (trả lưới 19,7; tải nhẹ 26,4) |
| droop 11 V | không lỗi, chia tải kém hơn | 1 067 – 1 142 | 40,6 / 57,2 / 49,0 / 53,3 | 9,5 kW (trả lưới 13,3) |
| không droop | không lỗi nhưng các mô-đun chạm giới hạn; ở 50 kW tổng: −57,8 / +57,2 / +9,4 / +41,4 kW (công suất chạy vòng) | 1 064 – 1 150 | 28,7 / 57,2 / 57,2 / 57,2 | 21,4 kW (tải nhẹ 70,4) |
| droop 22 V, bù tải không lọc | không cắt nhưng **dao động khi trả lưới: THD tới 16,7 %, PF 0,89** (với `ff_a` 0,05 cũ: cả 4 mô-đun cắt, bus tới 1 206 V) | 1 072 – 1 131 | – | – |
| mất 1 mô-đun (EPO) khi đang mang 150 kW | 3 mô-đun còn lại nhận tải (43,3 / 56,9 / 50,1 kW), không lỗi | 1 073 – 1 101 | – | 6,8 kW |
| mô-đun thứ 4 vào khi 3 mô-đun đang mang 150 kW | vào được, không lỗi; sau đó 31,4 / 44,9 / 35,8 / 38,1 kW | 1 065 – 1 100 | – | 7,4 kW |

Mô-đun có số đo áp bus thấp nhất nhận nhiều tải nhất và chạm giới hạn công suất (57 kW) trước; giới hạn này giữ nó không quá tải.

**Một mô-đun chạy với mặc định hiện tại** (droop + lọc bù tải + `ff_a` 0,01, biến áp 6 %, lưới 342 V có méo, đảo chiều 100 kW tức thì): không lỗi, bus 1 065–1 136 V (cài đặt một mô-đun riêng: 1 080–1 124 V), dòng đỉnh 152 A (riêng: 173 A), THD 1,38 % ở 50 kW. Lưới cứng không biến áp: THD 0,70 %, bus 1 073–1 129 V, đỉnh 117 A. Tách đảo: 115 ms (hệ số phẩm chất 1), 132 ms (hệ số 2,5), 16 ms ở 12,5 kW.

**Hệ quả và giới hạn:**

- **Hiệu chuẩn đo áp bus là bắt buộc.** Lệch chia tải ≈ (sai số đo áp giữa hai mô-đun) / 22 V × 50 kW: 0,3 % → ~7 kW; 1 % → tới 26 kW và có công suất chạy vòng ở tải nhẹ. Cần hiệu chuẩn từng mô-đun về ≤ 0,3 % khi xuất xưởng, hoặc thêm khâu cân bằng chậm qua CAN (chưa làm).
- **Áp bus đổi theo tải** trong dải 1 078–1 122 V xác lập; quá độ 1 063–1 136 V khi 4 phía AC độc lập, **1 058–1 142 V với biến áp lõi chung có 25 % điện kháng rò ở sơ cấp** (mục 11.2). Tầng DC/DC phải chạy được trong dải này. Dải cho phép theo yêu cầu là 1 050–1 150 V nên còn dư ít.
- **Công suất khả dụng của cụm nhỏ hơn 4 × 50 kW** một lượng bằng độ lệch chia tải (với hiệu chuẩn 0,3 %: mô-đun nặng nhất chạm 57 kW khi tổng ~200 kW).
- **Bốn pack chung một mạng nổi:** một điểm chạm đất ở bất kỳ pack hay mô-đun nào là sự cố của cả cụm; chỉ dùng **một** bộ giám sát cách điện cho cả mạng, và BMS của 4 pack cùng đo cách điện sẽ ảnh hưởng nhau. Firmware AC→DC không đo cách điện; việc cắt khi cách điện thấp phải do bộ giám sát và bộ điều khiển trạm ra lệnh (dừng cả 4 mô-đun).
- **Khi một mô-đun dừng hoặc lỗi:** nó khoá xung, mở K3/K4 rồi mới xả bus riêng của nó; bus chung không bị xả. Trong ~30 ms trước khi K3 mở, tụ của nó vẫn nối vào bus chung (mô hình bỏ qua đoạn này). Mô-đun lỗi do chốt cứng không phân biệt được nguyên nhân (mục 8). Bộ điều khiển trạm phải giảm tải tổng xuống theo số mô-đun còn chạy (`PAvail` của từng mô-đun).
- **Chống tách đảo với 4 mô-đun** cùng bơm dòng phản kháng: chưa mô phỏng.
- **Điểm giữa bus** của 4 mô-đun nối chung hay để riêng: phiên thiết kế chưa chốt; mô phỏng để riêng.
- Cảm biến áp cổng DC phải đo được áp bus chung khi K3/K4 còn mở (firmware dùng số đo này để nhận biết bus đang sống).

### 11.2 Biến áp: một máy 250 kVA, 4 cuộn thứ cấp 63 kVA (anh Hoài chốt 13/12/2026) – mô phỏng lõi chung

Mô hình (`test/plant4.py`, dùng bởi `run_parallel.py --xf Lc,Rc,Ls,Rs`): lưới → điện kháng rò **chung** Lc (sơ cấp + lưới nhà máy, mang dòng cả 4 mô-đun) → nút chung → điện kháng rò **riêng** Ls của từng thứ cấp → mô-đun. `test_plant4.py` kiểm mô hình này trùng tuyệt đối với `plant.py` khi Lc = 0, và trùng với một mô-đun có Lg = Ls + Lc. Chưa có số của nhà cung cấp; các mức ghép dưới đây là giả định. Lưới nhà máy lấy 50 µH.

**Điểm chính: phần rò chung bị nhân 4.** Khi 4 mô-đun cùng mang tải, mỗi mô-đun thấy điện kháng phía lưới = Ls + 4 × Lc. Thử riêng một mô-đun với mô hình gốc (droop bật): với `ff_a` = 0,05 ổn định tới 640 µH, 760 µH THD 12 %, từ 850 µH cắt; với `ff_a` = 0,01 ổn định tới ~1 000 µH (1 300 µH: THD 2–6 %, lưới thấp thì cắt; 1 700 µH cắt).

**`ff_a` đổi từ 0,05 sang 0,01 (anh Hoài chốt 13/12/2026).** Tham số này là hệ số bộ lọc của tín hiệu bù áp lưới (từ ~255 Hz xuống ~51 Hz). Giá trị 0,05 lấy từ `sim_afe.py` của phiên thiết kế; phiên thiết kế nên kiểm lại 0,01 trong mô phỏng của mình. Các kịch bản tham chiếu ở mục 3 vẫn đặt 0,05 để so với bảng mô phỏng.

Kết quả 4 mô-đun, điện áp ngắn mạch sơ–thứ 4 % (320 µH trên 63 kVA), lưới 50 µH, tải 0 → +200 kW → −200 kW → +50 kW:

| Phần điện kháng rò ở sơ cấp | Lc + Ls [µH] | `ff_a` 0,05 (cũ) | `ff_a` 0,01 (mặc định hiện tại), lưới 400 V | `ff_a` 0,01, lưới 342 V có méo |
|---|---|---|---|---|
| 0 % (chỉ chung lưới; cũng là trường hợp 4 biến áp rời) | 50 + 320 | chạy tốt | không lỗi, THD ≤ 0,6 %, bus 1 064–1 137 V, đỉnh 145 A | không lỗi, đỉnh 171 A |
| 25 % | 130 + 240 | chạy nhưng THD 4,9–6,5 %, PF 0,95–0,97 | không lỗi, THD ≤ 0,5 %, bus 1 060–1 142 V, đỉnh 154 A | không lỗi, bus 1 058–1 142 V, đỉnh **181 A** |
| 50 % | 210 + 160 | **cắt lúc nâng bus** | không lỗi, THD ≤ 0,5 %, bus 1 056–1 146 V, đỉnh 162 A | không lỗi nhưng đỉnh **189 A** (ngưỡng chốt cứng 190 A – hết dư) |
| 75 % | 290 + 80 | cắt lúc nâng bus | không lỗi, THD ≤ 0,9 %, bus 1 052–1 150 V (sát biên) | **cả 4 mô-đun cắt quá dòng** khi đảo chiều |
| 100 % | 370 + 0 | cắt | không cắt nhưng không dùng được: THD 5–8 %, PF 0,95–0,97, bus 1 049–1 156 V | chưa thử |

Với 25 % ở sơ cấp, cả 9 kịch bản của mục 11.1 đều chạy lại không lỗi (mất một mô-đun: bus 1 071–1 100 V; mô-đun vào bus đang mang tải: 1 062–1 100 V; tải dốc: 1 070–1 123 V). Chia tải DC không đổi (lệch ~7 kW). Điện áp ngắn mạch 6 % với `ff_a` 0,05: cả ba mức 25 / 50 / 75 % đều cắt; với 0,01 chưa thử. Kết quả: `test/ket-qua/song-song-*rieng*.md`, `*chung*.md`.

**Yêu cầu nên ghi cho nhà cung cấp biến áp:**

- Điện áp ngắn mạch từng cặp sơ cấp–thứ cấp: 4 % trên 63 kVA (không lấy 6 %).
- Phần điện kháng rò chung (phía sơ cấp) không quá 25 % của giá trị trên. Cách ghi đo được: **điện áp ngắn mạch giữa hai thứ cấp bất kỳ ≥ 1,5 lần điện áp ngắn mạch sơ cấp–thứ cấp** (cùng cơ sở 63 kVA); càng gần 2 lần càng tốt.
- Báo giá phải ghi cả hai giá trị đo để chạy lại mô phỏng.

**Chưa mô phỏng:** ghép từ giữa các thứ cấp ngoài mô hình chữ T (điện kháng rò giữa từng cặp thứ cấp không đều), bão hoà lõi, chống tách đảo với lõi chung, điện kháng lưới nhà máy khác 50 µH (phần này cũng bị nhân 4).

## 12. Lưu tham số và hiệu chuẩn (thêm 13/12/2026 theo yêu cầu của anh Hoài)

Mục đích: đổi cài đặt và hệ số hiệu chuẩn mà không biên dịch lại, và giữ được sau khi tắt nguồn. Đây là nền cho việc chọn ứng dụng (mục 13), bộ ngưỡng lưới theo từng nước, và hiệu chuẩn đo áp bus ≤ 0,3 % mà chia tải 4 mô-đun cần (mục 11.1).

**Cách hoạt động**

- **Bảng tham số** (`src/core/afe_nvm.c`): 58 mục, mỗi mục có mã 16 bit, kiểu, giới hạn nhỏ nhất / lớn nhất. Gồm định mức lưới (điện áp 380–480 V, tần số 50–60 Hz), chọn ứng dụng, hệ số điều khiển, ngưỡng và thời gian bảo vệ lưới, nhiệt độ, quạt, và 10 hệ số hiệu chuẩn (một hệ số cho mỗi kênh đo nhanh, cho phép 0,90–1,10). Danh sách đầy đủ: cuối file `can/bang-ban-tin.md`.
- **Cố ý không cho chỉnh qua CAN:** ngưỡng quá dòng, quá áp bus, thông số mạch lực, thời gian trình tự contactor. Muốn đổi phải biên dịch lại.
- **Qua CAN** (bản tin `ParReq` 0x580+n, `ParRsp` 0x600+n): đọc, đọc theo chỉ số (để công cụ tự liệt kê), ghi, lưu, về mặc định. Ghi / lưu / về mặc định chỉ được khi đã mở khoá (khoá tự đóng sau 60 s), mô-đun đang STANDBY hoặc FAULT và không có lệnh chạy. Giá trị ngoài giới hạn bị từ chối.
- **Bản lưu:** đầu 16 byte (dấu hiệu, phiên bản, số mục, số thứ tự, CRC32) + mỗi mục 8 byte; hiện 480 byte. Mục có mã lạ, sai kiểu hoặc ngoài giới hạn bị bỏ qua và giữ mặc định, nên firmware mới đọc được bản lưu cũ và ngược lại.
- **Hai ô A/B** trong flash trong của STM32G474 (2 trang 2 kB cuối bank 2), ghi luân phiên: mất điện lúc đang ghi vẫn còn bản cũ. Không cần thêm linh kiện.
- **Chưa có bản lưu hợp lệ** (chip mới, flash hỏng): chạy bằng mặc định và báo cảnh báo `NVM_DEFAULT`; bit `NvmValid` trong bản tin Status = 0. Bộ điều khiển trạm nên coi mô-đun này là chưa hiệu chuẩn.
- **Đổi định mức lưới** (điện áp, tần số): bộ khoá pha tự khởi động lại, chỉ khi đang khoá xung.

**Quy trình hiệu chuẩn đo áp bus (đề xuất):** cấp một điện áp DC chuẩn vào bus với mô-đun ở STANDBY, đọc `Vbus` và `Vout` trên CAN, ghi hệ số = (giá trị chuẩn / giá trị đọc) × hệ số cũ vào mã 0x1006, 0x1007, 0x1009, rồi lưu. Cần phiên thiết kế cho điểm đo chuẩn.

**Đã test trên máy tính** (`test/test_nvm.py`, 11 / 11 đạt): bảng trong mã C khớp `bang-ban-tin.md`; đọc / liệt kê; khoá ghi, giới hạn, giá trị NaN; cấm ghi khi đang chạy; lưu → khởi động lại → nạp đúng; bản lưu hỏng 1 bit, cắt ngắn, flash trắng đều bị từ chối; chọn ô A/B kể cả khi tràn số thứ tự; bản lưu của phiên bản khác; ghi flash lỗi; hệ số 1,003 làm số đo áp bus tăng đúng 0,30 %; đổi định mức sang 480 V / 60 Hz rồi khởi động tới RUN (mô hình hành vi, **không** có mạch lực).

**Chưa làm / chưa kiểm:**

- `hal_flash.c` (mở khoá, xoá trang, ghi, đọc lại) chỉ mới biên dịch được cho Arm, viết theo trí nhớ về RM0440: **chưa chạy trên chip**, phải đối chiếu tài liệu ST. File liên kết phải để trống 2 trang này; chip phải ở chế độ hai bank.
- Trong ~25 ms ghi flash, tác vụ 1 ms bị trễ (ngắt 32 kHz vẫn chạy). Chỉ xảy ra khi khoá xung.
- 60 Hz / 480 V mới thử ở mức trình tự; **chưa chạy vòng kín với mạch lực ở 60 Hz**, và phần cứng có chịu được 480 V hay không do phiên thiết kế trả lời.
- Chưa có công cụ phía máy tính để ghi tham số hàng loạt; chưa có bộ ngưỡng dựng sẵn theo từng nước.

## 13. Ứng dụng P/Q cho PCS và lệnh công suất phản kháng (thêm 13/12/2026)

**Hai ứng dụng, chọn bằng tham số `app_mode` (mã 0x0110, lưu trong flash):**

| `app_mode` | Ai giữ áp bus DC | AC→DC làm gì |
|---|---|---|
| 0 – giữ bus (mặc định) | AC→DC | Bộ sạc / trạm test pack như trước; công suất do tải phía DC quyết định |
| 1 – P/Q | Nguồn phía DC (tầng DC/DC hoặc pin) | Bám lệnh P và Q từ bộ điều khiển trạm |

- **Lệnh:** bản tin `PQCmd` (0x680+n, chu kỳ 100 ms): `PSet` (dương = sạc, lưới → bus) và `QSet` (dương = phát ra lưới), bước 0,01 kW / kvar. **`QSet` có tác dụng ở cả hai ứng dụng**; `PSet` chỉ khi `app_mode` = 1.
- **Dốc lệnh:** `pq_ramp` 500 kW/s (0 → định mức trong 0,1 s). Khi chuyển sang P/Q, lệnh bắt đầu từ công suất đang có nên không giật.
- **Giới hạn:** `PLimRect`, `PLimRegen`, `Mode` của bản tin Cmd và giảm công suất theo nhiệt vẫn có hiệu lực. Dòng đỉnh tổng bị kẹp ở 135 A, chia giữa P và Q theo `q_prio` (mặc định ưu tiên P).
- **Cửa sổ áp bus** (`pq_vbus_lo` 1 040 V, `pq_vbus_hi` 1 160 V, vùng bóp 20 V): nếu nguồn DC không nhận / cấp đủ công suất, áp bus trôi tới mép cửa sổ thì lệnh P bị bóp dần về 0 và đảo chiều ngoài cửa sổ, nên mô-đun tự giữ bus thay vì cắt quá / thấp áp. Có cảnh báo `PQ_BUS_LIMIT`.
- **Mất `PQCmd` quá 500 ms:** P và Q về 0 theo dốc, cảnh báo `PQ_CMD_LOST`, máy vẫn chạy. Mất bản tin Cmd vẫn là lỗi dừng máy như cũ.
- **Dừng máy:** lệnh P về 0 theo dốc rồi mới khoá xung.
- **Trình tự khởi động không đổi:** mô-đun tự nâng bus lên giá trị đặt, khớp áp với bus DC đang sống, đóng K3, rồi mới chuyển sang bám P/Q.

**Vòng kín với mạch lực chuyển mạch** (`test/run_pq.py`; nguồn DC = 1 100 V nối tiếp 0,5 Ω có giới hạn dòng; kết quả `test/ket-qua/pq-*.md`). Chuỗi lệnh: sạc 50 kW → xả 50 kW → xả 40 kW + phát 30 kvar → 0 kW + hút 30 kvar → sạc 50 kW + phát 30 kvar.

| Kịch bản | Kết quả | P đo so với lệnh | Q đo so với lệnh | THD khi mang tải | Bus [V] | Dòng đỉnh |
|---|---|---|---|---|---|---|
| Lưới cứng 400 V | không lỗi | lệch ≤ 0,07 kW | cao hơn ~1 kvar | 0,5–1,2 % | 1 076–1 122 | 125 A |
| Qua biến áp 4 % (370 µH) | không lỗi | lệch ≤ 0,05 kW | cao hơn ~1 kvar | 0,4–0,8 % | 1 076–1 122 | 124 A |
| Biến áp 4 %, lưới 342 V có méo | không lỗi; 50 kW + 30 kvar chạm giới hạn dòng → Q còn 28,1 kvar | lệch ≤ 0,14 kW | như trên | 0,5–1,1 % | 1 076–1 123 | 141 A |
| Như trên, ưu tiên Q | không lỗi; 50 kW + 30 kvar → P còn 48,6 kW, Q đủ | – | – | 0,5–1,1 % | 1 076–1 123 | 142 A |
| Nguồn DC yếu (chỉ nhận / cấp 22 kW) | không lỗi; lệnh ±50 kW tự bóp còn +23,1 / −20,9 kW | – | đủ | 0,8–1,3 % | 1 048–1 151 | 80 A |
| Mất nguồn DC khi đang sạc 50 kW | **không cắt**; P về 0, bus đứng ở 1 160 V (lệnh sạc) hoặc 1 040 V (lệnh xả); Q vẫn chạy đủ | – | đủ | – | 1 038–1 163 | 105 A |

Bus 1 076–1 122 V ở ba dòng đầu là do điện trở 0,5 Ω của nguồn DC trong mô hình (50 kW × 0,5 Ω / 1 100 V ≈ 23 V), không phải do firmware.

**Test logic** (`test/test_pq.py`, 8 / 8 đạt, không có mạch lực): Q ở ứng dụng giữ bus; bám lệnh P và thời gian dốc; giới hạn của trạm; mất `PQCmd`; kẹp lệnh ngoài dải; cửa sổ áp bus; chia giới hạn dòng giữa P và Q; dừng máy khi đang mang tải.

**Giới hạn và việc chưa làm:**

- **Q đo cao hơn lệnh khoảng 1 kvar** ở mọi mức: đó là tụ lọc 20 µF phía lưới, firmware chưa bù.
- Đây là PCS **bám lưới**. **Chưa có** chạy độc lập tạo lưới, và chưa có các chức năng hỗ trợ lưới mà tiêu chuẩn EU / Mỹ yêu cầu: vượt qua sụt áp, tự điều chỉnh Q theo điện áp, giảm P theo tần số, tự đóng lại. Lệnh P, Q hiện do bộ điều khiển trạm tính và gửi xuống.
- Chưa mô phỏng P/Q với 4 mô-đun song song, với biến áp lõi chung, và chống tách đảo khi đang phát Q.
- Nguồn DC trong mô hình là nguồn áp lý tưởng có điện trở; chưa có vòng điều khiển thật của tầng DC/DC. Cửa sổ áp bus của AC→DC và vòng giữ bus của DC/DC phải được chỉnh cho khớp khi có thiết kế DC/DC.
- Đo tại điểm đo áp lưới của mô-đun (sau biến áp); công suất tại điểm đấu nối nhà máy lệch thêm phần tổn hao và điện kháng biến áp.

**Phần giữ bus không đổi sau khi thêm mục 12 và 13:** chạy lại 13 kịch bản một mô-đun, 3 phép thử tách đảo (115 / 132 / 16 ms) và 18 kịch bản 4 mô-đun (AC độc lập + lõi chung 25 %): mọi con số trùng với trước khi sửa; khác biệt duy nhất là cảnh báo mới `NVM_DEFAULT` (0x200) vì mô hình không có bản lưu.

## 14. Đối chiếu trình tự với contactor DC mới (K3, K4 = TE ECP150BHBADA, anh Hoài chọn 13/12/2026)

> **Đã lỗi thời từ mục 17:** anh Hoài chọn phương án đóng cắt B; K3/K4 chưa chốt mã. Bảng dưới chỉ còn giá trị tham khảo cho ECP150B.

Số liệu do phiên thiết kế đọc từ datasheet TE; phiên firmware chưa tự đọc datasheet. Không đổi mã.

| Yêu cầu của contactor | Firmware hiện tại | Kết luận |
|---|---|---|
| Không đóng K3 và K4 cùng lúc (mỗi cuộn hút 50 W trong ~0,2 s) | K4 đóng trước; K3 chỉ đóng sau ít nhất 270 ms và khi áp hai phía lệch < 20 V | Đạt. `ss_dc_min_ms` nâng từ 100 lên 250 ms (anh Hoài chốt 13/12/2026); khởi động chậm thêm 0,15 s |
| Cấp điện cuộn dạng bậc, không PWM, giữ ≥ 0,2 s | Ngõ ra rơ-le là mức logic, không PWM | Đạt. Lệnh dừng đến trong 0,2 s đầu sẽ nhả cuộn sớm: chưa chặn |
| Đóng ≤ 50 ms, nhả ≤ 20 ms | Lỗi lệch tiếp điểm phụ sau `aux_fb_ms`; khi dừng chờ thêm 20 ms sau khi tiếp điểm phụ nhả | Đạt: `aux_fb_ms` = 200 ms, gấp 4 lần thời gian đóng tối đa |
| Cắt được 150 A ở 1 500 V (2 500 lần) | Dừng bình thường: hạ tải, khoá xung rồi mới mở (cắt gần 0 A). Lỗi: mở ngay dưới tải | Đạt; mỗi lần dừng do lỗi khi đang mang tải tiêu một lần trong 2 500 lần cắt |
| Tiếp điểm phụ không phải loại gương | Firmware dùng tiếp điểm phụ để phát hiện dính tiếp điểm | **Giới hạn:** tiếp điểm chính dính mà tiếp điểm phụ vẫn nhả thì firmware không biết. Bù lại bằng so áp `Vout` với bus sau khi mở (chưa viết) |

Nếu K5 (nạp) cũng đổi sang ECP150B thì hiện K4 và K5 được đóng **cùng một mili-giây** ở bước nạp mềm DC, phải tách ra. Nếu K6 (xả) thành loại thường mở thì logic xả phải đảo và mất tính "mất điện là tự xả". Hai mục này chờ anh Hoài quyết, chưa sửa.

## 15. Rơ-le xả K6 không được nối điện trở xả vào bus đang có nguồn nuôi (sửa 13/12/2026)

> **Cập nhật ở mục 17:** K6 nay là rơ-le thường MỞ, nên logic dưới đây đã đảo mức (cấp điện = xả). Nguyên tắc hai lớp chặn giữ nguyên.

**Lỗi (bản review độc lập R32a phát hiện, phiên firmware đã kiểm lại và thấy đúng):** ở trạng thái FAULT firmware nhả K6 ngay, tức nối điện trở xả 1 kΩ vào bus mà không chờ K3/K4 báo mở. Nếu K3/K4 dính trong khi các mô-đun khác còn giữ bus DC chung 1 100 V, điện trở chịu khoảng 1,2 kW liên tục, trong khi nó chỉ được chọn để chịu xung xả tụ (~0,9 kJ). INIT, STANDBY và DISCHARGE cũng có cùng lỗi.

**Sửa (`afe_seq.c`, hàm `idle_k6`, dùng chung cho INIT, STANDBY, DISCHARGE, FAULT):**

1. Tiếp điểm phụ K3 hoặc K4 còn báo đóng → giữ K6 hút (không xả). Lỗi dính tiếp điểm `KDC_FB` vẫn do phần bảo vệ báo như cũ.
2. Đang xả mà áp bus không tụt (hết cửa sổ 0,5 s áp còn trên 85 % áp đầu cửa sổ) → ngắt xả, báo lỗi `DISCHARGE`, giữ tới khi xoá lỗi. Lớp này không dựa vào tiếp điểm phụ, nên vẫn có tác dụng khi tiếp điểm phụ không phải loại gương, hoặc khi K1 dính và lưới nuôi bus qua diode.

K1…K5 vẫn nhả ngay khi có lỗi như trước; chỉ lệnh K6 thay đổi. Lệnh K6 nay nằm ở một hàm, nên nếu K6 đổi thành loại thường mở thì chỉ phải đảo mức ở hàm này và ở lớp HAL.

**Mô phỏng mạch xả** (`test/spice/xa_bus.cir`, chạy bằng ngspice đi kèm KiCad; netlist không dùng lệnh riêng của ngspice nên mở được bằng LTspice, nhưng **chưa chạy bằng LTspice** vì máy chưa cài):

| Tình huống | Kết quả |
|---|---|
| Xả bình thường, tụ 1 500 µF từ 1 100 V | Sau 0,5 s còn 788 V (72 %); xuống 60 V sau 4,37 s; điện trở nhận 907 J |
| Firmware cũ, K3/K4 dính trên bus chung | 1 210 W liên tục; 12,1 kJ trong 10 s |
| Firmware mới, tiếp điểm chính dính nhưng tiếp điểm phụ báo mở | Xả thử 0,5 s rồi ngắt; điện trở nhận 605 J |

Ngưỡng 85 % nằm giữa 72 % (xả bình thường) và 100 % (bus bị nuôi).

**Test mới** (`test/test_seq.py`): FAULT khi K3 dính trên bus chung → điện trở xả nối vào bus 0 ms; bus bị nuôi mà tiếp điểm phụ báo mở → ngắt sau 499 ms, lỗi `DISCHARGE`, xoá lỗi thì thử lại đúng một cửa sổ; FAULT bình thường → xả xuống dưới 60 V sau 4,35 s, không báo nhầm. Các test cũ kiểm "nhả hết cuộn dây khi lỗi" được sửa thành: K1…K5 nhả ngay, K6 chỉ được giữ khi K3/K4 chưa mở.

**Giới hạn còn lại:**

- Mất nguồn điều khiển hoặc hở vòng EPO thì K6 thường đóng tự nối điện trở xả dù K3/K4 dính; phần mềm không chặn được, phiên thiết kế đã được báo.
- Mỗi lần xoá lỗi khi bus còn bị nuôi tốn thêm một lần xả thử ~0,6 kJ. Cần phiên thiết kế xác nhận điện trở xả chịu được, và chịu được mấy lần liên tiếp.
- Khi đã ngắt xả vì bus bị nuôi, tụ bus của mô-đun vẫn mang điện: trạng thái này phải được báo rõ cho người vận hành (hiện chỉ có mã lỗi `DISCHARGE` / `KDC_FB`).
- Ngưỡng 0,5 s / 85 % tính theo 1 kΩ × 1 500 µF; đổi điện trở xả hay tụ bus thì phải tính lại (`discharge_chk_ms`, `discharge_chk_ratio`).

## 16. Thay đổi phần cứng đã được báo, firmware CHƯA làm

- Giám sát nguồn: MON_24V = PA2, MON_15V = PA3 (phiên thiết kế báo 13/12/2026). Chưa đọc; số kênh ADC của PA3 phải tự kiểm trong datasheet trước khi viết.
- Hướng đóng cắt mới (rơ-le hàn bo, chỉ đóng / mở khi dòng đã về 0, sự cố do cầu chì cắt): trình tự dừng do lỗi hiện mở K1/K3/K4 ngay dưới tải; phải đổi thành khoá xung → chờ dòng dưới ngưỡng (có thời gian chờ tối đa) → mở. Chờ mã rơ-le và kiểu cuộn dây. Khi đó mục 14 (đối chiếu ECP150B) và trễ `ss_dc_min_ms` 250 ms phải xem lại.
- Quạt Sanyo Denki 9GV1224P1J01 (PWM 25 kHz, 2 xung/vòng) khớp giá trị firmware đang dùng; phần đo tốc độ quạt (PB5) vẫn chưa viết.
- Sau khi nâng `ss_dc_min_ms` lên 250 ms đã chạy lại toàn bộ 40 kịch bản dài: không kịch bản nào có lỗi mới; số liệu chỉ lệch ở chữ số cuối (THD lệch tới ~0,15 điểm %, dòng đỉnh lệch 1 A) do thời điểm bắt đầu dời 150 ms; tách đảo 116 / 133 / 16 ms.

## 17. Phương án đóng cắt B (anh Hoài chọn 13/12/2026): K1 rơ-le hàn bo, K6 thường mở

Theo thông báo của phiên thiết kế (schematic đã đổi). Số liệu rơ-le do phiên thiết kế cung cấp; phiên firmware chưa tự đọc datasheet.

| Thay đổi phần cứng | Firmware đã làm | Còn mở |
|---|---|---|
| K1 = 3 rơ-le Omron G9KA-1A, **không cắt được dưới tải** | Mọi lệnh mở K1 (dừng bình thường lẫn lỗi) chỉ phát sau khi đã khoá xung và đỉnh dòng pha < 5 A liên tục 5 ms; chờ tối đa 200 ms, hết thời gian thì vẫn mở và báo lỗi `K1_FB` | Hở vòng dừng khẩn thì phần cứng cắt nguồn cuộn, K1 nhả ngay dưới tải: phần mềm không trì hoãn được. Dòng qua tụ lọc 20 µF (~1,5 A) vẫn chạy qua K1 lúc mở, cảm biến không thấy |
| K1 **không có tiếp điểm phụ** | Tham số `k1_aux_en` = 0: trạng thái K1 được ước lượng theo lệnh + 50 ms. Bit `K1Aux` trên CAN nay là ước lượng. K1 không đóng → bus không nâng được sau khi K2 mở → lỗi `BUS_RAMP` (sau ~2,3 s) | **K1 dính không được phát hiện trực tiếp**; chỉ lộ ra gián tiếp khi xả bus mà áp không tụt (lỗi `DISCHARGE`). 50 ms chưa đối chiếu datasheet |
| Cuộn K1 cần hạ áp giữ 45 % | Chưa làm | Mạch chưa thiết kế |
| K6 = rơ-le **thường mở** G9KJ-1A, cấp điện = xả | Đảo mức lệnh K6: chỉ đóng khi xung đã khoá, K1 đã mở (ước lượng), tiếp điểm phụ K3/K4 báo mở; bắt đầu xả khi bus ≥ 60 V, chỉ nhả khi bus < 40 V; không cho khởi động khi còn đang xả | Mất nguồn điều khiển: bus chỉ xả chậm qua điện trở cân bằng (~7 phút) |
| K6 chỉ được nhả khi bus < 40 V | Đúng trong vận hành bình thường | **Mâu thuẫn chưa giải quyết:** lớp chặn "bus bị nuôi" (mục 15) nhả K6 sau 0,5 s khi bus vẫn 1 100 V, tức bắt rơ-le cắt ~1,1 A DC. Hiện giữ lớp này (chấp nhận hỏng rơ-le xả thay vì đốt điện trở 1,2 kW liên tục); tắt được bằng `discharge_chk_ms` = 0. Chờ phiên thiết kế quyết |
| Nguồn cổng +15 / −5 V | Không có ngưỡng nào phụ thuộc | – |
| PA2 = MON_24V, PA3 = MON_DRV (đều 24 V → 2,18 V) | Chưa đọc | Hết bit lỗi (32/32) và bit cảnh báo (16/16) trên CAN: cần thêm bản tin mới để báo |
| K3/K4 có thể là loại 1 000 V → trần bus ~880 V khi chạy thử | Chưa làm | Không chỉ là đổi tham số: ngưỡng thấp áp bus 900 V, cửa sổ P/Q 1 040–1 160 V, giới hạn lệnh áp 1 000–1 100 V và các ngưỡng quá áp cứng đều gắn với 1 100 V |

Giao thức CAN lên phiên bản 2 (`ProtoVer`): bit `K6Cmd` đảo nghĩa (1 = đang xả), `K1Aux` là ước lượng.

**Test mới** (`test/test_seq.py`, 4 test): lỗi khi dòng còn 60 A → K1 giữ suốt 80 ms, mở 5 ms sau khi dòng về 0, K6 chỉ đóng 50 ms sau lệnh mở K1; dòng không về 0 → K1 mở sau 202 ms và báo `K1_FB`; thứ tự dừng bình thường khoá xung → K3/K4 mở → K1 → K6 → K6 nhả ở 40 V; lệnh chạy khi đang xả phải chờ K6 nhả. Mô hình test được sửa cho khớp: K1 không có tín hiệu phản hồi, K6 cấp điện mới xả, dòng về 0 khi khoá xung.

**Chạy lại sau khi sửa:** 82 / 82 test đơn vị; Arm 17 / 17 file, 0 cảnh báo; 4 kịch bản vòng kín (một mô-đun, tách đảo 116 ms, 4 mô-đun mất một, P/Q mất nguồn DC) không lỗi mới, khởi động chậm thêm 20 ms. **Chưa chạy lại toàn bộ 40 kịch bản dài.**

## 18. Bus DC 880 V (anh Hoài chốt 13/12/2026) và giám sát bù tải (yêu cầu 10c)

> **Các mục 1–17 còn ghi số theo bus 1 100 V** (điện áp bus, ngưỡng, kết quả mô phỏng). Số có hiệu lực là ở mục này. Kết quả 1 100 V cũ không còn trong `test/ket-qua/`.

Lý do đổi: contactor DC K3/K4/K5/K6 nay là TE ECK100B 1 000 V; pack cao nhất dưới 800 V.

### 18.1 Tham số đã đổi

| Tham số | Bus 1 100 V | Bus 880 V | Nguồn |
|---|---|---|---|
| Điểm đặt bus `vdc_ref_nom` | 1 100 V | 880 V | anh Hoài |
| Quá áp phần mềm tổng / mỗi nửa | 1 200 / 600 V | 950 / 475 V | phiên thiết kế (ngưỡng cứng 488 V mỗi nửa, 976 V) |
| Dải lệnh đặt bus qua CAN | 1 050–1 120 V | 840–895 V | đề xuất của phiên firmware |
| Droop chia tải `droop_v` | 22 V | 17,6 V (vẫn 2 %) | đề xuất |
| Thấp áp bus khi chạy | 900 V | 700 V | đề xuất |
| Lệch điểm giữa | 50 V | 40 V | đề xuất |
| Quá dòng DC | 65 A | 77 A (cầu chì 80 A: dự phòng 4 %) | đề xuất |
| Cửa sổ áp bus của P/Q | 1 040–1 160 V | 832–928 V | đề xuất |

Các dòng "đề xuất" chưa được kỹ sư xem xét.

### 18.2 Điện áp bus đỉnh (mô hình, mã cuối, 13/12/2026)

So với ngưỡng cắt phần mềm 950 V / 475 V mỗi nửa, ngưỡng cứng 976 V / 488 V mỗi nửa, định mức contactor 1 000 V. "Bước" = tải nhảy 0 ↔ 50 ↔ −50 kW mỗi mô-đun tức thì; "dốc" = có giới hạn 10 MW/s (yêu cầu 10b).

| Kịch bản | Bus thấp–cao nhất | Nửa bus cao nhất | Kết quả |
|---|---|---|---|
| 1 mô-đun, mặc định, bước (xấu nhất: biến áp 6 %, lưới 342 V méo) | 837–930 V | 466 V | chạy |
| 1 mô-đun, mặc định, dốc 10 MW/s | 849–899 V | 451 V | chạy |
| 4 mô-đun, biến áp riêng, bước (đảo 400 kW) | 838–930 V | 466 V | chạy |
| 4 mô-đun, lõi chung 25 %, bước | 832–937 V | 469 V | chạy |
| 4 mô-đun, lõi chung, lưới 342 V, bước | 828–938 V | 470 V | chạy |
| 4 mô-đun, lõi chung, dốc 10 MW/s | 847–899 V | 451 V | chạy |
| 4 mô-đun, droop 1 %, lõi chung, bước | 833–942 V | 472 V | chạy (cách ngưỡng nửa bus 3 V) |
| 4 mô-đun, mất một mô-đun lúc đang tải | 846–880 V | 443 V | 3 mô-đun còn lại chạy |
| 4 mô-đun, mô-đun thứ 4 vào nóng | 835–880 V | 443 V | chạy |
| 4 mô-đun, **tắt droop**, lõi chung, bước | 829–964 V | 480 V | **cả 4 cắt quá áp** (không phải mặc định) |
| P/Q, nguồn DC mất / yếu | 831–934 V | 470 V | chạy |
| **Mất bù tải**, bước | 787–952 V | 477 V | **cắt quá áp** |
| **Mất bù tải**, dốc 10 MW/s | 790–951 V | 476 V | **cắt quá áp** |
| **Mất bù tải**, dốc 2,5 MW/s | 814–949 V | 475 V | **cắt quá áp** (chạm ngưỡng nửa bus) |

Nhận xét:
- Không kịch bản nào chạm ngưỡng cứng 976 V hay 1 000 V; mức cao nhất là 964 V (biến thể tắt droop).
- Cấu hình mặc định với bước tải tức thì vượt dải 840–920 V và chỉ cách ngưỡng cắt 12 V. Giới hạn dốc 10 MW/s ở tầng DC/DC là điều kiện bắt buộc.
- **Mất bù tải: hạ dốc xuống 2,5 MW/s CHƯA đủ trong mô hình này** (phiên thiết kế mô phỏng được 826–927 V). Khác biệt đã biết: mô hình ở đây có droop (lúc trả lưới điểm đặt lên 897,6 V) và ngưỡng nửa bus 475 V. Chưa tìm nguyên nhân đầy đủ, chưa thử dốc thấp hơn hay ngưỡng 480 V.
- Tách đảo ở 880 V: 115 / 131 / 16 ms (50 kW Qf 1, Qf 2,5, 12,5 kW).

### 18.3 Giám sát bù tải (yêu cầu 10c)

Bù tải lấy từ cảm biến Hall DC của chính mô-đun (Idc × Vbus), không phải tín hiệu CAN. Tác vụ 1 ms so công suất Hall DC với công suất lưới (đều lọc 50 ms); lệch quá `ff_chk_w` = 10 kW trong `ff_chk_ms` = 300 ms, hoặc `ff_load` < 0,5 → cảnh báo `FF_LOST` (bit 16), chốt tới khi tắt xung. Firmware **chỉ báo**, không tự tắt bù tải và không giới hạn được dốc tải. Ngưỡng cảnh báo "tải đổi nhanh" hạ xuống 3 MW/s khi mất bù tải.

Bản tin CAN mới **Diag** (0x700 + địa chỉ, 100 ms, gửi ngay khi đổi): `WarnBits32`, `SlewLimit` (10 hoặc 2,5 MW/s), `FfLost`. Tầng DC/DC phải đọc `SlewLimit`.

Giới hạn: Hall DC chết ở 0 lúc không tải chỉ lộ ra ~300 ms sau bước tải đầu tiên; ngưỡng 10 kW / 300 ms chưa thử với mô hình vòng kín có lỗi cảm biến.

### 18.4 K6 và K1

- K6 nay là contactor TE ECK100B (anh Hoài: "đổi sang ECK100B"): cắt được dòng DC, nên việc nhả K6 khi bus bị nuôi (mục 17) nằm trong định mức. Mã không đổi. Tiếp điểm phụ K5/K6 không nối về vi điều khiển.
- K1 dính: khi lớp "xả mà bus không tụt" tác động và bus đang ở 80–110 % mức chỉnh lưu của lưới thì báo thêm `K1_FB`; cao hơn thì chỉ `DISCHARGE` (nghi K3/K4).
- Mạch xả ở 880 V (ngspice): xuống 60 V sau 4,04 s, 581 J; bus bị nuôi mà không ngắt: 774 W liên tục; firmware ngắt sau 0,5 s: 387 J mỗi lần thử.

### 18.5 Kiểm tra

85 / 85 test đơn vị (trình tự 27, bảo vệ 28); Arm 17 / 17 file, 0 cảnh báo; 43 kịch bản một mô-đun + 3 tách đảo + 6 P/Q + 36 lượt 4 mô-đun chạy lại với mã cuối. Chưa chạy trên chip.


### 18.6 Mất bù tải: thử các mức dốc (13/12/2026, chỉ đổi tham số, mã không đổi)

Nguyên nhân lệch với phiên thiết kế đã rõ: mô phỏng của họ không có droop và không kiểm ngưỡng nửa bus. Một mô-đun, biến áp 6 %, `ff_load` = 0:

| Biến thể | Bus thấp–cao nhất | Nửa bus cao nhất | Kết quả |
|---|---|---|---|
| Dốc 2,5 MW/s (giá trị đang trong mã và yêu cầu 10c) | 814–949 V | 475 V | **cắt quá áp** |
| Dốc 2,5 MW/s, ngưỡng nửa bus 480 V | 814–949 V | 476 V | chạy, cách ngưỡng 950 V 1 V |
| Dốc 2,5 MW/s, droop về 0 | 829–932 V | 468 V | chạy, ngoài dải 840–920 V |
| **Dốc 1 MW/s** | 841–919 V | 461 V | chạy, trong dải |
| Dốc 1 MW/s, droop về 0 | 857–902 V | 452 V | chạy |

Anh Hoài duyệt 1 MW/s ngày 13/12/2026 ("Đồng ý cả hai, làm tiếp đi"; "Đổi 1 MW/s"): `p_slew_ff_lost` = 1 MW/s, yêu cầu 10c đã sửa. Các chỗ ghi 2,5 MW/s ở mục 18.3 đọc là 1 MW/s.

### 18.7 Cập nhật cuối ngày 13/12/2026 (mã cuối)

**4 mô-đun chung bus, cả bốn mất bù tải** (droop 17,6 V, tải 0 ↔ 200 ↔ −200 kW):

| Dốc mỗi mô-đun | Bus thấp–cao nhất | Nửa bus cao nhất | Kết quả |
|---|---|---|---|
| 1 MW/s, biến áp riêng | 839–920 V | 461 V | chạy |
| 1 MW/s, lõi chung 25 % | 839–920 V | 461 V | chạy |
| 2,5 MW/s, biến áp riêng | 812–966 V | 481 V | cả 4 cắt quá áp |
| 2,5 MW/s, lõi chung 25 % | 811–962 V | 479 V | cả 4 cắt quá áp |

Chưa thử: chỉ một trong bốn mô-đun mất bù tải. Ở 1 MW/s các mô-đun còn bật cảnh báo "tải đổi nhanh" (ngưỡng đã hạ còn 1,2 MW/s, dòng trao đổi giữa các mô-đun vượt ngưỡng này) — cảnh báo thừa, chưa xử lý.

**K1 đổi sang Omron G9KA-1A1B-E có tiếp điểm phụ** (anh Hoài duyệt 13/12; thay cho phần "K1 không có tiếp điểm phụ" ở mục 17):
- Ba tiếp điểm phụ thường đóng mắc nối tiếp về chân K1_AUX: chân cao = cả ba tiếp điểm chính mở. Lớp phần cứng (`hal_io.c`) đảo mức, nên trong lõi `AFE_DI_K1_AUX` = 1 nghĩa là "K1 chưa mở hết".
- `k1_aux_en` = 1 (mặc định): K1 không đóng, K1 dính, đứt dây K1_AUX đều báo `K1_FB`. Không phân biệt được pha; một rơ-le không đóng trong khi hai rơ-le kia đóng thì KHÔNG phát hiện được bằng tiếp điểm phụ (lộ ra qua lỗi mất cân bằng / nâng bus).
- K6 chỉ đóng sau khi tiếp điểm phụ báo K1 đã mở. Test: K1 dính lúc dừng → `K1_FB`, K6 đóng 0 ms.
- Thời gian theo datasheet (phiên thiết kế đọc): đóng ≤ 30 ms, nhả ≤ 20 ms. Chế độ không tiếp điểm phụ (`k1_aux_en` = 0, ước lượng 50 ms) vẫn còn và có test.
- Mạch hút–giữ cuộn làm bằng phần cứng; ràng buộc: sau khi hạ lệnh K1 phải chờ ≥ 5 s mới nâng lại → `k1_reclose_ms` = 5 000. Lần khởi động đầu sau cấp nguồn vì vậy chậm tối đa 5 s. Cảnh báo `RESTART_WAIT` và `START_INHIBIT` nay báo độc lập.

**Kiểm tra với mã cuối:** 87 / 87 test đơn vị (trình tự 29, bảo vệ 28); Arm 17 / 17 file, 0 cảnh báo. Toàn bộ kịch bản dài (20 một mô-đun, 3 tách đảo: 116 / 133 / 16 ms, 6 P/Q, 40 lượt 4 mô-đun) chạy với mã có tiếp điểm phụ K1 và 1 MW/s; sau đó chỉ đổi `k1_reclose_ms` 2 → 5 s và cách báo hai cảnh báo chờ, chạy lại 2 kịch bản (một mô-đun mặc định, 4 mô-đun mất bù tải 1 MW/s) cho kết quả giống hệt — **chưa chạy lại đủ sau hai thay đổi nhỏ này**. Chưa chạy trên chip.


### 18.8 Chỉ một trong bốn mô-đun mất bù tải (13/12/2026, mã ở commit 4382baa, chỉ thêm kịch bản)

Mô-đun 2 có `ff_load` = 0, ba mô-đun kia bình thường; droop 17,6 V; tải 0 → 200 → −200 → 50 kW. Kịch bản `mot-mat-bu-tai-*` trong `test/run_parallel.py`.

| Dốc tải (mỗi mô-đun) | Bus thấp–cao nhất (biến áp riêng / lõi chung 25 %) | Nửa bus cao nhất | Kết quả |
|---|---|---|---|
| 1 MW/s (tầng DC/DC đã hạ dốc theo `SlewLimit`) | 857–924 V / 857–923 V | 463 V | cả 4 chạy; vượt dải 840–920 V 3–4 V |
| 10 MW/s (tầng DC/DC chưa hạ dốc) | 843–964 V / 840–966 V | 481 V | **cả 4 cắt quá áp** |
| Bước tức thì | 833–970 V / 827–970 V | 482 V | **cả 4 cắt quá áp** |

Ý nghĩa: chỉ một mô-đun mất bù tải mà tải vẫn đổi ở 10 MW/s thì cả trạm dừng. Tầng DC/DC phải lấy `SlewLimit` nhỏ nhất trong các mô-đun. Firmware cần ~300 ms để phát hiện Hall DC hỏng; một lần đảo tải lớn rơi vào khoảng đó vẫn cắt cả 4. Kịch bản này đặt `ff_load` = 0 (tương đương Hall DC đọc 0 cho bù tải) chứ chưa mô phỏng Hall DC hỏng thật (khi đó droop và bảo vệ quá dòng DC của mô-đun đó cũng sai). Mức cao nhất 970 V còn cách ngưỡng cứng 976 V 6 V.

### 18.9 Cảm biến Hall DC của một mô-đun hỏng thật (13/12/2026, mã firmware không đổi)

Mô hình (`test/run_parallel.py`, kịch bản `hall-*`): 4 mô-đun chung bus, droop 17,6 V; số ADC của Hall DC mô-đun 2 bị thay theo kiểu hỏng, nên bù tải, droop và bảo vệ quá dòng DC của mô-đun đó đều dùng số sai. Tải 0 → 200 kW (0,05 s) → −200 kW (0,30 s) → 50 kW (0,55 s), đổi ở 10 MW/s mỗi mô-đun; tầng DC/DC được mô phỏng là hạ xuống 1 MW/s sau khi có `FfLost`.

**Với mặc định hiện tại (`ff_chk_ms` = 300, tầng DC/DC phản ứng sau 100 ms):**

| Kiểu hỏng | Phát hiện (`FfLost`) | Bus | Kết quả |
|---|---|---|---|
| Đứt tín hiệu, đọc 0 A, từ trước khi có tải | sau 230 ms có tải | 846–968 V | cả 4 cắt quá áp (đảo tải đến trước khi tầng DC/DC kịp hạ dốc) |
| Đọc 0 A, hỏng lúc đang 200 kW, 150 ms trước khi đảo tải | không kịp | 846–968 V | cả 4 cắt quá áp |
| Kẹt ở giá trị cuối, hỏng lúc đang 200 kW | không | 850–966 V | cả 4 cắt quá áp |
| Lệch hệ số, đọc một nửa | không (lệch 25 kW chỉ kéo dài 250 ms) | 847–928 V | chạy |
| Chập lên nguồn (kịch trần) | — | 598–880 V | mô-đun 2 cắt quá dòng DC sau 100 ms; 3 mô-đun còn lại không gánh nổi 200 kW → cắt thấp áp bus |

Kiểu "chập lên nguồn" không riêng gì Hall: mất một mô-đun khi cả cụm đang ở 200 kW thì ba mô-đun còn lại (giới hạn ~66 kW mỗi mô-đun) không giữ được bus; trạm phải giảm tải theo `PAvail`.

**Thử phát hiện nhanh (`ff_chk_ms` = 50, tầng DC/DC hạ dốc 20 ms sau `FfLost`) — chỉ đổi tham số:**

| Kiểu hỏng | Phát hiện | Bus | Kết quả |
|---|---|---|---|
| Đọc 0 A từ trước khi có tải | 30 ms sau khi có tải (trước đó 0,05 s không tải không thấy được) | 860–940 V | cả 4 chạy |
| Đọc 0 A, hỏng lúc đang 200 kW | 68 ms sau khi hỏng | 845–940 V | cả 4 chạy |
| Lệch hệ số, đọc một nửa | 69 ms sau khi có tải | 844–902 V | cả 4 chạy |
| Kẹt ở giá trị cuối | không | 847–966 V | **cả 4 vẫn cắt quá áp** |
| Không hỏng (đối chứng: bước tức thì và dốc 10 MW/s, biến áp riêng và lõi chung) | không báo nhầm | như mục 18.2 | chạy |

Nhận xét:
- Ngưỡng 300 ms quá chậm; 50 ms cứu được 3 trong 4 kiểu hỏng và không báo nhầm trong 4 lượt đối chứng. Chưa thử 50 ms với các kịch bản một mô-đun, P/Q, lưới thấp, vào nóng, mất một mô-đun.
- Kiểu "kẹt ở giá trị cuối" không phát hiện được bằng cách so với công suất lưới cho tới khi tải đổi, mà lúc đó đã muộn. Muốn che cần nguồn thứ hai (ví dụ công suất tầng DC/DC gửi qua CAN, như phiên thiết kế từng đề xuất) hoặc vòng áp chịu được một mô-đun không bù tải.
- Hall đọc 0 khi chưa có tải thì không cách nào thấy; chỉ lộ ra khi có tải.
- Mức cao nhất 968 V, cách ngưỡng cứng 976 V 8 V.

### 18.10 Ngưỡng phát hiện mất bù tải = 50 ms (anh Hoài quyết 13/12/2026: "đổi sang 50 ms"; "Đổi 50 ms")

`ff_chk_ms` mặc định 300 → 50 (`afe_params.c`). Các chỗ ghi 300 ms ở mục 18.3 đọc là 50 ms. Yêu cầu 10c (phiên thiết kế đã sửa): tầng DC/DC phản ứng với `FfLost` trong ~20 ms và lấy `SlewLimit` nhỏ nhất trong các mô-đun chung bus.

**Kiểm báo nhầm** — chạy lại toàn bộ với mặc định mới: 12 kịch bản một mô-đun có bù tải (bước tức thì, dốc 10 MW/s, lưới thấp + méo, lưới yếu, nhiễu ADC), 3 tách đảo (116 / 133 / 16 ms), 6 P/Q, và các kịch bản 4 mô-đun có bù tải (bước, dốc, lưới thấp, sai số đo 1 %, droop 1 %, tắt droop, bù tải không lọc, mất một mô-đun, vào nóng; biến áp riêng và lõi chung 25 %): **không kịch bản nào bật `FF_LOST`**. Bit này chỉ xuất hiện ở các kịch bản cố ý tắt bù tải hoặc làm hỏng Hall DC. Kết quả bus của các kịch bản bình thường không đổi so với mục 18.2.

**Hall DC hỏng với mặc định mới** (kịch bản `hall-*-nhanh`; các kịch bản `hall-*` không có đuôi `-nhanh` nay ghim `ff_chk_ms` = 300 để giữ số so sánh): số liệu như bảng "thử phát hiện nhanh" ở mục 18.9.

**Rủi ro còn lại:**
- Hall DC kẹt ở giá trị cuối: không phát hiện được, đảo tải 10 MW/s làm cả 4 mô-đun cắt quá áp (966 V). Cần nguồn đối chiếu thứ hai, chưa thiết kế.
- Hall DC đọc 0 khi chưa có tải: chỉ lộ ra ~30 ms sau khi có tải.
- Kết quả "cả 4 chạy" phụ thuộc tầng DC/DC hạ dốc trong ~20 ms; với 100 ms chưa thử ở ngưỡng 50 ms.
- Mất một mô-đun khi cụm đang 200 kW (ví dụ Hall kịch trần → quá dòng DC): 3 mô-đun còn lại cắt thấp áp; trạm phải giảm tải theo `PAvail`.
- Bàn thử tổng hợp (không có công suất lưới) coi mọi dòng DC là lệch; test cảnh báo dốc tải vì vậy tắt giám sát bù tải (`ff_chk_w` = 0) — chỉ là giới hạn của bàn thử.

**Kiểm tra:** 87 / 87 test đơn vị; Arm 17 / 17 file, 0 cảnh báo. Chưa chạy trên chip.

### 18.11 Ngưỡng 50 ms với tầng DC/DC phản ứng chậm (13/12/2026, sau commit 1dd5d99, mã firmware không đổi)

Kịch bản `hall-*-tre-50` và `hall-*-tre-100` trong `test/run_parallel.py`: như mục 18.9, `ff_chk_ms` = 50, tầng DC/DC hạ dốc xuống 1 MW/s sau `FfLost` 50 ms hoặc 100 ms. Tải đảo chiều ở t = 0,30 s. Kết quả giống nhau với biến áp riêng và lõi chung 25 %.

| Kiểu hỏng (mô-đun 2) | `FfLost` lúc | DC/DC trễ 20 ms | trễ 50 ms | trễ 100 ms |
|---|---|---|---|---|
| Đọc 0 A từ trước khi có tải | 0,030 s | chạy, 860–940 V | chạy, 843–940 V | chạy, 843–940 V |
| Đọc 0 A, hỏng lúc 0,15 s | 0,218 s | chạy, 845–940 V | chạy, 845–940 V | **cả 4 cắt quá áp, 968 V** (hạ dốc lúc 0,318 s, sau khi tải đã đảo) |
| Đọc một nửa | 0,118 s | chạy, 844–902 V | chạy, 844–902 V | chạy, 844–902 V |

Kết luận: không có ngưỡng trễ "đạt / không đạt" cố định. Điều quyết định là dốc đã được hạ **trước** lần đổi tải lớn kế tiếp hay chưa. Khoảng hở tính từ lúc cảm biến hỏng = ~68 ms phát hiện + độ trễ của tầng DC/DC: khoảng 90 ms nếu DC/DC phản ứng trong 20 ms, 120 ms nếu 50 ms, 170 ms nếu 100 ms. Một lần đảo tải 10 MW/s rơi vào khoảng hở đó thì cả 4 mô-đun cắt quá áp. Nửa bus cao nhất khi chạy được: 471 V (cách ngưỡng 475 V 4 V).

### 18.12 Nguồn đối chiếu thứ hai cho cảm biến Hall DC (13/12/2026, anh Hoài yêu cầu: "Thêm nguồn đối chiếu thứ hai cho cảm biến kẹt giá trị")

**Cách làm — không thêm phần cứng, không cần CAN.** Trong `afe_ctrl.c` (32 kHz) firmware tự ước lượng công suất ra cổng DC:

`pl_obs` = (công suất lưới đưa vào, lọc `obs_tau`) − (tốc độ tăng năng lượng tụ bus, cùng bộ lọc)

Đúng về vật lý cả khi 4 mô-đun chung bus, vì Hall DC đo dòng rời tụ của chính mô-đun. So `pl_obs` với Hall DC (lọc cùng `obs_tau`): lệch quá `ff_chk_w` (10 kW) liên tục `obs_chk_n` mẫu (96 mẫu = 3 ms) → `ctrl.hall_bad` = 1:
- bù tải và droop chuyển sang dùng `pl_obs` thay Hall;
- `FF_LOST` (bit 16) bật ngay → Diag `FfLost` = 1, `SlewLimit` = 1 MW/s như cũ;
- **bảo vệ quá dòng DC vẫn luôn dùng Hall thô** (`ctrl.pl_hall`), không dùng ước lượng;
- chốt tới khi tắt xung (Hall tốt lại khi đang chạy không tự xoá).

Tham số mới (mặc định, đều là [DX] — đề xuất, chưa có kỹ sư duyệt): `obs_en` = 1, `obs_tau` = 1 ms, `obs_chk_n` = 96. Chưa đưa vào bảng tham số lưu flash / CAN. Giám sát 50 ms cũ (mục 18.10) vẫn giữ làm lớp thứ hai.

**Test đơn vị riêng `test/test_obs.py` (10 / 10 đạt; mã C thật + mạch lực, một mô-đun):**

| Test | Kết quả |
|---|---|
| Độ chính xác xác lập | lệch +195 W ở +50 kW, +155 W ở −50 kW, +1 W ở 12,5 kW (giới hạn 2,5 kW) |
| Tải nhảy tức thì 0 → +50 → −50 kW, Hall tốt | không báo; lệch lớn nhất 1,6 kW (ngưỡng 10 kW giữ 3 ms) |
| Lưới 360 V qua biến áp 6 %, méo bậc 5 / 7, nhiễu ADC 2 LSB | không báo |
| Hall đọc 0 A | phát hiện 3,3 ms sau khi có tải; vẫn chạy; bus 807–945 V (tải nhảy tức thì) |
| Hall kẹt, tải đảo 10 MW/s | phát hiện sau 4,8 ms; vẫn chạy; bus 855–923 V |
| Đối chứng `obs_en` = 0 | không phát hiện, BUS_OV 951 V |
| Hall đọc 50 % / 90 % | phát hiện sau 3,6 ms / không báo (lệch 5 kW < ngưỡng) |
| Hall đọc 180 % (báo 102 A) | điều khiển dùng ước lượng; vẫn cắt DC_OC theo Hall thô |
| Hall tốt lại khi đang chạy | `hall_bad`, `FF_LOST` vẫn giữ |
| Ngoài yêu cầu: Hall kẹt + tải đảo TỨC THÌ 100 kW | BUS_OV 951 V; rút `obs_chk_n` xuống 32 (1 ms) vẫn BUS_OV 950 V — chỉ ghi nhận |

**4 mô-đun chung bus, Hall mô-đun 2 hỏng, tầng DC/DC KHÔNG hạ dốc** (kịch bản `obs-*` trong `run_parallel.py`; biến áp riêng / lõi chung 25 %):

| Kiểu hỏng | Tải đảo 10 MW/s | Tải nhảy tức thì |
|---|---|---|
| Đọc 0 A từ đầu | chạy, 848–901 / 845–899 V | chạy, 836–935 / 830–941 V |
| Đọc 0 A, hỏng lúc 0,15 s | chạy, 849–906 / 847–903 V (phát hiện sau 4 ms) | chạy, 838–936 / 832–942 V |
| Kẹt giá trị cuối | chạy, 850–900 / 847–898 V (phát hiện 6 ms sau khi tải đổi) | chạy 838–940 V / **lõi chung: cả 4 BUS_OV 972 V** |
| Đọc một nửa | chạy, 847–908 / 844–906 V | chạy, 837–936 / 830–943 V |
| Kịch trần | mô-đun 2 DC_OC sau 100 ms, 3 mô-đun còn lại BUS_UV (như mục 18.9: N−1 ở 200 kW) | như bên trái |

So với mục 18.9–18.11 (không có ước lượng): kẹt giá trị trước đây làm cả 4 cắt ở 966 V kể cả ở dốc 10 MW/s; đọc 0 A + DC/DC trễ 100 ms cắt ở 968 V. Các kịch bản `hall-*` cũ nay ghim `obs_en` = 0 để giữ số liệu đối chứng.

**Kiểm báo nhầm:** chạy lại toàn bộ (20 kịch bản một mô-đun, 3 tách đảo, 6 P/Q, toàn bộ kịch bản 4 mô-đun với biến áp riêng và lõi chung): không kịch bản nào không có lỗi cảm biến mà bật `FF_LOST` / `hall_bad`; điện áp bus của chúng không đổi so với commit `bcf8838`.

**Rủi ro còn lại:**
- Hall kẹt + tải đổi tức thì (không qua dốc) với lõi chung: vẫn cắt cả 4 (972 V, dưới ngưỡng cứng 976 V 4 V). Trong 3 ms xác nhận, mô-đun hỏng bù tải sai dấu; rút thời gian xác nhận không cứu được. Yêu cầu dốc ≤ 10 MW/s của 10c vẫn cần.
- Hall lệch dưới 10 kW (ví dụ hệ số sai 10–20 %) không bị bắt — chỉ làm chia tải lệch.
- Ước lượng phụ thuộc `c_bus` (dung sai tụ ±20 % làm sai số trong quá độ lớn hơn mô phỏng) và cảm biến áp lưới / dòng pha; hỏng các cảm biến đó có lớp bảo vệ riêng nhưng chưa thử kết hợp.
- Ngưỡng 10 kW / 3 ms mới kiểm trên mô hình; chưa chạy trên chip, chưa có kỹ sư duyệt.

### 18.13 Bộ ước lượng khi tụ bus thật lệch ±20 % (13/12/2026, anh Hoài yêu cầu; mã firmware không đổi)

`test/test_obs_c.py` (5 / 5 đạt): mạch lực dùng C1 = C2 = 3000 µF × 0,8 hoặc × 1,2; firmware vẫn tin `c_bus` = 1500 µF. Một mô-đun, tham số mặc định.

| Trường hợp | Tụ −20 % | Tụ +20 % |
|---|---|---|
| Hall tốt, tải đảo 10 MW/s | lệch lớn nhất 2,3 kW; không báo; bus 853–899 V | 1,6 kW; không báo; 856–899 V |
| Hall tốt, tải nhảy tức thì 0 → +50 → −50 kW | lệch tới 11,1 kW, vượt ngưỡng 10 kW liên tục 0,41 ms (cần 3 ms mới báo); không báo; 843–927 V | 6,4 kW; không báo; 852–914 V |
| Như trên + lưới 360 V, biến áp 6 %, méo bậc 5 / 7 | lệch tới 13,5 kW, vượt ngưỡng 0,72 ms; không báo; 830–941 V | 7,4 kW; không báo; 844–921 V |
| Hall kẹt, tải đảo 10 MW/s | phát hiện sau 4,6 ms; chạy; 853–924 V | 5,0 ms; chạy; 856–922 V |
| Hall đọc 0 A, tải đảo 10 MW/s | phát hiện sau 4,7 ms; chạy; 817–908 V | 5,1 ms; chạy; 823–909 V |

Nhận xét: tụ đúng giá trị thì lệch lớn nhất chỉ 1,6 kW (mục 18.12). Tụ nhỏ hơn 20 % là chiều xấu: sai số ước lượng tỉ lệ với ΔC × tốc độ đổi áp bus nên tăng vọt trong ~0,5 ms đầu sau bước tải tức thì, có lúc vượt ngưỡng 10 kW. Chưa báo nhầm vì phải kéo dài 3 ms; dự trữ về thời gian còn khoảng 4 lần (0,72 ms so với 3 ms). Ở dốc 10 MW/s dự trữ về biên độ còn hơn 4 lần. Tụ điện phân còn giảm dung theo tuổi và nhiệt độ thấp — nếu lệch hơn −20 % thì nên hiệu chuẩn `c_bus` (chưa có trong bảng tham số lưu flash). Chưa thử dung sai tụ với 4 mô-đun chung bus / lõi chung.

### 18.14 Dung sai tụ bus ±20 % với 4 mô-đun chung bus (13/12/2026, anh Hoài yêu cầu; mã firmware không đổi)

`run_parallel.py`: tuỳ chọn `ckc` = hệ số tụ thật của từng mô-đun (C1 = C2 = 3000 µF × hệ số; điện trở nối bus tính theo tụ từng mô-đun); firmware vẫn tin `c_bus` = 1500 µF. Kịch bản `tu-*`; "lệch" = mô-đun 1, 3 +20 %, mô-đun 2, 4 −20 %. Tầng DC/DC không hạ dốc. Với tụ danh định, mô hình nối bus mới cho đúng kết quả cũ (`droop-2pct` không đổi).

| Kịch bản | Biến áp riêng | Lõi chung 25 % |
|---|---|---|
| Hall tốt, tải đảo 10 MW/s, cả 4 tụ −20 % | chạy, 848–899 V, không báo | chạy, 844–899 V, không báo |
| Hall tốt, tải đảo 10 MW/s, tụ lệch | chạy, 850–899 V, không báo | chạy, 847–899 V, không báo |
| Hall tốt, tải nhảy tức thì, cả 4 tụ +20 % | chạy, 844–922 V, không báo | chạy, 839–928 V, không báo |
| Hall tốt, tải nhảy tức thì, tụ lệch | chạy, 838–930 V, không báo | chạy, 832–937 V, không báo |
| Hall tốt, tải nhảy tức thì, cả 4 tụ −20 % | chạy, 830–942 V (nửa bus 472 V), không báo | **cả 4 BUS_OV, 964 V** — không báo nhầm, cắt do quá áp thật |
| Hall mô-đun 2 kẹt, đảo 10 MW/s, cả 4 tụ −20 % | phát hiện 5 ms sau khi tải đổi, cả 4 chạy, 848–900 V | cả 4 chạy, 844–898 V |
| Hall mô-đun 2 kẹt, đảo 10 MW/s, tụ lệch (mô-đun 2 −20 %) | phát hiện sau 6 ms, cả 4 chạy, 850–900 V | cả 4 chạy, 847–898 V |
| Hall mô-đun 2 đọc 0 A từ 0,15 s, đảo 10 MW/s, cả 4 tụ −20 % | phát hiện sau 4 ms, cả 4 chạy, 846–906 V | cả 4 chạy, 844–903 V |

Kết luận:
- **Bộ ước lượng:** không báo nhầm ở bất kỳ tổ hợp tụ nào, vẫn phát hiện Hall kẹt / đọc 0 A trong 4–6 ms. Dung sai tụ ±20 % không làm hỏng nguồn đối chiếu thứ hai.
- **Phát hiện ngoài bộ ước lượng:** nếu cả 4 mô-đun cùng thiếu 20 % tụ thì tải nhảy tức thì 400 kW (+200 → −200 kW, không qua dốc) với lõi chung làm cả 4 cắt quá áp ở 964 V dù mọi cảm biến đều tốt (tụ danh định: 937 V; biến áp riêng: 942 V, nửa bus 472 V, cách ngưỡng 3 V). Ở dốc 10 MW/s của yêu cầu 10c thì tụ −20 % không ảnh hưởng (899 V). Tức biên quá áp với tải nhảy tức thì phụ thuộc dung lượng tụ thật; giới hạn dốc của tầng DC/DC là điều kiện bắt buộc, không phải dự phòng.
- Chưa thử: tụ lệch quá ±20 %, hai nửa bus lệch nhau (C1 ≠ C2), mất bù tải kết hợp tụ thiếu.

### 18.15 Mất bù tải kết hợp tụ bus thiếu 20 % (13/12/2026, anh Hoài yêu cầu; mã firmware không đổi)

Kịch bản `tu-*-mat-bu-tai-*` trong `run_parallel.py`: 4 mô-đun chung bus, `ff_load` = 0 (bù tải tắt hẳn bằng tham số — bộ ước lượng không thay thế trong trường hợp này), tụ thật theo `ckc`. Tải +200 → −200 → +50 kW theo dốc ghi trong bảng (tính cho mỗi mô-đun). Biến áp riêng / lõi chung 25 %.

| Kịch bản | Tụ danh định | Tụ −20 % (cả 4) | Tụ lệch (±20 % xen kẽ) |
|---|---|---|---|
| Cả 4 mất bù tải, dốc 1 MW/s | chạy, 839–920 V | chạy, 839–920 / 838–920 V, nửa bus 461 V | chạy, 839–920 V |
| Cả 4 mất bù tải, dốc 0,5 MW/s | — | chạy, 849–910 V, nửa bus 456 V | — |
| Chỉ mô-đun 2 mất bù tải, dốc 1 MW/s | chạy, 857–924 V | chạy, 857–926 / 856–925 V, nửa bus 464 V | — |
| Chỉ mô-đun 2 mất bù tải, dốc 10 MW/s | cả 4 BUS_OV, 964–966 V | cả 4 BUS_OV, 967 / 965 V | — |

Kết luận: ở dốc 1 MW/s (mức `SlewLimit` firmware báo khi `FfLost`) thiếu 20 % tụ gần như không đổi kết quả — chênh nhiều nhất 2 V. Lý do: ở dốc chậm, độ lệch bus do sai số bám dốc của vòng áp (và droop) quyết định, không do năng lượng tụ. Tụ chỉ quyết định ở bước tải nhanh (mục 18.14). Mức 1 MW/s vẫn đủ khi tụ thiếu 20 %; dốc 10 MW/s khi mất bù tải vẫn cắt như trước, tụ không làm xấu thêm đáng kể.
Chưa thử: tụ thiếu hơn 20 %, hai nửa bus lệch nhau, mất bù tải + tụ thiếu + lưới thấp.

### 18.16 Hai nửa bus lệch nhau: C1 ≠ C2 (13/12/2026, anh Hoài yêu cầu; mã firmware không đổi)

Tụ nửa trên và nửa dưới lệch ngược chiều 20 % (2400 µF / 3600 µF; điện dung nối tiếp còn 96 % danh định). Firmware vẫn tin `c_bus` = 1500 µF và coi hai nửa bằng nhau.

**Một mô-đun — `test/test_obs_c.py` (nay 9 / 9 đạt), thử cả hai chiều (C1 nhỏ / C2 nhỏ):**

| Trường hợp | Kết quả |
|---|---|
| Hall tốt, tải đảo 10 MW/s | không báo; lệch ước lượng ≤ 1,8 kW; bus 854–900 V; nửa bus ≤ 453 V; hai nửa lệch nhau ≤ 6 V |
| Hall tốt, tải nhảy tức thì 0 → +50 → −50 kW | không báo; lệch ước lượng ≤ 3,2 kW; bus 848–921 V; nửa bus ≤ 467 V; hai nửa lệch ≤ 14 V |
| Hall kẹt, tải đảo 10 MW/s | phát hiện sau 4,8–4,9 ms; chạy; bus ≤ 924 V; nửa bus ≤ 466 V |
| Mất bù tải (`ff_load` = 0), dốc 1 MW/s | chạy; bus 841–919 V; nửa bus ≤ 461 V; hai nửa lệch ≤ 7 V |

**4 mô-đun chung bus — kịch bản `tu-nua-*` (tuỳ chọn `ckc2` trong `run_parallel.py`); "xen" = mô-đun 1, 3 nửa trên nhỏ, mô-đun 2, 4 nửa dưới nhỏ:**

| Kịch bản | Biến áp riêng | Lõi chung 25 % |
|---|---|---|
| Hall tốt, tải đảo 10 MW/s | chạy, 849–900 V, nửa bus 451 V | chạy, 846–900 V, nửa bus 451 V |
| Hall tốt, tải nhảy tức thì | chạy, 837–932 V, **nửa bus 473 V** | **cả 4 BUS_OV: nửa bus nhỏ chạm 475 V khi bus tổng mới 950 V** |
| Hall tốt, tải nhảy tức thì, lệch xen kẽ | chạy, 837–932 V, nửa bus 470–473 V | cả 4 BUS_OV, bus tổng 951 V |
| Hall mô-đun 2 kẹt, đảo 10 MW/s | phát hiện sau 5 ms, cả 4 chạy, 849–900 V | cả 4 chạy, 846–898 V |
| Cả 4 mất bù tải, dốc 1 MW/s | chạy, 839–920 V, nửa bus 461 V | chạy, 839–920 V |

Kết luận:
- **Bộ ước lượng và cân bằng điểm giữa không bị ảnh hưởng:** không báo nhầm, vẫn bắt Hall kẹt; hai nửa lệch nhau nhiều nhất 14 V (ngưỡng lỗi `np_imbal` 40 V).
- **Biên quá áp nửa bus mỏng đi khi tải nhảy tức thì:** nửa có tụ nhỏ vọt cao hơn. Với lõi chung, 4 mô-đun cắt ở ngưỡng mềm nửa bus 475 V dù tụ tổng chỉ thiếu 4 % và mọi cảm biến tốt (tụ danh định: chạy, 937 V). Với biến áp riêng còn cách ngưỡng 2 V.
- Ở dốc 10 MW/s và 1 MW/s thì lệch hai nửa không ảnh hưởng (nửa bus ≤ 461 V).
- Gộp với 18.14: mọi trường hợp cắt do dung sai tụ đều là **tải nhảy tức thì +200 → −200 kW không qua dốc**, ngoài yêu cầu 10c. Chưa thử: lệch hơn 20 %, kết hợp lưới thấp, mô-đun có tụ lệch trộn với mô-đun tụ danh định.

### 18.17 Hệ số đo áp theo chuỗi chia áp 5 × 402 kΩ (13/12/2026, anh Hoài: "Cập nhật hệ số")

Phiên thiết kế đổi 5 điện trở cao áp từ 400 kΩ sang 402 kΩ (TOM-TAT.md mục 5as, hồ sơ 24 mục A4). Firmware đổi theo trong `src/board/board_scaling.h`:

| Kênh | Chia áp cũ → mới | V mỗi bước ADC cũ → mới |
|---|---|---|
| Áp lưới (3 kênh) | 4k02 / 2004,02k → 4k02 / 2014,02k | 0,2678 → 0,2691 |
| Nửa bus (2 kênh) | 6k2 / 2006,2k → 6k2 / 2016,2k | 0,1738 → 0,1747 (đầy thang 715 V) |
| Cổng DC | 3k3 / 2003,3k → 3k3 / 2013,3k | 0,3261 → 0,3277 |

Mô hình test (`test/afe_host.py`) đổi cùng hệ số. Ngưỡng quá áp cứng trong `test/plant.py` = **488,3 V mỗi nửa (976,5 V)** — phiên thiết kế đã chỉnh điện trở ngưỡng 1,10 → 1,15 kΩ để giữ giá trị đã duyệt (TOM-TAT.md mục 5av); sai số xấu nhất 961–992 V. Ngưỡng bảo vệ phần mềm không đổi (nửa bus 475 V, bus 950 V).

Kiểm: chạy lại toàn bộ — 106 / 106 test đơn vị, Arm 17 / 17 file 0 cảnh báo, 20 kịch bản một mô-đun, 3 tách đảo (116 / 133 / 16 ms), 6 P/Q, 59 kịch bản 4 mô-đun × 2 kiểu biến áp. **Không kịch bản nào đổi kết cục**; biên bus xê dịch 0 V ở 95 kịch bản, 1 V ở 10, 3 V ở 2, 5 V ở 1 (do lượng tử hoá ADC đổi). Nửa bus cao nhất trong mọi kịch bản là 483 V (< 488,3 V) nên chốt cứng không tham gia ở kịch bản nào. (Lượt chạy dùng 490,5 V cho ngưỡng cứng của mô hình trước khi phiên thiết kế chốt lại 488,3 V; vì không kịch bản nào tới 488 V nên kết quả không phụ thuộc giá trị này.)

**Điểm cần kỹ sư xem:** ngưỡng cứng thấp nhất theo sai số là 961 V, chỉ cách ngưỡng mềm 950 V 11 V; đường đo ADC sai số khoảng ±1,1 % (≈ ±10 V ở 950 V). Tức trong trường hợp xấu, chốt cứng có thể cắt trước bảo vệ phần mềm. Chưa đổi ngưỡng nào.

### 18.18 Điện trở xả bus R31 = 750 Ω (13/12/2026, anh Hoài: "Cập nhật theo 750 Ω")

Phiên thiết kế đổi R31 từ 1 kΩ sang 750 Ω (TOM-TAT.md mục 5ax). Phía firmware: **không đổi logic, không đổi giá trị tham số**; đổi chú thích, mô hình bus của bàn thử (`test/afe_host.py`: hằng số thời gian 1,5 → 1,125 s) và netlist `test/spice/xa_bus.cir`. Các con số 1 kΩ ở mục 17 và 18.5 đọc theo bảng dưới.

| Đại lượng | 1 kΩ (cũ) | 750 Ω (ngspice + test) |
|---|---|---|
| Bus 880 V về 60 V | 4,04 s | **3,03 s** (ngspice 3,03 s; `test_seq` 3,00 s; yêu cầu ≤ 5 s) |
| Áp còn lại sau 0,5 s xả bình thường | 72 % | 64 % (564 V) — ngưỡng kiểm `discharge_chk_ratio` 0,85 giữ nguyên, biên rộng hơn |
| Năng lượng một lần xả tụ của mô-đun | 581 J | 581 J |
| Bus bị nuôi liên tục (K3/K4 dính, bus chung 880 V) | 774 W | **1032 W** |
| Năng lượng một lần thử 0,5 s rồi firmware nhả K6 | 387 J | **516 J** |
| Đỉnh dòng xả | 0,88 A | 1,17 A ở 880 V (1,33 A ở ngưỡng cứng) |

`discharge_timeout_ms` giữ 8000 ms (xả xấu nhất 4,0 s theo phiên thiết kế). `test_seq` 29 / 29 đạt với mô hình mới: dừng có xả 3,0 s; FAULT bình thường xả < 60 V sau 3,03 s; bus bị nuôi → nhả K6 sau 499 ms + lỗi DISCHARGE. Các kịch bản dài không có pha xả nên không chạy lại.

**Điểm cần phần cứng xác nhận:** mỗi lần xoá lỗi khi bus còn bị nuôi, điện trở nhận thêm một lần 516 J (trước 387 J) — tăng 33 %. Firmware chưa giới hạn số lần thử liên tiếp ngoài `restart_lock_ms` = 10 s; cần đối chiếu với khả năng chịu xung lặp của R31.

**K2 nay là contactor Siemens 3RT2018 (đóng chậm hơn rơ-le):** chưa đổi gì. `k1_k2_overlap_ms` = 200 ms và các khoảng chờ nạp mềm AC cần rà lại khi có thời gian đóng / nhả từ datasheet.

### 18.19 Ngưỡng chờ K2 300 ms và giới hạn số lần thử xả (13/12/2026, anh Hoài: "Làm cả hai")

**1. Ngưỡng chờ K2.** K2 nay là contactor Siemens 3RT2018-1BB41: đóng 30–100 ms, nhả 7–13 ms, hồ quang 10–15 ms (số của phiên thiết kế). `ss_ac_dead_ms` 200 → **300 ms** (sau lệnh đóng K2 bằng này mà bus chưa > 50 V thì báo `SS_AC`). `k1_k2_overlap_ms` giữ 200 ms (nhả + hồ quang ≤ 28 ms). K2 không có tiếp điểm phụ về bo C — firmware vẫn chỉ suy ra qua áp bus.
Test `nap AC: K2 dong cham (contactor)`: K2 đóng sau 30 / 100 / 150 ms → vào RUN; đối chứng ngưỡng 100 ms + K2 100 ms → `SS_AC`. K2 không đóng hẳn → lỗi sau 352 ms (trước 252 ms).

**2. Giới hạn số lần thử xả khi bus bị nuôi.** Trước đây mỗi lần xoá lỗi là một lần thử xả 0,5 s nữa (516 J vào R31), không giới hạn. Nay:
- `discharge_try_max` = **3** [DX]: sau 3 lần thử liên tiếp mà bus không tụt, xoá lỗi không mở lại điện trở xả; `DISCHARGE` được báo lại ngay, mô-đun ở FAULT. Tổng tối đa 3 × 516 J ≈ 1,5 kJ.
- Bộ đếm về 0 khi: một lần xả xong bình thường (bus < 40 V); hoặc sau `discharge_cool_ms` = **600 000 ms (10 phút)** [DX] kể từ lần thử hỏng cuối; hoặc mất nguồn điều khiển. `discharge_try_max` = 0 → không giới hạn (như cũ).
- Trung bình dài hạn xấu nhất: 3 lần mỗi 10 phút ≈ 2,6 W.

Test `gioi han so lan thu xa`: bus bị nuôi 880 V → thử 3 lần (499 ms mỗi lần) rồi khoá dù xoá lỗi thêm 2 lần; hết thời gian nguội → thử lại đúng 1 lần; bus hết bị nuôi → xoá lỗi, xả bình thường xuống < 60 V, bộ đếm về 0.

Kiểm: 108 / 108 test đơn vị (trình tự 31), Arm 17 / 17 file 0 cảnh báo. Các kịch bản dài không chạy lại (không đi qua hai đường này).

**Hệ quả cần biết:** trong lúc khoá (tới 10 phút), nếu nguồn nuôi bus đã mất thì bus chỉ còn xả chậm qua điện trở cân bằng (~7 phút theo phiên thiết kế) — firmware không tự xả nữa cho tới khi hết thời gian nguội. Đây là đánh đổi giữa bảo vệ điện trở và thời gian bus còn áp; 3 lần / 10 phút là đề xuất, chưa có kỹ sư duyệt và chưa đối chiếu datasheet gốc của R31. Hai tham số mới chưa đưa vào bảng tham số lưu flash / CAN.

### 18.20 Hai tham số xả đưa vào bảng tham số lưu flash (13/12/2026, anh Hoài yêu cầu)

| Mã | Tham số | Kiểu | Giới hạn nhập | Mặc định | Ý nghĩa |
|---|---|---|---|---|---|
| 0x0408 | `discharge_try_max` | uint | 1 … 10 lần | 3 | số lần thử xả liên tiếp khi bus không tụt, hết thì khoá dù xoá lỗi |
| 0x0409 | `discharge_cool_ms` | uint | 60 000 … 3 600 000 ms | 600 000 | thời gian nguội: sau lần thử hỏng cuối bằng này thì cho thử lại |

Đọc / ghi / lưu qua kênh tham số CAN như 58 tham số cũ (nay 60): chỉ ghi được khi đã mở khoá, mô-đun ở STANDBY hoặc FAULT, không có lệnh Run. Giá trị 0 (= không giới hạn) **không** nhập được qua CAN. `can/gen_dbc.py`, `can/bang-ban-tin.md` và `rb_acdc.dbc` đã sinh lại. Bản lưu cũ (không có hai mã này) vẫn nạp được, hai tham số lấy mặc định; bản lưu nay 496 byte.
Test (`test_nvm.py`, 11 / 11): bảng 60 tham số khớp từng dòng với mã C; ghi 0x0408 = 0 bị từ chối; lưu 0x0408 = 2, 0x0409 = 120 000 → khởi động lại → khôi phục đúng. Tổng 108 / 108, Arm 17 / 17 file 0 cảnh báo.
