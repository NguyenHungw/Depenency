using DependencyInversion.Abstractions;

namespace DependencyInversion.Services;

/// <summary>
/// 📱 Module cấp thấp - Gửi SMS
/// </summary>
public class SmsNotificationService : INotificationService
{
    public string ChannelName => "SMS";

    public void Send(string recipient, string subject, string message)
    {
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine($"  📱 [SMS] Gửi tới: {recipient}");
        Console.WriteLine($"     Nội dung: [{subject}] {message}");
        Console.ResetColor();
    }
}
