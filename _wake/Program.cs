using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Threading;
using Automation.BDaq;
class P {
  static InstantDoCtrl _do = new InstantDoCtrl(); static byte[] _p = new byte[4];
  static void Set(int bit, bool on){int port=bit/8,b=bit%8;byte v=_p[port];v=(byte)(on?(v|(1<<b)):(v&~(1<<b)));_do.Write(port,v);_p[port]=v;Console.WriteLine((on?"ON ":"OFF")+" DO"+bit);}
  static void Main(){
    _do.SelectedDevice = new DeviceInformation("PCI-1734,BID#0");
    for(int p=0;p<_p.Length;p++){_do.Write(p,(byte)0);_p[p]=0;}
    Set(2,true); Thread.Sleep(1500); Set(3,true);
    var want = new HashSet<uint>{0x218,0x216,0x214,0x209,0x205,0x206};
    var first = new Dictionary<uint,byte[]>();
    try {
      using var tcp=new TcpClient(); tcp.Connect("10.227.234.5",4001); using var s=tcp.GetStream(); s.ReadTimeout=300;
      var buf=new List<byte>(); long t0=Environment.TickCount64; var tmp=new byte[4096];
      while(Environment.TickCount64-t0<10000){
        try{int n=s.Read(tmp,0,tmp.Length); if(n>0) for(int i=0;i<n;i++) buf.Add(tmp[i]);}catch{}
        while(buf.Count>=13){
          uint id=(uint)((buf[1]<<24)|(buf[2]<<16)|(buf[3]<<8)|buf[4]);
          if(want.Contains(id)&&!first.ContainsKey(id)){var d=new byte[8];Array.Copy(buf.ToArray(),5,d,0,8);first[id]=d;}
          buf.RemoveRange(0,13);
        }
        if(first.Count==want.Count) break;
      }
    }catch(Exception e){Console.WriteLine("ERR "+e.Message);}
    foreach(var kv in first){Console.Write("0x"+kv.Key.ToString("X3")+": ");foreach(var b in kv.Value)Console.Write(b.ToString("X2")+" ");Console.WriteLine();}
    Set(3,false);Thread.Sleep(500);Set(2,false);
    for(int p=0;p<_p.Length;p++){_do.Write(p,(byte)0);_p[p]=0;}
    Console.WriteLine("DONE ALL ZERO");
  }
}
