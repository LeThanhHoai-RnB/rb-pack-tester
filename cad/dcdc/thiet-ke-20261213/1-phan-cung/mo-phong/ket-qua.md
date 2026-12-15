# Kết quả mô phỏng tầng DC→DC — phương án B, 150 A (bước 3)

Bản 13/12/2026, phiên `dcdc-phan-cung`. **Mô phỏng trên máy, chưa có gì được đo.** Cần kỹ sư điện tử công suất xem lại trước khi dùng để chốt linh kiện.

## 0. Mô hình và giới hạn

- `sim_dcdc.py`: mô hình tự viết bằng Python, hai kiểu: đóng cắt (bước 0,25 µs) và trung bình (bước 1 µs). Số liệu thô: `ket-qua-sim.txt`. Chạy lại: `python sim_dcdc.py tatca` (khoảng 3 phút).
- Van **lý tưởng**: không sụt áp, không dead-time, không tổn hao đóng cắt, không trễ tính toán của vi điều khiển. Vì vậy mô phỏng này không cho số tổn hao, và độ ổn định vòng điều khiển là lạc quan hơn thực tế.
- Bộ điều khiển trong mô hình là của tôi viết để có vòng kín (hai vòng dòng PI băng thông 1 kHz + vòng cân bằng điểm giữa), **không phải firmware**.
- Tầng AC→DC được thay bằng mô hình rút gọn phía DC: nguồn công suất có vòng áp PI (hệ số như `sim_afe.py`), bù tải, droop 17,6 V, trễ 0,3 ms, một giàn tụ 1500 µF. Không có lưới, không có giới hạn dòng pha. So với mô hình gốc của AC→DC: có bù tải thì gần (862–897 V so với 852–895 V); mất bù tải thì mô hình của tôi **bi quan hơn** (754–1000 V so với đỉnh 951 V). Kết luận về bus ở mục 2 chỉ có giá trị định hướng.
- Pack và cáp: nguồn áp + điện trở + điện cảm, dải giả định tổng quát 1–50 µH, 20–500 mΩ (dải do phiên hệ thống ước, chưa ai xác nhận). Không dùng số của pack nào.
- Kiểm chéo: một điểm xác lập vòng hở chạy thêm trên ngspice (`kiemcheo_xaclap.cir`, `kiemcheo_xaclap.txt`).

Thông số mạch dùng trong mô phỏng: bus 880 V; LA = LB = 230 µH, 5 mΩ; tụ vào riêng 300 µF mỗi nửa; tụ ra 100 µF mỗi nửa; 16 kHz, hai nửa lệch pha 180°; cáp bus 1 µH, 2 mΩ; giới hạn 150 A và 50 kW.

## 1. Xác lập

| Bus | Pack | Dòng đặt | Dòng cuộn cảm TB | Gợn đỉnh–đỉnh | Đỉnh | Dòng gợn tụ vào (rms, mỗi nửa) | Gợn áp nửa bus | Gợn áp pack | Gợn dòng pack (rms) |
|---|---|---|---|---|---|---|---|---|---|
| 880 | 50 | +150 | 150 | 8,5 | 154 | 41 | 2,3 | 0,33 | 0,11 |
| 880 | 200 | +150 | 150 | 22 | 161 | 69 | 6,6 | 0,70 | 0,25 |
| 880 | 333 | +150 | 144 | 29 | 158 | 72 | 7,4 | 0,40 | 0,13 |
| 880 | 333 | −150 | −149 | 28 | −163 | 74 | 7,5 | 0,64 | 0,22 |
| 880 | 440 | +114 | 111 | 30 | 126 | 56 | 5,8 | 0,19 | 0,17 |
| 880 | 600 | +83 | 82 | 25 | 95 | 40 | 3,8 | 0,70 | 0,24 |
| 880 | 800 | +62,5 | 62 | 7,5 | 66 | 16 | 1,0 | 0,39 | 0,16 |
| 920 | 333 | +150 | 144 | 30 | 159 | 72 | 7,3 | 0,60 | 0,23 |
| 920 | 440 | +114 | 111 | 31 | 126 | 56 | 5,9 | 0,10 | 0,11 |
| 840 | 800 | +62,5 | **34** | 3 | 36 | 6 | 0,3 | 0,15 | 0,09 |

