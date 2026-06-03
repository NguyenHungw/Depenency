using WithDI.Interfaces;

namespace WithDI.Services;

/// <summary>
/// Implementation 1: Gửi thông báo qua Email
/// Implement interface INotificationService
/// </summary>
public class EmailNotificationService : INotificationService
{
    public void Send(string to, string subject, string message)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"  📧 [EmailService] Gửi EMAIL tới: {to}");
        Console.WriteLine($"     Tiêu đề: {subject}");
        Console.WriteLine($"     Nội dung: {message}");
        Console.ResetColor();
    }
}
