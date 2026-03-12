using Catalog.Application.Services.Interfaces;
using Catalog.Core.Common;
using Catalog.Core.DTOs.OTP;
using Microsoft.AspNetCore.Mvc;

namespace Catalog.API.Controllers
{
    [ApiController]
    [Route("api/otp")]
    public class OtpController : ControllerBase
    {
        private readonly IOtpService _service;

        #region Constructor
        public OtpController(IOtpService service)
        {
            _service = service;
        }
        #endregion

        #region API
        [HttpPost("generate")]
        public async Task<ApiResponse<string>> Generate(RequestOtpDto dto)
        {
            await _service.GenerateOtpAsync(dto);

            return ApiResponse<string>.Ok("OTP sent");
        }

        [HttpPost("verify")]
        public async Task<ApiResponse<bool>> Verify(VerifyOtpDto dto)
        {
            var result = await _service.VerifyOtpAsync(dto);

            return ApiResponse<bool>.Ok(result);
        }
        #endregion
    }
}
