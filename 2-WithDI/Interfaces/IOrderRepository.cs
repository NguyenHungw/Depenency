namespace WithDI.Interfaces;

/// <summary>
/// ✅ INTERFACE cho việc lưu trữ đơn hàng
/// 
/// Có thể là SQL Server, MongoDB, file JSON, v.v.
/// OrderService không cần biết cụ thể là gì!
/// </summary>
public interface IOrderRepository
{
    void Save(string orderId, string productName, decimal price);
}
