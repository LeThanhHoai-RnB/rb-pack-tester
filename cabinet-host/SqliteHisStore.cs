// SqliteHisStore.cs — Backend SQLite cho lịch sử (D1), cắm qua IHisStore. CLEAN-ROOM Red-Blue.
// CHỈ build khi -p:RbSqlite=true (cần gói Microsoft.Data.Sqlite) — default dùng FileHisStore (zero-dep).
#if RB_SQLITE
using Microsoft.Data.Sqlite;

namespace RbCabinetHost;

public sealed class SqliteHisStore : IHisStore, IDisposable
{
    private readonly SqliteConnection _db;
    public SqliteHisStore(string dbPath)
    {
        _db = new SqliteConnection($"Data Source={dbPath}");
        _db.Open();
        Exec("CREATE TABLE IF NOT EXISTS runs(id TEXT PRIMARY KEY, model TEXT, flow TEXT, barcode TEXT, channel INT, startIso TEXT, endIso TEXT, result TEXT);"
           + "CREATE TABLE IF NOT EXISTS samples(runId TEXT, time TEXT, stepIndex INT, stepName TEXT, v REAL, i REAL, t REAL, soc REAL, cap REAL);"
           + "CREATE TABLE IF NOT EXISTS alarms(runId TEXT, time TEXT, code TEXT, name TEXT, channel INT);"
           + "CREATE INDEX IF NOT EXISTS ix_samples ON samples(runId);");
    }
    private void Exec(string sql) { using var c = _db.CreateCommand(); c.CommandText = sql; c.ExecuteNonQuery(); }
    private SqliteCommand Cmd(string sql) { var c = _db.CreateCommand(); c.CommandText = sql; return c; }

    public string StartRun(RunRecord r)
    {
        if (string.IsNullOrEmpty(r.Id)) r.Id = DateTime.Now.ToString("yyyyMMdd-HHmmss-fff");
        if (string.IsNullOrEmpty(r.StartIso)) r.StartIso = DateTime.Now.ToString("o");
        using var c = Cmd("INSERT OR REPLACE INTO runs VALUES($id,$m,$f,$b,$ch,$s,$e,$r)");
        c.Parameters.AddWithValue("$id", r.Id); c.Parameters.AddWithValue("$m", r.Model); c.Parameters.AddWithValue("$f", r.Flow);
        c.Parameters.AddWithValue("$b", r.BarCode); c.Parameters.AddWithValue("$ch", r.Channel);
        c.Parameters.AddWithValue("$s", r.StartIso); c.Parameters.AddWithValue("$e", r.EndIso); c.Parameters.AddWithValue("$r", r.Result);
        c.ExecuteNonQuery(); return r.Id;
    }
    public void AddSample(string runId, in SampleRecord s)
    {
        using var c = Cmd("INSERT INTO samples VALUES($r,$t,$si,$sn,$v,$i,$tp,$so,$ca)");
        c.Parameters.AddWithValue("$r", runId); c.Parameters.AddWithValue("$t", s.TimeIso); c.Parameters.AddWithValue("$si", s.StepIndex);
        c.Parameters.AddWithValue("$sn", s.StepName); c.Parameters.AddWithValue("$v", s.V); c.Parameters.AddWithValue("$i", s.I);
        c.Parameters.AddWithValue("$tp", s.T); c.Parameters.AddWithValue("$so", s.Soc); c.Parameters.AddWithValue("$ca", s.CapacityAh);
        c.ExecuteNonQuery();
    }
    public void AddAlarm(string runId, in AlarmRecord a)
    {
        using var c = Cmd("INSERT INTO alarms VALUES($r,$t,$c,$n,$ch)");
        c.Parameters.AddWithValue("$r", runId); c.Parameters.AddWithValue("$t", a.TimeIso); c.Parameters.AddWithValue("$c", a.Code);
        c.Parameters.AddWithValue("$n", a.Name); c.Parameters.AddWithValue("$ch", a.Channel); c.ExecuteNonQuery();
    }
    public void EndRun(string runId, string result, string endIso)
    { using var c = Cmd("UPDATE runs SET result=$r, endIso=$e WHERE id=$id"); c.Parameters.AddWithValue("$r", result); c.Parameters.AddWithValue("$e", endIso); c.Parameters.AddWithValue("$id", runId); c.ExecuteNonQuery(); }

    private static RunRecord Read(SqliteDataReader r) => new()
    { Id = r.GetString(0), Model = r.GetString(1), Flow = r.GetString(2), BarCode = r.GetString(3), Channel = r.GetInt32(4), StartIso = r.GetString(5), EndIso = r.GetString(6), Result = r.GetString(7) };

    public IReadOnlyList<RunRecord> ListRuns()
    {
        var list = new List<RunRecord>();
        using var c = Cmd("SELECT * FROM runs ORDER BY startIso DESC"); using var r = c.ExecuteReader();
        while (r.Read()) list.Add(Read(r)); return list;
    }
    public RunRecord? GetRun(string runId)
    { using var c = Cmd("SELECT * FROM runs WHERE id=$id"); c.Parameters.AddWithValue("$id", runId); using var r = c.ExecuteReader(); return r.Read() ? Read(r) : null; }
    public string SamplesCsvPath(string runId) => "";   // SQLite: export qua truy vấn, không file CSV sẵn
    public void Dispose() => _db.Dispose();
}
#endif
