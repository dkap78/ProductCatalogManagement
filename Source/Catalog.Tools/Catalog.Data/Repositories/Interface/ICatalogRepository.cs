using Catalog.Core.Common;
using Catalog.Core.DTOs.Catalog;

namespace Catalog.Data.Repositories.Interface
{
    public interface ICatalogRepository
    {
        Task CreateCatalogAsync(CreateCatalogRequest request);

        Task<CatalogDetailResponse?> GetCatalogByIdAsync(int catalogId);

        Task<CatalogDetailResponse?> GetCatalogByAccessTokenAsync(string accessToken);
        
        Task<List<CatalogProductResponse>> GetCatalogProductsAsync(int catalogId);

        Task<PagedResult<CatalogListItemResponse>> GetCatalogsAsync(CatalogQueryRequest query);
    }
}
