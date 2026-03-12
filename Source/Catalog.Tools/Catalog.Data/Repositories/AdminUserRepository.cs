using Catalog.Data.Repositories.Interface;
using Catalog.Data.StoredProcedure;
using Catalog.Infrastructure.DataAccess;
using Catalog.Infrastructure.Logging;
using Catalog.Tools.Catalog.Core.DTOs.Authentication;

namespace Catalog.Data.Repositories
{
    public class AdminUserRepository : BaseRepository, IAdminUserRepository
    {
        #region Constructor
        public AdminUserRepository(StoredProcedureExecutor executor, PerformanceLogger performance)
            : base(executor, performance)
        {}
        #endregion

        #region Public Methods
        public async Task<AdminUser?> GetByEmailAsync(string email)
        {
            var parameters = new[] { SqlParameterBuilder.Create("Email", email) };

            return await _executor.QuerySingleAsync<AdminUser>(
                                        "sp_adminuser_getbyemail",
                                        parameters);
        }

        public async Task<AdminUser?> GetByIdAsync(int userId)
        {
            var parameters = new[] { SqlParameterBuilder.Create("AdminUserId", userId) };

            return await _executor.QuerySingleAsync<AdminUser>(
                                        "sp_adminuser_getbyid",
                                        parameters);
        }

        public async Task UpdatePasswordAsync(int userId, string passwordHash)
        {
            var parameters = SqlParameterBuilder.Build(new
            {
                AdminUserId = userId,
                PasswordHash = passwordHash
            });

            await _executor.ExecuteAsync(
                                "sp_adminuser_changepassword",
                                parameters);
        }
        #endregion
    }
}