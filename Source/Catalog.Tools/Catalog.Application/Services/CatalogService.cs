using Catalog.Application.Services.Interfaces;
using Catalog.Core.Common;
using Catalog.Core.DTOs.Catalog;
using Catalog.Data.Repositories.Interface;
using Catalog.Infrastructure.DataAccess;

namespace Catalog.Application.Services
{
    public class CatalogService : ICatalogService
    {
        #region Variables
        private readonly ICatalogRepository _repository;
        private readonly ISystemLogRepository _logRepository;
        private readonly TransactionScopeManager _transaction;
        #endregion

        #region Constructor
        public CatalogService(ICatalogRepository repository, ISystemLogRepository logRepository, TransactionScopeManager transaction)
        {
            _repository = repository;
            _logRepository = logRepository;
            _transaction = transaction;
        }
        #endregion

        #region Public Methods
        public async Task CreateCatalogAsync(CreateCatalogRequest request)
        {
            await _repository.CreateCatalogAsync(request);
        }

        public async Task<CatalogDetailResponse?> GetCatalogByIdAsync(int catalogId)
        {
            return await _repository.GetCatalogByIdAsync(catalogId);
        }

        public async Task<CatalogDetailResponse?> GetCatalogByAccessTokenAsync(string accessToken)
        {
            var catalog = await _repository.GetCatalogByAccessTokenAsync(accessToken);

            if (catalog == null)
                throw new Exception("Catalog not found");

            if (catalog.IsExpired)
                throw new Exception("Catalog has expired");

            if (catalog.IsSubmitted)
                throw new Exception("Catalog already submitted");

            return catalog;
        }

        public async Task<List<CatalogProductResponse>> GetCatalogProductsAsync(int catalogId)
        {
            return await _repository.GetCatalogProductsAsync(catalogId);
        }

        public async Task<PagedResult<CatalogListItemResponse>> GetCatalogsAsync(CatalogQueryRequest query)
        {
            return await _repository.GetCatalogsAsync(query);
        }
        #endregion
    }
}
