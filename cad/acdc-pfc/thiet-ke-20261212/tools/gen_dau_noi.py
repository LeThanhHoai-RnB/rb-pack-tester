"""gen_dau_noi.py - danh sach cap + so do dau noi giua cac bo cua mo-dun AC/DC 50 kW, kiem cheo voi netlist schematic.
Chay tu thu muc thiet-ke-20261212:  <KiCad python> tools/gen_dau_noi.py
Vao: 1-schematic/rb-acdc.net, 1-schematic/bom-day-du.csv (cot "Bo"), 3-layout/p1-vi-tri.csv, 4-vo/vo_data.py
Ra (6-dau-noi/): danh-sach-cap.csv, danh-sach-loi.csv, bang-cap.md, bang-dau-day-theo-giac.md, tong-hop-day.csv,
                 so-do-dau-noi-luc.png/.svg, so-do-dau-noi-tin-hieu.png/.svg, kiem-tra-dau-noi.txt
Dau day: "REF.CHAN" = chan co trong netlist;  "@TEN" = diem ngoai schematic (cau dau XT1, coc PE, nguon phu, quat, mat truoc).
Kiem tra: (1) hai dau moi loi cung net; (2) moi net di qua >= 2 bo / co linh kien gan khung phai lien thong qua cac loi cap
(chan cung bo, cung net coi nhu da noi bang dong tren PCB); (3) moi chan giac X.. deu co loi; (4) moi dau cuc <= 2 day."""
import re, csv, os, sys, math, collections
sys.path.insert(0, "4-vo")
import vo_data as V
from PIL import Image, ImageDraw, ImageFont
OUT = "6-dau-noi"; os.makedirs(OUT, exist_ok=True)

# ------------------------------------------------------------------ netlist
t = open("1-schematic/rb-acdc.net", encoding="utf-8").read()
BOARD = {r["Ref"]: r["Bo"] for r in csv.DictReader(open("1-schematic/bom-day-du.csv", encoding="utf-8-sig"))}
PART = dict(re.findall(r'\(comp\s*\(ref "([^"]+)"\).*?\(libsource\s*\(lib "[^"]*"\)\s*\(part "([^"]+)"\)', t, re.S))
nets = {}; pinnet = {}
for blk in re.split(r'\(net\s*\(code', t)[1:]:
    nm = re.search(r'\(name "([^"]*)"\)', blk).group(1).lstrip("/")
    nets[nm] = re.findall(r'\(node\s*\(ref "([^"]+)"\)\s*\(pin "([^"]+)"\)', blk)
    for r, p in nets[nm]: pinnet["%s.%s" % (r, p)] = nm
hall_sec = lambda r, p: PART.get(r) == "HALL" and p in ("V+", "M", "V-")

# ------------------------------------------------------------------ loai day
LOAI = collections.OrderedDict([
    ("A35",  ("Dây đồng mềm lớp 5, 35 mm², 0,6/1 kV, cách điện ≥ 90 °C (hoặc thanh cái — chốt ở bước thanh cái)", 35.0)),
    ("D16",  ("Dây đồng mềm 16 mm², điện áp định mức 1,5 kV DC, cách điện kép ≥ 90 °C", 16.0)),
    ("PE16", ("Dây nối đất vàng-xanh 16 mm²", 16.0)),
    ("PE4",  ("Dây nối đất vàng-xanh 4 mm²", 4.0)),
    ("A2.5", ("Dây đồng mềm 2,5 mm², 0,6/1 kV, cách điện ≥ 90 °C", 2.5)),
    ("A2.5K", ("Dây 2,5 mm² cách điện kép 0,6/1 kV (đoạn ngắn trước cầu chì nhánh, đi tách khỏi vỏ và dây khác)", 2.5)),
    ("D2.5", ("Dây đồng mềm 2,5 mm², 1,5 kV DC, cách điện kép", 2.5)),
    ("HV0.5", ("Dây đo cao áp H1Z2Z2-K 1 × 1,5 mm² (EN 50618, 1,5 kV DC, cách điện kép), đi tách từng sợi", 1.5)),
    ("TP8",  ("Cáp 8 đôi xoắn dạng dẹt bước 1,27 mm (AWG 28), đầu IDC 2×8 bước 2,54 mm, dài ≤ 0,5 m", 0.08)),
    ("TP6",  ("Cáp 7 đôi xoắn dạng dẹt bước 1,27 mm (AWG 28), đầu IDC 2×7 bước 2,54 mm (Würth WR-BHD 14 cực), dài ≤ 0,5 m", 0.08)),
    ("S3",   ("Cáp 3 lõi 0,25 mm² có bọc chống nhiễu", 0.25)),
    ("TP1",  ("Đôi dây xoắn 0,25 mm²", 0.25)),
    ("C0.75", ("Dây điều khiển 0,75 mm², 300 V, xoắn đôi theo từng cuộn", 0.75)),
    ("C1.5", ("Dây 1,5 mm², 300 V", 1.5)),
    ("CAN",  ("Cáp CAN 2 đôi xoắn 0,22 mm², 120 Ω, có bọc chống nhiễu", 0.22)),
    ("CAM",  ("Cắm trực tiếp bo–bo (cụm chân cắm 9 cực, bo driver úp ngang trên mô-đun), không có dây", 0.0)),
])
CAB = []
def W(wid, nhom, loai, ten, loi, ghi=""):
    assert loai in LOAI, loai
    CAB.append(dict(id=wid, nhom=nhom, loai=loai, ten=ten, loi=loi, ghi=ghi))
L3 = ("nâu L1", "đen L2", "xám L3")
# ---- mach luc AC
W("W01", "luc", "A35", "Cầu đấu lưới J1 → cầu chì F1–F3", [("J1.%d" % i, "F%d.1" % i, L3[i - 1]) for i in (1, 2, 3)], "Đầu cốt M8")
W("W02", "luc", "A35", "Cầu chì F1–F3 → cuộn chặn đồng pha FL1", [("F%d.2" % i, "FL1.%d" % (2 * i - 1), L3[i - 1]) for i in (1, 2, 3)])
W("W03", "luc", "A35", "FL1 → cọc lưới X4 trên bo rơ-le R", [("FL1.%d" % (2 * i), "X4.%d" % i, L3[i - 1]) for i in (1, 2, 3)], "Đầu cốt M6")
W("W04", "luc", "A35", "Cọc X5 trên bo rơ-le R → cuộn cảm 300 µH", [("X5.%d" % i, "L%d.1" % (2 * i), L3[i - 1]) for i in (1, 2, 3)], "Đầu cốt M6; cuộn L6 nằm ở khoang sau nên pha C ngắn hơn")
# W05 (cuon 50 uH -> cuon 300 uH) da bo cung voi cuon 50 uH
W("W06", "luc", "A35", "Cuộn 300 µH → luồn qua cảm biến Hall U1–U3 → cọc AC X1 trên bo P1", [("L%d.2" % (2 * i), "U%d.P+" % i, L3[i - 1]) for i in (1, 2, 3)] + [("U%d.P-" % i, "X1.%d" % i, L3[i - 1]) for i in (1, 2, 3)],
  "MỘT sợi cáp liền cho mỗi pha, luồn qua lỗ cảm biến (bảng tách làm 2 đoạn để kiểm net; chiều dài là tổng 2 đoạn). Mang điện áp xung PWM — đi trong khe 26 mm bên trái tản nhiệt rồi lên mép trước bo, xa dây tín hiệu; đầu cốt M6")
