# Phương án test với pack pin thật — tủ A9, kênh A9-1

Soạn 07/12/2026 cho buổi test dự kiến 08/12/2026. Phần mềm: `rb-cabinet-host` nhánh `cabinet-host-p0`, commit a8d7e75, bản build `D:\rb-build-rig`.

Nguyên tắc: đi từng nấc, nấc sau chỉ chạy khi nấc trước đạt và **anh Hoài duyệt nấc đó**. Bất kỳ điều gì khác dự kiến thì dừng, không thử lại ngay.

Giới hạn pack (dòng, áp, SOC đích) không ghi trong tài liệu này; phần mềm đọc từ hồ sơ ở `pack-ho-so-LOCAL` lúc chạy.

## 1. Hiện trạng trước buổi test

| Hạng mục | Tình trạng |
|---|---|
| Selftest bản rig | PASS (chạy lại 07/12/2026) |
| Tủ A9-1 không pack: nạp quy trình, Start, Stop, Xoá lỗi, Tạm dừng, Tiếp tục, Nhảy bước | đã chạy trên tủ thật |
| Rơ-le BMS+ / KL15 (`--rig-wake`) | đã chạy thật |
| E-STOP COM5 | có thật trên máy này, phần mềm đọc được |
| Giải mã tín hiệu BMS VF3 | đúng trên dữ liệu ghi lại của trạm OP1 (10/10 tín hiệu có trong DBC) |
| Nấc `hv`, `charge`, `--flow`, E-STOP khi có dòng | **chưa từng chạy với pack** — chỉ kiểm bằng selftest |
| Đường CAN từ CANET tới BMS trên bộ rig (cổng nào ứng kênh nào) | **chưa xác nhận trên dây thật** |

## 2. Cần biết trước khi cắm pack (hỏi tại chỗ, không đoán)

1. Pack loại gì (VF3 CKD / VF3 LC / khác), có cell hay chỉ BMS. Phương án này viết cho **VF3 CKD**; loại khác phải đổi `--profile`, `--dbc`, `--model` và xem lại hồ sơ.
2. Mã sản xuất trên pack (để nhập `--barcode`, phần mềm khớp model theo tiền tố).
3. Cáp HV và cáp LV của pack nối vào kênh A9-1 đúng cực; ai là người đấu và kiểm.
4. Nút E-STOP của tủ sạc (trên tủ) có tác dụng độc lập với phần mềm hay không — hỏi người lắp tủ.
5. Phương tiện an toàn tại chỗ: găng cách điện, bình chữa cháy phù hợp pin, khoảng trống quanh pack, một người đứng cạnh nút E-STOP suốt buổi.

## 2a. Pack dùng để test: mẫu master VF3 CKD (có cell)

Thông tin nhãn đã đọc và lưu ở `pack-ho-so-LOCAL\master-ckd-thong-tin-nhan.md` (ngoài Git). Ba điểm ảnh hưởng tới phương án:

- Pack là **mẫu chuẩn của nhà máy**, có phiếu quy định khoảng SOC của mẫu. Nấc 1–5 (dòng 5 A, vài phút) gần như không đổi SOC. **Nấc 6 chạy hết quy trình thật sẽ đưa SOC ra ngoài khoảng của phiếu**; anh Hoài quyết 07/12/2026 vẫn chạy nấc 6, sau đó chạy nấc 7 để xả đưa SOC về lại khoảng của phiếu.
- Không mã nào trên nhãn pack khớp mẫu mã của model "VF3 CKD" trong console → luôn ghi rõ `--model "VF3 CKD"`; `--barcode` nhập mã in trên pack.
- Pack có điện áp cao thật (cỡ vài trăm vôn): nấc 2 trở đi là thao tác có HV, người đấu cáp phải đủ điều kiện làm việc với HV.

## 3. Việc làm trước mỗi buổi (không gửi lệnh nào tới pack)

```powershell
tasklist | findstr /i "HSBT SystemPlatform"                 # phải trống: Haosen không chạy
D:\rb-build-rig\rb-cabinet-host.exe --selftest               # phải ra == PASS ==
D:\rb-build-rig\rb-cabinet-host.exe --estop-check            # E-STOP nhả = an toàn; nhấn thử = phần mềm thấy
```

- Mở console (`rb-console-live`) và để mở suốt buổi: khi nấc `hv` / `charge` chạy, console tự nhả kết nối tủ, hiện trực tiếp pha, giá trị BMS, giá trị tủ của lần chạy trên trang Tổng quan, chạy xong tự nối lại tủ.
- In kế hoạch từng nấc (lệnh ở mục 4 nhưng **bỏ `--go`**): phần mềm chỉ in việc sẽ làm, không mở thiết bị. Đọc lại dòng sạc, thời gian, điều kiện dừng trước khi thêm `--go`.

