using Catalog.Data.Repositories.Interface;
using Catalog.Data.StoredProcedure;
using Catalog.Infrastructure.DataAccess;
using Catalog.Infrastructure.Logging;

namespace Catalog.Data.Repositories
{
    public class CatalogSessionRepository : BaseRepository, ICatalogSessionRepository
    {
        #region Constructor
        public CatalogSessionRepository(StoredProcedureExecutor executor, PerformanceLogger performance)
            : base(executor, performance)
        {}
        #endregion

        #region Public Methods
        public async Task OpenSessionAsync(int catalogId, string sessionToken, string ip, string userAgent)
        {
            var parameters = SqlParameterBuilder.Build(new
            {
                CatalogId = catalogId,
                SessionToken = sessionToken,
                IPAddress = ip,
                UserAgent = userAgent
            });

            await _executor.ExecuteAsync(
                    "sp_catalog_session_open",
                    parameters);
        }

        public async Task HeartbeatAsync(string sessionToken)
        {
            var parameters = SqlParameterBuilder.Build(new
            {
                SessionToken = sessionToken
            });

            await _executor.ExecuteAsync(
                    "sp_catalog_session_heartbeat",
                    parameters);
        }

        public async Task CloseSessionAsync(string sessionToken)
        {
            var parameters = SqlParameterBuilder.Build(new
            {
                SessionToken = sessionToken
            });

            await _executor.ExecuteAsync(
                    "sp_catalog_session_close",
                    parameters);
        }
        #endregion
    }
}