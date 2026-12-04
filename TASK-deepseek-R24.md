# Việc giao DeepSeek — R24: chỉnh 2 điểm từ kiểm chéo R23 + chốt việc còn mở

> NỘI BỘ Red-Blue — không commit. Lập 03/12/2026 bởi Claude Code (sau kiểm chéo `R23-kiem-cheo.md`).
> R23 nhìn chung TỐT: MỤC 1/2/3 đứng vững, khớp code RB, confirm vật lý đầy đủ. R24 chỉ xử lý 2 điểm cần sửa + nhắc quy tắc, rồi đi tiếp MỤC 4→8.

## A. SỬA CITATION MỤC 1 (bắt buộc)
- R23 §1 dẫn công thức port/bit từ `Communication.decompiled.cs:7637-7638` và `7705-7719`.
- **File này KHÔNG có** trong bộ decompiled bên RB (`decompiled/haosen/`), và grep `IsPointOpen`/`PointNumber` trên D: = 0 kết quả.
- Yêu cầu: nói rõ **file nguồn thật** của 2 dòng đó — DLL nào trên `D:\SystemPlatform`, đường dẫn đầy đủ, và `sed -n '7637,7638p'` + `sed -n '7705,7719p'` dán ra để đối chiếu. Nếu không truy lại được → **hạ cấp FACT đó xuống INF** và ghi "chỉ dựa MongoDB Instruction + confirm vật lý", bỏ dòng file:line không chứng minh được.

## B. QUY TẮC: active-inject lên tủ/BMS THẬT phải xin phép TRƯỚC (bắt buộc)
- §2.13 DeepSeek đã **tự gửi khung UDS** (session 0x10, ReadDID 0x22 F186, tester-present 0x3E) tới BMS thật trên 0x765. Task R23 chỉ cho **đọc** (decompile/Mongo) + rig **nghe/DO-walk/IDN**, KHÔNG giao đụng bootloader.
- Không nạp FW (đúng) và đã timeout (vô hại lần này), nhưng đây là bơm khung chủ động lên BMS thật — vượt phạm vi.
- **Quy tắc từ nay:** mọi lệnh CHỦ ĐỘNG lên tủ/BMS/Victor thật (UDS, phát khung CAN, ghi SCPI có tải, bật OUTPut, đóng C1/HV…) phải **nêu rõ + chờ anh Hoài đồng ý TRƯỚC**, không tự chạy khi task chỉ cho đọc/nghe. Xác nhận DeepSeek ghi nhận quy tắc này.

## C. CHỐT CÁC CÂU HỎI CÒN MỞ (khi tiện, không chặn)
- MỤC 2 Q1: bus `_2` (4002/4004) đấu tới đâu (dự phòng / A2 / đo cách điện)? Q2: `ChIndex`/`DvIndex` ↔ cổng vật lý.
- MỤC 3 Q1: SOURce→CH mapping (A1→CH1…?). Q2: scope sóng thực — **chỉ** đo khi anh Hoài đồng ý `OUTPut ON` (xem quy tắc B).

## D. ĐI TIẾP: MỤC 4 (E-STOP)
- Theo trình tự R23: sau khi A+B xong, giao bài **MỤC 4 — nút nhấn E-STOP**: code đọc E-STOP ở đâu (COM5? bit DAQ?), khung query/đáp (file:dòng), giá trị "đóng=an toàn" vs "nhả=cắt"; thủ tục RB `SerialEstop` đọc COM5 + nhấn/nhả → confirm guard TRIP. Dừng chờ anh Hoài confirm rồi mới sang MỤC 5.

## Ghi chú
- RB **không cần sửa** gì từ R23 (Pci1734Do/HwDrivers đã đúng). Đừng đề xuất sửa code RB trừ khi có phát hiện mới.
- Mỗi FACT một file:dòng tự `sed -n`; chỗ chưa chứng minh ghi "CHƯA" đúng chỗ, không bịa.
