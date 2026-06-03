using DependencyInversion.Abstractions;

namespace DependencyInversion.Services;

/// <summary>
/// ✅ MODULE CẤP CAO (High-level module) - OrderService
/// 
/// ĐÂY LÀ TRỌNG TÂM CỦA DEPENDENCY INVERSION PRINCIPLE:
/// 
/// ┌─────────────────────────────────────────────────────────────────┐
/// │                                                                 │
/// │   ❌ TRƯỚC (Không có DIP) - Phụ thuộc đi XUỐNG:                │
/// │                                                                 │
/// │   [OrderService]  ──depends on──►  [EmailService]              │
/// │   (High-level)                     (Low-level)                 │
/// │                                                                 │
/// │   → OrderService PHẢI BIẾT về EmailService                     │
/// │   → Thay đổi EmailService có thể LÀM HỎNG OrderService       │
/// │                                                                 │
/// ├─────────────────────────────────────────────────────────────────┤
/// │                                                                 │
/// │   ✅ SAU (Có DIP) - Phụ thuộc được ĐẢO NGƯỢC:                 │
/// │                                                                 │
/// │   [OrderService]  ──depends on──►  [INotificationService]      │
/// │   (High-level)                     (Abstraction/Interface)     │
/// │                                                                 │
/// │   [EmailService]  ──depends on──►  [INotificationService]      │
/// │   (Low-level)                      (Abstraction/Interface)     │
/// │                                                                 │
/// │   → Cả hai đều phụ thuộc vào ABSTRACTION                      │
/// │   → Module cấp thấp giờ PHỤ THUỘC NGƯỢC lên interface         │
/// │   → Đó là lý do gọi là "INVERSION" (đảo ngược)!               │
/// │                                                                 │
/// └─────────────────────────────────────────────────────────────────┘
/// </summary>
public class OrderService : IOrderService
{
    private readonly INotificationService _notificationService;
    private readonly IOrderRepository _orderRepository;

    // Constructor Injection - nhận abstraction, không nhận implementation
    public OrderService(INotificationService notificationService, IOrderRepository orderRepository)
    {
        _notificationService = notificationService;
        _orderRepository = orderRepository;
    }

    public void PlaceOrder(string customerContact, string productName, decimal price)
    {
        Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"🛒 [OrderService] Xử lý đơn hàng...");
        Console.WriteLine($"   Thông báo qua: {_notificationService.ChannelName}");
        Console.WriteLine($"   Lưu trữ tại: {_orderRepository.StorageName}");
        Console.ResetColor();

        var order = new Order
        {
            Id = Guid.NewGuid().ToString("N")[..8].ToUpper(),
            CustomerContact = customerContact,
            ProductName = productName,
            Price = price
        };

        // Lưu đơn hàng - qua abstraction
        _orderRepository.Save(order);

        // Gửi thông báo - qua abstraction
        _notificationService.Send(
            customerContact,
            $"Xác nhận đơn hàng #{order.Id}",
            $"Bạn đã đặt mua '{productName}' với giá {price:N0}đ thành công!"
        );

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"✅ Đơn hàng #{order.Id} hoàn tất!");
        Console.ResetColor();
        Console.WriteLine();
    }
}
