// StressTest.cs — --stress [N] [--seed S]: N ca thử sinh ngẫu nhiên (lặp lại được theo seed), so phần mềm với một cách tính KHÁC viết riêng. CLEAN-ROOM Red-Blue.
// Không mở thiết bị nào. Mọi con số ở đây là số giả, không phải giới hạn pack.
using System.Globalization;
using System.Text.Json;

namespace RbCabinetHost;

public static class StressTest
{
    private const int Dt = 100;   // ms mỗi nhịp, như nhịp xét điều kiện ở lần chạy thật
    private static readonly string[] Sigs = { "X_Temp", "X_Volt", "Soc", "Time" };
    private static double Rnd(Random r, double a, double b, double step = 0.5) => Math.Round((a + r.NextDouble() * (b - a)) / step) * step;
    private static T Pick<T>(Random r, params T[] x) => x[r.Next(x.Length)];

    public static int Run(List<string> a)
    {
        int Arg(string k, int d) { int i = a.IndexOf(k); return i >= 0 && i + 1 < a.Count && int.TryParse(a[i + 1], out var v) ? v : d; }
        int n = Arg("--stress", 10000), seed = Arg("--seed", 20261217); var sw = System.Diagnostics.Stopwatch.StartNew();
        var groups = new (string name, double share, Func<Random, string> f)[]
        {
            ("điều kiện theo tín hiệu (so với cách tính riêng)", 0.35, RuleCase),
            ("chu trình sạc/xả/nghỉ trên tủ và pack ảo, có chèn lỗi", 0.30, CycleCase),
            ("kiểm quy trình: hợp lệ thì nhận, sai thì từ chối", 0.20, ValidateCase),
            ("ngoài khoảng thì FAIL (so với cách tính riêng)", 0.10, RangeCase),
            ("gói lệnh gửi tủ không đổi vì điều kiện của PC", 0.05, PayloadCase),
        };
        int total = 0, bad = 0, idx = 0; Console.WriteLine($"[stress] {n} ca, seed {seed}"); Stats.Clear();
        for (int g = 0; g < groups.Length; g++)
        {
            int cnt = g == groups.Length - 1 ? n - total : (int)(n * groups[g].share), gb = 0;
            for (int i = 0; i < cnt; i++, idx++)
            {
                string err; try { err = groups[g].f(new Random(unchecked(seed * 7919 + idx))); } catch (Exception e) { err = "LỖI CHƯA BẮT: " + e; }
                if (err != "") { gb++; if (gb <= 5) Console.WriteLine($"  [SAI] ca {idx}: {err}"); }
            }
            total += cnt; bad += gb; Console.WriteLine($"  {cnt - gb}/{cnt} đạt — {groups[g].name}");
        }
        foreach (var kv in Stats.OrderBy(x => x.Key, StringComparer.Ordinal)) Console.WriteLine($"     {kv.Key}: {kv.Value}");
        Console.WriteLine($"== STRESS: {total - bad}/{total} đạt, {bad} sai, {sw.Elapsed.TotalSeconds:F0} s =="); return bad == 0 ? 0 : 1;
    }
    private static readonly Dictionary<string, int> Stats = new(); private static void Count(string k) => Stats[k] = Stats.GetValueOrDefault(k) + 1;

    private static StepCond RndCond(Random r)
    {
        string s = Pick(r, Sigs); var (lo, hi) = s switch { "X_Temp" => (20.0, 50.0), "X_Volt" => (300.0, 400.0), "Soc" => (10.0, 90.0), _ => (1.0, 60.0) };
        var op = Pick(r, CondOp.Ge, CondOp.Le, CondOp.In, CondOp.Out, CondOp.Ge, CondOp.Le, CondOp.Eq); double x = Rnd(r, lo, hi), y = Rnd(r, lo, hi);
        return new StepCond { Signal = s, Op = op, Value = op is CondOp.In or CondOp.Out ? Math.Min(x, y) : x, Value2 = op is CondOp.In or CondOp.Out ? Math.Max(x, y) : 0 };
    }
    private static StepRule RndRule(Random r, int me, int count)
    {
        var act = Pick(r, RuleAction.Next, RuleAction.Stop, RuleAction.Fail, RuleAction.Ng, RuleAction.Warn, RuleAction.JumpTo); if (act == RuleAction.JumpTo && count < 2) act = RuleAction.Next;
        int to = 0; if (act == RuleAction.JumpTo) do to = r.Next(1, count + 1); while (to == me);
        return new StepRule { When = Enumerable.Range(0, Pick(r, 1, 1, 1, 2, 2, 3)).Select(_ => RndCond(r)).ToList(), HoldS = Pick(r, 0, 0.5, 1, 2, 4, 10), Action = act, JumpTo = to };
    }
    // ---- cách tính riêng: xét thẳng trên cả dãy số đo, không giữ trạng thái như StepRuleEngine
    private static bool Want(StepCond c, double v) => c.Op switch { CondOp.Ge => v >= c.Value, CondOp.Le => v <= c.Value, CondOp.Eq => v == c.Value, CondOp.In => c.Value <= v && v <= c.Value2, CondOp.Out => !(c.Value <= v && v <= c.Value2), _ => false };

