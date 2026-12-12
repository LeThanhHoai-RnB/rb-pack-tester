"""build_host.py - bien dich lop core + host_api.c thanh build/afe_host.dll (64 bit) de chay kiem chung tren may tinh.
Thu lan luot: zig cc (goi `python -m ziglang`), gcc, clang, tcc. Chay bang bat ky Python nao:  python build_host.py"""
import glob, os, shutil, subprocess, sys
HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.join(HERE, "..")
OUT = os.path.join(ROOT, "build", "afe_host.dll")
SRC = sorted(glob.glob(os.path.join(ROOT, "src", "core", "*.c"))) + [os.path.join(HERE, "host_api.c")]
FLAGS = ["-std=c99", "-O2", "-Wall", "-Wextra", "-shared"]

def candidates():
    for py in (sys.executable, "python", "py"):
        yield "zig cc (%s -m ziglang)" % os.path.basename(py), [py, "-m", "ziglang", "cc", "-target", "x86_64-windows-gnu"] + FLAGS + ["-o", OUT] + SRC
    for cc in ("gcc", "clang", "x86_64-w64-mingw32-gcc"):
        if shutil.which(cc): yield cc, [cc] + FLAGS + ["-o", OUT] + SRC
    if shutil.which("tcc"): yield "tcc", ["tcc", "-shared", "-o", OUT] + SRC

def main():
    os.makedirs(os.path.dirname(OUT), exist_ok=True)
    for name, cmd in candidates():
        try:
            r = subprocess.run(cmd, capture_output=True, text=True)
        except OSError:
            continue
        if r.returncode == 0 and os.path.exists(OUT):
            print("DA BIEN DICH bang %s -> %s (%d byte)" % (name, OUT, os.path.getsize(OUT)))
            if r.stderr.strip(): print("canh bao cua trinh bien dich:\n" + r.stderr)
            else: print("khong co canh bao (-Wall -Wextra)")
            return 0
        if "No module named ziglang" in (r.stderr or ""): continue
        print("[%s] that bai:\n%s" % (name, (r.stderr or r.stdout)[-4000:]))
    print("KHONG tim thay trinh bien dich C nao. Xem TOM-TAT-FIRMWARE.md muc 'Cach chay lai'.")
    return 1

if __name__ == "__main__":
    sys.exit(main())
