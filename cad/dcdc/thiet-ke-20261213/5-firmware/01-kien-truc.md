# Firmware DC→DC — kiến trúc

Bộ điều khiển một kênh DC→DC hai chiều, không cách ly (bus 880 V ↔ pack 50–800 V, ±150 A, 50 kW), chip STM32G474.
Viết mới từ yêu cầu ở `0-he-thong/` và `1-phan-cung/giao-cho-firmware.md`; không dùng mã, ID hay tín hiệu của hãng khác.

**Trạng thái:** mã C biên dịch cho máy tính và cho Cortex-M4F không cảnh báo; chạy trên mô hình mạch chuyển mạch trong máy tính. **Chưa chạy trên chip.**

## 1. Hai lớp

| Lớp | Thư mục | Nội dung | Kiểm bằng |
|---|---|---|---|
| Lõi (không phụ thuộc chip) | `src/core/` | đo, vòng điều khiển, bảo vệ, máy trạng thái, CAN, tham số, đổi duty → giá trị so sánh | chạy nguyên mã C trên máy tính (`build/dcd_host.dll`) với mô hình mạch `test/host_sim.c` |
| Hệ số đo của bo | `src/board/board_scaling.h` | hệ số ADC → V, A (**giả định**, chờ sơ đồ) | — |
| Phần cứng | `src/hal_stm32g474/` | xung nhịp, HRTIM, ADC, FDCAN, GPIO, quạt, watchdog, `main.c` | chỉ biên dịch thử cho Arm |

Lõi nhận `uint16_t adc[]` + ngõ vào số, trả `duty[]` + ngõ ra số + khung CAN. Hai nhịp: **nhanh 32 kHz** (trong ngắt ADC: đo → bảo vệ nhanh → vòng điều khiển → PWM) và **chậm 1 kHz** (CAN, bảo vệ chậm, máy trạng thái, giới hạn).

## 2. Mạch công suất

**Hai bộ hạ áp xếp chồng trên hai nửa bus** (phương án B, anh Hoài chốt 13/12/2026; tham số `topo = STK`).

| | |
|---|---|
| Cuộn cảm | LA, LB 230 µH (còn ≥ 160 µH ở 200 A), mỗi cuộn mang **trọn** dòng pack |
| Tụ | vào 300 µF mỗi nửa, ra 200 µF mỗi nửa, điện trở cân bằng 100 kΩ |
| PWM | 16 kHz, hai bộ lệch **180°** (bắt buộc), lấy mẫu 32 kHz |
| Vòng dòng | PI từng bộ; điểm đặt = dòng pack ± `di_bal` |
| Việc riêng | chia áp hai nửa tụ ra + **cân bằng điểm giữa M** (mục 5) |

Nhánh n nhánh song song (`topo = PAR`) **không được chọn**: mã còn trong nguồn, không chỉnh, không test. Phương án tụ bay không được hỗ trợ.

## 3. Máy trạng thái

`INIT → STANDBY → PRECHG_BUS → STANDBY_BUS → PRECHG_PACK → CONNECTED ⇄ RUN → STOPPING → DISCONNECT → DISCHARGE → STANDBY`; lỗi từ bất kỳ đâu → `FAULT`.

