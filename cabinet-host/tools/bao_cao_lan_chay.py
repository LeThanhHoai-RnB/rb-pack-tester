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
    step_rows = []
    for i, s in enumerate(flow.get("Steps", []), 1):
        cur = s.get("Current") or 0
        kind = "Xả" if cur < 0 else "Sạc" if cur > 0 else "Nghỉ"
        step_rows.append((i, kind, mode_vn.get(s.get("Mode"), s.get("Mode")), fmt(abs(cur), 0, "A") if cur else "—", "; ".join(cut_txt(c) for c in s.get("Cutoffs", []))))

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
            ("Phiên bản phần mềm", e(a.ver or "—"))]) + "</table>")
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
    H.append(f"<div class='note'>Số đo tại t = {hms(before['t'])}, ngay trước khi tủ bắt đầu bước đầu tiên.</div>")
    H.append(table(["Hạng mục", "Số đo", "Tiêu chí (hồ sơ model)", "Đánh giá"], check_rows(before, "soc", "ocvBefore", True, "cellVBefore")))
    _dur = during_rows()
    H.append("<h2>4. Kiểm tra trong khi chạy</h2>")
    if _dur:
        H.append("<div class='note'>Giá trị nhỏ nhất – lớn nhất trong toàn bộ thời gian tủ ra dòng (|I| &gt; 1 A).</div>")
        H.append(table(["Hạng mục", "Số đo (nhỏ nhất – lớn nhất)", "Tiêu chí (hồ sơ model)", "Đánh giá"], _dur))
    else:
        H.append("<div class='note'>Lần chạy này tủ không ra dòng nên không có số đo trong khi chạy.</div>")
    H.append("<h2>5. Kiểm tra sau khi chạy</h2>")
    H.append(f"<div class='note'>Số đo tại t = {hms(after['t'])}, cuối bước nghỉ.</div>")
    H.append(table(["Hạng mục", "Số đo", "Tiêu chí (hồ sơ model)", "Đánh giá"], check_rows(after, "socAfter", "ocvAfter", False, "cellVAfter")))

    H.append("<h2 class='pb'>6. Đồ thị</h2>")
    for c in charts:
        H.append(f"<div class='chart'>{c}</div>")

    H.append("<h2 class='pb'>7. Nội trở một chiều (DCIR) tại các lần đổi dòng</h2>")
    H.append(table(["Thời điểm", "Bước dòng", "Điện áp pack", "Nội trở pack", "Nội trở cell"], dcir_rows) if dcir_rows else "<div class='note'>Không có bước dòng đủ điều kiện tính.</div>")
    H.append("<div class='note'>Tính từ độ đổi điện áp 10 s sau khi đổi dòng; số liệu tham khảo, chưa có tiêu chí.</div>")

    H.append("<h2>8. Cảnh báo và sự kiện</h2><ul>")
    H.append(f"<li>Mã cảnh báo DC của tủ trong lúc chạy: {e(', '.join(dc_bits)) if dc_bits else 'không có'}"
             + (" — bit 58 là “DBC offline”: tủ không tự đọc BMS; phần mềm RB đọc BMS trực tiếp qua bộ chuyển CAN nên không dừng vì cảnh báo này." if any("400000000000000" in x for x in dc_bits) else "") + "</li>")
    H.append(f"<li>Trạng thái tủ cuối lần chạy: {e(last.get('cabStatus', ''))}.</li></ul>")
    H.append(table(["Giờ", "t (s)", "Sự kiện"], [(e(x.get("time", "")), e(x.get("t", "")), e(x.get("text", ""))) for x in ev_keep[:60]]))

    if a.img:
        import base64
        H.append("<h2 class='pb'>9. Màn hình giao diện phần mềm trong lần chạy</h2><div class='shots'>")
        for it in a.img:
            f, _, cap = it.partition("=")
            b = base64.b64encode(open(f, "rb").read()).decode()
            H.append(f"<figure><img src='data:image/jpeg;base64,{b}'><figcaption>{e(cap)}</figcaption></figure>")
        H.append("</div>")
    H.append(f"<h2>{10 if a.img else 9}. Dữ liệu gốc</h2>")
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
            for stage, body in (("Trước khi chạy", check_rows(before, "soc", "ocvBefore", True, "cellVBefore")), ("Trong khi chạy", _dur), ("Sau khi chạy", check_rows(after, "socAfter", "ocvAfter", False, "cellVAfter"))):
                for row in body:
                    w.writerow([stage] + [strip(c) for c in row])
        print("đã ghi", csv_path)


if __name__ == "__main__":
    main()
