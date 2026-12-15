# Giao cho phiên `dcdc-firmware` — bản 2 (13/12/2026)

Thay bản 1. **Đã chốt (anh Hoài, 13/12):** phương án B, ±150 A, mô-đun IGBT Infineon FF450R12ME7_B11, và các mã ở `03-ho-so-chon-ma.md`. **Mới ở bản 2:** đã có schematic (ERC 0 lỗi) nên mục 4 là chân thật; bo điều khiển là bo C của AC→DC **dùng lại nguyên**; bảng bảo vệ cứng mục 5 đổi theo cái bo C thật sự có. Số liệu điều khiển vẫn là tính tay và mô phỏng với van lý tưởng (`mo-phong/ket-qua.md`); chưa có gì được đo.

## 1. Mạch

Hai bộ hạ áp/tăng áp hai chiều xếp chồng, mỗi bộ trên một nửa bus, **mỗi nửa một nhánh** (không xen kẽ trong một nửa). Điểm giữa M là riêng của kênh.

```
bus DC+ ─ FB ─ KB ─┬──────┬── S1 ─┬─ LA ─┬─ FP+ ─ KP+ ─ pack+     vA = dA·Vu
            (KBP+R)│      Cu      S2     Co1                       vB = dB·Vl
                   │  M ──┼───────┴──────┼── M                     Vpack = Vo1 + Vo2
                Rxả+Kxả   Cl      S3     Co2
bus DC− ───────────┴──────┴── S4 ─┴─ LB ─┴─ FP− ─ KP− ─ pack−
```

S1/S2 bù nhau, S3/S4 bù nhau. Dòng dương = sạc pack (cùng quy ước với `00-yeu-cau-dcdc.md`).

## 2. Thông số cho mô hình điều khiển

| Thông số | Giá trị | Ghi chú |
|---|---|---|
| Bus | 880 V; chạy 840–920; không cắt 790–950 | |
| Pack | 50–800 V, ±150 A, 50 kW | 150 A đã chốt; còn lại là giả định của phiên hệ thống |
| Tần số đóng cắt | **16 kHz** mỗi nửa cầu; lấy mẫu và cập nhật ở đỉnh và đáy sóng mang, tức **32 kHz** | Trả lời điểm lệch L8: 32 kHz là tần số điều khiển, không phải tần số đóng cắt |
| Lệch pha sóng mang giữa hai nửa | **180°, bắt buộc** | Ở 0° thành phần 16 kHz cộng hưởng với giàn tụ AC→DC: 149 A rms trên cáp bus trong mô phỏng |
| Dead-time | 1,5 µs (nếu chọn IGBT); sẽ chốt theo mô-đun | |
| LA = LB | 230 µH ở dòng 0, giảm còn ≥ 160 µH ở 200 A; điện trở ~5 mΩ | Cuộn đặt riêng, chưa thiết kế từ |
| Cu = Cl | 300 µF film mỗi nửa | Điện dung đặt lên bus: 150 µF mỗi kênh |
| Co1 = Co2 | **200 µF** mỗi nửa (mô phỏng đã chạy với 100 µF) | Cộng hưởng LA–Co1: 742 Hz |
| Cáp bus tới kênh | 1–5 µH (ràng buộc đi dây) | |
| Cáp + pack | chưa có số; mô phỏng quét 1–50 µH, 20–500 mΩ | |
| Độ rộng xung | 0,054–0,952; xung hẹp nhất ~3 µs | Pack 800 V khi bus < ~850 V không giữ đủ dòng |
| Điện trở cân bằng | 100 kΩ mỗi nửa | |

## 3. Yêu cầu của phần cứng đối với firmware

