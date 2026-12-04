# R03 — SPEC nối đuôi 2 lệnh GHI (hoàn tất chuỗi Start byte-exact)

> Nối tiếp R02. Lập 02/12/2026. Chỉ SPEC (offset/thuật toán/thứ tự/bitmask), không chép source.
> Endian little-endian. `double` = 2 word (lo rồi hi) trên wire. "wire offset" = từ `requestBuffer+2`.
> Nguồn: objdump đầy đủ `scratchpad-re-protocol\disasm\r03_tail_dump.txt` (addStep @0x29280→0x2aa90, writeDbcConfig @0x1d18c→0x1dc0c).

---

## 1. `0x0202` addStep — ĐUÔI STEP (hoàn chỉnh)

Header cố định (đã biết): `guid[40]` · `stepnum:int@40` · `stepname:int@44` · `count:int@48`. Từ offset 52 là **`count` bước**, mỗi bước có cấu trúc biến-length sau:

### 1.1 Mỗi Step (step-relative)
| off | field | kiểu | size |
|---|---|---|---|
| 0 | stepnum | int | 4 |
| 4 | *(dự trữ, không dùng)* | — | 4 |
| 8 | stepname | uchar | 1 |
| 9 | StepParam1 | StepParam | 16+8·n₁ |
| … | StepParam2/3/4 | StepParam | 16+8·nᵢ |
| + | cutoffcondnum | uchar | 1 |
| + | Cutoff[cutoffcondnum] | Cutoff | 26+8·nᵢ |
| + | cyclenum | uint | 4 |
| + | recordcondnum | uchar | 1 |
| + | Record[recordcondnum] | 9 mỗi | 9·recordcondnum |
| + | ext.count | int | 4 |
| + | ext sections | count × (8+len) | var |

### 1.2 StepParam — FACT
| off | field | kiểu | size | ghi chú |
|---|---|---|---|---|
| 0 | number | int | 4 | **cũng là số phần tử value** |
| 4 | type | int | 4 | |
| 8 | ratio | double | 8 | |
| 16 | value | double[number] | 8·number | **inline, không có con trỏ/count riêng** |

→ **StepParam wire = 16 + 8·number** (không phải 20 B như struct memory; `value` là mảng inline cỡ `number`).

### 1.3 Cutoff — FACT (⚠️ wire KHÁC memory)
| off | field | kiểu | size | ghi chú |
|---|---|---|---|---|
| 0 | type | int | 4 | |
| 4 | **comparison(bit0-3) + relate(bit4-7)** | uchar | 1 | **2 nibble gộp 1 byte** (memory tách 2 bool) |
| 5 | jump | uchar | 1 | |
| 6 | step | int | 4 | |
| 10 | number | int | 4 | **số phần tử value** |
| 14 | valueType | int | 4 | |
| 18 | valueratio | double | 8 | |
| 26 | value | double[number] | 8·number | **biến-length theo number, KHÔNG cố định 32** |

→ **Cutoff wire = 26 + 8·number** (memory 283 B với value[32] cố định; wire nén: gộp 2 bool, value theo number, thứ tự jump/step đưa lên trước number).

### 1.4 Record — FACT (như R02)
9 B = `{type:char@0, value:double@1}`.

### 1.5 Extended — FACT (format tagged-section)
`ext.count:int` rồi **count** section, mỗi section = `tag_id:int + length:int + content[length]` (tiến 8+length).

| tag | field | wire content |
|---|---|---|
| 0x0b | vecExDcirTime (append) | 1 double (8 B) |
| 0x11 | vecExDcirTime (batch) | count:int + count×8 B double |
| 0x0e | matrixLimit | matrixNumber:int + matrixNumber×**12 B** `{id:int@0, time:double@4}` |
| 0x10 | matrixLimit ratio | mỗi phần tử **17 B** `{ratioType:uchar@0, ratioSet:double@1, ratioIndex:int@9 (nếu ratioType≠0) hoặc ratioValue:double@9 (nếu =0)}` |
| 0x0f | contControl | contNumber:int + contNumber×**12 B** `{index:short@0, control:short@2, time:double@4}` (= đúng ContControl_tag memory) |

