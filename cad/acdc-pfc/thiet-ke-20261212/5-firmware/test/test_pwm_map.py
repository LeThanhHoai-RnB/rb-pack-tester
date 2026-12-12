"""test_pwm_map.py - kiem afe_pwm.c: gia tri so sanh nap cho bo dem DEM LEN cua HRTIM tao dung dang song 3 muc
nhu phep so sanh song mang tam giac cung pha (PD) cua mo hinh. Mo phong bo dem + su kien SET(CMP1)/RESET(CMP2)."""
import sys
from afe_host import Fw
from tkit import Suite
PER, CMIN, NEVER = 42500, 24, 0xFFF0

def out1(cmp1, cmp2, state0):
    """Muc ngo 1 theo tung buoc dem trong 1 chu ky; tra (so buoc o muc 1, trang thai cuoi)."""
    st = state0; on = 0
    ev = sorted([(c, k) for c, k in ((cmp1, 1), (cmp2, 0)) if c <= PER])
    last = 0
    for c, k in ev:
        if st: on += c - last
        last = c; st = k
    if st: on += PER - last
    return on, st

def main():
    fw = Fw(); S = Suite("test_pwm_map")
    def sweep():
        worst = 0.0; n = 0
        for i in range(-1000, 1001):
            m = i / 1000.0
            a1, a2, b1, b2 = fw.pwm_phase(m)
            # chay 2 chu ky de trang thai on dinh
            s1 = s2 = 0
            for _ in range(2): on13, s1 = out1(a1, a2, s1); on24, s2 = out1(b1, b2, s2)
            d13 = on13 / PER; d24 = on24 / PER            # do rong S1, S2
            lvl = d13 - (1.0 - d24)                       # muc trung binh: +d13 (S1 dong) - (1 - d24) (S4 dong)
            worst = max(worst, abs(lvl - m)); n += 1
            S.check(not (d13 > 0 and d24 < 1), "m=%.3f: S1 va S4 cung dieu che" % m)
        S.check(worst < 2.5 * CMIN / PER + 1e-4, "sai so muc trung binh %.5f" % worst)
        return "%d diem, sai so muc trung binh lon nhat %.5f (1 buoc = %.5f)" % (n, worst, 1.0 / PER)
    def centred():
        a1, a2, b1, b2 = fw.pwm_phase(0.4)
        S.check(abs((a1 + a2) / 2 - PER / 2) <= 1, "xung khong doi xung quanh giua chu ky")
        S.check(a1 < PER / 2 < a2, "CMP1 phai o nua dau, CMP2 o nua sau")
        return "m=0.4: CMP1=%d CMP2=%d (giua chu ky %d)" % (a1, a2, PER // 2)
    def extremes():
        z = fw.pwm_phase(0.0); p = fw.pwm_phase(1.0); n = fw.pwm_phase(-1.0)
        S.check(z[0] == NEVER and z[3] == NEVER, "m=0: S1 tat han, S2 dong han")
        S.check(p[1] == NEVER and p[3] == NEVER, "m=+1: S1 va S2 dong han")
        S.check(n[0] == NEVER and n[2] == NEVER, "m=-1: S1 va S2 tat han (S3, S4 dong)")
        return "m=0 %s | m=+1 %s | m=-1 %s" % (z, p, n)
    def bounds():
        for i in range(-1000, 1001):
            for c in fw.pwm_phase(i / 1000.0):
                S.check(c == NEVER or (CMIN <= c <= PER - CMIN + 1), "gia tri so sanh %d ngoai dai o m=%.3f" % (c, i / 1000.0))
        return "moi gia tri trong [%d, %d] hoac = NEVER" % (CMIN, PER - CMIN)
    S.run("muc trung binh = m tren ca dai -1..+1", sweep)
    S.run("xung doi xung quanh giua chu ky", centred)
    S.run("diem bien m = 0, +1, -1", extremes)
    S.run("gia tri so sanh hop le", bounds)
    return S.done()

if __name__ == "__main__":
    sys.exit(main())