| Trạng thái | Việc làm | Điều kiện đi tiếp |
|---|---|---|
| INIT | hiệu chỉnh offset ADC, kiểm địa chỉ | xong, không lỗi |
| STANDBY | mọi contactor mở, khoá xung | `Run = 1` **và** có ≥ 1 mô-đun AC→DC Ready, áp bus ≥ 790 V (D-04) |
| PRECHG_BUS | đóng KBP (nạp mềm tụ vào), chênh ≤ 20 V thì đóng KB, nhả KBP | KB có phản hồi; quá 3 s → `PRECHG_BUS` |
| STANDBY_BUS | tụ vào đã nối bus, chưa nối pack | `Connect = 1` và đã có `Lim` |
| PRECHG_PACK kiểu 0 (mô-đun khớp áp) | kiểm áp pack trong cửa sổ `Lim`, không ngược cực, hai nửa bus lệch ≤ 15 V (D-17) → đóng KP− → kiểm dính KP+ bằng điện áp → nâng áp tụ ra tới áp pack (dòng ≤ 5 A) → khoá xung → **đo lại, chênh ≤ 4 V mới đóng KP+** (D-06 đòi ≤ 5 V); lệch hơn thì khớp lại | KP+ có phản hồi |
| PRECHG_PACK kiểu 1 (pack tự tiền nạp) | xả tụ ra về ~0 V → đóng KP− và KP+ ở 0 V → chờ BMS nạp tụ ra qua điện trở của pack | áp vào cửa sổ `Lim`; quá 5 s → `PRECHG` |
| CONNECTED | đã nối pack, khoá xung, dòng 0 | `Mode ≠ 0` |
| RUN | CC / CV / CP | `Mode = 0` → STOPPING |
| STOPPING | hạ dòng về 0 theo dốc công suất rồi khoá xung; **không** khoá xung khi còn dòng. Quá 3 s chưa về 0 → `SENSOR_I` | dòng < ngưỡng |
| DISCONNECT | mở KP− / KP+ ở dòng ~0 | `Connect = 0` |
| DISCHARGE | xả tụ ra: bơm ngược về bus (≤ 1 s); nếu `Run = 0`: mở KB → **chờ tiếp điểm phụ KB báo mở** → mới xả tụ vào; sau 100 ms áp không giảm → ngắt xả + `WELD` | < 60 V trong ≤ 5 s (D-13), không thì `DISCHARGE` |
| FAULT | lỗi không khẩn cấp đã hạ dòng theo dốc **trước khi** vào đây (`02-bao-ve.md` mục 2); lỗi còn lại khoá xung ngay. **EPO và dòng không tắt: lệnh mở rơ-le ngay, không chờ dòng về 0** (quyết định 07/12/2026). Lỗi khác: chờ dòng tắt qua đi-ốt, tối đa 20 ms, rồi mở | `FaultReset` khi `Run = 0` và hết nguyên nhân; lỗi dính tiếp điểm / dòng không tắt thì **không xoá được** (`Lockout`) |

## 4. Chuỗi điều khiển (mỗi mẫu 32 kHz)

Quy ước: **dòng dương = sạc pack**.

1. **Đích dòng**: CC và CV lấy `ISet`; CP lấy `PSet / Vpack`. Trần còn lại luôn có hiệu lực (CC vẫn bị trần `PSet`, CP vẫn bị trần `ISet`).
2. **Trần**: `Lim` của trạm (IChgMax, IDisMax), 150 A, 50 kW, giảm theo nhiệt (đế > 75 °C) và khi mất quạt, bóp theo áp bus (sạc: 830 → 800 V; xả: 925 → 945 V, về 0 ở cuối dải — để không phải cắt trong 790–950 V, D-01), bóp dòng sạc theo **dự trữ áp** `(d_max − thời gian chết) × Vbus − Vpack` từ 35 V xuống 5 V (Q2-1: pack cao + bus thấp thì giảm công suất thay vì để độ rộng xung chạm trần).
3. **Khâu giới hạn áp (CV)**: áp pack lọc 0,3 ms (không lọc thì gợn cộng hưởng cáp – tụ ra ~7 kHz bị khâu này khuếch đại khi pack trở thấp); hai khâu PI kẹp, một cho trần áp (VSet hoặc VMax) và một cho sàn (VSet hoặc VMin). Chọn-nhỏ-nhất giữa đích dòng và khâu áp → chuyển CC ↔ CV không giật.
4. **Dốc công suất**: `dI/dt ≤ 0,75 × slew / Vpack`. `slew` = 10 MW/s × (số mô-đun AC→DC Ready / 4); = 1 MW/s nếu **bất kỳ** mô-đun Ready nào báo `FfLost`, báo `SlewLimit` thấp hơn, hoặc mất bản tin Diag 300 ms (C-08, D-08). Hệ số 0,75 là dự trữ: công suất tại bus tăng nhanh hơn `Vpack × dI/dt` vì áp pack tăng theo dòng và cuộn cảm tích năng lượng.
5. **Hiệu chỉnh chậm** theo cảm biến dòng pack (nếu lắp), ±3 A: mẫu dòng cuộn cảm lệch vài phần mười A do thời gian chết.
6. **PI dòng từng cuộn cảm** + bù thuận áp tụ ra + bù `L·dI/dt` + bù thời gian chết → độ rộng xung, kẹp 0,055–0,95. Phép chia cho áp nửa bus dùng tổng hai nửa đã lọc 1 ms (yêu cầu của phần cứng) cộng phần lệch giữa hai nửa lấy tức thời.

