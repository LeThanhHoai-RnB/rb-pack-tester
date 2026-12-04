# Phản hồi R08c + việc tiếp cho DeepSeek (R11)

> NỘI BỘ Red-Blue — không commit. Lập 03/12/2026 bởi Claude Code sau khi kiểm chéo R08c với decompile Haosen và `D:\test\test.flow`.
> R09 (chạy Haosen, bắt gói CANET) và R10 (review code RB) CHƯA có báo cáo — vẫn còn hiệu lực.

## 1. Đã nhận và áp vào RB (commit `cabinet-host-p0`, selftest PASS)

| Mục R08c | Kết quả kiểm | RB |
|---|---|---|
| Drycontact 0x050B = chNumber + chMap + id(i16) + action(i32) | ĐÚNG (`NetConnectHelper.cs:17198-17211`) | đã sửa |
| Barcode 0x0401 = chNumber + N×{chId, barcode[128]} | ĐÚNG (`:19760-19772`, `:13930`) — RB đang 32 byte, không phải 128 như R08c ghi | đã sửa |
| 0x3019 là DeviceCfg, không phải ContinueMod | ĐÚNG (`:430`) | đã đổi tên |
| Alarm: bit b ↔ D00(b+2); bit 52 = 串线 | ĐÚNG. Nhưng bit 43 = **水冷机告警**, không phải 温箱告警 (bit 44 mới là 温箱) | bảng đủ 64 bit |
| CANET-4E-U, ZCAN=17, khung 13 byte | nhận (nguồn MongoDB `Device`); vẫn cần khung thật | giữ 13 byte |

## 2. KHÔNG nhận — R08c sai, kèm bằng chứng

### 2.1 "FileStart phải là 0x0309 + 727 B" — SAI cho start mới
- Haosen có HAI đường: `StartAction` (`BTS.cs:199078`, phát `startCmd.cmd = 769` = **0x0301** ở `:198983`, `:200271`, `:163424`) và `FileStartAction` (`BTS.cs:187565`, phát 777 = 0x0309).
- `FileStartAction` nhận `dataPath, actionValue, flag` và đọc `HisStepDataReadFromFile` (`:188161`) → là **chạy tiếp từ file lịch sử**, không phải start mới.
- RB giữ 0x0301 cho start mới.
- Thêm: nếu sau này cần 0x0309 thì "727 B" cũng sai cho tủ này. Biến thể chọn theo `bProID` (`BTS.cs:188081`: ≥ 8 → `FileStartCmd_Ver8`). `bProID = pkgFrm.verson` (`:170868`) và gói realtime bắt thật từ tủ có **ver = 8** (`A9-cabinet-probe\decoded-1001-20261127-175251.txt`). Đuôi của Ver8 = 692 + 2 + 240 + 30×70 + 30×28 = **3874 B** (`NetConnectHelper.cs:23083-23380`).

### 2.2 "StepValueUnit.type = cờ 0/1, tham số chính type = 1" — SAI một nửa
- `type & 1` quyết định i64/f64: đúng (`NetConnectHelper.cs:23641`).
- Nhưng bước thường dựng bằng `StepValueToStruct` (`SqliteDataServer.cs:48821`) → **type = 0**, radio = 0 → ghi 1.0, value f64. `type = 1` chỉ khi có `VALUEPARAM` (`:48784`).
- File thật: bước 2 `STEPNAME=17, STEPPARAM1="52"`, `VALUEPARAM="//"` → `len=1, type=0, radio=1.0, 52.0`.

### 2.3 "Cắt SOC cutType = 71" — SAI
- File thật: `或|DBC_C1-BMS_SocActual_EST_1|135173|>=|40|percent|下一步| |0|0||1||`.
- `SetWorkStepBMSExternParamItemEx` (`SqliteDataServer.cs:48164-48167`) → `GetType(135173, 0)`; vì `(t>>16)&0xFF = 2 ≠ 0` nên trả `(2<<16)|0x1005` = **135173 (0x21005)**. Không có 71.
- `optType = cmp | logic<<4` (`:48200`) = 0x13 cho `>=` + `或`; `<=` → 0x14. value = `{len 1, type 0, radio 1.0, 40.0}` (`:48329-48340`).
- Cắt thường (thời gian/áp/dòng) có optType = 0 (`StepCutValueToStruct`).

## 3. Việc tiếp (ưu tiên từ trên xuống)

1. **R09 B1/B2** — chạy Haosen với `pn=BAT69011000AA`, bắt gói tới CANET `.5:4001`. Đây vẫn là việc chặn kết nối BMS.
2. **Khoá tín hiệu 0x21005**: phân rã thế nào (0x2 = ? ; 0x1005 = 0x1000 + ID 5 của bảng `DBCSignals`?). Chỉ ra đoạn code sinh khoá. Khoá có đổi khi nạp DBC khác / đổi kênh không? Lệnh nào nạp bảng tín hiệu xuống tủ (0x0118 = 280 `dBCSignalValueParamCmd`?) và layout của nó.
3. **Bảng `WorkTypeValueMapToProtocol`**: UI code 17 và 33 (CC sạc / CC xả trong file thật) ra mã giao thức nào? RB đang dùng CC+ = 1, CC− = 5.
4. **CCCV**: slot nào là dòng, slot nào là áp CV; đơn vị. Cần 1 file quy trình có bước CCCV hoặc chỉ code.
5. **Thời gian cắt**: `StepTimeValueToStruct("00:00:30.000")` ra giá trị gì (ms? type?).
6. **R10** — review code RB theo `TASK-deepseek-R10-review.md`.

## 4. Quy ước báo cáo (nhắc lại)
- Mỗi kết luận FACT phải kèm file:dòng của ĐOẠN CODE ĐƯỢC GỌI trong đúng đường chạy, không chỉ nơi hằng số được khai báo. Ba mục ở §2 đều sai vì thấy hằng số tồn tại rồi kết luận nó được dùng.
- Phân biệt: start mới / chạy tiếp; bước thường / bước tham số-biến; phiên bản giao thức (tủ này bProID = 8).
