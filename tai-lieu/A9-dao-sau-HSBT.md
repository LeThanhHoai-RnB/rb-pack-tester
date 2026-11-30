# A9 — Đào sâu CHỈ ĐỌC phía HSBT/BTS (28/11/2026) — NỘI BỘ

> **NỘI BỘ — KHÔNG đưa lên Drive/email/Git** (chứa cấu trúc cấu hình Haosen + tên file DBC VinFast). BarCode pack đã che. KHÔNG ghi giá trị mật khẩu.
> Tất cả là ĐỌC file local (không chạm tủ, không chạy Ghidra, HSBT giữ Running). Nguồn: `D:\HAOSEN\HSBT\HSBT\...`, `D:\test\...`.

## 1. A9 clone CÓ từng dính E52 không? — KHÔNG
- Quét toàn log HSBT (AppLog 2025–2026) tìm `工步启动超时 / 启动超时 / E52 / 168`: **không có**. Các "hit" chỉ là **lỗi kết nối mạng** (`设备连接失败` tới 192.168.1.10/.20) và housekeeping `HISDATAPATH INSERT`. 
- ⇒ Khớp A2: A9 luôn chạy có pack/đồ gá nên **chưa từng sinh E52**. (Ghi chú: lịch sử có 2 IP tủ — **192.168.1.10** (cũ, tới ~2026-04) rồi **192.168.1.20** (hiện tại); cùng "Unit 20".)

## 2. Lệnh Start thật (0301) — FACT (giải mã GBK, log 2026-08-13)
```
0301[{"MasterIp":"192.168.1.50","Addr":"192.168.1.20","Chanel":"1","StepFilePath":"D:\test\test.flow",
      "StartStep":1,"BarCode":"BAT69011010AA…(đã che)","GlobalCondition":null, …}]
→ phản hồi: {"Cmd":"0301","IsOK":true,"message":"Start success!"}
```
- Start bình thường **mang BarCode pack** (quét mã pin) + đường dẫn **file flow** (quy trình) + StartStep. ⇒ luồng chuẩn **kỳ vọng có pack được quét mã**.

## 3. Cơ chế nạp DBC xuống kênh lúc Start — FACT (log 2026-08-25)
> "设备192.168.1.20通道4，通道CAN的DBC项和工艺文件CAN[1]DBC项不一致，是否继续，继续则会将工艺文件DBC项覆盖所选启动通道的DBC项"

Dịch: kênh 4 — **DBC của kênh KHÁC với DBC trong file quy trình (CAN[1])**; nếu tiếp tục, HSBT **ghi đè DBC của file quy trình xuống kênh** (qua 0x0105/0x0106). ⇒ **DBC được (tái) nạp theo flow mỗi lần Start**; đây là nơi "D-register/DBC version" của kênh được set.

## 4. Cơ sở dữ liệu DBC & điều kiện BMS — FACT
- **DBCMapTable.db** (SQLite 974KB): bảng `DBCSignals` đầy đủ (message_id, signal_name, start_bit, factor, timing **QBR_/DBR_** = CAN‑FD arbitration+data bitrate). DBC gốc: **`FY2025_CANCMX_D3.1_BMS_PT_2024_07_22.dbc`**, `-8V8T.dbc`. Tín hiệu BMS: `BMS_Cell_T` (nhiệt cell N36–N87…), `BGW_300h APP/BGW MindisChrgSOCReq` (yêu cầu SOC). ⇒ đúng BMS pack VF3.
- **D:\test\**: `01-VF3_Power_CAN_Matrix_v4.1.1.1.dbc` (397KB), `19_BA_CAN_Matrix_V11.2.1.dbc`, `test.flow` (SQLite: STEP có cột **BMSADVANCEDSET, DBCSIGNAL, OTHERADVANCEDSET**; CHANNEL có **BATBARCODE**), 1 file `.asc` CAN trace 5.4MB.
- **BtsdaConfig.db** chứa key điều kiện BMS: **`BMSSTARTVOLTAGES`, `BMSSTARTTEMPS`, `BMSENDVOLTAGES`, `BMSENDTEMPS`, `DBC data items`** + cấu hình làm mát pack. ⇒ **điều kiện Start/End lấy từ dữ liệu BMS pack** (áp/nhiệt do BMS báo).
- `SystemEnvConfig.ini [BMSCFG]`: Un/Uf/Tn/Tf/Pn/Pf = 20 (dải cảnh báo BMS).
- Tiền-Start (từ R01): `StartCheckRelayDev=1`, `updateBmsAndDbc=1`, `BmsDataLastOn=1`.

## 5. Ý nghĩa cho E52 (củng cố R01.3)
- Điều kiện vào bước gồm **áp/nhiệt pack lấy từ BMS** (`BMSSTARTVOLTAGES/TEMPS`) + DBC online. **Không pack → không có khung BMS trên FDCAN → các điều kiện BMS này không đánh giá được → cổng Start trượt → bit 51.** Đây là **cơ chế chung** (không phụ thuộc khác biệt phần cứng), khớp giả thuyết #1 R01.3.
- Để **start không pack** (B4N) thực sự chạy: step trong flow phải **tắt kiểm tra BMS** (cột `BMSADVANCEDSET` trong STEP của `.flow`) — cần xác nhận editor flow (WorkBuildEdit) có tùy chọn "no‑BMS/aging" không, hoặc hỏi Haosen/Sinexcel. Đây là **hướng fix đáng kiểm** trên OP1.

## 6. Ghi chú bảo mật (chỉ vị trí, KHÔNG giá trị)
- `config\SqlParam.ini`: credential SQL Server — account **sc3**, DB **DeSayDB**, server **10.10.1.46**. **Không ghi mật khẩu.** Nhánh này đang **tắt** (`type=0`), HisData thực chạy trên **MySQL** (`mysqlConfig.ini enable=1`).
- BarCode pack trong log Start = mã pin VinFast → giữ nội bộ, đã che trong tài liệu.

## 7. Việc đọc tiếp có thể làm (khi cần)
- Trích STEP.BMSADVANCEDSET / DBCSIGNAL từ `test.flow` để biết flow hiện có bật kiểm tra BMS không.
- Đọc `RunTimeDataBase.db`, `UdsMonitor.db` (runtime/UDS) nếu cần.
- Parse `.asc` CAN trace 2026‑04‑01 để xem khung BMS thật lúc có pack (đối chiếu DBC).
