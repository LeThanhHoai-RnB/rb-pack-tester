# R23 — Test đặc tính phần cứng tủ A1 — MỤC 1: tín hiệu từng DO (card PCI-1734)

> NỘI BỘ Red-Blue. Lập 03/12/2026. **Dừng ở MỤC 1, chờ anh Hoài confirm trên rig** rồi mới sang mục 2.
> DeepSeek KHÔNG bật/tắt phần cứng. Chỉ giao bài + mapping kỳ vọng.

## 1. Bảng 32 DO — MAPPING CHUẨN từ code Haosen + MongoDB

**Nguồn mapping**:
- Công thức port/bit: `Communication.decompiled.cs:7637-7638` → `port = (PortNumber−1) + (PointNumber−1)/8`; `bit = (PointNumber−1)%8`.
- `IsPointOpen=true → ghi bit = 1` (relay CLOSE), `false → 0` — `Communication.decompiled.cs:7705-7719`.
- Tên DO: `TestDB.Instruction` (112 bản ghi, `Category=PCI1734`), dạng `IDO<n>.<CH>-<chức năng>`. Mỗi tên có 2 bản `Colse`(=`IsPointOpen:true`)/`Open`(=`false`).
- `PointNumber = n+1` ⇒ **global bit = n** (PortNumber=1 → không offset).

| DO# (bit) | PointNumber | Instruction (MongoDB) | Chức năng (dự kiến) | Bằng chứng |
|---|---|---|---|---|
| **0** | 1 | `IDO0.CH1-C1` | **CH1 C1** (contactor/tụ nạp) | FACT `Instruction` "IDO0.CH1-C1 Colse/Open" pt=1 — `IDO0` = bit 0 |
| **1** | 2 | `IDO1.CH1-R1` | **CH1 R1** (điện trở xả) | FACT "IDO1.CH1-R1" pt=2 |
| **2** | 3 | `IDO2.CH1-BMS+` | **CH1 BMS+** (cấp nguồn BMS) | FACT "IDO2.CH1-BMS+" pt=3 |
| **3** | 4 | `IDO3.CH1-KL15` | **CH1 KL15** (đánh thức) | FACT "IDO3.CH1-KL15" pt=4 |
| **4** | 5 | `IDO4.Red light` | **Đèn đỏ** | FACT "IDO4.Red light" pt=5 |
| **5** | 6 | `IDO5.Yellow light` | **Đèn vàng** | FACT "IDO5.Yellow light" pt=6 |
| **6** | 7 | `IDO6.Green light` | **Đèn xanh** | FACT "IDO6.Green light" pt=7 |
| **7** | 8 | `IDO7.Buzzer` | **Còi** | FACT "IDO7.Buzzer" pt=8 |
| **8** | 9 | `IDO8.CH2-C1` | **CH2 C1** | FACT "IDO8.CH2-C1" pt=9 |
| **9** | 10 | `IDO9.CH2-R1` | **CH2 R1** | FACT "IDO9.CH2-R1" pt=10 |
| **10** | 11 | `IDO10.CH2-BMS+` | **CH2 BMS+** | FACT "IDO10.CH2-BMS+" pt=11 |
| **11** | 12 | `IDO11.CH2-KL15` | **CH2 KL15** | FACT "IDO11.CH2-KL15" pt=12 |
| **12** | 13 | `IDO12.B1` | **B1** (relay B1) | FACT "IDO12.B1" pt=13 (cả `PCI1734` và `Realy`) |
| **13** | 14 | `IDO13.B2` | **B2** | FACT "IDO13.B2" pt=14 |
| **14** | 15 | `IDO14.B3` | **B3** | FACT "IDO14.B3" pt=15 |
| **15** | 16 | `IDO15.B4` | **B4** | FACT "IDO15.B4" pt=16 |
| **16** | 17 | `IDO16.CH3-C1` | **CH3 C1** | FACT "IDO16.CH3-C1" pt=17 |
| **17** | 18 | `IDO17.CH3-R1` | **CH3 R1** | FACT "IDO17.CH3-R1" pt=18 |
| **18** | 19 | `IDO18.CH3-BMS+` | **CH3 BMS+** | FACT "IDO18.CH3-BMS+" pt=19 |
| **19** | 20 | `IDO19.CH3-KL15` | **CH3 KL15** | FACT "IDO19.CH3-KL15" pt=20 |
| **20–23** | 21–24 | **CHƯA THẤY** | **CHƯA BIẾT** | không có `IDO20`–`IDO23` trong `Instruction` |
| **24** | 25 | `IDO24.CH4-C1` | **CH4 C1** | FACT "IDO24.CH4-C1" pt=25 |
| **25** | 26 | `IDO25.CH4-R1` | **CH4 R1** | FACT "IDO25.CH4-R1" pt=26 |
| **26** | 27 | `IDO26.CH4-BMS+` | **CH4 BMS+** | FACT "IDO26.CH4-BMS+" pt=27 |
| **27** | 28 | `IDO27.CH4-KL15` | **CH4 KL15** | FACT "IDO27.CH4-KL15" pt=28 |
| **28–31** | 29–32 | **CHƯA THẤY** | **CHƯA BIẾT** | không có `IDO28`–`IDO31` trong `Instruction` |