Đơn vị V và A. Dòng trung bình thấp hơn dòng đặt ở vài hàng vì giới hạn 50 kW tính trên áp tại cọc (pack + sụt áp trên 0,1 Ω).

Nhận xét:

- **Đạt:** gợn dòng cuộn cảm ≤ 31 A (≤ 21 % của 150 A), đỉnh ≤ 163 A, dưới ngưỡng cắt 200 A.
- **Đạt:** gợn áp pack ≤ 0,8 V đỉnh–đỉnh (mục tiêu O-06: ≤ 4 V) và gợn dòng pack ≤ 0,3 A rms (mục tiêu ≤ 1,5 A) với cáp 5 µH / 100 mΩ.
- **Không đạt ở một góc:** bus 840 V với pack 800 V không giữ được dòng (34 A thay vì 62,5 A). Lý do: khi tải 50 kW droop kéo bus xuống khoảng 823 V, cần độ rộng xung 0,97, chạm giới hạn. Pack sát 800 V chỉ đủ công suất khi bus ≥ khoảng 850 V. Cần phiên hệ thống ghi vào yêu cầu (O-03) hoặc nâng điểm đặt bus.
- Dòng gợn tụ vào tới **74 A rms mỗi nửa**: tụ film riêng phải chịu được.

### 1b. Lệch pha giữa hai nửa và điện cảm cáp bus (333 V / 150 A)

| Lệch pha | Cáp bus | Gợn áp pack (V đ–đ) | Gợn dòng pack (A rms) | Dòng gợn chạy trên cáp bus về giàn tụ AC→DC (A rms) |
|---|---|---|---|---|
| 0° | 0,3 µH | 7,1 | 5,0 | 100 |
| 0° | 1 µH | 7,2 | 5,0 | **149** |
| 0° | 2–5 µH | 7,2 | 5,0 | 30–32 |
| 180° | 0,3 µH | 0,5 | 0,19 | 26 |
| 180° | 1 µH | 0,4 | 0,13 | 3,8 |
| 180° | 2 µH | 0,4 | 0,13 | 1,8 |
| 180° | 5 µH | 0,4 | 0,13 | 6,6 |

- **Hai nửa phải chạy lệch pha 180°.** Ở 0° thành phần 16 kHz của hai nửa cộng nhau, cộng hưởng với giàn tụ AC→DC qua cáp bus (13,6 kHz ở 1 µH) và đẩy tới 149 A rms vào tụ hóa của AC→DC, vốn đã sát giới hạn. Ở 0° gợn dòng pack cũng không đạt (5 A rms).
- Ở 180° thành phần còn lại là 32 kHz; cáp quá ngắn (0,3 µH, cộng hưởng 25 kHz) vẫn cho 26 A rms. **Cáp bus nên có điện cảm trong khoảng 1–5 µH**, tức không ghép hai mô-đun sát nhau bằng thanh cái ngắn mà không tính lại.

### 1c. Gợn dòng pack theo cáp

| Pack | Cáp 1 µH / 20 mΩ | 5 µH / 100 mΩ | 50 µH / 500 mΩ |
|---|---|---|---|
| 220 V | **2,05 A rms** | 0,26 | 0,10 |
| 333 V | 1,30 | 0,13 | 0,01 |
| 440 V | 0,21 | 0,17 | 0,05 |
| 660 V | **2,03** | 0,29 | 0,03 |

- **Không đạt** mục tiêu 1,5 A rms khi cáp + pack chỉ có 1 µH. Tăng tụ ra lên 150 µF mỗi nửa: 1,04 A rms; 200 µF: 0,70 A rms. Đề xuất ở tài liệu 02: tụ ra 150 µF mỗi nửa.

## 2. Dốc công suất và tương tác với bus (mô hình trung bình, 500 V / ±100 A = ±50 kW, một mô-đun AC→DC)

Chuỗi: 0 → +50 kW → −50 kW → +50 kW → 0.

| Kịch bản | Bus thấp nhất – cao nhất | Dòng cuộn cảm | Đánh giá |
|---|---|---|---|
| 10 MW/s, có bù tải | 862–897 V | −103…+101 A | Đạt dải 840–920 V |
| 10 MW/s, mất bù tải | 754–1000 V | như trên | **Không đạt** (vượt 950 V và 976 V) — đúng lý do phải hạ dốc khi `FfLost` |
| 2,5 MW/s, mất bù tải | 818–941 V | −101…+99 A | Ngoài dải 840–920 V, chưa tới 950 V |
| 1 MW/s, mất bù tải | 844–915 V | −100…+98 A | Đạt |
| Không giới hạn dốc, có bù tải | 862–898 V | −125…+116 A | Bus đạt; dòng vọt 25 % do vòng dòng của mô hình |

