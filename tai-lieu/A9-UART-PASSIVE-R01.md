# Phiếu công việc — ĐỌC UART THỤ ĐỘNG bo điều khiển (A9-UART-PASSIVE-R01)

**Trạm:** A9 — Unit 20 (PC clone DESKTOP-ODJKQ30; bo điều khiển MYIR MYC-YA157C / STM32MP157, banner `STM32MP1-C8`).
**Mục tiêu:** chỉ **ghi log console** của bo điều khiển trong **một lần bật nguồn**, để lấy U-Boot/kernel/rootfs, bảng phân vùng eMMC, danh sách service và mọi dòng DBC/FDCAN/CAN/SPI. **Không đọc nội dung eMMC.**
**Owner:** anh Hoài · **Ngày lập:** 28/11/2026 · **Phương án đã chọn:** A (UART thụ động) — lời anh Hoài phiên PM 28/11: *"A: UART thụ động"*.

> ⚠️ **PHẠM VI TUYỆT ĐỐI:** chỉ nghe TX của bo. **KHÔNG gõ phím, KHÔNG login, KHÔNG dừng U-Boot autoboot, KHÔNG dump eMMC, KHÔNG nối TX của adapter, KHÔNG nối VCC.** Phần điện/cơ do **thợ có chứng chỉ** làm; Claude chỉ ghi log phía PC và tóm tắt.

---

## 0. Điều kiện trước khi làm (bắt buộc tick đủ)
- [ ] Anh Hoài xác nhận **Unit 20 KHÔNG phục vụ sản xuất** trong thời gian làm.
- [ ] **Cả 4 kênh ở Stop/Complete**, không có job HSBT nào đang chạy.
- [x] Ghi trạng thái từng kênh NGAY TRƯỚC khi làm (lifesync read-only, 28/11):
  - **CH1 = Complete · CH2 = Complete · CH3 = ErrRestart (sẵn có) · CH4 = Complete** — dc-alarm = 0 cả 4.
- [x] ⚠️ **ContinueModule = 1**: **Cổng chốt PASS** — KHÔNG kênh nào Charge/Discharge. CH3 ErrRestart là trạng thái sẵn, chỉ ghi lại, KHÔNG xử lý.
- [x] HSBT trước khi làm: **Running**.
  - *Lưu ý thực hiện: đọc LẠI trạng thái kênh ngay trước khi thợ cắt nguồn (nếu đã trôi thời gian); nếu lúc đó có kênh Charge/Discharge ⇒ DỪNG.*

## 1. An toàn điện (LOTO) — thợ có chứng chỉ
- [ ] Thợ điện có chứng chỉ thực hiện **LOTO**: cắt AC cấp cho tủ, khóa + thẻ.
- [ ] Chờ **xả tụ** theo hướng dẫn tủ; **đo 0 V trên bus DC** trước khi mở.
- [ ] Đeo **vòng chống tĩnh điện** trước khi chạm bo.
- [ ] Chỉ mở tủ sau khi xác nhận hết điện nguy hiểm.

## 2. Xác định header UART debug (KHÔNG đoán chân)
- [ ] Tìm header UART debug trên **board mang SoM MYIR MYC-YA157C**. **Chụp ảnh** header + nhãn.
- [ ] **KHÔNG đoán chân.** Dùng đồng hồ: xác định **GND** (thông mass), và chân **TX của bo** (lúc CHƯA bật nguồn).
- [ ] Ghi lại: vị trí GND = ______ ; TX bo = ______ ; (mức logic kỳ vọng 3,3 V).
- [ ] ❗ Nếu **chưa chắc chắn chân ⇒ DỪNG**, chụp ảnh gửi PM/Sinexcel hỏi trước.

## 3. Đấu dây adapter USB-UART (mức 3,3 V) — CHỈ 2 DÂY
- [ ] Adapter **mức 3,3 V** (xác nhận jumper/nhãn 3V3, KHÔNG 5 V).
- [ ] Nối **đúng 2 dây**: `GND bo ↔ GND adapter` và `TX bo ↔ RX adapter`.
- [ ] **KHÔNG nối TX adapter** (⇒ không thể vô tình gửi ký tự tới bo).
- [ ] **KHÔNG nối VCC.**

