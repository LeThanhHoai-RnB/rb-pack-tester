# BÁO CÁO TỔNG KẾT — Kiểm tra 3 bộ BMS (CH1) & đối chiếu thông tin VinFast

> NỘI BỘ Red-Blue. Lập 03/12/2026.
> Người nhận phản hồi: **Trần Trung Hiếu (FVN-KSX-NMVFHT) <v.hieutt504@futurevn.com>**.
> Mục: tổng kết kiểm tra 3 bộ BMS, so sánh với thông tin VinFast cung cấp, nêu sai khác, yêu cầu VF xác nhận.
> **Quy ước**: báo cáo này **KHÔNG ghi SW P/N / version phần mềm BMS** (theo yêu cầu "SW ra khỏi báo cáo"). Chỉ ghi kết quả kết nối/tín hiệu.
> Điều kiện đo: tủ A1, CH1, **A2 off, không cell**, E-STOP COM5 echo 0x41 (nhả), BMS+/KL15 qua DO2/DO3, nghe `.5:4001` 60 s.

---

## 1. THÔNG TIN VINFAST ĐÃ CUNG CẤP (gói `Vinfast方案和指令`)

| Thành phần | Nội dung | Đánh giá |
|---|---|---|
| `1232.dev` (7,5 KB) | **5 thiết bị**: DWST5 (COM6@9600), PCI1734, VICTOR 2015H-A (10.227.234.3:8010), VICTOR 2015H-B (.4:8010), ESTOP (COM5@9600) | ✅ khớp thực tế |
| `Instructions.ins` (233 KB) | **70 instruction**: IDO0..IDO27 (DO), BMS+/C1 Close/Open, Check ESTOP | ✅ khớp; **KHÔNG có instruction CAN/BMS/Victor** |
| `CAN-bus-ZCANPRO_Setup.rar` | Tool ZCANPRO | ✅ có |
| `HuayunIOT Ethernet Setup Tool` | Tool cấu hình CANET | ✅ có |
| `Xnavi_DAQ20221030.exe` | DAQNavi (PCI-1734) | ✅ có |
| runtime (aspnetcore/dotnet/windowsdesktop) + MongoDB installer | Runtime + DB | ✅ có |

**Thiếu so với cấu hình chạy thực tế (MongoDB TestDB)**:
- **KHÔNG có CANET 4E_U** (2 thiết bị, IP 10.227.234.5/.6, cổng 4001-4004) — cấu hình CANET chỉ có trong MongoDB `Device` (17 thiết bị).
- **KHÔNG có instruction CAN** (Append_0x199/0x217/AppendCycleMessage_VF3) + Victor (SOURce) — chỉ có trong MongoDB `Instruction` (112 bản ghi).
- **KHÔNG có file firmware BMS (S19)** — gói chỉ có installer.

---

## 2. KẾT QUẢ KIỂM TRA 3 BỘ BMS (CH1)

| # | Tên / nhãn | VF P/N | Supplier | Số ID | 0x218 | Kết nối |
|---|---|---|---|---|---|---|
| **1** | BMS_MASTER_CONTROLLER | **ELE11007071AA** (DJG2307A) | 0003088 | **28** | ✅ có | ✅ OK |
| **2** | BCU_VF3_COMP | **ELE11007107HA-01** | 0003088 | **28** | ✅ có | ✅ OK |
| **3** | BMS_MASTER_CONTROLLER (CKD) | **ELE11007071AA** (DJG2307A) | 2100086 | **28** | ✅ có | ✅ OK |

**Cả 3 bộ: kết nối OK — 28/28 ID khớp DBC** (`bms_28_id.csv`).
(Đo thêm 1 bộ BCU_MGREEN_COMP: **27 ID, thiếu 0x218** — xem §4.)

### 28 ID (bộ 1, tiêu biểu)
`0x125, 0x126, 0x174, 0x176, 0x177, 0x205, 0x206, 0x209, 0x214, 0x215, 0x216, 0x218, 0x225, 0x245, 0x248, 0x249, 0x305, 0x330, 0x332, 0x375, 0x455, 0x493, 0x513, 0x5E0, 0x5E1, 0x5E2, 0x5E3, 0x5E4`.

### Raw frame (bộ 1)
| ID | FrameData |
|---|---|
| 0x215 | `02 1C 41 18 AA C8 22 00` |
| 0x5E0 | `1B 0C 80 0C 80 0C 80 16` |
| 0x513 | `13 00 00 00 00 00 00 00` |

---

## 3. SO SÁNH 3 BỘ