**Đổi chiều sạc ↔ xả**: không có chế độ riêng. Mạch là nửa cầu đồng bộ nên dòng đi qua 0 liên tục; điểm đặt chỉ chạy theo dốc ở bước 4. Mô phỏng +150 → −150 A ở 320 V: 10,2 ms, vọt 0,5 %.

**Độ lợi vòng dòng**: khi đã nối pack dùng băng thông ~550 Hz (kp 0,8 V/A). Với tụ ra 50 µF của bản nháp đầu, 1,2 kHz từng tự kích với cáp dài; với 200 µF chưa thử lại băng thông cao hơn. Khi KP mở (khớp áp) dùng 1,2 kHz vì không có cáp.

## 5. Cân bằng điểm giữa (chỉ nhánh STK)

**Phát hiện khi mô phỏng:** hai bộ xếp chồng **tự nó không ổn định khi sạc**. Mỗi bộ là tải công suất không đổi trên nửa bus của mình: nửa nào áp thấp hơn thì bộ đó rút dòng nhiều hơn và càng kéo áp xuống. Không điều khiển, lệch 30 V phân kỳ tới quá áp trong ~10 ms ở 100 A.

Cách xử lý (đã chạy, đã thử):
- Hai bộ mang cùng một dòng pack, nên chia công suất giữa hai bộ = chia **áp tụ ra** `Vo1 : Vo2`.
- Đích lệch áp tụ ra `dv = k_np × (V1 − V2) × g(I)`, `k_np = 1,5` (phải > Vpack / Vbus ≈ 0,9 mới ổn định), kẹp ±40 V, ±25 % áp pack, và khi xả kẹp thêm theo dự trữ độ rộng xung; `g` đổi dấu theo chiều dòng.
- Vòng chia áp ra: `di_bal = 0,40 × (dv − (Vo1 − Vo2))`, kẹp ±10 A, cộng / trừ vào điểm đặt của hai bộ.

Kết quả: lệch 30 V về < 5 V sau 2–8 ms khi sạc, tới 20 ms khi xả 62 A ở 760 V, 34 ms ở 8 A. **Khi không có dòng thì không có lực cân bằng**: tụ vào lệch dung sai ±5 % cho lệch 47 V sau nạp mềm, điện trở cân bằng 100 kΩ kéo về rất chậm (~30 s) → việc của phần cứng (`02-bao-ve.md` mục 7).

## 6. CAN

500 kbit/s, 11 bit, chung đường với AC→DC. ID = gốc AC→DC + 0x10 + địa chỉ kênh m (1…15, đặt bằng DIP). Bảng đầy đủ: `can/bang-ban-tin.md`, file `can/rb_dcdc.dbc` (sinh bởi `can/gen_dbc.py`). **Là đề xuất, chờ duyệt.**

