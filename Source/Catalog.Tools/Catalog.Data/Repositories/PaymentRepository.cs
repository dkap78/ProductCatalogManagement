using Catalog.Core.DTOs.Payment;
using Catalog.Data.Repositories.Interface;
using Catalog.Data.StoredProcedure;
using Catalog.Infrastructure.DataAccess;
using Catalog.Infrastructure.Logging;

namespace Catalog.Data.Repositories
{
    public class PaymentRepository : BaseRepository, IPaymentRepository
    {
        #region Constructor
        public PaymentRepository(StoredProcedureExecutor executor, PerformanceLogger performance)
            : base(executor, performance)
        {}
        #endregion

        #region Public Methods
        public async Task AddPaymentAsync(AddPaymentRequest request)
        {
            var parameters = SqlParameterBuilder.Build(request);

            await _performance.TrackAsync(
                    "sp_catalog_payment_add",
                    () => _executor.ExecuteAsync(
                        "sp_catalog_payment_add",
                        parameters));
        }

        public async Task<List<PaymentHistoryResponse>> GetPaymentsAsync(int catalogId)
        {
            var parameters = new[] { SqlParameterBuilder.Create("CatalogId", catalogId) };

            return await _executor.QueryAsync<PaymentHistoryResponse>(
                    "sp_catalog_payment_getbycatalog",
                    parameters);
        }
        #endregion
    }
}
