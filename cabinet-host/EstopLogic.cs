// EstopLogic.cs — Logic đọc E-STOP đấu TRỰC TIẾP qua TX-RX của COM (thuần, build mọi cấu hình). CLEAN-ROOM Red-Blue.
// XÁC MINH THỰC TẾ (02/12/2026, log echo+CTS/DSR/CD khi nhấn/nhả E-STOP trên COM5):
//   E-STOP là 1 TIẾP ĐIỂM KHÔ đấu thẳng qua chân DATA TX↔RX (3↔2), KHÔNG qua board/MCU, KHÔNG dùng CTS/DSR/CD.
//   - E-STOP NHẢ  (tiếp điểm NC ĐÓNG) -> TX chập RX -> byte gửi ĐƯỢC echo lại  => AN TOÀN.
//   - E-STOP NHẤN (tiếp điểm HỞ) / đứt dây     -> KHÔNG echo                    => KHÔNG an toàn (fail-safe).
// Phát 1 byte NONCE ngẫu nhiên mỗi lần đọc: echo đúng nonce = mạch E-STOP thông (nhả); lệch/không = hở (nhấn).
namespace RbCabinetHost;

public static class EstopLogic
{
    /// <summary>true = AN TOÀN (E-STOP nhả). nonceSent: byte đã phát; nonceEcho: byte nhận lại (-1 = không đáp).
    /// echo đúng nonce -> TX-RX thông -> E-STOP nhả -> an toàn; khác/không đáp -> hở/đứt -> KHÔNG an toàn.</summary>
    public static bool IsSafe(byte nonceSent, int nonceEcho) => nonceEcho == nonceSent;
}
