namespace WithDI.Interfaces;

/// <summary>
/// ✅ INTERFACE (Abstraction) cho việc gửi thông báo
/// 
/// Đây là "hợp đồng" - bất kỳ class nào implement interface này
/// đều có thể được sử dụng để gửi thông báo.
/// 
/// OrderService sẽ phụ thuộc vào INTERFACE này,
/// không phụ thuộc vào class cụ thể (EmailService hay SmsService)
/// </summary>
public interface INotificationService
{
    void Send(string to, string subject, string message);
}
