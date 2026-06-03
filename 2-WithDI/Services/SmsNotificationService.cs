using WithDI.Interfaces;

namespace WithDI.Services;

/// <summary>
/// Implementation 2: Gửi thông báo qua SMS
/// CÙNG interface INotificationService, KHÁC cách thực hiện!
/// 
/// → Có thể hoán đổi với EmailNotificationService
///   mà KHÔNG cần sửa OrderService
/// </summary>
public class SmsNotificationService : INotificationService
{
    public void Send(string to, string subject, string message)
    {
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine($"  📱 [SmsService] Gửi SMS tới: {to}");
        Console.WriteLine($"     Nội dung: [{subject}] {message}");
        Console.ResetColor();
    }
}
