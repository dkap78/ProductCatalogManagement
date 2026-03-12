// Copyright (c) COMPANY. All rights reserved.

using System.Security.Claims;
using Catalog.Application.Services.Interfaces;
using Catalog.Core.Common;
using Catalog.Core.DTOs.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Catalog.API.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        #region Variable
        private readonly IAuthService _service;
        #endregion

        #region Constructor
        public AuthController(IAuthService service)
        {
            _service = service;
        }
        #endregion

        #region Api
        [HttpPost("login")]
        public async Task<ApiResponse<LoginResponse>> Login([FromBody] LoginRequest request)
        {
            var result = await _service.LoginAsync(request);

            return ApiResponse<LoginResponse>.Ok(result);
        }

        [Authorize]
        [HttpPost("change-password")]
        public async Task<ApiResponse<string>> ChangePassword(ChangePasswordRequest request)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            await _service.ChangePasswordAsync(userId, request);

            return ApiResponse<string>.Ok("Password changed");
        }
        #endregion
    }
}