- **Đạt:** tầng DC→DC bám lệnh theo dốc 10 MW/s và 1 MW/s, không vọt dòng đáng kể (≤ 3 A).
- Khóa xung tức thì ở đầy tải (dừng khẩn hoặc bảo vệ cứng): bus 862–897 V khi có bù tải; khi mất bù tải và đang xả, bus tụt tới 820 V. Mô hình AC→DC ở đây quá đơn giản để kết luận; câu hỏi H2 của phiên hệ thống vẫn cần phiên `acdc-firmware` chạy bằng mô hình gốc.
- **Chưa mô phỏng:** 4 kênh + 4 mô-đun AC→DC cùng lúc; trường hợp AC→DC ngừng nhận khi DC→DC đang xả (N1). Tính tay: bus tăng 34 V/ms với một giàn tụ, 9 V/ms với bốn giàn — từ 920 lên 960 V mất 1,2 ms và 4,3 ms.

## 3. Sự cố (mô hình đóng cắt)

| Sự cố | Kết quả | Hệ quả cho thiết kế |
|---|---|---|
| Ngắn mạch tại cọc ra khi đang sạc 150 A | Dòng cuộn cảm đỉnh 168 A; **bảo vệ quá dòng không tác động** vì vòng dòng vẫn giữ được dòng vào điểm ngắn mạch | Phải phát hiện bằng áp ra sụt (firmware) và bằng cầu chì phía pack. Dòng do pack đổ vào điểm ngắn mạch không qua bộ biến đổi: 4–16 kA với pack 800 V có nội trở 200–50 mΩ (giả định), hằng số thời gian < 0,1 ms |
| Van nhánh trên chập, pack 700 V | Nửa kia tự giữ được dòng (88 A), nửa bus lệch 272 / 596 V | Pack trên 440 V: sự cố một van không làm dòng chạy mất kiểm soát, nhưng một nửa bus lên gần 600 V |
| Van nhánh trên chập, pack 333 V | Dòng tới 200 A sau 55 µs, đỉnh 310 A; nửa bus dưới lên **713–848 V** | Dòng chỉ còn bị chặn bởi điện trở mạch. Tụ nửa bus và van phải chịu được gần cả bus trong lúc chờ contactor/cầu chì |
| Van nhánh trên chập, pack 100 V | 200 A sau 35 µs, 400 A sau 215 µs, đỉnh 409 A; nửa bus dưới lên 863–871 V | Như trên, nặng hơn. Contactor phía bus (KB) và phía pack phải cắt được dòng này, hoặc cầu chì phải đứt |
| Khóa xung ở ±150 A | Dòng cuộn cảm về 0 sau 0,08–0,34 ms | **Đạt:** khi contactor nhả (cỡ ms) dòng đã về 0, đúng với cách dừng khẩn "Stop rồi mở rơ-le ngay" |

Điểm đáng chú ý: khi một van chập ở pack áp thấp, một nửa bus bị xả về gần 0 và nửa kia nhận gần hết 880 V. Van 1200 V chịu được mức này; tụ nửa bus phải chọn theo đó (xem tài liệu 02).

## 4. Cân bằng điểm giữa riêng

| Kịch bản | Lệch hai nửa bus sau 50 / 200 / 600 ms |
|---|---|
| Lệch ban đầu 30 V, có vòng cân bằng, sạc 150 A | 0 / 0 / 0 V |
| Như trên, xả 150 A | 0 / 0 / 0 V |
| LB lớn hơn LA 10 %, có vòng cân bằng | 0 / 0 / 0 V |
| Lệch ban đầu 30 V, **không** vòng cân bằng | **701 / 708 / 703 V** — mất cân bằng hoàn toàn |

