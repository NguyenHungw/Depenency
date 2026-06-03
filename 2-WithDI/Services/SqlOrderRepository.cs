using WithDI.Interfaces;

namespace WithDI.Services;

/// <summary>
/// Implementation: Lưu đơn hàng vào SQL Server
/// </summary>
public class SqlOrderRepository : IOrderRepository
{
    public void Save(string orderId, string productName, decimal price)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"  💾 [SqlOrderRepository] Lưu vào SQL Server:");
        Console.WriteLine($"     OrderId: {orderId} | {productName} - {price:N0}đ");
        Console.ResetColor();
    }
}
