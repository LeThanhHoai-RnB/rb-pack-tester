# -*- coding: utf-8 -*-
"""Lập báo cáo HTML (in ra PDF bằng trình duyệt) cho MỘT lần chạy có pack của RB Pack Tester.

    python -X utf8 bao_cao_lan_chay.py --data D:/rb-console-data --run <mã lần chạy>
           --flow <file quy trình .json> --profile <hồ sơ giới hạn .json> --out <file .html> [--ver <phiên bản>]

Chỉ đọc dữ liệu đã ghi của lần chạy (run.json, tele.csv, events.csv, dcir.jsonl, temps.csv) và hồ sơ giới hạn;
không nối tủ, không sửa dữ liệu. Giới hạn đọc từ hồ sơ lúc chạy — không ghi sẵn con số nào trong mã.
"""
import argparse, csv, html, json, os, re, sys


def num(s):
    try:
        return float(s)
    except Exception:
        return None


def load_csv(p):
    if not os.path.exists(p):
        return []
    with open(p, encoding="utf-8-sig", newline="") as f:
        return list(csv.DictReader(f))


def fmt(v, d=1, unit=""):
    if v is None:
        return "—"
    s = f"{v:.{d}f}".replace(".", ",")
    return s + (" " + unit if unit else "")


def hms(sec):
    sec = int(round(sec))
    return f"{sec // 60}:{sec % 60:02d}"


def segments(rows):
    """Chia đoạn theo dấu dòng điện trong lúc phase = Running."""
    segs, cur = [], None
    for r in rows:
        if r["phase"] != "Running":
            kind = None
        else:
            i = r["I"] or 0.0
            kind = "Xả" if i < -1 else "Sạc" if i > 1 else "Nghỉ"
        if kind is None:
            cur = None
            continue
        if cur is None or cur["kind"] != kind:
            cur = {"kind": kind, "rows": []}
            segs.append(cur)
        cur["rows"].append(r)
    # gộp đoạn "Nghỉ" rất ngắn (chuyển bước) vào đoạn kế tiếp
    out = []
    for s in segs:
        dur = s["rows"][-1]["t"] - s["rows"][0]["t"]
        if s["kind"] == "Nghỉ" and dur < 20 and s is not segs[-1]:
            continue
        out.append(s)
    return out


def svg_chart(title, series, t0, t1, bands, w=720, h=246):
    """series: [(tên, màu, [(t, v)], trục 'L'|'R', đơn vị)]"""
    ml, mr, mt, mb = 56, 56, 42, 30
    pw, ph = w - ml - mr, h - mt - mb
    out = [f'<svg viewBox="0 0 {w} {h}" width="100%" xmlns="http://www.w3.org/2000/svg" font-family="Segoe UI, Arial" font-size="11">']
    out.append(f'<text x="{ml}" y="15" font-size="12" font-weight="600" fill="#111">{html.escape(title)}</text>')
    X = lambda t: ml + (t - t0) / max(1e-9, t1 - t0) * pw
    for (a, b, lab, col) in bands:
        out.append(f'<rect x="{X(a):.1f}" y="{mt}" width="{max(0.5, X(b) - X(a)):.1f}" height="{ph}" fill="{col}"/>')
        out.append(f'<text x="{(X(a) + X(b)) / 2:.1f}" y="{mt + 12}" text-anchor="middle" fill="#555">{html.escape(lab)}</text>')
    out.append(f'<rect x="{ml}" y="{mt}" width="{pw}" height="{ph}" fill="none" stroke="#999"/>')
    rng = {}
    for side in "LR":
        vals = [v for (_, _, pts, s, _) in series if s == side for (_, v) in pts if v is not None]
        if not vals:
            continue
        lo, hi = min(vals), max(vals)
        if hi - lo < 1e-9:
            lo, hi = lo - 1, hi + 1
        pad = (hi - lo) * 0.08
        rng[side] = (lo - pad, hi + pad)
    for side, (lo, hi) in rng.items():
        for k in range(5):
            v = lo + (hi - lo) * k / 4
            y = mt + ph - (v - lo) / (hi - lo) * ph
            if side == "L":
                out.append(f'<line x1="{ml}" y1="{y:.1f}" x2="{ml + pw}" y2="{y:.1f}" stroke="#e3e3e3"/>')
                out.append(f'<text x="{ml - 5}" y="{y + 4:.1f}" text-anchor="end" fill="#333">{fmt(v, 3 if hi - lo < 0.5 else 1 if hi - lo < 50 else 0)}</text>')
            else:
                out.append(f'<text x="{ml + pw + 5}" y="{y + 4:.1f}" fill="#333">{fmt(v, 3 if hi - lo < 0.5 else 1 if hi - lo < 50 else 0)}</text>')
    step = 60 if t1 - t0 <= 900 else 120 if t1 - t0 <= 1800 else 300
    t = (int(t0 / step) + 1) * step
    while t < t1:
        out.append(f'<line x1="{X(t):.1f}" y1="{mt + ph}" x2="{X(t):.1f}" y2="{mt + ph + 4}" stroke="#666"/>')
        out.append(f'<text x="{X(t):.1f}" y="{mt + ph + 16}" text-anchor="middle" fill="#333">{int(t // 60)}</text>')
        t += step
    out.append(f'<text x="{ml + pw}" y="{h - 2}" text-anchor="end" fill="#555">phút kể từ lúc bắt đầu</text>')
    lx = ml
    for (name, col, pts, side, unit) in series:
        if side not in rng:
            continue
        lo, hi = rng[side]
        p = " ".join(f"{X(tt):.1f},{mt + ph - (v - lo) / (hi - lo) * ph:.1f}" for (tt, v) in pts if v is not None)
        out.append(f'<polyline points="{p}" fill="none" stroke="{col}" stroke-width="1.6"/>')
        lab = f"{name} ({unit}, trục {'trái' if side == 'L' else 'phải'})"
        out.append(f'<line x1="{lx}" y1="28" x2="{lx + 18}" y2="28" stroke="{col}" stroke-width="2.5"/><text x="{lx + 22}" y="32" fill="#111">{html.escape(lab)}</text>')
        lx += 30 + 6.2 * len(lab)
    out.append("</svg>")
    return "".join(out)


