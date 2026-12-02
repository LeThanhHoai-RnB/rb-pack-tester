# Báo cáo Reverse-Engineering Firmware DC/DC `dc.hex` (TI TMS320F2837xD / C28x)

## 1. Thiết lập công cụ — đã cài C28x (Ghidra) + Python

**Kết quả: ĐÃ CÀI ĐƯỢC Ghidra C28x processor.** (không cần dùng Python disasm thủ công)

1. **Cài extension C28x** từ repo `outlandnish/ghidra-tms320c28x` (thiết kế đúng cho F28377D):
   - Tải tarball bằng Python `urllib` (git/https schannel bị chặn trong sandbox).
   - Copy `data/languages/tms320c28x*.{sinc,slaspec,ldefs,pspec,cspec}` + `data/device_profiles/f2837xd.json`
     vào `tools\ghidra\Ghidra\Processors\TI_C28x\data\...`.
   - Biên dịch `.sla` bằng `support\sleigh.bat` (chạy bằng JDK 25 tại `tools\jdk25`).
   - Language ID: `TMS320C28x:LE:32:default`.

2. **Phát hiện quan trọng — `dc.bin` của nhóm trước bị map SAI địa chỉ:**
   - `dc.bin` (256KB "byte-mapped") bị lệch: vùng mã `0x9A678` (entry `_c_int00`) trong `dc.bin` là `0xFFFF`
     (flash trống), trong khi `dc.hex` thật có `0x28AD` (`MOV @SP,#16bit`).
   - Đã **tự dựng lại image đúng** từ `dc.hex` → `re_fw_out\dc_le.bin` (512KB, word 0x80000–0xBFFFF,
     little-endian, gap = 0xFF). Base import `-loader-baseAddr 0x80000` = word 0x80000.

3. **Pipeline phân tích:** `SetupF28377D` (gán nhãn 73 khối ngoại vi + RAM), `RootEntry` (đặt entry
   0x9A678/0x80000/0x90000), `SeedFunctions`, `FullDisasm` (descent đệ quy).
   → **22 152 lệnh, 247 hàm**. Vùng mã thật: `0x90010 – 0x9A84A` (đúng như mô tả bài toán).

**Xác nhận entry:** `0x80000: LB 0x9A678` (codestart) → `0x9A678: MOV @SP,#0x0400` (0x28AD) =
`_c_int00`.

---

## 2. Vòng điều khiển (đọc ADC → lọc/scale → ePWM)

### 2.1 Đọc kết quả ADC + bộ lọc EMA (float, hệ số α = 0.05) — hàm `FUN_000928d3`
Đọc ADCA_RESULT0 / ADCB_RESULT0 / ADCB_RESULT2 (DP=0x2C → trang 0x0B00), chuyển UI16→float, lọc
trung bình động, rồi kẹp [1848, 2248]:

```
000928d4  MOVW DP,#0x2c          ; trang 0x0B00 = ADCA_RESULT
000928d6  UI16TOF32 R0H,@0x0     ; đọc ADC kênh 0 (ADCA_RESULT0)
000928db  MOVW DP,#0x411         ; trang 0x10440 = biến trạng thái RAM
000928e1  MOVIZ R0H,#0x3d4c      ; } 0x3D4CCCCD = 0.05 (hệ số lọc)
000928e5  MOVXI R0H,#0xcccd      ; }
000928e3  SUBF32 R1H,R2H,R1H     ; err = sample - state
000928e7  MPYF32 R1H,R0H,R1H     ; 0.05*err
000928eb  ADDF32 R0H,R0H,R1H     ; state = state + 0.05*err  (EMA)
0009292e  MINF32 R0H,R1H         ; kẹp max = 0x450C8000 = 2248.0
00092930  MAXF32 R0H,#0x44e7     ; kẹp min = 0x44E70000 = 1848.0
```
→ Đây là **phản hồi đo lường** (điện áp/dòng pin) đưa vào vòng điều khiển.

