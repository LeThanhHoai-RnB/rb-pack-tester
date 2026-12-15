# Việc giao DeepSeek — R03 (A9 / rb-pack-tester)

> NỘI BỘ Red-Blue — **không commit/đưa lên Git/Drive/email**. Nối tiếp R02 (`R02-6-viec-giao-DeepSeek-SPEC.md`).
> Lập 2026-12-02. Ràng buộc như R02: chỉ SPEC (offset/thuật toán/thứ tự/bitmask), không chép source, không SN/mật khẩu/key.

## ĐÃ RÁP TỪ R02 (đừng làm lại)
- **Sửa Rolling Counter → Byte1[3:0] nibble THẤP** (commit d26d7c3) — cảm ơn, đã chốt.
- 0x3011 DC module, chuỗi Start 0x0301/0x0401 byte-exact, 0x050B format + DrycontactID=channel+0x100, map PCI-1734 DO — đã ráp/ghi nhận.
- Hiểu: **tủ KHÔNG kiểm Byte0**; E52 = timeout nhịp 5s.

## 1. (DeepSeek CÒN LÀM ĐƯỢC — ưu tiên) Nối dài disasm 2 đuôi lệnh GHI
Bản R02 bị **cắt dải dump**. Xin mở rộng Ghidra/objdump để lấy nốt:
- **0x0202 `addStep` @0x29280, phần >0x2941e**: `StepParam.value` (double*), `Cutoff.value` (phần tử 256B @offset 21 trong Cutoff 283B), `Extended.matrixLimit`/`contControl` (ptr → nội dung). → cấu trúc byte đuôi Step.
- **0x0105 `writeDbcConfig` @0x1d18c, phần >0x1d5fe**: framing "nội dung DBC" sau `baudrate` (số BO_/SG_ và cách đóng gói).
→ Có 2 cái này là **đủ byte-exact toàn chuỗi Start** để mở lớp GHI hoàn chỉnh.

## 2. (CẦN TRACE CAN-FD THẬT — không phải DeepSeek) Chốt checksum
Theo quy trình R02 §1.3: bắt 2–3 frame cùng ID (vd 0x215) payload khác nhau, đủ 8 byte; khớp Byte0 với CRC8(0x1D,0xFF,no-xor) [=0xB4] rồi (xor 0xFF)[=0x4B] rồi XOR/sum8; xác nhận RC tăng ở Byte1[3:0]. → Ai cầm được tool CAN (ZCANPRO/CANET) làm; DeepSeek phân tích log nếu có.

## 3. (CẦN ĐỌC TRÊN TỦ — không phải DeepSeek) Instructions.ins + ID xe
- `Instructions.ins` trên tủ → bảng **DrycontactID ↔ C1/R1/BMS+/KL15** đầy đủ (file chỉ có ở trạm/PLC).
- **DBC phía xe/VCU** cho HvReq + cách điện: R02 chốt 0x199/0x217 KHÔNG phải CAN ID; cách điện thật = **0x305 BMS_Insulation**, nhiệt VCU = **0x248**; HvReq cần DBC VCU (chưa có). → xin VinFast DBC VCU hoặc 1 trace.

## 4. (CẦN CAPTURE CÓ PACK — không phải DeepSeek) 0x1004 per-cell
Struct xong (R02 §4); cần **1 capture 0x1004 lúc pack gắn** (mở TCP realtime) để chốt thứ tự 3 khối (summary→V→T) + scale (mV thô hay đã scale).

## 5. (CẦN PHẦN CỨNG XDS110 — không phải DeepSeek) Dump M114
Dump firmware AC/DC M114 (JTAG XDS100V2/XDS110 + UniFlash) → DeepSeek map tiếp 0x3013 analog[27] index→tên + alarm bit AC (đang INFERENCE).

---
## Tóm tắt phân công
| # | Việc | Ai |
|---|---|---|
| 1 | Đuôi disasm 0x0202/0x0105 | **DeepSeek** (software) |
| 2 | Chốt checksum | rig + tool CAN (DeepSeek phân tích log) |
| 3 | Instructions.ins + DBC VCU | đọc trên tủ / xin VinFast |
| 4 | 0x1004 per-cell | capture tủ có pack |
| 5 | Dump M114 | người cầm XDS110 |