## 4. Các nấc test

Mọi lệnh dưới đây chạy trong `D:\rb-build-rig`. Thêm `--go` mới thực sự chạy.

### Nấc 0 — Nghe CAN thụ động (không gửi gì)

```powershell
.\rb-cabinet-host.exe --canet-listen 10.227.234.5 --port 4001 --secs 10
```

- Gửi đi: không có.
- Đạt: mở được cổng CANET. BMS chưa được cấp nguồn nên không có khung là bình thường.
- Không đạt: không mở được cổng → kiểm dây mạng / địa chỉ CANET trước khi làm tiếp.

### Nấc 1 — Đánh thức BMS và nói chuyện CAN (chưa đóng HV)

```powershell
.\rb-cabinet-host.exe --rig-bms-connect 1 --secs 30
```

- Gửi đi: tín hiệu crash (Victor) → bật rơ-le BMS+ → 1,5 s → KL15 của A9-1; phát khung rest-bus lên CAN tới BMS. **Không** gửi gì tới tủ sạc, **không** đóng rơ-le HV.
- Đạt: BMS phát khung trong vòng dưới 1 s sau khi cấp BMS+ (trạm OP1 đo khoảng 0,2 s); đọc được áp pack, SOC, nhiệt độ cell, trạng thái cách điện, HVIL; giá trị hợp lý so với nhãn pack.
- Không đạt: BMS im lặng → tìm ở dây, cổng CANET, tốc độ baud (BMS không cell vẫn phải trả lời). Thử `--rig-bms-scan 1` để dò cổng. Không sang nấc 2.
- Ghi lại: áp pack và SOC BMS báo — dùng để chọn hướng test ở nấc 3.

### Nấc 2 — Đóng HV, không sạc (`hv`)

```powershell
.\rb-cabinet-host.exe --rig-charge 1 --stage hv --hold 20 --model "VF3 CKD" --barcode <mã quét> --his D:\rb-console-data --go
```

- Gửi đi: tín hiệu crash (Victor) → BMS+ → KL15 → rest-bus → kiểm cách điện → đóng rơ-le → yêu cầu BMS đóng HV → giữ 20 s → hạ theo trình tự. **Không gửi lệnh nào tới tủ sạc.**
- Đạt: BMS báo HV ON; HVIL kín; cách điện đạt; áp tủ đo ở cổng DC khớp áp pack BMS báo (phần mềm tự so, lệch thì tự dừng); hết 20 s hạ sạch, 32 DO về 0, BMS báo HV OFF.
- Tự dừng khi: BMS im quá 2 s, HV mất, HVIL hở, tủ báo lỗi, E-STOP, Ctrl+C.
- Không đạt: không sang nấc 3. Lưu log, xem lại.

### Nấc 3 — Sạc ngắn, dòng nhỏ (`charge`)

```powershell
.\rb-cabinet-host.exe --rig-charge 1 --stage charge --amps 5 --max-secs 60 --model "VF3 CKD" --barcode <mã quét> --his D:\rb-console-data --go
```

- Gửi đi: như nấc 2, rồi nạp quy trình một bước (0x0211, 0x0202) và Start (0x0301) tới tủ; sạc 5 A tối đa 60 s; dừng bằng Stop (0x0302) rồi hạ theo trình tự.
- Điều kiện: SOC ở nấc 1 phải thấp hơn SOC đích trong hồ sơ; nếu pack đã đầy thì không sạc được — báo anh để chọn cách khác (xả ngắn bằng `--flow`).
- Đạt: tủ vào bước, không Protect; dòng tủ ≈ 5 A; BMS báo dòng dương ≈ 5 A; áp pack tăng nhẹ; hết 60 s dừng sạch; lần chạy hiện trong trang Lịch sử.
- **Số đo phải lấy**: dòng in ra `[đo] dòng tủ từ … A về dưới 1 A sau … ms kể từ lúc gửi Stop`. Đưa số này cho anh trước nấc 4.

### Nấc 4 — Nhấn E-STOP thật khi đang sạc 5 A

Lệnh như nấc 3 (`--max-secs 120`); sau khi dòng ổn định khoảng 20 s, người đứng cạnh nhấn E-STOP.

- Phần mềm sẽ làm: gửi Stop (0x0302) tới tủ rồi mở rơ-le **ngay**, không chờ dòng về 0 (anh quyết 07/12/2026).
- Điểm cần anh cân nhắc trước khi duyệt: với trình tự này rơ-le mở khi tủ có thể chưa kịp hạ dòng. Số đo ở nấc 3 cho biết tủ cần bao lâu. Vì vậy chỉ thử ở 5 A, không thử ở dòng lớn hơn khi chưa xem số đo.
- Đạt: tủ nhận Stop và ngừng xuất dòng; 32 DO về 0; BMS báo HV OFF; phần mềm ghi lý do "E-STOP"; nhả E-STOP xong không tự chạy lại.
- Sau nấc này kiểm bằng mắt rơ-le / tiếp điểm nếu có tiếng hoặc dấu hiệu hồ quang.

