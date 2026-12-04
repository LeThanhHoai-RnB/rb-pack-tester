# Việc giao DeepSeek — R23: test ĐẶC TÍNH phần cứng tủ A1 (tủ control chứa PC Advantech)

> NỘI BỘ Red-Blue — không commit. Lập 03/12/2026 bởi Claude Code.
> DeepSeek KHÔNG tự bật/tắt phần cứng; MongoDB/decompile chỉ ĐỌC. **Cách làm: chạy TUẦN TỰ TỪNG MỤC một.** Với mỗi mục DeepSeek giao MỘT bài test chạy được: (a) **MAPPING CHUẨN từ code Haosen + cấu hình (file:dòng)** = đáp án kỳ vọng; (b) kênh/bit/địa chỉ nào dùng cho việc gì; (c) **lệnh/thao tác RB cụ thể để chạy** + **kết quả kỳ vọng để đối chiếu**; (d) cái gì CHƯA BIẾT ghi rõ.
> **Anh Hoài hỗ trợ confirm kết quả trên tủ A1 THẬT.** Trình tự: DeepSeek giao bài mục N → chạy trên rig → anh Hoài confirm (đúng/sai/khác) → DeepSeek chốt mục N vào báo cáo → sang mục N+1. KHÔNG làm gộp 8 mục một lần; chờ confirm mới sang mục sau.
> AN TOÀN: test đặc tính chạy với phần CÔNG SUẤT TẮT (tủ A2 off / không pack / không HV); chỉ nghe click relay / đo đồng hồ / quan sát đèn. E-STOP COM5 phải đọc được. Không nạp FW tủ.

## Bối cảnh RB (harness sẵn có — dùng để chạy test)
- Card DO = Advantech PCI-1734 (32 DO), driver `Pci1734Daq` (DAQNavi); lớp `Pci1734Do` (mọi set qua SafetyGuard). `--rig-wake` bật BMS+/KL15 1 kênh. `RigSelfTest`.
- CAN = 2× ZLG CANET (TCP server, cổng 4001-4004), `CanetTcp`/`ZlgCanet2EU`.
- Victor ×2 = nguồn/phát xung SCPI TCP :8010, `VictorScpi`.
- E-STOP = COM5 (tiếp điểm khô TX-RX), `SerialEstop`. Nhiệt-ẩm = DWST5 COM6 Modbus, `Dwst5Modbus`.
- **Giả thiết RB hiện tại cần DeepSeek XÁC NHẬN/SỬA** (nguồn: HAOSEN-REPLACEMENT-ARCH §2.2, CHƯA chốt với code): DO mỗi kênh base=(ch−1)×8: `+0 C1(contactor) · +1 R1(relay) · +2 BMS+ · +3 KL15`; `DO4 đỏ · DO5 vàng · DO6 xanh · DO7 còi`; DO12-15/20-23/28-31 không dùng.

## 1. Tín hiệu từng DO của card DO (chạy từng DO một)
- Lần theo code Haosen: nơi ghi DO (DAQNavi `InstantDoCtrl.Write(port, val)` hoặc wrapper) — bit/port nào được set ở hành động nào (Start/Stop/WakeBms/đèn/còi/drycontact). Trả **bảng 32 DO**: `DO# · chức năng · bằng chứng (file:dòng / cấu hình)`; DO nào KHÔNG dùng; DO nào đảo cực (active-low) nếu có.
- Thủ tục RB: bật/tắt **từng DO một** (DO-walk) với công suất tắt → confirm thực tế (click relay / LED / đo thông mạch) khớp bảng.
- CHƯA BIẾT → ghi "chưa thấy trong code" kèm DO#.

## 2. Kết nối module CAN — chanel nào dùng việc gì
- 2× CANET: IP + cổng (4001-4004) từ cấu hình thật (file:dòng, không đoán). Mỗi (CANET, cổng/kênh) nối tới đâu: BMS kênh mấy / bus pass-through sang tủ A2 / rest-bus.
- Trả bảng: `CANET IP:cổng · kênh · đấu tới · ID khung tiêu biểu`. Đối chiếu log `D:\SystemPlatform\CanDebug` + collection CAN trong MongoDB (chỉ ĐỌC) để biết kênh nào thấy khung gì.
- Thủ tục RB: mở TCP từng cổng CANET, (tuỳ) nghe → confirm kênh thấy khung đúng pack/kênh.