def logo_uri(data_dir, who):
    """Logo của trạm (logo-vendor.* / logo-customer.* trong thư mục dữ liệu, ngoài Git) -> data URI; không có file -> ''."""
    import base64
    for ext, mime in (("png", "image/png"), ("jpg", "image/jpeg"), ("jpeg", "image/jpeg"), ("svg", "image/svg+xml"), ("webp", "image/webp")):
        p = os.path.join(data_dir, f"logo-{who}.{ext}")
        try:
            if os.path.isfile(p) and 0 < os.path.getsize(p) <= 1_000_000:
                return f"data:{mime};base64," + base64.b64encode(open(p, "rb").read()).decode("ascii")
        except OSError:
            pass
    return ""


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--data", required=True)
    ap.add_argument("--run", required=True)
    ap.add_argument("--flow", required=True)
    ap.add_argument("--profile", required=True)
    ap.add_argument("--out", required=True)
    ap.add_argument("--ver", default="")
    ap.add_argument("--csv", default="", help="ghi thêm file log dạng bảng (CSV) ra đường dẫn này")
    ap.add_argument("--img", action="append", default=[], help="ảnh chụp giao diện: <file>=<chú thích>, lặp lại được")
    a = ap.parse_args()

    rd = os.path.join(a.data, "his", a.run)
    run = json.load(open(os.path.join(rd, "run.json"), encoding="utf-8"))
    st = json.load(open(os.path.join(a.data, "settings.json"), encoding="utf-8"))
    flow = json.load(open(a.flow, encoding="utf-8"))
    lim = json.load(open(a.profile, encoding="utf-8")).get("limits", {})
    tele = load_csv(os.path.join(rd, "tele.csv"))
    rows = []
    for r in tele:
        d = {k: num(v) for k, v in r.items()}
        d["phase"], d["cabStatus"], d["dcAlarm"] = r["phase"], r.get("cabStatus", ""), r.get("dcAlarm", "")
        d["step_raw"] = r.get("step", "")
        if d["t"] is not None:
            rows.append(d)
    if not rows:
        sys.exit("lần chạy không có tele.csv")
    temps = load_csv(os.path.join(rd, "temps.csv"))
    tmap = {}
    for r in temps:
        vs = [num(v) for k, v in r.items() if k != "t" and num(v) is not None]
        if vs and num(r["t"]) is not None:
            tmap[num(r["t"])] = (min(vs), max(vs))
    events = load_csv(os.path.join(rd, "events.csv"))
    dcir = []
    p = os.path.join(rd, "dcir.jsonl")
    if os.path.exists(p):
        dcir = [json.loads(l) for l in open(p, encoding="utf-8") if l.strip()]
    # bms.csv: mọi tín hiệu BMS (cột động) — lấy HVIL HS/LS, Pack ERROR Level, nhiệt độ shunt, relay STS (SPEC VinFast)
    bms_hdr, bms_rows = [], []
    bp = os.path.join(rd, "bms.csv")
    if os.path.exists(bp):
        _bl = [r for r in load_csv(bp) if str(r.get("t", "")).strip().lower() != "unit"]
        if _bl:
            bms_hdr = [k for k in _bl[0].keys() if k != "t"]
            bms_rows = _bl

    def bms_col(*suffixes):
        for sfx in suffixes:
            col = next((c for c in bms_hdr if c.lower().endswith(sfx.lower())), None)
            if col is not None:
                return col
        return None

    def bms_at(t, *suffixes):
        """Giá trị gần nhất (tại hoặc trước thời điểm t) của tín hiệu BMS có tên kết thúc bằng một trong các suffix."""
        col = bms_col(*suffixes)
        if col is None:
            return None
        best = None
        for r in bms_rows:
            tt = num(r.get("t"))
            v = num(r.get(col))
            if tt is None or v is None:
                continue
            if t is not None and tt > t + 0.5:
                break
            best = v
        return best

    def bms_span(t0, t1, *suffixes):
        """(min, max) của tín hiệu BMS trong khoảng thời gian [t0, t1]; (None, None) nếu không có số đo."""
        col = bms_col(*suffixes)
        if col is None:
            return (None, None)
        vs = [num(r.get(col)) for r in bms_rows if num(r.get("t")) is not None and t0 <= num(r.get("t")) <= t1]
        vs = [v for v in vs if v is not None]
        return (min(vs), max(vs)) if vs else (None, None)

    segs = segments(rows)
    run_rows = [r for r in rows if r["phase"] == "Running"]
    pre = [r for r in rows if r["phase"] != "Running" and (not run_rows or r["t"] < run_rows[0]["t"]) and (r["V"] or 0) > 1]
    before = pre[-1] if pre else rows[0]
    after = run_rows[-1] if run_rows else rows[-1]

    def trange(r):
        if not tmap:
            return (r.get("Tmin"), r.get("Tmax"))
        k = min(tmap, key=lambda x: abs(x - r["t"]))
        return tmap[k]

    def rng(key):
        o = lim.get(key) or {}
        return (o.get("min"), o.get("max"))

    def judge(v, lo, hi):
        if v is None or (lo is None and hi is None):
            return ""
        ok = (lo is None or v >= lo) and (hi is None or v <= hi)
        return '<b class="ok">Đạt</b>' if ok else '<b class="ng">Không đạt</b>'

    def crit(lo, hi, unit, d=1):
        if lo is None and hi is None:
            return "chưa có trong hồ sơ"
        if lo is not None and hi is not None:
            return f"{fmt(lo, d)} – {fmt(hi, d)} {unit}"
        return (f"≥ {fmt(lo, d)} {unit}" if lo is not None else f"≤ {fmt(hi, d)} {unit}")

    def check_rows(r, soc_key, ocv_key, with_ins, cellv_key="cellV"):
        tlo, thi = trange(r)
        out = []
        if with_ins:
            v = r.get("ins_kOhm")
            lo = lim.get("insulationMinKohm")
            out.append(("Điện trở cách điện (BMS đo)", fmt(v, 0, "kΩ"), crit(lo, None, "kΩ", 0), judge(v, lo, None)))
        lo, hi = rng(soc_key)
        out.append(("SOC (BMS)", fmt(r.get("SOC"), 1, "%"), crit(lo, hi, "%", 0), judge(r.get("SOC"), lo, hi)))
        lo, hi = rng(ocv_key) if ocv_key else (None, None)
        out.append(("Điện áp pack (BMS)", fmt(r.get("V"), 1, "V"), crit(lo, hi, "V", 1), judge(r.get("V"), lo, hi)))
        lo, hi = rng(cellv_key)
        if lo is None and hi is None:
            lo, hi = rng("cellV")
        out.append(("Điện áp cell cao nhất", fmt(r.get("cellVmax"), 3, "V"), crit(lo, hi, "V", 3), judge(r.get("cellVmax"), lo, hi)))
        out.append(("Điện áp cell thấp nhất", fmt(r.get("cellVmin"), 3, "V"), crit(lo, hi, "V", 3), judge(r.get("cellVmin"), lo, hi)))
        dv = r.get("cellVdiff")
        dv_mv = dv * 1000 if dv is not None else None
        lo, hi = rng("cellVdiff")
        out.append(("Chênh áp cell (ΔV)", fmt(dv_mv, 0, "mV"), crit(lo, hi, "mV", 0), judge(dv_mv, lo, hi)))
        lo, hi = rng("tempC")
        out.append(("Nhiệt độ cao nhất (đầu dò)", fmt(thi, 0, "°C"), crit(lo, hi, "°C", 0), judge(thi, lo, hi)))
        out.append(("Nhiệt độ thấp nhất (đầu dò)", fmt(tlo, 0, "°C"), crit(lo, hi, "°C", 0), judge(tlo, lo, hi)))
        dt = (thi - tlo) if thi is not None and tlo is not None else None
        lo, hi = rng("tempDiff")
        out.append(("Chênh nhiệt (ΔT)", fmt(dt, 0, "°C"), crit(lo, hi, "°C", 0), judge(dt, lo, hi)))
        # Tín hiệu từ bms.csv (SPEC VinFast File 2): HVIL HS/LS, Pack ERROR Level, nhiệt độ shunt
        v_hs = bms_at(r["t"], "HVIL_HS_Volt", "HVIL_HS")
        lo, hi = rng("hvil")
        out.append(("HVIL HS (BMS)", fmt(v_hs, 3, "V"), crit(lo, hi, "V", 3), judge(v_hs, lo, hi)))
        v_ls = bms_at(r["t"], "HVIL_LS_Volt", "HVIL_LS")
        out.append(("HVIL LS (BMS)", fmt(v_ls, 3, "V"), crit(lo, hi, "V", 3), judge(v_ls, lo, hi)))
        v_el = bms_at(r["t"], "ERR_LEV", "ErrorLevel")
        lo, hi = rng("errorLevel")
        out.append(("Pack ERROR Level", fmt(v_el, 0), crit(lo, hi, "", 0), judge(v_el, lo, hi)))
        v_st = bms_at(r["t"], "Shunt_temp", "ShuntTemp")
        lo, hi = rng("shuntTemp")
        out.append(("Nhiệt độ shunt", fmt(v_st, 1, "°C"), crit(lo, hi, "°C", 1), judge(v_st, lo, hi)))
        return out

    def during_rows():
        """Kiểm tra TRONG KHI tủ ra dòng (|I| > 1 A): giá trị nhỏ nhất – lớn nhất so với tiêu chí của hồ sơ model."""
        act = [r for r in run_rows if abs(r.get("I") or 0.0) > 1.0]
        if not act:
            return []
        t0, t1 = act[0]["t"], act[-1]["t"]
        def mm(key):
            vs = [r.get(key) for r in act if r.get(key) is not None]
            return (min(vs), max(vs)) if vs else (None, None)
        def span(lo, hi, d, unit):
            if lo is None:
                return "—"
            return fmt(lo, d, unit) if abs(hi - lo) < 10 ** (-d) / 2 else f"{fmt(lo, d)} – {fmt(hi, d, unit)}"
        def jj(vlo, vhi, lo, hi):
            if vlo is None or (lo is None and hi is None):
                return ""
            ok = (lo is None or vlo >= lo) and (hi is None or vhi <= hi)
            return '<b class="ok">Đạt</b>' if ok else '<b class="ng">Không đạt</b>'
        out = []
        chg = [r["I"] for r in act if r["I"] > 1.0]
        dis = [r["I"] for r in act if r["I"] < -1.0]
        def steady(vs):   # bỏ 10 % đầu và cuối (đoạn dòng đang lên/xuống)
            k = len(vs) // 10
            return vs[k:len(vs) - k] if len(vs) >= 10 else vs
        if chg:
            vs = steady(chg); lo, hi = rng("chargeCurrent")
            out.append(("Dòng sạc (BMS đo, đoạn ổn định)", span(min(vs), max(vs), 1, "A"), crit(lo, hi, "A", 1), jj(min(vs), max(vs), lo, hi)))
        if dis:
            vs = steady([-x for x in dis]); lo, hi = rng("dischargeCurrent")
            out.append(("Dòng xả (BMS đo, đoạn ổn định)", span(min(vs), max(vs), 1, "A"), crit(lo, hi, "A", 1), jj(min(vs), max(vs), lo, hi)))
        lo, hi = rng("cellVRun")   # giới hạn riêng khi có dòng; "cellV" là giới hạn lúc nghỉ nên không dùng ở đây
        a_, b_ = mm("cellVmin")[0], mm("cellVmax")[1]
        out.append(("Điện áp cell (thấp nhất – cao nhất)", span(a_, b_, 3, "V") if a_ is not None and b_ is not None else "—", crit(lo, hi, "V", 3), jj(a_, b_, lo, hi) if a_ is not None and b_ is not None else ""))
        lo, hi = rng("tempC")
        ts = [tmap[k] for k in tmap if t0 <= k <= t1]
        a_, b_ = (min(x[0] for x in ts), max(x[1] for x in ts)) if ts else (mm("Tmin")[0], mm("Tmax")[1])
        out.append(("Nhiệt độ đầu dò (thấp nhất – cao nhất)", span(a_, b_, 0, "°C") if a_ is not None and b_ is not None else "—", crit(lo, hi, "°C", 0), jj(a_, b_, lo, hi) if a_ is not None and b_ is not None else ""))
        for name, sfx, key, d, unit in (("Pack ERROR Level (BMS_ERR_LEV)", ("ERR_LEV", "ErrorLevel"), "errorLevel", 0, ""),
                                        ("Trạng thái HV (BMS_HV_Sts)", ("BMS_HV_Sts",), "hvSts", 0, ""),
                                        ("Rơ-le dương chính (BMS_MainPosRelay_STS)", ("MainPosRelay_STS",), "relaySts", 0, ""),
                                        ("Rơ-le âm tổng (BMS_TotalNegRelay_STS)", ("TotalNegRelay_STS",), "relaySts", 0, ""),
                                        ("Nhiệt độ shunt", ("Shunt_temp", "ShuntTemp"), "shuntTemp", 1, "°C")):
            a_, b_ = bms_span(t0, t1, *sfx); lo, hi = rng(key)
            out.append((name, span(a_, b_, d, unit) if a_ is not None else "—", crit(lo, hi, unit, d), jj(a_, b_, lo, hi)))
        return out

    # ---- Bảng kiểm do phần mềm chấm lúc chạy (checks.json, từ 16/12/2026): báo cáo in đúng bảng đã quyết định Đạt/Không đạt, không tự chấm lại.
    chk = None
    try:
        chk = json.load(open(os.path.join(rd, "checks.json"), encoding="utf-8"))
    except Exception:
        chk = None
    CST = {"pass": '<b class="ok">Đạt</b>', "fail": '<b class="ng">Không đạt</b>', "nodata": '<b class="ng">Không đạt</b> (không có số đo)', "skip": "không áp dụng"}
    def chk_rows(stage):
        out = []
        for r in chk["rows"]:
            if r["Stage"] != stage:
                continue
            d, u = int(r["Digits"]), r["Unit"]
            lo_, hi_ = r["Lo"], r["Hi"]
            val = "—" if lo_ is None else fmt(lo_, d, u) if abs(hi_ - lo_) < 10 ** (-d) / 2 else f"{fmt(lo_, d)} – {fmt(hi_, d, u)}"
            name_ = html.escape(r["Name"]) + (f" ({html.escape(r['Signal'])})" if r.get("Signal") else "")
            out.append((name_, val, crit(r["Min"], r["Max"], u, d) if r["Min"] is not None or r["Max"] is not None else "chưa có trong hồ sơ", CST.get(r["Status"], "")))
        return out

    # ================= Số liệu theo từng chu trình (VinFast 16/12/2026) =================
    # Ô tích nằm trong file quy trình: Steps[i].Measure (nhóm số liệu), Steps[i].StopOn (mục tự dừng), Phases (đọc trước / đóng HV / đọc sau / tắt nguồn).
    # Không khai = tất cả. Giới hạn chỉ lấy từ hồ sơ model; mục chưa có giới hạn thì ghi số, không đánh giá.
    e = html.escape
    READ_G = ["state", "insulation", "voltage", "soc", "cellV", "temp", "error", "balance", "hvil", "ambient"]
    phases_cfg = flow.get("Phases") or {}
    def ph_groups(k):
        v = phases_cfg.get(k)
        return READ_G if v is None else [g for g in READ_G if g in v]
    def ph_on(k):
        v = phases_cfg.get(k)
        return v is None or len(v) > 0
    NOSIG = "không có tín hiệu"

    def read_rows(r, which):
        """(nhóm, hạng mục, số đo, tiêu chí, đánh giá) cho Đọc trước / Đọc sau, đã lọc theo ô tích."""
        base = check_rows(r, "soc", "ocvBefore", True, "cellVBefore") if which == "before" else check_rows(r, "socAfter", "ocvAfter", True, "cellVAfter")
        tags = ["insulation", "soc", "voltage", "cellV", "cellV", "cellV", "temp", "temp", "temp", "hvil", "hvil", "error", "hvil"]
        out = [(g,) + tuple(row) for g, row in zip(tags, base)]
        t = r["t"]
        def sig(group, name, sfx, d=0, unit="", key=None):
            v = bms_at(t, *sfx)
            lo, hi = rng(key) if key else (None, None)
            out.append((group, name, fmt(v, d, unit) if v is not None else NOSIG, crit(lo, hi, unit, d), judge(v, lo, hi) if v is not None else ""))
        sig("state", "Trạng thái hệ thống (Sys_STS)", ("BMS_Sys_STS",))
        sig("state", "Trạng thái HVIL (HVIL_STS)", ("BMS_HVIL_STS",))
        sig("state", "Trạng thái HV (HV_Sts)", ("BMS_HV_Sts",))
        sig("state", "Trạng thái IGN", ("BMS_IGN_Sts",))
        sig("state", "Trạng thái va chạm (HWCrash)", ("BMS_HWCrash_Sts",))
        sig("voltage", "Điện áp link HV", ("HVLinkVol_MEAS",), 1, "V")
        sig("voltage", "Điện áp bus HV", ("HVBusVol_MEAS",), 1, "V")
        sig("voltage", "Điện áp sau cầu chì", ("HVFuseVol_MEAS",), 1, "V")
        sig("soc", "SOH", ("BMS_SOH",), 1, "%")
        sig("soc", "SOE", ("BMS_SOE",), 1, "")
        sig("soc", "SOC hiển thị", ("Display_SOC",), 1, "%")
        v1, v2 = r.get("cellNoMax"), r.get("cellNoMin")
        out.append(("cellV", "Số thứ tự cell cao nhất / thấp nhất", f"{fmt(v1, 0)} / {fmt(v2, 0)}" if v1 is not None else NOSIG, "—", ""))
        sig("temp", "Đầu dò nhiệt cao nhất (số)", ("ProbeNumMaxCellTemp",))
        sig("temp", "Đầu dò nhiệt thấp nhất (số)", ("ProbeNumMinCellTemp",))
        out.append(("temp", "Nhiệt độ pack", fmt(r.get("Tpack"), 0, "°C") if r.get("Tpack") is not None else NOSIG, "—", ""))
        out.append(("temp", "Nước làm mát vào / ra", f"{fmt(r.get('coolIn'), 0)} / {fmt(r.get('coolOut'), 0, '°C')}" if r.get("coolIn") is not None else NOSIG, "—", ""))
        sig("temp", "Nhiệt độ BDU 1", ("BDUTemp1", "BDU_Temp1"), 0, "°C")
        sig("temp", "Nhiệt độ BDU 2", ("BDUTemp2", "BDU_Temp2"), 0, "°C")
        sig("error", "Rơ-le dương chính", ("MainPosRelay_STS",), 0, "", "relaySts")
        sig("error", "Rơ-le âm tổng", ("TotalNegRelay_STS",), 0, "", "relaySts")
        sig("error", "Rơ-le nạp trước", ("PreChgRelay_STS", "PrechargeRelay_STS"))
        sig("balance", "Trạng thái cân bằng cell", ("BMS_Balance_STS",))
        sig("balance", "Lỗi cân bằng", ("BatBalance_ERR",))
        sig("ambient", "Nhiệt độ môi trường", ("AmbientTemp", "Ambient_Temp", "EnvTemp", "Env_Temp"), 0, "°C", "ambientTemp")
        gs = ph_groups(which)
        return [x for x in out if x[0] in gs]

    # --- ghép bước của quy trình với số liệu: cột step của tele.csv có dạng "bước/tổng số bước đã nạp"
    steps_all = [x for x in flow.get("Steps", []) if x.get("Enabled", True) is not False]
    def _sn(r):
        m = re.match(r"\s*(\d+)\s*/\s*(\d+)", str(r.get("step_raw", "")))
        return (int(m.group(1)), int(m.group(2))) if m else (None, None)
    loaded = max([_sn(r)[1] or 0 for r in rows if r["phase"] == "Running"] or [0])
    skipped = max(0, len(steps_all) - loaded) if loaded else 0
    def step_rows_of(k):   # k = số bước tủ báo (1..loaded)
        return [r for r in rows if r["phase"] == "Running" and _sn(r)[0] == k]
    def _mm(act, key, f=1.0):
        vs = [r.get(key) * f for r in act if r.get(key) is not None]
        return (min(vs), max(vs)) if vs else (None, None)
    def _span(lo, hi, d, unit):
        if lo is None:
            return "—"
        return fmt(lo, d, unit) if abs(hi - lo) < 10 ** (-d) / 2 else f"{fmt(lo, d)} – {fmt(hi, d, unit)}"
    def _jj(vlo, vhi, lo, hi):
        if vlo is None or (lo is None and hi is None):
            return ""
        ok = (lo is None or vlo >= lo) and (hi is None or vhi <= hi)
        return '<b class="ok">Đạt</b>' if ok else '<b class="ng">Không đạt</b>'
    def _steady(act):
        k = len(act) // 10
        return act[k:len(act) - k] if len(act) >= 10 else act
    def _ev_in(t0_, t1_, kind):
        out = []
        for x in events:
            tt = num(x.get("t"))
            if tt is not None and t0_ - 0.5 <= tt <= t1_ + 2.5 and x.get("kind") == kind:
                out.append(x.get("text", ""))
        return out

    def cycle_rows(idx, st, act):
        """(nhóm, hạng mục, số đo, tiêu chí, đánh giá) của một bước, đã lọc theo ô tích Measure."""
        rest = st.get("Mode") == "Rest"
        allg = ["ocv", "cellV", "residual"] if rest else ["current", "curDiff", "energy", "cellV", "temp", "allow", "error", "insulation"]
        gs = st.get("Measure")
        gs = allg if gs is None else [g for g in allg if g in gs]
        r0, r1 = act[0], act[-1]
        ta, tb = r0["t"], r1["t"]
        out = []
        A = lambda g, name, val, c="—", j="": out.append((g, name, val, c, j))
        if rest:
            dv = (r1["V"] - r0["V"]) * 1000 if r0.get("V") is not None and r1.get("V") is not None else None
            A("ocv", "Điện áp pack đầu bước nghỉ", fmt(r0.get("V"), 1, "V"))
            lo, hi = rng("ocvAfter") if idx == len(steps_all) else (None, None)
            A("ocv", "Điện áp pack cuối bước nghỉ (OCV)", fmt(r1.get("V"), 1, "V"), crit(lo, hi, "V", 1), judge(r1.get("V"), lo, hi))
            lo, hi = rng("voltRecovery")
            A("ocv", "Độ hồi áp (cuối − đầu)", fmt(dv, 0, "mV"), crit(lo, hi, "mV", 0), judge(dv, lo, hi))
            A("ocv", "Thời gian nghỉ thực tế", hms(tb - ta))
            lo, hi = rng("cellVAfter") if idx == len(steps_all) else rng("cellV")
            A("cellV", "Điện áp cell cao nhất (cuối nghỉ)", fmt(r1.get("cellVmax"), 3, "V"), crit(lo, hi, "V", 3), judge(r1.get("cellVmax"), lo, hi))
            A("cellV", "Điện áp cell thấp nhất (cuối nghỉ)", fmt(r1.get("cellVmin"), 3, "V"), crit(lo, hi, "V", 3), judge(r1.get("cellVmin"), lo, hi))
            d = r1.get("cellVdiff") * 1000 if r1.get("cellVdiff") is not None else None
            lo, hi = rng("cellVdiff")
            A("cellV", "Chênh áp cell (cuối nghỉ)", fmt(d, 0, "mV"), crit(lo, hi, "mV", 0), judge(d, lo, hi))
            ia = [abs(r.get("I") or 0) for r in act[len(act) // 5:]] or [0]
            lo, hi = rng("restCurrent")
            A("residual", "Dòng còn lại lúc nghỉ (lớn nhất, bỏ 20 % đầu)", fmt(max(ia), 2, "A"), crit(lo, hi, "A", 2), judge(max(ia), lo, hi))
            a_, b_ = bms_span(ta, tb, "BMS_Balance_STS")
            A("residual", "Trạng thái cân bằng cell", _span(a_, b_, 0, "") if a_ is not None else NOSIG)
            A("residual", "SOC cuối bước", fmt(r1.get("SOC"), 1, "%"))
            A("residual", "Nhiệt độ cao nhất cuối bước", fmt(trange(r1)[1], 0, "°C"))
            return [x for x in out if x[0] in gs]
        sd = _steady(act)
        cur_set = st.get("Current") or 0
        chg = cur_set > 0
        A("current", "Dòng đặt của bước", fmt(abs(cur_set), 1, "A") + (" (sạc)" if chg else " (xả)"))
        a_, b_ = _mm(sd, "cabI"); a2, b2 = (min(abs(a_), abs(b_)), max(abs(a_), abs(b_))) if a_ is not None else (None, None)
        A("current", "Dòng tủ đo (đoạn ổn định)", _span(a2, b2, 1, "A"))
        a_, b_ = _mm(sd, "I"); a3, b3 = (min(abs(a_), abs(b_)), max(abs(a_), abs(b_))) if a_ is not None else (None, None)
        lo, hi = rng("chargeCurrent" if chg else "dischargeCurrent")
        A("current", "Dòng BMS đo (đoạn ổn định)", _span(a3, b3, 1, "A"), crit(lo, hi, "A", 1), _jj(a3, b3, lo, hi))
        dd = [abs(abs(r["cabI"]) - abs(r["I"])) for r in sd if r.get("cabI") is not None and r.get("I") is not None]
        lo, hi = rng("curDiff")
        A("curDiff", "Lệch dòng tủ – BMS (lớn nhất, đoạn ổn định)", fmt(max(dd), 2, "A") if dd else "—", crit(lo, hi, "A", 2), judge(max(dd), lo, hi) if dd else "")
        A("energy", "Điện áp pack đầu → cuối bước", f"{fmt(r0.get('V'), 1)} → {fmt(r1.get('V'), 1, 'V')}")
        A("energy", "SOC đầu → cuối bước", f"{fmt(r0.get('SOC'), 1)} → {fmt(r1.get('SOC'), 1, '%')}")
        ah = abs((r1.get("AhChg") or 0) - (r0.get("AhChg") or 0)) + abs((r1.get("AhDis") or 0) - (r0.get("AhDis") or 0))
        A("energy", "Dung lượng của bước", fmt(ah, 3, "Ah"))
        A("energy", "Năng lượng của bước", fmt(abs((r1.get("Wh") or 0) - (r0.get("Wh") or 0)), 1, "Wh"))
        pk = [abs(r["P_kW"]) for r in act if r.get("P_kW") is not None]
        A("energy", "Công suất lớn nhất", fmt(max(pk), 2, "kW") if pk else "—")
        A("energy", "Thời gian bước", hms(tb - ta))
        why = [x for x in _ev_in(ta, tb, "flow") + _ev_in(ta, tb, "stop") if "giới hạn theo BMS" not in x]
        A("energy", "Lý do kết thúc bước (phần mềm ghi)", e(why[-1]) if why else "tủ tự kết thúc theo điều kiện cắt của bước (phần mềm không ghi sự kiện riêng)")
        lo, hi = rng("cellVRun")
        a_, b_ = _mm(act, "cellVmin")[0], _mm(act, "cellVmax")[1]
        A("cellV", "Điện áp cell (thấp nhất – cao nhất)", _span(a_, b_, 3, "V"), crit(lo, hi, "V", 3), _jj(a_, b_, lo, hi))
        a_, b_ = _mm(act, "cellVdiff", 1000); lo, hi = rng("cellVdiff")
        A("cellV", "Chênh áp cell lớn nhất", fmt(b_, 0, "mV"), crit(lo, hi, "mV", 0), judge(b_, lo, hi))
        ts = [tmap[k] for k in tmap if ta <= k <= tb]
        tl_, th_ = (min(x[0] for x in ts), max(x[1] for x in ts)) if ts else (_mm(act, "Tmin")[0], _mm(act, "Tmax")[1])
        lo, hi = rng("tempC")
        A("temp", "Nhiệt độ đầu dò (thấp nhất – cao nhất)", _span(tl_, th_, 0, "°C"), crit(lo, hi, "°C", 0), _jj(tl_, th_, lo, hi))
        h0, h1 = trange(r0)[1], trange(r1)[1]
        rise = (h1 - h0) if h0 is not None and h1 is not None else None
        lo, hi = rng("tempRise")
        A("temp", "Độ tăng nhiệt trong bước (cao nhất cuối − đầu)", fmt(rise, 0, "°C"), crit(lo, hi, "°C", 0), judge(rise, lo, hi))
        dts = [x[1] - x[0] for x in ts] or [((r.get("Tmax") or 0) - (r.get("Tmin") or 0)) for r in act if r.get("Tmax") is not None and r.get("Tmin") is not None]
        lo, hi = rng("tempDiff")
        A("temp", "Chênh nhiệt lớn nhất", fmt(max(dts), 0, "°C") if dts else "—", crit(lo, hi, "°C", 0), judge(max(dts), lo, hi) if dts else "")
        a_, b_ = _mm(act, "allowChg" if chg else "allowDis")
        A("allow", "Dòng sạc BMS cho phép" if chg else "Dòng xả BMS cho phép", _span(a_, b_, 1, "A"))
        if a_ is not None and b3 is not None:
            A("allow", "Dòng BMS đo so với mức cho phép", f"{fmt(b3, 1)} / {fmt(a_, 1, 'A')}", "không vượt mức BMS cho phép", '<b class="ok">Đạt</b>' if b3 <= a_ + 0.5 else '<b class="ng">Không đạt</b>')
        for name, sfx, key in (("Mức lỗi BMS (ERR_LEV), cao nhất", ("ERR_LEV", "ErrorLevel"), "errorLevel"), ("Trạng thái HV (HV_Sts)", ("BMS_HV_Sts",), "hvSts"),
                               ("Rơ-le dương chính", ("MainPosRelay_STS",), "relaySts"), ("Rơ-le âm tổng", ("TotalNegRelay_STS",), "relaySts")):
            a_, b_ = bms_span(ta, tb, *sfx); lo, hi = rng(key)
            A("error", name, _span(a_, b_, 0, "") if a_ is not None else NOSIG, crit(lo, hi, "", 0), _jj(a_, b_, lo, hi))
        ins = [r["ins_kOhm"] for r in act if r.get("ins_kOhm") is not None and r["ins_kOhm"] >= 0]
        lo = lim.get("insulationMinKohm")
        A("insulation", "Điện trở cách điện thấp nhất (BMS đo)", fmt(min(ins), 0, "kΩ") if ins else "—", crit(lo, None, "kΩ", 0), judge(min(ins), lo, None) if ins else "")
        return [x for x in out if x[0] in gs]

    def _ph_t(*names):
        for x in events:
            if x.get("kind") == "phase" and x.get("text", "").split(":")[0] in names:
                return num(x.get("t"))
        return None
    def hv_rows():
        t_req, t_on = _ph_t("HvRequested", "HvOn"), _ph_t("OcvChecked")
        out = [("Yêu cầu đóng HV (phần mềm gửi)", f"t = {fmt(t_req, 1, 's')}" if t_req is not None else "—", "—", "")]
        out.append(("BMS báo HV ON", f"t = {fmt(t_on, 1, 's')}" if t_on is not None else "chưa thấy", "—", ""))
        lo, hi = rng("prechargeTime")
        dt = (t_on - t_req) if t_on is not None and t_req is not None else None
        out.append(("Thời gian từ yêu cầu tới HV ON (gồm nạp trước)", fmt(dt, 1, "s"), crit(lo, hi, "s", 1), judge(dt, lo, hi)))
        if t_on is not None:
            a_, b_ = bms_span(t_req or 0, t_on + 1, "BMS_HV_Sts")
            out.append(("Trạng thái HV (HV_Sts) trong lúc đóng", f"{fmt(a_, 0)} → {fmt(b_, 0)}" if a_ is not None else NOSIG, "—", ""))
            vl, vp = bms_at(t_on + 1, "HVLinkVol_MEAS"), before.get("V")
            lo, hi = rng("linkDiff")
            dvl = abs(vl - vp) if vl is not None and vp is not None else None
            out.append(("Điện áp link so với điện áp pack", f"{fmt(vl, 1)} / {fmt(vp, 1, 'V')} (lệch {fmt(dvl, 1, 'V')})" if vl is not None else NOSIG, crit(lo, hi, "V", 1), judge(dvl, lo, hi)))
            for name, sfx in (("Rơ-le dương chính", ("MainPosRelay_STS",)), ("Rơ-le âm tổng", ("TotalNegRelay_STS",))):
                v = bms_at(t_on + 1, *sfx); lo, hi = rng("relaySts")
                out.append((name + " sau khi đóng", fmt(v, 0) if v is not None else NOSIG, crit(lo, hi, "", 0), judge(v, lo, hi) if v is not None else ""))
        return out
    def off_rows():
        t_stop, t_kl, t_end = _ph_t("StopHvOff"), _ph_t("StopKl15Off"), _ph_t("Stopped")
        out = [("Bắt đầu dừng (chờ HV tắt)", f"t = {fmt(t_stop, 1, 's')}" if t_stop is not None else "—", "—", "")]
        out.append(("HV tắt, tắt KL15", f"t = {fmt(t_kl, 1, 's')}" if t_kl is not None else "chưa thấy", "—", ""))
        out.append(("Cắt nguồn BMS", f"t = {fmt(t_end, 1, 's')}" if t_end is not None else "chưa thấy", "—", ""))
        hold = (t_end - t_kl) if t_end is not None and t_kl is not None else None
        out.append(("Thời gian giữ nguồn BMS sau khi tắt KL15", fmt(hold, 1, "s"), "≥ 10 s (yêu cầu VinFast: 10–15 s)", judge(hold, 10, None)))
        if t_kl is not None:
            v = bms_at((t_end or t_kl) , "BMS_HV_Sts")
            out.append(("Trạng thái HV (HV_Sts) cuối cùng BMS báo", fmt(v, 0) if v is not None else NOSIG, "—", ""))
            for name, sfx in (("Rơ-le dương chính", ("MainPosRelay_STS",)), ("Rơ-le âm tổng", ("TotalNegRelay_STS",))):
                v = bms_at((t_end or t_kl), *sfx)
                out.append((name + " cuối cùng BMS báo", fmt(v, 0) if v is not None else NOSIG, "—", ""))
        endtxt = [x.get("text", "") for x in events if x.get("kind") == "end"]
        if endtxt:
            out.append(("Ghi nhận khi kết thúc", e(endtxt[-1].split(" · ")[0]), "—", ""))
        return out

    # danh sách khối theo đúng trình tự: (tên khối, ghi chú, [hàng 4 cột])
    cyc = []
    if ph_groups("before"):
        cyc.append(("Đọc trước", f"số đo tại t = {hms(before['t'])}", [x[1:] for x in read_rows(before, "before")]))
    if ph_on("hvOn"):
        cyc.append(("Đóng HV", "", hv_rows()))
    clamp_ev = [x.get("text", "") for x in events if "giới hạn theo BMS" in x.get("text", "")]
    for k in range(1, loaded + 1):
        fi = k - 1 + skipped
        if fi >= len(steps_all):
            break
        st_, act_ = steps_all[fi], step_rows_of(k)
        cur_ = st_.get("Current") or 0
        kind_ = "Nghỉ" if st_.get("Mode") == "Rest" else ("Sạc" if cur_ > 0 else "Xả")
        if len(act_) < 2:
            cyc.append((f"Bước {fi + 1} – {kind_} '{st_.get('Name', '')}'", "", [("Bước này không có đủ số đo (tủ không chạy tới hoặc chạy dưới một chu kỳ ghi)", "—", "—", "")]))
            continue
        opt = []
        if st_.get("StopOn"):
            opt.append("mục tích tự dừng: " + ", ".join(st_["StopOn"]))
        if st_.get("LimitByBms"):
            opt.append("giới hạn dòng theo BMS" + (" — " + "; ".join(c.split(": ", 1)[-1] for c in clamp_ev if f"'{st_.get('Name', '')}'" in c) if any(f"'{st_.get('Name', '')}'" in c for c in clamp_ev) else " (không phải hạ)"))
        if st_.get("LogMs"):
            opt.append(f"chu kỳ ghi {st_['LogMs']} ms")
        if st_.get("SettleMvPerMin"):
            opt.append(f"kết thúc sớm khi áp trôi dưới {st_['SettleMvPerMin']} mV/phút")
        body_ = [x[1:] for x in cycle_rows(fi + 1, st_, act_)]
        if body_:
            cyc.append((f"Bước {fi + 1} – {kind_} '{st_.get('Name', '')}'", f"từ {hms(act_[0]['t'])} đến {hms(act_[-1]['t'])}" + ("; " + "; ".join(opt) if opt else ""), body_))
    if skipped:
        cyc.insert(1 if ph_groups("before") else 0, ("Bước bỏ qua", "", [(f"{skipped} bước đầu không nạp xuống tủ vì SOC ban đầu đã thoả điều kiện cắt của chúng", "—", "—", "")]))
    if ph_groups("after"):
        cyc.append(("Đọc sau", f"số đo tại t = {hms(after['t'])}", [x[1:] for x in read_rows(after, "after")]))
    if ph_on("powerOff"):
        cyc.append(("Tắt nguồn", "", off_rows()))

    def table(head, body):
        h = "".join(f"<th>{x}</th>" for x in head)
        b = "".join("<tr>" + "".join(f"<td>{c}</td>" for c in row) + "</tr>" for row in body)
        return f"<table><tr>{h}</tr>{b}</table>"

    e = html.escape
    # ---- các bước của quy trình
    mode_vn = {"CC": "dòng không đổi", "Rest": "nghỉ"}
    def cut_txt(c):
        t, v = c.get("Type"), c.get("Value")
        act = "sang bước kế" if c.get("Action") == "Next" else "dừng"
        if t == "Soc":
            return f"SOC BMS {'≤' if c.get('Cmp') == 'Le' else '≥'} {fmt(v, 1)} % → {act}"
        if t == "Time":
            return f"đủ {fmt(v, 0)} s → {act}"
        return f"{t} {c.get('Cmp')} {v} → {act}"
    def rule_txt(r):
        ops = {"Ge": "≥", "Le": "≤", "Eq": "="}
        one = lambda w: (f"{w.get('Signal')} {ops[w.get('Op')]} {w.get('Value'):g}" if w.get("Op") in ops else
                         f"{w.get('Signal')} {'trong' if w.get('Op') == 'In' else 'ngoài'} {w.get('Value'):g}–{w.get('Value2') or 0:g}")
        act = {"Next": "sang bước kế", "Stop": "kết thúc", "JumpTo": f"nhảy tới bước {r.get('JumpTo')}", "Fail": "FAIL và dừng", "Ng": "ghi NG, chạy tiếp", "Warn": "cảnh báo"}.get(r.get("Action"), r.get("Action"))
        hold = f", giữ {r['HoldS']:g} s" if r.get("HoldS") else ""
        return e(" và ".join(one(w) for w in r.get("When", [])) + hold + f" → {act}")
    def conds_txt(s):
        rg = [e(f"{r.get('Signal')} ngoài {r.get('Min'):g}–{r.get('Max'):g}, giữ 4 s → FAIL và dừng") for r in s.get("Ranges") or []]
        return "; ".join([cut_txt(c) for c in s.get("Cutoffs", [])] + rg + [rule_txt(r) for r in s.get("Rules") or []])
    step_rows = []
    for i, s in enumerate(flow.get("Steps", []), 1):
        cur = s.get("Current") or 0
        kind = "Xả" if cur < 0 else "Sạc" if cur > 0 else "Nghỉ"
        step_rows.append((i, kind, mode_vn.get(s.get("Mode"), s.get("Mode")), fmt(abs(cur), 0, "A") if cur else "—", conds_txt(s)))

    # ---- diễn biến thực tế
    seg_rows, bands = [], []
    band_col = {"Xả": "#fdeaea", "Sạc": "#e8f4ea", "Nghỉ": "#f1f1f1"}
    for i, s in enumerate(segs, 1):
        r0, r1 = s["rows"][0], s["rows"][-1]
        cur = [r["I"] for r in s["rows"][1:-1] if r["I"] is not None] or [r0["I"] or 0]
        ah = abs((r1.get("AhChg") or 0) - (r0.get("AhChg") or 0)) + abs((r1.get("AhDis") or 0) - (r0.get("AhDis") or 0))
        wh = abs((r1.get("Wh") or 0) - (r0.get("Wh") or 0))
        tl, th = trange(r1)
        seg_rows.append((i, s["kind"], hms(r0["t"]), hms(r1["t"]), hms(r1["t"] - r0["t"]),
                         fmt(sum(cur) / len(cur), 1, "A") if s["kind"] != "Nghỉ" else "0",
                         f"{fmt(r0['V'], 1)} → {fmt(r1['V'], 1)} V", f"{fmt(r0['SOC'], 1)} → {fmt(r1['SOC'], 1)} %",
                         fmt(ah, 3, "Ah") if s["kind"] != "Nghỉ" else "—", fmt(th, 0, "°C")))
        bands.append((r0["t"], r1["t"], s["kind"], band_col[s["kind"]]))
    last = rows[-1]

    t0, t1 = rows[0]["t"], rows[-1]["t"]
    P = lambda k, f=1.0: [(r["t"], (r[k] * f if r.get(k) is not None else None)) for r in rows if (r.get("V") or 0) > 1]
    tser_hi = [(t, v[1]) for t, v in sorted(tmap.items())]
    tser_lo = [(t, v[0]) for t, v in sorted(tmap.items())]
    charts = [
        svg_chart("Điện áp và dòng điện pack (BMS đo)", [("Điện áp", "#1f5fbf", P("V"), "L", "V"), ("Dòng điện", "#c0392b", P("I"), "R", "A")], t0, t1, bands),
        svg_chart("SOC và dung lượng đã nạp/xả", [("SOC", "#1e8449", P("SOC"), "L", "%"), ("Ah sạc", "#1f5fbf", P("AhChg"), "R", "Ah"), ("Ah xả", "#c0392b", P("AhDis"), "R", "Ah")], t0, t1, bands),
        svg_chart("Điện áp cell cao nhất và thấp nhất", [("Cell cao nhất", "#8e44ad", P("cellVmax"), "L", "V"), ("Cell thấp nhất", "#d68910", P("cellVmin"), "L", "V"), ("Chênh ΔV", "#555555", P("cellVdiff", 1000), "R", "mV")], t0, t1, bands),
        svg_chart("Nhiệt độ các đầu dò của pack", [("Cao nhất", "#c0392b", tser_hi, "L", "°C"), ("Thấp nhất", "#1f5fbf", tser_lo, "L", "°C")], t0, t1, bands),
    ]

    res_vn = {"Pass": "ĐẠT", "Fail": "KHÔNG ĐẠT", "Stopped": "ĐÃ DỪNG", "running": "ĐANG CHẠY"}.get(run.get("Result", ""), run.get("Result", ""))
    res_cls = "ok" if run.get("Result") == "Pass" else "ng"
    cust, vend = st.get("Customer", {}), st.get("Vendor", {})
    ah_c, ah_d = last.get("AhChg") or 0, last.get("AhDis") or 0
    dc_bits = sorted({r["dcAlarm"] for r in rows if r["dcAlarm"] and r["dcAlarm"] not in ("0x0", "0")})
    ev_keep = [x for x in events if not any(k in x.get("text", "") for k in ("chờ BMS đo cách điện", "rest-bus đã phát, chờ", "chờ tủ trả lời")) or x.get("text", "").endswith("0/30 s")]

    dcir_rows = []
    for d in dcir:
        cm = [x for x in d.get("CellMohm", []) if x is not None]
        dcir_rows.append((hms(d.get("T", 0)), f"{fmt(d.get('I0'), 1)} → {fmt(d.get('I1'), 1)} A", f"{fmt(d.get('V0'), 1)} → {fmt(d.get('V1'), 1)} V",
                          fmt(d.get("PackMohm"), 1, "mΩ"), (f"{fmt(min(cm), 2)} – {fmt(max(cm), 2)} mΩ ({len(cm)} cell)" if cm else "—")))

    css = """
    @page { size: A4; margin: 14mm 13mm; }
    body { font-family: 'Segoe UI', Arial, sans-serif; font-size: 10.5pt; color: #111; margin: 0; }
    h1 { font-size: 17pt; margin: 0 0 2pt; } h2 { break-after: avoid; font-size: 12.5pt; margin: 14pt 0 5pt; border-bottom: 1.5px solid #1f3a5f; padding-bottom: 2pt; color: #1f3a5f; }
    .sub { color: #444; margin-bottom: 8pt; } tr { break-inside: avoid; } table { border-collapse: collapse; width: 100%; margin: 4pt 0 6pt; }
    th, td { border: 1px solid #bbb; padding: 3pt 6pt; text-align: left; vertical-align: top; } th { background: #eef2f7; font-weight: 600; }
    .kv td:first-child { width: 30%; background: #f6f7f9; font-weight: 600; } .ok { color: #1e7a34; } .ng { color: #b42318; }
    .verdict { font-size: 15pt; font-weight: 700; padding: 6pt 10pt; border: 2px solid; display: inline-block; margin: 4pt 0; }
    .note { color: #333; font-size: 9.5pt; } .chart { margin: 6pt 0; page-break-inside: avoid; } .pb { page-break-before: always; }
    .shots { display: flex; flex-wrap: wrap; gap: 8pt; } figure { width: 48%; margin: 0; break-inside: avoid; } figure img { width: 100%; border: 1px solid #999; } figcaption { font-size: 9pt; color: #333; margin: 2pt 0 6pt; }
    ul { margin: 3pt 0 3pt 16pt; padding: 0; } li { margin: 1.5pt 0; }
    """
    H = []
    H.append(f"<!doctype html><html lang='vi'><head><meta charset='utf-8'><title>Báo cáo lần chạy {e(a.run)}</title><style>{css}</style></head><body>")
    lv, lc = logo_uri(a.data, "vendor"), logo_uri(a.data, "customer")
    if lv or lc:
        im = lambda u: f"<img src='{u}' style='max-height:42pt;max-width:160pt' alt=''>" if u else "<span></span>"
        H.append(f"<div style='display:flex;justify-content:space-between;align-items:center;margin-bottom:6pt'>{im(lv)}{im(lc)}</div>")
    H.append("<h1>BÁO CÁO CHẠY QUY TRÌNH SẠC / XẢ PACK</h1>")
    H.append(f"<div class='sub'>Phần mềm RB Pack Tester · {e(st.get('Plant', ''))} · {e(st.get('Line', ''))} · trạm {e(st.get('Station', ''))}</div>")
    H.append(table([], []).replace("<table>", "<table class='kv'>").replace("<tr></tr>", "") [:-8] + "".join(
        f"<tr><td>{k}</td><td>{v}</td></tr>" for k, v in [
            ("Khách hàng", e(cust.get("Name", ""))), ("Nhà thầu", e(vend.get("Name", ""))),
            ("Thiết bị", f"Tủ sạc/xả A9, kênh A9-{run.get('Channel', '')}"),
            ("Model pack", e(run.get("Model", ""))), ("Mã sản xuất", e(run.get("BarCode", ""))),
            ("Quy trình", e(flow.get("Name", ""))), ("Mã lần chạy", e(a.run)),
            ("Bắt đầu – kết thúc", f"{e(run.get('StartIso', '')[:19].replace('T', ' '))} – {e((run.get('EndIso') or '')[:19].replace('T', ' '))}"),
            ("File DBC", e((chk or {}).get("dbc") or "—")), ("Phiên bản phần mềm", e(a.ver or "—"))]) + "</table>")
    H.append(f"<div class='verdict {res_cls}'>KẾT QUẢ: {e(res_vn)}</div>")
    if run.get("Reasons"):
        H.append(f"<div class='note'>Ghi chú của phần mềm: {e(run['Reasons'])}</div>")

    # ---- tiêu chí nghiệm thu của model (quyết định Đạt/Không đạt) ----
    mdl = None
    try:
        mp = os.path.join(a.data, "models.json")
        if os.path.exists(mp):
            for m in json.load(open(mp, encoding="utf-8")):
                if str(m.get("Name", "")).lower() == str(run.get("Model", "")).lower():
                    mdl = m
                    break
    except Exception:
        mdl = None
    # Số đo lấy từ samples.csv — ĐÚNG nguồn mà phần mềm dùng để chấm Đạt/Không đạt (khớp console, không lệch verdict)
    svals = []
    sp2 = os.path.join(rd, "samples.csv")
    if os.path.exists(sp2):
        def _nn(x):
            try:
                return float(x)
            except Exception:
                return None
        for ln in open(sp2, encoding="utf-8").read().splitlines()[1:]:
            f = ln.split(",")
            if len(f) < 8:
                continue
            n = len(f)
            svals.append({"V": _nn(f[n - 5]), "T": _nn(f[n - 3]), "Soc": _nn(f[n - 2])})
    soc_known = any(d["Soc"] for d in svals if d["Soc"])
    soc_end = svals[-1]["Soc"] if svals else None
    vv = [d["V"] for d in svals if d["V"] is not None]
    vmin_m = min(vv) if vv else None
    vmax_m = max(vv) if vv else None
    tv = [d["T"] for d in svals if d["T"] is not None]
    tmax_m = max(tv) if tv else None
    mc_rows = []
    if mdl:
        smin, smax = mdl.get("SocEndMin"), mdl.get("SocEndMax")
        if smin is not None or smax is not None:
            mc_rows.append(("SOC cuối", crit(smin, smax, "%", 0), fmt(soc_end, 1, "%") if soc_known else "chưa đo", judge(soc_end, smin, smax) if soc_known else '<span class="note">chưa xét</span>'))
        if mdl.get("PackVMin") is not None:
            mc_rows.append(("Áp thấp nhất", f"≥ {fmt(mdl['PackVMin'], 1)} V", fmt(vmin_m, 1, "V"), judge(vmin_m, mdl.get("PackVMin"), None)))
        if mdl.get("PackVMax") is not None:
            mc_rows.append(("Áp cao nhất", f"≤ {fmt(mdl['PackVMax'], 1)} V", fmt(vmax_m, 1, "V"), judge(vmax_m, None, mdl.get("PackVMax"))))
        if mdl.get("TempMax") is not None:
            mc_rows.append(("Nhiệt cao nhất", f"≤ {fmt(mdl['TempMax'], 0)} °C", fmt(tmax_m, 0, "°C"), judge(tmax_m, None, mdl.get("TempMax"))))
    if mc_rows:
        H.append("<h2>Tiêu chí nghiệm thu của model — quyết định Đạt/Không đạt</h2>")
        H.append(table(["Tiêu chí", "Giới hạn", "Đo được", "Đánh giá"], mc_rows))
    elif mdl is not None:
        H.append("<div class='note'>Model này không đặt tiêu chí Đạt/Không đạt; kết quả chỉ xét quy trình hoàn tất và tủ không vào Bảo vệ.</div>")

    H.append("<h2>1. Quy trình áp dụng</h2>")
    H.append("<div class='note'>Theo thông tin VinFast cung cấp cho trạm OP1 (anh Trần Trung Hiếu, thư ngày 26/11/2026; anh Lê Thanh Long xác nhận ngày 27/11/2026): "
             "sạc dòng không đổi, cắt theo SOC do BMS báo; có bước xả tuỳ chọn, xả tới SOC cài đặt; kiểm điều kiện trước khi sạc; giới hạn trong lúc chạy dùng giới hạn sau sạc.</div>")
    H.append(table(["Bước", "Loại", "Chế độ", "Dòng đặt", "Điều kiện kết thúc"], step_rows))
    H.append("<div class='note'>Trình tự trước bước 1: cấp nguồn BMS → KL15 → BMS tự đo cách điện 30 s → bật rest-bus → xả tụ, nạp tụ → yêu cầu HV ON → kiểm điện áp hở mạch → nạp quy trình cho tủ và Start.</div>")

    H.append("<h2>2. Diễn biến thực tế</h2>")
    H.append(table(["#", "Đoạn", "Từ (ph:gi)", "Đến", "Thời lượng", "Dòng trung bình", "Điện áp pack", "SOC", "Dung lượng", "Nhiệt cao nhất"], seg_rows))
    H.append(f"<div class='note'>Tổng đếm theo dòng BMS: sạc {fmt(ah_c, 3, 'Ah')}, xả {fmt(ah_d, 3, 'Ah')}. Thời gian tính từ lúc phần mềm bắt đầu trình tự; toàn bộ lần chạy dài {hms(t1)} (phút:giây).</div>")

    H.append("<h2>3. Kiểm tra trước khi chạy</h2>")
    H.append(f"<div class='note'>Số đo tại t = {hms(chk['tBefore'] if chk and chk.get('tBefore') is not None else before['t'])}, ngay trước khi tủ bắt đầu bước đầu tiên.</div>")
    bf_ = chk_rows("before") if chk else check_rows(before, "soc", "ocvBefore", True, "cellVBefore")
    H.append(table(["Hạng mục", "Số đo", "Tiêu chí (hồ sơ model)", "Đánh giá"], bf_))
    _dur = chk_rows("during") if chk else during_rows()
    af_ = chk_rows("after") if chk else check_rows(after, "socAfter", "ocvAfter", False, "cellVAfter")
    H.append("<h2>4. Kiểm tra trong khi chạy</h2>")
    if _dur:
        H.append("<div class='note'>Giá trị nhỏ nhất – lớn nhất trong toàn bộ thời gian tủ ra dòng (|I| &gt; 1 A).</div>")
        H.append(table(["Hạng mục", "Số đo (nhỏ nhất – lớn nhất)", "Tiêu chí (hồ sơ model)", "Đánh giá"], _dur))
    else:
        H.append("<div class='note'>Lần chạy này tủ không ra dòng nên không có số đo trong khi chạy.</div>")
    H.append("<h2>5. Kiểm tra sau khi chạy</h2>")
    H.append(f"<div class='note'>Số đo tại t = {hms(chk['tAfter'] if chk and chk.get('tAfter') is not None else after['t'])}, {'khi dòng đã về 0, trước khi cắt nguồn BMS' if chk else 'cuối bước nghỉ'}.</div>")
    H.append(table(["Hạng mục", "Số đo", "Tiêu chí (hồ sơ model)", "Đánh giá"], af_))

    H.append("<h2 class='pb'>6. Số liệu theo từng chu trình</h2>")
    H.append("<div class='note'>Mỗi khối là một giai đoạn hoặc một bước của quy trình, chỉ gồm các nhóm số liệu đã tích trong quy trình. Hạng mục chưa có giới hạn trong hồ sơ model thì chỉ ghi số đo, không đánh giá. "
             + ("Kết quả chung của lần chạy do các bảng ở mục 3, 4, 5 quyết định; các dòng Đạt / Không đạt ở mục này là số liệu tham khảo.</div>" if chk and chk.get("judge") else "Các dòng Đạt / Không đạt ở đây không quyết định kết quả chung của lần chạy.</div>"))
    for name_, note_, body_ in cyc:
        H.append(f"<h3 style='font-size:11pt;margin:9pt 0 2pt'>{e(name_)}</h3>" + (f"<div class='note'>{e(note_)}</div>" if note_ else ""))
        H.append(table(["Hạng mục", "Số đo", "Tiêu chí (hồ sơ model)", "Đánh giá"], body_))

    H.append("<h2 class='pb'>7. Đồ thị</h2>")
    for c in charts:
        H.append(f"<div class='chart'>{c}</div>")

    H.append("<h2 class='pb'>8. Nội trở một chiều (DCIR) tại các lần đổi dòng</h2>")
    H.append(table(["Thời điểm", "Bước dòng", "Điện áp pack", "Nội trở pack", "Nội trở cell"], dcir_rows) if dcir_rows else "<div class='note'>Không có bước dòng đủ điều kiện tính.</div>")
    H.append("<div class='note'>Tính từ độ đổi điện áp 10 s sau khi đổi dòng; số liệu tham khảo, chưa có tiêu chí.</div>")

    H.append("<h2>9. Cảnh báo và sự kiện</h2><ul>")
    H.append(f"<li>Mã cảnh báo DC của tủ trong lúc chạy: {e(', '.join(dc_bits)) if dc_bits else 'không có'}"
             + (" — bit 58 là “DBC offline”: tủ không tự đọc BMS; phần mềm RB đọc BMS trực tiếp qua bộ chuyển CAN nên không dừng vì cảnh báo này." if any("400000000000000" in x for x in dc_bits) else "") + "</li>")
    H.append(f"<li>Trạng thái tủ cuối lần chạy: {e(last.get('cabStatus', ''))}.</li></ul>")
    H.append(table(["Giờ", "t (s)", "Sự kiện"], [(e(x.get("time", "")), e(x.get("t", "")), e(x.get("text", ""))) for x in ev_keep[:60]]))

    if a.img:
        import base64
        H.append("<h2 class='pb'>10. Màn hình giao diện phần mềm trong lần chạy</h2><div class='shots'>")
        for it in a.img:
            f, _, cap = it.partition("=")
            b = base64.b64encode(open(f, "rb").read()).decode()
            H.append(f"<figure><img src='data:image/jpeg;base64,{b}'><figcaption>{e(cap)}</figcaption></figure>")
        H.append("</div>")
    H.append(f"<h2>{11 if a.img else 10}. Dữ liệu gốc</h2>")
    H.append(f"<div class='note'>Thư mục lần chạy trên máy trạm: <code>{e(rd)}</code> — gồm số đo 5 s/lần (tele.csv), điện áp từng cell (cells.csv), 14 đầu dò nhiệt (temps.csv), toàn bộ tín hiệu BMS (bms.csv), "
             "khung CAN thô (can.csv), sự kiện (events.csv). Báo cáo này lập tự động từ các tệp đó, không chỉnh sửa số liệu.</div>")
    H.append("</body></html>")
    out_path = a.out
    if os.path.isdir(a.out):
        # Tên file tự động (yêu cầu VinFast #5): mã Pack + ngày giờ + PASS/FAIL
        bc = re.sub(r"[^A-Za-z0-9_-]", "_", str(run.get("BarCode", "") or "pack"))
        ts = (run.get("StartIso") or "")[:19].replace(":", "").replace("-", "").replace("T", "_")
        res = "PASS" if run.get("Result") == "Pass" else "FAIL"
        out_path = os.path.join(a.out, f"{bc}_{ts}_{res}.html")
    with open(out_path, "w", encoding="utf-8") as f:
        f.write("".join(H))
    print("đã ghi", out_path)
    if os.path.isdir(a.out) or a.csv:
        # File log dạng bảng (mở bằng Excel): từng hạng mục kiểm, số đo, tiêu chí, đánh giá — cùng tên với báo cáo
        strip = lambda x: html.unescape(re.sub(r"<[^>]+>", "", str(x))).strip()
        csv_path = a.csv or (os.path.splitext(out_path)[0] + ".csv")
        with open(csv_path, "w", encoding="utf-8-sig", newline="") as f:
            w = csv.writer(f)
            w.writerow(["Mã pack", run.get("BarCode", ""), "Model", run.get("Model", ""), "Kênh", f"A9-{run.get('Channel', '')}", "Kết quả", "PASS" if run.get("Result") == "Pass" else "FAIL"])
            w.writerow(["Bắt đầu", (run.get("StartIso") or "")[:19].replace("T", " "), "Kết thúc", (run.get("EndIso") or "")[:19].replace("T", " "), "Mã lần chạy", run.get("Id", "")])
            w.writerow(["Giai đoạn", "Hạng mục", "Số đo", "Tiêu chí", "Đánh giá"])
            for stage, body in (("Trước khi chạy", bf_), ("Trong khi chạy", _dur), ("Sau khi chạy", af_)):
                for row in body:
                    w.writerow([stage] + [strip(c) for c in row])
        print("đã ghi", csv_path)
        # File log theo mẫu bảng của VinFast (SPEC AUTO CHARGING STATION): mỗi hạng mục một dòng, có Min / Max / đơn vị / kết quả
        vf_path = os.path.splitext(csv_path)[0] + "_VF.csv"
        def _split(val):
            m = re.match(r"^(-?\d+(?:,\d+)?)(?:\s+(\D+))?$", val.strip())
            return (m.group(1).replace(",", "."), (m.group(2) or "").strip()) if m else (val, "")
        def _mmx(c):
            lo = re.search(r"(?:≥|từ)\s*(-?[\d.,]+)", c); hi = re.search(r"(?:≤|đến)\s*(-?[\d.,]+)", c); bt = re.match(r"^\s*(-?[\d.,]+)\s*–\s*(-?[\d.,]+)", c)
            if bt:
                return bt.group(1), bt.group(2)
            return (lo.group(1) if lo else ""), (hi.group(1) if hi else "")
        with open(vf_path, "w", encoding="utf-8-sig", newline="") as f:
            w = csv.writer(f)
            w.writerow(["TestCaseNo", "TestCaseName", "TestCaseResult", "TestItemNo", "TestItemName", "MeasuredValue", "MinRange", "MaxRange", "UnitType", "Result"])
            ci0 = 0
            if chk:   # bảng đã quyết định kết quả: giá trị, giới hạn, đơn vị lấy thẳng từ checks.json
                g = lambda x, d: "" if x is None else f"{x:.{d}f}"
                for ci0, (stg, cname) in enumerate((("before", "Before Charge"), ("during", "Charging"), ("after", "After Charge")), 1):
                    rs = [r for r in chk["rows"] if r["Stage"] == stg and r["Status"] != "skip"]
                    case = "NG" if any(r["Status"] in ("fail", "nodata") for r in rs) else "OK" if any(r["Status"] == "pass" for r in rs) else ""
                    for ii, r in enumerate(rs, 1):
                        d = int(r["Digits"]); a_, b_ = g(r["Lo"], d), g(r["Hi"], d)
                        w.writerow([ci0, cname, case, ii, r["Vf"] or r["Name"], a_ if a_ == b_ else f"{a_} ~ {b_}", "" if r["Min"] is None else r["Min"], "" if r["Max"] is None else r["Max"], r["Unit"],
                                    {"pass": "OK", "fail": "NG", "nodata": "NG"}.get(r["Status"], "")])
            for ci, (name_, note_, body_) in enumerate([x for x in cyc if not (chk and x[0] in ("Đọc trước", "Đọc sau"))], ci0 + 1):
                res_ = [strip(r[3]) for r in body_]
                case = "NG" if "Không đạt" in res_ else "OK" if "Đạt" in res_ else ""
                for ii, r in enumerate(body_, 1):
                    val, unit = _split(strip(r[1])); lo_, hi_ = _mmx(strip(r[2]))
                    lo_, hi_ = lo_.replace(".", "").replace(",", "."), hi_.replace(".", "").replace(",", ".")
                    w.writerow([ci, name_, case, ii, strip(r[0]), val, lo_, hi_, unit, {"Đạt": "OK", "Không đạt": "NG"}.get(strip(r[3]), "")])
        print("đã ghi", vf_path)


if __name__ == "__main__":
    main()
