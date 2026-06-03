namespace DependencyInversion.Abstractions;

/// <summary>
/// Abstraction cho OrderService - để có thể test/mock
/// </summary>
public interface IOrderService
{
    void PlaceOrder(string customerContact, string productName, decimal price);
}
