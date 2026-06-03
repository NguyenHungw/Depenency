using WithDI.Interfaces;

namespace WithDI.Services;

/// <summary>
/// Implementation: Lưu đơn hàng vào MongoDB
/// → Có thể hoán đổi với SqlOrderRepository!
/// </summary>
public class MongoOrderRepository : IOrderRepository
{
    public void Save(string orderId, string productName, decimal price)
    {
        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.WriteLine($"  🍃 [MongoRepository] Lưu vào MongoDB:");
        Console.WriteLine($"     OrderId: {orderId} | {productName} - {price:N0}đ");
        Console.ResetColor();
    }
}
