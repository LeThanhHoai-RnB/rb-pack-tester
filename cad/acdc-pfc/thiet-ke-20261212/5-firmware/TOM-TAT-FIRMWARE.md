# Tóm tắt firmware bo C – mô-đun AC→DC 3 mức NPC 50 kW

Cập nhật: 12/12/2026. Đây là **bản để kỹ sư xem xét, chưa phải bản nạp chip**.

## 1. Trạng thái hiện tại (đọc trước)

| Hạng mục | Trạng thái |
|---|---|
| Mã thuật toán C (lớp `src/core`, 16 file, ~1 700 dòng) | Đã viết. **CHƯA biên dịch, CHƯA chạy** – máy này không có trình biên dịch C nào (đã tìm gcc, clang, tcc, cl, zig, arm-none-eabi-gcc: không có). |
| Mã phần cứng STM32G474 (`src/hal_stm32g474`, 8 file, ~590 dòng) | Đã viết ở mức thanh ghi theo trí nhớ về RM0440. **Chưa biên dịch cho ARM**, chưa đối chiếu CubeMX. |
| Bảng bản tin CAN + file DBC | Đã sinh: `can/rb_acdc.dbc` (4 mô-đun), `can/bang-ban-tin.md`. Script sinh chạy được. |
| Mô hình mạch lực dùng cho kiểm chứng (`test/plant.py`) | **Đã chạy**: trùng tuyệt đối với `2-mo-phong/sim_afe.py` (xem mục 3). |
| Test trình tự, bảo vệ, CAN, PWM, vòng kín, tách đảo | Đã viết xong script (19 + 26 test đơn vị, 8 kịch bản vòng kín, 4 biến thể tách đảo). **Chưa chạy được** vì cần thư viện C đã biên dịch. |

Nghĩa là: mọi con số về dòng lưới, THD, PF, thời gian cắt bảo vệ… **chưa có**. Khi có trình biên dịch, chạy 4 lệnh ở mục 9 là ra số; chắc chắn sẽ phải sửa lỗi biên dịch và chỉnh vài ngưỡng (xem mục 8).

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

## 3. Đã chạy thật trên máy này

1. **Bản sao mô hình mạch lực** (`test/test_plant_copy.py`, Python của KiCad có numpy):
   so với `sim_afe.py` ở vòng hở, 30 720 mẫu – lệch lớn nhất **0,000000** trên dòng L1, dòng lưới và áp điểm đấu nối; dòng đỉnh bản gốc 172,928 A = bản sao 172,928 A. Kết luận: mô hình dùng để thử firmware đúng là mô hình của phiên thiết kế.
2. **Sinh DBC** (`can/gen_dbc.py 4`): ra file 532 dòng, 9 bản tin × 4 mô-đun.
3. Kiểm cú pháp toàn bộ script Python: đạt.

Ngoài 3 mục trên, chưa có gì được chạy.

## 4. Thuật toán (ngắt 32 kHz)

Cấu trúc và hệ số lấy từ `2-mo-phong/sim_afe.py`:

- PLL khung quay (kp 178, ki 15 791).
- Vòng dòng dq: PI (Kp 1,54; Ki 677) + cộng hưởng bậc 6 (600) + khử ghép (350 µH) + bù áp lưới có lọc.
- Vòng áp bus: PI theo năng lượng, bù tải từ cảm biến Hall DC; giá trị đặt tăng dốc 2 670 V/s khi khởi động.
- Cân bằng điểm giữa bằng thành phần thứ tự không; điều chế 3 mức min–max; bù dead-time 1,5 µs.
- Giới hạn dòng 135 A đỉnh; giới hạn công suất riêng từng chiều (lệnh CAN, chế độ, nhiệt độ).
- Quy ước dấu: dòng pha dương = từ cầu ra lưới; công suất tải DC dương = chỉnh lưu.

Hai điểm khác bản mô phỏng, cần biết:

- **Góc bù trễ**: firmware bù 1,5 chu kỳ điều khiển tính từ góc lúc lấy mẫu (tham số `ang_adv`). Bản mô phỏng thực tế bù 2,5. Đã có kịch bản chạy cả hai để chọn.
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

