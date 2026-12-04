# A9 — BÁO CÁO ĐÀO SÂU BẬC 6 (R06) — Giao thức RPMsg A7↔M4 (firmware CH-D7_CM4.elf)

> NỘI BỘ Red-Blue. Lập 02/12/2026. Bổ sung mảnh ghép cuối: cầu I/O M4 (OpenAMP/RPMsg) — cách A7 điều khiển CAN/SPI qua M4.

---

## 1. BẢN ĐỒ KÊNH RPMsg (FACT)

M4 tạo **6 endpoint** nhưng **cùng tên `rpmsg-tty-channel`** → Linux driver `rpmsg_tty` gán tuần tự `/dev/ttyRPMSG0..5` theo thứ tự khởi tạo:

| # | Endpoint | Callback RX | Phần cứng | /dev (Linux) |
|---|---|---|---|---|
| 0 | vcan1 | VIRT_CAN1_RxCpltCallback | **FDCAN1** | ttyRPMSG0 |
| 1 | vcan2 | VIRT_CAN2_RxCpltCallback | **FDCAN2** | ttyRPMSG1 |
| 2 | vspi1 | VIRT_SPI1_RxCpltCallback | **SPI1** | ttyRPMSG2 |
| 3 | vspi2 | VIRT_SPI2_RxCpltCallback | **SPI2** | ttyRPMSG3 |
| 4 | vspi3 | VIRT_SPI3_RxCpltCallback | SPI3* (không init) | ttyRPMSG4 |
| 5 | vspi4 | VIRT_SPI4_RxCpltCallback | **SPI4** | ttyRPMSG5 |

→ Khớp quan sát: `battery_detect` ghi `ttyRPMSG0/1` = **vcan1/vcan2 = FDCAN1/2** (bus CAN của module DC/DC).

## 2. FRAME CAN A7↔M4 (FACT)

**A7→M4 (TX, 14 byte):** `[flag][rsv][ID 29-bit BIG-ENDIAN 4B][data 8B]`
- flag bit0 = 0 classic / 1 FD. ID **luôn extended 29-bit**. FDFormat cố định classic (nhánh FD chưa hoàn thiện).

**M4→A7 (RX, 70 byte):** `[flag][rsv][ID 29-bit BE][data 64B]` (gom ≤7 frame × 70B = 490B/burst).

## 3. TỐC ĐỘ FDCAN (cần verify HSE)

- Prescaler=5, 16 TQ/bit, nguồn HSE → **bitrate = HSE/80**.
- HSE=24MHz → ~300 kbit/s; nhưng `can_dsp_*.cfg` ghi **1 Mbit/s** ⇒ nhiều khả năng HSE = 80MHz (hoặc nguồn khác). **Cần đo thực tế.**
- Sample point 12.5% (NTSEG1=1, NTSEG2=14) — bất thường, cần đối chiếu node đối diện.

## 4. SPI ẢO (vspi1-4)

- A7→M4: chunk ≤511B; bắt đầu bằng `0x7E 0x40` = giao dịch mới; đủ 1200B → SPI DMA.
- M4→A7: chunk 400B dữ liệu SPI thô.

## 5. KẾT LUẬN KIẾN TRÚC (đã khép đủ 4 tầng)

```
Pack BMS (CAN-FD 28ID) ──► G4 (V10431) ──SPI──► A7 (battery_detect)
DC/DC (CAN J1939)       ──► M4 FDCAN1/2 ──RPMsg──► A7 (libcan.so)
AC/DC (RS-485 Modbus)   ──► UART A7 ──► libdcac.so
HMI DWIN (UART) ──► A7 · relay/GPIO trực tiếp · Sinexcel TCP/UDP ──► PC
```

**M4 = cầu I/O 6 kênh** (2 CAN + 4 SPI), KHÔNG phải đường BMS (BMS đi qua G4 V10431 qua SPI). bms-sim vẫn đúng: phát BMS lên bus qua **CANET** (PC-side), G4 nhận → SPI → A7.

---

*Hết R06. Bộ báo cáo: R01–R06. Bằng chứng disasm: re-rpmsg (local).*
