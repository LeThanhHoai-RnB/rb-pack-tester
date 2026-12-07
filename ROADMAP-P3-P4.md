# rb-pack-tester — ROADMAP P3/P4 (ngang & vượt Haosen)

> Clean-room Red-Blue. Lập 2026-12-02. Tổng hợp từ gap-analysis (RB↔Haosen) + kiểm pack-model VinFast.
> Trạng thái nền: **P0 giám sát ✅ · P1 device I/O + E-STOP guard ✅(mock) · P2 DBC engine + BMS-sim + chuỗi Start FSM ✅(mock)**.

## 1. GAP so với Haosen HSBT/BTS + Sinexcel (mảng THIẾU lớn)
| Mảng | Thiếu gì | Phase |
|---|---|---|
| **Test Executive / flow engine** | mô hình bước CC/CV/CP/CR/REST/LOOP + state-machine mỗi kênh; ghép chuỗi Start thật vào runtime | **P3** (lõi) |
| **Lệnh điều khiển chạy** | Stop/Pause/Continue/Jump/SetComplete/ClearWarning (0x0302…0x0310); framing 0x0105/0401/0211/0202 | P3 |
| **Dữ liệu/lịch sử/báo cáo** | DB runs/samples/alarms (SQLite→MySQL), export CSV, đọc LIVE 0x3101/3102 (+ghép mảnh TCP), render GB2312 | P3 |
| **UI điều khiển + i18n** | dashboard hiện chỉ XEM & tiếng Việt → thêm điều khiển + đa ngữ EN/VI | P3 |
| **Tích hợp ngoài** | NATS/WMS/MES docking (nhận lệnh Start/control từ hệ ngoài) | P4 |
| **Flow editor** | soạn quy trình (step/BMSADVANCEDSET/DBCSIGNAL/BarCode) như WorkBuildEdit | P4 |
| **Phân quyền + config điều kiện** | login vận hành/quản trị; BtsdaConfig (BMSSTARTVOLTAGES/TEMPS…) gating theo pack | P4 |
| **Hoàn chỉnh đọc** | 0x1004 per-cell (chờ pack), 0x3013 AC alarm, SOC, ContinueModule 0x3015/17/19 | P3 |

## 2. MODEL PACK VinFast — mức tích hợp
| Model (DBC) | Engine parse | Hồ sơ runtime | Trạng thái | Cần làm |
|---|---|---|---|---|
| **VF3** (VF3_Power) | ✅ verify thật (99msg/848sig) | ⚠️ chưa đóng gói | **MỘT PHẦN** | profile 28-ID bơm + bộ giá trị online + **chốt checksum** |
| **BMS_PT** (FY2025, HSBT dùng thật) | ⚠️ đọc cú pháp 29-bit | ❌ | **THIẾU** | lớp bắt tay **GB/T-PT PGN** (charger 0xE5) + hồ sơ |
| **BA** (19_BA) | ✅ lý thuyết | ❌ | **THIẾU** | hồ sơ ID riêng + **hỗ trợ E2E Secure-CAN/MAC** |
| **-8V8T** | — | ❌ | **THIẾU** | định danh model trước |

> Clean-room: "tích hợp model" = **hồ sơ runtime** (profile ID + giá trị + luật checksum/secure), KHÔNG nhúng DBC khách.

## 3. TÍNH NĂNG VƯỢT Haosen (đề xuất Red-Blue)
- **Hồ sơ pack đa-model runtime** (VF3/PT/BA/…): 1 app nạp profile JSON, Haosen phải cấu hình rời.
- **An toàn tường minh**: SafetyGuard fail-safe + trip-latch + ABORT tắt DO — rõ hơn gate ẩn của Haosen.
- **1 app hợp nhất** thay 6 exe Haosen (BTS/WorkBuildEdit/DBCAnalysis/MES/His…): web UI hiện đại, **đa ngữ**.
- **Dữ liệu mở**: export CSV/Parquet, API đọc; đối chiếu tự động với capture (regression).
- **Kiểm thử hồi quy**: `--parse/--gdbhist/--gdbmod` đã đối chiếu decode RB vs output tủ thật — mở rộng thành bộ test tự động.

## 4. ĐỀ XUẤT THỨ TỰ (ưu tiên)
1. **i18n UI (EN/VI)** — nhỏ, giá trị ngay (#4). 
2. **Hồ sơ pack VF3 runtime** (profile ID + giá trị online) — mở nghiệm thu BMS-sim (#5).
3. **Test Executive/flow engine** (bước CC/CV + state-machine, ghép orchestrator Start) — lõi P3 (#3).
4. **Persistence + export + live 0x3101/3102** (#3/#6).
5. **Đối chiếu Haosen trên rig** (#6) — cần rig + chạy thật.
6. **GB/T-PT cho BMS_PT** (model tủ thật dùng) — khi có bảng mã DeepSeek.

## 5. CHỜ NGOÀI
- Checksum BMS, DrycontactID, framing 0x0105/0401/0211/0202, bảng mã 0x3101/3102, dump AC/DC → **DeepSeek** (TASK-deepseek-R02.md).
- Validate driver + đối chiếu Haosen → **rig có E-STOP**.
