# Phiếu công việc — MỞ SSH bo điều khiển qua UART (A9-UART-SSH-C-R01)

**Trạm:** A9 — Unit 20 (PC clone DESKTOP-ODJKQ30; bo điều khiển MYIR MYC-YA157C / STM32MP157, banner `STM32MP1-C8`, IP 192.168.1.20).
**Mục tiêu:** vào root shell qua console UART → đọc/cài credential SSH → từ PC login `ssh root@192.168.1.20` để đọc rootfs/app (phục vụ chốt logic E52 + EPO).
**Đây là THAO TÁC CAN THIỆP (vượt ngoài phiếu nghe thụ động A9-UART-PASSIVE-R01):** ngắt U-Boot + login + cài key. Cần **owner duyệt**.

> ⚠️ **NGUYÊN TẮC:** chỉ đụng phần **login/SSH** của Linux. **KHÔNG** sửa/nạp firmware, **KHÔNG** đổi cấu hình app điều khiển, **KHÔNG** đụng relay/module công suất. Ghi đè duy nhất = thêm 1 dòng public key (hoặc backup `shadow` rồi `passwd`). Mọi thứ khác chỉ ĐỌC.

---

## 0. Điều kiện trước khi làm (bắt buộc tick đủ)
- [ ] **Owner (anh Hoài) duyệt** phần can thiệp này.
- [ ] **4 kênh Stop/Complete, không job HSBT chạy.** Ghi trạng thái 4 kênh NGAY TRƯỚC khi cắt nguồn (lifesync read-only). Nếu có kênh Charge/Discharge ⇒ DỪNG.
- [ ] **ContinueModule = 1** (không kênh nào Charge/Discharge). CH3 ErrRestart là trạng thái sẵn, chỉ ghi lại.
- [ ] HSBT trước khi làm: ghi trạng thái (Running).
- [ ] Lưu ý rủi ro sau power-cycle: **RTC về 2000** (log lệch mốc); có thể kênh mới kẹt **ErrRestart**; HSBT phải kết nối lại được.

## 1. An toàn điện (LOTO) — thợ có chứng chỉ
- [ ] Thợ điện có chứng chỉ **LOTO**: cắt AC tủ, khóa + thẻ.
- [ ] Chờ xả tụ; **đo 0V bus DC** trước khi mở tủ.
- [ ] Đeo **vòng ESD**.
- [ ] Chỉ mở tủ sau khi hết điện nguy hiểm.

## 2. Đấu dây UART — đủ 2 CHIỀU (khác lần nghe thụ động)
| Dây | Trạng thái |
|---|---|
| GND bo ↔ GND adapter | ✅ nối |
| TX **bo** → RX adapter | ✅ nối |
| TX **adapter** → RX **bo** | ✅ **nối thêm** (dây mới — để gõ lệnh/ngắt U-Boot) |
| VCC | ❌ **KHÔNG nối** |

- Adapter **3.3V** (không 5V). Cụm console = **cụm 2**. Baud **115200 8N1**. TX/RX chéo.

## 3. PC mở terminal
- [ ] Xác định COM port mới của adapter; mở terminal 115200 8N1.
- [ ] Bắt đầu ghi log **TRƯỚC khi bật nguồn**.

## 4. Bật nguồn + ngắt U-Boot
- [ ] Thợ gỡ LOTO, **bật tủ**. Ngay khi thấy `Hit any key to stop autoboot` (U-Boot 2020.01-stm32mp-r1) ⇒ **bấm Enter**.
- [ ] Vào prompt `STM32MP>`:

```
printenv bootcmd
printenv bootargs
setenv bootargs ${bootargs} init=/bin/sh
saveenv            # nếu env writable; nếu báo lỗi thì bỏ qua
run bootcmd        # hoặc: boot
```

> Nếu `bootargs` không nằm trong env (được dựng lúc boot) ⇒ dùng:
> `setenv bootargs console=ttySTM0,115200 root=PARTUUID=491f6117… rootwait init=/bin/sh` rồi `boot`.
> (đọc PARTUUID chính xác từ `printenv bootargs` lúc đó.)

## 5. Root shell (init=/bin/sh) — CHỈ ĐỌC trước
Kernel boot xong rơi vào shell root (không cần pass). Chạy lần lượt:
```
id
mount | grep ' / '        # xem / đang ro hay rw, squashfs hay ext4
cat /etc/passwd
cat /etc/shadow           # GHI LẠI hash root (nội bộ, KHÔNG đưa ra ngoài)
cat /etc/ssh/sshd_config | grep -iE 'permitrootlogin|passwordauthentication|pubkeyauthentication'
ls -la /root/.ssh 2>/dev/null
```

## 6. Cài public key SSH (ít xâm lấn nhất — KHÔNG đổi mật khẩu cũ)
```
mount -o remount,rw /     # nếu fail (squashfs) ⇒ xem mục 6b
mkdir -p /root/.ssh
echo 'ssh-ed25519 AAAAC3NzaC1lZDI1NTE5AAAAIB8DOheG7f27iN2Y0zcy0Nk7v+nBGMleMGuBmJTrmyx1 rb-a9-controller' >> /root/.ssh/authorized_keys
chmod 700 /root/.ssh
chmod 600 /root/.ssh/authorized_keys
sync
```
### 6b. Nếu rootfs read-only (remount rw fail)
- `mount` tìm phân vùng **writable** (overlay / /data / /home / /var) rồi cài key ở home đúng user login.
- Hoặc dùng cách **đặt pass mới** trên overlay: `passwd` (đã backup `shadow` ở mục 5). Ghi lại pass mới (nội bộ).

## 7. Reboot & xác minh
```
sync
reboot -f
```
- [ ] Từ PC: `ssh -i C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\ssh-key\rb_a9_ed25519 root@192.168.1.20`
- [ ] Xác nhận 10001/10004 (Sinexcel) mở, app BG M107 chạy.
- [ ] Trạng thái 4 kênh sau reboot = đúng như mục 0 (so sánh); HSBT kết nối lại.
- [ ] Ghi nhận RTC (dự kiến 2000), KHÔNG chỉnh.

## 8. Đầu ra
- [ ] File log console gốc + SHA256 (che pass/SN nếu lộ).
- [ ] Ghi nhận: user đăng nhập SSH, `PermitRootLogin`, phương thức auth, đường dẫn rootfs (ro/rw, squashfs/ext4).
- [ ] Private key chỉ nằm ở `ssh-key\rb_a9_ed25519` (nội bộ PC), KHÔNG đưa ra ngoài.

---

## ĐIỀU KIỆN DỪNG NGAY
1. Chưa xác định chắc chân UART (GND/TX/RX).
2. Có kênh đang chạy / ContinueModule≠1.
3. Đo thấy áp nguy hiểm còn trên bus.
4. U-Boot không cho ngắt / màn hình yêu cầu nhập gì bất thường.

## PHÂN VAI
- **Thợ điện:** LOTO, đo điện, mở tủ, đấu chân, bật-tắt nguồn.
- **Claude/agent (A9):** hướng dẫn lệnh U-Boot/shell, ghi log, xác minh SSH, SHA256.
- **Anh Hoài (owner):** duyệt phiếu, xác nhận điều kiện mục 0.
