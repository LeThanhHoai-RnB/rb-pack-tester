"""tinh_nhiet.py - tinh so bo tan nhiet + quat cho MO-DUN DC->DC 50 kW / +-150 A (mo hinh giai tich, KHONG phai CFD).
Cung mo hinh voi cad/acdc-pfc/thiet-ke-20261212/7-lam-mat/tinh_nhiet.py (Teertstra 1999, canh phang, gio cuong buc) de so sanh duoc.
Chay: python tinh_nhiet.py     Ra: ket-qua-nhiet.txt
THONG SO QUAT, TON HAO LA GIA DINH (xem 03-lam-mat.md). Sai so uoc 30-40 %."""
import math, os, sys
OUT = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, os.path.join(OUT, "..", "mo-hinh"))
import vo_data as d
RHO, CP, NU, KA, PR, KAL = 1.08, 1007.0, 1.85e-5, 0.0284, 0.70, 200.0
QMAX, PMAX, FEXP = 0.085, 300.0, 1.5          # quat 120x38 ap cao: GIA DINH nhu ho so AC->DC
BYPASS = 0.15
TA = 45.0
# ton hao [W]: (ten, ban dan len tan nhiet, cuon cam trong kenh, khoang dien tu)
CASES = [("800 V / 62,5 A", 530.0, 60.0, 61.0),
         ("500 V / 100 A", 870.0, 120.0, 85.0),
         ("333 V / 150 A (xau nhat)", 1330.0, 250.0, 135.0),
         ("333 V / 150 A, ban dan +30 % (bien sai so cua phien phan cung)", 1730.0, 250.0, 135.0)]
# nguon: 1-phan-cung/giao-cho-co-khi.md ban 1 muc 2 (IGBT de xuat; noi suy tu datasheet, +-30 %). Khoang dien tu = cau chi + tu/thanh cai/contactor + dieu khien.
def heatsink(Q, WB, LB, HF, tf, gap, spread):
    n = int((WB + gap) / (tf + gap)); nch = n - 1; v = Q / (nch * gap * HF)
    res = v * gap / NU * gap / LB
    nu = ((res * PR / 2) ** -3 + (0.664 * math.sqrt(res) * PR ** (1 / 3.0) * math.sqrt(1 + 3.65 / math.sqrt(res))) ** -3) ** (-1 / 3.0)
    h = nu * KA / gap; m = math.sqrt(2 * h / (KAL * tf)); eta = math.tanh(m * HF) / (m * HF)
    A = nch * (2 * HF * eta + gap) * LB
    dh = 2 * gap * HF / (gap + HF); re = v * dh / NU; a = gap / HF
    fre = 24.0 * (1 - 1.3553 * a + 1.9467 * a ** 2 - 1.7012 * a ** 3); xs = LB / (dh * re)
    fapp = 4 * math.sqrt((3.44 / math.sqrt(xs)) ** 2 + fre ** 2) / re if re < 2300 else 0.316 / re ** 0.25
    sig = nch * gap / WB; dp = (fapp * LB / dh + 0.42 * (1 - sig ** 2) + (1 - sig ** 2) ** 2) * RHO * v * v / 2
    return 1.0 / (h * A) + 1.0 / (2 * RHO * Q * CP) + spread, dp, v, n
def lan_toa(rfin):
    """Tro nhiet lan toa trong de nhom 15 mm khi nguon nhiet la cum 2 mo-dun (cach tam MOD_PITCH) nam giua de 380 x 170.
    Cong thuc Lee-Song-Au-Moran 1995 GHI THEO TRI NHO, chua doi chieu tai lieu. Tra ve (trung binh, lon nhat) [K/W]."""
    As = (d.MOD_PITCH + d.MD) / 1000.0 * d.MW / 1000.0; Ap = 0.380 * 0.170; t = 0.015
    r1, r2 = math.sqrt(As / math.pi), math.sqrt(Ap / math.pi); eps, tau = r1 / r2, t / r2
    bi = r2 / (KAL * rfin * Ap); lam = math.pi + 1 / (math.sqrt(math.pi) * eps)
    phi = (math.tanh(lam * tau) + lam / bi) / (1 + lam / bi * math.tanh(lam * tau))
    c = 1.0 / (KAL * r1 * math.sqrt(math.pi))
    return 0.5 * (1 - eps) ** 1.5 * phi * c, (eps * tau + (1 - eps) * phi) / math.sqrt(math.pi) * c
def op(nfan, ksau, aduct, hs):
    lo, hi = 1e-4, nfan * QMAX
    for _ in range(60):
        mid = (lo + hi) / 2
        fan = PMAX * (1 - min(1.0, (mid / nfan) / QMAX) ** FEXP)
        sysdp = heatsink(mid * (1 - BYPASS), *hs)[1] + ksau * RHO * (mid / aduct) ** 2 / 2
        if fan > sysdp: lo = mid
        else: hi = mid
    return lo
