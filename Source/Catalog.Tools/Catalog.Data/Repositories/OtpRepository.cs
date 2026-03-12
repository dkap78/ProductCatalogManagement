using Catalog.Core.DTOs.OTP;
using Catalog.Data.Repositories.Interface;
using Catalog.Data.StoredProcedure;
using Catalog.Infrastructure.DataAccess;
using Catalog.Infrastructure.Logging;

namespace Catalog.Data.Repositories
{
    public class OtpRepository : BaseRepository, IOtpRepository
    {
        #region Constructor
        public OtpRepository(StoredProcedureExecutor executor, PerformanceLogger performance)
            : base(executor, performance)
        {}
        #endregion

        #region Public Methods
        public async Task GenerateOtpAsync(RequestOtpDto dto)
        {
            var parameters = SqlParameterBuilder.Build(dto);

            await _performance.TrackAsync(
                    "sp_catalog_otp_generate",
                    () => _executor.ExecuteAsync(
                        "sp_catalog_otp_generate",
                        parameters));
        }

        public async Task<bool> VerifyOtpAsync(VerifyOtpDto dto)
        {
            var parameters = SqlParameterBuilder.Build(dto);

            var result = await _performance.TrackAsync(
                                "sp_catalog_otp_verify",
                                () => _executor.QuerySingleAsync<int>(
                                    "sp_catalog_otp_verify",
                                    parameters));

            return result > 0;
        }
        #endregion
    }
}
