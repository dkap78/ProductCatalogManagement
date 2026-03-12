using Catalog.Core.DTOs.Order;

namespace Catalog.Data.Repositories.Interface
{
    public interface IOrderRepository
    {
        Task CreateOrderAsync(CreateOrderRequest request);
        Task<OrderResponse?> GetOrderByIdAsync(int orderId);
    }
}
