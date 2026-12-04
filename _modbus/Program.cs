using System;
using System.IO.Ports;
class P {
  static ushort Crc(byte[] d, int len){int c=0xFFFF;for(int i=0;i<len;i++){c^=d[i];for(int b=0;b<8;b++){c=(c&1)!=0?((c>>1)^0xA001):(c>>1);}}return (ushort)c;}
  static void Main(){
    try {
      using var sp = new SerialPort("COM6", 9600, Parity.None, 8, StopBits.One);
      sp.ReadTimeout = 1000; sp.WriteTimeout = 1000; sp.Open();
      var req = new byte[]{1,3,0,0,0,2,0,0};
      var crc = Crc(req,6); req[6]=(byte)(crc&0xFF); req[7]=(byte)(crc>>8);
      sp.Write(req,0,8);
      System.Threading.Thread.Sleep(300);
      int n = sp.BytesToRead; var buf = new byte[32];
      int got = n>0 ? sp.Read(buf,0,Math.Min(n,32)) : 0;
      Console.Write("DWST5 COM6 response: ");
      for(int i=0;i<got;i++) Console.Write(buf[i].ToString("X2")+" ");
      Console.WriteLine();
      if (got>=7 && buf[1]==3) {
        int reg0 = (buf[3]<<8)|buf[4];
        int reg1 = (buf[5]<<8)|buf[6];
        Console.WriteLine($"  reg0={reg0} reg1={reg1}  -> T={reg0/10.0} C, H={reg1/10.0} %  (he so tam 0.1)");
      }
    } catch (Exception e) { Console.WriteLine("COM6 ERR: "+e.Message); }
  }
}
