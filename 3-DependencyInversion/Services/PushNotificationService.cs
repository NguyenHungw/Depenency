using DependencyInversion.Abstractions;

namespace DependencyInversion.Services;

/// <summary>
/// 🔔 Module cấp thấp - Gửi Push Notification (thêm 1 kênh mới!)
/// 
/// Nhờ DIP, thêm kênh thông báo mới rất dễ:
/// - Chỉ cần tạo class mới implement INotificationService
/// - KHÔNG cần sửa OrderService
/// - KHÔNG cần sửa bất kỳ code cũ nào!
/// → Đây chính là Open/Closed Principle (mở cho mở rộng, đóng cho sửa đổi)
/// </summary>
public class PushNotificationService : INotificationService
{
    public string ChannelName => "Push Notification";

    public void Send(string recipient, string subject, string message)
    {
        Console.ForegroundColor = ConsoleColor.Blue;
        Console.WriteLine($"  🔔 [Push] Gửi notification tới device: {recipient}");
        Console.WriteLine($"     Title: {subject}");
        Console.WriteLine($"     Body: {message}");
        Console.ResetColor();
    }
}
