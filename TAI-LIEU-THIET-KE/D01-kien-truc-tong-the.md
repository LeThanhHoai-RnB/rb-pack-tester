# D01 — Kiến trúc tổng thể phần mềm trạm test pack

> NỘI BỘ Red-Blue. Tài liệu tham chiếu thiết kế (R15). Lập 03/12/2026.
> Nhãn: **FACT** = file:dòng code được gọi / file cấu hình + giá trị đọc được / log đo được. **INF** = suy luận (ghi rõ suy từ đâu). **CHƯA BIẾT** = cần đo trên rig.

## 1. Phạm vi
Tài liệu trả lời: trên **PC trạm** có những phần mềm/tiến trình nào, mỗi cái làm gì, ai gọi ai, qua kênh nào (TCP cổng mấy, file, DB, HTTP), và thứ tự khởi động.
Không trả lời: chi tiết khung lệnh (→ D02), trình tự Start/Stop (→ D03), mô hình quy trình (→ D04), firmware trong tủ (→ D10).

## 2. Tóm tắt cho người thiết kế
Trạm dùng **hai thế hệ phần mềm chạy song song**:
1. **Haosen HSBT/BTS** (cũ, .NET Framework WinForms): UI vận hành + soạn quy trình, nói chuyện với **tủ Sinexcel 192.168.1.20:10001** bằng giao thức khung `EF…EE`, và đọc/ghi **MongoDB** (TestDB) + **MySQL** của tủ.
2. **Haosen SystemPlatform** (mới, .NET 6 ASP.NET Core): nền tảng **scheme/step/instruction**, web API `*:10001`, MongoDB, gọi **ChargeService `localhost:20000`**, và điều khiển ngoại vi **CANET / Victor / PCI-1734 / DWST5 / E-STOP** trực tiếp.

Ngoại vi trên PC trạm: **PCI-1734** (DO relay), **CANET-4E-U ×2** (10.227.234.5/.6, TCP 4001–4004), **Victor 2015H-A/B** (10.227.234.3/.4:8010, SCPI), **DWST5** (COM6 hoặc 127.0.0.1:3000), **E-STOP** (COM5). **MongoDB** local 27017; **MySQL** của tủ 192.168.1.20:3306 (schema `bmis`).

## 3. Nội dung

