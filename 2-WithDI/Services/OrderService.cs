using WithDI.Interfaces;

namespace WithDI.Services;

/// <summary>
/// ✅ OrderService bây giờ NHẬN dependency qua Constructor
/// 
/// KHÁC BIỆT QUAN TRỌNG so với Project 1:
/// - KHÔNG có "new EmailService()" ở đây
/// - KHÔNG có "new SqlOrderRepository()" ở đây
/// - Chỉ phụ thuộc vào INTERFACE, không phụ thuộc vào class cụ thể
/// 
/// → Ai tạo OrderService sẽ QUYẾT ĐỊNH dùng Email hay SMS
/// → OrderService KHÔNG CẦN BIẾT và KHÔNG CẦN QUAN TÂM!
/// </summary>
public class OrderService
{
    // ✅ Phụ thuộc vào INTERFACE (abstraction), không phải class cụ thể!
    private readonly INotificationService _notificationService;
    private readonly IOrderRepository _orderRepository;

    // ✅ CONSTRUCTOR INJECTION: Nhận dependency từ bên ngoài truyền vào
    public OrderService(INotificationService notificationService, IOrderRepository orderRepository)
    {
        _notificationService = notificationService;
        _orderRepository = orderRepository;
    }

    public void PlaceOrder(string customerContact, string productName, decimal price)
    {
        Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"🛒 [OrderService] Đang xử lý đơn hàng...");
        Console.ResetColor();

        var orderId = Guid.NewGuid().ToString("N")[..8].ToUpper();

        // Lưu vào database - có thể là SQL, Mongo, hay bất kỳ gì!
        _orderRepository.Save(orderId, productName, price);

        // Gửi thông báo - có thể là Email, SMS, hay bất kỳ gì!
        _notificationService.Send(
            customerContact,
            $"Xác nhận đơn hàng #{orderId}",
            $"Bạn đã đặt mua '{productName}' với giá {price:N0}đ thành công!"
        );

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"✅ Đơn hàng #{orderId} đã hoàn tất!");
        Console.ResetColor();
        Console.WriteLine();
    }
}