Tag map bổ sung (Extended): 1=clearCircleCumulative · 2=incubatorTempSet(enable+value) · 3/4/5=waveCtrl con · 6=incubatorHum · 7=tracking(1-byte count + 26B/element) · 8=ctrlCmdStep · 9=loopMode · 10=clearRange · 12=basicCycle · 13=startSoc+nominalCapacity · 18=nominalCapacityVar(13B) · 19=startsocVar(13B) · 20=forceChannelSharing(1B). **`dircTime` (double@memory 326) KHÔNG có tag — không deserialize.**

---

## 2. `0x0105` writeDbcConfig — ĐUÔI DBC (hoàn chỉnh)

### 2.1 Header + nội dung DBC sau baudrate
| off | field | kiểu | size |
|---|---|---|---|
| 0 | channelNumber | schar | 1 (≤64) |
| 1 | channel | uchar | 1 |
| 2 | dbcType | schar | 1 |
| 3 | dbcNumber | schar | 1 (≤4) |
| 4 | info[] | DbcGuid_tag[dbcNumber] | 41·n (`{index:uchar, guid:char[40]}`) |
| 4+41n | baudrate | int | 4 |
| 8+41n | **dbcClearConfig** | short | 2 |
| 10+41n | **DBC content** | var | xem 2.2 |

`dbcClearConfig`: `<0` → lỗi 0x4e02 · `==0` → `dbcClearConfig(channel)` + bỏ qua content · `>0` → **số block DBC content** (vòng lặp ngoài).

### 2.2 DBC content — FACT (tự delimit, không checksum)
Vòng ngoài chạy **dbcClearConfig** lần, mỗi block:
| block off | field | kiểu | size |
|---|---|---|---|
| 0 | (opaque, ghi thẳng) | int | 4 |
| 4 | (opaque, ghi thẳng) | short | 2 |
| 6 | **BO count** | short | 2 |
| 8 | BO record[BO count] | 30 mỗi | 30·count |

**BO record (30 B):**
| off | field | kiểu | size | ghi chú |
|---|---|---|---|---|
| 0 | message id | short | 2 | low 12 bit = số signal cho Excel (`ubfx #0,#12` @1d5f4) |
| 2 | (opaque) | int | 4 | |
| 6 | (opaque) | short | 2 | |
| 8 | (opaque) | schar | 1 | |
| 9 | (opaque) | schar | 1 | |
| 10 | (double) | double | 8 | |
| 18 | (double) | double | 8 | |
| 26 | (Excel-only) | uchar | 1 | |
| 27 | (Excel-only) | uchar | 1 | |
| 28 | (Excel-only) | short | 2 | |

**Trailer** (sau tất cả block, có điều kiện): **16 B = 8×short** ghi thẳng (guard `(sl+16) mod 1400 < bufferLength`).

**Không có checksum/length tổng** — tự delimit bằng `dbcClearConfig` + BO count mỗi block. Ghi file: mở `O_WRONLY|O_CREAT|O_TRUNC` (0666) → header 176 B → timestamp 8 B → baudrate 4 B → dbcClearConfig 2 B → content + trailer → fsync/close.

---

## 3. KẾT LUẬN — lớp GHI chuỗi Start GIỜ ĐỦ BYTE-EXACT
| Lệnh | Trạng thái |
|---|---|
| 0x0301 FileStart | ✅ byte-exact (R02) |
| 0x0401 BarCode | ✅ byte-exact (R02) |
| 0x0106 MapDBCToCh | ✅ byte-exact (R02) |
| 0x0211 mở bước nâng cao | ✅ format tagged-section (R02) |
| **0x0202 TransportStepData** | ✅ **nay đủ đuôi** (StepParam/Cutoff/Record/Extended) |
| **0x0105 MapDBCFile** | ✅ **nay đủ đuôi** (dbcClearConfig + DBC content + trailer) |

Còn UNKNOWN nhỏ (không chặn GHI): 4 byte dự trữ ở Step-relative offset 4; ý nghĩa 2 trường opaque đầu block DBC (4B+2B) + các field 30-B BO record (chỉ ghi thẳng file, không dùng nội bộ). Đủ để dựng payload GHI hoàn chỉnh cho cả chuỗi Start.
