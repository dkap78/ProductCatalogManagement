using Catalog.Core.DTOs.OTP;

namespace Catalog.Application.Services.Interfaces
{
    public interface IOtpService
    {
        Task GenerateOtpAsync(RequestOtpDto dto);

        Task<bool> VerifyOtpAsync(VerifyOtpDto dto);
    }
}
