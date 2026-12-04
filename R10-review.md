# R10 — REVIEW RB `cabinet-host` (kèm đối chiếu khung thật R09)

> NỘI BỘ Red-Blue. Lập 03/12/2026. Chỉ ĐỌC code RB; lỗi ghi ở đây, Claude Code sửa.
> Đã chạy `rb-cabinet-host.exe --selftest` (bản build sẵn `bin\Release\net8.0`) → **== PASS ==**. Không chạy `--rig-*`/`--canet-listen` (chạm phần cứng).
> Bằng chứng Haosen: `NetConnectHelper.cs`/`SqliteDataServer.cs`/`BTS.cs` + **khung thật `D:\SystemPlatform\CanDebug\*.log`** (R09).

## A. Đúng/sai so với Haosen (quan trọng nhất)

| # | Mức | File:dòng | Hiện trạng | Đúng phải là | Bằng chứng | FACT/INF |
|---|---|---|---|---|---|---|
| A1 | ✅ OK | `StartOrchestrator.cs:89-158` | crash→BMS+→1,5s→KL15→HVIL/Sys_STS→0x217→R1→C1→HvReq→HV→C1 mở→OCV→0x0201/0202→FileStart | khớp scheme VF3 16 bước (thứ tự đúng) | MongoDB `Scheme 69cc8a6e…` | FACT (khớp thứ tự) |
| A1b | Gợi ý | `StartOrchestrator.cs:108-117` | đọc `InsulationKohm` 1 lần | VF3 bước 6 đọc **2 lần** (trước/sau 0x217 On) + check HVOnOff/Sys_STS | scheme bước 6 | INF |
| A1c | Gợi ý | `StartOrchestrator.cs:135` | HV On theo `HvSts≥2` rồi mở C1 | VF3 bước 8 chờ thêm **HVLinkVol** rồi mới mở C1 | scheme bước 8 | INF |
| A2a | **Nên sửa** | `StartOrchestrator.cs:209` | `_pump.Reset()` ngay khi mở KL15 (StopHvOff) | VF3 giữ cycle-message **tới bước 15** (sau khi cắt BMS+ mới StopCycleMessage) | scheme bước 15 | INF (Haosen không có log Stop) |
| A2b | ✅ OK | `StartOrchestrator.cs:216` | tắt crash-PWM cùng lúc cắt BMS+ (StopKl15Off) | VF3 bước 15 Output off cùng lúc BMS+ off | scheme bước 15 | INF |
| A3 | ✅ OK | `SxWrite.cs:173-207` | bodyLen bước 1 = **117** | đúng (1+24+16·3+35+9 = 117) | agent-12 §6 / `NetConnectHelper.cs:21381` | FACT |
| A3b | ✅ OK | `SxWrite.cs:150-154` | `StepParamOf` → type=0, radio=1.0 | đúng (bước thường type=0) | `SqliteDataServer.cs:47244` | FACT |
| A3c | ✅ OK | `SxWrite.cs:166` | SOC cutType = `SignalKey` (135173) | đúng (không phải 71) | `SqliteDataServer.cs:48167` | FACT |
| A3d | ✅ OK | `SxWrite.cs:199` | SOC optType = 0x13/0x14 | đúng (`cmp`+logic<<4) | `:48200` | FACT |
| A3e | **CHẶN** | `SxWrite.cs:58` | `FileStart` payload = **88 + 2N** | phải **86 + 2N** (StartCmdData=86: guid40+stepId4+hisPath40+chNum2; rồi chMap) — RB dư 2 byte 0 ở cuối | agent-12 §6; `NetConnectHelper.cs:21381-21511` | FACT |
| A4 | INF | `HwDrivers.cs:32-51` | `ZlgCanet13`: info=`(ext?0x80:0)\|dlc`, ID **BIG-endian** | cần capture TCP thật để chốt info/byte-order | chưa có byte TCP (log CanDebug = khung logic) | INF |
| A5 | **CHẶN** | `BmsSim.cs:34,59` | **1 biến `Rolling` chung**, tăng mỗi Encode | **mỗi ID 1 bộ đếm RC riêng** (0..15) | CanDebug 33.382 khung: 0x085/0x342… mỗi ID sequence riêng | FACT |

