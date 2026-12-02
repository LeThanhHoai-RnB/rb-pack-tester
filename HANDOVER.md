# rb-pack-tester — TÀI LIỆU BÀN GIAO (cabinet-host)

> Phần mềm PC **thay HSBT/BTS (Haosen)** điều khiển tủ sạc/xả pin **Sinexcel** (bo MP157) trên PC Advantech hiện có.
> **CLEAN-ROOM Red-Blue:** tái hiện giao thức từ đặc tả đã khảo sát (liên thông), KHÔNG chép code Sinexcel/Haosen, KHÔNG nhúng DBC khách.
> Cập nhật 2026-12-02. Nhánh `cabinet-host-p0` (PR #2). Chi tiết kỹ thuật: `cabinet-host/README.md`.

## 1. TRẠNG THÁI — RB đã phủ toàn bộ mảng chức năng Haosen (offline/mock)
| Mảng Haosen | Red-Blue | File | Verify |
|---|---|---|---|
| Giám sát realtime (BTS/HSBT) | Dashboard web song ngữ EN/VI | `Dashboard.cs` | `--dashboard --demo` |
| Soạn quy trình (WorkBuildEdit) | Flow editor UI | `FlowEditor*.cs` | `--flow-editor` |
| Test executive / chạy bước | Flow engine + orchestrator Start | `Flow.cs` `StartOrchestrator.cs` | `--flow` `--run-demo` |
| Lịch sử/báo cáo (HisData) | Lưu run/sample/alarm + export CSV | `HisData.cs` | `--his-demo` `--his` |
| Tích hợp ngoài (NATS/MES) | REST API cho WMS | `WmsApi.cs` | `--wms` |
| Phân quyền/đăng nhập | Auth PBKDF2 + vai trò | `Auth.cs` | selftest #27 |
| DBC/cấu hình pack | Hồ sơ pack đa-model (runtime) | `PackProfile.cs` `Dbc.cs` | `--bms-profile` |
| Giả pack BMS (vượt E52) | BMS-sim + CANET | `BmsSim.cs` `CanetPump.cs` `HwDrivers.cs` | `--p2demo` |
| DevGdb đọc (module/lịch sử) | 0x3011/3013/3014/3020/3101/3102 (+LIVE) | `SxGdb.cs` `SxClient.cs` | `--gdbmod` `--gdbhist` |
| Lệnh GHI (Start/relay/DBC) | 0x0301/0401/0106/0201/0211 byte-exact; 0x0202/0105 cấu trúc | `SxWrite.cs` | selftest #19/#22 |
| An toàn | **SafetyGuard fail-safe** (tường minh hơn Haosen) | `SafetyGuard.cs` | `--p1demo` |
| Driver thiết bị | PCI-1734/CANET/Victor/E-STOP/DWST5 | `Pci1734Daq.cs` `HwDrivers.cs` `SerialDrivers.cs` | khung (chờ rig) |

**27 nhóm selftest PASS** (`--selftest`), build **0 warning/error**. Giải mã đã verify khớp capture tủ thật (`--gdbhist`/`--gdbmod`/`--parse`).

## 2. CHẠY NHANH
```powershell
cd cabinet-host
dotnet run -c Release --selftest        # kiểm toàn bộ (không cần tủ) -> == PASS ==
dotnet run -c Release --run-demo --dashboard   # demo chạy test ĐẦY ĐỦ + xem web (mock)
dotnet run -c Release --flow-editor     # soạn quy trình (web)
dotnet run -c Release --wms --users users.json # REST API cho WMS (có auth)
```
Trên Advantech PC (driver thật): `dotnet build -c Release -p:RbSerial=true -p:RbDaqnavi=true` (xem `DRIVERS.md`).

## 3. AN TOÀN & CLEAN-ROOM (bắt buộc)
- Mọi **lệnh-ghi** qua `SafetyGuard` (E-STOP COM5, fail-safe). **Chỉ chạy trên RIG có E-STOP** — KHÔNG tủ vận hành.
- KHÔNG nhúng DBC khách / giá trị pack VinFast vào source. Hồ sơ model thật ở **`pack-ho-so-LOCAL\` NGOÀI repo** (bảo mật, không commit).
- KHÔNG chép source rnbc/Haosen/Sinexcel; chỉ dùng đặc tả quan sát. Không nạp firmware tủ.

## 4. VIỆC CÒN LẠI (theo người phụ trách)
**A. Trên RIG có E-STOP** (xem `cabinet-host/RIG-CHECKLIST.md`):
- Chỉnh 5 điểm ĐỐI CHIẾU driver (`DRIVERS.md`); nghiệm thu đánh thức BMS (`0x1004` thoát −1, không E52).
- Chạy chuỗi Start thật + so sánh song song với Haosen (#6).
- Bắt 1 trace CAN-FD → chốt checksum BMS.

**B. DeepSeek** (`TASK-deepseek-R04.md`): bảng MÃ ngữ nghĩa 0x0202 (stepname/StepParam slot/cutoff type) từ bộ parse phía nhận → encode 0x0202 hoàn chỉnh. (R02/R03 đã xong cấu trúc + 0x3011 + RC fix.)

**C. VinFast**: chốt nốt giới hạn VF3 LC/M-Green, cung cấp spec VF6 đầy đủ, bản tin shunt VF3 LC (FW mới), DBC VCU (HvReq/cách điện). *(Đã xác nhận: sạc CC cắt SOC 31%, VF3 CKD chạy thật — xem `pack-ho-so-LOCAL\`.)*

**D. Offline nhỏ (tuỳ chọn)**: render GB2312 OperateName (CodePages); lớp DB SQLite/MySQL (hiện FileHisStore).

## 5. TÀI LIỆU
- `cabinet-host/README.md` — chi tiết từng thành phần.
- `cabinet-host/DRIVERS.md` — bring-up driver + 5 điểm đối chiếu.
- `cabinet-host/RIG-CHECKLIST.md` — checklist rig + so sánh Haosen.
- `HAOSEN-REPLACEMENT-ARCH.md` — kiến trúc tổng.
- `ROADMAP-P3-P4.md`, `TASK-deepseek-R0{2,3,4}.md` — roadmap + việc giao DeepSeek *(local)*.
- Kho khảo sát: `C:\...\Desktop\A9-KHAO-SAT-TONG-HOP\` *(nội bộ, xem `_KHO-A9-INDEX.md`)*.
