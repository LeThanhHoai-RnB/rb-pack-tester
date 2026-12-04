# R15 — Tiến độ tài liệu thiết kế

> Mỗi dòng: ngày · file · số FACT / INF / CHƯA BIẾT · 3 phát hiện quan trọng · câu hỏi cần trả lời.

| Ngày | File | FACT/INF/CHƯA BIẾT | 3 phát hiện quan trọng cho thiết kế R&B | Câu hỏi cần anh Hoài/Claude |
|---|---|---|---|---|
| 03/12/2026 | `D01-kien-truc-tong-the.md` | 14 / 6 / 2 | ① Trạm có **2 thế hệ phần mềm song song**: HSBT/BTS (WinForms, nói tủ 10001) + SystemPlatform (.NET6, web API 10001, MongoDB, ChargeService 20000). ② Ngoại vi PC: PCI-1734 (local) + CANET .5/.6 + Victor .3/.4:8010 + DWST5 + E-STOP COM5. ③ MongoDB TestDB 78 collection (Scheme/Instruction/Device/DBC/Eol…). | UDP 10000 dùng làm gì? HSBT_Service (đang Stopped) làm gì? |
| 03/12/2026 | `D02-giao-thuc-pc-tu-sinexcel.md` | 22 / 4 / 6 | ① Khung TX `[EF×8][len=body+6][ver][flag=sn][number][index][body][EE×2]`, RX bỏ EF/len. ② Bảng lệnh GHI đã có payload từng trường (0x0201/0202/0301/0302/0309/0401/050B); 0x0203/0211/0109/010A/0118 còn thiếu. ③ RB đã đúng 0301/0302/0401/050B; **sai** StepInfo 384 vs 320; `ChannelOp` sai layout. | StepInfo tủ nhận 320 hay 384 B? Packer byte 0x0118? |