## B. Lỗi đã biết (đừng báo lại) — nay đã đúng
| Mục | Trạng thái |
|---|---|
| FileStart 0x0301 (start mới) | ✅ đúng (R11 §1.1) |
| `StepParamOf` type 8/7/4 | ✅ đã sửa → type=0 |
| SOC cutType 0x00040001/71 | ✅ đã sửa → SignalKey (135173) |
| Drycontact 0x050B | ✅ đúng `chNumber+chMap+id(i16)+action(i32)` |
| Barcode 0x0401 | ✅ đúng 132B (chNumber2+chId2+barcode128) |
| CRC8 J1850 xorout | ✅ đúng — **khớp 100% 33.382 khung thật** |

## C. An toàn

| # | Mức | File:dòng | Hiện trạng | Đúng phải là | Bằng chứng | FACT/INF |
|---|---|---|---|---|---|---|
| C1 | **Nên sửa** | `StartOrchestrator.cs:99,101,121,127,137` | `_pci.SetLine(...)` (DO) gọi trực tiếp, chỉ gate `_g.WriteAllowed()` **đầu mỗi `Advance`** | nếu E-STOP trip giữa check và SetLine → DO vẫn đóng. Nên `Pci1734Do.SetLine` tự kiểm guard (hoặc check trước từng line) | — | FACT (logic) |
| C2 | **Nên sửa** | `Console.cs:157-160` | `/api/devices` **TCP connect CANET .5/.6:4001/4003 + `*IDN?` Victor** | CANET chỉ nhận 1 client/cổng → **probe có thể đứt link CAN đang chạy**; `*IDN?` là lệnh GHI. Nên tắt probe khi có phiên phần cứng | ZLG CANET 1-client | INF |
| C3 | ✅ OK | `StartOrchestrator.cs:166-171` | `Abort` tắt DO 4 bit trực tiếp (bypass guard) | OFF luôn an toàn | — | FACT |
| C4 | Gợi ý | `Console.cs:58-61` (WMS `CabinetExecutor.Stop`) | dùng `Stop()` cắt ngay | nên `BeginStop()` để ramp-down (0x0302 + chờ HV tắt) | scheme bước 12-15 | INF |

## D. Thiếu so với Haosen (chức năng + UI)
| # | Mức | Hiện trạng | Thiếu | Bằng chứng |
|---|---|---|---|---|
| D1 | Nên sửa | Console 7 trang | **Không hiển thị/lịch sử alarm** (tủ có 65-slot DC/AC/MD) | `CommonLib.cs:19810-19879` |
| D2 | Gợi ý | — | **UI map DBC tín hiệu** (0x0105/0x0106/0x0118 + bảng `DBCSignals`) | `NetConnectHelper.cs:5181` |
| D3 | Gợi ý | Console "mô phỏng" | **Điều khiển Start/Stop phần cứng từ UI** (cố ý chưa làm — đúng an toàn) | `Console.cs:236` |
| D4 | Nên sửa | — | **Bảng trạng thái phần mềm** tự đánh giá; dòng "Kênh mô phỏng" đúng, nhưng thiếu mục **alarm + DBC map** | `Console.cs:230-237` |

## E. Chất lượng code
| # | Mức | File:dòng | Vấn đề | Gợi ý |
|---|---|---|---|---|
| E1 | Gợi ý | `Console.cs:151-152` | `ConnectAsync().Wait(ms)` sync-over-async | dùng `Task.WhenAny` + timeout |
| E2 | Gợi ý | `Console.cs:135-138` | CSV `Split(',')` rồi join `f[2..n-5]` | OK với tên bước có dấu phẩy; nhưng nếu **số cột đổi** (thêm cột) sẽ lệch — nên parse theo header |
| E3 | Gợi ý | `Console.cs:189-200` | `catch {}` nuốt lỗi request | log lỗi mức debug |
| E4 | ✅ OK | `HwDrivers.cs:70+` | `CanetTcp : IDisposable` (using) | — |

## F. Kết luận ưu tiên sửa
1. **A3e — FileStart dư 2 byte** (88→86) — [Chặn]
2. **A5 — BmsSim RC riêng từng ID** — [Chặn]
3. **A4 — StepInfo 384 vs 320** — [Chặn, cần rig]
4. **A2a — BeginStop dừng bơm sớm 1 bước** — [Nên sửa]
5. **C1 — DO gate từng line**; **C2 — tắt probe CANET khi chạy** — [Nên sửa]
6. **D1 — alarm UI**; **C4 — BeginStop cho WMS** — [Gợi ý]