- **Điểm giữa không tự ổn định.** Hai vòng dòng độc lập làm mỗi nửa hành xử như tải công suất không đổi, nên lệch nhỏ sẽ tự lớn lên. Vòng cân bằng là bắt buộc, và bảo vệ cứng quá áp từng nửa bus (488 V) là lớp chặn cuối.
- Có vòng cân bằng thì hội tụ nhanh trong mô hình lý tưởng. Chưa thử với sai số cảm biến và trễ tính toán.
- Khi dòng pack gần 0 vòng cân bằng không có tác dụng; lúc đó chỉ còn điện trở cân bằng. Chưa mô phỏng trạng thái chờ lâu.

## 5. Kiểm chéo với ngspice

Vòng hở, độ rộng xung 0,45, pack 333 V, điện trở cuộn cảm nâng lên 0,2 Ω để dao động tắt nhanh.

| Đại lượng | ngspice | Python | Lệch |
|---|---|---|---|
| Dòng cuộn cảm trung bình | 125,9 A | 129,7 A | 3 % |
| Gợn đỉnh–đỉnh | 29,5 A | 29,7 A | 1 % |
| Dòng gợn tụ vào | 63,4 A rms | 65,3 A rms | 3 % |
| Gợn áp nửa bus | 6,5 V | 6,7 V | 3 % |
| Gợn áp pack | 0,26 V | 0,22 V | 15 % (số nhỏ) |
| Dòng gợn trên cáp bus | 1,91 A rms | 1,90 A rms | < 1 % |

Trong lúc kiểm chéo thấy thêm: ở vòng hở, **dao động vi sai** giữa hai nửa (LA–Co1 đối với LB–Co2, khoảng 1 kHz) gần như không tắt với điện trở cuộn cảm thật 5 mΩ. Vòng dòng phải dập dao động này; trong mô hình vòng kín nó tắt, nhưng firmware thật cần kiểm.

## 6. Ổn định với cáp bus dài (tải công suất không đổi + L–C đầu vào)

333 V / 150 A, lệch pha 180°. Cột số là dòng gợn trên cáp bus (A rms).

| Cáp bus | Không biện pháp | Lọc áp nửa bus 1 ms trong firmware | Nhánh dập 470 µF + 0,3 Ω | Cả hai |
|---|---|---|---|---|
| 1 µH | 4,0 | 3,9 | 3,8 | 3,8 |
| 3 µH | 2,9 | 1,2 | 1,1 | 1,1 |
| 5 µH | 4,1 | 1,1 | 0,7 | 0,7 |
| 10 µH | **mất ổn định** | 1,0 | 0,3 | 0,4 |
| 20 µH | **mất ổn định** | 1,1 | 0,2 | 0,2 |

- **Không đạt nếu không có biện pháp và cáp bus ≥ 10 µH:** bộ biến đổi hút công suất không đổi nên có trở kháng âm, cộng hưởng với L–C đầu vào và dao động lớn dần.
- Cả hai biện pháp đều chữa được trong mô hình. "Lọc áp nửa bus" nghĩa là firmware dùng áp nửa bus đã lọc chậm (khoảng 1 ms) để đổi điện áp cần ra thành độ rộng xung, thay vì giá trị tức thời — không tốn linh kiện. Nhánh dập là tụ hóa nối tiếp điện trở, song song đầu vào kênh.
- Đề xuất ở tài liệu 02: yêu cầu firmware làm biện pháp thứ nhất và để sẵn chỗ lắp nhánh dập trên bo.

## 7. Tóm tắt đạt / không đạt

| Hạng mục | Kết quả |
|---|---|
| Gợn dòng cuộn cảm, dòng đỉnh | Đạt |
| Gợn áp và gợn dòng pack (cáp ≥ 5 µH) | Đạt |
| Gợn dòng pack với cáp 1 µH | Không đạt với tụ ra 100 µF; đạt với 150 µF |
| Đủ dòng ở pack 800 V khi bus dưới khoảng 850 V | Không đạt |
| Bám dốc 10 MW/s và 1 MW/s | Đạt |
| Bus trong dải khi mất bù tải ở 10 MW/s | Không đạt (đúng như AC→DC đã báo); đạt ở 1 MW/s |
| Dòng về 0 trước khi contactor nhả khi dừng khẩn | Đạt |
| Ngắn mạch cọc ra: bảo vệ quá dòng tự cắt | Không — cần phát hiện bằng áp và cầu chì |
| Van chập ở pack áp thấp | Dòng không tự giới hạn; dựa vào contactor và cầu chì — **chưa kiểm khả năng cắt** |
| Cân bằng điểm giữa | Đạt khi có vòng cân bằng; mất cân bằng hoàn toàn nếu không có |
| Ổn định với cáp bus dài | Chỉ đạt khi có lọc trong firmware hoặc nhánh dập |

