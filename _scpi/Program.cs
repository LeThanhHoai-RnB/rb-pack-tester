using System;
using System.IO;
using System.Net.Sockets;
class P {
  static string Q(StreamWriter w, StreamReader r, string cmd) {
    try { w.WriteLine(cmd); var s = r.ReadLine(); return s ?? "(null)"; } catch (Exception e) { return "ERR " + e.Message; }
  }
  static void Main() {
    foreach (var ip in new[]{"10.227.234.3","10.227.234.4"}) {
      Console.WriteLine("===== " + ip + " =====");
      try {
        using var c = new TcpClient(); c.Connect(ip, 8010); c.ReceiveTimeout = 1500;
        using var s = c.GetStream();
        var w = new StreamWriter(s) { AutoFlush = true, NewLine = "\n" };
        var r = new StreamReader(s);
        foreach (var cmd in new[]{"SOURce1:FUNCtion:SQUare:DCYCle?","SOURce1:FUNCtion:ARBitrary?","SOURce2:FREQuency?","SOURce2:VOLTage?","SOURce2:VOLTage:OFFSet?","SOURce2:FUNCtion?","SOURce2:FUNCtion:SQUare:DCYCle?"}) {
          Console.WriteLine("  " + cmd + " -> " + Q(w, r, cmd));
        }
      } catch (Exception e) { Console.WriteLine("  ERR " + e.Message); }
    }
  }
}
