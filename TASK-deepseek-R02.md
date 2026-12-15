# Việc giao DeepSeek — R02 (A9 / rb-pack-tester)

> NỘI BỘ Red-Blue — **không commit/đưa lên Git/Drive/email**. Chỉ dùng local để giao việc.
> Lập 2026-12-02. Nối tiếp bộ đào sâu `A9-KHAO-SAT-TONG-HOP` (R01–R05 + bms-sim-spec).

## Ràng buộc chung (gửi kèm mọi mục)
- Chỉ trả **SPEC** (offset/thuật toán/thứ tự/bitmask). **KHÔNG chép** source rnbc/Haosen/Sinexcel hay DBC khách vào sản phẩm.
- **KHÔNG** đưa SN / mật khẩu / key / BarCode pack vào trả lời (che như R01–R05).
- Mỗi mục nêu rõ **cách kiểm chứng** (trace/đọc file/disasm) để Red-Blue tin được.

## ĐÃ XONG (đừng làm lại)
0x1001 realtime · 0x3014 cửa sổ kênh · 0x3101/3102 lịch sử+oplog · CANET 14B TCP (ZLG CANET-2E-U) · DBC codec Intel/Motorola · SafetyGuard E-STOP · khung driver Pci1734/Victor/Serial/Dwst5 · CRC8 J1850 (ứng viên) + rolling counter.

---

## 1. ⚠️ CHỐT checksum khung BMS  — **ƯU TIÊN 1 (đang chặn bơm BMS thật)**
- Hiện sản phẩm dùng **CRC8 SAE J1850** (poly `0x1D`, init `0xFF`, **không xorout**, tính trên Byte1..7) — **ỨNG VIÊN, chưa chốt**.
- Cần chốt bằng: (a) đọc `gb.bms` / `pt.bms` trên controller (bảng ID↔signal + luật checksum của charger), **hoặc** (b) bắt **1 trace CAN-FD thật** rồi khớp Byte0 với Byte1..7.
- **Trả về**: thuật toán checksum chính xác (poly / init / xorout / dải byte) + xác nhận Rolling Counter = **Byte1[7:4]** (0–14, 15=invalid).

## 2. Byte-exact payload chuỗi Start (mở lớp GHI)  — ưu tiên 2
Từ `battery_detect` (Ghidra) + SSH controller, mô tả **struct payload** (field · offset · kiểu):
- **0x0301 FileStartCmd** (`stepfilepath`, `addr/channel`, `startstepid`, `BarCode`, `bmsFlag`).
- **0x0105 MapDBCFileCmd** · **0x0106 MapDBCToChCmd** (cấu trúc list DBC gửi xuống kênh).
- **0x0401 / 0x0211 / 0x0202** (mở bước / mục bảo vệ / TransportStepData).
- Kèm điều kiện tiền-0x0301 (relay/BMS/áp) nếu còn mơ hồ ở `UpdateFileStart`.

## 3. Map field byte-exact 0x3011 (DC) + 0x3013 (AC)
Bảng `offset · tên · kiểu` mỗi record, đặc biệt: CommStatus, ModuleStatus, **Alarm (bitmask)**, BusVolt, Voltager, Current, BatteryVolt, TempC. (gdb-info.json đang để `VRating/IRating = INFERENCE`.)

## 4. 0x1004 khi CÓ pack — layout per-cell
1 capture `0x1004` lúc pack đang gắn + **vị trí áp/nhiệt mỗi cell** (offset/kiểu). Phục vụ dashboard SOC/cell (hiện chỉ detect no-pack = −1).

## 5. DrycontactID 0x050B + `Instructions.ins`
ID/map lệnh relay **BMS+ / KL15** (0x050B DrycontactCmd), cùng **0x217** (đo cách điện), **0x199** (VCU HvReq) — cho orchestrator chuỗi Start (mở relay → BMS+ → KL15 → cách điện → C1 → HvReq → OCV → Start).

## 6. (HW của DeepSeek) Dump firmware AC/DC M114
JTAG XDS100V2 + UniFlash — firmware AC/DC chưa có (chặn map 0x3013 đầy đủ).

---

## Kết quả mong muốn
Mỗi mục → 1 đoạn spec ngắn (bảng offset/thuật toán) Red-Blue ráp thẳng vào `cabinet-host` clean-room. Mục 1 & 2 mở được **bơm BMS vượt E52** và **lớp GHI chuỗi Start** — hai mảnh cuối để ngang Haosen phần điều khiển.
