"""test_pwm.py - kiem ham doi ti le dan -> 2 gia tri so sanh HRTIM (dcd_pwm.c, dung chung cho chip va may tinh):
mo phong bo dem LEN, SET tai cmp1 / RESET tai cmp2, do ti le dan va tam xung; kiem hai thoi diem lay mau (0 va giua chu ky)."""
import ctypes, os, sys
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HERE)
from tkit import Suite
L = ctypes.CDLL(os.path.join(HERE, "..", "build", "dcd_host.dll"))
L.h_pwm_cmp.argtypes = [ctypes.c_double, ctypes.c_int, ctypes.c_int, ctypes.c_int, ctypes.c_uint, ctypes.c_uint, ctypes.POINTER(ctypes.c_uint), ctypes.POINTER(ctypes.c_uint)]
PER, CMIN = 42500, 0x30
T = Suite("test_pwm")


def cmp(d, stk, n, k):
    a, b = ctypes.c_uint(), ctypes.c_uint(); L.h_pwm_cmp(d, stk, n, k, PER, CMIN, a, b); return a.value, b.value


def on_at(c1, c2, x): return (c1 <= x < c2) if c1 < c2 else (x >= c1 or x < c2)
def width(c1, c2): return (c2 - c1) % PER


def t_duty():
    worst = 0.0
    for stk, n in ((1, 2), (0, 3), (0, 4)):
        for k in range(n):
            for i in range(5, 96):
                d = i / 100.0; c1, c2 = cmp(d, stk, n, k)
                T.check(CMIN <= c1 <= PER - CMIN and CMIN <= c2 <= PER - CMIN, "ngoai vung: %s" % ((d, stk, n, k, c1, c2),))
                e = abs(width(c1, c2) / PER - d); worst = max(worst, e)
                T.check(e < 0.0025, "ti le dan sai %.4f o %s" % (e, (d, stk, n, k)))
    return "ti le dan 0.05..0.95, STK + PAR 3 / 4 nhanh: sai lon nhat %.4f (do kep gia tri so sanh nho nhat)" % worst


def t_center():
    for d in (0.05, 0.3, 0.5, 0.7, 0.95):
        a = cmp(d, 1, 2, 0); b = cmp(d, 1, 2, 1)
        T.check(on_at(a[0], a[1], PER // 2) and not on_at(a[0], a[1], 1), "bo A: giua chu ky phai dang dan, dau chu ky phai tat (d = %.2f)" % d)
        T.check(on_at(b[0], b[1], 1) and not on_at(b[0], b[1], PER // 2), "bo B: dau chu ky phai dang dan, giua chu ky phai tat (d = %.2f)" % d)
        ca = (a[0] + width(*a) / 2) % PER; cb = (b[0] + width(*b) / 2) % PER
        T.check(abs(ca - PER / 2) < 60 and min(cb, PER - cb) < 60, "tam xung lech: A %.0f, B %.0f" % (ca, cb))
    return "STK: bo A tam xung o giua chu ky, bo B o dau chu ky (lech 180 do) -> hai lan lay mau roi vao giua xung / giua khoang tat cua ca hai"


def t_extreme():
    for d in (-1.0, 0.0, 1.0, 2.0, float("nan")):
        c1, c2 = cmp(d, 1, 2, 0); w = width(c1, c2) / PER
        T.check(0.015 < w < 0.985, "duty %r cho be rong %.3f" % (d, w))
    return "duty ngoai [0, 1] va NaN: bi kep vao 0.02..0.98, gia tri so sanh luon hop le"


for title, fn in (("ti le dan", t_duty), ("tam xung va thoi diem lay mau", t_center), ("gia tri bien", t_extreme)): T.run(title, fn)
sys.exit(T.done())