| # | Yêu cầu | Vì sao (mô phỏng) |
|---|---|---|
| 1 | **Vòng cân bằng điểm giữa là bắt buộc**, chạy mọi lúc có dòng | Không có vòng này, lệch 30 V ban đầu thành 700 V trong dưới 50 ms: hai vòng dòng độc lập làm mỗi nửa là tải công suất không đổi |
| 2 | Tay chỉnh cân bằng: lệch điểm đặt dòng giữa hai nửa trong lúc quá độ để làm lệch Vo1 − Vo2; dấu đảo theo chiều dòng | Ở xác lập iLA = iLB; công suất mỗi nửa tỉ lệ với Vo1, Vo2. Mô hình tham khảo: `mo-phong/sim_dcdc.py`, đoạn "can bang diem giua" |
| 3 | Khi tính độ rộng xung từ điện áp cần ra, chia cho áp nửa bus **đã lọc khoảng 1 ms**, không dùng giá trị tức thời | Cáp bus ≥ 10 µH làm hệ mất ổn định nếu dùng giá trị tức thời |
| 4 | Vòng dòng phải dập dao động LA–Co1 / LB–Co2 (742 Hz), cả kiểu vi sai giữa hai nửa | Ở vòng hở dao động vi sai gần như không tắt |
| 5 | Phát hiện ngắn mạch cọc ra bằng áp ra sụt (ví dụ Vo < ngưỡng trong khi dòng đang ở giới hạn) | Bảo vệ quá dòng cứng không tác động: vòng dòng vẫn giữ 150 A vào điểm ngắn mạch |
| 6 | Khi lệch hai nửa bus vượt ngưỡng (đề xuất 30 V) hoặc một nửa vượt 480 V: khóa xung, mở KB và KP | Van chập ở pack áp thấp đẩy một nửa bus lên 710–870 V |
| 7 | Không chạy khi dòng đặt gần 0 quá lâu mà không giám sát lệch nửa bus | Khi dòng ≈ 0 vòng cân bằng không có tác dụng |
| 8 | Giới hạn độ rộng xung trên ~0,97 và báo "không đủ áp bus" thay vì bão hòa im lặng | Pack sát 800 V với bus thấp |

## 4. Tín hiệu (theo schematic `schematic/rb-dcdc.kicad_sch` và `so-do-chan-mcu.csv` của bo C)

Bo C không sửa bo mạch. Tên van: S1 = T1 của mô-đun trên QU, S2 = T2 của QU, S3 = T1 của mô-đun dưới QL, S4 = T2 của QL.

| Tín hiệu | Chân MCU | Ghi chú |
|---|---|---|
| PWM S1 / S2 | PA8 / PA9 — HRTIM CHA1 / CHA2 | Giắc driver pha A của bo C → bo GD-U. Cặp bù cùng timer A |
| PWM S3 / S4 | PB12 / PB13 — HRTIM CHC1 / CHC2 | Giắc driver pha B → bo GD-L. Timer C lệch pha 180° so với timer A |
| **Van tích cực** | nửa trên: **S1** (Vo1 = d(S1) × Vu); nửa dưới: **S4** (Vo2 = d(S4) × Vl) | Nửa dưới ngược với nửa trên: tăng độ rộng CHC2 thì Vo2 tăng |
| Kênh PWM không dùng | CHB1/2, CHD1/2, CHE1/2, CHF1/2 | Để tắt |
| Khoá xung cứng | PA12 (HRTIM FLT1) | Khi lỗi bo C tắt kênh 1 ngay, kênh 3 sau ~3 µs (mạch khoá của NPC). Tức S2 và S4 tắt trễ ~3 µs |
| iLA, iLB | PA0 (ADC1 IN1), PA6 (ADC2 IN3) | LA 205-S 1:2000, tải 10 Ω: ADC = 1,65 V + 2,5 mV/A |
| Vo1, Vo2 | PA1 (ADC1 IN2), PA7 (ADC2 IN4) | Kênh VGA, VGB. Bo SD: 2,0 mV/V; ADC = 1,65 V + 3,0 mV/V; bão hoà trên ~550 V |
| Vbus trước KB | PB1 (ADC3 IN1) | Kênh VGC. Bo SD: 1,0 mV/V; ADC = 1,65 V + 1,5 mV/V |
| Vu, Vl | PE14 (ADC4 IN1), PE10 (ADC5) | Kênh VDCP, VDCN. Bo SD: 3,08 mV/V; ADC ≈ 4,6 mV/V (không dời mức) |
| Vpack có dấu | PE11 (ADC5) | Kênh VOUT. ADC = 1,49 V + 1,49 mV/V; đo −895…+1000 V. Mức 0 phải hiệu chuẩn (sai số ~1 %) |
| Ipack | PE15 (ADC4 IN2) | LEM IN 200-S, 1000 vòng, tải 10 Ω: ADC = 1,65 V + 5 mV/A. ADC 12 bit không đạt ±0,2 % |
| Kênh dòng thứ ba (PB0) | — | Không nối; đọc về 1,65 V |
| NTC tản nhiệt, cuộn cảm | PE12, PE8, PE9 | Ba NTC ngoài. NTC trong mô-đun không dùng |
| Lệnh cuộn hút | PD8 = KB, PD9 = nạp mềm KBP, PD10 = KP+, PD11 = KP−, PD13 = rơ-le xả KXA **(thường đóng: PD13 = 1 là NGỪNG xả; phải cấp trước khi đóng KBP)** | PD12 không dùng. Đóng KP+ và KP− lệch nhau ≥ 0,3 s (mỗi cái hút 3,6 A lúc đóng) |
| Tiếp điểm phụ | PE3 = KB, PE4 = KP+, PE5 = KP− | |
| Lỗi | PD2 quá dòng, PD3 quá áp, PD4 driver GD-U, PD5 driver GD-L, PD7 chốt lỗi | PD6 không dùng |
| CAN, địa chỉ, quạt, SWD | như AC→DC | |

