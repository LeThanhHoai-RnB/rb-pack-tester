using System;
using System.Threading;
using Automation.BDaq;

class P {
  static int Main(string[] args) {
    int ms = 1000, from = 0, to = -1;
    for (int i=0;i<args.Length;i++) {
      if (args[i]=="--ms" && i+1<args.Length) int.TryParse(args[i+1], out ms);
      if (args[i]=="--from" && i+1<args.Length) int.TryParse(args[i+1], out from);
      if (args[i]=="--to" && i+1<args.Length) int.TryParse(args[i+1], out to);
    }
    var doC = new InstantDoCtrl();
    try { doC.SelectedDevice = new DeviceInformation("PCI-1734,BID#0"); }
    catch (Exception e) { Console.WriteLine("OPEN FAIL: "+e.Message); return 2; }
    int nport = doC.Features.PortCount;
    if (to < 0 || to >= nport*8) to = nport*8-1;
    Console.WriteLine("PCI-1734 Ports=" + nport + " DO=" + (nport*8) + " range " + from + ".." + to + " ms=" + ms);
    for (int p=0;p<nport;p++) doC.Write(p,(byte)0);
    Console.WriteLine("ALL ZERO (safe).");
    for (int bit=from; bit<=to; bit++) {
      int p=bit/8, b=bit%8;
      var r1 = doC.Write(p,(byte)(1<<b));
      Console.WriteLine(">>> DO" + bit + " (port " + p + " bit " + b + ") = ON  [" + r1 + "]  @ " + DateTime.Now.ToString("HH:mm:ss"));
      Thread.Sleep(ms);
      var r2 = doC.Write(p,(byte)0);
      Console.WriteLine("    DO" + bit + " = OFF [" + r2 + "]  @ " + DateTime.Now.ToString("HH:mm:ss"));
      Thread.Sleep(300);
    }
    for (int p=0;p<nport;p++) doC.Write(p,(byte)0);
    Console.WriteLine("DONE. ALL ZERO.");
    return 0;
  }
}
