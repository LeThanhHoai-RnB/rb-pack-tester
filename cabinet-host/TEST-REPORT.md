# rb-cabinet-host — BÁO CÁO CHẠY TEST (cập nhật 2026-12-02)

> Test phần mềm RB thay Haosen. .NET 8, Windows. Gồm: offline (mock + đối chiếu capture) · **ĐỌC trực tiếp tủ A9 thật** (192.168.1.20) · **bring-up driver phần cứng thật** (PCI-1734).
> Nhánh `cabinet-host-p0` (PR #2). ⚠️ Lệnh GHI/năng lượng (Start/relay/wake) chỉ mock + chờ **rig OP1 có E-STOP**.

## 1. BUILD — ĐẠT (4 cấu hình + 2 cờ phần cứng)
| Cấu hình | Lệnh | Kết quả |
|---|---|---|
| Default (zero-dependency) | `dotnet build -c Release` | **0 warning, 0 error** |
| Serial (COM5 E-STOP / COM6 DWST5) | `-p:RbSerial=true` | 0 error |
| Backend SQLite | `-p:RbSqlite=true` | 0 error |
| Render GB2312 | `-p:RbCodepages=true` | 0 error |
| **Driver PCI-1734 (DAQNavi)** | `-p:RbDaqnavi=true` | **0 error** (Automation.BDaq resolve + copy-local) |
| Rig đầy đủ | `-p:RbDaqnavi=true -p:RbSerial=true` | 0 error |

## 2. UNIT TEST — ĐẠT (**166/166 check**)
`dotnet run -c Release -- --selftest -v` → **== PASS ==**. Phủ: frame codec, realtime ghép mảnh, 0x3011/3014/3101/3102 decode,
DBC Intel/Motorola, **CRC-8/SAE-J1850 xorout** (khớp 14/14 frame thật), SafetyGuard fail-safe, device I/O, CANET, DBC engine,
flow engine + cutoff, HisData, **orchestrator Start/Stop(0x0302)/ABORT**, **lệnh kênh 0x0303-0x0310**, **WMS executor + Ctl**,
**cổng cách điện thật**, **barcode 0x0401**, **đèn tháp**, **cutoff Energy/Power/−ΔV/DCIR**, **step Pulse/DCIR/PackCCCV/CPCV**,
**thiết bị phụ (InsulationMeter/Chamber) + LiveFeedback**, **song song kênh (Parallel)**, 0x0201/0x0202 encoder, auth PBKDF2,
license RSA, audit, router/PASS-FAIL/dynamic-pack, T&C, stats/alerts/anomaly, interlock/scheduler/recipe, report/diff/crc, Gb2312.

## 3. ĐỌC TRÊN TỦ A9 THẬT — ĐẠT (192.168.1.20, read-only)
| Đường | Cổng | Kết quả |
|---|---|---|
| DevGdb | TCP 10004 | 0x3020 version live (BG M107, DBC _0_0_0_0); 0x3101=937 / 0x3102=1000 bản ghi (ghép mảnh) ✓ |
| Realtime | UDP 10000 | 0x1001/1002/1004 live; CH1–4 Disconnect; 0x1004 = KHÔNG pack ✓ |
| CAN gateway | TCP 4001-4004 | CANET .5 mở cả 4 kênh ✓ |
| Chẩn đoán idle | `--gdbprobe` | 0x3011/3013/3014 count=0 khi tủ trống (không phải lỗi decoder) ✓ |

## 4. P0 — BỔ SUNG LÕI (đối chiếu Haosen, clean-room)
| Tính năng | Verify |
|---|---|
| Lệnh điều khiển kênh **0x0303 Pause/0x0304 Continue/0x0305 Jump/0x0306 Reset/0x030D MarkComplete/0x0310 ClearFault** | ChannelControl phát đủ qua guard; WMS `POST /api/run/{op}` ✓ |
| **Cổng cách điện thật** (≥50kΩ VinFast) | OrchestLiveFeedback: 30kΩ < 50 → Error (hết "giả định ĐẠT") ✓ |
| **Barcode 0x0401** | gửi trước FileStart khi có BarCode ✓ |
| Đèn tháp/còi (DO4-7) | SetTower set đúng ✓ |

## 5. P1 — NÂNG CAO (đối chiếu Haosen, mã wire đánh dấu CHƯA CHỐT)
| Tính năng | Verify |
|---|---|
| Cutoff **Energy / Power / −ΔV / DCIR** | logic FlowRunner + Met() ✓ |
| Step **Pulse / DCIR / Pack CC-CV / CP-CV** | Setpoint + encode 0x0202 (mã CHƯA CHỐT) ✓ |
| **Thiết bị phụ**: InsulationMeter (mock + Modbus), ThermalChamber | parse holding→75kΩ; LiveFeedback nuôi cổng cách điện ✓ |
| **Song song kênh** (Parallel) | gộp N kênh, chia dòng, validate, UnParallel ✓ |

## 6. BRING-UP DRIVER PHẦN CỨNG THẬT (PCI-1734)
- SDK DAQNavi + card PCI-1734 **có sẵn** trên máy; build RbDaqnavi resolve `Automation.BDaq` (copy-local v1.0.1.0).
- **`--rig-io`**: mở card thật → `PCI-1734,BID#0`, 32 DO, AllZero (OFF). Chạy OK **sau khi đóng `SystemPlatform.exe`** (nó giữ độc quyền card).
- **`--rig-wake`** (BMS+/KL15, có E-STOP gate COM5) + **`--estop-check`** (chẩn đoán giao thức E-STOP) — sẵn sàng cho OP1.

## 7. CHƯA TEST ĐƯỢC (cần OP1 / pack / schema)
- **Đánh thức BMS + mọi lệnh GHI/relay**: trên clone **không có mô-đun serial đọc E-STOP** (COM5-8 không thiết bị trả lời) → SafetyGuard fail-safe, **KHÔNG energize**. Phải chạy trên **rig OP1 có E-STOP đấu dây**. (Không bỏ qua E-STOP.)
- Byte-layout 0x0202 cắt-SOC / 0x0206/0x0207 / mã stepname/cutoff mới / payload lệnh kênh → **CHƯA CHỐT**, giao DeepSeek **R07**.
- VinFast **WMS-2** (`vinfast2/api`) → chờ schema MES. `Instructions.ins` / 0x1004 với pack / dump M114 → rig/tủ.

## KẾT LUẬN
Offline **chạy đúng toàn bộ** (6 cấu hình build, **166 unit test**, mọi demo/server). **Đọc tủ A9 thật khớp 100%** (3 đường truyền).
Lớp **điều khiển + P0/P1** (Start/Stop/lệnh kênh/cách điện/cutoff & step nâng cao/thiết bị phụ/song song) test mock đầy đủ.
Driver PCI-1734 thật **mở + lái được** (sau khi giải phóng card). Còn lại: **lệnh GHI + đánh thức BMS cần rig OP1 có E-STOP**; các mã CHƯA CHỐT chờ DeepSeek/capture.