## 3. Test từng chanel của 2 máy Victor — chanel nào việc gì
- Victor: IP ×2 + cổng (:8010) từ cấu hình. Tập lệnh SCPI Haosen dùng (SOURce<N>…): mỗi `SOURceN`/kênh đặt gì (điện áp/xung/offset/tần số), phục vụ bước nào của quy trình (vd crash-PWM, mồi nguồn phụ).
- Trả bảng: `Victor# · kênh/SOURce · tham số đặt · dùng cho việc gì · file:dòng`.
- Thủ tục RB: `*IDN?` từng Victor (chỉ-đọc) để confirm kết nối + model; đặt tham số TEST (không tải) nếu an toàn.

## 4. Nút nhấn E-STOP
- Code đọc E-STOP ở đâu (COM5? DI của card? bit DAQ nào?), khung query/đáp (file:dòng), giá trị "đóng=an toàn" vs "nhả=cắt". Xác nhận giả thiết RB: COM5 tiếp điểm khô TX-RX (echo = nhả).
- Thủ tục RB: `SerialEstop` đọc COM5; nhấn/nhả nút → confirm trạng thái đổi + guard TRIP đúng.

## 5. Nhiệt độ tủ — dùng cho việc gì
- Cảm biến nhiệt(-ẩm) tủ: thiết bị nào (DWST5 COM6? cảm biến khác?), thanh ghi/cách đọc (file:dòng), Haosen DÙNG giá trị này làm gì (interlock chặn chạy? cảnh báo? ghi log? điều hoà?). Ngưỡng nếu có.
- Thủ tục RB: `Dwst5Modbus` đọc COM6 → confirm nhiệt/ẩm hợp lý; (nếu là interlock) thử vượt ngưỡng xem có chặn Arm không.

## 6. Các tín hiệu đèn tháp
- DO nào = đèn đỏ/vàng/xanh/còi (xác nhận DO4-7), và Haosen bật tổ hợp nào ở trạng thái nào (chạy=xanh, tạm dừng=vàng, lỗi=đỏ+còi, idle…): file:dòng nơi set đèn theo trạng thái.
- Thủ tục RB: `Pci1734Do.SetTower(...)` bật từng đèn + còi → confirm đúng đèn sáng.

## 7. Test kết nối với tủ A2 (phần nguồn AC→DC, Sinexcel)
- Tủ A1↔A2: đường nào (TCP tới Sinexcel 10001/10004/10020? CAN pass-through A1→A2→BMS?), IP/cổng (file:dòng cấu hình). Khung chỉ-đọc nào xác nhận A2 sống (0x3020 version, 0x3013 AC module).
- Thủ tục RB: nối TCP tới A2, LifeSync + đọc 0x3020/0x3013 → confirm A2 online + phiên bản; CHƯA phát lệnh energize.

## 8. Khác (DeepSeek bổ sung)
- Thiết bị phụ còn lại thấy trong code/cấu hình: máy đo cách điện (cổng/giao thức), máy quét mã vạch, quạt/điều hoà, DI đầu vào (cửa tủ, HVIL ngoài), nguồn 12V BMS. Mỗi cái: dùng cho việc gì + cách RB đọc/điều khiển + file:dòng.

## Quy trình + báo cáo
- **Bắt đầu ở MỤC 1.** Giao bài: mapping kỳ vọng (bảng) + lệnh RB để chạy + kết quả kỳ vọng. Dừng, chờ anh Hoài confirm trên rig.
- Sau confirm: ghi kết quả thực tế vào `R23-bao-cao.md` (mục 1), đánh dấu KHỚP / KHÁC (nêu chỗ khác) → sang mục 2. Cứ thế tới mục 8.
- Mỗi FACT một file:dòng tự `sed -n`; mapping dạng BẢNG; chỗ chưa thấy trong code ghi "CHƯA BIẾT" đúng hàng (không bịa). Nếu một mục thiếu thông tin cổng/địa chỉ để chạy được, nói rõ cần gì trước khi giao bài.
- Nếu bài test cần RB có tính năng chưa có (vd DO-walk từng bit), ghi rõ để RB bổ sung harness trước.

---
### Ghi chú an toàn (việc thật của RB+vận hành, không phải DeepSeek)
DO-walk và test Victor/CAN chạy khi **công suất tắt** (A2 off / không pack / không HV), E-STOP COM5 đọc được, quan sát click relay / đèn / đồng hồ. Không đóng C1/HV trong bài đặc tính. Mọi set DO qua SafetyGuard. Không nạp FW tủ.
