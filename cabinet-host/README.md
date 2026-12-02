# rb-cabinet-host — App PC thay HSBT/BTS (Haosen) cho tủ Sinexcel hiện có

> **CLEAN-ROOM Red-Blue.** Giao thức tái hiện từ đặc tả **đã khảo sát** (interoperability), KHÔNG chép code Sinexcel/Haosen. Kiến trúc tổng: `../HAOSEN-REPLACEMENT-ARCH.md`.
> **AN TOÀN:** P0 **CHỈ ĐỌC** — không hiện thực lệnh GHI nào. Lệnh ghi (Start/relay/map DBC) sẽ chỉ bật ở P1+ **trên RIG có E-STOP**, không bao giờ tủ vận hành.

## Trạng thái = **P0 (nền)** — xong & verify
- **Frame codec Sinexcel** (`SxProtocol.cs`): `[0xEF×8][len u16][body][0xEE×2]`, body đọc `[00][sn][01][01][cmdLo][cmdHi][00][00]`. **Verify byte-exact** với khung `0x3020` đọc thật trên tủ A9.
- **Bề mặt lệnh** (enum `SxCmd` từ `A9-controller-feature-map`): 10001 (LifeSync/DeviceInfo…), 10004 DevGdb (0x3011/13/14/3020/3101/3102/3019). Lệnh GHI đánh dấu + **chặn dựng khung** (`SxReadable.IsWrite`).
- **Trạng thái kênh** (`ChannelStatus`) + **giải mã DC alarm** (`DcAlarm`: bit51=E52, bit60=mất nguồn…).
- **Transport** (`SxClient.cs`): `SxTcp` (đọc khung 10001/10004) + `SxLifesync` (nghe UDP 10000) + `SxLifesyncPinger` (nhịp LifeSync).
- **Monitor** (`Program.cs`): đọc version + nghe realtime, in hex + chuỗi ASCII.

## Chạy
```bash
cd cabinet-host
dotnet run -c Release --selftest              # kiểm codec (KHÔNG cần tủ) -> == PASS ==
dotnet run -c Release --monitor 192.168.1.20 --secs 15   # đọc 0x3020 + nghe realtime (CHỈ ĐỌC)
```
> `--monitor` phải chạy trên máy nối được link tủ (Ethernet 2 = 192.168.1.50 ↔ tủ .20). An toàn: chỉ gửi khung ĐỌC + nghe UDP.

## Xác minh
- `dotnet build`: **0 warning/error**. `--selftest`: **PASS** (codec vs khung thật, parse, chặn lệnh-ghi, alarm decode).

## Realtime (`SxRealtime.cs`) — PORT từ `A9-cabinet-probe/parse-rt.ps1` (TÁI DÙNG, không derive lại)
- Khung: `[0xEF×8][len@8][Ver@10][SN@11][Num@12][Idx@13][payload@14..]`. **Gói dài PHÂN MẢNH** (0x1001 ~1992B = 2 mảnh) → **ghép theo SN, Idx 1..Num** (`SxRealtime.Scan`).
- **Dispatch** `0x1001` per-channel · `0x1002` aux · `0x1004` BMS · `0x1005` value.
- **Decode1001** (offset port đúng parse-rt.ps1): ch/status/stepId/stepNum/stepType/stepRt/run/V/I/T/AC/DC alarm/alarmFlag. **BMS không-pack** = cell −1.0.
- **Verify**: `--parse A9-cabinet-probe/estop2-*/udp-raw-*.bin` cho ra **KHỚP** `realtime-*.csv` đã giải mã sẵn (CH1/2/4 Complete 5/5, CH3 ErrRestart 1/0, BMS no-pack). Dashboard real-mode bóc kênh V/I/status live.
- Dùng: `dotnet run --parse <udp-raw.bin>` (offline, verify) · `--monitor <ip>` · `--dashboard --monitor <ip>`.

## DevGdb 0x3014 (`SxGdb.cs`) — cửa sổ kênh, TÁI DÙNG gdb-info.json (không re-derive)
- Record 1202B: `[Id u16]` rồi **mảng double @ offset 2+k·8**. Values[0..5] = Vcao/Vthap/I+/I-/P+/P-.
- **Verify** (selftest #7): CH1 bóc ra `[390,320,53,−53,21000,−21000]` **khớp** `A9-cabinet-probe/A1-100802/gdb-info-*.json`.
- `0x3011/3013` (DC/AC module) = struct **kiểu hỗn hợp + vài trường INFERENCE** (JSON tự ghi chú) → **tham chiếu JSON**, không re-implement (tránh làm lại rnbc).
- Monitor đọc 0x3014 sau version và in giới hạn mỗi kênh.

## P0 còn lại → rồi P1
- **Giải mã field analog** bản ghi `0x1001` — ĐÃ port từ parse-rt.ps1 (xong). Cell `0x1004` no-pack detect (xong).
- `0x3014` cửa sổ kênh (xong, verify). Version `0x3020` (xong). Còn: `0x3101/3102` (lịch sử/oplog) nếu cần.
- **Dashboard** nối realtime đã-giải-mã (hiện mới hiện kind + no-pack) → hoàn tất "phần xem".
- **P1** (RIG có E-STOP): Pci1734Do (DAQNavi) + CANET bơm BMS + Victor + E-STOP guard.