| Bản tin | ID | Chiều | Chu kỳ |
|---|---|---|---|
| Cmd (Run, Connect, Mode, PrechgMode, FaultReset, ISet, VSet, PSet, AliveCounter) | 0x110 + m | trạm → kênh | 20 ms |
| Status | 0x190 + m | kênh → trạm | 50 ms |
| Meas (VPack, IPack, VBus, **PBus**) | 0x210 + m | kênh → trạm | 20 ms |
| Meas2, MeasAux, Fault, Energy, Info, Diag | 0x290 / 0x310 / 0x390 / 0x490 / 0x510 / 0x710 + m | kênh → trạm | 100 – 1000 ms |
| Lim (VMax, VMin, IChgMax, IDisMax) | 0x410 + m | trạm → kênh | 100 ms |
| ParReq / ParRsp | 0x590 / 0x610 + m | — | để dành, **chưa làm** |

Kênh cũng nghe `Meas` của **kênh bạn** khi ghép song song (tham số `par_peer`) để cảnh báo lệch dòng (F-25).

Kênh **nghe** ba bản tin của mọi mô-đun AC→DC: Status (Ready, PAvail), MeasDC (Vbus), Diag (SlewLimit, FfLost). Test `test_can.py` đối chiếu vị trí bit của 5 tín hiệu này với bảng gốc của phiên AC→DC và kiểm 150 ID DC→DC không trùng 195 ID AC→DC.

Quy tắc: `AliveCounter` phải đổi mới tính là lệnh sống; `Lim` chỉ được nới khi chưa nối pack (đang nối chỉ nhận giá trị chặt hơn); chưa có `Lim` thì không nối pack; mất `Lim` > 1 s thì giữ ngưỡng cuối và cảnh báo.

**Ghép song song nhiều kênh vào một pack (điểm hở H5) — đề xuất:** một kênh chủ chạy CV, các kênh theo chạy CC với `ISet` = dòng đo của kênh chủ do trạm chép mỗi 20 ms. Firmware không cần thêm gì. Mới thử logic chia điểm đặt (hai pack riêng trong mô hình), **chưa** mô phỏng hai kênh chung một pack.

## 7. Lớp phần cứng (đã biên dịch, chưa chạy)

- HRTIM: Master 32 kHz kích ADC và nạp giá trị so sánh; bộ A = Timer A (PA8 / PA9), bộ B = Timer C (PB12 / PB13), đếm lên 16 kHz; ngõ 1 = van nối nguồn, ngõ 2 = van bù qua bộ tạo thời gian chết; ngõ lỗi FLT1 (PA12, chốt cứng) tắt mọi ngõ ra không qua phần mềm.
- Tâm xung bộ A ở giữa chu kỳ, bộ B ở đầu chu kỳ (lệch 180°) → hai lần lấy mẫu mỗi chu kỳ đều rơi vào giữa gợn của **cả hai** cuộn cảm (`test_pwm.py`).
- ADC: 5 bộ, mỗi bộ 2 kênh injected kích đồng thời; NTC đọc xen kẽ 1 kênh / ms.
- COMP1 / COMP2 + DAC3: chặn quá áp hai nửa tụ ra không qua phần mềm (F-27), ngưỡng do lõi đặt mỗi ms; vào HRTIM qua lỗi FLT4 và EEV6 → FLT6.
- FDCAN1 CAN cổ điển, nhận mọi khung chuẩn, lõi tự lọc.
- Watchdog trong (IWDG ~10 ms) + chân phát xung nuôi watchdog ngoài (N6).
- Chân PWM, ADC, contactor, tiếp điểm phụ theo `1-phan-cung/giao-cho-firmware.md` bản 1; CAN, quạt, LED, EPO, địa chỉ theo bo C của AC→DC. Khoá liên động đầu nối không có chân (mắc vào nguồn cuộn hút, firmware thấy qua tiếp điểm phụ). **Còn tạm** `[TAM]`: watchdog ngoài (PD13, bo chưa có mạch), ý nghĩa từng chân lỗi PD2…PD7. Ngõ ra xả tụ vào đảo mức (rơ-le thường đóng). Không có ngõ xả tụ ra. Thiếu file khởi động và linker script.