### 2.2 Luật điều khiển chính — hàm `FUN_00093e49` (4020 word, lớn nhất)
Kết hợp **IQ-math (IMPYL)** + **clamp** + **scale tuyến tính float** (y = a·x + b):

```
00093e4c  MOVW DP,#0x40a
00093e52  MOVX TL,@0x39          ; hệ số nhân (RAM)
00093e54  IMPYL ACC,XT,*-SP[0xc] ; nhân fixed-point 32x32 (IQ-math)
00093e65  MOVL XAR4,#0x10c8e0    ; clamp max = 1 100 000
00093e69  MOV @PH,#0xffff        ; } P = 0xFFFFD8F0 = -10000 (clamp min)
00093e67  MOV @PL,#0xd8f0        ; }
00093e6b  MINL ACC,@XAR4 / 00093e6d MAXL ACC,@P
...
00093e9a  MOVIZ R0H,#0x3cdf      ; } 0x3CDFB23B ≈ 0.0273 (độ dốc a)
00093ea0  MOVXI R0H,#0xb23b      ; }
00093e9e  I32TOF32 R2H,@0x1e     ; int → float
00093ea2  MPYF32 R0H,R0H,R2H     ; a*x
00093ea4  MOVXI R1H,#0x8000      ; } 0x438F8000 = 287.0 (offset b)
00093ea6  ADDF32 R0H,R0H,R1H     ; a*x + b
00093ea9  F32TOI32 R0H,R0H       ; → int (setpoint/duty)
00093ec9  MINL ACC,@XAR4         ; kẹp [0, 0x1000=4096]
00093ed0  MOVL @0x18,ACC         ; lưu duty vào RAM (DP=0x404 → 0x10100)
```
(Nhánh thứ 2 dùng độ dốc `0x3B740840 ≈ 0.0037`.) → Đây là **khâu đổi trị đo → duty/setpoint**;
không phải PI kinh điển mà là **EMA (khâu I) + scale tuyến tính (khâu P)** + kẹp ngưỡng.

### 2.3 IQ-math Q-format — hàm `FUN_00095e9c`
Nhân 32×32 có dấu + chuẩn hoá Q (điển hình C28x IQmath):

```
00095f90  ASR64 ACC:P,#0x10       ; dịch 16 bit (÷65536, chuẩn hoá Q16)
00095f95  MOVL @XT,ACC            ; XT = 5 (hoặc 10)
00095f98  IMPYL P,XT,@0xa         ; tích low  32 bit
00095f9a  QMPYL ACC,XT,@0xa       ; tích high 32 bit (Q-multiply)
00095f9a  LCR 0x0009a279          ; helper chuẩn hoá Q
00095f8c  MINL ACC,@XAR5          ; kẹp [10, 10000]  (XAR5=0x2710=10000, XAR4=0xA)
```
Còn xuất hiện ở `0x94F20`, `0x99362`, `0x9A4BD` — nhiều khâu dùng IQ-math.

### 2.4 Ghi ePWM (duty/chu kỳ)
- **Init ePWM1–8** — `FUN_000931ae`: ghi TBPRD (`0x4063`), cấu hình TBCTL/AQCTL:
```
000931cb  MOVW DP,#0x101          ; trang 0x4040
000931cd  MOV @0x23,AL            ; 0x4063 = EPWM1.TBPRD (chu kỳ, từ RAM 0x10180)
000931cf  MOVW DP,#0x100          ; 0x4000
000931d4  MOV @0x0,AL             ; EPWM1.TBCTL (chế độ đếm up-down)
```
- **Dead-band** — `FUN_00097272 … 000975bd` (12 hàm, 1/kênh): `MOVL XAR4,#0x4650` = EPWM7.DBREDHR.
- Hằng số duty/threshold thấy trong code: `0x5555` (Q15 = 0.667), `0x8000`, `0x7FFF`, `0x4000`,
  `0x2710` (10000), `0x0FA0` (4000), `0x1770` (6000), `0x03E8` (1000), `0xD8F0` (−10000), `0xEC00` (−5120).