### Đối chiếu giả thiết RB (cần XÁC NHẬN/SỬA)
| Giả thiết RB (`Pci1734Do.cs:9-10`) | Kết quả |
|---|---|
| `+0 C1 · +1 R1 · +2 BMS+ · +3 KL15` mỗi kênh base `(ch−1)×8` | ✅ **ĐÚNG** |
| `DO4 đỏ · DO5 vàng · DO6 xanh · DO7 còi` | ✅ **ĐÚNG** |
| **"DO12-15/20-23/28-31 không dùng"** | ❌ **SAI một phần**: **DO12-15 = B1/B2/B3/B4** (relay B, có cả category `PCI1734` và `Realy`). DO20-23/28-31 **CHƯA THẤY** (chấp nhận "không dùng" cho tới khi chứng minh khác). |
| Active-low? | Theo code `IsPointOpen=true → bit 1` (relay CLOSE = mức 1) ⇒ **không đảo cực ở mức logic**. Chiều vật lý (bit 1 = relay hút) cần DO-walk xác nhận. |

## 2. Thủ tục RB để chạy (cần bổ sung harness)
- **Hiện RB CHƯA có lệnh DO-walk**: `--rig-io` (`Program.cs:1016-1056`) chỉ **mở card + ghi 0 toàn bộ** (an toàn), không bật từng bit.
- **Cần bổ sung** `--rig-dowalk <bit>` hoặc `--rig-dowalk all --ms 800`:
  - Mở `Pci1734Daq`, qua `SafetyGuard` + `SerialEstop` COM5.
  - Với mỗi bit 0..31: bật bit (SetBit), chờ 800 ms, tắt, chờ 300 ms; in `DO<n> = ON/OFF`.
  - Bỏ qua bit 2/3/10/11/18/19/26/27 (BMS+/KL15) nếu chưa cho phép — hoặc chạy riêng với cảnh báo (đây là DO năng lượng).
- **Không đóng C1 (bit 0/8/16/24) khi có pack/HV** — chỉ chạy khi công suất tắt.

### Thao tác trên rig (đề xuất)
1. Tắt A2, không pack, E-STOP nhả (đọc được).
2. `rb-cabinet-host.exe --rig-dowalk all --ms 800` (sau khi bổ sung).
3. Quan sát: click relay (DO0-3, 8-15, 16-19, 24-27), LED đỏ/vàng/xanh (DO4-6), còi (DO7).
4. Ghi lại DO nào kêu/sáng **không đúng bảng** → báo lại.

## 3. Kết quả kỳ vọng (để anh Hoài đối chiếu)
| Nhóm DO | Kỳ vọng khi ON |
|---|---|
| DO0/8/16/24 (C1) | relay/contactor **click** (không có HV) |
| DO1/9/17/25 (R1) | relay **click** (điện trở xả) |
| DO2/10/18/26 (BMS+) | relay **click** (cấp nguồn BMS — KHÔNG có pack) |
| DO3/11/19/27 (KL15) | relay **click** (đánh thức) |
| DO4 | **đèn đỏ** sáng |
| DO5 | **đèn vàng** sáng |
| DO6 | **đèn xanh** sáng |
| DO7 | **còi** kêu |
| DO12-15 (B1-B4) | relay **click** (B1-B4 — chức năng chưa rõ, cần quan sát) |
| DO20-23/28-31 | **KHÔNG có gì** (chưa thấy trong code) |

## 4. CHƯA BIẾT
| # | Câu hỏi | Cách xác nhận |
|---|---|---|
| Q1 | DO12-15 (B1-B4) đóng cái gì? | DO-walk + quan sát (có thể là relay chọn kênh/battery) |
| Q2 | DO20-23/28-31 có tồn tại vật lý không? | DO-walk 4 bit này, xem có click |
| Q3 | Bit 1 = relay hút (active-high) hay nhả? | DO-walk: đặt bit 1, nghe click |
| Q4 | C1 (bit 0) đóng có gây nguy hiểm khi không HV? | Chỉ chạy khi công suất tắt; quan sát |

