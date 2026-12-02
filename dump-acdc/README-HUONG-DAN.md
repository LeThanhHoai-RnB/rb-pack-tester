# Chuẩn bị phần mềm dump firmware AC/DC (XDS110 + UniFlash)

> Nội bộ. Mục tiêu: đọc (dump) firmware DSP của module AC/DC M114 ra file .bin để phân tích.

---

## 0. Việc anh cần làm thủ công (tôi không tải được vì không có internet)

**Tải + cài TI UniFlash** trên laptop (bước duy nhất cần internet):

1. Vào **https://www.ti.com/tool/UNIFLASH** (hoặc google "TI UniFlash download").
2. Tải bản **Windows** (phiên bản mới nhất, ~300 MB). Lưu ý: cần tài khoản TI miễn phí khi download (hoặc có link trực tiếp).
3. Cài mặc định vào `C:\ti\uniflash_<version>\`.

> Không cần cài Code Composer Studio (CCS) — UniFlash đủ để đọc flash. CCS chỉ cần nếu muốn debug/decompile sâu.

---

## 1. Thiết bị cần (đã chuẩn bị danh sách trước)

| Thứ | Ghi chú |
|---|---|
| **XDS110** debug probe (USB) | hoặc board LAUNCHXL-F28379D làm nguồn XDS110 |
| Cáp JTAG **14-pin** chuẩn TI | nếu chip là F2837xD |
| Dây nối 3.3V/GND/TMS/TCK/TDI/TDO | nếu module không có header sẵn |
| Vòng ESD + máy đo | an toàn |

---

## 2. BƯỚC 0 — ĐỌC NHÃN IC DSP (bắt buộc)

Mở module AC/DC (đã LOTO + xả tụ), **đọc dòng chữ trên con DSP** (chip to nhất bo điều khiển). Báo tôi dòng chữ đó → tôi chỉnh đúng file target.

| Nhãn IC (ví dụ) | Flash | JTAG |
|---|---|---|
| `TMS320F28379D` / `F28377D` | 1MB (2×512KB bank) | 14-pin JTAG |
| `TMS320F280049` | 256KB | cJTAG 2 dây (hoặc 14-pin) |
| `TMS320F28069` | 256KB | 14-pin JTAG |

File target config đã soạn sẵn cho **F28379D** (`F28379D_XDS110.ccxml` trong thư mục này).

---

## 3. Đấu nối XDS110 → DSP (sau khi có nhãn IC + datasheet)

- Xác định chân trên DSP: **TMS, TCK, TDI, TDO, GND, 3.3V** (theo datasheet part chính xác).
- Nối vào XDS110 đúng thứ tự; **GND chung** bắt buộc; **KHÔNG cấp 5V**.
- Chỉ cấp nguồn 3.3V cho DSP (từ XDS110 hoặc rail bo); **KHÔNG cấp nguồn công suất** module.

## 4. Dump bằng UniFlash GUI (cách chính, dễ)

1. Mở **UniFlash** → **New Configuration**.
2. Chọn **Debug Probe = Texas Instruments XDS110 USB Debug Probe**; **Device = đúng chip** (theo nhãn IC).
3. **Start** → chờ UniFlash connect.
4. Vào tab **Memory** → chọn **Read/Export** → nhập địa chỉ flash (vd `0x080000`, size `0x040000` = 256KB) → **Read** → **Export** lưu `.bin`.
5. Chạy **SHA256** file dump, lưu nội bộ.

## 5. Dump bằng CLI (dslite) — tự động

Sau khi cài UniFlash, chạy script `dump-flash.ps1` trong thư mục này (chỉnh `$DsLite` tới đường dẫn `dslite.bat` thực tế):

```powershell
.\dump-flash.ps1 -Ccxml ".\F28379D_XDS110.ccxml" -OutFile ".\acdc-dsp.bin" -Start 0x080000 -End 0x0C0000
```

Script sẽ: connect XDS110 → đọc flash → ghi `.bin` → in SHA256.

---

## 6. Rủi ro — CSM (Code Security Module)

Nếu hãng Sinexcel đã bật **CSM**, UniFlash sẽ **không đọc được flash** (báo lỗi / đọc toàn 0). Khi đó cần **mật khẩu CSM 128-bit** từ Sinexcel. Test ngay bước Connect/Read là biết.

---

*Giữ nội bộ. Không nạp/sửa firmware — chỉ ĐỌC.*