---

## 3. Parser lệnh CAN (nhận step/start từ A7)

Cấu trúc 3 tầng, dùng **CANA (0x48000)** và **CANB (0x4A000)** qua các thanh ghi IF (D_CAN):

### 3.1 Cấu hình mailbox TX — `FUN_0009294e` (+ `FUN_000929b9`, `FUN_00092ad2`)
```
0009294f  MOVW DP,#0x405          ; bảng cấu hình msg (ID, DLC, byte dữ liệu)
00092951  MOVB @0x14,#0xb / @0x15,#0x3 / @0x16,#0x1 / @0x17,#0x8  ; ID + DLC=8
00092959  MOVL XAR5,#0x48000      ; CANA base
0009295e  LCR 0x000929b9          ; cấu hình 1 mailbox
00092961  MOVB ACC,#0x1 / MOVL XAR4,#0x48000 / LCR 0x00092ad2   ; TX mailbox 1..5
...
0009298d  MOVL XAR5,#0x4a000      ; lặp lại cho CANB (0x4A000)
```
`FUN_000929b9` ghi `MOV *+XAR4[0x0],#0x8000` (CAN_CTL reset) rồi cấu hình message object qua
IF1CMD/IF1ARB/IF1MCTL (offset 0x100…).

### 3.2 Poll mailbox nhận — `FUN_00092bd5` / `FUN_00092c0f` / `FUN_00092c49`
```
00092bdc  MOVL XAR6,#0x48000      ; CANA base
00092bde  MOVL ACC,@XAR6          ; đọc trạng thái
00092bdf  LCR 0x00092b3b          ; kiểm tra "new data" của mailbox
00092be2  CMPB AL,#0x1            ; có dữ liệu mới?
```
`92bd5` quét mailbox **1–5**, `92c0f` quét **10–13 (0xA–0xD)**, `92c49` quét **14–15 (0xE–0xF)**.
`FUN_00092cb9` đọc dữ liệu message qua **PREAD** từ message RAM (0x49000) và tách 4 byte dữ liệu
`*+XAR4[2..5]` vào biến RAM.

### 3.3 Xử lý lệnh (dispatch)
- `FUN_00092fb3` — lệnh **reboot/firmware-update**: nhận mailbox 1 → `CAN_CTL=0x8000` (SW reset) →
  `MOVL XAR7,#0x80002 ; LB *XAR7` (nhảy về bootloader flash 0x80002).
- `FUN_000946e6/000947ea/00094913/0009495f/000949ab` — xử lý lệnh mailbox 1–5 (bảng điều khiển/tham số).
- `FUN_0009833a/00098e44/0009979b` — xử lý lệnh mailbox 10–13.
- Nhiều lệnh ghi thẳng vào biến RAM điều khiển (setpoint/duty) — khớp với các chỉ số dữ liệu
  trong `interface_CAN.txt` (电压/电流/功率 = data index 0/2/23; charging 13–18…).

---

## 4. Alarm (sinh cảnh báo + báo lên CAN)

### 4.1 Đặt bit alarm trong RAM
Bit alarm được set bằng `OR @addr,#mask` trên các biến RAM (nhiều chỗ, DP 0x400–0x41c):
```
000940ff  OR @0x0,#0x4000         ; set bit 14 (fault flag)
00097c2c  AND AL,@0x2c,#0x4000    ; kiểm tra/mask bit fault
000980fe  OR @0x1c,#0x4000
```
Giá trị alarm ghi trong `history_alarm_status.txt` là bitmask: `0x10000, 0x20000, 0x10101,
0x10004, 0x50000` → mỗi bit = 1 loại lỗi (quá áp/quá dòng/quá nhiệt/…).

