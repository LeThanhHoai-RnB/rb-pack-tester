// EstopLogic.cs — Logic đánh giá E-STOP + CHỐNG LOOPBACK (thuần, build mọi cấu hình). CLEAN-ROOM Red-Blue.
// Lý do: cổng serial bị cắm loopback (TX↔RX) sẽ echo lại mọi byte gửi. Với quy tắc cũ "đáp>0 = an toàn",
// echo của query (vd 0x3F) bị hiểu nhầm là "E-STOP OK" -> guard ARM SAI -> energize dù KHÔNG có E-STOP thật.
// Fix: mỗi lần poll, phát 1 byte NONCE; nếu bị echo lại y hệt (= loopback) -> KHÔNG BAO GIỜ coi là an toàn.
namespace RbCabinetHost;

public static class EstopLogic
{
    /// <summary>true = AN TOÀN (E-STOP nhả). Fail-safe nghiêm ngặt.
    /// statusResp: byte đáp cho query E-STOP (-1 = không đáp).
    /// nonceSent / nonceEcho: byte dò loopback đã gửi và byte nhận lại (-1 = không đáp).</summary>
    public static bool IsSafe(int statusResp, byte nonceSent, int nonceEcho)
    {
        if (nonceEcho == nonceSent) return false;   // *** LOOPBACK/echo -> KHÔNG BAO GIỜ an toàn *** (FACT)
        if (statusResp < 0) return false;            // không đáp status -> mất tín hiệu (fail-safe)
        if (statusResp == 0) return false;           // 0 = E-STOP tác động / chưa sẵn sàng
        return true;                                 // đáp hợp lệ, khác 0, KHÔNG loopback
        // *** ĐỐI CHIẾU RIG ***: quy tắc status "an toàn" chính xác (vd ==1) theo mô-đun E-STOP thật;
        // phần chống-loopback ở trên là FACT, độc lập giao thức.
    }

    /// <summary>Phát hiện loopback thuần: byte nhận == byte gửi.</summary>
    public static bool IsLoopback(byte sent, int echo) => echo == sent;
}
