# Việc giao DeepSeek — R21: chốt byte-exact + cách đối chiếu để CHẠY TEST THẬT 1 lần Start VF3 trên tủ

> NỘI BỘ Red-Blue — không commit. Lập 03/12/2026 bởi Claude Code.
> Code RB: nhánh `cabinet-host-p0`. DeepSeek KHÔNG chạy phần cứng, KHÔNG chạy Haosen; MongoDB chỉ ĐỌC.
> Mục tiêu lượt này: đủ dữ liệu để RB phát **một lần Start VF3 thật** (test.flow) lên tủ và đối chiếu được từng khung với Haosen. Không nạp FW tủ. Mọi lệnh GHI của RB đi qua SafetyGuard + E-STOP.
> Không chép mật khẩu/khoá/chuỗi kết nối vào báo cáo — chỉ "có"/"không có".

## 0. Những gì ĐÃ CHỐT (Claude đã kiểm chéo tới code gốc — dùng lại, không làm lại)

**Chuỗi Start VF3 (nhánh `StartAction`, `SendCmdAdv` overload `BTS.cs:199599`)** — thứ tự thật với `test.flow`:
```
0x0211 (529)  luôn gửi          — SendAdvStepInfoCmd   (BTS.cs:199836, pack NetConnectHelper.cs:23962)
0x0206 (518)  KHÔNG gửi         — OTHERADVANCEDSET rỗng → MatrixLimitDataToStruct = 0
0x0118 (280)  gửi (DBCSignals 8)— DBCSignalValueParamCmd (BTS.cs:200011, pack :5184)
0x0202 (514)  luôn gửi          — SendStepDataCmd      (BTS.cs:200070, class :9528, struct StepUnit :9491)
0x0301 (769)  luôn gửi          — StartCmd             (BTS.cs:200278; layout đã chốt D02)
```
**SignalKey (cutType của cutoff SOC trong 0x0202)** — FACT, `WorkBuildEdit.cs:9646`:
`cutType = ((ver==0?2:1)<<16) | ((canaddr&0xF)<<12) | DBCSignals.id`; VF3 SocActual_EST = **135173 (0x21005)**; `GetType(135173,0)` trả nguyên vẹn (`SqliteDataServer.cs:47991`). optType sạc=0x13 (≥), xả=0x14 (≤); jumpTpye=0 (下一步); value 40/38 (%).
**test.flow**: 6 bước STEPNAME 1/17/1/33/1/255; bước 2 (CC 52A) & 4 (CCD 52A) có cutoff SOC; DBCSignals 8 dòng (id5=SocActual_EST msg 0x215); CONSTPARAMS/VALUEPARAMS=" "; GLOBELPARAM≠"", GlobelMatrix/InitModelParam="".

## 1. Ưu tiên 1 — BYTE-EXACT 3 lệnh RB phải phát (0x0211, 0x0118, 0x0202)

