// Gb2312.cs — Render OperateName chữ Hán của oplog 0x3102 (F3). CLEAN-ROOM Red-Blue.
// CHỐT: oplog thực là UTF-8 (không phải GB2312) -> decode UTF-8 IN-BOX, không cần gói.
// OperateName lưu Latin1 (1 byte/char) -> dựng lại byte -> UTF-8. Cờ RbCodepages: thêm fallback GBK nếu UTF-8 hỏng.
using System.Text;

namespace RbCabinetHost;

public static class Gb2312
{
    private static byte[] Bytes(string latin1)
    { var b = new byte[latin1.Length]; for (int i = 0; i < latin1.Length; i++) b[i] = (byte)latin1[i]; return b; }

    public static string Decode(string latin1)
    {
        if (string.IsNullOrEmpty(latin1)) return latin1;
        var raw = Bytes(latin1);
        try
        {
            var s = new UTF8Encoding(false, true).GetString(raw);   // UTF-8 nghiêm ngặt
            return s;
        }
        catch { }
#if RB_CODEPAGES
        try { Encoding.RegisterProvider(CodePagesEncodingProvider.Instance); return Encoding.GetEncoding("GBK").GetString(raw); } catch { }
#endif
        return latin1;   // không giải được -> giữ raw
    }
    public static bool Available => true;   // UTF-8 luôn có (in-box)
}
