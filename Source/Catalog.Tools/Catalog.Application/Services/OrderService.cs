using Catalog.Application.Services.Interfaces;
using Catalog.Core.DTOs.Order;
using Catalog.Data.Repositories.Interface;
using Catalog.Infrastructure.DataAccess;

namespace Catalog.Application.Services
{
    public class OrderService : IOrderService
    {
        #region Variables
        private readonly IOrderRepository _repository;
        private readonly ISystemLogRepository _logRepository;
        private readonly TransactionScopeManager _transaction;
        #endregion

        #region Constructor
        public OrderService(IOrderRepository repository, ISystemLogRepository logRepository, TransactionScopeManager transaction)
        {
            _repository = repository;
            _logRepository = logRepository;
            _transaction = transaction;
        }
        #endregion

        #region Public Methods
        public async Task CreateOrderAsync(CreateOrderRequest request)
        {
            await _repository.CreateOrderAsync(request);
        }
        public async Task<OrderResponse?> GetOrderByIdAsync(int orderId)
        {
            return await _repository.GetOrderByIdAsync(orderId);
        }
        #endregion
    }
}
