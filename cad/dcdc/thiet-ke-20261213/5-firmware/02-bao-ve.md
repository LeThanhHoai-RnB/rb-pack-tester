# Firmware DC→DC — bảo vệ

Bản 2 (13/12/2026), sau soát chéo lượt 2: định mức ±150 A, mạch xếp chồng. Ngưỡng là **đề xuất** `[DX]` hoặc **giả định** `[GD]` trong `src/core/dcd_params.c`, trừ các số đã chốt ở `0-he-thong/` hoặc lấy từ `1-phan-cung/giao-cho-firmware.md` bản 1 (ghi rõ). Cột "Mô phỏng" lấy từ `test/ket-qua/test_seq_STK.txt`. **Chưa có số đo thật.**

## 1. Ba lớp

1. **Mạch cứng** (không qua phần mềm, việc của phần cứng): quá dòng ±200 A, nửa bus 488 V (hệ thống chốt 13/12, bằng bo điều khiển dùng lại), nửa đầu ra 440 V, lỗi driver → chốt → khoá driver. Firmware chỉ đọc trạng thái chốt (`HW_TRIP`) và phát xung xoá chốt.
2. **Nhanh, 32 kHz**: phản ứng trong 1–4 mẫu.
3. **Chậm, 1 kHz**: có thời gian trễ, lọc.

## 2. Lỗi nào khoá xung ngay, lỗi nào hạ dòng theo dốc trước (W-4)

**Hạ dòng về 0 theo dốc công suất, xong mới khoá xung và báo lỗi** (tối đa 500 ms; quá hạn thì khoá luôn). Trong lúc hạ, bản tin `Fault` đã báo mã lỗi:

| Lỗi | Nguồn |
|---|---|
| OVERTEMP | đế tản nhiệt > 85 °C trong 2 s |
| NTC | cảm biến nhiệt hở / chập |
| OVERLOAD | quá tải kéo dài |
| PACK_OV (mức chậm), PACK_UV | pack vượt VMax + 3 V trong 0,5 s; dưới VMin − 10 V |
| BUS_UV (mức chậm) | bus < 780 V trong 20 ms |
| CAN_TIMEOUT | mất lệnh trạm 200 ms |
| PH_IMBAL | lệch dòng giữa hai bộ (mức chậm) |

Quạt hỏng **không phải lỗi**: cảnh báo `FAN_FAIL` + giảm dòng còn 50 % theo dốc (Q2-4; hệ số 50 % là `[GD]`, chờ phần cứng / cơ khí). Dừng thường (`Mode = 0`) cũng chỉ hạ theo dốc; nếu sau 3 s dòng chưa về 0 thì coi là hỏng đo dòng (`SENSOR_I`).

**Khoá xung ngay trong cùng mẫu** — mọi lỗi còn lại, vì hoặc là khẩn cấp, hoặc phép đo dùng để hạ dốc không còn tin được:

| Nhóm | Lỗi |
|---|---|
| Dừng khẩn, mạch cứng | EPO, HW_TRIP, INTERLOCK |
| Quá dòng, ngắn mạch | SW_OC, OUT_OC, PACK_SHORT, I_NOT_OFF |
| Quá áp | PACK_OV mức nhanh (VMax + 10 V), BUS_OV, NP_IMBAL |
| Bus không còn dùng được | BUS_UV mức nhanh (bus < pack + 20 V, D-03), BUS_NOT_READY |
| Phép đo hỏng | SENSOR_I, SENSOR_V |
| Contactor | KB_FB, KPOS_FB, KNEG_FB, WELD, REVERSE, PACK_WINDOW, PRECHG, PRECHG_BUS, DISCHARGE |
| Bộ điều khiển | TASK_OVERRUN, SELFTEST |

Điểm cần phiên hệ thống xác nhận: bảng soát chéo nêu "cảm biến" trong nhóm phải hạ dốc. Firmware **chỉ** hạ dốc khi hỏng cảm biến **nhiệt**; hỏng cảm biến dòng / áp thì khoá ngay vì vòng điều khiển đang chạy trên số sai.

Mô phỏng (đo trên mô hình mạch, cửa sổ 2 ms):

