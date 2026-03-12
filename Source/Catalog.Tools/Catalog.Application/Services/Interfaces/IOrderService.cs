using Catalog.Core.DTOs.Order;

namespace Catalog.Application.Services.Interfaces
{
    public interface IOrderService
    {
        Task CreateOrderAsync(CreateOrderRequest request);
        Task<OrderResponse?> GetOrderByIdAsync(int orderId);
    }
}
