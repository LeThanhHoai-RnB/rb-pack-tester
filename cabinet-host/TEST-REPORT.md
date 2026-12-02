# rb-cabinet-host — BÁO CÁO CHẠY TEST (cập nhật 2026-12-02)

> Chạy test phần mềm RB thay Haosen. Môi trường: .NET 8, Windows. Gồm: test offline (mock + đối chiếu capture)
> **và test ĐỌC trực tiếp trên TỦ A9 THẬT** (192.168.1.20, tủ trống/không pack).
> Nhánh `cabinet-host-p0` (PR #2). ⚠️ Lệnh GHI/năng lượng (Start/relay/0x0202) **chưa chạy trên tủ** — chỉ mock + chờ rig.

## 1. BUILD — ĐẠT
| Cấu hình | Lệnh | Kết quả |
|---|---|---|
| Default (zero-dependency) | `dotnet build -c Release` | **0 warning, 0 error** |
| Driver serial (COM5/COM6) | `-p:RbSerial=true` | 0 error |
| Backend SQLite | `-p:RbSqlite=true` | 0 error |
| Render GB2312 (fallback) | `-p:RbCodepages=true` | 0 error |

## 2. UNIT TEST — ĐẠT (**140/140 check**)
`dotnet run -c Release -- --selftest -v` → **== PASS ==** (in từng check). Phủ: frame codec, realtime ghép mảnh,
0x3011/3014/3101/3102 decode, DBC Intel/Motorola, **CRC-8/SAE-J1850 có xorout (checksum BMS)**, SafetyGuard fail-safe,
device I/O, CANET, DBC engine, pack profile, flow engine + cutoff (SOC), HisData, **orchestrator Start/Stop/ABORT**,
**lệnh Stop êm 0x0302**, **WMS executor Stop**, 0x0201/0x0202 encoder, WMS API, auth PBKDF2, license RSA, audit,
router/PASS-FAIL/dynamic-pack, T&C self-test/calib/trace, stats/alerts/anomaly, interlock/scheduler/recipe, report/diff/crc, Gb2312.

## 3. TEST ĐỌC TRÊN TỦ A9 THẬT — ĐẠT (192.168.1.20, read-only)
> App RB nối thẳng tủ thật, **chỉ đọc** (không phát khung GHI). Xác minh 3 đường truyền:

| Đường | Cổng | Lệnh | Kết quả |
|---|---|---|---|
| DevGdb | TCP 10004 | `--monitor 192.168.1.20` | 0x3020 version live (BG M107, DBC _0_0_0_0, fw Jul 2025) ✓ |
| Lịch sử/oplog | TCP 10004 | `--monitor` | 0x3101 = **937 bản ghi**, 0x3102 = **1000 bản ghi**, ghép mảnh TCP đúng ✓ |
| Realtime | UDP 10000 | `--monitor` | 0x1001/1002/1004 live; CH1–4 Disconnect; **0x1004 = KHÔNG pack (cell=-1)** ✓ |
| CAN gateway | TCP 4001–4004 | ping + probe | CANET `.5` mở cả 4 kênh, `.6` mở 4001/4002; Ethernet3 Up 1Gbps ✓ |

**Chẩn đoán idle (`--gdbprobe`):** 0x3011/3013/3014 trả khung hợp lệ nhưng **count=0** khi tủ trống (không module/kênh active)
— **không phải lỗi decoder**; sẽ đầy dữ liệu khi có pack (đã kiểm decoder trên capture có pack).

## 4. CHECKSUM BMS — CHỐT FACT (đối chiếu trace thật)
CRC-8/SAE-J1850 (poly 0x1D, init 0xFF, **xorout 0xFF**, check 0x4B, Byte1..7→Byte0). Selftest **khớp 14/14 frame thật**
từ trace `.asc`: 0x215→0x53, 0x125→0x26. (Loại ứng viên cũ no-xorout 0xB4.)

## 5. DEMO / CHỨC NĂNG ĐIỀU KHIỂN — ĐẠT (mock)
| Tính năng | Lệnh | Kết quả |
|---|---|---|
| Chuỗi Start đầy đủ | `--run-demo` | relay→map DBC(0x0106)→BMS+/KL15→bơm→BMS online→cách điện→C1→HV→OCV→FileStart(0x0301)→flow **Pass**, ABORT tắt DO |
| **Stop êm (0x0302)** | selftest | orchestrator.Stop → phát 0x0302 qua guard + mở relay + phase Stopped; guard trip → không phát nhưng vẫn mở relay |
| **WMS /api/run/stop** | live HTTP | start→stop **ok:true**→stop lại **ok:false** (executor→orchestrator.Stop→0x0302) |
| Fail-safe E-STOP | `--p1demo` | chưa ARM→chặn; E-STOP giữa chừng→TRIP chốt, dừng bơm |
| Flow tự sạc cắt-SOC | `--flow` | CC 52A, cutoff SOC≥31/Time/Voltage → cắt→Complete |
| License ký số | `--license-*` | HỢP LỆ; từ chối giả/hết hạn/sai máy |

## 6. SERVER WEB — ĐẠT (HTTP 200)
`--wms` (REST + /run/stop), `--flow-editor`, `--wizard`, `--dashboard --monitor <ip>` (live tủ thật) → đều 200.

## 7. CHƯA TEST ĐƯỢC (cần phần cứng/pack)
- **Lệnh GHI/năng lượng trên tủ** (Start/relay/map DBC/0x0202/0x0302) — cần **RIG có E-STOP + pack** (đã mock + `RIG-CHECKLIST.md`).
- **Byte-layout 0x0302 (Stop) + 0x0202 cắt-SOC** — framing CHƯA CHỐT, chờ capture thật / R07 (DeepSeek).
- Validate driver thật (PCI-1734/Victor/COM5) + so sánh song song Haosen — cần rig + pack.

## KẾT LUẬN
Offline **chạy đúng toàn bộ** (build 4 cấu hình, 140 unit test, mọi demo/server). **Đã kiểm chứng ĐỌC trực tiếp trên tủ A9 thật**
qua cả 3 đường truyền (DevGdb/realtime/CAN) — decode khớp dữ liệu live. Lớp điều khiển (Start/Stop/ABORT, WMS stop) đã test mock
đầy đủ. Còn lại: lệnh GHI + byte-layout cần **rig + pack** để chốt.