    private static string RuleCase(Random r)
    {
        int nt = r.Next(80, 700); var tr = new Dictionary<string, double[]>();
        foreach (var s in Sigs)
        {
            var v = new double[nt]; double x = s switch { "X_Temp" => Rnd(r, 20, 50), "X_Volt" => Rnd(r, 300, 400), "Soc" => Rnd(r, 10, 90), _ => 0 }; double amp = s == "X_Volt" ? 12 : 5; int hold = 0, gone = 0;
            for (int i = 0; i < nt; i++)
            {
                if (s == "Time") { v[i] = i * Dt / 1000.0; continue; }
                if (hold-- <= 0) { x += Rnd(r, -amp, amp); hold = r.Next(1, 60); }
                if (gone > 0) gone--; else if (r.Next(400) == 0) gone = r.Next(1, 90);
                v[i] = gone > 0 ? double.NaN : x;
            }
            tr[s] = v;
        }
        var rules = Enumerable.Range(0, r.Next(1, 5)).Select(_ => RndRule(r, 1, 3)).ToList();
        var st = new TestStep { Name = "A", Mode = StepMode.CC, Rules = rules }; var flow = new List<TestStep> { st, new() { Name = "B" }, new() { Name = "C" } };
        // dự đoán
        int settle = 50, lostN = 40; int bestT = int.MaxValue, bestR = -1; bool bestLost = false; var ng = new HashSet<int>();
        bool Lost(StepRule q, int i) => q.When.Any(c => double.IsNaN(tr[c.Signal][i])); bool All(StepRule q, int i) => q.When.All(c => Want(c, tr[c.Signal][i]));
        for (int k = 0; k < rules.Count; k++)
        {
            var q = rules[k]; int h = (int)Math.Round(q.HoldS * 1000 / Dt); int hitT = int.MaxValue, lostT = int.MaxValue;
            for (int i = settle; i < nt && hitT == int.MaxValue; i++) if (i - h >= settle && Enumerable.Range(i - h, h + 1).All(j => !Lost(q, j) && All(q, j))) hitT = i;
            for (int i = settle + lostN; i < nt && lostT == int.MaxValue; i++) if (Enumerable.Range(i - lostN, lostN + 1).All(j => Lost(q, j))) lostT = i;
            if (q.Action == RuleAction.Warn) continue;
            if (q.Action == RuleAction.Ng) { if (hitT < int.MaxValue) ng.Add(k * 100000 + hitT); hitT = int.MaxValue; }
            int t = Math.Min(hitT, lostT); if (t < bestT) { bestT = t; bestR = k; bestLost = lostT < hitT; }
        }
        // phần mềm
        var eng = new StepRuleEngine(flow); int gotT = int.MaxValue; (StepRule? rule, string why)? got = null; int cur = 0;
        for (cur = 0; cur < nt; cur++) { got = eng.Check(cur * Dt, 1, src => src switch { "@soc" => tr["Soc"][cur], "@stepS" => tr["Time"][cur], _ => tr[src[2..]][cur] }); if (got != null) { gotT = cur; break; } }
        int ngWant = ng.Count(x => { int t = x % 100000, k = x / 100000; return t < bestT || (t == bestT && k < bestR); });
        Count(got == null ? "điều kiện: không điều kiện nào đạt" : got.Value.rule == null ? "điều kiện: dừng vì mất tín hiệu" : "điều kiện: đạt -> " + got.Value.rule.Action);
        if (gotT != bestT) return $"thời điểm tác động khác: phần mềm {gotT}, tính riêng {bestT} ({JsonSerializer.Serialize(rules)})";
        if (got != null && (bestLost ? got.Value.rule != null : !ReferenceEquals(got.Value.rule, rules[bestR]))) return $"chọn sai điều kiện tại nhịp {gotT}: {got.Value.why}";
        return eng.Ng.Count != ngWant ? $"số lần ghi NG {eng.Ng.Count}, tính riêng {ngWant}" : "";
    }

