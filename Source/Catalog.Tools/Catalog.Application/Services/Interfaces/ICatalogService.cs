using Catalog.Core.Common;
using Catalog.Core.DTOs.Catalog;

namespace Catalog.Application.Services.Interfaces
{
    public interface ICatalogService
    {
        Task CreateCatalogAsync(CreateCatalogRequest request);

        Task<CatalogDetailResponse?> GetCatalogByIdAsync(int catalogId);

        Task<CatalogDetailResponse?> GetCatalogByAccessTokenAsync(string accessToken);
        
        Task<List<CatalogProductResponse>> GetCatalogProductsAsync(int catalogId);

        Task<PagedResult<CatalogListItemResponse>> GetCatalogsAsync(CatalogQueryRequest query);
    }
}
