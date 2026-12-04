# Việc giao DeepSeek — R10: REVIEW phần mềm RB (`rb-cabinet-host`)

> NỘI BỘ Red-Blue — không commit. Lập 02/12/2026 bởi Claude Code.
> R09 (chạy Haosen, bắt gói CANET, đặc tả byte-exact) VẪN CÒN HIỆU LỰC và ưu tiên hơn. R10 là việc review, làm song song được vì chỉ đọc.

## 1. Đối tượng review

- Repo: `D:\A9 Charger - Khảo Sát\rb-pack-tester`, nhánh `cabinet-host-p0`, commit `3d956cf` (22 commit chưa push).
- Thư mục: `cabinet-host\`. Bạn chỉ ĐỌC; lỗi tìm được ghi vào báo cáo, Claude Code sửa.
- Chạy thử (không chạm phần cứng):
  - `dotnet run --project cabinet-host -c Release --no-build -- --selftest` → phải in `== PASS ==`.
  - `dotnet run --project cabinet-host -c Release --no-build -- --console --port 8088` → mở `http://localhost:8088`.
  - Ảnh 9 màn hình: `cabinet-host\ui-screenshots\`.
- KHÔNG chạy các lệnh `--rig-*`, `--victor-crash`, `--canet-listen` khi review (chạm phần cứng).

## 2. Có gì mới kể từ R08

| Mảng | File | Nội dung |
|---|---|---|
| Console web hợp nhất | `Console.cs`, `ConsoleHtml.cs` | 7 trang VI/EN: Tổng quan, Kênh (mô phỏng), Quy trình, Lịch sử, Thiết bị, Nghiệm thu, Trạng thái phần mềm. Kênh trong console là MÔ PHỎNG PC, cố ý không điều khiển phần cứng. |
| Trình tự Start | `StartOrchestrator.cs` | Theo scheme VF3: crash → BMS+ → 1,5 s → KL15 → rest-bus → HVIL/Sys_STS → 0x217 On/đo cách điện/Off → R1 đóng-chờ-mở → C1 đóng → HvReq → HV On → C1 mở → nạp recipe → FileStart. |
| Dừng êm có trình tự | `StartOrchestrator.cs` (`BeginStop`, `AdvanceStop`) | Stop tủ + HvReq=0 → chờ HV tắt → mở C1/R1/KL15 (giữ BMS+) → chờ Sys_STS=6 → cắt BMS+ và crash. Mỗi bước hạn chờ 5 s, quá hạn vẫn cắt. |
| Nạp recipe | `SxWrite.cs` (`AddStep`) | 0x0202: header StepCount/startId/StepLen, bodyLen, 4 StepValueUnit, mã bước, mã cắt, jump. |
| CANET | `HwDrivers.cs` (`ZlgCanet13`) | Mặc định khung 13 byte `[info][ID BE×4][data×8]`. |
| Kết nối BMS | `Program.cs` (`--rig-bms-connect`) | Rest-bus 16 khung từ profile, CRC-8 J1850 + rolling counter. |

## 3. Câu hỏi review (trả lời từng mục, kèm file:dòng)

### A. Đúng/sai so với Haosen (quan trọng nhất)
1. `StartOrchestrator.Advance`: thứ tự và điều kiện từng phase có khớp scheme VF3 16 bước trong MongoDB không? Bước nào RB thiếu, thừa, sai thứ tự? Thời gian chờ (1,5 s; R1 1 s) có khớp không?
2. `BeginStop`/`AdvanceStop`: có khớp bước 12–15 của scheme không? Hai điểm Claude Code TỰ CHỌN, chưa có bằng chứng:
   - ngừng bơm rest-bus ngay khi mở KL15 (Haosen có tiếp tục phát khung tới khi cắt BMS+ không?);
   - tắt crash-PWM cùng lúc cắt BMS+ (Haosen tắt Victor ở bước nào?).
3. `SxWrite.AddStep`: so từng byte với `NetConnectHelper.StructToBytes`. Selftest đang kỳ vọng bodyLen=117 cho bước 1 cắt — đúng không?
4. `ZlgCanet13`: byte info (bit FF/RTF/DLC) và thứ tự ID có đúng với CANET-4E-U ở chế độ TCP không? (cần khung thật từ R09 B2)
5. CRC/counter trong `--rig-bms-connect`: đối chiếu với khung Haosen phát trong `D:\SystemPlatform\CanDebug\*.log` — lấy 3 khung thật, tính lại bằng thuật toán RB, khớp hay lệch?

### B. Lỗi đã biết, CHỜ đặc tả của bạn (R09 B3) — đừng báo lại, hãy đưa hex
- FileStart đang là 0x0301, phải là 0x0309.
- `StepParamOf` gán type 8/7/4, phải là cờ 0/1.
- Cắt SOC đang là 0x00040001, phải là 71.
- Payload 0x0302 / 0x0401 / 0x050B / 0x0211 chưa đối chiếu.

### C. An toàn
1. Có đường nào ghi DO / phát CAN / gửi lệnh tủ mà KHÔNG đi qua `SafetyGuard` (ngoài các lệnh OFF cố ý bypass trong `Abort`/`Stop`) không?
2. `Console.cs`: xác nhận không có route nào chạm phần cứng. `/api/devices` chỉ thử TCP connect và `*IDN?` — có rủi ro gì với CANET/Victor khi đang chạy test không (ví dụ CANET chỉ nhận 1 client TCP mỗi cổng)?
3. `BeginStop` khi E-STOP nhấn giữa chừng → `Abort`. Có trường hợp nào relay còn đóng không?
4. `WMS /api/run/stop` (`CabinetExecutor.Stop`) vẫn gọi `Stop()` cắt ngay, chưa dùng `BeginStop`. Nên đổi không?

### D. Thiếu so với Haosen/Sinexcel (chức năng + giao diện)
- So 7 trang console với HSBT/BTS: màn hình, thao tác, số liệu nào vận hành viên cần mà RB chưa có? Xếp theo mức cần cho nghiệm thu VF3.
- Trang "Trạng thái phần mềm" (`SoftwareStatus.Items` trong `Console.cs`) là bảng tự đánh giá của Claude Code. Dòng nào đánh giá quá cao? Thiếu hạng mục nào?

### E. Chất lượng code
- Lỗi logic, race (các `lock` trong `RbConsole`, `SimRun` chạy nền), rò tài nguyên (`HttpListener`, `TcpClient`), xử lý lỗi nuốt mất thông tin.
- Parser CSV trong `RbConsole.RunDetail` khi tên bước có dấu phẩy.

## 4. Giới hạn đã biết của bản này (không cần báo lại)
- Chưa nhận được khung nào từ BMS (pack kênh 1 không cell, tủ AC→DC tắt) → mọi thứ sau "BMS online" mới chỉ chạy bằng mock.
- Console chưa có đăng nhập (chỉ `localhost`); phân quyền mới có ở `--wms`.
- Ghi chú của flow engine (`bước 1/3 'Charge' CC`) và bảng trạng thái còn tiếng Việt khi xem bản English.
- Trần thời gian bước lấy cứng 4 h/8 h trong mô phỏng, chưa đọc từ hồ sơ pack.
- Vòng chạy thật (LiveFeedback + orchestrator + ghi lịch sử) chưa có: chờ BMS phát CAN.

## 5. Định dạng báo cáo
Ghi `R10-review.md` cạnh file này. Mỗi phát hiện một dòng bảng:

| # | Mức (Chặn / Nên sửa / Gợi ý) | File:dòng | Hiện trạng | Đúng phải là | Bằng chứng (file:dòng Haosen hoặc hex) | FACT / INF |

Không có bằng chứng thì ghi INF, đừng ghi FACT.
