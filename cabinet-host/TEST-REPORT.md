# rb-cabinet-host — BÁO CÁO CHẠY TEST (2026-12-02)

> Chạy test phần mềm RB thay Haosen. Môi trường: .NET 8, Windows. Không cần tủ (mock) + đối chiếu capture tủ A9 thật.
> Nhánh `cabinet-host-p0` (PR #2). Tái chạy: các lệnh trong cột "Cách chạy".

## 1. BUILD — ĐẠT
| Cấu hình | Lệnh | Kết quả |
|---|---|---|
| Default (zero-dependency) | `dotnet build -c Release` | **0 warning, 0 error** |
| Driver serial (COM5/COM6) | `-p:RbSerial=true` | 0 error |
| Backend SQLite | `-p:RbSqlite=true` | 0 error |
| Render GB2312 (fallback) | `-p:RbCodepages=true` | 0 error |

## 2. UNIT TEST — ĐẠT (47/47 nhóm)
`dotnet run -c Release --selftest` → **== PASS ==**. Phủ: frame codec, realtime ghép mảnh, 0x3011/3014/3101/3102 decode, DBC Intel/Motorola, BMS frame-guard (CRC8/rolling), SafetyGuard fail-safe, device I/O, CANET, DBC engine, pack profile, flow engine, HisData, orchestrator Start, 0x0201/0x0202 encoder, WMS API, auth PBKDF2, license RSA, audit, router/PASS-FAIL/dynamic-pack, T&C self-test/calib/trace, stats/alerts/anomaly, interlock/scheduler/recipe, report/diff/crc, Gb2312.

## 3. DEMO / CLI CHỨC NĂNG — ĐẠT
| Tính năng | Lệnh | Kết quả |
|---|---|---|
| Chuỗi executive đầy đủ | `--run-demo` | orchestrator→FileStart→flow **Pass**, 39 mẫu ghi, ABORT tắt DO an toàn |
| Flow dry-run | `--flow flows/example.json` | Complete (2 chu kỳ) |
| Thống kê/yield | `--his` | yield 100% |
| E-STOP fail-safe | `--p1demo` | chặn khi chưa ARM, TRIP khi mất E-STOP |
| DBC engine | `--p2demo` | pack/unpack đúng |
| License ký số | `--license-genkey/sign/check` | HỢP LỆ; từ chối giả/hết hạn/sai máy |
| Self-test rig | `--rig-selftest` | 4/4 thiết bị OK |

## 4. DECODE ĐỐI CHIẾU CAPTURE TỦ A9 THẬT — KHỚP 100%
| Lệnh gdb | Lệnh | Khớp |
|---|---|---|
| 0x3011 DC module | `--gdbmod <gdb-hex>` | T=40°C, Vbus=1094, CPLD=1018, DSP=471 = gdb-info.json ✓ |
| 0x3101 lịch sử | `--gdbhist` | **876** bản ghi (next=877) ✓ |
| 0x3102 oplog | `--gdbhist` | **1000** bản ghi; chữ Hán UTF-8 render đúng ✓ |
| Realtime 0x1001 | `--parse <udp-raw.bin>` | CH1/2/4 Complete 5/5, CH3 ErrRestart 1/0 = CSV ✓ |
| Hồ sơ VF3 CKD | `--bms-profile vf3-ckd.json --dbc <vf3.dbc>` | 15 ID + 24 tín hiệu resolve; status CONFIRMED ✓ |

## 5. SERVER WEB — ĐẠT (HTTP 200)
`--wms` (REST API), `--flow-editor`, `--wizard`, `--dashboard` → đều phục vụ 200; WMS `/api/status` trả `app=rb-cabinet-host`.

## 6. CHƯA TEST ĐƯỢC (cần phần cứng)
- **Lệnh GHI thật trên tủ** (Start/relay/map DBC/0x0202) — cần **RIG có E-STOP** (đã mock + `RIG-CHECKLIST.md`).
- Validate driver thật (PCI-1734/CANET/Victor/COM5) — cần rig.
- So sánh song song với Haosen — cần rig + chạy thật.

## KẾT LUẬN
Phần làm được offline **chạy đúng toàn bộ**: build sạch (4 cấu hình), 47 unit test xanh, mọi demo/CLI/server hoạt động, **decode khớp 100% dữ liệu tủ A9 thật**. Sẵn sàng bring-up trên rig.
