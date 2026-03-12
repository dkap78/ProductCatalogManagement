using Catalog.Core.Entities;
using Catalog.Data.Repositories.Interface;
using Catalog.Data.StoredProcedure;
using Catalog.Infrastructure.Logging;
using Microsoft.Data.SqlClient;

namespace Catalog.Data.Repositories
{
    public class SupplierRepository : BaseRepository, ISupplierRepository
    {
        #region Constructor
        public SupplierRepository(StoredProcedureExecutor executor, PerformanceLogger performance)
            : base(executor, performance)
        {}
        #endregion

        #region Public Methods
        public async Task<List<Supplier>> GetSuppliersAsync()
        {
            return await _executor.QueryAsync<Supplier>(
                            "sp_supplier_getall",
                            Array.Empty<SqlParameter>());
        }
        #endregion
    }
}
