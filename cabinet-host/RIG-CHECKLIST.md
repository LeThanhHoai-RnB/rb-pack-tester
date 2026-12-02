# RIG bring-up & đối chiếu Haosen — anh cần làm gì (#6 + validate driver)

> **AN TOÀN TỐI CAO:** chỉ chạy trên **RIG TEST có E-STOP nối dây** — **TUYỆT ĐỐI KHÔNG trên tủ VinFast vận hành**.
> Mọi lệnh-ghi qua SafetyGuard; phần mềm chặn khi không có E-STOP. Chi tiết driver: `DRIVERS.md`.

## A. PHẦN CỨNG CẦN CHUẨN BỊ
1. **Advantech PC** (hoặc PC công nghiệp tương đương) có: card **PCI-1734** (32 DO), .NET 8 runtime, **DAQNavi SDK** (`Automation.BDaq.dll`).
2. **Tủ Sinexcel A9** phiên bản RIG (hoặc 1 cụm DC/AC + bo MP157) — **không phải tủ đang chạy sản xuất**.
3. **E-STOP** nối dây vào **COM5** (nút dừng khẩn thật).
4. **ZLG CANET** ×2 (10.227.234.5/.6, cổng 4001–4004) nối bus CAN kênh test (cả **2 bus H+L**).
5. **DWST5** nhiệt-ẩm trên **COM6** (interlock, tuỳ chọn).
6. **Victor** (.3/.4:8010) nếu dùng nguồn/phát xung.
7. **Pack test VF3 CKD** (vỏ + BMS, có/không cell) — hoặc bơm BMS giả qua CANET.
8. Cáp mạng: PC **Ethernet 2 = 192.168.1.50** ↔ tủ **192.168.1.20**.

## B. CÀI & BUILD (trên Advantech PC)
```powershell
$env:BDAQ_NET = "C:\Program Files (x86)\Advantech\DAQNavi\Inf\win32\dotnet"   # đối chiếu máy thật
dotnet build -c Release -p:RbSerial=true -p:RbDaqnavi=true
dotnet run  -c Release --selftest        # phải == PASS ==
```
Copy thư mục hồ sơ pack (`pack-ho-so-LOCAL\`) lên PC; **không commit lên git**.

## C. CHỈNH 5 ĐIỂM ĐỐI CHIẾU (DRIVERS.md) — đo/đọc trên rig rồi sửa
1. **E-STOP COM5**: khung query + byte phản hồi "mạch đóng" (bắt bằng logic analyzer) → sửa `SerialEstop.query`/`IsSafe`.
2. **DWST5 COM6**: địa chỉ thanh ghi nhiệt-ẩm (manual DWST5).
3. **CANET**: xác nhận TCP 14B/model; bơm cả 2 bus H+L.
4. **Victor SCPI**: tập lệnh đặt áp/bật ra (manual).
5. **PCI-1734**: chuỗi device (`PCI-1734,BID#0`) theo Navigator. **`Instructions.ins`** trên tủ → chốt bảng DrycontactID↔C1/R1/BMS+/KL15.

## D. NGHIỆM THU TỪNG BƯỚC (P1 → P2)
1. **E-STOP guard**: nhả E-STOP → `--selftest`/app phải TRIP; đóng lại + Arm → mới cho ghi. (nhả giữa chừng → 32 DO về 0).
2. **Relay/DO**: `WakeBms(ch)` → **đo** BMS+/KL15 lên đúng kênh; `DropChannel` → về 0.
3. **Bơm BMS (vượt E52)**: nạp hồ sơ `vf3-ckd.json`, bơm 15 ID lên bus → **quan sát `--monitor`: `0x1004` thoát −1**, kênh **không** bit 51 (E52).
   - **Nếu BMS không thức**: bắt **1 trace CAN-FD thật** (2–3 frame 0x215) → chốt **checksum** + xác nhận RC = Byte1[3:0] (xem brief DeepSeek R03 §2).
4. **Chuỗi Start** (khi có đuôi 0x0202/0x0105 từ DeepSeek R03): chạy orchestrator → FileStart → kênh **vào bước**, sạc **CC 52A cắt SOC 31%** (hồ sơ VF3 CKD đã xác nhận).

## E. ĐỐI CHIẾU VỚI HAOSEN (#6)
Chạy **song song, cùng điều kiện**, 1 kênh:
| Hạng mục | Cách đo | Tiêu chí ĐẠT (RB ≡ Haosen) |
|---|---|---|
| Đọc realtime (V/I/T/step/SOC) | so màn RB `--dashboard` vs HSBT cùng thời điểm | lệch V ≤0.1V, I ≤0.1A, cùng status/step |
| Giải mã alarm (E52…) | tạo lỗi (rút pack) | cùng mã/bit, cùng thời điểm báo |
| Lịch sử 0x3101/3102 | `--gdbhist` vs His của Haosen | cùng số bản ghi + nội dung |
| Chuỗi Start + vào bước | thời gian tới "vào bước", dòng/áp | cùng kết quả, không E52 |
| Sạc CC 52A cắt SOC 31% | log dòng/SOC/thời gian | cùng điểm dừng (SOC=31% hoặc 3000s) |
> Đã đối chiếu **offline** phần giải mã: `--parse`/`--gdbhist`/`--gdbmod` khớp capture tủ thật. Phần còn lại cần **chạy song song trên rig**.

## F. GHI LẠI & BÁO VỀ
- Log mỗi bước (ảnh màn, CSV realtime, trace CAN).
- Trace CAN-FD (mục D3) → gửi để chốt checksum.
- `Instructions.ins` + bản tin shunt VF3 LC (khi VinFast gửi FW mới) → cập nhật hồ sơ.
