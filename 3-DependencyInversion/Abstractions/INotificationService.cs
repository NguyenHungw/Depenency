namespace DependencyInversion.Abstractions;

/// <summary>
/// ✅ DEPENDENCY INVERSION PRINCIPLE (DIP) - Nguyên tắc Đảo ngược Phụ thuộc
/// 
/// NGUYÊN TẮC:
///   "Module cấp cao KHÔNG NÊN phụ thuộc vào module cấp thấp.
///    Cả hai NÊN phụ thuộc vào ABSTRACTION (interface/abstract class)."
/// 
///   "Abstraction KHÔNG NÊN phụ thuộc vào chi tiết.
///    Chi tiết NÊN phụ thuộc vào abstraction."
/// 
/// INTERFACE NÀY LÀ ABSTRACTION:
/// - Nó định nghĩa "hợp đồng" cho việc gửi thông báo
/// - Module cấp cao (OrderService) phụ thuộc vào interface này
/// - Module cấp thấp (EmailService, SmsService) cũng phụ thuộc vào interface này
/// - → CẢ HAI đều phụ thuộc vào ABSTRACTION!
/// </summary>
public interface INotificationService
{
    /// <summary>
    /// Gửi thông báo tới người nhận
    /// </summary>
    void Send(string recipient, string subject, string message);
    
    /// <summary>
    /// Tên kênh thông báo (để hiển thị)
    /// </summary>
    string ChannelName { get; }
}