    private static string RangeCase(Random r)
    {
        int nt = r.Next(80, 500); var v = new double[nt]; double x = Rnd(r, 20, 40); int hold = 0, gone = 0;
        for (int i = 0; i < nt; i++) { if (hold-- <= 0) { x = Rnd(r, 15, 45); hold = r.Next(1, 70); } if (gone > 0) gone--; else if (r.Next(300) == 0) gone = r.Next(1, 70); v[i] = gone > 0 ? double.NaN : x; }
        double lo = Rnd(r, 15, 30), hi = Rnd(r, 30, 45); var st = new TestStep { Name = "A", Ranges = new() { new RangeRule { Signal = "X_Temp", Min = lo, Max = hi } } };
        int want = -1; for (int i = 90; i < nt && want < 0; i++) if (Enumerable.Range(i - 40, 41).All(j => !(v[j] >= lo && v[j] <= hi))) want = i;
        var sr = new SpecRun(new List<SpecItem>()); int got = -1; for (int i = 0; i < nt && got < 0; i++) if (sr.CheckRanges(i * Dt, 1, st, _ => v[i]) != null) got = i;
        Count(got < 0 ? "ngoài khoảng: không dừng" : "ngoài khoảng: dừng"); return got == want ? "" : $"ngoài khoảng: phần mềm {got}, tính riêng {want}";
    }

    private static TestFlow RndFlow(Random r, bool ranges)
    {
        int n = r.Next(1, 9); var f = new TestFlow { Name = "stress" };
        for (int i = 1; i <= n; i++)
        {
            int kind = r.Next(3); var s = new TestStep { Name = "B" + i, Mode = kind == 2 ? StepMode.Rest : StepMode.CC, Current = kind == 0 ? Rnd(r, 5, 60) : kind == 1 ? -Rnd(r, 5, 60) : 0 };
            s.Cutoffs.Add(new Cutoff { Type = CutoffType.Time, Value = r.Next(8, 90), Action = i == n ? CutoffAction.Stop : Pick(r, CutoffAction.Next, CutoffAction.Next, CutoffAction.Stop) });
            if (kind != 2 && r.Next(2) == 0) s.Cutoffs.Add(new Cutoff { Type = CutoffType.Soc, Cmp = kind == 0 ? Cmp.Ge : Cmp.Le, Value = r.Next(15, 85), Action = Pick(r, CutoffAction.Next, CutoffAction.Stop) });
            if (r.Next(2) == 0) s.Rules = Enumerable.Range(0, r.Next(1, 4)).Select(_ => RndRule(r, i, n)).ToList();
            if (ranges && r.Next(3) == 0) s.Ranges = new() { new RangeRule { Signal = "X_Temp", Min = Rnd(r, 0, 20), Max = Rnd(r, 45, 60) } };
            f.Steps.Add(s);
        }
        return f;
    }

    private static readonly Dbc D = Dbc.Parse("BO_ 100 M1: 8 BMS\n SG_ X_Temp : 0|16@1+ (0.5,0) [0|1000] \"C\" VCU\n SG_ X_Volt : 16|16@1+ (0.5,0) [0|1000] \"V\" VCU\nBO_ 101 M2: 8 BMS\n SG_ X_Soc : 0|16@1+ (0.1,0) [0|100] \"p\" VCU\n SG_ X_Cur : 16|16@1- (0.1,0) [-1000|1000] \"A\" VCU\n");

