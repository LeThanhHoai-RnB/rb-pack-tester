# Bàn giao PM — Trạm A9 (session khảo sát) — 28/11/2026

## 0. Trạng thái an toàn (đã đưa về khi nhận yêu cầu)
- **HSBT_Service: Running** (khôi phục đúng như lúc nhận — mình đã tạm Stop để chạy các bài ĐỌC, nay đã Start lại).
- **Không có Start/bước nào đang chạy.** Kênh: CH1/2/4 = Complete, CH3 = ErrRestart (mặc định, chưa từng chạy). Mọi dc/ac-alarm = 0.
- **Relay / PCI-1734 / 32 DO: KHÔNG tác động** suốt phiên — toàn bộ công cụ ghi (rnbc-hwtest) bị khóa bởi E-STOP guard nên chưa từng chạy; 32 DO giữ nguyên trạng thái do HSBT quản.
- Bus 4 module DC: ~1094 V, status/comm/alarm = 0.
- **Dừng gửi lệnh tới tủ Sinexcel.** Mọi giao tiếp trước đó chỉ là khung ĐỌC (devinfo/gdb-info/lifesync realtime).

## 1. Danh sách bài test được giao + trạng thái
| Mã | Bài | Trạng thái | Ghi chú |
|---|---|---|---|
| (RO) | Nhận dạng thiết bị 0x0801 / discover | **ĐẠT (đọc)** | Unit 20, 4 kênh, MidVersion M2587KDp241Up4.60-C8-S |
| (RO) | gdb-info module DC 0x3011 / AC 0x3013 | **ĐẠT (đọc)** | 4 DC/DC 1000V/150A; 4 AC/DC 在线 |
| (RO) | Cửa sổ áp/dòng/công suất kênh 0x3014 | **ĐẠT (đọc)** | |
| (RO) | Phiên bản 0x3020, lịch sử 0x3101, nhật ký 0x3102 | **ĐẠT (đọc)** | |
| (RO) | Realtime UDP 10000 (lifesync) | **ĐẠT (đọc)** | |
| (RO) | Chu trình E-STOP #2 (owner bấm vật lý) | **ĐẠT (đọc)** | cắt nguồn → dc bit60+63, hồi phục ~2 phút |
| (RO) | Chu trình Stop phần mềm | **ĐẠT (đọc)** | Complete→Disconnect, dc bit60+63, hồi ~18s |
| **A-SIM** | bms-sim (pack giả) | **DỪNG** | guard từ chối: COM5 không có tín hiệu E-STOP |
| **B4 / B4N** | step-check --allow-no-pack | **DỪNG** | như trên (cần E-STOP nối dây thật) |
| **B4S / B4H** | step-check --with-bms-sim | **DỪNG** | như trên |
| **T-CV** | dc-out --cv 30V | **DỪNG** | như trên |
| **H5-DC** | cab-clear (xoá ErrRestart/cảnh báo) | **DỪNG** | như trên |

## 2. Bước đang dở + lý do không test tiếp được
- Đang ở bước chuyển từ khảo sát ĐỌC sang **test TÁC ĐỘNG** (owner đã chọn "chạy các bài test").
- **Chặn cứng:** rnbc-hwtest bắt buộc qua E-STOP guard đọc **COM5**; trên PC này COM5 **không có thiết bị E-STOP nối dây** → guard trả "mất tín hiệu" và từ chối (fail-safe). Mình **không giả/bỏ qua tín hiệu E-STOP**. Thêm khóa "hai master" của SystemPlatform(HSBT).
- Kết luận: **các bài tác động/cấp năng lượng không thể chạy an toàn trên PC A9 này** → đúng khi chuyển sang session "Charger/Discharger testing" trên rig OP1 thật có E-STOP nối dây.

## 3. Đường dẫn bằng chứng
- Khảo sát/tài liệu: `D:\A9 Charger - Khảo Sát\` (các file A9-*.md: feature-map, bo-dieu-khien-hieu-biet, firmware-*).
- Raw capture tủ: `D:\A9 Charger - Khảo Sát\A9-cabinet-probe\` — gồm: `estop2-093551`, `estop2-held-093701`, `recover-094004`, `stopcycle-095442`, `stopcycle2-095639`, `feature-090751`, `T1-bmssim-091252`, `bms-sim-dryrun-185751`, `temp-093029`, v.v.
- Lịch sử HSBT: `D:\A9 Charger - Khảo Sát\OP1-lich-su-HSBT\`.
- Gói công cụ: `C:\RnB\rnbc-r059-hwtest\` (docs/ hwtest/ probe/).
  - SHA256 `probe\rnbc-probe.exe`: `BAF430CF767CAD5C0C58BA1293827134373FDC28E22D6E8AD8799B352DB14035`
  - SHA256 `hwtest\rnbc-hwtest.exe`: `B52E5E5B55006394B5F2AA40D00438E015995710C46F79BA0077D76727D92211`

## 4. Thông tin máy (xác minh clone)
- **hostname: DESKTOP-ODJKQ30**
- **MachineGuid: c58fec6a-138e-478c-9b8b-bf7e07fd483e**
- NIC Ethernet 2 (link tủ riêng): **MAC CC-82-7F-99-2C-A5** — IPv4 192.168.1.50
- NIC Ethernet 3 (LAN): MAC 24-5A-5F-9E-BA-74 — IPv4 10.227.234.2
- NIC Ethernet 4: MAC 00-1E-10-1F-00-00 — IPv4 192.168.9.100
- **XÁC NHẬN nghi vấn của PM: đây KHÔNG phải OP1 thật.** OP1 thật = IP .140, MAC …11:93. PC này là **clone** (hostname DESKTOP-ODJKQ30, MAC …2C-A5). **Không dùng dữ liệu test tác động của máy này thay cho OP1.** Dữ liệu ĐỌC (giao thức, cấu trúc module, hành vi bit51/60/63) vẫn dùng tham chiếu được vì phần cứng tủ giống nhau.

## 5. Duyệt của owner
- **Đang hiệu lực / đã dùng:** khảo sát CHỈ ĐỌC toàn PC + tủ; dịch ngược firmware; owner bấm E-STOP #1/#2 vật lý để mình xác nhận trên phần mềm (đã xong).
- **Chưa dùng (không thực hiện được):** "chạy các bài test tác động" — bị chặn bởi E-STOP guard, đã nêu ở mục 2; không có duyệt nào để bỏ qua E-STOP.
- **Ràng buộc còn hiệu lực:** không đoán/thử mật khẩu; không ghi chuỗi mật khẩu; không đẩy SN/DBC/license/Haosen config ra Git/Drive/email; không nạp firmware; không dùng các lệnh ghi cấm (0x0304/0x0306/0x030D/0x0108/…).