### 3.1 Bảng tiến trình / phần mềm
| # | Phần mềm | Loại | Làm gì | Kênh ra ngoài | Bằng chứng |
|---|---|---|---|---|---|
| P1 | **SystemPlatform.exe** | .NET 6 ASP.NET Core (web API) | Nền tảng test: scheme/step/instruction, WMS/PLC, quản lý thiết bị | `*:10001` (HTTP), MongoDB `localhost:27017/TestDB`, MySQL `192.168.1.20:3306/bmis`, ChargeService `localhost:20000` | FACT `D:\SystemPlatform\appsettings.json` (LocalAddress.Port=10001, Database.EolConnectionString=mongodb://localhost:27017/TestDB, ChargeConnectionString=server=192.168.1.20:3306…, ChargeServiceAddress.Port=20000, SysConfig.ChargeSeries="Sx") |
| P2 | **HSBT.exe / BTS.exe** | .NET Framework WinForms (DevExpress) | UI vận hành + soạn quy trình (BTS = bản đầy đủ, HSBT = bản rút gọn) | TCP tới tủ `192.168.1.20:10001` (giao thức `EF…EE`), file `.flow`/SQLite, MongoDB | FACT `R02`/`R03` (NetConnectHelper), `D:\HAOSEN\HSBT\HSBT\config\BTS.ini` |
| P3 | **HSBT_Service** | Windows Service | Dịch vụ nền của bộ HSBT (trạng thái máy hiện tại: **Stopped**) | (chưa rõ — xem §6) | FACT `Get-Service` → `HSBT_Service Stopped Automatic` |
| P4 | **ChargeService** | Dịch vụ nội bộ của SystemPlatform | Điều khiển sạc/xả (charge series "Sx") | `localhost:20000` (HTTP) | FACT appsettings `ChargeServiceAddress.Port=20000`; INF (chức năng suy từ tên + ChargeSeries="Sx") |
| P5 | **MongoDB** | Database | Lưu scheme/instruction/device/lịch sử/… (`TestDB`, 78 collection) | `localhost:27017` | FACT `Get-Service MongoDB Running`; `_mongoread` đọc được 78 collection |
| P6 | **MySQL (trong tủ)** | Database trên tủ | Schema `bmis` (dữ liệu sạc của tủ) | `192.168.1.20:3306` | FACT appsettings ChargeConnectionString (server=192.168.1.20, database=bmis) |
| P7 | **MES/WMS client** | Thư viện trong HSBT/BTS (`MESManager.cs`) | Gọi MES (HTTP), sao lưu CSV, đồng bộ WMS | HTTP + thư mục backup CSV | FACT `decompiled\haosen\MESManager.cs` (BackupPathUrl, dataShareUrl); INF chi tiết endpoint |
| P8 | **PLC** | (qua SystemPlatform) | Đọc/ghi tín hiệu PLC (DB102) | (chưa rõ giao thức) | INF — `decompiled\haosen\BTS.cs` có 33 chỗ "PLC"; `TestDB.Signal_PLC` hiện **0 bản ghi** |

### 3.2 Sơ đồ khối (ASCII)
```
                    ┌──────────────────────────── PC trạm ────────────────────────────┐
                    │                                                                 │
  Người vận hành ──▶│ HSBT.exe/BTS.exe (WinForms)                                      │
                    │     │  TCP 192.168.1.20:10001 (khung EF…EE)                      │
                    │     ▼                                                           │
                    │  ┌─────────────────────────────────────────────────────────┐    │
                    │  │ SystemPlatform.exe (.NET6)  HTTP *:10001                 │    │
                    │  │  ├─ MongoDB localhost:27017/TestDB                       │    │
                    │  │  ├─ MySQL 192.168.1.20:3306/bmis                         │    │
                    │  │  ├─ ChargeService localhost:20000                         │    │
                    │  │  └─ DeviceManage → PCI-1734 (local)                       │    │
                    │  │                    → CANET 10.227.234.5/.6 (ZCAN)         │    │
                    │  │                    → Victor 10.227.234.3/.4:8010 (SCPI)   │    │
                    │  │                    → DWST5 COM6 / 127.0.0.1:3000          │    │
                    │  │                    → E-STOP COM5                          │    │
                    │  └─────────────────────────────────────────────────────────┘    │
                    └───────────────┬─────────────────────────┬───────────────────────┘
                                    │ TCP 10001               │ CAN (qua CANET)
                                    ▼                         ▼
                          ┌──────────────────┐        ┌──────────────────┐
                          │ TỦ Sinexcel      │        │ BMS pack + VCU   │
                          │ 192.168.1.20     │◀──CAN──▶│ (bus CAN của tủ  │
                          │ (MP157 + G4)     │        │  hoặc CANET)     │
                          │ MySQL :3306      │        └──────────────────┘
                          └──────────────────┘
```

### 3.3 Bảng cổng / kênh
| Kênh | Địa chỉ | Ai dùng | Bằng chứng |
|---|---|---|---|
| HTTP API nền tảng | `*:10001` | SystemPlatform (client: WMS/UI) | FACT appsettings LocalAddress |
| Lệnh tủ (khung EF…EE) | `192.168.1.20:10001` | HSBT/BTS ↔ tủ | FACT R02 (`NetConnectHelper`) + `SysLog` "连接地址:192.168.1.20" |
| ChargeService | `localhost:20000` | SystemPlatform → dịch vụ sạc | FACT appsettings |
| MongoDB | `localhost:27017` | SystemPlatform, HSBT | FACT appsettings + service Running |
| MySQL tủ | `192.168.1.20:3306` | SystemPlatform (schema `bmis`) | FACT appsettings |
| CANET-4E-U A | `10.227.234.5:4001-4004` | SystemPlatform (ZCAN) | FACT `TestDB.Device` `4E_U Chan1_1…Chan2_2` RemoteAddress=.5, RemotePort 4001/4002/4003/4004 |
| CANET-4E-U B | `10.227.234.6:4001-4004` | SystemPlatform (ZCAN) | FACT `Device` `Chan3_1…Chan4_2` RemoteAddress=.6 |
| Victor A / B | `10.227.234.3:8010` / `.4:8010` | SystemPlatform (SCPI) | FACT `Device` `VICTOR 2015H-A/-B` |
| DWST5 | `COM6@9600` (hoặc `127.0.0.1:3000`) | SystemPlatform | FACT `Device` DWST5 |
| E-STOP | `COM5@9600` | SystemPlatform | FACT `Device` ESTOP |
| PCI-1734 | card nội bộ | SystemPlatform | FACT `Device` PCI1734 + `automation.bdaq4.dll` |
| UDP 10000 | (chưa rõ) | ? | CHƯA BIẾT — không thấy trong appsettings/MongoDB |

### 3.4 Trình tự khởi động (INF, suy từ dịch vụ + phụ thuộc)
1. **MongoDB** (Automatic, đang chạy).
2. **MySQL của tủ** (nếu tủ online).
3. **SystemPlatform.exe** (đọc appsettings, mở `*:10001`, nối MongoDB/MySQL, khởi tạo DeviceManage → mở PCI-1734/CANET/Victor).
4. **HSBT_Service** (nếu dùng HSBT cũ).
5. **HSBT.exe / BTS.exe** (UI, đăng nhập, kết nối tủ 10001).
6. **ChargeService :20000** (do SystemPlatform hoặc dịch vụ riêng).

### 3.5 Mô hình dữ liệu (MongoDB TestDB)
| Collection | Vai trò | Số bản ghi | Bằng chứng |
|---|---|---|---|
| `Scheme` | Quy trình test (VF3/VF6/Default) | 3 | FACT `_mongoread` |
| `Instruction` | Định nghĩa instruction (PCI1734/Realy/CAN/Victor/SystemMethod) | 112 | FACT |
| `Device` | Thiết bị (CANET/Victor/DWST5/ESTOP/PCI1734) | 17 | FACT |
| `DBC` | File DBC (VF3/19_BA/Prdv1.0.1) | 3 | FACT |
| `ChargeScheme` | Quy trình sạc (rỗng) | 0 | FACT |
| `AlarmSignal` | Định nghĩa alarm (rỗng) | 0 | FACT |
| `Signal_PLC` | Tín hiệu PLC (rỗng) | 0 | FACT |
| `SystemConfig` | Cấu hình trạm (ChannelCount=4, StartWithPN…) | 14 | FACT |
| `EolDataReport`/`EolTestInfoLog` | Báo cáo/lịch sử chạy | 25/25 | FACT |
| `User`/`Role` | Tài khoản | 2/3 | FACT |

## 4. Khác biệt với RB hiện tại
| # | RB (`cabinet-host`) | Haosen | Bằng chứng RB |
|---|---|---|---|
| 1 | Console web 1 cổng `localhost:8088/8095`, 7-8 trang | HSBT (WinForms) + SystemPlatform (web API 10001) | `Console.cs`, `Program.cs:1893-1904` |
| 2 | Không có quy trình "instruction" — chỉ flow JSON | `Scheme→Step→Instruction→Command` (MongoDB) | `Flow.cs`, `TestFlow`; Haosen `Entity.cs`/`SystemServices` |
| 3 | Kết nối tủ qua `SxWriter` (TCP 10001) — **chưa chạy thật** | HSBT kết nối 10001 | `SxWrite.cs` |
| 4 | CANET raw TCP 13B | SystemPlatform dùng ZCAN (`ZCAN_InitCAN/ZCAN_Receive`) | `HwDrivers.cs`; `Communication.decompiled.cs:10567` |
| 5 | Không có MES/WMS | `MESManager.cs` (HTTP + CSV) | — |
| 6 | Không có MySQL `bmis` | SystemPlatform có | appsettings |

## 5. Gợi ý cho thiết kế R&B
- **Nên giữ**: tách rõ **UI vận hành** / **nền tảng quy trình** / **lớp thiết bị**; dùng 1 cổng HTTP thống nhất (như RB) thay vì 2 app rời như Haosen.
- **Nên giữ**: MongoDB làm kho scheme/instruction (linh hoạt) + lịch sử.
- **Nên tránh** (Haosen làm kém): bật nguồn/crash mà **không đọc lại trạng thái** (R13 §1.1); 2 app (.exe) cùng điều khiển thiết bị → dễ tranh chấp cổng CANET 1-client.
- **Có thể bỏ**: MySQL `bmis` trong tủ (nếu R&B tự lưu lịch sử); HSBT_Service (nếu không dùng HSBT cũ).
- **Cần làm rõ**: cổng UDP 10000 (chưa rõ ai dùng).

## 6. Chưa biết / cần đo trên rig
| # | Câu hỏi | Phép đo/thử |
|---|---|---|
| Q1 | UDP 10000 dùng làm gì, ai phát? | Wireshark trên PC khi SystemPlatform chạy, lọc `udp.port==10000` |
| Q2 | `HSBT_Service` làm gì (đang Stopped)? | Bật service trên bản sao, xem nó mở cổng/file nào (`netstat -ano`) |
| Q3 | ChargeService `:20000` là process nào (SystemPlatform hay riêng)? | `netstat -ano` khi chạy + `Get-Process` theo PID |
| Q4 | PLC (DB102) đi qua kênh nào (S7/Ethernet/IP)? | Đọc `BTS.cs` phần PLC + capture |
| Q5 | MES endpoint thật là gì? | Đọc `MESManager.cs` phần HTTP + config thật |
| Q6 | Ai là "chủ" của CANET: SystemPlatform hay tủ? | Capture 4001-4004 khi tủ online (R14 §2) |
