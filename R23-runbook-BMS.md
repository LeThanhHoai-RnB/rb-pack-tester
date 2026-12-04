# R23 — Runbook: test BMS tiếp theo (dùng lại harness)

> NỘI BỘ Red-Blue. Lập 03/12/2026. Dùng cho BMS/pack tiếp theo.
> **Bối cảnh hiện tại (anh Hoài xác nhận 03/12):** CHỈ test **kết nối đến BMS**; **tất cả pack đều CHƯA có cell**. Mục tiêu mỗi lần = BMS master online + phát đúng bộ ID.
> Harness sẵn có: `_wake\wake.exe` (bật DO2 BMS+ → 1.5 s → DO3 KL15, nghe `.5:4001`+`.5:4002`, tắt về 0); `_dowalk\dowalk.exe` (walk 32 DO).

## Điều kiện an toàn (bắt buộc)
- Công suất **TẮT** (A2 off), **không HV**.
- **E-STOP COM5** đọc được: echo `41` = nhả (an toàn).
- Pack BMS cắm **CH1** (board master; **không cần cell** — đã chứng minh với ELE11007071AA/DJG2307A).

## Các bước
1. **Kiểm E-STOP**: đọc COM5, gửi `A`, echo phải = `0x41`.
2. **Wake + nghe**: `dotnet _wake\wake.exe --secs 60`
   - DO2 (BMS+) ON → 1.5 s → DO3 (KL15) ON
   - Nghe `.5:4001` (ChanN_1) + `.5:4002` (ChanN_2) 60 s
3. **Kỳ vọng**:
   - `.5:4001` = **28 ID** (0x125, 0x126, 0x174, 0x176, 0x177, 0x205, 0x206, 0x209, 0x214, 0x215, 0x216, 0x218, 0x225, 0x245, 0x248, 0x249, 0x305, 0x330, 0x332, 0x375, 0x455, 0x493, 0x513, 0x5E0, 0x5E1, 0x5E2, 0x5E3, 0x5E4).
   - `.5:4002` = **0 ID** (bus phụ).
4. **Nếu 0 ID**: kiểm theo thứ tự
   - CAN-H ↔ CAN-L (~60 Ω, nguồn tắt) ở 2 đầu (BMS + CANET).
   - 12V tại connector BMS khi DO2 ON.
   - CANET terminator (jumper) bật/tắt.
   - Baud CANET (ZCANPRO) = 500k?
5. Chương trình tự tắt DO3/DO2 + ALL ZERO khi xong.

## Kết quả mốc (BMS hiện tại ELE11007071AA / DJG2307A, 03/12/2026)
- 28 ID trên `.5:4001`, 0 ID trên `.5:4002`.
- Raw frame đầu:
  - `0x215`: `02 1C 41 18 AA C8 22 00`
  - `0x5E0`: `1B 0C 80 0C 80 0C 80 16`
  - `0x513`: `13 00 00 00 00 00 00 00`
  - `0x125`: `BA F8 FF FF FF FF FF FF`

## Ghi chú
- Nếu BMS mới **khác model** → frame/ID có thể khác; so với 28 ID mốc.
- Nếu BMS mới **có cell** → có thể thấy thêm dữ liệu cell (0x5E0/0x5E1).
- Nếu BMS mới **0 ID** dù dây OK → kiểm 12V/terminator như trên.