| Ca | Hạ dốc mất | Dòng lúc khoá xung | Dốc công suất lớn nhất |
|---|---|---|---|
| Mất lệnh trạm khi sạc 150 A / 320 V | 10 ms (lỗi sau 195 ms kể từ khung cuối) | 0,8 A | 7,7 MW/s |
| Mất lệnh, dốc 0,25 MW/s (1 / 4 mô-đun Ready + FfLost), pack 760 V / 62 A | 251 ms | 0,7 A | ≤ 0,25 MW/s đặt |
| Quá nhiệt khi sạc 150 A | 7 ms | 0,1 A | 7,4 MW/s |
| NTC hở khi xả 150 A | 10 ms | 0,2 A | 7,5 MW/s |
| Quá tải kéo dài | 10 ms | 0,1 A | — |

## 3. Lỗi cấm chạy lại (F-10)

`WELD`, `I_NOT_OFF`, và `KB_FB` / `KPOS_FB` / `KNEG_FB` ở chiều **lệnh mở mà tiếp điểm phụ vẫn báo đóng** đặt cờ `Lockout`: `FaultReset` qua CAN **không xoá được**, chỉ hết khi tắt nguồn điều khiển (sau khi người kiểm tra contactor). `Status.Lockout` (bit 23) báo cho trạm. Mô phỏng: gửi `FaultReset` sau `WELD` và sau `I_NOT_OFF` → vẫn `FAULT`.

## 4. Bảng bảo vệ