### Nấc 5 — Quy trình nhiều bước, dòng nhỏ (`--flow`)

```powershell
.\rb-cabinet-host.exe --rig-charge 1 --stage charge --flow D:b-console-datalows	hu-nhieu-buoc-5a.json --max-secs 600 --model "VF3 CKD" --barcode <mã quét> --his D:\rb-console-data --go
```

- Quy trình thử đã soạn: sạc 5 A 60 s → xả 5 A 60 s → nghỉ 30 s (lượng sạc và xả bằng nhau, SOC mẫu không đổi).
- Đạt: tủ tự đếm thời gian từng bước; PC gửi Nhảy bước (0x0305) đúng lúc; chiều dòng đổi đúng (xả âm, sạc dương theo BMS); hết bước cuối dừng sạch.

### Nấc 6 — Quy trình thật của model, có chấm Đạt / Không đạt

```powershell
.b-cabinet-host.exe --rig-charge 1 --stage charge --flow D:b-console-datalowsf3-ckd.json --max-secs 3600 --model "VF3 CKD" --barcode <mã quét> --his D:b-console-data --go
```

- Chỉ làm khi nấc 1–5 đạt. Quy trình đã duyệt của VF3 CKD (xả → sạc → nghỉ), dòng theo hồ sơ — đây là lần đầu chạy dòng lớn; một người trực cạnh E-STOP suốt thời gian chạy.
- Pack master vào ở SOC thấp hơn ngưỡng kết thúc của bước xả, nên phần mềm **bỏ bước xả, chỉ nạp cho tủ bước sạc và bước nghỉ** (in ra dòng `[quy trình] SOC ban đầu … -> bỏ qua`). Phần này mới thêm 07/12/2026, đã kiểm bằng selftest, chưa chạy với pack.
- Đạt: tủ sạc tới SOC đích thì PC gửi Nhảy bước sang nghỉ; hết nghỉ dừng sạch; kết quả so với tiêu chí của model (SOC cuối, nhiệt độ) ra Đạt; báo cáo theo mã sản xuất in được.
- Theo dõi thêm: nhiệt độ cell, dòng tủ so với dòng BMS, mức dòng BMS cho phép sạc.

### Nấc 7 — Xả đưa SOC của mẫu về lại khoảng của phiếu

```powershell
.b-cabinet-host.exe --rig-charge 1 --stage charge --flow D:b-console-datalows	ra-soc-master.json --max-secs 3000 --model "VF3 CKD" --barcode <mã quét> --go
```

- Quy trình: xả 20 A tới khi SOC BMS báo về trong khoảng của phiếu (file đặt ngưỡng ở phía trên giữa khoảng) → nghỉ 60 s. Ước khoảng 15–20 phút.
- Không ghi vào Lịch sử console (không có `--his`) vì đây không phải lần test sản phẩm.
- Đạt: SOC BMS báo sau khi nghỉ nằm trong khoảng của phiếu; ghi lại SOC cuối và báo người quản lý mẫu.
- Nếu nấc 6 dừng giữa chừng thì vẫn phải chạy nấc 7 khi SOC đã vượt khoảng của phiếu.

## 5. Dừng buổi test ngay khi

- Nhiệt độ cell tăng bất thường, có mùi, khói, tiếng lạ → nhấn E-STOP, rời xa pack.
- Áp tủ và áp BMS lệch nhau; dòng tủ và dòng BMS lệch nhau hoặc ngược dấu.
- Tủ vào Protect mà không rõ lý do; phần mềm mất kết nối tủ hoặc CANET giữa chừng.
- Một nấc không đạt hai lần liên tiếp.

Lệnh Reset (0x0306) và gán CAN/DBC (0x0106) bị cấm gửi; không dùng để "gỡ" tủ.

## 6. Ghi lại sau mỗi nấc

- Toàn bộ chữ in ra màn hình của lệnh (chép vào file theo nấc).
- Lần chạy trong `D:\rb-console-data\his\` (tự ghi khi có `--his`).
- Ảnh trang Kênh của console trước và sau buổi.
- Số đo thời gian hạ dòng (nấc 3) và hiện tượng lúc E-STOP (nấc 4).

## 7. Chưa nằm trong phương án này

- Sạc / xả theo job của RB-WMS (hiện WMS chỉ chạy được quy trình bước nghỉ).
- Chạy có pack từ nút bấm trên console (hiện chuỗi có pack chỉ chạy bằng dòng lệnh).
- Kênh A9-2, A9-3, A9-4 và các model VF3 LC, VF6, M-Green.