- Thụ động: quá/thấp áp, quá/thấp tần, tốc độ đổi tần 5 Hz/s trong 100 ms, nhảy góc pha 12° trong 2 ms.
- Chủ động: hồi tiếp dương dòng phản kháng theo lệch tần, 6 A/Hz, kẹp ±15 A. Lý do chọn 6 A/Hz: tải RLC hệ số phẩm chất 1 ở 50 kW cần hơn 4,1 A/Hz mới mất ổn định.
- Giới hạn: dấu của hồi tiếp **chưa xác nhận** (script `run_island.py` chạy cả hai dấu để chốt); chưa thử theo IEC 62116; vùng không phát hiện tăng khi tải có hệ số phẩm chất cao hoặc nhiều mô-đun song song; ngưỡng tốc độ đổi tần và nhảy góc có thể cắt nhầm khi đảo chiều tải qua biến áp – phải xem kết quả vòng kín.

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

Phát hiện ở phần cứng khi đọc schematic (báo cho phiên thiết kế, firmware không sửa được):

1. **Mạch đo dòng lệch với bộ so sánh quá dòng.** Theo netlist, tầng đo cho 0,864 V + 2,381 mV/A; ngưỡng bộ so sánh 2,124 V / 1,176 V lại giả định 1,65 V + 2,5 mV/A. Với trị số hiện tại, ở 0 A điện áp đã nằm dưới ngưỡng dưới → chốt quá dòng **luôn tác động**. Firmware đang dùng thang theo ý định thiết kế (1,65 V + 2,5 mV/A).
2. Các đường OC_FLT#, OV_FLT#, DRV_FLT#, FAULT_LATCHED không về MCU → firmware chỉ biết "chốt cứng đã cắt" và phải đoán nguyên nhân.
3. Nguồn 15 V / 24 V không được giám sát.
4. Hệ số khuếch đại của khuếch đại cách ly đo áp chưa rõ (đang giả định 1).

## 9. Cách chạy lại (sau khi có trình biên dịch C)

Dùng Python của KiCad (có numpy): `%LOCALAPPDATA%\Programs\KiCad\10.0\bin\python.exe`, đứng trong `5-firmware/test`:

```
python build_host.py            biên dịch core → build/afe_host.dll
python test_pwm_map.py          ánh xạ PWM
python test_can.py              CAN + DBC
python test_seq.py              19 test trình tự
python test_prot.py             26 test bảo vệ
python run_closed_loop.py       8 kịch bản vòng kín, ghi test/ket-qua/vong-kin-*.md
python run_island.py            thử tách đảo, ghi test/ket-qua/tach-dao-*.md
```

## 10. Việc phải làm khi bring-up

1. Cài trình biên dịch, chạy hết mục 9, sửa lỗi, chỉnh ngưỡng, điền số vào tài liệu này.
2. Chốt sơ đồ chân bằng CubeMX; sửa `board_config.h`; đối chiếu từng thanh ghi HRTIM/ADC/FDCAN với RM0440.
3. Sửa mạch đo dòng hoặc ngưỡng bộ so sánh (phát hiện 1) trước khi vẽ PCB bo C.
4. Trên bo, chưa cấp điện lực: đo 12 kênh PWM bằng máy hiện sóng – dead-time 1,5 µs, thứ tự tắt van ngoài trước, mức an toàn khi reset, phản ứng khi kéo FLT1.
5. Hiệu chuẩn thang ADC từng kênh bằng nguồn chuẩn; kiểm cực tính Hall và thứ tự pha.
6. Kiểm từng contactor và tiếp điểm phụ, EPO, xả bus (< 5 s) ở điện áp thấp.
7. Chạy điện áp thấp (biến áp tự ngẫu + bus 100–200 V, tải trở): PLL, vòng dòng, cân bằng điểm giữa.
8. Tăng dần tới định mức; đo THD, PF, quá độ; so với `bang-ket-qua.md`.
9. Thử bảo vệ có chủ đích từng cái; thử tách đảo với tải RLC thật theo IEC 62116 nếu sẽ trả lưới.
