using Catalog.Core.DTOs.Authentication;

namespace Catalog.Application.Services.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponse> LoginAsync(LoginRequest request);
        Task ChangePasswordAsync(int userId, ChangePasswordRequest request);
    }
}
