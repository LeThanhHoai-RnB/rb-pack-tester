using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Threading;
using Automation.BDaq;
class P {
  static InstantDoCtrl _do = new InstantDoCtrl(); static byte[] _p = new byte[4];
  static void Set(int bit, bool on){int port=bit/8,b=bit%8;byte v=_p[port];v=(byte)(on?(v|(1<<b)):(v&~(1<<b)));_do.Write(port,v);_p[port]=v;Console.WriteLine((on?"ON ":"OFF")+" DO"+bit);}
  static NetworkStream? _s;
  static void SendCan(uint id, byte[] d){
    var f=new byte[13]; f[0]=(byte)(8); f[1]=(byte)(id>>24); f[2]=(byte)(id>>16); f[3]=(byte)(id>>8); f[4]=(byte)id;
    Array.Copy(d,0,f,5,Math.Min(8,d.Length)); _s!.Write(f,0,13);
    Console.WriteLine("  TX 0x"+id.ToString("X3")+" : "+BitConverter.ToString(d));
  }
  static byte[]? ReadCan(int ms){
    var buf=new List<byte>(); var tmp=new byte[4096]; long t0=Environment.TickCount64;
    while(Environment.TickCount64-t0<ms){
      try{int n=_s!.Read(tmp,0,tmp.Length); if(n>0) for(int i=0;i<n;i++) buf.Add(tmp[i]);}catch{}
      while(buf.Count>=13){ var id=(uint)((buf[1]<<24)|(buf[2]<<16)|(buf[3]<<8)|buf[4]); var d=new byte[8]; Array.Copy(buf.ToArray(),5,d,0,8);
        if(id==0x76D){Console.WriteLine("  RX 0x"+id.ToString("X3")+" : "+BitConverter.ToString(d)); return d;} buf.RemoveRange(0,13);} 
    }
    Console.WriteLine("  RX timeout"); return null;
  }
  static void Main(){
    _do.SelectedDevice = new DeviceInformation("PCI-1734,BID#0");
    for(int p=0;p<_p.Length;p++){_do.Write(p,(byte)0);_p[p]=0;}
    Set(2,true); Thread.Sleep(1500); Set(3,true); Thread.Sleep(500);
    try {
      using var tcp=new TcpClient(); tcp.Connect("10.227.234.5",4001); _s=tcp.GetStream(); _s.ReadTimeout=300;
      Console.WriteLine("CANET .5:4001 OK. UDS probe (0x765 -> 0x76D):");
      SendCan(0x765, new byte[]{0x02,0x10,0x03,0x00,0x00,0x00,0x00,0x00}); ReadCan(2000);
      SendCan(0x765, new byte[]{0x03,0x22,0xF1,0x86,0x00,0x00,0x00,0x00}); ReadCan(2000);
      SendCan(0x765, new byte[]{0x02,0x3E,0x00,0x00,0x00,0x00,0x00,0x00}); ReadCan(1500);
    } catch(Exception e){Console.WriteLine("ERR "+e.Message);}
    Set(3,false);Thread.Sleep(500);Set(2,false);
    for(int p=0;p<_p.Length;p++){_do.Write(p,(byte)0);_p[p]=0;}
    Console.WriteLine("DONE ALL ZERO");
  }
}