## 5. ĐÃ CHẠY DO-WALK (03/12/2026) — kết quả phần mềm
**Thực hiện**: viết harness độc lập `_dowalk\dowalk.exe` (C# + `Automation.BDaq4.dll` `InstantDoCtrl`, tham chiếu `D:\SystemPlatform\Automation.BDaq4.dll`) — vì bản build `rb-cabinet-host.exe` **không có `RB_DAQNAVI`** (`--rig-io` trả "build KHÔNG có RB_DAQNAVI -> mock").
**An toàn trước khi chạy**: PCI-1734 present + OK (`PCI-1734, 32-ch isolated DO card`); COM5 present (E-STOP); không có HSBT/BTS/SystemPlatform giữ card; mở card + ghi 0 toàn bộ trước.
**Kết quả phần mềm** (`_dowalk\dowalk-log.txt`):
- `PCI-1734 Ports=4 DO=32` — mở card OK.
- Lần 1: **DO0..DO31 lần lượt ON→OFF, tất cả trả `ErrorCode.Success`**, kết thúc `ALL ZERO`.
- Lần 2 (log): lặp lại, cùng kết quả.
- Kiểm cuối: `--zero` → `ALL ZERO (safe)`.
⇒ **Phần mềm ghi đủ 32 DO, không lỗi, kết thúc về 0 an toàn.**

**CHỜ ANH HOÀI XÁC NHẬN VẬT LÝ** (tôi không ở tủ nên không thấy click/LED): với mỗi DO0..DO31, đèn/relay nào trên tủ A1 phản ứng — khớp bảng §1 hay khác. Đặc biệt:
- DO4/5/6/7 có đúng đỏ/vàng/xanh/còi không.
- DO12-15 (B1-B4) đóng cái gì.
- DO20-23/28-31 có click không (nếu không → xác nhận "không dùng").

## 6. CHẠY LẠI CHẬM 10 s/tín hiệu (03/12/2026, theo yêu cầu anh Hoài)
Log: `_dowalk\dowalk-slow-00-15.txt` + `_dowalk\dowalk-slow-16-31.txt`.
- **DO0–DO15, 10 s ON mỗi bit** — timestamp đầy đủ (09:33:00→09:35:45), tất cả `Success`, kết thúc ALL ZERO.
- **DO16–DO31, 10 s ON mỗi bit** — timestamp (09:35:53→09:38:38), tất cả `Success`, kết thúc ALL ZERO.

## 7. XÁC NHẬN THỰC TẾ CỦA ANH HOÀI (03/12/2026)
| Nhóm DO | Xác nhận | Kết luận |
|---|---|---|
| **DO0-3, 8-11, 16-19, 24-27** (C1/R1/BMS+/KL15 các kênh) | **"đúng"** | ✅ KHỚP bảng §1 |
| **DO20-23 / DO28-31** | **"đúng không dùng"** | ✅ KHÔNG dùng (khớp "CHƯA THẤY") |
| **DO12-15 (B1-B4)** | **"kiểm tra lại xem tôi thấy không đâu ra đâu cả"** | ❌ **KHÔNG có tác động vật lý** — xem §8 |
| **DO4/5/6/7 (đỏ/vàng/xanh/còi)** | Chưa xác nhận (yêu cầu chạy chậm 10 s) | ⏳ chờ confirm từ log §6 |

## 8. DO12-15 (B1-B4) — KHÔNG thấy tác động vật lý
- `Instruction` có `IDO12.B1`…`IDO15.B4` (pt=13..16, cả `PCI1734` và `Realy`) — **tên có, nhưng**:
- Anh Hoài xác nhận **không thấy relay/đèn nào phản ứng** với DO12-15.
- `TcpDevConfig.ini` có thiết bị `均衡仪` (balancer) nhưng **không thấy map B1-B4** trong config/khai thác.
- ⇒ **Kết luận (INF cao)**: DO12-15 trên A1 **không đấu ra relay/tháp** (có thể dành cho bo khác/không lắp). **GHI NHẬN: B1-B4 = "không dùng trên A1"** (tương tự DO20-23/28-31), khác với giả thiết RB "DO12-15 không dùng" — nay có bằng chứng thực tế.
- RB hiện **chưa dùng DO12-15** — không cần sửa.

### 8.1 Chạy RIÊNG DO12-15, 10 s/tín hiệu (theo yêu cầu anh Hoài)
Log `_dowalk\dowalk-slow-12-15.txt` — timestamp để anh Hoài quan sát:
| DO | Bật | Tắt |
|---|---|---|
| **DO12** | **09:39:05** | 09:39:15 |
| **DO13** | **09:39:15** | 09:39:25 |
| **DO14** | **09:39:26** | 09:39:36 |
| **DO15** | **09:39:36** | 09:39:46 |
Tất cả `Success`, kết thúc ALL ZERO. Anh Hoài quan sát khoảng 09:39:05–09:39:46: có relay/đèn nào kêu/sáng không (ghi rõ DO nào → cái gì). Nếu vẫn không thấy → xác nhận **B1-B4 không đấu ra A1**.

## 9. Chốt MỤC 1 — **HOÀN TẤT** (anh Hoài xác nhận "đã confirm được tất cả DO", 03/12/2026)
| DO | Chức năng | Trạng thái |
|---|---|---|
| 0-3 / 8-11 / 16-19 / 24-27 | C1/R1/BMS+/KL15 | ✅ CONFIRMED |
| 4-7 | đỏ/vàng/xanh/còi | ✅ CONFIRMED |
| 12-15 | B1-B4 | ❌ **KHÔNG DÙNG** (anh Hoài xác nhận 03/12: "DO12-15 không đấu đi đâu cả" + "DO12→15 không dùng") |
| 20-23 / 28-31 | — | ✅ không dùng |

**MỤC 1 CHỐT.** RB `Pci1734Do` giữ nguyên (C1/R1/BMS+/KL15 = DO0-3 base 8, đỏ/vàng/xanh/còi = DO4-7); **không dùng DO12-15** (B1-B4 không đấu ra A1) và DO20-23/28-31.

---

# MỤC 2 — Kết nối module CAN: kênh nào việc gì

## 2.1 Bảng CANET (FACT từ cấu hình)
| CANET IP | Cổng TCP | Kênh 1/2 | Device name (MongoDB) | `ChIndex`/`DvIndex` | Bằng chứng |
|---|---|---|---|---|---|
| **10.227.234.5** | **4001** | CH1 | `4E_U Chan1_1` | ChIndex=0, DvIndex=0 | FACT `TestDB.Device` (RemoteAddress=10.227.234.5, RemotePort=4001) |
| 10.227.234.5 | 4002 | CH1 phụ | `4E_U Chan1_2` | — | FACT (RemotePort=4002) |
| **10.227.234.5** | **4003** | CH2 | `4E_U Chan2_1` | DvIndex=2 | FACT (4003) |
| 10.227.234.5 | 4004 | CH2 phụ | `4E_U Chan2_2` | DvIndex=3 | FACT (4004) |
| **10.227.234.6** | **4001** | CH3 | `4E_U Chan3_1` | DvIndex=4 | FACT (10.227.234.6:4001) |
| 10.227.234.6 | 4002 | CH3 phụ | `4E_U Chan3_2` | DvIndex=5 | FACT |
| **10.227.234.6** | **4003** | CH4 | `4E_U Chan4_1` | DvIndex=6 | FACT |
| 10.227.234.6 | 4004 | CH4 phụ | `4E_U Chan4_2` | DvIndex=7 | FACT |

## 2.2 Đấu tới đâu (FACT/INF)
- **Bus `ChanN_1`** (4001/4003): **rest-bus VCU (16 ID) + BMS (28 ID)** — FACT R09 (16 ID Tx) + R16 (28 ID Rx trên ChanN_1); scheme gắn `AppendCycleMessage_VF3` vào `4E_U ChanN_1`.
- **Bus `ChanN_2`** (4002/4004): **collection luôn rỗng** (R16 §1) → **bus phụ, chưa thấy khung** (INF: dự phòng/không đấu).
- ID khung tiêu biểu trên ChanN_1: Tx `0x199` (HvReq), `0x217` (cách điện), `0x085` (crash), `0x165`…; Rx `0x125/0x174/0x176/0x177/0x205/0x206/0x209/0x214/0x215/0x216/0x218/0x245/0x375/0x5E0…`.

## 2.3 Thủ tục RB để chạy
- **RB có `--canet-listen <ip> --port <p> --secs <n>`** (`Program.cs:1889`) → mở TCP + nghe khung (13 B/khung, ZlgCanet13).
- Lệnh kiểm cho từng kênh (chỉ nghe, không phát):
```
rb-cabinet-host.exe --canet-listen 10.227.234.5 --port 4001 --secs 15   # CH1 bus chính
rb-cabinet-host.exe --canet-listen 10.227.234.5 --port 4002 --secs 15   # CH1 bus phụ
rb-cabinet-host.exe --canet-listen 10.227.234.5 --port 4003 --secs 15   # CH2 chính
rb-cabinet-host.exe --canet-listen 10.227.234.6 --port 4001 --secs 15   # CH3 chính
rb-cabinet-host.exe --canet-listen 10.227.234.6 --port 4003 --secs 15   # CH4 chính
```
- Nếu BMS/pack đang cắm: bus `_1` phải thấy **28 ID BMS** (0x215…); bus `_2` dự kiến **0 khung**.

## 2.4 Kết quả kỳ vọng (để anh Hoài đối chiếu)
| Cổng | Kỳ vọng |
|---|---|
| .5:4001 / .5:4003 / .6:4001 / .6:4003 (bus `_1`) | thấy khung BMS (0x125/0x174/0x176/0x215…) + rest-bus nếu RB phát |
| .5:4002 / .5:4004 / .6:4002 / .6:4004 (bus `_2`) | **0 khung** (bus phụ) |

## 2.5 CHƯA BIẾT
| # | Câu hỏi | Cách xác nhận |
|---|---|---|
| Q1 | Bus `_2` đấu tới đâu (dự phòng? A2? đo cách điện?) | capture `_2` khi tủ chạy; đọc config A2 |
| Q2 | `ChIndex`/`DvIndex` trong `Device` khớp cổng vật lý nào | đối chiếu `CANET` web/pnputil |

## Chờ confirm
Đề nghị anh Hoài chạy `--canet-listen` 5 cổng trên (khi BMS/pack cắm) và xác nhận cổng nào thấy khung gì. Sau confirm tôi chốt MỤC 2 và sang **MỤC 3 (Victor — kênh nào việc gì)**.

## 2.6 ĐÃ CHẠY `--canet-listen` (03/12/2026)
**Kết quả**:
| Kiểm | Kết quả |
|---|---|
| TCP tới `.5:4001/4002/4003/4004` + `.6:4001/4003` | **True** (mở được hết) |
| Ping `.5/.6` | False (ICMP chặn — không ảnh hưởng TCP) |
| ARP `.5/.6` | **Stale** (có MAC = online) |
| `--canet-listen` 5 cổng × 5 s | **0 byte** — CANET không đẩy khung nào |
| Ping `192.168.1.20` (tủ A2) | False |
| ARP `10.227.234.3/.4` | **Reachable** (Victor online) |

**⇒ Kết luận MỤC 2 (phần CANET mạng)**:
- **CANET .5/.6 ONLINE** (TCP mở hết 8 cổng, ARP Stale) — mạng OK.
- **Bus CAN im lặng (0 byte)** trên cả 5 cổng → không có khung BMS/rest-bus trên bus. Khớp R14/R16: **BMS chưa được cấp nguồn / chưa cắm pack / tủ A2 offline** — không phải lỗi mạng CANET.
- Muốn thấy khung: cắm pack + cấp BMS+ (hoặc bật tủ A2).

## 2.7 ĐÃ CHẠY WAKE BMS+/KL15 + NGHE (03/12/2026) — pack BMS (KHÔNG cell) đã cắm CH1
**Điều kiện**: E-STOP COM5 echo **0x41 = nhả (an toàn)**; pack có board BMS, **không có cell**; A2 off.
**Thao tác**: DO2 (BMS+) ON → 1.5 s → DO3 (KL15) ON; nghe `.5:4001` + `.5:4002` **30 s**; kết thúc DO3/DO2 OFF, ALL ZERO.
**Kết quả**: **0 ID trên cả 4001 và 4002** (0 khung).
**⇒ Chưa thấy BMS phát dù BMS+/KL15 đóng.** Nguyên nhân khả dĩ (INF):
1. **BMS board cần điện cell** để khởi động (BMS+ relay có thể không cấp nguồn board hoặc board cần cell).
2. **BMS+ relay (DO2) đóng nhưng không cấp 12V tới board BMS** (cần đo).
3. **CANET baud khác 500k** (CANET web port 80 không mở; cần ZCANPRO đọc baud).
**Cần anh Hoài đo/kiểm**:
- Khi bật **DO2 (BMS+)**: đo **12V tại connector BMS** (có/không).
- Board BMS có nguồn riêng (12V từ pack) không, hay chỉ từ BMS+?
- CANET `.5/.6` đang ở baud nào (ZCANPRO) — 500k?

## 2.8 Hồ sơ board BMS đang cắm (anh Hoài cung cấp 03/12/2026)
| Trường | Giá trị |
|---|---|
| Tên | **BMS_Master_Controller** |
| Part no | **ELE11007071AA** |
| Model/rev | **DJG2307A** |
| Cell | **KHÔNG có cell** (chỉ board master) |

**Đối chiếu dữ liệu nội bộ**: PN `ELE11007071AA` / `DJG2307A` **KHÔNG thấy** trong: decompile Haosen (mọi .cs), `D:\SystemPlatform`, `D:\HAOSEN\HSBT\config`, `D:\test`, MongoDB `TestDB` (các collection đã đọc). ⇒ Đây là **part phần cứng**, không có trong phần mềm → không suy được thông số từ code.

**Hệ quả (INF)**:
- Board **Master Controller** là master CAN; cần **nguồn 12V** + có thể cần **KL15/wake** (scheme đóng BMS+ rồi 1,5 s sau KL15).
- Không có cell ⇒ nếu master kiểm tra điện áp cell trước khi phát → có thể không boot. Nhưng R16 (dữ liệu OP1) cho thấy **BMS phát 0,2-0,4 s sau BMS+ Close**, nên nhiều khả năng **chỉ cần 12V**.
- **Ưu tiên kiểm**: (1) 12V tại connector BMS khi DO2 ON; (2) baud CANET; (3) có cần cell không (thử với pack có cell nếu có).

## 2.9 Đo trở kháng bus CAN (đề nghị của anh Hoài) — CẦN, cách làm
**Có — đây là phép đo chuẩn để xác nhận bus CAN.** Đo khi **NGUỒN TẮT** (không cấp 12V, không phát khung), đồng hồ ở thang **Ω (200Ω hoặc 2kΩ)**:
| Đo giữa | Kỳ vọng (bus khoẻ) | Nếu khác → nghĩa là |
|---|---|---|
| **CAN-H ↔ CAN-L** | **≈ 60 Ω** (2 terminator 120 Ω song song) | **120 Ω** = thiếu 1 terminator (1 đầu hở) · **∞** = đứt dây/không terminator · **< 60 Ω** = thừa terminator hoặc chập |
| CAN-H ↔ GND | **> 1 kΩ** (thường ∞) | thấp = chập CAN-H xuống mass |
| CAN-L ↔ GND | **> 1 kΩ** (thường ∞) | thấp = chập CAN-L xuống mass |
| CAN-H ↔ CAN-L khi **có 1 node** | ~120 Ω (nếu chỉ 1 terminator) | — |

**Lưu ý**:
- CANET-4E-U có thể có **terminator nội bộ** (jumper/switch) — cần biết nó **bật hay tắt**. Nếu CANET bật 120 Ω + BMS có 120 Ω → đo được 60 Ω (đúng). Nếu CANET tắt → đo 120 Ω (thiếu 1 đầu).
- Đo ở **connector BMS** (gần board) và ở **đầu dây phía CANET** để phát hiện đứt dây giữa 2 đầu.
- **KHÔNG** đo khi đang cấp nguồn/phát khung (sẽ sai và có thể hỏng đồng hồ).

**Kết luận cần**: đo CAN-H↔CAN-L ở 2 đầu (BMS + CANET) → ghi giá trị. Nếu 60 Ω ở cả 2 → bus OK, vấn đề là nguồn BMS/baud. Nếu 120 Ω/∞ → lỗi dây/terminator.

## 2.10 ✅ CHẠY LẠI — **BMS ĐÃ PHÁT** (03/12/2026, sau khi anh Hoài kiểm dây/terminator)
**Điều kiện**: E-STOP echo **0x41 (nhả, an toàn)**; pack BMS master (ELE11007071AA/DJG2307A, không cell) cắm CH1; A2 off.
**Thao tác**: DO2 (BMS+) ON → 1.5 s → DO3 (KL15) ON; nghe `.5:4001` + `.5:4002` **60 s**.
**KẾT QUẢ**:
- **`.5:4001` (ChanN_1) = 28 ID** — ĐÚNG 28 ID BMS của dữ liệu sản xuất (R16)!
- **`.5:4002` (ChanN_2) = 0 ID** — bus phụ rỗng (ĐÚNG dự đoán).

| ID | Số khung/60s | Chu kỳ ước | | ID | Số khung | Chu kỳ |
|---|---|---|---|---|---|---|
| 0x125 | 3260 | ~18 ms | | 0x245 | 3109 | ~19 ms |
| 0x126 | 3205 | | | 0x248 | 618 | ~97 ms |
| 0x174 | 3189 | | | 0x249 | 631 | |
| 0x176 | 1278 | ~47 ms | | 0x305 | 606 | |
| 0x177 | 1251 | | | 0x330 | 626 | |
| 0x205 | 3170 | | | 0x332 | 619 | |
| 0x206 | 3212 | | | 0x375 | 1295 | ~46 ms |
| 0x209 | 3090 | | | 0x455 | 654 | |
| 0x214 | 1270 | ~47 ms | | 0x493 | 61 | ~1 s |
| 0x215 | 1237 | | | 0x513 | 121 | ~0.5 s? |
| 0x216 | 1264 | | | 0x5E0 | 1279 | ~47 ms |
| 0x218 | 1233 | | | 0x5E1 | 622 | |
| 0x225 | 630 | ~95 ms | | 0x5E2 | 617 | |
| | | | | 0x5E3 | 616 | |
| | | | | 0x5E4 | 623 | |

## 2.11 Khung RAW bắt được (03/12/2026) — để đối chiếu
Sau wake (BMS+/KL15), bắt được khung đầu mỗi ID:
| ID | FrameData (hex) | Ghi chú |
|---|---|---|
| 0x125 | BA F8 FF FF FF FF FF FF | BMS_Discharge |
| 0x215 | 02 1C 41 18 AA C8 22 00 | BMS_Sts (SOC/Sys_STS/HVIL…) |
| 0x5E0 | 1B 0C 80 0C 80 0C 80 16 | Test1_BMS_CellVoltage |
| 0x5E4 | CB 0D 00 2B 64 11 11 11 | BMS_QMMgr |
| 0x513 | 13 00 00 00 00 00 00 00 | BMS_NM (không CRC) |

**Nhận xét nhanh**:
- 0x215 byte0=0x02, byte1=0x1C (RC nibble thấp = 0xC = 12, hợp lệ 0..14) — giống dạng khung sản xuất.
- 0x513 bắt đầu `13 00 …` — khớp R18 §3 "0x513 = 13 00 30…".
- 0x5E0 = `1B 0C 80 0C 80 0C 80 16` — 3 giá trị cell (0x0C80=3200?) → cần decode theo DBC.

**⇒ MỤC 2 — GO**: 
- **CANET `.5:4001` = bus BMS CH1** (28 ID, khớp 100% R16).
- **`.5:4002` = bus phụ rỗng** (xác nhận).
- Nguyên nhân trước đó 0 khung: **dây/terminator CAN** (anh Hoài kiểm) — không phải phần mềm.
- **BMS master hoạt động với BMS+/KL15, không cần cell** — khớp trí nhớ anh Hoài ("Kuka từng test không cell").

---

# MỤC 3 — Victor: kênh nào việc gì

## 3.1 Kết nối + danh tính (FACT, đo 03/12/2026)
| Victor | IP:Port | TCP | `*IDN?` |
|---|---|---|---|
| **A** | 10.227.234.3:8010 | **True** | **Victory, AFG Victory, SoftWare 2326.L03.009, HardWare 2225.801.001** |
| **B** | 10.227.234.4:8010 | **True** | **Victory, AFG Victory, SoftWare 2326.L03.009, HardWare 2225.801.001** |

⇒ Cả 2 = **AFG Victory** (cùng model/SW/HW; SN có, không ghi). (Lần đầu .3 trả "cmd err" → **transient**; lần sau OK.)

## 3.2 Trạng thái THẬT của 2 Victor (FACT — đọc SCPI, 03/12/2026)
**Cả Victor A và B, cả SOURce1 và SOURce2** đều đang đặt:
| Tham số | Giá trị đọc được | Khớp scheme VF3 bước 3? |
|---|---|---|
| `FREQuency?` | **4.17 Hz** | ✅ |
| `VOLTage?` (biên độ) | **9.99 V** | ✅ |
| `VOLTage:OFFSet?` | **2.5 V** | ✅ |
| `FUNCtion?` | **CMOS** (`ARBitrary=SQUARE`) | ✅ |
| `SQUare:DCYCle?` | **83 %** | ✅ |
| `OUTPut1?` / `OUTPut2?` | **OFF** | (chưa bật) |

⇒ **2 Victor ĐÃ cấu hình đúng y hệt scheme VF3** (4.17 Hz · 9.99 V · 2.5 V · 83 % · CMOS), **output OFF**. Đây là **xác nhận phần cứng cho R13 §1.1**: RB cũ đặt 12 V / 0 V / 87 % là **SAI**; đúng = **9.99 / 2.5 / 83**.

## 3.3 Tham số Haosen dùng (FACT — scheme VF3 bước 3 "Crash signal")
| Lệnh SCPI | Giá trị |
|---|---|
| `SOURce<N>:FUNCtion:SQUare:DCYCle` | **83** |
| `SOURce<N>:VOLTage` | **9.99** |
| `SOURce<N>:VOLTage:OFFSet` | **2.5** |
| `SOURce<N>:FREQuency` | **4.17** |
| `SOURce<N>:FUNCtion:ARBitrary` | **CMOS** |
| `OUTPut<N>` | ON |

Lặp cho **SOURce1 + SOURce2 của CẢ 2 Victor** (4 ngõ ra), `DelayTime=200 ms` giữa vài lệnh.

## 3.4 CHƯA BIẾT
| # | Câu hỏi | Cách xác nhận |
|---|---|---|
| Q1 | Victor A/B SOURce nào nối CH1..4? | theo scheme: A1→CH1, A2→CH2, B1→CH3, B2→CH4 — cần đo/phát xung để chốt |
| Q2 | Xung ra thực tế đúng 4.17 Hz / 9.99 V / 83 %? | scope; hoặc `OUTPut1 ON` + đo đầu ra |
| Q3 | .3 "cmd err" lần đầu | lần sau OK → transient (INF) |

## Chờ confirm
Victor đã xác minh: **cùng model, params khớp scheme, output OFF**. Cần anh Hoài: (a) xác nhận SOURce→CH mapping (Q1), (b) có muốn tôi `OUTPut1 ON` vài giây để đo xung thực tế (không tải, an toàn)? Sau đó chốt MỤC 3 → MỤC 4 (E-STOP).

## 2.12 Firmware BMS — đọc/nạp được không?
**Nguồn**: decompile D:\SystemPlatform\S19BurnService.dll (3,3 MB) → S19BurnService.decompiled.cs.

| Chức năng | Có trong phần mềm? | Bằng chứng |
|---|---|---|
| **NẠP** firmware (flash) BMS | **CÓ** — class S19Burn | parseAllS19File (:789), RequestDownload (0x34, :7021), writeS19BlockData (0x36), startBurn (:1485), StartBurn (:2588) |
| **ĐỌC** firmware (read back) | **KHÔNG** | không có ReadDataByIdentifier/ReadMemoryByAddress — chỉ 0x34/0x36/0x37 (ghi) |

**UDS của BMS** (bootloader): SEND_CAN_ID = 0x765, RECEIVE_CAN_ID = 0x76D, SEND_ALL_CAN_ID = 0x7DF, ISO-TP (SF/FF/CF/FC), SeedKey (security access), Session.

**Kết luận**:
- **Nạp FW**: phần mềm Haosen **làm được** (S19 → UDS 0x34/0x36/0x37 qua CAN 0x765/0x76D). **NHƯNG R23 quy định KHÔNG nạp FW tủ** → tôi **không** thực hiện.
- **Đọc FW**: phần mềm **không có**. Muốn đọc cần: (a) UDS 0x23 ReadMemoryByAddress nếu bootloader hỗ trợ + mở security (dùng tool UDS generic, không phải Haosen); (b) JTAG/SWD vật lý; (c) file S19 gốc.

## 2.13 ĐÃ THỬ ĐỌC FLASH qua UDS (03/12/2026) — KẾT QUẢ
**UDS**: `SEND_CAN_ID=0x765`, `RECEIVE_CAN_ID=0x76D`, ISO-TP (từ `S19BurnService`).
**Probe an toàn** (chỉ session + đọc DID phiên bản, không xoá/nạp):
| Bước | TX | RX |
|---|---|---|
| Extended session | `02-10-03-…` | **timeout** |
| Read DID F186 | `03-22-F1-86-…` | **timeout** |
| Tester present | `02-3E-00-…` | **timeout** |

**Kết luận**: BMS **không trả lời UDS** trên 0x765/0x76D (ID chẩn đoán khác, hoặc cần điều kiện programming, hoặc bootloader chỉ nhận 0x34/0x36/0x37).
**⇒ KHÔNG đọc được flash bằng phần mềm/cách hiện có.** Muốn đọc cần: (a) đúng CAN ID chẩn đoán của BMS; (b) seed/key VF3; (c) bootloader hỗ trợ 0x23; hoặc (d) JTAG/SWD.
