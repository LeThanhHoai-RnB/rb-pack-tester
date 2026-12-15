# 01 — Giao diện của tầng DC→DC

Bản 13/12/2026, phiên `dcdc-he-thong`. Mọi thứ ở đây là **đề xuất**, trừ những dòng ghi mã C-xx (đã chốt, xem `00-yeu-cau-dcdc.md`). Chưa có gì được mô phỏng hay chạy thử. Bảng bản tin CAN ở mục 2 là khung để phiên firmware chốt từng bit; tôi không tạo file DBC.

Tên contactor dùng trong tài liệu này (mỗi kênh, theo O-09, O-11 đã chốt 13/12/2026):

| Tên | Vị trí | Ai điều khiển |
|---|---|---|
| KB | Cực + giữa bus chung và mô-đun DC→DC | Firmware DC→DC |
| KBP | Nhánh nạp mềm (điện trở) song song KB | Firmware DC→DC |
| KP+ / KP− | Hai cực giữa mô-đun và cọc pack | Firmware DC→DC |
| K3 / K4 / K5 / K6 | Trong mô-đun AC→DC (cổng DC, nạp DC, xả) | Firmware AC→DC — DC→DC không đụng |
| Rơ-le nguồn BMS, đánh thức pack | Trong trạm | Bộ điều khiển trạm — ngoài DC→DC |

Nguyên tắc: **mỗi mô-đun tự đóng cắt contactor của mình**; trạm chỉ gửi lệnh mức cao (chạy, nối pack, điểm đặt). Vòng dừng khẩn bằng dây cắt nguồn cuộn hút của tất cả, không qua firmware nào (D-15).

## 1. Giao diện với bus DC và AC→DC

### 1.1 Điện

| Hạng mục | Giá trị | Nguồn |
|---|---|---|
| Cực nối | DC+ và DC− của bus chung; không dùng điểm giữa | C-01 |
| Áp danh định / dải chạy | 880 V / 840–920 V | C-02 |
| Dải không được cắt | 790–950 V | D-01 |
| Khoá xung bằng mạch cứng | > 960 V (đề xuất), ≤ 100 µs | D-02 |
| Áp chịu đựng linh kiện phía bus | ≥ 1000 V DC | D-01 |
| Dòng phía bus mỗi kênh ở 50 kW | khoảng 60 A (50 kW / 840 V, tính tay) | — |
| Áp bus do AC→DC giữ có droop | 17,6 V ở 50 kW mỗi mô-đun | `TOM-TAT.md` AC→DC, 5v |
| Điện dung DC→DC đặt lên bus | **Chưa có số.** Nếu nối cứng (O-11 phương án A) thì mạch nạp DC 220 Ω của AC→DC phải nạp cả phần này → cần phiên AC→DC cho giới hạn. Với O-11 phương án B thì không phụ thuộc | Điểm hở H1 |

### 1.2 Dốc công suất

- Bình thường: lệnh công suất mỗi kênh đổi ≤ 10 MW/s (C-07; tính cho mỗi kênh, anh Hoài chốt 13/12/2026 — xem D-07).
- DC→DC đọc `RB_ACDC_Diag` (0x700 + n) của **mọi** mô-đun AC→DC đang `Ready`, lấy `SlewLimit` nhỏ nhất, áp dụng trong ≤ 20 ms kể từ khi nhận bản tin (C-08).
- Mất Diag của một mô-đun đang Ready > 300 ms → dùng 1 MW/s (D-08).
- Giới hạn dốc áp vào **công suất phía bus** (áp pack × dòng pack, cộng tổn hao coi như không đổi), ở mọi chế độ CC / CV / CP và cả khi dừng thường. Riêng dừng khẩn và bảo vệ cứng thì khoá xung ngay, không theo dốc — **đây là trường hợp tải nhảy tức thì mà AC→DC phải chịu**; mô phỏng AC→DC cho thấy nhảy tức thì 400 kW có thể làm cả 4 mô-đun cắt quá áp (AC-FW:713, 749). Điểm hở H2.
- DC→DC phát công suất phía bus của mình mỗi 20 ms (D-10) để trạm hoặc AC→DC đối chiếu.

### 1.3 Thứ tự khởi động

| Bước | Ai làm | Việc | Điều kiện sang bước sau |
|---|---|---|---|
| 1 | Trạm | Vòng dừng khẩn kín, giám sát cách điện không báo lỗi, các mô-đun có mặt trên CAN | — |
| 2 | Trạm → AC→DC | `Run` = 1 cho các mô-đun AC→DC | Ít nhất một mô-đun `Ready` = 1, bus 840–920 V |
| 3 | Trạm → DC→DC | `Run` = 1 cho kênh cần dùng | — |
| 4 | DC→DC | Đo áp bus qua điểm đo trước KB; đóng KBP nạp tụ vào; khi chênh ≤ 20 V thì đóng KB, mở KBP | Tiếp điểm phụ KB đúng; trạng thái `STANDBY_BUS` |
| 5 | Trạm → DC→DC | `Connect` = 1 kèm kiểu tiền nạp (mục 3.2) | Trạng thái `CONNECTED` |
| 6 | Trạm → DC→DC | Chế độ và điểm đặt | Trạng thái `RUN` |

