namespace NoDI.Services;

/// <summary>
/// Service lưu đơn hàng vào database - CONCRETE class
/// </summary>
public class SqlOrderRepository
{
    public void Save(string orderId, string productName, decimal price)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"  💾 [SqlOrderRepository] Lưu đơn hàng vào SQL Server:");
        Console.WriteLine($"     OrderId: {orderId}");
        Console.WriteLine($"     Sản phẩm: {productName} - Giá: {price:N0}đ");
        Console.ResetColor();
    }
}
