# R13 — Phản hồi R09/R10/R11b + việc mới (BMS im lặng, review UI)

> NỘI BỘ Red-Blue. Lập 03/12/2026. FACT = file:dòng của code ĐƯỢC GỌI. Chưa chắc = INF.
> Ghi chú: §4 (chạy UI) **BỊ CHẶN** trong sandbox — `HttpListener` báo "The handle is invalid" (HTTP.sys/URL ACL bị chặn), nên tôi review từ code + ảnh, không chạy được. Các mục khác đã làm.

## §1. Vì sao BMS không trả lời (ưu tiên 1)

### 1.1 🔴 PHÁT HIỆN CHÍNH — crash-PWM của RB SAI thông số (FACT)
Scheme VF3 bước 3 "Crash signal" (MongoDB `Scheme 69cc8a6e…`, instruction `Set pulse wave parameters`):
| Lệnh SCPI | Giá trị |
|---|---|
| `SOURce1:FUNCtion:SQUare:DCYLe` | **83** (duty %) |
| `SOURce1:VOLTage` | **9.99** (biên độ V) |
| `SOURce1:VOLTage:OFFSet` | **2.5** (offset V) |
| `SOURce1:FREQuency` | **4.17** (Hz) |
| `SOURce1:FUNCtion:ARBitrary` | **CMOS** |
Lặp cho **SOURce1 và SOURce2 của CẢ 2 Victor** (4 ngõ ra), có `DelayTime=200ms` giữa vài lệnh, rồi `Output` (bật).
RB `Program.cs:1278`: `new VictorCrashSignal(vic, 4.17, **12.0**, **0.0**, **87.0**)` ⇒ **biên độ 12V (≠9.99), offset 0 (≠2.5), duty 87% (≠83%)**. Đây là khác biệt lớn nhất RB có thể gây BMS không wake.
→ **Nên sửa**: đặt 9.99V / offset 2.5V / duty 83% / 4.17Hz, và set cả SOURce1+2 (RB chỉ set 1 nguồn?).

### 1.2 Rest-bus 16 ID — KHỚP (FACT)
Scheme bước 6 `AppendCycleMessage_VF3` (Content = DBC `69b3e7ed…` = `01-VF3_Power…`) append đúng 16 khung: **0x199, 0x217, 0x085, 0x112, 0x20C, 0x165, 0x219, 0x220, 0x342, 0x2F5, 0x3E0, 0x10A, 0x2AA, 0x2A1, 0x1A9, 0x43F** — trùng R09. RB phát 16 khung từ profile, khớp.

### 1.3 Kênh test → cổng CANET — KHỚP (FACT, MongoDB `Device`)
`4E_U Chan1_1`=**.5:4001**, `Chan1_2`=.5:4002, `Chan2_1`=.5:4003, `Chan2_2`=.5:4004; `Chan3_1`=**.6:4001**, `Chan3_2`=.6:4002, `Chan4_1`=.6:4003, `Chan4_2`=.6:4004.
RB `Program.cs:1231-1232`: `canIp = ch<=2 ? .5 : .6; p1 = ch%2==1 ? 4001 : 4003; p2=p1+1` ⇒ CH1=.5:4001+4002 ✔ (khớp).
⚠ **INF**: bus `_1` vs `_2` cái nào là BMS, cái nào là VCU — chưa chốt; RB đang coi bus1=điều khiển, bus2=nghe. Nếu BMS nằm bus2 thì RB phát sai cổng.

### 1.4 MountCanDevice — RB THIẾU bước init (INF)
Scheme bước 1 có `MountCanDevice` cho **8 thiết bị** `4E_U`. Đây là bước "mở/khởi tạo CAN device" (VCI_OpenDevice/InitCAN/StartCAN) — tương đương `VCI_OpenDevice/VCI_InitCAN/VCI_StartCAN`. RB chỉ `TCP Connect` (raw 13B), **không gửi lệnh init/mount nào**. Nếu CANET yêu cầu lệnh mount trước khi forward khung → RB phát vào "cổng chưa mở". **Cần capture 13B + xem có byte mount không** (Claude đã thử ctypes thấy không có byte bắt tay — nhưng đó là VCI_Transmit, chưa thử VCI_InitCAN).