    /// <summary>Tủ ảo tự đếm thời gian, nhận nhảy bước; pack ảo phát khung CAN thật theo DBC giả. Không biết trước kết quả: kiểm các điều luôn phải đúng.</summary>
    private static string CycleCase(Random r)
    {
        var f = RndFlow(r, true); if (FlowCheck.RuleProblem(f) is { Length: > 0 } p0) return "quy trình sinh ra không hợp lệ: " + p0; if (FlowCheck.TimeProblem(f) is { Length: > 0 } p1) return p1;
        var steps = f.Steps; var sup = new RigFlowSupervisor(steps); var eng = new StepRuleEngine(steps); var spec = new SpecRun(new List<SpecItem>()); var fb = new RigFeedback(); var tele = new BmsTelemetry(new RigProfile(), D);
        var meter = new StepMeter(fb, tele, new() { ["@soc"] = "X_Soc", ["@v"] = "X_Volt", ["@i"] = "X_Cur" });
        double soc = r.Next(12, 88), temp = Rnd(r, 22, 44), volt = Rnd(r, 310, 390), rate = r.NextDouble() * 0.02; int fault = r.Next(6);   // 0,1: không lỗi; 2: mất M1; 3: mất M2; 4: tủ không nhận nhảy bước; 5: báo bước về trễ
        int faultAt = r.Next(20, 400), delay = fault == 5 ? r.Next(5, 25) : r.Next(0, 3); int cab = 1, stepAt = 0, jumpTo = 0, jumpDue = 0, run = 12000, jumps = 0, sent = 0, seenAt = 0, seen = 0, jumpWant = 0; var rep = new Queue<int>(); var usedSince = new Dictionary<string, int>();
        bool back = steps.Select((s, i) => (s, i)).Any(x => (x.s.Rules ?? new()).Any(q => q.Action == RuleAction.JumpTo && q.JumpTo <= x.i));
        string end = ""; int t; int m1Last = 0, m2Last = 0; var trig = new Dictionary<(int, int), int>();
        for (t = 0; t < run; t++)
        {
            long now = t * (long)Dt; var st = steps[cab - 1]; double cur = st.Current; soc = Math.Clamp(soc + cur * rate * 0.1, 0, 100); if (r.Next(40) == 0) temp = Math.Clamp(temp + Rnd(r, -3, 3), 5, 70); if (r.Next(40) == 0) volt += Rnd(r, -4, 4);
            tele.Clock = now; bool m1 = !(fault == 2 && t >= faultAt), m2 = !(fault == 3 && t >= faultAt);
            if (m1) { m1Last = t; var b = new byte[8]; BitConverter.TryWriteBytes(b.AsSpan(0), (ushort)Math.Round(temp * 2)); BitConverter.TryWriteBytes(b.AsSpan(2), (ushort)Math.Round(volt * 2)); tele.Feed(D.Messages.First(x => x.Id == 100), b); fb.BmsVolt = volt; }
            if (m2) { m2Last = t; var b = new byte[8]; BitConverter.TryWriteBytes(b.AsSpan(0), (ushort)Math.Round(soc * 10)); BitConverter.TryWriteBytes(b.AsSpan(2), (short)Math.Round(cur * 10)); tele.Feed(D.Messages.First(x => x.Id == 101), b); fb.Soc = Math.Round(soc, 1); fb.PackCur = cur; }
            // tủ: tự hết giờ, nhận nhảy bước
            if (jumpTo > 0 && t >= jumpDue) { cab = jumpTo; stepAt = t; jumpTo = 0; }
            var tc = steps[cab - 1].Cutoffs[0]; if ((t - stepAt) * Dt >= tc.Value * 1000) { if (tc.Action == CutoffAction.Stop || cab == steps.Count) { end = "tủ báo hết"; break; } cab++; stepAt = t; }
            rep.Enqueue(cab); int shown = rep.Count > delay + 1 ? rep.Dequeue() : rep.Peek();
            if (shown != seen) { seen = shown; seenAt = t; trig.Clear(); }
            var rt = new ChannelRt { StepId = shown, V = volt, I = cur };
            int pend0 = sup.Pending; meter.Tick(now, shown, rt); var fa = sup.Tick(shown, fb.Soc, fb.PackCur, now, fb.BmsVolt);
            bool was = pend0 > 0 && shown != pend0; if (!was) sent = 0; StepRule? by   /* was = đang gửi lại: đích phải giữ nguyên dù tủ tự sang bước khác */ = null;
            if (fa.act == RigFlowSupervisor.Act.None && sup.Pending < 0 && eng.Check(now, shown, meter.Get) is { } h) { by = h.rule; fa = sup.Apply(h.rule, h.why, shown, now); }
            if (fa.act == RigFlowSupervisor.Act.Finish) { end = "PC kết thúc"; break; }
            if (fa.act == RigFlowSupervisor.Act.Fault) { end = fa.why.Contains("mất tín hiệu") ? "mất tín hiệu" : fa.why.Contains("không sang bước") ? "tủ không nhận nhảy bước" : fa.why.Contains("FAIL, dừng") ? "FAIL theo điều kiện" : "dừng bảo vệ SOC"; break; }
            if (fa.act == RigFlowSupervisor.Act.Jump)
            {
                jumps++; sent++; if (!was) jumpWant = by is { Action: RuleAction.JumpTo } ? by.JumpTo : shown + 1; if (fa.toStep != jumpWant) return $"nhảy tới bước {fa.toStep}, đúng ra là bước {jumpWant}"; if (fa.toStep < 1 || fa.toStep > steps.Count || fa.toStep == shown) return $"lệnh nhảy tới bước sai {fa.toStep} từ bước {shown}"; if (sent > RigFlowSupervisor.MaxTries) return "gửi nhảy bước quá số lần cho phép";
                if (fault != 4) { jumpTo = fa.toStep; jumpDue = t + r.Next(0, 4); }
            }
            if (sup.Pending < 0 && spec.CheckRanges(now, shown, steps[shown - 1], meter.Get) is { }) { end = "ngoài khoảng"; break; }
            // --- điều luôn phải đúng: điều kiện đã đúng đủ lâu thì không được còn ở bước này
            if (sup.Pending < 0 && t - seenAt > 51)
            {
                var q = steps[shown - 1].Rules ?? new(); double Raw(string s) => s switch { "X_Temp" => temp, "X_Volt" => volt, "Soc" => Math.Round(soc, 1), _ => (t - seenAt) / 10.0 };
                for (int k = 0; k < q.Count; k++)
                {
                    if (q[k].Action is RuleAction.Ng or RuleAction.Warn) continue; if (!q[k].When.All(c => Want(c, c.Signal is "X_Temp" or "X_Volt" ? Math.Round(Raw(c.Signal) * 2, MidpointRounding.ToEven) / 2 : Raw(c.Signal)))) { trig.Remove((shown, k)); continue; }
                    if ((!m1 && q[k].When.Any(c => c.Signal[0] == 'X')) || (!m2 && q[k].When.Any(c => c.Signal == "Soc"))) { trig.Remove((shown, k)); continue; }
                    trig.TryAdd((shown, k), t); if ((t - trig[(shown, k)]) * Dt > q[k].HoldS * 1000 + 300) return $"bỏ sót điều kiện bước {shown}: {string.Join(" & ", q[k].When.Select(StepRuleEngine.Text))}";
                }
                // --- tín hiệu đang dùng đã mất quá 3 s + 4 s (+0,5 s) mà vẫn chạy
                bool u1 = q.Any(z => z.Action != RuleAction.Warn && z.When.Any(c => c.Signal[0] == 'X')) || steps[shown - 1].Ranges != null, u2 = q.Any(z => z.Action != RuleAction.Warn && z.When.Any(c => c.Signal == "Soc")) || steps[shown - 1].Cutoffs.Any(c => c.Type == CutoffType.Soc);
                if (u1 && t - Math.Max(m1Last, seenAt + 50) > 75) return $"bước {shown}: mất khung M1 {(t - m1Last) / 10.0} s mà vẫn chạy"; if (u2 && t - Math.Max(m2Last, seenAt + 50) > 75) return $"bước {shown}: mất khung M2 {(t - m2Last) / 10.0} s mà vẫn chạy";
                // --- cắt theo SOC không được trễ khi SOC còn phát
                if (m2) foreach (var c in steps[shown - 1].Cutoffs.Where(c => c.Type == CutoffType.Soc)) if (c.Cmp == Cmp.Ge ? Math.Round(soc, 1) > c.Value + cur * rate * 0.1 + 0.2 : Math.Round(soc, 1) < c.Value + cur * rate * 0.1 - 0.2) return $"bỏ sót điều kiện SOC ở bước {shown}";
            }
            if (fault == 4 && sup.Pending > 0 && sent > 0 && t - seenAt > 99999) return "kẹt";
        }
        if (end == "") { if (!back) return $"không kết thúc dù không có nhảy lùi (bước {cab})"; end = "lặp tới hết thời gian cho phép"; }
        if (!back && t * Dt / 1000.0 > steps.Sum(s => s.Cutoffs[0].Value) + 5) return $"chạy {t / 10} s, quá tổng thời gian tối đa của các bước";
        if (end == "tủ không nhận nhảy bước" && fault != 4) return "báo tủ không nhận nhảy bước dù tủ có nhận"; if (end == "mất tín hiệu" && fault is not (2 or 3)) return "báo mất tín hiệu dù tín hiệu vẫn phát";
        Count("chu trình: " + end); if (jumps > 0) Count("chu trình có PC nhảy bước"); return "";
    }

