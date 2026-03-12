using Catalog.Core.DTOs.Customer;
using Catalog.Data.Repositories.Interface;
using Catalog.Data.StoredProcedure;
using Catalog.Infrastructure.DataAccess;
using Catalog.Infrastructure.Logging;

namespace Catalog.Data.Repositories
{
    public class CustomerRepository : BaseRepository, ICustomerRepository
    {
        #region Constructor
        public CustomerRepository(
                        StoredProcedureExecutor executor,
                        PerformanceLogger performance) : base(executor, performance)
        {}
        #endregion

        #region Public Methods
        public async Task<int> CreateCustomerAsync(CreateCustomerRequest request)
        {
            var parameters = SqlParameterBuilder.Build(request);

            await _performance.TrackAsync(
                    "sp_catalog_customer_create",
                    () => _executor.ExecuteAsync(
                        "sp_catalog_customer_create",
                        parameters));

            return 1;
        }

        public async Task<CustomerResponse?> GetCustomerByEmailAsync(string email)
        {
            var parameters = new[] { SqlParameterBuilder.Create("Email", email) };

            var result = await _performance.TrackAsync(
                                "sp_catalog_customer_getbyemail",
                                () => _executor.QuerySingleAsync<CustomerResponse>(
                                    "sp_catalog_customer_getbyemail",
                                    parameters));

            return result;
        }
        #endregion
    }
}
