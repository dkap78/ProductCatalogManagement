using Catalog.Application.Services.Interfaces;
using Catalog.Core.DTOs.OTP;
using Catalog.Data.Repositories.Interface;

namespace Catalog.Application.Services
{
    public class OtpService : IOtpService
    {
        #region Variables
        private readonly IOtpRepository _repository;
        private readonly ISystemLogRepository _logRepository;
        #endregion

        #region Constructor
        public OtpService(IOtpRepository repository, ISystemLogRepository logRepository)
        {
            _repository = repository;
            _logRepository = logRepository;
        }
        #endregion

        #region Public Methods
        public async Task GenerateOtpAsync(RequestOtpDto dto)
        {
            await _repository.GenerateOtpAsync(dto);
        }

        public async Task<bool> VerifyOtpAsync(VerifyOtpDto dto)
        {
            return await _repository.VerifyOtpAsync(dto);
        }
        #endregion
    }
}