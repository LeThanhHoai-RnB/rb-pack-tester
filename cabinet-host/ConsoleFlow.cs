// ConsoleFlow.cs — phần console cho quy trình theo tín hiệu (giải pháp cấu hình linh hoạt R01, đợt 1): danh sách tín hiệu của model, kiểm quy trình trước khi lưu. CLEAN-ROOM Red-Blue.
using System.Text.Json;

namespace RbCabinetHost;

public sealed partial class RbConsole
{
    private static string FlowSafeName(string n) => new((n ?? "").Where(c => char.IsLetterOrDigit(c) || c is '-' or '_').ToArray());
    private List<PackModel> ModelsOf(string flow) => flow == "" ? new() : LoadModels().Where(m => string.Equals(m.Flow, flow, StringComparison.OrdinalIgnoreCase)).ToList();

    /// <summary>GET /api/flow/signals?model=..&amp;flow=.. — danh sách tín hiệu chung để soạn bước. Không chỉ model thì lấy model đầu tiên đang dùng quy trình; không có nữa thì chỉ số đo chung.</summary>
    private (int, string, string) FlowSignals(string? query)
    {
        string flow = FlowSafeName(Q(query, "flow") ?? ""), name = Q(query, "model") ?? ""; var used = ModelsOf(flow);
        var pm = name != "" ? FindModel(name) : used.FirstOrDefault(); string err = "", file = ""; Dbc? dbc = null;
        if (pm != null)
            try { string p = EffDbc(pm, LoadSettings()).path; file = string.Join(" + ", DbcFiles(p).Select(Path.GetFileName)); dbc = Dbc.LoadFiles(p); } catch { err = "bad_dbc"; }
        return Json(new { model = pm?.Name ?? "", dbc = file, error = err, usedBy = used.Select(m => m.Name).ToArray(), models = LoadModels().Select(m => m.Name).ToArray(),
            signals = SignalCatalog.For(dbc).Select(s => new { name = s.Name, src = s.Src, vi = s.Vi, en = s.En, unit = s.Unit }).ToArray() });
    }

    /// <summary>Kiểm quy trình trước khi lưu. Lỗi = không cho lưu; cảnh báo = lưu được nhưng người soạn cần biết. Không bao giờ in giá trị giới hạn của pack.</summary>
    public (string error, List<string> warnings) FlowGate(TestFlow f, string flowName)
    {
        var warn = new List<string>();
        if (StepOpt.Problem(f) is { Length: > 0 } p1) return (p1, warn);
        if (f.Steps.Count is < 1 or > 10) return ("quy trình phải có từ 1 đến 10 bước", warn);
        if (FlowCheck.TimeProblem(f) is { Length: > 0 } p2) return (p2, warn);
        if (f.Steps.Any(s => s.Mode == StepMode.Loop)) warn.Add("có bước lặp: chưa chạy được với pack thật");
        if (f.Steps.FirstOrDefault(s => s.Enabled && s.Mode is not (StepMode.CC or StepMode.Rest or StepMode.Loop)) is { } md) warn.Add($"bước '{md.Name}' chế độ {md.Mode}: chưa thử trên tủ thật");
        if (f.Steps.FirstOrDefault(s => s.Enabled && s.Mode is StepMode.CC or StepMode.CCCV && s.Current == 0) is { } z) warn.Add($"bước '{z.Name}' đặt dòng 0 A");
        var on = f.Steps.Where(s => s.Enabled).ToList(); var st = LoadSettings(); var used = ModelsOf(FlowSafeName(flowName));
        foreach (var m in used)
        {
            Dbc? dbc = null; string pf = (st.PackRun.TryGetValue(m.Name, out var ex) ? ArgOf(SplitArgs(ex), "--profile") : null) ?? RigCharge.DefaultProfile;
            if (on.Any(s => SignalCatalog.UsedBy(s).Any()))
            {
                try { dbc = Dbc.LoadFiles(EffDbc(m, st).path); } catch { warn.Add($"model '{m.Name}': không đọc được file DBC nên chưa kiểm được tên tín hiệu"); }
                if (dbc != null && SpecSet.MissingSignal(Array.Empty<SpecItem>(), on, dbc) is { Length: > 0 } miss) return ($"model '{m.Name}': {miss}", warn);
                if (dbc != null && File.Exists(pf)) try { if (SignalCatalog.MissingCommon(on, RigProfile.Load(pf), dbc) is { Length: > 0 } mc) return ($"model '{m.Name}': {mc}", warn); } catch { }
            }
            if (File.Exists(m.Profile))
                try { if (PackProfile.Load(m.Profile).Limits?.ChargeCurrentA is double mx && mx > 0 && on.FirstOrDefault(s => Math.Abs(s.Current) > mx) is { } big) return ($"bước '{big.Name}': dòng đặt vượt trần dòng trong hồ sơ của model '{m.Name}'", warn); } catch { }
        }
        if (used.Count == 0 && on.Any(s => SignalCatalog.UsedBy(s).Any(n => SignalCatalog.Find(n) == null))) warn.Add("chưa model nào dùng quy trình này: tên tín hiệu BMS sẽ được kiểm khi gắn model và trước khi chạy");
        return ("", warn);
    }

    /// <summary>POST /api/flow và /api/validate: kiểm trước, đạt mới lưu / chạy thử. null = đi tiếp đường cũ.</summary>
    private (int, string, string)? FlowGuard(string path, string? query, string reqBody, out List<string> warnings)
    {
        warnings = new(); TestFlow f; try { f = TestFlow.Parse(reqBody); } catch (Exception e) { return (400, "application/json", JsonSerializer.Serialize(new { error = e.Message })); }
        var (err, w) = FlowGate(f, Q(query, "name") ?? f.Name); warnings = w;
        return err == "" ? null : (400, "application/json", JsonSerializer.Serialize(new { error = err }));
    }
    private static string WithWarnings(string body, List<string> w)
    {
        if (w.Count == 0 || System.Text.Json.Nodes.JsonNode.Parse(body) is not System.Text.Json.Nodes.JsonObject o) return body;
        o["warnings"] = new System.Text.Json.Nodes.JsonArray(w.Select(x => (System.Text.Json.Nodes.JsonNode?)x).ToArray()); return o.ToJsonString();
    }
}
