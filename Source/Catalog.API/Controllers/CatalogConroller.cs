using Catalog.Application.Services.Interfaces;
using Catalog.Core.Common;
using Catalog.Core.DTOs.Catalog;
using Microsoft.AspNetCore.Mvc;

namespace Catalog.API.Controllers
{
    [ApiController]
    [Route("api/catalog")]
    public class CatalogController : ControllerBase
    {
        private readonly ICatalogService _service;

        #region Constructor
        public CatalogController(ICatalogService service)
        {
            _service = service;
        }
        #endregion

        #region API
        [HttpPost]
        public async Task<ApiResponse<string>> CreateCatalog([FromBody] CreateCatalogRequest request)
        {
            await _service.CreateCatalogAsync(request);

            return ApiResponse<string>.Ok("Catalog created");
        }

        [HttpGet("{catalogId}")]
        public async Task<ApiResponse<CatalogDetailResponse?>> GetCatalogById(int catalogId)
        {
            var result = await _service.GetCatalogByIdAsync(catalogId);

            return ApiResponse<CatalogDetailResponse?>.Ok(result);
        }

        [HttpGet("{catalogId}/products")]
        public async Task<ApiResponse<List<CatalogProductResponse>>> GetProducts(int catalogId)
        {
            var result = await _service.GetCatalogProductsAsync(catalogId);

            return ApiResponse<List<CatalogProductResponse>>.Ok(result);
        }

        [HttpPost("search")]
        public async Task<ApiResponse<PagedResult<CatalogListItemResponse>>> Search(CatalogQueryRequest query)
        {
            var result = await _service.GetCatalogsAsync(query);

            return ApiResponse<PagedResult<CatalogListItemResponse>>.Ok(result);
        }
        
        [HttpGet("public/{accessToken}")]
        public async Task<ApiResponse<CatalogDetailResponse?>> GetCatalogByToken(string accessToken)
        {
            var result = await _service.GetCatalogByAccessTokenAsync(accessToken);

            return ApiResponse<CatalogDetailResponse?>.Ok(result);
        }
        #endregion
    }
}