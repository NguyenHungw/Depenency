namespace NoDI.Services;

/// <summary>
/// Service gửi email - CONCRETE class (class cụ thể)
/// Không có interface, không có abstraction
/// </summary>
public class EmailService
{
    public void SendEmail(string to, string subject, string body)
    {
        // Giả lập gửi email
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"  📧 [EmailService] Gửi email tới: {to}");
        Console.WriteLine($"     Tiêu đề: {subject}");
        Console.WriteLine($"     Nội dung: {body}");
        Console.ResetColor();
    }
}