out = []
def P(s=""): out.append(s)
ADUCT = (d.W - 3) / 1000.0 * 0.120
# he so can ngoai tan nhiet: luoi loc ~3 + NL cuon cam thang hang (moi cuon chan LX / 437 be rong) + cua duc lo ~1,5 - GIA DINH, cung cach voi AC->DC
HK2 = (d.ZR2 - 2 - 5) / 1000.0                      # chieu cao kenh nua sau
blk = d.NL * d.LX * d.LZ / (432.0 * HK2 * 1000)   # 2 cuon cam CANH NHAU: ti le che tiet dien kenh sau
KSAU = 3.0 + (1 / (1 - blk) ** 2 - 1) * 1.2 * (0.120 / HK2) ** 2 + 1.5   # quy ve van toc o kenh truoc (cao 120)
HS = {"A - canh ghep 85 x 1,5, khe 3,0 (CHI TIET GC-07 CUA AC->DC, hang dat)": (0.380, 0.170, 0.090, 0.0015, 0.003, 0.004),
      "B1 - nhom dun thong thuong 10:1 (khe 9, day 2,5), dai 170": (0.380, 0.170, 0.090, 0.0025, 0.009, 0.004),
      "B2 - nhom dun 13:1 (khe 7, day 2,5), dai 170": (0.380, 0.170, 0.090, 0.0025, 0.007, 0.004),
      "B2 - nhom dun 13:1, dai 250 (con cho trong vo)": (0.380, 0.250, 0.090, 0.0025, 0.007, 0.006),
      "B3 - nhom dun gioi han 15:1 (khe 6, day 2,0), dai 250": (0.380, 0.250, 0.090, 0.0020, 0.006, 0.006)}
P("TINH NHIET SO BO MO-DUN DC->DC - mo hinh giai tich; quat va ton hao la GIA DINH. Moi truong %g C." % TA)
P("He so can ngoai tan nhiet K = %.1f (loc + %d cuon cam + cua sau), tiet dien kenh %.4f m2" % (KSAU, d.NL, ADUCT))
P("\n1) Tro nhiet va luu luong theo loai tan nhiet (de rong 380, canh cao 90):")
R = {}
for ten, hs in HS.items():
    for nf in (3, 2):
        Q = op(nf, KSAU, ADUCT, hs); r, dp, v, n = heatsink(Q * (1 - BYPASS), *hs); R[(ten, nf)] = (r, Q)
        P("   %-72s %d quat: %2d canh, Q %.3f m3/s, v khe %4.1f m/s, Rth %.4f K/W" % (ten, nf, n, Q, v, r))
P("\n2) Nhiet do de tan nhiet / gio ra, 3 quat va khi hong 1 quat (nhiet do moi noi CHUA tinh: chua co Rth cua mo-dun de xuat):")
P("   Nguong: de <= 80 C (muc tieu cua phien phan cung, giao-cho-co-khi.md muc 2).")
for cten, pm, pl, pk in CASES:
    P("   --- %s: ban dan %g W, cuon cam %g W, khoang dien tu %g W" % (cten, pm, pl, pk))
    for ten in HS:
        s = "   %-72s" % ten
        for nf in (3, 2):
            r, Q = R[(ten, nf)]; tb = TA + pm * r; s += " | %dq: de %3.0f, gio ra %2.0f C %s" % (nf, tb, TA + (pm + pl) / (RHO * Q * CP), "DAT" if tb <= 80 else "KHONG")
        P(s)
P("\n2b) TAN NHIET A VOI VI TRI MO-DUN THAT (layout phan cung: 2 mo-dun cach tam %g mm, cum nguon nhiet %g x %g giua de 380 x 170):" % (d.MOD_PITCH, d.MOD_PITCH + d.MD, d.MW))
P("    Muc 2 gia dinh tro lan toa 0,004 K/W (nguon nhiet trai rong nhu AC->DC). O day thay bang cong thuc Lee 1995 ghi theo tri nho - CHUA doi chieu, chua co FEM.")
tenA = list(HS)[0]
for nf in (3, 2):
    r, Q = R[(tenA, nf)]; sa, sm = lan_toa(r - 0.004)
    P("    %d quat: tro canh %.4f + lan toa trung binh %.4f (lon nhat %.4f) = %.4f K/W" % (nf, r - 0.004, sa, sm, r - 0.004 + sa))
    for cten, pm, pl, pk in CASES:
        ta, tm = TA + pm * (r - 0.004 + sa), TA + pm * (r - 0.004 + sm)
        P("       %-62s de duoi mo-dun: trung binh %3.0f C, diem nong nhat %3.0f C  %s" % (cten, ta, tm, "DAT" if ta <= 80 else "KHONG"))
P("\n3) Gio qua cuon cam (sau tan nhiet), tan nhiet A, 3 quat, truong hop 150 A:")
r, Q = R[(list(HS)[0], 3)]; pm, pl = CASES[2][1], CASES[2][2]; t = TA + pm / (RHO * Q * CP)
P("   2 cuon cam canh nhau cung nhan gio %.0f C (moi cuon toa %.0f W); ti le che tiet dien kenh sau %.0f %%" % (t, pl / d.NL, blk * 100)); t += pl / (RHO * Q * CP)
P("   gio ra mat sau %.0f C. Nhiet do day quan CHUA tinh (chua co thiet ke tu)." % t)
P("\n4) Khoang dien tu (bo, tu film, contactor, cau chi, dien tro): 2 quat 80x38 qua tam loc, GIA DINH 0,03 m3/s (theo ho so AC->DC, chua co duong cong quat):")
for cten, pm, pl, pk in CASES: P("   %-72s %g W -> khi nong them %.0f K (%.0f C o moi truong %g C)" % (cten, pk, pk / (RHO * 0.03 * CP), TA + pk / (RHO * 0.03 * CP), TA))
P("\n5) Ca Tu 2 (4 mo-dun), truong hop 150 A: toa %.1f kW, gio kenh %.2f m3/s + khoang dien tu 0,12 m3/s" % (4 * sum(CASES[2][1:]) / 1000, 4 * R[(list(HS)[0], 3)][1]))
open(os.path.join(OUT, "ket-qua-nhiet.txt"), "w", encoding="utf-8").write("\n".join(out) + "\n")
print("\n".join(out).encode("ascii", "replace").decode())