| Tiêu chí | Bộ 1 (ELE11007071AA) | Bộ 2 (BCU_VF3_COMP) | Bộ 3 (ELE11007071AA CKD) |
|---|---|---|---|
| Số ID | 28 | 28 | 28 |
| 0x218 (BMS_DC_Charge) | ✅ | ✅ | ✅ |
| 0x215 raw | `02 1C 41 18 AA C8 22 00` | `06 19 41 1C 00 00 00 00` | `DC 5C 41 18 AA C8 22 00` |
| 0x5E0 raw | `1B 0C 80 0C 80 0C 80 16` | `19 00 00 00 00 00 00 34` | `1B 0C 80 0C 80 0C 80 16` |
| 0x513 raw | `13 00 00 00 00 00 00 00` | `13 10 00 20 00 00 00 00` | `13 00 00 00 00 00 00 00` |
| Chu kỳ nhanh | 20 ms | 20 ms | 20 ms |
| Chu kỳ trung | 50 ms | 50 ms | 50 ms |
| Chu kỳ chậm | 100 ms | 100 ms | 100 ms |
| Kết nối | ✅ | ✅ | ✅ |

**Nhận xét**:
- **3 bộ đều 28 ID** — kết nối và bộ khung giống nhau.
- **0x215/0x5E0/0x513 raw** khác giữa bộ 2 và bộ 1/3 — do firmware khác, không phải lỗi kết nối.
- **Bộ 2 (BCU_VF3_COMP)** có nội dung 0x215/0x5E0/0x513 khác biệt rõ (firmware VF3 mới hơn).

---

## 4. SAI KHÁC / LƯU Ý

### 4.1 🔴 Bộ BCU_MGREEN_COMP (ELE11007097HA-01) — 27 ID
- Đo riêng: **27 ID, THIẾU 0x218 (BMS_DC_Charge_0x218)**.
- So với DBC `bms_28_id.csv` (có 0x218).
- **Đây là bộ KHÁC firmware** (MGreen) — không thuộc 3 bộ báo cáo chính nhưng cần nêu vì ảnh hưởng nghiệm thu.

### 4.2 Firmware BMS không đọc được
- Phần mềm Haosen: chỉ **GHI** (S19Burn: UDS 0x34/0x36/0x37), **không có đọc**.
- UDS probe (0x765/0x76D): **timeout** (0x10/0x22/0x3E).
- **Không có file S19** trên máy/gói VinFast.
- ⇒ Không có file để đối chiếu firmware giữa 3 bộ.

### 4.3 Cấu hình CANET không có trong gói VinFast
- Gói VinFast (`1232.dev`) **không có CANET 4E_U**; cấu hình CANET nằm trong MongoDB TestDB (17 Device).
- ⇒ Nếu clone/cài lại từ gói VinFast, **CANET/BMS sẽ không kết nối** (thiếu device + instruction CAN).

---

## 5. YÊU CẦU VF XÁC NHẬN

| # | Câu hỏi | Mức |
|---|---|---|
| 1 | **BCU_MGREEN_COMP (ELE11007097HA-01) không phát 0x218** — có chủ đích (firmware bỏ message) hay lỗi? | Chặn |
| 2 | **3 bộ BMS có cùng firmware không?** (raw 0x215/0x5E0/0x513 khác giữa bộ 2 và bộ 1/3) | Cần |
| 3 | Gói `1232.dev` **thiếu CANET/BMS** — có bản cập nhật không? | Chặn (nếu cài lại) |
| 4 | **File firmware S19** cho 3 bộ — VF cung cấp được không? | Cần |
| 5 | Có cần phân biệt bộ BMS theo raw 0x5E0/0x513 không? | Cần |

---

## 6. PHẢN HỒI (tóm tắt gửi VF)

> Kính gửi anh Hiếu,
>
> Đã kiểm tra 3 bộ BMS trên tủ A1 (CH1): **cả 3 kết nối OK, 28/28 ID khớp DBC**, không có lỗi kết nối.
>
> Có 3 điểm cần VF xác nhận:
> 1. **BCU_MGREEN_COMP (ELE11007097HA-01)** chỉ phát **27 ID** (thiếu **0x218 - BMS_DC_Charge**). Đề nghị xác nhận firmware có chủ đích bỏ message này không.
> 2. **Raw frame 0x215/0x5E0/0x513 khác nhau** giữa bộ 2 (BCU_VF3_COMP) và bộ 1/3 (ELE11007071AA). Đề nghị xác nhận 3 bộ có cùng firmware không.
> 3. **Gói cài đặt `1232.dev` (VinFast gửi) thiếu CANET 4E_U + instruction CAN** — nếu cài lại từ gói này sẽ không kết nối được BMS. Đề nghị cung cấp bản cập nhật.
>
> Ngoài ra, đề nghị VF cung cấp **file firmware S19** của 3 bộ để đối chiếu (hiện phần mềm không có chức năng đọc, UDS timeout).
>
> Trân trọng.
