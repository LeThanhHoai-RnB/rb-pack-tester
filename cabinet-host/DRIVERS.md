# Driver THẬT P1 — bring-up trên RIG (cabinet-host)

> **CLEAN-ROOM Red-Blue.** Dựng lại hành vi `rnbc-hwtest` từ **đặc tả đã khảo sát**, KHÔNG chép source rnbc.
> **AN TOÀN TỐI CAO:** mọi lệnh-ghi đi qua `SafetyGuard` (E-STOP COM5, fail-safe). **CHỈ chạy trên RIG có E-STOP nối dây — TUYỆT ĐỐI KHÔNG trên tủ VinFast vận hành.**

## Lớp driver (hiện thực interface P1)
| Interface | Mock (test offline) | Driver THẬT | Transport | Build |
|---|---|---|---|---|
| `IDigitalOut` | `MockDigitalOut` | `Pci1734Daq` | DAQNavi InstantDo | `-p:RbDaqnavi=true` + `Automation.BDaq.dll` |
| `IEstopSource` | `MockEstop` | `SerialEstop` (COM5) | serial query/response, poll 50 ms | `-p:RbSerial=true` |
| `ICanPort` | `MockCanPort` | `CanetUdp` (:400x) | UDP, bind 192.168.1.50 | mặc định (in-box) |
| — | — | `VictorScpi` (:8010) | TCP SCPI | mặc định (in-box) |
| — | — | `Dwst5Modbus` (COM6) | Modbus RTU | `-p:RbSerial=true` |

Mặc định (clone, không cờ): chỉ mock + UDP/TCP build — `--selftest` PASS, `--p1demo` chạy. Serial/DAQNavi tách sau cờ để clone offline khỏi cần package/SDK.

## Lệnh build trên Advantech PC
```powershell
# đủ cả serial + DAQNavi (cần Automation.BDaq.dll; đặt biến môi trường BDAQ_NET trỏ thư mục chứa dll .NET)
$env:BDAQ_NET = "C:\Program Files (x86)\Advantech\DAQNavi\Inf\win32\dotnet"   # ĐỐI CHIẾU máy thật
dotnet build -c Release -p:RbSerial=true -p:RbDaqnavi=true
```

## ⚠ Điểm **ĐỐI CHIẾU RIG** (đã đánh dấu trong code — PHẢI xác nhận trước khi tin)
1. **SerialEstop COM5** — khung *query* E-STOP và quy ước *byte phản hồi báo "mạch đóng"* là **tạm** (`0x3F`, resp>0). Bắt bằng logic analyzer/đọc tool hãng rồi chỉnh `query`/`IsSafe`. Baud tạm 9600.
2. **Dwst5Modbus COM6** — địa chỉ thanh ghi nhiệt-ẩm + hệ số là **tạm** (0x0000..1, ×0.1, slave=1). Đối chiếu manual DWST5.
3. ~~ZlgCanetCodec~~ **ĐÃ CHỐT (RE DeepSeek)**: `CanetTcp` + `ZlgCanet2EU` — **TCP** server mode, 2× CANET `10.227.234.5/.6` port **4001–4004**, gói **14B** `[info][channel][ID 4B LE][data 8B]`, VF3 = **ID 29-bit**, CAN-FD 500K/2M non-ISO, **tốc độ do CANET tự cấu hình**. Còn kiểm trên rig: bơm cả **2 bus H+L** mỗi kênh.
   - **Checksum/RC khung BMS**: Byte1[7:4]=rolling, Byte0=**CRC8 J1850 (ỨNG VIÊN — CHƯA CHỐT)**. Chốt bằng `gb.bms`/`pt.bms` hoặc trace CAN-FD thật (giao DeepSeek).
4. **VictorScpi** — tập lệnh SCPI cụ thể (đặt áp/bật ra) theo model Victor; hiện mới có `*IDN?` an toàn. Đối chiếu manual.
5. **Pci1734Daq** — chuỗi device `"PCI-1734,BID#0"` theo Navigator trên máy thật.

## Nghiệm thu P1 (theo ARCH)
1. Nối rig, E-STOP đóng → `SafetyGuard.Arm()` thành công (nhả E-STOP phải TRIP ngay).
2. `Pci1734Do.WakeBms(ch)` → đo DO BMS+/KL15 lên đúng kênh; nhả E-STOP → 32 DO về 0.
3. `CanetPump` bơm ID VF3 đúng nhịp (0x215/50ms, 0x176/177/174/305/100ms — **payload từ DBC khách lúc chạy, KHÔNG nhúng**) → **BMS thức, `0x1004` thoát −1** (quan sát bằng `--monitor`).

## CLEAN-ROOM / BẢO MẬT
- KHÔNG nhúng DBC khách (`VF3_Power_CAN_Matrix`) vào sản phẩm — nạp runtime từ file khách.
- KHÔNG chép source `rnbc-hwtest`; chỉ dùng **hành vi quan sát** (offset/thứ tự/nhịp) làm đặc tả liên thông.
- KHÔNG nạp firmware tủ. Lệnh-ghi chỉ trên rig có E-STOP.