| Bảo vệ | Điều kiện | Ngưỡng | Thời gian | Lỗi | Mô phỏng |
|---|---|---|---|---|---|
| Quá dòng cuộn cảm (mềm) | \|iL\| tức thời | 185 A `[DX]` (mạch cứng 200 A) | 2 mẫu | SW_OC | 1 ms |
| Quá dòng ra pack | \|dòng pack\| | 175 A `[DX]` | 4 mẫu | OUT_OC | 1 ms |
| Dòng đo vượt giới hạn của trạm (F-15) | \|dòng pack\| > Lim + 5 A + 5 % trong khi lệnh đã nằm trong Lim | `[DX]` | 20 ms | OUT_OC | Lim 80 A, dòng thật 114 A: 21 ms |
| Ngắn mạch phía pack | áp tụ ra sụp > 100 V dưới áp đã lọc | `[DX]` | 3 mẫu | PACK_SHORT | khoá xung 1 ms; đỉnh cuộn cảm 200 A (mạch cứng cắt), 219 A nếu không có mạch cứng |
| Dòng không tắt sau khoá xung (F-03) | đã khoá xung 2 ms mà \|dòng\| còn > 10 A trong 0,5 ms | `[DX]` | 2,5 ms | I_NOT_OFF | van chập khi sạc 100 A: lệnh mở contactor sau 3 ms khi pack còn 92 A (cắt có tải; cầu chì là lớp sau); đỉnh cuộn cảm 339 A |
| Quá áp pack nhanh | áp ra > VMax + 10 V, hoặc > 830 V | `[DX]` | 3 mẫu | PACK_OV | 1 ms |
| Pack tự ngắt lúc sạc (F-27) | cuộn cảm còn > 10 A, dòng pack đo được < 30 % dòng cuộn cảm, áp ra vượt giá trị lọc chậm > 25 V | `[DX]` | 2 mẫu | PACK_OV | mục 7, điểm 1 |
| Bộ so sánh trong chip trên áp hai nửa tụ ra (F-27) | áp mỗi nửa > (VMax + 10 V) / 2 + 25 V, trần 436 V | `[DX]` | không qua phần mềm (~16 ns theo datasheet) | HW_TRIP | mục 7, điểm 1. **Chỉ biên dịch, chưa chạy trên chip** |
| Quá áp pack chậm | > VMax + 3 V | `[DX]` | 500 ms, **hạ dốc** | PACK_OV | 492 ms |
| Thấp áp pack | < VMin − 10 V | `[DX]` | 200 ms, **hạ dốc** | PACK_UV | 171 ms |
| Ngược cực | áp cọc pack < −10 V (mọi trạng thái) | `[DX]` | 5 ms | REVERSE | KP không đóng, dòng 0 |
| Áp pack ngoài cửa sổ | ngoài VMin…VMax trước khi đóng | theo `Lim` | 200 ms | PACK_WINDOW | không đóng |
| Khoá liên động đầu nối (F-23) | khoá liên động mắc nối tiếp nguồn cuộn hút (không có chân riêng): contactor pack đã đóng mà tiếp điểm phụ nhả ngoài lệnh | — | 2 ms sau khi tiếp điểm phụ nhả | INTERLOCK | rút đầu nối ở ±150 A: contactor nhả bằng phần cứng **khi còn tải**, firmware khoá xung sau 12 ms (10 ms là thời gian nhả của contactor trong mô hình); PACK_OV / PACK_SHORT bắt cùng lúc; áp ra đỉnh 509 V. Hở từ trước: contactor không đóng được → KNEG_FB |
| Quá áp bus | bus > 955 V; nửa bus > 484 V | bus `[DX]`; nửa bus theo hệ thống (chốt cứng 488 V / nửa) | 1 mẫu | BUS_OV | 957 V: 1 ms. **949 V: không cắt**, dòng xả bóp về 0 (D-01) |
| Thấp áp bus | < 780 V | `[DX]` | 20 ms, **hạ dốc** | BUS_UV | 770 V: 21 ms. **791 V: không cắt**, dòng sạc bóp về 0 |
| Bus không còn cao hơn pack | bus < pack + 20 V | **chốt D-03** | 3 mẫu | BUS_UV | 3 ms, dòng ngược đỉnh 0 A |
| Lệch hai nửa bus | > 30 V khi đang có dòng (theo phần cứng); > 60 V khi không có dòng `[DX]` | — | 20 ms | NP_IMBAL | xem mục 7, điểm 2 |
| Chưa sẵn sàng vì hai nửa bus lệch (D-17) | > 15 V lúc chờ nối pack | chốt D-17 | — | cảnh báo START_INHIBIT, không nối pack | tụ lệch ±5 %: lệch 40 V, tự nối pack sau 33 s |
| Lệch hai nửa tụ ra | > 40 V ngoài đích | `[DX]` | 200 ms | NP_IMBAL | — |
| Quá nhiệt | đế > 75 °C: giảm dòng theo dốc (Q2-4); > 85 °C | `[GD]` chờ tản nhiệt thật | 2 s, **hạ dốc** | OVERTEMP | mục 2 |
| NTC hở / chập | — | `[GD]` | 1 s, **hạ dốc** | NTC | mục 2 |
| Quạt đứng | < 800 vòng/phút | `[GD]` | 5 s | cảnh báo FAN_FAIL | 150 A → 75 A, vẫn chạy; quạt chạy lại thì trả dòng |
| Contactor không đóng / không nhả | tiếp điểm phụ khác lệnh | — | 100 ms | KPOS_FB, KNEG_FB, KB_FB | đạt cả ba |
| Contactor dính mà tiếp điểm phụ báo sai | KP: sau khi đóng KP−, áp tụ ra nhảy lên áp pack. KB: bật xả tụ vào 100 ms mà áp không giảm ≥ 3 % | 20 V `[DX]`; 3 % `[GD]` | 100 ms | WELD | đạt; điện trở xả chỉ gánh bus 99 ms rồi ngắt |
| Nạp mềm bus hỏng | tụ vào không lên | — | 3 s | PRECHG_BUS | đạt |
| Mất lệnh CAN | không có Cmd mới (AliveCounter đổi) | 200 ms (0-he-thong) | **hạ dốc** | CAN_TIMEOUT | mục 2 |
| Mất `Lim` | > 1 s | (0-he-thong) | giữ ngưỡng cuối | cảnh báo NO_LIMITS | vẫn RUN + cảnh báo |
| AC→DC hết Ready / im lặng | không còn mô-đun nào Ready | 200 ms | khoá xung ngay | BUS_NOT_READY | 30 ms / 180 ms |
| Quá tải kéo dài | > 110 % | `[DX]` | 10 s, **hạ dốc** | OVERLOAD | mục 2 |
| Lệch dòng khi ghép song song (F-25) | \|dòng kênh mình − dòng kênh bạn\| > 15 A | `[DX]` | 1 s | cảnh báo SHARE_MISMATCH | lệch 5 A: không báo; lệch 40 A: báo, vẫn chạy |
| Ngắt 32 kHz treo | tác vụ chậm thấy nhịp nhanh đứng | — | 5 ms | TASK_OVERRUN | 5 ms, ngừng nuôi watchdog |
| E-STOP | mất `EPO_OK` | — | ngay | EPO | khoá xung 2 ms, **lệnh mở rơ-le sau 1 ms, không chờ dòng về 0**, ở cả +150 và −150 A |

