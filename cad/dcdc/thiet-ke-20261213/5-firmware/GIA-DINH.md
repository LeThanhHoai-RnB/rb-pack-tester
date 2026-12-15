# Giả định của phiên firmware DC→DC

Mỗi dòng: giả định → nguồn / mức tin cậy → ảnh hưởng nếu sai. Số `[CHOT]` lấy từ `0-he-thong/` (anh Hoài đã duyệt); `[GD]` là giả định; `[DX]` là đề xuất của phiên này.

## Phần cứng (theo `1-phan-cung/giao-cho-firmware.md` bản 1)

| # | Giả định | Nguồn, mức tin cậy | Nếu sai |
|---|---|---|---|
| G1 | Mạch B (hai bộ hạ áp xếp chồng): LA = LB = 230 µH (≥ 160 µH ở 200 A), tụ vào 300 µF mỗi nửa, tụ ra 200 µF mỗi nửa, điện trở cân bằng 100 kΩ, 16 kHz, độ rộng xung 0,054–0,952 | bản giao phần cứng bản 1; mạch B đã chốt | đổi tham số, chỉnh lại độ lợi cân bằng điểm giữa |
| G2 | Mỗi bộ là nửa cầu 2 mức, 2 tín hiệu PWM | suy từ bảng chân (4 chân PWM); **chưa xác nhận bằng sơ đồ** | mô-đun 3 mức thì phải viết lại `hal_hrtim.c` và thứ tự tắt van |
| G3 | Hệ số đo: dòng 5 mV/A quanh 1,65 V; nửa bus 0–550 V; áp ra 0–1000 V; áp cọc pack ±1000 V; ADC 12 bit 3,3 V | dòng: từ phần cứng; áp: **tôi tự đặt** | sửa `board_scaling.h`; không ảnh hưởng thuật toán. Cảm biến dòng phải đo được > 200 A |
| G4 | Có cảm biến dòng pack riêng và đo áp bus trước KB | có trong bảng chân bản 1 | đặt `ipack_fitted` / `vbin_fitted` = 0 |
| G5 | Mạch cứng: quá dòng ±200 A, nửa bus 488 V, nửa đầu ra 440 V, chốt lại, có chân đọc và chân xoá | bản giao phần cứng bản 1; 488 V do hệ thống chốt 13/12 | ngưỡng mềm phải nằm dưới các số này |
| G6 | Contactor: KB + nhánh nạp mềm KBP phía bus; KP+ / KP− phía pack (loại 250 A), tiếp điểm phụ cho KB, KP+, KP−; đóng / nhả ≤ 30 ms | `0-he-thong/` + tự đặt thời gian | chỉnh `aux_fb_ms` |
| G7 | Rơ-le xả tụ vào loại thường đóng (Q2-3); điện trở xả 5,6 kΩ: áp giảm ≥ 3 % trong 100 ms (dự kiến ~7 %) | Q2-3 đã duyệt; 5,6 kΩ theo phần cứng 13/12 | chỉnh `weld_probe_ms`, `weld_probe_frac` |
| G8 | Không có đường xả tụ ra riêng; xả bằng bơm ngược về bus | bảng chân bản 1 không có | nếu có thì bật lại ngõ `DIS_OUT` |
| G9 | Đường cong NTC (loại 10 k thông dụng); ngưỡng 75 / 85 °C; quạt 2 xung / vòng; mất quạt giảm còn 50 % | **giả định hoàn toàn** | chờ phần cứng + cơ khí |
| G10 | Khoá liên động đầu nối mắc nối tiếp nguồn cuộn hút (không có chân; `ilock_en = 0`); watchdog ngoài không có trên bo (chân PD13 tạm); thứ tự chân lỗi PD2…PD7 **tạm đặt** | phần cứng 13/12 (chưa vẽ) | có chân riêng thì đặt `ilock_en = 1` |

## Hệ thống

| # | Giả định | Nguồn | Nếu sai |
|---|---|---|---|
| G11 | 4 mô-đun AC→DC danh định; dốc mỗi kênh = 10 MW/s × (số Ready / 4) | D-07 và Q2-5 `[CHOT]` | đổi `acdc_n_nom` |
| G12 | Vị trí bit Ready, PAvail, Vbus, SlewLimit, FfLost của AC→DC | đọc từ `gen_dbc.py` của phiên AC→DC, test tự đối chiếu mỗi lần chạy | test `test_can.py` sẽ báo nếu AC→DC đổi |
| G13 | Cáp + pack: 1–50 µH, 20–500 mΩ | N9 của hệ thống (điểm hở) | ngoài dải: phải thử lại độ ổn định |
| G14 | Trạm gửi Cmd 20 ms, Lim 100 ms | `0-he-thong/01` | — |

## Mô hình mô phỏng (giới hạn của kết quả)

- Mô hình mạch: 64 bước mỗi chu kỳ lấy mẫu, có thời gian chết, đi-ốt, điện trở cuộn cảm, cuộn cảm giảm tuyến tính 230 → 160 µH ở 200 A, contactor có trễ. **Không có**: tổn hao đóng cắt, điện dung ký sinh, nhiễu đóng cắt lên ADC, dòng rò tụ, trễ driver.
- Pack = nguồn áp + điện trở + điện cảm cáp. Không có điện dung pack, không có đường cong OCV.
- Bus trong `run_bus4.py` là mô hình **hành vi** của cụm AC→DC (droop + trễ bậc 1), chưa đối chiếu. Chỉ `run_with_acdc.py` dùng firmware AC→DC thật, và chỉ cho 1 kênh + 1 mô-đun.
- ADC lượng tử 12 bit; nhiễu chỉ thử ở ±3 bước.