DC→DC không tự chạy nếu không còn mô-đun AC→DC nào `Ready`. Nếu số mô-đun Ready giảm khi đang chạy: trạm hạ giới hạn công suất theo tổng `PAvail`; DC→DC tự hạ dốc theo D-07.

### 1.4 Thứ tự dừng thường

1. Trạm đặt `Run` = 0 (hoặc `Connect` = 0) cho kênh.
2. DC→DC hạ dòng về 0 theo dốc cho phép, khoá xung.
3. Mở KP+ và KP−, kiểm tiếp điểm phụ.
4. Xả tụ ra xuống < 60 V (đẩy ngược về bus nếu bus còn, không thì qua điện trở xả).
5. Nếu `Run` = 0: mở KB, xả tụ vào. Kênh về `STANDBY`.
6. Chỉ khi mọi kênh DC→DC đã mở KB (hoặc đã dừng hẳn) trạm mới cho AC→DC dừng và xả bus. Lý do: AC→DC chỉ được xả khi K3/K4 đã mở (AC-02:117); nếu còn pack nối vào bus thì điện trở xả sẽ gánh cả pack.

### 1.5 Dừng khẩn (C-10)

1. Vòng dừng khẩn hở → mạch cứng khoá xung của mọi mô-đun và cắt nguồn cuộn hút mọi contactor, cùng lúc.
2. Song song, trạm gửi `Run` = 0 tới tất cả (lớp phần mềm, không chờ).
3. Không chờ dòng về 0. Ghi chú kỹ thuật: sau khi khoá xung, dòng cuộn cảm tự tắt qua diode trong vài ms (ước lượng, phụ thuộc cuộn cảm — phiên phần cứng tính), còn tiếp điểm contactor cần thời gian nhả. Vậy bình thường contactor mở ở dòng gần 0. Trường hợp xấu là van chập: contactor và cầu chì phải cắt được dòng sự cố (xem `02-fmea-va-an-toan.md`, F-03).

## 2. Giao diện với bộ điều khiển trạm RB Pack Tester (đề xuất)

### 2.1 Lớp vật lý

- CAN chuẩn 11 bit, 8 byte, Intel, **500 kbit/s, chung đường với AC→DC** (O-16, D-09). Hồ sơ AC→DC ghi phần cứng là CAN-FD cách ly (AC-00:29) nhưng firmware đang chạy CAN thường; DC→DC theo CAN thường để chung đường.
- Địa chỉ kênh `m` = 1…15 đặt bằng công tắc DIP; `m` = 0 không hợp lệ (báo lỗi, không phát) — giống AC→DC.
- ID = **gốc của AC→DC + 0x10 + m**. AC→DC dùng gốc + n với n = 1…15 (0x101…0x10F), DC→DC dùng 0x111…0x11F nên không trùng.
- Tải đường truyền (tính tay, khung 8 byte ≈ 130 bit): 4 mô-đun AC→DC ≈ 390 khung/s ≈ 10 %; 4 kênh DC→DC theo bảng dưới ≈ 600 khung/s ≈ 16 %; tổng ≈ 26 % ở 500 kbit/s.
- Bộ điều khiển trạm là thiết bị nào (máy tính qua bộ chuyển CAN, hay bo điều khiển trong tủ) nằm ngoài tài liệu này.

### 2.2 Bản tin

