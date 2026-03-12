using Catalog.Data.StoredProcedure;
using Catalog.Infrastructure.Logging;

namespace Catalog.Data.Repositories
{
    public abstract class BaseRepository
    {
        protected readonly StoredProcedureExecutor _executor;
        protected readonly PerformanceLogger _performance;

        protected BaseRepository(StoredProcedureExecutor executor, PerformanceLogger performance)
        {
            _executor = executor;
            _performance = performance;
        }
    }
}
