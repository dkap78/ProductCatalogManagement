using Catalog.Application.Services;
using Catalog.Core.Common;
using Catalog.Core.DTOs.Catalog;
using Microsoft.AspNetCore.Mvc;

namespace Catalog.API.Controllers
{
    [ApiController]
    [Route("api/catalog-session")]
    public class CatalogSessionController : ControllerBase
    {
        private readonly CatalogSessionService _service;

        #region Constructor
        public CatalogSessionController(CatalogSessionService service)
        {
            _service = service;
        }
        #endregion

        #region Api
        [HttpPost("open")]
        public async Task<ApiResponse<string>> Open(CatalogSessionOpenRequest request)
        {
            await _service.OpenSessionAsync(
                        request.CatalogId,
                        request.SessionToken,
                        HttpContext.Connection.RemoteIpAddress?.ToString(),
                        Request.Headers["User-Agent"]);

            return ApiResponse<string>.Ok("Session opened");
        }

        [HttpPost("heartbeat")]
        public async Task<ApiResponse<string>> Heartbeat(string sessionToken)
        {
            await _service.HeartbeatAsync(sessionToken);

            return ApiResponse<string>.Ok("Heartbeat OK");
        }

        [HttpPost("close")]
        public async Task<ApiResponse<string>> Close(string sessionToken)
        {
            await _service.CloseSessionAsync(sessionToken);

            return ApiResponse<string>.Ok("Session closed");
        }
        #endregion
    }
}
