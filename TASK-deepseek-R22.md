# Việc giao DeepSeek — R22: chuẩn bị TEST THẬT trên tủ — bật nguồn + test KẾT NỐI (trước mọi energize)

> NỘI BỘ Red-Blue — không commit. Lập 03/12/2026 bởi Claude Code.
> DeepSeek KHÔNG chạy phần cứng; MongoDB chỉ ĐỌC. Việc lượt này: cung cấp đủ để RB+vận hành BẬT NGUỒN tủ và TEST KẾT NỐI (chỉ-đọc, chưa energize), rồi mới tới Start.
> Không chép mật khẩu/khoá/chuỗi kết nối — chỉ "có"/"không có".

## 0. ĐÃ CHỐT (Claude kiểm chéo tới code gốc — dùng lại)
- Chuỗi Start VF3 (test.flow) THẬT = **`0x0211 → 0x0202 → 0x0301`** (0x0206 và 0x0118 KHÔNG gửi — R21 §0 đúng: `DBCSianalDataToStruct` đọc `STEP.DBCSignal` rỗng; `MatrixLimitDataToStruct` đọc `OTHERADVANCEDSET` rỗng).
- 0x0202 byte-layout (R21 §1.3) khớp encoder RB hiện tại (body Standby 75B / CC+cutoff 117B; cond 34B; cutType SOC = SignalKey 135173, optType 0x13/0x14).
- SignalKey động đã vào RB (`SxWrite.DbcSignalKey(canaddr,ver,id)`), selftest PASS.

## 1. ƯU TIÊN 1 — KẾT NỐI tủ (bước thật ĐẦU TIÊN, chỉ-đọc, AN TOÀN)

Trước khi phát bất kỳ lệnh GHI/Start nào, RB phải BẬT NGUỒN tủ rồi xác nhận LINK sống. Cần DeepSeek chốt:

1. **Điểm kết nối tủ** (file:dòng): HSBT/tủ nghe ở IP + cổng nào?
   - `SocketConfig` nạp từ đâu — nơi deserialize `BAT.Framework.Config.SystemPara.SocketConfig` (file:dòng) + đọc file cấu hình HSBT thật trên máy này, ghi: `Ip`, cổng (10020? 10001/10004?), `IsStart`, `IsTcpSeverStart`, `WindowSeverStart`.
   - Phân biệt rõ: cổng ĐỌC realtime (10001 LifeSync / 10004 DevGdb / 10000 UDP) vs cổng lệnh HSBT (10020). RB nối cổng nào để (a) đọc trạng thái, (b) sau này phát Start.
2. **Thủ tục test kết nối chỉ-đọc** (không energize) — liệt kê theo đúng trình tự Haosen làm khi khởi động link, mỗi bước file:dòng:
   - Mở TCP, handshake/đăng nhập (nếu có) — có khung chào/àuth nào trước khi đọc được không?
   - LifeSync 0x0000 (3s) → tủ đẩy realtime; đọc 0x3020 version (DevGdb 10004) để xác nhận đúng tủ A9 + phiên bản.
   - Đọc 0x3011/0x3013/0x3014 (module DC/AC/cửa sổ kênh) để biết tủ "sống" và idle.
   - Khung/giá trị nào báo "tủ sẵn sàng nhận Start" vs "đang bận/lỗi".
3. **CANET (bơm BMS)**: 2× CANET IP/cổng (4001-4004) — xác nhận từ cấu hình thật (không đoán); RB test kết nối CANET bằng cách mở TCP + (tuỳ) đọc, CHƯA bơm.

## 2. ƯU TIÊN 2 — byte-exact 0x0211 (để Start đủ khung sau khi link OK)
Hoàn tất phần R21 còn CHƯA LÀM:
- `StepAdvInfoToStruct` body (`SqliteDataServer.cs:50963-51150`): số `ProtetItem/RecordItem/AdvancedItem` với test.flow, từng phép gán, `version` lấy từ bảng `VERSION` của file hay `SysVersion` (Q1/Q2).
- `packAdv` `NetConnectHelper.cs:23996-24045` + 3 struct item → tổng kích thước 0x0211 + **dump hex đầy đủ** từ test.flow (GUID `00…`).
- `TripartiteEquipmentProCmd` (`BTS.cs:199612-199830`): mã lệnh, có gửi ở đường 199599 không, điều kiện (Q3).

## 3. ƯU TIÊN 3 — GO/NO-GO khi có capture
Khi vận hành bắt được gói TCP lệnh lúc chạy Haosen thật (việc vận hành, không phải DeepSeek): so byte 0x0211/0x0202/0x0301 RB vs Haosen, offset-by-offset. Chỉ GO energize khi khớp (trừ GUID/hisPath/thời gian). DeepSeek chuẩn bị sẵn bảng cột so khớp.

## 4. Báo cáo `R22-bao-cao.md`
§1 → §2 → §3. Mỗi FACT một file:dòng tự `sed -n`; điều kiện xác định bằng đếm ngoặc; kích thước = phép cộng khớp dump; mục chưa làm ghi "CHƯA LÀM" đầu mục.

---
### Ghi chú an toàn (ngữ cảnh — việc thật của RB+vận hành)
Trình tự test thật, dừng lại ở từng cổng:
1. **Bật nguồn tủ** (tủ A điều khiển + tủ B AC→DC). 2. **Test kết nối** (chỉ-đọc): RB nối TCP, LifeSync, đọc version/module — XÁC NHẬN link sống, KHÔNG phát lệnh GHI. 3. Chỉ sau khi link OK + khung Start khớp byte (GO/NO-GO) + E-STOP COM5 đọc được + cách điện ≥50kΩ → mới `--rig-wake` (BMS+/KL15, không HV), rồi Start. Mọi lệnh GHI qua SafetyGuard. KHÔNG nạp FW tủ.
