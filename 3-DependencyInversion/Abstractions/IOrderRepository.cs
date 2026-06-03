namespace DependencyInversion.Abstractions;

/// <summary>
/// Abstraction cho việc lưu trữ đơn hàng
/// </summary>
public interface IOrderRepository
{
    void Save(Order order);
    string StorageName { get; }
}

/// <summary>
/// Model đơn hàng - dùng chung cho tất cả
/// </summary>
public class Order
{
    public string Id { get; set; } = string.Empty;
    public string CustomerContact { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
