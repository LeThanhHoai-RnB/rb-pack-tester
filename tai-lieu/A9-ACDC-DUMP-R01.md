# Phiếu công việc — Dump firmware DSP module AC/DC (M114) qua JTAG (A9-ACDC-DUMP-R01)

> NỘI BỘ. Mục tiêu: đọc (dump) firmware DSP của module AC/DC M114 để có bản phân tích (không nạp, không sửa).
> ⚠️ Module là thiết bị CÔNG SUẤT (AC vào ~400V, DC bus tới ~1080V). Mọi thao tác phải LOTO + xả tụ + ESD, do thợ có chứng chỉ.

---

## 0. BƯỚC 0 — ĐỌC NHÃN IC (bắt buộc, quyết định toàn bộ)

Khi mở module AC/DC, **chụp ảnh + ghi lại nhãn các IC** trên bo điều khiển (bo nhỏ, điện áp thấp 3.3V):

1. **IC DSP chính** (chip to nhất, nhiều chân) — ghi đúng dòng chữ trên mặt, vd `TMS320F280049` / `TMS320F28379D` / `STM32F...`.
2. **IC CPLD** (chip logic nhỏ hơn) — vd `EPM570` / `XC2C...` / `LC4...`.
3. **Tìm header/chân JTAG/SWD** (nếu bo có để sẵn) — chụp ảnh + đếm chân (14-pin? 10-pin? 4 chân?).
4. **Chụp ảnh PCB** mặt trên + dưới, rõ vùng DSP.

> 👉 **Báo tôi nhãn IC DSP** là tôi cho đúng programmer + cách đấu chính xác.

---

## 1. DỰ KIẾN (nếu DSP là TI C2000 — khả năng cao)

| Hạng mục | Chi tiết |
|---|---|
| Programmer | **TI XDS110** (USB JTAG) — hoặc XDS100v2 / XDS200. Cách rẻ: board LaunchPad C2000 (LAUNCHXL-F280049C) lấy XDS110 onboard + nối jumper ra ngoài |
| Phần mềm | **TI UniFlash** (miễn phí) hoặc **Code Composer Studio** |
| Giao tiếp | JTAG 14-pin chuẩn TI, hoặc **cJTAG 2 dây** (nếu F28004x) |
| Mức logic | **3.3V** (KHÔNG dùng 5V) |

**Nếu DSP là STM32** (khả năng thấp hơn): dùng **J-Link đang có sẵn** + STM32CubeProgrammer/OpenOCD, giao tiếp **SWD** (SWDIO+SWCLK+GND+3.3V).

---

## 2. AN TOÀN ĐIỆN (thợ có chứng chỉ)

- [ ] **LOTO**: cắt AC cấp cho module, khóa + thẻ.
- [ ] **Xả tụ DC bus** theo hướng dẫn; **đo 0V** trên bus DC và đầu AC trước khi chạm.
- [ ] Đeo **vòng ESD**.
- [ ] Chỉ thao tác trên **bo điều khiển điện áp thấp**; KHÔNG chạm vùng công suất/bus DC.
- [ ] **KHÔNG cấp nguồn** module trong lúc dump (chỉ cấp 3.3V cho DSP từ programmer, hoặc từ rail 3.3V của bo nếu cần).

## 3. ĐẤU DÂY (sau khi có nhãn IC + sơ đồ chân)

- Xác định chân **TMS / TCK / TDI / TDO / GND / 3.3V** của DSP (theo datasheet part chính xác).
- Nối vào XDS110 đúng thứ tự; **KHÔNG cấp nhầm 5V vào chân 3.3V**.
- Kiểm tra **GND chung** giữa programmer và bo.

## 4. DỤNG CỤ DUMP (UniFlash)

1. Mở **UniFlash** → tạo session → chọn **đúng part DSP** (theo nhãn IC).
2. "Connect to target" (XDS110) — xác nhận kết nối được.
3. **Read flash** toàn vùng (vd 0x080000–0x0BFFFF nếu 256KB) → lưu `.bin`/`.out`.
4. Lưu **CPLD** (nếu cần) bằng công cụ riêng của hãng CPLD (Lattice ispVM / Altera Quartus) — tùy nhãn IC.
5. **SHA256** file dump; giữ nội bộ.

## 5. RỦI RO LỚN NHẤT — CODE PROTECTION

- **TI C2000: CSM (Code Security Module)** — nếu hãng bật, JTAG **KHÔNG đọc được flash** (trả 0/error). Khi đó cần **mật khẩu CSM 128-bit** (xin Sinexcel) hoặc không dump được.
- **STM32: RDP Level 1/2** — tương tự, chặn đọc.
- Khả năng hãng Sinexcel **đã bật protection** là cao (bảo vệ IP).

## 6. ĐẦU RA

- [ ] File firmware DSP (`.bin`) + SHA256.
- [ ] Ảnh nhãn IC DSP/CPLD + header JTAG.
- [ ] Ghi nhận: part DSP chính xác, kích thước flash, có CSM/protection hay không.
- [ ] (Nếu dump được) đối chiếu với `dc.hex` (DC/DC) để xác nhận AC/DC dùng cùng DSP hay khác.

---

*Chưa đọc nhãn IC ⇒ chưa đấu dây/chạy programmer. Chỉ thợ có chứng chỉ thao tác điện.*