Giới hạn khi pack cao / bus thấp (Q2-1): dòng sạc bị bóp theo dự trữ áp `(d_max − thời gian chết) × Vbus − Vpack`, từ 35 V xuống 5 V thì về 0, để độ rộng xung không chạm trần. Mô phỏng, đặt 150 A / trần 50 kW: pack 760 V bus 880 V → 65 A (50 kW, không bị bóp); 780 V / 880 V → 64 A (50 kW); 795 V / 880 V → 46 A (36 kW); 780 V / bus 845 V → 0 A. Không ca nào lỗi, độ rộng xung không chạm trần.

## 5. Trình tự contactor

- **Đóng KP+ (W-2, D-06):** khớp áp xong → khoá xung → đo lại → chênh > 4 V thì khớp lại, không đóng. Mô phỏng: đóng lúc chênh 0,1 V, xung 0,7 A.
- **Xả tụ vào (W-3, F-12):** rơ-le xả loại thường đóng (Q2-3: cấp điện cuộn hút = ngừng xả; firmware đảo ở lớp phần cứng). Chỉ cho xả khi KB và KBP đã có lệnh mở ≥ 20 ms **và** tiếp điểm phụ KB báo mở; sau 100 ms áp phải giảm ≥ 3 %, không thì ngắt xả + `WELD`. Mô phỏng dừng thường: 0 ms chồng lấn giữa xả và KB đóng.
- **EPO:** Stop rồi mở rơ-le ngay (anh Hoài quyết 07/12/2026). `I_NOT_OFF` cũng mở ngay.
- **Lỗi khoá ngay khác:** dòng tắt qua đi-ốt, chờ tối đa 20 ms rồi mở. Mô phỏng ở 150 A: lệnh mở sau 4 ms khi dòng còn 0,0 A.
- **Lỗi hạ dốc:** mở KP ở ~0 A.
- `open_loaded_cnt` đếm số lần phải mở khi còn dòng.

## 6. Cảm biến hỏng — nguồn đối chiếu thứ hai

| Cảm biến | Đối chiếu với | Lỗi | Mô phỏng (đang sạc 80 A) |
|---|---|---|---|
| Dòng cuộn cảm LA, LB | nhau và cảm biến dòng pack | SENSOR_I | đọc 0, sai hệ số 0,7–1,3, kẹt: **mạch cứng (nửa bus / quá dòng) cắt trước** trong 1–6 ms, đỉnh cuộn cảm tới 200 A |
| Dòng pack | trung bình hai dòng cuộn cảm | SENSOR_I | đọc 0 hoặc sai 20 %: 4–6 ms |
| Áp tụ ra Vo1, Vo2 | áp cọc pack + áp ước lượng từ độ rộng xung | SENSOR_V / PACK_SHORT | đọc 0: 1 ms; sai 20 %: 9–10 ms (qua mạch cứng) |
| Áp cọc pack | tổng Vo1 + Vo2 | SENSOR_V | sai 10 % hoặc kẹt: 50 ms |
| Áp nửa bus | áp bus do AC→DC báo qua CAN | cảnh báo > 20 V; lỗi > 60 V | sai 15 %: mạch cứng cắt 4 ms; đọc 0: 1 ms |
| Một bộ mất xung driver | hai dòng cuộn cảm lệch nhau | — | mạch cứng + BUS_OV sau 2 ms |