### 1.5 Baud CAN — vị trí cấu hình (FACT/INF)
- `D:\HAOSEN\HSBT\HSBT\config\BaudrateConf.ini`: `QuorumBaudRate 500K = BRP 2, SEG1 59, SEG2 20, SJW 2`; `DataBaudRate 2M = BRP 2, SEG1 15, SEG2 4, SJW 2` (dùng cho CANFD).
- **VCI_InitCAN/VCI_SetReference nằm ở `S19BurnService.dll`** (PInvoke, có `VCI_INIT_CONFIG`, `VCI_SetReference`, `VCI_CANETTCP`, `PCAN_BAUD_500K`) — dùng cho burn BMS, không phải test. Decompile thêm `S19BurnService.dll` để lấy Timing0/Timing1.
- MongoDB `Device` `AdBaud`/`DdBaud` = 0, `AdBaudrate` = null ⇒ **CANET tự giữ baud trong thiết bị** (không do PC đặt lúc chạy) — INF cao.

### 1.6 Bằng chứng BMS TỪNG trả lời trên trạm này — CÓ (FACT)
`D:\A9 Charger - Khảo Sát\OP1-lich-su-HSBT\hisdata-tung-lan-chay.txt`:
- `UN20_CN01_20260401004349.data` (2026-04-01 15:43): step1 type17 CC, **V 0.00→401.60**, I 0→52.01 A — **pack VF3 thật (365-401V)**.
- `UN20_CN01_20260401010513.data` (2026-04-01 16:05): 3002 mẫu, 5 phút.
- `UN20_CN01_20260331210313.data`: V 365.39..366.69, 10 A — **VF3 365V**.
⇒ **BMS đã từng trả lời**; kênh "20 - 1" (unit 20 = 192.168.1.20, ch1).
`SysLog-utf8.log`: 2026-04-06 kết nối 192.168.1.20 OK; alarm `DBC离线` (2026-05-11) — **DBC từng offline**.

### 1.7 Log khung NHẬN — KHÔNG có (FACT)
`CanDebug\*.log` chỉ có khung PHÁT (16 ID), **không có khung nhận** (đã search `0x125/0x174/0x176/0x205/0x215/0x245/0x375/0x5E0` = 0 hit). Không thấy log RX riêng trong `D:\SystemPlatform` hay `D:\HAOSEN`. ⇒ **Cần bật log RX hoặc capture TCP 4001-4004** để biết BMS có phát không.

### 1.8 Việc cần làm để chốt §1
1. Sửa crash-PWM 9.99/2.5/83/4.17 (cả 2 nguồn) → thử lại.
2. Capture 4001-4004 (Wireshark) khi BMS thật: xem chiều RX có 0x215 không.
3. Thử đảo bus (phát trên cả 4002/4004, không chỉ 4001/4003).
4. Decompile `S19BurnService.dll` lấy Timing0/Timing1 (VCI_InitCAN).

## §4. Review UI RB — **BỊ CHẶN chạy**, review từ code + ảnh

**Blocker**: `rb-cabinet-host.exe --console <dir> --port 8097` → `HttpListener.Start()` ném **"The handle is invalid"** (HTTP.sys/URL ACL bị sandbox chặn). Không mở được http://localhost:8097. Đã thử `--no-auth`, đổi cổng, redirect stdio — đều lỗi. → **Không thể bấm/thao tác UI như R13 yêu cầu**.