## 4. PC ghi log (Claude phụ trách phần này)
- [ ] Cắm adapter vào PC; xác định COM port mới.
- [ ] Cấu hình **115200 8N1** (nếu ra rác: thử **9600 / 57600** — **chỉ đổi phía PC**, không chạm bo).
- [ ] Mở ghi log ra **file có timestamp**: `D:\A9 Charger - Khảo Sát\A9-cabinet-probe\uart-passive\uart-<ngày giờ>.log`.
- [ ] **Bắt đầu ghi TRƯỚC khi bật nguồn.**

## 5. Bật nguồn & thu log
- [ ] Thợ gỡ LOTO, **bật tủ**.
- [ ] Ghi liên tục **tới khi thấy login prompt + thêm 2 phút**.
- [ ] Dừng ghi. Tháo dây **sau khi đã LOTO lại** (hoặc để nguyên dây nếu anh Hoài cho phép).
- [ ] ❗ **DỪNG NGAY** nếu: màn hình yêu cầu nhập gì / xuất hiện prompt chờ phím dừng autoboot (chỉ để trôi, KHÔNG gõ).

## 6. Sau khi xong — kiểm tra hồi phục
- [ ] Trạng thái **4 kênh sau bật lại**: CH1 ___ CH2 ___ CH3 ___ CH4 ___ (so với mục 0).
- [ ] **HSBT kết nối lại được không?** ______
- [ ] **RTC tủ** (dự kiến reset về năm 2000): ghi lại giá trị, **KHÔNG chỉnh**: ______
- [ ] Xác nhận không kênh nào mới kẹt ErrRestart do lần tắt nguồn.

## 7. Đầu ra
- [ ] File log gốc + **SHA256**.
- [ ] Bản tóm tắt: **U-Boot / kernel / rootfs version**, **bảng phân vùng eMMC**, **các service khởi động**, **mọi dòng nhắc DBC / FDCAN / CAN / SPI**.
- [ ] **Che** mật khẩu / khóa / SN nếu xuất hiện trong log khi tóm tắt (chỉ ghi vị trí + tên tài khoản, không ghi giá trị).
- [ ] **File gốc giữ nội bộ trên máy**, KHÔNG đưa lên Drive nếu anh Hoài chưa cho.
- [ ] **Toàn vẹn chiều nghe:** log gốc KHÔNG được chứa bất kỳ thao tác gõ nào từ phía PC (đấu dây đã bỏ TX adapter nên về nguyên tắc không gửi được). Nếu thấy ký tự lạ nghi do PC gửi đi ⇒ **ghi vào mục sự cố**.

---

## ĐIỀU KIỆN DỪNG NGAY (bất kỳ điều nào)
1. Chưa xác định chắc chân UART.
2. Có kênh đang chạy (ContinueModule=1 → rủi ro kẹt).
3. Đo thấy áp nguy hiểm còn trên bus/tủ.
4. Màn hình console yêu cầu nhập bất kỳ thứ gì.

## PHÂN VAI
- **Thợ điện có chứng chỉ:** LOTO, đo điện, mở tủ, xác định/đấu chân, bật-tắt nguồn.
- **Claude (A9):** cấu hình & ghi log phía PC, tóm tắt, SHA256. KHÔNG thao tác điện, KHÔNG gõ vào console bo.
- **Anh Hoài (owner):** ký duyệt, xác nhận điều kiện mục 0, cho phép các bước có dấu *(nếu anh Hoài cho)*.

## KÝ DUYỆT
- Owner (anh Hoài): ☑ ĐỒNG Ý thực hiện theo đúng phiếu này — **duyệt trong phiên A9 ("Ký, tiến hành"), 28/11/2026.**
- Ghi chú/giới hạn thêm của owner: ______________________________________________

*(Chưa ký ⇒ chưa thực hiện bất kỳ bước nào. Claude không tự ý bắt đầu.)*
