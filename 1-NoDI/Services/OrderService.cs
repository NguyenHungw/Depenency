namespace NoDI.Services;

/// <summary>
/// ❌ VẤN ĐỀ LỚN: OrderService TỰ TẠO các dependency bên trong nó
/// 
/// - OrderService phụ thuộc TRỰC TIẾP vào EmailService và SqlOrderRepository
/// - Nó dùng "new" để tạo chúng → TIGHT COUPLING (liên kết chặt)
/// 
/// HẬU QUẢ:
/// 1. Không thể thay đổi cách gửi thông báo (ví dụ: đổi sang SMS) mà không SỬA code OrderService
/// 2. Không thể test riêng OrderService (vì nó luôn tạo EmailService thật)
/// 3. Nếu EmailService thay đổi constructor → phải sửa OrderService
/// </summary>
public class OrderService
{
    // ❌ Tự tạo dependency bên trong - TIGHT COUPLING!
    private readonly EmailService _emailService = new EmailService();
    private readonly SqlOrderRepository _orderRepository = new SqlOrderRepository();

    public void PlaceOrder(string customerEmail, string productName, decimal price)
    {
        Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"🛒 [OrderService] Đang xử lý đơn hàng...");
        Console.ResetColor();

        // Tạo order ID
        var orderId = Guid.NewGuid().ToString("N")[..8].ToUpper();

        // Lưu vào database - luôn là SQL Server, không đổi được!
        _orderRepository.Save(orderId, productName, price);

        // Gửi thông báo - luôn là Email, không đổi được!
        _emailService.SendEmail(
            customerEmail,
            $"Xác nhận đơn hàng #{orderId}",
            $"Bạn đã đặt mua '{productName}' với giá {price:N0}đ thành công!"
        );

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"✅ Đơn hàng #{orderId} đã hoàn tất!");
        Console.ResetColor();
        Console.WriteLine();
    }
}
