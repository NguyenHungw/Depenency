using DependencyInversion.Abstractions;

namespace DependencyInversion.Services;

/// <summary>
/// 🍃 Module cấp thấp - Lưu vào MongoDB
/// </summary>
public class MongoOrderRepository : IOrderRepository
{
    public string StorageName => "MongoDB";

    public void Save(Order order)
    {
        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.WriteLine($"  🍃 [MongoDB] Lưu document:");
        Console.WriteLine($"     {{ _id: \"{order.Id}\", product: \"{order.ProductName}\", price: {order.Price} }}");
        Console.ResetColor();
    }
}
