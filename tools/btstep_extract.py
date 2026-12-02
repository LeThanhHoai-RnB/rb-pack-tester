#!/usr/bin/env python3
"""btstep_extract.py — BEST-EFFORT đọc file bước A9 (btstep00X.dat) để THAM KHẢO NỘI BỘ.

CLEAN-ROOM / IP:
  - btstep00X.dat là RAW DUMP đối tượng C++ của app Sinexcel (chứa con trỏ sống + std::container
    bookkeeping) — KHÔNG phải format trao đổi. Tool này chỉ TRÍCH các trường số dễ nhận (IEEE754
    double + int32) theo từng record để NGƯỜI đối chiếu, KHÔNG phải parser ngữ nghĩa chính xác.
  - GIÁ TRỊ công thức (áp/dòng/công suất) là QUY TRÌNH của VinFast — giữ NỘI BỘ, KHÔNG nhúng làm
    mặc định sản phẩm Red-Blue. Dùng để hiểu/đối chiếu, rồi NHẬP TAY vào profile R&B của mình.

Format quan sát (btstep001.dat, A9 Unit20):
  - header 16 byte: magic 56 55 AB AA | u32 count | ...
  - record stride 2120 byte, ~5 record/kênh; chứa con trỏ 0xB4B1xxxx (bỏ qua), sentinel 0x7FFFFFFF
    = "không giới hạn", double = setpoint (vd 52.0, 40.0, -52.0), int = duration(ms)/mode.

Dùng:  python btstep_extract.py <btstep001.dat> [--rec-size 2120] [--data-off 16]
"""
import sys, struct, argparse

PTR_HI = 0xB4B10000  # con trỏ heap quan sát (bỏ qua khi liệt kê)

def looks_ptr(u):  return (u & 0xFFFF0000) == PTR_HI
def plausible_v(d):  # double hợp lý cho V/I/P/hệ số
    return d == d and abs(d) < 5_000_000 and (d == 0 or abs(d) > 1e-6)

def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("file")
    ap.add_argument("--rec-size", type=int, default=2120)
    ap.add_argument("--data-off", type=int, default=16)
    a = ap.parse_args()
    buf = open(a.file, "rb").read()
    print(f"# file {a.file}  size={len(buf)}  magic={buf[:4].hex()}  "
          f"hdr_u32@4={struct.unpack_from('<I',buf,4)[0]}")
    off = a.data_off; rec = 0
    while off + 16 <= len(buf):
        end = min(off + a.rec_size, len(buf))
        seg = buf[off:end]
        doubles, ints = [], []
        for i in range(0, len(seg) - 7, 4):          # quét theo 4 byte
            u = struct.unpack_from("<I", seg, i)[0]
            if i % 8 == 0 and i + 8 <= len(seg):
                d = struct.unpack_from("<d", seg, i)[0]
                if plausible_v(d) and d != 0.0:
                    doubles.append((i, round(d, 6)))
            if u not in (0, 0x7FFFFFFF) and not looks_ptr(u) and u < 0x01000000:
                ints.append((i, u))
        print(f"\n=== record {rec} @0x{off:x} ===")
        print("  doubles:", ", ".join(f"+{o}:{v}" for o, v in doubles[:24]) or "(none)")
        print("  ints   :", ", ".join(f"+{o}:{v}" for o, v in ints[:24]) or "(none)")
        off += a.rec_size; rec += 1
    print("\n# LƯU Ý: đây là trích thô để ĐỐI CHIẾU; map trường -> ý nghĩa cần bảng [DCDC步骤量]=115")
    print("#        (0 V上限,1 V下限,2 I上限,3 I下限,4 P上限,5 P下限,...). Giữ NỘI BỘ.")

if __name__ == "__main__":
    main()
