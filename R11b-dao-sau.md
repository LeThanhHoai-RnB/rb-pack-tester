# R11b — Đào sâu tầng NATIVE + code sinh khoá tín hiệu (Haosen/Sinexcel)

> NỘI BỘ Red-Blue. Lập 03/12/2026. FACT = file:line. Đào: `kerneldlls\*.dll` (native), `firmware\`, `WorkBuildEdit.cs`/`BTS.cs` (khoá tín hiệu).

## 1. Lớp CAN native — CHỐT API (FACT, PE export table)

| DLL | API | Ý nghĩa |
|---|---|---|
| **`CANET_TCP.dll`** (52.736 B) | **VCI** (`VCI_OpenDevice/InitCAN/Transmit/Receive/ReadBoardInfo…`, 14 export) | CANET classic dùng **VCI_CAN_OBJ** (struct 24 B: ID u32, TimeStamp, flags, DLC, Data[8]) — DLL tự đóng gói TCP |
| **`CANFDNET.dll`** (364.544 B) | **ZCAN** (`ZCAN_TransmitFD/ReceiveFD/InitCAN…`, 34 export) | CAN-FD path dùng `ZCAN_TransmitFD` |
| **`zlgcan.dll`** (303.616 B) | **ZCAN** đầy đủ (47 export) | driver USBCAN/CANFD |

⇒ **FACT**: trạm dùng `CANET_TCP.dll` = **VCI**, tức `VCI_Transmit` nhận `VCI_CAN_OBJ` rồi DLL tự dựng khung TCP 13B. **Khung 13B nằm BÊN TRONG `CANET_TCP.dll`** (không phải ZCAN). Không có disassembler trên máy (objdump/dumpbin/capstone/pefile đều thiếu) → chưa bóc được byte TCP; **vẫn cần capture 4001-4004**.

## 2. Code SINH KHOÁ tín hiệu (trả lời R11 §2 triệt để)

### 2.1 Công thức khoá (FACT — ghép nhiều chỗ)
```
key = (boxid << 16) | (canaddr_hi << 12) | (sn & 0xFFF)
  boxid      = DBCSignals.paramclassindex >> 16      (BTS.cs:36440)
  canaddr_hi = DBCSignals.canaddr >> 16              (WorkBuildEdit.cs:8937, 10165)
  sn         = DBCSignals.sn (& 0xFFF)               (BTS.cs:36394)
```
- Với `BMS_SocActual_EST`: `sn=5`, `canaddr=65537=0x10001` → `canaddr_hi=1` → `1<<12=0x1000`; `boxid=2` (bảng thật) ⇒ `(2<<16)|0x1000|5 = 0x21005 = 135173`. **KHỚP khoá file thật.**
- ⚠ test.flow (bản rút gọn do VinFast tạo) có `paramclassindex=0` (boxid=0) nhưng vẫn giữ key 135173 ⇒ khoá sinh từ **bảng DBCSignals đầy đủ lúc nạp DBC**, không phải bảng rút gọn.

### 2.2 Biến thể khoá khác (FACT)
- `paramList[key]==10`: khoá dạng **chuỗi** `(SN | 0xA0000) + ";" + canaddr + ";" + boxid + ";" + pos` (`WorkBuildEdit.cs:10166`).
- `paramtype==1` → `|0xA0000`; `paramtype==2` → `|0xB0000`; `paramtype==0` (DBC thường) **bị bỏ qua** trong map đó (`WorkBuildEdit.cs:8923-8936`).
- `pos = paramclassindex & 0xFFFF` (`BTS.cs:36441`).

### 2.3 Khoá có đổi không?
- Đổi **sn/canaddr/boxid** (DBC khác, kênh CAN khác) → **ĐỔI**.
- Nạp lại 0x0118 với bảng khác → **ĐỔI** (vì sn/boxid/canaddr đánh lại).
- Đổi kênh test (CH1..4) → **KHÔNG** (kênh ở chMap).

## 3. Lệnh 0x0118 (nạp bảng tín hiệu) — layout (FACT)

`NetConnectHelper.cs:5181-5198`: payload = **`cmd(s16) + guid[40] + lstTemp(byte[])`**.
`lstTemp` = serialize `MapDBCFileStruct` (`BTS.cs:36385-36467`):

```
MapDBCFileStruct { short borate; byte canaddr; short bonum; MapDBCFileUnit[] units; MapDBCMapCheck[] md5; }
MapDBCFileUnit   { int msgid; short msgLen; short sgnum; MapDBCFileSingaleUnit[] signals; }
MapDBCFileSingaleUnit {
    ushort snAndMult;      // sn | 0x1000 (mux-master 'M') | 0x2000 (mux-slave 'm<N>')   BTS.cs:36394-36419
    int    Multiplexer;    // slave N (0 nếu không)
    short  start_bit;
    byte   sg_size;
    byte   orderAndvtype;  // (byte_order & 0xF) | ((value_type << 4) & 0xF0)            :36429-36430
    double factor, offset, factor1, offset1;
    byte   unitType;       // paramtype                                              :36435
    double maximum, minimum;
    byte   boxid;          // paramclassindex >> 16                                   :36440
    short  pos;            // paramclassindex & 0xFFFF                                :36441
}
```
(`md5` = `MapDBCMapCheck{index, MD5[40]}` từ `MD5Value`, `BTS.cs:36448-36466`.)

## 4. Firmware thực tế trên máy (FACT)
- `D:\A9 Charger - Khảo Sát\firmware\` chỉ có **firmware BO GIÁM SÁT** (MP157): `A99173046-…-监控板软件-CDC-MP157-CANFD(485)-V10431.bin` (89.968 B) + `firmware-G4-annotated.c` (Ghidra decompile 626 KB, base 0x08008000).
- File `.c` đó **KHÔNG chứa** `3010/3012/alarm/CRC` ⇒ **không phải firmware tủ chính** (`libnet.so` trước đây đã mất khỏi D:, chỉ còn trong `scratchpad-re-protocol\`).
- ⇒ Muốn đào tiếp firmware tủ chính: dùng `scratchpad-re-protocol\decomp\*.decomp.txt` (đã có) hoặc dump lại `libnet.so`.

## 5. Đề nghị
1. **Khung 13B TCP**: cần capture 4001-4004 (CANET cắm thật) — hoặc dump `CANET_TCP.dll` trên máy có disassembler.
2. **Khoá 135173**: đã chốt công thức; RB nên lưu key **theo tín hiệu trong profile** (không hard-code), đúng như `Cutoff.SignalKey`.
3. Muốn đào tiếp firmware tủ chính → gửi lại `libnet.so` (hoặc đường dẫn mới).
