using Catalog.Core.DTOs.Order;
using Catalog.Data.Repositories;
using Catalog.Data.Repositories.Interface;
using Catalog.Data.StoredProcedure;
using Catalog.Infrastructure.DataAccess;
using Catalog.Infrastructure.Logging;

namespace Catalog.Data.Repositories
{
    public class OrderRepository : BaseRepository, IOrderRepository
    {
        #region Constructor
        public OrderRepository(StoredProcedureExecutor executor, PerformanceLogger performance)
            : base(executor, performance)
        {}
        #endregion

        #region Public Methods
        public async Task CreateOrderAsync(CreateOrderRequest request)
        {
            var parameters = SqlParameterBuilder.Build(new
            {
                request.CatalogId,
                request.SupplierId,
                request.CurrencyCode
            });

            var table = DataTableBuilder.Build(request.Items);

            var tvp = SqlParameterBuilder.CreateTableParameter(
                            "Items",
                            table,
                            "CatalogOrderItemInputType");

            var finalParams = SqlParameterBuilder.Combine(
            parameters,
            new[] { tvp });

            await _executor.ExecuteAsync(
                    "sp_catalog_order_create",
                    finalParams);
        }
        public async Task<OrderResponse?> GetOrderByIdAsync(int orderId)
        {
            var parameters = new[] { SqlParameterBuilder.Create("OrderId", orderId) };

            return await _executor.QuerySingleAsync<OrderResponse>(
                                    "sp_catalog_order_getbyid",
                                    parameters);
        }
        #endregion
    }
}