**Hạn chế đã thấy:**
- Phần lớn ca hỏng cảm biến dòng / áp được **mạch cứng** bắt trước firmware. Mạch so sánh cứng là bắt buộc.
- KP+ dính **và** tiếp điểm phụ của nó báo sai (hai hỏng cùng lúc): lúc đóng KP− tụ ra nạp thẳng từ pack, xung 639 A trong mô hình. Firmware chỉ báo lỗi sau đó. Muốn tránh phải đo áp hai phía từng cực contactor.
- Khoá liên động đầu nối không có chân riêng: firmware chỉ biết **sau khi** contactor đã nhả (qua tiếp điểm phụ), nên rút đầu nối lúc đang chạy là cắt có tải. Muốn khoá xung trước khi contactor nhả thì cần tiếp điểm báo trước vào một chân của chip.
- Khoá cứng chống ngược cực (N7) và watchdog ngoài chưa có trên bo (hệ thống đang trình anh Hoài, Q3-4).

## 7. Việc firmware không cứu được — gửi phần cứng / hệ thống

1. **Pack tự ngắt khi đang sạc** (BMS mở contactor): năng lượng hai cuộn cảm dồn vào tụ ra. Firmware đã thêm phát hiện riêng (F-27: dòng pack về 0 trong khi áp ra tăng nhanh). Với tụ ra 200 µF: 150 A / 320 V → áp ra đỉnh 509 V (trước khi thêm: 563 V); 62 A / 760 V → **831 V** (trước: 861 V; ngưỡng cứng 440 V mỗi nửa = 880 V). Phần còn lại là năng lượng cuộn cảm + 2 mẫu phát hiện; muốn thấp hơn phải có mạch cứng chặn quá áp đầu ra. Bộ so sánh trong chip (đề xuất của phần cứng; đã đối chiếu tài liệu chip, xem `TOM-TAT-FIRMWARE.md` mục 4) **gần như không giảm thêm cú vọt** trong mô phỏng: với VMax đặt sát pack 20 V, 150 A / 320 V vọt 496 V thay vì 509 V; 62 A / 760 V vẫn 831 V. Lý do: ngưỡng mỗi nửa phải chừa ~25 V cho vòng cân bằng điểm giữa, và ở dòng lớn năng lượng cuộn cảm (5 J ở 150 A) quyết định cú vọt chứ không phải thời gian phát hiện. Giá trị của nó là lớp chặn không phụ thuộc ngắt phần mềm. Muốn giữ vọt dưới 50 V như phần cứng nêu thì ngưỡng phải bám sát áp pack thật (≤ 20 V mỗi nửa) — chưa làm vì dễ cắt nhầm khi bước tải. Ngưỡng 25 V của lớp phần mềm là thoả hiệp: 12 V thì cắt nhầm khi áp pack nhảy bậc ~30 V; chưa thử với hai kênh ghép song song vào pack trở cao.
2. **Hai nửa bus lệch nhau khi chưa có dòng.** Tụ vào lệch dung sai ±5 % → sau nạp mềm hai nửa lệch **47 V** (điện trở cân bằng 100 kΩ quá yếu, hằng số thời gian ~30 s). Ngưỡng 30 V của phần cứng sẽ cắt ngay lúc chờ. Firmware dùng 60 V khi không có dòng (hệ thống tạm chấp nhận); có dòng thì vòng cân bằng kéo về < 7 V. Ở bus 930 V, lệch 47 V đã vượt 488 V / nửa của mạch cứng.
3. **D-01 đòi không cắt tới 950 V** = 475 V mỗi nửa; mạch cứng chốt 488 V mỗi nửa, ngưỡng mềm 484 V → còn 9 V cho lệch + gợn (hệ thống đã chốt, mục 2.9 của `0-he-thong/04-soat-cheo.md`).
4. **Dự trữ quá dòng cứng:** ở 150 A đỉnh gợn cuộn cảm 169 A; mạch cứng 200 A, cuộn cảm còn 160 µH ở 200 A.
5. **Rơ-le xả thường đóng + KB dính + mất nguồn 24 V:** điện trở xả gánh bus liên tục, firmware không can thiệp được.
6. **Điện trở xả 5,6 kΩ** (phần cứng đổi 13/12): firmware cho tối đa 5,5 s để xuống 60 V (phần cứng tính tay 3,8–4,1 s; D-13 đòi 5 s). Phép thử dính KB (100 ms áp phải giảm ≥ 3 %) vẫn dùng được: dự kiến giảm ~7 %. Mô hình của firmware chỉ có tụ vào nên xả nhanh hơn (2,2 s) — **thời gian xả thật chưa được firmware kiểm**.