## 8. Chưa mô phỏng

Tổn hao và nhiệt bán dẫn; dead-time và trễ điều khiển; 4 kênh chung bus; ghép song song kênh; nhiễu đồng pha ra pack; đóng contactor khi lệch áp; pack ngược cực; chế độ CV và CP; cuộn cảm bão hòa.

## 8. Chạy lại với tụ ra 200 µF mỗi nửa (13/12/2026, sau bước 4)

Các mục 1–6 ở trên chạy với tụ ra 100 µF mỗi nửa; thiết kế chốt 200 µF. Tôi đã chạy lại năm kịch bản (xác lập, dốc, sự cố, cân bằng, ổn định với cáp bus) với 200 µF: `CO_UF=200 python sim_dcdc.py <kịch bản>`, kết quả ở `ket-qua-sim-co200.txt`. Vẫn là van lý tưởng, không trễ điều khiển.

| Hạng mục | 100 µF (mục 1–6) | 200 µF |
|---|---|---|
| Gợn dòng cuộn cảm lớn nhất, đỉnh | 31 A, 163 A | 31,0 A, 164,6 A |
| Gợn áp pack lớn nhất (cáp 5 µH) | 0,8 V | 0,40 V |
| Gợn dòng pack lớn nhất (cáp 5 µH) | 0,3 A rms | 0,21 A rms |
| Gợn dòng pack với cáp 1 µH, pack 220 V | 2,05 A rms (không đạt 1,5 A) | **0,70 A rms (đạt)**; xấu nhất trong các điểm thử: 0,71 A ở 660 V |
| Pack 800 V, bus 840 V | 34 A thay vì 62,5 A | 34,1 A — không đổi, vẫn không đạt |
| Dốc 10 MW/s có bù tải: bus | 862–897 V | 862,4–897,2 V |
| Dốc 10 MW/s mất bù tải | 754–1000 V (không đạt) | 754,1–1000,2 V (không đạt) |
| Dốc 1 MW/s mất bù tải | 844–915 V | 844,2–914,6 V |
| Khoá xung ở ±150 A: dòng về 0 | 0,08–0,34 ms | 0,08–0,34 ms |
| Van trên chập, có cắt quá dòng: đỉnh dòng cuộn cảm ở pack 100 / 333 / 700 V | 409 / 310 / 136 A | **462 / 342 / 150 A** (cao hơn 10–13 %) |
| Van trên chập: nửa bus cao nhất | 863 V | 856 V (871 V nếu không cắt) |
| Cân bằng điểm giữa có vòng | hội tụ | hội tụ (lệch 0,0 V sau 50 ms) |
| Cân bằng điểm giữa không vòng | lệch ~700 V | lệch 701 V |
| Cáp bus 10–20 µH, không biện pháp | mất ổn định | mất ổn định |
| Cáp bus 10–20 µH, có lọc áp nửa bus | ổn định | ổn định (0,8–1,4 A rms về tụ AC→DC) |

Kết luận đạt / không đạt ở mục 7 không đổi, trừ dòng "gợn dòng pack với cáp 1 µH": với 200 µF là đạt.

Ghi chú:

- Tụ ra lớn hơn làm đỉnh dòng khi van chập cao hơn 10–13 %. Mô hình coi điện cảm không đổi, trong khi cuộn cảm chỉ yêu cầu chưa bão hoà tới 220 A: ở 340–460 A cuộn cảm thật sẽ bão hoà và dòng thật **cao hơn số mô phỏng**. Chưa mô phỏng bão hoà.
- `ket-qua-doc-10MWs.json` đã bị ghi đè bằng lần chạy 200 µF.
- Hai chỗ phiên hệ thống thấy lệch giữa `02` và file kết quả: tần số cộng hưởng LA–Co là 742 Hz với 200 µF (1049 Hz là của 100 µF); năng lượng xả 103 J tính cho 200 µF (87 J là của 100 µF). Số trong `02` là số của thiết kế chốt.
- Chưa chạy lại kiểm chéo ngspice với 200 µF.