### 4.2 Ngắt PWM khi lỗi (trip-zone) — `FUN_000956be` / `FUN_000956fc` / `FUN_0009570c`
```
000956be  MOVW DP,#0x402 / MOV @0x0,#0 / MOV @0x2,#0   ; reset bộ đếm fault
000956c5  MOVW DP,#0x102 / OR @0x17,#0x4               ; EPWM1 trip-zone force (TZFRC)
000956c9  MOVW DP,#0x106 / OR @0x17,#0x4               ; EPWM2 ...
000956d7  OR @0x19,#0x7                                 ; TZCTL: action an toàn (khoá PWM)
```
→ Khi phát hiện lỗi, firmware **force trip ePWM1–4** (tắt nguồn ra) đồng thời set bit alarm;
`FUN_00095724` là bộ đếm debounce lỗi (ngưỡng 60).

Báo lên CAN qua cùng họ hàm TX `FUN_00092ad2` (mailbox 1–5) — alarm status được gửi định kỳ/trên
sự kiện về bộ điều khiển chính.

---

## 5. Kết luận + hạn chế

### Kết luận
1. Firmware là **DC/DC charger/discharger** (F2837xD, CPU1), code flash 0x90010–0x9A84A, entry
   `_c_int00` = 0x9A678. Dùng **FPU (float32)** cho lọc/scale + **IQ-math (IMPYL/QMPYL)** cho nhân
   fixed-point.
2. **Vòng điều khiển**: ADC→EMA(α=0.05)→scale tuyến tính (a·x+b)→clamp→duty→ePWM (TBPRD/CMPA,
   dead-band ePWM7). Không phải PI kinh điển mà là EMA + scale + kẹp ngưỡng; hệ số lọc/độ dốc/offset
   nằm trong code (0.05, 0.0273/0.0037, 287.0) và RAM tham số.
3. **CAN**: D_CAN (CANA 0x48000 + CANB 0x4A000), mailbox 1–5 = TX/điều khiển, 10–15 = RX; parser
   đa hàm (`92bd5/92c0f/92c49` poll, `92fb3` reboot, `946e6…949ab` lệnh, `9833a/98e44/9979b`).
4. **Alarm**: set bit RAM + **force trip ePWM** (TZFRC/TZCTL) + gửi status qua CAN.
5. **Lookup table** (soft-start ramp) xác nhận tại **0x922E1**: dãy 32-bit float giảm dần
   (~9.9e8 → ~131, hoặc Q-format 20076→17155) — bảng ramp khởi động mềm.

### Hạn chế
- **`dc.bin` cũ bị map sai** địa chỉ (mã 0x9xxxx thành 0xFF); đã rebuild từ `dc.hex` → `dc_le.bin`.
  Kết quả phân tích ở đây dựa trên image đã sửa.
- SLEIGH C28x là **WIP/cộng đồng** (README tự khai "vibe-coded"): 14 NOP constructors, vài lệnh FPU
  phức tạp có thể decode thiếu chính xác; chưa cài các analyzer Java (DP-propagation, switch) nên tham
  chiếu DP-relative/con trỏ chưa tự nối label ngoại vi (phải map thủ công theo DP value).
- Phần `.ramfunc` copy vào GS RAM lúc chạy (các `LCR 0xC23E/C267/C2D1/C4EA...`) chưa được materialize,
  nên các hàm RAM-resident chưa phân tích đầy đủ.
- Chưa dump C decompiler cho toàn bộ hàm lớn (0x93e49, 0x97623); tên hàm vẫn là `FUN_...` tự sinh.

### Sản phẩm (đã ghi vào `re_fw_out\`)
- `dc_le.bin` — image đúng (byte-swapped little-endian, base word 0x80000).
- `c28x_listing.txt` — 22 152 lệnh disasm đầy đủ.
- `c28x_functions.txt` — 247 hàm + kích thước.
- `c28x_labels.txt` / `c28x_periph_refs.txt` — nhãn ngoại vi & tham chiếu.
