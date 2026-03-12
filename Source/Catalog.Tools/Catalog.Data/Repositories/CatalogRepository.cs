using Catalog.Core.Common;
using Catalog.Core.DTOs.Catalog;
using Catalog.Data.Repositories.Interface;
using Catalog.Data.StoredProcedure;
using Catalog.Infrastructure.DataAccess;
using Catalog.Infrastructure.Logging;

namespace Catalog.Data.Repositories
{
    public class CatalogRepository : BaseRepository, ICatalogRepository
    {
        #region Constructor
        public CatalogRepository(
                    StoredProcedureExecutor executor,
                    PerformanceLogger performance) : base(executor, performance)
        {}
        #endregion

        #region Public Methods
        public async Task CreateCatalogAsync(CreateCatalogRequest request)
        {
            var parameters = SqlParameterBuilder.Build(new
            {
                request.CatalogCode,
                request.CustomerId,
                request.ValidTill
            });

            var table = DataTableBuilder.Build(request.Products);

            var tvp = SqlParameterBuilder.CreateTableParameter(
                                            "Products",
                                            table,
                                            "CatalogProductInputType");

            var finalParams = SqlParameterBuilder.Combine(parameters, new[] { tvp });

            await _performance.TrackAsync(
                    "sp_catalog_catalog_createwithproducts",
                    () => _executor.ExecuteAsync(
                        "sp_catalog_catalog_createwithproducts",
                        finalParams));
        }

        public async Task<CatalogDetailResponse?> GetCatalogByIdAsync(int catalogId)
        {
            var parameters = new[] { SqlParameterBuilder.Create("CatalogId", catalogId) };

            return await _executor.QuerySingleAsync<CatalogDetailResponse>(
                                        "sp_catalog_catalog_getbyid",
                                        parameters);
        }

        public async Task<CatalogDetailResponse?> GetCatalogByAccessTokenAsync(string accessToken)
        {
            var parameters = new[] { SqlParameterBuilder.Create("AccessToken", accessToken) };

            return await _executor.QuerySingleAsync<CatalogDetailResponse>(
                                        "sp_catalog_catalog_getbytoken",
                                        parameters);
        }

        public async Task<List<CatalogProductResponse>> GetCatalogProductsAsync(int catalogId)
        {
            var parameters = new[] { SqlParameterBuilder.Create("CatalogId", catalogId) };

            return await _performance.TrackAsync(
                            "sp_catalog_catalogproduct_getbycatalog",
                            () => _executor.QueryAsync<CatalogProductResponse>(
                                "sp_catalog_catalogproduct_getbycatalog",
                                parameters));
        }

        public async Task<PagedResult<CatalogListItemResponse>> GetCatalogsAsync(CatalogQueryRequest query)
        {
            var parameters = SqlParameterBuilder.Build(query);

            var items = await _executor.QueryAsync<CatalogListItemResponse>(
                                "sp_catalog_catalog_getpaged",
                                parameters);

            return new PagedResult<CatalogListItemResponse>
            {
                Items = items,
                PageNumber = query.PageNumber,
                PageSize = query.PageSize,
                TotalRecords = items.Count
            };
        }
        #endregion
    }
}