# ---- mach luc DC
W("W07", "luc", "D16", "Cọc DC X2 trên P1 → cầu chì DC F5, F6", [("X2.1", "F5.1", "đỏ DC+"), ("X2.2", "F6.1", "đen DC−")], "Đầu cốt M6; đi sát nhau thành cặp; đoạn CHƯA có bảo vệ — giữ ngắn, cách điện kép")
W("W08", "luc", "D16", "F5 → luồn qua Hall U4 → K3, K5; F6 → K4; K3, K4 → cầu đấu cổng DC J2", [("F5.2", "U4.P+", "đỏ DC+"), ("U4.P-", "K3.1", "đỏ DC+"), ("F6.2", "K4.1", "đen DC−"), ("K3.2", "J2.1", "đỏ DC+"), ("K4.2", "J2.2", "đen DC−")], "F5 → K3 là một sợi liền luồn qua lỗ U4. Cọc contactor M5, cọc J2 M8")
W("W09", "luc", "PE16", "Nối đất: J1, J2 → cọc PE vỏ", [("J1.4", "@PE", "vàng-xanh"), ("J2.3", "@PE", "vàng-xanh")])
W("W10", "luc", "PE4", "Nối đất bo P2 (X15) → cọc PE vỏ", [("X15.1", "@PE", "vàng-xanh")], "Đường xả của bộ chống sét — càng ngắn càng tốt")
# ---- nhanh phu 400 VAC (bo P2, dien tro nap, dien tro dap) - moi nhanh re qua cau chi nhanh FB dat sat diem re
PH = (1, 2, 3)
W("W11", "nhanh", "A2.5K", "Đầu vào FL1 → cầu chì nhánh FB1/4/7 (đoạn chưa có bảo vệ)", [("FL1.%d" % (2 * i - 1), "FB%d.1" % (3 * i - 2), L3[i - 1]) for i in PH], "Giữ ngắn nhất có thể; cách điện kép, đi tách khỏi vỏ")
W("W12", "nhanh", "A2.5", "FB1/4/7 → P2 X11 (phía lưới: MOV, tụ X)", [("FB%d.2" % (3 * i - 2), "X11.%d" % i, L3[i - 1]) for i in PH], "Sau cầu chì 20 A")
W("W13", "nhanh", "A2.5K", "Cọc lưới X4 của bo R → cầu chì nhánh FB2/5/8 (đoạn chưa có bảo vệ)", [("X4.%d" % i, "FB%d.1" % (3 * i - 1), L3[i - 1]) for i in PH], "Giữ ngắn nhất có thể; cách điện kép, đi tách khỏi vỏ")
W("W14", "nhanh", "A2.5", "FB2/5/8 → P2 X12 (tụ X phía bộ biến đổi)", [("FB%d.2" % (3 * i - 1), "X12.%d" % i, L3[i - 1]) for i in PH], "Sau cầu chì 20 A")
W("W15", "nhanh", "A2.5", "Contactor nạp K2 → 3 điện trở nạp AC R1, R3, R5", [("K2.%d" % (2 * i), "R%d.1" % (2 * i - 1), L3[i - 1]) for i in PH], "Sau cầu chì 20 A")
W("W15B", "nhanh", "A2.5", "FB2/5/8 → contactor nạp K2 (chung cọc cầu chì với W14)", [("FB%d.2" % (3 * i - 1), "K2.%d" % (2 * i - 1), L3[i - 1]) for i in PH], "Sau cầu chì 20 A; K2 gắn ray DIN (duyệt 13/12)")
W("W16", "nhanh", "A2.5", "Điện trở nạp AC → cầu chì FB10–12", [("R%d.2" % (2 * i - 1), "FB%d.2" % (9 + i), L3[i - 1]) for i in PH], "Sau cầu chì 20 A")
W("W16A", "nhanh", "A2.5K", "Cọc X5 của bo R (phía tải K1) → cầu chì FB10–12 (đoạn chưa có bảo vệ)", [("X5.%d" % i, "FB%d.1" % (9 + i), L3[i - 1]) for i in PH], "Đế cầu chì bắt sát bo R; giữ ngắn nhất có thể; cách điện kép")
W("W17", "nhanh", "A2.5K", "Đầu vào cuộn 300 µH → cầu chì nhánh FB3/6/9 (đoạn chưa có bảo vệ)", [("L%d.1" % (2 * i), "FB%d.1" % (3 * i), L3[i - 1]) for i in PH], "Giữ ngắn nhất có thể; cách điện kép; mang dòng gợn tần số đóng cắt")
W("W18", "nhanh", "A2.5", "FB3/6/9 → 3 điện trở dập Rd (R2, R4, R6)", [("FB%d.2" % (3 * i), "R%d.1" % (2 * i), L3[i - 1]) for i in PH], "Sau cầu chì 25 A; ngắn, xoắn 3 sợi")
W("W19", "nhanh", "A2.5", "Điện trở dập Rd → P2 X14 (tụ lọc Cf)", [("R%d.2" % (2 * i), "X14.%d" % i, L3[i - 1]) for i in PH], "Ngắn, xoắn 3 sợi")
# ---- nhanh phu cao ap DC
W("W20", "nhanh", "D2.5", "P1 X3 → điện trở xả R31 → K6 → cầu chì F4 → DC−", [("X3.1", "R31.1", "đỏ"), ("X3.2", "R31.2", "trắng"), ("R31.2", "K6.1", "trắng"), ("K6.2", "F4.1", "đen"), ("F4.2", "F6.1", "đen")], "1000 V DC; F4 2 A gPV bảo vệ ngắn mạch nhánh xả; đoạn X3.1–R31 và F6–F4 CHƯA có bảo vệ: ngắn, cách điện kép")
W("W21", "nhanh", "D2.5", "Nhánh nạp DC: K3 (phía bus) → K5 → điện trở nạp R32 → K3 (phía cổng)", [("K3.1", "K5.1", "đỏ"), ("K5.2", "R32.1", "trắng"), ("R32.2", "K3.2", "đỏ")], "1000 V DC, 5 A đỉnh; sau cầu chì F5")
# ---- lay mau cao ap sang bo S - moi day qua cau chi 1 A kieu gan tren day, dat sat diem lay
W("W23", "do", "HV0.5", "P1 X7 → cầu chì dây đo FS4–FS6 (đoạn chưa có bảo vệ)", [("X7.1", "FS4.1", "đỏ DCP"), ("X7.2", "FS5.1", "trắng NP"), ("X7.3", "FS6.1", "đen DCN")], "Giữ ngắn nhất có thể, đi tách khỏi vỏ")
W("W24", "do", "HV0.5", "FS4–FS6 → S X19 (áp bus)", [("FS4.2", "X19.1", "đỏ DCP"), ("FS5.2", "X19.2", "trắng NP"), ("FS6.2", "X19.3", "đen DCN")], "Sau cầu chì 1 A 1500 V DC")
W("W25", "do", "HV0.5", "P2 X17 → S X18 (áp lưới; cầu chì dây đo FS1–FS3 nằm trên bo P2)", [("X17.%d" % i, "X18.%d" % i, L3[i - 1]) for i in PH], "Sau cầu chì nhánh 20 A và cầu chì 1 A trên P2")
W("W27", "do", "HV0.5", "Cầu đấu cổng DC J2 → cầu chì dây đo FS7, FS8 (đoạn chưa có bảo vệ)", [("J2.1", "FS7.1", "đỏ OUT_P"), ("J2.2", "FS8.1", "đen OUT_N")], "Giữ ngắn nhất có thể, đi tách khỏi vỏ")
W("W28", "do", "HV0.5", "FS7, FS8 → S X20 (áp cổng DC)", [("FS7.2", "X20.1", "đỏ OUT_P"), ("FS8.2", "X20.2", "đen OUT_N")], "Sau cầu chì 1 A 1500 V DC")
# ---- tin hieu
W("W30", "th", "TP8", "Tín hiệu đo áp: S X21 ↔ C X28 (nối 1–1)", [("X21.%d" % i, "X28.%d" % i, "đôi %d" % ((i + 1) // 2)) for i in range(1, 17)], "Mỗi cặp vi sai VS_*_P/N nằm trên một đôi xoắn")
for k, (g, xc, xg) in enumerate((("A", 29, 23), ("B", 30, 25), ("C", 31, 27))):
    W("W3%d" % (k + 1), "th", "TP6", "PWM + nguồn driver: C X%d ↔ G-%s X%d (nối 1–1)" % (xc, g, xg), [("X%d.%d" % (xc, i), "X%d.%d" % (xg, i), "đôi %d" % ((i + 1) // 2)) for i in range(1, 15)],
      "Đi xa dây lực; bọc chống nhiễu nối GND một đầu phía bo C")
for k, (u, x) in enumerate((("U1", 32), ("U2", 33), ("U3", 34), ("U4", 35))):
    W("W3%d" % (k + 4), "th", "S3", "Cảm biến Hall %s (gắn khung) ↔ C X%d" % (u, x), [("X%d.1" % x, u + ".V+", "đỏ +15 V"), ("X%d.2" % x, u + ".M", "trắng tín hiệu"), ("X%d.3" % x, u + ".V-", "xanh −15 V")], "Tín hiệu dòng (1:2000), điện trở tải nằm trên bo C")
W("W38", "th", "TP1", "3 NTC tản nhiệt ↔ C X36 (3 đôi)", [("X36.%d" % (2 * i - 1), "RT%d.1" % i, "đôi %d" % i) for i in (1, 2, 3)] + [("X36.%d" % (2 * i), "RT%d.2" % i, "đôi %d" % i) for i in (1, 2, 3)],
  "NTC loại đầu cốt cách điện, bắt lên đế tản nhiệt cạnh từng mô-đun")
# ---- dieu khien 24 V qua cau dau XT1
XT = [("24S", "X37.1"), ("24S", "X37.2"), ("K1", "X37.3"), ("K2", "X37.4"), ("K3", "X37.5"), ("K4", "X37.6"), ("K5", "X37.7"), ("K6", "X37.8"), ("K1H", "X37.9")]
W("W40", "dk", "C0.75", "C X37 → cầu đấu XT1 (cực 1–9)", [(p, "@XT1:" + n, "đỏ" if n == "24S" else "trắng") for n, p in XT], "Cực 1–2 của XT1 bắc cầu thành thanh +24V_SAFE 8 ngả")
W("W41", "dk", "C0.75", "C X38 → cầu đấu XT1 (cực 9–12)", [("X38.1", "@XT1:24V", "đỏ"), ("X38.2", "@XT1:A1", "trắng"), ("X38.3", "@XT1:A3", "trắng"), ("X38.4", "@XT1:A4", "trắng")], "Cực 9 bắc cầu thành thanh +24V 3 ngả")
W("W42", "dk", "C0.75", "XT1 → bo rơ-le R giắc X6 (cuộn hút + giữ K1, tiếp điểm phụ)", [("@XT1:24S", "X6.1", "đỏ"), ("@XT1:K1", "X6.2", "trắng"), ("@XT1:K1H", "X6.3", "vàng"), ("@XT1:24V", "X6.4", "đỏ sọc"), ("@XT1:A1", "X6.5", "xanh lá")], "Cáp 5 lõi; K1_AUX = 3 tiếp điểm thường đóng nối tiếp")
for wid, k, a1, a2 in (("W43", "K3", "K3.A1", "K3.A2"), ("W44", "K4", "K4.A1", "K4.A2"), ("W45", "K2", "K2.A1", "K2.A2"), ("W46", "K5", "K5.A1", "K5.A2"), ("W47", "K6", "K6.A1", "K6.A2")):
    W(wid, "dk", "C0.75", "XT1 → cuộn %s%s" % (k, "" if a1[0] == "K" else " (giắc %s trên bo %s)" % (a1.split(".")[0], BOARD[a1.split(".")[0]])), [("@XT1:24S", a1, "đỏ"), ("@XT1:" + k, a2, "trắng")], "Một đôi xoắn cho mỗi cuộn; contactor ECK100B có sẵn dây cuộn dài 300 mm — nối dài bằng đầu nối bọc co nhiệt")
for wid, k, n in (("W49", "K3", "A3"), ("W50", "K4", "A4")):
    W(wid, "dk", "C0.75", "XT1 → tiếp điểm phụ %s" % k, [("@XT1:24V", k + ".13", "đỏ"), ("@XT1:" + n, k + ".14", "trắng")], "Một đôi xoắn")
# ---- ngoai schematic (mot dau la thiet bi chua co trong schematic)
W("W60", "ngoai", "C1.5", "Nguồn phụ 24 V → C J7", [("@PSU:+24V", "J7.1", "đỏ"), ("@PSU:0V", "J7.2", "xanh dương")], "Nguồn phụ 240 W (chưa chọn mã)")
W("W66", "ngoai", "C1.5", "Giắc 230 V phụ (mặt sau) → nguồn phụ", [("@AC230:L", "@PSU:L", "nâu"), ("@AC230:N", "@PSU:N", "xanh dương")], "230 V lấy từ PHÍA SƠ CẤP biến áp cách ly (lưới đã nối đất), qua áp-tô-mát riêng 6 A ở tủ đầu vào; không lấy từ mạng nổi")
W("W61", "ngoai", "C0.75", "C J8 → đường điều tốc và báo tốc độ của quạt (quạt 4 dây)", [("J8.2", "@QUAT:PWM", "xanh dương"), ("J8.3", "@QUAT:TACH-1", "vàng")],
  "J8.2 là cực máng hở: kéo xuống = quạt chậm, hở mạch = quạt 100 %. J8.1 để trống. Chỉ quạt số 1 báo tốc độ")
W("W65", "ngoai", "C1.5", "Nguồn phụ 24 V → cầu chì quạt FQ 8 A → 6 quạt", [("@PSU:+24V", "@QUAT:+24V", "đỏ"), ("@PSU:0V", "@QUAT:0V", "xanh dương")], "Quạt lấy điện thẳng từ nguồn phụ, không qua bo C")
W("W62", "ngoai", "C0.75", "C J6 → giắc E-STOP mặt trước (tiếp điểm thường đóng)", [("J6.1", "@MT:EPO-1", "đỏ"), ("J6.2", "@MT:EPO-2", "đỏ")], "Mạch an toàn: đứt dây = cắt +24V_SAFE")
W("W63", "ngoai", "CAN", "C J5 → 2 giắc CAN mặt trước (vào/ra)", [("J5.1", "@MT:CAN_H", "đôi 1"), ("J5.2", "@MT:CAN_L", "đôi 1"), ("J5.3", "@MT:GND_CAN", "đôi 2"), ("J5.4", "@MT:+5V_CAN", "đôi 2")], "Bọc chống nhiễu nối vỏ tại mặt trước")
W("W64", "ngoai", "PE4", "Dây nối đất vỏ: nguồn phụ, nắp, vách ngăn, đế tản nhiệt → cọc PE", [("@PSU:PE", "@PE", "vàng-xanh"), ("@NAP", "@PE", "vàng-xanh"), ("@VACH", "@PE", "vàng-xanh"), ("@TANNHIET", "@PE", "vàng-xanh")], "Mỗi phần kim loại một dây riêng về cọc PE")
# ---- cam truc tiep bo driver len P1
for wid, g, xp, xg in (("W70", "A", 8, 22), ("W71", "B", 9, 24), ("W72", "C", 10, 26)):
    W(wid, "cam", "CAM", "Bo driver G-%s X%d cắm lên P1 X%d" % (g, xg, xp), [("X%d.%d" % (xp, i), "X%d.%d" % (xg, i), "") for i in range(1, 10)], "Không dây; bo úp ngang trên mô-đun, giữ bằng 4 trụ nhựa M3 × 11")

# ------------------------------------------------------------------ vi tri (mm, toa do vo) de uoc chieu dai
P1POS = {}
for r in csv.DictReader(open("3-layout/p1-vi-tri.csv", encoding="utf-8-sig")):
    x, y = V.p1(float(r["X [mm]"]), float(r["Y [mm]"])); P1POS[r["Ky hieu"]] = (x, y, V.ZB + 10)
POS = dict(P1POS)
POS.update({"J1": (85, 824, 285), "J2": (345, 824, 285), "@PE": (215, 830, 265), "FL1": (200, 555, 166), "R": (40, 620, 197), "K3": (408, 500, 189), "K4": (408, 546, 189), "K5": (408, 592, 189), "K2": (322, 779, 175), "K6": (408, 638, 189),
            "F5": (282, 576, 163), "F6": (326, 576, 163), "F4": (316, 772, 146), "U4": (323, 712, 159), "U1": (49, 74, 211), "U2": (220, 74, 211), "U3": (383, 74, 211),
            "R31": (406, 750, 146), "R32": (406, 750, 186), "P2": (257, 597, 283), "C": (125, 140, 275), "S": (263, 756, 266), "@XT1": (330, 290, 280), "@PSU": (352, 117, 280), "@AC230": (420, 832, 275),
            "@QUAT": (220, 20, 65), "@MT": (365, 5, 300), "@NAP": (220, 400, 353), "@VACH": (220, 250, 245), "@TANNHIET": (220, 190, 60)})
for i in (1, 2, 3):
    POS["F%d" % i] = (130 + 35 * i, 675, 161)                      # cau chi luoi (khoi 31), tren noc kenh
    POS["L%d" % (2 * i)] = (220, 365 + 165 * (i - 1), 125)        # cuon 300 uH (khoi 7): 3 cuon thang hang TRONG kenh gio, day ra qua oc siet cap
    POS["R%d" % (2 * i - 1)] = ((110, 778, 182), (175, 785, 182), (230, 785, 182))[i - 1]     # dien tro nap AC (khoi 19): tang tren
    POS["R%d" % (2 * i)] = ((110, 778, 146), (175, 785, 146), (230, 785, 146))[i - 1]          # dien tro dap Rd (khoi 30): bat len noc kenh
    POS["RT%d" % i] = (98 + 122 * (i - 1), 190, 122)
for n in range(10, 13): POS["FB%d" % n] = (109, 527, 171)     # de 3 cuc sat bo R (khoi 35)
for n in range(1, 10): POS["FB%d" % n] = (109, 695 - 54 * ((n - 1) % 3), 171)   # 3 de 3 cuc (khoi 32)
for n in range(4, 9): POS["FS%d" % n] = (27, 386, 190) if n <= 6 else (416, 756, 274)   # khoi 33
for g, cx, hy in (("G-A", 85, 137), ("G-B", 207, 137), ("G-C", 329, 137)): POS[g] = (V.X0 + cx, hy, V.ZB + 16)      # D-1: bo driver up ngang, giac X23/25/27 o canh truoc bo
def pos(end):
    if end.startswith("@"): return POS[end.split(":")[0]]
    r = end.split(".")[0]
    if r in POS: return POS[r]
    return POS[BOARD[r]]
def length(a, b, loai):
    if loai == "CAM": return 0
    pa, pb = pos(a), pos(b)
    return int(math.ceil((sum(abs(u - v) for u, v in zip(pa, pb)) + 200) / 50.0) * 50)

# ------------------------------------------------------------------ kiem tra
DE_TRONG = {"X2.3": "coc OUT_P tren P1 con lai tu ban truoc (nhanh nap DC nay nam tren khung) - bo o lan sua PCB sau", "J8.1": "quat lay 24 V thang tu nguon phu qua cau chi rieng, khong qua bo C (xem 7-lam-mat/09)"}
err = []; warn = []
par = {}
def find(x):
    par.setdefault(x, x)
    while par[x] != x: par[x] = par[par[x]]; x = par[x]
    return x
def node(end):
    if end.startswith("@"): return end
    r, p = end.split(".", 1)
    if BOARD[r] == "KHUNG" or hall_sec(r, p): return end
    return "%s|%s" % (BOARD[r], pinnet[end])                       # chan cung bo, cung net = 1 nut (noi bang dong tren PCB)
extnet = {}; nwire = collections.Counter(); used = set()
for c in CAB:
    c["len"] = 0
    for a, b, m in c["loi"]:
        na = nb = None
        for e in (a, b):
            if not e.startswith("@") and e not in pinnet: err.append("%s: dau %s khong co trong netlist" % (c["id"], e))
        if a in pinnet: na = pinnet[a]
        if b in pinnet: nb = pinnet[b]
        if na and nb and na != nb: err.append("%s: %s (net %s) noi voi %s (net %s) - KHAC NET" % (c["id"], a, na, b, nb))
        n = na or nb
        for e in (a, b):
            if e.startswith("@") and n:
                if extnet.setdefault(e, n) != n: err.append("%s: diem ngoai %s da thuoc net %s, nay lai noi net %s" % (c["id"], e, extnet[e], n))
        if all(e in pinnet or e.startswith("@") for e in (a, b)): par[find(node(a))] = find(node(b))
        used.add(a); used.add(b)
        if c["loai"] != "CAM": nwire[a] += 1; nwire[b] += 1
        c["len"] = max(c["len"], length(a, b, c["loai"]))
nchk = 0
for n, v in sorted(nets.items()):
    bs = {BOARD[r] for r, p in v}
    if len(bs) < 2 and "KHUNG" not in bs: continue
    nchk += 1
    comp = collections.defaultdict(list)
    for r, p in v:
        if "%s.%s" % (r, p) in DE_TRONG: continue
        comp[find(node("%s.%s" % (r, p)))].append("%s.%s" % (r, p))
    if len(comp) > 1: err.append("NET HO: %s chia thanh %d cum chua noi voi nhau: %s" % (n, len(comp), " | ".join(" ".join(x[:5]) for x in comp.values())))
for e in sorted(pinnet):
    r = e.split(".")[0]
    if re.match(r"X\d+$", r) and e not in used and e in DE_TRONG: warn.append("%s de trong co chu y: %s" % (e, DE_TRONG[e]))
    elif re.match(r"X\d+$", r) and e not in used: err.append("CHAN GIAC BO TRONG: %s (net %s) khong co loi cap nao" % (e, pinnet[e]))
    if re.match(r"J[5-8]$", r) and e not in used:
        if e in DE_TRONG: warn.append("%s de trong co chu y: %s" % (e, DE_TRONG[e]))
        else: err.append("CHAN GIAC BO TRONG: %s (net %s)" % (e, pinnet[e]))
for e, k in sorted(nwire.items()):
    lim = 12 if e in ("@PE", "@XT1:24S", "@XT1:24V", "@PSU:+24V", "@PSU:0V") else 2
    if k > lim: err.append("QUA NHIEU DAY TREN MOT DAU CUC: %s co %d day (gioi han %d)" % (e, k, lim))
    elif k == 2 and not e.startswith("@"): warn.append("%s: 2 day tren mot dau cuc (dung dau cot doi hoac 2 dau cot chong lung)" % e)

# ------------------------------------------------------------------ xuat bang
NHOM = collections.OrderedDict([("luc", "Mạch lực và nối đất"), ("nhanh", "Nhánh phụ cao áp (bo P2, điện trở nạp / dập / xả)"), ("do", "Dây lấy mẫu cao áp sang bo S"),
                                ("th", "Tín hiệu"), ("dk", "Điều khiển 24 V (qua cầu đấu XT1)"), ("ngoai", "Thiết bị chưa có trong schematic"), ("cam", "Cắm trực tiếp bo–bo")])
def lbl(e):
    if e.startswith("@"):
        k = e[1:].split(":"); nm = {"PE": "Cọc PE vỏ", "XT1": "XT1", "PSU": "Nguồn phụ", "AC230": "Giắc 230 V phụ", "QUAT": "Quạt", "MT": "Mặt trước", "NAP": "Nắp", "VACH": "Vách ngăn", "TANNHIET": "Đế tản nhiệt"}[k[0]]
        return nm + (" " + k[1] if len(k) > 1 else "")
    r = e.split(".")[0]; b = BOARD[r]
    return e if b == "KHUNG" else "%s %s" % (b, e)
with open(OUT + "/danh-sach-cap.csv", "w", newline="", encoding="utf-8-sig") as f:
    w = csv.writer(f); w.writerow(["Ma cap", "Nhom", "Ten / tuyen", "Loai day", "Tiet dien loi [mm2]", "So loi", "Chieu dai uoc luong [mm]", "Ghi chu"])
    for c in CAB: w.writerow([c["id"], NHOM[c["nhom"]], c["ten"], LOAI[c["loai"]][0], LOAI[c["loai"]][1], len(c["loi"]), c["len"], c["ghi"]])
with open(OUT + "/danh-sach-loi.csv", "w", newline="", encoding="utf-8-sig") as f:
    w = csv.writer(f); w.writerow(["Ma cap", "Loi so", "Dau A", "Dau B", "Net (schematic)", "Mau / danh dau", "Loai day"])
    for c in CAB:
        for i, (a, b, m) in enumerate(c["loi"], 1): w.writerow([c["id"], i, lbl(a), lbl(b), pinnet.get(a) or pinnet.get(b) or "(ngoai schematic)", m, c["loai"]])
tong = collections.OrderedDict()
for c in CAB:
    if c["loai"] == "CAM": continue
    multi = c["loai"] in ("TP8", "TP6", "S3", "CAN")                # cap nhieu loi: tinh theo met cap; day don: tinh theo tung loi
    if c["loai"] == "TP1": q = sum(length(a, b, c["loai"]) for a, b, m in c["loi"][:3])
    else: q = c["len"] if multi else sum(length(a, b, c["loai"]) for a, b, m in c["loi"])
    tong[c["loai"]] = tong.get(c["loai"], 0) + q
with open(OUT + "/tong-hop-day.csv", "w", newline="", encoding="utf-8-sig") as f:
    w = csv.writer(f); w.writerow(["Loai", "Mo ta", "Tong chieu dai uoc luong [m]", "De nghi mua [m] (+30 %, lam tron)"])
    for k, q in tong.items(): w.writerow([k, LOAI[k][0], "%.1f" % (q / 1000.0), "%d" % math.ceil(q * 1.3 / 1000.0)])
with open(OUT + "/bang-cap.md", "w", encoding="utf-8") as f:
    f.write("# Bảng cáp (sinh tự động bằng `tools/gen_dau_noi.py` — không sửa tay)\n\nChiều dài là ước lượng từ mô hình khối 3D (đường đi vuông góc + 200 mm dư), sai số ±30 %; phải đo lại trên mẫu thật.\n")
    for k, ten in NHOM.items():
        f.write("\n## %s\n\n| Mã | Tuyến | Loại dây | Số lõi | Dài ~ [mm] | Ghi chú |\n|---|---|---|---|---|---|\n" % ten)
        for c in CAB:
            if c["nhom"] == k: f.write("| %s | %s | %s | %d | %s | %s |\n" % (c["id"], c["ten"], c["loai"], len(c["loi"]), c["len"] or "—", c["ghi"]))
    f.write("\n## Loại dây\n\n| Mã loại | Mô tả | Tổng dài ước lượng |\n|---|---|---|\n")
    for k, (d, s) in LOAI.items(): f.write("| %s | %s | %s |\n" % (k, d, "%.1f m" % (tong[k] / 1000.0) if k in tong else "—"))
    f.write("\n## Từng lõi\n\n| Mã cáp | Lõi | Đầu A | Đầu B | Net | Màu / đánh dấu |\n|---|---|---|---|---|---|\n")
    for c in CAB:
        if c["loai"] == "CAM": continue
        for i, (a, b, m) in enumerate(c["loi"], 1): f.write("| %s | %d | %s | %s | %s | %s |\n" % (c["id"], i, lbl(a), lbl(b), pinnet.get(a) or pinnet.get(b) or "(ngoài schematic)", m))
# bang dau day theo tung giac / dau cuc
byend = collections.defaultdict(list)
for c in CAB:
    for i, (a, b, m) in enumerate(c["loi"], 1): byend[a].append((c["id"], i, b)); byend[b].append((c["id"], i, a))
def ekey(e):
    r, _, p = e.lstrip("@").partition(":" if e.startswith("@") else ".")
    return (re.sub(r"\d+", "", r), int(re.search(r"\d+", r).group(0)) if re.search(r"\d", r) else 0, int(p) if p.isdigit() else 99, p)
with open(OUT + "/bang-dau-day-theo-giac.md", "w", encoding="utf-8") as f:
    f.write("# Bảng đấu dây theo từng giắc / đầu cực (sinh tự động — không sửa tay)\n\nDùng khi lắp: đứng ở một giắc, mỗi chân đi cáp nào, lõi nào, tới đâu.\n")
    grp = collections.OrderedDict()
    for e in sorted(byend, key=ekey):
        if e.startswith("@"): g = "Ngoài schematic: " + lbl(e).split(" ")[0] if e.startswith("@XT1") else "Ngoài schematic: " + lbl(e.split(":")[0])
        else:
            r = e.split(".")[0]; g = "%s — %s" % (("Bo " + BOARD[r]) if BOARD[r] != "KHUNG" else "Gắn khung", r)
        grp.setdefault(g, []).append(e)
    for g, es in grp.items():
        f.write("\n**%s**\n\n| Chân / cực | Net | Cáp – lõi | Đi tới |\n|---|---|---|---|\n" % g)
        for e in es:
            p = e.split(":", 1)[1] if ":" in e else (e.split(".", 1)[1] if "." in e else "—")
            f.write("| %s | %s | %s | %s |\n" % (p, pinnet.get(e) or extnet.get(e, "—"), ", ".join("%s–%d" % (w_, i) for w_, i, o in byend[e]), ", ".join(lbl(o) for w_, i, o in byend[e])))
ncore = sum(len(c["loi"]) for c in CAB if c["loai"] != "CAM")
with open(OUT + "/kiem-tra-dau-noi.txt", "w", encoding="utf-8") as f:
    f.write("Kiem tra dau noi (gen_dau_noi.py): %d cap/bo day + %d cho cam truc tiep, %d loi day; %d net da kiem lien thong; %d LOI\n\n" % (sum(c["loai"] != "CAM" for c in CAB), sum(c["loai"] == "CAM" for c in CAB), ncore, nchk, len(err)))
    f.write("\n".join(err) + "\n\nLuu y (%d):\n" % len(warn) + "\n".join(warn) + "\n")

# ------------------------------------------------------------------ so do (PNG + SVG)
FN = "C:/Windows/Fonts/arial.ttf"; FB = "C:/Windows/Fonts/arialbd.ttf"
class Cv:
    def __init__(s, w, h, sc=2):
        s.w, s.h, s.sc = w, h, sc; s.im = Image.new("RGB", (w * sc, h * sc), "white"); s.d = ImageDraw.Draw(s.im); s.svg = []; s.fc = {}
    def font(s, size, bold):
        k = (size, bold)
        if k not in s.fc: s.fc[k] = ImageFont.truetype(FB if bold else FN, size * s.sc)
        return s.fc[k]
    def rect(s, x, y, w, h, fill="#ffffff", stroke="#000000", sw=1.5):
        s.d.rectangle((x * s.sc, y * s.sc, (x + w) * s.sc, (y + h) * s.sc), fill=fill, outline=stroke, width=max(1, int(sw * s.sc)))
        s.svg.append('<rect x="%.1f" y="%.1f" width="%.1f" height="%.1f" fill="%s" stroke="%s" stroke-width="%.1f"/>' % (x, y, w, h, fill, stroke, sw))
    def line(s, pts, col="#000000", sw=2, dash=False):
        if dash:
            (x0, y0), (x1, y1) = pts; L = math.hypot(x1 - x0, y1 - y0); n = max(1, int(L / 12))
            for i in range(n):
                a, b = i / n, (i + 0.55) / n
                s.d.line(((x0 + (x1 - x0) * a) * s.sc, (y0 + (y1 - y0) * a) * s.sc, (x0 + (x1 - x0) * b) * s.sc, (y0 + (y1 - y0) * b) * s.sc), fill=col, width=int(sw * s.sc))
        else: s.d.line([(x * s.sc, y * s.sc) for x, y in pts], fill=col, width=int(sw * s.sc))
        s.svg.append('<polyline points="%s" fill="none" stroke="%s" stroke-width="%.1f"%s/>' % (" ".join("%.1f,%.1f" % p for p in pts), col, sw, ' stroke-dasharray="7,5"' if dash else ""))
    def tw(s, txt, size, bold=False): return s.d.textlength(txt, font=s.font(size, bold)) / s.sc
    def text(s, x, y, txt, size=13, bold=False, col="#000000", anchor="l"):
        f = s.font(size, bold); w = s.d.textlength(txt, font=f) / s.sc
        xx = x - w / 2 if anchor == "m" else x - w if anchor == "r" else x
        s.d.text((xx * s.sc, y * s.sc), txt, font=f, fill=col)
        s.svg.append('<text x="%.1f" y="%.1f" font-family="Arial" font-size="%d"%s fill="%s">%s</text>' % (xx, y + size, size, ' font-weight="bold"' if bold else "", col, txt.replace("&", "&amp;").replace("<", "&lt;")))
    def save(s, name):
        s.im.save(name + ".png"); open(name + ".svg", "w", encoding="utf-8").write('<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 %d %d" width="%d" height="%d">\n<rect width="100%%" height="100%%" fill="#ffffff"/>\n%s\n</svg>\n' % (s.w, s.h, s.w, s.h, "\n".join(s.svg)))
COL = {"A2.5K": "#e67e22", "A35": "#c0392b", "D16": "#8e44ad", "PE16": "#2e8b57", "PE4": "#2e8b57", "A2.5": "#e67e22", "D2.5": "#b565c9", "HV0.5": "#d4a017", "TP8": "#1f6fb5", "TP6": "#1f6fb5", "S3": "#16a2b8",
       "TP1": "#16a2b8", "C0.75": "#555555", "C1.5": "#555555", "CAN": "#1f6fb5", "CAM": "#000000"}
def clip(bx, cx, cy, tx, ty):
    x, y, w, h = bx; dx, dy = tx - cx, ty - cy
    if dx == 0 and dy == 0: return cx, cy
    k = min((w / 2) / abs(dx) if dx else 1e9, (h / 2) / abs(dy) if dy else 1e9)
    return cx + dx * k, cy + dy * k
def draw(name, title, sub, size, boxes, refbox, groups, legend, anchors=None):
    cv = Cv(*size); cv.text(30, 18, title, 22, True); cv.text(30, 50, sub, 13, col="#444444")
    link = collections.OrderedDict()
    for c in CAB:
        if c["nhom"] not in groups: continue
        for a, b, m in c["loi"]:
            ka, kb = refbox(a), refbox(b)
            assert ka in boxes and kb in boxes, (c["id"], a, b, ka, kb)
            if ka == kb: continue
            k = tuple(sorted((ka, kb))); link.setdefault(k, collections.OrderedDict()).setdefault(c["id"], c)
    labels = []
    for (ka, kb), cs in link.items():
        A, B = boxes[ka], boxes[kb]; ca = (A[0] + A[2] / 2, A[1] + A[3] / 2); cb = (B[0] + B[2] / 2, B[1] + B[3] / 2)
        if anchors and (ka, kb) in anchors: ca, cb = anchors[(ka, kb)]; p0, p1 = ca, cb
        else: p0 = clip(A[:4], ca[0], ca[1], cb[0], cb[1]); p1 = clip(B[:4], cb[0], cb[1], ca[0], ca[1])
        c0 = list(cs.values())[0]; heavy = c0["loai"] in ("A35", "D16")
        cv.line([p0, p1], COL[c0["loai"]], 4 if heavy else 2, dash=c0["loai"] == "CAM")
        ids = list(cs); txt = ids[0] if len(ids) == 1 else (ids[0] + "…" + ids[-1][1:] if len(ids) > 2 and [int(i[1:]) for i in ids] == list(range(int(ids[0][1:]), int(ids[0][1:]) + len(ids))) else " + ".join(ids))
        n = sum(len(c["loi"]) for c in cs.values()); txt2 = "%d × %s" % (n, c0["loai"]) if len({c["loai"] for c in cs.values()}) == 1 else "%d lõi" % n
        labels.append(((p0[0] + p1[0]) / 2, (p0[1] + p1[1]) / 2, txt, txt2, COL[c0["loai"]]))
    for k, (x, y, w, h, t1, t2, fill) in boxes.items():
        cv.rect(x, y, w, h, fill)
        lines = [t1] + (t2.split("\n") if t2 else []); y0 = y + h / 2 - (len(lines) * 17) / 2
        for i, l in enumerate(lines): cv.text(x + w / 2, y0 + i * 17, l, 14 if i == 0 else 11, i == 0, anchor="m")
    for x, y, a, b, col in labels:
        w = max(cv.tw(a, 12, True), cv.tw(b, 10)) + 8
        cv.rect(x - w / 2, y - 15, w, 30, "#ffffff", col, 1); cv.text(x, y - 14, a, 12, True, col, "m"); cv.text(x, y + 1, b, 10, False, "#333333", "m")
    lx, ly = legend
    cv.text(lx, ly, "Chú giải", 13, True)
    for i, (k, tx) in enumerate([(k, LOAI[k][0]) for k in LOAI if any(c["loai"] == k and c["nhom"] in groups for c in CAB)]):
        cv.line([(lx, ly + 30 + i * 19), (lx + 34, ly + 30 + i * 19)], COL[k], 4 if k in ("A35", "D16") else 2, dash=k == "CAM"); cv.text(lx + 42, ly + 22 + i * 19, "%s — %s" % (k, tx), 11)
    cv.text(30, size[1] - 24, "RB AC/DC 50 kW — bản nháp 13/12/2026 — sinh từ netlist bằng tools/gen_dau_noi.py — chưa được kỹ sư duyệt, không dùng để sản xuất", 11, col="#777777")
    cv.save(OUT + "/" + name)
GR, YE, BL, OR = "#eef3f8", "#fdf6e3", "#e8f4ea", "#fdebd8"
# --- so do A: mach luc + cao ap
BA = collections.OrderedDict([
    ("J1", (40, 130, 130, 90, "J1", "Cầu đấu lưới\nL1 L2 L3 PE (M8)", OR)), ("F", (240, 130, 140, 90, "F1–F3", "Cầu chì aR\n160 A", OR)), ("FL1", (450, 130, 150, 90, "FL1", "Cuộn chặn\nđồng pha", OR)),
    ("R", (680, 130, 160, 90, "Bo R", "rơ-le AC K1\nX4 lưới · X5 ra L (M6)", GR)), ("FBp", (960, 215, 150, 60, "FB10–FB12", "Cầu chì mạch nạp\n(sát bo R)", YE)), ("Lc", (1180, 130, 150, 90, "L2 L4 L6", "Cuộn cảm phía bộ\nbiến đổi 3 × 300 µH", OR)), ("Uac", (1370, 20, 130, 70, "U1–U3", "Hall AC\n(cáp luồn qua)", YE)),
    ("P1", (1540, 100, 230, 900, "Bo P1", "công suất + DC-link\n\nX1: AC (M6)\nX2: DC (M6)\nX3: điện trở xả\nX7: lấy mẫu áp bus", GR)),
    ("FB", (520, 330, 130, 60, "FB1–FB9", "Cầu chì nhánh 10×38", YE)), ("FS", (1000, 610, 150, 70, "FS4–FS8", "Cầu chì dây đo 1 A\n(gắn trên dây)", YE)),
    ("K2", (850, 420, 130, 60, "K2", "Contactor nạp AC\n(ray DIN)", OR)), ("Rpre", (1010, 330, 150, 70, "R1 R3 R5", "Điện trở nạp AC\n3 × 22 Ω", YE)), ("Rd", (760, 330, 150, 70, "R2 R4 R6", "Điện trở dập Rd\n3 × 0,5 Ω", YE)),
    ("P2", (470, 500, 330, 130, "Bo P2", "lọc lưới\nX11 lưới · X12 trước K1\nX14 từ Rd · X15 PE · X17 lấy mẫu áp lưới (qua FS1–3)", GR)),
    ("S", (880, 740, 260, 110, "Bo S", "đo áp cách ly\nX18 lưới · X19 bus · X20 cổng DC", GR)),
    ("R31", (1230, 470, 150, 60, "R31", "Điện trở xả 750 Ω", YE)), ("R32", (1230, 590, 150, 60, "R32", "Điện trở nạp DC 220 Ω", YE)),
    ("Fdc", (1330, 830, 150, 70, "F5, F6 + U4", "Cầu chì DC 80 A\n+ Hall DC", OR)), ("Kdc", (1130, 930, 180, 90, "K3 K4 K5 K6", "Contactor DC\nECK100B 1000 V", OR)), ("F4", (1330, 1030, 150, 60, "F4", "Cầu chì nhánh xả 2 A", YE)), ("J2", (880, 930, 150, 90, "J2", "Cầu đấu cổng DC\nDC+ DC− PE (M8)", OR)),
    ("PE", (40, 930, 130, 90, "Cọc PE", "nối đất vỏ (M8)", BL))])
MA = {"K2": "K2", "J1": "J1", "F1": "F", "F2": "F", "F3": "F", "FL1": "FL1", "U1": "Uac", "U2": "Uac", "U3": "Uac", "U4": "Fdc", "F5": "Fdc", "F6": "Fdc", "F4": "F4", "K5": "Kdc", "K6": "Kdc", "L2": "Lc", "L4": "Lc", "L6": "Lc", "R1": "Rpre", "R3": "Rpre", "R5": "Rpre",
      "R2": "Rd", "R4": "Rd", "R6": "Rd", **{"FB%d" % n: "FB" for n in range(1, 10)}, **{"FB%d" % n: "FBp" for n in range(10, 13)}, **{"FS%d" % n: "FS" for n in range(4, 9)}, "R31": "R31", "R32": "R32", "K3": "Kdc", "K4": "Kdc", "J2": "J2", "@PE": "PE"}
def rbA(e):
    r = e.split(".")[0].split(":")[0]
    return MA[r] if r in MA else BOARD[r]
draw("so-do-dau-noi-luc", "Sơ đồ đấu nối 1/2 — mạch lực, nhánh cao áp và dây lấy mẫu", "Mỗi đường là một bó dây; nhãn = mã cáp và số lõi × loại dây. Chi tiết từng lõi: bang-cap.md, bang-dau-day-theo-giac.md.",
     (1820, 1330), BA, rbA, ("luc", "nhanh", "do"), (40, 1130))
# --- so do B: tin hieu + dieu khien
BB = collections.OrderedDict([
    ("P1", (40, 250, 130, 600, "Bo P1", "X8, X9, X10\n(hàng chân\n9 cực)", GR)),
    ("S", (330, 110, 230, 80, "Bo S", "đo áp cách ly — X21", GR)),
    ("G-A", (330, 270, 230, 70, "Bo G-A", "driver pha A — X22, X23", GR)), ("G-B", (330, 400, 230, 70, "Bo G-B", "driver pha B — X24, X25", GR)), ("G-C", (330, 530, 230, 70, "Bo G-C", "driver pha C — X26, X27", GR)),
    ("HALL", (330, 680, 230, 80, "U1–U4", "4 cảm biến Hall gắn khung\n(giắc riêng trên cảm biến)", YE)), ("RT", (330, 830, 230, 70, "RT1–RT3", "3 NTC trên đế tản nhiệt", YE)),
    ("C", (790, 240, 260, 560, "Bo C", "điều khiển\n\nX28 ← bo S\nX29–X31 → driver\nX32–X35 ← Hall\nX36 ← NTC\nX37 cuộn K1–K6, giữ K1\nX38 tiếp điểm phụ\nJ5 CAN · J6 E-STOP\nJ7 24 V · J8 quạt", GR)),
    ("PSU", (700, 80, 190, 70, "Nguồn phụ", "24 V 240 W", BL)), ("AC230", (960, 5, 230, 55, "Giắc 230 V phụ", "từ sơ cấp biến áp", BL)), ("MT", (960, 80, 230, 70, "Mặt trước", "2 giắc CAN · giắc E-STOP", BL)), ("QUAT", (810, 900, 220, 70, "6 quạt 24 V, 4 dây", "4 × 120 mm + 2 × 80 mm", BL)),
    ("XT1", (1250, 300, 190, 440, "XT1", "cầu đấu điều khiển\n\n1–2: +24V_SAFE\n3–8: cuộn K1…K6\n9: giữ K1\n10: +24 V\n11–13: tiếp điểm\nphụ K1, K3, K4", BL)),
    ("Rb", (1600, 130, 200, 70, "Bo R — X6", "cuộn hút + giữ K1, tiếp điểm phụ", GR)), ("K3", (1600, 260, 200, 70, "K3", "cuộn A1/A2 + tiếp điểm 13/14", OR)), ("K4", (1600, 390, 200, 70, "K4", "cuộn A1/A2 + tiếp điểm 13/14", OR)),
    ("P2x", (1600, 540, 200, 70, "K2", "contactor nạp AC (ray DIN) — cuộn", OR)), ("K5", (1600, 670, 200, 70, "K5", "contactor nạp DC — cuộn", OR)), ("K6", (1600, 800, 200, 70, "K6", "contactor xả — cuộn", OR))])
def rbB(e):
    if e.startswith("@"): return e[1:].split(":")[0]
    r = e.split(".")[0]
    if r in ("U1", "U2", "U3", "U4"): return "HALL"
    if r.startswith("RT"): return "RT"
    if r in ("K3", "K4", "K5", "K6"): return r
    if r == "K2": return "P2x"
    if r == "X6": return "Rb"
    return BOARD[r]
CAB_ALL = CAB
CAB = [c for c in CAB_ALL if c["id"] != "W64"]
draw("so-do-dau-noi-tin-hieu", "Sơ đồ đấu nối 2/2 — tín hiệu, điều khiển 24 V và các bo cắm trực tiếp", "Mỗi đường là một cáp hoặc bó dây; nhãn = mã cáp và số lõi × loại dây. Đường đứt = cắm trực tiếp bo–bo, không dây.",
     (1840, 1120), BB, rbB, ("th", "dk", "ngoai", "cam"), (1250, 900))
CAB = CAB_ALL
print("dau noi: %d cap + %d cho cam, %d loi day, %d net kiem lien thong | %d LOI, %d luu y" % (sum(c["loai"] != "CAM" for c in CAB), sum(c["loai"] == "CAM" for c in CAB), ncore, nchk, len(err), len(warn)))
for e in err[:40]: print("  " + e)
for k, q in tong.items(): print("  %-6s %6.1f m" % (k, q / 1000.0))
sys.exit(1 if err else 0)
