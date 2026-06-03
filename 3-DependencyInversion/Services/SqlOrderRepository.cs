using DependencyInversion.Abstractions;

namespace DependencyInversion.Services;

/// <summary>
/// 💾 Module cấp thấp - Lưu vào SQL Server
/// </summary>
public class SqlOrderRepository : IOrderRepository
{
    public string StorageName => "SQL Server";

    public void Save(Order order)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"  💾 [SQL Server] Lưu đơn hàng:");
        Console.WriteLine($"     #{order.Id} | {order.ProductName} | {order.Price:N0}đ | {order.CreatedAt:HH:mm:ss}");
        Console.ResetColor();
    }
}