Review từ **code** (`Console.cs` 473 dòng, `Auth.cs` 129 dòng, `ConsoleHtml.cs` 297 dòng) + 9 ảnh `ui-screenshots\`:

| # | Nhóm | Mức | Vấn đề | Bằng chứng / đúng phải là |
|---|---|---|---|---|
| U1 | Bảo mật | ✅ | `esc()` escape `& < > "` cho mọi chuỗi người dùng (user/bước/model/barcode/flow/note) | `ConsoleHtml.cs:112,130,156,168-172` — **không XSS** qua `<script>` |
| U2 | Bảo mật | ✅ | Mật khẩu PBKDF2-SHA256 100k, salt 16B, `FixedTimeEquals`; users.json chỉ salt+hash | `Auth.cs:20-41,110-111` |
| U3 | Bảo mật | ✅ | Token 16B ngẫu nhiên, TTL 8h; logout/xoá user/đổi pass → huỷ session | `Auth.cs:56-100` |
| U4 | Bảo mật | ⚠ Nên sửa | Khoá 5 lần sai dùng khoá `_fails[r.User]` **phân biệt hoa/thường** — "Admin" và "admin" có 2 bộ đếm | `Console.cs:92-102` — nên `ToLowerInvariant()` |
| U5 | Bảo mật | ⚠ Gợi ý | `/api/setup` mở khi `Count==0`; nếu console lộ ra mạng trước khi tạo admin → kẻ lạ chiếm admin | `Console.cs:74-87` — chỉ nghe `localhost` nên rủi ro thấp; nên thêm kiểm tra remote-IP |
| U6 | Bảo mật | ✅ | `NameOk` chặn `<script>`, `../`, dấu nháy (chỉ `[A-Za-z0-9._-]`, 1..32) | `Console.cs:58` |
| U7 | Tính đúng | ⚠ INF | KPI/“Theo từng bước” lấy từ `samples.csv`; công thức SOC `soc += cur*dt/3600/capAh*100` (mô phỏng) | `Console.cs:102-105` — chưa đối chiếu tay (không chạy được) |
| U8 | Tiếng Anh | ⚠ Nên sửa | Note do máy chủ sinh tiếng Việt, có bảng dịch `NT` nhưng **thiếu mẫu**; ghi chú AI/mới sẽ hiện tiếng Việt khi chọn EN | `ConsoleHtml.cs:121-126` |
| U9 | Chức năng | — | Trang Tài khoản, audit, phân quyền 3 vai trò: có trong code (`UserRoutes`) | `Console.cs:126-172` |
| U10 | So Haosen | Gợi ý | Thiếu **màn hình alarm/lịch sử alarm** (Haosen có 65-slot DC/AC) | `CommonLib.cs:19810` |

**Kết luận §4**: code auth **an toàn cơ bản** (hash, token, escape, chống XSS, chống last-admin). Chưa kiểm được **runtime** (bấm nút, 4 kênh cùng lúc, lọc, CSV, in phiếu) vì bị chặn.

## §3. Khoá tín hiệu + 0x0118 — bổ sung (sửa R11b §2)

**R11b §2.1 SAI** — nhận. Công thức đúng (FACT, `WorkBuildEdit.cs:9646-9648`, hàm `SetDbcSeniorParam`):
```
uint num4 = canaddr & 0xF;
int  num5 = (ver != 0) ? 1 : 2;
key = (num4 << 12) + (num5 << 16) + DBCSignals.id
```
⇒ `0x1000 = (canaddr & 0xF) << 12`, `0x2 = (ver==0 ? 2 : 1)`, `5 = id` (không phải sn). **0x1000 KHÔNG phải cờ mux** (cờ mux thuộc `snAndMult` của 0x0118).

- `DBCSignals.ver`/`id` gán ở đâu: `DBCAnalysis.cs:9718-9722` — **cần đọc tiếp** (chưa xong).
- Byte packer của `MapDBCFileStruct` cho 0x0118: **chưa có hàm struct→byte[] rõ ràng** — tôi mới liệt kê field class (`BTS.cs:36385-36467`), chưa tìm được `Marshal`/`BitConverter` serialize. Cần đào tiếp `MapDBCFileStruct` packer.

## §2. R12 — giữ nguyên (FACT)
R12 §1 (StartAction chain 0x0211/0x010A-0x0109/0x0118/0x0203, điều kiện if, return) **chưa làm trong lượt này** — đúng như R13 "giữ nguyên, chặn kế tiếp khi BMS trả lời".

## Tổng kết
- **§1**: nguyên nhân khả dĩ nhất do RB = **crash-PWM sai (12V/0/87% vs 9.99V/2.5V/83%)** + có thể **thiếu MountCanDevice** + bus1/bus2 chưa chắc. BMS **đã từng trả lời** (VF3 365V, 2026-04-01).
- **§4**: chạy UI **bị chặn** trong sandbox; review code cho thấy auth ổn, thiếu alarm UI, vài điểm INF.
- **§3**: công thức khoá đã sửa đúng; còn thiếu `DBCAnalysis.cs` ver/id + packer 0x0118.
- **§2**: R12 giữ nguyên.