Với MỖI lệnh: (a) file:dòng hàm pack + hàm dựng struct; (b) bảng `offset·trường·kiểu·kích thước·nguồn`; (c) tổng kích thước = phép cộng ghi rõ; (d) **dump hex đầy đủ payload dựng từ `test.flow`**, chú thích từng trường. Script Python (`sqlite3`+`struct`, bỏ 16 byte đầu) để trong `_r21\`; Claude chạy lại và so. GUID ngẫu nhiên → dùng `00…` và ghi rõ.

1. **0x0211** (nợ R20 Q1/Q2/Q3): đọc tiếp `packAdv` `NetConnectHelper.cs:23962-24045` + 3 struct `StepInfoProtetItem/RecordItem/AdvancedItem`; `StepAdvInfoToStruct` `SqliteDataServer.cs:50963` (từng phép gán, `version` lấy từ bảng `VERSION` của file hay `SysVersion`); `TripartiteEquipmentProCmd` là lệnh gì, đường 199599 có gửi không (đếm ngoặc `:199612-199830`).
2. **0x0118** (nợ R20 Q4): `DBCSianalDataToStruct` `SqliteDataServer.cs:50840` — lấy phần tử từ CỘT nào của `STEP` (BMSADVANCEDSET/DBCSIGNAL?) hay từ bảng `DBCSignals`; bao nhiêu phần tử với test.flow; `iDataType` có =2 (f64) không (quyết định 22B hay 26B/phần tử). Dump 8 phần tử.
3. **0x0202** (nợ R20 Q5): `StepDataToStruct` `:50276` + pack body `NetConnectHelper.cs:23620-23824`; `StepUnit` đầy đủ (chốt số 320 vs 384 ở D02); với 6 bước test.flow: STEPNAME 1/17/33/255 mã hoá thành gì, STEPPARAM1=52 vào trường nào (đơn vị/hệ số), cutoff SOC `{cutType=135173, optType=0x13/0x14, jumpTpye=0, value=40/38}` nằm ở offset nào trong `StepUnit.condionts`. Dump hex bước 1 (nghỉ) + bước 2 (sạc 52A) đầy đủ; 4 bước còn lại ghi khác ở offset nào.

## 2. Ưu tiên 2 — ĐỐI CHIẾU để lần chạy thật AN TOÀN (go/no-go)

Để lần Start thật đầu tiên không phát khung sai lên tủ, cần bằng chứng khung RB == khung Haosen TRƯỚC khi energize:
1. **Nguồn tham chiếu khung thật**: trong MongoDB TestDB (25 phiên OP1, chỉ ĐỌC) hoặc `D:\SystemPlatform\CanDebug` / log `.asc` — có phiên nào chứa đúng chuỗi TCP 10020 lúc Start (0x0211/0x0118/0x0202/0x0301) không? Nếu có: trích payload hex từng lệnh của MỘT phiên VF3 test.flow (bỏ CRC/RC nếu là CAN). Nếu KHÔNG có capture TCP-start: ghi "không có", và nêu nguồn thay thế (bắt gói lúc chạy Haosen — việc của vận hành, không phải DeepSeek).
2. **Bảng so khớp**: offset-by-offset, payload RB (mục §1 dump) vs payload Haosen thật. Khác ở đâu → đánh dấu, truy nguyên. Đây là cổng GO/NO-GO: chỉ GO khi 0x0211/0x0118/0x0202/0x0301 khớp byte (trừ GUID/hisPath/thời gian).
3. **Cấu hình máy chủ** (nợ R19 §1.4): `SocketConfig` (`IsStart`, `WindowSeverStart`, `Ip`, cổng 10020) nạp từ file nào (`BAT.Framework.Config.SystemPara` — nơi deserialize, file:dòng) + giá trị thật trên máy HSBT. RB cần biết tủ nghe ở IP/cổng nào để kết nối.

## 3. Ưu tiên 3 — nợ cũ (làm sau §1, §2)
0x0201 (`.cmd=513`, `BTS.cs:195987`); 6 điều kiện `StartProcess(SxChargeScheme)` (`Communication:4094-4160`) + câu lỗi `ChargeMethod.StartProcess` (`:3990-4050`); hồ sơ BMS (R17 §2); D01/D02/D03.

## 4. Báo cáo `R21-bao-cao.md`
Thứ tự §1 → §2 → §3. Quy tắc: mỗi FACT một file:dòng tự `sed -n` ra đúng nội dung; điều kiện bao quanh xác định bằng **đếm ngoặc `{}`**, không lấy `if` gần nhất; kích thước = phép cộng ghi rõ, khớp độ dài dump hex; trường chưa rõ nguồn ghi "CHƯA BIẾT" đúng hàng; mục chưa làm ghi "CHƯA LÀM" đầu mục. Dump hex của §1 là sản phẩm bắt buộc — báo cáo không nhận nếu §1.(d) thiếu.

---
### Ghi chú an toàn cho phía RB (không phải việc DeepSeek — để DeepSeek biết ngữ cảnh)
Lần chạy thật trên tủ do RB + vận hành thực hiện, CHỈ sau khi §2 GO: mọi lệnh GHI qua `SafetyGuard` + E-STOP COM5; bắt đầu bằng `--rig-wake` (chỉ BMS+/KL15, không HV) để xác nhận BMS online; chỉ energize HV/contactor sau khi khung đã khớp byte và cách điện ≥50kΩ. Không nạp FW tủ.