Hệ số ADC ở trên tính từ giá trị linh kiện trong schematic (AMC1411 hệ số 1; tầng vi sai bo C 10 kΩ / 15 kΩ: ADC = 1,5 × Vin + mức dời), **chưa hiệu chuẩn**.

## 5. Bảo vệ cứng — theo cái bo C thật sự có

| Bảo vệ | Ngưỡng | Hành động | Ghi chú |
|---|---|---|---|
| Quá dòng cuộn cảm | ±190 A | Khoá xung, chốt | Bản 1 ghi ±200 A |
| Quá áp từng nửa bus | 488 V | Khoá xung, chốt | Bản 1 ghi 480 V; đổi một điện trở trên bo C nếu cần |
| DESAT | theo driver | Tắt mềm, báo lỗi | |
| Dừng khẩn | — | Cắt nguồn cuộn hút, khoá xung | |
| Quá áp từng nửa đầu ra | — | **Không có mạch cứng** | Firmware phải tự cắt ở 440 V |
| Ngược cực pack | — | **Không có mạch cứng** | Firmware phải đọc Vpack có dấu và cấm đóng KP khi < −10 V |
| Watchdog cứng | — | **Không có** | Dùng watchdog trong MCU; treo MCU thì xung không tự khoá |

Ba dòng "không có" là điểm hở phần cứng (`04-schematic-layout-bom.md` mục 6), chưa có quyết định thêm bo phụ hay không. Firmware nên viết như thể chúng không bao giờ có.

Sau khi khoá xung ở ±150 A, dòng cuộn cảm về 0 sau 0,08–0,34 ms (mô phỏng); contactor nhả ≤ 10 ms.

## 6. Trả lời và câu còn mở

1. Lệch pha: 180°, không để tuỳ chọn.
2. Cảm biến dòng pack: có, LEM IN 200-S (anh Hoài duyệt 13/12).
3. Dead-time: datasheet mô-đun ghi trễ tắt 0,39 µs ở 25 °C (450 A, 600 V, điện trở cổng của hãng); tôi **chưa tính** dead-time cho điện trở cổng 2,2 Ω và lái −5 V. Đề xuất bắt đầu ở 2 µs và chốt bằng đo xung kép.
4. Còn cần phiên firmware trả lời: HRTIM timer A và C chạy độc lập có đủ không, và ADC5 có lấy mẫu đồng bộ với đáy sóng mang của cả hai timer được không.