| Bản tin | ID | Chiều | Chu kỳ | Nội dung |
|---|---|---|---|---|
| `RB_DCDC_Cmd` | 0x110 + m | trạm → kênh | 20 ms | `Run`, `FaultReset` (sườn lên, chỉ khi `Run` = 0), `Connect`, `PrechgMode` (0 = trạm khớp áp, 1 = pack tự tiền nạp), `Mode` (0 = nghỉ, 1 = CC, 2 = CV, 3 = CP), `AliveCounter` 4 bit, `ISet` (có dấu, 0,01 A), `VSet` (0,1 V), `PSet` (có dấu, 0,01 kW) |
| `RB_DCDC_Status` | 0x190 + m | kênh → trạm | 50 ms | `State`, `Ready`, `PwmOn`, chế độ đang chạy, vòng đang giới hạn (I / V / P / dốc / nhiệt), trạng thái lệnh và tiếp điểm phụ KB, KBP, KP+, KP−, `EpoOk`, `HwTrip`, `Derating`, `SlewAct` (10 hay 1 MW/s), `FirstFault`, `AliveCounter`, `Addr`, `PAvail` |
| `RB_DCDC_Meas` | 0x210 + m | kênh → trạm | 20 ms | `VPack` (áp tại cọc pack, có dấu, 0,1 V), `IPack` (có dấu, 0,01 A), `VBus` (0,1 V), `PBus` (có dấu, 0,01 kW) — `PBus` là số đối chiếu của D-10 |
| `RB_DCDC_Meas2` | 0x290 + m | kênh → trạm | 100 ms | `VOut` (áp tụ ra, trước KP), `VBusIn` (trước KB), dòng từng pha cuộn cảm nếu xen kẽ |
| `RB_DCDC_MeasAux` | 0x310 + m | kênh → trạm | 500 ms | Nhiệt độ, quạt, nguồn phụ |
| `RB_DCDC_Fault` | 0x390 + m | kênh → trạm | 200 ms + khi đổi | `FaultBits` 32 bit, `WarnBits` 16 bit, `FaultCount`, `StateAtFault` |
| `RB_DCDC_Lim` | 0x410 + m | trạm → kênh | 100 ms | `VMax`, `VMin` (0,1 V), `IChgMax`, `IDisMax` (0,1 A) — ngưỡng bảo vệ phần mềm theo pack đang test. Chỉ nhận khi kênh chưa `CONNECTED`, hoặc khi giá trị mới chặt hơn |
| `RB_DCDC_Energy` | 0x490 + m | kênh → trạm | 100 ms | Ah và kWh tích luỹ sạc / xả từ lần xoá gần nhất |
| `RB_DCDC_Info` | 0x510 + m | kênh → trạm | 1 s | Phiên bản firmware, `ProtoVer`, định mức áp / dòng / công suất |
| `RB_DCDC_ParReq` / `ParRsp` | 0x590 + m / 0x610 + m | hai chiều | theo sự kiện | Đọc / ghi / lưu tham số và hiệu chuẩn, cùng cách với AC→DC (mở khoá 60 s, chỉ khi đứng yên) |
| `RB_DCDC_Diag` | 0x710 + m | kênh → trạm | 100 ms + khi đổi | Cảnh báo 32 bit, `SlewLimit` đang áp dụng, số mô-đun AC→DC kênh này đang thấy Ready |

DC→DC **nghe** thêm (không phát): `RB_ACDC_Status` (0x180 + n: `Ready`, `PAvail`) và `RB_ACDC_Diag` (0x700 + n: `SlewLimit`, `FfLost`).

### 2.3 Trạng thái kênh (đề xuất)

`INIT` → `STANDBY` → `PRECHG_BUS` → `STANDBY_BUS` → `PRECHG_PACK` → `CONNECTED` → `RUN` → `STOPPING` → `DISCONNECT` → `DISCHARGE` → `STANDBY`; `FAULT` từ bất kỳ đâu.

### 2.4 Giám sát liên lạc

| Sự kiện | Phản ứng của kênh |
|---|---|
| Mất `Cmd` hoặc `AliveCounter` đứng yên > 200 ms khi đang `CONNECTED` / `RUN` | Hạ dòng về 0 theo dốc, khoá xung, mở KP, lỗi `CAN_TIMEOUT` |
| Không còn mô-đun AC→DC nào `Ready` (hoặc mất Status của tất cả > 200 ms) | Khoá xung ngay, mở KP, lỗi `BUS_NOT_READY` |
| Mất `Lim` > 1 s khi đang chạy | Giữ ngưỡng cuối, bật cảnh báo |
| Điểm đặt ngoài `Lim` hoặc ngoài định mức | Kẹp về giới hạn, cảnh báo `CMD_RANGE` |

Các ngưỡng thời gian trên là đề xuất (AC→DC dùng 500 ms cho lệnh 100 ms; ở đây 200 ms cho lệnh 20 ms).

### 2.5 Việc trạm phải làm (không nằm trong mô-đun)

- Chia ngân sách công suất: tổng điểm đặt của các kênh ≤ tổng `PAvail` của các mô-đun AC→DC đang Ready, theo từng chiều.
- Đặt `Lim` theo hồ sơ pack (hồ sơ pack là dữ liệu bảo mật, không nằm trong repo).
- Chia điểm đặt khi ghép song song kênh (O-07).
- Thứ tự dừng ở mục 1.4 bước 6.
- Giám sát cách điện và phối hợp với BMS (O-14).

## 3. Giao diện với pack và BMS

### 3.1 Điện tại cọc pack

