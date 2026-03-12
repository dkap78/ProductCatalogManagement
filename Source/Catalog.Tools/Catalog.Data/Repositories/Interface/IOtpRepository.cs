using Catalog.Core.DTOs.OTP;

namespace Catalog.Data.Repositories.Interface
{
    public interface IOtpRepository
    {
        Task GenerateOtpAsync(RequestOtpDto dto);

        Task<bool> VerifyOtpAsync(VerifyOtpDto dto);
    }
}
