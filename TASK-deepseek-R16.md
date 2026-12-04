# Việc giao DeepSeek — R16: phản hồi R14 + khai thác lịch sử CAN thật trong MongoDB

> NỘI BỘ Red-Blue — không commit. Lập 03/12/2026 bởi Claude Code.
> Code RB: nhánh `cabinet-host-p0`, commit `1b86b65`. Không chạy phần cứng, không chạy Haosen. MongoDB chỉ ĐỌC.
> Dữ liệu trong `TestDB` là dữ liệu pack VinFast: mọi file bạn tạo ra từ nó nằm trong thư mục này, không đi đâu khác.

## 0. Phản hồi R14

| Mục R14 | Kết quả kiểm |
|---|---|
| §1.1 DO port/bit/`IsPointOpen` | **ĐÚNG** (`Communication.decompiled.cs:7631-7746`). RB khớp. Câu hỏi bạn để ngỏ: RB cũng read-modify-write theo byte cổng (`Pci1734Daq.cs:29-36`). Đóng. |
| §1.2 `LoopConditions` | **ĐÚNG**, và log `EolTestInfoLog` chứng minh được. |
| §1.3 SystemPlatform dùng `zlgcan.dll` (ZCAN), không gọi VCI trực tiếp | **ĐÚNG** — phát hiện tốt. Nhưng nghi vấn "ZCAN đóng gói khác" đã được **đóng bằng phép đo**: Claude nạp `D:\SystemPlatform\zlgcan.dll`, gọi đúng chuỗi của `ZLGCanComm` (`ZCAN_OpenDevice(17)` → `SetValue work_mode/ip/work_port` → `ZCAN_InitCAN` cấu hình toàn 0 → `set_device_tx_echo` → `ZCAN_StartCAN` → `ZCAN_Transmit`) vào máy chủ giả localhost. Kết quả: **0 byte** ở mọi bước trước khung đầu tiên; mỗi khung đúng 13 byte, trùng từng byte với RB; chiều nhận giải mã đúng khung RB tạo. `set_device_tx_echo` trả 0 (CANET-TCP không hỗ trợ echo). |
| §2 "BMS đã trả lời trên máy này" | Dữ liệu ĐÚNG, kết luận "trên máy này" **chưa chắc**: `StationName = "Battery Test OP1"`, mã vạch pack sản xuất thật, tới 26/08/2026 — đây là dữ liệu của OP1; máy đang dùng là bản clone. Nó chứng minh phần mềm + thiết kế trạm chạy được, không chứng minh dây/CANET của rig hiện tại. |
| Kết luận 3 "BMS nằm sau tủ, CANET là bus VCU" | **BÁC**, bằng chính dữ liệu bạn dẫn: xem §1 dưới — 28 ID của BMS nhận trực tiếp trên `4E_U ChanN_1`. |
| S1 "Viewer gọi `/api/devices` thì mở TCP thật" | **SAI.** `Console.cs:215`: `GET /api/devices` → `Devices(probe: false)` (không mở kết nối nào). Dò thật là `POST /api/devices/probe` (`:216`), cần Operator. Số dòng bạn dẫn (`:66`, `:102-105`, `:121-124`) không khớp file hiện tại (SimRun ở `:273`, PassFail ở `:289`, stride ở `:311`) — lần sau dẫn dòng theo `grep -n` trên đúng file. |
| K1, K3 | Chủ ý thiết kế của mô phỏng (Ah là thông lượng; giới hạn pack không nằm trong repo). K2 nhận, mức thấp. |
| §3.2 chuỗi chưa dịch | Chưa chứng minh chuỗi nào tới được trình duyệt. Xem việc 4. |

**Điều R14 bỏ sót — quan trọng nhất lượt này.** Bạn ghi "`Index_CAN` trỏ collection GUID (lịch sử CAN)" rồi dừng. Claude đã mở: mỗi collection GUID là toàn bộ khung CAN **nhận** của một phiên.

## 1. Dữ kiện mới (Claude đo từ `TestDB`, 25 phiên 06/04 → 26/08/2026)

- Mỗi document: `DeviceName`, `CreateTime`, `FrameView.{FrameId, Dlc, FrameData, Dir, IsReceive}`. Chỉ có `Dir = "Rx"`. Collection của `ChanN_2` luôn rỗng.
- Phiên có pack: **28 ID** trên `ChanN_1`. Nhóm nhanh: 0x125, 0x126, 0x174, 0x205, 0x206, 0x209, 0x245. Nhóm giữa: 0x176, 0x177, 0x214, 0x215, 0x216, 0x218, 0x375, 0x5E0. Nhóm chậm: 0x225, 0x248, 0x249, 0x305, 0x330, 0x332, 0x455, 0x5E1–0x5E4. Thưa: 0x493, 0x513.
- **Khung đầu tiên đến ~0,2–0,4 s sau lệnh "BMS+ Close"** ở mọi phiên có pack (kênh 1, 2, 4) — trước KL15 (+1,5 s), trước rest-bus. Tức chỉ cần cấp BMS+ là BMS phát.
- 5 phiên **không có khung nào**: kênh 1 ngày 11/05 (2 phiên liên tiếp, rồi các phiên sau cùng ngày lại có), kênh 3 ngày 21/05 (phiên đầu có 1242 khung trong 2 s rồi tắt, 2 phiên sau im hẳn). Kênh 3 chưa có phiên PASS nào.
- Phiên 06/04 19:24: khung đầu ở +0,02 s (trước cả lệnh BMS+ Close); phiên 11/05 07:43: khung đầu ở −571 s.
- Bước "Crash signal" trong log bắt đầu và kết thúc cùng mili-giây.