| Hạng mục | Giá trị (O-xx đã chốt 13/12/2026) | Nguồn |
|---|---|---|
| Dải áp | 50–800 V | O-03 |
| Dòng | ±150 A liên tục (anh Hoài đổi 13/12/2026) | O-02 |
| Đóng cắt | Contactor hai cực KP+, KP−, có tiếp điểm phụ | O-09 |
| Cầu chì | Hai cực, 1000 V DC, cỡ theo dòng ngắn mạch cả cụm (chưa tính) | O-09, D-11 |
| Đo áp | Có dấu, cả phía mô-đun (`VOut`) và phía pack (`VPack`), đo được khi KP mở | D-05 |
| Điện dung nhìn từ cọc pack khi KP đóng | ≤ 1000 µF (số kinh nghiệm, chờ xác nhận) | O-10 |
| Xả | < 60 V trong ≤ 5 s sau khi mở KP | D-13 |
| Thế của hai cực pack so với bus | Tuỳ cấu hình mạch (chưa chốt): mạch 2 mức hoặc tụ bay thì cực âm pack = DC−, 4 pack chung cực âm; mạch hai bộ hạ áp xếp chồng thì pack đối xứng quanh điểm giữa riêng của kênh, không cực nào chung. Cả hai trường hợp 4 pack vẫn nối điện với nhau qua bus | C-05; `1-phan-cung/01` |

### 3.2 Hai kiểu tiền nạp (O-10)

**Kiểu 0 — trạm khớp áp** (cọc pack đã có áp, ví dụ BMS đã đóng contactor trong):

1. Đo `VPack`: phải dương, trong `VMin`…`VMax`, ổn định 200 ms. Âm → lỗi `REVERSE`, cấm đóng (cả mạch cứng).
2. Kiểm áp bus > `VPack` + 20 V (D-03).
3. Mô-đun nâng `VOut` tới `VPack`, chênh ≤ 5 V (D-06).
4. Đóng KP−, rồi KP+; kiểm tiếp điểm phụ và chênh áp ≈ 0.
5. `CONNECTED`, dòng đặt 0.

**Kiểu 1 — pack tự tiền nạp** (cọc pack chưa có áp; BMS sẽ đóng rơ-le tiền nạp của nó):

1. Kiểm `VPack` ≈ 0 và `VOut` < 5 V (tụ ra đã xả).
2. Đóng KP−, KP+; mô-đun khoá xung.
3. Trạm yêu cầu BMS đóng contactor (qua CAN của pack — việc của trạm).
4. Mô-đun thấy `VPack` tăng, dương, ổn định trong `VMin`…`VMax` → `CONNECTED`. Quá thời gian (đề xuất 5 s, tham số) hoặc áp âm → mở KP, lỗi.

Cả hai kiểu đều đòi bus đã có điện trước (D-04).

### 3.3 BMS

- Mô-đun DC→DC **không** nói chuyện với BMS. Trạm đọc BMS, đổi thành `Lim` và điểm đặt.
- Giới hạn do BMS đổi trong lúc chạy (ví dụ dòng cho phép giảm) đi qua trạm; độ trễ là của trạm. Bảo vệ không phụ thuộc trạm là hai lớp ở D-14.
- Phép đo cách điện của BMS và của trạm trên cùng một mạng nổi: chưa có quy định (O-14).

### 3.4 Dừng khẩn nhìn từ phía pack

Như mục 1.5: khoá xung và nhả KP cùng lúc; trạm đồng thời xử lý phía BMS theo quy trình hiện có của trạm (ngoài tài liệu này).

## 4. Điểm hở của tài liệu giao diện

| # | Điểm hở | Ai trả lời |
|---|---|---|
| H1 | Điện dung phía bus của một kênh DC→DC, và mạch nạp DC của AC→DC nạp được bao nhiêu nếu nối cứng | `dcdc-phan-cung`, phiên AC→DC |
| H2 | DC→DC khoá xung tức thì ở tải lớn (dừng khẩn, bảo vệ cứng) là bước tải tức thì với AC→DC. AC→DC có chịu được 1 kênh (50 kW) và 4 kênh (200 kW) mất cùng lúc không? Mô phỏng hiện có chỉ cho biết 400 kW tức thì là cắt | Phiên `acdc-firmware` |
| H3 | ~~Q1~~ Đã trả lời 13/12/2026: mỗi kênh. Còn lại: quy tắc giảm dốc khi ít hơn 4 mô-đun AC→DC Ready (D-07) cần phiên `acdc-firmware` xác nhận | `acdc-firmware` |
| H4 | ~~Dòng cắt và thời gian nhả của ECK100B~~ Đã có: `05-contactor-eck100b.md` (nhả ≤ 10 ms; 100 A / 1000 V 1.000 lần, tải thuần trở) | — |
| H5 | Ghép song song ở chế độ CV: kênh nào làm chủ | `dcdc-firmware` |
