using Catalog.Data.Repositories;
using Catalog.Data.Repositories.Interface;
using Catalog.Data.StoredProcedure;
using Catalog.Infrastructure.DataAccess;
using Catalog.Infrastructure.Logging;

namespace Catalog.Data.Repositories
{
    public class SystemLogRepository : BaseRepository, ISystemLogRepository
    {
        #region Constructor
        public SystemLogRepository(StoredProcedureExecutor executor, PerformanceLogger performance)
            : base(executor, performance)
        {}
        #endregion

        #region Public Methods
        public async Task WriteLogAsync(
                            string logLevel,
                            string moduleName,
                            string entityName,
                            string entityId,
                            string actionName,
                            string message,
                            string? additionalData,
                            int? userId,
                            string? userEmail,
                            string? ipAddress)
        {
            var parameters = SqlParameterBuilder.Build(new
            {
                LogLevel = logLevel,
                ModuleName = moduleName,
                EntityName = entityName,
                EntityId = entityId,
                ActionName = actionName,
                Message = message,
                AdditionalData = additionalData,
                UserId = userId,
                UserEmail = userEmail,
                IPAddress = ipAddress
            });

            await _executor.ExecuteAsync(
                    "sp_system_log_write",
                    parameters);
        }
        #endregion
    }
}