    private static string ValidateCase(Random r)
    {
        var f = RndFlow(r, true); string j = JsonSerializer.Serialize(f); string Err(TestFlow x) => StepOpt.Problem(x) is { Length: > 0 } a ? a : FlowCheck.TimeProblem(x); var g = TestFlow.Parse(j);
        if (Err(g) is { Length: > 0 } e0) return "từ chối quy trình đúng: " + e0; if (JsonSerializer.Serialize(g) != j) return "lưu rồi đọc lại không giống";
        var s = g.Steps[r.Next(g.Steps.Count)]; StepRule R0() => new() { When = { new StepCond { Signal = "Soc", Op = CondOp.Ge, Value = 50 } }, Action = RuleAction.Next }; var q = R0(); string what;
        switch (r.Next(12))
        {
            case 0: s.Cutoffs.RemoveAt(0); what = "bỏ thời gian tối đa"; break;
            case 1: s.Cutoffs[0].Value = Pick(r, 0, -5, 36001, double.NaN); what = "thời gian sai"; break;
            case 2: q.Action = RuleAction.JumpTo; q.JumpTo = Pick(r, 0, -1, g.Steps.Count + 1, g.Steps.IndexOf(s) + 1); (s.Rules ??= new()).Add(q); what = "nhảy sai bước"; break;
            case 3: q.When[0] = new StepCond { Signal = "Soc", Op = Pick(r, CondOp.In, CondOp.Out), Value = 60, Value2 = 20 }; (s.Rules ??= new()).Add(q); what = "khoảng ngược"; break;
            case 4: q.HoldS = Pick(r, -1, 601, double.NaN, double.PositiveInfinity); (s.Rules ??= new()).Add(q); what = "thời gian giữ sai"; break;
            case 5: q.When.Clear(); (s.Rules ??= new()).Add(q); what = "điều kiện rỗng"; break;
            case 6: q.When[0].Signal = Pick(r, "", " ", "A B", "x;y", "<b>"); (s.Rules ??= new()).Add(q); what = "tên tín hiệu sai"; break;
            case 7: q.When[0].Value = Pick(r, double.NaN, double.NegativeInfinity); (s.Rules ??= new()).Add(q); what = "giá trị sai"; break;
            case 8: while (q.When.Count < 5) q.When.Add(RndCond(r)); (s.Rules ??= new()).Add(q); what = "ghép quá 4 tín hiệu"; break;
            case 9: s.Rules = Enumerable.Range(0, 21).Select(_ => R0()).ToList(); what = "quá 20 điều kiện"; break;
            case 10: s.Ranges = new() { new RangeRule { Signal = "Soc", Min = 60, Max = 20 } }; what = "ngoài khoảng bị ngược"; break;
            default: s.Cutoffs.Add(new Cutoff { Type = CutoffType.Soc, Value = 50, Action = CutoffAction.JumpTo, JumpTo = Pick(r, 0, g.Steps.Count + 3) }); what = "điều kiện cắt nhảy sai bước"; break;
        }
        Count("kiểm quy trình sai: " + what); return Err(g) == "" ? "KHÔNG phát hiện: " + what : "";
    }

    private static string PayloadCase(Random r)
    {
        var f = RndFlow(r, true); string id = Guid.NewGuid().ToString(); var a = SxWrite.AddStep(id, 1, f.Steps); foreach (var s in f.Steps) { s.Rules = null; s.Ranges = null; } var b = SxWrite.AddStep(id, 1, f.Steps);
        return a.AsSpan().SequenceEqual(b) ? "" : "gói 0x0202 đổi khi có điều kiện của PC";
    }
}
