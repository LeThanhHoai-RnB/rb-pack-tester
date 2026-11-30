# A9 — Luồng Start BTS phục vụ E52 (từ code dịch ngược) — NỘI BỘ (28/11/2026)

> NỘI BỘ — không đưa ra ngoài (không gửi PM/Drive/email theo yêu cầu owner). Nguồn: `decompiled/haosen/HSBT.cs` (ilspycmd). FACT = tên lớp/cmd thật; INF = suy luận.

## Q1 — Đóng relay trước FileStart (0x0301)
- **FACT**: relay do BTS điều khiển qua lớp `DrycontactControlAction` → gửi `DrycontactCmd` (cmd=1291=**0x050B**) **XUỐNG TỦ**; trường: `chMap` (kênh), `DrycontactID` (chọn relay), `Action` (đóng/mở), timeout 60000ms. ⇒ C1/R1/BMS+/KL15 đóng bằng lệnh **0x050B tới tủ** (không chỉ qua PCI-1734 DO phía PC). Ánh xạ `DrycontactID`→(C1/R1/BMS+/KL15) nằm trong `Instructions.ins` (vd "IDO0.CH1-C1 Close").
- **FACT gate**: `StartCheckRelayDev=1` (Frmshow.ini) kiểm relay trước; `EnableLifeProtect=1` (WorkBuildEdit.ini) + chưa có DCB protect param ⇒ **CHẶN Start, đòi mật khẩu "sinexcel"** (gate bảo vệ BMS/DCB).
- **INF**: thứ tự/delay cụ thể (BMS+→KL15→C1/R1) do hàng đợi Action quyết; chưa trace hết thứ tự chính xác.

## Q2 — Chờ/kiểm 0x1004/realtime trước 0x0301
- **FACT**: `bmsFlag`/`BmsFlag` được dùng ngay trong khối dựng `FileStartCmd` (đưa cờ BMS vào lệnh start). `0x1004→UpdataBmsData` = BTS NHẬN BMS realtime từ tủ.
- **INF**: chưa thấy vòng chờ tường minh "wait BMS online / HV_Sts / áp pack ≥X" trước khi gửi 0x0301 → nhiều khả năng BTS gửi start kèm `bmsFlag` rồi **TỦ tự enforce** điều kiện BMS/HV (→ bit51 nếu trượt). Cần trace sâu hơn để chốt.

## Q3 — MapDBC + bước rnbc THIẾU
- **FACT**: `DBCMapAction`→`MapDBCFileCmd` (cmd=261=**0x0105**) gửi list DBC struct, timeout 60s; `MapDBCToChCmd` (**0x0106**). Log 08-25: so DBC kênh vs file, LỆCH mới ghi đè → **INF**: map khi đổi/lệch, không chắc mọi lần.
- **FACT — mấu chốt B4V**: so với chuỗi rnbc (0x0401→0x0211→0x0202→0x0301), BTS CÒN gửi:
  - `DrycontactCmd` **0x050B** (đóng relay BMS+/KL15/C1/R1),
  - `SetExpansionMapCmd` cmd=270=**0x010E** (aux/expansion map),
  - `MapDBCFileCmd/ToChCmd` **0x0105/0x0106** (map DBC).
  → rnbc có thể **chưa đóng relay BMS+/KL15 + chưa map DBC** như BTS ⇒ bo control thấy BMS offline → E52.

## Q4 — NATS external docking
- **FACT**: tham số vào Start = `stepfilepath, addr, channel, startstepid, BarCode` (lớp `ControlDevice`/`UpdateFileStart`, model `FileStartModel`/`DeviceModel`, subject `dataFileStart.{ip}` / `controll.{ip}.req`).

## Q5 — Xử lý mã 52 / bit 51
- **FACT**: chỉ thấy trạng thái `ReStart/Restart` (ErrRestart). Chưa thấy auto-retry/hold/reset-relay riêng cho mã 52.
- **INF**: BTS hiển thị E52, kênh vào ErrRestart, không tự thử lại — cần trace sâu để chắc.

## Khuyến nghị cho B4V (55V + BMS giả)
Trước `0x0301`, cho bài test thực hiện GIỐNG BTS: **đóng relay BMS+ + KL15** (qua 0x050B hoặc DO) **và map DBC (0x0105/0x0106)**. Nhiều khả năng rnbc thiếu các bước này nên bo control thấy BMS offline → E52. (Cần trace tiếp Q2 vòng chờ + Q5 xử lý 52.)
