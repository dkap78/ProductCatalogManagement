using Catalog.Data.Repositories.Interface;

namespace Catalog.Application.Services
{
    public class CatalogSessionService
    {
        #region Variables
        private readonly ICatalogSessionRepository _repository;
        #endregion

        #region Constructor
        public CatalogSessionService(ICatalogSessionRepository repository)
        {
            _repository = repository;
        }
        #endregion

        #region Public Methods
        public async Task OpenSessionAsync(int catalogId, string token, string ip, string userAgent)
        {
            await _repository.OpenSessionAsync(
                                catalogId,
                                token,
                                ip,
                                userAgent);
        }

        public async Task HeartbeatAsync(string token)
        {
            await _repository.HeartbeatAsync(token);
        }

        public async Task CloseSessionAsync(string token)
        {
            await _repository.CloseSessionAsync(token);
        }
        #endregion
    }
}