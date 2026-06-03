using DependencyInversion.Abstractions;

namespace DependencyInversion.Services;

/// <summary>
/// 📧 Module cấp thấp (Low-level module) - Gửi Email
/// 
/// TRƯỚC KHI CÓ DIP:
///   OrderService → phụ thuộc trực tiếp → EmailService
///   (Mũi tên phụ thuộc đi XUỐNG từ cao → thấp)
/// 
/// SAU KHI CÓ DIP:
///   OrderService → phụ thuộc → INotificationService ← EmailService
///   (Cả hai đều phụ thuộc vào ABSTRACTION ở giữa!)
///   (Mũi tên phụ thuộc đã được ĐẢO NGƯỢC cho module cấp thấp!)
/// </summary>
public class EmailNotificationService : INotificationService
{
    public string ChannelName => "Email";

    public void Send(string recipient, string subject, string message)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"  📧 [Email] Gửi tới: {recipient}");
        Console.WriteLine($"     Tiêu đề: {subject}");
        Console.WriteLine($"     Nội dung: {message}");
        Console.ResetColor();
    }
}