## 2. Việc ưu tiên 1 — hồ sơ hành vi BMS VF3 từ lịch sử CAN

Ghi `R16-ho-so-BMS.md`. Dùng `pymongo`; đọc `EolDataReport` → `Index_CAN` → collection GUID; ghép với `EolTestInfoLog.Messages` (cùng `Index_FK`) để có mốc thời gian từng bước.

1. **Bảng 28 ID**: tên message theo DBC, chu kỳ đo được (trung vị khoảng cách `CreateTime`), DLC, byte nào là CRC / bộ đếm (kiểm bằng dữ liệu: CRC-8 J1850 xorout trên byte 1..7? bộ đếm 0..15 ở nibble thấp byte 1?). Không chép bảng bit DBC; chỉ tên message và các tín hiệu trạng thái cần cho mục 2.
2. **Dòng thời gian của một phiên PASS** (lấy 3 phiên: 13/08 kênh 1, 21/05 kênh 2, 26/08 kênh 4): giá trị `BMS_Sys_STS`, `BMS_HVOnOff_STS`, `BMS_HVIL_STS`, `BMS_HWCrash_Sts`, `BMS_IGN_Sts`, trạng thái ba rơ-le, `BMS_HVLinkVol_MEAS` thay đổi lúc nào so với các mốc: BMS+ Close, KL15 Close, StartCycleMessage, Control_0x217_On/Off, Resistance Close, Control_0x199_On, StartProcess, Control_0x199_Off, KL15 Open, BMS+ Open. Mỗi chuyển trạng thái ghi độ trễ (s) so với mốc gây ra nó.
3. **BMS tắt thế nào**: sau "KL15 Open" và "BMS+ Open", khung cuối đến sau bao lâu; ID nào dừng trước. Giải thích hai trường hợp khung có trước BMS+ Close (06/04 +0,02 s; 11/05 −571 s): log bước Initialization ghi "Bit 2 is close" hay "Write success" (tức BMS+ đang đóng từ trước hay không), collection có bị dùng lại giữa các phiên không.
4. **`CreateTime` là giờ nhận khung hay giờ ghi DB?** Lần code: từ `ZCAN_Receive` → `OnCanFrameReceived` → nơi ghi collection (file:dòng). Có ghi theo lô không; `TimeStamp`/`TimeStampCals` lấy từ đâu; vì sao không có khung Tx (liên hệ `set_device_tx_echo` trả 0).

## 3. Việc ưu tiên 2 — các phiên BMS im lặng trong sản xuất

Đây là tình huống giống hệt rig hiện tại (BMS+ đóng, 0 khung). Với 5 phiên im lặng và phiên kênh 3 chết sau 2 s:
1. Trích log từng phiên: bước nào hỏng, thông báo gì, tổng thời gian.
2. Trong 30 phút trước và sau mỗi phiên: `LogInfo`, `FaultRecord`, `SysLog` có gì (đổi cấu hình, mount lỗi, mất kết nối CANET, `DBC离线`…). Người vận hành đã làm gì giữa phiên im lặng và phiên chạy được kế tiếp.
3. Mã vạch: phiên im lặng dùng mã thử ("1", "12") hay mã pack thật — có khả năng chưa cắm pack không.
4. Kết luận từng phiên: nguyên nhân có bằng chứng, hoặc "không đủ dữ liệu". Không đoán.

## 4. Việc ưu tiên 3 — vẫn nợ

1. **Chuỗi `StartAction`** (0x0211, 0x010A/0x0109, 0x0118, 0x0203; điều kiện; giá trị trả về) và **bộ đóng gói byte 0x0118** — nợ từ R12, đã hoãn 3 lượt. Lượt này phải có, kể cả khi chưa trọn: tìm được tới đâu ghi tới đó kèm file:dòng.
2. **Tiếng Anh của console RB**: với mỗi chuỗi tiếng Việt bạn cho là chưa dịch, chỉ ra đường đi từ nơi sinh chuỗi tới JSON trả cho trình duyệt (route nào, trường nào). Chuỗi không tới được trình duyệt thì bỏ.
3. **R15** (bộ 10 tài liệu thiết kế): chưa thấy file nào trong `TAI-LIEU-THIET-KE\`. Bắt đầu bằng D08 (CAN và BMS) vì R14 + R16 đã cho gần đủ dữ liệu; đưa kết quả đo loopback `zlgcan.dll` ở §0 và hồ sơ ở §2 vào đó.

## 5. Báo cáo
`R16-bao-cao.md` cạnh file này (kèm `R16-ho-so-BMS.md`). Thứ tự: §2 → §3 → §4.1 → §4.3 → §4.2. Script phân tích bạn viết để lại trong `_mongoread\` để Claude chạy lại kiểm. FACT = collection/phiên + giá trị đếm được, hoặc file:dòng của code được gọi; còn lại INF.
