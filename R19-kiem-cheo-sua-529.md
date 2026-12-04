# Kiểm chéo R19 — sửa lỗi lệnh 529 (0x0211)

> NỘI BỘ Red-Blue — không commit. Lập 03/12/2026 bởi Claude Code.
> Kiểm từ file THẬT `D:\A9 Charger - Khảo Sát\decompiled\haosen\BTS.cs` (đọc trực tiếp, không chạy Haosen).
> Lưu ý: TASK-deepseek-R20.md (§0) ĐÃ nêu đúng lỗi này — note này là xác nhận chéo độc lập + chốt các FACT khác của R19.

## ❌ LỖI R19 §1.2 (dòng 1) + §1.3 — lệnh 529 (0x0211 `SendAdvStepInfoCmd`)

**R19 ghi:** 529 gửi khi `info.GlobalMatrix ≠ "" && list8.Count > 0` ⇒ kết luận **529 ❌ KHÔNG gửi** (vì `GlobelMatrix=""`) ⇒ chuỗi tối thiểu `280 → 514 → 769`.

**THỰC TẾ — `BTS.cs:199831-199836`:**
```
Log.Write("??????????");
SendAdvStepInfoCmd sendAdvStepInfoCmd = new SendAdvStepInfoCmd();
sendAdvStepInfoCmd.stepInfo = advStepInfoStt;
sendAdvStepInfoCmd.cmd = 529;
CmdReturn cmdReturn = dInfo.SendCmd(sendAdvStepInfoCmd, 60000);   // GỬI KHÔNG ĐIỀU KIỆN, mỗi kênh
```
- Khối `if (!string.IsNullOrEmpty(info.GlobalMatrix))` (`:199811-199829`) **chỉ** quyết định có nối bảng GlobalMatrix (`list8`) vào `list` hay không — `list` này feed cho lệnh **518** phía sau. **KHÔNG** gate lệnh 529.
- R19 gán nhầm điều kiện của `list8`/GlobalMatrix thành điều kiện của 529.
- `bProID` (b) đọc từ realtime buffer của tủ (`:199770`) + cặp `if (b != 6 && b < 12){…flag2=true} else if (flag2){…flag2=false}` chỉ chọn BIẾN THỂ struct (`changeThrid` true/false), **529 vẫn luôn gửi** sau khối đó. Lối duy nhất không gửi = `dInfo == null` (lỗi, `continue`).

**⇒ Chuỗi Start VF3 tối thiểu ĐÚNG (test.flow):**
`529 (0x0211) → [518 (0x0206) nếu list.Count>0] → 280 (0x0118) → 514 (0x0202) → 769 (0x0301)`

**Hệ quả cho RB:** KHÔNG được bỏ 0x0211 khỏi chuỗi start. `StartOrchestrator`/`SxWrite` của RB phải có lệnh 0x0211 `SendAdvStepInfoCmd` (payload `AdvStepInfoStt`) gửi TRƯỚC 0x0202 — hiện RB chưa hiện thực 0x0211 (bố cục byte còn chờ R20 §2.1).

## ✅ Các FACT R19 đã kiểm — ĐÚNG
| R19 | Kiểm trên BTS.cs | Kết quả |
|---|---|---|
| Nhánh `StartAction` `:199078`; gọi SendCmdAdv `:199440`; overload 7 tham số `:199599` | khớp từng dòng | ✅ |
| Đầu hàm `dbcflag=GLOBELPARAM≠""`; `StepAdvInfoToStruct(info,dbcflag,1,…)` tham số 3 = 1 | `:199604, :199612` | ✅ |
| 514 (0x0202) `SendStepDataCmd` gửi "luôn" | `:200070` (không điều kiện trong vòng kênh) | ✅ |
| 280 (0x0118) gated `list2(DBCSignals).Count>0` | `:200011` | ✅ |
| §2.3 0x0301 `StartCmd`: cmd=769, chMap, chNumber, StepGuid[40], hisPath[40]=UTF8(text3), stepId=scmd.stepnum, timeout 30000 | `:200269-200278` | ✅ từng trường |

## Nợ R19 tự ghi CHƯA LÀM (không có FACT sai, chỉ là nợ → đã chuyển R20)
§1.4 SocketConfig deserialize · §1.5 StartProcess 6 điều kiện · §2.1/2.2 pack 0x0211/0x0202 · §2.5 0x0201 · §3 hồ sơ BMS + R15 D01/D02/D03. Q1 (518 có gửi không với test.flow — `MatrixLimitDataToStruct>0`?) vẫn mở.

## Chốt
R19 có **1 FACT sai** (529) — đã được R20 §0 sửa đúng. Các FACT còn lại chính xác. Không sửa code RB trong lượt kiểm này (chỉ đọc).
