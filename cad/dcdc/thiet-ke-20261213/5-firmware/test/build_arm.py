"""build_arm.py - BIEN DICH THU cho chip (Cortex-M4F, STM32G474) de bat loi cu phap / ten thanh ghi va xem kich thuoc ma.
KHONG lien ket thanh file nap (chua co file khoi dong, linker script - de CubeMX sinh), KHONG nap chip.
Can: arm-none-eabi-gcc (tu tim trong PATH va C:/Users/<ten>/tools/arm-gnu) + header CMSIS (dung ban cua phien AC->DC: cad/acdc-pfc/thiet-ke-20261212/5-firmware/build/cmsis)
(stm32g474xx.h, stm32g4xx.h, system_stm32g4xx.h cua ST; core_cm4.h, cmsis_*.h, mpu_armv7.h cua ARM)."""
import glob, os, shutil, subprocess, sys
HERE = os.path.dirname(os.path.abspath(__file__)); ROOT = os.path.abspath(os.path.join(HERE, ".."))
OUT = os.path.join(ROOT, "build", "arm")
# header CMSIS dung chung voi phien AC->DC (chi doc), duong dan TUONG DOI tinh tu thu muc 5-firmware
CMSIS = os.path.join("..", "..", "..", "acdc-pfc", "thiet-ke-20261212", "5-firmware", "build", "cmsis")

def find(tool):
    p = shutil.which(tool)
    if p: return p
    for pat in ("~/tools/arm-gnu/bin/%s.exe", "~/tools/arm-gnu/*/bin/%s.exe"):
        for g in glob.glob(os.path.expanduser(pat % tool)): return g
    return None

def main():
    gcc = find("arm-none-eabi-gcc"); size = find("arm-none-eabi-size")
    if not gcc: print("khong tim thay arm-none-eabi-gcc"); return 1
    os.makedirs(OUT, exist_ok=True)
    os.chdir(ROOT)                  # trinh bien dich Arm khong mo duoc duong dan co dau tieng Viet -> chi dung duong dan tuong doi
    src = sorted(glob.glob(os.path.join("src", "core", "*.c"))) + sorted(glob.glob(os.path.join("src", "hal_stm32g474", "*.c")))
    flags = ["-mcpu=cortex-m4", "-mthumb", "-mfpu=fpv4-sp-d16", "-mfloat-abi=hard", "-std=c99", "-O2", "-Wall", "-Wextra", "-Wdouble-promotion",
             "-ffunction-sections", "-fdata-sections", "-DSTM32G474xx", "-I" + CMSIS]
    print(subprocess.run([gcc, "--version"], capture_output=True, text=True, errors="replace").stdout.splitlines()[0])
    objs = []; bad = 0; warn = 0
    for s in src:
        o = os.path.join("build", "arm", os.path.basename(s)[:-2] + ".o")
        r = subprocess.run([gcc] + flags + ["-c", s, "-o", o], capture_output=True, text=True, errors="replace")
        w = r.stderr.count("warning:"); warn += w
        if r.returncode != 0: bad += 1; print("LOI  %s\n%s" % (os.path.basename(s), r.stderr[-3000:]))
        else:
            objs.append(o)
            if w: print("canh bao (%d) %s\n%s" % (w, os.path.basename(s), r.stderr[-3000:]))
    print("%d / %d file bien dich duoc, %d canh bao" % (len(objs), len(src), warn))
    if size and objs:
        r = subprocess.run([size, "-t"] + objs, capture_output=True, text=True, errors="replace"); print(r.stdout)
    return 1 if bad else 0

if __name__ == "__main__":
    sys.exit(main())
